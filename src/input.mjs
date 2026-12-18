import {CROPS,DECOR,BUILDINGS,QUALITY,TOOLS} from './data.mjs'  // ↳ Bindet {CROPS,DECOR,BUILDINGS,QUALITY,TOOLS} from… ein.
import {ready,wet,quality} from './sim.mjs'  // ↳ Bindet {ready,wet,quality} from './sim.mjs' ein.
import {snap,row,rectangle,inBox,spot,locate,clamp,fromLocal,distance} from './world.mjs'  // ↳ Bindet {snap,row,rectangle,inBox,spot,locate,clamp,from… ein.
import {destination,conflict,positions,buildPlan} from './layout.mjs'  // ↳ Bindet {destination,conflict,positions,buildPlan} from… ein.
import {moisture,ELEMENTS} from './soil.mjs'  // ↳ Bindet {moisture,ELEMENTS} from './soil.mjs' ein.
import {building,atTile} from './paint.mjs'  // ↳ Bindet {building,atTile} from './paint.mjs' ein.
import {enqueue,clearJobs} from './walk.mjs'  // ↳ Bindet {enqueue,clearJobs} from './walk.mjs' ein.
import {esc} from './icons.mjs'  // ↳ Bindet {esc} from './icons.mjs' ein.

export function bindInput(ctx) {  // ↳ Definiert die Funktion bindInput
 const {u,cam,canvas,keys,act,msg,audio,hud}=ctx  // ↳ Ergänzt den aktuellen Ausdruck um const…
 const pointers=new Map()  // ↳ Setzt pointers auf new Map()
 let drag=null,delay=0,pinch=null  // ↳ Setzt drag auf null,delay=0,pinch=null
 const position=p=>u.free?{x:p.x,y:p.y,diag:u.diag}:snap(p,u.diag)  // ↳ Setzt position auf p=>u.free?{x:p.x,y:p.y,diag:u.diag…
 const tip=document.getElementById('tip')  // ↳ Setzt tip auf document.getElementById('tip')
 const hide=()=>{clearTimeout(delay);tip.hidden=true}  // ↳ Setzt hide auf ()=>{clearTimeout(delay);tip.hidde…
 function tooltip(x,y,name,detail=''){  // ↳ Definiert die Funktion tooltip
  if(u.photo)return  // ↳ Prüft die Bedingung (u.photo)return
  tip.innerHTML=detail?'<strong>'+esc(name)+'</strong>'+esc(detail):esc(name)  // ↳ Setzt tip.innerHTML auf detail?'<strong>'+esc(name)+'</str…
  tip.hidden=false  // ↳ Setzt tip.hidden auf false
  tip.style.left=clamp(x+14,6,Math.max(6,cam.w-tip.offsetWidth-8))+'px'  // ↳ Setzt tip.style.left auf clamp(x+14,6,Math.max(6,cam.w-tip.…
  tip.style.top=(y+tip.offsetHeight+31>cam.h?y-tip.offsetHeight-18:y+18)+'px'  // ↳ Setzt tip.style.top auf (y+tip.offsetHeight+31>cam.h?y-tip…
 }  // ↳ Ende von tooltip
 function hint(p,x,y){  // ↳ Definiert die Funktion hint
  const s=ctx.state(),t=atTile(s,p),b=building(p)  // ↳ Setzt s auf ctx.state(),t=atTile(s,p),b=buildi…
  if(b&&!t&&u.tool==='hand')return tooltip(x,y,BUILDINGS[b].name,'Klicken zum Öffnen')  // ↳ Prüft die Bedingung (b&&!t&&u.tool==='hand')return…
  if(u.tool==='hoe'||u.tool==='build'){  // ↳ Prüft die Bedingung (u.tool==='hoe'||u.tool==='build')
   const a=position(p),err=spot(s,a)  // ↳ Setzt a auf position(p),err=spot(s,a)
   const obj=DECOR[u.build]  // ↳ Setzt obj auf DECOR[u.build]
   return tooltip(x,y,err||(u.tool==='hoe'?'Beet anlegen':obj.name+' · '+obj.cost+' Münzen'))  // ↳ Liefert tooltip(x,y,err||(u.tool==='hoe'?'Beet…
  }  // ↳ Ende von hint
  if(u.tool==='relocate')return  // ↳ Prüft die Bedingung (u.tool==='relocate')return
  if(!t&&ctx.onAnimal(p)&&u.tool==='hand')return tooltip(x,y,'Hühner','Klicken zum Versorgen')  // ↳ Prüft die Bedingung (!t&&ctx.onAnimal(p)&&u.tool==='hand')return…
  if(!t)return  // ↳ Prüft die Bedingung (!t)return
  if(t.kind!=='bed')return tooltip(x,y,DECOR[t.kind].name,t.kind==='bench'?'Mit der Hand ausruhen':DECOR[t.kind].info||'Mit dem Spaten entfernen')  // ↳ Prüft die Bedingung (t.kind!=='bed')return…
  if(u.tool==='soil')return tooltip(x,y,'Beet '+t.id+' · '+(CROPS[t.crop]?.name||'Frei'),  // ↳ Prüft die Bedingung (u.tool==='soil')return tooltip(x,y,'Beet…
   'Wasser '+moisture(s,t)+' %'+(s.options.nutrients?' · N/P/K '+ELEMENTS.map(k=>t.soil[k]).join('/'):'')+  // ↳ Ergänzt hint um 'Wasser '+moisture(s,t)+'…
   (t.plan?'\nGeplant · '+CROPS[t.plan].name:'')+'\nFür Bodenplan anklicken')  // ↳ Ergänzt hint um (t.plan?'\nGeplant ·…
  const water=wet(s,t)?'Feucht':'Trocken',extra=(t.feed?' · Gedüngt':'')+(t.plan?' · Geplant '+CROPS[t.plan].name:'')  // ↳ Setzt water auf wet(s,t)?'Feucht':'Trocken',extra=…
  if(!t.crop)return tooltip(x,y,'Freies Beet',water+extra+' · Saatgut wählen'+(t.last?'\nZuletzt hier angebaut · '+CROPS[t.last].name:''))  // ↳ Prüft die Bedingung (!t.crop)return tooltip(x,y,'Freies…
  const v=CROPS[t.crop]  // ↳ Setzt v auf CROPS[t.crop]
  const status=ready(t)?'Erntereif · '+v.yield+' Stück · '+QUALITY[quality(t,s.options)]:water+extra+' · Noch '+(v.days-t.age)+(v.days-t.age>1?' Nächte':' Nacht')  // ↳ Setzt status auf ready(t)?'Erntereif · '+v.yield+'…
  tooltip(x,y,v.name,status+(t.weed?'\nUnkraut mit der Hand entfernen':'')+(v.cycles?'\nErnte '+(t.round+1)+' von '+v.cycles:''))  // ↳ Ruft tooltip auf.
 }  // ↳ Ende von hint
 function targets(p){  // ↳ Definiert die Funktion targets
  if(!drag?.start)return [position(p)]  // ↳ Prüft die Bedingung (!drag?.start)return [position(p)]
  return (drag.area?rectangle:row)(drag.start,p)  // ↳ Liefert (drag.area?rectangle:row)(drag.start,p)
 }  // ↳ Ende von targets
 function preview(p){  // ↳ Definiert die Funktion preview
  u.hover=p;u.preview=[];u.box=null;u.ghost=null;u.summary=''  // ↳ Setzt u.hover auf p;u.preview=[];u.box=null;u.ghost=…
  if(!p||u.photo)return  // ↳ Prüft die Bedingung (!p||u.photo)return
  const s=ctx.state()  // ↳ Setzt s auf ctx.state()
  if(u.tool==='relocate'){  // ↳ Prüft die Bedingung (u.tool==='relocate')
   if(u.selection.length){  // ↳ Prüft die Bedingung (u.selection.length)
    u.ghost=destination(u.selection,p,u.free)  // ↳ Setzt u.ghost auf destination(u.selection,p,u.free)
    u.invalid=conflict(s,u.ghost)  // ↳ Setzt u.invalid auf conflict(s,u.ghost)
   }else if(drag&&!drag.pan){  // ↳ Wechselt zum Alternativzweig.
    u.box={start:drag.origin,end:p,tiles:inBox(s.tiles,drag.origin,p)}  // ↳ Setzt u.box auf {start:drag.origin,end:p,tiles:inB…
   }  // ↳ Ende von preview
  }else if(u.tool==='hoe'||u.tool==='build'){  // ↳ Wechselt zum Alternativzweig.
   const v=buildPlan(s,u,targets(p))  // ↳ Setzt v auf buildPlan(s,u,targets(p))
   u.preview=v.preview  // ↳ Setzt u.preview auf v.preview
   if(drag?.start)u.summary=v.count+' / '+v.preview.length+' Plätze'+(v.cost?' · '+v.cost+' Münzen':'')  // ↳ Prüft die Bedingung (drag?.start)u.summary=v.count+' /…
  }  // ↳ Ende von preview
 }  // ↳ Ende von preview
 function paintAt(p){  // ↳ Definiert die Funktion paintAt
  const s=ctx.state(),t=atTile(s,p)  // ↳ Setzt s auf ctx.state(),t=atTile(s,p)
  if(t&&!drag.tiles.some(a=>a.id===t.id))drag.tiles.push(t)  // ↳ Prüft die Bedingung (t&&!drag.tiles.some(a=>a.id===t.id))drag.tiles.…
 }  // ↳ Ende von paintAt
 function commit(d,p){  // ↳ Definiert die Funktion commit
  const s=ctx.state(),tool=u.tool  // ↳ Setzt s auf ctx.state(),tool=u.tool
  if(d.tool!==tool)return  // ↳ Prüft die Bedingung (d.tool!==tool)return
  if(u.photo||d.pan&&d.moved)return  // ↳ Prüft die Bedingung (u.photo||d.pan&&d.moved)return
  if(d.button!==0){  // ↳ Prüft die Bedingung (d.button!==0)
   if(!d.moved){clearJobs(u);act('tool:hand')}  // ↳ Prüft die Bedingung (!d.moved){clearJobs(u);act('tool:hand')}
   return  // ↳ Beendet den Aufruf.
  }  // ↳ Ende von commit
  if(d.alt)return  // ↳ Prüft die Bedingung (d.alt)return
  if(tool==='soil'){  // ↳ Prüft die Bedingung (tool==='soil')
   const tile=atTile(s,p)  // ↳ Setzt tile auf atTile(s,p)
   if(tile?.kind==='bed'){u.bed=tile.id;act('open:soil')}  // ↳ Prüft die Bedingung (tile?.kind==='bed'){u.bed=tile.id;act('open:soi…
   else msg('Wähle ein Beet, um seinen Bodenplan zu öffnen.')  // ↳ Verarbeitet den übrigen Fall.
   return  // ↳ Beendet den Aufruf.
  }  // ↳ Ende von commit
  if(tool==='relocate'){  // ↳ Prüft die Bedingung (tool==='relocate')
   if(u.selection.length){  // ↳ Prüft die Bedingung (u.selection.length)
    act('place',positions(destination(u.selection,p,u.free)))  // ↳ Ruft act auf.
   }else{  // ↳ Wechselt zum Alternativzweig.
    const list=d.moved?inBox(s.tiles,d.origin,p):[atTile(s,p)].filter(Boolean)  // ↳ Setzt list auf d.moved?inBox(s.tiles,d.origin,p):…
    if(!list.length){msg('Tippe auf ein Objekt oder ziehe einen Rahmen darum.');return}  // ↳ Prüft die Bedingung (!list.length){msg('Tippe auf ein Objekt oder…
    u.selection=list.sort((a,b)=>distance(a,d.origin)-distance(b,d.origin))  // ↳ Setzt u.selection auf list.sort((a,b)=>distance(a,d.orig…
    hud()  // ↳ Ruft hud auf.
   }  // ↳ Ende von commit
   return  // ↳ Beendet den Aufruf.
  }  // ↳ Ende von commit
  if(u.paused){msg('Pause · Mit der Leertaste weiterspielen.');return}  // ↳ Prüft die Bedingung (u.paused){msg('Pause · Mit der Leertaste…
  const b=building(p)  // ↳ Setzt b auf building(p)
  if(tool==='hand'&&!d.moved&&ctx.onAnimal(p)&&!locate(s,p)){  // ↳ Prüft die Bedingung (tool==='hand'&&!d.moved&&ctx.onAnimal(p)&&!loca…
   const v=BUILDINGS.coop  // ↳ Setzt v auf BUILDINGS.coop
   enqueue(u,{tool:'visit',tab:v.tab,point:{x:v.door[0],y:v.door[1]}})  // ↳ Ruft enqueue auf.
   return  // ↳ Beendet den Aufruf.
  }  // ↳ Ende von commit
  if(!d.moved&&b&&tool==='hand'&&!locate(s,p)){  // ↳ Prüft die Bedingung (!d.moved&&b&&tool==='hand'&&!locate(s,p))
   const v=BUILDINGS[b]  // ↳ Setzt v auf BUILDINGS[b]
   enqueue(u,{tool:'visit',tab:v.tab,point:{x:v.door[0],y:v.door[1]}})  // ↳ Ruft enqueue auf.
   return  // ↳ Beendet den Aufruf.
  }  // ↳ Ende von commit
  if(d.start){  // ↳ Prüft die Bedingung (d.start)
   const points=(d.area?rectangle:row)(d.start,p)  // ↳ Setzt points auf (d.area?rectangle:row)(d.start,p)
   const {preview,count,reason}=buildPlan(s,u,points)  // ↳ Ergänzt commit um const…
   for(const {bad,...pos} of preview){  // ↳ Steuert die Schleife mit const {bad,...pos} of preview)
    if(!bad)enqueue(u,{tool,point:pos,choice:u.build})  // ↳ Prüft die Bedingung (!bad)enqueue(u,{tool,point:pos,choice:u.build})
   }  // ↳ Ende von commit
   if(reason)msg(count?count+' von '+points.length+' Plätzen beauftragt. '+reason:reason)  // ↳ Prüft die Bedingung (reason)msg(count?count+' von '+points.length+'…
   return  // ↳ Beendet den Aufruf.
  }  // ↳ Ende von commit
  const t=atTile(s,p)  // ↳ Setzt t auf atTile(s,p)
  const plots=d.tiles.length?d.tiles:t?[t]:[]  // ↳ Setzt plots auf d.tiles.length?d.tiles:t?[t]:[]
  if(tool==='hand'){  // ↳ Prüft die Bedingung (tool==='hand')
   if(!t||t.kind==='stone'){enqueue(u,{tool:'walk',point:p});return}  // ↳ Prüft die Bedingung (!t||t.kind==='stone'){enqueue(u,{tool:'walk',po…
   if(t.kind==='bed'&&!t.crop){act('tool:seed');return}  // ↳ Prüft die Bedingung (t.kind==='bed'&&!t.crop){act('tool:seed');retur…
   if(t.kind==='bed'&&t.crop&&!t.weed&&!ready(t)&&wet(s,t)){  // ↳ Prüft die Bedingung (t.kind==='bed'&&t.crop&&!t.weed&&!ready(t)&&wet…
    msg(CROPS[t.crop].name+' · Bereits versorgt.');return  // ↳ Ruft msg auf.
   }  // ↳ Ende von commit
  }  // ↳ Ende von commit
  if(!plots.length){msg(tool==='seed'?'Lege erst mit der Hacke ein Beet an.':'Wähle ein passendes Beet.');return}  // ↳ Prüft die Bedingung (!plots.length){msg(tool==='seed'?'Lege erst…
  for(const a of plots){  // ↳ Steuert die Schleife mit const a of plots)
   if(a.kind!=='bed'&&!['hand','remove'].includes(tool))continue  // ↳ Prüft die Bedingung (a.kind!=='bed'&&!['hand','remove'].includes(too…
   enqueue(u,{tool,point:{x:a.x,y:a.y,diag:a.diag},choice:u.seed,id:a.id})  // ↳ Ruft enqueue auf.
  }  // ↳ Ende von commit
 }  // ↳ Ende von commit
 canvas.addEventListener('contextmenu',e=>e.preventDefault())  // ↳ Ruft canvas.addEventListener auf.
 canvas.addEventListener('pointerdown',e=>{  // ↳ Ruft canvas.addEventListener auf.
  if(u.page)return  // ↳ Prüft die Bedingung (u.page)return
  e.preventDefault();canvas.focus({preventScroll:true});audio.enable();hide()  // ↳ Ruft e.preventDefault auf.
  const x=e.clientX,y=e.clientY  // ↳ Setzt x auf e.clientX,y=e.clientY
  pointers.set(e.pointerId,{x,y})  // ↳ Ruft pointers.set auf.
  canvas.setPointerCapture(e.pointerId)  // ↳ Ruft canvas.setPointerCapture auf.
  if(pointers.size>1){  // ↳ Prüft die Bedingung (pointers.size>1)
   drag=null;preview(null)  // ↳ Setzt drag auf null;preview(null)
   const [a,b]=Array.from(pointers.values())  // ↳ Ergänzt commit um const…
   pinch={dist:Math.hypot(a.x-b.x,a.y-b.y),x:(a.x+b.x)/2,y:(a.y+b.y)/2}  // ↳ Setzt pinch auf {dist:Math.hypot(a.x-b.x,a.y-b.y)…
   return  // ↳ Beendet den Aufruf.
  }  // ↳ Ende von commit
  const p=cam.world(x,y)  // ↳ Setzt p auf cam.world(x,y)
  const pan=e.button!==0||u.photo||u.tool==='hand'||e.altKey  // ↳ Setzt pan auf e.button!==0||u.photo||u.tool==='h…
  drag={x,y,px:x,py:y,button:e.button,alt:e.altKey,tiles:[],pan,moved:false,tool:u.tool,origin:p,area:u.area||e.shiftKey}  // ↳ Setzt drag auf {x,y,px:x,py:y,button:e.button,alt…
  if(!pan&&['hoe','build'].includes(u.tool))drag.start=position(p)  // ↳ Prüft die Bedingung (!pan&&['hoe','build'].includes(u.tool))drag.sta…
  else if(!pan)paintAt(p)  // ↳ Prüft die Bedingung (!pan)paintAt(p)
  preview(p)  // ↳ Ruft preview auf.
 })  // ↳ Ende von commit
 canvas.addEventListener('pointermove',e=>{  // ↳ Ruft canvas.addEventListener auf.
  if(u.page)return  // ↳ Prüft die Bedingung (u.page)return
  hide()  // ↳ Ruft hide auf.
  const x=e.clientX,y=e.clientY,p=cam.world(x,y)  // ↳ Setzt x auf e.clientX,y=e.clientY,p=cam.world(…
  if(pointers.has(e.pointerId))pointers.set(e.pointerId,{x,y})  // ↳ Prüft die Bedingung (pointers.has(e.pointerId))pointers.set(e.pointe…
  if(pinch&&pointers.size>=2){  // ↳ Prüft die Bedingung (pinch&&pointers.size>=2)
   const [a,b]=Array.from(pointers.values()),d=Math.hypot(a.x-b.x,a.y-b.y),cx=(a.x+b.x)/2,cy=(a.y+b.y)/2  // ↳ Ergänzt commit um const…
   cam.pan(cx-pinch.x,cy-pinch.y);cam.scale(d/Math.max(1,pinch.dist),cx,cy)  // ↳ Ruft cam.pan auf.
   pinch={dist:d,x:cx,y:cy};return  // ↳ Setzt pinch auf {dist:d,x:cx,y:cy};return
  }  // ↳ Ende von commit
  if(drag){  // ↳ Prüft die Bedingung (drag)
   if(Math.hypot(x-drag.x,y-drag.y)>6)drag.moved=true  // ↳ Prüft die Bedingung (Math.hypot(x-drag.x,y-drag.y)>6)drag.moved=true
   if(drag.pan&&drag.moved){  // ↳ Prüft die Bedingung (drag.pan&&drag.moved)
    cam.pan(x-drag.px,y-drag.py)  // ↳ Ruft cam.pan auf.
    preview(null)  // ↳ Ruft preview auf.
   }else if(!drag.pan){  // ↳ Wechselt zum Alternativzweig.
    if(!drag.start&&!['relocate','soil'].includes(u.tool)){  // ↳ Prüft die Bedingung (!drag.start&&!['relocate','soil'].includes(u.to…
     const n=Math.ceil(Math.hypot(x-drag.px,y-drag.py)/Math.max(4,cam.z*14))  // ↳ Setzt n auf Math.ceil(Math.hypot(x-drag.px,y-d…
     for(let i=1;i<=n;i++)paintAt(cam.world(drag.px+(x-drag.px)*i/n,drag.py+(y-drag.py)*i/n))  // ↳ Steuert die Schleife mit let…
    }  // ↳ Ende von commit
    preview(p)  // ↳ Ruft preview auf.
   }  // ↳ Ende von commit
   drag.px=x;drag.py=y;return  // ↳ Setzt drag.px auf x;drag.py=y;return
  }  // ↳ Ende von commit
  if(e.pointerType==='touch'||u.photo)return  // ↳ Prüft die Bedingung (e.pointerType==='touch'||u.photo)return
  preview(p)  // ↳ Ruft preview auf.
  canvas.style.cursor=u.tool==='hand'?(atTile(ctx.state(),p)||building(p)||ctx.onAnimal(p)?'pointer':'default'):'crosshair'  // ↳ Setzt canvas.style.cursor auf u.tool==='hand'?(atTile(ctx.state(…
  delay=setTimeout(()=>hint(p,x,y),370)  // ↳ Setzt delay auf setTimeout(()=>hint(p,x,y),370)
 })  // ↳ Ende von commit
 canvas.addEventListener('pointerup',e=>{  // ↳ Ruft canvas.addEventListener auf.
  pointers.delete(e.pointerId)  // ↳ Ruft pointers.delete auf.
  if(!pointers.size)pinch=null  // ↳ Prüft die Bedingung (!pointers.size)pinch=null
  if(!drag)return  // ↳ Prüft die Bedingung (!drag)return
  const d=drag  // ↳ Setzt d auf drag
  drag=null  // ↳ Setzt drag auf null
  if(!u.page)commit(d,cam.world(e.clientX,e.clientY))  // ↳ Prüft die Bedingung (!u.page)commit(d,cam.world(e.clientX,e.clientY)…
  preview(null);hide()  // ↳ Ruft preview auf.
 })  // ↳ Ende von commit
 function cancel(){pointers.clear();pinch=null;drag=null;preview(null);hide();keys.clear()}  // ↳ Definiert die Funktion cancel
 canvas.addEventListener('pointercancel',cancel)  // ↳ Ruft canvas.addEventListener auf.
 canvas.addEventListener('pointerleave',()=>{if(!drag){preview(null);hide()}})  // ↳ Ruft canvas.addEventListener auf.
 canvas.addEventListener('wheel',e=>{  // ↳ Ruft canvas.addEventListener auf.
  e.preventDefault()  // ↳ Ruft e.preventDefault auf.
  if(u.page)return  // ↳ Prüft die Bedingung (u.page)return
  cam.scale(Math.exp(-clamp(e.deltaY,-150,150)*.0015),e.clientX,e.clientY)  // ↳ Ruft cam.scale auf.
  preview(null);hide()  // ↳ Ruft preview auf.
 },{passive:false})  // ↳ Ergänzt cancel um },{passive:false})
 document.addEventListener('pointerover',e=>{  // ↳ Ruft document.addEventListener auf.
  const b=e.target.closest('[data-tip]')  // ↳ Setzt b auf e.target.closest('[data-tip]')
  if(!b||e.pointerType==='touch')return  // ↳ Prüft die Bedingung (!b||e.pointerType==='touch')return
  hide();delay=setTimeout(()=>tooltip(e.clientX,e.clientY,b.dataset.tip),500)  // ↳ Ruft hide auf.
 })  // ↳ Ende von cancel
 document.addEventListener('pointerout',e=>{if(e.target.closest('[data-tip]'))hide()})  // ↳ Ruft document.addEventListener auf.
 document.addEventListener('click',e=>{  // ↳ Ruft document.addEventListener auf.
  if(e.target.id==='shade'){act('close');return}  // ↳ Prüft die Bedingung (e.target.id==='shade'){act('close');return}
  const b=e.target.closest('[data-do]')  // ↳ Setzt b auf e.target.closest('[data-do]')
  if(!b||b.disabled)return  // ↳ Prüft die Bedingung (!b||b.disabled)return
  hide();audio.enable();act(b.dataset.do)  // ↳ Ruft hide auf.
 })  // ↳ Ende von cancel
 window.addEventListener('keydown',e=>{  // ↳ Ruft window.addEventListener auf.
  const k=e.key.toLowerCase()  // ↳ Setzt k auf e.key.toLowerCase()
  if(k==='escape'){  // ↳ Prüft die Bedingung (k==='escape')
   e.preventDefault();cancel()  // ↳ Ruft e.preventDefault auf.
   if(u.page)act('close')  // ↳ Prüft die Bedingung (u.page)act('close')
   else if(u.photo)act('photo')  // ↳ Prüft die Bedingung (u.photo)act('photo')
   else{clearJobs(u);act('tool:hand')}  // ↳ Verarbeitet den übrigen Fall.
   return  // ↳ Beendet den Aufruf.
  }  // ↳ Ende von cancel
  if(u.page){  // ↳ Prüft die Bedingung (u.page)
   if(k==='tab'){  // ↳ Prüft die Bedingung (k==='tab')
    const a=Array.from(document.querySelectorAll('#panel button:not(:disabled),#panel input,#panel select'))  // ↳ Setzt a auf Array.from(document.querySelectorA…
    if(e.shiftKey&&document.activeElement===a[0]){e.preventDefault();a.at(-1)?.focus()}  // ↳ Prüft die Bedingung (e.shiftKey&&document.activeElement===a[0]){e.pr…
    else if(!e.shiftKey&&document.activeElement===a.at(-1)){e.preventDefault();a[0]?.focus()}  // ↳ Prüft die Bedingung (!e.shiftKey&&document.activeElement===a.at(-1))…
   }  // ↳ Ende von cancel
   return  // ↳ Beendet den Aufruf.
  }  // ↳ Ende von cancel
  if(e.ctrlKey||e.metaKey){  // ↳ Prüft die Bedingung (e.ctrlKey||e.metaKey)
   if(k==='z'){e.preventDefault();act('undo')}  // ↳ Prüft die Bedingung (k==='z'){e.preventDefault();act('undo')}
   if(k==='s'){e.preventDefault();act('save')}  // ↳ Prüft die Bedingung (k==='s'){e.preventDefault();act('save')}
   return  // ↳ Beendet den Aufruf.
  }  // ↳ Ende von cancel
  if(e.altKey)return  // ↳ Prüft die Bedingung (e.altKey)return
  if(u.tool==='relocate'&&u.selection.length&&!u.photo){  // ↳ Prüft die Bedingung (u.tool==='relocate'&&u.selection.length&&!u.pho…
   const step={arrowup:[0,-1],arrowdown:[0,1],arrowleft:[-1,0],arrowright:[1,0]}[k]  // ↳ Setzt step auf {arrowup:[0,-1],arrowdown:[0,1],ar…
   if(step){  // ↳ Prüft die Bedingung (step)
    e.preventDefault();hide()  // ↳ Ruft e.preventDefault auf.
    const a=u.ghost?.[0]||u.selection[0]  // ↳ Setzt a auf u.ghost?.[0]||u.selection[0]
    preview(u.free?{x:a.x+step[0]*5,y:a.y+step[1]*5}:fromLocal(a,...step))  // ↳ Ruft preview auf.
    return  // ↳ Beendet den Aufruf.
   }  // ↳ Ende von cancel
   if(k==='enter'&&u.ghost){  // ↳ Prüft die Bedingung (k==='enter'&&u.ghost)
    e.preventDefault();act('place',positions(u.ghost));preview(null);return  // ↳ Ruft e.preventDefault auf.
   }  // ↳ Ende von cancel
  }  // ↳ Ende von cancel
  if(['arrowup','arrowdown','arrowleft','arrowright','w','a','s','d'].includes(k)){  // ↳ Prüft die Bedingung (['arrowup','arrowdown','arrowleft','arrowright'…
   keys.add(k);e.preventDefault();hide();return  // ↳ Ruft keys.add auf.
  }  // ↳ Ende von cancel
  if(e.repeat)return  // ↳ Prüft die Bedingung (e.repeat)return
  const code=({' ':'pause',r:'rotate',g:'grid',f:'area',v:'tool:relocate',n:'tool:soil',k:'open:kitchen',e:'open:end',l:'open:storage',o:'open:tasks',t:'speed',i:'open:bag',m:'open:buy',b:'open:guide',h:'open:help',f2:'open:saves',c:'zoom:reset',p:'photo','+':'zoom:in','=':'zoom:in','-':'zoom:out'})[k]||(/^[1-8]$/.test(k)?'tool:'+TOOLS[Number(k)-1][0]:'')  // ↳ Setzt code auf ({'…
  if(code&&(!u.photo||k==='p'||code.startsWith('zoom'))){  // ↳ Prüft die Bedingung (code&&(!u.photo||k==='p'||code.startsWith('zoom…
   e.preventDefault();hide();audio.enable();act(code)  // ↳ Ruft e.preventDefault auf.
  }  // ↳ Ende von cancel
 })  // ↳ Ende von cancel
 window.addEventListener('keyup',e=>keys.delete(e.key.toLowerCase()))  // ↳ Ruft window.addEventListener auf.
 window.addEventListener('blur',cancel)  // ↳ Ruft window.addEventListener auf.
 window.addEventListener('resize',()=>{cam.resize();cancel()})  // ↳ Ruft window.addEventListener auf.
 return cancel  // ↳ Liefert cancel
}  // ↳ Ende von cancel
