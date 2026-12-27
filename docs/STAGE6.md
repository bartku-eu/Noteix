# Etap 6 — 0.6.0-dev.1

Data: 2026-11-07. Windows, .NET 10, Avalonia 11.3.22 / AvaloniaEdit 11.3.0.

## Sesje i kopie odzyskiwania

Sesja zachowuje karty i foldery, ukryte dokumenty, aktywny panel, podział i proporcje, sidebar, historię plików, niezależne kursory/zaznaczenia/offsety oraz flagi porównania i synchronizacji. Oryginalne pliki pozostają zapisywane przez Zapisz/Zapisz jako. Zmienione i nienazwane bufory otrzymują lokalną kopię tekstu co około 2 s po zmianach. Okno po awarii proponuje przywrócenie; pominięta kopia zostaje zachowana. Z argumentami ścieżek pomija się zwykłe przywrócenie czystej sesji, ale nadal można odzyskać tekst po awarii.

Magazyn `%LOCALAPPDATA%/Noteix/sessions` używa osobnych identyfikatorów okien i blokad `.lock`. Aktywna instancja nie jest oferowana do odzyskania przez drugą. Atomiczny zapis z Flush(true), wersja formatu, SHA-256 i `.bak` chronią spójność; błędna główna kopia może zostać zastąpiona odczytem poprzedniej. Nieczytelne kopie są zgłaszane raz, a następnie przenoszone do `archive/unreadable` (pozostają na dysku, ale nie są już raportowane). Wykorzystane kopie przechodzą do `archive` dopiero po udanym nowym zapisie. W katalogu głównym pozostaje kilka najnowszych czystych sesji i nieprzywrócone kopie; archiwum nie jest automatycznie usuwane. Ustawienia umożliwiają wybór dostępnej nieprzywróconej kopii.

Przywrócenie nie nadpisuje dysku. Zewnętrzna zmiana oryginału jest oznaczana, a stary fingerprint nadal blokuje niebezpieczny zapis. Jeśli ta sama ścieżka jest już otwarta z innym tekstem, odzyskany tekst pojawia się jako osobny dokument bez nazwy. Jawne Nie zapisuj przy zakończonym zamykaniu usuwa zmiany z następnej sesji; anulowanie późniejszego dialogu pozostawia wszystkie bufory w kopiach odzyskiwania. Ręczne kodowanie UTF-16 bez BOM jest odtwarzane zarówno dla czystego, jak i zmienionego dokumentu.

Kopie zawierają zwykły lokalny tekst, nie są szyfrowanym magazynem. Limit pojedynczej sesji wynosi 64 MB po serializacji. Nieudany lub zbyt duży zapis kopii zgłaszany jest w widocznym pasku; wcześniejsza poprawna kopia pozostaje dostępna.

## Monitor plików

Zdarzenia katalogów są scalane, a sprawdzenie przy aktywacji i co 5 s uzupełnia ewentualnie pominięte sygnały. Niezmienione stemple są pomijane podczas okresowej kontroli; faktyczna zmiana jest sprawdzana hashem. Czystemu buforowi można automatycznie wczytać nową wersję, zachowując niezależne pozycje obu paneli. Bufora z własnymi zmianami nie nadpisujemy. Widoczny komunikat proponuje ponowne otwarcie lub zapis kopii. Usunięcie/przeniesienie pozostawia tekst w edytorze i wymaga decyzji przy zamykaniu, również gdy użytkownik wcześniej nie zmienił tekstu. Własny zapis nie jest traktowany jako obca zmiana. Sesje, kopie i monitor można wyłączyć niezależnie w ustawieniach.

## Interfejs i podział menu

Nowe uchwyty przewijania są zaokrąglone, mają stały obszar 18 DIP i pojawiają się podczas rolki/przewijania lub po zbliżeniu do krawędzi. Zanik po bezczynności nie zmienia rozmiaru edytora. Uchwyt jest dostępny do przeciągania; w czasie chwytania pozostaje widoczny.

Większe trójkąty w lewo/prawo obsługują historię plików aktywnego panelu (Alt+←/→), z separatorem przed edycją. Górny pasek ma wycentrowane obiekty, a dolny status wyrównane teksty i kontrolki. SettingsWindow ma własną belkę, maksymalizację, przenoszenie i zamknięcie oraz trzy sekcje z przewijaniem.

Hamburger: pliki/foldery, sidebar, podział, porównanie, synchronizacja, dokumenty bieżącej karty, przejście do wiersza i zoom. Ustawienia: motyw/paleta, czcionka, rozmiar, zawijanie, numery linii, minimapa, rolka, sesje, odzyskiwanie i monitor. Skróty edycji nadal działają na aktywnym panelu.

## Weryfikacja

Kompilacja Debug bez błędów i ostrzeżeń. 193/193 testów: 151 Core/integracja oraz 42 Editor.

- Magazyn: Unicode, integralność, uszkodzona główna kopia i fallback `.bak`, nieobsługiwana wersja, nieczytelne kopie zachowane z raportem, aktywne instancje, serializacja równoczesnych zapisów, archiwizacja i rzeczywiste zdarzenie FileSystemWatcher.
- Sesje: zwykły restart z folderem i dwoma widokami jednego bufora, niezależne pozycje, ukryte/nienazwane dokumenty, startowy dialog odzyskiwania i archiwizacja dopiero po zapisie, zachowanie dwóch wersji przy istniejącym dirty buforze, jawne kodowanie bez BOM.
- Ochrona: czyste odświeżenie z pozycjami, zewnętrzna zmiana dirty bufora, zablokowany zapis konfliktowy, usunięcie, ochrona czystego usuniętego pliku przy wyjściu, niezależne wyłączenie opcji, anulowane zamknięcie po wcześniejszym Nie zapisuj i prawidłowe pominięcie jawnie odrzuconego tekstu przy normalnym wyjściu.
- Bufor: 1500 deterministycznych edycji/Undo z porównaniem przyrostowych liczników do pełnego rozpoznawania CR/LF/CRLF; odtwarzanie bazy tekstu i kodowania.
- UI: ujawnienie i fade po rolce, ujawnienie przy krawędzi i stała szerokość, własny chrome ustawień, zapis preferencji edytora, wycentrowanie elementów toolbaru/statusu i większe ikony. Ustawienia sprawdzono w logicznych rozmiarach 340×280, 480×360, 640×400 i 900×700; pozostają wcześniejsze testy viewportów odpowiadających 100/125/150/200%.

Natywna próba Windows na własnych plikach tymczasowych: obejrzano wszystkie sekcje nowego okna ustawień, trójkąty, wyrównanie statusu i nowy uchwyt pojawiający się podczas rolki. Wpisano niezapisany komentarz, potwierdzono gotową kopię na dysku, przerwano wyłącznie własny próbny proces i uruchomiono ponownie. Wybranie Przywróć odtworzyło komentarz, folder i kursor. Następnie zapisano tekst i potwierdzono go na dysku, dodano zmianę poza Noteix i zobaczono ją po automatycznym odświeżeniu. Próba zakończona bez niezapisanych dokumentów; jej sesję zarchiwizowano, aby nie otwierała folderu QA użytkownikowi.

Krótki pomiar samego bufora, bez UI/TextMate: 1000 dopisań do dokumentu 2 mln znaków — około 7 ms i 932 KiB alokacji w tej próbie. To nie jest pomiar całej aplikacji ani gwarancja czasu dla wszystkich operacji. Liczniki końców linii są lokalne, a pełną równość treści nadal sprawdzamy, gdy długości są równe.

## Granice przed RC

Fizycznego Surface Go 2, dotyku, przenoszenia między monitorami i pełnej macierzy natywnego DPI nie zweryfikowano. Logiczne rozmiary tego nie zastępują. Pozostają sprzętowa próba MX Master 4 i dłuższy test stabilności/zużycia pamięci przed RC.

Odzyskiwanie jest okresową kopią: ostatnie zmiany od poprzedniego udanego zapisu mogą nie przetrwać awarii. Nie gwarantuje odzyskania po awarii dysku lub utracie zasilania. Po restarcie nie przywracamy historii Undo, wyszukiwarki ani indywidualnego zoomu panelu; tekst, baza dirty state i pozycje są zachowane. Pliki niedostępne podczas odtwarzania pozostawiają komunikat i niezużytą poprzednią kopię. Watcher nie rozwiązuje aliasów hardlink/symlink ani blokad transakcyjnych między procesami; kontrola fingerprintu przy zapisie pozostaje niezależna. Przy dużych plikach zmiana o tej samej długości nadal wymaga porównania z bazą, a serializacja dużej sesji może kosztować pamięć i czas.

Nie przygotowano instalatora, Linux ani wariantu self-contained. Następny etap to Windows framework-dependent RC po weryfikacji sprzętowej.
