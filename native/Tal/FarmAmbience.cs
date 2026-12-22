using Godot;  // ↳ Importiert Godot

namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class WorldView  // ↳ Definiert die Klasse WorldView
{  // ↳ Beginn von WorldView
    /// <summary>The distant storm glow of the weather view, 0 to 1.</summary>
    internal float Lightning=>weather.Flash;  // ↳ Lightning liefert weather.Flash
}  // ↳ Ende von WorldView

// The ambience plays what Soundscape reports for the spot the camera looks at.
// Places such as trees, ponds and roofs get their own emitter, so they are
// heard from their direction. Volume follows the model, not the camera height.
public partial class FarmAudio  // ↳ Definiert die Klasse FarmAudio
{  // ↳ Beginn von FarmAudio
    internal const string MusicBus="Musik",NatureBus="Umgebung",WorkBus="Arbeit",SignalBus="Hinweise";  // ↳ Legt MusicBus, NatureBus, WorkBus, SignalBus vom Typ string an
    static readonly string[] placed=["rustle","bees","frogs","shore","pane","drip","barrel","murmur","fan","whistle","spout","canopy","brook"];  // ↳ Dreizehn Orte mit eigenem Strahler, zuletzt Wipfelrauschen des Waldes und der Talbach.
    /// <summary>
    /// A placed source is shared between both ears at equal power, 3 dB below a plain player on each side.
    /// The levels are mixed for the plain case, so a place gets that much back.
    /// </summary>
    const float Makeup=3.01f;  // ↳ Initialisiert Makeup mit 3.01f
    AudioStreamPlayer crickets=null!,thunder=null!,signals=null!;  // ↳ Legt crickets, thunder, signals vom Typ AudioStreamPlayer an
    readonly Dictionary<string,AudioStreamPlayer3D> places=new();  // ↳ Initialisiert places mit eine neue Instanz mit ()
    readonly Dictionary<string,float> placeLevel=new();  // ↳ Initialisiert placeLevel mit eine neue Instanz mit ()
    readonly List<AudioStreamPlayer3D> perches=[];  // ↳ Initialisiert perches mit []
    // How long each perch and the two old stereo songs are still taken. The ambience keeps its own
    // time, so a call is never cut off and the order of calls does not depend on the sound card.
    readonly float[] perchBusy=new float[4];  // ↳ Initialisiert perchBusy mit new float[4]
    readonly string[] perchKey=new string[4];  // ↳ Initialisiert perchKey mit new string[4]
    float songBusy;  // ↳ Legt songBusy vom Typ float an
    Soundscape? scape;  // ↳ Legt scape vom Typ Soundscape? an
    Source gutter;  // ↳ Legt gutter vom Typ Source an
    float scapeAge=1,chirping,nextCall,thunderIn=-1,sinceThunder=30,coinWait,dripTail;  // ↳ Legt scapeAge, chirping, nextCall, thunderIn, sinceThunder, coinWait, dripTail vom Typ float an
    decimal purse;  // ↳ Legt purse vom Typ decimal an
    bool purseKnown;  // ↳ Legt purseKnown vom Typ bool an
    readonly Dictionary<string,int> heard=new();  // ↳ Initialisiert heard mit eine neue Instanz mit ()
    /// <summary>Check runs play no music of their own accord.</summary>
    internal bool Unattended {get;set;}  // ↳ Definiert die Eigenschaft Unattended vom Typ bool
    /// <summary>How often a sound has been started since the game began.</summary>
    internal int Count(string key)=>heard.GetValueOrDefault(key);  // ↳ Count liefert heard.GetValueOrDefault(key)
    internal bool Knows(string key)=>bank.ContainsKey(key);  // ↳ Knows liefert bank.ContainsKey(key)
    internal int HeardCalls {get;private set;}  // ↳ Definiert die Eigenschaft HeardCalls vom Typ int
    internal int HeardThunder {get;private set;}  // ↳ Definiert die Eigenschaft HeardThunder vom Typ int
    internal int HeardSignals {get;private set;}  // ↳ Definiert die Eigenschaft HeardSignals vom Typ int
    /// <summary>The latest account of what can be heard at the listening spot.</summary>
    internal Soundscape? Heard=>scape;  // ↳ Heard liefert scape
    internal float Level(string key)=>placeLevel.GetValueOrDefault(key);  // ↳ Level liefert placeLevel.GetValueOrDefault(key)
    internal bool Sounding(string key)=>key=="crickets"?crickets.Playing:places.TryGetValue(key,out var emitter)&&emitter.Playing;  // ↳ Sounding liefert je nach key=="crickets" entweder crickets.Playing oder places.TryGetValu…
    internal int Clips=>bank.Count;  // ↳ Clips liefert bank.Count

    static AudioStreamWav Stream(Clip clip)  // ↳ Definiert Stream mit Rückgabetyp AudioStreamWav
    {  // ↳ Beginn von Stream
        int channels=clip.Right==null?1:2,frames=clip.Left.Length;  // ↳ Legt channels, frames vom Typ int an
        var bytes=new byte[frames*channels*2];  // ↳ Initialisiert bytes mit new byte[frames*channels*2]
        for(int i=0;i<frames;i++){  // ↳ Wiederholt den Schritt, solange i<frames
            System.Buffers.Binary.BinaryPrimitives.WriteInt16LittleEndian(bytes.AsSpan(i*channels*2),(short)(clip.Left[i]*32767));  // ↳ Ruft WriteInt16LittleEndian auf
            if(clip.Right!=null)  // ↳ Ruft WriteInt16LittleEndian auf, falls clip.Right!=null
                System.Buffers.Binary.BinaryPrimitives.WriteInt16LittleEndian(bytes.AsSpan(i*channels*2+2),(short)(clip.Right[i]*32767));  // ↳ Ruft WriteInt16LittleEndian auf
        }  // ↳ Ende von Zählschleife
        return new AudioStreamWav{  // ↳ Liefert ein neues Objekt vom Typ AudioStreamWav
            Format=AudioStreamWav.FormatEnum.Format16Bits,MixRate=Foley.Rate,Stereo=channels==2,Data=bytes,  // ↳ Setzt Format auf AudioStreamWav.FormatEnum.Format16Bits
            LoopMode=clip.Loop?AudioStreamWav.LoopModeEnum.Forward:AudioStreamWav.LoopModeEnum.Disabled,LoopEnd=frames  // ↳ Setzt LoopMode auf je nach clip.Loop entweder AudioStreamWav… oder AudioStreamWav…
        };  // ↳ Ende von Anfangswerte
    }  // ↳ Ende von Stream

    void BuildScape()  // ↳ Definiert die Aktion BuildScape
    {  // ↳ Beginn von BuildScape
        Unattended=(GetParent() as Main)?.Testing==true;  // ↳ Setzt Unattended auf (GetParent() as Main)?.Testing==true
        foreach(string bus in new[]{MusicBus,NatureBus,WorkBus,SignalBus}){  // ↳ Verarbeitet jedes bus aus new[]{MusicBus,NatureBus,WorkBus…
            if(AudioServer.GetBusIndex(bus)>=0)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls AudioServer.GetBusIndex(bus)>=0
            AudioServer.AddBus();  // ↳ Ruft AudioServer.AddBus auf
            int index=AudioServer.BusCount-1;  // ↳ Initialisiert index mit AudioServer.BusCount-1
            AudioServer.SetBusName(index,bus);AudioServer.SetBusSend(index,"Master");  // ↳ Ruft AudioServer.SetBusName auf
        }  // ↳ Ende von Schleife über new[]{MusicBus,NatureBus…
        wind.Bus=rain.Bus=birds.Bus=poultry.Bus=NatureBus;  // ↳ Setzt wind.Bus auf rain.Bus=birds.Bus=poultry.Bus=NatureBus
        steps.Bus=tools.Bus=WorkBus;buttons.Bus=SignalBus;  // ↳ Setzt steps.Bus auf tools.Bus=WorkBus
        foreach(var step in neighbours)step.Bus=WorkBus;  // ↳ Verarbeitet jedes step aus neighbours
        foreach(string key in Foley.Keys)bank[key]=Stream(Foley.Make(key));  // ↳ Verarbeitet jedes key aus Foley.Keys
        AudioStreamPlayer Voice(string name,string bus){  // ↳ Definiert die lokale Funktion Voice
            var player=new AudioStreamPlayer{Name=name,Bus=bus};  // ↳ Initialisiert player mit ein neues Objekt vom Typ AudioStreamPlayer
            AddChild(player);  // ↳ Hängt player in den Szenenbaum ein
            return player;  // ↳ Liefert player
        }  // ↳ Ende von Voice
        crickets=Voice("Grillen",NatureBus);thunder=Voice("Donner",NatureBus);signals=Voice("Signal",SignalBus);  // ↳ Setzt crickets auf Voice("Grillen",NatureBus)
        crickets.Stream=bank["crickets"];  // ↳ Setzt crickets.Stream auf bank["crickets"]
        // The engine dulls a quiet placed source as if it stood far away. At the levels used here a tone of
        // 2.5 kHz would lose 10 dB and one of 7 kHz 30 dB, and most birdsong with them. Distance is the
        // business of the hearing model, so a place only gives its sound a direction.
        AudioStreamPlayer3D Spot(string name,float pan){  // ↳ Definiert die lokale Funktion Spot
            var emitter=new AudioStreamPlayer3D{Name=name,Bus=NatureBus,VolumeDb=-80,PanningStrength=pan,  // ↳ Initialisiert emitter mit ein neues Objekt vom Typ AudioStreamPlayer3D
                AttenuationModel=AudioStreamPlayer3D.AttenuationModelEnum.Disabled,  // ↳ Setzt AttenuationModel auf AudioStreamPlayer3D.AttenuationModelEnum…
                AttenuationFilterDb=0,AttenuationFilterCutoffHz=20500};  // ↳ Setzt AttenuationFilterDb auf 0
            AddChild(emitter);  // ↳ Hängt emitter in den Szenenbaum ein
            return emitter;  // ↳ Liefert emitter
        }  // ↳ Ende von Spot
        foreach(string key in placed){  // ↳ Verarbeitet jedes key aus placed
            var emitter=places[key]=Spot("Ort "+key,.8f);  // ↳ Initialisiert emitter mit places[key]=Spot("Ort "+key,.8f)
            emitter.Stream=bank[key];placeLevel[key]=0;  // ↳ Setzt emitter.Stream auf bank[key]
        }  // ↳ Ende von Schleife über placed
        for(int i=0;i<4;i++)perches.Add(Spot("Ruf"+i,.9f));  // ↳ Wiederholt den Schritt, solange i<4
        BuildMusic();  // ↳ Ruft BuildMusic auf
        ApplyMix();  // ↳ Ruft ApplyMix auf
    }  // ↳ Ende von BuildScape

    void ShutdownScape()  // ↳ Definiert die Aktion ShutdownScape
    {  // ↳ Beginn von ShutdownScape
        foreach(var voice in new[]{crickets,thunder,signals,music,sample}){voice.Stop();voice.Stream=null;}  // ↳ Verarbeitet jedes voice aus new[]{crickets,thunder,signals,music…
        foreach(var emitter in places.Values.Concat(perches)){emitter.Stop();emitter.Stream=null;emitter.QueueFree();}  // ↳ Verarbeitet jedes emitter aus places.Values.Concat(perches)
        places.Clear();perches.Clear();placeLevel.Clear();  // ↳ Leert places
        scape=null;playing=coming=null;  // ↳ Setzt scape auf null
    }  // ↳ Ende von ShutdownScape

    void SilenceScape()  // ↳ Definiert die Aktion SilenceScape
    {  // ↳ Beginn von SilenceScape
        foreach(var emitter in places.Values.Concat(perches))emitter.Stop();  // ↳ Verarbeitet jedes emitter aus places.Values.Concat(perches)
        foreach(string key in placed)placeLevel[key]=0;  // ↳ Verarbeitet jedes key aus placed
        crickets.Stop();thunder.Stop();signals.Stop();  // ↳ Ruft crickets.Stop auf
        chirping=0;thunderIn=-1;dripTail=0;songBusy=0;  // ↳ Setzt chirping auf 0
        Array.Clear(perchBusy);  // ↳ Leert Array
    }  // ↳ Ende von SilenceScape

    /// <summary>Refresh the account of the surroundings a few times a second. It is cheap, but not free.</summary>
    Soundscape Listen(Valley v,Vector3 ear,float dt)  // ↳ Definiert Listen mit Rückgabetyp Soundscape
    {  // ↳ Beginn von Listen
        scapeAge+=dt;  // ↳ Ergänzt scapeAge um dt
        if(scape==null||scapeAge>=.25f){scape=Soundscape.At(v,ear.X,ear.Z,Landscape.WildsOf(v.S.Seed));scapeAge=0;}  // ↳ Hört auch Wald, See und Bach der gezeichneten Landschaft.
        return scape;  // ↳ Liefert scape
    }  // ↳ Ende von Listen

    static float WindLevel(Soundscape scene,bool inHall,bool day,bool wet)  // ↳ WindLevel liefert (inHall?.018f:wet?.036f:day?.071f:.046f)*(…
        =>(inHall?.018f:wet?.036f:day?.071f:.046f)*(.7f+.9f*scene.Wind)*(1-.3f*scene.Muffle);  // ↳ Bestimmt das Ergebnis aus (inHall?.018f:wet?.036f:day?.071f:.046f)*(…
    static float RainLevel(Soundscape scene,bool inHall)=>(inHall?.013f:.089f)*(.55f+.6f*scene.Rain);  // ↳ RainLevel liefert (inHall?.013f:.089f)*(.55f+.6f*scene.Rain)

    void Place(string key,Source source,float gain,float dt,Vector3 ear,float rise=.09f,float fall=.14f)  // ↳ rise und fall: höchste Pegeländerung je Sekunde beim Ein- und Ausblenden.
    {  // ↳ Beginn von Place
        var emitter=places[key];  // ↳ Initialisiert emitter mit places[key]
        float target=source.Level*gain,level=placeLevel[key];  // ↳ Legt target, level vom Typ float an
        level=placeLevel[key]=Mathf.MoveToward(level,target,dt*(target>level?rise:fall));  // ↳ Orte blenden langsam ein und aus, kurze Ereignisse wie der Brunnen schneller.
        if(level<=.0004f){if(emitter.Playing)emitter.Stop();return;}  // ↳ Führt den Zweig aus, wenn level<=.0004f
        if(source.Level>0)emitter.Position=new(source.X,ear.Y+1.4f,source.Z);  // ↳ Setzt emitter.Position auf eine neue Instanz mit (source.X,ear.Y+1.4f,source.Z), falls source.Level>0
        emitter.VolumeDb=Mathf.LinearToDb(level)+Makeup;  // ↳ Setzt emitter.VolumeDb auf Mathf.LinearToDb(level)+Makeup
        if(!emitter.Playing)emitter.Play();  // ↳ Ruft emitter.Play auf, falls !emitter.Playing
    }  // ↳ Ende von Place

    // Set by measured loudness, not by peak: every call lands within a few decibels of the two songs
    // of the first version. Blackbird and rooster may stand out a little, swifts stay faint.
    static float CallLevel(string key)=>key switch{  // ↳ CallLevel liefert den passenden Fall für key
        "tit"=>.036f,"chiff"=>.04f,"blackbird"=>.033f,"robin"=>.034f,"cuckoo"=>.068f,"pigeon"=>.05f,  // ↳ Für "tit" gilt .036f
        "crow"=>.15f,"owl"=>.045f,"sparrow"=>.034f,"swift"=>.03f,"rooster"=>.075f,  // ↳ Für "crow" gilt .15f
        // Animals of the wild land, measured the same way. Jay, deer and stag stand out a little, the kingfisher stays thin.
        "woodpecker"=>.18f,"jay"=>.127f,"wren"=>.039f,"kingfisher"=>.027f,"duck"=>.148f,"buzzard"=>.03f,"raven"=>.174f,  // ↳ Specht bis Kolkrabe.
        "deer"=>.21f,"fox"=>.153f,"stag"=>.285f,_=>.044f};  // ↳ Reh, Fuchs und Rothirsch; die alten Lieder Fink und Lerche behalten den Grundwert.

    bool Call(Caller caller,Vector3 ear,float open)  // ↳ Definiert Call mit Rückgabetyp bool
    {  // ↳ Beginn von Call
        float level=caller.Level*open*CallLevel(caller.Key);  // ↳ Initialisiert level mit caller.Level*open*CallLevel(caller.Key)
        if(level<=.0008f)return false;  // ↳ Liefert false, falls level<=.0008f
        float length=(float)bank[caller.Key].GetLength();  // ↳ Initialisiert length mit (float)bank[caller.Key].GetLength()
        if(caller.Key is "lark" or "finch"){  // ↳ Führt den Zweig aus, wenn caller.Key is "lark" or "finch"
            // The two songs of the first version carry their direction in the recording itself.
            if(songBusy>0)return false;  // ↳ Liefert false, falls songBusy>0
            Sound(birds,caller.Key,level,.15f);  // ↳ Ruft Sound auf
            songBusy=length/birds.PitchScale+.2f;  // ↳ Setzt songBusy auf length/birds.PitchScale+.2f
        }else{  // ↳ Ende von Bedingung caller.Key is "lark" or "finch"
            // One bird of a kind sings at a time, so the same phrase never overlaps itself.
            int free=-1;  // ↳ Initialisiert free mit -1
            for(int i=perches.Count-1;i>=0;i--){  // ↳ Wiederholt den Schritt, solange i>=0
                if(perchBusy[i]>0){if(perchKey[i]==caller.Key)return false;}  // ↳ Führt den Zweig aus, wenn perchBusy[i]>0
                else free=i;  // ↳ Führt den Alternativzweig aus
            }  // ↳ Ende von Zählschleife
            if(free<0)return false;  // ↳ Liefert false, falls free<0
            var perch=perches[free];  // ↳ Initialisiert perch mit perches[free]
            perch.Position=new(caller.X+(float)(variation.NextDouble()*6-3),ear.Y+6,caller.Z+(float)(variation.NextDouble()*6-3));  // ↳ Setzt perch.Position auf eine neue Instanz mit (caller.X+(float)(variation.NextDouble(…
            perch.Stream=bank[caller.Key];  // ↳ Setzt perch.Stream auf bank[caller.Key]
            perch.PitchScale=1+.035f*(float)(variation.NextDouble()*2-1);  // ↳ Setzt perch.PitchScale auf 1+.035f*(float)(variation.NextDouble()*2-1…
            perch.VolumeDb=Mathf.LinearToDb(level)+Makeup;  // ↳ Setzt perch.VolumeDb auf Mathf.LinearToDb(level)+Makeup
            perch.Play();  // ↳ Ruft perch.Play auf
            perchBusy[free]=length/perch.PitchScale+.2f;perchKey[free]=caller.Key;  // ↳ Setzt perchBusy[free] auf length/perch.PitchScale+.2f
            heard[caller.Key]=heard.GetValueOrDefault(caller.Key)+1;  // ↳ Setzt heard[caller.Key] auf heard.GetValueOrDefault(caller.Key)+1
        }  // ↳ Ende von Alternativzweig
        HeardCalls++;  // ↳ Erhöht HeardCalls um eins
        return true;  // ↳ Liefert true
    }  // ↳ Ende von Call

    void UpdateScape(Valley v,Soundscape scene,float dt,Vector3 ear,bool frozen)  // ↳ Definiert die Aktion UpdateScape
    {  // ↳ Beginn von UpdateScape
        // A sale is confirmed by a coin, also inside a paused trade window.
        decimal money=v.F.Money;  // ↳ Initialisiert money mit v.F.Money
        coinWait-=dt;  // ↳ Zieht dt von coinWait ab
        if(purseKnown&&money>purse&&coinWait<=0&&!Hushed){Signal("coin");coinWait=1.2f;}  // ↳ Führt den Zweig aus, wenn purseKnown&&money>purse&&coinWait<…
        purse=money;purseKnown=true;  // ↳ Setzt purse auf money

        float reach=GetViewport()?.GetCamera3D() is {} camera?camera.GlobalPosition.DistanceTo(ear):30;  // ↳ Initialisiert reach mit je nach GetViewport()?… entweder camera.GlobalPosi… oder 30
        // Looking at the valley from far above, single places fall back behind wind and weather.
        float zoom=Mathf.Clamp(1.2f-reach/110f,.45f,1);  // ↳ Initialisiert zoom mit den begrenzten Wert aus (1.2f-reach/110f,.45f,1)
        float air=frozen?0:zoom,open=air*(scene.Indoors?.22f:1)*(1-.45f*scene.Muffle);  // ↳ Legt air, open vom Typ float an
        Place("rustle",scene.Leaves,.19f*open,dt,ear);  // ↳ Ruft Place auf
        Place("bees",scene.Bees,.1f*open,dt,ear);  // ↳ Ruft Place auf
        Place("frogs",scene.Frogs,.15f*open,dt,ear);  // ↳ Ruft Place auf
        Place("shore",scene.Shore,.12f*open,dt,ear);  // ↳ Ruft Place auf
        Place("pane",scene.Glass,.16f*air,dt,ear);  // ↳ Ruft Place auf
        // Gutters keep dripping for a while after the rain has passed.
        if(scene.Drip.Level>0){gutter=scene.Drip;dripTail=1;}  // ↳ Führt den Zweig aus, wenn scene.Drip.Level>0
        else dripTail=Mathf.MoveToward(dripTail,0,dt/45);  // ↳ Führt den Alternativzweig aus
        Place("drip",gutter with{Level=scene.Drip.Level>0?scene.Drip.Level:gutter.Level*dripTail*.6f},.07f*open,dt,ear);  // ↳ Ruft Place auf
        Place("barrel",scene.Barrel,.08f*open,dt,ear);  // ↳ Ruft Place auf
        Place("murmur",scene.Voices,.2f*air,dt,ear);  // ↳ Ruft Place auf
        Place("fan",scene.Machine,.07f*open,dt,ear);  // ↳ Ruft Place auf
        Place("whistle",scene.Whistle,.07f*open,dt,ear);  // ↳ Der Wind pfeift in der nächsten Düse, leiser als das Laub, aber deutlich als Ton.
        var whistle=places["whistle"];  // ↳ Strahler des Windpfeifens.
        whistle.PitchScale=Mathf.MoveToward(whistle.PitchScale,scene.WhistlePitch,dt*.05f);  // ↳ Die Tonhöhe gleitet mit dem Wind, höchstens 5 % je Sekunde, damit kein Sprung zu hören ist.
        // Filling a can takes one game minute. The well is asked every frame so the splash starts and stops with the stream.
        Place("spout",Soundscape.WellAt(v,ear.X,ear.Z),.09f*open,dt,ear,rise:1.2f,fall:.6f);  // ↳ Setzt in knapp einer Zehntelsekunde ein und klingt in gut einer Zehntelsekunde aus.
        Place("canopy",scene.Canopy,.13f*open,dt,ear);  // ↳ Der Wald am Hofrand rauscht im Wind, an der Waldkante so laut wie das Laub eines Hofbaums.
        var canopy=places["canopy"];  // ↳ Strahler des Wipfelrauschens.
        canopy.PitchScale=Mathf.MoveToward(canopy.PitchScale,scene.CanopyPitch,dt*.05f);  // ↳ Nadelwald klingt heller, der Wechsel gleitet ohne Sprung.
        Place("brook",scene.Brook,.08f*open,dt,ear);  // ↳ Der Talbach plätschert am Nordufer des Auensees.
        Atmosphere(crickets,ref chirping,frozen?0:.1f*scene.Crickets*(scene.Indoors?.22f:1),dt);  // ↳ Ruft Atmosphere auf
        if(frozen){  // ↳ Führt den Zweig aus, wenn frozen
            foreach(var perch in perches)if(perch.Playing)perch.Stop();  // ↳ Verarbeitet jedes perch aus perches
            if(thunder.Playing)thunder.Stop();  // ↳ Ruft thunder.Stop auf, falls thunder.Playing
            thunderIn=-1;songBusy=0;  // ↳ Setzt thunderIn auf -1
            Array.Clear(perchBusy);  // ↳ Leert Array
            return;  // ↳ Beendet den Aufruf
        }  // ↳ Ende von Bedingung frozen
        nextCall-=dt;songBusy-=dt;  // ↳ Zieht dt von nextCall ab
        for(int i=0;i<perchBusy.Length;i++)perchBusy[i]-=dt;  // ↳ Wiederholt den Schritt, solange i<perchBusy.Length
        foreach(var caller in scene.Callers){  // ↳ Verarbeitet jedes caller aus scene.Callers
            // Every animal calls at its own average rate. The draw uses the private generator of the sound.
            if(variation.NextDouble()>=caller.PerMinute*dt/60||nextCall>0)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls variation.NextDouble()>=caller…
            if(Call(caller,ear,open))nextCall=1.1f+(float)variation.NextDouble()*1.4f;  // ↳ Setzt nextCall auf 1.1f+(float)variation.NextDouble()*1.4f, falls Call(caller,ear,open)
        }  // ↳ Ende von Schleife über scene.Callers
        sinceThunder+=dt;  // ↳ Ergänzt sinceThunder um dt
        if(scene.Storm<=.05f){thunderIn=-1;return;}  // ↳ Führt den Zweig aus, wenn scene.Storm<=.05f
        float glow=(GetParent() as Main)?.World?.Lightning??0;  // ↳ Initialisiert glow mit (GetParent() as Main… oder ersatzweise 0
        // Thunder follows the glow in the clouds. Where the glow is not drawn, the storm still rolls.
        if(thunderIn<0&&sinceThunder>6&&(glow>.4f||sinceThunder>20+28*(1-scene.Storm)))  // ↳ Setzt thunderIn auf je nach glow>.4f entweder 1.5f+(float… oder .05f, falls thunderIn<0&&sinceThunder>6&&(glow>…
            thunderIn=glow>.4f?1.5f+(float)variation.NextDouble()*3.5f:.05f;  // ↳ Setzt thunderIn auf je nach glow>.4f entweder 1.5f+(float… oder .05f
        if(thunderIn>=0&&(thunderIn-=dt)<0){  // ↳ Führt den Zweig aus, wenn thunderIn>=0&&(thunderIn-=dt)<0
            bool close=scene.Storm>.6f&&variation.Next(2)==0;  // ↳ Initialisiert close mit scene.Storm>.6f&&variation.Next(2)==0
            Sound(thunder,close?"thunder":"rumble",(.14f+.2f*scene.Storm)*(scene.Indoors?.5f:1),.06f);  // ↳ Ruft Sound auf
            HeardThunder++;sinceThunder=0;thunderIn=-1;  // ↳ Erhöht HeardThunder um eins
        }  // ↳ Ende von Bedingung thunderIn>=0&&(thunderIn-=dt)<0
    }  // ↳ Ende von UpdateScape

    bool Hushed=>(GetParent() as Main)?.Desk.Quiet==true;  // ↳ Hushed liefert (GetParent() as Main)?.Desk.Quiet==true

    /// <summary>Signals of the interface: coin, notice, warn, deny and done.</summary>
    internal void Signal(string key)  // ↳ Definiert die Aktion Signal
    {  // ↳ Beginn von Signal
        if(!audible||!bank.ContainsKey(key))return;  // ↳ Beendet den Aufruf, falls !audible||!bank.ContainsKey(key)
        // As clear as the morning chime, well above the short click of a button.
        Sound(signals,key,key switch{"coin"=>.13f,"deny"=>.13f,"done"=>.09f,"warn"=>.115f,_=>.115f},0);  // ↳ Ruft Sound auf
        HeardSignals++;  // ↳ Erhöht HeardSignals um eins
    }  // ↳ Ende von Signal
}  // ↳ Ende von FarmAudio
