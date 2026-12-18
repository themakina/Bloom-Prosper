// Eingabetest am ausgelieferten Skript, mit einer kleinen DOM-Attrappe.
// Keine Aussagen über Layout, Browserberechtigungen oder echte Maus-Hitboxen.
import {readFileSync} from 'node:fs'  // ↳ Bindet {readFileSync} from 'node:fs' ein.
import {runInNewContext} from 'node:vm'  // ↳ Bindet {runInNewContext} from 'node:vm' ein.
import {test} from 'node:test'  // ↳ Bindet {test} from 'node:test' ein.
import assert from 'node:assert/strict'  // ↳ Bindet assert from 'node:assert/strict' ein.
import {unpack,pack} from '../src/saves.mjs'  // ↳ Bindet {unpack,pack} from '../src/saves.mjs' ein.
import {newFarm} from '../src/sim.mjs'  // ↳ Bindet {newFarm} from '../src/sim.mjs' ein.
import {createRequire} from 'node:module'  // ↳ Bindet {createRequire} from 'node:module' ein.

const html=readFileSync(new URL('../Bloom-Prosper.html',import.meta.url),'utf8')  // ↳ Setzt html auf readFileSync(new…
const script=html.match(/<script>([\s\S]*)<\/script>/)[1]  // ↳ Setzt script auf html.match(/<script>([\s\S]*)<\/sc…
const noop=()=>{}  // ↳ Setzt noop auf ()=>{}
class Element {  // ↳ Definiert die Klasse Element
 constructor(id){this.id=id;this.events={};this.style={};this.dataset={};this.innerHTML='';this.clientWidth=1600;this.clientHeight=1000}  // ↳ Ruft constructor auf.
 addEventListener(key,fn){(this.events[key]??=[]).push(fn)}  // ↳ Ruft addEventListener auf.
 fire(type,extra={}){  // ↳ Ruft fire auf.
  const ev={target:this,pointerId:1,button:0,preventDefault:noop,pointerType:'mouse',...extra}  // ↳ Setzt ev auf {target:this,pointerId:1,button:0…
  return (this.events[type]||[]).map(cb=>cb(ev))  // ↳ Liefert (this.events[type]||[]).map(cb=>cb(ev))
 }  // ↳ Ende von Element
 focus(){}  // ↳ Ruft focus auf.
 setPointerCapture(){}  // ↳ Ruft setPointerCapture auf.
 querySelector(){return null}  // ↳ Ruft querySelector auf.
 querySelectorAll(){return []}  // ↳ Ruft querySelectorAll auf.
 appendChild(){}  // ↳ Ruft appendChild auf.
 remove(){}  // ↳ Ruft remove auf.
 click(){}  // ↳ Ruft click auf.
 getContext(){return new Proxy({measureText:()=>({width:42}),createRadialGradient:()=>({addColorStop:noop})},{get:(target,k)=>target[k]||noop})}  // ↳ Ruft getContext auf.
}  // ↳ Ende von Element
const assets=async()=>{  // ↳ Setzt assets auf async()=>{
 if(!process.env.RENDER_TEST)return {}  // ↳ Prüft die Bedingung (!process.env.RENDER_TEST)return {}
 // Optionaler echter Canvas für die lokale Grafikprüfung.
 const {createCanvas,Image}=createRequire(import.meta.url)('@napi-rs/canvas')  // ↳ Ergänzt Element um const…
 const canvas=createCanvas(1600,1000),elm=new Element('farm')  // ↳ Setzt canvas auf createCanvas(1600,1000),elm=new…
 Object.assign(canvas,elm)  // ↳ Ruft Object.assign auf.
 for(const k of ['fire','addEventListener','setPointerCapture','focus'])canvas[k]=Element.prototype[k]  // ↳ Steuert die Schleife mit const k of…
 return {canvas,Image,createCanvas}  // ↳ Liefert {canvas,Image,createCanvas}
}  // ↳ Ende von Element
async function harness(storage=new Map()){  // ↳ Definiert die Funktion harness
 const map={},window=new Element('window'),document=new Element('document'),errors=[]  // ↳ Setzt map auf {},window=new…
 const {canvas,Image,createCanvas}=await assets()  // ↳ Ergänzt harness um const…
 let raf,now=0  // ↳ Ergänzt harness um let raf,now=0
 const get=id=>map[id]??=new Element(id)  // ↳ Setzt get auf id=>map[id]??=new Element(id)
 if(canvas)map.farm=canvas  // ↳ Prüft die Bedingung (canvas)map.farm=canvas
 const canv=get('farm')  // ↳ Setzt canv auf get('farm')
 Object.assign(document,{fonts:{add:noop},getElementById:get,createElement:n=>n==='canvas'&&createCanvas?createCanvas(1,1):new Element(n),body:new Element('body')})  // ↳ Ruft Object.assign auf.
 const sandbox={document,window,Image:Image||class{decode(){}},FontFace:class{load(){}},  // ↳ Setzt sandbox auf {document,window,Image:Image||clas…
  console:{warn:(...a)=>errors.push(a),error:(...a)=>errors.push(a)},localStorage:{getItem:k=>storage.get(k),setItem:(k,v)=>storage.set(k,v)},  // ↳ Legt den Eintrag console fest.
  requestAnimationFrame:fn=>raf=fn,setTimeout:noop,clearTimeout:noop,Blob,URL}  // ↳ Legt den Eintrag requestAnimationFrame fest.
 runInNewContext(script,sandbox)  // ↳ Ruft runInNewContext auf.
 for(let i=0;!raf&&i<300;i++)await new Promise(r=>setTimeout(r,5))  // ↳ Steuert die Schleife mit let i=0;!raf&&i<300;i++)await new…
 assert.deepEqual(errors,[])  // ↳ Prüft die Voraussetzung errors,[])
 assert.equal(get('loading').hidden,true)  // ↳ Prüft die Voraussetzung get('loading').hidden,true)
 const markup=()=>Object.values(map).map(e=>e.innerHTML).join('').replace(/data:image\/[^"]+/g,'')  // ↳ Setzt markup auf ()=>Object.values(map).map(e=>e.in…
 const clicked=action=>{  // ↳ Setzt clicked auf action=>{
  assert(markup().includes('data-do="'+action+'"'),'Nicht vorhandene Aktion '+action)  // ↳ Ruft assert auf.
  const el=new Element('button');el.dataset.do=action  // ↳ Setzt el auf new…
  document.fire('click',{target:{closest:()=>el}})  // ↳ Ruft document.fire auf.
 }  // ↳ Ende von harness
 const frame=(n=1)=>{for(let i=0;i<n;i++)raf(now+=50)}  // ↳ Setzt frame auf (n=1)=>{for(let…
 const point=(x,y)=>({clientX:x,clientY:y})  // ↳ Setzt point auf (x,y)=>({clientX:x,clientY:y})
 const drag=(x,y,x2=x,y2=y)=>{  // ↳ Setzt drag auf (x,y,x2=x,y2=y)=>{
  canv.fire('pointerdown',point(x,y))  // ↳ Ruft canv.fire auf.
  if(x2!==x||y2!==y)canv.fire('pointermove',point(x2,y2))  // ↳ Prüft die Bedingung (x2!==x||y2!==y)canv.fire('pointermove',point(x2…
  canv.fire('pointerup',point(x2,y2))  // ↳ Ruft canv.fire auf.
 }  // ↳ Ende von harness
 const read=()=>{  // ↳ Setzt read auf ()=>{
  window.fire('pagehide')  // ↳ Ruft window.fire auf.
  assert.deepEqual(errors,[])  // ↳ Prüft die Voraussetzung errors,[])
  return unpack(storage.get('bloom.prosper.v1.'+storage.get('bloom.prosper.v1.active'))).state  // ↳ Liefert unpack(storage.get('bloom.prosper.v1.'+storage.g…
 }  // ↳ Ende von harness
 const press=key=>{window.fire('keydown',{key});window.fire('keyup',{key})}  // ↳ Setzt press auf key=>{window.fire('keydown',{key})…
 const check=txt=>assert(markup().includes(txt),'Nicht gefunden: '+txt)  // ↳ Setzt check auf txt=>assert(markup().includes(txt)…
 frame()  // ↳ Ruft frame auf.
 return {frame,read,drag,press,check,click:clicked,get,canv,document,window,errors,storage}  // ↳ Liefert {frame,read,drag,press,check,click:clicked,get,c…
}  // ↳ Ende von harness
test('Start des Offline-Bundles und vollständiger Spielablauf über Eingaben',async()=>{  // ↳ Ruft test auf.
 const {frame,drag,press,click,read,check,storage}=await harness()  // ↳ Ergänzt harness um const…
 check('Sonnenhof');check('Tag 1')  // ↳ Prüft die Voraussetzung 'Sonnenhof');check('Tag 1')
 drag(270,580);frame(42);assert.equal(read().bag.radish[1],1)  // ↳ Ruft drag auf.
 press('i');check('1 einlagern');click('move:bag:radish:1:1');click('open:storage')  // ↳ Ruft press auf.
 check('1 mitnehmen');assert.equal(read().house.radish[1],1)  // ↳ Prüft die Voraussetzung '1…
 click('open:sell');click('sell:radish:1:1');click('open:buy')  // ↳ Ruft click auf.
 click('buy:carrot:1');check('5 im Vorrat')  // ↳ Ruft click auf.
 click('close');press('2');drag(270,641,426,641);frame(35)  // ↳ Ruft click auf.
 assert.equal(read().stats.dug,3)  // ↳ Prüft die Voraussetzung read().stats.dug,3)
 press('3');click('seed:carrot');drag(270,642,426,642);frame(35)  // ↳ Ruft press auf.
 assert.equal(read().stats.sown,3)  // ↳ Prüft die Voraussetzung read().stats.sown,3)
 press('4');drag(270,642,426,642);frame(35)  // ↳ Ruft press auf.
 assert.equal(read().tiles.filter(t=>t.y===642&&t.water).length,3)  // ↳ Prüft die Voraussetzung read().tiles.filter(t=>t.y===642&&t.water).lengt…
 const initial=read().money  // ↳ Setzt initial auf read().money
 for(let day=2;day<=4;day++){  // ↳ Steuert die Schleife mit let day=2;day<=4;day++)
  click('open:end');check('Tag abschließen');click('finish')  // ↳ Ruft click auf.
  check('Tagesbilanz');check('Tag '+day+' beginnen');click('close')  // ↳ Prüft die Voraussetzung 'Tagesbilanz');check('Tag '+day+'…
  assert.equal(read().day,day)  // ↳ Prüft die Voraussetzung read().day,day)
  if(day<4){press('4');drag(270,642,426,642);frame(35)}  // ↳ Prüft die Bedingung (day<4){press('4');drag(270,642,426,642);frame(3…
 }  // ↳ Ende von harness
 press('5');drag(270,642,426,642);frame(35)  // ↳ Ruft press auf.
 assert.equal(read().collection.carrot,3)  // ↳ Prüft die Voraussetzung read().collection.carrot,3)
 assert.equal(read().money,initial)  // ↳ Prüft die Voraussetzung read().money,initial)
 const reloaded=await harness(storage)  // ↳ Setzt reloaded auf await harness(storage)
 assert.equal(reloaded.read().day,4);assert.equal(reloaded.read().collection.carrot,3)  // ↳ Prüft die Voraussetzung reloaded.read().day,4);assert.equal(reloaded.rea…
 assert.equal(reloaded.read().stats.dug,3)  // ↳ Prüft die Voraussetzung reloaded.read().stats.dug,3)
})  // ↳ Ende von harness
test('Steuerung, Bauen, Hühnerstall, Menüs und getrennte Höfe',async()=>{  // ↳ Ruft test auf.
 const {frame,drag,check,click,press,read,get,window,canv,errors}=await harness()  // ↳ Ergänzt harness um const…
 press(' ');const initial=read().minutes;frame(10);assert.equal(read().minutes,initial);press(' ')  // ↳ Ruft press auf.
 window.fire('keydown',{key:'a'});frame(5);window.fire('keyup',{key:'a'});assert(read().player.x<755)  // ↳ Ruft window.fire auf.
 press('2');press('r');drag(867,550,1033,673);frame(70)  // ↳ Ruft press auf.
 assert.equal(read().tiles.filter(t=>t.diag).length,4)  // ↳ Prüft die Voraussetzung read().tiles.filter(t=>t.diag).length,4)
 click('undo');assert.equal(read().tiles.filter(t=>t.diag).length,3)  // ↳ Ruft click auf.
 press('r');press('7');click('build:lamp');drag(426,700);frame(60)  // ↳ Ruft press auf.
 assert.equal(read().money,222)  // ↳ Prüft die Voraussetzung read().money,222)
 press('8');drag(426,700);frame(12);click('undo');assert.equal(read().tiles.at(-1).kind,'lamp')  // ↳ Ruft press auf.
 press('1');drag(1239,640);frame(70);check('Hühnerstall')  // ↳ Ruft press auf.
 click('coop:feed');click('coop:collect');click('coop:pet')  // ↳ Ruft click auf.
 assert.equal(read().bag.egg[1],2);assert.equal(read().chickens.fed,true)  // ↳ Prüft die Voraussetzung read().bag.egg[1],2);assert.equal(read().chicken…
 for(const name of ['guide','plants','calendar','finance','farm','tasks','goals','buy','prices','supply','bag','seeds','storage','settings','help','saves']){  // ↳ Steuert die Schleife mit const name of…
  click('close')  // ↳ Ruft click auf.
  const root={plants:'guide',calendar:'guide',finance:'guide',goals:'tasks',prices:'buy',supply:'buy',seeds:'bag',storage:'bag'}  // ↳ Setzt root auf {plants:'guide',calendar:'guide',f…
  if(root[name])click('open:'+root[name])  // ↳ Prüft die Bedingung (root[name])click('open:'+root[name])
  click('open:'+name)  // ↳ Ruft click auf.
  assert(get('panel').innerHTML.includes('modalName'))  // ↳ Ruft assert auf.
 }  // ↳ Ende von harness
 click('new:2');get('newname').value='Birkenhain';click('commit:2');check('Birkenhain')  // ↳ Ruft click auf.
 assert.equal(read().chickens.fed,false)  // ↳ Prüft die Voraussetzung read().chickens.fed,false)
 click('open:saves');click('load:1');check('Sonnenhof');assert.equal(read().chickens.fed,true)  // ↳ Ruft click auf.
 click('zoom:in');click('zoom:out');canv.fire('wheel',{clientX:500,clientY:500,deltaY:-90});click('zoom:reset')  // ↳ Ruft click auf.
 press('p');assert(get('hud').hidden);press('p');assert(!get('hud').hidden)  // ↳ Ruft press auf.
 assert.deepEqual(errors,[])  // ↳ Prüft die Voraussetzung errors,[])
})  // ↳ Ende von harness
test('Exportformat ist importierbar, falsche Dateien bleiben ohne Wirkung',async()=>{  // ↳ Ruft test auf.
 const {read,get,click,check}=await harness()  // ↳ Ergänzt harness um const {read,get,click,check}=await…
 click('open:saves')  // ↳ Ruft click auf.
 const picker=get('import')  // ↳ Setzt picker auf get('import')
 picker.files=[{size:7,text:async()=>'ungültig'}]  // ↳ Setzt picker.files auf [{size:7,text:async()=>'ungültig'}…
 await Promise.all(picker.fire('change'))  // ↳ Ruft Promise.all auf.
 assert.equal(read().name,'Sonnenhof')  // ↳ Prüft die Voraussetzung read().name,'Sonnenhof')
 picker.files=[{size:4300,text:async()=>pack(newFarm('Importgarten'))}]  // ↳ Setzt picker.files auf [{size:4300,text:async()=>pack(new…
 await Promise.all(picker.fire('change'))  // ↳ Ruft Promise.all auf.
 check('Importgarten')  // ↳ Prüft die Voraussetzung 'Importgarten')
 click('commit:3');assert.equal(read().name,'Importgarten')  // ↳ Ruft click auf.
})  // ↳ Ende von harness
test('HTML ohne Netzquellen enthält alle benötigten Bild- und Schriftdateien',()=>{  // ↳ Ruft test auf.
 assert(!/<script[^>]+src=|<link[^>]+href=|fetch\(|https?:\/\//i.test(html.replace(/<!--[\s\S]*?-->/g,'')))  // ↳ Ruft assert auf.
 assert.equal((html.match(/data:font\/woff;base64/g)||[]).length,2)  // ↳ Prüft die Voraussetzung (html.match(/data:font\/woff;base64/g)||[]).leng…
 assert.equal((html.match(/data:image\/webp;base64/g)||[]).length,58)  // ↳ Prüft die Voraussetzung (html.match(/data:image\/webp;base64/g)||[]).len…
})  // ↳ Ende von harness
test('Frei platziertes Beet, Warteschlange und Tagesabschluss',async()=>{  // ↳ Ruft test auf.
 const {press,drag,frame,read,click,check}=await harness()  // ↳ Ergänzt harness um const…
 press('2');press('g')  // ↳ Ruft press auf.
 drag(450,689)  // ↳ Ruft drag auf.
 click('open:end');click('finish')  // ↳ Ruft click auf.
 frame(46)  // ↳ Ruft frame auf.
 check('Tagesbilanz')  // ↳ Prüft die Voraussetzung 'Tagesbilanz')
 const s=read()  // ↳ Setzt s auf read()
 assert.equal(s.day,2)  // ↳ Prüft die Voraussetzung s.day,2)
 assert(s.tiles.some(t=>t.x===450&&t.y===689))  // ↳ Ruft assert auf.
})  // ↳ Ende von harness
test('Einstellungen, Jahreszeiten, Profilname und Regen im Paket',async()=>{  // ↳ Ruft test auf.
 const {get,click,read,frame,check}=await harness()  // ↳ Ergänzt harness um const…
 click('open:settings')  // ↳ Ruft click auf.
 const el=get('panel')  // ↳ Setzt el auf get('panel')
 el.fire('change',{target:{dataset:{option:'length'},value:'7'}})  // ↳ Ruft el.fire auf.
 el.fire('change',{target:{dataset:{option:'market'},checked:false}})  // ↳ Ruft el.fire auf.
 assert.equal(read().options.length,7)  // ↳ Prüft die Voraussetzung read().options.length,7)
 assert.equal(read().options.market,false)  // ↳ Prüft die Voraussetzung read().options.market,false)
 click('close');click('open:farm')  // ↳ Ruft click auf.
 get('farmname').value='Rose & Oskar <3'  // ↳ Ruft get auf.
 click('rename');check('Rose &amp; Oskar &lt;3');click('close')  // ↳ Ruft click auf.
 for(let i=0;i<32;i++){  // ↳ Steuert die Schleife mit let i=0;i<32;i++)
  click('open:end');click('finish');click('close');frame(1)  // ↳ Ruft click auf.
 }  // ↳ Ende von harness
 assert.equal(read().day,33)  // ↳ Prüft die Voraussetzung read().day,33)
 assert.equal(read().reports.length,32)  // ↳ Prüft die Voraussetzung read().reports.length,32)
 check('Jahr 2')  // ↳ Prüft die Voraussetzung 'Jahr 2')
})  // ↳ Ende von harness
test('Skalierung berücksichtigt geänderte Fenstergröße und Kamera',async()=>{  // ↳ Ruft test auf.
 const {canv,window,frame,drag,read,click}=await harness()  // ↳ Ergänzt harness um const…
 canv.clientWidth=1280;canv.clientHeight=720;window.fire('resize')  // ↳ Setzt canv.clientWidth auf 1280;canv.clientHeight=720;window.…
 click('zoom:reset')  // ↳ Ruft click auf.
 drag(270*.8,360+84*.8);frame(50)  // ↳ Ruft drag auf.
 assert.equal(read().bag.radish[1],1)  // ↳ Prüft die Voraussetzung read().bag.radish[1],1)
 canv.clientWidth=420;canv.clientHeight=840;window.fire('resize')  // ↳ Setzt canv.clientWidth auf 420;canv.clientHeight=840;window.f…
 click('zoom:reset');frame(1);click('open:buy');click('close')  // ↳ Ruft click auf.
})  // ↳ Ende von harness
test('Fläche mit Vorschau, Verschieben per Maus, Tastatur, Abbruch und Rücknahme',async()=>{  // ↳ Ruft test auf.
 const {press,click,check,drag,frame,read,canv,window}=await harness()  // ↳ Ergänzt harness um const…
 press('2');press('f');check('Rechteck ziehen')  // ↳ Ruft press auf.
 canv.fire('pointerdown',{clientX:270,clientY:642})  // ↳ Ruft canv.fire auf.
 canv.fire('pointermove',{clientX:426,clientY:700});frame()  // ↳ Ruft canv.fire auf.
 canv.fire('pointerup',{clientX:426,clientY:700});frame(86)  // ↳ Ruft canv.fire auf.
 assert.equal(read().stats.dug,6)  // ↳ Prüft die Voraussetzung read().stats.dug,6)
 press('v');drag(255,630,435,710);check('6 gewählt')  // ↳ Ruft press auf.
 canv.fire('pointermove',{clientX:711,clientY:505});frame()  // ↳ Ruft canv.fire auf.
 drag(711,505);assert.equal(read().tiles.filter(t=>t.kind==='bed'&&t.x===270&&t.y>=642).length,2)  // ↳ Ruft drag auf.
 check('6 gewählt');press('Escape')  // ↳ Prüft die Voraussetzung '6 gewählt');press('Escape')
 press('7');click('tool:relocate')  // ↳ Ruft press auf.
 drag(260,630,435,710);check('6 gewählt')  // ↳ Ruft drag auf.
 press('ArrowRight');frame();press('Enter')  // ↳ Ruft press auf.
 assert.equal(read().tiles.filter(t=>t.kind==='bed'&&t.x===270&&t.y>=642).length,0)  // ↳ Prüft die Voraussetzung read().tiles.filter(t=>t.kind==='bed'&&t.x===270…
 window.fire('keydown',{key:'z',ctrlKey:true})  // ↳ Ruft window.fire auf.
 assert.equal(read().tiles.filter(t=>t.kind==='bed'&&t.x===270&&t.y>=642).length,2)  // ↳ Prüft die Voraussetzung read().tiles.filter(t=>t.kind==='bed'&&t.x===270…
 press('v');drag(504,584);click('grid');drag(565,688)  // ↳ Ruft press auf.
 assert.equal(read().tiles[13].x,565);assert.equal(read().tiles[13].y,688)  // ↳ Prüft die Voraussetzung read().tiles[13].x,565);assert.equal(read().tile…
 click('undo');assert.equal(read().tiles[13].x,504)  // ↳ Ruft click auf.
})  // ↳ Ende von harness
test('Bodenkarte, Sortenvormerkung, Neustart und echte Aussaat auf dem ausgewählten Beet',async()=>{  // ↳ Ruft test auf.
 const {click,press,drag,check,frame,read,storage}=await harness()  // ↳ Ergänzt harness um const…
 press('n');frame();click('layer:nutrients');frame()  // ↳ Ruft press auf.
 drag(504,584);check('Beet 14');check('Stickstoff')  // ↳ Ruft drag auf.
 click('plan:14:carrot');check('Jetzt säen')  // ↳ Ruft click auf.
 assert.equal(read().seeds.carrot,4);assert.equal(read().tiles[13].plan,'carrot')  // ↳ Prüft die Voraussetzung read().seeds.carrot,4);assert.equal(read().tiles…
 click('tool:soil');click('layer:plan');frame()  // ↳ Ruft click auf.
 const game=await harness(storage)  // ↳ Setzt game auf await harness(storage)
 game.press('b');game.click('open:soil');game.check('Vorgemerkt · Möhre')  // ↳ Ruft game.press auf.
 game.click('sow:14');game.frame(48)  // ↳ Ruft game.click auf.
 const t=game.read().tiles[13]  // ↳ Setzt t auf game.read().tiles[13]
 assert.equal(t.crop,'carrot');assert.equal(t.plan,'');assert.equal(game.read().seeds.carrot,3)  // ↳ Prüft die Voraussetzung t.crop,'carrot');assert.equal(t.plan,'');assert.…
 game.press('n');game.drag(504,584);game.check('Wasserbedarf 45')  // ↳ Ruft game.press auf.
 game.click('bed:15');game.check('Beet 15');game.click('close')  // ↳ Ruft game.click auf.
 game.press('e');game.click('finish');game.check('Tagesbilanz')  // ↳ Ruft game.press auf.
})  // ↳ Ende von harness
test('Einkochküche im Paket von der Ernte bis zum Verkauf nach dem Wiederöffnen',async()=>{  // ↳ Ruft test auf.
 const {press,click,check,drag,frame,read,storage}=await harness()  // ↳ Ergänzt harness um const…
 press('5');drag(270,468,348,468);frame(65)  // ↳ Ruft press auf.
 assert.equal(read().bag.tomato[1],4)  // ↳ Prüft die Voraussetzung read().bag.tomato[1],4)
 press('k');click('buy:kitchen:1');check('Tomatensoße')  // ↳ Ruft press auf.
 click('cook:sauce:1');check('Kocht');assert.equal(read().money,156)  // ↳ Ruft click auf.
 assert.equal(read().bag.tomato[1],1)  // ↳ Prüft die Voraussetzung read().bag.tomato[1],1)
 const game=await harness(storage)  // ↳ Setzt game auf await harness(storage)
 game.press('e');game.check('Morgen ist ein Glas fertig.')  // ↳ Ruft game.press auf.
 game.click('finish');game.check('In der Küche fertig')  // ↳ Ruft game.click auf.
 game.click('close');game.press('i');game.click('open:kitchen');game.check('Abholbereit')  // ↳ Ruft game.click auf.
 const id=game.read().kitchen[0].id  // ↳ Setzt id auf game.read().kitchen[0].id
 game.click('jar:'+id);game.click('open:sell')  // ↳ Ruft game.click auf.
 game.click('sell:sauce:1:1')  // ↳ Ruft game.click auf.
 const saved=game.read()  // ↳ Setzt saved auf game.read()
 assert.equal(saved.kitchen.length,0);assert.equal(saved.log.sales.sauce,1)  // ↳ Prüft die Voraussetzung saved.kitchen.length,0);assert.equal(saved.log.s…
 assert(saved.money>156);assert.equal(saved.reports[0].minus,94)  // ↳ Ruft assert auf.
})  // ↳ Ende von harness
test('Touch-Geste bricht die angefangene Auswahl ab. Fotomodus verändert keine Beete.',async()=>{  // ↳ Ruft test auf.
 const {canv,read,frame,click,press,drag}=await harness()  // ↳ Ergänzt harness um const…
 const touch=(type,pointerId,clientX,clientY)=>canv.fire('pointer'+type,{pointerType:'touch',pointerId,clientX,clientY})  // ↳ Setzt touch auf (type,pointerId,clientX,clientY)=>…
 press('2');click('area')  // ↳ Ruft press auf.
 touch('down',1,270,642);touch('move',1,350,700);frame()  // ↳ Ruft touch auf.
 touch('down',2,560,632);touch('move',2,690,635)  // ↳ Ruft touch auf.
 touch('up',2,690,635);touch('up',1,350,700);frame(30)  // ↳ Ruft touch auf.
 assert.equal(read().stats.dug,0)  // ↳ Prüft die Voraussetzung read().stats.dug,0)
 click('zoom:reset');press('p');drag(270,642);frame(12);press('p')  // ↳ Ruft click auf.
 assert.equal(read().stats.dug,0)  // ↳ Prüft die Voraussetzung read().stats.dug,0)
 touch('down',1,270,642);touch('move',1,350,700);touch('up',1,350,700);frame(72)  // ↳ Ruft touch auf.
 assert.equal(read().stats.dug,4)  // ↳ Prüft die Voraussetzung read().stats.dug,4)
})  // ↳ Ende von harness
test('Originaldatei aus 0.1.0 über das Importmenü einlesen und mit alter Spielregel fortsetzen',async()=>{  // ↳ Ruft test auf.
 const {press,click,get,check,read,frame}=await harness()  // ↳ Ergänzt harness um const…
 const raw=readFileSync(new URL('./fixtures/0.1.0.json',import.meta.url),'utf8')  // ↳ Setzt raw auf readFileSync(new…
 press('F2');const file=get('import')  // ↳ Ruft press auf.
 file.files=[{size:raw.length,text:async()=>raw}]  // ↳ Setzt file.files auf [{size:raw.length,text:async()=>ra…
 await Promise.all(file.fire('change'));check('Apfelhain · 0.1.0')  // ↳ Ruft Promise.all auf.
 click('commit:2');assert.equal(read().money,283)  // ↳ Ruft click auf.
 press('n');frame();assert(!get('tray').innerHTML.includes('layer:nutrients'))  // ↳ Ruft press auf.
 click('open:settings')  // ↳ Ruft click auf.
 const el=get('panel')  // ↳ Setzt el auf get('panel')
 for(const option of ['nutrients','reserve'])el.fire('change',{target:{dataset:{option},checked:true}})  // ↳ Steuert die Schleife mit const option of…
 click('close');press('n');click('layer:nutrients');frame();assert.equal(read().options.reserve,true)  // ↳ Ruft click auf.
})  // ↳ Ende von harness
