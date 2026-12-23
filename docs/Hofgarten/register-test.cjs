// Run the actual inline application in Node with a minimal event/element fixture.
// This covers data and filter behaviour only. It cannot certify CSS or accessibility.
const fs=require('node:fs'),vm=require('node:vm'),path=require('node:path');  // ↳ Setzt fs auf require('node:fs'),vm=require('nod…
const assert=require('node:assert/strict');  // ↳ Setzt assert auf require('node:assert/strict');
const html=fs.readFileSync(path.join(__dirname,'../../Anforderungsregister.html'),'utf8');  // ↳ Setzt html auf fs.readFileSync(path.join(__dirnam…
class Element {  // ↳ Definiert die Klasse Element
    constructor(tag){this.tag=tag;this.children=[];this.value='';this.textContent='';}  // ↳ Ruft constructor auf.
    append(...args){this.children.push(...args)}  // ↳ Ruft append auf.
    prepend(...args){this.children.unshift(...args)}  // ↳ Ruft prepend auf.
    replaceChildren(...args){this.children=args;this.value=''}  // ↳ Ruft replaceChildren auf.
    setAttribute(k,v){this[k]=v}  // ↳ Ruft setAttribute auf.
    add(option){this.append(option)}  // ↳ Ruft add auf.
    scrollIntoView(){}  // ↳ Ruft scrollIntoView auf.
    querySelector(tag,caption){  // ↳ Ruft querySelector auf.
        for(const c of this.children){  // ↳ Steuert die Schleife mit const c of this.children)
            if(c.tag===tag&&(caption===undefined||c.textContent===caption))return c;  // ↳ Prüft die Bedingung (c.tag===tag&&(caption===undefined||c.textConten…
            const x=c.querySelector(tag,caption);  // ↳ Setzt x auf c.querySelector(tag,caption);
            if(x)return x;  // ↳ Prüft die Bedingung (x)return x;
        }  // ↳ Ende von Element
    }  // ↳ Ende von Element
    get text(){return [this.textContent,...this.children.map(c=>c.text)].join(' ')}  // ↳ Ergänzt Element um get text(){return…
}  // ↳ Ende von Element
const fields=Object.fromEntries([...html.matchAll(/\bid="([^"]+)"/g)].map(m=>[m[1],new Element(m[1])]));  // ↳ Setzt fields auf Object.fromEntries([...html.matchA…
fields.data.textContent=html.match(/<script type="application\/json" id="data">([\s\S]+?)<\/script>/)[1];  // ↳ Setzt fields.data.textContent auf html.match(/<script…
const document={getElementById:id=>fields[id],createElement:t=>new Element(t)};  // ↳ Setzt document auf {getElementById:id=>fields[id],cre…
vm.runInNewContext(html.match(/<script>([\s\S]+?)<\/script>/)[1],{document,Option:class extends Element{}},{timeout:5000});  // ↳ Ruft vm.runInNewContext auf.
const count=()=>fields.list.children.length;  // ↳ Setzt count auf ()=>fields.list.children.length;
function set(k,v){fields[k].value=v;fields[k].oninput()}  // ↳ Definiert die Funktion set
function search(q){set('search',q)}  // ↳ Definiert die Funktion search
assert.equal(count(),30);fields.more.onclick();assert.equal(count(),60);  // ↳ Prüft die Voraussetzung count(),30);fields.more.onclick();assert.equal(c…
search('G11-0335');assert.equal(count(),1);assert.match(fields.list.text,/BP-013/);  // ↳ Ruft search auf.
fields.list.querySelector('button','G11-0335').onclick();  // ↳ Ruft fields.list.querySelector auf.
assert.match(fields.list.text,/Geländeänderungen/);assert.equal(count(),1);  // ↳ Prüft die Voraussetzung fields.list.text,/Geländeänderungen/);assert.equ…
assert.ok(fields.list.querySelector('details').open);  // ↳ Prüft die Voraussetzung fields.list.querySelector('details').open);
fields.list.querySelector('button').onclick();assert.match(fields.list.text,/BP-013/);  // ↳ Ruft fields.list.querySelector auf.
fields.clear.onclick();set('priority','P0');set('state','Spielbarer Umfang');  // ↳ Ruft fields.clear.onclick auf.
assert.ok(count()>3&&fields.list.children.every(x=>x.text.includes('P0')&&x.text.includes('Spielbarer Umfang')));  // ↳ Prüft die Voraussetzung count()>3&&fields.list.children.every(x=>x.text.…
fields.archive.onclick();search("Z07-0293");assert.equal(count(),1);assert.match(fields.list.text,/Bewusst entfernt/);  // ↳ Ruft fields.archive.onclick auf.
fields.list.querySelector("button").onclick();assert.match(fields.list.text,/BP-052/);  // ↳ Ruft fields.list.querySelector auf.
fields.archive.onclick();search("G00-0003");assert.equal(count(),1);assert.match(fields.list.text,/HF-NAME/);  // ↳ Ruft fields.archive.onclick auf.
search("HF-ALTSTIL");assert.equal(count(),1);assert.match(fields.list.text,/Bewusst ersetzt/);  // ↳ Ruft search auf.
search("M12-1201");assert.equal(count(),1);assert.match(fields.list.text,/ausgeschlossen/);  // ↳ Ruft search auf.
search("N-004");assert.equal(count(),1);assert.match(fields.list.text,/3D-Welt/);  // ↳ Ruft search auf.
fields.symbols.onclick();search("FuelQuote");assert.equal(count(),1);assert.match(fields.list.text,/BP-076/);  // ↳ Ruft fields.symbols.onclick auf.
fields.clear.onclick();set("kind","C#");assert.match(fields.counter.text,/935 von/);  // ↳ Ruft fields.clear.onclick auf.
fields.old.onclick();set("kind","Verbot");assert.match(fields.counter.text,/94 von/);  // ↳ Ruft fields.old.onclick auf.
fields.clear.onclick();set("valid","Ersetzt");assert.match(fields.counter.text,/29 von/);  // ↳ Zählt die 27 bisherigen Ersetzungen und die beiden abgelösten Changelog-Vorgaben.
fields.clear.onclick();search("G08-0233");assert.equal(count(),1);assert.match(fields.list.text,/BP-038/);  // ↳ Ruft fields.clear.onclick auf.
fields.main.onclick();search("BP-031");assert.equal(count(),1);assert.match(fields.list.text,/Planting.cs/);  // ↳ Ruft fields.main.onclick auf.
const data=JSON.parse(fields.data.textContent);  // ↳ Setzt data auf JSON.parse(fields.data.textContent…
assert.equal(data.old.length,2226);assert.equal(data.main.length,124);assert.equal(data.archive.length,3488);assert.equal(data.symbols.length,1627);  // ↳ Prüft die Voraussetzung data.old.length,2226);assert.equal(data.main.len…
assert.equal(data.old.filter(x=>x.prev==="–").length,1884);  // ↳ Prüft die Voraussetzung data.old.filter(x=>x.prev==="–").length,1884);
assert.ok(data.old.every(x=>data.main.find(t=>t.id===x.ref).refs.includes(x.id)));  // ↳ Prüft die Voraussetzung data.old.every(x=>data.main.find(t=>t.id===x.ref…
fields.conflicts.onclick();search('E22-0690');assert.equal(count(),1);assert.match(fields.list.text,/BP-032/);  // ↳ Ruft fields.conflicts.onclick auf.
fields.main.onclick();search('huhnerhaltung');assert.equal(count(),1);assert.match(fields.list.text,/BP-050/);  // ↳ Ruft fields.main.onclick auf.
for(let n=1;n<=45;n++){  // ↳ Steuert die Schleife mit let n=1;n<=45;n++)
    const ref='SYS-'+String(n).padStart(2,'0');  // ↳ Setzt ref auf 'SYS-'+String(n).padStart(2,'0');
    search(ref);  // ↳ Ruft search auf.
    const matches=data.main.filter(row=>row.system?.includes(ref));  // ↳ Setzt matches auf data.main.filter(row=>row.system?.…
    assert.ok(matches.length>0,ref);  // ↳ Prüft die Voraussetzung matches.length>0,ref);
    assert.equal(count(),matches.length,ref);  // ↳ Prüft die Voraussetzung count(),matches.length,ref);
}  // ↳ Ende von search
search('Absatzwege');assert.ok(count()>=4);  // ↳ Ruft search auf.
fields.old.onclick();search('XXX-ungültiger-Begriff');assert.equal(count(),0);  // ↳ Ruft fields.old.onclick auf.
console.log('OK Filterlogik · Node mit simulierten DOM-Elementen · Suche, Alt-ID, Rückverweis, Priorität, Status, Archiv, HF-IDs und Quellvergleich, Art, Geltung, Dichte, Konflikt, Umlaute, Seitenwechsel und alle 45 Abschnitte des Systemauftrags');  // ↳ Gibt 'OK Filterlogik · Node mit simulierten… aus.
fields.parts.onclick();  // ↳ Ruft fields.parts.onclick auf.
search("BP-062.04");assert.equal(count(),1);assert.match(fields.list.text,/Geplant/);  // ↳ Ruft search auf.
assert.equal(fields.list.querySelector("a"),undefined);  // ↳ Prüft die Voraussetzung fields.list.querySelector("a"),undefined);
fields.clear.onclick();set("dep","BP-062");set("state","Spielbar integriert");  // ↳ Ruft fields.clear.onclick auf.
assert.ok(count()>1);assert.match(fields.list.text,/BP-065.09/);  // ↳ Prüft die Voraussetzung count()>1);assert.match(fields.list.text,/BP-065…
assert.doesNotMatch(fields.list.text,/NPC-Einkäufe/);  // ↳ Prüft die Voraussetzung fields.list.text,/NPC-Einkäufe/);
fields.clear.onclick();set("axis","Windows");set("level","Teilprobe");  // ↳ Ruft fields.clear.onclick auf.
assert.equal(count(),1);assert.match(fields.list.text,/BP-118\.01/);  // ↳ Prüft die Voraussetzung count(),1);assert.match(fields.list.text,/BP-118…
set("level","Ungeprüft");  // ↳ Ruft set auf.
assert.match(fields.counter.text,new RegExp("^"+(data.parts-1)+" von"));  // ↳ Prüft die Voraussetzung fields.counter.text,new…
set("axis","Mensch");  // ↳ Ruft set auf.
assert.match(fields.counter.text,new RegExp("^"+data.parts+" von"));  // ↳ Prüft die Voraussetzung fields.counter.text,new RegExp("^"+data.parts+"…
set("axis","Automatiktests");set("level","Automatisiert geprüft");  // ↳ Ruft set auf.
assert.ok(count()>0);assert.doesNotMatch(fields.list.text,/Kassenschlangen/);  // ↳ Prüft die Voraussetzung count()>0);assert.doesNotMatch(fields.list.text…
fields.clear.onclick();search("Gartenterrasse");  // ↳ Ruft fields.clear.onclick auf.
assert.match(fields.list.text,/BP-021.06/);  // ↳ Prüft die Voraussetzung fields.list.text,/BP-021.06/);
search("BP-010.01");  // ↳ Ruft search auf.
const source=fields.list.querySelector("a");  // ↳ Setzt source auf fields.list.querySelector("a");
assert.ok(source.href.startsWith(data.stand.repo+"/blob/"+data.stand.code+"/native/TalCore/Valley.cs#L"));  // ↳ Prüft die Voraussetzung source.href.startsWith(data.stand.repo+"/blob/"+…
fields.list.querySelector("button").onclick();  // ↳ Ruft fields.list.querySelector auf.
assert.match(fields.list.text,/Nachbarfläche erwerben/);  // ↳ Prüft die Voraussetzung fields.list.text,/Nachbarfläche erwerben/);
fields.main.onclick();  // ↳ Ruft fields.main.onclick auf.
assert.ok(fields.list.text.includes("Versionsvergleich "+data.metrics.baseVersion+" · "));  // ↳ Vorherige Statuswerte stammen aus derselben Vergleichsbasis.
for(const review of new Set(data.main.map(t=>t.review))){  // ↳ Steuert die Schleife mit const review of new…
 set("version",review);  // ↳ Ruft set auf.
 const matches=data.main.filter(t=>t.review===review);  // ↳ Setzt matches auf data.main.filter(t=>t.review===rev…
 assert.ok(count()>0);  // ↳ Prüft die Voraussetzung count()>0);
 assert.match(fields.counter.text,new RegExp("^"+matches.length+" von"));  // ↳ Prüft die Voraussetzung fields.counter.text,new…
}  // ↳ Ende von search
fields.change.onclick();  // ↳ Ruft fields.change.onclick auf.
const baseVersion=data.metrics.baseVersion;  // ↳ Zeigt den Git-Ausgangsstand des Vergleichs auch nach einem Versionswechsel.
assert.match(baseVersion,/^\d+(?:\.\d+){3}$/);
assert.ok(fields.hint.text.startsWith(baseVersion+" → "+data.version));
const firstChange=data.metrics.change[0];  // ↳ Setzt firstChange auf data.metrics.change[0];
if(firstChange) {  // ↳ Prüft die Bedingung (firstChange)
    const file=firstChange.file || firstChange.oldFile;  // ↳ Setzt file auf firstChange.file ||…
    assert.ok(file);  // ↳ Prüft die Voraussetzung file);
    search(path.basename(file));  // ↳ Ruft search auf.
    assert.ok(count()>0);  // ↳ Prüft die Voraussetzung count()>0);
} else assert.equal(count(),0);  // ↳ Wechselt zum Alternativzweig.
const oldSymbol=data.metrics.change.find(t=>t.before);
if(oldSymbol){
    search(oldSymbol.before);
    const oldLink=fields.list.querySelector("a",oldSymbol.before);
    assert.ok(oldLink?.href.startsWith(data.stand.repo+"/blob/"+data.stand.base+"/"));
    assert.ok(fields.list.querySelector("p",baseVersion));
}
fields.groups.onclick();assert.match(fields.counter.text,/187 von 187/);  // ↳ Ruft fields.groups.onclick auf.
fields.tasks.onclick();assert.equal(count(),10);  // ↳ Ruft fields.tasks.onclick auf.
assert.ok(data.main.every(t=>t.mind&&t.children.every(c=>c.mind)));  // ↳ Prüft die Voraussetzung data.main.every(t=>t.mind&&t.children.every(c=>c…
assert.equal(data.main.flatMap(r=>r.children).length,data.parts);  // ↳ Prüft die Voraussetzung data.main.flatMap(r=>r.children).length,data.par…
assert.ok(data.main.every(r=>Object.keys(r.axes).length===13));  // ↳ Prüft die Voraussetzung data.main.every(r=>Object.keys(r.axes).length===…
assert.equal(data.main.find(r=>r.id==="BP-065").children.length,30);  // ↳ Prüft die 25 bisherigen Marktaufgaben, drei Ergänzungen zum Sortiment, die Kübelpflanzen (065.29) und die Anlässe der Anfragen (065.30).
assert.ok(data.main.flatMap(r=>r.children).every(c=>c.tests.every(k=>data.evidence[k]?.line)));  // ↳ Prüft die Voraussetzung data.main.flatMap(r=>r.children).every(c=>c.test…
assert.ok(data.groups.filter(r=>r.conflict).length===47);  // ↳ Prüft die Voraussetzung data.groups.filter(r=>r.conflict).length===47);
console.log("OK Unterfunktionen · Rang, Historie, Abhängigkeit, Status, Teilprüfungen, Vergleich, Registerwechsel und GitHub-Ziele");  // ↳ Gibt "OK Unterfunktionen · Rang, Historie… aus.
