import { icon } from './icons.js';  // ↳ Bindet { icon } from './icons.js'; ein.
import { makeView } from './scene.js';  // ↳ Bindet { makeView } from './scene.js'; ein.
const $ = (q) => document.querySelector(q),  // ↳ Setzt $ auf (q) => document.querySelector(q),
  $$ = (q) => document.querySelectorAll(q);  // ↳ Setzt $$ auf (q) =>…
const euro = (n) => Number(n).toLocaleString('de-DE', { style: 'currency', currency: 'EUR' }),  // ↳ Setzt euro auf (n) =>…
  num = (n, d = 2) => Number(n).toLocaleString('de-DE', { maximumFractionDigits: d });  // ↳ Setzt num auf (n, d = 2) =>…
const esc = (s) =>  // ↳ Setzt esc auf (s) =>
  String(s ?? '')  // ↳ Ruft String auf.
    .replaceAll('&', '&amp;')  // ↳ Ruft .replaceAll auf.
    .replaceAll('<', '&lt;')  // ↳ Ruft .replaceAll auf.
    .replaceAll('>', '&gt;')  // ↳ Ruft .replaceAll auf.
    .replaceAll('"', '&quot;');  // ↳ Ruft .replaceAll auf.
const unit = (key, n) => n + ' × ' + esc(get(key).name);  // ↳ Setzt unit auf (key, n) => n + ' × ' +…
const get = (k) => items.get(k),  // ↳ Setzt get auf (k) => items.get(k),
  storage = 'bloom.markt.023.live.1';  // ↳ Setzt storage auf 'bloom.markt.023.live.1';
const btn = (a, t, c = '', k = '', d = false) =>  // ↳ Setzt btn auf (a, t, c = '', k = '', d = false)…
  `<button data-a="${a}" data-key="${esc(k)}" class="${c}" ${d ? 'disabled' : ''}>${t}</button>`;  // ↳ Ergänzt den aktuellen Ausdruck um `<button data-a="${a}"…
const feature = (ico, t, h) =>  // ↳ Setzt feature auf (ico, t, h) =>
  `<div class="feature"><span class="ico">${icon(ico)}</span><div><b>${t}</b><small>${h}</small></div></div>`;  // ↳ Ergänzt den aktuellen Ausdruck um `<div class="feature"><span…
const row = (k, v) => `<div class="row"><span>${k}</span><b>${v}</b></div>`;  // ↳ Setzt row auf (k, v) => `<div…
const warn = (t) => (t ? `<p class="err">${esc(t)}</p>` : '');  // ↳ Setzt warn auf (t) => (t ? `<p…
const steps = (i) =>  // ↳ Setzt steps auf (i) =>
  '<div class="steps">' +  // ↳ Ergänzt den aktuellen Ausdruck um '<div class="steps">' +
  [0, 1, 2, 3, 4]  // ↳ Ergänzt den aktuellen Ausdruck um [0, 1, 2, 3, 4]
    .map((n) => '<div class="' + (n < i ? 'reached' : n === i ? 'here' : '') + '"></div>')  // ↳ Ruft .map auf.
    .join('') +  // ↳ Ruft .join auf.
  '</div>';  // ↳ Ergänzt den aktuellen Ausdruck um '</div>';
const info = (t) => `<p class="hint">${t}</p>`;  // ↳ Setzt info auf (t) => `<p class="hint">${t}</p>`;
const pill = (t) => `<span class="pill">${t}</span>`;  // ↳ Setzt pill auf (t) => `<span…
let P,  // ↳ Ergänzt den aktuellen Ausdruck um let P,
  view,  // ↳ Ergänzt den aktuellen Ausdruck um view,
  data,  // ↳ Ergänzt den aktuellen Ausdruck um data,
  items,  // ↳ Ergänzt den aktuellen Ausdruck um items,
  s,  // ↳ Ergänzt den aktuellen Ausdruck um s,
  f,  // ↳ Ergänzt den aktuellen Ausdruck um f,
  tab = 'guide',  // ↳ Setzt tab auf 'guide',
  chosen = 'pea',  // ↳ Setzt chosen auf 'pea',
  amount = 1,  // ↳ Setzt amount auf 1,
  cartChoice = 0,  // ↳ Setzt cartChoice auf 0,
  filter = '',  // ↳ Setzt filter auf '',
  query = '',  // ↳ Setzt query auf '',
  speed = 2,  // ↳ Setzt speed auf 2,
  paused = false,  // ↳ Setzt paused auf false,
  ready = false,  // ↳ Setzt ready auf false,
  tabBefore = 'catalog',  // ↳ Setzt tabBefore auf 'catalog',
  step = 0,  // ↳ Setzt step auf 0,
  lastWork = '',  // ↳ Setzt lastWork auf '',
  lastSave = 0,  // ↳ Setzt lastSave auf 0,
  canSave = true,  // ↳ Setzt canSave auf true,
  density = 0,  // ↳ Setzt density auf 0,
  sowing = '',  // ↳ Setzt sowing auf '',
  notice = 0,  // ↳ Setzt notice auf 0,
  restored = false;  // ↳ Setzt restored auf false;
let sound = false,  // ↳ Setzt sound auf false,
  audio;  // ↳ Ergänzt den aktuellen Ausdruck um audio;
function signal(ok = true) {  // ↳ Definiert die Funktion signal
  if (!sound) return;  // ↳ Prüft die Bedingung (!sound) return;
  try {  // ↳ Beginnt einen Abschnitt mit Fehlerbehandlung.
    audio ??= new AudioContext();  // ↳ Ergänzt signal um audio ??= new AudioContext();
    if (audio.state === 'suspended') audio.resume();  // ↳ Prüft die Bedingung (audio.state === 'suspended') audio.resume();
    const src = audio.createOscillator(),  // ↳ Setzt src auf audio.createOscillator(),
      gain = audio.createGain(),  // ↳ Setzt gain auf audio.createGain(),
      now = audio.currentTime;  // ↳ Setzt now auf audio.currentTime;
    src.frequency.setValueAtTime(ok ? 540 : 220, now);  // ↳ Ruft src.frequency.setValueAtTime auf.
    src.frequency.exponentialRampToValueAtTime(ok ? 710 : 160, now + 0.105);  // ↳ Ruft src.frequency.exponentialRampToValueAtTime auf.
    gain.gain.setValueAtTime(0.0001, now);  // ↳ Ruft gain.gain.setValueAtTime auf.
    gain.gain.exponentialRampToValueAtTime(0.038, now + 0.008);  // ↳ Ruft gain.gain.exponentialRampToValueAtTime auf.
    gain.gain.exponentialRampToValueAtTime(0.0001, now + 0.15);  // ↳ Ruft gain.gain.exponentialRampToValueAtTime auf.
    src.connect(gain);  // ↳ Ruft src.connect auf.
    gain.connect(audio.destination);  // ↳ Ruft gain.connect auf.
    src.start();  // ↳ Ruft src.start auf.
    src.stop(now + 0.16);  // ↳ Ruft src.stop auf.
  } catch {  // ↳ Behandelt einen Fehler im vorhergehenden Abschnitt.
    sound = false;  // ↳ Setzt sound auf false;
  }  // ↳ Ende von signal
}  // ↳ Ende von signal
function feedback(t, ok = true) {  // ↳ Definiert die Funktion feedback
  const el = $('#feedback');  // ↳ Setzt el auf $('#feedback');
  el.textContent = t;  // ↳ Setzt el.textContent auf t;
  el.classList.toggle('problem', !ok);  // ↳ Ruft el.classList.toggle auf.
  clearTimeout(notice);  // ↳ Ruft clearTimeout auf.
  notice = setTimeout(() => (el.textContent = ''), ok ? 3700 : 6300);  // ↳ Setzt notice auf setTimeout(() => (el.textContent…
}  // ↳ Ende von feedback
function save() {  // ↳ Definiert die Funktion save
  if (!canSave || !ready) return;  // ↳ Prüft die Bedingung (!canSave || !ready) return;
  try {  // ↳ Beginnt einen Abschnitt mit Fehlerbehandlung.
    const b = P.Save();  // ↳ Setzt b auf P.Save();
    if (!b || b.startsWith('!')) throw Error('save');  // ↳ Prüft die Bedingung (!b || b.startsWith('!')) throw Error('save');
    localStorage.setItem(storage, b);  // ↳ Ruft localStorage.setItem auf.
    lastSave = performance.now();  // ↳ Setzt lastSave auf performance.now();
  } catch {  // ↳ Behandelt einen Fehler im vorhergehenden Abschnitt.
    canSave = false;  // ↳ Setzt canSave auf false;
    feedback('Nur diese Sitzung ist verfügbar. Der Browser konnte den Hof nicht lokal sichern.', false);  // ↳ Ruft feedback auf.
  }  // ↳ Ende von save
}  // ↳ Ende von save
function pull() {  // ↳ Definiert die Funktion pull
  s = JSON.parse(P.State());  // ↳ Setzt s auf JSON.parse(P.State());
  f = JSON.parse(P.Tick(0));  // ↳ Setzt f auf JSON.parse(P.Tick(0));
}  // ↳ Ende von pull
function choose(k) {  // ↳ Definiert die Funktion choose
  if (!get(k)) return;  // ↳ Prüft die Bedingung (!get(k)) return;
  tabBefore = tab === 'bag' ? 'bag' : 'catalog';  // ↳ Setzt tabBefore auf tab === 'bag' ? 'bag' : 'catalog';
  chosen = k;  // ↳ Setzt chosen auf k;
  amount = 1;  // ↳ Setzt amount auf 1;
  let p = get(k);  // ↳ Setzt p auf get(k);
  view.focus(p.x + 0.5, p.z + 1.15, 5.9);  // ↳ Ruft view.focus auf.
  go('product');  // ↳ Ruft go auf.
}  // ↳ Ende von choose
function collapse(close) {  // ↳ Definiert die Funktion collapse
  $('#panel').classList.toggle('folded', close);  // ↳ Ruft $ auf.
  $('#minimize').setAttribute('aria-label', close ? 'Bedienfeld öffnen' : 'Bedienfeld einklappen');  // ↳ Ruft $ auf.
  $('#minimize').title = $('#minimize').getAttribute('aria-label');  // ↳ Ruft $ auf.
}  // ↳ Ende von collapse
function go(next, keep = false) {  // ↳ Definiert die Funktion go
  tab = next;  // ↳ Setzt tab auf next;
  collapse(false);  // ↳ Ruft collapse auf.
  drawPanel(keep);  // ↳ Ruft drawPanel auf.
}  // ↳ Ende von go
function pickGround(x, z) {  // ↳ Definiert die Funktion pickGround
  if (f.busy) return feedback('Mila ist unterwegs. Warte kurz oder wähle Stopp.');  // ↳ Prüft die Bedingung (f.busy) return feedback('Mila ist unterwegs.…
  if (x === 44 && z === -1) {  // ↳ Prüft die Bedingung (x === 44 && z === -1)
    go('carts');  // ↳ Ruft go auf.
    return;  // ↳ Beendet den Aufruf.
  }  // ↳ Ende von pickGround
  if (x === 45 && (z === 4 || z === 5)) {  // ↳ Prüft die Bedingung (x === 45 && (z === 4 || z === 5))
    go('bag');  // ↳ Ruft go auf.
    return;  // ↳ Beendet den Aufruf.
  }  // ↳ Ende von pickGround
  if (x >= 42 && x <= 43 && z >= 8 && z < 11) {  // ↳ Prüft die Bedingung (x >= 42 && x <= 43 && z >= 8 && z < 11)
    go('bag');  // ↳ Ruft go auf.
    return;  // ↳ Beendet den Aufruf.
  }  // ↳ Ende von pickGround
  if (x === 43 && z >= 1 && z <= 2) {  // ↳ Prüft die Bedingung (x === 43 && z >= 1 && z <= 2)
    act('station');  // ↳ Ruft act auf.
    return;  // ↳ Beendet den Aufruf.
  }  // ↳ Ende von pickGround
  if (x >= 0 && x < 2 && z >= 0 && z < 2) {  // ↳ Prüft die Bedingung (x >= 0 && x < 2 && z >= 0 && z < 2)
    go('farm');  // ↳ Ruft go auf.
    return;  // ↳ Beendet den Aufruf.
  }  // ↳ Ende von pickGround
  act('walk', '', x, z);  // ↳ Ruft act auf.
}  // ↳ Ende von pickGround
function act(op, key = '', n = 0, z = 0) {  // ↳ Definiert die Funktion act
  if (!ready) return;  // ↳ Prüft die Bedingung (!ready) return;
  const r = JSON.parse(P.Do(op, key, n, z));  // ↳ Setzt r auf JSON.parse(P.Do(op, key, n, z));
  feedback(r.message, r.ok);  // ↳ Ruft feedback auf.
  signal(r.ok);  // ↳ Ruft signal auf.
  if (!r.ok) return;  // ↳ Prüft die Bedingung (!r.ok) return;
  pull();  // ↳ Ruft pull auf.
  paused = false;  // ↳ Setzt paused auf false;
  save();  // ↳ Ruft save auf.
  if (op === 'reset') {  // ↳ Prüft die Bedingung (op === 'reset')
    cartChoice = 0;  // ↳ Setzt cartChoice auf 0;
    density = 0;  // ↳ Setzt density auf 0;
    sowing = '';  // ↳ Setzt sowing auf '';
    chosen = 'pea';  // ↳ Setzt chosen auf 'pea';
    query = '';  // ↳ Setzt query auf '';
    filter = '';  // ↳ Setzt filter auf '';
    speed = 2;  // ↳ Setzt speed auf 2;
    go('guide');  // ↳ Ruft go auf.
    view.focus(47.8, -1.85, 11.6);  // ↳ Ruft view.focus auf.
    return;  // ↳ Beendet den Aufruf.
  }  // ↳ Ende von act
  if (op === 'cart') {  // ↳ Prüft die Bedingung (op === 'cart')
    tab = 'guide';  // ↳ Setzt tab auf 'guide';
    view.focus(48.5, -2.55, 9.5);  // ↳ Ruft view.focus auf.
  }  // ↳ Ende von act
  if (op === 'pay') {  // ↳ Prüft die Bedingung (op === 'pay')
    tab = 'bag';  // ↳ Setzt tab auf 'bag';
    view.focus(43.2, 9, 7.7);  // ↳ Ruft view.focus auf.
  }  // ↳ Ende von act
  if (op === 'list') {  // ↳ Prüft die Bedingung (op === 'list')
    tab = 'bag';  // ↳ Setzt tab auf 'bag';
    if (s.plan?.picks?.length) view.focus(51.5, -3, 25);  // ↳ Prüft die Bedingung (s.plan?.picks?.length) view.focus(51.5, -3…
  }  // ↳ Ende von act
  if (f.busy) {  // ↳ Prüft die Bedingung (f.busy)
    lastWork = op;  // ↳ Setzt lastWork auf op;
    view.focus(f.x, f.z, op === 'pickup' || op === 'home' ? 12 : 8.6, true);  // ↳ Ruft view.focus auf.
    if (op === 'ship') view.focus(43.2, 9, 8);  // ↳ Prüft die Bedingung (op === 'ship') view.focus(43.2, 9, 8);
    if (op === 'station') tab = 'carts';  // ↳ Prüft die Bedingung (op === 'station') tab = 'carts';
    if (['till', 'back', 'route', 'pickup', 'ship'].includes(op)) tab = 'bag';  // ↳ Prüft die Bedingung (['till', 'back', 'route', 'pickup'…
    if (['sow', 'hoe', 'water', 'feed', 'home'].includes(op)) tab = 'farm';  // ↳ Prüft die Bedingung (['sow', 'hoe', 'water', 'feed'…
  }  // ↳ Ende von act
  if (op === 'stop' && !f.busy) lastWork = '';  // ↳ Prüft die Bedingung (op === 'stop' && !f.busy) lastWork = '';
  drawPanel();  // ↳ Ruft drawPanel auf.
}  // ↳ Ende von act
function lines(list, edit = false) {  // ↳ Definiert die Funktion lines
  return (  // ↳ Liefert (
    '<div class="items">' +  // ↳ Ergänzt lines um '<div class="items">' +
    list  // ↳ Ergänzt lines um list
      .map(  // ↳ Ruft .map auf.
        (l) =>  // ↳ Ergänzt lines um (l) =>
          `<div class="row">${btn('product', unit(l.key, l.units), 'itemname', l.key)}${l.price != null ? '<b>' + euro(l.price) + '</b>' : ''}${edit ? btn(edit === 'list' ? 'unlist' : 'putback', edit === 'list' ? 'Entfernen' : '− 1', 'small', l.key, f.busy) : ''}</div>`,  // ↳ Ergänzt lines um `<div class="row">${btn('product'…
      )  // ↳ Ende von lines
      .join('') +  // ↳ Ruft .join auf.
    '</div>'  // ↳ Ergänzt lines um '</div>'
  );  // ↳ Ende von lines
}  // ↳ Ende von lines
const total = (ls) => ls.reduce((n, l) => n + l.units, 0);  // ↳ Setzt total auf (ls) => ls.reduce((n, l) => n +…
function routeHint() {  // ↳ Definiert die Funktion routeHint
  const q = s.plan;  // ↳ Setzt q auf s.plan;
  if (!q) return '';  // ↳ Prüft die Bedingung (!q) return '';
  return (  // ↳ Liefert (
    (q.picks.length  // ↳ Ergänzt routeHint um (q.picks.length
      ? info(  // ↳ Ergänzt routeHint um ? info(
          `${q.picks.length} Regalstopps · ${num(q.metres, 1)} m · ca. ${num(q.minutes, 0)} Spielminuten`,  // ↳ Ergänzt routeHint um `${q.picks.length} Regalstopps ·…
        )  // ↳ Ende von routeHint
      : '') +  // ↳ Ergänzt routeHint um : '') +
    q.gaps.map((l) => warn(get(l.key).name + ' · ' + l.message)).join('') +  // ↳ Ruft q.gaps.map auf.
    (q.block  // ↳ Ergänzt routeHint um (q.block
      ? warn(q.gaps.length ? '' : q.block)  // ↳ Ergänzt routeHint um ? warn(q.gaps.length ? '' : q.block)
      : btn('route', 'Rundgang bis zur Kasse starten', 'primary wide')) +  // ↳ Ergänzt routeHint um : btn('route', 'Rundgang bis zur…
    info('Es wird erst bezahlt, wenn du den Betrag an der Kasse bestätigst.')  // ↳ Ruft info auf.
  );  // ↳ Ende von routeHint
}  // ↳ Ende von routeHint
function basket() {  // ↳ Definiert die Funktion basket
  let q = s.checkout,  // ↳ Setzt q auf s.checkout,
    h = s.haul,  // ↳ Setzt h auf s.haul,
    order = s.order;  // ↳ Setzt order auf s.order;
  if (order) {  // ↳ Prüft die Bedingung (order)
    const remains = order.total - order.delivered - order.onBoard;  // ↳ Setzt remains auf order.total - order.delivered -…
    const pending = order.carrier >= 0;  // ↳ Setzt pending auf order.carrier >= 0;
    return (  // ↳ Liefert (
      steps(3) +  // ↳ Ruft steps auf.
      '<h2>Warenausgabe</h2>' +  // ↳ Ergänzt basket um '<h2>Warenausgabe</h2>' +
      feature(  // ↳ Ruft feature auf.
        'receipt',  // ↳ Ergänzt basket um 'receipt',
        'Bezahlt · ' + euro(order.lines.reduce((a, l) => a + l.price, 0)),  // ↳ Ergänzt basket um 'Bezahlt · ' +…
        'Deine Bestellung bleibt bis zur Abholung am Markt.',  // ↳ Ergänzt basket um 'Deine Bestellung bleibt bis zur…
      ) +  // ↳ Ende von basket
      lines(order.lines) +  // ↳ Ruft lines auf.
      '<div class="summary">' +  // ↳ Ergänzt basket um '<div class="summary">' +
      row('Am Markt', remains) +  // ↳ Ruft row auf.
      row('Unterwegs', order.onBoard) +  // ↳ Ruft row auf.
      row('Im Hoflager', order.delivered) +  // ↳ Ruft row auf.
      '</div>' +  // ↳ Ergänzt basket um '</div>' +
      (pending  // ↳ Ergänzt basket um (pending
        ? info(  // ↳ Ergänzt basket um ? info(
            order.courier  // ↳ Ergänzt basket um order.courier
              ? 'Mira liefert. Die Ware ist nach der Entladung verfügbar.'  // ↳ Ergänzt basket um ? 'Mira liefert. Die Ware ist nach…
              : 'Mila holt deine Ware ab. Das Lager wird bei Ankunft gebucht.',  // ↳ Ergänzt basket um : 'Mila holt deine Ware ab. Das…
          )  // ↳ Ende von basket
        : (h  // ↳ Ergänzt basket um : (h
            ? info(  // ↳ Ergänzt basket um ? info(
                `Zu Fuß · ${h.kg} kg / ${h.litres} l je Weg · ${h.loads.length} Fahrt(en) · ${num(h.metres, 1)} m · ca. ${num(h.minutes, 0)} Spielminuten`,  // ↳ Ergänzt basket um `Zu Fuß · ${h.kg} kg / ${h.litres}…
              ) + warn(h.block)  // ↳ Ergänzt basket um ) + warn(h.block)
            : '') +  // ↳ Ergänzt basket um : '') +
          btn('pickup', 'Selbst abholen · kostenlos', 'primary wide', '', f.busy || !!h?.block) +  // ↳ Ruft btn auf.
          btn('ship', 'Mira beauftragen · ' + euro(s.fee), 'wide', '', f.busy || s.money < s.fee) +  // ↳ Ruft btn auf.
          (s.money < s.fee  // ↳ Ergänzt basket um (s.money < s.fee
            ? warn('Das Guthaben reicht nicht für eine Lieferung.')  // ↳ Ergänzt basket um ? warn('Das Guthaben reicht nicht…
            : info('Mira übernimmt eine Handladung. Ihr Weg kann nicht abgebrochen werden.'))) +  // ↳ Ergänzt basket um : info('Mira übernimmt eine…
      btn('dock', 'Zur Ausgabe schauen', 'plain')  // ↳ Ruft btn auf.
    );  // ↳ Ende von basket
  }  // ↳ Ende von basket
  let v = steps(s.till ? 2 : 1) + '<h2>' + (s.till ? 'An der Kasse' : 'Dein Einkauf') + '</h2>';  // ↳ Setzt v auf steps(s.till ? 2 : 1) + '<h2>' +…
  if (s.cart < 0) {  // ↳ Prüft die Bedingung (s.cart < 0)
    if (s.slip)  // ↳ Prüft die Bedingung (s.slip)
      v +=  // ↳ Aktualisiert v über += mit dem folgenden Ausdruck.
        feature('check', 'Im Hoflager angekommen', 'Der letzte Einkauf ist vollständig entladen.') +  // ↳ Ruft feature auf.
        lines(s.slip) +  // ↳ Ruft lines auf.
        btn('farm', 'Einkauf verwenden', 'primary wide');  // ↳ Ruft btn auf.
    else v += info('Hole einen Korb am Eingang. Vorgemerkte Artikel bleiben bis zur Aufnahme im Regal.');  // ↳ Verarbeitet den übrigen Fall.
    v += btn('carts', 'Zur Wagenstation', 'wide') + btn('catalog', 'Sortiment öffnen', 'wide');  // ↳ Aktualisiert v über += mit btn('carts', 'Zur Wagenstation', 'wide') +…
  } else {  // ↳ Wechselt zum Alternativzweig.
    const size = s.size;  // ↳ Setzt size auf s.size;
    v +=  // ↳ Aktualisiert v über += mit dem folgenden Ausdruck.
      `<div class="meta"><b>${data.carts[s.cart].name}</b>${btn('carts', 'Wechseln', 'plain')}</div>` +  // ↳ Ergänzt basket um `<div…
      `<div class="stack"><div class="meta">${num(size.grams / 1000, 3)} / ${size.maxKg} kg <span>${num(size.millilitres / 1000, 3)} / ${size.maxLitres} l</span></div><div class="meter"><i style="width:${Math.min(100, Math.max(size.grams / size.maxKg, size.millilitres / size.maxLitres) / 10)}%"></i></div></div>`;  // ↳ Ergänzt basket um `<div class="stack"><div…
    if (q.lines.length) {  // ↳ Prüft die Bedingung (q.lines.length)
      v +=  // ↳ Aktualisiert v über += mit dem folgenden Ausdruck.
        lines(q.lines, 'cart') +  // ↳ Ruft lines auf.
        '<div class="summary">' +  // ↳ Ergänzt basket um '<div class="summary">' +
        row('Summe', euro(q.cost)) +  // ↳ Ruft row auf.
        row('Nach Zahlung', euro(s.money - q.cost)) +  // ↳ Ruft row auf.
        '</div>' +  // ↳ Ergänzt basket um '</div>' +
        warn(q.block);  // ↳ Ruft warn auf.
      if (h && !h.block)  // ↳ Prüft die Bedingung (h && !h.block)
        v += info(  // ↳ Aktualisiert v über += mit info(
          `Abholung ab Kasse · ${h.loads.length} Weg(e) · ${num(h.metres, 1)} m · ca. ${num(h.minutes, 0)} Spielminuten`,  // ↳ Ergänzt basket um `Abholung ab Kasse ·…
        );  // ↳ Ende von basket
      if (h?.block && !f.busy) v += warn(h.block);  // ↳ Prüft die Bedingung (h?.block && !f.busy) v += warn(h.block);
      v += btn(  // ↳ Aktualisiert v über += mit btn(
        s.till ? 'pay' : 'till',  // ↳ Ergänzt basket um s.till ? 'pay' : 'till',
        s.till ? 'Jetzt ' + euro(q.cost) + ' bezahlen' : 'Zur Kasse gehen ' + icon('forward'),  // ↳ Ergänzt basket um s.till ? 'Jetzt ' + euro(q.cost) +…
        'primary wide',  // ↳ Ergänzt basket um 'primary wide',
        '',  // ↳ Ergänzt basket um '',
        f.busy || !!q.block,  // ↳ Ergänzt basket um f.busy || !!q.block,
      );  // ↳ Ende von basket
    } else v += info('Der Wagen ist leer. Wähle einen Artikel im Regal oder nutze die Einkaufsliste.');  // ↳ Wechselt zum Alternativzweig.
    v += btn('catalog', 'Weitere Ware ansehen', 'wide');  // ↳ Aktualisiert v über += mit btn('catalog', 'Weitere Ware ansehen', 'wide');
  }  // ↳ Ende von basket
  if (s.list.length)  // ↳ Prüft die Bedingung (s.list.length)
    v += '<div class="line"></div><h3>Einkaufsliste</h3>' + lines(s.list, 'list') + routeHint();  // ↳ Aktualisiert v über += mit '<div…
  return v;  // ↳ Liefert v
}  // ↳ Ende von basket
function guide() {  // ↳ Definiert die Funktion guide
  if (s.order || (s.till && s.checkout.lines.length)) return basket();  // ↳ Prüft die Bedingung (s.order || (s.till &&…
  if (s.slip && s.cart < 0 && !f.busy) return farm();  // ↳ Prüft die Bedingung (s.slip && s.cart < 0 && !f.busy) return farm();
  if (s.cart < 0 || tab === 'carts') {  // ↳ Prüft die Bedingung (s.cart < 0 || tab === 'carts')
    let active = tab === 'carts';  // ↳ Setzt active auf tab === 'carts';
    let title = active ? 'Wagen auswählen' : 'Willkommen im Gartenforum';  // ↳ Setzt title auf active ? 'Wagen auswählen' :…
    const c = data.carts[cartChoice];  // ↳ Setzt c auf data.carts[cartChoice];
    return (  // ↳ Liefert (
      steps(0) +  // ↳ Ruft steps auf.
      '<h2>' +  // ↳ Ergänzt guide um '<h2>' +
      title +  // ↳ Ergänzt guide um title +
      '</h2>' +  // ↳ Ergänzt guide um '</h2>' +
      (!active  // ↳ Ergänzt guide um (!active
        ? '<p>Begleite Mila vom Saatgutregal bis ins eigene Beet.</p>' +  // ↳ Ergänzt guide um ? '<p>Begleite Mila vom…
          feature(  // ↳ Ruft feature auf.
            'basket',  // ↳ Ergänzt guide um 'basket',
            'Dein erster Einkauf',  // ↳ Ergänzt guide um 'Dein erster Einkauf',
            'Mit Erbsen und Kompost kannst du sofort loslegen. Beides passt in einen Handkorb.',  // ↳ Ergänzt guide um 'Mit Erbsen und Kompost kannst du…
          ) +  // ↳ Ende von guide
          `<div class="summary">${row('1 × Erbse', euro(get('pea').price))}${row('1 × Kompost', euro(get('compost').price))}${row('Zusammen', euro(get('pea').price + get('compost').price))}</div>`  // ↳ Ergänzt guide um `<div class="summary">${row('1 ×…
        : info('Ein Wagen ist im Markt kostenlos. Seine Traglast bestimmt, was in einen Rundgang passt.') +  // ↳ Ergänzt guide um : info('Ein Wagen ist im Markt…
          '<div class="items">' +  // ↳ Ergänzt guide um '<div class="items">' +
          data.carts  // ↳ Ergänzt guide um data.carts
            .map((t, i) =>  // ↳ Ruft .map auf.
              btn(  // ↳ Ruft btn auf.
                'size',  // ↳ Ergänzt guide um 'size',
                icon(i ? 'cart' : 'basket') +  // ↳ Ruft icon auf.
                  `<div class="info">${t.name}<small>${t.load.maxKg} kg · ${t.load.maxLitres} l</small></div>` +  // ↳ Ergänzt guide um `<div…
                  (i === cartChoice ? icon('check') : ''),  // ↳ Ergänzt guide um (i === cartChoice ? icon('check') :…
                'picker ' + (i === cartChoice ? 'current' : ''),  // ↳ Ergänzt guide um 'picker ' + (i === cartChoice ?…
                i,  // ↳ Ergänzt guide um i,
              ),  // ↳ Ende von guide
            )  // ↳ Ende von guide
            .join('') +  // ↳ Ruft .join auf.
          '</div>') +  // ↳ Ergänzt guide um '</div>') +
      (s.service  // ↳ Ergänzt guide um (s.service
        ? btn('cart', icon(cartChoice ? 'cart' : 'basket') + c.name + ' nehmen', 'primary wide', '', f.busy)  // ↳ Ergänzt guide um ? btn('cart', icon(cartChoice ?…
        : btn('station', 'Zur Wagenstation gehen', 'primary wide', '', f.busy)) +  // ↳ Ergänzt guide um : btn('station', 'Zur Wagenstation…
      (!active  // ↳ Ergänzt guide um (!active
        ? btn('carts', 'Anderen Wagen wählen', 'wide') +  // ↳ Ergänzt guide um ? btn('carts', 'Anderen Wagen…
          info('Du kannst dich frei umsehen und dein eigenes Sortiment zusammenstellen.')  // ↳ Ruft info auf.
        : btn('guide', 'Zum Rundgang', 'plain'))  // ↳ Ergänzt guide um : btn('guide', 'Zum Rundgang'…
    );  // ↳ Ende von guide
  }  // ↳ Ende von guide
  if (s.checkout.lines.length) {  // ↳ Prüft die Bedingung (s.checkout.lines.length)
    const has = (k) => s.stock[get(k).i][1] > 0;  // ↳ Setzt has auf (k) => s.stock[get(k).i][1] > 0;
    let next = !has('pea') ? 'pea' : !has('compost') ? 'compost' : '';  // ↳ Setzt next auf !has('pea') ? 'pea' :…
    return (  // ↳ Liefert (
      steps(1) +  // ↳ Ruft steps auf.
      '<h2>Weiter einkaufen?</h2>' +  // ↳ Ergänzt guide um '<h2>Weiter einkaufen?</h2>' +
      feature(  // ↳ Ruft feature auf.
        'basket',  // ↳ Ergänzt guide um 'basket',
        total(s.checkout.lines) + ' im Wagen · ' + euro(s.checkout.cost),  // ↳ Ruft total auf.
        'Die Ware ist reserviert. Bezahlt wird an der Kasse.',  // ↳ Ergänzt guide um 'Die Ware ist reserviert. Bezahlt…
      ) +  // ↳ Ende von guide
      lines(s.checkout.lines) +  // ↳ Ruft lines auf.
      (next ? btn('product', get(next).name + ' im Regal ansehen', 'wide', next) : '') +  // ↳ Ergänzt guide um (next ? btn('product'…
      btn('bag', 'Warenkorb prüfen', 'primary wide') +  // ↳ Ruft btn auf.
      btn('catalog', 'Alle Abteilungen', 'wide')  // ↳ Ruft btn auf.
    );  // ↳ Ende von guide
  }  // ↳ Ende von guide
  return (  // ↳ Liefert (
    steps(1) +  // ↳ Ruft steps auf.
    '<h2>Welches Regal zuerst?</h2>' +  // ↳ Ergänzt guide um '<h2>Welches Regal zuerst?</h2>' +
    info('Klicke in der Halle auf Ware oder springe direkt zum Produkt.') +  // ↳ Ruft info auf.
    picker(get('pea')) +  // ↳ Ruft picker auf.
    picker(get('compost')) +  // ↳ Ruft picker auf.
    btn('demo', icon('list') + ' Beide auf die Liste', 'primary wide', '', f.busy) +  // ↳ Ruft btn auf.
    info('Die Liste plant einen Weg durch die Gänge. Du entscheidest, wann Mila losgeht.') +  // ↳ Ruft info auf.
    btn('catalog', 'Alle ' + data.goods.length + ' Artikel durchsuchen', 'wide')  // ↳ Ruft btn auf.
  );  // ↳ Ende von guide
}  // ↳ Ende von guide
function picker(p) {  // ↳ Definiert die Funktion picker
  return btn(  // ↳ Liefert btn(
    'product',  // ↳ Ergänzt picker um 'product',
    `<span class="ico">${icon(p.tub || p.kind === 'Saatgut' ? 'leaf' : 'package')}</span><div class="info">${esc(p.name)}<small>Regal ${p.run + 1} · ${s.stock[p.i][0]} da</small></div><strong>${euro(p.price)}</strong>`,  // ↳ Ergänzt picker um `<span class="ico">${icon(p.tub ||…
    'picker',  // ↳ Ergänzt picker um 'picker',
    p.key,  // ↳ Ergänzt picker um p.key,
  );  // ↳ Ende von picker
}  // ↳ Ende von picker
function product() {  // ↳ Definiert die Funktion product
  const p = get(chosen),  // ↳ Setzt p auf get(chosen),
    [available, held, stock] = s.stock[p.i],  // ↳ Ergänzt product um [available, held, stock] =…
    q = JSON.parse(P.Info(chosen, amount));  // ↳ Setzt q auf JSON.parse(P.Info(chosen…
  const listed = s.list.some((l) => l.key === chosen);  // ↳ Setzt listed auf s.list.some((l) => l.key ===…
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
}  // ↳ Ende von product

function farm() {  // ↳ Definiert die Funktion farm
  if (s.order) return basket();  // ↳ Prüft die Bedingung (s.order) return basket();
  const readySeeds = data.goods.filter((g) => g.kind === 'Saatgut' && s.stock[g.i][2] > 0);  // ↳ Setzt readySeeds auf data.goods.filter((g) => g.kind…
  if (!readySeeds.some((g) => g.key === sowing))  // ↳ Prüft die Bedingung (!readySeeds.some((g) => g.key === sowing))
    sowing = readySeeds.find((g) => g.key === 'pea')?.key || readySeeds[0]?.key || '';  // ↳ Setzt sowing auf readySeeds.find((g) => g.key ===…
  let m = steps(4) + '<h2>Dein Hof</h2>';  // ↳ Setzt m auf steps(4) + '<h2>Dein Hof</h2>';
  if (s.slip) m += '<h3>Letzter Einkauf</h3>' + lines(s.slip);  // ↳ Prüft die Bedingung (s.slip) m += '<h3>Letzter Einkauf</h3>' +…
  if (s.cart >= 0 && s.checkout.lines.length)  // ↳ Prüft die Bedingung (s.cart >= 0 && s.checkout.lines.length)
    return (  // ↳ Liefert (
      m +  // ↳ Ergänzt farm um m +
      info('Deine unbezahlten Artikel bleiben am Markt. Schließe erst den Einkauf ab.') +  // ↳ Ruft info auf.
      btn('bag', 'Zum Warenkorb', 'primary wide')  // ↳ Ruft btn auf.
    );  // ↳ Ende von farm
  if (!s.bed)  // ↳ Prüft die Bedingung (!s.bed)
    m +=  // ↳ Aktualisiert m über += mit dem folgenden Ausdruck.
      feature(  // ↳ Ruft feature auf.
        'leaf',  // ↳ Ergänzt farm um 'leaf',
        'Erstes Beet · 2 × 2 m',  // ↳ Ergänzt farm um 'Erstes Beet · 2 × 2 m',
        'Am freien Platz neben dem Wohnhaus kannst du mit der Hacke ein Beet anlegen.',  // ↳ Ergänzt farm um 'Am freien Platz neben dem Wohnhaus…
      ) + btn('hoe', 'Boden lockern', 'primary wide', '', f.busy);  // ↳ Ergänzt farm um ) + btn('hoe', 'Boden lockern'…
  else if (!s.bed.crop) {  // ↳ Prüft die Bedingung (!s.bed.crop)
    m += feature('leaf', 'Die Erde ist vorbereitet', 'Wähle die Kultur und den Abstand für die Aussaat.');  // ↳ Aktualisiert m über += mit feature('leaf', 'Die Erde ist vorbereitet'…
    if (sowing) {  // ↳ Prüft die Bedingung (sowing)
      m +=  // ↳ Aktualisiert m über += mit dem folgenden Ausdruck.
        '<label class="stack">Saatgut<select id="crop">' +  // ↳ Ergänzt farm um '<label…
        readySeeds  // ↳ Ergänzt farm um readySeeds
          .map(  // ↳ Ruft .map auf.
            (g) =>  // ↳ Ergänzt farm um (g) =>
              `<option value="${g.key}" ${sowing === g.key ? 'selected' : ''}>${esc(g.name)} · ${s.stock[g.i][2]} Portion(en)</option>`,  // ↳ Ergänzt farm um `<option value="${g.key}" ${sowing…
          )  // ↳ Ende von farm
          .join('') +  // ↳ Ruft .join auf.
        '</select></label>' +  // ↳ Ergänzt farm um '</select></label>' +
        '<label class="stack">Pflanzabstand<select id="density">' +  // ↳ Ergänzt farm um '<label…
        ['Einzelpflanze', 'Weit', 'Standard', 'Eng']  // ↳ Ergänzt farm um ['Einzelpflanze', 'Weit'…
          .map(  // ↳ Ruft .map auf.
            (k, i) =>  // ↳ Ergänzt farm um (k, i) =>
              `<option value="${i - 2}" ${density === i - 2 ? 'selected' : ''}>${k} · ${i === 3 ? '2 Portionen' : '1 Portion'}</option>`,  // ↳ Ergänzt farm um `<option value="${i - 2}" ${density…
          )  // ↳ Ende von farm
          .join('') +  // ↳ Ruft .join auf.
        '</select></label>' +  // ↳ Ergänzt farm um '</select></label>' +
        btn('sow', esc(get(sowing).name) + ' aussäen', 'primary wide', '', f.busy);  // ↳ Ruft btn auf.
    } else m += info('Es ist kein Saatgut im Lager. Kaufe eine Portion im Markt.');  // ↳ Wechselt zum Alternativzweig.
  } else {  // ↳ Wechselt zum Alternativzweig.
    const b = s.bed;  // ↳ Setzt b auf s.bed;
    m +=  // ↳ Aktualisiert m über += mit dem folgenden Ausdruck.
      feature(  // ↳ Ruft feature auf.
        'check',  // ↳ Ergänzt farm um 'check',
        esc(get(b.crop)?.name || b.crop) + ' ausgesät',  // ↳ Ruft esc auf.
        'Der Samen liegt in der Erde. Wasser und Pflege beeinflussen die Entwicklung.',  // ↳ Ergänzt farm um 'Der Samen liegt in der Erde.…
      ) +  // ↳ Ende von farm
      row('Bodenfeuchte', num(b.moisture, 1) + ' %') +  // ↳ Ruft row auf.
      row('Kompost', b.feed ? 'eingearbeitet' : 'noch offen');  // ↳ Ruft row auf.
    if (!b.feed && s.stock[get('compost').i][2])  // ↳ Prüft die Bedingung (!b.feed && s.stock[get('compost').i][2])
      m += btn('feed', 'Kompost einarbeiten', 'wide', '', f.busy);  // ↳ Aktualisiert m über += mit btn('feed', 'Kompost einarbeiten', 'wide', ''…
    m +=  // ↳ Aktualisiert m über += mit dem folgenden Ausdruck.
      btn('water', 'Beet gießen', 'primary wide', '', f.busy) +  // ↳ Ruft btn auf.
      info(  // ↳ Ruft info auf.
        'Die Vorschau endet bei der ersten Beetpflege. Ernte und Verkauf kannst du in der Windows-Version fortsetzen.',  // ↳ Ergänzt farm um 'Die Vorschau endet bei der ersten…
      );  // ↳ Ende von farm
  }  // ↳ Ende von farm
  return (  // ↳ Liefert (
    m + btn('station', 'Wieder zum Markt', 'wide', '', f.busy) + btn('lookBed', 'Beet ansehen', 'plain')  // ↳ Ergänzt farm um m + btn('station', 'Wieder zum…
  );  // ↳ Ende von farm
}  // ↳ Ende von farm
function catalog() {  // ↳ Definiert die Funktion catalog
  const category = [...new Set(data.goods.map((g) => g.kind))];  // ↳ Setzt category auf [...new Set(data.goods.map((g) =>…
  return (  // ↳ Liefert (
    '<h2>Sortiment</h2><input id="query" type="search" aria-label="Artikel suchen" placeholder="Artikel oder Verwendung …" value="' +  // ↳ Ergänzt catalog um '<h2>Sortiment</h2><input…
    esc(query) +  // ↳ Ruft esc auf.
    '"><div class="row"><select class="flex" aria-label="Abteilung" id="filter"><option value="">Alle Abteilungen</option>' +  // ↳ Ergänzt catalog um '"><div class="row"><select…
    category.map((c) => `<option ${filter === c ? 'selected' : ''}>${c}</option>`).join('') +  // ↳ Ruft category.map auf.
    '</select><b id="found"></b></div><div class="items" id="catalogRows"></div>'  // ↳ Ergänzt catalog um '</select><b…
  );  // ↳ Ende von catalog
}  // ↳ Ende von catalog
const norm = (v) =>  // ↳ Setzt norm auf (v) =>
  v  // ↳ Ergänzt catalog um v
    .toLowerCase()  // ↳ Ruft .toLowerCase auf.
    .replaceAll('ß', 'ss')  // ↳ Ruft .replaceAll auf.
    .normalize('NFD')  // ↳ Ruft .normalize auf.
    .replace(/[\u0300-\u036f]/g, '')  // ↳ Ruft .replace auf.
    .replace(/([aou])e/g, '$1');  // ↳ Ruft .replace auf.
function results() {  // ↳ Definiert die Funktion results
  const words = norm(query).trim().split(/\s+/);  // ↳ Setzt words auf norm(query).trim().split(/\s+/);
  const all = data.goods.filter(  // ↳ Setzt all auf data.goods.filter(
    (g) =>  // ↳ Ergänzt results um (g) =>
      (!filter || filter === g.kind) &&  // ↳ Ergänzt results um (!filter || filter === g.kind) &&
      words.every((w) => norm(g.name + ' ' + g.kind + ' ' + g.use).includes(w)),  // ↳ Ruft words.every auf.
  );  // ↳ Ende von results
  $('#found').textContent = all.length;  // ↳ Ruft $ auf.
  $('#catalogRows').innerHTML = all.length  // ↳ Ruft $ auf.
    ? all.map(picker).join('')  // ↳ Ergänzt results um ? all.map(picker).join('')
    : info('Keine Treffer. Prüfe den Suchbegriff oder wähle alle Abteilungen.') +  // ↳ Ergänzt results um : info('Keine Treffer. Prüfe den…
      btn('clear', 'Filter löschen', 'wide');  // ↳ Ruft btn auf.
}  // ↳ Ende von results
function drawPanel(keep = false) {  // ↳ Definiert die Funktion drawPanel
  const el = $('#panelbody'),  // ↳ Setzt el auf $('#panelbody'),
    y = keep ? el.scrollTop : 0;  // ↳ Setzt y auf keep ? el.scrollTop : 0;
  const index = tab === 'product' ? 'catalog' : tab === 'carts' ? 'guide' : tab;  // ↳ Setzt index auf tab === 'product' ? 'catalog' :…
  $('#money').textContent = euro(s.money);  // ↳ Ruft $ auf.
  const ct = s.order ? s.order.total - s.order.delivered : total(s.checkout.lines);  // ↳ Setzt ct auf s.order ? s.order.total -…
  $('#count').hidden = !ct;  // ↳ Ruft $ auf.
  $('#count').textContent = ct;  // ↳ Ruft $ auf.
  $('#kicker').textContent = {  // ↳ Ruft $ auf.
    guide: 'Dein Rundgang',  // ↳ Legt den Eintrag guide fest.
    product: 'Am Regal',  // ↳ Legt den Eintrag product fest.
    catalog: 'Fachmarkt · ' + data.goods.length + ' Artikel',  // ↳ Legt den Eintrag catalog fest.
    farm: 'Garten & Lager',  // ↳ Legt den Eintrag farm fest.
    bag: s.order ? 'Bestellung' : 'Liste & Wagen',  // ↳ Legt den Eintrag bag fest.
    carts: 'Am Eingang',  // ↳ Legt den Eintrag carts fest.
  }[tab];  // ↳ Ergänzt drawPanel um }[tab];
  $$('#dock button').forEach((e) => {  // ↳ Ruft $$ auf.
    e.classList.toggle('active', e.dataset.a === index);  // ↳ Ruft e.classList.toggle auf.
    e.setAttribute('aria-pressed', String(e.dataset.a === index));  // ↳ Ruft e.setAttribute auf.
  });  // ↳ Ende von drawPanel
  el.innerHTML = { catalog, guide, product, bag: basket, farm, carts: guide }[tab]();  // ↳ Setzt el.innerHTML auf { catalog, guide, product, bag:…
  if (tab === 'catalog') results();  // ↳ Prüft die Bedingung (tab === 'catalog') results();
  if (tab === 'product') {  // ↳ Prüft die Bedingung (tab === 'product')
    $('[data-a="less"]').setAttribute('aria-label', 'Eine Einheit weniger');  // ↳ Ruft $ auf.
    $('[data-a="more"]').setAttribute('aria-label', 'Eine Einheit mehr');  // ↳ Ruft $ auf.
  }  // ↳ Ende von drawPanel
  el.scrollTop = y;  // ↳ Setzt el.scrollTop auf y;
  view.update(  // ↳ Ruft view.update auf.
    s,  // ↳ Ergänzt drawPanel um s,
    tab === 'product' ? chosen : '',  // ↳ Ergänzt drawPanel um tab === 'product' ? chosen : '',
    f.busy ? s.road : tab === 'bag' ? s.plan?.path || [] : [],  // ↳ Ergänzt drawPanel um f.busy ? s.road : tab === 'bag' ?…
  );  // ↳ Ende von drawPanel
  pins();  // ↳ Ruft pins auf.
}  // ↳ Ende von drawPanel
let anchors = [];  // ↳ Setzt anchors auf [];
function pins() {  // ↳ Definiert die Funktion pins
  anchors = [];  // ↳ Setzt anchors auf [];
  let html = '';  // ↳ Setzt html auf '';
  function pin(a, label, x, y, z, ico, k = '', focus = false, max = 45) {  // ↳ Definiert die Funktion pin
    anchors.push({ x, y, z, max, focus });  // ↳ Ruft anchors.push auf.
    html += btn(a, icon(ico) + esc(label), 'pin' + (focus ? ' focus' : ''), k);  // ↳ Aktualisiert html über += mit btn(a, icon(ico) + esc(label), 'pin' + (focus ?…
  }  // ↳ Ende von pin
  if (tab === 'product') {  // ↳ Prüft die Bedingung (tab === 'product')
    const p = get(chosen);  // ↳ Setzt p auf get(chosen);
    pin(  // ↳ Ruft pin auf.
      'product',  // ↳ Ergänzt pin um 'product',
      p.name + ' · ' + euro(p.price),  // ↳ Ergänzt pin um p.name + ' · ' + euro(p.price),
      p.x + 0.5,  // ↳ Ergänzt pin um p.x + 0.5,
      1.98,  // ↳ Ergänzt pin um 1.98,
      p.z + 0.5,  // ↳ Ergänzt pin um p.z + 0.5,
      p.tub ? 'leaf' : 'package',  // ↳ Ergänzt pin um p.tub ? 'leaf' : 'package',
      p.key,  // ↳ Ergänzt pin um p.key,
      true,  // ↳ Ergänzt pin um true,
    );  // ↳ Ende von pin
  }  // ↳ Ende von pin
  if (tab === 'farm' || s.bed)  // ↳ Prüft die Bedingung (tab === 'farm' || s.bed)
    pin('farm', s.bed?.crop ? 'Dein Beet' : 'Beetplatz', 1, 0.75, 1, 'leaf', '', tab === 'farm');  // ↳ Ruft pin auf.
  pin('farm', 'Hoflager', data.home[0] + 0.5, 2, data.home[1] + 0.5, 'home');  // ↳ Ruft pin auf.
  pin('carts', 'Wagen', 44.5, 1.66, -0.5, 'cart', '', tab === 'carts' || (tab === 'guide' && s.cart < 0));  // ↳ Ruft pin auf.
  pin('bag', 'Kasse', 45.5, 1.85, 5, 'receipt', '', s.till);  // ↳ Ruft pin auf.
  pin('dock', s.order ? 'Zur Abholung' : 'Ausgabe', 43.2, 2.1, 9.5, 'package', '', !!s.order);  // ↳ Ruft pin auf.
  const all = new Set();  // ↳ Setzt all auf new Set();
  for (const k of ['pea', 'compost', ...data.goods.map((g) => g.key)]) {  // ↳ Steuert die Schleife mit const k of ['pea', 'compost'…
    const p = get(k);  // ↳ Setzt p auf get(k);
    if (all.has(p.run)) continue;  // ↳ Prüft die Bedingung (all.has(p.run)) continue;
    all.add(p.run);  // ↳ Ruft all.add auf.
    if (tab === 'product' && get(chosen).run === p.run) continue;  // ↳ Prüft die Bedingung (tab === 'product' && get(chosen).run ===…
    const demo = tab === 'guide' && ['pea', 'compost'].includes(k);  // ↳ Setzt demo auf tab === 'guide' && ['pea'…
    pin(  // ↳ Ruft pin auf.
      'product',  // ↳ Ergänzt pin um 'product',
      demo ? p.name : (p.run + 1).toString().padStart(2, '0') + ' · ' + p.kind,  // ↳ Ergänzt pin um demo ? p.name : (p.run +…
      demo ? p.x + 0.5 : p.x + 2.2,  // ↳ Ergänzt pin um demo ? p.x + 0.5 : p.x + 2.2,
      2.04,  // ↳ Ergänzt pin um 2.04,
      p.z + 0.43,  // ↳ Ergänzt pin um p.z + 0.43,
      p.tub || p.kind === 'Saatgut' ? 'leaf' : 'package',  // ↳ Ergänzt pin um p.tub || p.kind === 'Saatgut' ?…
      k,  // ↳ Ergänzt pin um k,
      demo && s.cart >= 0,  // ↳ Ergänzt pin um demo && s.cart >= 0,
      32,  // ↳ Ergänzt pin um 32,
    );  // ↳ Ende von pin
  }  // ↳ Ende von pin
  $('#pins').innerHTML = html;  // ↳ Ruft $ auf.
  anchors.forEach((v, i) => (v.el = $('#pins').children[i]));  // ↳ Ruft anchors.forEach auf.
  anchors.sort((a, b) => Number(b.focus) - Number(a.focus));  // ↳ Ruft anchors.sort auf.
}  // ↳ Ende von pin
function positionPins() {  // ↳ Definiert die Funktion positionPins
  const [x, z, r, roof] = view.position();  // ↳ Ergänzt positionPins um const [x, z, r, roof] =…
  const rects = [],  // ↳ Setzt rects auf [],
    right = $('#panel').getBoundingClientRect();  // ↳ Setzt right auf $('#panel').getBoundingClientRect(…
  const mobile = right.left < 30;  // ↳ Setzt mobile auf right.left < 30;
  for (const p of anchors) {  // ↳ Steuert die Schleife mit const p of anchors)
    if (roof || r > p.max || Math.hypot(p.x - x, p.z - z) > r * 0.8) {  // ↳ Prüft die Bedingung (roof || r > p.max || Math.hypot(p.x - x, p.z -…
      p.el.hidden = true;  // ↳ Setzt p.el.hidden auf true;
      continue;  // ↳ Springt zum nächsten Durchlauf.
    }  // ↳ Ende von positionPins
    const [u, v, out] = view.project(p.x, p.y, p.z);  // ↳ Ergänzt positionPins um const [u, v, out] =…
    const maxY = (mobile ? right.top : innerHeight - 85) - $('header').offsetHeight;  // ↳ Setzt maxY auf (mobile ? right.top : innerHeight…
    const w = p.focus ? 158 : 116,  // ↳ Setzt w auf p.focus ? 158 : 116,
      free = mobile ? innerWidth : right.left;  // ↳ Setzt free auf mobile ? innerWidth : right.left;
    p.el.hidden =  // ↳ Setzt p.el.hidden auf den folgenden Ausdruck
      out ||  // ↳ Ergänzt positionPins um out ||
      u < w / 2 ||  // ↳ Ergänzt positionPins um u < w / 2 ||
      u > free - w / 2 ||  // ↳ Ergänzt positionPins um u > free - w / 2 ||
      v < 42 ||  // ↳ Ergänzt positionPins um v < 42 ||
      v > maxY ||  // ↳ Ergänzt positionPins um v > maxY ||
      (!p.focus && rects.some(([a, b]) => Math.abs(a - u) < 132 && Math.abs(b - v) < 43));  // ↳ Ergänzt positionPins um (!p.focus && rects.some(([a, b]) =>…
    if (!p.el.hidden) {  // ↳ Prüft die Bedingung (!p.el.hidden)
      rects.push([u, v]);  // ↳ Ruft rects.push auf.
      p.el.style.left = u + 'px';  // ↳ Setzt p.el.style.left auf u + 'px';
      p.el.style.top = v + 'px';  // ↳ Setzt p.el.style.top auf v + 'px';
    }  // ↳ Ende von positionPins
  }  // ↳ Ende von positionPins
  $('#district').textContent = roof  // ↳ Ruft $ auf.
    ? 'Haupteingang'  // ↳ Ergänzt positionPins um ? 'Haupteingang'
    : x > 38  // ↳ Ergänzt positionPins um : x > 38
      ? z < -12  // ↳ Ergänzt positionPins um ? z < -12
        ? 'Gartencenter'  // ↳ Ergänzt positionPins um ? 'Gartencenter'
        : z > 7  // ↳ Ergänzt positionPins um : z > 7
          ? 'Warenausgabe'  // ↳ Ergänzt positionPins um ? 'Warenausgabe'
          : 'Gartenforum'  // ↳ Ergänzt positionPins um : 'Gartenforum'
      : x < 9  // ↳ Ergänzt positionPins um : x < 9
        ? 'Dein Hof'  // ↳ Ergänzt positionPins um ? 'Dein Hof'
        : 'Dorfweg';  // ↳ Ergänzt positionPins um : 'Dorfweg';
}  // ↳ Ende von positionPins
function dispatch(a, k) {  // ↳ Definiert die Funktion dispatch
  if (a === 'help') {  // ↳ Prüft die Bedingung (a === 'help')
    showHelp();  // ↳ Ruft showHelp auf.
    return;  // ↳ Beendet den Aufruf.
  }  // ↳ Ende von dispatch
  if (!ready) return;  // ↳ Prüft die Bedingung (!ready) return;
  switch (a) {  // ↳ Ergänzt dispatch um switch (a) {
    case 'size':  // ↳ Ergänzt dispatch um case 'size':
      cartChoice = +k;  // ↳ Setzt cartChoice auf +k;
      drawPanel(true);  // ↳ Ruft drawPanel auf.
      break;  // ↳ Beendet die Schleife oder Fallunterscheidung.
    case 'cart':  // ↳ Ergänzt dispatch um case 'cart':
      act('cart', '', cartChoice);  // ↳ Ruft act auf.
      break;  // ↳ Beendet die Schleife oder Fallunterscheidung.
    case 'carts':  // ↳ Ergänzt dispatch um case 'carts':
      go('carts');  // ↳ Ruft go auf.
      view.focus(45.2, -0.4, 6.6);  // ↳ Ruft view.focus auf.
      break;  // ↳ Beendet die Schleife oder Fallunterscheidung.
    case 'guide':  // ↳ Ergänzt dispatch um case 'guide':
      go(a);  // ↳ Ruft go auf.
      if (!f.busy) {  // ↳ Prüft die Bedingung (!f.busy)
        if (s.order) view.focus(43, 9, 7);  // ↳ Prüft die Bedingung (s.order) view.focus(43, 9, 7);
        else if (s.cart < 0 && s.slip) view.focus(-2, -2, 14);  // ↳ Prüft die Bedingung (s.cart < 0 && s.slip) view.focus(-2, -2, 14);
        else view.focus(48.5, -1.7, 12);  // ↳ Verarbeitet den übrigen Fall.
      }  // ↳ Ende von dispatch
      break;  // ↳ Beendet die Schleife oder Fallunterscheidung.
    case 'catalog':  // ↳ Ergänzt dispatch um case 'catalog':
      go(a);  // ↳ Ruft go auf.
      break;  // ↳ Beendet die Schleife oder Fallunterscheidung.
    case 'clear':  // ↳ Ergänzt dispatch um case 'clear':
      filter = query = '';  // ↳ Setzt filter auf query = '';
      go('catalog');  // ↳ Ruft go auf.
      break;  // ↳ Beendet die Schleife oder Fallunterscheidung.
    case 'bag':  // ↳ Ergänzt dispatch um case 'bag':
      go(a);  // ↳ Ruft go auf.
      if (!f.busy) {  // ↳ Prüft die Bedingung (!f.busy)
        if (s.order) view.focus(43.2, 9, 7.8);  // ↳ Prüft die Bedingung (s.order) view.focus(43.2, 9, 7.8);
        else if (s.till) view.focus(46, 4, 7.2);  // ↳ Prüft die Bedingung (s.till) view.focus(46, 4, 7.2);
        else if (s.plan) view.focus(51.7, -3, 25);  // ↳ Prüft die Bedingung (s.plan) view.focus(51.7, -3, 25);
      }  // ↳ Ende von dispatch
      break;  // ↳ Beendet die Schleife oder Fallunterscheidung.
    case 'farm':  // ↳ Ergänzt dispatch um case 'farm':
      go(a);  // ↳ Ruft go auf.
      view.focus(-2, -2, 14);  // ↳ Ruft view.focus auf.
      break;  // ↳ Beendet die Schleife oder Fallunterscheidung.
    case 'lookBed':  // ↳ Ergänzt dispatch um case 'lookBed':
      view.focus(1, 1, 6.5);  // ↳ Ruft view.focus auf.
      break;  // ↳ Beendet die Schleife oder Fallunterscheidung.
    case 'dock':  // ↳ Ergänzt dispatch um case 'dock':
      go('bag');  // ↳ Ruft go auf.
      view.focus(43.5, 9.3, 7.8);  // ↳ Ruft view.focus auf.
      break;  // ↳ Beendet die Schleife oder Fallunterscheidung.
    case 'product':  // ↳ Ergänzt dispatch um case 'product':
      choose(k);  // ↳ Ruft choose auf.
      break;  // ↳ Beendet die Schleife oder Fallunterscheidung.
    case 'list':  // ↳ Ergänzt dispatch um case 'list':
      act('list', chosen, amount);  // ↳ Ruft act auf.
      break;  // ↳ Beendet die Schleife oder Fallunterscheidung.
    case 'unlist':  // ↳ Ergänzt dispatch um case 'unlist':
      act('list', k, 0);  // ↳ Ruft act auf.
      break;  // ↳ Beendet die Schleife oder Fallunterscheidung.
    case 'putback':  // ↳ Ergänzt dispatch um case 'putback':
      act('back', k, 1);  // ↳ Ruft act auf.
      break;  // ↳ Beendet die Schleife oder Fallunterscheidung.
    case 'take':  // ↳ Ergänzt dispatch um case 'take':
    case 'back':  // ↳ Ergänzt dispatch um case 'back':
      act(a, chosen, amount);  // ↳ Ruft act auf.
      break;  // ↳ Beendet die Schleife oder Fallunterscheidung.
    case 'demo': {  // ↳ Ergänzt dispatch um case 'demo': {
      if (f.busy) return;  // ↳ Prüft die Bedingung (f.busy) return;
      for (let id of ['pea', 'compost']) {  // ↳ Steuert die Schleife mit let id of ['pea', 'compost'])
        if (!s.list.some((p) => p.key === id)) {  // ↳ Prüft die Bedingung (!s.list.some((p) => p.key === id))
          let res = JSON.parse(P.Do('list', id, 1, 0));  // ↳ Setzt res auf JSON.parse(P.Do('list', id, 1…
          if (!res.ok) {  // ↳ Prüft die Bedingung (!res.ok)
            feedback(res.message, false);  // ↳ Ruft feedback auf.
            break;  // ↳ Beendet die Schleife oder Fallunterscheidung.
          }  // ↳ Ende von dispatch
        }  // ↳ Ende von dispatch
      }  // ↳ Ende von dispatch
      pull();  // ↳ Ruft pull auf.
      save();  // ↳ Ruft save auf.
      view.focus(51.5, -2, 22);  // ↳ Ruft view.focus auf.
      go('bag');  // ↳ Ruft go auf.
      break;  // ↳ Beendet die Schleife oder Fallunterscheidung.
    }  // ↳ Ende von dispatch
    case 'less':  // ↳ Ergänzt dispatch um case 'less':
    case 'more':  // ↳ Ergänzt dispatch um case 'more':
      amount = Math.min(get(chosen).shelf, Math.max(1, amount + (a === 'less' ? -1 : 1)));  // ↳ Setzt amount auf Math.min(get(chosen).shelf…
      drawPanel(true);  // ↳ Ruft drawPanel auf.
      break;  // ↳ Beendet die Schleife oder Fallunterscheidung.
    case 'sow':  // ↳ Ergänzt dispatch um case 'sow':
      act('sow', sowing, density);  // ↳ Ruft act auf.
      break;  // ↳ Beendet die Schleife oder Fallunterscheidung.
    case 'map':  // ↳ Ergänzt dispatch um case 'map':
      view.focus(51, -11, 48);  // ↳ Ruft view.focus auf.
      break;  // ↳ Beendet die Schleife oder Fallunterscheidung.
    case 'closer':  // ↳ Ergänzt dispatch um case 'closer':
      view.zoom(0.77);  // ↳ Ruft view.zoom auf.
      break;  // ↳ Beendet die Schleife oder Fallunterscheidung.
    case 'farther':  // ↳ Ergänzt dispatch um case 'farther':
      view.zoom(1.3);  // ↳ Ruft view.zoom auf.
      break;  // ↳ Beendet die Schleife oder Fallunterscheidung.
    case 'rotate':  // ↳ Ergänzt dispatch um case 'rotate':
      view.rotate();  // ↳ Ruft view.rotate auf.
      break;  // ↳ Beendet die Schleife oder Fallunterscheidung.
    case 'follow':  // ↳ Ergänzt dispatch um case 'follow':
      view.focus(f.x, f.z, 7.9, true);  // ↳ Ruft view.focus auf.
      break;  // ↳ Beendet die Schleife oder Fallunterscheidung.
    case 'entrance':  // ↳ Ergänzt dispatch um case 'entrance':
      view.focus(44, 0, 18, false, true);  // ↳ Ruft view.focus auf.
      break;  // ↳ Beendet die Schleife oder Fallunterscheidung.
    default:  // ↳ Legt den Eintrag default fest.
      act(a);  // ↳ Ruft act auf.
      break;  // ↳ Beendet die Schleife oder Fallunterscheidung.
  }  // ↳ Ende von dispatch
}  // ↳ Ende von dispatch
function showHelp() {  // ↳ Definiert die Funktion showHelp
  $('#saves').textContent = canSave  // ↳ Ruft $ auf.
    ? 'Fortschritt wird nur in diesem Browser für die Vorschau gespeichert. Beim Neustart des Besuchs wird dieser Fortschritt zurückgesetzt.'  // ↳ Ergänzt showHelp um ? 'Fortschritt wird nur in diesem…
    : 'In diesem Browser bleibt der Fortschritt nur bis zum Schließen der Seite erhalten.';  // ↳ Ergänzt showHelp um : 'In diesem Browser bleibt der…
  $('#reset').textContent = 'Besuch neu starten';  // ↳ Ruft $ auf.
  $('#reset').disabled = !ready;  // ↳ Ruft $ auf.
  $('#dialog').showModal();  // ↳ Ruft $ auf.
}  // ↳ Ende von showHelp
document.addEventListener('click', (e) => {  // ↳ Ruft document.addEventListener auf.
  let b = e.target.closest('button[data-a]');  // ↳ Setzt b auf e.target.closest('button[data-a]')…
  if (b && !b.disabled) dispatch(b.dataset.a, b.dataset.key || '');  // ↳ Prüft die Bedingung (b && !b.disabled) dispatch(b.dataset.a…
});  // ↳ Ende von showHelp
document.addEventListener('input', (e) => {  // ↳ Ruft document.addEventListener auf.
  if (e.target.id === 'query') {  // ↳ Prüft die Bedingung (e.target.id === 'query')
    query = e.target.value;  // ↳ Setzt query auf e.target.value;
    results();  // ↳ Ruft results auf.
  }  // ↳ Ende von showHelp
});  // ↳ Ende von showHelp
document.addEventListener('change', (e) => {  // ↳ Ruft document.addEventListener auf.
  const el = e.target;  // ↳ Setzt el auf e.target;
  if (el.id === 'filter') {  // ↳ Prüft die Bedingung (el.id === 'filter')
    filter = el.value;  // ↳ Setzt filter auf el.value;
    results();  // ↳ Ruft results auf.
  }  // ↳ Ende von showHelp
  if (el.id === 'amount') {  // ↳ Prüft die Bedingung (el.id === 'amount')
    const n = el.valueAsNumber;  // ↳ Setzt n auf el.valueAsNumber;
    if (!Number.isInteger(n) || n < 1 || n > get(chosen).shelf) {  // ↳ Prüft die Bedingung (!Number.isInteger(n) || n < 1 || n >…
      el.value = amount;  // ↳ Setzt el.value auf amount;
      feedback('Gib eine ganze Menge von 1 bis ' + get(chosen).shelf + ' ein.', false);  // ↳ Ruft feedback auf.
      return;  // ↳ Beendet den Aufruf.
    }  // ↳ Ende von showHelp
    amount = n;  // ↳ Setzt amount auf n;
    drawPanel(true);  // ↳ Ruft drawPanel auf.
  }  // ↳ Ende von showHelp
  if (el.id === 'density') density = +el.value;  // ↳ Prüft die Bedingung (el.id === 'density') density = +el.value;
  if (el.id === 'crop') sowing = el.value;  // ↳ Prüft die Bedingung (el.id === 'crop') sowing = el.value;
});  // ↳ Ende von showHelp
$('#minimize').onclick = () => collapse(!$('#panel').classList.contains('folded'));  // ↳ Ruft $ auf.
$('#refresh').onclick = () => location.reload();  // ↳ Ruft $ auf.
$('#speed').onclick = () => {  // ↳ Ruft $ auf.
  speed = speed === 2 ? 5 : speed === 5 ? 1 : 2;  // ↳ Setzt speed auf speed === 2 ? 5 : speed === 5 ? 1…
  $('#speed').textContent = speed + '×';  // ↳ Ruft $ auf.
};  // ↳ Ende von showHelp
$('#stop').onclick = () => act('stop');  // ↳ Ruft $ auf.
$('#pause').onclick = () => {  // ↳ Ruft $ auf.
  paused = !paused;  // ↳ Setzt paused auf !paused;
  save();  // ↳ Ruft save auf.
};  // ↳ Ende von showHelp
$('#sound').innerHTML = icon('mute');  // ↳ Ruft $ auf.
$('#sound').onclick = () => {  // ↳ Ruft $ auf.
  sound = !sound;  // ↳ Setzt sound auf !sound;
  $('#sound').innerHTML = icon(sound ? 'sound' : 'mute');  // ↳ Ruft $ auf.
  $('#sound').title = 'Akustische Hinweise ' + (sound ? 'ausschalten' : 'einschalten');  // ↳ Ruft $ auf.
  $('#sound').setAttribute('aria-label', $('#sound').title);  // ↳ Ruft $ auf.
  $('#sound').setAttribute('aria-pressed', String(sound));  // ↳ Ruft $ auf.
  signal();  // ↳ Ruft signal auf.
};  // ↳ Ende von showHelp
$('#reset').onclick = () => {  // ↳ Ruft $ auf.
  if ($('#reset').textContent !== 'Wirklich neu starten?') {  // ↳ Prüft die Bedingung ($('#reset').textContent !== 'Wirklich neu…
    $('#reset').textContent = 'Wirklich neu starten?';  // ↳ Ruft $ auf.
    return;  // ↳ Beendet den Aufruf.
  }  // ↳ Ende von showHelp
  $('#dialog').close();  // ↳ Ruft $ auf.
  act('reset');  // ↳ Ruft act auf.
};  // ↳ Ende von showHelp
$('#continue').onclick = () => $('#dialog').close();  // ↳ Ruft $ auf.
document.addEventListener('keydown', (e) => {  // ↳ Ruft document.addEventListener auf.
  if (!ready || $('#dialog').open || /INPUT|SELECT|BUTTON/.test(e.target.tagName)) return;  // ↳ Prüft die Bedingung (!ready || $('#dialog').open ||…
  if (e.key === 'Escape') {  // ↳ Prüft die Bedingung (e.key === 'Escape')
    if (tab === 'product') go(tabBefore);  // ↳ Prüft die Bedingung (tab === 'product') go(tabBefore);
    else collapse(!$('#panel').classList.contains('folded'));  // ↳ Verarbeitet den übrigen Fall.
  }  // ↳ Ende von showHelp
  if (e.key === ' ' && f.busy) {  // ↳ Prüft die Bedingung (e.key === ' ' && f.busy)
    e.preventDefault();  // ↳ Ruft e.preventDefault auf.
    paused = !paused;  // ↳ Setzt paused auf !paused;
  }  // ↳ Ende von showHelp
  if (e.key === '+') view.zoom(0.8);  // ↳ Prüft die Bedingung (e.key === '+') view.zoom(0.8);
  if (e.key === '-') view.zoom(1.2);  // ↳ Prüft die Bedingung (e.key === '-') view.zoom(1.2);
});  // ↳ Ende von showHelp
window.addEventListener('pagehide', save);  // ↳ Ruft window.addEventListener auf.
document.addEventListener('visibilitychange', () => {  // ↳ Ruft document.addEventListener auf.
  if (document.hidden) save();  // ↳ Prüft die Bedingung (document.hidden) save();
});  // ↳ Ende von showHelp
const jobNames = {  // ↳ Setzt jobNames auf {
  take_pack: 'Ware einpacken',  // ↳ Legt den Eintrag take_pack fest.
  give_back: 'Zurückstellen',  // ↳ Legt den Eintrag give_back fest.
  walk: 'Auf dem Weg',  // ↳ Legt den Eintrag walk fest.
  collect_goods: 'Ware abholen',  // ↳ Legt den Eintrag collect_goods fest.
  receive_goods: 'Einlagern',  // ↳ Legt den Eintrag receive_goods fest.
  hoe: 'Boden lockern',  // ↳ Legt den Eintrag hoe fest.
  sow: 'Aussäen',  // ↳ Legt den Eintrag sow fest.
  feed: 'Kompost einarbeiten',  // ↳ Legt den Eintrag feed fest.
  water: 'Beet gießen',  // ↳ Legt den Eintrag water fest.
};  // ↳ Ende von showHelp
let last = 0,  // ↳ Setzt last auf 0,
  labels = 0,  // ↳ Setzt labels auf 0,
  hudTime = -1;  // ↳ Setzt hudTime auf -1;
function frame(now) {  // ↳ Definiert die Funktion frame
  const dt = Math.max(0.001, Math.min(0.075, (now - (last || now - 16)) * 0.001));  // ↳ Setzt dt auf Math.max(0.001, Math.min(0.075…
  last = now;  // ↳ Setzt last auf now;
  if (!$('#dialog').open && !document.hidden && f.busy && !paused) {  // ↳ Prüft die Bedingung (!$('#dialog').open && !document.hidden &&…
    let before = f;  // ↳ Setzt before auf f;
    f = JSON.parse(P.Tick(dt * speed));  // ↳ Setzt f auf JSON.parse(P.Tick(dt * speed));
    if (!f.busy || before.rev !== f.rev || before.n !== f.n || before.load !== f.load) {  // ↳ Prüft die Bedingung (!f.busy || before.rev !== f.rev || before.n…
      s = JSON.parse(P.State());  // ↳ Setzt s auf JSON.parse(P.State());
      if (!f.busy) {  // ↳ Prüft die Bedingung (!f.busy)
        if (['ship', 'pickup'].includes(lastWork) && !s.order) {  // ↳ Prüft die Bedingung (['ship', 'pickup'].includes(lastWork) &&…
          tab = 'farm';  // ↳ Setzt tab auf 'farm';
          view.focus(-2, -2, 14);  // ↳ Ruft view.focus auf.
        }  // ↳ Ende von frame
        if (lastWork === 'station') tab = 'carts';  // ↳ Prüft die Bedingung (lastWork === 'station') tab = 'carts';
        if (lastWork === 'take' || lastWork === 'back') tab = 'guide';  // ↳ Prüft die Bedingung (lastWork === 'take' || lastWork === 'back')…
        if (lastWork === 'route' || lastWork === 'till') tab = 'bag';  // ↳ Prüft die Bedingung (lastWork === 'route' || lastWork === 'till')…
        if (lastWork === 'hoe' || lastWork === 'sow' || lastWork === 'feed' || lastWork === 'water')  // ↳ Prüft die Bedingung (lastWork === 'hoe' || lastWork === 'sow' ||…
          view.focus(1, 1, 6.6);  // ↳ Ruft view.focus auf.
        if (  // ↳ Prüft die Bedingung (
          ['take', 'back', 'pickup', 'ship', 'sow', 'hoe', 'water', 'feed'].includes(lastWork) &&  // ↳ Ergänzt frame um ['take', 'back', 'pickup', 'ship'…
          s.message  // ↳ Ergänzt frame um s.message
        )  // ↳ Ende von frame
          feedback(s.message);  // ↳ Ruft feedback auf.
        if (lastWork === 'route' || lastWork === 'till')  // ↳ Prüft die Bedingung (lastWork === 'route' || lastWork === 'till')
          feedback('Kasse erreicht. Prüfe den Betrag vor der Zahlung.');  // ↳ Ruft feedback auf.
        if (s.order && s.order.carrier < 0 && lastWork === 'pickup')  // ↳ Prüft die Bedingung (s.order && s.order.carrier < 0 && lastWork ===…
          feedback('Ein Teil der Ware wartet noch an der Ausgabe.');  // ↳ Ruft feedback auf.
        lastWork = '';  // ↳ Setzt lastWork auf '';
        save();  // ↳ Ruft save auf.
        signal();  // ↳ Ruft signal auf.
        drawPanel();  // ↳ Ruft drawPanel auf.
      } else if (before.n !== f.n || before.load !== f.load) {  // ↳ Wechselt zum Alternativzweig.
        view.update(s, '', s.road);  // ↳ Ruft view.update auf.
        if (now - lastSave > 2500) save();  // ↳ Prüft die Bedingung (now - lastSave > 2500) save();
      }  // ↳ Ende von frame
    }  // ↳ Ende von frame
  }  // ↳ Ende von frame
  $('#work').hidden = !f.busy;  // ↳ Ruft $ auf.
  if (f.busy) {  // ↳ Prüft die Bedingung (f.busy)
    $('#stop').hidden = !!s.order?.courier;  // ↳ Ruft $ auf.
    $('#job').textContent = paused  // ↳ Ruft $ auf.
      ? 'Pausiert'  // ↳ Ergänzt frame um ? 'Pausiert'
      : s.order?.courier  // ↳ Ergänzt frame um : s.order?.courier
        ? 'Mira liefert'  // ↳ Ergänzt frame um ? 'Mira liefert'
        : f.load  // ↳ Ergänzt frame um : f.load
          ? 'Mit Ware unterwegs'  // ↳ Ergänzt frame um ? 'Mit Ware unterwegs'
          : jobNames[f.task] || 'Unterwegs';  // ↳ Ergänzt frame um : jobNames[f.task] || 'Unterwegs';
    $('#workHint').textContent =  // ↳ Ruft $ auf.
      f.item && get(f.item)  // ↳ Ergänzt frame um f.item && get(f.item)
        ? get(f.item).name + ' · ' + f.n + ' Auftragsschritte'  // ↳ Ergänzt frame um ? get(f.item).name + ' · ' + f.n +…
        : s.order  // ↳ Ergänzt frame um : s.order
          ? s.order.onBoard + ' unterwegs · ' + s.order.delivered + ' im Lager'  // ↳ Ergänzt frame um ? s.order.onBoard + ' unterwegs · '…
          : '';  // ↳ Ergänzt frame um : '';
    $('#pause').textContent = paused ? '▶' : 'Ⅱ';  // ↳ Ruft $ auf.
    $('#pause').setAttribute('aria-label', paused ? 'Fortsetzen' : 'Pause');  // ↳ Ruft $ auf.
  }  // ↳ Ende von frame
  if (f.t !== hudTime) {  // ↳ Prüft die Bedingung (f.t !== hudTime)
    hudTime = f.t;  // ↳ Setzt hudTime auf f.t;
    $('#time').textContent =  // ↳ Ruft $ auf.
      String(Math.floor(f.t / 60)).padStart(2, '0') + ':' + String(f.t % 60).padStart(2, '0');  // ↳ Ruft String auf.
  }  // ↳ Ende von frame
  view.draw(f, dt);  // ↳ Ruft view.draw auf.
  if (now - labels > 42) {  // ↳ Prüft die Bedingung (now - labels > 42)
    positionPins();  // ↳ Ruft positionPins auf.
    labels = now;  // ↳ Setzt labels auf now;
  }  // ↳ Ende von frame
  requestAnimationFrame(frame);  // ↳ Ruft requestAnimationFrame auf.
}  // ↳ Ende von frame
function fail(err) {  // ↳ Definiert die Funktion fail
  console.error(err);  // ↳ Ruft console.error auf.
  ready = false;  // ↳ Setzt ready auf false;
  $('#intro').hidden = false;  // ↳ Ruft $ auf.
  $('#phase').textContent =  // ↳ Ruft $ auf.
    'Die Vorschau konnte nicht vollständig geladen werden. Prüfe die Verbindung und lade erneut. ' +  // ↳ Ergänzt fail um 'Die Vorschau konnte nicht…
    String(err?.message || err).slice(0, 120);  // ↳ Ruft String auf.
  $('#refresh').hidden = false;  // ↳ Ruft $ auf.
  $('#loading').hidden = true;  // ↳ Ruft $ auf.
}  // ↳ Ende von fail
async function boot() {  // ↳ Definiert die Funktion boot
  globalThis.bloomNfkc = (value) => value.normalize('NFKC');  // ↳ Setzt globalThis.bloomNfkc auf (value) =>…
  const { dotnet } = await import('./_framework/dotnet.js');  // ↳ Ergänzt boot um const { dotnet } = await…
  const runtime = await dotnet  // ↳ Setzt runtime auf await dotnet
    .withDiagnosticTracing(false)  // ↳ Ruft .withDiagnosticTracing auf.
    .withModuleConfig({  // ↳ Ruft .withModuleConfig auf.
      onDownloadResourceProgress: (done, total) => {  // ↳ Legt den Eintrag onDownloadResourceProgress fest.
        $('#phase').textContent = 'Spielkern laden · ' + done + ' von ' + total + ' Dateien';  // ↳ Ruft $ auf.
        $('#loading').max = total;  // ↳ Ruft $ auf.
        $('#loading').value = done;  // ↳ Ruft $ auf.
      },  // ↳ Ende von boot
    })  // ↳ Ende von boot
    .create();  // ↳ Ruft .create auf.
  $('#phase').textContent = 'Mila geht zur Wagenstation …';  // ↳ Ruft $ auf.
  $('#loading').removeAttribute('value');  // ↳ Ruft $ auf.
  await new Promise((resolve) => requestAnimationFrame(resolve));  // ↳ Ergänzt boot um await new Promise((resolve) =>…
  ({ Preview: P } = await runtime.getAssemblyExports('Live'));  // ↳ Ergänzt boot um ({ Preview: P } = await…
  data = JSON.parse(P.Load());  // ↳ Setzt data auf JSON.parse(P.Load());
  if (data.error) throw Error(data.error);  // ↳ Prüft die Bedingung (data.error) throw Error(data.error);
  data.goods.forEach((g, i) => (g.i = i));  // ↳ Ruft data.goods.forEach auf.
  items = new Map(data.goods.map((g) => [g.key, g]));  // ↳ Setzt items auf new Map(data.goods.map((g) =>…
  try {  // ↳ Beginnt einen Abschnitt mit Fehlerbehandlung.
    const b = localStorage.getItem(storage);  // ↳ Setzt b auf localStorage.getItem(storage);
    if (b) {  // ↳ Prüft die Bedingung (b)
      restored = P.Resume(b);  // ↳ Setzt restored auf P.Resume(b);
      if (!restored) canSave = false;  // ↳ Prüft die Bedingung (!restored) canSave = false;
    }  // ↳ Ende von boot
  } catch {  // ↳ Behandelt einen Fehler im vorhergehenden Abschnitt.
    canSave = false;  // ↳ Setzt canSave auf false;
  }  // ↳ Ende von boot
  pull();  // ↳ Ruft pull auf.
  $('#phase').textContent = 'Regale, Pflanzen und Wege aufbauen …';  // ↳ Ruft $ auf.
  view = await makeView(data, choose, pickGround);  // ↳ Setzt view auf await makeView(data, choose…
  $('#panel').hidden = false;  // ↳ Ruft $ auf.
  $('#hud').hidden = false;  // ↳ Ruft $ auf.
  $('#mode').textContent = view.kind;  // ↳ Ruft $ auf.
  if (view.kind === '3D')  // ↳ Prüft die Bedingung (view.kind === '3D')
    $('#orbit').insertAdjacentHTML(  // ↳ Ruft $ auf.
      'beforeend',  // ↳ Ergänzt boot um 'beforeend',
      '<button class="icon" data-a="entrance" title="Eingang von außen" aria-label="Eingang von außen">' +  // ↳ Ergänzt boot um '<button class="icon"…
        icon('store') +  // ↳ Ruft icon auf.
        '</button>',  // ↳ Ergänzt boot um '</button>',
    );  // ↳ Ende von boot
  if (restored) {  // ↳ Prüft die Bedingung (restored)
    if (s.order || s.cart >= 0) tab = 'bag';  // ↳ Prüft die Bedingung (s.order || s.cart >= 0) tab = 'bag';
    else if (s.slip || s.bed) tab = 'farm';  // ↳ Prüft die Bedingung (s.slip || s.bed) tab = 'farm';
    view.focus(f.x, f.z, 10, f.busy);  // ↳ Ruft view.focus auf.
    if (f.busy) lastWork = f.task === 'walk' ? 'walk' : s.order ? 'pickup' : '';  // ↳ Prüft die Bedingung (f.busy) lastWork = f.task === 'walk' ? 'walk'…
    feedback('Dein Besuch wurde fortgesetzt.');  // ↳ Ruft feedback auf.
  }  // ↳ Ende von boot
  if (!canSave) feedback('Dieser Besuch läuft ohne Speichern. Vorhandene Daten bleiben unberührt.', false);  // ↳ Prüft die Bedingung (!canSave) feedback('Dieser Besuch läuft ohne…
  if (view.kind !== '3D') feedback('WebGL 2 ist nicht verfügbar. Du kannst im Lageplan einkaufen.');  // ↳ Prüft die Bedingung (view.kind !== '3D') feedback('WebGL 2 ist…
  $('#intro').hidden = true;  // ↳ Ruft $ auf.
  ready = true;  // ↳ Setzt ready auf true;
  drawPanel();  // ↳ Ruft drawPanel auf.
  view.resize();  // ↳ Ruft view.resize auf.
  frame(performance.now());  // ↳ Ruft frame auf.
}  // ↳ Ende von boot
boot().catch(fail);  // ↳ Ruft boot auf.
