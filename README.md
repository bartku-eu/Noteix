<p align="center">
  <img src="src/Noteix.Desktop/Assets/Noteix.png" width="128" alt="Noteix" />
</p>

<h1 align="center">Noteix</h1>

<p align="center">
  <strong>Prosty, nowoczesny edytor tekstu i kodu dla Windows.</strong><br />
  Karty, drzewo projektu, porównywanie dokumentów, kolorowanie TextMate i spójne motywy w jednym lekkim narzędziu.
</p>

<p align="center">
  Aktualny build: <strong>RC · Build 261227011</strong> · Windows 11 desktop + Surface Go 2 (150%)
</p>

## Zrzuty ekranu

Zrzuty wykonane przez `Avalonia.Headless` na wersji **RC · Build 261227011**. Pełna galeria: [docs/SCREENSHOTS.md](docs/SCREENSHOTS.md).

| Strona startowa | Edytor z kartami |
| :---: | :---: |
| ![Strona startowa](docs/screenshots/01-home.png) | ![Edytor](docs/screenshots/02-editor.png) |

| Folder projektu | Porównywanie dokumentów |
| :---: | :---: |
| ![Folder projektu](docs/screenshots/03-project.png) | ![Porównywanie](docs/screenshots/04-compare.png) |

| Menu aplikacji | Ustawienia |
| :---: | :---: |
| ![Menu aplikacji](docs/screenshots/05-menu.png) | ![Ustawienia](docs/screenshots/06-settings.png) |

| Ciemny edytor | Ciemne menu |
| :---: | :---: |
| ![Ciemny edytor](docs/screenshots/09-dark-editor.png) | ![Ciemne menu](docs/screenshots/10-dark-menu.png) |

## Funkcje

### Interfejs i wygląd

- Własna, w pełni nieprzezroczysta belka okna (bez akrylu, blur, mica i glass), oddzielona cienką linią od zawartości.
- Spójna powierzchnia `TabSurface` dla belki, kart, paska narzędzi, menu i edytora; dialogi i karty wewnętrzne korzystają z `CardSurface`.
- Aktywna karta o stałej szerokości **200 DIP**, z zaokrąglonymi górnymi i wklęsłymi dolnymi narożnikami, obramowaniem `Hairline` i przycinaniem długich tytułów.
- Menu główne nachodzące na belkę: nagłówek z logo i szybkimi akcjami (O aplikacji, Ustawienia), sekcje Plik / Widok / Dokumenty / Edytor z lekkimi liniami separatorów.
- 5 palet kolorystycznych (Klasyczna, Grafit, Głębia oceanu, Śliwkowy zmierzch, Piaskowa), każda w wariancie jasnym i ciemnym.
- Ustawienia → Wygląd → **Ikony nad edytorem**: tryb „ikona + tekst” (na małym oknie tylko ikona) albo „zawsze tylko ikony”.
- Nowy, bardziej obły zestaw ikon wektorowych w całej aplikacji.

### Edycja i pliki

- Nowe dokumenty, otwieranie, zapis i „Zapisz jako”; obsługa argumentu ścieżki przy uruchomieniu i przeciągania plików na okno.
- Undo/Redo, kopiowanie, wycinanie, wklejanie, komentarze (`Ctrl+/`), duplikowanie i przesuwanie wierszy, auto-wcięcie oraz podświetlanie nawiasów.
- Wskaźnik niezapisanych zmian i bezpieczne zamykanie z wyborem Zapisz / Nie zapisuj / Anuluj.
- Kodowanie UTF-8, UTF-8 BOM, UTF-16 LE/BE i Windows-1250; zachowanie CRLF, LF, CR i mieszanych zakończeń linii.
- Zapis atomowy przez plik tymczasowy; ochrona przed nadpisaniem zmian zewnętrznych i informowanie o usunięciu pliku.
- Kolorowanie TextMate: C#/CSX, XAML/AXAML, XML, Razor/Blazor, HTML, CSS/SCSS, JavaScript/TypeScript, JSX/TSX, JSON/JSONC, YAML, Markdown, INI i SQL.

### Foldery i projekty

- Otwieranie zwykłego folderu systemowego jako przestrzeni roboczej (bez plików projektu Noteix).
- Drzewo plików z doczytywaniem podfolderów, filtrowaniem i kolorowymi ikonami typów plików.
- Operacje na plikach i folderach z menu kontekstowego: otwórz, zmień nazwę, nowy plik/folder, odśwież, kopiuj ścieżkę, pokaż w Eksploratorze, usuń do Kosza.
- Historia plików Wstecz/Dalej (`Alt+←` / `Alt+→`), niezależna od Undo/Redo.
- Wyszukiwanie w plikach projektu (`Ctrl+Shift+F`) z wielkością liter, całymi słowami, regexem i maskami include/exclude.

### Panele, porównywanie i sesje

- Dwa niezależne panele edytora (pionowo lub poziomo) z własnym kursorem, historią i przewijaniem; opcjonalna synchronizacja przewijania.
- Porównywanie dwóch dokumentów z zaznaczaniem zmian, nawigacją `F7` / `Shift+F7` i znacznikami różnic przy przewijaniu/minimapie.
- Minimapa z lokalnie rozmytym tłem edytora, niepokazująca pulpitu.
- Przywracanie kart, folderów, paneli, historii i kursorów po ponownym uruchomieniu.
- Lokalne kopie odzyskiwania niezapisanego tekstu co około 2 sekundy; po awarii program proponuje odzyskanie.
- Monitor zmian plików z automatycznym odświeżaniem czystych dokumentów i ochroną własnych zmian.

### Skróty klawiszowe

| Akcja | Skrót |
| --- | --- |
| Nowa karta startowa / nowy dokument | `Ctrl+T` / `Ctrl+N` |
| Otwórz folder | `Ctrl+Shift+O` |
| Otwórz / zapisz / zapisz jako | `Ctrl+O` / `Ctrl+S` / `Ctrl+Shift+S` |
| Zapisz wszystkie | `Ctrl+Alt+S` |
| Szukaj w plikach projektu | `Ctrl+Shift+F` |
| Znajdź / zamień / przejdź do wiersza | `Ctrl+F` / `Ctrl+H` / `Ctrl+G` |
| Zamknij kartę | `Ctrl+W` |
| Następna / poprzednia karta | `Ctrl+Tab` / `Ctrl+Shift+Tab` |
| Historia plików | `Alt+←` / `Alt+→` |
| Komentarz / duplikuj wiersz / przesuń wiersz | `Ctrl+/` / `Ctrl+Shift+D` / `Alt+↑`, `Alt+↓` |
| Cofnij / ponów | `Ctrl+Z` / `Ctrl+Y` |
| Następna / poprzednia różnica | `F7` / `Shift+F7` |
| Powiększ / pomniejsz | `Ctrl++` / `Ctrl+-` lub `Ctrl` + rolka |

## Aspekty techniczne

- **Stack:** C# / .NET 10 / Avalonia 11.3.22 / CommunityToolkit.Mvvm / AvaloniaEdit 11.3.0 / TextMateSharp.
- **Platformy:** główny cel to Windows 11 desktop oraz Surface Go 2 przy skalowaniu 150%. Linux jest planowany po RTM; 1.0 jest wydaniem Windows-only.
- **Aktualny build:** `artifacts/build-261227011/` (framework-dependent, Windows x64, bez ZIP i bez `Releases/`). Wymagany .NET Runtime 10 x64; EXE i pliki runtime leżą w katalogu głównym.
- **Uruchomienie ze źródeł:** `dotnet run --project src/Noteix.Desktop`
- **Budowanie standardowego artefaktu:** `./tools/build.sh` — przydziela nowy Build ID `YYMMDDNNN` w `build-state.json`, publikuje do `artifacts/build-<ID>/` i zachowuje 3 najnowsze buildy.
- **Testy:** `dotnet test Noteix.slnx -c Release /p:BuildId=<ID> /p:Phase=RC` — aktualnie **263/264** przechodzi na Linux; jedyny wyjątek to `ReadOnlyFileIsNotModified` (root ignoruje atrybut). Na Windowsie test ma przechodzić.
- **Sesje:** `%LOCALAPPDATA%/Noteix/sessions` — zapis atomowy, SHA-256, `.bak`; nieczytelne kopie trafiają do `archive/unreadable`. Kopie sesji nie są szyfrowane (limit 64 MB).
- **Ograniczenia:** brak IntelliSense/diagnostyki kompilatora, brak scalania różnic, brak UTF-32; pliki powyżej 20 MB wymagają potwierdzenia. Undo nie jest odtwarzane po restarcie.
- **Dokumentacja:** [Release.md](Release.md), [docs/CHANGELOG.md](docs/CHANGELOG.md), [docs/VALIDATION.md](docs/VALIDATION.md), [docs/SCREENSHOTS.md](docs/SCREENSHOTS.md), [docs/UI_REFINEMENTS.md](docs/UI_REFINEMENTS.md), [docs/ARCHITECTURE.md](docs/ARCHITECTURE.md).
- **Repozytorium:** https://github.com/baciany/Noteix (`main`)
- **Weryfikacja:** pełny build i testy są wykonywane w środowisku Linux; natywna weryfikacja Windows 11, Surface Go 2 i skalowania 150% pozostaje po stronie użytkownika.
