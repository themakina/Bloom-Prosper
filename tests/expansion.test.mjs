import {test} from 'node:test'  // ↳ Bindet {test} from 'node:test' ein.
import assert from 'node:assert/strict'  // ↳ Bindet assert from 'node:assert/strict' ein.
import {readFileSync} from 'node:fs'  // ↳ Bindet {readFileSync} from 'node:fs' ein.
import {CROPS,DEMAND,RECIPES,SCHEMA} from '../src/data.mjs'  // ↳ Bindet {CROPS,DEMAND,RECIPES,SCHEMA} from… ein.
import {perform,newFarm,finishDay,buy,collectJar,cook,claim,quote,sell,amount,quality,undo,wet,relocate,obstacles} from '../src/sim.mjs'  // ↳ Bindet {perform,newFarm,finishDay,buy,collectJar,cook,c… ein.
import {estimate,moisture,plan} from '../src/soil.mjs'  // ↳ Bindet {estimate,moisture,plan} from '../src/soil.mjs' ein.
import {positions,destination,buildPlan} from '../src/layout.mjs'  // ↳ Bindet {positions,destination,buildPlan} from… ein.
import {rectangle,fromLocal,inBox,spot,overlap,onLawn,route,canWalk} from '../src/world.mjs'  // ↳ Bindet {rectangle,fromLocal,inBox,spot,overlap,onLawn,r… ein.
import {validate,pack,unpack} from '../src/saves.mjs'  // ↳ Bindet {validate,pack,unpack} from '../src/saves.mjs' ein.

const cycle=s=>unpack(pack(s)).state  // ↳ Setzt cycle auf s=>unpack(pack(s)).state
const use=(s,tool,point,choice)=>assert(perform(s,{tool,point,choice}).ok,tool)  // ↳ Setzt use auf (s,tool,point,choice)=>assert(perf…
const fixture=version=>unpack(readFileSync(new URL('./fixtures/'+version+'.json',import.meta.url),'utf8')).state  // ↳ Setzt fixture auf version=>unpack(readFileSync(new…
const digest=s=>JSON.stringify(s)  // ↳ Setzt digest auf s=>JSON.stringify(s)
test('Echter Export aus 0.1.0 bleibt mit Hof, Bilanz, Vorräten und Bauhistorie nutzbar',()=>{  // ↳ Ruft test auf.
 const s=fixture('0.1.0')  // ↳ Setzt s auf fixture('0.1.0')
 assert.equal(s.schema,SCHEMA);assert.equal(s.name,'Apfelhain · 0.1.0')  // ↳ Prüft die Voraussetzung s.schema,SCHEMA);assert.equal(s.name,'Apfelhain…
 assert.equal(s.day,2);assert.equal(s.money,283);assert.equal(s.rng,1882703705)  // ↳ Prüft die Voraussetzung s.day,2);assert.equal(s.money,283);assert.equal(…
 assert.equal(s.options.reserve,false);assert.equal(s.options.nutrients,false)  // ↳ Prüft die Voraussetzung s.options.reserve,false);assert.equal(s.options.…
 assert.equal(s.bag.egg[1],1);assert.equal(s.house.egg[1],1)  // ↳ Prüft die Voraussetzung s.bag.egg[1],1);assert.equal(s.house.egg[1],1)
 assert.equal(s.reports[0].log.sales.radish,3);assert.equal(s.reports[0].profit,61)  // ↳ Prüft die Voraussetzung s.reports[0].log.sales.radish,3);assert.equal(s.…
 assert.equal(s.tiles[10].feed,true);assert.equal(s.tiles[10].age,1)  // ↳ Prüft die Voraussetzung s.tiles[10].feed,true);assert.equal(s.tiles[10].…
 assert.deepEqual(cycle(s),s)  // ↳ Prüft die Voraussetzung cycle(s),s)
 assert(undo(s).ok);assert.equal(s.tiles.at(-1).soil.n,70)  // ↳ Ruft assert auf.
 assert(undo(s).ok);assert.equal(s.money,311)  // ↳ Ruft assert auf.
 use(s,'water',s.tiles[10]);s.forecast='sun';finishDay(s)  // ↳ Ruft use auf.
 assert.equal(s.tiles[10].age,2);assert(!wet(s,s.tiles[10]))  // ↳ Prüft die Voraussetzung s.tiles[10].age,2);assert(!wet(s,s.tiles[10]))
 assert.equal(s.tiles[10].soil.n,70)  // ↳ Prüft die Voraussetzung s.tiles[10].soil.n,70)
 validate(s)  // ↳ Ruft validate auf.
})  // ↳ Ende von Block oder Ausdruck
test('Nährstoff- und Wasserbedarf aller Sorten, Restfeuchte und Trockenpause',()=>{  // ↳ Ruft test auf.
 for(const [k,d] of Object.entries(DEMAND)){  // ↳ Steuert die Schleife mit const [k,d] of Object.entries(DEMAND))
  const s=newFarm(),t=s.tiles[13]  // ↳ Setzt s auf newFarm(),t=s.tiles[13]
  use(s,'seed',t,k);use(s,'water',t)  // ↳ Ruft use auf.
  assert.equal(moisture(s,t),100)  // ↳ Prüft die Voraussetzung moisture(s,t),100)
  finishDay(s)  // ↳ Ruft finishDay auf.
  assert.deepEqual(t.soil,{n:70-d.n,p:70-d.p,k:70-d.k,moisture:100-d.water,deficit:false})  // ↳ Prüft die Voraussetzung t.soil,{n:70-d.n,p:70-d.p,k:70-d.k,moisture:100-…
  assert.equal(wet(s,t),d.water<=50)  // ↳ Prüft die Voraussetzung wet(s,t),d.water<=50)
  finishDay(s)  // ↳ Ruft finishDay auf.
  assert.equal(t.age,d.water<=50?2:1)  // ↳ Prüft die Voraussetzung t.age,d.water<=50?2:1)
  assert.equal(t.soil.k,70-t.age*d.k)  // ↳ Prüft die Voraussetzung t.soil.k,70-t.age*d.k)
  assert.deepEqual(cycle(s),s)  // ↳ Prüft die Voraussetzung cycle(s),s)
 }  // ↳ Ende von Block oder Ausdruck
 assert.deepEqual(Object.keys(DEMAND),Object.keys(CROPS))  // ↳ Prüft die Voraussetzung Object.keys(DEMAND),Object.keys(CROPS))
})  // ↳ Ende von Block oder Ausdruck
test('Wasserquellen addieren sich nicht, Regner wirkt nur am Ziel',()=>{  // ↳ Ruft test auf.
 const s=newFarm(),t=s.tiles[13]  // ↳ Setzt s auf newFarm(),t=s.tiles[13]
 use(s,'seed',t,'tomato')  // ↳ Ruft use auf.
 use(s,'build',{x:504,y:642},'sprinkler')  // ↳ Ruft use auf.
 const sprinkler=s.tiles.at(-1)  // ↳ Setzt sprinkler auf s.tiles.at(-1)
 assert(wet(s,t))  // ↳ Ruft assert auf.
 assert(relocate(s,[{id:sprinkler.id,x:972,y:700}]).ok)  // ↳ Ruft assert auf.
 assert(!wet(s,t));assert(undo(s).ok);assert(wet(s,t))  // ↳ Ruft assert auf.
 s.weather='rain';finishDay(s)  // ↳ Setzt s.weather auf 'rain';finishDay(s)
 assert.equal(t.age,1);assert.equal(t.soil.moisture,40)  // ↳ Prüft die Voraussetzung t.age,1);assert.equal(t.soil.moisture,40)
})  // ↳ Ende von Block oder Ausdruck
test('Bodenmangel mindert die Qualität einmal. Kompost und Brache helfen.',()=>{  // ↳ Ruft test auf.
 const s=newFarm(),t=s.tiles[13]  // ↳ Setzt s auf newFarm(),t=s.tiles[13]
 s.options.weeds=false  // ↳ Setzt s.options.weeds auf false
 t.soil.n=1  // ↳ Setzt t.soil.n auf 1
 use(s,'seed',t,'pumpkin')  // ↳ Ruft use auf.
 for(let i=0;i<2;i++){s.weather='rain';finishDay(s)}  // ↳ Steuert die Schleife mit let i=0;i<2;i++){s.weather='rain';finishDay(s)}
 assert(t.soil.deficit);assert.equal(quality(t),0);assert.equal(t.soil.n,0)  // ↳ Ruft assert auf.
 const a=cycle(s)  // ↳ Setzt a auf cycle(s)
 a.options.nutrients=false;assert.equal(quality(a.tiles[13],a.options),1)  // ↳ Setzt a.options.nutrients auf false;assert.equal(quality(a.tiles…
 use(s,'compost',t);assert.equal(quality(t),2)  // ↳ Ruft use auf.
 assert.equal(t.soil.n,40);assert.equal(t.soil.k,82)  // ↳ Prüft die Voraussetzung t.soil.n,40);assert.equal(t.soil.k,82)
 assert(!perform(s,{tool:'compost',point:t}).ok)  // ↳ Ruft assert auf.
 for(let i=0;i<3;i++){s.weather='rain';finishDay(s)}  // ↳ Steuert die Schleife mit let i=0;i<3;i++){s.weather='rain';finishDay(s)}
 use(s,'basket',t);assert.equal(s.bag.pumpkin[2],1);assert.equal(t.soil.n,4)  // ↳ Ruft use auf.
 finishDay(s);assert.equal(t.soil.n,10)  // ↳ Ruft finishDay auf.
 for(let i=0;i<15;i++)finishDay(s)  // ↳ Steuert die Schleife mit let i=0;i<15;i++)finishDay(s)
 assert.equal(t.soil.n,70)  // ↳ Prüft die Voraussetzung t.soil.n,70)
})  // ↳ Ende von Block oder Ausdruck
test('Fruchtfolge berücksichtigt Nachernte und Familien. Nur passende Saat löscht den Plan.',()=>{  // ↳ Ruft test auf.
 const s=newFarm(),t=s.tiles[15],empty=s.tiles[13]  // ↳ Setzt s auf newFarm(),t=s.tiles[15],empty=s.ti…
 assert.equal(t.crop,'sunflower')  // ↳ Prüft die Voraussetzung t.crop,'sunflower')
 assert(!estimate(t,'lettuce').bonus);assert(estimate(t,'carrot').bonus)  // ↳ Ruft assert auf.
 assert(!plan(s,t.id,'foo').ok);assert(!plan(s,s.tiles.at(-1).id,'carrot').ok)  // ↳ Ruft assert auf.
 assert(plan(s,t.id,'carrot').ok);assert.equal(cycle(s).tiles[15].plan,'carrot')  // ↳ Ruft assert auf.
 use(s,'basket',t);assert.equal(t.plan,'carrot')  // ↳ Ruft use auf.
 use(s,'seed',t,'carrot');assert.equal(t.plan,'');assert.equal(quality(t),2)  // ↳ Ruft use auf.
 plan(s,empty.id,'radish');use(s,'seed',empty,'tomato')  // ↳ Ruft plan auf.
 assert.equal(empty.plan,'radish')  // ↳ Prüft die Voraussetzung empty.plan,'radish')
 assert(estimate(empty,'radish').missing.includes('k'))  // ↳ Ruft assert auf.
 assert(plan(s,empty.id,'').ok)  // ↳ Ruft assert auf.
})  // ↳ Ende von Block oder Ausdruck
test('Beide Rezepte verbrauchen Bestand und Kosten genau einmal und lassen sich verkaufen',()=>{  // ↳ Ruft test auf.
 for(const [k,v] of Object.entries(RECIPES)){  // ↳ Steuert die Schleife mit const [k,v] of Object.entries(RECIPES))
  let s=newFarm()  // ↳ Setzt s auf newFarm()
  s.bag[v.input][2]=1;s.house[v.input][2]=v.count-1  // ↳ Ergänzt den aktuellen Ausdruck um s.bag[v.input][2]=1;s.house[v.input]…
  assert(!cook(s,k,2).ok);assert(buy(s,'kitchen').ok);assert(!buy(s,'kitchen').ok)  // ↳ Ruft assert auf.
  assert(!cook(s,k,1).ok);assert(cook(s,k,2).ok)  // ↳ Ruft assert auf.
  const id=s.kitchen[0].id  // ↳ Setzt id auf s.kitchen[0].id
  assert.equal(amount(s,v.input),0);assert.equal(s.money,160-v.cost)  // ↳ Prüft die Voraussetzung amount(s,v.input),0);assert.equal(s.money,160-v.…
  assert(!cook(s,k,2).ok)  // ↳ Ruft assert auf.
  for(let i=0;i<v.nights;i++){  // ↳ Steuert die Schleife mit let i=0;i<v.nights;i++)
   assert(!collectJar(s,id).ok)  // ↳ Ruft assert auf.
   s=cycle(s)  // ↳ Setzt s auf cycle(s)
   const r=finishDay(s)  // ↳ Setzt r auf finishDay(s)
   assert.equal(r.log.made[k]||0,i===v.nights-1?1:0)  // ↳ Prüft die Voraussetzung r.log.made[k]||0,i===v.nights-1?1:0)
   assert.equal(r.minus,i===0?90+v.cost:0)  // ↳ Prüft die Voraussetzung r.minus,i===0?90+v.cost:0)
  }  // ↳ Ende von Block oder Ausdruck
  finishDay(s);assert.deepEqual(s.reports.at(-1).log.made,{})  // ↳ Ruft finishDay auf.
  s=cycle(s)  // ↳ Setzt s auf cycle(s)
  assert(collectJar(s,id).ok);assert(!collectJar(s,id).ok)  // ↳ Ruft assert auf.
  assert.equal(s.bag[k][2],1);assert.equal(s.kitchen.length,0)  // ↳ Prüft die Voraussetzung s.bag[k][2],1);assert.equal(s.kitchen.length,0)
  const earned=quote(s,k,2,1)  // ↳ Setzt earned auf quote(s,k,2,1)
  assert(sell(s,k,2,1).ok)  // ↳ Ruft assert auf.
  assert.equal(s.money,160-v.cost+earned);assert.equal(amount(s,k),0)  // ↳ Prüft die Voraussetzung s.money,160-v.cost+earned);assert.equal(amount(s…
  assert.equal(finishDay(s).plus,earned)  // ↳ Prüft die Voraussetzung finishDay(s).plus,earned)
  validate(s)  // ↳ Ruft validate auf.
 }  // ↳ Ende von Block oder Ausdruck
})  // ↳ Ende von Block oder Ausdruck
test('Küchenplätze, Reihenfolge, Laden, volles Lager und Lieferung ohne Materialverlust',()=>{  // ↳ Ruft test auf.
 const s=newFarm()  // ↳ Setzt s auf newFarm()
 buy(s,'kitchen')  // ↳ Ruft buy auf.
 s.bag.berry[1]=4;s.bag.tomato[0]=6;s.money=2  // ↳ Setzt s.bag.berry[1] auf 4;s.bag.tomato[0]=6;s.money=2
 const before=digest(s);assert(!cook(s,'jam',1).ok);assert.equal(digest(s),before)  // ↳ Setzt before auf digest(s);assert(!cook(s,'jam',1).…
 s.money=160  // ↳ Setzt s.money auf 160
 for(const [k,q] of [['jam',1],['sauce',0],['sauce',0]])assert(cook(s,k,q).ok)  // ↳ Steuert die Schleife mit const [k,q] of…
 const full=digest(s)  // ↳ Setzt full auf digest(s)
 assert(!cook(s,'jam',1).ok);assert.equal(digest(s),full)  // ↳ Ruft assert auf.
 finishDay(s);assert.deepEqual(s.kitchen.map(j=>j.left),[1,1,1])  // ↳ Ruft finishDay auf.
 finishDay(s);assert.deepEqual(s.kitchen.map(j=>j.left),[0,1,1])  // ↳ Ruft finishDay auf.
 finishDay(s);finishDay(s)  // ↳ Ruft finishDay auf.
 s.bag.carrot[1]=22;s.house.egg[1]=60  // ↳ Setzt s.bag.carrot[1] auf 22;s.house.egg[1]=60
 const state=cycle(s),id=state.kitchen[0].id  // ↳ Setzt state auf cycle(s),id=state.kitchen[0].id
 assert(!collectJar(state,id).ok);assert.equal(state.kitchen.length,3)  // ↳ Ruft assert auf.
 assert(sell(state,'egg',1,3).ok)  // ↳ Ruft assert auf.
 for(const j of [...state.kitchen])assert(collectJar(state,j.id).ok)  // ↳ Steuert die Schleife mit const j of…
 assert.equal(state.house.sauce[0],2);assert.equal(state.house.jam[1],1)  // ↳ Prüft die Voraussetzung state.house.sauce[0],2);assert.equal(state.house…
 const order={id:state.next++,k:'sauce',customer:0,n:2,reward:171}  // ↳ Setzt order auf {id:state.next++,k:'sauce',custome…
 state.orders[0]=order  // ↳ Setzt state.orders[0] auf order
 assert(claim(state,order.id).ok);assert(!claim(state,order.id).ok)  // ↳ Ruft assert auf.
 assert.equal(amount(state,'sauce'),0);assert.equal(amount(state,'jam'),1)  // ↳ Prüft die Voraussetzung amount(state,'sauce'),0);assert.equal(amount(sta…
 validate(state)  // ↳ Ruft validate auf.
})  // ↳ Ende von Block oder Ausdruck
test('Flächen laufen auch rückwärts und diagonal in kollisionsfreien Schlangenlinien',()=>{  // ↳ Ruft test auf.
 for(const diag of [false,true])for(const x of [3,-3]){  // ↳ Steuert die Schleife mit const diag of [false,true])for(const x of…
  const a={x:401.25,y:650.32,diag}  // ↳ Setzt a auf {x:401.25,y:650.32,diag}
  const grid=rectangle(a,fromLocal(a,x,-2))  // ↳ Setzt grid auf rectangle(a,fromLocal(a,x,-2))
  assert.equal(grid.length,12)  // ↳ Prüft die Voraussetzung grid.length,12)
  for(const [i,t] of grid.entries())assert(!grid.slice(0,i).some(o=>overlap(o,t)))  // ↳ Steuert die Schleife mit const [i,t] of…
  assert.deepEqual(grid.at(-1),fromLocal(a,x,-2))  // ↳ Prüft die Voraussetzung grid.at(-1),fromLocal(a,x,-2))
 }  // ↳ Ende von Block oder Ausdruck
})  // ↳ Ende von Block oder Ausdruck
test('Gemischte Gruppe bewegt sich vollständig oder gar nicht. Undo erhält spätere Änderungen.',()=>{  // ↳ Ruft test auf.
 const s=newFarm(),tiles=inBox(s.tiles,{x:440,y:590},{x:171,y:565})  // ↳ Setzt s auf newFarm(),tiles=inBox(s.tiles,{x:4…
 assert.equal(tiles.length,4)  // ↳ Prüft die Voraussetzung tiles.length,4)
 const before=positions(tiles)  // ↳ Setzt before auf positions(tiles)
 const first=tiles[0],bad=digest(s)  // ↳ Setzt first auf tiles[0],bad=digest(s)
 for(const p of [{x:348,y:584},{x:740,y:506},{x:426,y:908}]){  // ↳ Steuert die Schleife mit const p of…
  assert(!relocate(s,positions(destination(tiles,p,true))).ok)  // ↳ Ruft assert auf.
  assert.equal(digest(s),bad)  // ↳ Prüft die Voraussetzung digest(s),bad)
 }  // ↳ Ende von Block oder Ausdruck
 const pts=positions(destination(tiles,{x:first.x,y:642},false))  // ↳ Setzt pts auf positions(destination(tiles,{x:fir…
 assert(relocate(s,pts).ok);assert.deepEqual(positions(tiles),pts)  // ↳ Ruft assert auf.
 assert.equal(s.money,250);assert.equal(s.stats.built,0)  // ↳ Prüft die Voraussetzung s.money,250);assert.equal(s.stats.built,0)
 use(s,'basket',first)  // ↳ Ruft use auf.
 plan(s,first.id,'carrot')  // ↳ Ruft plan auf.
 const moved=cycle(s)  // ↳ Setzt moved auf cycle(s)
 assert(undo(moved).ok)  // ↳ Ruft assert auf.
 const restored=moved.tiles.find(t=>t.id===first.id)  // ↳ Setzt restored auf moved.tiles.find(t=>t.id===first.i…
 assert.equal(restored.y,584);assert.equal(restored.crop,'');assert.equal(restored.plan,'carrot')  // ↳ Prüft die Voraussetzung restored.y,584);assert.equal(restored.crop,'');a…
 assert.equal(moved.bag.radish[1],1);assert.equal(moved.undo.length,0)  // ↳ Prüft die Voraussetzung moved.bag.radish[1],1);assert.equal(moved.undo.l…
 validate(moved)  // ↳ Ruft validate auf.
})  // ↳ Ende von Block oder Ausdruck
test('Freies Versetzen, Entfernen und beide Rücknahmen über einen Neustart',()=>{  // ↳ Ruft test auf.
 const s=newFarm(),t=s.tiles[13]  // ↳ Setzt s auf newFarm(),t=s.tiles[13]
 assert(relocate(s,[{id:t.id,x:505.2,y:677.3}]).ok)  // ↳ Ruft assert auf.
 use(s,'remove',t)  // ↳ Ruft use auf.
 const saved=cycle(s)  // ↳ Setzt saved auf cycle(s)
 assert(undo(saved).ok);assert.equal(saved.tiles.at(-1).x,505.2)  // ↳ Ruft assert auf.
 assert(undo(saved).ok);assert.equal(saved.tiles.at(-1).x,504)  // ↳ Ruft assert auf.
 assert(!relocate(saved,[{id:s.tiles.find(v=>v.kind==='bench').id,x:755,y:551}]).ok)  // ↳ Ruft assert auf.
 validate(saved)  // ↳ Ruft validate auf.
})  // ↳ Ende von Block oder Ausdruck
test('Falsche Boden-, Plan-, Küchen- und Verschiebedaten werden abgewiesen',()=>{  // ↳ Ruft test auf.
 const s=newFarm();buy(s,'kitchen');s.bag.berry[0]=2;cook(s,'jam',0)  // ↳ Setzt s auf newFarm();buy(s,'kitchen');s.bag.b…
 assert(relocate(s,[{id:14,x:504,y:642}]).ok)  // ↳ Ruft assert auf.
 for(const damage of [  // ↳ Steuert die Schleife mit const damage of [
  a=>a.tiles[0].soil.moisture=101,a=>a.tiles[0].soil.p=-1,a=>a.tiles[0].plan='jam',  // ↳ Ergänzt den aktuellen Ausdruck um a=>a.tiles[0].soil.moisture=101,a=>a…
  a=>a.kitchen[0].id=2,a=>a.kitchen[0].left=3,a=>a.kitchen[0].k='no',  // ↳ Ergänzt den aktuellen Ausdruck um a=>a.kitchen[0].id=2,a=>a.kitchen[0]…
  a=>a.up.kitchen=0,a=>a.log.made={jam:2},a=>a.undo[0].moved[0].id=98,  // ↳ Ergänzt den aktuellen Ausdruck um a=>a.up.kitchen=0,a=>a.log.made={jam…
  a=>a.undo[0].moved.push({id:15,x:426,y:700})  // ↳ Ergänzt den aktuellen Ausdruck um a=>a.undo[0].moved.push({id:15,x:426…
 ]){  // ↳ Ende von Block oder Ausdruck
  const copy=structuredClone(s)  // ↳ Setzt copy auf structuredClone(s)
  damage(copy);assert.throws(()=>cycle(copy))  // ↳ Ruft damage auf.
 }  // ↳ Ende von Block oder Ausdruck
})  // ↳ Ende von Block oder Ausdruck
test('Flächenvorschau berücksichtigt laufende Kosten, belegte Zellen und Auftragsgrenze',()=>{  // ↳ Ruft test auf.
 const s=newFarm(),a={x:270,y:642,diag:false}  // ↳ Setzt s auf newFarm(),a={x:270,y:642,diag:fals…
 const points=rectangle(a,{x:426,y:700}),u={tool:'build',build:'lamp',jobs:[]}  // ↳ Setzt points auf rectangle(a,{x:426,y:700}),u={tool…
 s.money=84  // ↳ Setzt s.money auf 84
 u.jobs.push({tool:'build',choice:'lamp',point:points[0]})  // ↳ Ruft u.jobs.push auf.
 const v=buildPlan(s,u,points)  // ↳ Setzt v auf buildPlan(s,u,points)
 assert.deepEqual(v.preview.map(p=>p.bad),[true,false,false,true,true,true])  // ↳ Prüft die Voraussetzung v.preview.map(p=>p.bad),[true,false,false,true,t…
 assert.equal(v.count,2);assert.equal(v.cost,56)  // ↳ Prüft die Voraussetzung v.count,2);assert.equal(v.cost,56)
 u.jobs=Array.from({length:79},()=>({tool:'water'}))  // ↳ Setzt u.jobs auf Array.from({length:79},()=>({tool:…
 u.tool='hoe'  // ↳ Setzt u.tool auf 'hoe'
 assert.equal(buildPlan(s,u,points).count,1)  // ↳ Prüft die Voraussetzung buildPlan(s,u,points).count,1)
})  // ↳ Ende von Block oder Ausdruck
test('Freie Lage bei dichtem Ausbau, schmale Durchgänge, gesperrtes Ziel und Tastatur am Zaun',()=>{  // ↳ Ruft test auf.
 const s=newFarm()  // ↳ Setzt s auf newFarm()
 s.tiles=[];s.money=10000  // ↳ Setzt s.tiles auf [];s.money=10000
 for(let x=192.3;x<1300;x+=78)for(let y=410.1;y<=760;y+=58){  // ↳ Steuert die Schleife mit let x=192.3;x<1300;x+=78)for(let…
  const p={x,y,diag:false}  // ↳ Setzt p auf {x,y,diag:false}
  if(!onLawn(p)||y>525&&y<527)continue  // ↳ Prüft die Bedingung (!onLawn(p)||y>525&&y<527)continue
  assert(!spot(s,p));use(s,'build',p,'fence')  // ↳ Ruft assert auf.
 }  // ↳ Ende von Block oder Ausdruck
 assert.equal(s.tiles.length,58)  // ↳ Prüft die Voraussetzung s.tiles.length,58)
 assert.deepEqual(cycle(s),s)  // ↳ Prüft die Voraussetzung cycle(s),s)
 const blocks=obstacles(s),target={x:1285,y:526}  // ↳ Setzt blocks auf obstacles(s),target={x:1285,y:526}
 assert.equal(route({x:208,y:526},target,blocks).length,1)  // ↳ Prüft die Voraussetzung route({x:208,y:526},target,blocks).length,1)
 const blocked=s.tiles[0]  // ↳ Setzt blocked auf s.tiles[0]
 const path=route(s.player,blocked,blocks)  // ↳ Setzt path auf route(s.player,blocked,blocks)
 assert(path.length);assert(path.every(p=>canWalk(p,blocks)))  // ↳ Ruft assert auf.
 assert(!canWalk(blocked,blocks))  // ↳ Ruft assert auf.
 const fence=s.tiles.find(t=>t.x===348.3&&t.y>580&&t.y<590)  // ↳ Setzt fence auf s.tiles.find(t=>t.x===348.3&&t.y>5…
 Object.assign(s.player,{x:fence.x,y:fence.y-31})  // ↳ Ruft Object.assign auf.
 assert(obstacles(s).includes(fence))  // ↳ Ruft assert auf.
 assert(!canWalk({x:fence.x,y:fence.y-20},obstacles(s)))  // ↳ Ruft assert auf.
})  // ↳ Ende von Block oder Ausdruck
test('WebKit-Export aus 0.1.1 behält Vormerkung, gemeinsam verschobene Beete und laufende Konfitüre',()=>{  // ↳ Ruft test auf.
 const s=fixture('0.1.1')  // ↳ Setzt s auf fixture('0.1.1')
 assert.equal(s.money,155)  // ↳ Prüft die Voraussetzung s.money,155)
 assert.deepEqual(s.kitchen,[{id:37,k:'jam',q:1,left:2}])  // ↳ Prüft die Voraussetzung s.kitchen,[{id:37,k:'jam',q:1,left:2}])
 assert.equal(s.tiles[13].plan,'carrot')  // ↳ Prüft die Voraussetzung s.tiles[13].plan,'carrot')
 assert.equal(s.undo.at(-1).moved.length,3)  // ↳ Prüft die Voraussetzung s.undo.at(-1).moved.length,3)
 assert(s.tiles.slice(10,13).every(t=>t.y===700))  // ↳ Ruft assert auf.
 assert(undo(s).ok)  // ↳ Ruft assert auf.
 assert(s.tiles.slice(10,13).every(t=>t.y===584))  // ↳ Ruft assert auf.
 finishDay(s);assert.equal(s.kitchen[0].left,1)  // ↳ Ruft finishDay auf.
 const b=cycle(s)  // ↳ Setzt b auf cycle(s)
 finishDay(b);assert(collectJar(b,37).ok)  // ↳ Ruft finishDay auf.
 assert.equal(b.bag.jam[1],1);assert.equal(amount(b,'berry'),0)  // ↳ Prüft die Voraussetzung b.bag.jam[1],1);assert.equal(amount(b,'berry'),0…
 assert.equal(b.record.cost,95)  // ↳ Prüft die Voraussetzung b.record.cost,95)
})  // ↳ Ende von Block oder Ausdruck
