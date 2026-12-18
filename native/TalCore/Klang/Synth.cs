using static System.Math;  // ↳ Importiert System.Math

namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Every tone of the game is computed here. No recording, sample library or
// engine type is involved, so the same code renders in the game and in tests.
// Rendering never reads or advances the farm's clock or random stream.
public struct Rand  // ↳ Definiert die Wertstruktur Rand
{  // ↳ Beginn von Rand
    uint state;  // ↳ Legt state vom Typ uint an
    public Rand(uint seed){  // ↳ Initialisiert eine Instanz von Rand
        state=unchecked(seed*2654435761u+0x9e3779b9u);  // ↳ Setzt state auf unchecked(seed*2654435761u+0x9e3779b9u)
        if(state==0)state=0x6d2b79f5u;  // ↳ Setzt state auf 0x6d2b79f5u, falls state==0
    }  // ↳ Ende von Rand
    public uint Next(){  // ↳ Definiert Next mit Rückgabetyp uint
        state^=state<<13;state^=state>>17;state^=state<<5;  // ↳ Aktualisiert state über ^= mit state<<13
        return state;  // ↳ Liefert state
    }  // ↳ Ende von Next
    /// <summary>Uniform in [0,1).</summary>
    public float Unit()=>(Next()>>8)*(1f/16777216);  // ↳ Unit liefert (Next()>>8)*(1f/16777216)
    /// <summary>Uniform in [-1,1).</summary>
    public float Bipolar()=>Unit()*2-1;  // ↳ Bipolar liefert Unit()*2-1
    public float Between(float low,float high)=>low+(high-low)*Unit();  // ↳ Between liefert low+(high-low)*Unit()
    public int Below(int count)=>(int)((ulong)Next()*(uint)count>>32);  // ↳ Below liefert (int)((ulong)Next()*(uint)count>>32)
}  // ↳ Ende von Rand

/// <summary>One note or event. Time in seconds, pan from -1 (left) to 1 (right), send is the share that reaches the room.</summary>
public readonly record struct Voice(double At,double Hz,double Seconds,float Gain,float Pan=0,float Send=.25f);  // ↳ Definiert den Datensatz Voice

/// <summary>A stereo work tape with one shared room send.</summary>
public sealed class Tape  // ↳ Definiert die Klasse Tape
{  // ↳ Beginn von Tape
    public readonly int Rate,Frames;  // ↳ Legt Rate, Frames vom Typ int an
    public readonly float[] Left,Right,Send;  // ↳ Legt Left, Right, Send vom Typ float[] an
    public double Seconds=>Frames/(double)Rate;  // ↳ Seconds liefert Frames/(double)Rate
    public Tape(double seconds,int rate=44100)  // ↳ Initialisiert eine Instanz von Tape
    {  // ↳ Beginn von Tape
        if(!(seconds>0&&seconds<=600)||rate is <8000 or >48000)throw new ArgumentOutOfRangeException(nameof(seconds));  // ↳ Lehnt die Eingabe mit ArgumentOutOfRangeException ab, falls !(seconds>0&&seconds<=600)||rate is…
        Rate=rate;Frames=(int)Ceiling(seconds*rate);  // ↳ Setzt Rate auf rate
        Left=new float[Frames];Right=new float[Frames];Send=new float[Frames];  // ↳ Setzt Left auf new float[Frames]
    }  // ↳ Ende von Tape
    /// <summary>Equal-power position of a mono source.</summary>
    public static (float Left,float Right) Place(float pan)  // ↳ Definiert Place mit Rückgabetyp (float Left,float Right)
    {  // ↳ Beginn von Place
        double angle=(Math.Clamp(pan,-1,1)+1)*PI/4;  // ↳ Initialisiert angle mit (Math.Clamp(pan,-1,1)+1)*PI/4
        return ((float)Cos(angle),(float)Sin(angle));  // ↳ Liefert ((float)Cos(angle),(float)Sin(angle))
    }  // ↳ Ende von Place
    public int Index(double seconds)=>(int)Round(seconds*Rate);  // ↳ Index liefert (int)Round(seconds*Rate)
}  // ↳ Ende von Tape

public static class Synth  // ↳ Definiert die Klasse Synth
{  // ↳ Beginn von Synth
    public static double Midi(double note)=>440*Pow(2,(note-69)/12);  // ↳ Midi liefert 440*Pow(2,(note-69)/12)
    public static float Db(double decibel)=>(float)Pow(10,decibel/20);  // ↳ Db liefert (float)Pow(10,decibel/20)
    static float Smooth(float edge0,float edge1,float x){  // ↳ Definiert Smooth mit Rückgabetyp float
        float t=Math.Clamp((x-edge0)/(edge1-edge0),0,1);  // ↳ Initialisiert t mit den begrenzten Wert aus ((x-edge0)/(edge1-edge0),0,1)
        return t*t*(3-2*t);  // ↳ Liefert t*t*(3-2*t)
    }  // ↳ Ende von Smooth

    // ---------------------------------------------------------------- strings

    /// <summary>
    /// A plucked string after Karplus and Strong with a tuned loop: a damping
    /// low-pass sets how fast the overtones fade and a first-order all-pass
    /// supplies the fractional delay, so high notes stay in tune.
    /// </summary>
    /// <param name="ring">Seconds until the fundamental of a2 has faded by 60 dB.</param>
    /// <param name="shine">Seconds until the range around 2.5 kHz has faded by 60 dB.</param>
    /// <param name="pick">Plucking point along the string, 0.5 is the middle.</param>
    public static void Pluck(Tape tape,in Voice v,float ring=4.4f,float shine=1.15f,float pick=.17f,float touch=.6f,uint seed=1)  // ↳ Definiert die Aktion Pluck
    {  // ↳ Beginn von Pluck
        int rate=tape.Rate;  // ↳ Initialisiert rate mit tape.Rate
        double hz=v.Hz,period=rate/hz;  // ↳ Legt hz, period vom Typ double an
        if(period<4||v.Gain<=0)return;  // ↳ Beendet den Aufruf, falls period<4||v.Gain<=0
        // Higher strings are shorter and lose their energy sooner.
        double fundamental=ring*Pow(110/hz,.42);  // ↳ Initialisiert fundamental mit ring*Pow(110/hz,.42)
        double rho=Pow(10,-3/(hz*fundamental));  // ↳ Initialisiert rho mit Pow(10,-3/(hz*fundamental))
        // Solve the one-pole coefficient for the wanted loss per period at the reference frequency.
        double reference=Math.Clamp(2500,hz*2,rate*.4),omega=Tau*reference/rate;  // ↳ Legt reference, omega vom Typ double an
        double wanted=Pow(10,-3/(hz*Max(.05,shine*Pow(220/hz,.18))))/rho;  // ↳ Initialisiert wanted mit Pow(10,-3/(hz*Max(.05,shine*Pow(220/hz,.18…
        double a=0;  // ↳ Initialisiert a mit 0
        if(wanted<1){  // ↳ Führt den Zweig aus, wenn wanted<1
            double g2=wanted*wanted,b=1-g2*Cos(omega),c=1-g2;  // ↳ Legt g2, b, c vom Typ double an
            a=Math.Clamp((b-Sqrt(Max(0,b*b-c*c)))/c,0,.97);  // ↳ Setzt a auf den begrenzten Wert aus ((b-Sqrt(Max(0,b*b-c*c)))/c,0,.97)
        }  // ↳ Ende von Bedingung wanted<1
        double w0=Tau*hz/rate;  // ↳ Initialisiert w0 mit Tau*hz/rate
        double filterDelay=a>0?Atan2(a*Sin(w0),1-a*Cos(w0))/w0:0;  // ↳ Initialisiert filterDelay mit je nach a>0 entweder Atan2(a*Sin(w0)… oder 0
        int n=(int)Floor(period-filterDelay-.1);  // ↳ Initialisiert n mit (int)Floor(period-filterDelay-.1)
        if(n<2)return;  // ↳ Beendet den Aufruf, falls n<2
        double fraction=period-n-filterDelay;  // ↳ Initialisiert fraction mit period-n-filterDelay
        double allpass=(1-fraction)/(1+fraction);  // ↳ Initialisiert allpass mit (1-fraction)/(1+fraction)
        var line=new float[n];  // ↳ Initialisiert line mit new float[n]
        var dice=new Rand(seed);  // ↳ Initialisiert dice mit ein neues Objekt vom Typ Rand
        // Excitation: a softened noise burst, shaped by the plucking point.
        float colour=.08f+.84f*Math.Clamp(touch,0,1),low=0;  // ↳ Legt colour, low vom Typ float an
        var burst=new float[n];  // ↳ Initialisiert burst mit new float[n]
        for(int pass=0;pass<2;pass++)  // ↳ Wiederholt den Schritt, solange pass<2
            for(int i=0;i<n;i++){  // ↳ Wiederholt den Schritt, solange i<n
                float white=pass==0?dice.Bipolar():burst[i];  // ↳ Initialisiert white mit je nach pass==0 entweder dice.Bipolar() oder burst[i]
                low+=(white-low)*colour;burst[i]=low;  // ↳ Ergänzt low um (white-low)*colour
            }  // ↳ Ende von Zählschleife
        int comb=Math.Clamp((int)Round(pick*n),1,n-1);  // ↳ Initialisiert comb mit den begrenzten Wert aus ((int)Round(pick*n),1,n-1)
        double mean=0,peak=1e-9;  // ↳ Legt mean, peak vom Typ double an
        for(int i=0;i<n;i++){line[i]=burst[i]-burst[(i-comb+n)%n];mean+=line[i];}  // ↳ Wiederholt den Schritt, solange i<n
        mean/=n;  // ↳ Teilt mean durch n
        for(int i=0;i<n;i++){line[i]-=(float)mean;peak=Max(peak,Abs(line[i]));}  // ↳ Wiederholt den Schritt, solange i<n
        float scale=(float)(1/peak);  // ↳ Initialisiert scale mit (float)(1/peak)
        for(int i=0;i<n;i++)line[i]*=scale;  // ↳ Wiederholt den Schritt, solange i<n

        int start=tape.Index(v.At),hold=(int)(v.Seconds*rate);  // ↳ Legt start, hold vom Typ int an
        // Stop computing once the string is inaudible.
        int natural=(int)(rate*Min(12,fundamental*1.15));  // ↳ Initialisiert natural mit (int)(rate*Min(12,fundamental*1.15))
        int release=(int)(rate*.11);  // ↳ Initialisiert release mit (int)(rate*.11)
        int total=Min(natural,hold+release*6);  // ↳ Initialisiert total mit Min(natural,hold+release*6)
        var (left,right)=Tape.Place(v.Pan);  // ↳ Setzt var (left,right) auf Tape.Place(v.Pan)
        float gl=v.Gain*left,gr=v.Gain*right,gs=v.Gain*v.Send;  // ↳ Legt gl, gr, gs vom Typ float an
        double state=0,lastIn=0,lastOut=0,damper=1,damping=Exp(-1.0/release);  // ↳ Legt state, lastIn, lastOut, damper, damping vom Typ double an
        double tone=0,toneCut=1-Exp(-Tau*6500/rate);  // ↳ Legt tone, toneCut vom Typ double an
        int index=0,fade=Max(1,rate/900);  // ↳ Legt index, fade vom Typ int an
        for(int i=0;i<total;i++){  // ↳ Wiederholt den Schritt, solange i<total
            int at=start+i;  // ↳ Initialisiert at mit start+i
            double delayed=line[index];  // ↳ Initialisiert delayed mit line[index]
            state+=(1-a)*(delayed-state);  // ↳ Ergänzt state um (1-a)*(delayed-state)
            double lossy=rho*state;  // ↳ Initialisiert lossy mit rho*state
            double tuned=allpass*lossy+lastIn-allpass*lastOut;  // ↳ Initialisiert tuned mit allpass*lossy+lastIn-allpass*lastOut
            lastIn=lossy;lastOut=tuned;  // ↳ Setzt lastIn auf lossy
            line[index]=(float)tuned;  // ↳ Setzt line[index] auf (float)tuned
            if(++index==n)index=0;  // ↳ Setzt index auf 0, falls ++index==n
            if(i>=hold)damper*=damping;  // ↳ Multipliziert damper mit damping, falls i>=hold
            tone+=(delayed-tone)*toneCut;  // ↳ Ergänzt tone um (delayed-tone)*toneCut
            if((uint)at>=(uint)tape.Frames)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls (uint)at>=(uint)tape.Frames
            float sample=(float)(tone*damper)*Min(1f,(float)i/fade);  // ↳ Initialisiert sample mit (float)(tone*damper)*Min(1f,(float)i/fade)
            tape.Left[at]+=sample*gl;tape.Right[at]+=sample*gr;tape.Send[at]+=sample*gs;  // ↳ Ergänzt tape.Left[at] um sample*gl
        }  // ↳ Ende von Zählschleife
    }  // ↳ Ende von Pluck

    // ---------------------------------------------------------------- partials

    /// <summary>One decaying sine partial as a two-multiply resonator.</summary>
    static void Partial(Tape tape,int start,int hold,double hz,double amplitude,double tau,double tau2,double share2,  // ↳ Definiert die Aktion Partial
        double phase,float left,float right,float send,int attack,double releaseTau)  // ↳ Übernimmt phase vom Typ double
    {  // ↳ Beginn von Partial
        int rate=tape.Rate;  // ↳ Initialisiert rate mit tape.Rate
        if(hz>=rate*.46||amplitude<=1e-6)return;  // ↳ Beendet den Aufruf, falls hz>=rate*.46||amplitude<=1e-6
        double w=Tau*hz/rate,k=2*Cos(w);  // ↳ Legt w, k vom Typ double an
        double y1=Sin(phase-w),y2=Sin(phase-2*w);  // ↳ Legt y1, y2 vom Typ double an
        double e1=amplitude*(1-share2),e2=amplitude*share2;  // ↳ Legt e1, e2 vom Typ double an
        double d1=Exp(-1/(tau*rate)),d2=share2>0?Exp(-1/(tau2*rate)):0;  // ↳ Legt d1, d2 vom Typ double an
        double damper=1,damping=Exp(-1/(releaseTau*rate));  // ↳ Legt damper, damping vom Typ double an
        int total=hold+(int)(releaseTau*rate*7);  // ↳ Initialisiert total mit hold+(int)(releaseTau*rate*7)
        // The slower stage decides how long the partial stays audible.
        double slow=share2>0?tau2:tau;  // ↳ Initialisiert slow mit je nach share2>0 entweder tau2 oder tau
        total=Min(total,(int)(slow*rate*Log(Max(2,amplitude/2e-5))));  // ↳ Setzt total auf Min(total,(int)(slow*rate*Log(Max(2…
        for(int i=0;i<total;i++){  // ↳ Wiederholt den Schritt, solange i<total
            double y=k*y1-y2;y2=y1;y1=y;  // ↳ Initialisiert y mit k*y1-y2
            double env=e1+e2;  // ↳ Initialisiert env mit e1+e2
            e1*=d1;e2*=d2;  // ↳ Multipliziert e1 mit d1
            if(i>=hold){damper*=damping;if(damper<1e-4)break;}  // ↳ Führt den Zweig aus, wenn i>=hold
            int at=start+i;  // ↳ Initialisiert at mit start+i
            if((uint)at>=(uint)tape.Frames)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls (uint)at>=(uint)tape.Frames
            float sample=(float)(y*env*damper);  // ↳ Initialisiert sample mit (float)(y*env*damper)
            if(i<attack)sample*=.5f-.5f*(float)Cos(PI*i/attack);  // ↳ Multipliziert sample mit .5f-.5f*(float)Cos(PI*i/attack…, falls i<attack
            tape.Left[at]+=sample*left;tape.Right[at]+=sample*right;tape.Send[at]+=sample*send;  // ↳ Ergänzt tape.Left[at] um sample*left
        }  // ↳ Ende von Zählschleife
    }  // ↳ Ende von Partial

    /// <summary>A short band of noise, for hammer felt, mallets and breath.</summary>
    static void Thump(Tape tape,int start,double centre,double seconds,float gain,float left,float right,float send,uint seed)  // ↳ Definiert die Aktion Thump
    {  // ↳ Beginn von Thump
        int rate=tape.Rate,total=(int)(seconds*rate*6);  // ↳ Legt rate, total vom Typ int an
        var dice=new Rand(seed);  // ↳ Initialisiert dice mit ein neues Objekt vom Typ Rand
        double lowCut=1-Exp(-Tau*centre*1.6/rate),highCut=1-Exp(-Tau*centre*.45/rate);  // ↳ Legt lowCut, highCut vom Typ double an
        double low=0,high=0,env=1,decay=Exp(-1/(seconds*rate));  // ↳ Legt low, high, env, decay vom Typ double an
        for(int i=0;i<total;i++){  // ↳ Wiederholt den Schritt, solange i<total
            double white=dice.Bipolar();  // ↳ Initialisiert white mit dice.Bipolar()
            low+=(white-low)*lowCut;high+=(low-high)*highCut;  // ↳ Ergänzt low um (white-low)*lowCut
            float sample=(float)((low-high)*env)*gain*Min(1f,i/24f);  // ↳ Initialisiert sample mit (float)((low-high)*env)*gain*Min(1f,i/24f)
            env*=decay;  // ↳ Multipliziert env mit decay
            int at=start+i;  // ↳ Initialisiert at mit start+i
            if((uint)at>=(uint)tape.Frames)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls (uint)at>=(uint)tape.Frames
            tape.Left[at]+=sample*left;tape.Right[at]+=sample*right;tape.Send[at]+=sample*send;  // ↳ Ergänzt tape.Left[at] um sample*left
        }  // ↳ Ende von Zählschleife
    }  // ↳ Ende von Thump

    /// <summary>
    /// A felt-damped upright: slightly stretched partials, two strings per
    /// note in the middle register and a fast and a slow decay per partial.
    /// </summary>
    public static void Piano(Tape tape,in Voice v,float felt=.6f,uint seed=1)  // ↳ Definiert die Aktion Piano
    {  // ↳ Beginn von Piano
        int rate=tape.Rate;  // ↳ Initialisiert rate mit tape.Rate
        double f0=v.Hz;  // ↳ Initialisiert f0 mit v.Hz
        if(f0<20||f0>rate*.4||v.Gain<=0)return;  // ↳ Beendet den Aufruf, falls f0<20||f0>rate*.4||v.Gain<=0
        int count=Min(12,(int)(.44*rate/f0));  // ↳ Initialisiert count mit Min(12,(int)(.44*rate/f0))
        double stretch=.00009+.00026*Pow(f0/261.63,1.35);  // ↳ Initialisiert stretch mit .00009+.00026*Pow(f0/261.63,1.35)
        double sustain=Math.Clamp(2.6*Pow(261.63/f0,.62),.5,7.5);  // ↳ Initialisiert sustain mit den begrenzten Wert aus (2.6*Pow(261.63/f0,.62),.5,7.5)
        int start=tape.Index(v.At),hold=(int)(v.Seconds*rate);  // ↳ Legt start, hold vom Typ int an
        var (left,right)=Tape.Place(v.Pan);  // ↳ Setzt var (left,right) auf Tape.Place(v.Pan)
        var dice=new Rand(seed);  // ↳ Initialisiert dice mit ein neues Objekt vom Typ Rand
        // Softer notes are darker, as with a real hammer.
        double tilt=.18+.4*Math.Clamp(felt,0,1)+.25*(1-Math.Clamp(v.Gain*2.2f,0,1));  // ↳ Initialisiert tilt mit .18+.4*Math.Clamp(felt,0,1)+.25*(1-Math…
        double norm=0;  // ↳ Initialisiert norm mit 0
        for(int k=1;k<=count;k++)norm+=Pow(k,-1.05)*Exp(-(k-1)*tilt);  // ↳ Wiederholt den Schritt, solange k<=count
        for(int k=1;k<=count;k++){  // ↳ Wiederholt den Schritt, solange k<=count
            double fk=k*f0*Sqrt(1+stretch*k*k);  // ↳ Initialisiert fk mit k*f0*Sqrt(1+stretch*k*k)
            double amp=Pow(k,-1.05)*Exp(-(k-1)*tilt)*(.34+.66*Abs(Sin(PI*k*.121)))/norm;  // ↳ Initialisiert amp mit Pow(k,-1.05)*Exp(-(k-1)*tilt)*(.34+.66*Abs…
            double tau=sustain/(1+.44*(k-1));  // ↳ Initialisiert tau mit sustain/(1+.44*(k-1))
            int strings=k<=4&&f0>90?2:1;  // ↳ Initialisiert strings mit je nach k<=4&&f0>90 entweder 2 oder 1
            // One hammer sets both strings of a note moving together. Their slight mistuning then lets the tone breathe.
            double phase=dice.Unit()*Tau;  // ↳ Initialisiert phase mit dice.Unit()*Tau
            for(int s=0;s<strings;s++){  // ↳ Wiederholt den Schritt, solange s<strings
                double cents=strings==1?0:(s==0?-1:1)*(.3+.06*k)+dice.Bipolar()*.08;  // ↳ Initialisiert cents mit je nach strings==1 entweder 0 oder (s==0?-1:1)*(.3+…
                double hz=fk*Pow(2,cents/1200);  // ↳ Initialisiert hz mit fk*Pow(2,cents/1200)
                float spread=strings==1?0:(s==0?-.12f:.12f);  // ↳ Initialisiert spread mit je nach strings==1 entweder 0 oder (s==0?-.12f:.12f)
                double share=strings==1?1:s==0?.66:.34;  // ↳ Initialisiert share mit je nach strings==1 entweder 1 oder s==0?.66:.34
                var (l,r)=Tape.Place(v.Pan+spread);  // ↳ Setzt var (l,r) auf Tape.Place(v.Pan+spread)
                Partial(tape,start,hold,hz,v.Gain*amp*share,tau*.34,tau*1.55,.34,phase,  // ↳ Ruft Partial auf
                    l,r,v.Send*.5f*(l+r),(int)(rate*(.0035+.004*felt)),.13);  // ↳ Übergibt l
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Zählschleife
        Thump(tape,start,Math.Clamp(f0*2.4,260,1900),.011,v.Gain*.085f*(1.2f-felt),left,right,v.Send,seed^0x51ed27u);  // ↳ Ruft Thump auf
    }  // ↳ Ende von Piano

    public enum Metal { Glockenspiel, Celesta, MusicBox, Marimba, Kalimba, Vibes }  // ↳ Definiert die Aufzählung Metal

    /// <summary>Struck bars and tines: a few inharmonic partials that ring out on their own.</summary>
    public static void Bar(Tape tape,in Voice v,Metal kind,uint seed=1)  // ↳ Definiert die Aktion Bar
    {  // ↳ Beginn von Bar
        int rate=tape.Rate;  // ↳ Initialisiert rate mit tape.Rate
        double f0=v.Hz;  // ↳ Initialisiert f0 mit v.Hz
        if(f0<30||v.Gain<=0)return;  // ↳ Beendet den Aufruf, falls f0<30||v.Gain<=0
        // Ratio, level and relative ring time of each mode.
        ReadOnlySpan<double> modes=kind switch{  // ↳ Initialisiert modes mit den passenden Fall für kind
            Metal.Glockenspiel=>[1,1,1, 2.756,.30,.42, 5.404,.11,.2, 8.933,.035,.1],  // ↳ Für Metal.Glockenspiel gilt [1,1,1, 2.756,.30,.42, 5.404,.11,.2, 8.933…
            Metal.Celesta=>[1,1,1, 2.0,.07,.55, 4.02,.13,.3, 6.27,.028,.14],  // ↳ Für Metal.Celesta gilt [1,1,1, 2.0,.07,.55, 4.02,.13,.3, 6.27,…
            Metal.MusicBox=>[1,1,1, 2.01,.05,.5, 6.27,.085,.16, 3.0,.04,.4],  // ↳ Für Metal.MusicBox gilt [1,1,1, 2.01,.05,.5, 6.27,.085,.16, 3.0,…
            Metal.Marimba=>[1,1,1, 3.932,.24,.2, 9.2,.055,.07],  // ↳ Für Metal.Marimba gilt [1,1,1, 3.932,.24,.2, 9.2,.055,.07]
            Metal.Kalimba=>[1,1,1, 2.0,.09,.5, 5.86,.14,.09, 13.3,.03,.03],  // ↳ Für Metal.Kalimba gilt [1,1,1, 2.0,.09,.5, 5.86,.14,.09, 13.3,.03…
            _=>[1,1,1, 4.0,.16,.5, 10.1,.04,.16]  // ↳ Für _ gilt [1,1,1, 4.0,.16,.5, 10.1,.04,.16]
        };  // ↳ Ende von Bar
        // Seconds until the lowest mode has faded by 60 dB.
        double fade=kind switch{  // ↳ Initialisiert fade mit den passenden Fall für kind
            Metal.Glockenspiel=>5.2*Pow(880/f0,.45),Metal.Celesta=>4.2*Pow(660/f0,.4),  // ↳ Für Metal.Glockenspiel gilt 5.2*Pow(880/f0,.45)
            Metal.MusicBox=>3.3*Pow(880/f0,.35),Metal.Marimba=>1.5*Pow(330/f0,.6),  // ↳ Für Metal.MusicBox gilt 3.3*Pow(880/f0,.35)
            Metal.Kalimba=>3.1*Pow(440/f0,.35),_=>7.5*Pow(440/f0,.3)};  // ↳ Für Metal.Kalimba gilt 3.1*Pow(440/f0,.35)
        double ring=Math.Clamp(fade,.5,11)/6.908;  // ↳ Initialisiert ring mit Math.Clamp(fade,.5,11)/6.908
        int start=tape.Index(v.At),hold=(int)(v.Seconds*rate);  // ↳ Legt start, hold vom Typ int an
        var (left,right)=Tape.Place(v.Pan);  // ↳ Setzt var (left,right) auf Tape.Place(v.Pan)
        var dice=new Rand(seed);  // ↳ Initialisiert dice mit ein neues Objekt vom Typ Rand
        float send=v.Send;  // ↳ Initialisiert send mit v.Send
        int attack=(int)(rate*(kind is Metal.Marimba or Metal.Celesta or Metal.Vibes?.0032:.0012));  // ↳ Initialisiert attack mit (int)(rate*(kind is Metal.Marimba or Metal…
        double release=kind is Metal.Celesta or Metal.Vibes?.22:ring;  // ↳ Initialisiert release mit je nach kind is Metal.Celesta or… entweder .22 oder ring
        for(int m=0;m+2<modes.Length;m+=3)  // ↳ Wiederholt den Schritt, solange m+2<modes.Length
            Partial(tape,start,hold,f0*modes[m],v.Gain*modes[m+1],ring*modes[m+2],1,0,  // ↳ Ruft Partial auf
                m==0?0:dice.Unit()*Tau,left,right,send,attack,release);  // ↳ Übergibt m==0?0:dice.Unit()*Tau
        double mallet=kind switch{Metal.Marimba=>.045,Metal.Kalimba=>.03,Metal.Celesta=>.025,Metal.Vibes=>.02,_=>.05};  // ↳ Initialisiert mallet mit den passenden Fall für kind
        Thump(tape,start,Math.Clamp(f0*(kind==Metal.Marimba?1.6:3.2),300,5200),.004,v.Gain*(float)mallet*4,left,right,send,seed^0x2f6e2b1u);  // ↳ Ruft Thump auf
    }  // ↳ Ende von Bar

    // ---------------------------------------------------------------- wavetables

    public const int TableSize=2048;  // ↳ Initialisiert TableSize mit 2048
    /// <summary>One cycle built from the given harmonic levels, with a guard sample for interpolation.</summary>
    public static float[] Wave(ReadOnlySpan<double> harmonics)  // ↳ Definiert Wave mit Rückgabetyp float[]
    {  // ↳ Beginn von Wave
        var table=new float[TableSize+1];  // ↳ Initialisiert table mit new float[TableSize+1]
        double peak=1e-9;  // ↳ Initialisiert peak mit 1e-9
        var cycle=new double[TableSize];  // ↳ Initialisiert cycle mit new double[TableSize]
        for(int h=0;h<harmonics.Length;h++){  // ↳ Wiederholt den Schritt, solange h<harmonics.Length
            if(harmonics[h]==0)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls harmonics[h]==0
            for(int i=0;i<TableSize;i++)cycle[i]+=harmonics[h]*Sin(Tau*(h+1)*i/TableSize);  // ↳ Wiederholt den Schritt, solange i<TableSize
        }  // ↳ Ende von Zählschleife
        foreach(double x in cycle)peak=Max(peak,Abs(x));  // ↳ Verarbeitet jedes x aus cycle
        for(int i=0;i<TableSize;i++)table[i]=(float)(cycle[i]/peak);  // ↳ Wiederholt den Schritt, solange i<TableSize
        table[TableSize]=table[0];  // ↳ Setzt table[TableSize] auf table[0]
        return table;  // ↳ Liefert table
    }  // ↳ Ende von Wave
    static readonly Lazy<float[]> strings=new(()=>Wave([1,.52,.34,.2,.15,.085,.07,.04,.03,.018]));  // ↳ Initialisiert strings mit eine neue Instanz mit (()=>Wave([1,.52,.34,.2,.15,.085,.07,.04,…
    static readonly Lazy<float[]> warm=new(()=>Wave([1,.3,.2,.07,.05,.02,.012]));  // ↳ Initialisiert warm mit eine neue Instanz mit (()=>Wave([1,.3,.2,.07,.05,.02,.012]))
    static readonly Lazy<float[]> reed=new(()=>Wave([1,.3,.1,.035,.012]));  // ↳ Initialisiert reed mit eine neue Instanz mit (()=>Wave([1,.3,.1,.035,.012]))
    static readonly Lazy<float[]> upright=new(()=>Wave([1,.56,.22,.11,.045,.02]));  // ↳ Initialisiert upright mit eine neue Instanz mit (()=>Wave([1,.56,.22,.11,.045,.02]))
    /// <summary>A bowed ensemble for sustained chords.</summary>
    public static float[] Strings=>strings.Value;  // ↳ Strings liefert strings.Value
    /// <summary>A soft, nearly sine-like sustained tone.</summary>
    public static float[] Warm=>warm.Value;  // ↳ Warm liefert warm.Value

    static float Read(float[] table,double phase)  // ↳ Definiert Read mit Rückgabetyp float
    {  // ↳ Beginn von Read
        double position=phase*TableSize;  // ↳ Initialisiert position mit phase*TableSize
        int i=(int)position;  // ↳ Initialisiert i mit (int)position
        float f=(float)(position-i);  // ↳ Initialisiert f mit (float)(position-i)
        i&=TableSize-1;  // ↳ Aktualisiert i über &= mit TableSize-1
        return table[i]+(table[i+1]-table[i])*f;  // ↳ Liefert table[i]+(table[i+1]-table[i])*f
    }  // ↳ Ende von Read

    /// <summary>Three slightly detuned players per note, with slow swells.</summary>
    public static void Pad(Tape tape,in Voice v,float[] table,float attack=1.3f,float release=2.2f,float cents=6,uint seed=1)  // ↳ Definiert die Aktion Pad
    {  // ↳ Beginn von Pad
        int rate=tape.Rate;  // ↳ Initialisiert rate mit tape.Rate
        if(v.Hz<20||v.Hz>rate*.2||v.Gain<=0)return;  // ↳ Beendet den Aufruf, falls v.Hz<20||v.Hz>rate*.2||v.Gain<=0
        int start=tape.Index(v.At),hold=(int)(v.Seconds*rate),rise=Max(1,(int)(attack*rate)),fall=Max(1,(int)(release*rate));  // ↳ Legt start, hold, rise, fall vom Typ int an
        var dice=new Rand(seed);  // ↳ Initialisiert dice mit ein neues Objekt vom Typ Rand
        for(int player=0;player<3;player++){  // ↳ Wiederholt den Schritt, solange player<3
            double hz=v.Hz*Pow(2,(player-1)*cents/1200+dice.Bipolar()*.6/1200);  // ↳ Initialisiert hz mit v.Hz*Pow(2,(player-1)*cents/1200+dice…
            double phase=dice.Unit(),step=hz/rate;  // ↳ Legt phase, step vom Typ double an
            double swell=dice.Unit()*Tau,swellStep=Tau*(.07+.06*dice.Unit())/rate;  // ↳ Legt swell, swellStep vom Typ double an
            var (left,right)=Tape.Place(v.Pan+(player-1)*.55f);  // ↳ Setzt var (left,right) auf Tape.Place(v.Pan+(player-1)*.55f)
            float gain=v.Gain/3f;  // ↳ Initialisiert gain mit v.Gain/3f
            for(int i=0;i<hold+fall;i++){  // ↳ Wiederholt den Schritt, solange i<hold+fall
                int at=start+i;  // ↳ Initialisiert at mit start+i
                phase+=step;if(phase>=1)phase-=1;  // ↳ Ergänzt phase um step
                swell+=swellStep;  // ↳ Ergänzt swell um swellStep
                if((uint)at>=(uint)tape.Frames)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls (uint)at>=(uint)tape.Frames
                float env=i<rise?.5f-.5f*(float)Cos(PI*i/rise):1;  // ↳ Initialisiert env mit je nach i<rise entweder .5f-.5f*(float… oder 1
                if(i>=hold)env*=.5f+.5f*(float)Cos(PI*(i-hold)/fall);  // ↳ Multipliziert env mit .5f+.5f*(float)Cos(PI*(i-hold…, falls i>=hold
                float sample=Read(table,phase)*env*gain*(1+.13f*(float)Sin(swell));  // ↳ Initialisiert sample mit Read(table,phase)*env*gain*(1+.13f*(float…
                tape.Left[at]+=sample*left;tape.Right[at]+=sample*right;tape.Send[at]+=sample*v.Send*.7f;  // ↳ Ergänzt tape.Left[at] um sample*left
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Zählschleife
    }  // ↳ Ende von Pad

    /// <summary>A breathy whistle: a clean tone with delayed vibrato and air around it.</summary>
    public static void Flute(Tape tape,in Voice v,float breath=.07f,float vibrato=.0042f,uint seed=1)  // ↳ Definiert die Aktion Flute
    {  // ↳ Beginn von Flute
        int rate=tape.Rate;  // ↳ Initialisiert rate mit tape.Rate
        if(v.Hz<60||v.Hz>rate*.2||v.Gain<=0)return;  // ↳ Beendet den Aufruf, falls v.Hz<60||v.Hz>rate*.2||v.Gain<=0
        int start=tape.Index(v.At),hold=(int)(v.Seconds*rate),rise=(int)(.075*rate),fall=(int)(.16*rate);  // ↳ Legt start, hold, rise, fall vom Typ int an
        var dice=new Rand(seed);  // ↳ Initialisiert dice mit ein neues Objekt vom Typ Rand
        var (left,right)=Tape.Place(v.Pan);  // ↳ Setzt var (left,right) auf Tape.Place(v.Pan)
        var table=reed.Value;  // ↳ Initialisiert table mit reed.Value
        double phase=dice.Unit(),wobble=dice.Unit()*Tau,rateHz=4.7+.7*dice.Unit();  // ↳ Legt phase, wobble, rateHz vom Typ double an
        double air=0,body=0,airCut=1-Exp(-Tau*Min(4200,v.Hz*3.5)/rate),bodyCut=1-Exp(-Tau*v.Hz*1.2/rate);  // ↳ Legt air, body, airCut, bodyCut vom Typ double an
        for(int i=0;i<hold+fall;i++){  // ↳ Wiederholt den Schritt, solange i<hold+fall
            int at=start+i;  // ↳ Initialisiert at mit start+i
            double seconds=(double)i/rate;  // ↳ Initialisiert seconds mit (double)i/rate
            // Vibrato sets in after the tone has settled.
            double depth=vibrato*Smooth(.16f,.55f,(float)seconds);  // ↳ Initialisiert depth mit vibrato*Smooth(.16f,.55f,(float)seconds)
            wobble+=Tau*rateHz/rate;  // ↳ Ergänzt wobble um Tau*rateHz/rate
            phase+=v.Hz*(1+depth*Sin(wobble))/rate;if(phase>=1)phase-=1;  // ↳ Ergänzt phase um v.Hz*(1+depth*Sin(wobble)…
            double white=dice.Bipolar();  // ↳ Initialisiert white mit dice.Bipolar()
            air+=(white-air)*airCut;body+=(air-body)*bodyCut;  // ↳ Ergänzt air um (white-air)*airCut
            if((uint)at>=(uint)tape.Frames)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls (uint)at>=(uint)tape.Frames
            float env=i<rise?.5f-.5f*(float)Cos(PI*i/rise):1;  // ↳ Initialisiert env mit je nach i<rise entweder .5f-.5f*(float… oder 1
            if(i>=hold)env*=.5f+.5f*(float)Cos(PI*(i-hold)/fall);  // ↳ Multipliziert env mit .5f+.5f*(float)Cos(PI*(i-hold…, falls i>=hold
            float chiff=1+2.6f*(float)Exp(-seconds*38);  // ↳ Initialisiert chiff mit 1+2.6f*(float)Exp(-seconds*38)
            float sample=(Read(table,phase)*(1+.05f*(float)Sin(wobble*.5))+(float)(air-body)*breath*chiff)*env*v.Gain;  // ↳ Initialisiert sample mit (Read(table,phase)*(1+.05f*(float)Sin…
            tape.Left[at]+=sample*left;tape.Right[at]+=sample*right;tape.Send[at]+=sample*v.Send;  // ↳ Ergänzt tape.Left[at] um sample*left
        }  // ↳ Ende von Zählschleife
    }  // ↳ Ende von Flute

    /// <summary>A plucked double bass, rounded off so that it carries without booming.</summary>
    public static void Bass(Tape tape,in Voice v,uint seed=1)  // ↳ Definiert die Aktion Bass
    {  // ↳ Beginn von Bass
        int rate=tape.Rate;  // ↳ Initialisiert rate mit tape.Rate
        if(v.Hz<25||v.Hz>400||v.Gain<=0)return;  // ↳ Beendet den Aufruf, falls v.Hz<25||v.Hz>400||v.Gain<=0
        int start=tape.Index(v.At),hold=(int)(v.Seconds*rate),rise=(int)(.009*rate),fall=(int)(.2*rate);  // ↳ Legt start, hold, rise, fall vom Typ int an
        var (left,right)=Tape.Place(v.Pan);  // ↳ Setzt var (left,right) auf Tape.Place(v.Pan)
        var table=upright.Value;  // ↳ Initialisiert table mit upright.Value
        double phase=0,step=v.Hz/rate,decay=Exp(-1/(1.15*rate)),level=1;  // ↳ Legt phase, step, decay, level vom Typ double an
        double tone=0,cut=1-Exp(-Tau*Min(900,v.Hz*7)/rate);  // ↳ Legt tone, cut vom Typ double an
        for(int i=0;i<hold+fall;i++){  // ↳ Wiederholt den Schritt, solange i<hold+fall
            int at=start+i;  // ↳ Initialisiert at mit start+i
            phase+=step;if(phase>=1)phase-=1;  // ↳ Ergänzt phase um step
            level*=decay;  // ↳ Multipliziert level mit decay
            // The brightness of the pluck falls away faster than the note.
            double open=.25+.75*Exp(-(double)i/(rate*.09));  // ↳ Initialisiert open mit .25+.75*Exp(-(double)i/(rate*.09))
            tone+=(Read(table,phase)-tone)*Min(1,cut*(1+3*open));  // ↳ Ergänzt tone um (Read(table,phase)-tone)*Min(1…
            if((uint)at>=(uint)tape.Frames)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls (uint)at>=(uint)tape.Frames
            float env=(float)(.34+.66*level)*(i<rise?(float)i/rise:1);  // ↳ Initialisiert env mit (float)(.34+.66*level)*(i<rise?(float…
            if(i>=hold)env*=.5f+.5f*(float)Cos(PI*(i-hold)/fall);  // ↳ Multipliziert env mit .5f+.5f*(float)Cos(PI*(i-hold…, falls i>=hold
            float sample=(float)tone*env*v.Gain;  // ↳ Initialisiert sample mit (float)tone*env*v.Gain
            tape.Left[at]+=sample*left;tape.Right[at]+=sample*right;tape.Send[at]+=sample*v.Send;  // ↳ Ergänzt tape.Left[at] um sample*left
        }  // ↳ Ende von Zählschleife
    }  // ↳ Ende von Bass

    // ---------------------------------------------------------------- room and master

    /// <summary>
    /// A feedback delay network with eight lines and a Householder matrix.
    /// It replaces the dry room send of a tape by a diffuse stereo tail.
    /// </summary>
    public static void Room(Tape tape,float seconds=2.1f,float wet=.3f,float damping=.34f,float preDelay=.018f)  // ↳ Definiert die Aktion Room
    {  // ↳ Beginn von Room
        int rate=tape.Rate,frames=tape.Frames;  // ↳ Legt rate, frames vom Typ int an
        ReadOnlySpan<int> primes=[1423,1637,1877,2063,2281,2539,2819,3181];  // ↳ Initialisiert primes mit [1423,1637,1877,2063,2281,2539,2819,3181]
        ReadOnlySpan<int> diffusion=[142,107,379,277];  // ↳ Initialisiert diffusion mit [142,107,379,277]
        const int lines=8;  // ↳ Initialisiert lines mit 8
        var delay=new float[lines][];var gain=new float[lines];var at=new int[lines];var tone=new float[lines];  // ↳ Initialisiert delay mit new float[lines][]
        for(int i=0;i<lines;i++){  // ↳ Wiederholt den Schritt, solange i<lines
            int length=(int)Round(primes[i]*(rate/44100.0));  // ↳ Initialisiert length mit (int)Round(primes[i]*(rate/44100.0))
            delay[i]=new float[length];  // ↳ Setzt delay[i] auf new float[length]
            gain[i]=(float)Pow(10,-3.0*length/(rate*seconds));  // ↳ Setzt gain[i] auf (float)Pow(10,-3.0*length/(rate*seconds))
        }  // ↳ Ende von Zählschleife
        var smear=new float[diffusion.Length][];var smearAt=new int[diffusion.Length];  // ↳ Initialisiert smear mit new float[diffusion.Length][]
        for(int i=0;i<diffusion.Length;i++)smear[i]=new float[Max(2,(int)Round(diffusion[i]*(rate/44100.0)))];  // ↳ Wiederholt den Schritt, solange i<diffusion.Length
        var early=new float[Max(1,(int)(preDelay*rate))];int earlyAt=0;  // ↳ Initialisiert early mit new float[Max(1,(int)(preDelay*rate))]
        float lowCut=(float)(1-Exp(-Tau*170/rate)),low=0;  // ↳ Legt lowCut, low vom Typ float an
        Span<float> output=stackalloc float[lines];  // ↳ Initialisiert output mit stackalloc float[lines]
        for(int n=0;n<frames;n++){  // ↳ Wiederholt den Schritt, solange n<frames
            // Keep the low end of the room clear and delay it behind the direct sound.
            float input=tape.Send[n];  // ↳ Initialisiert input mit tape.Send[n]
            low+=(input-low)*lowCut;input-=low;  // ↳ Ergänzt low um (input-low)*lowCut
            float delayedInput=early[earlyAt];early[earlyAt]=input;if(++earlyAt==early.Length)earlyAt=0;  // ↳ Initialisiert delayedInput mit early[earlyAt]
            float x=delayedInput;  // ↳ Initialisiert x mit delayedInput
            for(int i=0;i<smear.Length;i++){  // ↳ Wiederholt den Schritt, solange i<smear.Length
                var buffer=smear[i];int p=smearAt[i];  // ↳ Initialisiert buffer mit smear[i]
                float stored=buffer[p],y=stored-.62f*x;  // ↳ Legt stored, y vom Typ float an
                buffer[p]=x+.62f*y;  // ↳ Setzt buffer[p] auf x+.62f*y
                if(++p==buffer.Length)p=0;  // ↳ Setzt p auf 0, falls ++p==buffer.Length
                smearAt[i]=p;x=y;  // ↳ Setzt smearAt[i] auf p
            }  // ↳ Ende von Zählschleife
            float sum=0;  // ↳ Initialisiert sum mit 0
            for(int i=0;i<lines;i++){  // ↳ Wiederholt den Schritt, solange i<lines
                float value=delay[i][at[i]];  // ↳ Initialisiert value mit delay[i][at[i]]
                tone[i]+=(value-tone[i])*(1-damping);  // ↳ Ergänzt tone[i] um (value-tone[i])*(1-damping)
                output[i]=tone[i]*gain[i];sum+=output[i];  // ↳ Setzt output[i] auf tone[i]*gain[i]
            }  // ↳ Ende von Zählschleife
            sum*=2f/lines;  // ↳ Multipliziert sum mit 2f/lines
            float leftOut=0,rightOut=0;  // ↳ Legt leftOut, rightOut vom Typ float an
            for(int i=0;i<lines;i++){  // ↳ Wiederholt den Schritt, solange i<lines
                delay[i][at[i]]=x+output[i]-sum;  // ↳ Setzt delay[i][at[i]] auf x+output[i]-sum
                if(++at[i]==delay[i].Length)at[i]=0;  // ↳ Setzt at[i] auf 0, falls ++at[i]==delay[i].Length
                leftOut+=(i&1)==0?output[i]:-output[i];  // ↳ Ergänzt leftOut um (i&1)==0?output[i]:-output[i]
                rightOut+=(i&2)==0?output[i]:-output[i];  // ↳ Ergänzt rightOut um (i&2)==0?output[i]:-output[i]
            }  // ↳ Ende von Zählschleife
            tape.Left[n]+=leftOut*wet*.5f;tape.Right[n]+=rightOut*wet*.5f;  // ↳ Ergänzt tape.Left[n] um leftOut*wet*.5f
        }  // ↳ Ende von Zählschleife
    }  // ↳ Ende von Room

    public readonly record struct Loudness(float Peak,float Rms,float Balance,float Offset);  // ↳ Definiert den Datensatz Loudness

    /// <summary>Peak, loudness of the sounding parts, channel balance and constant offset.</summary>
    public static Loudness Measure(ReadOnlySpan<float> left,ReadOnlySpan<float> right)  // ↳ Definiert Measure mit Rückgabetyp Loudness
    {  // ↳ Beginn von Measure
        double peak=0,sum=0,sumLeft=0,sumRight=0,offset=0;  // ↳ Legt peak, sum, sumLeft, sumRight, offset vom Typ double an
        long active=0;  // ↳ Initialisiert active mit 0
        for(int i=0;i<left.Length;i++){  // ↳ Wiederholt den Schritt, solange i<left.Length
            double l=left[i],r=right[i];  // ↳ Legt l, r vom Typ double an
            peak=Max(peak,Max(Abs(l),Abs(r)));  // ↳ Setzt peak auf Max(peak,Max(Abs(l),Abs(r)))
            offset+=l+r;  // ↳ Ergänzt offset um l+r
            double power=l*l+r*r;  // ↳ Initialisiert power mit l*l+r*r
            sumLeft+=l*l;sumRight+=r*r;  // ↳ Ergänzt sumLeft um l*l
            // Silence between phrases must not make a piece look quieter than it sounds.
            if(power>2e-7){sum+=power;active+=2;}  // ↳ Führt den Zweig aus, wenn power>2e-7
        }  // ↳ Ende von Zählschleife
        double total=sumLeft+sumRight;  // ↳ Initialisiert total mit sumLeft+sumRight
        return new((float)peak,active==0?0:(float)Sqrt(sum/active),  // ↳ Liefert eine neue Instanz mit ((float)peak,active==0?0:(float)Sqrt…
            total<=0?0:(float)((sumRight-sumLeft)/total),left.Length==0?0:(float)(offset/(2.0*left.Length)));  // ↳ Übergibt total<=0?0:(float)((sumRight-sumLeft…
    }  // ↳ Ende von Measure

    /// <summary>
    /// Bring a tape to the wanted loudness, keep the peaks below the ceiling
    /// with a smooth knee and return interleaved 16-bit samples with dither.
    /// </summary>
    public static byte[] Master(Tape tape,float rmsDb=-21,float ceilingDb=-1.5f,double fadeIn=.01,double fadeOut=.05,bool stereo=true,uint seed=7)  // ↳ Definiert Master mit Rückgabetyp byte[]
    {  // ↳ Beginn von Master
        int frames=tape.Frames,rate=tape.Rate;  // ↳ Legt frames, rate vom Typ int an
        // Remove any constant offset and rumble below the audible range.
        float cut=(float)(1-Exp(-Tau*24/rate)),lowLeft=0,lowRight=0;  // ↳ Legt cut, lowLeft, lowRight vom Typ float an
        for(int i=0;i<frames;i++){  // ↳ Wiederholt den Schritt, solange i<frames
            lowLeft+=(tape.Left[i]-lowLeft)*cut;tape.Left[i]-=lowLeft;  // ↳ Ergänzt lowLeft um (tape.Left[i]-lowLeft)*cut
            lowRight+=(tape.Right[i]-lowRight)*cut;tape.Right[i]-=lowRight;  // ↳ Ergänzt lowRight um (tape.Right[i]-lowRight)*cut
        }  // ↳ Ende von Zählschleife
        var level=Measure(tape.Left,tape.Right);  // ↳ Initialisiert level mit Measure(tape.Left,tape.Right)
        float gain=level.Rms<=0?0:Db(rmsDb)/level.Rms,ceiling=Db(ceilingDb),knee=ceiling*.72f;  // ↳ Legt gain, ceiling, knee vom Typ float an
        int rise=Max(1,(int)(fadeIn*rate)),fall=Max(1,(int)(fadeOut*rate));  // ↳ Legt rise, fall vom Typ int an
        var dice=new Rand(seed);  // ↳ Initialisiert dice mit ein neues Objekt vom Typ Rand
        int channels=stereo?2:1;  // ↳ Initialisiert channels mit je nach stereo entweder 2 oder 1
        var bytes=new byte[frames*channels*2];  // ↳ Initialisiert bytes mit new byte[frames*channels*2]
        float Limit(float x){  // ↳ Definiert die lokale Funktion Limit
            float magnitude=Abs(x);  // ↳ Initialisiert magnitude mit Abs(x)
            if(magnitude<=knee)return x;  // ↳ Liefert x, falls magnitude<=knee
            // Above the knee the curve bends towards the ceiling without ever reaching it.
            float over=(magnitude-knee)/(ceiling-knee);  // ↳ Initialisiert over mit (magnitude-knee)/(ceiling-knee)
            return Sign(x)*(knee+(ceiling-knee)*(float)Tanh(over));  // ↳ Liefert Sign(x)*(knee+(ceiling-knee)*(float)Tanh…
        }  // ↳ Ende von Limit
        for(int i=0;i<frames;i++){  // ↳ Wiederholt den Schritt, solange i<frames
            float fade=Min(1f,(float)i/rise)*Min(1f,(float)(frames-1-i)/fall);  // ↳ Initialisiert fade mit Min(1f,(float)i/rise)*Min(1f,(float)…
            float l=Limit(tape.Left[i]*gain)*fade,r=Limit(tape.Right[i]*gain)*fade;  // ↳ Legt l, r vom Typ float an
            if(!stereo){l=(l+r)*.5f;}  // ↳ Führt den Zweig aus, wenn !stereo
            for(int c=0;c<channels;c++){  // ↳ Wiederholt den Schritt, solange c<channels
                float value=(c==0?l:r)*32767f+dice.Unit()-dice.Unit();  // ↳ Initialisiert value mit (c==0?l:r)*32767f+dice.Unit()-dice.Unit()
                short pcm=(short)Math.Clamp((int)MathF.Round(value),short.MinValue,short.MaxValue);  // ↳ Initialisiert pcm mit (short)Math.Clamp((int)MathF.Round(value)…
                System.Buffers.Binary.BinaryPrimitives.WriteInt16LittleEndian(bytes.AsSpan((i*channels+c)*2),pcm);  // ↳ Ruft WriteInt16LittleEndian auf
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Zählschleife
        return bytes;  // ↳ Liefert bytes
    }  // ↳ Ende von Master
}  // ↳ Ende von Synth
