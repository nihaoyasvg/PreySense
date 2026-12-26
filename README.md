<div align="center">

<img src="pics/Dashboard.png" alt="PreySense Custom Edition" width="680">

<img src="PreySense.Frontend/appicon.ico" alt="PreySense PHN16-72 Edition" width="76" height="76">

# PreySense Custom Edition (`v3.4.8.1`)

**A lightweight, native alternative to Acer PredatorSense — customized and tuned for Acer Predator Helios Neo 16 (`PHN16-72`), based on upstream `PreySense v3.4.8`.**

[![Upstream Base](https://img.shields.io/badge/Upstream%20Base-v3.4.8-00AEC7)](https://github.com/hammadzaigham/PreySense/releases/tag/v3.4.8)
[![Custom Release](https://img.shields.io/badge/Custom%20Edition-v3.4.8.1-2EA043)](https://github.com/nihaoyasvg/PreySense/releases)
![Windows x64](https://img.shields.io/badge/Windows-10%20%2F%2011-0078D4)
![.NET](https://img.shields.io/badge/.NET-10-512BD4)
[![License](https://img.shields.io/badge/License-GPL--3.0-blue)](LICENSE)

[English](#english) · [简体中文](#简体中文)

</div>

## English

### Highlights in `v3.4.8.1` (Upstream `v3.4.8` Rebase + Instant Language Switching)

- **Rebased onto Upstream `PreySense v3.4.8`:**
  - **Above-Factory Custom Fan Curves for `PHN16-72` (and `PH16-72` / `PT314-51s`):** Unlocks ROM-boosted custom fan curves above factory ceilings, fixed WMI fan boost sliders, and the new 3-step Fan Response (`Fast` / `Balanced` / `Smooth`) control.
  - **Lighting Upgrades:** Dedicated keyboard & auxiliary lighting On/Off toggles, independent software effects for light bars, 4-color palettes, Darfon cover-logo support, and native built-in keyboard wake isolation.
  - **UI & Stability Refinements:** Refreshed icons, smoother game library cover caching, faster boot GPU recovery, and improved sleep/resume restoration.
- **Instant, Glitch-Free Bilingual Switching (`EN` / `中文`):**
  - Fixed mixed-language leftovers after switching between English and Simplified Chinese — dynamic Battery telemetry rows (`Battery Wear`, `Idle`, `Never`), Tuning `Performance Mode` dropdowns, Fan profile labels, Game library banners, and Overlay slot controls now update immediately in place.
  - Eliminated double visual-tree re-binding passes and synchronized `CultureInfo.DefaultThreadCurrentUICulture` for background workers so language switching feels instantaneous without stutter.

### Preserved Custom Edition Features

- **Single-Window `940×590` Sidebar Layout:** All pages (`Overview`, `Battery`, `Tuning`, `Fans`, `Lighting`, `Games`, `Overlay`, `Settings`) open cleanly inside one unified window with free off-screen dragging and no forced `Topmost`.
- **Custom Shield Icon & Bilingual Focus:** Custom shield `appicon.ico`, streamlined `en-US` / `zh-CN` localization, and a top-right one-click `中文` / `EN` toggle.
- **Hardware & Cooling Enhancements:** Full 5-tile GPU mode strip with optional battery lock, independent CPU/GPU Auto/Max fan controls, Quiet/Eco fan safety lock, 30s keyboard/cover-logo idle sync, and anti-black RGB zone self-healing after sleep/resume.
- **Dual Update Channels:** Independent **Upstream** and **Custom Edition** update checks in Settings (`Never` by default), 3-button Settings footer (`Upstream Update` | `Custom Update` | `Quit PreySense`), unread green indicator dot that auto-dismisses on visit, and automated GitHub Actions EXE builds.

### Getting Started

1. Install the [.NET 10 Desktop Runtime (x64)](https://dotnet.microsoft.com/download/dotnet/10.0) on Windows 10 or 11 (x64).
2. Download `PreySense.exe` from [Releases](https://github.com/nihaoyasvg/PreySense/releases) (or build via GitHub Actions `Auto Build EXE`).
3. Close PredatorSense / NitroSense before launching PreySense as administrator.

### Upstream Attribution & License

Based on [hammadzaigham/PreySense](https://github.com/hammadzaigham/PreySense) and licensed under **GNU GPL v3.0** (`LICENSE`).

## 简体中文

### `v3.4.8.1` 核心更新（融合上游 `v3.4.8` + 语言即时切换修复）

- **完整融合上游 `PreySense v3.4.8` 改进：**
  - **`PHN16-72` 超出原厂上限的自定义风扇曲线（同步支持 `PH16-72` / `PT314-51s`）：** 支持基于 ROM 提速的更高转速自定义曲线、WMI 固定风扇加速滑块，以及全新的三档风扇响应模式（`快速` / `均衡` / `平滑`）。
  - **灯效全面升级：** 新增键盘与辅助灯效独立开关、灯条独立软件动效、四色调色板、Darfon A 面 Logo 支持，以及原生内置键盘唤醒隔离。
  - **界面与稳定性优化：** 图标细节打磨、游戏库封面缓存防闪烁优化、开机 GPU 状态恢复加快、休眠唤醒恢复更稳定。
- **彻底修复中英文切换残留与卡顿：**
  - 修复切换语言后部分动态内容卡在旧语言的问题（如电池页的 `电池损耗` / `空闲` / `从未`、调校页 `性能模式` 下拉框 `均衡`、风扇配置项、游戏库状态栏及悬浮窗槽位标签），现在全部即时同步刷新。
  - 消除重复的全树绑定通知并同步后台线程 `DefaultThreadCurrentUICulture`，切换语言更跟手、不卡顿。

### 保留的全部定制版特性

- **单窗口 `940×590` 侧边栏布局：** 总览、电池、调校、风扇、灯效、游戏、悬浮窗与设置全部集成在单一主窗口内，取消强制置顶并支持自由拖动。
- **专属盾牌图标与极简中英双语：** 保留自定义盾牌 `appicon.ico`，仅保留 `en-US` / `zh-CN` 双语，右上角一键 `中文` / `EN` 切换。
- **硬件与散热定制增强：** 完整 5 格 GPU 模式切换与电池模式锁定开关、CPU/GPU 独立自动/最大风扇控制、安静/节能模式风扇安全锁、30 秒空闲自动熄灯与 A 面 Logo 同步，以及休眠唤醒防黑灯自愈。
- **双通道更新与自动构建：** 设置页底部三按钮（`原作者更新` | `本项目更新` | `退出 PreySense`），默认更新频率为 `从不`，未读更新绿点点击即消，并自带 GitHub Actions `Auto Build EXE` 自动编译发布工作流。

### 快速开始

1. 在 Windows 10 / 11 (x64) 上安装 [.NET 10 Desktop Runtime (x64)](https://dotnet.microsoft.com/download/dotnet/10.0)。
2. 从 [Releases](https://github.com/nihaoyasvg/PreySense/releases) 下载 `PreySense.exe`（或推送代码后由 GitHub Actions `Auto Build EXE` 自动编译）。
3. 关闭官方 PredatorSense / NitroSense 后，以管理员身份运行 `PreySense.exe`。

### 上游致谢与协议

本项目基于 [hammadzaigham/PreySense](https://github.com/hammadzaigham/PreySense) 二次定制，遵循 **GNU GPL v3.0** 开源协议（详见 `LICENSE`）。
