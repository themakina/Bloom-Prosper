import {canWalk,route,distance} from './world.mjs'
import {obstacles} from './sim.mjs'

const length=(x,y)=>Math.hypot(x,y)
export function face(p,x,y){
 if(length(x,y)<.1)return
 p.face=Math.abs(x)>.85*Math.abs(y)?1:(y>0?0:2)
 p.left=p.face===1&&x<0
}
export function clearJobs(u){
 u.jobs=[];u.job=null;u.path=[];u.target=null;u.work=0;u.walking=false;u.afterJobs=false
}
export function enqueue(u,job){
 if(u.jobs.length>=80)return
 if(job.tool==='walk'||job.tool==='visit')clearJobs(u)
 if(u.job?.tool==='walk'&&job.tool!=='walk')clearJobs(u)
 if(job.id&&u.jobs.some(j=>j.id===job.id&&j.tool===job.tool))return
 u.jobs.push(job)
}
function aim(s,job,blocks){
 const p=s.player,t=job.point
 if(['walk','visit'].includes(job.tool))return t
 if(distance(t,p)<1.02&&distance(t,p)>.5)return p
 // Arbeite vom Rand aus, damit der Blick auf die Pflanze frei bleibt.
 const options=[[-59,15],[59,15],[0,50],[0,-43],[49,39],[-49,39]]
 return options.map(([dx,dy])=>({x:t.x+dx,y:t.y+dy})).filter(q=>canWalk(q,blocks))
  .sort((a,b)=>distance(a,p)-distance(b,p))[0]||t
}
export function advance(s,u,dt,keys,complete){
 const p=s.player
 u.walking=false
 const dx=Number(keys.has('d')||keys.has('arrowright'))-Number(keys.has('a')||keys.has('arrowleft'))
 const dy=Number(keys.has('s')||keys.has('arrowdown'))-Number(keys.has('w')||keys.has('arrowup'))
 const speed=355*(s.options.health&&s.health<35 ? .82 : 1)*dt
 if(dx||dy){
  clearJobs(u)
  const move=speed/length(dx,dy),blocks=obstacles(s)
  face(p,dx,dy)
  const n=Math.max(1,Math.ceil(move/8))
  for(let i=0;i<n;i++){
   const x=p.x+dx*move/n,y=p.y+dy*move/n
   if(dx&&canWalk({x,y:p.y},blocks)){p.x=x;u.walking=true}
   if(dy&&canWalk({x:p.x,y},blocks)){p.y=y;u.walking=true}
  }
  if(u.walking)u.stride+=speed
  return
 }
 if(!u.job&&u.jobs.length){
  u.job=u.jobs.shift()
  const blocks=obstacles(s),target=aim(s,u.job,blocks)
  u.path=route(p,target,blocks)
  u.target=u.job.tool==='walk'?target:null
 }
 if(!u.job)return
 if(u.path.length){
  let steps=speed
  while(u.path.length&&steps>0){
   const b=u.path[0],x=b.x-p.x,y=b.y-p.y,dist=length(x,y)
   face(p,x,y)
   if(steps>=dist){p.x=b.x;p.y=b.y;u.path.shift();steps-=dist}
   else{p.x+=x*steps/dist;p.y+=y*steps/dist;steps=0}
  }
  u.walking=true;u.stride+=speed-steps
  if(u.path.length)return
 }
 const j=u.job
 if(j.tool!=='walk'&&distance(p,j.point)>1.65){
  u.job=null;u.target=null
  complete(j,false)
  return
 }
 if(!['walk','visit'].includes(j.tool)){
  if(!u.work){
   face(p,j.point.x-p.x,j.point.y-p.y)
   u.work=.236
  }
  u.work=Math.max(0,u.work-dt)
  if(u.work>0)return
 }
 u.job=null;u.target=null
 complete(j,true)
}
