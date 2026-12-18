const fs = require('node:fs'), vm = require('node:vm'), assert = require('node:assert/strict');  // ↳ Setzt fs auf require('node:fs'), vm =…
const root=__dirname+"/";  // ↳ Setzt root auf __dirname+"/";
module.exports=function verify(html,final=true){  // ↳ Setzt module.exports auf function verify(html,final=true){
 const content=html.split('id="farm-sample">')[1].split('</script>')[0];  // ↳ Setzt content auf html.split('id="farm-sample">')[1]…
 const {labels, fields, runs, seeds, years}=JSON.parse(content);  // ↳ Ergänzt den aktuellen Ausdruck um const {labels, fields, runs, seeds…
 assert.equal(labels.length,6);assert.equal(seeds.length,32);  // ↳ Prüft die Voraussetzung labels.length,6);assert.equal(seeds.length,32);
 assert.equal(new Set(seeds).size,32);  // ↳ Prüft die Voraussetzung new Set(seeds).size,32);
 if(final)assert.deepEqual(years,[1,2,3,4,5,6,7,8,9,10,15,25,50,100]);  // ↳ Prüft die Bedingung (final)assert.deepEqual(years,[1,2,3,4,5,6,7,8,9…
 const order=Object.keys(fields);  // ↳ Setzt order auf Object.keys(fields);
 assert.equal(order.length,16);  // ↳ Prüft die Voraussetzung order.length,16);
 for (const group of runs){  // ↳ Steuert die Schleife mit const group of runs)
   assert.equal(group.length,192);  // ↳ Prüft die Voraussetzung group.length,192);
   for (const row of group){  // ↳ Steuert die Schleife mit const row of group)
     assert(row.every(Number.isSafeInteger));  // ↳ Ruft assert auf.
     assert.equal(row.length,order.length);  // ↳ Prüft die Voraussetzung row.length,order.length);
     const val=k=>row[order.indexOf(k)];  // ↳ Setzt val auf k=>row[order.indexOf(k)];
     assert.equal(val('end'),3200+val('sales')-val('expenses'));  // ↳ Prüft die Voraussetzung val('end'),3200+val('sales')-val('expenses'));
     assert.equal(val('harvest'),val('Sales')+val('Lost')+val('stock'));  // ↳ Prüft die Voraussetzung val('harvest'),val('Sales')+val('Lost')+val('sto…
     assert(val('Energy')>=val('SelfUsed'));  // ↳ Ruft assert auf.
   }  // ↳ Ende von Block oder Ausdruck
 }  // ↳ Ende von Block oder Ausdruck
 class Element {  // ↳ Definiert die Klasse Element
   constructor(tag){this.tag=tag;this.style={};this.children=[];this.textContent='';}  // ↳ Ruft constructor auf.
   setAttribute(k,v){this[k]=v}  // ↳ Ruft setAttribute auf.
   addEventListener(k,v){this[k]=v}  // ↳ Ruft addEventListener auf.
   append(...xs){this.children.push(...xs)}  // ↳ Ruft append auf.
   replaceChildren(...xs){this.children=xs}  // ↳ Ruft replaceChildren auf.
 }  // ↳ Ende von Element
 const nodes=Object.fromEntries(Array.from(html.matchAll(/id="(farm-[a-z]+)"/g),([,id])=>[id,new Element(id)]));  // ↳ Setzt nodes auf Object.fromEntries(Array.from(html…
 const id=s=>nodes['farm-'+s];  // ↳ Setzt id auf s=>nodes['farm-'+s];
 for (const sel of ['a','b','seed','years']){  // ↳ Steuert die Schleife mit const sel of ['a','b','seed','years'])
   const opts=html.split('id="farm-'+sel+'">')[1].split('</select>')[0];  // ↳ Setzt opts auf html.split('id="farm-'+sel+'">')[1…
   id(sel).value=opts.match(/value="(\d+)" selected/)[1];  // ↳ Ruft id auf.
 }  // ↳ Ende von Element
 id('widget').hidden=true; id('sample').textContent=content;  // ↳ Ruft id auf.
 vm.runInNewContext(fs.readFileSync(root+'vergleich.js','utf8'),{document:{getElementById:i=>nodes[i],createElement:t=>new Element(t)}});  // ↳ Ruft vm.runInNewContext auf.
 assert.equal(id('widget').hidden,false);  // ↳ Prüft die Voraussetzung id('widget').hidden,false);
 const result=i=>id('result').children[i].children[1].textContent.replaceAll(' ',' ');  // ↳ Setzt result auf i=>id('result').children[i].childr…
 assert.equal(result(0),'+730,80 €');assert.equal(result(1),'−42 Stück');  // ↳ Prüft die Voraussetzung result(0),'+730,80…
 assert.equal(result(2),'+2.369,6 m');  // ↳ Prüft die Voraussetzung result(2),'+2.369,6 m');
 const fmt=new Intl.NumberFormat('de-DE',{style:'currency',currency:'EUR'});  // ↳ Setzt fmt auf new…
 let total=0;  // ↳ Setzt total auf 0;
 // Draw every year and every world for the default pair. Exercise all pairings
 // on both ends of the series, including the neutral state.
 for (const [t,y] of years.entries()){  // ↳ Steuert die Schleife mit const [t,y] of years.entries())
   for (let w=0;w<32;w++){  // ↳ Steuert die Schleife mit let w=0;w<32;w++)
     for(let j=0;j<((t===0||t===years.length-1)&&w%8===0?36:1);j++){  // ↳ Steuert die Schleife mit let…
       const many=(t===0||t===years.length-1)&&w%8===0;const a=many?Math.floor(j/6):2,b=many?j%6:4;  // ↳ Setzt many auf (t===0||t===years.length-1)&&w%8==…
       id('a').value=String(a);id('b').value=String(b);  // ↳ Ruft id auf.
       id('years').value=String(t);id('seed').value=String(w);id('select').change();  // ↳ Ruft id auf.
       const d=runs[t][w*6+b][0]-runs[t][w*6+a][0];  // ↳ Setzt d auf runs[t][w*6+b][0]-runs[t][w*6+a][0…
       const value=(d<0?'−':d>0?'+':'')+fmt.format(Math.abs(d)/100).replaceAll(' ',' ');  // ↳ Setzt value auf (d<0?'−':d>0?'+':'')+fmt.format(Ma…
       assert.equal(result(0),value);  // ↳ Prüft die Voraussetzung result(0),value);
       assert.equal(id('series').children.length,3+t);  // ↳ Prüft die Voraussetzung id('series').children.length,3+t);
       const line=id('series').children.at(-1);  // ↳ Setzt line auf id('series').children.at(-1);
       assert.equal(line.children[0].textContent,'Jahr '+y);  // ↳ Prüft die Voraussetzung line.children[0].textContent,'Jahr '+y);
       assert.equal(line.children[2].textContent.replaceAll(' ',' '),value);  // ↳ Prüft die Voraussetzung line.children[2].textContent.replaceAll(' ','…
       const bar=line.children[1].children[0];  // ↳ Setzt bar auf line.children[1].children[0];
       assert.equal(bar.className,d<0?'minus':'plus');  // ↳ Prüft die Voraussetzung bar.className,d<0?'minus':'plus');
       assert(Number.parseFloat(bar.style.width)<=50);  // ↳ Ruft assert auf.
       assert.equal(id('rows').children.at(-1).children.length,16);  // ↳ Prüft die Voraussetzung id('rows').children.at(-1).children.length,16);
       if(a===b)assert(id('rank').textContent.includes('Gleiche Vorgehensweise'));  // ↳ Prüft die Bedingung (a===b)assert(id('rank').textContent.includes('G…
       total++;  // ↳ Ergänzt Element um total++;
     }  // ↳ Ende von Element
   }  // ↳ Ende von Element
 }  // ↳ Ende von Element
 console.log('OK Betriebsvergleich ·',total,'Auswahlen ·',years.length*192,'Kassen und Warenbilanzen · Vorzeichen, Welt, Zeitraum und Mengen geprüft');  // ↳ Gibt 'OK Betriebsvergleich ·',total,'Auswahlen… aus.
};  // ↳ Ende von Element
if(require.main===module)module.exports(fs.readFileSync(process.argv[2],"utf8"));  // ↳ Prüft die Bedingung (require.main===module)module.exports(fs.readFil…
