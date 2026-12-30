# Noteix — wizualny mockup panelu „O aplikacji”

Mockup przygotowany **przed wdrożeniem** zmian w aplikacji, na podstawie
`Design.md §5.7 About panel (Avalonia desktop)` (sekcji brakuje w repo —
obowiązuje kopia z `mockups/about/rollout/Design-5.7-About-panel.md`) oraz
obecnych tokenów motywu Noteix.

## Pliki

- `noteix-about-dark.png` — wariant szeroki, motyw ciemny.
- `noteix-about-light.png` — wariant szeroki, motyw jasny.
- `noteix-about-narrow-dark.png` — wariant wąski (< 560 DIP), układ pionowy, motyw ciemny.
- `render-mockup.py` — skrypt źródłowy renderujący mockupy (Pillow).

## Przyjęty układ

- Dialog „O aplikacji” z dotychczasowym paskiem tytułu Noteix (34 DIP). W finalnym wdrożeniu (build 261230010) usunięto dolny przycisk **Zamknij** — okno zamyka się krzyżykiem paska tytułu.
- Jedna karta z promieniem 10 DIP, obramowaniem 1 DIP i separatorem 1 DIP.
- Szerokość ≥ 560 DIP: dwie kolumny (aplikacja ok. 1,5×, twórca ok. 1×), separator pionowy, padding 24 × 20 DIP.
- Szerokość < 560 DIP: układ pionowy, separator poziomy, padding 16 DIP, mniejsze logo (48 DIP zamiast 56 DIP).
- Lewa część: logo, nazwa `Noteix`, opis, osobne pola `Wersja` (`RC`) i `Build` (`261230008`) — wartości pochodzą z metadanych builda.
- Prawa część: `TWÓRCA` / `BARTKU.EU`, linki w kolejności:
  - **Strona internetowa** → `https://bartku.eu` (aktywny, ikona globusa, strzałka zewnętrzna),
  - **GitHub** → `https://github.bartku.eu` (aktywny, ikona GitHub, strzałka zewnętrzna),
  - **Facebook** → nieaktywny slot `wkrótce`,
  - **X** → nieaktywny slot `wkrótce`,
  - copyright `© 2026 BARTKU.EU` przypięty do dołu.
- Docelowo panel obsłuży teksty PL/EN, fokus klawiaturowy, tooltipy i nazwy dostępności linków.

## Braki

- W repozytorium `Design.md` nie ma jeszcze sekcji `### 5.7 About panel (Avalonia desktop)` — nie edytowano `Design.md` zgodnie z poleceniem.
- W `/workspace/Projects/mockups/about/` nie ma mockupu dedykowanego Noteix (są tylko Courier, PromptLama i Pixicon); układ oparto na standardzie §5.7 i ogólnej strukturze mockupów.
