# Changelog

## Build 261230015 (RC) — 2026-12-30

- **Publikacja RC:** przygotowano paczki ZIP `Noteix-RC-261230015-Windows-x64-Framework-Dependent.zip` (13 MB) i `Noteix-RC-261230015-Windows-x64-Self-Contained.zip` (47 MB) w `Releases/Noteix-RC-261230015/`, opublikowano GitHub Release `rc-261230015` (prerelease) i ustawiono repozytorium jako publiczne.
- **Pasek statusu — optyczne wyrównanie tekstu:** treść paska (`Wiersz 1, kolumna 1`, `UTF-8`, `LF`, język, `100%`) jest podniesiona o kolejny 1 DIP (`Padding="14,0,4,4"`), kompensując niższą linię bazową Segoe UI; ikona minimapy pozostała bez zmian (`Margin="0,0,4,0"`, idealnie wyśrodkowana). Górny i dolny margines tekstu są teraz optycznie równe.

Testy Release: 300/301 (42/42 Editor, 258/259 Core; wyjątek ReadOnly na Linux/root). Build: `artifacts/build-261230015/`. Odświeżono zrzuty.

## Build 261230014 (RC) — 2026-12-30

- **Pasek statusu — korekta pionowa:** cała zawartość paska statusu została przesunięta o 1 DIP w górę (`Padding="14,0,4,2"`), a ikona minimapy ma `Margin="0,0,4,0"`; tekst i ikona pozostają w jednej linii, ale nie są już zbyt nisko względem górnej krawędzi paska.

Testy Release: 300/301 (42/42 Editor, 258/259 Core; wyjątek ReadOnly na Linux/root). Build: `artifacts/build-261230014/`. Odświeżono zrzuty.

## Build 261230013 (RC) — 2026-12-30

- **Pasek statusu — wspólna linia:** usunięto dolny padding 4 DIP z paska statusu (`Padding="14,0,4,0"`), więc `Wiersz 1, kolumna 1`, `UTF-8`, `LF`, język i `100%` są wyrównane do tej samej linii co ikona minimapy (różnica środków ≤ 1 DIP); ikona pozostała na obniżonej pozycji `Margin="0,2,4,0"`.
- **Zamykanie karty Home:** karta „Strona startowa” zamyka aplikację tylko wtedy, gdy jest jedyną otwartą kartą (`Workspaces.Count == 1`). Jeśli otwarty jest dokument lub projekt, zamknięcie Home usuwa tylko tę kartę i przełącza na pozostałą kartę.
- **Testy:** dodano `ClosingHomeWithAnotherTabOnlyClosesHomeTab`; zaktualizowano testy pozycji ikony/paska statusu. Testy Release: 300/301 (42/42 Editor, 258/259 Core; wyjątek ReadOnly na Linux/root). Build: `artifacts/build-261230013/`. Odświeżono zrzuty.

## Build 261230011 (RC) — 2026-12-30

- **Ikona minimapy niżej:** `MinimapButton` ma `VerticalAlignment=Center` i `Margin="0,2,4,0"` — ikona 11 DIP jest przesunięta o 2 DIP w dół względem poprzedniego wyrównania (środek ok. 2 DIP poniżej środka `ZoomButton`, bliżej dolnej linii paska statusu i tekstu `UTF-8`/`100%`).

Testy Release: 299/300 (42/42 Editor, 257/258 Core; wyjątek ReadOnly na Linux/root). Build: `artifacts/build-261230011/`. Odświeżono zrzuty `23-minimap-dark.png` i pozostałe.

## Build 261230010 (RC) — 2026-12-30

- **Dialog „O aplikacji” bez dolnego przycisku Zamknij:** okno zamyka się wyłącznie krzyżykiem `X` w pasku tytułu (standard `NoteixDialog`). Usunięto przycisk z dołu i zmniejszono ciało dialogu z 760 × 478 do 760 × 416 DIP; panel pozostaje przewijany i skalowalny.
- **Dokumentacja i zrzuty:** odświeżono `07-about.png` (jasny) i `24-about-dark.png` (ciemny) dla nowego układu.

Testy Release: 299/300 (42/42 Editor, 257/258 Core; wyjątek ReadOnly na Linux/root). Build: `artifacts/build-261230010/`.

## Build 261230009 (RC) — 2026-12-30

- **Panel „O aplikacji” według Design.md §5.7:** nowy `AboutPanel` z kartą (promień 10 DIP, obramowanie 1 DIP) i separatorem 1 DIP. Powyżej 560 DIP: dwie kolumny (aplikacja ~1,5×, twórca ~1×, padding 24 × 20 DIP); poniżej 560 DIP: układ pionowy z separatorem poziomym, padding 16 DIP i logo 48 DIP. Dialog jest skalowalny i przewijany, z zachowanym przyciskiem `Zamknij`.
- **Oddzielne pola metadanych:** `Wersja` (`BuildInfo.Phase`) i `Build` (`BuildInfo.BuildId`) jako osobne wartości, bez łączenia w jeden napis.
- **Twórca i linki:** `BARTKU.EU`, aktywne linki `Strona internetowa` → `https://bartku.eu` oraz `GitHub` → `https://github.bartku.eu` z ikoną, tooltipem, nazwą dostępności i fokusem klawiaturowym; `Facebook` i `X` jako nieaktywne sloty z etykietą `wkrótce`; copyright `© 2026 BARTKU.EU`. Usunięto dawny przycisk „Repozytorium na GitHub”.
- **Lokalizacja PL/EN:** teksty panelu (`O aplikacji`/`About`, `Wersja`/`Version`, `Twórca`/`Creator`, `wkrótce`/`Coming soon`, `Zamknij`/`Close`) wybierane na podstawie `CultureInfo.CurrentUICulture` (domyślnie polski, angielski dla kultury `en`).
- **Testy:** nowe `AboutPanelTests` (pola metadanych, linki, nieaktywne sloty, PL/EN, układ szeroki i wąski). Testy Release: 299/300 (42/42 Editor, 257/258 Core; wyjątek `ReadOnlyFileIsNotModified` na Linux/root). Build: `artifacts/build-261230009/`. Zrzuty: odświeżony `07-about.png` (jasny) i nowy `24-about-dark.png` (ciemny).

## Build 261230008 (RC) — 2026-12-30

- **O aplikacji:** dialog pokazuje teraz `Developer: BARTKU.EU`, `Strona internetowa: bartku.eu` (link do `https://bartku.eu`) oraz `GitHub: github.bartku.eu` (link do `https://github.bartku.eu`). Usunięto przycisk „Repozytorium na GitHub”; obowiązuje wyłącznie marka BARTKU.EU, a inne social media nie istniały wcześniej i nadal nie są dodane jako aktywne linki/ikony.
- **Ikona minimapy:** zmniejszona o 15% (13 → **11 DIP**, cieńsza kreska 1,25), a `MinimapButton` jest wyrównany do środka wiersza z marginesem dolnym 2 DIP — ikona leży teraz dokładnie w linii tekstu paska statusu (`UTF-8`, `LF`, `100%`).

Testy Release: 296/297 (42/42 Editor, 254/255 Core; wyjątek ReadOnly na Linux/root). Build: `artifacts/build-261230008/`. Odświeżono zrzuty `07-about.png` i `23-minimap-dark.png`.

## Build 261230007 (RC) — 2026-12-30

- **Hover projektu bez tła:** usunięto podświetlenie `SoftHover` z wiersza nazwy projektu; domyślna nazwa jest zwykłą czcionką (`Normal`), a na hover/fokusie zmienia się na **Bold**, jednocześnie pokazując chevron. Etykieta „PROJEKT” pozostaje bez zmian.
- **Hover w drzewie projektu:** usunięto zaokrąglenia i pionowe odstępy między wierszami (`TreeViewItem` ma `CornerRadius=0`, `Margin=0`); podświetlenie hover/selection to teraz pełny pasek od lewej do prawej krawędzi sidebaru.
- **Ikona minimapy:** obniżona wyłącznie ona — `MinimapButton` jest wyrównany do dołu wiersza statusu z marginesem 2 DIP od dołu (`VerticalAlignment=Bottom`, `Margin="0,0,4,2"`). Pozostałe dane paska statusu zostały na swoich miejscach, a ikona jest teraz wyraźnie niżej od tekstu.

Testy Release: 296/297 (42/42 Editor, 254/255 Core; wyjątek ReadOnly na Linux/root). Build: `artifacts/build-261230007/`. Odświeżono zrzuty `22-project-hover-dark.png` i `23-minimap-dark.png`.

## Build 261230006 (RC) — 2026-12-30

- **Hover projektu tylko na linii nazwy:** tło `SoftHover` rysuje teraz wyłącznie wewnętrzny `Border.projectNamePill` wokół nazwy projektu (promień 3 DIP, padding `4,2`), a nie cały przycisk z etykietą „PROJEKT”. Etykieta pozostaje bez tła.
- **Chevron projektu:** domyślnie ukryty (`Opacity=0`, miejsce w układzie zachowane), pojawia się na hover oraz na fokusie klawiaturowym (`:focus-visible`); długie nazwy nadal są skracane wielokropkiem, a chevron nie znika po najechaniu.
- **Pasek statusu — pozycje danych:** przywrócono pionowy układ pozostałych elementów (padding dolny 4 DIP jak wcześniej), więc „Wiersz 1, kolumna 1”, `UTF-8`, `LF`, język i `100%` wróciły na starą wysokość. `MinimapButton` jest osobnym overlayem w wierszu statusu (prawy dolny róg, margines 4 DIP od prawej), a `StatusPanel` rezerwuje dla niego 24 DIP prawego paddingu — ikona pozostaje wyśrodkowana i nie nachodzi na `100%`.

Testy Release: 296/297 (42/42 Editor, 254/255 Core; wyjątek ReadOnly na Linux/root). Build: `artifacts/build-261230006/`. Odświeżono zrzuty `22-project-hover-dark.png` i `23-minimap-dark.png`.

## Build 261230005 (RC) — 2026-12-30

- **Hover projektu — dopracowanie:** promień zaokrąglenia zmniejszony z 8 do **5 DIP**, padding wewnętrzny `8,0` po obu stronach, a zawartość przycisku rozciągnięta na całą szerokość i ułożona w `Grid` (`*,Auto`) z chevronem. Długie nazwy projektów są teraz poprawnie skracane wielokropkiem, chevron pozostaje widoczny, a lewy i prawy odstęp od tła hoveru do treści są równe (8 DIP); nagłówek ma margines `4,0,8,0`.
- **Ikona minimapy w rogu:** przycisk `MinimapButton` zwężony do 24 DIP i dosunięty do prawego/dolnego narożnika: pasek statusu ma padding `14,0,4,0`, a wewnętrzny `StatusPanel` nie dodaje już prawego paddingu 10 DIP. Ikona leży teraz bliżej prawej krawędzi i niżej, z marginesami ok. 9–10 DIP od krawędzi okna.

Testy Release: 296/297 (42/42 Editor, 254/255 Core; wyjątek ReadOnly na Linux/root). Build: `artifacts/build-261230005/`. Zaktualizowano zrzuty `22-project-hover-dark.png` i `23-minimap-dark.png`.

## Build 261230004 (RC) — 2026-12-30

- **Hover przełącznika projektu:** `Button.projectSwitch` ma teraz 30 DIP wysokości (zamiast naturalnych ~17 DIP), wypełnia całą kolumnę nagłówka (`HorizontalAlignment=Stretch`), ma `Padding=6,0` i jest wyrównany z przyciskami odśwież/plus; nagłówek sidebaru ma margines `6,0,8,0`, więc tekst zaczyna się w tym samym miejscu, a zaokrąglony hover jest większy i wygodniejszy.
- **Ikona minimapy w dolnym prawym rogu:** w pasku statusu, za powiększeniem `100%`, dodano przycisk `MinimapButton` (ikona panelu z miniaturą). Przełącza minimapę w obu panelach, zapisuje `AppSettings.Minimap`, aktualizuje checkbox w Ustawieniach → Edytor, ma aktywny stan akcentowy i tooltip `Pokaż minimapę` / `Ukryj minimapę`.
- **Czarny kwadracik:** był to `Panel#PART_ScrollBarsSeparator` z motywu Fluent — wypełnienie narożnika między poziomym i pionowym paskiem przewijania (`#1F1F1F`). Ustawiono jego tło na przezroczyste globalnie w `Scrollbars.axaml` oraz w `DocumentPane.StyleScrollCorner()`, więc narożnik wtapia się w edytor.

Testy Release: 295/296 (42/42 Editor, 253/254 Core; wyjątek ReadOnly na Linux/root). Build: `artifacts/build-261230004/`. Zrzuty: dodano `22-project-hover-dark.png`, `23-minimap-dark.png`.

## Build 261230003 (RC) — 2026-12-30

- **Sidebar — nagłówek:** wysokość pierwszej sekcji zmniejszona z 54 do 38 DIP; „PROJEKT” i nazwa projektu są przesunięte wyżej (odstęp od górnej krawędzi sidebaru ok. 10 DIP zamiast 18 DIP), a drzewo zaczyna się wyżej.
- **Chevrony drzewa:** zamiast białego wypełnienia Fluent używają tonu `WindowFrame` (podobnego do obramowań i separatorów sidebaru) w jasnym i ciemnym motywie; kolor jest aktualizowany razem z motywem.
- **Menu projektu:** wszystkie pozycje mają ikony (foldery projektów, `Zamknij projekt` — X, `Bez projektu` — dom, `Otwórz folder…` — folder); aktywny projekt jest pogrubiony. Menu nadal przełącza między wieloma otwartymi projektami, a `Bez projektu` wraca do strony głównej / trybu pojedynczych plików bez sidebaru projektu.
- **Menu `+` i menu kontekstowe drzewa:** dodano ikony do wszystkich pozycji (`Nowy plik…`, `Nowy folder…`, operacje na plikach/folderach).
- **Zaokrąglony hover menu:** globalne style `ContextMenu MenuItem` ustawiają promień 7 DIP i wcięcie `2,1` na `Border#PART_LayoutRoot`; hover/pressed mają zaokrąglone tło `SoftHover` / `SelectionSurface` we wszystkich menu kontekstowych (także w menu projektu i `+`).

Testy Release: 293/294 (42/42 Editor, 251/252 Core; wyjątek ReadOnly na Linux/root). Build: `artifacts/build-261230003/`. Zrzuty: dodano `19-project-dark.png`, `20-project-menu-dark.png`, `21-project-add-menu-dark.png`.

## Build 261230002 (RC) — 2026-12-30

- **Belka okna:** ujednolicono oś optyczną i równe marginesy góra/dół wszystkich ikon belki; Cofnij/Ponów są o 20% mniejsze (11,2 DIP zamiast 14 DIP), a separator między nimi i akcjami plikowymi został usunięty.
- **Kontekstowe ikony belki:** na stronie głównej widoczne są `+ Nowy plik`, `Otwórz folder` i `Otwórz plik`; po otwarciu pliku lub folderu wracają Cofnij/Ponów, Otwórz folder, Zapisz, Zapisz jako i Zapisz wszystkie.
- **Strona główna:** kafle akcji (Nowy plik, Otwórz plik, Otwórz folder) wypełniają trzy równe kolumny, mają 64 DIP wysokości i układ ikona + tekst w jednej linii.
- **Sidebar:** lewy odstęp chevronu `>` od krawędzi bocznego panelu jest taki sam jak odstęp chevron → ikona pliku/folderu; `+` otwiera menu `Nowy plik…` / `Nowy folder…`, tworząc wpis w zaznaczonym folderze (lub folderze zaznaczonego pliku); dialog nazwy jest zwarty (420 × 112 DIP ciała), z przyciskami wyrównanymi do prawej i wyśrodkowanym tekstem.
- **Zamykanie:** zamknięcie ostatniego dokumentu otwiera nową kartę „Strona startowa”; zamknięcie karty „Strona startowa” zamyka aplikację. W projekcie zamknięcie ostatniego pliku zostawia sidebar, a w menu projektu dostępna jest akcja `Zamknij projekt`, która wraca do strony głównej (z ochroną niezapisanych zmian).
- **Brak szczeliny:** sidebar i pasek kart stykają się bezpośrednio (usunięto 6-DIP kolumnę splittera); `SidebarSplitter` jest przezroczystym overlayem na krawędzi i nadal pozwala zmieniać szerokość panelu.

Testy Release: 291/292 (42/42 Editor, 249/250 Core; wyjątek ReadOnly na Linux/root). Build: `artifacts/build-261230002/`.

## Build 261230001 (RC) — 2026-12-30

- **Belka 36 DIP:** `WindowLayout` i kontrolki okna mają 36 DIP wysokości; przyciski topbar 32 × 32 DIP, logo/menu 44 × 32 DIP, pole wyszukiwania 30 DIP, menu i jego nagłówek 36 DIP; zaktualizowane uchwyty zmiany rozmiaru i testy.
- **Nowa karta = strona główna:** `+` i `Ctrl+T` domyślnie otwierają nową kartę „Strona startowa”; opcja „Nowa karta otwiera nowy pusty plik” w Ustawieniach → Strona główna przywraca poprzednie zachowanie. `Ctrl+N` nadal tworzy pusty dokument.
- **Strona główna:** mniejsze logo 44 DIP + nazwa „Noteix” po lewej, bez podtytułu, przycisk „Ustawienia strony głównej” po prawej, kafle akcji, sekcja ULUBIONE oraz ostatnie pliki/foldery z możliwością ukrycia.
- **Ulubione:** dodawanie/usuwanie plików i folderów z drzewa projektu oraz z ostatnich na stronie głównej; zapis w `settings.json`, aktualizacja ścieżki przy zmianie nazwy pliku, otwieranie ulubionych.
- **Ustawienia → Strona główna:** przełączniki widoczności ostatnich plików, folderów i ulubionych oraz opcja nowej karty; okno ustawień szersze (620 DIP), aby wszystkie zakładki mieściły się w jednym rzędzie.
- **Sidebar:** usunięto ikonę folderu z przełącznika projektu, zmniejszono chevron `>` i odstęp do ikony pliku, czcionkę etykiet do 11 px, wiersze drzewa do 26 DIP oraz ikony plus/odśwież do 12 DIP.

Testy Release: 286/287 (wyjątek ReadOnly na Linux/root). Build: `artifacts/build-261230001/`.

## Build 261229019 (RC) — 2026-12-29

- **Szerokość wyszukiwarki:** pigułka `TopSearchPanel` zwężona z 340 do **300 DIP**; pole nadal mieści pełny placeholder, lupę i krzyżyk, a prawa krawędź jest bliżej końca treści.

Testy Release: 281/282 (wyjątek ReadOnly na Linux/root). Build: `artifacts/build-261229019/`.

## Build 261229018 (RC) — 2026-12-29

- **Jedna lupa podczas wyszukiwania:** otwarcie pola wyszukiwania (klik lupy lub `Ctrl+K`) ukrywa zewnętrzny przycisk lupy, zostawiając lupę w lewej części pigułki. `Escape` lub krzyżyk zamyka pole i przywraca ikonę lupy w belce.

Testy Release: 281/282 (wyjątek ReadOnly na Linux/root). Build: `artifacts/build-261229018/`.

## Build 261229017 (RC) — 2026-12-29

- **Wyszukiwarka w belce:** usunięto wewnętrzną ramkę i wypełnienie `TextBox` (także w stanie hover i focus), więc pole tekstowe wtapia się w pigułkę `TopSearchPanel`; lupa, tekst i krzyżyk zamykania dzielą jedną ramkę.
- **Czytelność:** krzyżyk zamykania ma `StrokeThickness=1.5`, a tekst pola ma 12 px i jest wyśrodkowany pionowo; dodano test pilnujący pojedynczej ramki i widocznego X.

Testy Release: 281/282 (wyjątek ReadOnly na Linux/root). Build: `artifacts/build-261229017/`.

## Build 261229016 (RC) — 2026-12-29

- **X „Zamknij menu” pod 150%:** zamiast paddingu 15 DIP X jest umieszczony w tym samym slocie **44 × 22 DIP** co logo i hamburger w belce (slot 22 × 22 DIP wyśrodkowany w kolumnie 44 DIP), więc zaokrąglenia subpikseli przy 150% nie rozjeżdżają X względem logo.
- **Test:** asercje sprawdzają identyczny slot i środek X, logo i hamburgera.

Testy Release: 280/281 (wyjątek ReadOnly na Linux/root). Build: `artifacts/build-261229016/`.

## Build 261229015 (RC) — 2026-12-29

- **Wyrównanie X w menu:** przycisk X „Zamknij menu” ma teraz lewy padding 15 DIP zamiast 8 DIP, dzięki czemu ikona X leży dokładnie w tym samym miejscu co logo (wspólny środek 28 × 24 DIP) i pokrywa się z hamburgerem.

Testy Release: 280/281 (wyjątek ReadOnly na Linux/root). Build: `artifacts/build-261229015/`.

## Build 261229014 (RC) — 2026-12-29

- **Gutter — korekta proporcji:** odstęp numeru linii od kodu zwiększono z 10 do **14 DIP**, a poziomy padding edytora zmniejszono z 18 do **15 DIP** (lewy margines trochę mniejszy, prawa strona numerów bardziej oddalona od kodu). Separator nadal ukryty.

Testy Release: 280/281 (wyjątek ReadOnly na Linux/root). Build: `artifacts/build-261229014/`.

## Build 261229013 (RC) — 2026-12-29

- **Gutter numerów linii:** `LineNumberMargin` ma teraz 10 DIP odstępu po prawej, a `TextEditor` poziomy padding 18 DIP (wcześniej 14 DIP) — numeracja jest wyraźnie oddzielona od kodu.
- **Separator:** domyślna, mocna linia pionowa AvaloniaEdit została ukryta (zerowa grubość, przezroczysty stroke, brak marginesu) — wygląd zbliżony do referencji, bez ciężkiej kreski.

Testy Release: 280/281 (wyjątek ReadOnly na Linux/root). Build: `artifacts/build-261229013/`.

## Build 261229012 (RC) — 2026-12-29

- **Standard kart:** karty dokumentów mają teraz 180 × 36 DIP (lista, szablon karty i pasek kart mają dokładnie 36 DIP wysokości). Zachowano kwadratowy promień 0 DIP, podkreślenie `AccentInk`, zamykanie, tooltipy i zmianę kolejności kart.
- **Przewijanie paska kart:** przy nadmiarze kart na końcu paska pojawiają się przyciski `◀` / `▶` (ukryte, gdy karty się mieszczą); przewijają o 180 DIP i są nieaktywne na krańcach zakresu. Aktywna karta jest automatycznie dociągana do widoku po wyborze, dodaniu, zamknięciu i zmianie rozmiaru okna.
- **Rolka i gest poziomy:** uzupełniono obsługę `PointerWheel` dla obu list kart (w tym poziomego gestu i folderów) oraz przeciąganie poziome touch/pen, bez resetowania pozycji przewinięcia przy samym przewijaniu i bez naruszania drag & drop.

Testy Release: 279/280 (wyjątek ReadOnly na Linux/root). Build: `artifacts/build-261229012/`.

## Build 261229010 (RC) — 2026-12-29

- **Wyrównanie hamburgera:** ikona hamburgera w miejscu logo ma pole 18 × 14 DIP i równe marginesy 16 DIP od góry i dołu belki 48 DIP.

Testy Release: 272/273 (wyjątek ReadOnly na Linux/root). Build: `artifacts/build-261229010/`.

## Build 261229009 (RC) — 2026-12-29

- **Hover logo:** w zamkniętej belce hamburger jest samą niebieską ikoną bez wypełnienia tła, obramowania i efektu pressed.
- **Zamknięcie menu:** w nagłówku otwartego menu strzałkę wstecz zastąpił klikalny przycisk **X + „Zamknij menu”** — zarówno krzyżyk, jak i napis są częścią jednego obszaru kliknięcia. Hover nie zmienia tła; dodaje tylko delikatny cień ikonie i tekstowi.

Testy Release: 272/273 (wyjątek ReadOnly na Linux/root). Build: `artifacts/build-261229009/`.

## Build 261229006 (RC) — 2026-12-29

- **Logo jako menu:** domyślnie widać logo Noteix; po najechaniu w zamkniętej belce zamienia się w hamburgera, a po otwarciu menu przycisk logo w nagłówku menu po najechaniu pokazuje strzałkę wstecz (zamknięcie menu).
- **Kontrast hover:** hamburger i strzałka wstecz używają koloru `CardSurface` na akcentowym tle `AppMenuHover`, dzięki czemu są czytelne w jasnym i ciemnym motywie.

Testy Release: 272/273 (wyjątek ReadOnly na Linux/root). Build: `artifacts/build-261229006/`.

## Build 261229004 (RC) — 2026-12-29

- **Główna belka:** usunięto napis „Noteix” — został sam znak logo w kompaktowym przycisku 44 × 40 DIP; nazwa „Noteix” pojawia się jako tooltip po najechaniu na logo. Pozostałe ikony przesunęły się bliżej lewej krawędzi.
- **Kolejność akcji:** Cofnij/Ponów są teraz pierwszymi przyciskami w sekcji akcji (przed separatorem i akcjami plikowymi: folder, zapisz, zapisz jako, zapisz wszystkie).
- **Menu:** nagłówek menu również używa samego logo z tooltipem „Noteix”, zachowując zgodność z przyciskiem belki.

Testy Release: 271/272 (wyjątek ReadOnly na Linux/root). Build: `artifacts/build-261229004/`.

## Build 261229003 (RC) — 2026-12-29

- **Spójny rozmiar ikon:** wszystkie ikony akcji w głównej belce, lupa, kontrolki minimalizuj/maksymalizuj/zamknij, przyciski paska kart, ikona pliku na karcie oraz ikony porównywania mają wspólne pole 14 × 14 DIP.
- **Główna belka:** kontrolki okna powiększone delikatnie z 12 do 14 DIP, lupa i ikony z lewej strony zmniejszone z 20 do 14 DIP; „Zapisz jako” ma dyskietkę 14 DIP z proporcjonalnym znacznikiem akcentu.
- **Pasek kart i porównywanie:** przyciski `+`, podziału, porównywania i ikona pliku mają 14 DIP; pasek porównywania używa wektorowych strzałek i krzyżyka 14 DIP zamiast znaków tekstowych, a ikony menu i dialogów mają 14 DIP.

Testy Release: 270/271 (wyjątek ReadOnly na Linux/root). Build: `artifacts/build-261229003/`.

## Build 261229002 (RC) — 2026-12-29

- **Główna belka:** ikony akcji powiększone do wspólnego pola 20 × 20 DIP i wyśrodkowane w przyciskach 38 DIP — 14 DIP marginesu od góry i dołu belki 48 DIP. „Zapisz jako” używa dyskietki 20 DIP identycznej jak „Zapisz”, a akcentowy znacznik mieści się w tym samym polu bez ujemnego marginesu.
- **Pasek kart:** osobny styl `tabbar` 32 × 32 DIP z ikoną 16 × 16 DIP (`+`, podział, porównywanie) oraz ikoną pliku 16 × 16 DIP na karcie — równe 12 DIP marginesu góra/dół w pasku 40 DIP. Zawartość karty jest wyrównana do pełnej wysokości, a krzyżyk wyśrodkowany bez ujemnego marginesu.

Testy Release: 270/271 (wyjątek ReadOnly na Linux/root). Build: `artifacts/build-261229002/`.

## Build 261229001 (RC) — 2026-12-29

- **Karty:** padding treści przeniesiono z `ListBoxItem` do szablonu karty; tło aktywnej karty i 3-DIP podkreślenie kończą się dokładnie na prawej ramce, bez wystającego paska. Nowy `TabHeaderPanel` układa `+` bezpośrednio za ostatnią kartą, a przy przepełnieniu za widocznym fragmentem przewijanej listy.
- **Belka:** „Zapisz jako” używa tej samej dyskietki co „Zapisz”, z małym akcentowym znacznikiem w prawym dolnym rogu; Cofnij/Ponów mają klasyczne, symetryczne `<` i `>`.
- **Podział dokumentów:** czytelniejsze ikony ramki z linią podziału pionowego/poziomego, większe odstępy, separator przed porównywaniem oraz podświetlenie aktywnego trybu (`SelectionSurface` + `AccentInk`).

Testy Release: 269/270 (wyjątek ReadOnly na Linux/root). Build: `artifacts/build-261229001/`.

## Build 261228001 (RC) — 2026-12-28

Nowy design i model pracy:
- **Belka okna:** logo/Noteix, akcje plikowe (folder, zapisz, zapisz jako, zapisz wszystkie), cofnij/ponów, wyszukiwarka jako ikona po prawej stronie rozwijająca panel wyszukiwania po prawej (`Ctrl+K`) oraz kontrolki okna. Usunięto osobną belkę narzędzi; ikony mają większe odstępy i równe pole 38 DIP.
- **Karty:** kwadratowe, pełna wysokość 40 DIP, bez marginesów nad i między kartami, stała szerokość 200 DIP, aktywne podkreślenie `AccentInk`; pasek kart nad edytorem z czytelnymi ikonami podziału pionowego/poziomego i porównywania (⇄).
- **Projekty i karty:** folder = projekt. Sidebar z przełącznikiem `PROJEKT: …`, drzewem i akcjami projektu. Pliki projektu oraz pliki spoza projektu otwierają się w kartach projektu; można dodać nową niezapisaną kartę (`+`, `Ctrl+T`). Przełączanie projektu zmienia widoczne karty i drzewo. Pojedynczy plik działa w trybie „Bez projektu” bez sidebara, ale z paskiem kart.

Testy Release: 267/268 (wyjątek ReadOnly na Linux/root). Build: `artifacts/build-261228001/`.

## Build 261227011 (RC) — 2026-12-27

Poprawki ikon wskazanych w arkuszu: #7 „Zapisz jako” ma wyraźniejszą, większą strzałkę obok zmniejszonej dyskietki; #13 nożyczki mają proste, czyste ostrza bez haczyków; #15/#16 strzałki poprzedni/następny to czyste chevrony bez haczyków na końcach; #38 HTML (`< >`) i #39 CSS (`#`) uproszczone do czytelnych, równych linii. Testy Release: 263/264 (wyjątek ReadOnly na Linux/root). Build: `artifacts/build-261227011/`.

## Build 261227010 (RC) — 2026-12-27

- **Sekcje menu:** wdrożony alternatywny mockup — bez pasków i akcentowych znaczników; mniejszy (9 px SemiBold) jaśniejszy nagłówek `MutedInk`, wielkie litery z odstępem 0,6, od tekstu do prawej biegnie linia `Hairline` 1 px (margines 8 DIP).
- **Ikony:** odświeżono wszystkie ikony wektorowe aplikacji na nowsze, bardziej obłe — zaokrąglone arkusze, foldery, prostokąty, łuki, miękkie strzałki i zakrzywione krzyżyki; grubość linii 1,5–1,6 DIP z zaokrąglonymi końcami i połączeniami. Objęto pasek narzędzi, menu, kartę/dom, drzewo plików, panel startowy, dialogi i przyciski okna.
- **Ustawienia → Wygląd → Ikony nad edytorem:** nowy przełącznik z dwoma trybami: „Ikona i tekst (na małym oknie tylko ikona)” (domyślny) oraz „Zawsze tylko ikony”; wybór zapisywany w ustawieniach i stosowany od razu.

Testy Release: 263/264 (wyjątek ReadOnly na Linux/root). Build: `artifacts/build-261227010/`.

## Build 261227009 (RC) — 2026-12-27

Nowe wyeksponowanie sekcji menu (mockup wdrożony): każda sekcja ma kompaktowy pasek `SelectionSurface` (24 DIP, promień 6, marginesy 8 DIP), akcentowy znacznik 2 × 10 DIP w `AccentInk`, tekst wielkimi literami 10 px SemiBold z odstępem liter 0,7 oraz cienki separator `Hairline` między grupami. Nagłówki zyskały wyraźny rytm, a menu jest niższe niż wcześniej. Testy Release: 262/263 (wyjątek ReadOnly na Linux/root). Build: `artifacts/build-261227009/`.

## Build 261227008 (RC) — 2026-12-27

Aktualny standardowy build po ujednoliceniu powierzchni menu (całe menu na `TabSurface`, ramka overlay widoczna). Bez zmian funkcjonalnych względem 261227007. Testy Release: 262/263 (wyjątek ReadOnly na Linux/root). Build: `artifacts/build-261227008/`.

## Build 261227007 (RC) — 2026-12-27

Menu aplikacji jest teraz w całości na tej samej nieprzezroczystej powierzchni `TabSurface` co belka i karty: nagłówek, tło panelu i lista pozycji mają identyczny kolor (wcześniej górny pasek `TabSurface` odcinał się od ciała menu `CardSurface`, co wyglądało jak przezroczystość). Ramka `appMenuFrame` pozostaje rysowana nad treścią, więc prawa/dolna krawędź i prawy dolny łuk są nadal widoczne. Testy Release: 262/263 (wyjątek ReadOnly na Linux/root). Build: `artifacts/build-261227007/`.

## Build 261227006 (RC) — 2026-12-27

- **Karty:** stała szerokość 200 DIP dla każdej karty (aktywnej i nieaktywnej), tytuł przycinany wielokropkiem z pełną nazwą w tooltipie, jednakowe odstępy i geometria po zaznaczeniu; przy przepełnieniu pasek przewija się do aktywnej karty oraz kółkiem myszy.
- **Menu:** wewnętrzna treść jest przycinana osobno, a ramka `WindowFrame` jest rysowana osobnym overlayem nad treścią — prawa krawędź, dolna krawędź i łuk prawego dolnego narożnika są teraz widoczne. Nagłówek menu używa tego samego dynamicznego `TabSurface` co belka.
- **Sesje:** integralność kopii jest liczona z surowych bajtów pola `Data`, więc starsze kopie bez `Orientation` są nadal czytelne; faktycznie uszkodzone kopie są przenoszone do `sessions/archive/unreadable` po jednorazowym zgłoszeniu i nie generują już komunikatu przy każdym starcie.

Testy Release: 262/263 (wyjątek ReadOnly na Linux/root). Build: `artifacts/build-261227006/`.

## Build 261227005 (RC) — 2026-12-27

Spójna kolorystyka motywów: usunięto dynamiczny `TabActiveSurface`, a belka, karty, pasek narzędzi, nagłówek menu, strona startowa i edytor używają tej samej powierzchni `TabSurface` (niebieskiej w motywie Klasycznym, a w pozostałych paletach zgodnej z nazwą palety). Edytor nie korzysta już z tła motywu TextMate (np. szarego `#1E1E1E`), tylko z powierzchni palety (`ThemeCatalog.EditorSurface` = `TabSurface`), z kolorem tekstu `Ink`; dla ciemnych palet Śliwkowy zmierzch i Piaskowa wybrano czytelniejszy zestaw tokenów `DarkPlus`. Nagłówek menu ma dokładnie ten sam kolor co belka (ciało menu pozostaje `CardSurface`). Testy Release: 259/260 (wyjątek ReadOnly na Linux/root). Build: `artifacts/build-261227005/`.

## Build 261227004 (RC) — 2026-12-27

Poprawki kart przestrzeni roboczych: dolne narożniki aktywnej karty mają teraz wklęsłe zaokrąglenie 4 DIP (jak górne rogi, tylko do wewnątrz) z obramowaniem `Hairline` poprowadzonym po łuku i połączonym z separatorem belki oraz pionowymi krawędziami karty. Karta, jej „wąsy” i pasek narzędzi używają powierzchni aktywnej zawartości (`TabActiveSurface`): na stronie startowej jest to `HomeSurface`, a w edytorze rzeczywisty kolor tła edytora (np. biały w jasnym motywie, ciemny w ciemnym lub paleta Ocean), więc karta nie odróżnia się już kolorem od wnętrza/edytora. Testy Release: 259/260 (wyjątek ReadOnly na Linux/root). Build: `artifacts/build-261227004/`.

## Build 261227003 (RC) — 2026-12-27

Podmieniono ikonę/logo Noteix na nowy zestaw „N” we wszystkich miejscach aplikacji: pasek tytułowy, przycisk menu i nagłówek menu, strona startowa, okno Ustawień, dialogi i About, ikona okna oraz ikona EXE (`ApplicationIcon`). Zaktualizowano zasoby `Assets/Noteix.png` (512 px) i `Assets/Noteix.ico` (16–256 px, 7 rozmiarów) z paczki `icons/`, a także root `icon.png` i `favicon.ico`. Odświeżono wszystkie zrzuty w `docs/screenshots/`. Testy Release: 258/259 (wyjątek ReadOnly na Linux/root). Build: `artifacts/build-261227003/`.

## Build 261227002 (RC) — 2026-12-27

Poprawki po wersji 261227001: belka tytułowa jest oddzielona od paska narzędzi cienką linią `Hairline` rysowaną za kartami, a aktywna karta odzyskała obramowanie `1,1,1,0` (góra i boki), dzięki czemu nie zlewa się z belką i nadal łączy się z paskiem narzędzi. Nagłówek menu ma 36 DIP i tło `TabSurface`; przycisk Noteix w nagłówku ma dokładnie te same wymiary `88 × 36`, pozycję `(0, 0)`, zaokrąglenie i hover (`AppMenuHover` + jasny tekst) co przycisk w belce, a nie przesuwa się po otwarciu menu. Tooltip „Menu Noteix” ma czytelny styl z palety aktywnego okna (`CardSurface`/`Ink`/`Hairline`) zamiast domyślnego wyglądu Fluent. Lista pozycji zaczyna się pod nagłówkiem na `y = 36`; limit wysokości menu uwzględnia nagłówek. Testy Release: 258/259 (wyjątek ReadOnly na Linux/root). Build: `artifacts/build-261227002/`.

## Build 261227001 (RC) — 2026-12-27

Zmiana stylu: usunięto akryl, blur, mica i glass z okna głównego i dialogów; powierzchnie są w pełni nieprzezroczyste. Belka tytułowa używa koloru paska narzędzi (`TabSurface`) i zlewa się z nim oraz z aktywną kartą. Menu główne jest panelem zaczynającym się w lewym górnym narożniku okna i nachodzącym na belkę: nagłówek z logo/przyciskiem Noteix oraz szybkimi akcjami O aplikacji/Ustawienia, sekcje Plik/Widok/Dokumenty/Edytor, powierzchnia `CardSurface` (lekko wyniesiona), zaokrąglony lewy górny róg (7 DIP, jak okno) i prawy dolny (12 DIP), lewy dolny i prawy górny kwadratowe. Szerokość menu pozostaje 434 DIP. Testy Release: 257/258 (wyjątek ReadOnly na Linux/root).

## Build 261225003 (RC) — 2026-12-25

Poprawka obsługi Surface Pen / dotyku: przeciąganie okna za belkę tytułową oraz zmiana rozmiaru okna za pomocą pióra i dotyku. Dla myszy zachowano natywne `BeginMoveDrag`/`BeginResizeDrag`; dla `PointerType.Pen` i `PointerType.Touch` okno jest przesuwane i skalowane ręcznie na podstawie pozycji wskaźnika w pikselach ekranu, z poszanowaniem `MinWidth`/`MinHeight`. Dodano niewidoczne uchwyty zmiany rozmiaru (boki poniżej przycisków okna, dół, dolne narożniki, górna krawędź między przyciskiem aplikacji a przyciskami okna) oraz ukrywanie uchwytów przy maksymalizacji. Build: `artifacts/build-261227001/`.

## Build 261225002 (RC) — 2026-12-25

Wdrożenie nowego standardu Release.md: numeracja buildów oparta na dacie i liczniku (`YYMMDDNNN`), stan w `build-state.json`, `tools/allocate_build_id.py`, `tools/rotate_artifacts.py` i `tools/build.sh`. Zwykłe buildy trafiają do `artifacts/build-<BuildID>/` (framework-dependent, Windows x64), logi do `/tmp/opencode/noteix-build-logs/`; `Releases/` nie jest używany automatycznie. Wersja w UI/About to `RC · Build 261227001`; `AssemblyVersion`/`FileVersion` pozostają techniczne `1.0.0.0`, a Build ID jest w `InformationalVersion` i metadanych. Główny cel: Windows 11 desktop i Surface Go 2 przy 150%. Linux i jego buildy odłożone po RTM. Testy Release: 257/258 (wyjątek ReadOnly na Linux/root).

## 0.7.0-rc.4 — 2026-11-19

Druga korekta wyglądu po uwagach użytkownika; bez zmian logiki. Wszystkie ikony paska narzędzi mają wspólne pole 12 × 12 DIP, `Stretch=Uniform` i wspólny środek — usunięto „falę” powodowaną rysowaniem części geometrii w rozmiarze naturalnym. Dolna belka jest optycznie wyśrodkowana (1 px w górę), a przycisk ustawień ma etykietę „Ustawienia”. Aktywna karta ma kolor paska narzędzi (`TabSurface`), brak dolnej krawędzi i wklęsłe narożniki (promień 7 DIP) scalające ją z paskiem jak w Edge. Okno główne, ustawienia i dialogi proszą o `AcrylicBlur/Blur`, a belka (90%) i powierzchnia strony (94%) są lekko przezroczyste; przy braku wsparcia systemowego wracają kolory w pełni kryjące. Ikony i wybrane stany korzystają z tonu wyliczanego z akcentu palety (`IconInk`, `SelectionSurface`), a drzewo projektu ma wektorowe, kolorowane ikony typów plików zamiast znaków tekstowych; aktywne karty i przyciski główne używają akcentu, a wiersze drzewa mają zaokrągloną pigułkę zaznaczenia. Pasek narzędzi jest minimalnie luźniejszy (30 DIP, padding 8,3). 227 testów (220 + 7 nowych regresji); w tym środowisku 226 przechodzi, a jedyna porażka to znany test atrybutu ReadOnly na Linuksie jako root.

## 0.7.0-rc.3 — 2026-11-19

Zwartość i spójność interfejsu według siedmiu zgłoszeń użytkownika; bez zmiany logiki edytora, zapisu, sesji i porównywania. Logo i nazwa na belce tytułowej mniejsze o około 30% (19 DIP / 11 px). Ikony paska narzędzi ×0,7, padding pionowy belki −50%, przyciski 28 zamiast 40/36 DIP. Dolna belka 34 → 24 DIP, jeden korpus 11 px i wspólna linia środka wszystkich elementów. Wszystkie okna dialogowe mają własną belkę zgodną z oknem głównym (`NoteixDialog`); okno porównania ma stały rozmiar 620 × 294 DIP bez możliwości zmiany, ikony przycisków i równy padding tekstu. Krzyżyk zamknięcia panelu nie jest przycinany i jest wyśrodkowany w pionie. Menu kontekstowe korzystają z palety aplikacji w obu wariantach jasności i mają ikony przy pozycjach hamburgera. 216 testów (209 poprzednich + 7 nowych regresji); jedna asercja rozmiaru trójkątów nawigacji zaktualizowana do nowego rozmiaru 13 DIP. Szczegóły i zakres weryfikacji: [UI_REFINEMENTS.md](UI_REFINEMENTS.md). Paczka folderowa win-x64 framework-dependent: `Releases/Noteix-0.7.0-rc.3` (App + Noteix.lnk, bez ZIP). Pełne testy: 215/216 w tym środowisku Linux/root; jedyny wyłączony test dotyczy atrybutu ReadOnly, którego root nie respektuje. Weryfikacja Windows i sprzętowa pozostaje otwarta.

## 0.7.0-rc.2 — 2026-11-08

Naprawiono brak ikony pliku wykonywalnego przez ApplicationIcon w projekcie Desktop. Paczka Windows x64 Release framework-dependent ma postać folderu Releases/Noteix-0.7.0-rc.2 z App/Noteix.Desktop.exe i skrótem Noteix.lnk obok App; bez archiwum ZIP. Skrypt odczytuje nazwę i wersję z projektu, sprawdza runtimeconfig i cel skrótu, zachowuje metadane zależności oraz sumy SHA-256. 209/209 testów Release. Wyniki kompilacji i poprzednie lokalne paczki zostały usunięte po przygotowaniu nowej. Weryfikacja sprzętowa i długotrwała pozostaje otwarta.

## 0.7.0-rc.1 — 2026-11-07

Przygotowanie etapu 7: lista systemowych fontów z podglądem zamiast wpisywania nazwy, zaokrąglone pola i listy dopasowane do palet. Panel wyszukiwania ma tło motywu z lokalną przezroczystością i rozmyciem kodu. Naprawiono obsługę pustego elementu przy recyklingu podglądu fontów oraz odrzucanie zbyt dużej liczby dokumentów/przestrzeni przed zastąpieniem prawidłowej kopii sesji. Windows x64 framework-dependent ZIP, skrypt budowania, manifest, SHA-256 i informacje o zależnościach. 209/209 testów Release; końcowa korekta zasobów palet potwierdzona 15 testami RC i natywnie. Testy sprzętowe i wielogodzinne pozostają przed zatwierdzeniem kandydata. Szczegóły: STAGE7.md.

## 0.6.0-dev.1 — 2026-11-07

Etap 6 — Przywracanie sesji i ukrytych buforów, lokalne kopie odzyskiwania z integralnością/.bak i ochroną wielu instancji, odzyskiwanie po awarii bez nadpisania dysku. Monitor plików odświeża czyste bufory i chroni lokalne zmiany/delecje. Nowoczesne znikające paski z ujawnianiem przy krawędzi, wycentrowane belki, większe trójkąty nawigacji i własne okno ustawień. Trwałe preferencje przeniesiono z hamburgera do trzech sekcji ustawień. Przyrostowe liczenie zakończeń linii i opóźnione migawki porównania ograniczają koszt pisania. 193/193 testów, natywna próba rzeczywistego przerwania procesu i odzyskania tekstu oraz odświeżenia pliku. Szczegóły i sprzętowe ograniczenia weryfikacji: STAGE6.md.

## 0.5.0-dev.1 — 2026-11-06

Etap 5 — Porównywanie otwartych dokumentów i plików z dysku, grupy różnic, wyróżnienia wierszy/fragmentów, znaczniki i F7/Shift+F7. Odświeżanie podczas edycji bez zmiany treści i Undo. Ctrl + rolka do zoomu; przyspieszona boczna rolka i regulacja 1–8. Minimapa rozmywa lokalny kod zamiast pulpitu. Cztery dodatkowe palety aplikacji/dialogów/składni przy zachowaniu Systemowy/Jasny/Ciemny. Ustawienia mają przewijanie i mieszczą się na mniejszym ekranie. 165/165 testów. Szczegóły: STAGE5.md.

## 0.4.0-dev.1 — 2026-11-06

Etap 4 — TextMate i dwa panele. Gramatyki C#/CSX, XAML/AXAML i MSBuild, Razor/Blazor, TypeScript/JSX/TSX, SCSS i JSONC; jasna/ciemna paleta i wielowierszowe konstrukcje. Oddzielne kursory, zaznaczenia, historia i przewijanie; wspólny tekst/Undo dla tej samej ścieżki, otwieranie w drugim panelu i regulowane proporcje. Aktywny panel steruje paskiem narzędzi i statusem. Opcjonalna synchronizacja przewijania. Ukryte dokumenty nadal chroni zamknięcie karty/aplikacji, a menu pozwala je przywrócić. Naprawione listy ostatnich pozycji na ekranie startowym oraz otwieranie pliku przy prawym kliknięciu. 136/136 testów, kompilacja bez ostrzeżeń. Szczegóły: STAGE4.md.

## 0.3.0-dev.1 — 2026-11-06

Etap 3 — Foldery i sidebar. Otwieranie folderów, doczytywane drzewo, filtrowanie nazw, zachowanie ukrytych buforów, historia nawigacji, menu operacji na plikach, Kosz Windows dla plików/pustych folderów oraz zapis ostatnich plików i folderów. Kompilacja bez ostrzeżeń, 105/105 testów. Szczegóły: STAGE3.md.

## 0.2.0-dev.3 — 2026-11-06

Nakładana minimapa z acrylic/blur i kolorem zastępczym, pełna szerokość edytora, korekta marginesu maksymalizacji oraz szare i łagodniejsze kontury ikon. Sprawdzone natywnie i testami (81/81).

## 0.2.0-dev.2 — 2026-11-06

Wdrożenie 12 poprawek interfejsu: responsywny pasek z ikonami, hamburger po prawej, jedna dolna belka, niższa belka kart, większe paski przewijania, pływająca wyszukiwarka oraz opcjonalna minimapa i znaczniki wyników. Zakres i testy: UI_REFINEMENTS.md.

## 0.2.0-dev.1 — 2026-11-05

Zakończenie etapu 2 — Edytor.

- AvaloniaEdit 11.3.0, oddzielny projekt Noteix.Editor i testy buforów.
- Nowe dokumenty, otwieranie, zapis i Zapisz jako, w tym ścieżki ze spacjami i Unicode oraz argumenty uruchomienia.
- Ochrona niezapisanych zmian przy zamykaniu kart i aplikacji; anulowanie zamknięcia i blokowanie wyjścia po nieudanym zapisie.
- UTF-8 z/bez BOM, UTF-16 LE/BE, Windows-1250, jawne ponowne otwieranie z wybranym kodowaniem i oznaczenie heurystycznego rozpoznania.
- Zachowanie i jawna konwersja CRLF/LF/CR, również dokumentów z mieszanymi zakończeniami.
- Zapis przez plik tymczasowy, sprawdzanie konfliktu z zewnętrznymi zmianami i zachowanie bufora po błędzie.
- Podstawowe kolorowanie 10 formatów, numery linii dla kodu i strategie wcięć.
- Pasek stanu z pozycją kursora, kodowaniem, liniami, językiem i zoomem.
- Szukanie i zamiana z wielkością liter, całymi słowami oraz Regex.
- Czcionka, rozmiar, zawijanie i ustawienie numerów linii zapamiętywane lokalnie.
- Bufory zachowują Undo/Redo i kursor przy zmianie karty; ponowne otwieranie pliku wybiera istniejącą kartę.

## 0.1.0-dev.3 — 2026-11-05

- Dostosowanie ekranu startowego do dostarczonej wizualizacji bez zmiany logo.
- Pastelowa belka i jasna aktywna karta zamiast niebieskiego zaznaczenia; przycisk „+” bezpośrednio obok kart.
- Usunięcie dodatkowego paska pod kartami; ustawienia i informacje o aplikacji w stopce.
- Wyśrodkowane przyciski tworzenia i otwierania z ikonami konturowymi, delikatnym cieniem i stanami hover/focus.
- Spójna granatowa typografia, łagodne tło oraz osobna paleta ciemnego motywu.
- Informacja o dostępności operacji na plikach po kliknięciu kafelka.

## 0.1.0-dev.2 — 2026-11-05

Zakończenie etapu 1 — Fundament.

- Własna belka tytułowa z kolorowymi ikonami okna, przeciąganiem i dwuklikiem.
- Zamykanie i wybieranie kart o osobnej tożsamości; automatyczna karta startowa po zamknięciu ostatniej.
- Skróty dodawania, zamykania i przełączania kart.
- Ustawienia jasnego, ciemnego i systemowego motywu z automatycznym zapisem JSON.
- Okno informacji o aplikacji i link do repozytorium.
- Układ ekranu startowego dostosowujący się do szerokości okna.
- Testy ustawień, kart, skrótów, dialogów oraz logicznych rozmiarów ekranu.

## 0.1.0-dev.1

Początkowy szkielet rozwiązania, ekran startowy, logo, dodawanie kart, zmiana motywu oraz testy ścieżek. Etap 1 nieukończony.
## 0.7.0-rc.5 — 2026-11-19

Cztery uwagi do rc.4. Przycisk aplikacji: logo i nazwa w belce są teraz przyciskiem otwierającym menu (jak Office 2007/2013), menu wysuwa się pod nim od lewej; hamburger z paska narzędzi usunięto. Przezroczystość: we wszystkich oknach jest warstwa acrylic (`ExperimentalAcrylicBorder`, źródło Digger) plus żądanie `Transparent,AcrylicBlur`, belka i powierzchnia strony są mocniej przezroczyste (72% i 86%), przy braku wsparcia systemowego materiał przechodzi w pełne krycie. Belka statusu ma nieprzezroczyste tło `TabSurface` i tekst przesunięty optycznie o 2 px. Ikony paska narzędzi przerysowano: więcej łuków i zaokrągleń, tone barwie akcentu (58% w jasnym, 62% w ciemnym). 230 testów (227 + 3 nowe); 229 przechodzi, jedyna porażka to znany test atrybutu ReadOnly na Linuksie jako root.
## 0.7.0-rc.6 — 2026-11-19

Trzy uwagi do rc.5. Przycisk aplikacji ma teraz wyraźny stan hover i wciśnięty (kolor `AccentSurface`), ponowne kliknięcie zamyka otwarte menu, a do menu doszła pozycja „O aplikacji…” obok „Ustawienia…”; przyciski `ⓘ` i `⚙` usunięto z belki statusu, która zawiera już tylko tekst statusu. Przezroczystość dotyczy wyłącznie belki okna: powierzchnia strony wraca do pełnego krycia, a belka ma mocniejszy materiał acrylic (tint 52%, warstwa materiału 70%) i krycie 62%. Narożniki aktywnej karty są teraz zaokrąglone do wewnątrz — wycięte kolorem belki okna (promień 10 DIP), zamiast wypukłych wypustek na zewnątrz. 231 testów (230 + 1 nowy); 230 przechodzi, jedyna porażka to znany test atrybutu ReadOnly na Linuksie jako root.
## 0.7.0-rc.7 — 2026-11-19

Korekta po weryfikacji zrzutu rc.6. Warstwa `ExperimentalAcrylicBorder` została przeniesiona z powierzchni całego okna do wnętrza wyłącznie belki tytułowej; `HomeSurface` pozostaje całkowicie kryjące. Belka i karty skrócone: wysokość paska tytułu 42→36 DIP, karta 36→29 DIP, promień 12→7; pasek jest niższy, a przycisk sterowania oknem ma wysokość 30 DIP. Przycisk Noteix ma stały niebieski kolor akcentu, białą ikonę pióra i napis, rozmiar 88×28 oraz równe marginesy (4 DIP z każdej strony). Wycięcia przy aktywnej karcie są zmniejszone do 8 DIP i mają krzywą odwróconą, wklęsłą — zaokrąglenie jest skierowane do wewnątrz karty. 232 testy (209 bazowych plus 23 regresje interfejsu); 231 przechodzi, jedyna porażka to znany test atrybutu ReadOnly na Linuksie jako root.
## 0.7.0-rc.8 — 2026-11-19

Korekta do rc.7: przycisk aplikacji używa teraz oryginalnego zasobu `Assets/Noteix.png`; pierwsza karta jest przesunięta bliżej przycisku (kolumna marki 100→92 DIP). Usunięto wycięcia `tabNotch`, które tworzyły „haczyki”; karty mają teraz zwykłe, mniejsze zaokrąglenie górnych narożników (6 DIP). Ciemna paleta „Głębia oceanu” została przygaszona: ciemniejsza belka i powierzchnie, mniej jaskrawy akcent/tekst, spokojniejsze ikony. Materiał acrylic ciemnego motywu ma mocniejszy, ciemny tint. Jasny motyw i pozostałe palety zachowują dotychczasowe wartości. 233 testy rc.8 (232 przechodzi); jedyna porażka to test atrybutu ReadOnly na Linuksie jako root.
## 0.7.0-rc.9 — 2026-11-19

Kolejne dopracowanie: przycisk Noteix ma zaokrąglony wyłącznie lewy górny narożnik (7 DIP); lewy dolny i oba prawe są kanciaste. Zmniejszono odstęp do pierwszej karty. Karty nie mają już „haczyków”; promień górnych narożników to 6 DIP. W ciemnej palecie Ocean przygaszono także kolory składni i tło edytora dopasowano do `CardSurface`/`Ink`. Ustawienia → Wygląd dodaje „Zastosuj motyw” i checkbox restartu okna po zastosowaniu; wybór motywu/palety pozostaje oczekujący do kliknięcia przycisku. Restart odtwarza okno z tym samym ViewModelem i buforami.

## 0.7.0-rc.9 — 2026-11-19

Przycisk Noteix ma promień 7 DIP tylko w lewym górnym narożniku; pozostałe trzy są kanciaste. Pierwsza karta jest bliżej przycisku. Usunięto haczyki kart i zostawiono proste zaokrąglenie górnych narożników 6 DIP. Ciemny Ocean używa stonowanego schematu Dark+ oraz tła edytora dopasowanego do palety. W ustawieniach wyglądu wybór motywu/palety stosuje się przyciskiem „Zastosuj motyw”; checkbox „Uruchom ponownie okno po zastosowaniu motywu” odtwarza okno z zachowaniem ViewModelu i otwartych buforów. Release: 232/233 testy, jedna znana porażka ReadOnly na Linux/root.

## 0.7.0-rc.10 — 2026-11-19

Menu aplikacji: rounded hover dla pozycji, górny lewy narożnik menu prosty i menu przylega do dolnej krawędzi niebieskiego przycisku; podczas otwarcia przycisk przechodzi na ten sam kolor co menu. Zmniejszono prawy padding karty (13→10 DIP łącznie). Dolne narożniki kart mają subtelny zewnętrzny promień 4 DIP. Dodano zamykanie karty środkowym przyciskiem myszy; zamknięcie ostatniej karty zamyka aplikację, a standardowy prompt chroni niezapisane zmiany. W ustawieniach motywu jest jawny „Zastosuj motyw” i opcjonalny restart okna z zachowaniem otwartych buforów.

Testy rc.10: 236 przypadków, 235 przechodzi. Jedyny znany wyjątek to Windows ReadOnly test na Linuksie jako root. Paczka folderowa rc.10; natywne Windows/blur i testy sprzętowe pozostają otwarte.

## 0.7.0-rc.11 — 2026-11-19

Dopasowanie menu: otwiera się 2 DIP w lewo, ma zerową górną/lewą krawędź i łączy się z przyciskiem bez separatora; pozycje hover są zaokrąglone, przy otwartym menu przycisk i popup używają tego samego tła. Karty otrzymały zewnętrzne dolne zaokrąglenie 4 DIP. Środkowy klik zamyka kartę, ostatnia karta zamyka aplikację po standardowej ochronie niezapisanych zmian. Testy Release: 235/236; jedyny znany wyjątek to ReadOnly na Linux/root.
## 0.7.0-rc.12 — 2026-11-19

Menu aplikacji przesunięto o 2 DIP w prawo względem rc.11, aby wyrównać jego lewą krawędź z przyciskiem.

## 0.7.0-rc.13 — 2026-11-20

Menu aplikacji przesunięto o 1 DIP w lewo względem rc.12. Dolne zewnętrzne zaokrąglenia kart zwiększono do 8 DIP i wyraźniej wystają poza krawędź karty, aby nie wyglądały jak wycięcia do środka. Testy Release: 235/236; jedyny znany wyjątek to ReadOnly na Linux/root.

## 0.7.0-rc.14 — 2026-11-20

Dolne narożniki kart rysują teraz zewnętrzne wybrzuszenia (ćwierćokrąg, 8 DIP) jako elementy poza ListBoxem, więc nie są przycinane. Menu aplikacji wyrównano dokładnie do lewej krawędzi przycisku (`HorizontalOffset=0`). Testy Release: 235/236; jedyny znany wyjątek to ReadOnly na Linux/root.

## 0.7.0-rc.15 — 2026-11-20

Dolne narożniki aktywnej karty są wypukłe i skierowane na zewnątrz: dwa ćwierćłuki 8 DIP w `TitleBarPanel`, poza obszarem przycinania listy kart, z 1-DIP zakładką pod kartę (brak szwy przy skalowaniu 125%/150%). Menu aplikacji ma lewą krawędź w tej samej linii co niebieski przycisk (`HorizontalOffset=0`); nowy test porównuje rzeczywiste pozycje ekranowe obu krawędzi. Testy Release: 236/237; jedyny znany wyjątek to ReadOnly na Linux/root.
## 0.7.0-rc.16 — 2026-11-20

Dolne narożniki aktywnej karty odwrócono: łuk jest teraz wklęsły, jak w projekcie referencyjnym — powierzchnia karty spływa „stopką” w pasek narzędzi, a belka tytułu zachowuje zaokrąglony wewnętrzny róg. Geometria `Path` ma 9 × 8 DIP (promień 8 DIP + 1 DIP zakładki pod kartę), nadal poza przycinającym `ListBoxem`. Przycisk aplikacji jest przyklejony do narożnika okna (`Margin=0`, pełna wysokość belki 36 DIP), a menu ma `CornerRadius=0,12,12,0` i `HorizontalOffset=0`, więc lewa krawędź przycisku i menu tworzy jedną prostą linię bez zaokrąglenia w lewym dolnym rogu. Hover nieaktywnej karty znów zaokrągla tylko górne rogi. Nowe testy: `OpenMenuLeftEdgeSitsOnTheApplicationButtonLeftEdge`, kwadratowy lewy dolny róg menu i pozycja przycisku w (0,0). Testy Release: 236/237; jedyny znany wyjątek to ReadOnly na Linux/root.
## 0.7.0-rc.17 — 2026-11-20

Menu aplikacji ma teraz ramkę także z lewej strony (`BorderThickness=1,0,1,1`, kolor `Hairline`). Popup zasłaniał delikatną ramkę okna na wysokości swojego rozwinięcia; 1-DIP krawędź w tym samym miejscu sprawia, że menu wygląda jak przedłużenie ramki okna, a nie jak prostokąt „wycinający” jej fragment. Górna krawędź pozostaje bez ramki, żeby menu łączyło się z przyciskiem w jedną powierzchnię, a lewy dolny róg pozostaje kwadratowy. Test regresji sprawdza nową grubość ramki. Testy Release: 236/237; jedyny znany wyjątek to ReadOnly na Linux/root.
## 0.7.0-rc.18 — 2026-11-20

Lewa krawędź menu ma teraz własny, wyraźniejszy ton ramki (`WindowFrame`: `#B9C3D2` w jasnym, `#46586F` w ciemnym motywie) zamiast bardzo jasnego `Hairline`, więc linia jest realnie widoczna i czyta się jak przedłużenie ramki okna, a nie jak jej brak. Ramka obejmuje lewą, prawą i dolną krawędź menu (górna pozostaje otwarta, żeby menu łączyło się z przyciskiem), a lewy dolny róg pozostaje kwadratowy. Test regresji sprawdza teraz nie tylko grubość, ale i kolor ramki. Testy Release: 236/237; jedyny znany wyjątek to ReadOnly na Linux/root.
## 0.7.0-rc.19 — 2026-11-20

Przycisk aplikacji działa jak przełącznik: drugie naciśnięcie zamyka otwarte menu. Wcześniej „klik poza menu” zamykał popup już przy naciśnięciu, ale to samo naciśnięcie wywoływało potem `Click` przycisku i menu otwierało się ponownie — z punktu widzenia użytkownika przycisk nigdy nie zamykał. Dodano 600-millisekundową blokadę ponownego otwarcia tuż po zamknięciu (`menuClosedAt`), a jawne zamknięcie przez przycisk nadal działa natychmiast. Dwa nowe testy: `ApplicationButtonClosesItsOwnMenu` oraz `PressAfterLightDismissDoesNotReopenTheMenu`. Testy Release: 238/239; jedyny znany wyjątek to ReadOnly na Linux/root.
## 0.7.0-rc.20 — 2026-11-20

Przycisk aplikacji nie ma już stałego kolorowego tła — domyślnie to tylko logo i napis „Noteix” w kolorze tekstu belki. Tło pojawia się na hover (dotychczasowy akcentowy prostokąt z zaokrąglonym lewym górnym rogiem, tekst zmienia się na biały) i po kliknięciu (karta `CardSurface` z ciemnym tekstem, zlana z menu). Kod nie ustawia już `Background`/`Foreground` przycisku ręcznie — cały stan obsługują style i klasa `open`. Zaktualizowano testy `TitleBarBrandIsCompact` i `ApplicationButtonTogglesItsMenu` oraz dodano `ApplicationButtonPaintsOnlyOnHoverAndWhenOpen`. Testy Release: 239/240; jedyny znany wyjątek to ReadOnly na Linux/root.
## 0.7.0-rc.21 — 2026-11-23

Menu aplikacji nie jest już osobnym oknem popupu: jest rysowane w warstwie overlay okna (`Popup.ShouldUseOverlayLayer = true`), więc dzieli z oknem układ współrzędnych DIP. Lewa krawędź menu to teraz fizyczna lewa krawędź okna na każdym DPI i na każdym monitorze — bez zaokrągleń pozycji okna popupu, które przy 125%/150% przesuwały menu o piksel w lewo lub w prawo. Menu nie ma własnej lewej linii (`BorderThickness = 0,0,1,1`); ramkę rysuje okno, więc biegnie ona przez menu jednym ciągiem, bez podwójnej kreski. Wysokość menu jest ograniczona do wysokości okna (przy niskim oknie pojawia się wewnętrzny scroll), bo overlay nie może wyjść poza okno. Zamykanie: wybór pozycji, Escape, klik poza menu, deaktywacja okna; przycisk aplikacji nadal działa jako przełącznik. Nowe testy: hosting w overlay, pozycja `(0, 36)`, brak lewej linii, Escape, klik poza, nawigacja strzałkami, limit wysokości i zamknięcie po wybraniu pozycji. Testy Release: 245/246; jedyny znany wyjątek to ReadOnly na Linux/root.
## 0.7.0-rc.22 — 2026-11-23

Pięć poprawek wyglądu z uwag użytkownika. Dolne wklęsłe narożniki kart zmniejszono o połowę (8 → 4 DIP), a górne zaokrąglenie karty ustawiono na ten sam promień 4 DIP, więc oba końce karty wyglądają identycznie. Przyciski sterowania oknem wypełniają teraz całą wysokość belki (36 DIP) i dochodzą do prawej krawędzi okna; hover jest pełnym prostokątem od góry do dołu belki, bez wciętego kwadratu, a glify są dokładnie wyśrodkowane (44 × 36, środek 22 × 18). Zamknięcie karty przesunięto w prawo: kwadrat 25 × 25 ma równe 4-DIP odstępy od góry, dołu i prawej krawędzi karty; zamiast tła hover powiększa krzyżyk o 12% i pogrubia kreskę (1,3 → 1,5). Karty są teraz dosłownie obok siebie — poziomy margines elementu wynosi 0, a 3-DIP wcięcie przeniesiono na listę, więc hover nie zostawia paska belki między kartami. Menu aplikacji ma stałą szerokość 434 DIP (5% więcej niż naturalne 413 DIP), a margines pozycji menu jest stały, więc najechanie na najdłuższą pozycję nie rozszerza już panelu. Doszły testy: sąsiedztwo kart bez szczeliny, równe wcięcie i hover krzyżyka, pełna wysokość i wyśrodkowanie przycisków okna oraz stała szerokość menu. Testy Release: 249/250; jedyny znany wyjątek to ReadOnly na Linux/root.
## 0.7.0-rc.23 — 2026-12-05

Migracja do uniwersalnego standardu projektowego. Dodano `AGENTS.md`, `Project.md`, `Release.md`, `Structure.md`, `Github.md`, `Design.md` i `START-PROJECT.prompt.md`; uzupełniono `Project.md` o tożsamość, scope, technologię, platformy, etapy, kryteria akceptacji i odchylenia. Przeniesiono `scripts/` do `tools/` (aktualizacja odwołań w README i STAGE7). Pakiet developerski zmienił układ: EXE i pliki runtime w root paczki, bez wrapper `App/` i bez ZIP, zgodnie ze Structure.md; DLL pozostają obok EXE, bo .NET host sondruje katalog aplikacji. Zasoby są kompilowane w assembly, więc brak podfolderów `assets/`/`lib/`/`lang/`. Odświeżono ikony aplikacji z nowego zestawu (`Assets/Noteix.ico/png`, root `icon.png`/`favicon.ico`) i zaktualizowano ikonę projektu w OpenCode. Odświeżono zrzuty w `docs/screenshots` (nowa ikona). Aktualizacja manifestu i sum SHA-256. Testy Release: 249/250; jeden test atrybutu ReadOnly na Linux/root.
## 0.7.0-rc.24 — 2026-12-25

Nowe funkcje i porządki. Wyszukiwanie w plikach projektu (`Ctrl+Shift+F`): panel w sidebarze, wyniki pogrupowane po plikach z numerem linii i podglądem, opcje wielkości liter / całych słów / regex, maski include/exclude, anulowanie, uwzględnianie niezapisanych buforów, pomijanie `bin`, `obj`, `.git`, `node_modules` i plików binarnych. Produktywność edytora: przełączanie komentarzy (`Ctrl+/`), duplikowanie wiersza (`Ctrl+Shift+D`), przesuwanie wierszy (`Alt+↑/↓`), auto-wcięcie po Enter, podświetlanie pasujących nawiasów. Drag & Drop plików i folderów na okno, zmiana kolejności kart przeciąganiem oraz `Zapisz wszystkie` (`Ctrl+Alt+S`). Nowe ustawienia edytora: prowadnice wcięć (domyślnie włączone), białe znaki (domyślnie wyłączone) i trim końcowych spacji przy zapisie (domyślnie wyłączony). Poziomy podział paneli z zapisem orientacji w sesji. 1.0 jest wydaniem Windows-only; Linux planowany w przyszłości. Testy Release: 257/258 (wyjątek ReadOnly na Linux/root).
