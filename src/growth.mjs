import {CROPS} from './data.mjs'

// Die Zwischenstufen entstehen einmal beim Spielstart aus dem lokalen
// Blattwerk und gezeichneten Trieben, Knospen und unreifen Früchten.
function oval(c,x,y,w,h,angle,fill,edge){
 c.beginPath();c.ellipse(x,y,w,h,angle,0,Math.PI*2)
 c.fillStyle=fill;c.fill()
 if(edge){c.lineWidth=.85;c.strokeStyle=edge;c.stroke()}
}
function stem(c,x,y,xx,yy,color='#6b942d',width=1.5){
 c.beginPath();c.moveTo(x,y);c.lineTo(xx,yy);c.lineWidth=width;c.strokeStyle=color;c.stroke()
}
function rosette(c,x,y,r,n,col,center){
 for(let i=0;i<n;i++){
  const a=i*Math.PI*2/n
  oval(c,x+Math.cos(a)*r,y+Math.sin(a)*r,r*.83,r*.44,a,col,'#986221')
 }
 oval(c,x,y,r*.79,r*.78,0,center,'#82501a')
}
function fruit(c,x,y,r,color,light){
 const g=c.createRadialGradient(x-.32*r,y-.32*r,.1,x,y,r)
 g.addColorStop(0,light);g.addColorStop(1,color)
 oval(c,x,y,r,r*.9,0,g,'#42601b')
 oval(c,x-r*.28,y-r*.27,r*.23,r*.14,-.6,'#fff6b8bf')
 for(let j=-1;j<2;j++)oval(c,x+j*r*.29,y-r*.81,r*.36,r*.14,j*-.48,'#406718')
}
function frond(c,angle,scale){
 c.save();c.translate(36,58);c.rotate(angle);c.scale(scale,scale)
 stem(c,0,0,0,-49,'#365929',2.4);stem(c,-.5,0,-.5,-49,'#bdcf4b',1.1)
 for(let row=1;row<=6;row++)for(const d of [-1,1]){
  const y=-13-row*5.5,x=(9-row*.7)*d
  stem(c,0,y,x*1.35,y-6,'#3f6519',2.8)
  for(let j=1;j<=3;j++)oval(c,x*j/2,y-j*2.7,3.8,1.35,-d*(j%2?1.06:.34),row%2?'#aacb36':'#86b32c','#43671f')
 }
 c.restore()
}
function stage(c,a,k,r){
 const late=r>=.56
 function leaves(pic,x,y,w,h){
  c.drawImage(a[pic],x-w/2,y-h,w,h)
 }
 if(k==='carrot'){
  for(const angle of [-.78,.78,-.4,.4,0])frond(c,angle,(late?1:.73)*(1-Math.abs(angle)*.18))
  if(late)oval(c,36,59,5,3,0,'#e28d2f','#815228')
  return
 }
 if(k==='lettuce'){
  for(const x of [22,49])leaves('green',x,60,37,33)
  leaves('green',35,52,43,41)
  leaves('sprout',36,44,24,21)
  return
 }
 if(k==='radish'){
  for(const x of [23,48])leaves('green',x,58,33,36)
  leaves('green',36,55,37,43)
  for(const x of [25,46])fruit(c,x,58,4.5,'#ae2441','#ffb591')
  return
 }
 if(k==='lavender'){
  leaves('green',36,63,54,30)
  for(let j=-3;j<=3;j++){
   const x=36+j*7,y=late?11+Math.abs(j)*4:26+Math.abs(j)*4
   stem(c,36+j*2,57,x,y,'#b3c05b',2)
   for(let i=0;i<5;i++)oval(c,x+((i%2)-.5)*2-j*i*.25,y+3*i,2.1,3.5,-j*.12,late?['#debbff','#a986e2','#9165cc'][i%3]:'#94b254',late?'#5c4086':'#466427')
  }
  return
 }
 if(k==='sunflower'){
  stem(c,36,61,36,14,'#496927',4)
  leaves('green',36,64,late?60:42,late?41:35)
  if(late)rosette(c,36,16,8,12,'#ffc01b','#8b5a24')
  else leaves('sprout',36,35,27,19)
  return
 }
 if(k==='pumpkin'){
  for(const x of [19,53])leaves('green',x,59,37,32)
  leaves('green',35,52,37,35)
  if(r>=.4)rosette(c,45,33,4,5,'#ffb826','#e4740d')
  if(late){
   const size=r>.7?11:7
   fruit(c,28,52,size,'#55832b','#e6e760')
   oval(c,28,53,size*.49,size*.79,0,'#deda56','#859331')
  }
  return
 }
 if(k==='berry'){
  leaves(late?'bloom':'green',36,61,late?62:46,late?52:39)
  if(late)for(const x of [20,45])fruit(c,x,50,5,'#9b9d36','#fff6bd')
  else rosette(c,33,35,2.8,6,'#fff8df','#f2af1d')
  return
 }
 leaves('green',36,62,38+25*r,37+24*r)
 if(r>=.5){
  rosette(c,22,32,3.6,5,'#ffdb25','#e28210')
  rosette(c,46,24,3.4,5,'#ffdb25','#e28210')
 }
 if(late)for(const [x,y] of [[22,47],[36,54],[51,43]])fruit(c,x,y,7,'#6a8a23','#e5f181')
}
export function growSprites(art){
 for(const [k,v] of Object.entries(CROPS))for(let age=1;age<v.days;age++){
  const canvas=document.createElement('canvas')
  canvas.width=216;canvas.height=198
  const c=canvas.getContext('2d')
  c.scale(3,3);stage(c,art,k,age/v.days)
  art[k+'_'+age]=canvas
 }
}
export function growthArt(t){
 const days=CROPS[t.crop].days
 if(t.age>=days)return [t.crop,73,t.crop==='sunflower'?92:71]
 if(!t.age)return ['sprout',37,28]
 const size=53+23*t.age/days
 return [t.crop+'_'+t.age,size,size*11/12]
}
