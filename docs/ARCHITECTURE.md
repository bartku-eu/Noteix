# Architektura

Desktop: Avalonia 11.3.22 i MVVM z CommunityToolkit.Mvvm. MainWindowViewModel zarządza kolekcją przestrzeni roboczych i wyborem aktywnej karty. Każda karta ma osobną tożsamość nawet przy identycznej nazwie. Ostatnia zamykana karta zostaje zastąpiona kartą startową.

Core: niezależne od UI modele przestrzeni roboczych, klasyfikowanie ścieżek i ustawienia. SettingsStore odczytuje JSON, wraca do ustawień domyślnych przy brakujących lub niepoprawnych danych i zapisuje przez tymczasowy plik w tym samym katalogu, po czym zastępuje plik docelowy. Błędy zapisu są pokazywane w oknie ustawień.

Widok obsługuje funkcje należące do okna: przeciąganie, minimalizację, maksymalizację, dialogi oraz zastosowanie motywu Avalonia. Numer wersji jest definiowany w Directory.Build.props, a UI odczytuje metadane zestawu.

Testy obejmują Core, modele widoku oraz okno uruchamiane na platformie Avalonia.Headless. Testy okna otrzymują osobny magazyn ustawień i nie zapisują preferencji użytkownika.

Kolejne etapy wydzielą Editor i Platform, gdy pojawi się ich logika. Jedna karta oznacza przestrzeń roboczą; folder nie będzie miał zagnieżdżonych kart plików. Bufory dokumentów będą współdzielone według kanonicznej ścieżki.
