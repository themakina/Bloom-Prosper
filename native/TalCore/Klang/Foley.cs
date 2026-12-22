using static System.MathF;  // ↳ Importiert System.MathF

namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

/// <summary>A short sound or a seamless loop. Mono unless a right channel is given.</summary>
public sealed record Clip(string Key,float[] Left,float[]? Right,bool Loop)  // ↳ Definiert den Datensatz Clip
{  // ↳ Beginn von Clip
    public float Seconds=>Left.Length/(float)Foley.Rate;  // ↳ Seconds liefert Left.Length/(float)Foley.Rate
}  // ↳ Ende von Clip

/// <summary>
/// Animal voices, weather, work and signal sounds of the valley. Like the
/// music they are computed, so the game ships no recordings. Every clip is
/// built from its key alone and never touches the farm's random stream.
/// </summary>
public static class Foley  // ↳ Definiert die Klasse Foley
{  // ↳ Beginn von Foley
    public const int Rate=22050;  // ↳ Initialisiert Rate mit 22050
    public const float Peak=.75f;  // ↳ Initialisiert Peak mit .75f

    /// <summary>Loops that belong to a place or a time of day.</summary>
    public static readonly string[] Loops=["bees","crickets","frogs","rustle","pane","drip","barrel","shore","murmur","fan","whistle","spout",  // ↳ Schleifen des Hofs, zuletzt Windpfeifen in einer Düse und Wasser am Brunnenrohr.
        "canopy","brook"];  // ↳ Dazu die Wildnis am Hofrand: Wipfelrauschen des Waldes und der Talbach. Neue Schleifen kommen hinten dazu.
    /// <summary>Calls of animals that sound now and then.</summary>
    public static readonly string[] Calls=["tit","chiff","blackbird","cuckoo","sparrow","swift","pigeon","crow","robin","owl","rooster",  // ↳ Vögel und Hahn des Hofs.
        "woodpecker","jay","wren","kingfisher","duck","buzzard","raven","deer","fox","stag"];  // ↳ Tiere von Wald, Bach und See: Specht, Häher, Zaunkönig, Eisvogel, Stockente, Bussard, Kolkrabe, Reh, Fuchs und Rothirsch.
    /// <summary>Weather, work, steps and signals.</summary>
    public static readonly string[] Shots=["thunder","rumble","coin","notice","warn","deny","done","scythe","snip","clink","snow","puddle",  // ↳ Wetter, Hinweise, Schritte und die älteren Arbeitstöne.
        "compost","weed","mount","unbolt"];  // ↳ Eigene Arbeitstöne für Düngen, Jäten, Montieren und Demontieren.
    public static IEnumerable<string> Keys=>Loops.Concat(Calls).Concat(Shots);  // ↳ Keys liefert Loops.Concat(Calls).Concat(Shots)

    struct Filter  // ↳ Definiert die Wertstruktur Filter
    {  // ↳ Beginn von Filter
        float b0,b1,b2,a1,a2,x1,x2,y1,y2;  // ↳ Legt b0, b1, b2, a1, a2, x1, x2, y1, y2 vom Typ float an
        static Filter Build(float hz,float q,int kind)  // ↳ Definiert Build mit Rückgabetyp Filter
        {  // ↳ Beginn von Build
            float w=Tau*Math.Clamp(hz,20,Rate*.45f)/Rate,alpha=Sin(w)/(2*q),cos=Cos(w),a0=1+alpha;  // ↳ Legt w, alpha, cos, a0 vom Typ float an
            var f=new Filter{a1=-2*cos/a0,a2=(1-alpha)/a0};  // ↳ Initialisiert f mit ein neues Objekt vom Typ Filter
            if(kind==0){f.b0=alpha/a0;f.b2=-alpha/a0;}  // ↳ Führt den Zweig aus, wenn kind==0
            else if(kind==1){f.b0=f.b2=(1-cos)/2/a0;f.b1=(1-cos)/a0;}  // ↳ Sonst gilt die Bedingung kind==1
            else{f.b0=f.b2=(1+cos)/2/a0;f.b1=-(1+cos)/a0;}  // ↳ Führt den Alternativzweig aus
            return f;  // ↳ Liefert f
        }  // ↳ Ende von Build
        public static Filter Band(float hz,float q)=>Build(hz,q,0);  // ↳ Band liefert Build(hz,q,0)
        public static Filter Low(float hz,float q=.707f)=>Build(hz,q,1);  // ↳ Low liefert Build(hz,q,1)
        public static Filter High(float hz,float q=.707f)=>Build(hz,q,2);  // ↳ High liefert Build(hz,q,2)
        public float Run(float x)  // ↳ Definiert Run mit Rückgabetyp float
        {  // ↳ Beginn von Run
            float y=b0*x+b1*x1+b2*x2-a1*y1-a2*y2;  // ↳ Initialisiert y mit b0*x+b1*x1+b2*x2-a1*y1-a2*y2
            x2=x1;x1=x;y2=y1;y1=y;  // ↳ Setzt x2 auf x1
            return y;  // ↳ Liefert y
        }  // ↳ Ende von Run
    }  // ↳ Ende von Filter

    /// <summary>The work buffer of one channel. Loops wrap, so events may cross the seam.</summary>
    sealed class Reel(float seconds,bool loop)  // ↳ Definiert die Klasse Reel
    {  // ↳ Beginn von Reel
        public readonly float[] Wave=new float[(int)(seconds*Rate)];  // ↳ Initialisiert Wave mit new float[(int)(seconds*Rate)]
        public readonly float Seconds=seconds;  // ↳ Initialisiert Seconds mit seconds
        public void Add(int index,float value)  // ↳ Definiert die Aktion Add
        {  // ↳ Beginn von Add
            if(loop)index=(index%Wave.Length+Wave.Length)%Wave.Length;  // ↳ Setzt index auf (index%Wave.Length+Wave.Length)%Wave…, falls loop
            else if((uint)index>=(uint)Wave.Length)return;  // ↳ Sonst gilt die Bedingung (uint)index>=(uint)Wave.Length
            Wave[index]+=value;  // ↳ Ergänzt Wave[index] um value
        }  // ↳ Ende von Add

        /// <summary>A tone gliding from one pitch to another with overtones and its own envelope.</summary>
        public void Tone(float at,float length,float from,float to,float gain,float attack=.01f,float release=.03f,  // ↳ Definiert die Aktion Tone
            float second=0,float third=0,float curve=1,float tremolo=0,float depth=0,float vibrato=0,float bend=0)  // ↳ Übernimmt second vom Typ float
        {  // ↳ Beginn von Tone
            int first=(int)(at*Rate),frames=(int)(length*Rate);  // ↳ Legt first, frames vom Typ int an
            float phase=0;  // ↳ Initialisiert phase mit 0
            for(int i=0;i<frames;i++){  // ↳ Wiederholt den Schritt, solange i<frames
                float t=i/(float)Rate,u=i/(float)frames;  // ↳ Legt t, u vom Typ float an
                float hz=from+(to-from)*Pow(u,curve)+bend*Sin(PI*u);  // ↳ Initialisiert hz mit from+(to-from)*Pow(u,curve)+bend*Sin(PI*u)
                if(vibrato>0)hz*=1+vibrato*Sin(Tau*29*t);  // ↳ Multipliziert hz mit 1+vibrato*Sin(Tau*29*t), falls vibrato>0
                phase+=Tau*hz/Rate;  // ↳ Ergänzt phase um Tau*hz/Rate
                float env=Min(1,t/attack)*Min(1,(length-t)/release);  // ↳ Initialisiert env mit Min(1,t/attack)*Min(1,(length-t)/release)
                if(depth>0)env*=1-depth*(.5f+.5f*Cos(Tau*tremolo*t));  // ↳ Multipliziert env mit 1-depth*(.5f+.5f*Cos…, falls depth>0
                Add(first+i,gain*env*(Sin(phase)+second*Sin(2*phase)+third*Sin(3*phase)));  // ↳ Ruft Add auf
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Tone

        /// <summary>A struck tone that rings out on its own.</summary>
        public void Ping(float at,float hz,float ring,float gain,float glide=0)  // ↳ Definiert die Aktion Ping
        {  // ↳ Beginn von Ping
            int first=(int)(at*Rate),frames=(int)(ring*7*Rate);  // ↳ Legt first, frames vom Typ int an
            float phase=0;  // ↳ Initialisiert phase mit 0
            for(int i=0;i<frames;i++){  // ↳ Wiederholt den Schritt, solange i<frames
                float t=i/(float)Rate;  // ↳ Initialisiert t mit i/(float)Rate
                phase+=Tau*hz*(1+glide*t/ring)/Rate;  // ↳ Ergänzt phase um Tau*hz*(1+glide*t/ring)/Rate
                Add(first+i,gain*Min(1,i/12f)*Exp(-t/ring)*Sin(phase));  // ↳ Ruft Add auf
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Ping

        /// <summary>Filtered noise with a decay, for clicks, crunches and splashes.</summary>
        public void Burst(ref Rand dice,float at,float length,float hz,float q,float gain,float ring)  // ↳ Definiert die Aktion Burst
        {  // ↳ Beginn von Burst
            int first=(int)(at*Rate),frames=(int)(length*Rate);  // ↳ Legt first, frames vom Typ int an
            var band=Filter.Band(hz,q);  // ↳ Initialisiert band mit Filter.Band(hz,q)
            for(int i=0;i<frames;i++){  // ↳ Wiederholt den Schritt, solange i<frames
                float t=i/(float)Rate;  // ↳ Initialisiert t mit i/(float)Rate
                Add(first+i,gain*band.Run(dice.Bipolar())*Min(1,i/8f)*Exp(-t/ring)*Min(1,(frames-i)/40f));  // ↳ Ruft Add auf
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Burst

        /// <summary>
        /// A hoarse animal voice for ravens, jays, ducks, deer, foxes and stags: a buzzing source whose pitch rises from
        /// <paramref name="from"/> to <paramref name="peak"/> in the first third and sinks to <paramref name="to"/>,
        /// shaken by slow noise, mixed with breath and shaped by the resonances of throat and mouth. A pulse makes it rattle.
        /// </summary>
        public void Throat(ref Rand dice,float at,float length,float from,float peak,float to,(float Hz,float Q,float Gain)[] formants,  // ↳ Ruf mit Tonhöhenverlauf und Resonanzen.
            float rough,float breath,float gain,float attack=.02f,float release=.06f,float pulse=0,float depth=0)  // ↳ Heiserkeit, Atem, Pegel, Ein- und Ausklang und ein Rattern.
        {  // ↳ Beginn von Throat
            static float Ease(float x)=>x*x*(3-2*x);  // ↳ Weicher Übergang von 0 nach 1 für den Tonhöhenverlauf.
            int first=(int)(at*Rate),frames=(int)(length*Rate),tail=Rate/40;  // ↳ Beginn, Dauer und ein kurzer Nachhall der Resonanzen in Abtastwerten.
            var bands=new Filter[formants.Length];  // ↳ Je Resonanz ein Bandpass.
            for(int k=0;k<bands.Length;k++)bands[k]=Filter.Band(formants[k].Hz,formants[k].Q);  // ↳ Mitte und Güte jeder Resonanz.
            var shake=Filter.Low(90);var air=Filter.Band(formants[0].Hz*1.6f,.7f);  // ↳ Langsames Rauschen für die Heiserkeit, breites Rauschen für den Atem.
            float top=formants.Max(formant=>formant.Hz)*1.5f;  // ↳ Über der höchsten Resonanz klingt eine Tierstimme rasch ab.
            var dull=Filter.Low(top);var duller=Filter.Low(top);  // ↳ Zwei Tiefpässe hintereinander nehmen Obertöne und Rauschen darüber weg.
            float phase=0;  // ↳ Phase des Grundtons.
            for(int i=0;i<frames+tail;i++){  // ↳ Rechnet die Stimme samt Nachhall.
                float source=0;  // ↳ Anregung dieses Abtastwerts, nach dem Ruf nur noch Nachhall.
                if(i<frames){  // ↳ Nur während des Rufs schwingt die Stimme.
                    float t=i/(float)Rate,u=i/(float)frames;  // ↳ Zeit in Sekunden und Anteil des Rufs.
                    float hz=u<.3f?from+(peak-from)*Ease(u/.3f):peak+(to-peak)*Ease((u-.3f)/.7f);  // ↳ Steigt im ersten Drittel zum Gipfel und sinkt dann ab.
                    phase=(phase+Tau*hz/Rate)%Tau;  // ↳ Begrenzte Phase hält den Sinus auch bei langen Rufen genau.
                    int overtones=Math.Min(48,(int)(Rate*.45f/hz));  // ↳ Obertöne bis knapp unter die halbe Abtastrate.
                    for(int h=1;h<=overtones;h++)source+=Sin(h*phase)/h;  // ↳ Sägezahn: alle Obertöne mit fallender Stärke.
                    float env=Min(1,t/attack)*Min(1,(length-t)/release);  // ↳ Weicher Einsatz und Ausklang.
                    if(depth>0)env*=1-depth*(.5f+.5f*Cos(Tau*pulse*t));  // ↳ Rattern: die Stimme setzt im Takt des Pulses kurz aus.
                    source=(source*(1+rough*shake.Run(dice.Bipolar()))+breath*4*air.Run(dice.Bipolar()))*env;  // ↳ Heiserkeit schüttelt den Ton, der Atem rauscht mit.
                }  // ↳ Ende des Rufs.
                float y=0;  // ↳ Summe der Resonanzen.
                for(int k=0;k<bands.Length;k++)y+=formants[k].Gain*bands[k].Run(source);  // ↳ Jede Resonanz hebt ihr Band hervor.
                Add(first+i,gain*duller.Run(dull.Run(y)));  // ↳ Legt den gedämpften Wert auf das Band.
            }  // ↳ Ende der Abtastwerte.
        }  // ↳ Ende von Throat

        /// <summary>Blend the tail of an overlong take into its head so that a noise bed loops without a seam.</summary>
        public static float[] Seamless(float[] take,int frames)  // ↳ Definiert Seamless mit Rückgabetyp float[]
        {  // ↳ Beginn von Seamless
            int overlap=take.Length-frames;  // ↳ Initialisiert overlap mit take.Length-frames
            var wave=new float[frames];  // ↳ Initialisiert wave mit new float[frames]
            for(int i=0;i<frames;i++){  // ↳ Wiederholt den Schritt, solange i<frames
                float x=take[i];  // ↳ Initialisiert x mit take[i]
                if(i<overlap){  // ↳ Führt den Zweig aus, wenn i<overlap
                    float angle=PI*.5f*i/overlap;  // ↳ Initialisiert angle mit PI*.5f*i/overlap
                    x=x*Sin(angle)+take[frames+i]*Cos(angle);  // ↳ Setzt x auf x*Sin(angle)+take[frames+i]*Cos(angle)
                }  // ↳ Ende von Bedingung i<overlap
                wave[i]=x;  // ↳ Setzt wave[i] auf x
            }  // ↳ Ende von Zählschleife
            return wave;  // ↳ Liefert wave
        }  // ↳ Ende von Seamless
    }  // ↳ Ende von Reel

    static uint Seed(string key,int channel=0)  // ↳ Definiert Seed mit Rückgabetyp uint
    {  // ↳ Beginn von Seed
        uint hash=2166136261;  // ↳ Initialisiert hash mit 2166136261
        foreach(char c in key)hash=(hash^c)*16777619;  // ↳ Verarbeitet jedes c aus key
        return hash+(uint)channel*7919u;  // ↳ Liefert hash+(uint)channel*7919u
    }  // ↳ Ende von Seed

    static void Normalise(float[] left,float[]? right,bool loop)  // ↳ Definiert die Aktion Normalise
    {  // ↳ Beginn von Normalise
        float peak=1e-6f;  // ↳ Initialisiert peak mit 1e-6f
        foreach(float x in left)peak=Max(peak,Abs(x));  // ↳ Verarbeitet jedes x aus left
        if(right!=null)foreach(float x in right)peak=Max(peak,Abs(x));  // ↳ Führt den Zweig aus, wenn right!=null
        float gain=Peak/peak;  // ↳ Initialisiert gain mit Peak/peak
        int fade=Rate/400;  // ↳ Initialisiert fade mit Rate/400
        for(int i=0;i<left.Length;i++){  // ↳ Wiederholt den Schritt, solange i<left.Length
            // One-shots begin and end in silence. Loops must not be touched at their seam.
            float edge=loop?1:Min(1,Min(i,left.Length-1-i)/(float)fade);  // ↳ Initialisiert edge mit je nach loop entweder 1 oder Min(1,Min(i,left…
            left[i]*=gain*edge;  // ↳ Multipliziert left[i] mit gain*edge
            if(right!=null)right[i]*=gain*edge;  // ↳ Multipliziert right[i] mit gain*edge, falls right!=null
        }  // ↳ Ende von Zählschleife
    }  // ↳ Ende von Normalise

    /// <summary>Builds one clip. Unknown keys throw.</summary>
    public static Clip Make(string key)  // ↳ Definiert Make mit Rückgabetyp Clip
    {  // ↳ Beginn von Make
        bool loop=Array.IndexOf(Loops,key)>=0;  // ↳ Initialisiert loop mit Array.IndexOf(Loops,key)>=0
        bool stereo=key is "crickets" or "thunder" or "rumble";  // ↳ Initialisiert stereo mit key is "crickets" or "thunder" or "rumble"
        var left=Channel(key,0);  // ↳ Initialisiert left mit Channel(key,0)
        var right=stereo?Channel(key,1):null;  // ↳ Initialisiert right mit je nach stereo entweder Channel(key,1) oder null
        Normalise(left,right,loop);  // ↳ Ruft Normalise auf
        return new(key,left,right,loop);  // ↳ Liefert eine neue Instanz mit (key,left,right,loop)
    }  // ↳ Ende von Make

    static float[] Channel(string key,int channel)  // ↳ Definiert Channel mit Rückgabetyp float[]
    {  // ↳ Beginn von Channel
        var dice=new Rand(Seed(key,channel));  // ↳ Initialisiert dice mit ein neues Objekt vom Typ Rand
        switch(key)  // ↳ Wählt den Fall für key
        {  // ↳ Beginn von Fallunterscheidung für key
            case "bees":{  // ↳ Behandelt den Wert "bees"
                // A few wild bees circling near the listener. Whole numbers of cycles close the loop.
                const float seconds=6;  // ↳ Initialisiert seconds mit 6
                var reel=new Reel(seconds,true);  // ↳ Initialisiert reel mit ein neues Objekt vom Typ Reel
                var low=Filter.Low(3200);  // ↳ Initialisiert low mit Filter.Low(3200)
                var buzz=new float[reel.Wave.Length];  // ↳ Initialisiert buzz mit new float[reel.Wave.Length]
                for(int bee=0;bee<4;bee++){  // ↳ Wiederholt den Schritt, solange bee<4
                    float pitch=Round((196+dice.Unit()*62)*seconds)/seconds;  // ↳ Initialisiert pitch mit Round((196+dice.Unit()*62)*seconds…
                    int slow=2+dice.Below(3),fast=7+dice.Below(6),drift=1+dice.Below(3);  // ↳ Legt slow, fast, drift vom Typ int an
                    float a=dice.Unit()*Tau,b=dice.Unit()*Tau,c=dice.Unit()*Tau,level=.45f+.55f*dice.Unit(),phase=0;  // ↳ Legt a, b, c, level, phase vom Typ float an
                    for(int i=0;i<buzz.Length;i++){  // ↳ Wiederholt den Schritt, solange i<buzz.Length
                        float t=i/(float)Rate;  // ↳ Initialisiert t mit i/(float)Rate
                        float hz=pitch*(1+.05f*Sin(Tau*slow/seconds*t+a)+.022f*Sin(Tau*fast/seconds*t+b));  // ↳ Initialisiert hz mit pitch*(1+.05f*Sin(Tau*slow/seconds*t+a)+…
                        phase+=Tau*hz/Rate;  // ↳ Ergänzt phase um Tau*hz/Rate
                        float near=.5f+.5f*Sin(Tau*drift/seconds*t+c);  // ↳ Initialisiert near mit .5f+.5f*Sin(Tau*drift/seconds*t+c)
                        float wing=0;  // ↳ Initialisiert wing mit 0
                        for(int h=1;h<=9;h++)wing+=Sin(h*phase)/Pow(h,1.12f);  // ↳ Wiederholt den Schritt, solange h<=9
                        buzz[i]+=level*near*near*wing;  // ↳ Ergänzt buzz[i] um level*near*near*wing
                    }  // ↳ Ende von Zählschleife
                }  // ↳ Ende von Zählschleife
                // Run the filter once around the loop first so that its state matches at the seam.
                for(int pass=0;pass<2;pass++)  // ↳ Wiederholt den Schritt, solange pass<2
                    for(int i=0;i<buzz.Length;i++){float y=low.Run(buzz[i]);if(pass==1)reel.Wave[i]=y;}  // ↳ Wiederholt den Schritt, solange i<buzz.Length
                return reel.Wave;  // ↳ Liefert reel.Wave
            }  // ↳ Ende von Fallunterscheidung für key
            case "crickets":{  // ↳ Behandelt den Wert "crickets"
                const float seconds=8;  // ↳ Initialisiert seconds mit 8
                var reel=new Reel(seconds,true);  // ↳ Initialisiert reel mit ein neues Objekt vom Typ Reel
                for(int cricket=0;cricket<6;cricket++){  // ↳ Wiederholt den Schritt, solange cricket<6
                    float carrier=4250+dice.Unit()*950,level=Pow(.3f+.7f*dice.Unit(),2);  // ↳ Legt carrier, level vom Typ float an
                    int chirps=19+dice.Below(9),syllables=3+dice.Below(2);  // ↳ Legt chirps, syllables vom Typ int an
                    float period=seconds/chirps,rest=dice.Unit();  // ↳ Legt period, rest vom Typ float an
                    for(int n=0;n<chirps;n++){  // ↳ Wiederholt den Schritt, solange n<chirps
                        // Every cricket falls silent for a moment now and then.
                        if(Wind.Noise(Seed(key,channel),cricket,n/5,3)<.2f+.25f*rest)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls Wind.Noise(Seed(key,channel),cricket,n/5…
                        float start=n*period+dice.Bipolar()*.008f;  // ↳ Initialisiert start mit n*period+dice.Bipolar()*.008f
                        for(int s=0;s<syllables;s++){  // ↳ Wiederholt den Schritt, solange s<syllables
                            int first=(int)((start+s*.031f)*Rate),frames=(int)(.018f*Rate);  // ↳ Legt first, frames vom Typ int an
                            for(int i=0;i<frames;i++){  // ↳ Wiederholt den Schritt, solange i<frames
                                float u=i/(float)frames,window=Sin(PI*u);  // ↳ Legt u, window vom Typ float an
                                reel.Add(first+i,level*window*window*Sin(Tau*carrier*(1-.03f*u)*i/Rate)*(s==0?.7f:1));  // ↳ Ergänzt first+i in reel
                            }  // ↳ Ende von Zählschleife
                        }  // ↳ Ende von Zählschleife
                    }  // ↳ Ende von Zählschleife
                }  // ↳ Ende von Zählschleife
                return reel.Wave;  // ↳ Liefert reel.Wave
            }  // ↳ Ende von Fallunterscheidung für key
            case "frogs":{  // ↳ Behandelt den Wert "frogs"
                const float seconds=10;  // ↳ Initialisiert seconds mit 10
                var reel=new Reel(seconds,true);  // ↳ Initialisiert reel mit ein neues Objekt vom Typ Reel
                float[] pitch=[1,.87f,1.15f],level=[1,.55f,.38f],begin=[.4f,3.9f,6.6f];  // ↳ Legt pitch, level, begin vom Typ float[] an
                for(int frog=0;frog<3;frog++)  // ↳ Wiederholt den Schritt, solange frog<3
                    for(int bout=0;bout<2;bout++){  // ↳ Wiederholt den Schritt, solange bout<2
                        int notes=4+dice.Below(4);  // ↳ Initialisiert notes mit 4+dice.Below(4)
                        float start=begin[frog]+bout*(3.6f+dice.Unit()*1.2f),rate=3.3f*Sqrt(pitch[frog]);  // ↳ Legt start, rate vom Typ float an
                        for(int n=0;n<notes;n++){  // ↳ Wiederholt den Schritt, solange n<notes
                            int first=(int)((start+n/rate)*Rate),frames=(int)(.115f*Rate);  // ↳ Legt first, frames vom Typ int an
                            float carrier=1040*pitch[frog]*(1+dice.Bipolar()*.012f);  // ↳ Initialisiert carrier mit 1040*pitch[frog]*(1+dice.Bipolar()*.012f)
                            for(int i=0;i<frames;i++){  // ↳ Wiederholt den Schritt, solange i<frames
                                float t=i/(float)Rate,u=i/(float)frames;  // ↳ Legt t, u vom Typ float an
                                float pulse=.5f-.5f*Cos(Tau*57*t);  // ↳ Initialisiert pulse mit .5f-.5f*Cos(Tau*57*t)
                                float voice=Sin(Tau*carrier*t)+.42f*Sin(Tau*2*carrier*t)+.5f*Sin(Tau*.5f*carrier*t);  // ↳ Initialisiert voice mit Sin(Tau*carrier*t)+.42f*Sin…
                                reel.Add(first+i,level[frog]*Pow(Sin(PI*u),.6f)*pulse*pulse*voice*(n==0?.7f:1));  // ↳ Ergänzt first+i in reel
                            }  // ↳ Ende von Zählschleife
                        }  // ↳ Ende von Zählschleife
                    }  // ↳ Ende von Zählschleife
                return reel.Wave;  // ↳ Liefert reel.Wave
            }  // ↳ Ende von Fallunterscheidung für key
            case "rustle":{  // ↳ Behandelt den Wert "rustle"
                // Foliage moving in gusts. The swells repeat with the loop, the fine flutter is noise.
                const float seconds=8;  // ↳ Initialisiert seconds mit 8
                int frames=(int)(seconds*Rate),overlap=Rate/2;  // ↳ Legt frames, overlap vom Typ int an
                var take=new float[frames+overlap];  // ↳ Initialisiert take mit new float[frames+overlap]
                var band=Filter.Band(2700,.7f);var high=Filter.High(950);  // ↳ Initialisiert band mit Filter.Band(2700,.7f)
                float a=dice.Unit()*Tau,b=dice.Unit()*Tau,c=dice.Unit()*Tau,flutter=0;  // ↳ Legt a, b, c, flutter vom Typ float an
                for(int i=0;i<take.Length;i++){  // ↳ Wiederholt den Schritt, solange i<take.Length
                    float t=(i%frames)/(float)Rate;  // ↳ Initialisiert t mit (i%frames)/(float)Rate
                    float gust=.5f+.27f*Sin(Tau*1/seconds*t+a)+.15f*Sin(Tau*3/seconds*t+b)+.08f*Sin(Tau*4/seconds*t+c);  // ↳ Initialisiert gust mit .5f+.27f*Sin(Tau*1/seconds*t+a)+.15f*Sin…
                    flutter+=(dice.Bipolar()-flutter)*.006f;  // ↳ Ergänzt flutter um (dice.Bipolar()-flutter)*.006f
                    float leaves=high.Run(band.Run(dice.Bipolar()));  // ↳ Initialisiert leaves mit high.Run(band.Run(dice.Bipolar()))
                    take[i]=leaves*(.22f+.78f*gust*gust)*(1+Math.Clamp(flutter*14,-.6f,.9f));  // ↳ Setzt take[i] auf leaves*(.22f+.78f*gust*gust)*(1+Math.Clamp…
                }  // ↳ Ende von Zählschleife
                return Reel.Seamless(take,frames);  // ↳ Liefert Reel.Seamless(take,frames)
            }  // ↳ Ende von Fallunterscheidung für key
            case "pane":{  // ↳ Behandelt den Wert "pane"
                // Rain on the panes of a greenhouse: many small bright taps over a thin wash.
                const float seconds=6;  // ↳ Initialisiert seconds mit 6
                var reel=new Reel(seconds,true);  // ↳ Initialisiert reel mit ein neues Objekt vom Typ Reel
                for(int drop=0;drop<290;drop++){  // ↳ Wiederholt den Schritt, solange drop<290
                    float at=dice.Unit()*seconds,size=dice.Unit();  // ↳ Legt at, size vom Typ float an
                    reel.Ping(at,2100+dice.Unit()*2500,.004f+.006f*size,.25f+.75f*size*size);  // ↳ Ruft reel.Ping auf
                    reel.Burst(ref dice,at,.004f,5200,1.2f,.5f*size,.0015f);  // ↳ Ruft reel.Burst auf
                }  // ↳ Ende von Zählschleife
                int overlap=Rate/2;  // ↳ Initialisiert overlap mit Rate/2
                var wash=new float[reel.Wave.Length+overlap];  // ↳ Initialisiert wash mit new float[reel.Wave.Length+overlap]
                var band=Filter.Band(3300,.55f);  // ↳ Initialisiert band mit Filter.Band(3300,.55f)
                for(int i=0;i<wash.Length;i++)wash[i]=band.Run(dice.Bipolar())*.07f;  // ↳ Wiederholt den Schritt, solange i<wash.Length
                var bed=Reel.Seamless(wash,reel.Wave.Length);  // ↳ Initialisiert bed mit Reel.Seamless(wash,reel.Wave.Length)
                for(int i=0;i<bed.Length;i++)reel.Wave[i]+=bed[i];  // ↳ Wiederholt den Schritt, solange i<bed.Length
                return reel.Wave;  // ↳ Liefert reel.Wave
            }  // ↳ Ende von Fallunterscheidung für key
            case "drip":{  // ↳ Behandelt den Wert "drip"
                const float seconds=7;  // ↳ Initialisiert seconds mit 7
                var reel=new Reel(seconds,true);  // ↳ Initialisiert reel mit ein neues Objekt vom Typ Reel
                float at=.2f;  // ↳ Initialisiert at mit .2f
                while(at<seconds-.25f){  // ↳ Wiederholt den Block, solange at<seconds-.25f
                    float pitch=dice.Below(3)==0?1.32f:1,size=.55f+.45f*dice.Unit();  // ↳ Legt pitch, size vom Typ float an
                    reel.Tone(at,.05f,760*pitch,1260*pitch,size,.002f,.034f,curve:.6f);  // ↳ Ruft reel.Tone auf
                    reel.Burst(ref dice,at,.014f,3100,1,.2f*size,.004f);  // ↳ Ruft reel.Burst auf
                    at+=.34f+dice.Unit()*.62f;  // ↳ Ergänzt at um .34f+dice.Unit()*.62f
                }  // ↳ Ende von while-Schleife
                return reel.Wave;  // ↳ Liefert reel.Wave
            }  // ↳ Ende von Fallunterscheidung für key
            case "barrel":{  // ↳ Behandelt den Wert "barrel"
                // Roof water running down the pipe into a half-full rain barrel: a thin stream and gurgles in the hollow body.
                const float seconds=7;  // ↳ Initialisiert seconds mit 7
                int frames=(int)(seconds*Rate),overlap=Rate/2;  // ↳ Legt frames, overlap vom Typ int an
                var take=new float[frames+overlap];  // ↳ Initialisiert take mit new float[frames+overlap]
                var stream=Filter.Band(1900,.8f);var body=Filter.Band(310,3.5f);  // ↳ Initialisiert stream mit Filter.Band(1900,.8f)
                float a=dice.Unit()*Tau,b=dice.Unit()*Tau;  // ↳ Legt a, b vom Typ float an
                for(int i=0;i<take.Length;i++){  // ↳ Wiederholt den Schritt, solange i<take.Length
                    float t=(i%frames)/(float)Rate,white=dice.Bipolar();  // ↳ Legt t, white vom Typ float an
                    float flow=.75f+.17f*Sin(Tau*2/seconds*t+a)+.08f*Sin(Tau*5/seconds*t+b);  // ↳ Initialisiert flow mit .75f+.17f*Sin(Tau*2/seconds*t+a)+.08f*Sin…
                    take[i]=(stream.Run(white)*.24f+body.Run(white)*.9f)*flow;  // ↳ Setzt take[i] auf (stream.Run(white)*.24f+body.Run(white)*…
                }  // ↳ Ende von Zählschleife
                var reel=new Reel(seconds,true);  // ↳ Initialisiert reel mit ein neues Objekt vom Typ Reel
                var bed=Reel.Seamless(take,frames);  // ↳ Initialisiert bed mit Reel.Seamless(take,frames)
                for(int i=0;i<frames;i++)reel.Wave[i]=bed[i];  // ↳ Wiederholt den Schritt, solange i<frames
                for(int n=0;n<46;n++){  // ↳ Wiederholt den Schritt, solange n<46
                    float pitch=330+dice.Unit()*560,size=.25f+.75f*dice.Unit();  // ↳ Legt pitch, size vom Typ float an
                    reel.Tone(dice.Unit()*seconds,.03f+.03f*size,pitch,pitch*(1.5f+.5f*dice.Unit()),.3f*size,.003f,.02f,curve:.7f);  // ↳ Ruft reel.Tone auf
                }  // ↳ Ende von Zählschleife
                return reel.Wave;  // ↳ Liefert reel.Wave
            }  // ↳ Ende von Fallunterscheidung für key
            case "shore":{  // ↳ Behandelt den Wert "shore"
                // Small waves on a pond bank with a little foam and a few bubbles.
                const float seconds=9;  // ↳ Initialisiert seconds mit 9
                int frames=(int)(seconds*Rate),overlap=Rate/2;  // ↳ Legt frames, overlap vom Typ int an
                var take=new float[frames+overlap];  // ↳ Initialisiert take mit new float[frames+overlap]
                var low=Filter.Low(640);var foam=Filter.Band(1850,.6f);  // ↳ Initialisiert low mit Filter.Low(640)
                float a=dice.Unit()*Tau,b=dice.Unit()*Tau;  // ↳ Legt a, b vom Typ float an
                for(int i=0;i<take.Length;i++){  // ↳ Wiederholt den Schritt, solange i<take.Length
                    float t=(i%frames)/(float)Rate;  // ↳ Initialisiert t mit (i%frames)/(float)Rate
                    float wave=Pow(Max(0,Sin(Tau*4/seconds*t+a)),3)+.6f*Pow(Max(0,Sin(Tau*7/seconds*t+b)),3);  // ↳ Initialisiert wave mit Pow(Max(0,Sin(Tau*4/seconds*t+a)),3)+…
                    float white=dice.Bipolar();  // ↳ Initialisiert white mit dice.Bipolar()
                    take[i]=low.Run(white)*(.18f+wave)+foam.Run(white)*.3f*wave*wave;  // ↳ Setzt take[i] auf low.Run(white)*(.18f+wave)+foam.Run(white…
                }  // ↳ Ende von Zählschleife
                var reel=new Reel(seconds,true);  // ↳ Initialisiert reel mit ein neues Objekt vom Typ Reel
                var bed=Reel.Seamless(take,frames);  // ↳ Initialisiert bed mit Reel.Seamless(take,frames)
                for(int i=0;i<frames;i++)reel.Wave[i]=bed[i];  // ↳ Wiederholt den Schritt, solange i<frames
                for(int n=0;n<13;n++){  // ↳ Wiederholt den Schritt, solange n<13
                    float pitch=410+dice.Unit()*330;  // ↳ Initialisiert pitch mit 410+dice.Unit()*330
                    reel.Tone(dice.Unit()*seconds,.04f,pitch,pitch*1.9f,.05f+.07f*dice.Unit(),.003f,.03f,curve:.7f);  // ↳ Ruft reel.Tone auf
                }  // ↳ Ende von Zählschleife
                return reel.Wave;  // ↳ Liefert reel.Wave
            }  // ↳ Ende von Fallunterscheidung für key
            case "murmur":{  // ↳ Behandelt den Wert "murmur"
                // Several people talking at once, too far away to follow a word.
                const float seconds=9;  // ↳ Initialisiert seconds mit 9
                var reel=new Reel(seconds,true);  // ↳ Initialisiert reel mit ein neues Objekt vom Typ Reel
                (float First,float Second)[] vowels=[(730,1090),(530,1840),(300,2240),(570,840),(320,870),(640,1190)];  // ↳ Initialisiert vowels mit [(730,1090),(530,1840),(300,2240),(570,840…
                for(int person=0;person<9;person++){  // ↳ Wiederholt den Schritt, solange person<9
                    float voice=person<5?104+dice.Unit()*36:178+dice.Unit()*52,level=.45f+.55f*dice.Unit();  // ↳ Legt voice, level vom Typ float an
                    float at=dice.Unit()*1.5f;  // ↳ Initialisiert at mit dice.Unit()*1.5f
                    while(at<seconds){  // ↳ Wiederholt den Block, solange at<seconds
                        // A phrase of a few syllables, then a breath.
                        int syllables=3+dice.Below(6);  // ↳ Initialisiert syllables mit 3+dice.Below(6)
                        float fall=1.08f;  // ↳ Initialisiert fall mit 1.08f
                        for(int s=0;s<syllables&&at<seconds;s++){  // ↳ Wiederholt den Schritt, solange s<syllables&&at<seconds
                            float length=.11f+.1f*dice.Unit();  // ↳ Initialisiert length mit .11f+.1f*dice.Unit()
                            var (f1,f2)=vowels[dice.Below(vowels.Length)];  // ↳ Setzt var (f1,f2) auf vowels[dice.Below(vowels.Length)]
                            var first=Filter.Band(f1*(1+dice.Bipolar()*.06f),5);var second=Filter.Band(f2*(1+dice.Bipolar()*.06f),7);  // ↳ Initialisiert first mit Filter.Band(f1*(1+dice.Bipolar()*.06f),5)
                            float hz=voice*fall*(1+dice.Bipolar()*.07f),phase=0,stress=.6f+.4f*dice.Unit();  // ↳ Legt hz, phase, stress vom Typ float an
                            int start=(int)(at*Rate),frames=(int)(length*Rate),tail=(int)(.03f*Rate);  // ↳ Legt start, frames, tail vom Typ int an
                            int overtones=Math.Max(1,(int)(2600/hz));  // ↳ Initialisiert overtones mit den größeren Wert aus (1,(int)(2600/hz))
                            for(int i=0;i<frames+tail;i++){  // ↳ Wiederholt den Schritt, solange i<frames+tail
                                float t=i/(float)Rate,source=0;  // ↳ Legt t, source vom Typ float an
                                if(i<frames){  // ↳ Führt den Zweig aus, wenn i<frames
                                    phase+=Tau*hz*(1-.06f*t/length)/Rate;  // ↳ Ergänzt phase um Tau*hz*(1-.06f*t/length)/Rate
                                    for(int h=1;h<=overtones;h++)source+=Sin(h*phase)/h;  // ↳ Wiederholt den Schritt, solange h<=overtones
                                    source*=Min(1,t/.025f)*Min(1,(length-t)/.05f);  // ↳ Multipliziert source mit Min(1,t/.025f)*Min(1,(length-t…
                                }  // ↳ Ende von Bedingung i<frames
                                reel.Add(start+i,level*stress*(first.Run(source)+.6f*second.Run(source)+.05f*source));  // ↳ Ergänzt start+i in reel
                            }  // ↳ Ende von Zählschleife
                            at+=length+.02f+.05f*dice.Unit();  // ↳ Ergänzt at um length+.02f+.05f*dice.Unit()
                            fall-=.022f;  // ↳ Zieht .022f von fall ab
                        }  // ↳ Ende von Zählschleife
                        at+=.22f+dice.Unit()*.75f;  // ↳ Ergänzt at um .22f+dice.Unit()*.75f
                    }  // ↳ Ende von while-Schleife
                }  // ↳ Ende von Zählschleife
                var far=Filter.Low(2300);var thin=Filter.High(170);  // ↳ Initialisiert far mit Filter.Low(2300)
                for(int pass=0;pass<2;pass++)  // ↳ Wiederholt den Schritt, solange pass<2
                    for(int i=0;i<reel.Wave.Length;i++){float y=thin.Run(far.Run(reel.Wave[i]));if(pass==1)reel.Wave[i]=y;}  // ↳ Wiederholt den Schritt, solange i<reel.Wave.Length
                return reel.Wave;  // ↳ Liefert reel.Wave
            }  // ↳ Ende von Fallunterscheidung für key
            case "fan":{  // ↳ Behandelt den Wert "fan"
                // The cooling unit of a cold room: mains hum, a fan and a faint rattle.
                const float seconds=5;  // ↳ Initialisiert seconds mit 5
                int frames=(int)(seconds*Rate),overlap=Rate/2;  // ↳ Legt frames, overlap vom Typ int an
                var take=new float[frames+overlap];  // ↳ Initialisiert take mit new float[frames+overlap]
                var low=Filter.Low(880);var rattle=Filter.Band(1400,2);  // ↳ Initialisiert low mit Filter.Low(880)
                for(int i=0;i<take.Length;i++){  // ↳ Wiederholt den Schritt, solange i<take.Length
                    float white=dice.Bipolar();  // ↳ Initialisiert white mit dice.Bipolar()
                    take[i]=low.Run(white)*.5f+rattle.Run(white)*.1f;  // ↳ Setzt take[i] auf low.Run(white)*.5f+rattle.Run(white)*.1f
                }  // ↳ Ende von Zählschleife
                var wave=Reel.Seamless(take,frames);  // ↳ Initialisiert wave mit Reel.Seamless(take,frames)
                for(int i=0;i<frames;i++){  // ↳ Wiederholt den Schritt, solange i<frames
                    float t=i/(float)Rate;  // ↳ Initialisiert t mit i/(float)Rate
                    wave[i]=wave[i]*(1+.22f*Sin(Tau*24*t))+.05f*(.4f*Sin(Tau*50*t)+.5f*Sin(Tau*100*t)+.3f*Sin(Tau*200*t)+.12f*Sin(Tau*300*t));  // ↳ Setzt wave[i] auf wave[i]*(1+.22f*Sin(Tau*24*t))+.05f*(…
                }  // ↳ Ende von Zählschleife
                return wave;  // ↳ Liefert wave
            }  // ↳ Ende von Fallunterscheidung für key
            case "whistle":{  // ↳ Wind, der in einer Düse zwischen Gebäuden pfeift.
                // Wind singing in a narrow gap: two hollow resonances over a breath of air. The whistle swells and
                // dies away with the gusts, and its pitch rises a little with each one. The gusts repeat with the loop.
                const float seconds=8;  // ↳ Acht Sekunden, damit die Böen sich nicht hörbar wiederholen.
                int frames=(int)(seconds*Rate),overlap=Rate/2;  // ↳ Eine halbe Sekunde Überhang für die nahtlose Überblendung.
                var gusts=new float[frames+overlap];var low=new float[gusts.Length];var high=new float[gusts.Length];var breath=new float[gusts.Length];  // ↳ Hüllkurve und drei Klangschichten getrennt, damit jede auf ihr eigenes Maß kommt.
                var air=Filter.Band(1500,.8f);  // ↳ Der Atem der Luft liegt breit um 1,5 kHz.
                float a=dice.Unit()*Tau,b=dice.Unit()*Tau,c=dice.Unit()*Tau,d=dice.Unit()*Tau;  // ↳ Zufällige, aber feste Lage der Böen und des Flatterns.
                float y1=0,y2=0,z1=0,z2=0;  // ↳ Gedächtnis der beiden Resonatoren.
                const float r=.9965f;  // ↳ Polradius: rund 25 Hz Bandbreite, also ein deutlicher Ton und kein Rauschen.
                for(int i=0;i<gusts.Length;i++){  // ↳ Rechnet die Aufnahme samt Überhang.
                    float t=(i%frames)/(float)Rate;  // ↳ Die Zeit läuft im Überhang von vorn, so passen Böen und Tonhöhe an der Naht.
                    // Whole numbers of cycles per loop: 1, 3 and 5 gusts and 13 flutters in eight seconds.
                    float gust=Math.Clamp(.45f+.3f*Sin(Tau*1/seconds*t+a)+.18f*Sin(Tau*3/seconds*t+b)+.12f*Sin(Tau*5/seconds*t+c),0,1);  // ↳ Böenstärke von 0 bis 1.
                    float hz=730*(.94f+.12f*gust+.012f*Sin(Tau*13/seconds*t+d));  // ↳ Grundton um 730 Hz, in der Böe bis zu 6 % höher, dazu ein leichtes Flattern.
                    float white=dice.Bipolar();  // ↳ Ein gemeinsames Rauschen treibt alle Schichten.
                    float y=(1-r)*white+2*r*Cos(Tau*hz/Rate)*y1-r*r*y2;y2=y1;y1=y;  // ↳ Erster Resonator auf dem Grundton.
                    float z=(1-r)*white+2*r*Cos(Tau*hz*2.08f/Rate)*z1-r*r*z2;z2=z1;z1=z;  // ↳ Zweiter Resonator etwas über der Oktave, das klingt hohl wie in einer Mauerritze.
                    gusts[i]=gust;low[i]=y;high[i]=z;breath[i]=air.Run(white);  // ↳ Schichten zunächst ungemischt ablegen.
                }  // ↳ Ende der Aufnahme.
                static float Rms(float[] wave){double sum=0;foreach(float x in wave)sum+=x*x;return (float)Math.Sqrt(sum/wave.Length)+1e-9f;}  // ↳ Mittlerer Pegel einer Schicht.
                float toLow=1/Rms(low),toHigh=.38f/Rms(high),toBreath=.16f/Rms(breath);  // ↳ Feste Verhältnisse: Oberton gut 8 dB, Luft 16 dB unter dem Grundton.
                var take=new float[gusts.Length];  // ↳ Die gemischte Aufnahme.
                for(int i=0;i<take.Length;i++)  // ↳ Mischt Abtastwert für Abtastwert.
                    take[i]=Pow(gusts[i],2.2f)*(low[i]*toLow+high[i]*toHigh)+(.3f+.7f*gusts[i])*breath[i]*toBreath;  // ↳ Der Ton kommt fast nur in der Böe, die Luft rauscht immer leise mit.
                return Reel.Seamless(take,frames);  // ↳ Blendet den Überhang in den Anfang, die Schleife läuft ohne Naht.
            }  // ↳ Ende des Windpfeifens.
            case "spout":{  // ↳ Wasser, das aus dem Rohr des Brunnens ins Becken plätschert.
                // A bright stream, the hollow of the basin and many small bubbles. The hand pump delivers the water
                // in surges, seven to the loop.
                const float seconds=6;  // ↳ Sechs Sekunden reichen für jeden Gang am Brunnen.
                int frames=(int)(seconds*Rate),overlap=Rate/2;  // ↳ Eine halbe Sekunde Überhang für die nahtlose Überblendung.
                var take=new float[frames+overlap];  // ↳ Aufnahme samt Überhang.
                var stream=Filter.Band(1250,.55f);var fizz=Filter.High(3200);var basin=Filter.Band(240,2.5f);  // ↳ Strahl um 1,25 kHz, feines Zischen darüber, Hohlklang des Beckens bei 240 Hz.
                float a=dice.Unit()*Tau,ripple=0;  // ↳ Feste Lage der Pumpstöße und ein langsam wanderndes Plätschern.
                for(int i=0;i<take.Length;i++){  // ↳ Rechnet die Aufnahme samt Überhang.
                    float t=(i%frames)/(float)Rate,white=dice.Bipolar();  // ↳ Die Zeit läuft im Überhang von vorn, so passen die Pumpstöße an der Naht.
                    float surge=.62f+.38f*Pow(.5f+.5f*Sin(Tau*7/seconds*t+a),.8f);  // ↳ Sieben Pumpstöße je Schleife, gut einer je Sekunde.
                    ripple+=(dice.Bipolar()-ripple)*.004f;  // ↳ Langsames Schwanken des Strahls.
                    float plash=1+Math.Clamp(ripple*10,-.5f,.8f);  // ↳ Das Zischen wird im Schwanken mal lauter, mal leiser.
                    take[i]=(stream.Run(white)*.5f+fizz.Run(white)*.12f*plash+basin.Run(white)*.6f)*surge;  // ↳ Strahl, Zischen und Becken folgen gemeinsam dem Pumpstoß.
                }  // ↳ Ende der Aufnahme.
                var reel=new Reel(seconds,true);  // ↳ Schleife für die Bläschen, die über die Naht reichen dürfen.
                var bed=Reel.Seamless(take,frames);  // ↳ Wasserbett ohne Naht.
                for(int i=0;i<frames;i++)reel.Wave[i]=bed[i];  // ↳ Übernimmt das Bett in die Schleife.
                for(int n=0;n<190;n++){  // ↳ Gut 30 Bläschen je Sekunde ergeben das Plätschern.
                    float pitch=520+dice.Unit()*900,size=.3f+.7f*dice.Unit();  // ↳ Kleine Bläschen klingen höher, große länger und lauter.
                    reel.Tone(dice.Unit()*seconds,.018f+.03f*size,pitch,pitch*(1.6f+.6f*dice.Unit()),.18f*size,.002f,.014f,curve:.6f);  // ↳ Jedes Bläschen steigt beim Platzen rasch in der Tonhöhe.
                }  // ↳ Ende der Bläschen.
                return reel.Wave;  // ↳ Liefert die fertige Schleife.
            }  // ↳ Ende des Brunnenplätscherns.
            case "canopy":{  // ↳ Wipfelrauschen: der Wind fährt durch die Kronen des Waldes am Hofrand.
                // A whole forest in the wind: a broad, dark roar that swells as the gusts sweep through the crowns. In the
                // strongest gusts the leaves add a bright shimmer. One, two and five gusts per loop repeat with the loop.
                const float seconds=10;  // ↳ Zehn Sekunden, damit sich die Böen nicht hörbar wiederholen.
                int frames=(int)(seconds*Rate),overlap=Rate/2;  // ↳ Eine halbe Sekunde Überhang für die nahtlose Überblendung.
                var take=new float[frames+overlap];  // ↳ Aufnahme samt Überhang.
                var body=Filter.Band(600,.5f);var dark=Filter.Low(1500,.6f);var deep=Filter.Low(220);var leaf=Filter.Band(2600,.9f);  // ↳ Rauschen der Kronen um 600 Hz, oben gedämpft, tiefes Brausen darunter, Blätter um 2,6 kHz.
                float a=dice.Unit()*Tau,b=dice.Unit()*Tau,c=dice.Unit()*Tau,drift=0;  // ↳ Feste Lage der Böen und ein langsam wanderndes Schwanken.
                for(int i=0;i<take.Length;i++){  // ↳ Rechnet die Aufnahme samt Überhang.
                    float t=(i%frames)/(float)Rate,white=dice.Bipolar();  // ↳ Die Zeit läuft im Überhang von vorn, so passen die Böen an der Naht.
                    float gust=Math.Clamp(.42f+.26f*Sin(Tau*1/seconds*t+a)+.17f*Sin(Tau*2/seconds*t+b)+.1f*Sin(Tau*5/seconds*t+c),0,1);  // ↳ Böenstärke von 0 bis 1.
                    drift+=(dice.Bipolar()-drift)*.002f;  // ↳ Langsames Schwanken zwischen den Böen.
                    float roar=(dark.Run(body.Run(white))*1.1f+deep.Run(white)*.5f)*(.2f+.8f*gust*gust)*(1+Math.Clamp(drift*8,-.4f,.4f));  // ↳ Das dunkle Brausen schwillt mit der Böe an.
                    take[i]=roar+leaf.Run(white)*.35f*gust*gust*gust;  // ↳ Erst in der starken Böe rascheln die Blätter hell mit.
                }  // ↳ Ende der Aufnahme.
                return Reel.Seamless(take,frames);  // ↳ Blendet den Überhang in den Anfang, die Schleife läuft ohne Naht.
            }  // ↳ Ende des Wipfelrauschens.
            case "brook":{  // ↳ Der Talbach: Wasser, das über Steine in den Auensee rinnt.
                // A rushing bed of water, five places where it tumbles over stones and babbles in its own pitch and pace,
                // and many small bubbles in between. Events that cross the seam continue at the start of the loop.
                const float seconds=8;  // ↳ Acht Sekunden für ein gleichmäßiges Plätschern.
                int frames=(int)(seconds*Rate),overlap=Rate/2;  // ↳ Eine halbe Sekunde Überhang für das Wasserbett.
                var take=new float[frames+overlap];  // ↳ Wasserbett samt Überhang.
                var rush=Filter.Band(800,.45f);var deep=Filter.Low(280);var hiss=Filter.High(3500);  // ↳ Rauschen um 800 Hz, tiefes Strömen und ein feines Zischen.
                float ripple=0;  // ↳ Langsames Schwanken der Strömung.
                for(int i=0;i<take.Length;i++){  // ↳ Rechnet das Bett samt Überhang.
                    float white=dice.Bipolar();  // ↳ Ein gemeinsames Rauschen treibt alle Schichten.
                    ripple+=(dice.Bipolar()-ripple)*.003f;  // ↳ Die Strömung schwankt leicht.
                    take[i]=rush.Run(white)*.45f*(1+Math.Clamp(ripple*9,-.35f,.5f))+deep.Run(white)*.35f+hiss.Run(white)*.05f;  // ↳ Rauschen, Strömen und Zischen.
                }  // ↳ Ende des Wasserbetts.
                var reel=new Reel(seconds,true);  // ↳ Schleife für das Plätschern, das über die Naht reichen darf.
                var bed=Reel.Seamless(take,frames);  // ↳ Wasserbett ohne Naht.
                for(int i=0;i<frames;i++)reel.Wave[i]=bed[i];  // ↳ Übernimmt das Bett in die Schleife.
                for(int place=0;place<5;place++){  // ↳ Fünf Stellen, an denen das Wasser über Steine fällt.
                    float pitch=480+dice.Unit()*1300,pace=7+dice.Unit()*8,level=.5f+.5f*dice.Unit();  // ↳ Jede Stelle mit eigener Tonlage, eigenem Takt und eigener Stärke.
                    float at=dice.Unit()/pace;  // ↳ Erster Schwall dieser Stelle.
                    while(at<seconds){  // ↳ Die Stelle gluckert die ganze Schleife hindurch.
                        float hz=pitch*(1+dice.Bipolar()*.12f),size=.4f+.6f*dice.Unit();  // ↳ Jeder Schwall etwas anders gestimmt und groß.
                        reel.Tone(at,.02f+.035f*size,hz,hz*(1.35f+.5f*dice.Unit()),.22f*level*size,.002f,.012f,curve:.6f);  // ↳ Die Blase steigt beim Platzen in der Tonhöhe.
                        at+=(.6f+.8f*dice.Unit())/pace;  // ↳ Unregelmäßiger Abstand bis zum nächsten Schwall.
                    }  // ↳ Ende dieser Stelle.
                }  // ↳ Ende der Stellen.
                for(int n=0;n<320;n++){  // ↳ Vierzig kleine Bläschen je Sekunde dazwischen.
                    float hz=900+dice.Unit()*2600,size=dice.Unit();  // ↳ Kleine Bläschen klingen hoch und leise.
                    reel.Tone(dice.Unit()*seconds,.01f+.02f*size,hz,hz*1.7f,.09f*size,.002f,.008f,curve:.6f);  // ↳ Jedes steigt beim Platzen.
                }  // ↳ Ende der Bläschen.
                return reel.Wave;  // ↳ Liefert die fertige Schleife.
            }  // ↳ Ende des Talbachs.
            case "tit":{  // ↳ Behandelt den Wert "tit"
                var reel=new Reel(1.45f,false);  // ↳ Initialisiert reel mit ein neues Objekt vom Typ Reel
                for(int n=0;n<3;n++){  // ↳ Wiederholt den Schritt, solange n<3
                    float at=.03f+n*.44f;  // ↳ Initialisiert at mit .03f+n*.44f
                    reel.Tone(at,.1f,4150,4020,.9f,.008f,.03f,.07f);  // ↳ Ruft reel.Tone auf
                    reel.Tone(at+.14f,.12f,3380,3260,1,.008f,.04f,.07f);  // ↳ Ruft reel.Tone auf
                }  // ↳ Ende von Zählschleife
                return reel.Wave;  // ↳ Liefert reel.Wave
            }  // ↳ Ende von Fallunterscheidung für key
            case "chiff":{  // ↳ Behandelt den Wert "chiff"
                var reel=new Reel(2.3f,false);  // ↳ Initialisiert reel mit ein neues Objekt vom Typ Reel
                for(int n=0;n<9;n++){  // ↳ Wiederholt den Schritt, solange n<9
                    float pitch=n%2==0?4450:3620;  // ↳ Initialisiert pitch mit je nach n%2==0 entweder 4450 oder 3620
                    reel.Tone(.03f+n*.24f,.075f,pitch*1.08f,pitch*.86f,n%2==0?.9f:1,.004f,.045f,.06f,curve:.7f);  // ↳ Ruft reel.Tone auf
                }  // ↳ Ende von Zählschleife
                return reel.Wave;  // ↳ Liefert reel.Wave
            }  // ↳ Ende von Fallunterscheidung für key
            case "blackbird":{  // ↳ Behandelt den Wert "blackbird"
                var reel=new Reel(2.75f,false);  // ↳ Initialisiert reel mit ein neues Objekt vom Typ Reel
                (float At,float Length,float From,float To)[] notes=[(.03f,.22f,2080,2520),(.26f,.19f,2520,1900),(.52f,.27f,1760,2330),  // ↳ Initialisiert notes mit [(.03f,.22f,2080,2520),(.26f,.19f,2520…
                    (.8f,.17f,2330,2720),(1.08f,.32f,2040,1690)];  // ↳ Ergänzt den Wert für notes
                foreach(var note in notes)reel.Tone(note.At,note.Length,note.From,note.To,1,.025f,.06f,.13f,.03f,vibrato:.012f);  // ↳ Verarbeitet jedes note aus notes
                // The thin, hurried ending that follows each fluted phrase.
                for(int n=0;n<6;n++){  // ↳ Wiederholt den Schritt, solange n<6
                    float pitch=4600+dice.Unit()*1700;  // ↳ Initialisiert pitch mit 4600+dice.Unit()*1700
                    reel.Tone(1.55f+n*.085f,.05f,pitch,pitch*(.86f+.3f*dice.Unit()),.26f,.005f,.02f);  // ↳ Ruft reel.Tone auf
                }  // ↳ Ende von Zählschleife
                return reel.Wave;  // ↳ Liefert reel.Wave
            }  // ↳ Ende von Fallunterscheidung für key
            case "cuckoo":{  // ↳ Behandelt den Wert "cuckoo"
                var reel=new Reel(2.5f,false);  // ↳ Initialisiert reel mit ein neues Objekt vom Typ Reel
                for(int n=0;n<2;n++){  // ↳ Wiederholt den Schritt, solange n<2
                    float at=.04f+n*1.18f;  // ↳ Initialisiert at mit .04f+n*1.18f
                    reel.Tone(at,.18f,672,660,.9f,.025f,.06f,.24f,.06f);  // ↳ Ruft reel.Tone auf
                    reel.Tone(at+.31f,.27f,545,531,1,.025f,.09f,.24f,.06f);  // ↳ Ruft reel.Tone auf
                }  // ↳ Ende von Zählschleife
                return reel.Wave;  // ↳ Liefert reel.Wave
            }  // ↳ Ende von Fallunterscheidung für key
            case "sparrow":{  // ↳ Behandelt den Wert "sparrow"
                var reel=new Reel(1.15f,false);  // ↳ Initialisiert reel mit ein neues Objekt vom Typ Reel
                foreach(float at in new[]{.02f,.25f,.43f,.82f}){  // ↳ Verarbeitet jedes at aus new[]{.02f,.25f,.43f,.82f}
                    float pitch=1+dice.Bipolar()*.06f;  // ↳ Initialisiert pitch mit 1+dice.Bipolar()*.06f
                    reel.Tone(at,.036f,3500*pitch,4800*pitch,.9f,.004f,.008f,.2f,.08f);  // ↳ Ruft reel.Tone auf
                    reel.Tone(at+.034f,.05f,4800*pitch,3250*pitch,1,.003f,.03f,.2f,.08f,tremolo:120,depth:.3f);  // ↳ Ruft reel.Tone auf
                }  // ↳ Ende von Schleife über new[]{.02f,.25f,.43f,.82f}
                return reel.Wave;  // ↳ Liefert reel.Wave
            }  // ↳ Ende von Fallunterscheidung für key
            case "swift":{  // ↳ Behandelt den Wert "swift"
                var reel=new Reel(1.45f,false);  // ↳ Initialisiert reel mit ein neues Objekt vom Typ Reel
                reel.Tone(.02f,.55f,6900,5500,1,.03f,.12f,curve:.35f,tremolo:48,depth:.6f);  // ↳ Ruft reel.Tone auf
                reel.Tone(.72f,.6f,6500,5250,.8f,.03f,.16f,curve:.35f,tremolo:45,depth:.6f);  // ↳ Ruft reel.Tone auf
                return reel.Wave;  // ↳ Liefert reel.Wave
            }  // ↳ Ende von Fallunterscheidung für key
            case "pigeon":{  // ↳ Behandelt den Wert "pigeon"
                var reel=new Reel(3.3f,false);  // ↳ Initialisiert reel mit ein neues Objekt vom Typ Reel
                (float At,float Length,float Pitch,float Gain)[] coos=[(.04f,.28f,468,.7f),(.44f,.56f,498,1),(1.12f,.3f,452,.75f),(1.78f,.28f,468,.7f),(2.22f,.36f,440,.8f)];  // ↳ Initialisiert coos mit [(.04f,.28f,468,.7f),(.44f,.56f,498,1),(1…
                foreach(var coo in coos)reel.Tone(coo.At,coo.Length,coo.Pitch*.97f,coo.Pitch*.95f,coo.Gain,.06f,.1f,.3f,.05f,vibrato:.008f,bend:coo.Pitch*.05f);  // ↳ Verarbeitet jedes coo aus coos
                return reel.Wave;  // ↳ Liefert reel.Wave
            }  // ↳ Ende von Fallunterscheidung für key
            case "crow":{  // ↳ Behandelt den Wert "crow"
                var reel=new Reel(1.65f,false);  // ↳ Initialisiert reel mit ein neues Objekt vom Typ Reel
                for(int n=0;n<3;n++){  // ↳ Wiederholt den Schritt, solange n<3
                    int first=(int)((.03f+n*.52f)*Rate),frames=(int)(.31f*Rate);  // ↳ Legt first, frames vom Typ int an
                    var throat=Filter.Band(1500,3);var beak=Filter.Band(2650,4);var rough=Filter.Low(130);  // ↳ Initialisiert throat mit Filter.Band(1500,3)
                    float phase=0;  // ↳ Initialisiert phase mit 0
                    for(int i=0;i<frames+400;i++){  // ↳ Wiederholt den Schritt, solange i<frames+400
                        float t=i/(float)Rate,u=Min(1,i/(float)frames),source=0;  // ↳ Legt t, u, source vom Typ float an
                        if(i<frames){  // ↳ Führt den Zweig aus, wenn i<frames
                            phase+=Tau*(565-95*u)/Rate;  // ↳ Ergänzt phase um Tau*(565-95*u)/Rate
                            for(int h=1;h<=14;h++)source+=Sin(h*phase)/h;  // ↳ Wiederholt den Schritt, solange h<=14
                            // The hoarseness of the call comes from an irregular flutter of the source.
                            source*=(1+5*rough.Run(dice.Bipolar()))*Min(1,t/.02f)*Min(1,(.31f-t)/.08f);  // ↳ Multipliziert source mit (1+5*rough.Run(dice.Bipolar())…
                        }  // ↳ Ende von Bedingung i<frames
                        reel.Add(first+i,(n==1?1:.8f)*(throat.Run(source)+.5f*beak.Run(source)+.08f*source));  // ↳ Ergänzt first+i in reel
                    }  // ↳ Ende von Zählschleife
                }  // ↳ Ende von Zählschleife
                return reel.Wave;  // ↳ Liefert reel.Wave
            }  // ↳ Ende von Fallunterscheidung für key
            case "robin":{  // ↳ Behandelt den Wert "robin"
                var reel=new Reel(2.35f,false);  // ↳ Initialisiert reel mit ein neues Objekt vom Typ Reel
                float at=.03f;  // ↳ Initialisiert at mit .03f
                while(at<2.1f){  // ↳ Wiederholt den Block, solange at<2.1f
                    float length=.05f+.09f*dice.Unit(),pitch=3300+dice.Unit()*3600;  // ↳ Legt length, pitch vom Typ float an
                    bool trill=dice.Below(4)==0;  // ↳ Initialisiert trill mit dice.Below(4)==0
                    reel.Tone(at,length,pitch,pitch*(.82f+.36f*dice.Unit()),.45f+.55f*dice.Unit(),.006f,.02f,.04f,  // ↳ Ruft reel.Tone auf
                        tremolo:trill?42:0,depth:trill?.7f:0);  // ↳ Übergibt trill?42:0
                    at+=length+.02f+.05f*dice.Unit();  // ↳ Ergänzt at um length+.02f+.05f*dice.Unit()
                }  // ↳ Ende von while-Schleife
                return reel.Wave;  // ↳ Liefert reel.Wave
            }  // ↳ Ende von Fallunterscheidung für key
            case "owl":{  // ↳ Behandelt den Wert "owl"
                // Tawny owl: one long note, a pause, a short one and a quavering close.
                var reel=new Reel(4.3f,false);  // ↳ Initialisiert reel mit ein neues Objekt vom Typ Reel
                reel.Tone(.05f,.88f,655,610,1,.13f,.25f,.11f,.04f,bend:18);  // ↳ Ruft reel.Tone auf
                reel.Tone(2.4f,.15f,640,625,.65f,.04f,.07f,.11f,.04f);  // ↳ Ruft reel.Tone auf
                reel.Tone(2.82f,1.25f,660,598,1,.1f,.42f,.11f,.04f,tremolo:9.5f,depth:.72f);  // ↳ Ruft reel.Tone auf
                return reel.Wave;  // ↳ Liefert reel.Wave
            }  // ↳ Ende von Fallunterscheidung für key
            case "rooster":{  // ↳ Behandelt den Wert "rooster"
                var reel=new Reel(2.3f,false);  // ↳ Initialisiert reel mit ein neues Objekt vom Typ Reel
                (float At,float Length,float From,float To)[] cry=[(.03f,.16f,560,705),(.23f,.13f,660,765),(.4f,.2f,720,865),(.64f,1.3f,905,560)];  // ↳ Initialisiert cry mit [(.03f,.16f,560,705),(.23f,.13f,660,765),(…
                foreach(var part in cry){  // ↳ Verarbeitet jedes part aus cry
                    int first=(int)(part.At*Rate),frames=(int)(part.Length*Rate);  // ↳ Legt first, frames vom Typ int an
                    float phase=0;  // ↳ Initialisiert phase mit 0
                    for(int i=0;i<frames;i++){  // ↳ Wiederholt den Schritt, solange i<frames
                        float t=i/(float)Rate,u=i/(float)frames;  // ↳ Legt t, u vom Typ float an
                        // The last cry holds its pitch and only then sinks.
                        float hz=part.Length>1?part.From+(part.To-part.From)*Pow(u,2.6f):part.From+(part.To-part.From)*u;  // ↳ Initialisiert hz mit je nach part.Length>1 entweder part.From+(part… oder part.From+(part…
                        phase+=Tau*hz/Rate;  // ↳ Ergänzt phase um Tau*hz/Rate
                        float voice=0;  // ↳ Initialisiert voice mit 0
                        for(int h=1;h<=9&&h*hz<Rate*.45f;h++){  // ↳ Wiederholt den Schritt, solange h<=9&&h*hz<Rate*.45f
                            float distance=(h*hz-1950)/720;  // ↳ Initialisiert distance mit (h*hz-1950)/720
                            voice+=Sin(h*phase)*(1+2.3f*Exp(-distance*distance))/Pow(h,.6f);  // ↳ Ergänzt voice um Sin(h*phase)*(1+2.3f*Exp…
                        }  // ↳ Ende von Zählschleife
                        float env=Min(1,t/.02f)*Min(1,(part.Length-t)/(part.Length>1?.4f:.04f));  // ↳ Initialisiert env mit Min(1,t/.02f)*Min(1,(part.Length-t)/(part…
                        reel.Add(first+i,env*voice*(1-.24f*(.5f+.5f*Sin(Tau*71*t))));  // ↳ Ergänzt first+i in reel
                    }  // ↳ Ende von Zählschleife
                }  // ↳ Ende von Schleife über cry
                return reel.Wave;  // ↳ Liefert reel.Wave
            }  // ↳ Ende von Fallunterscheidung für key
            case "woodpecker":{  // ↳ Buntspecht: er trommelt im späten Winter und Frühling auf einen hohlen Ast.
                // Two rolls of fifteen strikes, about twenty a second, slowing a little and fading towards the end. Each strike
                // is a sharp knock with the two resonances of the dead branch.
                var reel=new Reel(2.3f,false);  // ↳ Zwei Wirbel in gut zwei Sekunden.
                foreach(float start in new[]{.03f,1.35f}){  // ↳ Beginn der beiden Wirbel.
                    float at=start;  // ↳ Zeitpunkt des nächsten Schlags.
                    for(int n=0;n<15;n++){  // ↳ Fünfzehn Schläge je Wirbel.
                        float u=n/14f,strike=1-.55f*u;  // ↳ Anteil des Wirbels und Stärke des Schlags, gegen Ende leiser.
                        reel.Burst(ref dice,at,.012f,1250,.9f,1.2f*strike,.0035f);  // ↳ Der trockene Anschlag des Schnabels.
                        reel.Ping(at,640,.018f,.55f*strike);reel.Ping(at,1580,.01f,.3f*strike);  // ↳ Der hohle Ast klingt bei 640 und 1580 Hz nach.
                        at+=.046f+.012f*u;  // ↳ Gut zwanzig Schläge je Sekunde, zum Ende etwas langsamer.
                    }  // ↳ Ende des Wirbels.
                }  // ↳ Ende der Wirbel.
                return reel.Wave;  // ↳ Liefert den fertigen Klang.
            }  // ↳ Ende des Spechts.
            case "jay":{  // ↳ Eichelhäher: ein heiserer Warnschrei am Waldrand.
                var reel=new Reel(1.25f,false);  // ↳ Zwei Schreie in gut einer Sekunde.
                for(int n=0;n<2;n++)  // ↳ Der Häher schreit meist zweimal.
                    reel.Throat(ref dice,.03f+n*.62f,.42f,1150,1250,950,[(1900,2,1),(3100,2.5f,.9f),(4400,3,.6f)],  // ↳ Hell um 1,9, 3,1 und 4,4 kHz.
                        rough:14,breath:.9f,gain:n==0?1:.85f,attack:.01f,release:.1f,pulse:70,depth:.35f);  // ↳ Stark heiser und rauschend, mit schnellem Rattern.
                return reel.Wave;  // ↳ Liefert den fertigen Klang.
            }  // ↳ Ende des Hähers.
            case "wren":{  // ↳ Zaunkönig: ein winziger Vogel mit sehr lautem, schnellem Gesang im Unterholz und am Bach.
                // Clear opening notes, a high trill, quick chirps, a lower and longer trill and a short closing flourish.
                var reel=new Reel(3.2f,false);  // ↳ Gut drei Sekunden Gesang.
                float at=.03f;  // ↳ Zeitpunkt der nächsten Note.
                for(int n=0;n<6;n++){float hz=5200+dice.Unit()*1600;reel.Tone(at,.045f,hz*1.12f,hz*.9f,.7f+.3f*dice.Unit(),.003f,.012f);at+=.075f;}  // ↳ Sechs klare Einleitungstöne zwischen 5 und 7 kHz.
                for(int n=0;n<22;n++){reel.Tone(at,.022f,4600,4000,.85f,.002f,.008f);at+=.033f;}  // ↳ Erster Triller: 22 kurze Töne um 4,3 kHz, dreißig je Sekunde.
                for(int n=0;n<10;n++){float hz=4800+dice.Unit()*2400;reel.Tone(at,.035f,hz,hz*(.8f+.4f*dice.Unit()),.8f,.003f,.01f);at+=.06f;}  // ↳ Zehn schnelle, wechselnde Töne.
                for(int n=0;n<28;n++){reel.Tone(at,.02f,3900,3500,.9f,.002f,.008f);at+=.03f;}  // ↳ Zweiter, tieferer und längerer Triller.
                for(int n=0;n<5;n++){float hz=6200-n*300;reel.Tone(at,.05f,hz,hz*.85f,.8f,.003f,.015f);at+=.07f;}  // ↳ Fallender Schlussschnörkel.
                return reel.Wave;  // ↳ Liefert den fertigen Klang.
            }  // ↳ Ende des Zaunkönigs.
            case "kingfisher":{  // ↳ Eisvogel: ein hoher, scharfer Pfiff im Flug dicht über dem Wasser.
                var reel=new Reel(1.05f,false);  // ↳ Drei Pfiffe in gut einer Sekunde.
                for(int n=0;n<3;n++)reel.Tone(.03f+n*.27f,.12f,7300-150*n,6500-150*n,1-.1f*n,.004f,.03f,curve:.8f);  // ↳ Jeder Pfiff fällt von gut 7 auf 6,5 kHz, die späteren etwas tiefer und leiser. Ohne Oberton, der läge über der halben Abtastrate.
                return reel.Wave;  // ↳ Liefert den fertigen Klang.
            }  // ↳ Ende des Eisvogels.
            case "duck":{  // ↳ Stockente: das Weibchen ruft eine abfallende Reihe auf dem Auensee.
                var reel=new Reel(1.65f,false);  // ↳ Fünf Rufe in gut eineinhalb Sekunden.
                float[] length=[.3f,.22f,.19f,.17f,.15f],level=[1,.82f,.7f,.6f,.5f],pitch=[420,400,385,370,360];  // ↳ Der erste Ruf ist der längste, lauteste und höchste.
                for(int n=0;n<5;n++)  // ↳ Quaak, quak, quak, quak, quak.
                    reel.Throat(ref dice,.03f+n*.3f,length[n],pitch[n]*.95f,pitch[n],pitch[n]*.88f,[(1050,3.5f,1),(2200,4,.7f),(3300,5,.35f)],  // ↳ Näselnd um 1 und 2,2 kHz.
                        rough:4,breath:.15f,gain:level[n],attack:.012f,release:.05f);  // ↳ Wenig heiser, kurzer Einsatz.
                return reel.Wave;  // ↳ Liefert den fertigen Klang.
            }  // ↳ Ende der Stockente.
            case "buzzard":{  // ↳ Mäusebussard: das miauende „hiääh“ hoch über offenem Land.
                var reel=new Reel(1.55f,false);  // ↳ Ein langer Ruf.
                reel.Tone(.04f,1.25f,2450,1650,1,.09f,.4f,second:.22f,third:.08f,curve:1.6f,vibrato:.006f,bend:350);  // ↳ Steigt kurz an und fällt lang von 2,6 auf 1,65 kHz.
                reel.Burst(ref dice,.06f,1.1f,2100,1.5f,.15f,.6f);  // ↳ Ein leiser Hauch macht den Ruf rau.
                return reel.Wave;  // ↳ Liefert den fertigen Klang.
            }  // ↳ Ende des Bussards.
            case "raven":{  // ↳ Kolkrabe: ein tiefes, rollendes „korrk“ aus dem fernen Wald.
                var reel=new Reel(1.2f,false);  // ↳ Zwei Rufe in gut einer Sekunde.
                for(int n=0;n<2;n++)  // ↳ Der Rabe ruft zweimal.
                    reel.Throat(ref dice,.04f+n*.6f,.34f,330,360,280,[(820,4,1),(1500,5,.7f),(2500,6,.3f)],  // ↳ Tiefer und voller als die Krähe.
                        rough:9,breath:.25f,gain:n==0?1:.9f,attack:.015f,release:.07f,pulse:38,depth:.55f);  // ↳ Das Rollen kommt aus dem schnellen Pulsieren.
                return reel.Wave;  // ↳ Liefert den fertigen Klang.
            }  // ↳ Ende des Raben.
            case "deer":{  // ↳ Reh: ein heiseres Schrecken in der Dämmerung, dreimal hintereinander.
                var reel=new Reel(3.05f,false);  // ↳ Drei Rufe in drei Sekunden.
                for(int n=0;n<3;n++)  // ↳ Das Reh schreckt meist mehrmals.
                    reel.Throat(ref dice,.05f+n*1.25f,.42f,260,280,180,[(700,2.5f,1),(1400,3,.6f),(2600,3,.25f)],  // ↳ Tief und hohl um 700 und 1400 Hz.
                        rough:10,breath:1.1f,gain:1-.15f*n,attack:.01f,release:.18f);  // ↳ Viel Atem, plötzlicher Einsatz, der Ruf verhaucht.
                return reel.Wave;  // ↳ Liefert den fertigen Klang.
            }  // ↳ Ende des Rehs.
            case "fox":{  // ↳ Fuchs: kurzes, heiseres Bellen in Winternächten.
                var reel=new Reel(1.7f,false);  // ↳ Vier Laute in gut eineinhalb Sekunden.
                for(int n=0;n<4;n++)  // ↳ Wau, wau, wau, wau.
                    reel.Throat(ref dice,.03f+n*.38f,.18f,520,700,450,[(1100,3,1),(2100,3.5f,.8f),(3200,4,.4f)],  // ↳ Heller als das Reh.
                        rough:7,breath:.5f,gain:1-.08f*n,attack:.008f,release:.06f);  // ↳ Kurz und kläffend.
                return reel.Wave;  // ↳ Liefert den fertigen Klang.
            }  // ↳ Ende des Fuchses.
            case "stag":{  // ↳ Rothirsch: das tiefe Röhren in der Brunft im frühen Herbst.
                var reel=new Reel(4.1f,false);  // ↳ Ein langes Röhren und zwei kurze Nachrufe.
                (float Hz,float Q,float Gain)[] throat=[(330,3,1),(780,3.5f,.7f),(1350,4,.4f),(2300,4,.15f)];  // ↳ Die tief sitzenden Resonanzen des Hirschs.
                reel.Throat(ref dice,.05f,2.2f,95,140,80,throat,rough:12,breath:.6f,gain:1,attack:.25f,release:.6f);  // ↳ Gut zwei Sekunden, steigt auf 140 Hz und sinkt auf 80 Hz.
                reel.Throat(ref dice,2.7f,.55f,110,125,90,throat,rough:12,breath:.6f,gain:.7f,attack:.06f,release:.2f);  // ↳ Erster kurzer Nachruf.
                reel.Throat(ref dice,3.45f,.5f,105,118,85,throat,rough:12,breath:.6f,gain:.55f,attack:.06f,release:.2f);  // ↳ Zweiter, leiserer Nachruf.
                return reel.Wave;  // ↳ Liefert den fertigen Klang.
            }  // ↳ Ende des Hirschs.
            case "thunder" or "rumble":{  // ↳ Ergänzt die Deklaration von Fallunterscheidung für key
                // Thunder is a chain of overlapping low rolls. The near one starts with a crack.
                bool near=key=="thunder";  // ↳ Initialisiert near mit key=="thunder"
                float seconds=near?6.8f:5.4f;  // ↳ Initialisiert seconds mit je nach near entweder 6.8f oder 5.4f
                var reel=new Reel(seconds,false);  // ↳ Initialisiert reel mit ein neues Objekt vom Typ Reel
                var shared=new Rand(Seed(key));  // ↳ Initialisiert shared mit ein neues Objekt vom Typ Rand
                int rolls=near?9:6;  // ↳ Initialisiert rolls mit je nach near entweder 9 oder 6
                for(int roll=0;roll<rolls;roll++){  // ↳ Wiederholt den Schritt, solange roll<rolls
                    float at=roll==0?.03f:.12f+shared.Unit()*(near?2.9f:2.2f);  // ↳ Initialisiert at mit je nach roll==0 entweder .03f oder .12f+shared.Unit(…
                    float cut=(near?95:70)+shared.Unit()*(near?240:130),ring=.45f+shared.Unit()*.95f,gain=(1-.55f*at/3)*(.5f+.5f*shared.Unit());  // ↳ Legt cut, ring, gain vom Typ float an
                    var low=Filter.Low(cut);  // ↳ Initialisiert low mit Filter.Low(cut)
                    int first=(int)(at*Rate),frames=(int)(Min(seconds-at,ring*5)*Rate);  // ↳ Legt first, frames vom Typ int an
                    float rise=.03f+shared.Unit()*.06f,sway=shared.Unit()*Tau;  // ↳ Legt rise, sway vom Typ float an
                    for(int i=0;i<frames;i++){  // ↳ Wiederholt den Schritt, solange i<frames
                        float t=i/(float)Rate;  // ↳ Initialisiert t mit i/(float)Rate
                        reel.Add(first+i,gain*low.Run(dice.Bipolar())*Min(1,t/rise)*Exp(-t/ring)*(1+.3f*Sin(Tau*2.3f*t+sway)));  // ↳ Ergänzt first+i in reel
                    }  // ↳ Ende von Zählschleife
                }  // ↳ Ende von Zählschleife
                if(near)reel.Burst(ref dice,.02f,.5f,620,.5f,.5f,.085f);  // ↳ Ruft reel.Burst auf, falls near
                for(int i=0;i<reel.Wave.Length;i++)reel.Wave[i]*=Min(1,(reel.Wave.Length-i)/(Rate*1.2f));  // ↳ Wiederholt den Schritt, solange i<reel.Wave.Length
                return reel.Wave;  // ↳ Liefert reel.Wave
            }  // ↳ Ende von Fallunterscheidung für key
            case "coin":{  // ↳ Behandelt den Wert "coin"
                var reel=new Reel(.62f,false);  // ↳ Initialisiert reel mit ein neues Objekt vom Typ Reel
                reel.Ping(.004f,2960,.045f,.55f);reel.Ping(.004f,4480,.03f,.3f);  // ↳ Ruft reel.Ping auf
                reel.Ping(.09f,3520,.085f,1);reel.Ping(.09f,5320,.05f,.45f);reel.Ping(.09f,7050,.02f,.16f);  // ↳ Ruft reel.Ping auf
                reel.Burst(ref dice,.002f,.006f,6000,1,.25f,.002f);reel.Burst(ref dice,.088f,.006f,6400,1,.3f,.002f);  // ↳ Ruft reel.Burst auf
                return reel.Wave;  // ↳ Liefert reel.Wave
            }  // ↳ Ende von Fallunterscheidung für key
            case "notice":{  // ↳ Behandelt den Wert "notice"
                var reel=new Reel(.95f,false);  // ↳ Initialisiert reel mit ein neues Objekt vom Typ Reel
                reel.Ping(.005f,880,.17f,.8f);reel.Ping(.005f,880*2.76f,.045f,.16f);  // ↳ Ruft reel.Ping auf
                reel.Ping(.125f,1318.5f,.21f,1);reel.Ping(.125f,1318.5f*2.76f,.05f,.18f);  // ↳ Ruft reel.Ping auf
                return reel.Wave;  // ↳ Liefert reel.Wave
            }  // ↳ Ende von Fallunterscheidung für key
            case "warn":{  // ↳ Behandelt den Wert "warn"
                var reel=new Reel(.85f,false);  // ↳ Initialisiert reel mit ein neues Objekt vom Typ Reel
                reel.Ping(.005f,659.3f,.13f,1);reel.Ping(.005f,1318.5f,.06f,.2f);  // ↳ Ruft reel.Ping auf
                reel.Ping(.18f,523.3f,.17f,1);reel.Ping(.18f,1046.5f,.07f,.2f);  // ↳ Ruft reel.Ping auf
                reel.Burst(ref dice,.003f,.02f,900,1,.3f,.006f);reel.Burst(ref dice,.178f,.02f,800,1,.3f,.006f);  // ↳ Ruft reel.Burst auf
                return reel.Wave;  // ↳ Liefert reel.Wave
            }  // ↳ Ende von Fallunterscheidung für key
            case "deny":{  // ↳ Behandelt den Wert "deny"
                var reel=new Reel(.3f,false);  // ↳ Initialisiert reel mit ein neues Objekt vom Typ Reel
                reel.Tone(.003f,.075f,196,128,1,.004f,.05f,.2f);  // ↳ Ruft reel.Tone auf
                reel.Tone(.1f,.085f,164,108,.8f,.004f,.06f,.2f);  // ↳ Ruft reel.Tone auf
                reel.Burst(ref dice,.002f,.012f,700,1,.2f,.004f);  // ↳ Ruft reel.Burst auf
                return reel.Wave;  // ↳ Liefert reel.Wave
            }  // ↳ Ende von Fallunterscheidung für key
            case "done":{  // ↳ Behandelt den Wert "done"
                var reel=new Reel(1.7f,false);  // ↳ Initialisiert reel mit ein neues Objekt vom Typ Reel
                float[] pitch=[1046.5f,1318.5f,1568,2093];  // ↳ Initialisiert pitch mit [1046.5f,1318.5f,1568,2093]
                for(int n=0;n<pitch.Length;n++){  // ↳ Wiederholt den Schritt, solange n<pitch.Length
                    float at=.005f+n*.095f,ring=n==pitch.Length-1?.33f:.2f;  // ↳ Legt at, ring vom Typ float an
                    reel.Ping(at,pitch[n],ring,n==pitch.Length-1?1:.8f);  // ↳ Ruft reel.Ping auf
                    reel.Ping(at,pitch[n]*2.76f,ring*.25f,.14f);  // ↳ Ruft reel.Ping auf
                }  // ↳ Ende von Zählschleife
                return reel.Wave;  // ↳ Liefert reel.Wave
            }  // ↳ Ende von Fallunterscheidung für key
            case "scythe":{  // ↳ Behandelt den Wert "scythe"
                // One sweep of the blade through tall grass.
                var reel=new Reel(.52f,false);  // ↳ Initialisiert reel mit ein neues Objekt vom Typ Reel
                var dull=Filter.Band(1700,1);var keen=Filter.Band(3900,1.2f);  // ↳ Initialisiert dull mit Filter.Band(1700,1)
                for(int i=0;i<reel.Wave.Length;i++){  // ↳ Wiederholt den Schritt, solange i<reel.Wave.Length
                    float u=i/(float)reel.Wave.Length,white=dice.Bipolar();  // ↳ Legt u, white vom Typ float an
                    float edge=Sin(PI*Min(1,u*1.15f));  // ↳ Initialisiert edge mit Sin(PI*Min(1,u*1.15f))
                    reel.Wave[i]=Pow(Sin(PI*u),1.5f)*(dull.Run(white)*(1-edge)+keen.Run(white)*edge);  // ↳ Setzt reel.Wave[i] auf Pow(Sin(PI*u),1.5f)*(dull.Run(white)*…
                }  // ↳ Ende von Zählschleife
                return reel.Wave;  // ↳ Liefert reel.Wave
            }  // ↳ Ende von Fallunterscheidung für key
            case "snip":{  // ↳ Behandelt den Wert "snip"
                var reel=new Reel(.2f,false);  // ↳ Initialisiert reel mit ein neues Objekt vom Typ Reel
                reel.Burst(ref dice,.002f,.006f,5200,1,.6f,.002f);reel.Ping(.002f,3100,.011f,.7f);  // ↳ Ruft reel.Burst auf
                reel.Burst(ref dice,.047f,.009f,4300,1,.8f,.003f);reel.Ping(.047f,2480,.018f,1);  // ↳ Ruft reel.Burst auf
                return reel.Wave;  // ↳ Liefert reel.Wave
            }  // ↳ Ende von Fallunterscheidung für key
            case "clink":{  // ↳ Behandelt den Wert "clink"
                var reel=new Reel(.45f,false);  // ↳ Initialisiert reel mit ein neues Objekt vom Typ Reel
                reel.Ping(.003f,2350,.07f,1);reel.Ping(.003f,3720,.04f,.4f);  // ↳ Ruft reel.Ping auf
                reel.Ping(.125f,2610,.045f,.5f);reel.Ping(.125f,4210,.025f,.2f);  // ↳ Ruft reel.Ping auf
                return reel.Wave;  // ↳ Liefert reel.Wave
            }  // ↳ Ende von Fallunterscheidung für key
            case "snow":{  // ↳ Behandelt den Wert "snow"
                // A step in snow: the crust gives way in two or three small breaks.
                var reel=new Reel(.27f,false);  // ↳ Initialisiert reel mit ein neues Objekt vom Typ Reel
                foreach(float at in new[]{.002f,.05f,.108f}){  // ↳ Verarbeitet jedes at aus new[]{.002f,.05f,.108f}
                    reel.Burst(ref dice,at,.09f,1150,.6f,at<.01f?1:.7f,.028f);  // ↳ Ruft reel.Burst auf
                    reel.Burst(ref dice,at,.06f,330,.7f,.6f,.03f);  // ↳ Ruft reel.Burst auf
                }  // ↳ Ende von Schleife über new[]{.002f,.05f,.108f}
                for(int n=0;n<22;n++)reel.Burst(ref dice,dice.Unit()*.19f,.004f,2500+dice.Unit()*1500,2,.4f,.0012f);  // ↳ Wiederholt den Schritt, solange n<22
                return reel.Wave;  // ↳ Liefert reel.Wave
            }  // ↳ Ende von Fallunterscheidung für key
            case "puddle":{  // ↳ Behandelt den Wert "puddle"
                var reel=new Reel(.32f,false);  // ↳ Initialisiert reel mit ein neues Objekt vom Typ Reel
                reel.Burst(ref dice,.002f,.2f,1500,.7f,1,.05f);  // ↳ Ruft reel.Burst auf
                reel.Tone(.002f,.09f,128,84,.5f,.004f,.06f);  // ↳ Ruft reel.Tone auf
                reel.Tone(.045f,.04f,520,930,.22f,.003f,.03f,curve:.7f);  // ↳ Ruft reel.Tone auf
                reel.Tone(.11f,.04f,610,1090,.16f,.003f,.03f,curve:.7f);  // ↳ Ruft reel.Tone auf
                return reel.Wave;  // ↳ Liefert reel.Wave
            }  // ↳ Ende von Fallunterscheidung für key
            case "compost":{  // ↳ Düngen: eine Hand voll feuchter Kompost wird geschöpft und auf das Beet gestreut.
                // The scoop scrapes through the bucket, the heap lands with a dull thud and crumbs patter onto the soil.
                var reel=new Reel(.82f,false);  // ↳ Gut acht Zehntelsekunden, so lang wie ein Wurf aus der Hand.
                var scrape=Filter.Band(950,.8f);  // ↳ Das Schaben der Schaufel liegt im mittleren Band um 950 Hz.
                int scoop=(int)(.2f*Rate);  // ↳ Das Schöpfen dauert eine Fünftelsekunde.
                for(int i=0;i<scoop;i++){  // ↳ Schöpft Abtastwert für Abtastwert.
                    float u=i/(float)scoop;  // ↳ Anteil des Schöpfens von 0 bis 1.
                    reel.Add(i,1.4f*Sin(PI*u)*scrape.Run(dice.Bipolar())*(.6f+.4f*Sin(Tau*7*u)));  // ↳ Schwillt im Bogen an und ab, die Körnung lässt es siebenmal flattern.
                }  // ↳ Ende des Schöpfens.
                reel.Tone(.23f,.11f,130,72,.42f,.004f,.08f,.45f);  // ↳ Der Haufen landet dumpf, der Schlag sinkt von 130 auf 72 Hz.
                reel.Burst(ref dice,.228f,.08f,320,.7f,1.4f,.03f);  // ↳ Dazu ein weiches Rauschen von Erde.
                for(int n=0;n<34;n++){  // ↳ 34 Krümel rieseln hinterher.
                    float at=.25f+.42f*Pow(dice.Unit(),1.6f);  // ↳ Die meisten fallen gleich nach dem Aufprall, einzelne bis zu 0,42 s später.
                    reel.Burst(ref dice,at,.006f,1700+dice.Unit()*1900,1.6f,1.3f+1.6f*dice.Unit(),.0026f);  // ↳ Jeder Krümel ist ein kurzer, heller Tupfer zwischen 1,7 und 3,6 kHz.
                }  // ↳ Ende der Krümel.
                reel.Tone(.5f,.07f,160,96,.22f,.004f,.05f,.4f);  // ↳ Ein kleiner Rest fällt aus der Hand nach.
                reel.Burst(ref dice,.5f,.05f,340,.7f,1,.02f);  // ↳ Mit eigenem, leiserem Erdrauschen.
                return reel.Wave;  // ↳ Liefert den fertigen Klang.
            }  // ↳ Ende des Düngens.
            case "weed":{  // ↳ Jäten: ein Beikraut wird mit der Hand samt Wurzel gezogen.
                // The leaves rustle in the grip, the roots tear with a fibrous crackle and let go with a soft pop,
                // soil crumbs fall and the plant is shaken out twice.
                var reel=new Reel(.96f,false);  // ↳ Knapp eine Sekunde für Griff, Zug, Lösen und Ausschütteln.
                var leaf=Filter.Band(3100,.9f);var strain=Filter.Band(420,1.4f);  // ↳ Blätter rascheln hell um 3,1 kHz, die gespannte Erde knarzt um 420 Hz.
                void Rustle(float start,float length,float gain){  // ↳ Ein Rascheln der Blätter in der Hand.
                    int first=(int)(start*Rate),count=(int)(length*Rate);  // ↳ Beginn und Länge in Abtastwerten.
                    for(int i=0;i<count;i++)reel.Add(first+i,gain*Sin(PI*i/count)*leaf.Run(dice.Bipolar()));  // ↳ Schwillt im Bogen an und ab.
                }  // ↳ Ende des Raschelns.
                Rustle(.002f,.13f,.8f);  // ↳ Die Hand greift das Kraut.
                float at=.12f;  // ↳ Ab hier wird gezogen.
                while(at<.42f){  // ↳ Die Wurzel reißt knapp drei Zehntelsekunden lang.
                    float u=(at-.12f)/.3f;  // ↳ Fortschritt des Ziehens von 0 bis 1.
                    reel.Burst(ref dice,at,.007f,900+dice.Unit()*1900,1.2f,2.2f+3.4f*u,.003f);  // ↳ Jede Faser knackt kurz zwischen 0,9 und 2,8 kHz, gegen Ende lauter.
                    at+=.026f-.016f*u+.008f*dice.Unit();  // ↳ Die Fasern reißen immer dichter hintereinander.
                }  // ↳ Ende des Reißens.
                int pull=(int)(.12f*Rate),frames=(int)(.31f*Rate);  // ↳ Die Spannung der Erde begleitet den Zug.
                for(int i=0;i<frames;i++){float u=i/(float)frames;reel.Add(pull+i,2.6f*u*u*strain.Run(dice.Bipolar()));}  // ↳ Ein tiefes Knarzen, das bis zum Lösen anwächst.
                reel.Burst(ref dice,.43f,.05f,700,.8f,2.4f,.012f);  // ↳ Die Wurzel gibt mit einem weichen Plopp nach.
                reel.Tone(.43f,.08f,150,92,.42f,.003f,.06f,.3f);  // ↳ Dazu der dumpfe Ruck des Erdballens.
                for(int n=0;n<26;n++){  // ↳ 26 Erdkrümel fallen von der Wurzel.
                    float fall=.47f+.3f*Pow(dice.Unit(),1.4f);  // ↳ Die meisten gleich nach dem Lösen, einzelne bis 0,77 s.
                    reel.Burst(ref dice,fall,.005f,1500+dice.Unit()*2000,1.6f,1.3f+1.4f*dice.Unit(),.0022f);  // ↳ Jeder Krümel ein kurzer, heller Tupfer.
                }  // ↳ Ende der Krümel.
                Rustle(.74f,.07f,.55f);Rustle(.84f,.07f,.45f);  // ↳ Zweimal kurz ausgeschüttelt.
                return reel.Wave;  // ↳ Liefert den fertigen Klang.
            }  // ↳ Ende des Jätens.
            case "mount":{  // ↳ Montieren: ein Bauteil wird angesetzt und festgeschraubt.
                // The part is set in place with a knock, a ratchet tightens the bolt in two strokes and the joint
                // settles with a short creak before the tool is lifted off.
                var reel=new Reel(1.08f,false);  // ↳ Gut eine Sekunde für Ansetzen, zwei Züge und Festziehen.
                reel.Ping(.004f,205,.045f,.8f);reel.Ping(.004f,540,.02f,.35f);  // ↳ Das Teil sitzt mit einem hohlen Klopfen von 205 und 540 Hz.
                reel.Burst(ref dice,.003f,.03f,1100,.8f,1.2f,.008f);  // ↳ Dazu der kurze Anschlag des Materials.
                foreach(float stroke in new[]{.2f,.5f})  // ↳ Zwei Züge mit der Ratsche.
                    for(int n=0;n<6;n++){  // ↳ Sechs Rastungen je Zug.
                        float at=stroke+n*.031f,pitch=1+.04f*dice.Bipolar();  // ↳ Gut 30 Rastungen je Sekunde, jede minimal anders gestimmt.
                        reel.Burst(ref dice,at,.004f,3600*pitch,2.2f,3.2f,.0012f);  // ↳ Das Klicken der Sperrklinke.
                        reel.Ping(at,2350*pitch,.006f,.6f);reel.Ping(at,4100*pitch,.003f,.25f);  // ↳ Metallischer Nachklang der Rastung.
                    }  // ↳ Ende des Zugs.
                reel.Tone(.8f,.12f,190,168,.32f,.01f,.05f,.5f,.3f,tremolo:55,depth:.8f);  // ↳ Die Verbindung zieht sich mit einem kurzen Knarren fest.
                reel.Ping(.93f,2900,.025f,.4f);  // ↳ Das Werkzeug löst sich mit einem hellen Ton.
                return reel.Wave;  // ↳ Liefert den fertigen Klang.
            }  // ↳ Ende des Montierens.
            case "unbolt":{  // ↳ Demontieren: ein Bauteil wird gelöst und abgenommen.
                // The bolt breaks loose with a crack, the ratchet runs back faster and lighter, the part scrapes free
                // and is set aside with a light knock.
                var reel=new Reel(.98f,false);  // ↳ Knapp eine Sekunde für Lösen, Abschrauben, Abheben und Ablegen.
                reel.Burst(ref dice,.003f,.04f,1600,.7f,1.9f,.009f);reel.Ping(.003f,150,.03f,.5f);  // ↳ Die Schraube bricht mit einem Knacken los.
                for(int n=0;n<9;n++){  // ↳ Neun Rastungen, schneller als beim Festziehen.
                    float at=.1f+n*.024f,pitch=1.08f+.04f*dice.Bipolar();  // ↳ Gut 40 Rastungen je Sekunde und etwas heller.
                    reel.Burst(ref dice,at,.004f,3900*pitch,2.2f,3.6f-.2f*n,.0012f);  // ↳ Das Klicken wird leiser, je lockerer die Schraube sitzt.
                    reel.Ping(at,2500*pitch,.005f,.6f-.035f*n);  // ↳ Metallischer Nachklang der Rastung.
                }  // ↳ Ende des Abschraubens.
                var scrape=Filter.Band(1150,1.1f);  // ↳ Das Teil schabt beim Abheben um 1,15 kHz.
                int lift=(int)(.42f*Rate),frames=(int)(.24f*Rate);  // ↳ Abheben von 0,42 s an, eine Viertelsekunde lang.
                for(int i=0;i<frames;i++){  // ↳ Schabt Abtastwert für Abtastwert.
                    float u=i/(float)frames;  // ↳ Anteil des Abhebens von 0 bis 1.
                    reel.Add(lift+i,1.3f*Pow(Sin(PI*u),1.5f)*scrape.Run(dice.Bipolar())*(.75f+.25f*Sin(Tau*5*u)));  // ↳ Schwillt an und ab und rattelt leicht.
                }  // ↳ Ende des Abhebens.
                reel.Ping(.78f,260,.04f,.55f);reel.Burst(ref dice,.778f,.02f,760,.9f,1.2f,.006f);  // ↳ Das Teil wird mit einem leichten Klopfen abgelegt.
                return reel.Wave;  // ↳ Liefert den fertigen Klang.
            }  // ↳ Ende des Demontierens.
            default:throw new ArgumentException($"Unbekannter Klang {key}.",nameof(key));  // ↳ Behandelt alle übrigen Werte
        }  // ↳ Ende von Fallunterscheidung für key
    }  // ↳ Ende von Channel
}  // ↳ Ende von Foley
