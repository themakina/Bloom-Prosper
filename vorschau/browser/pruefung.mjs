// Browserprüfung der gebauten Vorschau (Ausgabe von vorschau/build.py --output DIR). Das Skript stellt DIR über
// einen lokalen Webserver bereit, öffnet die Vorschau in Chromium ohne Bildausgabe und spielt den Weg aus
// vorschau/README.md mit echten Klicks: Handkorb, Sortiment, Einkaufsliste, Rundgang, Kasse, Abholung, Beet und
// Fortsetzen nach dem Neuladen. Es prüft WebGL 2, dass die Szene gezeichnet wird, und dass weder Skriptfehler noch
// Fehlermeldungen, Warnungen von Three.js oder fehlgeschlagene Anfragen auftreten. Bilder werden nicht gespeichert.
// Aufruf: npm ci && npx playwright install chromium && node pruefung.mjs DIR
// BLOOM_BROWSER=<Pfad> nutzt ein vorhandenes Chromium statt der zu Playwright passenden Fassung.
import assert from 'node:assert/strict';
import fs from 'node:fs/promises';
import http from 'node:http';
import path from 'node:path';
import { chromium } from 'playwright';

const root = path.resolve(process.argv[2] ?? '');
assert((await fs.stat(path.join(root, 'index.html'))).isFile(), 'Aufruf: node pruefung.mjs <Ausgabe von build.py>');
const types = {
  '.html': 'text/html; charset=utf-8',
  '.js': 'text/javascript; charset=utf-8',
  '.css': 'text/css; charset=utf-8',
  '.json': 'application/json',
  '.wasm': 'application/wasm',
  '.svg': 'image/svg+xml',
  '.woff': 'font/woff',
  '.txt': 'text/plain; charset=utf-8',
};
const server = http.createServer(async (req, res) => {
  let name = decodeURIComponent(new URL(req.url, 'http://localhost').pathname);
  if (name.endsWith('/')) name += 'index.html';
  const file = path.join(root, name);
  try {
    if (!file.startsWith(root + path.sep)) throw Error('außerhalb');
    const body = await fs.readFile(file);
    res.writeHead(200, { 'content-type': types[path.extname(file)] ?? 'application/octet-stream' }).end(body);
  } catch {
    res.writeHead(404).end();
  }
});
await new Promise((resolve) => server.listen(0, '127.0.0.1', resolve));
const url = `http://127.0.0.1:${server.address().port}/`;

// /dev/shm ist in Containern oft knapp. WebGL ohne Grafikkarte läuft über SwiftShader, das Playwright selbst einschaltet.
const browser = await chromium.launch({
  executablePath: process.env.BLOOM_BROWSER || undefined,
  args: ['--disable-dev-shm-usage'],
});
const problems = [];
let notes = 0;
const page = await browser.newPage({ viewport: { width: 1440, height: 840 } });
// Hinweise in #feedback leert die Vorschau nach 3,7 s (Probleme nach 6,3 s). Mit Software-Grafik kann schon das
// erste Bild nach dem Neuladen länger dauern, dann wäre ein Hinweis beim Lesen schon fort. Darum schreibt die Seite
// jeden Hinweis in dem Moment mit, in dem er erscheint, auch nach jedem Neuladen.
await page.addInitScript(() => {
  window.bloomHinweise = [];
  document.addEventListener('DOMContentLoaded', () => {
    const el = document.querySelector('#feedback');
    if (!el) return;
    new MutationObserver(() => {
      const t = el.textContent.replace(/\s+/g, ' ').trim();
      if (t) window.bloomHinweise.push(t);
    }).observe(el, { childList: true, characterData: true, subtree: true });
  });
});
page.on('pageerror', (e) => problems.push('Skriptfehler: ' + e.message));
page.on('requestfailed', (r) => problems.push('Anfrage fehlgeschlagen: ' + r.url() + ' ' + r.failure()?.errorText));
page.on('response', (r) => r.status() >= 400 && problems.push('HTTP ' + r.status() + ': ' + r.url()));
page.on('console', (m) => {
  if (m.type() === 'error') problems.push('Fehlermeldung: ' + m.text());
  else if (m.type() === 'warning' && /THREE/.test(m.text())) problems.push('Three.js: ' + m.text());
  else if (m.type() === 'warning') notes++; // etwa Leistungshinweise von SwiftShader zu ReadPixels
});
function check() {
  assert.deepEqual(problems, [], problems.join('\n'));
}
// Beträge stehen mit geschütztem Leerzeichen vor dem Eurozeichen.
const text = async (selector) => (await page.textContent(selector)).replace(/\s+/g, ' ').trim();
// Verlangt, dass seit der letzten Abfrage ein passender Hinweis erschienen ist. Er darf noch bis zu 30 s auf sich
// warten lassen, etwa bis die Spielfigur ihren Weg beendet hat.
let heardUpTo = 0;
async function heard(expected) {
  const found = await page
    .waitForFunction(
      ([from, source]) => window.bloomHinweise.slice(from).some((t) => new RegExp(source).test(t)),
      [heardUpTo, expected.source],
      { timeout: 30000 },
    )
    .then(
      () => true,
      () => false,
    );
  const fresh = await page.evaluate((from) => window.bloomHinweise.slice(from), heardUpTo);
  heardUpTo += fresh.length;
  assert(found, `Hinweis ${expected} fehlt, erschienen sind: ${JSON.stringify(fresh)}`);
}
async function click(action, key = '') {
  const selector = `button[data-a="${action}"]${key ? `[data-key="${key}"]` : ''}:visible:not([disabled])`;
  await page.locator(selector).first().click();
}
// Arbeiten der Spielfigur laufen in Echtzeit, die Leiste #work zeigt sie an.
async function settle() {
  const busy = await page.waitForSelector('#work', { state: 'visible', timeout: 5000 }).catch(() => null);
  // Einmal auf 5×, die schnellste Stufe der Vorschau. Sie gilt bis zum Neuladen.
  if (busy && (await text('#speed')) === '2×') await page.click('#speed', { timeout: 2000 }).catch(() => {});
  await page.waitForSelector('#work', { state: 'hidden', timeout: 300000 });
}
async function open() {
  const start = Date.now();
  heardUpTo = 0;
  await page.goto(url);
  await page.waitForSelector('#intro', { state: 'hidden', timeout: 180000 });
  return (Date.now() - start) / 1000;
}

const seconds = await open();
check();
assert.equal(await text('#mode'), '3D', 'WebGL 2 fehlt, die Vorschau zeigt den Lageplan');
const gpu = await page.evaluate(() => {
  const gl = document.querySelector('#world').getContext('webgl2');
  const info = gl.getExtension('WEBGL_debug_renderer_info');
  return gl.getParameter(info ? info.UNMASKED_RENDERER_WEBGL : gl.RENDERER);
});
// Nach dem eigenen Bild der Vorschau im selben Animationsschritt einige Bildpunkte lesen.
const colours = await page.evaluate(
  () =>
    new Promise((resolve) =>
      requestAnimationFrame(() => {
        const gl = document.querySelector('#world').getContext('webgl2');
        const px = new Uint8Array(4),
          seen = new Set();
        for (let y = 1; y < 10; y++)
          for (let x = 1; x < 16; x++) {
            gl.readPixels(
              Math.floor((gl.drawingBufferWidth * x) / 16),
              Math.floor((gl.drawingBufferHeight * y) / 10),
              1,
              1,
              gl.RGBA,
              gl.UNSIGNED_BYTE,
              px,
            );
            seen.add(px.join());
          }
        resolve(seen.size);
      }),
    ),
);
assert(colours >= 12, `Die Szene wirkt leer (${colours} Farben an 135 Stellen)`);
assert.equal(await text('#money'), '32,00 €');

await click('cart');
await heard(/Handkorb bereit/);
const catalog = page.locator('button[data-a="catalog"]:visible', { hasText: 'Artikel' });
const range = Number((await catalog.textContent()).match(/(\d+) Artikel/)[1]);
await catalog.click();
assert.equal(await page.locator('#catalogRows > *').count(), range, 'Sortiment unvollständig');
await click('product', 'pea');
assert.match(await text('#panelbody'), /Erbse/);

await click('guide');
await click('demo');
await click('route');
await settle();
await heard(/Kasse erreicht/);
await click('pay');
assert.equal(await text('#money'), '18,50 €');
await click('pickup');
await settle();
for (const work of ['hoe', 'sow', 'feed']) {
  await click(work);
  await settle();
}
const farm = await text('#panelbody');
assert.match(farm, /Erbse/);
check();

// Der Browser sichert den Besuch lokal. Nach dem Neuladen geht es mit demselben Stand weiter.
const again = await open();
await heard(/Dein Besuch wurde fortgesetzt/);
assert.equal(await text('#money'), '18,50 €');
check();

const version = browser.version();
await browser.close();
server.close();
console.log(
  `OK VORSCHAU IM BROWSER · Chromium ${version} · WebGL 2 über ${gpu} · ${colours} Farben an 135 Stellen · ` +
    `Start ${seconds.toFixed(1)} s, Neuladen ${again.toFixed(1)} s · ${range} Artikel · Handkorb, Einkaufsliste, ` +
    `Rundgang, Kasse 13,50 €, Abholung, Beet gelockert, gesät und gedüngt · Fortsetzen nach dem Neuladen · ` +
    `keine Skriptfehler, Fehlermeldungen oder Three.js-Warnungen · ${notes} Hinweise des Grafiktreibers`,
);
