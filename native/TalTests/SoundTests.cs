using Tal;  // ↳ Importiert Tal

// Music, sounds and the account of what can be heard are plain computations.
// They are checked here without a sound card and without the game client.
static class SoundTests  // ↳ Definiert die Klasse SoundTests
{  // ↳ Beginn von SoundTests
    static void Check(bool ok,string detail){if(!ok)throw new InvalidOperationException("Klang · "+detail);}  // ↳ Definiert die Aktion Check

    /// <summary>Energy of one frequency in a stretch of samples.</summary>
    static double Tone(ReadOnlySpan<float> wave,int rate,double hz)  // ↳ Definiert Tone mit Rückgabetyp double
    {  // ↳ Beginn von Tone
        double w=2*Math.Cos(2*Math.PI*hz/rate),s1=0,s2=0;  // ↳ Legt w, s1, s2 vom Typ double an
        foreach(float x in wave){double s=x+w*s1-s2;s2=s1;s1=s;}  // ↳ Verarbeitet jedes x aus wave
        return (s1*s1+s2*s2-w*s1*s2)/Math.Max(1,wave.Length);  // ↳ Liefert (s1*s1+s2*s2-w*s1*s2)/Math.Max(1,wave…
    }  // ↳ Ende von Tone

    static void Music()  // ↳ Definiert die Aktion Music
    {  // ↳ Beginn von Music
        Check(Songbook.All.Count==8&&Songbook.All.Select(p=>p.Key).Distinct().Count()==8,"Acht Stücke");  // ↳ Prüft „Acht Stücke“
        for(int season=0;season<4;season++){  // ↳ Wiederholt den Schritt, solange season<4
            var day=Songbook.Choose(season,false);var evening=Songbook.Choose(season,true);  // ↳ Initialisiert day mit Songbook.Choose(season,false)
            Check(day.Season==season&&!day.Calm&&evening.Season==season&&evening.Calm&&day!=evening,"Tag und Abend je Jahreszeit");  // ↳ Prüft „Tag und Abend je Jahreszeit“
        }  // ↳ Ende von Zählschleife
        Check(Songbook.Choose(9,true)==Songbook.All[0],"Rückfall bei unbekannter Jahreszeit");  // ↳ Prüft „Rückfall bei unbekannter Jahreszeit“
        int notes=0;  // ↳ Initialisiert notes mit 0
        foreach(var piece in Songbook.All){  // ↳ Verarbeitet jedes piece aus Songbook.All
            var problems=Songbook.Check(piece);  // ↳ Initialisiert problems mit Songbook.Check(piece)
            Check(problems.Count==0,piece.Key+" · "+string.Join(" ",problems));  // ↳ Prüft problems.Count==0
            double seconds=Songbook.Seconds(piece);  // ↳ Initialisiert seconds mit Songbook.Seconds(piece)
            Check(seconds is >=90 and <=140,$"{piece.Key} dauert {seconds:0} s");  // ↳ Prüft seconds is >=90 and <=140
            foreach(var step in Songbook.Steps(piece))if(step.Part.Lead.Length>0&&(step.Layers.Contains('l')||step.Layers.Contains('a')))  // ↳ Verarbeitet jedes step aus Songbook.Steps(piece)
                notes+=Songbook.Melody(piece,step.Part).Length;  // ↳ Ergänzt notes um Songbook.Melody(piece,step…
            // A quarter of the playing rate keeps the suite fast and still shows every fault of level or balance.
            const int rate=11025;  // ↳ Initialisiert rate mit 11025
            var tape=Songbook.Render(piece,0,rate);  // ↳ Initialisiert tape mit Songbook.Render(piece,0,rate)
            foreach(var channel in new[]{tape.Left,tape.Right})  // ↳ Verarbeitet jedes channel aus new[]{tape.Left,tape.Right}
                foreach(float x in channel)Check(float.IsFinite(x),piece.Key+" · Zahl");  // ↳ Verarbeitet jedes x aus channel
            var level=Synth.Measure(tape.Left,tape.Right);  // ↳ Initialisiert level mit Synth.Measure(tape.Left,tape.Right)
            Check(level.Rms>.01f&&level.Peak<1.2f&&Math.Abs(level.Balance)<.2f&&Math.Abs(level.Offset)<.01f,  // ↳ Prüft level.Rms>.01f&&level.Peak<1…
                $"{piece.Key} · Pegel {level.Peak:0.00}/{level.Rms:0.000} Balance {level.Balance:0.00}");  // ↳ Übergibt $"{piece.Key} · Pegel {level.Peak:0…
            int quiet=rate/5;  // ↳ Initialisiert quiet mit rate/5
            float tail=0;  // ↳ Initialisiert tail mit 0
            for(int i=tape.Frames-quiet;i<tape.Frames;i++)tail=Math.Max(tail,Math.Max(Math.Abs(tape.Left[i]),Math.Abs(tape.Right[i])));  // ↳ Wiederholt den Schritt, solange i<tape.Frames
            Check(tail<level.Peak*.03f,piece.Key+" · Ausklang");  // ↳ Prüft tail<level.Peak*.03f
        }  // ↳ Ende von Schleife über Songbook.All
        Check(notes>700,"Melodienoten "+notes);  // ↳ Prüft notes>700

        // What is written is what sounds: every melody note of one piece is found at its pitch and time.
        var song=Songbook.All.Single(p=>p.Key=="herbst-abend");  // ↳ Initialisiert song mit den eindeutigen Treffer aus Songbook.All
        var solo=Songbook.Render(song,0,Songbook.Rate,"l");  // ↳ Initialisiert solo mit Songbook.Render(song,0,Songbook.Rate,"l")
        int heard=0,written=0;  // ↳ Legt heard, written vom Typ int an
        foreach(var step in Songbook.Steps(song)){  // ↳ Verarbeitet jedes step aus Songbook.Steps(song)
            if(step.Part.Lead.Length==0||!(step.Layers.Contains('l')||step.Layers.Contains('a')))continue;  // ↳ Wechselt zum nächsten Durchlauf, falls step.Part.Lead.Length==0||!(step.Layers…
            foreach(var tone in Songbook.Melody(song,step.Part)){  // ↳ Verarbeitet jedes tone aus Songbook.Melody(song,step.Part)
                double at=Songbook.Time(song,step.FirstBar*song.Bar+tone.At);  // ↳ Initialisiert at mit Songbook.Time(song,step.FirstBar*song.Bar…
                int begin=(int)((at+.03)*solo.Rate),frames=(int)(Math.Min(.4,Songbook.Time(song,step.FirstBar*song.Bar+tone.At+tone.Length)-at-.04)*solo.Rate);  // ↳ Legt begin, frames vom Typ int an
                var window=solo.Left.AsSpan(begin,frames);  // ↳ Initialisiert window mit solo.Left.AsSpan(begin,frames)
                double pitch=Tone(window,solo.Rate,Synth.Midi(tone.Midi));  // ↳ Initialisiert pitch mit Tone(window,solo.Rate,Synth.Midi(tone.Midi…
                double beside=Math.Max(Tone(window,solo.Rate,Synth.Midi(tone.Midi+1)),Tone(window,solo.Rate,Synth.Midi(tone.Midi-1)));  // ↳ Initialisiert beside mit den größeren Wert aus (Tone(window,solo.Rate,Synth.Midi(tone…
                written++;  // ↳ Erhöht written um eins
                if(pitch>beside*3)heard++;  // ↳ Erhöht heard um eins, falls pitch>beside*3
            }  // ↳ Ende von Schleife über Songbook.Melody(song,step…
        }  // ↳ Ende von Schleife über Songbook.Steps(song)
        Check(written>=50&&heard>=written*.97,$"Gespielte Melodie {heard} von {written}");  // ↳ Prüft written>=50&&heard>=written*.97

        var first=Songbook.Pcm(Songbook.Choose(0,true),0);  // ↳ Initialisiert first mit Songbook.Pcm(Songbook.Choose(0,true),0)
        var again=Songbook.Pcm(Songbook.Choose(0,true),0);  // ↳ Initialisiert again mit Songbook.Pcm(Songbook.Choose(0,true),0)
        var other=Songbook.Pcm(Songbook.Choose(0,true),1);  // ↳ Initialisiert other mit Songbook.Pcm(Songbook.Choose(0,true),1)
        Check(first.AsSpan().SequenceEqual(again),"Gleiche Wiedergabe bei gleicher Variante");  // ↳ Prüft „Gleiche Wiedergabe bei gleicher Variante“
        Check(first.Length==other.Length&&!first.AsSpan().SequenceEqual(other),"Zweite Variante mit anderem Melodieinstrument");  // ↳ Prüft „Zweite Variante mit anderem Melodieinstrument“
        Check(first.Length==(int)Math.Ceiling((Songbook.Seconds(Songbook.Choose(0,true))+6.5)*Songbook.Rate)*4,"Stereo mit 16 Bit");  // ↳ Prüft „Stereo mit 16 Bit“
        int peak=0;double sum=0;long active=0;  // ↳ Initialisiert peak mit 0
        for(int i=0;i<first.Length;i+=2){  // ↳ Wiederholt den Schritt, solange i<first.Length
            int sample=BitConverter.ToInt16(first,i);  // ↳ Initialisiert sample mit BitConverter.ToInt16(first,i)
            peak=Math.Max(peak,Math.Abs(sample));  // ↳ Setzt peak auf den größeren Wert aus (peak,Math.Abs(sample))
            if(Math.Abs(sample)>30){sum+=(double)sample*sample;active++;}  // ↳ Führt den Zweig aus, wenn Math.Abs(sample)>30
        }  // ↳ Ende von Zählschleife
        double loud=10*Math.Log10(sum/active/(32768.0*32768.0));  // ↳ Initialisiert loud mit 10*Math.Log10(sum/active/(32768.0*32768.0)…
        Check(peak<=32767*Synth.Db(-1.5)+2&&loud is >-25 and <-20,$"Aussteuerung Spitze {peak} Lautheit {loud:0.0} dB");  // ↳ Prüft peak<=32767*Synth.Db(-1.5)…
        Console.WriteLine($"OK Saisonmusik · 8 Stücke, {notes} Melodienoten, Tonart, Takte und Akkordtöne geprüft, {heard} von {written} Noten im Klang wiedergefunden, Aussteuerung {loud:0.0} dB");  // ↳ Gibt $"OK Saisonmusik · 8 Stücke,… aus
    }  // ↳ Ende von Music

    static void Clips()  // ↳ Definiert die Aktion Clips
    {  // ↳ Beginn von Clips
        int loops=0,count=0;  // ↳ Legt loops, count vom Typ int an
        foreach(string key in Foley.Keys){  // ↳ Verarbeitet jedes key aus Foley.Keys
            var clip=Foley.Make(key);var twin=Foley.Make(key);  // ↳ Initialisiert clip mit Foley.Make(key)
            count++;  // ↳ Erhöht count um eins
            Check(clip.Left.AsSpan().SequenceEqual(twin.Left)&&(clip.Right==null||clip.Right.AsSpan().SequenceEqual(twin.Right)),key+" · gleiche Wiedergabe");  // ↳ Prüft clip.Left.AsSpan().SequenceEqual…
            Check(clip.Seconds is >.15f and <11,key+" · Länge");  // ↳ Prüft clip.Seconds is >.15f and <11
            Check((clip.Right!=null)==(key is "crickets" or "thunder" or "rumble"),key+" · Kanäle");  // ↳ Prüft (clip.Right!=null)==(key is…
            float peak=0;  // ↳ Initialisiert peak mit 0
            foreach(var channel in new[]{clip.Left,clip.Right??clip.Left})  // ↳ Verarbeitet jedes channel aus new[]{clip.Left,clip.Right??clip.Left}
                foreach(float x in channel){Check(float.IsFinite(x),key+" · Zahl");peak=Math.Max(peak,Math.Abs(x));}  // ↳ Verarbeitet jedes x aus channel
            Check(Math.Abs(peak-Foley.Peak)<.01f,key+" · Spitze "+peak);  // ↳ Prüft Math.Abs(peak-Foley.Peak)<.01f
            if(!clip.Loop){  // ↳ Führt den Zweig aus, wenn !clip.Loop
                Check(Math.Abs(clip.Left[0])<.02f&&Math.Abs(clip.Left[^1])<.02f,key+" · Anfang und Ende");  // ↳ Prüft Math.Abs(clip.Left[0])<…
                continue;  // ↳ Wechselt zum nächsten Durchlauf
            }  // ↳ Ende von Bedingung !clip.Loop
            loops++;  // ↳ Erhöht loops um eins
            // The step across the seam of a loop must not stand out from the steps inside it.
            var steps=new float[clip.Left.Length-1];  // ↳ Initialisiert steps mit new float[clip.Left.Length-1]
            for(int i=0;i<steps.Length;i++)steps[i]=Math.Abs(clip.Left[i+1]-clip.Left[i]);  // ↳ Wiederholt den Schritt, solange i<steps.Length
            Array.Sort(steps);  // ↳ Ruft Array.Sort mit steps auf
            Check(Math.Abs(clip.Left[0]-clip.Left[^1])<=steps[(int)(steps.Length*.999)]*1.2f+.002f,key+" · Naht");  // ↳ Prüft Math.Abs(clip.Left[0]-clip.Left…
        }  // ↳ Ende von Schleife über Foley.Keys
        Check(loops==Foley.Loops.Length&&count==Foley.Loops.Length+Foley.Calls.Length+Foley.Shots.Length,"Vollständige Liste");  // ↳ Prüft „Vollständige Liste“
        double Share(string key,double hz,double other){  // ↳ Definiert die lokale Funktion Share
            var wave=Foley.Make(key).Left;  // ↳ Initialisiert wave mit Foley.Make(key).Left
            return Tone(wave,Foley.Rate,hz)/Math.Max(1e-12,Tone(wave,Foley.Rate,other));  // ↳ Liefert Tone(wave,Foley.Rate,hz)/Math.Max(1e-12…
        }  // ↳ Ende von Share
        Check(Share("owl",640,3000)>50,"Eule ruft tief");  // ↳ Prüft „Eule ruft tief“
        Check(Share("crickets",4600,600)>50,"Grillen zirpen hoch");  // ↳ Prüft „Grillen zirpen hoch“
        Check(Share("rumble",90,3000)>50,"Donner grollt tief");  // ↳ Prüft „Donner grollt tief“
        // Energy of a band, sampled every 5 Hz. One frequency alone is too noisy for sounds made of filtered noise.
        double Band(string key,double from,double to,double start=0,double length=99){  // ↳ Mittlere Energie eines Frequenzbands, wahlweise nur in einem Zeitfenster.
            var wave=Foley.Make(key).Left;  // ↳ Linker Kanal des Klangs.
            int first=(int)(start*Foley.Rate),count=Math.Min(wave.Length-first,(int)(length*Foley.Rate));  // ↳ Zeitfenster in Abtastwerten, höchstens bis zum Ende.
            double sum=0;int steps=0;  // ↳ Summe und Zahl der Stützstellen.
            for(double hz=from;hz<=to;hz+=5){sum+=Tone(wave.AsSpan(first,count),Foley.Rate,hz);steps++;}  // ↳ Misst alle 5 Hz im Band.
            return sum/Math.Max(1,steps);  // ↳ Mittelwert über das Band.
        }  // ↳ Ende von Band
        Check(Band("whistle",690,790)>Band("whistle",2600,2700)*30&&Band("whistle",690,790)>Band("whistle",350,450)*30,"Wind pfeift als Ton um 730 Hz");  // ↳ Das Pfeifen ist ein Ton und kein breites Rauschen.
        Check(Band("spout",1000,1500)>Band("spout",6000,6500)*3&&Band("spout",1000,1500)>Band("spout",40,90)*10,"Brunnen plätschert hell und ohne Brummen");  // ↳ Strahl und Bläschen liegen im mittleren Band.
        Check(Band("compost",60,140,.22,.12)>Band("compost",60,140,.02,.12)*10,"Kompost landet dumpf");  // ↳ Erst schabt die Schaufel, dann folgt der tiefe Aufprall.
        Check(Band("mount",3300,3900,.19,.2)>Band("mount",150,450,.19,.2)*4&&Band("unbolt",3700,4300,.09,.2)>Band("unbolt",150,450,.09,.2)*4,"Ratsche rastet hell");  // ↳ Beim Montieren und Demontieren klicken die Rastungen deutlich über dem Klopfen.
        var cuckoo=Foley.Make("cuckoo").Left;  // ↳ Initialisiert cuckoo mit Foley.Make("cuckoo").Left
        int call=(int)(.05f*Foley.Rate),length=(int)(.15f*Foley.Rate),second=(int)(.37f*Foley.Rate);  // ↳ Legt call, length, second vom Typ int an
        Check(Tone(cuckoo.AsSpan(call,length),Foley.Rate,666)>Tone(cuckoo.AsSpan(call,length),Foley.Rate,538)*4&&  // ↳ Prüft „Kuckuck ruft erst hoch, dann tief“
            Tone(cuckoo.AsSpan(second,length),Foley.Rate,538)>Tone(cuckoo.AsSpan(second,length),Foley.Rate,666)*4,"Kuckuck ruft erst hoch, dann tief");  // ↳ Verknüpft die Teilausdrücke mit >
        try{Foley.Make("unbekannt");Check(false,"Unbekannter Klang");}catch(ArgumentException){}  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
        Console.WriteLine($"OK Klangerzeugung · {count} Klänge, {loops} nahtlose Schleifen, gleiche Wiedergabe, Spitzenpegel und Tonlagen, Windpfeifen als Ton, Brunnen ohne Brummen, dumpfer Kompost und helle Ratsche");  // ↳ Nennt auch die Tonproben der neuen Klänge.
    }  // ↳ Ende von Clips

    static Valley Moment(Valley v,int season,double hour,string weather,int date=4)  // ↳ Definiert Moment mit Rückgabetyp Valley
    {  // ↳ Beginn von Moment
        v.F.Calendar=season*v.F.Options.Length+date-1;v.F.Day=v.F.Calendar+1;v.F.Minutes=hour*60;v.F.Weather=weather;  // ↳ Setzt v.F.Calendar auf season*v.F.Options.Length+date-1
        return v;  // ↳ Liefert v
    }  // ↳ Ende von Moment

    static void Hearing()  // ↳ Definiert die Aktion Hearing
    {  // ↳ Beginn von Hearing
        var v=ValleyStore.Decode(File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory,"Fixtures","Schaugarten029.bloomtal")));  // ↳ Initialisiert v mit ValleyStore.Decode(File.ReadAllBytes(Path…
        Site One(string kind)=>v.S.Sites.First(site=>site.Kind==kind);  // ↳ Definiert die lokale Funktion One
        var home=v.Home;var lake=One("lake");var glass=One("glass");var coop=One("coop");var border=One("border");var station=One("pump");  // ↳ Initialisiert home mit v.Home
        Soundscape At(Site site,double dx=0)=>Soundscape.At(v,site.X+dx,site.Z);  // ↳ Definiert die lokale Funktion At
        float All(Soundscape s)=>s.Callers.Sum(c=>c.PerMinute);  // ↳ Definiert die lokale Funktion All

        // Listening never changes the farm.
        var before=ValleyStore.Encode(v);  // ↳ Initialisiert before mit ValleyStore.Encode(v)
        foreach(var site in v.S.Sites.Where(site=>site.Kind is "hut" or "lake" or "glass" or "coop" or "wood"))At(site);  // ↳ Verarbeitet jedes site aus v.S.Sites.Where(site=>site.Kind is "hut"…
        Soundscape.Footing(v,v.Player);  // ↳ Ruft Soundscape.Footing auf
        Check(ValleyStore.Encode(v).AsSpan().SequenceEqual(before),"Hören verändert den Hof nicht");  // ↳ Prüft „Hören verändert den Hof nicht“
        var dawn=At(Moment(v,0,6,"sun").Home);  // ↳ Initialisiert dawn mit At(Moment(v,0,6,"sun").Home)

        var noon=At(Moment(v,0,12,"sun").Home);  // ↳ Initialisiert noon mit At(Moment(v,0,12,"sun").Home)
        Check(dawn.Dawn>.8f&&noon.Dawn==0&&All(dawn)>All(noon)*1.6f&&dawn.Rate("blackbird")>noon.Rate("blackbird")*3,"Morgenchor");  // ↳ Prüft „Morgenchor“
        Check(noon.Rate("cuckoo")>0&&noon.Rate("chiff")>0&&noon.Rate("lark")>0&&noon.Rate("owl")==0&&noon.Crickets==0,"Frühling am Mittag");  // ↳ Prüft „Frühling am Mittag“
        Check(At(border).Bees.Level>.9f&&At(border,40).Bees.Level<At(border).Bees.Level,"Bienen an den Blüten");  // ↳ Prüft „Bienen an den Blüten“

        var wet=At(Moment(v,0,12,"rain").Home);  // ↳ Initialisiert wet mit At(Moment(v,0,12,"rain").Home)
        Check(wet.Rain>.3f&&noon.Rain==0&&All(wet)<All(noon)*.2f&&wet.Rate("sparrow")==0&&wet.Bees.Level==0,"Regen lässt Vögel und Bienen verstummen");  // ↳ Prüft „Regen lässt Vögel und Bienen verstummen“
        Check(wet.Drip.Level>.3f&&At(glass).Glass.Level>.5f&&wet.Frogs.Level>0&&wet.Storm==0==(v.Airflow.Gust<=11),"Regen an Dach, Glas und Teich");  // ↳ Prüft „Regen an Dach, Glas und Teich“
        Check(wet.Leaves.Level>noon.Leaves.Level,"Mehr Wind, mehr Laub");  // ↳ Prüft „Mehr Wind, mehr Laub“
        // The wind bed follows the local air: calm behind a wall, loud in a gap between buildings.
        var flow=v.Airflow;  // ↳ Initialisiert flow mit v.Airflow
        var outside=Enumerable.Range(0,72*72).Select(i=>new Cell(i%72-36,i/72-36)).Where(cell=>cell.Inside&&!v.Hall.Indoors(cell))  // ↳ Initialisiert outside mit ein Array aus Enumerable.Range(0,72*72).Select(i=>new…
            .Select(cell=>(Cell:cell,Air:v.Climate.WindAt(cell,flow))).ToArray();  // ↳ Ergänzt die Argumente von Enumerable.Range(0,72*72)…
        var lee=outside.MaxBy(place=>place.Air.Shelter);var gap=outside.MaxBy(place=>place.Air.Speed);  // ↳ Initialisiert lee mit outside.MaxBy(place=>place.Air.Shelter)
        float calm=Soundscape.At(v,lee.Cell.X+.5,lee.Cell.Z+.5).Wind,loud=Soundscape.At(v,gap.Cell.X+.5,gap.Cell.Z+.5).Wind;  // ↳ Legt calm, loud vom Typ float an
        Check(lee.Air.Shelter>.3f&&calm<loud*.8f&&calm>0,$"Wind im Windschatten leiser ({calm:0.00} gegen {loud:0.00})");  // ↳ Prüft lee.Air.Shelter>.3f&&calm<loud*…
        // The wind whistles in a jet of the wind map, louder and higher in a storm, and nowhere on a calm day.
        int Windy(double gust)=>Enumerable.Range(1,120).First(day=>Wind.At(v.S.Seed,day,"rain",12).Gust>gust);  // ↳ Erster Regentag mit Böen über dem Wert.
        void Day(int day,string weather){v.F.Day=day;v.F.Calendar=day-1;v.F.Minutes=720;v.F.Weather=weather;}  // ↳ Setzt Tag und Wetter direkt, Mittag.
        int stormy=Windy(15);Day(stormy,"rain");  // ↳ Ein Sturmtag mit Böen über 15 m/s.
        var storm=v.Airflow;  // ↳ Talwind an diesem Mittag.
        var jets=Enumerable.Range(0,72*72).Select(i=>new Cell(i%72-36,i/72-36)).Select(cell=>(Cell:cell,Air:v.Climate.WindAt(cell,storm)))  // ↳ Alle Felder des Hofs mit ihrem Wind.
            .Where(place=>place.Air.Character==AirCharacter.Jet).ToArray();  // ↳ Nur die Düsen der Windkarte.
        Check(jets.Length>0,"Düsen im Sturm");  // ↳ Ohne Düse gäbe es nichts zu pfeifen.
        var jet=jets.MaxBy(place=>place.Air.Gain);  // ↳ Die engste Düse des Hofs.
        var whistle=Soundscape.At(v,jet.Cell.X+.5,jet.Cell.Z+.5);  // ↳ Hörpunkt mitten in der Düse.
        Check(whistle.Whistle.Level>.3f&&Math.Abs(whistle.Whistle.X-(jet.Cell.X+.5f))<3&&Math.Abs(whistle.Whistle.Z-(jet.Cell.Z+.5f))<3,"Sturm pfeift in der Düse");  // ↳ Laut und an der Düse selbst.
        var quiet=Enumerable.Range(0,72*72).Select(i=>new Cell(i%72-36,i/72-36))  // ↳ Feld mit dem größten Abstand zur nächsten Düse.
            .MaxBy(cell=>jets.Min(place=>Math.Abs(place.Cell.X-cell.X)+Math.Abs(place.Cell.Z-cell.Z)));  // ↳ Abstand in Feldern, waagrecht und senkrecht.
        float far=jets.Min(place=>MathF.Sqrt(MathF.Pow(place.Cell.X-quiet.X,2)+MathF.Pow(place.Cell.Z-quiet.Z,2)));  // ↳ Luftlinie zur nächsten Düse in Metern.
        Check(far>=27&&Soundscape.At(v,quiet.X+.5,quiet.Z+.5).Whistle.Level==0,$"Weit weg von jeder Düse pfeift nichts ({far:0} m)");  // ↳ Über 24 m hinaus ist nichts mehr zu hören.
        int breezy=Enumerable.Range(1,120).First(day=>Wind.At(v.S.Seed,day,"rain",12) is {Gust:>6f and <8f} air&&air.Speed<storm.Speed*.6f);  // ↳ Ein Regentag mit frischem, aber nicht stürmischem Wind.
        Day(breezy,"rain");  // ↳ Derselbe Hörpunkt bei schwächerem Wind.
        var fresh=Soundscape.At(v,jet.Cell.X+.5,jet.Cell.Z+.5);  // ↳ Was der schwächere Wind aus der Düse macht.
        Check(fresh.Whistle.Level<whistle.Whistle.Level*.8f&&(fresh.Whistle.Level==0||fresh.WhistlePitch<whistle.WhistlePitch),  // ↳ Schwächerer Wind pfeift leiser und tiefer.
            $"Sturm pfeift lauter und höher ({whistle.Whistle.Level:0.00} und {whistle.WhistlePitch:0.00} gegen {fresh.Whistle.Level:0.00} und {fresh.WhistlePitch:0.00})");  // ↳ Nennt Pegel und Tonhöhe beider Tage.
        int still=Enumerable.Range(1,120).MinBy(day=>Wind.At(v.S.Seed,day,"sun",12).Gust);  // ↳ Der ruhigste Sonnentag.
        Day(still,"sun");  // ↳ Derselbe Hörpunkt bei fast stehender Luft.
        Check(v.Airflow.Gust<3&&Soundscape.At(v,jet.Cell.X+.5,jet.Cell.Z+.5).Whistle.Level==0,"Bei ruhigem Wetter pfeift keine Düse");  // ↳ Schwache Böen bringen keine Ritze zum Singen.
        Moment(v,0,12,"rain");  // ↳ Zurück zum Regen für die nächsten Proben.
        Check(At(station).Barrel.Level>.3f&&At(station,30).Barrel.Level==0,"Regen läuft in die Tonne der Regenstation");  // ↳ Prüft „Regen läuft in die Tonne der Regenstation“
        (v.S.Disconnected??=[]).Add(station.Id);  // ↳ Ergänzt station.Id in (v.S.Disconnected??=[])
        Check(At(station).Barrel.Level==0,"Geschlossener Zulauf bleibt still");  // ↳ Prüft „Geschlossener Zulauf bleibt still“
        v.S.Disconnected.Remove(station.Id);  // ↳ Entfernt station.Id aus v.S.Disconnected
        Moment(v,0,12,"sun");  // ↳ Ruft Moment auf
        Check(At(glass).Glass.Level==0&&At(home).Drip.Level==0&&At(home).Storm==0&&At(station).Barrel.Level==0,"Trockenes Wetter");  // ↳ Prüft „Trockenes Wetter“

        var night=At(Moment(v,1,22.5,"sun").Home);  // ↳ Initialisiert night mit At(Moment(v,1,22.5,"sun").Home)
        Check(night.Daylight<.05f&&night.Crickets>.7f&&night.Rate("owl")>0&&All(night)==night.Rate("owl")&&night.Frogs.Level>.2f,"Sommernacht");  // ↳ Prüft „Sommernacht“
        Check(At(lake).Frogs.Level>night.Frogs.Level*.99f&&At(lake).Shore.Level>At(lake,9).Shore.Level&&At(lake,40).Shore.Level==0&&At(lake,60).Frogs.Level==0,  // ↳ Prüft „Wasser wird mit dem Abstand leiser“
            "Wasser wird mit dem Abstand leiser");  // ↳ Übergibt "Wasser wird mit dem Abstand leiser"
        Check(At(Moment(v,1,10,"sun",3).Home).Rate("cuckoo")>0,"Kuckuck bis in den Frühsommer");  // ↳ Prüft „Kuckuck bis in den Frühsommer“
        var summer=At(Moment(v,1,15,"sun",10).Home);  // ↳ Initialisiert summer mit At(Moment(v,1,15,"sun",10).Home)
        Check(summer.Rate("swift")>0&&summer.Rate("cuckoo")==0&&summer.Crickets is >0 and <.4f,"Sommertag");  // ↳ Prüft „Sommertag“

        var autumn=At(Moment(v,2,12,"cloud").Home);  // ↳ Initialisiert autumn mit At(Moment(v,2,12,"cloud").Home)
        Check(autumn.Rate("crow")>noon.Rate("crow")&&autumn.Rate("robin")>noon.Rate("robin")&&autumn.Rate("cuckoo")==0&&autumn.Rate("swift")==0,"Herbst");  // ↳ Prüft „Herbst“

        var winter=At(Moment(v,3,12,"sun").Home);  // ↳ Initialisiert winter mit At(Moment(v,3,12,"sun").Home)
        Check(winter.Bees.Level==0&&winter.Crickets==0&&winter.Frogs.Level==0&&winter.Rate("cuckoo")==0&&winter.Rate("chiff")==0&&  // ↳ Prüft „Winter ist still“
            winter.Rate("finch")==0&&winter.Rate("lark")==0&&All(winter)<All(noon)*.5f&&winter.Leaves.Level<noon.Leaves.Level,"Winter ist still");  // ↳ Verknüpft die Teilausdrücke mit ==
        v.S.Water.SnowAtDawn=80;  // ↳ Setzt v.S.Water.SnowAtDawn auf 80
        Check(At(Moment(v,3,12,"snow").Home).Muffle>.7f&&Soundscape.Footing(v,v.Player)=="snow","Schnee dämpft und knirscht");  // ↳ Prüft „Schnee dämpft und knirscht“
        v.S.Water.SnowAtDawn=0;  // ↳ Setzt v.S.Water.SnowAtDawn auf 0
        Check(Soundscape.Footing(Moment(v,1,12,"rain"),v.Player) is "puddle" or "paving","Nasse Wege");  // ↳ Prüft „Nasse Wege“
        Check(Soundscape.Footing(Moment(v,1,12,"sun"),v.Player) is "grass" or "gravel" or "paving","Trockene Wege");  // ↳ Prüft „Trockene Wege“

        // The rooster crows where an adult cock lives, mostly at dawn.
        Moment(v,0,6,"sun");  // ↳ Ruft Moment auf
        Check(At(coop).Rate("rooster")==0,"Kein Hahn im Stall");  // ↳ Prüft „Kein Hahn im Stall“
        var flock=v.S.Flocks.First(group=>group.Id==coop.Id);  // ↳ Initialisiert flock mit v.S.Flocks.First(group=>group.Id==coop.Id)
        flock.Birds.Add(new(){Id=991,Male=true,Growth=Bird.Mature});  // ↳ Ergänzt new(){Id=991,Male=true,Growth… in flock.Birds
        float early=At(coop).Rate("rooster");  // ↳ Initialisiert early mit At(coop).Rate("rooster")
        Check(early>.5f&&early>At(Moment(v,0,13,"sun").By(coop.Id)!).Rate("rooster")*5,"Hahn kräht am Morgen");  // ↳ Prüft „Hahn kräht am Morgen“
        flock.Birds.RemoveAll(bird=>bird.Id==991);  // ↳ Ruft flock.Birds.RemoveAll mit bird=>bird.Id==991 auf

        // People standing together are heard as a murmur.
        Moment(v,1,11,"sun");  // ↳ Ruft Moment auf
        var player=v.Player;  // ↳ Initialisiert player mit v.Player
        Check(Soundscape.At(v,player.X,player.Z).Voices.Level==0,"Keine Stimmen ohne Gruppe");  // ↳ Prüft „Keine Stimmen ohne Gruppe“
        var places=v.S.People.Where(person=>person.Id>=2).Take(3).Select(person=>(person,person.At,person.Next)).ToArray();  // ↳ Initialisiert places mit ein Array aus v.S.People.Where(person=>person.Id>=2)…
        foreach(var (person,_,_) in places){person.At=new(player.At.X+2+person.Id,player.At.Z+3);person.Next=null;}  // ↳ Setzt Hearing fort
        var voices=Soundscape.At(v,player.X,player.Z).Voices;  // ↳ Initialisiert voices mit Soundscape.At(v,player.X,player.Z).Voices
        Check(voices.Level>=.5f&&Math.Abs(voices.X-player.X)<12,"Stimmen bei drei Menschen");  // ↳ Prüft „Stimmen bei drei Menschen“
        foreach(var (person,at,next) in places){person.At=at;person.Next=next;}  // ↳ Setzt Hearing fort

        // The well splashes while water runs from its spout, whoever pumps, and only then.
        var well=v.Well;var worker=v.S.People.First(person=>person.Id>=2);  // ↳ Der Hofbrunnen und eine Person aus dem Dorf.
        var (workerAt,workerNext,workerWork)=(worker.At,worker.Next,worker.Work);  // ↳ Merkt den Stand der Person für später.
        decimal stock=v.S.Water.Well;  // ↳ Merkt den Wasserstand des Brunnens.
        v.S.Water.Well=Math.Max(stock,20);  // ↳ Genug Wasser für die Probe.
        Check(Soundscape.At(v,well.X,well.Z).Well.Level==0,"Ohne Pumpen kein Plätschern");  // ↳ Ein ruhender Brunnen bleibt still.
        worker.At=well.Door;worker.Next=null;worker.Jobs.Insert(0,new("fill",well.Door,well.Id));  // ↳ Die Person steht zum Kannefüllen am Brunnen.
        float Splash(double share,double dx=0){  // ↳ Pegel des Brunnens bei einem Anteil der Arbeit und einem Abstand nach Osten.
            worker.Work=share*Valley.Length(worker.Jobs[0]);  // ↳ So weit ist die Arbeit gediehen.
            var heard=Soundscape.At(v,well.X+dx,well.Z).Well;  // ↳ Was am Hörpunkt ankommt.
            Check(heard.Level==Soundscape.WellAt(v,well.X+dx,well.Z).Level,"Brunnen im Hörmodell wie in der Einzelabfrage");  // ↳ Beide Wege liefern dasselbe.
            return heard.Level;  // ↳ Liefert den Pegel.
        }  // ↳ Ende von Splash
        Check(Splash(.5)>.8f&&Splash(.5,9)<Splash(.5)*.7f&&Splash(.5,9)>0&&Splash(.5,30)==0,"Brunnen plätschert und wird mit dem Abstand leiser");  // ↳ Laut am Brunnen, leiser in 9 m, still in 30 m.
        Check(Splash(.15)==0&&Splash(.85)==0,"Vor dem Strahl und danach still");  // ↳ Ansetzen und Abstellen sind nicht zu hören.
        worker.Jobs[0]=new("purify",well.Door,well.Id,Units:10);  // ↳ Wasser aufbereiten zapft ebenfalls am Brunnen.
        Check(Splash(.5)>.8f,"Auch beim Aufbereiten");  // ↳ Jeder Strahl am Brunnenrohr zählt.
        v.S.Water.Well=0;  // ↳ Der Brunnen ist leer.
        Check(Splash(.5)==0,"Leerer Brunnen bleibt still");  // ↳ Ohne Wasser läuft nichts aus dem Rohr.
        worker.Jobs.RemoveAt(0);(worker.At,worker.Next,worker.Work)=(workerAt,workerNext,workerWork);v.S.Water.Well=stock;  // ↳ Stellt Person und Brunnen wieder her.
        Console.WriteLine("OK Hörmodell · Morgenchor, Jahreszeiten, Regen, Regentonne, Windschatten, Windpfeifen in Düsen, Nacht, Schnee, Abstand zum Wasser, Hahn, Stimmen und Brunnen ohne Eingriff in den Hof");  // ↳ Nennt alle Teilproben des Hörmodells.
    }  // ↳ Ende von Hearing

    public static void Run()  // ↳ Definiert die Aktion Run
    {  // ↳ Beginn von Run
        Music();  // ↳ Ruft Music auf
        Clips();  // ↳ Ruft Clips auf
        Hearing();  // ↳ Ruft Hearing auf
    }  // ↳ Ende von Run
}  // ↳ Ende von SoundTests
