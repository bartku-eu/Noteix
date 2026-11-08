# Changelog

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
