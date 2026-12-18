// Browserprüfung der gebauten Vorschau (Ausgabe von vorschau/build.py --output DIR). Das Skript stellt DIR über
// einen lokalen Webserver bereit, öffnet die Vorschau in Chromium ohne Bildausgabe und spielt den Weg aus
// vorschau/README.md mit echten Klicks: Handkorb, Sortiment, Einkaufsliste, Rundgang, Kasse, Abholung, Beet und
// Fortsetzen nach dem Neuladen. Es prüft WebGL 2, dass die Szene gezeichnet wird, und dass weder Skriptfehler noch
// Fehlermeldungen, Warnungen von Three.js oder fehlgeschlagene Anfragen auftreten. Bilder werden nicht gespeichert.
// Aufruf: npm ci && npx playwright install chromium && node pruefung.mjs DIR
// BLOOM_BROWSER=<Pfad> nutzt ein vorhandenes Chromium statt der zu Playwright passenden Fassung.
import assert from 'node:assert/strict';  // ↳ Bindet assert from 'node:assert/strict'; ein.
import fs from 'node:fs/promises';  // ↳ Bindet fs from 'node:fs/promises'; ein.
import http from 'node:http';  // ↳ Bindet http from 'node:http'; ein.
import path from 'node:path';  // ↳ Bindet path from 'node:path'; ein.
import { chromium } from 'playwright';  // ↳ Bindet { chromium } from 'playwright'; ein.

const root = path.resolve(process.argv[2] ?? '');  // ↳ Setzt root auf path.resolve(process.argv[2] ??…
assert((await fs.stat(path.join(root, 'index.html'))).isFile(), 'Aufruf: node pruefung.mjs <Ausgabe von build.py>');  // ↳ Ruft assert auf.
const types = {  // ↳ Setzt types auf {
  '.html': 'text/html; charset=utf-8',  // ↳ Legt den Eintrag .html fest.
  '.js': 'text/javascript; charset=utf-8',  // ↳ Legt den Eintrag .js fest.
  '.css': 'text/css; charset=utf-8',  // ↳ Legt den Eintrag .css fest.
  '.json': 'application/json',  // ↳ Legt den Eintrag .json fest.
  '.wasm': 'application/wasm',  // ↳ Legt den Eintrag .wasm fest.
  '.svg': 'image/svg+xml',  // ↳ Legt den Eintrag .svg fest.
  '.woff': 'font/woff',  // ↳ Legt den Eintrag .woff fest.
  '.txt': 'text/plain; charset=utf-8',  // ↳ Legt den Eintrag .txt fest.
};  // ↳ Ende von Block oder Ausdruck
const server = http.createServer(async (req, res) => {  // ↳ Setzt server auf http.createServer(async (req…
  let name = decodeURIComponent(new URL(req.url, 'http://localhost').pathname);  // ↳ Setzt name auf decodeURIComponent(new…
  if (name.endsWith('/')) name += 'index.html';  // ↳ Prüft die Bedingung (name.endsWith('/')) name += 'index.html';
  const file = path.join(root, name);  // ↳ Setzt file auf path.join(root, name);
  try {  // ↳ Beginnt einen Abschnitt mit Fehlerbehandlung.
    if (!file.startsWith(root + path.sep)) throw Error('außerhalb');  // ↳ Prüft die Bedingung (!file.startsWith(root + path.sep)) throw…
    const body = await fs.readFile(file);  // ↳ Setzt body auf await fs.readFile(file);
    res.writeHead(200, { 'content-type': types[path.extname(file)] ?? 'application/octet-stream' }).end(body);  // ↳ Ruft res.writeHead auf.
  } catch {  // ↳ Behandelt einen Fehler im vorhergehenden Abschnitt.
    res.writeHead(404).end();  // ↳ Ruft res.writeHead auf.
  }  // ↳ Ende von Block oder Ausdruck
});  // ↳ Ende von Block oder Ausdruck
await new Promise((resolve) => server.listen(0, '127.0.0.1', resolve));  // ↳ Ergänzt den aktuellen Ausdruck um await new Promise((resolve) =>…
const url = `http://127.0.0.1:${server.address().port}/`;  // ↳ Setzt url auf `http://127.0.0.1:${server.address…

// /dev/shm ist in Containern oft knapp. WebGL ohne Grafikkarte läuft über SwiftShader, das Playwright selbst einschaltet.
const browser = await chromium.launch({  // ↳ Setzt browser auf await chromium.launch({
  executablePath: process.env.BLOOM_BROWSER || undefined,  // ↳ Legt den Eintrag executablePath fest.
  args: ['--disable-dev-shm-usage'],  // ↳ Legt den Eintrag args fest.
});  // ↳ Ende von Block oder Ausdruck
const problems = [];  // ↳ Setzt problems auf [];
let notes = 0;  // ↳ Setzt notes auf 0;
const page = await browser.newPage({ viewport: { width: 1440, height: 840 } });  // ↳ Setzt page auf await browser.newPage({ viewport:…
// Hinweise in #feedback leert die Vorschau nach 3,7 s (Probleme nach 6,3 s). Mit Software-Grafik kann schon das
// erste Bild nach dem Neuladen länger dauern, dann wäre ein Hinweis beim Lesen schon fort. Darum schreibt die Seite
// jeden Hinweis in dem Moment mit, in dem er erscheint, auch nach jedem Neuladen.
await page.addInitScript(() => {  // ↳ Ruft page.addInitScript auf.
  window.bloomHinweise = [];  // ↳ Setzt window.bloomHinweise auf [];
  document.addEventListener('DOMContentLoaded', () => {  // ↳ Ruft document.addEventListener auf.
    const el = document.querySelector('#feedback');  // ↳ Setzt el auf document.querySelector('#feedback'…
    if (!el) return;  // ↳ Prüft die Bedingung (!el) return;
    new MutationObserver(() => {  // ↳ Ergänzt den aktuellen Ausdruck um new MutationObserver(() => {
      const t = el.textContent.replace(/\s+/g, ' ').trim();  // ↳ Setzt t auf el.textContent.replace(/\s+/g, '…
      if (t) window.bloomHinweise.push(t);  // ↳ Prüft die Bedingung (t) window.bloomHinweise.push(t);
    }).observe(el, { childList: true, characterData: true, subtree: true });  // ↳ Ergänzt den aktuellen Ausdruck um }).observe(el, { childList: true…
  });  // ↳ Ende von Block oder Ausdruck
});  // ↳ Ende von Block oder Ausdruck
page.on('pageerror', (e) => problems.push('Skriptfehler: ' + e.message));  // ↳ Ruft page.on auf.
page.on('requestfailed', (r) => problems.push('Anfrage fehlgeschlagen: ' + r.url() + ' ' + r.failure()?.errorText));  // ↳ Ruft page.on auf.
page.on('response', (r) => r.status() >= 400 && problems.push('HTTP ' + r.status() + ': ' + r.url()));  // ↳ Ruft page.on auf.
page.on('console', (m) => {  // ↳ Ruft page.on auf.
  if (m.type() === 'error') problems.push('Fehlermeldung: ' + m.text());  // ↳ Prüft die Bedingung (m.type() === 'error')…
  else if (m.type() === 'warning' && /THREE/.test(m.text())) problems.push('Three.js: ' + m.text());  // ↳ Prüft die Bedingung (m.type() === 'warning' &&…
  else if (m.type() === 'warning') notes++; // etwa Leistungshinweise von SwiftShader zu ReadPixels  // ↳ Prüft die Bedingung (m.type() === 'warning') notes++; // etwa…
});  // ↳ Ende von Block oder Ausdruck
function check() {  // ↳ Definiert die Funktion check
  assert.deepEqual(problems, [], problems.join('\n'));  // ↳ Prüft die Voraussetzung problems, [], problems.join('\n'));
}  // ↳ Ende von check
// Beträge stehen mit geschütztem Leerzeichen vor dem Eurozeichen.
const text = async (selector) => (await page.textContent(selector)).replace(/\s+/g, ' ').trim();  // ↳ Setzt text auf async (selector) => (await…
// Verlangt, dass seit der letzten Abfrage ein passender Hinweis erschienen ist. Er darf noch bis zu 30 s auf sich
// warten lassen, etwa bis die Spielfigur ihren Weg beendet hat.
let heardUpTo = 0;  // ↳ Setzt heardUpTo auf 0;
async function heard(expected) {  // ↳ Definiert die Funktion heard
  const found = await page  // ↳ Setzt found auf await page
    .waitForFunction(  // ↳ Ruft .waitForFunction auf.
      ([from, source]) => window.bloomHinweise.slice(from).some((t) => new RegExp(source).test(t)),  // ↳ Ergänzt heard um ([from, source]) =>…
      [heardUpTo, expected.source],  // ↳ Ergänzt heard um [heardUpTo, expected.source],
      { timeout: 30000 },  // ↳ Ergänzt heard um { timeout: 30000 },
    )  // ↳ Ende von heard
    .then(  // ↳ Ruft .then auf.
      () => true,  // ↳ Ergänzt heard um () => true,
      () => false,  // ↳ Ergänzt heard um () => false,
    );  // ↳ Ende von heard
  const fresh = await page.evaluate((from) => window.bloomHinweise.slice(from), heardUpTo);  // ↳ Setzt fresh auf await page.evaluate((from) =>…
  heardUpTo += fresh.length;  // ↳ Aktualisiert heardUpTo über += mit fresh.length;
  assert(found, `Hinweis ${expected} fehlt, erschienen sind: ${JSON.stringify(fresh)}`);  // ↳ Ruft assert auf.
}  // ↳ Ende von heard
async function click(action, key = '') {  // ↳ Definiert die Funktion click
  const selector = `button[data-a="${action}"]${key ? `[data-key="${key}"]` : ''}:visible:not([disabled])`;  // ↳ Setzt selector auf `button[data-a="${action}"]${key…
  await page.locator(selector).first().click();  // ↳ Ruft page.locator auf.
}  // ↳ Ende von click
// Arbeiten der Spielfigur laufen in Echtzeit, die Leiste #work zeigt sie an.
async function settle() {  // ↳ Definiert die Funktion settle
  const busy = await page.waitForSelector('#work', { state: 'visible', timeout: 5000 }).catch(() => null);  // ↳ Setzt busy auf await…
  // Einmal auf 5×, die schnellste Stufe der Vorschau. Sie gilt bis zum Neuladen.
  if (busy && (await text('#speed')) === '2×') await page.click('#speed', { timeout: 2000 }).catch(() => {});  // ↳ Prüft die Bedingung (busy && (await text('#speed')) === '2×') await…
  await page.waitForSelector('#work', { state: 'hidden', timeout: 300000 });  // ↳ Ruft page.waitForSelector auf.
}  // ↳ Ende von settle
async function open() {  // ↳ Definiert die Funktion open
  const start = Date.now();  // ↳ Setzt start auf Date.now();
  heardUpTo = 0;  // ↳ Setzt heardUpTo auf 0;
  await page.goto(url);  // ↳ Ruft page.goto auf.
  await page.waitForSelector('#intro', { state: 'hidden', timeout: 180000 });  // ↳ Ruft page.waitForSelector auf.
  return (Date.now() - start) / 1000;  // ↳ Liefert (Date.now() - start) / 1000
}  // ↳ Ende von open

const seconds = await open();  // ↳ Setzt seconds auf await open();
check();  // ↳ Prüft die Voraussetzung );
assert.equal(await text('#mode'), '3D', 'WebGL 2 fehlt, die Vorschau zeigt den Lageplan');  // ↳ Prüft die Voraussetzung await text('#mode'), '3D', 'WebGL 2 fehlt, die…
const gpu = await page.evaluate(() => {  // ↳ Setzt gpu auf await page.evaluate(() => {
  const gl = document.querySelector('#world').getContext('webgl2');  // ↳ Setzt gl auf document.querySelector('#world').g…
  const info = gl.getExtension('WEBGL_debug_renderer_info');  // ↳ Setzt info auf gl.getExtension('WEBGL_debug_rende…
  return gl.getParameter(info ? info.UNMASKED_RENDERER_WEBGL : gl.RENDERER);  // ↳ Liefert gl.getParameter(info ?…
});  // ↳ Ende von open
// Nach dem eigenen Bild der Vorschau im selben Animationsschritt einige Bildpunkte lesen.
const colours = await page.evaluate(  // ↳ Setzt colours auf await page.evaluate(
  () =>  // ↳ Ergänzt open um () =>
    new Promise((resolve) =>  // ↳ Ergänzt open um new Promise((resolve) =>
      requestAnimationFrame(() => {  // ↳ Ruft requestAnimationFrame auf.
        const gl = document.querySelector('#world').getContext('webgl2');  // ↳ Setzt gl auf document.querySelector('#world').g…
        const px = new Uint8Array(4),  // ↳ Setzt px auf new Uint8Array(4),
          seen = new Set();  // ↳ Setzt seen auf new Set();
        for (let y = 1; y < 10; y++)  // ↳ Steuert die Schleife mit let y = 1; y < 10; y++)
          for (let x = 1; x < 16; x++) {  // ↳ Steuert die Schleife mit let x = 1; x < 16; x++)
            gl.readPixels(  // ↳ Ruft gl.readPixels auf.
              Math.floor((gl.drawingBufferWidth * x) / 16),  // ↳ Ruft Math.floor auf.
              Math.floor((gl.drawingBufferHeight * y) / 10),  // ↳ Ruft Math.floor auf.
              1,  // ↳ Ergänzt open um 1,
              1,  // ↳ Ergänzt open um 1,
              gl.RGBA,  // ↳ Ergänzt open um gl.RGBA,
              gl.UNSIGNED_BYTE,  // ↳ Ergänzt open um gl.UNSIGNED_BYTE,
              px,  // ↳ Ergänzt open um px,
            );  // ↳ Ende von open
            seen.add(px.join());  // ↳ Ruft seen.add auf.
          }  // ↳ Ende von open
        resolve(seen.size);  // ↳ Ruft resolve auf.
      }),  // ↳ Ende von open
    ),  // ↳ Ende von open
);  // ↳ Ende von open
assert(colours >= 12, `Die Szene wirkt leer (${colours} Farben an 135 Stellen)`);  // ↳ Ruft assert auf.
assert.equal(await text('#money'), '32,00 €');  // ↳ Prüft die Voraussetzung await text('#money'), '32,00 €');

await click('cart');  // ↳ Ruft click auf.
await heard(/Handkorb bereit/);  // ↳ Ruft heard auf.
const catalog = page.locator('button[data-a="catalog"]:visible', { hasText: 'Artikel' });  // ↳ Setzt catalog auf page.locator('button[data-a="catal…
const range = Number((await catalog.textContent()).match(/(\d+) Artikel/)[1]);  // ↳ Setzt range auf Number((await…
await catalog.click();  // ↳ Ruft catalog.click auf.
assert.equal(await page.locator('#catalogRows > *').count(), range, 'Sortiment unvollständig');  // ↳ Prüft die Voraussetzung await page.locator('#catalogRows > *').count()…
await click('product', 'pea');  // ↳ Ruft click auf.
assert.match(await text('#panelbody'), /Erbse/);  // ↳ Prüft die Voraussetzung await text('#panelbody'), /Erbse/);

await click('guide');  // ↳ Ruft click auf.
await click('demo');  // ↳ Ruft click auf.
await click('route');  // ↳ Ruft click auf.
await settle();  // ↳ Ruft settle auf.
await heard(/Kasse erreicht/);  // ↳ Ruft heard auf.
await click('pay');  // ↳ Ruft click auf.
assert.equal(await text('#money'), '18,50 €');  // ↳ Prüft die Voraussetzung await text('#money'), '18,50 €');
await click('pickup');  // ↳ Ruft click auf.
await settle();  // ↳ Ruft settle auf.
for (const work of ['hoe', 'sow', 'feed']) {  // ↳ Steuert die Schleife mit const work of ['hoe', 'sow', 'feed'])
  await click(work);  // ↳ Ruft click auf.
  await settle();  // ↳ Ruft settle auf.
}  // ↳ Ende von open
const farm = await text('#panelbody');  // ↳ Setzt farm auf await text('#panelbody');
assert.match(farm, /Erbse/);  // ↳ Prüft die Voraussetzung farm, /Erbse/);
check();  // ↳ Prüft die Voraussetzung );

// Der Browser sichert den Besuch lokal. Nach dem Neuladen geht es mit demselben Stand weiter.
const again = await open();  // ↳ Setzt again auf await open();
await heard(/Dein Besuch wurde fortgesetzt/);  // ↳ Ruft heard auf.
assert.equal(await text('#money'), '18,50 €');  // ↳ Prüft die Voraussetzung await text('#money'), '18,50 €');
check();  // ↳ Prüft die Voraussetzung );

const version = browser.version();  // ↳ Setzt version auf browser.version();
await browser.close();  // ↳ Ruft browser.close auf.
server.close();  // ↳ Ruft server.close auf.
console.log(  // ↳ Gibt  aus.
  `OK VORSCHAU IM BROWSER · Chromium ${version} · WebGL 2 über ${gpu} · ${colours} Farben an 135 Stellen · ` +  // ↳ Ergänzt open um `OK VORSCHAU IM BROWSER · Chromium…
    `Start ${seconds.toFixed(1)} s, Neuladen ${again.toFixed(1)} s · ${range} Artikel · Handkorb, Einkaufsliste, ` +  // ↳ Ergänzt open um `Start ${seconds.toFixed(1)} s…
    `Rundgang, Kasse 13,50 €, Abholung, Beet gelockert, gesät und gedüngt · Fortsetzen nach dem Neuladen · ` +  // ↳ Ergänzt open um `Rundgang, Kasse 13,50 €, Abholung…
    `keine Skriptfehler, Fehlermeldungen oder Three.js-Warnungen · ${notes} Hinweise des Grafiktreibers`,  // ↳ Ergänzt open um `keine Skriptfehler…
);  // ↳ Ende von open
