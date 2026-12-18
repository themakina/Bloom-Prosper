const shapes = {  // ↳ Setzt shapes auf {
  leaf: 'M12 22v-8M12 16Q2 17 2 7Q12 7 12 16ZM12 13Q11 3 22 2Q23 13 12 13Z',  // ↳ Legt den Eintrag leaf fest.
  sun: 'M8 12a4 4 0 1 1 8 0a4 4 0 1 1-8 0M12 1v3m0 16v3M1 12h3m16 0h3M4 4l2 2m12 12 2 2M4 20l2-2M18 6l2-2',  // ↳ Legt den Eintrag sun fest.
  cart: 'M2 3h3l3 13h11l3-9H6M9 20a1 1 0 1 0 2 0a1 1 0 1 0-2 0M17 20a1 1 0 1 0 2 0a1 1 0 1 0-2 0M12 10v3m4-3v3',  // ↳ Legt den Eintrag cart fest.
  basket: 'M2 10h20l-3 10H5ZM6 10l5-7m7 7-5-7m-1 10v4m-4-4 1 4m7-4-1 4',  // ↳ Legt den Eintrag basket fest.
  home: 'M2 11 12 3l10 8M5 9v12h14V9M10 21v-7h4v7',  // ↳ Legt den Eintrag home fest.
  help: 'M2 12a10 10 0 1 0 20 0a10 10 0 1 0-20 0M9 9a3 3 0 1 1 4 2.8q-1 .4-1 2.2m0 3h.1',  // ↳ Legt den Eintrag help fest.
  plus: 'M12 4v16M4 12h16',  // ↳ Legt den Eintrag plus fest.
  minus: 'M4 12h16',  // ↳ Legt den Eintrag minus fest.
  down: 'M5 9l7 7 7-7',  // ↳ Legt den Eintrag down fest.
  x: 'M5 5l14 14m0-14L5 19',  // ↳ Legt den Eintrag x fest.
  rotate: 'M4 7v5h5M4 12a8 8 0 1 1 3 6',  // ↳ Legt den Eintrag rotate fest.
  focus: 'M3 9V3h6m6 0h6v6m0 6v6h-6m-6 0H3v-6m5-3a4 4 0 1 1 8 0a4 4 0 1 1-8 0',  // ↳ Legt den Eintrag focus fest.
  map: 'M2 5l7-3 6 3 7-3v17l-7 3-6-3-7 3Zm7-3v17m6-14v17',  // ↳ Legt den Eintrag map fest.
  way: 'M4 8l6 2 4-5 5 5-6 4m-8 3a3 3 0 1 0 6 0a3 3 0 1 0-6 0M6 4a2 2 0 1 1-4 0a2 2 0 1 1 4 0M11 17h4q5 0 5-5',  // ↳ Legt den Eintrag way fest.
  store: 'M3 10l2-7h14l2 7q-2 4-6 0-3 4-6 0-4 4-6 0ZM5 13v8h14v-8m-9 8v-6h4v6',  // ↳ Legt den Eintrag store fest.
  walk: 'M12 5a2 2 0 1 0 4 0a2 2 0 1 0-4 0M5 11l5-3 3 2 1 4 5 1M12 9l-3 6 5 3 1 4M9 15l-2 5-4 1',  // ↳ Legt den Eintrag walk fest.
  forward: 'M4 12h15m-6-6 6 6-6 6',  // ↳ Legt den Eintrag forward fest.
  back: 'M20 12H5m6-6-6 6 6 6',  // ↳ Legt den Eintrag back fest.
  package: 'M2 7l10-5 10 5v10l-10 5-10-5ZM2 7l10 5 10-5M12 12v10m-5-17 10 5',  // ↳ Legt den Eintrag package fest.
  check: 'M4 12l5 5L20 6',  // ↳ Legt den Eintrag check fest.
  sound: 'M3 9h4l5-5v16l-5-5H3ZM16 8q4 4 0 8m3-11q6 7 0 14',  // ↳ Legt den Eintrag sound fest.
  mute: 'M3 9h4l5-5v16l-5-5H3ZM16 9l6 6m-6 0 6-6',  // ↳ Legt den Eintrag mute fest.
  receipt: 'M5 2l4 2 3-2 3 2 4-2v20l-4-2-3 2-3-2-4 2ZM9 8h6m-6 4h6m-6 4h4',  // ↳ Legt den Eintrag receipt fest.
  list: 'M8 6h13M8 12h13M8 18h13M3 6h.1M3 12h.1M3 18h.1',  // ↳ Legt den Eintrag list fest.
};  // ↳ Ende von Block oder Ausdruck
export const icon = (n) =>  // ↳ Setzt icon auf (n) =>
  '<svg width="22" height="22" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.85" stroke-linejoin="round" stroke-linecap="round" aria-hidden="true"><path d="' +  // ↳ Ergänzt den aktuellen Ausdruck um '<svg width="22" height="22"…
  shapes[n] +  // ↳ Ergänzt den aktuellen Ausdruck um shapes[n] +
  '"/></svg>';  // ↳ Ergänzt den aktuellen Ausdruck um '"/></svg>';
document.querySelectorAll('[data-icon]').forEach((x) => (x.innerHTML = icon(x.dataset.icon)));  // ↳ Ruft document.querySelectorAll auf.
