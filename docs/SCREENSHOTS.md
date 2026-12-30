# Zrzuty ekranu

Zrzuty wykonane przez `Avalonia.Headless` (renderer Skia) na wersji **RC · Build 261230014**, w rozdzielczości 1280 × 800 DIP; okna dialogowe w ich rzeczywistych rozmiarach.

Aplikacja nie używa akrylu, blur, mica ani glass; powierzchnie są w pełni nieprzezroczyste. Belka okna ma 36 DIP wysokości i po lewej samo logo (nazwa „Noteix” w tooltipie; hover zamienia logo w niebieskiego hamburgera (bez tła i obramowania), a otwarte menu ma klikalny przycisk X „Zamknij menu” z delikatnym cieniem na hover). Na stronie głównej belka pokazuje `+ Nowy plik`, `Otwórz folder` i `Otwórz plik`; przy otwartym pliku lub folderze widoczne są Cofnij/Ponów (o 20% mniejsze, bez separatora), Otwórz folder, Zapisz, Zapisz jako i Zapisz wszystkie. Wszystkie ikony belki są wyrównane do wspólnej osi optycznej z równymi marginesami góra/dół; karty mają 180 × 36 DIP, są kwadratowe i stykają się krawędziami; przy nadmiarze kart pojawiają się strzałki przewijania, a sidebar projektu ma przełącznik projektów i menu `+` z `Nowy plik…` / `Nowy folder…`. Sidebar styka się z paskiem kart bez szczeliny, a chevron `>` ma po lewej odstęp równy odstępowi do ikony pliku/folderu i stonowany kolor `WindowFrame`, zbliżony do obramowań/separatorów (także w ciemnym motywie). Nagłówek „PROJEKT” jest przesunięty wyżej (pierwszy wiersz sidebaru ma 38 DIP). Menu projektu i `+` mają ikony oraz zaokrąglone podświetlenie pozycji. Gutter edytora ma większy odstęp między numerami linii a kodem (14 DIP) i pozbawiony jest mocnego pionowego separatora. Menu główne zaczyna się w lewym górnym narożniku okna i nachodzi na belkę.

## Strona startowa

![Strona startowa Noteix](screenshots/01-home.png)

## Edytor i karty

![Edytor z kartami](screenshots/02-editor.png)

## Folder projektu

![Folder projektu i drzewo plików](screenshots/03-project.png)

W menu projektu dostępna jest akcja „Zamknij projekt” (po zamknięciu ostatniego pliku sidebar pozostaje otwarty, dopóki projekt nie zostanie zamknięty); menu listuje wszystkie otwarte projekty i pozwala między nimi przełączać, a „Bez projektu” wraca do trybu bez sidebaru.

![Projekt w ciemnym motywie](screenshots/19-project-dark.png)

![Menu projektu z ikonami](screenshots/20-project-menu-dark.png)

![Menu nowego pliku/folderu z ikonami i zaokrąglonym hoverem](screenshots/21-project-add-menu-dark.png)

![Hover przełącznika projektu w ciemnym motywie](screenshots/22-project-hover-dark.png)

## Porównywanie dokumentów

![Porównywanie dwóch dokumentów](screenshots/04-compare.png)

## Menu aplikacji

![Menu aplikacji](screenshots/05-menu.png)

## Ustawienia

![Ustawienia — motyw i paleta](screenshots/06-settings.png)

## Dialogi

![Dialog O aplikacji](screenshots/07-about.png)

Dialog „O aplikacji” to dwuczęściowa karta według `Design.md §5.7`: po lewej logo, nazwa, opis oraz osobne pola **Wersja** (`RC`) i **Build** (`261230014`); po prawej **Twórca BARTKU.EU**, aktywne linki **Strona internetowa** (`https://bartku.eu`) i **GitHub** (`https://github.bartku.eu`), nieaktywne sloty **Facebook** i **X** z dopiskiem `wkrótce` oraz copyright `© 2026 BARTKU.EU`. Poniżej 560 DIP panel układa się pionowo z separatorem poziomym. Dialog zamyka się krzyżykiem w pasku tytułu (bez dolnego przycisku).

![Dialog O aplikacji — motyw ciemny](screenshots/24-about-dark.png)

![Wybór dokumentów do porównania](screenshots/08-compare-dialog.png)

![Zwarty dialog nowego folderu](screenshots/18-new-folder-dialog.png)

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

Karty mają 180 × 36 DIP. Gdy nie mieszczą się w pasku, na jego końcu pojawiają się strzałki przewijania (nieaktywne na krańcach zakresu).

![Karty ze strzałkami przewijania](screenshots/14-tab-scroll.png)

Pole wyszukiwania w belce ma jedną wspólną ramkę (pigułkę), ikonę lupy po lewej, pole tekstowe bez własnej ramki i widoczny krzyżyk zamykania po prawej.

![Wyszukiwarka w belce](screenshots/15-top-search.png)

## Strona główna i ustawienia

Nowa karta domyślnie pokazuje stronę główną z kompaktowym lewym nagłówkiem (logo 44 DIP + nazwa), przyciskiem „Ustawienia strony głównej”, kafelkami akcji w trzech równych kolumnach (64 DIP wysokości, ikona + tekst w jednej linii), sekcją Ulubione oraz ostatnimi plikami i folderami.

![Ustawienia strony głównej](screenshots/16-home-settings.png)

![Ulubione na stronie głównej](screenshots/17-home-favorites.png)

## Minimapa i pasek statusu

Minimapa jest dostępna jako podgląd całego pliku po prawej stronie edytora; w prawym dolnym rogu paska statusu znajduje się przycisk `MinimapButton` (ikona panelu z miniaturą), który ją pokazuje/ukrywa. Aktywna minimapa ma akcentową ikonę i tooltip „Ukryj minimapę”; zmiana jest zapisywana w ustawieniach i działa w obu panelach. Narożnik przecięcia pasków przewijania jest przezroczysty (bez czarnego kwadratu).

![Edytor z minimapą i aktywnym przyciskiem w pasku statusu](screenshots/23-minimap-dark.png)
