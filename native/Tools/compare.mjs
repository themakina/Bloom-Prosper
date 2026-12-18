import * as sim from '../../src/sim.mjs'  // ↳ Bindet * as sim from '../../src/sim.mjs' ein.
import {unpack} from '../../src/saves.mjs'  // ↳ Bindet {unpack} from '../../src/saves.mjs' ein.
import {readFileSync} from 'node:fs'  // ↳ Bindet {readFileSync} from 'node:fs' ein.
import {execFileSync} from 'node:child_process'  // ↳ Bindet {execFileSync} from 'node:child_process' ein.
import {fileURLToPath} from 'node:url'  // ↳ Bindet {fileURLToPath} from 'node:url' ein.
import assert from 'node:assert/strict'  // ↳ Bindet assert from 'node:assert/strict' ein.
process.chdir(fileURLToPath(new URL('../..',import.meta.url)))  // ↳ Ruft process.chdir auf.
for(const v of ['0.1.0','0.1.1']){  // ↳ Steuert die Schleife mit const v of ['0.1.0','0.1.1'])
 const src='tests/fixtures/'+v+'.json'  // ↳ Setzt src auf 'tests/fixtures/'+v+'.json'
 const s=unpack(readFileSync(src,'utf8')).state  // ↳ Setzt s auf unpack(readFileSync(src,'utf8')).s…
 const rows=execFileSync('dotnet',['native/Checks/bin/Release/net8.0/Bloom.Checks.dll','--compare',src],{encoding:'utf8',maxBuffer:24e6}).trim().split(/\r?\n/)  // ↳ Setzt rows auf execFileSync('dotnet',['native/Che…
 assert.equal(rows.length,365)  // ↳ Prüft die Voraussetzung rows.length,365)
 for(let i=0;i<365;i++){  // ↳ Steuert die Schleife mit let i=0;i<365;i++)
  for(const t of s.tiles.filter(t=>t.kind==='bed')){  // ↳ Steuert die Schleife mit const t of s.tiles.filter(t=>t.kind==='bed'))
   const act=(tool,choice)=>sim.perform(s,{id:t.id,tool,choice})  // ↳ Setzt act auf (tool,choice)=>sim.perform(s,{id:t…
   if(sim.ready(t))act('basket')  // ↳ Prüft die Bedingung (sim.ready(t))act('basket')
   if(!t.crop){  // ↳ Prüft die Bedingung (!t.crop)
    const k=Object.keys(s.seeds)[(s.day+t.id)%8]  // ↳ Setzt k auf Object.keys(s.seeds)[(s.day+t.id)%…
    if(!s.seeds[k])sim.buy(s,k,5)  // ↳ Prüft die Bedingung (!s.seeds[k])sim.buy(s,k,5)
    act('seed',k)  // ↳ Ruft act auf.
   }  // ↳ Ende von Block oder Ausdruck
   if(t.weed&&s.day%2)act('hand')  // ↳ Prüft die Bedingung (t.weed&&s.day%2)act('hand')
   if((s.day+t.id)%7)act('water')  // ↳ Prüft die Bedingung ((s.day+t.id)%7)act('water')
   if((s.day+t.id)%11===0){if(!s.items.compost)sim.buy(s,'compost',5);act('compost')}  // ↳ Prüft die Bedingung ((s.day+t.id)%11===0){if(!s.items.compost)sim.bu…
  }  // ↳ Ende von Block oder Ausdruck
  if(!s.items.wheat)sim.buy(s,'wheat',5)  // ↳ Prüft die Bedingung (!s.items.wheat)sim.buy(s,'wheat',5)
  for(const a of ['feed','pet','collect'])sim.coop(s,a)  // ↳ Steuert die Schleife mit const a of…
  for(const o of [...s.orders])sim.claim(s,o.id)  // ↳ Steuert die Schleife mit const o of [...s.orders])sim.claim(s,o.id)
  for(const k of Object.keys(s.bag))for(let q=0;q<3;q++){  // ↳ Steuert die Schleife mit const k of Object.keys(s.bag))for(let…
   const n=s.bag[k][q]+s.house[k][q]  // ↳ Setzt n auf s.bag[k][q]+s.house[k][q]
   if(n)sim.sell(s,k,q,n)  // ↳ Prüft die Bedingung (n)sim.sell(s,k,q,n)
  }  // ↳ Ende von Block oder Ausdruck
  const report=sim.finishDay(s)  // ↳ Setzt report auf sim.finishDay(s)
  const data=JSON.parse(rows[i])  // ↳ Setzt data auf JSON.parse(rows[i])
  for(const k in data){  // ↳ Steuert die Schleife mit const k in data)
   const expected=k==='beds'?s.tiles.filter(t=>t.kind==='bed').map(({id,crop,age,round,last,water,feed,care,weed,soil,plan})=>({id,crop,age,round,last,water,feed,care,weed,soil,plan})):  // ↳ Setzt expected auf k==='beds'?s.tiles.filter(t=>t.kin…
    k==='prices'?Object.keys(s.bag).map(g=>sim.price(s,g)):k==='report'?report.profit:s[k]  // ↳ Ergänzt den aktuellen Ausdruck um k==='prices'?Object.keys(s.bag).map(…
   assert.deepEqual(data[k],expected,v+' Tag '+s.day+' · '+k)  // ↳ Prüft die Voraussetzung data[k],expected,v+' Tag '+s.day+' · '+k)
  }  // ↳ Ende von Block oder Ausdruck
 }  // ↳ Ende von Block oder Ausdruck
 console.log(v+' → 0.2.0 · 365 Tage identisch · '+s.money+' Münzen · '+s.stats.harvests+' Ernten')  // ↳ Gibt v+' → 0.2.0 · 365 Tage identisch · '+s.money+'… aus.
}  // ↳ Ende von Block oder Ausdruck
