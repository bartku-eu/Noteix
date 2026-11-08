# Aktualizacja 0.7.0-rc.2 — 2026-11-08

209/209 testów Release (167 Core/integracja + 42 Editor), zero niepowodzeń. Naprawiona ikona EXE; paczka folderowa z App i skrótem. Weryfikacja zasobów ikony, skrótu, sum SHA-256 i runtimeconfig; wymagany .NET Runtime 10 x64. Bieżąca paczka: Releases/Noteix-0.7.0-rc.2. Wyniki poprzednich kandydatów poniżej są historyczne; stare lokalne paczki i wyniki kompilacji usunięto po publikacji rc.2. Nie deklarujemy nowej natywnej próby całego interfejsu ani testów sprzętowych.

# Bieżąca weryfikacja — 0.7.0-rc.1

Data: 2026-11-07. Przygotowano kandydata etapu 7. Release: 209/209 testów (167 Core/integracja + 42 Editor), bez niepowodzeń. Po ostatniej korekcie zasobów palet ponowiono 15/15 testów RC; Debug skompilowano bez ostrzeżeń i błędów. Natywnie uruchomiono EXE z rozpakowanego ZIP i potwierdzono listę fontów/podglądy, kolor rozwinięcia i panel wyszukiwania. Audyt NuGet na ten dzień nie zgłosił podatności. 300 cykli edycji/cofnięcia i 10 checkpointów sesji to krótki test regresji, nie test wielogodzinny.

Raport, zakres i granice: [STAGE7.md](STAGE7.md). Surface Go 2, rzeczywiste DPI/dotyk, MX Master 4, wielogodzinna stabilność i komputer z samym Runtime pozostają do sprawdzenia. [Lista odbioru](RC_CHECKLIST.md).

Poprzednie raporty: [STAGE6.md](STAGE6.md), [STAGE5.md](STAGE5.md), [STAGE4.md](STAGE4.md), [STAGE3.md](STAGE3.md).

Poniżej zachowano szczegółowy raport etapu 2.

# Weryfikacja 0.2.0-dev.1

Data: 2026-11-05. Windows 11, .NET SDK 10.0.403. Build Debug framework-dependent, net10.0.

## Wynik

Kompilacja: 0 błędów, 0 ostrzeżeń.
78 testów: 78 zaliczonych, 0 niezaliczonych, 0 pominiętych.

- Noteix.Core.Tests: 59 przypadków (logika plików i wyszukiwania, ustawienia, karty oraz integracja okna headless).
- Noteix.Editor.Tests: 19 przypadków (bufory, Undo/Redo, rejestr ścieżek i kolorowanie).

## Automatyczne przypadki plików i edycji

- Wszystkie 5 kodowań: polskie znaki, BOM, ponowne kodowanie tych samych bajtów.
- Pusty plik, dwumilionowy pojedynczy wiersz, nieprawidłowy UTF-8/UTF-16, NUL i znak niemożliwy do zapisania w Windows-1250.
- CRLF, LF, CR i mieszane zakończenia; jawna konwersja i cofnięcie konwersji.
- Odczyt/zapis w ścieżce Unicode, zachowanie BOM i mieszanych linii, sprzątanie plików tymczasowych.
- Zewnętrzna zmiana, usunięcie pliku, plik tylko do odczytu i istniejący cel bez zatwierdzonego fingerprintu: zapis nie niszczy danych.
- Undo powraca do czystego stanu, Redo odtwarza zmianę. Migawka zapisu nie oznacza późniejszych zmian jako zapisane.
- Wspólny bufor dla tej samej pełnej ścieżki i aktualizacja rejestru po Zapisz jako.
- Wyszukiwanie z zawijaniem, wielkością liter, całymi słowami Unicode, Regex, grupami i lookbehind. Dosłowny znak dolara w zamianie nie jest traktowany jako grupa Regex.
- Definicje i rzeczywiste wyróżnianie tekstu dla wszystkich 10 formatów w obu paletach; TXT/LOG bez kolorowania.

## Integracja okna (Avalonia.Headless)

- Utworzenie dokumentu na karcie startowej, otwieranie i zapis istniejącego pliku ze spacjami/Unicode przy zachowaniu UTF-16 LE.
- Ponowne otwarcie tego samego pliku wybiera kartę zamiast tworzenia kopii.
- Przełączanie dokumentów zachowuje kursor, zmodyfikowany tekst i historię Undo. Dla kodu włączone numery i składnia.
- Zapisz / Nie zapisuj / Anuluj przy zamykaniu karty. Zapis z dialogu zamknięcia trafia na dysk przed usunięciem karty.
- Zamknięcie dialogu krzyżykiem anuluje zamknięcie aplikacji. Odrzucenie zmian pozwala zamknąć aplikację.
- Konflikt podczas zapisu z dialogu zamknięcia pokazuje błąd, zachowuje kartę i bufor oraz nie nadpisuje zewnętrznej treści.
- Zapis/przywrócenie motywu, czcionki, rozmiaru i zawijania; poprawna wersja w informacjach o aplikacji.
- Regresja skrótów i układu belki przy 21 kartach, w logicznych rozmiarach odpowiadających ekranowi 1280x800 przy 100%, 125%, 150% i 200%.

## Test natywnej aplikacji Windows

Utworzono wyłącznie tymczasowe pliki próbne. Uruchomiono program z argumentem ścieżki HTML ze spacjami i polskimi znakami. Obejrzano kod ze składnią i numerami linii, wpisano komentarz, sprawdzono znacznik zmian na karcie, zapisano przez przycisk Zapisz i odczytano plik z dysku. Potwierdzono nową treść i zachowany BOM UTF-8.

Wyszukano tekst „Zażółć” i sprawdzono zaznaczenie w kodzie, komunikat Znaleziono oraz pozycję kursora. Utworzono nowy dokument przez Ctrl+N, wpisano polski tekst i zapisano przez systemowe okno Zapisz jako. Ponowny odczyt pliku potwierdził dokładną treść. Zamknięto aplikację po zapisaniu dokumentów.

Nie deklarujemy pełnej ręcznej weryfikacji wszystkich okien i kombinacji opcji; powyższe testy są uzupełnione testami automatycznymi.

## Granice bieżącej weryfikacji

- Testy logicznych rozmiarów nie emulują natywnego DPI. Surface Go 2, dotyk i przenoszenie między monitorami wymagają późniejszego sprawdzenia.
- Konflikt sprawdzany jest przy zapisie; nie ma jeszcze aktywnego monitora zmian, sesji i odzyskiwania po awarii.
- Nie wykonano obciążeniowego testu bardzo dużych plików ani wielogodzinnego testu pamięci. Powyżej 20 MB aplikacja prosi o potwierdzenie otwarcia.
- Nie przygotowano instalatora, self-contained ani kompilacji Linux.
- Kolorowanie jest podstawowe; nie obejmuje pełnej semantyki każdego języka. UTF-32 pozostaje nieobsługiwane.
