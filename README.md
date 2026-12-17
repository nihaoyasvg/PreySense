<div align="center">

<img src="PreySense.Frontend/appicon.ico" alt="PreySense PHN16-72 Edition" width="76" height="76">

# PreySense (PHN16-72 Custom Edition)

**A lightweight, single-window customization of [PreySense v3.4.5](https://github.com/hammadzaigham/PreySense) tailored for the Acer Predator Helios Neo 16 (PHN16-72).**

<a href="#english">English</a> · <a href="#简体中文">简体中文</a> · <a href="https://github.com/nihaoyasvg/PreySense/releases">Releases</a>

![Windows x64](https://img.shields.io/badge/Windows-11%20x64-0078D4)
![.NET](https://img.shields.io/badge/.NET-10-512BD4)
![Target](https://img.shields.io/badge/Target-Predator%20PHN16--72-00C2D1)
![Upstream](https://img.shields.io/badge/Based%20on-PreySense%20v3.4.5-2EA043)
![AI Co-Designed](https://img.shields.io/badge/Co--Designed%20with-Google%20Gemini-8E75B2)

</div>

---

<a id="english"></a>

## About This Fork & AI Co-Design

- **Upstream Project**: Forked from [hammadzaigham/PreySense](https://github.com/hammadzaigham/PreySense) (`v3.4.5`, licensed under `GPL-3.0`).
- **AI Co-Design**: The single-window UI redesign, desktop window ergonomics, PHN16-72 hardware & lighting protocol fixes, bilingual localization, WMI/EC experiments, and CPU/memory optimizations in this fork were co-designed and implemented with **Google Gemini**, then iteratively built and verified on a physical **Acer Predator Helios Neo 16 (PHN16-72)**.

---

## Target Hardware & Verified Environment

This fork is specifically tuned and tested for the **Acer Predator Helios Neo 16 (PHN16-72)** (other Predator and Nitro laptops using Acer WMI and `AcerLightingService` may also benefit):

| Component | Verified Hardware / Environment |
| --- | --- |
| Laptop / Motherboard | **Acer Predator PHN16-72** (`EQE_RTX` / Compal `JH63T` / `JH83T`) |
| BIOS / EC Firmware | `V1.16` / `1.14` (Compal ENE 8051 EC) |
| CPU / GPU | Intel Core i5-14500HX / Intel UHD Graphics + NVIDIA GeForce RTX 4060 Laptop GPU |
| OS / Runtime | Windows 11 Home 23H2 (x64) / .NET 10 Desktop Runtime |
| Lighting Hardware | 4-Zone RGB Keyboard (`ENEK5130`) + Rear Lid Predator Logo RGB (`AcerECLogoLED Device`) |
| Fan Layout | Left = CPU Fan / Right = GPU Fan (independent Auto / Max WMI control) |

---

## UI & Workflow Differences vs. Upstream PreySense v3.4.5

| Area | Upstream PreySense v3.4.5 | This Custom Edition |
| --- | --- | --- |
| **Window Architecture** | Compact main strip that launches 7 separate pop-out windows (Battery, Tuning, Fans, Lighting, Games, Overlay, Settings) | **Unified single window (`940 × 590`)** with a `154px` left sidebar; every page is embedded with zero pop-out clutter |
| **Window Stacking & Dragging** | Forced `Topmost`, click-outside auto-hide flyout behavior, and strict monitor-edge clamping | **Standard desktop window behavior**: `Topmost` removed so other apps can cover it normally, and screen-edge clamping relaxed so you can drag it half off-screen like File Explorer |
| **Language Switching** | Multi-language selector buried in Settings | Focused **English / Simplified Chinese** with an instant **`EN / 中文` toggle in the top-right title bar** |
| **Backlight Wake Source** | Any keyboard input wakes the laptop's built-in backlight | **Built-in laptop keyboard only** via Windows Raw Input (`ACPI#` filter); external USB/Bluetooth keyboards do not wake built-in lighting |
| **Quiet / Eco Fan Modes** | Allows clicking other fan modes | **Locked to Auto with an in-app notice banner**, matching official PredatorSense behavior |
| **Update Checking** | Checks upstream daily and shows generic "Update Available" | Defaults to **Never**; clearly labels upstream alerts as **Upstream Update Available** and adds a direct **Custom Edition Releases** link to this fork |

---

## Key New Features & Technical Improvements

### 1. Single-Window UI & Desktop Ergonomics
- **Compact Unified Window (`940 × 590`)**: Consolidates Overview, Battery, Tuning, Fans, Lighting, Games, Overlay, and Settings into one clean sidebar-driven window, with click-outside auto-hide disabled.
- **Standard Desktop Window Behavior (`v1.14`)**: Removes forced always-on-top (`Topmost`) and screen-edge position clamping during dragging, allowing normal z-order stacking behind other windows and partial off-screen placement.
- **Redesigned Predator-Style App Icon**: Replaces `appicon.ico` with a custom obsidian metallic shield and glowing cyan Predator crest (7 transparent resolutions from `16×16` to `256×256`).
- **Battery GPU Mode Switching Unlocked**: Sets `DisableGpuModeOnBattery` to `false` by default (matching official PredatorSense; the optional lock toggle remains in Settings).
- **Clear Upstream vs. Fork Update Links (`v1.14`)**: Defaults automatic update checking to **Never**, clarifies upstream notifications as **Upstream Update Available**, and adds a direct **Custom Edition Releases** button in Settings linking to this fork.

### 2. Streamlined English & Simplified Chinese Localization
- Keeps **English (`en-US`)** and **Simplified Chinese (`zh-CN`)** only, with uniform CJK font weights and smaller satellite resource output.
- Fully localizes 160+ Lighting Studio effects, Effect Gallery categories, typing overlays, animation templates, GPU MUX dialogs, and status feedback messages.
- Fixes case-sensitive lookup misses and ambiguous labels in the Cover Logo mode dropdown: renames `"Mode"` to **Follow Power Mode** (`跟随性能模式`), localizes uppercase `AcerLightingService` modes (`STATIC`, `BREATHING`, `NEON`, etc.), and refreshes live on language switch.

### 3. PHN16-72 Hardware, Keyboard & Lighting Fixes
- **Built-in vs. External Keyboard Lighting Isolation (`v1.14`)**: Adds a dedicated Raw Input (`WM_INPUT` + `RIDEV_INPUTSINK`) watcher that distinguishes the laptop's internal `ACPI#` keyboard from external USB/Bluetooth keyboards, preventing external typing from waking the laptop's backlight or cover logo.
- **30s Idle Auto-Off & Cover Logo Sync (`v1.14`)**: Automatically dims the built-in keyboard backlight after 30 seconds of idle time and wakes on built-in key press (also syncs with the rear Cover Logo when `AcerLightingService` is installed).
- **Sleep / Resume HID Reconnect & Anti-Black Self-Heal (`v1.14`)**: Forces a clean HID transport reconnect (`EnekRgbClient.ForceReconnect()`) on system resume and automatically restores default cyan (`#00AEC7`) if 4-zone static RGB turns all-black (`#000000`) while brightness > 0.
- **Independent Left (CPU) / Right (GPU) Fan Controls & Quiet/Eco Lock**: Clearly labels physical fan placement, supports independent Auto / Max WMI toggling, and locks Quiet / Eco modes to Auto with a bilingual notice banner.
- **Fixed 2–3 Minute Keyboard Lighting Delay & Rear Cover Logo Fixes**: Wakes the render thread immediately on mode change, restores `0%` brightness to `100%`, hides redundant `Direct` stubs on single-LED Cover Logo hardware, fixes `SetDeviceLedsAsync` color buffers, and resolves **Sync with Keyboard** by mode name instead of hardcoded legacy HID IDs.

### 4. CPU, Memory & Codebase Optimizations
- **75% Lower Lighting Loop CPU Usage on 4-Zone Keyboards**: `UnifiedLightingEngine` caps its render loop to the active sink's `MaxTargetFps` (`15 FPS` on PHN16-72's 4-zone keyboard instead of spinning at `60 FPS` and dropping 75% of frames).
- **Lighter UI Preview & Polling Overhead**: Lowers Lighting preview, Cover Logo preview, and Effect Gallery thumbnail timers to `Background` priority (`20 FPS` / `12.5 FPS`); relaxes Battery page EC/WMI polling from `2s` to `3s`.
- **Aggressive Tray Memory Reclaim**: Unloads the active embedded page when hidden to tray, clears artwork/color-wheel/thumbnail caches, runs LOH compaction + working-set trim, and enables `TieredCompilation`, `TieredPGO`, `ServerGarbageCollection=false`, and `RetainVMGarbageCollection=false`.
- **Dead-Code Cleanup**: Removes unused legacy multi-window helper methods left in `MainWindow.xaml.cs`.

---

## Hardware & Firmware Experiments Performed

All findings below were measured directly on a physical **PHN16-72 (`BIOS V1.16` / `EC 1.14`)**:

1. **Factory PredatorSense 5-Mode RPM Baseline**:
   - **Turbo**: CPU `2027 RPM` (41°C) / GPU `1785 RPM` (27°C)
   - **Performance**: CPU `2040 RPM` / GPU `1785 RPM`
   - **Balanced**: CPU `1863 RPM` / GPU `1477 RPM`
   - **Quiet / Eco**: CPU `1863 RPM` / GPU `1470 RPM` (NVIDIA Whisper Mode ON, manual fan control disabled)
2. **Direct Acer WMI Fan Speed Probe (PowerShell)**:
   After completely uninstalling PredatorSense and all Acer services, `root\WMI` `AcerGamingFunction` (`SetGamingFanBehavior` / `SetGamingFanSpeed`) was tested step-by-step:
   - Before test (Auto): `CPU 2040 RPM / GPU 1775 RPM`
   - WMI `20%`: `CPU 3225 RPM / GPU 2803 RPM`
   - WMI `50%`: `CPU 4615 RPM / GPU 4225 RPM`
   - Restored Auto (< 40°C): `CPU 0 RPM / GPU 0 RPM`
   - **Conclusion**: On Compal 8051 EC boards, WMI fan speed percentage acts strictly as an **upward headroom boost** above the ROM curve — it cannot lower fan speed below the EC's default curve.
3. **Clean Standalone Service-Free Verification**:
   Verified performance modes, 4-zone RGB, sleep/resume reconnect, and external keyboard isolation with `PredatorSense`, `PSAgentSvc`, `PSSvc`, and `AcerLightingService` completely removed and Windows 11 Dynamic Lighting turned off.

---

## Known Limitations (What Does Not Work)

> The limitations below are dictated by motherboard EC firmware design or removed Acer services rather than software bugs:

- **No Custom Fan Curves on Compal 8051 EC Models (e.g., PHN16-72)**: Thermal fan tables are hardcoded in immutable EC ROM (`MOVC A, @A+DPTR`) with an unwired `FTBL` register. Only **Auto** and **Max** fan modes are supported on PHN16-72 (Quanta ITE IT5570 models such as PHN16-71 / PHN16-73 are unaffected).
- **Quiet Mode RPM Without Acer Services (PHN16-72)**: Without official `PSAgentSvc`, the Compal EC stays on its default ROM baseline (`~2027 / 1785 RPM` at ≥40°C, `0 RPM` below ~40°C) instead of switching to the factory `1863 / 1470 RPM` Quiet curve. For hardware safety, raw EC physical memory is intentionally **never** blind-written on unverified EC revisions (`EC 1.14`).
- **No Rear Cover Logo Control After Uninstalling Official PredatorSense**: `AcerECLogoLED Device` relies on Acer's `AcerLightingService`. If official PredatorSense is fully uninstalled, only the 4-zone keyboard RGB remains controllable.
- **No Per-Key RGB Support**: Intended for 4-zone RGB keyboards only.

---

## Getting Started

1. Install the [.NET 10 Desktop Runtime (x64)](https://dotnet.microsoft.com/download/dotnet/10.0) on Windows 10/11 (x64).
2. Download the latest release (**`v1.14`** recommended) from the **Releases** page and place `PreySense.exe` in a writable folder.
3. Close or uninstall official Acer PredatorSense before launching PreySense (if you want rear lid logo control, keep `AcerLightingService` running).
4. Run `PreySense.exe` as **Administrator** for full WMI tuning, fan control, and hardware diagnostics.

---

## Build from Source

Requirements: Windows 10/11 x64, PowerShell, and the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0).

```powershell
# Run from the repository root to build portable dist\PreySense.exe
powershell -ExecutionPolicy Bypass -File .\.github\publish.ps1
```

---

<a id="简体中文"></a>

## 简体中文

### 项目说明与 AI 协同设计
- **上游项目**：本仓库 Fork 自 [hammadzaigham/PreySense](https://github.com/hammadzaigham/PreySense)（`v3.4.5`，沿用 `GPL-3.0` 开源协议）。
- **AI 协同设计**：本定制版的单窗口重构、常规桌面窗口交互、PHN16-72 硬件与灯光修复、中英双语本地化、WMI/EC 实机实验及 CPU/内存优化由 **Google Gemini** 协同设计与实现，并在实机 **Acer Predator Helios Neo 16 (PHN16-72)** 上完成多轮验证。

### 与原版在界面与操作上的主要区别
- **单窗口一体化布局（`940 × 590`）**：将原版 7 个分散弹窗整合为左侧 `154px` 导航栏嵌入式页面，切换不弹窗，且关闭点击外部自动隐藏。
- **常规桌面窗口体验（`v1.14`）**：取消强制置顶（`Topmost`）并解除拖动时的屏幕边缘硬限制，其他窗口可正常覆盖在它上面，也可像系统文件夹一样拖到屏幕边沿只露出一半。
- **精简双语与一键切换**：仅保留英文与简体中文，完整汉化 160+ 灯光特效与硬件提示，窗口右上角支持一键实时切换 `EN / 中文`，并更换黑曜石盾徽图标。
- **外接键盘与内置键盘灯光隔离（`v1.14`）**：通过 Windows Raw Input 过滤 `ACPI#` 内置键盘，使用外接 USB / 蓝牙键盘打字时不再误唤醒笔记本背光与顶盖 Logo。
- **30 秒自动熄灯 + 睡眠唤醒自愈（`v1.14`）**：内置键盘 30 秒无操作自动熄灯（若留有 `AcerLightingService` 则顶盖 Logo 同步联动）；休眠唤醒后自动重连键盘灯效通道，遇到四区背光异常全黑时自动恢复默认青色（`#00AEC7`）。
- **风扇独立控制与安静/节能锁定**：明确标注左 CPU / 右 GPU 风扇独立 Auto/Max 控制；切至安静或节能模式时自动锁定为自动模式并显示提示条。
- **更新入口区分（`v1.14`）**：默认将「检查更新」设为「从不」，原版提示明确标注为「原作者有可用更新」，并在设置页新增「本项目更新（定制版）」入口直达本仓库 Releases。
- **深度性能与内存优化**：四分区键盘渲染帧率对齐硬件上限 `15 FPS`（后台渲染降载 75%）、预览与电池轮询降载、托盘隐藏深度内存回收。

### 实机硬件实验与不可用功能说明
在 **PHN16-72（BIOS V1.16 / EC 1.14）** 上完成了原厂 5 档转速基线对比、彻底卸载原厂服务后的纯净验证，以及 PowerShell 直调官方 Acer WMI `SetGamingFanSpeed` 阶梯测试（`20%` → `3225/2803 RPM`，`50%` → `4615/4225 RPM`，低于 40°C 自动 `0 RPM`）。由此确认以下硬件与系统限制：
- **仁宝主板机型（如 PHN16-72）不支持自定义风扇曲线**：温控表写死在主板只读 EC ROM 中，WMI 百分比仅能向上提速，风扇仅支持 **自动 / 最大** 模式（广达主板机型如 PHN16-71 / PHN16-73 不受影响）。
- **完全卸载原厂后，PHN16-72 安静模式转速略高于原厂**：无 `PSAgentSvc` 时维持默认约 `2027 / 1785 RPM`（40°C 以下自动 `0 RPM` 停转），而非原厂 `1863 / 1470 RPM`；出于硬件安全，不对未验证的 `EC 1.14` 盲写物理内存。
- **完全卸载原厂后无顶盖 Logo 控制**：顶盖 Logo 依赖原厂 `AcerLightingService`。
- **不支持单键独立 RGB（Per-Key RGB）**：仅支持四区 RGB 键盘机型。

---

## Acknowledgments / 开源致谢

- Upstream project: [hammadzaigham/PreySense](https://github.com/hammadzaigham/PreySense)
- Lighting engine & effects: [RaptorSense](https://github.com/aaronparayil/RaptorSense) (`GPL-3.0-or-later`)
- See [THIRD_PARTY_NOTICES.md](THIRD_PARTY_NOTICES.md) and [LICENSE](LICENSE) for full upstream attributions.
