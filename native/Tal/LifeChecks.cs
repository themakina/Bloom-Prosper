using Godot;  // ↳ Vektoren und Knoten der Figuren
using Bloom;  // ↳ Hof, Personen und Zellen aus dem Kern
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Main  // ↳ Ergänzt Main um die Probe der Körpersprache
{  // ↳ Beginn von Main
    // BP-102.04 bis 102.07 und 102.10 · Körpersprache der Figuren im laufenden Bild: Standbein im ruhigen Stand, Gesten nach
    // Wetter und Arbeit, Blick und Nicken bei einer Begegnung, Hinwenden im Gespräch, Bögen an den Ecken des
    // Zellenwegs, Haltungen für Tätigkeiten ohne eigene Pose und Ausweichen auf dem Weg. Die Pause hält jede Bewegung an.
    IEnumerable<int> LifeChecks(){  // ↳ Definiert LifeChecks mit Rückgabetyp IEnumerable<int>
        if(!Testing)throw new InvalidOperationException("Nur im isolierten Testhof.");  // ↳ Lehnt die Probe außerhalb des Testhofs ab
        phase="Körpersprache";  // ↳ Setzt phase auf "Körpersprache"
        LoadWorld(Valley.Create(263));Open("");yield return 0;  // ↳ Frischer Testhof, die Hofperson steht vor dem Wohnhaus
        var me=World.Actor(V.Player);  // ↳ Figur der Hofperson
        var seen=new HashSet<Person.Mien>();  // ↳ Gesten, die in einem Abschnitt deutlich zu sehen waren
        void Watch(int frames,float dt){for(int i=0;i<frames;i++){World.Display(V,dt,false);seen.Add(me.Gesture);}}  // ↳ Lässt nur die Bilduhr laufen, der Hof bleibt im selben Zustand
        bool Frozen(Person p){  // ↳ Prüft, dass die Pause Körper, Kopf und Hände anhält
            var body=p.Transform;var head=p.HeadPose;var left=p.WristAt(0);var right=p.WristAt(1);float gaze=p.GazeYaw;  // ↳ Stand vor der Pause
            World.Display(V,.21f,true);World.Display(V,.21f,true);  // ↳ Zwei Bilder in der Pause
            return body.IsEqualApprox(p.Transform)&&head.IsEqualApprox(p.HeadPose)&&left.IsEqualApprox(p.WristAt(0))&&right.IsEqualApprox(p.WristAt(1))&&gaze==p.GazeYaw;  // ↳ Nichts hat sich bewegt
        }  // ↳ Ende von Frozen

        // BP-102.04 · Im ruhigen Stand wechselt das Gewicht nach einigen Sekunden von einem Bein auf das andere.
        float low=0,high=0;  // ↳ Kleinste und größte Verlagerung
        for(int i=0;i<250;i++){World.Display(V,.2f,false);low=Math.Min(low,me.Shift);high=Math.Max(high,me.Shift);}  // ↳ Fünfzig Sekunden Stand
        Must(low<-.8f&&high>.8f&&me.Shown=="idle",$"Standbein auf beiden Seiten · {low:0.00} bis {high:0.00}");  // ↳ Beide Beine tragen einmal das Gewicht

        // BP-102.04 · Bei Schnee frieren die Figuren: Hände reiben oder in die Taschen, nie lässig in die Hüften.
        V.F.Weather="snow";Watch(75,.2f);seen.Clear();  // ↳ Laufende Geste aus dem milden Wetter ausklingen lassen
        Watch(300,.2f);  // ↳ Eine Minute im Schnee
        var cold=seen.Where(m=>m!=Person.Mien.None).Order().ToArray();  // ↳ Gesehene Gesten bei Schnee in fester Reihenfolge
        Must(World.Mood.Cold&&(seen.Contains(Person.Mien.Rub)||seen.Contains(Person.Mien.Pockets))&&!seen.Contains(Person.Mien.Hips)&&!seen.Contains(Person.Mien.Brow),  // ↳ Kältegesten statt Hitze oder Hüften
            "Gesten bei Schnee · "+string.Join("/",cold));  // ↳ Nennt die Gesten bei einer Abweichung

        // BP-102.04 · Mittags im Hochsommer: Schweiß von der Stirn wischen oder die Augen gegen die Sonne beschatten.
        V.F.Calendar=V.F.Options.Length+V.F.Options.Length/2;V.F.Weather="sun";V.F.Minutes=720;  // ↳ Mitte des Sommers, Sonne, zwölf Uhr
        Watch(75,.2f);seen.Clear();Watch(300,.2f);  // ↳ Eine Minute in der Mittagshitze
        var hot=seen.Where(m=>m!=Person.Mien.None).Order().ToArray();  // ↳ Gesehene Gesten in der Hitze in fester Reihenfolge
        Must(World.MoodAir>=25&&World.Mood.Hot&&World.Mood.Bright&&(seen.Contains(Person.Mien.Brow)||seen.Contains(Person.Mien.Shade))&&  // ↳ Hitzegesten im Sommer
            !seen.Contains(Person.Mien.Rub)&&!seen.Contains(Person.Mien.Pockets),$"Gesten bei {World.MoodAir:0.0} °C · "+string.Join("/",hot));  // ↳ Keine Kältegeste in der Sonne
        for(int i=0;i<200&&me.Gesture==Person.Mien.None;i++)World.Display(V,.1f,false);  // ↳ Wartet auf die nächste deutliche Geste
        Must(me.Gesture!=Person.Mien.None&&Frozen(me),"Pause hält die Geste an");  // ↳ Mitten in der Geste steht alles still

        // Müdigkeit: Die sehr müde Hofperson lässt Schultern und Kopf etwas hängen und stemmt öfter die Hände in die Hüften oder ins Kreuz.
        var body=V.S.Body;  // ↳ Körperzustand vor diesem Teil
        V.S.Body=body with {Fatigue=95};for(int i=0;i<120;i++)World.Display(V,.05f,false);float weary=me.Weary;  // ↳ Sechs Sekunden sehr müde
        V.S.Body=body with {Fatigue=10};for(int i=0;i<120;i++)World.Display(V,.05f,false);  // ↳ Sechs Sekunden ausgeruht
        var slump=me.Slump();float tiredShare=Person.TiredShare(true),restShare=Person.TiredShare(false);  // ↳ Haltung und Gestenwahl im Vergleich
        V.S.Body=body;  // ↳ Wieder der ursprüngliche Zustand
        Must(weary>.9f&&me.Weary<.1f&&slump.Shoulders>.08f&&slump.Head>.1f&&tiredShare>restShare+.1f,$"Müdigkeit · Haltung {weary:0.00} und {me.Weary:0.00}, Schultern {slump.Shoulders:0.00} rad, Kopf {slump.Head:0.00} rad, Hüften und Kreuz {tiredShare:P0} statt {restShare:P0}");  // ↳ Müde Haltung kommt und geht mit dem Körperzustand

        // BP-102.07 · Tätigkeiten ohne eigene Pose: Binden und Vasen als Handarbeit, Löwenzahn erst jäten, dann kosten, Pausen mit Essen.
        LoadWorld(Valley.Create(263));Open("");yield return 0;  // ↳ Neuer Testhof für die Einzelhaltungen
        me=World.Actor(V.Player);  // ↳ Figur der neuen Welt
        float clock=40;  // ↳ Eigene Bilduhr für die Einzelhaltungen
        void Hold(string tool,float progress,int frames){for(int i=0;i<frames;i++)me.Pose(clock+=.05f,0,tool,progress);}  // ↳ Hält eine Haltung, bis der Übergang abgeschlossen ist
        int held=0;  // ↳ Zählt die geprüften Haltungen
        foreach(var (tool,progress,shown) in new[]{("tie",.5f,"handwork"),("vase_set",.4f,"handwork"),("vase_collect",.6f,"handwork"),("dandelion",.3f,"weed"),("dandelion",.8f,"snack"),("drink",.5f,"snack"),("meal",.5f,"snack")}){  // ↳ Tätigkeit, Fortschritt und erwartete Haltung
            Hold("idle",0,30);var restLeft=me.WristAt(0);var restRight=me.WristAt(1);  // ↳ Anderthalb Sekunden Stand, noch vor der ersten Geste
            Hold(tool,progress,40);held++;  // ↳ Zwei Sekunden in der Haltung
            float moved=Math.Max(me.WristAt(0).DistanceTo(restLeft),me.WristAt(1).DistanceTo(restRight));  // ↳ Weg der Hände gegenüber dem leeren Stand
            Must(me.PoseFinite&&me.Shown==shown&&moved>.12f,$"Haltung {tool} bei {progress:0.0} · {me.Shown}, Hände {moved:0.000} m");  // ↳ Die Hände arbeiten sichtbar
        }  // ↳ Ende der Einzelhaltungen

        // BP-102.06 · Unterwegs rundet die Figur die Ecken des Zellenwegs ab, ohne Sprung und ohne den Weg zu verlassen.
        Must(V.Order("hoe",new(7,4)).Ok,"Beet anlegen");  // ↳ Weg vom Wohnhaus zum Beet, erst schräg, dann gerade
        float bent=0,stride=0;int rounded=0;var last=me.Position;  // ↳ Größte Abweichung vom geraden Weg, größter Schritt je Bild und Bilder im Bogen
        for(int i=0;i<4000&&V.Player.Action!="hoe";i++){  // ↳ Bis zur Ankunft am Beet
            V.Advance(.0125);World.Display(V,.0125f,false);  // ↳ Simulation und Bild im gleichen Takt
            var straight=WorldView.Locate(V.Player);var at=me.Position;  // ↳ Punkt auf dem Zellenweg und gezeigte Position
            float off=new Vector2(at.X-straight.X,at.Z-straight.Z).Length();  // ↳ Abstand zum geraden Weg
            bent=Math.Max(bent,off);if(off>.01f)rounded++;  // ↳ Merkt Bogen und Bogenbilder
            stride=Math.Max(stride,new Vector2(at.X-last.X,at.Z-last.Z).Length());last=at;  // ↳ Größter Weg zwischen zwei Bildern
        }  // ↳ Ende des Wegs
        var arrived=WorldView.Locate(V.Player);  // ↳ Zellmitte am Beet
        Must(V.Player.Action=="hoe"&&new Vector2(me.Position.X-arrived.X,me.Position.Z-arrived.Z).Length()<.0001f,"Ankunft in der Zellmitte");  // ↳ Am Ziel gilt wieder die Zelle
        Must(rounded>4&&bent>.02f&&bent<.12f&&stride<.05f,$"Bögen an Wegecken · {rounded} Bilder, höchstens {1000*bent:0} mm neben dem Zellenweg, größter Schritt {1000*stride:0} mm");  // ↳ Sichtbarer, kleiner und stetiger Bogen

        // BP-102.04 · Nach dem Hacken streckt sich die Hofperson als erste Geste im Stand.
        for(int i=0;i<8000&&V.Busy;i++){V.Advance(.0125);World.Display(V,.0125f,false);}  // ↳ Hackt das Beet fertig
        Must(!V.Busy&&V.Player.Action=="idle","Beet gehackt");  // ↳ Prüft „Beet gehackt“
        bool stretched=false;  // ↳ Wurde die Streckgeste gezeigt
        for(int i=0;i<70&&!stretched;i++){World.Display(V,.1f,false);stretched=me.Gesture==Person.Mien.Stretch;}  // ↳ Sieben Sekunden Stand nach der Arbeit
        Must(stretched,"Strecken nach der Arbeit");  // ↳ Prüft „Strecken nach der Arbeit“

        // BP-102.05 · Begegnung: Mira kommt auf die Hofperson zu. Beide sehen hin und nicken, danach wandert der Blick auch wieder weg.
        LoadWorld(Valley.Create(263));Open("");yield return 0;  // ↳ Neuer Testhof für die Begegnung
        Must(V.Hire().Ok,"Mira gebucht");  // ↳ Mira ist für den Tag auf dem Hof
        me=World.Actor(V.Player);var mira=World.Actor(V.Helper);  // ↳ Beide Figuren
        for(int i=0;i<10;i++){V.Advance(.05);World.Display(V,.05f,false);}  // ↳ Ein halbe Sekunde Bild für die Blickrichtung
        var ahead=me.GlobalTransform.Basis.Z;ahead.Y=0;ahead=ahead.Normalized();  // ↳ Blickrichtung der Hofperson
        Cell Near(float forward,float aside)=>new(V.Player.At.X+(int)MathF.Round(ahead.X*forward+ahead.Z*aside),V.Player.At.Z+(int)MathF.Round(ahead.Z*forward-ahead.X*aside));  // ↳ Feld vor oder neben der Hofperson
        V.Helper.At=Near(3.4f,0);V.Helper.Next=Near(2.4f,0);V.Helper.Alpha=0;  // ↳ Mira geht einen Schritt auf die Hofperson zu
        float nodMe=0,nodMira=0;bool sawMira=false,sawMe=false;  // ↳ Stärkstes Nicken und gegenseitiger Blick
        for(int i=0;i<100;i++){  // ↳ Zweieinhalb Sekunden Begegnung
            V.Advance(.025);World.Display(V,.025f,false);  // ↳ Simulation und Bild im gleichen Takt
            nodMe=Math.Max(nodMe,me.Nodding);nodMira=Math.Max(nodMira,mira.Nodding);sawMira|=me.Watched==mira;sawMe|=mira.Watched==me;  // ↳ Merkt Nicken und Blicke
        }  // ↳ Ende der Begegnung
        Must(V.Helper.Next==null&&sawMira&&sawMe&&nodMe>.9f&&nodMira>.9f,$"Blick und Nicken bei der Begegnung · {nodMe:0.00}/{nodMira:0.00}");  // ↳ Beide grüßen sich
        Must(Frozen(me)&&Frozen(mira),"Pause hält Blick und Kopf an");  // ↳ Prüft „Pause hält Blick und Kopf an“
        bool away=false,again=false;  // ↳ Blick wendet sich ab und kehrt zurück
        for(int i=0;i<150&&!again;i++){World.Display(V,.2f,false);if(me.Watched==null)away=true;else if(away&&me.Watched==mira)again=true;}  // ↳ Höchstens dreißig Sekunden Stand
        Must(away&&again,"Blick wandert und kehrt zurück");  // ↳ Kein starres Anstarren

        // BP-102.05 · Gespräch: Steht das Gegenüber aus dem Plaudern nah, wenden sich beide zu und reden mit den Händen.
        V.Helper.At=Near(0,1.4f);  // ↳ Mira steht neben der Hofperson
        World.ChatProbe=a=>a==V.Player?V.Helper:a==V.Helper?V.Player:null;  // ↳ Ersetzt für die Probe die Kernabfrage des Plauderns
        for(int i=0;i<60;i++){V.Advance(.05);World.Display(V,.05f,false);}  // ↳ Drei Sekunden Gespräch
        float Facing(Person p,Person other){var f=p.GlobalTransform.Basis.Z;f.Y=0;var to=other.GlobalPosition-p.GlobalPosition;to.Y=0;return f.Normalized().Dot(to.Normalized());}  // ↳ Kosinus zwischen Blickrichtung und Gegenüber
        float faceMe=Facing(me,mira),faceMira=Facing(mira,me);  // ↳ Zuwendung beider Figuren
        Must(me.Shown=="talk"&&mira.Shown=="talk"&&faceMe>.95f&&faceMira>.95f&&me.Watched==mira&&me.PoseFinite&&mira.PoseFinite,  // ↳ Beide reden einander zugewandt
            $"Gespräch zugewandt · {faceMe:0.00}/{faceMira:0.00} · {me.Shown}/{mira.Shown}");  // ↳ Nennt Zuwendung und Haltung bei einer Abweichung
        World.ChatProbe=null;  // ↳ Wieder die echte Abfrage
        for(int i=0;i<20;i++){V.Advance(.05);World.Display(V,.05f,false);}  // ↳ Eine Sekunde nach dem Gespräch
        Must(me.Shown=="idle"&&mira.Shown=="idle","Gespräch endet");  // ↳ Ohne Gegenüber wieder der ruhige Stand

        // BP-102.10 · Ausweichen: Gegenverkehr hält sich rechts, um eine stehende Figur geht es auf der freien Seite herum.
        var axis=MathF.Abs(ahead.X)>MathF.Abs(ahead.Z)?new Cell(MathF.Sign(ahead.X),0):new Cell(0,MathF.Sign(ahead.Z));  // ↳ Gerade Richtung entlang der Zellen
        var line=new Cell[9];for(int i=0;i<9;i++)line[i]=new(V.Player.At.X+axis.X*i,V.Player.At.Z+axis.Z*i);  // ↳ Neun Felder geradeaus vor der Hofperson
        void Stroll(Agent a,Cell[] path){a.At=path[0];a.Next=path[1];a.Road=new(path[2..]);a.Alpha=0;}  // ↳ Weg ohne Auftrag, die Probe schiebt die Figur selbst
        void Step(Agent a){if(a.Next is not Cell next)return;a.Alpha+=1.25*.0125;if(a.Alpha>=1){a.At=next;a.Alpha=0;a.Next=a.Road.Count>0?a.Road.Dequeue():null;}}  // ↳ 1,25 Meter je Sekunde, am Feldende zum nächsten Feld
        float Flat(Vector3 d)=>new Vector2(d.X,d.Z).Length();  // ↳ Waagrechter Abstand
        float Off(Person p,Agent a)=>Flat(p.Position-WorldView.Locate(a));  // ↳ Abstand zum geraden Zellenweg
        Stroll(V.Player,line);Stroll(V.Helper,Enumerable.Reverse(line).ToArray());  // ↳ Beide gehen auf demselben Weg aufeinander zu
        float gap=9,wide=0,pace=0,both=0;bool stilled=false;var was=me.Position;  // ↳ Kleinster Abstand, größter Versatz, größter Schritt, beidseitiges Rechtshalten und Pausenprobe
        for(int i=0;i<2000&&(V.Player.Next!=null||V.Helper.Next!=null);i++){  // ↳ Bis beide am Ziel sind
            Step(V.Player);Step(V.Helper);World.Display(V,.0125f,false);  // ↳ Weg und Bild im gleichen Takt
            gap=Math.Min(gap,Flat(me.Position-mira.Position));wide=Math.Max(wide,Math.Max(Off(me,V.Player),Off(mira,V.Helper)));  // ↳ Abstand der beiden und Versatz vom Weg
            pace=Math.Max(pace,Flat(me.Position-was));was=me.Position;both=Math.Max(both,Math.Min(me.Swerve,mira.Swerve));  // ↳ Stetigkeit und Rechtshalten beider
            if(!stilled&&me.Swerve>.15f){  // ↳ Mitten im Ausweichen
                stilled=true;var mine=me.Position;var hers=mira.Position;  // ↳ Stand vor der Pause
                World.Display(V,.21f,true);World.Display(V,.21f,true);  // ↳ Zwei Bilder in der Pause
                Must(mine.IsEqualApprox(me.Position)&&hers.IsEqualApprox(mira.Position),"Pause hält das Ausweichen an");  // ↳ Niemand rückt weiter
            }  // ↳ Ende der Pausenprobe
        }  // ↳ Ende des Gegenverkehrs
        Must(stilled&&V.Player.Next==null&&V.Helper.Next==null&&Off(me,V.Player)<.0001f&&Off(mira,V.Helper)<.0001f,"Ankunft nach dem Ausweichen in der Zellmitte");  // ↳ Am Ziel gilt wieder die Zelle
        Must(gap>.4f&&both>.2f&&wide<.3f&&pace<.05f,$"Gegenverkehr · Abstand {100*gap:0} cm, beide rechts {100*both:0} cm, Versatz {100*wide:0} cm, Schritt {1000*pace:0} mm");  // ↳ Beide weichen sichtbar und stetig aus, ohne den Weg zu verlassen
        Stroll(V.Player,line);V.Helper.At=line[4];V.Helper.Next=null;V.Helper.Road.Clear();V.Helper.Alpha=0;  // ↳ Mira steht mitten auf dem Weg
        for(int i=0;i<40;i++)World.Display(V,.0125f,false);  // ↳ Eine halbe Sekunde, bis beide ruhig stehen
        float clear=9,around=0,room=0;  // ↳ Kleinster Abstand, größter Versatz beim Vorbeigehen und Schritt zur Seite
        for(int i=0;i<2000&&V.Player.Next!=null;i++){  // ↳ Bis die Hofperson am Ziel ist
            Step(V.Player);World.Display(V,.0125f,false);  // ↳ Nur die Hofperson geht
            clear=Math.Min(clear,Flat(me.Position-mira.Position));around=Math.Max(around,MathF.Abs(me.Swerve));room=Math.Max(room,Off(mira,V.Helper));  // ↳ Abstand zu Mira, Versatz und ihr Schritt zur Seite
        }  // ↳ Ende des Vorbeigehens
        for(int i=0;i<80;i++)World.Display(V,.0125f,false);  // ↳ Eine Sekunde, in der Mira zurück in die Zellmitte rückt
        Must(V.Player.Next==null&&Off(me,V.Player)<.0001f&&Off(mira,V.Helper)<.0001f&&clear>.45f&&around<.4f&&room is >.1f and <=.151f,$"Um Stehende herum · Abstand {100*clear:0} cm, Versatz {100*around:0} cm, Mira tritt {100*room:0} cm zur Seite");  // ↳ Außen herum und zurück in die Zellmitte
        // Neben Wand, Gebäude oder Zaun: Wer rechts nur wenig Platz hat, rückt nur ein kleines Stück ab, die andere Figur hält sich weiter rechts.
        Cell[]? Walled(){  // ↳ Sucht neun begehbare Felder in einer Reihe, rechts in der Mitte gesperrt, links überall frei
            Cell[] ways=[new(1,0),new(-1,0),new(0,1),new(0,-1)];  // ↳ Vier Richtungen entlang der Zellen
            for(int z=-40;z<40;z++)for(int x=-40;x<40;x++)foreach(var d in ways){  // ↳ Alle Felder der Karte und jede Richtung
                var row=new Cell[9];for(int i=0;i<9;i++)row[i]=new(x+d.X*i,z+d.Z*i);  // ↳ Neun Felder in einer Reihe
                if(!row[0].Inside||!row[8].Inside)continue;  // ↳ Nur innerhalb der Karte
                var r=new Vector3(d.X,0,d.Z).Cross(Vector3.Up);int rx=(int)MathF.Round(r.X),rz=(int)MathF.Round(r.Z);  // ↳ Rechte Seite wie beim Ausweichen
                bool fits=true;  // ↳ Bis eine Bedingung fehlt
                for(int i=0;i<9&&fits;i++)fits=(i==8||V.Map.Edge(row[i],row[i+1]))&&V.Map.Edge(row[i],row[i].Offset(-rx,-rz))&&(i is 0 or 8||row[i].Offset(rx,rz).Inside&&!V.Map.Edge(row[i],row[i].Offset(rx,rz)));  // ↳ Begehbar, links frei, rechts in der Mitte gesperrt, und zwar nicht vom Kartenrand
                if(fits)return row;  // ↳ Die erste passende Reihe
            }  // ↳ Ende der Suche
            return null;  // ↳ Keine solche Wand auf der Karte
        }  // ↳ Ende von Walled
        var wall=Walled();  // ↳ Weg an einer Wand, einem Gebäude oder Zaun entlang
        Must(wall!=null,"Weg an einer Wand für die Ausweichprobe");  // ↳ Ohne solche Stelle lässt sich die Begrenzung nicht prüfen
        var stayP=V.Player.At;var stayH=V.Helper.At;  // ↳ Standorte vor diesem Teil, die späteren Proben erwarten sie
        Stroll(V.Player,wall!);Stroll(V.Helper,Enumerable.Reverse(wall!).ToArray());  // ↳ Die Hofperson hat die Wand rechts, Mira links
        for(int i=0;i<4;i++)World.Display(V,.0125f,false);  // ↳ Beide stehen am neuen Ort, bevor gemessen wird
        float tight=0,miraSwerve=0,gapWall=9;  // ↳ Größter Versatz zur Wand, größter Versatz von Mira und kleinster Abstand
        for(int i=0;i<2000&&(V.Player.Next!=null||V.Helper.Next!=null);i++){  // ↳ Bis beide am Ziel sind
            Step(V.Player);Step(V.Helper);World.Display(V,.0125f,false);  // ↳ Weg und Bild im gleichen Takt
            tight=Math.Max(tight,Off(me,V.Player));miraSwerve=Math.Max(miraSwerve,mira.Swerve);gapWall=Math.Min(gapWall,Flat(me.Position-mira.Position));  // ↳ Versatz beider und Abstand
        }  // ↳ Ende des Gangs an der Wand
        Must(Off(me,V.Player)<.0001f&&Off(mira,V.Helper)<.0001f&&tight is >.06f and <.13f&&miraSwerve>.2f&&gapWall>.3f,$"Neben der Wand · Hofperson {100*tight:0} cm, Mira {100*miraSwerve:0} cm, Abstand {100*gapWall:0} cm");  // ↳ Zur Wand hin nur ein kleines Stück, Mira weicht weiter aus
        V.Player.At=stayP;V.Helper.At=stayH;foreach(var who in new[]{V.Player,V.Helper}){who.Next=null;who.Road.Clear();who.Alpha=0;}  // ↳ Beide zurück an die vorigen Standorte
        for(int i=0;i<4;i++)World.Display(V,.0125f,false);  // ↳ Die Figuren stehen wieder dort
        yield return 0;  // ↳ Gibt 0 als nächsten Wert aus
        GD.Print($"OK LEBENDIG · Standbein, Gesten bei Schnee ({string.Join("/",cold)}) und Sommerhitze ({string.Join("/",hot)}), Strecken nach der Arbeit, Begegnung mit Blick und Nicken, Gespräch zugewandt, {held} Haltungen ohne eigene Pose, Bögen an Wegecken ({1000*bent:0} mm), Ausweichen bei Gegenverkehr ({100*gap:0} cm Abstand) und um Stehende ({100*clear:0} cm, Platz {100*room:0} cm), neben der Wand nur {100*tight:0} cm, müde Haltung (Kopf {slump.Head:0.00} rad), Pause");  // ↳ Meldet die bestandene Probe
        HenChecks();  // ↳ Alltag der Hühner im Auslauf (HenChecks.cs)
    }  // ↳ Ende von LifeChecks
}  // ↳ Ende von Main

public partial class Person  // ↳ Lesezugriffe nur für die Probe
{  // ↳ Beginn von Person
    internal Vector3 WristAt(int i)=>sides[i].Arm.Transform*new Vector3(0,-.317f,0);  // ↳ Handgelenk am Ende des Unterarms wie in der Griffprobe, in Figurkoordinaten. Eigener Name neben HandAt der Ego-Ansicht (Weltkoordinaten).
    internal Transform3D HeadPose=>head.Transform;  // ↳ Lage des Kopfs
    internal (float Shoulders,float Head) Slump(){  // ↳ Neigung von Schultern und Kopf erschöpft gegen ausgeruht im selben Augenblick
        float keep=weary;weary=0;var s0=Carriage(Basis.Identity,"idle");var h0=Regard(Basis.Identity,"idle");  // ↳ Ausgeruht
        weary=1;var s1=Carriage(Basis.Identity,"idle");var h1=Regard(Basis.Identity,"idle");weary=keep;  // ↳ Erschöpft, danach wie vorher
        return (s0.Z.AngleTo(s1.Z),h0.Z.AngleTo(h1.Z));  // ↳ Winkel zwischen den Vorwärtsachsen
    }  // ↳ Ende von Slump
    internal static float TiredShare(bool tired){  // ↳ Anteil von Hüften und Kreuz an allen gewählten Gesten bei mildem Wetter
        var probe=new Person{toiledAt=-99,weary=tired?1:0};int hits=0,all=0;  // ↳ Nur die Auswahl wird gebraucht, kein Modell
        for(int r=0;r<19;r++){probe.phaseBias=r*1.31f;for(int m=1;m<40;m++){var g=probe.Choose(m);if(g==Mien.None)continue;all++;if(g is Mien.Hips or Mien.Stretch)hits++;}}  // ↳ Alle Varianten und viele Fenster
        probe.Free();  // ↳ Der Hilfsknoten kommt nie in den Szenenbaum
        return (float)hits/all;  // ↳ Anteil der müden Gesten
    }  // ↳ Ende von TiredShare
}  // ↳ Ende von Person
