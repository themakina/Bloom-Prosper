// Optionaler direkter Vergleich mit dem unveränderten Quellstand 0.1.0.
import assert from 'node:assert/strict'  // ↳ Bindet assert from 'node:assert/strict' ein.
import {resolve} from 'node:path'  // ↳ Bindet {resolve} from 'node:path' ein.
import {pathToFileURL} from 'node:url'  // ↳ Bindet {pathToFileURL} from 'node:url' ein.
import * as now from '../src/sim.mjs'  // ↳ Bindet * as now from '../src/sim.mjs' ein.
import {unpack,pack as save} from '../src/saves.mjs'  // ↳ Bindet {unpack,pack as save} from '../src/saves.mjs' ein.
import {SCHEMA,VERSION} from '../src/data.mjs'  // ↳ Bindet {SCHEMA,VERSION} from '../src/data.mjs' ein.

if(!process.argv[2])throw Error('Aufruf: node tests/compatibility.mjs PFAD_ZUM_PROJEKT_0.1.0')  // ↳ Prüft die Bedingung (!process.argv[2])throw Error('Aufruf: node…
const source=file=>pathToFileURL(resolve(process.argv[2],'src',file))  // ↳ Setzt source auf file=>pathToFileURL(resolve(proces…
const {GOODS,CROPS,VERSION:previous}=await import(source('data.mjs'))  // ↳ Ergänzt den aktuellen Ausdruck um const…
assert.equal(previous,'0.1.0','Der Vergleich erwartet das ursprüngliche Projekt 0.1.0.')  // ↳ Prüft die Voraussetzung previous,'0.1.0','Der Vergleich erwartet das…
const old=await import(source('sim.mjs'))  // ↳ Setzt old auf await import(source('sim.mjs'))
const {pack}=await import(source('saves.mjs'))  // ↳ Ergänzt den aktuellen Ausdruck um const {pack}=await…
let a=old.newFarm('Äpfel & Möhren',14187), b=unpack(pack(a)).state,actions=0  // ↳ Setzt a auf old.newFarm('Äpfel &…
function call(k,...args){  // ↳ Definiert die Funktion call
 const l=old[k](a,...args),r=now[k](b,...args)  // ↳ Setzt l auf old[k](a,...args),r=now[k](b,...ar…
 if(k!=='finishDay')assert.deepEqual(r,l)  // ↳ Prüft die Bedingung (k!=='finishDay')assert.deepEqual(r,l)
 actions++  // ↳ Ergänzt call um actions++
}  // ↳ Ende von call
// Alle vorher vorhandenen Felder und die Reihenfolge der Listen vergleichen.
// Neu hinzugekommene Felder wie Bodenwerte gibt es im Referenzhof noch nicht.
function prevShape(x,y){  // ↳ Definiert die Funktion prevShape
 if(Array.isArray(x)){assert.equal(x.length,y.length);return x.map((v,i)=>prevShape(v,y[i]))}  // ↳ Prüft die Bedingung (Array.isArray(x)){assert.equal(x.length,y.lengt…
 if(x!==null && typeof x==='object')return Object.fromEntries(Object.keys(x).map(k=>[k,prevShape(x[k],y[k])]))  // ↳ Prüft die Bedingung (x!==null && typeof x==='object')return…
 return y  // ↳ Liefert y
}  // ↳ Ende von prevShape
for(let day=1;day<=365;day++){  // ↳ Steuert die Schleife mit let day=1;day<=365;day++)
 for(const t of a.tiles.filter(t=>t.kind==='bed')){  // ↳ Steuert die Schleife mit const t of a.tiles.filter(t=>t.kind==='bed'))
  if(t.crop&&old.ready(t))call('perform',{id:t.id,tool:'basket'})  // ↳ Prüft die Bedingung (t.crop&&old.ready(t))call('perform',{id:t.id,to…
  if(!t.crop){  // ↳ Prüft die Bedingung (!t.crop)
    const c=Object.keys(CROPS)[(day+t.id)%8]  // ↳ Setzt c auf Object.keys(CROPS)[(day+t.id)%8]
    if(a.seeds[c]===0)call('buy',c,5)  // ↳ Prüft die Bedingung (a.seeds[c]===0)call('buy',c,5)
    call('perform',{id:t.id,tool:'seed',choice:c})  // ↳ Ruft call auf.
  }  // ↳ Ende von prevShape
  if(t.weed&&day%2)call('perform',{id:t.id,tool:'hand'})  // ↳ Prüft die Bedingung (t.weed&&day%2)call('perform',{id:t.id,tool:'han…
  if((day+t.id)%7)call('perform',{id:t.id,tool:'water'})  // ↳ Prüft die Bedingung ((day+t.id)%7)call('perform',{id:t.id,tool:'wate…
  if((day+t.id)%11===0){  // ↳ Prüft die Bedingung ((day+t.id)%11===0)
   if(!a.items.compost)call('buy','compost',5)  // ↳ Prüft die Bedingung (!a.items.compost)call('buy','compost',5)
   call('perform',{id:t.id,tool:'compost'})  // ↳ Ruft call auf.
  }  // ↳ Ende von prevShape
 }  // ↳ Ende von prevShape
 if(!a.items.wheat)call('buy','wheat',5)  // ↳ Prüft die Bedingung (!a.items.wheat)call('buy','wheat',5)
 for(const op of ['feed','pet','collect'])call('coop',op)  // ↳ Steuert die Schleife mit const op of…
 for(const o of [...a.orders])call('claim',o.id)  // ↳ Steuert die Schleife mit const o of [...a.orders])call('claim',o.id)
 for(const k in GOODS)for(let q=0;q<3;q++){  // ↳ Steuert die Schleife mit const k in GOODS)for(let q=0;q<3;q++)
   const n=a.bag[k][q]+a.house[k][q]  // ↳ Setzt n auf a.bag[k][q]+a.house[k][q]
   if(n)call('sell',k,q,n)  // ↳ Prüft die Bedingung (n)call('sell',k,q,n)
 }  // ↳ Ende von prevShape
 call('finishDay')  // ↳ Ruft call auf.
 if(day%28===0)b=unpack(save(b)).state  // ↳ Prüft die Bedingung (day%28===0)b=unpack(save(b)).state
 assert.equal(b.schema,SCHEMA)  // ↳ Prüft die Voraussetzung b.schema,SCHEMA)
 const projected=prevShape(a,b)  // ↳ Setzt projected auf prevShape(a,b)
 projected.schema=a.schema  // ↳ Setzt projected.schema auf a.schema
 assert.deepEqual(projected,a,'Abweichung nach Tag '+day)  // ↳ Prüft die Voraussetzung projected,a,'Abweichung nach Tag '+day)
}  // ↳ Ende von prevShape
console.log('Vergleich 0.1.0 / migrierter Hof '+VERSION+' erfolgreich', {days:365,actions,harvests:a.stats.harvests,coins:a.money,orders:a.stats.orders})  // ↳ Gibt 'Vergleich 0.1.0 / migrierter Hof '+VERSION+'… aus.
