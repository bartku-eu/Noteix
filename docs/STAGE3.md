# Etap 3 — Foldery i sidebar

Wersja 0.3.0-dev.1, 2026-11-06. Windows framework-dependent, .NET 10.

## Zrealizowano

Otwieranie zwykłych folderów z ekranu startowego, Ctrl+Shift+O, menu oraz argumentów uruchomienia. Jedna karta oznacza projekt, bez kart plików wewnątrz. Sidebar z drzewem, filtrowaniem nazw również w podfolderach, ikonami typów, aktywnym zaznaczeniem, wskaźnikami zmian, odświeżaniem i separatorem szerokości. Prostą etykietę aktywnego pliku pokazuje nagłówek edytora w projekcie.

Wybór pliku zachowuje wcześniejszy bufor i Undo/Redo bez pytania o zapis. Wstecz/Dalej przełącza dokumenty. Wspólne pliki są współdzielone między projektem i kartą pojedynczego pliku. Zamknięcie projektu/aplikacji chroni także zmienione bufory, które nie są aktualnie widoczne.

Menu pliku i wolnego obszaru umożliwia tworzenie pliku lub folderu, zmianę nazwy pliku, kopiowanie ścieżki, otwarcie Eksploratora, wyświetlenie właściwości, odświeżenie i przenoszenie do Kosza Windows. Nowe pliki są puste; rozszerzenie wybiera użytkownik w nazwie. Zapisane listy ostatnich plików i folderów działają na stronie startowej.

## Bezpieczeństwo i ograniczenia

- Tworzenie i zmiana nazwy nie nadpisują istniejących plików. Nazwy nie mogą zawierać ścieżek ani wychodzić poza korzeń projektu.
- Dowiązania i punkty reparse nie są obsługiwane: są pomijane podczas listowania, a operacje przez takie ścieżki blokowane. Dotyczy to także niektórych specjalnych obiektów systemowych/chmurowych.
- Usuwanie wymaga zatwierdzenia; dla zmienionego dokumentu działa wcześniej ochrona Zapisz / Nie zapisuj / Anuluj. Po powodzeniu bufor usuniętego pliku zostaje zamknięty u wszystkich właścicieli. Niepowodzenie nie usuwa bufora z pamięci.
- Foldery muszą być puste. Nie implementowano rekurencyjnego kasowania ani zmiany nazw folderów. Kosz zaimplementowano wyłącznie dla Windows development.
- Drzewo nie obserwuje jeszcze zmian zewnętrznych automatycznie. Po zmianach w innych programach użyj odświeżenia. Może ono zwinąć rozwinięte gałęzie.
- Filtr zwraca do 500 plików / odwiedza do 20000 katalogów, sygnalizując ograniczenie. Operacje doczytywania i filtrowania są asynchroniczne.
- Bufory projektu pozostają w pamięci do zamknięcia przestrzeni; nie ma jeszcze sesji, odzyskiwania ani automatycznego usuwania rzadko używanych buforów.
- Nie implementowano kopiowania/wklejania plików w drzewie ani otwierania w drugim panelu; panel jest zakresem etapu 4.

## Weryfikacja

Kompilacja: 0 błędów i 0 ostrzeżeń. 105 testów: 86 Core/integracja oraz 19 Editor, wszystkie zaliczone.

Nowe przypadki obejmują sortowanie drzewa, odrzucanie niepoprawnych nazw i ścieżek poza korzeniem, tworzenie bez nadpisywania, zmianę nazwy Unicode z zachowaniem danych, odrzucenie kolizji, filtr podfolderów/limity/anulowanie, historię i obcinanie przyszłej gałęzi. Testy okna sprawdzają przekształcenie karty startowej w projekt, sidebar i pusty stan, przełączanie bez kolejnych kart, wskaźniki zmian, Undo, Wstecz/Dalej, wspólny bufor, ochronę ukrytego bufora przy zamykaniu projektu/aplikacji, doczytywanie dzieci, szybkie zmiany filtra i trwałe ostatnie ścieżki.

W natywnej aplikacji użyto oddzielnego folderu tymczasowego „Strona WWW”. Potwierdzono otwarcie przez argument, drzewo, otwarcie HTML, wpisanie zmiany, przełączenie do CSS bez dialogu i dodatkowej karty, powrót Wstecz do niezapisanego HTML oraz zapis. Rozwinięto podfolder assets, przefiltrowano listę po css, obejrzano poprawne menu pliku i otwarto/anulowano dialog zmiany nazwy. Nie wykonano ręcznej operacji Kosza ani pełnej próby wszystkich dialogów; logika tworzenia/zmiany nazwy jest zweryfikowana testami Core. Nie deklarujemy weryfikacji Surface, dotyku ani wszystkich ustawień DPI.

Po tej próbie ukryto pusty edytor/minimapę przed wyborem pliku, dopracowano wygląd wyłączonych przycisków i zachowano nagłówek dokumentu tylko dla projektu. Końcową kompilację i testy uruchomiono ponownie.
