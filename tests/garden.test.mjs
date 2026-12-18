import test from 'node:test'  // ↳ Bindet test from 'node:test' ein.
import assert from 'node:assert/strict'  // ↳ Bindet assert from 'node:assert/strict' ein.
import {CROPS,GOODS,DECOR,SCHEMA} from '../src/data.mjs'  // ↳ Bindet {CROPS,GOODS,DECOR,SCHEMA} from… ein.
import {newFarm,finishDay,perform,needs,wet,undo,claim,coop,amount,price,quote,sell,buy,transfer,used,free,quality,totals,dateInfo,changeLength,seedGift,ready,season} from '../src/sim.mjs'  // ↳ Bindet {newFarm,finishDay,perform,needs,wet,undo,claim… ein.
import {row,snap,spot,locate,overlap,distance,route,canWalk} from '../src/world.mjs'  // ↳ Bindet {row,snap,spot,locate,overlap,distance,route,can… ein.
import {Saves,validate,pack,unpack} from '../src/saves.mjs'  // ↳ Bindet {Saves,validate,pack,unpack} from… ein.
import {advance,enqueue,clearJobs} from '../src/walk.mjs'  // ↳ Bindet {advance,enqueue,clearJobs} from… ein.

const use=(s,tool,point,choice)=>perform(s,{tool,point,id:point.id,choice})  // ↳ Setzt use auf (s,tool,point,choice)=>perform(s,{…
const attempt=(s,...args)=>assert.equal(use(s,...args).ok,true,args[0])  // ↳ Setzt attempt auf (s,...args)=>assert.equal(use(s,..…
const seedBed=(s,k)=>{  // ↳ Setzt seedBed auf (s,k)=>{
 const t=s.tiles.find(t=>t.kind==='bed'&&!t.crop)  // ↳ Setzt t auf s.tiles.find(t=>t.kind==='bed'&&!t…
 attempt(s,'seed',t,k)  // ↳ Ruft attempt auf.
 return t  // ↳ Liefert t
}  // ↳ Ende von Block oder Ausdruck
const roundTrip=s=>unpack(pack(s)).state  // ↳ Setzt roundTrip auf s=>unpack(pack(s)).state
test('Startgarten hat freie Flächen, erntereife und wachsende Pflanzen',()=>{  // ↳ Ruft test auf.
 const s=newFarm();validate(s)  // ↳ Setzt s auf newFarm();validate(s)
 assert.deepEqual(needs(s),{dry:2,weeds:0,ripe:15,empty:2})  // ↳ Prüft die Voraussetzung needs(s),{dry:2,weeds:0,ripe:15,empty:2})
 assert.equal(s.money,250);assert.equal(s.day,1)  // ↳ Prüft die Voraussetzung s.money,250);assert.equal(s.day,1)
})  // ↳ Ende von Block oder Ausdruck
test('Echter Tagesablauf mit Kauf, Anbau, Lagerung, Markt und Bilanz',()=>{  // ↳ Ruft test auf.
 const s=newFarm(),p={x:426,y:700,diag:false}  // ↳ Setzt s auf newFarm(),p={x:426,y:700,diag:fals…
 assert(buy(s,'carrot',5).ok);assert.equal(s.money,215)  // ↳ Ruft assert auf.
 attempt(s,'hoe',p);const t=locate(s,p)  // ↳ Ruft attempt auf.
 attempt(s,'seed',t,'carrot');attempt(s,'compost',t)  // ↳ Ruft attempt auf.
 assert.equal(t.feed,true)  // ↳ Prüft die Voraussetzung t.feed,true)
 for(let i=0;i<3;i++){  // ↳ Steuert die Schleife mit let i=0;i<3;i++)
  if(!wet(s,t))attempt(s,'water',t)  // ↳ Prüft die Bedingung (!wet(s,t))attempt(s,'water',t)
  if(t.weed)attempt(s,'hand',t)  // ↳ Prüft die Bedingung (t.weed)attempt(s,'hand',t)
  finishDay(s);assert.equal(t.age,i+1)  // ↳ Ruft finishDay auf.
 }  // ↳ Ende von Block oder Ausdruck
 assert.equal(quality(t),2)  // ↳ Prüft die Voraussetzung quality(t),2)
 attempt(s,'basket',t);assert.equal(s.bag.carrot[2],1)  // ↳ Ruft attempt auf.
 assert.equal(use(s,'basket',t).ok,false)  // ↳ Prüft die Voraussetzung use(s,'basket',t).ok,false)
 assert(transfer(s,'bag','carrot',2,1).ok);assert.equal(s.house.carrot[2],1)  // ↳ Ruft assert auf.
 const value=price(s,'carrot',2)  // ↳ Setzt value auf price(s,'carrot',2)
 assert(sell(s,'carrot',2,1).ok);assert.equal(s.money,215+value)  // ↳ Ruft assert auf.
 const r=finishDay(s);assert.equal(r.profit,value)  // ↳ Setzt r auf finishDay(s);assert.equal(r.profit…
 assert.equal(s.reports[0].minus,35);assert.equal(s.house.carrot[2],0)  // ↳ Prüft die Voraussetzung s.reports[0].minus,35);assert.equal(s.house.carr…
 assert.deepEqual(roundTrip(s),s)  // ↳ Prüft die Voraussetzung roundTrip(s),s)
})  // ↳ Ende von Block oder Ausdruck
test('Automatische Versorgung, Trockenpause, Regen und Jäten',()=>{  // ↳ Ruft test auf.
 const s=newFarm(),t=seedBed(s,'tomato')  // ↳ Setzt s auf newFarm(),t=seedBed(s,'tomato')
 finishDay(s);assert.equal(t.age,0)  // ↳ Ruft finishDay auf.
 s.weather='rain';assert(wet(s,t));finishDay(s);assert.equal(t.age,1)  // ↳ Setzt s.weather auf 'rain';assert(wet(s,t));finishDay(…
 s.weather='sun'  // ↳ Setzt s.weather auf 'sun'
 attempt(s,'build',{x:504,y:642},'sprinkler');assert(wet(s,t))  // ↳ Ruft attempt auf.
 t.weed=true;attempt(s,'hand',t);assert(!t.weed)  // ↳ Setzt t.weed auf true;attempt(s,'hand',t);assert(!t…
 finishDay(s);assert.equal(t.age,2)  // ↳ Ruft finishDay auf.
 assert.equal(s.money,125)  // ↳ Prüft die Voraussetzung s.money,125)
})  // ↳ Ende von Block oder Ausdruck
test('Alle acht Arten und jede Wiederernte respektieren die Tagesgrenze',()=>{  // ↳ Ruft test auf.
 for(const [k,v] of Object.entries(CROPS)){  // ↳ Steuert die Schleife mit const [k,v] of Object.entries(CROPS))
  const s=newFarm(),t=seedBed(s,k);let days=0  // ↳ Setzt s auf newFarm(),t=seedBed(s,k);let…
  while(t.crop&&days<20){  // ↳ Steuert die Schleife mit t.crop&&days<20)
   if(!wet(s,t))attempt(s,'water',t)  // ↳ Prüft die Bedingung (!wet(s,t))attempt(s,'water',t)
   assert(!use(s,'water',t).ok)  // ↳ Ruft assert auf.
   assert(!use(s,'basket',t).ok)  // ↳ Ruft assert auf.
   finishDay(s);days++  // ↳ Ruft finishDay auf.
   if(ready(t))attempt(s,'basket',t)  // ↳ Prüft die Bedingung (ready(t))attempt(s,'basket',t)
   validate(s)  // ↳ Ruft validate auf.
  }  // ↳ Ende von Block oder Ausdruck
  assert.equal(days,v.days+(v.regrow||0)*((v.cycles||1)-1),k)  // ↳ Prüft die Voraussetzung days,v.days+(v.regrow||0)*((v.cycles||1)-1),k)
  assert.equal(amount(s,k),v.yield*(v.cycles||1))  // ↳ Prüft die Voraussetzung amount(s,k),v.yield*(v.cycles||1))
 }  // ↳ Ende von Block oder Ausdruck
})  // ↳ Ende von Block oder Ausdruck
test('Qualität reagiert auf Fruchtfolge, Kompost und Beikraut',()=>{  // ↳ Ruft test auf.
 const s=newFarm(),t=seedBed(s,'carrot')  // ↳ Setzt s auf newFarm(),t=seedBed(s,'carrot')
 assert.equal(quality(t),1)  // ↳ Prüft die Voraussetzung quality(t),1)
 t.weed=true;t.water=true;finishDay(s)  // ↳ Setzt t.weed auf true;t.water=true;finishDay(s)
 assert.equal(quality(t),0);t.last='radish';assert.equal(quality(t),1)  // ↳ Prüft die Voraussetzung quality(t),0);t.last='radish';assert.equal(quali…
 attempt(s,'compost',t);assert.equal(quality(t),2)  // ↳ Ruft attempt auf.
 assert(!use(s,'compost',t).ok)  // ↳ Ruft assert auf.
})  // ↳ Ende von Block oder Ausdruck
test('Gedrehte Beete und Reihen sind kollisionsfrei und rückgängig zu machen',()=>{  // ↳ Ruft test auf.
 const s=newFarm(),a=snap({x:867,y:550},true),b=snap({x:1033,y:673},true)  // ↳ Setzt s auf newFarm(),a=snap({x:867,y:550},tru…
 const before=s.tiles.length,chain=row(a,b)  // ↳ Setzt before auf s.tiles.length,chain=row(a,b)
 assert.equal(chain.length,4)  // ↳ Prüft die Voraussetzung chain.length,4)
 for(const p of chain){  // ↳ Steuert die Schleife mit const p of chain)
  assert(!spot(s,p));attempt(s,'hoe',p)  // ↳ Ruft assert auf.
  assert(!use(s,'hoe',p).ok)  // ↳ Ruft assert auf.
  assert(spot(s,{x:p.x,y:p.y,diag:false}))  // ↳ Ruft assert auf.
 }  // ↳ Ende von Block oder Ausdruck
 assert(chain[0].x!==chain[1].x&&chain[0].y!==chain[1].y)  // ↳ Ruft assert auf.
 validate(s)  // ↳ Ruft validate auf.
 for(const _ of chain)assert(undo(s).ok)  // ↳ Steuert die Schleife mit const _ of chain)assert(undo(s).ok)
 assert.equal(s.tiles.length,before)  // ↳ Prüft die Voraussetzung s.tiles.length,before)
 assert(!use(s,'hoe',{x:735,y:536}).ok)  // ↳ Ruft assert auf.
 assert(!use(s,'build',{x:1185,y:634},'lamp').ok)  // ↳ Ruft assert auf.
})  // ↳ Ende von Block oder Ausdruck
test('Deko, Entfernen und Rückgängig verfälschen das Konto nicht',()=>{  // ↳ Ruft test auf.
 const s=newFarm(),p={x:348,y:642}  // ↳ Setzt s auf newFarm(),p={x:348,y:642}
 attempt(s,'build',p,'lamp');attempt(s,'remove',p);assert.equal(s.money,222)  // ↳ Ruft attempt auf.
 assert(undo(s).ok);assert.equal(locate(s,p).kind,'lamp')  // ↳ Ruft assert auf.
 assert(undo(s).ok);assert.equal(s.money,250);assert.equal(totals(s.log).profit,0)  // ↳ Ruft assert auf.
 attempt(s,'hoe',p);attempt(s,'seed',p,'lettuce')  // ↳ Ruft attempt auf.
 assert(!undo(s).ok);assert(!use(s,'remove',p).ok)  // ↳ Ruft assert auf.
 validate(s)  // ↳ Ruft validate auf.
})  // ↳ Ende von Block oder Ausdruck
test('Beliebig lange Planung erzeugt weder Geld noch Produkte',()=>{  // ↳ Ruft test auf.
 const s=newFarm()  // ↳ Setzt s auf newFarm()
 attempt(s,'hand',s.tiles[0])  // ↳ Ruft attempt auf.
 assert(!use(s,'basket',s.tiles[0]).ok)  // ↳ Ruft assert auf.
 assert(coop(s,'feed').ok);assert(!coop(s,'feed').ok)  // ↳ Ruft assert auf.
 assert(coop(s,'collect').ok);assert(!coop(s,'collect').ok)  // ↳ Ruft assert auf.
 assert.equal(amount(s,'egg'),2)  // ↳ Prüft die Voraussetzung amount(s,'egg'),2)
 assert(seedGift(s).ok);assert(!seedGift(s).ok)  // ↳ Ruft assert auf.
 assert.equal(s.money,250)  // ↳ Prüft die Voraussetzung s.money,250)
 finishDay(s);assert.equal(s.chickens.eggs,2)  // ↳ Ruft finishDay auf.
 assert(coop(s,'collect').ok)  // ↳ Ruft assert auf.
 const order=s.orders.find(o=>o.k==='egg')  // ↳ Setzt order auf s.orders.find(o=>o.k==='egg')
 assert(claim(s,order.id).ok);assert(!claim(s,order.id).ok)  // ↳ Ruft assert auf.
 assert.equal(amount(s,'egg'),0)  // ↳ Prüft die Voraussetzung amount(s,'egg'),0)
 assert(claim(s,'grow').ok);assert(!claim(s,'grow').ok)  // ↳ Ruft assert auf.
 validate(s)  // ↳ Ruft validate auf.
})  // ↳ Ende von Block oder Ausdruck
test('Sättigung und Einzelverkäufe liefern denselben Gesamtpreis',()=>{  // ↳ Ruft test auf.
 const s=newFarm();s.bag.tomato[1]=18  // ↳ Setzt s auf newFarm();s.bag.tomato[1]=18
 const alt=structuredClone(s),q=quote(s,'tomato',1,18),initial=price(s,'tomato')  // ↳ Setzt alt auf structuredClone(s),q=quote(s,'toma…
 assert(sell(s,'tomato',1,18).ok)  // ↳ Ruft assert auf.
 for(let i=0;i<18;i++)assert(sell(alt,'tomato',1,1).ok)  // ↳ Steuert die Schleife mit let…
 assert.equal(alt.money,s.money);assert.equal(s.money,250+q)  // ↳ Prüft die Voraussetzung alt.money,s.money);assert.equal(s.money,250+q)
 const low=price(s,'tomato');assert(initial>low)  // ↳ Setzt low auf price(s,'tomato');assert(initial>l…
 finishDay(s);assert(price(s,'tomato')>low)  // ↳ Ruft finishDay auf.
 s.options.market=false;assert.equal(price(s,'tomato'),GOODS.tomato.base)  // ↳ Setzt s.options.market auf false;assert.equal(price(s,'tomato…
})  // ↳ Ende von Block oder Ausdruck
test('Kein Überlauf oder Warenverlust bei vollem Lager',()=>{  // ↳ Ruft test auf.
 const s=newFarm()  // ↳ Setzt s auf newFarm()
 s.bag.egg[0]=24;s.house.egg[0]=59  // ↳ Setzt s.bag.egg[0] auf 24;s.house.egg[0]=59
 const t=s.tiles[0]  // ↳ Setzt t auf s.tiles[0]
 assert(!use(s,'basket',t).ok);assert(ready(t))  // ↳ Ruft assert auf.
 assert(!transfer(s,'bag','egg',0,2).ok)  // ↳ Ruft assert auf.
 assert(sell(s,'egg',0,1).ok)  // ↳ Ruft assert auf.
 attempt(s,'basket',t)  // ↳ Ruft attempt auf.
 assert.equal(used(s,'bag'),24);assert.equal(used(s,'house'),60)  // ↳ Prüft die Voraussetzung used(s,'bag'),24);assert.equal(used(s,'house'),6…
 assert(buy(s,'house').ok);assert.equal(free(s,'house'),40)  // ↳ Ruft assert auf.
 assert(!buy(s,'carrot',-1).ok);assert(!buy(s,'radish',100).ok)  // ↳ Ruft assert auf.
 assert(!sell(s,'egg',0,0).ok);assert(!sell(s,'egg',0,999).ok)  // ↳ Ruft assert auf.
 validate(s)  // ↳ Ruft validate auf.
})  // ↳ Ende von Block oder Ausdruck
test('Kalender und Jahreswechsel mit geänderter Saisonlänge',()=>{  // ↳ Ruft test auf.
 const s=newFarm()  // ↳ Setzt s auf newFarm()
 for(let i=0;i<16;i++)finishDay(s)  // ↳ Steuert die Schleife mit let i=0;i<16;i++)finishDay(s)
 assert.deepEqual(dateInfo(s),{year:1,season:1,date:3})  // ↳ Prüft die Voraussetzung dateInfo(s),{year:1,season:1,date:3})
 changeLength(s,7)  // ↳ Ruft changeLength auf.
 assert.deepEqual(dateInfo(s),{year:1,season:1,date:3})  // ↳ Prüft die Voraussetzung dateInfo(s),{year:1,season:1,date:3})
 for(let i=0;i<19;i++)finishDay(s)  // ↳ Steuert die Schleife mit let i=0;i<19;i++)finishDay(s)
 assert.deepEqual(dateInfo(s),{year:2,season:0,date:1})  // ↳ Prüft die Voraussetzung dateInfo(s),{year:2,season:0,date:1})
})  // ↳ Ende von Block oder Ausdruck
test('Wegfindung um den Stall und Tastaturbewegung',()=>{  // ↳ Ruft test auf.
 const p={x:1110,y:638},b={x:1344,y:638}  // ↳ Setzt p auf {x:1110,y:638},b={x:1344,y:638}
 const points=route(p,b,[])  // ↳ Setzt points auf route(p,b,[])
 assert(points.length>1);assert(points.every(t=>canWalk(t)));assert(distance(points.at(-1),b)<.4)  // ↳ Ruft assert auf.
 const s=newFarm(),u={stride:0};clearJobs(u)  // ↳ Setzt s auf newFarm(),u={stride:0};clearJobs(u…
 advance(s,u,.05,new Set(['w']),()=>{});assert(s.player.y<551)  // ↳ Ruft advance auf.
 const done=[]  // ↳ Setzt done auf []
 enqueue(u,{tool:'basket',point:s.tiles[0]});enqueue(u,{tool:'basket',point:s.tiles[1]})  // ↳ Ruft enqueue auf.
 for(let i=0;i<200;i++)advance(s,u,.03,new Set(),(job,reachable)=>{assert(reachable);done.push(job.point.id);attempt(s,job.tool,job.point)})  // ↳ Steuert die Schleife mit let i=0;i<200;i++)advance(s,u,.03,new…
 assert.deepEqual(done,[1,2])  // ↳ Prüft die Voraussetzung done,[1,2])
 assert.equal(amount(s,'tomato'),4)  // ↳ Prüft die Voraussetzung amount(s,'tomato'),4)
})  // ↳ Ende von Block oder Ausdruck
test('Reproduzierbare Simulation über 600 Tage und begrenzte Historie',()=>{  // ↳ Ruft test auf.
 const s=newFarm(),a=structuredClone(s)  // ↳ Setzt s auf newFarm(),a=structuredClone(s)
 for(let i=0;i<600;i++){  // ↳ Steuert die Schleife mit let i=0;i<600;i++)
  finishDay(s);finishDay(a)  // ↳ Ruft finishDay auf.
  if(i%30===0)validate(s)  // ↳ Prüft die Bedingung (i%30===0)validate(s)
 }  // ↳ Ende von Block oder Ausdruck
 assert.deepEqual(s,a);assert.equal(s.reports.length,112);assert.equal(s.market.egg.history.length,28)  // ↳ Prüft die Voraussetzung s,a);assert.equal(s.reports.length,112);assert.e…
 assert.deepEqual(roundTrip(s),s)  // ↳ Prüft die Voraussetzung roundTrip(s),s)
})  // ↳ Ende von Block oder Ausdruck
test('Drei getrennte Speicherplätze, Wiederherstellung und Schemawechsel',()=>{  // ↳ Ruft test auf.
 const m=new Map(),db=new Saves({getItem:k=>m.get(k),setItem:(k,v)=>m.set(k,v)})  // ↳ Setzt m auf new Map(),db=new…
 for(let i=1;i<=3;i++)db.write(i,newFarm('Hof '+i))  // ↳ Steuert die Schleife mit let i=1;i<=3;i++)db.write(i,newFarm('Hof '+i))
 assert.equal(db.active(),3)  // ↳ Prüft die Voraussetzung db.active(),3)
 const s=db.read(1).state;finishDay(s);db.write(1,s)  // ↳ Setzt s auf db.read(1).state;finishDay(s);db.w…
 assert.equal(db.read(1).state.day,2);assert.equal(db.read(3).state.name,'Hof 3')  // ↳ Prüft die Voraussetzung db.read(1).state.day,2);assert.equal(db.read(3).…
 m.set('bloom.prosper.v1.1','kaputt')  // ↳ Ruft m.set auf.
 assert(db.read(1).recovered);assert.equal(db.read(1).state.day,1)  // ↳ Ruft assert auf.
 const old=newFarm();old.schema=1;delete old.record;delete old.undo  // ↳ Setzt old auf newFarm();old.schema=1;delete…
 const out=roundTrip(old);assert.equal(out.schema,SCHEMA);assert.equal(out.record.gain,0)  // ↳ Setzt out auf roundTrip(old);assert.equal(out.sc…
})  // ↳ Ende von Block oder Ausdruck
test('Beschädigte, fremde und unplausible Daten werden abgelehnt',()=>{  // ↳ Ruft test auf.
 const s=newFarm()  // ↳ Setzt s auf newFarm()
 assert.throws(()=>unpack(pack(s).replace('Sonnenhof','Fremder Hof')))  // ↳ Prüft die Voraussetzung ()=>unpack(pack(s).replace('Sonnenhof','Fremder…
 for(const damage of [a=>a.schema=99,a=>a.seeds.berry=-1,a=>a.bag.egg=[88,0,0],a=>a.player.x=null,a=>a.tiles[0].crop='falsch',a=>a.orders[0].customer=50,a=>a.tiles.push({...a.tiles[1]})]){  // ↳ Steuert die Schleife mit const damage of…
  const f=structuredClone(s);damage(f);assert.throws(()=>roundTrip(f))  // ↳ Setzt f auf structuredClone(s);damage(f);asser…
 }  // ↳ Ende von Block oder Ausdruck
})  // ↳ Ende von Block oder Ausdruck
