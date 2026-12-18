import {CROPS,DECOR} from './data.mjs'  // ↳ Bindet {CROPS,DECOR} from './data.mjs' ein.
import {newFarm,finishDay,perform,coop,buy,sell,transfer,undo,claim,seedGift,season,changeLength,relocate,cook,collectJar} from './sim.mjs'  // ↳ Bindet {newFarm,finishDay,perform,coop,buy,sell,transfe… ein.
import {plan} from './soil.mjs'  // ↳ Bindet {plan} from './soil.mjs' ein.
import {Saves,pack,unpack} from './saves.mjs'  // ↳ Bindet {Saves,pack,unpack} from './saves.mjs' ein.
import {Painter,loadArt} from './paint.mjs'  // ↳ Bindet {Painter,loadArt} from './paint.mjs' ein.
import {Sound} from './audio.mjs'  // ↳ Bindet {Sound} from './audio.mjs' ein.
import {bindInput} from './input.mjs'  // ↳ Bindet {bindInput} from './input.mjs' ein.
import {advance,clearJobs,enqueue} from './walk.mjs'  // ↳ Bindet {advance,clearJobs,enqueue} from './walk.mjs' ein.
import {updateHud} from './hud.mjs'  // ↳ Bindet {updateHud} from './hud.mjs' ein.
import {htmlView} from './views.mjs'  // ↳ Bindet {htmlView} from './views.mjs' ein.
import {clock} from './icons.mjs'  // ↳ Bindet {clock} from './icons.mjs' ein.

const $=id=>document.getElementById(id)  // ↳ Setzt $ auf id=>document.getElementById(id)
let timer  // ↳ Ergänzt den aktuellen Ausdruck um let timer
function msg(text){  // ↳ Definiert die Funktion msg
 clearTimeout(timer)  // ↳ Ruft clearTimeout auf.
 $('notice').textContent=text;$('notice').hidden=false  // ↳ Ruft $ auf.
 timer=setTimeout(()=>{$('notice').hidden=true},2450)  // ↳ Setzt timer auf setTimeout(()=>{$('notice').hidden…
}  // ↳ Ende von msg
function download(state){  // ↳ Definiert die Funktion download
 const link=document.createElement('a')  // ↳ Setzt link auf document.createElement('a')
 link.href=URL.createObjectURL(new Blob([pack(state)],{type:'application/json'}))  // ↳ Setzt link.href auf URL.createObjectURL(new…
 link.download='Bloom-Prosper-Tag-'+state.day+'.json'  // ↳ Setzt link.download auf 'Bloom-Prosper-Tag-'+state.day+'.j…
 document.body.appendChild(link);link.click();link.remove()  // ↳ Ruft document.body.appendChild auf.
 setTimeout(()=>URL.revokeObjectURL(link.href),3000)  // ↳ Ruft setTimeout auf.
}  // ↳ Ende von download
async function boot(){  // ↳ Definiert die Funktion boot
 for(const key of ['Nunito','Fraunces']){  // ↳ Steuert die Schleife mit const key of ['Nunito','Fraunces'])
  const font=new FontFace(key,'url('+ASSETS[key]+')',{weight:'700'})  // ↳ Setzt font auf new…
  try{await font.load();document.fonts.add(font)}catch{console.warn('Lokale Ersatzschrift aktiv.')}  // ↳ Beginnt einen Abschnitt mit Fehlerbehandlung.
 }  // ↳ Ende von boot
 const art=await loadArt(ASSETS),canvas=$('farm')  // ↳ Setzt art auf await…
 const painter=new Painter(canvas,art),cam=painter.cam,audio=new Sound()  // ↳ Setzt painter auf new…
 $('back').style.backgroundImage='url('+ASSETS.hof+')'  // ↳ Ruft $ auf.
 const u={tool:'hand',work:0,jobs:[],seed:'radish',build:'flowers',diag:false,slot:1,paused:false,  // ↳ Setzt u auf {tool:'hand',work:0,jobs:[],seed:'…
  photo:false,page:'',stride:0,path:[],report:null,storageError:false,area:false,selection:[],layer:'water'}  // ↳ Legt den Eintrag photo fest.
 const keys=new Set()  // ↳ Setzt keys auf new Set()
 let db,s,protectedSlot=false,dirty=false,saveTimer,cancel=()=>{}  // ↳ Ergänzt boot um let…
 try{  // ↳ Beginnt einen Abschnitt mit Fehlerbehandlung.
  db=new Saves(localStorage);u.slot=db.active()  // ↳ Setzt db auf new…
  const file=db.read(u.slot)  // ↳ Setzt file auf db.read(u.slot)
  if(file?.broken){  // ↳ Prüft die Bedingung (file?.broken)
   protectedSlot=true;u.storageError=true  // ↳ Setzt protectedSlot auf true;u.storageError=true
   msg('Spielstand nicht lesbar. Wähle einen neuen Speicherplatz.')  // ↳ Ruft msg auf.
  }else if(file){s=file.state;if(file.recovered)msg('Die letzte intakte Sicherung wurde geladen.')}  // ↳ Wechselt zum Alternativzweig.
 }catch{u.storageError=true;msg('Automatisches Speichern nicht verfügbar. Bitte nutze den Export.')}  // ↳ Ergänzt boot um }catch{u.storageError=true;msg('Auto…
 s??=newFarm()  // ↳ Ergänzt boot um s??=newFarm()
 function readSlots(){  // ↳ Definiert die Funktion readSlots
  try{return [1,2,3].map(i=>db.read(i))}catch{return [null,null,null]}  // ↳ Beginnt einen Abschnitt mit Fehlerbehandlung.
 }  // ↳ Ende von readSlots
 function save(){  // ↳ Definiert die Funktion save
  clearTimeout(saveTimer)  // ↳ Ruft clearTimeout auf.
  if(!db||protectedSlot)return false  // ↳ Prüft die Bedingung (!db||protectedSlot)return false
  try{  // ↳ Beginnt einen Abschnitt mit Fehlerbehandlung.
   db.write(u.slot,s);dirty=false;u.storageError=false;return true  // ↳ Ruft db.write auf.
  }catch(err){  // ↳ Ergänzt save um }catch(err){
   console.warn('Speicherfehler',err)  // ↳ Ruft console.warn auf.
   if(!u.storageError)msg('Speichern fehlgeschlagen. Bitte exportiere deinen Hof als JSON.')  // ↳ Prüft die Bedingung (!u.storageError)msg('Speichern fehlgeschlagen.…
   u.storageError=true;return false  // ↳ Setzt u.storageError auf true;return false
  }  // ↳ Ende von save
 }  // ↳ Ende von save
 function schedule(){  // ↳ Definiert die Funktion schedule
  dirty=true;clearTimeout(saveTimer)  // ↳ Setzt dirty auf true;clearTimeout(saveTimer)
  saveTimer=setTimeout(save,400)  // ↳ Setzt saveTimer auf setTimeout(save,400)
 }  // ↳ Ende von schedule
 function hud(){updateHud(s,u)}  // ↳ Definiert die Funktion hud
 function panel(keep=false){  // ↳ Definiert die Funktion panel
  const focus=keep?document.activeElement?.dataset?.do:null  // ↳ Setzt focus auf keep?document.activeElement?.datas…
  const scroll=keep?$('panel').querySelector('.body')?.scrollTop||0:0  // ↳ Setzt scroll auf keep?$('panel').querySelector('.bo…
  $('panel').innerHTML=htmlView(s,u,['saves','confirm'].includes(u.page)?readSlots():[])  // ↳ Ruft $ auf.
  const body=$('panel').querySelector('.body')  // ↳ Setzt body auf $('panel').querySelector('.body')
  if(body)body.scrollTop=scroll  // ↳ Prüft die Bedingung (body)body.scrollTop=scroll
  const buttons=$('panel').querySelectorAll('button:not(:disabled)')  // ↳ Setzt buttons auf $('panel').querySelectorAll('butto…
  const next=focus&&Array.from(buttons).find(b=>b.dataset.do===focus)  // ↳ Setzt next auf focus&&Array.from(buttons).find(b=…
  ;(next||buttons[0])?.focus({preventScroll:true})  // ↳ Ergänzt panel um ;(next||buttons[0])?.focus({preventS…
 }  // ↳ Ende von panel
 function open(page){  // ↳ Definiert die Funktion open
  cancel()  // ↳ Ruft cancel auf.
  if(page==='saves'&&dirty)save()  // ↳ Prüft die Bedingung (page==='saves'&&dirty)save()
  if(page!=='report')u.report=null  // ↳ Prüft die Bedingung (page!=='report')u.report=null
  $('tip').hidden=true;$('notice').hidden=true  // ↳ Ruft $ auf.
  u.page=page;$('shade').hidden=false;$('hud').inert=true;canvas.inert=true  // ↳ Setzt u.page auf page;$('shade').hidden=false;$('hu…
  panel()  // ↳ Ruft panel auf.
 }  // ↳ Ende von open
 function close(){  // ↳ Definiert die Funktion close
  u.page='';$('shade').hidden=true;$('hud').inert=false;canvas.inert=false  // ↳ Setzt u.page auf '';$('shade').hidden=true;$('hud')…
  $('panel').innerHTML='';$('tip').hidden=true  // ↳ Ruft $ auf.
  canvas.focus({preventScroll:true})  // ↳ Ruft canvas.focus auf.
 }  // ↳ Ende von close
 function install(next,slot){  // ↳ Definiert die Funktion install
  clearJobs(u);cancel()  // ↳ Ruft clearJobs auf.
  s=next;u.slot=slot;protectedSlot=false;u.paused=false;u.photo=false  // ↳ Setzt s auf next;u.slot=slot;protectedSlot=fal…
  u.tool='hand';u.diag=false;u.seed='radish';u.folded=false;u.free=false;u.pending=null  // ↳ Setzt u.tool auf 'hand';u.diag=false;u.seed='radish…
  u.bed=null;u.layer='water';u.area=false;u.selection=[]  // ↳ Setzt u.bed auf null;u.layer='water';u.area=false;…
  painter.dirty=true;painter.fx=[];cam.reset(s.player)  // ↳ Setzt painter.dirty auf true;painter.fx=[];cam.reset(s.pla…
  close();hud()  // ↳ Ruft close auf.
  if(!save())msg('Hof nur vorübergehend aktiv. Bitte als JSON sichern.')  // ↳ Prüft die Bedingung (!save())msg('Hof nur vorübergehend aktiv.…
  else msg(s.name+' · Tag '+s.day)  // ↳ Verarbeitet den übrigen Fall.
 }  // ↳ Ende von install
 function cue(name){if(s.options.sfx)audio.cue(name)}  // ↳ Definiert die Funktion cue
 function result(r,point=null){  // ↳ Definiert die Funktion result
  if(!r.ok){msg(r.msg);return}  // ↳ Prüft die Bedingung (!r.ok){msg(r.msg);return}
  painter.dirty=true  // ↳ Setzt painter.dirty auf true
  if(point)painter.pop(point,r.msg,r.icon,r.tone)  // ↳ Prüft die Bedingung (point)painter.pop(point,r.msg,r.icon,r.tone)
  else msg(r.msg)  // ↳ Verarbeitet den übrigen Fall.
  cue(r.tone)  // ↳ Ruft cue auf.
  schedule();hud()  // ↳ Ruft schedule auf.
  if(u.page)panel(true)  // ↳ Prüft die Bedingung (u.page)panel(true)
 }  // ↳ Ende von result
 function completed(job,reachable){  // ↳ Definiert die Funktion completed
  if(!reachable){msg('Der Weg ist versperrt. Versetze ein Hindernis.');return}  // ↳ Prüft die Bedingung (!reachable){msg('Der Weg ist versperrt.…
  if(job.tool==='walk'){schedule();return}  // ↳ Prüft die Bedingung (job.tool==='walk'){schedule();return}
  if(job.tool==='visit'){schedule();open(job.tab);return}  // ↳ Prüft die Bedingung (job.tool==='visit'){schedule();open(job.tab);re…
  result(perform(s,job),job.point)  // ↳ Ruft result auf.
 }  // ↳ Ende von completed
 function endDay(){  // ↳ Definiert die Funktion endDay
  clearJobs(u);cancel();u.selection=[];u.area=false  // ↳ Ruft clearJobs auf.
  finishDay(s);u.report=null;u.paused=false;u.tool='hand'  // ↳ Ruft finishDay auf.
  painter.dirty=true;painter.fx=[];u.folded=false  // ↳ Setzt painter.dirty auf true;painter.fx=[];u.folded=false
  dirty=true;save();hud();open('report');cue('day')  // ↳ Setzt dirty auf true;save();hud();open('report');c…
 }  // ↳ Ende von endDay
 function act(action,points){  // ↳ Definiert die Funktion act
  const [cmd,a,b,c,d]=action.split(':')  // ↳ Ergänzt act um const…
  if(cmd==='open'){u.afterJobs=false;open(a);cue('open');return}  // ↳ Prüft die Bedingung (cmd==='open'){u.afterJobs=false;open(a);cue('op…
  if(cmd==='close'){close();return}  // ↳ Prüft die Bedingung (cmd==='close'){close();return}
  if(cmd==='finish'){  // ↳ Prüft die Bedingung (cmd==='finish')
   if(u.job||u.jobs.length){  // ↳ Prüft die Bedingung (u.job||u.jobs.length)
    close();u.paused=false;u.afterJobs=true  // ↳ Ruft close auf.
    msg('Die Bäuerin beendet erst ihre Arbeit. Esc bricht den Abschluss ab.')  // ↳ Ruft msg auf.
   }else endDay()  // ↳ Wechselt zum Alternativzweig.
   return  // ↳ Beendet den Aufruf.
  }  // ↳ Ende von act
  if(cmd==='report'){u.report=Number(a);open('report');return}  // ↳ Prüft die Bedingung (cmd==='report'){u.report=Number(a);open('report…
  if(cmd==='save'){  // ↳ Prüft die Bedingung (cmd==='save')
   const ok=save()  // ↳ Setzt ok auf save()
   if(u.page)panel(true)  // ↳ Prüft die Bedingung (u.page)panel(true)
   msg(ok?'Gespeichert auf Platz '+u.slot:'Speichern nicht möglich. Sicherung als JSON exportieren.')  // ↳ Ruft msg auf.
   return  // ↳ Beendet den Aufruf.
  }  // ↳ Ende von act
  if(cmd==='load'){  // ↳ Prüft die Bedingung (cmd==='load')
   const id=Number(a),target=readSlots()[id-1]  // ↳ Setzt id auf Number(a),target=readSlots()[id-1]
   if(!target?.state){msg('Dieser Hof ist nicht lesbar.');return}  // ↳ Prüft die Bedingung (!target?.state){msg('Dieser Hof ist nicht…
   if(dirty&&!save()){msg('Bitte exportiere den aktiven Hof vor dem Wechsel.');return}  // ↳ Prüft die Bedingung (dirty&&!save()){msg('Bitte exportiere den…
   install(target.state,id);return  // ↳ Ruft install auf.
  }  // ↳ Ende von act
  if(cmd==='new'){u.pending={type:'new',slot:Number(a)};open('confirm');return}  // ↳ Prüft die Bedingung (cmd==='new'){u.pending={type:'new',slot:Number(…
  if(cmd==='commit'){  // ↳ Prüft die Bedingung (cmd==='commit')
   const pending=u.pending  // ↳ Setzt pending auf u.pending
   if(!pending)return  // ↳ Prüft die Bedingung (!pending)return
   if(dirty&&!u.storageError&&!save()){msg('Hofwechsel abgebrochen. Bitte sichere zuerst deinen Hof.');return}  // ↳ Prüft die Bedingung (dirty&&!u.storageError&&!save()){msg('Hofwechse…
   const state=pending.type==='import'?pending.state:newFarm($('newname').value.trim()||'Sonnenhof',Date.now()>>>0)  // ↳ Setzt state auf pending.type==='import'?pending.st…
   install(state,Number(a));return  // ↳ Ruft install auf.
  }  // ↳ Ende von act
  if(cmd==='export'){download(s);return}  // ↳ Prüft die Bedingung (cmd==='export'){download(s);return}
  if(cmd==='import'){$('import').click();return}  // ↳ Prüft die Bedingung (cmd==='import'){$('import').click();return}
  if(cmd==='rename'){  // ↳ Prüft die Bedingung (cmd==='rename')
   const name=$('farmname').value.trim()  // ↳ Setzt name auf $('farmname').value.trim()
   if(!name){msg('Gib einen Hofnamen ein.');return}  // ↳ Prüft die Bedingung (!name){msg('Gib einen Hofnamen ein.');return}
   s.name=name;result({ok:true,msg:'Hofname geändert'});return  // ↳ Setzt s.name auf name;result({ok:true,msg:'Hofname…
  }  // ↳ Ende von act
  if(cmd==='rest'){s.health=100;result({ok:true,msg:'Wieder ausgeruht.'});return}  // ↳ Prüft die Bedingung (cmd==='rest'){s.health=100;result({ok:true,msg:…
  if(cmd==='plant'){  // ↳ Prüft die Bedingung (cmd==='plant')
   if(!s.seeds[a])return open('buy')  // ↳ Prüft die Bedingung (!s.seeds[a])return open('buy')
   u.seed=a;act('tool:seed');u.folded=true;hud();return  // ↳ Setzt u.seed auf a;act('tool:seed');u.folded=true;h…
  }  // ↳ Ende von act
  if(cmd==='buy'){result(buy(s,a,Number(b)));return}  // ↳ Prüft die Bedingung (cmd==='buy'){result(buy(s,a,Number(b)));return}
  if(cmd==='cook'){result(cook(s,a,Number(b)));return}  // ↳ Prüft die Bedingung (cmd==='cook'){result(cook(s,a,Number(b)));retur…
  if(cmd==='jar'){result(collectJar(s,Number(a)));return}  // ↳ Prüft die Bedingung (cmd==='jar'){result(collectJar(s,Number(a)));re…
  if(cmd==='bed'){u.bed=Number(a);open('soil');return}  // ↳ Prüft die Bedingung (cmd==='bed'){u.bed=Number(a);open('soil');retur…
  if(cmd==='plan'){  // ↳ Prüft die Bedingung (cmd==='plan')
   u.bed=Number(a)  // ↳ Setzt u.bed auf Number(a)
   result(plan(s,u.bed,b))  // ↳ Ruft result auf.
   const body=$('panel').querySelector('.body')  // ↳ Setzt body auf $('panel').querySelector('.body')
   if(body)body.scrollTop=0  // ↳ Prüft die Bedingung (body)body.scrollTop=0
   return  // ↳ Beendet den Aufruf.
  }  // ↳ Ende von act
  if(cmd==='sow'){  // ↳ Prüft die Bedingung (cmd==='sow')
   const t=s.tiles.find(t=>t.id===Number(a)&&t.kind==='bed')  // ↳ Setzt t auf s.tiles.find(t=>t.id===Number(a)&&…
   if(!t||t.crop||!t.plan||!s.seeds[t.plan])return msg('Prüfe Beet und Saatgut.')  // ↳ Prüft die Bedingung (!t||t.crop||!t.plan||!s.seeds[t.plan])return…
   if(u.paused)return msg('Beende zuerst die Pause mit der Leertaste.')  // ↳ Prüft die Bedingung (u.paused)return msg('Beende zuerst die Pause…
   if(u.jobs.length>=80||[u.job,...u.jobs].some(j=>j?.id===t.id&&j.tool==='seed'))return msg('Prüfe die laufende Arbeitsfolge.')  // ↳ Prüft die Bedingung (u.jobs.length>=80||[u.job,...u.jobs].some(j=>j?…
   close()  // ↳ Ruft close auf.
   enqueue(u,{tool:'seed',id:t.id,choice:t.plan,point:{x:t.x,y:t.y,diag:t.diag}})  // ↳ Ruft enqueue auf.
   return  // ↳ Beendet den Aufruf.
  }  // ↳ Ende von act
  if(cmd==='sell'){result(sell(s,a,Number(b),Number(c)));return}  // ↳ Prüft die Bedingung (cmd==='sell'){result(sell(s,a,Number(b),Number(…
  if(cmd==='move'){result(transfer(s,a,b,Number(c),Number(d)));return}  // ↳ Prüft die Bedingung (cmd==='move'){result(transfer(s,a,b,Number(c),N…
  if(cmd==='coop'){result(coop(s,a));return}  // ↳ Prüft die Bedingung (cmd==='coop'){result(coop(s,a));return}
  if(cmd==='gift'){result(seedGift(s));return}  // ↳ Prüft die Bedingung (cmd==='gift'){result(seedGift(s));return}
  if(cmd==='claim'){result(claim(s,/^\d+$/.test(a)?Number(a):a));return}  // ↳ Prüft die Bedingung (cmd==='claim'){result(claim(s,/^\d+$/.test(a)?N…
  if(cmd==='undo'){clearJobs(u);u.selection=[];cancel();result(undo(s));hud();return}  // ↳ Prüft die Bedingung (cmd==='undo'){clearJobs(u);u.selection=[];cance…
  if(cmd==='place'){  // ↳ Prüft die Bedingung (cmd==='place')
   if(u.job||u.jobs.length)return msg('Warte, bis die Bäuerin fertig ist.')  // ↳ Prüft die Bedingung (u.job||u.jobs.length)return msg('Warte, bis…
   const move=relocate(s,points)  // ↳ Setzt move auf relocate(s,points)
   if(move.ok)u.selection=[]  // ↳ Prüft die Bedingung (move.ok)u.selection=[]
   result(move);return  // ↳ Ruft result auf.
  }  // ↳ Ende von act
  if(cmd==='tool'){  // ↳ Prüft die Bedingung (cmd==='tool')
   if(a==='relocate'&&(u.job||u.jobs.length))return msg('Warte auf die Bäuerin oder brich die Arbeit mit Esc ab.')  // ↳ Prüft die Bedingung (a==='relocate'&&(u.job||u.jobs.length))return…
   if(u.page)close()  // ↳ Prüft die Bedingung (u.page)close()
   cancel()  // ↳ Ruft cancel auf.
   u.folded=u.tool===a&&!['relocate','soil'].includes(a)?!u.folded:false  // ↳ Setzt u.folded auf u.tool===a&&!['relocate','soil'].i…
   if(u.tool!==a)u.area=false  // ↳ Prüft die Bedingung (u.tool!==a)u.area=false
   u.tool=a;u.selection=[]  // ↳ Setzt u.tool auf a;u.selection=[]
  }  // ↳ Ende von act
  if(cmd==='layer'){  // ↳ Prüft die Bedingung (cmd==='layer')
   u.layer=a  // ↳ Setzt u.layer auf a
   msg({water:'Wasser in Prozent · Orange markiert durstige Pflanzen.',  // ↳ Ruft msg auf.
    nutrients:'Niedrigster Wert aus Stickstoff, Phosphor und Kalium in Prozent.',  // ↳ Legt den Eintrag nutrients fest.
    plan:'Vorgemerkte Sorte · Tippe auf ein Beet zum Planen.'}[a])  // ↳ Legt den Eintrag plan fest.
  }  // ↳ Ende von act
  if(cmd==='area'&&['hoe','build'].includes(u.tool)){u.area=!u.area;u.folded=false;cancel()}  // ↳ Prüft die Bedingung (cmd==='area'&&['hoe','build'].includes(u.tool))…
  if(cmd==='seed'){if(!s.seeds[a])return open('buy');u.seed=a;u.folded=true;msg(CROPS[a].name+' · Klicke ins freie Beet.')}  // ↳ Prüft die Bedingung (cmd==='seed'){if(!s.seeds[a])return…
  if(cmd==='build'){u.build=a;u.folded=true;msg(DECOR[a].name+' · '+DECOR[a].cost+' Münzen · Klicke auf die Wiese.')}  // ↳ Prüft die Bedingung (cmd==='build'){u.build=a;u.folded=true;msg(DECO…
  if(cmd==='fold')u.folded=true  // ↳ Prüft die Bedingung (cmd==='fold')u.folded=true
  if(cmd==='grid'&&['hoe','build','relocate'].includes(u.tool)){u.free=!u.free;cancel();msg(u.free?'Frei platzieren':'Am Raster ausrichten')}  // ↳ Prüft die Bedingung (cmd==='grid'&&['hoe','build','relocate'].includ…
  if(cmd==='rotate'&&['hoe','build'].includes(u.tool)){u.diag=!u.diag;cancel()}  // ↳ Prüft die Bedingung (cmd==='rotate'&&['hoe','build'].includes(u.tool…
  if(cmd==='zoom'){  // ↳ Prüft die Bedingung (cmd==='zoom')
   if(a==='reset')cam.reset(s.player)  // ↳ Prüft die Bedingung (a==='reset')cam.reset(s.player)
   else cam.scale(a==='in'?1.2:1/1.2)  // ↳ Verarbeitet den übrigen Fall.
   return  // ↳ Beendet den Aufruf.
  }  // ↳ Ende von act
  if(cmd==='pause'){u.paused=!u.paused;msg(u.paused?'Pause · Leertaste zum Fortsetzen':'Weiter geht’s.')}  // ↳ Prüft die Bedingung (cmd==='pause'){u.paused=!u.paused;msg(u.paused?…
  if(cmd==='speed'){s.options.pace=s.options.pace===4?1:s.options.pace*2;schedule()}  // ↳ Prüft die Bedingung (cmd==='speed'){s.options.pace=s.options.pace===…
  if(cmd==='capture'){  // ↳ Prüft die Bedingung (cmd==='capture')
   try{  // ↳ Beginnt einen Abschnitt mit Fehlerbehandlung.
    canvas.toBlob(blob=>{  // ↳ Ruft canvas.toBlob auf.
     if(!blob){msg('Foto konnte nicht erzeugt werden.');return}  // ↳ Prüft die Bedingung (!blob){msg('Foto konnte nicht erzeugt…
     const link=document.createElement('a')  // ↳ Setzt link auf document.createElement('a')
     link.href=URL.createObjectURL(blob)  // ↳ Setzt link.href auf URL.createObjectURL(blob)
     link.download='Hofbild-Tag-'+s.day+'.png'  // ↳ Setzt link.download auf 'Hofbild-Tag-'+s.day+'.png'
     document.body.appendChild(link);link.click();link.remove()  // ↳ Ruft document.body.appendChild auf.
     setTimeout(()=>URL.revokeObjectURL(link.href),4000)  // ↳ Ruft setTimeout auf.
    },'image/png')  // ↳ Ergänzt act um },'image/png')
   }catch{msg('Der Browser hat den Bildexport blockiert.')}  // ↳ Ergänzt act um }catch{msg('Der Browser hat den…
   return  // ↳ Beendet den Aufruf.
  }  // ↳ Ende von act
  if(cmd==='photo'){  // ↳ Prüft die Bedingung (cmd==='photo')
   if(u.page)close()  // ↳ Prüft die Bedingung (u.page)close()
   cancel();u.photo=!u.photo;painter.fx=[]  // ↳ Ruft cancel auf.
   $('notice').hidden=true  // ↳ Ruft $ auf.
  }  // ↳ Ende von act
  cue('tap');hud()  // ↳ Ruft cue auf.
 }  // ↳ Ende von act
 cancel=bindInput({u,cam,canvas,keys,act,msg,audio,hud,state:()=>s,onAnimal:p=>painter.onAnimal(p)})  // ↳ Setzt cancel auf bindInput({u,cam,canvas,keys,act,m…
 $('panel').addEventListener('change',e=>{  // ↳ Ruft $ auf.
  const k=e.target.dataset.option  // ↳ Setzt k auf e.target.dataset.option
  if(!k)return  // ↳ Prüft die Bedingung (!k)return
  if(k==='length')changeLength(s,Number(e.target.value))  // ↳ Prüft die Bedingung (k==='length')changeLength(s,Number(e.target.val…
  else s.options[k]=e.target.checked  // ↳ Verarbeitet den übrigen Fall.
  if(!s.options.weeds)for(const t of s.tiles)if(t.kind==='bed')t.weed=false  // ↳ Prüft die Bedingung (!s.options.weeds)for(const t of…
  if(!s.options.health)s.health=100  // ↳ Prüft die Bedingung (!s.options.health)s.health=100
  if(!s.options.nutrients&&u.layer==='nutrients')u.layer='water'  // ↳ Prüft die Bedingung (!s.options.nutrients&&u.layer==='nutrients')u.l…
  if(!s.options.reserve)for(const t of s.tiles)if(t.kind==='bed')t.soil.moisture=0  // ↳ Prüft die Bedingung (!s.options.reserve)for(const t of…
  painter.dirty=true;hud();schedule()  // ↳ Setzt painter.dirty auf true;hud();schedule()
 })  // ↳ Ende von act
 $('panel').addEventListener('input',e=>{  // ↳ Ruft $ auf.
  if(e.target.id!=='search')return  // ↳ Prüft die Bedingung (e.target.id!=='search')return
  const filter=e.target.value.trim().toLowerCase()  // ↳ Setzt filter auf e.target.value.trim().toLowerCase(…
  let found=0  // ↳ Setzt found auf 0
  for(const item of document.querySelectorAll('#plantlist .line')){  // ↳ Steuert die Schleife mit const item of…
   item.hidden=!item.textContent.toLowerCase().includes(filter)  // ↳ Setzt item.hidden auf !item.textContent.toLowerCase().in…
   if(!item.hidden)found++  // ↳ Prüft die Bedingung (!item.hidden)found++
  }  // ↳ Ende von act
  $('noresult').hidden=found>0  // ↳ Ruft $ auf.
 })  // ↳ Ende von act
 $('import').addEventListener('change',async e=>{  // ↳ Ruft $ auf.
  const file=e.target.files[0];e.target.value=''  // ↳ Setzt file auf e.target.files[0];e.target.value='…
  if(!file)return  // ↳ Prüft die Bedingung (!file)return
  try{  // ↳ Beginnt einen Abschnitt mit Fehlerbehandlung.
   if(file.size>2000000)throw Error()  // ↳ Prüft die Bedingung (file.size>2000000)throw Error()
   const imported=unpack(await file.text())  // ↳ Setzt imported auf unpack(await file.text())
   u.pending={type:'import',state:imported.state}  // ↳ Setzt u.pending auf {type:'import',state:imported.stat…
   open('confirm')  // ↳ Ruft open auf.
  }catch{msg('Ungültiger Spielstand. Der aktuelle Hof bleibt erhalten.')}  // ↳ Ergänzt act um }catch{msg('Ungültiger Spielstand.…
 })  // ↳ Ende von act
 function onHide(){cancel();if(dirty)save()}  // ↳ Definiert die Funktion onHide
 window.addEventListener('pagehide',onHide)  // ↳ Ruft window.addEventListener auf.
 document.addEventListener('visibilitychange',()=>{if(document.hidden)onHide()})  // ↳ Ruft document.addEventListener auf.
 let last=0,lastSave=0,lastClock=-1,wasWalking=false  // ↳ Setzt last auf 0,lastSave=0,lastClock=-1,wasWalki…
 function frame(now){  // ↳ Definiert die Funktion frame
  const dt=Math.max(0,Math.min(.066,(now-last)/1000))  // ↳ Setzt dt auf Math.max(0,Math.min(.066,(now-last…
  last=now  // ↳ Setzt last auf now
  const running=!u.paused&&!u.page&&!document.hidden  // ↳ Setzt running auf !u.paused&&!u.page&&!document.hidd…
  if(running){  // ↳ Prüft die Bedingung (running)
   const delta=dt*s.options.pace  // ↳ Setzt delta auf dt*s.options.pace
   if(s.minutes<1439){s.minutes=Math.min(1439,s.minutes+delta*1.35);dirty=true}  // ↳ Prüft die Bedingung (s.minutes<1439){s.minutes=Math.min(1439,s.minut…
   advance(s,u,delta,keys,completed)  // ↳ Ruft advance auf.
   if(u.walking){cam.follow(s.player,dt);dirty=true}  // ↳ Prüft die Bedingung (u.walking){cam.follow(s.player,dt);dirty=true}
   else if(wasWalking)schedule()  // ↳ Prüft die Bedingung (wasWalking)schedule()
   wasWalking=u.walking  // ↳ Setzt wasWalking auf u.walking
   if(lastClock!==Math.floor(s.minutes)){  // ↳ Prüft die Bedingung (lastClock!==Math.floor(s.minutes))
    lastClock=Math.floor(s.minutes);$('clock').textContent=clock(s.minutes)  // ↳ Setzt lastClock auf Math.floor(s.minutes);$('clock').t…
   }  // ↳ Ende von frame
   if((u.afterJobs||(s.options.auto&&s.minutes>=1439))&&!u.page&&!u.job&&!u.jobs.length)endDay()  // ↳ Prüft die Bedingung ((u.afterJobs||(s.options.auto&&s.minutes>=1439)…
   if(now-lastSave>20000){if(dirty)save();lastSave=now}  // ↳ Prüft die Bedingung (now-lastSave>20000){if(dirty)save();lastSave=no…
   audio.music(s.options.music,season(s))  // ↳ Ruft audio.music auf.
  }  // ↳ Ende von frame
  if(!u.page||painter.dirty||u.force){  // ↳ Prüft die Bedingung (!u.page||painter.dirty||u.force)
   painter.render(s,u,running?dt:0);u.force=false  // ↳ Ruft painter.render auf.
  }  // ↳ Ende von frame
  requestAnimationFrame(frame)  // ↳ Ruft requestAnimationFrame auf.
 }  // ↳ Ende von frame
 window.addEventListener('resize',()=>{u.force=true})  // ↳ Ruft window.addEventListener auf.
 hud();cam.reset(s.player);painter.render(s,u,0)  // ↳ Ruft hud auf.
 $('loading').hidden=true  // ↳ Ruft $ auf.
 if(!u.storageError)save()  // ↳ Prüft die Bedingung (!u.storageError)save()
 requestAnimationFrame(frame)  // ↳ Ruft requestAnimationFrame auf.
}  // ↳ Ende von frame
boot().catch(err=>{  // ↳ Ruft boot auf.
 console.error(err)  // ↳ Ruft console.error auf.
 $('loading').querySelector('p').textContent='Der Hof konnte nicht geladen werden. Öffne die vollständige HTML-Datei in einem aktuellen Browser.'  // ↳ Ruft $ auf.
})  // ↳ Ende von frame
