# Sprawdzenie kandydata RC — Windows x64 (0.7.0-rc.24)

## Nowe funkcje do sprawdzenia

- [ ] Wyszukiwanie w plikach (`Ctrl+Shift+F`): wyniki, filtry, regex, anulowanie, kliknięcie przenosi do trafienia.
- [ ] Komentarze (`Ctrl+/`), duplikowanie (`Ctrl+Shift+D`), przesuwanie wierszy (`Alt+↑/↓`), auto-wcięcie, nawiasy.
- [ ] Drag & Drop plików/folderów, zmiana kolejności kart, `Zapisz wszystkie` (`Ctrl+Alt+S`).
- [ ] Prowadnice wcięć, białe znaki, trim przy zapisie (włącz/wyłącz w Ustawieniach).
- [ ] Poziomy podział paneli, przywracanie orientacji po restarcie i ze starszej sesji.

# Sprawdzenie kandydata RC — Windows x64

## Weryfikacja możliwa w bieżącym środowisku

- [ ] Kompilacja Release i komplet testów.
- [ ] Uruchomienie EXE z folderu App, bez katalogów źródłowych.
- [ ] Lista fontów: wybór, podgląd, zatwierdzenie i ponowne uruchomienie.
- [ ] Pola i rozwijane listy w jasnej/ciemnej palecie.
- [ ] Wyszukiwanie i zamiana z kolorami palety, lokalnym blur i bez pulpitu w tle.
- [ ] Otwieranie/zapis Unicode, dwa panele, porównanie i zachowanie sesji.
- [ ] Folder App, skrót Noteix.lnk, manifest, sumy kontrolne i informacje o zależnościach.
- [ ] Przyciski okna: hover od góry do dołu belki i do prawej krawędzi, glify wyśrodkowane.
- [ ] Karta: promień góra/dół 4 DIP, krzyżyk z równymi odstępami, hover bez tła, karty stykają się.
- [ ] Menu aplikacji: stała szerokość 434 DIP, brak rozszerzania na najdłuższej pozycji.

Bieżący wynik tych sprawdzeń opisuje raport `STAGE7.md`; niniejsza lista służy ponownemu sprawdzeniu kandydata na innym komputerze.

## Sprzętowe bramki przed zatwierdzeniem RC

- [ ] Surface Go 2: 100%, 125%, 150%, 200%, orientacja pozioma/pionowa, maksymalizacja/przywracanie.
- [ ] Menu aplikacji: lewa krawędź dokładnie w linii lewej ramki okna (100/125/150/200%, maksymalizacja, drugi monitor); ramka okna biegnie przez menu jednym ciągiem, bez podwójnej linii.
- [ ] Dotyk: przewijanie, chwyt uchwytów, wybór tekstu, przyciski i klawiatura ekranowa.
- [ ] Przenoszenie między monitorami o różnym DPI, ponowne podłączenie monitora.
- [ ] MX Master 4: boczna rolka, czułość 1–8, kierunek i Ctrl + rolka w obu panelach.
- [ ] Kilkugodzinna praca: otwieranie/zamykanie folderów, szukanie, porównywanie, pamięć i responsywność.
- [ ] Uśpienie/wznowienie, niedostępny folder/dysk, zewnętrzne zmiany i odzyskanie po awarii.
- [ ] Konto Windows z samym .NET Runtime 10 x64, bez SDK i narzędzi programistycznych.

Zapisz wersję, sprzęt, DPI, kroki odtworzenia i rzeczywisty wynik. Testy logicznych rozmiarów i krótka próba natywna nie zastępują powyższych sprawdzeń.

## Wymagane poprawki przed RTM

- [x] Osadzić ikonę Noteix w EXE i ustawić ją w skrócie — wdrożone w 0.7.0-rc.2 (2026-11-08). Zasoby ikony sprawdzone w opublikowanym EXE; skrót wskazuje ten sam EXE i indeks ikony 0.
- [ ] Potwierdzić wygląd ikony w Eksploratorze na komputerze testowym (pamięć podręczna ikon Windows może zachowywać poprzedni wygląd).
