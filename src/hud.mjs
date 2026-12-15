import {CROPS,DECOR,INTRO,SEASONS,WEATHER,TOOLS} from './data.mjs'
import {dateInfo,amount} from './sim.mjs'
import {art,icon,esc,button,clock,fmt} from './icons.mjs'
const $=id=>document.getElementById(id)
export function updateHud(s,u) {
 const d=dateInfo(s)
 const goals=INTRO.filter(g=>!s.claimed.includes(g.id)&&s.stats[g.stat]>=g.need).length+s.orders.filter(o=>amount(s,o.k)>=o.n).length
 const avatar=button('open:farm','<div class="portrait">'+art('face')+'</div><div class="info"><strong>'+esc(s.name)+'</strong><div class="vital">'+icon('heart')+'<span><i style="width:'+s.health+'%"></i></span></div></div>','profile panel','Hofprofil · Gesundheit '+s.health+' von 100')
 const purse=button('open:finance',art('coin')+'<b>'+fmt(s.money)+'</b>','purse panel','Finanzen · '+fmt(s.money)+' Münzen')
 const date=button('open:calendar',art(['spring','sunflower','pumpkin','snow'][d.season])+'<div><strong>Tag '+s.day+'</strong><small>'+SEASONS[d.season]+' · Jahr '+d.year+'</small></div>','date','Kalender · '+d.date+'. '+SEASONS[d.season])
 const sky=button('open:calendar',art(s.weather)+'<div><strong id="clock">'+clock(s.minutes)+'</strong><small>'+WEATHER[s.weather]+'</small></div>','sky','Wetter und Vorhersage')
 const controls=button('pause',icon(u.paused?'play':'pause'),'smallround',u.paused?'Weiterspielen':'Pause · Leertaste')+button('speed',s.options.pace+'×','smallround','Geschwindigkeit ändern')
 $('top').innerHTML='<div class="user">'+avatar+purse+'</div><div class="time panel">'+date+sky+'<div class="speed">'+controls+'</div></div><div class="end">'+button('open:end',icon('moon')+'<span>Tag beenden</span>','night','Tag beenden')+button('open:settings',icon('cog'),'round panel','Einstellungen und Spielstände')+'</div>'
 $('nav').innerHTML=[['buy','shop','Markt','M'],['bag','bag','Rucksack','I'],['tasks','tasks','Aufträge','Lieferungen und Meilensteine'],['guide','book','Hofbuch','B']].map(([page,img,name,key])=>button('open:'+page,art(img)+'<span>'+name+'</span>'+(page==='tasks'&&goals?'<i>'+goals+'</i>':''),'navitem panel',name+' · '+key)).join('')
 $('tools').innerHTML=TOOLS.map(([tool,name,tip],i)=>button('tool:'+tool,'<kbd>'+(i+1)+'</kbd>'+art(tool)+'<span>'+name+'</span>'+(tool==='seed'&&u.tool==='seed'?art(u.seed,'seedTag'):'')+(tool==='build'&&u.tool==='build'?art(u.build,'seedTag'):'')+(tool==='compost'?'<b>'+s.items.compost+'</b>':''),'tool '+(u.tool===tool?'active':''),name+' · '+tip)).join('')
 $('quick').innerHTML=button('open:help',icon('help'),'round panel','Spielhilfe · H')+button('open:saves',icon('save'),'round panel','Spielstände · F2')
 $('camera').innerHTML=button('zoom:in',icon('plus'),'round panel','Vergrößern')+button('zoom:reset',icon('center'),'round panel','Kamera zurücksetzen · C')+button('zoom:out',icon('minus'),'round panel','Verkleinern')
 let bar=''
 if(u.tool==='seed'){
  for(const [k,item] of Object.entries(CROPS))bar+=button('seed:'+k,art(k)+'<b>'+s.seeds[k]+'</b>','pick '+(u.seed===k?'picked':''),item.name+' · '+item.days+' Tage · '+s.seeds[k]+' Samen')
  bar+=button('open:buy',art('shop'),'pick','Saatgut kaufen')
 }
 if(u.tool==='build'){
  for(const [k,item] of Object.entries(DECOR))bar+=button('build:'+k,art(k)+'<b>'+item.cost+'</b>','pick '+(u.build===k?'picked':''),item.name+' · '+item.cost+' Münzen'+(item.info?' · '+item.info:''))
 }
 if(['build','hoe'].includes(u.tool))bar+=button('rotate',icon('rotate')+(u.tool==='hoe'?(u.diag?'Diagonal':'Gerade'):''),'rotate '+(u.diag?'picked':''),'Ausrichtung drehen · R')
 if(['build','hoe'].includes(u.tool))bar+=button('area',icon('area')+'<span>Fläche</span>','rotate '+(u.area?'picked':''),'Fläche oder Reihe · F')
 if(['build','hoe','remove'].includes(u.tool))bar+=button('tool:relocate',icon('relocate')+(u.tool==='build'?'':'<span>Versetzen</span>'),'rotate','Fläche auswählen und versetzen · V')
 if(u.tool==='relocate'){
  const n=u.selection.length
  bar='<strong>'+(n?n+' gewählt · Ziel antippen':'Objekt antippen oder Rahmen ziehen')+'</strong>'
  if(n)bar+=button('tool:relocate','Neu wählen','rotate')
 }
 if(u.tool==='soil'){
  const layers={water:'Wasser',...(s.options.nutrients?{nutrients:'Nährstoffe'}:{}),plan:'Anbauplan'}
  bar=Object.entries(layers).map(([id,label])=>button('layer:'+id,label,'rotate '+(u.layer===id?'picked':''))).join('')
  bar+=button('open:soil',art('book'),'rotate','Bodenplan öffnen')
 }
 if(['build','hoe','relocate'].includes(u.tool))bar+=button('grid',icon('grid'),'rotate '+(!u.free?'picked':''),u.free?'Frei platzieren · G schaltet das Raster ein':'Raster aktiv · G platziert frei')
 if(['build','remove','hoe','relocate'].includes(u.tool))bar+=button('undo',icon('undo'),'rotate','Rückgängig · Strg + Z',!s.undo.length)
 if(u.tool==='remove')bar='<strong>Leere Beete und Deko entfernen</strong>'+bar
 if(u.tool==='hoe')bar='<strong>'+(u.area?'Rechteck ziehen':u.free?'Frei platzieren':'Für Reihen ziehen')+'</strong>'+bar
 if(['relocate','soil'].includes(u.tool))bar+=button('tool:hand',icon('close'),'rotate','Zur Hand · Esc')
 else if(bar)bar+=button('fold',icon('down'),'rotate fold','Leiste einklappen · Werkzeug erneut wählen zum Öffnen')
 if(u.folded)bar=''
 $('tray').innerHTML=bar
 $('tray').className=u.tool
 $('tray').hidden=!bar
 $('hud').hidden=u.photo;$('return').hidden=!u.photo
}
