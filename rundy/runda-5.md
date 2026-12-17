# Runda 5 — wynik z prośby poprawionej przez model (meta-prompt)

## Meta-prompt wysłany do modelu

> To jest moja prośba do agenta kodującego. Nie wykonuj jej.
> Wypisz, czego w niej brakuje, żeby wynik był jednoznaczny, i zaproponuj poprawioną wersję.
>
> Zrób notatnik: pole na tytuł, pole na treść, przycisk zapisu i lista zapisanych notatek. Notatki mają być zapisywane do pliku.

## Poprawiona prośba zaproponowana przez model (skrót)

Model zauważył 6 grup brakujących decyzji (technologia/framework, format i ścieżka pliku, struktura danych i walidacja, zachowanie listy/UI, trwałość i obsługa błędów, struktura projektu) i zaproponował m.in.:
- Python 3 + `tkinter` (`notatnik.py`) zamiast Avalonii;
- jeden plik `notes.json` (`UTF-8`) ze strukturą `id` (UUID), `title`, `content`, `created_at` (ISO 8601);
- walidację pustych pól, dopuszczanie duplikatów tytułów, podgląd treści po kliknięciu, odczyt przy starcie oraz obsługę błędów I/O.

## Plik powstały na dysku: `notes.json`

```json
[
  {
    "id": "6f8dced2-0d9d-4705-aa2a-10583dc67be6",
    "title": "Zakupy na piątek",
    "content": "mleko\nchleb",
    "created_at": "2026-12-17T09:53:18+01:00"
  },
  {
    "id": "748cacf7-730b-4d1a-b450-f8fbbcf42918",
    "title": "Pomysł na projekt",
    "content": "minutnik z historią sesji",
    "created_at": "2026-12-17T09:53:18+01:00"
  }
]
```

**Porównanie z rundą 2:** model poprawił czytelność polskich znaków (`UTF-8` bez ucieczek `\uXXXX`) i uporządkował strukturę danych, ale jednocześnie sam dopisał wymagania, których nikt nie zamawiał (zmiana technologii na Python + `tkinter`, format `notes.json` zamiast `notatki.md`, pola `id` UUID oraz podgląd klikniętej notatki).
