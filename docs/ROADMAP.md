# Plan

0. Zakończony: środowisko .NET 10, Windows, Git oraz istniejące repozytorium baciany/Noteix.
1. Zakończony: fundament — custom titlebar, karty, motywy, ustawienia, ekran startowy i wersjonowanie.
2. Zakończony: edytor 0.2.0-dev.1 — nowe dokumenty, otwieranie/zapis/Zapisz jako, kodowania, BOM i zakończenia linii, składnia, numery linii, status, szukanie i zamiana, czcionka/zoom, ochrona niezapisanych zmian. Współdzielony rejestr buforów, obsługa argumentów ścieżek i blokada zapisu przy konflikcie stanowią podstawę kolejnych etapów.
3. Zakończony (0.3.0-dev.1): otwieranie folderu, drzewo plików i filtrowanie, operacje na plikach, zastępowanie dokumentu w aktywnym panelu, historia nawigacji i menu kontekstowe. Uzupełnienie list ostatnich plików i folderów.
4. Następny: lepsze kolorowanie C#/.NET i web/ASP.NET Core, następnie split — dwa panele, wybór aktywnego panelu, otwieranie w drugim panelu i synchronizacja przewijania.
5. Porównywanie.
6. Sesje, odzyskiwanie, aktywne monitorowanie plików na dysku, wydajność, pełna weryfikacja DPI i dotyku na Surface Go 2.
7. Windows framework-dependent RC.

Bieżące sprawdzanie konfliktu przy zapisie nie jest jeszcze aktywnym monitorowaniem plików: zmiana w innym programie nie odświeża automatycznie edytora.

Nie przygotowujemy Linux, self-contained ani instalatorów. Zakres weryfikacji opisuje VALIDATION.md.

## Rozszerzony zakres etapu 4 (ustalenie 2026-11-06)

### 4A — Kolorowanie składni

Obecne proste definicje są niewystarczające; .xaml i .axaml nie są jeszcze rozpoznawane. Przed implementacją ocenić zgodne z Avalonia 11.3.22 rozwiązania kolorowania i gramatyki, zamiast rozbudowywać jedną ogólną listę słów.

- C# (.cs, .csx): szerszy zestaw słów kluczowych, komentarze i XML documentation, atrybuty, dyrektywy, typy i identyfikatory w zakresie dostępnym dla wybranego silnika; poprawne ciągi interpolowane, verbatim i raw strings.
- XAML/Avalonia (.xaml, .axaml): elementy, atrybuty, wartości, przestrzenie nazw, komentarze, markup extensions i wyrażenia Binding.
- Pliki projektów i konfiguracji .NET/MSBuild (.csproj, .slnx, .props, .targets, .config, .resx): prawidłowe rozpoznanie XML i czytelne wyróżnianie składni.
- ASP.NET Core/Razor (.razor, .cshtml): obsługa mieszanej składni HTML i C#, dyrektyw Razor oraz osadzonych fragmentów kodu.
- Web: dopracowanie HTML, CSS/SCSS, JavaScript/TypeScript, JSX/TSX i JSON/JSONC, także typowych plików konfiguracyjnych aplikacji webowych.
- Spójna, czytelna paleta jasna i ciemna. Przykłady regresyjne dla zagnieżdżonych i wielowierszowych konstrukcji, przełączania plików/motywów i edycji na żywo.
- Kolorowanie składni nie oznacza IntelliSense, diagnostyki kompilatora ani pełnego semantycznego modelu projektu. Noteix pozostaje lekkim edytorem.

### 4B — Dwa panele

Podział pionowy, zmiana proporcji, wskazanie aktywnego panelu, otwieranie z sidebara bezpośrednio w drugim panelu, niezależne kursory i przewijanie oraz opcjonalna synchronizacja przewijania. Jeden sidebar i brak zagnieżdżonych kart plików. Weryfikacja współdzielonych buforów, Undo/Redo i ochrony zmian.
