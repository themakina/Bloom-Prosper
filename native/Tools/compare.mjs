import * as sim from '../../src/sim.mjs'
import {unpack} from '../../src/saves.mjs'
import {readFileSync} from 'node:fs'
import {execFileSync} from 'node:child_process'
import {fileURLToPath} from 'node:url'
import assert from 'node:assert/strict'
process.chdir(fileURLToPath(new URL('../..',import.meta.url)))
for(const v of ['0.1.0','0.1.1']){
 const src='tests/fixtures/'+v+'.json'
 const s=unpack(readFileSync(src,'utf8')).state
 const rows=execFileSync('dotnet',['native/Checks/bin/Release/net8.0/Bloom.Checks.dll','--compare',src],{encoding:'utf8',maxBuffer:24e6}).trim().split(/\r?\n/)
 assert.equal(rows.length,365)
 for(let i=0;i<365;i++){
  for(const t of s.tiles.filter(t=>t.kind==='bed')){
   const act=(tool,choice)=>sim.perform(s,{id:t.id,tool,choice})
   if(sim.ready(t))act('basket')
   if(!t.crop){
    const k=Object.keys(s.seeds)[(s.day+t.id)%8]
    if(!s.seeds[k])sim.buy(s,k,5)
    act('seed',k)
   }
   if(t.weed&&s.day%2)act('hand')
   if((s.day+t.id)%7)act('water')
   if((s.day+t.id)%11===0){if(!s.items.compost)sim.buy(s,'compost',5);act('compost')}
  }
  if(!s.items.wheat)sim.buy(s,'wheat',5)
  for(const a of ['feed','pet','collect'])sim.coop(s,a)
  for(const o of [...s.orders])sim.claim(s,o.id)
  for(const k of Object.keys(s.bag))for(let q=0;q<3;q++){
   const n=s.bag[k][q]+s.house[k][q]
   if(n)sim.sell(s,k,q,n)
  }
  const report=sim.finishDay(s)
  const data=JSON.parse(rows[i])
  for(const k in data){
   const expected=k==='beds'?s.tiles.filter(t=>t.kind==='bed').map(({id,crop,age,round,last,water,feed,care,weed,soil,plan})=>({id,crop,age,round,last,water,feed,care,weed,soil,plan})):
    k==='prices'?Object.keys(s.bag).map(g=>sim.price(s,g)):k==='report'?report.profit:s[k]
   assert.deepEqual(data[k],expected,v+' Tag '+s.day+' · '+k)
  }
 }
 console.log(v+' → 0.2.0 · 365 Tage identisch · '+s.money+' Münzen · '+s.stats.harvests+' Ernten')
}
