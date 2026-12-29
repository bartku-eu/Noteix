# Zrzuty ekranu

Zrzuty wykonane przez `Avalonia.Headless` (renderer Skia) na wersji **RC · Build 261229009**, w rozdzielczości 1280 × 800 DIP; okna dialogowe w ich rzeczywistych rozmiarach.

Aplikacja nie używa akrylu, blur, mica ani glass; powierzchnie są w pełni nieprzezroczyste. Nowa belka okna ma po lewej samo logo (nazwa „Noteix” w tooltipie; hover zamienia logo w niebieskiego hamburgera (bez tła i obramowania), a otwarte menu ma klikalny przycisk X „Zamknij menu” z delikatnym cieniem na hover), następnie Cofnij/Ponów oraz akcje plikowe i wyszukiwarkę po prawej; wszystkie ikony belek, paska kart i porównywania mają wspólne pole 14 DIP oraz równe marginesy góra/dół, karty są kwadratowe i stykają się krawędziami, a sidebar projektu ma przełącznik projektów. Menu główne zaczyna się w lewym górnym narożniku okna i nachodzi na belkę.

## Strona startowa

![Strona startowa Noteix](screenshots/01-home.png)

## Edytor i karty

![Edytor z kartami](screenshots/02-editor.png)

## Folder projektu

![Folder projektu i drzewo plików](screenshots/03-project.png)

## Porównywanie dokumentów

![Porównywanie dwóch dokumentów](screenshots/04-compare.png)

## Menu aplikacji

![Menu aplikacji](screenshots/05-menu.png)

## Ustawienia

![Ustawienia — motyw i paleta](screenshots/06-settings.png)

## Dialogi

![Dialog O aplikacji](screenshots/07-about.png)

![Wybór dokumentów do porównania](screenshots/08-compare-dialog.png)

## Ciemny motyw

![Ciemny edytor](screenshots/09-dark-editor.png)

![Ciemne menu aplikacji z podświetloną najdłuższą pozycją](screenshots/10-dark-menu.png)

Menu główne ma nagłówek z logo/przyciskiem Noteix oraz szybkimi akcjami O aplikacji i Ustawienia; sekcje Plik/Widok/Dokumenty/Edytor. Na Windowsie menu może przykrywać lewy górny róg ramki okna.

## Detale interfejsu

Przyciski sterowania oknem: hover zamknięcia od góry do dołu belki i do prawej krawędzi.

![Przycisk zamknięcia z hoverem](screenshots/11-window-controls-close-hover.png)

Krzyżyk karty: hover powiększa glif i pogrubia kreskę, bez tła.

![Krzyżyk karty w stanie hover](screenshots/12-tab-close-hover.png)

Karty stykają się bez szczeliny, a tło i prawa ramka karty kończą się w tym samym miejscu; przycisk `+` stoi bezpośrednio za ostatnią kartą, a hover nie odsłania paska belki.

![Sąsiednie karty bez szczeliny](screenshots/13-adjacent-tabs.png)
