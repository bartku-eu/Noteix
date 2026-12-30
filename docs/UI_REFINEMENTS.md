# Poprawki interfejsu — 0.2.0-dev.2 (2026-11-06)

Wdrożono listę 12 punktów zgłoszoną przez użytkownika:

1. Usunięto przycisk nowego dokumentu obok Otwórz. Dodawanie karty pozostaje na belce; nowy dokument jest dostępny przez Ctrl+N i kafelek na stronie głównej.
2. Otwórz i Zapisz mają konturowe ikony.
3. Zapisz jako, Cofnij, Ponów, Kopiuj, Wklej, Wytnij i Zamień są na pasku. Poniżej szerokości 1120 DIP opisy znikają; pozostają ikony i tooltipy. Pasek może zawijać się przy skrajnie małej szerokości.
4. Ikony mają wspólne rozmiary, wyśrodkowanie i odstępy od opisów.
5. Kontrolki pozycji, kodowania, linii, języka i zoomu przeniesiono do wspólnej dolnej belki. Komunikaty operacji nadal są dostępne w ukrytym polu Status, nie zajmują drugiego wiersza w edytorze.
6. Menu ma ikonę hamburgera po prawej, obok wyszukiwania. Usunięto z menu powtórzenia akcji przeniesionych na pasek; dodano odstępy, narożniki i wyrównanie popupu do prawej krawędzi przycisku.
7. Belka okna ma 42 zamiast 48 DIP.
8. Zamknięcie i dodawanie kart mają mniejsze obszary hover i wyrównanie w pionie.
9. Nagłówki i tekst pustych list ostatnich plików/folderów są wyśrodkowane.
10. Paski przewijania mają 18 DIP i wyłączone automatyczne chowanie; są dostępne korytarze do klikania stronami i uchwyty.
11. Opcjonalna minimapa jest przełączana w menu i zapamiętywana w ustawieniach. Pokazuje monochromatyczną miniaturę tekstu i obszar widoku; kliknięcie lub przeciągnięcie przenosi widok. Złote znaczniki po prawej oznaczają wyniki wyszukiwania także przy wyłączonej minimapie. Wyniki korzystają z opcji wielkości liter, całych słów i Regex. Limit 10000 dopasowań chroni interfejs przed nadmierną liczbą znaczników. Widok próbuje tekst w zależności od wysokości, nie rysuje wszystkich wierszy ogromnego dokumentu.
12. Wyszukiwanie jest panelem nad edytorem: zaokrąglone rogi, cień, margines od krawędzi, spójne pola i przyciski. Escape zamyka panel.

## Weryfikacja

Build Debug: bez błędów i ostrzeżeń. 81 testów: 81 zaliczonych (62 Core/integracja, 19 Editor). Dodano testy wariantów 640/1280 DIP, liczby i zakresu akcji paska, pojedynczego rodzica dolnych kontrolek, przełączania minimapy i wszystkich dopasowań wyszukiwania.

Obejrzano natywny edytor z plikiem C#, ikonami na pasku, grubszymi paskami przewijania i jedną dolną belką. Po tym sprawdzeniu dopracowano położenie/zakres menu i styl kontrolek dolnej belki; końcowy kod skompilowano i przetestowano ponownie.

Minimapa jest pierwszą wersją, nie pełną kopią VS Code: nie ma miniaturowego kolorowania składni. Nie wykonano pełnego testu dotykowego ani wizualnego wszystkich kombinacji DPI, minimapy i wyszukiwania. Znaczniki pojawiają się po krótkiej przerwie (200 ms) od zmiany zapytania/opcji lub treści.

## 0.2.0-dev.3 — 2026-11-06

- Minimapa jest nakładką z zaokrąglonym tłem acrylic, cieniem i przezroczystością, nie osobną kolumną. Na rendererach bez obsługi acrylic stosowany jest półprzezroczysty kolor zastępczy.
- Edytor zachowuje pełną szerokość niezależnie od minimapy. Znaczniki wyszukiwania mają osobną wąską nakładkę przy wyłączonej minimapie. Panel przesuwa się poniżej wyszukiwarki.
- Margines głównej zawartości śledzi OffScreenMargin okna, chroniąc logo i kontrolki przed obcięciem przy maksymalizacji.
- Szare, neutralne ikony z okrągłymi zakończeniami i łączeniami konturów; złagodzone wybrane geometrie ikon.
- Testy: 81/81. Dodano do testów układu sprawdzenie niezmiennej szerokości edytora po włączeniu minimapy, obecności materiału acrylic i marginesu okna.
- Obejrzano natywną nakładkę i zmaksymalizowane okno z pełnym logo. Nie sprawdzono wszystkich kombinacji DPI i monitorów.

## 0.5.0-dev.1 — korekta źródła przezroczystości

Poprzedni acrylic mógł pokazywać pulpit. Zastąpiono go lokalnym VisualBrush edytora, BlurEffect i przezroczystą warstwą koloru. Minimapa pokazuje rozmyty kod dokładnie z obszaru pod nakładką, zachowuje pozycję poniżej wyszukiwarki i nie zajmuje oddzielnej kolumny. Próba natywna potwierdziła widoczny długi komentarz z kodu pod minimapą bez tapety Windows.

Dodano Ctrl + rolkę do zoomu, szybszą rolkę poziomą z regulacją i cztery dodatkowe palety. Szczegóły testów i zakresu: STAGE5.md.

## 0.6.0-dev.1 — nawigacja, paski i ustawienia

- Wypełnione trójkąty nawigacji po plikach (18 DIP), opisy Alt+←/→ i separator od narzędzi edycji.
- Wyśrodkowane ikony i etykiety górnego paska oraz wspólna wysokość i wyrównanie kontrolek dolnego statusu.
- Zaokrąglony uchwyt w stałym obszarze 18 DIP. Pasek pojawia się podczas przewijania lub przy krawędzi pod myszą, potem zanika bez zmiany szerokości tekstu. Podczas przeciągania pozostaje widoczny.
- SettingsWindow z własnym titlebarem i sekcjami Wygląd / Edytor / Pliki i sesje. Czcionka, zawijanie, numery linii i minimapa są trwałymi preferencjami w ustawieniach; hamburger zachowuje bieżące działania.
- Natywnie obejrzano wszystkie strony ustawień, dolny status, trójkąty i ujawnianie/wygaszanie uchwytu. Testy logicznych rozmiarów ustawień: 340×280, 480×360, 640×400 i 900×700. To nie zastępuje fizycznej próby DPI i dotyku Surface Go 2.

Pełny raport sesji i odzyskiwania: STAGE6.md.

## Uzupełnienie 0.7.0-rc.1

Lista systemowych fontów z podglądem, wspólny zaokrąglony styl pól i rozwinięć oraz wyszukiwanie dopasowane do palety z lokalnym blur kodu. Zakres weryfikacji: [STAGE7.md](STAGE7.md).

## Zwartość belek i spójność okien — 2026-11-19 (po 0.7.0-rc.2, źródła)

Siedem zgłoszeń użytkownika wdrożonych bez zmiany logiki edytora, zapisu, sesji i porównywania.

1. **Belka tytułowa:** logo 27 → 19 DIP, nazwa „Noteix” 15 → 11 px, margines 14 → 12 i odstęp 8 → 7. Kolumna marki 118 → 100 DIP, więc karty zaczynają się bliżej. Wysokość belki (42) i przyciski okna (40 DIP) bez zmian.
2. **Pasek narzędzi:** wszystkie ikony ×0,7 (18 → 13, 18×16 → 13×11, 17 → 12 DIP), separator 22 → 16. Padding pionowy belki 3 → 1,5 (−50%). Przyciski ikonowe dostały klasę `bar` (28 zamiast 40 DIP), narzędzia z etykietą 36 → 28; odstęp ikona–opis 7 → 6. Wysokość belki spadła z ~46 do ~31 DIP.
3. **Dolna belka:** wiersz 34 → 24 DIP (−30%), panel statusu 30 → 21, przyciski 28 → 18. Nowa klasa `status` ustawia jeden rozmiar czcionki (11 px) oraz wyrównanie pionowe i poziome do środka; `ⓘ` i `⚙` mają ten sam korpus co reszta statusu. Wszystkie elementy belki dzielą jedną linię środka (test ≤ 1 px).
4. **Okno porównania:** własna belka zgodna z oknem głównym (`NoteixDialog`: `NoChrome`, `TitleSurface`, logo 16 DIP, tytuł 11 px, krzyżyk zamknięcia). Dotyczy wszystkich okien dialogowych tworzonych przez `CreateDialog`, nie tylko porównania.
5. **Okno porównania — układ:** stałe 620 × 294 DIP, `CanResize = false`, bez `MinWidth`. Nagłówek 16 px SemiBold, etykiety 12 px `MutedInk`, wiersze w siatce z równymi odstępami. Przyciski „Porównaj”, „Anuluj” i oba „Wybierz plik…” mają ikony oraz padding 14×8; przyciski wyboru pliku mają wysokość listy (38 DIP). Treść pozostaje zwykłym napisem (`ContentTemplate` dokłada ikonę), więc istniejące testy i automatyzacja nadal rozpoznają przyciski po tekście.
6. **Krzyżyk zamknięcia panelu:** `tabClose` miał padding 7 przy wysokości 26, więc glif „×” był przycinany od dołu. Padding 0, jawne wyśrodkowanie w obu osiach, rozmiar glifu 16 px, obszar 28 × 26 DIP. Poprawka obejmuje też strzałki ↑/↓ paska porównania i zamknięcie komunikatu o pliku.
7. **Menu kontekstowe:** style `ContextMenu`/`MenuItem`/`Separator` przeniesiono do `FormControls.axaml` (obowiązują w każdym oknie i popupie), a `ThemeCatalog` nadpisuje zasoby `MenuFlyout*` dla obu wariantów jasności — tło `CardSurface`, obramowanie `Hairline`, hover `SoftHover`, tekst `Ink`, chevrony `IconInk`. Menu hamburgera ma ikony przy wszystkich pozycjach, także przy dokumentach w podmenu.

### Weryfikacja

- Build Debug i Release: 0 błędów, 0 ostrzeżeń.
- Testy: 216 przypadków (209 poprzednich + 7 nowych w `CompactUiRevisionTests`). Nowe regresje sprawdzają rozmiary marki, ikon i belek, wspólną linię statusu, nieprzycięty i wyśrodkowany krzyżyk, chrom i stały rozmiar okna porównania, ikony oraz padding przycisków dialogu, a także ikony menu i zgodność zasobów menu z paletą.
- Jedna istniejąca asercja zmieniona świadomie: `StageSixTests.NavigationIconsAndFooterAreCentered` oczekiwała trójkątów ≥ 18 DIP; po zmniejszeniu ikon próg wynosi ≥ 12 DIP (nowy rozmiar 13).
- Render headless (Skia, Linux) potwierdził układ strony startowej, pojedynczego pliku, porównania, okna porównania i menu w palecie klasycznej jasnej oraz „Głębia oceanu” ciemnej. To nie jest natywna próba Windows ani test DPI/dotyku — bramki sprzętowe z [RC_CHECKLIST.md](RC_CHECKLIST.md) pozostają otwarte.
- Znane ograniczenie środowiska: `TextFileTests.ReadOnlyFileIsNotModified` nie przechodzi na Linuksie przy uruchomieniu jako root (atrybut tylko-do-odczytu nie blokuje zapisu roota). Ta sama porażka występowała przed zmianami.

## Korekta wyrównania, kart i przezroczystości — 2026-11-19 (po rc.3, źródła)

Cztery uwagi do wyglądu po pierwszej korekcie interfejsu.

1. **Ikony paska narzędzi w jednej linii.** Przyczyną „fali” było `Stretch` ustawiany tylko na części ikon: geometrie 22 × 22 i 16–18 DIP rysowały się w rozmiarze naturalnym i wystawały poza pole 13 × 13, więc jedne ikony siadały wyżej, a inne niżej. Teraz wszystkie 16 ikon paska ma wspólne pole **12 × 12 DIP**, `Stretch=Uniform` i wyśrodkowanie w obu osiach (wspólny styl `DockPanel#ToolBar Path`). Każda ikona ma identyczne `Bounds` i wspólny środek (test: różnica 0 px). Strzałki historii plików przestały być wyrównane do góry.
2. **Dolna belka.** Tekst i kontrolki przesunięto optycznie o 1 px w górę przez `Padding="14,0,8,2"` belki (pole treści 18 DIP nadal wyśrodkowane w wierszu 24 DIP). Do przycisku ustawień dodano etykietę **„Ustawienia”** obok ikony `⚙`; przycisk jest nadal rozpoznawany po nazwie `SettingsButton`.
3. **Karty jak w Edge.** Pasek narzędzi ma teraz tło `TabSurface`, czyli dokładnie ten sam kolor co aktywna karta, więc nie ma już szwu między kartą a paskiem. Karta ma promień **12,12,0,0**, brak dolnej krawędzi i dwa małe wcięcia (`Path.tabFlare`, promień 7 DIP) w dolnych narożnikach, które tworzą wklęsłe przejście w pasek. `ListBoxItem` nie klipuje już zawartości, żeby wcięcia mogły wystawać poza kartę.
4. **Przezroczystość i rozmycie.** Okno główne, ustawienia i wszystkie dialogi `NoteixDialog` zgłaszają `TransparencyLevelHint="AcrylicBlur,Blur"`. `TitleSurface` ma krycie 90%, a `HomeSurface` 94%, więc pod belką i na stronie startowej delikatnie prześwituje rozmyte tło pulpitu. Jeśli system nie obsługuje przezroczystości (`ActualTransparencyLevel = None`), `ApplyTheme` ponownie nakłada w pełni kryjące kolory — brak ryzyka czarnego lub przygaszonego okna. Edytor, sidebar i karty pozostają kryjące dla czytelności.

### Weryfikacja

- Build Debug i Release: 0 błędów, 0 ostrzeżeń.
- Testy: 220 przypadków (216 z poprzedniej korekty + 4 nowe). Nowe regresje sprawdzają wspólny środek wszystkich ikon paska, etykietę ustawień i optyczne przesunięcie belki, scalenie karty z paskiem (kolor, brak dolnej krawędzi, dwa widoczne wcięcia, brak klipowania) oraz żądanie rozmycia i powrót do kryjących powierzchni.
- Render headless (Skia) potwierdził wygląd w palecie klasycznej jasnej i „Głębia oceanu” ciemnej: ikony w jednej linii, karta z wklęsłymi narożnikami, etykieta „Ustawienia”.
- To nadal nie zastępuje natywnej próby Windows: rzeczywisty efekt acrylic/blur, DPI i dotyk pozostają do sprawdzenia na sprzęcie.

## Dopasowanie do wizualizacji — 2026-11-19 (rc.4)

Wizualizacja użytkownika pokazała bardziej „produktowy” styl: niebieskawe ikony konturowe, kolorowe ikony typów plików, pigułki zaznaczenia w drzewie, akcent na aktywnej karcie i przyciskach głównych oraz luźniejsze odstępy.

- **Ton ikon z palety.** `IconInk` nie jest już sztywnym szaro-niebieskim: w każdej palecie i w obu wariantach jasności jest mieszanką `MutedInk` (45%) i `AccentInk` (55%), więc ikony pozostają spójne z motywem Klasycznym, Grafitem, Głębią oceanu, Śliwkowym zmierzchem i Piaskową.
- **Zaznaczenie.** Nowe zasoby `SelectionSurface` i `AccentSurface` (mieszanka powierzchni karty z akcentem) zasilają zaokrągloną pigułkę zaznaczenia w drzewie projektu; tekst zaznaczonego wiersza przyjmuje kolor akcentu.
- **Ikony plików.** Drzewo projektu zamiast znaków `▱ # {} M C#` rysuje wektorowe ikony 14 DIP z kolorem typu: folder niebieski, HTML pomarańczowy, CSS niebieski, JS/TS żółty, JSON/YAML/konfiguracja turkusowy, Markdown szary, C#/XAML fioletowy, pozostałe slate. Grubość linii 1,5 DIP, zaokrąglone końce i złączenia.
- **Karta i przyciski.** Tytuł aktywnej karty ma kolor akcentu. Nowy styl `Button.primary` (wypełnienie akcentem, tekst w kolorze powierzchni karty) obsługuje „Porównaj” w oknie porównania oraz „Wszystko” w panelu zamiany, jak w wizualizacji.
- **Odstępy.** Pasek narzędzi: padding 8 × 3, przyciski 30 DIP z paddingiem 6; drzewo projektu: wiersze 30 DIP z paddingiem 6 × 3, promieniem 8 i marginesem 1; karty: padding 14. Belka statusu zachowuje 24 DIP i optyczne przesunięcie 1 px.
- **Ikonografia.** `⚙` i `ⓘ` w belce statusu zastąpiono wektorowymi ikonami (suwaki i informacja), więc nie zależą od dostępności glifów w czcionce.

### Weryfikacja

Build Debug i Release bez błędów i ostrzeżeń. 227 testów: 226 przechodzi; jedyna porażka to znany test atrybutu ReadOnly na Linuksie jako root. Nowe regresje sprawdzają ton ikon i zaznaczenia w pięciu paletach oraz obu wariantach jasności, wektorowe ikony typów plików, akcent aktywnej karty i przycisku głównego. Render headless potwierdził wygląd jasny i ciemny. Efekt acrylic/blur, DPI i dotyk nadal wymagają natywnej próby Windows.

## Przycisk aplikacji, acrylic i nowy zestaw ikon — 2026-11-19 (rc.5)

- **Przycisk aplikacji zamiast hamburgera.** Logo z nazwą w belce jest teraz przyciskiem `AppMenuButton`; kliknięcie otwiera to samo menu, które wcześniej obsługiwał hamburger, wysuwające się pod przyciskiem od lewej (`PlacementMode.BottomEdgeAlignedLeft`) — wzorem Office 2007/2013. Przeciąganie okna pozostaje na wolnym obszarze belki. Pasek narzędzi jest krótszy o jedną pozycję.
- **Acrylic/glass.** Okno główne, ustawienia i dialogi mają warstwę `ExperimentalAcrylicBorder` (źródło `Digger`) oraz `TransparencyLevelHint="Transparent,AcrylicBlur"`. Materiał używa koloru strony palety jako tintu (42% w jasnym, 55% w ciemnym) i jest odsłaniany przez belkę (72% krycia) oraz powierzchnię strony (86%). Gdy system nie obsługuje przezroczystości, materiał przechodzi w pełne krycie (`TintOpacity=1, MaterialOpacity=1`), więc okno nie zaciemnia się nad pustym tłem. Belka statusu ma nieprzezroczyste tło `TabSurface`, żeby pozostała czytelna.
- **Belka statusu.** Tekst i przyciski przesunięto optycznie o 2 px w górę (padding belki 14 × 0 × 8 × 4); pole treści 18 DIP nadal wyśrodkowane w wierszu 24 DIP.
- **Ikony.** Trzynaście ikon paska narzędzi przerysowano w bardziej zaokrąglonym języku: narożniki i łączenia jako łuki (`A2,2 0 0 1 …`), zaokrąglone nakładki strzałek, delikatniejsze szpilki wyszukiwania. Ton ikon jest bliższy akcentowi (58% mieszanki w jasnym, 62% w ciemnym).
- **Regresje.** Fallback acrylic (pełne krycie vs 0,42/0,58), obecność przycisku aplikacji i brak „Menu edytora”, nieprzezroczelna belka statusu.

### Weryfikacja

Build Debug i Release bez błędów i ostrzeżeń. 230 testów: 229 przechodzi; jedyna porażka to znany test atrybutu ReadOnly na Linuksie jako root. Render headless nie pokazuje prawdziwego acrylic — w środowisku bez pulpitu materiał rysuje się nad pustym tłem, dlatego ciemniejsze partie okna na zrzutach są artefaktem symulatora, nie wyglądem aplikacji. Efekt na Windows, DPI i dotyk pozostają do potwierdzenia na sprzęcie.

## Przycisk aplikacji, glass na belce i narożniki kart — 2026-11-19 (rc.6)

- **Przycisk aplikacji.** `AppMenuButton` ma teraz wyraźny stan hover, wciśnięcia i otwarcia (`AccentSurface` zamiast subtelnego `SoftHover`). Ponowne kliknięcie zamyka otwarte menu (pole `openMenu` + zdarzenie `Closed` usuwa klasę `open`), jak przycisk Plik w Office. Do menu doszła pozycja **„O aplikacji…”** obok **„Ustawienia…”**; przyciski `ⓘ` i `⚙` zniknęły z belki statusu, która zawiera wyłącznie tekst statusu.
- **Glass tylko na belce okna.** Powierzchnia strony wraca do pełnego krycia (usuwa to efekt z ekranu startowego i pustych obszarów). Belka okna ma krycie 62% i mocniejszy materiał acrylic (tint 52%, warstwa materiału 70%), więc widać rozmycie pulpitu wyłącznie w górnym pasku.
- **Narożniki kart do wewnątrz.** Zamiast wypustek na zewnątrz karty aktywne narożniki dolne są wycinane kolorem belki okna (`Path.tabNotch`, kwadrat 10 DIP z krzywą `Q`, wypełnienie `TitleSurface`), więc karta płynnie „wchodzi” w pasek narzędzi, jak w przeglądarce.

### Weryfikacja

Build Debug i Release bez błędów i ostrzeżeń. 232 testy: 231 przechodzi; jedyna porażka to znany test atrybutu ReadOnly na Linuksie jako root. Nowe regresje: pozycje „Ustawienia…” i „O aplikacji…” w menu i brak przycisków w belce statusu, przełączanie menu przyciskiem aplikacji, nieprzezroczelna powierzchnia strony i wycięcia kart kolorem belki. Efekt acrylic w Windows, DPI i dotyk pozostają do potwierdzenia na sprzęcie.

## Belka, karty i przycisk aplikacji — korekta rc.7 (2026-11-19)

Zrzut rc.6 wykazał, że acrylic wciąż prześwitywał na stronie startowej, belka i karty były zbyt wysokie, a wycięcia kart kierowały się na zewnątrz.

- `ExperimentalAcrylicBorder` przeniesiono z warstwy całego `WindowLayout` do pierwszej belki okna. `HomeSurface` jest w pełni kryjące; glass/blur nie przechodzi już na stronę startową, edytor ani status.
- Belka tytułowa: 42→36 DIP, a skrócona strefa sterowania oknem ma 30 DIP wysokości. Karta: wysokość 36→29 DIP, promień górny 12→7 DIP, mniejsze marginesy. Wycięcia w miejscu styku z paskiem mają 8 DIP i krzywą skierowaną do wewnątrz.
- Przycisk aplikacji: stałe niebieskie tło akcentu, biała wektorowa ikona pióra i biały tekst „Noteix”; rozmiar 88×28 DIP, margines 4 DIP z każdej strony belki. Hover/wciśnięcie przyciemnia niebieski, zamiast usuwać domyślne tło.
- Render headless potwierdził kryjącą stronę, niebieski przycisk i niższe karty. Systemowe acrylic/blur wymaga weryfikacji Windows, ponieważ środowisko headless nie zapewnia tła pulpitu.

## Wykończenie przycisku, kart, Oceanu i stosowania motywu — rc.9

- Przycisk aplikacji: tylko lewy górny narożnik jest zaokrąglony (7 DIP); pozostałe trzy są kwadratowe. Zmniejszono pierwszą kolumnę do 92 DIP, dzięki czemu karta leży bliżej przycisku.
- Aktywna karta nie rysuje już żadnych ścieżek-notch; to usuwa „haczyki”. Górne zewnętrzne rogi mają promień 6 DIP.
- Ciemna Ocean: składnia TextMate przechodzi z Tomorrow Night Blue na Dark+, tło edytora jest `CardSurface`, a tekst `Ink`.
- Motyw/paleta w Ustawieniach są wyborem oczekującym. „Zastosuj motyw” zapisuje i aplikuje; checkbox „Uruchom ponownie okno po zastosowaniu motywu” odtwarza główne okno z tym samym ViewModelem po zapisaniu checkpointu. Otwarte dokumenty i bufory pozostają w pamięci.

## Menu połączone z przyciskiem, zamykanie kart i stosowanie motywu — rc.10

- App menu ma narożnik `0,12,12,12`, przylega do buttona (VerticalOffset 0), jego hover ma zaokrąglenie 7 DIP, a przy otwarciu button przyjmuje tło `CardSurface` i tekst `Ink` jak menu. Prawy padding karty zmniejszony z 10+3 do 8+2 DIP. Karty mają subtelny promień 4 DIP w dolnych narożnikach.
- Środkowy klik na karcie zamyka wskazaną przestrzeń roboczą. Jeśli to ostatnia karta, aplikacja zamyka się przez standardowy guard, więc nadal pyta o zapis/odrzucenie zmian.
- Motyw i paleta są wyborem oczekującym do przycisku „Zastosuj motyw”. Checkbox restartu odtwarza okno z tym samym ViewModelem i buforami.

## Ciągłość menu, dolne rogi kart i zamykanie — rc.11

- Menu aplikacji jest przesunięte 2 DIP w lewo, górna i lewa obwódka są wyłączone, górny lewy promień to zero; otwarty przycisk przejmuje `CardSurface` i `Ink`, dzięki czemu tworzy ciągłą powierzchnię z popupem. Hover menu trafia w `Border#PART_LayoutRoot`, ma promień 7 DIP i `SoftHover`.
- Karty zachowują górne rogi 6 DIP, dolne mają subtelne zewnętrzne zaokrąglenie 4 DIP. Prawy padding i margines przycisku zamykania zmniejszono o ok. 20%.
- Środkowy klik zamyka kartę pod kursorem. Jeśli to ostatnia karta, zamknięcie aplikacji przechodzi przez standardowy prompt i ochronę dokumentów, zamiast dodawać nową stronę startową.
## Wyrównanie lewego brzegu menu — rc.12

Menu aplikacji przesunięto o 2 DIP w prawo (`HorizontalOffset=0` zamiast −2); jego lewa krawędź powinna teraz pokrywać się z lewą krawędzią przycisku Noteix.

## Ostatnia korekta menu i dolnych narożników kart — rc.13

Menu aplikacji przesunięto jeszcze o 1 DIP w lewo (`HorizontalOffset=-1`). Dolne narożniki aktywnej karty rysują teraz zewnętrzne wybrzuszenia (8 DIP, wypełnienie `TabSurface`) zachodzące częściowo na kartę; dzięki temu promień rośnie na zewnątrz zamiast wycinać wnętrze karty.

## Zewnętrzne dolne narożniki kart i wyrównanie menu — rc.14

Zewnętrzne ćwierćokrągłe wybrzuszenia (8 DIP) dolnych narożników aktywnej karty są teraz `Path`-ami umieszczonymi w `TitleBarPanel`, poza przycinającym ScrollViewerem ListBoxa; pozycjonowane w kodzie (`UpdateTabFlares`) i niewidoczne, gdy karta nie jest zaznaczona. Menu aplikacji ma `HorizontalOffset=0`, więc jego lewa krawędź pokrywa się z lewą krawędzią niebieskiego przycisku.

## Wypukłe dolne narożniki i linia menu — rc.15

Aktywna karta ma u dołu dwa wypukłe ćwierćłuki (8 DIP) skierowane na zewnątrz: biała powierzchnia karty rozszerza się w taśmę narzędzi, a tło belki tytułu wchodzi w kąt łuku. Łuki są rysowane w `TitleBarPanel` (poza `ScrollViewer`em listy kart) i zachodzą 1 DIP na kartę, więc nie ma szwy przy 125%/150%. Menu aplikacji startuje dokładnie na lewej krawędzi przycisku; test porównuje pozycje ekranowe obu krawędzi.
## Wklęsłe narożniki kart i menu w narożniku okna — rc.16

Rogi aktywnych kart są teraz wklęsłe, jak w projekcie: ćwierćłuk 8 DIP wycina w belce tytułu mały rożek, a powierzchnia karty spływa w dół i łączy się z paskiem narzędzi; dzięki 1-DIP zakładce pod kartę nie powstaje szwa przy 125%/150%. Przycisk aplikacji jest przyklejony do lewego górnego narożnika okna (brak marginesu, pełna wysokość belki), a rozwijane menu ma kwadratowy lewy dolny róg i startuje dokładnie na krawędzi okna, tworząc z przyciskiem jedną białą powierzchnię.
## Menu jako przedłużenie ramki okna — rc.17

Okno ma delikatną ramkę; popup menu, zaczepiony w lewym górnym narożniku, zasłaniał ją na swojej wysokości. Menu ma teraz 1-DIP ramkę z lewej (oraz z prawej i od dołu), w kolorze `Hairline`, a górna krawędź pozostaje otwarta, żeby łączyło się z przyciskiem. Efekt: linia ramki okna biegnie nieprzerwanie wzdłuż menu, a menu czyta się jako jej przedłużenie, nie jako osobny prostokąt.
## Ramka menu w tonie ramki okna — rc.18

Poprzednia 1-DIP krawędź w kolorze `Hairline` była zbyt jasna, żeby cokolwiek znaczyć na białym tle menu. Menu używa teraz osobnego brusha `WindowFrame` (neutralny szaroniebieski, ciemniejszy od hairline'ów kart), więc lewa krawędź popupu jest widoczna i biegnie w tym samym miejscu co ramka okna. Ramka domyka menu z lewej, z prawej i od dołu; góra pozostaje otwarta, żeby menu i przycisk tworzyły jedną powierzchnię.
## Przycisk aplikacji jako przełącznik menu — rc.19

Kliknięcie przycisku przy otwartym menu zamyka je (jak File w Office). Problem był w kolejności zdarzeń: klik poza menu zamykał popup już w momencie naciśnięcia, a to samo naciśnięcie wywoływało następnie `Click` przycisku i menu wracało. Teraz po zamknięciu menu przez 600 ms kliknięcia przycisku są ignorowane, więc drugie naciśnięcie kończy się zamknięciem, a nie miganiem. Zamknięcie menu przez pozycję menu lub klik w treści nadal działa bez zmian.
## Przycisk aplikacji bez stałego tła — rc.20

W lewym górnym rogu jest teraz tylko logo i napis „Noteix”, na przezroczystym tle belki. Hover nad logo/napisem odsłania dotychczasowy zaokrąglony prostokąt w kolorze akcentu (z białym napisem), a kliknięcie — czyli otwarte menu — wypełnia przycisk kolorem karty, tak że łączy się z menu w jedną powierzchnię. Dzięki temu kolor nie konkuruje z akcentem palety i nie wygląda jak drugi, „zielony” przycisk obok karty.
## Menu w warstwie overlay okna — rc.21

Poprzednie wersje otwierały menu jako `ContextMenu`, czyli osobne okno Win32. Jego pozycja jest liczona w pikselach fizycznych i zaokrąglana, a przy `WindowManagerAddShadowHint` dochodzi margines cienia skalowany z DPI — dlatego przy 125%/150% i na monitorach o różnym DPI lewa krawędź menu raz wypadała piksel w lewo, raz w prawo. Żadna stała korekta offsetu nie mogła tego naprawić, bo błąd zmienia znak razem ze skalą.

Menu jest teraz zwykłym `Popup` z `ShouldUseOverlayLayer = true`, więc Avalonia umieszcza je w `OverlayLayer` wewnątrz okna i pozycjonuje w DIP (bez tworzenia okna). Lewa krawędź menu to po prostu lewa krawędź okna. Menu nie musi już „udawać” ramki: lewa linia została usunięta (`BorderThickness = 0,0,1,1`), a prawdziwa ramka okna przechodzi przez menu jednym ciągiem. Zostają prawa i dolna krawędź karty oraz kwadratowy lewy dolny róg.

Kompromis: overlay nie może wyjść poza okno, więc menu ma `MaxHeight = wysokość okna - 44` i wewnętrzny scroll; przy normalnej wysokości okna menu mieści się w całości. Nie ma też cienia poza oknem — po lewej stronie i tak byłby niepotrzebny, bo menu jest przy krawędzi.
## Promień kart, przyciski okna, krzyżyk karty, sąsiedztwo kart i stała szerokość menu — rc.22

**Narożniki kart.** Dolny wklęsły promień zmniejszono z 8 do 4 DIP, a górny promień karty ustawiono na 4 DIP. Wcześniej karta miała górę 6 i dół 8, więc oba końce różniły się; teraz promień jest wspólny, a geometria flare i marginesy w `UpdateTabFlares` liczą się z tej samej wartości.

**Przyciski sterowania oknem.** Wcześniej były to 44 × 30 DIP z promieniem 6 i 3-DIP odstępem od góry i dołu, więc hover rysował wcięty zaokrąglony kwadrat. Teraz przycisk ma 44 × 36 DIP, `CornerRadius=0`, zaczyna się na y=0 i kończy na prawej krawędzi okna. Hover wypełnia cały segment belki; dla zamknięcia używa czerwonego `CaptionCloseHover` (#F6DCE2 jasny / #5B303A ciemny) i `CaptionClosePressed`. Glif 10 × 10 jest wyśrodkowany w polu 44 × 36 (środek 22, 18), więc przyciski są optycznie w jednej linii.

**Krzyżyk karty.** Przycisk ma teraz 25 × 25 DIP i równe 4-DIP odstępy od góry, dołu i prawej krawędzi karty (wcześniej prawy odstęp wynosił 17 DIP). Tło hover jest przezroczyste; zamiast obróconego kwadratu krzyżyk skaluje się o 12% (`scale(1.12)` wokół środka), a kreska grubieje z 1,3 do 1,5. Efekt działa na każdej karcie, także nieaktywnej.

**Sąsiedztwo kart.** Poziomy margines elementu listy wynosi 0; 3-DIP wcięcie od przycisku aplikacji przeniesiono na `ListBox.Padding="3,0,0,0"`. Dzięki temu druga i kolejne karty stykają się z poprzednimi, a hover nie odsłania paska belki między kartami. Wklęsłe flare aktywnej karty rysują się nad stykającą się kartą, więc połączenie pozostaje ciągłe.

**Stała szerokość menu.** Naturalna szerokość menu to 413 DIP; panel ma teraz `Width=434` (5% więcej). Dodatkowo `PART_LayoutRoot` pozycji ma stały margines 2,1 także bez hover — wcześniej margines pojawiał się dopiero na hover, co zmieniało pomiar i rozszerzało menu po najechaniu na najdłuższą pozycję.

## Styl bez akrylu i menu nachodzące na belkę — build 261227001

Usunięto `ExperimentalAcrylicBorder`, `TransparencyLevelHint` oraz `ThemeCatalog.ApplyAcrylic` z okna głównego i dialogów. Belka, pasek narzędzi i aktywna karta używają `TabSurface`; brak poziomego szwu. Menu główne jest panelem `CardSurface` (lekko wyniesionym) o szerokości 434 DIP, zaczynającym się w (0,0) i nachodzącym na belkę; ma nagłówek z logo/przyciskiem Noteix i szybkimi akcjami (O aplikacji, Ustawienia), sekcje Plik/Widok/Dokumenty/Edytor oraz `CornerRadius 7,0,12,0` (lewy górny jak okno, prawy dolny karty; lewy dolny i prawy górny kwadratowe). Skrótami i zamykaniem nadal zarządza overlay.

## Belka z separatorem, karty z obramowaniem i spójny nagłówek menu — build 261227002

- Pod belką dodano linię `Hairline` (`TitleBarSeparator`, 1 DIP, na dole) rysowaną za kartami; aktywna karta ma `BorderBrush=Hairline`, `BorderThickness=1,1,1,0` (góra i boki, bez dołu), więc nie zlewa się z belką, ale nadal łączy się z paskiem narzędzi. Krzyżyk karty zachowuje równe 4 DIP odstępy od góry, dołu i prawej krawędzi.
- Nagłówek menu ma 36 DIP wysokości i tło `TabSurface`; przycisk Noteix w nagłówku ma `88 × 36`, pozycję `(0, 0)`, to samo logo, czcionkę, zaokrąglenie i hover co przycisk w belce (bez klasy `open`). Lista menu zaczyna się na `y = 36`, a limit wysokości uwzględnia nagłówek.
- Tooltip ma styl z palety aktywnego okna: tło `CardSurface`, tekst `Ink`, obramowanie `Hairline`, padding 8×4, promień 7 i czcionkę 11; zasoby `ToolTip*` są ustawiane w `ThemeCatalog.Apply` dla wszystkich okien.
- Testy Release: 258/259 (wyjątek ReadOnly na Linux/root).

## Wklęsłe dolne narożniki kart i wspólna powierzchnia karty z edytorem — build 261227004

- Aktywna karta ma wklęsłe dolne narożniki (promień 4 DIP, jak górne rogi, tylko do wewnątrz). `LeftTabFlareEdge`/`RightTabFlareEdge` rysują łuk `Hairline` po granicy „wąsów” i łączą pionowe krawędzie karty z separatorem belki.
- `TabActiveSurface` jest wyliczany dynamicznie z aktywnej zawartości: `HomeSurface` dla strony startowej albo rzeczywisty kolor tła aktywnego edytora (z `DocumentPane.EditorSurfaceBrush`). Karta, jej wypełnienie „wąsów” i pasek narzędzi używają tej samej powierzchni, więc karta nie różni się kolorem od wnętrza/edytora.
- Testy Release: 259/260 (wyjątek ReadOnly na Linux/root).

## Spójna powierzchnia motywów — build 261227005

- Usunięto dynamiczny `TabActiveSurface`; belka, aktywne karty, „wąsy”, pasek narzędzi, nagłówek menu, strona startowa i tło edytora używają `TabSurface` z aktywnej palety. Menu i dialogi nadal używają `CardSurface` jako powierzchni wyniesionej.
- `DocumentPane` zawsze ustawia tło i tekst edytora z palety (`ThemeCatalog.EditorSurface` = `TabSurface`, `EditorText` = `Ink`) zamiast tła motywu TextMate; motywy ciemne Plum i Sand używają tokenów `DarkPlus` dla lepszego kontrastu na swoich powierzchniach.
- Nagłówek menu ma ten sam kolor co belka (test porównuje oba tła), a `HomeSurface` jest równe `TabSurface`.
- Testy Release: 259/260 (wyjątek ReadOnly na Linux/root).

## Stałe karty, ramka menu i naprawa komunikatów sesji — build 261227006

- Karty mają stałą szerokość 200 DIP; siatka `Auto,*,Auto` trzyma ikonę, przycinany tytuł (`CharacterEllipsis`, tooltip z pełną nazwą) i przycisk `×` w stałych miejscach. Lista przewija aktywną kartę do widoku i obsługuje kółko myszy przy przepełnieniu.
- Menu: wewnętrzny `Border` przycina treść i tło `CardSurface`, a osobny `Border.appMenuFrame` nad nim rysuje `WindowFrame` na prawej i dolnej krawędzi oraz w prawym dolnym łuku. Nagłówek używa stylu `Grid.appMenuHeader` z dynamicznym `TabSurface`.
- Sesje: `SessionStore.Read` weryfikuje SHA-256 surowego `Data` (z fallbackiem dla starszego zapisu), więc dodanie opcjonalnych pól nie unieważnia starych kopii. Trwale nieczytelne pliki są przenoszone do `archive/unreadable` po pierwszym zgłoszeniu, dzięki czemu baner nie wraca przy każdym otwarciu.
- Testy Release: 262/263 (wyjątek ReadOnly na Linux/root).

## Jednolita powierzchnia menu — build 261227007

Menu nie ma żadnej przezroczystości: wcześniejsze wrażenie wynikało z dwóch różnych tokenów — nagłówek używał `TabSurface`, a ciało menu `CardSurface`. Teraz `Border.appMenuPanel`, `ContextMenu.appMenuFlyout` i nagłówek `Grid.appMenuHeader` używają tego samego `TabSurface`, więc cały panel jest jednym kolorem, a oddziela go tylko ramka `Border.appMenuFrame`.
- Testy Release: 262/263 (wyjątek ReadOnly na Linux/root).

## Wyeksponowane sekcje menu — build 261227009

- Nagłówek sekcji to teraz kompaktowy pasek `SelectionSurface` (24 DIP, promień 6 DIP, margines 8 DIP) z akcentowym znacznikiem 2 × 10 DIP (`AccentInk`) i tekstem uppercase 10 px SemiBold z `LetterSpacing=0.7`.
- Między grupami dodano subtelny separator `Hairline` (1 DIP, margines 12 DIP). Pozycje menu zachowują dotychczasowe ikony, hover `SoftHover` i jednolitą powierzchnię `TabSurface`.
- Testy Release: 262/263 (wyjątek ReadOnly na Linux/root).

## Alternatywne sekcje menu, obłe ikony i tryby paska narzędzi — build 261227010

- Nagłówki sekcji menu: 9 px SemiBold, uppercase z `LetterSpacing=0.6`, kolor `MutedInk`, od tekstu do prawej linia `Hairline` 1 px z odstępem 8 DIP; bez pasków tła i znaczników akcentu.
- Wszystkie ikony wektorowe (pasek narzędzi, menu, karta, strona startowa, drzewo projektu, dialogi, kontrolki okna) przerysowano na bardziej obłe: zaokrąglone narożniki, łuki, miękkie strzałki i zakrzywione krzyżyki, linia 1,5–1,6 DIP z round caps/joins.
- Ustawienia → Wygląd → „Ikony nad edytorem”: tryb domyślny (ikona i tekst, na małym oknie tylko ikona; klasa `compact`) albo „Zawsze tylko ikony” (`ToolbarIconsOnly`, klasa `icons-only`).
- Testy Release: 263/264 (wyjątek ReadOnly na Linux/root).

## Nowa belka, kwadratowe karty i projekty — build 261228001

- Belka 48 DIP: logo, akcje plikowe, cofnij/ponów, wyszukiwarka jako ikona po prawej rozwijająca panel wyszukiwania po prawej (`Ctrl+K`), kontrolki okna.
- Karty kwadratowe 200 × 40 DIP, stykające się krawędziami, bez pustych marginesów; aktywna karta z 3 DIP podkreślenia `AccentInk`; pasek kart nad edytorem z ikonami podziału i porównywania.
- Model folder=projekt: `OpenTabs`/`ActiveTab` w projekcie, `LooseWorkspaces` dla plików bez projektu, przełącznik projektów w sidebarze, otwieranie plików spoza projektu i nowych kart w projekcie; pojedynczy plik bez sidebara.
- Testy Release: 267/268 (wyjątek ReadOnly na Linux/root).

## Ramka karty, `+` przy kartach, ikony belki i podział — build 261229001

- Karty: `ListBoxItem` nie ma już poziomego paddingu; `Padding="10,0,3,0"` jest w wewnętrznym `Border` karty razem z prawą ramką `Hairline`. Tło zaznaczenia, podkreślenie `AccentInk` i ramka kończą się na tej samej krawędzi 200 DIP.
- Pasek kart: `TabHeaderPanel` układa listę kart i przycisk `+`; przy małej liczbie kart `+` stoi bezpośrednio za ostatnią kartą, a przy przepełnieniu za widocznym obszarem listy, która nadal przewija się poziomo.
- Belka: „Zapisz jako” ma dyskietkę o identycznej geometrii i rozmiarze jak „Zapisz” oraz mały akcentowy znacznik w prawym dolnym rogu; Cofnij/Ponów to klasyczne chevrony `<` i `>`.
- Podział: ikony podziału pionowego i poziomego to zaokrąglone ramki z wyraźną linią podziału; większe odstępy, separator przed porównywaniem i aktywny stan `split-active` (`SelectionSurface` + `AccentInk`).
- Testy Release: 269/270 (42/42 Editor, 227/228 Core; wyjątek ReadOnly na Linux/root).

## Wyrównanie ikon belek i paska kart — build 261229002

- Główna belka 48 DIP: wszystkie ikony akcji mają pole 20 × 20 DIP i wspólny środek (14 DIP marginesu góra/dół); logo 22 DIP i kontrolki okna pozostają na tej samej linii środkowej. „Zapisz jako” ma dyskietkę 20 DIP jak „Zapisz” i znacznik akcentu w całości wewnątrz pola.
- Pasek kart 40 DIP: nowy styl `Button.chrome.tabbar` (32 × 32 DIP, padding 6) i ikony 16 × 16 DIP dla `+`, podziału, porównywania i pliku na karcie — 12 DIP marginesu góra/dół. Szablony kart są wyrównane do góry pełnej wysokości 40 DIP, a krzyżyk jest wyśrodkowany bez ujemnego marginesu.
- Testy Release: 270/271 (42/42 Editor, 228/229 Core; wyjątek ReadOnly na Linux/root).

## Spójny rozmiar ikon 14 DIP — build 261229003

- Wszystkie funkcjonalne ikony belek i kart używają jednego pola 14 × 14 DIP: akcje w głównej belce (folder, zapis, zapisz jako, zapisz wszystkie, cofnij/ponów), lupa, kontrolki okna 48 DIP oraz `+`, podział, porównywanie i plik na karcie w pasku 40 DIP.
- Kontrolki okna powiększono delikatnie z 12 do 14 DIP, a lewe ikony i lupę zmniejszono z 20 do 14 DIP. Margines ikon w belce 48 DIP wynosi 17 DIP góra/dół, a w pasku kart 40 DIP — 13 DIP góra/dół.
- Pasek porównywania ma wektorowe strzałki poprzedniej/następnej różnicy i krzyżyk 14 DIP; ikony menu i dialogów również mają 14 DIP.
- Testy Release: 270/271 (42/42 Editor, 228/229 Core; wyjątek ReadOnly na Linux/root).

## Logo bez nazwy, Cofnij/Ponów na początku akcji — build 261229004

- Przycisk menu w belce to teraz kwadratowe logo 22 DIP w polu 44 × 40 DIP; nazwa „Noteix” jest dostępna w tooltipie i nazwie dostępności. Ikony akcji zaczynają się ok. 60 DIP od lewej krawędzi zamiast ok. 124 DIP.
- Kolejność sekcji akcji: **Cofnij, Ponów**, separator, **Otwórz folder, Zapisz, Zapisz jako, Zapisz wszystkie**. Nagłówek menu powtarza logo-only button z tym samym tooltipem.
- Testy Release: 271/272 (42/42 Editor, 229/230 Core; wyjątek ReadOnly na Linux/root).

## Logo → hamburger / wstecz — build 261229006

- Zamknięta belka: logo Noteix po najechaniu kursorem zmienia się w hamburgera (3 linie) na akcentowym tle przycisku; po zjechaniu wraca logo.
- Otwarte menu: przycisk logo w nagłówku menu po najechaniu pokazuje strzałkę wstecz (kliknięcie zamyka menu); po zjechaniu wraca logo.
- Obie ikony hover mają kolor `CardSurface`, zapewniając kontrast na `AppMenuHover` w jasnym i ciemnym motywie.
- Testy Release: 272/273 (42/42 Editor, 230/231 Core; wyjątek ReadOnly na Linux/root).

## Hover logo bez tła i X „Zamknij menu” — build 261229009

- Zamknięta belka: hover logo pokazuje wyłącznie niebieski hamburger (`AccentInk`) na przezroczystym tle; brak akcentowego wypełnienia, obramowania i efektu pressed.
- Otwarte menu: w nagłówku jest przycisk `X` + „Zamknij menu” (jeden `Button`, więc X i napis są klikalne); tło pozostaje przezroczyste również na hover, a jedynym efektem jest lekki cień (`DropShadowEffect`) na ikonie i tekście.
- Testy Release: 272/273 (42/42 Editor, 230/231 Core; wyjątek ReadOnly na Linux/root).

## Wyrównanie hamburgera — build 261229010

- Hamburger (hover logo) używa pola 18 × 14 DIP zamiast 18 × 18 DIP; dzięki temu geometria jest wyśrodkowana w belce i marginesy góra/dół wynoszą po 16 DIP (wcześniej 14/18).
- Testy Release: 272/273 (42/42 Editor, 230/231 Core; wyjątek ReadOnly na Linux/root).

## Standard kart 180 × 36 i przewijanie paska — build 261229012

- Ujednolicono karty Noteix do 180 × 36 DIP: styl `ListBox.tabStrip ListBoxItem`, szablony `Border` w obu listach oraz wiersz paska kart mają 36 DIP wysokości.
- Na końcu paska kart (przed akcjami podziału/porównywania) dodano przyciski `ScrollTabsLeftButton` i `ScrollTabsRightButton`: widoczne tylko przy overflow, przewijają o 180 DIP, nieaktywne na krańcach zakresu, z tooltipami i nazwami dostępności.
- Przewijanie rolek obsługuje obie listy (`WorkspaceList` i `FolderTabsList`) wraz z poziomym `Delta.X`; dodano poziomy gest touch/pen i zachowanie aktywnej karty w widoku po wyborze, dodaniu, zamknięciu i zmianie rozmiaru okna.
- Nowe testy `TabStripScrollTests` oraz aktualizacja istniejących testów wymiarów i marginesów. Testy Release: 279/280 (42/42 Editor, 237/238 Core; wyjątek ReadOnly na Linux/root).

## Odstępy i separator gutteru — build 261229013

- `LineNumberMargin` otrzymuje `Margin="0,0,10,0"`, dzięki czemu między numerem linii a kodem jest 10 DIP oddechu; `TextEditor.Padding` zwiększono z `14,10` na `18,10`.
- Ukryto domyślny pionowy separator `Avalonia.Controls.Shapes.Line` z lewego marginesu AvaloniaEdit (grubość 0, przezroczysty stroke, brak marginesu); wygląd jasny i ciemny sprawdzony na zrzutach.
- Dodano test `DocumentGutterTests` weryfikujący odstęp, padding i brak widocznego separatora.
- Testy Release: 280/281 (42/42 Editor, 238/239 Core; wyjątek ReadOnly na Linux/root).

## Gutter — większy odstęp od kodu, mniejszy lewy margines — build 261229014

- `LineNumberMargin.Margin` zmieniony z `0,0,10,0` na `0,0,14,0`; `TextEditor.Padding` z `18,10` na `15,10`.
- Efekt: lewy margines numerów mniejszy o 3 DIP, odstęp numer→kod większy o 4 DIP; separator pozostaje ukryty.
- Testy Release: 280/281 (42/42 Editor, 238/239 Core; wyjątek ReadOnly na Linux/root).

## Wyrównanie logo / hamburger / X — build 261229015

- Sprawdzono układ logo: przycisk 44 × 40 DIP, logo 22 DIP i hamburger 18 × 14 DIP mają wspólny środek (28 × 24 DIP); hamburger ma równe marginesy góra/dół.
- Przycisk X „Zamknij menu” w nagłówku menu dostał lewy padding 15 DIP (wcześniej 8 DIP), więc ikona X ma ten sam środek co logo i hamburger.
- Testy Release: 280/281 (42/42 Editor, 238/239 Core; wyjątek ReadOnly na Linux/root).

## X „Zamknij menu” odporny na 150% — build 261229016

- Usunięto zależność pozycji X od paddingu 15 DIP; przycisk zamykania używa teraz tej samej geometrii co przycisk logo: kolumna 44 DIP i wyśrodkowany slot ikony 22 × 22 DIP.
- X 14 DIP jest wyśrodkowany w slocie 22 × 22 DIP, wspólnym z logo 22 DIP i hamburgerem 18 × 14 DIP; przy 150% wszystkie trzy elementy mają ten sam środek.
- Testy Release: 280/281 (42/42 Editor, 238/239 Core; wyjątek ReadOnly na Linux/root).

## Spójna wyszukiwarka w belce — build 261229017

- Globalny styl `TextBox` rysował wewnętrzną niebieską ramkę na `PART_BorderElement`; dla `TopSearchBox` nadpisano tło i obramowanie wewnętrzne we wszystkich stanach (`normal`, `pointerover`, `focus-within`), zostawiając tylko pigułkę `TopSearchPanel`.
- Pole ma `FontSize=12`, `VerticalContentAlignment=Center`, a krzyżyk zamykania widoczny `StrokeThickness=1.5`; dodano test `TopSearchFieldUsesThePillAsItsOnlyFrame` oraz zrzut `docs/screenshots/15-top-search.png`.
- Testy Release: 281/282 (42/42 Editor, 239/240 Core; wyjątek ReadOnly na Linux/root).

## Ukrywanie zewnętrznej lupy podczas wyszukiwania — build 261229018

- `ShowTopSearch()` ustawia `TopSearchPanel.IsVisible=true` i `TopSearchButton.IsVisible=false`; `HideTopSearch()` (Escape, krzyżyk) przywraca ikonę.
- Testy `TopSearch*` sprawdzają ukrycie/odtworzenie przycisku dla kliknięcia i `Ctrl+K`.
- Testy Release: 281/282 (42/42 Editor, 239/240 Core; wyjątek ReadOnly na Linux/root).

## Węższa wyszukiwarka w belce — build 261229019

- `TopSearchPanel.Width` zmienione z 340 na 300 DIP; przy 12 px i tej samej zawartości (lupa + pole + X) nie ma już nadmiarowego pustego miejsca.
- Testy Release: 281/282 (42/42 Editor, 239/240 Core; wyjątek ReadOnly na Linux/root).

## Belka 36 DIP, nowa karta = Home, nowy Home i sidebar — build 261230001

- **Belka:** wiersz 36 DIP, przyciski topbar 32 DIP, kontrolki okna 44 × 36 DIP, app menu 44 × 32 DIP, nagłówek menu 36 DIP, search pill 30 DIP; wszystkie marginesy i testy układu zaktualizowane.
- **Nowa karta:** domyślnie Home; opcja `NewTabOpensBlankDocument` w `AppSettings` i Ustawieniach.
- **Strona główna:** logo 44 DIP + nazwa po lewej, bez podtytułu, „Ustawienia strony głównej” po prawej (otwiera Ustawienia → Strona główna), kafle 202 × 138, sekcja ULUBIONE, ostatnie pliki/foldery; `ShowRecentFilesOnHome`, `ShowRecentFoldersOnHome`, `ShowFavoritesOnHome`.
- **Ulubione:** `FavoriteFiles`/`FavoriteFolders` w `AppSettings`, dodawanie/usuwanie z drzewa i ostatnich, gwiazdki na stronie głównej, aktualizacja przy zmianie nazwy pliku.
- **Sidebar:** brak ikony folderu w przełączniku, mniejszy chevron i odstęp do ikony pliku, font 11, wiersze 26 DIP, ikony odśwież/plus 12 DIP.
- **Testy:** nowe `HomeScreenTests`; pełny zestaw 286/287 (42/42 Editor, 244/245 Core; wyjątek ReadOnly na Linux/root).

## 8 poprawek UI: belka, sidebar, zamykanie i kafle — build 261230002

- **Oś optyczna belki:** `NormalizeTitleBarGlyphs()` centruje rzeczywiste `Data.Bounds`/`RenderedGeometry` wewnątrz każdego pola `Path` (z uwzględnieniem `Stretch=Uniform` i zaokrągleń layoutu); wszystkie ikony belki mają wspólną linię środka i równe marginesy góra/dół. Cofnij/Ponów mają 11,2 DIP zamiast 14 DIP, a separator za nimi zniknął.
- **Akcje zależne od kontekstu:** `HomeActions` (`TopHomeNewButton`, `TopHomeOpenFolderButton`, `TopHomeOpenFileButton`) są widoczne gdy `SelectedWorkspace.IsHome`, a `EditorActions` (Cofnij, Ponów, Otwórz folder, Zapisz, Zapisz jako, Zapisz wszystkie) gdy dokument lub folder jest aktywny. Ikona `Otwórz plik` to dokument ze strzałką, różna od dyskietki Zapisu.
- **Chevron drzewa:** kontener chevronu ma `Margin="7,0,2,0"`; na zrzucie odstęp od krawędzi sidebaru do glifu `>` wynosi ok. 10 px, a od `>` do ikony folderu/pliku ok. 9 px.
- **Menu `+` projektu:** `BuildProjectAddMenu()` zwraca `ContextMenu` z pozycjami `Nowy plik…` i `Nowy folder…`; celem jest zaznaczony folder, folder zaznaczonego pliku lub katalog główny projektu.
- **Dialog nazwy:** `AskNameAsync()` buduje ciało 420 × 112 DIP z polem 34 DIP, odstępem 14 DIP i przyciskami `OK` (`primary`) / `Anuluj` 34 DIP wyrównanymi do prawej; etykiety są wyśrodkowane w obu osiach.
- **Zamykanie i projekty:** `CloseWorkspaceAsync()` zamyka aplikację tylko dla karty Home; zamknięcie ostatniego dokumentu w trybie bez projektu usuwa przestrzeń i tworzy nową stronę główną. `CloseProjectAsync()` przechodzi przez ochronę buforów i wybiera istniejącą/nową stronę główną. Zamknięcie ostatniego pliku w folderze (`CloseFolderBufferAsync`) pozostawia sidebar.
- **Krawędź sidebar/pasek kart:** usunięto kolumnę `Auto` z `GridSplitter`; `SidebarSplitter` (`Width=6`, `Margin="0,0,-3,0"`, `HorizontalAlignment=Right`, `ResizeBehavior=CurrentAndNext`) leży na krawędzi sidebaru, więc lewa krawędź paska kart jest równa prawej krawędzi sidebaru, a przeciąganie nadal działa.
- **Kafle Home:** zamiast `WrapPanel` ze stałą szerokością 202 DIP jest `Grid ColumnDefinitions="*,*,*" ColumnSpacing="12"`; kafle mają 64 DIP wysokości, padding `16,0`, promień 10 DIP i poziomy układ ikona 22 DIP + jedna linia tekstu 14 DIP (`NoWrap`, ellipsis).
- **Testy:** zaktualizowano testy kafli, ikon belki i zamykania; dodano testy kontekstowych akcji, zamykania dokumentu/Home, menu `+`, kompaktowego dialogu, zamykania projektu i styku sidebar/pasek kart. Testy Release: 291/292 (42/42 Editor, 249/250 Core; wyjątek ReadOnly na Linux/root). Zrzuty: dodano `docs/screenshots/18-new-folder-dialog.png` i odświeżono pozostałe.

## Sidebar, chevrony i menu — build 261230003

- **Nagłówek sidebaru:** `RowDefinitions="54,*,Auto"` → `"38,*,Auto"`; przycisk przełącznika projektu zaczyna się ok. 10 DIP pod górną krawędzią sidebaru (wcześniej 18 DIP), a drzewo startuje na y=74 zamiast y=90.
- **Chevrony drzewa:** Fluent ustawiał `Path.Fill=White`; `StyleProjectTreeChevrons()` ustawia teraz `Foreground` i `Fill` na `WindowFrame` z aktywnego słownika motywu (jasny `#B9C3D2`, ciemny `#46586F`), dzięki czemu chevrony mają ton obramowań/separatorów i reagują na zmianę motywu.
- **Ikony menu:** `BuildProjectMenu()` używa `MenuIcon` dla projektów, `Zamknij projekt`, `Bez projektu` i `Otwórz folder…`; `BuildProjectAddMenu()` dla `Nowy plik…` / `Nowy folder…`; menu kontekstowe drzewa ma ikony dla wszystkich akcji. Aktywny projekt w menu jest `SemiBold`.
- **Wieloprojektowość:** `OpenFolderAsync()` dodaje kolejny projekt, gdy aktywny nie jest stroną główną; `BuildProjectMenu()` listuje wszystkie projekty i przełącza `SelectedWorkspace`; `Bez projektu` wybiera ostatnią luźną kartę lub tworzy stronę główną.
- **Hover menu:** w `FormControls.axaml` dodano `Margin=2,1`, `CornerRadius=7` dla `MenuItem` i `Border#PART_LayoutRoot` oraz tła hover/selected/pressed (`SoftHover`, `SelectionSurface`), więc zaokrąglony panel menu ma również zaokrąglone podświetlenie pozycji.
- **Testy:** nowe testy wieloprojektowego menu i ikon, ciemnego koloru chevronów, kompaktowego nagłówka oraz zaokrąglonego hoveru menu. Testy Release: 293/294 (42/42 Editor, 251/252 Core; wyjątek ReadOnly na Linux/root).

## Hover projektu, minimapa i narożnik pasków przewijania — build 261230004

- **Przycisk projektu:** `Height=30`, `MinHeight=30`, `Padding=6,0`, `HorizontalAlignment=Stretch`, `VerticalAlignment=Center`; `ProjectHeader` ma `Margin="6,0,8,0"`, więc tekst nadal zaczyna się 12 DIP od lewej, a zaokrąglony hover zajmuje pełną szerokość kolumny (ok. 146 DIP przy sidebarze 220 DIP) i ma wysokość 30 DIP, równą przyciskom odśwież/plus. Wcześniej przycisk miał naturalną wysokość ~17 DIP i szerokość tylko treści.
- **Minimapa:** `MinimapButton` w `StatusPanel` (kolumna 5, po `ZoomButton`) wywołuje `ToggleMinimapFromStatus` → `ToggleMinimap()`; `SetMinimap()` ustawia klasę `active`, tooltip i `AutomationProperties.Name` (`Ukryj minimapę` / `Pokaż minimapę`). Ikona ma domyślnie `MutedInk`, a przy włączonej minimapie `AccentInk`; zmiana trafia do `settings.Minimap`, obu paneli i checkboxa `MinimapChoice`.
- **Narożnik scrollbarów:** `PART_ScrollBarsSeparator` to domyślny panel Fluent o tle `#1F1F1F` w przecięciu poziomego i pionowego scrollbara (18 × 18 DIP). Globalny styl `Scrollbars.axaml` i `StyleScrollCorner()` w `DocumentPane` ustawiają tło na przezroczyste; na zrzucie z szerokim i długim plikiem narożnik ma kolor edytora.
- **Testy:** nowe `StatusBarMinimapButtonTogglesBothPanesAndPersists`, `ScrollBarCornerSeparatorIsTransparent` i asercje rozmiaru hoveru przełącznika projektu. Testy Release: 295/296 (42/42 Editor, 253/254 Core; wyjątek ReadOnly na Linux/root).

## Dopracowanie hoveru projektu i pozycji ikony minimapy — build 261230005

- **Hover projektu:** `Button.projectSwitch` ma `CornerRadius=5`, `Padding=8,0`, `HorizontalAlignment=Stretch`, `HorizontalContentAlignment=Stretch`; `ProjectHeader` ma `Margin="4,0,8,0"`. Zawartość używa `Grid ColumnDefinitions="*,Auto"` (tytuł + chevron 9 DIP, `ColumnSpacing=4`), więc długie nazwy są przycinane z `CharacterEllipsis`, a chevron nie wychodzi poza przycisk. Lewy i prawy wewnętrzny margines hoveru wynoszą 8 DIP (pomiar pikseli: 8/8), pionowo ok. 4/3 DIP (optycznie równe); wcześniej prawy margines wynosił 0 z powodu przycięcia tekstu.
- **Ikona minimapy:** `MinimapButton` ma `Width=24`, `MinWidth=24`; `StatusPanel` po odłączeniu zachowuje tylko lewy padding (10 DIP), a pasek statusu w `MainWindow` ma `Padding="14,0,4,0"`. Ikona 13 DIP kończy się ok. 9–10 DIP od prawej i ok. 6 DIP od dolnej krawędzi okna (wcześniej ~25 DIP od prawej i ~8 DIP od dołu), leżąc nieco poniżej środka wiersza statusu.
- **Testy:** zaktualizowano asercje paddingu paska statusu i dodano `LongProjectNameEllipsizesWithChevronAndEvenHoverMargins` oraz sprawdzenia odległości ikony od prawej/dolnej krawędzi. Testy Release: 296/297 (42/42 Editor, 254/255 Core; wyjątek ReadOnly na Linux/root).

## Hover tylko nazwy projektu, chevron na hover i stabilny pasek statusu — build 261230006

- **Hover:** `Button.projectSwitch` ma przezroczyste tło w stanie normal/pointerover/pressed; podświetlenie `SoftHover` przeniesiono na `Border.projectNamePill` (`CornerRadius=3`, `Padding=4,2`). Etykieta „PROJEKT” ma `Margin="4,0,0,0"` i nie jest objęta tłem. Lewy/prawy odstęp wewnątrz pillu jest równy 4 DIP.
- **Chevron:** `Path.projectChevron` ma domyślnie `Opacity=0`, a `Button.projectSwitch:pointerover` / `:focus-visible` ustawiają `Opacity=1`. Miejsce pozostaje zarezerwowane, więc szerokość kolumny i przycinanie nazwy nie skaczą przy najechaniu.
- **Pasek statusu:** `MainWindow` przywraca `Padding="14,0,4,4"` (góra/dół jak przed dodaniem ikony), a `DetachStatus()` ustawia `StatusPanel.Padding` na `10,0,24,0`; 24 DIP po prawej rezerwuje slot na `MinimapButton`. Przycisk minimapy jest teraz dzieckiem `WindowLayout` w `Grid.Row=3`, `HorizontalAlignment=Right`, `Margin="0,0,4,0"`, `IsVisible` związany z `HasDocument`; stan aktywny/tooltip aktualizuje `MainWindow.UpdateMinimapButton()`.
- **Testy:** zaktualizowano testy hoveru (pill, chevron opacity, tło prezentera, równe marginesy) oraz paska statusu (stary padding, rezerwacja 24 DIP, pozycja ikony). Testy Release: 296/297 (42/42 Editor, 254/255 Core; wyjątek ReadOnly na Linux/root).

## Hover projektu bez tła, pełnoszerokościowe wiersze drzewa i niżej ikona minimapy — build 261230007

- **Projekt:** `Border.projectNamePill` ma zawsze przezroczyste tło (`CornerRadius=0`); `TextBlock.projectName` ma domyślnie `FontWeight=Normal`, a `Button.projectSwitch:pointerover` / `:focus-visible` ustawiają `FontWeight=Bold`. Chevron nadal ma `Opacity=0` i pojawia się na hover/fokusie.
- **Drzewo:** styl `TreeViewItem` ma `CornerRadius=0` i `Margin=0` (zachowane `MinHeight=26`, `Padding=5,2`); `Border#PART_LayoutRoot` rysuje hover i zaznaczenie jako prostokątny pasek na całą szerokość sidebaru.
- **Pasek statusu:** przywrócono pozycje wszystkich danych; jedynie `MinimapButton` przesunięto niżej przez `VerticalAlignment=Bottom` i `Margin="0,0,4,2"` (koniec ok. 4–5 DIP od dolnej krawędzi, środek ikony ok. 2,5 DIP poniżej środka `ZoomButton`).
- **Testy:** sprawdzenia braku tła hoveru, zmiany wagi `Normal → Bold`, chevronu, kwadratowego wiersza drzewa oraz niższej pozycji ikony minimapy. Testy Release: 296/297 (42/42 Editor, 254/255 Core; wyjątek ReadOnly na Linux/root).

## Dialog O aplikacji i wyrównanie ikony minimapy — build 261230008

- **O aplikacji:** przeprojektowano ciało dialogu (`420 × 370` DIP + pasek tytułu) z logo 64 DIP, nazwą „Noteix”, wersją, opisem oraz trzema wierszami informacyjnymi: `Developer` → `BARTKU.EU` (SemiBold), `Strona internetowa` → link `bartku.eu` (`Tag=https://bartku.eu`), `GitHub` → link `github.bartku.eu` (`Tag=https://github.bartku.eu`). Linki są akcentowymi przyciskami bez tła z tooltipem „Otwórz …”; usunięto „Repozytorium na GitHub”.
- **Braki social mediów:** wcześniej nie było linków/ikon innych social mediów, więc nie dodano żadnych aktywnych ani fałszywych wpisów; w dialogu występuje wyłącznie marka BARTKU.EU.
- **Minimapa:** `Path` w `MinimapButton` ma `Width=11`, `Height=11`, `StrokeThickness=1.25` (13 → 11 DIP = ok. −15%); przycisk ma `VerticalAlignment=Center` i `Margin="0,0,4,2"`, dzięki czemu jego środek pokrywa się ze środkiem `ZoomButton` i tekstu statusu (różnica < 0,6 DIP).
- **Testy:** `AboutDialogShowsBuildVersion` sprawdza dane developera, linki i brak starej nazwy; `StatusBarMinimapButtonTogglesBothPanesAndPersists` sprawdza rozmiar 11 DIP i wyrównanie do linii tekstu. Testy Release: 296/297 (42/42 Editor, 254/255 Core; wyjątek ReadOnly na Linux/root).

## Panel „O aplikacji” według Design.md §5.7 — build 261230009

- **Nowy `AboutPanel`:** karta `CardRadius=10` z tłem `CardSurface` i obramowaniem `Hairline`; separator pionowy 1 DIP w układzie szerokim (`> 560 DIP`, kolumny `1.55* / Auto / *`, padding `24,20`), separator poziomy 1 DIP i padding `16` w układzie wąskim, logo 56 → 48 DIP, nazwa 24 → 22 DIP. Zmiana następuje w `SizeChanged` na podstawie dostępnej szerokości panelu.
- **Metadane:** `VersionValue` = `BuildInfo.Phase`, `BuildValue` = `BuildInfo.BuildId`; brak połączonego napisu `RC · Build ...`.
- **Linki:** `WebsiteLink` (`Tag=https://bartku.eu`) i `GitHubLink` (`Tag=https://github.bartku.eu`) jako przyciski z ikoną, etykietą, ikoną strzałki zewnętrznej, tooltipem „Otwórz …”/„Open …”, `AutomationProperties.Name` i stylem `:focus-visible`; kliknięcie wywołuje `TopLevel.Launcher.LaunchUriAsync`. `FacebookSlot` i `XSlot` to nieaktywne `Border` z ikoną, przyciemnioną etykietą i `wkrótce`/`Coming soon` (bez URL-i i bez `Button`).
- **Dialog:** `ShowAbout` otwiera `CreateDialog(..., 760, 478)` z `CanResize=true`, `ScrollViewer` wokół panelu i przyciskiem `Zamknij`/`Close` pod kartą; `AboutLocalization` dostarcza teksty PL/EN i URL-e.
- **Testy:** `AboutPanelTests` (3 testy) + zaktualizowany `AboutDialogShowsBuildVersion`; pełne testy 299/300 (42/42 Editor, 257/258 Core; wyjątek ReadOnly na Linux/root).

## „O aplikacji” bez dolnego przycisku zamykania — build 261230010

- Usunięto dolny przycisk `Zamknij`/`Close` z `ShowAbout`; dialog zamyka się krzyżykiem w pasku tytułu `NoteixDialog` (tooltip „Zamknij / Zamknij okno”).
- `ShowAbout` używa `CreateDialog(..., 760, 416)` z samym `ScrollViewer` jako treścią; margines panelu `22,18,22,18`, brak dodatkowego rzędu na przyciski.
- `AboutLocalization` nie zawiera już nieużywanej etykiety przycisku zamknięcia; testy sprawdzają brak przycisku `Zamknij`/`Close` w treści dialogu.
- Testy Release: 299/300 (42/42 Editor, 257/258 Core; wyjątek ReadOnly na Linux/root).

## Korekta pionowej pozycji ikony minimapy — build 261230011

- Zmieniono `MinimapButton.Margin` z `0,0,4,2` na `0,2,4,0` przy `VerticalAlignment=Center`; przycisk 24 × 18 DIP z ikoną 11 DIP przesunął się o 2 DIP w dół. Ikona leży teraz ok. 2 DIP poniżej środka `ZoomButton` i optycznie na linii tekstu paska statusu.
- Zaktualizowano test `StatusBarMinimapButtonTogglesBothPanesAndPersists` (odstępy od dołu i relacja środka ikony do `ZoomButton`). Testy Release: 299/300 (42/42 Editor, 257/258 Core; wyjątek ReadOnly na Linux/root).

## Wspólna linia paska statusu i zamykanie Home — build 261230013

- **Pasek statusu:** `MainWindow` używa `Padding="14,0,4,0"` (wcześniej dolny padding 4 DIP); cała zawartość `UnifiedStatus`/`StatusPanel` przesunęła się o 2 DIP w dół i pokrywa się z osią ikony `MinimapButton` (`Margin="0,2,4,0"`, `VerticalAlignment=Center`, ikona 11 DIP). Na zrzucie środek tekstu wypada ok. 1 px nad środkiem ikony, co czyta się jako jedna linia.
- **Home:** `CloseWorkspaceAsync` i `CloseTab` zamykają aplikację tylko dla `workspace.IsHome && ViewModel.Workspaces.Count == 1`. Przy Home + innej karcie wywoływane jest `ViewModel.CloseWorkspaceCommand.Execute(home)` i wybór pozostałej karty; zamknięcie ostatniego dokumentu nadal tworzy nową kartę Home.
- **Testy:** `ClosingHomeWithAnotherTabOnlyClosesHomeTab`, aktualizacja `StatusBarMinimapButtonTogglesBothPanesAndPersists` i `StatusBarIsShorterAndSharesOneBaseline`. Testy Release: 300/301 (42/42 Editor, 258/259 Core; wyjątek ReadOnly na Linux/root).

## Finalne wyrównanie paska statusu — build 261230014

- `MainWindow`: `Padding="14,0,4,2"` na pasku statusu (o 1 DIP mniej miejsca na dole niż w 261230013), `MinimapButton.Margin="0,0,4,0"` przy `VerticalAlignment=Center`. Wszystkie elementy (`CaretStatus`, `UTF-8`, `LF`, język, `100%`, ikona minimapy) leżą w tej samej linii i zostały podniesione o 1 DIP względem poprzedniego builda.
- Testy: zaktualizowano oczekiwany padding paska w `CompactUiRevisionTests` i `RcReadinessTests`; pełny zestaw 300/301 (42/42 Editor, 258/259 Core; wyjątek ReadOnly na Linux/root).

## Optyczne wyrównanie tekstu paska statusu — build 261230015

- `MainWindow` status bar: `Padding="14,0,4,4"` (o 1 DIP większy dolny padding niż w 261230014), bez zmian w `MinimapButton` (`Margin="0,0,4,0"`, `VerticalAlignment=Center`). Tekst i przyciski statusu są podniesione o 1 DIP względem ikony, co równoważy górny/dolny margines tekstu w Segoe UI; ikona pozostaje wyśrodkowana w wierszu.
- Testy: `RcReadinessTests` sprawdza teraz oczekiwane przesunięcie środka ikony względem `ZoomButton` (1–2 DIP), `CompactUiRevisionTests` sprawdza nowy padding. Pełny zestaw: 300/301 (42/42 Editor, 258/259 Core; wyjątek ReadOnly na Linux/root).

