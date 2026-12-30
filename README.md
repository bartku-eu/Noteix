<p align="center">
  <img src="src/Noteix.Desktop/Assets/Noteix.png" width="128" alt="Noteix" />
</p>

<h1 align="center">Noteix</h1>

<p align="center">
  A simple, modern text and code editor for Windows — tabs, project tree, document comparison, TextMate syntax highlighting and consistent themes in one lightweight tool.
</p>

<p align="center">
  Status: <strong>RC</strong> · Build <strong>261230015</strong> · Windows 11 x64 (desktop + Surface Go 2 at 150% scaling)
</p>

<p align="center">
  <a href="README.pl.md">Polski</a>
</p>

## Screenshots

Screenshots rendered with `Avalonia.Headless` for the **RC · Build 261230015** build. Full gallery: [docs/SCREENSHOTS.md](docs/SCREENSHOTS.md).

| Home | Tabbed editor |
| :---: | :---: |
| ![Home](docs/screenshots/01-home.png) | ![Tabbed editor](docs/screenshots/02-editor.png) |

| Project folder | Document comparison |
| :---: | :---: |
| ![Project folder](docs/screenshots/03-project.png) | ![Document comparison](docs/screenshots/04-compare.png) |

| Application menu | Settings |
| :---: | :---: |
| ![Application menu](docs/screenshots/05-menu.png) | ![Settings](docs/screenshots/06-settings.png) |

| Dark editor | Dark menu |
| :---: | :---: |
| ![Dark editor](docs/screenshots/09-dark-editor.png) | ![Dark menu](docs/screenshots/10-dark-menu.png) |

| Tab scrolling | Top-bar search |
| :---: | :---: |
| ![Tab scrolling](docs/screenshots/14-tab-scroll.png) | ![Top-bar search](docs/screenshots/15-top-search.png) |

| Home settings | Favorites on Home |
| :---: | :---: |
| ![Home settings](docs/screenshots/16-home-settings.png) | ![Favorites](docs/screenshots/17-home-favorites.png) |

| About | About (dark) |
| :---: | :---: |
| ![About](docs/screenshots/07-about.png) | ![About dark](docs/screenshots/24-about-dark.png) |

## Releases

Current prerelease: **[Noteix RC · Build 261230015](https://github.com/bartku-eu/Noteix/releases/tag/rc-261230015)** — Windows 11 x64.

| Package | What it is | Requirement |
| --- | --- | --- |
| [Noteix-RC-261230015-Windows-x64-Framework-Dependent.zip](https://github.com/bartku-eu/Noteix/releases/download/rc-261230015/Noteix-RC-261230015-Windows-x64-Framework-Dependent.zip) | Application only; uses the .NET runtime installed on the machine | .NET 10 Runtime (x64) installed |
| [Noteix-RC-261230015-Windows-x64-Self-Contained.zip](https://github.com/bartku-eu/Noteix/releases/download/rc-261230015/Noteix-RC-261230015-Windows-x64-Self-Contained.zip) | Application with the complete .NET runtime bundled | None — extract and run `Noteix.Desktop.exe` |

Both packages contain the application files at the ZIP root; extract to a writable folder and run `Noteix.Desktop.exe`. SHA-256 checksums and release notes are attached to the GitHub Release.

## Features

- **Interface:** 36 DIP top bar with optically centred icons — Home shows `+ New file`, `Open folder` and `Open file`, while an open document/folder brings back undo/redo (20% smaller), Open folder, Save, Save As and Save All; a right-side single-pill search field (`Ctrl+K`) and window controls; logo swaps to a hamburger on hover, and the open menu uses a clickable X + “Zamknij menu” in the same slot; square 180 × 36 DIP tabs touching edge to edge above the editor, with scroll arrows on overflow; compact project sidebar touching the tab strip, with project switcher, `+` menu for new file/folder, project tabs, “Close project” and a “No project” single-file mode; Home action tiles fill three equal columns; syntax gutter with breathing room around line numbers. Closing the last document opens Home, and closing Home exits the app.
- **Home screen:** new tabs open the Home screen by default (an option in Home settings switches to a blank new file); compact left-aligned brand header, Home settings button, action tiles, recent files/folders and Favorites (add any file or folder from the project tree or recents).
- **Themes:** 5 colour palettes (Classic, Graphite, Ocean Deep, Plum Dusk, Sand), each in light and dark variants; “Icons above editor” setting.
- **Editing and files:** new documents, open, save and Save As, drag-and-drop onto the window, undo/redo, comments, duplicate/move lines, auto-indent and bracket highlighting.
- **Encodings and saving:** UTF-8, UTF-8 BOM, UTF-16 LE/BE, Windows-1250; preserves CRLF, LF, CR and mixed line endings; atomic save and protection against overwriting external changes.
- **TextMate highlighting:** C#/CSX, XAML/AXAML, XML, Razor/Blazor, HTML, CSS/SCSS, JavaScript/TypeScript, JSX/TSX, JSON/JSONC, YAML, Markdown, INI and SQL.
- **Folders and projects:** open any folder as a project, filtered file tree with type icons, project tabs and project switching, external files in project tabs, context-menu file operations, Back/Forward history, project-wide search (`Ctrl+Shift+F`).
- **Panes and comparison:** two independent editor panes, optional scroll sync, side-by-side document comparison with change markers and `F7` / `Shift+F7` navigation, minimap.
- **Sessions and recovery:** restores tabs, folders, panes and cursors after restart, periodic recovery copies for unsaved text, file-change monitoring.

## Keyboard shortcuts

| Action | Shortcut |
| --- | --- |
| New tab / document | `Ctrl+T` / `Ctrl+N` |
| Open folder | `Ctrl+Shift+O` |
| Open / save / save as | `Ctrl+O` / `Ctrl+S` / `Ctrl+Shift+S` |
| Save all | `Ctrl+Alt+S` |
| Search in project | `Ctrl+Shift+F` |
| Find / replace / go to line | `Ctrl+F` / `Ctrl+H` / `Ctrl+G` |
| Close tab | `Ctrl+W` |
| Next / previous tab | `Ctrl+Tab` / `Ctrl+Shift+Tab` |
| File history | `Alt+←` / `Alt+→` |
| Comment / duplicate / move line | `Ctrl+/` / `Ctrl+Shift+D` / `Alt+↑`, `Alt+↓` |
| Undo / redo | `Ctrl+Z` / `Ctrl+Y` |
| Next / previous difference | `F7` / `Shift+F7` |
| Zoom in / out | `Ctrl++` / `Ctrl+-` or `Ctrl` + wheel |

## Tech stack

| Area | Details |
| --- | --- |
| Language | C# / .NET 10 |
| UI | Avalonia 11.3.22, AvaloniaEdit 11.3.0, CommunityToolkit.Mvvm |
| Highlighting | TextMateSharp |
| Platform | Windows 11 x64 desktop + Surface Go 2 (150%); Linux planned after RTM |
| Build | `YYMMDDNNN` Build ID in `build-state.json`; current `RC · Build 261230015` |

## Getting started

Requires the .NET 10 SDK. Run from source with `dotnet run --project src/Noteix.Desktop`. Standard build: `./tools/build.sh` (allocates a Build ID and writes `artifacts/build-<ID>/`).

```bash
dotnet test Noteix.slnx -c Release /p:BuildId=<ID> /p:Phase=RC
```

Tests: **300/301** pass on Linux; the only exception is `ReadOnlyFileIsNotModified` (root ignores the attribute). Full Windows 11 / Surface Go 2 / 150% verification remains with the owner. Session data lives in `%LOCALAPPDATA%/Noteix/sessions` (atomic writes, SHA-256, `.bak`; copies are unencrypted, 64 MB limit).

## Limitations

- No IntelliSense/compiler diagnostics, no merge of differences, no UTF-32; files over 20 MB require confirmation. Undo history is not restored after restart.

## Documentation

[Release.md](Release.md) · [docs/CHANGELOG.md](docs/CHANGELOG.md) · [docs/VALIDATION.md](docs/VALIDATION.md) · [docs/SCREENSHOTS.md](docs/SCREENSHOTS.md) · [docs/UI_REFINEMENTS.md](docs/UI_REFINEMENTS.md) · [docs/ARCHITECTURE.md](docs/ARCHITECTURE.md)

## License

MIT — see [LICENSE](LICENSE).

© 2026 BARTKU.EU · [bartku.eu](https://bartku.eu) · [github.bartku.eu](https://github.bartku.eu)
