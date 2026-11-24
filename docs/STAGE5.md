# Etap 5 — 0.5.0-dev.1

Data: 2026-11-06. Windows, .NET 10, Avalonia 11.3.22 / AvaloniaEdit 11.3.0. Nowa zależność: [DiffPlex 1.9.0](https://www.nuget.org/packages/DiffPlex/1.9.0).

## Porównywanie

Przycisk paska i pozycja menu otwierają wybór dwóch otwartych dokumentów lub plików z dysku. Otwarty dokument jest porównywany z aktualną zawartością, włącznie z niezapisanymi zmianami. Anulowanie wyboru i nieudany odczyt nie zastępują paneli. Oba dokumenty są pokazywane w istniejącym podziale, z ochroną buforów i wspólną historią Undo dla tej samej ścieżki.

Wyróżnienia: zielone dodania po prawej, czerwone usunięcia po lewej, złote zmienione wiersze. Mocniejsze tło wskazuje fragment od pierwszego do ostatniego zmienionego znaku w parze wierszy. Po drugiej stronie pustego zakresu widać linię miejsca wstawienia/usunięcia. Miniaturowe znaczniki różnic i wyszukiwania są oddzielne. Pasek pokazuje liczbę grup i zakresów wierszy po obu stronach. F7/Shift+F7 oraz strzałki przechodzą po grupach, z zawijaniem. Zamknięcie paska zachowuje dokumenty.

Edycja odświeża wynik po 220 ms. Nieaktualny wynik jest odrzucany po zmianie treści, dokumentów lub przestrzeni. Jeden przebieg DiffPlex naraz ogranicza równoległe obciążenie. Normalizacja CR/LF/CRLF dotyczy tylko porównania; zmiana samych zakończeń linii jest raportowana oddzielnie. Spacje, wielkość liter i końcowy nowy wiersz pozostają znaczące.

## Mysz

- Ctrl + pionowa rolka: zoom pod wskaźnikiem co 10%, 50–250%, ułamkowe sygnały akumulowane. Pionowy scroll jest wtedy zatrzymany; drugi panel zachowuje swój zoom.
- Pozioma rolka: większy krok i regulacja w ustawieniach 1–8 (domyślnie 3). Zmiana nie przesuwa pionowej pozycji dokumentu. Zwykła pionowa rolka nadal działa standardowo.
- Brak zależności od oprogramowania Logitech i brak zmian ustawień systemu/sterownika. Tempo rzeczywistej MX Master 4 trzeba potwierdzić na urządzeniu użytkownika; testy sprawdzają zdarzenia poziome i ich mnożnik.

## Minimapa i palety

Minimapa korzysta z lokalnej zawartości TextEditor. VisualBrush pobiera odpowiadający obszar pod nakładką, BlurEffect go rozmywa, a półprzezroczysty tint zachowuje czytelność minimapy. Nie korzysta z acrylic/Digger ani pulpitu. Obsługa przewijania, kliknięcia i zmiany położenia przy wyszukiwaniu pozostaje dostępna.

Do palety Klasycznej dodano Grafit, Głębię oceanu, Śliwkowy zmierzch i Piaskową. Niezależnie pozostaje Systemowy/Jasny/Ciemny. Wszystkie palety mają wariant jasny i ciemny, zmieniają zasoby aplikacji/dialogów i schemat TextMate; wybór zapisuje się w ustawieniach. Starsze pliki ustawień pozostają zgodne. Okno ustawień obsługuje przewijanie i zmianę rozmiaru, a początkowy rozmiar dialogów uwzględnia obszar roboczy ekranu.

## Weryfikacja

Kompilacja Debug: bez błędów i ostrzeżeń. 165/165 testów: 125 Core/integracja, 40 Editor.

- Logika różnic: identyczne i puste dokumenty, dodania/usunięcia/zmiany, separacja grup, whitespace/case/ostatni newline, zakończenia linii, Unicode bez dzielenia surrogate pairs. 100 deterministycznych par losowych odtwarza prawy dokument na podstawie zakresów różnic. Limity odrzucają nadmierny rozmiar przed obliczeniem.
- Integracja: wyróżnienia, F7 i zawijanie nawigacji, aktualizacja po edycji/Undo, odrzucanie starych wyników przy przełączeniu przestrzeni, wspólny bufor, zamknięcie panelu, przekroczenie limitu, brak resetu nawigacji przy aktywacji drugiego panelu, anulowanie wyboru i porównanie niezapisanych dokumentów z dialogu.
- Zdarzenia rolki: zoom właściwego panelu i granice 50/250, ułamkowe delty, brak pionowego scrolla przy Ctrl, tempo poziomego scrolla 1×/3×, kierunek i działający pionowy scroll bez Ctrl.
- Pięć palet: zachowanie ustawień, oba warianty, aktualizacja obu paneli i dialogu, zmiana czułości w ustawieniach oraz sanitizacja starych/nieprawidłowych danych. Minimapa wskazuje własny edytor i nie ma kontrolki acrylic.

Natywna próba Windows: własny folder z Before.cs/After.cs, otwarcie drugiego panelu, zatwierdzenie wyboru dokumentów, widoczne złote zmiany i zielone dodania, znaczniki oraz nawigacja F7. Potwierdzono rozmyty komentarz z edytora pod minimapą, bez tapety pulpitu. Obejrzano listę palet i regulację rolki w ustawieniach. Działanie zmiany palet i zapisu ustawień potwierdzono testami automatycznymi. Nie zmieniano treści plików użytkownika.

## Granice

Porównanie jest tekstowe i nie jest scalaniem ani analizą semantyczną. Nie dodaje sztucznych pustych wierszy dla wyrównania; nawigacja przenosi oba widoki do odpowiedniej grupy. Limit pierwszej wersji wynosi 1 milion znaków i 10000 wierszy na dokument. Trwającego przebiegu DiffPlex nie przerywamy wewnątrz biblioteki — anulowane wyniki nie trafiają do UI. Nie przeprowadzono wielogodzinnego testu obciążeniowego ani sprzętowej próby MX Master 4 i wszystkich wariantów DPI/dotyku. Sesje, odzyskiwanie i aktywne monitorowanie dysku pozostają etapem 6.
