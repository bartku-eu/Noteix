# Noteix

Wersja **0.1.0-dev.2**. C# / .NET 10 / Avalonia 11.3.22 / CommunityToolkit.Mvvm.

## Uruchomienie

`dotnet run --project src/Noteix.Desktop`

Gotowy build Debug: `src/Noteix.Desktop/bin/Debug/net10.0/Noteix.Desktop.exe`.
Program wymaga zainstalowanego .NET 10; należy zachować pliki obok EXE.

## Dostępne funkcje — etap 1

- Ekran startowy z logo i pustymi listami ostatnich dokumentów.
- Własna belka tytułowa, przeciąganie i maksymalizacja dwuklikiem.
- Kolorowe ikony minimalizacji, maksymalizacji/przywracania i zamknięcia.
- Dodawanie, wybieranie i zamykanie kart przestrzeni roboczych.
- Po zamknięciu ostatniej karty powstaje nowa karta startowa.
- Skróty Ctrl+T, Ctrl+W, Ctrl+Tab oraz Ctrl+Shift+Tab.
- Motywy systemowy, jasny i ciemny, stosowane bez restartu.
- Automatyczny zapis motywu do `%LOCALAPPDATA%/Noteix/settings.json`.
- Okno „O aplikacji” z wersją pochodzącą z metadanych kompilacji.
- Przewijany ekran startowy oraz zawijane kafelki przy małej szerokości.

Kafelki otwierania i tworzenia plików są zapowiedziami kolejnych etapów. Edytor i operacje na plikach nie są jeszcze dostępne.

## Weryfikacja

`dotnet build Noteix.slnx -c Debug`

`dotnet test Noteix.slnx -c Debug`

Szczegóły i ograniczenia: [docs/VALIDATION.md](docs/VALIDATION.md).
Repozytorium: https://github.com/baciany/Noteix (gałąź main).
