using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using PreySense.Frontend.Controls;

namespace PreySense.Frontend.Views
{
    public partial class SettingsWindow : UserControl
    {
        private bool _openingTuningSettings;
        private bool _syncingPreferences;
        private string? _activeSubPageTitleKey;

        public SettingsWindow()
        {
            InitializeComponent();
            Services.UpdateCheckService.StateChanged += OnUpdateStateChanged;
            Services.CustomUpdateCheckService.StateChanged += OnUpdateStateChanged;
            Services.LocalizationService.Instance.LanguageChanged += OnLanguageChanged;
            Unloaded += (_, _) =>
            {
                CloseSubPage();
                Services.UpdateCheckService.StateChanged -= OnUpdateStateChanged;
                Services.CustomUpdateCheckService.StateChanged -= OnUpdateStateChanged;
                Services.LocalizationService.Instance.LanguageChanged -= OnLanguageChanged;
                DataContext = null;
            };
            // First show fires Loaded and IsVisibleChanged; refresh only from visibility so the
            // startup-task probe is not started twice on a cold Settings open.
            IsVisibleChanged += async (_, _) =>
            {
                if (!IsVisible) return;
                SyncPreferences();
                if (DataContext is ViewModels.MainViewModel vm)
                    await vm.RefreshStartupPreferenceAsync();
            };
            DataContextChanged += (_, _) => SyncPreferences();
            SyncPreferences();
        }

        private void SyncPreferences()
        {
            _syncingPreferences = true;
            try
            {
                SettingsLanguageSelector.SelectedIndex = Services.LocalizationService.LanguageIndex;
                UpdateUsbChargingLabel();
                SyncUpdateCheckFrequencySelection();
                ApplyLocalizedUpdateLabels();
                if (_activeSubPageTitleKey is not null)
                    SubPageTitleText.Text = Services.LocalizationService.Get(_activeSubPageTitleKey);
            }
            finally
            {
                _syncingPreferences = false;
            }
        }

        private void SyncUpdateCheckFrequencySelection()
        {
            string targetTag = Services.UpdateCheckService.GetUpdateCheckFrequency().ToString();
            for (int i = 0; i < UpdateCheckFrequencySelector.Items.Count; i++)
            {
                if (UpdateCheckFrequencySelector.Items[i] is ComboBoxItem item &&
                    string.Equals(item.Tag as string, targetTag, StringComparison.Ordinal))
                {
                    UpdateCheckFrequencySelector.SelectedIndex = i;
                    return;
                }
            }
            UpdateCheckFrequencySelector.SelectedIndex = 1; // Daily default
        }

        private void OnLanguageChanged(object? sender, EventArgs e)
        {
            if (Dispatcher.HasShutdownStarted) return;
            if (Dispatcher.CheckAccess())
                SyncPreferences();
            else
                _ = Dispatcher.InvokeAsync(SyncPreferences);
        }

        private void OnUpdateStateChanged(object? sender, EventArgs e)
        {
            if (Dispatcher.HasShutdownStarted) return;
            if (Dispatcher.CheckAccess())
                ApplyLocalizedUpdateLabels();
            else
                _ = Dispatcher.InvokeAsync(ApplyLocalizedUpdateLabels);
        }

        private void ApplyLocalizedUpdateLabels()
        {
            bool upstreamAvailable = Services.UpdateCheckService.IsUpdateAvailable;
            TextCheckUpdates.Text = upstreamAvailable
                ? Loc("Update_Available", "Upstream Update Available")
                : Loc("Upstream_Updates", "Upstream Updates");
            BtnCheckUpdates.SetResourceReference(BackgroundProperty, upstreamAvailable ? "ControlSelectedBrush" : "ButtonRaisedBgBrush");
            BtnCheckUpdates.SetResourceReference(ForegroundProperty, upstreamAvailable ? "AccentBrush" : "TextPrimaryBrush");

            bool customAvailable = Services.CustomUpdateCheckService.IsUpdateAvailable;
            TextCustomUpdates.Text = customAvailable
                ? Loc("Custom_Update_Available", "Custom Update Available")
                : Loc("Custom_Updates", "Custom Updates");
            BtnCustomUpdates.SetResourceReference(BackgroundProperty, customAvailable ? "ControlSelectedBrush" : "ButtonRaisedBgBrush");
            BtnCustomUpdates.SetResourceReference(ForegroundProperty, customAvailable ? "AccentBrush" : "TextPrimaryBrush");

            TextSettingsQuit.Text = Loc("Quit_PreySense", "Quit PreySense");
        }

        private static string Loc(string key, string fallback)
        {
            string value = Services.LocalizationService.Get(key);
            return string.Equals(value, key, StringComparison.Ordinal) ? fallback : value;
        }

        private void CheckUpdatesButton_Click(object sender, RoutedEventArgs e)
        {
            bool opened = Services.UpdateCheckService.ShowUpdateWindow(Window.GetWindow(this) ?? Application.Current.MainWindow!);
            if (opened && Services.UpdateCheckService.State is (Services.UpdateState.Idle or Services.UpdateState.UpToDate or Services.UpdateState.Failed or Services.UpdateState.Cancelled))
                _ = Services.UpdateCheckService.CheckNowAsync(userInitiated: true);
        }

        private void CustomUpdatesButton_Click(object sender, RoutedEventArgs e)
        {
            bool opened = Services.CustomUpdateCheckService.ShowUpdateWindow(Window.GetWindow(this) ?? Application.Current.MainWindow!);
            if (opened && Services.CustomUpdateCheckService.State is (Services.UpdateState.Idle or Services.UpdateState.UpToDate or Services.UpdateState.Failed or Services.UpdateState.Cancelled))
                _ = Services.CustomUpdateCheckService.CheckNowAsync(userInitiated: true);
        }

        private void QuitButton_Click(object sender, RoutedEventArgs e)
        {
            (Window.GetWindow(this) as MainWindow ?? Application.Current.MainWindow as MainWindow)?.QuitApplication();
        }

        private void OpenSubPage(string titleKey, UserControl content)
        {
            (SettingsSubPageContent.Content as HotkeysWindow)?.CancelCapture();
            _activeSubPageTitleKey = titleKey;
            SubPageTitleText.Text = Services.LocalizationService.Get(titleKey);
            SettingsSubPageContent.Content = content;
            SettingsMainHost.Visibility = Visibility.Collapsed;
            SettingsSubPageHost.Visibility = Visibility.Visible;
        }

        public void CloseSubPage()
        {
            (SettingsSubPageContent.Content as HotkeysWindow)?.CancelCapture();
            SettingsSubPageContent.Content = null;
            _activeSubPageTitleKey = null;
            SettingsSubPageHost.Visibility = Visibility.Collapsed;
            SettingsMainHost.Visibility = Visibility.Visible;
            ApplyLocalizedUpdateLabels();
            UpdateUsbChargingLabel();
        }

        private void SettingsBackButton_Click(object sender, RoutedEventArgs e)
        {
            CloseSubPage();
        }

        private void DiagnosticsButton_Click(object sender, RoutedEventArgs e)
        {
            OpenSubPage("Hardware_Diagnostics", new DiagnosticsWindow { DataContext = DataContext });
        }

        private void BtnOpenTuningSettings_Click(object sender, RoutedEventArgs e)
        {
            if (_openingTuningSettings || DataContext is not ViewModels.MainViewModel vm || !vm.IsHardwareTuningEnabled) return;
            _openingTuningSettings = true;
            try
            {
                if (!IsLoaded || !IsVisible || !vm.IsHardwareTuningEnabled) return;
                new TuningSettingsWindow { Owner = Window.GetWindow(this) ?? Application.Current.MainWindow, DataContext = vm }.ShowDialog();
            }
            catch (System.Exception ex) { PreySense.AppLogger.Error($"Could not open tuning settings: {ex}"); }
            finally { _openingTuningSettings = false; }
        }

        private void BtnOpenLightingModeSettings_Click(object sender, RoutedEventArgs e)
        {
            if (DataContext is not ViewModels.MainViewModel vm) return;
            new LightingSettingsWindow { Owner = Window.GetWindow(this) ?? Application.Current.MainWindow, DataContext = vm }.ShowDialog();
        }

        private void BtnOpenFanSettings_Click(object sender, RoutedEventArgs e)
        {
            if (DataContext is not ViewModels.MainViewModel vm) return;
            new FanSettingsWindow { Owner = Window.GetWindow(this) ?? Application.Current.MainWindow, DataContext = vm }.ShowDialog();
        }

        private void UsbCharging_DraftValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            UpdateUsbChargingLabel(e.NewValue);
        }

        private async void UsbCharging_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            UpdateUsbChargingLabel();
            if (IsLoaded)
                await CommitUsbChargingSafelyAsync();
        }

        private void UpdateUsbChargingLabel() => UpdateUsbChargingLabel(UsbChargingSlider.Value);

        private void UpdateUsbChargingLabel(double value)
        {
            UsbChargingSlider.ValueText = value == 0
                ? Services.LocalizationService.Get("Disabled") : $"{value:0}%";
        }

        private async System.Threading.Tasks.Task CommitUsbChargingSafelyAsync()
        {
            try
            {
                await CommitUsbChargingAsync();
            }
            catch (System.Exception ex)
            {
                PreySense.AppLogger.Error($"Could not apply USB charging cutoff: {ex}");
            }
        }

        private async System.Threading.Tasks.Task CommitUsbChargingAsync()
        {
            if (DataContext is ViewModels.MainViewModel vm)
                await vm.SetUsbChargingAsync((int)UsbChargingSlider.Value);
        }

        private void Personalization_Click(object sender, RoutedEventArgs e)
        {
            OpenSubPage("Personalization", new PersonalizationWindow());
        }

        private void Hotkeys_Click(object sender, RoutedEventArgs e)
        {
            OpenSubPage("Hotkeys", new HotkeysWindow { DataContext = DataContext });
        }

        private void SettingsLanguageSelector_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_syncingPreferences || Services.LocalizationService.IsRefreshingUi) return;
            if (SettingsLanguageSelector.SelectedItem is ComboBoxItem { Tag: string language })
            {
                Services.LocalizationService.SetLanguage(language);
                SyncPreferences();
            }
        }

        private void UpdateCheckFrequencySelector_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_syncingPreferences) return;
            if (UpdateCheckFrequencySelector.SelectedItem is ComboBoxItem item &&
                item.Tag is string raw &&
                Enum.TryParse<Core.Configuration.UpdateCheckFrequency>(raw, out var frequency))
            {
                Services.UpdateCheckService.SetUpdateCheckFrequency(frequency);
            }
        }
    }
}
