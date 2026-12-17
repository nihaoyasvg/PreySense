<p align="center">
  <img src="PreySense.Frontend/Assets/appicon.ico" width="76" alt="PreySense Custom Edition" />
</p>

<h1 align="center">PreySense · Custom Edition</h1>

<p align="center">
  A customized fork of <a href="https://github.com/hammadzaigham/PreySense">hammadzaigham/PreySense</a> (v3.4.5, GPL-3.0)<br/>
  A lightweight, single-window control center for Acer Predator laptops — focused on clean desktop ergonomics, low resource usage, and practical daily lighting & thermal usability.
</p>

<p align="center">
  <a href="#english">English</a> · <a href="#中文说明">中文说明</a> · <a href="https://github.com/nihaoyasvg/PreySense/releases">Releases</a>
</p>

---

## English

### Overview & Attribution
This project is a customized fork based on [hammadzaigham/PreySense](https://github.com/hammadzaigham/PreySense) (`v3.4.5`, licensed under **GPL-3.0**).  
It was built to replace Acer's heavy, unstable official PredatorSense suite while reworking the window behavior, layout, bilingual localization, and keyboard lighting logic for smoother everyday desktop use.

### What's New & Key Differences from Upstream
- **Unified Single-Window Sidebar Layout**: Replaces the upstream multi-popup layout with a compact `940×590` single window and a `154px` left navigation sidebar so every page is one click away.
- **Standard Desktop Window Behavior (No Forced Topmost & Free Edge Dragging)**: Removes forced always-on-top (`Topmost`) and strict screen-edge clamping. Other applications can cover PreySense normally, and you can drag the window partially off-screen (just like Windows File Explorer) to keep it out of the way.
- **Streamlined Bilingual UI (`en-US` / `zh-CN`) & Custom Icon**: Refined English and Simplified Chinese localization with an instant top-right header toggle and a custom Predator shield icon.
- **Built-in vs. External Keyboard Lighting Isolation**: Uses Windows Raw Input (`ACPI#` device filtering) so typing on an external USB or Bluetooth keyboard does not wake the laptop's built-in keyboard backlight or cover logo.
- **30s Idle Auto-Off & Cover Logo Sync**: Automatically turns off the built-in keyboard backlight after 30 seconds of idle time and wakes on built-in key press (syncs with the cover logo when Acer's lighting service is present).
- **Sleep/Resume HID Reconnect & Anti-Black Self-Heal**: Automatically reconnects the keyboard RGB HID transport after sleep/resume and restores default cyan (`#00AEC7`) if 4-zone RGB unexpectedly turns all-black while brightness is above 0.
- **Independent Fan Controls & Quiet/Eco Auto-Lock**: Quick Auto/Max controls for CPU and GPU fans, plus automatic Auto-mode lock with an in-app notice in Quiet and Eco modes.
- **Lower Background Footprint**: Further trimmed background overhead for lightweight resident operation.

### UI & Workflow Comparison (Custom Edition vs. Upstream)

| Area | Upstream PreySense | This Custom Edition |
| :--- | :--- | :--- |
| **Window Structure** | Compact main strip opening separate popup windows for fans, lighting, tuning, and settings | **Unified single window with left sidebar** (Home, Battery, Tuning, Fans, Lighting, Games, Overlay, Settings) |
| **Window Positioning & Stacking** | Forced `Topmost` and clamped strictly inside monitor bounds | **Normal window z-order & free off-screen dragging** — other windows can cover it and it can sit half off-screen |
| **Language Switching** | Multi-language selector inside Settings | Focused `EN / 中文` **instant toggle in the top-right title bar** |
| **Backlight Wake Source** | Any keyboard input wakes built-in backlight | **Built-in laptop keyboard only** (external keyboards ignored) |
| **Quiet / Eco Fan Control** | Allows selecting other fan options | **Locked to Auto with notice banner**, matching factory PredatorSense |

### Hardware & Firmware Experiments Performed
Tested extensively on **Acer Predator Helios Neo 16 (`PHN16-72`, Intel Core i5-14500HX, RTX 4060, BIOS V1.16, EC 1.14, Windows 11 23H2)**:
1. **Factory 5-Mode RPM Baseline**: Benchmarked official PredatorSense across Turbo (`2027 / 1785 RPM`), Performance (`2040 / 1785 RPM`), Balanced (`1863 / 1477 RPM`), and Quiet/Eco (`1863 / 1470 RPM`, manual fan disabled).
2. **Direct Acer WMI Fan Speed Probe**: Verified via PowerShell (`root\WMI` `AcerGamingFunction`) with all Acer services removed:
   - Default Auto before test: `CPU 2040 RPM / GPU 1775 RPM`
   - WMI `20%`: `CPU 3225 RPM / GPU 2803 RPM`
   - WMI `50%`: `CPU 4615 RPM / GPU 4225 RPM`
   - Restored Auto (< 40°C): `CPU 0 RPM / GPU 0 RPM`
   - **Finding**: On Compal 8051 EC boards, WMI fan percentage acts strictly as an **upward boost** over the ROM curve and cannot lower RPM below the ROM baseline.
3. **Clean Standalone Verification**: Verified power modes, 4-zone RGB lighting, resume reconnect, and external keyboard isolation with all PredatorSense services (`PSAgentSvc`, `PSSvc`, `AcerLightingService`) completely uninstalled and Windows 11 Dynamic Lighting disabled.

### Known Limitations (What Does Not Work)
> These limitations come from motherboard hardware / EC firmware design or removed Acer services, not software bugs:

- **No Custom Fan Curves on Compal 8051 EC Models (e.g., PHN16-72)**: Thermal curves are hardcoded in immutable EC ROM; only Auto and Max fan modes are supported on these models (Quanta ITE IT5570 models such as PHN16-71 / PHN16-73 are unaffected).
- **Higher Quiet-Mode RPM Without Acer Services (Compal EC)**: Without `PSAgentSvc`, PHN16-72 stays on its default EC baseline (`~2027 / 1785 RPM` at ≥40°C, `0 RPM` below ~40°C) rather than the factory `1863 / 1470 RPM` Quiet curve. Unverified EC revisions (such as `EC 1.14`) are intentionally never blind-written for hardware safety.
- **No Cover Logo Control Without `AcerLightingService`**: Completely uninstalling official PredatorSense also removes `AcerLightingService`, leaving 4-zone keyboard RGB only.
- **No Per-Key RGB Support**: Designed for 4-zone RGB keyboards only.

---

## 中文说明

### 项目说明与致谢
本项目基于原作者 [hammadzaigham/PreySense](https://github.com/hammadzaigham/PreySense)（`v3.4.5`，**GPL-3.0**）二次定制改编，旨在彻底替代臃肿且容易出现后台异常占用的原厂 PredatorSense，并对界面交互、双语显示与日常灯效体验进行深度优化。

### 新增元素与原版区别
- **统一单窗口左侧栏布局**：将原版多弹窗整合为 `940×590` 紧凑单窗口 + 左侧 `154px` 导航栏，所有功能一屏直达。
- **常规桌面窗口体验（取消强制置顶 + 自由拖出边缘）**：移除强制置顶（`Topmost`）与屏幕边缘硬限制，支持其他窗口正常覆盖，也支持像系统文件夹一样将窗口拖到屏幕边缘外只露出一半。
- **精简中英文双语与定制图标**：优化 `EN / 中文` 双语文案，右上角一键实时切换，并更换定制掠夺者盾牌图标。
- **外接键盘与内置键盘灯光隔离**：通过 Windows Raw Input 识别 `ACPI#` 内置键盘，使用外接 USB / 蓝牙键盘打字时不再误唤醒笔记本背光与顶盖 Logo。
- **30 秒自动熄灯与顶盖 Logo 联动**：默认 30 秒无内置按键操作自动熄灭背光（若系统保留原厂灯效服务，顶盖 Logo 同步联动）。
- **睡眠唤醒防黑灯自愈**：休眠/睡眠唤醒后自动重连键盘灯效通道，检测到背光异常全黑时自动恢复默认青色（`#00AEC7`）。
- **独立双风扇控制 & 安静/节能锁自动**：支持 CPU / GPU 风扇自动与最大模式快捷控制；切至安静或节能模式时自动锁定为自动模式并显示提示。

### 界面与操作对比（定制版 vs. 原版）

| 对比项 | 上游原版 PreySense | 本定制版 (Custom Edition) |
| :--- | :--- | :--- |
| **窗口结构** | 窄条主界面，各项功能分别弹出独立子窗口 | **统一单窗口 + 左侧栏导航**，切换页面不弹窗 |
| **窗口层级与拖动** | 强制置顶，且被死锁在屏幕边界内无法拖出 | **普通窗口层级 + 自由拖出边缘**，可被其他窗口覆盖，也可半隐藏在屏幕边沿 |
| **语言切换** | 需进入设置页选择多国语言 | **窗口右上角 `EN / 中文` 一键切换** |
| **背光唤醒** | 任意键盘输入都会唤醒内置背光 | **仅内置键盘唤醒**，外接键盘不误触发 |
| **安静 / 节能风扇** | 允许点选其他档位 | **锁定为自动模式并显示提示**，与原厂一致 |

### 实机实验记录
在 **Acer Predator Helios Neo 16（PHN16-72，i5-14500HX + RTX 4060，BIOS V1.16 / EC 1.14，Windows 11 23H2）** 上完成了原厂 5 档转速基线对比、彻底卸载原厂服务后的独立运行验证，以及 PowerShell 直调官方 Acer WMI `SetGamingFanSpeed` 阶梯测试（`20%` → `3225/2803 RPM`，`50%` → `4615/4225 RPM`，低于 40°C 自动 `0 RPM`），证实仁宝 EC 下 WMI 百分比仅支持向上提速。

### 不可用功能与已知限制
- **仁宝主板机型（如 PHN16-72）不支持自定义风扇曲线**：温控表写死在主板只读 EC ROM 中，仅支持自动 / 最大模式（广达主板机型如 PHN16-71 / PHN16-73 不受影响）。
- **完全卸载原厂后，仁宝机型安静模式转速略高于原厂**：无 `PSAgentSvc` 时，40°C 以上维持默认约 `2027 / 1785 RPM`（40°C 以下自动 `0 RPM` 停转）；为保证硬件安全，不对未验证的 `EC 1.14` 盲写寄存器。
- **完全卸载原厂后无顶盖 Logo 灯控制**：顶盖 Logo 依赖原厂 `AcerLightingService`。
- **不支持单键独立 RGB（Per-Key RGB）**：仅支持四区 RGB 键盘机型。

---

### License & Disclaimer
Licensed under **GPL-3.0**, inherited from [hammadzaigham/PreySense](https://github.com/hammadzaigham/PreySense). Provided as-is without warranty.
