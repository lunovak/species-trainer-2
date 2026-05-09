# Wikidata API Integration

Použít Wikidata API.

---

# Search endpoint

Použít:

```txt
https://www.wikidata.org/w/api.php?action=wbsearchentities&search=rys%20ostrovid&language=cs&format=json&origin=*
```

---

# Search strategy

## 1. Český search

Použít český název.

## 2. Výběr výsledku

Preferovat:
- exact label match
- organism entities
- položky s obrázkem

---

# Entity detail

Použít:
`Special:EntityData/Qxxxx.json`

Například:

```txt
https://www.wikidata.org/wiki/Special:EntityData/Q18244.json
```

---

# Získání dat

## Latin name

Preferovat:
- labels.la
- fallback labels.en

---

# Obrázek

Property:
- P18

Vrací filename.

Příklad:

```txt
Lynx_lynx_poing.jpg
```

---

# Image URL

Použít:

```txt
https://commons.wikimedia.org/wiki/Special:FilePath/Lynx_lynx_poing.jpg
```

Nepočítat hashované Commons paths ručně.

---

# Fail handling

Pokud:
- není obrázek
- není výsledek

pak:
- status = missing

---

# Ambiguous results

Pokud search vrátí více podobných výsledků:
- preferovat exact match
- jinak první validní organism entity

---

# Důležité

Nepoužívat HTML scraping.
Používat pouze API.