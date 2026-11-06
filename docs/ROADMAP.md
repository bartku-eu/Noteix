# Plan

0. Zakończony: środowisko .NET 10, Windows, Git oraz istniejące repozytorium baciany/Noteix.
1. Zakończony: fundament — custom titlebar, karty, motywy, ustawienia, ekran startowy i wersjonowanie.
2. Zakończony: edytor 0.2.0-dev.1 — nowe dokumenty, otwieranie/zapis/Zapisz jako, kodowania, BOM i zakończenia linii, składnia, numery linii, status, szukanie i zamiana, czcionka/zoom, ochrona niezapisanych zmian. Współdzielony rejestr buforów, obsługa argumentów ścieżek i blokada zapisu przy konflikcie stanowią podstawę kolejnych etapów.
3. Zakończony (0.3.0-dev.1): otwieranie folderu, drzewo plików i filtrowanie, operacje na plikach, zastępowanie dokumentu w aktywnym panelu, historia nawigacji i menu kontekstowe. Uzupełnienie list ostatnich plików i folderów.
4. Następny: split — dwa panele, wybór aktywnego panelu, otwieranie w drugim panelu i synchronizacja przewijania.
5. Porównywanie.
6. Sesje, odzyskiwanie, aktywne monitorowanie plików na dysku, wydajność, pełna weryfikacja DPI i dotyku na Surface Go 2.
7. Windows framework-dependent RC.

Bieżące sprawdzanie konfliktu przy zapisie nie jest jeszcze aktywnym monitorowaniem plików: zmiana w innym programie nie odświeża automatycznie edytora.

Nie przygotowujemy Linux, self-contained ani instalatorów. Zakres weryfikacji opisuje VALIDATION.md.
