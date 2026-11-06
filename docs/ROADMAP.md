# Plan

0. Zakończony: środowisko .NET 10, Windows, Git oraz istniejące repozytorium baciany/Noteix.
1. Zakończony: fundament — custom titlebar, karty, motywy, ustawienia, ekran startowy i wersjonowanie.
2. Zakończony: edytor 0.2.0-dev.1 — nowe dokumenty, otwieranie/zapis/Zapisz jako, kodowania, BOM i zakończenia linii, składnia, numery linii, status, szukanie i zamiana, czcionka/zoom, ochrona niezapisanych zmian. Współdzielony rejestr buforów, obsługa argumentów ścieżek i blokada zapisu przy konflikcie stanowią podstawę kolejnych etapów.
3. Zakończony (0.3.0-dev.1): otwieranie folderu, drzewo plików i filtrowanie, operacje na plikach, zastępowanie dokumentu w aktywnym panelu, historia nawigacji i menu kontekstowe. Uzupełnienie list ostatnich plików i folderów.
4. Zakończony (0.4.0-dev.1): gramatyki TextMate dla C#/.NET, Razor i web, dwa panele z niezależnym stanem, aktywne polecenia edycji, otwieranie w drugim panelu, proporcje i opcjonalna synchronizacja przewijania. Szczegóły: STAGE4.md.
5. Zakończony (0.5.0-dev.1): porównywanie dokumentów, wyróżnienia i nawigacja między różnicami, Ctrl + rolka do zoomu, szybsza boczna rolka z regulacją, lokalne rozmyte tło minimapy i dodatkowe palety. Szczegóły: STAGE5.md.
6. Następny: sesje, odzyskiwanie, aktywne monitorowanie plików na dysku, wydajność, pełna weryfikacja DPI i dotyku na Surface Go 2.
7. Windows framework-dependent RC.

Bieżące sprawdzanie konfliktu przy zapisie nie jest jeszcze aktywnym monitorowaniem plików: zmiana w innym programie nie odświeża automatycznie edytora.

Nie przygotowujemy Linux, self-contained ani instalatorów. Zakres weryfikacji opisuje VALIDATION.md.

## Rozszerzony zakres etapu 4 (ustalenie 2026-11-06)

### 4A — Kolorowanie składni

Wdrożono AvaloniaEdit.TextMate 11.3.0 z gramatykami TextMateSharp 1.0.65, zgodnie z poniższym zakresem. Raport implementacji, testy i ograniczenia: STAGE4.md.

- C# (.cs, .csx): szerszy zestaw słów kluczowych, komentarze i XML documentation, atrybuty, dyrektywy, typy i identyfikatory w zakresie dostępnym dla wybranego silnika; poprawne ciągi interpolowane, verbatim i raw strings.
- XAML/Avalonia (.xaml, .axaml): elementy, atrybuty, wartości, przestrzenie nazw, komentarze, markup extensions i wyrażenia Binding.
- Pliki projektów i konfiguracji .NET/MSBuild (.csproj, .slnx, .props, .targets, .config, .resx): prawidłowe rozpoznanie XML i czytelne wyróżnianie składni.
- ASP.NET Core/Razor (.razor, .cshtml): obsługa mieszanej składni HTML i C#, dyrektyw Razor oraz osadzonych fragmentów kodu.
- Web: dopracowanie HTML, CSS/SCSS, JavaScript/TypeScript, JSX/TSX i JSON/JSONC, także typowych plików konfiguracyjnych aplikacji webowych.
- Spójna, czytelna paleta jasna i ciemna. Przykłady regresyjne dla zagnieżdżonych i wielowierszowych konstrukcji, przełączania plików/motywów i edycji na żywo.
- Kolorowanie składni nie oznacza IntelliSense, diagnostyki kompilatora ani pełnego semantycznego modelu projektu. Noteix pozostaje lekkim edytorem.

### 4B — Dwa panele

Podział pionowy, zmiana proporcji, wskazanie aktywnego panelu, otwieranie z sidebara bezpośrednio w drugim panelu, niezależne kursory i przewijanie oraz opcjonalna synchronizacja przewijania. Jeden sidebar i brak zagnieżdżonych kart plików. Weryfikacja współdzielonych buforów, Undo/Redo i ochrony zmian.

## Zakres etapu 5 — porównywanie, mysz i wygląd (wdrożony)

- Porównywanie dwóch dokumentów w panelach: wyróżnienie dodanych, usuniętych i zmienionych fragmentów oraz przechodzenie do poprzedniej/następnej różnicy.
- Ctrl + pionowa rolka myszy: przybliżanie/oddalanie tekstu w panelu pod wskaźnikiem, ze wskazaniem aktualnego zoomu na pasku stanu. Zachować istniejące granice powiększenia i skróty Ctrl++/Ctrl+-. Gest powiększania nie powinien jednocześnie przewijać dokumentu.
- Przyspieszyć przewijanie poziome boczną rolką Logitech MX Master 4. Obecna obsługa działa, ale przesuwa tekst zbyt wolno. Sprawdzić interpretację poziomego sygnału rolki, dobrać wyższe tempo i zachować płynność oraz kierunek przewijania w obu panelach. W razie potrzeby udostępnić regulację czułości poziomej w ustawieniach edytora.
- Zweryfikować oba gesty przy różnych powiększeniach i w dwóch panelach; rzeczywiste tempo bocznej rolki potwierdzić na myszy użytkownika.

- Minimapa: lokalny podgląd kodu spod nakładki z rozmyciem i przezroczystym tintem, bez pobierania tapety pulpitu.
- Dodatkowe palety całej aplikacji i składni: Grafit, Głębia oceanu, Śliwkowy zmierzch, Piaskowa. Zachowany niezależny wybór Systemowy/Jasny/Ciemny.

Wdrożenie, testy i ograniczenia opisuje STAGE5.md. Rzeczywiste tempo rolki Logitech MX Master 4 pozostaje do potwierdzenia na urządzeniu użytkownika.
