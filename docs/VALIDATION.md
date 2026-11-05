# Weryfikacja 0.1.0-dev.3

Data: 2026-11-05. Windows 11, .NET SDK 10.0.403. Build Debug framework-dependent, net10.0.

## Automatyczne testy

21 przypadków: 21 zaliczonych, 0 niezaliczonych.

- Rozpoznawanie ścieżek (w tym Unicode i spacje) oraz brakującej ścieżki.
- Tożsamość kart o tej samej nazwie, zamykanie aktywnej i nieaktywnej karty oraz ostatniej karty.
- Zapis i ponowny odczyt wszystkich trzech motywów, zastępowanie istniejących ustawień, brak pliku i niepoprawny JSON.
- Skróty dodawania, przełączania i zamykania kart w uruchomionym oknie headless.
- Zastosowanie motywu przez okno ustawień i przywrócenie go po utworzeniu nowego okna.
- Widoczność kontrolek okna przy 21 kartach i logicznych rozmiarach odpowiadających ekranowi 1280x800 ze skalowaniem 100%, 125%, 150% i 200%.
- Poprawna wersja w oknie „O aplikacji”.

Testy logicznych rozmiarów nie emulują natywnego renderowania DPI systemu Windows.

## Sprawdzenie natywnego interfejsu

W wersji dev.3 uruchomiono aplikację i porównano ekran startowy z dostarczoną makietą. Potwierdzono jasną aktywną kartę, sąsiadujący przycisk dodawania, pastelową belkę, usunięcie dodatkowego paska, wyśrodkowane kafelki z ikonami konturowymi i przyciski ustawień w stopce. Logo zachowano. Ponownie uruchomiono istniejący komplet 21 testów.

Weryfikacja funkcjonalna fundamentu wykonana w wersji dev.2:

Uruchomiono i obejrzano ekran startowy, dodano i zamknięto kartę, otwarto ustawienia i okno „O aplikacji”. Sprawdzono maksymalizację przyciskiem oraz przywrócenie dwuklikiem belki. Zmniejszono okno do około 623x523: kafelki zawijają się, pojawia się pionowe przewijanie, kontrolki belki pozostają dostępne. Sprawdzono zamknięcie aplikacji.

## Pozostałe ograniczenia

Fizyczny Surface Go 2 i dotyk nie były testowane. Natywne renderowanie przy wszystkich czterech ustawieniach DPI, przeciąganie między monitorami oraz obsługa gestów wymagają późniejszej weryfikacji. Bieżące testy nie obejmują edycji, plików, sesji ani splitu, które są zakresem następnych etapów.
