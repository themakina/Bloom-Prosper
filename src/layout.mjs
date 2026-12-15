import {DECOR} from './data.mjs'
import {covers,onLawn,overlap,snap} from './world.mjs'

// Nur Koordinaten speichern. So bleiben Pflanzung, Ernte, Pflege und ID
// beim Versetzen und auch beim späteren Rückgängigmachen unverändert.
export function positions(tiles){
 return tiles.map(({id,x,y})=>({id,x,y}))
}
export function destination(tiles,p,free){
 const anchor=tiles[0]
 const target=free?p:snap(p,anchor.diag,anchor)
 const dx=target.x-anchor.x,dy=target.y-anchor.y
 return tiles.map(t=>({...t,x:t.x+dx,y:t.y+dy}))
}
export function conflict(s,moved){
 const ids=new Set(moved.map(t=>t.id))
 const fixed=s.tiles.filter(t=>!ids.has(t.id))
 for(const t of moved){
  if(!onLawn(t))return 'Wähle die freie Wiese neben dem Weg.'
  if(fixed.some(o=>overlap(o,t)))return 'Hier ist ein Teil der Fläche belegt.'
  if(DECOR[t.kind]?.solid&&covers(t,s.player,.43))return 'Lass Platz für die Bäuerin.'
 }
 return ''
}
export function moveGroup(s,points){
 if(!points.length)return {ok:false,msg:'Wähle zuerst eine Fläche.'}
 const byId=new Map(s.tiles.map(t=>[t.id,t]))
 const first=byId.get(points[0].id),before=[],after=[]
 if(!first)return {ok:false,msg:'Die Auswahl hat sich geändert.'}
 const dx=points[0].x-first.x,dy=points[0].y-first.y
 if(Math.hypot(dx,dy)<.001)return {ok:false,msg:'Wähle einen neuen Platz.'}
 for(const {id,x,y} of points){
  const t=byId.get(id)
  if(!t||!Number.isFinite(x)||!Number.isFinite(y)||Math.abs(x-t.x-dx)>1e-6||Math.abs(y-t.y-dy)>1e-6)
   return {ok:false,msg:'Die Auswahl hat sich geändert.'}
  byId.delete(id)
  before.push(t);after.push({...t,x,y})
 }
 const why=conflict(s,after)
 if(why)return {ok:false,msg:why}
 const old=positions(before)
 for(let i=0;i<before.length;i++){
  before[i].x=after[i].x
  before[i].y=after[i].y
 }
 return {ok:true,old,msg:points.length===1?'Versetzt':points.length+' Objekte versetzt',icon:'build',tone:'dig'}
}

// Dieselbe Auswahl für die Vorschau und den Auftrag. Bereits geplante
// Baukosten und freie Plätze der Arbeitsfolge werden dabei mitgezählt.
export function buildPlan(s,u,points){
 const queue=[u.job,...u.jobs].filter(j=>j&&['hoe','build'].includes(j.tool))
 const price=u.tool==='build'?DECOR[u.build].cost:0
 const budget=s.money-queue.reduce((sum,j)=>sum+(j.tool==='build'?DECOR[j.choice].cost:0),0)
 let count=0,reason=''
 const preview=points.map(p=>{
  const error=!onLawn(p)?'Wähle die freie Wiese neben dem Weg.'
   :s.tiles.some(t=>overlap(t,p))||queue.some(j=>overlap(j.point,p))?'Hier ist kein Platz mehr.'
   :price&&price*(count+1)>budget?'Zu wenig Münzen.'
   :u.jobs.length+count>=80?'Die Arbeitsfolge ist voll.':''
  if(error)reason=error
  else count++
  return {...p,bad:!!error}
 })
 return {preview,count,cost:price*count,reason}
}
