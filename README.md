# Species Trainer

Webová aplikace pro poznávání organismů podle obrázků. Funguje offline po vygenerování datasetu.

---

## Struktura projektu

```
DatasetBuilder/   – .NET 8 konzolová aplikace (generuje dataset.json)
frontend/         – Statická webová aplikace (index.html + app.js + styles.css)
```

---

## 1. Vytvoření datasetu

### Připrav input.txt

```txt
SAVCI
rys ostrovid
vlk obecný
medvěd hnědý

PTÁCI
orel skalní
čáp bílý

ROSTLINY
konvalinka vonná
sasanka hajní
```

Pravidla:
- Řádky CAPS = kategorie
- Ostatní řádky = název organismu česky
- Prázdné řádky jsou ignorovány

### Spusť DatasetBuilder

```bash
cd DatasetBuilder
dotnet run input.txt
```

Výstup: `dataset.json` ve složce, odkud byl příkaz spuštěn.

Přesuň `dataset.json` do složky `frontend/`.

---

## 2. Spuštění frontendu

Otevři `frontend/index.html` v prohlížeči.

> Kvůli bezpečnostním omezením prohlížeče je potřeba servovat soubory přes lokální HTTP server, ne přímo ze souborového systému.

Jednoduché spuštění:

```bash
cd frontend
python -m http.server 8080
```

Pak otevři: [http://localhost:8080](http://localhost:8080)

---

## Režimy aplikace

### Flashcards

- Zobrazí obrázek organismu
- Po kliknutí na „Ukázat odpověď" se zobrazí český a latinský název
- Tlačítko „Další" přejde na další kartu

### Test

- Zobrazí obrázek, uživatel napíše název
- Vyhodnocení je na konci (ne okamžitě)
- Povolena překlepy (Levenshtein distance ≤ 2)
- Na konci: skóre, procenta, přehled chyb
- Tlačítko „Zkusit znovu"

### Filtr kategorií

Dropdown umožňuje procházet pouze jednu kategorii.

---

## Technologie

- **DatasetBuilder**: C# / .NET 8, `System.Text.Json`, Wikidata API
- **Frontend**: Vanilla JS, HTML, CSS – žádné závislosti, žádný build step

---

## Ukázka dataset.json

```json
[
  {
    "category": "SAVCI",
    "nameCs": "rys ostrovid",
    "nameLatin": "Lynx lynx",
    "wikidataId": "Q18244",
    "imageUrl": "https://commons.wikimedia.org/wiki/Special:FilePath/Lynx_lynx_poing.jpg",
    "status": "ok"
  }
]
```

---

## GitHub Pages

Aplikace je nasazena automaticky při každém push do větve `main`.

### Jak zapnout

1. Jdi do **Settings → Pages** repozitáře na GitHubu.
2. Nastav **Source** na **GitHub Actions**.
3. Push do `main` spustí workflow `.github/workflows/deploy.yml`.

### URL aplikace

Po úspěšném nasazení bude aplikace dostupná na:

```
https://lunovak.github.io/species-trainer-2/
```

> `dataset.json` musí být součástí složky `frontend/` a commitnutý do repozitáře.

---

## Screenshot

![Flashcard mode](docs/screenshot-flashcard.png)
![Test results](docs/screenshot-results.png)
