import test from 'node:test'
import assert from 'node:assert/strict'
import {CROPS,GOODS,DECOR,SCHEMA} from '../src/data.mjs'
import {newFarm,finishDay,perform,needs,wet,undo,claim,coop,amount,price,quote,sell,buy,transfer,used,free,quality,totals,dateInfo,changeLength,seedGift,ready,season} from '../src/sim.mjs'
import {row,snap,spot,locate,overlap,distance,route,canWalk} from '../src/world.mjs'
import {Saves,validate,pack,unpack} from '../src/saves.mjs'
import {advance,enqueue,clearJobs} from '../src/walk.mjs'

const use=(s,tool,point,choice)=>perform(s,{tool,point,id:point.id,choice})
const attempt=(s,...args)=>assert.equal(use(s,...args).ok,true,args[0])
const seedBed=(s,k)=>{
 const t=s.tiles.find(t=>t.kind==='bed'&&!t.crop)
 attempt(s,'seed',t,k)
 return t
}
const roundTrip=s=>unpack(pack(s)).state
test('Startgarten hat freie Flächen, erntereife und wachsende Pflanzen',()=>{
 const s=newFarm();validate(s)
 assert.deepEqual(needs(s),{dry:2,weeds:0,ripe:15,empty:2})
 assert.equal(s.money,250);assert.equal(s.day,1)
})
test('Echter Tagesablauf mit Kauf, Anbau, Lagerung, Markt und Bilanz',()=>{
 const s=newFarm(),p={x:426,y:700,diag:false}
 assert(buy(s,'carrot',5).ok);assert.equal(s.money,215)
 attempt(s,'hoe',p);const t=locate(s,p)
 attempt(s,'seed',t,'carrot');attempt(s,'compost',t)
 assert.equal(t.feed,true)
 for(let i=0;i<3;i++){
  if(!wet(s,t))attempt(s,'water',t)
  if(t.weed)attempt(s,'hand',t)
  finishDay(s);assert.equal(t.age,i+1)
 }
 assert.equal(quality(t),2)
 attempt(s,'basket',t);assert.equal(s.bag.carrot[2],1)
 assert.equal(use(s,'basket',t).ok,false)
 assert(transfer(s,'bag','carrot',2,1).ok);assert.equal(s.house.carrot[2],1)
 const value=price(s,'carrot',2)
 assert(sell(s,'carrot',2,1).ok);assert.equal(s.money,215+value)
 const r=finishDay(s);assert.equal(r.profit,value)
 assert.equal(s.reports[0].minus,35);assert.equal(s.house.carrot[2],0)
 assert.deepEqual(roundTrip(s),s)
})
test('Automatische Versorgung, Trockenpause, Regen und Jäten',()=>{
 const s=newFarm(),t=seedBed(s,'tomato')
 finishDay(s);assert.equal(t.age,0)
 s.weather='rain';assert(wet(s,t));finishDay(s);assert.equal(t.age,1)
 s.weather='sun'
 attempt(s,'build',{x:504,y:642},'sprinkler');assert(wet(s,t))
 t.weed=true;attempt(s,'hand',t);assert(!t.weed)
 finishDay(s);assert.equal(t.age,2)
 assert.equal(s.money,125)
})
test('Alle acht Arten und jede Wiederernte respektieren die Tagesgrenze',()=>{
 for(const [k,v] of Object.entries(CROPS)){
  const s=newFarm(),t=seedBed(s,k);let days=0
  while(t.crop&&days<20){
   if(!wet(s,t))attempt(s,'water',t)
   assert(!use(s,'water',t).ok)
   assert(!use(s,'basket',t).ok)
   finishDay(s);days++
   if(ready(t))attempt(s,'basket',t)
   validate(s)
  }
  assert.equal(days,v.days+(v.regrow||0)*((v.cycles||1)-1),k)
  assert.equal(amount(s,k),v.yield*(v.cycles||1))
 }
})
test('Qualität reagiert auf Fruchtfolge, Kompost und Beikraut',()=>{
 const s=newFarm(),t=seedBed(s,'carrot')
 assert.equal(quality(t),1)
 t.weed=true;t.water=true;finishDay(s)
 assert.equal(quality(t),0);t.last='radish';assert.equal(quality(t),1)
 attempt(s,'compost',t);assert.equal(quality(t),2)
 assert(!use(s,'compost',t).ok)
})
test('Gedrehte Beete und Reihen sind kollisionsfrei und rückgängig zu machen',()=>{
 const s=newFarm(),a=snap({x:867,y:550},true),b=snap({x:1033,y:673},true)
 const before=s.tiles.length,chain=row(a,b)
 assert.equal(chain.length,4)
 for(const p of chain){
  assert(!spot(s,p));attempt(s,'hoe',p)
  assert(!use(s,'hoe',p).ok)
  assert(spot(s,{x:p.x,y:p.y,diag:false}))
 }
 assert(chain[0].x!==chain[1].x&&chain[0].y!==chain[1].y)
 validate(s)
 for(const _ of chain)assert(undo(s).ok)
 assert.equal(s.tiles.length,before)
 assert(!use(s,'hoe',{x:735,y:536}).ok)
 assert(!use(s,'build',{x:1185,y:634},'lamp').ok)
})
test('Deko, Entfernen und Rückgängig verfälschen das Konto nicht',()=>{
 const s=newFarm(),p={x:348,y:642}
 attempt(s,'build',p,'lamp');attempt(s,'remove',p);assert.equal(s.money,222)
 assert(undo(s).ok);assert.equal(locate(s,p).kind,'lamp')
 assert(undo(s).ok);assert.equal(s.money,250);assert.equal(totals(s.log).profit,0)
 attempt(s,'hoe',p);attempt(s,'seed',p,'lettuce')
 assert(!undo(s).ok);assert(!use(s,'remove',p).ok)
 validate(s)
})
test('Beliebig lange Planung erzeugt weder Geld noch Produkte',()=>{
 const s=newFarm()
 attempt(s,'hand',s.tiles[0])
 assert(!use(s,'basket',s.tiles[0]).ok)
 assert(coop(s,'feed').ok);assert(!coop(s,'feed').ok)
 assert(coop(s,'collect').ok);assert(!coop(s,'collect').ok)
 assert.equal(amount(s,'egg'),2)
 assert(seedGift(s).ok);assert(!seedGift(s).ok)
 assert.equal(s.money,250)
 finishDay(s);assert.equal(s.chickens.eggs,2)
 assert(coop(s,'collect').ok)
 const order=s.orders.find(o=>o.k==='egg')
 assert(claim(s,order.id).ok);assert(!claim(s,order.id).ok)
 assert.equal(amount(s,'egg'),0)
 assert(claim(s,'grow').ok);assert(!claim(s,'grow').ok)
 validate(s)
})
test('Sättigung und Einzelverkäufe liefern denselben Gesamtpreis',()=>{
 const s=newFarm();s.bag.tomato[1]=18
 const alt=structuredClone(s),q=quote(s,'tomato',1,18),initial=price(s,'tomato')
 assert(sell(s,'tomato',1,18).ok)
 for(let i=0;i<18;i++)assert(sell(alt,'tomato',1,1).ok)
 assert.equal(alt.money,s.money);assert.equal(s.money,250+q)
 const low=price(s,'tomato');assert(initial>low)
 finishDay(s);assert(price(s,'tomato')>low)
 s.options.market=false;assert.equal(price(s,'tomato'),GOODS.tomato.base)
})
test('Kein Überlauf oder Warenverlust bei vollem Lager',()=>{
 const s=newFarm()
 s.bag.egg[0]=24;s.house.egg[0]=59
 const t=s.tiles[0]
 assert(!use(s,'basket',t).ok);assert(ready(t))
 assert(!transfer(s,'bag','egg',0,2).ok)
 assert(sell(s,'egg',0,1).ok)
 attempt(s,'basket',t)
 assert.equal(used(s,'bag'),24);assert.equal(used(s,'house'),60)
 assert(buy(s,'house').ok);assert.equal(free(s,'house'),40)
 assert(!buy(s,'carrot',-1).ok);assert(!buy(s,'radish',100).ok)
 assert(!sell(s,'egg',0,0).ok);assert(!sell(s,'egg',0,999).ok)
 validate(s)
})
test('Kalender und Jahreswechsel mit geänderter Saisonlänge',()=>{
 const s=newFarm()
 for(let i=0;i<16;i++)finishDay(s)
 assert.deepEqual(dateInfo(s),{year:1,season:1,date:3})
 changeLength(s,7)
 assert.deepEqual(dateInfo(s),{year:1,season:1,date:3})
 for(let i=0;i<19;i++)finishDay(s)
 assert.deepEqual(dateInfo(s),{year:2,season:0,date:1})
})
test('Wegfindung um den Stall und Tastaturbewegung',()=>{
 const p={x:1110,y:638},b={x:1344,y:638}
 const points=route(p,b,[])
 assert(points.length>1);assert(points.every(t=>canWalk(t)));assert(distance(points.at(-1),b)<.4)
 const s=newFarm(),u={stride:0};clearJobs(u)
 advance(s,u,.05,new Set(['w']),()=>{});assert(s.player.y<551)
 const done=[]
 enqueue(u,{tool:'basket',point:s.tiles[0]});enqueue(u,{tool:'basket',point:s.tiles[1]})
 for(let i=0;i<200;i++)advance(s,u,.03,new Set(),(job,reachable)=>{assert(reachable);done.push(job.point.id);attempt(s,job.tool,job.point)})
 assert.deepEqual(done,[1,2])
 assert.equal(amount(s,'tomato'),4)
})
test('Reproduzierbare Simulation über 600 Tage und begrenzte Historie',()=>{
 const s=newFarm(),a=structuredClone(s)
 for(let i=0;i<600;i++){
  finishDay(s);finishDay(a)
  if(i%30===0)validate(s)
 }
 assert.deepEqual(s,a);assert.equal(s.reports.length,112);assert.equal(s.market.egg.history.length,28)
 assert.deepEqual(roundTrip(s),s)
})
test('Drei getrennte Speicherplätze, Wiederherstellung und Schemawechsel',()=>{
 const m=new Map(),db=new Saves({getItem:k=>m.get(k),setItem:(k,v)=>m.set(k,v)})
 for(let i=1;i<=3;i++)db.write(i,newFarm('Hof '+i))
 assert.equal(db.active(),3)
 const s=db.read(1).state;finishDay(s);db.write(1,s)
 assert.equal(db.read(1).state.day,2);assert.equal(db.read(3).state.name,'Hof 3')
 m.set('bloom.prosper.v1.1','kaputt')
 assert(db.read(1).recovered);assert.equal(db.read(1).state.day,1)
 const old=newFarm();old.schema=1;delete old.record;delete old.undo
 const out=roundTrip(old);assert.equal(out.schema,SCHEMA);assert.equal(out.record.gain,0)
})
test('Beschädigte, fremde und unplausible Daten werden abgelehnt',()=>{
 const s=newFarm()
 assert.throws(()=>unpack(pack(s).replace('Sonnenhof','Fremder Hof')))
 for(const damage of [a=>a.schema=99,a=>a.seeds.berry=-1,a=>a.bag.egg=[88,0,0],a=>a.player.x=null,a=>a.tiles[0].crop='falsch',a=>a.orders[0].customer=50,a=>a.tiles.push({...a.tiles[1]})]){
  const f=structuredClone(s);damage(f);assert.throws(()=>roundTrip(f))
 }
})
