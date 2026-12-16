using Godot;

namespace Tal;

// Game check for music, ambience, work and signal sounds: `--tal-check --tal-klang`.
// It runs without a sound card. It checks what is started, where and how loud, and measures at the mixer
// that a placed source keeps its high tones.
// How it sounds to a person stays a matter of listening.
public partial class Main
{
    IEnumerable<int> SoundChecks()
    {
        phase="Klang";
        LoadWorld(Example());yield return 0;yield return 0;
        Must(Audio.Clips==19+Foley.Keys.Count(),"Klangvorrat");
        int Bus(string name)=>AudioServer.GetBusIndex(name);
        foreach(string name in new[]{FarmAudio.MusicBus,FarmAudio.NatureBus,FarmAudio.WorkBus,FarmAudio.SignalBus})
            Must(Bus(name)>0&&AudioServer.GetBusSend(Bus(name))=="Master","Mischpult "+name);

        // Loudness and switches in the game menu.
        var mix=Audio.Mix;
        Open("");yield return 0;
        Hit("Menü");yield return 0;
        byte[] before=ValleyStore.Encode(V);
        Hit("Ton und Musik");yield return 0;yield return 0;
        Must(Panel=="options","Tonfenster im Menü");
        Ui.Widget<HSlider>("sound.tunes").Value=40;yield return 0;
        Must(mix.Music==40&&Mathf.Abs(AudioServer.GetBusVolumeDb(Bus(FarmAudio.MusicBus))-SoundMix.Decibel(40,70))<.01f,"Musikregler");
        // The valley is paused in the menu. Each slider plays an example of its group, at most a few per second.
        Audio.UpdateSound(V,.1f,true,true);
        int examples=Audio.Previews;
        foreach(var (id,group,value) in new[]{("sound.nature","nature",100),("sound.work","work",35),("sound.signals","signals",0)}){
            Ui.Widget<HSlider>(id).Value=value;
            Ui.Widget<HSlider>(id).Value=value==0?5:value-5;
            Ui.Widget<HSlider>(id).Value=value;
            Must(Audio.Previewed==group&&Audio.Previews==++examples,"Ein Hörbeispiel je Zug "+group);
            Audio.UpdateSound(V,.2f,true,true);Audio.UpdateSound(V,.2f,true,true);
            yield return 0;
        }
        Must(mix.Nature==100&&mix.Work==35&&mix.Signals==0&&AudioServer.GetBusVolumeDb(Bus(FarmAudio.NatureBus))>6&&
            AudioServer.GetBusVolumeDb(Bus(FarmAudio.WorkBus))<-11&&AudioServer.IsBusMute(Bus(FarmAudio.SignalBus)),"Gruppenregler");
        Ui.Widget<HSlider>("sound.all").Value=50;yield return 0;
        Must(mix.All==50&&Mathf.Abs(AudioServer.GetBusVolumeDb(0)-SoundMix.Decibel(50,100))<.01f,"Gesamtregler");
        Ui.Widget<CheckButton>("sound.music").ButtonPressed=false;yield return 0;
        Must(!mix.Tunes,"Musikschalter");
        Ui.Widget<CheckButton>("sound.on").ButtonPressed=false;yield return 0;
        Must(!Sound,"Tonschalter");
        var file=new ConfigFile();
        mix.Store(file);
        var copy=new SoundMix();
        copy.Load(file);
        Must(copy.All==50&&copy.Music==40&&copy.Nature==100&&copy.Work==35&&copy.Signals==0&&!copy.Tunes,"Auswahl speichern");
        file.SetValue("Ton","musik",250);file.SetValue("Ton","arbeit",-4);
        copy.Load(file);
        Must(copy.Music==100&&copy.Work==0,"Grenzen der Auswahl");
        Hit("Standardwerte");yield return 0;yield return 0;
        Must(Sound&&mix.Tunes&&mix.All==100&&mix.Music==70&&mix.Nature==70&&mix.Work==70&&mix.Signals==70&&
            Mathf.Abs(AudioServer.GetBusVolumeDb(0))<.01f&&Mathf.Abs(AudioServer.GetBusVolumeDb(Bus(FarmAudio.MusicBus)))<.01f&&
            !AudioServer.IsBusMute(Bus(FarmAudio.SignalBus))&&Ui.Widget<CheckButton>("sound.on").ButtonPressed&&
            Ui.Widget<CheckButton>("sound.music").ButtonPressed&&Ui.Widget<HSlider>("sound.all").Value==100&&
            new[]{"sound.tunes","sound.nature","sound.work","sound.signals"}.All(id=>Ui.Widget<HSlider>(id).Value==70),"Standardwerte");
        Hit("Zurück");yield return 0;
        Hit("Ton und Musik");yield return 0;
        Hit("Weiterspielen");
        Must(Panel==""&&before.AsSpan().SequenceEqual(ValleyStore.Encode(V)),"Hof unverändert");
        yield return 0;
        // The farm search finds the window by a word a player would type.
        KeyPress(Key.F,true);yield return 0;
        var search=Ui.Widget<LineEdit>("global");
        search.GrabFocus();search.Text="Lautst";
        search.EmitSignal(LineEdit.SignalName.TextChanged,search.Text);
        foreach(var f in Hold(8))yield return f;
        Must(Panel=="find","Hofsuche offen");
        Hit("Treffer Ton und Musik");yield return 0;yield return 0;
        Must(Panel=="options"&&Ui.HasAction("Standardwerte"),"Suche führt zum Tonfenster");
        Hit("Weiterspielen");yield return 0;
        Must(Panel==""&&before.AsSpan().SequenceEqual(ValleyStore.Encode(V)),"Hof nach der Suche unverändert");
        GD.Print("OK TONREGLER · Gesamt, Musik, Umgebung, Arbeit und Hinweise, Hörbeispiel je Gruppe, Musik- und Tonschalter, Standardwerte, Auswahl gespeichert und begrenzt, Hofsuche, Hof unverändert");

        // From here on the check sets season, hour and weather itself and listens at chosen places.
        void Moment(int season,double hour,string weather,int date=4){
            V.F.Calendar=season*V.F.Options.Length+date-1;V.F.Day=V.F.Calendar+1;V.F.Minutes=hour*60;V.F.Weather=weather;
        }
        Site One(string kind)=>V.S.Sites.First(site=>site.Kind==kind);
        Vector3 home=WorldView.Locate(V.Home),pond=WorldView.Locate(One("pond")),ear=pond;
        void Hear(float seconds,bool frozen=false,bool on=true){for(float t=0;t<seconds;t+=.1f)Audio.UpdateSound(V,.1f,frozen,on,ear);}

        Moment(1,22.5,"sun");Hear(8);
        Must(Audio.Sounding("crickets")&&Audio.Sounding("frogs")&&Audio.Level("frogs")>.03f&&!Audio.Sounding("pane")&&
            Audio.Heard!.Daylight<.05f,"Sommernacht am Teich");
        float bank=Audio.Level("frogs");
        ear=pond+new Vector3(-20,0,14);Hear(6);
        Must(Audio.Level("frogs")<bank*.5f,"Leiser mit Abstand");

        ear=pond;Hear(6);
        int calls=Audio.HeardCalls;
        Hear(5,frozen:true);
        Must(!Audio.Sounding("frogs")&&!Audio.Sounding("crickets")&&Audio.HeardCalls==calls,"Ruhe bei Pause");
        Hear(6);
        Must(Audio.Sounding("frogs")&&Audio.Sounding("crickets"),"Weiter nach der Pause");
        Hear(.2f,on:false);
        int signals=Audio.HeardSignals;
        Audio.Signal("notice");
        Must(!Audio.Sounding("frogs")&&!Audio.Sounding("crickets")&&Audio.HeardSignals==signals,"Stumm");

        Moment(0,12,"rain");ear=WorldView.Locate(One("glass"));Hear(8);
        Must(Audio.Sounding("pane")&&Audio.Sounding("drip")&&!Audio.Sounding("crickets")&&!Audio.Sounding("bees")&&Audio.Heard!.Rain>.3f,
            "Regen am Gewächshaus");
        var roof=ear;
        ear=WorldView.Locate(One("pump"));Hear(6);
        Must(Audio.Sounding("barrel")&&Audio.Level("barrel")>.02f,"Regen läuft in die Tonne");
        ear=roof;Hear(2);
        Moment(0,12,"sun");Hear(4);
        Must(!Audio.Sounding("pane")&&!Audio.Sounding("barrel")&&Audio.Sounding("drip"),"Dachrinne tropft nach");
        ear=WorldView.Locate(One("border"));Hear(6);
        Must(Audio.Sounding("bees")&&Audio.Level("bees")>.03f,"Bienen an der Blumenrabatte");

        // Calls are drawn by chance at the rates of the model. Five minutes each give a clear difference.
        string[] birds=["tit","chiff","blackbird","sparrow","finch","lark","cuckoo","pigeon","robin","crow"];
        Moment(0,6,"sun");ear=home;
        var earlier=birds.ToDictionary(key=>key,Audio.Count);
        calls=Audio.HeardCalls;Hear(300);
        int dawn=Audio.HeardCalls-calls;
        int kinds=birds.Count(key=>Audio.Count(key)>earlier[key]);
        int summerOnly=Audio.Count("chiff")+Audio.Count("cuckoo")+Audio.Count("lark");
        Moment(3,12,"snow");calls=Audio.HeardCalls;Hear(300);
        int winter=Audio.HeardCalls-calls;
        Must(dawn>=15&&kinds>=4&&winter*2<dawn&&summerOnly>0&&Audio.Count("chiff")+Audio.Count("cuckoo")+Audio.Count("lark")==summerOnly,
            $"Morgenchor und Winterstille {dawn}/{kinds}/{winter}");

        int stormy=Enumerable.Range(1,90).First(day=>Wind.At(V.S.Seed,day,"rain",12).Gust>14);
        V.F.Day=stormy;V.F.Calendar=stormy-1;V.F.Minutes=720;V.F.Weather="rain";
        int thunder=Audio.HeardThunder;Hear(70);
        Must(Audio.Heard!.Storm>.4f&&Audio.HeardThunder>thunder,"Donner im Gewitter");
        Moment(1,12,"sun");thunder=Audio.HeardThunder;Hear(70);
        Must(Audio.HeardThunder==thunder&&Audio.Heard!.Storm==0,"Kein Donner bei Sonne");
        // Nobody listens in a check run, so the mixer is asked what a place hands over.
        float[] arrived=new float[2];
        foreach(int f in PlacedTones(arrived))yield return f;
        Must(Mathf.Abs(arrived[0])<1&&Mathf.Abs(arrived[1])<1,$"Orte erreichen das Mischpult unverfälscht {arrived[0]:0.0}/{arrived[1]:0.0} dB");
        var spots=Audio.GetChildren().OfType<AudioStreamPlayer3D>().Where(spot=>!spot.Name.ToString().StartsWith("Dorfweg",StringComparison.Ordinal)).ToArray();
        Must(spots.Length==13&&spots.All(spot=>spot.AttenuationFilterDb==0&&spot.AttenuationFilterCutoffHz>=20500&&
            spot.AttenuationModel==AudioStreamPlayer3D.AttenuationModelEnum.Disabled),"Alle Orte und Rufe ohne Entfernungsfilter");
        GD.Print($"OK KLANGKULISSE · Sommernacht am Teich, Abstand, Regen am Gewächshaus und in der Regentonne, Bienen, {dawn} Rufe von {kinds} Vogelarten im Morgenchor gegen {winter} am verschneiten Wintermittag, Donner nur im Gewitter, Pause und Stummschaltung, tiefer und hoher Ton eines Ortes am Mischpult gemessen ({arrived[0]:+0.0;-0.0;0.0} und {arrived[1]:+0.0;-0.0;0.0} dB zum Soll)");

        // Work and signals.
        signals=Audio.HeardSignals;
        // Every kind of notice has a tone that exists: refusal, warning, discovery and distinction, plain news.
        Must(Tone(BulletinKind.Warning,true)=="deny"&&Tone(BulletinKind.Warning)=="warn"&&Tone(BulletinKind.Discovery)=="done"&&
            Tone(BulletinKind.Honour)=="done"&&Tone(BulletinKind.Farm)=="notice"&&
            Enum.GetValues<BulletinKind>().All(kind=>Audio.Knows(Tone(kind))&&Audio.Knows(Tone(kind,true))),"Ton je Meldungsart");
        foreach(string key in new[]{"notice","warn","deny","done"})Audio.Signal(key);
        Must(Audio.HeardSignals==signals+4,"Hinweistöne");
        int coins=Audio.Count("coin");
        V.F.Money+=3;Hear(.2f);
        Must(Audio.Count("coin")==coins+1,"Münze bei Einnahme");
        V.F.Money-=3;Hear(2);
        Must(Audio.Count("coin")==coins+1,"Keine Münze bei Ausgabe");
        Moment(1,10,"sun");
        Cell? meadow=null;
        for(int z=-36;z<36&&meadow==null;z++)
            for(int x=-36;x<36;x++)
                if(V.CanTend("mow",new(x,z)).Ok){meadow=new(x,z);break;}
        Must(meadow!=null&&V.Order("mow",meadow.Value).Ok,"Mähauftrag");
        for(int i=0;i<6000&&V.Busy;i++){
            V.Advance(.1);
            ear=WorldView.Locate(V.Player);Hear(.1f);
        }
        Must(!V.Busy&&Audio.Count("scythe")>=2,"Sense beim Mähen");
        GD.Print($"OK ARBEITSTON · {Audio.Count("scythe")} Sensenschwünge beim Mähen, Münze bei Einnahme, vier Hinweistöne, Ton je Meldungsart");

        // Music: nothing plays unasked in a check run. With the schedule switched on, the piece of the moment is rendered and played.
        Moment(0,10,"sun");ear=home;Hear(40);
        Must(Audio.Played==0&&!Audio.Composing&&Audio.NowPlaying=="","Keine Musik ohne Auftrag im Prüflauf");
        var expected=new[]{(Season:0,Hour:10.0,Sky:"sun",Calm:false),(Season:2,Hour:21.0,Sky:"mist",Calm:true)};
        var titles=new List<string>();
        foreach(var scene in expected){
            Moment(scene.Season,scene.Hour,scene.Sky);
            Audio.Unattended=false;
            Hear(16);
            Must(Audio.Composing||Audio.NowPlaying!="","Stück wird vorbereitet");
            var clock=System.Diagnostics.Stopwatch.StartNew();
            while(Audio.NowPlaying==""&&clock.Elapsed.TotalSeconds<60){OS.DelayMsec(25);Audio.UpdateSound(V,.02f,true,true,ear);yield return 0;}
            var piece=Songbook.Choose(scene.Season,scene.Calm);
            Must(Audio.NowPlaying==piece.Title&&Mathf.Abs(Audio.MusicSeconds-(float)(Songbook.Seconds(piece)+6.5))<.2f,"Stück zur Stunde "+piece.Title);
            titles.Add(piece.Title);
            Audio.Away=true;Hear(3,frozen:true);yield return 0;yield return 0;
            Must(Audio.NowPlaying==piece.Title&&!Audio.MusicSounding&&!Audio.Composing,"Musik wartet im Hintergrund");
            Audio.Away=false;Hear(.2f,frozen:true);yield return 0;yield return 0;
            Must(Audio.NowPlaying==piece.Title&&Audio.MusicSounding,"Musik läuft nach der Rückkehr weiter");
            mix.Tunes=false;Hear(.2f);
            Must(Audio.NowPlaying==""&&!Audio.Composing,"Musik aus");
            mix.Tunes=true;Audio.Unattended=true;
        }
        Must(Audio.Played==2,"Zwei Stücke");
        LoadWorld(Example());yield return 0;
        GD.Print($"OK SAISONMUSIK · „{titles[0]}“ am Frühlingstag und „{titles[1]}“ am Herbstabend im Nebel erzeugt und abgespielt, Pause bei Fenster im Hintergrund, keine Musik bei ausgeschaltetem Schalter");
    }

    // A low and a high tone go through a perch to a bus of their own. Both must arrive at the level that
    // was set. The engine treats a quiet placed source as a distant one and would take most of the high
    // tone away, and with it nearly all birdsong. Each entry is the distance to the set level in decibels.
    IEnumerable<int> PlacedTones(float[] arrived)
    {
        // At the mixer's own rate nothing is converted on the way, so the tones arrive exactly.
        int rate=(int)AudioServer.GetMixRate();
        const float volume=-28;
        var perch=Audio.GetNode<AudioStreamPlayer3D>("Ruf0");
        var eye=GetViewport().GetCamera3D();
        AudioServer.AddBus();
        int bus=AudioServer.BusCount-1;
        AudioServer.SetBusName(bus,"Messung");AudioServer.SetBusSend(bus,"Master");
        var tap=new AudioEffectCapture{BufferLength=1};
        AudioServer.AddBusEffect(bus,tap);
        int[] tones=[500,6000];
        for(int n=0;n<tones.Length;n++){
            var bytes=new byte[rate*2];
            for(int i=0;i<rate;i++)
                System.Buffers.Binary.BinaryPrimitives.WriteInt16LittleEndian(bytes.AsSpan(i*2),(short)(MathF.Sin(MathF.Tau*tones[n]*i/rate)*.5f*32767));
            perch.Stop();
            perch.Stream=new AudioStreamWav{Format=AudioStreamWav.FormatEnum.Format16Bits,MixRate=rate,Data=bytes,
                LoopMode=AudioStreamWav.LoopModeEnum.Forward,LoopEnd=rate};
            perch.Bus="Messung";perch.PitchScale=1;perch.VolumeDb=volume;
            if(eye!=null)perch.GlobalPosition=eye.GlobalPosition-eye.GlobalBasis.Z*10;
            perch.Play();
            // The mixer runs in real time, the check does not. The tone settles, then a fifth of a second is taken.
            for(int i=0;i<30;i++){OS.DelayMsec(5);yield return 0;}
            tap.ClearBuffer();
            for(int i=0;i<400&&tap.GetFramesAvailable()<8192;i++){OS.DelayMsec(5);yield return 0;}
            var frames=tap.GetBuffer(tap.GetFramesAvailable());
            double power=0;
            foreach(var frame in frames)power+=frame.X*frame.X+frame.Y*frame.Y;
            // Both ears together carry the power of the tone, wherever the place lies.
            arrived[n]=frames.Length==0?-99:(float)(10*Math.Log10(power/frames.Length+1e-12)-(20*Math.Log10(.5/Math.Sqrt(2))+volume));
        }
        perch.Stop();perch.Stream=null;perch.Bus=FarmAudio.NatureBus;
        AudioServer.RemoveBus(bus);
    }
}
