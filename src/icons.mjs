const paths={  // ↳ Setzt paths auf {
 area:'<rect x="3" y="3" width="18" height="18" rx="3" stroke-dasharray="3 4"/><path d="M8 8h8v8H8z" fill="#6ba454"/>',  // ↳ Legt den Eintrag area fest.
 relocate:'<path d="M3 12h18M12 3v18M6 9l-3 3 3 3m12-6 3 3-3 3M9 6l3-3 3 3m-6 12 3 3 3-3"/>',  // ↳ Legt den Eintrag relocate fest.
 kitchen:'<g stroke="#713817" stroke-width="1.25"><path fill="#d3622c" d="M4 10h16v6q0 5-4 5H8q-4 0-4-5z"/><path d="M4 12H2v3h2m16-3h2v3h-2M10 5V3h4v2"/><path fill="#efb740" d="M3 9q2-5 9-4t9 4z"/><path stroke="#ffe8a0" d="M7 12v4q0 2 2 2"/></g>',  // ↳ Legt den Eintrag kitchen fest.
 grid:'<rect x="3" y="3" width="18" height="18" rx="3"/><path d="M3 9h18M3 15h18M9 3v18M15 3v18"/>',  // ↳ Legt den Eintrag grid fest.
 heart:'<path fill="#ed6453" stroke="#923c26" d="M12 21C7 17 2 14 2 8a5 5 0 0 1 10-1A5 5 0 0 1 22 8c0 6-5 9-10 13z"/><path stroke="#ffddd0" d="M5 8q.4-2 2-2"/>',  // ↳ Legt den Eintrag heart fest.
 moon:'<path fill="#ffe89b" stroke="#ffe89b" d="M20 15A9 9 0 0 1 9 3a9 9 0 1 0 11 12z"/><path fill="#ffe89b" stroke="none" d="M17 1l1.5 4 4 1.5-4 1.5-1.5 4-1.5-4-4-1.5 4-1.5z"/>',  // ↳ Legt den Eintrag moon fest.
 cog:'<path d="M10 2h4l.6 2.4 2 .8 2.1-1.1 2.3 2.6-1.2 2.1.8 2 2.1.6v3.2l-2.4.5-1 1.9 1 2.2-2.7 2.1-2-1.2-2 .6-.7 2h-3l-.5-2.3-2-.9L5 20.6 2.9 18l1.3-2.1-.7-2L1.3 13v-3L4 9.5l.9-2-1-2.1 2.7-2 2 1.3 1-.4z" transform="translate(0 0) scale(.99)"/><circle cx="12" cy="12" r="3.5"/>',  // ↳ Legt den Eintrag cog fest.
 pause:'<rect x="5" y="4" width="5" height="16" stroke="none" rx="1.5" fill="currentColor"/><rect x="14" y="4" width="5" height="16" stroke="none" rx="1.5" fill="currentColor"/>',  // ↳ Legt den Eintrag pause fest.
 play:'<path d="M7 4v16l13-8z" fill="currentColor"/>',  // ↳ Legt den Eintrag play fest.
 plus:'<path d="M5 12h14M12 5v14"/>',minus:'<path d="M5 12h14"/>',  // ↳ Legt den Eintrag plus fest.
 center:'<circle cx="12" cy="12" r="7"/><path d="M2 12h4m12 0h4M12 2v4m0 12v4"/><circle cx="12" cy="12" r="1" fill="currentColor"/>',  // ↳ Legt den Eintrag center fest.
 close:'<path d="M6 6l12 12M6 18L18 6"/>', check:'<path d="M4 13l5 5L21 6"/>',  // ↳ Legt den Eintrag close fest.
 undo:'<path d="M3 10h11q7 0 7 6t-6 5H8M10 3l-7 7 7 6"/>',  // ↳ Legt den Eintrag undo fest.
 rotate:'<path d="M4 10a8 8 0 1 1 2 8M3 4v7h7"/>',  // ↳ Legt den Eintrag rotate fest.
 help:'<path stroke-width="2.8" d="M6 8a6 5 0 1 1 9 4q-3 1.4-3 3m0 4v.5"/>',  // ↳ Legt den Eintrag help fest.
 cloud:'<path fill="#e1eff9" d="M6 18a5 5 0 1 1-.4-10 6.5 6.5 0 0 1 12.7 1A4.5 4.5 0 1 1 19 18z"/>',  // ↳ Legt den Eintrag cloud fest.
 mist:'<path d="M3 6h17M6 10h16M2 14h16m-12 4h13"/>',  // ↳ Legt den Eintrag mist fest.
 rain:'<path fill="#cae6ef" d="M6 14a4 4 0 0 1 0-8A6 6 0 0 1 17 7a3.5 3.5 0 1 1 2 7z"/><path stroke="#388ab5" d="M7 17l-1 3m6-3-1 4m6-4-1 3"/>',  // ↳ Legt den Eintrag rain fest.
 snow:'<path d="M4 7l16 10M4 17L20 7M12 2v20M9 4l3 3 3-3M9 20l3-3 3 3"/>',  // ↳ Legt den Eintrag snow fest.
 photo:'<path d="M3 7h5l2-3h4l2 3h5v13H3z"/><circle cx="12" cy="13" r="4"/>',  // ↳ Legt den Eintrag photo fest.
 save:'<path d="M4 3h13l4 4v14H3V3zM7 3v6h9V3M7 21v-8h10v8"/>',  // ↳ Legt den Eintrag save fest.
 arrow:'<path d="M4 12h16M13 5l7 7-7 7"/>',  // ↳ Legt den Eintrag arrow fest.
 down:'<path d="M5 9l7 7 7-7"/>',  // ↳ Legt den Eintrag down fest.
 time:'<circle cx="12" cy="12" r="9"/><path d="M12 6v6l4 2"/>'  // ↳ Legt den Eintrag time fest.
}  // ↳ Ende von Block oder Ausdruck
function jar(berry){  // ↳ Definiert die Funktion jar
 const fruit=berry?'#ad2649':'#dc4824',lid=berry?'#597844':'#da9230'  // ↳ Setzt fruit auf berry?'#ad2649':'#dc4824',lid=berr…
 return '<svg aria-hidden="true" viewBox="0 0 48 48" stroke="#743e25" stroke-width="1.65" stroke-linejoin="round">'+  // ↳ Liefert '<svg aria-hidden="true" viewBox="0 0 48 48"…
  '<path fill="#ffefd2" d="M13 9h22v4q5 3 5 8v17q0 6-7 6H15q-7 0-7-6V21q0-5 5-8z"/>'+  // ↳ Ergänzt jar um '<path fill="#ffefd2" d="M13…
  '<rect x="10" y="16" width="28" height="26" rx="6" fill="'+fruit+'"/>'+  // ↳ Ergänzt jar um '<rect x="10" y="16" width="28"…
  '<rect x="10" y="4" width="28" height="7" rx="3" fill="'+lid+'"/>'+  // ↳ Ergänzt jar um '<rect x="10" y="4" width="28"…
  '<path d="M14 6h18M13 21v10" stroke-linecap="round" stroke="#fff4c9" stroke-width="2.5"/>'+  // ↳ Ergänzt jar um '<path d="M14 6h18M13 21v10"…
  '<path d="M15 22q9-4 21 0v13q-11 4-21 0z" fill="#fff1b7"/>'+  // ↳ Ergänzt jar um '<path d="M15 22q9-4 21 0v13q-11…
  '<path fill="'+fruit+'" d="'+(berry?'M20 27q1-4 6-1 6-3 5 2l-5 6q-5-3-6-7z':'M20 29a5.5 4.5 0 1 1 11 0 5.5 4.5 0 1 1-11 0')+'"/>'+  // ↳ Ergänzt jar um '<path fill="'+fruit+'"…
  '<path d="M26 27q-4-1-5-4l5 1 4-1z" fill="#67973f" stroke="#44702e"/></svg>'  // ↳ Ergänzt jar um '<path d="M26 27q-4-1-5-4l5 1 4-1z"…
}  // ↳ Ende von jar
export function icon(name){  // ↳ Definiert die Funktion icon
 if(name==='sauce'||name==='jam')return jar(name==='jam')  // ↳ Prüft die Bedingung (name==='sauce'||name==='jam')return…
 return '<svg aria-hidden="true" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.15" stroke-linecap="round" stroke-linejoin="round">'+paths[name]+'</svg>'  // ↳ Liefert '<svg aria-hidden="true" viewBox="0 0 24 24"…
}  // ↳ Ende von jar
export function art(k,cls=''){  // ↳ Definiert die Funktion art
 return ASSETS[k]?'<img alt="" class="art '+cls+'" draggable="false" src="'+ASSETS[k]+'">':icon(k)  // ↳ Liefert ASSETS[k]?'<img alt="" class="art '+cls+'"…
}  // ↳ Ende von jar
export function esc(s){return String(s).replace(/[&<>"']/g,x=>({'&':'&amp;','<':'&lt;','>':'&gt;','"':'&quot;',"'":'&#39;'}[x]))}  // ↳ Definiert die Funktion esc
export function button(action,label,cls='',tip='',disabled=false){  // ↳ Definiert die Funktion button
 return '<button type="button" class="'+cls+'" data-do="'+action+'" '+(tip?'data-tip="'+esc(tip)+'" aria-label="'+esc(tip)+'" ':'')+(disabled?'disabled':'')+'>'+label+'</button>'  // ↳ Liefert '<button type="button" class="'+cls+'"…
}  // ↳ Ende von jar
export function clock(n){return String(Math.floor(n/60)).padStart(2,'0')+':'+String(Math.floor(n%60)).padStart(2,'0')}  // ↳ Definiert die Funktion clock
export const fmt=n=>n.toLocaleString('de-DE')  // ↳ Setzt fmt auf n=>n.toLocaleString('de-DE')
export const signed=n=>n>0?'+'+fmt(n):fmt(n)  // ↳ Setzt signed auf n=>n>0?'+'+fmt(n):fmt(n)
