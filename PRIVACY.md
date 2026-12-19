# Lemon privacy policy

*Last updated: 19 December 2026*

This covers Lemon for Windows and Lemon for Mac. Both work the same way: everything happens on your computer. Lemon has no account, no telemetry, no analytics, no ads and no server of its own. It never uploads your files, file names, paths, commands or settings anywhere.

## Files and folders you give it

Lemon reads only the files, folders and links you drop on it, drag onto the wheel or pick from its right-click menu, and, on Windows, the files selected in File Explorer when you hold the wheel key. It converts them with its built-in libraries or with the converters on your computer (ImageMagick, FFmpeg, Pandoc, LibreOffice, Ghostscript), and writes the results next to the originals or where you tell it to. Background removal and AI upscaling run on your own computer too.

Lemon doesn't keep a history of what you converted. The queue in its window lasts until you clear it or close Lemon. A few conversions use a short-lived scratch folder in your system's temp folder, removed when they finish.

## Mouse and keyboard

To open the wheel when you shake the mouse or press the wheel key during a drag, Lemon watches mouse and keyboard input system-wide (on the Mac, this is what the Accessibility permission is for). It only looks for its own gestures and keys as they happen. It doesn't record, store or send what you type or where you move the mouse.

## Your own commands

The Commands ring runs command lines that you write yourself in *Settings › Wheel › Commands*, with the dragged file, folder or link filled in. They're saved with your settings. On Windows, each run writes the command to a temporary script in `%TEMP%\Lemon\Commands`, deleted when the command ends. What a command does, including any network use, is up to that command and its program, not Lemon. If a command fails, Lemon shows its name and the end of what it printed; it doesn't save that output.

## The internet

Lemon connects to the internet in only these cases:

| When | Where | What is sent |
|---|---|---|
| Lemon starts, if *Check for updates when Lemon starts* is on (it is by default; turn it off in *Settings › About*) | `api.github.com`, to read the list of Lemon releases | An ordinary web request with Lemon's version number in the User-Agent (for example `Lemon/0.6.0`). Nothing about you or your files. Nothing is downloaded or installed by itself. |
| You click *Download* for an AI model in Settings | `huggingface.co` (background removal) or `github.com` (upscaling) | An ordinary request for the model file. |
| You click a link, such as an update notice or a converter's download page | Your web browser opens the page | Whatever your browser sends. |
| You install converters from the welcome guide | winget on Windows, Homebrew on Mac | Those tools contact their own sources under their own privacy terms. |

As with any web request, the site you connect to sees your IP address. GitHub and Hugging Face handle that under their own privacy policies ([GitHub](https://docs.github.com/site-policy/privacy-policies/github-general-privacy-statement), [Hugging Face](https://huggingface.co/privacy)). Lemon itself receives nothing.

## What Lemon stores on your computer

| What | Windows | Mac |
|---|---|---|
| Settings, presets, wheel setup and your commands, plus any output folder and converter locations you picked (so these hold folder paths) | `%LOCALAPPDATA%\Lemon\settings.json` and `presets.json` | `defaults` domain `com.sarabunari.lemon` |
| Downloaded AI models | `%LOCALAPPDATA%\Lemon\models` | `~/Library/Application Support/Lemon/models` |
| Error log | `%LOCALAPPDATA%\Lemon\errors.log` | None (errors show on the file's row) |
| Right-click menu and start with Windows, if you turn them on | Entries under `HKEY_CURRENT_USER` in the registry | None |

The Windows error log holds the time, what Lemon was doing and the technical error for unexpected failures. Errors often include the name and path of the file involved. The log stays on your computer, is never sent anywhere and starts over once it passes 512 KB. It leaves your computer only if you attach it to an issue report yourself, so look through it before you do.

## Removing it

- **Windows:** uninstalling the installed version removes the app, the right-click menu and start with Windows. For the portable version, switch off the right-click menu and start with Windows in Lemon's Settings before deleting the file. To remove settings, presets, commands, models and the error log too, delete the `%LOCALAPPDATA%\Lemon` folder. Lemon's temporary files are in `%TEMP%\Lemon`, which you can also delete. You can delete `errors.log` alone at any time.
- **Mac:** move Lemon.app to the Trash, then delete `~/Library/Application Support/Lemon` and run `defaults delete com.sarabunari.lemon` in Terminal. With Homebrew, `brew uninstall --zap --cask lemon` does all of that.

## Sharing

Lemon doesn't collect personal data, so it has nothing to sell or share. If you report a problem on the [issue tracker](https://github.com/Kataruna/Lemon/issues), what you post there is public and handled under GitHub's terms.

## Changes and contact

Changes to this policy are made in this file, and its history is on GitHub. Questions go to the [issue tracker](https://github.com/Kataruna/Lemon/issues).
