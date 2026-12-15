import { icon } from './icons.js';
import { makeView } from './scene.js';
const $ = (q) => document.querySelector(q),
  $$ = (q) => document.querySelectorAll(q);
const euro = (n) => Number(n).toLocaleString('de-DE', { style: 'currency', currency: 'EUR' }),
  num = (n, d = 2) => Number(n).toLocaleString('de-DE', { maximumFractionDigits: d });
const esc = (s) =>
  String(s ?? '')
    .replaceAll('&', '&amp;')
    .replaceAll('<', '&lt;')
    .replaceAll('>', '&gt;')
    .replaceAll('"', '&quot;');
const unit = (key, n) => n + ' × ' + esc(get(key).name);
const get = (k) => items.get(k),
  storage = 'bloom.markt.023.live.1';
const btn = (a, t, c = '', k = '', d = false) =>
  `<button data-a="${a}" data-key="${esc(k)}" class="${c}" ${d ? 'disabled' : ''}>${t}</button>`;
const feature = (ico, t, h) =>
  `<div class="feature"><span class="ico">${icon(ico)}</span><div><b>${t}</b><small>${h}</small></div></div>`;
const row = (k, v) => `<div class="row"><span>${k}</span><b>${v}</b></div>`;
const warn = (t) => (t ? `<p class="err">${esc(t)}</p>` : '');
const steps = (i) =>
  '<div class="steps">' +
  [0, 1, 2, 3, 4]
    .map((n) => '<div class="' + (n < i ? 'reached' : n === i ? 'here' : '') + '"></div>')
    .join('') +
  '</div>';
const info = (t) => `<p class="hint">${t}</p>`;
const pill = (t) => `<span class="pill">${t}</span>`;
let P,
  view,
  data,
  items,
  s,
  f,
  tab = 'guide',
  chosen = 'pea',
  amount = 1,
  cartChoice = 0,
  filter = '',
  query = '',
  speed = 2,
  paused = false,
  ready = false,
  tabBefore = 'catalog',
  step = 0,
  lastWork = '',
  lastSave = 0,
  canSave = true,
  density = 0,
  sowing = '',
  notice = 0,
  restored = false;
let sound = false,
  audio;
function signal(ok = true) {
  if (!sound) return;
  try {
    audio ??= new AudioContext();
    if (audio.state === 'suspended') audio.resume();
    const src = audio.createOscillator(),
      gain = audio.createGain(),
      now = audio.currentTime;
    src.frequency.setValueAtTime(ok ? 540 : 220, now);
    src.frequency.exponentialRampToValueAtTime(ok ? 710 : 160, now + 0.105);
    gain.gain.setValueAtTime(0.0001, now);
    gain.gain.exponentialRampToValueAtTime(0.038, now + 0.008);
    gain.gain.exponentialRampToValueAtTime(0.0001, now + 0.15);
    src.connect(gain);
    gain.connect(audio.destination);
    src.start();
    src.stop(now + 0.16);
  } catch {
    sound = false;
  }
}
function feedback(t, ok = true) {
  const el = $('#feedback');
  el.textContent = t;
  el.classList.toggle('problem', !ok);
  clearTimeout(notice);
  notice = setTimeout(() => (el.textContent = ''), ok ? 3700 : 6300);
}
function save() {
  if (!canSave || !ready) return;
  try {
    const b = P.Save();
    if (!b || b.startsWith('!')) throw Error('save');
    localStorage.setItem(storage, b);
    lastSave = performance.now();
  } catch {
    canSave = false;
    feedback('Nur diese Sitzung ist verfügbar. Der Browser konnte den Hof nicht lokal sichern.', false);
  }
}
function pull() {
  s = JSON.parse(P.State());
  f = JSON.parse(P.Tick(0));
}
function choose(k) {
  if (!get(k)) return;
  tabBefore = tab === 'bag' ? 'bag' : 'catalog';
  chosen = k;
  amount = 1;
  let p = get(k);
  view.focus(p.x + 0.5, p.z + 1.15, 5.9);
  go('product');
}
function collapse(close) {
  $('#panel').classList.toggle('folded', close);
  $('#minimize').setAttribute('aria-label', close ? 'Bedienfeld öffnen' : 'Bedienfeld einklappen');
  $('#minimize').title = $('#minimize').getAttribute('aria-label');
}
function go(next, keep = false) {
  tab = next;
  collapse(false);
  drawPanel(keep);
}
function pickGround(x, z) {
  if (f.busy) return feedback('Mila ist unterwegs. Warte kurz oder wähle Stopp.');
  if (x === 44 && z === -1) {
    go('carts');
    return;
  }
  if (x === 45 && (z === 4 || z === 5)) {
    go('bag');
    return;
  }
  if (x >= 42 && x <= 43 && z >= 8 && z < 11) {
    go('bag');
    return;
  }
  if (x === 43 && z >= 1 && z <= 2) {
    act('station');
    return;
  }
  if (x >= 0 && x < 2 && z >= 0 && z < 2) {
    go('farm');
    return;
  }
  act('walk', '', x, z);
}
function act(op, key = '', n = 0, z = 0) {
  if (!ready) return;
  const r = JSON.parse(P.Do(op, key, n, z));
  feedback(r.message, r.ok);
  signal(r.ok);
  if (!r.ok) return;
  pull();
  paused = false;
  save();
  if (op === 'reset') {
    cartChoice = 0;
    density = 0;
    sowing = '';
    chosen = 'pea';
    query = '';
    filter = '';
    speed = 2;
    go('guide');
    view.focus(47.8, -1.85, 11.6);
    return;
  }
  if (op === 'cart') {
    tab = 'guide';
    view.focus(48.5, -2.55, 9.5);
  }
  if (op === 'pay') {
    tab = 'bag';
    view.focus(43.2, 9, 7.7);
  }
  if (op === 'list') {
    tab = 'bag';
    if (s.plan?.picks?.length) view.focus(51.5, -3, 25);
  }
  if (f.busy) {
    lastWork = op;
    view.focus(f.x, f.z, op === 'pickup' || op === 'home' ? 12 : 8.6, true);
    if (op === 'ship') view.focus(43.2, 9, 8);
    if (op === 'station') tab = 'carts';
    if (['till', 'back', 'route', 'pickup', 'ship'].includes(op)) tab = 'bag';
    if (['sow', 'hoe', 'water', 'feed', 'home'].includes(op)) tab = 'farm';
  }
  if (op === 'stop' && !f.busy) lastWork = '';
  drawPanel();
}
function lines(list, edit = false) {
  return (
    '<div class="items">' +
    list
      .map(
        (l) =>
          `<div class="row">${btn('product', unit(l.key, l.units), 'itemname', l.key)}${l.price != null ? '<b>' + euro(l.price) + '</b>' : ''}${edit ? btn(edit === 'list' ? 'unlist' : 'putback', edit === 'list' ? 'Entfernen' : '− 1', 'small', l.key, f.busy) : ''}</div>`,
      )
      .join('') +
    '</div>'
  );
}
const total = (ls) => ls.reduce((n, l) => n + l.units, 0);
function routeHint() {
  const q = s.plan;
  if (!q) return '';
  return (
    (q.picks.length
      ? info(
          `${q.picks.length} Regalstopps · ${num(q.metres, 1)} m · ca. ${num(q.minutes, 0)} Spielminuten`,
        )
      : '') +
    q.gaps.map((l) => warn(get(l.key).name + ' · ' + l.message)).join('') +
    (q.block
      ? warn(q.gaps.length ? '' : q.block)
      : btn('route', 'Rundgang bis zur Kasse starten', 'primary wide')) +
    info('Es wird erst bezahlt, wenn du den Betrag an der Kasse bestätigst.')
  );
}
function basket() {
  let q = s.checkout,
    h = s.haul,
    order = s.order;
  if (order) {
    const remains = order.total - order.delivered - order.onBoard;
    const pending = order.carrier >= 0;
    return (
      steps(3) +
      '<h2>Warenausgabe</h2>' +
      feature(
        'receipt',
        'Bezahlt · ' + euro(order.lines.reduce((a, l) => a + l.price, 0)),
        'Deine Bestellung bleibt bis zur Abholung am Markt.',
      ) +
      lines(order.lines) +
      '<div class="summary">' +
      row('Am Markt', remains) +
      row('Unterwegs', order.onBoard) +
      row('Im Hoflager', order.delivered) +
      '</div>' +
      (pending
        ? info(
            order.courier
              ? 'Mira liefert. Die Ware ist nach der Entladung verfügbar.'
              : 'Mila holt deine Ware ab. Das Lager wird bei Ankunft gebucht.',
          )
        : (h
            ? info(
                `Zu Fuß · ${h.kg} kg / ${h.litres} l je Weg · ${h.loads.length} Fahrt(en) · ${num(h.metres, 1)} m · ca. ${num(h.minutes, 0)} Spielminuten`,
              ) + warn(h.block)
            : '') +
          btn('pickup', 'Selbst abholen · kostenlos', 'primary wide', '', f.busy || !!h?.block) +
          btn('ship', 'Mira beauftragen · ' + euro(s.fee), 'wide', '', f.busy || s.money < s.fee) +
          (s.money < s.fee
            ? warn('Das Guthaben reicht nicht für eine Lieferung.')
            : info('Mira übernimmt eine Handladung. Ihr Weg kann nicht abgebrochen werden.'))) +
      btn('dock', 'Zur Ausgabe schauen', 'plain')
    );
  }
  let v = steps(s.till ? 2 : 1) + '<h2>' + (s.till ? 'An der Kasse' : 'Dein Einkauf') + '</h2>';
  if (s.cart < 0) {
    if (s.slip)
      v +=
        feature('check', 'Im Hoflager angekommen', 'Der letzte Einkauf ist vollständig entladen.') +
        lines(s.slip) +
        btn('farm', 'Einkauf verwenden', 'primary wide');
    else v += info('Hole einen Korb am Eingang. Vorgemerkte Artikel bleiben bis zur Aufnahme im Regal.');
    v += btn('carts', 'Zur Wagenstation', 'wide') + btn('catalog', 'Sortiment öffnen', 'wide');
  } else {
    const size = s.size;
    v +=
      `<div class="meta"><b>${data.carts[s.cart].name}</b>${btn('carts', 'Wechseln', 'plain')}</div>` +
      `<div class="stack"><div class="meta">${num(size.grams / 1000, 3)} / ${size.maxKg} kg <span>${num(size.millilitres / 1000, 3)} / ${size.maxLitres} l</span></div><div class="meter"><i style="width:${Math.min(100, Math.max(size.grams / size.maxKg, size.millilitres / size.maxLitres) / 10)}%"></i></div></div>`;
    if (q.lines.length) {
      v +=
        lines(q.lines, 'cart') +
        '<div class="summary">' +
        row('Summe', euro(q.cost)) +
        row('Nach Zahlung', euro(s.money - q.cost)) +
        '</div>' +
        warn(q.block);
      if (h && !h.block)
        v += info(
          `Abholung ab Kasse · ${h.loads.length} Weg(e) · ${num(h.metres, 1)} m · ca. ${num(h.minutes, 0)} Spielminuten`,
        );
      if (h?.block && !f.busy) v += warn(h.block);
      v += btn(
        s.till ? 'pay' : 'till',
        s.till ? 'Jetzt ' + euro(q.cost) + ' bezahlen' : 'Zur Kasse gehen ' + icon('forward'),
        'primary wide',
        '',
        f.busy || !!q.block,
      );
    } else v += info('Der Wagen ist leer. Wähle einen Artikel im Regal oder nutze die Einkaufsliste.');
    v += btn('catalog', 'Weitere Ware ansehen', 'wide');
  }
  if (s.list.length)
    v += '<div class="line"></div><h3>Einkaufsliste</h3>' + lines(s.list, 'list') + routeHint();
  return v;
}
function guide() {
  if (s.order || (s.till && s.checkout.lines.length)) return basket();
  if (s.slip && s.cart < 0 && !f.busy) return farm();
  if (s.cart < 0 || tab === 'carts') {
    let active = tab === 'carts';
    let title = active ? 'Wagen auswählen' : 'Willkommen im Gartenforum';
    const c = data.carts[cartChoice];
    return (
      steps(0) +
      '<h2>' +
      title +
      '</h2>' +
      (!active
        ? '<p>Begleite Mila vom Saatgutregal bis ins eigene Beet.</p>' +
          feature(
            'basket',
            'Dein erster Einkauf',
            'Mit Erbsen und Kompost kannst du sofort loslegen. Beides passt in einen Handkorb.',
          ) +
          `<div class="summary">${row('1 × Erbse', euro(get('pea').price))}${row('1 × Kompost', euro(get('compost').price))}${row('Zusammen', euro(get('pea').price + get('compost').price))}</div>`
        : info('Ein Wagen ist im Markt kostenlos. Seine Traglast bestimmt, was in einen Rundgang passt.') +
          '<div class="items">' +
          data.carts
            .map((t, i) =>
              btn(
                'size',
                icon(i ? 'cart' : 'basket') +
                  `<div class="info">${t.name}<small>${t.load.maxKg} kg · ${t.load.maxLitres} l</small></div>` +
                  (i === cartChoice ? icon('check') : ''),
                'picker ' + (i === cartChoice ? 'current' : ''),
                i,
              ),
            )
            .join('') +
          '</div>') +
      (s.service
        ? btn('cart', icon(cartChoice ? 'cart' : 'basket') + c.name + ' nehmen', 'primary wide', '', f.busy)
        : btn('station', 'Zur Wagenstation gehen', 'primary wide', '', f.busy)) +
      (!active
        ? btn('carts', 'Anderen Wagen wählen', 'wide') +
          info('Du kannst dich frei umsehen und dein eigenes Sortiment zusammenstellen.')
        : btn('guide', 'Zum Rundgang', 'plain'))
    );
  }
  if (s.checkout.lines.length) {
    const has = (k) => s.stock[get(k).i][1] > 0;
    let next = !has('pea') ? 'pea' : !has('compost') ? 'compost' : '';
    return (
      steps(1) +
      '<h2>Weiter einkaufen?</h2>' +
      feature(
        'basket',
        total(s.checkout.lines) + ' im Wagen · ' + euro(s.checkout.cost),
        'Die Ware ist reserviert. Bezahlt wird an der Kasse.',
      ) +
      lines(s.checkout.lines) +
      (next ? btn('product', get(next).name + ' im Regal ansehen', 'wide', next) : '') +
      btn('bag', 'Warenkorb prüfen', 'primary wide') +
      btn('catalog', 'Alle Abteilungen', 'wide')
    );
  }
  return (
    steps(1) +
    '<h2>Welches Regal zuerst?</h2>' +
    info('Klicke in der Halle auf Ware oder springe direkt zum Produkt.') +
    picker(get('pea')) +
    picker(get('compost')) +
    btn('demo', icon('list') + ' Beide auf die Liste', 'primary wide', '', f.busy) +
    info('Die Liste plant einen Weg durch die Gänge. Du entscheidest, wann Mila losgeht.') +
    btn('catalog', 'Alle ' + data.goods.length + ' Artikel durchsuchen', 'wide')
  );
}
function picker(p) {
  return btn(
    'product',
    `<span class="ico">${icon(p.tub || p.kind === 'Saatgut' ? 'leaf' : 'package')}</span><div class="info">${esc(p.name)}<small>Regal ${p.run + 1} · ${s.stock[p.i][0]} da</small></div><strong>${euro(p.price)}</strong>`,
    'picker',
    p.key,
  );
}
function product() {
  const p = get(chosen),
    [available, held, stock] = s.stock[p.i],
    q = JSON.parse(P.Info(chosen, amount));
  const listed = s.list.some((l) => l.key === chosen);
  return `<div class="row">${pill('Regal ' + (p.run + 1) + ' · ' + p.kind)}${btn(tabBefore, icon('back') + (tabBefore === 'bag' ? 'Einkauf' : 'Sortiment'), 'plain')}</div>
  <h2>${esc(p.name)}</h2><p>${esc(p.use)}</p>
  <div class="row"><div><div class="price">${euro(p.price)}</div><small>pro Einheit</small></div><b>${available} im Regal</b></div>
  <div class="fields"><div><small>Je Einheit</small><b>${num(p.grams / 1000, 3)} kg</b></div><div><small>Volumen</small><b>${num(p.millilitres / 1000, 3)} l</b></div></div>
  ${row('Im Wagen / im Lager', held + ' / ' + stock)}
  ${q.demand ? info('Standardbeet · ' + q.demand.required + ' Portion · ' + q.demand.free + ' frei · ' + q.demand.ordered + ' bestellt.') : ''}
  <div class="line"></div>
  <div class="row"><div class="stepper">${btn('less', icon('minus'), '', '', amount <= 1)}<input aria-label="Stückzahl" id="amount" type="number" step="1" min="1" max="${p.shelf}" value="${amount}">${btn('more', icon('plus'), '', '', amount >= p.shelf)}</div>
  <b>${euro(q.cost)}</b></div>
  ${warn(q.why || (!q.canPay ? 'Der Betrag übersteigt dein Guthaben. Prüfe die Menge.' : ''))}
  ${s.cart < 0 ? btn(s.order ? 'bag' : 'carts', s.order ? 'Bestellung abholen' : 'Korb oder Wagen holen', 'primary wide') : btn('take', icon('basket') + 'Einpacken', 'primary wide', '', !!q.why)}
  ${held ? btn('back', 'Zurück ins Regal', 'wide', '', !!q.back) + warn(q.back) : ''}
  ${btn('list', listed ? 'Listenmenge aktualisieren' : 'Auf die Einkaufsliste', 'wide', '', f.busy)}
  ${s.cart >= 0 ? btn('bag', 'Einkauf prüfen · ' + euro(s.checkout.cost), 'plain') : ''}`;
}

function farm() {
  if (s.order) return basket();
  const readySeeds = data.goods.filter((g) => g.kind === 'Saatgut' && s.stock[g.i][2] > 0);
  if (!readySeeds.some((g) => g.key === sowing))
    sowing = readySeeds.find((g) => g.key === 'pea')?.key || readySeeds[0]?.key || '';
  let m = steps(4) + '<h2>Dein Hof</h2>';
  if (s.slip) m += '<h3>Letzter Einkauf</h3>' + lines(s.slip);
  if (s.cart >= 0 && s.checkout.lines.length)
    return (
      m +
      info('Deine unbezahlten Artikel bleiben am Markt. Schließe erst den Einkauf ab.') +
      btn('bag', 'Zum Warenkorb', 'primary wide')
    );
  if (!s.bed)
    m +=
      feature(
        'leaf',
        'Erstes Beet · 2 × 2 m',
        'Am freien Platz neben dem Wohnhaus kannst du mit der Hacke ein Beet anlegen.',
      ) + btn('hoe', 'Boden lockern', 'primary wide', '', f.busy);
  else if (!s.bed.crop) {
    m += feature('leaf', 'Die Erde ist vorbereitet', 'Wähle die Kultur und den Abstand für die Aussaat.');
    if (sowing) {
      m +=
        '<label class="stack">Saatgut<select id="crop">' +
        readySeeds
          .map(
            (g) =>
              `<option value="${g.key}" ${sowing === g.key ? 'selected' : ''}>${esc(g.name)} · ${s.stock[g.i][2]} Portion(en)</option>`,
          )
          .join('') +
        '</select></label>' +
        '<label class="stack">Pflanzabstand<select id="density">' +
        ['Einzelpflanze', 'Weit', 'Standard', 'Eng']
          .map(
            (k, i) =>
              `<option value="${i - 2}" ${density === i - 2 ? 'selected' : ''}>${k} · ${i === 3 ? '2 Portionen' : '1 Portion'}</option>`,
          )
          .join('') +
        '</select></label>' +
        btn('sow', esc(get(sowing).name) + ' aussäen', 'primary wide', '', f.busy);
    } else m += info('Es ist kein Saatgut im Lager. Kaufe eine Portion im Markt.');
  } else {
    const b = s.bed;
    m +=
      feature(
        'check',
        esc(get(b.crop)?.name || b.crop) + ' ausgesät',
        'Der Samen liegt in der Erde. Wasser und Pflege beeinflussen die Entwicklung.',
      ) +
      row('Bodenfeuchte', num(b.moisture, 1) + ' %') +
      row('Kompost', b.feed ? 'eingearbeitet' : 'noch offen');
    if (!b.feed && s.stock[get('compost').i][2])
      m += btn('feed', 'Kompost einarbeiten', 'wide', '', f.busy);
    m +=
      btn('water', 'Beet gießen', 'primary wide', '', f.busy) +
      info(
        'Die Vorschau endet bei der ersten Beetpflege. Ernte und Verkauf kannst du in der Windows-Version fortsetzen.',
      );
  }
  return (
    m + btn('station', 'Wieder zum Markt', 'wide', '', f.busy) + btn('lookBed', 'Beet ansehen', 'plain')
  );
}
function catalog() {
  const category = [...new Set(data.goods.map((g) => g.kind))];
  return (
    '<h2>Sortiment</h2><input id="query" type="search" aria-label="Artikel suchen" placeholder="Artikel oder Verwendung …" value="' +
    esc(query) +
    '"><div class="row"><select class="flex" aria-label="Abteilung" id="filter"><option value="">Alle Abteilungen</option>' +
    category.map((c) => `<option ${filter === c ? 'selected' : ''}>${c}</option>`).join('') +
    '</select><b id="found"></b></div><div class="items" id="catalogRows"></div>'
  );
}
const norm = (v) =>
  v
    .toLowerCase()
    .replaceAll('ß', 'ss')
    .normalize('NFD')
    .replace(/[\u0300-\u036f]/g, '')
    .replace(/([aou])e/g, '$1');
function results() {
  const words = norm(query).trim().split(/\s+/);
  const all = data.goods.filter(
    (g) =>
      (!filter || filter === g.kind) &&
      words.every((w) => norm(g.name + ' ' + g.kind + ' ' + g.use).includes(w)),
  );
  $('#found').textContent = all.length;
  $('#catalogRows').innerHTML = all.length
    ? all.map(picker).join('')
    : info('Keine Treffer. Prüfe den Suchbegriff oder wähle alle Abteilungen.') +
      btn('clear', 'Filter löschen', 'wide');
}
function drawPanel(keep = false) {
  const el = $('#panelbody'),
    y = keep ? el.scrollTop : 0;
  const index = tab === 'product' ? 'catalog' : tab === 'carts' ? 'guide' : tab;
  $('#money').textContent = euro(s.money);
  const ct = s.order ? s.order.total - s.order.delivered : total(s.checkout.lines);
  $('#count').hidden = !ct;
  $('#count').textContent = ct;
  $('#kicker').textContent = {
    guide: 'Dein Rundgang',
    product: 'Am Regal',
    catalog: 'Fachmarkt · ' + data.goods.length + ' Artikel',
    farm: 'Garten & Lager',
    bag: s.order ? 'Bestellung' : 'Liste & Wagen',
    carts: 'Am Eingang',
  }[tab];
  $$('#dock button').forEach((e) => {
    e.classList.toggle('active', e.dataset.a === index);
    e.setAttribute('aria-pressed', String(e.dataset.a === index));
  });
  el.innerHTML = { catalog, guide, product, bag: basket, farm, carts: guide }[tab]();
  if (tab === 'catalog') results();
  if (tab === 'product') {
    $('[data-a="less"]').setAttribute('aria-label', 'Eine Einheit weniger');
    $('[data-a="more"]').setAttribute('aria-label', 'Eine Einheit mehr');
  }
  el.scrollTop = y;
  view.update(
    s,
    tab === 'product' ? chosen : '',
    f.busy ? s.road : tab === 'bag' ? s.plan?.path || [] : [],
  );
  pins();
}
let anchors = [];
function pins() {
  anchors = [];
  let html = '';
  function pin(a, label, x, y, z, ico, k = '', focus = false, max = 45) {
    anchors.push({ x, y, z, max, focus });
    html += btn(a, icon(ico) + esc(label), 'pin' + (focus ? ' focus' : ''), k);
  }
  if (tab === 'product') {
    const p = get(chosen);
    pin(
      'product',
      p.name + ' · ' + euro(p.price),
      p.x + 0.5,
      1.98,
      p.z + 0.5,
      p.tub ? 'leaf' : 'package',
      p.key,
      true,
    );
  }
  if (tab === 'farm' || s.bed)
    pin('farm', s.bed?.crop ? 'Dein Beet' : 'Beetplatz', 1, 0.75, 1, 'leaf', '', tab === 'farm');
  pin('farm', 'Hoflager', data.home[0] + 0.5, 2, data.home[1] + 0.5, 'home');
  pin('carts', 'Wagen', 44.5, 1.66, -0.5, 'cart', '', tab === 'carts' || (tab === 'guide' && s.cart < 0));
  pin('bag', 'Kasse', 45.5, 1.85, 5, 'receipt', '', s.till);
  pin('dock', s.order ? 'Zur Abholung' : 'Ausgabe', 43.2, 2.1, 9.5, 'package', '', !!s.order);
  const all = new Set();
  for (const k of ['pea', 'compost', ...data.goods.map((g) => g.key)]) {
    const p = get(k);
    if (all.has(p.run)) continue;
    all.add(p.run);
    if (tab === 'product' && get(chosen).run === p.run) continue;
    const demo = tab === 'guide' && ['pea', 'compost'].includes(k);
    pin(
      'product',
      demo ? p.name : (p.run + 1).toString().padStart(2, '0') + ' · ' + p.kind,
      demo ? p.x + 0.5 : p.x + 2.2,
      2.04,
      p.z + 0.43,
      p.tub || p.kind === 'Saatgut' ? 'leaf' : 'package',
      k,
      demo && s.cart >= 0,
      32,
    );
  }
  $('#pins').innerHTML = html;
  anchors.forEach((v, i) => (v.el = $('#pins').children[i]));
  anchors.sort((a, b) => Number(b.focus) - Number(a.focus));
}
function positionPins() {
  const [x, z, r, roof] = view.position();
  const rects = [],
    right = $('#panel').getBoundingClientRect();
  const mobile = right.left < 30;
  for (const p of anchors) {
    if (roof || r > p.max || Math.hypot(p.x - x, p.z - z) > r * 0.8) {
      p.el.hidden = true;
      continue;
    }
    const [u, v, out] = view.project(p.x, p.y, p.z);
    const maxY = (mobile ? right.top : innerHeight - 85) - $('header').offsetHeight;
    const w = p.focus ? 158 : 116,
      free = mobile ? innerWidth : right.left;
    p.el.hidden =
      out ||
      u < w / 2 ||
      u > free - w / 2 ||
      v < 42 ||
      v > maxY ||
      (!p.focus && rects.some(([a, b]) => Math.abs(a - u) < 132 && Math.abs(b - v) < 43));
    if (!p.el.hidden) {
      rects.push([u, v]);
      p.el.style.left = u + 'px';
      p.el.style.top = v + 'px';
    }
  }
  $('#district').textContent = roof
    ? 'Haupteingang'
    : x > 38
      ? z < -12
        ? 'Gartencenter'
        : z > 7
          ? 'Warenausgabe'
          : 'Gartenforum'
      : x < 9
        ? 'Dein Hof'
        : 'Dorfweg';
}
function dispatch(a, k) {
  if (a === 'help') {
    showHelp();
    return;
  }
  if (!ready) return;
  switch (a) {
    case 'size':
      cartChoice = +k;
      drawPanel(true);
      break;
    case 'cart':
      act('cart', '', cartChoice);
      break;
    case 'carts':
      go('carts');
      view.focus(45.2, -0.4, 6.6);
      break;
    case 'guide':
      go(a);
      if (!f.busy) {
        if (s.order) view.focus(43, 9, 7);
        else if (s.cart < 0 && s.slip) view.focus(-2, -2, 14);
        else view.focus(48.5, -1.7, 12);
      }
      break;
    case 'catalog':
      go(a);
      break;
    case 'clear':
      filter = query = '';
      go('catalog');
      break;
    case 'bag':
      go(a);
      if (!f.busy) {
        if (s.order) view.focus(43.2, 9, 7.8);
        else if (s.till) view.focus(46, 4, 7.2);
        else if (s.plan) view.focus(51.7, -3, 25);
      }
      break;
    case 'farm':
      go(a);
      view.focus(-2, -2, 14);
      break;
    case 'lookBed':
      view.focus(1, 1, 6.5);
      break;
    case 'dock':
      go('bag');
      view.focus(43.5, 9.3, 7.8);
      break;
    case 'product':
      choose(k);
      break;
    case 'list':
      act('list', chosen, amount);
      break;
    case 'unlist':
      act('list', k, 0);
      break;
    case 'putback':
      act('back', k, 1);
      break;
    case 'take':
    case 'back':
      act(a, chosen, amount);
      break;
    case 'demo': {
      if (f.busy) return;
      for (let id of ['pea', 'compost']) {
        if (!s.list.some((p) => p.key === id)) {
          let res = JSON.parse(P.Do('list', id, 1, 0));
          if (!res.ok) {
            feedback(res.message, false);
            break;
          }
        }
      }
      pull();
      save();
      view.focus(51.5, -2, 22);
      go('bag');
      break;
    }
    case 'less':
    case 'more':
      amount = Math.min(get(chosen).shelf, Math.max(1, amount + (a === 'less' ? -1 : 1)));
      drawPanel(true);
      break;
    case 'sow':
      act('sow', sowing, density);
      break;
    case 'map':
      view.focus(51, -11, 48);
      break;
    case 'closer':
      view.zoom(0.77);
      break;
    case 'farther':
      view.zoom(1.3);
      break;
    case 'rotate':
      view.rotate();
      break;
    case 'follow':
      view.focus(f.x, f.z, 7.9, true);
      break;
    case 'entrance':
      view.focus(44, 0, 18, false, true);
      break;
    default:
      act(a);
      break;
  }
}
function showHelp() {
  $('#saves').textContent = canSave
    ? 'Fortschritt wird nur in diesem Browser für die Vorschau gespeichert. Beim Neustart des Besuchs wird dieser Fortschritt zurückgesetzt.'
    : 'In diesem Browser bleibt der Fortschritt nur bis zum Schließen der Seite erhalten.';
  $('#reset').textContent = 'Besuch neu starten';
  $('#reset').disabled = !ready;
  $('#dialog').showModal();
}
document.addEventListener('click', (e) => {
  let b = e.target.closest('button[data-a]');
  if (b && !b.disabled) dispatch(b.dataset.a, b.dataset.key || '');
});
document.addEventListener('input', (e) => {
  if (e.target.id === 'query') {
    query = e.target.value;
    results();
  }
});
document.addEventListener('change', (e) => {
  const el = e.target;
  if (el.id === 'filter') {
    filter = el.value;
    results();
  }
  if (el.id === 'amount') {
    const n = el.valueAsNumber;
    if (!Number.isInteger(n) || n < 1 || n > get(chosen).shelf) {
      el.value = amount;
      feedback('Gib eine ganze Menge von 1 bis ' + get(chosen).shelf + ' ein.', false);
      return;
    }
    amount = n;
    drawPanel(true);
  }
  if (el.id === 'density') density = +el.value;
  if (el.id === 'crop') sowing = el.value;
});
$('#minimize').onclick = () => collapse(!$('#panel').classList.contains('folded'));
$('#refresh').onclick = () => location.reload();
$('#speed').onclick = () => {
  speed = speed === 2 ? 5 : speed === 5 ? 1 : 2;
  $('#speed').textContent = speed + '×';
};
$('#stop').onclick = () => act('stop');
$('#pause').onclick = () => {
  paused = !paused;
  save();
};
$('#sound').innerHTML = icon('mute');
$('#sound').onclick = () => {
  sound = !sound;
  $('#sound').innerHTML = icon(sound ? 'sound' : 'mute');
  $('#sound').title = 'Akustische Hinweise ' + (sound ? 'ausschalten' : 'einschalten');
  $('#sound').setAttribute('aria-label', $('#sound').title);
  $('#sound').setAttribute('aria-pressed', String(sound));
  signal();
};
$('#reset').onclick = () => {
  if ($('#reset').textContent !== 'Wirklich neu starten?') {
    $('#reset').textContent = 'Wirklich neu starten?';
    return;
  }
  $('#dialog').close();
  act('reset');
};
$('#continue').onclick = () => $('#dialog').close();
document.addEventListener('keydown', (e) => {
  if (!ready || $('#dialog').open || /INPUT|SELECT|BUTTON/.test(e.target.tagName)) return;
  if (e.key === 'Escape') {
    if (tab === 'product') go(tabBefore);
    else collapse(!$('#panel').classList.contains('folded'));
  }
  if (e.key === ' ' && f.busy) {
    e.preventDefault();
    paused = !paused;
  }
  if (e.key === '+') view.zoom(0.8);
  if (e.key === '-') view.zoom(1.2);
});
window.addEventListener('pagehide', save);
document.addEventListener('visibilitychange', () => {
  if (document.hidden) save();
});
const jobNames = {
  take_pack: 'Ware einpacken',
  give_back: 'Zurückstellen',
  walk: 'Auf dem Weg',
  collect_goods: 'Ware abholen',
  receive_goods: 'Einlagern',
  hoe: 'Boden lockern',
  sow: 'Aussäen',
  feed: 'Kompost einarbeiten',
  water: 'Beet gießen',
};
let last = 0,
  labels = 0,
  hudTime = -1;
function frame(now) {
  const dt = Math.max(0.001, Math.min(0.075, (now - (last || now - 16)) * 0.001));
  last = now;
  if (!$('#dialog').open && !document.hidden && f.busy && !paused) {
    let before = f;
    f = JSON.parse(P.Tick(dt * speed));
    if (!f.busy || before.rev !== f.rev || before.n !== f.n || before.load !== f.load) {
      s = JSON.parse(P.State());
      if (!f.busy) {
        if (['ship', 'pickup'].includes(lastWork) && !s.order) {
          tab = 'farm';
          view.focus(-2, -2, 14);
        }
        if (lastWork === 'station') tab = 'carts';
        if (lastWork === 'take' || lastWork === 'back') tab = 'guide';
        if (lastWork === 'route' || lastWork === 'till') tab = 'bag';
        if (lastWork === 'hoe' || lastWork === 'sow' || lastWork === 'feed' || lastWork === 'water')
          view.focus(1, 1, 6.6);
        if (
          ['take', 'back', 'pickup', 'ship', 'sow', 'hoe', 'water', 'feed'].includes(lastWork) &&
          s.message
        )
          feedback(s.message);
        if (lastWork === 'route' || lastWork === 'till')
          feedback('Kasse erreicht. Prüfe den Betrag vor der Zahlung.');
        if (s.order && s.order.carrier < 0 && lastWork === 'pickup')
          feedback('Ein Teil der Ware wartet noch an der Ausgabe.');
        lastWork = '';
        save();
        signal();
        drawPanel();
      } else if (before.n !== f.n || before.load !== f.load) {
        view.update(s, '', s.road);
        if (now - lastSave > 2500) save();
      }
    }
  }
  $('#work').hidden = !f.busy;
  if (f.busy) {
    $('#stop').hidden = !!s.order?.courier;
    $('#job').textContent = paused
      ? 'Pausiert'
      : s.order?.courier
        ? 'Mira liefert'
        : f.load
          ? 'Mit Ware unterwegs'
          : jobNames[f.task] || 'Unterwegs';
    $('#workHint').textContent =
      f.item && get(f.item)
        ? get(f.item).name + ' · ' + f.n + ' Auftragsschritte'
        : s.order
          ? s.order.onBoard + ' unterwegs · ' + s.order.delivered + ' im Lager'
          : '';
    $('#pause').textContent = paused ? '▶' : 'Ⅱ';
    $('#pause').setAttribute('aria-label', paused ? 'Fortsetzen' : 'Pause');
  }
  if (f.t !== hudTime) {
    hudTime = f.t;
    $('#time').textContent =
      String(Math.floor(f.t / 60)).padStart(2, '0') + ':' + String(f.t % 60).padStart(2, '0');
  }
  view.draw(f, dt);
  if (now - labels > 42) {
    positionPins();
    labels = now;
  }
  requestAnimationFrame(frame);
}
function fail(err) {
  console.error(err);
  ready = false;
  $('#intro').hidden = false;
  $('#phase').textContent =
    'Die Vorschau konnte nicht vollständig geladen werden. Prüfe die Verbindung und lade erneut. ' +
    String(err?.message || err).slice(0, 120);
  $('#refresh').hidden = false;
  $('#loading').hidden = true;
}
async function boot() {
  globalThis.bloomNfkc = (value) => value.normalize('NFKC');
  const { dotnet } = await import('./_framework/dotnet.js');
  const runtime = await dotnet
    .withDiagnosticTracing(false)
    .withModuleConfig({
      onDownloadResourceProgress: (done, total) => {
        $('#phase').textContent = 'Spielkern laden · ' + done + ' von ' + total + ' Dateien';
        $('#loading').max = total;
        $('#loading').value = done;
      },
    })
    .create();
  $('#phase').textContent = 'Mila geht zur Wagenstation …';
  $('#loading').removeAttribute('value');
  await new Promise((resolve) => requestAnimationFrame(resolve));
  ({ Preview: P } = await runtime.getAssemblyExports('Live'));
  data = JSON.parse(P.Load());
  if (data.error) throw Error(data.error);
  data.goods.forEach((g, i) => (g.i = i));
  items = new Map(data.goods.map((g) => [g.key, g]));
  try {
    const b = localStorage.getItem(storage);
    if (b) {
      restored = P.Resume(b);
      if (!restored) canSave = false;
    }
  } catch {
    canSave = false;
  }
  pull();
  $('#phase').textContent = 'Regale, Pflanzen und Wege aufbauen …';
  view = await makeView(data, choose, pickGround);
  $('#panel').hidden = false;
  $('#hud').hidden = false;
  $('#mode').textContent = view.kind;
  if (view.kind === '3D')
    $('#orbit').insertAdjacentHTML(
      'beforeend',
      '<button class="icon" data-a="entrance" title="Eingang von außen" aria-label="Eingang von außen">' +
        icon('store') +
        '</button>',
    );
  if (restored) {
    if (s.order || s.cart >= 0) tab = 'bag';
    else if (s.slip || s.bed) tab = 'farm';
    view.focus(f.x, f.z, 10, f.busy);
    if (f.busy) lastWork = f.task === 'walk' ? 'walk' : s.order ? 'pickup' : '';
    feedback('Dein Besuch wurde fortgesetzt.');
  }
  if (!canSave) feedback('Dieser Besuch läuft ohne Speichern. Vorhandene Daten bleiben unberührt.', false);
  if (view.kind !== '3D') feedback('WebGL 2 ist nicht verfügbar. Du kannst im Lageplan einkaufen.');
  $('#intro').hidden = true;
  ready = true;
  drawPanel();
  view.resize();
  frame(performance.now());
}
boot().catch(fail);
