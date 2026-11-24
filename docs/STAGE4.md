# Etap 4 — 0.4.0-dev.1

Data: 2026-11-06. Windows, .NET 10, Avalonia 11.3.22 / AvaloniaEdit 11.3.0.

## Kolorowanie

Zastąpiono wspólną listę słów gramatykami AvaloniaEdit.TextMate 11.3.0, TextMateSharp/Grammars 1.0.65. Wybrana wersja zachowuje Avalonia 11. Źródła integracji: [pakiet](https://www.nuget.org/packages/AvaloniaEdit.TextMate/11.3.0), [dokumentacja AvaloniaEdit](https://github.com/AvaloniaUI/AvaloniaEdit#syntax-highlighting-with-textmate-grammars).

- C# i CSX: klasy/typy, modyfikatory, komentarze, interpolacja, verbatim i raw strings oraz stan wielowierszowy zapewniany przez gramatykę C#.
- XAML/AXAML i XML/MSBuild: rozpoznawanie elementów, atrybutów, przestrzeni nazw i wartości, również .csproj/.vbproj/.fsproj/.slnx/.props/.targets/.config/.resx. Dodatkowy transformer wyróżnia głowy markup extensions i typowe argumenty Binding.
- Razor: HTML i osadzony C#. Uzupełniono starszą gramatykę pakietu o blok @code oraz prawidłowe klamry; @functions i klasyczne fragmenty Razor korzystają z gramatyk bazowych.
- HTML/HTM, CSS/SCSS/Sass/Less, JS/MJS/CJS, TS, JSX/TSX, JSON/JSONC i dotychczasowe YAML/Markdown/INI/SQL.
- Palety Light+/Dark+; zmiana motywu lub rozszerzenia nie modyfikuje dokumentu i Undo. Tekstowe TXT/LOG/DAT nie otrzymują gramatyki.

## Panele

Podział pionowy działa w karcie pliku i folderu. Początkowo oba panele pokazują ten sam dokument. Każdy ma własną historię plików, kursor, zaznaczenie i pozycję przewijania. Kliknięcie, fokus lub kółko myszy wskazują aktywny panel; niebieskie podkreślenie nagłówka i dolny status odzwierciedlają ten wybór. Narzędzia oraz Ctrl+S/F/H/G/zoom dotyczą aktywnego widoku. Czcionka, zawijanie, numery linii i minimapa pozostają wspólnymi preferencjami; każdy widok zachowuje własny zoom i wyszukiwanie.

Separator reguluje proporcje. Zapamiętywane są oba rozmiary, także przy przełączaniu kart i aktywacji panelu. Przycisk obok podziału opcjonalnie synchronizuje pionową pozycję względną w dokumentach o różnej długości; nie jest to wyrównywanie różnic tekstowych.

Menu pliku w sidebarze otwiera dokument w drugim panelu. Prawy klik pokazuje menu bez zastępowania aktywnego dokumentu. Ten sam plik ma wspólny TextDocument i Undo/Redo we wszystkich widokach. Zamknięcie panelu zachowuje jego dokumenty w karcie, włącznie z niezapisanymi dokumentami bez nazwy; menu „Dokumenty w tej karcie” umożliwia ich przywrócenie. Zamknięcie karty/aplikacji chroni również ukryte zmiany. Zamknięcie lewego panelu przenosi prawy widok i jego pozycję na lewą stronę.

## Weryfikacja

Kompilacja Debug: 0 błędów, 0 ostrzeżeń. 136/136 testów: 96 Core/integracja okna i 40 Editor.

Regresje obejmują prawidłowe scope dla 26 rozszerzeń i oba motywy, rzeczywiste tokeny C# (typy, interpolacja, wielowierszowy komentarz/raw string), mieszany Razor @code, TSX, JSONC i tokeny XAML. Testy okna sprawdzają wspólny tekst/Undo, niezależne kursory i zaznaczenia, historię prawego panelu, aktywne szukanie/cofanie/zapis/status, ochronę ukrytych zmian, przełączanie kart, zapamiętanie offsetów i proporcji, zamknięcie lewego panelu, opcjonalną synchronizację oraz podział z sidebarem przy szerokości 480.

Natywna próba Windows na własnych plikach tymczasowych: otwarcie projektu, paleta C# i raw string, menu „Otwórz w drugim panelu” z zachowaniem pliku po lewej, Razor @code po prawej, aktywne podkreślenie/status, przeciąganie separatora i przełączenie prawego widoku na AXAML. Zakończono bez zmiany treści plików. Zapis i ochrona zmian zweryfikowane automatycznie w izolowanych plikach.

## Granice

- Jest to kolorowanie składni, nie analiza Roslyn, projektów .NET ani kompilacja Razor. Nietypowe zagnieżdżenia języków i nowe konstrukcje mogą wymagać dalszych reguł; nie deklarujemy zgodności semantycznej z Visual Studio.
- Overlay XAML jest uzupełnieniem XML na poziomie pojedynczej linii, a nie parserem Binding ani walidatorem markup extensions.
- Stan paneli nie przetrwa ponownego uruchomienia programu — sesje i odzyskiwanie są etapem 6. Ukryte niezapisane dokumenty pozostają w pamięci do zamknięcia karty; nie jest to odzyskiwanie po awarii.
- Synchronizacja jest proporcjonalna, bez mapowania zmienionych linii; porównywanie jest kolejnym etapem.
- Brak nowego testu obciążeniowego bardzo dużych plików i pełnej weryfikacji Surface Go 2 / natywnego DPI / dotyku. Powiadomienie o pliku ponad 20 MB pozostaje aktywne.
- Nie tworzono instalatora, Linux ani wariantu self-contained.
