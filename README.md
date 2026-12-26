<div align="center">

<img src="PreySense.Frontend/appicon.ico" alt="PreySense PHN16-72 Edition" width="76" height="76">

# PreySense (PHN16-72 Custom Edition · `v3.4.8.1`)

**A lightweight, single-window customization of**[**PreySense v3.4.8**](https://github.com/hammadzaigham/PreySense/releases/tag/v3.4.8)**tailored for the Acer Predator Helios Neo 16 (PHN16-72).**

<a href="#english">English</a> · <a href="#简体中文">简体中文</a> · <a href="https://github.com/nihaoyasvg/PreySense/releases">Releases</a>

[Latest release](https://www.google.com/search?q=https%3A%2F%2Fgithub.com%2Fnihaoyasvg%2FPreySense%2Freleases%2Flatest)

[License](https://www.google.com/search?q=LICENSE)

<img src="pics/Dashboard.png" alt="PreySense PHN16-72 Custom Edition" width="680">

</div>

<a id="english"></a>

# English

## About This Fork & AI Co-Design

- **Upstream Project**: Forked from [hammadzaigham/PreySense](https://github.com/hammadzaigham/PreySense) (rebased from `v3.4.5` onto **`v3.4.8`**, licensed under `GPL-3.0`).
- **AI Co-Design**: The single-window UI redesign, desktop window ergonomics, PHN16-72 hardware & lighting protocol fixes, bilingual localization, WMI/EC experiments, and CPU/memory optimizations in this fork were co-designed and implemented with **Google Gemini**, then iteratively built and verified on a physical **Acer Predator Helios Neo 16 (PHN16-72)**.

## Version Summary (`v3.4.5` Custom → `v3.4.8.1`)

- **`v3.4.8.1` (Latest — Upstream `v3.4.8` Rebase + Instant Bilingual Switching)**:
   - **Full `v3.4.5 → v3.4.8` Upstream Merge**: Unlocks **above-factory ROM-boosted custom fan curves for PHN16-72** (plus PH16-72 / PT314-51s), fixed WMI fan boost sliders, the new 3-step **Fan Response** (`Fast` / `Balanced` / `Smooth`) control, dedicated keyboard & auxiliary lighting On/Off toggles, independent light-bar software effects, 4-color palettes, Darfon cover-logo support, native built-in keyboard wake isolation, faster boot GPU recovery, and smoother game cover caching.
   - **Instant, Glitch-Free Language Switching (`EN` ↔ `中文`)**: Fixed mixed-language leftovers after switching languages — dynamic Battery telemetry rows (`Battery Wear` / `Idle` / `Never`), Tuning `Performance Mode` dropdowns (`ComboModeSelect`), Fan profile labels, Game library banners, and Overlay slot controls now refresh instantaneously in place. Removed duplicate full-tree `PropertyChanged` notifications and synchronized `CultureInfo.DefaultThreadCurrentUICulture` for background workers to eliminate UI stutter.
   - **Streamlined CI Workflow**: Consolidated GitHub Actions into a single `CI` workflow (`auto-build.yml`) that automatically builds portable `PreySense.exe` without triggering redundant upstream CI jobs.
- **`v3.4.5.x` (Previous Custom Milestones — All Preserved)**:
   - Unified single-window `940 × 590` sidebar layout, standard desktop stacking/off-screen dragging, custom obsidian shield icon, full Simplified Chinese (`zh-CN`) & English (`en-US`) localization with top-right `EN / 中文` toggle, independent Left (CPU) / Right (GPU) Auto/Max fan buttons, Quiet/Eco Auto safety lock, 30s idle auto-off with Cover Logo sync, sleep/resume HID reconnect & anti-black RGB self-heal, dual update channels (default `Never` with unread green dot), and 75% lower 4-zone lighting CPU usage.

## Target Hardware & Verified Environment

This fork is specifically tuned and tested for the **Acer Predator Helios Neo 16 (PHN16-72)** (other Predator and Nitro laptops using Acer WMI and `AcerLightingService` may also benefit):

| Component | Verified Hardware / Environment |
| --- | --- |
| Laptop / Motherboard | **Acer Predator PHN16-72** (`EQE_RTX` / Compal `JH63T` / `JH83T`) |
| BIOS / EC Firmware | `V1.16` / `1.14` (Compal ENE 8051 EC) |
| CPU / GPU | Intel Core i5-14500HX / Intel UHD Graphics + NVIDIA GeForce RTX 4060 Laptop GPU |
| OS / Runtime | Windows 11 Home 23H2 (x64) / .NET 10 Desktop Runtime |
| Lighting Hardware | 4-Zone RGB Keyboard (`ENEK5130`) + Rear Lid Predator Logo RGB (`AcerECLogoLED Device`) |
| Fan Layout | Left = CPU Fan / Right = GPU Fan (independent Auto / Max WMI control + ROM-boosted Custom curve) |

## UI & Workflow Differences vs. Upstream PreySense v3.4.8

| Area | Upstream PreySense v3.4.8 | This Custom Edition (`v3.4.8.1`) |
| --- | --- | --- |
| **Window Architecture** | Compact main strip that launches 7 separate pop-out windows (Battery, Tuning, Fans, Lighting, Games, Overlay, Settings) | **Unified single window (`940 × 590`)** with a `154px` left sidebar; every page is embedded with zero pop-out clutter |
| **Window Stacking & Dragging** | Forced `Topmost`, click-outside auto-hide flyout behavior, and strict monitor-edge clamping | **Standard desktop window behavior**: `Topmost` removed so other apps can cover it normally, and screen-edge clamping relaxed for partial off-screen dragging |
| **Language Support** | Multi-language selector inside Settings | Streamlined **English (`en-US`) & Simplified Chinese (`zh-CN`)** with an instant, stutter-free **`EN / 中文` toggle in the top-right title bar** |
| **Fan Controls** | Unified Auto / Max / Custom | Adds **independent Left (CPU) / Right (GPU) Auto & Max buttons**, **Quiet / Eco Auto safety lock with notice banner**, while keeping `v3.4.8` PHN16-72 ROM-boosted Custom curves |
| **Update Checking** | Checks upstream daily | Defaults to **Never**; 3-button Settings footer (**Upstream Update** |

## Key New Features & Technical Improvements

### 1. Single-Window UI & Desktop Ergonomics

- **Compact Unified Window (`940 × 590`)**: Consolidates Overview, Battery, Tuning, Fans, Lighting, Games, Overlay, and Settings into one clean sidebar-driven window, with click-outside auto-hide disabled.
- **Standard Desktop Window Behavior**: Removes forced always-on-top (`Topmost`) and screen-edge position clamping during dragging, allowing normal z-order stacking behind other windows and partial off-screen placement.
- **Redesigned Predator-Style App Icon**: Replaces `appicon.ico` with a custom obsidian metallic shield and glowing cyan Predator crest (7 transparent resolutions from `16×16` to `256×256`).
- **Battery GPU Mode Switching Unlocked**: Sets `DisableGpuModeOnBattery` to `false` by default (matching official PredatorSense; the optional battery lock toggle remains in Settings).
- **Dual Update Channels**: Defaults automatic update checking to **Never**, separates **Upstream Update** from **Custom Edition Update**, and shows a subtle green unread dot on Settings that clears as soon as you open Settings.

### 2. Full English & Simplified Chinese Bilingual Support (Instant Switching)

- Streamlined **English (`en-US`)** and **Simplified Chinese (`zh-CN`)** localization with uniform CJK font weights and a one-click `EN / 中文` toggle in the top-right title bar.
- **Zero-Residue Live Refresh (`v3.4.8.1`)**: Switching languages immediately refreshes both static XAML labels and dynamic code-behind views (Battery telemetry rows, inline `ComboBoxItem` dropdown headers such as Tuning `Performance Mode`, Fan profiles, Game library banners, and Overlay slots) without double layout passes or background-thread culture lag.
- Fully localizes Lighting Studio effects, Effect Gallery categories, typing overlays, animation templates, GPU MUX dialogs, and Cover Logo mode names (`Follow Power Mode` / `跟随性能模式`, `STATIC`, `BREATHING`, `NEON`, etc.).

### 3. PHN16-72 Hardware, Cooling & Lighting Enhancements

- **Above-Factory Custom Fan Curves on PHN16-72 (`v3.4.8` + `v3.4.8.1`)**: Incorporates upstream `v3.4.8`'s Compal ROM-boosted custom fan curve support (`CompalFanBoost` / `RomCurve`) and 3-step **Fan Response** (`Fast` / `Balanced` / `Smooth`), combined with our custom **independent Left (CPU) / Right (GPU) Auto & Max** toggles and **Quiet / Eco Auto safety lock**.
- **Built-in vs. External Keyboard Lighting Isolation**: Distinguishes the laptop's internal `ACPI#` keyboard from external USB/Bluetooth keyboards so external typing does not wake the laptop's backlight or cover logo.
- **30s Idle Auto-Off & Cover Logo Sync**: Automatically dims the built-in keyboard backlight after 30 seconds of idle time and wakes on built-in key press, syncing with the rear Cover Logo when `AcerLightingService` is installed.
- **Sleep / Resume HID Reconnect & Anti-Black Self-Heal**: Forces a clean HID transport reconnect on system resume and automatically restores default cyan (`#00AEC7`) if 4-zone static RGB turns all-black (`#000000`) while brightness > 0.
- **Lighting Studio Upgrades (`v3.4.8`)**: Dedicated keyboard & auxiliary lighting On/Off toggles, independent software effects for light bars, 4-color palettes, and Darfon cover-logo support.

### 4. CPU, Memory & Codebase Optimizations

- **75% Lower Lighting Loop CPU Usage on 4-Zone Keyboards**: `UnifiedLightingEngine` caps its render loop to the active sink's `MaxTargetFps` (`15 FPS` on PHN16-72's 4-zone keyboard instead of spinning at `60 FPS` and dropping 75% of frames).
- **Lighter UI Preview & Polling Overhead**: Keeps preview timers at `Background` priority and prevents unnecessary game-cover reloads on refresh.
- **Aggressive Tray Memory Reclaim**: Unloads the active embedded page when hidden to tray, clears artwork/color-wheel/thumbnail caches, runs LOH compaction + working-set trim, and enables `TieredCompilation`, `TieredPGO`, `ServerGarbageCollection=false`, and `RetainVMGarbageCollection=false`.

## Hardware & Firmware Experiments Performed

All findings below were measured directly on a physical **PHN16-72 (`BIOS V1.16` / `EC 1.14`)**:

1. **Factory PredatorSense 5-Mode RPM Baseline**:
   - **Turbo**: CPU `2027 RPM` (41°C) / GPU `1785 RPM` (27°C)
   - **Performance**: CPU `2040 RPM` / GPU `1785 RPM`
   - **Balanced**: CPU `1863 RPM` / GPU `1477 RPM`
   - **Quiet / Eco**: CPU `1863 RPM` / GPU `1470 RPM` (NVIDIA Whisper Mode ON, manual fan control disabled)
2. **Direct Acer WMI Fan Speed Probe (PowerShell)**: After completely uninstalling PredatorSense and all Acer services, `root\WMI` `AcerGamingFunction` (`SetGamingFanBehavior` / `SetGamingFanSpeed`) was tested step-by-step:
   - Before test (Auto): `CPU 2040 RPM / GPU 1775 RPM`
   - WMI `20%`: `CPU 3225 RPM / GPU 2803 RPM`
   - WMI `50%`: `CPU 4615 RPM / GPU 4225 RPM`
   - Restored Auto (< 40°C): `CPU 0 RPM / GPU 0 RPM`
   - **Conclusion**: On Compal 8051 EC boards, fan boost acts strictly as an **upward headroom boost** above the ROM curve — which is exactly how `v3.4.8`'s new PHN16-72 ROM-boosted custom fan curves work safely without lowering fans below the EC's thermal floor.
3. **Clean Standalone Service-Free Verification**: Verified performance modes, 4-zone RGB, sleep/resume reconnect, and external keyboard isolation with `PredatorSense`, `PSAgentSvc`, `PSSvc`, and `AcerLightingService` completely removed and Windows 11 Dynamic Lighting turned off.

## Known Limitations (What Does Not Work)

> The limitations below are dictated by motherboard EC firmware design or removed Acer services rather than software bugs:

- **Custom Fan Curves on Compal 8051 EC (PHN16-72) Are Above-Factory Only**: Because the thermal fan table is stored in read-only EC ROM (`MOVC A, @A+DPTR`), `v3.4.8+` custom curves can boost fan speed **above** the factory ROM baseline (requires **BIOS V1.20 / EC 1.15** and Administrator privileges; older EC revisions such as `EC 1.14` safely fall back to manual 0%–100% fan boost sliders), but cannot force speeds below the EC's built-in minimum curve.
- **Quiet Mode RPM Without Acer Services (PHN16-72)**: Without official `PSAgentSvc`, the Compal EC stays on its default ROM baseline (`~2027 / 1785 RPM` at ≥40°C, `0 RPM` below ~40°C) instead of switching to the factory `1863 / 1470 RPM` Quiet curve.
- **No Rear Cover Logo Control After Uninstalling Official PredatorSense**: `AcerECLogoLED Device` relies on Acer's `AcerLightingService`. If official PredatorSense is fully uninstalled, only the 4-zone keyboard RGB remains controllable.
- **No Per-Key RGB Support**: Intended for 4-zone RGB keyboards on PHN16-72.

## Getting Started

1. Install the [.NET 10 Desktop Runtime (x64)](https://www.google.com/search?q=https%3A%2F%2Fdotnet.microsoft.com%2Fdownload%2Fdotnet%2F10.0) on Windows 10/11 (x64).
2. Download the latest **`v3.4.8.1`** build from the **Releases** page (or GitHub Actions `CI` artifacts) and place `PreySense.exe` in a writable folder.
3. Close or uninstall official Acer PredatorSense before launching PreySense (if you want rear lid logo control, keep `AcerLightingService` running).
4. Run `PreySense.exe` as **Administrator** for full WMI tuning, ROM-boosted custom fan curves, and hardware diagnostics.

## Build from Source

Requirements: Windows 10/11 x64, PowerShell, and the [.NET 10 SDK](https://www.google.com/search?q=https%3A%2F%2Fdotnet.microsoft.com%2Fdownload%2Fdotnet%2F10.0).

```
# Run from the repository root to build portable dist\PreySense.exe
powershell -ExecutionPolicy Bypass -File .\tools\Prepare-ReleaseAssets.ps1
```

<a id="简体中文"></a>

# 简体中文

## 关于本分支与 AI 协同设计

- **上游项目**：本仓库 Fork 自 [hammadzaigham/PreySense](https://github.com/hammadzaigham/PreySense)（已由 `v3.4.5` 完整融合升级至 **`v3.4.8`**，沿用上游 `GPL-3.0` 开源协议）。
- **AI 协同设计**：本定制版的单窗口 UI 重构、常规桌面窗口交互、PHN16-72 硬件与灯光协议修复、中英双语本地化、WMI/EC 实机实验以及 CPU/内存优化，均由 **Google Gemini** 协同设计与实现，并在实机 **Acer Predator Helios Neo 16 (PHN16-72)** 上完成多轮构建与验证。

## 版本演进总结（`v3.4.5` 定制版 → `v3.4.8.1`）

- **`v3.4.8.1`（当前最新 — 融合上游 `v3.4.8` + 语言切换彻底修复）**：
   - **完整吸收上游 `v3.4.5 → v3.4.8` 更新**：为 **PHN16-72**（同步支持 PH16-72 / PT314-51s）解锁**超原厂上限的 ROM 提速自定义风扇曲线**、WMI 固定风扇加速滑块、全新三档**风扇响应**（快速 / 均衡 / 平滑）、键盘与辅助灯效独立开关、灯条独立软件动效、四色调色板、Darfon 顶盖 Logo 支持、原生内置键盘唤醒隔离、开机 GPU 状态更快恢复以及游戏封面缓存优化。
   - **彻底修复中英文切换残留与卡顿**：修复切换 `EN / 中文` 后动态内容卡在旧语言的问题——电池页动态数据行（`电池损耗` / `空闲` / `从未`）、调校页 `性能模式` 下拉框、风扇配置项、游戏库状态栏及悬浮窗槽位标签全部即时刷新；消除重复的全树属性通知并同步后台线程 `DefaultThreadCurrentUICulture`，切换丝滑无卡顿。
   - **精简云端自动编译**：移除上游多余的 `ci.yml` / `release.yml`，统一为单一 **`CI`** 工作流（`auto-build.yml`），推送代码自动编译便携版 `PreySense.exe`。
- **`v3.4.5.x`（历史定制特性 — 全部完整保留）**：
   - `940 × 590` 单窗口侧边栏布局、常规桌面层级与屏幕外自由拖动、定制黑曜石盾牌图标、极简中英双语与右上角一键切换、独立左（CPU）/ 右（GPU）自动/最大风扇按钮、安静/节能模式自动风扇安全锁、30 秒无操作自动熄灯与顶盖 Logo 联动、休眠唤醒 HID 重连与防全黑自愈、双通道更新（默认 `从不` + 绿点即看即消），以及四区灯效 CPU 占用降低 75%。

## 适配机型与实机验证环境

本分支专门针对 **Acer Predator Helios Neo 16 (PHN16-72)** 实机调优与测试（其他使用 Acer WMI 和 `AcerLightingService` 的 Predator 与 Nitro 笔记本同样可参考使用）：

| 项目 | 实机验证硬件 / 环境 |
| --- | --- |
| 机型 / 主板 | **Acer Predator PHN16-72** (`EQE_RTX` / Compal 仁宝 `JH63T` / `JH83T`) |
| BIOS / EC 固件 | `V1.16` / `1.14`（仁宝 Compal ENE 8051 EC） |
| 处理器 / 显卡 | Intel Core i5-14500HX / Intel UHD Graphics + NVIDIA GeForce RTX 4060 Laptop GPU |
| 操作系统 / 运行时 | Windows 11 家庭版 23H2 (x64) / .NET 10 Desktop Runtime |
| 灯光硬件 | 四分区 RGB 键盘（`ENEK5130`）+ 顶盖 Predator Logo RGB 灯（`AcerECLogoLED Device`） |
| 风扇布局 | 左侧 = CPU 风扇 / 右侧 = GPU 风扇（支持独立 Auto / Max WMI 控制 + ROM 提速自定义曲线） |

## 界面与操作方式对比（定制版 vs. 原版 PreySense v3.4.8）

| 对比维度 | 上游原版 PreySense v3.4.8 | 本定制版（`v3.4.8.1`） |
| --- | --- | --- |
| **窗口架构** | 窄条主界面，点击各项功能会弹出 7 个独立子窗口（电池、调校、风扇、灯光、游戏、浮窗、设置） | **统一单窗口（`940 × 590`）** + 左侧 `154px` 导航栏，所有页面内嵌显示，告别杂乱弹窗 |
| **窗口层级与拖动** | 强制置顶（`Topmost`）、点击窗口外部自动隐藏，且被严格锁死在屏幕边界内无法拖出 | **常规桌面窗口体验**：取消强制置顶，其他软件可正常覆盖在它上面；解除屏幕边缘限制，支持像系统文件夹一样拖到屏幕边缘外只露出一半 |
| **语言支持** | 设置页内多语种下拉切换 | 精简保留 **简体中文（`zh-CN`）与英文（`en-US`）双语**，并在**标题栏右上角提供一键 `EN / 中文` 无卡顿实时切换** |
| **风扇控制** | 统一自动 / 最大 / 自定义 | 在保留 `v3.4.8` PHN16-72 自定义曲线的基础上，新增**独立左（CPU）/ 右（GPU）自动与最大切换**，以及**安静/节能模式自动锁定与提示条** |
| **检查更新机制** | 每日自动检查原作者更新 | 默认改为 **从不（Never）**；设置页底部三按钮（**原作者更新** |

## 核心新增功能与技术改进

### 1. 单窗口界面重构与桌面交互优化

- **紧凑一体化单窗口（`940 × 590`）**：将主页、电池、调校、风扇、灯光、游戏、浮窗、设置全部整合进统一的侧边栏导航窗口，关闭点击外部自动隐藏。
- **常规桌面窗口行为**：移除强制置顶（`Topmost`）及拖动时的屏幕边缘位置钳制，允许其他窗口正常覆盖，也可自由拖动至屏幕边缘外半隐藏。
- **全新 Predator 风格应用图标**：替换 `appicon.ico` 为黑曜石金属盾徽 + 发光青色掠夺者纹章（包含 `16×16` 至 `256×256` 共 7 档透明底分辨率）。
- **解锁电池模式显卡切换**：将 `DisableGpuModeOnBattery` 默认设为 `false`（与官方 PredatorSense 一致，离电时仍可切换显卡模式，设置页保留手动锁定开关）。
- **双通道更新入口**：自动检查更新默认设为 **从不**，明确区分 **原作者更新** 与 **本项目更新（定制版）**，并在发现未读更新时于侧边栏设置图标显示绿点，打开设置页自动消除。

### 2. 完整中英文双语本地化与即时无残留切换

- 精简保留 **简体中文（`zh-CN`）** 与 **英文（`en-US`）** 双语，统一中文字重排版，窗口右上角一键 `EN / 中文` 实时切换。
- **零残留丝滑切换（`v3.4.8.1`）**：修复切换语言后部分动态控件卡在旧语言的问题（包括电池页所有动态数据行、调校页内联 `ComboBoxItem` 性能模式下拉框、风扇配置项、游戏库状态栏及悬浮窗槽位标签），并消除重复全树刷新与后台线程区域延迟。
- 完整汉化灯光工作室特效、效果库分类、打字叠加层、动画模板、显卡切换弹窗与顶盖 Logo 模式名（`跟随性能模式`、`静态`、`呼吸`、`霓虹` 等）。

### 3. PHN16-72 硬件、散热与灯光专项增强

- **PHN16-72 超原厂上限自定义风扇曲线（`v3.4.8` + `v3.4.8.1`）**：完整融合上游 `v3.4.8` 的仁宝 ROM 提速自定义曲线（`CompalFanBoost` / `RomCurve`）与三档**风扇响应**（快速 / 均衡 / 平滑），同时保留定制版的**独立左（CPU）/ 右（GPU）自动与最大风扇控制**以及**安静 / 节能模式自动安全锁**。
- **内置键盘与外接键盘灯光隔离**：精准区分笔记本内置 `ACPI#` 键盘与外接 USB / 蓝牙键盘，外接键盘打字不会误唤醒笔记本自带背光或顶盖 Logo。
- **30 秒无操作自动熄灯与顶盖 Logo 联动**：内置键盘 30 秒无操作自动熄灭背光，按下内置键盘按键即时唤醒（若系统保留 `AcerLightingService`，顶盖 Logo 同步联动）。
- **休眠 / 睡眠唤醒 HID 重连与防全黑自愈**：系统唤醒时强制重连键盘灯效 HID 通道；若四区静态背光在亮度 > 0 时异常全黑（`#000000`），自动恢复默认青色（`#00AEC7`）。
- **灯效升级（`v3.4.8`）**：新增键盘与辅助灯效独立开关、灯条独立软件动效、四色调色板及 Darfon 顶盖 Logo 支持。

### 4. CPU、内存与代码精简优化

- **四分区键盘渲染线程 CPU 占用降低 75%**：`UnifiedLightingEngine` 自动将渲染循环帧率封顶至活跃硬件上限（PHN16-72 四分区键盘为 `15 FPS`），不再以 `60 FPS` 空转丢帧。
- **降低 UI 预览与后台轮询开销**：灯光与效果库缩略图定时器维持 `Background` 优先级，并避免游戏库刷新时重复重载封面。
- **托盘常驻深度内存回收**：隐藏到托盘时卸载当前内嵌页面视觉树，清理游戏封面 / 色轮 / 缩略图缓存，执行 LOH 压缩与工作集裁剪，并启用 `TieredCompilation`、`TieredPGO`、`ServerGarbageCollection=false` 与 `RetainVMGarbageCollection=false`。

## 实机硬件与固件实验记录

以下全部数据均在实机 **PHN16-72（`BIOS V1.16` / `EC 1.14`）** 上直接测得：

1. **原厂 PredatorSense 五档模式转速基线**：
   - **极速（Turbo）**：CPU `2027 RPM`（41°C）/ GPU `1785 RPM`（27°C）
   - **性能（Performance）**：CPU `2040 RPM` / GPU `1785 RPM`
   - **平衡（Balanced）**：CPU `1863 RPM` / GPU `1477 RPM`
   - **安静 / 节能（Quiet / Eco）**：CPU `1863 RPM` / GPU `1470 RPM`（开启 NVIDIA Whisper Mode，禁用手动风扇控制）
2. **Acer 官方 WMI 风扇接口阶梯实测（PowerShell）**： 在彻底卸载原厂 PredatorSense 及全部 Acer 服务后，直接通过 PowerShell 调用 `root\WMI` `AcerGamingFunction`（`SetGamingFanBehavior` / `SetGamingFanSpeed`）：
   - 测试前（自动）：`CPU 2040 RPM / GPU 1775 RPM`
   - WMI 设定 `20%`：`CPU 3225 RPM / GPU 2803 RPM`
   - WMI 设定 `50%`：`CPU 4615 RPM / GPU 4225 RPM`
   - 恢复自动（温度 < 40°C）：`CPU 0 RPM / GPU 0 RPM`
   - **实验结论**：在仁宝（Compal 8051）EC 主板上，风扇提速本质上是 ROM 曲线之上的**向上提速偏置**——这与 `v3.4.8` 新增的 PHN16-72 ROM 提速自定义曲线原理完全一致，可在不低于 EC 安全底线的前提下实现更高转速自定义。
3. **无原厂服务纯净环境验证**： 在完全卸载 `PredatorSense`、`PSAgentSvc`、`PSSvc`、`AcerLightingService` 并关闭 Windows 11 动态光效的纯净环境下，完整验证了性能模式切换、四区 RGB 灯光、休眠唤醒重连及外接键盘隔离功能。

## 已知限制与不可用功能（请务必阅读）

> 以下限制来源于主板 EC 固件设计或卸载原厂服务后的系统依赖，并非软件 Bug：

- **仁宝 8051 EC 主板（PHN16-72）自定义曲线仅支持“高于原厂基线”的提速**：温控风扇表写死在主板只读 EC ROM（`MOVC A, @A+DPTR`）中，`v3.4.8+` 需升级至 **BIOS V1.20 / EC 1.15** 并以管理员权限运行才会在平衡 / 性能 / 极速模式解锁曲线图（`EC 1.14` 等旧固件会出于安全自动回退为 0%–100% 手动提速滑块），但无法将转速压低至 EC 默认底线以下。
- **完全卸载原厂服务后，PHN16-72 安静模式转速高于原厂**：缺少官方 `PSAgentSvc` 时，仁宝 EC 会维持默认 ROM 基线曲线（≥40°C 约 `2027 / 1785 RPM`，<40°C 自动 `0 RPM` 停转），而非原厂安静档的 `1863 / 1470 RPM`。
- **彻底卸载原厂 PredatorSense 后无顶盖 Logo 灯控制**：`AcerECLogoLED Device` 依赖原厂 `AcerLightingService`；若已彻底卸载原厂套件，仅保留四分区键盘 RGB 控制。
- **不支持单键独立 RGB（Per-Key RGB）**：仅面向 PHN16-72 四分区 RGB 键盘设计。

## 快速开始

1. 在 Windows 10/11 (x64) 上安装 [.NET 10 Desktop Runtime (x64)](https://www.google.com/search?q=https%3A%2F%2Fdotnet.microsoft.com%2Fdownload%2Fdotnet%2F10.0)。
2. 前往 **Releases** 页面（或 GitHub Actions `CI` 产物）下载最新 **`v3.4.8.1`** 版本的 `PreySense.exe`，放到任意可写目录。
3. 运行 PreySense 前请关闭或卸载官方 Acer PredatorSense（如需控制顶盖 Logo 灯，请保持 `AcerLightingService` 服务运行）。
4. 建议以**管理员身份**运行 `PreySense.exe`，以启用完整的 WMI 调校、ROM 自定义风扇曲线与硬件诊断功能。

## 从源码编译

环境要求：Windows 10/11 x64、PowerShell 与 [.NET 10 SDK](https://www.google.com/search?q=https%3A%2F%2Fdotnet.microsoft.com%2Fdownload%2Fdotnet%2F10.0)。

```
# 在仓库根目录运行，编译生成便携版 dist\PreySense.exe
powershell -ExecutionPolicy Bypass -File .\tools\Prepare-ReleaseAssets.ps1
```

## Acknowledgments / 开源致谢

- Upstream project / 上游核心项目：[hammadzaigham/PreySense](https://github.com/hammadzaigham/PreySense)
- Lighting engine & effects / 灯光引擎与特效库：[RaptorSense](https://www.google.com/search?q=https%3A%2F%2Fgithub.com%2Faaronparayil%2FRaptorSense) (`GPL-3.0-or-later`)
- See [THIRD_PARTY_NOTICES.md](https://www.google.com/search?q=THIRD_PARTY_NOTICES.md) and [LICENSE](https://www.google.com/search?q=LICENSE) for full upstream attributions / 完整开源许可与第三方致谢请见对应文件。