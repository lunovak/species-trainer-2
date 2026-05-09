# Dataset Builder

Vytvoř .NET 8 console aplikaci:
`SpeciesTrainer.DatasetBuilder`

---

# Command line

Aplikace:

```bash
dotnet run input.txt
```

Výstup:
- dataset.json

---

# Parsing input

Implementuj parser textového souboru.

Pravidla:
- řádky CAPS = kategorie
- ostatní řádky = organismus
- prázdné řádky ignorovat

---

# Model

```csharp
public class SpeciesItem
{
    public string Category { get; set; }
    public string NameCs { get; set; }
    public string? NameLatin { get; set; }
    public string? WikidataId { get; set; }
    public string? ImageUrl { get; set; }
    public string Status { get; set; }
}
```

Status:
- ok
- missing
- ambiguous

---

# Workflow

Pro každý organismus:

1. search entity ve Wikidata API
2. vyber nejlepší výsledek
3. načti detail entity
4. získat:
   - latin name
   - image
   - wikidata id
5. vytvořit SpeciesItem

---

# HTTP

Použít:
- HttpClient singleton
- async/await

---

# JSON

Použít:
- System.Text.Json
- WriteIndented = true

---

# Error handling

Při failu:
- pokračovat dál
- nezastavit aplikaci

Logovat:
- missing image
- no result
- ambiguous result

---

# Důležité

Kód má být:
- jednoduchý
- čitelný
- malý

Nepoužívat:
- repository pattern
- CQRS
- mediatr
- dependency injection frameworky