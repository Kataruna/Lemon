# Parity Log

Lemon has two separate apps: `windows/` (C# / WinUI) and `mac/` (Swift / SwiftUI). They share no code, so a change on one side has to be redone on the other by hand. This log tracks what changed on each side and whether the other side has it yet.

**How to use it**
- When you change a user-facing behavior on one side, add an entry at the top of the log.
- When you port it, change the other side's status to **Done** and note anything that came out different.
- To catch one side up, look for entries marked **To do** for that side.

Status: **Done** · **To do** · **Won't do** (with the reason) · **Partly** (say what's missing).

---

## 2026-12-22: Commands don't wait for big folders (Windows 0.6.1)

| Windows | Mac |
|---|---|
| **Done** (the original; built, wheel not tried by hand) | **Won't do**: not needed. The Mac only samples a folder (first 5,000 entries), so it never waits for a full listing |

- Folders dragged together with files: if listing the folders takes more than 0.3 s, the wheel opens on the Commands ring straight away and stays on it when the other rings join. Quick listings open as before. (Folders on their own already did this; see 2026-10-31.)
- Closing or reopening the wheel, or running a command, now stops the listing. It used to run to the end, so shaking again over a big folder piled up listings (the first one of a 50,000-file folder took 28 s).
- Windows files: `Lemon.App/Wheel/WheelWindow.xaml.cs` (`LoadAsync`, `_listing`), `ViewModels/QueueViewModel.cs` (`ExpandFolders`).

---

## 2026-11-02: Commands settings: a tab per kind, file types shown (Mac)

| Windows | Mac |
|---|---|
| **Done** (0.6.1; built, not looked at). A `SelectorBar` instead of chips; the types are beside the name, not under it | **Done** (the original; built, not looked at) |

- *Settings › Wheel › Commands* shows one list per kind, picked with chips (*Files*, *Folders*, *Links*, each with its count, also 0). *New Command…* starts on the chip that's open. The up / down buttons move a command past the next one of the same kind; the saved (wheel) order is unchanged.
- A Files command's row shows its file types under the name ("pdf, png", or "Any file" when empty).
- Mac files: `Settings/Customize.swift` (`commandTab`).
- Windows files: `Lemon.App/Views/WheelSettingsPage.xaml(.cs)` (`CommandTabs`, `BuildCommands`), `Views/CommandEditor.cs`.

---

## 2026-11-01: Lower idle memory in the tray

| Windows | Mac |
|---|---|
| **Done** (the original) | **To do**: check idle memory in Activity Monitor first; only worth it if it's high |

- With the window hidden in the tray, Lemon now gives its resident memory back to Windows 40 s after the last thing it did (the same timer that collects garbage after a batch, which now also runs after the window is hidden). Task Manager shows the drop at once. Only what the wheel and tray touch comes back, so the first shake after a long idle may fault a few pages in. It isn't done while the window is up.
- The .NET collector no longer runs a background collection thread and is set to give memory back sooner (`ConcurrentGarbageCollection` off, `GCConserveMemory` 5).
- Not compiled, run or measured: made in a Linux cloud session with no .NET or Windows. Reported idle: 42,740 K. Compare Task Manager's "Memory (active private working set)" for Lemon, a minute after closing the window to the tray.
- Windows files: `Lemon.App/Interop/Native.cs` (`TrimWorkingSet`), `App.xaml.cs` (`TrimMemoryLater`), `Views/MainWindow.xaml.cs` (`IsShown`), `Lemon.App.csproj`.

---

## 2026-10-31: Low-end computer mode

| Windows | Mac |
|---|---|
| **Done** (the original) | **To do**: add the switch and what it turns off; see below |

- **Settings › Performance › Low-end computer mode** (off by default). While it's on:
  - **One file converts at a time**, whatever "Files to convert at the same time" says (that box is greyed out; its value is kept for when the mode is turned off).
  - **The wheel is a plain pane**: no screenshot of what's behind it and no blur, and it shows and hides at once, without the pop, spin and bloom animations. Hovering a slice still lights it. The preview on the Wheel page shows the plain pane too; the Blur choice there is kept but has no effect until the mode is off.
  - **The window has no Mica backdrop**, only the plain window background. Turning the switch takes effect at once for the window and on the next wheel opening.
- Mac: the same idea with what the Mac has (the wheel's blur and its open/close animation, the one-at-a-time limit if it has one, the window's `NSVisualEffectView` background). Nothing is changed there yet.
- Not compiled, run or measured: made in a Linux cloud session with no .NET or Windows.
- Windows files: `Lemon.Core/Configuration/AppSettings.cs` (`LowEndMode`, `EffectiveParallelJobs`), `Lemon.App/ViewModels/QueueViewModel.cs`, `Wheel/WheelLook.cs` (`Blur` forced to 0), `Wheel/WheelWindow.xaml.cs` (`_lowEnd`), `Views/MainWindow.xaml.cs` (`ApplyBackdrop`), `Views/SettingsPage.xaml(.cs)`.

---

## 2026-10-31: Less GPU memory while hidden in the tray

| Windows | Mac |
|---|---|
| **Done** (the original) | **Won't do**: probably not needed. The main window is a SwiftUI `Window` scene, which drops its views when closed and builds them again on open. Not checked on a Mac |

- Closing the window to the tray (or starting in the tray) now turns Mica off and swaps the open page for an empty one, so the GPU memory behind Mica's blurred wallpaper and the page's text, icons and lists is let go. Opening Lemon from the tray puts Mica back and reopens the tab that was open, before the window shows. The queue is untouched, since it doesn't live in the page.
- Like switching tabs, this resets the page itself: scroll position, the selected preset on Presets. The first-run guide is kept as it is, and so is a page with a dialog still open.
- Not compiled, run or measured: made in a Linux cloud session with no .NET or Windows. To check, compare Task Manager's "Dedicated GPU memory" for Lemon with the window open and after closing it to the tray.
- Windows files: `Lemon.App/Views/MainWindow.xaml.cs` (`Sleep`, `Wake`, `PageFor`), new `Views/BlankPage.xaml(.cs)`, `App.xaml.cs` (sleep when starting in the tray; `TrimMemoryLater` now internal).

---

## 2026-10-31: Commands ring shows right away for dragged folders

| Windows | Mac |
|---|---|
| **Done** (the original) | **Won't do**: not needed. The Mac only samples a folder (first 5,000 entries) before showing the wheel, so it never waited for a full listing |

- Shaking a dragged folder used to show an empty wheel for about a second before the Commands ring came up: the wheel listed every file in the folder and its subfolders (to know which formats to offer) before putting up any ring. Commands only need the folders themselves, so when only folders are dragged and there's a command for folders, the Commands ring now goes up straight away. The other rings (Convert, Optimize…) join once the listing finishes, without the Commands slices popping in a second time.
- Dropping on a command (or picking it with the wheel key) runs it straight away too, instead of waiting for the listing. A drop on the middle still waits, since it adds every file inside.
- Not compiled or run: made in a Linux cloud session with no .NET or Windows.
- Windows files: `Lemon.App/Wheel/WheelWindow.xaml.cs` (`LoadAsync`, `ShowPlan`, `ReadyNow`, `_commandsEarly`).
