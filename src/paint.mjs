import {DECOR,BUILDINGS} from './data.mjs'
import {W,H,DX,DY,clamp,locate,spot} from './world.mjs'
import {wet,ready,season} from './sim.mjs'
import {moisture,ELEMENTS,waterNeed} from './soil.mjs'
import {growSprites,growthArt} from './growth.mjs'

export async function loadArt(files){
 const art={}
 await Promise.all(Object.entries(files).map(async ([name,url])=>{
  if(!url.startsWith('data:image/'))return
  const img=new Image()
  img.src=url
  await img.decode()
  art[name]=img
 }))
 return art
}
export class Camera{
 constructor(canvas){
  this.canvas=canvas
  this.zoom=1
  this.x=800;this.y=500
  this.resize()
 }
 resize(){
  this.w=this.canvas.clientWidth;this.h=this.canvas.clientHeight
  this.dpr=Math.min(2,window.devicePixelRatio||1)
  this.canvas.width=this.w*this.dpr;this.canvas.height=this.h*this.dpr
  this.base=Math.max(Math.min(this.w/W,this.h/740),this.h/H)
  this.adjust()
 }
 get z(){return this.base*this.zoom}
 adjust(){
  const cx=this.w/2/this.z,cy=this.h/2/this.z
  this.x=cx>=W/2?W/2:clamp(this.x,cx,W-cx)
  this.y=cy>=H/2?H/2:clamp(this.y,cy,H-cy)
 }
 world(x,y){return {x:this.x+(x-this.w/2)/this.z,y:this.y+(y-this.h/2)/this.z}}
 screen(p){return {x:(p.x-this.x)*this.z+this.w/2,y:(p.y-this.y)*this.z+this.h/2}}
 reset(p){
  this.zoom=1;this.x=this.w/this.h<1.28?p.x:800;this.y=500
  this.adjust()
 }
 pan(x,y){this.x-=x/this.z;this.y-=y/this.z;this.adjust()}
 scale(f,x=this.w/2,y=this.h/2){
  const before=this.world(x,y)
  const min=Math.max(.56,Math.min(.9,this.w/(W*this.base),this.h/(H*this.base)))
  this.zoom=clamp(this.zoom*f,min,2.4)
  const after=this.world(x,y)
  this.x+=before.x-after.x;this.y+=before.y-after.y
  this.adjust()
 }
 follow(p,dt) {
  const pos=this.screen(p)
  const mx=Math.min(this.w*.30,185),my=Math.min(this.h*.32,161)
  const f=1-Math.exp(-dt*12)
  this.pan((clamp(pos.x,mx,this.w-mx)-pos.x)*f,(clamp(pos.y,my,this.h-my)-pos.y)*f)
 }
}
export function building(p){
 return Object.keys(BUILDINGS).find(k=>{
  const [x,y,a,b]=BUILDINGS[k].rect
  return p.x>=x&&p.y>=y&&p.x<=a&&p.y<=b
 })
}
export function atTile(s,p){
 const hit=locate(s,p)
 if(hit)return hit
 return s.tiles.filter(t=>(t.crop||DECOR[t.kind])&&Math.abs(t.x-p.x)<30&&p.y<t.y&&t.y-p.y<(DECOR[t.kind]?.h||62)-8).sort((a,b)=>a.y-b.y)[0]
}
function sparkle(c,x,y,size,color){
 c.fillStyle=color;c.beginPath()
 c.moveTo(x,y-size)
 c.quadraticCurveTo(x,y,x+size*.7,y)
 c.quadraticCurveTo(x,y,x,y+size)
 c.quadraticCurveTo(x,y,x-size*.7,y)
 c.quadraticCurveTo(x,y,x,y-size);c.fill()
}
function shadow(c,x,y,w,h,alpha=.29){
 c.save();c.translate(x,y);c.scale(w,h)
 const g=c.createRadialGradient(0,0,.1,0,0,1)
 g.addColorStop(0,'rgba(40,29,9,'+alpha+')');g.addColorStop(1,'rgba(37,39,12,0)')
 c.fillStyle=g;c.fillRect(-1,-1,2,2);c.restore()
}
function draw(c,img,x,y,w,h,flip=false){
 if(flip){c.save();c.translate(x,y);c.scale(-1,1);c.drawImage(img,-w/2,-h,w,h);c.restore()}
 else c.drawImage(img,x-w/2,y-h,w,h)
}
function onGrid(c,t,fn){
 c.save();c.translate(t.x,t.y);c.scale(DX,DY);if(t.diag)c.rotate(Math.PI/4)
 fn();c.restore()
}
function patch(c,t,bad=false,fill=true){
 c.save();c.translate(t.x,t.y);c.scale(1,DY/DX)
 if(t.diag)c.rotate(Math.PI/4)
 c.beginPath();c.roundRect(-38,-38,76,76,10)
 if(fill){c.fillStyle=bad?'#ff785f70':'#fff9a649';c.fill()}
 c.lineWidth=4;c.strokeStyle=bad?'#fa533a':'#fffce2';c.stroke()
 c.lineWidth=1.5;c.strokeStyle=bad?'#a52922':'#377331';c.stroke();c.restore()
}
function drop(c,x,y){
 c.save();c.translate(x,y)
 c.beginPath();c.moveTo(0,-11);c.bezierCurveTo(3,-5,9,0,7,5);c.bezierCurveTo(5,13,-8,11,-7,3);c.quadraticCurveTo(-7,0,0,-11)
 c.strokeStyle='#fff9d8';c.lineWidth=3;c.stroke()
 c.fillStyle='#39a9df';c.fill()
 c.fillStyle='white';c.beginPath();c.ellipse(-3,3,1.5,2.5,.4,0,7);c.fill()
 c.restore()
}
function butterfly(c,x,y,t,hue){
 c.save();c.translate(x,y);c.rotate(Math.sin(2*t)*.55+.45)
 c.scale(.27+Math.abs(Math.cos(t*10))*.72,1)
 c.fillStyle=hue;c.strokeStyle='#734228';c.lineWidth=1.6
 for(const sign of [-1,1]){
  c.beginPath();c.ellipse(sign*6,-3,6,9,sign*.67,0,7);c.ellipse(sign*4,5,4,5,sign*.22,0,7);c.fill();c.stroke()
  c.fillStyle='#fff9bf';c.beginPath();c.arc(sign*8,-7,2,0,7);c.fill();c.fillStyle=hue
 }
 c.fillStyle='#553421';c.fillRect(-1,-4,2,12);c.restore()
}
export class Painter{
 constructor(canvas,art){
  this.c=canvas.getContext('2d',{alpha:true});this.a=art
  growSprites(art)
  this.cam=new Camera(canvas)
  this.fx=[];this.time=0
  this.floor=document.createElement('canvas')
  this.floor.width=W*1.25;this.floor.height=H*1.25
  this.dirty=true
 }
 onAnimal(p){
  return this.animals?.some(([,x,y,w,h])=>Math.abs(p.x-x)<w/2&&p.y<=y&&p.y>y-h)
 }
 pop(p,text,icon,tone){
  this.fx.push({x:p.x,y:p.y,text,icon,tone,age:0})
 }
 soil(s){
  const c=this.floor.getContext('2d'),a=this.a
  c.setTransform(1.25,0,0,1.25,0,0)
  c.clearRect(0,0,W,H)
  const beds=s.tiles.filter(t=>t.kind==='bed')
  for(const t of beds){
   onGrid(c,t,()=>{
    c.fillStyle='#48300e79'
    c.beginPath();c.roundRect(-.53,-.42,1.09,1.05,.17);c.fill()
    c.fillStyle='#71391d';c.beginPath();c.roundRect(-.485,-.448,.985,1.018,.13);c.fill()
   })
  }
  for(const t of beds.sort((a,b)=>a.y-b.y)){
   onGrid(c,t,()=>{
    c.drawImage(a.earth,-.567,-.574,1.14,1.12)
    if(wet(s,t)){
     c.fillStyle='#3015275c';c.beginPath();c.roundRect(-.504,-.51,1.01,1.03,.12);c.fill()
    }
   })
   if(t.feed)for(let i=0;i<6;i++){
    c.fillStyle=i%2?'#fabe4d':'#fff5b0'
    c.beginPath();c.arc(t.x-27+Math.sin(i*2.7)*7,t.y+14+Math.cos(i)*6,2,0,7);c.fill()
   }
  }
  for(const t of s.tiles.filter(t=>t.kind==='stone')){
   onGrid(c,t,()=>c.drawImage(a.stone,-.55,-.49,1.1,.98))
  }
  this.dirty=false
 }
 render(s,ui,dt){
  const c=this.c,cam=this.cam,a=this.a,z=cam.z
  if(s.options.motion&&!ui.paused)this.time+=dt
  const time=this.time
  const d=cam.dpr,p=s.player
  c.setTransform(d,0,0,d,0,0)
  c.clearRect(0,0,cam.w,cam.h)
  c.save()
  c.translate(cam.w/2,cam.h/2);c.scale(z,z);c.translate(-cam.x,-cam.y)
  c.beginPath();c.rect(0,0,W,H);c.clip()
  c.drawImage(a.hof,0,0,W,H)
  if(season(s)){
   c.save();c.globalCompositeOperation='source-atop'
   c.fillStyle=['','#ff902418','#c95d153e','#d1e8ff74'][season(s)];c.fillRect(0,0,W,H);c.restore()
  }
  // Lichtreflexe im Bach.
  for(let i=0;i<14;i++){
   const x=1450+(i*137)%147+Math.sin(time+i)*9,y=331+(i*47)%352
   if((y>461&&y<551)||(x<1500&&y<404))continue
   sparkle(c,x,y,Math.max(0,Math.sin(time*2.2+i*43))*7,'#ffffe8')
  }
  if(this.dirty)this.soil(s)
  c.drawImage(this.floor,0,0,W,H)
  const under=ui.preview||[]
  for(const job of ui.photo?[]:ui.jobs){
   if(job.point)patch(c,job.point,false,false)
  }
  if(ui.target&&!ui.photo) {
   c.strokeStyle='#fffbe7';c.lineWidth=3
   c.beginPath();c.ellipse(ui.target.x,ui.target.y,16+3*Math.sin(time*6),8,0,0,7);c.stroke()
  }
  const sprites=[]
  const later=(y,paint)=>sprites.push({y,paint})
  for(const t of s.tiles){
   const {x,y,kind}=t
   if(kind==='bed'){
    if(t.crop)later(y+9,()=>{
     const [im,w,h]=growthArt(t)
     const off=ready(t)?Math.sin(time*1.8+t.id)*1.1:0
     shadow(c,x+3,y+8,w*.64,w*.28,.42)
     draw(c,a[im],x+off,y+16,w,h)
     if(t.weed){draw(c,a.weed,x+22,y+21,39,40)}
     if(ready(t)){
      const f=Math.sin(time*2.6+t.id*3.5)
      if(f>0){sparkle(c,x+21,y-37,10*f,'#fff180');sparkle(c,x+21,y-37,6*f,'#fffef3')}
     }else if(!wet(s,t))drop(c,x+20,y-29+Math.sin(time*3+t.id)*2)
    })
   }else if(kind!=='stone'){
    const o=DECOR[kind]
    later(y+12,()=>{
     shadow(c,x+4,y+12,o.w*.72,21)
     c.save();c.translate(x,y+15)
     if(t.diag&&kind==='fence')c.transform(.74,.52,0,1,0,0)
     draw(c,a[kind],0,0,o.w,o.h,t.diag)
     c.restore()
     if(kind==='sprinkler'){
      for(let j=0;j<4;j++){
       const phase=(time+j*.25)%1
       sparkle(c,x+Math.cos(time+j*3)*phase*76,y-35-Math.sin(phase*Math.PI)*29+phase*37,4,'#caf8ff')
      }
     }
    })
   }
  }
  later(680,()=>{
   shadow(c,1243,663,120,56,.36);draw(c,a.coop,1240,692,155,168)
  })
  later(362,()=>{shadow(c,566,356,46,16);draw(c,a.cat,566,361,72,48)})
  const animals=[
   ['hen',995+Math.sin(time*.49)*57,653+Math.sin(time*.87)*19,62,62,Math.cos(time*.49)<0],
   ['brown',1071+Math.sin(time*.43+1.6)*39,703+Math.cos(time*.55)*15,59,63,Math.cos(time*.43+1.6)>0],
   ['chick',957+Math.sin(time*.49-.4)*58,684+Math.sin(time*.87-.2)*18,34,32,Math.cos(time*.49-.4)<0]
  ]
  this.animals=animals
  for(let i=0;i<animals.length;i++){
   const [key,x,y,w,h,flip]=animals[i],peck=!i&&Math.sin(time*1.5)>.67
   later(y,()=>{
    shadow(c,x+3,y,38,12)
    draw(c,a[peck?'peck':key],x,y-Math.abs(Math.sin(time*6+i))*2,w,peck?h*.85:h,flip)
   })
  }
  later(p.y,()=>{
   const walking=ui.walking,acting=ui.work>0
   const frame=acting?3:walking?[1,0,2,0][Math.floor(ui.stride/15)%4]:0
   const size=139
   shadow(c,p.x+4,p.y,size*.39,17,.4)
   const bounce=frame===1||frame===2?3:Math.sin(time*2)*.9
   draw(c,a['f'+(p.face*4+frame)],p.x,p.y+5-bounce,size,size,p.left)
   if(acting&&ui.job){
    const j=ui.job,side=p.left?-1:1
    if(j.tool!=='hand'){
     c.save();c.translate(p.x+side*43,p.y-29);c.rotate(side*(ui.work*2-.42))
     draw(c,a[j.tool],0,12,45,43,j.tool==='water'?!p.left:p.left)
     c.restore()
    }
   }
  })
  sprites.sort((a,b)=>a.y-b.y).forEach(o=>o.paint())
  if(s.options.motion){
   for(let i=0;i<3;i++){
    const x=[453,1170,282][i]+89*Math.sin(time*.48+i*14),y=[687,392,402][i]+22*Math.sin(time*1.04+i*2.1)+Math.sin(time*3)*6
    butterfly(c,x,y,time+13*i,['#ffa938','#ffdb5c','#fc88b3'][i])
   }
   for(let i=0;i<21;i++){
    const x=(i*313+time*19)%1600,y=245+(i*173+time*17+Math.sin(time+i)*8)%613
    c.fillStyle=i%3?'#fffbd49e':'#ffe6e4cc'
    c.beginPath();c.ellipse(x,y,i%3?1.7:4,1.8,time*.75+i,0,7);c.fill()
   }
  }
  this.weather(s,time)
  if(ui.hover&&!under.length&&!ui.photo){
   const t=atTile(s,ui.hover)
   if(t)patch(c,t,false,false)
  }
  for(const pos of under){
   const bad=pos.bad??(!!spot(s,pos)||(ui.tool==='build'&&DECOR[ui.build].cost>s.money))
   patch(c,pos,bad)
   c.globalAlpha=.68
   const kind=ui.build,o=DECOR[kind]
   if(ui.tool==='build'){
    draw(c,a[kind],pos.x,pos.y+13,o.w,o.h,pos.diag)
    if(kind==='sprinkler'){
     c.beginPath();c.ellipse(pos.x,pos.y,DX*1.55,DY*1.55,0,0,7)
     c.fillStyle='#50bdea4a';c.fill();c.strokeStyle='#ccffff';c.stroke()
    }
   }else onGrid(c,pos,()=>c.drawImage(a.earth,-.5,-.5,1,1))
   c.globalAlpha=1
  }
  if(!ui.photo){
   if(ui.tool==='relocate')this.movePreview(ui)
   if(ui.tool==='soil')this.map(s,ui)
   if(ui.summary&&ui.hover)this.caption(ui.hover,ui.summary)
  }
  for(const f of this.fx) {
   f.age+=dt
   const k=f.age
   if(k<.55)for(let i=0;i<7;i++){
    const x=f.x+Math.cos(i*19.7)*k*103,y=f.y-12-Math.sin(k*5.7)*(18+7*i)+k*17
    if(f.tone==='water'){
     c.fillStyle='#97eaff';c.beginPath();c.arc(x,y,4-k*4,0,7);c.fill()
    }else sparkle(c,x,y,(1-k*1.65)*10,f.tone==='dig'?'#ffda82':'#fffaaa')
   }
   c.save();c.translate(f.x,f.y-76-42*k);c.scale(1/z,1/z)
   c.globalAlpha=clamp((1.38-k)*3,0,1)
   c.font='bold 15px Nunito, sans-serif';c.textAlign='center'
   const w=c.measureText(f.text).width+44
   c.fillStyle='#fff8dc';c.strokeStyle='#76512d';c.lineWidth=2
   c.beginPath();c.roundRect(-w/2,-18,w,32,16);c.fill();c.stroke()
   c.fillStyle='#49341c';c.fillText(f.text,11,3)
   if(a[f.icon])draw(c,a[f.icon],-w/2+17,9,22,22)
   c.restore()
  }
  this.fx=this.fx.filter(f=>f.age<1.4)
  c.restore()
 }
 caption(p,label,bad=false){
  const c=this.c,cam=this.cam,d=cam.dpr
  c.save();c.setTransform(d,0,0,d,0,0)
  c.font='700 14px Nunito, sans-serif';c.textAlign='center'
  const w=c.measureText(label).width+26,pt=cam.screen(p)
  const x=clamp(pt.x,w/2+6,cam.w-w/2-6),y=clamp(pt.y-54,24,cam.h-24)
  c.fillStyle=bad?'#8f3528':'#244c39';c.strokeStyle='#ffedbd';c.lineWidth=2
  c.beginPath();c.roundRect(x-w/2,y-16,w,32,12);c.fill();c.stroke()
  c.fillStyle='#fff9dc';c.fillText(label,x,y+5);c.restore()
 }
 movePreview(ui){
  const c=this.c,a=this.a
  const group=ui.box?.tiles||ui.selection
  if(ui.box){
   const {start,end}=ui.box
   c.save();c.fillStyle='#e7ffd638';c.strokeStyle='#fff9d6';c.lineWidth=2.5/this.cam.z
   c.fillRect(start.x,start.y,end.x-start.x,end.y-start.y)
   c.setLineDash([9,5]);c.strokeRect(start.x,start.y,end.x-start.x,end.y-start.y);c.restore()
   this.caption(end,group.length+' gewählt')
  }
  for(const t of group)patch(c,t,false,true)
  if(!ui.ghost)return
  for(const t of ui.ghost){
   c.save();c.globalAlpha=.78
   if(t.kind==='bed'){
    onGrid(c,t,()=>c.drawImage(a.earth,-.5,-.5,1,1))
    if(t.crop){
     const [im,w,h]=growthArt(t)
     draw(c,a[im],t.x,t.y+16,w,h)
    }
   }else if(t.kind==='stone')onGrid(c,t,()=>c.drawImage(a.stone,-.55,-.49,1.1,.98))
   else{
    const o=DECOR[t.kind]
    c.translate(t.x,t.y+15)
    if(t.kind==='fence'&&t.diag)c.transform(.74,.52,0,1,0,0)
    draw(c,a[t.kind],0,0,o.w,o.h,t.diag)
   }
   c.restore()
   patch(c,t,!!ui.invalid)
  }
  if(ui.invalid)this.caption(ui.hover,ui.invalid,true)
 }
 map(s,ui){
  const c=this.c,layer=ui.layer
  const size=clamp(14/this.cam.z,14,23)
  for(const t of s.tiles){
   if(t.kind!=='bed')continue
   const plan=layer==='plan',water=layer==='water'
   const value=water?moisture(s,t):Math.min(...ELEMENTS.map(k=>t.soil[k]))
   const color=plan?(t.plan?'#39653a':'#553e2d'):water?
    (value>=waterNeed(t)?'#176484':t.crop&&!ready(t)?'#aa461d':'#594331'):
    (value<15?'#a23c1f':value<40?'#955c19':'#2d6c44')
   c.save()
   c.translate(t.x,t.y)
   c.fillStyle=color;c.strokeStyle='#fff2c7';c.lineWidth=2.2
   const w=plan?36:Math.min(62,size*3.1),h=plan?34:size*1.6
   c.beginPath();c.roundRect(-w/2,-h/2,w,h,h*.4);c.fill();c.stroke()
   if(plan&&t.plan)draw(c,this.a[t.plan],0,14,30,30)
   else{
    c.fillStyle='#fffadf';c.font='700 '+size+'px Nunito, sans-serif';c.textAlign='center'
    c.fillText(plan?'–':value,0,size*.35)
   }
   c.restore()
  }
 }
 weather(s,t){
  const c=this.c,night=clamp((s.minutes-1040)/165,0,1)
  if(s.weather!=='sun'){
   c.fillStyle={rain:'#29528243',mist:'#fcf8de44',snow:'#ebf5ff4d',cloud:'#4b539e20'}[s.weather]
   c.fillRect(0,0,W,H)
   if(s.weather==='rain'||s.weather==='snow'){
    const rain=s.weather==='rain'
    c.beginPath()
    for(let i=0;i<240;i++){
     const x=(i*71-t*(rain?96:19)+Math.sin(i+t)*5)%1690
     const y=(i*499+t*(rain?542:65))%1040
     const xx=x<0?x+1690:x
     c.moveTo(xx,y);c.lineTo(xx-(rain?4:0),y+(rain?17:1))
    }
    c.strokeStyle=rain?'#d0efff9c':'#ffffffcc'
    c.lineCap='round';c.lineWidth=rain?1.65:5;c.stroke()
   }
  }
  if(s.minutes>960){
   c.fillStyle='rgba(255,131,41,'+(.21*clamp((s.minutes-960)/90,0,1)*(1-night))+')'
   c.fillRect(0,0,W,H)
  }
  if(night){
   c.fillStyle='rgba(19,28,82,'+night*.53+')';c.fillRect(0,0,W,H)
   for(const [x,y] of [[338,235],[565,226],[1154,219],...s.tiles.filter(o=>o.kind==='lamp').map(o=>[o.x,o.y-54])]){
    const g=c.createRadialGradient(x,y,2,x,y,91)
    g.addColorStop(0,'rgba(255,227,126,'+night*.96+')');g.addColorStop(1,'#ffb43f00')
    c.fillStyle=g;c.fillRect(x-91,y-91,182,182)
   }
   for(let i=1;i<15;i++)sparkle(c,110+i*93+Math.cos(t+i)*23,325+(i*193)%443+Math.sin(t+i)*14,4*night,'#fff394')
  }
 }
}
