// Eingabetest am ausgelieferten Skript, mit einer kleinen DOM-Attrappe.
// Keine Aussagen über Layout, Browserberechtigungen oder echte Maus-Hitboxen.
import {readFileSync} from 'node:fs'
import {runInNewContext} from 'node:vm'
import {test} from 'node:test'
import assert from 'node:assert/strict'
import {unpack,pack} from '../src/saves.mjs'
import {newFarm} from '../src/sim.mjs'
import {createRequire} from 'node:module'

const html=readFileSync(new URL('../Bloom-Prosper.html',import.meta.url),'utf8')
const script=html.match(/<script>([\s\S]*)<\/script>/)[1]
const noop=()=>{}
class Element {
 constructor(id){this.id=id;this.events={};this.style={};this.dataset={};this.innerHTML='';this.clientWidth=1600;this.clientHeight=1000}
 addEventListener(key,fn){(this.events[key]??=[]).push(fn)}
 fire(type,extra={}){
  const ev={target:this,pointerId:1,button:0,preventDefault:noop,pointerType:'mouse',...extra}
  return (this.events[type]||[]).map(cb=>cb(ev))
 }
 focus(){}
 setPointerCapture(){}
 querySelector(){return null}
 querySelectorAll(){return []}
 appendChild(){}
 remove(){}
 click(){}
 getContext(){return new Proxy({measureText:()=>({width:42}),createRadialGradient:()=>({addColorStop:noop})},{get:(target,k)=>target[k]||noop})}
}
const assets=async()=>{
 if(!process.env.RENDER_TEST)return {}
 // Optionaler echter Canvas für die lokale Grafikprüfung.
 const {createCanvas,Image}=createRequire(import.meta.url)('@napi-rs/canvas')
 const canvas=createCanvas(1600,1000),elm=new Element('farm')
 Object.assign(canvas,elm)
 for(const k of ['fire','addEventListener','setPointerCapture','focus'])canvas[k]=Element.prototype[k]
 return {canvas,Image,createCanvas}
}
async function harness(storage=new Map()){
 const map={},window=new Element('window'),document=new Element('document'),errors=[]
 const {canvas,Image,createCanvas}=await assets()
 let raf,now=0
 const get=id=>map[id]??=new Element(id)
 if(canvas)map.farm=canvas
 const canv=get('farm')
 Object.assign(document,{fonts:{add:noop},getElementById:get,createElement:n=>n==='canvas'&&createCanvas?createCanvas(1,1):new Element(n),body:new Element('body')})
 const sandbox={document,window,Image:Image||class{decode(){}},FontFace:class{load(){}},
  console:{warn:(...a)=>errors.push(a),error:(...a)=>errors.push(a)},localStorage:{getItem:k=>storage.get(k),setItem:(k,v)=>storage.set(k,v)},
  requestAnimationFrame:fn=>raf=fn,setTimeout:noop,clearTimeout:noop,Blob,URL}
 runInNewContext(script,sandbox)
 for(let i=0;!raf&&i<300;i++)await new Promise(r=>setTimeout(r,5))
 assert.deepEqual(errors,[])
 assert.equal(get('loading').hidden,true)
 const markup=()=>Object.values(map).map(e=>e.innerHTML).join('').replace(/data:image\/[^"]+/g,'')
 const clicked=action=>{
  assert(markup().includes('data-do="'+action+'"'),'Nicht vorhandene Aktion '+action)
  const el=new Element('button');el.dataset.do=action
  document.fire('click',{target:{closest:()=>el}})
 }
 const frame=(n=1)=>{for(let i=0;i<n;i++)raf(now+=50)}
 const point=(x,y)=>({clientX:x,clientY:y})
 const drag=(x,y,x2=x,y2=y)=>{
  canv.fire('pointerdown',point(x,y))
  if(x2!==x||y2!==y)canv.fire('pointermove',point(x2,y2))
  canv.fire('pointerup',point(x2,y2))
 }
 const read=()=>{
  window.fire('pagehide')
  assert.deepEqual(errors,[])
  return unpack(storage.get('bloom.prosper.v1.'+storage.get('bloom.prosper.v1.active'))).state
 }
 const press=key=>{window.fire('keydown',{key});window.fire('keyup',{key})}
 const check=txt=>assert(markup().includes(txt),'Nicht gefunden: '+txt)
 frame()
 return {frame,read,drag,press,check,click:clicked,get,canv,document,window,errors,storage}
}
test('Start des Offline-Bundles und vollständiger Spielablauf über Eingaben',async()=>{
 const {frame,drag,press,click,read,check,storage}=await harness()
 check('Sonnenhof');check('Tag 1')
 drag(270,580);frame(42);assert.equal(read().bag.radish[1],1)
 press('i');check('1 einlagern');click('move:bag:radish:1:1');click('open:storage')
 check('1 mitnehmen');assert.equal(read().house.radish[1],1)
 click('open:sell');click('sell:radish:1:1');click('open:buy')
 click('buy:carrot:1');check('5 im Vorrat')
 click('close');press('2');drag(270,641,426,641);frame(35)
 assert.equal(read().stats.dug,3)
 press('3');click('seed:carrot');drag(270,642,426,642);frame(35)
 assert.equal(read().stats.sown,3)
 press('4');drag(270,642,426,642);frame(35)
 assert.equal(read().tiles.filter(t=>t.y===642&&t.water).length,3)
 const initial=read().money
 for(let day=2;day<=4;day++){
  click('open:end');check('Tag abschließen');click('finish')
  check('Tagesbilanz');check('Tag '+day+' beginnen');click('close')
  assert.equal(read().day,day)
  if(day<4){press('4');drag(270,642,426,642);frame(35)}
 }
 press('5');drag(270,642,426,642);frame(35)
 assert.equal(read().collection.carrot,3)
 assert.equal(read().money,initial)
 const reloaded=await harness(storage)
 assert.equal(reloaded.read().day,4);assert.equal(reloaded.read().collection.carrot,3)
 assert.equal(reloaded.read().stats.dug,3)
})
test('Steuerung, Bauen, Hühnerstall, Menüs und getrennte Höfe',async()=>{
 const {frame,drag,check,click,press,read,get,window,canv,errors}=await harness()
 press(' ');const initial=read().minutes;frame(10);assert.equal(read().minutes,initial);press(' ')
 window.fire('keydown',{key:'a'});frame(5);window.fire('keyup',{key:'a'});assert(read().player.x<755)
 press('2');press('r');drag(867,550,1033,673);frame(70)
 assert.equal(read().tiles.filter(t=>t.diag).length,4)
 click('undo');assert.equal(read().tiles.filter(t=>t.diag).length,3)
 press('r');press('7');click('build:lamp');drag(426,700);frame(60)
 assert.equal(read().money,222)
 press('8');drag(426,700);frame(12);click('undo');assert.equal(read().tiles.at(-1).kind,'lamp')
 press('1');drag(1239,640);frame(70);check('Hühnerstall')
 click('coop:feed');click('coop:collect');click('coop:pet')
 assert.equal(read().bag.egg[1],2);assert.equal(read().chickens.fed,true)
 for(const name of ['guide','plants','calendar','finance','farm','tasks','goals','buy','prices','supply','bag','seeds','storage','settings','help','saves']){
  click('close')
  const root={plants:'guide',calendar:'guide',finance:'guide',goals:'tasks',prices:'buy',supply:'buy',seeds:'bag',storage:'bag'}
  if(root[name])click('open:'+root[name])
  click('open:'+name)
  assert(get('panel').innerHTML.includes('modalName'))
 }
 click('new:2');get('newname').value='Birkenhain';click('commit:2');check('Birkenhain')
 assert.equal(read().chickens.fed,false)
 click('open:saves');click('load:1');check('Sonnenhof');assert.equal(read().chickens.fed,true)
 click('zoom:in');click('zoom:out');canv.fire('wheel',{clientX:500,clientY:500,deltaY:-90});click('zoom:reset')
 press('p');assert(get('hud').hidden);press('p');assert(!get('hud').hidden)
 assert.deepEqual(errors,[])
})
test('Exportformat ist importierbar, falsche Dateien bleiben ohne Wirkung',async()=>{
 const {read,get,click,check}=await harness()
 click('open:saves')
 const picker=get('import')
 picker.files=[{size:7,text:async()=>'ungültig'}]
 await Promise.all(picker.fire('change'))
 assert.equal(read().name,'Sonnenhof')
 picker.files=[{size:4300,text:async()=>pack(newFarm('Importgarten'))}]
 await Promise.all(picker.fire('change'))
 check('Importgarten')
 click('commit:3');assert.equal(read().name,'Importgarten')
})
test('HTML ohne Netzquellen enthält alle benötigten Bild- und Schriftdateien',()=>{
 assert(!/<script[^>]+src=|<link[^>]+href=|fetch\(|https?:\/\//i.test(html.replace(/<!--[\s\S]*?-->/g,'')))
 assert.equal((html.match(/data:font\/woff;base64/g)||[]).length,2)
 assert.equal((html.match(/data:image\/webp;base64/g)||[]).length,58)
})
test('Frei platziertes Beet, Warteschlange und Tagesabschluss',async()=>{
 const {press,drag,frame,read,click,check}=await harness()
 press('2');press('g')
 drag(450,689)
 click('open:end');click('finish')
 frame(46)
 check('Tagesbilanz')
 const s=read()
 assert.equal(s.day,2)
 assert(s.tiles.some(t=>t.x===450&&t.y===689))
})
test('Einstellungen, Jahreszeiten, Profilname und Regen im Paket',async()=>{
 const {get,click,read,frame,check}=await harness()
 click('open:settings')
 const el=get('panel')
 el.fire('change',{target:{dataset:{option:'length'},value:'7'}})
 el.fire('change',{target:{dataset:{option:'market'},checked:false}})
 assert.equal(read().options.length,7)
 assert.equal(read().options.market,false)
 click('close');click('open:farm')
 get('farmname').value='Rose & Oskar <3'
 click('rename');check('Rose &amp; Oskar &lt;3');click('close')
 for(let i=0;i<32;i++){
  click('open:end');click('finish');click('close');frame(1)
 }
 assert.equal(read().day,33)
 assert.equal(read().reports.length,32)
 check('Jahr 2')
})
test('Skalierung berücksichtigt geänderte Fenstergröße und Kamera',async()=>{
 const {canv,window,frame,drag,read,click}=await harness()
 canv.clientWidth=1280;canv.clientHeight=720;window.fire('resize')
 click('zoom:reset')
 drag(270*.8,360+84*.8);frame(50)
 assert.equal(read().bag.radish[1],1)
 canv.clientWidth=420;canv.clientHeight=840;window.fire('resize')
 click('zoom:reset');frame(1);click('open:buy');click('close')
})
test('Fläche mit Vorschau, Verschieben per Maus, Tastatur, Abbruch und Rücknahme',async()=>{
 const {press,click,check,drag,frame,read,canv,window}=await harness()
 press('2');press('f');check('Rechteck ziehen')
 canv.fire('pointerdown',{clientX:270,clientY:642})
 canv.fire('pointermove',{clientX:426,clientY:700});frame()
 canv.fire('pointerup',{clientX:426,clientY:700});frame(86)
 assert.equal(read().stats.dug,6)
 press('v');drag(255,630,435,710);check('6 gewählt')
 canv.fire('pointermove',{clientX:711,clientY:505});frame()
 drag(711,505);assert.equal(read().tiles.filter(t=>t.kind==='bed'&&t.x===270&&t.y>=642).length,2)
 check('6 gewählt');press('Escape')
 press('7');click('tool:relocate')
 drag(260,630,435,710);check('6 gewählt')
 press('ArrowRight');frame();press('Enter')
 assert.equal(read().tiles.filter(t=>t.kind==='bed'&&t.x===270&&t.y>=642).length,0)
 window.fire('keydown',{key:'z',ctrlKey:true})
 assert.equal(read().tiles.filter(t=>t.kind==='bed'&&t.x===270&&t.y>=642).length,2)
 press('v');drag(504,584);click('grid');drag(565,688)
 assert.equal(read().tiles[13].x,565);assert.equal(read().tiles[13].y,688)
 click('undo');assert.equal(read().tiles[13].x,504)
})
test('Bodenkarte, Sortenvormerkung, Neustart und echte Aussaat auf dem ausgewählten Beet',async()=>{
 const {click,press,drag,check,frame,read,storage}=await harness()
 press('n');frame();click('layer:nutrients');frame()
 drag(504,584);check('Beet 14');check('Stickstoff')
 click('plan:14:carrot');check('Jetzt säen')
 assert.equal(read().seeds.carrot,4);assert.equal(read().tiles[13].plan,'carrot')
 click('tool:soil');click('layer:plan');frame()
 const game=await harness(storage)
 game.press('b');game.click('open:soil');game.check('Vorgemerkt · Möhre')
 game.click('sow:14');game.frame(48)
 const t=game.read().tiles[13]
 assert.equal(t.crop,'carrot');assert.equal(t.plan,'');assert.equal(game.read().seeds.carrot,3)
 game.press('n');game.drag(504,584);game.check('Wasserbedarf 45')
 game.click('bed:15');game.check('Beet 15');game.click('close')
 game.press('e');game.click('finish');game.check('Tagesbilanz')
})
test('Einkochküche im Paket von der Ernte bis zum Verkauf nach dem Wiederöffnen',async()=>{
 const {press,click,check,drag,frame,read,storage}=await harness()
 press('5');drag(270,468,348,468);frame(65)
 assert.equal(read().bag.tomato[1],4)
 press('k');click('buy:kitchen:1');check('Tomatensoße')
 click('cook:sauce:1');check('Kocht');assert.equal(read().money,156)
 assert.equal(read().bag.tomato[1],1)
 const game=await harness(storage)
 game.press('e');game.check('Morgen ist ein Glas fertig.')
 game.click('finish');game.check('In der Küche fertig')
 game.click('close');game.press('i');game.click('open:kitchen');game.check('Abholbereit')
 const id=game.read().kitchen[0].id
 game.click('jar:'+id);game.click('open:sell')
 game.click('sell:sauce:1:1')
 const saved=game.read()
 assert.equal(saved.kitchen.length,0);assert.equal(saved.log.sales.sauce,1)
 assert(saved.money>156);assert.equal(saved.reports[0].minus,94)
})
test('Touch-Geste bricht die angefangene Auswahl ab. Fotomodus verändert keine Beete.',async()=>{
 const {canv,read,frame,click,press,drag}=await harness()
 const touch=(type,pointerId,clientX,clientY)=>canv.fire('pointer'+type,{pointerType:'touch',pointerId,clientX,clientY})
 press('2');click('area')
 touch('down',1,270,642);touch('move',1,350,700);frame()
 touch('down',2,560,632);touch('move',2,690,635)
 touch('up',2,690,635);touch('up',1,350,700);frame(30)
 assert.equal(read().stats.dug,0)
 click('zoom:reset');press('p');drag(270,642);frame(12);press('p')
 assert.equal(read().stats.dug,0)
 touch('down',1,270,642);touch('move',1,350,700);touch('up',1,350,700);frame(72)
 assert.equal(read().stats.dug,4)
})
test('Originaldatei aus 0.1.0 über das Importmenü einlesen und mit alter Spielregel fortsetzen',async()=>{
 const {press,click,get,check,read,frame}=await harness()
 const raw=readFileSync(new URL('./fixtures/0.1.0.json',import.meta.url),'utf8')
 press('F2');const file=get('import')
 file.files=[{size:raw.length,text:async()=>raw}]
 await Promise.all(file.fire('change'));check('Apfelhain · 0.1.0')
 click('commit:2');assert.equal(read().money,283)
 press('n');frame();assert(!get('tray').innerHTML.includes('layer:nutrients'))
 click('open:settings')
 const el=get('panel')
 for(const option of ['nutrients','reserve'])el.fire('change',{target:{dataset:{option},checked:true}})
 click('close');press('n');click('layer:nutrients');frame();assert.equal(read().options.reserve,true)
})
