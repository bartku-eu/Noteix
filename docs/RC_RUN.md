# Noteix — kandydat wydania Windows x64

1. Otwórz folder `Releases/Noteix-0.7.0-rc.22`. To paczka folderowa, bez ZIP.
2. Zainstaluj .NET Runtime 10 w wersji x64, jeśli nie jest dostępny. SDK .NET 10 również zawiera potrzebny runtime.
3. Uruchom **Noteix.lnk**, umieszczony obok folderu `App`. Skrót wskazuje `App/Noteix.Desktop.exe` i pobiera ikonę z tego EXE. Możesz też uruchomić EXE bezpośrednio; zachowaj pozostałe pliki w `App`.

Skrót przygotowano dla lokalnej ścieżki paczki. Po przeniesieniu paczki na inny komputer w razie potrzeby utwórz nowy skrót do `App/Noteix.Desktop.exe`.

To paczka framework-dependent: nie zawiera .NET, instalatora ani rejestracji skojarzeń plików. Nie trzeba jej uruchamiać jako administrator. Nie przenoś do niej swoich plików ustawień ani kopii sesji.

Program zachowuje dotychczasowe ustawienia i sesje w `%LOCALAPPDATA%/Noteix`. Wybór czcionki jest w Ustawienia → Edytor. Dostępne są systemowe fonty; wpisanie początku nazwy na rozwiniętej liście ułatwia wybór. Zmianę zatwierdzasz przyciskiem Zastosuj czcionkę.

Folder wersji zawiera wyłącznie `Noteix.lnk` i `App`. Informacje o zależnościach oraz licencje znajdują się w `App`. Dokumentacja pozostaje w `docs` repozytorium, a raport techniczny (`manifest.json`, `FILES.sha256`) w `artifacts/release-reports/Noteix-0.7.0-rc.10`, poza paczką aplikacji.

Ten kandydat wymaga jeszcze testów sprzętowych opisanych w `RC_CHECKLIST.md`: Surface Go 2, DPI/dotyk, MX Master 4 i dłuższa praca. Nie oznacza finalnego wydania ani pełnej certyfikacji wszystkich komputerów.
