&lt;div align=&quot;center&quot;&gt;

&lt;img src=&quot;PreySense.Frontend/appicon.ico&quot; alt=&quot;PreySense PHN16-72 Edition&quot; width=&quot;76&quot; height=&quot;76&quot;&gt;

# PreySense（PHN16-72 深度适配优化版）

**基于开源 [PreySense v3.4.5](https://github.com/hammadzaigham/PreySense) 深度定制的轻量化 Acer PredatorSense 替代工具**

[English](README.md) · **简体中文**







&lt;/div&gt;

---

## 说明与 AI 协同设计

- **上游项目**：本仓库 Fork 自 [hammadzaigham/PreySense](https://github.com/hammadzaigham/PreySense)（`v3.4.5`，沿用上游 `GPL-3.0` 开源协议）。
- **AI 协同设计**：本定制版本的单窗口交互重构、PHN16-72 硬件与灯光协议修复、中英双语本地化以及 CPU/内存优化由 **Google Gemini** 协同设计与实现，并在实机 **Acer Predator Helios Neo 16 (PHN16-72)** 上完成多轮编译验证。

---

## 适配机型与实机验证环境

本分支专门针对 **Acer Predator Helios Neo 16 (PHN16-72)** 实机适配和测试（其他使用 Acer WMI / `AcerLightingService` 的 Predator 与 Nitro 机型也可参考使用）：

| 项目 | 实机验证环境 |
| --- | --- |
| 机型 / 主板 | **Acer Predator PHN16-72** (`EQE_RTX`) |
| BIOS / EC 固件 | `V1.16` / `1.14` |
| 处理器 / 显卡 | Intel Core i5-14500HX / Intel UHD + NVIDIA GeForce RTX 4060 Laptop GPU |
| 操作系统 / 运行时 | Windows 11 x64 / .NET 10 Desktop Runtime |
| 灯光硬件 | 四分区 RGB 键盘 (`ENEK5130`) + 顶盖 Predator Logo RGB 灯 (`AcerECLogoLED Device`) |
| 显卡切换 | 传统硬件 MUX（支持 **自动** 与 **仅独显**，切换后重启生效） |
| 风扇布局 | 左侧 = CPU 风扇 / 右侧 = GPU 风扇（支持独立 Auto / Max 切换） |

---

## 相比原版 PreySense v3.4.5 的主要改动

### 1. 界面与交互重构
- **单窗口紧凑一体化布局（`940 × 590`）**：将原版分散的 7 个独立弹窗（主页 / 电池 / 调校 / 风扇 / 灯光 / 游戏 / 浮窗 / 设置）整合为左侧 `154px` 侧边栏导航的嵌入式页面，关闭点击窗口外部自动隐藏。
- **全新 Predator 风格应用图标**：替换 `appicon.ico` 为黑曜石金属盾徽 + 发光青色掠夺者纹章（`16×16` 至 `256×256` 共 7 档透明底分辨率）。
- **自适应显卡模式磁贴 + 实时状态反馈**：在不支持 NVIDIA Advanced Optimus (DDS) 的传统 MUX 机型上自动隐藏不可用的中间三项（`Optimus` / `dGPU` / `仅核显`），仅保留清爽的 **自动** 与 **仅独显**，并补充实时状态提示条与中文化重启确认弹窗。
- **电池模式显卡切换解锁**：`DisableGpuModeOnBattery` 默认值改为 `false`（与官方 PredatorSense 一致，离电时仍可切换显卡模式，设置页保留手动锁定开关）。

### 2. 精简中 / 英双语本地化
- 仅保留 **英文 (`en-US`)** 与 **简体中文 (`zh-CN`)**，统一中文字重排版并减小卫星资源体积。
- 完整汉化 160+ 灯光工作室特效名称、效果库分类、打字叠加层、动画模板、显卡切换提示与状态消息。
- 修复顶盖 Logo 下拉框大小写敏感导致的漏翻与歧义：将「模式」更名为 **跟随性能模式**，完整翻译 `STATIC` / `BREATHING` / `NEON` 等模式，运行中切换语言即时刷新。

### 3. PHN16-72 硬件与灯光专项修复
- **独立左右风扇控制**：按 PHN16-72 物理布局明确标注 **左侧 · CPU 风扇** / **右侧 · GPU 风扇**，通过 Acer WMI 位掩码实现独立 Auto / Max 切换。
- **修复键盘灯光 2–3 分钟延迟亮起**：精准检测键盘输出通道（`ZoneKeyboard` / `PerKeyKeyboard`），切换灯效时强制启用输出并立即唤醒渲染线程；亮度为 `0%` 时自动恢复至 `100%`。
- **完整修复顶盖 Logo 灯（`AcerECLogoLED Device`）**：
  - 隐藏单灯珠顶盖 Logo 上与「静态」重复的 `Direct` 选项。
  - 修复 `AcerLightingService` 下发亮度可能归零及未同步写入 LED 缓冲区的问题。
  - 修复 **跟随性能模式** 误走无效 `Direct` 通道的问题，改为优先通过 `STATIC` 下发当前性能模式颜色。
  - 修复 **与键盘同步** 硬编码旧款 HID 模式号（`2/4/5`）及软件灯效跳过同步的问题，按设备实际模式名动态匹配。
  - 新配置默认将键盘背光自动熄灭时间（`BacklightTimeoutSeconds`）设为 **`0`（常亮）**，避免 PHN16-72 的 30 秒背光超时熄灭顶盖 Logo。

### 4. CPU、内存与代码精简优化（`V3.4.5.13`）
- **四分区键盘后台渲染降载 75%**：`UnifiedLightingEngine` 自动对齐活跃硬件上限帧率（四分区键盘为 `15 FPS`），不再以 `60 FPS` 空转渲染。
- **UI 预览与轮询降载**：灯光预览、顶盖 Logo 预览和效果库缩略图动画降为 `Background` 优先级（`20 FPS` / `12.5 FPS`）；电池页 EC/WMI 轮询由 `2 秒` 放宽至 `3 秒`。
- **托盘常驻深度内存回收**：隐藏到托盘时释放嵌入式页面视觉树，清理游戏封面 / 色轮位图 / 效果缩略图缓存，执行 LOH 压缩与工作集裁剪；启用 `TieredCompilation`、`TieredPGO`、`ServerGarbageCollection=false` 与 `RetainVMGarbageCollection=false`。
- **代码清理**：移除单窗口化后 `MainWindow.xaml.cs` 中残留的废弃多窗口辅助方法。

---

## 快速开始

1. 安装 [.NET 10 Desktop Runtime (x64)](https://www.google.com/search?q=https%3A%2F%2Fdotnet.microsoft.com%2Fdownload%2Fdotnet%2F10.0)。
2. 前往 **Releases** 页面下载对应版本（推荐最新 **`V3.4.5.13`**），解压到任意可写目录。
3. 使用前请关闭官方 PredatorSense；如需控制顶盖 Logo 灯，请确保 Windows 服务 **`AcerLightingService`** 处于运行状态。
4. 建议以**管理员身份**运行 `PreySense.exe` 以启用完整 WMI 调校、风扇控制与硬件诊断。
5. 如顶盖 Logo 灯曾被 30 秒超时熄灭，请打开右上角 **灯光设置** 确认背光超时为 **0（常亮）**。

---

## 从源码编译

环境要求：Windows 10/11 x64、PowerShell、[.NET 10 SDK](https://www.google.com/search?q=https%3A%2F%2Fdotnet.microsoft.com%2Fdownload%2Fdotnet%2F10.0)。

```powershell
# 在项目根目录运行，生成便携版 dist\PreySense.exe
powershell -ExecutionPolicy Bypass -File .\.github\publish.ps1
```

---

## 开源致谢

- 上游核心项目：[hammadzaigham/PreySense](https://github.com/hammadzaigham/PreySense)
- 灯光引擎与特效库：[RaptorSense](https://www.google.com/search?q=https%3A%2F%2Fgithub.com%2Faaronparayil%2FRaptorSense) (`GPL-3.0-or-later`)
- 其他致谢与许可请见 [THIRD\_PARTY\_NOTICES.md](https://www.google.com/search?q=THIRD_PARTY_NOTICES.md) 与 [LICENSE](https://www.google.com/search?q=LICENSE)。
