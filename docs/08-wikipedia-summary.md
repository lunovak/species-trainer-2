# Wikipedia Summary Integration

Rozšířit dataset builder o krátký popis organismu.

---

# Cíl

Ke každému organismu uložit:
- krátký textový popis
- ideálně první odstavec z Wikipedie

Text se bude zobrazovat:
- ve flashcard režimu
- po odkrytí odpovědi

---

# Dataset model

Rozšířit:

```csharp
public string? Summary { get; set; }
public string? WikipediaUrl { get; set; }
```

---

# Použité API

Použít Wikipedia REST API summary endpoint.

Příklad:

```txt
https://cs.wikipedia.org/api/rest_v1/page/summary/Rys_ostrovid
```

---

# Workflow

## 1. Získání Wikipedia page title

Z Wikidata entity:
- použít český sitelink

Například:
- cswiki -> "Rys ostrovid"

---

## 2. Summary request

Zavolat:
- REST summary endpoint

---

# Získaná data

Uložit:
- extract
- canonical page URL

---

# Preferovaný jazyk

1. čeština
2. fallback angličtina

---

# Délka textu

Použít:
- krátký summary
- ne celý článek

Maximálně:
- cca 300 znaků

Pokud je text delší:
- zkrátit

---

# Error handling

Pokud summary není dostupné:
- Summary = null

Aplikace nesmí spadnout.

---

# Frontend

Ve flashcards:
- po odkrytí zobraz:
  - český název
  - latinský název
  - krátký popis
  - odkaz na Wikipedii

---

# UI

Wikipedia odkaz:
- otevřít do nového tabu

---

# Rate limiting

Použít:
- stejný HttpClient
- stejný User-Agent
- malé delay

Nepoužívat paralelní requesty.

---

# Důležité

Nepoužívat HTML scraping článků.
Používat pouze REST API.