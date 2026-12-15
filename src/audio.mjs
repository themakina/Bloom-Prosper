// Kleine, selbst gesetzte Tonfolgen. Ein Audiokontext entsteht erst bei einer Eingabe.
export class Sound {
 constructor(){this.beat=0;this.next=0}
 enable(){
  if(!window.AudioContext)return
  try{
   this.a??=new AudioContext()
   if(this.a.state==='suspended')this.a.resume().catch(()=>{})
  }catch{this.a=null}
 }
 tone(f,d=.15,v=.028,delay=0,to=f,kind='sine'){
  if(!this.a||this.a.state!=='running'&&typeof this.a.startRendering!=='function')return
  const a=this.a,t=a.currentTime+delay,o=a.createOscillator(),g=a.createGain()
  o.type=kind
  o.frequency.setValueAtTime(f,t);o.frequency.exponentialRampToValueAtTime(to,t+d)
  g.gain.setValueAtTime(.0001,t);g.gain.linearRampToValueAtTime(v,t+.012);g.gain.exponentialRampToValueAtTime(.0001,t+d)
  o.connect(g);g.connect(a.destination);o.start(t);o.stop(t+d+.03)
 }
 cue(id){
  if(id==='water'){for(let i=0;i<4;i++)this.tone(470+i*144,.13,.024,i*.04,860+i*200)}
  else if(id==='dig'){this.tone(185,.15,.075,0,55,'triangle');this.tone(92,.11,.06,.035,50)}
  else if(id==='cash'||id==='harvest'){this.tone(659,.22);this.tone(988,.28,.03,.075);if(id==='cash')this.tone(1318,.4,.016,.15)}
  else if(id==='day'){[392,494,587,784].forEach((n,i)=>this.tone(n,.8,.034,.14*i))}
  else this.tone(492,.09,.019,0,652)
 }
 music(active,season) {
  if(!active||!this.a||this.a.currentTime<this.next)return
  this.next=this.a.currentTime+.59
  const i=this.beat++%32,f=[1,1.122,.891,.7937][season]
  const n=[392,494,587,659,587,0,494,440,392,330,294,392,440,0,330,0,392,494,587,784,740,587,494,0,440,392,330,294,392,0,0,0][i]
  if(n)this.tone(f*n,1.15,.016,0,f*n,'triangle')
  if(!(i%4))this.tone([196,165,131,147,196,165,131,196][i/4]*f,2.4,.02)
  if(i===14){this.tone(1550,.21,.01,0,2540);this.tone(1960,.2,.01,.17,1390)}
 }
}
