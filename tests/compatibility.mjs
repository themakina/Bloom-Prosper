// Optionaler direkter Vergleich mit dem unveränderten Quellstand 0.1.0.
import assert from 'node:assert/strict'
import {resolve} from 'node:path'
import {pathToFileURL} from 'node:url'
import * as now from '../src/sim.mjs'
import {unpack,pack as save} from '../src/saves.mjs'
import {SCHEMA,VERSION} from '../src/data.mjs'

if(!process.argv[2])throw Error('Aufruf: node tests/compatibility.mjs PFAD_ZUM_PROJEKT_0.1.0')
const source=file=>pathToFileURL(resolve(process.argv[2],'src',file))
const {GOODS,CROPS,VERSION:previous}=await import(source('data.mjs'))
assert.equal(previous,'0.1.0','Der Vergleich erwartet das ursprüngliche Projekt 0.1.0.')
const old=await import(source('sim.mjs'))
const {pack}=await import(source('saves.mjs'))
let a=old.newFarm('Äpfel & Möhren',14187), b=unpack(pack(a)).state,actions=0
function call(k,...args){
 const l=old[k](a,...args),r=now[k](b,...args)
 if(k!=='finishDay')assert.deepEqual(r,l)
 actions++
}
// Alle vorher vorhandenen Felder und die Reihenfolge der Listen vergleichen.
// Neu hinzugekommene Felder wie Bodenwerte gibt es im Referenzhof noch nicht.
function prevShape(x,y){
 if(Array.isArray(x)){assert.equal(x.length,y.length);return x.map((v,i)=>prevShape(v,y[i]))}
 if(x!==null && typeof x==='object')return Object.fromEntries(Object.keys(x).map(k=>[k,prevShape(x[k],y[k])]))
 return y
}
for(let day=1;day<=365;day++){
 for(const t of a.tiles.filter(t=>t.kind==='bed')){
  if(t.crop&&old.ready(t))call('perform',{id:t.id,tool:'basket'})
  if(!t.crop){
    const c=Object.keys(CROPS)[(day+t.id)%8]
    if(a.seeds[c]===0)call('buy',c,5)
    call('perform',{id:t.id,tool:'seed',choice:c})
  }
  if(t.weed&&day%2)call('perform',{id:t.id,tool:'hand'})
  if((day+t.id)%7)call('perform',{id:t.id,tool:'water'})
  if((day+t.id)%11===0){
   if(!a.items.compost)call('buy','compost',5)
   call('perform',{id:t.id,tool:'compost'})
  }
 }
 if(!a.items.wheat)call('buy','wheat',5)
 for(const op of ['feed','pet','collect'])call('coop',op)
 for(const o of [...a.orders])call('claim',o.id)
 for(const k in GOODS)for(let q=0;q<3;q++){
   const n=a.bag[k][q]+a.house[k][q]
   if(n)call('sell',k,q,n)
 }
 call('finishDay')
 if(day%28===0)b=unpack(save(b)).state
 assert.equal(b.schema,SCHEMA)
 const projected=prevShape(a,b)
 projected.schema=a.schema
 assert.deepEqual(projected,a,'Abweichung nach Tag '+day)
}
console.log('Vergleich 0.1.0 / migrierter Hof '+VERSION+' erfolgreich', {days:365,actions,harvests:a.stats.harvests,coins:a.money,orders:a.stats.orders})
