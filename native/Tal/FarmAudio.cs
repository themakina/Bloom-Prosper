using Godot;  // ↳ Importiert Godot

namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Sound is a local presentation of the current order. It never advances the farm's RNG or clock.
public partial class FarmAudio : Node  // ↳ Definiert die Klasse FarmAudio mit Node
{  // ↳ Beginn von FarmAudio
    const int Rate = 22050;  // ↳ Initialisiert Rate mit 22050
    readonly Random variation = new(34671);  // ↳ Initialisiert variation mit eine neue Instanz mit (34671)
    readonly Dictionary<string,AudioStreamWav> bank = new();  // ↳ Initialisiert bank mit eine neue Instanz mit ()
    AudioStreamPlayer wind=null!, rain=null!, birds=null!, steps=null!, tools=null!, buttons=null!, poultry=null!;  // ↳ Legt wind, rain, birds, steps, tools, buttons, poultry vom Typ AudioStreamPlayer an
    readonly List<AudioStreamPlayer3D> neighbours=[];  // ↳ Initialisiert neighbours mit []
    readonly int[] stride=new int[6];  // ↳ Initialisiert stride mit new int[6]
    readonly float[] wait=new float[6];  // ↳ Initialisiert wait mit new float[6]
    internal int HeardSteps { get; private set; }  // ↳ Definiert die Eigenschaft HeardSteps vom Typ int
    Valley? last;  // ↳ Legt last vom Typ Valley? an
    bool audible;  // ↳ Legt audible vom Typ bool an
    float breeze, shower, stepDelay, nextCluck;  // ↳ Legt breeze, shower, stepDelay, nextCluck vom Typ float an
    int foot;  // ↳ Legt foot vom Typ int an
    double phase;  // ↳ Legt phase vom Typ double an
    string action="";  // ↳ Initialisiert action mit ""

    public void Build()  // ↳ Definiert die Aktion Build
    {  // ↳ Beginn von Build
        if (bank.Count!=0) return;  // ↳ Beendet den Aufruf, falls bank.Count!=0
        AudioStreamPlayer Voice(string name)  // ↳ Definiert die lokale Funktion Voice
        {  // ↳ Beginn von Voice
            var player=new AudioStreamPlayer { Name=name };  // ↳ Initialisiert player mit ein neues Objekt vom Typ AudioStreamPlayer
            AddChild(player);  // ↳ Hängt player in den Szenenbaum ein
            return player;  // ↳ Liefert player
        }  // ↳ Ende von Voice
        wind=Voice("Wind"); rain=Voice("Rain"); birds=Voice("Birds");  // ↳ Setzt wind auf Voice("Wind")
        steps=Voice("Steps"); tools=Voice("Work"); buttons=Voice("UI");  // ↳ Setzt steps auf Voice("Steps")
        poultry=Voice("Hofgeflügel");  // ↳ Setzt poultry auf Voice("Hofgeflügel")
        // Prepare the small PCM bank once. Broad stereo beds, short centred work sounds.
        Make("wind",12.7f,true); Make("rain",8.6f,true);  // ↳ Ruft Make auf
        Make("wake",1.27f);Make("lark",1.14f); Make("finch",.82f);  // ↳ Ruft Make auf
        Make("pour",1.08f); Make("pail",.69f);  // ↳ Ruft Make auf
        Make("earth",.29f); Make("leaves",.30f); Make("basket",.24f);  // ↳ Ruft Make auf
        Make("grass",.18f); Make("gravel",.15f); Make("tap",.07f);  // ↳ Ruft Make auf
        Make("cluck",.73f);Make("glass",.42f);Make("stir",.36f);Make("grain",.51f);  // ↳ Ruft Make auf
        Make("paving",.19f);Make("splash",.69f);  // ↳ Ruft Make auf
        for(int i=2;i<=5;i++){  // ↳ Wiederholt den Schritt, solange i<=5
            var channel=new AudioStreamPlayer3D{Name="Dorfweg"+i,MaxDistance=32,UnitSize=7,VolumeDb=-23,MaxDb=-19};  // ↳ Initialisiert channel mit ein neues Objekt vom Typ AudioStreamPlayer3D
            neighbours.Add(channel);AddChild(channel);  // ↳ Ergänzt channel in neighbours
        }  // ↳ Ende von Zählschleife
        wind.Stream=bank["wind"];  // ↳ Setzt wind.Stream auf bank["wind"]
        rain.Stream=bank["rain"];  // ↳ Setzt rain.Stream auf bank["rain"]
        BuildScape();  // ↳ Ruft BuildScape auf
    }  // ↳ Ende von Build

    // Stop loops before the window and mixer disappear. The mixer retains
    // references to active playbacks until it processes the next buffer.
    public void Shutdown()  // ↳ Definiert die Aktion Shutdown
    {  // ↳ Beginn von Shutdown
        if(bank.Count==0)return;  // ↳ Beendet den Aufruf, falls bank.Count==0
        audible=false;  // ↳ Setzt audible auf false
        ShutdownScape();  // ↳ Ruft ShutdownScape auf
        foreach(var voice in new[]{wind,rain,birds,steps,tools,buttons,poultry})  // ↳ Verarbeitet jedes voice aus new[]{wind,rain,birds,steps,tools,buttons…
        {  // ↳ Beginn von Schleife über new[]{wind,rain,birds,steps…
            voice.Stop();  // ↳ Ruft voice.Stop auf
            voice.Stream=null;  // ↳ Setzt voice.Stream auf null
        }  // ↳ Ende von Schleife über new[]{wind,rain,birds,steps…
        foreach(var step in neighbours){step.Stop();step.Stream=null;step.QueueFree();}  // ↳ Verarbeitet jedes step aus neighbours
        neighbours.Clear();  // ↳ Leert neighbours
        bank.Clear();  // ↳ Leert bank
        last=null;  // ↳ Setzt last auf null
    }  // ↳ Ende von Shutdown

    void Sound(AudioStreamPlayer voice,string key,float level,float spread=.07f)  // ↳ Definiert die Aktion Sound
    {  // ↳ Beginn von Sound
        voice.Stream=bank[key];  // ↳ Setzt voice.Stream auf bank[key]
        heard[key]=heard.GetValueOrDefault(key)+1;  // ↳ Setzt heard[key] auf heard.GetValueOrDefault(key)+1
        voice.PitchScale=1+spread*(float)(variation.NextDouble()*2-1);  // ↳ Setzt voice.PitchScale auf 1+spread*(float)(variation.NextDouble(…
        voice.VolumeDb=Mathf.LinearToDb(level);  // ↳ Setzt voice.VolumeDb auf Mathf.LinearToDb(level)
        voice.Play();  // ↳ Ruft voice.Play auf
    }  // ↳ Ende von Sound

    public void Delivery(){if(audible)Sound(tools,"glass",.12f);}  // ↳ Definiert die Aktion Delivery
    public void Morning(){  // ↳ Definiert die Aktion Morning
        if(audible)Sound(buttons,"wake",.105f,0);  // ↳ Ruft Sound auf, falls audible
        // The day's first piece follows the morning chime.
        pause=Math.Min(pause,5);  // ↳ Setzt pause auf den kleineren Wert aus (pause,5)
    }  // ↳ Ende von Morning
    public void Click()  // ↳ Definiert die Aktion Click
    {  // ↳ Beginn von Click
        if(audible) Sound(buttons,"tap",.11f,.045f);  // ↳ Ruft Sound auf, falls audible
    }  // ↳ Ende von Click

    static void Atmosphere(AudioStreamPlayer voice,ref float level,float target,float dt)  // ↳ Definiert die Aktion Atmosphere
    {  // ↳ Beginn von Atmosphere
        level=Mathf.MoveToward(level,target,dt*.070f);  // ↳ Setzt level auf Mathf.MoveToward(level,target,dt*.070f)
        if(level<=0){if(voice.Playing)voice.Stop();return;}  // ↳ Führt den Zweig aus, wenn level<=0
        voice.VolumeDb=Mathf.LinearToDb(level);  // ↳ Setzt voice.VolumeDb auf Mathf.LinearToDb(level)
        if(!voice.Playing)voice.Play();  // ↳ Ruft voice.Play auf, falls !voice.Playing
    }  // ↳ Ende von Atmosphere

    void StreetSounds(Valley v,float dt,bool frozen){  // ↳ Definiert die Aktion StreetSounds
        for(int id=2;id<=5;id++){  // ↳ Wiederholt den Schritt, solange id<=5
            var emitter=neighbours[id-2];  // ↳ Initialisiert emitter mit neighbours[id-2]
            var who=v.S.People[id];  // ↳ Initialisiert who mit v.S.People[id]
            int now=(int)Math.Floor(who.Metres/.64);  // ↳ Initialisiert now mit (int)Math.Floor(who.Metres/.64)
            wait[id]-=dt;  // ↳ Zieht dt von wait[id] ab
            if(frozen||v.Indoors(who)){  // ↳ Führt den Zweig aus, wenn frozen||v.Indoors(who)
                if(emitter.Playing)emitter.Stop();  // ↳ Ruft emitter.Stop auf, falls emitter.Playing
            }else if(now!=stride[id]&&wait[id]<=0){  // ↳ Ende von Bedingung frozen||v.Indoors(who)
                emitter.Position=new Vector3((float)who.X,(float)v.Elevation(who.X,who.Z)+.08f,(float)who.Z);  // ↳ Setzt emitter.Position auf ein neues Objekt vom Typ Vector3
                emitter.Stream=bank[Soundscape.Footing(v,who)];  // ↳ Setzt emitter.Stream auf bank[Soundscape.Footing(v,who)]
                emitter.PitchScale=.924f+id*.028f+(now%2)*.037f;  // ↳ Setzt emitter.PitchScale auf .924f+id*.028f+(now%2)*.037f
                emitter.Play();HeardSteps++;wait[id]=.158f;  // ↳ Ruft emitter.Play auf
            }  // ↳ Ende von Bedingung now!=stride[id]&&wait[id]<=0
            stride[id]=now;  // ↳ Setzt stride[id] auf now
        }  // ↳ Ende von Zählschleife
    }  // ↳ Ende von StreetSounds

    public void UpdateSound(Valley v,float dt,bool frozen,bool enabled,Vector3? listener=null)  // ↳ Definiert die Aktion UpdateSound
    {  // ↳ Beginn von UpdateSound
        if(bank.Count==0)return;  // ↳ Beendet den Aufruf, falls bank.Count==0
        var a=v.Player;  // ↳ Initialisiert a mit v.Player
        UpdateMusic(v,dt,enabled);  // ↳ Ruft UpdateMusic auf
        if(!enabled || last!=v)  // ↳ Führt den Zweig aus, wenn !enabled || last!=v
        {  // ↳ Beginn von Bedingung !enabled || last!=v
            if(audible)  // ↳ Führt den Zweig aus, wenn audible
            {  // ↳ Beginn von Bedingung audible
                SilenceScape();  // ↳ Ruft SilenceScape auf
                foreach(var step in neighbours)step.Stop();  // ↳ Verarbeitet jedes step aus neighbours
                wind.Stop();rain.Stop();steps.Stop();tools.Stop();birds.Stop();buttons.Stop();poultry.Stop();  // ↳ Ruft wind.Stop auf
            }  // ↳ Ende von Bedingung audible
            audible=false;  // ↳ Setzt audible auf false
            last=v;  // ↳ Setzt last auf v
            if(!enabled)return;  // ↳ Beendet den Aufruf, falls !enabled
        }  // ↳ Ende von Bedingung !enabled || last!=v
        if(!audible)  // ↳ Führt den Zweig aus, wenn !audible
        {  // ↳ Beginn von Bedingung !audible
            audible=true; breeze=shower=stepDelay=0;  // ↳ Setzt audible auf true
            nextCall=3+(float)variation.NextDouble()*5;purseKnown=false;scape=null;  // ↳ Setzt nextCall auf 3+(float)variation.NextDouble()*5
            nextCluck=1.6f;  // ↳ Setzt nextCluck auf 1.6f
            for(int id=2;id<=5;id++){stride[id]=(int)Math.Floor(v.S.People[id].Metres/.64);wait[id]=0;}  // ↳ Wiederholt den Schritt, solange id<=5
            foot=(int)Math.Floor(a.Metres/.64);  // ↳ Setzt foot auf (int)Math.Floor(a.Metres/.64)
            phase=a.Work;action=a.Action;  // ↳ Setzt phase auf a.Work
        }  // ↳ Ende von Bedingung !audible
        dt=Math.Clamp(dt,0,.25f);  // ↳ Setzt dt auf den begrenzten Wert aus (dt,0,.25f)
        bool wet=v.F.Weather=="rain";  // ↳ Initialisiert wet mit v.F.Weather=="rain"
        bool day=v.F.Minutes is >= 365 and < 1160;  // ↳ Initialisiert day mit v.F.Minutes is >= 365 and < 1160
        var ear=listener??new Vector3((float)a.X,0,(float)a.Z);  // ↳ Initialisiert ear mit listener oder ersatzweise new Vector3((float)a…
        bool inHall=v.Hall.Indoors(new(Mathf.FloorToInt(ear.X),Mathf.FloorToInt(ear.Z)));  // ↳ Initialisiert inHall mit v.Hall.Indoors(new(Mathf.FloorToInt(ear.X)…
        // Wind, rain and everything that lives in the valley follow the simulation's own account.
        var scene=Listen(v,ear,dt);  // ↳ Initialisiert scene mit Listen(v,ear,dt)
        Atmosphere(wind,ref breeze,frozen?0:WindLevel(scene,inHall,day,wet),dt);  // ↳ Ruft Atmosphere auf
        Atmosphere(rain,ref shower,!frozen&&wet?RainLevel(scene,inHall):0,dt);  // ↳ Ruft Atmosphere auf
        StreetSounds(v,dt,frozen);  // ↳ Ruft StreetSounds auf
        UpdateScape(v,scene,dt,ear,frozen);  // ↳ Ruft UpdateScape auf
        if(frozen)  // ↳ Führt den Zweig aus, wenn frozen
        {  // ↳ Beginn von Bedingung frozen
            if(steps.Playing)steps.Stop();  // ↳ Ruft steps.Stop auf, falls steps.Playing
            if(tools.Playing)tools.Stop();  // ↳ Ruft tools.Stop auf, falls tools.Playing
            if(birds.Playing)birds.Stop();  // ↳ Ruft birds.Stop auf, falls birds.Playing
            if(poultry.Playing)poultry.Stop();  // ↳ Ruft poultry.Stop auf, falls poultry.Playing
            return;  // ↳ Beendet den Aufruf
        }  // ↳ Ende von Bedingung frozen
        // A camera focused elsewhere should not hear the farm at full volume.
        float distance=18;  // ↳ Initialisiert distance mit 18
        if(day)foreach(var group in v.S.Flocks){  // ↳ Führt den Zweig aus, wenn day
            if(group.Birds.Count==0||v.By(group.Id) is not {Kind:"coop"} pen)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls group.Birds.Count==0||v.By(group.Id) is…
            float dx=(float)pen.X-ear.X,dz=(float)pen.Z-ear.Z;  // ↳ Legt dx, dz vom Typ float an
            distance=Math.Min(distance,MathF.Sqrt(dx*dx+dz*dz));  // ↳ Setzt distance auf den kleineren Wert aus (distance,MathF.Sqrt(dx*dx+dz*dz))
        }  // ↳ Ende von Schleife über v.S.Flocks
        if(distance<18){  // ↳ Führt den Zweig aus, wenn distance<18
            float gain=(wet?.075f:.107f)*MathF.Pow(1-distance/18,1.35f);  // ↳ Initialisiert gain mit (wet?.075f:.107f)*MathF.Pow(1-distance/18…
            if((nextCluck-=dt)<=0){  // ↳ Führt den Zweig aus, wenn (nextCluck-=dt)<=0
                Sound(poultry,"cluck",gain,.16f);  // ↳ Ruft Sound auf
                nextCluck=6.5f+(float)variation.NextDouble()*11;  // ↳ Setzt nextCluck auf 6.5f+(float)variation.NextDouble()*11
            }  // ↳ Ende von Bedingung (nextCluck-=dt)<=0
            if(poultry.Playing)poultry.VolumeDb=Mathf.LinearToDb(gain);  // ↳ Setzt poultry.VolumeDb auf Mathf.LinearToDb(gain), falls poultry.Playing
        }else if(poultry.Playing)poultry.Stop();  // ↳ Ende von Bedingung distance<18
        // Each contact is half the animated stride. Don't burst several steps after a long frame.
        int now=(int)Math.Floor(a.Metres/.64);  // ↳ Initialisiert now mit (int)Math.Floor(a.Metres/.64)
        stepDelay-=dt;  // ↳ Zieht dt von stepDelay ab
        if(now!=foot && stepDelay<=0)  // ↳ Führt den Zweig aus, wenn now!=foot && stepDelay<=0
        {  // ↳ Beginn von Bedingung now!=foot && stepDelay<=0
            string ground=Soundscape.Footing(v,a);  // ↳ Initialisiert ground mit Soundscape.Footing(v,a)
            Sound(steps,ground,ground=="snow"?.045f:ground=="puddle"?.055f:.062f,.13f);  // ↳ Ruft Sound auf
            stepDelay=.14f;  // ↳ Setzt stepDelay auf .14f
        }  // ↳ Ende von Bedingung now!=foot && stepDelay<=0
        foot=now;  // ↳ Setzt foot auf now
        string tool=a.Action;  // ↳ Initialisiert tool mit a.Action
        if(tool!=action || a.Work<phase)  // ↳ Führt den Zweig aus, wenn tool!=action || a.Work<phase
        {  // ↳ Beginn von Bedingung tool!=action || a.Work<phase
            if(action is "draw_well" or "purify" or "draw_tank" or "water_sample" or "empty_can" or "water" or "roots" or "fill" or "store" or "hen_water" or "hen_feed" or "cook" && tools.Playing) tools.Stop();  // ↳ Ruft tools.Stop auf, falls action is "draw_well" or "purify" or…
            action=tool;phase=0;  // ↳ Setzt action auf tool
        }  // ↳ Ende von Bedingung tool!=action || a.Work<phase
        double duration=a.Jobs.FirstOrDefault() is {} job?Valley.Length(job):Valley.Duration(tool);  // ↳ Initialisiert duration mit je nach a.Jobs.FirstOrDefault()… entweder Valley.Length(job… oder Valley.Duration…
        bool Hit(double p)=>phase<duration*p && a.Work>=duration*p;  // ↳ Definiert die lokale Funktion Hit
        switch(tool)  // ↳ Wählt den Fall für tool
        {  // ↳ Beginn von Fallunterscheidung für tool
            case "fish_catch" when Hit(.17)||Hit(.82):  // ↳ Ergänzt die Deklaration von Fallunterscheidung für tool
            case "fish_stock" or "fish_give" when Hit(.33):  // ↳ Ergänzt die Deklaration von Fallunterscheidung für tool
                float level=Mathf.Clamp(1-ear.DistanceTo(WorldView.Locate(a))/25,0,1);  // ↳ Initialisiert level mit den begrenzten Wert aus (1-ear.DistanceTo(WorldView.Locate(a))/25…
                if(level>0)Sound(tools,"splash",.146f*level,.1f);  // ↳ Ruft Sound auf, falls level>0
                break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
            case "fish_clean" or "fish_filter" or "fish_skim" when Hit(.32)||Hit(.68):Sound(tools,"leaves",.08f);break;  // ↳ Laub und Uferpflanzen rascheln, auch beim Abschöpfen mit dem Kescher.
            case "fish_feed" when Hit(.21):Sound(tools,"grain",.07f);break;  // ↳ Ergänzt die Deklaration von Fallunterscheidung für tool
            case "take_pack" or "give_back" when Hit(.44):Sound(tools,"grain",.08f);break;  // ↳ Ergänzt die Deklaration von Fallunterscheidung für tool
            case "mount" or "unbolt" when Hit(.28)||Hit(.68):Sound(tools,tool,.15f,.06f);break;  // ↳ Zweimal je Bauschritt: Ansetzen und Festziehen oder Lösen und Abnehmen mit Ratsche.
            case "earth":  // ↳ Behandelt den Wert "earth"
                double cycle=Valley.Duration("hoe");  // ↳ Initialisiert cycle mit Valley.Duration("hoe")
                if(Math.Floor(a.Work/cycle-.24)>Math.Floor(phase/cycle-.24)||  // ↳ Ruft Sound auf, falls Math.Floor(a.Work/cycle-.24)>Math.Floor…
                    Math.Floor(a.Work/cycle-.74)>Math.Floor(phase/cycle-.74))Sound(tools,"earth",.17f,.12f);  // ↳ Verknüpft die Teilausdrücke mit >
                break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
            case "hoe" when Hit(.24)||Hit(.74): Sound(tools,"earth",.17f,.12f);break;  // ↳ Ergänzt die Deklaration von Fallunterscheidung für tool
            case "water" or "roots" or "hen_water" or "empty_can" when Hit(.13)&&v.S.Water.Can>0: Sound(tools,"pour",.134f);break;  // ↳ Ergänzt die Deklaration von Fallunterscheidung für tool
            case "water_sample" when Hit(.27): Sound(tools,"pail",.047f);break;  // ↳ Ergänzt die Deklaration von Fallunterscheidung für tool
            case "fill" or "store" or "draw_well" or "purify" or "draw_tank" when Hit(.12): Sound(tools,"pail",.125f);break;  // ↳ Ergänzt die Deklaration von Fallunterscheidung für tool
            case "feed" when Hit(.3):Sound(tools,"compost",.12f,.08f);break;  // ↳ Düngen: Kompost schöpfen, auf das Beet werfen und rieseln lassen.
            case "weed" when Hit(.3):Sound(tools,"weed",.14f,.1f);break;  // ↳ Jäten: Kraut greifen, mit der Wurzel ziehen und ausschütteln.
            case "uproot" when Hit(.25)||Hit(.62):Sound(tools,"weed",.14f,.1f);break;  // ↳ Pflanzen entfernen klingt wie zweimal Jäten.
            case "sow" when Hit(.36)||Hit(.86):  // ↳ Ergänzt die Deklaration von Fallunterscheidung für tool
            case "harvest" or "save_seed" or "cross" when Hit(.37):  // ↳ Ernte, Saatgut und Kreuzung behalten den Laubton.
                Sound(tools,"leaves",tool=="sow"?.083f:.124f,.13f);break;  // ↳ Ruft Sound auf
            case "hen_feed" or "sift" when Hit(.19): Sound(tools,"grain",.081f);break;  // ↳ Ergänzt die Deklaration von Fallunterscheidung für tool
            case "hen_give" or "hen_hen" or "hen_rooster" or "hen_care" when Hit(.33):  // ↳ Ergänzt die Deklaration von Fallunterscheidung für tool
                Sound(tools,"leaves",.059f);break;  // ↳ Ruft Sound auf
            case "hen_collect" or "hen_breed" when Hit(.67): Sound(tools,"basket",.07f);break;  // ↳ Ergänzt die Deklaration von Fallunterscheidung für tool
            case "cook" or "blend" when Hit(.2)||Hit(.64): Sound(tools,"stir",.092f,.1f);break;  // ↳ Ergänzt die Deklaration von Fallunterscheidung für tool
            case "jar" when Hit(.39): Sound(tools,"glass",.071f);break;  // ↳ Ergänzt die Deklaration von Fallunterscheidung für tool
            case "switch_site" when Hit(.58):Sound(tools,"tap",.14f);break;  // ↳ Ergänzt die Deklaration von Fallunterscheidung für tool
            case "collect_goods" or "receive_goods" or "packrun" or "unload" or "recall" when Hit(.42):  // ↳ Ergänzt die Deklaration von Fallunterscheidung für tool
                float handling=Mathf.Clamp(1-ear.DistanceTo(WorldView.Locate(a))/25,0,1);  // ↳ Initialisiert handling mit den begrenzten Wert aus (1-ear.DistanceTo(WorldView.Locate(a))/25…
                if(handling>0)Sound(tools,"basket",.088f*handling);break;  // ↳ Ruft Sound auf, falls handling>0
            case "mow" when Hit(.2)||Hit(.58):Sound(tools,"scythe",.11f,.1f);break;  // ↳ Ergänzt die Deklaration von Fallunterscheidung für tool
            case "prune" when Hit(.22)||Hit(.5)||Hit(.78):Sound(tools,"snip",.1f,.09f);break;  // ↳ Ergänzt die Deklaration von Fallunterscheidung für tool
            case "nurse" when Hit(.3)||Hit(.7):Sound(tools,"leaves",.07f,.13f);break;  // ↳ Ergänzt die Deklaration von Fallunterscheidung für tool
            case "pick" when Hit(.25)||Hit(.6):Sound(tools,"leaves",.08f,.13f);break;  // ↳ Ergänzt die Deklaration von Fallunterscheidung für tool
            case "pick" when Hit(.88):Sound(tools,"basket",.07f);break;  // ↳ Ergänzt die Deklaration von Fallunterscheidung für tool
            case "plant" when Hit(.2)||Hit(.5):Sound(tools,"earth",.15f,.12f);break;  // ↳ Ergänzt die Deklaration von Fallunterscheidung für tool
            case "plant" when Hit(.82):Sound(tools,"leaves",.07f);break;  // ↳ Ergänzt die Deklaration von Fallunterscheidung für tool
            case "load" or "deliver" or "return" when Hit(.42):Sound(tools,"basket",.085f);break;  // ↳ Ergänzt die Deklaration von Fallunterscheidung für tool
            case "meal" or "snack" or "drink" when Hit(.35):Sound(tools,"clink",.08f,.05f);break;  // ↳ Ergänzt die Deklaration von Fallunterscheidung für tool
            case "sell" or "handout" when Hit(.48):  // ↳ Ergänzt die Deklaration von Fallunterscheidung für tool
                if(Valley.Content.Recipe(a.Jobs[0].K)) Sound(tools,"glass",.07f);  // ↳ Ruft Sound auf, falls Valley.Content.Recipe(a.Jobs[0].K)
                else Sound(tools,"basket",.103f);  // ↳ Führt den Alternativzweig aus
                break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
        }  // ↳ Ende von Fallunterscheidung für tool
        phase=a.Work;  // ↳ Setzt phase auf a.Work
    }  // ↳ Ende von UpdateSound

    // Every sample is generated locally. A short equal-power overlap blends the two ends of a loop.
    void Make(string key,float seconds,bool loop=false)  // ↳ Definiert die Aktion Make
    {  // ↳ Beginn von Make
        int count=(int)(seconds*Rate), overlap=loop?Rate/2:0;  // ↳ Legt count, overlap vom Typ int an
        bool bird=key is "lark" or "finch";  // ↳ Initialisiert bird mit key is "lark" or "finch"
        int channels=loop||bird?2:1;  // ↳ Initialisiert channels mit je nach loop||bird entweder 2 oder 1
        var pcm=new float[count*channels];  // ↳ Initialisiert pcm mit new float[count*channels]
        for(int ch=0;ch<channels;ch++)  // ↳ Wiederholt den Schritt, solange ch<channels
        {  // ↳ Beginn von Zählschleife
            var r=new Random(429+bank.Count*79+ch*317);  // ↳ Initialisiert r mit ein neues Objekt vom Typ Random
            float Noise()=>(float)r.NextDouble()*2-1;  // ↳ Definiert die lokale Funktion Noise
            var wave=new float[count+overlap];  // ↳ Initialisiert wave mit new float[count+overlap]
            float high=0,mid=0,low=0,rumble=0;  // ↳ Legt high, mid, low, rumble vom Typ float an
            for(int i=0;i<wave.Length;i++)  // ↳ Wiederholt den Schritt, solange i<wave.Length
            {  // ↳ Beginn von Zählschleife
                float t=(float)i/Rate;  // ↳ Initialisiert t mit (float)i/Rate
                float white=Noise();  // ↳ Initialisiert white mit Noise()
                high+=(white-high)*.69f;mid+=(white-mid)*.23f;  // ↳ Ergänzt high um (white-high)*.69f
                low+=(white-low)*.057f;rumble+=(white-rumble)*.012f;  // ↳ Ergänzt low um (white-low)*.057f
                float air=low-rumble, grit=high-mid;  // ↳ Legt air, grit vom Typ float an
                wave[i]=key switch  // ↳ Setzt wave[i] auf den passenden Fall für key
                {  // ↳ Beginn von Zählschleife
                    "wind" => (air+.095f*grit)*(.68f+.16f*MathF.Sin(1.37f*t+ch*.2f)+.12f*MathF.Sin(2.1f*t)),  // ↳ Für "wind" gilt (air+.095f*grit)*(.68f+.16f*MathF.Sin(1…
                    "rain" => .21f*(high-low)+.16f*air,  // ↳ Für "rain" gilt .21f*(high-low)+.16f*air
                    "splash" => (.83f*air+.31f*mid+.18f*grit)*MathF.Exp(-10*t),  // ↳ Für "splash" gilt (.83f*air+.31f*mid+.18f*grit)*MathF.Exp…
                    "pour" or "pail" => (.20f*(high-low)+.23f*air)*(.67f+.25f*MathF.Sin(t*19)),  // ↳ Für "pour" or "pail" gilt (.20f*(high-low)+.23f*air)*(.67f+…
                    "leaves" => (grit+.29f*air)*(.60f+.30f*MathF.Sin(48*t))*(1-i/(float)count),  // ↳ Für "leaves" gilt (grit+.29f*air)*(.60f+.30f*MathF.Sin(48*t)…
                    "grain" => (.25f*air+grit)*(.6f-.3f*MathF.Cos(37*t))*(1-i/(float)count),  // ↳ Für "grain" gilt (.25f*air+grit)*(.6f-.3f*MathF.Cos(37*t))*…
                    "stir" => (.49f*air+.13f*grit)*MathF.Sin(MathF.PI*t/seconds),  // ↳ Für "stir" gilt (.49f*air+.13f*grit)*MathF.Sin(MathF…
                    "paving" => (.51f*air+.23f*(mid-low)+.14f*grit)*MathF.Exp(-36*t),  // ↳ Für "paving" gilt (.51f*air+.23f*(mid-low)+.14f*grit)*MathF…
                    "glass" => .21f*grit*MathF.Exp(-180*t),  // ↳ Für "glass" gilt .21f*grit*MathF.Exp(-180*t)
                    "tap" => (.20f*grit+.65f*air)*MathF.Exp(-92*t),  // ↳ Für "tap" gilt (.20f*grit+.65f*air)*MathF.Exp(-92*t)
                    "basket" or "earth" or "grass" or "gravel" =>  // ↳ Für "basket" or "earth" or… gilt (air+.21f*(mid-low)+(key=="gravel"?.24f:…
                        (air+.21f*(mid-low)+(key=="gravel"?.24f:.044f)*grit)*MathF.Exp(-18*t),  // ↳ Verknüpft die Teilausdrücke mit *
                    _=>0  // ↳ Für _ gilt 0
                };  // ↳ Ende von Zählschleife
            }  // ↳ Ende von Zählschleife
            // Damped, rising splash resonances and brief downward sweeps through wood or soil.
            void Pulse(float start,float length,float f0,float f1,float gain)  // ↳ Definiert die lokale Funktion Pulse
            {  // ↳ Beginn von Pulse
                int first=(int)(start*Rate), frames=(int)(length*Rate);  // ↳ Legt first, frames vom Typ int an
                float phi=0;  // ↳ Initialisiert phi mit 0
                for(int i=0;i<frames&&i+first<wave.Length;i++)  // ↳ Wiederholt den Schritt, solange i<frames&&i+first<wave.Length
                {  // ↳ Beginn von Zählschleife
                    float u=(float)i/frames;  // ↳ Initialisiert u mit (float)i/frames
                    phi+=MathF.Tau*(f0+(f1-f0)*u)/Rate;  // ↳ Ergänzt phi um MathF.Tau*(f0+(f1-f0)*u)/Rate
                    wave[i+first]+=gain*MathF.Sin(phi)*MathF.Min(1,u*19)*MathF.Exp(-7*u);  // ↳ Ergänzt wave[i+first] um gain*MathF.Sin(phi)*MathF.Min…
                }  // ↳ Ende von Zählschleife
            }  // ↳ Ende von Pulse
            if(key=="splash"){  // ↳ Führt den Zweig aus, wenn key=="splash"
                for(int n=0;n<27;n++){  // ↳ Wiederholt den Schritt, solange n<27
                    float a=.04f+r.NextSingle()*.45f;  // ↳ Initialisiert a mit .04f+r.NextSingle()*.45f
                    float hz=310+Noise()*140;  // ↳ Initialisiert hz mit 310+Noise()*140
                    Pulse(a,.08f,hz,hz*2.6f,.19f*(1-a*1.9f));  // ↳ Ruft Pulse auf
                }  // ↳ Ende von Zählschleife
            }  // ↳ Ende von Bedingung key=="splash"
            if(key is "rain" or "pour" or "pail")  // ↳ Führt den Zweig aus, wenn key is "rain" or "pour" or "pail"
            {  // ↳ Beginn von Bedingung key is "rain" or "pour" or…
                int perSecond=key=="rain"?26:key=="pour"?88:42;  // ↳ Initialisiert perSecond mit je nach key=="rain" entweder 26 oder key=="pour"?88:42
                for(int n=0;n<perSecond*seconds;n++)  // ↳ Wiederholt den Schritt, solange n<perSecond*seconds
                {  // ↳ Beginn von Zählschleife
                    float start=(float)r.NextDouble()*seconds;  // ↳ Initialisiert start mit (float)r.NextDouble()*seconds
                    float hz=(key=="pail"?415:1300)*(1.15f+.60f*Noise());  // ↳ Initialisiert hz mit (key=="pail"?415:1300)*(1.15f+.60f*Noise()…
                    Pulse(start,.035f+.018f*Noise(),hz,hz*1.76f,.19f+.085f*Noise());  // ↳ Ruft Pulse auf
                }  // ↳ Ende von Zählschleife
            }  // ↳ Ende von Bedingung key is "rain" or "pour" or…
            if(bird)  // ↳ Führt den Zweig aus, wenn bird
            {  // ↳ Beginn von Bedingung bird
                // Short irregular trills, interleaved silences and changing direction.
                bool lark=key=="lark";  // ↳ Initialisiert lark mit key=="lark"
                float gain=(ch==0)==lark?.69f:1;  // ↳ Initialisiert gain mit je nach (ch==0)==lark entweder .69f oder 1
                void Trill(float at,float length,float from,float to,float loudness)  // ↳ Definiert die lokale Funktion Trill
                {  // ↳ Beginn von Trill
                    float phi=0;  // ↳ Initialisiert phi mit 0
                    for(int i=0;i<length*Rate;i++)  // ↳ Wiederholt den Schritt, solange i<length*Rate
                    {  // ↳ Beginn von Zählschleife
                        float t=i/(float)Rate, u=t/length;  // ↳ Legt t, u vom Typ float an
                        float hz=from+(to-from)*u+130*MathF.Sin(65*t)+90*MathF.Sin(11*u);  // ↳ Initialisiert hz mit from+(to-from)*u+130*MathF.Sin(65*t)…
                        phi+=MathF.Tau*hz/Rate;  // ↳ Ergänzt phi um MathF.Tau*hz/Rate
                        float env=MathF.Sin(MathF.PI*u);  // ↳ Initialisiert env mit MathF.Sin(MathF.PI*u)
                        wave[(int)(at*Rate)+i]+=gain*loudness*env*env*(MathF.Sin(phi)+.085f*MathF.Sin(2*phi));  // ↳ Ergänzt wave[(int)(at*Rate)+i] um gain*loudness*env*env*(MathF…
                    }  // ↳ Ende von Zählschleife
                }  // ↳ Ende von Trill
                if(lark){Trill(.04f,.22f,1740,2460,.76f);Trill(.30f,.14f,2460,1810,.83f);  // ↳ Führt den Zweig aus, wenn lark
                    Trill(.62f,.22f,2060,2740,.65f);Trill(.90f,.15f,1890,1660,.32f);}  // ↳ Ruft Trill auf
                else{Trill(.05f,.17f,2650,1840,.74f);Trill(.27f,.10f,2880,1920,.87f);Trill(.45f,.13f,2700,2100,.56f);}  // ↳ Führt den Alternativzweig aus
            }  // ↳ Ende von Bedingung bird
            if(key is "grass" or "earth" or "gravel")  // ↳ Ruft Pulse auf, falls key is "grass" or "earth" or "gravel"
                Pulse(.001f,.14f,key=="earth"?164:116,49,key=="earth"?.48f:.28f);  // ↳ Ruft Pulse auf
            if(key=="cluck"){  // ↳ Führt den Zweig aus, wenn key=="cluck"
                // Brief, uneven throat pulses with a descending voiced portion.
                void Call(float start,float length,float pitch,float gain){  // ↳ Definiert die lokale Funktion Call
                    float phi=0;  // ↳ Initialisiert phi mit 0
                    for(int i=0;i<length*Rate;i++){  // ↳ Wiederholt den Schritt, solange i<length*Rate
                        float u=i/(length*Rate);  // ↳ Initialisiert u mit i/(length*Rate)
                        float freq=pitch*(.89f+.35f*MathF.Sin(MathF.PI*MathF.Sqrt(u))-.21f*u);  // ↳ Initialisiert freq mit pitch*(.89f+.35f*MathF.Sin(MathF.PI*MathF…
                        phi+=MathF.Tau*(freq+Noise()*11)/Rate;  // ↳ Ergänzt phi um MathF.Tau*(freq+Noise()*11…
                        float env=MathF.Min(1,u*19)*MathF.Pow(1-u,1.55f);  // ↳ Initialisiert env mit MathF.Min(1,u*19)*MathF.Pow(1-u,1.55f)
                        float voiced=.47f*MathF.Sin(phi)+.61f*MathF.Sin(2*phi)+.24f*MathF.Sin(3*phi);  // ↳ Initialisiert voiced mit .47f*MathF.Sin(phi)+.61f*MathF.Sin(2*phi)+…
                        wave[(int)(start*Rate)+i]+=gain*env*(voiced+.09f*Noise());  // ↳ Ergänzt wave[(int)(start*Rate)+i] um gain*env*(voiced+.09f*Noise())
                    }  // ↳ Ende von Zählschleife
                }  // ↳ Ende von Call
                Call(.012f,.167f,465,.65f);Call(.219f,.191f,422,.85f);Call(.501f,.14f,388,.41f);  // ↳ Ruft Call auf
            }  // ↳ Ende von Bedingung key=="cluck"
            if(key=="stir"){  // ↳ Führt den Zweig aus, wenn key=="stir"
                Pulse(.05f,.19f,377,296,.32f);Pulse(.147f,.09f,725,644,.11f);  // ↳ Ruft Pulse auf
            }  // ↳ Ende von Bedingung key=="stir"
            if(key=="grain")  // ↳ Führt den Zweig aus, wenn key=="grain"
                for(int n=0;n<106;n++){  // ↳ Wiederholt den Schritt, solange n<106
                    float at=.02f+(float)r.NextDouble()*.46f;  // ↳ Initialisiert at mit .02f+(float)r.NextDouble()*.46f
                    Pulse(at,.012f,1900+Noise()*780,770,.31f*(1-at));  // ↳ Ruft Pulse auf
                }  // ↳ Ende von Zählschleife
            if(key=="glass"){  // ↳ Führt den Zweig aus, wenn key=="glass"
                foreach(float t in new[]{.003f,.093f}){  // ↳ Verarbeitet jedes t aus new[]{.003f,.093f}
                    float tone=t<.02f?1:.94f;  // ↳ Initialisiert tone mit je nach t<.02f entweder 1 oder .94f
                    Pulse(t,.31f,1383*tone,1383*tone,.42f);  // ↳ Ruft Pulse auf
                    Pulse(t,.265f,2361*tone,2361*tone,.24f);  // ↳ Ruft Pulse auf
                    Pulse(t,.21f,3693*tone,3693*tone,.10f);  // ↳ Ruft Pulse auf
                }  // ↳ Ende von Schleife über new[]{.003f,.093f}
            }  // ↳ Ende von Bedingung key=="glass"
            if(key=="basket"){Pulse(.001f,.185f,256,181,.24f);Pulse(.042f,.13f,179,164,.16f);}  // ↳ Führt den Zweig aus, wenn key=="basket"
            if(key=="paving"){Pulse(0,.084f,193,113,.224f);Pulse(.052f,.119f,277,125,.077f);}  // ↳ Führt den Zweig aus, wenn key=="paving"
            if(key=="wake"){  // ↳ Führt den Zweig aus, wenn key=="wake"
                Pulse(0,.78f,523.25f,523.25f,.31f);  // ↳ Ruft Pulse auf
                Pulse(.16f,.82f,659.26f,659.26f,.26f);  // ↳ Ruft Pulse auf
                Pulse(.32f,.92f,783.99f,783.99f,.22f);  // ↳ Ruft Pulse auf
            }  // ↳ Ende von Bedingung key=="wake"
            if(key=="tap"){Pulse(0,.05f,645,435,.15f);Pulse(.008f,.04f,370,296,.095f);}  // ↳ Führt den Zweig aus, wenn key=="tap"
            for(int i=0;i<count;i++)  // ↳ Wiederholt den Schritt, solange i<count
            {  // ↳ Beginn von Zählschleife
                float x=wave[i];  // ↳ Initialisiert x mit wave[i]
                if(loop&&i<overlap)  // ↳ Führt den Zweig aus, wenn loop&&i<overlap
                {  // ↳ Beginn von Bedingung loop&&i<overlap
                    float angle=MathF.PI*.5f*i/overlap;  // ↳ Initialisiert angle mit MathF.PI*.5f*i/overlap
                    x=x*MathF.Sin(angle)+wave[count+i]*MathF.Cos(angle);  // ↳ Setzt x auf x*MathF.Sin(angle)+wave[count+i]*MathF.Cos…
                }  // ↳ Ende von Bedingung loop&&i<overlap
                if(!loop)  // ↳ Führt den Zweig aus, wenn !loop
                {  // ↳ Beginn von Bedingung !loop
                    int fade=key is "pour" or "pail"?Rate/13:Rate/600;  // ↳ Initialisiert fade mit je nach key is "pour" or "pail" entweder Rate/13 oder Rate/600
                    x*=Math.Min(1f,(float)i/fade)*Math.Min(1f,(count-1-i)/(8f*fade));  // ↳ Multipliziert x mit Math.Min(1f,(float)i/fade…
                }  // ↳ Ende von Bedingung !loop
                pcm[i*channels+ch]=x;  // ↳ Setzt pcm[i*channels+ch] auf x
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Zählschleife
        float peak=0;  // ↳ Initialisiert peak mit 0
        foreach(float sample in pcm)peak=Math.Max(peak,MathF.Abs(sample));  // ↳ Verarbeitet jedes sample aus pcm
        var bytes=new byte[pcm.Length*2];  // ↳ Initialisiert bytes mit new byte[pcm.Length*2]
        float amplitude=24576/Math.Max(.0001f,peak);  // ↳ Initialisiert amplitude mit 24576/Math.Max(.0001f,peak)
        for(int i=0;i<pcm.Length;i++)  // ↳ Wiederholt den Schritt, solange i<pcm.Length
            System.Buffers.Binary.BinaryPrimitives.WriteInt16LittleEndian(bytes.AsSpan(i*2), (short)(pcm[i]*amplitude));  // ↳ Ruft WriteInt16LittleEndian auf
        bank.Add(key,new AudioStreamWav{  // ↳ Ergänzt key in bank
            Format=AudioStreamWav.FormatEnum.Format16Bits,MixRate=Rate,Stereo=channels==2,Data=bytes,  // ↳ Setzt Format auf AudioStreamWav.FormatEnum.Format16Bits
            LoopMode=loop?AudioStreamWav.LoopModeEnum.Forward:AudioStreamWav.LoopModeEnum.Disabled,LoopEnd=count  // ↳ Setzt LoopMode auf je nach loop entweder AudioStreamWav… oder AudioStreamWav…
        });  // ↳ Ende von Anfangswerte
    }  // ↳ Ende von Make
}  // ↳ Ende von FarmAudio
