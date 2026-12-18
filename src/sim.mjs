import {CROPS,GOODS,DECOR,SUPPLIES,UPGRADES,INTRO,CUSTOMERS,DEFAULTS,SCHEMA,RECIPES,KITCHEN_SLOTS} from './data.mjs'  // ↳ Bindet {CROPS,GOODS,DECOR,SUPPLIES,UPGRADES,INTRO,CUSTO… ein.
import {clamp,distance,spot,locate,overlap,covers} from './world.mjs'  // ↳ Bindet {clamp,distance,spot,locate,overlap,covers}… ein.
import {freshSoil,moisture,waterNeed,rotated,enrich,soilNight,ELEMENTS} from './soil.mjs'  // ↳ Bindet {freshSoil,moisture,waterNeed,rotated,enrich,soi… ein.
import {moveGroup} from './layout.mjs'  // ↳ Bindet {moveGroup} from './layout.mjs' ein.

const keys=Object.keys  // ↳ Setzt keys auf Object.keys
const sum=o=>Object.values(o).reduce((a,b)=>a+b,0)  // ↳ Setzt sum auf o=>Object.values(o).reduce((a,b)=>…
const add=(o,k,n)=>{o[k]=(o[k]||0)+n}  // ↳ Setzt add auf (o,k,n)=>{o[k]=(o[k]||0)+n}
const counts=()=>Object.fromEntries(keys(GOODS).map(k=>[k,[0,0,0]]))  // ↳ Setzt counts auf ()=>Object.fromEntries(keys(GOODS)…
const dayLog=()=>({income:{},expense:{},harvest:{},sales:{},made:{},grades:[0,0,0],grown:0,eggs:0,events:[]})  // ↳ Setzt dayLog auf ()=>({income:{},expense:{},harvest…
export const totals=log=>({plus:sum(log.income),minus:sum(log.expense),profit:sum(log.income)-sum(log.expense)})  // ↳ Setzt totals auf log=>({plus:sum(log.income),minus:…
export const capacity=(s,store)=>store==='bag'?24+12*s.up.bag:60+40*s.up.house  // ↳ Setzt capacity auf (s,store)=>store==='bag'?24+12*s.u…
export const amount=(s,k)=>sum(s.bag[k])+sum(s.house[k])  // ↳ Setzt amount auf (s,k)=>sum(s.bag[k])+sum(s.house[k…
export const used=(s,store)=>Object.values(s[store]).reduce((n,a)=>n+sum(a),0)  // ↳ Setzt used auf (s,store)=>Object.values(s[store])…
export const free=(s,store)=>capacity(s,store)-used(s,store)  // ↳ Setzt free auf (s,store)=>capacity(s,store)-used(…
export const room=s=>free(s,'bag')+free(s,'house')  // ↳ Setzt room auf s=>free(s,'bag')+free(s,'house')
export const ready=t=>!!t?.crop&&t.age>=CROPS[t.crop].days  // ↳ Setzt ready auf t=>!!t?.crop&&t.age>=CROPS[t.crop]…
export const season=s=>Math.floor(s.calendar/s.options.length)%4  // ↳ Setzt season auf s=>Math.floor(s.calendar/s.options…
export const dateInfo=s=>({year:Math.floor(s.calendar/(4*s.options.length))+1,season:season(s),date:s.calendar%s.options.length+1})  // ↳ Setzt dateInfo auf s=>({year:Math.floor(s.calendar/(4…
export function changeLength(s,length) {  // ↳ Definiert die Funktion changeLength
 if(![7,14,28].includes(length))return  // ↳ Prüft die Bedingung (![7,14,28].includes(length))return
 s.calendar=Math.floor(s.calendar/s.options.length)*length+Math.min(s.calendar%s.options.length,length-1)  // ↳ Setzt s.calendar auf Math.floor(s.calendar/s.options.le…
 s.options.length=length  // ↳ Setzt s.options.length auf length
}  // ↳ Ende von Block oder Ausdruck
export function rand(s) {  // ↳ Definiert die Funktion rand
 s.rng=(Math.imul(s.rng,1664525)+1013904223)>>>0  // ↳ Setzt s.rng auf (Math.imul(s.rng,1664525)+10139042…
 return s.rng/4294967296  // ↳ Liefert s.rng/4294967296
}  // ↳ Ende von Block oder Ausdruck
function booking(s,key,n) {  // ↳ Definiert die Funktion booking
 s.money+=n  // ↳ Aktualisiert s.money über += mit n
 add(n<0?s.log.expense:s.log.income,key,Math.abs(n))  // ↳ Ruft add auf.
}  // ↳ Ende von booking
export function wet(s,t) {  // ↳ Definiert die Funktion wet
 return moisture(s,t)>=waterNeed(t)  // ↳ Liefert moisture(s,t)>=waterNeed(t)
}  // ↳ Ende von booking
export function needs(s){  // ↳ Definiert die Funktion needs
 const growing=s.tiles.filter(t=>t.crop&&!ready(t))  // ↳ Setzt growing auf s.tiles.filter(t=>t.crop&&!ready(t…
 return {dry:growing.filter(t=>!wet(s,t)).length,weeds:s.tiles.filter(t=>t.weed).length,ripe:s.tiles.filter(ready).length,empty:s.tiles.filter(t=>t.kind==='bed'&&!t.crop).length}  // ↳ Liefert {dry:growing.filter(t=>!wet(s,t)).length,weeds:s…
}  // ↳ Ende von booking
function bed(s,p){  // ↳ Definiert die Funktion bed
 return {id:s.next++,kind:'bed',x:p.x,y:p.y,diag:!!p.diag,crop:'',age:0,round:0,water:false,feed:false,weed:false,last:'',care:0,soil:freshSoil(),plan:''}  // ↳ Liefert {id:s.next++,kind:'bed',x:p.x,y:p.y,diag:!!p.dia…
}  // ↳ Ende von bed
export function newFarm(name='Sonnenhof',seed=3741) {  // ↳ Definiert die Funktion newFarm
 const s={  // ↳ Setzt s auf {
  schema:SCHEMA,name,day:1,calendar:0,minutes:480,weather:'sun',forecast:'sun',rng:seed>>>0,next:1,  // ↳ Legt den Eintrag schema fest.
  money:250,health:100,xp:0,fame:0,player:{x:755,y:551,face:0,left:false},  // ↳ Legt den Eintrag money fest.
  tiles:[],seeds:{radish:6,carrot:4,lettuce:3,tomato:2,berry:2,pumpkin:1,lavender:2,sunflower:2},  // ↳ Legt den Eintrag tiles fest.
  items:{compost:5,wheat:4},bag:counts(),house:counts(),up:{bag:0,house:0,water:0,kitchen:0},kitchen:[],  // ↳ Legt den Eintrag items fest.
  chickens:{fed:false,pet:false,eggs:2,joy:72},  // ↳ Legt den Eintrag chickens fest.
  stats:{dug:0,built:0,sown:0,harvests:0,sold:0,revenue:0,orders:0,eggs:0},collection:{},  // ↳ Legt den Eintrag stats fest.
  market:{},log:dayLog(),reports:[],claimed:[],orders:[],undo:[],options:{...DEFAULTS},  // ↳ Legt den Eintrag market fest.
  record:{profit:0,gain:0,cost:0},dailySeed:false  // ↳ Legt den Eintrag record fest.
 }  // ↳ Ende von bed
 for(const k of keys(GOODS))s.market[k]={supply:0,interest:1,history:[]}  // ↳ Steuert die Schleife mit const k of…
 const row=(x,y,list)=>list.forEach(([crop='',age=0,water=false],i)=>{  // ↳ Setzt row auf (x,y,list)=>list.forEach(([crop=''…
  s.tiles.push({...bed(s,{x:x+i*78,y}),crop,age,water})  // ↳ Ruft s.tiles.push auf.
 })  // ↳ Ende von bed
 row(270,468,[['tomato',4],['tomato',4],['tomato',4],['carrot',2,true],['carrot',2,true]])  // ↳ Ruft row auf.
 row(270,526,[['lettuce',2],['lettuce',2],['lettuce',2],['carrot',1],['carrot',1]])  // ↳ Ruft row auf.
 row(270,584,[['radish',2],['radish',2],['radish',2],[],[]])  // ↳ Ruft row auf.
 row(972,468,[['sunflower',4],['sunflower',4],['lavender',4],['lavender',4]])  // ↳ Ruft row auf.
 row(972,526,[['berry',3],['berry',3],['berry',1,true],['berry',1,true]])  // ↳ Ruft row auf.
 for(const [kind,x,y] of [['flowers',192,468],['flowers',192,526],['lamp',192,584],['bench',348,758],['flowers',270,758],['flowers',426,758],['flowers',1284,526],['lamp',1284,468],['fence',1050,758],['fence',1128,758],['flowers',1206,758]]){  // ↳ Steuert die Schleife mit const [kind,x,y] of…
  s.tiles.push({id:s.next++,kind,x,y,diag:false})  // ↳ Ruft s.tiles.push auf.
 }  // ↳ Ende von bed
 newOrder(s,'radish',3)  // ↳ Ruft newOrder auf.
 newOrder(s,'egg',4)  // ↳ Ruft newOrder auf.
 return s  // ↳ Liefert s
}  // ↳ Ende von bed
const fail=msg=>({ok:false,msg})  // ↳ Setzt fail auf msg=>({ok:false,msg})
const ok=(msg,icon,tone='good')=>({ok:true,msg,icon,tone})  // ↳ Setzt ok auf (msg,icon,tone='good')=>({ok:true…
export function quality(t,options=DEFAULTS){  // ↳ Definiert die Funktion quality
 const tired=options.nutrients&&t.soil.deficit  // ↳ Setzt tired auf options.nutrients&&t.soil.deficit
 return clamp(1+Number(t.feed)+Number(rotated(t.last,t.crop))-Math.min(2,t.care)-Number(tired),0,2)  // ↳ Liefert clamp(1+Number(t.feed)+Number(rotated(t.last,t.c…
}  // ↳ Ende von bed
export function obstacles(s) {return s.tiles.filter(t=>DECOR[t.kind]?.solid&&!covers(t,s.player,.43))}  // ↳ Definiert die Funktion obstacles
function put(s,k,q,n) {  // ↳ Definiert die Funktion put
 if(room(s)<n)return false  // ↳ Prüft die Bedingung (room(s)<n)return false
 const a=Math.min(n,free(s,'bag'))  // ↳ Setzt a auf Math.min(n,free(s,'bag'))
 s.bag[k][q]+=a  // ↳ Ergänzt put um s.bag[k][q]+=a
 s.house[k][q]+=n-a  // ↳ Ergänzt put um s.house[k][q]+=n-a
 return true  // ↳ Liefert true
}  // ↳ Ende von put
function take(s,k,q,n) {  // ↳ Definiert die Funktion take
 const a=Math.min(n,s.bag[k][q])  // ↳ Setzt a auf Math.min(n,s.bag[k][q])
 s.bag[k][q]-=a  // ↳ Ergänzt take um s.bag[k][q]-=a
 s.house[k][q]-=n-a  // ↳ Ergänzt take um s.house[k][q]-=n-a
}  // ↳ Ende von take
function work(s,xp=1) {  // ↳ Definiert die Funktion work
 s.xp+=xp  // ↳ Aktualisiert s.xp über += mit xp
 if(s.options.health)s.health=Math.max(15,s.health-1)  // ↳ Prüft die Bedingung (s.options.health)s.health=Math.max(15,s.health-…
}  // ↳ Ende von work
function remember(s,change) {  // ↳ Definiert die Funktion remember
 s.undo.push(change)  // ↳ Ruft s.undo.push auf.
 if(s.undo.length>32)s.undo.shift()  // ↳ Prüft die Bedingung (s.undo.length>32)s.undo.shift()
}  // ↳ Ende von remember
export function relocate(s,points){  // ↳ Definiert die Funktion relocate
 const r=moveGroup(s,points)  // ↳ Setzt r auf moveGroup(s,points)
 if(r.ok)remember(s,{moved:r.old})  // ↳ Prüft die Bedingung (r.ok)remember(s,{moved:r.old})
 return r  // ↳ Liefert r
}  // ↳ Ende von remember
export function undo(s) {  // ↳ Definiert die Funktion undo
 const u=s.undo.at(-1)  // ↳ Setzt u auf s.undo.at(-1)
 if(!u)return fail('Heute gibt es nichts rückgängig zu machen.')  // ↳ Prüft die Bedingung (!u)return fail('Heute gibt es nichts…
 if(u.moved){  // ↳ Prüft die Bedingung (u.moved)
  const r=moveGroup(s,u.moved)  // ↳ Setzt r auf moveGroup(s,u.moved)
  if(!r.ok)return r  // ↳ Prüft die Bedingung (!r.ok)return r
 }else if(u.add){  // ↳ Wechselt zum Alternativzweig.
  const t=s.tiles.find(t=>t.id===u.add)  // ↳ Setzt t auf s.tiles.find(t=>t.id===u.add)
  if(!t||t.crop||t.last||t.feed||t.plan)return fail('Dieses Beet wurde bereits genutzt.')  // ↳ Prüft die Bedingung (!t||t.crop||t.last||t.feed||t.plan)return…
  s.tiles=s.tiles.filter(t=>t.id!==u.add)  // ↳ Setzt s.tiles auf s.tiles.filter(t=>t.id!==u.add)
  if(u.cost){s.money+=u.cost;s.log.expense.Gestaltung-=u.cost}  // ↳ Prüft die Bedingung (u.cost){s.money+=u.cost;s.log.expense.Gestaltun…
  const key=t.kind==='bed'?'dug':'built'  // ↳ Setzt key auf t.kind==='bed'?'dug':'built'
  s.stats[key]=Math.max(0,s.stats[key]-1)  // ↳ Setzt s.stats[key] auf Math.max(0,s.stats[key]-1)
 }else{  // ↳ Wechselt zum Alternativzweig.
  if(s.tiles.some(t=>overlap(t,u.removed)))return fail('Der Platz ist jetzt belegt.')  // ↳ Prüft die Bedingung (s.tiles.some(t=>overlap(t,u.removed)))return…
  s.tiles.push(u.removed)  // ↳ Ruft s.tiles.push auf.
 }  // ↳ Ende von remember
 s.undo.pop()  // ↳ Ruft s.undo.pop auf.
 return ok('Änderung zurückgenommen','hand')  // ↳ Liefert ok('Änderung zurückgenommen','hand')
}  // ↳ Ende von remember
export function perform(s,job) {  // ↳ Definiert die Funktion perform
 const {point:p,tool,choice}=job  // ↳ Ergänzt remember um const {point:p,tool,choice}=job
 const t=job.id?s.tiles.find(t=>t.id===job.id):locate(s,p)  // ↳ Setzt t auf job.id?s.tiles.find(t=>t.id===job.…
 if(tool==='hoe'||tool==='build'){  // ↳ Prüft die Bedingung (tool==='hoe'||tool==='build')
  const why=spot(s,p)  // ↳ Setzt why auf spot(s,p)
  if(why)return fail(why)  // ↳ Prüft die Bedingung (why)return fail(why)
  const isBed=tool==='hoe',cost=isBed?0:DECOR[choice]?.cost  // ↳ Setzt isBed auf tool==='hoe',cost=isBed?0:DECOR[ch…
  if(!Number.isFinite(cost)||s.money<cost)return fail('Zu wenig Münzen.')  // ↳ Prüft die Bedingung (!Number.isFinite(cost)||s.money<cost)return…
  const obj=isBed?bed(s,p):{x:p.x,y:p.y,diag:!!p.diag,kind:choice,id:s.next++}  // ↳ Setzt obj auf isBed?bed(s,p):{x:p.x,y:p.y,diag:!…
  s.tiles.push(obj)  // ↳ Ruft s.tiles.push auf.
  if(cost)booking(s,'Gestaltung',-cost)  // ↳ Prüft die Bedingung (cost)booking(s,'Gestaltung',-cost)
  s.stats[isBed?'dug':'built']++  // ↳ Ergänzt remember um s.stats[isBed?'dug':'built']++
  remember(s,{add:obj.id,cost})  // ↳ Ruft remember auf.
  work(s,0)  // ↳ Ruft work auf.
  return ok(isBed?'Neues Beet':'−'+cost, isBed?'hoe':choice,'dig')  // ↳ Liefert ok(isBed?'Neues Beet':'−'+cost…
 }  // ↳ Ende von remember
 if(!t)return fail('Wähle ein Beet auf der Wiese.')  // ↳ Prüft die Bedingung (!t)return fail('Wähle ein Beet auf der Wiese.')
 if(tool==='remove'){  // ↳ Prüft die Bedingung (tool==='remove')
  if(t.crop)return fail('Ernte zuerst die Pflanze.')  // ↳ Prüft die Bedingung (t.crop)return fail('Ernte zuerst die Pflanze.')
  s.tiles.splice(s.tiles.indexOf(t),1)  // ↳ Ruft s.tiles.splice auf.
  remember(s,{removed:t})  // ↳ Ruft remember auf.
  return ok('Entfernt','remove','dig')  // ↳ Liefert ok('Entfernt','remove','dig')
 }  // ↳ Ende von remember
 if(t.kind!=='bed'){  // ↳ Prüft die Bedingung (t.kind!=='bed')
  if(t.kind==='bench'&&tool==='hand'){s.health=100;return ok('Ausgeruht','bench')}  // ↳ Prüft die Bedingung (t.kind==='bench'&&tool==='hand'){s.health=100;r…
  return fail(DECOR[t.kind].info||DECOR[t.kind].name+' · Mit dem Spaten entfernen.')  // ↳ Liefert fail(DECOR[t.kind].info||DECOR[t.kind].name+' ·…
 }  // ↳ Ende von remember
 if(t.weed&&tool==='hand'){t.weed=false;work(s);return ok('Gejätet','hand')}  // ↳ Prüft die Bedingung (t.weed&&tool==='hand'){t.weed=false;work(s);ret…
 if((tool==='hand'&&ready(t))||tool==='basket'){  // ↳ Prüft die Bedingung ((tool==='hand'&&ready(t))||tool==='basket')
  if(!ready(t))return fail(t.crop?'Noch nicht reif.':'Hier wächst noch nichts.')  // ↳ Prüft die Bedingung (!ready(t))return fail(t.crop?'Noch nicht…
  const k=t.crop,c=CROPS[k],q=quality(t,s.options)  // ↳ Setzt k auf t.crop,c=CROPS[k],q=quality(t,s.op…
  if(!put(s,k,q,c.yield))return fail('Beide Lager sind voll. Verkaufe zuerst etwas.')  // ↳ Prüft die Bedingung (!put(s,k,q,c.yield))return fail('Beide Lager…
  s.stats.harvests++  // ↳ Ergänzt remember um s.stats.harvests++
  add(s.collection,k,c.yield)  // ↳ Ruft add auf.
  add(s.log.harvest,k,c.yield)  // ↳ Ruft add auf.
  s.log.grades[q]+=c.yield  // ↳ Aktualisiert s.log.grades[q] über += mit c.yield
  work(s,3)  // ↳ Ruft work auf.
  t.last=k  // ↳ Setzt t.last auf k
  t.round++  // ↳ Ergänzt remember um t.round++
  if(t.round<(c.cycles||1)){t.age=c.days-c.regrow}  // ↳ Prüft die Bedingung (t.round<(c.cycles||1)){t.age=c.days-c.regrow}
  else {t.crop='';t.age=0;t.round=0}  // ↳ Verarbeitet den übrigen Fall.
  t.water=false;t.feed=false;t.care=0;t.weed=false;t.soil.deficit=false  // ↳ Setzt t.water auf false;t.feed=false;t.care=0;t.weed…
  return ok('+'+c.yield+' '+c.name+(q===2?' · Premium':''),k,'harvest')  // ↳ Liefert ok('+'+c.yield+' '+c.name+(q===2?' ·…
 }  // ↳ Ende von remember
 if(tool==='seed'){  // ↳ Prüft die Bedingung (tool==='seed')
  if(t.crop)return fail('Hier wächst schon etwas.')  // ↳ Prüft die Bedingung (t.crop)return fail('Hier wächst schon etwas.')
  if(!s.seeds[choice])return fail('Kein Saatgut mehr. Der Markt hat Nachschub.')  // ↳ Prüft die Bedingung (!s.seeds[choice])return fail('Kein Saatgut…
  t.crop=choice;t.age=0;t.round=0  // ↳ Setzt t.crop auf choice;t.age=0;t.round=0
  if(t.plan===choice)t.plan=''  // ↳ Prüft die Bedingung (t.plan===choice)t.plan=''
  s.seeds[choice]--;s.stats.sown++  // ↳ Ergänzt remember um s.seeds[choice]--;s.stats.sown++
  work(s)  // ↳ Ruft work auf.
  return ok(CROPS[choice].name,choice,'dig')  // ↳ Liefert ok(CROPS[choice].name,choice,'dig')
 }  // ↳ Ende von remember
 if(tool==='compost'){  // ↳ Prüft die Bedingung (tool==='compost')
  if(ready(t))return fail('Dünge vor der Reife.')  // ↳ Prüft die Bedingung (ready(t))return fail('Dünge vor der Reife.')
  if(t.feed)return fail('Bereits gedüngt.')  // ↳ Prüft die Bedingung (t.feed)return fail('Bereits gedüngt.')
  if(!s.items.compost)return fail('Kompost gibt es am Markt.')  // ↳ Prüft die Bedingung (!s.items.compost)return fail('Kompost gibt es…
  t.feed=true  // ↳ Setzt t.feed auf true
  if(s.options.nutrients)enrich(t)  // ↳ Prüft die Bedingung (s.options.nutrients)enrich(t)
  s.items.compost--  // ↳ Ergänzt remember um s.items.compost--
  work(s)  // ↳ Ruft work auf.
  return ok('Gedüngt','compost','dig')  // ↳ Liefert ok('Gedüngt','compost','dig')
 }  // ↳ Ende von remember
 if(tool==='water'||tool==='hand'){  // ↳ Prüft die Bedingung (tool==='water'||tool==='hand')
  if(ready(t))return fail('Die Pflanze ist erntereif.')  // ↳ Prüft die Bedingung (ready(t))return fail('Die Pflanze ist…
  if(wet(s,t)&&!s.up.water)return fail('Das Beet ist schon feucht.')  // ↳ Prüft die Bedingung (wet(s,t)&&!s.up.water)return fail('Das Beet…
  const group=s.up.water?s.tiles.filter(o=>o.kind==='bed'&&distance(o,t)<=1.05&&!ready(o)&&!wet(s,o)):[t]  // ↳ Setzt group auf s.up.water?s.tiles.filter(o=>o.kin…
  if(!group.length)return fail('Schon feucht.')  // ↳ Prüft die Bedingung (!group.length)return fail('Schon feucht.')
  group.forEach(o=>{o.water=true})  // ↳ Ruft group.forEach auf.
  work(s)  // ↳ Ruft work auf.
  return ok(group.length>1?group.length+' gegossen':'Gegossen','water','water')  // ↳ Liefert ok(group.length>1?group.length+'…
 }  // ↳ Ende von remember
 return fail('Wähle ein Werkzeug.')  // ↳ Liefert fail('Wähle ein Werkzeug.')
}  // ↳ Ende von remember
export function buy(s,k,n=1) {  // ↳ Definiert die Funktion buy
 const seed=Object.hasOwn(CROPS,k),up=Object.hasOwn(UPGRADES,k)  // ↳ Setzt seed auf Object.hasOwn(CROPS,k),up=Object.h…
 const cost=seed?CROPS[k].seed:up?UPGRADES[k].levels[s.up[k]]:SUPPLIES[k]?.cost  // ↳ Setzt cost auf seed?CROPS[k].seed:up?UPGRADES[k].…
 if(!cost||!Number.isInteger(n)||n<1||n>99||(up&&n!==1))return fail('Kauf nicht möglich.')  // ↳ Prüft die Bedingung (!cost||!Number.isInteger(n)||n<1||n>99||(up&&n!…
 if(s.money<cost*n)return fail('Zu wenig Münzen.')  // ↳ Prüft die Bedingung (s.money<cost*n)return fail('Zu wenig Münzen.')
 if(up)s.up[k]++  // ↳ Prüft die Bedingung (up)s.up[k]++
 else if(seed)s.seeds[k]+=n  // ↳ Prüft die Bedingung (seed)s.seeds[k]+=n
 else s.items[k]+=n  // ↳ Verarbeitet den übrigen Fall.
 booking(s,seed?'Saatgut':up?'Ausbau':'Hofbedarf',-cost*n)  // ↳ Ruft booking auf.
 return ok(up?'Ausgebaut':('+'+n+' '+(CROPS[k]||SUPPLIES[k]).name),k,'cash')  // ↳ Liefert ok(up?'Ausgebaut':('+'+n+'…
}  // ↳ Ende von remember
export function transfer(s,from,k,q,n) {  // ↳ Definiert die Funktion transfer
 const to=from==='bag'?'house':'bag'  // ↳ Setzt to auf from==='bag'?'house':'bag'
 if(!Number.isInteger(n)||n<1||s[from][k][q]<n||free(s,to)<n)return fail('Nicht genug Platz oder Bestand.')  // ↳ Prüft die Bedingung (!Number.isInteger(n)||n<1||s[from][k][q]<n||fre…
 s[from][k][q]-=n  // ↳ Ergänzt remember um s[from][k][q]-=n
 s[to][k][q]+=n  // ↳ Ergänzt remember um s[to][k][q]+=n
 return ok(n+' verschoben',k)  // ↳ Liefert ok(n+' verschoben',k)
}  // ↳ Ende von remember
export function demand(s,k){  // ↳ Definiert die Funktion demand
 if(!s.options.market)return 1  // ↳ Prüft die Bedingung (!s.options.market)return 1
 const seasonal=GOODS[k].season.includes(season(s))?1.12:1  // ↳ Setzt seasonal auf GOODS[k].season.includes(season(s)…
 const weather=(s.weather==='rain'&&['lettuce','berry'].includes(k))?1.12:1  // ↳ Setzt weather auf (s.weather==='rain'&&['lettuce','b…
 return s.market[k].interest*seasonal*weather  // ↳ Liefert s.market[k].interest*seasonal*weather
}  // ↳ Ende von remember
export function price(s,k,q=1,extra=0) {  // ↳ Definiert die Funktion price
 const saturation=s.options.market?Math.max(.55,1-(s.market[k].supply+extra)*.032):1  // ↳ Setzt saturation auf s.options.market?Math.max(.55,1-(s…
 return Math.max(1,Math.round(GOODS[k].base*demand(s,k)*saturation*[.8,1,1.35][q]))  // ↳ Liefert Math.max(1,Math.round(GOODS[k].base*demand(s,k)*…
}  // ↳ Ende von remember
export function quote(s,k,q,n){  // ↳ Definiert die Funktion quote
 let total=0  // ↳ Setzt total auf 0
 for(let i=0;i<n;i++)total+=price(s,k,q,i)  // ↳ Steuert die Schleife mit let i=0;i<n;i++)total+=price(s,k,q,i)
 return total  // ↳ Liefert total
}  // ↳ Ende von remember
export function sell(s,k,q,n) {  // ↳ Definiert die Funktion sell
 if(!Number.isInteger(n)||n<1||n>s.bag[k][q]+s.house[k][q])return fail('Nicht genügend Waren.')  // ↳ Prüft die Bedingung (!Number.isInteger(n)||n<1||n>s.bag[k][q]+s.hous…
 const value=quote(s,k,q,n)  // ↳ Setzt value auf quote(s,k,q,n)
 take(s,k,q,n)  // ↳ Ruft take auf.
 if(s.options.market)s.market[k].supply+=n  // ↳ Prüft die Bedingung (s.options.market)s.market[k].supply+=n
 s.stats.sold+=n  // ↳ Aktualisiert s.stats.sold über += mit n
 s.stats.revenue+=value  // ↳ Aktualisiert s.stats.revenue über += mit value
 add(s.log.sales,k,n)  // ↳ Ruft add auf.
 booking(s,'Markt',value)  // ↳ Ruft booking auf.
 return ok('+'+value+' Münzen','coin','cash')  // ↳ Liefert ok('+'+value+' Münzen','coin','cash')
}  // ↳ Ende von remember
// In der Küche sind gebundene Zutaten aus beiden Beständen herausgebucht.
// Fertige Gläser belegen ihren Platz, bis die Spielerin sie abholt.
export function cook(s,k,q){  // ↳ Definiert die Funktion cook
 if(!s.up.kitchen||!Object.hasOwn(RECIPES,k)||![0,1,2].includes(q))return fail('Wähle ein Rezept in der Küche.')  // ↳ Prüft die Bedingung (!s.up.kitchen||!Object.hasOwn(RECIPES,k)||![0,1…
 if(s.kitchen.length>=KITCHEN_SLOTS)return fail('Alle Küchenplätze sind belegt.')  // ↳ Prüft die Bedingung (s.kitchen.length>=KITCHEN_SLOTS)return…
 const {input,count,cost,nights,name}=RECIPES[k]  // ↳ Ergänzt remember um const…
 if(s.bag[input][q]+s.house[input][q]<count)return fail('Zu wenig Zutaten dieser Qualität.')  // ↳ Prüft die Bedingung (s.bag[input][q]+s.house[input][q]<count)return…
 if(s.money<cost)return fail('Zu wenig Münzen.')  // ↳ Prüft die Bedingung (s.money<cost)return fail('Zu wenig Münzen.')
 take(s,input,q,count)  // ↳ Ruft take auf.
 booking(s,'Einkochküche',-cost)  // ↳ Ruft booking auf.
 s.kitchen.push({id:s.next++,k,q,left:nights})  // ↳ Ruft s.kitchen.push auf.
 return ok(name+' angesetzt',k,'cash')  // ↳ Liefert ok(name+' angesetzt',k,'cash')
}  // ↳ Ende von remember
export function collectJar(s,id){  // ↳ Definiert die Funktion collectJar
 const j=s.kitchen.find(v=>v.id===id)  // ↳ Setzt j auf s.kitchen.find(v=>v.id===id)
 if(!j||j.left)return fail('Dieses Glas ist noch nicht fertig.')  // ↳ Prüft die Bedingung (!j||j.left)return fail('Dieses Glas ist noch…
 if(!put(s,j.k,j.q,1))return fail('Schaffe erst Platz im Rucksack oder Lager.')  // ↳ Prüft die Bedingung (!put(s,j.k,j.q,1))return fail('Schaffe erst…
 s.kitchen.splice(s.kitchen.indexOf(j),1)  // ↳ Ruft s.kitchen.splice auf.
 return ok('+1 '+RECIPES[j.k].name,j.k,'harvest')  // ↳ Liefert ok('+1 '+RECIPES[j.k].name,j.k,'harvest')
}  // ↳ Ende von remember
export function coop(s,action){  // ↳ Definiert die Funktion coop
 const c=s.chickens  // ↳ Setzt c auf s.chickens
 if(action==='pet'){  // ↳ Prüft die Bedingung (action==='pet')
  if(c.pet)return fail('Beide sind schon gestreichelt.')  // ↳ Prüft die Bedingung (c.pet)return fail('Beide sind schon…
  c.pet=true;c.joy=Math.min(100,c.joy+8)  // ↳ Setzt c.pet auf true;c.joy=Math.min(100,c.joy+8)
  return ok('Zutraulicher','hen')  // ↳ Liefert ok('Zutraulicher','hen')
 }  // ↳ Ende von remember
 if(action==='feed'){  // ↳ Prüft die Bedingung (action==='feed')
  if(c.fed)return fail('Heute schon gefüttert.')  // ↳ Prüft die Bedingung (c.fed)return fail('Heute schon gefüttert.')
  if(s.items.wheat<1)return fail('Futter gibt es am Markt.')  // ↳ Prüft die Bedingung (s.items.wheat<1)return fail('Futter gibt es am…
  s.items.wheat--;c.fed=true  // ↳ Ergänzt remember um s.items.wheat--;c.fed=true
  return ok('Hennen gefüttert','wheat')  // ↳ Liefert ok('Hennen gefüttert','wheat')
 }  // ↳ Ende von remember
 if(!c.eggs)return fail('Das Nest ist leer.')  // ↳ Prüft die Bedingung (!c.eggs)return fail('Das Nest ist leer.')
 const n=c.eggs  // ↳ Setzt n auf c.eggs
 if(!put(s,'egg',1,n))return fail('Zu wenig Platz im Lager.')  // ↳ Prüft die Bedingung (!put(s,'egg',1,n))return fail('Zu wenig Platz…
 c.eggs=0;s.stats.eggs+=n  // ↳ Setzt c.eggs auf 0;s.stats.eggs+=n
 add(s.log.harvest,'egg',n)  // ↳ Ruft add auf.
 s.log.grades[1]+=n  // ↳ Aktualisiert s.log.grades[1] über += mit n
 return ok('+'+n+' Eier','egg','harvest')  // ↳ Liefert ok('+'+n+' Eier','egg','harvest')
}  // ↳ Ende von remember
function newOrder(s,key,count) {  // ↳ Definiert die Funktion newOrder
 const goods=keys(GOODS).filter(k=>s.up.kitchen||!RECIPES[k])  // ↳ Setzt goods auf keys(GOODS).filter(k=>s.up.kitchen…
 const k=key||goods[Math.floor(rand(s)*goods.length)]  // ↳ Setzt k auf key||goods[Math.floor(rand(s)*good…
 const n=count||2+Math.floor(rand(s)*4)  // ↳ Setzt n auf count||2+Math.floor(rand(s)*4)
 s.orders.push({id:s.next++,k,n,customer:Math.floor(rand(s)*CUSTOMERS.length),reward:Math.ceil(GOODS[k].base*n*1.52)})  // ↳ Ruft s.orders.push auf.
}  // ↳ Ende von newOrder
export function claim(s,id){  // ↳ Definiert die Funktion claim
 const goal=INTRO.find(g=>g.id===id)  // ↳ Setzt goal auf INTRO.find(g=>g.id===id)
 let value  // ↳ Ergänzt newOrder um let value
 if(goal){  // ↳ Prüft die Bedingung (goal)
  if(s.claimed.includes(id)||s.stats[goal.stat]<goal.need)return fail('Ziel noch nicht erreicht.')  // ↳ Prüft die Bedingung (s.claimed.includes(id)||s.stats[goal.stat]<goal…
  value=goal.reward  // ↳ Setzt value auf goal.reward
  s.claimed.push(id)  // ↳ Ruft s.claimed.push auf.
 }else{  // ↳ Wechselt zum Alternativzweig.
  const order=s.orders.find(o=>o.id===id)  // ↳ Setzt order auf s.orders.find(o=>o.id===id)
  if(!order||amount(s,order.k)<order.n)return fail('Die Lieferung ist noch unvollständig.')  // ↳ Prüft die Bedingung (!order||amount(s,order.k)<order.n)return…
  let rest=order.n  // ↳ Setzt rest auf order.n
  for(let q=0;q<3;q++){  // ↳ Steuert die Schleife mit let q=0;q<3;q++)
   const n=Math.min(rest,s.bag[order.k][q]+s.house[order.k][q])  // ↳ Setzt n auf Math.min(rest,s.bag[order.k][q]+s.…
   take(s,order.k,q,n)  // ↳ Ruft take auf.
   rest-=n  // ↳ Aktualisiert rest über -= mit n
  }  // ↳ Ende von newOrder
  add(s.log.sales,order.k,order.n)  // ↳ Ruft add auf.
  s.stats.orders++  // ↳ Ergänzt newOrder um s.stats.orders++
  value=order.reward  // ↳ Setzt value auf order.reward
  s.orders=s.orders.filter(o=>o!==order)  // ↳ Setzt s.orders auf s.orders.filter(o=>o!==order)
 }  // ↳ Ende von newOrder
 s.fame+=2  // ↳ Aktualisiert s.fame über += mit 2
 booking(s,goal?'Meilensteine':'Lieferungen',value)  // ↳ Ruft booking auf.
 return ok('+'+value+' Münzen','coin','cash')  // ↳ Liefert ok('+'+value+' Münzen','coin','cash')
}  // ↳ Ende von newOrder
export function seedGift(s){  // ↳ Definiert die Funktion seedGift
 if(s.dailySeed)return fail('Morgen gibt es wieder Saatgut.')  // ↳ Prüft die Bedingung (s.dailySeed)return fail('Morgen gibt es wieder…
 s.dailySeed=true;s.seeds.radish+=2  // ↳ Setzt s.dailySeed auf true;s.seeds.radish+=2
 return ok('+2 Radieschensamen','radish')  // ↳ Liefert ok('+2 Radieschensamen','radish')
}  // ↳ Ende von newOrder
export function finishDay(s){  // ↳ Definiert die Funktion finishDay
 const old=dateInfo(s),log=s.log  // ↳ Setzt old auf dateInfo(s),log=s.log
 let thirsty=0,newWeeds=0,depleted=0  // ↳ Setzt thirsty auf 0,newWeeds=0,depleted=0
 s.tiles.forEach(t=>{  // ↳ Ruft s.tiles.forEach auf.
  if(t.kind!=='bed')return  // ↳ Prüft die Bedingung (t.kind!=='bed')return
  const water=moisture(s,t),growing=!!t.crop&&!ready(t)&&water>=waterNeed(t)  // ↳ Setzt water auf moisture(s,t),growing=!!t.crop&&!r…
  soilNight(s,t,water,growing)  // ↳ Ruft soilNight auf.
  if(!t.crop||ready(t))return  // ↳ Prüft die Bedingung (!t.crop||ready(t))return
  if(growing){  // ↳ Prüft die Bedingung (growing)
   if(s.options.nutrients&&t.soil.deficit)depleted++  // ↳ Prüft die Bedingung (s.options.nutrients&&t.soil.deficit)depleted++
   t.age++;log.grown++  // ↳ Ergänzt newOrder um t.age++;log.grown++
   if(t.weed&&s.options.weeds)t.care++  // ↳ Prüft die Bedingung (t.weed&&s.options.weeds)t.care++
   if(!ready(t)&&s.options.weeds&&!t.weed&&rand(s)<.115){t.weed=true;newWeeds++}  // ↳ Prüft die Bedingung (!ready(t)&&s.options.weeds&&!t.weed&&rand(s)<.1…
  }else thirsty++  // ↳ Wechselt zum Alternativzweig.
 })  // ↳ Ende von newOrder
 if(thirsty)log.events.push(thirsty+' trockene Beete haben eine Wachstumspause eingelegt.')  // ↳ Prüft die Bedingung (thirsty)log.events.push(thirsty+' trockene…
 if(depleted)log.events.push('Nährstoffmangel auf '+depleted+' Beet'+(depleted>1?'en':'')+'. Kompost oder eine Anbaupause hilft.')  // ↳ Prüft die Bedingung (depleted)log.events.push('Nährstoffmangel auf…
 if(newWeeds)log.events.push('Neues Unkraut auf '+newWeeds+' Beet'+(newWeeds>1?'en':'')+'. Mit der Hand jäten.')  // ↳ Prüft die Bedingung (newWeeds)log.events.push('Neues Unkraut auf…
 const h=s.chickens  // ↳ Setzt h auf s.chickens
 h.joy=clamp(h.joy+(h.fed?6:-10),0,100)  // ↳ Setzt h.joy auf clamp(h.joy+(h.fed?6:-10),0,100)
 log.eggs=h.fed?Math.min(6-h.eggs,h.joy>=50?2:1):0  // ↳ Setzt log.eggs auf h.fed?Math.min(6-h.eggs,h.joy>=50?…
 h.eggs+=log.eggs  // ↳ Aktualisiert h.eggs über += mit log.eggs
 if(h.fed)log.events.push(log.eggs?('Im Nest liegen '+log.eggs+' neue Eier.'):'Das Nest ist voll.')  // ↳ Prüft die Bedingung (h.fed)log.events.push(log.eggs?('Im Nest…
 else log.events.push('Ohne Futter haben die Hennen keine neuen Eier gelegt.')  // ↳ Verarbeitet den übrigen Fall.
 h.fed=false;h.pet=false  // ↳ Setzt h.fed auf false;h.pet=false
 const active=s.kitchen.find(j=>j.left>0)  // ↳ Setzt active auf s.kitchen.find(j=>j.left>0)
 if(active&&--active.left===0){  // ↳ Prüft die Bedingung (active&&--active.left===0)
  add(log.made,active.k,1)  // ↳ Ruft add auf.
  log.events.push(RECIPES[active.k].name+' ist fertig. Hole dein Glas in der Küche ab.')  // ↳ Ruft log.events.push auf.
 }  // ↳ Ende von newOrder
 const before={}  // ↳ Setzt before auf {}
 for(const k of keys(GOODS)){  // ↳ Steuert die Schleife mit const k of keys(GOODS))
  before[k]=price(s,k)  // ↳ Setzt before[k] auf price(s,k)
  const m=s.market[k]  // ↳ Setzt m auf s.market[k]
  m.history.push(before[k])  // ↳ Ruft m.history.push auf.
  if(m.history.length>28)m.history.shift()  // ↳ Prüft die Bedingung (m.history.length>28)m.history.shift()
  m.supply=Math.max(0,Math.floor(m.supply*.65)-1)  // ↳ Setzt m.supply auf Math.max(0,Math.floor(m.supply*.65…
  // Das Glas teilt den Nachfragetrend der Zutat, hat aber einen eigenen
  // Angebotsdruck. So verbrauchen neue Produkte keine alten Zufallszahlen.
  m.interest=RECIPES[k]?s.market[RECIPES[k].input].interest:clamp(.65*m.interest+.35*(.73+.54*rand(s)),.82,1.18)  // ↳ Setzt m.interest auf RECIPES[k]?s.market[RECIPES[k].inp…
 }  // ↳ Ende von newOrder
 const total=totals(log)  // ↳ Setzt total auf totals(log)
 s.record.profit=Math.max(total.profit,s.record.profit)  // ↳ Setzt s.record.profit auf Math.max(total.profit,s.record.pro…
 s.record.gain+=total.plus;s.record.cost+=total.minus  // ↳ Aktualisiert s.record.gain über += mit total.plus;s.record.cost+=total.minus
 const report={day:s.day,...old,log,...total,money:s.money,health:s.health,xp:s.xp,fame:s.fame,  // ↳ Setzt report auf {day:s.day,...old,log,...total,mon…
  used:used(s,'house')+used(s,'bag'),capacity:capacity(s,'house')+capacity(s,'bag'),delta:{}}  // ↳ Legt den Eintrag used fest.
 s.reports.push(report)  // ↳ Ruft s.reports.push auf.
 if(s.reports.length>112)s.reports.shift()  // ↳ Prüft die Bedingung (s.reports.length>112)s.reports.shift()
 s.day++;s.calendar++;s.minutes=420;s.weather=s.forecast;s.dailySeed=false  // ↳ Ergänzt newOrder um s.day++;s.calendar++;s.minutes=420;s…
 const r=rand(s),winter=season({...s,calendar:s.calendar+1})===3  // ↳ Setzt r auf rand(s),winter=season({...s,calend…
 s.forecast=r<.26?(winter?'snow':'rain'):r<.48?'cloud':r<.55?'mist':'sun'  // ↳ Setzt s.forecast auf r<.26?(winter?'snow':'rain'):r<.48…
 if(s.forecast==='sun'&&winter&&r>.83)s.forecast='snow'  // ↳ Prüft die Bedingung (s.forecast==='sun'&&winter&&r>.83)s.forecast='s…
 for(const k of keys(GOODS))report.delta[k]=price(s,k)-before[k]  // ↳ Steuert die Schleife mit const k of…
 if(season(s)!==old.season)log.events.push('Die neue Jahreszeit hat begonnen.')  // ↳ Prüft die Bedingung (season(s)!==old.season)log.events.push('Die…
 s.health=Math.min(100,s.health+60);s.log=dayLog();s.undo=[]  // ↳ Setzt s.health auf Math.min(100,s.health+60);s.log=da…
 while(s.orders.length<3)newOrder(s)  // ↳ Steuert die Schleife mit s.orders.length<3)newOrder(s)
 return report  // ↳ Liefert report
}  // ↳ Ende von newOrder
export function advice(s){  // ↳ Definiert die Funktion advice
 const n=needs(s),a=[]  // ↳ Setzt n auf needs(s),a=[]
 if(room(s)<8)a.push(['bag','Wenig Platz für die Ernte. Verkaufe Waren oder vergrößere dein Lager.','sell'])  // ↳ Prüft die Bedingung (room(s)<8)a.push(['bag','Wenig Platz für die…
 if(n.ripe)a.push(['basket',n.ripe+' Beete sind erntereif. Klicke mit der Hand auf die reifen Pflanzen.','field'])  // ↳ Prüft die Bedingung (n.ripe)a.push(['basket',n.ripe+' Beete sind…
 if(n.dry)a.push(['water',n.dry+' Beete sind trocken. Gieße sie für die nächste Wachstumsnacht.','field'])  // ↳ Prüft die Bedingung (n.dry)a.push(['water',n.dry+' Beete sind…
 if(n.weeds)a.push(['weed','Entferne Unkraut mit der Hand, um die Qualität zu schützen.','field'])  // ↳ Prüft die Bedingung (n.weeds)a.push(['weed','Entferne Unkraut mit…
 if(s.options.nutrients&&s.tiles.some(t=>t.kind==='bed'&&ELEMENTS.some(k=>t.soil[k]<15)))a.push(['compost','Einzelne Beete sind ausgelaugt. Prüfe die Bodenwerte und plane eine Pause oder Kompost ein.','soil'])  // ↳ Prüft die Bedingung (s.options.nutrients&&s.tiles.some(t=>t.kind==='…
 if(s.tiles.some(t=>t.plan&&!t.crop))a.push(['seed','Ein freies Beet hat eine vorgemerkte Sorte. Im Bodenplan kannst du sie aussäen.','soil'])  // ↳ Prüft die Bedingung (s.tiles.some(t=>t.plan&&!t.crop))a.push(['seed'…
 if(s.kitchen.some(j=>!j.left))a.push(['jam','In der Küche warten fertige Gläser. Hole sie für den Markt ab.','kitchen'])  // ↳ Prüft die Bedingung (s.kitchen.some(j=>!j.left))a.push(['jam','In…
 if(!s.chickens.fed)a.push(['hen','Eine Portion Futter für beide Hennen bringt morgens frische Eier.','coop'])  // ↳ Prüft die Bedingung (!s.chickens.fed)a.push(['hen','Eine Portion…
 if(s.money<15&&!s.dailySeed)a.push(['radish','Am Markt warten zwei kostenlose Radieschensamen auf dich.','buy'])  // ↳ Prüft die Bedingung (s.money<15&&!s.dailySeed)a.push(['radish','Am…
 const best=keys(GOODS).find(k=>amount(s,k)&&price(s,k)>GOODS[k].base*1.09)  // ↳ Setzt best auf keys(GOODS).find(k=>amount(s,k)&&p…
 if(best)a.push([best,GOODS[best].name+' erzielt gerade einen guten Preis.','sell'])  // ↳ Prüft die Bedingung (best)a.push([best,GOODS[best].name+' erzielt…
 if(!a.length)a.push(['flowers','Dein Hof ist versorgt. Plane neue Beete oder beende den Tag.','field'])  // ↳ Prüft die Bedingung (!a.length)a.push(['flowers','Dein Hof ist…
 return a  // ↳ Liefert a
}  // ↳ Ende von newOrder
