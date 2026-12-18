import {DECOR,BUILDINGS} from './data.mjs'  // ↳ Bindet {DECOR,BUILDINGS} from './data.mjs' ein.
import {W,H,DX,DY,clamp,locate,spot} from './world.mjs'  // ↳ Bindet {W,H,DX,DY,clamp,locate,spot} from './world.mjs' ein.
import {wet,ready,season} from './sim.mjs'  // ↳ Bindet {wet,ready,season} from './sim.mjs' ein.
import {moisture,ELEMENTS,waterNeed} from './soil.mjs'  // ↳ Bindet {moisture,ELEMENTS,waterNeed} from './soil.mjs' ein.
import {growSprites,growthArt} from './growth.mjs'  // ↳ Bindet {growSprites,growthArt} from './growth.mjs' ein.

export async function loadArt(files){  // ↳ Definiert die Funktion loadArt
 const art={}  // ↳ Setzt art auf {}
 await Promise.all(Object.entries(files).map(async ([name,url])=>{  // ↳ Ruft Promise.all auf.
  if(!url.startsWith('data:image/'))return  // ↳ Prüft die Bedingung (!url.startsWith('data:image/'))return
  const img=new Image()  // ↳ Setzt img auf new Image()
  img.src=url  // ↳ Setzt img.src auf url
  await img.decode()  // ↳ Ruft img.decode auf.
  art[name]=img  // ↳ Setzt art[name] auf img
 }))  // ↳ Ende von Block oder Ausdruck
 return art  // ↳ Liefert art
}  // ↳ Ende von Block oder Ausdruck
export class Camera{  // ↳ Definiert die Klasse Camera
 constructor(canvas){  // ↳ Ruft constructor auf.
  this.canvas=canvas  // ↳ Setzt this.canvas auf canvas
  this.zoom=1  // ↳ Setzt this.zoom auf 1
  this.x=800;this.y=500  // ↳ Setzt this.x auf 800;this.y=500
  this.resize()  // ↳ Ruft this.resize auf.
 }  // ↳ Ende von Block oder Ausdruck
 resize(){  // ↳ Ruft resize auf.
  this.w=this.canvas.clientWidth;this.h=this.canvas.clientHeight  // ↳ Setzt this.w auf this.canvas.clientWidth;this.h=thi…
  this.dpr=Math.min(2,window.devicePixelRatio||1)  // ↳ Setzt this.dpr auf Math.min(2,window.devicePixelRatio…
  this.canvas.width=this.w*this.dpr;this.canvas.height=this.h*this.dpr  // ↳ Setzt this.canvas.width auf this.w*this.dpr;this.canvas.height…
  this.base=Math.max(Math.min(this.w/W,this.h/740),this.h/H)  // ↳ Setzt this.base auf Math.max(Math.min(this.w/W,this.h/…
  this.adjust()  // ↳ Ruft this.adjust auf.
 }  // ↳ Ende von Block oder Ausdruck
 get z(){return this.base*this.zoom}  // ↳ Ergänzt den aktuellen Ausdruck um get z(){return this.base*this.zoom}
 adjust(){  // ↳ Ruft adjust auf.
  const cx=this.w/2/this.z,cy=this.h/2/this.z  // ↳ Setzt cx auf this.w/2/this.z,cy=this.h/2/this.z
  this.x=cx>=W/2?W/2:clamp(this.x,cx,W-cx)  // ↳ Setzt this.x auf cx>=W/2?W/2:clamp(this.x,cx,W-cx)
  this.y=cy>=H/2?H/2:clamp(this.y,cy,H-cy)  // ↳ Setzt this.y auf cy>=H/2?H/2:clamp(this.y,cy,H-cy)
 }  // ↳ Ende von Block oder Ausdruck
 world(x,y){return {x:this.x+(x-this.w/2)/this.z,y:this.y+(y-this.h/2)/this.z}}  // ↳ Ruft world auf.
 screen(p){return {x:(p.x-this.x)*this.z+this.w/2,y:(p.y-this.y)*this.z+this.h/2}}  // ↳ Ruft screen auf.
 reset(p){  // ↳ Ruft reset auf.
  this.zoom=1;this.x=this.w/this.h<1.28?p.x:800;this.y=500  // ↳ Setzt this.zoom auf 1;this.x=this.w/this.h<1.28?p.x:80…
  this.adjust()  // ↳ Ruft this.adjust auf.
 }  // ↳ Ende von Block oder Ausdruck
 pan(x,y){this.x-=x/this.z;this.y-=y/this.z;this.adjust()}  // ↳ Ruft pan auf.
 scale(f,x=this.w/2,y=this.h/2){  // ↳ Ruft scale auf.
  const before=this.world(x,y)  // ↳ Setzt before auf this.world(x,y)
  const min=Math.max(.56,Math.min(.9,this.w/(W*this.base),this.h/(H*this.base)))  // ↳ Setzt min auf Math.max(.56,Math.min(.9,this.w/(W…
  this.zoom=clamp(this.zoom*f,min,2.4)  // ↳ Setzt this.zoom auf clamp(this.zoom*f,min,2.4)
  const after=this.world(x,y)  // ↳ Setzt after auf this.world(x,y)
  this.x+=before.x-after.x;this.y+=before.y-after.y  // ↳ Aktualisiert this.x über += mit before.x-after.x;this.y+=before.y-after.y
  this.adjust()  // ↳ Ruft this.adjust auf.
 }  // ↳ Ende von Block oder Ausdruck
 follow(p,dt) {  // ↳ Ruft follow auf.
  const pos=this.screen(p)  // ↳ Setzt pos auf this.screen(p)
  const mx=Math.min(this.w*.30,185),my=Math.min(this.h*.32,161)  // ↳ Setzt mx auf Math.min(this.w*.30,185),my=Math.m…
  const f=1-Math.exp(-dt*12)  // ↳ Setzt f auf 1-Math.exp(-dt*12)
  this.pan((clamp(pos.x,mx,this.w-mx)-pos.x)*f,(clamp(pos.y,my,this.h-my)-pos.y)*f)  // ↳ Ruft this.pan auf.
 }  // ↳ Ende von Block oder Ausdruck
}  // ↳ Ende von Block oder Ausdruck
export function building(p){  // ↳ Definiert die Funktion building
 return Object.keys(BUILDINGS).find(k=>{  // ↳ Liefert Object.keys(BUILDINGS).find(k=>{
  const [x,y,a,b]=BUILDINGS[k].rect  // ↳ Ergänzt den aktuellen Ausdruck um const [x,y,a,b]=BUILDINGS[k].rect
  return p.x>=x&&p.y>=y&&p.x<=a&&p.y<=b  // ↳ Liefert p.x>=x&&p.y>=y&&p.x<=a&&p.y<=b
 })  // ↳ Ende von Block oder Ausdruck
}  // ↳ Ende von Block oder Ausdruck
export function atTile(s,p){  // ↳ Definiert die Funktion atTile
 const hit=locate(s,p)  // ↳ Setzt hit auf locate(s,p)
 if(hit)return hit  // ↳ Prüft die Bedingung (hit)return hit
 return s.tiles.filter(t=>(t.crop||DECOR[t.kind])&&Math.abs(t.x-p.x)<30&&p.y<t.y&&t.y-p.y<(DECOR[t.kind]?.h||62)-8).sort((a,b)=>a.y-b.y)[0]  // ↳ Liefert s.tiles.filter(t=>(t.crop||DECOR[t.kind])&&Math.…
}  // ↳ Ende von Block oder Ausdruck
function sparkle(c,x,y,size,color){  // ↳ Definiert die Funktion sparkle
 c.fillStyle=color;c.beginPath()  // ↳ Setzt c.fillStyle auf color;c.beginPath()
 c.moveTo(x,y-size)  // ↳ Ruft c.moveTo auf.
 c.quadraticCurveTo(x,y,x+size*.7,y)  // ↳ Ruft c.quadraticCurveTo auf.
 c.quadraticCurveTo(x,y,x,y+size)  // ↳ Ruft c.quadraticCurveTo auf.
 c.quadraticCurveTo(x,y,x-size*.7,y)  // ↳ Ruft c.quadraticCurveTo auf.
 c.quadraticCurveTo(x,y,x,y-size);c.fill()  // ↳ Ruft c.quadraticCurveTo auf.
}  // ↳ Ende von sparkle
function shadow(c,x,y,w,h,alpha=.29){  // ↳ Definiert die Funktion shadow
 c.save();c.translate(x,y);c.scale(w,h)  // ↳ Ruft c.save auf.
 const g=c.createRadialGradient(0,0,.1,0,0,1)  // ↳ Setzt g auf c.createRadialGradient(0,0,.1,0,0…
 g.addColorStop(0,'rgba(40,29,9,'+alpha+')');g.addColorStop(1,'rgba(37,39,12,0)')  // ↳ Ruft g.addColorStop auf.
 c.fillStyle=g;c.fillRect(-1,-1,2,2);c.restore()  // ↳ Setzt c.fillStyle auf g;c.fillRect(-1,-1,2,2);c.restore(…
}  // ↳ Ende von shadow
function draw(c,img,x,y,w,h,flip=false){  // ↳ Definiert die Funktion draw
 if(flip){c.save();c.translate(x,y);c.scale(-1,1);c.drawImage(img,-w/2,-h,w,h);c.restore()}  // ↳ Prüft die Bedingung (flip){c.save();c.translate(x,y);c.scale(-1,1);c…
 else c.drawImage(img,x-w/2,y-h,w,h)  // ↳ Verarbeitet den übrigen Fall.
}  // ↳ Ende von draw
function onGrid(c,t,fn){  // ↳ Definiert die Funktion onGrid
 c.save();c.translate(t.x,t.y);c.scale(DX,DY);if(t.diag)c.rotate(Math.PI/4)  // ↳ Ruft c.save auf.
 fn();c.restore()  // ↳ Ruft fn auf.
}  // ↳ Ende von onGrid
function patch(c,t,bad=false,fill=true){  // ↳ Definiert die Funktion patch
 c.save();c.translate(t.x,t.y);c.scale(1,DY/DX)  // ↳ Ruft c.save auf.
 if(t.diag)c.rotate(Math.PI/4)  // ↳ Prüft die Bedingung (t.diag)c.rotate(Math.PI/4)
 c.beginPath();c.roundRect(-38,-38,76,76,10)  // ↳ Ruft c.beginPath auf.
 if(fill){c.fillStyle=bad?'#ff785f70':'#fff9a649';c.fill()}  // ↳ Prüft die Bedingung (fill){c.fillStyle=bad?'#ff785f70':'#fff9a649';c…
 c.lineWidth=4;c.strokeStyle=bad?'#fa533a':'#fffce2';c.stroke()  // ↳ Setzt c.lineWidth auf 4;c.strokeStyle=bad?'#fa533a':'#ff…
 c.lineWidth=1.5;c.strokeStyle=bad?'#a52922':'#377331';c.stroke();c.restore()  // ↳ Setzt c.lineWidth auf 1.5;c.strokeStyle=bad?'#a52922':'#…
}  // ↳ Ende von patch
function drop(c,x,y){  // ↳ Definiert die Funktion drop
 c.save();c.translate(x,y)  // ↳ Ruft c.save auf.
 c.beginPath();c.moveTo(0,-11);c.bezierCurveTo(3,-5,9,0,7,5);c.bezierCurveTo(5,13,-8,11,-7,3);c.quadraticCurveTo(-7,0,0,-11)  // ↳ Ruft c.beginPath auf.
 c.strokeStyle='#fff9d8';c.lineWidth=3;c.stroke()  // ↳ Setzt c.strokeStyle auf '#fff9d8';c.lineWidth=3;c.stroke()
 c.fillStyle='#39a9df';c.fill()  // ↳ Setzt c.fillStyle auf '#39a9df';c.fill()
 c.fillStyle='white';c.beginPath();c.ellipse(-3,3,1.5,2.5,.4,0,7);c.fill()  // ↳ Setzt c.fillStyle auf 'white';c.beginPath();c.ellipse(-3…
 c.restore()  // ↳ Ruft c.restore auf.
}  // ↳ Ende von drop
function butterfly(c,x,y,t,hue){  // ↳ Definiert die Funktion butterfly
 c.save();c.translate(x,y);c.rotate(Math.sin(2*t)*.55+.45)  // ↳ Ruft c.save auf.
 c.scale(.27+Math.abs(Math.cos(t*10))*.72,1)  // ↳ Ruft c.scale auf.
 c.fillStyle=hue;c.strokeStyle='#734228';c.lineWidth=1.6  // ↳ Setzt c.fillStyle auf hue;c.strokeStyle='#734228';c.line…
 for(const sign of [-1,1]){  // ↳ Steuert die Schleife mit const sign of [-1,1])
  c.beginPath();c.ellipse(sign*6,-3,6,9,sign*.67,0,7);c.ellipse(sign*4,5,4,5,sign*.22,0,7);c.fill();c.stroke()  // ↳ Ruft c.beginPath auf.
  c.fillStyle='#fff9bf';c.beginPath();c.arc(sign*8,-7,2,0,7);c.fill();c.fillStyle=hue  // ↳ Setzt c.fillStyle auf '#fff9bf';c.beginPath();c.arc(sign…
 }  // ↳ Ende von butterfly
 c.fillStyle='#553421';c.fillRect(-1,-4,2,12);c.restore()  // ↳ Setzt c.fillStyle auf '#553421';c.fillRect(-1,-4,2,12);c…
}  // ↳ Ende von butterfly
export class Painter{  // ↳ Definiert die Klasse Painter
 constructor(canvas,art){  // ↳ Ruft constructor auf.
  this.c=canvas.getContext('2d',{alpha:true});this.a=art  // ↳ Setzt this.c auf canvas.getContext('2d',{alpha:true…
  growSprites(art)  // ↳ Ruft growSprites auf.
  this.cam=new Camera(canvas)  // ↳ Setzt this.cam auf new Camera(canvas)
  this.fx=[];this.time=0  // ↳ Setzt this.fx auf [];this.time=0
  this.floor=document.createElement('canvas')  // ↳ Setzt this.floor auf document.createElement('canvas')
  this.floor.width=W*1.25;this.floor.height=H*1.25  // ↳ Setzt this.floor.width auf W*1.25;this.floor.height=H*1.25
  this.dirty=true  // ↳ Setzt this.dirty auf true
 }  // ↳ Ende von butterfly
 onAnimal(p){  // ↳ Ruft onAnimal auf.
  return this.animals?.some(([,x,y,w,h])=>Math.abs(p.x-x)<w/2&&p.y<=y&&p.y>y-h)  // ↳ Liefert this.animals?.some(([,x,y,w,h])=>Math.abs(p.x-x)…
 }  // ↳ Ende von butterfly
 pop(p,text,icon,tone){  // ↳ Ruft pop auf.
  this.fx.push({x:p.x,y:p.y,text,icon,tone,age:0})  // ↳ Ruft this.fx.push auf.
 }  // ↳ Ende von butterfly
 soil(s){  // ↳ Ruft soil auf.
  const c=this.floor.getContext('2d'),a=this.a  // ↳ Setzt c auf this.floor.getContext('2d'),a=this…
  c.setTransform(1.25,0,0,1.25,0,0)  // ↳ Ruft c.setTransform auf.
  c.clearRect(0,0,W,H)  // ↳ Ruft c.clearRect auf.
  const beds=s.tiles.filter(t=>t.kind==='bed')  // ↳ Setzt beds auf s.tiles.filter(t=>t.kind==='bed')
  for(const t of beds){  // ↳ Steuert die Schleife mit const t of beds)
   onGrid(c,t,()=>{  // ↳ Ruft onGrid auf.
    c.fillStyle='#48300e79'  // ↳ Setzt c.fillStyle auf '#48300e79'
    c.beginPath();c.roundRect(-.53,-.42,1.09,1.05,.17);c.fill()  // ↳ Ruft c.beginPath auf.
    c.fillStyle='#71391d';c.beginPath();c.roundRect(-.485,-.448,.985,1.018,.13);c.fill()  // ↳ Setzt c.fillStyle auf '#71391d';c.beginPath();c.roundRec…
   })  // ↳ Ende von butterfly
  }  // ↳ Ende von butterfly
  for(const t of beds.sort((a,b)=>a.y-b.y)){  // ↳ Steuert die Schleife mit const t of beds.sort((a,b)=>a.y-b.y))
   onGrid(c,t,()=>{  // ↳ Ruft onGrid auf.
    c.drawImage(a.earth,-.567,-.574,1.14,1.12)  // ↳ Ruft c.drawImage auf.
    if(wet(s,t)){  // ↳ Prüft die Bedingung (wet(s,t))
     c.fillStyle='#3015275c';c.beginPath();c.roundRect(-.504,-.51,1.01,1.03,.12);c.fill()  // ↳ Setzt c.fillStyle auf '#3015275c';c.beginPath();c.roundR…
    }  // ↳ Ende von butterfly
   })  // ↳ Ende von butterfly
   if(t.feed)for(let i=0;i<6;i++){  // ↳ Prüft die Bedingung (t.feed)for(let i=0;i<6;i++)
    c.fillStyle=i%2?'#fabe4d':'#fff5b0'  // ↳ Setzt c.fillStyle auf i%2?'#fabe4d':'#fff5b0'
    c.beginPath();c.arc(t.x-27+Math.sin(i*2.7)*7,t.y+14+Math.cos(i)*6,2,0,7);c.fill()  // ↳ Ruft c.beginPath auf.
   }  // ↳ Ende von butterfly
  }  // ↳ Ende von butterfly
  for(const t of s.tiles.filter(t=>t.kind==='stone')){  // ↳ Steuert die Schleife mit const t of s.tiles.filter(t=>t.kind==='stone'))
   onGrid(c,t,()=>c.drawImage(a.stone,-.55,-.49,1.1,.98))  // ↳ Ruft onGrid auf.
  }  // ↳ Ende von butterfly
  this.dirty=false  // ↳ Setzt this.dirty auf false
 }  // ↳ Ende von butterfly
 render(s,ui,dt){  // ↳ Ruft render auf.
  const c=this.c,cam=this.cam,a=this.a,z=cam.z  // ↳ Setzt c auf this.c,cam=this.cam,a=this.a,z=cam…
  if(s.options.motion&&!ui.paused)this.time+=dt  // ↳ Prüft die Bedingung (s.options.motion&&!ui.paused)this.time+=dt
  const time=this.time  // ↳ Setzt time auf this.time
  const d=cam.dpr,p=s.player  // ↳ Setzt d auf cam.dpr,p=s.player
  c.setTransform(d,0,0,d,0,0)  // ↳ Ruft c.setTransform auf.
  c.clearRect(0,0,cam.w,cam.h)  // ↳ Ruft c.clearRect auf.
  c.save()  // ↳ Ruft c.save auf.
  c.translate(cam.w/2,cam.h/2);c.scale(z,z);c.translate(-cam.x,-cam.y)  // ↳ Ruft c.translate auf.
  c.beginPath();c.rect(0,0,W,H);c.clip()  // ↳ Ruft c.beginPath auf.
  c.drawImage(a.hof,0,0,W,H)  // ↳ Ruft c.drawImage auf.
  if(season(s)){  // ↳ Prüft die Bedingung (season(s))
   c.save();c.globalCompositeOperation='source-atop'  // ↳ Ruft c.save auf.
   c.fillStyle=['','#ff902418','#c95d153e','#d1e8ff74'][season(s)];c.fillRect(0,0,W,H);c.restore()  // ↳ Setzt c.fillStyle auf ['','#ff902418','#c95d153e','#d1e8…
  }  // ↳ Ende von butterfly
  // Lichtreflexe im Bach.
  for(let i=0;i<14;i++){  // ↳ Steuert die Schleife mit let i=0;i<14;i++)
   const x=1450+(i*137)%147+Math.sin(time+i)*9,y=331+(i*47)%352  // ↳ Setzt x auf 1450+(i*137)%147+Math.sin(time+i)*…
   if((y>461&&y<551)||(x<1500&&y<404))continue  // ↳ Prüft die Bedingung ((y>461&&y<551)||(x<1500&&y<404))continue
   sparkle(c,x,y,Math.max(0,Math.sin(time*2.2+i*43))*7,'#ffffe8')  // ↳ Ruft sparkle auf.
  }  // ↳ Ende von butterfly
  if(this.dirty)this.soil(s)  // ↳ Prüft die Bedingung (this.dirty)this.soil(s)
  c.drawImage(this.floor,0,0,W,H)  // ↳ Ruft c.drawImage auf.
  const under=ui.preview||[]  // ↳ Setzt under auf ui.preview||[]
  for(const job of ui.photo?[]:ui.jobs){  // ↳ Steuert die Schleife mit const job of ui.photo?[]:ui.jobs)
   if(job.point)patch(c,job.point,false,false)  // ↳ Prüft die Bedingung (job.point)patch(c,job.point,false,false)
  }  // ↳ Ende von butterfly
  if(ui.target&&!ui.photo) {  // ↳ Prüft die Bedingung (ui.target&&!ui.photo)
   c.strokeStyle='#fffbe7';c.lineWidth=3  // ↳ Setzt c.strokeStyle auf '#fffbe7';c.lineWidth=3
   c.beginPath();c.ellipse(ui.target.x,ui.target.y,16+3*Math.sin(time*6),8,0,0,7);c.stroke()  // ↳ Ruft c.beginPath auf.
  }  // ↳ Ende von butterfly
  const sprites=[]  // ↳ Setzt sprites auf []
  const later=(y,paint)=>sprites.push({y,paint})  // ↳ Setzt later auf (y,paint)=>sprites.push({y,paint})
  for(const t of s.tiles){  // ↳ Steuert die Schleife mit const t of s.tiles)
   const {x,y,kind}=t  // ↳ Ergänzt butterfly um const {x,y,kind}=t
   if(kind==='bed'){  // ↳ Prüft die Bedingung (kind==='bed')
    if(t.crop)later(y+9,()=>{  // ↳ Prüft die Bedingung (t.crop)later(y+9,()=>
     const [im,w,h]=growthArt(t)  // ↳ Ergänzt butterfly um const [im,w,h]=growthArt(t)
     const off=ready(t)?Math.sin(time*1.8+t.id)*1.1:0  // ↳ Setzt off auf ready(t)?Math.sin(time*1.8+t.id)*1…
     shadow(c,x+3,y+8,w*.64,w*.28,.42)  // ↳ Ruft shadow auf.
     draw(c,a[im],x+off,y+16,w,h)  // ↳ Ruft draw auf.
     if(t.weed){draw(c,a.weed,x+22,y+21,39,40)}  // ↳ Prüft die Bedingung (t.weed){draw(c,a.weed,x+22,y+21,39,40)}
     if(ready(t)){  // ↳ Prüft die Bedingung (ready(t))
      const f=Math.sin(time*2.6+t.id*3.5)  // ↳ Setzt f auf Math.sin(time*2.6+t.id*3.5)
      if(f>0){sparkle(c,x+21,y-37,10*f,'#fff180');sparkle(c,x+21,y-37,6*f,'#fffef3')}  // ↳ Prüft die Bedingung (f>0){sparkle(c,x+21,y-37,10*f,'#fff180');sparkl…
     }else if(!wet(s,t))drop(c,x+20,y-29+Math.sin(time*3+t.id)*2)  // ↳ Wechselt zum Alternativzweig.
    })  // ↳ Ende von butterfly
   }else if(kind!=='stone'){  // ↳ Wechselt zum Alternativzweig.
    const o=DECOR[kind]  // ↳ Setzt o auf DECOR[kind]
    later(y+12,()=>{  // ↳ Ruft later auf.
     shadow(c,x+4,y+12,o.w*.72,21)  // ↳ Ruft shadow auf.
     c.save();c.translate(x,y+15)  // ↳ Ruft c.save auf.
     if(t.diag&&kind==='fence')c.transform(.74,.52,0,1,0,0)  // ↳ Prüft die Bedingung (t.diag&&kind==='fence')c.transform(.74,.52,0,1…
     draw(c,a[kind],0,0,o.w,o.h,t.diag)  // ↳ Ruft draw auf.
     c.restore()  // ↳ Ruft c.restore auf.
     if(kind==='sprinkler'){  // ↳ Prüft die Bedingung (kind==='sprinkler')
      for(let j=0;j<4;j++){  // ↳ Steuert die Schleife mit let j=0;j<4;j++)
       const phase=(time+j*.25)%1  // ↳ Setzt phase auf (time+j*.25)%1
       sparkle(c,x+Math.cos(time+j*3)*phase*76,y-35-Math.sin(phase*Math.PI)*29+phase*37,4,'#caf8ff')  // ↳ Ruft sparkle auf.
      }  // ↳ Ende von butterfly
     }  // ↳ Ende von butterfly
    })  // ↳ Ende von butterfly
   }  // ↳ Ende von butterfly
  }  // ↳ Ende von butterfly
  later(680,()=>{  // ↳ Ruft later auf.
   shadow(c,1243,663,120,56,.36);draw(c,a.coop,1240,692,155,168)  // ↳ Ruft shadow auf.
  })  // ↳ Ende von butterfly
  later(362,()=>{shadow(c,566,356,46,16);draw(c,a.cat,566,361,72,48)})  // ↳ Ruft later auf.
  const animals=[  // ↳ Setzt animals auf [
   ['hen',995+Math.sin(time*.49)*57,653+Math.sin(time*.87)*19,62,62,Math.cos(time*.49)<0],  // ↳ Ergänzt butterfly um ['hen',995+Math.sin(time*.49)*57,653…
   ['brown',1071+Math.sin(time*.43+1.6)*39,703+Math.cos(time*.55)*15,59,63,Math.cos(time*.43+1.6)>0],  // ↳ Ergänzt butterfly um ['brown',1071+Math.sin(time*.43+1.6)…
   ['chick',957+Math.sin(time*.49-.4)*58,684+Math.sin(time*.87-.2)*18,34,32,Math.cos(time*.49-.4)<0]  // ↳ Ergänzt butterfly um ['chick',957+Math.sin(time*.49-.4)*5…
  ]  // ↳ Ende von butterfly
  this.animals=animals  // ↳ Setzt this.animals auf animals
  for(let i=0;i<animals.length;i++){  // ↳ Steuert die Schleife mit let i=0;i<animals.length;i++)
   const [key,x,y,w,h,flip]=animals[i],peck=!i&&Math.sin(time*1.5)>.67  // ↳ Ergänzt butterfly um const…
   later(y,()=>{  // ↳ Ruft later auf.
    shadow(c,x+3,y,38,12)  // ↳ Ruft shadow auf.
    draw(c,a[peck?'peck':key],x,y-Math.abs(Math.sin(time*6+i))*2,w,peck?h*.85:h,flip)  // ↳ Ruft draw auf.
   })  // ↳ Ende von butterfly
  }  // ↳ Ende von butterfly
  later(p.y,()=>{  // ↳ Ruft later auf.
   const walking=ui.walking,acting=ui.work>0  // ↳ Setzt walking auf ui.walking,acting=ui.work>0
   const frame=acting?3:walking?[1,0,2,0][Math.floor(ui.stride/15)%4]:0  // ↳ Setzt frame auf acting?3:walking?[1,0,2,0][Math.fl…
   const size=139  // ↳ Setzt size auf 139
   shadow(c,p.x+4,p.y,size*.39,17,.4)  // ↳ Ruft shadow auf.
   const bounce=frame===1||frame===2?3:Math.sin(time*2)*.9  // ↳ Setzt bounce auf frame===1||frame===2?3:Math.sin(ti…
   draw(c,a['f'+(p.face*4+frame)],p.x,p.y+5-bounce,size,size,p.left)  // ↳ Ruft draw auf.
   if(acting&&ui.job){  // ↳ Prüft die Bedingung (acting&&ui.job)
    const j=ui.job,side=p.left?-1:1  // ↳ Setzt j auf ui.job,side=p.left?-1:1
    if(j.tool!=='hand'){  // ↳ Prüft die Bedingung (j.tool!=='hand')
     c.save();c.translate(p.x+side*43,p.y-29);c.rotate(side*(ui.work*2-.42))  // ↳ Ruft c.save auf.
     draw(c,a[j.tool],0,12,45,43,j.tool==='water'?!p.left:p.left)  // ↳ Ruft draw auf.
     c.restore()  // ↳ Ruft c.restore auf.
    }  // ↳ Ende von butterfly
   }  // ↳ Ende von butterfly
  })  // ↳ Ende von butterfly
  sprites.sort((a,b)=>a.y-b.y).forEach(o=>o.paint())  // ↳ Ruft sprites.sort auf.
  if(s.options.motion){  // ↳ Prüft die Bedingung (s.options.motion)
   for(let i=0;i<3;i++){  // ↳ Steuert die Schleife mit let i=0;i<3;i++)
    const x=[453,1170,282][i]+89*Math.sin(time*.48+i*14),y=[687,392,402][i]+22*Math.sin(time*1.04+i*2.1)+Math.sin(time*3)*6  // ↳ Setzt x auf [453,1170,282][i]+89*Math.sin(time…
    butterfly(c,x,y,time+13*i,['#ffa938','#ffdb5c','#fc88b3'][i])  // ↳ Ruft butterfly auf.
   }  // ↳ Ende von butterfly
   for(let i=0;i<21;i++){  // ↳ Steuert die Schleife mit let i=0;i<21;i++)
    const x=(i*313+time*19)%1600,y=245+(i*173+time*17+Math.sin(time+i)*8)%613  // ↳ Setzt x auf (i*313+time*19)%1600,y=245+(i*173+…
    c.fillStyle=i%3?'#fffbd49e':'#ffe6e4cc'  // ↳ Setzt c.fillStyle auf i%3?'#fffbd49e':'#ffe6e4cc'
    c.beginPath();c.ellipse(x,y,i%3?1.7:4,1.8,time*.75+i,0,7);c.fill()  // ↳ Ruft c.beginPath auf.
   }  // ↳ Ende von butterfly
  }  // ↳ Ende von butterfly
  this.weather(s,time)  // ↳ Ruft this.weather auf.
  if(ui.hover&&!under.length&&!ui.photo){  // ↳ Prüft die Bedingung (ui.hover&&!under.length&&!ui.photo)
   const t=atTile(s,ui.hover)  // ↳ Setzt t auf atTile(s,ui.hover)
   if(t)patch(c,t,false,false)  // ↳ Prüft die Bedingung (t)patch(c,t,false,false)
  }  // ↳ Ende von butterfly
  for(const pos of under){  // ↳ Steuert die Schleife mit const pos of under)
   const bad=pos.bad??(!!spot(s,pos)||(ui.tool==='build'&&DECOR[ui.build].cost>s.money))  // ↳ Setzt bad auf pos.bad??(!!spot(s,pos)||(ui.tool=…
   patch(c,pos,bad)  // ↳ Ruft patch auf.
   c.globalAlpha=.68  // ↳ Setzt c.globalAlpha auf .68
   const kind=ui.build,o=DECOR[kind]  // ↳ Setzt kind auf ui.build,o=DECOR[kind]
   if(ui.tool==='build'){  // ↳ Prüft die Bedingung (ui.tool==='build')
    draw(c,a[kind],pos.x,pos.y+13,o.w,o.h,pos.diag)  // ↳ Ruft draw auf.
    if(kind==='sprinkler'){  // ↳ Prüft die Bedingung (kind==='sprinkler')
     c.beginPath();c.ellipse(pos.x,pos.y,DX*1.55,DY*1.55,0,0,7)  // ↳ Ruft c.beginPath auf.
     c.fillStyle='#50bdea4a';c.fill();c.strokeStyle='#ccffff';c.stroke()  // ↳ Setzt c.fillStyle auf '#50bdea4a';c.fill();c.strokeStyle…
    }  // ↳ Ende von butterfly
   }else onGrid(c,pos,()=>c.drawImage(a.earth,-.5,-.5,1,1))  // ↳ Wechselt zum Alternativzweig.
   c.globalAlpha=1  // ↳ Setzt c.globalAlpha auf 1
  }  // ↳ Ende von butterfly
  if(!ui.photo){  // ↳ Prüft die Bedingung (!ui.photo)
   if(ui.tool==='relocate')this.movePreview(ui)  // ↳ Prüft die Bedingung (ui.tool==='relocate')this.movePreview(ui)
   if(ui.tool==='soil')this.map(s,ui)  // ↳ Prüft die Bedingung (ui.tool==='soil')this.map(s,ui)
   if(ui.summary&&ui.hover)this.caption(ui.hover,ui.summary)  // ↳ Prüft die Bedingung (ui.summary&&ui.hover)this.caption(ui.hover,ui.s…
  }  // ↳ Ende von butterfly
  for(const f of this.fx) {  // ↳ Steuert die Schleife mit const f of this.fx)
   f.age+=dt  // ↳ Aktualisiert f.age über += mit dt
   const k=f.age  // ↳ Setzt k auf f.age
   if(k<.55)for(let i=0;i<7;i++){  // ↳ Prüft die Bedingung (k<.55)for(let i=0;i<7;i++)
    const x=f.x+Math.cos(i*19.7)*k*103,y=f.y-12-Math.sin(k*5.7)*(18+7*i)+k*17  // ↳ Setzt x auf f.x+Math.cos(i*19.7)*k*103,y=f.y-1…
    if(f.tone==='water'){  // ↳ Prüft die Bedingung (f.tone==='water')
     c.fillStyle='#97eaff';c.beginPath();c.arc(x,y,4-k*4,0,7);c.fill()  // ↳ Setzt c.fillStyle auf '#97eaff';c.beginPath();c.arc(x,y…
    }else sparkle(c,x,y,(1-k*1.65)*10,f.tone==='dig'?'#ffda82':'#fffaaa')  // ↳ Wechselt zum Alternativzweig.
   }  // ↳ Ende von butterfly
   c.save();c.translate(f.x,f.y-76-42*k);c.scale(1/z,1/z)  // ↳ Ruft c.save auf.
   c.globalAlpha=clamp((1.38-k)*3,0,1)  // ↳ Setzt c.globalAlpha auf clamp((1.38-k)*3,0,1)
   c.font='bold 15px Nunito, sans-serif';c.textAlign='center'  // ↳ Setzt c.font auf 'bold 15px Nunito…
   const w=c.measureText(f.text).width+44  // ↳ Setzt w auf c.measureText(f.text).width+44
   c.fillStyle='#fff8dc';c.strokeStyle='#76512d';c.lineWidth=2  // ↳ Setzt c.fillStyle auf '#fff8dc';c.strokeStyle='#76512d';…
   c.beginPath();c.roundRect(-w/2,-18,w,32,16);c.fill();c.stroke()  // ↳ Ruft c.beginPath auf.
   c.fillStyle='#49341c';c.fillText(f.text,11,3)  // ↳ Setzt c.fillStyle auf '#49341c';c.fillText(f.text,11,3)
   if(a[f.icon])draw(c,a[f.icon],-w/2+17,9,22,22)  // ↳ Prüft die Bedingung (a[f.icon])draw(c,a[f.icon],-w/2+17,9,22,22)
   c.restore()  // ↳ Ruft c.restore auf.
  }  // ↳ Ende von butterfly
  this.fx=this.fx.filter(f=>f.age<1.4)  // ↳ Setzt this.fx auf this.fx.filter(f=>f.age<1.4)
  c.restore()  // ↳ Ruft c.restore auf.
 }  // ↳ Ende von butterfly
 caption(p,label,bad=false){  // ↳ Ruft caption auf.
  const c=this.c,cam=this.cam,d=cam.dpr  // ↳ Setzt c auf this.c,cam=this.cam,d=cam.dpr
  c.save();c.setTransform(d,0,0,d,0,0)  // ↳ Ruft c.save auf.
  c.font='700 14px Nunito, sans-serif';c.textAlign='center'  // ↳ Setzt c.font auf '700 14px Nunito…
  const w=c.measureText(label).width+26,pt=cam.screen(p)  // ↳ Setzt w auf c.measureText(label).width+26,pt=c…
  const x=clamp(pt.x,w/2+6,cam.w-w/2-6),y=clamp(pt.y-54,24,cam.h-24)  // ↳ Setzt x auf clamp(pt.x,w/2+6,cam.w-w/2-6),y=cl…
  c.fillStyle=bad?'#8f3528':'#244c39';c.strokeStyle='#ffedbd';c.lineWidth=2  // ↳ Setzt c.fillStyle auf bad?'#8f3528':'#244c39';c.strokeSt…
  c.beginPath();c.roundRect(x-w/2,y-16,w,32,12);c.fill();c.stroke()  // ↳ Ruft c.beginPath auf.
  c.fillStyle='#fff9dc';c.fillText(label,x,y+5);c.restore()  // ↳ Setzt c.fillStyle auf '#fff9dc';c.fillText(label,x,y+5);…
 }  // ↳ Ende von butterfly
 movePreview(ui){  // ↳ Ruft movePreview auf.
  const c=this.c,a=this.a  // ↳ Setzt c auf this.c,a=this.a
  const group=ui.box?.tiles||ui.selection  // ↳ Setzt group auf ui.box?.tiles||ui.selection
  if(ui.box){  // ↳ Prüft die Bedingung (ui.box)
   const {start,end}=ui.box  // ↳ Ergänzt butterfly um const {start,end}=ui.box
   c.save();c.fillStyle='#e7ffd638';c.strokeStyle='#fff9d6';c.lineWidth=2.5/this.cam.z  // ↳ Ruft c.save auf.
   c.fillRect(start.x,start.y,end.x-start.x,end.y-start.y)  // ↳ Ruft c.fillRect auf.
   c.setLineDash([9,5]);c.strokeRect(start.x,start.y,end.x-start.x,end.y-start.y);c.restore()  // ↳ Ruft c.setLineDash auf.
   this.caption(end,group.length+' gewählt')  // ↳ Ruft this.caption auf.
  }  // ↳ Ende von butterfly
  for(const t of group)patch(c,t,false,true)  // ↳ Steuert die Schleife mit const t of group)patch(c,t,false,true)
  if(!ui.ghost)return  // ↳ Prüft die Bedingung (!ui.ghost)return
  for(const t of ui.ghost){  // ↳ Steuert die Schleife mit const t of ui.ghost)
   c.save();c.globalAlpha=.78  // ↳ Ruft c.save auf.
   if(t.kind==='bed'){  // ↳ Prüft die Bedingung (t.kind==='bed')
    onGrid(c,t,()=>c.drawImage(a.earth,-.5,-.5,1,1))  // ↳ Ruft onGrid auf.
    if(t.crop){  // ↳ Prüft die Bedingung (t.crop)
     const [im,w,h]=growthArt(t)  // ↳ Ergänzt butterfly um const [im,w,h]=growthArt(t)
     draw(c,a[im],t.x,t.y+16,w,h)  // ↳ Ruft draw auf.
    }  // ↳ Ende von butterfly
   }else if(t.kind==='stone')onGrid(c,t,()=>c.drawImage(a.stone,-.55,-.49,1.1,.98))  // ↳ Wechselt zum Alternativzweig.
   else{  // ↳ Verarbeitet den übrigen Fall.
    const o=DECOR[t.kind]  // ↳ Setzt o auf DECOR[t.kind]
    c.translate(t.x,t.y+15)  // ↳ Ruft c.translate auf.
    if(t.kind==='fence'&&t.diag)c.transform(.74,.52,0,1,0,0)  // ↳ Prüft die Bedingung (t.kind==='fence'&&t.diag)c.transform(.74,.52,0…
    draw(c,a[t.kind],0,0,o.w,o.h,t.diag)  // ↳ Ruft draw auf.
   }  // ↳ Ende von butterfly
   c.restore()  // ↳ Ruft c.restore auf.
   patch(c,t,!!ui.invalid)  // ↳ Ruft patch auf.
  }  // ↳ Ende von butterfly
  if(ui.invalid)this.caption(ui.hover,ui.invalid,true)  // ↳ Prüft die Bedingung (ui.invalid)this.caption(ui.hover,ui.invalid,tru…
 }  // ↳ Ende von butterfly
 map(s,ui){  // ↳ Ruft map auf.
  const c=this.c,layer=ui.layer  // ↳ Setzt c auf this.c,layer=ui.layer
  const size=clamp(14/this.cam.z,14,23)  // ↳ Setzt size auf clamp(14/this.cam.z,14,23)
  for(const t of s.tiles){  // ↳ Steuert die Schleife mit const t of s.tiles)
   if(t.kind!=='bed')continue  // ↳ Prüft die Bedingung (t.kind!=='bed')continue
   const plan=layer==='plan',water=layer==='water'  // ↳ Setzt plan auf layer==='plan',water=layer==='wate…
   const value=water?moisture(s,t):Math.min(...ELEMENTS.map(k=>t.soil[k]))  // ↳ Setzt value auf water?moisture(s,t):Math.min(...EL…
   const color=plan?(t.plan?'#39653a':'#553e2d'):water?  // ↳ Setzt color auf plan?(t.plan?'#39653a':'#553e2d'):…
    (value>=waterNeed(t)?'#176484':t.crop&&!ready(t)?'#aa461d':'#594331'):  // ↳ Ergänzt butterfly um (value>=waterNeed(t)?'#176484':t.cro…
    (value<15?'#a23c1f':value<40?'#955c19':'#2d6c44')  // ↳ Ergänzt butterfly um (value<15?'#a23c1f':value<40?'#955c1…
   c.save()  // ↳ Ruft c.save auf.
   c.translate(t.x,t.y)  // ↳ Ruft c.translate auf.
   c.fillStyle=color;c.strokeStyle='#fff2c7';c.lineWidth=2.2  // ↳ Setzt c.fillStyle auf color;c.strokeStyle='#fff2c7';c.li…
   const w=plan?36:Math.min(62,size*3.1),h=plan?34:size*1.6  // ↳ Setzt w auf plan?36:Math.min(62,size*3.1),h=pl…
   c.beginPath();c.roundRect(-w/2,-h/2,w,h,h*.4);c.fill();c.stroke()  // ↳ Ruft c.beginPath auf.
   if(plan&&t.plan)draw(c,this.a[t.plan],0,14,30,30)  // ↳ Prüft die Bedingung (plan&&t.plan)draw(c,this.a[t.plan],0,14,30,30)
   else{  // ↳ Verarbeitet den übrigen Fall.
    c.fillStyle='#fffadf';c.font='700 '+size+'px Nunito, sans-serif';c.textAlign='center'  // ↳ Setzt c.fillStyle auf '#fffadf';c.font='700 '+size+'px…
    c.fillText(plan?'–':value,0,size*.35)  // ↳ Ruft c.fillText auf.
   }  // ↳ Ende von butterfly
   c.restore()  // ↳ Ruft c.restore auf.
  }  // ↳ Ende von butterfly
 }  // ↳ Ende von butterfly
 weather(s,t){  // ↳ Ruft weather auf.
  const c=this.c,night=clamp((s.minutes-1040)/165,0,1)  // ↳ Setzt c auf this.c,night=clamp((s.minutes-1040…
  if(s.weather!=='sun'){  // ↳ Prüft die Bedingung (s.weather!=='sun')
   c.fillStyle={rain:'#29528243',mist:'#fcf8de44',snow:'#ebf5ff4d',cloud:'#4b539e20'}[s.weather]  // ↳ Setzt c.fillStyle auf {rain:'#29528243',mist:'#fcf8de44'…
   c.fillRect(0,0,W,H)  // ↳ Ruft c.fillRect auf.
   if(s.weather==='rain'||s.weather==='snow'){  // ↳ Prüft die Bedingung (s.weather==='rain'||s.weather==='snow')
    const rain=s.weather==='rain'  // ↳ Setzt rain auf s.weather==='rain'
    c.beginPath()  // ↳ Ruft c.beginPath auf.
    for(let i=0;i<240;i++){  // ↳ Steuert die Schleife mit let i=0;i<240;i++)
     const x=(i*71-t*(rain?96:19)+Math.sin(i+t)*5)%1690  // ↳ Setzt x auf (i*71-t*(rain?96:19)+Math.sin(i+t)…
     const y=(i*499+t*(rain?542:65))%1040  // ↳ Setzt y auf (i*499+t*(rain?542:65))%1040
     const xx=x<0?x+1690:x  // ↳ Setzt xx auf x<0?x+1690:x
     c.moveTo(xx,y);c.lineTo(xx-(rain?4:0),y+(rain?17:1))  // ↳ Ruft c.moveTo auf.
    }  // ↳ Ende von butterfly
    c.strokeStyle=rain?'#d0efff9c':'#ffffffcc'  // ↳ Setzt c.strokeStyle auf rain?'#d0efff9c':'#ffffffcc'
    c.lineCap='round';c.lineWidth=rain?1.65:5;c.stroke()  // ↳ Setzt c.lineCap auf 'round';c.lineWidth=rain?1.65:5;c.…
   }  // ↳ Ende von butterfly
  }  // ↳ Ende von butterfly
  if(s.minutes>960){  // ↳ Prüft die Bedingung (s.minutes>960)
   c.fillStyle='rgba(255,131,41,'+(.21*clamp((s.minutes-960)/90,0,1)*(1-night))+')'  // ↳ Setzt c.fillStyle auf 'rgba(255,131,41,'+(.21*clamp((s.m…
   c.fillRect(0,0,W,H)  // ↳ Ruft c.fillRect auf.
  }  // ↳ Ende von butterfly
  if(night){  // ↳ Prüft die Bedingung (night)
   c.fillStyle='rgba(19,28,82,'+night*.53+')';c.fillRect(0,0,W,H)  // ↳ Setzt c.fillStyle auf 'rgba(19,28,82,'+night*.53+')';c.f…
   for(const [x,y] of [[338,235],[565,226],[1154,219],...s.tiles.filter(o=>o.kind==='lamp').map(o=>[o.x,o.y-54])]){  // ↳ Steuert die Schleife mit const [x,y] of…
    const g=c.createRadialGradient(x,y,2,x,y,91)  // ↳ Setzt g auf c.createRadialGradient(x,y,2,x,y,9…
    g.addColorStop(0,'rgba(255,227,126,'+night*.96+')');g.addColorStop(1,'#ffb43f00')  // ↳ Ruft g.addColorStop auf.
    c.fillStyle=g;c.fillRect(x-91,y-91,182,182)  // ↳ Setzt c.fillStyle auf g;c.fillRect(x-91,y-91,182,182)
   }  // ↳ Ende von butterfly
   for(let i=1;i<15;i++)sparkle(c,110+i*93+Math.cos(t+i)*23,325+(i*193)%443+Math.sin(t+i)*14,4*night,'#fff394')  // ↳ Steuert die Schleife mit let…
  }  // ↳ Ende von butterfly
 }  // ↳ Ende von butterfly
}  // ↳ Ende von butterfly
