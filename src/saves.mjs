import {CROPS,GOODS,DECOR,INTRO,DEFAULTS,WEATHER,SCHEMA,RECIPES,KITCHEN_SLOTS} from './data.mjs'
import {newFarm,free} from './sim.mjs'
import {onLawn,overlap} from './world.mjs'
import {freshSoil,ELEMENTS} from './soil.mjs'
const own=(o,k)=>Object.hasOwn(o,k)
const entries=Object.entries
function check(value) {if(!value)throw Error('Der Spielstand ist beschädigt oder unvollständig.')}
function number(n,max=1e12){return Number.isSafeInteger(n)&&n>=0&&n<=max}
const record=o=>o&&typeof o==='object'&&!Array.isArray(o)
const real=(n,max)=>Number.isFinite(n)&&n>=0&&n<=max
function list(a,max){return Array.isArray(a)&&a.length<=max}
function digitMap(o,base){
 check(record(o)&&Object.keys(base).every(k=>number(o[k]))&&entries(o).every(([k,n])=>own(base,k)&&number(n)))
}
// Schema 1 war der interne Prototyp ohne Chronik-Summen und Komfortoptionen.
function migrate(s){
 if(s.schema===1){
  s.options={...DEFAULTS,...s.options}
  s.record??={profit:0,gain:0,cost:0}
  s.dailySeed??=false
  s.undo??=[]
  s.schema=2
 }
 if(s.schema===2){
  // Alte Höfe behalten den bisherigen Gießrhythmus und die Qualitätsregeln.
  s.options.nutrients=false
  s.options.reserve=false
  const init=t=>{
   if(t.kind==='bed'){t.soil=freshSoil();t.plan=''}
  }
  s.tiles.forEach(init)
  for(const u of s.undo)if(u.removed)init(u.removed)
  s.up.kitchen=0;s.kitchen=[]
  s.log.made={}
  for(const r of s.reports)r.log.made={}
  for(const k in RECIPES){
   s.bag[k]=[0,0,0];s.house[k]=[0,0,0]
   s.market[k]={supply:0,interest:1,history:[]}
   for(const r of s.reports)r.delta[k]=0
  }
  s.schema=3
 }
 if(s.schema!==SCHEMA)throw Error('Diese Spielstand-Version wird nicht unterstützt.')
 return s
}
function validateLog(l){
 check(record(l)&&list(l.grades,3)&&l.grades.length===3&&l.grades.every(n=>number(n)))
 for(const k of ['income','expense','harvest','sales']){
  check(record(l[k])&&entries(l[k]).every(([id,n])=>number(n)&&(k==='income'||k==='expense'?/^[A-Za-zäöüÄÖÜß ]{1,32}$/.test(id):own(GOODS,id))))
 }
 check(number(l.grown)&&number(l.eggs)&&list(l.events,24)&&l.events.every(e=>typeof e==='string'&&e.length<300))
 check(record(l.made)&&entries(l.made).length<=1&&entries(l.made).every(([k,n])=>own(RECIPES,k)&&n===1))
}
function tile(t,limit){
 check(number(t.id,limit)&&t.id>0&&typeof t.diag==='boolean'&&real(t.x,1600)&&real(t.y,1000)&&onLawn(t))
 if(t.kind==='bed'){
  check((t.crop===''||own(CROPS,t.crop))&&(t.last===''||own(CROPS,t.last)))
  check(number(t.age,CROPS[t.crop]?.days||0)&&number(t.care,6)&&number(t.round,3))
  for(const k of ['water','feed','weed'])check(typeof t[k]==='boolean')
  check(t.plan===''||own(CROPS,t.plan))
  check(record(t.soil)&&[...ELEMENTS,'moisture'].every(k=>number(t.soil[k],100))&&typeof t.soil.deficit==='boolean')
 }else check(own(DECOR,t.kind))
}
export function validate(s){
 const ref=newFarm()
 check(record(s)&&s.schema===SCHEMA&&typeof s.name==='string'&&s.name.trim().length>0&&s.name.length<=28)
 for(const k of ['rng','money','day','calendar','xp','fame','next'])check(number(s[k]))
 check(s.day>0&&s.next>0&&real(s.minutes,1439)&&own(WEATHER,s.weather)&&own(WEATHER,s.forecast)&&number(s.health,100))
 check(record(s.player)&&real(s.player.x,1600)&&real(s.player.y,1000)&&number(s.player.face,2)&&typeof s.player.left==='boolean')
 for(const k of ['seeds','items','up','stats','record'])digitMap(s[k],ref[k])
 check(s.up.bag<=3&&s.up.house<=3&&s.up.water<=1&&s.up.kitchen<=1&&typeof s.dailySeed==='boolean')
 check(record(s.collection)&&entries(s.collection).every(([k,v])=>own(CROPS,k)&&number(v)))
 for(const store of ['bag','house']){
  check(Object.keys(s[store]).length===Object.keys(GOODS).length)
  for(const k in GOODS)check(list(s[store][k],3)&&s[store][k].length===3&&s[store][k].every(n=>number(n,1000)))
  check(free(s,store)>=0)
 }
 for(const k in GOODS){
  const m=s.market[k]
  check(number(m.supply)&&real(m.interest,2)&&list(m.history,28)&&m.history.every(v=>number(v,500)))
 }
 for(const k in DEFAULTS)check(typeof s.options[k]===typeof DEFAULTS[k])
 check([7,14,28].includes(s.options.length)&&[1,2,4].includes(s.options.pace))
 const c=s.chickens
 check(number(c.joy,100)&&number(c.eggs,6)&&typeof c.pet==='boolean'&&typeof c.fed==='boolean')
 check(list(s.tiles,200)&&list(s.orders,3)&&list(s.claimed,INTRO.length)&&list(s.reports,112)&&list(s.undo,32))
 const ids=new Set()
 s.tiles.forEach((t,i)=>{
  tile(t,s.next-1)
  check(!ids.has(t.id)&&!s.tiles.slice(0,i).some(o=>overlap(o,t)))
  ids.add(t.id)
 })
 check(list(s.kitchen,s.up.kitchen*KITCHEN_SLOTS))
 for(const j of s.kitchen){
  check(number(j.id,s.next-1)&&j.id>0&&!ids.has(j.id)&&own(RECIPES,j.k)&&number(j.q,2)&&number(j.left,RECIPES[j.k].nights))
  ids.add(j.id)
 }
 for(const o of s.orders){
  check(number(o.id,s.next-1)&&!ids.has(o.id)&&number(o.customer,3)&&own(GOODS,o.k)&&number(o.n,10)&&o.n>0&&number(o.reward))
  ids.add(o.id)
 }
 // Später entfernte Objekte können in älteren Verschiebungen vorkommen.
 // Die Historie deshalb rückwärts anhand der ursprünglichen IDs prüfen.
 const layout=new Map(s.tiles.map(t=>[t.id,t]))
 for(let i=s.undo.length-1;i>=0;i--){
  const u=s.undo[i]
  check(record(u)&&['add','removed','moved'].filter(k=>own(u,k)).length===1)
  if(u.add){
   const t=layout.get(u.add)
   check(t&&u.cost===(DECOR[t.kind]?.cost||0))
   layout.delete(u.add)
  }else if(u.moved){
   check(list(u.moved,200)&&u.moved.length>0)
   const seen=new Set()
   let dx,dy
   for(const {id,x,y} of u.moved){
    const t=layout.get(id)
    check(t&&!seen.has(id)&&real(x,1600)&&real(y,1000)&&onLawn({...t,x,y}))
    dx??=x-t.x;dy??=y-t.y
    check(Math.abs(x-t.x-dx)<1e-6&&Math.abs(y-t.y-dy)<1e-6)
    seen.add(id);layout.set(id,{...t,x,y})
   }
  }else{
   tile(u.removed,s.next-1)
   check(!ids.has(u.removed.id))
   ids.add(u.removed.id);layout.set(u.removed.id,u.removed)
  }
 }
 check(s.claimed.every(k=>INTRO.some(g=>g.id===k)))
 validateLog(s.log)
 for(const r of s.reports){
  validateLog(r.log)
  for(const k of ['day','date','year','plus','minus','money','health','xp','fame','used','capacity'])check(number(r[k]))
  check(Number.isSafeInteger(r.profit)&&number(r.season,3)&&record(r.delta)&&Object.keys(GOODS).every(k=>Number.isSafeInteger(r.delta[k])))
 }
 return s
}
function hash(txt){
 let h=2166136261
 for(let i=0;i<txt.length;i++)h=Math.imul(h^txt.charCodeAt(i),16777619)
 return (h>>>0).toString(16)
}
export function pack(s){
 const payload=JSON.stringify(s)
 return JSON.stringify({game:'Bloom & Prosper',saved:Date.now(),hash:hash(payload),state:s})
}
export function unpack(raw){
 if(!raw||raw.length>2e6)throw Error('Datei ist leer oder zu groß.')
 const data=JSON.parse(raw,(key,v)=>{check(!['__proto__','constructor','prototype'].includes(key));return v})
 check(data.game==='Bloom & Prosper'&&hash(JSON.stringify(data.state))===data.hash)
 return {state:validate(migrate(data.state)),saved:data.saved}
}
const prefix='bloom.prosper.v1.'
export class Saves{
 constructor(storage){this.db=storage}
 active(){return [1,2,3].includes(Number(this.db.getItem(prefix+'active')))?Number(this.db.getItem(prefix+'active')):1}
 read(i){
  const key=prefix+i,raw=this.db.getItem(key),bak=this.db.getItem(key+'.bak')
  if(!raw&&!bak)return null
  try{return unpack(raw)}catch{
   try{return {...unpack(bak),recovered:true}}catch{return {broken:true}}
  }
 }
 write(i,s){
  validate(s)
  const key=prefix+i,old=this.db.getItem(key)
  if(old){
   let intact=false
   try{unpack(old);intact=true}catch{}
   if(intact)this.db.setItem(key+'.bak',old)
  }
  this.db.setItem(key,pack(s))
  this.db.setItem(prefix+'active',String(i))
 }
}
