using Godot;  // ↳ Importiert Godot

namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Game check for music, ambience, work and signal sounds: `--tal-check --tal-klang`.
// It runs without a sound card. It checks what is started, where and how loud, and measures at the mixer
// that a placed source keeps its high tones.
// How it sounds to a person stays a matter of listening.
public partial class Main  // ↳ Definiert die Klasse Main
{  // ↳ Beginn von Main
    IEnumerable<int> SoundChecks()  // ↳ Definiert SoundChecks mit Rückgabetyp IEnumerable<int>
    {  // ↳ Beginn von SoundChecks
        phase="Klang";  // ↳ Setzt phase auf "Klang"
        LoadWorld(Example());yield return 0;yield return 0;  // ↳ Ruft LoadWorld mit Example() auf
        Must(Audio.Clips==19+Foley.Keys.Count(),"Klangvorrat");  // ↳ Prüft „Klangvorrat“
        int Bus(string name)=>AudioServer.GetBusIndex(name);  // ↳ Definiert die lokale Funktion Bus
        foreach(string name in new[]{FarmAudio.MusicBus,FarmAudio.NatureBus,FarmAudio.WorkBus,FarmAudio.SignalBus})  // ↳ Verarbeitet jedes name aus new[]{FarmAudio.MusicBus,FarmAudio…
            Must(Bus(name)>0&&AudioServer.GetBusSend(Bus(name))=="Master","Mischpult "+name);  // ↳ Prüft Bus(name)>0&&AudioServer…

        // Loudness and switches in the game menu.
        var mix=Audio.Mix;  // ↳ Initialisiert mix mit Audio.Mix
        Open("");yield return 0;  // ↳ Ruft Open mit "" auf
        Hit("Menü");yield return 0;  // ↳ Löst „Menü“ im Test aus
        byte[] before=ValleyStore.Encode(V);  // ↳ Initialisiert before mit ValleyStore.Encode(V)
        Hit("Ton und Musik");yield return 0;yield return 0;  // ↳ Löst „Ton und Musik“ im Test aus
        Must(Panel=="options","Tonfenster im Menü");  // ↳ Prüft „Tonfenster im Menü“
        Ui.Widget<HSlider>("sound.tunes").Value=40;yield return 0;  // ↳ Setzt Ui.Widget<HSlider>("sound… auf 40
        Must(mix.Music==40&&Mathf.Abs(AudioServer.GetBusVolumeDb(Bus(FarmAudio.MusicBus))-SoundMix.Decibel(40,70))<.01f,"Musikregler");  // ↳ Prüft „Musikregler“
        // The valley is paused in the menu. Each slider plays an example of its group, at most a few per second.
        Audio.UpdateSound(V,.1f,true,true);  // ↳ Ruft Audio.UpdateSound auf
        int examples=Audio.Previews;  // ↳ Initialisiert examples mit Audio.Previews
        foreach(var (id,group,value) in new[]{("sound.nature","nature",100),("sound.work","work",35),("sound.signals","signals",0)}){  // ↳ Setzt SoundChecks fort
            Ui.Widget<HSlider>(id).Value=value;  // ↳ Setzt Ui.Widget<HSlider>(id).Value auf value
            Ui.Widget<HSlider>(id).Value=value==0?5:value-5;  // ↳ Setzt Ui.Widget<HSlider>(id).Value auf je nach value==0 entweder 5 oder value-5
            Ui.Widget<HSlider>(id).Value=value;  // ↳ Setzt Ui.Widget<HSlider>(id).Value auf value
            Must(Audio.Previewed==group&&Audio.Previews==++examples,"Ein Hörbeispiel je Zug "+group);  // ↳ Prüft Audio.Previewed==group&&Audio…
            Audio.UpdateSound(V,.2f,true,true);Audio.UpdateSound(V,.2f,true,true);  // ↳ Ruft Audio.UpdateSound auf
            yield return 0;  // ↳ Gibt 0 als nächsten Wert aus
        }  // ↳ Ende von SoundChecks
        Must(mix.Nature==100&&mix.Work==35&&mix.Signals==0&&AudioServer.GetBusVolumeDb(Bus(FarmAudio.NatureBus))>6&&  // ↳ Prüft „Gruppenregler“
            AudioServer.GetBusVolumeDb(Bus(FarmAudio.WorkBus))<-11&&AudioServer.IsBusMute(Bus(FarmAudio.SignalBus)),"Gruppenregler");  // ↳ Verknüpft die Teilausdrücke mit <
        Ui.Widget<HSlider>("sound.all").Value=50;yield return 0;  // ↳ Setzt Ui.Widget<HSlider>("sound.all"… auf 50
        Must(mix.All==50&&Mathf.Abs(AudioServer.GetBusVolumeDb(0)-SoundMix.Decibel(50,100))<.01f,"Gesamtregler");  // ↳ Prüft „Gesamtregler“
        Ui.Widget<CheckButton>("sound.music").ButtonPressed=false;yield return 0;  // ↳ Setzt Ui.Widget<CheckButton>("sound… auf false
        Must(!mix.Tunes,"Musikschalter");  // ↳ Prüft „Musikschalter“
        Ui.Widget<CheckButton>("sound.on").ButtonPressed=false;yield return 0;  // ↳ Setzt Ui.Widget<CheckButton>("sound… auf false
        Must(!Sound,"Tonschalter");  // ↳ Prüft „Tonschalter“
        var file=new ConfigFile();  // ↳ Initialisiert file mit ein neues Objekt vom Typ ConfigFile
        mix.Store(file);  // ↳ Ruft mix.Store mit file auf
        var copy=new SoundMix();  // ↳ Initialisiert copy mit ein neues Objekt vom Typ SoundMix
        copy.Load(file);  // ↳ Ruft copy.Load mit file auf
        Must(copy.All==50&&copy.Music==40&&copy.Nature==100&&copy.Work==35&&copy.Signals==0&&!copy.Tunes,"Auswahl speichern");  // ↳ Prüft „Auswahl speichern“
        file.SetValue("Ton","musik",250);file.SetValue("Ton","arbeit",-4);  // ↳ Ruft file.SetValue auf
        copy.Load(file);  // ↳ Ruft copy.Load mit file auf
        Must(copy.Music==100&&copy.Work==0,"Grenzen der Auswahl");  // ↳ Prüft „Grenzen der Auswahl“
        Hit("Standardwerte");yield return 0;yield return 0;  // ↳ Löst „Standardwerte“ im Test aus
        Must(Sound&&mix.Tunes&&mix.All==100&&mix.Music==70&&mix.Nature==70&&mix.Work==70&&mix.Signals==70&&  // ↳ Prüft „Standardwerte“
            Mathf.Abs(AudioServer.GetBusVolumeDb(0))<.01f&&Mathf.Abs(AudioServer.GetBusVolumeDb(Bus(FarmAudio.MusicBus)))<.01f&&  // ↳ Verknüpft die Teilausdrücke mit <
            !AudioServer.IsBusMute(Bus(FarmAudio.SignalBus))&&Ui.Widget<CheckButton>("sound.on").ButtonPressed&&  // ↳ Ergänzt die Argumente von Must
            Ui.Widget<CheckButton>("sound.music").ButtonPressed&&Ui.Widget<HSlider>("sound.all").Value==100&&  // ↳ Ruft Ui.Widget mit "sound.music" auf
            new[]{"sound.tunes","sound.nature","sound.work","sound.signals"}.All(id=>Ui.Widget<HSlider>(id).Value==70),"Standardwerte");  // ↳ Ruft All auf
        Hit("Zurück");yield return 0;  // ↳ Löst „Zurück“ im Test aus
        Hit("Ton und Musik");yield return 0;  // ↳ Löst „Ton und Musik“ im Test aus
        Hit("Weiterspielen");  // ↳ Löst „Weiterspielen“ im Test aus
        Must(Panel==""&&before.AsSpan().SequenceEqual(ValleyStore.Encode(V)),"Hof unverändert");  // ↳ Prüft „Hof unverändert“
        yield return 0;  // ↳ Gibt 0 als nächsten Wert aus
        // The farm search finds the window by a word a player would type.
        KeyPress(Key.F,true);yield return 0;  // ↳ Ruft KeyPress auf
        var search=Ui.Widget<LineEdit>("global");  // ↳ Initialisiert search mit Ui.Widget<LineEdit>("global")
        search.GrabFocus();search.Text="Lautst";  // ↳ Ruft search.GrabFocus auf
        search.EmitSignal(LineEdit.SignalName.TextChanged,search.Text);  // ↳ Ruft search.EmitSignal auf
        foreach(var f in Hold(8))yield return f;  // ↳ Verarbeitet jedes f aus Hold(8)
        Must(Panel=="find","Hofsuche offen");  // ↳ Prüft „Hofsuche offen“
        Hit("Treffer Ton und Musik");yield return 0;yield return 0;  // ↳ Löst „Treffer Ton und Musik“ im Test aus
        Must(Panel=="options"&&Ui.HasAction("Standardwerte"),"Suche führt zum Tonfenster");  // ↳ Prüft „Suche führt zum Tonfenster“
        Hit("Weiterspielen");yield return 0;  // ↳ Löst „Weiterspielen“ im Test aus
        Must(Panel==""&&before.AsSpan().SequenceEqual(ValleyStore.Encode(V)),"Hof nach der Suche unverändert");  // ↳ Prüft „Hof nach der Suche unverändert“
        GD.Print("OK TONREGLER · Gesamt, Musik, Umgebung, Arbeit und Hinweise, Hörbeispiel je Gruppe, Musik- und Tonschalter, Standardwerte, Auswahl gespeichert und begrenzt, Hofsuche, Hof unverändert");  // ↳ Gibt "OK TONREGLER · Gesamt, Musik,… aus

        // From here on the check sets season, hour and weather itself and listens at chosen places.
        void Moment(int season,double hour,string weather,int date=4){  // ↳ Definiert die lokale Funktion Moment
            V.F.Calendar=season*V.F.Options.Length+date-1;V.F.Day=V.F.Calendar+1;V.F.Minutes=hour*60;V.F.Weather=weather;  // ↳ Setzt V.F.Calendar auf season*V.F.Options.Length+date-1
        }  // ↳ Ende von Moment
        Site One(string kind)=>V.S.Sites.First(site=>site.Kind==kind);  // ↳ Definiert die lokale Funktion One
        Vector3 home=WorldView.Locate(V.Home),pond=WorldView.Locate(One("pond")),ear=pond;  // ↳ Legt home, pond, ear vom Typ Vector3 an
        void Hear(float seconds,bool frozen=false,bool on=true){for(float t=0;t<seconds;t+=.1f)Audio.UpdateSound(V,.1f,frozen,on,ear);}  // ↳ Definiert die lokale Funktion Hear

        Moment(1,22.5,"sun");Hear(8);  // ↳ Ruft Moment auf
        Must(Audio.Sounding("crickets")&&Audio.Sounding("frogs")&&Audio.Level("frogs")>.03f&&!Audio.Sounding("pane")&&  // ↳ Prüft „Sommernacht am Teich“
            Audio.Heard!.Daylight<.05f,"Sommernacht am Teich");  // ↳ Verknüpft die Teilausdrücke mit <
        float bank=Audio.Level("frogs");  // ↳ Initialisiert bank mit Audio.Level("frogs")
        ear=pond+new Vector3(-20,0,14);Hear(6);  // ↳ Setzt ear auf pond+new Vector3(-20,0,14)
        Must(Audio.Level("frogs")<bank*.5f,"Leiser mit Abstand");  // ↳ Prüft „Leiser mit Abstand“

        ear=pond;Hear(6);  // ↳ Setzt ear auf pond
        int calls=Audio.HeardCalls;  // ↳ Initialisiert calls mit Audio.HeardCalls
        Hear(5,frozen:true);  // ↳ Ruft Hear auf
        Must(!Audio.Sounding("frogs")&&!Audio.Sounding("crickets")&&Audio.HeardCalls==calls,"Ruhe bei Pause");  // ↳ Prüft „Ruhe bei Pause“
        Hear(6);  // ↳ Ruft Hear mit 6 auf
        Must(Audio.Sounding("frogs")&&Audio.Sounding("crickets"),"Weiter nach der Pause");  // ↳ Prüft „Weiter nach der Pause“
        Hear(.2f,on:false);  // ↳ Ruft Hear auf
        int signals=Audio.HeardSignals;  // ↳ Initialisiert signals mit Audio.HeardSignals
        Audio.Signal("notice");  // ↳ Ruft Audio.Signal mit "notice" auf
        Must(!Audio.Sounding("frogs")&&!Audio.Sounding("crickets")&&Audio.HeardSignals==signals,"Stumm");  // ↳ Prüft „Stumm“

        Moment(0,12,"rain");ear=WorldView.Locate(One("glass"));Hear(8);  // ↳ Ruft Moment auf
        Must(Audio.Sounding("pane")&&Audio.Sounding("drip")&&!Audio.Sounding("crickets")&&!Audio.Sounding("bees")&&Audio.Heard!.Rain>.3f,  // ↳ Prüft „Regen am Gewächshaus“
            "Regen am Gewächshaus");  // ↳ Übergibt "Regen am Gewächshaus"
        var roof=ear;  // ↳ Initialisiert roof mit ear
        ear=WorldView.Locate(One("pump"));Hear(6);  // ↳ Setzt ear auf WorldView.Locate(One("pump"))
        Must(Audio.Sounding("barrel")&&Audio.Level("barrel")>.02f,"Regen läuft in die Tonne");  // ↳ Prüft „Regen läuft in die Tonne“
        ear=roof;Hear(2);  // ↳ Setzt ear auf roof
        Moment(0,12,"sun");Hear(4);  // ↳ Ruft Moment auf
        Must(!Audio.Sounding("pane")&&!Audio.Sounding("barrel")&&Audio.Sounding("drip"),"Dachrinne tropft nach");  // ↳ Prüft „Dachrinne tropft nach“
        ear=WorldView.Locate(One("border"));Hear(6);  // ↳ Setzt ear auf WorldView.Locate(One("border"))
        Must(Audio.Sounding("bees")&&Audio.Level("bees")>.03f,"Bienen an der Blumenrabatte");  // ↳ Prüft „Bienen an der Blumenrabatte“

        // Calls are drawn by chance at the rates of the model. Five minutes each give a clear difference.
        string[] birds=["tit","chiff","blackbird","sparrow","finch","lark","cuckoo","pigeon","robin","crow"];  // ↳ Initialisiert birds mit ["tit","chiff","blackbird","sparrow"…
        Moment(0,6,"sun");ear=home;  // ↳ Ruft Moment auf
        var earlier=birds.ToDictionary(key=>key,Audio.Count);  // ↳ Initialisiert earlier mit birds.ToDictionary(key=>key,Audio.Count)
        calls=Audio.HeardCalls;Hear(300);  // ↳ Setzt calls auf Audio.HeardCalls
        int dawn=Audio.HeardCalls-calls;  // ↳ Initialisiert dawn mit Audio.HeardCalls-calls
        int kinds=birds.Count(key=>Audio.Count(key)>earlier[key]);  // ↳ Initialisiert kinds mit birds.Count(key=>Audio.Count(key)>earlier…
        int summerOnly=Audio.Count("chiff")+Audio.Count("cuckoo")+Audio.Count("lark");  // ↳ Initialisiert summerOnly mit Audio.Count("chiff")+Audio.Count("cuckoo")…
        Moment(3,12,"snow");calls=Audio.HeardCalls;Hear(300);  // ↳ Ruft Moment auf
        int winter=Audio.HeardCalls-calls;  // ↳ Initialisiert winter mit Audio.HeardCalls-calls
        Must(dawn>=15&&kinds>=4&&winter*2<dawn&&summerOnly>0&&Audio.Count("chiff")+Audio.Count("cuckoo")+Audio.Count("lark")==summerOnly,  // ↳ Prüft dawn>=15&&kinds>…
            $"Morgenchor und Winterstille {dawn}/{kinds}/{winter}");  // ↳ Übergibt $"Morgenchor und Winterstille…

        int stormy=Enumerable.Range(1,90).First(day=>Wind.At(V.S.Seed,day,"rain",12).Gust>14);  // ↳ Initialisiert stormy mit Enumerable.Range(1,90).First(day=>Wind.At…
        V.F.Day=stormy;V.F.Calendar=stormy-1;V.F.Minutes=720;V.F.Weather="rain";  // ↳ Setzt V.F.Day auf stormy
        int thunder=Audio.HeardThunder;Hear(70);  // ↳ Initialisiert thunder mit Audio.HeardThunder
        Must(Audio.Heard!.Storm>.4f&&Audio.HeardThunder>thunder,"Donner im Gewitter");  // ↳ Prüft „Donner im Gewitter“
        // In the storm the narrowest jet of the wind map whistles, higher than at a fresh breeze.
        var gale=V.Airflow;  // ↳ Talwind des Sturmtags.
        var gap=Enumerable.Range(0,72*72).Select(i=>new Cell(i%72-36,i/72-36)).Select(cell=>(Cell:cell,Air:V.Climate.WindAt(cell,gale)))  // ↳ Alle Felder des Hofs mit ihrem Wind.
            .Where(place=>place.Air.Character==AirCharacter.Jet).ToArray();  // ↳ Nur die Düsen der Windkarte.
        Must(gap.Length>0,"Düsen im Sturm");  // ↳ Ohne Düse gäbe es nichts zu pfeifen.
        var nozzle=gap.MaxBy(place=>place.Air.Gain).Cell;  // ↳ Die engste Düse des Hofs.
        ear=new Vector3(nozzle.X+.5f,(float)V.Elevation(nozzle.X+.5,nozzle.Z+.5),nozzle.Z+.5f);Hear(4);  // ↳ Die Kamera schaut mitten in die Düse.
        Must(Audio.Sounding("whistle")&&Audio.Level("whistle")>.015f&&Audio.Heard!.WhistlePitch>1,"Wind pfeift in der Düse");  // ↳ Hörbar und höher als bei frischem Wind.
        Moment(1,12,"sun");thunder=Audio.HeardThunder;Hear(70);  // ↳ Ruft Moment auf
        Must(Audio.HeardThunder==thunder&&Audio.Heard!.Storm==0,"Kein Donner bei Sonne");  // ↳ Prüft „Kein Donner bei Sonne“
        int still=Enumerable.Range(1,120).MinBy(day=>Wind.At(V.S.Seed,day,"sun",12).Gust);  // ↳ Der ruhigste Sonnentag.
        V.F.Day=still;V.F.Calendar=still-1;V.F.Minutes=720;V.F.Weather="sun";Hear(3);  // ↳ Derselbe Hörpunkt bei fast stehender Luft.
        Must(!Audio.Sounding("whistle")&&Audio.Heard!.Whistle.Level==0,"Kein Pfeifen bei Windstille");  // ↳ Schwache Böen bringen keine Ritze zum Singen.
        // The well splashes while water runs from its spout and falls silent once the stream stops.
        var well=V.Well;var hands=V.Player;var (handsAt,handsNext,handsWork)=(hands.At,hands.Next,hands.Work);  // ↳ Brunnen und Spielfigur, deren Stand die Probe danach wiederherstellt.
        decimal stock=V.S.Water.Well;V.S.Water.Well=Math.Max(stock,20);  // ↳ Genug Wasser im Brunnen.
        hands.At=well.Door;hands.Next=null;hands.Jobs.Insert(0,new("fill",well.Door,well.Id));  // ↳ Die Figur steht zum Kannefüllen am Brunnen.
        ear=WorldView.Locate(well);hands.Work=.5*Valley.Length(hands.Jobs[0]);Hear(.5f);  // ↳ Mitten im Strahl.
        Must(Audio.Sounding("spout")&&Audio.Level("spout")>.015f,"Brunnen plätschert beim Wasserholen");  // ↳ Das Plätschern setzt sofort ein.
        hands.Work=.9*Valley.Length(hands.Jobs[0]);Hear(.5f);  // ↳ Der Strahl ist vorbei.
        Must(!Audio.Sounding("spout"),"Brunnen still nach dem Strahl");  // ↳ Und verklingt binnen einer halben Sekunde.
        hands.Jobs.RemoveAt(0);(hands.At,hands.Next,hands.Work)=(handsAt,handsNext,handsWork);V.S.Water.Well=stock;  // ↳ Stellt Figur und Brunnen wieder her.
        // Nobody listens in a check run, so the mixer is asked what a place hands over.
        float[] arrived=new float[2];  // ↳ Initialisiert arrived mit new float[2]
        foreach(int f in PlacedTones(arrived))yield return f;  // ↳ Verarbeitet jedes f aus PlacedTones(arrived)
        Must(Mathf.Abs(arrived[0])<1&&Mathf.Abs(arrived[1])<1,$"Orte erreichen das Mischpult unverfälscht {arrived[0]:0.0}/{arrived[1]:0.0} dB");  // ↳ Prüft Mathf.Abs(arrived[0])<1&&Mathf…
        var spots=Audio.GetChildren().OfType<AudioStreamPlayer3D>().Where(spot=>!spot.Name.ToString().StartsWith("Dorfweg",StringComparison.Ordinal)).ToArray();  // ↳ Initialisiert spots mit ein Array aus Audio.GetChildren().OfType<AudioStreamPlay…
        Must(spots.Length==17&&spots.All(spot=>spot.AttenuationFilterDb==0&&spot.AttenuationFilterCutoffHz>=20500&&  // ↳ Prüft „Alle Orte und Rufe ohne Entfernungsfilter“
            spot.AttenuationModel==AudioStreamPlayer3D.AttenuationModelEnum.Disabled),"Alle Orte und Rufe ohne Entfernungsfilter");  // ↳ Verknüpft die Teilausdrücke mit ==
        GD.Print($"OK KLANGKULISSE · Sommernacht am Teich, Abstand, Regen am Gewächshaus und in der Regentonne, Bienen, {dawn} Rufe von {kinds} Vogelarten im Morgenchor gegen {winter} am verschneiten Wintermittag, Donner nur im Gewitter, Windpfeifen in der Düse nur bei Sturm, Brunnen nur beim Wasserholen, Pause und Stummschaltung, tiefer und hoher Ton eines Ortes am Mischpult gemessen ({arrived[0]:+0.0;-0.0;0.0} und {arrived[1]:+0.0;-0.0;0.0} dB zum Soll)");  // ↳ Gibt $"OK KLANGKULISSE · Sommernacht… aus

        // The wild land of the drawn landscape (BP-104.06): the forest around the farm roars in the wind, the brook
        // babbles at the Auensee north of the farm, frogs croak at the lake, and the animals of the forest call at its edge.
        var wilds=Landscape.WildsOf(V.S.Seed);  // ↳ Wald, See und Bach der gezeichneten Landschaft.
        Must(wilds.Any(wild=>wild.Kind==Wild.Broadleaf)&&wilds.Any(wild=>wild.Kind==Wild.Conifer)&&wilds.Any(wild=>wild.Kind==Wild.Lake)&&wilds.Any(wild=>wild.Kind==Wild.Brook),  // ↳ Alle vier Arten von Punkten.
            $"Landschaft liefert Wald, See und Bach ({wilds.Count} Punkte)");  // ↳ Name der Teilprobe mit Zahl der Punkte.
        Vector3 Rim(Wild wild){float x=Mathf.Clamp(wild.X,-35,35),z=Mathf.Clamp(wild.Z,-35,35);return new(x,(float)V.Elevation(x,z),z);}  // ↳ Der Punkt am Hofrand, der einem Ort der Landschaft am nächsten liegt.
        Wild Nearest(Func<Wild,bool> kind)=>wilds.Where(kind).MinBy(wild=>wild.X*wild.X+wild.Z*wild.Z);  // ↳ Der Punkt einer Art, der dem Hof am nächsten liegt.
        var timber=Nearest(wild=>wild.Kind is Wild.Broadleaf or Wild.Conifer);var mouth=Nearest(wild=>wild.Kind==Wild.Brook);var lake=Nearest(wild=>wild.Kind==Wild.Lake);  // ↳ Waldrand, Bachmündung und Seeufer.
        int season=V.F.Options.Length;  // ↳ Tage je Jahreszeit.
        int gusty=Enumerable.Range(season+1,season).MaxBy(day=>Wind.At(V.S.Seed,day,"cloud",12).Gust);  // ↳ Der windigste bewölkte Sommertag.
        int hush=Enumerable.Range(season+1,season).MinBy(day=>Wind.At(V.S.Seed,day,"sun",12).Gust);  // ↳ Der ruhigste Sommertag mit Sonne.
        V.F.Day=gusty;V.F.Calendar=gusty-1;V.F.Minutes=720;V.F.Weather="cloud";ear=Rim(timber);Hear(8);  // ↳ Windiger Mittag am Hofrand vor dem Wald.
        float roar=Audio.Level("canopy");  // ↳ Wipfelrauschen am Mischpult.
        Must(Audio.Sounding("canopy")&&roar>.01f&&(Math.Abs(Audio.Heard!.Canopy.X)>36||Math.Abs(Audio.Heard!.Canopy.Z)>36),$"Wald rauscht im Wind ({roar:0.000})");  // ↳ Hörbar und aus dem Wald jenseits des Hofs.
        V.F.Day=hush;V.F.Calendar=hush-1;V.F.Weather="sun";Hear(8);  // ↳ Derselbe Ort am ruhigsten Sonnentag des Sommers.
        float hushed=Audio.Level("canopy");  // ↳ Wipfelrauschen bei schwachem Wind.
        Must(hushed<roar*.3f,$"Wald leise bei schwachem Wind ({hushed:0.000})");  // ↳ Bei schwachem Wind weniger als ein Drittel des Rauschens.
        Moment(0,12,"sun");ear=Rim(mouth);Hear(8);  // ↳ Frühlingsmittag am Nordrand nahe der Bachmündung.
        Must(Audio.Sounding("brook")&&Audio.Heard!.Brook.Z<-36,$"Talbach plätschert nördlich des Hofs ({Audio.Level("brook"):0.000})");  // ↳ Plätschern vom Bach außerhalb des Hofs.
        float babble=Audio.Level("brook");  // ↳ Pegel am Nordrand.
        ear=new(0,(float)V.Elevation(0,30),30);Hear(8);  // ↳ Am Südrand des Hofs.
        Must(Audio.Level("brook")<babble*.5f,"Talbach am Südrand leiser");  // ↳ Der Bach verklingt mit dem Abstand.
        Moment(1,22.5,"sun");ear=Rim(lake);Hear(8);  // ↳ Sommernacht am Rand zum Auensee.
        Must(Audio.Sounding("frogs")&&Audio.Heard!.Frogs.Level>0,"Frösche am Auensee");  // ↳ Frösche vom nächsten Wasser.
        string[] animals=["woodpecker","jay","wren","kingfisher","duck","buzzard","raven","deer","fox","stag"];  // ↳ Die Tiere der Wildnis.
        Moment(0,7,"sun");ear=Rim(timber);  // ↳ Frühlingsmorgen am Waldrand.
        var wildBefore=animals.ToDictionary(key=>key,Audio.Count);  // ↳ Rufe vor dem Zuhören.
        Hear(300);  // ↳ Fünf Minuten zuhören.
        int wild=animals.Count(key=>Audio.Count(key)>wildBefore[key]),wildCalls=animals.Sum(key=>Audio.Count(key)-wildBefore[key]);  // ↳ Gehörte Arten und Rufe.
        Must(wild>=2&&Audio.Heard!.Rate("woodpecker")>0,$"Tiere des Waldes am Waldrand {wildCalls}/{wild}");  // ↳ Mindestens zwei Arten der Wildnis.
        GD.Print($"OK WILDNIS · {wilds.Count} Punkte der Landschaft, Wipfelrauschen am Waldrand im Wind ({roar:0.000}) und am ruhigsten Tag ({hushed:0.000}), Talbach nördlich des Hofs, Frösche am Auensee, {wildCalls} Rufe von {wild} Arten der Wildnis am Frühlingsmorgen");  // ↳ Meldet die Teilproben der Wildnis.

        // Work and signals.
        signals=Audio.HeardSignals;  // ↳ Setzt signals auf Audio.HeardSignals
        // Every kind of notice has a tone that exists: refusal, warning, discovery and distinction, plain news.
        Must(Tone(BulletinKind.Warning,true)=="deny"&&Tone(BulletinKind.Warning)=="warn"&&Tone(BulletinKind.Discovery)=="done"&&  // ↳ Prüft „Ton je Meldungsart“
            Tone(BulletinKind.Honour)=="done"&&Tone(BulletinKind.Farm)=="notice"&&  // ↳ Verknüpft die Teilausdrücke mit ==
            Enum.GetValues<BulletinKind>().All(kind=>Audio.Knows(Tone(kind))&&Audio.Knows(Tone(kind,true))),"Ton je Meldungsart");  // ↳ Ruft All auf
        foreach(string key in new[]{"notice","warn","deny","done"})Audio.Signal(key);  // ↳ Verarbeitet jedes key aus new[]{"notice","warn","deny","done"}
        Must(Audio.HeardSignals==signals+4,"Hinweistöne");  // ↳ Prüft „Hinweistöne“
        int coins=Audio.Count("coin");  // ↳ Initialisiert coins mit Audio.Count("coin")
        V.F.Money+=3;Hear(.2f);  // ↳ Ergänzt V.F.Money um 3
        Must(Audio.Count("coin")==coins+1,"Münze bei Einnahme");  // ↳ Prüft „Münze bei Einnahme“
        V.F.Money-=3;Hear(2);  // ↳ Zieht 3 von V.F.Money ab
        Must(Audio.Count("coin")==coins+1,"Keine Münze bei Ausgabe");  // ↳ Prüft „Keine Münze bei Ausgabe“
        Moment(1,10,"sun");  // ↳ Ruft Moment auf
        Cell? meadow=null;  // ↳ Initialisiert meadow mit null
        for(int z=-36;z<36&&meadow==null;z++)  // ↳ Wiederholt den Schritt, solange z<36&&meadow==null
            for(int x=-36;x<36;x++)  // ↳ Wiederholt den Schritt, solange x<36
                if(V.CanTend("mow",new(x,z)).Ok){meadow=new(x,z);break;}  // ↳ Führt den Zweig aus, wenn V.CanTend("mow",new(x,z)).Ok
        Must(meadow!=null&&V.Order("mow",meadow.Value).Ok,"Mähauftrag");  // ↳ Prüft „Mähauftrag“
        for(int i=0;i<6000&&V.Busy;i++){  // ↳ Wiederholt den Schritt, solange i<6000&&V.Busy
            V.Advance(.1);  // ↳ Rückt die Simulation um .1 vor
            ear=WorldView.Locate(V.Player);Hear(.1f);  // ↳ Setzt ear auf WorldView.Locate(V.Player)
        }  // ↳ Ende von Zählschleife
        Must(!V.Busy&&Audio.Count("scythe")>=2,"Sense beim Mähen");  // ↳ Prüft „Sense beim Mähen“
        // Every kind of work has its own tone. Each job is played through at the player's place without moving the farm on.
        var worker=V.Player;var (workerAt,workerNext,workerWork)=(worker.At,worker.Next,worker.Work);worker.Next=null;  // ↳ Die Figur steht still, damit ihre Arbeit zählt.
        int leaves=Audio.Count("leaves"),paving=Audio.Count("paving");  // ↳ Die früheren Ersatztöne dürfen nicht mehr erklingen.
        var works=new (TaskOrder Job,string Key,int Times)[]{(new("feed",worker.At),"compost",1),(new("weed",worker.At),"weed",1),  // ↳ Düngen und Jäten mit je einem Ton.
            (new("uproot",worker.At),"weed",2),(new("mount",worker.At,0,"shed",1),"mount",2),(new("unbolt",worker.At,0,"shed",2),"unbolt",2)};  // ↳ Pflanzen entfernen, Montieren und Demontieren mit je zwei Tönen.
        foreach(var (job,key,times) in works){  // ↳ Spielt jede Arbeit einmal ganz durch.
            int heard=Audio.Count(key);  // ↳ Zählerstand vor der Arbeit.
            worker.Jobs.Insert(0,job);  // ↳ Die Arbeit steht vorne im Auftrag.
            double length=Valley.Length(job);  // ↳ Dauer in Spielminuten, beim Bau je nach Bauschritt.
            for(double done=.01;done<length;done+=.04){worker.Work=done;Audio.UpdateSound(V,.04f,false,true,ear);}  // ↳ Rückt die Arbeit in kleinen Schritten vor.
            worker.Jobs.RemoveAt(0);worker.Work=0;Audio.UpdateSound(V,.04f,false,true,ear);  // ↳ Beendet die Arbeit ohne Buchung.
            Must(length>0&&Audio.Count(key)==heard+times,"Eigener Arbeitston beim "+Valley.Label(job.Tool));  // ↳ Genau so oft wie vorgesehen.
        }  // ↳ Ende der Arbeiten.
        Must(Audio.Count("leaves")==leaves&&Audio.Count("paving")==paving,"Kein Laub und kein Pflaster mehr bei diesen Arbeiten");  // ↳ Die eigenen Töne ersetzen die früheren.
        (worker.At,worker.Next,worker.Work)=(workerAt,workerNext,workerWork);  // ↳ Stellt die Figur wieder her.
        GD.Print($"OK ARBEITSTON · {Audio.Count("scythe")} Sensenschwünge beim Mähen, eigene Töne für Düngen, Jäten, Pflanzen entfernen, Montieren und Demontieren, Münze bei Einnahme, vier Hinweistöne, Ton je Meldungsart");  // ↳ Gibt $"OK ARBEITSTON · {Audio.Count… aus

        // Music: nothing plays unasked in a check run. With the schedule switched on, the piece of the moment is rendered and played.
        Moment(0,10,"sun");ear=home;Hear(40);  // ↳ Ruft Moment auf
        Must(Audio.Played==0&&!Audio.Composing&&Audio.NowPlaying=="","Keine Musik ohne Auftrag im Prüflauf");  // ↳ Prüft „Keine Musik ohne Auftrag im Prüflauf“
        var expected=new[]{(Season:0,Hour:10.0,Sky:"sun",Calm:false),(Season:2,Hour:21.0,Sky:"mist",Calm:true)};  // ↳ Initialisiert expected mit new[]{(Season:0,Hour:10.0,Sky:"sun"…
        var titles=new List<string>();  // ↳ Initialisiert titles mit ein neues Objekt vom Typ List<string>
        foreach(var scene in expected){  // ↳ Verarbeitet jedes scene aus expected
            Moment(scene.Season,scene.Hour,scene.Sky);  // ↳ Ruft Moment auf
            Audio.Unattended=false;  // ↳ Setzt Audio.Unattended auf false
            Hear(16);  // ↳ Ruft Hear mit 16 auf
            Must(Audio.Composing||Audio.NowPlaying!="","Stück wird vorbereitet");  // ↳ Prüft „Stück wird vorbereitet“
            var clock=System.Diagnostics.Stopwatch.StartNew();  // ↳ Initialisiert clock mit System.Diagnostics.Stopwatch.StartNew()
            while(Audio.NowPlaying==""&&clock.Elapsed.TotalSeconds<60){OS.DelayMsec(25);Audio.UpdateSound(V,.02f,true,true,ear);yield return 0;}  // ↳ Wiederholt den Block, solange Audio.NowPlaying==""&&clock.Elapsed…
            var piece=Songbook.Choose(scene.Season,scene.Calm);  // ↳ Initialisiert piece mit Songbook.Choose(scene.Season,scene.Calm)
            Must(Audio.NowPlaying==piece.Title&&Mathf.Abs(Audio.MusicSeconds-(float)(Songbook.Seconds(piece)+6.5))<.2f,"Stück zur Stunde "+piece.Title);  // ↳ Prüft Audio.NowPlaying==piece…
            titles.Add(piece.Title);  // ↳ Ergänzt piece.Title in titles
            Audio.Away=true;Hear(3,frozen:true);yield return 0;yield return 0;  // ↳ Setzt Audio.Away auf true
            Must(Audio.NowPlaying==piece.Title&&!Audio.MusicSounding&&!Audio.Composing,"Musik wartet im Hintergrund");  // ↳ Prüft „Musik wartet im Hintergrund“
            Audio.Away=false;Hear(.2f,frozen:true);yield return 0;yield return 0;  // ↳ Setzt Audio.Away auf false
            Must(Audio.NowPlaying==piece.Title&&Audio.MusicSounding,"Musik läuft nach der Rückkehr weiter");  // ↳ Prüft „Musik läuft nach der Rückkehr weiter“
            mix.Tunes=false;Hear(.2f);  // ↳ Setzt mix.Tunes auf false
            Must(Audio.NowPlaying==""&&!Audio.Composing,"Musik aus");  // ↳ Prüft „Musik aus“
            mix.Tunes=true;Audio.Unattended=true;  // ↳ Setzt mix.Tunes auf true
        }  // ↳ Ende von Schleife über expected
        Must(Audio.Played==2,"Zwei Stücke");  // ↳ Prüft „Zwei Stücke“
        // From day to evening (BP-104.01): the next piece of the day is the other one of spring. When evening falls it
        // fades out within eight seconds, and after a short silence the next calm piece of spring follows.
        Moment(0,10,"sun");Audio.Unattended=false;Hear(16);  // ↳ Wieder ein Frühlingsvormittag.
        var waiting=System.Diagnostics.Stopwatch.StartNew();  // ↳ Höchstens eine Minute auf das Erzeugen warten.
        while(Audio.NowPlaying==""&&waiting.Elapsed.TotalSeconds<60){OS.DelayMsec(25);Audio.UpdateSound(V,.02f,true,true,ear);yield return 0;}  // ↳ Bis das Stück spielt.
        var second=Songbook.Next(0,false,1).Piece;  // ↳ Das zweite Tagesstück des Frühlings.
        Must(Audio.NowPlaying==second.Title&&second.Title!=titles[0],"Stücke wechseln sich ab · "+Audio.NowPlaying);  // ↳ Nicht noch einmal dasselbe Stück.
        Moment(0,22,"sun");Hear(4);  // ↳ Der Abend ist da.
        Must(Audio.NowPlaying==second.Title&&Audio.MusicSounding,"Stück blendet zum Abend aus");  // ↳ Nach vier Sekunden noch leise hörbar.
        Hear(5);  // ↳ Nach neun Sekunden ist das Ausblenden vorbei.
        Must(Audio.NowPlaying==""&&!Audio.Composing,"Tagesstück zum Abend ausgeblendet");  // ↳ Stille vor dem neuen Stück.
        Hear(45);  // ↳ Die kurze Stille nach dem Ausblenden dauert 20 bis 40 Sekunden.
        waiting.Restart();  // ↳ Wieder höchstens eine Minute.
        while(Audio.NowPlaying==""&&waiting.Elapsed.TotalSeconds<60){OS.DelayMsec(25);Audio.UpdateSound(V,.02f,true,true,ear);yield return 0;}  // ↳ Bis das ruhige Stück spielt.
        var evening=Songbook.Next(0,true,1).Piece;  // ↳ Das zweite ruhige Stück des Frühlings.
        Must(Audio.NowPlaying==evening.Title,"Ruhiges Stück nach kurzer Stille · "+Audio.NowPlaying);  // ↳ Die Abendmusik folgt.
        mix.Tunes=false;Hear(.2f);mix.Tunes=true;Audio.Unattended=true;  // ↳ Musik aus, Prüflauf wieder ohne eigene Musik.
        Must(Audio.Played==4,"Vier Stücke");  // ↳ Zwei weitere Stücke gespielt.
        LoadWorld(Example());yield return 0;  // ↳ Ruft LoadWorld mit Example() auf
        GD.Print($"OK SAISONMUSIK · „{titles[0]}“ am Frühlingstag und „{titles[1]}“ am Herbstabend im Nebel erzeugt und abgespielt, danach im Wechsel „{second.Title}“, zum Abend ausgeblendet und „{evening.Title}“ nach kurzer Stille, Pause bei Fenster im Hintergrund, keine Musik bei ausgeschaltetem Schalter");  // ↳ Gibt $"OK SAISONMUSIK · „{titles[0]}“… aus
    }  // ↳ Ende von SoundChecks

    // A low and a high tone go through a perch to a bus of their own. Both must arrive at the level that
    // was set. The engine treats a quiet placed source as a distant one and would take most of the high
    // tone away, and with it nearly all birdsong. Each entry is the distance to the set level in decibels.
    IEnumerable<int> PlacedTones(float[] arrived)  // ↳ Definiert PlacedTones mit Rückgabetyp IEnumerable<int>
    {  // ↳ Beginn von PlacedTones
        // At the mixer's own rate nothing is converted on the way, so the tones arrive exactly.
        int rate=(int)AudioServer.GetMixRate();  // ↳ Initialisiert rate mit (int)AudioServer.GetMixRate()
        const float volume=-28;  // ↳ Initialisiert volume mit -28
        var perch=Audio.GetNode<AudioStreamPlayer3D>("Ruf0");  // ↳ Initialisiert perch mit Audio.GetNode<AudioStreamPlayer3D>("Ruf0")
        var eye=GetViewport().GetCamera3D();  // ↳ Initialisiert eye mit GetViewport().GetCamera3D()
        AudioServer.AddBus();  // ↳ Ruft AudioServer.AddBus auf
        int bus=AudioServer.BusCount-1;  // ↳ Initialisiert bus mit AudioServer.BusCount-1
        AudioServer.SetBusName(bus,"Messung");AudioServer.SetBusSend(bus,"Master");  // ↳ Ruft AudioServer.SetBusName auf
        var tap=new AudioEffectCapture{BufferLength=1};  // ↳ Initialisiert tap mit ein neues Objekt vom Typ AudioEffectCapture
        AudioServer.AddBusEffect(bus,tap);  // ↳ Ruft AudioServer.AddBusEffect auf
        int[] tones=[500,6000];  // ↳ Initialisiert tones mit [500,6000]
        for(int n=0;n<tones.Length;n++){  // ↳ Wiederholt den Schritt, solange n<tones.Length
            var bytes=new byte[rate*2];  // ↳ Initialisiert bytes mit new byte[rate*2]
            for(int i=0;i<rate;i++)  // ↳ Wiederholt den Schritt, solange i<rate
                System.Buffers.Binary.BinaryPrimitives.WriteInt16LittleEndian(bytes.AsSpan(i*2),(short)(MathF.Sin(MathF.Tau*tones[n]*i/rate)*.5f*32767));  // ↳ Ruft WriteInt16LittleEndian auf
            perch.Stop();  // ↳ Ruft perch.Stop auf
            perch.Stream=new AudioStreamWav{Format=AudioStreamWav.FormatEnum.Format16Bits,MixRate=rate,Data=bytes,  // ↳ Setzt perch.Stream auf ein neues Objekt vom Typ AudioStreamWav
                LoopMode=AudioStreamWav.LoopModeEnum.Forward,LoopEnd=rate};  // ↳ Setzt LoopMode auf AudioStreamWav.LoopModeEnum.Forward
            perch.Bus="Messung";perch.PitchScale=1;perch.VolumeDb=volume;  // ↳ Setzt perch.Bus auf "Messung"
            if(eye!=null)perch.GlobalPosition=eye.GlobalPosition-eye.GlobalBasis.Z*10;  // ↳ Setzt perch.GlobalPosition auf eye.GlobalPosition-eye.GlobalBasis.Z*10, falls eye!=null
            perch.Play();  // ↳ Ruft perch.Play auf
            // The mixer runs in real time, the check does not. The tone settles, then a fifth of a second is taken.
            for(int i=0;i<30;i++){OS.DelayMsec(5);yield return 0;}  // ↳ Wiederholt den Schritt, solange i<30
            tap.ClearBuffer();  // ↳ Ruft tap.ClearBuffer auf
            for(int i=0;i<400&&tap.GetFramesAvailable()<8192;i++){OS.DelayMsec(5);yield return 0;}  // ↳ Wiederholt den Schritt, solange i<400&&tap.GetFramesAvailable()<8192
            var frames=tap.GetBuffer(tap.GetFramesAvailable());  // ↳ Initialisiert frames mit tap.GetBuffer(tap.GetFramesAvailable())
            double power=0;  // ↳ Initialisiert power mit 0
            foreach(var frame in frames)power+=frame.X*frame.X+frame.Y*frame.Y;  // ↳ Verarbeitet jedes frame aus frames
            // Both ears together carry the power of the tone, wherever the place lies.
            arrived[n]=frames.Length==0?-99:(float)(10*Math.Log10(power/frames.Length+1e-12)-(20*Math.Log10(.5/Math.Sqrt(2))+volume));  // ↳ Setzt arrived[n] auf je nach frames.Length==0 entweder -99 oder (float)(10*Math…
        }  // ↳ Ende von Zählschleife
        perch.Stop();perch.Stream=null;perch.Bus=FarmAudio.NatureBus;  // ↳ Ruft perch.Stop auf
        AudioServer.RemoveBus(bus);  // ↳ Ruft AudioServer.RemoveBus mit bus auf
    }  // ↳ Ende von PlacedTones
}  // ↳ Ende von Main
