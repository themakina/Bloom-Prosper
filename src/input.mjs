import {CROPS,DECOR,BUILDINGS,QUALITY,TOOLS} from './data.mjs'
import {ready,wet,quality} from './sim.mjs'
import {snap,row,rectangle,inBox,spot,locate,clamp,fromLocal,distance} from './world.mjs'
import {destination,conflict,positions,buildPlan} from './layout.mjs'
import {moisture,ELEMENTS} from './soil.mjs'
import {building,atTile} from './paint.mjs'
import {enqueue,clearJobs} from './walk.mjs'
import {esc} from './icons.mjs'

export function bindInput(ctx) {
 const {u,cam,canvas,keys,act,msg,audio,hud}=ctx
 const pointers=new Map()
 let drag=null,delay=0,pinch=null
 const position=p=>u.free?{x:p.x,y:p.y,diag:u.diag}:snap(p,u.diag)
 const tip=document.getElementById('tip')
 const hide=()=>{clearTimeout(delay);tip.hidden=true}
 function tooltip(x,y,name,detail=''){
  if(u.photo)return
  tip.innerHTML=detail?'<strong>'+esc(name)+'</strong>'+esc(detail):esc(name)
  tip.hidden=false
  tip.style.left=clamp(x+14,6,Math.max(6,cam.w-tip.offsetWidth-8))+'px'
  tip.style.top=(y+tip.offsetHeight+31>cam.h?y-tip.offsetHeight-18:y+18)+'px'
 }
 function hint(p,x,y){
  const s=ctx.state(),t=atTile(s,p),b=building(p)
  if(b&&!t&&u.tool==='hand')return tooltip(x,y,BUILDINGS[b].name,'Klicken zum Öffnen')
  if(u.tool==='hoe'||u.tool==='build'){
   const a=position(p),err=spot(s,a)
   const obj=DECOR[u.build]
   return tooltip(x,y,err||(u.tool==='hoe'?'Beet anlegen':obj.name+' · '+obj.cost+' Münzen'))
  }
  if(u.tool==='relocate')return
  if(!t&&ctx.onAnimal(p)&&u.tool==='hand')return tooltip(x,y,'Hühner','Klicken zum Versorgen')
  if(!t)return
  if(t.kind!=='bed')return tooltip(x,y,DECOR[t.kind].name,t.kind==='bench'?'Mit der Hand ausruhen':DECOR[t.kind].info||'Mit dem Spaten entfernen')
  if(u.tool==='soil')return tooltip(x,y,'Beet '+t.id+' · '+(CROPS[t.crop]?.name||'Frei'),
   'Wasser '+moisture(s,t)+' %'+(s.options.nutrients?' · N/P/K '+ELEMENTS.map(k=>t.soil[k]).join('/'):'')+
   (t.plan?'\nGeplant · '+CROPS[t.plan].name:'')+'\nFür Bodenplan anklicken')
  const water=wet(s,t)?'Feucht':'Trocken',extra=(t.feed?' · Gedüngt':'')+(t.plan?' · Geplant '+CROPS[t.plan].name:'')
  if(!t.crop)return tooltip(x,y,'Freies Beet',water+extra+' · Saatgut wählen'+(t.last?'\nZuletzt hier angebaut · '+CROPS[t.last].name:''))
  const v=CROPS[t.crop]
  const status=ready(t)?'Erntereif · '+v.yield+' Stück · '+QUALITY[quality(t,s.options)]:water+extra+' · Noch '+(v.days-t.age)+(v.days-t.age>1?' Nächte':' Nacht')
  tooltip(x,y,v.name,status+(t.weed?'\nUnkraut mit der Hand entfernen':'')+(v.cycles?'\nErnte '+(t.round+1)+' von '+v.cycles:''))
 }
 function targets(p){
  if(!drag?.start)return [position(p)]
  return (drag.area?rectangle:row)(drag.start,p)
 }
 function preview(p){
  u.hover=p;u.preview=[];u.box=null;u.ghost=null;u.summary=''
  if(!p||u.photo)return
  const s=ctx.state()
  if(u.tool==='relocate'){
   if(u.selection.length){
    u.ghost=destination(u.selection,p,u.free)
    u.invalid=conflict(s,u.ghost)
   }else if(drag&&!drag.pan){
    u.box={start:drag.origin,end:p,tiles:inBox(s.tiles,drag.origin,p)}
   }
  }else if(u.tool==='hoe'||u.tool==='build'){
   const v=buildPlan(s,u,targets(p))
   u.preview=v.preview
   if(drag?.start)u.summary=v.count+' / '+v.preview.length+' Plätze'+(v.cost?' · '+v.cost+' Münzen':'')
  }
 }
 function paintAt(p){
  const s=ctx.state(),t=atTile(s,p)
  if(t&&!drag.tiles.some(a=>a.id===t.id))drag.tiles.push(t)
 }
 function commit(d,p){
  const s=ctx.state(),tool=u.tool
  if(d.tool!==tool)return
  if(u.photo||d.pan&&d.moved)return
  if(d.button!==0){
   if(!d.moved){clearJobs(u);act('tool:hand')}
   return
  }
  if(d.alt)return
  if(tool==='soil'){
   const tile=atTile(s,p)
   if(tile?.kind==='bed'){u.bed=tile.id;act('open:soil')}
   else msg('Wähle ein Beet, um seinen Bodenplan zu öffnen.')
   return
  }
  if(tool==='relocate'){
   if(u.selection.length){
    act('place',positions(destination(u.selection,p,u.free)))
   }else{
    const list=d.moved?inBox(s.tiles,d.origin,p):[atTile(s,p)].filter(Boolean)
    if(!list.length){msg('Tippe auf ein Objekt oder ziehe einen Rahmen darum.');return}
    u.selection=list.sort((a,b)=>distance(a,d.origin)-distance(b,d.origin))
    hud()
   }
   return
  }
  if(u.paused){msg('Pause · Mit der Leertaste weiterspielen.');return}
  const b=building(p)
  if(tool==='hand'&&!d.moved&&ctx.onAnimal(p)&&!locate(s,p)){
   const v=BUILDINGS.coop
   enqueue(u,{tool:'visit',tab:v.tab,point:{x:v.door[0],y:v.door[1]}})
   return
  }
  if(!d.moved&&b&&tool==='hand'&&!locate(s,p)){
   const v=BUILDINGS[b]
   enqueue(u,{tool:'visit',tab:v.tab,point:{x:v.door[0],y:v.door[1]}})
   return
  }
  if(d.start){
   const points=(d.area?rectangle:row)(d.start,p)
   const {preview,count,reason}=buildPlan(s,u,points)
   for(const {bad,...pos} of preview){
    if(!bad)enqueue(u,{tool,point:pos,choice:u.build})
   }
   if(reason)msg(count?count+' von '+points.length+' Plätzen beauftragt. '+reason:reason)
   return
  }
  const t=atTile(s,p)
  const plots=d.tiles.length?d.tiles:t?[t]:[]
  if(tool==='hand'){
   if(!t||t.kind==='stone'){enqueue(u,{tool:'walk',point:p});return}
   if(t.kind==='bed'&&!t.crop){act('tool:seed');return}
   if(t.kind==='bed'&&t.crop&&!t.weed&&!ready(t)&&wet(s,t)){
    msg(CROPS[t.crop].name+' · Bereits versorgt.');return
   }
  }
  if(!plots.length){msg(tool==='seed'?'Lege erst mit der Hacke ein Beet an.':'Wähle ein passendes Beet.');return}
  for(const a of plots){
   if(a.kind!=='bed'&&!['hand','remove'].includes(tool))continue
   enqueue(u,{tool,point:{x:a.x,y:a.y,diag:a.diag},choice:u.seed,id:a.id})
  }
 }
 canvas.addEventListener('contextmenu',e=>e.preventDefault())
 canvas.addEventListener('pointerdown',e=>{
  if(u.page)return
  e.preventDefault();canvas.focus({preventScroll:true});audio.enable();hide()
  const x=e.clientX,y=e.clientY
  pointers.set(e.pointerId,{x,y})
  canvas.setPointerCapture(e.pointerId)
  if(pointers.size>1){
   drag=null;preview(null)
   const [a,b]=Array.from(pointers.values())
   pinch={dist:Math.hypot(a.x-b.x,a.y-b.y),x:(a.x+b.x)/2,y:(a.y+b.y)/2}
   return
  }
  const p=cam.world(x,y)
  const pan=e.button!==0||u.photo||u.tool==='hand'||e.altKey
  drag={x,y,px:x,py:y,button:e.button,alt:e.altKey,tiles:[],pan,moved:false,tool:u.tool,origin:p,area:u.area||e.shiftKey}
  if(!pan&&['hoe','build'].includes(u.tool))drag.start=position(p)
  else if(!pan)paintAt(p)
  preview(p)
 })
 canvas.addEventListener('pointermove',e=>{
  if(u.page)return
  hide()
  const x=e.clientX,y=e.clientY,p=cam.world(x,y)
  if(pointers.has(e.pointerId))pointers.set(e.pointerId,{x,y})
  if(pinch&&pointers.size>=2){
   const [a,b]=Array.from(pointers.values()),d=Math.hypot(a.x-b.x,a.y-b.y),cx=(a.x+b.x)/2,cy=(a.y+b.y)/2
   cam.pan(cx-pinch.x,cy-pinch.y);cam.scale(d/Math.max(1,pinch.dist),cx,cy)
   pinch={dist:d,x:cx,y:cy};return
  }
  if(drag){
   if(Math.hypot(x-drag.x,y-drag.y)>6)drag.moved=true
   if(drag.pan&&drag.moved){
    cam.pan(x-drag.px,y-drag.py)
    preview(null)
   }else if(!drag.pan){
    if(!drag.start&&!['relocate','soil'].includes(u.tool)){
     const n=Math.ceil(Math.hypot(x-drag.px,y-drag.py)/Math.max(4,cam.z*14))
     for(let i=1;i<=n;i++)paintAt(cam.world(drag.px+(x-drag.px)*i/n,drag.py+(y-drag.py)*i/n))
    }
    preview(p)
   }
   drag.px=x;drag.py=y;return
  }
  if(e.pointerType==='touch'||u.photo)return
  preview(p)
  canvas.style.cursor=u.tool==='hand'?(atTile(ctx.state(),p)||building(p)||ctx.onAnimal(p)?'pointer':'default'):'crosshair'
  delay=setTimeout(()=>hint(p,x,y),370)
 })
 canvas.addEventListener('pointerup',e=>{
  pointers.delete(e.pointerId)
  if(!pointers.size)pinch=null
  if(!drag)return
  const d=drag
  drag=null
  if(!u.page)commit(d,cam.world(e.clientX,e.clientY))
  preview(null);hide()
 })
 function cancel(){pointers.clear();pinch=null;drag=null;preview(null);hide();keys.clear()}
 canvas.addEventListener('pointercancel',cancel)
 canvas.addEventListener('pointerleave',()=>{if(!drag){preview(null);hide()}})
 canvas.addEventListener('wheel',e=>{
  e.preventDefault()
  if(u.page)return
  cam.scale(Math.exp(-clamp(e.deltaY,-150,150)*.0015),e.clientX,e.clientY)
  preview(null);hide()
 },{passive:false})
 document.addEventListener('pointerover',e=>{
  const b=e.target.closest('[data-tip]')
  if(!b||e.pointerType==='touch')return
  hide();delay=setTimeout(()=>tooltip(e.clientX,e.clientY,b.dataset.tip),500)
 })
 document.addEventListener('pointerout',e=>{if(e.target.closest('[data-tip]'))hide()})
 document.addEventListener('click',e=>{
  if(e.target.id==='shade'){act('close');return}
  const b=e.target.closest('[data-do]')
  if(!b||b.disabled)return
  hide();audio.enable();act(b.dataset.do)
 })
 window.addEventListener('keydown',e=>{
  const k=e.key.toLowerCase()
  if(k==='escape'){
   e.preventDefault();cancel()
   if(u.page)act('close')
   else if(u.photo)act('photo')
   else{clearJobs(u);act('tool:hand')}
   return
  }
  if(u.page){
   if(k==='tab'){
    const a=Array.from(document.querySelectorAll('#panel button:not(:disabled),#panel input,#panel select'))
    if(e.shiftKey&&document.activeElement===a[0]){e.preventDefault();a.at(-1)?.focus()}
    else if(!e.shiftKey&&document.activeElement===a.at(-1)){e.preventDefault();a[0]?.focus()}
   }
   return
  }
  if(e.ctrlKey||e.metaKey){
   if(k==='z'){e.preventDefault();act('undo')}
   if(k==='s'){e.preventDefault();act('save')}
   return
  }
  if(e.altKey)return
  if(u.tool==='relocate'&&u.selection.length&&!u.photo){
   const step={arrowup:[0,-1],arrowdown:[0,1],arrowleft:[-1,0],arrowright:[1,0]}[k]
   if(step){
    e.preventDefault();hide()
    const a=u.ghost?.[0]||u.selection[0]
    preview(u.free?{x:a.x+step[0]*5,y:a.y+step[1]*5}:fromLocal(a,...step))
    return
   }
   if(k==='enter'&&u.ghost){
    e.preventDefault();act('place',positions(u.ghost));preview(null);return
   }
  }
  if(['arrowup','arrowdown','arrowleft','arrowright','w','a','s','d'].includes(k)){
   keys.add(k);e.preventDefault();hide();return
  }
  if(e.repeat)return
  const code=({' ':'pause',r:'rotate',g:'grid',f:'area',v:'tool:relocate',n:'tool:soil',k:'open:kitchen',e:'open:end',l:'open:storage',o:'open:tasks',t:'speed',i:'open:bag',m:'open:buy',b:'open:guide',h:'open:help',f2:'open:saves',c:'zoom:reset',p:'photo','+':'zoom:in','=':'zoom:in','-':'zoom:out'})[k]||(/^[1-8]$/.test(k)?'tool:'+TOOLS[Number(k)-1][0]:'')
  if(code&&(!u.photo||k==='p'||code.startsWith('zoom'))){
   e.preventDefault();hide();audio.enable();act(code)
  }
 })
 window.addEventListener('keyup',e=>keys.delete(e.key.toLowerCase()))
 window.addEventListener('blur',cancel)
 window.addEventListener('resize',()=>{cam.resize();cancel()})
 return cancel
}
