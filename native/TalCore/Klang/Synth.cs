using static System.Math;

namespace Tal;

// Every tone of the game is computed here. No recording, sample library or
// engine type is involved, so the same code renders in the game and in tests.
// Rendering never reads or advances the farm's clock or random stream.
public struct Rand
{
    uint state;
    public Rand(uint seed){
        state=unchecked(seed*2654435761u+0x9e3779b9u);
        if(state==0)state=0x6d2b79f5u;
    }
    public uint Next(){
        state^=state<<13;state^=state>>17;state^=state<<5;
        return state;
    }
    /// <summary>Uniform in [0,1).</summary>
    public float Unit()=>(Next()>>8)*(1f/16777216);
    /// <summary>Uniform in [-1,1).</summary>
    public float Bipolar()=>Unit()*2-1;
    public float Between(float low,float high)=>low+(high-low)*Unit();
    public int Below(int count)=>(int)((ulong)Next()*(uint)count>>32);
}

/// <summary>One note or event. Time in seconds, pan from -1 (left) to 1 (right), send is the share that reaches the room.</summary>
public readonly record struct Voice(double At,double Hz,double Seconds,float Gain,float Pan=0,float Send=.25f);

/// <summary>A stereo work tape with one shared room send.</summary>
public sealed class Tape
{
    public readonly int Rate,Frames;
    public readonly float[] Left,Right,Send;
    public double Seconds=>Frames/(double)Rate;
    public Tape(double seconds,int rate=44100)
    {
        if(!(seconds>0&&seconds<=600)||rate is <8000 or >48000)throw new ArgumentOutOfRangeException(nameof(seconds));
        Rate=rate;Frames=(int)Ceiling(seconds*rate);
        Left=new float[Frames];Right=new float[Frames];Send=new float[Frames];
    }
    /// <summary>Equal-power position of a mono source.</summary>
    public static (float Left,float Right) Place(float pan)
    {
        double angle=(Math.Clamp(pan,-1,1)+1)*PI/4;
        return ((float)Cos(angle),(float)Sin(angle));
    }
    public int Index(double seconds)=>(int)Round(seconds*Rate);
}

public static class Synth
{
    public static double Midi(double note)=>440*Pow(2,(note-69)/12);
    public static float Db(double decibel)=>(float)Pow(10,decibel/20);
    static float Smooth(float edge0,float edge1,float x){
        float t=Math.Clamp((x-edge0)/(edge1-edge0),0,1);
        return t*t*(3-2*t);
    }

    // ---------------------------------------------------------------- strings

    /// <summary>
    /// A plucked string after Karplus and Strong with a tuned loop: a damping
    /// low-pass sets how fast the overtones fade and a first-order all-pass
    /// supplies the fractional delay, so high notes stay in tune.
    /// </summary>
    /// <param name="ring">Seconds until the fundamental of a2 has faded by 60 dB.</param>
    /// <param name="shine">Seconds until the range around 2.5 kHz has faded by 60 dB.</param>
    /// <param name="pick">Plucking point along the string, 0.5 is the middle.</param>
    public static void Pluck(Tape tape,in Voice v,float ring=4.4f,float shine=1.15f,float pick=.17f,float touch=.6f,uint seed=1)
    {
        int rate=tape.Rate;
        double hz=v.Hz,period=rate/hz;
        if(period<4||v.Gain<=0)return;
        // Higher strings are shorter and lose their energy sooner.
        double fundamental=ring*Pow(110/hz,.42);
        double rho=Pow(10,-3/(hz*fundamental));
        // Solve the one-pole coefficient for the wanted loss per period at the reference frequency.
        double reference=Math.Clamp(2500,hz*2,rate*.4),omega=Tau*reference/rate;
        double wanted=Pow(10,-3/(hz*Max(.05,shine*Pow(220/hz,.18))))/rho;
        double a=0;
        if(wanted<1){
            double g2=wanted*wanted,b=1-g2*Cos(omega),c=1-g2;
            a=Math.Clamp((b-Sqrt(Max(0,b*b-c*c)))/c,0,.97);
        }
        double w0=Tau*hz/rate;
        double filterDelay=a>0?Atan2(a*Sin(w0),1-a*Cos(w0))/w0:0;
        int n=(int)Floor(period-filterDelay-.1);
        if(n<2)return;
        double fraction=period-n-filterDelay;
        double allpass=(1-fraction)/(1+fraction);
        var line=new float[n];
        var dice=new Rand(seed);
        // Excitation: a softened noise burst, shaped by the plucking point.
        float colour=.08f+.84f*Math.Clamp(touch,0,1),low=0;
        var burst=new float[n];
        for(int pass=0;pass<2;pass++)
            for(int i=0;i<n;i++){
                float white=pass==0?dice.Bipolar():burst[i];
                low+=(white-low)*colour;burst[i]=low;
            }
        int comb=Math.Clamp((int)Round(pick*n),1,n-1);
        double mean=0,peak=1e-9;
        for(int i=0;i<n;i++){line[i]=burst[i]-burst[(i-comb+n)%n];mean+=line[i];}
        mean/=n;
        for(int i=0;i<n;i++){line[i]-=(float)mean;peak=Max(peak,Abs(line[i]));}
        float scale=(float)(1/peak);
        for(int i=0;i<n;i++)line[i]*=scale;

        int start=tape.Index(v.At),hold=(int)(v.Seconds*rate);
        // Stop computing once the string is inaudible.
        int natural=(int)(rate*Min(12,fundamental*1.15));
        int release=(int)(rate*.11);
        int total=Min(natural,hold+release*6);
        var (left,right)=Tape.Place(v.Pan);
        float gl=v.Gain*left,gr=v.Gain*right,gs=v.Gain*v.Send;
        double state=0,lastIn=0,lastOut=0,damper=1,damping=Exp(-1.0/release);
        double tone=0,toneCut=1-Exp(-Tau*6500/rate);
        int index=0,fade=Max(1,rate/900);
        for(int i=0;i<total;i++){
            int at=start+i;
            double delayed=line[index];
            state+=(1-a)*(delayed-state);
            double lossy=rho*state;
            double tuned=allpass*lossy+lastIn-allpass*lastOut;
            lastIn=lossy;lastOut=tuned;
            line[index]=(float)tuned;
            if(++index==n)index=0;
            if(i>=hold)damper*=damping;
            tone+=(delayed-tone)*toneCut;
            if((uint)at>=(uint)tape.Frames)continue;
            float sample=(float)(tone*damper)*Min(1f,(float)i/fade);
            tape.Left[at]+=sample*gl;tape.Right[at]+=sample*gr;tape.Send[at]+=sample*gs;
        }
    }

    // ---------------------------------------------------------------- partials

    /// <summary>One decaying sine partial as a two-multiply resonator.</summary>
    static void Partial(Tape tape,int start,int hold,double hz,double amplitude,double tau,double tau2,double share2,
        double phase,float left,float right,float send,int attack,double releaseTau)
    {
        int rate=tape.Rate;
        if(hz>=rate*.46||amplitude<=1e-6)return;
        double w=Tau*hz/rate,k=2*Cos(w);
        double y1=Sin(phase-w),y2=Sin(phase-2*w);
        double e1=amplitude*(1-share2),e2=amplitude*share2;
        double d1=Exp(-1/(tau*rate)),d2=share2>0?Exp(-1/(tau2*rate)):0;
        double damper=1,damping=Exp(-1/(releaseTau*rate));
        int total=hold+(int)(releaseTau*rate*7);
        // The slower stage decides how long the partial stays audible.
        double slow=share2>0?tau2:tau;
        total=Min(total,(int)(slow*rate*Log(Max(2,amplitude/2e-5))));
        for(int i=0;i<total;i++){
            double y=k*y1-y2;y2=y1;y1=y;
            double env=e1+e2;
            e1*=d1;e2*=d2;
            if(i>=hold){damper*=damping;if(damper<1e-4)break;}
            int at=start+i;
            if((uint)at>=(uint)tape.Frames)continue;
            float sample=(float)(y*env*damper);
            if(i<attack)sample*=.5f-.5f*(float)Cos(PI*i/attack);
            tape.Left[at]+=sample*left;tape.Right[at]+=sample*right;tape.Send[at]+=sample*send;
        }
    }

    /// <summary>A short band of noise, for hammer felt, mallets and breath.</summary>
    static void Thump(Tape tape,int start,double centre,double seconds,float gain,float left,float right,float send,uint seed)
    {
        int rate=tape.Rate,total=(int)(seconds*rate*6);
        var dice=new Rand(seed);
        double lowCut=1-Exp(-Tau*centre*1.6/rate),highCut=1-Exp(-Tau*centre*.45/rate);
        double low=0,high=0,env=1,decay=Exp(-1/(seconds*rate));
        for(int i=0;i<total;i++){
            double white=dice.Bipolar();
            low+=(white-low)*lowCut;high+=(low-high)*highCut;
            float sample=(float)((low-high)*env)*gain*Min(1f,i/24f);
            env*=decay;
            int at=start+i;
            if((uint)at>=(uint)tape.Frames)continue;
            tape.Left[at]+=sample*left;tape.Right[at]+=sample*right;tape.Send[at]+=sample*send;
        }
    }

    /// <summary>
    /// A felt-damped upright: slightly stretched partials, two strings per
    /// note in the middle register and a fast and a slow decay per partial.
    /// </summary>
    public static void Piano(Tape tape,in Voice v,float felt=.6f,uint seed=1)
    {
        int rate=tape.Rate;
        double f0=v.Hz;
        if(f0<20||f0>rate*.4||v.Gain<=0)return;
        int count=Min(12,(int)(.44*rate/f0));
        double stretch=.00009+.00026*Pow(f0/261.63,1.35);
        double sustain=Math.Clamp(2.6*Pow(261.63/f0,.62),.5,7.5);
        int start=tape.Index(v.At),hold=(int)(v.Seconds*rate);
        var (left,right)=Tape.Place(v.Pan);
        var dice=new Rand(seed);
        // Softer notes are darker, as with a real hammer.
        double tilt=.18+.4*Math.Clamp(felt,0,1)+.25*(1-Math.Clamp(v.Gain*2.2f,0,1));
        double norm=0;
        for(int k=1;k<=count;k++)norm+=Pow(k,-1.05)*Exp(-(k-1)*tilt);
        for(int k=1;k<=count;k++){
            double fk=k*f0*Sqrt(1+stretch*k*k);
            double amp=Pow(k,-1.05)*Exp(-(k-1)*tilt)*(.34+.66*Abs(Sin(PI*k*.121)))/norm;
            double tau=sustain/(1+.44*(k-1));
            int strings=k<=4&&f0>90?2:1;
            // One hammer sets both strings of a note moving together. Their slight mistuning then lets the tone breathe.
            double phase=dice.Unit()*Tau;
            for(int s=0;s<strings;s++){
                double cents=strings==1?0:(s==0?-1:1)*(.3+.06*k)+dice.Bipolar()*.08;
                double hz=fk*Pow(2,cents/1200);
                float spread=strings==1?0:(s==0?-.12f:.12f);
                double share=strings==1?1:s==0?.66:.34;
                var (l,r)=Tape.Place(v.Pan+spread);
                Partial(tape,start,hold,hz,v.Gain*amp*share,tau*.34,tau*1.55,.34,phase,
                    l,r,v.Send*.5f*(l+r),(int)(rate*(.0035+.004*felt)),.13);
            }
        }
        Thump(tape,start,Math.Clamp(f0*2.4,260,1900),.011,v.Gain*.085f*(1.2f-felt),left,right,v.Send,seed^0x51ed27u);
    }

    public enum Metal { Glockenspiel, Celesta, MusicBox, Marimba, Kalimba, Vibes }

    /// <summary>Struck bars and tines: a few inharmonic partials that ring out on their own.</summary>
    public static void Bar(Tape tape,in Voice v,Metal kind,uint seed=1)
    {
        int rate=tape.Rate;
        double f0=v.Hz;
        if(f0<30||v.Gain<=0)return;
        // Ratio, level and relative ring time of each mode.
        ReadOnlySpan<double> modes=kind switch{
            Metal.Glockenspiel=>[1,1,1, 2.756,.30,.42, 5.404,.11,.2, 8.933,.035,.1],
            Metal.Celesta=>[1,1,1, 2.0,.07,.55, 4.02,.13,.3, 6.27,.028,.14],
            Metal.MusicBox=>[1,1,1, 2.01,.05,.5, 6.27,.085,.16, 3.0,.04,.4],
            Metal.Marimba=>[1,1,1, 3.932,.24,.2, 9.2,.055,.07],
            Metal.Kalimba=>[1,1,1, 2.0,.09,.5, 5.86,.14,.09, 13.3,.03,.03],
            _=>[1,1,1, 4.0,.16,.5, 10.1,.04,.16]
        };
        // Seconds until the lowest mode has faded by 60 dB.
        double fade=kind switch{
            Metal.Glockenspiel=>5.2*Pow(880/f0,.45),Metal.Celesta=>4.2*Pow(660/f0,.4),
            Metal.MusicBox=>3.3*Pow(880/f0,.35),Metal.Marimba=>1.5*Pow(330/f0,.6),
            Metal.Kalimba=>3.1*Pow(440/f0,.35),_=>7.5*Pow(440/f0,.3)};
        double ring=Math.Clamp(fade,.5,11)/6.908;
        int start=tape.Index(v.At),hold=(int)(v.Seconds*rate);
        var (left,right)=Tape.Place(v.Pan);
        var dice=new Rand(seed);
        float send=v.Send;
        int attack=(int)(rate*(kind is Metal.Marimba or Metal.Celesta or Metal.Vibes?.0032:.0012));
        double release=kind is Metal.Celesta or Metal.Vibes?.22:ring;
        for(int m=0;m+2<modes.Length;m+=3)
            Partial(tape,start,hold,f0*modes[m],v.Gain*modes[m+1],ring*modes[m+2],1,0,
                m==0?0:dice.Unit()*Tau,left,right,send,attack,release);
        double mallet=kind switch{Metal.Marimba=>.045,Metal.Kalimba=>.03,Metal.Celesta=>.025,Metal.Vibes=>.02,_=>.05};
        Thump(tape,start,Math.Clamp(f0*(kind==Metal.Marimba?1.6:3.2),300,5200),.004,v.Gain*(float)mallet*4,left,right,send,seed^0x2f6e2b1u);
    }

    // ---------------------------------------------------------------- wavetables

    public const int TableSize=2048;
    /// <summary>One cycle built from the given harmonic levels, with a guard sample for interpolation.</summary>
    public static float[] Wave(ReadOnlySpan<double> harmonics)
    {
        var table=new float[TableSize+1];
        double peak=1e-9;
        var cycle=new double[TableSize];
        for(int h=0;h<harmonics.Length;h++){
            if(harmonics[h]==0)continue;
            for(int i=0;i<TableSize;i++)cycle[i]+=harmonics[h]*Sin(Tau*(h+1)*i/TableSize);
        }
        foreach(double x in cycle)peak=Max(peak,Abs(x));
        for(int i=0;i<TableSize;i++)table[i]=(float)(cycle[i]/peak);
        table[TableSize]=table[0];
        return table;
    }
    static readonly Lazy<float[]> strings=new(()=>Wave([1,.52,.34,.2,.15,.085,.07,.04,.03,.018]));
    static readonly Lazy<float[]> warm=new(()=>Wave([1,.3,.2,.07,.05,.02,.012]));
    static readonly Lazy<float[]> reed=new(()=>Wave([1,.3,.1,.035,.012]));
    static readonly Lazy<float[]> upright=new(()=>Wave([1,.56,.22,.11,.045,.02]));
    /// <summary>A bowed ensemble for sustained chords.</summary>
    public static float[] Strings=>strings.Value;
    /// <summary>A soft, nearly sine-like sustained tone.</summary>
    public static float[] Warm=>warm.Value;

    static float Read(float[] table,double phase)
    {
        double position=phase*TableSize;
        int i=(int)position;
        float f=(float)(position-i);
        i&=TableSize-1;
        return table[i]+(table[i+1]-table[i])*f;
    }

    /// <summary>Three slightly detuned players per note, with slow swells.</summary>
    public static void Pad(Tape tape,in Voice v,float[] table,float attack=1.3f,float release=2.2f,float cents=6,uint seed=1)
    {
        int rate=tape.Rate;
        if(v.Hz<20||v.Hz>rate*.2||v.Gain<=0)return;
        int start=tape.Index(v.At),hold=(int)(v.Seconds*rate),rise=Max(1,(int)(attack*rate)),fall=Max(1,(int)(release*rate));
        var dice=new Rand(seed);
        for(int player=0;player<3;player++){
            double hz=v.Hz*Pow(2,(player-1)*cents/1200+dice.Bipolar()*.6/1200);
            double phase=dice.Unit(),step=hz/rate;
            double swell=dice.Unit()*Tau,swellStep=Tau*(.07+.06*dice.Unit())/rate;
            var (left,right)=Tape.Place(v.Pan+(player-1)*.55f);
            float gain=v.Gain/3f;
            for(int i=0;i<hold+fall;i++){
                int at=start+i;
                phase+=step;if(phase>=1)phase-=1;
                swell+=swellStep;
                if((uint)at>=(uint)tape.Frames)continue;
                float env=i<rise?.5f-.5f*(float)Cos(PI*i/rise):1;
                if(i>=hold)env*=.5f+.5f*(float)Cos(PI*(i-hold)/fall);
                float sample=Read(table,phase)*env*gain*(1+.13f*(float)Sin(swell));
                tape.Left[at]+=sample*left;tape.Right[at]+=sample*right;tape.Send[at]+=sample*v.Send*.7f;
            }
        }
    }

    /// <summary>A breathy whistle: a clean tone with delayed vibrato and air around it.</summary>
    public static void Flute(Tape tape,in Voice v,float breath=.07f,float vibrato=.0042f,uint seed=1)
    {
        int rate=tape.Rate;
        if(v.Hz<60||v.Hz>rate*.2||v.Gain<=0)return;
        int start=tape.Index(v.At),hold=(int)(v.Seconds*rate),rise=(int)(.075*rate),fall=(int)(.16*rate);
        var dice=new Rand(seed);
        var (left,right)=Tape.Place(v.Pan);
        var table=reed.Value;
        double phase=dice.Unit(),wobble=dice.Unit()*Tau,rateHz=4.7+.7*dice.Unit();
        double air=0,body=0,airCut=1-Exp(-Tau*Min(4200,v.Hz*3.5)/rate),bodyCut=1-Exp(-Tau*v.Hz*1.2/rate);
        for(int i=0;i<hold+fall;i++){
            int at=start+i;
            double seconds=(double)i/rate;
            // Vibrato sets in after the tone has settled.
            double depth=vibrato*Smooth(.16f,.55f,(float)seconds);
            wobble+=Tau*rateHz/rate;
            phase+=v.Hz*(1+depth*Sin(wobble))/rate;if(phase>=1)phase-=1;
            double white=dice.Bipolar();
            air+=(white-air)*airCut;body+=(air-body)*bodyCut;
            if((uint)at>=(uint)tape.Frames)continue;
            float env=i<rise?.5f-.5f*(float)Cos(PI*i/rise):1;
            if(i>=hold)env*=.5f+.5f*(float)Cos(PI*(i-hold)/fall);
            float chiff=1+2.6f*(float)Exp(-seconds*38);
            float sample=(Read(table,phase)*(1+.05f*(float)Sin(wobble*.5))+(float)(air-body)*breath*chiff)*env*v.Gain;
            tape.Left[at]+=sample*left;tape.Right[at]+=sample*right;tape.Send[at]+=sample*v.Send;
        }
    }

    /// <summary>A plucked double bass, rounded off so that it carries without booming.</summary>
    public static void Bass(Tape tape,in Voice v,uint seed=1)
    {
        int rate=tape.Rate;
        if(v.Hz<25||v.Hz>400||v.Gain<=0)return;
        int start=tape.Index(v.At),hold=(int)(v.Seconds*rate),rise=(int)(.009*rate),fall=(int)(.2*rate);
        var (left,right)=Tape.Place(v.Pan);
        var table=upright.Value;
        double phase=0,step=v.Hz/rate,decay=Exp(-1/(1.15*rate)),level=1;
        double tone=0,cut=1-Exp(-Tau*Min(900,v.Hz*7)/rate);
        for(int i=0;i<hold+fall;i++){
            int at=start+i;
            phase+=step;if(phase>=1)phase-=1;
            level*=decay;
            // The brightness of the pluck falls away faster than the note.
            double open=.25+.75*Exp(-(double)i/(rate*.09));
            tone+=(Read(table,phase)-tone)*Min(1,cut*(1+3*open));
            if((uint)at>=(uint)tape.Frames)continue;
            float env=(float)(.34+.66*level)*(i<rise?(float)i/rise:1);
            if(i>=hold)env*=.5f+.5f*(float)Cos(PI*(i-hold)/fall);
            float sample=(float)tone*env*v.Gain;
            tape.Left[at]+=sample*left;tape.Right[at]+=sample*right;tape.Send[at]+=sample*v.Send;
        }
    }

    // ---------------------------------------------------------------- room and master

    /// <summary>
    /// A feedback delay network with eight lines and a Householder matrix.
    /// It replaces the dry room send of a tape by a diffuse stereo tail.
    /// </summary>
    public static void Room(Tape tape,float seconds=2.1f,float wet=.3f,float damping=.34f,float preDelay=.018f)
    {
        int rate=tape.Rate,frames=tape.Frames;
        ReadOnlySpan<int> primes=[1423,1637,1877,2063,2281,2539,2819,3181];
        ReadOnlySpan<int> diffusion=[142,107,379,277];
        const int lines=8;
        var delay=new float[lines][];var gain=new float[lines];var at=new int[lines];var tone=new float[lines];
        for(int i=0;i<lines;i++){
            int length=(int)Round(primes[i]*(rate/44100.0));
            delay[i]=new float[length];
            gain[i]=(float)Pow(10,-3.0*length/(rate*seconds));
        }
        var smear=new float[diffusion.Length][];var smearAt=new int[diffusion.Length];
        for(int i=0;i<diffusion.Length;i++)smear[i]=new float[Max(2,(int)Round(diffusion[i]*(rate/44100.0)))];
        var early=new float[Max(1,(int)(preDelay*rate))];int earlyAt=0;
        float lowCut=(float)(1-Exp(-Tau*170/rate)),low=0;
        Span<float> output=stackalloc float[lines];
        for(int n=0;n<frames;n++){
            // Keep the low end of the room clear and delay it behind the direct sound.
            float input=tape.Send[n];
            low+=(input-low)*lowCut;input-=low;
            float delayedInput=early[earlyAt];early[earlyAt]=input;if(++earlyAt==early.Length)earlyAt=0;
            float x=delayedInput;
            for(int i=0;i<smear.Length;i++){
                var buffer=smear[i];int p=smearAt[i];
                float stored=buffer[p],y=stored-.62f*x;
                buffer[p]=x+.62f*y;
                if(++p==buffer.Length)p=0;
                smearAt[i]=p;x=y;
            }
            float sum=0;
            for(int i=0;i<lines;i++){
                float value=delay[i][at[i]];
                tone[i]+=(value-tone[i])*(1-damping);
                output[i]=tone[i]*gain[i];sum+=output[i];
            }
            sum*=2f/lines;
            float leftOut=0,rightOut=0;
            for(int i=0;i<lines;i++){
                delay[i][at[i]]=x+output[i]-sum;
                if(++at[i]==delay[i].Length)at[i]=0;
                leftOut+=(i&1)==0?output[i]:-output[i];
                rightOut+=(i&2)==0?output[i]:-output[i];
            }
            tape.Left[n]+=leftOut*wet*.5f;tape.Right[n]+=rightOut*wet*.5f;
        }
    }

    public readonly record struct Loudness(float Peak,float Rms,float Balance,float Offset);

    /// <summary>Peak, loudness of the sounding parts, channel balance and constant offset.</summary>
    public static Loudness Measure(ReadOnlySpan<float> left,ReadOnlySpan<float> right)
    {
        double peak=0,sum=0,sumLeft=0,sumRight=0,offset=0;
        long active=0;
        for(int i=0;i<left.Length;i++){
            double l=left[i],r=right[i];
            peak=Max(peak,Max(Abs(l),Abs(r)));
            offset+=l+r;
            double power=l*l+r*r;
            sumLeft+=l*l;sumRight+=r*r;
            // Silence between phrases must not make a piece look quieter than it sounds.
            if(power>2e-7){sum+=power;active+=2;}
        }
        double total=sumLeft+sumRight;
        return new((float)peak,active==0?0:(float)Sqrt(sum/active),
            total<=0?0:(float)((sumRight-sumLeft)/total),left.Length==0?0:(float)(offset/(2.0*left.Length)));
    }

    /// <summary>
    /// Bring a tape to the wanted loudness, keep the peaks below the ceiling
    /// with a smooth knee and return interleaved 16-bit samples with dither.
    /// </summary>
    public static byte[] Master(Tape tape,float rmsDb=-21,float ceilingDb=-1.5f,double fadeIn=.01,double fadeOut=.05,bool stereo=true,uint seed=7)
    {
        int frames=tape.Frames,rate=tape.Rate;
        // Remove any constant offset and rumble below the audible range.
        float cut=(float)(1-Exp(-Tau*24/rate)),lowLeft=0,lowRight=0;
        for(int i=0;i<frames;i++){
            lowLeft+=(tape.Left[i]-lowLeft)*cut;tape.Left[i]-=lowLeft;
            lowRight+=(tape.Right[i]-lowRight)*cut;tape.Right[i]-=lowRight;
        }
        var level=Measure(tape.Left,tape.Right);
        float gain=level.Rms<=0?0:Db(rmsDb)/level.Rms,ceiling=Db(ceilingDb),knee=ceiling*.72f;
        int rise=Max(1,(int)(fadeIn*rate)),fall=Max(1,(int)(fadeOut*rate));
        var dice=new Rand(seed);
        int channels=stereo?2:1;
        var bytes=new byte[frames*channels*2];
        float Limit(float x){
            float magnitude=Abs(x);
            if(magnitude<=knee)return x;
            // Above the knee the curve bends towards the ceiling without ever reaching it.
            float over=(magnitude-knee)/(ceiling-knee);
            return Sign(x)*(knee+(ceiling-knee)*(float)Tanh(over));
        }
        for(int i=0;i<frames;i++){
            float fade=Min(1f,(float)i/rise)*Min(1f,(float)(frames-1-i)/fall);
            float l=Limit(tape.Left[i]*gain)*fade,r=Limit(tape.Right[i]*gain)*fade;
            if(!stereo){l=(l+r)*.5f;}
            for(int c=0;c<channels;c++){
                float value=(c==0?l:r)*32767f+dice.Unit()-dice.Unit();
                short pcm=(short)Math.Clamp((int)MathF.Round(value),short.MinValue,short.MaxValue);
                System.Buffers.Binary.BinaryPrimitives.WriteInt16LittleEndian(bytes.AsSpan((i*channels+c)*2),pcm);
            }
        }
        return bytes;
    }
}
