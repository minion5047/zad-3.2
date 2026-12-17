# Notatnik (Zadanie 3.2)

Aplikacja desktopowa w **Avalonia UI (.NET 10)** zapisująca notatki do pliku `notatki.md` w folderze projektu z użyciem formatu z rundy 4:

- najnowsza notatka znajduje się na górze pliku;
- polskie znaki są zapisywane i odczytywane w UTF-8 bez ucieczek `\uXXXX`;
- zapis wielokrotny (5+ wpisów) i ponowne uruchomienie aplikacji zachowują wszystkie wpisy wraz z ich oryginalnym czasem zapisu;
- blok `try / catch` w [MainWindow.axaml.cs](MainWindow.axaml.cs) obsługuje błędy zapisu (np. plik tylko do odczytu) i wyświetla komunikat w `StatusText`.

## Uruchomienie

```bash
dotnet build
dotnet run
```

---

## Powtórka rundy 1 (`rundy/runda-1-powtorka.md`)

Druga próba z identyczną jednozdaniową prośbą z rundy 1 dała inny wynik niż pierwsza:

- **Co się różni między `rundy/runda-1.md` a `rundy/runda-1-powtorka.md`:**
  - zmieniła się nazwa i lokalizacja pliku (`notatki.json` w folderze projektu vs `notes.json` w `AppContext.BaseDirectory`);
  - odwróciła się kolejność wpisów w pliku (od najstarszej przez `Add` w pierwszym uruchomieniu vs od najnowszej na górze przez `Insert(0, ...)` w powtórce);
  - zmienił się typ znacznika czasu (`DateTime` vs `DateTimeOffset`).
- **Wpływ niedeterministyczności na rundy 1–4:**
  Niedeterministyczność modelu potrafi sama zmienić detale takie jak nazwa pliku czy kolejność wpisów przy nieprecyzyjnej prośbie, jednak zasadniczy skok między rundami 1–4 — przejście z przypadkowego JSON-a z kodami `\uXXXX` na dokładnie zamówiony układ Markdown w `notatki.md` z myślnikiem `—` i obsługą wielolinijkowości — wynika niemal w całości z dopisania formatu i różnorodnych przykładów, a nie z losowości.

---

## Rada z zaleceń producenta modelu (Google — Gemini)

- **Wybrana rada (nieomawiana na lekcji):** *Use consistent structure* / *Define parameters & Constraints* — wyraźne oddzielenie sekcji formatu, ograniczeń i warunków brzegowych (np. tagami XML lub nagłówkami Markdown) oraz jawne doprecyzowanie niejednoznacznych przypadków.
- **Źródło:** [Prompt design strategies — Core prompting principles (Google AI for Developers)](https://ai.google.dev/gemini-api/docs/prompting-strategies#core-prompting-principles)
- **Data odczytania:** `2026-12-17`
- **Co zmieniła w moim notatniku:** Jawne wydzielenie sekcji ograniczeń i przypadków brzegowych sprawiło, że notatnik pomija całkowicie puste wpisy, nie rozbija wielolinijkowych notatek z pustą linią w środku przy ponownym wczytywaniu `notatki.md` oraz odczytuje z nagłówka oryginalny czas zapisu zamiast nadpisywać go bieżącą godziną.
