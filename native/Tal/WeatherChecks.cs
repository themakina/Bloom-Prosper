using Godot;  // ↳ Importiert Godot
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Main  // ↳ Definiert die Klasse Main
{  // ↳ Beginn von Main
    void ForageChecks()  // ↳ Definiert die Aktion ForageChecks
    {  // ↳ Beginn von ForageChecks
        var birds=new BirdView();  // ↳ Initialisiert birds mit ein neues Objekt vom Typ BirdView
        try{  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
            var flock=new Flock{Id=1,Feed=3,Water=3};  // ↳ Initialisiert flock mit ein neues Objekt vom Typ Flock
            for(int i=1;i<=6;i++)flock.Birds.Add(new(){Id=i,Male=i==6,Age=11,Growth=Bird.Mature});  // ↳ Wiederholt den Schritt, solange i<=6
            int grain=0,sips=0,contacts=0;  // ↳ Legt grain, sips, contacts vom Typ int an
            for(int i=0;i<3600;i++){  // ↳ Wiederholt den Schritt, solange i<3600
                birds.Display(flock,.025f,false,i>2400);  // ↳ Ruft birds.Display auf
                var state=birds.ActivityCheck();  // ↳ Initialisiert state mit birds.ActivityCheck()
                Must(state.Sound&&state.Water<=1&&state.Food<=1,"Gefieder und Platz am Trog");  // ↳ Prüft „Gefieder und Platz am Trog“
                grain+=state.Food;sips+=state.Water;contacts+=birds.Contacts();  // ↳ Ergänzt grain um state.Food
            }  // ↳ Ende von Zählschleife
            Must(grain>0&&sips>0&&contacts>0&&flock.Feed==3&&flock.Water==3,"Fressen und Trinken ohne Doppelbuchung");  // ↳ Prüft „Fressen und Trinken ohne Doppelbuchung“
            for(int i=0;i<480;i++)birds.Display(flock,.025f,true);  // ↳ Wiederholt den Schritt, solange i<480
            Must(birds.ActivityCheck().Asleep==6,"Nachtruhe");  // ↳ Prüft „Nachtruhe“
            flock.Feed=flock.Water=0;  // ↳ Setzt flock.Feed auf flock.Water=0
            for(int i=0;i<1120;i++){  // ↳ Wiederholt den Schritt, solange i<1120
                birds.Display(flock,.025f);  // ↳ Ruft birds.Display auf
                var awake=birds.ActivityCheck();  // ↳ Initialisiert awake mit birds.ActivityCheck()
                Must(awake.Sound&&awake.Food+awake.Water==0,"Leerer Trog");  // ↳ Prüft „Leerer Trog“
            }  // ↳ Ende von Zählschleife
            Must(birds.ActivityCheck().Asleep==0,"Tagesanbruch");  // ↳ Prüft „Tagesanbruch“
            GD.Print($"OK AUSLAUF · sechs Tiere, {contacts} Kontaktphasen am Trog, belegte und leere Tröge, Regen, Ruhe und Aufwachen ohne Bestandsänderung");  // ↳ Gibt $"OK AUSLAUF · sechs Tiere,… aus
        }finally{birds.Free();}  // ↳ Ende von geschützter Abschnitt
    }  // ↳ Ende von ForageChecks
    void SceneryChecks(Valley trial)  // ↳ Definiert die Aktion SceneryChecks
    {  // ↳ Beginn von SceneryChecks
        var one=new Landscape();var two=new Landscape();var other=new Landscape();  // ↳ Initialisiert one mit ein neues Objekt vom Typ Landscape
        try{  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
            var original=ValleyStore.Encode(trial);  // ↳ Initialisiert original mit ValleyStore.Encode(trial)
            one.Build(263);two.Build(263);other.Build(264);  // ↳ Ruft one.Build mit 263 auf
            Must(one.Horizon!=null&&one.Horizon==two.Horizon&&two.Horizon!=other.Horizon,  // ↳ Prüft „Umgebungsdaten mit anderem Seed geteilt“
                "Umgebungsdaten mit anderem Seed geteilt");  // ↳ Übergibt "Umgebungsdaten mit anderem Seed geteilt"
            Must(one.Field!=two.Field&&two.Field!=other.Field,"Bodenmaske über Weltwechsel geteilt");  // ↳ Prüft „Bodenmaske über Weltwechsel geteilt“
            one.Sync(trial);two.Sync(trial);  // ↳ Ruft one.Sync mit trial auf
            one.Density(0);two.Density(3);  // ↳ Ruft one.Density mit 0 auf
            Must(one.DrawnGrass>0&&one.DrawnGrass<two.DrawnGrass,"Instanzdaten geteilt");  // ↳ Prüft „Instanzdaten geteilt“
            for(int level=0;level<4;level++){  // ↳ Wiederholt den Schritt, solange level<4
                one.Density(level);  // ↳ Ruft one.Density mit level auf
                Must(one.ContinuousSod()&&two.ContinuousSod(),"Lücken in der Grasnarbe bei Stufe "+level);  // ↳ Prüft one.ContinuousSod()&&two…
            }  // ↳ Ende von Zählschleife
            GD.Print("OK GRASNARBE · alle freien Wiesenmeter in vier Dichten, Beete, Gebäude und Wege ausgespart");  // ↳ Gibt "OK GRASNARBE · alle freien… aus
            one.Density(0);  // ↳ Ruft one.Density mit 0 auf
            one.CullMeadow(new(0,3,0));  // ↳ Ruft one.CullMeadow mit new(0,3,0) auf
            int active=one.SectorCount;  // ↳ Initialisiert active mit one.SectorCount
            one.CullMeadow(new(0,79,0));  // ↳ Ruft one.CullMeadow mit new(0,79,0) auf
            Must(active>0&&one.SectorCount==0,"Entfernte Wiesen noch aktiv");  // ↳ Prüft „Entfernte Wiesen noch aktiv“
            one.CullMeadow(new(0,3,0));  // ↳ Ruft one.CullMeadow mit new(0,3,0) auf
            Must(one.SectorCount==active&&ValleyStore.Encode(trial).SequenceEqual(original),"Rückkehr aus der Vogelperspektive");  // ↳ Prüft „Rückkehr aus der Vogelperspektive“
            GD.Print($"OK TALRAND · Welt 263 zweimal, 264 getrennt, Wiesenabschnitte {active} → 0 → {one.SectorCount}");  // ↳ Gibt $"OK TALRAND · Welt 263 zweimal,… aus
        }finally{one.Free();two.Free();other.Free();}  // ↳ Ende von geschützter Abschnitt
    }  // ↳ Ende von SceneryChecks

    // Haltung der Haussperlinge (BP-103.05): Im Sitzen aufgerichtet wie im Zielbild, ohne den First zu
    // durchdringen, im Flug waagerecht. Rechnet die Neigung aus dem Shader an jedem Punkt des Modells nach.
    void SparrowPostureChecks()  // ↳ Braucht keinen Testhof und läuft deshalb in jedem Clientlauf.
    {  // ↳ Beginn der Haltungsprobe.
        string plumage=RidgeBirds.Plumage;  // ↳ Shader des Gefieders.
        int lean=plumage.IndexOf("mat2 upright=spin(.436*(1.-fly));"),turn=plumage.IndexOf("VERTEX.yz=vec2(.05,.01)+upright*(VERTEX.yz-vec2(.05,.01));");  // ↳ Neigung und Drehpunkt wie unten nachgerechnet.
        Must(lean>0&&turn>lean&&plumage.Contains("if(UV.x<1.5||UV.x>2.5){")&&turn<plumage.IndexOf("COLOR.rgb=mix("),"Sperling sitzt aufrecht");  // ↳ Ohne Beine, vor der Färbung.
        static Vector3 Sit(Vector3 p,float bone,float fly){  // ↳ Dieselbe Drehung wie im Shader, um die Körpermitte über den Füßen.
            if(bone is >1.5f and <2.5f)return p;  // ↳ Die Beine bleiben stehen.
            float a=.436f*(1-fly),y=p.Y-.05f,z=p.Z-.01f;  // ↳ Neigung und Lage zum Drehpunkt.
            return new(p.X,.05f+y*Mathf.Cos(a)-z*Mathf.Sin(a),.01f+y*Mathf.Sin(a)+z*Mathf.Cos(a));  // ↳ Kopf nach oben, Schwanz nach unten.
        }  // ↳ Ende der Nachrechnung.
        using var data=RidgeBirds.Sparrow.SurfaceGetArrays(0);  // ↳ Punkte des Modells, wie sie auf dem Dach stehen.
        var points=data[(int)Mesh.ArrayType.Vertex].AsVector3Array();  // ↳ Lage jedes Punkts.
        var bones=data[(int)Mesh.ArrayType.TexUV].AsVector2Array();  // ↳ Körperteil steht in UV.x: 0 Rumpf, 1 Kopf, 2 Beine, 3 Schwanz, 4 Flügel.
        float low=float.MaxValue,top=0,before=0,ahead=0;int head=0;  // ↳ Tiefster Punkt, Scheitel vorher und nachher, Lage des Kopfs.
        for(int i=0;i<points.Length;i++){  // ↳ Jeder Punkt des Modells.
            var seated=Sit(points[i],bones[i].X,0);  // ↳ Im Sitzen.
            Must(Sit(points[i],bones[i].X,1).DistanceTo(points[i])<1e-5f,"Sperling im Flug waagerecht");  // ↳ Beim Fliegen bleibt das Modell wie bisher.
            if(bones[i].X is not (>1.5f and <2.5f))low=Math.Min(low,seated.Y);  // ↳ Rumpf, Kopf, Schwanz und Flügel über dem First.
            if(bones[i].X is >.5f and <1.5f){top=Math.Max(top,seated.Y);before=Math.Max(before,points[i].Y);ahead+=seated.Z;head++;}  // ↳ Scheitel und Lage des Kopfs.
        }  // ↳ Ende der Punkte.
        ahead/=Math.Max(head,1);  // ↳ Mittlere Lage des Kopfs, negativ vor den Füßen.
        Must(points.Length>500&&low>.002f,"Sperling durchdringt den First");  // ↳ Der Schwanz bleibt über der Firstkappe.
        Must(top>before+.01f&&ahead<0,"Kopf aufgerichtet vor den Füßen");  // ↳ Aufrecht, aber nicht nach hinten gelehnt.
        var de=System.Globalization.CultureInfo.GetCultureInfo("de-DE");  // ↳ Deutsche Zahlen im Protokoll.
        GD.Print(string.Create(de,$"OK SPERLINGSHALTUNG · im Sitzen um 25° aufgerichtet, Scheitel {before*100:F1} → {top*100:F1} cm über den Füßen, Kopf {-ahead*100:F1} cm vor den Füßen, tiefster Punkt {low*100:F1} cm über dem First, im Flug waagerecht"));  // ↳ Nennt die nachgerechneten Maße.
    }  // ↳ Ende der Haltungsprobe.

    IEnumerable<int> WeatherChecks()  // ↳ Definiert WeatherChecks mit Rückgabetyp IEnumerable<int>
    {  // ↳ Beginn von WeatherChecks
        if(!Testing)throw new InvalidOperationException("Nur im isolierten Testhof.");  // ↳ Lehnt die Eingabe mit InvalidOperationException ab, falls !Testing
        var climate=V.ClimateAt(V.Home) with {  // ↳ Initialisiert climate mit eine Kopie von V.ClimateAt(V.Home) mit angepassten Werten
            Temperature=16, DayLength=15, Humidity=62, Evaporation=14, Breeze=2  // ↳ Setzt Temperature auf 16
        };  // ↳ Ende von Anfangswerte
        var humid=BloomAtmosphere.Evaluate(climate,6,.12f,.75f,0,0,0);  // ↳ Initialisiert humid mit BloomAtmosphere.Evaluate(climate,6,.12f,…
        var dry=BloomAtmosphere.Evaluate(climate,6,.12f,0,0,0,0);  // ↳ Initialisiert dry mit BloomAtmosphere.Evaluate(climate,6,.12f,0…
        var late=BloomAtmosphere.Evaluate(climate,16,.47f,.75f,0,0,0);  // ↳ Initialisiert late mit BloomAtmosphere.Evaluate(climate,16,.47f,…
        var frost=BloomAtmosphere.Evaluate(climate with {Temperature=0},6,.12f,.75f,0,0,0);  // ↳ Initialisiert frost mit BloomAtmosphere.Evaluate(climate with…
        var shower=BloomAtmosphere.Evaluate(climate,16,.47f,0,.9f,0,1);  // ↳ Initialisiert shower mit BloomAtmosphere.Evaluate(climate,16,.47f,0…
        Must(humid.X>.56f&&dry.X<.01f&&humid.W>dry.W&&late.X<.03f,"Tau, Luftfeuchte und Sonne");  // ↳ Prüft „Tau, Luftfeuchte und Sonne“
        Must(humid.Y>late.Y+.3f&&shower.Y>=.9f&&frost.Z>.6f&&frost.X==0,"Nässe, Verdunstung und Reif");  // ↳ Prüft „Nässe, Verdunstung und Reif“
        GD.Print("OK BLOOM ATMOSPHERE · Trockener und feuchter Morgen, Schauer, Abtrocknen und Reif");  // ↳ Gibt "OK BLOOM ATMOSPHERE · Trockener… aus

        var winter=Valley.Create(263);  // ↳ Initialisiert winter mit Valley.Create(263)
        winter.F.Weather="snow";winter.F.Minutes=420;  // ↳ Setzt winter.F.Weather auf "snow"
        float dawn=winter.SnowCover;  // ↳ Initialisiert dawn mit winter.SnowCover
        winter.F.Minutes=910;  // ↳ Setzt winter.F.Minutes auf 910
        float afternoon=winter.SnowCover;  // ↳ Initialisiert afternoon mit winter.SnowCover
        Must(afternoon>dawn&&dawn>0&&winter.Finish().Ok,"Schnee im Tagesverlauf");  // ↳ Prüft „Schnee im Tagesverlauf“
        winter.F.Weather="sun";winter.F.Minutes=0;  // ↳ Setzt winter.F.Weather auf "sun"
        var carry=ValleyStore.Decode(ValleyStore.Encode(winter));  // ↳ Initialisiert carry mit ValleyStore.Decode(ValleyStore.Encode…
        Must(carry.SnowCover>=afternoon&&carry.SnowCover==winter.SnowCover,"Schneedecke nach Laden");  // ↳ Prüft „Schneedecke nach Laden“
        carry.F.Minutes=1040;  // ↳ Setzt carry.F.Minutes auf 1040
        Must(carry.SnowCover<winter.SnowCover&&carry.S.Water.Total==0&&carry.S.Water.Reserve==0,"Tauwetter");  // ↳ Prüft „Tauwetter“
        GD.Print("OK TAUWETTER · Schneedecke wächst, überdauert den Tageswechsel und taut ohne Tankgutschrift");  // ↳ Gibt "OK TAUWETTER · Schneedecke… aus
        LoadWorld(Valley.Create(263));Open("");yield return 0;  // ↳ Ruft LoadWorld mit Valley.Create(263) auf
        Must(V.Order("hoe",new(0,0)).Ok,"Pflegetest Beet");Drain();  // ↳ Prüft „Pflegetest Beet“
        if(V.F.Seeds["tomato"]==0)Must(V.Buy("tomato").Ok,"Saat fehlt");  // ↳ Prüft „Saat fehlt“, falls V.F.Seeds["tomato"]==0
        Must(V.Order("sow",new(0,0),"tomato").Ok,"Pflegetest Aussaat");Drain();  // ↳ Prüft „Pflegetest Aussaat“
        V.SetNature(HabitatSettings.Relaxed with{Damage=3});  // ↳ Ruft V.SetNature auf
        var t=V.F.Tiles.Single();  // ↳ Initialisiert t mit den eindeutigen Treffer aus V.F.Tiles
        for(int day=0;day<4;day++){  // ↳ Wiederholt den Schritt, solange day<4
            t.Soil.Moisture=0;V.F.Weather="sun";Must(V.Finish().Ok,"Pflegetest Dürre");  // ↳ Setzt t.Soil.Moisture auf 0
        }  // ↳ Ende von Zählschleife
        yield return 0;  // ↳ Gibt 0 als nächsten Wert aus
        Must(V.Counsel().First() is {Topic:"nature",Urgency:0},"Akute Dürre");  // ↳ Prüft „Akute Dürre“
        Ui.Explain("nature",5);yield return 0;  // ↳ Ruft Ui.Explain auf
        Hit("Rat ausführen");yield return 0;  // ↳ Löst „Rat ausführen“ im Test aus
        Must(Panel=="nature"&&Ui.MeasuredSite==t.Id,"Betroffenes Beet");  // ↳ Prüft „Betroffenes Beet“
        Hit("Naturarbeit nurse");yield return 0;Drain();  // ↳ Löst „Naturarbeit nurse“ im Test aus
        Must(Panel==""&&V.History(t)!.Stress<100&&V.History(t)!.Scar>0,"Pflegeauftrag und Narben");  // ↳ Prüft „Pflegeauftrag und Narben“
        GD.Print("OK PFLANZENRAT · Trockenstress, Ort im Verlauf, Pflegeauftrag und bleibende Gewebeschäden");  // ↳ Gibt "OK PFLANZENRAT · Trockenstress,… aus
        var wild=Valley.Create(263);  // ↳ Initialisiert wild mit Valley.Create(263)
        SceneryChecks(wild);  // ↳ Ruft SceneryChecks mit wild auf
        ForageChecks();  // ↳ Ruft ForageChecks auf
        wild.SetNature(HabitatSettings.Active);  // ↳ Ruft wild.SetNature mit HabitatSettings.Active auf
        for(int i=0;i<12*wild.F.Options.Length;i++)Must(wild.Finish().Ok,"Brachfläche");  // ↳ Wiederholt den Schritt, solange i<12*wild.F.Options.Length
        wild.F.Weather="sun";wild.F.Minutes=720;  // ↳ Setzt wild.F.Weather auf "sun"
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(wild)));Open("");  // ↳ Ruft LoadWorld auf
        yield return 0;  // ↳ Gibt 0 als nächsten Wert aus
        int expected=V.Diary.Nature!.Land!.Wood.Count(x=>x>=10);  // ↳ Initialisiert expected mit V.Diary.Nature!.Land!.Wood.Count(x=>x>=10)
        Must(World.BrushCount>0&&World.BrushCount<=expected,"Gehölzaufwuchs");  // ↳ Prüft „Gehölzaufwuchs“
        var measures=new int[4];  // ↳ Initialisiert measures mit new int[4]
        var preferences=new VisualSettings();  // ↳ Initialisiert preferences mit ein neues Objekt vom Typ VisualSettings
        var before=ValleyStore.Encode(V);  // ↳ Initialisiert before mit ValleyStore.Encode(V)
        for(int i=0;i<4;i++){  // ↳ Wiederholt den Schritt, solange i<4
            preferences.Select((int)VisualSettings.Key.Particles,i);  // ↳ Ruft preferences.Select auf
            World.ApplyVisuals(preferences);World.Display(V,.1f,false);  // ↳ Ruft World.ApplyVisuals mit preferences auf
            measures[i]=World.AirDetails;  // ↳ Setzt measures[i] auf World.AirDetails
            Must(i==0?World.Perched==0:World.Perched>0,"Sperlinge am Dachfirst");  // ↳ Prüft „Sperlinge am Dachfirst“
            Must(i==0?measures[i]==0:measures[i]>measures[i-1],"Dichte der Umgebungsdetails");  // ↳ Prüft „Dichte der Umgebungsdetails“
        }  // ↳ Ende von Zählschleife
        Must(before.SequenceEqual(ValleyStore.Encode(V)),"Partikeldichte veränderte Verlauf");  // ↳ Prüft „Partikeldichte veränderte Verlauf“
        V.F.Weather="rain";  // ↳ Setzt V.F.Weather auf "rain"
        World.Display(V,.4f,false);  // ↳ Ruft World.Display auf
        var worker=World.Actor(V.Player);  // ↳ Initialisiert worker mit World.Actor(V.Player)
        Must(worker.WetJacket&&World.AirDetails==0&&World.Perched==0,"Wetterschutz und Insektenflug");  // ↳ Prüft „Wetterschutz und Insektenflug“
        V.F.Weather="sun";  // ↳ Setzt V.F.Weather auf "sun"
        World.ApplyVisuals(Graphics);World.Display(V,.2f,false);  // ↳ Ruft World.ApplyVisuals mit Graphics auf
        Must(!worker.WetJacket,"Regenjacke bei Sonne");  // ↳ Prüft „Regenjacke bei Sonne“
        foreach(bool inn in new[]{true,false})foreach(int side in new[]{1,-1}){  // ↳ Verarbeitet jedes inn aus new[]{true,false}
            for(int i=0;i<600;i++){  // ↳ Wiederholt den Schritt, solange i<600
                var pose=RidgeBirds.Pose(inn,side,.37f,i*.079f,out float flap);  // ↳ Initialisiert pose mit RidgeBirds.Pose(inn,side,.37f,i*.079f,out…
                var tile=Architecture.Perch(inn,pose.Origin.X);  // ↳ Initialisiert tile mit Architecture.Perch(inn,pose.Origin.X)
                Must(pose.IsFinite()&&pose.Origin.Y>=tile.Y-.0001f&&flap is >=0 and <=1,"Firstkontakt");  // ↳ Prüft „Firstkontakt“
                if(flap==0)Must(pose.Origin.DistanceTo(tile)<.001f,"Sperling schwebt");  // ↳ Prüft „Sperling schwebt“, falls flap==0
                if(!inn){  // ↳ Führt den Zweig aus, wenn !inn
                    var bird=RidgeBirds.OverRun(pose).Origin;  // ↳ Initialisiert bird mit RidgeBirds.OverRun(pose).Origin
                    var roof=Architecture.CoopPerch(bird.X);  // ↳ Initialisiert roof mit Architecture.CoopPerch(bird.X)
                    Must(bird.Y>=roof.Y-.0001f&&(flap>0||bird.DistanceTo(roof)<.001f),"Firstkontakt am Stall");  // ↳ Prüft „Firstkontakt am Stall“
                }  // ↳ Ende von Bedingung !inn
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Schleife über new[]{1,-1}
        GD.Print("OK SPERLINGE · Hof, Hühnerstall und Gasthaus, Firstkontakt, Flug und Regenpause");  // ↳ Gibt "OK SPERLINGE · Hof, Hühnerstall… aus
        float maxError=0;  // ↳ Initialisiert maxError mit 0
        int gestures=0;  // ↳ Initialisiert gestures mit 0
        foreach(var name in new[]{"mow","prune","nurse","hoe","fill","water","store","hen_water"}){  // ↳ Verarbeitet jedes name aus new[]{"mow","prune","nurse","hoe","fill"…
            for(int i=0;i<=48;i++){  // ↳ Wiederholt den Schritt, solange i<=48
                worker.Pose(17+gestures++*.04f,0,name,i/48f);  // ↳ Ruft worker.Pose auf
                Must(worker.PoseFinite&&(!(name is "mow" or "prune" or "nurse")||worker.CareToolActive),"Pflegehaltung "+name);  // ↳ Prüft worker.PoseFinite&&(!(name is…
                maxError=Math.Max(maxError,worker.GripError(name));  // ↳ Setzt maxError auf den größeren Wert aus (maxError,worker.GripError(name))
                Must(maxError<.001f,$"Griff {name} Phase {i} Abstand {maxError} m");  // ↳ Prüft maxError<.001f
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Schleife über new[]{"mow","prune","nurse"…
        GD.Print($"OK GRIFFE · {gestures} Arbeitshaltungen · beide Hände · größte Abweichung {1000*maxError:F3} mm");  // ↳ Gibt $"OK GRIFFE · {gestures}… aus
        GD.Print($"OK NACHWUCHS · drei Jahre · {World.BrushCount} Gehölze · Luftdetails {string.Join("/",measures)} · Wetterschutz und 147 Pflegehaltungen");  // ↳ Gibt $"OK NACHWUCHS · drei Jahre ·… aus
        LoadWorld(Valley.Create(263));Open("");yield return 0;  // ↳ Ruft LoadWorld mit Valley.Create(263) auf
        Hit("Mehr");yield return 0;Hit("Rasen mähen");yield return 0;  // ↳ Löst „Mehr“ im Test aus
        Must(Tool=="mowbrush"&&Panel=="","Pinsel direkt am Hof");  // ↳ Prüft „,“.
        Hit("Mährechteck");yield return 0;  // ↳ Wählt „Mährechteck“ und lässt die Ansicht aktualisieren.
        Must(Tool=="mow"&&Panel=="","Mähwerkzeug direkt am Hof");  // ↳ Prüft „Mähwerkzeug direkt am Hof“
        Use(new(3,3),new(6,4));yield return 0;  // ↳ Ruft Use auf
        Must(V.Player.Jobs.Count==2&&V.Player.Jobs.SelectMany(Valley.MowingSquares).Count()==8,"Rasen in zwei Bahnen");  // ↳ Prüft „Rasen in zwei Bahnen“
        for(int i=0;i<2500&&V.Player.Action!="mow";i++)V.Advance(.01);  // ↳ Wiederholt den Schritt, solange i<2500&&V.Player.Action!="mow"
        World.Display(V,.1f,false);  // ↳ Ruft World.Display auf
        Must(V.Player.Action=="mow"&&World.Actor(V.Player).CareToolActive,"Mähwerkzeug im Einsatz");  // ↳ Prüft „Mähwerkzeug im Einsatz“
        for(int i=0;i<400&&V.Player.Jobs.Count==2;i++)V.Advance(.02);  // ↳ Wiederholt den Schritt, solange i<400&&V.Player.Jobs.Count==2
        World.Display(V,.1f,false);  // ↳ Ruft World.Display auf
        Must(V.FloraAt(new(3,3)).Height==23&&V.FloraAt(new(6,4)).Height>23,"Schnitt folgt dem Weg");  // ↳ Prüft „Schnitt folgt dem Weg“
        V.Cancel();  // ↳ Ruft V.Cancel auf
        Must(!V.Busy&&V.FloraAt(new(6,4)).Height>23,"Nach Stopp bleibt Gras stehen");  // ↳ Prüft „Nach Stopp bleibt Gras stehen“
        GD.Print("OK RASENPFLEGE · Werkzeugleiste, acht Quadratmeter, Haltung, erste Bahn und Stopp");  // ↳ Gibt "OK RASENPFLEGE · Werkzeugleiste… aus
        LoadWorld(Valley.Create(263));Open("");yield return 0;  // ↳ Ruft LoadWorld mit Valley.Create(263) auf
        Must(V.Order("fill",V.Well.At).Ok,"Wasser holen");  // ↳ Prüft „Wasser holen“
        for(int i=0;i<2500&&V.Player.Action!="fill";i++)V.Advance(.01);  // ↳ Wiederholt den Schritt, solange i<2500&&V.Player.Action!="fill"
        worker=World.Actor(V.Player);  // ↳ Setzt worker auf World.Actor(V.Player)
        Must(V.Player.Action=="fill","Brunnen erreichen");  // ↳ Prüft „Brunnen erreichen“
        V.Advance(.43*Valley.Length(V.Player.Jobs[0]));  // ↳ Rückt die Simulation um .43*Valley.Length(V.Player.Jobs… vor
        World.CloseUp(V.Player);World.Camera(V,0,true);World.Display(V,.2f,false);  // ↳ Ruft World.CloseUp mit V.Player auf
        Must(worker.FillingCan&&worker.RenderedLitres>0&&worker.RenderedLitres<V.S.Water.LitresPerCan&&  // ↳ Prüft „Wasserstand und Strahl vor Buchung“
            Math.Abs((1-World.WellHeight)*V.S.Water.WellCapacity-worker.RenderedLitres)<.0001f&&  // ↳ Verknüpft die Teilausdrücke mit <
            V.S.Water.Can==0&&worker.Specks>0,"Wasserstand und Strahl vor Buchung");  // ↳ Verknüpft die Teilausdrücke mit ==
        V.Cancel();V.Advance(.4);  // ↳ Ruft V.Cancel auf
        World.Display(V,.2f,false);  // ↳ Ruft World.Display auf
        Must(V.S.Water.Can==0&&V.S.Water.Well==V.S.Water.WellCapacity&&World.WellHeight==1,"Verbrauch bei Abbruch");  // ↳ Prüft „Verbrauch bei Abbruch“
        GD.Print("OK BRUNNENGLAS · Tagesvorrat folgt Teilfüllung und kehrt bei Abbruch zurück");  // ↳ Gibt "OK BRUNNENGLAS · Tagesvorrat… aus
        GD.Print("OK FÜLLSTAND · Teilfüllung am Brunnen, Strahl und Abbruch ohne Entnahme");  // ↳ Gibt "OK FÜLLSTAND · Teilfüllung am… aus
    }  // ↳ Ende von WeatherChecks
}  // ↳ Ende von Main

public partial class WorldView  // ↳ Definiert die Klasse WorldView
{  // ↳ Beginn von WorldView
    internal Shoot SignalAt(Site site,int i)=>signals.Probe(site,i);  // ↳ SignalAt liefert signals.Probe(site,i)
    internal int BrushCount=>land.Thickets;  // ↳ BrushCount liefert land.Thickets
    internal int Ferns=>land.FernCount;  // ↳ Ferns liefert land.FernCount
}  // ↳ Ende von WorldView

public partial class Person  // ↳ Definiert die Klasse Person
{  // ↳ Beginn von Person
    internal float GripError(string action)  // ↳ Definiert GripError mit Rückgabetyp float
    {  // ↳ Beginn von GripError
        float deviation=0;  // ↳ Initialisiert deviation mit 0
        for(int i=0;i<2;i++){  // ↳ Wiederholt den Schritt, solange i<2
            var arm=sides[i].Arm;  // ↳ Initialisiert arm mit sides[i].Arm
            var actual=arm.Transform*new Vector3(0,-.317f,0);  // ↳ Initialisiert actual mit arm.Transform*new Vector3(0,-.317f,0)
            deviation=Math.Max(deviation,actual.DistanceTo(WorkGrip(action,i*2-1)));  // ↳ Setzt deviation auf den größeren Wert aus (deviation,actual.DistanceTo(WorkGrip…
        }  // ↳ Ende von Zählschleife
        if(action is "prune" or "nurse"){  // ↳ Führt den Zweig aus, wenn action is "prune" or "nurse"
            var pivot=new Vector3(0,.033f,.042f);  // ↳ Initialisiert pivot mit ein neues Objekt vom Typ Vector3
            deviation=Math.Max(deviation,(implement.Transform*pivot).DistanceTo(accessory.Transform*pivot));  // ↳ Setzt deviation auf den größeren Wert aus (deviation,(implement.Transform*pivot)…
        }  // ↳ Ende von Bedingung action is "prune" or "nurse"
        return deviation;  // ↳ Liefert deviation
    }  // ↳ Ende von GripError
    internal bool WetJacket=>weatherproof;  // ↳ WetJacket liefert weatherproof
    internal bool CareToolActive=>implement.Visible&&implement.Mesh!=null;  // ↳ CareToolActive liefert implement.Visible&&implement.Mesh!=null
    internal bool PoseFinite=>sides.All(side=>side.Grip.IsFinite()&&side.Boot.Transform.IsFinite()&&side.Arm.Transform.IsFinite());  // ↳ PoseFinite liefert sides.All(side=>side.Grip.IsFinite()&&side…
}  // ↳ Ende von Person
