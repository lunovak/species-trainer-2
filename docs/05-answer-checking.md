# Answer Checking

Implementuj vyhodnocení odpovědí.

---

# Normalization

Před porovnáním:
- lowercase
- trim
- odstranit diakritiku

Například:
- "Rys Ostrovid"
- "rys ostrovid "
- "RYS OSTROVID"

musí být stejné.

---

# Fuzzy matching

Implementuj jednoduchý Levenshtein distance.

Pravidlo:
- distance <= 2 => correct

---

# Výsledky

Na konci zobrazit:

```txt
15 / 20
75 %
```

A seznam:
- správná odpověď
- odpověď uživatele

---

# Retry

Tlačítko:
- "Zkusit znovu"

---

# Důležité

Nepoužívat externí knihovny.
Implementovat vlastní jednoduchou funkci.