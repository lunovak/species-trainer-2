# GitHub Pages Deployment

Cíl:
Hostovat frontend aplikaci zdarma pomocí GitHub Pages.

Frontend je čistá statická aplikace:
- index.html
- app.js
- styles.css
- dataset.json

Není potřeba backend.

---

# Struktura

```txt
repo-root/
  frontend/
    index.html
    app.js
    styles.css
    dataset.json
```

---

# GitHub Pages Setup

Použít:
- branch: main
- folder: /frontend

---

# Požadavky

Vytvoř:
- jednoduchý deployment workflow
- minimum konfigurace

---

# GitHub Actions

Použít GitHub Actions pro automatický deploy.

Workflow:
- při push do main
- deploy frontend folder na GitHub Pages

---

# Workflow file

Vytvoř:

```txt
.github/workflows/deploy.yml
```

Použij:
- official GitHub Pages actions
- žádné externí deploy tools

---

# Frontend requirements

Frontend musí fungovat:
- bez build step
- bez npm install
- bez bundleru

Pouze statické soubory.

---

# README update

Doplnit README:
- jak zapnout GitHub Pages
- kde najít URL aplikace

---

# Důležité

Preferovat:
- maximální jednoduchost
- minimum konfigurace

Nepoužívat:
- Vite
- Webpack
- React build
- Node tooling