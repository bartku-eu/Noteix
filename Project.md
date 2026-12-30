# Project.md — Noteix Application Specification

> Universal working rules: `AGENTS.md`. Release rules: `Release.md`. File layout: `Structure.md`. GitHub rules: `Github.md`. Visual standards: `Design.md`.

## 1. Application identity

- **Application name:** Noteix
- **Working name / codename:** Noteix
- **Short description:** Prosty, nowoczesny edytor tekstu dla Windows (Linux planowany w przyszłości).
- **One-sentence purpose:** Szybki edytor tekstu z kartami, dwoma panelami, porównywaniem i obsługą folderów projektów.
- **Problem being solved:** Lekki edytor z własnym chrome, kartami i obsługą kodowania/linii bez ciężkiego IDE.
- **Target users:** Użytkownicy Windows 11 (desktop oraz tablet Surface Go 2 przy skalowaniu 150%) potrzebujący szybkiego edytora tekstu.
- **Owner's intended use:** Narzędzie autorskie BARTKU.EU (bartku.eu, github.bartku.eu).
- **Starting phase / Build ID:** RC / Build `261230015` (identyfikator z `build-state.json`; brak produktowego SemVer przed RTM)
- **Branding/logo supplied:** `src/Noteix.Desktop/Assets/Noteix.png` i `Noteix.ico` (nowy zestaw „N”; źródła w `icons/`, odświeżone 2026-12-27).
- **Reference applications/products:** Visual Studio Code (inspiracja kartami i panelem), Notepad++.

## 2. Scope and goals

### 2.1 Main goals
Edytor tekstu z kartami, dwoma panelami, porównywaniem, obsługą folderów projektów, motywami i ustawieniami.

### 2.2 Must-have features
1. Edycja tekstu (Undo/Redo, wycinanie, kopiowanie, wklejanie, zaznaczanie).
2. Otwieranie/zapis w wielu kodowaniach i zakończeniach linii.
3. Karty przestrzeni roboczych, dwa panele, porównywanie.
4. Obsługa folderów projektów (drzewo, filtr, operacje na plikach).
5. Motywy Light/Dark/System, ustawienia trwałe.
6. Własny chrome okna, karty, menu aplikacji.

### 2.3 Should-have features (wdrożone)
1. Sesje i odzyskiwanie (recovery).
2. Monitorowanie zewnętrznych zmian.
3. Minimapa, szukanie/zamiana z regex.
4. Lista ostatnich plików/folderów.
5. Wyszukiwanie w plikach projektu (Ctrl+Shift+F).
6. Produktywność edytora: komentarze, duplikowanie/przesuwanie wierszy, auto-wcięcie, nawiasy.
7. Drag & Drop plików/folderów, zmiana kolejności kart, Save All.
8. Prowadnice wcięć, białe znaki, trim końcowych spacji przy zapisie.
9. Poziomy podział paneli.

### 2.4 Later / out of scope
- Instalatory RTM (.exe/.msi, .deb/.rpm, Flatpak) — do decyzji właściciela.
- Auto-update.
- Licencja aplikacji — do decyzji właściciela.

### 2.5 Success definition
Użytkownik może otworzyć, edytować, zapisać i porównać pliki tekstowe, zarządzać folderem projektu, przełączać motywy i zachować ustawienia.

## 3. Users and workflows

Jeden typ użytkownika: autor i tester. Workflow: otwarcie pliku/folderu → edycja → zapis → porównanie; zarządzanie kartami; zmiana motywu/ustawień.

## 4. Functional specification and application logic

Moduły: edytor (AvaloniaEdit), bufor (TextFileStore), karty (Workspaces), panele (Split), porównywanie (DiffPlex), folder (FolderFiles), ustawienia (SettingsStore), motywy (ThemeCatalog), dialogi (NoteixDialog), menu aplikacji (overlay Popup).

Szczegóły: `docs/STAGE3.md`–`docs/STAGE7.md`, `docs/UI_REFINEMENTS.md`.

## 5. UI and visual specification

### 5.1 Overall UI direction
- Visual identity: akcent niebieski (`#1765FF` light / `#74AAFF` dark).
- Density: kompaktowa (title bar 36, kontrolki 30–36, ikony 12–13).
- Initial window size: 900 × 700 DIP; minimum 480 × 360.
- DPI: testowane w headless; natywnie niezweryfikowane.
- Reference screenshots: `docs/screenshots/`, `docs/ui-proof/rc22/`.

### 5.2 Navigation model
- Karty (tab bar) w title barze; menu aplikacji (przycisk w lewym górnym rogu).
- Sidebar folderu (drzewo plików) opcjonalny.
- Ustawienia w oknie dialogowym z zakładkami.

### 5.3 Views and screens
Ekran startowy, edytor (jeden/dwa panele), porównywanie, ustawienia, o aplikacji, menu aplikacji (overlay).

### 5.4 Dialogs, menus and overlays
- `NoteixDialog` — własny chrome, tytuł, body.
- `SettingsWindow` — zakładki Wygląd/Edytor/Pliki i sesje.
- Menu aplikacji — `Popup` w overlay layer, `ContextMenu` jako panel, lewa krawędź = ramka okna.

### 5.5 UI interactions
Skróty klawiszowe (Ctrl+T/W/S/O/N/F/H/G, Ctrl+Shift+F, Ctrl+Alt+S, Ctrl+/, Ctrl+Shift+D, Alt+↑/↓, Alt+←/→, Ctrl+Tab, F7/Shift+F7, Ctrl++/-), środkowy klik na karcie zamyka, drag title bar, double-click maximize, Drag & Drop plików/folderów.

### 5.6 Project-specific design exceptions
- **Title bar 36 DIP** zamiast standardowych 40 DIP (kompaktowy układ).
- **Przyciski okna 44 × 36 DIP** z glifem 10 px zamiast 32×32 / 16 px (kompaktowe).
- **Kontrolki 30–36 DIP** zamiast standardowych 36 (toolbar 30, tabs 33, tab close 25).
- **Radii: tiles 10, tabs 0, buttons 7, menu 12/7** zamiast 10/6/4.
- **Karty dokumentów:** 180 × 36 DIP, promień 0, poziome przewijanie ze strzałkami przy nadmiarze kart.
- **Strona główna:** domyślnie otwierana przez nową kartę; opcje widoczności ostatnich plików/folderów/ulubionych, Ulubione, przełącznik „nowa karta = pusty plik” w Ustawieniach → Strona główna.
- **Sidebar:** bez ikony folderu w przełączniku, kompaktowe wiersze drzewa (26 DIP, font 11) i mniejsze ikony odśwież/plus (12 DIP).
- **Ikony 12–13 DIP** w pasku narzędzi zamiast 16.
- **Typografia 11–32 DIP** zamiast 22/16/14/13/12/11.
- **Pakiet developerski:** od rc.23 zgodny ze standardem — EXE w root, bez wrapper `App/`, skrót `.lnk` zachowany jako konwencja projektowa.
- **RC tylko Windows x64** zamiast zestawu platform.
- **Tylko język polski** zamiast polskiego i angielskiego (do decyzji).
- **Brak standardowych plików** `AGENTS.md`/`Project.md`/itd. (uzupełnione w migracji 2026-12-05).

Uzasadnienie: kompaktowy, użyteczny edytor tekstu dla autora; odchylenia są celowe i spójne w całej aplikacji.

## 6. Data, storage and integrations

- Ustawienia: `%LOCALAPPDATA%/Noteix/settings.json` (`SettingsStore`).
- Sesje/odzyskiwanie: `%LOCALAPPDATA%/Noteix/`.
- Bufory w pamięci; zapis przez plik tymczasowy.
- Brak sieci/API (poza otwieraniem URL repozytorium w „O aplikacji”).
- Brak autentykacji.

## 7. Settings and localization

- Ustawienia: motyw, paleta, czcionka, rozmiar, zawijanie, numery linii, minimapa, prowadnice wcięć, białe znaki, trim przy zapisie, szybkość przewijania, sesje, monitorowanie.
- Język: tylko polski (odchylenie od standardu — do decyzji).
- Motyw: Light, Dark, System.

## 8. About and creator information

- About dialog: dwuczęściowy panel `AboutPanel` według `Design.md §5.7` — karta z separatorem, układ dwukolumnowy powyżej 560 DIP i pionowy poniżej 560 DIP; po lewej logo, nazwa, opis oraz osobne pola **Wersja** (`BuildInfo.Phase`) i **Build** (`BuildInfo.BuildId`); po prawej **Twórca BARTKU.EU**, linki **Strona internetowa** (`https://bartku.eu`) i **GitHub** (`https://github.bartku.eu`) z ikoną, tooltipem, nazwą dostępności i fokusem, nieaktywne sloty **Facebook** i **X** z etykietą `wkrótce`/`Coming soon` oraz copyright `© {rok} BARTKU.EU`. Dialog jest skalowalny i przewijany; zamykany krzyżykiem w pasku tytułu (bez dolnego przycisku).
- Teksty panelu About są dostępne po polsku i angielsku (`AboutLocalization`, wybór przez `CurrentUICulture`); brak starych przycisków „Repozytorium na GitHub”, Instagram/Wsparcie.

## 9. Technology and architecture

- Język: C#; framework: .NET 10; UI: Avalonia 11.3.22.
- Architektura: `Noteix.Core` (ustawienia, modele), `Noteix.Editor` (edytor, TextMate), `Noteix.Desktop` (UI, widoki, dialogi).
- Kluczowe serwisy: `TextFileStore`, `SettingsStore`, `ThemeCatalog`, `TransientScrollbars`.
- Wymagane SDK: .NET 10, Windows 11 (dev).
- Znane ryzyka: natywny Windows/DPI/dotyk niezweryfikowane.

## 10. Platforms and deployment

- Development: Windows 11, Windows x64, Release, framework-dependent.
- RC: Windows x64 only (zatwierdzone przez właściciela).
- **RTM 1.0: wyłącznie Windows x64** (decyzja właściciela, aktualizacja 2026-12-25). Główny cel: Windows 11 desktop i Surface Go 2 przy 150%. Linux, jego buildy, pakiety, instalatory i testy są planowane po RTM (możliwy update).
- Instalatory RTM: wybór `.exe`/`.msi` + portable self-contained ZIP dla Windows; brak paczek Linux.
- Instalatory Windows: do decyzji właściciela (.exe/.msi, portable ZIP).
- Auto-update: brak.

## 11. Supplied assets and references

| Zasób | Przeznaczenie |
|---|---|
| `src/Noteix.Desktop/Assets/Noteix.png` / `Noteix.ico` | ikona aplikacji, title bar, ekran startowy, About (z `icons/`) |
| `icon.png`, `favicon.ico` (root) | OpenCode, GitHub (z `icons/`) |
| `icons/` | paczka źródłowa nowych ikon Noteix: source 2048, PNG 16–1024, ICO pojedyncze i zbiorczy |
| `docs/screenshots/` | galeria w README i docs |
| `artifacts/ui-proof/rc22/` | zrzuty weryfikacyjne RC |
| `artifacts/build-261230015/` | standardowy build RC (ignorowany w Git) |
| `Releases/Noteix-RC-261230015/` | opublikowane paczki ZIP Framework-Dependent i Self-Contained (ignorowane w Git) |
| `build-state.json` | stan licznika Build ID (trackowany w Git) |

## 12. Development stages

| Stage | Phase | Goal | Deliverables | Acceptance criteria |
|---|---|---|---|---|
| 1–6 | Pre-Alpha…Beta | Fundament, edytor, foldery, porównywanie | kod + testy + paczki | zielone testy, build |
| 7 | RC | Kandydat produkcyjny | RC Build 261230015, paczki ZIP, GitHub Release `rc-261230015`, repozytorium publiczne, dokumentacja, zrzuty | 300/301 testów, walidacja Windows/Surface Go 2 |
| 8 | RTM | Finalne wydanie | instalatory, release notes | zatwierdzenie właściciela |

## 13. Acceptance criteria

### Application-wide
- [ ] Build Release bez błędów/ostrzeżeń
- [ ] Testy 300/301 (wyjątek ReadOnly na Linux/root; na Windows komplet)
- [ ] Zrzuty headless bez clippingu i z poprawnymi motywami

### Functional
- [ ] Otwieranie/zapis w wielu kodowaniach i liniach
- [ ] Karty, dwa panele, porównywanie
- [ ] Folder projektu, operacje na plikach
- [ ] Ustawienia i motywy trwałe

### Visual
- [ ] Własny chrome, karty, menu, przyciski okna
- [ ] Light/Dark/System
- [ ] Kompaktowy układ bez obcinania

### Reliability, performance and security
- [ ] Sesje/odzyskiwanie
- [ ] Zewnętrzne zmiany plików
- [ ] Brak sekretów w repo

### Platform and release
- [ ] Windows x64 framework-dependent paczka
- [ ] Manifest i sumy SHA-256
- [ ] Natywna weryfikacja Windows (do zrobienia)

## 14. Known issues, assumptions and open decisions

| Item | Type | Impact | Proposed default | Owner decision |
|---|---|---|---|---|
| Tylko polski | założenie | brak angielskiego | udokumentować rezygnację lub dodać | do decyzji |
| Linux | przyszłość | poza zakresem 1.0 | zaplanować po 1.0 | zatwierdzone (Windows-only) |
| Title bar 36 DIP | odchylenie | kompaktowy układ | udokumentować | zatwierdzone (kompakt) |
| Wrapper `App/` + skrót | odchylenie | pakiet inny niż standard | **usunięte w rc.23** — teraz standardowy layout | zatwierdzone migracja |
| RC/RTM tylko Windows | decyzja | brak testów Linux | udokumentować, Linux w przyszłości | zatwierdzone (Windows-only) |
| `sourceCommit` manifestu | problem | metadane niezgodne z repo | przebudować przy release | do zrobienia |
| Brak placeholdery About | brak | niekompletny About | dodać przy RTM | do decyzji |

## 15. Project-specific rules and approvals

- **Approved deviations:** title bar 36 DIP, kompaktowe wymiary, 1.0 tylko Windows x64 (Linux w przyszłości), tylko język polski.
- **Removed deviations (migracja 2026-12-05):** wrapper `App/` + skrót `.lnk` — zastąpione standardowym layoutem (EXE w root, skrót zachowany jako konwencja projektowa).
- **Explicitly prohibited behaviour:** nie publikować bez zgody właściciela; nie ujawniać sekretów; nie usuwać funkcjonalności bez zgody.
- **Owner-approved technical choices:** Avalonia 11.3.22, .NET 10, framework-dependent, Windows x64, skrót `.lnk`; 1.0 Windows-only, Linux później.
- **Approval required before:** RTM, wybór licencji, publikacja GitHub Release, zmiana widoczności repozytorium, migracja struktury katalogów.
- **Other project-specific instructions:** komunikacja po polsku; raportować co niezweryfikowane natywnie.
- **Build identity (Release.md):** standardowe buildy w `artifacts/build-<BuildID>/`, logi w `/tmp/opencode/noteix-build-logs/`; `Releases/` zarezerwowane dla zatwierdzonych milestone’ów (dla RC 261230015 zatwierdzone przez właściciela i opublikowane jako GitHub Release `rc-261230015`).
