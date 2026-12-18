import {CROPS,DEMAND} from './data.mjs'  // ↳ Bindet {CROPS,DEMAND} from './data.mjs' ein.
import {distance} from './world.mjs'  // ↳ Bindet {distance} from './world.mjs' ein.

export const ELEMENTS=['n','p','k']  // ↳ Setzt ELEMENTS auf ['n','p','k']
export const NAMES={n:'Stickstoff',p:'Phosphor',k:'Kalium'}  // ↳ Setzt NAMES auf {n:'Stickstoff',p:'Phosphor',k:'Ka…
export const freshSoil=()=>({n:70,p:70,k:70,moisture:0,deficit:false})  // ↳ Setzt freshSoil auf ()=>({n:70,p:70,k:70,moisture:0,de…
export const waterNeed=t=>t.crop?DEMAND[t.crop].water:100  // ↳ Setzt waterNeed auf t=>t.crop?DEMAND[t.crop].water:100

// Die Wasserquelle wird erst zur Tagesgrenze festgeschrieben. Ein versetzter
// Regner darf weder seine alte noch eine zweite Fläche auf Vorrat versorgen.
export function moisture(s,t){  // ↳ Definiert die Funktion moisture
 if(t.water||s.weather==='rain'||s.tiles.some(o=>o.kind==='sprinkler'&&distance(t,o)<=1.55))return 100  // ↳ Prüft die Bedingung (t.water||s.weather==='rain'||s.tiles.some(o=>o.…
 return s.options.reserve?t.soil.moisture:0  // ↳ Liefert s.options.reserve?t.soil.moisture:0
}  // ↳ Ende von Block oder Ausdruck
export function enrich(t){  // ↳ Definiert die Funktion enrich
 const soil=t.soil  // ↳ Setzt soil auf t.soil
 for(const k of ELEMENTS)soil[k]=Math.min(100,soil[k]+(k==='p'?30:40))  // ↳ Steuert die Schleife mit const k of…
 soil.deficit=false  // ↳ Setzt soil.deficit auf false
}  // ↳ Ende von Block oder Ausdruck
export function soilNight(s,t,water,growing){  // ↳ Definiert die Funktion soilNight
 const soil=t.soil  // ↳ Setzt soil auf t.soil
 const use=growing?waterNeed(t):t.crop?15:25  // ↳ Setzt use auf growing?waterNeed(t):t.crop?15:25
 soil.moisture=s.options.reserve?Math.max(0,water-use):0  // ↳ Setzt soil.moisture auf s.options.reserve?Math.max(0,water…
 t.water=false  // ↳ Setzt t.water auf false
 if(!s.options.nutrients)return  // ↳ Prüft die Bedingung (!s.options.nutrients)return
 if(growing){  // ↳ Prüft die Bedingung (growing)
  const cost=DEMAND[t.crop]  // ↳ Setzt cost auf DEMAND[t.crop]
  for(const k of ELEMENTS){  // ↳ Steuert die Schleife mit const k of ELEMENTS)
   if(soil[k]<cost[k])soil.deficit=true  // ↳ Prüft die Bedingung (soil[k]<cost[k])soil.deficit=true
   soil[k]=Math.max(0,soil[k]-cost[k])  // ↳ Setzt soil[k] auf Math.max(0,soil[k]-cost[k])
  }  // ↳ Ende von Block oder Ausdruck
 }else if(!t.crop){  // ↳ Wechselt zum Alternativzweig.
  for(const k of ELEMENTS)if(soil[k]<70)soil[k]=Math.min(70,soil[k]+6)  // ↳ Steuert die Schleife mit const k of…
 }  // ↳ Ende von Block oder Ausdruck
}  // ↳ Ende von Block oder Ausdruck
export function rotated(previous,crop){  // ↳ Definiert die Funktion rotated
 return !!previous&&CROPS[previous].family!==CROPS[crop].family  // ↳ Liefert !!previous&&CROPS[previous].family!==CROPS[crop]…
}  // ↳ Ende von Block oder Ausdruck
// Restbedarf einschließlich aller Folgeernten. Der Anbauplan ist eine
// Empfehlung und reserviert weder Saatgut noch das Beet.
function nights(crop){  // ↳ Definiert die Funktion nights
 const c=CROPS[crop]  // ↳ Setzt c auf CROPS[crop]
 return c.days+(c.regrow||0)*((c.cycles||1)-1)  // ↳ Liefert c.days+(c.regrow||0)*((c.cycles||1)-1)
}  // ↳ Ende von nights
export function estimate(t,crop){  // ↳ Definiert die Funktion estimate
 const left=t.crop?nights(t.crop)-t.age-t.round*(CROPS[t.crop].regrow||0):0  // ↳ Setzt left auf t.crop?nights(t.crop)-t.age-t.roun…
 const cost=DEMAND[crop],previous=t.crop||t.last  // ↳ Setzt cost auf DEMAND[crop],previous=t.crop||t.la…
 const missing=ELEMENTS.filter(k=>Math.max(0,t.soil[k]-(left?left*DEMAND[t.crop][k]:0))<cost[k]*nights(crop))  // ↳ Setzt missing auf ELEMENTS.filter(k=>Math.max(0,t.so…
 return {missing,bonus:rotated(previous,crop)}  // ↳ Liefert {missing,bonus:rotated(previous,crop)}
}  // ↳ Ende von nights
export function plan(s,id,crop){  // ↳ Definiert die Funktion plan
 const t=s.tiles.find(t=>t.id===id&&t.kind==='bed')  // ↳ Setzt t auf s.tiles.find(t=>t.id===id&&t.kind=…
 if(!t||crop!==''&&!Object.hasOwn(CROPS,crop))return {ok:false,msg:'Wähle ein Beet und eine Sorte.'}  // ↳ Prüft die Bedingung (!t||crop!==''&&!Object.hasOwn(CROPS,crop))retur…
 t.plan=crop  // ↳ Setzt t.plan auf crop
 return {ok:true,msg:crop?'Vorgemerkt · '+CROPS[crop].name:'Vormerkung entfernt',icon:crop||'book'}  // ↳ Liefert {ok:true,msg:crop?'Vorgemerkt ·…
}  // ↳ Ende von nights
