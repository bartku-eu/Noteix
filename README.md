# Noteix

<p align="center"><img src="src/Noteix.Desktop/Assets/Noteix.png" width="96" alt="Noteix" /></p>

**Noteix** — prosty, nowoczesny edytor tekstu dla Windows (Linux planowany w przyszłości).

Wersja **RC · Build 261227011** (numeracja Build ID `YYMMDDNNN`; szczegóły: [Release.md](Release.md)). C# / .NET 10 / Avalonia 11.3.22 / CommunityToolkit.Mvvm / AvaloniaEdit 11.3.0.

## Uruchomienie

`dotnet run --project src/Noteix.Desktop`

Build Debug: `src/Noteix.Desktop/bin/Debug/net10.0/Noteix.Desktop.exe`.
Wymaga .NET 10; należy zachować pozostałe pliki obok EXE.

Można przekazać ścieżkę pliku jako argument, np.:

`dotnet run --project src/Noteix.Desktop -- "C:/Dokumenty/Moje notatki.txt"`

## Zrzuty ekranu

Zrzuty wykonane przez `Avalonia.Headless` na wersji **RC · Build 261227011**. Pełna galeria i opis: [docs/SCREENSHOTS.md](docs/SCREENSHOTS.md).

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

> Aplikacja nie używa akrylu, blur, mica ani glass — belka i okno są w pełni nieprzezroczyste, a belka ma kolor paska narzędzi (`TabSurface`).

## Dostępne funkcje

- Własna belka okna w kolorze paska narzędzi (bez akrylu), oddzielona cienką linią od zawartości; aktywna karta ma obramowanie górne i boczne oraz wklęsłe dolne narożniki obramowane łukiem; belka, karty, pasek narzędzi, cały panel menu i edytor używają wspólnej niebieskiej powierzchni palety (`TabSurface`), a dialogi/karty wewnętrzne `CardSurface`. Karty przestrzeni roboczych i ekran startowy.
- Menu główne nachodzące na belkę: nagłówek z logo/przyciskiem Noteix i szybkimi akcjami, sekcje Plik/Widok/Dokumenty/Edytor, zaokrąglony lewy górny i prawy dolny róg.
- Nowe dokumenty, otwieranie, zapis i „Zapisz jako”. Plik wybrany na karcie startowej zastępuje ekran startowy; inny plik otwarty podczas edycji otrzymuje własną przestrzeń roboczą.
- Edycja z Undo/Redo, wycinaniem, kopiowaniem, wklejaniem i zaznaczaniem.
- Wskaźnik niezapisanych zmian; wybór Zapisz / Nie zapisuj / Anuluj przy zamykaniu karty lub aplikacji.
- Zachowanie buforów, Undo/Redo i pozycji kursora przy przełączaniu kart. Ponowne otwarcie tego samego pliku wybiera istniejącą kartę.
- UTF-8, UTF-8 BOM, UTF-16 LE/BE i Windows-1250. Symbol ≈ oznacza rozpoznanie heurystyczne. Kliknięcie kodowania pozwala zmienić kodowanie zapisu albo otworzyć plik ponownie z wybranym kodowaniem.
- Zachowanie CRLF, LF, CR i mieszanych zakończeń linii. Kliknięcie informacji o liniach pozwala jawnie przekonwertować cały dokument.
- Zapis przez plik tymczasowy z opróżnieniem buforów i zastąpieniem pliku docelowego. Konflikt z zewnętrzną modyfikacją albo usunięciem blokuje zapis i pozostawia edytowany tekst w pamięci.
- Kolorowanie TextMate: C#/CSX, XAML/AXAML, XML i projekty .NET, Razor/Blazor, HTML, CSS/SCSS, JavaScript/TypeScript, JSX/TSX, JSON/JSONC, YAML, Markdown, INI i SQL. Palety Light+/Dark+, stan wielowierszowy i dodatkowe wyróżnianie markup extensions XAML. TXT i LOG domyślnie bez składni i numerów linii.
- Szukanie i zamiana, wielkość liter, całe słowa i wyrażenia regularne z limitem czasu wykonania.
- Pasek stanu: wiersz, kolumna, kodowanie, zakończenia linii, język i zoom.
- Menu aplikacji: bieżące działania na plikach i panelach, porównywanie, synchronizacja, lista dokumentów, przejście do wiersza i zoom. Ustawienia: trwałe preferencje wyglądu, edytora, myszy, sesji i monitorowania.
- Automatyczny zapis motywu, czcionki, rozmiaru, zawijania i wyboru numerów linii do `%LOCALAPPDATA%/Noteix/settings.json`.

Szczegóły 12 poprawek interfejsu, opcjonalnej minimapy i znaczników wyszukiwania: [docs/UI_REFINEMENTS.md](docs/UI_REFINEMENTS.md).

## Foldery i projekty — etap 3

- Kafelek „Otwórz folder”, Ctrl+Shift+O, argument ścieżki albo menu aplikacji otwiera zwykły folder systemowy jako jedną przestrzeń roboczą. Nie powstają pliki projektu Noteix.
- Sidebar pokazuje foldery i pliki, doczytuje podfoldery po rozwinięciu i filtruje nazwy plików także wewnątrz podfolderów. Przy aktywnym filtrze widoczna jest lista dopasowań z względnymi ścieżkami.
- Wybór pliku zastępuje zawartość jednego edytora bez tworzenia dodatkowej karty. Niezapisany tekst, Undo/Redo oraz kursor pozostają w pamięci. Kropki oznaczają zmiany w plikach i projekcie.
- Wstecz/Dalej (Alt+← / Alt+→) obsługuje historię dokumentów, niezależnie od Undo/Redo.
- Separator pozwala zmienić szerokość sidebara; menu aplikacji pozwala go ukryć.
- Menu pliku: otwórz, zmień nazwę, kopiuj ścieżkę, pokaż w Eksploratorze, właściwości i usuń do Kosza. Menu wolnego miejsca/folderu: nowy plik, nowy folder, odświeżenie i ścieżka.
- Usuwanie w Windows wymaga potwierdzenia i korzysta z Kosza. Folder można usunąć tylko wtedy, gdy jest pusty. Nie ma rekurencyjnego usuwania ani zmiany nazw całych drzew folderów.
- Lista ostatnich plików i folderów jest automatycznie zapisywana w ustawieniach (po 10 pozycji).
- Przy zamknięciu projektu lub aplikacji chronione są także bufory niewidoczne w aktywnym edytorze; wspólne pliki korzystają z jednego bufora między przestrzeniami.

Szczegóły ograniczeń i testów: [docs/STAGE3.md](docs/STAGE3.md).

## Kolorowanie i dwa panele — etap 4

- Przycisk podziału po prawej stronie paska albo menu aplikacji włącza dwa edytory. Początkowo pokazują ten sam dokument; kliknięcie panelu wskazuje, gdzie trafią kolejne otwierane pliki i polecenia edycji.
- W drzewie projektu wybierz prawym przyciskiem „Otwórz w drugim panelu”. Prawy klik nie zastępuje dokumentu. Separator zmienia proporcje; nie powstają zagnieżdżone karty.
- Każdy panel ma własny kursor, zaznaczenie, historię plików i przewijanie. Ta sama ścieżka korzysta ze wspólnego tekstu i Undo/Redo. Dolny pasek i wyszukiwanie dotyczą aktywnego panelu, wskazanego niebieską linią.
- Przycisk ze strzałkami obok podziału włącza opcjonalne przewijanie według względnej pozycji w dokumentach. Domyślnie panele przewijają się niezależnie.
- Zamknięcie panelu pozostawia jego dokumenty w bieżącej karcie. Są dostępne w menu „Dokumenty w tej karcie”; niezapisane zmiany są chronione przy zamykaniu karty i programu. Po zamknięciu lewego panelu prawy przejmuje jego miejsce.
- Gramatyki nie wymagają serwera językowego ani połączenia sieciowego podczas edycji. Kolorowanie pozostaje składniowe, bez IntelliSense i diagnostyki kompilatora.

Zakres testów i ograniczeń: [docs/STAGE4.md](docs/STAGE4.md).

## Porównywanie, mysz i palety — etap 5

- Przycisk „Porównaj pliki” na pasku lub menu aplikacji otwiera wybór dwóch otwartych dokumentów albo plików z dysku. Uwzględniana jest aktualna treść buforów, także niezapisana.
- Porównanie wyróżnia zmienione wiersze na złoto, dodane na zielono i usunięte na czerwono. W zmienionych wierszach mocniejsze tło wskazuje fragment od pierwszego do ostatniego zmienionego znaku. Znaczniki pojawiają się również przy przewijaniu/minimapie.
- Przyciski ↑/↓ i F7/Shift+F7 przechodzą między grupami różnic, z zawijaniem na końcu. Edycja odświeża porównanie po krótkiej przerwie. Krzyżyk paska kończy porównywanie, zachowując oba dokumenty.
- Ctrl + pionowa rolka zmienia zoom panelu pod wskaźnikiem co 10%, w zakresie 50–250%, bez przewijania treści.
- Boczna rolka ma wyższe tempo. Ustawienia → „Szybkość bocznej rolki (poziomo)” pozwalają dobrać mnożnik 1–8, domyślnie 3.
- Minimapa ma lokalne rozmyte tło z aktualnego edytora. Przez nakładkę widać kod tej karty, a nie pulpit Windows.
- Ustawienia zachowują wybór „Systemowy / Jasny / Ciemny”. Osobna lista palet oferuje Klasyczną oraz cztery dodatkowe: Grafit, Głębia oceanu, Śliwkowy zmierzch i Piaskowa. Paleta zmienia okno, dialogi i schemat składni; każda obsługuje jasny i ciemny wariant.

Porównywanie obsługuje do 1 miliona znaków i 10000 wierszy na dokument. Zmiany samych zakończeń linii zgłaszane są osobnym komunikatem. To porównywanie tekstu, bez automatycznego scalania ani sztucznego wyrównywania wierszy. Szczegóły: [docs/STAGE5.md](docs/STAGE5.md).

## Sesje, odzyskiwanie i interfejs — etap 6

- Przywracanie kart, folderów, obu paneli, układu, niezależnych kursorów/zaznaczeń/przewijania, historii plików i ukrytych dokumentów. Tryb porównania i synchronizacji również wraca.
- Lokalne kopie niezapisanego tekstu powstają co około 2 sekundy po zmianach. Po nieprawidłowym zamknięciu program proponuje odzyskanie; pominięta kopia zostaje zachowana. Kopie nie zapisują automatycznie oryginalnych plików.
- Sesje przechowywane są w `%LOCALAPPDATA%/Noteix/sessions`: zapis atomowy, kontrola integralności i kopia `.bak`. Równocześnie otwarte okna mają osobne sesje. Archiwum wykorzystanych kopii pozostaje w podfolderze `archive`, a trwale nieczytelne kopie trafiają do `archive/unreadable` po jednorazowym zgłoszeniu.
- Oryginalny tekst i kodowania pozostają chronione. Przywrócenie nie nadpisuje plików na dysku; zmieniona wersja dyskowa wywołuje komunikat. Gdy ten sam plik jest już otwarty z innym tekstem, odzyskany tekst pojawia się jako osobny dokument do zapisania.
- Monitor plików automatycznie odświeża niezmienione lokalnie dokumenty. Jeśli masz własne zmiany, zachowuje je i proponuje ponowne otwarcie albo zapis kopii. Usunięty plik pozostaje w edytorze i wymaga decyzji przy zamykaniu.
- Ustawienia mają własną belkę i zakładki Wygląd / Edytor / Pliki i sesje. Czcionka, zawijanie, numery linii i minimapa zostały przeniesione z menu aplikacji do preferencji. Sesje, kopie odzyskiwania i monitor można wyłączyć niezależnie.
- Zaokrąglone paski przewijania ujawniają się podczas przewijania i przy krawędzi pod myszą; znikają po bezczynności. Ich pokazywanie nie zmienia szerokości edytora.
- Większe trójkątne przyciski nawigacji przechodzą między plikami (Alt+←/→), oddzielnie od Cofnij/Ponów. Górny pasek i dolny status mają skorygowane wyrównanie.

Kopie sesji są lokalnymi plikami z treścią dokumentów; nie są szyfrowanym magazynem. Limit pojedynczej kopii wynosi 64 MB. Historia Undo nie jest odtwarzana po ponownym uruchomieniu, a ostatnie zmiany od poprzedniej udanej kopii mogą wymagać ponownego wpisania. Szczegóły testów i ograniczeń: [docs/STAGE6.md](docs/STAGE6.md).

## Kandydat Windows — etap 7

Aktualny standardowy build testowy to folder `artifacts/build-261227011/` (ignorowany w Git). Uruchom `Noteix.Desktop.exe`; EXE i pliki runtime leżą w katalogu głównym (bez wrappera `App/` i bez ZIP). Wymagany .NET Runtime 10 x64; build nie zawiera runtime ani instalatora. `Releases/` nie jest już używany do zwykłych buildów — służy wyłącznie ewentualnym zatwierdzonym milestone’om. Główny cel: Windows 11 desktop oraz tablet Surface Go 2 przy skalowaniu 150%. Linux i jego buildy są planowane po RTM.

Budowanie: `./tools/build.sh` — przydziela nowy Build ID (`tools/allocate_build_id.py`, stan w `build-state.json`), buduje Release, publikuje win-x64 framework-dependent do `artifacts/build-<BuildID>/` i zachowuje 3 najnowsze buildy. Testy: `dotnet test Noteix.slnx -c Release /p:BuildId=<ID> /p:Phase=RC`.

Ustawienia edytora oferują listę systemowych czcionek z podglądem i wyborem przez początek nazwy. Pola, listy i ich rozwinięcia mają wspólny zaokrąglony wygląd zgodny z paletą. Panel wyszukiwania używa koloru motywu i subtelnego rozmycia kodu bezpośrednio pod panelem.

257 z 258 testów przechodzi w środowisku roboczym Linux; jedyny wyjątek to `ReadOnlyFileIsNotModified` (Linux uruchomiony jako root ignoruje atrybut). Na Windowsie test ma przechodzić. Wymagana jeszcze weryfikacja Windows 11 i Surface Go 2 przy 150% oraz dłuższa praca. [Raport](docs/STAGE7.md), [instrukcja](docs/RC_RUN.md), [lista odbioru](docs/RC_CHECKLIST.md).

## Nowości (Build 261227011 / poprzednie RC.24)

- **Wyszukiwanie w plikach projektu (`Ctrl+Shift+F`)** — panel w sidebarze, wyniki grupowane po plikach, wielkość liter, całe słowa, regex, maski include/exclude, anulowanie; uwzględnia niezapisane bufory.
- **Produktywność edytora** — komentarze (`Ctrl+/`), duplikowanie wiersza (`Ctrl+Shift+D`), przesuwanie wierszy (`Alt+↑/↓`), auto-wcięcie po Enter, podświetlanie nawiasów.
- **Drag & Drop + Save All** — upuszczanie plików/folderów na okno, zmiana kolejności kart przeciąganiem, zapis wszystkich dokumentów (`Ctrl+Alt+S`).
- **Ustawienia edytora** — prowadnice wcięć, białe znaki oraz trim końcowych spacji przy zapisie (domyślnie wyłączony).
- **Poziomy podział paneli** — menu aplikacji: „Podziel edytor poziomo” / „Podziel edytor pionowo”; orientacja zapisywana w sesji.
- Ustawienia i sesje zachowują nowe opcje; pełny opis w [docs/CHANGELOG.md](docs/CHANGELOG.md).

## Skróty

| Akcja | Skrót |
| --- | --- |
| Nowa karta startowa / nowy dokument | Ctrl+T / Ctrl+N |
| Otwórz folder | Ctrl+Shift+O |
| Historia plików | Alt+← / Alt+→ |
| Otwórz / zapisz / zapisz jako | Ctrl+O / Ctrl+S / Ctrl+Shift+S |
| Szukaj w plikach projektu | Ctrl+Shift+F |
| Zapisz wszystkie | Ctrl+Alt+S |
| Zamknij kartę | Ctrl+W |
| Następna / poprzednia karta | Ctrl+Tab / Ctrl+Shift+Tab |
| Znajdź / zamień / przejdź do wiersza | Ctrl+F / Ctrl+H / Ctrl+G |
| Komentarz / duplikuj wiersz / przesuń wiersz | Ctrl+/ / Ctrl+Shift+D / Alt+↑, Alt+↓ |
| Cofnij / ponów | Ctrl+Z / Ctrl+Y |
| Następna / poprzednia różnica | F7 / Shift+F7 |
| Powiększ / pomniejsz | Ctrl++ / Ctrl+- lub Ctrl + rolka |

Sesje, odzyskiwanie i monitorowanie plików są dostępne. 1.0 jest wydaniem Windows-only (Windows 11 desktop + Surface Go 2 150%); Linux zostanie zaplanowany po RTM. Pliki UTF-32 nie są obsługiwane. Przy otwieraniu pliku ponad 20 MB pojawia się potwierdzenie.

## Weryfikacja

`dotnet build Noteix.slnx -c Debug`

`dotnet test Noteix.slnx -c Debug`

Szczegóły: [docs/VALIDATION.md](docs/VALIDATION.md).
Repozytorium: https://github.com/baciany/Noteix (gałąź main).
