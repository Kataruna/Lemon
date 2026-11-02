# Parity Log

Lemon has two separate apps: `windows/` (C# / WinUI) and `mac/` (Swift / SwiftUI). They share no code, so a change on one side has to be redone on the other by hand. This log tracks what changed on each side and whether the other side has it yet.

**How to use it**
- When you change a user-facing behavior on one side, add an entry at the top of the log.
- When you port it, change the other side's status to **Done** and note anything that came out different.
- To catch one side up, look for entries marked **To do** for that side.

Status: **Done** · **To do** · **Won't do** (with the reason) · **Partly** (say what's missing).

---

## 2026-11-02: Commands settings: a tab per kind, file types shown (Mac)

| Windows | Mac |
|---|---|
| **To do**: if its Commands card mixes Files, Folders and Links in one list, add the same tabs; show a Files command's types on its row too | **Done** (the original; built, not looked at) |

- *Settings › Wheel › Commands* shows one list per kind, picked with chips (*Files*, *Folders*, *Links*, each with its count, also 0). *New Command…* starts on the chip that's open. The up / down buttons move a command past the next one of the same kind; the saved (wheel) order is unchanged.
- A Files command's row shows its file types under the name ("pdf, png", or "Any file" when empty).
- Mac files: `Settings/Customize.swift` (`commandTab`).

---

## 2026-10-30: Tidier Presets page; Remove background and Upscale in the right-click menu

| Windows | Mac |
|---|---|
| **Done** (the original) | **Done** (2026-11-02; built, not clicked through). **Won't do** the right-click menu items: the Mac has no Finder menu entries |

- **Presets page.** A vertical strip on the left of the page with *Images*, *Resize*, *Audio*, *Video* and *Documents* replaces the one long list: only that category's presets are listed. Its button collapses the strip to icons only, and that choice is remembered. Your own presets sit in the category they belong to, pinned under a *My presets* heading above a *Default* heading, and the list moves to a preset's category when it's made or saved with another format. Each row's second line now says what the preset does ("WebP · quality 80 · up to 1920 px"). A line below the list says why Optimize, Remove background and Upscale aren't listed. A built-in preset offers *Duplicate* in its notice, with no Save/Delete row. The quality slider only shows once "Set image quality" is ticked. The format box is "Convert to", and its first entry "Same as the original (resize pictures only)".
- **Right-click menu.** New entries **Remove background**, **Upscale 2×** and **Upscale 4×**, only for file types they work on and only with a model downloaded (the lighter model if both are). The menu updates when a model is downloaded or removed in Settings. Lines now split it into three groups: Open in Lemon, what changes the file (Optimize and the AI entries), and To PNG / JPG…
- **Installer (Windows only).** The Optional downloads page now looks for FFmpeg, Pandoc, LibreOffice and Ghostscript the way Lemon does; ones it finds are greyed out and marked "installed", as models already were "downloaded". `packaging/Lemon.iss` (`ToolInstalled`).
- Mac: `PresetSettings` in `Settings/Customize.swift` now has the left strip (Images, Resize, Audio, Video, Documents; collapse remembered in `presetStripCollapsed`), *My presets* above *Default* (the built-ins, each with *Duplicate*), the Optimize / Remove background / Upscale note, and the editor's "Convert to" with "Same as the original (resize pictures only)". Came out different: the second line is the Mac's existing summary ("WEBP · quality 80 · ≤ 1920 px"); quality stays an empty-means-default box, so no tick or slider.
- Windows files: `Lemon.Core/Shell/ContextMenu.cs` (`AiActions`, `CommandFlags` for the lines, + test), `Lemon.Core/LaunchRequest.cs` (`--preset <id>`, + test), `Lemon.App/App.xaml.cs`, `Program.cs`, `Views/SettingsPage.xaml.cs`, `Views/PresetsPage.xaml(.cs)`, `ViewModels/PresetsViewModel.cs` (`Categories`, `CategoryIndex`, `PresetGroup`), `Lemon.Core/Configuration/AppSettings.cs` (`PresetCategoriesExpanded`), `Lemon.Core/Presets/Preset.cs` (`Summary`).

---

## 2026-10-30: The wheel key can be one side of the keyboard

| Windows | Mac |
|---|---|
| **Done** (the original) | **Partly**: compiles and its tests pass (2026-11-02); `CGEventSource.flagsState` checked on a Mac (2026-11-02): left Control reads `0x1`, right Control `0x2000`. Still not tried: that a chosen side opens the wheel and the other doesn't (needs a real drag) |

- With Shift, Ctrl or Alt as the wheel key, a **Side** list next to it picks **Either side** (the default), **Left** or **Right**. The other side then does nothing for the wheel, and keeps working as usual. Picking a key again goes back to Either.
- Windows: **Ctrl can now be the wheel key** (left, right or either). Mid-drag the hook swallows it, so it doesn't turn the drag into a copy. Win stays refused. Settings keep it in `WheelKey` as `LeftMenu`, `RightControl` and so on, so nothing new is saved and old settings mean Either.
- Mac: Control and Shift only, as those are the keys it can hold; ⌘ and ⌥ stay refused. `WheelKey.side` is optional, so old prefs decode as Either. Check on a Mac that `CGEventSource.flagsState` carries the left/right bits, and that a chosen side opens the wheel and the other doesn't.
- Windows files: `Lemon.Core/Wheel/WheelKeyName.cs` (+ test), `Lemon.App/Views/WheelTriggers.xaml(.cs)`, `Wheel/DragGestureMonitor.cs`, `App.xaml.cs`.
- Mac files: `Settings/Customize.swift` (`WheelKey.Side`, `on`, `isDown`, the *Side* picker), `Wheel/Wheel.swift` (`heldFlags`, `key`, `handle`, `holdEvent`, `track`), test in `Tests/LemonTests/UpscaleTests.swift` (`WheelKeySideTests`).
