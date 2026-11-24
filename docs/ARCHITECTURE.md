# Architektura

## Warstwy

- **Noteix.Core**: niezależne od UI ustawienia, kodowania/BOM, rozpoznawanie i konwersja zakończeń linii, odczyt/zapis plików, fingerprinty danych oraz wyszukiwanie i zamiana.
- **Noteix.Editor**: bufor dokumentu AvaloniaEdit, historia Undo/Redo, stan modyfikacji, bazowa treść po zapisie, model panelu z własną historią i pozycjami kursora/przewijania, rejestr buforów według pełnej ścieżki i gramatyki składni dla obu motywów.
- **Noteix.Desktop**: Avalonia, modele przestrzeni roboczych, widoki, systemowe okna plików, dialogi ochrony danych i skróty klawiaturowe. DocumentPane prezentuje aktywny bufor; wybór innej karty podłącza istniejący TextDocument bez zerowania Undo.
- **Noteix.Platform** zostanie wydzielony, kiedy pojawią się właściwe funkcje integracji systemowej. Obecnie nie ma rejestracji skojarzeń ani zmian rejestru.

## Przestrzenie robocze

Karta ma osobną tożsamość niezależnie od nazwy. Ekran startowy przekształca się w kartę dokumentu. Kolejny plik otwarty podczas pracy z pojedynczym plikiem otrzymuje własną przestrzeń. Ponowne otwarcie tego samego pliku aktywuje istniejący bufor i kartę. Karta folderu i karta podzielona zastępują dokument w aktywnym panelu, bez zagnieżdżonych kart plików.

DocumentRegistry używa pełnej ścieżki i porównania bez uwzględniania wielkości liter na Windows. Nie rozwiązuje jeszcze aliasów wynikających z dowiązań symbolicznych i hardlinków.

## Odczyt i zapis

TextCodec rozpoznaje BOM UTF-8 i UTF-16, a bez BOM próbuje ścisłego UTF-8, po czym Windows-1250. Rozpoznanie bez BOM jest oznaczane jako heurystyczne. Jawny wybór kodowania pozwala ponownie odczytać plik, również UTF-16 bez BOM. Nieprawidłowe sekwencje i znaki niemożliwe do zapisania w wybranym kodowaniu powodują błąd zamiast cichej utraty danych. UTF-32 i dane zawierające NUL są odrzucane.

Oryginalna treść, w tym mieszane zakończenia linii, nie jest normalizowana przy zwykłym zapisie. Konwersja linii jest jawną, odwracalną operacją edycji.

TextFileStore porównuje SHA-256 z danymi przy odczycie, zapisuje obok pliku docelowego tymczasowy plik, opróżnia bufory i ponownie sprawdza fingerprint. Dla istniejącego pliku używa File.Replace; nowy plik przenosi bez nadpisywania. Nieudany zapis nie zmienia bazowej treści bufora ani jego ścieżki. Odczyt/zapis dyskowy jest asynchroniczny; w trakcie operacji plikowych edytor jest tylko do odczytu. Zapis migawki nie usuwa stanu modyfikacji późniejszych zmian.

Dwa sprawdzenia fingerprintu wykrywają typowe konflikty, ale nie stanowią transakcji z innymi procesami: pozostaje krótki wyścig między ostatnim sprawdzeniem i zastąpieniem pliku. Nie ma jeszcze aktywnego watchera ani mechanizmu odzyskiwania po awarii; są zaplanowane na etap 6.

## Ochrona zmian

Zamknięcie karty, aplikacji i ponowne odczytanie dokumentu przechodzą przez dialog Zapisz / Nie zapisuj / Anuluj. Zamknięcie dialogu krzyżykiem i Escape oznaczają anulowanie. Nieudany zapis lub konflikt pozostawia kartę i niezapisany tekst. Zapisz jako wymaga osobnego potwierdzenia zastąpienia istniejącego pliku; nie pozwala zastąpić bufora innej otwartej karty.

## Edytor i zależności

Avalonia 11.3.22 z AvaloniaEdit 11.3.0, CommunityToolkit.Mvvm 8.2.1. Wybrana wersja [AvaloniaEdit](https://www.nuget.org/packages/Avalonia.AvaloniaEdit/11.3.0) wymaga Avalonia >=11.0.0 i została zweryfikowana kompilacją i testami z 11.3.22. Nie migrujemy teraz do linii Avalonia 12.

Kolorowanie wykorzystuje AvaloniaEdit.TextMate 11.3.0 / TextMateSharp.Grammars 1.0.65 i palety Light+/Dark+. SyntaxCatalog mapuje rozszerzenie przez identyfikator języka (ważne dla TSX/JSONC); pliki XAML i MSBuild korzystają z XML. NoteixGrammarOptions uzupełnia regułę bloków Razor o @code/@functions oraz prawidłowe klamry. XamlMarkupColorizer wyróżnia nazwy markup extensions i typowe nazwane argumenty. Instalacja TextMate należy do DocumentPane, aktualizuje gramatykę po zmianie ścieżki i jest zwalniana przy zamknięciu okna. To kolorowanie składni, bez IntelliSense i semantycznej analizy projektu. C# korzysta ze strategii wcięć AvaloniaEdit; inne formaty zachowują bazowe wcięcia.

Wyszukiwanie obsługuje tekst dosłowny, całe słowa, wielkość liter i Regex z limitem 500 ms. Zamiana wszystkich wyników jest pojedynczą operacją Undo. Treść dopasowań regex jest obliczana w kontekście całego dokumentu, dzięki czemu działają kotwice i lookbehind.

## Ustawienia i testy

SettingsStore odczytuje JSON z wartościami domyślnymi dla brakujących/niepoprawnych danych. Zapisuje przez plik tymczasowy. Ustawienia edytora obejmują czcionkę, rozmiar, zawijanie oraz opcjonalne globalne nadpisanie numerów linii. Bez nadpisania numery są włączane dla kodu i wyłączane dla TXT/LOG. Zoom jest bieżącym stanem widoku.

Wersja pochodzi z Directory.Build.props. Testy Core obejmują także integrację okna na Avalonia.Headless; testy Editor dotyczą buforów i kolorowania. Testy okna mają osobne magazyny ustawień i tymczasowe dokumenty, nie korzystają z danych użytkownika.


## Etap 3 — przestrzenie folderów

HomeWorkspaceViewModel rozróżnia stronę startową, pojedynczy plik i folder. Folder zachowuje zbiór odwiedzonych DocumentBuffer, a aktywny Buffer jest tylko wyborem do prezentacji. AllBuffers obejmuje także dokumenty ukryte. Zamknięcie ostatniego właściciela wymaga ochrony jego zmienionych dokumentów; zamknięcie jednego z kilku właścicieli nie usuwa wspólnego bufora. Zamknięcie aplikacji sprawdza sumę wszystkich buforów, bez duplikatów.

FolderNode doczytuje dzieci asynchronicznie. FolderFiles w Core odpowiada za listowanie, filtr, walidację nazw i granic folderu oraz tworzenie i zmianę nazwy pliku bez nadpisywania celu. Wyszukiwanie w podfolderach ma anulowanie, limit 500 wyników i 20000 odwiedzonych katalogów. Dowiązania/reparse points są pomijane i operacje przez nie blokowane. Operacje eksploratora, schowka i Kosza są w Desktop, bez zależności platformowych w Core.

NavigationHistory<T> przechowuje do 200 odwiedzin buforów, ma oddzielny kursor Wstecz/Dalej i obcina przyszłą gałąź po nowej wizycie. Nie jest historią zmian tekstu. Rename relokuje współdzielony bufor bez uznawania zmian za zapisane. Ręczny ponowny odczyt aktualizuje istniejący bufor, aby pozostali właściciele nie zostali z niezależnymi kopiami.

Ostatnie ścieżki są częścią AppSettings (po 10), nie stanowią przywracania sesji. Drzewo odświeża się na żądanie i po operacjach w aplikacji; nie ma jeszcze watchera zmian zewnętrznych. Odświeżenie odbudowuje węzły i może zwinąć rozwinięte podfoldery.

## Etap 4 — stan paneli

Każda przestrzeń ma LeftPanel/RightPanel i wybór ActivePanel. EditorPanel przechowuje osobną NavigationHistory i EditorViewState dla każdego odwiedzonego bufora (kursor, kierunek zaznaczenia, poziomy/pionowy offset). DocumentBuffer nadal jest pojedynczym źródłem tekstu, dirty state, kodowania i wspólnej historii Undo/Redo. Przy podziale jeden TextDocument może jednocześnie należeć do obu edytorów. Zamknięcie panelu zatrzymuje jego dokumenty w zbiorze właściciela; menu dokumentów umożliwia ponowne pokazanie także pliku bez nazwy.

MainWindow kieruje zapis, wyszukiwanie, edycję, zoom i status do ActiveView. Zapis chroni wszystkie widoki na czas operacji. Stany i proporcje paneli zachowują się podczas przełączania kart, ale nie są jeszcze zapisywane jako sesja na dysk. Synchronizacja wylicza względny pionowy offset i blokuje wzajemną rekurencję; kliknięcie i kółko myszy wskazują panel źródłowy. Przywracanie offsetu używa ScrollViewer.Offset po układzie, ponieważ metody ScrollToVerticalOffset/ScrollToHorizontalOffset w AvaloniaEdit 11.3.0 są puste.

## Etap 5 — porównywanie

TextComparison w Core używa DiffPlex 1.9.0 z jawnym podziałem CR/LF/CRLF na wiersze. Zakończenia linii są normalizowane wyłącznie w migawce porównania; oryginalne bufory pozostają bez zmian. Końcowy pusty wiersz, spacje i wielkość liter są znaczące. Grupy różnic mapują zakresy obu dokumentów. Zmienione wiersze wyznaczają mocniejszy fragment przez wspólny prefiks/sufiks, z ochroną granic par UTF-16.

Porównywanie w MainWindow.Comparison operuje na migawkach aktualnych buforów, z opóźnieniem 220 ms. Globalny SemaphoreSlim dopuszcza jeden przebieg DiffPlex naraz. Zmiana dokumentu/treści/przestrzeni/trybu anuluje oczekujące obliczenie i odrzuca nieaktualne wyniki; samo uruchomione obliczenie biblioteki nie jest przerywane w środku. Limity 1000000 znaków i 10000 wierszy ograniczają zakres tej pierwszej wersji. DifferenceRenderer rysuje tylko widoczne linie i wyróżniony zakres; znaczniki minimapy mają osobne dane od wyników wyszukiwania. Klamra zerowego zakresu w drugim panelu otrzymuje poziomą linię zamiast sztucznie wstawianego tekstu.

Wybór dokumentów nie rejestruje odczytanych plików ani nie zmienia paneli przed zatwierdzeniem i poprawnym odczytem obu plików. Otwarty dokument jest wybierany ze wspólnego rejestru; porównanie nie zeruje Undo i nie wymusza zapisu. Zamknięcie panelu kończy jego tryb porównania, zachowując istniejącą ochronę wszystkich buforów.

## Wygląd i wejście myszy

AppTheme nadal przechowuje System/Light/Dark. Niezależny AppPalette wybiera zestaw zasobów UI dla obu wariantów i odpowiadający schemat TextMate. ThemeCatalog aktualizuje zasoby okna i otwartych dialogów; DocumentPane.ConfigurePalette zmienia wyłącznie renderowanie. SettingsStore sanitizuje enum palety i mnożnik rolki, a brak nowych pól w starszym JSON daje wartości domyślne.

MinimapBackdrop używa VisualBrush wskazującego wyłącznie TextEditor z tego samego DocumentPane. SourceRect w jednostkach bezwzględnych śledzi obszar pod nakładką; BlurEffect i tint są lokalnymi warstwami. Brak ExperimentalAcrylicBorder i źródła Digger: pulpit nie jest już źródłem tła. Zaokrąglenie, położenie i pełna szerokość edytora pozostają zachowane.

DocumentPane przechwytuje Ctrl + pionową rolkę w fazie Tunnel, akumuluje ułamkowe delty i zmienia zoom co 10%. Zdarzenie jest obsłużone, aby jednocześnie nie przesunąć tekstu. Pozioma delta rolki przesuwa ScrollViewer.Offset o 48 × mnożnik; domyślnie mnożnik wynosi 3, zakres ustawień 1–8. Ruch poziomy nie zmienia pionowego offsetu. Przewijanie pionowe bez Ctrl obsługuje standardowy edytor.

## Etap 6 — trwałość i wykrywanie zmian

SessionStore w Core zapisuje jeden dokument JSON na instancję. Plik `.lock` z FileShare.None zapobiega oferowaniu aktywnej sesji innego okna. Kopia zawiera wersjonowany model dokumentów, ukrytych właścicieli, historii/pozycji paneli, folderów, rozmiarów, wybranej karty i flag widoku. Bufor przechowuje bazę ostatniego zapisu i kodowanie niezależnie od odzyskiwanego tekstu. Zapisuje się przez WriteThrough/Flush i atomiczne File.Replace z `.bak`; SHA-256 wykrywa nieprawidłową treść kopii. Uszkodzone kopie są zachowywane, a stan jest raportowany w UI.

MainWindow.Lifetime tworzy migawkę na UI thread, a zapis pliku jest asynchroniczny i serializowany. Timer 2 s zapisuje po zmianach, nie podczas modalnej operacji plikowej. Ostatnia kopia przy normalnym zamknięciu jest utrwalana przed wyjściem; jawne Nie zapisuj nie trafia do odzyskiwanego tekstu. Jeśli późniejszy dialog anuluje zamykanie, wszystkie teksty pozostają objęte odzyskiwaniem. Przywracanie po awarii wymaga wyboru użytkownika i nie zapisuje oryginalnych plików. Zużytą kopię archiwizuje się dopiero po utrwaleniu nowej; niepełna rekonstrukcja pozostawia poprzednią dostępną. Starsze czyste sesje są archiwizowane z zachowaniem kilku najnowszych w katalogu głównym. Archiwum nie jest automatycznie kasowane.

OpenFileMonitor grupuje FileSystemWatcher według katalogów otwartych plików. Sygnały są scalane przez 350 ms; sprawdzenie przy aktywacji i timer 5 s uzupełniają zdarzenia. Dla niezmienionych stempli długości/czasu odczyt i hash w okresowym przebiegu są pomijane. Faktyczną różnicę potwierdza fingerprint, a wynik nie trafia do bufora, jeśli podczas odczytu zmienił się właściciel, ścieżka lub trwa zapis. Własne zapisy nie zerują Undo. Zmieniony zewnętrznie czysty plik można przeładować z zachowaniem obu pozycji; brudny bufor i usunięty plik pozostają w pamięci, z komunikatem i ochroną zamknięcia. Aktualny BOM ma pierwszeństwo przy zewnętrznej zmianie kodowania, a jawne kodowanie bez BOM jest zachowywane w sesji.

DocumentBuffer nie skanuje całego tekstu po każdej zmianie. Zakończenia linii mają liczniki aktualizowane na lokalnym zakresie z kontekstem CR/LF. Porównanie z bazową treścią jest pomijane, kiedy długość już dowodzi zmiany. Pełna równość przy tej samej długości zachowuje wcześniejszą semantykę dirty state. Migawka dla DiffPlex powstaje dopiero po opóźnieniu, nie przy każdym klawiszu.

## Etap 6 — interfejs

TransientScrollbars zarządza opacity przy stałym obszarze 18 DIP. Kontrolka Track i uchwyt pozostają dostępne do przeciągania; kółko, zmiana offsetu i krawędź pod myszą ujawniają pasek. Fade nie zmienia layoutu. Przeciąganie wstrzymuje chowanie, opuszczenie okna usuwa hover, a zamknięcie odłącza zdarzenia i timer. Wspólny ControlTheme rysuje lekki zaokrąglony uchwyt.

SettingsWindow ma własny chrome, belkę 38 DIP, przenoszenie, maksymalizację, zamknięcie i śledzenie OffScreenMargin. Treść jest podzielona na Wygląd, Edytor oraz Pliki i sesje, z przewijaniem przy małych rozmiarach. MainWindow.Settings zapisuje trwałe opcje, a hamburger skupia operacje na bieżącej przestrzeni. Historia plików ma wypełnione trójkąty 18 DIP i separator; Undo/Redo pozostają osobnymi narzędziami edycji.
