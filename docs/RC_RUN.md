# Noteix — kandydat wydania Windows x64

1. Rozpakuj cały ZIP do wybranego folderu.
2. Zainstaluj .NET Runtime 10 w wersji x64, jeśli nie jest dostępny. SDK .NET 10 również zawiera potrzebny runtime.
3. Uruchom **Noteix.Desktop.exe**. Pozostałe pliki muszą pozostać obok programu.

To paczka framework-dependent: nie zawiera .NET, instalatora ani rejestracji skojarzeń plików. Nie trzeba jej uruchamiać jako administrator. Nie przenoś do niej swoich plików ustawień ani kopii sesji.

Program zachowuje dotychczasowe ustawienia i sesje w `%LOCALAPPDATA%/Noteix`. Wybór czcionki jest w Ustawienia → Edytor. Dostępne są systemowe fonty; wpisanie początku nazwy na rozwiniętej liście ułatwia wybór. Zmianę zatwierdzasz przyciskiem Zastosuj czcionkę.

Plik `manifest.json` zawiera wersję i identyfikator źródeł, `FILES.sha256` sumy plików, a plik SHA-256 obok ZIP sumę całego archiwum. W paczce znajdują się informacje o zależnościach i dostępne pliki licencji z pakietów NuGet.

Ten kandydat wymaga jeszcze testów sprzętowych opisanych w `RC_CHECKLIST.md`: Surface Go 2, DPI/dotyk, MX Master 4 i dłuższa praca. Nie oznacza finalnego wydania ani pełnej certyfikacji wszystkich komputerów.
