import {CROPS,GOODS,DECOR,SUPPLIES,UPGRADES,INTRO,CUSTOMERS,DEFAULTS,SCHEMA,RECIPES,KITCHEN_SLOTS} from './data.mjs'
import {clamp,distance,spot,locate,overlap,covers} from './world.mjs'
import {freshSoil,moisture,waterNeed,rotated,enrich,soilNight,ELEMENTS} from './soil.mjs'
import {moveGroup} from './layout.mjs'

const keys=Object.keys
const sum=o=>Object.values(o).reduce((a,b)=>a+b,0)
const add=(o,k,n)=>{o[k]=(o[k]||0)+n}
const counts=()=>Object.fromEntries(keys(GOODS).map(k=>[k,[0,0,0]]))
const dayLog=()=>({income:{},expense:{},harvest:{},sales:{},made:{},grades:[0,0,0],grown:0,eggs:0,events:[]})
export const totals=log=>({plus:sum(log.income),minus:sum(log.expense),profit:sum(log.income)-sum(log.expense)})
export const capacity=(s,store)=>store==='bag'?24+12*s.up.bag:60+40*s.up.house
export const amount=(s,k)=>sum(s.bag[k])+sum(s.house[k])
export const used=(s,store)=>Object.values(s[store]).reduce((n,a)=>n+sum(a),0)
export const free=(s,store)=>capacity(s,store)-used(s,store)
export const room=s=>free(s,'bag')+free(s,'house')
export const ready=t=>!!t?.crop&&t.age>=CROPS[t.crop].days
export const season=s=>Math.floor(s.calendar/s.options.length)%4
export const dateInfo=s=>({year:Math.floor(s.calendar/(4*s.options.length))+1,season:season(s),date:s.calendar%s.options.length+1})
export function changeLength(s,length) {
 if(![7,14,28].includes(length))return
 s.calendar=Math.floor(s.calendar/s.options.length)*length+Math.min(s.calendar%s.options.length,length-1)
 s.options.length=length
}
export function rand(s) {
 s.rng=(Math.imul(s.rng,1664525)+1013904223)>>>0
 return s.rng/4294967296
}
function booking(s,key,n) {
 s.money+=n
 add(n<0?s.log.expense:s.log.income,key,Math.abs(n))
}
export function wet(s,t) {
 return moisture(s,t)>=waterNeed(t)
}
export function needs(s){
 const growing=s.tiles.filter(t=>t.crop&&!ready(t))
 return {dry:growing.filter(t=>!wet(s,t)).length,weeds:s.tiles.filter(t=>t.weed).length,ripe:s.tiles.filter(ready).length,empty:s.tiles.filter(t=>t.kind==='bed'&&!t.crop).length}
}
function bed(s,p){
 return {id:s.next++,kind:'bed',x:p.x,y:p.y,diag:!!p.diag,crop:'',age:0,round:0,water:false,feed:false,weed:false,last:'',care:0,soil:freshSoil(),plan:''}
}
export function newFarm(name='Sonnenhof',seed=3741) {
 const s={
  schema:SCHEMA,name,day:1,calendar:0,minutes:480,weather:'sun',forecast:'sun',rng:seed>>>0,next:1,
  money:250,health:100,xp:0,fame:0,player:{x:755,y:551,face:0,left:false},
  tiles:[],seeds:{radish:6,carrot:4,lettuce:3,tomato:2,berry:2,pumpkin:1,lavender:2,sunflower:2},
  items:{compost:5,wheat:4},bag:counts(),house:counts(),up:{bag:0,house:0,water:0,kitchen:0},kitchen:[],
  chickens:{fed:false,pet:false,eggs:2,joy:72},
  stats:{dug:0,built:0,sown:0,harvests:0,sold:0,revenue:0,orders:0,eggs:0},collection:{},
  market:{},log:dayLog(),reports:[],claimed:[],orders:[],undo:[],options:{...DEFAULTS},
  record:{profit:0,gain:0,cost:0},dailySeed:false
 }
 for(const k of keys(GOODS))s.market[k]={supply:0,interest:1,history:[]}
 const row=(x,y,list)=>list.forEach(([crop='',age=0,water=false],i)=>{
  s.tiles.push({...bed(s,{x:x+i*78,y}),crop,age,water})
 })
 row(270,468,[['tomato',4],['tomato',4],['tomato',4],['carrot',2,true],['carrot',2,true]])
 row(270,526,[['lettuce',2],['lettuce',2],['lettuce',2],['carrot',1],['carrot',1]])
 row(270,584,[['radish',2],['radish',2],['radish',2],[],[]])
 row(972,468,[['sunflower',4],['sunflower',4],['lavender',4],['lavender',4]])
 row(972,526,[['berry',3],['berry',3],['berry',1,true],['berry',1,true]])
 for(const [kind,x,y] of [['flowers',192,468],['flowers',192,526],['lamp',192,584],['bench',348,758],['flowers',270,758],['flowers',426,758],['flowers',1284,526],['lamp',1284,468],['fence',1050,758],['fence',1128,758],['flowers',1206,758]]){
  s.tiles.push({id:s.next++,kind,x,y,diag:false})
 }
 newOrder(s,'radish',3)
 newOrder(s,'egg',4)
 return s
}
const fail=msg=>({ok:false,msg})
const ok=(msg,icon,tone='good')=>({ok:true,msg,icon,tone})
export function quality(t,options=DEFAULTS){
 const tired=options.nutrients&&t.soil.deficit
 return clamp(1+Number(t.feed)+Number(rotated(t.last,t.crop))-Math.min(2,t.care)-Number(tired),0,2)
}
export function obstacles(s) {return s.tiles.filter(t=>DECOR[t.kind]?.solid&&!covers(t,s.player,.43))}
function put(s,k,q,n) {
 if(room(s)<n)return false
 const a=Math.min(n,free(s,'bag'))
 s.bag[k][q]+=a
 s.house[k][q]+=n-a
 return true
}
function take(s,k,q,n) {
 const a=Math.min(n,s.bag[k][q])
 s.bag[k][q]-=a
 s.house[k][q]-=n-a
}
function work(s,xp=1) {
 s.xp+=xp
 if(s.options.health)s.health=Math.max(15,s.health-1)
}
function remember(s,change) {
 s.undo.push(change)
 if(s.undo.length>32)s.undo.shift()
}
export function relocate(s,points){
 const r=moveGroup(s,points)
 if(r.ok)remember(s,{moved:r.old})
 return r
}
export function undo(s) {
 const u=s.undo.at(-1)
 if(!u)return fail('Heute gibt es nichts rückgängig zu machen.')
 if(u.moved){
  const r=moveGroup(s,u.moved)
  if(!r.ok)return r
 }else if(u.add){
  const t=s.tiles.find(t=>t.id===u.add)
  if(!t||t.crop||t.last||t.feed||t.plan)return fail('Dieses Beet wurde bereits genutzt.')
  s.tiles=s.tiles.filter(t=>t.id!==u.add)
  if(u.cost){s.money+=u.cost;s.log.expense.Gestaltung-=u.cost}
  const key=t.kind==='bed'?'dug':'built'
  s.stats[key]=Math.max(0,s.stats[key]-1)
 }else{
  if(s.tiles.some(t=>overlap(t,u.removed)))return fail('Der Platz ist jetzt belegt.')
  s.tiles.push(u.removed)
 }
 s.undo.pop()
 return ok('Änderung zurückgenommen','hand')
}
export function perform(s,job) {
 const {point:p,tool,choice}=job
 const t=job.id?s.tiles.find(t=>t.id===job.id):locate(s,p)
 if(tool==='hoe'||tool==='build'){
  const why=spot(s,p)
  if(why)return fail(why)
  const isBed=tool==='hoe',cost=isBed?0:DECOR[choice]?.cost
  if(!Number.isFinite(cost)||s.money<cost)return fail('Zu wenig Münzen.')
  const obj=isBed?bed(s,p):{x:p.x,y:p.y,diag:!!p.diag,kind:choice,id:s.next++}
  s.tiles.push(obj)
  if(cost)booking(s,'Gestaltung',-cost)
  s.stats[isBed?'dug':'built']++
  remember(s,{add:obj.id,cost})
  work(s,0)
  return ok(isBed?'Neues Beet':'−'+cost, isBed?'hoe':choice,'dig')
 }
 if(!t)return fail('Wähle ein Beet auf der Wiese.')
 if(tool==='remove'){
  if(t.crop)return fail('Ernte zuerst die Pflanze.')
  s.tiles.splice(s.tiles.indexOf(t),1)
  remember(s,{removed:t})
  return ok('Entfernt','remove','dig')
 }
 if(t.kind!=='bed'){
  if(t.kind==='bench'&&tool==='hand'){s.health=100;return ok('Ausgeruht','bench')}
  return fail(DECOR[t.kind].info||DECOR[t.kind].name+' · Mit dem Spaten entfernen.')
 }
 if(t.weed&&tool==='hand'){t.weed=false;work(s);return ok('Gejätet','hand')}
 if((tool==='hand'&&ready(t))||tool==='basket'){
  if(!ready(t))return fail(t.crop?'Noch nicht reif.':'Hier wächst noch nichts.')
  const k=t.crop,c=CROPS[k],q=quality(t,s.options)
  if(!put(s,k,q,c.yield))return fail('Beide Lager sind voll. Verkaufe zuerst etwas.')
  s.stats.harvests++
  add(s.collection,k,c.yield)
  add(s.log.harvest,k,c.yield)
  s.log.grades[q]+=c.yield
  work(s,3)
  t.last=k
  t.round++
  if(t.round<(c.cycles||1)){t.age=c.days-c.regrow}
  else {t.crop='';t.age=0;t.round=0}
  t.water=false;t.feed=false;t.care=0;t.weed=false;t.soil.deficit=false
  return ok('+'+c.yield+' '+c.name+(q===2?' · Premium':''),k,'harvest')
 }
 if(tool==='seed'){
  if(t.crop)return fail('Hier wächst schon etwas.')
  if(!s.seeds[choice])return fail('Kein Saatgut mehr. Der Markt hat Nachschub.')
  t.crop=choice;t.age=0;t.round=0
  if(t.plan===choice)t.plan=''
  s.seeds[choice]--;s.stats.sown++
  work(s)
  return ok(CROPS[choice].name,choice,'dig')
 }
 if(tool==='compost'){
  if(ready(t))return fail('Dünge vor der Reife.')
  if(t.feed)return fail('Bereits gedüngt.')
  if(!s.items.compost)return fail('Kompost gibt es am Markt.')
  t.feed=true
  if(s.options.nutrients)enrich(t)
  s.items.compost--
  work(s)
  return ok('Gedüngt','compost','dig')
 }
 if(tool==='water'||tool==='hand'){
  if(ready(t))return fail('Die Pflanze ist erntereif.')
  if(wet(s,t)&&!s.up.water)return fail('Das Beet ist schon feucht.')
  const group=s.up.water?s.tiles.filter(o=>o.kind==='bed'&&distance(o,t)<=1.05&&!ready(o)&&!wet(s,o)):[t]
  if(!group.length)return fail('Schon feucht.')
  group.forEach(o=>{o.water=true})
  work(s)
  return ok(group.length>1?group.length+' gegossen':'Gegossen','water','water')
 }
 return fail('Wähle ein Werkzeug.')
}
export function buy(s,k,n=1) {
 const seed=Object.hasOwn(CROPS,k),up=Object.hasOwn(UPGRADES,k)
 const cost=seed?CROPS[k].seed:up?UPGRADES[k].levels[s.up[k]]:SUPPLIES[k]?.cost
 if(!cost||!Number.isInteger(n)||n<1||n>99||(up&&n!==1))return fail('Kauf nicht möglich.')
 if(s.money<cost*n)return fail('Zu wenig Münzen.')
 if(up)s.up[k]++
 else if(seed)s.seeds[k]+=n
 else s.items[k]+=n
 booking(s,seed?'Saatgut':up?'Ausbau':'Hofbedarf',-cost*n)
 return ok(up?'Ausgebaut':('+'+n+' '+(CROPS[k]||SUPPLIES[k]).name),k,'cash')
}
export function transfer(s,from,k,q,n) {
 const to=from==='bag'?'house':'bag'
 if(!Number.isInteger(n)||n<1||s[from][k][q]<n||free(s,to)<n)return fail('Nicht genug Platz oder Bestand.')
 s[from][k][q]-=n
 s[to][k][q]+=n
 return ok(n+' verschoben',k)
}
export function demand(s,k){
 if(!s.options.market)return 1
 const seasonal=GOODS[k].season.includes(season(s))?1.12:1
 const weather=(s.weather==='rain'&&['lettuce','berry'].includes(k))?1.12:1
 return s.market[k].interest*seasonal*weather
}
export function price(s,k,q=1,extra=0) {
 const saturation=s.options.market?Math.max(.55,1-(s.market[k].supply+extra)*.032):1
 return Math.max(1,Math.round(GOODS[k].base*demand(s,k)*saturation*[.8,1,1.35][q]))
}
export function quote(s,k,q,n){
 let total=0
 for(let i=0;i<n;i++)total+=price(s,k,q,i)
 return total
}
export function sell(s,k,q,n) {
 if(!Number.isInteger(n)||n<1||n>s.bag[k][q]+s.house[k][q])return fail('Nicht genügend Waren.')
 const value=quote(s,k,q,n)
 take(s,k,q,n)
 if(s.options.market)s.market[k].supply+=n
 s.stats.sold+=n
 s.stats.revenue+=value
 add(s.log.sales,k,n)
 booking(s,'Markt',value)
 return ok('+'+value+' Münzen','coin','cash')
}
// In der Küche sind gebundene Zutaten aus beiden Beständen herausgebucht.
// Fertige Gläser belegen ihren Platz, bis die Spielerin sie abholt.
export function cook(s,k,q){
 if(!s.up.kitchen||!Object.hasOwn(RECIPES,k)||![0,1,2].includes(q))return fail('Wähle ein Rezept in der Küche.')
 if(s.kitchen.length>=KITCHEN_SLOTS)return fail('Alle Küchenplätze sind belegt.')
 const {input,count,cost,nights,name}=RECIPES[k]
 if(s.bag[input][q]+s.house[input][q]<count)return fail('Zu wenig Zutaten dieser Qualität.')
 if(s.money<cost)return fail('Zu wenig Münzen.')
 take(s,input,q,count)
 booking(s,'Einkochküche',-cost)
 s.kitchen.push({id:s.next++,k,q,left:nights})
 return ok(name+' angesetzt',k,'cash')
}
export function collectJar(s,id){
 const j=s.kitchen.find(v=>v.id===id)
 if(!j||j.left)return fail('Dieses Glas ist noch nicht fertig.')
 if(!put(s,j.k,j.q,1))return fail('Schaffe erst Platz im Rucksack oder Lager.')
 s.kitchen.splice(s.kitchen.indexOf(j),1)
 return ok('+1 '+RECIPES[j.k].name,j.k,'harvest')
}
export function coop(s,action){
 const c=s.chickens
 if(action==='pet'){
  if(c.pet)return fail('Beide sind schon gestreichelt.')
  c.pet=true;c.joy=Math.min(100,c.joy+8)
  return ok('Zutraulicher','hen')
 }
 if(action==='feed'){
  if(c.fed)return fail('Heute schon gefüttert.')
  if(s.items.wheat<1)return fail('Futter gibt es am Markt.')
  s.items.wheat--;c.fed=true
  return ok('Hennen gefüttert','wheat')
 }
 if(!c.eggs)return fail('Das Nest ist leer.')
 const n=c.eggs
 if(!put(s,'egg',1,n))return fail('Zu wenig Platz im Lager.')
 c.eggs=0;s.stats.eggs+=n
 add(s.log.harvest,'egg',n)
 s.log.grades[1]+=n
 return ok('+'+n+' Eier','egg','harvest')
}
function newOrder(s,key,count) {
 const goods=keys(GOODS).filter(k=>s.up.kitchen||!RECIPES[k])
 const k=key||goods[Math.floor(rand(s)*goods.length)]
 const n=count||2+Math.floor(rand(s)*4)
 s.orders.push({id:s.next++,k,n,customer:Math.floor(rand(s)*CUSTOMERS.length),reward:Math.ceil(GOODS[k].base*n*1.52)})
}
export function claim(s,id){
 const goal=INTRO.find(g=>g.id===id)
 let value
 if(goal){
  if(s.claimed.includes(id)||s.stats[goal.stat]<goal.need)return fail('Ziel noch nicht erreicht.')
  value=goal.reward
  s.claimed.push(id)
 }else{
  const order=s.orders.find(o=>o.id===id)
  if(!order||amount(s,order.k)<order.n)return fail('Die Lieferung ist noch unvollständig.')
  let rest=order.n
  for(let q=0;q<3;q++){
   const n=Math.min(rest,s.bag[order.k][q]+s.house[order.k][q])
   take(s,order.k,q,n)
   rest-=n
  }
  add(s.log.sales,order.k,order.n)
  s.stats.orders++
  value=order.reward
  s.orders=s.orders.filter(o=>o!==order)
 }
 s.fame+=2
 booking(s,goal?'Meilensteine':'Lieferungen',value)
 return ok('+'+value+' Münzen','coin','cash')
}
export function seedGift(s){
 if(s.dailySeed)return fail('Morgen gibt es wieder Saatgut.')
 s.dailySeed=true;s.seeds.radish+=2
 return ok('+2 Radieschensamen','radish')
}
export function finishDay(s){
 const old=dateInfo(s),log=s.log
 let thirsty=0,newWeeds=0,depleted=0
 s.tiles.forEach(t=>{
  if(t.kind!=='bed')return
  const water=moisture(s,t),growing=!!t.crop&&!ready(t)&&water>=waterNeed(t)
  soilNight(s,t,water,growing)
  if(!t.crop||ready(t))return
  if(growing){
   if(s.options.nutrients&&t.soil.deficit)depleted++
   t.age++;log.grown++
   if(t.weed&&s.options.weeds)t.care++
   if(!ready(t)&&s.options.weeds&&!t.weed&&rand(s)<.115){t.weed=true;newWeeds++}
  }else thirsty++
 })
 if(thirsty)log.events.push(thirsty+' trockene Beete haben eine Wachstumspause eingelegt.')
 if(depleted)log.events.push('Nährstoffmangel auf '+depleted+' Beet'+(depleted>1?'en':'')+'. Kompost oder eine Anbaupause hilft.')
 if(newWeeds)log.events.push('Neues Unkraut auf '+newWeeds+' Beet'+(newWeeds>1?'en':'')+'. Mit der Hand jäten.')
 const h=s.chickens
 h.joy=clamp(h.joy+(h.fed?6:-10),0,100)
 log.eggs=h.fed?Math.min(6-h.eggs,h.joy>=50?2:1):0
 h.eggs+=log.eggs
 if(h.fed)log.events.push(log.eggs?('Im Nest liegen '+log.eggs+' neue Eier.'):'Das Nest ist voll.')
 else log.events.push('Ohne Futter haben die Hennen keine neuen Eier gelegt.')
 h.fed=false;h.pet=false
 const active=s.kitchen.find(j=>j.left>0)
 if(active&&--active.left===0){
  add(log.made,active.k,1)
  log.events.push(RECIPES[active.k].name+' ist fertig. Hole dein Glas in der Küche ab.')
 }
 const before={}
 for(const k of keys(GOODS)){
  before[k]=price(s,k)
  const m=s.market[k]
  m.history.push(before[k])
  if(m.history.length>28)m.history.shift()
  m.supply=Math.max(0,Math.floor(m.supply*.65)-1)
  // Das Glas teilt den Nachfragetrend der Zutat, hat aber einen eigenen
  // Angebotsdruck. So verbrauchen neue Produkte keine alten Zufallszahlen.
  m.interest=RECIPES[k]?s.market[RECIPES[k].input].interest:clamp(.65*m.interest+.35*(.73+.54*rand(s)),.82,1.18)
 }
 const total=totals(log)
 s.record.profit=Math.max(total.profit,s.record.profit)
 s.record.gain+=total.plus;s.record.cost+=total.minus
 const report={day:s.day,...old,log,...total,money:s.money,health:s.health,xp:s.xp,fame:s.fame,
  used:used(s,'house')+used(s,'bag'),capacity:capacity(s,'house')+capacity(s,'bag'),delta:{}}
 s.reports.push(report)
 if(s.reports.length>112)s.reports.shift()
 s.day++;s.calendar++;s.minutes=420;s.weather=s.forecast;s.dailySeed=false
 const r=rand(s),winter=season({...s,calendar:s.calendar+1})===3
 s.forecast=r<.26?(winter?'snow':'rain'):r<.48?'cloud':r<.55?'mist':'sun'
 if(s.forecast==='sun'&&winter&&r>.83)s.forecast='snow'
 for(const k of keys(GOODS))report.delta[k]=price(s,k)-before[k]
 if(season(s)!==old.season)log.events.push('Die neue Jahreszeit hat begonnen.')
 s.health=Math.min(100,s.health+60);s.log=dayLog();s.undo=[]
 while(s.orders.length<3)newOrder(s)
 return report
}
export function advice(s){
 const n=needs(s),a=[]
 if(room(s)<8)a.push(['bag','Wenig Platz für die Ernte. Verkaufe Waren oder vergrößere dein Lager.','sell'])
 if(n.ripe)a.push(['basket',n.ripe+' Beete sind erntereif. Klicke mit der Hand auf die reifen Pflanzen.','field'])
 if(n.dry)a.push(['water',n.dry+' Beete sind trocken. Gieße sie für die nächste Wachstumsnacht.','field'])
 if(n.weeds)a.push(['weed','Entferne Unkraut mit der Hand, um die Qualität zu schützen.','field'])
 if(s.options.nutrients&&s.tiles.some(t=>t.kind==='bed'&&ELEMENTS.some(k=>t.soil[k]<15)))a.push(['compost','Einzelne Beete sind ausgelaugt. Prüfe die Bodenwerte und plane eine Pause oder Kompost ein.','soil'])
 if(s.tiles.some(t=>t.plan&&!t.crop))a.push(['seed','Ein freies Beet hat eine vorgemerkte Sorte. Im Bodenplan kannst du sie aussäen.','soil'])
 if(s.kitchen.some(j=>!j.left))a.push(['jam','In der Küche warten fertige Gläser. Hole sie für den Markt ab.','kitchen'])
 if(!s.chickens.fed)a.push(['hen','Eine Portion Futter für beide Hennen bringt morgens frische Eier.','coop'])
 if(s.money<15&&!s.dailySeed)a.push(['radish','Am Markt warten zwei kostenlose Radieschensamen auf dich.','buy'])
 const best=keys(GOODS).find(k=>amount(s,k)&&price(s,k)>GOODS[k].base*1.09)
 if(best)a.push([best,GOODS[best].name+' erzielt gerade einen guten Preis.','sell'])
 if(!a.length)a.push(['flowers','Dein Hof ist versorgt. Plane neue Beete oder beende den Tag.','field'])
 return a
}
