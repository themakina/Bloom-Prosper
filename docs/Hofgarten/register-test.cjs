// Run the actual inline application in Node with a minimal event/element fixture.
// This covers data and filter behaviour only. It cannot certify CSS or accessibility.
const fs=require('node:fs'),vm=require('node:vm'),path=require('node:path');
const assert=require('node:assert/strict');
const html=fs.readFileSync(path.join(__dirname,'../../Anforderungsregister.html'),'utf8');
class Element {
    constructor(tag){this.tag=tag;this.children=[];this.value='';this.textContent='';}
    append(...args){this.children.push(...args)}
    prepend(...args){this.children.unshift(...args)}
    replaceChildren(...args){this.children=args;this.value=''}
    setAttribute(k,v){this[k]=v}
    add(option){this.append(option)}
    scrollIntoView(){}
    querySelector(tag,caption){
        for(const c of this.children){
            if(c.tag===tag&&(caption===undefined||c.textContent===caption))return c;
            const x=c.querySelector(tag,caption);
            if(x)return x;
        }
    }
    get text(){return [this.textContent,...this.children.map(c=>c.text)].join(' ')}
}
const fields=Object.fromEntries([...html.matchAll(/\bid="([^"]+)"/g)].map(m=>[m[1],new Element(m[1])]));
fields.data.textContent=html.match(/<script type="application\/json" id="data">([\s\S]+?)<\/script>/)[1];
const document={getElementById:id=>fields[id],createElement:t=>new Element(t)};
vm.runInNewContext(html.match(/<script>([\s\S]+?)<\/script>/)[1],{document,Option:class extends Element{}},{timeout:5000});
const count=()=>fields.list.children.length;
function set(k,v){fields[k].value=v;fields[k].oninput()}
function search(q){set('search',q)}
assert.equal(count(),30);fields.more.onclick();assert.equal(count(),60);
search('G11-0335');assert.equal(count(),1);assert.match(fields.list.text,/BP-013/);
fields.list.querySelector('button','G11-0335').onclick();
assert.match(fields.list.text,/Geländeänderungen/);assert.equal(count(),1);
assert.ok(fields.list.querySelector('details').open);
fields.list.querySelector('button').onclick();assert.match(fields.list.text,/BP-013/);
fields.clear.onclick();set('priority','P0');set('state','Spielbarer Umfang');
assert.ok(count()>3&&fields.list.children.every(x=>x.text.includes('P0')&&x.text.includes('Spielbarer Umfang')));
fields.archive.onclick();search("Z07-0293");assert.equal(count(),1);assert.match(fields.list.text,/Bewusst entfernt/);
fields.list.querySelector("button").onclick();assert.match(fields.list.text,/BP-052/);
fields.archive.onclick();search("G00-0003");assert.equal(count(),1);assert.match(fields.list.text,/HF-NAME/);
search("HF-ALTSTIL");assert.equal(count(),1);assert.match(fields.list.text,/Bewusst ersetzt/);
search("M12-1201");assert.equal(count(),1);assert.match(fields.list.text,/ausgeschlossen/);
search("N-004");assert.equal(count(),1);assert.match(fields.list.text,/3D-Welt/);
fields.symbols.onclick();search("FuelQuote");assert.equal(count(),1);assert.match(fields.list.text,/BP-076/);
fields.clear.onclick();set("kind","C#");assert.match(fields.counter.text,/935 von/);
fields.old.onclick();set("kind","Verbot");assert.match(fields.counter.text,/94 von/);
fields.clear.onclick();set("valid","Ersetzt");assert.match(fields.counter.text,/27 von/);
fields.clear.onclick();search("G08-0233");assert.equal(count(),1);assert.match(fields.list.text,/BP-038/);
fields.main.onclick();search("BP-031");assert.equal(count(),1);assert.match(fields.list.text,/Planting.cs/);
const data=JSON.parse(fields.data.textContent);
assert.equal(data.old.length,2226);assert.equal(data.main.length,124);assert.equal(data.archive.length,3488);assert.equal(data.symbols.length,1627);
assert.equal(data.old.filter(x=>x.prev==="–").length,1884);
assert.ok(data.old.every(x=>data.main.find(t=>t.id===x.ref).refs.includes(x.id)));
fields.conflicts.onclick();search('E22-0690');assert.equal(count(),1);assert.match(fields.list.text,/BP-032/);
fields.main.onclick();search('huhnerhaltung');assert.equal(count(),1);assert.match(fields.list.text,/BP-050/);
for(let n=1;n<=45;n++){
    const ref='SYS-'+String(n).padStart(2,'0');
    search(ref);
    const matches=data.main.filter(row=>row.system?.includes(ref));
    assert.ok(matches.length>0,ref);
    assert.equal(count(),matches.length,ref);
}
search('Absatzwege');assert.ok(count()>=4);
fields.old.onclick();search('XXX-ungültiger-Begriff');assert.equal(count(),0);
console.log('OK Filterlogik · Node mit simulierten DOM-Elementen · Suche, Alt-ID, Rückverweis, Priorität, Status, Archiv, HF-IDs und Quellvergleich, Art, Geltung, Dichte, Konflikt, Umlaute, Seitenwechsel und alle 45 Abschnitte des Systemauftrags');
fields.parts.onclick();
search("BP-062.04");assert.equal(count(),1);assert.match(fields.list.text,/Geplant/);
assert.equal(fields.list.querySelector("a"),undefined);
fields.clear.onclick();set("dep","BP-062");set("state","Spielbar integriert");
assert.ok(count()>1);assert.match(fields.list.text,/BP-065.09/);
assert.doesNotMatch(fields.list.text,/NPC-Einkäufe/);
fields.clear.onclick();set("axis","Windows");set("level","Teilprobe");
assert.equal(count(),1);assert.match(fields.list.text,/BP-118\.01/);
set("level","Ungeprüft");
assert.match(fields.counter.text,new RegExp("^"+(data.parts-1)+" von"));
set("axis","Mensch");
assert.match(fields.counter.text,new RegExp("^"+data.parts+" von"));
set("axis","Automatiktests");set("level","Automatisiert geprüft");
assert.ok(count()>0);assert.doesNotMatch(fields.list.text,/Kassenschlangen/);
fields.clear.onclick();search("Gartenterrasse");
assert.match(fields.list.text,/BP-021.06/);
search("BP-010.01");
const source=fields.list.querySelector("a");
assert.ok(source.href.startsWith(data.stand.repo+"/blob/"+data.stand.code+"/native/TalCore/Valley.cs#L"));
fields.list.querySelector("button").onclick();
assert.match(fields.list.text,/Nachbarfläche erwerben/);
fields.main.onclick();
for(const review of new Set(data.main.map(t=>t.review))){
 set("version",review);
 const matches=data.main.filter(t=>t.review===review);
 assert.ok(count()>0);
 assert.match(fields.counter.text,new RegExp("^"+matches.length+" von"));
}
fields.change.onclick();
const firstChange=data.metrics.change[0];
if(firstChange) {
    const file=firstChange.file || firstChange.oldFile;
    assert.ok(file);
    search(path.basename(file));
    assert.ok(count()>0);
} else assert.equal(count(),0);
fields.groups.onclick();assert.match(fields.counter.text,/187 von 187/);
fields.tasks.onclick();assert.equal(count(),10);
assert.ok(data.main.every(t=>t.mind&&t.children.every(c=>c.mind)));
assert.equal(data.main.flatMap(r=>r.children).length,data.parts);
assert.ok(data.main.every(r=>Object.keys(r.axes).length===13));
assert.equal(data.main.find(r=>r.id==="BP-065").children.length,20);
assert.ok(data.main.flatMap(r=>r.children).every(c=>c.tests.every(k=>data.evidence[k]?.line)));
assert.ok(data.groups.filter(r=>r.conflict).length===47);
console.log("OK Unterfunktionen · Rang, Historie, Abhängigkeit, Status, Teilprüfungen, Vergleich, Registerwechsel und GitHub-Ziele");
