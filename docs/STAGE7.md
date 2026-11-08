# Etap 7 — przygotowanie kandydata Windows

Data: 2026-11-07. Wersja: **0.7.0-rc.1**. Stan: kandydat przygotowany do odbioru; testy sprzętowe i długotrwałe pozostają otwarte.

## Wprowadzone zmiany

- Ustawienia → Edytor: rozwijana lista systemowych czcionek, podgląd kroju, automatyczne przechodzenie po wpisaniu początku nazwy, zatwierdzenie przyciskiem. Zachowany aktualny font również wtedy, gdy nie występuje na liście systemowej.
- Wspólne zaokrąglenia, odstępy, obramowania i stany aktywne pól tekstowych, liczbowych i list. Rozwinięcia list dopasowane do palety, czytelniejszy tekst podpowiedzi.
- Wyszukiwanie i zamiana: kolor bieżącej palety, lekka przezroczystość (alfa 232/255) i lokalne rozmycie kodu. VisualBrush pobiera obraz wyłącznie z edytora tej karty; pulpit nie stanowi tła panelu. Geometria podglądu aktualizuje się przy zmianie układu.
- Naprawa podglądu fontów: zwirtualizowana lista może przekazać pusty element podczas recyklingu. Obsługa tego przypadku eliminuje wykryte natywnie zamknięcie procesu; dodano regresję dla pustego elementu i wielokrotnego rozwijania listy.
- Zapis sesji sprawdza limity 200 przestrzeni / 2000 dokumentów przed zastąpieniem checkpointu, zgodnie z limitami odczytu. Przekroczenie zachowuje poprzednią prawidłową kopię.

## Paczka

`./scripts/Build-WindowsRc.ps1` uruchamia testy Release i publikuje Windows x64 framework-dependent bez trimowania. `-SkipTests` służy ponownemu pakowaniu już zweryfikowanych źródeł; manifest jawnie odnotowuje pominięcie testów w tej konkretnej operacji. Poprzednie paczki pozostają w `artifacts/previous-builds`.

Wynik: `artifacts/Noteix-0.7.0-rc.1-win-x64.zip`. Rozpakowana paczka zawiera EXE, wymagane biblioteki, instrukcję, checklistę, changelog, manifest źródeł, sumy plików SHA-256 oraz metadane NuGet i dostępne pliki licencji zależności. Suma ZIP jest obok archiwum. To nie jest pełny audyt prawny licencji.

Runtimeconfig wymaga Microsoft.NETCore.App 10.x x64. Paczka nie zawiera runtime; potrzebny .NET Runtime 10 x64, bez obowiązku SDK. Nie przygotowano instalatora, Linux ani self-contained. [Uruchomienie](RC_RUN.md).

## Wyniki

- Release: **209/209** (167 Core/integracja + 42 Editor). Po końcowej korekcie zasobów palet ponowiono **15/15** przypadków RC. Debug: kompilacja bez ostrzeżeń i błędów.
- Regresje obejmują systemowy wybór fontu i zastosowanie w obu panelach, 10 kombinacji palety i jasności wyszukiwania, lokalne źródło rozmycia, szerokości 480/640/1280 i położenie minimapy.
- 300 cykli edycji/cofnięcia współdzielonego dokumentu i 10 checkpointów sesji zachowuje dokładny tekst i oryginalny plik. Dodatkowy test odrzuca zbyt dużą sesję bez utraty poprzedniego checkpointu.
- Natywnie: uruchomienie EXE z rozpakowanego ZIP poza źródłami, lista systemowych krojów z własnym podglądem, zgodny z paletą kolor rozwinięcia i zaokrąglenia, wyszukiwanie z lokalnym blur. Użyto tymczasowego Sample.cs; nie zmieniano plików użytkownika ani jego preferencji.
- Krótka około 40-sekundowa próbka procesu obejmowała otwieranie listy fontów; proces odpowiadał. To pomiar kontrolny, bez deklaracji stabilności pamięci w długiej pracy.
- Audyt `dotnet list Noteix.slnx package --vulnerable --include-transitive --format json`: zero zgłoszonych podatności w dniu sprawdzenia. Wyniki testów, audytu i próbka pamięci są lokalnie w `artifacts/validation` (nie wersjonowane).

## Pozostałe bramki

[RC_CHECKLIST.md](RC_CHECKLIST.md): Surface Go 2, prawdziwe DPI 100–200%, dotyk, przenoszenie między monitorami, MX Master 4, uśpienie/wznowienie, wielogodzinna praca i konto z samym Runtime. Bieżący komputer ma SDK; uruchomienie ZIP nie udowadnia jeszcze zgodności komputera pozbawionego SDK. Wyniki etapów 2–6 pozostają wcześniejszym materiałem regresyjnym, nie nową pełną ręczną próbą wszystkich funkcji etapu 7.

Przygotowanie kandydata nie oznacza publikacji finalnego wydania ani zatwierdzenia wszystkich bramek.

## 0.7.0-rc.2 — 2026-11-08

Poprawiono ikonę EXE (ApplicationIcon: Assets/Noteix.ico). Aktualny format zastępuje ZIP folderem Releases/Noteix-0.7.0-rc.2: App zawiera publikację Release win-x64 framework-dependent, a Noteix.lnk obok App wskazuje Noteix.Desktop.exe i jego ikonę. Nazwa i wersja odczytywane z projektu przez MSBuild. Bez zmiany logiki edytora. 209/209 testów Release ponowiono. Zasoby ikony w opublikowanym PE porównano z plikiem ICO, odczytano cel/katalog roboczy/ikonę skrótu i sprawdzono runtimeconfig Microsoft.NETCore.App 10.0.0 oraz brak coreclr.dll. Po publikacji usunięto stare artifacts i katalogi bin/obj; źródła, dokumentacja i pliki referencyjne użytkownika pozostają. Aktualna instrukcja: RC_RUN.md.


Korekta układu rc.2 (2026-11-08): bezpośrednio w folderze wersji są wyłącznie App i Noteix.lnk. Licencje i informacje o zależnościach przeniesiono do App; dokumentację i raport techniczny poza paczkę. Skrypt publikacji zachowuje ten układ dla kolejnych wersji. Plik EXE pozostaje bez zmian.
