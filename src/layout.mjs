import {DECOR} from './data.mjs'  // ↳ Bindet {DECOR} from './data.mjs' ein.
import {covers,onLawn,overlap,snap} from './world.mjs'  // ↳ Bindet {covers,onLawn,overlap,snap} from './world.mjs' ein.

// Nur Koordinaten speichern. So bleiben Pflanzung, Ernte, Pflege und ID
// beim Versetzen und auch beim späteren Rückgängigmachen unverändert.
export function positions(tiles){  // ↳ Definiert die Funktion positions
 return tiles.map(({id,x,y})=>({id,x,y}))  // ↳ Liefert tiles.map(({id,x,y})=>({id,x,y}))
}  // ↳ Ende von Block oder Ausdruck
export function destination(tiles,p,free){  // ↳ Definiert die Funktion destination
 const anchor=tiles[0]  // ↳ Setzt anchor auf tiles[0]
 const target=free?p:snap(p,anchor.diag,anchor)  // ↳ Setzt target auf free?p:snap(p,anchor.diag,anchor)
 const dx=target.x-anchor.x,dy=target.y-anchor.y  // ↳ Setzt dx auf target.x-anchor.x,dy=target.y-anch…
 return tiles.map(t=>({...t,x:t.x+dx,y:t.y+dy}))  // ↳ Liefert tiles.map(t=>({...t,x:t.x+dx,y:t.y+dy}))
}  // ↳ Ende von Block oder Ausdruck
export function conflict(s,moved){  // ↳ Definiert die Funktion conflict
 const ids=new Set(moved.map(t=>t.id))  // ↳ Setzt ids auf new Set(moved.map(t=>t.id))
 const fixed=s.tiles.filter(t=>!ids.has(t.id))  // ↳ Setzt fixed auf s.tiles.filter(t=>!ids.has(t.id))
 for(const t of moved){  // ↳ Steuert die Schleife mit const t of moved)
  if(!onLawn(t))return 'Wähle die freie Wiese neben dem Weg.'  // ↳ Prüft die Bedingung (!onLawn(t))return 'Wähle die freie Wiese neben…
  if(fixed.some(o=>overlap(o,t)))return 'Hier ist ein Teil der Fläche belegt.'  // ↳ Prüft die Bedingung (fixed.some(o=>overlap(o,t)))return 'Hier ist…
  if(DECOR[t.kind]?.solid&&covers(t,s.player,.43))return 'Lass Platz für die Bäuerin.'  // ↳ Prüft die Bedingung (DECOR[t.kind]?.solid&&covers(t,s.player,.43))re…
 }  // ↳ Ende von Block oder Ausdruck
 return ''  // ↳ Liefert ''
}  // ↳ Ende von Block oder Ausdruck
export function moveGroup(s,points){  // ↳ Definiert die Funktion moveGroup
 if(!points.length)return {ok:false,msg:'Wähle zuerst eine Fläche.'}  // ↳ Prüft die Bedingung (!points.length)return {ok:false,msg:'Wähle…
 const byId=new Map(s.tiles.map(t=>[t.id,t]))  // ↳ Setzt byId auf new Map(s.tiles.map(t=>[t.id,t]))
 const first=byId.get(points[0].id),before=[],after=[]  // ↳ Setzt first auf byId.get(points[0].id),before=[],a…
 if(!first)return {ok:false,msg:'Die Auswahl hat sich geändert.'}  // ↳ Prüft die Bedingung (!first)return {ok:false,msg:'Die Auswahl hat…
 const dx=points[0].x-first.x,dy=points[0].y-first.y  // ↳ Setzt dx auf points[0].x-first.x,dy=points[0].y…
 if(Math.hypot(dx,dy)<.001)return {ok:false,msg:'Wähle einen neuen Platz.'}  // ↳ Prüft die Bedingung (Math.hypot(dx,dy)<.001)return…
 for(const {id,x,y} of points){  // ↳ Steuert die Schleife mit const {id,x,y} of points)
  const t=byId.get(id)  // ↳ Setzt t auf byId.get(id)
  if(!t||!Number.isFinite(x)||!Number.isFinite(y)||Math.abs(x-t.x-dx)>1e-6||Math.abs(y-t.y-dy)>1e-6)  // ↳ Prüft die Bedingung (!t||!Number.isFinite(x)||!Number.isFinite(y)||M…
   return {ok:false,msg:'Die Auswahl hat sich geändert.'}  // ↳ Liefert {ok:false,msg:'Die Auswahl hat sich geändert.'}
  byId.delete(id)  // ↳ Ruft byId.delete auf.
  before.push(t);after.push({...t,x,y})  // ↳ Ruft before.push auf.
 }  // ↳ Ende von Block oder Ausdruck
 const why=conflict(s,after)  // ↳ Setzt why auf conflict(s,after)
 if(why)return {ok:false,msg:why}  // ↳ Prüft die Bedingung (why)return {ok:false,msg:why}
 const old=positions(before)  // ↳ Setzt old auf positions(before)
 for(let i=0;i<before.length;i++){  // ↳ Steuert die Schleife mit let i=0;i<before.length;i++)
  before[i].x=after[i].x  // ↳ Ergänzt den aktuellen Ausdruck um before[i].x=after[i].x
  before[i].y=after[i].y  // ↳ Ergänzt den aktuellen Ausdruck um before[i].y=after[i].y
 }  // ↳ Ende von Block oder Ausdruck
 return {ok:true,old,msg:points.length===1?'Versetzt':points.length+' Objekte versetzt',icon:'build',tone:'dig'}  // ↳ Liefert {ok:true,old,msg:points.length===1?'Versetzt':po…
}  // ↳ Ende von Block oder Ausdruck

// Dieselbe Auswahl für die Vorschau und den Auftrag. Bereits geplante
// Baukosten und freie Plätze der Arbeitsfolge werden dabei mitgezählt.
export function buildPlan(s,u,points){  // ↳ Definiert die Funktion buildPlan
 const queue=[u.job,...u.jobs].filter(j=>j&&['hoe','build'].includes(j.tool))  // ↳ Setzt queue auf [u.job,...u.jobs].filter(j=>j&&['h…
 const price=u.tool==='build'?DECOR[u.build].cost:0  // ↳ Setzt price auf u.tool==='build'?DECOR[u.build].co…
 const budget=s.money-queue.reduce((sum,j)=>sum+(j.tool==='build'?DECOR[j.choice].cost:0),0)  // ↳ Setzt budget auf s.money-queue.reduce((sum,j)=>sum+…
 let count=0,reason=''  // ↳ Setzt count auf 0,reason=''
 const preview=points.map(p=>{  // ↳ Setzt preview auf points.map(p=>{
  const error=!onLawn(p)?'Wähle die freie Wiese neben dem Weg.'  // ↳ Setzt error auf !onLawn(p)?'Wähle die freie Wiese…
   :s.tiles.some(t=>overlap(t,p))||queue.some(j=>overlap(j.point,p))?'Hier ist kein Platz mehr.'  // ↳ Ergänzt den aktuellen Ausdruck um :s.tiles.some(t=>overlap(t,p))||queu…
   :price&&price*(count+1)>budget?'Zu wenig Münzen.'  // ↳ Ergänzt den aktuellen Ausdruck um :price&&price*(count+1)>budget?'Zu…
   :u.jobs.length+count>=80?'Die Arbeitsfolge ist voll.':''  // ↳ Ergänzt den aktuellen Ausdruck um :u.jobs.length+count>=80?'Die…
  if(error)reason=error  // ↳ Prüft die Bedingung (error)reason=error
  else count++  // ↳ Verarbeitet den übrigen Fall.
  return {...p,bad:!!error}  // ↳ Liefert {...p,bad:!!error}
 })  // ↳ Ende von Block oder Ausdruck
 return {preview,count,cost:price*count,reason}  // ↳ Liefert {preview,count,cost:price*count,reason}
}  // ↳ Ende von Block oder Ausdruck
