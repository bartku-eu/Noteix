<p align="center">
  <img src="src/Noteix.Desktop/Assets/Noteix.png" width="128" alt="Noteix" />
</p>

<h1 align="center">Noteix</h1>

<p align="center">
  Prosty, nowoczesny edytor tekstu i kodu dla Windows — karty, drzewo projektu, porównywanie dokumentów, kolorowanie TextMate i spójne motywy w jednym lekkim narzędziu.
</p>

<p align="center">
  Status: <strong>RC</strong> · Build <strong>261230015</strong> · Windows 11 x64 (desktop + Surface Go 2 przy 150%)
</p>

<p align="center">
  <a href="README.md">English</a>
</p>

## Zrzuty ekranu

Zrzuty wykonane przez `Avalonia.Headless` na wersji **RC · Build 261230015**. Pełna galeria: [docs/SCREENSHOTS.md](docs/SCREENSHOTS.md).

| Strona startowa | Edytor z kartami |
| :---: | :---: |
| ![Strona startowa](docs/screenshots/01-home.png) | ![Edytor z kartami](docs/screenshots/02-editor.png) |

| Folder projektu | Porównywanie dokumentów |
| :---: | :---: |
| ![Folder projektu](docs/screenshots/03-project.png) | ![Porównywanie dokumentów](docs/screenshots/04-compare.png) |

| Menu aplikacji | Ustawienia |
| :---: | :---: |
| ![Menu aplikacji](docs/screenshots/05-menu.png) | ![Ustawienia](docs/screenshots/06-settings.png) |

| Ciemny edytor | Ciemne menu |
| :---: | :---: |
| ![Ciemny edytor](docs/screenshots/09-dark-editor.png) | ![Ciemne menu](docs/screenshots/10-dark-menu.png) |

| Przewijanie kart | Wyszukiwarka w belce |
| :---: | :---: |
| ![Przewijanie kart](docs/screenshots/14-tab-scroll.png) | ![Wyszukiwarka w belce](docs/screenshots/15-top-search.png) |

| Ustawienia strony głównej | Ulubione na stronie głównej |
| :---: | :---: |
| ![Ustawienia strony głównej](docs/screenshots/16-home-settings.png) | ![Ulubione](docs/screenshots/17-home-favorites.png) |

| O aplikacji | O aplikacji (ciemny) |
| :---: | :---: |
| ![O aplikacji](docs/screenshots/07-about.png) | ![O aplikacji — ciemny](docs/screenshots/24-about-dark.png) |

## Wydania

Aktualny prerelease: **[Noteix RC · Build 261230015](https://github.com/bartku-eu/Noteix/releases/tag/rc-261230015)** — Windows 11 x64.

| Paczka | Co zawiera | Wymagania |
| --- | --- | --- |
| [Noteix-RC-261230015-Windows-x64-Framework-Dependent.zip](https://github.com/bartku-eu/Noteix/releases/download/rc-261230015/Noteix-RC-261230015-Windows-x64-Framework-Dependent.zip) | Sama aplikacja; korzysta z zainstalowanego środowiska .NET | Zainstalowany .NET 10 Runtime (x64) |
| [Noteix-RC-261230015-Windows-x64-Self-Contained.zip](https://github.com/bartku-eu/Noteix/releases/download/rc-261230015/Noteix-RC-261230015-Windows-x64-Self-Contained.zip) | Aplikacja z dołączonym pełnym środowiskiem .NET | Brak — wystarczy rozpakować i uruchomić `Noteix.Desktop.exe` |

Obie paczki to spakowane pliki aplikacji w katalogu głównym ZIP; wystarczy rozpakować do zapisywalnego folderu i uruchomić `Noteix.Desktop.exe`. Sumy SHA-256 i opis wydania znajdują się na stronie GitHub Release.

## Funkcje

- **Interfejs:** własna nieprzezroczysta belka okna 36 DIP z ikonami wyrównanymi do wspólnej osi optycznej — na stronie głównej `+ Nowy plik`, `Otwórz folder` i `Otwórz plik`, a przy otwartym dokumencie/folderze Cofnij/Ponów (o 20% mniejsze), Otwórz folder, Zapisz, Zapisz jako i Zapisz wszystkie; logo zmieniające się w hamburgera na hover, otwarte menu z klikalnym X + „Zamknij menu” w tym samym miejscu; jedna pigułka wyszukiwania (`Ctrl+K`) z lupą, polem i krzyżykiem; aktywne karty o stałej szerokości 180 × 36 DIP z przewijaniem i strzałkami przy nadmiarze; kompaktowy sidebar projektu stykający się z paskiem kart, z menu `+` (nowy plik/folder), zakładkami projektu, akcją „Zamknij projekt” i trybem „Bez projektu”; kafle akcji na stronie głównej w trzech równych kolumnach; gutter z oddechem wokół numerów linii. Zamknięcie ostatniego dokumentu otwiera stronę główną, a zamknięcie strony głównej zamyka aplikację.
- **Strona główna:** nowa karta domyślnie otwiera ekran główny (opcja w ustawieniach strony głównej: nowy pusty plik); kompaktowy lewy nagłówek, przycisk ustawień strony głównej, kafle akcji, ostatnie pliki/foldery i Ulubione (dodawanie plików i folderów z drzewa lub ostatnich).
- **Motywy:** 5 palet kolorystycznych (Klasyczna, Grafit, Głębia oceanu, Śliwkowy zmierzch, Piaskowa), każda w wariancie jasnym i ciemnym; ustawienie „Ikony nad edytorem”.
- **Edycja i pliki:** nowe dokumenty, otwieranie, zapis i „Zapisz jako”, przeciąganie plików na okno, Undo/Redo, komentarze, duplikowanie i przesuwanie wierszy, auto-wcięcie, podświetlanie nawiasów.
- **Kodowania i zapis:** UTF-8, UTF-8 BOM, UTF-16 LE/BE, Windows-1250; zachowanie CRLF, LF, CR i mieszanych zakończeń linii; zapis atomowy i ochrona przed nadpisaniem zmian zewnętrznych.
- **Kolorowanie TextMate:** C#/CSX, XAML/AXAML, XML, Razor/Blazor, HTML, CSS/SCSS, JavaScript/TypeScript, JSX/TSX, JSON/JSONC, YAML, Markdown, INI i SQL.
- **Foldery i projekty:** otwieranie folderu jako przestrzeni roboczej, drzewo plików z filtrowaniem i ikonami typów, operacje z menu kontekstowego, historia Wstecz/Dalej, wyszukiwanie w plikach projektu (`Ctrl+Shift+F`).
- **Panele i porównywanie:** dwa niezależne panele edytora, synchronizacja przewijania, porównywanie dokumentów ze znacznikami różnic i nawigacją `F7` / `Shift+F7`, minimapa.
- **Sesje i odzyskiwanie:** przywracanie kart, folderów, paneli i kursorów po restarcie, kopie odzyskiwania niezapisanego tekstu, monitor zmian plików.

## Skróty klawiszowe

| Akcja | Skrót |
| --- | --- |
| Nowa karta / nowy dokument | `Ctrl+T` / `Ctrl+N` |
| Otwórz folder | `Ctrl+Shift+O` |
| Otwórz / zapisz / zapisz jako | `Ctrl+O` / `Ctrl+S` / `Ctrl+Shift+S` |
| Zapisz wszystkie | `Ctrl+Alt+S` |
| Szukaj w plikach projektu | `Ctrl+Shift+F` |
| Znajdź / zamień / przejdź do wiersza | `Ctrl+F` / `Ctrl+H` / `Ctrl+G` |
| Zamknij kartę | `Ctrl+W` |
| Następna / poprzednia karta | `Ctrl+Tab` / `Ctrl+Shift+Tab` |
| Historia plików | `Alt+←` / `Alt+→` |
| Komentarz / duplikuj / przesuń wiersz | `Ctrl+/` / `Ctrl+Shift+D` / `Alt+↑`, `Alt+↓` |
| Cofnij / ponów | `Ctrl+Z` / `Ctrl+Y` |
| Następna / poprzednia różnica | `F7` / `Shift+F7` |
| Powiększ / pomniejsz | `Ctrl++` / `Ctrl+-` lub `Ctrl` + rolka |

## Technologia

| Obszar | Szczegóły |
| --- | --- |
| Język | C# / .NET 10 |
| UI | Avalonia 11.3.22, AvaloniaEdit 11.3.0, CommunityToolkit.Mvvm |
| Kolorowanie | TextMateSharp |
| Platforma | Windows 11 x64 desktop + Surface Go 2 (150%); Linux planowany po RTM |
| Build | `YYMMDDNNN` Build ID w `build-state.json`; obecnie `RC · Build 261230015` |

## Uruchomienie

Wymagany .NET 10 SDK. Uruchomienie ze źródeł: `dotnet run --project src/Noteix.Desktop`. Standardowy build: `./tools/build.sh` (przydziela Build ID i zapisuje artefakt w `artifacts/build-<ID>/`).

```bash
dotnet test Noteix.slnx -c Release /p:BuildId=<ID> /p:Phase=RC
```

Testy: **300/301** przechodzi na Linux; jedyny wyjątek to `ReadOnlyFileIsNotModified` (root ignoruje atrybut). Pełna weryfikacja Windows 11 / Surface Go 2 / 150% pozostaje po stronie użytkownika. Dane sesji: `%LOCALAPPDATA%/Noteix/sessions` (zapis atomowy, SHA-256, `.bak`; kopie nie są szyfrowane, limit 64 MB).

## Ograniczenia

- Brak IntelliSense/diagnostyki kompilatora, brak scalania różnic, brak UTF-32; pliki powyżej 20 MB wymagają potwierdzenia. Undo nie jest odtwarzane po restarcie.

## Dokumentacja

[Release.md](Release.md) · [docs/CHANGELOG.md](docs/CHANGELOG.md) · [docs/VALIDATION.md](docs/VALIDATION.md) · [docs/SCREENSHOTS.md](docs/SCREENSHOTS.md) · [docs/UI_REFINEMENTS.md](docs/UI_REFINEMENTS.md) · [docs/ARCHITECTURE.md](docs/ARCHITECTURE.md)

## Licencja

MIT — zobacz [LICENSE](LICENSE).

© 2026 BARTKU.EU · [bartku.eu](https://bartku.eu) · [github.bartku.eu](https://github.bartku.eu)
