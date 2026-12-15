import {CROPS,DECOR} from './data.mjs'
import {newFarm,finishDay,perform,coop,buy,sell,transfer,undo,claim,seedGift,season,changeLength,relocate,cook,collectJar} from './sim.mjs'
import {plan} from './soil.mjs'
import {Saves,pack,unpack} from './saves.mjs'
import {Painter,loadArt} from './paint.mjs'
import {Sound} from './audio.mjs'
import {bindInput} from './input.mjs'
import {advance,clearJobs,enqueue} from './walk.mjs'
import {updateHud} from './hud.mjs'
import {htmlView} from './views.mjs'
import {clock} from './icons.mjs'

const $=id=>document.getElementById(id)
let timer
function msg(text){
 clearTimeout(timer)
 $('notice').textContent=text;$('notice').hidden=false
 timer=setTimeout(()=>{$('notice').hidden=true},2450)
}
function download(state){
 const link=document.createElement('a')
 link.href=URL.createObjectURL(new Blob([pack(state)],{type:'application/json'}))
 link.download='Bloom-Prosper-Tag-'+state.day+'.json'
 document.body.appendChild(link);link.click();link.remove()
 setTimeout(()=>URL.revokeObjectURL(link.href),3000)
}
async function boot(){
 for(const key of ['Nunito','Fraunces']){
  const font=new FontFace(key,'url('+ASSETS[key]+')',{weight:'700'})
  try{await font.load();document.fonts.add(font)}catch{console.warn('Lokale Ersatzschrift aktiv.')}
 }
 const art=await loadArt(ASSETS),canvas=$('farm')
 const painter=new Painter(canvas,art),cam=painter.cam,audio=new Sound()
 $('back').style.backgroundImage='url('+ASSETS.hof+')'
 const u={tool:'hand',work:0,jobs:[],seed:'radish',build:'flowers',diag:false,slot:1,paused:false,
  photo:false,page:'',stride:0,path:[],report:null,storageError:false,area:false,selection:[],layer:'water'}
 const keys=new Set()
 let db,s,protectedSlot=false,dirty=false,saveTimer,cancel=()=>{}
 try{
  db=new Saves(localStorage);u.slot=db.active()
  const file=db.read(u.slot)
  if(file?.broken){
   protectedSlot=true;u.storageError=true
   msg('Spielstand nicht lesbar. Wähle einen neuen Speicherplatz.')
  }else if(file){s=file.state;if(file.recovered)msg('Die letzte intakte Sicherung wurde geladen.')}
 }catch{u.storageError=true;msg('Automatisches Speichern nicht verfügbar. Bitte nutze den Export.')}
 s??=newFarm()
 function readSlots(){
  try{return [1,2,3].map(i=>db.read(i))}catch{return [null,null,null]}
 }
 function save(){
  clearTimeout(saveTimer)
  if(!db||protectedSlot)return false
  try{
   db.write(u.slot,s);dirty=false;u.storageError=false;return true
  }catch(err){
   console.warn('Speicherfehler',err)
   if(!u.storageError)msg('Speichern fehlgeschlagen. Bitte exportiere deinen Hof als JSON.')
   u.storageError=true;return false
  }
 }
 function schedule(){
  dirty=true;clearTimeout(saveTimer)
  saveTimer=setTimeout(save,400)
 }
 function hud(){updateHud(s,u)}
 function panel(keep=false){
  const focus=keep?document.activeElement?.dataset?.do:null
  const scroll=keep?$('panel').querySelector('.body')?.scrollTop||0:0
  $('panel').innerHTML=htmlView(s,u,['saves','confirm'].includes(u.page)?readSlots():[])
  const body=$('panel').querySelector('.body')
  if(body)body.scrollTop=scroll
  const buttons=$('panel').querySelectorAll('button:not(:disabled)')
  const next=focus&&Array.from(buttons).find(b=>b.dataset.do===focus)
  ;(next||buttons[0])?.focus({preventScroll:true})
 }
 function open(page){
  cancel()
  if(page==='saves'&&dirty)save()
  if(page!=='report')u.report=null
  $('tip').hidden=true;$('notice').hidden=true
  u.page=page;$('shade').hidden=false;$('hud').inert=true;canvas.inert=true
  panel()
 }
 function close(){
  u.page='';$('shade').hidden=true;$('hud').inert=false;canvas.inert=false
  $('panel').innerHTML='';$('tip').hidden=true
  canvas.focus({preventScroll:true})
 }
 function install(next,slot){
  clearJobs(u);cancel()
  s=next;u.slot=slot;protectedSlot=false;u.paused=false;u.photo=false
  u.tool='hand';u.diag=false;u.seed='radish';u.folded=false;u.free=false;u.pending=null
  u.bed=null;u.layer='water';u.area=false;u.selection=[]
  painter.dirty=true;painter.fx=[];cam.reset(s.player)
  close();hud()
  if(!save())msg('Hof nur vorübergehend aktiv. Bitte als JSON sichern.')
  else msg(s.name+' · Tag '+s.day)
 }
 function cue(name){if(s.options.sfx)audio.cue(name)}
 function result(r,point=null){
  if(!r.ok){msg(r.msg);return}
  painter.dirty=true
  if(point)painter.pop(point,r.msg,r.icon,r.tone)
  else msg(r.msg)
  cue(r.tone)
  schedule();hud()
  if(u.page)panel(true)
 }
 function completed(job,reachable){
  if(!reachable){msg('Der Weg ist versperrt. Versetze ein Hindernis.');return}
  if(job.tool==='walk'){schedule();return}
  if(job.tool==='visit'){schedule();open(job.tab);return}
  result(perform(s,job),job.point)
 }
 function endDay(){
  clearJobs(u);cancel();u.selection=[];u.area=false
  finishDay(s);u.report=null;u.paused=false;u.tool='hand'
  painter.dirty=true;painter.fx=[];u.folded=false
  dirty=true;save();hud();open('report');cue('day')
 }
 function act(action,points){
  const [cmd,a,b,c,d]=action.split(':')
  if(cmd==='open'){u.afterJobs=false;open(a);cue('open');return}
  if(cmd==='close'){close();return}
  if(cmd==='finish'){
   if(u.job||u.jobs.length){
    close();u.paused=false;u.afterJobs=true
    msg('Die Bäuerin beendet erst ihre Arbeit. Esc bricht den Abschluss ab.')
   }else endDay()
   return
  }
  if(cmd==='report'){u.report=Number(a);open('report');return}
  if(cmd==='save'){
   const ok=save()
   if(u.page)panel(true)
   msg(ok?'Gespeichert auf Platz '+u.slot:'Speichern nicht möglich. Sicherung als JSON exportieren.')
   return
  }
  if(cmd==='load'){
   const id=Number(a),target=readSlots()[id-1]
   if(!target?.state){msg('Dieser Hof ist nicht lesbar.');return}
   if(dirty&&!save()){msg('Bitte exportiere den aktiven Hof vor dem Wechsel.');return}
   install(target.state,id);return
  }
  if(cmd==='new'){u.pending={type:'new',slot:Number(a)};open('confirm');return}
  if(cmd==='commit'){
   const pending=u.pending
   if(!pending)return
   if(dirty&&!u.storageError&&!save()){msg('Hofwechsel abgebrochen. Bitte sichere zuerst deinen Hof.');return}
   const state=pending.type==='import'?pending.state:newFarm($('newname').value.trim()||'Sonnenhof',Date.now()>>>0)
   install(state,Number(a));return
  }
  if(cmd==='export'){download(s);return}
  if(cmd==='import'){$('import').click();return}
  if(cmd==='rename'){
   const name=$('farmname').value.trim()
   if(!name){msg('Gib einen Hofnamen ein.');return}
   s.name=name;result({ok:true,msg:'Hofname geändert'});return
  }
  if(cmd==='rest'){s.health=100;result({ok:true,msg:'Wieder ausgeruht.'});return}
  if(cmd==='plant'){
   if(!s.seeds[a])return open('buy')
   u.seed=a;act('tool:seed');u.folded=true;hud();return
  }
  if(cmd==='buy'){result(buy(s,a,Number(b)));return}
  if(cmd==='cook'){result(cook(s,a,Number(b)));return}
  if(cmd==='jar'){result(collectJar(s,Number(a)));return}
  if(cmd==='bed'){u.bed=Number(a);open('soil');return}
  if(cmd==='plan'){
   u.bed=Number(a)
   result(plan(s,u.bed,b))
   const body=$('panel').querySelector('.body')
   if(body)body.scrollTop=0
   return
  }
  if(cmd==='sow'){
   const t=s.tiles.find(t=>t.id===Number(a)&&t.kind==='bed')
   if(!t||t.crop||!t.plan||!s.seeds[t.plan])return msg('Prüfe Beet und Saatgut.')
   if(u.paused)return msg('Beende zuerst die Pause mit der Leertaste.')
   if(u.jobs.length>=80||[u.job,...u.jobs].some(j=>j?.id===t.id&&j.tool==='seed'))return msg('Prüfe die laufende Arbeitsfolge.')
   close()
   enqueue(u,{tool:'seed',id:t.id,choice:t.plan,point:{x:t.x,y:t.y,diag:t.diag}})
   return
  }
  if(cmd==='sell'){result(sell(s,a,Number(b),Number(c)));return}
  if(cmd==='move'){result(transfer(s,a,b,Number(c),Number(d)));return}
  if(cmd==='coop'){result(coop(s,a));return}
  if(cmd==='gift'){result(seedGift(s));return}
  if(cmd==='claim'){result(claim(s,/^\d+$/.test(a)?Number(a):a));return}
  if(cmd==='undo'){clearJobs(u);u.selection=[];cancel();result(undo(s));hud();return}
  if(cmd==='place'){
   if(u.job||u.jobs.length)return msg('Warte, bis die Bäuerin fertig ist.')
   const move=relocate(s,points)
   if(move.ok)u.selection=[]
   result(move);return
  }
  if(cmd==='tool'){
   if(a==='relocate'&&(u.job||u.jobs.length))return msg('Warte auf die Bäuerin oder brich die Arbeit mit Esc ab.')
   if(u.page)close()
   cancel()
   u.folded=u.tool===a&&!['relocate','soil'].includes(a)?!u.folded:false
   if(u.tool!==a)u.area=false
   u.tool=a;u.selection=[]
  }
  if(cmd==='layer'){
   u.layer=a
   msg({water:'Wasser in Prozent · Orange markiert durstige Pflanzen.',
    nutrients:'Niedrigster Wert aus Stickstoff, Phosphor und Kalium in Prozent.',
    plan:'Vorgemerkte Sorte · Tippe auf ein Beet zum Planen.'}[a])
  }
  if(cmd==='area'&&['hoe','build'].includes(u.tool)){u.area=!u.area;u.folded=false;cancel()}
  if(cmd==='seed'){if(!s.seeds[a])return open('buy');u.seed=a;u.folded=true;msg(CROPS[a].name+' · Klicke ins freie Beet.')}
  if(cmd==='build'){u.build=a;u.folded=true;msg(DECOR[a].name+' · '+DECOR[a].cost+' Münzen · Klicke auf die Wiese.')}
  if(cmd==='fold')u.folded=true
  if(cmd==='grid'&&['hoe','build','relocate'].includes(u.tool)){u.free=!u.free;cancel();msg(u.free?'Frei platzieren':'Am Raster ausrichten')}
  if(cmd==='rotate'&&['hoe','build'].includes(u.tool)){u.diag=!u.diag;cancel()}
  if(cmd==='zoom'){
   if(a==='reset')cam.reset(s.player)
   else cam.scale(a==='in'?1.2:1/1.2)
   return
  }
  if(cmd==='pause'){u.paused=!u.paused;msg(u.paused?'Pause · Leertaste zum Fortsetzen':'Weiter geht’s.')}
  if(cmd==='speed'){s.options.pace=s.options.pace===4?1:s.options.pace*2;schedule()}
  if(cmd==='capture'){
   try{
    canvas.toBlob(blob=>{
     if(!blob){msg('Foto konnte nicht erzeugt werden.');return}
     const link=document.createElement('a')
     link.href=URL.createObjectURL(blob)
     link.download='Hofbild-Tag-'+s.day+'.png'
     document.body.appendChild(link);link.click();link.remove()
     setTimeout(()=>URL.revokeObjectURL(link.href),4000)
    },'image/png')
   }catch{msg('Der Browser hat den Bildexport blockiert.')}
   return
  }
  if(cmd==='photo'){
   if(u.page)close()
   cancel();u.photo=!u.photo;painter.fx=[]
   $('notice').hidden=true
  }
  cue('tap');hud()
 }
 cancel=bindInput({u,cam,canvas,keys,act,msg,audio,hud,state:()=>s,onAnimal:p=>painter.onAnimal(p)})
 $('panel').addEventListener('change',e=>{
  const k=e.target.dataset.option
  if(!k)return
  if(k==='length')changeLength(s,Number(e.target.value))
  else s.options[k]=e.target.checked
  if(!s.options.weeds)for(const t of s.tiles)if(t.kind==='bed')t.weed=false
  if(!s.options.health)s.health=100
  if(!s.options.nutrients&&u.layer==='nutrients')u.layer='water'
  if(!s.options.reserve)for(const t of s.tiles)if(t.kind==='bed')t.soil.moisture=0
  painter.dirty=true;hud();schedule()
 })
 $('panel').addEventListener('input',e=>{
  if(e.target.id!=='search')return
  const filter=e.target.value.trim().toLowerCase()
  let found=0
  for(const item of document.querySelectorAll('#plantlist .line')){
   item.hidden=!item.textContent.toLowerCase().includes(filter)
   if(!item.hidden)found++
  }
  $('noresult').hidden=found>0
 })
 $('import').addEventListener('change',async e=>{
  const file=e.target.files[0];e.target.value=''
  if(!file)return
  try{
   if(file.size>2000000)throw Error()
   const imported=unpack(await file.text())
   u.pending={type:'import',state:imported.state}
   open('confirm')
  }catch{msg('Ungültiger Spielstand. Der aktuelle Hof bleibt erhalten.')}
 })
 function onHide(){cancel();if(dirty)save()}
 window.addEventListener('pagehide',onHide)
 document.addEventListener('visibilitychange',()=>{if(document.hidden)onHide()})
 let last=0,lastSave=0,lastClock=-1,wasWalking=false
 function frame(now){
  const dt=Math.max(0,Math.min(.066,(now-last)/1000))
  last=now
  const running=!u.paused&&!u.page&&!document.hidden
  if(running){
   const delta=dt*s.options.pace
   if(s.minutes<1439){s.minutes=Math.min(1439,s.minutes+delta*1.35);dirty=true}
   advance(s,u,delta,keys,completed)
   if(u.walking){cam.follow(s.player,dt);dirty=true}
   else if(wasWalking)schedule()
   wasWalking=u.walking
   if(lastClock!==Math.floor(s.minutes)){
    lastClock=Math.floor(s.minutes);$('clock').textContent=clock(s.minutes)
   }
   if((u.afterJobs||(s.options.auto&&s.minutes>=1439))&&!u.page&&!u.job&&!u.jobs.length)endDay()
   if(now-lastSave>20000){if(dirty)save();lastSave=now}
   audio.music(s.options.music,season(s))
  }
  if(!u.page||painter.dirty||u.force){
   painter.render(s,u,running?dt:0);u.force=false
  }
  requestAnimationFrame(frame)
 }
 window.addEventListener('resize',()=>{u.force=true})
 hud();cam.reset(s.player);painter.render(s,u,0)
 $('loading').hidden=true
 if(!u.storageError)save()
 requestAnimationFrame(frame)
}
boot().catch(err=>{
 console.error(err)
 $('loading').querySelector('p').textContent='Der Hof konnte nicht geladen werden. Öffne die vollständige HTML-Datei in einem aktuellen Browser.'
})
