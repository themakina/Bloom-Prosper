import assert from 'node:assert/strict';  // ↳ Bindet assert from 'node:assert/strict'; ein.
globalThis.bloomNfkc = (s) => s.normalize('NFKC');  // ↳ Setzt globalThis.bloomNfkc auf (s) => s.normalize('NFKC');
const { dotnet } = await import('./published/wwwroot/_framework/dotnet.js');  // ↳ Ergänzt den aktuellen Ausdruck um const { dotnet } = await…
const runtime = await dotnet.create();  // ↳ Setzt runtime auf await dotnet.create();
const { Preview: P } = await runtime.getAssemblyExports('Live');  // ↳ Ergänzt den aktuellen Ausdruck um const { Preview: P } = await…
let q = JSON.parse(P.Load());  // ↳ Setzt q auf JSON.parse(P.Load());
if (q.error) throw new Error(q.error);  // ↳ Prüft die Bedingung (q.error) throw new Error(q.error);
const state = () => JSON.parse(P.State()),  // ↳ Setzt state auf () => JSON.parse(P.State()),
  tick = (t = 0) => JSON.parse(P.Tick(t)),  // ↳ Setzt tick auf (t = 0) => JSON.parse(P.Tick(t)),
  doit = (op, k = '', n = 0, z = 0) => JSON.parse(P.Do(op, k, n, z));  // ↳ Setzt doit auf (op, k = '', n = 0, z = 0) =>…
console.log(  // ↳ Gibt  aus.
  'start',  // ↳ Ergänzt den aktuellen Ausdruck um 'start',
  q.seed,  // ↳ Ergänzt den aktuellen Ausdruck um q.seed,
  q.goods.length,  // ↳ Ergänzt den aktuellen Ausdruck um q.goods.length,
  q.goods.find((i) => i.key === 'pea'),  // ↳ Ruft q.goods.find auf.
  q.home,  // ↳ Ergänzt den aktuellen Ausdruck um q.home,
  JSON.stringify(state()).slice(0, 245),  // ↳ Ruft JSON.stringify auf.
);  // ↳ Ende von Block oder Ausdruck
function act(...a) {  // ↳ Definiert die Funktion act
  let r = doit(...a);  // ↳ Setzt r auf doit(...a);
  console.log(a[0], r.message);  // ↳ Gibt a[0], r.message aus.
  assert(r.ok, r.message);  // ↳ Ruft assert auf.
}  // ↳ Ende von act
function wait() {  // ↳ Definiert die Funktion wait
  for (let i = 0; i < 6400; i++) {  // ↳ Steuert die Schleife mit let i = 0; i < 6400; i++)
    let f = tick(0.18);  // ↳ Setzt f auf tick(0.18);
    if (!f.busy) return;  // ↳ Prüft die Bedingung (!f.busy) return;
  }  // ↳ Ende von wait
  throw Error('loop');  // ↳ Bricht mit Error('loop'); ab.
}  // ↳ Ende von wait
// Die Anzahl folgt der Fachmarktprobe im Kern einschließlich der sieben neuen Werkzeuge.
assert.equal(q.goods.length, 194, 'Warenzahl im Fachmarkt geändert');  // ↳ Prüft die Voraussetzung q.goods.length, 194, 'Warenzahl im Fachmarkt…
for (const key of ['werk.brause', 'werk.baumsaege', 'werk.gabel', 'werk.sichel', 'werk.pinsel', 'werk.hippe', 'werk.pinzette']) assert(q.goods.some(g => g.key === key), key);  // ↳ Prüft die neuen Werkzeuge auch anhand ihrer Kennungen.
assert.equal(new Set(q.goods.map((g) => g.key)).size, q.goods.length);  // ↳ Prüft die Voraussetzung new Set(q.goods.map((g) => g.key)).size…
assert.equal(state().money, 32);  // ↳ Prüft die Voraussetzung state().money, 32);
for (let g of q.goods) {  // ↳ Steuert die Schleife mit let g of q.goods)
  assert(JSON.parse(P.Info(g.key, 1)).cost > 0);  // ↳ Ruft assert auf.
}  // ↳ Ende von wait
assert.equal(doit('take', 'pea', 1).ok, false);  // ↳ Prüft die Voraussetzung doit('take', 'pea', 1).ok, false);
act('cart');  // ↳ Ruft act auf.
act('take', 'pea', 2);  // ↳ Ruft act auf.
wait();  // ↳ Ruft wait auf.
act('back', 'pea', 1);  // ↳ Ruft act auf.
wait();  // ↳ Ruft wait auf.
assert.equal(state().money, 32);  // ↳ Prüft die Voraussetzung state().money, 32);
act('list', 'compost', 1);  // ↳ Ruft act auf.
let plan = state().plan;  // ↳ Setzt plan auf state().plan;
console.log('planned', JSON.stringify(plan).slice(0, 240));  // ↳ Gibt 'planned', JSON.stringify(plan).slice(0, 240 aus.
act('route');  // ↳ Ruft act auf.
tick(0.15);  // ↳ Ruft tick auf.
const saved = P.Save();  // ↳ Setzt saved auf P.Save();
assert(saved.length > 0 && !saved.startsWith('!'));  // ↳ Ruft assert auf.
const bad = Buffer.from(saved, 'base64');  // ↳ Setzt bad auf Buffer.from(saved, 'base64');
bad[bad.length - 4] ^= 8;  // ↳ Ergänzt wait um bad[bad.length - 4] ^= 8;
assert.equal(P.Resume(bad.toString('base64')), false);  // ↳ Prüft die Voraussetzung P.Resume(bad.toString('base64')), false);
assert.equal(P.Resume('unvollständig!'), false);  // ↳ Prüft die Voraussetzung P.Resume('unvollständig!'), false);
assert(P.Resume(saved));  // ↳ Ruft assert auf.
console.log('Spielstandprüfung', saved.length);  // ↳ Gibt 'Spielstandprüfung', saved.length aus.
wait();  // ↳ Ruft wait auf.
assert(state().till);  // ↳ Ruft assert auf.
assert.equal(state().checkout.cost, 13.5);  // ↳ Prüft die Voraussetzung state().checkout.cost, 13.5);
act('pay');  // ↳ Ruft act auf.
assert.equal(doit('pay').ok, false);  // ↳ Prüft die Voraussetzung doit('pay').ok, false);
assert.equal(state().money, 18.5);  // ↳ Prüft die Voraussetzung state().money, 18.5);
act('pickup');  // ↳ Ruft act auf.
wait();  // ↳ Ruft wait auf.
assert.equal(state().order, null);  // ↳ Prüft die Voraussetzung state().order, null);
act('hoe');  // ↳ Ruft act auf.
wait();  // ↳ Ruft wait auf.
act('sow', 'pea', -2);  // ↳ Ruft act auf.
wait();  // ↳ Ruft wait auf.
act('feed');  // ↳ Ruft act auf.
wait();  // ↳ Ruft wait auf.
assert.equal(state().bed.crop, 'pea');  // ↳ Prüft die Voraussetzung state().bed.crop, 'pea');
assert.equal(state().bed.feed, true);  // ↳ Prüft die Voraussetzung state().bed.feed, true);
console.log('OK', state().bed, tick(), state().money);  // ↳ Gibt 'OK', state().bed, tick(), state().money aus.
act('reset');  // ↳ Ruft act auf.
assert(state().money === 32 && state().service);  // ↳ Ruft assert auf.
act('cart', '', 2);  // ↳ Ruft act auf.
act('take', 'pea', 1);  // ↳ Ruft act auf.
wait();  // ↳ Ruft wait auf.
act('till');  // ↳ Ruft act auf.
wait();  // ↳ Ruft wait auf.
act('pay');  // ↳ Ruft act auf.
act('ship');  // ↳ Ruft act auf.
wait();  // ↳ Ruft wait auf.
assert.equal(state().order, null);  // ↳ Prüft die Voraussetzung state().order, null);
assert.equal(state().money, 18);  // ↳ Prüft die Voraussetzung state().money, 18);
console.log('courier', state().money);  // ↳ Gibt 'courier', state().money aus.
