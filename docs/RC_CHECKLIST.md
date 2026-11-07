# Sprawdzenie kandydata RC — Windows x64

## Weryfikacja możliwa w bieżącym środowisku

- [ ] Kompilacja Release i komplet testów.
- [ ] Uruchomienie EXE z rozpakowanej paczki, bez katalogów źródłowych.
- [ ] Lista fontów: wybór, podgląd, zatwierdzenie i ponowne uruchomienie.
- [ ] Pola i rozwijane listy w jasnej/ciemnej palecie.
- [ ] Wyszukiwanie i zamiana z kolorami palety, lokalnym blur i bez pulpitu w tle.
- [ ] Otwieranie/zapis Unicode, dwa panele, porównanie i zachowanie sesji.
- [ ] ZIP, manifest, sumy kontrolne i informacje o zależnościach.

Bieżący wynik tych sprawdzeń opisuje raport `STAGE7.md`; niniejsza lista służy ponownemu sprawdzeniu kandydata na innym komputerze.

## Sprzętowe bramki przed zatwierdzeniem RC

- [ ] Surface Go 2: 100%, 125%, 150%, 200%, orientacja pozioma/pionowa, maksymalizacja/przywracanie.
- [ ] Dotyk: przewijanie, chwyt uchwytów, wybór tekstu, przyciski i klawiatura ekranowa.
- [ ] Przenoszenie między monitorami o różnym DPI, ponowne podłączenie monitora.
- [ ] MX Master 4: boczna rolka, czułość 1–8, kierunek i Ctrl + rolka w obu panelach.
- [ ] Kilkugodzinna praca: otwieranie/zamykanie folderów, szukanie, porównywanie, pamięć i responsywność.
- [ ] Uśpienie/wznowienie, niedostępny folder/dysk, zewnętrzne zmiany i odzyskanie po awarii.
- [ ] Konto Windows z samym .NET Runtime 10 x64, bez SDK i narzędzi programistycznych.

Zapisz wersję, sprzęt, DPI, kroki odtworzenia i rzeczywisty wynik. Testy logicznych rozmiarów i krótka próba natywna nie zastępują powyższych sprawdzeń.

## Wymagane poprawki przed RTM

- [ ] Ikona pliku EXE: osadzić ikonę Noteix w pliku wykonywalnym Windows i sprawdzić jej widoczność w Eksploratorze oraz skrócie, także po rozpakowaniu finalnej paczki. Zgłoszenie użytkownika 2026-11-07; poprawka odłożona do zakończenia bieżących testów.
