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
