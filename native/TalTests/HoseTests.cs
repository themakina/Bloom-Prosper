using Bloom;  // ↳ Nutzt Euro, Ergebnisse und Begriffe des Kerns.
namespace Tal;  // ↳ Ordnet die Probe dem Tal zu.

// BP-042.09 · Schlauchwagen am Brunnen. Geprüft werden der Schlauchweg auf einer flachen Prüfkarte (neun Meter freier
// Weg erreichbar, elf Meter Umweg trotz drei Metern Luftlinie nicht, schräge Schritte nur mit freien Schultern), der Kauf
// einmal je Hof mit Anlagenbuch, die Reichweitenliste am echten Hof, ein Beet hinter dem Landhaus mit kurzer Luftlinie und
// zu langem Weg, das Gießen mit leerer Kanne im Vergleich mit und ohne Wagen (gleiches Wasser, gleiche Buchung, kürzerer
// Weg, gezählte Ersparnis), ein großes Beet mit drei Kannen am Schlauch samt Morgenrunde und Gartenrunde, Dauerfrost,
// Mira ohne Schlauch, Speichern mitten in der Füllung und falsche Speicherteile. Alle Höfe entstehen aus Seed 263.
public static class HoseTests  // ↳ Bündelt die Proben des Schlauchwagens.
{  // ↳ Beginn von HoseTests
    static void Check(bool ok,string detail){if(!ok)throw new InvalidOperationException("Schlauchwagen · "+detail);}  // ↳ Bricht mit der Kennung dieser Probe ab.
    static void Work(Valley v,Result r)  // ↳ Wartet, bis ein Auftrag erledigt ist.
    {  // ↳ Beginn von Work
        Check(r.Ok,r.Message);  // ↳ Der Auftrag muss angenommen sein.
        for(int i=0;v.Busy;i++){Check(i<40000,"Auftrag endet nicht · "+v.Message);v.Advance(.05/Valley.ClockRate);}  // ↳ Jede Spielminute in zwanzig Schritten.
    }  // ↳ Ende von Work
    static Valley Reload(Valley v)=>FarmFixtures.CheckedReload(v,Check);  // ↳ Vergleicht die Speicherbytes nach dem Laden.
    static string M(double metres)=>Measures.Show(Decimals.From(Math.Round(metres,1)),Unit.Metre);  // ↳ Meter mit einer Nachkommastelle.
    // Gehmeter eines Wegs, wie die Figur ihn läuft.
    static double Walk(Valley v,Cell from,Cell to)  // ↳ Summe der Schritte der Wegsuche.
    {  // ↳ Beginn von Walk
        var road=v.Map.Find(from,to);Check(road!=null,$"Weg von {from} nach {to}");  // ↳ Der Weg muss bestehen.
        double metres=0;var at=from;  // ↳ Beginnt am Startfeld.
        foreach(var cell in road!){metres+=v.Map.Distance(at,cell);at=cell;}  // ↳ Addiert jeden Schritt.
        return metres;  // ↳ Gelaufene Meter.
    }  // ↳ Ende von Walk
    // Gießt ein Beet mit leerer Kanne und meldet gelaufene Meter, verstrichene Spielminuten und gegossene Liter.
    static (double Metres,double Minutes,decimal Litres) Pour(Valley v,Site bed)  // ↳ Echte Wege und echte Arbeitszeit.
    {  // ↳ Beginn von Pour
        double metres=v.S.Distance,minutes=v.F.Minutes;decimal total=v.S.Water.Total;  // ↳ Stand vor dem Auftrag.
        Work(v,v.Order("water",bed.At));  // ↳ Gießt bis zum Bedarf.
        return (v.S.Distance-metres,v.F.Minutes-minutes,v.S.Water.Total-total);  // ↳ Unterschied nach dem Auftrag.
    }  // ↳ Ende von Pour

    public static void Run()  // ↳ Führt alle Proben aus und meldet das Ergebnis.
    {  // ↳ Beginn von Run
        // Schlauchweg auf einer flachen Prüfkarte: Alles ist gesperrt bis auf zwei schmale Gänge vom Anschluss (0,0) aus.
        // Gang A führt neun Meter geradeaus. Gang B führt um eine Ecke zu einem Feld, das nur drei Meter Luftlinie entfernt
        // liegt, aber elf Meter Schlauch braucht. In einem Gang ohne Schultern sind keine schrägen Abkürzungen möglich.
        var corridor=new HashSet<Cell>();  // ↳ Freie Felder.
        for(int x=0;x<=9;x++)corridor.Add(new(x,0));  // ↳ Gang A bis (9,0).
        foreach(var c in new Cell[]{new(0,-1),new(0,-2),new(0,-3),new(0,-4),new(-1,-4),new(-2,-4),new(-3,-4),new(-3,-3),new(-3,-2),new(-3,-1),new(-3,0)})  // ↳ Gang B mit zwei Ecken.
            corridor.Add(c);  // ↳ Elf Schritte bis (-3,0).
        var blocked=new List<Cell>();  // ↳ Alle übrigen Felder sind Wand.
        for(int x=-Cell.Half;x<Cell.Half;x++)for(int z=-Cell.Half;z<Cell.Half;z++)if(!corridor.Contains(new(x,z)))blocked.Add(new(x,z));  // ↳ Sperrt den Rest.
        var test=Valley.HoseField(new WayMap(blocked,[]),new(0,0));  // ↳ Schlauchkarte der Prüfkarte.
        double straight=test[new Cell(9,0).Index],detour=test[new Cell(-3,0).Index];  // ↳ Neun Meter frei, elf Meter Umweg.
        Check(straight==9&&HoseCart.Within(straight)&&detour==11&&!HoseCart.Within(detour)&&HoseCart.Within(10)&&!HoseCart.Within(10.01)&&!HoseCart.Within(null),  // ↳ Grenze bei zehn Metern.
            $"Gänge {straight} m und {detour} m");  // ↳ Nennt die Längen.
        var open=Valley.HoseField(new WayMap([],[]),new(0,0));  // ↳ Freie Fläche.
        Check(Math.Abs(open[new Cell(3,3).Index]-3*Math.Sqrt(2))<1e-9&&open[new Cell(10,0).Index]==10&&open[new Cell(-7,4).Index]==4*Math.Sqrt(2)+3,  // ↳ Schräg und gerade wie beim Gehen.
            "Freie Fläche");  // ↳ Diagonalen kosten Wurzel zwei.
        var post=Valley.HoseField(new WayMap([new Cell(1,0)],[]),new(0,0));  // ↳ Ein Pfosten rechts neben dem Anschluss.
        Check(post[new Cell(1,1).Index]==2&&post[new Cell(2,0).Index]==4&&post[new Cell(-1,1).Index]==Math.Sqrt(2)&&double.IsInfinity(post[new Cell(1,0).Index]),  // ↳ Schulter und Pfosten.
            "Pfosten");  // ↳ Neben dem Pfosten kein schräger Schritt, er wird außen umgangen.

        // Hof aus Seed 263: Brunnen bei (1,-7) mit Zapfplatz (2,-5). Ohne Wagen erreicht der Schlauch nichts.
        var v=Valley.Create(263);v.F.Money=500;  // ↳ Hof mit Geld für Beete und Wagen.
        Check(v.Well.Door==new Cell(2,-5)&&v.S.Hose==null,"Brunnen und Hof ohne Wagen");  // ↳ Die Plätze unten setzen diese Lage voraus.
        Work(v,v.Order("hoe",new(-5,-1)));Work(v,v.Order("hoe",new(2,8)));Work(v,v.Order("hoe",new(-3,-12)));  // ↳ Nahes, fernes und verdecktes Beet.
        Work(v,v.PrepareBeds([new(5,-2),new(9,-2),new(9,2),new(5,2)],PlotStyle.Polygon));  // ↳ Großes Beet östlich des Brunnens.
        var near=v.At(new(-5,-1))!;var far=v.At(new(2,8))!;var hidden=v.At(new(-3,-12))!;var large=v.At(new(5,-2))!;  // ↳ Die vier Beete.
        Check(large.Area>=12&&large.Id!=near.Id,$"Großes Beet mit {large.Area} m²");  // ↳ Mehr als eine Kanne Bedarf.
        for(int i=0;i<3;i++)Work(v,v.Buy("radish"));  // ↳ Saat für sieben Portionen.
        foreach(var b in new[]{near,far,hidden,large})Work(v,v.Order("sow",b.At,"radish"));  // ↳ Alle bepflanzt.
        double nearM=v.HoseMetres(near.Door)!.Value,farM=v.HoseMetres(far.Door)!.Value,hiddenM=v.HoseMetres(hidden.Door)!.Value,largeM=v.HoseMetres(large.Door)!.Value;  // ↳ Schlauchwege.
        double hiddenAir=Math.Sqrt(Math.Pow(hidden.Door.X-v.Well.Door.X,2)+Math.Pow(hidden.Door.Z-v.Well.Door.Z,2));  // ↳ Luftlinie zum verdeckten Beet.
        Check(HoseCart.Within(nearM)&&HoseCart.Within(largeM)&&!HoseCart.Within(farM)&&!HoseCart.Within(hiddenM)&&hiddenAir<HoseCart.Length,  // ↳ Zwei in Reichweite, zwei nicht.
            $"Schlauchwege {M(nearM)}, {M(largeM)}, {M(farM)}, verdeckt {M(hiddenM)} bei {M(hiddenAir)} Luftlinie");  // ↳ Nennt die Längen.
        Check(!v.HoseReaches(near.Door)&&v.HoseBeds().All(b=>!b.Reached),"Ohne Wagen erreicht der Schlauch kein Beet");  // ↳ Erst der Kauf zählt.

        // Kauf: einmal je Hof für 39 €, Buchung als Ausrüstung im Anlagenbuch, die Liste nennt erreichbare Beete zuerst.
        var offer=v.HoseOffer();decimal money=v.F.Money;  // ↳ Angebot und Kasse.
        Check(offer.Ok&&offer.Cost==HoseCart.Price,"Angebot "+offer.Reason);  // ↳ Kauf möglich.
        var bought=v.BuyHose(offer);  // ↳ Kauf.
        Check(bought.Ok&&v.F.Money==money-HoseCart.Price&&v.S.Hose is {Taps:0} h&&h.Since==v.F.Day&&  // ↳ Geld und Speicherteil.
            v.F.Log.Expense.GetValueOrDefault("Ausrüstung")>=HoseCart.Price,"Kauf · "+bought.Message);  // ↳ Buchung über das Hauptbuch.
        Check(!v.HoseOffer().Ok&&!v.BuyHose(v.HoseOffer()).Ok&&v.F.Money==money-HoseCart.Price,"Nur ein Wagen");  // ↳ Zweiter Kauf gesperrt.
        var poor=Valley.Create(263);poor.F.Money=10;  // ↳ Hof mit zu wenig Geld.
        Check(!poor.HoseOffer().Ok&&poor.HoseOffer().Reason.Contains("fehlen"),"Zu wenig Geld");  // ↳ Nennt den fehlenden Betrag.
        var list=v.HoseBeds();  // ↳ Reichweitenliste.
        Check(list.Count(b=>b.Reached)==2&&list[0].Reached&&list[1].Reached&&!list[2].Reached&&list.Any(b=>b.Id==hidden.Id&&!b.Reached),"Reichweitenliste");  // ↳ Zwei vorne, verdecktes Beet hinten.

        // Gießen mit leerer Kanne, einmal ohne und einmal mit Wagen, sonst gleicher Hof. Mit Wagen geht die Figur direkt
        // zum Beet und füllt dort aus dem Schlauch. Wasser, Buchung und Feuchte bleiben gleich, der Weg wird kürzer.
        foreach(var b in new[]{near,far,large})v.F.Find(b.Id)!.Soil.SetMoisture(20);  // ↳ Trockene Beete.
        v.S.Water.Can=0;  // ↳ Leere Kanne vor dem Gießen.
        var without=Reload(v);without.S.Hose=null;without=Reload(without);  // ↳ Derselbe Hof ohne Wagen.
        var start=v.Player.At;  // ↳ Gemeinsamer Startpunkt.
        var a=Pour(without,near);var b2=Pour(v,near);  // ↳ Beide gießen das nahe Beet.
        double viaWell=Walk(v,start,v.Well.Door)+Walk(v,v.Well.Door,near.Door),direct=Walk(v,start,near.Door);  // ↳ Erwartete Wege.
        Check(Math.Abs(a.Metres-viaWell)<1e-6&&Math.Abs(b2.Metres-direct)<1e-6&&b2.Metres<a.Metres&&b2.Minutes<a.Minutes,  // ↳ Kürzerer Weg, weniger Zeit.
            $"Wege {M(a.Metres)} über den Brunnen und {M(b2.Metres)} mit Schlauch");  // ↳ Nennt beide Wege.
        Check(a.Litres==b2.Litres&&a.Litres>0&&without.S.Water.Well==v.S.Water.Well&&without.S.Water.Can==v.S.Water.Can&&  // ↳ Gleiches Wasser aus demselben Brunnen.
            without.F.Find(near.Id)!.Soil.ExactMoisture==v.F.Find(near.Id)!.Soil.ExactMoisture,"Gleiche Wassermenge und Feuchte");  // ↳ Gleiche Wirkung am Beet.
        Check(v.S.Hose!.Taps==1&&Math.Abs(v.S.Hose.Saved-(a.Metres-b2.Metres))<1e-6,$"Ersparnis {M(v.S.Hose.Saved)} bei {v.S.Hose.Taps} Füllung");  // ↳ Gezählte Ersparnis stimmt.
        double savedNear=v.S.Hose.Saved;  // ↳ Für die Meldung.

        // Fernes Beet: Der Schlauch reicht nicht, die Figur geht zum Brunnen. Zähler bleiben.
        v.S.Water.Can=0;var farStart=v.Player.At;  // ↳ Wieder leere Kanne.
        var f=Pour(v,far);  // ↳ Gießt das ferne Beet.
        Check(Math.Abs(f.Metres-(Walk(v,farStart,v.Well.Door)+Walk(v,v.Well.Door,far.Door)))<1e-6&&v.S.Hose.Taps==1&&v.S.Hose.Saved==savedNear,  // ↳ Weg über den Brunnen.
            "Fernes Beet über den Brunnen");  // ↳ Keine Füllung am Schlauch.

        // Großes Beet mit drei Kannen: Jede Füllung geschieht am Beet. Gartenrunde und Morgenrunde rechnen genauso.
        v.S.Water.Can=0;  // ↳ Leere Kanne.
        var run=GardenRun.Preview(v,[new("water",large.Door,large.Id)])!;  // ↳ Vorschau der Gartenrunde, die Prüfung darunter fängt null ab.
        Check(run is {Count:1}&&run[0].Refills>=2&&run[0].Hosed==run[0].Refills&&run[0].Detour==0,"Gartenrunde mit Schlauch");  // ↳ Alle Füllungen am Schlauch.
        var round=v.PlanMorning(new(CareWater.Auffüllen),[large.Id]);  // ↳ Morgenrunde nur für das große Beet.
        Check(round.Block==""&&round.Refill>=2&&round.Hosed==round.Refill,"Morgenrunde mit Schlauch · "+round.Block);  // ↳ Dieselbe Zählung.
        var largeStart=v.Player.At;int taps=v.S.Hose.Taps;double before=v.S.Distance,minutes=v.F.Minutes;  // ↳ Stand vor dem Gießen.
        Work(v,v.Order("water",large.At));  // ↳ Gießt mit mehreren Kannen.
        int fills=v.S.Hose.Taps-taps;  // ↳ Füllungen am Schlauch.
        Check(fills==run[0].Refills&&Math.Abs(v.S.Distance-before-Walk(v,largeStart,large.Door))<1e-6&&Math.Abs(run[0].Metres-(v.S.Distance-before))<1e-6&&  // ↳ Nur der Weg zum Beet.
            Math.Abs(run[0].Minutes-(v.F.Minutes-minutes))<.5,$"Drei Kannen am Beet · {fills} Füllungen, Vorschau {run[0].Minutes:0.0} min, Arbeit {v.F.Minutes-minutes:0.0} min");  // ↳ Vorschau trifft die Arbeit.

        // Speichern mitten in der Füllung am Beet: Der Füllauftrag mit Ziel am Beet lädt und wird fortgesetzt.
        v.F.Find(near.Id)!.Soil.SetMoisture(20);v.S.Water.Can=0;  // ↳ Neuer Bedarf, leere Kanne.
        Check(v.Order("water",near.At).Ok,"Zweiter Auftrag");  // ↳ Gießt das nahe Beet erneut.
        for(int i=0;i<4000&&v.Player.Jobs[0].Tool!="fill";i++)v.Advance(.05/Valley.ClockRate);  // ↳ Bis der Haken den Füllauftrag einreiht.
        Check(v.Player.Jobs[0] is {Tool:"fill"} tap&&tap.Goal==near.Door&&tap.Id==v.Well.Id,"Füllauftrag am Beet");  // ↳ Ziel am Beeteingang.
        Check(GardenRun.Begin(v) is {} pending&&pending.Stops[0].Hosed==1&&pending.Stops[0].Detour==0,"Gartenrunde mit eingereihter Füllung am Beet");  // ↳ Kein Umweg über den Brunnen.
        v=Reload(v);  // ↳ Speichern und Laden mit offenem Füllauftrag.
        Work(v,Result.Yes(""));  // ↳ Die Arbeit läuft nach dem Laden weiter.
        Check(v.S.Water.Need(v.F.Find(near.Id)!)==0&&v.S.Hose!.Taps==taps+fills+1,"Fortsetzung nach dem Laden");  // ↳ Beet versorgt, genau eine weitere Füllung.

        // Mira und Angestellte gehen weiter zum Brunnen: Der Haken gilt nur für die eigene Figur.
        var order=new TaskOrder("water",near.Door,near.Id);  // ↳ Derselbe Gießauftrag.
        Check(v.HoseServes(v.Player,order)&&!v.HoseServes(v.Helper,order)&&v.HoseDoor(v.Helper,order)==null,"Nur die eigene Figur");  // ↳ Mira ohne Schlauch.
        Check(!v.HoseServes(v.Player,new TaskOrder("water",far.Door,far.Id))&&!v.HoseServes(v.Player,new TaskOrder("roots",near.Door,near.Id)),"Nur Beete in Reichweite");  // ↳ Kein Baumgießen.

        // Gegenproben: Ein Füllauftrag am Beet ohne Wagen, ohne folgendes Gießen oder an einem fremden Ziel wird abgelehnt.
        int spoiled=0;  // ↳ Zählt abgelehnte Fälle.
        foreach(var (name,spoil) in new (string,Action<Valley>)[]{  // ↳ Je ein falscher Wert.
            ("Kauf in der Zukunft",x=>x.S.Hose!.Since=x.F.Day+1),("negative Füllungen",x=>x.S.Hose!.Taps=-1),("unendliche Ersparnis",x=>x.S.Hose!.Saved=double.PositiveInfinity),  // ↳ Speicherteil.
            ("Füllung am Beet ohne Wagen",x=>{x.Player.Jobs.Add(new("fill",near.Door,x.Well.Id));x.Player.Jobs.Add(new("water",near.Door,near.Id));x.S.Hose=null;}),  // ↳ Ohne Wagen nur am Brunnen.
            ("Füllung am Beet ohne Gießen",x=>x.Player.Jobs.Add(new("fill",near.Door,x.Well.Id))),  // ↳ Danach muss gegossen werden.
            ("Füllung an einem anderen Beet",x=>{x.Player.Jobs.Add(new("fill",far.Door,x.Well.Id));x.Player.Jobs.Add(new("water",near.Door,near.Id));})}){  // ↳ Gleicher Eingang verlangt.
            var copy=FarmFixtures.Reload(v);  // ↳ Eine unabhängige Kopie.
            copy.F.Find(near.Id)!.Soil.SetMoisture(20);  // ↳ Gießen wäre fachlich möglich.
            spoil(copy);  // ↳ Verdirbt den Speicherteil.
            bool refused=false;  // ↳ Ob das Laden scheitert.
            try{ValleyStore.Decode(ValleyStore.Encode(copy));}catch(InvalidDataException){refused=true;}  // ↳ Speichern oder Laden muss ablehnen.
            Check(refused,"Gegenprobe "+name);  // ↳ Die Prüfung erkennt den Fehler.
            spoiled++;  // ↳ Ein Fall mehr.
        }  // ↳ Ende der Gegenproben
        var valid=FarmFixtures.Reload(v);valid.F.Find(near.Id)!.Soil.SetMoisture(20);  // ↳ Gültige Folge zum Vergleich.
        valid.Player.Jobs.Add(new("fill",near.Door,valid.Well.Id));valid.Player.Jobs.Add(new("water",near.Door,near.Id));  // ↳ Füllen am Beet, dann Gießen.
        Check(ValleyStore.Decode(ValleyStore.Encode(valid)).Player.Jobs.Count==2,"Gültige Füllung am Beet lädt");  // ↳ Die Gegenprobe prüft nur die Fehler.
        Check(FarmFixtures.Reload(Valley.Create(9)).S.Hose==null,"Hof ohne Wagen lädt ohne Speicherteil");  // ↳ Ältere Höfe bleiben unverändert.

        // Dauerfrost: Am ersten Tag mit höchstens 0 °C ist der Schlauch eingefroren, die Liste zeigt kein Beet in Reichweite.
        var winter=FarmFixtures.Reload(v);int frostDay=0;  // ↳ Eigene Kopie für den Winter.
        for(int i=0;i<200&&frostDay==0;i++){Check(winter.Finish().Ok,"Tagesabschluss");if(winter.HeatToday<=0)frostDay=winter.F.Day;}  // ↳ Echte Tageswechsel bis zum Dauerfrost.
        Check(frostDay>0&&winter.HoseFrozen&&!winter.HoseReaches(near.Door)&&winter.HoseBeds().All(b=>!b.Reached)&&!winter.HoseServes(winter.Player,order),$"Dauerfrost am Tag {frostDay}");  // ↳ Eingefrorener Schlauch.

        Console.WriteLine($"OK SCHLAUCHWAGEN · {HoseCart.Length} m Schlauch: {M(straight)} freier Weg erreichbar, {M(detour)} Umweg bei 3 m Luftlinie nicht, schräg nur mit freien Schultern · "+  // ↳ Meldet das Ergebnis.
            $"Kauf einmal für {Euro.Show(HoseCart.Price)} im Anlagenbuch · am Hof {M(nearM)} und {M(largeM)} erreichbar, {M(farM)} und hinter dem Landhaus {M(hiddenM)} bei {M(hiddenAir)} Luftlinie nicht · "+  // ↳ Reichweite am Hof.
            $"leere Kanne {M(b2.Metres)} statt {M(a.Metres)} mit gleichem Wasser, {M(savedNear)} gespart · großes Beet mit {fills} Füllungen am Beet wie in Garten- und Morgenrunde · "+  // ↳ Gießen.
            $"Speichern mitten in der Füllung, Mira ohne Schlauch, Dauerfrost am Tag {frostDay} · {spoiled} falsche Speicherteile abgelehnt");  // ↳ Grenzen und Speicherstand.
    }  // ↳ Ende von Run
}  // ↳ Ende von HoseTests
