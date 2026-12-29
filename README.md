<div align="center">

<img src="PreySense.Frontend/appicon.ico" alt="PreySense PHN16-72 Edition" width="76" height="76">

# PreySense (PHN16-72 Custom Edition)

<p> <a href="https://github.com/nihaoyasvg/PreySense/releases/latest"><img src="https://img.shields.io/github/v/release/nihaoyasvg/PreySense?label=Release" alt="Latest release"></a> <img src="https://img.shields.io/badge/Co--designed%20with-Google%20Gemini-8E75B2?logo=googlegemini&logoColor=white" alt="Co-designed with Google Gemini"> <img src="https://img.shields.io/badge/Windows-10%20%2F%2011-0078D4" alt="Windows 10 / 11"> <img src="https://img.shields.io/badge/.NET-10-512BD4" alt=".NET 10"> <a href="LICENSE"><img src="https://img.shields.io/github/license/nihaoyasvg/PreySense" alt="License"></a> </p>

**A lightweight, resizable single-window customization of**[**PreySense**](https://github.com/hammadzaigham/PreySense)**tailored for the Acer Predator Helios Neo 16 (PHN16-72).**

<a href="#english">English</a> · <a href="#简体中文">简体中文</a> · <a href="https://github.com/nihaoyasvg/PreySense/releases">发行版 / Releases</a>

<img src="pics/Dashboard.png" alt="PreySense PHN16-72 Custom Edition Dashboard" width="680">

</div>

<a id="english"></a>

# English

## About This Fork & AI Co-Design

- **Upstream Project**: Forked from [hammadzaigham/PreySense](https://github.com/hammadzaigham/PreySense) (based on the final C# / .NET 10 `v3.4.8.5` architecture).
- **AI Co-Design**: The single-window UI redesign, desktop window ergonomics, 3-level embedded Settings navigation, PHN16-72 hardware & lighting protocol fixes, bilingual localization, WMI/EC experiments, and CPU/memory optimizations in this fork were co-designed and implemented with **Google Gemini**, then iteratively built and verified on a physical **Acer Predator Helios Neo 16 (PHN16-72)**.

## Target Hardware & Verified Environment

This fork is specifically tuned and tested for the **Acer Predator Helios Neo 16 (PHN16-72)** (other Predator and Nitro laptops using Acer WMI and `AcerLightingService` may also benefit):

| Component | Verified Hardware / Environment |
| --- | --- |
| Laptop / Motherboard | **Acer Predator PHN16-72** (`EQE_RTX` / Compal `JH63T` / `JH83T`) |
| BIOS / EC Firmware | `V1.20` / `1.15` (also tested on `V1.16` / `1.14`, Compal ENE 8051 EC) |
| CPU / GPU | Intel Core i5-14500HX / Intel UHD Graphics + NVIDIA GeForce RTX 4060 Laptop GPU |
| OS / Runtime | Windows 11 Home 23H2 (x64) / .NET 10 Desktop Runtime |
| Lighting Hardware | 4-Zone RGB Keyboard (`ENEK5130`) + Rear Lid Predator Logo RGB (`AcerECLogoLED Device`) |
| Fan Layout | Left = CPU Fan / Right = GPU Fan (independent Auto / Max WMI control) |

## UI & Workflow Differences (Custom Edition vs. Upstream)

| Area | Upstream | Custom Edition |
| --- | --- | --- |
| **Window Architecture** | Compact main strip that launches separate pop-out windows (Battery, Tuning, Fans, Lighting, Games, Overlay, Settings, Diagnostics, Hotkeys, Personalization) | **Unified resizable single window** (default `940 × 590`, min `820 × 520`) with a left sidebar switcher and **3-level embedded Settings navigation** (Hardware Diagnostics, Hotkeys, and Personalization open inline with a top-left Back button — zero pop-out clutter) |
| **Window Controls & Dragging** | Fixed size (`NoResize`), forced `Topmost`, click-outside auto-hide flyout behavior, and strict monitor-edge clamping | **Standard desktop window experience**: drag any of the 4 edges or 4 corners to resize like File Explorer, top-right **Maximize / Restore** button + title-bar double-click toggle, `Topmost` removed, and free dragging without edge clamping |
| **Theme & Language** | Defaults to dark/graphite theme; multi-language selector in Personalization | Defaults to **Light** theme out of the box; streamlined **Simplified Chinese (`zh-CN`) & English (`en-US`)** with an instant **`EN / 中文` toggle in the top-right title bar** (redundant language dropdown removed from Personalization) |
| **Fan Control** | Auto, Max, and Custom (supports custom fan curves) | Independent Left (CPU) / Right (GPU) Auto & Max toggles; **Eco and Quiet modes unlock Custom fan curves** while keeping only **Max** greyed out; custom fan curves verified on **`BIOS V1.20 / EC 1.15`** (older `EC 1.14` falls back to manual boost sliders) |

## Key New Features & Technical Improvements

### 1. Single-Window UI & Desktop Ergonomics

- **Resizable Unified Window (`940 × 590`, min `820 × 520`)**: Consolidates Overview, Battery, Tuning, Fans, Lighting, Games, Overlay, and Settings into one clean sidebar-driven window with click-outside auto-hide disabled. Drag any of the 4 edges or 4 corners to resize, or use the top-right **Maximize / Restore** button (and double-click title bar).
- **3-Level Embedded Settings Navigation**: Clicking **Open** on **Hardware Diagnostics**, **Hotkeys**, or **Personalization** opens that page embedded directly inside Settings (Level 1: sidebar `Settings` → Level 2: Settings home → Level 3: sub-page with a top-left `‹ Back` button), eliminating oversized pop-up windows.
- **Standard Desktop Window Behavior**: Removes forced always-on-top (`Topmost`) and screen-edge position clamping during dragging, allowing normal z-order stacking behind other windows and partial off-screen placement.
- **Light Theme by Default & Cleaner Preferences**: Sets the default theme to **Light** (`ApplicationTheme.Light`), removes the redundant **Language** selector from Personalization, and removes the **Disable GPU mode on battery** lock option so GPU mode switching is always accessible without extra clutter.
- **Redesigned Predator-Style App Icon**: Replaces `appicon.ico` with a custom obsidian metallic shield and glowing cyan Predator crest (7 transparent resolutions from `16×16` to `256×256`).
- **Clear Upstream vs. Fork Update Links**: Defaults automatic update checking to **Never**, clearly separates **Upstream Update** from **Custom Edition Update** in Settings with an unread green indicator dot that auto-dismisses on visit.

### 2. Full English & Simplified Chinese Bilingual Support

- Adds complete **Simplified Chinese (`zh-CN`)** localization alongside **English (`en-US`)**, with uniform CJK font weights and a one-click `EN / 中文` toggle in the top-right title bar.
- **Instant, Zero-Residue Live Switching**: Switching languages immediately refreshes both static XAML labels and dynamic code-behind views (Battery telemetry rows, inline `ComboBoxItem` dropdown headers such as Tuning `Performance Mode`, Fan profiles, Settings sub-page headers, Game library banners, and Overlay slots) without double layout passes or background-thread culture lag.
- Fully localizes Lighting Studio effects, Effect Gallery categories, typing overlays, animation templates, GPU MUX dialogs, and Cover Logo modes (`Follow Power Mode` / `跟随性能模式`, `STATIC`, `BREATHING`, `NEON`, etc.).

### 3. PHN16-72 Hardware, Cooling & Lighting Enhancements

- **Custom Fan Curves in All Modes (Max Disabled in Eco & Quiet)**: Supports upstream ROM-boosted custom fan curves on verified firmware (`BIOS V1.20 / EC 1.15`) with **Temperature Hysteresis** and 3-step **Fan Response** (`Fast` / `Balanced` / `Smooth`). **Eco** and **Quiet** modes now allow both **Auto** and **Custom** fan curves while keeping only **Max** greyed out; older EC revisions (`EC 1.14`) automatically fall back to 0%–100% manual fan boost sliders alongside independent Left (CPU) / Right (GPU) Auto & Max WMI controls.
- **Built-in vs. External Keyboard Lighting Isolation**: Distinguishes the laptop's internal `ACPI#` keyboard from external USB/Bluetooth keyboards, preventing external typing from waking the laptop's backlight or cover logo.
- **30s Idle Auto-Off & Cover Logo Sync**: Automatically dims the built-in keyboard backlight after 30 seconds of idle time and wakes on built-in key press (also syncs with the rear Cover Logo when `AcerLightingService` is installed).
- **Sleep / Resume HID Reconnect & Anti-Black Self-Heal**: Forces a clean HID transport reconnect on system resume and automatically restores default cyan (`#00AEC7`) if 4-zone static RGB turns all-black (`#000000`) while brightness > 0.
- **Lighting Upgrades**: Dedicated keyboard & auxiliary lighting On/Off toggles, independent light-bar software effects, 4-color palettes, Darfon cover-logo support, immediate render-thread wake on mode change, and dynamic mode-name matching for **Sync with Keyboard**.

### 4. CPU, Memory & Codebase Optimizations

- **75% Lower Lighting Loop CPU Usage on 4-Zone Keyboards**: `UnifiedLightingEngine` caps its render loop to the active sink's `MaxTargetFps` (`15 FPS` on PHN16-72's 4-zone keyboard instead of spinning at `60 FPS` and dropping 75% of frames).
- **Lighter UI Preview & Polling Overhead**: Keeps preview and thumbnail timers at `Background` priority and avoids redundant game-cover reloads on refresh.
- **Aggressive Tray Memory Reclaim**: Unloads the active embedded page when hidden to tray, clears artwork/color-wheel/thumbnail caches, runs LOH compaction + working-set trim, and enables `TieredCompilation`, `TieredPGO`, `ServerGarbageCollection=false`, and `RetainVMGarbageCollection=false`.

## Hardware & Firmware Experiments Performed

All findings below were measured directly on a physical **PHN16-72 (`BIOS V1.16 / EC 1.14` and `BIOS V1.20 / EC 1.15`)**:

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
   - **Conclusion**: On Compal 8051 EC boards, WMI fan speed percentage acts strictly as an **upward headroom boost** above the ROM curve — it cannot lower fan speed below the EC's default curve.
3. **BIOS V1.20 / EC 1.15 Upgrade Verification**: Upgrading from `V1.16 / EC 1.14` to **`V1.20 / EC 1.15`** unlocked native PHN16-72 custom fan curves (`FanCurveWindow` ROM-boosted RPM curve editor).
4. **Clean Standalone Service-Free Verification**: Verified performance modes, 4-zone RGB, sleep/resume reconnect, and external keyboard isolation with `PredatorSense`, `PSAgentSvc`, `PSSvc`, and `AcerLightingService` completely removed and Windows 11 Dynamic Lighting turned off.

## Known Limitations (What Does Not Work)

> The limitations below are dictated by motherboard EC firmware design or removed Acer services rather than software bugs:

- **Custom Fan Curves on Compal 8051 EC (PHN16-72) Boost Above Factory Only**: Thermal fan tables are stored in read-only EC ROM (`MOVC A, @A+DPTR`). Custom curves require **`BIOS V1.20 / EC 1.15`** and Administrator privileges, and can only boost **above** the EC ROM baseline (they cannot lower RPM below factory curves; older `EC 1.14` falls back to manual boost sliders).
- **Quiet Mode RPM Without Acer Services (PHN16-72)**: Without official `PSAgentSvc`, the Compal EC stays on its default ROM baseline (`~2027 / 1785 RPM` at ≥40°C, `0 RPM` below ~40°C) instead of switching to the factory `1863 / 1470 RPM` Quiet curve.
- **No Rear Cover Logo Control After Uninstalling Official PredatorSense**: `AcerECLogoLED Device` relies on Acer's `AcerLightingService`. If official PredatorSense is fully uninstalled, only the 4-zone keyboard RGB remains controllable.
- **No Per-Key RGB Support**: Intended for 4-zone RGB keyboards only.

## Getting Started

1. Install the [.NET 10 Desktop Runtime (x64)](https://www.google.com/search?q=https%3A%2F%2Fdotnet.microsoft.com%2Fdownload%2Fdotnet%2F10.0) on Windows 10/11 (x64).
2. Download the latest release from the **Releases** page and place `PreySense.exe` in a writable folder.
3. Close or uninstall official Acer PredatorSense before launching PreySense (if you want rear lid logo control, keep `AcerLightingService` running).
4. Run `PreySense.exe` as **Administrator** for full WMI tuning, fan control, and hardware diagnostics.

## Build from Source

Requirements: Windows 10/11 x64, PowerShell, and the [.NET 10 SDK](https://www.google.com/search?q=https%3A%2F%2Fdotnet.microsoft.com%2Fdownload%2Fdotnet%2F10.0).

```
# Run from the repository root to build portable dist\PreySense.exe
powershell -ExecutionPolicy Bypass -File .\tools\Prepare-ReleaseAssets.ps1
```

<a id="简体中文"></a>

# 简体中文

## 关于本分支与 AI 协同设计

- **上游项目**：本仓库 Fork 自 [hammadzaigham/PreySense](https://github.com/hammadzaigham/PreySense)（基于上游最后一个 C# / .NET 10 架构版本 `v3.4.8.5` 持续定制）。
- **AI 协同设计**：本定制版的单窗口 UI 重构、自由缩放与三级内嵌设置菜单、PHN16-72 硬件与灯光协议修复、中英双语本地化、WMI/EC 实机实验以及 CPU/内存优化，均由 **Google Gemini** 协同设计与实现，并在实机 **Acer Predator Helios Neo 16 (PHN16-72)** 上完成多轮构建与验证。

## 适配机型与实机验证环境

本分支专门针对 **Acer Predator Helios Neo 16 (PHN16-72)** 实机调优与测试（其他使用 Acer WMI 和 `AcerLightingService` 的 Predator 与 Nitro 笔记本同样可参考使用）：

| 项目 | 实机验证硬件 / 环境 |
| --- | --- |
| 机型 / 主板 | **Acer Predator PHN16-72** (`EQE_RTX` / Compal 仁宝 `JH63T` / `JH83T`) |
| BIOS / EC 固件 | `V1.20` / `1.15`（亦已验证 `V1.16` / `1.14`，仁宝 Compal ENE 8051 EC） |
| 处理器 / 显卡 | Intel Core i5-14500HX / Intel UHD Graphics + NVIDIA GeForce RTX 4060 Laptop GPU |
| 操作系统 / 运行时 | Windows 11 家庭版 23H2 (x64) / .NET 10 Desktop Runtime |
| 灯光硬件 | 四分区 RGB 键盘（`ENEK5130`）+ 顶盖 Predator Logo RGB 灯（`AcerECLogoLED Device`） |
| 风扇布局 | 左侧 = CPU 风扇 / 右侧 = GPU 风扇（支持独立 Auto / Max WMI 控制） |

## 界面与操作方式对比（定制版 VS 原版）

| 对比维度 | 上游原版 | 本定制版 |
| --- | --- | --- |
| **窗口架构** | 窄条主界面，点击各项功能会弹出多个独立子窗口（电池、调校、风扇、灯光、游戏、浮窗、设置、硬件诊断、快捷键、个性化） | **统一可缩放单窗口**（默认 `940 × 590`，最小 `820 × 520`），左侧边栏切换页面，设置内采用**三级内嵌菜单**（硬件诊断、快捷键、个性化全部内嵌显示并带左上角返回键，彻底告别弹窗） |
| **窗口缩放与拖动** | 固定尺寸不可缩放、强制置顶（`Topmost`）、点击窗口外部自动隐藏，且被锁死在屏幕边界内 | **常规桌面窗口体验**：像系统文件夹一样支持**拖拉四条边与四个角自由放大/缩小**，右上角新增**最大化 / 还原**按钮并支持**双击标题栏切换**；取消强制置顶与屏幕边缘限制 |
| **主题与语言** | 默认深色/石墨主题，个性化页包含多语言下拉框 | **默认启用浅色（Light）主题**；精简为 **简体中文（`zh-CN`）与英文（`en-US`）双语**，标题栏右上角一键 **`EN / 中文` 无卡顿实时切换**（已移除个性化页冗余的语言选项） |
| **风扇控制** | 自动、最大、自定义（支持自定义曲线） | 保留独立左（CPU）/ 右（GPU）自动与最大控制；**节能与安静模式现已解锁自定义风扇曲线**，仅将“最大”置灰禁用；已在 **`BIOS V1.20 / EC 1.15`** 实机验证自定义曲线（旧版 `EC 1.14` 自动回退为手动提速滑块） |

## 核心新增功能与技术改进

### 1. 单窗口界面重构与桌面交互优化

- **自由缩放一体化单窗口（默认 `940 × 590`，最小 `820 × 520`）**：将主页、电池、调校、风扇、灯光、游戏、浮窗、设置全部整合进统一的侧边栏导航窗口，关闭点击外部自动隐藏；支持像 Windows 文件夹一样拖拉四周边缘与四个角自由调整窗口大小，右上角提供**最大化 / 还原**按钮，双击标题栏也可快速切换。
- **设置页三级内嵌菜单**：点击设置页（二级菜单）中的 **硬件诊断**、**快捷键** 或 **个性化** 后，直接内嵌展开为三级页面，不再弹出占屏独立窗口；三级页面左上角配有 `‹ 返回` 按钮（再次点击左侧“设置”亦可直接返回二级菜单）。
- **常规桌面窗口行为**：移除强制置顶（`Topmost`）及拖动时的屏幕边缘位置钳制，允许其他窗口正常覆盖，也可自由拖动至屏幕边缘外半隐藏。
- **默认浅色主题与精简设置**：默认主题调整为**浅色（Light）**；移除“离电时禁用 GPU 模式切换”开关与个性化页中冗余的“语言”选项，界面更清爽。
- **全新 Predator 风格应用图标**：替换 `appicon.ico` 为黑曜石金属盾徽 + 发光青色掠夺者纹章（包含 `16×16` 至 `256×256` 共 7 档透明底分辨率）。
- **清晰区分原作者与定制版更新入口**：自动检查更新默认设为 **从不**，在设置页明确区分 **原作者更新** 与 **本项目更新（定制版）**，并支持未读绿点点开即消。

### 2. 完整中英文双语本地化

- 精简保留 **简体中文（`zh-CN`）** 与 **英文（`en-US`）** 双语，统一中文字重排版，并在窗口右上角提供一键 `EN / 中文` 实时切换。
- **零残留丝滑即时切换**：切换语言时同步刷新静态界面与动态代码生成内容（包括电池页动态数据行、调校页内联 `ComboBoxItem` 性能模式下拉框、风扇配置项、设置三级子页标题、游戏库状态栏及悬浮窗槽位标签），消除重复布局卡顿与后台线程区域延迟。
- 完整汉化灯光工作室特效、效果库分类、打字叠加层、动画模板、显卡切换弹窗与顶盖 Logo 模式名（`跟随性能模式`、`静态`、`呼吸`、`霓虹` 等）。

### 3. PHN16-72 硬件、散热与灯光专项增强

- **全模式自定义风扇曲线（节能/安静仅禁用“最大”）**：完整整合上游 ROM 提速自定义风扇曲线（已在 `BIOS V1.20 / EC 1.15` 实机解锁验证）、**温度滞后**与三档**风扇响应**（快速 / 均衡 / 平滑）；**节能与安静模式现已支持自动与自定义风扇曲线**，仅将“最大”及独立风扇的“最大”按钮置灰禁用。旧版 EC（如 `EC 1.14`）自动提供 0%–100% 手动风扇提速滑块，并保留左（CPU）/ 右（GPU）独立 Auto / Max WMI 控制。
- **内置键盘与外接键盘灯光隔离**：精准区分笔记本内置 `ACPI#` 键盘与外接 USB / 蓝牙键盘，外接键盘打字不再误唤醒笔记本自带背光或顶盖 Logo。
- **30 秒无操作自动熄灯与顶盖 Logo 联动**：内置键盘 30 秒无操作自动熄灭背光，按下内置键盘按键即时唤醒（若系统保留 `AcerLightingService`，顶盖 Logo 同步联动）。
- **休眠 / 睡眠唤醒 HID 重连与防全黑自愈**：系统唤醒时强制重连键盘灯效 HID 通道；若四区静态背光在亮度 > 0 时异常全黑（`#000000`），自动恢复默认青色（`#00AEC7`）。
- **灯效升级与协议修复**：支持键盘与辅助灯效独立开关、灯条独立软件动效、四色调色板、Darfon 顶盖 Logo 支持，切换灯效时立即唤醒渲染线程，并按模式名动态匹配 **与键盘同步**。

### 4. CPU、内存与代码精简优化

- **四分区键盘渲染线程 CPU 占用降低 75%**：`UnifiedLightingEngine` 自动将渲染循环帧率封顶至活跃硬件上限（PHN16-72 四分区键盘为 `15 FPS`），不再以 `60 FPS` 空转丢帧。
- **降低 UI 预览与后台轮询开销**：灯光预览、顶盖 Logo 预览及效果库缩略图定时器维持 `Background` 优先级，并避免游戏库刷新时重复重载封面。
- **托盘常驻深度内存回收**：隐藏到托盘时卸载当前内嵌页面视觉树，清理游戏封面 / 色轮 / 缩略图缓存，执行 LOH 压缩与工作集裁剪，并启用 `TieredCompilation`、`TieredPGO`、`ServerGarbageCollection=false` 与 `RetainVMGarbageCollection=false`。

## 实机硬件与固件实验记录

以下全部数据均在实机 **PHN16-72（`BIOS V1.16 / EC 1.14` 与 `BIOS V1.20 / EC 1.15`）** 上直接测得：

1. **原厂 PredatorSense 五档模式转速基线**：
   - **极速（Turbo）**：CPU `2027 RPM`（41°C）/ GPU `1785 RPM`（27°C）
   - **性能（Performance）**：CPU `2040 RPM` / GPU `1785 RPM`
   - **平衡（Balanced）**：CPU `1863 RPM` / GPU `1477 RPM`
   - **安静 / 节能（Quiet / Eco）**：CPU `1863 RPM` / GPU `1470 RPM`（开启 NVIDIA Whisper Mode，禁用手动风扇控制）
2. **Acer 官方 WMI 风扇接口阶梯实测（PowerShell）**：在彻底卸载原厂 PredatorSense 及全部 Acer 服务后，直接通过 PowerShell 调用 `root\WMI` `AcerGamingFunction`（`SetGamingFanBehavior` / `SetGamingFanSpeed`）：
   - 测试前（自动）：`CPU 2040 RPM / GPU 1775 RPM`
   - WMI 设定 `20%`：`CPU 3225 RPM / GPU 2803 RPM`
   - WMI 设定 `50%`：`CPU 4615 RPM / GPU 4225 RPM`
   - 恢复自动（温度 < 40°C）：`CPU 0 RPM / GPU 0 RPM`
   - **实验结论**：在仁宝（Compal 8051）EC 主板上，WMI 风扇百分比仅为 ROM 曲线之上的**向上提速偏置**，无法用于将转速压低到 EC 默认曲线以下。
3. **BIOS V1.20 / EC 1.15 升级验证**：从 `V1.16 / EC 1.14` 升级至 **`V1.20 / EC 1.15`** 后，成功解锁 PHN16-72 原生高于出厂基线的自定义风扇曲线编辑器。
4. **无原厂服务纯净环境验证**：在完全卸载 `PredatorSense`、`PSAgentSvc`、`PSSvc`、`AcerLightingService` 并关闭 Windows 11 动态光效的纯净环境下，完整验证了性能模式切换、四区 RGB 灯光、休眠唤醒重连及外接键盘隔离功能。

## 已知限制与不可用功能（请务必阅读）

> 以下限制来源于主板 EC 固件设计或卸载原厂服务后的系统依赖，并非软件 Bug：

- **仁宝 8051 EC 主板机型（如 PHN16-72）自定义曲线仅支持高于原厂提速**：温控风扇表写死在主板只读 EC ROM（`MOVC A, @A+DPTR`）中，需 **`BIOS V1.20 / EC 1.15`** 且管理员权限解锁，仅能在出厂曲线之上向上提速，无法将转速压低到出厂基线以下（旧版 `EC 1.14` 自动回退为手动提速滑块）。
- **完全卸载原厂服务后，PHN16-72 安静模式转速高于原厂**：缺少官方 `PSAgentSvc` 时，仁宝 EC 会维持默认 ROM 基线曲线（≥40°C 约 `2027 / 1785 RPM`，<40°C 自动 `0 RPM` 停转），而非原厂安静档的 `1863 / 1470 RPM`。
- **彻底卸载原厂 PredatorSense 后无顶盖 Logo 灯控制**：`AcerECLogoLED Device` 依赖原厂 `AcerLightingService`；若已彻底卸载原厂套件，仅保留四分区键盘 RGB 控制。
- **不支持单键独立 RGB（Per-Key RGB）**：仅面向四分区 RGB 键盘机型设计。

## 快速开始

1. 在 Windows 10/11 (x64) 上安装 [.NET 10 Desktop Runtime (x64)](https://www.google.com/search?q=https%3A%2F%2Fdotnet.microsoft.com%2Fdownload%2Fdotnet%2F10.0)。
2. 前往 **Releases** 页面下载最新版本，将 `PreySense.exe` 放到任意可写目录。
3. 运行 PreySense 前请关闭或卸载官方 Acer PredatorSense（如需控制顶盖 Logo 灯，请保持 `AcerLightingService` 服务运行）。
4. 建议以**管理员身份**运行 `PreySense.exe`，以启用完整的 WMI 调校、风扇控制与硬件诊断功能。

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