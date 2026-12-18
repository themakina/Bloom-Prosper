import {CROPS} from './data.mjs'  // ↳ Bindet {CROPS} from './data.mjs' ein.

// Die Zwischenstufen entstehen einmal beim Spielstart aus dem lokalen
// Blattwerk und gezeichneten Trieben, Knospen und unreifen Früchten.
function oval(c,x,y,w,h,angle,fill,edge){  // ↳ Definiert die Funktion oval
 c.beginPath();c.ellipse(x,y,w,h,angle,0,Math.PI*2)  // ↳ Ruft c.beginPath auf.
 c.fillStyle=fill;c.fill()  // ↳ Setzt c.fillStyle auf fill;c.fill()
 if(edge){c.lineWidth=.85;c.strokeStyle=edge;c.stroke()}  // ↳ Prüft die Bedingung (edge){c.lineWidth=.85;c.strokeStyle=edge;c.stro…
}  // ↳ Ende von oval
function stem(c,x,y,xx,yy,color='#6b942d',width=1.5){  // ↳ Definiert die Funktion stem
 c.beginPath();c.moveTo(x,y);c.lineTo(xx,yy);c.lineWidth=width;c.strokeStyle=color;c.stroke()  // ↳ Ruft c.beginPath auf.
}  // ↳ Ende von stem
function rosette(c,x,y,r,n,col,center){  // ↳ Definiert die Funktion rosette
 for(let i=0;i<n;i++){  // ↳ Steuert die Schleife mit let i=0;i<n;i++)
  const a=i*Math.PI*2/n  // ↳ Setzt a auf i*Math.PI*2/n
  oval(c,x+Math.cos(a)*r,y+Math.sin(a)*r,r*.83,r*.44,a,col,'#986221')  // ↳ Ruft oval auf.
 }  // ↳ Ende von rosette
 oval(c,x,y,r*.79,r*.78,0,center,'#82501a')  // ↳ Ruft oval auf.
}  // ↳ Ende von rosette
function fruit(c,x,y,r,color,light){  // ↳ Definiert die Funktion fruit
 const g=c.createRadialGradient(x-.32*r,y-.32*r,.1,x,y,r)  // ↳ Setzt g auf c.createRadialGradient(x-.32*r,y-.…
 g.addColorStop(0,light);g.addColorStop(1,color)  // ↳ Ruft g.addColorStop auf.
 oval(c,x,y,r,r*.9,0,g,'#42601b')  // ↳ Ruft oval auf.
 oval(c,x-r*.28,y-r*.27,r*.23,r*.14,-.6,'#fff6b8bf')  // ↳ Ruft oval auf.
 for(let j=-1;j<2;j++)oval(c,x+j*r*.29,y-r*.81,r*.36,r*.14,j*-.48,'#406718')  // ↳ Steuert die Schleife mit let…
}  // ↳ Ende von fruit
function frond(c,angle,scale){  // ↳ Definiert die Funktion frond
 c.save();c.translate(36,58);c.rotate(angle);c.scale(scale,scale)  // ↳ Ruft c.save auf.
 stem(c,0,0,0,-49,'#365929',2.4);stem(c,-.5,0,-.5,-49,'#bdcf4b',1.1)  // ↳ Ruft stem auf.
 for(let row=1;row<=6;row++)for(const d of [-1,1]){  // ↳ Steuert die Schleife mit let row=1;row<=6;row++)for(const d of [-1,1])
  const y=-13-row*5.5,x=(9-row*.7)*d  // ↳ Setzt y auf -13-row*5.5,x=(9-row*.7)*d
  stem(c,0,y,x*1.35,y-6,'#3f6519',2.8)  // ↳ Ruft stem auf.
  for(let j=1;j<=3;j++)oval(c,x*j/2,y-j*2.7,3.8,1.35,-d*(j%2?1.06:.34),row%2?'#aacb36':'#86b32c','#43671f')  // ↳ Steuert die Schleife mit let…
 }  // ↳ Ende von frond
 c.restore()  // ↳ Ruft c.restore auf.
}  // ↳ Ende von frond
function stage(c,a,k,r){  // ↳ Definiert die Funktion stage
 const late=r>=.56  // ↳ Setzt late auf r>=.56
 function leaves(pic,x,y,w,h){  // ↳ Definiert die Funktion leaves
  c.drawImage(a[pic],x-w/2,y-h,w,h)  // ↳ Ruft c.drawImage auf.
 }  // ↳ Ende von leaves
 if(k==='carrot'){  // ↳ Prüft die Bedingung (k==='carrot')
  for(const angle of [-.78,.78,-.4,.4,0])frond(c,angle,(late?1:.73)*(1-Math.abs(angle)*.18))  // ↳ Steuert die Schleife mit const angle of…
  if(late)oval(c,36,59,5,3,0,'#e28d2f','#815228')  // ↳ Prüft die Bedingung (late)oval(c,36,59,5,3,0,'#e28d2f','#815228')
  return  // ↳ Beendet den Aufruf.
 }  // ↳ Ende von leaves
 if(k==='lettuce'){  // ↳ Prüft die Bedingung (k==='lettuce')
  for(const x of [22,49])leaves('green',x,60,37,33)  // ↳ Steuert die Schleife mit const x of [22,49])leaves('green',x,60,37,33)
  leaves('green',35,52,43,41)  // ↳ Ruft leaves auf.
  leaves('sprout',36,44,24,21)  // ↳ Ruft leaves auf.
  return  // ↳ Beendet den Aufruf.
 }  // ↳ Ende von leaves
 if(k==='radish'){  // ↳ Prüft die Bedingung (k==='radish')
  for(const x of [23,48])leaves('green',x,58,33,36)  // ↳ Steuert die Schleife mit const x of [23,48])leaves('green',x,58,33,36)
  leaves('green',36,55,37,43)  // ↳ Ruft leaves auf.
  for(const x of [25,46])fruit(c,x,58,4.5,'#ae2441','#ffb591')  // ↳ Steuert die Schleife mit const x of…
  return  // ↳ Beendet den Aufruf.
 }  // ↳ Ende von leaves
 if(k==='lavender'){  // ↳ Prüft die Bedingung (k==='lavender')
  leaves('green',36,63,54,30)  // ↳ Ruft leaves auf.
  for(let j=-3;j<=3;j++){  // ↳ Steuert die Schleife mit let j=-3;j<=3;j++)
   const x=36+j*7,y=late?11+Math.abs(j)*4:26+Math.abs(j)*4  // ↳ Setzt x auf 36+j*7,y=late?11+Math.abs(j)*4:26+…
   stem(c,36+j*2,57,x,y,'#b3c05b',2)  // ↳ Ruft stem auf.
   for(let i=0;i<5;i++)oval(c,x+((i%2)-.5)*2-j*i*.25,y+3*i,2.1,3.5,-j*.12,late?['#debbff','#a986e2','#9165cc'][i%3]:'#94b254',late?'#5c4086':'#466427')  // ↳ Steuert die Schleife mit let…
  }  // ↳ Ende von leaves
  return  // ↳ Beendet den Aufruf.
 }  // ↳ Ende von leaves
 if(k==='sunflower'){  // ↳ Prüft die Bedingung (k==='sunflower')
  stem(c,36,61,36,14,'#496927',4)  // ↳ Ruft stem auf.
  leaves('green',36,64,late?60:42,late?41:35)  // ↳ Ruft leaves auf.
  if(late)rosette(c,36,16,8,12,'#ffc01b','#8b5a24')  // ↳ Prüft die Bedingung (late)rosette(c,36,16,8,12,'#ffc01b','#8b5a24')
  else leaves('sprout',36,35,27,19)  // ↳ Verarbeitet den übrigen Fall.
  return  // ↳ Beendet den Aufruf.
 }  // ↳ Ende von leaves
 if(k==='pumpkin'){  // ↳ Prüft die Bedingung (k==='pumpkin')
  for(const x of [19,53])leaves('green',x,59,37,32)  // ↳ Steuert die Schleife mit const x of [19,53])leaves('green',x,59,37,32)
  leaves('green',35,52,37,35)  // ↳ Ruft leaves auf.
  if(r>=.4)rosette(c,45,33,4,5,'#ffb826','#e4740d')  // ↳ Prüft die Bedingung (r>=.4)rosette(c,45,33,4,5,'#ffb826','#e4740d')
  if(late){  // ↳ Prüft die Bedingung (late)
   const size=r>.7?11:7  // ↳ Setzt size auf r>.7?11:7
   fruit(c,28,52,size,'#55832b','#e6e760')  // ↳ Ruft fruit auf.
   oval(c,28,53,size*.49,size*.79,0,'#deda56','#859331')  // ↳ Ruft oval auf.
  }  // ↳ Ende von leaves
  return  // ↳ Beendet den Aufruf.
 }  // ↳ Ende von leaves
 if(k==='berry'){  // ↳ Prüft die Bedingung (k==='berry')
  leaves(late?'bloom':'green',36,61,late?62:46,late?52:39)  // ↳ Ruft leaves auf.
  if(late)for(const x of [20,45])fruit(c,x,50,5,'#9b9d36','#fff6bd')  // ↳ Prüft die Bedingung (late)for(const x of…
  else rosette(c,33,35,2.8,6,'#fff8df','#f2af1d')  // ↳ Verarbeitet den übrigen Fall.
  return  // ↳ Beendet den Aufruf.
 }  // ↳ Ende von leaves
 leaves('green',36,62,38+25*r,37+24*r)  // ↳ Ruft leaves auf.
 if(r>=.5){  // ↳ Prüft die Bedingung (r>=.5)
  rosette(c,22,32,3.6,5,'#ffdb25','#e28210')  // ↳ Ruft rosette auf.
  rosette(c,46,24,3.4,5,'#ffdb25','#e28210')  // ↳ Ruft rosette auf.
 }  // ↳ Ende von leaves
 if(late)for(const [x,y] of [[22,47],[36,54],[51,43]])fruit(c,x,y,7,'#6a8a23','#e5f181')  // ↳ Prüft die Bedingung (late)for(const [x,y] of…
}  // ↳ Ende von leaves
export function growSprites(art){  // ↳ Definiert die Funktion growSprites
 for(const [k,v] of Object.entries(CROPS))for(let age=1;age<v.days;age++){  // ↳ Steuert die Schleife mit const [k,v] of Object.entries(CROPS))for(let…
  const canvas=document.createElement('canvas')  // ↳ Setzt canvas auf document.createElement('canvas')
  canvas.width=216;canvas.height=198  // ↳ Setzt canvas.width auf 216;canvas.height=198
  const c=canvas.getContext('2d')  // ↳ Setzt c auf canvas.getContext('2d')
  c.scale(3,3);stage(c,art,k,age/v.days)  // ↳ Ruft c.scale auf.
  art[k+'_'+age]=canvas  // ↳ Setzt art[k+'_'+age] auf canvas
 }  // ↳ Ende von leaves
}  // ↳ Ende von leaves
export function growthArt(t){  // ↳ Definiert die Funktion growthArt
 const days=CROPS[t.crop].days  // ↳ Setzt days auf CROPS[t.crop].days
 if(t.age>=days)return [t.crop,73,t.crop==='sunflower'?92:71]  // ↳ Prüft die Bedingung (t.age>=days)return…
 if(!t.age)return ['sprout',37,28]  // ↳ Prüft die Bedingung (!t.age)return ['sprout',37,28]
 const size=53+23*t.age/days  // ↳ Setzt size auf 53+23*t.age/days
 return [t.crop+'_'+t.age,size,size*11/12]  // ↳ Liefert [t.crop+'_'+t.age,size,size*11/12]
}  // ↳ Ende von leaves
