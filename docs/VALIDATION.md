# Publikacja RC — Build 261230015 (2026-12-30)

Przygotowano i opublikowano jako **prerelease** GitHub Release `rc-261230015` (repozytorium `bartku-eu/Noteix` ustawione jako publiczne):

- `Noteix-RC-261230015-Windows-x64-Framework-Dependent.zip` — 13 MB, wymaga zainstalowanego .NET 10 Runtime (x64); SHA-256 `a2c6486a5760db84611404541b830855df69b56487dfb72da58ef876c45b9974`.
- `Noteix-RC-261230015-Windows-x64-Self-Contained.zip` — 47 MB, zawiera pełne środowisko .NET 10; SHA-256 `d280d029b03f9198b6692c87b64a9e0f82473f2e7fe5322850e1cc2bcb7d0d62`.
- Pliki źródłowe paczek lokalnie w `Releases/Noteix-RC-261230015/` (katalog ignorowany w Git); obie paczki ZIP mają pliki aplikacji w katalogu głównym i zostały sprawdzone pod kątem integralności oraz obecności `Noteix.Desktop.exe`. Testy pozostają 300/301 (znany wyjątek ReadOnly na Linux/root); weryfikacja Windows/Surface Go 2 150% nadal po stronie właściciela.

# Aktualizacja Build 261230015 (RC) — 2026-12-30

Przygotowano standardowy build Windows x64 w `artifacts/build-261230015/` (framework-dependent, bez ZIP). Korekta: tekst i kontrolki paska statusu zostały podniesione o 1 DIP (`Padding="14,0,4,4"`), aby górny i dolny margines tekstu były optycznie równe (kompensacja linii bazowej Segoe UI); ikona minimapy pozostała idealnie wyśrodkowana (`Margin="0,0,4,0"`). Testy Release: 300 z 301 (42/42 Editor i 258/259 Core; wyjątek `ReadOnlyFileIsNotModified` na Linux/root). Odświeżono zrzuty `23-minimap-dark.png` i pozostałe. Nie wykonano natywnej weryfikacji Windows/Surface Go 2 150%.

# Aktualizacja Build 261230014 (RC) — 2026-12-30

Przygotowano standardowy build Windows x64 w `artifacts/build-261230014/` (framework-dependent, bez ZIP). Korekta: cała zawartość paska statusu wraz z ikoną minimapy została podniesiona o 1 DIP (`Padding="14,0,4,2"`, ikona `Margin="0,0,4,0"`), zachowując wspólną linię tekstu i ikony. Testy Release: 300 z 301 (42/42 Editor i 258/259 Core; wyjątek `ReadOnlyFileIsNotModified` na Linux/root). Odświeżono zrzuty `23-minimap-dark.png` i pozostałe. Nie wykonano natywnej weryfikacji Windows/Surface Go 2 150%.

# Aktualizacja Build 261230013 (RC) — 2026-12-30

Przygotowano standardowy build Windows x64 w `artifacts/build-261230013/` (framework-dependent, bez ZIP). Zmiany: cała zawartość paska statusu jest wyrównana do jednej linii z ikoną minimapy (padding paska `14,0,4,0`), a karta „Strona startowa” zamyka aplikację tylko wtedy, gdy nie ma innych otwartych kart; w przeciwnym razie zamyka tylko siebie i przełącza na pozostałą kartę. Testy Release: 300 z 301 (42/42 Editor i 258/259 Core; wyjątek `ReadOnlyFileIsNotModified` na Linux/root). Odświeżono zrzuty `23-minimap-dark.png` i pozostałe. Nie wykonano natywnej weryfikacji Windows/Surface Go 2 150%.

# Aktualizacja Build 261230011 (RC) — 2026-12-30

Przygotowano standardowy build Windows x64 w `artifacts/build-261230011/` (framework-dependent, bez ZIP). Zmiana: ikona minimapy w pasku statusu (11 DIP) została obniżona o 2 DIP (`Margin="0,2,4,0"`, `VerticalAlignment=Center`), aby leżała optycznie w linii tekstu paska statusu. Testy Release: 299 z 300 (42/42 Editor i 257/258 Core; wyjątek `ReadOnlyFileIsNotModified` na Linux/root). Odświeżono zrzuty `23-minimap-dark.png` i pozostałe. Nie wykonano natywnej weryfikacji Windows/Surface Go 2 150%.

# Aktualizacja Build 261230010 (RC) — 2026-12-30

Przygotowano standardowy build Windows x64 w `artifacts/build-261230010/` (framework-dependent, bez ZIP). Zmiana: usunięto dolny przycisk „Zamknij” z dialogu „O aplikacji” (zamykanie krzyżykiem paska tytułu) i zmniejszono ciało dialogu do 760 × 416 DIP; panel pozostaje skalowalny i przewijany. Testy Release: 299 z 300 (42/42 Editor i 257/258 Core; wyjątek `ReadOnlyFileIsNotModified` na Linux/root). Odświeżono zrzuty `07-about.png` i `24-about-dark.png` oraz pozostałe. Nie wykonano natywnej weryfikacji Windows/Surface Go 2 150%.

# Aktualizacja Build 261230009 (RC) — 2026-12-30

Przygotowano standardowy build Windows x64 w `artifacts/build-261230009/` (framework-dependent, bez ZIP). Wdrożono panel „O aplikacji” według `Design.md §5.7` (sekcji brak w repo — użyto `mockups/about/rollout/Design-5.7-About-panel.md`): dwuczęściowa karta z separatorem, responsywny układ pionowy poniżej 560 DIP, osobne pola Wersja/Build z metadanych builda, twórca BARTKU.EU, aktywne linki Strona/GitHub z ikonami, tooltipami i nazwami dostępności, nieaktywne sloty Facebook/X „wkrótce”/„Coming soon”, copyright oraz teksty PL/EN. Dialog jest skalowalny i przewijany, z przyciskiem Zamknij. Dodano testy `AboutPanelTests`; testy Release: 299 z 300 (42/42 Editor i 257/258 Core; wyjątek `ReadOnlyFileIsNotModified` na Linux/root). Odświeżono zrzuty `07-about.png` (jasny) i `24-about-dark.png` (ciemny). Nie wykonano natywnej weryfikacji Windows/Surface Go 2 150%.

# Aktualizacja Build 261230008 (RC) — 2026-12-30

Przygotowano standardowy build Windows x64 w `artifacts/build-261230008/` (framework-dependent, bez ZIP). Zmiany: sekcja „O aplikacji” pokazuje Developer `BARTKU.EU`, stronę `bartku.eu` i GitHub `github.bartku.eu` (linki otwierane w przeglądarce), bez akcji „Repozytorium na GitHub”; innych social mediów wcześniej nie było. Ikona minimapy w pasku statusu jest mniejsza o 15% (11 DIP) i wyrównana do linii tekstu (`UTF-8`, `LF`, `100%`). Testy Release: 296 z 297 (42/42 Editor i 254/255 Core; wyjątek `ReadOnlyFileIsNotModified` na Linux/root). Odświeżono zrzuty `07-about.png`, `23-minimap-dark.png` i pozostałe. Nie wykonano natywnej weryfikacji Windows/Surface Go 2 150%.

# Aktualizacja Build 261230007 (RC) — 2026-12-30

Przygotowano standardowy build Windows x64 w `artifacts/build-261230007/` (framework-dependent, bez ZIP). Zmiany: hover projektu nie ma już tła — nazwa jest domyślnie zwykłą czcionką i pogrubia się na hover/fokusie, a chevron pokazuje się na hover; wiersze drzewa projektu mają kwadratowy hover/zaznaczenie na pełną szerokość sidebaru (bez zaokrągleń i marginesów); ikona minimapy została obniżona jako jedyny element paska statusu (`VerticalAlignment=Bottom`, margines 2 DIP od dołu), reszta danych pozostała bez zmian. Testy Release: 296 z 297 (42/42 Editor i 254/255 Core; wyjątek `ReadOnlyFileIsNotModified` na Linux/root). Odświeżono zrzuty `22-project-hover-dark.png`, `23-minimap-dark.png` i pozostałe. Nie wykonano natywnej weryfikacji Windows/Surface Go 2 150%.

# Aktualizacja Build 261230006 (RC) — 2026-12-30

Przygotowano standardowy build Windows x64 w `artifacts/build-261230006/` (framework-dependent, bez ZIP). Zmiany: efekt hover obejmuje tylko linię z nazwą projektu (mniejszy pill, promień 3 DIP, równe marginesy), a chevron jest ukryty i pojawia się na hover/fokusie; pasek statusu przywraca pionowe położenie pozostałych danych (padding `14,0,4,4`), a ikona minimapy jest osobnym overlayem w prawym dolnym rogu z zarezerwowanym slotem 24 DIP, więc nie nachodzi na `100%` i pozostaje wyśrodkowana. Testy Release: 296 z 297 (42/42 Editor i 254/255 Core; wyjątek `ReadOnlyFileIsNotModified` na Linux/root). Odświeżono zrzuty `22-project-hover-dark.png`, `23-minimap-dark.png` i pozostałe. Nie wykonano natywnej weryfikacji Windows/Surface Go 2 150%.

# Aktualizacja Build 261230005 (RC) — 2026-12-30

Przygotowano standardowy build Windows x64 w `artifacts/build-261230005/` (framework-dependent, bez ZIP). Zmiany: hover przełącznika projektu ma mniejszy promień 5 DIP i równe marginesy 8 DIP po bokach; długie nazwy projektów są skracane wielokropkiem bez gubienia chevronu; ikona minimapy w pasku statusu jest zwężona do 24 DIP i przesunięta bliżej prawego/dolnego narożnika (padding paska statusu `14,0,4,0`, bez prawego paddingu wewnętrznego). Testy Release: 296 z 297 (42/42 Editor i 254/255 Core; wyjątek `ReadOnlyFileIsNotModified` na Linux/root). Zaktualizowano zrzuty `22-project-hover-dark.png` i `23-minimap-dark.png`. Nie wykonano natywnej weryfikacji Windows/Surface Go 2 150%.

# Aktualizacja Build 261230004 (RC) — 2026-12-30

Przygotowano standardowy build Windows x64 w `artifacts/build-261230004/` (framework-dependent, bez ZIP). Zmiany: powiększono i wyrównano hover przełącznika projektu (30 DIP wysokości, pełna szerokość kolumny nagłówka, padding `6,0`, wspólna linia z odśwież/plus); dodano ikonę `MinimapButton` w prawym dolnym rogu paska statusu, która pokazuje/ukrywa minimapę w obu panelach, zapisuje `Minimap` w ustawieniach i ma aktywny stan akcentowy; usunięto czarny kwadracik w narożniku pasków przewijania (`PART_ScrollBarsSeparator` ma teraz przezroczyste tło). Testy Release: 295 z 296 (42/42 Editor i 253/254 Core; wyjątek `ReadOnlyFileIsNotModified` na Linux/root). Dodano zrzuty `22-project-hover-dark.png`, `23-minimap-dark.png` i odświeżono pozostałe. Nie wykonano natywnej weryfikacji Windows/Surface Go 2 150%.

# Aktualizacja Build 261230003 (RC) — 2026-12-30

Przygotowano standardowy build Windows x64 w `artifacts/build-261230003/` (framework-dependent, bez ZIP). Zmiany: przesunięto nagłówek sidebaru wyżej (pierwszy wiersz 54 → 38 DIP, „PROJEKT” ~10 DIP od góry sidebaru); chevrony drzewa mają muted ton `WindowFrame` zamiast białego; menu projektu, menu `+` i menu kontekstowe drzewa mają ikony, a aktywne projekty są pogrubione; wszystkie menu kontekstowe mają zaokrąglony hover (`CornerRadius=7`, wcięcie `2,1`, `SoftHover`). Menu projektu listuje wiele projektów i przełącza między nimi; `Bez projektu` wraca do Home / pojedynczych plików bez sidebaru. Testy Release: 293 z 294 (42/42 Editor i 251/252 Core; wyjątek `ReadOnlyFileIsNotModified` na Linux/root). Dodano zrzuty `19-project-dark.png`, `20-project-menu-dark.png`, `21-project-add-menu-dark.png` i odświeżono pozostałe. Nie wykonano natywnej weryfikacji Windows/Surface Go 2 150%.

# Aktualizacja Build 261230002 (RC) — 2026-12-30

Przygotowano standardowy build Windows x64 w `artifacts/build-261230002/` (framework-dependent, bez ZIP). Zmiany: wyrównano optycznie wszystkie ikony belki (Cofnij/Ponów o 20% mniejsze, bez separatora); belka pokazuje akcje `+ Nowy plik` / `Otwórz folder` / `Otwórz plik` na stronie głównej i akcje edytora przy otwartym pliku/folderze; zwiększono lewy odstęp chevronu w drzewie; `+` w sidebarze otwiera menu `Nowy plik…` / `Nowy folder…`, a dialog nazwy jest zwarty z wyśrodkowanymi przyciskami; zamknięcie ostatniego dokumentu otwiera Home, zamknięcie Home zamyka aplikację; dodano `Zamknij projekt` w menu projektu, a zamknięcie ostatniego pliku zostawia sidebar; usunięto szczelinę między sidebarem a paskiem kart (splitter jako overlay); kafle Home wypełniają trzy równe kolumny, mają 64 DIP wysokości i układ ikona + tekst w jednej linii. Testy Release: 291 z 292 (42/42 Editor i 249/250 Core; wyjątek `ReadOnlyFileIsNotModified` na Linux/root). Odświeżono zrzuty `docs/screenshots/` (dodano `18-new-folder-dialog.png`). Nie wykonano natywnej weryfikacji Windows/Surface Go 2 150%.

# Aktualizacja Build 261230001 (RC) — 2026-12-30

Przygotowano standardowy build Windows x64 w `artifacts/build-261230001/` (framework-dependent, bez ZIP). Zmiany: belka okna i kontrolki mają 36 DIP wysokości z mniejszymi marginesami; nowa karta domyślnie otwiera stronę główną z opcją nowego pustego pliku; przeprojektowano stronę główną (mniejsze logo + nazwa po lewej, bez podtytułu, ustawienia strony głównej po prawej, Ulubione, ukrywane sekcje ostatnich/ulubionych) oraz dodano sekcję Ustawienia → Strona główna; ulubione pliki/foldery można dodawać z drzewa i ostatnich; sidebar bez ikony folderu, z kompaktowym drzewem i mniejszymi ikonami plus/odśwież. Testy Release: 286 z 287 (42/42 Editor i 244/245 Core; wyjątek `ReadOnlyFileIsNotModified` na Linux/root). Odświeżono zrzuty `docs/screenshots/` (dodano `16-home-settings.png`, `17-home-favorites.png`). Nie wykonano natywnej weryfikacji Windows/Surface Go 2 150%.

# Aktualizacja Build 261229019 (RC) — 2026-12-29

Przygotowano standardowy build Windows x64 w `artifacts/build-261229019/` (framework-dependent, bez ZIP). Poprawka UI: pole wyszukiwania w belce zwężono z 340 do 300 DIP — nadal mieści pełny placeholder, lupę i krzyżyk zamykania, bez nadmiarowej pustej przestrzeni. Testy Release: 281 z 282 (42/42 Editor i 239/240 Core; wyjątek `ReadOnlyFileIsNotModified` na Linux/root). Odświeżono zrzuty `docs/screenshots/`. Nie wykonano natywnej weryfikacji Windows/Surface Go 2 150%.

# Aktualizacja Build 261229018 (RC) — 2026-12-29

Przygotowano standardowy build Windows x64 w `artifacts/build-261229018/` (framework-dependent, bez ZIP). Poprawka UI: po otwarciu pola wyszukiwania w belce znika osobna ikona lupy po prawej (zostaje tylko lupa wewnątrz pigułki); Escape lub zamknięcie krzyżykiem ukrywa pole i przywraca ikonę lupy. Testy Release: 281 z 282 (42/42 Editor i 239/240 Core; wyjątek `ReadOnlyFileIsNotModified` na Linux/root). Odświeżono zrzuty `docs/screenshots/`. Nie wykonano natywnej weryfikacji Windows/Surface Go 2 150%.

# Aktualizacja Build 261229017 (RC) — 2026-12-29

Przygotowano standardowy build Windows x64 w `artifacts/build-261229017/` (framework-dependent, bez ZIP). Poprawka UI: pole wyszukiwania w belce nie rysuje już własnej niebieskiej ramki TextBox (tło i obramowanie wewnętrzne są przezroczyste w stanach normalnym, hover i focus), więc jedyną ramką jest pigułka `TopSearchPanel`; krzyżyk zamykania ma widoczną grubość linii 1,5 DIP, a tekst ma 12 px. Testy Release: 281 z 282 (42/42 Editor i 239/240 Core; wyjątek `ReadOnlyFileIsNotModified` na Linux/root). Odświeżono zrzuty `docs/screenshots/` (dodano `15-top-search.png`). Nie wykonano natywnej weryfikacji Windows/Surface Go 2 150%.

# Aktualizacja Build 261229016 (RC) — 2026-12-29

Przygotowano standardowy build Windows x64 w `artifacts/build-261229016/` (framework-dependent, bez ZIP). Poprawka UI pod skalowanie 150%: ikona X „Zamknij menu” jest umieszczona w tym samym slocie 44 × 22 DIP co logo/hamburger (wspólny obszar i środek, bez zależności od paddingu 15 DIP), więc zaokrąglenia przy 150% nie przesuwają X względem logo. Testy Release: 280 z 281 (42/42 Editor i 238/239 Core; wyjątek `ReadOnlyFileIsNotModified` na Linux/root). Odświeżono zrzuty `docs/screenshots/`. Nie wykonano natywnej weryfikacji Windows/Surface Go 2 150%.

# Aktualizacja Build 261229015 (RC) — 2026-12-29

Przygotowano standardowy build Windows x64 w `artifacts/build-261229015/` (framework-dependent, bez ZIP). Poprawka UI: przycisk X „Zamknij menu” w nagłówku otwartego menu jest wyrównany dokładnie do pozycji logo w belce (ten sam środek X = 28 DIP, ten sam środek Y = 24 DIP); logo, hamburger i X mają wspólny środek. Testy Release: 280 z 281 (42/42 Editor i 238/239 Core; wyjątek `ReadOnlyFileIsNotModified` na Linux/root). Odświeżono zrzuty `docs/screenshots/`. Nie wykonano natywnej weryfikacji Windows/Surface Go 2 150%.

# Aktualizacja Build 261229014 (RC) — 2026-12-29

Przygotowano standardowy build Windows x64 w `artifacts/build-261229014/` (framework-dependent, bez ZIP). Poprawka UI: numeracja linii ma teraz 14 DIP odstępu od kodu (wcześniej 10 DIP), a lewy/poziomy padding edytora zmniejszono z 18 do 15 DIP — lewy margines jest minimalnie mniejszy, a kod ma więcej oddechu od numerów. Testy Release: 280 z 281 (42/42 Editor i 238/239 Core; wyjątek `ReadOnlyFileIsNotModified` na Linux/root). Odświeżono zrzuty `docs/screenshots/`. Nie wykonano natywnej weryfikacji Windows/Surface Go 2 150%.

# Aktualizacja Build 261229013 (RC) — 2026-12-29

Przygotowano standardowy build Windows x64 w `artifacts/build-261229013/` (framework-dependent, bez ZIP). Poprawka UI: gutter edytora ma 18 DIP poziomego paddingu, 10 DIP odstępu między numerami linii a kodem i ukryty mocny pionowy separator AvaloniaEdit; numery linii są czytelne bez wrażenia ciasnoty. Testy Release: 280 z 281 (42/42 Editor i 238/239 Core; wyjątek `ReadOnlyFileIsNotModified` na Linux/root). Odświeżono zrzuty `docs/screenshots/`. Nie wykonano natywnej weryfikacji Windows/Surface Go 2 150%.

# Aktualizacja Build 261229012 (RC) — 2026-12-29

Przygotowano standardowy build Windows x64 w `artifacts/build-261229012/` (framework-dependent, bez ZIP). Zmiany: karty dokumentów mają 180 × 36 DIP i pasek kart 36 DIP (zachowane kwadratowe 0 DIP, akcent, zamykanie i drag & drop); przy nadmiarze kart na końcu paska pojawiają się strzałki przewijania ±180 DIP, nieaktywne na krańcach i ukrywane po poszerzeniu okna. Dodano obsługę przewijania kółkiem (także poziomo) i gestem poziomym dla FolderTabsList oraz automatyczne dociąganie aktywnej karty po wyborze, dodaniu, zamknięciu i zmianie rozmiaru okna. Testy Release: 279 z 280 (42/42 Editor i 237/238 Core; wyjątek `ReadOnlyFileIsNotModified` na Linux/root). Odświeżono zrzuty `docs/screenshots/`. Nie wykonano natywnej weryfikacji Windows/Surface Go 2 150%.

# Aktualizacja Build 261229010 (RC) — 2026-12-29

Przygotowano standardowy build Windows x64 w `artifacts/build-261229010/` (framework-dependent, bez ZIP). Poprawka: hamburger w miejscu logo ma teraz równe marginesy góra/dół (16 DIP każdy) dzięki polu 18 × 14 DIP zamiast 18 × 18 DIP. Testy Release: 272 z 273 (42/42 Editor i 230/231 Core; wyjątek `ReadOnlyFileIsNotModified` na Linux/root). Odświeżono zrzuty `docs/screenshots/`. Nie wykonano natywnej weryfikacji Windows/Surface Go 2 150%.

# Aktualizacja Build 261229009 (RC) — 2026-12-29

Przygotowano standardowy build Windows x64 w `artifacts/build-261229009/` (framework-dependent, bez ZIP). Zmiany: hover logo w belce to sam niebieski hamburger bez tła i obramowania; w otwartym menu zamiast strzałki wstecz jest klikalny przycisk X + „Zamknij menu” (wspólny obszar kliknięcia), bez zmiany tła na hover, z delikatnym cieniem na ikonie i tekście. Testy Release: 272 z 273 (42/42 Editor i 230/231 Core; wyjątek `ReadOnlyFileIsNotModified` na Linux/root). Odświeżono zrzuty `docs/screenshots/`. Nie wykonano natywnej weryfikacji Windows/Surface Go 2 150%.

# Aktualizacja Build 261229006 (RC) — 2026-12-29

Przygotowano standardowy build Windows x64 w `artifacts/build-261229006/` (framework-dependent, bez ZIP). Zmiany: logo w głównej belce po najechaniu zamienia się w ikonę hamburgera (wskazując menu), a przycisk logo w otwartym menu po najechaniu pokazuje strzałkę wstecz (zamknięcie menu); ikony na akcentowym tle hover używają `CardSurface` dla czytelnego kontrastu. Testy Release: 272 z 273 (42/42 Editor i 230/231 Core; wyjątek `ReadOnlyFileIsNotModified` na Linux/root). Odświeżono zrzuty `docs/screenshots/`. Nie wykonano natywnej weryfikacji Windows/Surface Go 2 150%.

# Aktualizacja Build 261229004 (RC) — 2026-12-29

Przygotowano standardowy build Windows x64 w `artifacts/build-261229004/` (framework-dependent, bez ZIP). Zmiany: w głównej belce zostało tylko logo (44 × 40 DIP), nazwa „Noteix” jest tooltipem; przyciski Cofnij/Ponów przeniesiono na początek sekcji akcji przed folderem i plikami, więc ikony są bliżej lewej krawędzi. Nagłówek menu powtarza kompaktowe logo. Testy Release: 271 z 272 (42/42 Editor i 229/230 Core; wyjątek `ReadOnlyFileIsNotModified` na Linux/root). Odświeżono zrzuty `docs/screenshots/`. Nie wykonano natywnej weryfikacji Windows/Surface Go 2 150%.

# Aktualizacja Build 261229003 (RC) — 2026-12-29

Przygotowano standardowy build Windows x64 w `artifacts/build-261229003/` (framework-dependent, bez ZIP). Zmiany: wszystkie ikony akcji w głównej belce, lupa, kontrolki okna, przyciski paska kart oraz ikony porównywania mają spójny rozmiar 14 × 14 DIP; kontrolki okna powiększono delikatnie z 12 do 14 DIP, a pasek porównywania dostał wektorowe strzałki i krzyżyk 14 DIP. Testy Release: 270 z 271 (42/42 Editor i 228/229 Core; wyjątek `ReadOnlyFileIsNotModified` na Linux/root). Odświeżono zrzuty `docs/screenshots/`. Nie wykonano natywnej weryfikacji Windows/Surface Go 2 150%.

# Aktualizacja Build 261229002 (RC) — 2026-12-29

Przygotowano standardowy build Windows x64 w `artifacts/build-261229002/` (framework-dependent, bez ZIP). Zmiany: ikony akcji w głównej belce mają wspólne pole 20 × 20 DIP (14 DIP marginesu góra/dół), a przyciski paska kart dostały osobny styl `tabbar` 32 × 32 DIP z ikoną 16 × 16 DIP (12 DIP marginesu); „Zapisz jako” mieści akcent w tym samym polu co dyskietka, a zawartość karty jest wyrównana do pełnej wysokości 40 DIP. Testy Release: 270 z 271 (42/42 Editor i 228/229 Core; wyjątek `ReadOnlyFileIsNotModified` na Linux/root). Odświeżono zrzuty `docs/screenshots/`. Nie wykonano natywnej weryfikacji Windows/Surface Go 2 150%.

# Aktualizacja Build 261229001 (RC) — 2026-12-29

Przygotowano standardowy build Windows x64 w `artifacts/build-261229001/` (framework-dependent, bez ZIP). Zmiany: karta i jej prawa ramka mają wspólną krawędź (padding przeniesiony do szablonu karty), `+` znajduje się bezpośrednio za ostatnią kartą lub widocznym fragmentem przewijanej listy, „Zapisz jako” ma dyskietkę identyczną jak „Zapisz” z akcentowym znacznikiem, Cofnij/Ponów używają klasycznych `<`/`>`, a przyciski podziału mają czytelniejsze ramki, większe odstępy, separator i podświetlenie aktywnego trybu. Testy Release: 269 z 270 (42/42 Editor i 227/228 Core; wyjątek `ReadOnlyFileIsNotModified` na Linux/root). Odświeżono zrzuty `docs/screenshots/`. Nie wykonano natywnej weryfikacji Windows/Surface Go 2 150%.

# Aktualizacja Build 261228001 (RC) — 2026-12-28

Przygotowano standardowy build Windows x64 w `artifacts/build-261228001/` (framework-dependent, bez ZIP). Zmiany: nowa belka okna i wyszukiwarka po prawej (`Ctrl+K`), kwadratowe karty nad edytorem, model folder=projekt z kartami plików projektu, przełącznikiem projektów i trybem „Bez projektu” bez sidebara. Testy Release: 267 z 268 (wyjątek `ReadOnlyFileIsNotModified` na Linux/root). Odświeżono zrzuty `docs/screenshots/`. Nie wykonano natywnej weryfikacji Windows/Surface Go 2 150%.

# Aktualizacja Build 261227011 (RC) — 2026-12-27

Przygotowano standardowy build Windows x64 w `artifacts/build-261227011/` (framework-dependent, bez ZIP). Zmiany: dopracowane ikony #7, #13, #15, #16, #38 i #39 z arkusza ikon. Testy Release: 263 z 264 (wyjątek `ReadOnlyFileIsNotModified` na Linux/root). Odświeżono zrzuty `docs/screenshots/`. Nie wykonano natywnej weryfikacji Windows/Surface Go 2 150%.

# Aktualizacja Build 261227010 (RC) — 2026-12-27

Przygotowano standardowy build Windows x64 w `artifacts/build-261227010/` (framework-dependent, bez ZIP). Zmiany: alternatywny wygląd nagłówków sekcji menu, nowe bardziej obłe ikony wektorowe w całej aplikacji oraz dwa tryby ikon nad edytorem w Ustawieniach (z zapisem i natychmiastowym zastosowaniem). Testy Release: 263 z 264 (wyjątek `ReadOnlyFileIsNotModified` na Linux/root). Odświeżono zrzuty `docs/screenshots/`. Nie wykonano natywnej weryfikacji Windows/Surface Go 2 150%.

# Aktualizacja Build 261227009 (RC) — 2026-12-27

Przygotowano standardowy build Windows x64 w `artifacts/build-261227009/` (framework-dependent, bez ZIP). Zmiana: wyeksponowane nagłówki sekcji menu (pasek `SelectionSurface`, akcentowy znacznik, uppercase z odstępem liter, separatory `Hairline`). Testy Release: 262 z 263 (wyjątek `ReadOnlyFileIsNotModified` na Linux/root). Odświeżono zrzuty `docs/screenshots/`. Nie wykonano natywnej weryfikacji Windows/Surface Go 2 150%.

# Aktualizacja Build 261227008 (RC) — 2026-12-27

Przygotowano standardowy build Windows x64 w `artifacts/build-261227008/` (framework-dependent, bez ZIP). Zawiera ujednoliconą powierzchnię menu (`TabSurface` dla nagłówka, panelu i listy) oraz widoczną ramkę overlay. Testy Release: 262 z 263 (wyjątek `ReadOnlyFileIsNotModified` na Linux/root). Odświeżono zrzuty `docs/screenshots/`. Nie wykonano natywnej weryfikacji Windows/Surface Go 2 150%.

# Aktualizacja Build 261227007 (RC) — 2026-12-27

Przygotowano standardowy build Windows x64 w `artifacts/build-261227007/` (framework-dependent, bez ZIP). Zmiana: całe menu aplikacji (nagłówek, panel, lista) używa jednej nieprzezroczystej powierzchni `TabSurface`, więc górna część nie odcina się kolorem od reszty menu ani od belki. Ramka overlay pozostaje widoczna. Testy Release: 262 z 263 (wyjątek `ReadOnlyFileIsNotModified` na Linux/root). Odświeżono zrzuty `docs/screenshots/`. Nie wykonano natywnej weryfikacji Windows/Surface Go 2 150%.

# Aktualizacja Build 261227006 (RC) — 2026-12-27

Przygotowano standardowy build Windows x64 w `artifacts/build-261227006/` (framework-dependent, bez ZIP). Zmiany: stała szerokość kart 200 DIP z przycinaniem tytułu; naprawiona ramka menu (overlay nad przycinaną treścią — prawa/dolna krawędź i prawy dolny łuk) i nagłówek na dynamicznym `TabSurface`; naprawione fałszywe „nieczytelne kopie sesji” (checksum z surowych danych, starsze kopie bez `Orientation` czytelne, uszkodzone archiwizowane po jednym zgłoszeniu). Testy Release: 262 z 263 (wyjątek `ReadOnlyFileIsNotModified` na Linux/root). Odświeżono zrzuty `docs/screenshots/`. Nie wykonano natywnej weryfikacji Windows/Surface Go 2 150%.

# Aktualizacja Build 261227005 (RC) — 2026-12-27

Przygotowano standardowy build Windows x64 w `artifacts/build-261227005/` (framework-dependent, bez ZIP). Zmiany: jedna spójna powierzchnia `TabSurface` dla belki, kart, paska narzędzi, nagłówka menu, strony startowej i edytora; edytor w kolorze palety zamiast szarego tła TextMate; czytelniejsze tokeny `DarkPlus` dla ciemnych Plum/Sand. Testy Release: 259 z 260 (wyjątek `ReadOnlyFileIsNotModified` na Linux/root). Odświeżono wszystkie zrzuty `docs/screenshots/`. Nie wykonano natywnej weryfikacji Windows/Surface Go 2 150%.

# Aktualizacja Build 261227004 (RC) — 2026-12-27

Przygotowano standardowy build Windows x64 w `artifacts/build-261227004/` (framework-dependent, bez ZIP). Zmiany: wklęsłe dolne narożniki aktywnej karty z obramowaniem `Hairline` po łuku oraz kolor karty i paska narzędzi równy powierzchni aktywnej zawartości (`HomeSurface` na stronie startowej, tło edytora w dokumencie). Testy Release: 259 z 260 (wyjątek `ReadOnlyFileIsNotModified` na Linux/root). Odświeżono wszystkie zrzuty `docs/screenshots/`. Nie wykonano natywnej weryfikacji Windows/Surface Go 2 150%.

# Aktualizacja Build 261227003 (RC) — 2026-12-27

Przygotowano standardowy build Windows x64 w `artifacts/build-261227003/` (framework-dependent, bez ZIP). Zmiana: nowy zestaw ikon Noteix („N”) z `icons/` podmieniony w `Assets/Noteix.png`/`Noteix.ico`, root `icon.png`/`favicon.ico` oraz wszędzie w UI i w ikonie EXE. Zasoby EXE zawierają 7 rozmiarów 16–256 px. Testy Release: 258 z 259 (wyjątek `ReadOnlyFileIsNotModified` na Linux/root). Odświeżono wszystkie zrzuty `docs/screenshots/`. Nie wykonano natywnej weryfikacji Windows/Surface Go 2 150%.

# Aktualizacja Build 261227002 (RC) — 2026-12-27

Przygotowano standardowy build Windows x64 w `artifacts/build-261227002/` (framework-dependent, bez ZIP). Zmiany: separator belki `Hairline` za kartami, obramowanie aktywnej karty `1,1,1,0`, nagłówek menu 36 DIP z identycznym przyciskiem Noteix `88 × 36` i hoverem jak w belce, tooltip w palecie okna. Testy Release: 258 z 259 (wyjątek `ReadOnlyFileIsNotModified` na Linux/root). Nie wykonano natywnej weryfikacji Windows/Surface Go 2 150%.

# Aktualizacja Build 261227001 (RC) — 2026-12-25

Przygotowano standardowy build Windows x64 w `artifacts/build-261227001/` (framework-dependent, bez ZIP). Build ID przydzielony przez `tools/allocate_build_id.py` i zapisany w `build-state.json`; wersja w UI `RC · Build 261227001`. Testy Release: 257 z 258 zaliczonych; wyjątek `ReadOnlyFileIsNotModified` na Linux/root. Dokumentacja standardu zaktualizowana do nowego Release.md; główny cel Windows 11 desktop + Surface Go 2 przy 150%, Linux po RTM. Nie wykonano natywnego uruchomienia Windows/Surface Go 2.

# Aktualizacja 0.7.0-rc.24 — 2026-12-25

Przygotowano folderową paczkę Windows x64 framework-dependent `Releases/Noteix-0.7.0-rc.24` (bez ZIP), z EXE i plikami runtime w root. Zmiany: wyszukiwanie w plikach projektu, produktywność edytora, Drag & Drop + Save All, prowadnice wcięć / białe znaki / trim przy zapisie, poziomy podział paneli. Zaktualizowano dokumentację pod 1.0 Windows-only (Linux w przyszłości). Testy Release: 257 z 258 zaliczonych; jeden test Windows `ReadOnlyFileIsNotModified` nie przechodzi na Linuksie uruchomionym jako root. Nie wykonano natywnego uruchomienia Windows ani testów DPI/touch.

# Aktualizacja 0.7.0-rc.23 — 2026-12-05

Przygotowano folderową paczkę Windows x64 framework-dependent `Releases/Noteix-0.7.0-rc.23` (bez ZIP), z EXE i plikami runtime w root, zgodnie ze standardowym układem Structure.md (bez wrapper `App/`). Zmiany: migracja do uniwersalnego standardu projektowego (sześć dokumentów + start prompt), `Project.md` wypełniony, `scripts/` -> `tools/`, odświeżone ikony aplikacji i ikona projektu OpenCode, odświeżone zrzuty w `docs/screenshots`. Skrót `.lnk` zachowany jako konwencja projektowa. Zrzuty weryfikacyjne: `artifacts/ui-proof/rc22` (UI bez zmian), galeria: `docs/screenshots`.

Testy Release: 249 z 250 zaliczonych; jeden test Windows `ReadOnlyFileIsNotModified` nie przechodzi na Linuksie uruchomionym jako root. Publikację sprawdzono pod kątem RID win-x64, runtimeconfig, braku `coreclr.dll`, ikon RT_ICON/RT_GROUP_ICON w EXE (7 rozmiarów 16–256), zawartości i sum SHA-256. Skrót używa ścieżek względnych `Noteix.Desktop.exe`. Nie wykonano natywnego uruchomienia Windows ani testów DPI/touch; w szczególności zaokrąglenie prawego górnego narożnika okna nad czerwonym hoverem zamknięcia, wygląd pełnowysokich przycisków przy maksymalizacji oraz ciągłość ramki DWM nad menu wymagają potwierdzenia na Windowsie.

# Aktualizacja 0.7.0-rc.22 — 2026-11-23

Przygotowano folderową paczkę Windows x64 framework-dependent `Releases/Noteix-0.7.0-rc.22` (bez ZIP), z `App` i relokowalnym `Noteix.lnk`. Zmiany wyglądu: promień dolnych narożników kart 4 DIP (o połowę mniej) równy górnemu; przyciski okna 44 × 36 DIP od krawędzi do krawędzi belki z wyśrodkowanymi glifami; krzyżyk karty 25 × 25 z równymi odstępami 4 DIP i hoverem skalującym glif o 12%; karty bez szczeliny między sobą; menu aplikacji o stałej szerokości 434 DIP. Zrzuty weryfikacyjne: `artifacts/ui-proof/rc22`.

Testy Release: 249 z 250 zaliczonych; jeden test Windows `ReadOnlyFileIsNotModified` nie przechodzi na Linuksie uruchomionym jako root, który ignoruje ten atrybut. Publikację sprawdzono pod kątem RID win-x64, runtimeconfig, braku `coreclr.dll`, ikon RT_ICON/RT_GROUP_ICON w EXE, zawartości i sum SHA-256. Skrót używa ścieżek względnych `App\\Noteix.Desktop.exe`. Nie wykonano natywnego uruchomienia Windows ani testów DPI/touch; w szczególności zaokrąglenie prawego górnego narożnika okna nad czerwonym hoverem zamknięcia, wygląd pełnowysokich przycisków przy maksymalizacji oraz ciągłość ramki DWM nad menu wymagają potwierdzenia na Windowsie. Galeria zrzutów z `Avalonia.Headless` (render Skia) znajduje się w `docs/screenshots/` i `docs/SCREENSHOTS.md`; headless nie komponuje akrylu, więc belka tytułowa jest na nich nieprzezroczystym wariantem palety, a nie akrylem.

# Aktualizacja 0.7.0-rc.21 — 2026-11-23

Przygotowano folderową paczkę Windows x64 framework-dependent `Releases/Noteix-0.7.0-rc.21` (bez ZIP), z `App` i relokowalnym `Noteix.lnk`. Menu aplikacji jest rysowane w warstwie overlay okna (`Popup.ShouldUseOverlayLayer = true`), a nie w osobnym oknie popupu, więc jego lewa krawędź jest lewą krawędzią okna niezależnie od DPI i monitora. Menu nie ma własnej lewej linii — ramkę rysuje okno, więc linia biegnie przez menu bez przerwy. Wysokość menu jest ograniczona do wysokości okna (scroll przy niskim oknie). Zrzuty weryfikacyjne: `artifacts/ui-proof/rc21`.

Testy Release: 245 z 246 zaliczonych; jeden test Windows `ReadOnlyFileIsNotModified` nie przechodzi na Linuksie uruchomionym jako root, który ignoruje ten atrybut. Publikację sprawdzono pod kątem RID win-x64, runtimeconfig, braku `coreclr.dll`, ikon RT_ICON/RT_GROUP_ICON w EXE, zawartości i sum SHA-256. Skrót używa ścieżek względnych `App\Noteix.Desktop.exe`. Nie wykonano natywnego uruchomienia Windows, testów DPI/touch ani sprzętowych bramek odbioru; w szczególności wygląd natywnej ramki DWM nad treścią overlay wymaga potwierdzenia na Windowsie.

# Aktualizacja 0.7.0-rc.20 — 2026-11-20

Przygotowano folderową paczkę Windows x64 framework-dependent `Releases/Noteix-0.7.0-rc.20` (bez ZIP), z `App` i relokowalnym `Noteix.lnk`. Przycisk aplikacji nie ma już stałego kolorowego tła: domyślnie to logo i napis, hover odsłania akcentowy prostokąt, a otwarte menu wypełnia przycisk kolorem karty. Bez zmian: przełącznikowe zamykanie menu, lewa krawędź menu w tonie ramki okna, wklęsłe narożniki kart.

Testy Release: 239 z 240 zaliczonych; jeden test Windows `ReadOnlyFileIsNotModified` nie przechodzi na Linuksie uruchomionym jako root, który ignoruje ten atrybut. Publikację sprawdzono pod kątem RID win-x64, runtimeconfig, braku `coreclr.dll`, ikon RT_ICON/RT_GROUP_ICON w EXE, zawartości i sum SHA-256. Skrót używa ścieżek względnych `App\Noteix.Desktop.exe`. Nie wykonano natywnego uruchomienia Windows, testów DPI/touch ani sprzętowych bramek odbioru.

# Aktualizacja 0.7.0-rc.19 — 2026-11-20

Przygotowano folderową paczkę Windows x64 framework-dependent `Releases/Noteix-0.7.0-rc.19` (bez ZIP), z `App` i relokowalnym `Noteix.lnk`. Przycisk aplikacji działa teraz jako przełącznik: drugie naciśnięcie zamyka menu (blokada 600 ms po zamknięciu ignoruje klik dostarczony przez ten sam gest, który wywołał light dismiss). Menu zachowuje lewą krawędź w tonie ramki okna, wklęsłe dolne narożniki kart i przyklejenie do narożnika okna.

Testy Release: 238 z 239 zaliczonych; jeden test Windows `ReadOnlyFileIsNotModified` nie przechodzi na Linuksie uruchomionym jako root, który ignoruje ten atrybut. Publikację sprawdzono pod kątem RID win-x64, runtimeconfig, braku `coreclr.dll`, ikon RT_ICON/RT_GROUP_ICON w EXE, zawartości i sum SHA-256. Skrót używa ścieżek względnych `App\Noteix.Desktop.exe`. Nie wykonano natywnego uruchomienia Windows, testów DPI/touch ani sprzętowych bramek odbioru.

# Aktualizacja 0.7.0-rc.18 — 2026-11-20

Przygotowano folderową paczkę Windows x64 framework-dependent `Releases/Noteix-0.7.0-rc.18` (bez ZIP), z `App` i relokowalnym `Noteix.lnk`. Menu aplikacji ma lewą krawędź w tonie ramki okna (nowy brush `WindowFrame`, 1 DIP, `BorderThickness=1,0,1,1`), więc nie „wycina” już ramki okna, lecz ją przedłuża; górna krawędź pozostaje otwarta, a lewy dolny róg jest kwadratowy. Zrzuty weryfikacyjne: `artifacts/ui-proof/rc18`.

Testy Release: 236 z 237 zaliczonych; jeden test Windows `ReadOnlyFileIsNotModified` nie przechodzi na Linuksie uruchomionym jako root, który ignoruje ten atrybut. Publikację sprawdzono pod kątem RID win-x64, runtimeconfig, braku `coreclr.dll`, ikon RT_ICON/RT_GROUP_ICON w EXE, zawartości i sum SHA-256. Skrót używa ścieżek względnych `App\Noteix.Desktop.exe`. Nie wykonano natywnego uruchomienia Windows, testów DPI/touch ani sprzętowych bramek odbioru.

# Aktualizacja 0.7.0-rc.17 — 2026-11-20

Przygotowano folderową paczkę Windows x64 framework-dependent `Releases/Noteix-0.7.0-rc.17` (bez ZIP), z `App` i relokowalnym `Noteix.lnk`. Zawiera menu aplikacji z lewą krawędzią ramki (`BorderThickness=1,0,1,1`), która przedłuża delikatną ramkę okna zamiast ją zasłaniać, a także wklęsłe dolne narożniki aktywnej karty i przycisk aplikacji przyklejony do narożnika okna. Zrzuty weryfikacyjne: `artifacts/ui-proof/rc17`.

Testy Release: 236 z 237 zaliczonych; jeden test Windows `ReadOnlyFileIsNotModified` nie przechodzi na Linuksie uruchomionym jako root, który ignoruje ten atrybut. Publikację sprawdzono pod kątem RID win-x64, runtimeconfig, braku `coreclr.dll`, ikon RT_ICON/RT_GROUP_ICON w EXE, zawartości i sum SHA-256. Skrót używa ścieżek względnych `App\Noteix.Desktop.exe`. Nie wykonano natywnego uruchomienia Windows, testów DPI/touch ani sprzętowych bramek odbioru.

# Aktualizacja 0.7.0-rc.16 — 2026-11-20

Przygotowano folderową paczkę Windows x64 framework-dependent `Releases/Noteix-0.7.0-rc.16` (bez ZIP), z `App` i relokowalnym `Noteix.lnk`. Zawiera wklęsłe dolne narożniki aktywnej karty (odwrócony ćwierćłuk 8 DIP, rysowany poza przycinającym ListBoxem, z 1-DIP zakładką pod kartę), przycisk aplikacji przyklejony do narożnika okna (bez marginesu, pełna wysokość belki) oraz menu o kwadratowym lewym dolnym rogu i lewej krawędzi w linii z przyciskiem. Zrzuty weryfikacyjne: `artifacts/ui-proof/rc16`.

Testy Release: 236 z 237 zaliczonych; jeden test Windows `ReadOnlyFileIsNotModified` nie przechodzi na Linuksie uruchomionym jako root, który ignoruje ten atrybut. Publikację sprawdzono pod kątem RID win-x64, runtimeconfig, braku `coreclr.dll`, ikon RT_ICON/RT_GROUP_ICON w EXE, zawartości i sum SHA-256. Skrót używa ścieżek względnych `App\Noteix.Desktop.exe`. Nie wykonano natywnego uruchomienia Windows, testów DPI/touch ani sprzętowych bramek odbioru.

# Aktualizacja 0.7.0-rc.15 — 2026-11-20

Przygotowano folderową paczkę Windows x64 framework-dependent `Releases/Noteix-0.7.0-rc.15` (bez ZIP), z `App` i relokowalnym `Noteix.lnk`. Zawiera zewnętrzne, wypukłe wybrzuszenia dolnych narożników aktywnej karty (rysowane poza przycinającym ListBoxem), menu o lewej krawędzi dokładnie w linii z przyciskiem, styl menu połączony z przyciskiem, zaokrąglony hover, środkowy klik zamykający kartę, zamknięcie aplikacji po ostatniej karcie oraz jawne stosowanie motywu z opcjonalnym restartem okna. Runtimeconfig wymaga `Microsoft.NETCore.App` 10.0.0 x64; runtime nie jest dołączony. Manifest i sumy plików: `artifacts/release-reports/Noteix-0.7.0-rc.15`.

Testy Release: 236 z 237 zaliczonych; jeden test Windows `ReadOnlyFileIsNotModified` nie przechodzi na Linuksie uruchomionym jako root, który ignoruje ten atrybut. Publikację sprawdzono pod kątem RID win-x64, runtimeconfig, braku `coreclr.dll`, ikon RT_ICON/RT_GROUP_ICON w EXE, zawartości i sum SHA-256. Skrót używa ścieżek względnych `App\Noteix.Desktop.exe`. Nie wykonano natywnego uruchomienia Windows, testów DPI/touch ani sprzętowych bramek odbioru.

# Aktualizacja 0.7.0-rc.2 — 2026-11-08

209/209 testów Release (167 Core/integracja + 42 Editor), zero niepowodzeń. Naprawiona ikona EXE; paczka folderowa z App i skrótem. Weryfikacja zasobów ikony, skrótu, sum SHA-256 i runtimeconfig; wymagany .NET Runtime 10 x64. Bieżąca paczka: Releases/Noteix-0.7.0-rc.2. Wyniki poprzednich kandydatów poniżej są historyczne; stare lokalne paczki i wyniki kompilacji usunięto po publikacji rc.2. Nie deklarujemy nowej natywnej próby całego interfejsu ani testów sprzętowych.

# Bieżąca weryfikacja — 0.7.0-rc.1

Data: 2026-11-07. Przygotowano kandydata etapu 7. Release: 209/209 testów (167 Core/integracja + 42 Editor), bez niepowodzeń. Po ostatniej korekcie zasobów palet ponowiono 15/15 testów RC; Debug skompilowano bez ostrzeżeń i błędów. Natywnie uruchomiono EXE z rozpakowanego ZIP i potwierdzono listę fontów/podglądy, kolor rozwinięcia i panel wyszukiwania. Audyt NuGet na ten dzień nie zgłosił podatności. 300 cykli edycji/cofnięcia i 10 checkpointów sesji to krótki test regresji, nie test wielogodzinny.

Raport, zakres i granice: [STAGE7.md](STAGE7.md). Surface Go 2, rzeczywiste DPI/dotyk, MX Master 4, wielogodzinna stabilność i komputer z samym Runtime pozostają do sprawdzenia. [Lista odbioru](RC_CHECKLIST.md).

Poprzednie raporty: [STAGE6.md](STAGE6.md), [STAGE5.md](STAGE5.md), [STAGE4.md](STAGE4.md), [STAGE3.md](STAGE3.md).

Poniżej zachowano szczegółowy raport etapu 2.

# Weryfikacja 0.2.0-dev.1

Data: 2026-11-05. Windows 11, .NET SDK 10.0.403. Build Debug framework-dependent, net10.0.

## Wynik

Kompilacja: 0 błędów, 0 ostrzeżeń.
78 testów: 78 zaliczonych, 0 niezaliczonych, 0 pominiętych.

- Noteix.Core.Tests: 59 przypadków (logika plików i wyszukiwania, ustawienia, karty oraz integracja okna headless).
- Noteix.Editor.Tests: 19 przypadków (bufory, Undo/Redo, rejestr ścieżek i kolorowanie).

## Automatyczne przypadki plików i edycji

- Wszystkie 5 kodowań: polskie znaki, BOM, ponowne kodowanie tych samych bajtów.
- Pusty plik, dwumilionowy pojedynczy wiersz, nieprawidłowy UTF-8/UTF-16, NUL i znak niemożliwy do zapisania w Windows-1250.
- CRLF, LF, CR i mieszane zakończenia; jawna konwersja i cofnięcie konwersji.
- Odczyt/zapis w ścieżce Unicode, zachowanie BOM i mieszanych linii, sprzątanie plików tymczasowych.
- Zewnętrzna zmiana, usunięcie pliku, plik tylko do odczytu i istniejący cel bez zatwierdzonego fingerprintu: zapis nie niszczy danych.
- Undo powraca do czystego stanu, Redo odtwarza zmianę. Migawka zapisu nie oznacza późniejszych zmian jako zapisane.
- Wspólny bufor dla tej samej pełnej ścieżki i aktualizacja rejestru po Zapisz jako.
- Wyszukiwanie z zawijaniem, wielkością liter, całymi słowami Unicode, Regex, grupami i lookbehind. Dosłowny znak dolara w zamianie nie jest traktowany jako grupa Regex.
- Definicje i rzeczywiste wyróżnianie tekstu dla wszystkich 10 formatów w obu paletach; TXT/LOG bez kolorowania.

## Integracja okna (Avalonia.Headless)

- Utworzenie dokumentu na karcie startowej, otwieranie i zapis istniejącego pliku ze spacjami/Unicode przy zachowaniu UTF-16 LE.
- Ponowne otwarcie tego samego pliku wybiera kartę zamiast tworzenia kopii.
- Przełączanie dokumentów zachowuje kursor, zmodyfikowany tekst i historię Undo. Dla kodu włączone numery i składnia.
- Zapisz / Nie zapisuj / Anuluj przy zamykaniu karty. Zapis z dialogu zamknięcia trafia na dysk przed usunięciem karty.
- Zamknięcie dialogu krzyżykiem anuluje zamknięcie aplikacji. Odrzucenie zmian pozwala zamknąć aplikację.
- Konflikt podczas zapisu z dialogu zamknięcia pokazuje błąd, zachowuje kartę i bufor oraz nie nadpisuje zewnętrznej treści.
- Zapis/przywrócenie motywu, czcionki, rozmiaru i zawijania; poprawna wersja w informacjach o aplikacji.
- Regresja skrótów i układu belki przy 21 kartach, w logicznych rozmiarach odpowiadających ekranowi 1280x800 przy 100%, 125%, 150% i 200%.

## Test natywnej aplikacji Windows

Utworzono wyłącznie tymczasowe pliki próbne. Uruchomiono program z argumentem ścieżki HTML ze spacjami i polskimi znakami. Obejrzano kod ze składnią i numerami linii, wpisano komentarz, sprawdzono znacznik zmian na karcie, zapisano przez przycisk Zapisz i odczytano plik z dysku. Potwierdzono nową treść i zachowany BOM UTF-8.

Wyszukano tekst „Zażółć” i sprawdzono zaznaczenie w kodzie, komunikat Znaleziono oraz pozycję kursora. Utworzono nowy dokument przez Ctrl+N, wpisano polski tekst i zapisano przez systemowe okno Zapisz jako. Ponowny odczyt pliku potwierdził dokładną treść. Zamknięto aplikację po zapisaniu dokumentów.

Nie deklarujemy pełnej ręcznej weryfikacji wszystkich okien i kombinacji opcji; powyższe testy są uzupełnione testami automatycznymi.

## Granice bieżącej weryfikacji

- Testy logicznych rozmiarów nie emulują natywnego DPI. Surface Go 2, dotyk i przenoszenie między monitorami wymagają późniejszego sprawdzenia.
- Konflikt sprawdzany jest przy zapisie; nie ma jeszcze aktywnego monitora zmian, sesji i odzyskiwania po awarii.
- Nie wykonano obciążeniowego testu bardzo dużych plików ani wielogodzinnego testu pamięci. Powyżej 20 MB aplikacja prosi o potwierdzenie otwarcia.
- Nie przygotowano instalatora, self-contained ani kompilacji Linux.
- Kolorowanie jest podstawowe; nie obejmuje pełnej semantyki każdego języka. UTF-32 pozostaje nieobsługiwane.
