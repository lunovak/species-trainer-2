# Test Results - Wikipedia Links

Rozšířit obrazovku výsledků testu.

---

# Cíl

Po dokončení testu:
- zobrazit seznam chybných odpovědí
- každá položka má klikací odkaz na Wikipedii

To umožní:
- rychlé doučení organismů
- snadné otevření detailu
- lepší vzdělávací UX

---

# Dataset

Dataset již obsahuje:

```csharp
public string? WikipediaUrl { get; set; }
```

Použít tuto hodnotu.

---

# Výsledkový layout

Pro každou chybnou odpověď zobrazit:

```txt
[miniatura]

Správně:
Rys ostrovid
Lynx lynx

Vaše odpověď:
rys horsky

Krátký popis...

[ Otevřít Wikipedii ]
```

---

# Wikipedia button

Použít:
- target="_blank"
- rel="noopener noreferrer"

Text:
- "Otevřít Wikipedii"

---

# Obrázek

Použít:
- menší thumbnail
- stejný imageUrl jako ve flashcards

---

# Styling

Výsledky mají být:
- přehledné
- snadno scrollovatelné
- dobře použitelné na mobilu

Každá chyba:
- samostatná karta
- jemné odsazení
- border nebo background

---

# Summary

Pokud existuje Summary:
- zobrazit zkrácený text

Max:
- cca 2–3 řádky

---

# Missing Wikipedia URL

Pokud WikipediaUrl není:
- nezobrazovat tlačítko

UI se nesmí rozbít.

---

# Accessibility

- alt text pro obrázky
- focusable links
- keyboard friendly

---

# Mobile UX

Na mobilu:
- vertikální layout
- velké klikací tlačítko
- obrázek nad textem

---

# Důležité

Nepoužívat modal windows.
Nepoužívat popupy.

Pouze normální odkazy do nového tabu.