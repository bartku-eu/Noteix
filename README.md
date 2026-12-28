<p align="center">
  <img src="src/Noteix.Desktop/Assets/Noteix.png" width="128" alt="Noteix" />
</p>

<h1 align="center">Noteix</h1>

<p align="center">
  <strong>PL:</strong> Prosty, nowoczesny edytor tekstu i kodu dla Windows — karty, drzewo projektu, porównywanie dokumentów, kolorowanie TextMate i spójne motywy w jednym lekkim narzędziu.<br />
  <strong>EN:</strong> A simple, modern text and code editor for Windows — tabs, project tree, document comparison, TextMate syntax highlighting and consistent themes in one lightweight tool.
</p>

<p align="center">
  Status: <strong>RC</strong> · Build <strong>261227011</strong> · Windows 11 x64 (desktop + Surface Go 2 at 150% scaling)
</p>

## Zrzuty ekranu / Screenshots

Zrzuty wykonane przez `Avalonia.Headless` na wersji **RC · Build 261227011** (headless UI renders of the RC build). Pełna galeria / full gallery: [docs/SCREENSHOTS.md](docs/SCREENSHOTS.md).

| Strona startowa / Home | Edytor z kartami / Tabbed editor |
| :---: | :---: |
| ![Strona startowa](docs/screenshots/01-home.png) | ![Edytor](docs/screenshots/02-editor.png) |

| Folder projektu / Project folder | Porównywanie dokumentów / Document comparison |
| :---: | :---: |
| ![Folder projektu](docs/screenshots/03-project.png) | ![Porównywanie](docs/screenshots/04-compare.png) |

| Menu aplikacji / Application menu | Ustawienia / Settings |
| :---: | :---: |
| ![Menu aplikacji](docs/screenshots/05-menu.png) | ![Ustawienia](docs/screenshots/06-settings.png) |

| Ciemny edytor / Dark editor | Ciemne menu / Dark menu |
| :---: | :---: |
| ![Ciemny edytor](docs/screenshots/09-dark-editor.png) | ![Ciemne menu](docs/screenshots/10-dark-menu.png) |

## Funkcje / Features

### Polski

- **Interfejs:** własna nieprzezroczysta belka okna, spójna powierzchnia kart i edytora, aktywne karty o stałej szerokości 200 DIP, menu główne z sekcjami Plik / Widok / Dokumenty / Edytor.
- **Motywy:** 5 palet kolorystycznych (Klasyczna, Grafit, Głębia oceanu, Śliwkowy zmierzch, Piaskowa), każda w wariancie jasnym i ciemnym; ustawienie „Ikony nad edytorem”.
- **Edycja i pliki:** nowe dokumenty, otwieranie, zapis i „Zapisz jako”, przeciąganie plików na okno, Undo/Redo, komentarze, duplikowanie i przesuwanie wierszy, auto-wcięcie, podświetlanie nawiasów.
- **Kodowania i zapis:** UTF-8, UTF-8 BOM, UTF-16 LE/BE, Windows-1250; zachowanie CRLF, LF, CR i mieszanych zakończeń linii; zapis atomowy i ochrona przed nadpisaniem zmian zewnętrznych.
- **Kolorowanie TextMate:** C#/CSX, XAML/AXAML, XML, Razor/Blazor, HTML, CSS/SCSS, JavaScript/TypeScript, JSX/TSX, JSON/JSONC, YAML, Markdown, INI i SQL.
- **Foldery i projekty:** otwieranie folderu jako przestrzeni roboczej, drzewo plików z filtrowaniem i ikonami typów, operacje z menu kontekstowego, historia Wstecz/Dalej, wyszukiwanie w plikach projektu (`Ctrl+Shift+F`).
- **Panele i porównywanie:** dwa niezależne panele edytora, synchronizacja przewijania, porównywanie dokumentów ze znacznikami różnic i nawigacją `F7` / `Shift+F7`, minimapa.
- **Sesje i odzyskiwanie:** przywracanie kart, folderów, paneli i kursorów po restarcie, kopie odzyskiwania niezapisanego tekstu, monitor zmian plików.

### Skróty klawiszowe / Keyboard shortcuts

| Akcja / Action | Skrót / Shortcut |
| --- | --- |
| Nowa karta / nowy dokument (New tab / document) | `Ctrl+T` / `Ctrl+N` |
| Otwórz folder (Open folder) | `Ctrl+Shift+O` |
| Otwórz / zapisz / zapisz jako (Open / save / save as) | `Ctrl+O` / `Ctrl+S` / `Ctrl+Shift+S` |
| Zapisz wszystkie (Save all) | `Ctrl+Alt+S` |
| Szukaj w plikach projektu (Search in project) | `Ctrl+Shift+F` |
| Znajdź / zamień / przejdź do wiersza (Find / replace / go to line) | `Ctrl+F` / `Ctrl+H` / `Ctrl+G` |
| Zamknij kartę (Close tab) | `Ctrl+W` |
| Następna / poprzednia karta (Next / previous tab) | `Ctrl+Tab` / `Ctrl+Shift+Tab` |
| Historia plików (File history) | `Alt+←` / `Alt+→` |
| Komentarz / duplikuj / przesuń wiersz (Comment / duplicate / move line) | `Ctrl+/` / `Ctrl+Shift+D` / `Alt+↑`, `Alt+↓` |
| Cofnij / ponów (Undo / redo) | `Ctrl+Z` / `Ctrl+Y` |
| Następna / poprzednia różnica (Next / previous difference) | `F7` / `Shift+F7` |
| Powiększ / pomniejsz (Zoom in / out) | `Ctrl++` / `Ctrl+-` lub `Ctrl` + rolka / wheel |

### English

- **Interface:** custom opaque window bar, consistent card and editor surfaces, fixed 200 DIP active tabs, main menu with File / View / Documents / Editor sections.
- **Themes:** 5 colour palettes (Classic, Graphite, Ocean Deep, Plum Dusk, Sand), each in light and dark variants; “Icons above editor” setting.
- **Editing and files:** new documents, open, save and Save As, drag-and-drop onto the window, undo/redo, comments, duplicate/move lines, auto-indent and bracket highlighting.
- **Encodings and saving:** UTF-8, UTF-8 BOM, UTF-16 LE/BE, Windows-1250; preserves CRLF, LF, CR and mixed line endings; atomic save and protection against overwriting external changes.
- **TextMate highlighting:** C#/CSX, XAML/AXAML, XML, Razor/Blazor, HTML, CSS/SCSS, JavaScript/TypeScript, JSX/TSX, JSON/JSONC, YAML, Markdown, INI and SQL.
- **Folders and projects:** open any folder as a workspace, filtered file tree with type icons, context-menu file operations, Back/Forward history, project-wide search (`Ctrl+Shift+F`).
- **Panes and comparison:** two independent editor panes, optional scroll sync, side-by-side document comparison with change markers and `F7` / `Shift+F7` navigation, minimap.
- **Sessions and recovery:** restores tabs, folders, panes and cursors after restart, periodic recovery copies for unsaved text, file-change monitoring.

## Technologia / Tech stack

| Obszar / Area | Szczegóły / Details |
| --- | --- |
| Język / Language | C# / .NET 10 |
| UI | Avalonia 11.3.22, AvaloniaEdit 11.3.0, CommunityToolkit.Mvvm |
| Kolorowanie / Highlighting | TextMateSharp |
| Platforma / Platform | Windows 11 x64 desktop + Surface Go 2 (150%); Linux planned after RTM |
| Build | `YYMMDDNNN` Build ID in `build-state.json`; current `RC · Build 261227011` |

## Uruchomienie / Getting started

**PL:** Wymagany .NET 10 SDK. Uruchomienie ze źródeł: `dotnet run --project src/Noteix.Desktop`. Standardowy build: `./tools/build.sh` (przydziela Build ID i zapisuje artefakt w `artifacts/build-<ID>/`).

**EN:** Requires the .NET 10 SDK. Run from source with `dotnet run --project src/Noteix.Desktop`. Standard build: `./tools/build.sh` (allocates a Build ID and writes `artifacts/build-<ID>/`).

```bash
dotnet test Noteix.slnx -c Release /p:BuildId=<ID> /p:Phase=RC
```

**PL:** Testy: **263/264** przechodzi na Linux; jedyny wyjątek to `ReadOnlyFileIsNotModified` (root ignoruje atrybut). Pełna weryfikacja Windows 11 / Surface Go 2 / 150% pozostaje po stronie użytkownika. Dane sesji: `%LOCALAPPDATA%/Noteix/sessions` (zapis atomowy, SHA-256, `.bak`; kopie nie są szyfrowane, limit 64 MB).

**EN:** Tests: **263/264** pass on Linux; the only exception is `ReadOnlyFileIsNotModified` (root ignores the attribute). Full Windows 11 / Surface Go 2 / 150% verification remains with the owner. Session data lives in `%LOCALAPPDATA%/Noteix/sessions` (atomic writes, SHA-256, `.bak`; copies are unencrypted, 64 MB limit).

## Ograniczenia / Limitations

- **PL:** Brak IntelliSense/diagnostyki kompilatora, brak scalania różnic, brak UTF-32; pliki powyżej 20 MB wymagają potwierdzenia. Undo nie jest odtwarzane po restarcie.
- **EN:** No IntelliSense/compiler diagnostics, no merge of differences, no UTF-32; files over 20 MB require confirmation. Undo history is not restored after restart.

## Dokumentacja / Documentation

[Release.md](Release.md) · [docs/CHANGELOG.md](docs/CHANGELOG.md) · [docs/VALIDATION.md](docs/VALIDATION.md) · [docs/SCREENSHOTS.md](docs/SCREENSHOTS.md) · [docs/UI_REFINEMENTS.md](docs/UI_REFINEMENTS.md) · [docs/ARCHITECTURE.md](docs/ARCHITECTURE.md)

## Licencja / License

MIT — zobacz [LICENSE](LICENSE). / MIT — see [LICENSE](LICENSE).

© 2026 Bartosz Kuźduba · [github.com/bartku-eu](https://github.com/bartku-eu)
