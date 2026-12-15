import {CROPS,DEMAND} from './data.mjs'
import {distance} from './world.mjs'

export const ELEMENTS=['n','p','k']
export const NAMES={n:'Stickstoff',p:'Phosphor',k:'Kalium'}
export const freshSoil=()=>({n:70,p:70,k:70,moisture:0,deficit:false})
export const waterNeed=t=>t.crop?DEMAND[t.crop].water:100

// Die Wasserquelle wird erst zur Tagesgrenze festgeschrieben. Ein versetzter
// Regner darf weder seine alte noch eine zweite Fläche auf Vorrat versorgen.
export function moisture(s,t){
 if(t.water||s.weather==='rain'||s.tiles.some(o=>o.kind==='sprinkler'&&distance(t,o)<=1.55))return 100
 return s.options.reserve?t.soil.moisture:0
}
export function enrich(t){
 const soil=t.soil
 for(const k of ELEMENTS)soil[k]=Math.min(100,soil[k]+(k==='p'?30:40))
 soil.deficit=false
}
export function soilNight(s,t,water,growing){
 const soil=t.soil
 const use=growing?waterNeed(t):t.crop?15:25
 soil.moisture=s.options.reserve?Math.max(0,water-use):0
 t.water=false
 if(!s.options.nutrients)return
 if(growing){
  const cost=DEMAND[t.crop]
  for(const k of ELEMENTS){
   if(soil[k]<cost[k])soil.deficit=true
   soil[k]=Math.max(0,soil[k]-cost[k])
  }
 }else if(!t.crop){
  for(const k of ELEMENTS)if(soil[k]<70)soil[k]=Math.min(70,soil[k]+6)
 }
}
export function rotated(previous,crop){
 return !!previous&&CROPS[previous].family!==CROPS[crop].family
}
// Restbedarf einschließlich aller Folgeernten. Der Anbauplan ist eine
// Empfehlung und reserviert weder Saatgut noch das Beet.
function nights(crop){
 const c=CROPS[crop]
 return c.days+(c.regrow||0)*((c.cycles||1)-1)
}
export function estimate(t,crop){
 const left=t.crop?nights(t.crop)-t.age-t.round*(CROPS[t.crop].regrow||0):0
 const cost=DEMAND[crop],previous=t.crop||t.last
 const missing=ELEMENTS.filter(k=>Math.max(0,t.soil[k]-(left?left*DEMAND[t.crop][k]:0))<cost[k]*nights(crop))
 return {missing,bonus:rotated(previous,crop)}
}
export function plan(s,id,crop){
 const t=s.tiles.find(t=>t.id===id&&t.kind==='bed')
 if(!t||crop!==''&&!Object.hasOwn(CROPS,crop))return {ok:false,msg:'Wähle ein Beet und eine Sorte.'}
 t.plan=crop
 return {ok:true,msg:crop?'Vorgemerkt · '+CROPS[crop].name:'Vormerkung entfernt',icon:crop||'book'}
}
