using PreySense.Core.Services;
using PreySense.Frontend.Services;
using PreySense.Frontend.ViewModels;

namespace PreySense.Tests;

[TestClass]
[DoNotParallelize]
public class BatteryGpuLockAndLanguageToggleTests
{
    private sealed class SwitchablePowerMockHardwareService : MockHardwareService
    {
        public PowerSourceKind CurrentPowerSource { get; set; } = PowerSourceKind.Ac;
        public override PowerSourceKind GetPowerSource() => CurrentPowerSource;
    }

    [TestMethod]
    public async Task OnBattery_DisablesGpuModeTilesAndRestrictsPerformanceModes_WhenEnabled()
    {
        var hw = new SwitchablePowerMockHardwareService
        {
            CurrentPowerSource = PowerSourceKind.Ac
        };

        using var vm = new MainViewModel(hw);
        await vm.RefreshGpuCapabilitiesAsync();

        Assert.IsFalse(vm.IsGpuModeDisabledOnBattery);
        Assert.IsFalse(vm.IsGpuModeLockedOnBattery);
        Assert.IsTrue(vm.IsAutoTileEnabled);
        Assert.IsTrue(vm.IsPerformanceAvailable);
        Assert.IsTrue(vm.IsTurboAvailable);

        // Simulate unplugging AC adapter -> Battery
        hw.CurrentPowerSource = PowerSourceKind.Battery;
        typeof(MainViewModel)
            .GetMethod("ApplyPowerSourceTransition", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!
            .Invoke(vm, [PowerSourceKind.Battery]);

        // Performance & Turbo disabled; first 3 modes (Eco, Quiet, Balanced) remain available
        Assert.IsTrue(vm.IsEcoAvailable);
        Assert.IsTrue(vm.IsQuietAvailable);
        Assert.IsTrue(vm.IsBalancedAvailable);
        Assert.IsFalse(vm.IsPerformanceAvailable);
        Assert.IsFalse(vm.IsTurboAvailable);

        // By default (matching official PredatorSense), GPU Mode tiles remain enabled on battery
        Assert.IsFalse(vm.IsGpuModeLockedOnBattery);
        Assert.IsTrue(vm.IsAutoTileEnabled);

        // Enabling the setting locks all 5 GPU Mode tiles on battery with localized tooltip
        vm.IsGpuModeDisabledOnBattery = true;
        Assert.IsTrue(vm.IsGpuModeLockedOnBattery);
        Assert.IsFalse(vm.IsAutoTileEnabled);
        Assert.IsFalse(vm.IsOptimusTileEnabled);
        Assert.IsFalse(vm.IsAdvancedOptimusTileEnabled);
        Assert.IsFalse(vm.IsIgpuOnlyTileEnabled);
        Assert.IsFalse(vm.IsBiosDiscreteTileEnabled);
        Assert.AreEqual(LocalizationService.Get("GpuMode_Requires_Ac_Power"), vm.AutoTileTooltip);

        // Turning off the setting unlocks GPU mode tiles on battery again
        vm.IsGpuModeDisabledOnBattery = false;
        Assert.IsFalse(vm.IsGpuModeLockedOnBattery);
        Assert.IsTrue(vm.IsAutoTileEnabled);
    }

    [TestMethod]
    public void ToggleChineseEnglish_SwitchesBetweenChineseAndEnglish()
    {
        string previous = LocalizationService.CurrentLanguage;
        try
        {
            LocalizationService.SetLanguage("en-US", persist: false);
            using var vm = new MainViewModel(new MockHardwareService());
            Assert.AreEqual("中文", vm.QuickLanguageToggleText);

            vm.ToggleChineseEnglish();
            Assert.AreEqual("zh-CN", LocalizationService.CurrentLanguage);
            Assert.AreEqual("EN", vm.QuickLanguageToggleText);

            vm.ToggleChineseEnglish();
            Assert.AreEqual("en-US", LocalizationService.CurrentLanguage);
            Assert.AreEqual("中文", vm.QuickLanguageToggleText);
        }
        finally
        {
            LocalizationService.SetLanguage(previous, persist: false);
        }
    }
}
