import {CROPS,GOODS,DECOR,SUPPLIES,UPGRADES,QUALITY,INTRO,CUSTOMERS,SEASONS,WEATHER,ANIMALS,VERSION,RECIPES,DEMAND,KITCHEN_SLOTS} from './data.mjs'
import {needs,advice,dateInfo,season,price,quote,amount,free,used,capacity,totals,quality,ready,room} from './sim.mjs'
import {estimate,moisture,ELEMENTS,NAMES,waterNeed} from './soil.mjs'
import {art,icon,esc,button,fmt,signed} from './icons.mjs'

const pages={
 soil:['Bodenplan','sprout'],kitchen:['Einkochküche','kitchen'],
 buy:['Dorfmarkt','shop'],sell:['Dorfmarkt','shop'],supply:['Dorfmarkt','shop'],prices:['Dorfmarkt','shop'],
 bag:['Rucksack','bag'],storage:['Lagerschuppen','basket'],seeds:['Vorräte','seed'],
 tasks:['Aufträge','tasks'],goals:['Meilensteine','tasks'],guide:['Hofbuch','book'],plants:['Pflanzenbuch','sprout'],calendar:['Kalender','spring'],finance:['Finanzen','coin'],farm:['Mein Hof','face'],coop:['Hühnerstall','hen'],
 end:['Tag beenden','moon'],report:['Tagesbilanz','sun'],settings:['Einstellungen','cog'],help:['Spielhilfe','book'],saves:['Spielstände','save'],confirm:['Spielstand wechseln','save']
}
const groups=[
 {buy:'Saatgut',sell:'Verkaufen',supply:'Hofbedarf',prices:'Preise'},
 {bag:'Rucksack',storage:'Lager',seeds:'Vorräte',kitchen:'Küche'},
 {tasks:'Lieferungen',goals:'Meilensteine'},
 {guide:'Hofberater',plants:'Pflanzen',soil:'Boden',calendar:'Kalender',finance:'Finanzen',farm:'Profil',coop:'Hennen'},
 {settings:'Spielregeln',saves:'Spielstände',help:'Hilfe'}
]
const all=(o,fn)=>Object.entries(o).map(([k,v])=>fn(k,v)).join('')
const coin=n=>'<span class="coins">'+art('coin')+fmt(n)+'</span>'
const call=(id,label,off=false,cls='primary')=>button(id,label,'action '+cls,'',off)
const link=(id,name)=>call('open:'+id,name,false,'secondary')
const note=txt=>'<p class="note">'+txt+'</p>'
const title=txt=>'<h3>'+txt+'</h3>'
const txt=(headline,desc)=>'<div class="grow"><strong>'+headline+'</strong><div class="desc">'+desc+'</div></div>'
const line=(key,main,side='',cls='')=>'<div class="line '+cls+'">'+(key?art(key):'')+main+(side?'<div class="actions">'+side+'</div>':'')+'</div>'
const empty=(msg,page,label)=>'<div class="empty">'+art('basket')+'<p>'+msg+'</p>'+(page?link(page,label):call('close','Zum Hof'))+'</div>'
const summary=pairs=>'<div class="summary">'+pairs.map(([label,val])=>'<div><small>'+label+'</small><strong>'+val+'</strong></div>').join('')+'</div>'
const grades=q=>'<span class="quality q'+q+'">'+QUALITY[q]+'</span>'
const metric=(name,value)=>'<div class="metric"><span>'+name+'</span><b>'+value+'</b></div>'
const meter=(v,max)=>'<div class="meter"><i style="width:'+Math.min(100,v/max*100)+'%"></i></div>'
const footer=html=>'<footer>'+html+'</footer>'
const listNames=o=>Object.keys(o).length?all(o,(k,n)=>'<span class="label">'+art(k)+n+' × '+esc(GOODS[k].name)+'</span>'):'Noch keine'
const buyButtons=(s,k,cost)=>[1,5].map(n=>call('buy:'+k+':'+n,n+' für '+coin(n*cost),s.money<n*cost,n===1?'primary':'secondary')).join('')
function market(s,page) {
 if(page==='buy')return note('Wähle die Menge. Gekauftes Saatgut findest du direkt unter „Saatgut“ in der Werkzeugleiste.')+
  '<div class="catalog">'+all(CROPS,(k,v)=>'<article><div>'+art(k)+txt(v.name,v.days+' Tage · '+s.seeds[k]+' im Vorrat'+(v.cycles?' · '+v.cycles+' Ernten':''))+'</div><div class="actions">'+buyButtons(s,k,v.seed)+'</div></article>')+'</div>'+
  line('radish',txt('Saatgut vom Dorf','Ein kleines Geschenk für deinen Garten, einmal am Tag.'),call('gift',s.dailySeed?'Abgeholt':'2 gratis',s.dailySeed,'secondary'))
 if(page==='supply')return title('Betriebsmittel')+
  all(SUPPLIES,(k,v)=>line(k,txt(v.name+' · '+s.items[k]+' Stück',v.info),buyButtons(s,k,v.cost)))+
  title('Dauerhafte Verbesserungen')+
  all(UPGRADES,(k,v)=>{const c=v.levels[s.up[k]];return line(k==='house'?'basket':k,txt(v.name+' · Stufe '+s.up[k],v.info),k==='kitchen'&&!c?link('kitchen','Zur Küche'):call('buy:'+k+':1',c?'Ausbauen '+coin(c):'Voll ausgebaut',!c||s.money<c))})
 if(page==='sell'){
  const html=all(GOODS,(k,v)=>[2,1,0].map(q=>{
   const n=s.bag[k][q]+s.house[k][q]
   if(!n)return ''
   return line(k,txt(v.name+' '+grades(q),n+' Stück · '+s.bag[k][q]+' im Rucksack · '+s.house[k][q]+' im Lager'),
    call('sell:'+k+':'+q+':1','1 × '+coin(price(s,k,q)))+(n>1?call('sell:'+k+':'+q+':'+n,'Alle '+coin(quote(s,k,q,n)),false,'secondary'):''))
  }).join(''))
  return html?note('Du verkaufst zuerst aus dem Rucksack. „Alle“ verkauft die ganze Zeile zum angezeigten Gesamtpreis.'+(s.options.market?' Große Mengen senken den Stückpreis.':''))+html:
   empty('Du hast noch keine Waren. Klicke mit der Hand auf reife Pflanzen oder hole Eier aus dem Nest.','coop','Zum Hühnerstall')
 }
 return note((s.options.market?'Die Saison, das Wetter und die Nachfrage beeinflussen den Preis. Bei vielen Verkäufen sinkt er. Das Angebot erholt sich über Nacht.':'Feste Grundpreise sind aktiviert.')+' Die Kurven zeigen bis zu 28 Tagesabschlüsse und den aktuellen Preis für A-Ware.')+
  all(GOODS,(k,c)=>{
   const m=s.market[k],now=price(s,k),vals=m.history.concat(now),hi=Math.max(c.base*1.35,...vals),lo=Math.min(c.base*.55,...vals)
   const points=vals.map((n,i)=>[i*100/(vals.length-1||1),29-26*(n-lo)/(hi-lo)].join(',')).join(' ')
   const diff=now-(m.history.at(-1)??now)
   return line(k,txt(c.name,'Basis '+c.base+' · '+(s.options.market?(c.season.includes(season(s))?'Saisonbonus':'Ohne Saisonbonus')+' · Angebot '+m.supply:'Festpreis')),
    (vals.length>1?'<svg class="trend" viewBox="0 0 100 32"><polyline points="'+points+'" stroke="#388154" stroke-width="2.5" stroke-linejoin="round" fill="none"/></svg>':'')+'<b class="'+(diff<0?'minus':'plus')+'">'+signed(diff)+'</b>'+coin(now))
  })
}
function kitchen(s){
 const available=!!s.up.kitchen,slots=s.kitchen.length,full=slots===KITCHEN_SLOTS
 const active=s.kitchen.find(j=>j.left)
 let time=0
 const queue=s.kitchen.map(j=>{
  time+=j.left
  const label=!j.left?'Abholbereit':(j===active?'Kocht':'Wartet')+' · fertig in '+time+(time===1?' Nacht':' Nächten')
  return line(j.k,txt(RECIPES[j.k].name+' '+grades(j.q),label),!j.left?call('jar:'+j.id,'Abholen',!room(s)):'',j.left?'':'chosen')
 }).join('')
 const cost=UPGRADES.kitchen.levels[0]
 const intro=available?title('Küchenplätze · '+slots+' / '+KITCHEN_SLOTS)+
  (queue||note('Deine Küche ist frei. Wähle unten eine Zutat und ihre Qualität.'))+
  (s.kitchen.some(j=>!j.left)&&!room(s)?note('Rucksack und Lager sind voll. Die Gläser bleiben hier, bis du Platz hast.'):''):
  line('kitchen',txt('Küche im Bauernhaus einrichten','Einmaliger Ausbau mit drei Plätzen. Du behältst die Küche dauerhaft.'),call('buy:kitchen:1','Einrichten '+coin(cost),s.money<cost))
 return intro+title('Rezepte')+
  note('Pro Ansatz entsteht ein Glas in der gewählten Qualität. Zutaten und Kosten gehen sofort ab. Pro Nacht kocht nur der erste offene Ansatz. Fertige Gläser belegen ihren Platz bis zur Abholung.')+
  all(RECIPES,(k,v)=>{
   const {input,count,cost,nights}=v
   const options=[0,1,2].map(q=>{
    const n=s.bag[input][q]+s.house[input][q]
    if(!n)return ''
    return metric(grades(q)+' · '+n+' vorhanden · Glas '+coin(price(s,k,q)),available?call('cook:'+k+':'+q,'Ansetzen '+coin(cost),n<count||s.money<cost||full):'')
   }).join('')
   return '<section class="recipe">'+line(k,txt(v.name,count+' '+v.ingredient+' derselben Qualität · '+nights+(nights===1?' Nacht':' Nächte')+' · '+cost+' Münzen'),art(input))+
    (options||note('Ernte zuerst '+v.ingredient+'. Ein Glas der Qualität A bringt aktuell '+coin(price(s,k))+'.'))+'</section>'
  })+footer(link('sell','Zum Verkauf')+link('plants','Pflanzenbuch'))
}
function storage(s,page){
 if(page==='kitchen')return kitchen(s)
 if(page==='seeds')return title('Saatgut wählen')+'<div class="catalog">'+all(CROPS,(k,v)=>line(k,txt(v.name,s.seeds[k]+' Samen'),call('plant:'+k,'Säen',!s.seeds[k])))+'</div>'+
  title('Hofbedarf')+all(SUPPLIES,(k,v)=>line(k,txt(v.name,s.items[k]+' Stück'),link('supply','Kaufen')))
 const from=page==='bag'?'bag':'house',other=from==='bag'?'house':'bag',space=free(s,other)
 const rows=all(GOODS,(k,v)=>s[from][k].map((n,q)=>{
  if(!n)return ''
  const id='move:'+from+':'+k+':'+q+':',many=Math.min(n,space)
  return line(k,txt(v.name+' '+grades(q),n+' Stück · Marktpreis '+price(s,k,q)+' pro Stück'),
   call(id+'1',from==='bag'?'1 einlagern':'1 mitnehmen',!space)+(many>1?call(id+many,many===n?'Alle '+many:many+' bewegen',false,'secondary'):''))
 }).join(''))
 return summary([['Rucksack',used(s,'bag')+' / '+capacity(s,'bag')],['Lager',used(s,'house')+' / '+capacity(s,'house')]])+
  note('Bei vollem Rucksack landet deine Ernte automatisch im Lager. Saatgut und Hofbedarf haben eigene Vorräte.')+
  (rows||empty('Hier liegen noch keine Waren.'))+footer(link('sell','Zum Verkauf')+link('supply','Lager ausbauen'))
}
function tasks(s,page){
 if(page==='goals')return note('Freiwillige Ziele für deinen Hof. Hol dir erreichte Belohnungen hier ab.')+INTRO.map(g=>{
  const done=s.claimed.includes(g.id),n=Math.min(s.stats[g.stat],g.need)
  return line(g.icon,txt(g.name,g.goal+' · '+n+' / '+g.need+meter(done?g.need:n,g.need)),call('claim:'+g.id,done?'Abgeholt':'Abholen '+coin(g.reward),done||n<g.need))
 }).join('')
 return note('Liefere direkt aus Rucksack und Lager. Wir verwenden zuerst die niedrigste Qualität. Es gibt keine Frist. Morgen kommen neue Anfragen für freie Plätze.')+
  (s.orders.map(o=>{
   const [person,phrase]=CUSTOMERS[o.customer],n=amount(s,o.k)
   return line(o.k,txt(person+' sucht '+GOODS[o.k].name,phrase+'<br>'+n+' von '+o.n+' Stück vorhanden'+meter(n,o.n)),call('claim:'+o.id,'Liefern '+coin(o.reward),n<o.n))
  }).join('')||empty('Alle Lieferungen erledigt. Morgen kommen neue Aufträge.'))
}
function soilView(s,u){
 const beds=s.tiles.filter(t=>t.kind==='bed').sort((a,b)=>a.y-b.y||a.x-b.x)
 if(!beds.length)return note('Lege dein erstes Beet mit der Hacke an.')+call('tool:hoe','Hacke wählen')
 const t=beds.find(t=>t.id===u.bed)||beds.find(t=>t.plan&&!t.crop)||beds[0]
 const index=beds.indexOf(t),current=CROPS[t.crop],last=CROPS[t.last],next=CROPS[t.plan]
 const arrow=(step,label)=>call('bed:'+beds[(index+step+beds.length)%beds.length].id,label,beds.length<2,'secondary')
 const water=moisture(s,t),nutrition=s.options.nutrients
 const bar=(label,value,low)=>'<div class="'+(low?'low':'')+'">'+label+'<strong>'+value+' %</strong>'+meter(value,100)+'</div>'
 const bars=bar('Wasser',water,current&&!ready(t)&&water<waterNeed(t))+(nutrition?ELEMENTS.map(k=>bar(NAMES[k],t.soil[k],t.soil[k]<15)).join(''):'')
 const status=!current?'Frei für die Aussaat':ready(t)?'Erntereif · '+QUALITY[quality(t,s.options)]:('Noch '+(current.days-t.age)+(current.days-t.age===1?' Nacht':' Nächte')+' · Wasserbedarf '+waterNeed(t)+' %')
 const planActions=(!current?(s.seeds[t.plan]?call('sow:'+t.id,'Jetzt säen',u.paused):link('buy','Saatgut kaufen')):'')+call('plan:'+t.id+':','Löschen',false,'secondary')
 const choices=Object.entries(CROPS).map(([k,c])=>{
  const {bonus,missing}=estimate(t,k),d=DEMAND[k]
  const reason=bonus?'Familienwechsel · Qualitätsbonus':current||last?'Gleiche Familie · kein Bonus':'Erster Anbau'
  const supply=nutrition?(missing.length?' · Knapp bei '+missing.map(x=>NAMES[x]).join(', '):' · Nährstoffe reichen'):''
  return {k,c,d,reason,supply,rank:(bonus?1:0)+(nutrition&&!missing.length?2:0)}
 }).sort((a,b)=>b.rank-a.rank)
 return '<div class="soilhead">'+arrow(-1,'Zurück')+'<h3>Beet '+t.id+' · '+(current?.name||'Frei')+'</h3>'+arrow(1,'Weiter')+'</div>'+
  '<div class="soilvalues">'+bars+'</div>'+note(status+(last?' · Zuletzt '+last.name:'')+(t.feed?' · Gedüngt':'')+(nutrition&&t.soil.deficit?' · Nährstoffmangel':'')+'.')+
  (nutrition?note('Freie Beete erholen sich über Nacht. Kompost füllt Nährstoffe auf und gleicht einen Mangel aus.'):note('Die Nährstoffsimulation ist in den Spielregeln ausgeschaltet.'))+
  (next?line(t.plan,txt('Vorgemerkt · '+next.name,current?'Bleibt bis zur passenden Aussaat vorgemerkt.':s.seeds[t.plan]+' Samen im Vorrat'),planActions,'chosen'):'')+
  footer(call('tool:soil','Zur Bodenkarte')+link('settings','Spielregeln'))+
  title('Was wächst hier als Nächstes?')+
  note('Eine Vormerkung verbraucht kein Saatgut. '+(nutrition?'Die Schätzung berücksichtigt alle verbleibenden Ernten und die neue Sorte ohne zusätzlichen Kompost. Die Zahlen zeigen Wasser, Stickstoff, Phosphor und Kalium je Wachstumsnacht.':'Ein Wechsel der Pflanzenfamilie verbessert die Qualität.'))+
  choices.map(({k,c,d,reason,supply})=>line(k,txt(c.name+' · '+s.seeds[k]+' Samen',reason+supply+'<br>Wasser '+d.water+' %'+(nutrition?' · N '+d.n+' · P '+d.p+' · K '+d.k:'')),call('plan:'+t.id+':'+k,t.plan===k?'Vorgemerkt':'Vormerken',t.plan===k,'secondary'),t.plan===k?'chosen':'')).join('')
}
function farm(s,page) {
 if(page==='farm')return '<div class="rename">'+art('face')+'<label>Hofname<input id="farmname" maxlength="24" value="'+esc(s.name)+'"></label>'+call('rename','Ändern')+'</div>'+
  summary([['Gesundheit',s.health+' / 100'],['Beliebtheit',s.fame],['Wissen',s.xp],['Kontostand',coin(s.money)]])+
  title('Meine Chronik')+metric('Pflanzen geerntet',s.stats.harvests)+metric('Arten im Herbarium',Object.keys(s.collection).length+' / '+Object.keys(CROPS).length)+metric('Aufträge erfüllt',s.stats.orders)+metric('Bester Tagesgewinn',coin(s.record.profit))+
  note('Gartenarbeit bringt Wissen. Lieferungen und Ziele erhöhen deine Beliebtheit. Eine Pause auf der Bank oder zu Hause füllt deine Gesundheit wieder auf.')+
  footer(call('rest','Ausruhen',s.health===100)+link('kitchen','Küche')+link('saves','Speichern')+call('photo',icon('photo')+' Fotomodus',false,'secondary'))
 if(page==='guide'){
  return (s.options.advisor?title(esc(s.name)+' · Heute')+advice(s).map(([k,text,tab])=>line(k,'<div class="grow">'+text+'</div>',call(tab==='field'?'close':'open:'+tab,icon('arrow'),false,'secondary'))).join(''):note('Der Hofberater ist ausgeschaltet. Du kannst ihn in den Einstellungen wieder aktivieren.'))+
   title('Dein Garten')+note('Jede geerntete Art erscheint im Pflanzenbuch mit ihrer Stückzahl.')+
   footer(call('tool:soil','Bodenkarte')+link('plants','Zum Pflanzenbuch')+link('help','Spielhilfe'))
 }
 if(page==='plants')return note('Alle Sorten lassen sich ganzjährig anbauen. In den genannten Jahreszeiten steigt bei dynamischen Preisen der Erlös.')+
  '<label class="find">Pflanze suchen<input id="search" placeholder="Name oder Pflanzenfamilie" type="search"></label><div id="plantlist">'+all(CROPS,(k,v)=>
  line(k,txt(v.name+' <em>'+v.latin+'</em>',v.family+' · '+v.days+' Tage · '+v.yield+' Stück je Ernte'+(v.regrow?' · '+v.cycles+' Ernten alle '+v.regrow+' Tage':'')+'<br>'+v.season.map(i=>SEASONS[i]).join(' und ')+' · Bisher geerntet '+(s.collection[k]||0)+'<br>'+v.note),call('plant:'+k,s.seeds[k]?'Säen':'Zum Markt',false,'secondary')) )+'</div><p id="noresult" hidden>Keine passende Pflanze gefunden.</p>'
 if(page==='calendar'){
  const d=dateInfo(s)
  return summary([['Heute',art(s.weather)+' '+WEATHER[s.weather]],['Morgen',art(s.forecast)+' '+WEATHER[s.forecast]]])+
   title(SEASONS[d.season]+' · Jahr '+d.year)+'<div class="days">'+Array.from({length:s.options.length},(_,i)=>'<div class="'+(d.date===i+1?'today':d.date>i+1?'past':'')+'">'+(i+1)+'</div>').join('')+'</div>'+
   note('Jede der vier Jahreszeiten dauert '+s.options.length+' Tage. Regen gießt alle Beete. Die Uhr bleibt am späten Abend stehen, solange der automatische Abschluss ausgeschaltet ist.')+
   title('Jetzt besonders gefragt')+'<div class="tags">'+(s.options.market?listNames(Object.fromEntries(Object.keys(GOODS).filter(k=>GOODS[k].season.includes(d.season)).map(k=>[k,1]))):'Feste Preise')+'</div>'+footer(link('settings','Spielregeln')+link('prices','Marktpreise'))
 }
 if(page==='finance'){
  const t=totals(s.log),week=s.reports.slice(-7)
  return title('Heute · Tag '+s.day)+summary([['Einnahmen',coin(t.plus)],['Ausgaben',coin(t.minus)],['Ergebnis',coin(t.profit)]])+
    finances(s.log)+title('Seit dem ersten Tag')+metric('Gesamteinnahmen',coin(s.record.gain+t.plus))+metric('Gesamtausgaben',coin(s.record.cost+t.minus))+
    title('Letzte sieben Abschlüsse')+(week.length?week.reverse().map(r=>line('',txt('Tag '+r.day,SEASONS[r.season]+' · Jahr '+r.year),coin(r.profit)+call('report:'+r.day,'Bilanz',false,'secondary'))).join(''):note('Beende deinen ersten Tag, um die Bilanz zu sehen.'))
 }
 const c=s.chickens
 return '<div class="birds">'+all(ANIMALS,(k,n)=>line(k,txt(n.name,n.type)))+'</div>'+
  summary([['Wohlbefinden',c.joy+' %'],['Futtervorrat',s.items.wheat],['Eier im Nest',c.eggs+' / 6']])+
  note('Eine Portion pro Tag reicht für beide Hennen. Ab 50 % Wohlbefinden gibt es zwei Eier, darunter eines. Ohne Futter gibt es keine neuen Eier. Streicheln hilft dem Wohlbefinden.')+
  line('wheat',txt('Futtertrog',c.fed?'Heute versorgt':'Heute noch nicht gefüttert'),s.items.wheat||c.fed?call('coop:feed',c.fed?'Gefüttert':'Füttern',c.fed):link('supply','Futter kaufen'))+
  line('egg',txt('Nest',c.eggs+' Eier bereit'),call('coop:collect','Einsammeln',!c.eggs))+
  footer(call('coop:pet',c.pet?'Gestreichelt':'Streicheln',c.pet,'secondary')+link('supply','Zum Hofbedarf'))
}
function finances(l){
 return all(l.income,(k,n)=>metric(esc(k),'<span class="plus">+'+fmt(n)+'</span>'))+all(l.expense,(k,n)=>n?metric(esc(k),'<span class="minus">−'+fmt(n)+'</span>'):'')
}
function evening(s,u,page){
 if(page==='end'){
  const n=needs(s),t=totals(s.log),batch=s.kitchen.find(j=>j.left)
  return title('Tag '+s.day+' abschließen?')+
   summary([['Erntereif',n.ripe],['Trocken',n.dry],['Ergebnis',coin(t.profit)]])+
   note('Reife Früchte bleiben am Strauch oder im Beet. Versorgte Pflanzen wachsen um eine Stufe. Trockene Pflanzen warten auf Wasser.')+
   (n.dry?line('water',txt('Noch '+n.dry+' trockene Beete','Du kannst sie vor dem Schlafengehen gießen.'),call('tool:water','Gießen',false,'secondary')):'')+
   (!s.chickens.fed?line('hen',txt('Die Hennen haben Hunger','Ohne Futter gibt es morgen keine Eier.'),link('coop','Zum Stall')):'')+
   (batch?line(batch.k,txt('Küche · '+RECIPES[batch.k].name,batch.left===1?'Morgen ist ein Glas fertig.':'Noch '+batch.left+' Nächte bis zur Abholung.'),link('kitchen','Zur Küche')):'')+
   line(s.forecast,txt('Wetter morgen · '+WEATHER[s.forecast],'Der nächste Tag beginnt um 07:00 Uhr.'))+
   footer(call('close','Weiterspielen',false,'secondary')+call('finish',icon('moon')+' Tag abschließen'))
 }
 const r=s.reports.find(l=>l.day===u.report)||s.reports.at(-1),l=r.log
 const diffs=Object.entries(r.delta).filter(([,n])=>n)
 return title('Tag '+r.day+' · '+SEASONS[r.season]+' im Jahr '+r.year)+
  summary([['Einnahmen',coin(r.plus)],['Ausgaben',coin(r.minus)],['Ergebnis',coin(r.profit)],['Kontostand',coin(r.money)]])+
  finances(l)+title('Vom Hof')+'<div class="reportrow">Geerntet und gesammelt<div class="tags">'+listNames(l.harvest)+'</div></div><div class="reportrow">Verkauft und geliefert<div class="tags">'+listNames(l.sales)+'</div></div>'+
  (Object.keys(l.made).length?'<div class="reportrow">In der Küche fertig<div class="tags">'+listNames(l.made)+'</div></div>':'')+
  metric('Qualität der Ernte',l.grades.map((n,i)=>n+' × '+grades(i)).join(' '))+
  metric('Pflanzen gewachsen',l.grown)+metric('Neue Eier',l.eggs)+metric('Rucksack und Lager',r.used+' / '+r.capacity)+metric('Gesundheit · Beliebtheit · Wissen',[r.health,r.fame,r.xp].join(' · '))+
  (diffs.length?title('Neue Marktpreise · Änderung pro Stück')+'<div class="tags">'+diffs.map(([k,n])=>'<span class="label '+(n>0?'plus':'minus')+'">'+art(k)+signed(n)+'</span>').join('')+'</div>':'')+
  l.events.map(note).join('')+(u.report?footer(link('finance','Zurück zu Finanzen')):footer(call('close','Tag '+s.day+' beginnen '+icon('arrow'))))
}
function rules(s,u,page,slots){
 if(page==='help')return title('Dein erster Morgen')+
  line('hand',txt('1 · Pflücken und verkaufen','Klicke mit der Hand auf reife Radieschen. Öffne den Markt und wähle „Verkaufen“. Für eine Lieferung kannst du unter „Aufträge“ die Waren direkt abgeben.'))+
  line('hoe',txt('2 · Beet anlegen','Nimm die Hacke und klicke auf eine freie Wiese. Ziehe eine Reihe oder drehe das Beet mit R um 45 Grad. Mit G platzierst du es frei. Der Pfeil klappt die Auswahl ein. Wähle das Werkzeug erneut, um sie wieder zu öffnen. Platziere Deko mit „Bauen“. Mit dem Spaten entfernst du leere Beete und Deko.'))+
  line('seed',txt('3 · Säen und pflegen','Wähle unter Saatgut eine Sorte und klicke ins leere Beet. Ziehe über mehrere Felder, um sie der Reihe nach zu bearbeiten. Mit Kompost und wechselnden Pflanzenfamilien steigt die Qualität. Unkraut mit der Hand entfernen.'))+
  line('water',txt('4 · Gießen und wachsen lassen','Ein Tropfen bedeutet Durst. Gieße deine Pflanzen, bevor du den Tag beendest. Die Gießkanne ist immer gefüllt. Wasser, Ernte und Futter zählen nur pro Spieltag.'))+
  line('build',txt('5 · Flächen gestalten','F schaltet bei Hacke und Bauen zwischen Reihe und Fläche um. V startet das Versetzen. Tippe ein Objekt an oder ziehe einen Rahmen über die Mittelpunkte. Tippe dann auf das Ziel für das erste Objekt. Rot bedeutet, dass die Gruppe dort keinen Platz hat.'))+
  line('sprout',txt('6 · Den Boden prüfen','N öffnet die Bodenkarte. Sie zeigt Wasser in Prozent, den niedrigsten Nährstoff oder die nächste Sorte. Klicke ein Beet an, um eine Sorte vorzumerken. Ein Familienwechsel lohnt sich.'))+
  line('kitchen',txt('7 · Einkochen','Drücke K und richte die Küche ein. Aus drei Tomaten machst du Soße, aus zwei Erdbeeren Konfitüre. Wähle eine Qualitätsstufe. Hole das Glas nach dem Kochen ab und verkaufe es am Markt.'))+
  title('Bedienung')+
  [['Laufen','Klick auf den Boden · WASD · Pfeiltasten'],['Kamera bewegen','Rechts ziehen · mit der Hand auf Wiese ziehen'],['Zoom und Mitte','Mausrad · + / − · C'],['Werkzeuge','1 bis 8 · R dreht · Strg + Z macht Bau rückgängig'],['Fläche und Versetzen','F · V · Pfeile und Eingabetaste zum Platzieren'],['Bodenkarte und Küche','N · K'],['Lager, Aufträge, Tagesabschluss','L · O · E'],['Pause und Tempo','Leertaste · T'],['Rucksack, Markt, Hofbuch','I · M · B'],['Hilfe, Speichern, Fotomodus','H · F2 · P'],['Abbrechen','Esc oder Rechtsklick']].map(([a,b])=>metric(a,b)).join('')+
  note('Auf kleinen Bildschirmen hilft das Querformat. Der aktive Hof wird automatisch gespeichert. Exportiere unter „Spielstände“ eine Kopie, bevor du die Datei verschiebst oder den Browser wechselst.')+
  '<p class="endmark">Bloom &amp; Prosper – Deine Welt, dein Hof · '+VERSION+'</p>'
 if(page==='saves'){
  return note(u.storageError?'Dieser Browser kann gerade nicht lokal speichern. Sichere deinen Hof über den JSON-Export.':'Der aktive Hof speichert automatisch. Für Gerätewechsel und als Sicherung kannst du deinen Spielstand als JSON-Datei exportieren.')+
   [1,2,3].map(i=>{
    const f=slots[i-1],on=u.slot===i,data=f?.state
    return line(on?'face':data?'book':'sprout',txt('Platz '+i+' · '+(on?esc(s.name):data?esc(data.name):f?.broken?'Nicht lesbar':'Frei'),on?'Aktiver Hof · Tag '+s.day:data?'Tag '+data.day+' · '+fmt(data.money)+' Münzen'+(f.recovered?' · Sicherung':''):'Ein neuer Hof beginnt mit 250 Münzen.'),
     (on?call('save','Speichern'):data?call('load:'+i,'Laden'):'')+call('new:'+i,'Neuer Hof',false,'secondary'))
   }).join('')+footer(call('export','JSON exportieren')+call('import','JSON importieren',false,'secondary'))+
   note('Eine importierte Datei wird vor dem Laden geprüft. Du wählst danach den Speicherplatz. Die vorherige Fassung jedes Platzes dient als automatische Reserve bei Lesefehlern.')
 }
 if(page==='confirm'){
  const p=u.pending
  if(p.type==='import')return title(esc(p.state.name)+' · Tag '+p.state.day)+note('Auf welchen Platz soll dieser Hof? Mit der Auswahl ersetzt du dessen bisherigen Inhalt.')+
   [1,2,3].map(i=>line('save',txt('Platz '+i,slots[i-1]?.state?esc(slots[i-1].state.name):'Frei'),call('commit:'+i,slots[i-1]?'Ersetzen':'Importieren'))).join('')+footer(link('saves','Abbrechen'))
  return title('Neuer Hof auf Platz '+p.slot)+note('Hier beginnt ein eigener Garten. Ein bestehender Hof auf diesem Platz wird dabei ersetzt.')+
   '<label class="find">Hofname<input id="newname" placeholder="Sonnenhof" maxlength="24"></label>'+footer(link('saves','Abbrechen')+call('commit:'+p.slot,'Neuen Hof beginnen'))
 }
 return '<div class="switches">'+all({sfx:'Arbeitsgeräusche',music:'Leise Hofmusik',motion:'Umgebungsanimationen',advisor:'Hofberater',market:'Dynamische Marktpreise',health:'Gesundheitsverbrauch',weeds:'Unkraut',nutrients:'Nährstoffe und Bodenerschöpfung',reserve:'Restfeuchte im Boden speichern',auto:'Tag automatisch um 23:59 beenden'},(k,label)=>
  '<label class="switch">'+label+'<input type="checkbox" data-option="'+k+'" '+(s.options[k]?'checked':'')+'></label>')+'</div>'+
  metric('Tage pro Jahreszeit','<select aria-label="Tage pro Jahreszeit" data-option="length">'+[7,14,28].map(n=>'<option '+(s.options.length===n?'selected':'')+'>'+n+'</option>').join('')+'</select>')+
  note('Ohne Restfeuchte braucht jede Wachstumsnacht neues Wasser. Ohne Nährstoffsimulation bleibt der Vorrat unverändert und Mangel hat keinen Einfluss auf die Qualität. Bei einer kürzeren Saison bleibt die Jahreszeit erhalten. Automatische Abschlüsse pausieren bei der Bilanz.')+
  footer(call('photo',icon('photo')+' Fotomodus',false,'secondary')+link('saves','Spielstände'))+
  '<p class="endmark">Bloom &amp; Prosper – Deine Welt, dein Hof · '+VERSION+'</p>'
}
export function htmlView(s,u,slots) {
 const page=u.page
 const [name,img]=pages[page]
 const tabs=groups.find(g=>g[page])
 const badge=k=>{
  const count=k==='kitchen'?s.kitchen.filter(j=>!j.left).length:k==='goals'?INTRO.filter(g=>!s.claimed.includes(g.id)&&s.stats[g.stat]>=g.need).length:k==='tasks'?s.orders.filter(o=>amount(s,o.k)>=o.n).length:0
  return count?' ('+count+')':''
 }
 let html
 if(['buy','sell','prices','supply'].includes(page))html=market(s,page)
 else if(page==='soil')html=soilView(s,u)
 else if(['seeds','storage','bag','kitchen'].includes(page))html=storage(s,page)
 else if(['tasks','goals'].includes(page))html=tasks(s,page)
 else if(['end','report'].includes(page))html=evening(s,u,page)
 else if(['settings','saves','help','confirm'].includes(page))html=rules(s,u,page,slots)
 else html=farm(s,page)
 return '<header>'+art(img)+'<h2 id="modalName">'+name+'</h2>'+coin(s.money)+button('close',icon('close'),'action x','Schließen')+'</header>'+
  (tabs?'<nav class="tabs">'+all(tabs,(k,v)=>button('open:'+k,v+badge(k),k===page?'current':''))+'</nav>':'')+
  '<div class="body">'+html+'</div>'
}
