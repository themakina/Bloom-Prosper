import {test} from 'node:test'
import assert from 'node:assert/strict'
import {readFileSync} from 'node:fs'
import {CROPS,DEMAND,RECIPES,SCHEMA} from '../src/data.mjs'
import {perform,newFarm,finishDay,buy,collectJar,cook,claim,quote,sell,amount,quality,undo,wet,relocate,obstacles} from '../src/sim.mjs'
import {estimate,moisture,plan} from '../src/soil.mjs'
import {positions,destination,buildPlan} from '../src/layout.mjs'
import {rectangle,fromLocal,inBox,spot,overlap,onLawn,route,canWalk} from '../src/world.mjs'
import {validate,pack,unpack} from '../src/saves.mjs'

const cycle=s=>unpack(pack(s)).state
const use=(s,tool,point,choice)=>assert(perform(s,{tool,point,choice}).ok,tool)
const fixture=version=>unpack(readFileSync(new URL('./fixtures/'+version+'.json',import.meta.url),'utf8')).state
const digest=s=>JSON.stringify(s)
test('Echter Export aus 0.1.0 bleibt mit Hof, Bilanz, Vorräten und Bauhistorie nutzbar',()=>{
 const s=fixture('0.1.0')
 assert.equal(s.schema,SCHEMA);assert.equal(s.name,'Apfelhain · 0.1.0')
 assert.equal(s.day,2);assert.equal(s.money,283);assert.equal(s.rng,1882703705)
 assert.equal(s.options.reserve,false);assert.equal(s.options.nutrients,false)
 assert.equal(s.bag.egg[1],1);assert.equal(s.house.egg[1],1)
 assert.equal(s.reports[0].log.sales.radish,3);assert.equal(s.reports[0].profit,61)
 assert.equal(s.tiles[10].feed,true);assert.equal(s.tiles[10].age,1)
 assert.deepEqual(cycle(s),s)
 assert(undo(s).ok);assert.equal(s.tiles.at(-1).soil.n,70)
 assert(undo(s).ok);assert.equal(s.money,311)
 use(s,'water',s.tiles[10]);s.forecast='sun';finishDay(s)
 assert.equal(s.tiles[10].age,2);assert(!wet(s,s.tiles[10]))
 assert.equal(s.tiles[10].soil.n,70)
 validate(s)
})
test('Nährstoff- und Wasserbedarf aller Sorten, Restfeuchte und Trockenpause',()=>{
 for(const [k,d] of Object.entries(DEMAND)){
  const s=newFarm(),t=s.tiles[13]
  use(s,'seed',t,k);use(s,'water',t)
  assert.equal(moisture(s,t),100)
  finishDay(s)
  assert.deepEqual(t.soil,{n:70-d.n,p:70-d.p,k:70-d.k,moisture:100-d.water,deficit:false})
  assert.equal(wet(s,t),d.water<=50)
  finishDay(s)
  assert.equal(t.age,d.water<=50?2:1)
  assert.equal(t.soil.k,70-t.age*d.k)
  assert.deepEqual(cycle(s),s)
 }
 assert.deepEqual(Object.keys(DEMAND),Object.keys(CROPS))
})
test('Wasserquellen addieren sich nicht, Regner wirkt nur am Ziel',()=>{
 const s=newFarm(),t=s.tiles[13]
 use(s,'seed',t,'tomato')
 use(s,'build',{x:504,y:642},'sprinkler')
 const sprinkler=s.tiles.at(-1)
 assert(wet(s,t))
 assert(relocate(s,[{id:sprinkler.id,x:972,y:700}]).ok)
 assert(!wet(s,t));assert(undo(s).ok);assert(wet(s,t))
 s.weather='rain';finishDay(s)
 assert.equal(t.age,1);assert.equal(t.soil.moisture,40)
})
test('Bodenmangel mindert die Qualität einmal. Kompost und Brache helfen.',()=>{
 const s=newFarm(),t=s.tiles[13]
 s.options.weeds=false
 t.soil.n=1
 use(s,'seed',t,'pumpkin')
 for(let i=0;i<2;i++){s.weather='rain';finishDay(s)}
 assert(t.soil.deficit);assert.equal(quality(t),0);assert.equal(t.soil.n,0)
 const a=cycle(s)
 a.options.nutrients=false;assert.equal(quality(a.tiles[13],a.options),1)
 use(s,'compost',t);assert.equal(quality(t),2)
 assert.equal(t.soil.n,40);assert.equal(t.soil.k,82)
 assert(!perform(s,{tool:'compost',point:t}).ok)
 for(let i=0;i<3;i++){s.weather='rain';finishDay(s)}
 use(s,'basket',t);assert.equal(s.bag.pumpkin[2],1);assert.equal(t.soil.n,4)
 finishDay(s);assert.equal(t.soil.n,10)
 for(let i=0;i<15;i++)finishDay(s)
 assert.equal(t.soil.n,70)
})
test('Fruchtfolge berücksichtigt Nachernte und Familien. Nur passende Saat löscht den Plan.',()=>{
 const s=newFarm(),t=s.tiles[15],empty=s.tiles[13]
 assert.equal(t.crop,'sunflower')
 assert(!estimate(t,'lettuce').bonus);assert(estimate(t,'carrot').bonus)
 assert(!plan(s,t.id,'foo').ok);assert(!plan(s,s.tiles.at(-1).id,'carrot').ok)
 assert(plan(s,t.id,'carrot').ok);assert.equal(cycle(s).tiles[15].plan,'carrot')
 use(s,'basket',t);assert.equal(t.plan,'carrot')
 use(s,'seed',t,'carrot');assert.equal(t.plan,'');assert.equal(quality(t),2)
 plan(s,empty.id,'radish');use(s,'seed',empty,'tomato')
 assert.equal(empty.plan,'radish')
 assert(estimate(empty,'radish').missing.includes('k'))
 assert(plan(s,empty.id,'').ok)
})
test('Beide Rezepte verbrauchen Bestand und Kosten genau einmal und lassen sich verkaufen',()=>{
 for(const [k,v] of Object.entries(RECIPES)){
  let s=newFarm()
  s.bag[v.input][2]=1;s.house[v.input][2]=v.count-1
  assert(!cook(s,k,2).ok);assert(buy(s,'kitchen').ok);assert(!buy(s,'kitchen').ok)
  assert(!cook(s,k,1).ok);assert(cook(s,k,2).ok)
  const id=s.kitchen[0].id
  assert.equal(amount(s,v.input),0);assert.equal(s.money,160-v.cost)
  assert(!cook(s,k,2).ok)
  for(let i=0;i<v.nights;i++){
   assert(!collectJar(s,id).ok)
   s=cycle(s)
   const r=finishDay(s)
   assert.equal(r.log.made[k]||0,i===v.nights-1?1:0)
   assert.equal(r.minus,i===0?90+v.cost:0)
  }
  finishDay(s);assert.deepEqual(s.reports.at(-1).log.made,{})
  s=cycle(s)
  assert(collectJar(s,id).ok);assert(!collectJar(s,id).ok)
  assert.equal(s.bag[k][2],1);assert.equal(s.kitchen.length,0)
  const earned=quote(s,k,2,1)
  assert(sell(s,k,2,1).ok)
  assert.equal(s.money,160-v.cost+earned);assert.equal(amount(s,k),0)
  assert.equal(finishDay(s).plus,earned)
  validate(s)
 }
})
test('Küchenplätze, Reihenfolge, Laden, volles Lager und Lieferung ohne Materialverlust',()=>{
 const s=newFarm()
 buy(s,'kitchen')
 s.bag.berry[1]=4;s.bag.tomato[0]=6;s.money=2
 const before=digest(s);assert(!cook(s,'jam',1).ok);assert.equal(digest(s),before)
 s.money=160
 for(const [k,q] of [['jam',1],['sauce',0],['sauce',0]])assert(cook(s,k,q).ok)
 const full=digest(s)
 assert(!cook(s,'jam',1).ok);assert.equal(digest(s),full)
 finishDay(s);assert.deepEqual(s.kitchen.map(j=>j.left),[1,1,1])
 finishDay(s);assert.deepEqual(s.kitchen.map(j=>j.left),[0,1,1])
 finishDay(s);finishDay(s)
 s.bag.carrot[1]=22;s.house.egg[1]=60
 const state=cycle(s),id=state.kitchen[0].id
 assert(!collectJar(state,id).ok);assert.equal(state.kitchen.length,3)
 assert(sell(state,'egg',1,3).ok)
 for(const j of [...state.kitchen])assert(collectJar(state,j.id).ok)
 assert.equal(state.house.sauce[0],2);assert.equal(state.house.jam[1],1)
 const order={id:state.next++,k:'sauce',customer:0,n:2,reward:171}
 state.orders[0]=order
 assert(claim(state,order.id).ok);assert(!claim(state,order.id).ok)
 assert.equal(amount(state,'sauce'),0);assert.equal(amount(state,'jam'),1)
 validate(state)
})
test('Flächen laufen auch rückwärts und diagonal in kollisionsfreien Schlangenlinien',()=>{
 for(const diag of [false,true])for(const x of [3,-3]){
  const a={x:401.25,y:650.32,diag}
  const grid=rectangle(a,fromLocal(a,x,-2))
  assert.equal(grid.length,12)
  for(const [i,t] of grid.entries())assert(!grid.slice(0,i).some(o=>overlap(o,t)))
  assert.deepEqual(grid.at(-1),fromLocal(a,x,-2))
 }
})
test('Gemischte Gruppe bewegt sich vollständig oder gar nicht. Undo erhält spätere Änderungen.',()=>{
 const s=newFarm(),tiles=inBox(s.tiles,{x:440,y:590},{x:171,y:565})
 assert.equal(tiles.length,4)
 const before=positions(tiles)
 const first=tiles[0],bad=digest(s)
 for(const p of [{x:348,y:584},{x:740,y:506},{x:426,y:908}]){
  assert(!relocate(s,positions(destination(tiles,p,true))).ok)
  assert.equal(digest(s),bad)
 }
 const pts=positions(destination(tiles,{x:first.x,y:642},false))
 assert(relocate(s,pts).ok);assert.deepEqual(positions(tiles),pts)
 assert.equal(s.money,250);assert.equal(s.stats.built,0)
 use(s,'basket',first)
 plan(s,first.id,'carrot')
 const moved=cycle(s)
 assert(undo(moved).ok)
 const restored=moved.tiles.find(t=>t.id===first.id)
 assert.equal(restored.y,584);assert.equal(restored.crop,'');assert.equal(restored.plan,'carrot')
 assert.equal(moved.bag.radish[1],1);assert.equal(moved.undo.length,0)
 validate(moved)
})
test('Freies Versetzen, Entfernen und beide Rücknahmen über einen Neustart',()=>{
 const s=newFarm(),t=s.tiles[13]
 assert(relocate(s,[{id:t.id,x:505.2,y:677.3}]).ok)
 use(s,'remove',t)
 const saved=cycle(s)
 assert(undo(saved).ok);assert.equal(saved.tiles.at(-1).x,505.2)
 assert(undo(saved).ok);assert.equal(saved.tiles.at(-1).x,504)
 assert(!relocate(saved,[{id:s.tiles.find(v=>v.kind==='bench').id,x:755,y:551}]).ok)
 validate(saved)
})
test('Falsche Boden-, Plan-, Küchen- und Verschiebedaten werden abgewiesen',()=>{
 const s=newFarm();buy(s,'kitchen');s.bag.berry[0]=2;cook(s,'jam',0)
 assert(relocate(s,[{id:14,x:504,y:642}]).ok)
 for(const damage of [
  a=>a.tiles[0].soil.moisture=101,a=>a.tiles[0].soil.p=-1,a=>a.tiles[0].plan='jam',
  a=>a.kitchen[0].id=2,a=>a.kitchen[0].left=3,a=>a.kitchen[0].k='no',
  a=>a.up.kitchen=0,a=>a.log.made={jam:2},a=>a.undo[0].moved[0].id=98,
  a=>a.undo[0].moved.push({id:15,x:426,y:700})
 ]){
  const copy=structuredClone(s)
  damage(copy);assert.throws(()=>cycle(copy))
 }
})
test('Flächenvorschau berücksichtigt laufende Kosten, belegte Zellen und Auftragsgrenze',()=>{
 const s=newFarm(),a={x:270,y:642,diag:false}
 const points=rectangle(a,{x:426,y:700}),u={tool:'build',build:'lamp',jobs:[]}
 s.money=84
 u.jobs.push({tool:'build',choice:'lamp',point:points[0]})
 const v=buildPlan(s,u,points)
 assert.deepEqual(v.preview.map(p=>p.bad),[true,false,false,true,true,true])
 assert.equal(v.count,2);assert.equal(v.cost,56)
 u.jobs=Array.from({length:79},()=>({tool:'water'}))
 u.tool='hoe'
 assert.equal(buildPlan(s,u,points).count,1)
})
test('Freie Lage bei dichtem Ausbau, schmale Durchgänge, gesperrtes Ziel und Tastatur am Zaun',()=>{
 const s=newFarm()
 s.tiles=[];s.money=10000
 for(let x=192.3;x<1300;x+=78)for(let y=410.1;y<=760;y+=58){
  const p={x,y,diag:false}
  if(!onLawn(p)||y>525&&y<527)continue
  assert(!spot(s,p));use(s,'build',p,'fence')
 }
 assert.equal(s.tiles.length,58)
 assert.deepEqual(cycle(s),s)
 const blocks=obstacles(s),target={x:1285,y:526}
 assert.equal(route({x:208,y:526},target,blocks).length,1)
 const blocked=s.tiles[0]
 const path=route(s.player,blocked,blocks)
 assert(path.length);assert(path.every(p=>canWalk(p,blocks)))
 assert(!canWalk(blocked,blocks))
 const fence=s.tiles.find(t=>t.x===348.3&&t.y>580&&t.y<590)
 Object.assign(s.player,{x:fence.x,y:fence.y-31})
 assert(obstacles(s).includes(fence))
 assert(!canWalk({x:fence.x,y:fence.y-20},obstacles(s)))
})
test('WebKit-Export aus 0.1.1 behält Vormerkung, gemeinsam verschobene Beete und laufende Konfitüre',()=>{
 const s=fixture('0.1.1')
 assert.equal(s.money,155)
 assert.deepEqual(s.kitchen,[{id:37,k:'jam',q:1,left:2}])
 assert.equal(s.tiles[13].plan,'carrot')
 assert.equal(s.undo.at(-1).moved.length,3)
 assert(s.tiles.slice(10,13).every(t=>t.y===700))
 assert(undo(s).ok)
 assert(s.tiles.slice(10,13).every(t=>t.y===584))
 finishDay(s);assert.equal(s.kitchen[0].left,1)
 const b=cycle(s)
 finishDay(b);assert(collectJar(b,37).ok)
 assert.equal(b.bag.jam[1],1);assert.equal(amount(b,'berry'),0)
 assert.equal(b.record.cost,95)
})
