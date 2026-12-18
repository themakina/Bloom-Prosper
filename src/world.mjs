// Alle Positionen sind logische Weltkoordinaten, unabhängig vom Bildschirm.
export const W=1600  // ↳ Setzt W auf 1600
export const H=1000  // ↳ Setzt H auf 1000
export const DX=78  // ↳ Setzt DX auf 78
export const DY=58  // ↳ Setzt DY auf 58
export const clamp=(n,a,b)=>Math.max(a,Math.min(n,b))  // ↳ Setzt clamp auf (n,a,b)=>Math.max(a,Math.min(n,b))
export const distance=(a,b)=>Math.hypot((a.x-b.x)/DX,(a.y-b.y)/DY)  // ↳ Setzt distance auf (a,b)=>Math.hypot((a.x-b.x)/DX,(a.…
export function local(a,p) {  // ↳ Definiert die Funktion local
 const x=(p.x-a.x)/DX, y=(p.y-a.y)/DY  // ↳ Setzt x auf (p.x-a.x)/DX, y=(p.y-a.y)/DY
 return a.diag ? [(x+y)*Math.SQRT1_2,(y-x)*Math.SQRT1_2] : [x,y]  // ↳ Liefert a.diag ?…
}  // ↳ Ende von Block oder Ausdruck
export function fromLocal(a,x,y){  // ↳ Definiert die Funktion fromLocal
 const [u,v]=a.diag ? [(x-y)*Math.SQRT1_2,(x+y)*Math.SQRT1_2] : [x,y]  // ↳ Ergänzt den aktuellen Ausdruck um const [u,v]=a.diag ?…
 return {x:a.x+DX*u,y:a.y+DY*v,diag:a.diag}  // ↳ Liefert {x:a.x+DX*u,y:a.y+DY*v,diag:a.diag}
}  // ↳ Ende von Block oder Ausdruck
export function snap(p,diag=false,anchor=null) {  // ↳ Definiert die Funktion snap
 const a=anchor||{x:426,y:468,diag}  // ↳ Setzt a auf anchor||{x:426,y:468,diag}
 const [x,y]=local(a,p)  // ↳ Ergänzt den aktuellen Ausdruck um const [x,y]=local(a,p)
 return fromLocal(a,Math.round(x),Math.round(y))  // ↳ Liefert fromLocal(a,Math.round(x),Math.round(y))
}  // ↳ Ende von Block oder Ausdruck
// Eine Reihe kann entlang beider Achsen oder der beiden Diagonalen gezogen werden.
export function row(start,end) {  // ↳ Definiert die Funktion row
 const [x,y]=local(start,end)  // ↳ Ergänzt den aktuellen Ausdruck um const [x,y]=local(start,end)
 const n=Math.max(Math.abs(x),Math.abs(y))  // ↳ Setzt n auf Math.max(Math.abs(x),Math.abs(y))
 if(n<.5)return [start]  // ↳ Prüft die Bedingung (n<.5)return [start]
 const step=v=>Math.abs(v)<n*.42?0:Math.sign(v)  // ↳ Setzt step auf v=>Math.abs(v)<n*.42?0:Math.sign(v…
 return Array.from({length:Math.min(32,Math.round(n)+1)},(_,i)=>fromLocal(start,i*step(x),i*step(y)))  // ↳ Liefert Array.from({length:Math.min(32,Math.round(n)+1)}…
}  // ↳ Ende von Block oder Ausdruck
export function covers(a,p,pad=.51){  // ↳ Definiert die Funktion covers
 // Der innere Test der Wegsuche vermeidet kurzlebige Vektoren.
 const dx=Math.abs(p.x-a.x)  // ↳ Setzt dx auf Math.abs(p.x-a.x)
 if(!a.diag)return dx<pad*DX&&Math.abs(p.y-a.y)<pad*DY  // ↳ Prüft die Bedingung (!a.diag)return…
 return dx/DX+Math.abs(p.y-a.y)/DY<pad*Math.SQRT2  // ↳ Liefert dx/DX+Math.abs(p.y-a.y)/DY<pad*Math.SQRT2
}  // ↳ Ende von Block oder Ausdruck
export function overlap(a,b) {  // ↳ Definiert die Funktion overlap
 // Trennachsen beider Quadrate, in der ungestauchten Ebene.
 const half=!!a.diag===!!b.diag ? .988 : 1.19  // ↳ Setzt half auf !!a.diag===!!b.diag ? .988 : 1.19
 return covers(a,b,half)&&covers(b,a,half)  // ↳ Liefert covers(a,b,half)&&covers(b,a,half)
}  // ↳ Ende von Block oder Ausdruck
export function pathX(y){  // ↳ Definiert die Funktion pathX
 const line=[[330,811],[395,760],[450,741],[520,706],[610,771],[670,747],[760,710],[845,758]]  // ↳ Setzt line auf [[330,811],[395,760],[450,741],[52…
 for(let i=1;i<line.length;i++){  // ↳ Steuert die Schleife mit let i=1;i<line.length;i++)
  const [a,b]=line[i-1],[c,d]=line[i]  // ↳ Ergänzt den aktuellen Ausdruck um const [a,b]=line[i-1],[c,d]=line[i]
  if(y<=c)return b+(d-b)*clamp((y-a)/(c-a),0,1)  // ↳ Prüft die Bedingung (y<=c)return b+(d-b)*clamp((y-a)/(c-a),0,1)
 }  // ↳ Ende von Block oder Ausdruck
 return 758  // ↳ Liefert 758
}  // ↳ Ende von Block oder Ausdruck
export function onLawn(p) {  // ↳ Definiert die Funktion onLawn
 const r=p.diag?1.32:1  // ↳ Setzt r auf p.diag?1.32:1
 if(p.y<385+27*r||p.y>797-27*r||p.x<150+37*r||p.x>1348-37*r)return false  // ↳ Prüft die Bedingung (p.y<385+27*r||p.y>797-27*r||p.x<150+37*r||p.x>1…
 if(Math.abs(p.x-pathX(p.y))<34+37*r)return false  // ↳ Prüft die Bedingung (Math.abs(p.x-pathX(p.y))<34+37*r)return false
 if(p.x>1148-35*r&&p.y>604-23*r&&p.y<704+24*r)return false  // ↳ Prüft die Bedingung (p.x>1148-35*r&&p.y>604-23*r&&p.y<704+24*r)retur…
 if(p.y<434&&p.x<690)return false  // ↳ Prüft die Bedingung (p.y<434&&p.x<690)return false
 return true  // ↳ Liefert true
}  // ↳ Ende von Block oder Ausdruck
export function locate(s,p) {  // ↳ Definiert die Funktion locate
 return s.tiles.find(t=>covers(t,p))  // ↳ Liefert s.tiles.find(t=>covers(t,p))
}  // ↳ Ende von Block oder Ausdruck
export function spot(s,p) {  // ↳ Definiert die Funktion spot
 if(!onLawn(p))return 'Wähle die freie Wiese neben dem Weg.'  // ↳ Prüft die Bedingung (!onLawn(p))return 'Wähle die freie Wiese neben…
 if(s.tiles.some(t=>overlap(t,p)))return 'Hier ist kein Platz mehr.'  // ↳ Prüft die Bedingung (s.tiles.some(t=>overlap(t,p)))return 'Hier ist…
 return ''  // ↳ Liefert ''
}  // ↳ Ende von Block oder Ausdruck
export function canWalk(p,obstacles=[]) {  // ↳ Definiert die Funktion canWalk
 const {x,y}=p  // ↳ Ergänzt den aktuellen Ausdruck um const {x,y}=p
 const lawn=y>=360&&y<=815&&x>151+(y>724?(y-724)*1.13:0)&&x<1352-(y>712?(y-712)*.56:0)  // ↳ Setzt lawn auf y>=360&&y<=815&&x>151+(y>724?(y-72…
 const yard=(y>=324&&y<368&&x>=408&&x<=1370&&(x>625||y>341))||(x>785&&x<854&&y>=207&&y<326)  // ↳ Setzt yard auf (y>=324&&y<368&&x>=408&&x<=1370&&(…
 const exit=x>692&&x<823&&y>=812&&y<947  // ↳ Setzt exit auf x>692&&x<823&&y>=812&&y<947
 const dock=x>=1335&&x<1525&&y>=481&&y<520  // ↳ Setzt dock auf x>=1335&&x<1525&&y>=481&&y<520
 return (lawn||yard||exit||dock)&&!(x>1156&&x<1324&&y>602&&y<697)&&!obstacles.some(t=>covers(t,p,.43))  // ↳ Liefert (lawn||yard||exit||dock)&&!(x>1156&&x<1324&&y>60…
}  // ↳ Ende von Block oder Ausdruck
// A* dient der Klicksteuerung. Weiche Bodenflächen und Beete bleiben begehbar.
export function route(start,target,obstacles) {  // ↳ Definiert die Funktion route
 const step=18, key=(x,y)=>Math.round(x/step)+100*Math.round(y/step)  // ↳ Setzt step auf 18…
 const metric=(a,b)=>Math.hypot(a.x-b.x,a.y-b.y)  // ↳ Setzt metric auf (a,b)=>Math.hypot(a.x-b.x,a.y-b.y)
 const edge=(a,b)=>{  // ↳ Setzt edge auf (a,b)=>{
  const n=Math.ceil(metric(a,b)/7)  // ↳ Setzt n auf Math.ceil(metric(a,b)/7)
  for(let i=1;i<=n;i++)if(!canWalk({x:a.x+(b.x-a.x)*i/n,y:a.y+(b.y-a.y)*i/n},obstacles))return false  // ↳ Steuert die Schleife mit let…
  return true  // ↳ Liefert true
 }  // ↳ Ende von Block oder Ausdruck
 if(edge(start,target))return [target]  // ↳ Prüft die Bedingung (edge(start,target))return [target]
 const root={x:start.x,y:start.y,g:0,f:0}  // ↳ Setzt root auf {x:start.x,y:start.y,g:0,f:0}
 const open=[root],seen=new Map([[key(root.x,root.y),0]])  // ↳ Setzt open auf [root],seen=new…
 let best=root  // ↳ Setzt best auf root
 while(open.length){  // ↳ Steuert die Schleife mit open.length)
  let k=0  // ↳ Setzt k auf 0
  for(let i=1;i<open.length;i++)if(open[i].f<open[k].f)k=i  // ↳ Steuert die Schleife mit let…
  const p=open.splice(k,1)[0]  // ↳ Setzt p auf open.splice(k,1)[0]
  if(p.g>seen.get(key(p.x,p.y)))continue  // ↳ Prüft die Bedingung (p.g>seen.get(key(p.x,p.y)))continue
  if(metric(p,target)<metric(best,target))best=p  // ↳ Prüft die Bedingung (metric(p,target)<metric(best,target))best=p
  if(metric(p,target)<=step*1.5&&edge(p,target)){best={...target,prev:p};break}  // ↳ Prüft die Bedingung (metric(p,target)<=step*1.5&&edge(p,target)){bes…
  if(metric(p,target)<step*.8)break  // ↳ Prüft die Bedingung (metric(p,target)<step*.8)break
  for(let i=-1;i<=1;i++)for(let j=-1;j<=1;j++){  // ↳ Steuert die Schleife mit let i=-1;i<=1;i++)for(let j=-1;j<=1;j++)
   if(!i&&!j)continue  // ↳ Prüft die Bedingung (!i&&!j)continue
   const x=p.x+i*step,y=p.y+j*step,g=p.g+step*(i&&j?1.414:1)  // ↳ Setzt x auf p.x+i*step,y=p.y+j*step,g=p.g+step…
   const id=key(x,y)  // ↳ Setzt id auf key(x,y)
   if((seen.get(id)??Infinity)<=g||!edge(p,{x,y}))continue  // ↳ Prüft die Bedingung ((seen.get(id)??Infinity)<=g||!edge(p,{x,y}))con…
   seen.set(id,g)  // ↳ Ruft seen.set auf.
   open.push({x,y,g,f:g+metric({x,y},target),prev:p})  // ↳ Ruft open.push auf.
  }  // ↳ Ende von Block oder Ausdruck
 }  // ↳ Ende von Block oder Ausdruck
 const result=[]  // ↳ Setzt result auf []
 while(best.prev){result.unshift({x:best.x,y:best.y});best=best.prev}  // ↳ Steuert die Schleife mit best.prev){result.unshift({x:best.x,y:best.y});b…
 return result  // ↳ Liefert result
}  // ↳ Ende von Block oder Ausdruck

// Im lokalen Raster aufspannen. Die Schlangenlinie spart Laufwege.
export function rectangle(start,end){  // ↳ Definiert die Funktion rectangle
 const [x,y]=local(start,end).map(Math.round)  // ↳ Ergänzt den aktuellen Ausdruck um const…
 const w=Math.min(32,Math.abs(x)+1),h=Math.min(32,Math.abs(y)+1)  // ↳ Setzt w auf Math.min(32,Math.abs(x)+1),h=Math.…
 const points=[]  // ↳ Setzt points auf []
 for(let j=0;j<h;j++)for(let i=0;i<w;i++){  // ↳ Steuert die Schleife mit let j=0;j<h;j++)for(let i=0;i<w;i++)
  points.push(fromLocal(start,(j%2?w-1-i:i)*Math.sign(x),j*Math.sign(y)))  // ↳ Ruft points.push auf.
 }  // ↳ Ende von Block oder Ausdruck
 return points  // ↳ Liefert points
}  // ↳ Ende von Block oder Ausdruck
export function inBox(tiles,a,b){  // ↳ Definiert die Funktion inBox
 return tiles.filter(t=>t.x>=Math.min(a.x,b.x)&&t.x<=Math.max(a.x,b.x)  // ↳ Liefert tiles.filter(t=>t.x>=Math.min(a.x,b.x)&&t.x<=Mat…
  &&t.y>=Math.min(a.y,b.y)&&t.y<=Math.max(a.y,b.y))  // ↳ Ergänzt den aktuellen Ausdruck um &&t.y>=Math.min(a.y,b.y)&&t.y<=Math.…
}  // ↳ Ende von Block oder Ausdruck
