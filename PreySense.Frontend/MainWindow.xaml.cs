using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using PreySense.Core.Services;
using PreySense.Core.Configuration;
using PreySense.Frontend.Services;
using PreySense.Frontend.ViewModels;

namespace PreySense.Frontend
{
    public partial class MainWindow : Window
    {
        private Services.KeyboardHook? _keyboardHook;
        private Services.BuiltInKeyboardWatcher? _builtInKeyboardWatcher;
        private SessionPowerWatcher? _sessionPowerWatcher;
        private GlobalHotkeyRegistration? _globalHotkeys;

        internal bool IsHotkeyRegistered(HotkeyAction action) => _globalHotkeys?.IsRegistered(action) == true;
        internal bool TrySetHotkey(HotkeyAction action, KeyboardShortcut? shortcut, HotkeyAction? confirmedOwner = null) =>
            _globalHotkeys?.TrySet(action, shortcut, confirmedOwner) == true;
        internal void ResetHotkeys()
        {
            _globalHotkeys?.Reset();
            RefreshPredatorHotkeys();
        }

        internal bool BeginHotkeyCapture(bool predator, Action<KeyboardShortcut> onCapture) =>
            _keyboardHook?.BeginShortcutCapture(predator, shortcut => RunOnUi(() => onCapture(shortcut))) == true;
        internal void EndHotkeyCapture() => _keyboardHook?.EndShortcutCapture();

        internal void RefreshPredatorHotkeys() =>
            _keyboardHook?.UpdatePredatorKeys(ConfigurationService.Instance.GetGeneralSettings().Hotkeys.PredatorKeys);

        private void OnHotkeyConfigurationChanged(object? sender, ConfigurationChangeEventArgs e)
        {
            if (e.Snapshot.General.Hotkeys.PredatorKeys != _keyboardHook?.PredatorKeys)
                RunOnUi(RefreshPredatorHotkeys);
        }

        private void InvokeHotkey(HotkeyAction action)
        {
            switch (action)
            {
                case HotkeyAction.Dashboard: ToggleAppVisibility(); break;
                case HotkeyAction.Games: ToggleQuickGaming(); break;
                case HotkeyAction.Overlay: OverlayBridge.Toggle(); break;
                case HotkeyAction.ModeKey:
                    (DataContext as MainViewModel)?.HandleModeKeyPressed();
                    break;
                default:
                    if (HotkeyConfig.PowerMode(action) is byte mode && DataContext is MainViewModel vm)
                        _ = vm.SetModeAsync(mode);
                    break;
            }
        }
        private Services.TrayIconManager? _trayIconManager;
        private Services.HidDeviceArrivalWatcher? _hidArrivalWatcher;
        private bool _isExplicitExit = false;
        private readonly FlyoutGroupCoordinator _flyoutCoordinator = new();
        private WindowVisibilitySession _visibilitySession => _flyoutCoordinator.Dashboard;
        private readonly Dictionary<Type, Window> _toolWindows = new();
        private Window? _hiddenToolWindowWithDashboard;
        private readonly List<Window> _hiddenOwnedChildrenWithDashboard = new();
        private ForegroundWindowEvents? _windowActivityEvents;
        private System.Windows.Interop.HwndSource? _hwndSource;
        private bool _sessionResourcesDisposed;
        private PreySense.Helpers.DisplayTarget? _refreshDropDownTarget;

        private void RefreshRateDropDownOpened(object sender, EventArgs e) =>
            _refreshDropDownTarget = (DataContext as MainViewModel)?.ActiveDisplayTarget;

        private void RefreshRatePreviewKeyDown(object sender, KeyEventArgs e)
        {
            var combo = (ComboBox)sender;
            Key key = e.Key == Key.System ? e.SystemKey : e.Key;
            if (!combo.IsDropDownOpen && (Keyboard.Modifiers & ModifierKeys.Alt) == 0 &&
                key is Key.Up or Key.Down or Key.Left or Key.Right or Key.Home or Key.End or Key.PageUp or Key.PageDown)
                e.Handled = true;
        }

        private async void RefreshRateDropDownClosed(object sender, EventArgs e)
        {
            var combo = (ComboBox)sender;
            var originalTarget = _refreshDropDownTarget;
            _refreshDropDownTarget = null;
            // WPF commits the highlighted keyboard item after closing the popup.
            string? rate = await Dispatcher.InvokeAsync(() =>
            {
                string? selected = combo.SelectedItem as string;
                combo.GetBindingExpression(ComboBox.SelectedItemProperty)?.UpdateTarget();
                return selected;
            });
            if (!_isExplicitExit && rate is not null && DataContext is MainViewModel vm &&
                MainViewModel.AreDisplayTargetsEqual(originalTarget, vm.ActiveDisplayTarget) && rate != vm.SelectedRefreshRateOption)
                await vm.PreviewRefreshRateAsync(rate);
        }

        private async void DashboardDisplayDropDownClosed(object sender, EventArgs e)
        {
            var combo = (ComboBox)sender;
            var selected = await Dispatcher.InvokeAsync(() => combo.SelectedItem as PreySense.Helpers.DisplayTarget);
            if (!_isExplicitExit && DataContext is MainViewModel vm)
                vm.SelectDashboardDisplay(selected);
        }

        private void RefreshRateConfirmationVisibilityChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            if (sender is TextBlock { IsVisible: true } message && AutomationPeer.ListenerExists(AutomationEvents.LiveRegionChanged))
                UIElementAutomationPeer.CreatePeerForElement(message)?.RaiseAutomationEvent(AutomationEvents.LiveRegionChanged);
        }

        public MainWindow()
        {
            InitializeComponent();
            PreviewKeyDown += (_, e) =>
            {
                if (e.Key == Key.Escape && !HasOpenPopup() && DataContext is MainViewModel { HasPendingRefreshRate: true } vm)
                {
                    e.Handled = true;
                    _ = vm.RevertRefreshRateAsync();
                }
            };
            PreviewKeyDown += OnDashboardPreviewKeyDown;
            Activated += (_, _) =>
            {
                _visibilitySession.RecordForeground(true);
                if (DataContext is MainViewModel vm)
                {
                    if (vm.ActiveGpuMuxMode < 0 && !vm.IsBiosDiscreteGpuActive && !vm.IsGpuIgpuOnlyActive)
                        vm.RetryGpuDiscoveryIfUnknown();
                    else
                        vm.RefreshGpuPolicyOnDashboardActivation();
                }
            };
            IsVisibleChanged += (_, _) =>
            {
                if (DataContext is MainViewModel viewModel)
                {
                    // Issue #95: keep authoritative refresh-rate state live while hidden;
                    // sync ComboBox presentation only while the Dashboard is visible.
                    viewModel.SetRefreshRateUiActive(IsVisible);
                    viewModel.SetMainWindowTelemetryVisible(IsVisible);
                    if (IsVisible)
                        viewModel.RetryGpuDiscoveryIfUnknown();
                }
                UpdateForegroundActivityTracking();
            };

            var helper = new System.Windows.Interop.WindowInteropHelper(this);
            IntPtr hWnd = helper.EnsureHandle();

            _trayIconManager = new Services.TrayIconManager(
                hWnd,
                onShow: () => ShowDashboard(DashboardShowReason.TrayActivation),
                onQuit: QuitApplication);
            _hwndSource = System.Windows.Interop.HwndSource.FromHwnd(hWnd);
            _hwndSource?.AddHook(_trayIconManager.WndProc);
            try { _hidArrivalWatcher = new Services.HidDeviceArrivalWatcher(hWnd); } catch { }

            // Register the global scan-code hook before hardware discovery can lazily start
            // UnifiedLightingEngine, so reactive effects share KeyboardHook rather than spawning a duplicate hook.
            try
            {
                _keyboardHook = new Services.KeyboardHook(
                    onPredatorSensePressed: ToggleAppVisibility,
                    onPredatorChord: action => RunOnUi(() => InvokeHotkey(action)),
                    predatorKeys: ConfigurationService.Instance.GetGeneralSettings().Hotkeys.PredatorKeys,
                    onModeKeyPressed: () =>
                    {
                        RunOnUi(() =>
                        {
                            if (DataContext is MainViewModel mvm)
                                mvm.HandleModeKeyPressed();
                        });
                    },
                    onBrightnessDelta: delta => RunOnUi(() => (DataContext as MainViewModel)?.HandleFnBrightness(delta, "Keyboard")));
            }
            catch { }

            IHardwareService hw;
            try
            {
                hw = new ProductionHardwareService();
            }
            catch (Exception ex)
            {
                PreySense.AppLogger.Error($"Hardware service initialization failed: {ex}");
                hw = new MockHardwareService();
            }

            var vm = new MainViewModel(hw);
            DataContext = vm;
            Width = 940;
            Height = 590;
            Services.UpdateCheckService.StateChanged += OnUpdateStateChanged;
            Services.CustomUpdateCheckService.StateChanged += OnUpdateStateChanged;
            Closed += (_, _) =>
            {
                Services.UpdateCheckService.StateChanged -= OnUpdateStateChanged;
                Services.CustomUpdateCheckService.StateChanged -= OnUpdateStateChanged;
            };
            OnUpdateStateChanged(null, EventArgs.Empty);

            if (_hwndSource is not null)
            {
                _globalHotkeys = new GlobalHotkeyRegistration(_hwndSource, InvokeHotkey);
                _sessionPowerWatcher = new SessionPowerWatcher(_hwndSource, state =>
                {
                    if (vm.OnSessionDisplayChanged(state))
                        _builtInKeyboardWatcher?.RecoverAfterWake();
                }, power =>
                {
                    if (vm.OnSessionPowerChanged(power))
                        _builtInKeyboardWatcher?.RecoverAfterWake();
                });
            }

            // Setup built-in keyboard wake isolation & HID hotkeys after hardware provider selection.
            try
            {
                if (hw is not MockHardwareService)
                    _builtInKeyboardWatcher = new Services.BuiltInKeyboardWatcher();
                ConfigurationService.Instance.ConfigurationChanged += OnHotkeyConfigurationChanged;
                HidModeKeyWatcher.DashboardKeyPressed += OnHidDashboardKeyPressed;
            }
            catch { }


            StateChanged += (_, _) =>
            {
                if (WindowState == WindowState.Minimized)
                    HideApplicationWindowsForAutoHide();
            };

            Closed += (_, _) => DisposeSessionResources();
        }

        private void OnHidDashboardKeyPressed() => RunOnUi(ToggleAppVisibility);

        internal void DisposeSessionResources()
        {
            if (_sessionResourcesDisposed) return;
            _sessionResourcesDisposed = true;
            HidModeKeyWatcher.DashboardKeyPressed -= OnHidDashboardKeyPressed;
            ConfigurationService.Instance.ConfigurationChanged -= OnHotkeyConfigurationChanged;
            DismissQuickGaming(instant: true, restoreFocus: false);
            _windowActivityEvents?.Dispose();
            _windowActivityEvents = null;
            _hidArrivalWatcher?.Dispose();
            _hidArrivalWatcher = null;
            _keyboardHook?.Dispose();
            _keyboardHook = null;
            _builtInKeyboardWatcher?.Dispose();
            _builtInKeyboardWatcher = null;
            _sessionPowerWatcher?.Dispose();
            _sessionPowerWatcher = null;
            _globalHotkeys?.Dispose();
            _globalHotkeys = null;
            if (_trayIconManager != null)
            {
                _hwndSource?.RemoveHook(_trayIconManager.WndProc);
                _trayIconManager.Dispose();
                _trayIconManager = null;
            }
            _hwndSource = null;
            OverlayBridge.Dispose();
            if (DataContext is MainViewModel vm)
                vm.Dispose();
        }

        private void RunOnUi(Action action)
        {
            if (Dispatcher.CheckAccess())
                action();
            else
                _ = Dispatcher.BeginInvoke(action);
        }

        public void QuitApplication()
        {
            RunOnUi(async () =>
            {
                if (_isExplicitExit) return;
                _isExplicitExit = true;
                try
                {
                    if (DataContext is MainViewModel vm)
                    {
                        await vm.PrepareRefreshRateShutdownAsync();
                        await vm.PrepareGameModeShutdownAsync();
                    }
                }
                catch (Exception ex) { PreySense.AppLogger.Error($"Game tuning shutdown restore failed: {ex}"); }
                finally
                {
                    // Also drain if either preceding restore failed. Keep the dispatcher
                    // available until all in-flight mode/tuning work has released its gate.
                    try
                    {
                        if (DataContext is MainViewModel closingVm)
                            await closingVm.PrepareModeSwitchShutdownAsync();
                    }
                    catch (Exception ex) { PreySense.AppLogger.Error($"Mode switch shutdown drain failed: {ex}"); }
                    try
                    {
                        EmbeddedPageHost.Content = null;
                        foreach (Window w in Application.Current.Windows.Cast<Window>().ToArray())
                            WindowTransition.Cancel(w);
                        Close();
                    }
                    catch { }
                    Application.Current?.Shutdown();
                }
            });
        }

        protected override void OnClosing(System.ComponentModel.CancelEventArgs e)
        {
            if (!_isExplicitExit)
            {
                e.Cancel = true;
                HideDashboard();
                return;
            }
            base.OnClosing(e);
        }

        private void MinimizeButton_Click(object sender, RoutedEventArgs e)
        {
            HideDashboard();
        }

        private void OnUpdateStateChanged(object? sender, EventArgs e)
        {
            RunOnUi(() =>
            {
                if (UpdateIndicatorDot is null) return;
                UpdateIndicatorDot.Visibility = Services.UpdateCheckService.HasUnreadAnyUpdate
                    ? Visibility.Visible
                    : Visibility.Collapsed;
            });
        }

        internal enum NavPage
        {
            Overview,
            Battery,
            Tuning,
            Fans,
            Lighting,
            Games,
            Overlay,
            Settings
        }

        private NavPage _activeNavPage = NavPage.Overview;
        private int _navGeneration;

        private void NavOverview_Click(object sender, RoutedEventArgs e) => NavigateToPage(NavPage.Overview);

        private void SettingsButton_Click(object sender, RoutedEventArgs e)
        {
            Services.UpdateCheckService.MarkAllUpdatesSeen();
            NavigateToPage(NavPage.Settings);
        }

        private void BatteryDetails_Click(object sender, RoutedEventArgs e) => NavigateToPage(NavPage.Battery);

        private void ModeSettingsButton_Click(object sender, RoutedEventArgs e) => NavigateToPage(NavPage.Tuning);

        private void FansButton_Click(object sender, RoutedEventArgs e) => NavigateToPage(NavPage.Fans);

        private void GamesButton_Click(object sender, RoutedEventArgs e) => NavigateToPage(NavPage.Games);

        private void ShowModeSettingsWindow() => NavigateToPage(NavPage.Tuning);

        private void KeyboardButton_Click(object sender, RoutedEventArgs e) => NavigateToPage(NavPage.Lighting);

        private void MetricsButton_Click(object sender, RoutedEventArgs e) => NavigateToPage(NavPage.Overlay);

        internal async void NavigateToPage(NavPage page)
        {
            if (_isExplicitExit) return;
            _flyoutCoordinator.PrepareShowGroupA(() => DismissQuickGaming(instant: true, restoreFocus: false));

            SyncSidebarSelection(page);
            if (_activeNavPage == page && (page == NavPage.Overview || EmbeddedPageHost.Content is not null))
                return;

            int generation = ++_navGeneration;
            _activeNavPage = page;

            if (page == NavPage.Overview)
            {
                bool hadEmbedded = EmbeddedPageHost.Content is not null;
                EmbeddedPageHost.Content = null;
                EmbeddedPageHost.Visibility = Visibility.Collapsed;
                DashboardBodyScroll.Visibility = Visibility.Visible;
                if (hadEmbedded)
                    ScheduleLightMemoryReclaim();
                return;
            }

            try
            {
                UserControl view = page switch
                {
                    NavPage.Battery => new Views.BatteryWindow { DataContext = DataContext },
                    NavPage.Tuning => new Views.ModeSettingsWindow { DataContext = DataContext },
                    NavPage.Fans => new Views.FanCurveWindow { DataContext = DataContext },
                    NavPage.Lighting => new Views.KeyboardWindow { DataContext = DataContext },
                    NavPage.Games => new Views.GamesWindow { DataContext = DataContext },
                    NavPage.Overlay => new Views.MetricsWindow { DataContext = DataContext },
                    NavPage.Settings => new Views.SettingsWindow { DataContext = DataContext },
                    _ => new Views.SettingsWindow { DataContext = DataContext }
                };

                if (view is Views.BatteryWindow batteryView)
                {
                    await batteryView.PreloadAsync();
                    if (_isExplicitExit || generation != _navGeneration)
                        return;
                }

                bool hadPreviousEmbedded = EmbeddedPageHost.Content is not null;
                EmbeddedPageHost.Content = null;
                DashboardBodyScroll.Visibility = Visibility.Collapsed;
                EmbeddedPageHost.Content = view;
                EmbeddedPageHost.Visibility = Visibility.Visible;
                if (hadPreviousEmbedded)
                    ScheduleLightMemoryReclaim();
            }
            catch (Exception ex)
            {
                PreySense.AppLogger.Error($"Failed to open embedded page {page}: {ex}");
            }
        }

        private void SyncSidebarSelection(NavPage page)
        {
            RadioButton? target = page switch
            {
                NavPage.Overview => NavBtnOverview,
                NavPage.Battery => NavBtnBattery,
                NavPage.Tuning => NavBtnTuning,
                NavPage.Fans => NavBtnFans,
                NavPage.Lighting => NavBtnLighting,
                NavPage.Games => NavBtnGames,
                NavPage.Overlay => NavBtnOverlay,
                NavPage.Settings => NavBtnSettings,
                _ => NavBtnOverview
            };
            if (target is not null && target.IsChecked != true)
                target.IsChecked = true;
        }


    }
}
