'use strict';
(()=>{
 const get=id=>document.getElementById('farm-'+id);
 const make=(type,value='',className='')=>{
   const el=document.createElement(type);
   if(className)el.className=className;
   if(value!=='')el.textContent=value;
   return el;
 };
 const {runs,fields,seeds,labels,notes,years}=JSON.parse(get('sample').textContent);
 const keys=Object.keys(fields);
 const col=Object.fromEntries(keys.map((k,i)=>[k,i]));
 const euros=new Intl.NumberFormat('de-DE',{style:'currency',currency:'EUR'});
 const num=new Intl.NumberFormat('de-DE',{maximumFractionDigits:2});
 function display(k,raw,signed=false){
   const [,unit,scale]=fields[k],n=Math.abs(raw)/scale;
   const sign=raw<0?'−':raw>0&&signed?'+':'';
   return sign+(unit==='€'?euros.format(n):num.format(n)+(unit?' '+unit:''));
 }
 const at=(t,world,mode)=>runs[t][world*labels.length+mode];
 function pick(k,max,initial=0) {
   const n=Number(get(k).value);
   return Number.isInteger(n)&&n>=0&&n<max?n:initial;
 }
 const changes=(t,s,a,b,k)=>at(t,s,b)[col[k]]-at(t,s,a)[col[k]];
 function draw(){
   const a=pick('a',labels.length),b=pick('b',labels.length,1);
   const t=pick('years',years.length),s=pick('seed',seeds.length);
   const base=at(t,s,a),alt=at(t,s,b);
   get('notes').replaceChildren(make('span','A · '+notes[a]),make('span','B · '+notes[b]));
   const kpis=[];
   for(const [k,name] of [['end','Kassenstand'],['Lost','Verdorben'],['metres','Zu Fuß']]){
     const card=make('div'),d=changes(t,s,a,b,k);
     card.append(make('span',name+' · B gegenüber A'),make('strong',display(k,d,true)),
       make('small','A  '+display(k,base[col[k]])),make('small','B  '+display(k,alt[col[k]])));
     kpis.push(card);
   }
   get('result').replaceChildren(...kpis);
   const positives=seeds.filter((_,w)=>changes(t,w,a,b,'end')>0).length;
   const ties=seeds.filter((_,w)=>changes(t,w,a,b,'end')===0).length;
   get('rank').textContent=a===b?'Gleiche Vorgehensweise auf beiden Höfen. Wähle einen anderen Vergleich, um Unterschiede zu sehen.':
     'Am Ende von Jahr '+years[t]+' hat Hof B in '+positives+' von '+seeds.length+' Welten mehr Geld als Hof A. In '+ties+' ist der Kassenstand gleich.';
   // Absolute cumulative amounts are often orders of magnitude apart. Show
   // exact signed totals and a common linear scale inside the selected range.
   const window=years.slice(0,t+1),diffs=window.map((_,i)=>changes(i,s,a,b,'end'));
   const max=Math.max(1,...diffs.map(Math.abs));
   const parts=[make('h3','Kassendifferenz seit Spielbeginn'),make('span','Links liegt Hof A vorn, rechts Hof B. Jede Zeile zeigt einen gemessenen Jahresabschluss.','series-caption')];
   for(const [i,year] of window.entries()){
     const d=diffs[i],row=make('div','','series-line');
     const track=make('div','','series-track'),bar=make('i','',d<0?'minus':'plus');
     bar.style.width=(Math.abs(d)/max*50)+'%';
     track.setAttribute('aria-hidden','true');track.append(bar);
     row.append(make('span','Jahr '+year),track,make('strong',display('end',d,true)));parts.push(row);
   }
   get('series').replaceChildren(...parts);
   const head=make('thead'),body=make('tbody'),titles=make('tr');
   for(const title of ['Seit Beginn','Hof A','Hof B','B gegenüber A']){
     const cell=make('th',title);cell.scope='col';titles.append(cell);
   }
   head.append(titles);
   for(const [i,k] of keys.entries()){
     const row=make('tr'),caption=make('th',fields[k][0]);caption.scope='row';
     row.append(caption,make('td',display(k,base[i])),make('td',display(k,alt[i])),
       make('td',display(k,alt[i]-base[i],true)));body.append(row);
   }
   get('rows').replaceChildren(head,body);
 }
 get('select').addEventListener('submit',event=>event.preventDefault());
 get('select').addEventListener('change',draw);
 draw();
 get('widget').hidden=false;
})();
