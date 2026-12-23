using Godot;  // ↳ Importiert Godot
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Main  // ↳ Definiert die Klasse Main
{  // ↳ Beginn von Main
    // Isolated renderer smoke test. Never read back a viewport or write media.
    IEnumerable<int> DetailChecks()  // ↳ Definiert DetailChecks mit Rückgabetyp IEnumerable<int>
    {  // ↳ Beginn von DetailChecks
        Must(Testing&&profiling&&DisplayServer.GetName()!="headless","Aktive Grafik erforderlich");  // ↳ Prüft „Aktive Grafik erforderlich“
        LoadWorld(Valley.Create(263));  // ↳ Ruft LoadWorld mit Valley.Create(263) auf
        SpecimenChecks();  // ↳ Ruft SpecimenChecks auf
        var tree=OrchardTree.Model(3,3,6,2,false,null,5);  // ↳ Initialisiert tree mit OrchardTree.Model(3,3,6,2,false,null,5)
        tree.Position=new(1.93f,0,-1.6f);  // ↳ Setzt tree.Position auf eine neue Instanz mit (1.93f,0,-1.6f)
        World.AddChild(tree);  // ↳ Hängt tree in den Szenenbaum ein
        foreach(var (key,n) in new[]{("berry",-1),("tomato",1)}){  // ↳ Setzt DetailChecks fort
            var model=Crops.Model(key,4,false,false,0);  // ↳ Initialisiert model mit Crops.Model(key,4,false,false,0)
            model.Position=new(n*1.13f,0,.38f);  // ↳ Setzt model.Position auf eine neue Instanz mit (n*1.13f,0,.38f)
            World.AddChild(model);  // ↳ Hängt model in den Szenenbaum ein
            Crops.Dress(model.GetNode<MeshInstance3D>("Kultur"),n>0?LeafState.Individuals:LeafState.Healthy);  // ↳ Ruft Crops.Dress auf
        }  // ↳ Ende von DetailChecks
        foreach(var (hour,weather) in new[]{(6.2f,"sun"),(14f,"rain"),(17f,"snow")}){  // ↳ Setzt DetailChecks fort
            V.F.Weather=weather;V.F.Minutes=hour*60;  // ↳ Setzt V.F.Weather auf weather
            World.Focus(new(0,.98f,-.29f),6.8f);World.Yaw=.18f;World.Pitch=.32f;  // ↳ Ruft World.Focus auf
            World.Camera(V,0,true);  // ↳ Ruft World.Camera auf
            for(int i=0;i<4;i++){World.Display(V,.27f,false);yield return 0;}  // ↳ Wiederholt den Schritt, solange i<4
        }  // ↳ Ende von DetailChecks
        Must(RenderingServer.GetRenderingInfo(RenderingServer.RenderingInfo.TotalDrawCallsInFrame)>0,"Leerer Grafiklauf");  // ↳ Prüft „Leerer Grafiklauf“
        foreach(var step in GardenViews())yield return step;  // ↳ Verarbeitet jedes step aus GardenViews()
        GD.Print($"OK DETAILANSICHT · {RenderingServer.GetCurrentRenderingMethod()} · {RenderingServer.GetVideoAdapterName()} · Sonne, Regen, Schnee, Früchte und Laub");  // ↳ Gibt $"OK DETAILANSICHT ·… aus
    }  // ↳ Ende von DetailChecks

    void SolarChecks()  // ↳ Definiert die Aktion SolarChecks
    {  // ↳ Beginn von SolarChecks
        float winter=SolarCycle.At(3,1,14,12).Height,summer=SolarCycle.At(1,1,14,12).Height;  // ↳ Legt winter, summer vom Typ float an
        Must(summer>winter+.5f&&winter>0,"Sonnenstand im Jahreslauf");  // ↳ Prüft „Sonnenstand im Jahreslauf“
        int count=0;  // ↳ Initialisiert count mit 0
        foreach(int length in new[]{1,7,14,28,365})  // ↳ Verarbeitet jedes length aus new[]{1,7,14,28,365}
        for(int q=0;q<4;q++){  // ↳ Wiederholt den Schritt, solange q<4
            for(int minute=0;minute<1440;minute+=3){  // ↳ Wiederholt den Schritt, solange minute<1440
                var sun=SolarCycle.At(q,1,length,minute/60f);  // ↳ Initialisiert sun mit SolarCycle.At(q,1,length,minute/60f)
                Must(sun.Direction.IsNormalized()&&sun.Direction.Y>0&&sun.Beam(0)>=sun.Beam(1)  // ↳ Prüft „Himmelslicht“
                    &&sun.Beam(1)>=0&&sun.Day is >=0 and <=1&&sun.Amber is >=0 and <=1,"Himmelslicht");  // ↳ Ergänzt die Argumente von Must
                count++;  // ↳ Erhöht count um eins
            }  // ↳ Ende von Zählschleife
            var dusk=SolarCycle.At(q,length,length,24);  // ↳ Initialisiert dusk mit SolarCycle.At(q,length,length,24)
            var dawn=SolarCycle.At((q+1)%4,1,length,0);  // ↳ Initialisiert dawn mit SolarCycle.At((q+1)%4,1,length,0)
            Must(dusk.Direction.DistanceTo(dawn.Direction)<.001f&&Mathf.Abs(dusk.Day-dawn.Day)<.001f,"Kalenderübergang");  // ↳ Prüft „Kalenderübergang“
        }  // ↳ Ende von Zählschleife
        GD.Print($"OK SONNENBOGEN · {count} Zeiten, vier Jahreszeiten, fünf Kalenderlängen und Übergang am Jahresende");  // ↳ Gibt $"OK SONNENBOGEN · {count}… aus
    }  // ↳ Ende von SolarChecks
}  // ↳ Ende von Main

public partial class Main  // ↳ Definiert die Klasse Main
{  // ↳ Beginn von Main
    static readonly string[] Skins=Haven.Library.Where(e=>e.Type=="Textur").Select(e=>e.Id).ToArray();  // ↳ Initialisiert Skins mit ein Array aus Haven.Library.Where(e=>e.Type=="Textur")…

    // Golden light belongs to bright mornings and late afternoons. The highest
    // sun of the day, dusk, a low winter arc, rain and snow stay neutral.
    IEnumerable<int> GoldenLightChecks()  // ↳ Definiert GoldenLightChecks mit Rückgabetyp IEnumerable<int>
    {  // ↳ Beginn von GoldenLightChecks
        int count=0;  // ↳ Initialisiert count mit 0
        foreach(int length in new[]{1,7,14,28,365})  // ↳ Verarbeitet jedes length aus new[]{1,7,14,28,365}
        for(int q=0;q<4;q++){  // ↳ Wiederholt den Schritt, solange q<4
            float peak=SolarCycle.At(q,1,length,12.05f).Height,early=0,late=0;  // ↳ Legt peak, early, late vom Typ float an
            for(int minute=0;minute<1440;minute+=3){  // ↳ Wiederholt den Schritt, solange minute<1440
                var sun=SolarCycle.At(q,1,length,minute/60f);  // ↳ Initialisiert sun mit SolarCycle.At(q,1,length,minute/60f)
                float share=sun.Golden(peak,.06f,0);  // ↳ Initialisiert share mit sun.Golden(peak,.06f,0)
                Must(share is >=0 and <=1&&(share==0||sun.Height>.2599f&&sun.Height<.901f*peak)  // ↳ Prüft „Goldanteil im Tageslauf“
                    &&sun.Golden(peak,.7f,0)==0&&sun.Golden(peak,.06f,1)==0,"Goldanteil im Tageslauf");  // ↳ Ergänzt die Argumente von Must
                if(minute<723)early=Math.Max(early,share);else late=Math.Max(late,share);  // ↳ Setzt early auf den größeren Wert aus (early,share), falls minute<723
                count++;  // ↳ Erhöht count um eins
            }  // ↳ Ende von Zählschleife
            Must(SolarCycle.At(q,1,length,12.05f).Golden(peak,.06f,0)==0,"Neutraler Tageshöchststand");  // ↳ Prüft „Neutraler Tageshöchststand“
            if(length>1)Must(q switch{1=>early>.99f&&late>.99f,3=>early==0&&late==0,  // ↳ Prüft q switch{1=>early>.99f&&late>…, falls length>1
                _=>early is >.5f and <.85f&&late is >.5f and <.85f},$"Goldanteil nach Jahreszeit {length} {q} {early} {late}");  // ↳ Für _ gilt early is >.5f and <.85f&&late is >.5f and…
        }  // ↳ Ende von Zählschleife
        // The scene hands the same share to the lens as the weather changes.
        LoadWorld(Example());World.MorningView(V);  // ↳ Ruft LoadWorld mit Example() auf
        var seen=new List<float>();  // ↳ Initialisiert seen mit ein neues Objekt vom Typ List<float>
        foreach(var (hour,sky) in new[]{(7.63f,"sun"),(12.05f,"sun"),(17.5f,"sun"),(20.5f,"sun"),(7.63f,"rain")}){  // ↳ Setzt GoldenLightChecks fort
            V.F.Minutes=hour*60;V.F.Weather=sky;  // ↳ Setzt V.F.Minutes auf hour*60
            for(int i=0;i<4;i++){World.Display(V,.84f,false);yield return 0;}  // ↳ Wiederholt den Schritt, solange i<4
            seen.Add(World.GoldenLight);  // ↳ Ergänzt World.GoldenLight in seen
        }  // ↳ Ende von GoldenLightChecks
        Must(seen[0]>.99f&&seen[1]==0&&seen[2] is >.2f and <.7f&&seen[3]==0&&seen[4]==0,"Goldlicht im Schaugarten "+string.Join(" ",seen));  // ↳ Prüft seen[0]>.99f&&seen[1]==0&&seen[2…
        GD.Print($"OK GOLDLICHT · {count} Zeiten, vier Jahreszeiten, Schaugarten am Morgen und späten Nachmittag golden, Tageshöchststand, Dämmerung, Winter, Regen und Schnee neutral");  // ↳ Gibt $"OK GOLDLICHT · {count} Zeiten,… aus
    }  // ↳ Ende von GoldenLightChecks

    // Abendsonne im Gegenlicht (BP-103.06): Goldton und Abenddunst der tiefen
    // Sonne, Belichtung zur Sonne hin und neutrale Gegenproben ohne Bildausgabe.
    IEnumerable<int> EveningLightChecks()  // ↳ Läuft in der Grafikprobe direkt nach dem Goldlicht.
    {  // ↳ Beginn der Abendprobe.
        int count=0;  // ↳ Zählt die geprüften Zeitpunkte.
        foreach(int length in new[]{1,7,14,28,365})  // ↳ Alle wählbaren Kalenderlängen.
        for(int q=0;q<4;q++){  // ↳ Frühling, Sommer, Herbst und Winter.
            float peak=SolarCycle.At(q,1,length,12.05f).Height,evening=0;  // ↳ Tageshöchststand und stärkster Abendanteil.
            for(int minute=0;minute<1440;minute+=3){  // ↳ Ganzer Tag in Schritten von drei Minuten.
                var sun=SolarCycle.At(q,1,length,minute/60f);  // ↳ Sonnenstand dieses Zeitpunkts.
                float glow=sun.Glow(peak,.06f,0);  // ↳ Anteil an einem klaren Tag ohne Schnee.
                Must(glow is >=0 and <=1&&(glow==0||sun.Height>-.0201f&&sun.Height<.4801f)  // ↳ Nur tiefe Sonne über dem Horizont, nie zum Tageshöchststand.
                    &&sun.Glow(peak,.7f,0)==0&&sun.Glow(peak,.06f,1)==0,"Abendgold im Tageslauf");  // ↳ Bedeckter Himmel und Schneedecke bleiben neutral.
                if(minute>=723)evening=Math.Max(evening,glow);  // ↳ Merkt den Abend nach dem Tageshöchststand.
                count++;  // ↳ Zählt den Zeitpunkt.
            }  // ↳ Ende des Tageslaufs.
            if(length>1)Must(q==3?evening==0:evening>.95f,$"Abendgold nach Jahreszeit {length} {q} {evening}");  // ↳ Der flache Winterbogen bleibt neutral. Eine eintägige Jahreszeit durchläuft ein Vierteljahr an einem Tag und zählt wie beim Goldlicht nicht.
        }  // ↳ Ende der Jahreszeiten.
        LoadWorld(Example());World.MorningView(V);  // ↳ Schaugarten in der üblichen Schrägsicht.
        var start=(V.F.Minutes,V.F.Weather);  // ↳ Uhrzeit und Wetter für die Rückgabe merken.
        // Die Uhrzeit folgt der Sonnenhöhe von etwa sieben Grad, damit die Probe
        // für jede Kalenderlänge des Schaugartens dieselbe Lage prüft.
        float Clock(int from,int step){  // ↳ Sucht ab einer Minute die erste Zeit mit tiefer Sonne.
            for(int m=from;m is >0 and <1440;m+=step)  // ↳ Läuft vom Mittag zum Abend oder zum Morgen.
                if(SolarCycle.At(V.F.Season,V.F.Date,V.F.Options.Length,m/60f).Height<.12f)return m;  // ↳ Erste Minute unter etwa sieben Grad.
            return -1;  // ↳ Kein Sonnenuntergang an diesem Tag.
        }  // ↳ Ende der Suche.
        float dusk=Clock(723,1),dawn=Clock(723,-1);  // ↳ Abend und Morgen mit gleicher Sonnenhöhe.
        Must(dusk>1000&&dawn is >0 and <450,$"Tiefe Sonne im Schaugarten {dusk} {dawn}");  // ↳ Sommerabend nach 16:40 Uhr, Morgen vor 7:30 Uhr.
        (float Gold,float Haze,float Back,float Exposure) Seen()=>(World.GoldenLight,World.DuskHaze,World.Backlight,World.Exposure);  // ↳ Werte des zuletzt gezeigten Bildes.
        IEnumerable<int> Show(float minute,string sky,float? yaw){  // ↳ Stellt Zeit, Wetter und Blickrichtung ein.
            V.F.Minutes=minute;V.F.Weather=sky;  // ↳ Uhrzeit und Wetter des Schaugartens.
            World.MorningView(V);  // ↳ Übliche Schrägsicht zum Gewächshaus.
            if(yaw is float turn){World.Yaw=turn;World.Camera(V,0,true);}  // ↳ Dreht die Kamera um das gleiche Ziel.
            for(int i=0;i<4;i++){World.Display(V,.84f,false);yield return 0;}  // ↳ Wolken und Licht stellen sich in vier Bildern ein.
        }  // ↳ Ende der Einstellung.
        var west=SolarCycle.At(V.F.Season,V.F.Date,V.F.Options.Length,dusk/60).Direction;  // ↳ Richtung zur Abendsonne.
        float facing=Mathf.Atan2(-west.X,-west.Z);  // ↳ Kamerawinkel mit der Blickrichtung genau zur Sonne.
        foreach(var step in Show(dusk,"sun",null))yield return step;  // ↳ Übliche Schrägsicht am Abend.
        var usual=Seen();  // ↳ Abendsonne links vorn wie im Zielbild.
        foreach(var step in Show(dusk,"sun",facing))yield return step;  // ↳ Blick genau zur Sonne.
        var toward=Seen();  // ↳ Volles Gegenlicht.
        foreach(var step in Show(dusk,"sun",facing+Mathf.Pi))yield return step;  // ↳ Blick von der Sonne weg.
        var away=Seen();  // ↳ Die Sonne steht hinter der Kamera.
        Must(toward.Gold>.75f&&toward.Haze>.25f&&toward.Back>.9f&&away.Back==0&&usual.Back>.3f,  // ↳ Goldton, Dunst und Gegenlicht am klaren Abend.
            $"Abendsonne im Gegenlicht {toward} {usual} {away}");  // ↳ Nennt alle drei Blickrichtungen.
        Must(toward.Exposure>away.Exposure+.26f&&usual.Exposure>away.Exposure+.09f  // ↳ Die Belichtung öffnet sich nur zur Sonne hin.
            &&Math.Abs(toward.Gold-away.Gold)<.001f&&Math.Abs(toward.Haze-away.Haze)<.001f,  // ↳ Farbton und Dunst hängen nicht von der Blickrichtung ab.
            $"Belichtung im Gegenlicht {toward.Exposure} {usual.Exposure} {away.Exposure}");  // ↳ Nennt die drei Belichtungen.
        foreach(var step in Show(dusk,"rain",facing))yield return step;  // ↳ Gleicher Blick bei Regen.
        var rain=Seen();  // ↳ Bedeckter Abend.
        Must(rain.Gold==0&&rain.Haze==0&&rain.Back==0&&rain.Exposure<toward.Exposure,$"Regenabend neutral {rain}");  // ↳ Ohne Sonne kein Goldton, kein Abenddunst und kein Gegenlicht.
        foreach(var step in Show(dawn,"sun",facing+Mathf.Pi))yield return step;  // ↳ Tiefe Morgensonne zum Vergleich.
        var morning=Seen();  // ↳ Der Morgen behält seinen eigenen Dunst.
        Must(morning.Gold>.75f&&morning.Haze==0,$"Morgensonne ohne Abenddunst {morning}");  // ↳ Goldton auch beim Aufgang, Abenddunst nur nach Mittag.
        (V.F.Minutes,V.F.Weather)=start;  // ↳ Uhrzeit und Wetter wie vor der Probe.
        World.MorningView(V);  // ↳ Kamera wieder in der üblichen Schrägsicht.
        var de=System.Globalization.CultureInfo.GetCultureInfo("de-DE");  // ↳ Deutsche Zahlen im Protokoll.
        string Clockface(float m)=>$"{(int)m/60}:{(int)m%60:00}";  // ↳ Uhrzeit für das Protokoll.
        GD.Print($"OK ABENDSONNE · {count} Zeiten, vier Jahreszeiten, Goldton und Dunst der tiefen Sonne bis zum Untergang, Winter, Wolken und Schnee neutral · Schaugarten {Clockface(dusk)} Uhr: Belichtung zur Sonne {toward.Exposure.ToString("0.00",de)}, übliche Sicht {usual.Exposure.ToString("0.00",de)}, abgewandt {away.Exposure.ToString("0.00",de)} · Regen neutral · Morgen {Clockface(dawn)} Uhr ohne Abenddunst");  // ↳ Fasst die Probe zusammen.
    }  // ↳ Ende der Abendprobe.

    // Stehendes Wasser in der Wiese spiegelt das Gold der tiefen Sonne nur, wenn der
    // gespiegelte Blick zur Sonne zeigt. Die Probe rechnet mit der echten Kamera und
    // Sonne und liest dieselben Ausdrücke im Geländeshader (BP-103.03).
    IEnumerable<int> PuddleSkyChecks()  // ↳ Läuft in der Grafikprobe nach der Abendsonne.
    {  // ↳ Beginn der Pfützenprobe.
        string ground=Landscape.Grass;  // ↳ Quelltext des Geländeshaders mit dem Wasserfilm.
        Must(ground.Contains("float sunward=pow(clamp(dot(ray,normalize(bp_light.xyz+vec3(0.,.0001,0.))),0.,1.),3.);")  // ↳ Goldanteil aus dem Winkel zwischen gespiegeltem Blick und Sonne.
            &&ground.Contains("sky=mix(sky,vec3(.79,.742,.61),.62*low_sun*sunward);")&&!ground.Contains(".62*low_sun);"),"Gold im Wasser nur zur Sonne");  // ↳ Kein Gold mehr ohne Blickrichtung.
        Must(ground.Contains("film*(.18+.56*glint)*(1.-step(.5,bp_reflections))")&&ground.Contains("if(film>.023&&bp_reflections>.5){")  // ↳ Matter Ton nur bei „Aus“, Himmel ab „Himmel“ in jeder Entfernung.
            &&ground.Contains("mix(.18+.56*glint,.78+.2*glint,mirror)"),"Himmelston nach Spiegelungsstufe");  // ↳ Ferne Pfützen spiegeln so stark wie vorher der matte Ton.
        LoadWorld(Example());World.MorningView(V);  // ↳ Schaugarten in der Startansicht.
        var start=(V.F.Minutes,V.F.Weather);  // ↳ Uhrzeit und Wetter für die Rückgabe merken.
        (float Old,float New) Gold(float minute){  // ↳ Anteil des blassen Golds vor und nach der Änderung in der Bildmitte.
            var sun=SolarCycle.At(V.F.Season,V.F.Date,V.F.Options.Length,minute/60f).Direction.Normalized();  // ↳ Richtung zur Sonne wie bp_light.
            var ahead=-World.Eye.GlobalBasis.Z;  // ↳ Blickrichtung der Kamera.
            var ray=new Vector3(ahead.X,-ahead.Y,ahead.Z);  // ↳ An der waagrechten Wasserfläche gespiegelt.
            float low=1-Mathf.SmoothStep(.252f,.828f,sun.Y);  // ↳ Wie low_sun im Shader bei klarem Himmel.
            float toward=MathF.Pow(Math.Clamp(ray.Dot(sun),0,1),3);  // ↳ Wie sunward im Shader.
            return (.62f*low,.62f*low*toward);  // ↳ Mischanteil des Golds im gespiegelten Himmel.
        }  // ↳ Ende der Rechnung.
        IEnumerable<int> Show(float minute,float? yaw){  // ↳ Stellt Uhrzeit und Blickrichtung ein.
            V.F.Minutes=minute;V.F.Weather="sun";  // ↳ Klarer Himmel wie in der Startansicht.
            World.MorningView(V);  // ↳ Übliche Schrägsicht zum Gewächshaus.
            if(yaw is float turn){World.Yaw=turn;World.Camera(V,0,true);}  // ↳ Dreht die Kamera um das gleiche Ziel.
            for(int i=0;i<4;i++){World.Display(V,.84f,false);yield return 0;}  // ↳ Kamera und Licht stellen sich in vier Bildern ein.
        }  // ↳ Ende der Einstellung.
        float morning=(float)start.Minutes;  // ↳ Uhrzeit der Startansicht in Minuten.
        foreach(var step in Show(morning,null))yield return step;  // ↳ Startansicht mit der Morgensonne im Rücken.
        var dawn=Gold(morning);  // ↳ Goldanteil der Startansicht.
        float sweep=0;  // ↳ Höchster Goldanteil der Startansicht am ganzen Vormittag.
        for(int minute=0;minute<723;minute+=3)  // ↳ Die Kamera bleibt, nur die Sonne wandert.
            if(SolarCycle.At(V.F.Season,V.F.Date,V.F.Options.Length,minute/60f).Height>0)sweep=Math.Max(sweep,Gold(minute).New);  // ↳ Nachts folgt das Licht dem Mond und der Himmel im Wasser ist dunkel.
        float dusk=-1;  // ↳ Erste Minute nach Mittag mit tiefer Sonne.
        for(int minute=723;minute<1440&&dusk<0;minute++)  // ↳ Läuft vom Mittag zum Abend.
            if(SolarCycle.At(V.F.Season,V.F.Date,V.F.Options.Length,minute/60f).Height<.12f)dusk=minute;  // ↳ Sonne unter etwa sieben Grad.
        Must(dusk>1000,$"Tiefe Abendsonne im Schaugarten {dusk}");  // ↳ Sommerabend nach 16:40 Uhr.
        var west=SolarCycle.At(V.F.Season,V.F.Date,V.F.Options.Length,dusk/60).Direction;  // ↳ Richtung zur Abendsonne.
        float facing=Mathf.Atan2(-west.X,-west.Z);  // ↳ Kamerawinkel genau zur Sonne.
        foreach(var step in Show(dusk,facing))yield return step;  // ↳ Blick zur Abendsonne.
        var toward=Gold(dusk);  // ↳ Wasser spiegelt den Himmel neben der Sonne.
        foreach(var step in Show(dusk,facing+Mathf.Pi))yield return step;  // ↳ Blick von der Sonne weg.
        var away=Gold(dusk);  // ↳ Wasser spiegelt den abgewandten Himmel.
        foreach(var step in Show(dusk,null))yield return step;  // ↳ Übliche Schrägsicht am Abend.
        var usual=Gold(dusk);  // ↳ Sonne links vorn wie im Zielbild.
        Must(dawn.Old>.3f&&dawn.New<.01f&&sweep<.02f,$"Morgenpfützen spiegeln Blau {dawn} {sweep}");  // ↳ Vorher mischte die Startansicht ein Drittel Gold in den Himmel.
        Must(toward.New>.3f&&away.New<.001f&&usual.New<toward.New&&usual.New>away.New,$"Abendpfützen golden zur Sonne {toward} {usual} {away}");  // ↳ Gold nur im Gegenlicht.
        (V.F.Minutes,V.F.Weather)=start;  // ↳ Uhrzeit und Wetter wie vor der Probe.
        World.MorningView(V);  // ↳ Kamera wieder in der Startansicht.
        var de=System.Globalization.CultureInfo.GetCultureInfo("de-DE");  // ↳ Deutsche Zahlen im Protokoll.
        string Share(float x)=>x.ToString("0.00",de);  // ↳ Anteil mit zwei Nachkommastellen.
        string Clockface(float m)=>$"{(int)m/60}:{(int)m%60:00}";  // ↳ Uhrzeit für das Protokoll.
        GD.Print($"OK PFÜTZENHIMMEL · Wiesenwasser spiegelt Gold nur zur tiefen Sonne · Startansicht {Clockface(morning)} Uhr: Goldanteil {Share(dawn.Old)} vorher, {Share(dawn.New)} jetzt, ganzer Vormittag höchstens {Share(sweep)} · Abend {Clockface(dusk)} Uhr: zur Sonne {Share(toward.New)}, übliche Sicht {Share(usual.New)}, abgewandt {Share(away.New)} · matter Wasserton nur bei „Spiegelungen: Aus“");  // ↳ Belegzeile der Pfützenprobe.
    }  // ↳ Ende der Pfützenprobe.

    // Klarglas wie im Zielbild: Regenperlen, die kleiner als etwa anderthalb Bildpunkte wären, verschwinden,
    // statt als weißes Punkteraster über dem Glasdach zu liegen. Aus der Nähe bleiben sie als Perlen. Die Probe
    // rechnet die Perlengröße mit der echten Kamera auf jedem Glasdreieck des Gewächshauses nach, so wie fwidth
    // im Shader, und liest dieselben Ausdrücke im Klarglas und im Fensterglas (BP-021.04).
    IEnumerable<int> GlassClarityChecks()  // ↳ Läuft in der Grafikprobe nach den Pfützen.
    {  // ↳ Beginn der Glasprobe.
        LoadWorld(Example());World.MorningView(V);  // ↳ Schaugarten in der Startansicht.
        var start=(V.F.Minutes,V.F.Weather);  // ↳ Uhrzeit und Wetter für die Rückgabe merken.
        var site=V.S.Sites.Where(s=>s.Kind=="glass").MinBy(s=>WorldView.Locate(s).DistanceTo(World.Target))!;  // ↳ Das Gewächshaus der Startansicht.
        for(int i=0;i<4;i++){World.Display(V,.84f,false);yield return 0;}  // ↳ Kamera und Modelle stellen sich in vier Bildern ein.
        var model=(MeshInstance3D)World.ModelOf(site.Id)!;  // ↳ Gewächshaus im Bild.
        int surface=Enumerable.Range(0,model.Mesh.GetSurfaceCount()).Single(i=>model.Mesh.SurfaceGetMaterial(i).ResourceName=="Klarglas");  // ↳ Genau eine Klarglasfläche.
        string clear=((ShaderMaterial)model.Mesh.SurfaceGetMaterial(surface)).Shader.Code;  // ↳ Shader, mit dem das Glasdach wirklich gezeichnet wird.
        var house=(MeshInstance3D)Architecture.Model("house");  // ↳ Fensterglas eines Wohnhauses zum Vergleich.
        string pane;  // ↳ Shader der Wohnhausfenster.
        try{pane=Enumerable.Range(0,house.Mesh.GetSurfaceCount()).Select(i=>house.Mesh.SurfaceGetMaterial(i)).OfType<ShaderMaterial>().Single(m=>m.ResourceName=="Fenster").Shader.Code;}  // ↳ Genau ein Fensterglas.
        finally{house.Free();}  // ↳ Das Vergleichsmodell hängt nicht im Bild.
        foreach(string code in new[]{clear,pane})  // ↳ Beide Glasarten teilen die Perlenregel.
            Must(code.Contains("float blur=length(fwidth(pane*vec2(14.,10.)));")  // ↳ Tropfenzellen je Bildpunkt aus der Bildschirmableitung.
                &&code.Contains("float speck=(1.-smoothstep(.001,.007+.009*id,h))*step(.55,id)*(1.-smoothstep(.05,.15,blur));")  // ↳ Perlen nach Bildpunktgröße, knapp jede zweite Zelle.
                &&!code.Contains("*step(.32,id);"),"Perlen nach Bildpunktgröße");  // ↳ Vorher trugen zwei von drei Zellen eine Perle in jeder Größe.
        Must(clear.Contains("glass*=mix(vec3(.72,.79,.69),vec3(1.1),sky)")&&!clear.Contains("vec3(1.11,1.162,1.358)"),"Himmel im Glas ohne Blauverstärkung");  // ↳ Kein bläulich milchiger Schleier.
        Must(clear.Contains("ALPHA=clamp(.012+.35*f+.3*drop+.1*condensation+.14*stain+.05*seal+")  // ↳ Grundtrübung, Perlen, Beschlag und Dichtrand halb so deckend.
            &&clear.Contains("fleeting*(.012+.28*glimmer+.029*sheet)+.18*sheen+.157*caulk,.034,.89);")  // ↳ Dachschimmer und Walzglanz halb so deckend.
            &&clear.Contains("sparkle*.85+.2*drop+")&&clear.Contains("(.35*facet+.25*drop+"),"Klare Scheibe mit schwachen Perlen");  // ↳ Perlen leuchten kaum noch von selbst.
        Must(!pane.Contains("ALPHA="),"Fensterglas bleibt undurchsichtig");  // ↳ Wohnhausfenster zeigen weiter ihren gemalten Raum.
        using var arrays=model.Mesh.SurfaceGetArrays(surface);  // ↳ Dreiecke der Glasscheiben.
        var points=arrays[(int)Mesh.ArrayType.Vertex].AsVector3Array();  // ↳ Eckpunkte im Modell.
        var normals=arrays[(int)Mesh.ArrayType.Normal].AsVector3Array();  // ↳ Flächennormalen im Modell.
        var order=arrays[(int)Mesh.ArrayType.Index].AsInt32Array();  // ↳ Je drei Eckpunkte bilden ein Dreieck.
        float height=GetViewport().GetVisibleRect().Size.Y;  // ↳ Bildhöhe dieses Laufs.
        Vector2 Pane(int k){var n=normals[k].Abs();var v=points[k];return new(n.X>.65f?v.Z:v.X,v.Y/Math.Max(.31f,new Vector2(n.X,n.Z).Length()));}  // ↳ Glaskoordinaten wie im Vertexshader, ohne den festen Versatz.
        (float Old,float New,float Blur,float Area) Beads(){  // ↳ Mittlere Sichtbarkeit der Perlen auf dem sichtbaren Glas.
            double area=0,before=0,after=0;var blurs=new List<(float blur,double area)>();  // ↳ Summen nach Bildfläche.
            for(int k=0;k+2<order.Length;k+=3){  // ↳ Jedes Glasdreieck.
                int a=order[k],b=order[k+1],c=order[k+2];  // ↳ Die drei Eckpunkte.
                var world=new[]{a,b,c}.Select(i=>model.GlobalTransform*points[i]).ToArray();  // ↳ Eckpunkte in der Welt.
                if(world.Any(World.Eye.IsPositionBehind))continue;  // ↳ Hinter der Kamera liegt nichts im Bild.
                var screen=world.Select(World.Eye.UnprojectPosition).ToArray();  // ↳ Eckpunkte im Bild.
                var centre=(screen[0]+screen[1]+screen[2])/3;  // ↳ Mitte des Dreiecks im Bild.
                if(!GetViewport().GetVisibleRect().HasPoint(centre))continue;  // ↳ Nur Glas im Bildausschnitt zählt.
                Vector2 s1=screen[1]-screen[0],s2=screen[2]-screen[0];  // ↳ Kanten im Bild.
                float det=s1.X*s2.Y-s1.Y*s2.X;  // ↳ Doppelte Bildfläche des Dreiecks.
                if(Math.Abs(det)<.5f)continue;  // ↳ Kantenansicht ohne Fläche.
                Vector2 p1=(Pane(b)-Pane(a))*new Vector2(14,10),p2=(Pane(c)-Pane(a))*new Vector2(14,10);  // ↳ Kanten in Tropfenzellen.
                // Ableitung der Zellen nach den Bildachsen aus beiden Kanten, wie dFdx und dFdy im Shader.
                Vector2 dx=(p1*s2.Y-p2*s1.Y)/det,dy=(p2*s1.X-p1*s2.X)/det;  // ↳ Zellen je Bildpunkt nach rechts und nach unten.
                float blur=new Vector2(Math.Abs(dx.X)+Math.Abs(dy.X),Math.Abs(dx.Y)+Math.Abs(dy.Y)).Length()*height/1080;  // ↳ fwidth bei 1920 × 1080 Bildpunkten.
                float far=1-Mathf.SmoothStep(10,31,World.Eye.GlobalPosition.DistanceTo((world[0]+world[1]+world[2])/3));  // ↳ Bisherige Abblendung nach Entfernung bleibt.
                double share=Math.Abs(det)/2;  // ↳ Bildfläche in Bildpunkten.
                area+=share;before+=share*far;after+=share*far*(1-Mathf.SmoothStep(.05f,.15f,blur));blurs.Add((blur,share));  // ↳ Vorher nur nach Entfernung, jetzt auch nach Bildpunktgröße.
            }  // ↳ Ende der Dreiecke.
            Must(area>0,"Glasdach im Bild");  // ↳ Ohne sichtbares Glas wäre die Rechnung leer.
            double half=area/2,sum=0;float middle=0;  // ↳ Mittlere Zellgröße nach Fläche.
            foreach(var (blur,share) in blurs.OrderBy(x=>x.blur)){sum+=share;if(sum>=half){middle=blur;break;}}  // ↳ Hälfte der Glasfläche liegt darunter.
            return ((float)(before/area),(float)(after/area),middle,(float)area);  // ↳ Sichtbarkeit vorher, jetzt, Median und Fläche.
        }  // ↳ Ende der Rechnung.
        var morning=Beads();  // ↳ Startansicht, das Glasdach liegt rund 12 m vor der Kamera.
        World.Yaw=.34f;World.Pitch=.85f;World.Distance=3.5f;World.Look=World.Target=WorldView.Locate(site)+Vector3.Up*2.2f;  // ↳ Nahansicht von oben auf das Glasdach.
        World.Camera(V,0,true);  // ↳ Kamera sofort an den neuen Platz.
        for(int i=0;i<4;i++){World.Display(V,.84f,false);yield return 0;}  // ↳ Vier Bilder zum Einstellen.
        var close=Beads();  // ↳ Nahansicht aus 3,5 m.
        Must(morning.Old>.5f&&morning.New<.02f&&morning.Blur>.15f,$"Startansicht ohne Punkteraster {morning}");  // ↳ Vorher lag auf über der Hälfte des Glases ein Perlenraster.
        Must(close.New>.5f&&close.Blur<.1f,$"Perlen aus der Nähe {close}");  // ↳ Aus der Nähe bleibt das Glas nach Regen sichtbar nass.
        (V.F.Minutes,V.F.Weather)=start;  // ↳ Uhrzeit und Wetter wie vor der Probe.
        World.MorningView(V);  // ↳ Kamera wieder in der Startansicht.
        var de=System.Globalization.CultureInfo.GetCultureInfo("de-DE");  // ↳ Deutsche Zahlen im Protokoll.
        string Share(float x)=>(100*x).ToString("0",de)+" %";  // ↳ Anteil in Prozent.
        string Cell(float x)=>x.ToString("0.00",de);  // ↳ Zellen je Bildpunkt mit zwei Nachkommastellen.
        GD.Print($"OK KLARGLAS · Startansicht: Perlen auf {Share(morning.New)} statt {Share(morning.Old)} des Glases, {Cell(morning.Blur)} Tropfenzellen je Bildpunkt · Nahansicht 3,5 m: Perlen auf {Share(close.New)}, {Cell(close.Blur)} je Bildpunkt · Scheibenmitte 0,024 statt 0,053 deckend, Walzglanz höchstens 0,24 statt 0,50 · Himmel ohne Blauverstärkung · Fensterglas mit derselben Perlenregel");  // ↳ Ergebnis mit Vorher und Nachher.
    }  // ↳ Ende der Glasprobe.

    // Klare Morgenluft wie im Zielbild: Der frühere exponentielle Nebel legte schon an der Kamera einen
    // milchigen Schleier über Hof und Beete. Godots Tiefennebel folgt ihm bis zur Dunstweite, lässt bei
    // klarer Luft die ersten 24 m frei und beginnt bei Nebel, Regen und Abenddunst wieder an der Kamera.
    // Die Probe rechnet den Nebelanteil wie fog_process im Godot-Shader mit der echten Kamera für jedes
    // bepflanzte Beet im Bild nach und vergleicht Ferne, Nebel, Regen und Abend mit dem früheren Verlauf (BP-103.03).
    IEnumerable<int> ClearAirChecks()  // ↳ Läuft in der Grafikprobe nach dem Klarglas.
    {  // ↳ Beginn der Luftprobe.
        LoadWorld(Example());World.MorningView(V);  // ↳ Schaugarten in der Startansicht.
        var start=(V.F.Minutes,V.F.Weather);  // ↳ Uhrzeit und Wetter für die Rückgabe merken.
        IEnumerable<int> Show(float minute,string sky){  // ↳ Stellt Uhrzeit und Wetter ein.
            V.F.Minutes=minute;V.F.Weather=sky;  // ↳ Uhrzeit und Wetter des Schaugartens.
            World.MorningView(V);  // ↳ Übliche Schrägsicht zum Gewächshaus.
            for(int i=0;i<4;i++){World.Display(V,.84f,false);yield return 0;}  // ↳ Wolken, Nebel und Licht stellen sich in vier Bildern ein.
        }  // ↳ Ende der Einstellung.
        float Veil(float metres){var f=World.DepthFog;return MathF.Pow(Mathf.SmoothStep(f.Begin,f.End,metres),f.Curve)*f.Peak;}  // ↳ Nebelanteil wie fog_process im Godot-Shader.
        float Before(float metres)=>1-MathF.Exp(-World.Extinction*metres);  // ↳ Früherer exponentieller Nebel mit derselben Dichte.
        float[] marks={15,30,60,120,240};  // ↳ Entfernungen vom Hof bis zum Talrand.
        float[] Ratios()=>marks.Select(m=>Veil(m)/Before(m)).ToArray();  // ↳ Tiefennebel im Verhältnis zum früheren Nebel.
        float morning=(float)start.Minutes;  // ↳ Uhrzeit der Startansicht.
        foreach(var step in Show(morning,"sun"))yield return step;  // ↳ Klarer Sommermorgen wie im Zielbild.
        var eye=World.Eye.GlobalPosition;var frame=GetViewport().GetVisibleRect();  // ↳ Kamera und Bildausschnitt der Startansicht.
        var beds=V.F.Tiles.Where(t=>t.Crop!="").Select(t=>V.By(t.Id)).OfType<Site>().Where(s=>s.Kind=="bed"&&s.Owner==0).Distinct()  // ↳ Bepflanzte Freilandbeete.
            .Where(s=>!World.Eye.IsPositionBehind(WorldView.Locate(s))&&frame.HasPoint(World.Eye.UnprojectPosition(WorldView.Locate(s)))).ToArray();  // ↳ Nur Beete, deren Mitte im Bild liegt.
        float Near(Site s)=>eye.DistanceTo(WorldView.Locate(s));  // ↳ Abstand zur Beetmitte.
        float Far(Site s)=>new[]{-1,1}.SelectMany(x=>new[]{-1,1},(x,z)=>eye.DistanceTo(WorldView.Locate(s)+new Vector3(x*(s.W*.5f+.5f),0,z*(s.D*.5f+.5f)))).Max();  // ↳ Fernste Ecke mit einem halben Meter Rand.
        Must(beds.Length>=5,$"Beete in der Startansicht {beds.Length}");  // ↳ Ohne Beete im Bild wäre die Rechnung leer.
        var dawn=World.DepthFog;float clear=World.ClearAir,nearest=beds.Min(Near),farthest=beds.Max(Far);  // ↳ Nebel, klare Luft und Beetabstände am Morgen.
        float veil=beds.Max(s=>Veil(Far(s))),before=beds.Min(s=>Before(Near(s))),rim=Veil(World.Eye.Far),rimBefore=Before(World.Eye.Far);  // ↳ Schleier jetzt und vorher, Dunst am Talrand.
        float edge=rim/rimBefore,wide=Veil(200)/Before(200);  // ↳ Talrand und 200 m im Verhältnis zu vorher.
        Must(World.DepthMode&&clear>.99f&&Mathf.IsEqualApprox(dawn.Begin,24*clear),$"Klare Nahzone am Morgen {dawn} {clear}");  // ↳ Tiefennebel mit 24 m freier Luft.
        Must(farthest<dawn.Begin&&veil==0&&before>.015f,$"Beete ohne Schleier {nearest} {farthest} {veil} {before}");  // ↳ Vorher lag auf jedem Beet mindestens 1,5 Prozent Dunst.
        Must(edge is >.9f and <1.15f&&wide is >.85f and <1.2f,$"Ferne wie früher {edge} {wide}");  // ↳ Am Talrand und in 200 m höchstens ein Zehntel weniger und ein Siebtel oder Fünftel mehr als vorher.
        foreach(var step in Show(720,"sun"))yield return step;  // ↳ Klarer Mittag.
        float noon=World.ClearAir,noonVeil=beds.Max(s=>Veil(Far(s)));  // ↳ Klare Luft und Schleier am Mittag.
        Must(noon>.99f&&noonVeil==0,$"Klarer Mittag {noon} {noonVeil}");  // ↳ Mittags bleibt der Hof klar.
        foreach(var step in Show(morning,"mist"))yield return step;  // ↳ Gleicher Morgen im Nebel.
        var mist=Ratios();float mistBegin=World.DepthFog.Begin;  // ↳ Nebel im Verhältnis zu vorher und Beginn an der Kamera.
        Must(World.ClearAir==0&&mistBegin==0&&mist.All(r=>r is >.85f and <1.2f),$"Nebel dicht wie früher {mistBegin} {string.Join(" ",mist)}");  // ↳ Nebel beginnt an der Kamera.
        foreach(var step in Show(720,"rain"))yield return step;  // ↳ Regen am Mittag.
        var rain=Ratios();  // ↳ Regen im Verhältnis zu vorher.
        Must(World.ClearAir<.001f&&World.DepthFog.Begin<.03f&&rain.All(r=>r is >.85f and <1.2f),$"Regen dicht wie früher {string.Join(" ",rain)}");  // ↳ Regen beginnt an der Kamera.
        float dusk=-1;  // ↳ Erste Minute nach Mittag mit tiefer Sonne.
        for(int minute=723;minute<1440&&dusk<0;minute++)  // ↳ Läuft vom Mittag zum Abend.
            if(SolarCycle.At(V.F.Season,V.F.Date,V.F.Options.Length,minute/60f).Height<.12f)dusk=minute;  // ↳ Sonne unter etwa sieben Grad wie in der Abendprobe.
        Must(dusk>1000,$"Tiefe Abendsonne im Schaugarten {dusk}");  // ↳ Sommerabend nach 16:40 Uhr.
        foreach(var step in Show(dusk,"sun"))yield return step;  // ↳ Abenddunst der tiefen Sonne.
        var evening=Ratios();float eveningClear=World.ClearAir,haze=World.DuskHaze;  // ↳ Abend im Verhältnis zu vorher.
        Must(haze>.25f&&eveningClear<.1f&&evening.All(r=>r is >.85f and <1.2f),$"Abenddunst wie früher {haze} {eveningClear} {string.Join(" ",evening)}");  // ↳ Der goldene Abenddunst bleibt an der Kamera.
        (V.F.Minutes,V.F.Weather)=start;  // ↳ Uhrzeit und Wetter wie vor der Probe.
        World.MorningView(V);  // ↳ Kamera wieder in der Startansicht.
        var de=System.Globalization.CultureInfo.GetCultureInfo("de-DE");  // ↳ Deutsche Zahlen im Protokoll.
        string Share(float x)=>(100*x).ToString("0.0",de)+" %";  // ↳ Anteil in Prozent mit einer Nachkommastelle.
        string Metres(float x)=>x.ToString("0.0",de)+" m";  // ↳ Entfernung in Metern.
        string Span(float[] r)=>r.Min().ToString("0.00",de)+" bis "+r.Max().ToString("0.00",de);  // ↳ Spanne der Verhältnisse.
        GD.Print($"OK KLARE LUFT · Startansicht {Clockface(morning)} Uhr: {beds.Length} Beete {Metres(nearest)} bis {Metres(farthest)} vor der Kamera ohne Dunst statt mindestens {Share(before)}, Dunst ab {Metres(dawn.Begin)}, Talrand {Share(rim)} statt {Share(rimBefore)} · Mittag klar · Nebel {Span(mist)}, Regen {Span(rain)}, Abend {Clockface(dusk)} Uhr {Span(evening)} des früheren Dunsts zwischen 15 und 240 m");  // ↳ Nennt Beetabstände, Talrand und die Verhältnisse je Wetter.
        string Clockface(float m)=>$"{(int)m/60}:{(int)m%60:00}";  // ↳ Uhrzeit für das Protokoll.
    }  // ↳ Ende der Luftprobe.

    // Godot 4.8 keeps the alpha-test coverage of every mip level on import.
    // Red still holds the plain chain of each photographed mask, alpha the
    // compensated chain that the meadow and fern shaders test.
    void MaskCoverageChecks()  // ↳ Definiert die Aktion MaskCoverageChecks
    {  // ↳ Beginn von MaskCoverageChecks
        var de=System.Globalization.CultureInfo.GetCultureInfo("de-DE");  // ↳ Initialisiert de mit System.Globalization.CultureInfo…
        string Percent(float share)=>(share*100).ToString("0.0",de)+" %";  // ↳ Definiert die lokale Funktion Percent
        List<string> masks=[];  // ↳ Initialisiert masks mit []
        foreach(var (path,threshold,name) in new[]{("res://Surfaces/grass_bermuda_01_alpha_1k.jpg",.44f,"Gras"),  // ↳ Setzt MaskCoverageChecks fort
            ("res://Haven/fern_02/textures/fern_02_alpha_1k.jpg",.47f,"Farn")}){  // ↳ Setzt MaskCoverageChecks fort
            using var image=GD.Load<Texture2D>(path).GetImage();  // ↳ Initialisiert image mit GD.Load<Texture2D>(path).GetImage()
            Must(image.HasMipmaps()&&image.GetWidth()==1024&&image.DetectAlpha()!=Image.AlphaMode.None,"Maske ohne Alphakanal "+path);  // ↳ Prüft image.HasMipmaps()&&image…
            image.Decompress();  // ↳ Ruft image.Decompress auf
            image.Convert(Image.Format.Rgba8);  // ↳ Ruft image.Convert mit Image.Format.Rgba8 auf
            var data=image.GetData();  // ↳ Initialisiert data mit image.GetData()
            float full=TestCoverage(data,0,1024,3,threshold);  // ↳ Initialisiert full mit TestCoverage(data,0,1024,3,threshold)
            Must(full>.03f&&Math.Abs(full-TestCoverage(data,0,1024,0,threshold))<.005f,"Maske nicht im Alphakanal "+path);  // ↳ Prüft full>.03f&&Math.Abs…
            float kept=0,plain=0;  // ↳ Legt kept, plain vom Typ float an
            for(int level=1;level<=6;level++){  // ↳ Wiederholt den Schritt, solange level<=6
                int offset=(int)image.GetMipmapOffset(level),size=1024>>level;  // ↳ Legt offset, size vom Typ int an
                kept=TestCoverage(data,offset,size,3,threshold);  // ↳ Setzt kept auf TestCoverage(data,offset,size,3,threshold)
                plain=TestCoverage(data,offset,size,0,threshold);  // ↳ Setzt plain auf TestCoverage(data,offset,size,0,threshold)
                Must(kept>full*.8f&&kept<full*1.2f,$"Deckung {name} in Stufe {level} · {Percent(kept)} statt {Percent(full)}");  // ↳ Prüft kept>full*.8f&&kept<full*1.2f
            }  // ↳ Ende von Zählschleife
            masks.Add($"{name} {Percent(full)} → {Percent(kept)}, ohne Ausgleich {Percent(plain)}");  // ↳ Ergänzt $"{name} {Percent(full)} →… in masks
        }  // ↳ Ende von MaskCoverageChecks
        GD.Print("OK ALPHAABDECKUNG · Gras- und Farnmaske decken in Mip-Stufe 6 wie in voller Größe · "+string.Join(" · ",masks));  // ↳ Gibt "OK ALPHAABDECKUNG · Gras- und… aus
    }  // ↳ Ende von MaskCoverageChecks

    // Share of a mask that passes the alpha test when sampled bilinearly like
    // the GPU: four by four points between each pair of texel rows and columns.
    static float TestCoverage(byte[] rgba,int offset,int size,int channel,float threshold)  // ↳ Definiert TestCoverage mit Rückgabetyp float
    {  // ↳ Beginn von TestCoverage
        float limit=threshold*255;  // ↳ Initialisiert limit mit threshold*255
        long hits=0;  // ↳ Initialisiert hits mit 0
        for(int y=0;y+1<size;y++)for(int x=0;x+1<size;x++){  // ↳ Wiederholt den Schritt, solange y+1<size
            int i=offset+4*(y*size+x)+channel,below=i+4*size;  // ↳ Legt i, below vom Typ int an
            float a00=rgba[i],a10=rgba[i+4],a01=rgba[below],a11=rgba[below+4];  // ↳ Legt a00, a10, a01, a11 vom Typ float an
            for(int sy=0;sy<4;sy++){  // ↳ Wiederholt den Schritt, solange sy<4
                float fy=(sy+.5f)/4,left=a00+(a01-a00)*fy,right=a10+(a11-a10)*fy;  // ↳ Legt fy, left, right vom Typ float an
                for(int sx=0;sx<4;sx++)  // ↳ Wiederholt den Schritt, solange sx<4
                    if(left+(right-left)*(sx+.5f)/4>limit)hits++;  // ↳ Erhöht hits um eins, falls left+(right-left)*(sx+.5f)/4>limit
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Zählschleife
        return hits/(16f*(size-1)*(size-1));  // ↳ Liefert hits/(16f*(size-1)*(size-1))
    }  // ↳ Ende von TestCoverage

    void FlagstoneChecks()  // ↳ Definiert die Aktion FlagstoneChecks
    {  // ↳ Beginn von FlagstoneChecks
        var path=new Site(1,"path",new(0,0),0,0){Pavers=true};  // ↳ Initialisiert path mit ein neues Objekt vom Typ Site
        var surfaces=new HashSet<Mesh>();  // ↳ Initialisiert surfaces mit ein neues Objekt vom Typ HashSet<Mesh>
        Material? shared=null;  // ↳ Initialisiert shared mit null
        int min=int.MaxValue,max=0;  // ↳ Legt min, max vom Typ int an
        for(int variant=0;variant<4;variant++){  // ↳ Wiederholt den Schritt, solange variant<4
            var site=path with{At=new Cell(0,variant)};  // ↳ Initialisiert site mit eine Kopie von path mit angepassten Werten
            // All neighbours, including an isolated end, T-junctions and
            // diagonal bridges. The base still owns the common boundary.
            for(int mask=0;mask<256;mask++){  // ↳ Wiederholt den Schritt, solange mask<256
                var lane=(MeshInstance3D)Lanes.Model(site,mask);  // ↳ Initialisiert lane mit (MeshInstance3D)Lanes.Model(site,mask)
                try{  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
                    var mesh=lane.Mesh;  // ↳ Initialisiert mesh mit lane.Mesh
                    shared??=lane.MaterialOverride;  // ↳ Setzt shared nur dann auf lane.MaterialOverride, wenn der Wert fehlt
                    Must(shared==lane.MaterialOverride&&mesh.GetSurfaceCount()==1,"Geteilte Steinoberfläche");  // ↳ Prüft „Geteilte Steinoberfläche“
                    if(mask==15)surfaces.Add(mesh);  // ↳ Ergänzt mesh in surfaces, falls mask==15
                    using var data=mesh.SurfaceGetArrays(0);  // ↳ Initialisiert data mit mesh.SurfaceGetArrays(0)
                    var p=data[(int)Mesh.ArrayType.Vertex].AsVector3Array();  // ↳ Initialisiert p mit data[(int)Mesh.ArrayType.Vertex]…
                    var uv=data[(int)Mesh.ArrayType.TexUV].AsVector2Array();  // ↳ Initialisiert uv mit data[(int)Mesh.ArrayType.TexUV]…
                    var ids=data[(int)Mesh.ArrayType.Index].AsInt32Array();  // ↳ Initialisiert ids mit data[(int)Mesh.ArrayType.Index]…
                    int count=0;float low=1,high=0;  // ↳ Initialisiert count mit 0
                    for(int i=0;i<p.Length;i++){  // ↳ Wiederholt den Schritt, solange i<p.Length
                        if(uv[i].Y<.99f)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls uv[i].Y<.99f
                        var v=p[i];count++;  // ↳ Initialisiert v mit p[i]
                        Must(Math.Abs(v.X)<.5f&&Math.Abs(v.Z)<.5f&&v.Y is >=.079f and <=.0841f,  // ↳ Prüft „Platte überdeckt den nächsten Meter“
                            "Platte überdeckt den nächsten Meter");  // ↳ Übergibt "Platte überdeckt den nächsten Meter"
                        low=Math.Min(low,v.Y);high=Math.Max(high,v.Y);  // ↳ Setzt low auf den kleineren Wert aus (low,v.Y)
                    }  // ↳ Ende von Zählschleife
                    Must(count>=36&&count%9==0&&high>low,"Platten und Mulden");  // ↳ Prüft „Platten und Mulden“
                    for(int i=0;i<ids.Length;i+=3){  // ↳ Wiederholt den Schritt, solange i<ids.Length
                        int a=ids[i],b=ids[i+1],c=ids[i+2];  // ↳ Legt a, b, c vom Typ int an
                        if(uv[a].Y<.99f||uv[b].Y<.99f||uv[c].Y<.99f)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls uv[a].Y<.99f||uv[b].Y<.99f||uv[c].Y<.99f
                        Must((p[b]-p[a]).Cross(p[c]-p[a]).Y<0,"Oberseite der Platte");  // ↳ Prüft „Oberseite der Platte“
                    }  // ↳ Ende von Zählschleife
                    min=Math.Min(min,ids.Length/3);max=Math.Max(max,ids.Length/3);  // ↳ Setzt min auf den kleineren Wert aus (min,ids.Length/3)
                }finally{lane.Free();}  // ↳ Ende von geschützter Abschnitt
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Zählschleife
        var again=(MeshInstance3D)Lanes.Model(path with{Id=9},15);  // ↳ Initialisiert again mit (MeshInstance3D)Lanes.Model(path with{Id…
        var publicLane=(MeshInstance3D)Lanes.Model(path with{Owner=1},15);  // ↳ Initialisiert publicLane mit (MeshInstance3D)Lanes.Model(path…
        try{  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
            Must(surfaces.Count==4&&surfaces.Contains(again.Mesh)&&!surfaces.Contains(publicLane.Mesh)&&  // ↳ Prüft „Vier Muster, fester Ort und eigener Dorfbelag“
                publicLane.MaterialOverride.ResourceName=="Dorfpflaster","Vier Muster, fester Ort und eigener Dorfbelag");  // ↳ Verknüpft die Teilausdrücke mit ==
            Must(shared is ShaderMaterial finish&&finish.GetShaderParameter("paving").AsBool()&&  // ↳ Prüft „Stein und Mikroklima“
                finish.GetShaderParameter("flags_colour").As<Texture2D>()==SurfaceSet.Load("mixed_stone_tiles").Colour&&  // ↳ Verknüpft die Teilausdrücke mit ==
                finish.GetShaderParameter("microclimate").As<Texture2D>()!=null,"Stein und Mikroklima");  // ↳ Verknüpft die Teilausdrücke mit !=
        }finally{again.Free();publicLane.Free();}  // ↳ Ende von geschützter Abschnitt
        GD.Print($"OK HOFPLATTEN · 4 Muster × 256 Anschlüsse, {min} bis {max} Dreiecke pro Meter, eine Oberfläche, getrenntes Dorfpflaster");  // ↳ Gibt $"OK HOFPLATTEN · 4 Muster × 256… aus
    }  // ↳ Ende von FlagstoneChecks

    // Laubgrün im Morgenlicht (BP-103.06): Die Farbabstimmung wärmt sonniges Laub ein, drückt
    // Blau zu Grün aber nicht unter den Wert vor der Abstimmung, höchstens bis 0,40 wie im Zielbild.
    void LeafGreenChecks()  // ↳ Läuft zu Beginn der Grafikprobe ohne Bildausgabe.
    {  // ↳ Beginn der Laubprobe.
        string lens=LensPass.Code;  // ↳ Quelltext des Farbpasses.
        const string mask="float leafy=smoothstep(.04,.14,raw.g-raw.b)*smoothstep(-.06,.02,raw.g-raw.r)*sunlit;";  // ↳ Maske für sonniges Grün wie im Shader.
        const string lowest="c.b=mix(c.b,max(c.b,c.g*min(raw.b/max(raw.g,.02),.40)),leafy);";  // ↳ Untergrenze für Blau wie im Shader.
        int raw=lens.IndexOf("vec3 raw=c;"),at=lens.IndexOf(lowest);  // ↳ Rohfarbe am Anfang, Untergrenze am Ende der Abstimmung.
        Must(raw>0&&lens.IndexOf(mask)>raw&&at>lens.IndexOf("if(grade==2)c=mix(vec3(luminance),c,1.076);")  // ↳ Erst nach allen Schritten der Abstimmung …
            &&at<lens.IndexOf("if(!OUTPUT_IS_SRGB)c=pow(max(c,vec3(0.)),vec3(2.2));"),"Laub behält Blau nach der Abstimmung");  // ↳ … und vor der Rückwandlung.
        static float Smooth(float a,float b,float x){float t=Math.Clamp((x-a)/(b-a),0,1);return t*t*(3-2*t);}  // ↳ Wie smoothstep im Shader.
        static Color Keep(Color before,Color after,float sunlit){  // ↳ Rechnet die beiden Shaderzeilen für eine Farbe nach.
            float leafy=Smooth(.04f,.14f,before.G-before.B)*Smooth(-.06f,.02f,before.G-before.R)*sunlit;  // ↳ Wie leafy im Shader.
            float floor=after.G*Math.Min(before.B/Math.Max(before.G,.02f),.40f);  // ↳ Blau fällt nicht unter dieses Verhältnis zu Grün.
            return new(after.R,after.G,Mathf.Lerp(after.B,Math.Max(after.B,floor),leafy));  // ↳ Nur Blau ändert sich.
        }  // ↳ Ende der Nachrechnung.
        static float Ratio(Color c)=>c.B/c.G;  // ↳ Blau zu Grün.
        static bool Same(Color a,Color b)=>a.R==b.R&&a.G==b.G&&a.B==b.B;  // ↳ Vergleicht nur die Farbe, nicht die Deckkraft.
        // Mittlere Farben vor und nach der Abstimmung aus dem Bildvergleich unter Linux (OpenGL, Ultra+).
        Color dawnBefore=new(.372f,.427f,.126f),dawnAfter=new(.305f,.333f,.039f);  // ↳ Rasen eines neuen Hofs um 7 Uhr im Frühling.
        Color showBefore=new(.551f,.571f,.33f),showAfter=new(.568f,.55f,.269f);  // ↳ Rasen im Schaugarten um 7:38 Uhr im Sommer.
        var dawn=Keep(dawnBefore,dawnAfter,.96f);var show=Keep(showBefore,showAfter,.96f);  // ↳ Klarer Morgen mit Sonne.
        Must(Ratio(dawnAfter)<.12f&&Ratio(dawn)>.28f&&Ratio(dawn)<=Ratio(dawnBefore)&&dawn.R==dawnAfter.R&&dawn.G==dawnAfter.G,  // ↳ Grellgrün wird wieder Grasgrün, Rot und Grün bleiben.
            $"Morgenrasen behält Blau {Ratio(dawnAfter):F2} {Ratio(dawn):F2}");  // ↳ Nennt beide Verhältnisse.
        Must(Same(show,showAfter),"Schaugarten unverändert");  // ↳ Über 0,40 Blau zu Grün bleibt die Abstimmung wie bisher.
        Color yellow=new(.86f,.78f,.18f),grey=new(.5f,.5f,.5f),hay=new(.62f,.58f,.31f);  // ↳ Gelbe Blüte, Putz und Heu.
        Must(Same(Keep(yellow,yellow*.8f,.96f),yellow*.8f)&&Same(Keep(grey,grey*.9f,.96f),grey*.9f)&&Same(Keep(hay,hay*.9f,.96f),hay*.9f),"Gelb, Grau und Heu unverändert");  // ↳ Die Maske trifft nur Grün.
        Must(Same(Keep(dawnBefore,dawnAfter,0),dawnAfter)&&Ratio(Keep(dawnBefore,dawnAfter,.35f))<Ratio(dawn),"Nacht unverändert, Wolken schwächer");  // ↳ Folgt dem Sonnenanteil wie die übrige Abstimmung.
        var de=System.Globalization.CultureInfo.GetCultureInfo("de-DE");  // ↳ Deutsche Zahlen im Protokoll.
        GD.Print(string.Create(de,$"OK LAUBGRÜN · Morgenrasen eines neuen Hofs Blau zu Grün {Ratio(dawnAfter):F2} → {Ratio(dawn):F2}, Schaugarten {Ratio(show):F2} unverändert, Gelb, Grau, Heu und Nacht unverändert, Wolken schwächer"));  // ↳ Nennt die nachgerechneten Verhältnisse.
    }  // ↳ Ende der Laubprobe.

    void SurfaceChecks()  // ↳ Definiert die Aktion SurfaceChecks
    {  // ↳ Beginn von SurfaceChecks
        FlagstoneChecks();  // ↳ Ruft FlagstoneChecks auf
        foreach(string kind in new[]{"hut","house","glass","inn","coop"}){  // ↳ Verarbeitet jedes kind aus new[]{"hut","house","glass","inn","coop"}
            var building=(MeshInstance3D)Architecture.Model(kind);  // ↳ Initialisiert building mit (MeshInstance3D)Architecture.Model(kind)
            try{  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
                var mesh=building.Mesh;  // ↳ Initialisiert mesh mit building.Mesh
                int roof=0,panes=0,metal=0,runs=0;  // ↳ Legt roof, panes, metal, runs vom Typ int an
                for(int i=0;i<mesh.GetSurfaceCount();i++){  // ↳ Wiederholt den Schritt, solange i<mesh.GetSurfaceCount()
                    var material=mesh.SurfaceGetMaterial(i);  // ↳ Initialisiert material mit mesh.SurfaceGetMaterial(i)
                    if(material.ResourceName=="mud_forest"&&material is ShaderMaterial loam&&  // ↳ Erhöht runs um eins, falls material.ResourceName=…
                       loam.GetShaderParameter("poultry").AsBool()&&loam.GetShaderParameter("layer_relief").As<Texture2D>()!=null)runs++;  // ↳ Ruft AsBool auf
                    if(material.ResourceName=="Beschläge und Zink"){metal++;continue;}  // ↳ Führt den Zweig aus, wenn material.ResourceName=="Beschläge und…
                    bool clay=material.ResourceName==(kind is "hut" or "coop"?"roof_slates_02":"clay_roof_tiles_02");  // ↳ Initialisiert clay mit material.ResourceName==(kind is "hut" or…
                    if(!clay&&material.ResourceName is not ("Klarglas" or "Fenster"))continue;  // ↳ Wechselt zum nächsten Durchlauf, falls !clay&&material.ResourceName is not…
                    using var arrays=mesh.SurfaceGetArrays(i);  // ↳ Initialisiert arrays mit mesh.SurfaceGetArrays(i)
                    var vertices=arrays[(int)Mesh.ArrayType.Vertex].AsVector3Array();  // ↳ Initialisiert vertices mit arrays[(int)Mesh.ArrayType.Vertex]…
                    var frames=arrays[(int)Mesh.ArrayType.Tangent].AsFloat32Array();  // ↳ Initialisiert frames mit arrays[(int)Mesh.ArrayType.Tangent]…
                    Must(frames.Length==4*vertices.Length&&frames.All(float.IsFinite),"Tangenten "+kind);  // ↳ Prüft frames.Length==4*vertices…
                    if(kind=="glass"&&material.ResourceName=="Klarglas"){  // ↳ Führt den Zweig aus, wenn kind=="glass"&&material.ResourceName=…
                        Must(vertices.Length>=4*(32+20+30)+3*4&&material is ShaderMaterial sheet&&  // ↳ Prüft „Einzelglas im Rahmen“
                            sheet.GetShaderParameter("neighbours").As<Texture2D>()!=null,"Einzelglas im Rahmen");  // ↳ Verknüpft die Teilausdrücke mit !=
                    }  // ↳ Ende von Bedingung kind=="glass"&&material…
                    if(clay)roof=vertices.Length;  // ↳ Setzt roof auf vertices.Length, falls clay
                    else panes++;  // ↳ Führt den Alternativzweig aus
                }  // ↳ Ende von Zählschleife
                Must(runs==(kind=="coop"?1:0)&&panes>0&&metal==1&&(kind is "house" or "glass"||roof>=3000),  // ↳ Prüft runs==(kind=="coop"?1:0…
                    $"Bauteile {kind} · {panes} Glas · {metal} Metall · {roof} Dachpunkte");  // ↳ Übergibt $"Bauteile {kind} · {panes} Glas · {metal}…
            }finally{building.Free();}  // ↳ Ende von geschützter Abschnitt
        }  // ↳ Ende von Schleife über new[]{"hut","house","glass"…
        GD.Print("OK DACHHAUT · Hütte, Haus, Glas, Hühnerstall und Gasthaus mit Fenstern, Beschlägen und Dachdeckung");  // ↳ Gibt "OK DACHHAUT · Hütte, Haus, Glas… aus
        SlateLichenChecks();  // ↳ Schiefer wie im Zielbild: Platten, Farbe, Flechten und Moos am Hühnerstall (BP-021.03).
        int pieces=0;  // ↳ Initialisiert pieces mit 0
        foreach(var prop in Enum.GetValues<Haven.Prop>()){  // ↳ Verarbeitet jedes prop aus Enum.GetValues<Haven.Prop>()
            var set=Haven.Model(prop);  // ↳ Initialisiert set mit Haven.Model(prop)
            Must(set==Haven.Model(prop)&&set.Bounds.Size.Y>.18f&&set.Bounds.Size.Y<1.12f,"Maßstab und Instanzen "+prop);  // ↳ Prüft set==Haven.Model(prop)&&set…
            foreach(var part in set.Parts){  // ↳ Verarbeitet jedes part aus set.Parts
                var mesh=part.Mesh;  // ↳ Initialisiert mesh mit part.Mesh
                Must(mesh.SurfaceGetMaterial(0) is ShaderMaterial finish&&finish.ResourceName==Haven.ModelName(prop)  // ↳ Prüft mesh.SurfaceGetMaterial(0) is…
                    &&finish.GetShaderParameter("diff").As<Texture2D>().GetWidth()==1024  // ↳ Ergänzt die Argumente von Must
                    &&finish.GetShaderParameter("nor_gl").As<Texture2D>().GetHeight()==1024  // ↳ Ergänzt die Argumente von Must
                    &&finish.GetShaderParameter("arm").As<Texture2D>()!=null,"Drei Objektkarten "+prop);  // ↳ Ergänzt die Argumente von Must
                pieces++;  // ↳ Erhöht pieces um eins
            }  // ↳ Ende von Schleife über set.Parts
        }  // ↳ Ende von Schleife über Enum.GetValues<Haven.Prop>()
        Must(World.Ferns>0&&Haven.Model(Haven.Prop.Fern).Parts.Length==4,"Farnsaum im Tal");  // ↳ Prüft „Farnsaum im Tal“
        int models=Enum.GetValues<Haven.Prop>().Length;  // ↳ Zählt die Gegenstände, die das Spiel als Modell aufstellt
        Must(Haven.Library.Count(entry=>entry.Type=="Modell")==models,"Ein Katalogeintrag je Modell");  // ↳ Jeder Gegenstand hat genau einen Eintrag mit Quelle und Lizenz
        GD.Print($"OK PH-MODELLE · {models} Modelle, {pieces} Teile, Maßstab, drei Karten pro Modell, {World.Ferns} Farne");  // ↳ Nennt die gezählten Modelle statt einer festen Zahl
        DoorstepChecks();  // ↳ Prüft Gießkanne und Holzeimer vor der eigenen Hütte
        HashSet<string> files=[];  // ↳ Initialisiert files mit []
        foreach(string name in Skins){  // ↳ Verarbeitet jedes name aus Skins
            var set=SurfaceSet.Load(name);  // ↳ Initialisiert set mit SurfaceSet.Load(name)
            Must(ReferenceEquals(set,SurfaceSet.Load(name)),"Doppelte Oberfläche "+name);  // ↳ Prüft ReferenceEquals(set,SurfaceSet…
            foreach(var texture in new[]{set.Colour,set.Roughness,set.Normal,set.Occlusion,set.Height}){  // ↳ Verarbeitet jedes texture aus new[]{set.Colour,set.Roughness,set.Normal…
                if(texture==null)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls texture==null
                int size=texture.ResourcePath.EndsWith("_2k.jpg")?2048:1024;  // ↳ Initialisiert size mit je nach texture.ResourcePath… entweder 2048 oder 1024
                // The uncropped Poly Haven jersey has a 1024 × 1025 repeat.
                int height=name=="cotton_jersey"?1025:size;  // ↳ Initialisiert height mit je nach name=="cotton_jersey" entweder 1025 oder size
                Must(texture.GetWidth()==size&&texture.GetHeight()==height&&files.Add(texture.ResourcePath),  // ↳ Prüft texture.GetWidth()=…
                    $"Karte fehlt, doppelt oder falsches Maß {texture.ResourcePath} · {texture.GetWidth()} × {texture.GetHeight()}");  // ↳ Übergibt $"Karte fehlt, doppelt oder falsches Maß…
            }  // ↳ Ende von Schleife über new[]{set.Colour,set…
        }  // ↳ Ende von Schleife über Skins
        Must(Crops.NearSoil.Length==7&&Crops.NearSoil.Count(path=>path.EndsWith("_4k.jpg"))==5,"Sieben zusätzliche Bodenkarten");  // ↳ Erfasst beide Nahkarten und alle fünf Karten der höchsten Auflösung.
        foreach(string path in Crops.NearSoil){  // ↳ Verarbeitet jedes path aus Crops.NearSoil
            var texture=GD.Load<Texture2D>(path);  // ↳ Initialisiert texture mit GD.Load<Texture2D>(path)
            int size=path.EndsWith("_4k.jpg")?4096:2048;  // ↳ Initialisiert size mit je nach path.EndsWith("_4k.jpg") entweder 4096 oder 2048
            Must(texture.GetWidth()==size&&texture.GetHeight()==size&&files.Add(path),"Feine Bodenkarte "+path);  // ↳ Prüft texture.GetWidth()=…
        }  // ↳ Ende von Schleife über Crops.NearSoil
        var mask=GD.Load<Texture2D>("res://Surfaces/grass_bermuda_01_alpha_1k.jpg");  // ↳ Initialisiert mask mit GD.Load<Texture2D>("res://Surfaces/grass_b…
        Must(mask.GetWidth()==1024&&mask.GetHeight()==1024&&files.Add(mask.ResourcePath),"Wiesenmaske");  // ↳ Prüft „Wiesenmaske“
        MaskCoverageChecks();  // ↳ Ruft MaskCoverageChecks auf
        foreach(var entry in Haven.Library){  // ↳ Verarbeitet jedes entry aus Haven.Library
            Must(Haven.Select(entry.Type,entry.Medium,entry.Use,entry.Setting)==entry,"Materialregel "+entry.Id);  // ↳ Prüft Haven.Select(entry.Type,entry…
            if(entry.Type!="Textur")continue;  // ↳ Wechselt zum nächsten Durchlauf, falls entry.Type!="Textur"
            foreach(var channel in entry.Maps){  // ↳ Verarbeitet jedes channel aus entry.Maps
                string path=$"res://Surfaces/{entry.Id}_{channel}.jpg";  // ↳ Initialisiert path mit $"res://Surfaces/{entry.Id}_{channel}.jpg"
                if(files.Contains(path))continue;  // ↳ Wechselt zum nächsten Durchlauf, falls files.Contains(path)
                int size=int.Parse(channel[^2].ToString())*1024;  // ↳ Initialisiert size mit int.Parse(channel[^2].ToString())*1024
                var image=GD.Load<Texture2D>(path);  // ↳ Initialisiert image mit GD.Load<Texture2D>(path)
                Must(image.GetWidth()==size&&image.GetHeight()==size&&files.Add(path),"Zusatzkarte "+path);  // ↳ Prüft image.GetWidth()==size&&image…
            }  // ↳ Ende von Schleife über entry.Maps
        }  // ↳ Ende von Schleife über Haven.Library
        Must(Haven.Get("Holz","Fenster","bewittert")!=Haven.Get("Holz","Fenster")  // ↳ Prüft „Witterung, Standort und Rückfall“
            &&Haven.Get("Stein","Boden","Halle")!=Haven.Get("Stein","Boden","Dorf")  // ↳ Ergänzt die Argumente von Must
            &&Haven.Get("Metall","Regal")==Haven.Get("Metall"),"Witterung, Standort und Rückfall");  // ↳ Ergänzt die Argumente von Must
        GD.Print("OK MATERIALKATALOG · 30 Textursätze, neun Modelle, drei Himmelskarten und kontextabhängige Auswahl");  // ↳ Gibt "OK MATERIALKATALOG · 30… aus, seit dem Weidenkorb mit neun Modellen
        Must(files.Count==128&&files.Count(x=>x.EndsWith("_2k.jpg"))==32&&  // ↳ Prüft „Nahmaterialien und Fugen“
            files.Count(x=>x.EndsWith("_4k.jpg"))==5,"Nahmaterialien und Fugen");  // ↳ Verknüpft die Teilausdrücke mit ==
        var plot=new Site(1,"bed",new(0,0),0,0);  // ↳ Initialisiert plot mit ein neues Objekt vom Typ Site
        var sidePlot=new Site(2,"bed",new(2,0),0,0);  // ↳ Initialisiert sidePlot mit ein neues Objekt vom Typ Site
        var garden=sidePlot.Cells().ToDictionary(c=>c,c=>sidePlot);  // ↳ Initialisiert garden mit sidePlot.Cells().ToDictionary(c=>c,c…
        int exposed=Architecture.BedEdges(plot,garden);  // ↳ Initialisiert exposed mit Architecture.BedEdges(plot,garden)
        Must(exposed==243&&Architecture.BedEdges(plot with {Dir=1},garden)==207,  // ↳ Prüft „Benachbarte Beete ohne Querbrett“
            "Benachbarte Beete ohne Querbrett");  // ↳ Übergibt "Benachbarte Beete ohne Querbrett"
        Must(Architecture.BedEdges(plot with{Raised=true},garden)==255,"Rahmen zwischen zwei Beetarten");  // ↳ Prüft „Rahmen zwischen zwei Beetarten“
        garden.Remove(new(2,1));  // ↳ Entfernt new(2,1) aus garden
        Must(Architecture.BedEdges(plot,garden)==247,"Versetzte Beete");  // ↳ Prüft „Versetzte Beete“
        var clean=Crops.Model("",0,false,false,0);  // ↳ Initialisiert clean mit Crops.Model("",0,false,false,0)
        Architecture.EdgeBoards(clean,255,1,false);  // ↳ Ruft Architecture.EdgeBoards auf
        var dimensions=clean.GetNode<MeshInstance3D>("Beetrand").GetAabb();  // ↳ Initialisiert dimensions mit clean.GetNode<MeshInstance3D>("Beetrand")…
        Must(dimensions.Position.X>=-1.0001f&&dimensions.End.X<=1.0001f&&dimensions.Position.Z>=-1.0001f&&  // ↳ Prüft „Niedrige Einfassung unter Glas“
            dimensions.End.Z<=1.0001f&&dimensions.Size.Y is >.17f and <.26f,"Niedrige Einfassung unter Glas");  // ↳ Verknüpft die Teilausdrücke mit <=
        var rough=Crops.Model("",0,false,true,0);  // ↳ Initialisiert rough mit Crops.Model("",0,false,true,0)
        Architecture.EdgeBoards(rough,0,1,true);  // ↳ Ruft Architecture.EdgeBoards auf
        Must(!rough.HasNode("Beetrand"),"Innenbeet ohne Bretter");  // ↳ Prüft „Innenbeet ohne Bretter“
        foreach(int edgeMask in new[]{255,exposed,247,207}){  // ↳ Verarbeitet jedes edgeMask aus new[]{255,exposed,247,207}
            var frame=new Node3D();  // ↳ Initialisiert frame mit ein neues Objekt vom Typ Node3D
            try{  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
                Architecture.EdgeBoards(frame,edgeMask,1,true);  // ↳ Ruft Architecture.EdgeBoards auf
                var boards=frame.GetNode<MeshInstance3D>("Beetrand");  // ↳ Initialisiert boards mit frame.GetNode<MeshInstance3D>("Beetrand")
                var bounds=boards.GetAabb();  // ↳ Initialisiert bounds mit boards.GetAabb()
                Must(bounds.Position.X>=-1.0001f&&bounds.End.X<=1.0001f&&bounds.Position.Z>=-1.0001f&&  // ↳ Prüft bounds.Position.X>=-1…
                    bounds.End.Z<=1.0001f&&bounds.Position.Y+Architecture.FieldLift<0&&  // ↳ Verknüpft die Teilausdrücke mit <=
                    bounds.End.Y+Architecture.FieldLift is >.39f and <.47f,"Hochbeet vom Boden bis zum Pfosten "+edgeMask);  // ↳ Verknüpft die Teilausdrücke mit +
                // Check the lower planks, not just the adjacency flags or the upper lip.
                var faces=boards.Mesh.GetFaces();  // ↳ Initialisiert faces mit boards.Mesh.GetFaces()
                for(int side=0;side<4;side++)for(int half=0;half<2;half++){  // ↳ Wiederholt den Schritt, solange side<4
                    var probe=new Vector3(half-.5f,-.16f,1.1f).Rotated(Vector3.Up,side*Mathf.Pi*.5f);  // ↳ Initialisiert probe mit new Vector3(half-.5f,-.16f,1.1f).Rotated…
                    var end=new Vector3(probe.X*.75f,probe.Y,probe.Z*.75f);  // ↳ Initialisiert end mit ein neues Objekt vom Typ Vector3
                    bool found=false;  // ↳ Initialisiert found mit false
                    for(int i=0;i<faces.Length&&!found;i+=3)  // ↳ Wiederholt den Schritt, solange i<faces.Length&&!found
                        found=Geometry3D.SegmentIntersectsTriangle(probe,end,faces[i],faces[i+1],faces[i+2]).VariantType!=Variant.Type.Nil;  // ↳ Setzt found auf Geometry3D.SegmentIntersectsTriangle(probe…
                    Must(found==((edgeMask&(1<<(side*2+half)))!=0),"Unteres Brett und Nachbar "+edgeMask);  // ↳ Prüft found==((edgeMask&(1<<(side*2…
                }  // ↳ Ende von Zählschleife
            }finally{frame.Free();}  // ↳ Ende von geschützter Abschnitt
        }  // ↳ Ende von Schleife über new[]{255,exposed,247,207}
        GD.Print("OK BEETRAND · Hochbeet mit offenen Innenkanten, Versatz, Drehung und niedriger Einfassung unter Glas");  // ↳ Gibt "OK BEETRAND · Hochbeet mit… aus
        Must(clean.GetNode<MeshInstance3D>("Krume").Mesh==rough.GetNode<MeshInstance3D>("Krume").Mesh  // ↳ Prüft „Jäten ohne Neuaufbau der Erde“
            &&rough.HasNode("Beikraut")&&!clean.HasNode("Beikraut"),"Jäten ohne Neuaufbau der Erde");  // ↳ Ergänzt die Argumente von Must
        rough.Free();clean.Free();  // ↳ Ruft rough.Free auf
        var field=Crops.Topcoat(8);  // ↳ Initialisiert field mit Crops.Topcoat(8)
        Must(field.NormalEnabled&&field.NormalTexture!=null&&field.RoughnessTexture!=null,"Krume ohne Relief");  // ↳ Prüft „Krume ohne Relief“
        var top=Crops.Model("tomato",3,false,false,2);  // ↳ Initialisiert top mit Crops.Model("tomato",3,false,false,2)
        using var soil=top.GetNode<MeshInstance3D>("Krume").Mesh.SurfaceGetArrays(0);  // ↳ Initialisiert soil mit top.GetNode<MeshInstance3D>("Krume").Mesh…
        var colours=soil[(int)Mesh.ArrayType.Color].AsColorArray();  // ↳ Initialisiert colours mit soil[(int)Mesh.ArrayType.Color]…
        Must(colours.Count(c=>c.A<.32f)>200&&colours.Count(c=>c.A>=.32f&&c.A<.64f)>100,  // ↳ Prüft „Minerale und Spreu im Beet“
            "Minerale und Spreu im Beet");  // ↳ Übergibt "Minerale und Spreu im Beet"
        top.Free();  // ↳ Ruft top.Free auf
        for(int i=0;i<=100;i++){  // ↳ Wiederholt den Schritt, solange i<=100
            var mat=Crops.FieldSkin(i);  // ↳ Initialisiert mat mit Crops.FieldSkin(i)
            var data=mat.GetShaderParameter("moisture").AsVector3();  // ↳ Initialisiert data mit mat.GetShaderParameter("moisture")…
            Must(mat==Crops.FieldSkin(i)&&Math.Abs(data.X*100-i)<.0001f&&  // ↳ Prüft mat==Crops.FieldSkin(i)&&Math…
                data.Y==Crops.SoilMoisture(i).Roughness&&mat.GetShaderParameter("soil_colour").As<Texture2D>()==Crops.Loam.Colour,  // ↳ Verknüpft die Teilausdrücke mit ==
                "Feuchtestufe der Beeterde "+i);  // ↳ Übergibt "Feuchtestufe der Beeterde "+i
        }  // ↳ Ende von Zählschleife
        var ground=Crops.FieldSkin(76);  // ↳ Initialisiert ground mit Crops.FieldSkin(76)
        Must(ground.GetShaderParameter("organic_normal").As<Texture2D>()==SurfaceSet.Load("brown_mud_leaves_01").Normal&&  // ↳ Prüft „Bodenrelief und Humus“
            ground.GetShaderParameter("soil_relief").As<Texture2D>()==Crops.Loam.Height&&  // ↳ Verknüpft die Teilausdrücke mit ==
            ground.GetShaderParameter("soil_occlusion").As<Texture2D>()==Crops.Loam.Occlusion&&  // ↳ Verknüpft die Teilausdrücke mit ==
            ground.GetShaderParameter("living_soil").As<ImageTexture>()==WindField.Soil(),"Bodenrelief und Humus");  // ↳ Verknüpft die Teilausdrücke mit ==
        using(var veins=Venation.Atlas().GetImage()){  // ↳ Begrenzt die Lebensdauer von var veins=Venation.Atlas().GetImage()
            Must(veins.HasMipmaps()&&veins.GetSize()==new Vector2I(512,1024)&&ReferenceEquals(Venation.Atlas(),Venation.Atlas()),"Blattrelief");  // ↳ Prüft „Blattrelief“
            for(int i=0;i<4;i++){  // ↳ Wiederholt den Schritt, solange i<4
                int x=(i%2)*256,y=(i/2)*512;  // ↳ Legt x, y vom Typ int an
                Must(Enumerable.Range(124,8).Max(u=>veins.GetPixel(x+u,y+126).R)>.71f,"Mittelrippe");  // ↳ Prüft „Mittelrippe“
                int network=0;  // ↳ Initialisiert network mit 0
                for(int u=24;u<106;u++)for(int v=96;v<425;v++)  // ↳ Wiederholt den Schritt, solange u<106
                    if(veins.GetPixel(x+u,y+v).R>.38f)network++;  // ↳ Erhöht network um eins, falls veins.GetPixel(x+u,y+v).R>.38f
                Must(network>500,"Fehlende Seitenadern "+i);  // ↳ Prüft network>500
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Ressourcenblock
        var canopy=Crops.Model("lettuce",4,false,false,1,0);  // ↳ Initialisiert canopy mit Crops.Model("lettuce",4,false,false,1,0)
        try{  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
            var mesh=canopy.GetNode<MeshInstance3D>("Kultur").Mesh;  // ↳ Initialisiert mesh mit canopy.GetNode<MeshInstance3D>("Kultur")…
            using var parts=mesh.SurfaceGetArrays(0);  // ↳ Initialisiert parts mit mesh.SurfaceGetArrays(0)
            var optical=parts[(int)Mesh.ArrayType.Custom2].AsByteArray();  // ↳ Initialisiert optical mit parts[(int)Mesh.ArrayType.Custom2]…
            var leaves=Enumerable.Range(0,optical.Length/4).Where(i=>optical[i*4]>0).ToArray();  // ↳ Initialisiert leaves mit ein Array aus Enumerable.Range(0,optical.Length/4).Where…
            Must(leaves.Length>100&&leaves.All(i=>optical[i*4] is 1 or 2)&&  // ↳ Prüft „Blattdruck und Himmelslicht“
                leaves.Any(i=>optical[i*4+1]>130)&&leaves.Any(i=>optical[i*4+1]<12),"Blattdruck und Himmelslicht");  // ↳ Ruft leaves.Any mit i=>optical[i*4+1]>130 auf
            var shader=(ShaderMaterial)mesh.SurfaceGetMaterial(0);  // ↳ Initialisiert shader mit (ShaderMaterial)mesh.SurfaceGetMaterial(0)
            Must(shader.GetShaderParameter("broad_colour").As<Texture2D>()==SurfaceSet.Load("weed_plant_02").Colour&&  // ↳ Prüft „Farb- und Reliefkarten am Blatt“
                shader.GetShaderParameter("toothed_normal").As<Texture2D>()==SurfaceSet.Load("nettle_plant").Normal,  // ↳ Verknüpft die Teilausdrücke mit ==
                "Farb- und Reliefkarten am Blatt");  // ↳ Übergibt "Farb- und Reliefkarten am Blatt"
        }finally{canopy.Free();}  // ↳ Ende von geschützter Abschnitt
        GD.Print("OK BLATTLICHT · 2K Blattfotos auf gebogenen Flächen, freie und verdeckte Blattseiten");  // ↳ Gibt "OK BLATTLICHT · 2K Blattfotos… aus
        GD.Print("OK BLATTADERN · vier verzweigte Blattreliefs mit Mittelrippe, Seitenadern und Mipmaps");  // ↳ Gibt "OK BLATTADERN · vier verzweigte… aus
        GD.Print("OK ACKERKRUME · 101 Feuchtestufen, Furchen, Steine und Spreu");  // ↳ Gibt "OK ACKERKRUME · 101… aus
        GD.Print($"OK OBERFLÄCHEN · {Skins.Length} Sätze · {files.Count} eindeutige 1K/2K/4K-Texturen mit Farbe, Normalen und Rauheit");  // ↳ Gibt $"OK OBERFLÄCHEN · {Skins… aus
    }  // ↳ Ende von SurfaceChecks

    // Schiefer wie im Zielbild (BP-021.03): Der Hühnerstall in der Startansicht des Schaugartens trägt größere blaugraue Platten
    // mit dunkler Oberkante. Laubflechten wachsen in gelappten Gruppen, Gelbflechten als Sprenkel, Moos in Büscheln.
    // Die Probe liest die Regeln im Shader und rechnet die Flechtengruppen auf allen Schieferflächen des Modells nach.
    void SlateLichenChecks()  // ↳ Läuft in jeder Klickfolge ohne Bildausgabe und ohne Testhof.
    {  // ↳ Beginn der Schieferprobe.
        string code=Architecture.CladdingCode;  // ↳ Quelltext des Fassadenshaders.
        int from=code.IndexOf("if(slate){"),to=code.IndexOf("wet=clamp(wet+.21*film_water*moss,0.,1.);");  // ↳ Schieferblock bis zur Nässe im Moos.
        string[] rule={"vec3 colony_cell=floor(place/.3);","colony_lot+=dot(colony_lot,colony_lot.yxz+33.33);",  // ↳ Zelle und Mischung der Zufallswerte.
            "colony_lot=fract((colony_lot.xxy+colony_lot.yxx)*colony_lot.zyx);","float reach=(.05+.06*colony_lot.y*colony_lot.y)*step(.3,colony_lot.z);",  // ↳ Zufallswerte und Größe der Gruppe.
            "vec3 offset=place-(colony_cell+.25+.5*colony_lot)*.3;","float turn=6.2832*fract(colony_lot.x*(1.+1.618*float(k))+.37*float(k));",  // ↳ Mitte und Richtung der Nachbarflecken.
            "float lobe=reach*scale*(.35+.3*fract(colony_lot.y*7.13+.61*float(k)));","vec2 gap=spot-(k==0?vec2(0.):reach*scale*.55*vec2(cos(turn),sin(turn)));",  // ↳ Größe und Lage der Flecken.
            "float rim=lobe*(1.+.18*sin(9.*atan(gap.y,gap.x)+3.*turn)+.08*(speck-.5));","step(.7,colony_lot.x)","moss*=smoothstep(.3,.6,tuft);",  // ↳ Rand, Goldanteil und Moosbüschel.
            "vec4 tuft_seed=fract(sin(dot(tuft_cell,vec2(127.1,311.7))+vec4(0.,127.1,311.7,438.8))*43758.55);"};  // ↳ Zufallswerte der Moosbüschel.
        Must(from>0&&to>from&&rule.All(line=>code.IndexOf(line) is int at&&at>from&&at<to)&&!code.Contains("float lace="),"Flechten und Moos im Schieferblock");  // ↳ Alle Regeln im Schieferblock, keine Flechtenlinien über ganze Platten mehr.
        static float Fract(float x)=>x-MathF.Floor(x);  // ↳ Wie fract im Shader.
        static float Smooth(float a,float b,float x){float t=Math.Clamp((x-a)/(b-a),0,1);return t*t*(3-2*t);}  // ↳ Wie smoothstep im Shader.
        static float Luma(Color c)=>.2126f*c.R+.7152f*c.G+.0722f*c.B;  // ↳ Helligkeit einer Punktfarbe.
        static (float Cover,int Lobes,Vector3 Cell,Vector3 Lot) Colony(Vector3 place,Vector3 across){  // ↳ Deckung und getroffene Flecken an einem Punkt wie im Shader.
            var cell=(place/.3f).Floor();  // ↳ colony_cell.
            var lot=new Vector3(Fract(cell.X*.1031f),Fract(cell.Y*.1030f),Fract(cell.Z*.0973f));  // ↳ Erster Schritt von colony_lot.
            lot+=Vector3.One*lot.Dot(new Vector3(lot.Y,lot.X,lot.Z)+Vector3.One*33.33f);  // ↳ Mischt die drei Achsen.
            lot=new(Fract((lot.X+lot.Y)*lot.Z),Fract((lot.X+lot.X)*lot.Y),Fract((lot.Y+lot.X)*lot.X));  // ↳ (xxy+yxx)*zyx.
            float reach=(.05f+.06f*lot.Y*lot.Y)*(lot.Z>=.3f?1:0);  // ↳ Radius der Gruppe, drei von zehn Zellen bleiben frei.
            var offset=place-(cell+Vector3.One*.25f+.5f*lot)*.3f;  // ↳ Abstand zur Mitte der Gruppe.
            var level=across.Cross(Vector3.Up);level=level.Length()>.1f?level.Normalized():Vector3.Right;  // ↳ Waagerechte Richtung in der Fläche.
            var spot=new Vector2(offset.Dot(level),offset.Dot(across.Cross(level)));float lift=offset.Dot(across);  // ↳ Lage in der Fläche und Abstand der Fläche.
            float cover=0;int lobes=0;  // ↳ Deckung und getroffene Flecken.
            if(reach>.001f&&MathF.Abs(lift)<reach){  // ↳ Die Fläche schneidet die Kugel um die Mitte.
                float scale=MathF.Sqrt(1-lift*lift/(reach*reach));  // ↳ Schnittkreis.
                for(int k=0;k<4;k++){  // ↳ Mittlerer Fleck und drei Nachbarn.
                    float turn=6.2832f*Fract(lot.X*(1+1.618f*k)+.37f*k);  // ↳ Richtung des Nachbarflecks.
                    float lobe=reach*scale*(.35f+.3f*Fract(lot.Y*7.13f+.61f*k));  // ↳ Radius des Flecks.
                    var gap=spot-(k==0?Vector2.Zero:reach*scale*.55f*new Vector2(MathF.Cos(turn),MathF.Sin(turn)));  // ↳ Abstand zum Fleck.
                    float rim=lobe*(1+.18f*MathF.Sin(9*MathF.Atan2(gap.Y,gap.X)+3*turn));  // ↳ Gelappter Rand bei mittlerem Sprenkel.
                    float hit=1-Smooth(rim-.004f,rim+.002f,gap.Length());  // ↳ Deckung durch diesen Fleck.
                    if(hit>.5f)lobes|=1<<k;  // ↳ Merkt den getroffenen Fleck.
                    cover=Math.Max(cover,hit);  // ↳ Stärkster Fleck zählt.
                }  // ↳ Ende der Flecken.
            }  // ↳ Ende der Gruppe.
            return (cover,lobes,cell,lot);  // ↳ Ergebnis für diesen Punkt.
        }  // ↳ Ende der Nachrechnung.
        static float Tuft(Vector3 place){  // ↳ Anteil der Mooszone, der als Büschel stehen bleibt, wie im Shader.
            var at=new Vector2(place.X,place.Z)*13f+place.Y*new Vector2(5.1f,3.3f);  // ↳ tuft_at.
            var cell=at.Floor();var mix=at-cell;mix=mix*mix*(new Vector2(3,3)-2*mix);  // ↳ Zelle und weicher Übergang.
            float seed=cell.Dot(new Vector2(127.1f,311.7f));  // ↳ Grundwert der Zelle.
            float Corner(float shift)=>Fract(MathF.Sin(seed+shift)*43758.55f);  // ↳ Zufallswert je Zellecke.
            return Smooth(.3f,.6f,Mathf.Lerp(Mathf.Lerp(Corner(0),Corner(127.1f),mix.X),Mathf.Lerp(Corner(311.7f),Corner(438.8f),mix.X),mix.Y));  // ↳ Wertrauschen und Schwelle.
        }  // ↳ Ende der Moosbüschel.
        var coop=(MeshInstance3D)Architecture.Model("coop");  // ↳ Dasselbe Modell wie in der Startansicht des Schaugartens.
        try{  // ↳ Gibt das Modell auch bei einem Fehler frei.
            var mesh=coop.Mesh;int surface=-1;  // ↳ Fläche mit Schieferdeckung.
            for(int i=0;i<mesh.GetSurfaceCount();i++)if(mesh.SurfaceGetMaterial(i).ResourceName=="roof_slates_02")surface=i;  // ↳ Wie in SurfaceChecks.
            Must(surface>=0,"Schieferfläche am Hühnerstall");  // ↳ Das Dach ist mit Schiefer gedeckt.
            using var arrays=mesh.SurfaceGetArrays(surface);  // ↳ Punkte, Normalen, Farben und Dreiecke.
            var points=arrays[(int)Mesh.ArrayType.Vertex].AsVector3Array();var normals=arrays[(int)Mesh.ArrayType.Normal].AsVector3Array();  // ↳ Lage und Ausrichtung.
            var colours=arrays[(int)Mesh.ArrayType.Color].AsColorArray();var corners=arrays[(int)Mesh.ArrayType.Index].AsInt32Array();  // ↳ Farben und Dreiecke.
            float blue=colours.Average(c=>c.B)/colours.Average(c=>c.R);  // ↳ Blau zu Rot über alle Schieferpunkte.
            float course=points[1].DistanceTo(points[0]),width=points[20].DistanceTo(points[0]),top=Luma(colours[1])/Luma(colours[0]);  // ↳ Erste Platte an der Traufe: Länge, Breite, Oberkante zu Unterkante.
            Must(blue>=1.4f&&course>=.25f&&width>=.3f&&top<=.85f,$"Große blaugraue Platten · Blau/Rot {blue:F2} · {course*100:F0} × {width*100:F0} cm · Oberkante {top:F2}");  // ↳ Mit den alten Platten 1,22, 22 × 25 cm und 0,98.
            float area=0,covered=0;int samples=0,tufted=0;  // ↳ Flächen und Stichproben.
            var groups=new Dictionary<Vector3,(bool Gold,int Lobes)>();  // ↳ Gefundene Gruppen je Zelle.
            const int steps=6;  // ↳ 21 Stichproben je Dreieck.
            for(int t=0;t+2<corners.Length;t+=3){  // ↳ Jedes Dreieck der Schieferfläche.
                Vector3 a=points[corners[t]],b=points[corners[t+1]],c=points[corners[t+2]];  // ↳ Ecken des Dreiecks.
                float size=(b-a).Cross(c-a).Length()*.5f;  // ↳ Fläche des Dreiecks.
                if(size<1e-7f)continue;  // ↳ Entartete Dreiecke tragen nichts bei.
                var across=(normals[corners[t]]+normals[corners[t+1]]+normals[corners[t+2]]).Normalized();  // ↳ Mittlere Normale wie NORMAL im Shader.
                float weight=size/(steps*(steps+1)/2);  // ↳ Gleiches Gewicht je Stichprobe.
                for(int u=0;u<steps;u++)for(int v=0;v<steps-u;v++){  // ↳ Gleichmäßiges Raster im Dreieck.
                    var place=a+(b-a)*((u+1/3f)/steps)+(c-a)*((v+1/3f)/steps);  // ↳ Mittelpunkt eines Teildreiecks.
                    var (cover,lobes,cell,lot)=Colony(place,across);area+=weight;samples++;  // ↳ Flechtenregel wie im Shader.
                    if(cover>.5f){covered+=weight;groups[cell]=(lot.X>=.7f,groups.GetValueOrDefault(cell).Lobes|lobes);}  // ↳ Merkt Gruppe, Farbe und Flecken.
                    if(Tuft(place)>.5f)tufted++;  // ↳ Hier bliebe Moos als Büschel stehen.
                }  // ↳ Ende des Rasters.
            }  // ↳ Ende der Dreiecke.
            float share=covered/area,tufts=(float)tufted/samples;  // ↳ Flechtenanteil der Fläche und Büschelanteil der Mooszone.
            int gold=groups.Values.Count(g=>g.Gold),lobed=groups.Values.Count(g=>(g.Lobes&(g.Lobes-1))!=0);  // ↳ Gelbe und gelappte Gruppen.
            Must(share>.015f&&share<.05f&&groups.Count>=25&&gold*5>=groups.Count&&gold*2<=groups.Count&&lobed*5>=groups.Count*3&&tufts>.35f&&tufts<.65f,  // ↳ Flecken statt Flächen, wie im Zielbild.
                $"Flechtengruppen am Hühnerstall · {share*100:F1} % · {groups.Count} Gruppen · {gold} gelb · {lobed} gelappt · Moos {tufts*100:F0} %");  // ↳ Nennt die nachgerechneten Werte.
            var de=System.Globalization.CultureInfo.GetCultureInfo("de-DE");  // ↳ Deutsche Zahlen im Protokoll.
            GD.Print(string.Create(de,$"OK SCHIEFERFLECHTEN · Hühnerstall mit {course*100:F0} × {width*100:F0} cm großen Platten, Blau zu Rot {blue:F2}, Oberkante {top*100:F0} % der Unterkante · Laubflechten auf {share*100:F1} % der Fläche in {groups.Count} Gruppen, {lobed} gelappt, {gold} gelb · Moos in Büscheln auf {tufts*100:F0} % der Zone · keine Flechtenlinien"));  // ↳ Nennt die nachgerechneten Werte.
        }finally{coop.Free();}  // ↳ Gibt das Probenmodell frei.
    }  // ↳ Ende der Schieferprobe.

    // Gießkanne und Holzeimer stehen am aktiven Modell der eigenen Hütte. Die Maße beziehen sich auf das
    // kleine Landhaus: Vorderwand bei 1,755 m, Stufe bis 0,715 m neben der Türmitte, rechter Blumenkasten
    // ab 0,74 m Höhe, Kletterpflanze ab 2,08 m, Grundfläche 6 × 5 m um die Hausmitte.
    void DoorstepChecks()  // ↳ Prüft Lage und Umfang der Gegenstände vor der Tür
    {  // ↳ Beginn von DoorstepChecks
        const float front=1.755f;  // ↳ Vorderwand des kleinen Landhauses im Hausmodell
        var hut=V.S.Sites.First(site=>site.Kind=="hut");  // ↳ Die eigene Hütte gibt es in jedem Tal genau einmal
        var can=World.PropBounds(hut.Id,Haven.Prop.Can);  // ↳ Hüllquader der Gießkanne im Hausmodell oder null
        var bucket=World.PropBounds(hut.Id,Haven.Prop.Bucket);  // ↳ Hüllquader von Eimer und Henkel oder null
        var basket=World.PropBounds(hut.Id,Haven.Prop.Basket);  // ↳ Hüllquader des Weidenkorbs oder null
        Must(can is {} && bucket is {} && basket is {},"Gießkanne, Holzeimer und Weidenkorb vollständig an der Hütte");  // ↳ Jedes Teil steht genau einmal am aktiven Modell
        foreach(var box in new[]{can!.Value,bucket!.Value,basket!.Value}){  // ↳ Alle Gegenstände erfüllen dieselben Lageregeln
            Must(box.Position.Y>-.02f&&box.Position.Y<.005f,"Gegenstand steht auf dem Boden "+box);  // ↳ Höchstens 2 cm in der Erde, nie schwebend
            Must(box.End.Y<.74f,"Gegenstand bleibt unter dem Blumenkasten "+box);  // ↳ Henkel und Tülle berühren den Kasten nicht
            Must(box.Position.Z>front+.05f&&box.End.Z<2.5f,"Vor dem Sockel und in der Grundfläche "+box);  // ↳ Weder im Sockel noch über die 5 m tiefe Fläche hinaus
        }  // ↳ Ende von Schleife über alle Gegenstände
        foreach(var box in new[]{can.Value,bucket.Value})  // ↳ Kanne und Eimer stehen rechts der Tür
            Must(box.Position.X>.8f&&box.End.X<2.08f,"Stufe, Zugang und Kletterpflanze frei "+box);  // ↳ Rechts neben dem Zugang, links von der Kletterpflanze
        Must(basket.Value.End.X<-.8f&&basket.Value.Position.X>-1.88f,"Stufe, Zugang und Blumentopf frei "+basket.Value);  // ↳ Links der Stufe, rechts vom Tontopf an der Ecke mit 19 cm Halbmesser
        Must(!can.Value.Intersects(bucket.Value),"Kanne und Eimer stehen getrennt");  // ↳ Die Hüllquader berühren sich nicht
        foreach(var site in V.S.Sites.Where(site=>site.Kind is "house" or "inn"))  // ↳ Nachbarhäuser und Gasthof
            Must(World.PropBounds(site.Id,Haven.Prop.Bucket)==null&&World.PropBounds(site.Id,Haven.Prop.Basket)==null,"Holzeimer und Weidenkorb nur an der eigenen Hütte "+site.Id);  // ↳ Fremde Häuser bleiben unverändert
        GD.Print($"OK HÜTTENTÜR · Gießkanne {can.Value.Size.Y*100:0} cm und Holzeimer {bucket.Value.Size.Y*100:0} cm hoch rechts der Tür, Weidenkorb {basket.Value.Size.Y*100:0} cm hoch links, am Boden, in der Grundfläche, frei von Stufe, Blumenkästen, Blumentopf und Kletterpflanze, nur an der eigenen Hütte");  // ↳ Meldet die geprüften Maße
    }  // ↳ Ende von DoorstepChecks

    void CropVariantChecks()  // ↳ Definiert die Aktion CropVariantChecks
    {  // ↳ Beginn von CropVariantChecks
        foreach(uint seed in new uint[]{0,263,uint.MaxValue})  // ↳ Verarbeitet jedes seed aus new uint[]{0,263,uint.MaxValue}
        for(int x=-5;x<=4;x++)for(int z=-5;z<=4;z++){  // ↳ Wiederholt den Schritt, solange x<=4
            int forms=0;  // ↳ Initialisiert forms mit 0
            for(int i=0;i<2;i++)for(int j=0;j<2;j++)  // ↳ Wiederholt den Schritt, solange i<2
                forms|=1<<Crops.Variant(seed,new(x+i*2,z+j*2));  // ↳ Aktualisiert forms über |= mit 1<<Crops.Variant(seed,new(x…
            Must(forms==15,"Wiederholung im Beetquadrat");  // ↳ Prüft „Wiederholung im Beetquadrat“
        }  // ↳ Ende von Zählschleife
        int samples=0;  // ↳ Initialisiert samples mit 0
        foreach(string key in CropsList){  // ↳ Verarbeitet jedes key aus CropsList
            var shapes=new HashSet<Vector3>();  // ↳ Initialisiert shapes mit ein neues Objekt vom Typ HashSet<Vector3>
            for(int v=0;v<4;v++){  // ↳ Wiederholt den Schritt, solange v<4
                var bed=Crops.Model(key,4,false,false,v,-2);  // ↳ Initialisiert bed mit Crops.Model(key,4,false,false,v,-2)
                var copy=Crops.Model(key,4,true,true,v,-2);  // ↳ Initialisiert copy mit Crops.Model(key,4,true,true,v,-2)
                try{  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
                    var mesh=bed.GetNode<MeshInstance3D>("Kultur").Mesh;  // ↳ Initialisiert mesh mit bed.GetNode<MeshInstance3D>("Kultur").Mesh
                    Must(shapes.Add(mesh.GetAabb().Size),"Doppelte Wuchsform "+key+" "+v);  // ↳ Prüft shapes.Add(mesh.GetAabb().Size)
                    Must(mesh==copy.GetNode<MeshInstance3D>("Kultur").Mesh,  // ↳ Prüft mesh==copy.GetNode<MeshInstance3…
                        "Feuchte oder Beikraut ändert die Modellvariante "+key+" "+v);  // ↳ Übergibt "Feuchte oder Beikraut ändert die…
                    if(key is "tomato" or "berry" or "pea" or "bean")FoliageChecks(key,v,mesh);  // ↳ Ruft FoliageChecks auf, falls key is "tomato" or "berry" or "pea" or…
                    if(key is "tomato" or "lettuce" or "pumpkin" or "pea" or "bean" or "carrot" or "radish" or "berry")PivotChecks(key,v);  // ↳ Ruft PivotChecks auf, falls key is "tomato" or "lettuce" or…
                    if(key=="tomato"){  // ↳ Führt den Zweig aus, wenn key=="tomato"
                        var trained=Crops.Model(key,4,false,false,v,-2,true);  // ↳ Initialisiert trained mit Crops.Model(key,4,false,false,v,-2,true)
                        try{  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
                            var shelter=trained.GetNode<MeshInstance3D>("Kultur").Mesh;  // ↳ Initialisiert shelter mit trained.GetNode<MeshInstance3D>("Kultur")…
                            Must(shelter!=mesh,"Getrennter Cache der Stabtomaten unter Glas");  // ↳ Prüft „Getrennter Cache der Stabtomaten unter Glas“
                            using var surface=shelter.SurfaceGetArrays(0);  // ↳ Initialisiert surface mit shelter.SurfaceGetArrays(0)
                            var points=surface[(int)Mesh.ArrayType.Vertex].AsVector3Array();  // ↳ Initialisiert points mit surface[(int)Mesh.ArrayType.Vertex]…
                            foreach(var pt in points){  // ↳ Verarbeitet jedes pt aus points
                                float top=Architecture.GlassEave+Architecture.GlassRise*(1-2*Math.Abs(pt.Z)/Architecture.GlassDepth);  // ↳ Initialisiert top mit Architecture.GlassEave+Architecture…
                                Must(pt.Y+.28f<top-.035f,"Abstand zum Glasdach");  // ↳ Prüft „Abstand zum Glasdach“
                            }  // ↳ Ende von Schleife über points
                            Crops.CheckSockets(key,v,3,true);Crops.CheckSockets(key,v,4,true);  // ↳ Ruft Crops.CheckSockets auf
                        }finally{trained.Free();}  // ↳ Ende von geschützter Abschnitt
                    }  // ↳ Ende von Bedingung key=="tomato"
                    if(key is "berry" or "tomato"){  // ↳ Führt den Zweig aus, wenn key is "berry" or "tomato"
                        Crops.CheckSockets(key,v,3);  // ↳ Ruft Crops.CheckSockets auf
                        Crops.CheckSockets(key,v,4);  // ↳ Ruft Crops.CheckSockets auf
                    }  // ↳ Ende von Bedingung key is "berry" or "tomato"
                    samples++;  // ↳ Erhöht samples um eins
                }finally{copy.Free();bed.Free();}  // ↳ Ende von geschützter Abschnitt
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Schleife über CropsList
        Crops.CheckOrgans();  // ↳ Ruft Crops.CheckOrgans auf
        Crops.CoverageChecks();  // ↳ Ruft Crops.CoverageChecks auf
        GD.Print("OK BLATTFALTEN · Kopfsalat und Kürbis, Blattrelief beider Wuchsstufen und gerippte Frucht");  // ↳ Gibt "OK BLATTFALTEN · Kopfsalat und… aus
        GD.Print("OK STABTOMATE · Dachabstand, Fruchtstiele unter Glas, unverrückte Stützen, Jutebindung und freie Rispen");  // ↳ Gibt "OK STABTOMATE · Dachabstand,… aus
        GD.Print("OK FRUCHTSTIELE · Kelch, Frucht und Stiel von Tomate und Erdbeere in 16 Nah- und Fernpaaren");  // ↳ Gibt "OK FRUCHTSTIELE · Kelch, Frucht… aus
        GD.Print("OK WURZELGEMÜSE · Möhrenfiedern, Radieschenrosetten und Bodenschluss in vier Varianten");  // ↳ Gibt "OK WURZELGEMÜSE · Möhrenfiedern… aus
        GD.Print("OK FRUCHTAUFLAGE · Kürbisse in vier Beetformen und je 13 Winkeln an der Furche");  // ↳ Gibt "OK FRUCHTAUFLAGE · Kürbisse in… aus
        GD.Print("OK WURZELPUNKTE · acht Kulturen, 32 Beetvarianten, feste Drehpunkte je Pflanze, bewegliche Blattstiele und Hülsen mit Kelchanschluss");  // ↳ Gibt "OK WURZELPUNKTE · acht Kulturen… aus
        GD.Print($"OK BEETVARIANTEN · {samples} Einzelpflanzen, vier Formen je Kultur, 300 Beetquadrate, geteilte Modelle");  // ↳ Gibt $"OK BEETVARIANTEN · {samples}… aus
        GD.Print("OK FRUCHTTRIEBE · Tomate und Erdbeere, gleiche Blattstellung vor der Blüte, im Fruchtansatz und bei Reife");  // ↳ Gibt "OK FRUCHTTRIEBE · Tomate und… aus
    }  // ↳ Ende von CropVariantChecks

    void PivotChecks(string key,int variant){  // ↳ Definiert die Aktion PivotChecks
        var points=new Dictionary<int,Vector2>();  // ↳ Initialisiert points mit ein neues Objekt vom Typ Dictionary<int,Vector2>
        Vector3[]? canes=null;  // ↳ Initialisiert canes mit null
        foreach(int stage in new[]{2,4}){  // ↳ Verarbeitet jedes stage aus new[]{2,4}
            var field=Crops.Model(key,stage,false,false,variant,0);  // ↳ Initialisiert field mit Crops.Model(key,stage,false,false,variant…
            try{  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
                var mesh=field.GetNode<MeshInstance3D>("Kultur").Mesh;  // ↳ Initialisiert mesh mit field.GetNode<MeshInstance3D>("Kultur")…
                using var a=mesh.SurfaceGetArrays(0);  // ↳ Initialisiert a mit mesh.SurfaceGetArrays(0)
                var vertices=a[(int)Mesh.ArrayType.Vertex].AsVector3Array();  // ↳ Initialisiert vertices mit a[(int)Mesh.ArrayType.Vertex]…
                var colours=a[(int)Mesh.ArrayType.Color].AsColorArray();  // ↳ Initialisiert colours mit a[(int)Mesh.ArrayType.Color].AsColorArray(…
                var tags=a[(int)Mesh.ArrayType.TexUV2].AsVector2Array();  // ↳ Initialisiert tags mit a[(int)Mesh.ArrayType.TexUV2]…
                var halves=System.Runtime.InteropServices.MemoryMarshal.Cast<byte,Half>(  // ↳ Initialisiert halves mit System.Runtime.InteropServices…
                    a[(int)Mesh.ArrayType.Custom0].AsByteArray().AsSpan());  // ↳ Übergibt a[(int)Mesh.ArrayType.Custom0].AsByteArray…
                Must(halves.Length==vertices.Length*2,"Drehpunkte "+key);  // ↳ Prüft halves.Length==vertices.Length*2
                if(key is "tomato" or "lettuce" or "pumpkin" or "carrot" or "radish" or "berry"){  // ↳ Führt den Zweig aus, wenn key is "tomato" or "lettuce" or…
                    var joints=a[(int)Mesh.ArrayType.Custom1].AsByteArray();  // ↳ Initialisiert joints mit a[(int)Mesh.ArrayType.Custom1].AsByteArray…
                    Must(joints.Length==vertices.Length*4,"Blattgelenke "+key);  // ↳ Prüft joints.Length==vertices.Length*4
                    int branches=0,anchored=0;  // ↳ Legt branches, anchored vom Typ int an
                    var supported=new HashSet<int>();  // ↳ Initialisiert supported mit ein neues Objekt vom Typ HashSet<int>
                    float drop=0;  // ↳ Initialisiert drop mit 0
                    for(int i=0;i<vertices.Length;i++){  // ↳ Wiederholt den Schritt, solange i<vertices.Length
                        if(joints[i*4+2]==0)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls joints[i*4+2]==0
                        if(joints[i*4+2]>=240){  // ↳ Führt den Zweig aus, wenn joints[i*4+2]>=240
                            Must(key=="pumpkin"&&joints[i*4+2]==240+variant,"Fruchtauflage im falschen Beet");  // ↳ Prüft „Fruchtauflage im falschen Beet“
                            if(tags[i].X!=2||!supported.Add(Mathf.RoundToInt(colours[i].A*255)))continue;  // ↳ Wechselt zum nächsten Durchlauf, falls tags[i].X!=2||!supported.Add(Mathf…
                            Vector2 pivot=new((float)halves[i*2],(float)halves[i*2+1]);  // ↳ Initialisiert pivot mit eine neue Instanz mit ((float)halves[i*2],(float)halves[i*2+1])
                            var actual=new Vector2(vertices[i].X,vertices[i].Z)-pivot;  // ↳ Initialisiert actual mit new Vector2(vertices[i].X,vertices[i].Z…
                            var approx=new Vector2(joints[4*i]-128,joints[4*i+1]-128)/160;  // ↳ Initialisiert approx mit new Vector2(joints[4*i]-128,joints[4*i+1…
                            for(int n=-6;n<=6;n++){  // ↳ Wiederholt den Schritt, solange n<=6
                                var planted=pivot+actual.Rotated(n*.12f);  // ↳ Initialisiert planted mit pivot+actual.Rotated(n*.12f)
                                var b=pivot+approx.Rotated(n*.12f);  // ↳ Initialisiert b mit pivot+approx.Rotated(n*.12f)
                                float bottom=vertices[i].Y-joints[4*i+3]*.001f+.062f;  // ↳ Initialisiert bottom mit vertices[i].Y-joints[4*i+3]*.001f+.062f
                                float y=bottom+Math.Max(0,Crops.Topsoil(b.X,b.Y,variant))-.008f;  // ↳ Initialisiert y mit bottom+Math.Max(0,Crops.Topsoil(b.X,b.Y…
                                float gap=y-Math.Max(0,Crops.Topsoil(planted.X,planted.Y,variant));  // ↳ Initialisiert gap mit y-Math.Max(0,Crops.Topsoil(planted.X…
                                Must(gap is <.007f and >-.025f,"Kürbis über der Furche "+gap);  // ↳ Prüft gap is <.007f and >-.025f
                            }  // ↳ Ende von Zählschleife
                            continue;  // ↳ Wechselt zum nächsten Durchlauf
                        }  // ↳ Ende von Bedingung joints[i*4+2]>=240
                        float length=(joints[4*i]-128)/160f;  // ↳ Initialisiert length mit (joints[4*i]-128)/160f
                        float rise=(joints[4*i+1]-128)/160f;  // ↳ Initialisiert rise mit (joints[4*i+1]-128)/160f
                        float bend=joints[4*i+2]/510f;  // ↳ Initialisiert bend mit joints[4*i+2]/510f
                        float movement=length*MathF.Sin(bend)+rise*(1-MathF.Cos(bend));  // ↳ Initialisiert movement mit length*MathF.Sin(bend)+rise*(1-MathF.Cos…
                        Must(bend<.4f&&MathF.Abs(length)<.79f&&MathF.Abs(rise)<.79f&&  // ↳ Prüft bend<.4f&&MathF.Abs(length)<…
                            MathF.Round(tags[i].X) is not (2 or 5),"Hebel und Fruchtstiel "+key);  // ↳ Ruft MathF.Round mit tags[i].X auf
                        if(MathF.Abs(length)+MathF.Abs(rise)<.03f)anchored++;  // ↳ Erhöht anchored um eins, falls MathF.Abs(length)+MathF.Abs(rise)<.03f
                        drop=Math.Max(movement,drop);  // ↳ Setzt drop auf den größeren Wert aus (movement,drop)
                        branches++;  // ↳ Erhöht branches um eins
                    }  // ↳ Ende von Zählschleife
                    if(key=="pumpkin"&&stage==4)Must(supported.Count==points.Count,"Frucht ohne Auflage");  // ↳ Prüft „Frucht ohne Auflage“, falls key=="pumpkin"&&stage==4
                    Must(branches>30&&anchored>2&&drop>(key=="lettuce"?.013f:key is "carrot" or "radish" or "berry"?.019f:.041f),  // ↳ Prüft branches>30&&anchored>2&&drop>…
                        $"Bewegung der Blattstiele {key} {stage} {drop}");  // ↳ Übergibt $"Bewegung der Blattstiele {key} {stage}…
                }  // ↳ Ende von Bedingung key is "tomato" or "lettuce" or…
                if(key is "carrot" or "radish"){  // ↳ Führt den Zweig aus, wenn key is "carrot" or "radish"
                    var normal=a[(int)Mesh.ArrayType.Normal].AsVector3Array();  // ↳ Initialisiert normal mit a[(int)Mesh.ArrayType.Normal]…
                    var shoots=new HashSet<int>();  // ↳ Initialisiert shoots mit ein neues Objekt vom Typ HashSet<int>
                    int crowns=0;  // ↳ Initialisiert crowns mit 0
                    for(int i=0;i<vertices.Length;i++){  // ↳ Wiederholt den Schritt, solange i<vertices.Length
                        if(tags[i].X==6){  // ↳ Führt den Zweig aus, wenn tags[i].X==6
                            if(i==0||tags[i-1].X!=6){  // ↳ Führt den Zweig aus, wenn i==0||tags[i-1].X!=6
                                var soil=Crops.Topsoil((float)halves[i*2],(float)halves[i*2+1],variant);  // ↳ Initialisiert soil mit Crops.Topsoil((float)halves[i*2],(float…
                                float bottom=vertices[i].Y,top=bottom;  // ↳ Legt bottom, top vom Typ float an
                                for(int j=i;j<vertices.Length&&tags[j].X==6;j++){  // ↳ Wiederholt den Schritt, solange j<vertices.Length&&tags[j].X==6
                                    bottom=Math.Min(bottom,vertices[j].Y);top=Math.Max(top,vertices[j].Y);  // ↳ Setzt bottom auf den kleineren Wert aus (bottom,vertices[j].Y)
                                }  // ↳ Ende von Zählschleife
                                Must(bottom<soil-.032f&&top>soil+.008f,  // ↳ Prüft bottom<soil-.032f&&top>soil+…
                                    $"Wurzelhals {key}/{variant}/{stage} · unten {bottom} oben {top} Grund {soil}");  // ↳ Übergibt $"Wurzelhals {key}/{variant}/{stage} ·…
                                crowns++;  // ↳ Erhöht crowns um eins
                            }  // ↳ Ende von Bedingung i==0||tags[i-1].X!=6
                            continue;  // ↳ Wechselt zum nächsten Durchlauf
                        }  // ↳ Ende von Bedingung tags[i].X==6
                        if(tags[i].X!=(key=="carrot"?7:1))continue;  // ↳ Wechselt zum nächsten Durchlauf, falls tags[i].X!=(key=="carrot"?7:1)
                        Must(normal[i].IsFinite()&&normal[i].LengthSquared()>.95f,"Blattnormale "+key);  // ↳ Prüft normal[i].IsFinite()&&normal[i]…
                        shoots.Add(Mathf.RoundToInt(colours[i].A*255));  // ↳ Ergänzt Mathf.RoundToInt(colours[i]… in shoots
                    }  // ↳ Ende von Zählschleife
                    int expected=Bloom.Planting.For(Valley.Content.Goods[key]).Plants;  // ↳ Initialisiert expected mit Bloom.Planting.For(Valley.Content.Goods…
                    Must(shoots.Count==expected&&crowns==(stage==4?expected:0),"Rosette und Knolle "+key);  // ↳ Prüft shoots.Count==expected&&crowns==…
                }  // ↳ Ende von Bedingung key is "carrot" or "radish"
                if(key is "lettuce" or "pumpkin"){  // ↳ Führt den Zweig aus, wenn key is "lettuce" or "pumpkin"
                    var normals=a[(int)Mesh.ArrayType.Normal].AsVector3Array();  // ↳ Initialisiert normals mit a[(int)Mesh.ArrayType.Normal]…
                    var uv=a[(int)Mesh.ArrayType.TexUV].AsVector2Array();  // ↳ Initialisiert uv mit a[(int)Mesh.ArrayType.TexUV]…
                    int folds=0;  // ↳ Initialisiert folds mit 0
                    for(int i=0;i<vertices.Length;i++){  // ↳ Wiederholt den Schritt, solange i<vertices.Length
                        if(tags[i].X!=1)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls tags[i].X!=1
                        Must(normals[i].IsFinite()&&normals[i].LengthSquared()>.95f&&vertices[i].IsFinite(),"Blattwölbung "+key);  // ↳ Prüft normals[i].IsFinite()&&normals[i…
                        if(Math.Abs(uv[i].X)>.28f&&Math.Abs(uv[i].X)<.39f)folds++;  // ↳ Erhöht folds um eins, falls Math.Abs(uv[i].X)>.28f&&Math.Abs(uv[i].X…
                    }  // ↳ Ende von Zählschleife
                    Must(folds>50,"Innere Blattfaltung "+key);  // ↳ Prüft folds>50
                    if(key=="pumpkin"&&stage==4)Must(tags.Count(tag=>tag.X==2)>=540,"Kürbisrippen");  // ↳ Prüft „Kürbisrippen“, falls key=="pumpkin"&&stage==4
                }  // ↳ Ende von Bedingung key is "lettuce" or "pumpkin"
                if(key=="tomato"){  // ↳ Führt den Zweig aus, wenn key=="tomato"
                    var supports=vertices.Where((_,i)=>tags[i].X==8).ToArray();  // ↳ Initialisiert supports mit ein Array aus vertices.Where((_,i)=>tags[i].X==8)
                    var uv=a[(int)Mesh.ArrayType.TexUV].AsVector2Array();  // ↳ Initialisiert uv mit a[(int)Mesh.ArrayType.TexUV]…
                    var ties=uv.Where((_,i)=>tags[i].X==9).Select(p=>p.X).ToHashSet();  // ↳ Initialisiert ties mit uv.Where((_,i)=>tags[i].X==9).Select(p=>p…
                    Must(supports.Length>50&&supports.Min(p=>p.Y)<.052f&&supports.Max(p=>p.Y)>1&&  // ↳ Prüft „Stabeinlass und Bindung“
                        ties.SetEquals(new[]{0f,.5f,1f}),"Stabeinlass und Bindung");  // ↳ Ruft ties.SetEquals mit new[]{0f,.5f,1f} auf
                    if(stage==2)canes=supports;  // ↳ Setzt canes auf supports, falls stage==2
                    else{  // ↳ Führt den Alternativzweig aus
                        float lowest=vertices.Where((_,i)=>MathF.Round(tags[i].X)==2).Min(p=>p.Y);  // ↳ Initialisiert lowest mit vertices.Where((_,i)=>MathF.Round(tags[i]…
                        Must(canes!.SequenceEqual(supports)&&lowest>.15f,$"Feste Stäbe und freie Rispen {lowest}");  // ↳ Prüft canes!.SequenceEqual(supports…
                    }  // ↳ Ende von Alternativzweig
                }  // ↳ Ende von Bedingung key=="tomato"
                int pods=0;  // ↳ Initialisiert pods mit 0
                for(int i=0;i<vertices.Length;i++){  // ↳ Wiederholt den Schritt, solange i<vertices.Length
                    int id=Mathf.RoundToInt(colours[i].A*255);  // ↳ Initialisiert id mit Mathf.RoundToInt(colours[i].A*255)
                    Vector2 root=new((float)halves[i*2],(float)halves[i*2+1]);  // ↳ Initialisiert root mit eine neue Instanz mit ((float)halves[i*2],(float)halves[i*2+1])
                    if(stage==2)points.TryAdd(id,root);  // ↳ Ruft points.TryAdd auf, falls stage==2
                    Must(id>0&&root.IsFinite()&&points[id]==root,"Abgelöster Trieb "+key);  // ↳ Prüft id>0&&root.IsFinite()&&points[id…
                    if(tags[i].X!=3||i==0||tags[i-1].X==3)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls tags[i].X!=3||i==0||tags[i-1].X==3
                    Must(vertices[i].DistanceTo(vertices[i-1])<.009f,"Hülsenansatz "+key);  // ↳ Prüft vertices[i].DistanceTo(vertices…
                    pods++;  // ↳ Erhöht pods um eins
                }  // ↳ Ende von Zählschleife
                if(stage==4&&key is "pea" or "bean")Must(pods>0,"Hülsen fehlen");  // ↳ Prüft „Hülsen fehlen“, falls stage==4&&key is "pea" or "bean"
            }finally{field.Free();}  // ↳ Ende von geschützter Abschnitt
        }  // ↳ Ende von Schleife über new[]{2,4}
        Must(points.Values.Distinct().Count()==points.Count,"Identische Wurzeln "+key);  // ↳ Prüft points.Values.Distinct().Count()…
    }  // ↳ Ende von PivotChecks

    void FoliageChecks(string key,int variant,Mesh mature)  // ↳ Definiert die Aktion FoliageChecks
    {  // ↳ Beginn von FoliageChecks
        static Vector3[] Leaves(Mesh mesh)  // ↳ Definiert die lokale Funktion Leaves
        {  // ↳ Beginn von Leaves
            using var arrays=mesh.SurfaceGetArrays(0);  // ↳ Initialisiert arrays mit mesh.SurfaceGetArrays(0)
            var vertices=arrays[(int)Mesh.ArrayType.Vertex].AsVector3Array();  // ↳ Initialisiert vertices mit arrays[(int)Mesh.ArrayType.Vertex]…
            var tags=arrays[(int)Mesh.ArrayType.TexUV2].AsVector2Array();  // ↳ Initialisiert tags mit arrays[(int)Mesh.ArrayType.TexUV2]…
            return vertices.Where((_,i)=>tags[i].X==1).ToArray();  // ↳ Liefert ein Array aus vertices.Where((_,i)=>tags[i].X==1)
        }  // ↳ Ende von Leaves
        var crown=Leaves(mature);  // ↳ Initialisiert crown mit Leaves(mature)
        foreach(var (stage,scale) in new[]{(2,.655f),(3,.875f)}){  // ↳ Setzt FoliageChecks fort
            var bed=Crops.Model(key,stage,false,false,variant,-2);  // ↳ Initialisiert bed mit Crops.Model(key,stage,false,false,variant…
            try{  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
                var shoots=Leaves(bed.GetNode<MeshInstance3D>("Kultur").Mesh);  // ↳ Initialisiert shoots mit Leaves(bed.GetNode<MeshInstance3D>…
                Must(shoots.Length>0&&shoots.Length==crown.Length,"Blattverlust "+key);  // ↳ Prüft shoots.Length>0&&shoots.Length=…
                // Compare positions relative to the first leaf, independent of soil height.
                for(int i=1;i<shoots.Length;i++)  // ↳ Wiederholt den Schritt, solange i<shoots.Length
                    Must((shoots[i]-shoots[0]).DistanceTo((crown[i]-crown[0])*scale)<.0001f,  // ↳ Prüft (shoots[i]-shoots[0]).DistanceTo…
                        "Blattsprung "+key+" Stufe "+stage);  // ↳ Übergibt "Blattsprung "+key+" Stufe "+stage
            }finally{bed.Free();}  // ↳ Ende von geschützter Abschnitt
        }  // ↳ Ende von FoliageChecks
    }  // ↳ Ende von FoliageChecks

    void BranchSockets(Node3D autumn,Node3D summer){  // ↳ Verfolgt Stiel und Zweig anhand der tatsächlich gespeicherten Zuordnung.
        var branch=new FruitTree{Fruit=4,BoughMemory=2|(1<<9)};  // ↳ Unterschiedliche Lastdauer am ersten und vierten Ansatz.
        OrchardTree.BendBranches(autumn,branch);  // ↳ Die Sommerkrone teilt die Geometrie, aber nicht die Belastung.
        var wood=autumn.GetNode<MeshInstance3D>("Äste");  // ↳ Die Astspitzen tragen alle sechs möglichen Ansätze.
        using var data=wood.Mesh.SurfaceGetArrays(0);  // ↳ Prüft die an den Grafiktreiber übergebenen Werte.
        var arms=data[(int)Mesh.ArrayType.TexUV2].AsVector2Array();  // ↳ Nummer und Hebel der tragenden Teilfläche.
        var points=data[(int)Mesh.ArrayType.Vertex].AsVector3Array();  // ↳ Unverformte Ausgangslage des Ansatzpunkts.
        Must(arms.Length==points.Length&&arms.Any(a=>a==Vector2.Zero),"Stamm ohne Fruchtlast");  // ↳ Der Stamm darf nicht zusammen mit der Frucht einsinken.
        var fruit=autumn.GetNode<MultiMeshInstance3D>("Äpfel").Multimesh;  // ↳ Diese vier Früchte hängen an den ersten vier Ästen.
        for(int i=0;i<FruitTree.Spurs;i++){  // ↳ Einschließlich der beiden unbelasteten Zweige prüfen.
            var origin=OrchardTree.Socket(2,i,wood.Scale).Origin;  // ↳ Die gezeigte Variante besitzt eigene Stielpunkte.
            var set=Enumerable.Range(0,points.Length).Where(p=>arms[p].X==i+1).ToArray();  // ↳ Nur die Flächen am jeweiligen Ansatz vergleichen.
            Must(set.Any(p=>arms[p].Y<.01f)&&set.Any(p=>arms[p].Y>.998f&&(points[p]*wood.Scale).DistanceTo(origin)<.02f),"Asthebel "+i);  // ↳ Geschlossener Ansatz und voller Ausschlag am Stiel.
            if(i<fruit.InstanceCount&&DisplayServer.GetName()!="headless")  // ↳ Die leere Grafikausgabe speichert keine Instanzfarben.
                Must(Mathf.RoundToInt(fruit.GetInstanceCustomData(i).A*8)==i+1,"Stiel am richtigen Zweig");  // ↳ Verhindert getrenntes Absinken von Frucht und Zweig.
        }  // ↳ Ende der sechs Ansätze.
        Must(branch.BoughBendMm(0)==79&&branch.BoughBendMm(3)==72&&branch.BoughBendMm(4)==0,"Nachbaräste unabhängig");  // ↳ Die beiden freien Zweige hängen nicht durch.
        if(DisplayServer.GetName()!="headless"){  // ↳ Nur auf einem aktiven Grafikgerät die Instanzwerte lesen.
            foreach(var part in autumn.GetChildren().OfType<GeometryInstance3D>()){  // ↳ Holz, Krone und Frucht verwenden dieselbe Restbiegung.
                Must(part.GetInstanceShaderParameter("lower_bend").AsVector3().IsEqualApprox(new(.014f,0,0))&&  // ↳ Erster Zweig über zwei Nächte.
                    part.GetInstanceShaderParameter("upper_bend").AsVector3().IsEqualApprox(new(.007f,0,0)),"Restbiegung am Modell");  // ↳ Vierter Zweig über eine Nacht.
            }  // ↳ Ende der Modellteile.
            Must(summer.GetNode<MeshInstance3D>("Äste").GetInstanceShaderParameter("lower_bend").AsVector3()==Vector3.Zero,"Zweiter Baum bleibt unbelastet");  // ↳ Keine Änderung der gemeinsamen Materialvorlage.
        }  // ↳ Ende der zusätzlichen Grafikprobe.
        GD.Print("OK ASTLAST 3D · Sechs feste Fruchtansätze, 79 und 72 mm an zwei tragenden Zweigen, freie Spitzen und Stamm ohne Last");  // ↳ Die zusätzliche Geräteprobe ist separat zu belegen.
    }  // ↳ Ende der Lastprobe.

    void SpecimenChecks()  // ↳ Definiert die Aktion SpecimenChecks
    {  // ↳ Beginn von SpecimenChecks
        var before=ValleyStore.Encode(V);  // ↳ Initialisiert before mit ValleyStore.Encode(V)
        var forms=new HashSet<(int,float)>();  // ↳ Initialisiert forms mit ein neues Objekt vom Typ HashSet<(int,float)>
        int stages=0;  // ↳ Initialisiert stages mit 0
        foreach(string key in CropsList){  // ↳ Verarbeitet jedes key aus CropsList
            for(int stage=0;stage<=4;stage++){  // ↳ Wiederholt den Schritt, solange stage<=4
                var bed=Crops.Model(key,stage,false,false,0,0);  // ↳ Initialisiert bed mit Crops.Model(key,stage,false,false,0,0)
                var plant=bed.GetNodeOrNull<MeshInstance3D>("Kultur");  // ↳ Initialisiert plant mit bed.GetNodeOrNull<MeshInstance3D>("Kultur"…
                if(stage==0){  // ↳ Führt den Zweig aus, wenn stage==0
                    Must(plant==null,"Keine vorzeitige Keimung");  // ↳ Prüft „Keine vorzeitige Keimung“
                    bed.Free();continue;  // ↳ Ruft bed.Free auf
                }  // ↳ Ende von Bedingung stage==0
                var mesh=(ArrayMesh)plant!.Mesh;  // ↳ Initialisiert mesh mit (ArrayMesh)plant!.Mesh
                using var arrays=mesh.SurfaceGetArrays(0);  // ↳ Initialisiert arrays mit mesh.SurfaceGetArrays(0)
                var positions=arrays[(int)Mesh.ArrayType.Vertex].AsVector3Array();  // ↳ Initialisiert positions mit arrays[(int)Mesh.ArrayType.Vertex]…
                var details=arrays[(int)Mesh.ArrayType.TexUV2].AsVector2Array();  // ↳ Initialisiert details mit arrays[(int)Mesh.ArrayType.TexUV2]…
                Must(positions.Length==details.Length&&details.Length>2&&positions.All(p=>p.IsFinite())  // ↳ Prüft positions.Length==details…
                    &&details.All(d=>d.IsFinite()&&d.Y>0),"Endliche Pflanzengeometrie "+key);  // ↳ Ergänzt die Argumente von Must
                Must(mesh.SurfaceGetArrayIndexLen(0)%3==0&&mesh.GetAabb().Size.Y>.026f,"Wuchsform "+key);  // ↳ Prüft mesh.SurfaceGetArrayIndexLen(0…
                if(stage==4&&key is "berry" or "tomato"){  // ↳ Führt den Zweig aus, wenn stage==4&&key is "berry" or "tomato"
                    var rel=arrays[(int)Mesh.ArrayType.TexUV].AsVector2Array();  // ↳ Initialisiert rel mit arrays[(int)Mesh.ArrayType.TexUV]…
                    var sockets=new HashSet<Vector3>();  // ↳ Initialisiert sockets mit ein neues Objekt vom Typ HashSet<Vector3>
                    int skin=0,sepals=0;  // ↳ Legt skin, sepals vom Typ int an
                    for(int j=0;j<positions.Length;j++){  // ↳ Wiederholt den Schritt, solange j<positions.Length
                        float part=MathF.Round(details[j].X);  // ↳ Initialisiert part mit den gerundeten Wert aus (details[j].X)
                        if(part is not (2 or 5)||Math.Abs(details[j].X-part)<.0001f)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls part is not (2 or 5)||Math.Abs(details[j…
                        var anchor=positions[j]-new Vector3(rel[j].X,details[j].X-part,rel[j].Y);  // ↳ Initialisiert anchor mit positions[j]-new Vector3(rel[j].X,details…
                        if(part==5)sepals++;else skin++;  // ↳ Erhöht sepals um eins, falls part==5
                        sockets.Add(anchor.Snapped(Vector3.One*.002f));  // ↳ Ergänzt anchor.Snapped(Vector3.One*.002f… in sockets
                    }  // ↳ Ende von Zählschleife
                    Must(sepals>32&&skin>96&&sockets.Count>=4&&sockets.Count<=128,"Kelch und Fruchtanschluss "+key+" "+sockets.Count);  // ↳ Prüft sepals>32&&skin>96&&sockets…
                }  // ↳ Ende von Bedingung stage==4&&key is "berry" or…
                if(stage==4)forms.Add((positions.Length,mesh.GetAabb().Size.Y));  // ↳ Ergänzt (positions.Length,mesh.GetAabb()… in forms, falls stage==4
                var copy=Crops.Model(key,stage,false,false,0,0);  // ↳ Initialisiert copy mit Crops.Model(key,stage,false,false,0,0)
                Must(copy.GetNode<MeshInstance3D>("Kultur").Mesh==mesh,"Geteiltes Kulturmodell");  // ↳ Prüft „Geteiltes Kulturmodell“
                copy.Free();bed.Free();stages++;  // ↳ Ruft copy.Free auf
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Schleife über CropsList
        Must(forms.Count==CropsList.Length,"Kulturen identisch");  // ↳ Prüft „Kulturen identisch“
        var valley=Example();  // ↳ Initialisiert valley mit Example()
        var t=valley.F.Tiles.First();  // ↳ Initialisiert t mit valley.F.Tiles.First()
        t.Crop="bean";t.Age=1;t.Exposure=t.Ripening=0;  // ↳ Setzt t.Crop auf "bean"
        t.Water=t.Soil.Deficit=false;t.Soil.Moisture=0;  // ↳ Setzt t.Water auf t.Soil.Deficit=false
        var a=Crops.Condition(valley,t,false);  // ↳ Initialisiert a mit Crops.Condition(valley,t,false)
        Must((a&LeafState.Dry)!=0,"Trockenstress");  // ↳ Prüft „Trockenstress“
        var site=valley.By(t.Id)!;  // ↳ Initialisiert site mit valley.By(t.Id)!
        var field=new PlantSignals();  // ↳ Initialisiert field mit ein neues Objekt vom Typ PlantSignals
        field.Start();field.Sample(valley,t,site);field.Finish();field.Animate(0);  // ↳ Ruft field.Start auf
        Must(field.Wilt(site)==255,"Keine sichtbare Welke");  // ↳ Prüft „Keine sichtbare Welke“
        t.Water=true;  // ↳ Setzt t.Water auf true
        field.Start();field.Sample(valley,t,site);field.Finish();field.Animate(.35f);  // ↳ Ruft field.Start auf
        Must(field.Wilt(site) is >0 and <255,"Blätter springen nach dem Gießen");  // ↳ Prüft „Blätter springen nach dem Gießen“
        for(int i=1;i<36;i++)field.Animate(.35f+i*.1f);  // ↳ Wiederholt den Schritt, solange i<36
        Must(field.Wilt(site)==0,"Haltung bleibt trotz Wasser unverändert");  // ↳ Prüft „Haltung bleibt trotz Wasser unverändert“
        var summer=OrchardTree.Model(2,3,0,1,false,null,10);  // ↳ Initialisiert summer mit OrchardTree.Model(2,3,0,1,false,null,10)
        var winter=OrchardTree.Model(2,3,0,3,false,null,10);  // ↳ Initialisiert winter mit OrchardTree.Model(2,3,0,3,false,null,10)
        var cut=OrchardTree.Model(2,3,0,1,false,null,10,0);  // ↳ Initialisiert cut mit OrchardTree.Model(2,3,0,1,false,null,10,0)
        var spring=OrchardTree.Model(2,2,0,0,false,null);  // ↳ Initialisiert spring mit OrchardTree.Model(2,2,0,0,false,null)
        var autumn=OrchardTree.Model(2,3,4,2,false,null,10);  // ↳ Initialisiert autumn mit OrchardTree.Model(2,3,4,2,false,null,10)
        MeshInstance3D Wood(Node3D tree)=>tree.GetNode<MeshInstance3D>("Äste");  // ↳ Definiert die lokale Funktion Wood
        Must(!winter.HasNode("Laub")&&summer.HasNode("Laub")&&spring.HasNode("Blüte"),"Jahreszeit am Baum");  // ↳ Prüft „Jahreszeit am Baum“
        Must(cut.HasNode("Schnittstellen")&&Wood(cut).Scale.Y<Wood(summer).Scale.Y,"Schnittkrone");  // ↳ Prüft „Schnittkrone“
        using var foliage=summer.GetNode<MeshInstance3D>("Laub").Mesh.SurfaceGetArrays(0);  // ↳ Initialisiert foliage mit summer.GetNode<MeshInstance3D>("Laub")…
        var blade=foliage[(int)Mesh.ArrayType.Color].AsColorArray();  // ↳ Initialisiert blade mit foliage[(int)Mesh.ArrayType.Color]…
        var normals=foliage[(int)Mesh.ArrayType.Normal].AsVector3Array();  // ↳ Initialisiert normals mit foliage[(int)Mesh.ArrayType.Normal]…
        int anchors=blade.Count(c=>c.A<.001f);  // ↳ Initialisiert anchors mit blade.Count(c=>c.A<.001f)
        Must(anchors>1500&&anchors==blade.Count(c=>c.A>.999f)&&  // ↳ Prüft „Apfelblätter mit verankertem Ansatz“
            normals.All(n=>n.IsFinite()&&n.LengthSquared()>.95f),"Apfelblätter mit verankertem Ansatz");  // ↳ Ruft normals.All auf
        GD.Print($"OK LAUBKRONE · {anchors} Blattansätze mit biegsamen Spitzen, Frühjahr bis Winter");  // ↳ Gibt $"OK LAUBKRONE · {anchors}… aus
        var apples=autumn.GetNode<MultiMeshInstance3D>("Äpfel").Multimesh;  // ↳ Initialisiert apples mit autumn.GetNode<MultiMeshInstance3D>…
        Must(apples.InstanceCount==4&&apples.UseCustomData,"Fruchtbehang");  // ↳ Prüft „Fruchtbehang“
        using var limbs=Wood(autumn).Mesh.SurfaceGetArrays(0);  // ↳ Initialisiert limbs mit Wood(autumn).Mesh.SurfaceGetArrays(0)
        var wood=limbs[(int)Mesh.ArrayType.Vertex].AsVector3Array();  // ↳ Initialisiert wood mit limbs[(int)Mesh.ArrayType.Vertex]…
        for(int i=0;i<apples.InstanceCount;i++){  // ↳ Wiederholt den Schritt, solange i<apples.InstanceCount
            var scale=Wood(autumn).Scale;  // ↳ Initialisiert scale mit Wood(autumn).Scale
            var anchor=OrchardTree.Socket(2,i,scale);  // ↳ Initialisiert anchor mit OrchardTree.Socket(2,i,scale)
            float distance=wood.Min(v=>(v*scale).DistanceTo(anchor.Origin));  // ↳ Initialisiert distance mit wood.Min(v=>(v*scale).DistanceTo(anchor…
            Must(distance<.026f,$"Apfel {i} hat {distance:F4} m Abstand zum Zweig");  // ↳ Prüft distance<.026f
            if(DisplayServer.GetName()!="headless")  // ↳ Prüft „Fruchtinstanz versetzt“, falls DisplayServer.GetName()!="headless"
                Must(apples.GetInstanceTransform(i).IsEqualApprox(anchor),"Fruchtinstanz versetzt");  // ↳ Prüft „Fruchtinstanz versetzt“
        }  // ↳ Ende von Zählschleife
        BranchSockets(autumn,summer);  // ↳ Erst mit fest zugeordneten Ansätzen die Biegung der Zweige prüfen.
        GD.Print("OK FRUCHTANSÄTZE · Erdbeere, Tomate, vier Apfelstiele an den Astspitzen");  // ↳ Gibt "OK FRUCHTANSÄTZE · Erdbeere,… aus
        Must(Wood(spring).Mesh==Wood(summer).Mesh&&Wood(spring).MaterialOverride!=Wood(summer).MaterialOverride,"Dickenwachstum");  // ↳ Prüft „Dickenwachstum“
        foreach(var tree in new[]{summer,winter,cut,spring,autumn})tree.Free();  // ↳ Verarbeitet jedes tree aus new[]{summer,winter,cut,spring,autumn}
        GD.Print("OK AUSTRIEB · Wassergabe, graduelle Aufrichtung, Rückschnitt, Dickenzuwachs, Laubfall, Blüte und Fruchtzahl");  // ↳ Gibt "OK AUSTRIEB · Wassergabe,… aus
        t.Soil.Deficit=true;valley.F.Options.Nutrients=true;  // ↳ Setzt t.Soil.Deficit auf true
        var ledger=valley.S.Water.Quality??=new WaterLedger();  // ↳ Initialisiert ledger mit valley.S.Water.Quality??=new WaterLedger()
        ledger.Root[t.Id]=WaterValues.CropLimit(t.Crop)!.Value*6.4m;  // ↳ Setzt ledger.Root[t.Id] auf WaterValues.CropLimit(t.Crop)!.Value*6.4m
        Must(Crops.Condition(valley,t,false)==LeafState.Hungry,"Grenzwert inklusive");  // ↳ Prüft „Grenzwert inklusive“
        ledger.Root[t.Id]+=.0001m;  // ↳ Ergänzt ledger.Root[t.Id] um .0001m
        Must(Crops.Condition(valley,t,false)==(LeafState.Hungry|LeafState.Saline),"Salzrand oberhalb Grenzwert");  // ↳ Prüft „Salzrand oberhalb Grenzwert“
        t.Age=Tal.Valley.Content.Goods[t.Crop].Days;t.Ripening=2;  // ↳ Setzt t.Age auf Tal.Valley.Content.Goods[t.Crop].Days
        Must(Crops.Condition(valley,t,true)==(LeafState.Seed|LeafState.Glass|LeafState.Hungry),"Reife unter Glas");  // ↳ Prüft „Reife unter Glas“
        Must(ValleyStore.Encode(V).SequenceEqual(before),"Darstellung änderte den Hof");  // ↳ Prüft „Darstellung änderte den Hof“
        GD.Print($"OK BLATTPROBE · {forms.Count} Kulturen · {stages} Wuchsformen · Modellteilung, Saat, Trockenheit, Nährstoffe, Glas und EC-Grenze");  // ↳ Gibt $"OK BLATTPROBE · {forms.Count}… aus
    }  // ↳ Ende von SpecimenChecks
}  // ↳ Ende von Main

public static partial class Crops  // ↳ Definiert die Klasse Crops
{  // ↳ Beginn von Crops
    internal static void CoverageChecks()  // ↳ Definiert die Aktion CoverageChecks
    {  // ↳ Beginn von CoverageChecks
        foreach(string key in Main.CropsList){  // ↳ Verarbeitet jedes key aus Main.CropsList
            int near=0,far=0,plants=0;  // ↳ Legt near, far, plants vom Typ int an
            var spacing=Bloom.Planting.For(Valley.Content.Goods[key]);  // ↳ Initialisiert spacing mit Bloom.Planting.For(Valley.Content.Goods…
            for(int v=0;v<4;v++){  // ↳ Wiederholt den Schritt, solange v<4
                var shape=new Geometry(v);  // ↳ Initialisiert shape mit ein neues Objekt vom Typ Geometry
                using var mesh=shape.Grow(key,4,spacing.Across,spacing.Rows);  // ↳ Initialisiert mesh mit shape.Grow(key,4,spacing.Across,spacing…
                var sample=shape.Coverage();  // ↳ Initialisiert sample mit shape.Coverage()
                plants+=sample.plants;  // ↳ Ergänzt plants um sample.plants
                near+=sample.close;far+=sample.far;  // ↳ Ergänzt near um sample.close
            }  // ↳ Ende von Zählschleife
            // Minimum coverage over four mature beds. The previous meshes
            // reached 35446/35204, 21999/20532 and 22080/20661 samples.
            var (minNear,minFar)=key switch{  // ↳ Setzt var (minNear,minFar) auf den passenden Fall für key
                "lettuce"=>(37500,37000),"tomato"=>(22600,21200),"pumpkin"=>(24600,23200),_=>(1,1)  // ↳ Für "lettuce" gilt (37500,37000)
            };  // ↳ Ende von Schleife über Main.CropsList
            if(plants!=4*spacing.Plants||near<minNear||far<minFar||far<near*.5)  // ↳ Bricht mit new InvalidOperationException… ab, falls plants!=4*spacing.Plants||near<minNear||…
                throw new InvalidOperationException($"Beetdeckung {key} {plants}/{near}/{far}");  // ↳ Bricht mit new InvalidOperationException… ab
            GD.Print($"OK BEETDECKUNG · {key} · {plants} Wurzeln · nah {near}/40000 · fern {far}/40000");  // ↳ Gibt $"OK BEETDECKUNG · {key} ·… aus
        }  // ↳ Ende von Schleife über Main.CropsList
    }  // ↳ Ende von CoverageChecks

    internal static void CheckOrgans()  // ↳ Definiert die Aktion CheckOrgans
    {  // ↳ Beginn von CheckOrgans
        var forms=Botany.Library;  // ↳ Initialisiert forms mit Botany.Library
        for(int i=0;i<forms.Length;i++){  // ↳ Wiederholt den Schritt, solange i<forms.Length
            var form=forms[i];  // ↳ Initialisiert form mit forms[i]
            var socket=i<4?Vector3.Zero:i<8?Vector3.Down:form.Points[form.Columns/2].Position;  // ↳ Initialisiert socket mit je nach i<4 entweder Vector3.Zero oder i<8?Vector3…
            if(form.Far.Length>=form.Near.Length||!form.Near.Any(v=>form.Points[v].Position.DistanceTo(socket)<.00001f)  // ↳ Bricht mit new InvalidOperationException… ab, falls form.Far.Length>=form.Near.Length||!form…
                ||!form.Far.Any(v=>form.Points[v].Position.DistanceTo(socket)<.00001f))  // ↳ Ergänzt die Bedingung form.Far.Length>=form.Near.Length||!form…
                throw new InvalidOperationException("Blender-Anschluss "+i);  // ↳ Bricht mit new InvalidOperationException… ab
            if(i>=8&&form.Points.Any(v=>MathF.Abs(v.U)>1||v.T<0||v.T>1))  // ↳ Bricht mit new InvalidOperationException… ab, falls i>=8&&form.Points.Any(v=>MathF.Abs(v.U…
                throw new InvalidOperationException("Blattkoordinaten "+i);  // ↳ Bricht mit new InvalidOperationException… ab
        }  // ↳ Ende von Zählschleife
        GD.Print($"OK BOTANIK · {forms.Length} Blender-Formen · zwei Indexstufen mit Fruchtansatz, Auflage und Mittelrippe");  // ↳ Gibt $"OK BOTANIK · {forms.Length}… aus
    }  // ↳ Ende von CheckOrgans
    internal static int CheckSockets(string crop,int variant,int stage,bool trained=false)=>  // ↳ CheckSockets liefert new Geometry(variant).CheckSockets(crop…
        new Geometry(variant).CheckSockets(crop,stage,trained);  // ↳ Ruft CheckSockets auf

    sealed partial class Geometry  // ↳ Definiert die Klasse Geometry
    {  // ↳ Beginn von Geometry
        // Orthogonal leaf silhouette in four 2 × 2 m plots. Overlapping
        // leaves cover a two-centimetre sample just once in either LOD.
        public (int plants,int close,int far) Coverage(){  // ↳ Definiert Coverage mit Rückgabetyp (int plants,int close,int far)
            // Chive tubes and lavender blades share the stem channel.
            int tissue=habit switch{"carrot"=>7,"onion" or "garlic" or "chive" or "leek" or "lavender"=>0,_=>1};  // ↳ Auch die Blätter des Lauchs aus der Schnittlauchform liegen im Stielkanal.
            int Covered(List<int> indices){  // ↳ Definiert die lokale Funktion Covered
                var mask=new bool[10000];  // ↳ Initialisiert mask mit new bool[10000]
                Vector2 Point(int index)=>new(positions[index].X*50+49.5f,positions[index].Z*50+49.5f);  // ↳ Definiert die lokale Funktion Point
                for(int i=0;i<indices.Count;i+=3){  // ↳ Wiederholt den Schritt, solange i<indices.Count
                    if(surfaceType[indices[i]].X!=tissue)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls surfaceType[indices[i]].X!=tissue
                    var a=Point(indices[i]);var b=Point(indices[i+1]);var c=Point(indices[i+2]);  // ↳ Initialisiert a mit Point(indices[i])
                    var low=a.Min(b).Min(c).Ceil().Max(Vector2.Zero);  // ↳ Initialisiert low mit a.Min(b).Min(c).Ceil().Max(Vector2.Zero)
                    var high=a.Max(b).Max(c).Floor().Min(Vector2.One*99);  // ↳ Initialisiert high mit a.Max(b).Max(c).Floor().Min(Vector2.One*99…
                    for(int z=(int)low.Y;z<=high.Y;z++)for(int x=(int)low.X;x<=high.X;x++){  // ↳ Wiederholt den Schritt, solange z<=high.Y
                        if(!mask[z*100+x]&&Geometry2D.PointIsInsideTriangle(new(x,z),a,b,c))mask[z*100+x]=true;  // ↳ Setzt mask[z*100+x] auf true, falls !mask[z*100+x]&&Geometry2D…
                    }  // ↳ Ende von Zählschleife
                }  // ↳ Ende von Zählschleife
                return mask.Count(on=>on);  // ↳ Liefert mask.Count(on=>on)
            }  // ↳ Ende von Covered
            return(roots.Count,Covered(near),Covered(distant));  // ↳ Liefert (roots.Count,Covered(near),Covered(distant…
        }  // ↳ Ende von Coverage

        public int CheckSockets(string crop,int stage,bool trained){  // ↳ Definiert CheckSockets mit Rückgabetyp int
            using var mesh=Grow(crop,stage,2,2,trained);  // ↳ Initialisiert mesh mit Grow(crop,stage,2,2,trained)
            // Recover each attachment independently from the uploaded offsets.
            // Skin and sepals must both reach a retained stalk end in either LOD.
            HashSet<Vector3> Count(List<int> indices){  // ↳ Definiert die lokale Funktion Count
                var stems=new HashSet<Vector3>();  // ↳ Initialisiert stems mit ein neues Objekt vom Typ HashSet<Vector3>
                var skins=new HashSet<Vector3>();  // ↳ Initialisiert skins mit ein neues Objekt vom Typ HashSet<Vector3>
                var caps=new HashSet<Vector3>();  // ↳ Initialisiert caps mit ein neues Objekt vom Typ HashSet<Vector3>
                foreach(int i in indices){  // ↳ Verarbeitet jedes i aus indices
                    float kind=MathF.Round(surfaceType[i].X);  // ↳ Initialisiert kind mit den gerundeten Wert aus (surfaceType[i].X)
                    if(kind==0){stems.Add(positions[i]);continue;}  // ↳ Führt den Zweig aus, wenn kind==0
                    if(kind is not (2 or 5))continue;  // ↳ Wechselt zum nächsten Durchlauf, falls kind is not (2 or 5)
                    var uv=bladeCoordinates[i];  // ↳ Initialisiert uv mit bladeCoordinates[i]
                    var d=new Vector3(uv.X,surfaceType[i].X-kind,uv.Y);  // ↳ Initialisiert d mit ein neues Objekt vom Typ Vector3
                    var centre=(positions[i]-d).Snapped(Vector3.One*.001f);  // ↳ Initialisiert centre mit (positions[i]-d).Snapped(Vector3.One*.001f…
                    if(d.LengthSquared()<.012f*.012f)(kind==2?skins:caps).Add(centre);  // ↳ Ergänzt centre in (kind==2?skins:caps), falls d.LengthSquared()<.012f*.012f
                }  // ↳ Ende von Schleife über indices
                foreach(var centre in skins){  // ↳ Verarbeitet jedes centre aus skins
                    if(!caps.Any(p=>p.DistanceSquaredTo(centre)<.003f*.003f)||  // ↳ Bricht mit new InvalidOperationException… ab, falls !caps.Any(p=>p.DistanceSquaredTo(centre…
                        !stems.Any(p=>p.DistanceSquaredTo(centre)<.007f*.007f))  // ↳ Ergänzt die Bedingung !caps.Any(p=>p.DistanceSquaredTo(centre)<…
                        throw new InvalidOperationException($"Fruchtstiel {crop}/{variant}/{stage} {centre}");  // ↳ Bricht mit new InvalidOperationException… ab
                }  // ↳ Ende von Schleife über skins
                return skins;  // ↳ Liefert skins
            }  // ↳ Ende von Count
            var close=Count(near);  // ↳ Initialisiert close mit Count(near)
            var far=Count(distant);  // ↳ Initialisiert far mit Count(distant)
            if(close.Count<4||close.Any(c=>!far.Any(p=>p.DistanceSquaredTo(c)<.003f*.003f)))  // ↳ Bricht mit new InvalidOperationException… ab, falls close.Count<4||close.Any(c=>!far.Any(p…
                throw new InvalidOperationException($"Fruchtwechsel {crop}/{variant}/{stage} {close.Count}/{far.Count}");  // ↳ Bricht mit new InvalidOperationException… ab
            return far.Count;  // ↳ Liefert far.Count
        }  // ↳ Ende von CheckSockets
    }  // ↳ Ende von Geometry
}  // ↳ Ende von Crops

public partial class WorldView  // ↳ Ergänzt die Weltansicht um einen Lesezugriff für die Probe an der Hüttentür
{  // ↳ Beginn von WorldView
    internal Aabb? PropBounds(int id,Haven.Prop prop){  // ↳ Hüllquader aller Teile eines Gegenstands im aktiven Modell oder null
        if(!view.TryGetValue(id,out var entry))return null;  // ↳ Orte ohne Modell haben keine Gegenstände
        var parts=Haven.Model(prop).Parts.Select(part=>part.Mesh).ToHashSet();  // ↳ Erkennt die Teile an den geteilten Netzen statt an Knotennamen
        var placed=entry.model.GetChildren().OfType<MeshInstance3D>().Where(child=>parts.Contains(child.Mesh)).ToArray();  // ↳ Nur direkte Kinder des aktiven Modells zählen
        if(placed.Length!=parts.Count)return null;  // ↳ Fehlende oder doppelt aufgestellte Teile gelten als Fehler
        var box=placed[0].Transform*placed[0].Mesh.GetAabb();  // ↳ Beginnt mit dem ersten Teil in Hauskoordinaten
        foreach(var child in placed.Skip(1))box=box.Merge(child.Transform*child.Mesh.GetAabb());  // ↳ Nimmt Henkel und weitere Teile hinzu
        return box;  // ↳ Liefert den gemeinsamen Hüllquader
    }  // ↳ Ende von PropBounds
}  // ↳ Ende von WorldView
