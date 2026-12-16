using Tal;

// Music, sounds and the account of what can be heard are plain computations.
// They are checked here without a sound card and without the game client.
static class SoundTests
{
    static void Check(bool ok,string detail){if(!ok)throw new InvalidOperationException("Klang · "+detail);}

    /// <summary>Energy of one frequency in a stretch of samples.</summary>
    static double Tone(ReadOnlySpan<float> wave,int rate,double hz)
    {
        double w=2*Math.Cos(2*Math.PI*hz/rate),s1=0,s2=0;
        foreach(float x in wave){double s=x+w*s1-s2;s2=s1;s1=s;}
        return (s1*s1+s2*s2-w*s1*s2)/Math.Max(1,wave.Length);
    }

    static void Music()
    {
        Check(Songbook.All.Count==8&&Songbook.All.Select(p=>p.Key).Distinct().Count()==8,"Acht Stücke");
        for(int season=0;season<4;season++){
            var day=Songbook.Choose(season,false);var evening=Songbook.Choose(season,true);
            Check(day.Season==season&&!day.Calm&&evening.Season==season&&evening.Calm&&day!=evening,"Tag und Abend je Jahreszeit");
        }
        Check(Songbook.Choose(9,true)==Songbook.All[0],"Rückfall bei unbekannter Jahreszeit");
        int notes=0;
        foreach(var piece in Songbook.All){
            var problems=Songbook.Check(piece);
            Check(problems.Count==0,piece.Key+" · "+string.Join(" ",problems));
            double seconds=Songbook.Seconds(piece);
            Check(seconds is >=90 and <=140,$"{piece.Key} dauert {seconds:0} s");
            foreach(var step in Songbook.Steps(piece))if(step.Part.Lead.Length>0&&(step.Layers.Contains('l')||step.Layers.Contains('a')))
                notes+=Songbook.Melody(piece,step.Part).Length;
            // A quarter of the playing rate keeps the suite fast and still shows every fault of level or balance.
            const int rate=11025;
            var tape=Songbook.Render(piece,0,rate);
            foreach(var channel in new[]{tape.Left,tape.Right})
                foreach(float x in channel)Check(float.IsFinite(x),piece.Key+" · Zahl");
            var level=Synth.Measure(tape.Left,tape.Right);
            Check(level.Rms>.01f&&level.Peak<1.2f&&Math.Abs(level.Balance)<.2f&&Math.Abs(level.Offset)<.01f,
                $"{piece.Key} · Pegel {level.Peak:0.00}/{level.Rms:0.000} Balance {level.Balance:0.00}");
            int quiet=rate/5;
            float tail=0;
            for(int i=tape.Frames-quiet;i<tape.Frames;i++)tail=Math.Max(tail,Math.Max(Math.Abs(tape.Left[i]),Math.Abs(tape.Right[i])));
            Check(tail<level.Peak*.03f,piece.Key+" · Ausklang");
        }
        Check(notes>700,"Melodienoten "+notes);

        // What is written is what sounds: every melody note of one piece is found at its pitch and time.
        var song=Songbook.All.Single(p=>p.Key=="herbst-abend");
        var solo=Songbook.Render(song,0,Songbook.Rate,"l");
        int heard=0,written=0;
        foreach(var step in Songbook.Steps(song)){
            if(step.Part.Lead.Length==0||!(step.Layers.Contains('l')||step.Layers.Contains('a')))continue;
            foreach(var tone in Songbook.Melody(song,step.Part)){
                double at=Songbook.Time(song,step.FirstBar*song.Bar+tone.At);
                int begin=(int)((at+.03)*solo.Rate),frames=(int)(Math.Min(.4,Songbook.Time(song,step.FirstBar*song.Bar+tone.At+tone.Length)-at-.04)*solo.Rate);
                var window=solo.Left.AsSpan(begin,frames);
                double pitch=Tone(window,solo.Rate,Synth.Midi(tone.Midi));
                double beside=Math.Max(Tone(window,solo.Rate,Synth.Midi(tone.Midi+1)),Tone(window,solo.Rate,Synth.Midi(tone.Midi-1)));
                written++;
                if(pitch>beside*3)heard++;
            }
        }
        Check(written>=50&&heard>=written*.97,$"Gespielte Melodie {heard} von {written}");

        var first=Songbook.Pcm(Songbook.Choose(0,true),0);
        var again=Songbook.Pcm(Songbook.Choose(0,true),0);
        var other=Songbook.Pcm(Songbook.Choose(0,true),1);
        Check(first.AsSpan().SequenceEqual(again),"Gleiche Wiedergabe bei gleicher Variante");
        Check(first.Length==other.Length&&!first.AsSpan().SequenceEqual(other),"Zweite Variante mit anderem Melodieinstrument");
        Check(first.Length==(int)Math.Ceiling((Songbook.Seconds(Songbook.Choose(0,true))+6.5)*Songbook.Rate)*4,"Stereo mit 16 Bit");
        int peak=0;double sum=0;long active=0;
        for(int i=0;i<first.Length;i+=2){
            int sample=BitConverter.ToInt16(first,i);
            peak=Math.Max(peak,Math.Abs(sample));
            if(Math.Abs(sample)>30){sum+=(double)sample*sample;active++;}
        }
        double loud=10*Math.Log10(sum/active/(32768.0*32768.0));
        Check(peak<=32767*Synth.Db(-1.5)+2&&loud is >-25 and <-20,$"Aussteuerung Spitze {peak} Lautheit {loud:0.0} dB");
        Console.WriteLine($"OK Saisonmusik · 8 Stücke, {notes} Melodienoten, Tonart, Takte und Akkordtöne geprüft, {heard} von {written} Noten im Klang wiedergefunden, Aussteuerung {loud:0.0} dB");
    }

    static void Clips()
    {
        int loops=0,count=0;
        foreach(string key in Foley.Keys){
            var clip=Foley.Make(key);var twin=Foley.Make(key);
            count++;
            Check(clip.Left.AsSpan().SequenceEqual(twin.Left)&&(clip.Right==null||clip.Right.AsSpan().SequenceEqual(twin.Right)),key+" · gleiche Wiedergabe");
            Check(clip.Seconds is >.15f and <11,key+" · Länge");
            Check((clip.Right!=null)==(key is "crickets" or "thunder" or "rumble"),key+" · Kanäle");
            float peak=0;
            foreach(var channel in new[]{clip.Left,clip.Right??clip.Left})
                foreach(float x in channel){Check(float.IsFinite(x),key+" · Zahl");peak=Math.Max(peak,Math.Abs(x));}
            Check(Math.Abs(peak-Foley.Peak)<.01f,key+" · Spitze "+peak);
            if(!clip.Loop){
                Check(Math.Abs(clip.Left[0])<.02f&&Math.Abs(clip.Left[^1])<.02f,key+" · Anfang und Ende");
                continue;
            }
            loops++;
            // The step across the seam of a loop must not stand out from the steps inside it.
            var steps=new float[clip.Left.Length-1];
            for(int i=0;i<steps.Length;i++)steps[i]=Math.Abs(clip.Left[i+1]-clip.Left[i]);
            Array.Sort(steps);
            Check(Math.Abs(clip.Left[0]-clip.Left[^1])<=steps[(int)(steps.Length*.999)]*1.2f+.002f,key+" · Naht");
        }
        Check(loops==Foley.Loops.Length&&count==Foley.Loops.Length+Foley.Calls.Length+Foley.Shots.Length,"Vollständige Liste");
        double Share(string key,double hz,double other){
            var wave=Foley.Make(key).Left;
            return Tone(wave,Foley.Rate,hz)/Math.Max(1e-12,Tone(wave,Foley.Rate,other));
        }
        Check(Share("owl",640,3000)>50,"Eule ruft tief");
        Check(Share("crickets",4600,600)>50,"Grillen zirpen hoch");
        Check(Share("rumble",90,3000)>50,"Donner grollt tief");
        var cuckoo=Foley.Make("cuckoo").Left;
        int call=(int)(.05f*Foley.Rate),length=(int)(.15f*Foley.Rate),second=(int)(.37f*Foley.Rate);
        Check(Tone(cuckoo.AsSpan(call,length),Foley.Rate,666)>Tone(cuckoo.AsSpan(call,length),Foley.Rate,538)*4&&
            Tone(cuckoo.AsSpan(second,length),Foley.Rate,538)>Tone(cuckoo.AsSpan(second,length),Foley.Rate,666)*4,"Kuckuck ruft erst hoch, dann tief");
        try{Foley.Make("unbekannt");Check(false,"Unbekannter Klang");}catch(ArgumentException){}
        Console.WriteLine($"OK Klangerzeugung · {count} Klänge, {loops} nahtlose Schleifen, gleiche Wiedergabe, Spitzenpegel und Tonlagen");
    }

    static Valley Moment(Valley v,int season,double hour,string weather,int date=4)
    {
        v.F.Calendar=season*v.F.Options.Length+date-1;v.F.Day=v.F.Calendar+1;v.F.Minutes=hour*60;v.F.Weather=weather;
        return v;
    }

    static void Hearing()
    {
        var v=ValleyStore.Decode(File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory,"Fixtures","Schaugarten029.bloomtal")));
        Site One(string kind)=>v.S.Sites.First(site=>site.Kind==kind);
        var home=v.Home;var lake=One("lake");var glass=One("glass");var coop=One("coop");var border=One("border");var station=One("pump");
        Soundscape At(Site site,double dx=0)=>Soundscape.At(v,site.X+dx,site.Z);
        float All(Soundscape s)=>s.Callers.Sum(c=>c.PerMinute);

        // Listening never changes the farm.
        var before=ValleyStore.Encode(v);
        foreach(var site in v.S.Sites.Where(site=>site.Kind is "hut" or "lake" or "glass" or "coop" or "wood"))At(site);
        Soundscape.Footing(v,v.Player);
        Check(ValleyStore.Encode(v).AsSpan().SequenceEqual(before),"Hören verändert den Hof nicht");
        var dawn=At(Moment(v,0,6,"sun").Home);

        var noon=At(Moment(v,0,12,"sun").Home);
        Check(dawn.Dawn>.8f&&noon.Dawn==0&&All(dawn)>All(noon)*1.6f&&dawn.Rate("blackbird")>noon.Rate("blackbird")*3,"Morgenchor");
        Check(noon.Rate("cuckoo")>0&&noon.Rate("chiff")>0&&noon.Rate("lark")>0&&noon.Rate("owl")==0&&noon.Crickets==0,"Frühling am Mittag");
        Check(At(border).Bees.Level>.9f&&At(border,40).Bees.Level<At(border).Bees.Level,"Bienen an den Blüten");

        var wet=At(Moment(v,0,12,"rain").Home);
        Check(wet.Rain>.3f&&noon.Rain==0&&All(wet)<All(noon)*.2f&&wet.Rate("sparrow")==0&&wet.Bees.Level==0,"Regen lässt Vögel und Bienen verstummen");
        Check(wet.Drip.Level>.3f&&At(glass).Glass.Level>.5f&&wet.Frogs.Level>0&&wet.Storm==0==(v.Airflow.Gust<=11),"Regen an Dach, Glas und Teich");
        Check(wet.Leaves.Level>noon.Leaves.Level,"Mehr Wind, mehr Laub");
        // The wind bed follows the local air: calm behind a wall, loud in a gap between buildings.
        var flow=v.Airflow;
        var outside=Enumerable.Range(0,72*72).Select(i=>new Cell(i%72-36,i/72-36)).Where(cell=>cell.Inside&&!v.Hall.Indoors(cell))
            .Select(cell=>(Cell:cell,Air:v.Climate.WindAt(cell,flow))).ToArray();
        var lee=outside.MaxBy(place=>place.Air.Shelter);var gap=outside.MaxBy(place=>place.Air.Speed);
        float calm=Soundscape.At(v,lee.Cell.X+.5,lee.Cell.Z+.5).Wind,loud=Soundscape.At(v,gap.Cell.X+.5,gap.Cell.Z+.5).Wind;
        Check(lee.Air.Shelter>.3f&&calm<loud*.8f&&calm>0,$"Wind im Windschatten leiser ({calm:0.00} gegen {loud:0.00})");
        Check(At(station).Barrel.Level>.3f&&At(station,30).Barrel.Level==0,"Regen läuft in die Tonne der Regenstation");
        (v.S.Disconnected??=[]).Add(station.Id);
        Check(At(station).Barrel.Level==0,"Geschlossener Zulauf bleibt still");
        v.S.Disconnected.Remove(station.Id);
        Moment(v,0,12,"sun");
        Check(At(glass).Glass.Level==0&&At(home).Drip.Level==0&&At(home).Storm==0&&At(station).Barrel.Level==0,"Trockenes Wetter");

        var night=At(Moment(v,1,22.5,"sun").Home);
        Check(night.Daylight<.05f&&night.Crickets>.7f&&night.Rate("owl")>0&&All(night)==night.Rate("owl")&&night.Frogs.Level>.2f,"Sommernacht");
        Check(At(lake).Frogs.Level>night.Frogs.Level*.99f&&At(lake).Shore.Level>At(lake,9).Shore.Level&&At(lake,40).Shore.Level==0&&At(lake,60).Frogs.Level==0,
            "Wasser wird mit dem Abstand leiser");
        Check(At(Moment(v,1,10,"sun",3).Home).Rate("cuckoo")>0,"Kuckuck bis in den Frühsommer");
        var summer=At(Moment(v,1,15,"sun",10).Home);
        Check(summer.Rate("swift")>0&&summer.Rate("cuckoo")==0&&summer.Crickets is >0 and <.4f,"Sommertag");

        var autumn=At(Moment(v,2,12,"cloud").Home);
        Check(autumn.Rate("crow")>noon.Rate("crow")&&autumn.Rate("robin")>noon.Rate("robin")&&autumn.Rate("cuckoo")==0&&autumn.Rate("swift")==0,"Herbst");

        var winter=At(Moment(v,3,12,"sun").Home);
        Check(winter.Bees.Level==0&&winter.Crickets==0&&winter.Frogs.Level==0&&winter.Rate("cuckoo")==0&&winter.Rate("chiff")==0&&
            winter.Rate("finch")==0&&winter.Rate("lark")==0&&All(winter)<All(noon)*.5f&&winter.Leaves.Level<noon.Leaves.Level,"Winter ist still");
        v.S.Water.SnowAtDawn=80;
        Check(At(Moment(v,3,12,"snow").Home).Muffle>.7f&&Soundscape.Footing(v,v.Player)=="snow","Schnee dämpft und knirscht");
        v.S.Water.SnowAtDawn=0;
        Check(Soundscape.Footing(Moment(v,1,12,"rain"),v.Player) is "puddle" or "paving","Nasse Wege");
        Check(Soundscape.Footing(Moment(v,1,12,"sun"),v.Player) is "grass" or "gravel" or "paving","Trockene Wege");

        // The rooster crows where an adult cock lives, mostly at dawn.
        Moment(v,0,6,"sun");
        Check(At(coop).Rate("rooster")==0,"Kein Hahn im Stall");
        var flock=v.S.Flocks.First(group=>group.Id==coop.Id);
        flock.Birds.Add(new(){Id=991,Male=true,Growth=Bird.Mature});
        float early=At(coop).Rate("rooster");
        Check(early>.5f&&early>At(Moment(v,0,13,"sun").By(coop.Id)!).Rate("rooster")*5,"Hahn kräht am Morgen");
        flock.Birds.RemoveAll(bird=>bird.Id==991);

        // People standing together are heard as a murmur.
        Moment(v,1,11,"sun");
        var player=v.Player;
        Check(Soundscape.At(v,player.X,player.Z).Voices.Level==0,"Keine Stimmen ohne Gruppe");
        var places=v.S.People.Where(person=>person.Id>=2).Take(3).Select(person=>(person,person.At,person.Next)).ToArray();
        foreach(var (person,_,_) in places){person.At=new(player.At.X+2+person.Id,player.At.Z+3);person.Next=null;}
        var voices=Soundscape.At(v,player.X,player.Z).Voices;
        Check(voices.Level>=.5f&&Math.Abs(voices.X-player.X)<12,"Stimmen bei drei Menschen");
        foreach(var (person,at,next) in places){person.At=at;person.Next=next;}
        Console.WriteLine("OK Hörmodell · Morgenchor, Jahreszeiten, Regen, Regentonne, Windschatten, Nacht, Schnee, Abstand zum Wasser, Hahn und Stimmen ohne Eingriff in den Hof");
    }

    public static void Run()
    {
        Music();
        Clips();
        Hearing();
    }
}
