using Godot;

namespace Tal;

// Sound is a local presentation of the current order. It never advances the farm's RNG or clock.
public partial class FarmAudio : Node
{
    const int Rate = 22050;
    readonly Random variation = new(34671);
    readonly Dictionary<string,AudioStreamWav> bank = new();
    AudioStreamPlayer wind=null!, rain=null!, birds=null!, steps=null!, tools=null!, buttons=null!, poultry=null!;
    readonly List<AudioStreamPlayer3D> neighbours=[];
    readonly int[] stride=new int[6];
    readonly float[] wait=new float[6];
    internal int HeardSteps { get; private set; }
    Valley? last;
    bool audible;
    float breeze, shower, stepDelay, nextCluck;
    int foot;
    double phase;
    string action="";

    public void Build()
    {
        if (bank.Count!=0) return;
        AudioStreamPlayer Voice(string name)
        {
            var player=new AudioStreamPlayer { Name=name };
            AddChild(player);
            return player;
        }
        wind=Voice("Wind"); rain=Voice("Rain"); birds=Voice("Birds");
        steps=Voice("Steps"); tools=Voice("Work"); buttons=Voice("UI");
        poultry=Voice("Hofgeflügel");
        // Prepare the small PCM bank once. Broad stereo beds, short centred work sounds.
        Make("wind",12.7f,true); Make("rain",8.6f,true);
        Make("wake",1.27f);Make("lark",1.14f); Make("finch",.82f);
        Make("pour",1.08f); Make("pail",.69f);
        Make("earth",.29f); Make("leaves",.30f); Make("basket",.24f);
        Make("grass",.18f); Make("gravel",.15f); Make("tap",.07f);
        Make("cluck",.73f);Make("glass",.42f);Make("stir",.36f);Make("grain",.51f);
        Make("paving",.19f);Make("splash",.69f);
        for(int i=2;i<=5;i++){
            var channel=new AudioStreamPlayer3D{Name="Dorfweg"+i,MaxDistance=32,UnitSize=7,VolumeDb=-23,MaxDb=-19};
            neighbours.Add(channel);AddChild(channel);
        }
        wind.Stream=bank["wind"];
        rain.Stream=bank["rain"];
        BuildScape();
    }

    // Stop loops before the window and mixer disappear. The mixer retains
    // references to active playbacks until it processes the next buffer.
    public void Shutdown()
    {
        if(bank.Count==0)return;
        audible=false;
        ShutdownScape();
        foreach(var voice in new[]{wind,rain,birds,steps,tools,buttons,poultry})
        {
            voice.Stop();
            voice.Stream=null;
        }
        foreach(var step in neighbours){step.Stop();step.Stream=null;step.QueueFree();}
        neighbours.Clear();
        bank.Clear();
        last=null;
    }

    void Sound(AudioStreamPlayer voice,string key,float level,float spread=.07f)
    {
        voice.Stream=bank[key];
        heard[key]=heard.GetValueOrDefault(key)+1;
        voice.PitchScale=1+spread*(float)(variation.NextDouble()*2-1);
        voice.VolumeDb=Mathf.LinearToDb(level);
        voice.Play();
    }

    public void Delivery(){if(audible)Sound(tools,"glass",.12f);}
    public void Morning(){
        if(audible)Sound(buttons,"wake",.105f,0);
        // The day's first piece follows the morning chime.
        pause=Math.Min(pause,5);
    }
    public void Click()
    {
        if(audible) Sound(buttons,"tap",.11f,.045f);
    }

    static void Atmosphere(AudioStreamPlayer voice,ref float level,float target,float dt)
    {
        level=Mathf.MoveToward(level,target,dt*.070f);
        if(level<=0){if(voice.Playing)voice.Stop();return;}
        voice.VolumeDb=Mathf.LinearToDb(level);
        if(!voice.Playing)voice.Play();
    }

    void StreetSounds(Valley v,float dt,bool frozen){
        for(int id=2;id<=5;id++){
            var emitter=neighbours[id-2];
            var who=v.S.People[id];
            int now=(int)Math.Floor(who.Metres/.64);
            wait[id]-=dt;
            if(frozen||v.Indoors(who)){
                if(emitter.Playing)emitter.Stop();
            }else if(now!=stride[id]&&wait[id]<=0){
                emitter.Position=new Vector3((float)who.X,(float)v.Elevation(who.X,who.Z)+.08f,(float)who.Z);
                emitter.Stream=bank[Soundscape.Footing(v,who)];
                emitter.PitchScale=.924f+id*.028f+(now%2)*.037f;
                emitter.Play();HeardSteps++;wait[id]=.158f;
            }
            stride[id]=now;
        }
    }

    public void UpdateSound(Valley v,float dt,bool frozen,bool enabled,Vector3? listener=null)
    {
        if(bank.Count==0)return;
        var a=v.Player;
        UpdateMusic(v,dt,enabled);
        if(!enabled || last!=v)
        {
            if(audible)
            {
                SilenceScape();
                foreach(var step in neighbours)step.Stop();
                wind.Stop();rain.Stop();steps.Stop();tools.Stop();birds.Stop();buttons.Stop();poultry.Stop();
            }
            audible=false;
            last=v;
            if(!enabled)return;
        }
        if(!audible)
        {
            audible=true; breeze=shower=stepDelay=0;
            nextCall=3+(float)variation.NextDouble()*5;purseKnown=false;scape=null;
            nextCluck=1.6f;
            for(int id=2;id<=5;id++){stride[id]=(int)Math.Floor(v.S.People[id].Metres/.64);wait[id]=0;}
            foot=(int)Math.Floor(a.Metres/.64);
            phase=a.Work;action=a.Action;
        }
        dt=Math.Clamp(dt,0,.25f);
        bool wet=v.F.Weather=="rain";
        bool day=v.F.Minutes is >= 365 and < 1160;
        var ear=listener??new Vector3((float)a.X,0,(float)a.Z);
        bool inHall=v.Hall.Indoors(new(Mathf.FloorToInt(ear.X),Mathf.FloorToInt(ear.Z)));
        // Wind, rain and everything that lives in the valley follow the simulation's own account.
        var scene=Listen(v,ear,dt);
        Atmosphere(wind,ref breeze,frozen?0:WindLevel(scene,inHall,day,wet),dt);
        Atmosphere(rain,ref shower,!frozen&&wet?RainLevel(scene,inHall):0,dt);
        StreetSounds(v,dt,frozen);
        UpdateScape(v,scene,dt,ear,frozen);
        if(frozen)
        {
            if(steps.Playing)steps.Stop();
            if(tools.Playing)tools.Stop();
            if(birds.Playing)birds.Stop();
            if(poultry.Playing)poultry.Stop();
            return;
        }
        // A camera focused elsewhere should not hear the farm at full volume.
        float distance=18;
        if(day)foreach(var group in v.S.Flocks){
            if(group.Birds.Count==0||v.By(group.Id) is not {Kind:"coop"} pen)continue;
            float dx=(float)pen.X-ear.X,dz=(float)pen.Z-ear.Z;
            distance=Math.Min(distance,MathF.Sqrt(dx*dx+dz*dz));
        }
        if(distance<18){
            float gain=(wet?.075f:.107f)*MathF.Pow(1-distance/18,1.35f);
            if((nextCluck-=dt)<=0){
                Sound(poultry,"cluck",gain,.16f);
                nextCluck=6.5f+(float)variation.NextDouble()*11;
            }
            if(poultry.Playing)poultry.VolumeDb=Mathf.LinearToDb(gain);
        }else if(poultry.Playing)poultry.Stop();
        // Each contact is half the animated stride. Don't burst several steps after a long frame.
        int now=(int)Math.Floor(a.Metres/.64);
        stepDelay-=dt;
        if(now!=foot && stepDelay<=0)
        {
            string ground=Soundscape.Footing(v,a);
            Sound(steps,ground,ground=="snow"?.045f:ground=="puddle"?.055f:.062f,.13f);
            stepDelay=.14f;
        }
        foot=now;
        string tool=a.Action;
        if(tool!=action || a.Work<phase)
        {
            if(action is "draw_well" or "purify" or "draw_tank" or "water_sample" or "empty_can" or "water" or "roots" or "fill" or "store" or "hen_water" or "hen_feed" or "cook" && tools.Playing) tools.Stop();
            action=tool;phase=0;
        }
        double duration=a.Jobs.FirstOrDefault() is {} job?Valley.Length(job):Valley.Duration(tool);
        bool Hit(double p)=>phase<duration*p && a.Work>=duration*p;
        switch(tool)
        {
            case "fish_catch" when Hit(.17)||Hit(.82):
            case "fish_stock" or "fish_give" when Hit(.33):
                float level=Mathf.Clamp(1-ear.DistanceTo(WorldView.Locate(a))/25,0,1);
                if(level>0)Sound(tools,"splash",.146f*level,.1f);
                break;
            case "fish_clean" or "fish_filter" when Hit(.32)||Hit(.68):Sound(tools,"leaves",.08f);break;
            case "fish_feed" when Hit(.21):Sound(tools,"grain",.07f);break;
            case "take_pack" or "give_back" when Hit(.44):Sound(tools,"grain",.08f);break;
            case "mount" or "unbolt" when Hit(.28)||Hit(.68):Sound(tools,"paving",.14f);break;
            case "earth":
                double cycle=Valley.Duration("hoe");
                if(Math.Floor(a.Work/cycle-.24)>Math.Floor(phase/cycle-.24)||
                    Math.Floor(a.Work/cycle-.74)>Math.Floor(phase/cycle-.74))Sound(tools,"earth",.17f,.12f);
                break;
            case "hoe" when Hit(.24)||Hit(.74): Sound(tools,"earth",.17f,.12f);break;
            case "water" or "roots" or "hen_water" or "empty_can" when Hit(.13)&&v.S.Water.Can>0: Sound(tools,"pour",.134f);break;
            case "water_sample" when Hit(.27): Sound(tools,"pail",.047f);break;
            case "fill" or "store" or "draw_well" or "purify" or "draw_tank" when Hit(.12): Sound(tools,"pail",.125f);break;
            case "sow" when Hit(.36)||Hit(.86):
            case "feed" or "harvest" or "save_seed" or "cross" or "weed" when Hit(.37):
                Sound(tools,"leaves",tool=="sow"?.083f:.124f,.13f);break;
            case "hen_feed" or "sift" when Hit(.19): Sound(tools,"grain",.081f);break;
            case "hen_give" or "hen_hen" or "hen_rooster" or "hen_care" when Hit(.33):
                Sound(tools,"leaves",.059f);break;
            case "hen_collect" or "hen_breed" when Hit(.67): Sound(tools,"basket",.07f);break;
            case "cook" or "blend" when Hit(.2)||Hit(.64): Sound(tools,"stir",.092f,.1f);break;
            case "jar" when Hit(.39): Sound(tools,"glass",.071f);break;
            case "switch_site" when Hit(.58):Sound(tools,"tap",.14f);break;
            case "collect_goods" or "receive_goods" or "packrun" or "unload" or "recall" when Hit(.42):
                float handling=Mathf.Clamp(1-ear.DistanceTo(WorldView.Locate(a))/25,0,1);
                if(handling>0)Sound(tools,"basket",.088f*handling);break;
            case "mow" when Hit(.2)||Hit(.58):Sound(tools,"scythe",.11f,.1f);break;
            case "prune" when Hit(.22)||Hit(.5)||Hit(.78):Sound(tools,"snip",.1f,.09f);break;
            case "nurse" when Hit(.3)||Hit(.7):Sound(tools,"leaves",.07f,.13f);break;
            case "pick" when Hit(.25)||Hit(.6):Sound(tools,"leaves",.08f,.13f);break;
            case "pick" when Hit(.88):Sound(tools,"basket",.07f);break;
            case "plant" when Hit(.2)||Hit(.5):Sound(tools,"earth",.15f,.12f);break;
            case "plant" when Hit(.82):Sound(tools,"leaves",.07f);break;
            case "load" or "deliver" or "return" when Hit(.42):Sound(tools,"basket",.085f);break;
            case "meal" or "snack" or "drink" when Hit(.35):Sound(tools,"clink",.08f,.05f);break;
            case "sell" or "handout" when Hit(.48):
                if(Valley.Content.Recipe(a.Jobs[0].K)) Sound(tools,"glass",.07f);
                else Sound(tools,"basket",.103f);
                break;
        }
        phase=a.Work;
    }

    // Every sample is generated locally. A short equal-power overlap blends the two ends of a loop.
    void Make(string key,float seconds,bool loop=false)
    {
        int count=(int)(seconds*Rate), overlap=loop?Rate/2:0;
        bool bird=key is "lark" or "finch";
        int channels=loop||bird?2:1;
        var pcm=new float[count*channels];
        for(int ch=0;ch<channels;ch++)
        {
            var r=new Random(429+bank.Count*79+ch*317);
            float Noise()=>(float)r.NextDouble()*2-1;
            var wave=new float[count+overlap];
            float high=0,mid=0,low=0,rumble=0;
            for(int i=0;i<wave.Length;i++)
            {
                float t=(float)i/Rate;
                float white=Noise();
                high+=(white-high)*.69f;mid+=(white-mid)*.23f;
                low+=(white-low)*.057f;rumble+=(white-rumble)*.012f;
                float air=low-rumble, grit=high-mid;
                wave[i]=key switch
                {
                    "wind" => (air+.095f*grit)*(.68f+.16f*MathF.Sin(1.37f*t+ch*.2f)+.12f*MathF.Sin(2.1f*t)),
                    "rain" => .21f*(high-low)+.16f*air,
                    "splash" => (.83f*air+.31f*mid+.18f*grit)*MathF.Exp(-10*t),
                    "pour" or "pail" => (.20f*(high-low)+.23f*air)*(.67f+.25f*MathF.Sin(t*19)),
                    "leaves" => (grit+.29f*air)*(.60f+.30f*MathF.Sin(48*t))*(1-i/(float)count),
                    "grain" => (.25f*air+grit)*(.6f-.3f*MathF.Cos(37*t))*(1-i/(float)count),
                    "stir" => (.49f*air+.13f*grit)*MathF.Sin(MathF.PI*t/seconds),
                    "paving" => (.51f*air+.23f*(mid-low)+.14f*grit)*MathF.Exp(-36*t),
                    "glass" => .21f*grit*MathF.Exp(-180*t),
                    "tap" => (.20f*grit+.65f*air)*MathF.Exp(-92*t),
                    "basket" or "earth" or "grass" or "gravel" =>
                        (air+.21f*(mid-low)+(key=="gravel"?.24f:.044f)*grit)*MathF.Exp(-18*t),
                    _=>0
                };
            }
            // Damped, rising splash resonances and brief downward sweeps through wood or soil.
            void Pulse(float start,float length,float f0,float f1,float gain)
            {
                int first=(int)(start*Rate), frames=(int)(length*Rate);
                float phi=0;
                for(int i=0;i<frames&&i+first<wave.Length;i++)
                {
                    float u=(float)i/frames;
                    phi+=MathF.Tau*(f0+(f1-f0)*u)/Rate;
                    wave[i+first]+=gain*MathF.Sin(phi)*MathF.Min(1,u*19)*MathF.Exp(-7*u);
                }
            }
            if(key=="splash"){
                for(int n=0;n<27;n++){
                    float a=.04f+r.NextSingle()*.45f;
                    float hz=310+Noise()*140;
                    Pulse(a,.08f,hz,hz*2.6f,.19f*(1-a*1.9f));
                }
            }
            if(key is "rain" or "pour" or "pail")
            {
                int perSecond=key=="rain"?26:key=="pour"?88:42;
                for(int n=0;n<perSecond*seconds;n++)
                {
                    float start=(float)r.NextDouble()*seconds;
                    float hz=(key=="pail"?415:1300)*(1.15f+.60f*Noise());
                    Pulse(start,.035f+.018f*Noise(),hz,hz*1.76f,.19f+.085f*Noise());
                }
            }
            if(bird)
            {
                // Short irregular trills, interleaved silences and changing direction.
                bool lark=key=="lark";
                float gain=(ch==0)==lark?.69f:1;
                void Trill(float at,float length,float from,float to,float loudness)
                {
                    float phi=0;
                    for(int i=0;i<length*Rate;i++)
                    {
                        float t=i/(float)Rate, u=t/length;
                        float hz=from+(to-from)*u+130*MathF.Sin(65*t)+90*MathF.Sin(11*u);
                        phi+=MathF.Tau*hz/Rate;
                        float env=MathF.Sin(MathF.PI*u);
                        wave[(int)(at*Rate)+i]+=gain*loudness*env*env*(MathF.Sin(phi)+.085f*MathF.Sin(2*phi));
                    }
                }
                if(lark){Trill(.04f,.22f,1740,2460,.76f);Trill(.30f,.14f,2460,1810,.83f);
                    Trill(.62f,.22f,2060,2740,.65f);Trill(.90f,.15f,1890,1660,.32f);}
                else{Trill(.05f,.17f,2650,1840,.74f);Trill(.27f,.10f,2880,1920,.87f);Trill(.45f,.13f,2700,2100,.56f);}
            }
            if(key is "grass" or "earth" or "gravel")
                Pulse(.001f,.14f,key=="earth"?164:116,49,key=="earth"?.48f:.28f);
            if(key=="cluck"){
                // Brief, uneven throat pulses with a descending voiced portion.
                void Call(float start,float length,float pitch,float gain){
                    float phi=0;
                    for(int i=0;i<length*Rate;i++){
                        float u=i/(length*Rate);
                        float freq=pitch*(.89f+.35f*MathF.Sin(MathF.PI*MathF.Sqrt(u))-.21f*u);
                        phi+=MathF.Tau*(freq+Noise()*11)/Rate;
                        float env=MathF.Min(1,u*19)*MathF.Pow(1-u,1.55f);
                        float voiced=.47f*MathF.Sin(phi)+.61f*MathF.Sin(2*phi)+.24f*MathF.Sin(3*phi);
                        wave[(int)(start*Rate)+i]+=gain*env*(voiced+.09f*Noise());
                    }
                }
                Call(.012f,.167f,465,.65f);Call(.219f,.191f,422,.85f);Call(.501f,.14f,388,.41f);
            }
            if(key=="stir"){
                Pulse(.05f,.19f,377,296,.32f);Pulse(.147f,.09f,725,644,.11f);
            }
            if(key=="grain")
                for(int n=0;n<106;n++){
                    float at=.02f+(float)r.NextDouble()*.46f;
                    Pulse(at,.012f,1900+Noise()*780,770,.31f*(1-at));
                }
            if(key=="glass"){
                foreach(float t in new[]{.003f,.093f}){
                    float tone=t<.02f?1:.94f;
                    Pulse(t,.31f,1383*tone,1383*tone,.42f);
                    Pulse(t,.265f,2361*tone,2361*tone,.24f);
                    Pulse(t,.21f,3693*tone,3693*tone,.10f);
                }
            }
            if(key=="basket"){Pulse(.001f,.185f,256,181,.24f);Pulse(.042f,.13f,179,164,.16f);}
            if(key=="paving"){Pulse(0,.084f,193,113,.224f);Pulse(.052f,.119f,277,125,.077f);}
            if(key=="wake"){
                Pulse(0,.78f,523.25f,523.25f,.31f);
                Pulse(.16f,.82f,659.26f,659.26f,.26f);
                Pulse(.32f,.92f,783.99f,783.99f,.22f);
            }
            if(key=="tap"){Pulse(0,.05f,645,435,.15f);Pulse(.008f,.04f,370,296,.095f);}
            for(int i=0;i<count;i++)
            {
                float x=wave[i];
                if(loop&&i<overlap)
                {
                    float angle=MathF.PI*.5f*i/overlap;
                    x=x*MathF.Sin(angle)+wave[count+i]*MathF.Cos(angle);
                }
                if(!loop)
                {
                    int fade=key is "pour" or "pail"?Rate/13:Rate/600;
                    x*=Math.Min(1f,(float)i/fade)*Math.Min(1f,(count-1-i)/(8f*fade));
                }
                pcm[i*channels+ch]=x;
            }
        }
        float peak=0;
        foreach(float sample in pcm)peak=Math.Max(peak,MathF.Abs(sample));
        var bytes=new byte[pcm.Length*2];
        float amplitude=24576/Math.Max(.0001f,peak);
        for(int i=0;i<pcm.Length;i++)
            System.Buffers.Binary.BinaryPrimitives.WriteInt16LittleEndian(bytes.AsSpan(i*2), (short)(pcm[i]*amplitude));
        bank.Add(key,new AudioStreamWav{
            Format=AudioStreamWav.FormatEnum.Format16Bits,MixRate=Rate,Stereo=channels==2,Data=bytes,
            LoopMode=loop?AudioStreamWav.LoopModeEnum.Forward:AudioStreamWav.LoopModeEnum.Disabled,LoopEnd=count
        });
    }
}
