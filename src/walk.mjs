import {canWalk,route,distance} from './world.mjs'  // ↳ Bindet {canWalk,route,distance} from './world.mjs' ein.
import {obstacles} from './sim.mjs'  // ↳ Bindet {obstacles} from './sim.mjs' ein.

const length=(x,y)=>Math.hypot(x,y)  // ↳ Setzt length auf (x,y)=>Math.hypot(x,y)
export function face(p,x,y){  // ↳ Definiert die Funktion face
 if(length(x,y)<.1)return  // ↳ Prüft die Bedingung (length(x,y)<.1)return
 p.face=Math.abs(x)>.85*Math.abs(y)?1:(y>0?0:2)  // ↳ Setzt p.face auf Math.abs(x)>.85*Math.abs(y)?1:(y>0…
 p.left=p.face===1&&x<0  // ↳ Setzt p.left auf p.face===1&&x<0
}  // ↳ Ende von Block oder Ausdruck
export function clearJobs(u){  // ↳ Definiert die Funktion clearJobs
 u.jobs=[];u.job=null;u.path=[];u.target=null;u.work=0;u.walking=false;u.afterJobs=false  // ↳ Setzt u.jobs auf [];u.job=null;u.path=[];u.target=n…
}  // ↳ Ende von Block oder Ausdruck
export function enqueue(u,job){  // ↳ Definiert die Funktion enqueue
 if(u.jobs.length>=80)return  // ↳ Prüft die Bedingung (u.jobs.length>=80)return
 if(job.tool==='walk'||job.tool==='visit')clearJobs(u)  // ↳ Prüft die Bedingung (job.tool==='walk'||job.tool==='visit')clearJobs…
 if(u.job?.tool==='walk'&&job.tool!=='walk')clearJobs(u)  // ↳ Prüft die Bedingung (u.job?.tool==='walk'&&job.tool!=='walk')clearJo…
 if(job.id&&u.jobs.some(j=>j.id===job.id&&j.tool===job.tool))return  // ↳ Prüft die Bedingung (job.id&&u.jobs.some(j=>j.id===job.id&&j.tool===…
 u.jobs.push(job)  // ↳ Ruft u.jobs.push auf.
}  // ↳ Ende von Block oder Ausdruck
function aim(s,job,blocks){  // ↳ Definiert die Funktion aim
 const p=s.player,t=job.point  // ↳ Setzt p auf s.player,t=job.point
 if(['walk','visit'].includes(job.tool))return t  // ↳ Prüft die Bedingung (['walk','visit'].includes(job.tool))return t
 if(distance(t,p)<1.02&&distance(t,p)>.5)return p  // ↳ Prüft die Bedingung (distance(t,p)<1.02&&distance(t,p)>.5)return p
 // Arbeite vom Rand aus, damit der Blick auf die Pflanze frei bleibt.
 const options=[[-59,15],[59,15],[0,50],[0,-43],[49,39],[-49,39]]  // ↳ Setzt options auf [[-59,15],[59,15],[0,50],[0,-43],[…
 return options.map(([dx,dy])=>({x:t.x+dx,y:t.y+dy})).filter(q=>canWalk(q,blocks))  // ↳ Liefert options.map(([dx,dy])=>({x:t.x+dx,y:t.y+dy})).fi…
  .sort((a,b)=>distance(a,p)-distance(b,p))[0]||t  // ↳ Ruft .sort auf.
}  // ↳ Ende von aim
export function advance(s,u,dt,keys,complete){  // ↳ Definiert die Funktion advance
 const p=s.player  // ↳ Setzt p auf s.player
 u.walking=false  // ↳ Setzt u.walking auf false
 const dx=Number(keys.has('d')||keys.has('arrowright'))-Number(keys.has('a')||keys.has('arrowleft'))  // ↳ Setzt dx auf Number(keys.has('d')||keys.has('ar…
 const dy=Number(keys.has('s')||keys.has('arrowdown'))-Number(keys.has('w')||keys.has('arrowup'))  // ↳ Setzt dy auf Number(keys.has('s')||keys.has('ar…
 const speed=355*(s.options.health&&s.health<35 ? .82 : 1)*dt  // ↳ Setzt speed auf 355*(s.options.health&&s.health<35…
 if(dx||dy){  // ↳ Prüft die Bedingung (dx||dy)
  clearJobs(u)  // ↳ Ruft clearJobs auf.
  const move=speed/length(dx,dy),blocks=obstacles(s)  // ↳ Setzt move auf speed/length(dx,dy),blocks=obstacl…
  face(p,dx,dy)  // ↳ Ruft face auf.
  const n=Math.max(1,Math.ceil(move/8))  // ↳ Setzt n auf Math.max(1,Math.ceil(move/8))
  for(let i=0;i<n;i++){  // ↳ Steuert die Schleife mit let i=0;i<n;i++)
   const x=p.x+dx*move/n,y=p.y+dy*move/n  // ↳ Setzt x auf p.x+dx*move/n,y=p.y+dy*move/n
   if(dx&&canWalk({x,y:p.y},blocks)){p.x=x;u.walking=true}  // ↳ Prüft die Bedingung (dx&&canWalk({x,y:p.y},blocks)){p.x=x;u.walking=…
   if(dy&&canWalk({x:p.x,y},blocks)){p.y=y;u.walking=true}  // ↳ Prüft die Bedingung (dy&&canWalk({x:p.x,y},blocks)){p.y=y;u.walking=…
  }  // ↳ Ende von aim
  if(u.walking)u.stride+=speed  // ↳ Prüft die Bedingung (u.walking)u.stride+=speed
  return  // ↳ Beendet den Aufruf.
 }  // ↳ Ende von aim
 if(!u.job&&u.jobs.length){  // ↳ Prüft die Bedingung (!u.job&&u.jobs.length)
  u.job=u.jobs.shift()  // ↳ Setzt u.job auf u.jobs.shift()
  const blocks=obstacles(s),target=aim(s,u.job,blocks)  // ↳ Setzt blocks auf obstacles(s),target=aim(s,u.job,bl…
  u.path=route(p,target,blocks)  // ↳ Setzt u.path auf route(p,target,blocks)
  u.target=u.job.tool==='walk'?target:null  // ↳ Setzt u.target auf u.job.tool==='walk'?target:null
 }  // ↳ Ende von aim
 if(!u.job)return  // ↳ Prüft die Bedingung (!u.job)return
 if(u.path.length){  // ↳ Prüft die Bedingung (u.path.length)
  let steps=speed  // ↳ Setzt steps auf speed
  while(u.path.length&&steps>0){  // ↳ Steuert die Schleife mit u.path.length&&steps>0)
   const b=u.path[0],x=b.x-p.x,y=b.y-p.y,dist=length(x,y)  // ↳ Setzt b auf u.path[0],x=b.x-p.x,y=b.y-p.y,dist…
   face(p,x,y)  // ↳ Ruft face auf.
   if(steps>=dist){p.x=b.x;p.y=b.y;u.path.shift();steps-=dist}  // ↳ Prüft die Bedingung (steps>=dist){p.x=b.x;p.y=b.y;u.path.shift();ste…
   else{p.x+=x*steps/dist;p.y+=y*steps/dist;steps=0}  // ↳ Verarbeitet den übrigen Fall.
  }  // ↳ Ende von aim
  u.walking=true;u.stride+=speed-steps  // ↳ Setzt u.walking auf true;u.stride+=speed-steps
  if(u.path.length)return  // ↳ Prüft die Bedingung (u.path.length)return
 }  // ↳ Ende von aim
 const j=u.job  // ↳ Setzt j auf u.job
 if(j.tool!=='walk'&&distance(p,j.point)>1.65){  // ↳ Prüft die Bedingung (j.tool!=='walk'&&distance(p,j.point)>1.65)
  u.job=null;u.target=null  // ↳ Setzt u.job auf null;u.target=null
  complete(j,false)  // ↳ Ruft complete auf.
  return  // ↳ Beendet den Aufruf.
 }  // ↳ Ende von aim
 if(!['walk','visit'].includes(j.tool)){  // ↳ Prüft die Bedingung (!['walk','visit'].includes(j.tool))
  if(!u.work){  // ↳ Prüft die Bedingung (!u.work)
   face(p,j.point.x-p.x,j.point.y-p.y)  // ↳ Ruft face auf.
   u.work=.236  // ↳ Setzt u.work auf .236
  }  // ↳ Ende von aim
  u.work=Math.max(0,u.work-dt)  // ↳ Setzt u.work auf Math.max(0,u.work-dt)
  if(u.work>0)return  // ↳ Prüft die Bedingung (u.work>0)return
 }  // ↳ Ende von aim
 u.job=null;u.target=null  // ↳ Setzt u.job auf null;u.target=null
 complete(j,true)  // ↳ Ruft complete auf.
}  // ↳ Ende von aim
