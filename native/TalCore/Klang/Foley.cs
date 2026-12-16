using static System.MathF;

namespace Tal;

/// <summary>A short sound or a seamless loop. Mono unless a right channel is given.</summary>
public sealed record Clip(string Key,float[] Left,float[]? Right,bool Loop)
{
    public float Seconds=>Left.Length/(float)Foley.Rate;
}

/// <summary>
/// Animal voices, weather, work and signal sounds of the valley. Like the
/// music they are computed, so the game ships no recordings. Every clip is
/// built from its key alone and never touches the farm's random stream.
/// </summary>
public static class Foley
{
    public const int Rate=22050;
    public const float Peak=.75f;

    /// <summary>Loops that belong to a place or a time of day.</summary>
    public static readonly string[] Loops=["bees","crickets","frogs","rustle","pane","drip","barrel","shore","murmur","fan"];
    /// <summary>Calls of animals that sound now and then.</summary>
    public static readonly string[] Calls=["tit","chiff","blackbird","cuckoo","sparrow","swift","pigeon","crow","robin","owl","rooster"];
    /// <summary>Weather, work, steps and signals.</summary>
    public static readonly string[] Shots=["thunder","rumble","coin","notice","warn","deny","done","scythe","snip","clink","snow","puddle"];
    public static IEnumerable<string> Keys=>Loops.Concat(Calls).Concat(Shots);

    struct Filter
    {
        float b0,b1,b2,a1,a2,x1,x2,y1,y2;
        static Filter Build(float hz,float q,int kind)
        {
            float w=Tau*Math.Clamp(hz,20,Rate*.45f)/Rate,alpha=Sin(w)/(2*q),cos=Cos(w),a0=1+alpha;
            var f=new Filter{a1=-2*cos/a0,a2=(1-alpha)/a0};
            if(kind==0){f.b0=alpha/a0;f.b2=-alpha/a0;}
            else if(kind==1){f.b0=f.b2=(1-cos)/2/a0;f.b1=(1-cos)/a0;}
            else{f.b0=f.b2=(1+cos)/2/a0;f.b1=-(1+cos)/a0;}
            return f;
        }
        public static Filter Band(float hz,float q)=>Build(hz,q,0);
        public static Filter Low(float hz,float q=.707f)=>Build(hz,q,1);
        public static Filter High(float hz,float q=.707f)=>Build(hz,q,2);
        public float Run(float x)
        {
            float y=b0*x+b1*x1+b2*x2-a1*y1-a2*y2;
            x2=x1;x1=x;y2=y1;y1=y;
            return y;
        }
    }

    /// <summary>The work buffer of one channel. Loops wrap, so events may cross the seam.</summary>
    sealed class Reel(float seconds,bool loop)
    {
        public readonly float[] Wave=new float[(int)(seconds*Rate)];
        public readonly float Seconds=seconds;
        public void Add(int index,float value)
        {
            if(loop)index=(index%Wave.Length+Wave.Length)%Wave.Length;
            else if((uint)index>=(uint)Wave.Length)return;
            Wave[index]+=value;
        }

        /// <summary>A tone gliding from one pitch to another with overtones and its own envelope.</summary>
        public void Tone(float at,float length,float from,float to,float gain,float attack=.01f,float release=.03f,
            float second=0,float third=0,float curve=1,float tremolo=0,float depth=0,float vibrato=0,float bend=0)
        {
            int first=(int)(at*Rate),frames=(int)(length*Rate);
            float phase=0;
            for(int i=0;i<frames;i++){
                float t=i/(float)Rate,u=i/(float)frames;
                float hz=from+(to-from)*Pow(u,curve)+bend*Sin(PI*u);
                if(vibrato>0)hz*=1+vibrato*Sin(Tau*29*t);
                phase+=Tau*hz/Rate;
                float env=Min(1,t/attack)*Min(1,(length-t)/release);
                if(depth>0)env*=1-depth*(.5f+.5f*Cos(Tau*tremolo*t));
                Add(first+i,gain*env*(Sin(phase)+second*Sin(2*phase)+third*Sin(3*phase)));
            }
        }

        /// <summary>A struck tone that rings out on its own.</summary>
        public void Ping(float at,float hz,float ring,float gain,float glide=0)
        {
            int first=(int)(at*Rate),frames=(int)(ring*7*Rate);
            float phase=0;
            for(int i=0;i<frames;i++){
                float t=i/(float)Rate;
                phase+=Tau*hz*(1+glide*t/ring)/Rate;
                Add(first+i,gain*Min(1,i/12f)*Exp(-t/ring)*Sin(phase));
            }
        }

        /// <summary>Filtered noise with a decay, for clicks, crunches and splashes.</summary>
        public void Burst(ref Rand dice,float at,float length,float hz,float q,float gain,float ring)
        {
            int first=(int)(at*Rate),frames=(int)(length*Rate);
            var band=Filter.Band(hz,q);
            for(int i=0;i<frames;i++){
                float t=i/(float)Rate;
                Add(first+i,gain*band.Run(dice.Bipolar())*Min(1,i/8f)*Exp(-t/ring)*Min(1,(frames-i)/40f));
            }
        }

        /// <summary>Blend the tail of an overlong take into its head so that a noise bed loops without a seam.</summary>
        public static float[] Seamless(float[] take,int frames)
        {
            int overlap=take.Length-frames;
            var wave=new float[frames];
            for(int i=0;i<frames;i++){
                float x=take[i];
                if(i<overlap){
                    float angle=PI*.5f*i/overlap;
                    x=x*Sin(angle)+take[frames+i]*Cos(angle);
                }
                wave[i]=x;
            }
            return wave;
        }
    }

    static uint Seed(string key,int channel=0)
    {
        uint hash=2166136261;
        foreach(char c in key)hash=(hash^c)*16777619;
        return hash+(uint)channel*7919u;
    }

    static void Normalise(float[] left,float[]? right,bool loop)
    {
        float peak=1e-6f;
        foreach(float x in left)peak=Max(peak,Abs(x));
        if(right!=null)foreach(float x in right)peak=Max(peak,Abs(x));
        float gain=Peak/peak;
        int fade=Rate/400;
        for(int i=0;i<left.Length;i++){
            // One-shots begin and end in silence. Loops must not be touched at their seam.
            float edge=loop?1:Min(1,Min(i,left.Length-1-i)/(float)fade);
            left[i]*=gain*edge;
            if(right!=null)right[i]*=gain*edge;
        }
    }

    /// <summary>Builds one clip. Unknown keys throw.</summary>
    public static Clip Make(string key)
    {
        bool loop=Array.IndexOf(Loops,key)>=0;
        bool stereo=key is "crickets" or "thunder" or "rumble";
        var left=Channel(key,0);
        var right=stereo?Channel(key,1):null;
        Normalise(left,right,loop);
        return new(key,left,right,loop);
    }

    static float[] Channel(string key,int channel)
    {
        var dice=new Rand(Seed(key,channel));
        switch(key)
        {
            case "bees":{
                // A few wild bees circling near the listener. Whole numbers of cycles close the loop.
                const float seconds=6;
                var reel=new Reel(seconds,true);
                var low=Filter.Low(3200);
                var buzz=new float[reel.Wave.Length];
                for(int bee=0;bee<4;bee++){
                    float pitch=Round((196+dice.Unit()*62)*seconds)/seconds;
                    int slow=2+dice.Below(3),fast=7+dice.Below(6),drift=1+dice.Below(3);
                    float a=dice.Unit()*Tau,b=dice.Unit()*Tau,c=dice.Unit()*Tau,level=.45f+.55f*dice.Unit(),phase=0;
                    for(int i=0;i<buzz.Length;i++){
                        float t=i/(float)Rate;
                        float hz=pitch*(1+.05f*Sin(Tau*slow/seconds*t+a)+.022f*Sin(Tau*fast/seconds*t+b));
                        phase+=Tau*hz/Rate;
                        float near=.5f+.5f*Sin(Tau*drift/seconds*t+c);
                        float wing=0;
                        for(int h=1;h<=9;h++)wing+=Sin(h*phase)/Pow(h,1.12f);
                        buzz[i]+=level*near*near*wing;
                    }
                }
                // Run the filter once around the loop first so that its state matches at the seam.
                for(int pass=0;pass<2;pass++)
                    for(int i=0;i<buzz.Length;i++){float y=low.Run(buzz[i]);if(pass==1)reel.Wave[i]=y;}
                return reel.Wave;
            }
            case "crickets":{
                const float seconds=8;
                var reel=new Reel(seconds,true);
                for(int cricket=0;cricket<6;cricket++){
                    float carrier=4250+dice.Unit()*950,level=Pow(.3f+.7f*dice.Unit(),2);
                    int chirps=19+dice.Below(9),syllables=3+dice.Below(2);
                    float period=seconds/chirps,rest=dice.Unit();
                    for(int n=0;n<chirps;n++){
                        // Every cricket falls silent for a moment now and then.
                        if(Wind.Noise(Seed(key,channel),cricket,n/5,3)<.2f+.25f*rest)continue;
                        float start=n*period+dice.Bipolar()*.008f;
                        for(int s=0;s<syllables;s++){
                            int first=(int)((start+s*.031f)*Rate),frames=(int)(.018f*Rate);
                            for(int i=0;i<frames;i++){
                                float u=i/(float)frames,window=Sin(PI*u);
                                reel.Add(first+i,level*window*window*Sin(Tau*carrier*(1-.03f*u)*i/Rate)*(s==0?.7f:1));
                            }
                        }
                    }
                }
                return reel.Wave;
            }
            case "frogs":{
                const float seconds=10;
                var reel=new Reel(seconds,true);
                float[] pitch=[1,.87f,1.15f],level=[1,.55f,.38f],begin=[.4f,3.9f,6.6f];
                for(int frog=0;frog<3;frog++)
                    for(int bout=0;bout<2;bout++){
                        int notes=4+dice.Below(4);
                        float start=begin[frog]+bout*(3.6f+dice.Unit()*1.2f),rate=3.3f*Sqrt(pitch[frog]);
                        for(int n=0;n<notes;n++){
                            int first=(int)((start+n/rate)*Rate),frames=(int)(.115f*Rate);
                            float carrier=1040*pitch[frog]*(1+dice.Bipolar()*.012f);
                            for(int i=0;i<frames;i++){
                                float t=i/(float)Rate,u=i/(float)frames;
                                float pulse=.5f-.5f*Cos(Tau*57*t);
                                float voice=Sin(Tau*carrier*t)+.42f*Sin(Tau*2*carrier*t)+.5f*Sin(Tau*.5f*carrier*t);
                                reel.Add(first+i,level[frog]*Pow(Sin(PI*u),.6f)*pulse*pulse*voice*(n==0?.7f:1));
                            }
                        }
                    }
                return reel.Wave;
            }
            case "rustle":{
                // Foliage moving in gusts. The swells repeat with the loop, the fine flutter is noise.
                const float seconds=8;
                int frames=(int)(seconds*Rate),overlap=Rate/2;
                var take=new float[frames+overlap];
                var band=Filter.Band(2700,.7f);var high=Filter.High(950);
                float a=dice.Unit()*Tau,b=dice.Unit()*Tau,c=dice.Unit()*Tau,flutter=0;
                for(int i=0;i<take.Length;i++){
                    float t=(i%frames)/(float)Rate;
                    float gust=.5f+.27f*Sin(Tau*1/seconds*t+a)+.15f*Sin(Tau*3/seconds*t+b)+.08f*Sin(Tau*4/seconds*t+c);
                    flutter+=(dice.Bipolar()-flutter)*.006f;
                    float leaves=high.Run(band.Run(dice.Bipolar()));
                    take[i]=leaves*(.22f+.78f*gust*gust)*(1+Math.Clamp(flutter*14,-.6f,.9f));
                }
                return Reel.Seamless(take,frames);
            }
            case "pane":{
                // Rain on the panes of a greenhouse: many small bright taps over a thin wash.
                const float seconds=6;
                var reel=new Reel(seconds,true);
                for(int drop=0;drop<290;drop++){
                    float at=dice.Unit()*seconds,size=dice.Unit();
                    reel.Ping(at,2100+dice.Unit()*2500,.004f+.006f*size,.25f+.75f*size*size);
                    reel.Burst(ref dice,at,.004f,5200,1.2f,.5f*size,.0015f);
                }
                int overlap=Rate/2;
                var wash=new float[reel.Wave.Length+overlap];
                var band=Filter.Band(3300,.55f);
                for(int i=0;i<wash.Length;i++)wash[i]=band.Run(dice.Bipolar())*.07f;
                var bed=Reel.Seamless(wash,reel.Wave.Length);
                for(int i=0;i<bed.Length;i++)reel.Wave[i]+=bed[i];
                return reel.Wave;
            }
            case "drip":{
                const float seconds=7;
                var reel=new Reel(seconds,true);
                float at=.2f;
                while(at<seconds-.25f){
                    float pitch=dice.Below(3)==0?1.32f:1,size=.55f+.45f*dice.Unit();
                    reel.Tone(at,.05f,760*pitch,1260*pitch,size,.002f,.034f,curve:.6f);
                    reel.Burst(ref dice,at,.014f,3100,1,.2f*size,.004f);
                    at+=.34f+dice.Unit()*.62f;
                }
                return reel.Wave;
            }
            case "barrel":{
                // Roof water running down the pipe into a half-full rain barrel: a thin stream and gurgles in the hollow body.
                const float seconds=7;
                int frames=(int)(seconds*Rate),overlap=Rate/2;
                var take=new float[frames+overlap];
                var stream=Filter.Band(1900,.8f);var body=Filter.Band(310,3.5f);
                float a=dice.Unit()*Tau,b=dice.Unit()*Tau;
                for(int i=0;i<take.Length;i++){
                    float t=(i%frames)/(float)Rate,white=dice.Bipolar();
                    float flow=.75f+.17f*Sin(Tau*2/seconds*t+a)+.08f*Sin(Tau*5/seconds*t+b);
                    take[i]=(stream.Run(white)*.24f+body.Run(white)*.9f)*flow;
                }
                var reel=new Reel(seconds,true);
                var bed=Reel.Seamless(take,frames);
                for(int i=0;i<frames;i++)reel.Wave[i]=bed[i];
                for(int n=0;n<46;n++){
                    float pitch=330+dice.Unit()*560,size=.25f+.75f*dice.Unit();
                    reel.Tone(dice.Unit()*seconds,.03f+.03f*size,pitch,pitch*(1.5f+.5f*dice.Unit()),.3f*size,.003f,.02f,curve:.7f);
                }
                return reel.Wave;
            }
            case "shore":{
                // Small waves on a pond bank with a little foam and a few bubbles.
                const float seconds=9;
                int frames=(int)(seconds*Rate),overlap=Rate/2;
                var take=new float[frames+overlap];
                var low=Filter.Low(640);var foam=Filter.Band(1850,.6f);
                float a=dice.Unit()*Tau,b=dice.Unit()*Tau;
                for(int i=0;i<take.Length;i++){
                    float t=(i%frames)/(float)Rate;
                    float wave=Pow(Max(0,Sin(Tau*4/seconds*t+a)),3)+.6f*Pow(Max(0,Sin(Tau*7/seconds*t+b)),3);
                    float white=dice.Bipolar();
                    take[i]=low.Run(white)*(.18f+wave)+foam.Run(white)*.3f*wave*wave;
                }
                var reel=new Reel(seconds,true);
                var bed=Reel.Seamless(take,frames);
                for(int i=0;i<frames;i++)reel.Wave[i]=bed[i];
                for(int n=0;n<13;n++){
                    float pitch=410+dice.Unit()*330;
                    reel.Tone(dice.Unit()*seconds,.04f,pitch,pitch*1.9f,.05f+.07f*dice.Unit(),.003f,.03f,curve:.7f);
                }
                return reel.Wave;
            }
            case "murmur":{
                // Several people talking at once, too far away to follow a word.
                const float seconds=9;
                var reel=new Reel(seconds,true);
                (float First,float Second)[] vowels=[(730,1090),(530,1840),(300,2240),(570,840),(320,870),(640,1190)];
                for(int person=0;person<9;person++){
                    float voice=person<5?104+dice.Unit()*36:178+dice.Unit()*52,level=.45f+.55f*dice.Unit();
                    float at=dice.Unit()*1.5f;
                    while(at<seconds){
                        // A phrase of a few syllables, then a breath.
                        int syllables=3+dice.Below(6);
                        float fall=1.08f;
                        for(int s=0;s<syllables&&at<seconds;s++){
                            float length=.11f+.1f*dice.Unit();
                            var (f1,f2)=vowels[dice.Below(vowels.Length)];
                            var first=Filter.Band(f1*(1+dice.Bipolar()*.06f),5);var second=Filter.Band(f2*(1+dice.Bipolar()*.06f),7);
                            float hz=voice*fall*(1+dice.Bipolar()*.07f),phase=0,stress=.6f+.4f*dice.Unit();
                            int start=(int)(at*Rate),frames=(int)(length*Rate),tail=(int)(.03f*Rate);
                            int overtones=Math.Max(1,(int)(2600/hz));
                            for(int i=0;i<frames+tail;i++){
                                float t=i/(float)Rate,source=0;
                                if(i<frames){
                                    phase+=Tau*hz*(1-.06f*t/length)/Rate;
                                    for(int h=1;h<=overtones;h++)source+=Sin(h*phase)/h;
                                    source*=Min(1,t/.025f)*Min(1,(length-t)/.05f);
                                }
                                reel.Add(start+i,level*stress*(first.Run(source)+.6f*second.Run(source)+.05f*source));
                            }
                            at+=length+.02f+.05f*dice.Unit();
                            fall-=.022f;
                        }
                        at+=.22f+dice.Unit()*.75f;
                    }
                }
                var far=Filter.Low(2300);var thin=Filter.High(170);
                for(int pass=0;pass<2;pass++)
                    for(int i=0;i<reel.Wave.Length;i++){float y=thin.Run(far.Run(reel.Wave[i]));if(pass==1)reel.Wave[i]=y;}
                return reel.Wave;
            }
            case "fan":{
                // The cooling unit of a cold room: mains hum, a fan and a faint rattle.
                const float seconds=5;
                int frames=(int)(seconds*Rate),overlap=Rate/2;
                var take=new float[frames+overlap];
                var low=Filter.Low(880);var rattle=Filter.Band(1400,2);
                for(int i=0;i<take.Length;i++){
                    float white=dice.Bipolar();
                    take[i]=low.Run(white)*.5f+rattle.Run(white)*.1f;
                }
                var wave=Reel.Seamless(take,frames);
                for(int i=0;i<frames;i++){
                    float t=i/(float)Rate;
                    wave[i]=wave[i]*(1+.22f*Sin(Tau*24*t))+.05f*(.4f*Sin(Tau*50*t)+.5f*Sin(Tau*100*t)+.3f*Sin(Tau*200*t)+.12f*Sin(Tau*300*t));
                }
                return wave;
            }
            case "tit":{
                var reel=new Reel(1.45f,false);
                for(int n=0;n<3;n++){
                    float at=.03f+n*.44f;
                    reel.Tone(at,.1f,4150,4020,.9f,.008f,.03f,.07f);
                    reel.Tone(at+.14f,.12f,3380,3260,1,.008f,.04f,.07f);
                }
                return reel.Wave;
            }
            case "chiff":{
                var reel=new Reel(2.3f,false);
                for(int n=0;n<9;n++){
                    float pitch=n%2==0?4450:3620;
                    reel.Tone(.03f+n*.24f,.075f,pitch*1.08f,pitch*.86f,n%2==0?.9f:1,.004f,.045f,.06f,curve:.7f);
                }
                return reel.Wave;
            }
            case "blackbird":{
                var reel=new Reel(2.75f,false);
                (float At,float Length,float From,float To)[] notes=[(.03f,.22f,2080,2520),(.26f,.19f,2520,1900),(.52f,.27f,1760,2330),
                    (.8f,.17f,2330,2720),(1.08f,.32f,2040,1690)];
                foreach(var note in notes)reel.Tone(note.At,note.Length,note.From,note.To,1,.025f,.06f,.13f,.03f,vibrato:.012f);
                // The thin, hurried ending that follows each fluted phrase.
                for(int n=0;n<6;n++){
                    float pitch=4600+dice.Unit()*1700;
                    reel.Tone(1.55f+n*.085f,.05f,pitch,pitch*(.86f+.3f*dice.Unit()),.26f,.005f,.02f);
                }
                return reel.Wave;
            }
            case "cuckoo":{
                var reel=new Reel(2.5f,false);
                for(int n=0;n<2;n++){
                    float at=.04f+n*1.18f;
                    reel.Tone(at,.18f,672,660,.9f,.025f,.06f,.24f,.06f);
                    reel.Tone(at+.31f,.27f,545,531,1,.025f,.09f,.24f,.06f);
                }
                return reel.Wave;
            }
            case "sparrow":{
                var reel=new Reel(1.15f,false);
                foreach(float at in new[]{.02f,.25f,.43f,.82f}){
                    float pitch=1+dice.Bipolar()*.06f;
                    reel.Tone(at,.036f,3500*pitch,4800*pitch,.9f,.004f,.008f,.2f,.08f);
                    reel.Tone(at+.034f,.05f,4800*pitch,3250*pitch,1,.003f,.03f,.2f,.08f,tremolo:120,depth:.3f);
                }
                return reel.Wave;
            }
            case "swift":{
                var reel=new Reel(1.45f,false);
                reel.Tone(.02f,.55f,6900,5500,1,.03f,.12f,curve:.35f,tremolo:48,depth:.6f);
                reel.Tone(.72f,.6f,6500,5250,.8f,.03f,.16f,curve:.35f,tremolo:45,depth:.6f);
                return reel.Wave;
            }
            case "pigeon":{
                var reel=new Reel(3.3f,false);
                (float At,float Length,float Pitch,float Gain)[] coos=[(.04f,.28f,468,.7f),(.44f,.56f,498,1),(1.12f,.3f,452,.75f),(1.78f,.28f,468,.7f),(2.22f,.36f,440,.8f)];
                foreach(var coo in coos)reel.Tone(coo.At,coo.Length,coo.Pitch*.97f,coo.Pitch*.95f,coo.Gain,.06f,.1f,.3f,.05f,vibrato:.008f,bend:coo.Pitch*.05f);
                return reel.Wave;
            }
            case "crow":{
                var reel=new Reel(1.65f,false);
                for(int n=0;n<3;n++){
                    int first=(int)((.03f+n*.52f)*Rate),frames=(int)(.31f*Rate);
                    var throat=Filter.Band(1500,3);var beak=Filter.Band(2650,4);var rough=Filter.Low(130);
                    float phase=0;
                    for(int i=0;i<frames+400;i++){
                        float t=i/(float)Rate,u=Min(1,i/(float)frames),source=0;
                        if(i<frames){
                            phase+=Tau*(565-95*u)/Rate;
                            for(int h=1;h<=14;h++)source+=Sin(h*phase)/h;
                            // The hoarseness of the call comes from an irregular flutter of the source.
                            source*=(1+5*rough.Run(dice.Bipolar()))*Min(1,t/.02f)*Min(1,(.31f-t)/.08f);
                        }
                        reel.Add(first+i,(n==1?1:.8f)*(throat.Run(source)+.5f*beak.Run(source)+.08f*source));
                    }
                }
                return reel.Wave;
            }
            case "robin":{
                var reel=new Reel(2.35f,false);
                float at=.03f;
                while(at<2.1f){
                    float length=.05f+.09f*dice.Unit(),pitch=3300+dice.Unit()*3600;
                    bool trill=dice.Below(4)==0;
                    reel.Tone(at,length,pitch,pitch*(.82f+.36f*dice.Unit()),.45f+.55f*dice.Unit(),.006f,.02f,.04f,
                        tremolo:trill?42:0,depth:trill?.7f:0);
                    at+=length+.02f+.05f*dice.Unit();
                }
                return reel.Wave;
            }
            case "owl":{
                // Tawny owl: one long note, a pause, a short one and a quavering close.
                var reel=new Reel(4.3f,false);
                reel.Tone(.05f,.88f,655,610,1,.13f,.25f,.11f,.04f,bend:18);
                reel.Tone(2.4f,.15f,640,625,.65f,.04f,.07f,.11f,.04f);
                reel.Tone(2.82f,1.25f,660,598,1,.1f,.42f,.11f,.04f,tremolo:9.5f,depth:.72f);
                return reel.Wave;
            }
            case "rooster":{
                var reel=new Reel(2.3f,false);
                (float At,float Length,float From,float To)[] cry=[(.03f,.16f,560,705),(.23f,.13f,660,765),(.4f,.2f,720,865),(.64f,1.3f,905,560)];
                foreach(var part in cry){
                    int first=(int)(part.At*Rate),frames=(int)(part.Length*Rate);
                    float phase=0;
                    for(int i=0;i<frames;i++){
                        float t=i/(float)Rate,u=i/(float)frames;
                        // The last cry holds its pitch and only then sinks.
                        float hz=part.Length>1?part.From+(part.To-part.From)*Pow(u,2.6f):part.From+(part.To-part.From)*u;
                        phase+=Tau*hz/Rate;
                        float voice=0;
                        for(int h=1;h<=9&&h*hz<Rate*.45f;h++){
                            float distance=(h*hz-1950)/720;
                            voice+=Sin(h*phase)*(1+2.3f*Exp(-distance*distance))/Pow(h,.6f);
                        }
                        float env=Min(1,t/.02f)*Min(1,(part.Length-t)/(part.Length>1?.4f:.04f));
                        reel.Add(first+i,env*voice*(1-.24f*(.5f+.5f*Sin(Tau*71*t))));
                    }
                }
                return reel.Wave;
            }
            case "thunder" or "rumble":{
                // Thunder is a chain of overlapping low rolls. The near one starts with a crack.
                bool near=key=="thunder";
                float seconds=near?6.8f:5.4f;
                var reel=new Reel(seconds,false);
                var shared=new Rand(Seed(key));
                int rolls=near?9:6;
                for(int roll=0;roll<rolls;roll++){
                    float at=roll==0?.03f:.12f+shared.Unit()*(near?2.9f:2.2f);
                    float cut=(near?95:70)+shared.Unit()*(near?240:130),ring=.45f+shared.Unit()*.95f,gain=(1-.55f*at/3)*(.5f+.5f*shared.Unit());
                    var low=Filter.Low(cut);
                    int first=(int)(at*Rate),frames=(int)(Min(seconds-at,ring*5)*Rate);
                    float rise=.03f+shared.Unit()*.06f,sway=shared.Unit()*Tau;
                    for(int i=0;i<frames;i++){
                        float t=i/(float)Rate;
                        reel.Add(first+i,gain*low.Run(dice.Bipolar())*Min(1,t/rise)*Exp(-t/ring)*(1+.3f*Sin(Tau*2.3f*t+sway)));
                    }
                }
                if(near)reel.Burst(ref dice,.02f,.5f,620,.5f,.5f,.085f);
                for(int i=0;i<reel.Wave.Length;i++)reel.Wave[i]*=Min(1,(reel.Wave.Length-i)/(Rate*1.2f));
                return reel.Wave;
            }
            case "coin":{
                var reel=new Reel(.62f,false);
                reel.Ping(.004f,2960,.045f,.55f);reel.Ping(.004f,4480,.03f,.3f);
                reel.Ping(.09f,3520,.085f,1);reel.Ping(.09f,5320,.05f,.45f);reel.Ping(.09f,7050,.02f,.16f);
                reel.Burst(ref dice,.002f,.006f,6000,1,.25f,.002f);reel.Burst(ref dice,.088f,.006f,6400,1,.3f,.002f);
                return reel.Wave;
            }
            case "notice":{
                var reel=new Reel(.95f,false);
                reel.Ping(.005f,880,.17f,.8f);reel.Ping(.005f,880*2.76f,.045f,.16f);
                reel.Ping(.125f,1318.5f,.21f,1);reel.Ping(.125f,1318.5f*2.76f,.05f,.18f);
                return reel.Wave;
            }
            case "warn":{
                var reel=new Reel(.85f,false);
                reel.Ping(.005f,659.3f,.13f,1);reel.Ping(.005f,1318.5f,.06f,.2f);
                reel.Ping(.18f,523.3f,.17f,1);reel.Ping(.18f,1046.5f,.07f,.2f);
                reel.Burst(ref dice,.003f,.02f,900,1,.3f,.006f);reel.Burst(ref dice,.178f,.02f,800,1,.3f,.006f);
                return reel.Wave;
            }
            case "deny":{
                var reel=new Reel(.3f,false);
                reel.Tone(.003f,.075f,196,128,1,.004f,.05f,.2f);
                reel.Tone(.1f,.085f,164,108,.8f,.004f,.06f,.2f);
                reel.Burst(ref dice,.002f,.012f,700,1,.2f,.004f);
                return reel.Wave;
            }
            case "done":{
                var reel=new Reel(1.7f,false);
                float[] pitch=[1046.5f,1318.5f,1568,2093];
                for(int n=0;n<pitch.Length;n++){
                    float at=.005f+n*.095f,ring=n==pitch.Length-1?.33f:.2f;
                    reel.Ping(at,pitch[n],ring,n==pitch.Length-1?1:.8f);
                    reel.Ping(at,pitch[n]*2.76f,ring*.25f,.14f);
                }
                return reel.Wave;
            }
            case "scythe":{
                // One sweep of the blade through tall grass.
                var reel=new Reel(.52f,false);
                var dull=Filter.Band(1700,1);var keen=Filter.Band(3900,1.2f);
                for(int i=0;i<reel.Wave.Length;i++){
                    float u=i/(float)reel.Wave.Length,white=dice.Bipolar();
                    float edge=Sin(PI*Min(1,u*1.15f));
                    reel.Wave[i]=Pow(Sin(PI*u),1.5f)*(dull.Run(white)*(1-edge)+keen.Run(white)*edge);
                }
                return reel.Wave;
            }
            case "snip":{
                var reel=new Reel(.2f,false);
                reel.Burst(ref dice,.002f,.006f,5200,1,.6f,.002f);reel.Ping(.002f,3100,.011f,.7f);
                reel.Burst(ref dice,.047f,.009f,4300,1,.8f,.003f);reel.Ping(.047f,2480,.018f,1);
                return reel.Wave;
            }
            case "clink":{
                var reel=new Reel(.45f,false);
                reel.Ping(.003f,2350,.07f,1);reel.Ping(.003f,3720,.04f,.4f);
                reel.Ping(.125f,2610,.045f,.5f);reel.Ping(.125f,4210,.025f,.2f);
                return reel.Wave;
            }
            case "snow":{
                // A step in snow: the crust gives way in two or three small breaks.
                var reel=new Reel(.27f,false);
                foreach(float at in new[]{.002f,.05f,.108f}){
                    reel.Burst(ref dice,at,.09f,1150,.6f,at<.01f?1:.7f,.028f);
                    reel.Burst(ref dice,at,.06f,330,.7f,.6f,.03f);
                }
                for(int n=0;n<22;n++)reel.Burst(ref dice,dice.Unit()*.19f,.004f,2500+dice.Unit()*1500,2,.4f,.0012f);
                return reel.Wave;
            }
            case "puddle":{
                var reel=new Reel(.32f,false);
                reel.Burst(ref dice,.002f,.2f,1500,.7f,1,.05f);
                reel.Tone(.002f,.09f,128,84,.5f,.004f,.06f);
                reel.Tone(.045f,.04f,520,930,.22f,.003f,.03f,curve:.7f);
                reel.Tone(.11f,.04f,610,1090,.16f,.003f,.03f,curve:.7f);
                return reel.Wave;
            }
            default:throw new ArgumentException($"Unbekannter Klang {key}.",nameof(key));
        }
    }
}
