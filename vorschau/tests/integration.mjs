import fs from 'node:fs/promises';
import assert from 'node:assert/strict';
import { createHash } from 'node:crypto';
import { join } from 'node:path';
const path = process.env.W,
  dest = 'test-ui';
await fs.mkdir(dest, { recursive: true });
const read = (file) => fs.readFile(join(path, file), 'utf8');
const write = (k, s) => fs.writeFile(join(dest, k), s);
// Since .NET 10 the boot configuration with the resource hashes sits inside dotnet.js.
const loader = await read('_framework/dotnet.js'),
  open = loader.indexOf('/*json-start*/'),
  close = loader.indexOf('/*json-end*/');
assert(open > 0 && close > open, 'Startkonfiguration in dotnet.js fehlt');
const manifest = JSON.parse(loader.slice(open + '/*json-start*/'.length, close));
let checked = 0;
for (const table of Object.values(manifest.resources))
  if (Array.isArray(table))
    for (const { name, hash } of table)
      if (typeof hash === 'string' && hash.startsWith('sha256-')) {
        const raw = await fs.readFile(join(path, '_framework', name));
        assert.equal('sha256-' + createHash('sha256').update(raw).digest('base64'), hash, name);
        checked++;
      }
console.log('integrity', checked);
assert(checked >= 160);
for (let file of ['icons.js', 'three.core.js', 'three.module.js'])
  await write(file, await read(file));
await write('scene.js', (await read('scene.js')).replace('new T.WebGLRenderer', 'new MockRenderer'));
const source = await read('live.js');
const end = source.lastIndexOf('boot().catch(fail)');
assert(end > 0);
const bridge = source
  .slice(0, end)
  .replace('./_framework/dotnet.js', '../published/wwwroot/_framework/dotnet.js');
await write(
  'live.js',
  bridge +
    'await boot();export {dispatch, act,frame,view,go,tab,s,f,P,chosen,ready,save,items,positionPins};',
);
const elmap = new Map(),
  listeners = {};
function node(tag = 'section') {
  let html = '';
  return {
    tagName: tag.toUpperCase(),
    children: [],
    textContent: '',
    hidden: false,
    open: false,
    dataset: {},
    style: {},
    clientWidth: 1440,
    clientHeight: 840,
    set innerHTML(v) {
      html = v;
      this.children = Array.from(v.matchAll(/<button /g), () => node('button'));
    },
    get innerHTML() {
      return html;
    },
    classList: {
      toggle() {},
      contains() {
        return false;
      },
    },
    addEventListener(n, fn) {
      listeners[n] = fn;
    },
    getAttribute() {
      return '';
    },
    setAttribute() {},
    insertAdjacentHTML() {},
    removeAttribute() {},
    getBoundingClientRect() {
      return { left: 1064, top: 86, width: tag === 'aside' ? 358 : 1440, height: 840 };
    },
  };
}
const el = (q) => {
  if (!elmap.has(q)) elmap.set(q, node(q === '#panel' ? 'aside' : 'main'));
  return elmap.get(q);
};
globalThis.document = {
  querySelector: el,
  querySelectorAll: () => [],
  addEventListener() {},
  hidden: false,
};
globalThis.innerHeight = 908;
globalThis.innerWidth = 1440;
globalThis.window = undefined;
globalThis.matchMedia = () => ({ matches: false });
globalThis.ResizeObserver = class {
  observe() {}
};
globalThis.localStorage = { getItem: () => null, setItem() {} };
const realFetch = globalThis.fetch;
globalThis.fetch = async (url, ...args) =>
  ['models.json', 'world.bin'].includes(url)
    ? new Response(await fs.readFile(join(path, url)))
    : realFetch(url, ...args);
globalThis.MockRenderer = class {
  shadowMap = {};
  setPixelRatio() {}
  setSize() {}
  render(scene, cam) {
    if (!this.called) {
      let count = 0;
      scene.traverse((node) => {
        if (node.geometry) {
          assert(node.geometry.attributes.position.count > 0);
          count++;
        }
      });
      console.log('nodes', count);
      assert(count > 300);
      this.called = true;
    }
  }
};
el('#world').getContext = () => ({});
globalThis.requestAnimationFrame = (fn) => {
  if (fn.name !== 'frame') setTimeout(() => fn(performance.now()), 1);
};
const { dotnet } = await import('./published/wwwroot/_framework/dotnet.js');
globalThis.window = { addEventListener() {}, devicePixelRatio: 1 };
const live = await import('./test-ui/live.js');
console.log('loaded', live.ready, live.tab, el('#panelbody').innerHTML.length);
assert(live.ready);
// The whole range of the garden centre (Valley.RangeGoods, "OK FACHMARKT · 187 Artikel" in the core run).
// Adapt the number together with the range, as in flow.mjs.
assert.equal(live.items.size, 187, 'Warenzahl im Fachmarkt geändert');
const send = (a, k = '') => live.dispatch(a, k);
let t = performance.now();
const wait = () => {
  for (let i = 0; i < 3200; i++) {
    live.frame((t += 65));
    if (!live.f.busy) return;
  }
  throw Error('timeout');
};
send('cart');
assert.equal(live.s.cart, 0);
send('catalog');
assert.equal(el('#catalogRows').children.length, live.items.size);
send('product', 'pea');
assert.match(el('#panelbody').innerHTML, /Erbse/);
send('guide');
send('demo');
assert.equal(live.s.plan.cost, 13.5);
send('route');
wait();
assert(live.s.till);
assert.equal(live.s.checkout.cost, 13.5);
send('pay');
assert.equal(live.s.money, 18.5);
assert(live.s.order);
send('pickup');
wait();
assert(!live.s.order);
assert.equal(live.tab, 'farm');
send('hoe');
wait();
send('sow');
wait();
assert.equal(live.s.bed.crop, 'pea');
send('feed');
wait();
assert(live.s.bed.feed);
console.log(
  'OK integration: guide, shopping list, automatic route, checkout, pickup, tilling, sow, compost',
  live.s.money,
  live.s.bed,
);
console.log('save', live.P.Save().length);
process.exit(0);
