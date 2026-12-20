using static Tal.FarmFixtures;  // ↳ Verwendet die gemeinsamen Hofproben für Spielstände.
using Tal;  // ↳ Importiert Tal
using Bloom;  // ↳ Importiert Bloom

static class ClockTests  // ↳ Definiert die Klasse ClockTests
{  // ↳ Beginn von ClockTests
    static void Check(bool ok,string detail){if(!ok)throw new InvalidOperationException("Zeit · "+detail);}  // ↳ Definiert die Aktion Check
    static void Do(Result r)=>Check(r.Ok,r.Message);  // ↳ Do liefert Check(r.Ok,r.Message)
    // Simulated seconds for a span of game minutes. The probes count in game time, independent of the day length.
    static double Sec(double minutes)=>minutes/Valley.ClockRate;  // ↳ Sec liefert minutes/Valley.ClockRate
    static void Work(Valley v,Result r){  // ↳ Definiert die Aktion Work
        Do(r);  // ↳ Ruft Do mit r auf
        for(int i=0;i<2000&&v.Busy;i++)v.Advance(.1);  // ↳ Wiederholt den Schritt, solange i<2000&&v.Busy
        Check(!v.Busy,"Arbeit unvollständig");  // ↳ Prüft „Arbeit unvollständig“
    }  // ↳ Ende von Work
    static void Invalid(Valley v,Action<Valley> damage){  // ↳ Definiert die Aktion Invalid
        var copy=Reload(v);damage(copy);  // ↳ Initialisiert copy mit Reload(v)
        try{ValleyStore.Encode(copy);}catch(InvalidDataException){return;}  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
        throw new Exception("Ungültige Weckzeit oder Körperwerte gespeichert");  // ↳ Lehnt die Eingabe mit Exception ab
    }  // ↳ Ende von Invalid
    static Valley Harvest()=>ValleyStore.Decode(File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory,"Fixtures","Ernte0207.bloomtal")));  // ↳ Harvest liefert ValleyStore.Decode(File.ReadAllBytes(Path…
    public static void LateShiftSale(){  // ↳ Die Lohnverteilung muss auch bei einem tatsächlichen Verkauf nach Mitternacht stimmen.
        foreach(bool earlier in new[]{false,true}){  // ↳ Einmal ist es der erste Verkauf, einmal schon der zweite der Schicht.
            var v=Harvest();var item=v.S.Lots.Single();var extra=item.K=="apple"?"carrot":"apple";  // ↳ Derselbe alte Erntehof wie beim Preisvergleich.
            v.F.Money+=100;decimal start=v.F.Money;int day=v.F.Day;Do(v.Hire());  // ↳ Genug Geld für eine zweite unabhängige Schicht bereitstellen.
            decimal first=0;if(earlier){  // ↳ Eine andere Ware wurde vor der Nacht übergeben.
                Stock(v,extra,2);var trade=v.Offer(v.Market.Id,extra,1,2,true)!;  // ↳ Zwei Stück für einen genau nachprüfbaren Anteil.
                Check(trade.Units==2,"Früheres Angebot");Work(v,v.Ship(trade));first=trade.Price;  // ↳ Den echten Weg einschließlich Übergabe beenden.
                Check(v.ProductResultOf(extra,1)!.Wage==Valley.ShiftCost,"Vorläufiger Lohn der ersten Ware");  // ↳ Hier ist noch die gesamte Schicht zugeordnet.
            }  // ↳ Ende des vorbereitenden Verkaufs.
            v.F.Minutes=1439;var sale=v.Offer(v.Market.Id,item.K,item.Q,1,true)!;Do(v.Ship(sale));v.Advance(Sec(1));  // ↳ Die zweite Übergabe findet sicher erst morgen statt.
            v=Reload(v);Check(v.F.Day==day+1&&v.Selling&&!v.Hire().Ok,"Keine zweite Buchung unterwegs");  // ↳ Die eindatierte Schicht muss nach dem Laden erhalten bleiben.
            v.Advance(Sec(200));v=Reload(v);decimal share=earlier?6m:18m;  // ↳ Zwei Stück vor der Nacht und eines danach ergeben sechs Euro je Stück.
            Check(v.ProductResultOf(item.K,1) is {Wage:0} today&&today.Revenue==sale.Price&&v.ProductResultOf(item.K,2)!.Wage==share,"Umsatz heute, Verkaufslohn am Vortag");  // ↳ Die Zahlung gehört erst zum tatsächlichen Verkauf.
            Check(!earlier||v.ProductResultOf(extra,2)!.Wage==12m,"Abgeschlossenen Lohn neu aufteilen");  // ↳ Der erste Anteil darf nicht einfach bestehen bleiben.
            Check(v.Earnings(2) is {IdleLabour:0,Wage:18m}&&v.F.Money==start-18m+first+sale.Price,"Eine Schicht trotz Tageswechsel");  // ↳ Die Zuordnung bewegt kein Geld.
            Do(v.Hire());v=Reload(v);Check(v.Earnings(1) is {IdleLabour:18m,Wage:0}&&v.ProductResultOf(item.K,1)!.Wage==0,"Neue Schicht finanziert keinen alten Weg");  // ↳ Die zweite Schicht ist noch nicht für einen Verkauf eingesetzt.
            Do(v.Finish());v=Reload(v);Check(v.Earnings(3) is {IdleLabour:18m,Wage:18m}&&v.ProductResultOf(item.K,3)!.Wage==share&&v.F.Money==start-36m+first+sale.Price,"Kein erneuter Lohn nach der Nacht");  // ↳ Auch der nächste Tagesabschluss darf nichts doppelt zuordnen.
        }  // ↳ Beide Abläufe mit und ohne Vorverkauf abschließen.
        Console.WriteLine("OK NACHTVERKAUF · Mira, Lohn am Vortag, Erlös nach Mitternacht, 12 + 6 Euro und neue Schicht getrennt");  // ↳ Prüft die Auswirkung auf die sichtbare Betriebsrechnung.
    }  // ↳ Ende der Gegenprobe für eine nächtliche Übergabe.
    static void TradeAtMidnight(bool staff){  // ↳ Definiert die Aktion TradeAtMidnight
        var v=Harvest();  // ↳ Initialisiert v mit Harvest()
        if(staff)Do(v.Hire());  // ↳ Ruft Do mit v.Hire() auf, falls staff
        decimal before=v.F.Money;  // ↳ Initialisiert before mit v.F.Money
        v.F.Minutes=1439;  // ↳ Setzt v.F.Minutes auf 1439
        var item=v.S.Lots.Single();  // ↳ Initialisiert item mit den eindeutigen Treffer aus v.S.Lots
        var offer=v.Offer(v.Market.Id,item.K,item.Q,1,staff)!;  // ↳ Initialisiert offer mit v.Offer(v.Market.Id,item.K,item.Q,1,staff…
        Do(v.Ship(offer));v.Advance(Sec(1));  // ↳ Ruft Do mit v.Ship(offer) auf
        Check(v.F.Minutes==0&&v.Selling&&v.F.Money==before&&!v.Shift,"Wechsel im Marktauftrag");  // ↳ Prüft „Wechsel im Marktauftrag“
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        Check(!staff||!v.Hire().Ok,"Keine Überschreibung der laufenden Schicht");  // ↳ Prüft „Keine Überschreibung der laufenden Schicht“
        v.Advance(Sec(200));v=Reload(v);  // ↳ Rückt die Simulation um Sec(200) vor
        Check(!v.Selling&&v.F.Money==before+offer.Price&&v.F.Log.Gain==offer.Price&&v.Stock==0&&v.S.Trips==0,"Preis und Kasse über Mitternacht");  // ↳ Prüft „Preis und Kasse über Mitternacht“
    }  // ↳ Ende von TradeAtMidnight
    public static void Run(){  // ↳ Definiert die Aktion Run
        var v=Valley.Create(263);  // ↳ Initialisiert v mit Valley.Create(263)
        v.F.Minutes=1439;  // ↳ Setzt v.F.Minutes auf 1439
        v.Advance(Sec(.9));  // ↳ Rückt die Simulation um Sec(.9) vor
        Check(v.F.Day==1&&v.F.Minutes<1440,"Vor Mitternacht");  // ↳ Prüft „Vor Mitternacht“
        v=Reload(v);v.Advance(Sec(.1));  // ↳ Setzt v auf Reload(v)
        Check(v.F.Day==2&&v.F.Minutes==0&&v.F.Reports.Count==1,"23:59 auf 00:00");  // ↳ Prüft „23:59 auf 00:00“
        v.Advance(Sec(2881.5));v=Reload(v);  // ↳ Rückt die Simulation um Sec(2881.5) vor
        Check(v.F.Day==4&&Math.Abs(v.F.Minutes-1.5)<.00001&&v.F.Reports.Count==3,"Mehrere Tagesgrenzen und Übertrag");  // ↳ Prüft „Mehrere Tagesgrenzen und Übertrag“
        Check(!v.StartRest(4,0).Ok&&!v.StartRest(5,1440).Ok&&!v.StartRest(6,0).Ok&&!v.StartRest(4,1).Ok,"Weckzeitgrenzen");  // ↳ Prüft „Weckzeitgrenzen“
        var snap=ValleyStore.Encode(v);  // ↳ Initialisiert snap mit ValleyStore.Encode(v)
        var nap=v.PlanRest(4,90)!;  // ↳ Initialisiert nap mit v.PlanRest(4,90)!
        Check(nap.Walk==0&&snap.SequenceEqual(ValleyStore.Encode(v)),"Vorschau unverbindlich");  // ↳ Prüft „Vorschau unverbindlich“
        Do(v.StartRest(4,90));v.Advance(Sec(800));  // ↳ Ruft Do mit v.StartRest(4,90) auf
        Check(v.F.Day==4&&v.F.Minutes==90&&v.F.Reports.Count==3&&v.S.Body.Fatigue<100,"Mittagsruhe ohne Wachstum");  // ↳ Prüft „Mittagsruhe ohne Wachstum“
        v=Valley.Create(263,"Karl",true);  // ↳ Setzt v auf Valley.Create(263,"Karl",true)
        v.Advance(Sec(540)); // 16:00  // ↳ Rückt die Simulation um Sec(540) vor
        var before=v.S.Body;  // ↳ Initialisiert before mit v.S.Body
        var plan=v.PlanRest(2,395)!;  // ↳ Initialisiert plan mit v.PlanRest(2,395)!
        Do(v.StartRest(2,395));  // ↳ Ruft Do mit v.StartRest(2,395) auf
        Check(!v.Finish().Ok&&!v.Order("hoe",new(0,0)).Ok&&!v.Refresh("meal").Ok,"Keine Doppelarbeit");  // ↳ Prüft „Keine Doppelarbeit“
        Invalid(v,x=>x.Player.Jobs[0]=x.Player.Jobs[0] with{WakeDay=3});  // ↳ Ruft Invalid auf
        Invalid(v,x=>x.S.Body=new(120,12,25));  // ↳ Ruft Invalid auf
        v.Advance(Sec(480));v=Reload(v);  // ↳ Rückt die Simulation um Sec(480) vor
        Check(v.F.Minutes==0&&v.Sleeping&&v.F.Day==2&&v.F.Reports.Count==1,"Gespeicherte Nacht");  // ↳ Prüft „Gespeicherte Nacht“
        v.Advance(Sec(600));v=Reload(v);  // ↳ Rückt die Simulation um Sec(600) vor
        Check(!v.Resting&&v.F.Minutes==395&&v.F.Reports.Count==1&&v.S.Body.Thirst>before.Thirst&&  // ↳ Prüft „06:35 mit Erholung, Hunger und Durst“
            v.S.Body.Hunger>before.Hunger&&v.S.Body.Fatigue<before.Fatigue&&Math.Abs(plan.AtWake.Thirst-v.S.Body.Thirst)<.01,"06:35 mit Erholung, Hunger und Durst");  // ↳ Verknüpft die Teilausdrücke mit >
        Do(v.Refresh("meal"));v.Cancel();Check(v.F.Money==32,"Keine Berechnung bei Abbruch");  // ↳ Ruft Do mit v.Refresh("meal") auf
        Work(v,v.Refresh("meal"));Check(v.F.Money==29&&v.F.Log.Cost==3&&v.S.Body.Hunger<1,"Bezahlte Portion");  // ↳ Ruft Work auf
        decimal water=v.S.Water.Well;double thirst=v.S.Body.Thirst;  // ↳ Initialisiert water mit v.S.Water.Well
        Work(v,v.Refresh("drink"));Check(v.S.Water.Well==water-1&&v.S.Water.Total==1&&v.S.Body.Thirst<=thirst-55,"Brunnenverbrauch");  // ↳ Ruft Work auf
        Do(v.StartRest(2,850));v.Advance(.3);v=Reload(v);  // ↳ Ruft Do mit v.StartRest(2,850) auf
        Check(v.Resting&&!v.Sleeping,"Unterwegs zum Haus");Do(v.Wake());  // ↳ Prüft „Unterwegs zum Haus“
        Check(!v.Resting&&v.F.Minutes<850,"Abbruch ohne Zeitsprung");  // ↳ Prüft „Abbruch ohne Zeitsprung“
        v=Harvest();v.Advance(Sec(200));  // ↳ Setzt v auf Harvest()
        Do(v.Refresh("snack"));v=Reload(v);  // ↳ Ruft Do mit v.Refresh("snack") auf
        Check(v.AvailableStock("radish",v.S.Lots.Single().Q)==1,"Reserviert bis zum Essen");  // ↳ Prüft „Reserviert bis zum Essen“
        v.Advance(Sec(140));v=Reload(v);  // ↳ Rückt die Simulation um Sec(140) vor
        Check(v.Stock==0&&v.F.Money==32&&v.S.Body.Hunger<9,"Eine eigene Portion");  // ↳ Prüft „Eine eigene Portion“
        Console.WriteLine("OK Ruhezeit · Tagesgrenze, 06:35, Mittagsschlaf, Körperwerte, Essen, Trinken, Abbruch und Neustart");  // ↳ Gibt "OK Ruhezeit · Tagesgrenze,… aus

        v=Valley.Create(263);  // ↳ Setzt v auf Valley.Create(263)
        var bed=new Cell(0,0);  // ↳ Initialisiert bed mit ein neues Objekt vom Typ Cell
        Work(v,v.Order("hoe",bed));Work(v,v.Order("sow",bed,"radish"));Work(v,v.Order("water",bed));  // ↳ Ruft Work auf
        v.F.Forecast="rain";Do(v.StartRest(2,0));v.Advance(Sec(1800));v=Reload(v);  // ↳ Setzt v.F.Forecast auf "rain"
        Check(!v.Resting&&v.F.Day==2&&v.F.Minutes==0&&v.F.Tiles.Single().Age==1&&  // ↳ Prüft „Wachstum und Wetter im Schlaf“
              v.F.Weather=="rain"&&v.F.Tiles.Single().Soil.Moisture==100,"Wachstum und Wetter im Schlaf");  // ↳ Verknüpft die Teilausdrücke mit ==
        Do(v.StartRest(3,365));v.Advance(Sec(2600));  // ↳ Ruft Do mit v.StartRest(3,365) auf
        Check(v.F.Tiles.Single().Ready&&v.F.Reports.Count==2&&v.F.Minutes==365,"Ernte nach zwei Nächten");  // ↳ Prüft „Ernte nach zwei Nächten“
        v=Valley.Create(263);v.F.Minutes=1439;Do(v.Order("hoe",bed));v.Advance(Sec(1));v=Reload(v);  // ↳ Setzt v auf Valley.Create(263)
        Check(v.Busy&&v.F.Day==2,"Arbeit geht weiter");v.Advance(Sec(80));  // ↳ Prüft „Arbeit geht weiter“
        Work(v,v.Order("sow",bed,"radish"));v.F.Forecast="rain";v.F.Minutes=1439;  // ↳ Ruft Work auf
        Do(v.Order("water",bed));v.Advance(Sec(1));v=Reload(v);v.Advance(Sec(100));  // ↳ Ruft Do mit v.Order("water",bed) auf
        Check(v.F.Tiles.Single().Soil.Moisture==100&&!v.Busy&&v.S.Water.Total==0,"Regen ersetzt offenen Gießauftrag");  // ↳ Prüft „Regen ersetzt offenen Gießauftrag“
        TradeAtMidnight(false);TradeAtMidnight(true);  // ↳ Ruft TradeAtMidnight mit false auf
        var loss=Harvest();  // ↳ Initialisiert loss mit Harvest()
        while(loss.F.Day<loss.S.Lots.Single().Until)Do(loss.Finish());  // ↳ Wiederholt den Block, solange loss.F.Day<loss.S.Lots.Single().Until
        var lot=loss.S.Lots.Single();  // ↳ Initialisiert lot mit den eindeutigen Treffer aus loss.S.Lots
        Do(loss.Ship(loss.Offer(loss.Market.Id,lot.K,lot.Q,lot.N)!));  // ↳ Ruft Do auf
        for(int i=0;i<600&&loss.Player.Action!="carry";i++)loss.Advance(.05);  // ↳ Wiederholt den Schritt, solange i<600&&loss.Player.Action!="carry"
        Check(loss.Player.Action=="carry","Ware verladen");  // ↳ Prüft „Ware verladen“
        loss.F.Minutes=1439;loss.Advance(Sec(1));loss=Reload(loss);  // ↳ Setzt loss.F.Minutes auf 1439
        Check(!loss.Selling&&loss.Stock==0&&loss.S.Spoiled==1&&loss.F.Money==32,"Unterwegs verdorben, kein Erlös");  // ↳ Prüft „Unterwegs verdorben, kein Erlös“
        Console.WriteLine("OK Mitternacht · Wachstum, Wetter, laufende Gartenarbeit, Selbstverkauf, Mira, Preisbindung und Verderb");  // ↳ Gibt "OK Mitternacht · Wachstum,… aus
        DayLength();  // ↳ Ruft DayLength auf
    }  // ↳ Ende von Run
    // BP-004 · Longer days. A simulated second at 1x is Valley.ClockRate game minutes. The client sleeps at 300 and
    // rests at 8 game minutes per real second (Tal/Main.cs Simulate). The same first sale at 1x, 2x and 4x, frame by
    // frame like the client: game time and real time counted separately, identical result, one save over night.
    readonly record struct FirstSale(int Day,double Minute,decimal Money,double Awake,double Real,double Game);  // ↳ Definiert den Datensatz FirstSale
    static FirstSale FirstSaleAt(int speed){  // ↳ Definiert FirstSaleAt mit Rückgabetyp FirstSale
        var v=Valley.Create(263);  // ↳ Initialisiert v mit Valley.Create(263)
        var bed=new Cell(0,0);  // ↳ Initialisiert bed mit ein neues Objekt vom Typ Cell
        double real=0,awake=0,begin=v.F.Minutes;const double frame=1/60.0;  // ↳ Legt real, awake, begin vom Typ double an
        void Frames(Func<bool> busy){  // ↳ Definiert die lokale Funktion Frames
            for(int i=0;i<400000&&busy();i++){  // ↳ Wiederholt den Schritt, solange i<400000&&busy()
                double pace=v.Sleeping?300/Valley.ClockRate:v.Resting?8/Valley.ClockRate:speed;  // ↳ Initialisiert pace mit je nach v.Sleeping entweder 300/Valley… oder v.Resting?8/Valle…
                if(!v.Resting)awake+=frame*speed;  // ↳ Ergänzt awake um frame*speed, falls !v.Resting
                v.Advance(frame*pace);real+=frame;  // ↳ Rückt die Simulation um frame*pace vor
            }  // ↳ Ende von Zählschleife
            Check(!busy(),"Tageslänge · Ablauf hängt bei "+speed+"×");  // ↳ Prüft !busy()
        }  // ↳ Ende von Frames
        void Act(Result r){Do(r);Frames(()=>v.Busy);}  // ↳ Definiert die lokale Funktion Act
        Act(v.Order("hoe",bed));Act(v.Order("sow",bed,"radish"));Act(v.Order("water",bed));  // ↳ Ruft Act mit v.Order("hoe",bed) auf
        for(int night=0;night<6&&!v.F.Tiles.Single().Ready;night++){  // ↳ Wiederholt den Schritt, solange night<6&&!v.F.Tiles.Single().Ready
            Do(v.StartRest(v.F.Day+1,420));  // ↳ Ruft Do auf
            Frames(()=>v.Resting);  // ↳ Ruft Frames mit ()=>v.Resting auf
            if(night==0)v=Reload(v);  // ↳ Setzt v auf Reload(v), falls night==0
            if(!v.F.Tiles.Single().Ready&&v.Order("water",bed) is {Ok:true})Frames(()=>v.Busy);  // ↳ Ruft Frames mit ()=>v.Busy auf, falls !v.F.Tiles.Single().Ready&&v.Order…
        }  // ↳ Ende von Zählschleife
        Act(v.Order("harvest",bed));  // ↳ Ruft Act mit v.Order("harvest",bed) auf
        var lot=v.S.Lots.Single();  // ↳ Initialisiert lot mit den eindeutigen Treffer aus v.S.Lots
        decimal before=v.F.Money;  // ↳ Initialisiert before mit v.F.Money
        Do(v.Ship(v.Offer(v.Market.Id,lot.K,lot.Q,lot.N)!));  // ↳ Ruft Do auf
        Frames(()=>v.Selling);  // ↳ Ruft Frames mit ()=>v.Selling auf
        Check(v.F.Money>before&&v.Stock==0,"Tageslänge · erster Verkauf bezahlt bei "+speed+"×");  // ↳ Prüft v.F.Money>before&&v.Stock==0
        return new(v.F.Day,v.F.Minutes,v.F.Money,awake,real,(v.F.Day-1)*1440+v.F.Minutes-begin);  // ↳ Liefert eine neue Instanz mit (v.F.Day,v.F.Minutes,v.F.Money,awake,real,…
    }  // ↳ Ende von FirstSaleAt
    static void DayLength(){  // ↳ Definiert die Aktion DayLength
        Check(Valley.ClockRate==1,"Eine Spielminute je Sekunde bei 1×");  // ↳ Prüft „Eine Spielminute je Sekunde bei 1×“
        var v=Valley.Create(263);  // ↳ Initialisiert v mit Valley.Create(263)
        v.F.Minutes=420;double played=v.F.Played;  // ↳ Setzt v.F.Minutes auf 420
        while(v.F.Day==1)v.Advance(.05);  // ↳ Wiederholt den Block, solange v.F.Day==1
        double day=v.F.Played-played;  // ↳ Initialisiert day mit v.F.Played-played
        Check(Math.Abs(day-1020/Valley.ClockRate)<.06,$"Wacher Tag von 07:00 bis Mitternacht dauert {day:0.0} s");  // ↳ Prüft Math.Abs(day-1020/Valley…
        var runs=new[]{1,2,4}.Select(FirstSaleAt).ToArray();  // ↳ Initialisiert runs mit ein Array aus new[]{1,2,4}.Select(FirstSaleAt)
        var one=runs[0];  // ↳ Initialisiert one mit runs[0]
        Check(runs.All(r=>r.Day==one.Day&&r.Money==one.Money&&Math.Abs(r.Minute-one.Minute)<2&&Math.Abs(r.Awake-one.Awake)<2),  // ↳ Prüft runs.All(r=>r.Day==one.Day&&r…
            "Tageslänge · gleicher erster Verkauf bei 1×, 2× und 4×: "+string.Join(" / ",runs.Select(r=>$"Tag {r.Day} {At(r.Minute)} {Euro.Show(r.Money)} {r.Awake:0} s")));  // ↳ Übergibt "Tageslänge · gleicher erster Verkauf bei…
        Check(runs[1].Real<one.Real&&runs[2].Real<runs[1].Real,"Tageslänge · höheres Tempo braucht weniger echte Zeit");  // ↳ Prüft „Tageslänge · höheres Tempo braucht weniger echte Zeit“
        static string At(double minute)=>Valley.Clock((int)minute);  // ↳ Definiert die lokale Funktion At
        static string Span(double seconds){int whole=(int)Math.Round(seconds);return $"{whole/60}:{whole%60:00} min";}  // ↳ Definiert die lokale Funktion Span
        Console.WriteLine($"OK TAGESLÄNGE · {Valley.ClockRate:0.##} Spielminute je Sekunde bei 1× · wacher Tag 07:00 bis Mitternacht {Span(day)} · "+  // ↳ Gibt $"OK TAGESLÄNGE · {Valley… aus
            $"erster Verkauf an Tag {one.Day} um {At(one.Minute)} Uhr nach {one.Game:0} Spielminuten und {one.Awake:0} s Arbeit und Weg · "+  // ↳ Ergänzt die Argumente von Console.WriteLine
            $"echte Zeit {Span(one.Real)} bei 1×, {Span(runs[1].Real)} bei 2×, {Span(runs[2].Real)} bei 4× · gleiche Ernte und Kasse {Euro.Show(one.Money)} bei allen Tempi · Laden über Nacht");  // ↳ Ergänzt die Argumente von Console.WriteLine
    }  // ↳ Ende von DayLength
}  // ↳ Ende von ClockTests
