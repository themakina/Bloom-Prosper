const fs = require('node:fs'), vm = require('node:vm'), assert = require('node:assert/strict');
const root=__dirname+"/";
module.exports=function verify(html,final=true){
 const content=html.split('id="farm-sample">')[1].split('</script>')[0];
 const {labels, fields, runs, seeds, years}=JSON.parse(content);
 assert.equal(labels.length,6);assert.equal(seeds.length,32);
 assert.equal(new Set(seeds).size,32);
 if(final)assert.deepEqual(years,[1,2,3,4,5,6,7,8,9,10,15,25,50,100]);
 const order=Object.keys(fields);
 assert.equal(order.length,16);
 for (const group of runs){
   assert.equal(group.length,192);
   for (const row of group){
     assert(row.every(Number.isSafeInteger));
     assert.equal(row.length,order.length);
     const val=k=>row[order.indexOf(k)];
     assert.equal(val('end'),3200+val('sales')-val('expenses'));
     assert.equal(val('harvest'),val('Sales')+val('Lost')+val('stock'));
     assert(val('Energy')>=val('SelfUsed'));
   }
 }
 class Element {
   constructor(tag){this.tag=tag;this.style={};this.children=[];this.textContent='';}
   setAttribute(k,v){this[k]=v}
   addEventListener(k,v){this[k]=v}
   append(...xs){this.children.push(...xs)}
   replaceChildren(...xs){this.children=xs}
 }
 const nodes=Object.fromEntries(Array.from(html.matchAll(/id="(farm-[a-z]+)"/g),([,id])=>[id,new Element(id)]));
 const id=s=>nodes['farm-'+s];
 for (const sel of ['a','b','seed','years']){
   const opts=html.split('id="farm-'+sel+'">')[1].split('</select>')[0];
   id(sel).value=opts.match(/value="(\d+)" selected/)[1];
 }
 id('widget').hidden=true; id('sample').textContent=content;
 vm.runInNewContext(fs.readFileSync(root+'vergleich.js','utf8'),{document:{getElementById:i=>nodes[i],createElement:t=>new Element(t)}});
 assert.equal(id('widget').hidden,false);
 const result=i=>id('result').children[i].children[1].textContent.replaceAll(' ',' ');
 assert.equal(result(0),'+730,80 €');assert.equal(result(1),'−42 Stück');
 assert.equal(result(2),'+2.369,6 m');
 const fmt=new Intl.NumberFormat('de-DE',{style:'currency',currency:'EUR'});
 let total=0;
 // Draw every year and every world for the default pair. Exercise all pairings
 // on both ends of the series, including the neutral state.
 for (const [t,y] of years.entries()){
   for (let w=0;w<32;w++){
     for(let j=0;j<((t===0||t===years.length-1)&&w%8===0?36:1);j++){
       const many=(t===0||t===years.length-1)&&w%8===0;const a=many?Math.floor(j/6):2,b=many?j%6:4;
       id('a').value=String(a);id('b').value=String(b);
       id('years').value=String(t);id('seed').value=String(w);id('select').change();
       const d=runs[t][w*6+b][0]-runs[t][w*6+a][0];
       const value=(d<0?'−':d>0?'+':'')+fmt.format(Math.abs(d)/100).replaceAll(' ',' ');
       assert.equal(result(0),value);
       assert.equal(id('series').children.length,3+t);
       const line=id('series').children.at(-1);
       assert.equal(line.children[0].textContent,'Jahr '+y);
       assert.equal(line.children[2].textContent.replaceAll(' ',' '),value);
       const bar=line.children[1].children[0];
       assert.equal(bar.className,d<0?'minus':'plus');
       assert(Number.parseFloat(bar.style.width)<=50);
       assert.equal(id('rows').children.at(-1).children.length,16);
       if(a===b)assert(id('rank').textContent.includes('Gleiche Vorgehensweise'));
       total++;
     }
   }
 }
 console.log('OK Betriebsvergleich ·',total,'Auswahlen ·',years.length*192,'Kassen und Warenbilanzen · Vorzeichen, Welt, Zeitraum und Mengen geprüft');
};
if(require.main===module)module.exports(fs.readFileSync(process.argv[2],"utf8"));
