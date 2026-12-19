using static Tal.FarmFixtures;  // ↳ Verwendet die gemeinsamen Hofproben für Spielstände.
using Tal;  // ↳ Importiert Tal
public static class TerrainTests  // ↳ Definiert die Klasse TerrainTests
{  // ↳ Beginn von TerrainTests
    static void Check(bool ok,string detail){if(!ok)throw new Exception("Gelände · "+detail);}  // ↳ Definiert die Aktion Check
    static void Corrupt(Valley v,Action<Valley> edit)  // ↳ Definiert die Aktion Corrupt
    {  // ↳ Beginn von Corrupt
        var copy=Reload(v);edit(copy);  // ↳ Initialisiert copy mit Reload(v)
        try{ValleyStore.Encode(copy);}catch(InvalidDataException){return;}  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
        throw new Exception("Ungültiges Gelände speicherbar");  // ↳ Lehnt die Eingabe mit Exception ab
    }  // ↳ Ende von Corrupt
    static void Run(Valley v,EarthPlan plan)  // ↳ Definiert die Aktion Run
    {  // ↳ Beginn von Run
        var r=v.OrderEarth(plan);Check(r.Ok,r.Message);  // ↳ Initialisiert r mit v.OrderEarth(plan)
        v.Advance(100);Check(!v.Busy&&v.S.Earth==null,"Auftrag nicht abgeschlossen");  // ↳ Rückt die Simulation um 100 vor
    }  // ↳ Ende von Run
    static void BrushStroke(){  // ↳ Vergleicht eine echte Ecke mit der kürzeren Verbindung derselben Endpunkte.
        var v=Valley.Create(263);  // ↳ Nutzt die freie Mitte des festen Testhofs.
        Cell[] bend=[new(-1,-1),new(0,-1),new(1,-1),new(1,0),new(1,1)];  // ↳ Malt erst nach Osten und dann nach Süden.
        var plan=new EarthPlan("raise",bend[0],bend[^1],2){Radius=1,Stroke=bend};  // ↳ Hebt jeden überstrichenen Eckpunkt genau einmal um 20 cm.
        var before=ValleyStore.Encode(v);  // ↳ Hält Kasse, Höhen und Auftragsliste vor jeder Vorschau fest.
        var angle=v.Survey(plan);  // ↳ Ermittelt den Bodenbedarf für die gemalte Ecke.
        var line=v.Survey(plan with{Stroke=null});  // ↳ Alte Aufträge ohne Spur verbinden weiterhin die Endpunkte direkt.
        Check(angle.Ok&&angle.Fill==54&&angle.Cut==0&&angle.Supply==55&&angle.Price==22m&&  // ↳ 27 Ecken brauchen 5,4 m³ und damit elf halbe Kubikmeter.
            line.Ok&&line.Fill==44&&line.Supply==45&&line.Price==18m,"Ecke und Gerade getrennt berechnet");  // ↳ Die Gerade berührt nur 22 Ecken.
        Check(angle.Shape!.At(2,-2)==2&&line.Shape!.At(2,-2)==0,"Knick außerhalb der Geraden");  // ↳ Prüft die Lage unabhängig von Volumen und Preis.
        Cell[] mirror=[new(-1,-1),new(-1,0),new(-1,1),new(0,1),new(1,1)];  // ↳ Zeichnet bei denselben Endpunkten um die andere Ecke.
        var alternate=plan with{Stroke=mirror};  // ↳ Die gespiegelte Spur ist für sich genommen zulässig.
        Check(v.Survey(alternate).Seconds==angle.Seconds&&v.Survey(alternate).Price==22m,"gleich teure Gegenprobe");  // ↳ Weder Dauer noch Preis können einen Spurtausch erkennen.
        var excess=Enumerable.Range(0,EarthPlan.MaxStroke+1).Select(i=>bend[i%2]).ToArray();  // ↳ Pendelt ohne Sprung oder Wiederholung zweier aufeinanderfolgender Punkte.
        EarthPlan[] invalid=[plan with{Radius=0},plan with{Stroke=[]},plan with{Stroke=bend[1..]},  // ↳ Rechteck, leere Spur und falscher Startpunkt.
            plan with{Stroke=bend[..^1]},plan with{Stroke=[plan.A,plan.A,..bend[1..]]},  // ↳ Falsches Ende und zwei identische Nachbarn.
            plan with{Stroke=[plan.A,new(0,0),plan.B]},plan with{Stroke=[plan.A,plan.B]},  // ↳ Diagonales Überspringen und eine Lücke bleiben unzulässig.
            plan with{Stroke=[plan.A,new(int.MinValue,0),plan.B]},plan with{B=excess[^1],Stroke=excess}];  // ↳ Grenzen der Karte und der Spurlänge.
        foreach(var bad in invalid)Check(!v.Survey(bad).Ok&&!v.OrderEarth(bad).Ok,"ungültige Spur angenommen");  // ↳ Vorschau und verbindliche Bestellung müssen jeweils ablehnen.
        Check(before.SequenceEqual(ValleyStore.Encode(v)),"Vorschau und Ablehnungen ohne Buchung");  // ↳ Kein Teilauftrag und kein Geldabzug.
        Check(v.OrderEarth(plan).Ok&&!v.OrderEarth(plan).Ok,"Geländestrich nur einmal bestellt");  // ↳ Blockiert eine zweite Bestellung vor Abschluss.
        bend[1]=plan.A;  // ↳ Verändert nachträglich nur die vom Spieler abgegebene Punktliste.
        v=Reload(v);  // ↳ Lädt den gebundenen Auftrag vor der Ausführung.
        Check(v.S.Earth?.Stroke is {} saved&&saved[1]==new Cell(0,-1)&&v.S.Terrain==null&&v.F.Money==32m,"unabhängige Auftragsspur");  // ↳ Die Bestellung bleibt unverändert und noch unbezahlt.
        Corrupt(v,w=>w.S.Earth=alternate);  // ↳ Weist den Tausch gegen eine gleich teure und gleich lange Spur ab.
        Corrupt(v,w=>w.S.Earth=plan with{Stroke=null});  // ↳ Eine gebundene Spur darf nicht nachträglich zum Altauftrag werden.
        v.Advance(100);v=Reload(v);  // ↳ Schließt den Weg und die Arbeit ab und prüft erneut den Speicherstand.
        Check(!v.Busy&&v.S.Earth==null&&v.F.Money==10m&&v.F.Log.Expense["Gartenerde"]==22m&&  // ↳ Der einmalige Einkauf kostet genau 22 Euro.
            v.S.Terrain?.Stock()==1&&v.S.Terrain.Nodes.SequenceEqual(angle.Shape!.Nodes),"Geländestrich nach Laden und Abrechnung");  // ↳ Jede Höhe stimmt, 0,1 m³ bleiben auf Lager.
        Console.WriteLine("OK GELÄNDEPINSEL · L-Strich 22 €, Gerade 18 €, Spurtausch abgewiesen, Laden und Restbestand");  // ↳ Meldet nur den abgeschlossenen Vergleich.
    }  // ↳ Ende der Probe für Geländestriche.
    public static void Run()  // ↳ Definiert die Aktion Run
    {  // ↳ Beginn von Run
        var v=Valley.Create(263);  // ↳ Initialisiert v mit Valley.Create(263)
        BrushStroke();  // ↳ Prüft den Pinsel auf einem eigenen Hof vor den unveränderten Rechteckfällen.
        var up=new EarthPlan("raise",new(-1,-1),new(0,0),4);  // ↳ Initialisiert up mit ein neues Objekt vom Typ EarthPlan
        var down=up with{Mode="lower"};  // ↳ Initialisiert down mit eine Kopie von up mit angepassten Werten
        Check(Reload(v).S.Terrain==null,"ebener Altstand");  // ↳ Prüft „ebener Altstand“
        Check(!v.Survey(new("raise",v.Home.Door,v.Home.Door)).Ok,"Hauseingang");  // ↳ Prüft „Hauseingang“
        Check(!v.Survey(new("lower",v.Well.At,v.Well.At)).Ok,"Brunnen");  // ↳ Prüft „Brunnen“
        Check(!v.Survey(new("raise",new(11,0),new(11,0))).Ok,"Böschung über Eigentumsgrenze");  // ↳ Prüft „Böschung über Eigentumsgrenze“
        Check(!v.Survey(up with{Step=9}).Ok&&!v.Survey(up with{A=new(int.MaxValue,0)}).Ok,"Planbereich");  // ↳ Prüft „Planbereich“
        var d=v.Survey(up);  // ↳ Initialisiert d mit v.Survey(up)
        Check(d.Ok&&d.Fill==48&&d.Cut==0&&d.Supply==50&&d.Price==20&&v.S.Terrain==null,"Volumen mit Böschung");  // ↳ Prüft „Volumen mit Böschung“
        Check(v.OrderEarth(up).Ok&&!v.Order("hoe",new(2,2)).Ok&&!v.Build("path",new(4,4)).Ok,"exklusiver Auftrag");  // ↳ Prüft „exklusiver Auftrag“
        v.Advance(.35);v=Reload(v);v.Cancel();v.Advance(10);  // ↳ Rückt die Simulation um .35 vor
        Check(v.S.Earth==null&&v.F.Money==32&&v.S.Terrain==null,"Abbruch auf Laufweg");  // ↳ Prüft „Abbruch auf Laufweg“
        Check(v.OrderEarth(up).Ok,"neuer Auftrag");  // ↳ Prüft „neuer Auftrag“
        for(int i=0;i<1000&&v.Player.Work<1;i++)v.Advance(.05);  // ↳ Wiederholt den Schritt, solange i<1000&&v.Player.Work<1
        Check(v.Player.Work>=1,"sichtbare Arbeit");  // ↳ Prüft „sichtbare Arbeit“
        Corrupt(v,w=>w.Player.Jobs[0]=w.Player.Jobs[0] with{Units=1});  // ↳ Ruft Corrupt auf
        Corrupt(v,w=>w.S.Earth=null);  // ↳ Ruft Corrupt auf
        var poor=Reload(v);poor.F.Money=0;poor.Advance(50);  // ↳ Initialisiert poor mit Reload(v)
        Check(poor.S.Terrain==null&&!poor.Busy&&!poor.OrderEarth(up).Ok,"zu wenig Geld beim Abschluss");  // ↳ Prüft „zu wenig Geld beim Abschluss“
        var retry=Reload(v);retry.Cancel();  // ↳ Initialisiert retry mit Reload(v)
        Check(retry.F.Money==32&&retry.S.Terrain==null,"Abbruch bei Erdarbeiten");  // ↳ Prüft „Abbruch bei Erdarbeiten“
        var w=Reload(v);  // ↳ Initialisiert w mit Reload(v)
        v.Advance(25);w.Advance(25);  // ↳ Rückt die Simulation um 25 vor
        Check(v.F.Money==12&&v.F.Log.Expense["Gartenerde"]==20&&w.F.Money==v.F.Money  // ↳ Prüft „keine Doppelbuchung“
            &&v.S.Terrain!.Stock()==2&&w.S.Terrain!.Nodes.SequenceEqual(v.S.Terrain.Nodes),"keine Doppelbuchung");  // ↳ Ergänzt die Argumente von Check
        Check(Math.Abs(v.Elevation(.2,.3)-.4)<1e-8,"Plateauhöhe");  // ↳ Prüft „Plateauhöhe“
        Cell low=new(-3,0),high=new(-2,0);  // ↳ Legt low, high vom Typ Cell an
        Check(v.Map.Distance(low,high)>1&&v.Map.Cost(low,high)>v.Map.Cost(high,low),"Strecke und Steigung");  // ↳ Prüft „Strecke und Steigung“
        Check(!v.CheckSite(new(0,"shed",new(-3,-1),0,0)).Ok&&!v.Order("hoe",high).Ok  // ↳ Prüft „Fundamentprüfung“
            &&v.InspectBeds([high]).Ready.Count==0&&!v.BuildLine("fence",[high]).Ok,"Fundamentprüfung");  // ↳ Ergänzt die Argumente von Check
        Check(w.BuildLine("path",[low,high]).Ok&&w.Map.Cost(low,high)<v.Map.Cost(low,high)  // ↳ Prüft „befestigter Hang und Bestandsschutz“
            &&!w.Survey(down).Ok,"befestigter Hang und Bestandsschutz");  // ↳ Ergänzt die Argumente von Check
        Reload(w);  // ↳ Lädt w neu
        var bed=Reload(v);  // ↳ Initialisiert bed mit Reload(v)
        Check(bed.Order("hoe",up.A).Ok,"Terrassenbeet");  // ↳ Prüft „Terrassenbeet“
        bed.Advance(10);bed=Reload(bed);  // ↳ Rückt die Simulation um 10 vor
        Check(bed.At(up.A)?.Kind=="bed"&&!bed.Survey(down).Ok,"Beet bleibt geschützt");  // ↳ Prüft „Beet bleibt geschützt“
        Corrupt(v,t=>t.S.Terrain!.Nodes=[1]);  // ↳ Ruft Corrupt auf
        Corrupt(v,t=>t.S.Terrain!.Nodes[0]=1);  // ↳ Ruft Corrupt auf
        Corrupt(v,t=>t.S.Terrain!.Nodes[36*73+36]=14);  // ↳ Ruft Corrupt auf
        Corrupt(v,t=>t.S.Terrain!.Imported=0);  // ↳ Ruft Corrupt auf
        Run(v,up with{Mode="reset",A=new(-3,-3),B=new(2,2)});  // ↳ Ruft Run auf
        Check(v.S.Terrain!.Stock()==50&&v.F.Money==12,"Vorrat ohne Erstattung");  // ↳ Prüft „Vorrat ohne Erstattung“
        Run(v,up);  // ↳ Ruft Run auf
        Check(v.F.Money==12&&v.S.Terrain.Stock()==2,"Wiederverwendung");  // ↳ Prüft „Wiederverwendung“
        Run(v,up with{Mode="smooth",A=new(-3,-3),B=new(2,2)});  // ↳ Ruft Run auf
        Run(v,up with{Mode="level",A=new(-4,-4),B=new(3,3)});  // ↳ Ruft Run auf
        Check(v.S.Terrain.Nodes.All(h=>h==0),"Einebnen auf Startpunkt");  // ↳ Prüft „Einebnen auf Startpunkt“
        Run(v,down);  // ↳ Ruft Run auf
        Check(v.S.Terrain.Stock()==98,"Grube und Aushub");  // ↳ Prüft „Grube und Aushub“
        Reload(v);  // ↳ Lädt v neu
        for(uint seed=1;seed<=12;seed++){  // ↳ Wiederholt den Schritt, solange seed<=12
            var land=Valley.Create(seed);land.F.Money=300;  // ↳ Initialisiert land mit Valley.Create(seed)
            var terrace=new EarthPlan("raise",new(-2,-2),new(1,1),2);  // ↳ Initialisiert terrace mit ein neues Objekt vom Typ EarthPlan
            Run(land,terrace);  // ↳ Ruft Run auf
            Check(land.Order("walk",land.Home.Door).Ok,"Bauplatz verlassen");land.Advance(30);  // ↳ Prüft „Bauplatz verlassen“
            Check(land.Build("shed",terrace.A).Ok&&Reload(land).F.Up["house"]==1,"Schuppen auf Terrasse");  // ↳ Prüft „Schuppen auf Terrasse“
        }  // ↳ Ende von Zählschleife
        var nursery=Valley.Create(263);nursery.F.Money=200;  // ↳ Initialisiert nursery mit Valley.Create(263)
        Run(nursery,new("raise",new(-2,-2),new(2,1)));  // ↳ Ruft Run auf
        Check(nursery.Order("walk",nursery.Home.Door).Ok,"Standort verlassen");nursery.Advance(30);  // ↳ Prüft „Standort verlassen“
        Check(nursery.Build("glass",new(-2,-2)).Ok,"Gewächshaus auf 20 cm Sockel");  // ↳ Prüft „Gewächshaus auf 20 cm Sockel“
        Check(nursery.Order("sow",new(0,0),"radish").Ok,"Aussaat im Glashaus");  // ↳ Prüft „Aussaat im Glashaus“
        nursery.Advance(30);  // ↳ Rückt die Simulation um 30 vor
        var plant=Reload(nursery).F.Tiles.Single();  // ↳ Initialisiert plant mit den eindeutigen Treffer aus Reload(nursery).F.Tiles
        Check(plant.Crop=="radish"&&plant.Age==1&&nursery.F.Seeds["radish"]==3,"Wachstumsvorsprung und Saatmenge");  // ↳ Prüft „Wachstumsvorsprung und Saatmenge“
        var catalogue=Bloom.Data.Book.Goods.Values.Where(g=>g.Days>0).ToArray();  // ↳ Initialisiert catalogue mit ein Array aus Bloom.Data.Book.Goods.Values.Where(g=>g…
        Check(catalogue.Length==8&&catalogue.All(c=>c.Name.Length>0&&c.Latin.Length>0&&c.Family.Length>0),"botanische Angaben");  // ↳ Prüft „botanische Angaben“
        Console.WriteLine("OK Gewächshaus · Terrassenbau, Saatmenge und Wachstumsvorsprung · acht Gartenkulturen mit Namen und Familie");  // ↳ Gibt "OK Gewächshaus · Terrassenbau,… aus
        // Compare both sides of the material account across varied cuts, slopes and reloads.
        var parcel=Valley.Create(263);parcel.F.Money=20000;  // ↳ Initialisiert parcel mit Valley.Create(263)
        var random=new Random(781);decimal booked=0;int accepted=0;  // ↳ Initialisiert random mit ein neues Objekt vom Typ Random
        string[] modes=["raise","lower","level","smooth","reset"];  // ↳ Initialisiert modes mit ["raise","lower","level","smooth","reset"]
        for(int i=0;i<180;i++){  // ↳ Wiederholt den Schritt, solange i<180
            Cell anchor=new(random.Next(-9,9),random.Next(-9,9));  // ↳ Initialisiert anchor mit eine neue Instanz mit (random.Next(-9,9),random.Next(-9,9))
            var p=new EarthPlan(modes[i%5],anchor,anchor.Offset(random.Next(4),random.Next(4)),2<<random.Next(3));  // ↳ Initialisiert p mit ein neues Objekt vom Typ EarthPlan
            var result=parcel.Survey(p);int before=parcel.S.Terrain?.Stock()??0;  // ↳ Initialisiert result mit parcel.Survey(p)
            if(!result.Ok){  // ↳ Führt den Zweig aus, wenn !result.Ok
                Check(!parcel.OrderEarth(p).Ok&&!parcel.Busy,"abgewiesener Auftrag");  // ↳ Prüft „abgewiesener Auftrag“
                continue;  // ↳ Wechselt zum nächsten Durchlauf
            }  // ↳ Ende von Bedingung !result.Ok
            Run(parcel,p);accepted++;booked+=result.Price;  // ↳ Ruft Run auf
            Check(parcel.F.Money==20000-booked&&parcel.S.Terrain!.Stock()==before+result.Cut+result.Supply-result.Fill&&  // ↳ Prüft „Vorschau, Buchung und Ausführung“
                parcel.S.Terrain.Nodes.SequenceEqual(result.Shape!.Nodes),"Vorschau, Buchung und Ausführung");  // ↳ Ruft SequenceEqual mit result.Shape!.Nodes auf
            parcel=Reload(parcel);  // ↳ Setzt parcel auf Reload(parcel)
        }  // ↳ Ende von Zählschleife
        Check(accepted>60,"zu wenige erfolgreiche Varianten");  // ↳ Prüft „zu wenige erfolgreiche Varianten“
        Console.WriteLine($"OK Erdbilanz · 180 Varianten · {accepted} ausgeführt und neu geladen · {180-accepted} abgelehnt · {booked} € abgerechnet");  // ↳ Gibt $"OK Erdbilanz · 180 Varianten ·… aus
        Console.WriteLine("OK Gelände · 12 Startwelten, Böschungen, 4,8 m³ Auftrag, 20 € Zukauf, Abbruch, Neustart, Steigung, Wege und Terrassenbau");  // ↳ Gibt "OK Gelände · 12 Startwelten,… aus
    }  // ↳ Ende von Run
}  // ↳ Ende von TerrainTests
