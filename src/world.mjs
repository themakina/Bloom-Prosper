// Alle Positionen sind logische Weltkoordinaten, unabhängig vom Bildschirm.
export const W=1600
export const H=1000
export const DX=78
export const DY=58
export const clamp=(n,a,b)=>Math.max(a,Math.min(n,b))
export const distance=(a,b)=>Math.hypot((a.x-b.x)/DX,(a.y-b.y)/DY)
export function local(a,p) {
 const x=(p.x-a.x)/DX, y=(p.y-a.y)/DY
 return a.diag ? [(x+y)*Math.SQRT1_2,(y-x)*Math.SQRT1_2] : [x,y]
}
export function fromLocal(a,x,y){
 const [u,v]=a.diag ? [(x-y)*Math.SQRT1_2,(x+y)*Math.SQRT1_2] : [x,y]
 return {x:a.x+DX*u,y:a.y+DY*v,diag:a.diag}
}
export function snap(p,diag=false,anchor=null) {
 const a=anchor||{x:426,y:468,diag}
 const [x,y]=local(a,p)
 return fromLocal(a,Math.round(x),Math.round(y))
}
// Eine Reihe kann entlang beider Achsen oder der beiden Diagonalen gezogen werden.
export function row(start,end) {
 const [x,y]=local(start,end)
 const n=Math.max(Math.abs(x),Math.abs(y))
 if(n<.5)return [start]
 const step=v=>Math.abs(v)<n*.42?0:Math.sign(v)
 return Array.from({length:Math.min(32,Math.round(n)+1)},(_,i)=>fromLocal(start,i*step(x),i*step(y)))
}
export function covers(a,p,pad=.51){
 // Der innere Test der Wegsuche vermeidet kurzlebige Vektoren.
 const dx=Math.abs(p.x-a.x)
 if(!a.diag)return dx<pad*DX&&Math.abs(p.y-a.y)<pad*DY
 return dx/DX+Math.abs(p.y-a.y)/DY<pad*Math.SQRT2
}
export function overlap(a,b) {
 // Trennachsen beider Quadrate, in der ungestauchten Ebene.
 const half=!!a.diag===!!b.diag ? .988 : 1.19
 return covers(a,b,half)&&covers(b,a,half)
}
export function pathX(y){
 const line=[[330,811],[395,760],[450,741],[520,706],[610,771],[670,747],[760,710],[845,758]]
 for(let i=1;i<line.length;i++){
  const [a,b]=line[i-1],[c,d]=line[i]
  if(y<=c)return b+(d-b)*clamp((y-a)/(c-a),0,1)
 }
 return 758
}
export function onLawn(p) {
 const r=p.diag?1.32:1
 if(p.y<385+27*r||p.y>797-27*r||p.x<150+37*r||p.x>1348-37*r)return false
 if(Math.abs(p.x-pathX(p.y))<34+37*r)return false
 if(p.x>1148-35*r&&p.y>604-23*r&&p.y<704+24*r)return false
 if(p.y<434&&p.x<690)return false
 return true
}
export function locate(s,p) {
 return s.tiles.find(t=>covers(t,p))
}
export function spot(s,p) {
 if(!onLawn(p))return 'Wähle die freie Wiese neben dem Weg.'
 if(s.tiles.some(t=>overlap(t,p)))return 'Hier ist kein Platz mehr.'
 return ''
}
export function canWalk(p,obstacles=[]) {
 const {x,y}=p
 const lawn=y>=360&&y<=815&&x>151+(y>724?(y-724)*1.13:0)&&x<1352-(y>712?(y-712)*.56:0)
 const yard=(y>=324&&y<368&&x>=408&&x<=1370&&(x>625||y>341))||(x>785&&x<854&&y>=207&&y<326)
 const exit=x>692&&x<823&&y>=812&&y<947
 const dock=x>=1335&&x<1525&&y>=481&&y<520
 return (lawn||yard||exit||dock)&&!(x>1156&&x<1324&&y>602&&y<697)&&!obstacles.some(t=>covers(t,p,.43))
}
// A* dient der Klicksteuerung. Weiche Bodenflächen und Beete bleiben begehbar.
export function route(start,target,obstacles) {
 const step=18, key=(x,y)=>Math.round(x/step)+100*Math.round(y/step)
 const metric=(a,b)=>Math.hypot(a.x-b.x,a.y-b.y)
 const edge=(a,b)=>{
  const n=Math.ceil(metric(a,b)/7)
  for(let i=1;i<=n;i++)if(!canWalk({x:a.x+(b.x-a.x)*i/n,y:a.y+(b.y-a.y)*i/n},obstacles))return false
  return true
 }
 if(edge(start,target))return [target]
 const root={x:start.x,y:start.y,g:0,f:0}
 const open=[root],seen=new Map([[key(root.x,root.y),0]])
 let best=root
 while(open.length){
  let k=0
  for(let i=1;i<open.length;i++)if(open[i].f<open[k].f)k=i
  const p=open.splice(k,1)[0]
  if(p.g>seen.get(key(p.x,p.y)))continue
  if(metric(p,target)<metric(best,target))best=p
  if(metric(p,target)<=step*1.5&&edge(p,target)){best={...target,prev:p};break}
  if(metric(p,target)<step*.8)break
  for(let i=-1;i<=1;i++)for(let j=-1;j<=1;j++){
   if(!i&&!j)continue
   const x=p.x+i*step,y=p.y+j*step,g=p.g+step*(i&&j?1.414:1)
   const id=key(x,y)
   if((seen.get(id)??Infinity)<=g||!edge(p,{x,y}))continue
   seen.set(id,g)
   open.push({x,y,g,f:g+metric({x,y},target),prev:p})
  }
 }
 const result=[]
 while(best.prev){result.unshift({x:best.x,y:best.y});best=best.prev}
 return result
}

// Im lokalen Raster aufspannen. Die Schlangenlinie spart Laufwege.
export function rectangle(start,end){
 const [x,y]=local(start,end).map(Math.round)
 const w=Math.min(32,Math.abs(x)+1),h=Math.min(32,Math.abs(y)+1)
 const points=[]
 for(let j=0;j<h;j++)for(let i=0;i<w;i++){
  points.push(fromLocal(start,(j%2?w-1-i:i)*Math.sign(x),j*Math.sign(y)))
 }
 return points
}
export function inBox(tiles,a,b){
 return tiles.filter(t=>t.x>=Math.min(a.x,b.x)&&t.x<=Math.max(a.x,b.x)
  &&t.y>=Math.min(a.y,b.y)&&t.y<=Math.max(a.y,b.y))
}
