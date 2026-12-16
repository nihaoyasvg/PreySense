&lt;div align=&quot;center&quot;&gt;

&lt;img src=&quot;PreySense.Frontend/appicon.ico&quot; alt=&quot;PreySense PHN16-72 Edition&quot; width=&quot;76&quot; height=&quot;76&quot;&gt;

# PreySense (PHN16-72 Custom Edition)

**A lightweight, single-window customization of [PreySense v3.4.5](https://github.com/hammadzaigham/PreySense) tailored for the Acer Predator Helios Neo 16 (PHN16-72).**

**English** · [简体中文](https://www.google.com/search?q=README.zh-CN.md)







&lt;/div&gt;

---

## About This Fork & AI Co-Design

- **Upstream Project**: Forked from [hammadzaigham/PreySense](https://github.com/hammadzaigham/PreySense) (`v3.4.5`, licensed under `GPL-3.0`).
- **AI Co-Design**: The single-window UI redesign, PHN16-72 hardware & lighting protocol fixes, bilingual localization, and CPU/memory optimizations in this fork were co-designed and implemented with **Google Gemini**, then iteratively built and verified on a physical **Acer Predator Helios Neo 16 (PHN16-72)**.

---

## Target Hardware & Verified Environment

This fork is specifically tuned and tested for the **Acer Predator Helios Neo 16 (PHN16-72)** (other Predator and Nitro laptops using Acer WMI and `AcerLightingService` may also benefit):

| Component | Verified Hardware / Environment |
| --- | --- |
| Laptop / Motherboard | **Acer Predator PHN16-72** (`EQE_RTX`) |
| BIOS / EC Firmware | `V1.16` / `1.14` |
| CPU / GPU | Intel Core i5-14500HX / Intel UHD Graphics + NVIDIA GeForce RTX 4060 Laptop GPU |
| OS / Runtime | Windows 11 x64 / .NET 10 Desktop Runtime |
| Lighting Hardware | 4-Zone RGB Keyboard (`ENEK5130`) + Rear Lid Predator Logo RGB (`AcerECLogoLED Device`) |
| Display MUX | Traditional Hardware MUX (**Auto** & **dGPU Only**, reboot required) |
| Fan Layout | Left = CPU Fan / Right = GPU Fan (independent Auto / Max WMI control) |

---

## Key Differences from Upstream PreySense v3.4.5

### 1. Single-Window UI & Usability Redesign
- **Compact Unified Window (`940 × 590`)**: Consolidates all 7 separate upstream pop-out windows (Overview, Battery, Tuning, Fans, Lighting, Games, Overlay, Settings) into embedded pages navigated via a `154px` left sidebar, with click-outside auto-hide disabled.
- **Redesigned Predator-Style App Icon**: Replaces `appicon.ico` with a custom obsidian metallic shield and glowing cyan Predator crest (7 transparent resolutions from `16×16` to `256×256`).
- **Adaptive GPU Mode Tiles & Live Status Bar**: Automatically hides unsupported NVIDIA Advanced Optimus (DDS) tiles (`Optimus` / `dGPU` / `iGPU Only`) on traditional MUX hardware, leaving a clean **Auto** + **dGPU Only** layout with live status feedback and localized restart confirmation dialogs.
- **Battery GPU Mode Switching Unlocked**: Sets `DisableGpuModeOnBattery` to `false` by default (matching official Acer PredatorSense behavior; the optional lock toggle remains available in Settings).

### 2. Streamlined English & Simplified Chinese Localization
- Keeps **English (`en-US`)** and **Simplified Chinese (`zh-CN`)** only, with uniform CJK font weights and smaller satellite resource output.
- Fully localizes 160+ Lighting Studio effects, Effect Gallery categories, typing overlays, animation templates, GPU MUX dialogs, and status feedback messages.
- Fixes case-sensitive lookup misses and ambiguous labels in the Cover Logo mode dropdown: renames `"Mode"` to **Follow Power Mode** (`跟随性能模式`), localizes uppercase `AcerLightingService` modes (`STATIC`, `BREATHING`, `NEON`, etc.), and refreshes the dropdown live on language switch.

### 3. PHN16-72 Hardware & Lighting Fixes
- **Independent Left (CPU) / Right (GPU) Fan Controls**: Clearly labels physical fan placement and supports independent Auto / Max toggling via Acer WMI bitmasks.
- **Fixed 2–3 Minute Keyboard Lighting Delay**: Checks specifically for a keyboard lighting sink (`ZoneKeyboard` / `PerKeyKeyboard`), forces output enabled, wakes the render thread immediately, and restores brightness to `100%` if it was `0%`.
- **Full Rear Cover Logo (`AcerECLogoLED Device`) Fix**:
  - Hides the redundant `Direct` entry on single-LED Cover Logo hardware when `STATIC` is present.
  - Fixes brightness scaling to `0` and ensures LED color buffers are written via `SetDeviceLedsAsync` so `STATIC`, `BREATHING`, and `NEON` illuminate reliably.
  - Fixes **Follow Power Mode** so it uses `STATIC` instead of the non-lighting `Direct` stub on `AcerECLogoLED Device`.
  - Fixes **Sync with Keyboard** by resolving modes by name (`Static` / `Breathing` / `Neon`) against the device's actual mode list instead of hardcoded legacy HID IDs (`2/4/5`), and keeps syncing active during software effects.
  - Defaults `BacklightTimeoutSeconds` to **`0` (Always On)** for fresh configs so PHN16-72 firmware's 30-second timeout does not turn off the rear lid logo.

### 4. CPU, Memory & Codebase Optimizations (`V3.4.5.13`)
- **75% Lower Lighting Loop CPU Usage on 4-Zone Keyboards**: `UnifiedLightingEngine` automatically caps its render loop to the active sink's `MaxTargetFps` (`15 FPS` on PHN16-72's 4-zone keyboard instead of spinning at `60 FPS` and dropping 75% of frames).
- **Lighter UI Preview & Polling Overhead**: Lowers Lighting preview, Cover Logo preview, and Effect Gallery thumbnail timers to `Background` priority (`20 FPS` / `12.5 FPS`); relaxes Battery page EC/WMI polling from `2s` to `3s`.
- **Aggressive Tray Memory Reclaim**: Unloads the active embedded page when hidden to tray, clears game artwork, color wheel, and effect thumbnail pixel-map caches, runs LOH compaction + working-set trim, and enables `TieredCompilation`, `TieredPGO`, `ServerGarbageCollection=false`, and `RetainVMGarbageCollection=false`.
- **Dead-Code Cleanup**: Removes unused legacy multi-window helper methods left in `MainWindow.xaml.cs`.

---

## Getting Started

1. Install the [.NET 10 Desktop Runtime (x64)](https://www.google.com/search?q=https%3A%2F%2Fdotnet.microsoft.com%2Fdownload%2Fdotnet%2F10.0) on Windows 10/11 (x64).
2. Download the latest release (**`V3.4.5.13`** recommended) from the **Releases** page and extract it to a writable folder.
3. Close official Acer PredatorSense before launching PreySense. To control the rear lid logo, ensure the Windows service **`AcerLightingService`** is running.
4. Run `PreySense.exe` as **Administrator** for full WMI tuning, fan control, and hardware diagnostics.
5. If your rear lid logo turns off after 30 seconds, open **Lighting Settings** (top right) and set the backlight timeout to **0 (Always On)**.

---

## Build from Source

Requirements: Windows 10/11 x64, PowerShell, and the [.NET 10 SDK](https://www.google.com/search?q=https%3A%2F%2Fdotnet.microsoft.com%2Fdownload%2Fdotnet%2F10.0).

```powershell
# Run from the repository root to build portable dist\PreySense.exe
powershell -ExecutionPolicy Bypass -File .\.github\publish.ps1
```

---

## Acknowledgments

- Upstream project: [hammadzaigham/PreySense](https://github.com/hammadzaigham/PreySense)
- Lighting engine & effects: [RaptorSense](https://www.google.com/search?q=https%3A%2F%2Fgithub.com%2Faaronparayil%2FRaptorSense) (`GPL-3.0-or-later`)
- See [THIRD\_PARTY\_NOTICES.md](https://www.google.com/search?q=THIRD_PARTY_NOTICES.md) and [LICENSE](https://www.google.com/search?q=LICENSE) for full upstream attributions.
