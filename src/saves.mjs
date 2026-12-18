import {CROPS,GOODS,DECOR,INTRO,DEFAULTS,WEATHER,SCHEMA,RECIPES,KITCHEN_SLOTS} from './data.mjs'  // ↳ Bindet {CROPS,GOODS,DECOR,INTRO,DEFAULTS,WEATHER,SCHEMA… ein.
import {newFarm,free} from './sim.mjs'  // ↳ Bindet {newFarm,free} from './sim.mjs' ein.
import {onLawn,overlap} from './world.mjs'  // ↳ Bindet {onLawn,overlap} from './world.mjs' ein.
import {freshSoil,ELEMENTS} from './soil.mjs'  // ↳ Bindet {freshSoil,ELEMENTS} from './soil.mjs' ein.
const own=(o,k)=>Object.hasOwn(o,k)  // ↳ Setzt own auf (o,k)=>Object.hasOwn(o,k)
const entries=Object.entries  // ↳ Setzt entries auf Object.entries
function check(value) {if(!value)throw Error('Der Spielstand ist beschädigt oder unvollständig.')}  // ↳ Definiert die Funktion check
function number(n,max=1e12){return Number.isSafeInteger(n)&&n>=0&&n<=max}  // ↳ Definiert die Funktion number
const record=o=>o&&typeof o==='object'&&!Array.isArray(o)  // ↳ Setzt record auf o=>o&&typeof…
const real=(n,max)=>Number.isFinite(n)&&n>=0&&n<=max  // ↳ Setzt real auf (n,max)=>Number.isFinite(n)&&n>=0&…
function list(a,max){return Array.isArray(a)&&a.length<=max}  // ↳ Definiert die Funktion list
function digitMap(o,base){  // ↳ Definiert die Funktion digitMap
 check(record(o)&&Object.keys(base).every(k=>number(o[k]))&&entries(o).every(([k,n])=>own(base,k)&&number(n)))  // ↳ Prüft die Voraussetzung record(o)&&Object.keys(base).every(k=>number(o[k…
}  // ↳ Ende von digitMap
// Schema 1 war der interne Prototyp ohne Chronik-Summen und Komfortoptionen.
function migrate(s){  // ↳ Definiert die Funktion migrate
 if(s.schema===1){  // ↳ Prüft die Bedingung (s.schema===1)
  s.options={...DEFAULTS,...s.options}  // ↳ Setzt s.options auf {...DEFAULTS,...s.options}
  s.record??={profit:0,gain:0,cost:0}  // ↳ Ergänzt migrate um s.record??={profit:0,gain:0,cost:0}
  s.dailySeed??=false  // ↳ Ergänzt migrate um s.dailySeed??=false
  s.undo??=[]  // ↳ Ergänzt migrate um s.undo??=[]
  s.schema=2  // ↳ Setzt s.schema auf 2
 }  // ↳ Ende von migrate
 if(s.schema===2){  // ↳ Prüft die Bedingung (s.schema===2)
  // Alte Höfe behalten den bisherigen Gießrhythmus und die Qualitätsregeln.
  s.options.nutrients=false  // ↳ Setzt s.options.nutrients auf false
  s.options.reserve=false  // ↳ Setzt s.options.reserve auf false
  const init=t=>{  // ↳ Setzt init auf t=>{
   if(t.kind==='bed'){t.soil=freshSoil();t.plan=''}  // ↳ Prüft die Bedingung (t.kind==='bed'){t.soil=freshSoil();t.plan=''}
  }  // ↳ Ende von migrate
  s.tiles.forEach(init)  // ↳ Ruft s.tiles.forEach auf.
  for(const u of s.undo)if(u.removed)init(u.removed)  // ↳ Steuert die Schleife mit const u of s.undo)if(u.removed)init(u.removed)
  s.up.kitchen=0;s.kitchen=[]  // ↳ Setzt s.up.kitchen auf 0;s.kitchen=[]
  s.log.made={}  // ↳ Setzt s.log.made auf {}
  for(const r of s.reports)r.log.made={}  // ↳ Steuert die Schleife mit const r of s.reports)r.log.made={}
  for(const k in RECIPES){  // ↳ Steuert die Schleife mit const k in RECIPES)
   s.bag[k]=[0,0,0];s.house[k]=[0,0,0]  // ↳ Setzt s.bag[k] auf [0,0,0];s.house[k]=[0,0,0]
   s.market[k]={supply:0,interest:1,history:[]}  // ↳ Setzt s.market[k] auf {supply:0,interest:1,history:[]}
   for(const r of s.reports)r.delta[k]=0  // ↳ Steuert die Schleife mit const r of s.reports)r.delta[k]=0
  }  // ↳ Ende von migrate
  s.schema=3  // ↳ Setzt s.schema auf 3
 }  // ↳ Ende von migrate
 if(s.schema!==SCHEMA)throw Error('Diese Spielstand-Version wird nicht unterstützt.')  // ↳ Prüft die Bedingung (s.schema!==SCHEMA)throw Error('Diese…
 return s  // ↳ Liefert s
}  // ↳ Ende von migrate
function validateLog(l){  // ↳ Definiert die Funktion validateLog
 check(record(l)&&list(l.grades,3)&&l.grades.length===3&&l.grades.every(n=>number(n)))  // ↳ Prüft die Voraussetzung record(l)&&list(l.grades,3)&&l.grades.length===3…
 for(const k of ['income','expense','harvest','sales']){  // ↳ Steuert die Schleife mit const k of…
  check(record(l[k])&&entries(l[k]).every(([id,n])=>number(n)&&(k==='income'||k==='expense'?/^[A-Za-zäöüÄÖÜß ]{1,32}$/.test(id):own(GOODS,id))))  // ↳ Prüft die Voraussetzung record(l[k])&&entries(l[k]).every(([id,n])=>numb…
 }  // ↳ Ende von validateLog
 check(number(l.grown)&&number(l.eggs)&&list(l.events,24)&&l.events.every(e=>typeof e==='string'&&e.length<300))  // ↳ Prüft die Voraussetzung number(l.grown)&&number(l.eggs)&&list(l.events,2…
 check(record(l.made)&&entries(l.made).length<=1&&entries(l.made).every(([k,n])=>own(RECIPES,k)&&n===1))  // ↳ Prüft die Voraussetzung record(l.made)&&entries(l.made).length<=1&&entri…
}  // ↳ Ende von validateLog
function tile(t,limit){  // ↳ Definiert die Funktion tile
 check(number(t.id,limit)&&t.id>0&&typeof t.diag==='boolean'&&real(t.x,1600)&&real(t.y,1000)&&onLawn(t))  // ↳ Prüft die Voraussetzung number(t.id,limit)&&t.id>0&&typeof…
 if(t.kind==='bed'){  // ↳ Prüft die Bedingung (t.kind==='bed')
  check((t.crop===''||own(CROPS,t.crop))&&(t.last===''||own(CROPS,t.last)))  // ↳ Prüft die Voraussetzung (t.crop===''||own(CROPS,t.crop))&&(t.last===''||…
  check(number(t.age,CROPS[t.crop]?.days||0)&&number(t.care,6)&&number(t.round,3))  // ↳ Prüft die Voraussetzung number(t.age,CROPS[t.crop]?.days||0)&&number(t.c…
  for(const k of ['water','feed','weed'])check(typeof t[k]==='boolean')  // ↳ Steuert die Schleife mit const k of ['water','feed','weed'])check(typeof…
  check(t.plan===''||own(CROPS,t.plan))  // ↳ Prüft die Voraussetzung t.plan===''||own(CROPS,t.plan))
  check(record(t.soil)&&[...ELEMENTS,'moisture'].every(k=>number(t.soil[k],100))&&typeof t.soil.deficit==='boolean')  // ↳ Prüft die Voraussetzung record(t.soil)&&[...ELEMENTS,'moisture'].every(k…
 }else check(own(DECOR,t.kind))  // ↳ Wechselt zum Alternativzweig.
}  // ↳ Ende von tile
export function validate(s){  // ↳ Definiert die Funktion validate
 const ref=newFarm()  // ↳ Setzt ref auf newFarm()
 check(record(s)&&s.schema===SCHEMA&&typeof s.name==='string'&&s.name.trim().length>0&&s.name.length<=28)  // ↳ Prüft die Voraussetzung record(s)&&s.schema===SCHEMA&&typeof…
 for(const k of ['rng','money','day','calendar','xp','fame','next'])check(number(s[k]))  // ↳ Steuert die Schleife mit const k of…
 check(s.day>0&&s.next>0&&real(s.minutes,1439)&&own(WEATHER,s.weather)&&own(WEATHER,s.forecast)&&number(s.health,100))  // ↳ Prüft die Voraussetzung s.day>0&&s.next>0&&real(s.minutes,1439)&&own(WEA…
 check(record(s.player)&&real(s.player.x,1600)&&real(s.player.y,1000)&&number(s.player.face,2)&&typeof s.player.left==='boolean')  // ↳ Prüft die Voraussetzung record(s.player)&&real(s.player.x,1600)&&real(s.…
 for(const k of ['seeds','items','up','stats','record'])digitMap(s[k],ref[k])  // ↳ Steuert die Schleife mit const k of…
 check(s.up.bag<=3&&s.up.house<=3&&s.up.water<=1&&s.up.kitchen<=1&&typeof s.dailySeed==='boolean')  // ↳ Prüft die Voraussetzung s.up.bag<=3&&s.up.house<=3&&s.up.water<=1&&s.up.…
 check(record(s.collection)&&entries(s.collection).every(([k,v])=>own(CROPS,k)&&number(v)))  // ↳ Prüft die Voraussetzung record(s.collection)&&entries(s.collection).ever…
 for(const store of ['bag','house']){  // ↳ Steuert die Schleife mit const store of ['bag','house'])
  check(Object.keys(s[store]).length===Object.keys(GOODS).length)  // ↳ Prüft die Voraussetzung Object.keys(s[store]).length===Object.keys(GOODS…
  for(const k in GOODS)check(list(s[store][k],3)&&s[store][k].length===3&&s[store][k].every(n=>number(n,1000)))  // ↳ Steuert die Schleife mit const k in…
  check(free(s,store)>=0)  // ↳ Prüft die Voraussetzung free(s,store)>=0)
 }  // ↳ Ende von tile
 for(const k in GOODS){  // ↳ Steuert die Schleife mit const k in GOODS)
  const m=s.market[k]  // ↳ Setzt m auf s.market[k]
  check(number(m.supply)&&real(m.interest,2)&&list(m.history,28)&&m.history.every(v=>number(v,500)))  // ↳ Prüft die Voraussetzung number(m.supply)&&real(m.interest,2)&&list(m.his…
 }  // ↳ Ende von tile
 for(const k in DEFAULTS)check(typeof s.options[k]===typeof DEFAULTS[k])  // ↳ Steuert die Schleife mit const k in DEFAULTS)check(typeof…
 check([7,14,28].includes(s.options.length)&&[1,2,4].includes(s.options.pace))  // ↳ Prüft die Voraussetzung [7,14,28].includes(s.options.length)&&[1,2,4].in…
 const c=s.chickens  // ↳ Setzt c auf s.chickens
 check(number(c.joy,100)&&number(c.eggs,6)&&typeof c.pet==='boolean'&&typeof c.fed==='boolean')  // ↳ Prüft die Voraussetzung number(c.joy,100)&&number(c.eggs,6)&&typeof…
 check(list(s.tiles,200)&&list(s.orders,3)&&list(s.claimed,INTRO.length)&&list(s.reports,112)&&list(s.undo,32))  // ↳ Prüft die Voraussetzung list(s.tiles,200)&&list(s.orders,3)&&list(s.clai…
 const ids=new Set()  // ↳ Setzt ids auf new Set()
 s.tiles.forEach((t,i)=>{  // ↳ Ruft s.tiles.forEach auf.
  tile(t,s.next-1)  // ↳ Ruft tile auf.
  check(!ids.has(t.id)&&!s.tiles.slice(0,i).some(o=>overlap(o,t)))  // ↳ Prüft die Voraussetzung !ids.has(t.id)&&!s.tiles.slice(0,i).some(o=>over…
  ids.add(t.id)  // ↳ Ruft ids.add auf.
 })  // ↳ Ende von tile
 check(list(s.kitchen,s.up.kitchen*KITCHEN_SLOTS))  // ↳ Prüft die Voraussetzung list(s.kitchen,s.up.kitchen*KITCHEN_SLOTS))
 for(const j of s.kitchen){  // ↳ Steuert die Schleife mit const j of s.kitchen)
  check(number(j.id,s.next-1)&&j.id>0&&!ids.has(j.id)&&own(RECIPES,j.k)&&number(j.q,2)&&number(j.left,RECIPES[j.k].nights))  // ↳ Prüft die Voraussetzung number(j.id,s.next-1)&&j.id>0&&!ids.has(j.id)&&o…
  ids.add(j.id)  // ↳ Ruft ids.add auf.
 }  // ↳ Ende von tile
 for(const o of s.orders){  // ↳ Steuert die Schleife mit const o of s.orders)
  check(number(o.id,s.next-1)&&!ids.has(o.id)&&number(o.customer,3)&&own(GOODS,o.k)&&number(o.n,10)&&o.n>0&&number(o.reward))  // ↳ Prüft die Voraussetzung number(o.id,s.next-1)&&!ids.has(o.id)&&number(o.…
  ids.add(o.id)  // ↳ Ruft ids.add auf.
 }  // ↳ Ende von tile
 // Später entfernte Objekte können in älteren Verschiebungen vorkommen.
 // Die Historie deshalb rückwärts anhand der ursprünglichen IDs prüfen.
 const layout=new Map(s.tiles.map(t=>[t.id,t]))  // ↳ Setzt layout auf new Map(s.tiles.map(t=>[t.id,t]))
 for(let i=s.undo.length-1;i>=0;i--){  // ↳ Steuert die Schleife mit let i=s.undo.length-1;i>=0;i--)
  const u=s.undo[i]  // ↳ Setzt u auf s.undo[i]
  check(record(u)&&['add','removed','moved'].filter(k=>own(u,k)).length===1)  // ↳ Prüft die Voraussetzung record(u)&&['add','removed','moved'].filter(k=>o…
  if(u.add){  // ↳ Prüft die Bedingung (u.add)
   const t=layout.get(u.add)  // ↳ Setzt t auf layout.get(u.add)
   check(t&&u.cost===(DECOR[t.kind]?.cost||0))  // ↳ Prüft die Voraussetzung t&&u.cost===(DECOR[t.kind]?.cost||0))
   layout.delete(u.add)  // ↳ Ruft layout.delete auf.
  }else if(u.moved){  // ↳ Wechselt zum Alternativzweig.
   check(list(u.moved,200)&&u.moved.length>0)  // ↳ Prüft die Voraussetzung list(u.moved,200)&&u.moved.length>0)
   const seen=new Set()  // ↳ Setzt seen auf new Set()
   let dx,dy  // ↳ Ergänzt tile um let dx,dy
   for(const {id,x,y} of u.moved){  // ↳ Steuert die Schleife mit const {id,x,y} of u.moved)
    const t=layout.get(id)  // ↳ Setzt t auf layout.get(id)
    check(t&&!seen.has(id)&&real(x,1600)&&real(y,1000)&&onLawn({...t,x,y}))  // ↳ Prüft die Voraussetzung t&&!seen.has(id)&&real(x,1600)&&real(y,1000)&&on…
    dx??=x-t.x;dy??=y-t.y  // ↳ Ergänzt tile um dx??=x-t.x;dy??=y-t.y
    check(Math.abs(x-t.x-dx)<1e-6&&Math.abs(y-t.y-dy)<1e-6)  // ↳ Prüft die Voraussetzung Math.abs(x-t.x-dx)<1e-6&&Math.abs(y-t.y-dy)<1e-6…
    seen.add(id);layout.set(id,{...t,x,y})  // ↳ Ruft seen.add auf.
   }  // ↳ Ende von tile
  }else{  // ↳ Wechselt zum Alternativzweig.
   tile(u.removed,s.next-1)  // ↳ Ruft tile auf.
   check(!ids.has(u.removed.id))  // ↳ Prüft die Voraussetzung !ids.has(u.removed.id))
   ids.add(u.removed.id);layout.set(u.removed.id,u.removed)  // ↳ Ruft ids.add auf.
  }  // ↳ Ende von tile
 }  // ↳ Ende von tile
 check(s.claimed.every(k=>INTRO.some(g=>g.id===k)))  // ↳ Prüft die Voraussetzung s.claimed.every(k=>INTRO.some(g=>g.id===k)))
 validateLog(s.log)  // ↳ Ruft validateLog auf.
 for(const r of s.reports){  // ↳ Steuert die Schleife mit const r of s.reports)
  validateLog(r.log)  // ↳ Ruft validateLog auf.
  for(const k of ['day','date','year','plus','minus','money','health','xp','fame','used','capacity'])check(number(r[k]))  // ↳ Steuert die Schleife mit const k of…
  check(Number.isSafeInteger(r.profit)&&number(r.season,3)&&record(r.delta)&&Object.keys(GOODS).every(k=>Number.isSafeInteger(r.delta[k])))  // ↳ Prüft die Voraussetzung Number.isSafeInteger(r.profit)&&number(r.season…
 }  // ↳ Ende von tile
 return s  // ↳ Liefert s
}  // ↳ Ende von tile
function hash(txt){  // ↳ Definiert die Funktion hash
 let h=2166136261  // ↳ Setzt h auf 2166136261
 for(let i=0;i<txt.length;i++)h=Math.imul(h^txt.charCodeAt(i),16777619)  // ↳ Steuert die Schleife mit let…
 return (h>>>0).toString(16)  // ↳ Liefert (h>>>0).toString(16)
}  // ↳ Ende von hash
export function pack(s){  // ↳ Definiert die Funktion pack
 const payload=JSON.stringify(s)  // ↳ Setzt payload auf JSON.stringify(s)
 return JSON.stringify({game:'Bloom & Prosper',saved:Date.now(),hash:hash(payload),state:s})  // ↳ Liefert JSON.stringify({game:'Bloom &…
}  // ↳ Ende von hash
export function unpack(raw){  // ↳ Definiert die Funktion unpack
 if(!raw||raw.length>2e6)throw Error('Datei ist leer oder zu groß.')  // ↳ Prüft die Bedingung (!raw||raw.length>2e6)throw Error('Datei ist…
 const data=JSON.parse(raw,(key,v)=>{check(!['__proto__','constructor','prototype'].includes(key));return v})  // ↳ Setzt data auf JSON.parse(raw,(key,v)=>{check(!['…
 check(data.game==='Bloom & Prosper'&&hash(JSON.stringify(data.state))===data.hash)  // ↳ Prüft die Voraussetzung data.game==='Bloom &…
 return {state:validate(migrate(data.state)),saved:data.saved}  // ↳ Liefert {state:validate(migrate(data.state)),saved:data.…
}  // ↳ Ende von hash
const prefix='bloom.prosper.v1.'  // ↳ Setzt prefix auf 'bloom.prosper.v1.'
export class Saves{  // ↳ Definiert die Klasse Saves
 constructor(storage){this.db=storage}  // ↳ Ruft constructor auf.
 active(){return [1,2,3].includes(Number(this.db.getItem(prefix+'active')))?Number(this.db.getItem(prefix+'active')):1}  // ↳ Ruft active auf.
 read(i){  // ↳ Ruft read auf.
  const key=prefix+i,raw=this.db.getItem(key),bak=this.db.getItem(key+'.bak')  // ↳ Setzt key auf prefix+i,raw=this.db.getItem(key)…
  if(!raw&&!bak)return null  // ↳ Prüft die Bedingung (!raw&&!bak)return null
  try{return unpack(raw)}catch{  // ↳ Beginnt einen Abschnitt mit Fehlerbehandlung.
   try{return {...unpack(bak),recovered:true}}catch{return {broken:true}}  // ↳ Beginnt einen Abschnitt mit Fehlerbehandlung.
  }  // ↳ Ende von hash
 }  // ↳ Ende von hash
 write(i,s){  // ↳ Ruft write auf.
  validate(s)  // ↳ Ruft validate auf.
  const key=prefix+i,old=this.db.getItem(key)  // ↳ Setzt key auf prefix+i,old=this.db.getItem(key)
  if(old){  // ↳ Prüft die Bedingung (old)
   let intact=false  // ↳ Setzt intact auf false
   try{unpack(old);intact=true}catch{}  // ↳ Beginnt einen Abschnitt mit Fehlerbehandlung.
   if(intact)this.db.setItem(key+'.bak',old)  // ↳ Prüft die Bedingung (intact)this.db.setItem(key+'.bak',old)
  }  // ↳ Ende von hash
  this.db.setItem(key,pack(s))  // ↳ Ruft this.db.setItem auf.
  this.db.setItem(prefix+'active',String(i))  // ↳ Ruft this.db.setItem auf.
 }  // ↳ Ende von hash
}  // ↳ Ende von hash
