import assert from 'node:assert/strict';
globalThis.bloomNfkc = (s) => s.normalize('NFKC');
const { dotnet } = await import('./published/wwwroot/_framework/dotnet.js');
const runtime = await dotnet.create();
const { Preview: P } = await runtime.getAssemblyExports('Live');
let q = JSON.parse(P.Load());
if (q.error) throw new Error(q.error);
const state = () => JSON.parse(P.State()),
  tick = (t = 0) => JSON.parse(P.Tick(t)),
  doit = (op, k = '', n = 0, z = 0) => JSON.parse(P.Do(op, k, n, z));
console.log(
  'start',
  q.seed,
  q.goods.length,
  q.goods.find((i) => i.key === 'pea'),
  q.home,
  JSON.stringify(state()).slice(0, 245),
);
function act(...a) {
  let r = doit(...a);
  console.log(a[0], r.message);
  assert(r.ok, r.message);
}
function wait() {
  for (let i = 0; i < 6400; i++) {
    let f = tick(0.18);
    if (!f.busy) return;
  }
  throw Error('loop');
}
// The whole range of the garden centre (Valley.RangeGoods, "OK FACHMARKT · 187 Artikel" in the core run).
// Adapt the number together with the range.
assert.equal(q.goods.length, 187, 'Warenzahl im Fachmarkt geändert');
assert.equal(new Set(q.goods.map((g) => g.key)).size, q.goods.length);
assert.equal(state().money, 32);
for (let g of q.goods) {
  assert(JSON.parse(P.Info(g.key, 1)).cost > 0);
}
assert.equal(doit('take', 'pea', 1).ok, false);
act('cart');
act('take', 'pea', 2);
wait();
act('back', 'pea', 1);
wait();
assert.equal(state().money, 32);
act('list', 'compost', 1);
let plan = state().plan;
console.log('planned', JSON.stringify(plan).slice(0, 240));
act('route');
tick(0.15);
const saved = P.Save();
assert(saved.length > 0 && !saved.startsWith('!'));
const bad = Buffer.from(saved, 'base64');
bad[bad.length - 4] ^= 8;
assert.equal(P.Resume(bad.toString('base64')), false);
assert.equal(P.Resume('unvollständig!'), false);
assert(P.Resume(saved));
console.log('Spielstandprüfung', saved.length);
wait();
assert(state().till);
assert.equal(state().checkout.cost, 13.5);
act('pay');
assert.equal(doit('pay').ok, false);
assert.equal(state().money, 18.5);
act('pickup');
wait();
assert.equal(state().order, null);
act('hoe');
wait();
act('sow', 'pea', -2);
wait();
act('feed');
wait();
assert.equal(state().bed.crop, 'pea');
assert.equal(state().bed.feed, true);
console.log('OK', state().bed, tick(), state().money);
act('reset');
assert(state().money === 32 && state().service);
act('cart', '', 2);
act('take', 'pea', 1);
wait();
act('till');
wait();
act('pay');
act('ship');
wait();
assert.equal(state().order, null);
assert.equal(state().money, 18);
console.log('courier', state().money);
