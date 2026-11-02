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
