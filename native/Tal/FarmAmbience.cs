using Godot;

namespace Tal;

public partial class WorldView
{
    /// <summary>The distant storm glow of the weather view, 0 to 1.</summary>
    internal float Lightning=>weather.Flash;
}

// The ambience plays what Soundscape reports for the spot the camera looks at.
// Places such as trees, ponds and roofs get their own emitter, so they are
// heard from their direction. Volume follows the model, not the camera height.
public partial class FarmAudio
{
    internal const string MusicBus="Musik",NatureBus="Umgebung",WorkBus="Arbeit",SignalBus="Hinweise";
    static readonly string[] placed=["rustle","bees","frogs","shore","pane","drip","barrel","murmur","fan"];
    /// <summary>
    /// A placed source is shared between both ears at equal power, 3 dB below a plain player on each side.
    /// The levels are mixed for the plain case, so a place gets that much back.
    /// </summary>
    const float Makeup=3.01f;
    AudioStreamPlayer crickets=null!,thunder=null!,signals=null!;
    readonly Dictionary<string,AudioStreamPlayer3D> places=new();
    readonly Dictionary<string,float> placeLevel=new();
    readonly List<AudioStreamPlayer3D> perches=[];
    // How long each perch and the two old stereo songs are still taken. The ambience keeps its own
    // time, so a call is never cut off and the order of calls does not depend on the sound card.
    readonly float[] perchBusy=new float[4];
    readonly string[] perchKey=new string[4];
    float songBusy;
    Soundscape? scape;
    Source gutter;
    float scapeAge=1,chirping,nextCall,thunderIn=-1,sinceThunder=30,coinWait,dripTail;
    decimal purse;
    bool purseKnown;
    readonly Dictionary<string,int> heard=new();
    /// <summary>Check runs play no music of their own accord.</summary>
    internal bool Unattended {get;set;}
    /// <summary>How often a sound has been started since the game began.</summary>
    internal int Count(string key)=>heard.GetValueOrDefault(key);
    internal bool Knows(string key)=>bank.ContainsKey(key);
    internal int HeardCalls {get;private set;}
    internal int HeardThunder {get;private set;}
    internal int HeardSignals {get;private set;}
    /// <summary>The latest account of what can be heard at the listening spot.</summary>
    internal Soundscape? Heard=>scape;
    internal float Level(string key)=>placeLevel.GetValueOrDefault(key);
    internal bool Sounding(string key)=>key=="crickets"?crickets.Playing:places.TryGetValue(key,out var emitter)&&emitter.Playing;
    internal int Clips=>bank.Count;

    static AudioStreamWav Stream(Clip clip)
    {
        int channels=clip.Right==null?1:2,frames=clip.Left.Length;
        var bytes=new byte[frames*channels*2];
        for(int i=0;i<frames;i++){
            System.Buffers.Binary.BinaryPrimitives.WriteInt16LittleEndian(bytes.AsSpan(i*channels*2),(short)(clip.Left[i]*32767));
            if(clip.Right!=null)
                System.Buffers.Binary.BinaryPrimitives.WriteInt16LittleEndian(bytes.AsSpan(i*channels*2+2),(short)(clip.Right[i]*32767));
        }
        return new AudioStreamWav{
            Format=AudioStreamWav.FormatEnum.Format16Bits,MixRate=Foley.Rate,Stereo=channels==2,Data=bytes,
            LoopMode=clip.Loop?AudioStreamWav.LoopModeEnum.Forward:AudioStreamWav.LoopModeEnum.Disabled,LoopEnd=frames
        };
    }

    void BuildScape()
    {
        Unattended=(GetParent() as Main)?.Testing==true;
        foreach(string bus in new[]{MusicBus,NatureBus,WorkBus,SignalBus}){
            if(AudioServer.GetBusIndex(bus)>=0)continue;
            AudioServer.AddBus();
            int index=AudioServer.BusCount-1;
            AudioServer.SetBusName(index,bus);AudioServer.SetBusSend(index,"Master");
        }
        wind.Bus=rain.Bus=birds.Bus=poultry.Bus=NatureBus;
        steps.Bus=tools.Bus=WorkBus;buttons.Bus=SignalBus;
        foreach(var step in neighbours)step.Bus=WorkBus;
        foreach(string key in Foley.Keys)bank[key]=Stream(Foley.Make(key));
        AudioStreamPlayer Voice(string name,string bus){
            var player=new AudioStreamPlayer{Name=name,Bus=bus};
            AddChild(player);
            return player;
        }
        crickets=Voice("Grillen",NatureBus);thunder=Voice("Donner",NatureBus);signals=Voice("Signal",SignalBus);
        crickets.Stream=bank["crickets"];
        // The engine dulls a quiet placed source as if it stood far away. At the levels used here a tone of
        // 2.5 kHz would lose 10 dB and one of 7 kHz 30 dB, and most birdsong with them. Distance is the
        // business of the hearing model, so a place only gives its sound a direction.
        AudioStreamPlayer3D Spot(string name,float pan){
            var emitter=new AudioStreamPlayer3D{Name=name,Bus=NatureBus,VolumeDb=-80,PanningStrength=pan,
                AttenuationModel=AudioStreamPlayer3D.AttenuationModelEnum.Disabled,
                AttenuationFilterDb=0,AttenuationFilterCutoffHz=20500};
            AddChild(emitter);
            return emitter;
        }
        foreach(string key in placed){
            var emitter=places[key]=Spot("Ort "+key,.8f);
            emitter.Stream=bank[key];placeLevel[key]=0;
        }
        for(int i=0;i<4;i++)perches.Add(Spot("Ruf"+i,.9f));
        BuildMusic();
        ApplyMix();
    }

    void ShutdownScape()
    {
        foreach(var voice in new[]{crickets,thunder,signals,music,sample}){voice.Stop();voice.Stream=null;}
        foreach(var emitter in places.Values.Concat(perches)){emitter.Stop();emitter.Stream=null;emitter.QueueFree();}
        places.Clear();perches.Clear();placeLevel.Clear();
        scape=null;playing=coming=null;
    }

    void SilenceScape()
    {
        foreach(var emitter in places.Values.Concat(perches))emitter.Stop();
        foreach(string key in placed)placeLevel[key]=0;
        crickets.Stop();thunder.Stop();signals.Stop();
        chirping=0;thunderIn=-1;dripTail=0;songBusy=0;
        Array.Clear(perchBusy);
    }

    /// <summary>Refresh the account of the surroundings a few times a second. It is cheap, but not free.</summary>
    Soundscape Listen(Valley v,Vector3 ear,float dt)
    {
        scapeAge+=dt;
        if(scape==null||scapeAge>=.25f){scape=Soundscape.At(v,ear.X,ear.Z);scapeAge=0;}
        return scape;
    }

    static float WindLevel(Soundscape scene,bool inHall,bool day,bool wet)
        =>(inHall?.018f:wet?.036f:day?.071f:.046f)*(.7f+.9f*scene.Wind)*(1-.3f*scene.Muffle);
    static float RainLevel(Soundscape scene,bool inHall)=>(inHall?.013f:.089f)*(.55f+.6f*scene.Rain);

    void Place(string key,Source source,float gain,float dt,Vector3 ear)
    {
        var emitter=places[key];
        float target=source.Level*gain,level=placeLevel[key];
        level=placeLevel[key]=Mathf.MoveToward(level,target,dt*(target>level?.09f:.14f));
        if(level<=.0004f){if(emitter.Playing)emitter.Stop();return;}
        if(source.Level>0)emitter.Position=new(source.X,ear.Y+1.4f,source.Z);
        emitter.VolumeDb=Mathf.LinearToDb(level)+Makeup;
        if(!emitter.Playing)emitter.Play();
    }

    // Set by measured loudness, not by peak: every call lands within a few decibels of the two songs
    // of the first version. Blackbird and rooster may stand out a little, swifts stay faint.
    static float CallLevel(string key)=>key switch{
        "tit"=>.036f,"chiff"=>.04f,"blackbird"=>.033f,"robin"=>.034f,"cuckoo"=>.068f,"pigeon"=>.05f,
        "crow"=>.15f,"owl"=>.045f,"sparrow"=>.034f,"swift"=>.03f,"rooster"=>.075f,_=>.044f};

    bool Call(Caller caller,Vector3 ear,float open)
    {
        float level=caller.Level*open*CallLevel(caller.Key);
        if(level<=.0008f)return false;
        float length=(float)bank[caller.Key].GetLength();
        if(caller.Key is "lark" or "finch"){
            // The two songs of the first version carry their direction in the recording itself.
            if(songBusy>0)return false;
            Sound(birds,caller.Key,level,.15f);
            songBusy=length/birds.PitchScale+.2f;
        }else{
            // One bird of a kind sings at a time, so the same phrase never overlaps itself.
            int free=-1;
            for(int i=perches.Count-1;i>=0;i--){
                if(perchBusy[i]>0){if(perchKey[i]==caller.Key)return false;}
                else free=i;
            }
            if(free<0)return false;
            var perch=perches[free];
            perch.Position=new(caller.X+(float)(variation.NextDouble()*6-3),ear.Y+6,caller.Z+(float)(variation.NextDouble()*6-3));
            perch.Stream=bank[caller.Key];
            perch.PitchScale=1+.035f*(float)(variation.NextDouble()*2-1);
            perch.VolumeDb=Mathf.LinearToDb(level)+Makeup;
            perch.Play();
            perchBusy[free]=length/perch.PitchScale+.2f;perchKey[free]=caller.Key;
            heard[caller.Key]=heard.GetValueOrDefault(caller.Key)+1;
        }
        HeardCalls++;
        return true;
    }

    void UpdateScape(Valley v,Soundscape scene,float dt,Vector3 ear,bool frozen)
    {
        // A sale is confirmed by a coin, also inside a paused trade window.
        decimal money=v.F.Money;
        coinWait-=dt;
        if(purseKnown&&money>purse&&coinWait<=0&&!Hushed){Signal("coin");coinWait=1.2f;}
        purse=money;purseKnown=true;

        float reach=GetViewport()?.GetCamera3D() is {} camera?camera.GlobalPosition.DistanceTo(ear):30;
        // Looking at the valley from far above, single places fall back behind wind and weather.
        float zoom=Mathf.Clamp(1.2f-reach/110f,.45f,1);
        float air=frozen?0:zoom,open=air*(scene.Indoors?.22f:1)*(1-.45f*scene.Muffle);
        Place("rustle",scene.Leaves,.19f*open,dt,ear);
        Place("bees",scene.Bees,.1f*open,dt,ear);
        Place("frogs",scene.Frogs,.15f*open,dt,ear);
        Place("shore",scene.Shore,.12f*open,dt,ear);
        Place("pane",scene.Glass,.16f*air,dt,ear);
        // Gutters keep dripping for a while after the rain has passed.
        if(scene.Drip.Level>0){gutter=scene.Drip;dripTail=1;}
        else dripTail=Mathf.MoveToward(dripTail,0,dt/45);
        Place("drip",gutter with{Level=scene.Drip.Level>0?scene.Drip.Level:gutter.Level*dripTail*.6f},.07f*open,dt,ear);
        Place("barrel",scene.Barrel,.08f*open,dt,ear);
        Place("murmur",scene.Voices,.2f*air,dt,ear);
        Place("fan",scene.Machine,.07f*open,dt,ear);
        Atmosphere(crickets,ref chirping,frozen?0:.1f*scene.Crickets*(scene.Indoors?.22f:1),dt);
        if(frozen){
            foreach(var perch in perches)if(perch.Playing)perch.Stop();
            if(thunder.Playing)thunder.Stop();
            thunderIn=-1;songBusy=0;
            Array.Clear(perchBusy);
            return;
        }
        nextCall-=dt;songBusy-=dt;
        for(int i=0;i<perchBusy.Length;i++)perchBusy[i]-=dt;
        foreach(var caller in scene.Callers){
            // Every animal calls at its own average rate. The draw uses the private generator of the sound.
            if(variation.NextDouble()>=caller.PerMinute*dt/60||nextCall>0)continue;
            if(Call(caller,ear,open))nextCall=1.1f+(float)variation.NextDouble()*1.4f;
        }
        sinceThunder+=dt;
        if(scene.Storm<=.05f){thunderIn=-1;return;}
        float glow=(GetParent() as Main)?.World?.Lightning??0;
        // Thunder follows the glow in the clouds. Where the glow is not drawn, the storm still rolls.
        if(thunderIn<0&&sinceThunder>6&&(glow>.4f||sinceThunder>20+28*(1-scene.Storm)))
            thunderIn=glow>.4f?1.5f+(float)variation.NextDouble()*3.5f:.05f;
        if(thunderIn>=0&&(thunderIn-=dt)<0){
            bool close=scene.Storm>.6f&&variation.Next(2)==0;
            Sound(thunder,close?"thunder":"rumble",(.14f+.2f*scene.Storm)*(scene.Indoors?.5f:1),.06f);
            HeardThunder++;sinceThunder=0;thunderIn=-1;
        }
    }

    bool Hushed=>(GetParent() as Main)?.Desk.Quiet==true;

    /// <summary>Signals of the interface: coin, notice, warn, deny and done.</summary>
    internal void Signal(string key)
    {
        if(!audible||!bank.ContainsKey(key))return;
        // As clear as the morning chime, well above the short click of a button.
        Sound(signals,key,key switch{"coin"=>.13f,"deny"=>.13f,"done"=>.09f,"warn"=>.115f,_=>.115f},0);
        HeardSignals++;
    }
}
