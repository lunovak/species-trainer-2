// ── Data ────────────────────────────────────────────────────
let allItems = [];
let filteredItems = [];

// ── State ────────────────────────────────────────────────────
let currentMode = 'flashcards';
let fcIndex = 0;
let testIndex = 0;
let testAnswers = []; // { item, userAnswer, correct }

// ── DOM refs ─────────────────────────────────────────────────
const btnFlashcards    = document.getElementById('btn-flashcards');
const btnTest          = document.getElementById('btn-test');
const categoryFilter   = document.getElementById('category-filter');

const modeFlashcards   = document.getElementById('mode-flashcards');
const modeTest         = document.getElementById('mode-test');

// Flashcard elements
const fcImage          = document.getElementById('fc-image');
const fcAnswer         = document.getElementById('fc-answer');
const fcNameCs         = document.getElementById('fc-name-cs');
const fcNameLatin      = document.getElementById('fc-name-latin');
const fcSummary        = document.getElementById('fc-summary');
const fcWikiLink       = document.getElementById('fc-wiki-link');
const btnShowAnswer    = document.getElementById('btn-show-answer');
const btnNextFc        = document.getElementById('btn-next-fc');
const fcProgress       = document.getElementById('fc-progress');
const fcEmpty          = document.getElementById('fc-empty');
const flashcard        = document.getElementById('flashcard');

// Test elements
const testImage        = document.getElementById('test-image');
const testInput        = document.getElementById('test-input');
const testForm         = document.getElementById('test-form');
const testProgress     = document.getElementById('test-progress');
const testQuestion     = document.getElementById('test-question');
const testResults      = document.getElementById('test-results');
const testScore        = document.getElementById('test-score');
const resultCards      = document.getElementById('result-cards');
const btnRetry         = document.getElementById('btn-retry');
const testEmpty        = document.getElementById('test-empty');

// ── Utilities ────────────────────────────────────────────────

function shuffle(arr) {
  const a = [...arr];
  for (let i = a.length - 1; i > 0; i--) {
    const j = Math.floor(Math.random() * (i + 1));
    [a[i], a[j]] = [a[j], a[i]];
  }
  return a;
}

function removeDiacritics(str) {
  return str.normalize('NFD').replace(/[\u0300-\u036f]/g, '');
}

function normalize(str) {
  return removeDiacritics(str.toLowerCase().trim());
}

// Levenshtein distance
function levenshtein(a, b) {
  const m = a.length, n = b.length;
  const dp = Array.from({ length: m + 1 }, (_, i) =>
    Array.from({ length: n + 1 }, (_, j) => (i === 0 ? j : j === 0 ? i : 0))
  );
  for (let i = 1; i <= m; i++) {
    for (let j = 1; j <= n; j++) {
      dp[i][j] = a[i - 1] === b[j - 1]
        ? dp[i - 1][j - 1]
        : 1 + Math.min(dp[i - 1][j], dp[i][j - 1], dp[i - 1][j - 1]);
    }
  }
  return dp[m][n];
}

function isCorrect(expected, userInput) {
  const a = normalize(expected);
  const b = normalize(userInput);
  return levenshtein(a, b) <= 2;
}

// ── Load dataset ─────────────────────────────────────────────

async function loadDataset() {
  try {
    const res = await fetch('dataset.json');
    if (!res.ok) throw new Error(`HTTP ${res.status}`);
    const data = await res.json();
    allItems = data.filter(x => x.imageUrl); // only items with images
  } catch (e) {
    allItems = [];
    console.error('Failed to load dataset.json:', e);
  }
  populateCategories();
  applyFilter();
}

function populateCategories() {
  const cats = [...new Set(allItems.map(x => x.category))].sort();
  cats.forEach(cat => {
    const opt = document.createElement('option');
    opt.value = cat;
    opt.textContent = cat;
    categoryFilter.appendChild(opt);
  });
}

function applyFilter() {
  const cat = categoryFilter.value;
  const source = cat ? allItems.filter(x => x.category === cat) : allItems;
  filteredItems = shuffle(source);
  resetFlashcards();
  resetTest();
}

// ── Navigation ───────────────────────────────────────────────

function setMode(mode) {
  currentMode = mode;

  btnFlashcards.classList.toggle('active', mode === 'flashcards');
  btnTest.classList.toggle('active', mode === 'test');
  btnFlashcards.setAttribute('aria-pressed', mode === 'flashcards');
  btnTest.setAttribute('aria-pressed', mode === 'test');

  modeFlashcards.classList.toggle('active', mode === 'flashcards');
  modeFlashcards.classList.toggle('hidden', mode !== 'flashcards');
  modeTest.classList.toggle('hidden', mode !== 'test');
}

btnFlashcards.addEventListener('click', () => setMode('flashcards'));
btnTest.addEventListener('click', () => setMode('test'));
categoryFilter.addEventListener('change', applyFilter);

// ── Flashcards ───────────────────────────────────────────────

function resetFlashcards() {
  fcIndex = 0;
  if (filteredItems.length === 0) {
    flashcard.classList.add('hidden');
    fcEmpty.classList.remove('hidden');
    return;
  }
  flashcard.classList.remove('hidden');
  fcEmpty.classList.add('hidden');
  showFlashcard();
}

function showFlashcard() {
  const item = filteredItems[fcIndex];
  fcImage.src = item.imageUrl || '';
  fcImage.alt = item.nameCs || 'Organismus';
  fcNameCs.textContent = item.nameCs || '';
  fcNameLatin.textContent = item.nameLatin || '';
  fcSummary.textContent = item.summary || '';
  if (item.wikipediaUrl) {
    fcWikiLink.href = item.wikipediaUrl;
    fcWikiLink.classList.remove('hidden');
  } else {
    fcWikiLink.classList.add('hidden');
  }
  fcAnswer.classList.add('hidden');
  btnShowAnswer.classList.remove('hidden');
  btnNextFc.classList.add('hidden');
  fcProgress.textContent = `${fcIndex + 1} / ${filteredItems.length}`;
}

btnShowAnswer.addEventListener('click', () => {
  fcAnswer.classList.remove('hidden');
  btnShowAnswer.classList.add('hidden');
  btnNextFc.classList.remove('hidden');
  btnNextFc.focus();
});

btnNextFc.addEventListener('click', () => {
  fcIndex = (fcIndex + 1) % filteredItems.length;
  showFlashcard();
});

// ── Test ─────────────────────────────────────────────────────

function resetTest() {
  testIndex = 0;
  testAnswers = [];
  testResults.classList.add('hidden');
  testEmpty.classList.add('hidden');

  if (filteredItems.length === 0) {
    testQuestion.classList.add('hidden');
    testEmpty.classList.remove('hidden');
    return;
  }

  testQuestion.classList.remove('hidden');
  showTestQuestion();
}

function showTestQuestion() {
  const item = filteredItems[testIndex];
  testImage.src = item.imageUrl || '';
  testImage.alt = item.nameCs || 'Organismus';
  testInput.value = '';
  testProgress.textContent = `${testIndex + 1} / ${filteredItems.length}`;
  testInput.focus();
}

testForm.addEventListener('submit', e => {
  e.preventDefault();
  const item = filteredItems[testIndex];
  const userAnswer = testInput.value.trim();
  if (!userAnswer) return;

  const correct = isCorrect(item.nameCs, userAnswer);
  testAnswers.push({ item, userAnswer, correct });

  testIndex++;
  if (testIndex < filteredItems.length) {
    showTestQuestion();
  } else {
    showTestResults();
  }
});

function showTestResults() {
  testQuestion.classList.add('hidden');
  testResults.classList.remove('hidden');

  const total = testAnswers.length;
  const correctCount = testAnswers.filter(x => x.correct).length;
  const pct = Math.round((correctCount / total) * 100);
  testScore.textContent = `${correctCount} / ${total}  (${pct} %)`;

  resultCards.innerHTML = '';
  testAnswers.forEach(({ item, userAnswer, correct }) => {
    const card = document.createElement('div');
    card.className = `result-card ${correct ? 'result-correct' : 'result-wrong'}`;

    const img = item.imageUrl
      ? `<img class="result-thumb" src="${escHtml(item.imageUrl)}" alt="${escHtml(item.nameCs)}" loading="lazy" />`
      : '';

    const summary = item.summary
      ? `<p class="result-summary">${escHtml(item.summary)}</p>`
      : '';

    const wikiBtn = item.wikipediaUrl
      ? `<a class="result-wiki-btn" href="${escHtml(item.wikipediaUrl)}" target="_blank" rel="noopener noreferrer">Otevřít Wikipedii</a>`
      : '';

    card.innerHTML = `
      ${img}
      <div class="result-body">
        <div class="result-verdict ${correct ? 'correct' : 'wrong'}">${correct ? '✓ Správně' : '✗ Chybně'}</div>
        <div class="result-names">
          <span class="result-label">Správně:</span>
          <strong>${escHtml(item.nameCs)}</strong>
          ${item.nameLatin ? `<span class="latin">${escHtml(item.nameLatin)}</span>` : ''}
        </div>
        ${correct ? '' : `<div class="result-user">
          <span class="result-label">Tvoje odpověď:</span>
          <span class="wrong-text">${escHtml(userAnswer)}</span>
        </div>`}
        ${summary}
        ${wikiBtn}
      </div>
    `;
    resultCards.appendChild(card);
  });
}

btnRetry.addEventListener('click', () => {
  filteredItems = shuffle(filteredItems);
  resetTest();
});

function escHtml(str) {
  return str
    .replace(/&/g, '&amp;')
    .replace(/</g, '&lt;')
    .replace(/>/g, '&gt;')
    .replace(/"/g, '&quot;');
}

// ── Init ─────────────────────────────────────────────────────
loadDataset();
