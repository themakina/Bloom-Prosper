import fs from 'node:fs/promises';  // ↳ Bindet fs from 'node:fs/promises'; ein.
import assert from 'node:assert/strict';  // ↳ Bindet assert from 'node:assert/strict'; ein.
import { createHash } from 'node:crypto';  // ↳ Bindet { createHash } from 'node:crypto'; ein.
import { join } from 'node:path';  // ↳ Bindet { join } from 'node:path'; ein.
const path = process.env.W,  // ↳ Setzt path auf process.env.W,
  dest = 'test-ui';  // ↳ Setzt dest auf 'test-ui';
await fs.mkdir(dest, { recursive: true });  // ↳ Ruft fs.mkdir auf.
const read = (file) => fs.readFile(join(path, file), 'utf8');  // ↳ Setzt read auf (file) => fs.readFile(join(path…
const write = (k, s) => fs.writeFile(join(dest, k), s);  // ↳ Setzt write auf (k, s) => fs.writeFile(join(dest…
// Since .NET 10 the boot configuration with the resource hashes sits inside dotnet.js.
const loader = await read('_framework/dotnet.js'),  // ↳ Setzt loader auf await…
  open = loader.indexOf('/*json-start*/'),  // ↳ Setzt open auf loader.indexOf('/*json-start* /'),
  close = loader.indexOf('/*json-end*/');  // ↳ Setzt close auf loader.indexOf('/*json-end* /');
assert(open > 0 && close > open, 'Startkonfiguration in dotnet.js fehlt');  // ↳ Ruft assert auf.
const manifest = JSON.parse(loader.slice(open + '/*json-start*/'.length, close));  // ↳ Setzt manifest auf JSON.parse(loader.slice(open +…
let checked = 0;  // ↳ Setzt checked auf 0;
for (const table of Object.values(manifest.resources))  // ↳ Steuert die Schleife mit const table of…
  if (Array.isArray(table))  // ↳ Prüft die Bedingung (Array.isArray(table))
    for (const { name, hash } of table)  // ↳ Steuert die Schleife mit const { name, hash } of table)
      if (typeof hash === 'string' && hash.startsWith('sha256-')) {  // ↳ Prüft die Bedingung (typeof hash === 'string' &&…
        const raw = await fs.readFile(join(path, '_framework', name));  // ↳ Setzt raw auf await fs.readFile(join(path…
        assert.equal('sha256-' + createHash('sha256').update(raw).digest('base64'), hash, name);  // ↳ Prüft die Voraussetzung 'sha256-' +…
        checked++;  // ↳ Ergänzt den aktuellen Ausdruck um checked++;
      }  // ↳ Ende von Block oder Ausdruck
console.log('integrity', checked);  // ↳ Gibt 'integrity', checked aus.
assert(checked >= 160);  // ↳ Ruft assert auf.
for (let file of ['icons.js', 'three.core.js', 'three.module.js'])  // ↳ Steuert die Schleife mit let file of ['icons.js', 'three.core.js'…
  await write(file, await read(file));  // ↳ Ruft write auf.
await write('scene.js', (await read('scene.js')).replace('new T.WebGLRenderer', 'new MockRenderer'));  // ↳ Ruft write auf.
const source = await read('live.js');  // ↳ Setzt source auf await read('live.js');
const end = source.lastIndexOf('boot().catch(fail)');  // ↳ Setzt end auf source.lastIndexOf('boot().catch(f…
assert(end > 0);  // ↳ Ruft assert auf.
const bridge = source  // ↳ Setzt bridge auf source
  .slice(0, end)  // ↳ Ruft .slice auf.
  .replace('./_framework/dotnet.js', '../published/wwwroot/_framework/dotnet.js');  // ↳ Ruft .replace auf.
await write(  // ↳ Ruft write auf.
  'live.js',  // ↳ Ergänzt den aktuellen Ausdruck um 'live.js',
  bridge +  // ↳ Ergänzt den aktuellen Ausdruck um bridge +
    'await boot();export {dispatch, act,frame,view,go,tab,s,f,P,chosen,ready,save,items,positionPins};',  // ↳ Ergänzt den aktuellen Ausdruck um 'await boot();export {dispatch…
);  // ↳ Ende von Block oder Ausdruck
const elmap = new Map(),  // ↳ Setzt elmap auf new Map(),
  listeners = {};  // ↳ Setzt listeners auf {};
function node(tag = 'section') {  // ↳ Definiert die Funktion node
  let html = '';  // ↳ Setzt html auf '';
  return {  // ↳ Liefert {
    tagName: tag.toUpperCase(),  // ↳ Legt den Eintrag tagName fest.
    children: [],  // ↳ Legt den Eintrag children fest.
    textContent: '',  // ↳ Legt den Eintrag textContent fest.
    hidden: false,  // ↳ Legt den Eintrag hidden fest.
    open: false,  // ↳ Legt den Eintrag open fest.
    dataset: {},  // ↳ Legt den Eintrag dataset fest.
    style: {},  // ↳ Legt den Eintrag style fest.
    clientWidth: 1440,  // ↳ Legt den Eintrag clientWidth fest.
    clientHeight: 840,  // ↳ Legt den Eintrag clientHeight fest.
    set innerHTML(v) {  // ↳ Ergänzt node um set innerHTML(v) {
      html = v;  // ↳ Setzt html auf v;
      this.children = Array.from(v.matchAll(/<button /g), () => node('button'));  // ↳ Setzt this.children auf Array.from(v.matchAll(/<button…
    },  // ↳ Ende von node
    get innerHTML() {  // ↳ Ergänzt node um get innerHTML() {
      return html;  // ↳ Liefert html
    },  // ↳ Ende von node
    classList: {  // ↳ Legt den Eintrag classList fest.
      toggle() {},  // ↳ Ruft toggle auf.
      contains() {  // ↳ Ruft contains auf.
        return false;  // ↳ Liefert false
      },  // ↳ Ende von node
    },  // ↳ Ende von node
    addEventListener(n, fn) {  // ↳ Ruft addEventListener auf.
      listeners[n] = fn;  // ↳ Setzt listeners[n] auf fn;
    },  // ↳ Ende von node
    getAttribute() {  // ↳ Ruft getAttribute auf.
      return '';  // ↳ Liefert ''
    },  // ↳ Ende von node
    setAttribute() {},  // ↳ Ruft setAttribute auf.
    insertAdjacentHTML() {},  // ↳ Ruft insertAdjacentHTML auf.
    removeAttribute() {},  // ↳ Ruft removeAttribute auf.
    getBoundingClientRect() {  // ↳ Ruft getBoundingClientRect auf.
      return { left: 1064, top: 86, width: tag === 'aside' ? 358 : 1440, height: 840 };  // ↳ Liefert { left: 1064, top: 86, width: tag === 'aside' ?…
    },  // ↳ Ende von node
  };  // ↳ Ende von node
}  // ↳ Ende von node
const el = (q) => {  // ↳ Setzt el auf (q) => {
  if (!elmap.has(q)) elmap.set(q, node(q === '#panel' ? 'aside' : 'main'));  // ↳ Prüft die Bedingung (!elmap.has(q)) elmap.set(q, node(q ===…
  return elmap.get(q);  // ↳ Liefert elmap.get(q)
};  // ↳ Ende von node
globalThis.document = {  // ↳ Setzt globalThis.document auf {
  querySelector: el,  // ↳ Legt den Eintrag querySelector fest.
  querySelectorAll: () => [],  // ↳ Legt den Eintrag querySelectorAll fest.
  addEventListener() {},  // ↳ Ruft addEventListener auf.
  hidden: false,  // ↳ Legt den Eintrag hidden fest.
};  // ↳ Ende von node
globalThis.innerHeight = 908;  // ↳ Setzt globalThis.innerHeight auf 908;
globalThis.innerWidth = 1440;  // ↳ Setzt globalThis.innerWidth auf 1440;
globalThis.window = undefined;  // ↳ Setzt globalThis.window auf undefined;
globalThis.matchMedia = () => ({ matches: false });  // ↳ Setzt globalThis.matchMedia auf () => ({ matches: false });
globalThis.ResizeObserver = class {  // ↳ Setzt globalThis.ResizeObserver auf class {
  observe() {}  // ↳ Ruft observe auf.
};  // ↳ Ende von node
globalThis.localStorage = { getItem: () => null, setItem() {} };  // ↳ Setzt globalThis.localStorage auf { getItem: () => null, setItem()…
const realFetch = globalThis.fetch;  // ↳ Setzt realFetch auf globalThis.fetch;
globalThis.fetch = async (url, ...args) =>  // ↳ Setzt globalThis.fetch auf async (url, ...args) =>
  ['models.json', 'world.bin'].includes(url)  // ↳ Ergänzt node um ['models.json'…
    ? new Response(await fs.readFile(join(path, url)))  // ↳ Ergänzt node um ? new Response(await…
    : realFetch(url, ...args);  // ↳ Ergänzt node um : realFetch(url, ...args);
globalThis.MockRenderer = class {  // ↳ Setzt globalThis.MockRenderer auf class {
  shadowMap = {};  // ↳ Setzt shadowMap auf {};
  setPixelRatio() {}  // ↳ Ruft setPixelRatio auf.
  setSize() {}  // ↳ Ruft setSize auf.
  render(scene, cam) {  // ↳ Ruft render auf.
    if (!this.called) {  // ↳ Prüft die Bedingung (!this.called)
      let count = 0;  // ↳ Setzt count auf 0;
      scene.traverse((node) => {  // ↳ Ruft scene.traverse auf.
        if (node.geometry) {  // ↳ Prüft die Bedingung (node.geometry)
          assert(node.geometry.attributes.position.count > 0);  // ↳ Ruft assert auf.
          count++;  // ↳ Ergänzt node um count++;
        }  // ↳ Ende von node
      });  // ↳ Ende von node
      console.log('nodes', count);  // ↳ Gibt 'nodes', count aus.
      assert(count > 300);  // ↳ Ruft assert auf.
      this.called = true;  // ↳ Setzt this.called auf true;
    }  // ↳ Ende von node
  }  // ↳ Ende von node
};  // ↳ Ende von node
el('#world').getContext = () => ({});  // ↳ Ruft el auf.
globalThis.requestAnimationFrame = (fn) => {  // ↳ Setzt globalThis.requestAnimationFrame auf (fn) => {
  if (fn.name !== 'frame') setTimeout(() => fn(performance.now()), 1);  // ↳ Prüft die Bedingung (fn.name !== 'frame') setTimeout(() =>…
};  // ↳ Ende von node
const { dotnet } = await import('./published/wwwroot/_framework/dotnet.js');  // ↳ Ergänzt node um const { dotnet } = await…
globalThis.window = { addEventListener() {}, devicePixelRatio: 1 };  // ↳ Setzt globalThis.window auf { addEventListener() {}…
const live = await import('./test-ui/live.js');  // ↳ Setzt live auf await import('./test-ui/live.js');
console.log('loaded', live.ready, live.tab, el('#panelbody').innerHTML.length);  // ↳ Gibt 'loaded', live.ready, live.tab… aus.
assert(live.ready);  // ↳ Ruft assert auf.
// Die Anzahl folgt der Fachmarktprobe im Kern einschließlich der sieben neuen Werkzeuge.
assert.equal(live.items.size, 194, 'Warenzahl im Fachmarkt geändert');  // ↳ Prüft die Voraussetzung live.items.size, 194, 'Warenzahl im Fachmarkt…
for (const key of ['werk.brause', 'werk.baumsaege', 'werk.gabel', 'werk.sichel', 'werk.pinsel', 'werk.hippe', 'werk.pinzette']) assert(live.items.has(key), key);  // ↳ Prüft die neuen Werkzeuge auch anhand ihrer Kennungen.
const send = (a, k = '') => live.dispatch(a, k);  // ↳ Setzt send auf (a, k = '') => live.dispatch(a…
let t = performance.now();  // ↳ Setzt t auf performance.now();
const wait = () => {  // ↳ Setzt wait auf () => {
  for (let i = 0; i < 3200; i++) {  // ↳ Steuert die Schleife mit let i = 0; i < 3200; i++)
    live.frame((t += 65));  // ↳ Ruft live.frame auf.
    if (!live.f.busy) return;  // ↳ Prüft die Bedingung (!live.f.busy) return;
  }  // ↳ Ende von node
  throw Error('timeout');  // ↳ Bricht mit Error('timeout'); ab.
};  // ↳ Ende von node
send('cart');  // ↳ Ruft send auf.
assert.equal(live.s.cart, 0);  // ↳ Prüft die Voraussetzung live.s.cart, 0);
send('catalog');  // ↳ Ruft send auf.
assert.equal(el('#catalogRows').children.length, live.items.size);  // ↳ Prüft die Voraussetzung el('#catalogRows').children.length…
send('product', 'pea');  // ↳ Ruft send auf.
assert.match(el('#panelbody').innerHTML, /Erbse/);  // ↳ Prüft die Voraussetzung el('#panelbody').innerHTML, /Erbse/);
send('guide');  // ↳ Ruft send auf.
send('demo');  // ↳ Ruft send auf.
assert.equal(live.s.plan.cost, 13.5);  // ↳ Prüft die Voraussetzung live.s.plan.cost, 13.5);
send('route');  // ↳ Ruft send auf.
wait();  // ↳ Ruft wait auf.
assert(live.s.till);  // ↳ Ruft assert auf.
assert.equal(live.s.checkout.cost, 13.5);  // ↳ Prüft die Voraussetzung live.s.checkout.cost, 13.5);
send('pay');  // ↳ Ruft send auf.
assert.equal(live.s.money, 18.5);  // ↳ Prüft die Voraussetzung live.s.money, 18.5);
assert(live.s.order);  // ↳ Ruft assert auf.
send('pickup');  // ↳ Ruft send auf.
wait();  // ↳ Ruft wait auf.
assert(!live.s.order);  // ↳ Ruft assert auf.
assert.equal(live.tab, 'farm');  // ↳ Prüft die Voraussetzung live.tab, 'farm');
send('hoe');  // ↳ Ruft send auf.
wait();  // ↳ Ruft wait auf.
send('sow');  // ↳ Ruft send auf.
wait();  // ↳ Ruft wait auf.
assert.equal(live.s.bed.crop, 'pea');  // ↳ Prüft die Voraussetzung live.s.bed.crop, 'pea');
send('feed');  // ↳ Ruft send auf.
wait();  // ↳ Ruft wait auf.
assert(live.s.bed.feed);  // ↳ Ruft assert auf.
console.log(  // ↳ Gibt  aus.
  'OK integration: guide, shopping list, automatic route, checkout, pickup, tilling, sow, compost',  // ↳ Ergänzt node um 'OK integration: guide, shopping…
  live.s.money,  // ↳ Ergänzt node um live.s.money,
  live.s.bed,  // ↳ Ergänzt node um live.s.bed,
);  // ↳ Ende von node
console.log('save', live.P.Save().length);  // ↳ Gibt 'save', live.P.Save().length aus.
process.exit(0);  // ↳ Ruft process.exit auf.
