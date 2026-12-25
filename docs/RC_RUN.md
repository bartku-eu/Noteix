# Noteix — standardowy build testowy (Windows x64)

1. Otwórz folder `artifacts/build-261225003/`. To wynik standardowego build.sh, bez ZIP.
2. Zainstaluj .NET Runtime 10 w wersji x64, jeśli nie jest dostępny.
3. Uruchom **Noteix.Desktop.exe**; zachowaj pozostałe pliki obok EXE. Ikona Noteix jest osadzona w EXE.

To build framework-dependent: nie zawiera .NET ani instalatora. Nie trzeba go uruchamiać jako administrator. Nie przenoś do niego swoich plików ustawień ani kopii sesji.

Program zachowuje ustawienia i sesje w `%LOCALAPPDATA%/Noteix`. Wersja w UI to `RC · Build 261225003`; identyfikator pochodzi z `build-state.json` (format `YYMMDDNNN`, np. `261225003`).

Kolejne buildy: `./tools/build.sh` przydziela nowy Build ID, publikuje do `artifacts/build-<BuildID>/` i zachowuje trzy najnowsze foldery. Logi i manifest builda trafiają do `/tmp/opencode/noteix-build-logs/`. `Releases/` nie jest używany do zwykłych buildów.

Ten build wymaga weryfikacji na Windows 11 (desktop) oraz Surface Go 2 przy skalowaniu 150% — szczegóły w `RC_CHECKLIST.md`. Linux i jego buildy są planowane po RTM.
