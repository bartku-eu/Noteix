# Etap 7 — przygotowanie kandydata Windows

Data: 2026-11-07. Wersja: **0.7.0-rc.1**. Stan: kandydat przygotowany do odbioru; testy sprzętowe i długotrwałe pozostają otwarte.

## Wprowadzone zmiany

- Ustawienia → Edytor: rozwijana lista systemowych czcionek, podgląd kroju, automatyczne przechodzenie po wpisaniu początku nazwy, zatwierdzenie przyciskiem. Zachowany aktualny font również wtedy, gdy nie występuje na liście systemowej.
- Wspólne zaokrąglenia, odstępy, obramowania i stany aktywne pól tekstowych, liczbowych i list. Rozwinięcia list dopasowane do palety, czytelniejszy tekst podpowiedzi.
- Wyszukiwanie i zamiana: kolor bieżącej palety, lekka przezroczystość (alfa 232/255) i lokalne rozmycie kodu. VisualBrush pobiera obraz wyłącznie z edytora tej karty; pulpit nie stanowi tła panelu. Geometria podglądu aktualizuje się przy zmianie układu.
- Naprawa podglądu fontów: zwirtualizowana lista może przekazać pusty element podczas recyklingu. Obsługa tego przypadku eliminuje wykryte natywnie zamknięcie procesu; dodano regresję dla pustego elementu i wielokrotnego rozwijania listy.
- Zapis sesji sprawdza limity 200 przestrzeni / 2000 dokumentów przed zastąpieniem checkpointu, zgodnie z limitami odczytu. Przekroczenie zachowuje poprzednią prawidłową kopię.

## Paczka

`./tools/Build-WindowsRc.ps1` uruchamia testy Release i publikuje Windows x64 framework-dependent bez trimowania. `-SkipTests` służy ponownemu pakowaniu już zweryfikowanych źródeł; manifest jawnie odnotowuje pominięcie testów w tej konkretnej operacji. Poprzednie paczki pozostają w `artifacts/previous-builds`.

Wynik: `artifacts/Noteix-0.7.0-rc.1-win-x64.zip`. Rozpakowana paczka zawiera EXE, wymagane biblioteki, instrukcję, checklistę, changelog, manifest źródeł, sumy plików SHA-256 oraz metadane NuGet i dostępne pliki licencji zależności. Suma ZIP jest obok archiwum. To nie jest pełny audyt prawny licencji.

Runtimeconfig wymaga Microsoft.NETCore.App 10.x x64. Paczka nie zawiera runtime; potrzebny .NET Runtime 10 x64, bez obowiązku SDK. Nie przygotowano instalatora, Linux ani self-contained. [Uruchomienie](RC_RUN.md).

## Wyniki

- Release: **209/209** (167 Core/integracja + 42 Editor). Po końcowej korekcie zasobów palet ponowiono **15/15** przypadków RC. Debug: kompilacja bez ostrzeżeń i błędów.
- Regresje obejmują systemowy wybór fontu i zastosowanie w obu panelach, 10 kombinacji palety i jasności wyszukiwania, lokalne źródło rozmycia, szerokości 480/640/1280 i położenie minimapy.
- 300 cykli edycji/cofnięcia współdzielonego dokumentu i 10 checkpointów sesji zachowuje dokładny tekst i oryginalny plik. Dodatkowy test odrzuca zbyt dużą sesję bez utraty poprzedniego checkpointu.
- Natywnie: uruchomienie EXE z rozpakowanego ZIP poza źródłami, lista systemowych krojów z własnym podglądem, zgodny z paletą kolor rozwinięcia i zaokrąglenia, wyszukiwanie z lokalnym blur. Użyto tymczasowego Sample.cs; nie zmieniano plików użytkownika ani jego preferencji.
- Krótka około 40-sekundowa próbka procesu obejmowała otwieranie listy fontów; proces odpowiadał. To pomiar kontrolny, bez deklaracji stabilności pamięci w długiej pracy.
- Audyt `dotnet list Noteix.slnx package --vulnerable --include-transitive --format json`: zero zgłoszonych podatności w dniu sprawdzenia. Wyniki testów, audytu i próbka pamięci są lokalnie w `artifacts/validation` (nie wersjonowane).

## Pozostałe bramki

[RC_CHECKLIST.md](RC_CHECKLIST.md): Surface Go 2, prawdziwe DPI 100–200%, dotyk, przenoszenie między monitorami, MX Master 4, uśpienie/wznowienie, wielogodzinna praca i konto z samym Runtime. Bieżący komputer ma SDK; uruchomienie ZIP nie udowadnia jeszcze zgodności komputera pozbawionego SDK. Wyniki etapów 2–6 pozostają wcześniejszym materiałem regresyjnym, nie nową pełną ręczną próbą wszystkich funkcji etapu 7.

Przygotowanie kandydata nie oznacza publikacji finalnego wydania ani zatwierdzenia wszystkich bramek.

## 0.7.0-rc.2 — 2026-11-08

Poprawiono ikonę EXE (ApplicationIcon: Assets/Noteix.ico). Aktualny format zastępuje ZIP folderem Releases/Noteix-0.7.0-rc.2: App zawiera publikację Release win-x64 framework-dependent, a Noteix.lnk obok App wskazuje Noteix.Desktop.exe i jego ikonę. Nazwa i wersja odczytywane z projektu przez MSBuild. Bez zmiany logiki edytora. 209/209 testów Release ponowiono. Zasoby ikony w opublikowanym PE porównano z plikiem ICO, odczytano cel/katalog roboczy/ikonę skrótu i sprawdzono runtimeconfig Microsoft.NETCore.App 10.0.0 oraz brak coreclr.dll. Po publikacji usunięto stare artifacts i katalogi bin/obj; źródła, dokumentacja i pliki referencyjne użytkownika pozostają. Aktualna instrukcja: RC_RUN.md.


Korekta układu rc.2 (2026-11-08): bezpośrednio w folderze wersji są wyłącznie App i Noteix.lnk. Licencje i informacje o zależnościach przeniesiono do App; dokumentację i raport techniczny poza paczkę. Skrypt publikacji zachowuje ten układ dla kolejnych wersji. Plik EXE pozostaje bez zmian.

## 0.7.0-rc.3 — 2026-11-19

Zaktualizowano warstwę UI po siedmiu zgłoszeniach: zmniejszono elementy belki tytułowej i narzędziowej, skompaktowano status, dodano własny chrome i układ stałego rozmiaru okna porównania, poprawiono przyciski zamykania paneli oraz motywy i ikony menu. Szczegóły: [UI_REFINEMENTS.md](UI_REFINEMENTS.md).

Paczka jest katalogiem `Releases/Noteix-0.7.0-rc.3` (bez ZIP), publikacja win-x64 framework-dependent. Kod i UI zweryfikowano testami headless oraz renderem Skia na Linuksie. Testy Release: 215/216; jedyna niezgodność środowiska to test atrybutu ReadOnly uruchomiony jako root. Nie deklarujemy natywnej weryfikacji Windows; lista bramek sprzętowych pozostaje otwarta.

## 0.7.0-rc.4 — 2026-11-19

Paczka zbiera wszystkie korekty interfejsu po rc.2: wyrównanie ikon paska do jednej linii, optyczne wyśrodkowanie belki statusu z etykietą „Ustawienia”, scalenie aktywnej karty z paskiem narzędzi (wklęsłe narożniki), przezroczystość z rozmyciem we wszystkich oknach oraz dopasowanie kolorystyki i stylu ikon do wizualizacji użytkownika. Szczegóły: [UI_REFINEMENTS.md](UI_REFINEMENTS.md).

Paczka folderowa `Releases/Noteix-0.7.0-rc.4` (bez ZIP), publikacja win-x64 framework-dependent. Testy Release: 226/227; jedyna niezgodność to test atrybutu ReadOnly uruchomiony jako root na Linuksie. Nie deklarujemy natywnej weryfikacji Windows ani bramek sprzętowych.

## 0.7.0-rc.5 — 2026-11-19

Kolejna korekta po ocenie rc.4: przycisk aplikacji z menu w belce (zamiast hamburgera), warstwa acrylic/glass we wszystkich oknach, optyczne wyśrodkowanie belki statusu i nowy zaokrąglony zestaw ikon. Szczegóły: [UI_REFINEMENTS.md](UI_REFINEMENTS.md).

Paczka folderowa `Releases/Noteix-0.7.0-rc.5` (bez ZIP), publikacja win-x64 framework-dependent. Testy Release: 229/230; jedyna niezgodność to test atrybutu ReadOnly uruchomiony jako root na Linuksie. Nie deklarujemy natywnej weryfikacji Windows ani bramek sprzętowych.

## 0.7.0-rc.6 — 2026-11-19

Korekta po ocenie rc.5: przycisk aplikacji z wyraźnym hover, ponownym kliknięciem zamykającym menu i pozycjami „Ustawienia…”/„O aplikacji…” (przyciski `ⓘ`/`⚙` usunięte z belki statusu), glass wyłącznie na belce okna oraz narożniki kart zaokrąglone do wewnątrz. Szczegóły: [UI_REFINEMENTS.md](UI_REFINEMENTS.md).

Paczka folderowa `Releases/Noteix-0.7.0-rc.6` (bez ZIP), publikacja win-x64 framework-dependent. Testy Release: 231/232; jedyna niezgodność to test atrybutu ReadOnly uruchomiony jako root na Linuksie. Nie deklarujemy natywnej weryfikacji Windows ani bramek sprzętowych.

## 0.7.0-rc.7 — 2026-11-19

Zrzut po rc.6 ujawnił zbyt wysoką belkę, odległą kartę i brak zgodności oryginalnej ikony. W rc.7 acrylic pozostaje tylko na górnej belce, belka ma 36 DIP, karty 29 DIP, promień 7 DIP, a przycisk aplikacji ma oryginalne logo i mniejszą kolumnę marki.

## 0.7.0-rc.8 — 2026-11-19

Usunięto haczyki z narożników kart; zmniejszono promień do 6 DIP. Przygaszono ciemną paletę Ocean i utrzymano ciemną belkę acrylic. Paczka folderowa `Releases/Noteix-0.7.0-rc.8`, win-x64 framework-dependent, bez ZIP. Testy Release: 232/233; jedyna niezgodność to test atrybutu ReadOnly uruchomiony jako root na Linuksie. Brak natywnej weryfikacji Windows i testów sprzętowych.

## 0.7.0-rc.9 — 2026-11-19

Przycisk aplikacji ma promień 7 DIP tylko w lewym górnym narożniku; pierwsza karta jest bliżej. Usunięto haczyki z kart, zachowując małe zaokrąglenia zewnętrznych narożników. Ciemna paleta Ocean używa teraz stonowanego motywu składni Dark+, a tło edytora jest dopasowane do powierzchni Ocean. Ustawienia motywu wymagają jawnego „Zastosuj motyw”; opcjonalny checkbox odtwarza okno po zastosowaniu, zachowując ViewModel i bufory po zapisaniu checkpointu. Testy Release: 232/233, jedyny znany wyjątek to ReadOnly pod root/Linux.

## 0.7.0-rc.10 — 2026-11-19

Menu aplikacji łączy się z przyciskiem (zero offsetu, wspólne tło po otwarciu, zaokrąglony hover); prawy odstęp karty zmniejszony o ok. 20%; dolne narożniki kart otrzymały subtelne zaokrąglenie. Środkowy klik zamyka wskazaną kartę, zamknięcie ostatniej kończy aplikację po standardowym promptcie niezapisanych zmian. Ustawienia dodają „Zastosuj motyw” oraz opcjonalne odtworzenie okna po zastosowaniu. Testy Release: 235/236; jedna znana porażka ReadOnly na Linux/root. Paczka `Releases/Noteix-0.7.0-rc.10`, folder bez ZIP.

## 0.7.0-rc.11 — 2026-11-19

Menu łączy się z przyciskiem bez separatora, pozycje hover mają zaokrąglenie, menu jest przesunięte 2 DIP w lewo. Dodano zewnętrzny promień 4 DIP na dolnych rogach kart. Środkowy klik zamyka wskazaną kartę; zamknięcie ostatniej zamyka aplikację po standardowym guardzie. Testy Release: 235/236; wyjątek ReadOnly na Linux/root.
## 0.7.0-rc.12 — 2026-11-19

Menu aplikacji przesunięto o 2 DIP w prawo w stosunku do rc.11, aby jego lewa krawędź lepiej pokrywała się z przyciskiem Noteix. Paczka folderowa `Releases/Noteix-0.7.0-rc.12`; pozostałe zachowania bez zmian.

## 0.7.0-rc.13 — 2026-11-20

Menu przesunięte o 1 DIP w lewo (`HorizontalOffset=-1`). Dolne zewnętrzne wybrzuszenia kart zwiększone do 8 DIP i zachodzą delikatnie na kartę; nie są to wewnętrzne wycięcia. Paczka folderowa bez ZIP. Testy Release: 235/236.

## 0.7.0-rc.14 — 2026-11-20

Zewnętrzne zaokrąglenia dolnych narożników kart są rysowane poza przycinającym ListBoxem (ćwierćokrąg 8 DIP, wypełnienie TabSurface). Menu aplikacji ma lewą krawędź dokładnie w linii z przyciskiem. Paczka folderowa `Releases/Noteix-0.7.0-rc.14`, bez ZIP. Testy Release: 235/236.

## 0.7.0-rc.15 — 2026-11-20

Zewnętrzne wybrzuszenia dolnych narożników karty powiększono o 1 DIP zakładki pod kartę, aby przy niecałkowitym skalowaniu nie powstała jasna szwa; geometria pozostaje ćwierćłukiem 8 DIP wypukłym na zewnątrz, rysowanym w `TitleBarPanel` ponad przycinającym `ListBoxem`. Menu: `HorizontalOffset=0` w obu miejscach i nowy test `OpenMenuLeftEdgeSitsOnTheApplicationButtonLeftEdge`, który porównuje `PointToScreen` krawędzi menu i przycisku. Paczka folderowa `Releases/Noteix-0.7.0-rc.15`, bez ZIP. Testy Release: 236/237.
## 0.7.0-rc.16 — 2026-11-20

Dolne narożniki karty są wklęsłe (odwrócony ćwierćłuk), zgodnie z drugim zdjęciem referencyjnym: karta przechodzi w pasek narzędzi wąską „stopką”, a tło belki tytułu ma zaokrąglony róg wewnętrzny. `Path` ma 9 × 8 DIP i nadal leży w `TitleBarPanel`, poza przycinającym `ListBoxem`. Przycisk aplikacji: `Margin=0`, wysokość 36 DIP, lewy górny róg zaokrąglony 7 DIP. Menu: `CornerRadius=0,12,12,0`, `HorizontalOffset=0`; lewa krawędź przycisku i menu to jedna linia od krawędzi okna. Paczka folderowa `Releases/Noteix-0.7.0-rc.16`, bez ZIP. Testy Release: 236/237.
## 0.7.0-rc.17 — 2026-11-20

Menu aplikacji otrzymało lewą krawędź ramki (`BorderThickness=1,0,1,1`, `Hairline`), dzięki czemu po rozwinięciu nie zasłania ramki okna, lecz ją przedłuża. Górna krawędź jest nadal bez ramki (continuum z przyciskiem), a lewy dolny róg pozostaje kwadratowy. Zrzuty: `artifacts/ui-proof/rc17`. Paczka folderowa `Releases/Noteix-0.7.0-rc.17`, bez ZIP. Testy Release: 236/237.
## 0.7.0-rc.18 — 2026-11-20

Ramka menu dostała dedykowany ton `WindowFrame` (`#B9C3D2` / `#46586F`) zamiast `Hairline`, dzięki czemu lewa krawędź jest widoczna i wygląda jak kontynuacja ramki okna. Grubość pozostaje 1 DIP (`BorderThickness=1,0,1,1`), górna krawędź bez ramki, lewy dolny róg kwadratowy. Zrzuty: `artifacts/ui-proof/rc18`. Paczka folderowa `Releases/Noteix-0.7.0-rc.18`, bez ZIP. Testy Release: 236/237.
## 0.7.0-rc.19 — 2026-11-20

Menu aplikacji jest przełącznikiem: naciśnięcie przycisku przy otwartym menu zamyka je. Light dismiss zamyka popup przy naciśnięciu, ale to samo naciśnięcie dostarcza `Click` do przycisku; nowa blokada 600 ms (`menuClosedAt`, `MenuReopenGuardMs`) ignoruje ten od razu następujący klik, więc menu nie otwiera się ponownie. Testy `ApplicationButtonClosesItsOwnMenu` i `PressAfterLightDismissDoesNotReopenTheMenu` w `CompactUiRevisionTests`. Paczka folderowa `Releases/Noteix-0.7.0-rc.19`, bez ZIP. Testy Release: 238/239.
## 0.7.0-rc.20 — 2026-11-20

Przycisk aplikacji jest przezroczysty domyślnie (logo + napis w kolorze `Ink`), wypełnia się akcentem na hover (biały tekst) i kartą `CardSurface` po otwarciu menu (ciemny tekst). Kod nie nadpisuje już `Background`/`Foreground` — stan niosą style `Button.appMenu:pointerover`, `.open` i `.pressed` oraz klasa `open`. Zrzuty: `artifacts/ui-proof/rc20`. Paczka folderowa `Releases/Noteix-0.7.0-rc.20`, bez ZIP. Testy Release: 239/240.
## 0.7.0-rc.21 — 2026-11-23

Menu aplikacji jest teraz rysowane w warstwie overlay okna (`Popup.ShouldUseOverlayLayer = true`, host `OverlayPopupHost`) zamiast w osobnym oknie Win32. Dzięki temu dzieli z oknem ten sam układ współrzędnych DIP: lewa krawędź menu pokrywa się z lewą krawędzią okna na każdym DPI i monitorze, bez zaokrągleń pozycji popupu, które wcześniej przesuwały menu o 1 px przy 125%/150%. Lewa krawędź nie ma własnej linii (`BorderThickness = 0,0,1,1`) — ramkę rysuje okno i biegnie ona przez menu bez przerwy. Ponieważ overlay jest przycinany do okna, `MaxHeight` menu jest liczone z wysokości okna i aktualizowane przy `SizeChanged`; niskie okno dostaje scroll. Zamknięcie obsługują: klik pozycji, Escape, light dismiss, deaktywacja okna. Zrzuty: `artifacts/ui-proof/rc21`. Paczka folderowa `Releases/Noteix-0.7.0-rc.21`, bez ZIP. Testy Release: 245/246.
## 0.7.0-rc.22 — 2026-11-23

Domknięcie pięciu uwag do wyglądu. Promień wklęsłych dolnych narożników kart zmniejszono z 8 do 4 DIP (o połowę), a górne narożniki kart mają teraz ten sam promień 4 DIP — oba końce karty są spójne. Geometria `LeftFlareGeometry`/`RightFlareGeometry` i marginesy w `UpdateTabFlares` skalują się z promieniem (5 × 4 DIP, przesunięcie o 4). Przyciski minimalizacji/maksymalizacji/zamknięcia mają 44 × 36 DIP, zaczynają się na y=0 i dochodzą do prawej krawędzi okna; hover jest pełnym prostokątem bez zaokrąglenia i bez wcięcia, a 10-DIP glify są wyśrodkowane w polu (22, 18). Zamknięcie karty to kwadrat 25 × 25 z równymi 4-DIP odstępami od góry, dołu i prawej krawędzi; hover nie rysuje tła, tylko skaluje krzyżyk o 12% i zmienia grubość kreski z 1,3 na 1,5. Karty nie mają już poziomego marginesu (3-DIP wcięcie przeniesiono na `ListBox.Padding`), więc sąsiadujące karty stykają się, a hover nie zostawia paska belki. Menu aplikacji ma stałą szerokość 434 DIP (naturalna szerokość 413 DIP + 5%) i stały margines pozycji, więc najechanie na najdłuższą pozycję nie zmienia rozmiaru panelu. Zrzuty weryfikacyjne: `artifacts/ui-proof/rc22`. Galeria dla dokumentacji (Avalonia.Headless, render Skia): `docs/screenshots/` i `docs/SCREENSHOTS.md`; belka tytułowa jest tam nieprzezroczystym wariantem palety, bo headless nie komponuje akrylu. Paczka folderowa `Releases/Noteix-0.7.0-rc.22`, bez ZIP. Testy Release: 249/250.
## 0.7.0-rc.23 — 2026-12-05

Migracja do uniwersalnego standardu projektowego. Dodano sześć standardowych dokumentów (`AGENTS.md`, `Project.md`, `Release.md`, `Structure.md`, `Github.md`, `Design.md`) i `START-PROJECT.prompt.md`. `Project.md` wypełniono danymi Noteix, w tym sekcją odchyleń (title bar 36 DIP, kompaktowe wymiary, RC tylko Windows, tylko polski, wrapper `App/` usunięty). Przeniesiono `scripts/` do `tools/`. Pakiet developerski ma teraz standardowy układ: EXE i runtime w root, bez `App/`, bez ZIP; skrót `.lnk` zachowany jako konwencja projektowa. Zasoby są kompilowane w assembly, więc brak podfolderów `assets/`/`lib/`/`lang/`. Odświeżono ikony aplikacji i ikonę projektu OpenCode. Odświeżono zrzuty dokumentacji. Paczka folderowa `Releases/Noteix-0.7.0-rc.23`, bez ZIP. Testy Release: 249/250.
## 0.7.0-rc.24 — 2026-12-25

Nowe funkcje: wyszukiwanie w plikach projektu (`Ctrl+Shift+F`, nowy `ProjectSearch`), pakiet produktywności edytora (komentarze, duplikowanie/przesuwanie wierszy, auto-wcięcie, podświetlanie nawiasów), Drag & Drop plików/folderów + zmiana kolejności kart + Save All, prowadnice wcięć / białe znaki / trim przy zapisie, poziomy podział paneli (orientacja w sesji, kompatybilność starych sesji). Dokumentacja zaktualizowana pod 1.0 Windows-only; Linux planowany w przyszłości. Paczka folderowa `Releases/Noteix-0.7.0-rc.24`, bez ZIP, EXE w root. Testy Release: 257/258.
## Build 261227001 (RC) — 2026-12-25

Nowy standard Release.md: Build ID `YYMMDDNNN` w `build-state.json`, przydział przez `tools/allocate_build_id.py`, buildy w `artifacts/build-<BuildID>/` z rotacją 3 najnowszych (`tools/rotate_artifacts.py`), logi w `/tmp/opencode/noteix-build-logs/`. Standardowe dokumenty zaktualizowane (Release, Structure, Github, AGENTS, Design, Environment, profiles/avalonia.md). Wersja w UI: `RC · Build 261227001`; brak produktowego SemVer przed RTM. Główny cel: Windows 11 desktop + Surface Go 2 150%; Linux po RTM. Testy Release: 257/258.

## Build 261227002 (RC) — 2026-12-27

Doprecyzowanie stylu: linia `Hairline` pod belką za kartami, obramowanie aktywnej karty `1,1,1,0` (góra/boki, bez dołu), nagłówek menu 36 DIP = pasek belki z identycznym przyciskiem Noteix `88 × 36` i tym samym hoverem, tooltip w palecie okna. Testy Release: 258/259 (wyjątek ReadOnly na Linux/root). Build: `artifacts/build-261227002/`. Brak natywnej weryfikacji Windows/Surface Go 2 150%.

## Build 261227003 (RC) — 2026-12-27

Nowa ikona/logo Noteix („N”) z paczki `icons/` wszędzie w aplikacji: `Assets/Noteix.png` (512 px), `Assets/Noteix.ico` (7 rozmiarów), root `icon.png`/`favicon.ico`; pasek tytułowy, menu, strona startowa, ustawienia, dialogi, About i ikona EXE. Odświeżone wszystkie zrzuty dokumentacji. Testy Release: 258/259. Build: `artifacts/build-261227003/`.

## Build 261227004 (RC) — 2026-12-27

Wklęsłe dolne narożniki aktywnej karty z obramowaniem `Hairline` po łuku (4 DIP, jak górne rogi) oraz wspólna powierzchnia karty, „wąsów” i paska narzędzi z aktywną zawartością (`TabActiveSurface`/`HomeSurface`/tło edytora). Zaktualizowane zrzuty i dokumentacja. Testy Release: 259/260 (wyjątek ReadOnly na Linux/root). Build: `artifacts/build-261227004/`.

## Build 261227005 (RC) — 2026-12-27

Spójne motywy: `TabSurface` jest wspólną powierzchnią belki, kart, paska narzędzi, nagłówka menu, strony startowej i edytora; edytor używa `ThemeCatalog.EditorSurface`/`EditorText` zamiast tła TextMate; ciemne Plum/Sand dostały tokeny `DarkPlus` dla lepszego kontrastu. Menu body pozostaje `CardSurface`. Testy Release: 259/260. Build: `artifacts/build-261227005/`.

## Build 261227006 (RC) — 2026-12-27

Stała szerokość kart 200 DIP z przycinaniem tytułu i przewijaniem aktywnej karty; ramka menu rysowana overlayem nad przycinaną treścią (prawa i dolna krawędź + prawy dolny łuk) oraz nagłówek menu na dynamicznym `TabSurface`; sesje: checksum z surowego `Data`, starsze kopie bez `Orientation` czytelne, uszkodzone kopie trafiają do `archive/unreadable` po jednorazowym zgłoszeniu. Testy Release: 262/263 (wyjątek ReadOnly na Linux/root). Build: `artifacts/build-261227006/`.

## Build 261227007 (RC) — 2026-12-27

Ujednolicono powierzchnię menu: nagłówek, panel i lista pozycji używają `TabSurface` (brak odcięcia nagłówek/body i brak wrażenia przezroczystości); ramka overlay nadal widoczna. Testy Release: 262/263. Build: `artifacts/build-261227007/`.

## Build 261227008 (RC) — 2026-12-27

Standardowy build po ujednoliceniu powierzchni menu; odświeżone zrzuty. Testy Release: 262/263. Build: `artifacts/build-261227008/`.

## Build 261227009 (RC) — 2026-12-27

Nowe nagłówki sekcji menu: pasek `SelectionSurface`, akcentowy znacznik 2×10 DP, uppercase 10 px z LetterSpacing 0,7 i separatory `Hairline` między grupami. Testy Release: 262/263. Build: `artifacts/build-261227009/`.

## Build 261227010 (RC) — 2026-12-27

Alternatywne nagłówki sekcji menu (mały jasny tekst + linia `Hairline` do prawej), odświeżony zestaw bardziej obłych ikon wektorowych w całej aplikacji oraz tryby „Ikony nad edytorem” w Ustawieniach (ikona+tekst / na małym oknie ikona; zawsze tylko ikony). Testy Release: 263/264 (wyjątek ReadOnly na Linux/root). Build: `artifacts/build-261227010/`.

## Build 261227011 (RC) — 2026-12-27

Dopracowanie ikon #7 (Save As), #13 (nożyczki), #15/#16 (strzałki), #38 (HTML) i #39 (CSS) — usunięto haczyki i poprawiono czytelność. Testy Release: 263/264. Build: `artifacts/build-261227011/`.

## Build 261228001 (RC) — 2026-12-28

Nowy design: belka okna z akcjami i wyszukiwarką po prawej (`Ctrl+K`), kwadratowe karty nad edytorem, sidebar projektu z przełącznikiem projektów, karty plików projektu (w tym pliki spoza projektu i nowe karty), tryb „Bez projektu” bez sidebara. Testy Release: 267/268. Build: `artifacts/build-261228001/`.

## Build 261229001 (RC) — 2026-12-29

Dopracowanie kart i belki: tło karty kończy się równo z prawą ramką, `+` stoi bezpośrednio za ostatnią kartą (także przy przewijaniu), „Zapisz jako” ma dyskietkę jak „Zapisz” z akcentem, Cofnij/Ponów mają klasyczne `<`/`>`, a przyciski podziału są czytelniejsze i pokazują aktywny tryb. Testy Release: 269/270. Build: `artifacts/build-261229001/`.

## Build 261229002 (RC) — 2026-12-29

Wyrównanie ikon głównej belki i paska kart: wspólne pola 20 DIP (belka) i 16 DIP (pasek kart), równe marginesy góra/dół, znacznik „Zapisz jako” wewnątrz pola dyskietki, wyśrodkowany krzyżyk i zawartość karty na pełnej wysokości. Testy Release: 270/271. Build: `artifacts/build-261229002/`.

## Build 261229003 (RC) — 2026-12-29

Ujednolicenie rozmiaru ikon do 14 DIP: główna belka (akcje, lupa, kontrolki okna), pasek kart i porównywanie, w tym wektorowe strzałki/krzyżyk paska porównywania oraz ikony menu i dialogów. Testy Release: 270/271. Build: `artifacts/build-261229003/`.

## Build 261229004 (RC) — 2026-12-29

Belka z samym logo (tooltip „Noteix”), Cofnij/Ponów jako pierwsze przyciski sekcji akcji, kompaktowy nagłówek menu z samym logo. Testy Release: 271/272. Build: `artifacts/build-261229004/`.

## Build 261229006 (RC) — 2026-12-29

Interakcja logo: hover w belce pokazuje hamburgera, hover w otwartym menu pokazuje strzałkę wstecz; czytelny kontrast na akcentowym tle. Testy Release: 272/273. Build: `artifacts/build-261229006/`.

## Build 261229009 (RC) — 2026-12-29

Hover logo: sam niebieski hamburger bez tła i obramowania. Otwarte menu: klikalny przycisk X + „Zamknij menu” z lekkim cieniem na ikonie i tekście zamiast tła hover. Testy Release: 272/273. Build: `artifacts/build-261229009/`.

## Build 261229010 (RC) — 2026-12-29

Wyrównanie hamburgera: pole 18 × 14 DIP, równe marginesy 16/16 DIP w belce. Testy Release: 272/273. Build: `artifacts/build-261229010/`.

## Build 261229012 (RC) — 2026-12-29

Karty dokumentów 180 × 36 DIP i pasek kart 36 DIP. Dodano strzałki przewijania ±180 DIP widoczne tylko przy nadmiarze kart, automatyczne dociąganie aktywnej karty po wyborze/dodaniu/zamknięciu/zmianie rozmiaru, obsługę rolki i gestu poziomego dla obu list kart. Testy Release: 279/280. Build: `artifacts/build-261229012/`.

## Build 261229013 (RC) — 2026-12-29

Poprawa gutteru edytora: większy odstęp numerów linii od kodu (10 DIP) i od lewej krawędzi (padding 18 DIP), ukryty mocny separator pionowy AvaloniaEdit. Testy Release: 280/281. Build: `artifacts/build-261229013/`.

## Build 261229014 (RC) — 2026-12-29

Korekta gutteru: 14 DIP odstępu numer→kod i 15 DIP poziomego paddingu edytora. Testy Release: 280/281. Build: `artifacts/build-261229014/`.

## Build 261229015 (RC) — 2026-12-29

Wyrównanie przycisku X „Zamknij menu” do pozycji logo/hamburgera (wspólny środek 28 × 24 DIP). Testy Release: 280/281. Build: `artifacts/build-261229015/`.

## Build 261229016 (RC) — 2026-12-29

Wyrównanie X „Zamknij menu” przez wspólny slot 44 × 22 DIP z logo/hamburgerem — poprawka dla skalowania 150% (Surface Go 2). Testy Release: 280/281. Build: `artifacts/build-261229016/`.

## Build 261229017 (RC) — 2026-12-29

Wyszukiwarka w belce: pole tekstowe bez własnej ramki i tła, jedna pigułka z lupą i widocznym krzyżykiem zamykania. Testy Release: 281/282. Build: `artifacts/build-261229017/`.

## Build 261229018 (RC) — 2026-12-29

Wyszukiwarka: po otwarciu pola znika zewnętrzna ikona lupy; Escape/krzyżyk przywraca ikonę. Testy Release: 281/282. Build: `artifacts/build-261229018/`.

## Build 261229019 (RC) — 2026-12-29

Wyszukiwarka w belce zwężona z 340 do 300 DIP. Testy Release: 281/282. Build: `artifacts/build-261229019/`.

## Build 261230001 (RC) — 2026-12-30

Belka 36 DIP z mniejszymi przyciskami; nowa karta domyślnie otwiera przeprojektowaną stronę główną (mniejsze logo + nazwa po lewej, ustawienia strony głównej po prawej, Ulubione, opcje widoczności sekcji, opcja nowej karty jako pustego pliku); ulubione pliki/foldery; kompaktowy sidebar bez ikony folderu i z mniejszymi ikonami plus/odśwież. Testy Release: 286/287. Build: `artifacts/build-261230001/`.
