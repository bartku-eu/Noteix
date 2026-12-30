# Plan

0. Zakończony: środowisko .NET 10, Windows, Git oraz istniejące repozytorium bartku-eu/Noteix.
1. Zakończony: fundament — custom titlebar, karty, motywy, ustawienia, ekran startowy i wersjonowanie.
2. Zakończony: edytor 0.2.0-dev.1 — nowe dokumenty, otwieranie/zapis/Zapisz jako, kodowania, BOM i zakończenia linii, składnia, numery linii, status, szukanie i zamiana, czcionka/zoom, ochrona niezapisanych zmian. Współdzielony rejestr buforów, obsługa argumentów ścieżek i blokada zapisu przy konflikcie stanowią podstawę kolejnych etapów.
3. Zakończony (0.3.0-dev.1): otwieranie folderu, drzewo plików i filtrowanie, operacje na plikach, zastępowanie dokumentu w aktywnym panelu, historia nawigacji i menu kontekstowe. Uzupełnienie list ostatnich plików i folderów.
4. Zakończony (0.4.0-dev.1): gramatyki TextMate dla C#/.NET, Razor i web, dwa panele z niezależnym stanem, aktywne polecenia edycji, otwieranie w drugim panelu, proporcje i opcjonalna synchronizacja przewijania. Szczegóły: STAGE4.md.
5. Zakończony (0.5.0-dev.1): porównywanie dokumentów, wyróżnienia i nawigacja między różnicami, Ctrl + rolka do zoomu, szybsza boczna rolka z regulacją, lokalne rozmyte tło minimapy i dodatkowe palety. Szczegóły: STAGE5.md.
6. Wdrożony (0.6.0-dev.1): sesje, odzyskiwanie, monitorowanie dysku, usprawnienia bufora, nowe paski przewijania, wyrównanie belek, własne ustawienia oraz rozdzielenie preferencji od hamburgera. Testy logicznych rozmiarów i natywna próba Windows wykonane; fizyczna weryfikacja Surface Go 2 / DPI / dotyku pozostaje przed RC. Szczegóły: STAGE6.md.
7. Kandydat RC — standardowy Build ID `261230001` (format `YYMMDDNNN` z `build-state.json`; brak produktowego SemVer przed RTM): Windows x64 publish w `artifacts/build-261230015/` (framework-dependent + self-contained ZIP) oraz opublikowany GitHub Release `rc-261230015` (prerelease, repozytorium publiczne) z paczkami `Noteix-RC-261230015-Windows-x64-Framework-Dependent.zip` i `Noteix-RC-261230015-Windows-x64-Self-Contained.zip` w `Releases/Noteix-RC-261230015/`. Zawiera funkcje z RC.24 (wyszukiwanie w plikach, produktywność edytora, Drag & Drop + Save All, prowadnice/białe znaki/trim, poziomy podział paneli) oraz nowy standard Release.md (Build ID, artifacts, zachowanie 3 buildów, logi w `/tmp/opencode/noteix-build-logs/`). Testy Release: 300/301 (42/42 Editor, 258/259 Core); jeden test ReadOnly na Linux/root. Główny cel: Windows 11 desktop i Surface Go 2 przy 150%; Linux po RTM. Pozostają natywna walidacja Windows/Surface Go 2 i bramki sprzętowe. Szczegóły: STAGE7.md.

Od etapu 6 aktywny monitor plików odświeża czyste bufory i zgłasza konflikty dla lokalnych zmian; niezależna kontrola fingerprintu nadal chroni zapis.

1.0 jest wydaniem Windows-only (Windows 11 desktop + Surface Go 2 150%); Linux i jego testy planowane po RTM. Zakres weryfikacji opisuje VALIDATION.md.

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

## Uzupełnienie etapu 6 — interfejs (zgłoszenie 2026-11-07)

- Paski przewijania: nowocześniejszy wygląd, zaokrąglony uchwyt i lżejszy tor. Domyślnie ukryte, pokazywane podczas używania rolki i wygaszane po zakończeniu przewijania. Zachować wygodny obszar chwytania oraz przeciąganie myszą i obsługę dotyku.
- Pasek przewijania głównego okna ma ujawniać się również po zbliżeniu wskaźnika do jego krawędzi/obszaru, aby dało się go chwycić bez wcześniejszego użycia rolki. Pojawianie i chowanie nie powinno przesuwać treści ani zmieniać szerokości edytora.
- Okno „Ustawienia”: nadać własny, spójny z aplikacją styl całego okna i belki tytułowej zamiast domyślnej belki systemowej. Zachować przenoszenie, zamykanie, zmianę rozmiaru i zgodność z paletami oraz jasnym/ciemnym/systemowym wariantem.
- Dolna belka: wyrównać pionowo i do wspólnej linii tekst pozycji kursora, kodowania, zakończeń linii, języka i zoomu oraz ikony informacji/ustawień. Skorygować paddingi i wysokości kontrolek; szczególnie język (np. C#) nie może być przesunięty względem UTF-8, CRLF i procentowego zoomu, jak na załączonym zrzucie.
- Górna belka skrótów: wycentrować pionowo wszystkie ikony i etykiety oraz wyrównać górny i dolny odstęp. Usunąć nadmierny dolny margines; sprawdzić wariant z tekstem, samymi ikonami i zawijaniem narzędzi.
- Rozróżnienie historii plików i historii edycji: lewą parę strzałek opisać czytelniej jako poprzedni/następny oglądany plik (Alt+← / Alt+→), z wyraźnym oddzieleniem od Cofnij/Ponów. To historia dokumentów aktywnego panelu, nie cofanie lub ponawianie zmian tekstu.
- Zweryfikować zachowanie w obu panelach, po maksymalizacji i przy różnych DPI; pasek dolny i górny mają zachować wyrównanie także na małym ekranie.

Wdrożone w etapie 6, razem z poniższym uzupełnieniem użytkownika:

- Nowe większe ikony historii plików: trójkąty w lewo i w prawo, 18 DIP, czytelne opisy i separator przed narzędziami edycji.
- Hamburger zachowuje działania bieżące: pliki, foldery, sidebar, podział, porównanie, synchronizację, wybór dokumentu, przejście do wiersza i zoom. Trwałe preferencje (czcionka, zawijanie, numery linii, minimapa, wygląd, rolka i sesje) są w ustawieniach.

Sesje/odzyskiwanie i monitorowanie dysku wdrożono, a weryfikację logicznych rozmiarów i natywną próbę Windows opisuje STAGE6.md. Fizycznej próby Surface Go 2 i pełnej macierzy DPI/dotyku nie deklarujemy jako wykonanej — pozostaje bramką przed RC.

## Odbiór użytkownika i RTM — 2026-11-07

Użytkownik rozpoczyna testy 0.7.0-rc.1 i przekaże wyniki w kolejnych dniach. Przed RTM wymagane jest dodanie brakującej ikony do pliku EXE. Na tym etapie zapisano zgłoszenie bez zmiany aplikacji i bez przebudowy testowanej paczki. Lista: RC_CHECKLIST.md.

## Aktualizacja kandydata — 2026-11-08

0.7.0-rc.2: osadzona ikona EXE, folder Releases/Noteix-0.7.0-rc.2 z podfolderem App i lokalnym skrótem Noteix.lnk. Publikacja Release Windows x64 framework-dependent, bez ZIP. Poprzednie ścieżki artifacts i instrukcje ZIP w historycznych raportach opisują rc.1. Bieżąca instrukcja: RC_RUN.md. Bramka testów sprzętowych nadal otwarta.
