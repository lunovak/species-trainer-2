# Species Trainer - Project Overview

Cíl projektu:
Jednoduchá webová aplikace pro poznávání organismů podle obrázků.

Projekt je určen:
- pro osobní použití
- pro rodinu
- pro jednoduché lokální spuštění

Důležité:
- minimální složitost
- minimum závislostí
- žádný backend server
- žádná databáze
- žádná autentizace

---

# Architektura

Projekt má dvě části:

## 1. Dataset Builder

.NET 8 console aplikace.

Úkol:
- načíst textový seznam druhů
- vyhledat organismy ve Wikidatech
- vytvořit dataset.json

Používá:
- Wikidata API
- Wikimedia Commons image URLs

---

## 2. Frontend

Statická webová aplikace:
- index.html
- app.js
- styles.css

Frontend:
- načte dataset.json
- zobrazí flashcards
- zobrazí testovací režim

Frontend NESMÍ:
- komunikovat s Wikidata API
- mít backend
- mít build step

---

# Technologie

## Backend
- C#
- .NET 8

## Frontend
- Vanilla JavaScript
- HTML
- CSS

Nepoužívat:
- React
- Angular
- Vue
- Node backend
- databázi

---

# Workflow

```txt
input.txt
   ↓
DatasetBuilder
   ↓
dataset.json
   ↓
Frontend app
```

---

# Dataset format

```json
[
  {
    "category": "SAVCI",
    "nameCs": "rys ostrovid",
    "nameLatin": "Lynx lynx",
    "wikidataId": "Q18244",
    "imageUrl": "https://commons.wikimedia.org/wiki/Special:FilePath/Lynx_lynx_poing.jpg"
  }
]
```

---

# Input format

```txt
SAVCI
rys ostrovid
vlk obecný

ROSTLINY
sasanka hajní
```

Pravidla:
- CAPS řádek = kategorie
- ostatní řádky = organismy
- prázdné řádky ignorovat

---

# Priorities

1. jednoduchost
2. robustnost
3. čitelnost
4. minimum dependencies

Neoptimalizovat předčasně.