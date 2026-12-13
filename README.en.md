# NE_Tracker

A compact Windows tracker for sessions and attempts at the third checkpoint of Ending E in NieR: Automata.

[Русская версия](README.md) · **English**

The current version is **C#/WPF (.NET Framework 4.8)**. The Python version is kept as a reference in `archive/python-v0.1.0` and is no longer developed.

## Screenshots

| Main window | Session history |
|---|---|
| ![Main window](docs/screenshots/en/main.png) | ![History](docs/screenshots/en/history.png) |

| Analytics | Hotkey settings |
|---|---|
| ![Analytics](docs/screenshots/en/analytics.png) | ![Hotkeys](docs/screenshots/en/hotkeys.png) |

## Features

- start and stop the timer with `NumPad 0`; `Enter` only starts the timer;
- `NumPad .` disables the global key listener;
- every hotkey is rebindable in the **Hotkey settings** window;
- Russian and English UI with a single toggle whose caption shows the current language; the calendar and date formats follow the language;
- stage, extra lives and cause chain are registered from the numpad;
- local SQLite database with WAL and transactions;
- session and attempt history, inactive sessions can be deleted;
- automatic backup after each session plus manual export;
- export all sessions and attempts to CSV for Excel, both from the main window and from the history window;
- native WPF analytics: durations, stages, lives, causes and session comparison;
- dark theme, application and window icons.

## Running

Ready builds:

- `dist\release\NE_Tracker-v<version>-win64.zip` — folder with the exe and DLLs, no packer (recommended, fewer antivirus false positives);
- `dist\release\NE_Tracker-v<version>-win64-single.zip` — one exe with all dependencies inside (Costura.Fody).

Requires **.NET Framework 4.8**, which ships with Windows 10/11. Python, Streamlit and Node.js are not needed.

When a game runs elevated (for example from an elevated Steam), Windows does not pass keystrokes to a lower-privilege process. For that case the window shows a hint with a **Restart as administrator** button: the app starts without UAC, and the rights are raised on demand before you play.

Data is stored in `%LOCALAPPDATA%\NE_Tracker`. If an empty `portable.txt` sits next to `NE_Tracker.exe`, the database and backups go to the local `data` folder instead.

Session numbers come from the SQLite `id`, so the counter keeps growing after the history is cleared (empty history, next session `#7`). To reset it, run `python scripts/reset-sessions.py`: the script backs up the database, removes sessions and attempts, and starts numbering at `#1`.

## Building

Regular publish:

```powershell
.\scripts\build-wpf.ps1
```

Release archives for GitHub Releases (folder build and single exe, README and SHA-256):

```powershell
.\scripts\build-release.ps1
```

Archives and hashes appear in `dist\release`. The `.github/workflows/release.yml` workflow builds them for every `v*` tag.

Or manually:

```powershell
dotnet restore .\src\NE_Tracker\NE_Tracker.csproj
dotnet publish .\src\NE_Tracker\NE_Tracker.csproj -c Release -o .\dist\NE_Tracker-CSharp
```

## Icon

Put the source image into `assets/icon-source.png`, then run:

```powershell
python .\scripts\make_icon.py
```

The script creates `assets/NE_Tracker.ico` and copies the icons into `src/NE_Tracker/Assets`.

## Python reference

The Python version is archived in `archive/python-v0.1.0`: sources, tests, the Nuitka script and the old README.

## Tests

```powershell
dotnet run --project .\tests\NE_Tracker.Smoke\NE_Tracker.Smoke.csproj -c Release
```
