using static Tal.FarmFixtures;  // ↳ Verwendet die gemeinsamen Hofproben für Spielstände.
using Tal;  // ↳ Importiert Tal
using Bloom;  // ↳ Importiert Bloom
static class HallTests  // ↳ Definiert die Klasse HallTests
{  // ↳ Beginn von HallTests
    static void Check(bool ok,string detail){if(!ok)throw new Exception("Markthalle · "+detail);}  // ↳ Definiert die Aktion Check
    static void Accept(Result r)=>Check(r.Ok,r.Message);  // ↳ Accept liefert Check(r.Ok,r.Message)
    static void Wait(Valley v,Func<bool> until){  // ↳ Definiert die Aktion Wait
        for(int i=0;i<20000&&!until();i++)v.Advance(.1);  // ↳ Wiederholt den Schritt, solange i<20000&&!until()
        Check(until(),"Auftrag hängt · "+v.Message);  // ↳ Prüft until()
    }  // ↳ Ende von Wait
    static void Drain(Valley v)=>Wait(v,()=>!v.Busy&&v.Player.Next==null);  // ↳ Drain liefert Wait(v,()=>!v.Busy&&v.Player.Next==null)
    static void Walk(Valley v,Cell goal){  // ↳ Definiert die Aktion Walk
        Accept(v.Order("walk",goal));Drain(v);  // ↳ Prüft den Erfolg von v.Order("walk",goal)
        Check(v.Player.At==goal,"Ziel verfehlt");  // ↳ Prüft „Ziel verfehlt“
    }  // ↳ Ende von Walk
    static void Invalid(Valley v,Action<Valley> corrupt){  // ↳ Definiert die Aktion Invalid
        var copy=Reload(v);corrupt(copy);  // ↳ Initialisiert copy mit Reload(v)
        try{ValleyStore.Encode(copy);}catch(InvalidDataException){return;}  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
        throw new Exception("ungültiger Einkauf akzeptiert");  // ↳ Lehnt die Eingabe mit Exception ab
    }  // ↳ Ende von Invalid
    static void Extend()  // ↳ Definiert die Aktion Extend
    {  // ↳ Beginn von Extend
        var more=Enumerable.Range(0,372).Select(i=>new SupplyItem($"001.{i:D4}","Zusatz",i%3==0?SupplyKind.Kräuter:SupplyKind.Saatgut,1,1,5,1,"Test"));  // ↳ Initialisiert more mit Enumerable.Range(0,372).Select(i=>new…
        for(int turn=0;turn<4;turn++){  // ↳ Wiederholt den Schritt, solange turn<4
            var old=new MarketHall(turn);  // ↳ Initialisiert old mit ein neues Objekt vom Typ MarketHall
            Check(old.Bay("sort.granatapfel").Shelf==old.World(48,-51)&&old.Free(old.World(49,-51))&&old.Free(old.World(50,-51)),  // ↳ Prüft den letzten alten Regalplatz und zwei zuvor begehbare Stellen.
                "Alter Laufweg am Granatapfel");  // ↳ Erkennt eine nachträgliche Blockade gespeicherter Wege.
            Check(old.Bays.Skip(187).All(b=>old.Local(b.Shelf).Z< -53),"Neue Regale außerhalb der alten Halle");  // ↳ Schützt alle alten Standorte vor nachträglich eingebauten Regalen.
            Check(old.Bay("werk.brause").Shelf==old.World(46,-54)&&old.Bay("werk.baumsaege").Shelf==old.World(47,-54)&&  // ↳ Bewahrt beide Werkzeuge des ersten Anbaus.
                old.Free(old.World(48,-54))&&old.Bays.Skip(189).All(b=>old.Local(b.Shelf).Z< -56),"Laufweg bei der Baumsäge");  // ↳ Kein neues Regal blockiert einen Weg aus dem alten Stand.
            var next=new MarketHall(turn,more.Concat(Valley.RangeGoods.Values.Reverse()));  // ↳ Initialisiert next mit ein neues Objekt vom Typ MarketHall
            Check(old.Bays.All(b=>next.Bay(b.Product)==b),"bestehende Regale verschoben");  // ↳ Prüft „bestehende Regale verschoben“
            Check(next.Bays.Count==372+old.Bays.Count&&next.LimitZ<old.LimitZ,"Anbau fehlt");  // ↳ Prüft „Anbau fehlt“
            var ground=new WayMap([],[]){Extension=next};  // ↳ Initialisiert ground mit ein neues Objekt vom Typ WayMap
            Check(ground.Connected(next.Door,next.Bays.Select(b=>b.Access)),"neuer Gang versperrt");  // ↳ Prüft „neuer Gang versperrt“
            Check(next.Bays.All(b=>next.Indoors(b.Shelf)&&!next.Free(b.Shelf)&&next.At(next.Index(b.Access))==b.Access),"Regalindex");  // ↳ Prüft „Regalindex“
            Check(ground.Find(next.Checkout,next.Bays.Last().Access) is {Count:>44},"fehlende Route");  // ↳ Prüft „fehlende Route“
        }  // ↳ Ende von Zählschleife
        Console.WriteLine($"OK ANBAU · {Valley.RangeGoods.Count} feste Regalorte und 372 zusätzliche Produkte in vier Drehungen");  // ↳ Gibt $"OK ANBAU · {Valley.RangeGoods… aus
    }  // ↳ Ende von Extend
    static void ToolService(){  // ↳ Zwei Kulturen, Handarbeit und Personal unter gemeinsamer Werkzeugwartung vergleichen.
        const string nozzle="werk.brause",weeder="werk.pendel";  // ↳ Die Brause braucht zusätzlich die eine Gießkanne.
        var v=Valley.Create(151);v.F.Money=200m;var a=new Cell(0,0);var b=new Cell(2,0);  // ↳ Zwei getrennte Arbeitsorte schaffen.
        Accept(v.Checkout(v.QuoteBasket([new(nozzle,1),new(weeder,1)])));  // ↳ Die Zahlung allein verleiht kein verwendbares Gerät.
        Check(!v.FarmTools().Any()&&!v.ToolService(nozzle).Ok,"Kein Werkzeug vor der Abholung");  // ↳ Die Ausgabe ist noch im Markt.
        Accept(v.CollectGoods());Drain(v);Accept(v.Buy("pea",1));  // ↳ Erst nach Ankunft am Haus verwenden.
        foreach(var point in new[]{a,b}){Accept(v.Order("hoe",point));Drain(v);Accept(v.Order("sow",point,point==a?"radish":"pea"));Drain(v);}  // ↳ Erbsen und Radieschen wirklich säen.
        Accept(v.Irrigate(a,a,1));Drain(v);Check(v.ToolWear(nozzle)==0,"Ohne Regel kein Verschleiß");  // ↳ Das bisherige Spielverhalten bleibt erhalten.
        Accept(v.SetUpkeepRule(true));Accept(v.Irrigate(b,b,1));v.Cancel();Drain(v);  // ↳ Eine zurückgenommene Arbeit darf nichts verbrauchen.
        Check(v.ToolWear(nozzle)==0&&!v.ToolService(nozzle).Ok,"Abbruch vor Einsatz");  // ↳ Auch eine vorzeitige Bezahlung ist ausgeschlossen.
        Accept(v.Irrigate(a,a,1));Drain(v);var first=v.ToolService(nozzle);  // ↳ Kosten und Zustand vor dem zweiten Einsatz feststellen.
        Accept(v.Irrigate(b,b,1));Check(!v.ServiceTool(first).Ok,"Gebrauchte Brause im Auftrag gebunden");Drain(v);  // ↳ Auf die Freigabe der Kanne warten.
        v=Reload(v);var both=v.ToolService(nozzle);decimal cash=v.F.Money;  // ↳ Nach beiden Kulturen genau zwei Einsätze.
        Check(first is {Wear:1,Price:.29m}&&both is {Wear:2,Ok:true}&&!v.ServiceTool(first).Ok,"Veraltete Wartung abgewiesen");  // ↳ Die alte Freigabe bleibt auch bei identischem Betrag ungültig.
        Accept(v.ServiceTool(both));Check(v.F.Money==cash-.29m&&!v.ServiceTool(both).Ok&&v.ToolWear(nozzle)==0,"Wartung einmal bezahlt");  // ↳ Das Gerät bleibt am Hof.
        v.S.Upkeep!.Tools=new(){[nozzle]=99};v=Reload(v);  // ↳ Die letzte Nutzung vor dem Ausfall in einem erlaubten Zustand beginnen.
        Invalid(v,x=>x.S.Upkeep!.Tools![nozzle]=101);Invalid(v,x=>x.S.Upkeep!.Tools!["werk.baumsaege"]=5);  // ↳ Kein Überlauf oder Verschleiß einer nicht gelieferten Säge.
        GardenRun Trial(int wear){  // ↳ Dieselbe eingereihte Doppelfahrt vor und nach der letzten Nutzung vergleichen.
            var test=Reload(v);test.S.Upkeep!.Tools![nozzle]=wear;  // ↳ Die Vergleichshöfe unterscheiden sich nur im Zustand der Brause.
            Accept(test.Irrigate(a,b,1));var plan=GardenRun.Begin(test)!;  // ↳ Zwei verschiedene Kulturen mit derselben Dosis einplanen.
            Check(plan.Stops.Count==2&&test.ToolWear(nozzle)==wear,"Routenentwurf verbraucht nichts");  // ↳ Nur der echte Abschluss darf abnutzen.
            Drain(test);Check(test.ToolWear(nozzle)==100,"Zwei Gaben bis zur Ausfallgrenze");  // ↳ Auch ohne Bonus schließt die zweite Gabe ab.
            return plan;  // ↳ Die ursprünglichen Zeitangaben der Vorschau vergleichen.
        }  // ↳ Ende des unmittelbaren Zeitvergleichs.
        var good=Trial(98);var final=Trial(99);var broken=Trial(100);  // ↳ Mit zwei, einem und keinem verbleibenden Einsatz rechnen.
        Check(good.Minutes<final.Minutes&&final.Minutes<broken.Minutes&&good.Stops[0].Minutes==final.Stops[0].Minutes,"Erst die zweite Gabe nach dem Ausfall langsamer");  // ↳ Eine letzte beschleunigte Arbeit darf nicht für alle Ziele gelten.
        Accept(v.Irrigate(a,a,1));Drain(v);var repair=v.ToolService(nozzle);  // ↳ Ein echter Einsatz erreicht die Ausfallgrenze.
        var job=new TaskOrder("water",a);Check(repair is {Broken:true,Price:1.15m}&&v.WorkTool(job)==null,"Ab 100 Prozent Handarbeit");  // ↳ Keine Beschleunigung bis zur Reparatur.
        decimal reserve=v.S.Water.Can+v.S.Water.Well;Accept(v.Irrigate(b,b,1));Drain(v);  // ↳ Ausfall sperrt keine normale Gießarbeit.
        Check(v.ToolWear(nozzle)==100&&v.S.Water.Can+v.S.Water.Well==reserve-1,"Unveränderte Gabe trotz Ausfall");  // ↳ Ohne Bonus gilt die gleiche Menge.
        var poor=Reload(v);poor.F.Money=1;Check(!poor.ServiceTool(repair).Ok&&poor.ToolWear(nozzle)==100&&poor.F.Money==1,"Reparatur nicht bezahlbar");  // ↳ Die Gegenprobe belastet kein anderes Konto.
        Accept(v.ServiceTool(repair));Check(v.WorkTool(job)?.Id==nozzle&&v.S.Upkeep!.Spent==1.44m&&v.F.Log.Expense["Instandhaltung"]==1.44m,"Wartung und Reparatur im Hofbuch");  // ↳ Nur die gebuchten Leistungen verändern die Kasse.
        Accept(v.Engage("tomke",Contract.Aushilfe));Accept(v.SetDuties("tomke",0,false));Accept(v.BookShift("tomke",v.F.Day,300,180));  // ↳ Eine Person darf Arbeiten nur nach Zuteilung übernehmen.
        Wait(v,()=>v.Employee("tomke")!.OnDuty);foreach(var t in v.F.Tiles){t.Weed=true;t.Soil.Moisture=10;}  // ↳ Zwei reale Pflegeziele für denselben Jäter vorbereiten.
        Accept(v.AssignStaff("tomke","weed",v.At(a)!.Id));Accept(v.Order("weed",b));  // ↳ Parallele Arbeiten auf verschiedenen Kulturen sind erlaubt.
        Check(!v.StaffKit(v.Employee("tomke")!).Contains(Valley.Library.Cards[weeder].Name),"Nur eine Person mit dem Jäter");  // ↳ Die Spielerfigur erhält das Werkzeug zuerst.
        v=Reload(v);Wait(v,()=>!v.Busy);  // ↳ Die eigene Arbeit findet unmittelbar am Standort statt.
        Check(v.ToolWear(weeder)==1&&v.StaffKit(v.Employee("tomke")!).Contains(Valley.Library.Cards[weeder].Name),"Nach Freigabe genau ein Einsatz und Übergabe ans Team");  // ↳ Kein gleichzeitiger Bonus am zweiten Beet.
        Wait(v,()=>v.Employee("tomke")!.Body.Jobs.Count==0);  // ↳ Jetzt auch die Übergabe bis zum Ende prüfen.
        Check(v.ToolWear(weeder)==2&&v.F.Tiles.All(t=>!t.Weed),"Übergabe nach dem eigenen Jäten");  // ↳ Die Person erhält den Jäter erst, wenn die eigene Arbeit am näheren Beet beendet ist.
        Accept(v.AssignStaff("tomke","water",v.At(a)!.Id));Check(!v.Irrigate(b,b,1).Ok,"Kanne trotz zweier Ziele exklusiv");  // ↳ Mit Ausrüstung bleibt die reale Kanne gebunden.
        v=Reload(v);Wait(v,()=>v.Employee("tomke")!.Body.Jobs.Count==0);Check(v.ToolWear(nozzle)==1,"Personal nutzt die Brause einmal");  // ↳ Die vollständige Gabe ist ein einziger Einsatz.
        Console.WriteLine("OK WERKZEUGPFLEGE · zwei Kulturen, Hand und Personal, Abbruch, Laden, 0,29 € Wartung und 1,15 € Reparatur");  // ↳ Den gemeinsamen Einsatz und die tatsächlichen Preise belegen.
    }  // ↳ Ende der Werkzeugprobe.
    static void GardenTools(){  // ↳ Prüft die neuen Fachmarktwerkzeuge vom Einkauf bis zur tatsächlichen Gartenarbeit.
        var v=Valley.Create(151);v.F.Money=200m;  // ↳ Verwendet einen eigenen Testhof mit Budget für beide Geräte und den Obstbaum.
        Accept(v.SetUpkeepRule(true));  // ↳ Auch die bisherige Brausen- und Sägeprobe mit dem freiwilligen Verschleiß durchlaufen.
        var pour=new TaskOrder("water",new(0,0));  // ↳ Bezieht den Aufsatz ausschließlich auf das Gießen im Beet.
        var prune=new TaskOrder("prune",new(-4,1));  // ↳ Bestimmt die eigene Schnittarbeit unabhängig von der Ernte.
        double waterRate=v.Rate(v.Player,pour),cutRate=v.Rate(v.Player,prune);  // ↳ Misst beide Ausgangswerte ohne Ausrüstung.
        var offer=v.QuoteBasket([new("werk.brause",1),new("werk.baumsaege",1)]);  // ↳ Bestellt jedes Gerät einmal im selben Warenkorb.
        Check(offer.Cost==24.25m&&v.F.Money==200m,"Vorschau der Gartengeräte");  // ↳ Vergleicht die Summe mit dem unangetasteten Guthaben.
        Accept(v.Checkout(offer));v=Reload(v);  // ↳ Kauft beide Artikel und lädt die bezahlte Bestellung vor Abholung.
        Check(v.F.Money==175.75m&&v.WorkTool(pour)==null&&v.WorkTool(prune)==null,"Keine Wirkung vor Abholung");  // ↳ Bezahlung allein gibt kein Werkzeug frei.
        Accept(v.CollectGoods());Drain(v);v=Reload(v);  // ↳ Holt die Geräte ab und prüft die gespeicherte Freigabe am Hof.
        Check(v.WorkTool(pour)?.Id=="werk.brause"&&v.WorkTool(prune)?.Id=="werk.baumsaege"&&  // ↳ Ordnet jedem Handgriff nur sein spezifisches Gerät zu.
            Math.Abs(v.Rate(v.Player,pour)/waterRate-1.16)<1e-8&&Math.Abs(v.Rate(v.Player,prune)/cutRate-1.24)<1e-8,  // ↳ Misst die zwei Tempogewinne unabhängig von der Kondition.
            "Gießbrause und Baumsäge am Hof");  // ↳ Meldet falsche Zuordnungen oder eine abweichende Wirkung.
        Check(v.WorkTool(new("roots",prune.Goal))==null&&v.WorkTool(new("fill",v.Well.Door))==null,"Kein Bonus an Baumwurzel oder Brunnen");  // ↳ Grenzt den Aufsatz gegen andere Wasserarbeiten ab.
        Accept(v.Order("hoe",pour.Goal));Drain(v);  // ↳ Legt ein normales Beet an.
        Accept(v.Order("sow",pour.Goal,"radish"));Drain(v);  // ↳ Sät vor dem Gießen eine vorhandene Kultur aus.
        decimal water=v.S.Water.Can+v.S.Water.Well;  // ↳ Zählt beide Wasservorräte vor dem Nachfüllen zusammen.
        Accept(v.Irrigate(pour.Goal,pour.Goal,1m));Drain(v);  // ↳ Gießt genau einen Liter mit der gekauften Brause.
        Check(water-v.S.Water.Can-v.S.Water.Well==1m,"Die Brause verändert nicht die Dosis");  // ↳ Kontrolliert den tatsächlichen Verbrauch einschließlich Nachfüllen.
        Accept(v.Build("apple",prune.Goal));Drain(v);  // ↳ Pflanzt einen Obstbaum auf derselben Parzelle.
        for(int day=0;day<6;day++){  // ↳ Lässt die Krone über sechs feuchte Wachstumstage heranwachsen.
            v.F.Weather="sun";v.S.Trees.Single().Moisture=3;Accept(v.Finish());  // ↳ Hält die Wachstumsbedingungen für die Probe konstant.
        }  // ↳ Ende der Wachstumsphase.
        int tree=v.S.Trees.Single().Id;  // ↳ Merkt sich die Identität des Baums über das Laden hinaus.
        Accept(v.Order("prune",v.By(tree)!.At));Drain(v);v=Reload(v);  // ↳ Schneidet die Krone am echten Arbeitsort und lädt den Hof erneut.
        Check(v.SincePruning(tree)==0&&!v.Order("prune",v.By(tree)!.At).Ok,"Schnittpause trotz Baumsäge");  // ↳ Die Säge verkürzt nur die Arbeit und lässt die Erholung unberührt.
        Check(!v.Checkout(v.QuoteBasket([new("werk.brause",1)])).Ok&&!v.Checkout(v.QuoteBasket([new("werk.baumsaege",1)])).Ok&&  // ↳ Prüft beide Kaufsperren nach der Nachlieferung.
              v.QuoteBasket([new("werk.brause",1)]).Block==$"{Valley.RangeGoods["werk.brause"].Name} · schon im Einsatz.","Doppelkauf");  // ↳ Grund ohne Verb, der auch zu Werkzeugnamen in der Mehrzahl wie Saatgutsiebe passt.
        Check(v.ToolWear("werk.brause")==1&&v.ToolWear("werk.baumsaege")==1,"Nur je eine erfolgreiche Arbeit");  // ↳ Die Wartefrist und der Kauf verschleißen die Säge nicht.
        Console.WriteLine("OK GARTENGERÄTE · 24,25 € · Gießbrause +16 % bei einem Liter, Baumsäge +24 %, Schnittpause, Laden und Doppelkauf");  // ↳ Belegt die geprüften Wirkungen im Kernprotokoll.
    }  // ↳ Ende der Werkzeugprobe.
    static void FieldTools(){  // ↳ Prüft die fünf Handgeräte für Saatgut, Wiese und Beet.
        var v=Valley.Create(61);v.F.Money=200m;  // ↳ Bietet ausreichend Guthaben für einen gemeinsamen Einkauf.
        Accept(v.SetUpkeepRule(true));  // ↳ Fünf Feldgeräte unter derselben freiwilligen Regel ausführen.
        (string Key,string Action,int Percent)[] tools=[("werk.gabel","uproot",22),("werk.sichel","mow",19),  // ↳ Räumen und Mähen sind getrennte Arbeitsschritte.
            ("werk.pinsel","cross",17),("werk.hippe","save_seed",18),("werk.pinzette","nurse",15)];  // ↳ Unterscheidet Bestäubung, Saatgewinnung und Pflege.
        var basket=tools.Select(t=>new BasketLine(t.Key,1)).ToArray();  // ↳ Stellt die neuen Artikel zusammen.
        Accept(v.Checkout(v.QuoteBasket(basket)));v=Reload(v);  // ↳ Speichert die bezahlte Bestellung vor der Abholung.
        var at=new Cell(0,0);  // ↳ Wählt eine freie Beetstelle.
        Check(tools.All(t=>v.WorkTool(new(t.Action,at))==null),"Werkzeug vor der Abholung");  // ↳ Die Bestellung allein verändert kein Tempo.
        Accept(v.CollectGoods());Drain(v);v=Reload(v);  // ↳ Holt alle Teile ab und lädt ihren Lagerbestand neu.
        foreach(var t in tools){  // ↳ Kontrolliert die Arbeitsrate je Handgriff.
            var job=new TaskOrder(t.Action,at);  // ↳ Benutzt die tatsächliche Zuordnung im Arbeitsablauf.
            Check(v.WorkTool(job)?.Id==t.Key&&Math.Abs(v.Rate(v.Player,job)/Valley.WorkSpeed(job,v.S.Body)-1-t.Percent*.01)<1e-8,t.Key);  // ↳ Isoliert den Bonus von der körperlichen Verfassung.
        }  // ↳ Ende der Tempoprüfung.
        var lawn=new Cell(3,3);Accept(v.Order("mow",lawn));Drain(v);  // ↳ Mäht einmal mit der Sichel.
        Check(v.FloraAt(lawn).Height==23&&!v.Order("mow",v.Market.At).Ok,"Schnitthöhe und Eigentum");  // ↳ Das Gerät erlaubt keine fremden Wiesen.
        Accept(v.Order("hoe",at));Drain(v);Accept(v.Order("sow",at,"radish"));Drain(v);  // ↳ Bereitet eine ungeeignete Kultur für die Zuchtprobe vor.
        var bed=v.F.Find(v.At(at)!.Id)!;  // ↳ Bezieht die folgenden Aufträge auf dieselbe Pflanze.
        Check(!v.Order("save_seed",at).Ok&&!v.Cross(at,bed.Id).Ok,"Zucht trotz ungeeigneter Kultur");  // ↳ Messer und Pinsel schalten keine Kultur frei.
        var history=v.History(bed)!;history.Insects=70;  // ↳ Setzt einen definierten Befall.
        Accept(v.Order("nurse",at));Drain(v);  // ↳ Führt die Pflege mit der Pinzette durch.
        Check(history.Insects==7,"Pinzette verändert die Pflegemenge");  // ↳ Der Zeitgewinn verstärkt die Behandlung nicht.
        Accept(v.Order("uproot",at));Drain(v);  // ↳ Räumt das Beet mit der Grabegabel.
        Check(bed.Crop.Length==0&&!v.Order("uproot",at).Ok,"Leeres Beet nach dem Räumen");  // ↳ Ein freies Beet lässt sich nicht erneut räumen.
        void Grow(){  // ↳ Hält die Wasserversorgung der beiden Erbsenbeete vergleichbar.
            foreach(var t in v.F.Tiles.Where(t=>t.Crop=="pea")){t.Weed=false;t.Care=0;t.Soil.Moisture=100;}  // ↳ Vermeidet Trockenstress in der Probe.
            Accept(v.Finish());  // ↳ Lässt die Simulation den Blühzeitpunkt und die Reife bestimmen.
        }  // ↳ Ende des Wachstumstags.
        Accept(v.Buy("pea",2));Accept(v.Order("sow",at,"pea"));Drain(v);  // ↳ Reserviert die zweite Handelssaat für die spätere Kreuzung.
        for(int i=0;i<14&&!v.SeedReady(bed);i++)Grow();  // ↳ Wartet auch nach der Erntereife auf die Samenreife.
        int seeds=v.Game.HarvestUnits(bed);  // ↳ Ermittelt die Erntemenge ohne Gerätebonus.
        Accept(v.Order("save_seed",at));Drain(v);  // ↳ Trennt die Hülsen mit dem Gärtnermesser ab.
        var line=v.SeedLines("pea").Single();Check(line.Seeds==seeds,"Saatmenge mit Messer");  // ↳ Die gewonnene Saat entspricht dem berechneten Ertrag.
        var father=new Cell(3,0);Accept(v.Order("hoe",father));Drain(v);  // ↳ Schafft Platz für eine zweite Linie.
        Accept(v.ChooseSeed("pea",line.Id));Accept(v.Order("sow",father,"pea"));Drain(v);  // ↳ Die eigene Nachzucht soll den Pollen spenden.
        Accept(v.ChooseSeed("pea",0));Accept(v.Order("sow",at,"pea"));Drain(v);  // ↳ Die Mutterpflanze stammt aus dem Handel.
        int donor=v.At(father)!.Id;Check(!v.Cross(at,donor).Ok,"Bestäubung vor der Blüte");  // ↳ Der Pinsel verschiebt das Blühfenster nicht.
        for(int i=0;i<8&&!v.CanCross(bed,donor).Ok;i++)Grow();  // ↳ Wartet auf zwei gleichzeitig blühende Pflanzen.
        Accept(v.Cross(at,donor));Drain(v);  // ↳ Überträgt den Pollen mit dem Pinsel.
        Check(v.PollenOf(bed)?.Id==line.Id&&!v.Cross(at,donor).Ok,"Vaterlinie und einmalige Bestäubung");  // ↳ Prüft die Herkunft und die Sperre gegen doppelte Bestäubung.
        Check(tools.All(t=>v.ToolWear(t.Key)==1)&&Reload(v).FarmTools().Count()==5,"Je ein erfolgreicher Einsatz auf Wiese, bei Radieschen und Erbse");  // ↳ Fehlversuche beim Züchten und Entfernen bleiben ohne Abnutzung.
        Console.WriteLine("OK FELDWERKZEUGE · fünf Arbeitsraten, Abholung, Laden, Mahd, Zuchtgrenzen, Pflege und Räumen");  // ↳ Meldet die geprüften Grenzen.
    }  // ↳ Ende der Geräteprobe.
    static void ReceiptPrices(){  // ↳ BP-115.03 · Der Hof und der Händler müssen für dieselben Packungen denselben Betrag belegen.
        var v=Valley.Create(263);v.F.Money=1000m;  // ↳ Am ersten Hoftag gilt kein Lieferantenangebot.
        Accept(v.Checkout(v.QuoteBasket([new("pea",6)])));v=Reload(v);  // ↳ Sechs Portionen zu 10,50 € mit fünf Prozent Mengenrabatt kosten 59,85 €.
        Check(v.F.Money==940.15m&&v.S.Retail!.Shelves["pea"].Income==59.85m,"Beide Seiten des Saatkaufs");  // ↳ Der erwartete Preis stammt aus der Rechnung der Probe.
        var old=Reload(v);old.S.Retail!.LastSlip=null;old.S.Retail.Recent=null;  // ↳ Nachbildung eines Einkaufs vor Einführung der beiden optionalen Belegfelder.
        old=Reload(old);Accept(old.CollectGoods());Drain(old);old=Reload(old);  // ↳ Auch ohne zugesetzte Belege muss der bezahlte Einkauf vollständig ankommen.
        Check(old.F.Money==940.15m&&old.FreeSeed("pea")==6&&old.OpenReturn("pea")==0,"Einkauf ohne Belegfelder");  // ↳ Die Übernahme eröffnet keinen neuen Erstattungsanspruch.
        const decimal offer=53.87m;  // ↳ Bei zehn Prozent Angebotsrabatt wären 53,865 € auf 53,87 € zu runden.
        Invalid(v,w=>w.PendingPurchase!.Lines[0]=new("pea",6,offer));  // ↳ Die Bestellung trägt eine zulässige, aber nicht bezahlte Rabattstufe.
        Invalid(v,w=>w.S.Retail!.LastSlip!.Lines[0]=new("pea",6,offer));  // ↳ Derselbe Fehler auf dem Kassenbeleg darf ebenfalls nicht laden.
        Invalid(v,w=>w.S.Retail!.LastSlip!.Lines[0]=w.PendingPurchase!.Lines[0]=new("pea",6,offer));  // ↳ Übereinstimmende Änderungen an Auftrag und Kassenbeleg widersprechen weiterhin der Händlerbuchung.
        Invalid(v,w=>w.S.Retail!.Recent![0]=new(w.F.Day,"pea",6,offer));  // ↳ Der Erstattungsanspruch muss mit dem Erlös des Fachmarkts übereinstimmen.
        Accept(v.CollectGoods());Drain(v);v=Reload(v);  // ↳ Der Einkauf liegt jetzt im Haus und darf zurückgebracht werden.
        Accept(v.StartReturn(v.QuoteReturn([new("pea",2)])));  // ↳ Vier behaltene Portionen ohne Mengenrabatt kosten 42,00 €.
        Wait(v,()=>v.RefundOnBoard>0);v=Reload(v);  // ↳ Die Erstattung ist verladen, aber noch auf keinem Konto gutgeschrieben.
        Check(v.RefundOnBoard==17.85m&&v.RefundFor("pea",4)==42m&&v.F.Money==940.15m,"Rest und Ladung vor Übergabe");  // ↳ Der Restbeleg und die Ladung bilden zusammen den bezahlten Preis.
        Invalid(v,w=>w.S.Retail!.Carried![0]=new("pea",2,17.86m));  // ↳ Ein Cent mehr bliebe unter dem gesamten Regalumsatz.
        Invalid(v,w=>w.S.Retail!.Recent![0]=new(w.F.Day,"pea",4,41.99m));  // ↳ Ein Cent weniger würde den Rückgabeanspruch verkürzen.
        Drain(v);v=Reload(v);  // ↳ Erst die Übergabe der zwei Packungen schreibt das Geld gut.
        Check(v.F.Money==958m&&v.S.Retail!.Shelves["pea"].Income==42m&&v.FreeSeed("pea")==4,"Teilrückgabe auf beiden Konten");  // ↳ Der Händler behält ausschließlich den Wert der verbliebenen Portionen.
        Accept(v.StartReturn(v.QuoteReturn([new("pea",4)])));Drain(v);v=Reload(v);  // ↳ Die zweite Rückfahrt löst den restlichen Anspruch ein.
        Check(v.F.Money==1000m&&v.FreeSeed("pea")==0&&v.OpenReturn("pea")==0,"Rest ohne Doppelgutschrift");  // ↳ Die Kasse erreicht den Ausgangswert und alle Portionen sind zurückgegeben.
        Console.WriteLine("OK BELEGPREISE · 59,85 € bezahlt, 17,85 € unterwegs und 42,00 € Rest, Laden und Gegenbuchung");  // ↳ Belegt die Preisprüfung vor und nach der ersten Erstattung.
    }  // ↳ Ende der Probe zum Abgleich zwischen Händler und Hof.
    static void RepeatLargeSlip(Valley v){  // ↳ Der letzte Beleg darf eine größere Vorbestellung als das Regal enthalten.
        var list=v.S.Retail!.LastSlip!.Lines.Select(l=>new BasketLine(l.Key,l.Units)).ToArray();  // ↳ Entspricht „Beleg als neue Liste öffnen“.
        decimal cash=v.F.Money;var offer=v.QuoteBasket(list);  // ↳ Das Öffnen der Liste bleibt unverbindlich.
        Check(offer.Lines.Single() is {Key:"pea",Units:48}&&offer.Cost==v.ShelfPrice("pea",48)&&offer.Block.Contains("vorbestellen"),"Ganze Vorbestellung mit aktuellem Preis");  // ↳ Kein leerer Warenkorb für einen gültigen Beleg.
        Accept(v.SaveBasket(list));v=Reload(v);  // ↳ Auch im geladenen Hof bleibt die vollständige Wunschmenge erhalten.
        Check(v.ShoppingTarget(0).SequenceEqual(list)&&!v.Checkout(offer with{Block=""}).Ok&&v.F.Money==cash&&v.PendingPurchase==null&&v.Preorders.Count==0,"Kein Direktkauf über Regalgröße");  // ↳ Die Kasse prüft selbständig nach.
        Check(!v.SaveBasket([new("pea",49)]).Ok&&v.ShoppingTarget(0).SequenceEqual(list)&&v.QuotePreorder("pea",48).Block=="","Vorbestellgrenze schützt die Liste");  // ↳ Nur eine ausdrückliche Vorbestellung kann die Wunschmenge beschaffen.
        Console.WriteLine("OK BELEGLISTE · 48 Portionen gespeichert und geladen, Direktkauf gesperrt, Vorbestellung möglich");  // ↳ Meldet das geprüfte Verhalten.
    }  // ↳ Ende von RepeatLargeSlip.
    // BP-065.23 · Mehrere Einkäufe innerhalb der Frist behalten ihre eigenen Preise und bleiben gemeinsam rückgabefähig.
    static void ReturnWindow(){  // ↳ Prüft getrennte Belege und mehrere Rückfahrten nach dem Laden.
        var v=Valley.Create(263);v.F.Money=10000;v.S.Barrow=true;  // ↳ Zwei große Einkäufe am selben Tag sind bezahlbar.
        var rows=Valley.RangeGoods.Keys.Where(k=>v.Returnable(k)&&Valley.RangeGoods[k].Kind!=SupplyKind.Küche&&v.OnDisplay(k)>=2)  // ↳ Nur frei erhältliche Vorräte ohne Küchenpflicht.
            .Take(49).Select(k=>new BasketLine(k,1)).ToArray();  // ↳ Zwei Käufe überschreiten zusammen die frühere Beleggrenze.
        Check(rows.Length==49,"Auswahl für zwei Einkäufe");  // ↳ Sichert die Größe der Gegenprobe.
        for(int i=0;i<2;i++){  // ↳ Der zweite Einkauf darf keine Ansprüche aus dem ersten verdrängen.
            Accept(v.Checkout(v.QuoteBasket(rows)));Accept(v.CollectGoods());Drain(v);v=Reload(v);  // ↳ Bezahlen, abholen und die Kassenbelege neu laden.
        }  // ↳ Ende der Einkäufe.
        var back=v.QuoteReturn(rows.Select(l=>l with{Units=2}));  // ↳ Jede gekaufte Position ist unbenutzt.
        Check(v.F.Day==1&&rows.All(l=>v.OpenReturn(l.Key)==2)&&back.Block==""&&back.Cost==10000-v.F.Money,"98 bezahlte Positionen mit Gegenwert");  // ↳ Alle Beiträge gegen den realen Geldabgang prüfen.
        v=Valley.Create(263);v.F.Money=5000;v.S.Barrow=true;  // ↳ Einzelkauf und große Vorbestellung mit unterschiedlichen Stückpreisen.
        Accept(v.PlacePreorder(v.QuotePreorder("pea",48)));Accept(v.Finish());  // ↳ Erst den zugesagten Liefertag erreichen.
        decimal before=v.F.Money;  // ↳ Die Tagesabrechnung bleibt außerhalb des Preisvergleichs.
        Accept(v.PayPreorders(v.QuoteReady()));Accept(v.CollectGoods());Drain(v);v=Reload(v);  // ↳ Die gesamte Vorbestellung ans Haus holen.
        RepeatLargeSlip(Reload(v));  // ↳ Die Wiederholung prüft eine eigene Kopie des Hofs mit bezahlter Vorbestellung.
        Accept(v.Checkout(v.QuoteBasket([new("pea",1)])));Accept(v.CollectGoods());Drain(v);v=Reload(v);  // ↳ Eine weitere Portion ohne Mengenrabatt dazukaufen.
        var all=v.Returnables().Single();var quote=v.QuoteReturn([new("pea",all.Units)]);  // ↳ Die angebotene Gesamtmenge unverändert übernehmen.
        Check(all.Units==49&&quote.Block==""&&quote.Cost==all.Refund&&quote.Cost==464.10m&&before-v.F.Money==quote.Cost,"49 Portionen zum bezahlten Preis");  // ↳ Keine nachträgliche gemeinsame Rabattstufe.
        Check(v.QuoteReturn([new("pea",50)]).Block!="","Mehr als die belegte Menge");  // ↳ Die neue Höchstmenge ersetzt keine Bestandsprüfung.
        Accept(v.StartReturn(quote));Wait(v,()=>v.RefundOnBoard>0);v=Reload(v);  // ↳ Die erste Teilladung bleibt bis zur Übergabe unterwegs.
        Check(v.F.Money==before-quote.Cost&&v.OpenReturn("pea") is >0 and <49,"Teilladung ohne vorzeitige Gutschrift");  // ↳ Noch kein Geld am Hof.
        Drain(v);v=Reload(v);  // ↳ Die Folgefahrten abschließen und nochmals laden.
        Check(v.F.Money==before&&v.OpenReturn("pea")==0&&!v.StartReturn(quote).Ok&&v.F.Money==before,"Genau eine vollständige Erstattung");  // ↳ Kein doppelter Rückfluss aus der alten Vorschau.
        Console.WriteLine("OK RÜCKGABEFRIST · 98 Positionen am selben Tag, 49 Portionen in mehreren Fahrten, 464,10 € genau einmal erstattet");  // ↳ Meldet den geprüften Geldfluss.
    }  // ↳ Ende von ReturnWindow.
    public static void Run(){  // ↳ Definiert die Aktion Run
        ReturnWindow();  // ↳ Prüft die Rückgabe aus mehreren Belegen.
        ReceiptPrices();  // ↳ Prüft die gegenseitige Deckung der Fachmarktbelege.
        FieldTools();  // ↳ Prüft Werkzeuge für Feld und Wiese.
        ToolService();  // ↳ Die gemeinsame Pflege bei Handarbeit und im Dienst belegen.
        GardenTools();  // ↳ Prüft den Kauf und Einsatz von Gießbrause und Baumsäge vor den übrigen Fachmarktproben.
        ToolTierTests.Run();  // ↳ Prüft beide Werkzeugstufen je Handgriff mit Kauf, Abholung, Laden und Aushilfe (BP-023.10).
        Extend();  // ↳ Ruft Extend auf
        MaterialChecks();  // ↳ Ruft MaterialChecks auf
        Lessons();  // ↳ Ruft Lessons auf
        ResumeSowing();  // ↳ Prüft die Rückkehr vom Fachmarkt zur ausgewählten Teilfläche.
        SeedPlans();  // ↳ Ruft SeedPlans auf
        MarketTours();  // ↳ Ruft MarketTours auf
        MixedPickup();  // ↳ Zwei selbst getragene Säcke und die bezahlte Restmenge für Mira prüfen.
        ResumePurchase();  // ↳ Ruft ResumePurchase auf
        ShelfSaleChecks();  // ↳ Prüft die autonome Preiswahl getrennt vom allgemeinen Saisonschluss.
        SeasonalRange();  // ↳ Ruft SeasonalRange auf
        ShopperClock();  // ↳ Prüft den Einkauf vor den Konkurrenzfällen.
        VillageShoppers();  // ↳ Ruft VillageShoppers auf
        VillageFoodReserve();  // ↳ Prüft auch die Lebensmittelreserve nach einem Bauteilkauf während der Bedienung.
        TillQueue();  // ↳ Ruft TillQueue auf
        VillageDays();  // ↳ Ruft VillageDays auf
        Deliveries();  // ↳ Ruft Deliveries auf
        Offers();  // ↳ Ruft Offers auf
        SupplierPrices();  // ↳ Prüft den Lieferantenpreis je Stück über das vollständige Sortiment.
        RepeatRequests();  // ↳ Sperrt veraltete Freigaben bei identischen Beträgen.
        Preorders();  // ↳ Ruft Preorders auf
        Returns();  // ↳ Ruft Returns auf
        MixedBasket();  // ↳ Ruft MixedBasket auf
        FullAssortment();  // ↳ Ruft FullAssortment auf
        var reference=Valley.Create(83);  // ↳ Initialisiert reference mit Valley.Create(83)
        var original=ValleyStore.Encode(reference);  // ↳ Initialisiert original mit ValleyStore.Encode(reference)
        var topics=reference.Possibilities().ToDictionary(o=>o.Key);  // ↳ Initialisiert topics mit reference.Possibilities().ToDictionary(o…
        Check(Explanation.All.Keys.ToHashSet().SetEquals(topics.Keys)&&  // ↳ Prüft „Anleitungen und Ziele“
            Valley.Courses.Values.SelectMany(c=>c.Steps).All(x=>topics.ContainsKey(x.Topic)),"Anleitungen und Ziele");  // ↳ Ruft All auf
        foreach(var term in Glossary.Terms)  // ↳ Verarbeitet jedes term aus Glossary.Terms
            Check(topics.ContainsKey(term.Topic)&&topics.ContainsKey(term.Related)&&Glossary.Search(term.Name,term.Topic).First()==term,"Wortverweis "+term.Name);  // ↳ Prüft topics.ContainsKey(term.Topic…
        Check(Glossary.Search("Leitfaehigket","basics").First().Name=="Leitfähigkeit EC"&&  // ↳ Prüft „Synonyme und Tippfehler“
            Glossary.Search("Kassenzettel","sow").Any(t=>t.Topic=="receipt")&&Glossary.Search("zzzzzzzz","sale").Length==0,"Synonyme und Tippfehler");  // ↳ Ruft Glossary.Search….Any mit t=>t.Topic=="receipt" auf
        foreach(var term in Glossary.Terms){  // ↳ Verarbeitet jedes term aus Glossary.Terms
            var keywords=DiscoverySearch.Normalize(Glossary.Keywords(term.Topic));  // ↳ Initialisiert keywords mit DiscoverySearch.Normalize(Glossary…
            foreach(string text in term.Aliases.Split(' ',StringSplitOptions.RemoveEmptyEntries).Append(term.Name)){  // ↳ Verarbeitet jedes text aus term.Aliases.Split(' ',StringSplitOptions…
                Check(Glossary.Search(text,term.Topic).Contains(term)&&  // ↳ Prüft Glossary.Search(text,term.Topic)…
                    DiscoverySearch.Rank("",keywords,DiscoverySearch.Prepare(text))>=0,"Suchbegriff "+text);  // ↳ Verknüpft die Teilausdrücke mit >=
                if(text.Length<6||!text.All(char.IsLetter))continue;  // ↳ Wechselt zum nächsten Durchlauf, falls text.Length<6||!text.All(char.IsLetter)
                string typo=text.Remove(text.Length/2,1);  // ↳ Initialisiert typo mit text.Remove(text.Length/2,1)
                Check(Glossary.Search(typo,term.Topic).Contains(term)&&  // ↳ Prüft Glossary.Search(typo,term.Topic)…
                    DiscoverySearch.Rank("",keywords,DiscoverySearch.Prepare(typo))>=0,"Auslassung "+text+" / "+typo);  // ↳ Verknüpft die Teilausdrücke mit >=
            }  // ↳ Ende von Schleife über term.Aliases.Split(' '…
        }  // ↳ Ende von Schleife über Glossary.Terms
        Check(DiscoverySearch.Rank("prozent","prozent",DiscoverySearch.Prepare("pront"))<0&&  // ↳ Prüft „Echte und zufällige Umlaute trennen“
            DiscoverySearch.Rank("gemuse prozent","gemuse prozent",DiscoverySearch.Prepare("Gemuese Proent"))>=0,"Echte und zufällige Umlaute trennen");  // ↳ Verknüpft die Teilausdrücke mit >=
        Check(ValleyStore.Encode(reference).SequenceEqual(original),"Nachlesen verändert die Welt");  // ↳ Prüft „Nachlesen verändert die Welt“
        Console.WriteLine($"OK BEGRIFFE · {Glossary.Terms.Count} Einträge, jeweils zwei gültige Ziele, Namenssuche, Synonym, Tippfehler und leere Trefferliste");  // ↳ Gibt $"OK BEGRIFFE · {Glossary.Terms… aus
        reference.ConfigureGuide(reference.HelpState with{Level=HelpLevel.Experte,Prompt=false,Tips=false,Pinned="stock"});  // ↳ Ruft reference.ConfigureGuide auf
        reference.StudyTopic("garden");reference.StudyTopic("stock",true);  // ↳ Ruft reference.StudyTopic mit "garden" auf
        reference.StudyCourse("first");Check(!reference.CheckLesson(),"Beet vorgetäuscht");  // ↳ Ruft reference.StudyCourse mit "first" auf
        Accept(reference.Order("hoe",new(0,0)));Drain(reference);Check(reference.CheckLesson(),"Beetfortschritt");  // ↳ Prüft den Erfolg von reference.Order("hoe",new(0,0))
        reference.StudyCourse("");reference=Reload(reference);  // ↳ Ruft reference.StudyCourse mit "" auf
        Check(reference.HelpState is {Level:HelpLevel.Experte,Prompt:false,Tips:false,Pinned:"stock",Course:""}&&  // ↳ Prüft „Profil“
            reference.HelpState.Read.SequenceEqual(["garden"])&&reference.HelpState.Stars.SequenceEqual(["stock"]),"Profil");  // ↳ Ruft SequenceEqual mit ["garden"] auf
        reference.StudyCourse("first");  // ↳ Ruft reference.StudyCourse mit "first" auf
        Check(reference.Lesson?.Topic=="sow"&&!reference.CheckLesson(),"Wiederaufnahme");  // ↳ Prüft „Wiederaufnahme“
        reference.StudyCourse("first",true);Check(reference.Lesson?.Topic=="garden","Lektion neu starten");  // ↳ Ruft reference.StudyCourse auf
        Invalid(reference,w=>w.S.Guide!.Help!.Steps["first"]=99);  // ↳ Ruft Invalid auf
        Invalid(reference,w=>w.S.Guide!.Help!.Read.Add("unbekannt"));  // ↳ Ruft Invalid auf
        // Anleitungen nennen Tasten über Platzhalter. Ohne Spieloberfläche gelten die Standardtasten, mit ihr die belegten (BP-105.07).
        Check(Explanation.All.Values.All(e=>!e.Steps.Contains('{')&&!e.Risk.Contains('{'))&&  // ↳ Kein Platzhalter bleibt stehen.
            Explanation.All["ego"].Steps.StartsWith("W geht in Blickrichtung, S zurück, A und D zur Seite.",StringComparison.Ordinal)&&  // ↳ Standardtasten der Ego-Ansicht.
            Explanation.All["crew"].Steps.EndsWith("oder mit der Taste X.",StringComparison.Ordinal),"Standardtasten in den Anleitungen");  // ↳ Taste des Personals.
        Explanation.Keys=id=>id=="up"?"O":null;  // ↳ Wie eine Spieloberfläche mit „Kamera vor“ auf O.
        Check(Explanation.All["ego"].Steps.StartsWith("O geht in Blickrichtung, S zurück",StringComparison.Ordinal)&&  // ↳ Die belegte Taste steht im Text.
            reference.Possibilities().Single(e=>e.Key=="ego").Detail.StartsWith("Gehe mit O, A, S und D ",StringComparison.Ordinal),"Belegte Taste in Anleitung und Möglichkeiten");  // ↳ Auch der Eintrag unter Möglichkeiten.
        Explanation.Keys=null;  // ↳ Wieder ohne Spieloberfläche.
        // Ein Weg in Klammern steht in den Schritten ohne Klammern. Im offenen Fenster nennt der Hinweis den Schritt danach (BP-136.01).
        var chronicle=Explanation.All["chronicle"];  // ↳ Thema mit Weg ins Hofbuch.
        Check(Explanation.All.Values.All(e=>e.Steps.IndexOfAny(['[',']'])<0&&(e.Path==""||e.Steps==e.Path+" "+e.Here))&&  // ↳ Weg und Schritte ergeben die ganze Anleitung.
            chronicle.Path=="Öffne das Hofbuch und wähle „Hofchronik“."&&chronicle.Here.StartsWith("„Auszeichnungen“",StringComparison.Ordinal)&&  // ↳ Hofchronik mit Weg und Inhalt.
            Explanation.All["soil"].Path=="Öffne „Boden“."&&Explanation.All["soil"].Here.StartsWith("Suche das Beet.",StringComparison.Ordinal)&&  // ↳ Auch eine Seite im Wasserbuch hat ihren Weg.
            Explanation.All["sow"].Path=="Wähle „Saatgut“."&&Explanation.All["sow"].Here.StartsWith("Lege Art und Abstand fest.",StringComparison.Ordinal)&&  // ↳ Auch ein Werkzeug hat seinen Weg.
            Explanation.All["water"].Path=="Wähle „Gießen“."&&Explanation.All["water"].Here.StartsWith("Lege den Bedarf",StringComparison.Ordinal)&&  // ↳ Ebenso das Gießen.
            new[]{"pump","coop","weidestall","pond","hive","smoke","lake"}.All(k=>Explanation.All[k].Path!=""&&!Explanation.All[k].Here.StartsWith("Baue",StringComparison.Ordinal)&&!Explanation.All[k].Here.StartsWith("Plane",StringComparison.Ordinal))&&  // ↳ Sieben Anlagen nennen den Bau nur als Weg, im Fenster folgt der Schritt dort.
            Explanation.All.Values.Count(e=>e.Path!="")==31,"Weg ins Fenster in den Anleitungen");  // ↳ Einunddreißig Themen nennen zuerst nur den Weg in ihr Fenster oder Werkzeug, seit dem 23.12. auch Steuern, Versicherung, Hofübergabe, Tagesbuch, Betriebsübersicht, Betriebsregeln, Ursachen und sieben gebaute Anlagen.
        Console.WriteLine($"OK WEGWEISER · {topics.Count} Anleitungen und Ziele · {Valley.Courses.Count} Kurse · Profil, Pause, Neustart und ungültiger Fortschritt · Tasten nach Belegung · Wege ins Fenster getrennt");  // ↳ Meldet Themen, Kurse, die Tasten aus der Belegung (BP-105.07) und die Wege ins Fenster (BP-136.01).
        HashSet<int> rotations=[];  // ↳ Initialisiert rotations mit []
        for(uint seed=1;seed<=200&&rotations.Count<4;seed++){  // ↳ Wiederholt den Schritt, solange seed<=200&&rotations.Count<4
            var v=Valley.Create(seed);var h=v.Hall;  // ↳ Initialisiert v mit Valley.Create(seed)
            if(!rotations.Add(h.Turn))continue;  // ↳ Wechselt zum nächsten Durchlauf, falls !rotations.Add(h.Turn)
            Check(v.Map.Find(v.Home.Door,h.Dock)!=null&&v.Map.Find(v.Home.Door,h.Checkout)!=null&&  // ↳ Prüft „Wände oder Diagonale“
                  !v.Map.Free(h.Counter)&&!v.Map.Free(h.World(43,0))&&!v.Map.Free(h.World(52,7))&&  // ↳ Ergänzt die Argumente von Check
                  !v.Map.Edge(h.World(42,0),h.World(43,1)),"Wände oder Diagonale");  // ↳ Ergänzt die Argumente von Check
            foreach(var p in Valley.RangeGoods.Keys){  // ↳ Verarbeitet jedes p aus Valley.RangeGoods.Keys
                var bay=h.Bay(p);var route=v.Map.Find(v.Home.Door,bay.Access);  // ↳ Initialisiert bay mit h.Bay(p)
                Check(!v.Map.Free(bay.Shelf)&&route!=null&&route.Any(c=>h.Local(c) is {X:43,Z:1 or 2})&&  // ↳ Prüft !v.Map.Free(bay.Shelf)&&route!…
                    route.All(v.Map.Free)&&route.Zip(route.Skip(1),v.Map.Edge).All(e=>e),"Weg zum Regal "+p);  // ↳ Ruft route.All mit v.Map.Free auf
            }  // ↳ Ende von Schleife über Valley.RangeGoods.Keys
            v.StudyCourse("shop");  // ↳ Ruft v.StudyCourse mit "shop" auf
            void Step(int n)=>Check(v.CheckLesson()&&v.HelpState.Steps["shop"]==n,"Lernschritt "+n);  // ↳ Definiert die lokale Funktion Step
            Check(!v.TakeCart(CartSize.Handkorb).Ok&&!v.FetchItem("pea",1).Ok,"Fernzugriff");  // ↳ Prüft „Fernzugriff“
            Accept(v.Order("walk",h.Service));Wait(v,()=>v.Player.At==h.Door||h.Indoors(v.Player.At));v=Reload(v);Drain(v);  // ↳ Prüft den Erfolg von v.Order("walk",h.Service)
            Step(1);Accept(v.TakeCart(CartSize.Handkorb));Step(2);Check(!v.FetchItem("compost",3).Ok,"Handkorb überladen");  // ↳ Ruft Step mit 1 auf
            Accept(v.FetchItem("pea",2));v.Advance(.2);v.Cancel();Drain(v);  // ↳ Prüft den Erfolg von v.FetchItem("pea",2)
            Check(!v.CheckLesson()&&v.InCart("pea")==0&&v.OnShelf("pea")==24,"abgebrochener Zugriff");  // ↳ Prüft „abgebrochener Zugriff“
            Accept(v.FetchItem("pea",2));Wait(v,()=>v.Player.Work>0);v=Reload(v);Drain(v);  // ↳ Prüft den Erfolg von v.FetchItem("pea",2)
            Check(v.Player.At==h.Bay("pea").Access&&v.InCart("pea")==2&&v.OnShelf("pea")==22&&  // ↳ Prüft „Reservierung“
                  v.InStore("pea")==0&&v.F.Money==32&&v.QuoteBasket([new("pea",23)]).Block!="","Reservierung");  // ↳ Verknüpft die Teilausdrücke mit ==
            Check(v.PlanShelf("pea",24) is {Free:22,Cart:2,Baskets:0,Delivery.Missing:0,Shortfall:null}&&  // ↳ Zwei Packungen im eigenen Wagen sind keine Verkäufe.
                  v.SupplyBoard().Single(r=>r.Supplier==Valley.SupplierOf("pea")) is {Held:true,Next:0},"Wagen vor Bezahlung");  // ↳ Schließt eine Vollmeldung für diese Abteilung aus.
            Accept(v.FetchItem("pea",1,true));Drain(v);Accept(v.FetchItem("compost",1));Drain(v);  // ↳ Prüft den Erfolg von v.FetchItem("pea",1,true)
            Step(3);v=Reload(v);var q=v.TillQuote();  // ↳ Ruft Step mit 3 auf
            Check(q.Cost==13.50m&&q.Grams==3235&&q.Millilitres==5105&&!v.PayAtTill(q).Ok&&!v.Checkout(q).Ok,"Kassenort");  // ↳ Prüft „Kassenort“
            Invalid(v,w=>w.Cart!.Lines.Add(new("pea",1)));  // ↳ Ruft Invalid auf
            Invalid(v,w=>w.Cart!.Lines[1]=new("compost",4));  // ↳ Ruft Invalid auf
            Walk(v,h.Checkout);Check(!v.PayAtTill(q with{Cost=.01m}).Ok,"Preisschutz");  // ↳ Ruft Walk auf
            Accept(v.PayAtTill(q));Check(!v.PayAtTill(q).Ok&&v.Cart==null&&v.F.Money==18.50m&&  // ↳ Prüft den Erfolg von v.PayAtTill(q)
                v.InStore("compost")==0&&v.OnShelf("pea")==23&&v.S.Retail!.LastSlip!.Lines.Length==2,"Kassenbeleg");  // ↳ Verknüpft die Teilausdrücke mit ==
            Step(4);v=Reload(v);Accept(v.CollectGoods());  // ↳ Ruft Step mit 4 auf
            Wait(v,()=>v.Player.Work>0);v=Reload(v);  // ↳ Ruft Wait auf
            Check(v.Player.At==h.Dock&&v.InStore("pea")==0,"Verladezone");v.Cancel();Drain(v);v=Reload(v);  // ↳ Prüft „Verladezone“
            Accept(v.CollectGoods());Wait(v,()=>v.PendingPurchase?.OnBoard>0);v=Reload(v);  // ↳ Prüft den Erfolg von v.CollectGoods()
            Step(5);Check(v.InStore("pea")==0&&v.InStore("compost")==0&&v.PendingPurchase!.OnBoard==2,"Transport");  // ↳ Ruft Step mit 5 auf
            Wait(v,()=>v.Player.At==v.Home.Door&&v.Player.Work>0);v=Reload(v);Drain(v);  // ↳ Ruft Wait auf
            Step(6);Check(v.Lesson==null&&v.F.Money==18.50m&&v.InStore("pea")==1&&v.InStore("compost")==1&&v.PendingPurchase==null,"Einlagerung");  // ↳ Ruft Step mit 6 auf
            Accept(v.Order("hoe",new(0,0)));Drain(v);Accept(v.Order("sow",new(0,0),"pea",-2));Drain(v);  // ↳ Prüft den Erfolg von v.Order("hoe",new(0,0))
            Accept(v.Order("feed",new(0,0)));Drain(v);v=Reload(v);  // ↳ Prüft den Erfolg von v.Order("feed",new(0,0))
            Check(v.F.Tiles.Single() is {Crop:"pea",Feed:true}&&v.InStore("pea")==0&&v.InStore("compost")==0,"Verwendung");  // ↳ Prüft „Verwendung“
        }  // ↳ Ende von Zählschleife
        Check(rotations.Count==4,"Dorfvarianten");  // ↳ Prüft „Dorfvarianten“
        Console.WriteLine($"OK MARKTHALLE · 4 Ausrichtungen × {Valley.RangeGoods.Count} Regale · Hof, Schiebetür, Korb, Rückgabe, 13,50 €, Rampe, Entladung, Saat und Kompost");  // ↳ Gibt $"OK MARKTHALLE · 4… aus
        var paid=Valley.Create(37);var work=new TaskOrder("hoe",new(0,0));double rate=paid.Rate(paid.Player,work);  // ↳ Initialisiert paid mit Valley.Create(37)
        Accept(paid.Checkout(paid.QuoteBasket([new("werk.spaten",1)])));var order=paid.PendingPurchase!;  // ↳ Prüft den Erfolg von paid.Checkout(paid.QuoteBasket(…
        Accept(paid.BookCourier(order,0));paid.Cancel(true);paid=Reload(paid);  // ↳ Prüft den Erfolg von paid.BookCourier(order,0)
        Check(!paid.BookCourier(order,0).Ok&&paid.F.Money==7m&&paid.WorkTool(work)==null,"Expressweg");  // ↳ Prüft „Expressweg“
        Wait(paid,()=>paid.PendingPurchase?.OnBoard>0);paid=Reload(paid);Drain(paid);paid=Reload(paid);  // ↳ Ruft Wait auf
        Check(paid.WorkTool(work)?.Id=="werk.spaten"&&paid.InStore("werk.spaten")==1&&paid.F.Money==7m&&  // ↳ Prüft „Werkzeugfreigabe“
            paid.Rate(paid.Player,work)>rate&&paid.Rate(paid.Helper,work)==1,"Werkzeugfreigabe");  // ↳ Verknüpft die Teilausdrücke mit >
        Accept(paid.Finish());Check(!paid.Checkout(paid.QuoteBasket([new("werk.spaten",1)])).Ok,"Keine unnötige Zweitausstattung");  // ↳ Prüft den Erfolg von paid.Finish()
        Console.WriteLine("OK EINZELFAHRT · Spaten 21,50 € + 3,50 € Zustellung, 7 € Rest, Werkzeug erst nach Entladung");  // ↳ Gibt "OK EINZELFAHRT · Spaten 21,50 €… aus
        CourierWindows();  // ↳ Ergänzt die unveränderte Expressfahrt um eine zeitlich festgelegte Teilmenge.
        var plans=Valley.Library.Construction.Plans;  // ↳ Alle Gebäudetypen mit Bauphasen aus Bauphasen.json.
        foreach(var kind in plans.Keys)Make(kind);  // ↳ Baut jeden Gebäudetyp einmal vollständig im Eigenbau und meldet die Baustoffe an den Abgleich der Testnachweise.
        GardenCentre();  // ↳ Läuft nach dem Eigenbau, weil sein Abgleich die Testnachweise der Kübel und der Baustoffe dieser Probe zugleich prüft.
        var claimed=Valley.Library.Cards.Values.Where(e=>e.Evidence.StartsWith("native/TalTests/HallTests.cs · Eigenbau ",StringComparison.Ordinal)).ToArray();  // ↳ Baustoffe mit dem Testnachweis dieser Probe.
        Check(claimed.Length>0&&claimed.All(e=>built.Contains(e.Id)),"Testnachweis ohne Eigenbau");  // ↳ Jeder Beleg verlangt einen Baustoff, den die Probe gekauft und verbaut hat.
        Console.WriteLine($"OK EIGENBAU · {plans.Count} Gebäudetypen · Material, Storno, Umlagern, Teilmontage, Demontage und Inbetriebnahme · {built.Count} Baustoffe nach Bauphasen verbaut, {claimed.Length} davon mit Testnachweis aus dieser Probe");  // ↳ Meldet Umfang und belegte Baustoffe.
    }  // ↳ Ende von Run
    static void CourierWindows(){  // ↳ Der bezahlte Weg darf nur seine eigene Menge und sein eigenes Zeitfenster bedienen.
        var v=Valley.Create(37);v.F.Money=100;int seeds=v.InStore("pea");  // ↳ Keine gebuchte Schicht und ein freier Zugang.
        Accept(v.Checkout(v.QuoteBasket([new("pea",4)])));var order=v.PendingPurchase!;  // ↳ Vier bereits bezahlte Portionen ohne Eingang ins Haus.
        decimal cash=v.F.Money;var initial=ValleyStore.Encode(v);  // ↳ Die Fracht ist noch nicht bezahlt.
        var slot=new CourierSlot(v.F.Day,540,2);  // ↳ Zwei Portionen ab neun Uhr, der Rest bleibt an der Ausgabe.
        foreach(int start in new[]{0,540,780,1020})Check(v.QuoteCourier(order,0,slot with{Start=start},out int time).Ok&&time>0&&time<CourierSlot.Window,"Weg und Ladezeit im Lieferfenster");  // ↳ Jede angebotene Tageszeit ist beim Morgenstart erreichbar.
        foreach(var bad in new[]{slot with{Day=2},slot with{Start=541},slot with{Units=0},slot with{Units=5}})  // ↳ Auch eine tragbare Menge kann größer als der bereits bezahlte Rest sein.
            Check(!v.BookCourier(order,0,bad).Ok,"Ungültige Teilfahrt");  // ↳ Keine Kosten durch unzulässige Angaben.
        Check(v.CourierUnits==4&&initial.SequenceEqual(ValleyStore.Encode(v)),"Reine Lieferauskunft");  // ↳ Gleiche Uhr, Kasse, Belege und Ware.
        Accept(v.BookCourier(order,0,slot));v.Cancel(true);  // ↳ Ein Abbruch darf keinen weiteren kostenpflichtigen Start ermöglichen.
        Check(!v.BookCourier(order,0,slot).Ok&&!v.Hire().Ok&&!v.CollectGoods().Ok&&v.F.Money==cash-Valley.CourierFee,"Mira und Ware einmal gebunden");  // ↳ Keine Doppelvergabe und keine zweite Zahlung.
        v=Reload(v);Invalid(v,w=>w.PendingPurchase!.Slot=slot with{Units=1});  // ↳ Beide Arbeitsaufträge belegen die gewählte Stückzahl.
        Invalid(v,w=>w.PendingPurchase!.Slot=slot with{Start=559});  // ↳ Außerhalb der angebotenen Fenster kann kein Termin gespeichert sein.
        Invalid(v,w=>w.PendingPurchase!.Slot=null);  // ↳ Ein gelöschter Teilbeleg darf keine volle Handladung ergeben.
        v.Advance((slot.Start-v.F.Minutes-.125)/Valley.ClockRate);v=Reload(v);  // ↳ Einen Bruchteil einer Minute vor Beginn laden.
        Check(v.PendingPurchase is {Courier:true,Carrier:1,OnBoard:0,Delivered:0}&&v.Helper.Work==0&&v.InStore("pea")==seeds,"Wartezeit ohne Verladung");  // ↳ Kein vorzeitiger Start durch Laden oder Abbruch.
        v.Advance(.25/Valley.ClockRate);Check(Math.Abs(v.Helper.Work-.125/Valley.ClockRate)<.00001,"Nur die Zeit seit neun Uhr zählt");  // ↳ Auch über die Zeitgrenze hinweg den wirklichen Ladeanteil messen.
        Wait(v,()=>v.PendingPurchase?.OnBoard>0);v=Reload(v);  // ↳ Den aufgeteilten Weg während der Fahrt speichern.
        Check(v.PendingPurchase is {OnBoard:2,Delivered:0}&&v.InStore("pea")==seeds,"Nur zwei unterwegs und noch keine Freigabe");  // ↳ Die Ausgabe ist keine frühzeitige Einlagerung.
        Drain(v);v=Reload(v);var rest=v.PendingPurchase!;  // ↳ Erst die Übergabe gibt die ersten Portionen frei.
        Check(v.F.Minutes<slot.Start+CourierSlot.Window&&rest is {Delivered:2,Courier:false,Slot:null,Carrier:-1}&&  // ↳ Fenster und Reservierung enden mit der Teilabgabe.
            v.InStore("pea")==seeds+2&&v.CourierUnits==2&&!v.BookCourier(rest,2,slot).Ok,"Teilmenge erhalten, altes Zeitfenster vorbei");  // ↳ Kein stiller Anschlussauftrag.
        Accept(v.AssignPickup(rest,2,false,true));Drain(v);v=Reload(v);  // ↳ Den Rest persönlich abholen und die Abrechnung erneut laden.
        Check(v.PendingPurchase==null&&v.InStore("pea")==seeds+4&&v.F.Money==cash-Valley.CourierFee&&  // ↳ Vier Portionen ohne doppelte Zugänge.
            v.F.Log.Expense.GetValueOrDefault("Zustellung")==Valley.CourierFee,"Genau eine Zustellung bezahlt");  // ↳ Keine gesonderte Gebühr für den eigenen Weg.
        var full=ValleyStore.Decode(initial);Accept(full.BookCourier(full.PendingPurchase!,0,new(full.F.Day,0,4)));  // ↳ Sofort und voll nutzt die alte Form.
        Check(Reload(full).PendingPurchase is {Slot:null,Courier:true},"Bisherige Sofortfahrt ohne neue Pflichtwerte");  // ↳ Kein weiterer Wartezustand bei früheren Buchungen.
        Console.WriteLine("OK LIEFERFENSTER · zwei von vier ab neun, erst nach Entladung verfügbar, Rest selbst abgeholt, einmal 3,50 €, Wartezeit und Fahrt nach Laden");  // ↳ Belegt beide Teile des Einkaufs.
    }  // ↳ Ende der Prüfung bezahlter Teilfahrten.
    static void GardenCentre(){  // ↳ Definiert die Aktion GardenCentre
        var v=Valley.Create(263);v.F.Money=5000;  // ↳ Initialisiert v mit Valley.Create(263)
        var pots=Valley.Pots.Keys.Order().ToArray();  // ↳ Initialisiert pots mit ein Array aus Valley.Pots.Keys.Order()
        int start=v.F.Seeds["pea"];  // ↳ Initialisiert start mit v.F.Seeds["pea"]
        int capacity=v.Capacity;  // ↳ Initialisiert capacity mit v.Capacity
        var list=pots.Select(key=>new BasketLine(key,1)).Append(new("bulk.pea",1)).Append(new("sort.discovery",1)).ToArray();  // ↳ Initialisiert list mit ein Array aus pots.Select(key=>new BasketLine(key,1))…
        var ticket=v.QuoteBasket(list);  // ↳ Initialisiert ticket mit v.QuoteBasket(list)
        var estimate=v.EstimateHaul(ticket,false);  // ↳ Initialisiert estimate mit v.EstimateHaul(ticket,false)
        Check(estimate.Block==""&&estimate.Loads.Sum(l=>l.Units)==list.Length&&estimate.Loads.All(l=>l.Grams<=7000&&l.Millilitres<=10000),"Großbestellung");  // ↳ Prüft „Großbestellung“
        Accept(v.Checkout(ticket));  // ↳ Prüft den Erfolg von v.Checkout(ticket)
        var tree=new Site(0,"apple",new(2,3),0,0){Cultivar="sort.discovery"};  // ↳ Initialisiert tree mit ein neues Objekt vom Typ Site
        Check(!v.BuildSite(tree).Ok,"Baum noch im Markt");  // ↳ Prüft „Baum noch im Markt“
        Accept(v.CollectGoods());  // ↳ Prüft den Erfolg von v.CollectGoods()
        for(int i=0;i<5000&&v.Busy;i++){v.Advance(1);if(i%173==0)v=Reload(v);}  // ↳ Wiederholt den Schritt, solange i<5000&&v.Busy
        Check(!v.Busy&&v.PendingPurchase==null&&v.Capacity==capacity&&v.F.Seeds["pea"]==start+6&&pots.All(k=>v.InStore(k)==1),"Verfügbarkeit");  // ↳ Prüft „Verfügbarkeit“
        decimal money=v.F.Money;  // ↳ Initialisiert money mit v.F.Money
        Accept(v.BuildSite(tree));Drain(v);v=Reload(v);  // ↳ Prüft den Erfolg von v.BuildSite(tree)
        Check(v.F.Money==money&&v.InStore("sort.discovery")==0&&v.S.Trees.Count==1,"Jungbaum nicht doppelt bezahlen");  // ↳ Prüft „Jungbaum nicht doppelt bezahlen“
        foreach(var key in pots){  // ↳ Verarbeitet jedes key aus pots
            var kit=new Site(0,"pot",new(0,0),0,0){Display=key};  // ↳ Initialisiert kit mit ein neues Objekt vom Typ Site
            Accept(v.BuildSite(kit));int id=v.At(kit.At)!.Id;  // ↳ Prüft den Erfolg von v.BuildSite(kit)
            Check(v.InStore(key)==0&&!v.BuildSite(kit with{At=new(1,0)}).Ok,"Kübel doppelt");  // ↳ Prüft „Kübel doppelt“
            if(key=="FL-114"){  // ↳ Führt den Zweig aus, wenn key=="FL-114"
                v=Reload(v);Invalid(v,w=>w.S.Sites[w.S.Sites.FindIndex(b=>b.Id==id)]=kit with{Id=id,Display="FL-001"});  // ↳ Setzt v auf Reload(v)
                Accept(v.BuildSite(kit with{At=new(1,0)},id));v=Reload(v);  // ↳ Prüft den Erfolg von v.BuildSite(kit with{At=new(1,0…
            }  // ↳ Ende von Bedingung key=="FL-114"
            Accept(v.Dismantle(id));Check(v.InStore(key)==1&&v.F.Money==money,"Kübel rücklagern");  // ↳ Prüft den Erfolg von v.Dismantle(id)
            Proven.Mark(ContentProof.Centre,"dekor."+key,key);  // ↳ Kübel und Art sind gekauft, geliefert, aufgestellt und eingelagert.
        }  // ↳ Ende von Schleife über pots
        v=Reload(v);Check(v.InStore("sort.discovery")==0&&v.F.Money==money,"Saldo");  // ↳ Setzt v auf Reload(v)
        int proofs=Proven.Settle(ContentProof.Centre);  // ↳ Vergleicht die Testnachweise im Katalog mit den durchgespielten Kübeln und den Baustoffen aus Make.
        Console.WriteLine($"OK GARTENCENTER · {v.Hall.Bays.Count} Artikel, {pots.Length} Topfpflanzen aufgestellt und eingelagert, Saatpack, Discovery · {estimate.Loads.Length} Handtransporte · {proofs} Katalogkarten mit Testnachweis");  // ↳ Meldet Umfang und belegte Karten.
    }  // ↳ Ende von GardenCentre
    static void Lessons(){  // ↳ Definiert die Aktion Lessons
        var v=Valley.Create(263);  // ↳ Initialisiert v mit Valley.Create(263)
        foreach(string key in Valley.Courses.Keys){  // ↳ Verarbeitet jedes key aus Valley.Courses.Keys
            v.StudyCourse(key,true);  // ↳ Ruft v.StudyCourse auf
            Check(v.Lesson==Valley.Courses[key].Steps[0],"falscher Einstieg "+key);  // ↳ Prüft v.Lesson==Valley.Courses[key]…
            Check(v.SkipLesson(),"Schritt überspringen");  // ↳ Prüft „Schritt überspringen“
            v.StudyCourse("");v=Reload(v);v.StudyCourse(key);  // ↳ Ruft v.StudyCourse mit "" auf
            Check(v.HelpState.Progress(key).Skipped==1&&v.HelpState.Steps[key]==1,"übersprungen als Erfolg");  // ↳ Prüft „übersprungen als Erfolg“
            v.StudyCourse(key,true);  // ↳ Ruft v.StudyCourse auf
            Check(v.HelpState.Progress(key).Skipped==0&&v.HelpState.Steps[key]==0,"kein Neustart");  // ↳ Prüft „kein Neustart“
        }  // ↳ Ende von Schleife über Valley.Courses.Keys
        Invalid(v,w=>w.S.Guide!.Help!.Records!["first"]=new(Skipped:7));  // ↳ Ruft Invalid auf
        Invalid(v,w=>w.S.Guide!.Help!.Records!["first"]=new(Recorded:true));  // ↳ Ruft Invalid auf
        Invalid(v,w=>w.S.Guide!.Help!.Records!["unknown"]=new());  // ↳ Ruft Invalid auf
        v.StudyCourse("finance");decimal initial=v.F.Money;  // ↳ Ruft v.StudyCourse mit "finance" auf
        Check(!v.VisitGuideView("night")&&!v.VisitGuideView("water_sample")&&v.VisitGuideView("rules")&&  // ↳ Prüft „Hofkasse im Lernweg“
            v.VisitGuideView("instalments")&&v.VisitGuideView("night")&&v.Lesson==null&&v.Bank.Loan==null&&v.F.Money==initial,"Hofkasse im Lernweg");  // ↳ Ruft v.VisitGuideView mit "instalments" auf
        v.StudyCourse("water");  // ↳ Ruft v.StudyCourse mit "water" auf
        Accept(v.StartWaterBook());Check(v.CheckLesson()&&!v.CheckLesson(),"Probe vorgetäuscht");  // ↳ Prüft den Erfolg von v.StartWaterBook()
        Accept(v.ProbeWater(WaterOrigin.Well,false));v.Cancel();Drain(v);  // ↳ Prüft den Erfolg von v.ProbeWater(WaterOrigin.Well…
        Check(!v.CheckLesson(),"Abbruch zählt als Probe");  // ↳ Prüft „Abbruch zählt als Probe“
        Accept(v.ProbeWater(WaterOrigin.Well,false));Drain(v);v=Reload(v);  // ↳ Prüft den Erfolg von v.ProbeWater(WaterOrigin.Well…
        Check(v.CheckLesson()&&v.Lesson==null&&v.F.Money==initial-.35m,"Probenergebnis verloren");  // ↳ Prüft „Probenergebnis verloren“
        v.StudyCourse("water",true);Check(v.CheckLesson()&&!v.CheckLesson(),"alte Probe zählt erneut");  // ↳ Ruft v.StudyCourse auf
        v.F.Stats["revenue"]=10;v.StudyCourse("sale",true);Check(v.SkipLesson()&&!v.CheckLesson(),"alter Umsatz zählt erneut");  // ↳ Setzt v.F.Stats["revenue"] auf 10
        v.F.Stats["revenue"]+=.01m;Check(v.CheckLesson()&&v.Lesson==null,"neuer Umsatz ignoriert");  // ↳ Ergänzt v.F.Stats["revenue"] um .01m
        Console.WriteLine("OK LERNFORTSCHRITT · alle Kurse, markierte Lücken, Wiederaufnahme, ungültige Daten, alter Umsatz und Wasserprobe mit Abbruch");  // ↳ Gibt "OK LERNFORTSCHRITT · alle Kurse… aus
    }  // ↳ Ende von Lessons
    static void ResumeSowing(){  // ↳ Kontrolliert den Aussaatentwurf vor und nach zwei getrennten Ladungen.
        var v=Valley.Create(263);v.F.Money=500;  // ↳ Der Mischkauf ist bezahlbar.
        Accept(v.PrepareBeds([new(0,0),new(4,0),new(4,4),new(0,4)],PlotStyle.Polygon));Drain(v);  // ↳ Legt ein Beet mit ungleichen Teilflächen an.
        int left=v.At(new(0,0))!.Id;Accept(v.SplitBed(left,false,1));  // ↳ Die erste Kennung belegt nur vier Quadratmeter.
        int right=v.At(new(3,0))!.Id;Accept(v.RememberSowing(right,"pea",1));  // ↳ Die dichte Aussaat soll auf die zwölf Quadratmeter rechts.
        var plan=v.Diary.Sowing!;var original=ValleyStore.Encode(v);  // ↳ Nimmt die gespeicherte Auswahl als Vergleich.
        Check(v.PlanSeed("pea",1,1).Required==2&&v.ReviewSowing().Demand is {Required:6,Missing:6}&&  // ↳ Erkennt das versehentliche Ausweichen auf den kleinen Bereich.
            !v.FinishSeedDraft(plan,true).Ok&&original.SequenceEqual(ValleyStore.Encode(v)),"Saatplan ohne Bestand");  // ↳ Eine Ablehnung bucht und reserviert nichts.
        var areas=Reload(v);areas.F.Seeds["pea"]=4;  // ↳ Vier Portionen reichen nur auf der kleineren der beiden Flächen.
        Check(areas.PlanOpenSeed("pea",1) is {OpenBeds:2,Required:8,Fits:1,Minimum:2,NextNeed:6,Missing:4},"Gleich viele Portionen für ungleiche Flächen");  // ↳ Prüft die Reichweite in der bisherigen Reihenfolge.
        Accept(areas.Order("sow",areas.By(left)!.At,"pea",1));areas=Reload(areas);  // ↳ Bindet die erste Fläche und die dafür nötige Saat.
        Check(areas.PlanOpenSeed("pea",1) is {OpenBeds:1,Required:6,Free:2,Fits:0,Minimum:6,Missing:4},"Reservierten Bereich oder Vorrat zweimal gezählt");  // ↳ Nur der große Bereich bleibt offen.
        var reversed=Reload(v);Accept(reversed.JoinBed(left));Accept(reversed.SplitBed(left,false,3));reversed.F.Seeds["pea"]=4;  // ↳ Der größere Bereich kommt jetzt zuerst.
        Check(reversed.PlanOpenSeed("pea",1) is {Required:8,Fits:0,Minimum:2,NextNeed:6},"Kleineren Bereich ungefragt vorgezogen");  // ↳ Die kleinere Fläche darf nur ausdrücklich gewählt werden.
        foreach(var bad in new[]{plan with{Density=2},plan with{Crop="unbekannt"},plan with{Crop=null!}}){  // ↳ Trifft ungültige Abstände sowie fehlende und fremde Kulturen.
            Check(!v.RememberSowing(right,bad.Crop,bad.Density).Ok&&v.Diary.Sowing==plan,"Ungültige Eingabe ersetzt den Saatplan");  // ↳ Bewahrt die vorherige gültige Wahl.
            Invalid(v,x=>x.Diary.Sowing=bad);  // ↳ Der Speicherprüfer muss beschädigte Entwürfe weiterhin ablehnen.
            var damaged=Reload(v);damaged.Diary.Sowing=bad;  // ↳ Prüft den Fehler im laufenden Spiel unabhängig vom Speichern.
            Check(damaged.ReviewSowing().Demand==null&&!damaged.FinishSeedDraft(bad,true).Ok&&!damaged.Busy,"Ungültiger Saatplan freigegeben");  // ↳ Vorschau und Auftrag bleiben auch ohne gültigen Katalogeintrag gesperrt.
        }  // ↳ Ende der ungültigen Eingaben.
        var changed=Reload(v);Accept(changed.JoinBed(left));changed=Reload(changed);  // ↳ Vereint das Beet während des Einkaufs.
        Check(changed.ReviewSowing().Demand==null&&!changed.FinishSeedDraft(plan,true).Ok,"Vereinte Fläche ersetzt das Ziel");  // ↳ Die Hauptfläche ist kein Ersatz.
        Accept(changed.RememberSowing(left,"pea",1));Accept(changed.SplitBed(left,false,2));  // ↳ Die Hauptkennung überlebt eine erneute Aufteilung.
        Check(Reload(changed).ReviewSowing().Demand==null,"Geänderte Teilfläche trotz gleicher Kennung");  // ↳ Der gespeicherte Ausschnitt muss passen.
        var ahead=Reload(v);int units=ahead.OnDisplay("bulk.pea")+1;  // ↳ Rechnet unbezahlte Lieferzusagen separat.
        Accept(ahead.PlacePreorder(ahead.QuotePreorder("bulk.pea",units)));ahead=Reload(ahead);  // ↳ Speichert eine echte Vorbestellung über ganze Packungen.
        Check(ahead.ReviewSowing() is {Demand:{Free:0,Missing:0,Ordered:0},Preordered:var n}&&n==6*units&&!ahead.FinishSeedDraft(plan,true).Ok,"Vorbestellung als Vorrat");  // ↳ Vermeidet Doppelkauf und verfrühte Aussaat.
        Check(ahead.PlanOpenSeed("pea",1) is {Free:0,Missing:0,Fits:0,Preordered:var portions,Target.Length:0}&&portions==6*units,"Vorbestellte Großpackung nochmals empfohlen");  // ↳ Vergleicht die freie Planung mit dem gemerkten Beet.
        Accept(ahead.CancelPreorder("bulk.pea"));ahead=Reload(ahead);  // ↳ Prüft die Rücknahme ohne Kapitalbewegung.
        Check(ahead.PlanOpenSeed("pea",1) is {Missing:8,Preordered:0}&&ahead.F.Money==v.F.Money,"Stornierte Saat angerechnet");  // ↳ Nach dem Storno fehlt wieder die ganze Menge.
        var order=v.QuoteBasket([new("pea",1),new("compost",3),new("bulk.pea",1)]);  // ↳ Der Kompost trennt Einzelsaat und Sechserpack auf dem Transport.
        decimal paid=v.F.Money-order.Cost;Accept(v.Checkout(order));v=CheckedReload(v,Check);  // ↳ Belegt eine einzige Zahlung.
        Accept(v.CollectGoods(repeat:false));Wait(v,()=>v.PendingPurchase is {OnBoard:>0});v=CheckedReload(v,Check);  // ↳ Setzt die angefangene Ladung nach dem Laden fort.
        Check(v.ReviewSowing().Demand is {Free:0,Ordered:7,Missing:0},"Saat auf dem Rückweg");  // ↳ Ware unterwegs ist nicht frei.
        Drain(v);v=CheckedReload(CheckedReload(v,Check),Check);  // ↳ Lädt den Zwischenstand nach der ersten Teilabholung zweimal.
        Check(v.Diary.Sowing==plan&&v.ReviewSowing().Demand is {Free:1,Ordered:6,Missing:0}&&  // ↳ Nur die bezahlte Restpackung bleibt offen.
            !v.FinishSeedDraft(plan,true).Ok&&!v.Busy&&v.F.Money==paid,"Teilabholung doppelt gezählt");  // ↳ Keine automatische Bestellung und keine Aussaat.
        Accept(v.CollectGoods());Drain(v);v=CheckedReload(v,Check);  // ↳ Erst nach der Entladung stehen alle sieben Portionen bereit.
        Check(v.PlanOpenSeed("pea",1) is {Free:7,Ordered:0,Missing:1,Fits:1},"Gelieferte Teilladung blieb offen");  // ↳ Bezahlt und entladen zählt ausschließlich als Vorrat.
        Console.WriteLine("OK SAATREICHWEITE · 4 und 12 m² in beiden Reihenfolgen, Reservierung, Vorbestellung, Storno und Teilabholung");  // ↳ Kennzeichnet die gemeinsame Bedarfsrechnung.
        var occupied=Reload(v);Accept(occupied.Order("sow",occupied.By(right)!.At,"pea",0));  // ↳ Plant zwischenzeitlich eine andere Dichte auf derselben Fläche.
        Check(!occupied.RememberSowing(right,"radish",0).Ok&&occupied.Diary.Sowing==plan,"Laufende Aussaat überschreibt den gemerkten Plan");  // ↳ Auch vor dem ersten Keimling ist die Fläche schon vergeben.
        Check(occupied.ReviewSowing().Demand==null,"Bereich bereits verplant");Drain(occupied);occupied=Reload(occupied);  // ↳ Sowohl ein offener Auftrag als auch eine Kultur müssen sperren.
        Check(occupied.ReviewSowing().Block.Contains("belegt")&&!occupied.FinishSeedDraft(plan,true).Ok,"Belegte Fläche");  // ↳ Nennt die Ursache und erhält die Kultur.
        Accept(occupied.FinishSeedDraft(plan,false));Check(occupied.Diary.Sowing==null&&occupied.F.Money==paid,"Plan verwerfen");  // ↳ Das Verwerfen berührt die Zahlung nicht.
        var switched=Reload(v);Accept(switched.RememberSowing(right,"radish",0));switched=CheckedReload(switched,Check);  // ↳ Wechselt die Kultur und das Muster bei gleicher Zielkennung.
        var current=switched.Diary.Sowing!;var snapshot=ValleyStore.Encode(switched);  // ↳ Beide Kulturen sind nun verfügbar.
        Check(!switched.FinishSeedDraft(plan,true).Ok&&!switched.FinishSeedDraft(plan,false).Ok&&snapshot.SequenceEqual(ValleyStore.Encode(switched)),"Alte Freigabe nach Kulturwechsel");  // ↳ Der vorige Dialog darf weder aussäen noch den neuen Plan löschen.
        Accept(switched.FinishSeedDraft(current,true));Drain(switched);switched=CheckedReload(switched,Check);  // ↳ Säen darf erst die neue Freigabe.
        Check(switched.F.Find(right) is {Crop:"radish",Density:0}&&switched.FreeSeed("pea")==7&&switched.F.Money==paid,"Falsche Saat nach Kulturwechsel");  // ↳ Die gekauften Erbsen und der Kassenstand bleiben unberührt.
        Console.WriteLine("OK SAATPLANWECHSEL · belegtes Ziel, ungültige Eingaben und veraltete Freigabe gesperrt, nur neue Kultur gesät");  // ↳ Belegt die zusätzlichen Gegenproben.
        Accept(v.Order("sow",v.By(left)!.At,"pea",0));  // ↳ Bindet eine Portion auf der Nachbarfläche.
        Check(v.ReviewSowing() is {Demand:{Free:6,Ordered:0,Missing:0},Block:""},"Gebundene Saat");  // ↳ Genau sechs Portionen bleiben für die rechte Fläche.
        Accept(v.FinishSeedDraft(plan,true));Check(!v.FinishSeedDraft(plan,true).Ok,"Doppelter Auftrag");  // ↳ Fordert eine ausdrückliche und einmalige Freigabe.
        Drain(v);v=CheckedReload(v,Check);  // ↳ Speichert den ausgeführten Auftrag.
        Check(v.F.Find(right) is {Crop:"pea",Density:1}&&v.F.Find(left) is {Crop:"pea",Density:0}&&v.FreeSeed("pea")==0&&v.F.Money==paid&&v.Diary.Sowing==null,"Ausgeführte Aussaat");  // ↳ Erhält beide unterschiedlichen Abstände und den Kassenstand.
        Console.WriteLine("OK SAATWIEDEREINSTIEG · 12 m² statt 4 m², Vorbestellung, Teilabholung 1 + 6, zweimal geladen, Teilung, Belegung und Freigabe");  // ↳ Nennt die geprüften Gegenfälle.
    }  // ↳ Ende der Probe zur Saatplanung.
    static void SeedPlans(){  // ↳ Definiert die Aktion SeedPlans
        var v=Valley.Create(263);  // ↳ Initialisiert v mit Valley.Create(263)
        var original=ValleyStore.Encode(v);  // ↳ Initialisiert original mit ValleyStore.Encode(v)
        var crops=Valley.RangeGoods.Values.Where(p=>p.Kind==SupplyKind.Saatgut&&!Valley.IsTradeVariety(p.Key)).ToList();  // ↳ Saat der Grundkulturen. Handelssorten haben keine Großpackung und prüft TradeSeedTests.
        int n=0;  // ↳ Initialisiert n mit 0
        foreach(var crop in crops){  // ↳ Verarbeitet jedes crop aus crops
            string key=crop.Key;  // ↳ Initialisiert key mit crop.Key
            string pack="bulk."+key;  // ↳ Initialisiert pack mit "bulk."+key
            decimal unit=v.ShelfPrice(key,1);  // ↳ Initialisiert unit mit v.ShelfPrice(key,1)
            // Reference enumerates every possible combination independently of the planner.
            var options=(from a in Enumerable.Range(0,v.OnShelf(key)+1)  // ↳ Initialisiert options mit ein Array aus (from a in Enumerable.Range(0,v.OnShelf…
                         from b in Enumerable.Range(0,v.OnShelf(pack)+1)  // ↳ Ergänzt die Argumente von (from a in Enumerable.Range…
                         let price=decimal.Round(unit*a*(a>=10?.90m:a>=5?.95m:1m),2,MidpointRounding.AwayFromZero)  // ↳ Ergänzt die Argumente von (from a in Enumerable.Range…
                                  +b*decimal.Round(unit*6*.95m,2,MidpointRounding.AwayFromZero)  // ↳ Ergänzt die Argumente von (from a in Enumerable.Range…
                         select (units:a+6*b,bags:a+b,price)).ToArray();  // ↳ Ergänzt die Argumente von (from a in Enumerable.Range…
            foreach(int density in new[]{-2,-1,0,1})  // ↳ Verarbeitet jedes density aus new[]{-2,-1,0,1}
                foreach(int plots in new[]{1,3,5,6,9,10,12,17,24,29,60,74}){  // ↳ Verarbeitet jedes plots aus new[]{1,3,5,6,9,10,12,17,24,29,60,74}
                    var d=v.PlanSeed(key,density,plots);  // ↳ Initialisiert d mit v.PlanSeed(key,density,plots)
                    int need=Math.Max(0,plots*(density==1?2:1)-v.FreeSeed(key));  // ↳ Initialisiert need mit den größeren Wert aus (0,plots*(density==1?2:1)-v.FreeSeed(key))
                    var best=options.Where(o=>o.units<=need).OrderByDescending(o=>o.units).ThenBy(o=>o.price).ThenBy(o=>o.bags).First();  // ↳ Initialisiert best mit options.Where(o=>o.units<=need)…
                    Check(d.Missing==need&&d.Uncovered==need-best.units&&d.Price==best.price&&d.Target.Sum(l=>l.Units)==best.bags&&  // ↳ Prüft d.Missing==need&&d.Uncovered=…
                        d.Target.Sum(l=>l.Units*(l.Key==key?1:6))==best.units,"Preisstufen und Gebinde "+key+" "+plots);  // ↳ Verknüpft die Teilausdrücke mit ==
                    n++;  // ↳ Erhöht n um eins
                }  // ↳ Ende von Schleife über new[]{1,3,5,6,9,10,12,17,24…
        }  // ↳ Ende von Schleife über crops
        Check(ValleyStore.Encode(v).SequenceEqual(original),"Berechnung veränderte Welt");  // ↳ Prüft „Berechnung veränderte Welt“
        v.F.Money=500;  // ↳ Setzt v.F.Money auf 500
        var list=new BasketLine[]{new("bulk.pea",2),new("pea",1)};  // ↳ Initialisiert list mit new BasketLine[]{new("bulk.pea",2),new…
        Accept(v.Checkout(v.QuoteBasket(list)));  // ↳ Prüft den Erfolg von v.Checkout(v.QuoteBasket(list))
        Check(v.PlanSeed("pea",1,7) is {Ordered:13,Missing:1,Free:0},"bezahlte Packungen");  // ↳ Prüft „bezahlte Packungen“
        Accept(v.CollectGoods());Wait(v,()=>v.PendingPurchase is {OnBoard:>0});v=Reload(v);  // ↳ Prüft den Erfolg von v.CollectGoods()
        Check(v.PlanSeed("pea",0,15) is {Ordered:13,Missing:2,Free:0},"Saat auf Tour");  // ↳ Prüft „Saat auf Tour“
        Drain(v);Accept(v.Order("hoe",new(0,0)));Drain(v);  // ↳ Ruft Drain mit v auf
        Check(v.PlanSeed("pea",0,15) is {Ordered:0,Missing:2,Free:13,OpenBeds:1},"Saat nach Entladung");  // ↳ Prüft „Saat nach Entladung“
        Accept(v.Order("sow",new(0,0),"pea",1));  // ↳ Prüft den Erfolg von v.Order("sow",new(0,0),"pea",1)
        Check(v.PlanSeed("pea",0,15) is {Free:11,OpenBeds:0,Missing:4},"doppelt verplante Saat");  // ↳ Prüft „doppelt verplante Saat“
        Drain(v);Walk(v,v.Hall.Service);Accept(v.TakeCart(CartSize.Handkorb));Accept(v.FetchItem("pea",2));Drain(v);  // ↳ Ruft Drain mit v auf
        Check(v.PlanSeed("pea",0,15) is {Free:11,Basket:2,Missing:2} d2&&d2.Target.Single()==new BasketLine("pea",4),"Wageninhalt");  // ↳ Prüft „Wageninhalt“
        Console.WriteLine($"OK SAATBEDARF · {n} Vergleiche · {crops.Count} Kulturen, 4 Pflanzmuster, Rabatte, Packungen, Fracht, Reservierung");  // ↳ Gibt $"OK SAATBEDARF · {n} Vergleiche… aus
    }  // ↳ Ende von SeedPlans
    // BP-065.12 · Ornamental plants follow the planting season. Paid goods and the cart keep their packs.
    static Valley OnDate(int season,int date){  // ↳ Definiert OnDate mit Rückgabetyp Valley
        var v=Valley.Create(263);v.F.Options.Length=7;v.F.Money=500;  // ↳ Initialisiert v mit Valley.Create(263)
        while(v.F.Season!=season||v.F.Date<date)Accept(v.Finish());  // ↳ Wiederholt den Block, solange v.F.Season!=season||v.F.Date<date
        return Reload(v);  // ↳ Liefert Reload(v)
    }  // ↳ Ende von OnDate
    static void ShelfSaleChecks(){  // ↳ Beobachtet die Regalentscheidung vor dem Saisonschluss im Frühling und Herbst.
        var start=Valley.Create(263);start.F.Options.Length=7;start.F.Money=500;  // ↳ Fünfter Frühlingstag vor zwei regulären Aktionstagen.
        Accept(start.SaveBasket([new("pea",1)]));  // ↳ Ein aktiver Fachmarkt hat die Saison ab Beginn beobachtet.
        while(start.F.Day<4)Accept(start.Finish());  // ↳ Zwischenstand vor der Entscheidung für eine Alternative mit geringerem Vorrat sichern.
        var v=Reload(start);Accept(v.Finish());  // ↳ Jetzt kommen ausschließlich Gehölze und Sträucher vor der Sommerpause in Frage.
        var key=v.S.Retail!.Surplus!.Key;var article=Valley.RangeGoods[key];  // ↳ Die Entscheidung muss auf das volle Regal genau eines Artikels fallen.
        var same=Valley.RangeGoods.Values.First(p=>p.Key!=key&&p.Kind==article.Kind);  // ↳ Eine gleichartige Pflanze bekommt keinen Mitnahmeeffekt.
        Check(v.OnShelf(key)==2&&v.Off(key)==10&&v.Off(same.Key)==0&&v.BargainFor(key)?.ShelfKey==key&&  // ↳ Die Regalaktion ist auf die gewählte Sorte beschränkt.
            Valley.RangeGoods.Keys.Count(v.ShelfSaleFor)==1&&v.BargainBoard().First().Contains(article.Name),"Einzelner Restposten vor der Sommerpause");  // ↳ Das Angebot ist im Lieferplan auffindbar.
        var old=Reload(v);old.S.Retail!.Surplus=null;old=Reload(old);  // ↳ Ein Spielstand ohne Auswahl erhält nach dem Laden keine rückwirkende Aktion.
        Check(old.Off(key)==0&&!old.ShelfSaleFor(key),"Keine nachträgliche Preissenkung im Altstand");  // ↳ Vorhandene Bestellungen bleiben unberührt.
        Invalid(v,x=>x.S.Retail!.Surplus=new(x.F.Day-1,key));  // ↳ Ein alter Aktionsbeleg darf nicht weiterwirken.
        Invalid(v,x=>x.S.Retail!.Surplus=new(x.F.Day,"pea"));  // ↳ Ganzjahresware kann nicht vor einer Saisonpause stehen.
        var occupied=Reload(start);Accept(occupied.Checkout(occupied.QuoteBasket([new(key,1)])));  // ↳ Eine bereits abgesetzte Pflanze scheidet bei gleicher Kalenderlage aus.
        Accept(occupied.Finish());occupied=Reload(occupied);  // ↳ Der reale Verkauf bestimmt die folgende Entscheidung.
        Check(occupied.S.Retail!.Surplus is {} other&&other.Key!=key&&occupied.OnShelf(key)==1&&occupied.Off(key)==0,"Abverkauf vor Bestandsaktion");  // ↳ Ein einzelner verbliebener Topf gilt nicht als voller Überbestand.
        var single=Euro.Round(v.ListPrice(key,1)*.90m);var pair=Euro.Round(v.ListPrice(key,2)*.90m);  // ↳ Rechnet unabhängig auf den Cent für Einzel- und Gesamtbeleg.
        decimal cash=v.F.Money,capital=v.S.Retail.Capital;var offer=v.QuoteBasket([new(key,2)]);  // ↳ Beide Kassen vor der Übernahme festhalten.
        Check(offer.Cost==pair&&v.BasketParts(offer).Single().Sum(t=>t.Amount)==pair&&v.ShelfPrice(key,1)==single,"Beide Töpfe im Aktionsbeleg");  // ↳ Dieselbe Summe steht in der Preisaufschlüsselung.
        Accept(v.Checkout(offer));v=Reload(v);  // ↳ Beide verkauften Töpfe dürfen keinen zweiten Posten aktivieren.
        Check(v.OnShelf(key)==0&&v.ShelfSaleFor(key)&&v.PendingPurchase!.Lines.Single().Price==pair&&  // ↳ Die bezahlte Ware liegt unabhängig vom leeren Regal an der Ausgabe.
            v.F.Money==cash-pair&&v.S.Retail!.Capital==capital+pair,"Aktionspreis nach Laden auf beiden Konten");  // ↳ Das Kapital des Händlers steigt um die volle Zahlung.
        Accept(v.Finish());v=Reload(v);  // ↳ Der nächste Tag wechselt zum regulären Saisonschluss.
        Check(v.S.Retail!.Surplus==null&&v.Off(key)==25&&v.PendingPurchase!.Lines.Single().Price==pair,"Kein gestapelter Rabatt und kein neuer Abholpreis");  // ↳ Der alte Beleg wird nicht auf den neuen Rabatt umgerechnet.
        while(v.F.Day<19){v.F.Forecast="cloud";Accept(v.Finish());}  // ↳ Am fünften Herbsttag endet der Verkauf der milden Saisonpflanzen in zwei Tagen.
        var autumn=v.S.Retail!.Surplus!.Key;v.F.Forecast="cloud";  // ↳ Die zweitägige Lieferzeit reicht noch für eine Vorbestellung.
        var request=v.QuotePreorder(autumn,3);  // ↳ Zusätzliche Pflanzen werden nicht aus dem Überbestand geliefert.
        Check(v.Off(autumn)==10&&request.Block==""&&request.Price==v.ListPrice(autumn,3),"Keine Regalermäßigung auf nachbestellte Ware");  // ↳ Die zwei Regaltöpfe bleiben unberührt.
        Accept(v.PlacePreorder(request));v=Reload(v);  // ↳ Anfrage und Rabatt können am selben Tag nebeneinander bestehen.
        Check(v.PreorderOf(autumn)?.Price==request.Price&&v.ShelfSaleFor(autumn)&&v.OnShelf(autumn)==2,"Vorbestellung und Regal getrennt");  // ↳ Der Preis für Lieferantenware bleibt fest.
        Console.WriteLine("OK RESTPOSTEN · volle und angebrochene Pflanzregale, Einzelpreis, zwei Töpfe, Altstand, Laden, Kassen und Vorbestellung");  // ↳ Belegt nur das tatsächlich getestete Saisonfenster.
    }  // ↳ Ende der Gegenprobe zur Nachfrage.
    static void SeasonalRange(){  // ↳ Definiert die Aktion SeasonalRange
        string herb=Valley.RangeGoods.Values.First(p=>p.Kind==SupplyKind.Kräuter).Key;  // ↳ Initialisiert herb mit Valley.RangeGoods.Values.First(p=>p.Kind=…
        string shrub=Valley.RangeGoods.Values.First(p=>p.Kind==SupplyKind.Sträucher).Key;  // ↳ Initialisiert shrub mit Valley.RangeGoods.Values.First(p=>p.Kind=…
        Check(Valley.OfferSeasons(SupplyKind.Saatgut).Count==4&&Valley.OfferSeasons(SupplyKind.Bauteile).Count==4&&  // ↳ Prüft „Sortimentsplan“
              Valley.OfferSeasons(SupplyKind.Obstbäume).Count==4&&  // ↳ Verknüpft die Teilausdrücke mit ==
              !Valley.OfferSeasons(SupplyKind.Kräuter).Contains(3)&&!Valley.OfferSeasons(SupplyKind.Gehölze).Contains(1)&&  // ↳ Ergänzt die Argumente von Check
              Enumerable.Range(0,4).All(season=>Valley.Pots.Values.Any(p=>Valley.OfferSeasons(p.Section).Contains(season))),"Sortimentsplan");  // ↳ Ruft All auf
        var v=OnDate(1,1);  // ↳ Initialisiert v mit OnDate(1,1)
        string summer=v.SeasonBlock(shrub);  // ↳ Initialisiert summer mit v.SeasonBlock(shrub)
        Check(v.F.Season==1&&v.InSeason(herb)&&v.InSeason("sort.discovery")&&!v.InSeason(shrub)&&v.OnDisplay(shrub)==0&&  // ↳ Prüft „Sommersortiment mit Obstbaum“
              summer.Contains("Sommer")&&summer.Contains("Herbst")&&v.QuoteBasket([new(shrub,1)]).Block==summer&&  // ↳ Sucht "Sommer" in summer
              v.QuoteBasket([new("sort.discovery",1)]).Block=="","Sommersortiment mit Obstbaum");  // ↳ Verknüpft die Teilausdrücke mit ==
        v=OnDate(2,7);  // ↳ Setzt v auf OnDate(2,7)
        Check(v.F.Season==2&&v.InSeason(herb)&&v.InSeason(shrub)&&v.OnDisplay(herb)==v.OnShelf(herb),"Herbstsortiment");  // ↳ Prüft „Herbstsortiment“
        var paid=v.QuoteBasket([new(herb,1),new("pea",1)]);  // ↳ Initialisiert paid mit v.QuoteBasket([new(herb,1),new("pea",1)])
        Accept(v.Checkout(paid));Accept(v.Finish());v=Reload(v);  // ↳ Prüft den Erfolg von v.Checkout(paid)
        string off=v.SeasonBlock(herb);  // ↳ Initialisiert off mit v.SeasonBlock(herb)
        Check(v.F.Season==3&&!v.InSeason(herb)&&v.InSeason(shrub)&&v.InSeason("sort.discovery")&&v.InSeason("pea")&&  // ↳ Prüft „Winter entzieht bezahlte Ware“
              v.OnDisplay(herb)==0&&v.OnShelf(herb)>0&&off.Contains("Winter")&&off.Contains("Frühling")&&  // ↳ Verknüpft die Teilausdrücke mit ==
              v.QuoteBasket([new(herb,1)]).Block!=""&&v.PendingPurchase!.Lines.Any(l=>l.Key==herb),"Winter entzieht bezahlte Ware");  // ↳ Verknüpft die Teilausdrücke mit !=
        Accept(v.CollectGoods());Drain(v);v=Reload(v);  // ↳ Prüft den Erfolg von v.CollectGoods()
        Check(v.PendingPurchase==null&&v.InStore(herb)==1,"Bezahlte Topfpflanze geliefert");  // ↳ Prüft „Bezahlte Topfpflanze geliefert“
        v=OnDate(2,7);  // ↳ Setzt v auf OnDate(2,7)
        Walk(v,v.Hall.Service);Accept(v.TakeCart(CartSize.Einkaufswagen));Accept(v.FetchItem(herb,1));Drain(v);  // ↳ Ruft Walk auf
        Check(v.InCart(herb)==1,"Wagen im Herbst");  // ↳ Prüft „Wagen im Herbst“
        Accept(v.Finish());v=Reload(v);  // ↳ Prüft den Erfolg von v.Finish()
        var take=v.FetchItem(herb,1);  // ↳ Initialisiert take mit v.FetchItem(herb,1)
        Check(v.F.Season==3&&v.InCart(herb)==1&&!take.Ok&&take.Message==v.SeasonBlock(herb)&&  // ↳ Prüft „Wageninhalt bleibt, Regal geschlossen“
              v.TillQuote().Block==""&&v.QuoteBasket([new(herb,2)]).Block==v.SeasonBlock(herb),"Wageninhalt bleibt, Regal geschlossen");  // ↳ Verknüpft die Teilausdrücke mit ==
        Accept(v.SaveBasket([new(herb,2),new("pea",1)]));  // ↳ Prüft den Erfolg von v.SaveBasket([new(herb,2),new…
        var tour=v.PlanShopping(split:true);  // ↳ Initialisiert tour mit v.PlanShopping(split:true)
        Check(tour.Gaps.Single() is {Reason:ShoppingBarrier.Season,Held:1,Selected:0,Open:1}&&tour.Picks.Single().Key=="pea","Rundgang ohne Saisonware");  // ↳ Prüft „Rundgang ohne Saisonware“
        Walk(v,v.Hall.Checkout);Accept(v.PayAtTill(v.TillQuote()));  // ↳ Ruft Walk auf
        Check(v.PendingPurchase!.Lines.Single() is {Units:1}&&v.PendingPurchase.Lines[0].Key==herb,"Wagen bezahlt");  // ↳ Prüft „Wagen bezahlt“
        var next=OnDate(2,7);int spring=next.F.Day+8;  // ↳ Nach dem letzten Herbsttag folgen genau sieben Wintertage.
        int units=Valley.RangeGoods[herb].Refill+1;  // ↳ Der Fehlbestand übersteigt eine Nachtladung.
        Accept(next.Checkout(next.QuoteBasket([new(herb,units)])));  // ↳ Die Bestellung bezahlt der Hof zum tatsächlichen Saisonpreis.
        decimal price=next.PendingPurchase!.Lines.Single().Price,capital=next.S.Retail!.Capital;  // ↳ Abholung und Markteinkauf sind getrennte Vorgänge.
        for(int day=next.F.Day;day<spring;day++){  // ↳ Prüft die Pause bis zum ersten Verkaufsmorgen.
            next.F.Forecast="cloud";var outlook=next.Outlook(herb);  // ↳ Schnee bleibt der eigenen Transportprobe vorbehalten.
            Check(outlook.Next==spring&&outlook.Units==units-1&&outlook.Missing==units&&next.S.Retail!.Capital==capital,"Keine vorzeitige Saisonbuchung");  // ↳ Der Händler hat bislang nichts bezahlt.
            if(day<spring-2)Check(outlook.Resume==spring-2&&outlook.Tonight==0&&outlook.Later==units&&outlook.OnOrder==0,"Winterpause");  // ↳ Abfahrt erst zwei Tage vor dem Verkauf.
            else Check(outlook.Resume==0&&outlook.Tonight==(day==spring-2?units-1:1)&&outlook.OnOrder+outlook.Tonight+(day==spring-2?1:0)==units,"Teilbestellung mit Vorlauf");  // ↳ Nach der ersten Ladung bleibt nur ein Stück offen.
            Accept(next.Finish());next=Reload(next);  // ↳ Keine gesonderte Speicherung eines unbestätigten Lieferplans nötig.
        }  // ↳ Beginn des Verkaufsfensters.
        Check(next.InSeason(herb)&&next.Outlook(herb) is {OnOrder:1,Missing:1}&&next.PendingPurchase!.Lines.Single().Price==price&&  // ↳ Der Hof hat weiterhin seinen vollständigen bezahlten Abholbeleg.
            next.S.Retail!.Capital==capital-(units-1)*next.SupplierUnitCost(herb),"Frühjahrsbeginn mit Teilmenge");  // ↳ Der Markt zahlt erst beim tatsächlichen Wareneingang.
        next.F.Forecast="cloud";Accept(next.Finish());next=Reload(next);  // ↳ Die zweite Ladung folgt am nächsten Morgen.
        Check(next.Outlook(herb).Missing==0&&next.S.Retail!.Capital==capital-units*next.SupplierUnitCost(herb),"Keine doppelte Beschaffung");  // ↳ Erst jetzt ist das Regal wieder vollständig befüllt.
        Console.WriteLine("OK SAISONVORLAUF · Winterpause, erste Teilmenge zum Frühjahr, Restladung, Laden, Marktgeld und alter Hofbeleg");  // ↳ Meldet nur die geprüften Wege.
        Console.WriteLine($"OK SAISONSORTIMENT · {Valley.RangeGoods[herb].Name} im Winter und {Valley.RangeGoods[shrub].Name} im Sommer nicht im Regal · Obstbäume ganzjährig · bezahlte Ware und Wageninhalt bleiben · Rundgang meldet den Saisongrund");  // ↳ Gibt $"OK SAISONSORTIMENT · {Valley… aus
    }  // ↳ Ende von SeasonalRange
    // BP-065.10 · Households walk to the rack themselves. Whoever gets there first takes the last pack.
    static bool Near(Agent a,Cell c,int cells)=>Math.Abs(a.At.X-c.X)+Math.Abs(a.At.Z-c.Z)<=cells;  // ↳ Near liefert Math.Abs(a.At.X-c.X)+Math.Abs(a.At.Z-c.Z)<…
    // Der erste Dorfeinkauf soll ein Kraut aus der Staudengärtnerei treffen: zwei Tage Lieferzeit, eine Packung je Nacht.
    // Der Wunsch hängt am ganzen Sortiment. Neue Kulturen verschieben ihn, deshalb sucht die Probe ab Tal 263 das erste passende Tal.
    static readonly uint HerbWorld=Enumerable.Range(263,200).Select(n=>(uint)n).First(seed=>  // ↳ Erstes Tal ab 263 mit genau einem Kräuterwunsch
        Valley.Create(seed).VillageVisit(0) is (>=2,[var k])&&Valley.RangeGoods[k].Kind==SupplyKind.Kräuter);  // ↳ Haushalt ab Nummer 2, ein einziger Wunsch aus den Kräutern
    static (Valley v,int who,string key) LastPack(){  // ↳ Definiert LastPack mit Rückgabetyp (Valley v,int who,string key)
        var v=Valley.Create(HerbWorld);v.F.Money=1000;  // ↳ Tal, in dem der erste Haushalt ein Kraut aus der Staudengärtnerei wünscht
        var (who,wanted)=v.VillageVisit(0);  // ↳ Setzt var (who,wanted) auf v.VillageVisit(0)
        Check(who>=2&&wanted.Length==1,"Dorfeinkauf geplant");  // ↳ Prüft „Dorfeinkauf geplant“
        string key=wanted[0];  // ↳ Initialisiert key mit wanted[0]
        Accept(v.Checkout(v.QuoteBasket([new(key,v.OnShelf(key)-1)])));  // ↳ Prüft den Erfolg von v.Checkout(v.QuoteBasket([new…
        Accept(v.SaveBasket([new(key,1)]));  // ↳ Prüft den Erfolg von v.SaveBasket([new(key,1)])
        Walk(v,v.Hall.Service);Accept(v.TakeCart(CartSize.Einkaufswagen));  // ↳ Ruft Walk auf
        Check(v.F.Minutes<620&&v.OnShelf(key)==1&&v.VillageTakings==0&&v.HallGuests.Count==0,"letzter Posten vor dem Dorfeinkauf");  // ↳ Prüft „letzter Posten vor dem Dorfeinkauf“
        return (v,who,key);  // ↳ Liefert (v,who,key)
    }  // ↳ Ende von LastPack
    static void ShopperClock(){  // ↳ BP-024.06 · Vergleicht denselben Einkauf ab Beginn des Regalwegs bis nach der Heimkehr.
        var (v,who,key)=LastPack();v.F.Minutes=629.49;  // ↳ Der erste Haushalt kann genau eine Packung kaufen.
        Check(v.GuestOf(who)==null,"Kein vorzeitiger Aufbruch");  // ↳ Der geplante Beginn fällt absichtlich mitten in einen Teilschritt.
        decimal wallet=v.S.People[who].Wallet,price=v.ShelfPrice(key,1);  // ↳ Der Käufer muss genau eine Packung bezahlen.
        foreach(double frame in new[]{1d/15,1d/60}){  // ↳ Beide Bildraten beginnen am selben gespeicherten Hof.
            var expected=Reload(v);var actual=Reload(v);bool served=false;  // ↳ Die Referenz durchläuft jeden Kontrollabschnitt in einem Aufruf.
            for(int i=0;i<500&&(i<2||expected.GuestOf(who)!=null);i++){  // ↳ Begrenzt den Vergleich auf höchstens 185 Spielminuten.
                expected.Advance(.37);  // ↳ Die Kontrollpunkte liegen bewusst zwischen den Bildgrenzen.
                for(double left=.37;left>1e-9;){double dt=Math.Min(frame,left);actual.Advance(dt);left-=dt;}  // ↳ Verwendet die exakt gleiche verstrichene Zeit.
                var a=actual.S.People[who];var b=expected.S.People[who];  // ↳ Prüft die Position auch während Regalweg und Rückweg.
                var guest=actual.GuestOf(who);var other=expected.GuestOf(who);  // ↳ Ein abweichender Zahlungszeitpunkt würde den laufenden Halt verändern.
                Check(guest?.Stop==other?.Stop&&Math.Abs((guest?.Served??0)-(other?.Served??0))<1e-6&&  // ↳ Am Band zählt die tatsächliche Bedienzeit ohne Hinweg.
                    a.At==b.At&&a.Next==b.Next&&Math.Abs(a.Alpha-b.Alpha)<1e-6&&Math.Abs(a.Rest-b.Rest)<1e-6&&  // ↳ Vergleicht Ankunft, Regalpause und Heimweg.
                    a.Wallet==b.Wallet&&actual.VillageTakings==expected.VillageTakings,$"Dorfeinkauf nach {(i+1)*.37} s bei Schritt {frame} s");  // ↳ Auch die Buchung muss im gleichen Zeitabschnitt liegen.
                if(!served&&guest is {Served:>0}){served=true;actual=Reload(actual);}  // ↳ Prüft das Fortsetzen einer begonnenen Kassierung nach dem Laden.
            }  // ↳ Ende der Kontrollabschnitte.
            Check(served&&actual.GuestOf(who)==null&&actual.Indoors(actual.S.People[who])&&actual.VillageBought(key)==1&&  // ↳ Die Probe muss die Kasse und die Heimkehr wirklich erreicht haben.
                actual.VillageTakings==price&&actual.S.People[who].Wallet==wallet-price,"Eine Zahlung und eine Heimkehr");  // ↳ Weder das Laden noch weitere Bilder verdoppeln den Verkauf.
        }  // ↳ Ende der beiden Bildraten.
        Console.WriteLine("OK REGALZEIT · Regalweg, Bedienzeit, Laden an der Kasse und Rückweg bei 1/15 s und 1/60 s · genau eine Zahlung");  // ↳ Belegt die durchgehende Zeitrechnung am Fachmarkt.
    }  // ↳ Ende der Zeitprobe im Fachmarkt.
    // Jeder neue Artikel im Fachmarkt verschiebt die Tageswünsche im Dorf. Die Probe sucht deshalb ab Tal 49 das erste Tal,
    // in dem der erste Dorfkunde genau einen Artikel der Saison wünscht und als reichster Haushalt die Regenstation kauft.
    // Sein Etat reicht für den Aufbruch, nach dem Bauteilkauf aber nicht mehr für den Artikel. Der Etat der Centproben
    // bleibt unter der Obergrenze des Haushaltsbuchs, und auch mit ihm bleibt der Haushalt der reichste Bauteilkäufer.
    // Zuletzt muss der nächste Besuch desselben Haushalts mit dem Geldeingang bezahlbar sein, sonst gilt das nächste Tal.
    static uint ReserveValley(){  // ↳ Liefert den Startwert des Prüftals.
        for(uint seed=49;seed<600;seed++){  // ↳ Durchsucht die Täler in fester Reihenfolge.
            var v=Valley.Create(seed);v.F.Money=200;  // ↳ Dieselbe Ausgangslage wie in der Probe.
            if(!v.Build("pump",new(0,0)).Ok)continue;  // ↳ Ohne Regenstation entfällt der Bauteilkauf.
            var (who,wanted)=v.VillageVisit(0);  // ↳ Echter Tageswunsch des ersten vorgesehenen Käufers.
            if(who<0||wanted.Length!=1||!v.InSeason(wanted[0]))continue;  // ↳ Genau ein Artikel, der heute im Regal stehen darf.
            var a=v.S.People[who];var parts=v.Buyback(v.Pump!.Id);decimal price=v.ShelfPrice(wanted[0],1);  // ↳ Beide Angebote nach den normalen Preisregeln.
            if(!parts.Ok||parts.Buyer!=who||parts.Price!=66m||price<=0)continue;  // ↳ Derselbe Haushalt kauft Bauteile und geht in den Fachmarkt.
            if(a.Wallet-price<Valley.VillageReserve||a.Wallet-parts.Price-price>=Valley.VillageReserve)continue;  // ↳ Aufbruch ja, Kauf nach den Bauteilen nein.
            if(Valley.VillageReserve+parts.Price+price>HouseholdBook.Purse)continue;  // ↳ Der Etat der Centproben bleibt im gültigen Haushaltsbuch.
            a.Wallet=Valley.VillageReserve+parts.Price+price-.01m;  // ↳ Knappster Etat der beiden Centproben.
            if(v.Buyback(v.Pump.Id).Buyer==who&&SecondVisit(seed))return seed;  // ↳ Auch mit diesem Etat bleibt der Haushalt der reichste Bauteilkäufer.
        }  // ↳ Ende der Suche.
        throw new InvalidOperationException("Kein Prüftal für die Lebensmittelreserve");  // ↳ Meldet eine Lücke, statt eine andere Lage zu prüfen.
    }  // ↳ Ende von ReserveValley
    // Spielt den natürlichen Fall der Probe bis zum nächsten Vormittagsbesuch desselben Haushalts vor. Neue Artikel verschieben
    // auch diesen Wunsch. Das Tal taugt nur, wenn Ware und Geld dann für den ganzen Korb reichen, ohne die Reserve anzugreifen.
    static bool SecondVisit(uint seed){  // ↳ Liefert true, wenn der zweite Einkauf in diesem Tal bezahlbar ist.
        var v=Valley.Create(seed);v.F.Money=200;  // ↳ Dieselbe Ausgangslage wie in der Probe.
        Accept(v.Build("pump",new(0,0)));int id=v.Pump!.Id;  // ↳ Die Regenstation für den Bauteilkauf.
        var (who,wanted)=v.VillageVisit(0);  // ↳ Erster vorgesehener Käufer mit seinem Tageswunsch.
        Accept(v.SaveBasket([new(wanted.Single(),1)]));  // ↳ Dieselbe Einkaufsliste wie in der Probe.
        v.F.Minutes=Valley.VillageShoppingTimes[0]-.5;  // ↳ Kurz vor dem regulären Aufbruch.
        Wait(v,()=>v.TillPlace(who)==0&&v.GuestOf(who) is {Served:>0});  // ↳ Ware an der Kasse, Zahlung offen.
        var sale=v.Buyback(id);if(sale.Buyer!=who||!v.SellParts(sale).Ok)return false;  // ↳ Derselbe Haushalt kauft die Bauteile.
        Wait(v,()=>v.GuestOf(who) is {Leaving:true});Wait(v,()=>v.GuestOf(who)==null);  // ↳ Kasse und Heimweg wie in der Probe.
        do{Accept(v.Finish());}while(v.F.Day<16&&v.VillageVisit(0).Household!=who);  // ↳ Normale Tagesabschlüsse bis zum nächsten Besuch.
        var next=v.VillageVisit(0);var basket=next.Wanted.Where(v.InSeason).ToArray();  // ↳ Der nächste Korb mit Ware der Saison.
        decimal due=basket.Sum(k=>v.ShelfPrice(k,1));  // ↳ Regalpreise wie bei der späteren Zahlung.
        return next.Household==who&&due>0&&v.S.People[who].Wallet-due>=Valley.VillageReserve&&basket.All(k=>v.OnShelf(k)>0);  // ↳ Dieselbe Bedingung wie die Probe.
    }  // ↳ Ende von SecondVisit
    static void VillageFoodReserve(){  // ↳ Zwischen Regal und Kasse kann derselbe Haushalt noch Bauteile vom Hof kaufen.
        uint seed=ReserveValley();  // ↳ Erstes passendes Tal ab 49.
        foreach(decimal? margin in new decimal?[]{0m,null,-.01m}){  // ↳ Prüft die exakte Grenze, den unveränderten Dorfetat und einen fehlenden Cent.
            var v=Valley.Create(seed);v.F.Money=200;  // ↳ Finanziert nur die reguläre Anschaffung auf dem Prüfhof.
            Accept(v.Build("pump",new(0,0)));int id=v.Pump!.Id;  // ↳ Die leere Regenstation kann der Hof über den Bauteilverkauf wieder abgeben.
            var (who,wanted)=v.VillageVisit(0);string key=wanted.Single();  // ↳ Verwendet den echten Tageswunsch des ersten vorgesehenen Käufers.
            var customer=v.S.People[who];var parts=v.Buyback(id);decimal price=v.ShelfPrice(key,1);  // ↳ Beide Angebote beruhen auf den normalen Preisregeln.
            Check(parts.Ok&&parts.Buyer==who&&parts.Price==66m&&customer.Wallet-price>=Valley.VillageReserve&&customer.Wallet-parts.Price-price<Valley.VillageReserve&&v.InSeason(key)&&price>0,"Bauteilkäufer und erster Fachmarktbesuch");  // ↳ Der normale Start reicht für den Aufbruch, nach dem Bauteilkauf aber nicht mehr für den Artikel.
            if(margin is decimal cents)customer.Wallet=Valley.VillageReserve+parts.Price+price+cents;  // ↳ Nur die beiden Centproben passen die Ausgangslage vor der ersten Buchung an.
            decimal initial=customer.Wallet;bool affordable=initial-parts.Price-price>=Valley.VillageReserve;  // ↳ Berechnet die erwartete Entscheidung unabhängig von der Kassenfunktion.
            Accept(v.SaveBasket([new(key,1)]));var shelf=v.PlanShelf(key,1);decimal capital=v.S.Retail!.Capital;  // ↳ Eine Liste ermöglicht Dorfkäufe, reserviert aber keine Packung.
            v.F.Minutes=Valley.VillageShoppingTimes[0]-.5;  // ↳ Beginnt unmittelbar vor dem regulären Aufbruch.
            Wait(v,()=>v.TillPlace(who)==0&&v.GuestOf(who) is {Served:>0});  // ↳ Die Ware liegt bereits an der Kasse, die Zahlung ist noch offen.
            Check(v.VillageHeld(key)==1&&v.OnShelf(key)==shelf.Free-1&&v.VillageTakings==0&&customer.Wallet==initial,"Ein Stück im Korb ohne Zahlung");  // ↳ Ein vorgemerkter Artikel darf keinen Nachschub auslösen.
            var sale=v.Buyback(id);Check(sale.Buyer==who&&sale.Price==parts.Price,"Derselbe Haushalt kauft die Regenstation");  // ↳ Prüft die aktuelle Käuferauswahl statt einen alten Preis einzusetzen.
            Accept(v.SellParts(sale));decimal left=initial-sale.Price;  // ↳ Lässt eine echte zweite Ausgabe in die laufende Bedienung fallen.
            v=Reload(v);Check(v.S.People[who].Wallet==left&&v.VillageHeld(key)==1&&v.TillPlace(who)==0,"Bauteilkauf und offener Korb nach Laden");  // ↳ Erhält beide Vorgänge bis zur Schlussprüfung.
            Wait(v,()=>v.GuestOf(who) is {Leaving:true});  // ↳ Bezahlung und Rücklegen müssen beide die Schlange freigeben.
            decimal charged=affordable?price:0;int sold=affordable?1:0;var account=v.BudgetOf(who).Single(d=>d.Day==1);  // ↳ Erwartet höchstens eine Fachmarktzahlung zusätzlich zum Bauteilkauf.
            Check(v.S.People[who].Wallet==left-charged&&v.S.People[who].Wallet>=Valley.VillageReserve&&account.Shop==charged&&account.Farm==sale.Price,  // ↳ Die Lebensmittelreserve bleibt auch nach dem letzten Kassenschritt geschützt.
                $"Lebensmittelreserve nach Bauteilverkauf · erwartet {left-charged:0.00} €, tatsächlich {v.S.People[who].Wallet:0.00} € · Regalpreis {price:0.00} €");  // ↳ Trennt die tatsächlich beobachtete Abweichung vom Preis der Einzelpackung.
            Check(v.VillageHeld(key)==0&&v.TillPlace(who)<0&&v.VillageBought(key)==sold&&v.VillageTakings==charged&&  // ↳ Nur eine erfolgreiche Zahlung erhöht die Tageseinnahmen des Händlers.
                v.S.Retail!.Capital==capital+charged&&v.OnShelf(key)==shelf.Free-sold&&v.Outlook(key).Missing==shelf.Delivery.Missing+sold,"Korb, Ladenkasse und Nachschub");  // ↳ Rückgabe vor Bezahlung macht den Regalplatz vollständig verfügbar.
            v=Reload(v);Wait(v,()=>v.GuestOf(who)==null);  // ↳ Auch ein erfolgloser Einkauf endet regulär am Wohnhaus.
            if(margin!=null)continue;  // ↳ Verfolgt die natürliche Ausgangslage noch bis zum nächsten Vormittagsbesuch.
            do{Accept(v.Finish());}while(v.F.Day<16&&v.VillageVisit(0).Household!=who);  // ↳ Die normalen Tagesabschlüsse zahlen den Lohn aus und planen die folgenden Besuche.
            var next=v.VillageVisit(0);decimal purse=v.S.People[who].Wallet;  // ↳ Der nächste Wunsch kann aus anderen Artikeln und mehreren Packungen bestehen.
            var basket=next.Wanted.Where(v.InSeason).ToArray();decimal due=basket.Sum(k=>v.ShelfPrice(k,1));  // ↳ Rechnet etwaige Tagesangebote für jede tatsächlich verfügbare Packung ein.
            Check(next.Household==who&&purse>left&&due>0&&purse-due>=Valley.VillageReserve&&basket.All(k=>v.OnShelf(k)>0),"Erneuter Besuch nach Geldeingang");  // ↳ Vor der zweiten Fahrt müssen Ware und Geld tatsächlich ausreichen.
            v.F.Minutes=Valley.VillageShoppingTimes[0]-.5;Wait(v,()=>v.GuestOf(who) is {Paying:true});  // ↳ Wartet auf den normalen nächsten Einkaufsweg statt einen Gast einzusetzen.
            Check(v.GuestOf(who)!.Basket.SequenceEqual(basket),"Zweiter Warenkorb entspricht dem neuen Tageswunsch");  // ↳ Keine mitgenommene Packung des abgewiesenen Kaufs.
            Wait(v,()=>v.GuestOf(who) is {Leaving:true});v=Reload(v);  // ↳ Erst die erneute Kassenbedienung darf den Haushalt belasten.
            Check(v.S.People[who].Wallet==purse-due&&v.VillageTakings==due&&v.BudgetOf(who).Single(d=>d.Day==v.F.Day).Shop==due,"Späterer Fachmarkteinkauf genau einmal bezahlt");  // ↳ Keine Sperre nach Rückgabe und kein nachgeholter Betrag der ersten Fahrt.
        }  // ↳ Ende der drei voneinander unabhängigen Kassenfälle.
        Console.WriteLine("OK LEBENSMITTELRESERVE · Bauteilkauf an der Kasse, Laden, genau 80 Euro oder ein Cent zu wenig, Rücklegen ohne Nachschub und weiterer Einkauf nach Geldeingang");  // ↳ Nennt die geprüften Folgen am Regal und in den getrennten Kassen.
    }  // ↳ Ende der Gegenprobe für die Rücklage.
    static void VillageShoppers(){  // ↳ Definiert die Aktion VillageShoppers
        var (v,who,key)=LastPack();  // ↳ Setzt var (v,who,key) auf LastPack()
        var rack=v.Hall.Bay(key).Access;  // ↳ Initialisiert rack mit v.Hall.Bay(key).Access
        v.F.Minutes=629.5;  // ↳ Setzt v.F.Minutes auf 629.5
        Wait(v,()=>v.GuestOf(who)!=null);  // ↳ Ruft Wait auf
        Check(v.Whereabouts(v.S.People[who])=="Zum Regal im Fachmarkt"&&v.OnShelf(key)==1&&v.ShopperFor(key)==v.S.People[who]&&  // ↳ Prüft „Haushalt bricht zum Fachmarkt auf“
              v.ShopperFor("pea")==null,"Haushalt bricht zum Fachmarkt auf");  // ↳ Verknüpft die Teilausdrücke mit ==
        // The household has almost reached the rack when the farm sends its own person.
        Wait(v,()=>Near(v.S.People[who],rack,3));  // ↳ Ruft Wait auf
        Accept(v.FetchItem(key,1));  // ↳ Prüft den Erfolg von v.FetchItem(key,1)
        Wait(v,()=>v.VillageHeld(key)==1);  // ↳ Ruft Wait auf
        Check(!v.Busy&&v.Message.Contains("war zuerst am Regal")&&v.Message.Contains("endet hier")&&v.InCart(key)==0&&  // ↳ Prüft „Regalweg endet beim Dorfeinkauf“
              v.OnShelf(key)==0&&v.VillageBought(key)==0&&v.ShopperFor(key)==null,"Regalweg endet beim Dorfeinkauf");  // ↳ Verknüpft die Teilausdrücke mit ==
        var unpaid=v.PlanShelf(key,1);  // ↳ Hält den Regalstand vor dem Bezahlen des letzten Dorfkorbs fest.
        Check(unpaid is {Baskets:1,Free:0,Cart:0}&&unpaid.Delivery.Missing==Valley.RangeGoods[key].Shelf-1,"Dorfkorb noch unbezahlt");  // ↳ Nur die früheren Hofkäufe haben Nachschub ausgelöst.
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        // The pack lies in the household's basket. It counts as sold only at the till.
        Invalid(v,x=>x.S.Retail!.Guests![0].Basket.Add("compost"));  // ↳ Ruft Invalid auf
        Invalid(v,x=>x.S.Retail!.Guests![0].Basket.Add(key));  // ↳ Ruft Invalid auf
        Invalid(v,x=>x.S.Retail!.Guests![0].Stop=3);  // ↳ Ruft Invalid auf
        Invalid(v,x=>x.S.Retail!.Guests![0].Who=1);  // ↳ Ruft Invalid auf
        Invalid(v,x=>x.S.Retail!.Guests!.Add(new(){Who=who,Wanted=[key]}));  // ↳ Ruft Invalid auf
        Invalid(v,x=>x.S.Retail!.Guests=[]);  // ↳ Ruft Invalid auf
        Invalid(v,x=>x.S.Retail!.Line=[]);  // ↳ Ruft Invalid auf
        Invalid(v,x=>x.S.Retail!.Line=[who==2?3:2]);  // ↳ Ruft Invalid auf
        Invalid(v,x=>x.S.Retail!.Line=[who,who]);  // ↳ Ruft Invalid auf
        var day=Reload(v);  // ↳ Initialisiert day mit Reload(v)
        var called=Reload(v);  // ↳ Initialisiert called mit Reload(v)
        Wait(v,()=>v.TillPlace(who)==0);  // ↳ Ruft Wait auf
        var guest=v.S.People[who];  // ↳ Initialisiert guest mit v.S.People[who]
        decimal unit=v.ShelfPrice(key,1),wallet=guest.Wallet;  // ↳ Legt unit, wallet vom Typ decimal an
        Check(guest.At==v.Hall.Checkout&&v.Whereabouts(guest)=="An der Kasse"&&v.TillLine.Count==1&&v.VillageTakings==0,"Haushalt an der Kasse");  // ↳ Prüft „Haushalt an der Kasse“
        v=Reload(v);guest=v.S.People[who];  // ↳ Setzt v auf Reload(v)
        Invalid(v,x=>x.S.Retail!.Guests![0].Served=60);  // ↳ Ruft Invalid auf
        Wait(v,()=>v.VillageBought(key)==1);  // ↳ Ruft Wait auf
        Check(guest.Wallet==wallet-unit&&v.VillageTakings==unit&&v.TillLine.Count==0&&v.GuestOf(who) is {Leaving:true}&&  // ↳ Prüft „Haushalt bezahlt aus der eigenen Kasse“
              v.OnShelf(key)==0&&v.VillageHeld(key)==0&&v.Whereabouts(guest)=="Mit Einkauf heim"&&  // ↳ Verknüpft die Teilausdrücke mit ==
              v.S.Retail!.Capital==240+v.S.Retail.Shelves.Values.Sum(s=>s.Income)+unit,"Haushalt bezahlt aus der eigenen Kasse");  // ↳ Verknüpft die Teilausdrücke mit ==
        Check(v.PlanShelf(key,1) is {Baskets:0,Free:0} soldShelf&&soldShelf.Delivery.Missing==unpaid.Delivery.Missing+1,"Bezahlter Dorfkorb im Nachschub");  // ↳ Prüft die zusätzliche Nachfrage nach der Kassenbuchung.
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        Invalid(v,x=>x.S.Retail!.Shelves[key].Village++);  // ↳ Ruft Invalid auf
        Invalid(v,x=>x.S.Retail!.Shelves[key].VillageIncome+=1);  // ↳ Ruft Invalid auf
        Invalid(v,x=>x.S.Retail!.Shelves["pea"]=new(){Village=1,VillageIncome=x.ShelfPrice("pea",1)});  // ↳ Ruft Invalid auf
        Wait(v,()=>v.GuestOf(who)==null);  // ↳ Ruft Wait auf
        Check(v.Indoors(v.S.People[who])&&v.HallGuests.Count==0,"Haushalt mit Einkauf zu Hause");  // ↳ Prüft „Haushalt mit Einkauf zu Hause“
        // Herbs come from the perennial nursery, which needs two days. One pack is ordered each night.
        Accept(v.Finish());v=Reload(v);  // ↳ Prüft den Erfolg von v.Finish()
        Check(v.S.Retail!.Shelves[key].Restocked==0&&v.OnShelf(key)==0&&v.OnOrder(key)==1&&  // ↳ Prüft „Bestellung unterwegs“
              v.Outlook(key) is {Units:1,Snow:false,Gap:null} first&&first.Next==v.F.Day+1&&  // ↳ Ruft v.Outlook mit key auf
              v.RestockNote(key)=="Nachschub morgen früh · 1 Stück.","Bestellung unterwegs");  // ↳ Verknüpft die Teilausdrücke mit ==
        Accept(v.Finish());v=Reload(v);  // ↳ Prüft den Erfolg von v.Finish()
        Check(v.S.Retail!.Shelves[key].Restocked==1&&v.OnShelf(key)==1&&v.OnOrder(key)==1,"Nachschub nach zwei Tagen");  // ↳ Prüft „Nachschub nach zwei Tagen“
        // The day ends while the pack is still in the basket. It is back on the rack in the morning.
        Drain(day);  // ↳ Ruft Drain mit day auf
        Check(day.VillageHeld(key)==1&&day.OnShelf(key)==0,"Packung im Korb am Abend");  // ↳ Prüft „Packung im Korb am Abend“
        Accept(day.Finish());day=Reload(day);  // ↳ Prüft den Erfolg von day.Finish()
        Check(day.HallGuests.Count==0&&day.TillLine.Count==0&&day.VillageBought(key)==0&&day.VillageHeld(key)==0&&  // ↳ Prüft „Halle schließt mit dem Tag“
              day.OnShelf(key)==1+day.S.Retail!.Shelves[key].Restocked&&  // ↳ Verknüpft die Teilausdrücke mit ==
              day.S.People[who].Jobs.Count==0,"Halle schließt mit dem Tag");  // ↳ Verknüpft die Teilausdrücke mit ==
        // A handover at the farm comes first. The basket stays in the hall.
        var buyer=called.S.People[who];  // ↳ Initialisiert buyer mit called.S.People[who]
        buyer.Jobs.Clear();buyer.Road.Clear();buyer.Jobs.Add(new("meet",buyer.At,called.Market.Id));  // ↳ Leert buyer.Jobs
        called.Advance(.05);  // ↳ Rückt die Simulation um .05 vor
        Check(called.GuestOf(who)==null&&called.VillageHeld(key)==0&&called.OnShelf(key)==1,"Übergabe am Hof geht vor");  // ↳ Prüft „Übergabe am Hof geht vor“
        Check(called.PlanShelf(key,1) is {Baskets:0,Free:1} released&&released.Delivery==unpaid.Delivery,"Abbruch gibt Packung ohne Nachkauf frei");  // ↳ Der abgebrochene Besuch darf den Händlerbedarf nicht ändern.
        // Without a planned pick the market only reports that an item of the shopping list runs short.
        var (listed,_,_)=LastPack();  // ↳ Setzt var (listed,_,_) auf LastPack()
        listed.F.Minutes=629.5;  // ↳ Setzt listed.F.Minutes auf 629.5
        Wait(listed,()=>listed.VillageHeld(key)==1);  // ↳ Ruft Wait auf
        Check(listed.Message==$"{listed.S.People[who].Name} hat im Fachmarkt {Valley.RangeGoods[key].Name} genommen · noch 0 im Regal.","Hinweis zur Einkaufsliste");  // ↳ Prüft „Hinweis zur Einkaufsliste“
        // Food comes first. Below the reserve nobody sets out for the garden centre, exactly at the limit they do.
        foreach(decimal spare in new[]{-.01m,0m}){  // ↳ Verarbeitet jedes spare aus new[]{-.01m,0m}
            var (thrift,_,_)=LastPack();  // ↳ Setzt var (thrift,_,_) auf LastPack()
            thrift.S.People[who].Wallet=Valley.VillageReserve+unit+spare;  // ↳ Setzt thrift.S.People[who].Wallet auf Valley.VillageReserve+unit+spare
            thrift.F.Minutes=629.5;thrift.Advance(1);thrift=Reload(thrift);  // ↳ Setzt thrift.F.Minutes auf 629.5
            Check(thrift.F.Minutes>630&&(thrift.GuestOf(who)!=null)==(spare==0),"Rücklage der Haushalte");  // ↳ Prüft „Rücklage der Haushalte“
        }  // ↳ Ende von Schleife über new[]{-.01m,0m}
        // The farm is first at the rack. The household finds it empty and goes home without goods.
        var (w,_,same)=LastPack();  // ↳ Setzt var (w,_,same) auf LastPack()
        Accept(w.FetchItem(same,1));Drain(w);  // ↳ Prüft den Erfolg von w.FetchItem(same,1)
        Check(w.InCart(same)==1&&w.F.Minutes<630,"Spieler war zuerst am Regal");  // ↳ Prüft „Spieler war zuerst am Regal“
        w.F.Minutes=629.5;  // ↳ Setzt w.F.Minutes auf 629.5
        Wait(w,()=>w.GuestOf(who) is {Leaving:true});  // ↳ Ruft Wait auf
        w=Reload(w);  // ↳ Setzt w auf Reload(w)
        Check(w.InCart(same)==1&&w.VillageBought(same)==0&&w.VillageHeld(same)==0&&w.OnShelf(same)==0&&w.TillLine.Count==0&&  // ↳ Prüft „Wageninhalt geschützt“
              w.Whereabouts(w.S.People[who])=="Auf dem Heimweg","Wageninhalt geschützt");  // ↳ Verknüpft die Teilausdrücke mit ==
        // Two racks on the round. The household takes one of the two wanted packs, the rest stays planned.
        var t=Valley.Create(HerbWorld);t.F.Money=1000;  // ↳ Dasselbe Tal wie in LastPack, damit Haushalt und Wunsch passen
        Accept(t.SaveBasket([new(key,2),new("pea",1)]));  // ↳ Prüft den Erfolg von t.SaveBasket([new(key,2),new…
        Walk(t,t.Hall.Service);Accept(t.TakeCart(CartSize.Einkaufswagen));  // ↳ Ruft Walk auf
        Check(t.OnShelf(key)==2&&t.F.Minutes<620,"zwei Packungen vor dem Dorfeinkauf");  // ↳ Prüft „zwei Packungen vor dem Dorfeinkauf“
        t.F.Minutes=629.5;  // ↳ Setzt t.F.Minutes auf 629.5
        Wait(t,()=>t.GuestOf(who)!=null&&Near(t.S.People[who],rack,2));  // ↳ Ruft Wait auf
        var route=t.PlanShopping();  // ↳ Initialisiert route mit t.PlanShopping()
        Check(route.Block==""&&route.Picks.Length==2&&t.VillageHeld(key)==0,"Rundgang mit zwei Regalen");  // ↳ Prüft „Rundgang mit zwei Regalen“
        Accept(t.StartShopping(route));  // ↳ Prüft den Erfolg von t.StartShopping(route)
        Wait(t,()=>t.VillageHeld(key)==1);  // ↳ Ruft Wait auf
        Check(t.Player.Jobs.Count==2&&t.Player.Jobs[0].K=="pea"&&t.InCart(key)==0&&  // ↳ Prüft „Rundgang ohne den genommenen Artikel“
              t.Message.Contains("geht ohne diesen Artikel weiter"),"Rundgang ohne den genommenen Artikel");  // ↳ Sucht "geht ohne diesen Artikel… in t.Message
        t=Reload(t);Drain(t);t=Reload(t);  // ↳ Setzt t auf Reload(t)
        Check(t.Player.At==t.Hall.Checkout&&t.InCart("pea")==1&&t.InCart(key)==0&&t.OnShelf(key)==1&&t.S.Retail!.List.Count==2,"Rundgang endet an der Kasse");  // ↳ Prüft „Rundgang endet an der Kasse“
        Console.WriteLine($"OK DORFEINKAUF · {Valley.RangeGoods[key].Name} · Haushalt geht zum Regal, letzter Posten, Regalweg endet, Rundgang geht weiter, Wageninhalt geschützt, Kasse aus der Haushaltskasse, {Valley.VillageReserve:0} € Rücklage, Tagesende, Nachschub nach zwei Tagen");  // ↳ Gibt $"OK DORFEINKAUF · {Valley… aus
    }  // ↳ Ende von VillageShoppers
    // BP-065.11 · One till, one line. First come, first served. Whoever leaves gives up the place.
    static Valley WithGoods(){  // ↳ Definiert WithGoods mit Rückgabetyp Valley
        var v=Valley.Create(263);v.F.Money=1000;  // ↳ Initialisiert v mit Valley.Create(263)
        Accept(v.SaveBasket([new("pea",1)]));  // ↳ Prüft den Erfolg von v.SaveBasket([new("pea",1)])
        Walk(v,v.Hall.Service);Accept(v.TakeCart(CartSize.Handkorb));Accept(v.FetchItem("pea",1));Drain(v);  // ↳ Ruft Walk auf
        Check(v.InCart("pea")==1&&v.F.Minutes<620,"Ware vor dem Dorfeinkauf");  // ↳ Prüft „Ware vor dem Dorfeinkauf“
        return v;  // ↳ Liefert v
    }  // ↳ Ende von WithGoods
    static void TillQueue(){  // ↳ Definiert die Aktion TillQueue
        var hall=Valley.Create(263).Hall;  // ↳ Initialisiert hall mit Valley.Create(263).Hall
        var places=Enumerable.Range(0,MarketHall.TillPlaces+1).Select(hall.Queue).ToArray();  // ↳ Initialisiert places mit ein Array aus Enumerable.Range(0,MarketHall.TillPlaces+1…
        Check(places[0]==hall.Checkout&&places.Distinct().Count()==places.Length&&places.All(hall.Indoors)&&  // ↳ Prüft „Stellplätze der Reihe“
              places.All(p=>hall.Bays.All(b=>b.Access!=p&&b.Shelf!=p))&&  // ↳ Ruft places.All auf
              places.Zip(places.Skip(1)).All(p=>Math.Abs(p.First.X-p.Second.X)+Math.Abs(p.First.Z-p.Second.Z)==1),"Stellplätze der Reihe");  // ↳ Ruft All auf
        // The household stands at the till. The farm lines up behind it with goods.
        var q=WithGoods();  // ↳ Initialisiert q mit WithGoods()
        var (who,wanted)=q.VillageVisit(0);string key=wanted[0],name=q.S.People[who].Name;  // ↳ Setzt var (who,wanted) auf q.VillageVisit(0)
        Check(places.All(p=>q.Map.Free(p)),"Stellplätze begehbar");  // ↳ Prüft „Stellplätze begehbar“
        Walk(q,q.Hall.Queue(2));  // ↳ Ruft Walk auf
        q.F.Minutes=629.5;  // ↳ Setzt q.F.Minutes auf 629.5
        Wait(q,()=>q.TillPlace(who)==0);  // ↳ Ruft Wait auf
        q=Reload(q);  // ↳ Setzt q auf Reload(q)
        Accept(q.Order("walk",q.Hall.Checkout));  // ↳ Prüft den Erfolg von q.Order("walk",q.Hall.Checkout)
        Wait(q,()=>q.TillPlace(0)==1);  // ↳ Ruft Wait auf
        Check(q.Busy&&q.Player.At==q.Hall.Queue(1)&&q.Player.Next==null&&q.Message.Contains("Kasse besetzt")&&q.Message.Contains(name)&&  // ↳ Prüft „Hof wartet hinter dem Haushalt“
              !q.PayAtTill(q.TillQuote()).Ok&&q.VillageBought(key)==0,"Hof wartet hinter dem Haushalt");  // ↳ Ergänzt die Argumente von Check
        q=Reload(q);  // ↳ Setzt q auf Reload(q)
        var leaves=Reload(q);  // ↳ Initialisiert leaves mit Reload(q)
        Drain(q);  // ↳ Ruft Drain mit q auf
        Check(q.Player.At==q.Hall.Checkout&&q.VillageBought(key)==1&&q.TillPlace(0)==0&&q.TillLine.Count==1,"Hof rückt zur Kasse auf");  // ↳ Prüft „Hof rückt zur Kasse auf“
        q=Reload(q);  // ↳ Setzt q auf Reload(q)
        Accept(q.PayAtTill(q.TillQuote()));q=Reload(q);  // ↳ Prüft den Erfolg von q.PayAtTill(q.TillQuote())
        Check(q.TillLine.Count==0&&q.PendingPurchase!=null&&q.Cart==null,"Hof bezahlt nach dem Haushalt");  // ↳ Prüft „Hof bezahlt nach dem Haushalt“
        // Whoever leaves the line no longer queues. The goods stay in the basket.
        leaves.Cancel();  // ↳ Ruft leaves.Cancel auf
        Check(!leaves.Busy&&leaves.TillPlace(0)<0&&leaves.TillLine.Single()==who,"Platz sofort frei");  // ↳ Prüft „Platz sofort frei“
        leaves.Advance(.1);leaves=Reload(leaves);  // ↳ Rückt die Simulation um .1 vor
        Check(!leaves.Busy&&leaves.TillPlace(0)<0&&leaves.TillLine.Single()==who&&leaves.InCart("pea")==1,"Hof verlässt die Reihe");  // ↳ Prüft „Hof verlässt die Reihe“
        // Even without goods the farm does not walk through the customer at the till. It waits behind and then stands free at the terminal.
        var e=Valley.Create(263);e.F.Money=1000;  // ↳ Initialisiert e mit Valley.Create(263)
        Accept(e.SaveBasket([new("pea",1)]));  // ↳ Prüft den Erfolg von e.SaveBasket([new("pea",1)])
        Walk(e,e.Hall.Queue(2));  // ↳ Ruft Walk auf
        e.F.Minutes=629.5;  // ↳ Setzt e.F.Minutes auf 629.5
        Wait(e,()=>e.TillPlace(who)==0);  // ↳ Ruft Wait auf
        Accept(e.Order("walk",e.Hall.Checkout));  // ↳ Prüft den Erfolg von e.Order("walk",e.Hall.Checkout)
        Wait(e,()=>e.TillPlace(0)==1);  // ↳ Ruft Wait auf
        Check(e.Player.At==e.Hall.Queue(1)&&e.Cart==null&&e.VillageBought(key)==0,"Hof wartet ohne Ware");  // ↳ Prüft „Hof wartet ohne Ware“
        e=Reload(e);Drain(e);e.Advance(.1);e=Reload(e);  // ↳ Setzt e auf Reload(e)
        Check(e.Player.At==e.Hall.Checkout&&e.VillageBought(key)==1&&e.TillLine.Count==0,"Hof steht nach dem Haushalt frei am Terminal");  // ↳ Prüft „Hof steht nach dem Haushalt frei am Terminal“
        // Two households wait behind the farm. The farm steps aside and is third afterwards. First come, first served.
        var three=WithGoods();  // ↳ Initialisiert three mit WithGoods()
        Walk(three,three.Hall.Checkout);three.Advance(.1);  // ↳ Ruft Walk auf
        three.F.Minutes=629.5;  // ↳ Setzt three.F.Minutes auf 629.5
        Wait(three,()=>three.GuestOf(who)!=null);  // ↳ Ruft Wait auf
        int other=who==2?3:2;  // ↳ Initialisiert other mit je nach who==2 entweder 3 oder 2
        three.S.Retail!.Guests!.Add(new(){Who=other,Slot=1,Wanted=["compost"]});  // ↳ Ergänzt new(){Who=other,Slot=1,Wanted=… in three.S.Retail!.Guests!
        var second=three.S.People[other];second.Jobs.Clear();second.Road.Clear();second.Rest=0;  // ↳ Initialisiert second mit three.S.People[other]
        Wait(three,()=>three.TillLine.Count==3);  // ↳ Ruft Wait auf
        var order=three.TillLine.ToArray();  // ↳ Initialisiert order mit ein Array aus three.TillLine
        Check(order[0]==0&&three.S.People[order[1]].At==three.Hall.Queue(1)&&three.S.People[order[2]].At==three.Hall.Queue(2)&&  // ↳ Prüft „zwei Haushalte hinter dem Hof“
              three.Whereabouts(three.S.People[order[2]])=="In der Kassenschlange","zwei Haushalte hinter dem Hof");  // ↳ Verknüpft die Teilausdrücke mit ==
        three=Reload(three);  // ↳ Setzt three auf Reload(three)
        var aside=three.Hall.World(47,5);  // ↳ Initialisiert aside mit three.Hall.World(47,5)
        Check(three.Map.Free(aside)&&!three.TillCell(aside),"Platz neben der Reihe");  // ↳ Prüft „Platz neben der Reihe“
        Walk(three,aside);  // ↳ Ruft Walk auf
        Check(three.TillPlace(0)<0&&three.TillLine.SequenceEqual(order.Skip(1)),"Reihe ohne den Hof");  // ↳ Prüft „Reihe ohne den Hof“
        Accept(three.Order("walk",three.Hall.Checkout));  // ↳ Prüft den Erfolg von three.Order("walk",three.Hall…
        Wait(three,()=>three.TillPlace(0)>=0);  // ↳ Ruft Wait auf
        Check(three.TillPlace(0)==2&&three.Player.At==three.Hall.Queue(2)&&three.Message.Contains("2 Kunden sind vor dir"),"Hof ist der Dritte");  // ↳ Prüft „Hof ist der Dritte“
        three=Reload(three);  // ↳ Setzt three auf Reload(three)
        Wait(three,()=>three.TillLine.Count==2);  // ↳ Ruft Wait auf
        Check(three.GuestOf(order[1]) is {Leaving:true,Basket.Count:>0}&&three.GuestOf(order[2]) is {Paying:true}&&three.TillPlace(0)==1,"wer zuerst kam, bezahlt zuerst");  // ↳ Prüft „wer zuerst kam, bezahlt zuerst“
        three=Reload(three);Drain(three);three.Advance(.1);three=Reload(three);  // ↳ Setzt three auf Reload(three)
        Check(three.Player.At==three.Hall.Checkout&&three.TillLine.Single()==0&&three.HallGuests.All(g=>g.Leaving)&&  // ↳ Prüft „Hof rückt zweimal auf“
              three.VillageBought(key)==1&&three.VillageBought("compost")==1&&three.InCart("pea")==1,"Hof rückt zweimal auf");  // ↳ Verknüpft die Teilausdrücke mit ==
        // The farm stands at the till with goods and does not pay. The household lines up behind.
        var r=WithGoods();  // ↳ Initialisiert r mit WithGoods()
        int shelf=r.OnShelf(key);  // ↳ Initialisiert shelf mit r.OnShelf(key)
        Walk(r,r.Hall.Checkout);r.Advance(.1);  // ↳ Ruft Walk auf
        Check(r.TillPlace(0)==0&&r.TillLine.Count==1,"Hof steht an der Kasse");  // ↳ Prüft „Hof steht an der Kasse“
        r.F.Minutes=629.5;  // ↳ Setzt r.F.Minutes auf 629.5
        Wait(r,()=>r.TillPlace(who)==1);  // ↳ Ruft Wait auf
        Check(r.S.People[who].At==r.Hall.Queue(1)&&r.Whereabouts(r.S.People[who])=="In der Kassenschlange"&&r.VillageHeld(key)==1,"Haushalt wartet hinter dem Hof");  // ↳ Prüft „Haushalt wartet hinter dem Hof“
        r=Reload(r);  // ↳ Setzt r auf Reload(r)
        // When the farm walks off, the household moves up and pays.
        var next=Reload(r);  // ↳ Initialisiert next mit Reload(r)
        Accept(next.Order("walk",next.Hall.Service));  // ↳ Prüft den Erfolg von next.Order("walk",next.Hall…
        Wait(next,()=>next.VillageBought(key)==1);  // ↳ Ruft Wait auf
        Check(next.TillPlace(0)<0&&next.InCart("pea")==1&&next.OnShelf(key)==shelf-1,"Nächster Kunde nach dem Abbruch");  // ↳ Prüft „Nächster Kunde nach dem Abbruch“
        // When the farm stays undecided, the household gives up after a while. The pack is back on the rack.
        Wait(r,()=>r.GuestOf(who) is {Leaving:true});  // ↳ Ruft Wait auf
        Check(r.VillageBought(key)==0&&r.VillageHeld(key)==0&&r.OnShelf(key)==shelf&&r.Message.Contains("wartet nicht länger")&&  // ↳ Prüft „Haushalt gibt das Warten auf“
              r.Message.Contains(name)&&r.TillPlace(0)==0&&r.TillLine.Count==1&&r.S.People[who].Wallet==Valley.Create(263).S.People[who].Wallet,"Haushalt gibt das Warten auf");  // ↳ Sucht name in r.Message
        r=Reload(r);  // ↳ Setzt r auf Reload(r)
        Accept(r.PayAtTill(r.TillQuote()));  // ↳ Prüft den Erfolg von r.PayAtTill(r.TillQuote())
        // The farm lingers at the terminal after paying. The next household is served at the belt.
        Wait(r,()=>r.GuestOf(who)==null);  // ↳ Ruft Wait auf
        var (later,list)=r.VillageVisit(1);  // ↳ Setzt var (later,list) auf r.VillageVisit(1)
        Check(later>=2&&list.Length>0&&r.F.Minutes<950&&r.Player.At==r.Hall.Checkout&&r.Cart==null,"zweiter Dorfeinkauf geplant");  // ↳ Prüft „zweiter Dorfeinkauf geplant“
        r.F.Minutes=959.5;  // ↳ Setzt r.F.Minutes auf 959.5
        Wait(r,()=>r.TillPlace(later)==0||r.GuestOf(later) is {Leaving:true});  // ↳ Ruft Wait auf
        Check(r.TillPlace(later)==0&&r.S.People[later].At==r.Hall.Queue(1)&&r.Player.At==r.Hall.Checkout&&  // ↳ Prüft „Haushalt am Band neben dem Hof“
              r.Whereabouts(r.S.People[later])=="An der Kasse","Haushalt am Band neben dem Hof");  // ↳ Verknüpft die Teilausdrücke mit ==
        r=Reload(r);  // ↳ Setzt r auf Reload(r)
        Wait(r,()=>r.GuestOf(later) is {Leaving:true});  // ↳ Ruft Wait auf
        Check(list.Sum(r.VillageBought)>=1&&r.TillLine.Count==0,"Haushalt am Band bedient");  // ↳ Prüft „Haushalt am Band bedient“
        Console.WriteLine($"OK KASSENSCHLANGE · {name} und der Hof · Anstellen mit und ohne Ware, drei in der Reihe, Aufrücken, Abbruch ruft den Nächsten auf, Geduld endet nach {Valley.TillPatience:0} s, Bedienung am Band, jeder Zwischenstand geladen");  // ↳ Gibt $"OK KASSENSCHLANGE · {name} und… aus
    }  // ↳ Ende von TillQueue
    // Random lists and rounds around the household visits. Every state in between has to save.
    static void VillageDays(){  // ↳ Definiert die Aktion VillageDays
        // The sequence of chance decisions is chosen so that every case below occurs at least once.
        var random=new Random(301);  // ↳ Initialisiert random mit ein neues Objekt vom Typ Random
        var v=Valley.Create(263);v.F.Options.Length=7;v.F.Money=5000;  // ↳ Initialisiert v mit Valley.Create(263)
        int tours=0,overtaken=0,waits=0,lost=0,closed=0,snowed=0,scarce=0,cheaper=0;  // ↳ Legt tours, overtaken, waits, lost, closed, snowed, scarce, cheaper vom Typ int an
        void Note(){  // ↳ Definiert die lokale Funktion Note
            if(v.Message.Contains("war zuerst am Regal"))overtaken++;  // ↳ Erhöht overtaken um eins, falls v.Message.Contains("war zuerst am Regal"…
            else if(v.Message.Contains("Kasse besetzt"))waits++;  // ↳ Sonst gilt die Bedingung v.Message.Contains("Kasse besetzt")
            else if(v.Message.Contains("wartet nicht länger"))lost++;  // ↳ Sonst gilt die Bedingung v.Message.Contains("wartet nicht länger")
            else return;  // ↳ Führt den Alternativzweig aus
            v.Say("");  // ↳ Ruft v.Say mit "" auf
        }  // ↳ Ende von Note
        void Run(int saves,Func<bool> more){  // ↳ Definiert die lokale Funktion Run
            for(int i=0;i<40000&&more();i++){  // ↳ Wiederholt den Schritt, solange i<40000&&more()
                v.Advance(.05+random.NextDouble()*.4);Note();  // ↳ Rückt die Simulation um .05+random.NextDouble()*.4 vor
                if(random.Next(saves)==0)v=Reload(v);  // ↳ Setzt v auf Reload(v), falls random.Next(saves)==0
            }  // ↳ Ende von Zählschleife
            Check(!more(),"Dorfalltag hängt · "+v.Message);  // ↳ Prüft !more()
        }  // ↳ Ende von Run
        bool Moving()=>v.Busy||v.Player.Next!=null;  // ↳ Definiert die lokale Funktion Moving
        const int days=28,most=56;  // ↳ Mindestens vier Wochen. Jede Erweiterung des Sortiments verschiebt Hallentiefe, Laufwege und Zufallsfolge,
        bool seen()=>overtaken>=1&&waits>=1&&lost>=1&&closed>=1&&snowed>=1&&scarce>=1&&cheaper>=1;  // ↳ deshalb läuft der Alltag weiter, bis jedes Ereignis einmal vorkam, höchstens acht Wochen.
        int day=0;  // ↳ Zählt die gespielten Tage für Prüfung und Ausgabe.
        for(;day<most&&(day<days||!seen());day++){  // ↳ Jeder weitere Tag durchläuft dieselben Prüfungen.
            int slot=day%Valley.VillageShoppingTimes.Length;  // ↳ Initialisiert slot mit day%Valley.VillageShoppingTimes.Length
            var list=v.VillageVisit(slot).Wanted.Append("compost").Distinct()  // ↳ Initialisiert list mit eine Liste aus v.VillageVisit(slot).Wanted.Append…
                .Select(k=>new BasketLine(k,Math.Min(2,Valley.RangeGoods[k].Shelf))).ToList();  // ↳ Ergänzt die Argumente von v.VillageVisit(slot).Wanted…
            Accept(v.SaveBasket(list));  // ↳ Prüft den Erfolg von v.SaveBasket(list)
            Walk(v,v.Hall.Service);  // ↳ Ruft Walk auf
            if(v.Cart==null)Accept(v.TakeCart(CartSize.Plattformwagen));  // ↳ Prüft den Erfolg von v.TakeCart(CartSize…, falls v.Cart==null
            Check(v.F.Minutes<Valley.VillageShoppingTimes[slot]-3,"Rundgang zu spät");  // ↳ Prüft „Rundgang zu spät“
            v.F.Minutes=Valley.VillageShoppingTimes[slot]-random.NextDouble()*3;  // ↳ Setzt v.F.Minutes auf Valley.VillageShoppingTimes[slot]-random…
            // The household needs a while to reach the rack. The round starts at some point during that time.
            double lead=random.NextDouble()*40,idle=random.Next(3)==0?random.NextDouble()*45:random.NextDouble()*6;  // ↳ Legt lead, idle vom Typ double an
            Run(6,()=>(lead-=.25)>0);  // ↳ Ruft Run auf
            var route=v.PlanShopping(split:true);  // ↳ Initialisiert route mit v.PlanShopping(split:true)
            if(route.Block==""){Accept(v.StartShopping(route));tours++;Run(5,Moving);}  // ↳ Führt den Zweig aus, wenn route.Block==""
            if(v.Cart!.Lines.Count>0){  // ↳ Führt den Zweig aus, wenn v.Cart!.Lines.Count>0
                if(v.Player.At!=v.Hall.Checkout){Accept(v.Order("walk",v.Hall.Checkout));Run(5,Moving);}  // ↳ Führt den Zweig aus, wenn v.Player.At!=v.Hall.Checkout
                // Sometimes the farm stays undecided at the till.
                Run(6,()=>(idle-=.25)>0);  // ↳ Ruft Run auf
                // On offer days the till charges less than the list price.
                var bill=v.TillQuote();  // ↳ Initialisiert bill mit v.TillQuote()
                if(bill.Lines.Any(l=>l.Price<v.ListPrice(l.Key,l.Units)))cheaper++;  // ↳ Erhöht cheaper um eins, falls bill.Lines.Any(l=>l.Price<v.ListPrice(l…
                Accept(v.PayAtTill(bill));v=Reload(v);  // ↳ Prüft den Erfolg von v.PayAtTill(bill)
                Accept(v.CollectGoods());Run(40,Moving);  // ↳ Prüft den Erfolg von v.CollectGoods()
            }  // ↳ Ende von Bedingung v.Cart!.Lines.Count>0
            // On most days the household walks home in peace. Otherwise the hall closes with customers inside.
            if(random.Next(4)!=0)Run(9,()=>v.HallGuests.Count>0);  // ↳ Ruft Run auf, falls random.Next(4)!=0
            else{  // ↳ Führt den Alternativzweig aus
                // A morning round ends before the afternoon household sets out. The farm waits for it and closes the hall with it inside.
                if(slot==0)Run(9,()=>v.HallGuests.Count==0&&v.F.Minutes<Valley.VillageShoppingTimes[1]+20);  // ↳ Ruft Run auf, falls slot==0
                if(v.HallGuests.Count>0)closed++;  // ↳ Erhöht closed um eins, falls v.HallGuests.Count>0
            }  // ↳ Ende von Alternativzweig
            Accept(v.Finish());v=Reload(v);  // ↳ Prüft den Erfolg von v.Finish()
            Check(Valley.RangeGoods.Keys.All(k=>v.OnShelf(k)>=0)&&v.HallGuests.Count==0&&v.TillLine.Count==0,"Regal überzogen oder Halle nicht geschlossen");  // ↳ Prüft „Regal überzogen oder Halle nicht geschlossen“
            // Deliveries on the road: held back by snow or by the shortage of the season.
            if(v.F.Weather=="snow"&&v.OnTheRoad.Count>0)snowed++;  // ↳ Erhöht snowed um eins, falls v.F.Weather=="snow"&&v.OnTheRoad.Count>0
            if(v.ShortageOn(v.F.Day) is {} gap&&v.OnTheRoad.Any(load=>Valley.SupplierOf(load.Key)==gap.Supplier))scarce++;  // ↳ Erhöht scarce um eins, falls v.ShortageOn(v.F.Day) is {} gap&&v…
        }  // ↳ Ende von Zählschleife
        int packs=Valley.RangeGoods.Keys.Sum(v.VillageBought);  // ↳ Initialisiert packs mit die Summe für Valley.RangeGoods.Keys
        Check(tours>=day/2&&packs>=day/3&&seen()&&v.VillageTakings>0,  // ↳ Rundgänge und Käufe je gespieltem Tag, jedes Ereignis mindestens einmal
            $"Dorfalltag ohne Wettbewerb · {tours} Rundgänge · {packs} Käufe · {overtaken} überholt · {waits} angestellt · {lost} aufgegeben · {closed} geschlossen · {snowed} Schnee · {scarce} Engpass · {cheaper} Angebot");  // ↳ Übergibt $"Dorfalltag ohne Wettbewerb · {tours}…
        Console.WriteLine($"OK DORFALLTAG · {day} Tage · {tours} Rundgänge · {packs} Haushaltskäufe · {overtaken} überholte Regalwege · {waits}-mal angestellt · {lost}-mal gab ein Haushalt das Warten auf · {closed}-mal schloss die Halle mit Kundschaft · {snowed} Schneemorgen und {scarce} Engpassmorgen mit Ware unterwegs · {cheaper} Einkäufe zum Angebotspreis · jeder Zwischenstand gültig");  // ↳ Gibt $"OK DORFALLTAG · {days} Tage ·… aus
    }  // ↳ Ende von VillageDays
    // BP-065.03 · Every supplier needs its own time. Snow and a shortage hold deliveries back.
    static void Deliveries(){  // ↳ Definiert die Aktion Deliveries
        string[] busy=["saat","stauden","bau","glas","baumschule","land"];  // ↳ Initialisiert busy mit ["saat","stauden","bau","glas"…
        foreach(int length in new[]{7,14,28}){  // ↳ Verarbeitet jedes length aus new[]{7,14,28}
            var probe=Valley.Create(263);probe.F.Options.Length=length;  // ↳ Initialisiert probe mit Valley.Create(263)
            Check(probe.ShortageOfSeason(0)==null&&probe.ShortageAhead==null&&probe.ShortageOn(probe.F.Day+3)==null,"erste Jahreszeit ohne Engpass");  // ↳ Prüft „erste Jahreszeit ohne Engpass“
            HashSet<string> seen=[];  // ↳ Initialisiert seen mit []
            for(int quarter=1;quarter<=80;quarter++){  // ↳ Wiederholt den Schritt, solange quarter<=80
                var gap=probe.ShortageOfSeason(quarter)!;  // ↳ Initialisiert gap mit probe.ShortageOfSeason(quarter)!
                int first=probe.F.Day-probe.F.Calendar+quarter*length;  // ↳ Initialisiert first mit probe.F.Day-probe.F.Calendar…
                Check(gap.Supplier.Rush==quarter%4&&gap.From>=first+2&&gap.Until==gap.From+Valley.ShortageDays(length)-1&&  // ↳ Prüft gap.Supplier.Rush=…
                      gap.Until<=first+length-2&&gap.Until-gap.From+1<=Valley.MaxSupplyDelay,"Engpass in der Hochsaison "+quarter);  // ↳ Verknüpft die Teilausdrücke mit <=
                Check(Enumerable.Range(gap.From,gap.Until-gap.From+1).All(day=>probe.ShortageOn(day)==gap)&&  // ↳ Prüft Enumerable.Range(gap.From,gap…
                      probe.ShortageOn(gap.From-1)==null&&probe.ShortageOn(gap.Until+1)==null,"Grenzen des Engpasses "+quarter);  // ↳ Verknüpft die Teilausdrücke mit ==
                seen.Add(gap.Supplier.Key);  // ↳ Ergänzt gap.Supplier.Key in seen
            }  // ↳ Ende von Zählschleife
            Check(seen.SetEquals(busy),"jeder Lieferant mit Hochsaison");  // ↳ Prüft „jeder Lieferant mit Hochsaison“
        }  // ↳ Ende von Schleife über new[]{7,14,28}
        var v=Valley.Create(263);v.F.Money=2000;  // ↳ Initialisiert v mit Valley.Create(263)
        Accept(v.Build("kitchen",new(0,4)));  // ↳ Prüft den Erfolg von v.Build("kitchen",new(0,4))
        string jar=Valley.Library.Recipes["apfelmus"].Pack;  // ↳ Initialisiert jar mit Valley.Library.Recipes["apfelmus"].Pack
        string herb=Valley.RangeGoods.Values.First(p=>p.Kind==SupplyKind.Kräuter).Key;  // ↳ Initialisiert herb mit Valley.RangeGoods.Values.First(p=>p.Kind=…
        string tree=Valley.Library.Varieties.Keys.First();  // ↳ Initialisiert tree mit Valley.Library.Varieties.Keys.First()
        string[] wares=["pea","compost",jar,"lamp",herb,tree];  // ↳ Initialisiert wares mit ["pea","compost",jar,"lamp",herb,tree]
        var old=Reload(v);var raw=ValleyStore.Encode(old);  // ↳ Nutzt einen ladbaren Stand ohne aktiviertes Händlerbuch.
        Check(old.S.Retail==null&&old.PlanShelf(tree,3) is {Available:4,Delivery.Missing:0,Shortfall:null}&&  // ↳ Das volle Regal hat noch keinen Liefertermin.
              old.S.Retail==null&&raw.SequenceEqual(ValleyStore.Encode(old)),"Regalansicht startet keinen Dorfhandel");  // ↳ Schließt eine stille Aktivierung oder Nachbestellung durch Lesen aus.
        Check(wares.Select(key=>Valley.SupplierOf(key).Days).SequenceEqual([1,1,2,2,2,3])&&Valley.Suppliers.Length==7&&  // ↳ Prüft „jede Abteilung hat genau einen Lieferanten“
              Valley.Suppliers.SelectMany(s=>s.Kinds).Order().SequenceEqual(Enum.GetValues<SupplyKind>().Order()),"jede Abteilung hat genau einen Lieferanten");  // ↳ Ruft Valley.Suppliers….SequenceEqual auf
        Check(v.SupplyNews()==null&&v.OnTheRoad.Count==0&&wares.All(key=>v.RestockNote(key)==""&&v.Outlook(key).Next==0)&&  // ↳ Prüft „voller Markt ohne Bestellung“
              v.SupplyBoard().Count()==7&&v.SupplyBoard().All(r=>r is {OnOrder:0,Next:0,Gap:null,Snow:false}),"voller Markt ohne Bestellung");  // ↳ Verknüpft die Teilausdrücke mit ==
        Accept(v.Checkout(v.QuoteBasket(wares.Select(key=>new BasketLine(key,key==tree?3:1)))));  // ↳ Prüft den Erfolg von v.Checkout(v.QuoteBasket(wares…
        int day=v.F.Day;  // ↳ Initialisiert day mit v.F.Day
        decimal Wholesale(string key)=>Euro.Round(v.ListPrice(key,1)*.65m);  // ↳ Definiert die lokale Funktion Wholesale
        decimal income=v.S.Retail!.Shelves.Values.Sum(s=>s.Income);  // ↳ Initialisiert income mit die Summe für v.S.Retail!.Shelves.Values
        Check(v.S.Retail.Capital==240+income&&v.OnTheRoad.Count==0&&  // ↳ Prüft „Ausblick am Tag des Kaufs“
              v.RestockNote("pea")=="Nachschub morgen früh · 1 Stück."&&v.RestockNote(jar)=="Nachschub übermorgen · 1 Stück."&&  // ↳ Verknüpft die Teilausdrücke mit ==
              v.RestockNote(tree)=="Nachschub in 3 Tagen · 1 Stück."&&v.Outlook(tree) is {OnOrder:0,Units:1} ahead&&ahead.Next==day+3&&  // ↳ Verknüpft die Teilausdrücke mit ==
              v.QuoteBasket([new("pea",24)]).Block=="Erst die bezahlte Bestellung abholen."&&  // ↳ Verknüpft die Teilausdrücke mit ==
              v.SupplyBoard().Single(r=>r.Supplier.Key=="baumschule") is {OnOrder:0,Status:"liefert in 3 Tagen"} nursery&&nursery.Next==day+3,"Ausblick am Tag des Kaufs");  // ↳ Ruft v.SupplyBoard().Single auf
        Check(v.PlanShelf(tree,3) is {Available:1,Shortfall:1,Delivery:{Missing:3,OnOrder:0,Tonight:1,Later:2,Units:1}},"Drei Bäume fehlen vor der Bestellung");  // ↳ Ein freier und ein erwarteter Baum reichen für drei noch nicht aus.
        var start=ValleyStore.Encode(v);  // ↳ Initialisiert start mit ValleyStore.Encode(v)
        // Seed and compost are back the next morning. Jars, lamp and herb take two days, a tree three.
        Accept(v.Finish());v=Reload(v);  // ↳ Prüft den Erfolg von v.Finish()
        Check(v.F.Day==day+1&&v.OnShelf("pea")==24&&v.OnShelf("compost")==16&&v.OnShelf(jar)==23&&v.OnShelf("lamp")==11&&v.OnShelf(herb)==1&&v.OnShelf(tree)==1&&  // ↳ Prüft „Saat über Nacht, Gläser unterwegs“
              v.S.Retail!.Capital==240+income-Wholesale("pea")-Wholesale("compost")&&  // ↳ Verknüpft die Teilausdrücke mit ==
              v.OnTheRoad.Select(s=>(s.Key,s.Units,s.Due)).SequenceEqual(new[]{jar,"lamp",herb}.Order(StringComparer.Ordinal).Select(key=>(key,1,day+2)).Append((tree,1,day+3)))&&  // ↳ Ruft SequenceEqual auf
              v.RestockNote(jar)=="Nachschub morgen früh · 1 Stück."&&v.RestockNote(tree)=="Nachschub übermorgen · 1 Stück."&&v.RestockNote("pea")==""&&  // ↳ Verknüpft die Teilausdrücke mit ==
              v.SupplyNews()==null,"Saat über Nacht, Gläser unterwegs");  // ↳ Verknüpft die Teilausdrücke mit ==
        Check(v.PlanShelf(tree,3) is {Available:1,Shortfall:1,Delivery:{Missing:3,OnOrder:1,Tonight:1,Later:1}},"Ein Baum unterwegs, zwei noch offen");  // ↳ Überprüft die drei disjunkten Teilmengen nach dem Laden.
        Invalid(v,x=>x.S.Retail!.Incoming![0]=x.S.Retail.Incoming[0] with{Due=x.F.Day});  // ↳ Ruft Invalid auf
        Invalid(v,x=>x.S.Retail!.Incoming![^1]=x.S.Retail.Incoming[^1] with{Due=x.F.Day+Valley.MaxSupplyDelay+1});  // ↳ Ruft Invalid auf
        Invalid(v,x=>x.S.Retail!.Incoming![0]=x.S.Retail.Incoming[0] with{Units=0});  // ↳ Ruft Invalid auf
        Invalid(v,x=>x.S.Retail!.Incoming![0]=x.S.Retail.Incoming[0] with{Units=2});  // ↳ Ruft Invalid auf
        Invalid(v,x=>x.S.Retail!.Incoming![0]=x.S.Retail.Incoming[0] with{Key="radish"});  // ↳ Ruft Invalid auf
        Invalid(v,x=>x.S.Retail!.Incoming![0]=x.S.Retail.Incoming[0] with{Key="keine Ware"});  // ↳ Ruft Invalid auf
        Invalid(v,x=>x.S.Retail!.Incoming!.Reverse());  // ↳ Ruft Invalid auf
        Invalid(v,x=>x.S.Retail!.Incoming!.Add(x.S.Retail.Incoming[^1]));  // ↳ Ruft Invalid auf
        Invalid(v,x=>x.S.Retail!.Incoming=[]);  // ↳ Ruft Invalid auf
        Accept(v.Finish());v=Reload(v);  // ↳ Prüft den Erfolg von v.Finish()
        Check(v.OnShelf(jar)==24&&v.OnShelf("lamp")==12&&v.OnShelf(herb)==2&&v.OnShelf(tree)==1&&  // ↳ Prüft „Gläser, Lampe und Kraut nach zwei Tagen“
              v.OnTheRoad.Select(s=>(s.Key,s.Units,s.Due)).SequenceEqual([(tree,1,day+3),(tree,1,day+4)])&&  // ↳ Ruft SequenceEqual auf
              v.SupplyBoard().Single(r=>r.Supplier.Key=="baumschule") is {OnOrder:2} row&&row.Next==day+3&&  // ↳ Ruft v.SupplyBoard().Single auf
              v.SupplyBoard().Where(r=>r.Supplier.Key!="baumschule").All(r=>r is {OnOrder:0,Next:0}),"Gläser, Lampe und Kraut nach zwei Tagen");  // ↳ Ruft All auf
        Check(v.PlanShelf(tree,3) is {Available:1,Shortfall:1,Delivery:{OnOrder:2,Tonight:1,Later:0,Units:1}},"Zwei Bäume zu verschiedenen Terminen");  // ↳ Die erste Ankunft darf die zweite nicht vorwegnehmen.
        var together=Reload(v);together.F.Forecast="snow";  // ↳ Bringt die beiden laufenden Lieferungen auf denselben Ankunftstag.
        Check(together.PlanShelf(tree,3) is {Shortfall:0,Delivery:{Units:2,Snow:true}} pair&&pair.Delivery.Next==day+4,"Schnee führt zwei Lieferungen zusammen");  // ↳ Die zusammenfallenden Ankünfte decken nun den Wunsch.
        Accept(together.Finish());together=Reload(together);  // ↳ Lässt die verschobenen Wagen tatsächlich im Lieferbuch zusammenlaufen.
        Check(together.OnTheRoad.Contains(new Inbound(tree,2,day+4)),"Beide Bäume auf einer Anfahrt nach Schnee");  // ↳ Vergleicht die Vorausschau mit der gebündelten Bestellung.
        // Three trees were sold. One is ordered each night, so two loads at most are on the road.
        Accept(v.Finish());v=Reload(v);  // ↳ Prüft den Erfolg von v.Finish()
        Check(v.OnShelf(tree)==2&&v.OnOrder(tree)==2&&v.Arrivals().Select(a=>a.Day).SequenceEqual([day+4,day+5]),"erster Baum nach drei Tagen");  // ↳ Prüft „erster Baum nach drei Tagen“
        Check(v.PlanShelf(tree,3) is {Available:2,Shortfall:0,Delivery:{Missing:2,OnOrder:2,Tonight:0,Later:0}},"Erster Baum eingetroffen");  // ↳ Vom nächsten Termin an reicht der Bestand voraussichtlich aus.
        Accept(v.Finish());Accept(v.Finish());v=Reload(v);  // ↳ Prüft den Erfolg von v.Finish()
        Check(v.OnShelf(tree)==4&&v.OnTheRoad.Count==0&&v.S.Retail!.Incoming==null&&  // ↳ Prüft „Händler zahlt bei Lieferung“
              v.S.Retail.Capital==240+income-wares.Sum(key=>Wholesale(key)*(key==tree?3:1))&&v.RestockNote(tree)=="","Händler zahlt bei Lieferung");  // ↳ Verknüpft die Teilausdrücke mit ==
        Check(v.PlanShelf(tree,3) is {Available:4,Delivery.Missing:0,Shortfall:null},"Kein weiterer Nachschub");  // ↳ Das aufgefüllte Regal meldet keinen erfundenen Liefertermin.
        Console.WriteLine("OK REGAL UND NACHSCHUB · drei Bäume über fünf Nächte, erste Teilmenge, zwei Ankünfte bei Schnee zusammen, nach Laden vollständig aufgefüllt");  // ↳ Kennzeichnet die tatsächlich durchlaufene Nachbestellung.
        // Snow in the forecast: nothing arrives the next morning, everything comes a day later.
        var white=ValleyStore.Decode(start);  // ↳ Initialisiert white mit ValleyStore.Decode(start)
        white.F.Forecast="snow";  // ↳ Setzt white.F.Forecast auf "snow"
        Check(white.RestockNote("pea")=="Schnee hält die Lieferung auf. Nachschub übermorgen."&&white.Outlook("pea") is {Snow:true} late&&late.Next==day+2&&  // ↳ Prüft „Schnee in der Vorhersage“
              white.Outlook(jar) is {Snow:false} glass&&glass.Next==day+2&&  // ↳ Ruft white.Outlook mit jar auf
              white.SupplyBoard().Single(r=>r.Supplier.Key=="saat").Status=="Schnee · einen Tag später","Schnee in der Vorhersage");  // ↳ Verknüpft die Teilausdrücke mit ==
        Accept(white.Finish());white=Reload(white);  // ↳ Prüft den Erfolg von white.Finish()
        Check(white.F.Weather=="snow"&&white.OnShelf("pea")==23&&white.OnShelf("compost")==15&&white.S.Retail!.Capital==240+income&&  // ↳ Prüft „Schnee hält alle Lieferungen auf“
              white.OnTheRoad.Count==6&&white.OnTheRoad.Take(5).All(s=>s.Due==day+2)&&white.OnTheRoad[5]==new Inbound(tree,1,day+3)&&  // ↳ Verknüpft die Teilausdrücke mit ==
              white.SupplyNews()==$"Schnee · {white.WarningLead("lieferwagen")} Nachschub für den Fachmarkt frühestens morgen früh.","Schnee hält alle Lieferungen auf");  // ↳ Kopf und Nachschub wie bisher, Einleitung des Tages aus Warnungen.psv (BP-137.02)
        white.F.Forecast="sun";  // ↳ Setzt white.F.Forecast auf "sun"
        Check(white.RestockNote("pea")=="Nachschub morgen früh · 1 Stück.","Ausblick nach dem Schnee");  // ↳ Prüft „Ausblick nach dem Schnee“
        Accept(white.Finish());white=Reload(white);  // ↳ Prüft den Erfolg von white.Finish()
        Check(white.OnShelf("pea")==24&&white.OnShelf("compost")==16&&white.OnShelf(jar)==24&&white.OnShelf("lamp")==12&&white.OnShelf(herb)==2&&  // ↳ Prüft „Lieferung einen Tag später“
              white.OnOrder(tree)==2&&white.SupplyNews()==null,"Lieferung einen Tag später");  // ↳ Verknüpft die Teilausdrücke mit ==
        // A shortage in summer: the building supplier delivers nothing until it is over, the tree nursery carries on.
        var s=Valley.Create(263);s.F.Options.Length=7;s.F.Money=2000;  // ↳ Initialisiert s mit Valley.Create(263)
        var hole=s.ShortageOfSeason(1)!;  // ↳ Initialisiert hole mit s.ShortageOfSeason(1)!
        Check(hole.Supplier.Key=="bau"&&hole.Until==hole.From+1,"Baustoffhandel im Sommer");  // ↳ Prüft „Baustoffhandel im Sommer“
        while(s.F.Day<hole.From-2)Accept(s.Finish());  // ↳ Wiederholt den Block, solange s.F.Day<hole.From-2
        Check(s.SupplyNews()==null&&s.ShortageAhead==hole,"ohne Einkauf keine Meldung");  // ↳ Prüft „ohne Einkauf keine Meldung“
        Accept(s.Checkout(s.QuoteBasket([new("lamp",1),new(tree,1)])));  // ↳ Prüft den Erfolg von s.Checkout(s.QuoteBasket([new…
        string range=string.Join(", ",hole.Supplier.Kinds);  // ↳ Initialisiert range mit string.Join(", ",hole.Supplier.Kinds)
        Check(s.SupplyNews()==$"Lieferengpass von Tag {hole.From} bis Tag {hole.Until} · Der Baustoffhandel ({range}) liefert dann nicht. Was im Regal steht, bleibt zu kaufen."&&  // ↳ Prüft „Engpass zwei Tage vorher angekündigt“
              s.RestockNote("lamp")==$"Lieferengpass bis Tag {hole.Until} · Nachschub in 4 Tagen."&&  // ↳ Verknüpft die Teilausdrücke mit ==
              s.Outlook("lamp") is {Gap:not null,Snow:false} wait&&wait.Gap==hole&&wait.Next==hole.Until+1&&  // ↳ Ruft s.Outlook mit "lamp" auf
              s.RestockNote(tree)=="Nachschub in 3 Tagen · 1 Stück."&&s.Outlook(tree).Gap==null&&  // ↳ Verknüpft die Teilausdrücke mit ==
              s.SupplyBoard().Single(r=>r.Supplier.Key=="bau").Status==$"Engpass ab Tag {hole.From}","Engpass zwei Tage vorher angekündigt");  // ↳ Verknüpft die Teilausdrücke mit ==
        Accept(s.Finish());s=Reload(s);  // ↳ Prüft den Erfolg von s.Finish()
        Check(s.SupplyNews()==null&&s.OnTheRoad.SequenceEqual([new Inbound("lamp",1,hole.From),new Inbound(tree,1,hole.From+1)])&&  // ↳ Prüft „Bestellung vor dem Engpass“
              s.Outlook("lamp").Next==hole.Until+1,"Bestellung vor dem Engpass");  // ↳ Verknüpft die Teilausdrücke mit ==
        Accept(s.Finish());s=Reload(s);  // ↳ Prüft den Erfolg von s.Finish()
        Check(s.F.Day==hole.From&&s.ShortageOn(s.F.Day)==hole&&s.OnShelf("lamp")==11&&  // ↳ Prüft „Lampe wartet im Engpass“
              s.OnTheRoad.SequenceEqual([new Inbound(tree,1,hole.From+1),new Inbound("lamp",1,hole.Until+1)])&&  // ↳ Ruft s.OnTheRoad.SequenceEqual auf
              s.SupplyNews()==$"Lieferengpass bis Tag {hole.Until} · Der Baustoffhandel ({range}) liefert nicht. Was im Regal steht, bleibt zu kaufen."&&  // ↳ Verknüpft die Teilausdrücke mit ==
              s.RestockNote("lamp")==$"Lieferengpass bis Tag {hole.Until} · Nachschub übermorgen."&&  // ↳ Verknüpft die Teilausdrücke mit ==
              s.SupplyBoard().Single(r=>r.Supplier.Key=="bau") is {Status:var status,OnOrder:1}&&status==$"Engpass bis Tag {hole.Until}","Lampe wartet im Engpass");  // ↳ Ruft s.SupplyBoard().Single auf
        Check(s.PlanShelf("lamp",12) is {Shortfall:0,Delivery:{OnOrder:1,Tonight:0}} lampPlan&&lampPlan.Delivery.Next==hole.Until+1,"Offene Lampe im Engpass");  // ↳ Ein ausstehender Bausatz wird bei Verzögerung nicht doppelt bestellt.
        Accept(s.Finish());s=Reload(s);  // ↳ Prüft den Erfolg von s.Finish()
        Check(s.F.Day==hole.Until&&s.OnShelf(tree)==4&&s.OnShelf("lamp")==11&&s.OnOrder("lamp")==1&&s.SupplyNews()==null&&  // ↳ Prüft „Baum kommt trotz Engpass“
              s.RestockNote("lamp")==$"Lieferengpass bis Tag {hole.Until} · Nachschub morgen früh.","Baum kommt trotz Engpass");  // ↳ Verknüpft die Teilausdrücke mit ==
        Accept(s.Finish());s=Reload(s);  // ↳ Prüft den Erfolg von s.Finish()
        Check(s.OnShelf("lamp")==12&&s.OnTheRoad.Count==0&&s.ShortageAhead==null&&s.ShortageOn(s.F.Day)==null&&s.SupplyNews()==null&&  // ↳ Prüft „Lieferung am Morgen nach dem Engpass“
              s.SupplyBoard().Single(r=>r.Supplier.Key=="bau").Status=="liefert in 2 Tagen","Lieferung am Morgen nach dem Engpass");  // ↳ Verknüpft die Teilausdrücke mit ==
        Console.WriteLine($"OK LIEFERKETTE · {Valley.Suppliers.Length} Lieferanten · Saat über Nacht, Gläser nach 2 und Bäume nach 3 Tagen, Schnee hält einen Tag auf, Engpass im Sommer von Tag {hole.From} bis {hole.Until} mit Ankündigung, Zahlung bei Lieferung, jeder Morgen geladen");  // ↳ Gibt $"OK LIEFERKETTE · {Valley… aus
    }  // ↳ Ende von Deliveries
    // BP-065.21 · Offer days of the suppliers and the clearance before a plant range leaves the shelves.
    static void Offers(){  // ↳ Definiert die Aktion Offers
        static int Season(Valley w,int day)=>(w.F.Calendar+day-w.F.Day)/w.F.Options.Length%4;  // ↳ Definiert die lokale Funktion Season
        SupplyKind[] leavingInSummer=[SupplyKind.Gehölze,SupplyKind.Sträucher],leavingInWinter=[SupplyKind.Kräuter,SupplyKind.Blütenstauden,SupplyKind.Kübelpflanzen];  // ↳ Legt leavingInSummer, leavingInWinter vom Typ SupplyKind[] an
        int windows=0;  // ↳ Initialisiert windows mit 0
        foreach(uint seed in new uint[]{263,83})foreach(int length in new[]{7,14,28}){  // ↳ Verarbeitet jedes seed aus new uint[]{263,83}
            var probe=Valley.Create(seed);probe.F.Options.Length=length;  // ↳ Initialisiert probe mit Valley.Create(seed)
            // Offer days begin in the second week, so that a new farm starts at list prices.
            Check(probe.OfferOfWindow(0)==null&&Enumerable.Range(1,Valley.OfferWindow).All(day=>!probe.BargainsOn(day).Any(b=>!b.Clearance)),"erste Woche ohne Angebotstage");  // ↳ Prüft „erste Woche ohne Angebotstage“
            HashSet<string> seen=[];  // ↳ Initialisiert seen mit []
            int offers=0;  // ↳ Initialisiert offers mit 0
            for(int round=0;round<40;round++){  // ↳ Wiederholt den Schritt, solange round<40
                HashSet<string> turn=[];  // ↳ Initialisiert turn mit []
                for(int i=0;i<Valley.Suppliers.Length;i++){  // ↳ Wiederholt den Schritt, solange i<Valley.Suppliers.Length
                    int window=round*Valley.Suppliers.Length+i,first=window*Valley.OfferWindow+1;  // ↳ Legt window, first vom Typ int an
                    if(probe.OfferOfWindow(window) is not {} deal)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls probe.OfferOfWindow(window) is not {}…
                    Check(!deal.Clearance&&deal.From is var from&&(from==first+1||from==first+2)&&deal.Until==from+Valley.OfferDays-1&&  // ↳ Prüft !deal.Clearance&&deal.From is…
                          Valley.OfferSteps.Contains(deal.Percent)&&turn.Add(deal.Supplier.Key),"Angebotsfenster "+window);  // ↳ Sucht deal.Percent in Valley.OfferSteps
                    // Every department on sale during all offer days takes part, and no other.
                    Check(deal.Kinds.Any()&&deal.Kinds.SequenceEqual(deal.Supplier.Kinds.Where(kind=>  // ↳ Prüft deal.Kinds.Any()&&deal.Kinds…
                          Valley.OfferSeasons(kind).Contains(Season(probe,deal.From))&&Valley.OfferSeasons(kind).Contains(Season(probe,deal.Until)))),"Abteilungen im Angebot "+window);  // ↳ Verknüpft die Teilausdrücke mit &&
                    Check(Enumerable.Range(deal.From,Valley.OfferDays+2).All(day=>probe.ShortageOn(day)?.Supplier!=deal.Supplier),"Angebot trifft Engpass "+window);  // ↳ Prüft Enumerable.Range(deal.From…
                    Check(Enumerable.Range(deal.From,Valley.OfferDays).All(day=>probe.BargainsOn(day).Contains(deal))&&  // ↳ Prüft Enumerable.Range(deal.From…
                          !probe.BargainsOn(deal.From-1).Contains(deal)&&!probe.BargainsOn(deal.Until+1).Contains(deal),"Grenzen des Angebots "+window);  // ↳ Ergänzt die Argumente von Check
                    offers++;seen.Add(deal.Supplier.Key);  // ↳ Erhöht offers um eins
                }  // ↳ Ende von Zählschleife
            }  // ↳ Ende von Zählschleife
            Check(seen.Count==Valley.Suppliers.Length&&offers>=210,$"jeder Lieferant mit Angebotstagen · {offers} von 280 Fenstern");  // ↳ Prüft seen.Count==Valley.Suppliers…
            windows+=offers;  // ↳ Ergänzt windows um offers
            // Clearance: the last two days before woody plants leave in summer and pot plants in winter.
            int origin=probe.F.Day-probe.F.Calendar;  // ↳ Initialisiert origin mit probe.F.Day-probe.F.Calendar
            for(int year=0;year<3;year++){  // ↳ Wiederholt den Schritt, solange year<3
                (int First,string Key,SupplyKind[] Kinds)[] ends=[(origin+(year*4+1)*length,"baumschule",leavingInSummer),(origin+(year*4+3)*length,"stauden",leavingInWinter)];  // ↳ Initialisiert ends mit [(origin+(year*4+1)*length,"baumschule"…
                foreach(var (first,key,kinds) in ends){  // ↳ Setzt Offers fort
                    for(int day=first-Valley.ClearanceDays;day<first;day++)  // ↳ Wiederholt den Schritt, solange day<first
                        Check(probe.BargainsOn(day).Single(b=>b.Clearance) is {Percent:Valley.ClearancePercent} closing&&closing.Supplier.Key==key&&  // ↳ Prüft probe.BargainsOn(day).Single(b…
                              closing.From==first-Valley.ClearanceDays&&closing.Until==first-1&&closing.Kinds.SequenceEqual(kinds),$"Saisonschluss an Tag {day}");  // ↳ Verknüpft die Teilausdrücke mit ==
                    Check(!probe.BargainsOn(first-Valley.ClearanceDays-1).Any(b=>b.Clearance)&&!probe.BargainsOn(first).Any(b=>b.Clearance),"Grenzen des Saisonschlusses");  // ↳ Prüft „Grenzen des Saisonschlusses“
                }  // ↳ Ende von Zählschleife
                int autumn=origin+(year*4+2)*length,spring=origin+(year*4+4)*length;  // ↳ Legt autumn, spring vom Typ int an
                Check(!probe.BargainsOn(autumn-1).Any(b=>b.Clearance)&&!probe.BargainsOn(spring-1).Any(b=>b.Clearance),"kein Saisonschluss vor Herbst und Frühling");  // ↳ Prüft „kein Saisonschluss vor Herbst und Frühling“
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Schleife über new[]{7,14,28}
        // Offer days of the farm supplier: compost is cheaper, seed keeps its price.
        var v=Valley.Create(263);v.F.Options.Length=7;v.F.Money=500;  // ↳ Initialisiert v mit Valley.Create(263)
        Accept(v.SaveBasket([new("compost",2)]));  // ↳ Prüft den Erfolg von v.SaveBasket([new("compost",2)])
        var deal15=Enumerable.Range(1,40).Select(v.OfferOfWindow).First(o=>o?.Supplier.Key=="land")!;  // ↳ Initialisiert deal15 mit Enumerable.Range(1,40).Select(v…
        int percent=deal15.Percent;  // ↳ Initialisiert percent mit deal15.Percent
        BasketLine[] basket=[new("compost",2),new("pea",5)];  // ↳ Initialisiert basket mit [new("compost",2),new("pea",5)]
        while(v.F.Day<deal15.From-1)Accept(v.Finish());  // ↳ Wiederholt den Block, solange v.F.Day<deal15.From-1
        v=Reload(v);v.Observe();  // ↳ Setzt v auf Reload(v)
        var early=v.QuoteBasket(basket);  // ↳ Initialisiert early mit v.QuoteBasket(basket)
        Check(v.Bargains.Count==0&&v.Off("compost")==0&&v.OfferTag("compost")==""&&v.OfferNote("compost")==""&&  // ↳ Prüft „Vortag des Angebots“
              v.ShelfPrice("compost",2)==v.ListPrice("compost",2)&&early.Block==""&&early.Cost==v.ListPrice("compost",2)+v.ListPrice("pea",5)&&  // ↳ Verknüpft die Teilausdrücke mit ==
              v.BargainsAhead.Single()==deal15&&v.BargainBoard().Single()==$"Ab morgen · Landhandel · {percent} % auf Garten, Tierbedarf"&&  // ↳ Verknüpft die Teilausdrücke mit ==
              v.SupplyBoard().Single(r=>r.Supplier.Key=="land") is {Status:"Angebot ab morgen"} soon&&soon.Deal==deal15&&!v.OfferNews().Any()&&  // ↳ Ruft v.SupplyBoard().Single auf
              !v.ShopTerms(Valley.RangeGoods["compost"]).Contains("Angebot"),"Vortag des Angebots");  // ↳ Ergänzt die Argumente von Check
        Accept(v.Finish());v.Observe();  // ↳ Prüft den Erfolg von v.Finish()
        string news=$"Angebot bis Tag {deal15.Until} · Der Landhandel gibt {percent} % auf Garten, Tierbedarf.";  // ↳ Initialisiert news mit $"Angebot bis Tag {deal15.Until} · Der…
        Check(v.Notices.Count(n=>n.Text==news)==1&&v.Notices.First(n=>n.Path=="supplies") is {Kind:BulletinKind.Market} post&&  // ↳ Prüft „Angebot im Marktpostfach“
              post.Day==deal15.From&&post.Site==v.Market.Id&&post.Text==news,"Angebot im Marktpostfach");  // ↳ Verknüpft die Teilausdrücke mit ==
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        decimal list=v.ListPrice("compost",2),reduced=Euro.Round(list*(100-percent)/100);  // ↳ Legt list, reduced vom Typ decimal an
        Check(v.F.Day==deal15.From&&v.Bargains.Single()==deal15&&v.BargainFor("compost")==deal15&&v.BargainFor("pea")==null&&  // ↳ Prüft „erster Angebotstag“
              v.Off("compost")==percent&&v.Off("pea")==0&&v.OfferTag("compost")==$"−{percent} %"&&v.OfferNote("compost")==$"Angebot bis Tag {deal15.Until}"&&  // ↳ Verknüpft die Teilausdrücke mit ==
              v.ShelfPrice("compost",2)==reduced&&reduced<list&&v.ShelfPrice("pea",5)==v.ListPrice("pea",5)&&  // ↳ Verknüpft die Teilausdrücke mit ==
              v.OfferNews().Single()==news&&  // ↳ Verknüpft die Teilausdrücke mit ==
              v.ShopTerms(Valley.RangeGoods["compost"]).EndsWith(" Angebot Rabatt reduziert Angebotstage",StringComparison.Ordinal)&&  // ↳ Ruft EndsWith auf
              !v.ShopTerms(Valley.RangeGoods["pea"]).Contains("Angebot")&&  // ↳ Ergänzt die Argumente von Check
              v.BargainBoard().Single()==$"Landhandel · {percent} % auf Garten, Tierbedarf · bis Tag {deal15.Until}"&&  // ↳ Verknüpft die Teilausdrücke mit ==
              v.SupplyBoard().Single(r=>r.Supplier.Key=="land") is {Deal:not null} row&&row.Status==$"Angebot {percent} %","erster Angebotstag");  // ↳ Ruft v.SupplyBoard().Single auf
        // Yesterday's quote names the old price. The till wants a fresh one, and nothing is booked.
        var untouched=ValleyStore.Encode(v);  // ↳ Initialisiert untouched mit ValleyStore.Encode(v)
        var stale=v.Checkout(early);  // ↳ Initialisiert stale mit v.Checkout(early)
        Check(!stale.Ok&&stale.Message=="Bestellung hat sich geändert. Angebot erneut prüfen."&&ValleyStore.Encode(v).SequenceEqual(untouched),"alter Preis an der Kasse");  // ↳ Prüft „alter Preis an der Kasse“
        var today=v.QuoteBasket(basket);  // ↳ Initialisiert today mit v.QuoteBasket(basket)
        decimal money=v.F.Money,capital=v.S.Retail!.Capital;  // ↳ Legt money, capital vom Typ decimal an
        Check(today.Block==""&&today.Cost==reduced+v.ListPrice("pea",5)&&today.Cost<early.Cost&&today.Lines[0].Price==reduced,"Angebotspreis im Warenkorb");  // ↳ Prüft „Angebotspreis im Warenkorb“
        Accept(v.Checkout(today));v=Reload(v);  // ↳ Prüft den Erfolg von v.Checkout(today)
        Check(v.F.Money==money-today.Cost&&v.S.Retail!.Capital==capital+today.Cost&&v.S.Retail.Shelves["compost"].Income==reduced&&  // ↳ Prüft „zum Angebotspreis bezahlt“
              v.PendingPurchase!.Lines[0]==new ReceiptLine("compost",2,reduced)&&v.S.Retail.LastSlip!.Lines[0].Price==reduced,"zum Angebotspreis bezahlt");  // ↳ Verknüpft die Teilausdrücke mit ==
        // A receipt carries the list price or one of the offer steps, nothing in between.
        Invalid(v,x=>x.S.Retail!.Order!.Lines[0]=x.S.Retail.Order.Lines[0] with{Price=Euro.Round(list*.88m)});  // ↳ Ruft Invalid auf
        Invalid(v,x=>x.S.Retail!.Order!.Lines[0]=x.S.Retail.Order.Lines[0] with{Price=Euro.Round(list*.70m)});  // ↳ Ruft Invalid auf
        Invalid(v,x=>x.S.Retail!.LastSlip!.Lines[0]=x.S.Retail.LastSlip.Lines[0] with{Price=Euro.Round(list*.88m)});  // ↳ Ruft Invalid auf
        Invalid(v,x=>x.S.Retail!.Shelves["compost"].Income=Euro.Round(list*.60m));  // ↳ Ruft Invalid auf
        // The offer ends, the paid order waits at the market. Receipt and ledger stay valid.
        while(v.F.Day<=deal15.Until)Accept(v.Finish());  // ↳ Wiederholt den Block, solange v.F.Day<=deal15.Until
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        var late=v.QuoteBasket([new("compost",2)]);  // ↳ Initialisiert late mit v.QuoteBasket([new("compost",2)])
        Check(v.Bargains.Count==0&&v.Off("compost")==0&&v.ShelfPrice("compost",2)==list&&late.Block=="Erst die bezahlte Bestellung abholen."&&late.Cost==list&&  // ↳ Prüft „nach dem Angebot“
              v.PendingPurchase!.Lines[0].Price==reduced&&v.SupplyBoard().Single(r=>r.Supplier.Key=="land") is {Deal:null,Status:"liefert über Nacht"},"nach dem Angebot");  // ↳ Verknüpft die Teilausdrücke mit ==
        Accept(v.CollectGoods());Drain(v);v=Reload(v);  // ↳ Prüft den Erfolg von v.CollectGoods()
        Check(v.PendingPurchase==null&&v.InStore("compost")==2&&v.S.Retail!.LastSlip!.Lines[0].Price==reduced,"Abholung nach dem Angebot");  // ↳ Prüft „Abholung nach dem Angebot“
        // Offer days of the seed house: the quantity discount stays, the offer comes on top. Paid at the till in the hall.
        var seedDays=Enumerable.Range(1,40).Select(v.OfferOfWindow).First(o=>o?.Supplier.Key=="saat"&&o.From>v.F.Day)!;  // ↳ Initialisiert seedDays mit Enumerable.Range(1,40).Select(v…
        while(v.F.Day<seedDays.From)Accept(v.Finish());  // ↳ Wiederholt den Block, solange v.F.Day<seedDays.From
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        string bulk=Valley.RangeGoods.Values.First(p=>p.Kind==SupplyKind.Großpackungen).Key;  // ↳ Initialisiert bulk mit Valley.RangeGoods.Values.First(p=>p.Kind=…
        decimal five=v.ListPrice("pea",5),fiveNow=Euro.Round(five*(100-seedDays.Percent)/100);  // ↳ Legt five, fiveNow vom Typ decimal an
        Check(five<5*v.ListPrice("pea",1)&&v.ShelfPrice("pea",5)==fiveNow&&fiveNow<five&&v.Off(bulk)==seedDays.Percent&&v.Off("compost")==0&&  // ↳ Prüft „Mengenrabatt und Angebot“
              v.ShelfPrice(bulk,1)==Euro.Round(v.ListPrice(bulk,1)*(100-seedDays.Percent)/100),"Mengenrabatt und Angebot");  // ↳ Verknüpft die Teilausdrücke mit ==
        Walk(v,v.Hall.Service);Accept(v.TakeCart(CartSize.Einkaufswagen));Accept(v.FetchItem("pea",5));Drain(v);  // ↳ Ruft Walk auf
        Walk(v,v.Hall.Checkout);  // ↳ Ruft Walk auf
        var bill=v.TillQuote();  // ↳ Initialisiert bill mit v.TillQuote()
        Check(v.F.Minutes<Valley.VillageShoppingTimes[0]&&bill.Block==""&&bill.Lines.Single()==new ReceiptLine("pea",5,fiveNow),"Angebotspreis an der Kasse");  // ↳ Prüft „Angebotspreis an der Kasse“
        Accept(v.PayAtTill(bill));v=Reload(v);  // ↳ Prüft den Erfolg von v.PayAtTill(bill)
        Check(v.PendingPurchase!.Lines.Single().Price==fiveNow,"Beleg der Kasse");  // ↳ Prüft „Beleg der Kasse“
        // A household takes the offer too and pays today's price from its own purse.
        var village=Valley.Create(263);village.F.Options.Length=7;  // ↳ Initialisiert village mit Valley.Create(263)
        // Households only shop once the farm has used the market: a saved list opens the ledger.
        Accept(village.SaveBasket([new("compost",1)]));  // ↳ Prüft den Erfolg von village.SaveBasket([new…
        while(village.F.Day<deal15.From)Accept(village.Finish());  // ↳ Wiederholt den Block, solange village.F.Day<deal15.From
        (int Slot,int Who,string Key) visit=(-1,-1,"");  // ↳ Initialisiert visit mit (-1,-1,"")
        for(;village.F.Day<=deal15.Until&&visit.Slot<0;){  // ↳ Wiederholt den Schritt, solange village.F.Day<=deal15.Until&&visit.Slot<0
            for(int slot=0;slot<Valley.VillageShoppingTimes.Length&&visit.Slot<0;slot++){  // ↳ Wiederholt den Schritt, solange slot<Valley.VillageShoppingTimes…
                var (who,wanted)=village.VillageVisit(slot);  // ↳ Setzt var (who,wanted) auf village.VillageVisit(slot)
                if(who>=0&&wanted.Length>0&&village.Off(wanted[0])>0&&village.OnShelf(wanted[0])>0)visit=(slot,who,wanted[0]);  // ↳ Setzt visit auf (slot,who,wanted[0]), falls who>=0&&wanted.Length>0&&village.Off…
            }  // ↳ Ende von Zählschleife
            if(visit.Slot<0)Accept(village.Finish());  // ↳ Prüft den Erfolg von village.Finish(), falls visit.Slot<0
        }  // ↳ Ende von Zählschleife
        Check(visit.Slot>=0,"kein Haushalt greift zum Angebot");  // ↳ Prüft „kein Haushalt greift zum Angebot“
        village=Reload(village);  // ↳ Setzt village auf Reload(village)
        var buyer=village.S.People[visit.Who];  // ↳ Initialisiert buyer mit village.S.People[visit.Who]
        decimal purse=buyer.Wallet,takings=village.VillageTakings,pack=village.ShelfPrice(visit.Key,1);  // ↳ Legt purse, takings, pack vom Typ decimal an
        int had=village.VillageBought(visit.Key);  // ↳ Initialisiert had mit village.VillageBought(visit.Key)
        village.F.Minutes=Valley.VillageShoppingTimes[visit.Slot]-.5;  // ↳ Setzt village.F.Minutes auf Valley.VillageShoppingTimes[visit.Slot]-.5
        Wait(village,()=>village.VillageBought(visit.Key)==had+1);  // ↳ Ruft Wait auf
        village=Reload(village);  // ↳ Setzt village auf Reload(village)
        decimal paid=purse-village.S.People[visit.Who].Wallet;  // ↳ Initialisiert paid mit purse-village.S.People[visit.Who].Wallet
        Check(pack<village.ListPrice(visit.Key,1)&&paid>=pack&&village.VillageTakings-takings==paid&&  // ↳ Prüft „Haushalt zahlt den Angebotspreis“
              village.S.Retail!.Shelves[visit.Key].VillageIncome<village.ListPrice(visit.Key,1)*village.S.Retail.Shelves[visit.Key].Village,"Haushalt zahlt den Angebotspreis");  // ↳ Verknüpft die Teilausdrücke mit <
        // Offer days and a clearance of the same nursery meet: each department once, with the larger reduction.
        var both=Valley.Create(263);both.F.Options.Length=7;  // ↳ Initialisiert both mit Valley.Create(263)
        Accept(both.SaveBasket([new("compost",1)]));  // ↳ Prüft den Erfolg von both.SaveBasket([new("compost",1…
        int meet=Enumerable.Range(1,700).First(day=>both.BargainsOn(day) is {Count:2} pair&&pair[0].Supplier==pair[1].Supplier&&pair[0].Kinds.Intersect(pair[1].Kinds).Any());  // ↳ Initialisiert meet mit Enumerable.Range(1,700).First(day=>both…
        var small=both.BargainsOn(meet).Single(b=>!b.Clearance);  // ↳ Initialisiert small mit den eindeutigen Treffer aus both.BargainsOn(meet)
        var sale=both.BargainsOn(meet).Single(b=>b.Clearance);  // ↳ Initialisiert sale mit den eindeutigen Treffer aus both.BargainsOn(meet)
        string plant=Valley.RangeGoods.Values.First(p=>p.Kind==sale.Kinds.First()).Key;  // ↳ Initialisiert plant mit Valley.RangeGoods.Values.First(p=>p.Kind=…
        while(both.F.Day<meet-1)Accept(both.Finish());  // ↳ Wiederholt den Block, solange both.F.Day<meet-1
        both.Observe();Accept(both.Finish());both.Observe();  // ↳ Ruft both.Observe auf
        Check(both.Notices.First(n=>n.Path=="supplies") is {} last&&last.Day==sale.From&&last.Text==  // ↳ Prüft „Saisonschluss im Marktpostfach“
              $"Saisonschluss bis Tag {sale.Until} · {sale.Supplier.The} gibt {Valley.ClearancePercent} % auf {sale.Range}. Im {Data.Book.Seasons[Season(both,sale.Until+1)]} sind sie nicht im Sortiment.","Saisonschluss im Marktpostfach");  // ↳ Ergänzt die Argumente von Check
        both=Reload(both);  // ↳ Setzt both auf Reload(both)
        Check(small.Percent<sale.Percent&&both.Bargains.Count==2&&both.BargainFor(plant)==sale&&both.Off(plant)==Valley.ClearancePercent&&  // ↳ Prüft „Saisonschluss vor Angebot“
              both.OfferNote(plant)==$"Saisonschluss bis Tag {sale.Until}"&&both.ShelfPrice(plant,1)==Euro.Round(both.ListPrice(plant,1)*.75m)&&  // ↳ Verknüpft die Teilausdrücke mit ==
              both.BargainBoard().Count(line=>line.StartsWith(sale.Supplier.Name,StringComparison.Ordinal))==(small.Kinds.Except(sale.Kinds).Any()?2:1)&&  // ↳ Verknüpft die Teilausdrücke mit ==
              both.SupplyBoard().Single(r=>r.Supplier==sale.Supplier) is {Deal:{Clearance:true}} shown&&shown.Status==$"Saisonschluss {Valley.ClearancePercent} %",  // ↳ Ruft Single auf
              "Saisonschluss vor Angebot");  // ↳ Übergibt "Saisonschluss vor Angebot"
        var clearance=Reload(both);clearance.F.Money=500;  // ↳ Nutzt die wirkliche Abverkaufsfrist einer saisonalen Pflanze.
        Accept(clearance.Checkout(clearance.QuoteBasket([new(plant,1)])));  // ↳ Erzeugt eine echte Lücke noch während des Angebots.
        var deferred=clearance.PlanShelf(plant,1);  // ↳ Ohne Saisonprüfung würde die Lieferung außerhalb des Sortiments eintreffen.
        int due=clearance.F.Day+Valley.SupplierOf(plant).Days;  // ↳ Unabhängiger Vergleich mit dem normalen Liefervorlauf.
        Check(!Valley.OfferSeasons(Valley.RangeGoods[plant].Kind).Contains(Season(clearance,due))&&  // ↳ Die reguläre Lieferung würde das Verkaufsfenster verpassen.
            deferred is {InSeason:true,NextInSeason:true,OfferEnds:true,Shortfall:0,Delivery:{Tonight:0,Later:1,OnOrder:0}}&&  // ↳ Die vertagte Lieferung wird erst nach der Pause nutzbar.
            deferred.Delivery.Next==sale.Until+clearance.F.Options.Length+1&&deferred.Delivery.Resume>sale.Until,"Angebot endet vor der neu geplanten Lieferung");  // ↳ Die heutige Ermäßigung gilt nicht zur Wiederöffnung.
        while(both.F.Day<=sale.Until)Accept(both.Finish());  // ↳ Wiederholt den Block, solange both.F.Day<=sale.Until
        Check(!both.InSeason(plant)&&both.Off(plant)==0&&both.Bargains.All(b=>!b.Clearance),"nach dem Saisonschluss außerhalb der Saison");  // ↳ Prüft „nach dem Saisonschluss außerhalb der Saison“
        Console.WriteLine($"OK ANGEBOTE · {windows} Angebotsfenster in sechs Kalendern, Saisonschluss von Baumschule und Staudengärtnerei · {percent} % auf Kompost von Tag {deal15.From} bis {deal15.Until}, alter Preis an der Kasse abgewiesen, Beleg nach dem Angebot gültig · Mengenrabatt und {seedDays.Percent} % auf Saat an der Kasse · {village.S.People[visit.Who].Name} zahlt den Angebotspreis · an Tag {meet} gilt {sale.Percent} % Saisonschluss vor {small.Percent} % Angebot");  // ↳ Gibt $"OK ANGEBOTE · {windows}… aus
    }  // ↳ Ende von Offers
    // BP-065.22 · A pre-order brings more than the rack holds. It waits at the dispatch counter and is paid on collection.
    static void SupplierPrices(){  // ↳ Prüft alle Stückpreise unabhängig von der gemeinsamen Lieferantenfunktion.
        var v=Valley.Create(263);var before=ValleyStore.Encode(v);  // ↳ Die Preisprüfung bleibt eine Abfrage.
        int edges=0,different=0;  // ↳ Zählt halbe Cent und Unterschiede zur Rundung nach der Multiplikation.
        foreach(var item in Valley.RangeGoods.Values){  // ↳ Schließt Werkzeuge, Pflanzen und jede Packungsgröße ein.
            decimal raw=v.ListPrice(item.Key,1)*65/100;  // ↳ Nutzt den Listenpreis des einzelnen Artikels ohne Tagesaktion.
            decimal expected=decimal.Round(raw,2,MidpointRounding.AwayFromZero);  // ↳ Rechnet die Rundung für die Gegenprobe selbst aus.
            Check(v.SupplierUnitCost(item.Key)==expected,"Lieferantenpreis "+item.Key);  // ↳ Prüft den centgenauen Stückpreis.
            if(raw*100%1==.5m)edges++;  // ↳ Die Rundungsgrenze muss im Sortiment tatsächlich vorkommen.
            if(item.Shelf>=2&&2*expected!=decimal.Round(2*raw,2,MidpointRounding.AwayFromZero))different++;  // ↳ Belegt die Bedeutung der Reihenfolge.
        }  // ↳ Ende des Artikelvergleichs.
        Check(edges>0&&different>0&&before.SequenceEqual(ValleyStore.Encode(v)),"Lieferantenprüfung ohne Buchung");  // ↳ Der Vergleich darf keinen Fachmarkt aktivieren.
        Console.WriteLine($"OK LIEFERANTENPREIS · {Valley.RangeGoods.Count} Artikel, {edges} Halbcentfälle, {different} Unterschiede bei zwei Stück durch spätere Rundung");  // ↳ Meldet die tatsächlich belegten Grenzfälle.
    }  // ↳ Ende der Gegenprobe.
    static void RepeatRequests(){  // ↳ Prüft die Zuordnung zur Bestellung unabhängig vom Preis.
        var start=Valley.Create(263);start.F.Money=1000;start.S.Barrow=true;  // ↳ Schafft Platz für eine vollständige Abholung.
        void Order(Valley v){  // ↳ Bestellt jeweils dieselbe Menge zum selben Preis.
            Accept(v.PlacePreorder(v.QuotePreorder("pea",30)));  // ↳ Dreißig Portionen übersteigen das Regal.
            for(int i=0;i<Valley.MaxPreorderWait&&v.PreorderOf("pea") is {Ready:false};i++)Accept(v.Finish());  // ↳ Wartet auf die Lieferung.
            Check(v.PreorderOf("pea") is {Ready:true},"Erbsensaat fehlt an der Ausgabe");  // ↳ Prüft den tatsächlichen Wareneingang.
        }  // ↳ Ende der wiederholten Bestellung.
        Order(start);  // ↳ Der erste Bestand bildet den gemeinsamen Ausgangspunkt.
        foreach(bool cancel in new[]{true,false}){  // ↳ Trennt Streichung und Ablauf der Abholfrist.
            var v=Reload(start);var stale=v.QuoteReady();  // ↳ Die Freigabe stammt von diesem Hof vor dem Wegfall der Zusage.
            if(cancel)Accept(v.CancelPreorder("pea"));  // ↳ Die aktive Zusage wird gestrichen.
            else for(int i=0;i<=Valley.HoldDays;i++)Accept(v.Finish());  // ↳ Die Abholfrist läuft ohne Zahlung aus.
            Check(v.Preorders.Count==0&&!v.PayPreorders(stale).Ok,"Veraltete Abholung ohne Bestellung");  // ↳ Der alte Schein hat seine Gültigkeit verloren.
            Order(v);var fresh=v.QuoteReady();var state=ValleyStore.Encode(v);  // ↳ Die zweite Bestellung hat dieselben sichtbaren Beträge.
            Check(stale.Cost==fresh.Cost&&stale.Lines.SequenceEqual(fresh.Lines)&&!v.PayPreorders(stale).Ok&&  // ↳ Keine Übertragung der alten Freigabe.
                v.QuoteReady(["pea","pea"]).Block!=""&&state.SequenceEqual(ValleyStore.Encode(v)),"Spätere gleich teure Bestellung mit altem Beleg bezahlt");  // ↳ Auch eine doppelte Zeile darf nichts verändern.
            Accept(v.PayPreorders(fresh));Check(!v.PayPreorders(fresh).Ok,"Doppelte Zahlung");  // ↳ Die echte zweite Zusage ist genau einmal zahlbar.
            Accept(v.CollectGoods());Check(!v.CollectGoods().Ok,"Doppelte Abholung");Drain(v);  // ↳ Holt die Ware einmal ab.
            var slip=v.QuoteReturn([new("pea",1)]);Accept(v.StartReturn(slip));Drain(v);  // ↳ Von dreißig Portionen geht eine zurück.
            var next=v.QuoteReturn([new("pea",1)]);state=ValleyStore.Encode(v);  // ↳ Die zweite Einzelportion ist gleich viel wert.
            Check(next.Cost==slip.Cost&&!v.StartReturn(slip).Ok&&state.SequenceEqual(ValleyStore.Encode(v)),"Teilrückgabe erneut ausgelöst");  // ↳ Eine zweite Rückgabe braucht ihre eigene Bestätigung.
            Accept(v.StartReturn(next));Drain(v);v=Reload(v);  // ↳ Nach dem Laden bleiben die übrigen achtundzwanzig Portionen rückgabefähig.
            Accept(v.StartReturn(v.QuoteReturn([new("pea",28)])));Drain(v);v=Reload(v);  // ↳ Schließt den Restbeleg ab.
            Check(v.F.Money==1000&&v.OpenReturn("pea")==0&&v.FreeSeed("pea")==0,"Restmenge oder Erstattung nach zweiter Freigabe");  // ↳ Prüft die geschlossene Bilanz.
        }  // ↳ Ende der beiden Abholfälle.
        Console.WriteLine("OK BELEGBINDUNG · Storno und Verfall, gleiche Neubestellung, Zahlung und Abholung einmalig, Rückgabe 1 + 1 + 28");  // ↳ Kennzeichnet die Gegenprobe.
    }  // ↳ Ende der Belegprüfung.
    static void Preorders(){  // ↳ Definiert die Aktion Preorders
        string shrub=Valley.RangeGoods.Values.First(p=>p.Kind==SupplyKind.Sträucher).Key;  // ↳ Initialisiert shrub mit Valley.RangeGoods.Values.First(p=>p.Kind=…
        string herb=Valley.RangeGoods.Values.First(p=>p.Kind==SupplyKind.Kräuter).Key;  // ↳ Initialisiert herb mit Valley.RangeGoods.Values.First(p=>p.Kind=…
        string tool=Valley.RangeGoods.Values.First(p=>p.Kind==SupplyKind.Werkzeuge).Key;  // ↳ Initialisiert tool mit Valley.RangeGoods.Values.First(p=>p.Kind=…
        string tree=Valley.Library.Varieties.Keys.First();  // ↳ Initialisiert tree mit Valley.Library.Varieties.Keys.First()
        string jar=Valley.Library.Recipes["apfelmus"].Pack;  // ↳ Initialisiert jar mit Valley.Library.Recipes["apfelmus"].Pack
        static string Name(string key)=>Valley.RangeGoods[key].Name;  // ↳ Definiert die lokale Funktion Name
        Check(Valley.PreorderLimit(Valley.RangeGoods[shrub])==8&&Valley.PreorderLimit(Valley.RangeGoods[tree])==8&&  // ↳ Prüft „Höchstmengen der Vorbestellung“
              Valley.PreorderLimit(Valley.RangeGoods["pea"])==48&&Valley.PreorderLimit(Valley.RangeGoods["compost"])==32&&  // ↳ Verknüpft die Teilausdrücke mit ==
              Valley.PreorderLimit(Valley.RangeGoods[tool])==0,"Höchstmengen der Vorbestellung");  // ↳ Verknüpft die Teilausdrücke mit ==
        var v=Valley.Create(263);v.F.Money=3000;v.S.Barrow=true;  // ↳ Initialisiert v mit Valley.Create(263)
        int day=v.F.Day;  // ↳ Initialisiert day mit v.F.Day
        // Nothing is stored before the first pre-order, and whatever stands on the rack is simply bought.
        Check(v.Preorders.Count==0&&v.S.Retail==null&&v.PreorderOf("pea")==null&&!v.Deliveries.Any()&&!v.PreorderNews().Any()&&  // ↳ Prüft „Regal zuerst und Grenzen der Vorbestellung“
              v.QuoteReady().Block=="Keine Vorbestellung liegt zur Abholung bereit."&&  // ↳ Verknüpft die Teilausdrücke mit ==
              v.QuotePreorder("pea",24).Block=="24 Stück stehen im Regal. Vorbestellen kannst du, was heute fehlt."&&  // ↳ Verknüpft die Teilausdrücke mit ==
              v.QuotePreorder("pea",49).Block=="Eine Vorbestellung fasst höchstens 48 Stück."&&v.QuotePreorder("pea",0).Block=="Eine Vorbestellung fasst höchstens 48 Stück."&&  // ↳ Verknüpft die Teilausdrücke mit ==
              v.QuotePreorder(tool,1).Block==$"{Name(tool)} gibt es nur einzeln aus dem Regal."&&  // ↳ Verknüpft die Teilausdrücke mit ==
              v.QuotePreorder("keine Ware",1).Block=="Unbekannter Artikel."&&  // ↳ Verknüpft die Teilausdrücke mit ==
              v.QuotePreorder(jar,25).Block=="Für die Gläser brauchst du eine Einkochküche."&&  // ↳ Verknüpft die Teilausdrücke mit ==
              !v.CancelPreorder("pea").Ok&&!v.PlacePreorder(v.QuotePreorder("pea",24)).Ok&&v.S.Retail==null,"Regal zuerst und Grenzen der Vorbestellung");  // ↳ Ergänzt die Argumente von Check
        var wish=v.QuotePreorder(shrub,8);  // ↳ Initialisiert wish mit v.QuotePreorder(shrub,8)
        decimal shrubPrice=v.ShelfPrice(shrub,8),money=v.F.Money;  // ↳ Legt shrubPrice, money vom Typ decimal an
        Check(wish==new PreorderTerms(shrub,8,shrubPrice,day+3,"")&&v.PreorderDay(shrub)==day+3&&v.PreorderDay(herb)==day+2&&v.PreorderDay("pea")==day+1,"Zusage des Lieferanten");  // ↳ Prüft „Zusage des Lieferanten“
        var placed=v.PlacePreorder(wish);  // ↳ Initialisiert placed mit v.PlacePreorder(wish)
        Check(placed.Ok&&placed.Message==$"Vorbestellt · 8 × {Name(shrub)} · Lieferung in 3 Tagen · {Euro.Show(shrubPrice)} bei Abholung."&&  // ↳ Prüft „Vorbestellung ohne Zahlung und ohne Regal“
              v.F.Money==money&&v.S.Retail is {Capital:RetailLedger.InitialCash,Shelves.Count:0} opened&&opened.Since==day&&  // ↳ Verknüpft die Teilausdrücke mit ==
              v.Preorders.Single()==new Preorder(shrub,8,shrubPrice,day,day+3)&&v.PreorderOf(shrub) is {Ready:false} first&&first.Until==day+3+Valley.HoldDays&&  // ↳ Verknüpft die Teilausdrücke mit ==
              v.OnShelf(shrub)==2&&v.OnTheRoad.Count==0,"Vorbestellung ohne Zahlung und ohne Regal");  // ↳ Verknüpft die Teilausdrücke mit ==
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        Check(v.QuotePreorder(shrub,3).Block==$"Für {Name(shrub)} läuft schon eine Vorbestellung."&&!v.PlacePreorder(wish).Ok,"eine Vorbestellung je Artikel");  // ↳ Prüft „eine Vorbestellung je Artikel“
        Accept(v.PlacePreorder(v.QuotePreorder(herb,6)));  // ↳ Prüft den Erfolg von v.PlacePreorder(v.QuotePreorder…
        // A promise does not bind once price or day have changed: the terms are checked again when the order is placed.
        var seed=v.QuotePreorder("pea",30);  // ↳ Initialisiert seed mit v.QuotePreorder("pea",30)
        var stale=v.PlacePreorder(seed with{Price=seed.Price-1});  // ↳ Initialisiert stale mit v.PlacePreorder(seed with{Price=seed…
        Check(!stale.Ok&&stale.Message=="Preis oder Liefertag haben sich geändert. Vorbestellung erneut prüfen."&&v.Preorders.Count==2,"geänderte Zusage");  // ↳ Prüft „geänderte Zusage“
        Accept(v.PlacePreorder(seed));  // ↳ Prüft den Erfolg von v.PlacePreorder(seed)
        decimal herbPrice=v.PreorderOf(herb)!.Price,seedPrice=seed.Price;  // ↳ Legt herbPrice, seedPrice vom Typ decimal an
        Check(v.QuotePreorder("compost",20).Block=="Der Fachmarkt führt höchstens 3 Vorbestellungen für dich."&&  // ↳ Prüft „drei Vorbestellungen, Mengenrabatt zählt“
              v.Preorders.Select(p=>(p.Key,p.Units,p.Due)).SequenceEqual([(shrub,8,day+3),(herb,6,day+2),("pea",30,day+1)])&&  // ↳ Ruft SequenceEqual auf
              v.PreorderLine(v.PreorderOf("pea")!)==$"30 × {Name("pea")} · {Euro.Show(seedPrice)} · Lieferung morgen früh (Tag {day+1})"&&  // ↳ Verknüpft die Teilausdrücke mit ==
              v.QuoteReady().Block=="Keine Vorbestellung liegt zur Abholung bereit."&&v.QuoteReady(["pea"]).Block=="Vorbestellung prüfen."&&  // ↳ Verknüpft die Teilausdrücke mit ==
              seedPrice==v.ListPrice("pea",30)&&seedPrice<30*v.ListPrice("pea",1),"drei Vorbestellungen, Mengenrabatt zählt");  // ↳ Verknüpft die Teilausdrücke mit ==
        var start=ValleyStore.Encode(v);  // ↳ Initialisiert start mit ValleyStore.Encode(v)
        Invalid(v,x=>x.S.Retail!.Preorders=[]);  // ↳ Ruft Invalid auf
        Invalid(v,x=>x.S.Retail!.Preorders!.Add(new("compost",20,x.ShelfPrice("compost",20),x.F.Day,x.F.Day+1)));  // ↳ Ruft Invalid auf
        Invalid(v,x=>x.S.Retail!.Preorders![2]=x.S.Retail.Preorders[0]);  // ↳ Ruft Invalid auf
        Invalid(v,x=>x.S.Retail!.Preorders![2]=x.S.Retail.Preorders[2] with{Units=0});  // ↳ Ruft Invalid auf
        Invalid(v,x=>x.S.Retail!.Preorders![2]=x.S.Retail.Preorders[2] with{Units=49,Price=x.ShelfPrice("pea",49)});  // ↳ Ruft Invalid auf
        Invalid(v,x=>x.S.Retail!.Preorders![2]=new(tool,1,x.ListPrice(tool,1),x.F.Day,x.F.Day+3));  // ↳ Ruft Invalid auf
        Invalid(v,x=>x.S.Retail!.Preorders![2]=x.S.Retail.Preorders[2] with{Key="keine Ware"});  // ↳ Ruft Invalid auf
        Invalid(v,x=>x.S.Retail!.Preorders![2]=x.S.Retail.Preorders[2] with{Price=x.S.Retail.Preorders[2].Price-.01m});  // ↳ Ruft Invalid auf
        Invalid(v,x=>x.S.Retail!.Preorders![2]=x.S.Retail.Preorders[2] with{Placed=x.F.Day+1,Due=x.F.Day+2});  // ↳ Ruft Invalid auf
        Invalid(v,x=>x.S.Retail!.Preorders![2]=x.S.Retail.Preorders[2] with{Placed=x.F.Day-1});  // ↳ Ruft Invalid auf
        Invalid(v,x=>x.S.Retail!.Preorders![2]=x.S.Retail.Preorders[2] with{Due=x.F.Day});  // ↳ Ruft Invalid auf
        Invalid(v,x=>x.S.Retail!.Preorders![2]=x.S.Retail.Preorders[2] with{Due=x.F.Day+Valley.MaxPreorderWait+1});  // ↳ Ruft Invalid auf
        Invalid(v,x=>x.S.Retail!.Preorders![2]=x.S.Retail.Preorders[2] with{Ready=true});  // ↳ Ruft Invalid auf
        Invalid(v,x=>x.S.Retail!.Docked=[]);  // ↳ Ruft Invalid auf
        Invalid(v,x=>x.S.Retail!.Docked=["saat","saat"]);  // ↳ Ruft Invalid auf
        Invalid(v,x=>x.S.Retail!.Docked=["land","saat"]);  // ↳ Ruft Invalid auf
        Invalid(v,x=>x.S.Retail!.Docked=["post"]);  // ↳ Ruft Invalid auf
        // The seed house delivers over night. Its van came in the morning, the packs wait at the counter.
        v.Observe();Accept(v.Finish());v.Observe();  // ↳ Ruft v.Observe auf
        string ready=$"Vorbestellung abholbereit · 30 × {Name("pea")} für {Euro.Show(seedPrice)} · bis Tag {day+1+Valley.HoldDays} an der Ausgabe zurückgelegt. Bezahle im Fachmarkt unter „Vorbestellungen“.";  // ↳ Prüft den Weg zum Zahlungsreiter bei Ankunft an der Ausgabe.
        Check(v.F.Day==day+1&&v.PreorderOf("pea") is {Ready:true} seedReady&&seedReady.Due==day+1&&v.PreorderOf(herb) is {Ready:false}&&  // ↳ Prüft „Saat nach einer Nacht an der Ausgabe“
              v.PreorderNews().Single()==ready&&v.Notices.Count(n=>n.Text==ready&&n.Day==day+1&&n.Path=="supplies"&&n.Kind==BulletinKind.Market&&n.Site==v.Market.Id)==1&&  // ↳ Verknüpft die Teilausdrücke mit ==
              v.Deliveries.Select(s=>s.Key).SequenceEqual(["saat"])&&v.OnShelf("pea")==24&&v.S.Retail!.Capital==RetailLedger.InitialCash&&  // ↳ Ruft SequenceEqual mit ["saat"] auf
              v.PreorderLine(seedReady)==$"30 × {Name("pea")} · {Euro.Show(seedPrice)} · abholbereit bis Tag {day+1+Valley.HoldDays}","Saat nach einer Nacht an der Ausgabe");  // ↳ Verknüpft die Teilausdrücke mit ==
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        var bill=v.QuoteReady();  // ↳ Initialisiert bill mit v.QuoteReady()
        decimal wholesale=Euro.Round(v.ListPrice("pea",1)*.65m)*30;  // ↳ Initialisiert wholesale mit Euro.Round(v.ListPrice("pea",1)*.65m)*30
        Check(bill is {Block:"",InHall:true}&&bill.Lines.Single()==new ReceiptLine("pea",30,seedPrice)&&bill.Cost==seedPrice&&  // ↳ Prüft „Beleg der Vorbestellung gilt nur an der Ausgabe“
              !v.Checkout(bill).Ok&&!v.PayAtTill(bill).Ok&&v.F.Money==money,"Beleg der Vorbestellung gilt nur an der Ausgabe");  // ↳ Ergänzt die Argumente von Check
        Check(v.PlanSeed("pea",0,32) is {Preordered:30,Ordered:0,Missing:2},"Abholbereite Saat mit freier Saat verwechselt");  // ↳ Prüft den Restbedarf vor der Zahlung.
        var paid=v.PayPreorders(bill);  // ↳ Initialisiert paid mit v.PayPreorders(bill)
        Check(paid.Ok&&paid.Message==$"Bezahlt · −{Euro.Show(seedPrice)} · 30 Stück warten an der Ausgabe."&&v.F.Money==money-seedPrice&&  // ↳ Prüft „bezahlt, ohne das Regal zu berühren“
              v.PendingPurchase is {InHall:true,FromShop:true} order&&order.Day==day+1&&order.Lines.Single()==new ReceiptLine("pea",30,seedPrice)&&  // ↳ Ergänzt die Argumente von Check
              v.S.Retail!.Shelves["pea"] is {Sold:30,Restocked:30,Received:0} line&&line.Income==seedPrice&&line.Cost==wholesale&&  // ↳ Ergänzt die Argumente von Check
              v.S.Retail.Capital==RetailLedger.InitialCash+seedPrice-wholesale&&v.OnShelf("pea")==24&&v.OnTheRoad.Count==0&&  // ↳ Verknüpft die Teilausdrücke mit ==
              v.Preorders.Count==2&&v.PreorderOf("pea")==null&&v.S.Retail.LastSlip!.Lines.Single().Units==30&&  // ↳ Verknüpft die Teilausdrücke mit ==
              !v.PayPreorders(bill).Ok,"bezahlt, ohne das Regal zu berühren");  // ↳ Ergänzt die Argumente von Check
        Check(v.PlanShelf("pea",30) is {Free:24,Delivery.Missing:0,Shortfall:null},"Vorbestellung löst keine Regalbestellung aus");  // ↳ Die gesonderte Ausgabe beeinflusst den Regalbedarf auch nach dem Bezahlen nicht.
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        Check(v.PlanSeed("pea",0,32) is {Preordered:0,Ordered:30,Missing:2},"Bezahlte Vorbestellung doppelt gezählt");  // ↳ Die Ausgabe übernimmt die Ware genau einmal.
        int seeds=v.F.Seeds["pea"];  // ↳ Initialisiert seeds mit v.F.Seeds["pea"]
        Accept(v.CollectGoods());Drain(v);v=Reload(v);  // ↳ Prüft den Erfolg von v.CollectGoods()
        Check(v.PlanSeed("pea",0,32) is {Preordered:0,Ordered:0,Free:30,Missing:2},"Abgeschlossene Vorbestellung blieb offen");  // ↳ Nach der Abholung ist alles am Hof.
        Check(v.F.Day==day+1&&v.PendingPurchase==null&&v.F.Seeds["pea"]==seeds+30&&v.S.Retail!.Shelves["pea"].Received==30&&v.OnShelf("pea")==24,"dreißig Saatportionen abgeholt");  // ↳ Prüft „dreißig Saatportionen abgeholt“
        // Herbs after two days, shrubs after three. Both go on one receipt and into one barrow.
        Accept(v.Finish());v=Reload(v);  // ↳ Prüft den Erfolg von v.Finish()
        Check(v.F.Day==day+2&&v.PreorderOf(herb) is {Ready:true}&&v.PreorderOf(shrub) is {Ready:false}&&v.Deliveries.Select(s=>s.Key).SequenceEqual(["stauden"])&&  // ↳ Prüft „Kräuter nach zwei Tagen“
              v.OnTheRoad.Count==0&&v.QuoteReady().Cost==herbPrice,"Kräuter nach zwei Tagen");  // ↳ Verknüpft die Teilausdrücke mit ==
        Accept(v.Finish());v=Reload(v);  // ↳ Prüft den Erfolg von v.Finish()
        var both=v.QuoteReady();  // ↳ Initialisiert both mit v.QuoteReady()
        Check(v.F.Day==day+3&&both.Block==""&&both.Lines.Select(l=>(l.Key,l.Units)).SequenceEqual([(shrub,8),(herb,6)])&&both.Cost==shrubPrice+herbPrice&&  // ↳ Prüft „zwei Vorbestellungen auf einem Beleg“
              v.QuoteReady([herb]).Cost==herbPrice&&v.Deliveries.Select(s=>s.Key).SequenceEqual(["baumschule"]),"zwei Vorbestellungen auf einem Beleg");  // ↳ Verknüpft die Teilausdrücke mit ==
        Accept(v.PayPreorders(both));v=Reload(v);  // ↳ Prüft den Erfolg von v.PayPreorders(both)
        Check(v.Preorders.Count==0&&v.S.Retail!.Preorders==null&&v.PendingPurchase!.Total()==14&&v.OnShelf(shrub)==2&&v.OnShelf(herb)==2&&  // ↳ Prüft „Sträucher und Kräuter bezahlt“
              v.QuotePreorder("compost",20).Block=="","Sträucher und Kräuter bezahlt");  // ↳ Verknüpft die Teilausdrücke mit ==
        Accept(v.CollectGoods());Drain(v);v=Reload(v);  // ↳ Prüft den Erfolg von v.CollectGoods()
        Check(v.F.Day==day+3&&v.PendingPurchase==null&&v.InStore(shrub)==8&&v.InStore(herb)==6,"acht Sträucher und sechs Kräuter im Hoflager");  // ↳ Prüft „acht Sträucher und sechs Kräuter im Hoflager“
        // Nobody collects the compost: a reminder on the last day, then the packs go back. Nothing was booked.
        Accept(v.PlacePreorder(v.QuotePreorder("compost",20)));  // ↳ Prüft den Erfolg von v.PlacePreorder(v.QuotePreorder…
        decimal capital=v.S.Retail!.Capital,compostPrice=v.PreorderOf("compost")!.Price;  // ↳ Legt capital, compostPrice vom Typ decimal an
        Accept(v.Finish());  // ↳ Prüft den Erfolg von v.Finish()
        Check(v.PreorderOf("compost") is {Ready:true} heap&&heap.Until==day+4+Valley.HoldDays&&v.Deliveries.Select(s=>s.Key).SequenceEqual(["land"]),"Kompost an der Ausgabe");  // ↳ Prüft „Kompost an der Ausgabe“
        while(v.F.Day<day+3+Valley.HoldDays){Accept(v.Finish());v=Reload(v);Check(!v.PreorderNews().Any()&&v.PreorderOf("compost")!=null,"Kompost bleibt zurückgelegt");}  // ↳ Wiederholt den Block, solange v.F.Day<day+3+Valley.HoldDays
        v.Observe();Accept(v.Finish());v.Observe();  // ↳ Ruft v.Observe auf
        string last=$"Letzter Tag · Vorbestellung 20 × {Name("compost")} liegt nur noch heute an der Ausgabe. Bezahle im Fachmarkt unter „Vorbestellungen“.";  // ↳ Prüft den Weg zum Zahlungsreiter am letzten Abholtag.
        Check(v.F.Day==day+4+Valley.HoldDays&&v.PreorderNews().Single()==last&&v.Notices.Count(n=>n.Text==last)==1&&v.QuoteReady().Cost==compostPrice,"Erinnerung am letzten Tag");  // ↳ Prüft „Erinnerung am letzten Tag“
        Invalid(v,x=>x.S.Retail!.Preorders![0]=x.S.Retail.Preorders[0] with{Due=x.F.Day-Valley.HoldDays-1});  // ↳ Ruft Invalid auf
        Invalid(v,x=>x.S.Retail!.Preorders![0]=x.S.Retail.Preorders[0] with{Due=x.F.Day+1});  // ↳ Ruft Invalid auf
        Accept(v.Finish());v=Reload(v);  // ↳ Prüft den Erfolg von v.Finish()
        Check(v.Preorders.Count==0&&v.S.Retail!.Preorders==null&&v.S.Retail.Capital==capital&&v.OnShelf("compost")==16&&!v.S.Retail.Shelves.ContainsKey("compost"),"nicht abgeholt, nichts gebucht");  // ↳ Prüft „nicht abgeholt, nichts gebucht“
        // Cancelling costs nothing.
        Accept(v.PlacePreorder(v.QuotePreorder("pea",30)));  // ↳ Prüft den Erfolg von v.PlacePreorder(v.QuotePreorder…
        var gone=v.CancelPreorder("pea");  // ↳ Initialisiert gone mit v.CancelPreorder("pea")
        Check(gone.Ok&&gone.Message==$"Vorbestellung gestrichen · 30 × {Name("pea")}."&&v.S.Retail!.Preorders==null&&!v.CancelPreorder("pea").Ok,"Vorbestellung streichen");  // ↳ Prüft „Vorbestellung streichen“
        // Jars need room on the jar rack of the kitchen, counted together with every other jar on its way.
        Accept(v.Build("kitchen",new(0,4)));  // ↳ Prüft den Erfolg von v.Build("kitchen",new(0,4))
        Check(v.QuotePreorder(jar,25).Block=="Nur 24 weitere Plätze im Glasregal frei.","Gläser nur mit Platz im Glasregal");  // ↳ Prüft „Gläser nur mit Platz im Glasregal“
        // Snow in the forecast: the supplier names the day after. Snow on the morning itself holds the van back once more.
        var white=ValleyStore.Decode(start);  // ↳ Initialisiert white mit ValleyStore.Decode(start)
        white.F.Forecast="snow";  // ↳ Setzt white.F.Forecast auf "snow"
        Check(white.QuotePreorder("pea",30).Block!=""&&white.PreorderDay("pea")==day+2&&white.PreorderDay(herb)==day+2,"Schnee in der Zusage");  // ↳ Prüft „Schnee in der Zusage“
        white.Observe();Accept(white.Finish());white.Observe();  // ↳ Ruft white.Observe auf
        string held=$"Schnee · Vorbestellung 30 × {Name("pea")} kommt frühestens morgen früh.";  // ↳ Initialisiert held mit $"Schnee · Vorbestellung 30 × {Name("pea"…
        Check(white.F.Weather=="snow"&&white.PreorderOf("pea") is {Ready:false} late&&late.Due==day+2&&!white.Deliveries.Any()&&white.S.Retail!.Docked==null&&  // ↳ Prüft „Schnee hält die Vorbestellung auf“
              white.PreorderNews().Single()==held&&white.Notices.Count(n=>n.Text==held)==1,"Schnee hält die Vorbestellung auf");  // ↳ Verknüpft die Teilausdrücke mit ==
        white=Reload(white);  // ↳ Setzt white auf Reload(white)
        white.F.Forecast="sun";  // ↳ Setzt white.F.Forecast auf "sun"
        Accept(white.Finish());white=Reload(white);  // ↳ Prüft den Erfolg von white.Finish()
        Check(white.PreorderOf("pea") is {Ready:true} thawed&&thawed.Due==day+2&&thawed.Until==day+2+Valley.HoldDays&&white.PreorderOf(herb) is {Ready:true}&&  // ↳ Prüft „zwei Lieferwagen nach dem Schnee“
              white.Deliveries.Select(s=>s.Key).SequenceEqual(["saat","stauden"]),"zwei Lieferwagen nach dem Schnee");  // ↳ Ruft SequenceEqual mit ["saat","stauden"] auf
        // A shortage is part of the promise: the supplier names the first morning after it.
        var scarce=Valley.Create(263);scarce.F.Money=3000;  // ↳ Initialisiert scarce mit Valley.Create(263)
        var gap=scarce.ShortageOfSeason(1)!;  // ↳ Initialisiert gap mit scarce.ShortageOfSeason(1)!
        string part=Valley.RangeGoods.Values.First(p=>Valley.SupplierOf(p.Key)==gap.Supplier&&Valley.PreorderLimit(p)>p.Shelf).Key;  // ↳ Initialisiert part mit Valley.RangeGoods.Values.First(p=>Valley…
        while(scarce.F.Day<gap.From-1)Accept(scarce.Finish());  // ↳ Wiederholt den Block, solange scarce.F.Day<gap.From-1
        int more=Valley.RangeGoods[part].Shelf+1;  // ↳ Initialisiert more mit Valley.RangeGoods[part].Shelf+1
        var slow=scarce.QuotePreorder(part,more);  // ↳ Initialisiert slow mit scarce.QuotePreorder(part,more)
        Check(slow.Block==""&&slow.Day==gap.Until+1&&slow.Day>scarce.F.Day+gap.Supplier.Days,"Engpass in der Zusage");  // ↳ Prüft „Engpass in der Zusage“
        Accept(scarce.PlacePreorder(slow));  // ↳ Prüft den Erfolg von scarce.PlacePreorder(slow)
        while(scarce.F.Day<gap.Until){Accept(scarce.Finish());scarce=Reload(scarce);Check(scarce.PreorderOf(part) is {Ready:false} waiting&&waiting.Due==gap.Until+1,"Vorbestellung wartet den Engpass ab");}  // ↳ Wiederholt den Block, solange scarce.F.Day<gap.Until
        Accept(scarce.Finish());scarce=Reload(scarce);  // ↳ Prüft den Erfolg von scarce.Finish()
        Check(scarce.F.Day==gap.Until+1&&(scarce.F.Weather=="snow"?scarce.PreorderOf(part) is {Ready:false}:scarce.PreorderOf(part) is {Ready:true}&&scarce.Deliveries.Contains(gap.Supplier)),"Lieferung am Morgen nach dem Engpass");  // ↳ Prüft „Lieferung am Morgen nach dem Engpass“
        // Forty days at random: pre-orders are placed, struck off, paid and collected or left until they lapse.
        // Every step is saved and loaded, so each state has passed the checks of the save game.
        var soak=Valley.Create(263);soak.F.Money=50000;soak.S.Barrow=true;  // ↳ Initialisiert soak mit Valley.Create(263)
        var dice=new Random(169);  // ↳ Initialisiert dice mit ein neues Objekt vom Typ Random
        string[] wares=[..Valley.RangeGoods.Values.Where(p=>Valley.PreorderLimit(p)>0&&!Valley.IsTradeVariety(p.Key)).Select(p=>p.Key)];  // ↳ Derselbe Zufallslauf wie vor den Handelssorten. Deren Vorbestellung prüft TradeSeedTests.
        int asked=0,settled=0,lapsed=0,struck=0,pieces=0;  // ↳ Legt asked, settled, lapsed, struck, pieces vom Typ int an
        for(int n=0;n<40;n++){  // ↳ Wiederholt den Schritt, solange n<40
            for(int k=0;k<2;k++){  // ↳ Wiederholt den Schritt, solange k<2
                string key=wares[dice.Next(wares.Length)];  // ↳ Initialisiert key mit wares[dice.Next(wares.Length)]
                var ask=soak.QuotePreorder(key,dice.Next(1,Valley.PreorderLimit(Valley.RangeGoods[key])+1));  // ↳ Initialisiert ask mit soak.QuotePreorder(key,dice.Next(1,Valley…
                if(ask.Block!="")continue;  // ↳ Wechselt zum nächsten Durchlauf, falls ask.Block!=""
                Accept(soak.PlacePreorder(ask));asked++;  // ↳ Prüft den Erfolg von soak.PlacePreorder(ask)
            }  // ↳ Ende von Zählschleife
            if(soak.Preorders.Count>0&&dice.Next(5)==0){Accept(soak.CancelPreorder(soak.Preorders[dice.Next(soak.Preorders.Count)].Key));struck++;}  // ↳ Führt den Zweig aus, wenn soak.Preorders.Count>0&&dice.Next(5)==0
            soak=Reload(soak);  // ↳ Setzt soak auf Reload(soak)
            var due=soak.QuoteReady();  // ↳ Initialisiert due mit soak.QuoteReady()
            if(due.Block==""&&dice.Next(3)>0){  // ↳ Führt den Zweig aus, wenn due.Block==""&&dice.Next(3)>0
                Accept(soak.PayPreorders(due));settled+=due.Lines.Length;pieces+=due.Lines.Sum(l=>l.Units);  // ↳ Prüft den Erfolg von soak.PayPreorders(due)
                soak=Reload(soak);  // ↳ Setzt soak auf Reload(soak)
                Accept(soak.CollectGoods());Drain(soak);  // ↳ Prüft den Erfolg von soak.CollectGoods()
                Check(soak.PendingPurchase==null,"Zufallslauf · Abholung offen");  // ↳ Prüft „Zufallslauf · Abholung offen“
            }  // ↳ Ende von Bedingung due.Block==""&&dice.Next(3)>0
            lapsed+=soak.Preorders.Count(p=>p.Ready&&p.Until==soak.F.Day);  // ↳ Ergänzt lapsed um soak.Preorders.Count(p=>p…
            soak=Reload(soak);  // ↳ Setzt soak auf Reload(soak)
            Accept(soak.Finish());  // ↳ Prüft den Erfolg von soak.Finish()
            soak=Reload(soak);  // ↳ Setzt soak auf Reload(soak)
            Check(soak.Preorders.All(p=>!p.Ready||p.Until>=soak.F.Day),"Zufallslauf · verfallene Vorbestellung bleibt stehen");  // ↳ Prüft „Zufallslauf · verfallene Vorbestellung bleibt stehen“
        }  // ↳ Ende von Zählschleife
        Check(asked>=20&&settled>=8&&lapsed>=1&&struck>=2,$"Zufallslauf zu dünn · {asked} bestellt, {settled} bezahlt, {lapsed} verfallen, {struck} gestrichen");  // ↳ Prüft asked>=20&&settled>=8&&lapsed>…
        Console.WriteLine($"OK VORBESTELLUNG · 30 Saatportionen, 8 Sträucher und 6 Kräuter über den Regalbestand hinaus bestellt, nach {string.Join(", ",new[]{"pea",herb,shrub}.Select(k=>Valley.SupplierOf(k).Days))} Tagen an der Ausgabe und bei Abholung bezahlt · Regal und Händlerkasse unberührt · Erinnerung und Verfall nach {Valley.HoldDays} Tagen · Schnee und Engpass ({gap.Supplier.Name}, Tag {gap.From} bis {gap.Until}) verschieben die Lieferung · 40 Tage Zufallslauf mit {asked} Vorbestellungen, {settled} bezahlt ({pieces} Stück abgeholt), {lapsed} verfallen, {struck} gestrichen · Spielstand in jedem Zwischenstand");  // ↳ Gibt $"OK VORBESTELLUNG · 30… aus
    }  // ↳ Ende von Preorders
    // BP-065.23 · Ganze und teilweise Rückgaben zu Fuß und mit Schubkarre mit den Büchern abgleichen.
    static void Returns(){  // ↳ Definiert die Aktion Returns
        static string Name(string key)=>Valley.RangeGoods[key].Name;  // ↳ Definiert die lokale Funktion Name
        string tool=Valley.RangeGoods.Values.First(p=>p.Kind==SupplyKind.Werkzeuge).Key;  // ↳ Initialisiert tool mit Valley.RangeGoods.Values.First(p=>p.Kind=…
        string bulk=Valley.RangeGoods.Values.First(p=>p.Kind==SupplyKind.Großpackungen).Key,grain=Valley.SeedOf(bulk);  // ↳ Legt bulk, grain vom Typ string an
        string jar=Valley.Library.Recipes["apfelmus"].Pack;  // ↳ Initialisiert jar mit Valley.Library.Recipes["apfelmus"].Pack
        var v=Valley.Create(271);v.F.Money=3000;v.S.Barrow=true;  // ↳ Initialisiert v mit Valley.Create(271)
        decimal paidIn=v.Balance().Unexplained;  // ↳ Initialisiert paidIn mit v.Balance().Unexplained
        int day=v.F.Day;  // ↳ Initialisiert day mit v.F.Day
        Check(v.Returnables().Count==0&&!v.Returning&&v.RefundFor("pea",1)==0&&v.OpenReturn("pea")==0&&!v.ReturnNews().Any()&&  // ↳ Prüft „ohne Beleg keine Rückgabe“
              v.QuoteReturn([new("pea",1)]).Block==$"{Name("pea")} · kein Beleg aus den letzten 3 Tagen."&&  // ↳ Verknüpft die Teilausdrücke mit ==
              v.QuoteReturn([]).Block=="Wähle Ware und Menge für die Rückgabe."&&v.QuoteReturn([new("pea",0)]).Block=="Wähle Ware und Menge für die Rückgabe."&&  // ↳ Verknüpft die Teilausdrücke mit ==
              v.QuoteReturn([new(tool,1)]).Block==$"{Name(tool)} · vom Umtausch ausgeschlossen."&&  // ↳ Verknüpft die Teilausdrücke mit ==
              !v.StartReturn(v.QuoteReturn([new("pea",1)])).Ok&&!v.StartReturn(null!).Ok&&v.S.Retail==null,"ohne Beleg keine Rückgabe");  // ↳ Ergänzt die Argumente von Check
        int seeds=v.F.Seeds["pea"],compost=v.F.Items["compost"];  // ↳ Legt seeds, compost vom Typ int an
        decimal money=v.F.Money,peaPrice=v.ShelfPrice("pea",10),compostPrice=v.ShelfPrice("compost",4),toolPrice=v.ShelfPrice(tool,1);  // ↳ Legt money, peaPrice, compostPrice, toolPrice vom Typ decimal an
        var basket=v.QuoteBasket([new("pea",10),new("compost",4),new(tool,1)]);  // ↳ Initialisiert basket mit v.QuoteBasket([new("pea",10),new("compost"…
        Accept(v.Checkout(basket));  // ↳ Prüft den Erfolg von v.Checkout(basket)
        Check(basket.Cost==peaPrice+compostPrice+toolPrice&&peaPrice==v.ListPrice("pea",10)&&peaPrice<10*v.ListPrice("pea",1)&&  // ↳ Prüft „Beleg merkt, was zurückgehen kann“
              v.S.Retail!.Recent!.SequenceEqual([new Bought(day,"pea",10,peaPrice),new Bought(day,"compost",4,compostPrice)])&&  // ↳ Ruft SequenceEqual auf
              v.QuoteReturn([new("pea",1)]).Block=="Erst die offene Lieferung abschließen.","Beleg merkt, was zurückgehen kann");  // ↳ Verknüpft die Teilausdrücke mit ==
        Accept(v.CollectGoods());Drain(v);v=Reload(v);  // ↳ Prüft den Erfolg von v.CollectGoods()
        EnterpriseTests.Audit(v,paidIn);  // ↳ Ruft EnterpriseTests.Audit auf
        var rows=v.Returnables().ToDictionary(r=>r.Key);  // ↳ Initialisiert rows mit v.Returnables().ToDictionary(r=>r.Key)
        decimal peaBack=peaPrice-v.ListPrice("pea",7);  // ↳ Initialisiert peaBack mit peaPrice-v.ListPrice("pea",7)
        Check(v.F.Day==day&&v.PendingPurchase==null&&v.F.Seeds["pea"]==seeds+10&&v.F.Items["compost"]==compost+4&&rows.Count==2&&  // ↳ Prüft „Rückgabeliste und Erstattung nach Mengenrabatt“
              rows["pea"]==new ReturnRow("pea",10,10,day+3,peaPrice)&&rows["compost"]==new ReturnRow("compost",4,4,day+3,compostPrice)&&  // ↳ Verknüpft die Teilausdrücke mit ==
              v.RefundFor("pea",3)==peaBack&&peaBack>0&&peaBack<3*v.ListPrice("pea",1)&&v.RefundFor("pea",10)==peaPrice&&v.RefundFor("pea",11)==0&&  // ↳ Verknüpft die Teilausdrücke mit ==
              v.QuoteReturn([new("pea",11)]).Block==$"{Name("pea")} · nur 10 Stück stehen auf Belegen der letzten 3 Tage.","Rückgabeliste und Erstattung nach Mengenrabatt");  // ↳ Verknüpft die Teilausdrücke mit ==
        var slip=v.QuoteReturn([new("pea",3),new("compost",4)]);  // ↳ Initialisiert slip mit v.QuoteReturn([new("pea",3),new("compost"…
        Check(slip is {Block:"",Leg:CargoLeg.Back,Yard:0,InHall:false}&&slip.Cost==peaBack+compostPrice&&  // ↳ Prüft „Rückgabeschein“
              slip.Lines.SequenceEqual([new ReceiptLine("pea",3,0),new ReceiptLine("compost",4,0)])&&v.EstimateHaul(slip,false) is {Block:"",Loads.Length:1}&&  // ↳ Ruft slip.Lines.SequenceEqual auf
              v.JourneyName(CargoLeg.Back,0)=="Hauslager → Fachmarkt","Rückgabeschein");  // ↳ Verknüpft die Teilausdrücke mit ==
        var untouched=ValleyStore.Encode(v);  // ↳ Initialisiert untouched mit ValleyStore.Encode(v)
        Check(!v.StartReturn(slip with{Cost=slip.Cost+.01m}).Ok&&!v.MoveParts(slip).Ok&&!v.Checkout(slip).Ok&&!v.PayPreorders(slip).Ok&&  // ↳ Prüft „veränderter Schein bucht nichts“
              !v.StartReturn(slip with{Leg=CargoLeg.Shopping}).Ok&&ValleyStore.Encode(v).SequenceEqual(untouched),"veränderter Schein bucht nichts");  // ↳ Ergänzt die Argumente von Check
        Invalid(v,x=>x.S.Retail!.Recent=[]);  // ↳ Ruft Invalid auf
        Invalid(v,x=>x.S.Retail!.Recent!.Add(new(x.F.Day,tool,1,toolPrice)));  // ↳ Ruft Invalid auf
        Invalid(v,x=>x.S.Retail!.Recent![0]=x.S.Retail.Recent[0] with{Units=11});  // ↳ Ruft Invalid auf
        Invalid(v,x=>x.S.Retail!.Recent![0]=x.S.Retail.Recent[0] with{Price=0});  // ↳ Ruft Invalid auf
        Invalid(v,x=>x.S.Retail!.Recent![0]=x.S.Retail.Recent[0] with{Price=10*x.ListPrice("pea",1)+.01m});  // ↳ Ruft Invalid auf
        Invalid(v,x=>x.S.Retail!.Recent![0]=x.S.Retail.Recent[0] with{Day=x.F.Day+1});  // ↳ Ruft Invalid auf
        Invalid(v,x=>x.S.Retail!.Recent![0]=x.S.Retail.Recent[0] with{Key="keine Ware"});  // ↳ Ruft Invalid auf
        Invalid(v,x=>x.S.Retail!.Carried=[new("pea",1,1)]);  // ↳ Ruft Invalid auf
        var started=v.StartReturn(slip);  // ↳ Initialisiert started mit v.StartReturn(slip)
        Check(started.Ok&&started.Message==$"Rückgabe begonnen · 7 Stück gehen zum Fachmarkt, {Euro.Show(slip.Cost)} kommen bei der Abgabe zurück."&&  // ↳ Prüft „geplant ist noch nichts gebucht“
              v.Returning&&v.PendingPurchase is {Leg:CargoLeg.Back,FromShop:false,Carrier:0,OnBoard:0} back&&back.Total()==7&&back.Day==day&&  // ↳ Ergänzt die Argumente von Check
              v.F.Money==money-basket.Cost&&v.F.Seeds["pea"]==seeds+10&&v.S.Retail!.Carried==null&&v.RefundOnBoard==0&&  // ↳ Verknüpft die Teilausdrücke mit ==
              v.QuoteBasket([new("pea",1)]).Block=="Erst die Rückgabe abschließen oder beenden."&&  // ↳ Verknüpft die Teilausdrücke mit ==
              v.QuoteReturn([new("pea",1)]).Block=="Die laufende Rückgabe zuerst abschließen oder beenden."&&!v.StartReturn(slip).Ok,"geplant ist noch nichts gebucht");  // ↳ Verknüpft die Teilausdrücke mit ==
        Check(v.Counsel().Any(r=>r is {Topic:"pickup",Title:"Rückgabe unterwegs"}&&r.Cause.StartsWith("Für 7 Stück steht die Abgabe am Markt aus.",StringComparison.Ordinal))&&  // ↳ Prüft „Rat und Wegweiser nennen die Rückgabe“
              v.Possibilities().First(p=>p.Key=="supplies") is {Detail:"7 Stück gehen zurück an den Fachmarkt. Das Geld kommt bei der Abgabe.",Link:"Rückgabe ansehen"}&&  // ↳ Ruft v.Possibilities().First mit p=>p.Key=="supplies" auf
              v.Possibilities().First(p=>p.Key=="shopping_route") is {Block:"Schließe zuerst die Rückgabe ab oder beende sie.",Link:"Zur Rückgabe"}&&  // ↳ Ruft v.Possibilities().First auf
              v.Possibilities().First(p=>p.Key=="receipt").Block=="Erst die Rückgabe abschließen oder beenden."&&  // ↳ Verknüpft die Teilausdrücke mit ==
              v.BuyPacks(jar,1).Message=="Erst die Rückgabe abschließen oder beenden.","Rat und Wegweiser nennen die Rückgabe");  // ↳ Verknüpft die Teilausdrücke mit ==
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        Invalid(v,x=>x.S.Retail!.Order!.Lines[0]=new(tool,1,0));  // ↳ Ruft Invalid auf
        Invalid(v,x=>x.S.Retail!.Order!.Yard=1);  // ↳ Ruft Invalid auf
        Invalid(v,x=>x.S.Retail!.Order!.InHall=true);  // ↳ Ruft Invalid auf
        Invalid(v,x=>x.S.Retail!.Order!.Lines[0]=x.S.Retail.Order.Lines[0] with{Price=1});  // ↳ Ruft Invalid auf
        Wait(v,()=>v.PendingPurchase is {OnBoard:>0});v=Reload(v);  // ↳ Ruft Wait auf
        EnterpriseTests.Audit(v,paidIn);  // ↳ Ruft EnterpriseTests.Audit auf
        Check(v.Player.At==v.Home.Door&&v.F.Seeds["pea"]==seeds+7&&v.F.Items["compost"]==compost&&v.S.Retail!.Carried is {Count:2} cargo&&  // ↳ Prüft „verladen · aus Lager und Büchern, Geld erst am Markt“
              cargo[0]==new ReceiptLine("pea",3,peaBack)&&cargo[1]==new ReceiptLine("compost",4,compostPrice)&&v.RefundOnBoard==slip.Cost&&  // ↳ Verknüpft die Teilausdrücke mit ==
              v.F.Money==money-basket.Cost&&v.S.Retail.Shelves["pea"] is {Sold:10,Received:10}&&v.OnShelf("pea")==14&&  // ↳ Verknüpft die Teilausdrücke mit ==
              v.S.Retail.Recent!.Single()==new Bought(day,"pea",7,v.ListPrice("pea",7))&&v.S.Retail.LastSlip is {Returned:false},"verladen · aus Lager und Büchern, Geld erst am Markt");  // ↳ Verknüpft die Teilausdrücke mit ==
        Invalid(v,x=>x.S.Retail!.Carried=null);  // ↳ Ruft Invalid auf
        Invalid(v,x=>x.S.Retail!.Carried![0]=x.S.Retail.Carried[0] with{Units=2});  // ↳ Ruft Invalid auf
        Invalid(v,x=>x.S.Retail!.Carried![0]=x.S.Retail.Carried[0] with{Price=-1});  // ↳ Ruft Invalid auf
        Invalid(v,x=>x.S.Retail!.Carried![1]=x.S.Retail.Carried[1] with{Price=compostPrice-.01m});  // ↳ Ruft Invalid auf
        Invalid(v,x=>x.S.Retail!.Carried!.Reverse());  // ↳ Ruft Invalid auf
        Check(!v.EndTransfer().Ok,"geladene Ware kommt immer an");  // ↳ Prüft „geladene Ware kommt immer an“
        Drain(v);string said=v.Message;v=Reload(v);  // ↳ Ruft Drain mit v auf
        EnterpriseTests.Audit(v,paidIn);  // ↳ Ruft EnterpriseTests.Audit auf
        var kept=v.S.Retail!.Shelves["pea"];  // ↳ Initialisiert kept mit v.S.Retail!.Shelves["pea"]
        Check(v.Player.At==v.Market.Door&&v.PendingPurchase==null&&!v.Returning&&v.F.Money==money-basket.Cost+slip.Cost&&  // ↳ Prüft „abgegeben und erstattet“
              v.F.Log.Income[Valley.ReturnAccount]==slip.Cost&&kept is {Sold:7,Received:7}&&kept.Income==v.ListPrice("pea",7)&&  // ↳ Verknüpft die Teilausdrücke mit ==
              v.S.Retail.Shelves.GetValueOrDefault("compost") is null or {Sold:0,Received:0,Income:0}&&v.OnShelf("pea")==17-kept.Village&&  // ↳ Ruft GetValueOrDefault mit "compost" auf
              v.S.Retail.LastSlip is {Returned:true,Lines.Length:3}&&v.S.Retail.Carried==null&&v.F.Seeds["pea"]==seeds+7&&v.F.Items["compost"]==compost&&  // ↳ Ergänzt die Argumente von Check
              said==$"Rückgabe abgeschlossen · 7 Stück abgegeben · +{Euro.Show(slip.Cost)}."&&  // ↳ Verknüpft die Teilausdrücke mit ==
              v.Books.Days[^1] is {} bookDay&&bookDay.Day==day&&bookDay.Returned==slip.Cost&&v.Earnings(1).Other==0,"abgegeben und erstattet");  // ↳ Ergänzt die Argumente von Check
        Invalid(v,x=>x.F.Log.Income[Valley.ReturnAccount]+=.01m);  // ↳ Ruft Invalid auf
        Invalid(v,x=>x.S.Retail!.Shelves["pea"].Sold=6);  // ↳ Ruft Invalid auf
        // Sieben verbliebene Packungen behalten ihre Frist. Die Werkzeuge bleiben auf dem Hof.
        Check(v.Returnables().Single()==new ReturnRow("pea",7,7,day+3,v.ListPrice("pea",7))&&v.QuoteReturn([new(tool,1)]).Block==$"{Name(tool)} · vom Umtausch ausgeschlossen.","Rest bleibt rückgabefähig");  // ↳ Prüft „Rest bleibt rückgabefähig“
        // Eigene Saat und für die Aussaat reservierte Portionen bleiben. Nur freie Handelssaat geht zurück.
        int free=v.FreeOf("pea",0);  // ↳ Initialisiert free mit v.FreeOf("pea",0)
        v.F.Seeds["pea"]-=free-2;  // ↳ Zieht free-2 von v.F.Seeds["pea"] ab
        Check(v.Returnables().Single() is {Units:2,Open:7}&&  // ↳ Prüft „nur freie Saat“
              v.QuoteReturn([new("pea",3)]).Block==$"{Name("pea")} · nur 2 gekaufte Portionen sind frei. Eigene Saat und vorgemerkte Aussaat bleiben am Hof.","nur freie Saat");  // ↳ Verknüpft die Teilausdrücke mit ==
        v.F.Seeds["pea"]+=free-2;  // ↳ Ergänzt v.F.Seeds["pea"] um free-2
        // Am dritten und letzten Tag erinnert die Post. Am Morgen danach verfällt der Beleg.
        Accept(v.Finish());Accept(v.Finish());v.Observe();Accept(v.Finish());v.Observe();v=Reload(v);  // ↳ Prüft den Erfolg von v.Finish()
        string last=$"Letzter Tag für die Rückgabe · 7 × {Name("pea")}. Unbenutzte Ware nimmt der Fachmarkt nur noch heute zum bezahlten Preis zurück.";  // ↳ Initialisiert last mit $"Letzter Tag für die Rückgabe · 7 × {Name…
        Check(v.F.Day==day+3&&v.ReturnNews().Single()==last&&v.Notices.Count(n=>n.Text==last&&n.Day==day+3&&n.Path=="receipt"&&n.Kind==BulletinKind.Market)==1&&  // ↳ Prüft „letzter Tag mit Hinweis im Postfach“
              v.Returnables().Single().Until==day+3&&v.QuoteReturn([new("pea",7)]).Block=="","letzter Tag mit Hinweis im Postfach");  // ↳ Verknüpft die Teilausdrücke mit ==
        // Bei einer über Nacht wartenden Rückgabe ist die Frist beim Laden bereits vorbei.
        Accept(v.StartReturn(v.QuoteReturn([new("pea",7)])));  // ↳ Prüft den Erfolg von v.StartReturn(v.QuoteReturn([new…
        var waiting=v.PendingPurchase!;  // ↳ Initialisiert waiting mit v.PendingPurchase!
        Accept(v.PausePickup(waiting,0,0,0));  // ↳ Prüft den Erfolg von v.PausePickup(waiting,0,0,0)
        Check(v.Returning&&v.PendingPurchase is {Carrier:-1}&&!v.Busy,"Rückgabe pausiert");  // ↳ Prüft „Rückgabe pausiert“
        Accept(v.Finish());v=Reload(v);  // ↳ Prüft den Erfolg von v.Finish()
        Check(v.F.Day==day+4&&v.Returning&&v.S.Retail!.Recent==null&&v.Returnables().Count==0&&!v.ReturnNews().Any(),"Beleg abgelegt");  // ↳ Prüft „Beleg abgelegt“
        decimal cash=v.F.Money;  // ↳ Initialisiert cash mit v.F.Money
        Accept(v.CollectGoods());Drain(v);said=v.Message;v=Reload(v);  // ↳ Prüft den Erfolg von v.CollectGoods()
        EnterpriseTests.Audit(v,paidIn);  // ↳ Ruft EnterpriseTests.Audit auf
        Check(v.PendingPurchase==null&&!v.Busy&&v.F.Money==cash&&v.F.Seeds["pea"]==seeds+7&&v.S.Retail!.Shelves["pea"].Sold==7&&  // ↳ Prüft „Frist abgelaufen“
              said==$"Rückgabe beendet · {Name("pea")} · die Frist von 3 Tagen ist abgelaufen."&&  // ↳ Verknüpft die Teilausdrücke mit ==
              v.QuoteReturn([new("pea",1)]).Block==$"{Name("pea")} · kein Beleg aus den letzten 3 Tagen.","Frist abgelaufen");  // ↳ Verknüpft die Teilausdrücke mit ==

        // Mehrere Handwege nach dem ersten Schritt beenden und neu beginnen. Eine Großpackung zählt sechs Portionen.
        v=Valley.Create(271);v.F.Money=600;  // ↳ Setzt v auf Valley.Create(271)
        paidIn=v.Balance().Unexplained;day=v.F.Day;money=v.F.Money;  // ↳ Setzt paidIn auf v.Balance().Unexplained
        seeds=v.F.Seeds["pea"];int grains=v.F.Seeds[grain];  // ↳ Setzt seeds auf v.F.Seeds["pea"]
        decimal fourteen=v.ShelfPrice("pea",14),bulkPrice=v.ShelfPrice(bulk,1);  // ↳ Legt fourteen, bulkPrice vom Typ decimal an
        Accept(v.Checkout(v.QuoteBasket([new("pea",14),new(bulk,1)])));  // ↳ Prüft den Erfolg von v.Checkout(v.QuoteBasket([new…
        Accept(v.CollectGoods());Drain(v);v=Reload(v);  // ↳ Prüft den Erfolg von v.CollectGoods()
        Check(v.F.Seeds["pea"]==seeds+14+(grain=="pea"?6:0)&&v.F.Seeds[grain]==grains+6+(grain=="pea"?14:0)&&  // ↳ Prüft „Großpackung im Saatlager“
              v.Returnables().Single(r=>r.Key==bulk) is {Units:1,Open:1} pack&&pack.Refund==bulkPrice,"Großpackung im Saatlager");  // ↳ Ruft v.Returnables().Single mit r=>r.Key==bulk auf
        var whole=v.QuoteReturn([new("pea",14),new(bulk,1)]);  // ↳ Initialisiert whole mit v.QuoteReturn([new("pea",14),new(bulk,1)])
        Check(whole.Block==""&&whole.Cost==fourteen+bulkPrice&&v.EstimateHaul(whole,false).Loads.Length==3,"drei Wege von Hand");  // ↳ Prüft „drei Wege von Hand“
        Accept(v.StartReturn(whole));  // ↳ Prüft den Erfolg von v.StartReturn(whole)
        Wait(v,()=>v.PendingPurchase is {Delivered:6,Carrier:0,OnBoard:0});said=v.Message;v=Reload(v);  // ↳ Ruft Wait auf
        EnterpriseTests.Audit(v,paidIn);  // ↳ Ruft EnterpriseTests.Audit auf
        decimal first=fourteen-v.ListPrice("pea",8);  // ↳ Initialisiert first mit fourteen-v.ListPrice("pea",8)
        Check(v.F.Money==money-fourteen-bulkPrice+first&&v.S.Retail!.Recent![0]==new Bought(day,"pea",8,v.ListPrice("pea",8))&&  // ↳ Prüft „erste Ladung erstattet“
              v.S.Retail.Shelves["pea"] is {Sold:8,Received:8}&&said==$"6 Stück zurückgegeben · +{Euro.Show(first)} · 9 warten im Hauslager.","erste Ladung erstattet");  // ↳ Ergänzt die Argumente von Check
        var open=v.PendingPurchase!;  // ↳ Initialisiert open mit v.PendingPurchase!
        Accept(v.PausePickup(open,6,0,0));  // ↳ Prüft den Erfolg von v.PausePickup(open,6,0,0)
        var ended=v.EndTransfer();  // ↳ Initialisiert ended mit v.EndTransfer()
        Check(ended.Ok&&ended.Message=="Rückgabe beendet. Was noch im Hauslager liegt, bleibt dort."&&v.PendingPurchase==null&&  // ↳ Prüft „Rest bleibt am Hof und rückgabefähig“
              v.F.Seeds["pea"]==seeds+8+(grain=="pea"?6:0)&&v.Returnables().Count==2,"Rest bleibt am Hof und rückgabefähig");  // ↳ Verknüpft die Teilausdrücke mit ==
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        Accept(v.StartReturn(v.QuoteReturn([new(bulk,1),new("pea",8)])));Drain(v);v=Reload(v);  // ↳ Prüft den Erfolg von v.StartReturn(v.QuoteReturn([new…
        EnterpriseTests.Audit(v,paidIn);  // ↳ Ruft EnterpriseTests.Audit auf
        Check(v.PendingPurchase==null&&v.F.Money==money&&v.F.Seeds["pea"]==seeds&&v.F.Seeds[grain]==grains&&v.S.Retail!.Recent==null&&  // ↳ Prüft „alles zurück, Kasse wie vor dem Einkauf“
              v.S.Retail.Shelves.Values.All(x=>x.Sold==0)&&v.HasBought&&v.F.Log.Income[Valley.ReturnAccount]==fourteen+bulkPrice&&  // ↳ Ruft All mit x=>x.Sold==0 auf
              v.S.Retail.Capital==RetailLedger.InitialCash+v.S.Retail.Shelves.Values.Sum(x=>x.VillageIncome-x.Cost),"alles zurück, Kasse wie vor dem Einkauf");  // ↳ Verknüpft die Teilausdrücke mit ==

        // Fehlt Ware beim Laden, endet der Weg vor der Buchung.
        Accept(v.Checkout(v.QuoteBasket([new("compost",3)])));Accept(v.CollectGoods());Drain(v);  // ↳ Prüft den Erfolg von v.Checkout(v.QuoteBasket([new…
        Accept(v.StartReturn(v.QuoteReturn([new("compost",3)])));  // ↳ Prüft den Erfolg von v.StartReturn(v.QuoteReturn([new…
        // Von zwei tragbaren Säcken Kompost fehlt einer, als die erste Ladung ansteht.
        cash=v.F.Money;v.F.Items["compost"]=1;  // ↳ Setzt cash auf v.F.Money
        Drain(v);said=v.Message;v=Reload(v);  // ↳ Ruft Drain mit v auf
        Check(v.PendingPurchase==null&&!v.Busy&&v.F.Money==cash&&v.S.Retail!.Carried==null&&v.OpenReturn("compost")==3&&  // ↳ Prüft „fehlende Ware beendet die Rückgabe“
              said==$"Rückgabe beendet · {Name("compost")} · nur {v.F.Items["compost"]} Stück liegen unverbraucht und frei im Hauslager."&&  // ↳ Verknüpft die Teilausdrücke mit ==
              v.Returnables().Single() is {Units:var spare,Open:3}&&spare==v.F.Items["compost"],"fehlende Ware beendet die Rückgabe");  // ↳ Ruft v.Returnables().Single auf
        // Ein für ein vorgemerktes Beet benötigter Sack bleibt auf dem Hof.
        int bags=v.F.Items["compost"];  // ↳ Initialisiert bags mit v.F.Items["compost"]
        v.Player.Jobs.Add(new("feed",v.Home.Door,v.Home.Id));  // ↳ Ergänzt new("feed",v.Home.Door,v.Home.Id… in v.Player.Jobs
        Check(bags>0&&v.Returnables().Single() is {Units:var held,Open:3}&&held==bags-1&&  // ↳ Prüft „vorgemerkter Kompost bleibt“
              v.QuoteReturn([new("compost",bags)]).Block==$"{Name("compost")} · nur {bags-1} Stück liegen unverbraucht und frei im Hauslager.","vorgemerkter Kompost bleibt");  // ↳ Verknüpft die Teilausdrücke mit ==
        v.Player.Jobs.Clear();  // ↳ Leert v.Player.Jobs

        // Gläser im Küchenregal und die dafür gezahlte Summe mit der Rückgabe abgleichen.
        v=Valley.Create(263);v.F.Money=900;v.S.Barrow=true;  // ↳ Setzt v auf Valley.Create(263)
        Accept(v.Build("kitchen",new(0,4)));  // ↳ Prüft den Erfolg von v.Build("kitchen",new(0,4))
        paidIn=v.Balance().Unexplained;money=v.F.Money;  // ↳ Setzt paidIn auf v.Balance().Unexplained
        decimal six=v.ShelfPrice(jar,6);  // ↳ Initialisiert six mit v.ShelfPrice(jar,6)
        Check(v.QuoteReturn([new(jar,1)]).Block==$"{Name(jar)} · kein Beleg aus den letzten 3 Tagen.","Gläser ohne Beleg");  // ↳ Prüft „Gläser ohne Beleg“
        Accept(v.Checkout(v.QuoteBasket([new(jar,6)])));Accept(v.CollectGoods());Drain(v);v=Reload(v);  // ↳ Prüft den Erfolg von v.Checkout(v.QuoteBasket([new…
        Check(v.Packs.Bought[jar]==6&&v.Packs.Paid==six&&six<6*v.ListPrice(jar,1),"sechs Gläser mit Mengenrabatt");  // ↳ Prüft „sechs Gläser mit Mengenrabatt“
        var partial=Reload(v);Accept(partial.Finish());partial=Reload(partial);  // ↳ Lässt sechs Gläser zur Nachlieferung aufbrechen.
        Check(partial.PlanShelf(jar,24) is {Free:18,Delivery.OnOrder:6},"Sechs Gläser unterwegs");  // ↳ Prüft den Zustand vor der Rückgabe.
        Accept(partial.StartReturn(partial.QuoteReturn([new(jar,2)])));Drain(partial);partial=Reload(partial);  // ↳ Bringt zwei Gläser tatsächlich zum Markt zurück.
        Check(partial.PlanShelf(jar,24) is {Free:20,Delivery:{OnOrder:4,Units:4,Tonight:0,Later:0},Shortfall:0},"Rückgabe kürzt Anfahrt auf vier Gläser");  // ↳ Der Händler füllt nur noch die verbleibende Lücke.
        Accept(v.StartReturn(v.QuoteReturn([new(jar,2)])));Drain(v);v=Reload(v);  // ↳ Prüft den Erfolg von v.StartReturn(v.QuoteReturn([new…
        EnterpriseTests.Audit(v,paidIn);  // ↳ Ruft EnterpriseTests.Audit auf
        Check(v.Packs.Bought[jar]==4&&v.Packs.Paid==v.ListPrice(jar,4)&&v.F.Money==money-v.ListPrice(jar,4)&&v.Packs.Stored==4,"zwei Gläser zurück, Rabatt entfällt");  // ↳ Prüft „zwei Gläser zurück, Rabatt entfällt“
        Accept(v.StartReturn(v.QuoteReturn([new(jar,4)])));Drain(v);v=Reload(v);  // ↳ Prüft den Erfolg von v.StartReturn(v.QuoteReturn([new…
        EnterpriseTests.Audit(v,paidIn);  // ↳ Ruft EnterpriseTests.Audit auf
        Check(!v.Packs.Bought.ContainsKey(jar)&&v.Packs.Paid==0&&v.F.Money==money&&v.Packs.Stored==0,"alle Gläser zurück");  // ↳ Prüft „alle Gläser zurück“

        // Bei Vorbestellungen kann die nächste Lieferung nach einer Rückgabe kleiner ausfallen.
        v=Valley.Create(263);v.F.Money=900;v.S.Barrow=true;  // ↳ Setzt v auf Valley.Create(263)
        paidIn=v.Balance().Unexplained;money=v.F.Money;seeds=v.F.Seeds["pea"];  // ↳ Setzt paidIn auf v.Balance().Unexplained
        Accept(v.PlacePreorder(v.QuotePreorder("pea",30)));Accept(v.Finish());  // ↳ Prüft den Erfolg von v.PlacePreorder(v.QuotePreorder…
        Accept(v.PayPreorders(v.QuoteReady()));Accept(v.CollectGoods());Drain(v);v=Reload(v);  // ↳ Prüft den Erfolg von v.PayPreorders(v.QuoteReady())
        Check(v.F.Seeds["pea"]==seeds+30&&v.Returnables().Single() is {Key:"pea",Units:30,Open:30},"Vorbestellung im Saatlager");  // ↳ Prüft „Vorbestellung im Saatlager“
        Accept(v.StartReturn(v.QuoteReturn([new("pea",30)])));Drain(v);v=Reload(v);  // ↳ Prüft den Erfolg von v.StartReturn(v.QuoteReturn([new…
        EnterpriseTests.Audit(v,paidIn);  // ↳ Ruft EnterpriseTests.Audit auf
        Check(v.F.Money==money&&v.F.Seeds["pea"]==seeds&&v.S.Retail!.Shelves.GetValueOrDefault("pea") is null or {Sold:0,Received:0,Income:0} &&  // ↳ Prüft „Vorbestellung zurück“
              v.S.Retail.Shelves.Values.All(x=>x.Restocked<=x.Sold+x.Village)&&v.OnShelf("pea")==24-(v.S.Retail.Shelves.GetValueOrDefault("pea")?.Village??0)+(v.S.Retail.Shelves.GetValueOrDefault("pea")?.Restocked??0),"Vorbestellung zurück");  // ↳ Ruft All auf

        // Am Angebotstag gilt für die Erstattung der tatsächlich gezahlte Preis.
        v=Valley.Create(263);v.F.Money=900;v.S.Barrow=true;  // ↳ Setzt v auf Valley.Create(263)
        paidIn=v.Balance().Unexplained;  // ↳ Setzt paidIn auf v.Balance().Unexplained
        for(int night=0;night<80&&v.Off("pea")==0;night++)Accept(v.Finish());  // ↳ Wiederholt den Schritt, solange night<80&&v.Off("pea")==0
        int off=v.Off("pea");  // ↳ Initialisiert off mit v.Off("pea")
        Check(off>0,"kein Angebotstag des Saatguthauses gefunden");  // ↳ Prüft „kein Angebotstag des Saatguthauses gefunden“
        money=v.F.Money;  // ↳ Setzt money auf v.F.Money
        decimal reduced=v.ShelfPrice("pea",10);  // ↳ Initialisiert reduced mit v.ShelfPrice("pea",10)
        Accept(v.Checkout(v.QuoteBasket([new("pea",10)])));Accept(v.CollectGoods());Drain(v);v=Reload(v);  // ↳ Prüft den Erfolg von v.Checkout(v.QuoteBasket([new…
        decimal rest=Euro.Round(v.ListPrice("pea",6)*(100-off)/100);  // ↳ Initialisiert rest mit den gerundeten Wert aus (v.ListPrice("pea",6)*(100-off)/100)
        Check(reduced==Euro.Round(v.ListPrice("pea",10)*(100-off)/100)&&v.RefundFor("pea",4)==reduced-rest,"Erstattung zum Angebotspreis");  // ↳ Prüft „Erstattung zum Angebotspreis“
        Accept(v.StartReturn(v.QuoteReturn([new("pea",4)])));Drain(v);v=Reload(v);  // ↳ Prüft den Erfolg von v.StartReturn(v.QuoteReturn([new…
        EnterpriseTests.Audit(v,paidIn);  // ↳ Ruft EnterpriseTests.Audit auf
        Check(v.F.Money==money-rest&&v.S.Retail!.Recent!.Single().Price==rest&&v.S.Retail.Shelves["pea"].Income==rest,"Angebotsstufe bleibt am Rest");  // ↳ Prüft „Angebotsstufe bleibt am Rest“

        // Vierzig Tage kaufen und zurückgeben. Nach jedem Schritt speichern und laden.
        v=Valley.Create(298);v.F.Money=2500;v.S.Barrow=true;  // ↳ Setzt v auf Valley.Create(298)
        paidIn=v.Balance().Unexplained;  // ↳ Setzt paidIn auf v.Balance().Unexplained
        var random=new Random(23);  // ↳ Initialisiert random mit ein neues Objekt vom Typ Random
        string[] goods=["pea","compost","wheat",bulk,"radish"];  // ↳ Initialisiert goods mit ["pea","compost","wheat",bulk,"radish"]
        int trips=0,packs=0;  // ↳ Legt trips, packs vom Typ int an
        for(int round=0;round<40;round++){  // ↳ Wiederholt den Schritt, solange round<40
            if(v.PendingPurchase==null&&random.Next(3)>0){  // ↳ Führt den Zweig aus, wenn v.PendingPurchase==null&&random.Next(3…
                var wish=goods.OrderBy(_=>random.Next()).Take(1+random.Next(3)).Select(k=>new BasketLine(k,1+random.Next(Math.Min(8,Math.Max(1,v.OnShelf(k)))))).ToList();  // ↳ Initialisiert wish mit eine Liste aus goods.OrderBy(_=>random.Next()).Take(1…
                var offer=v.QuoteBasket(wish);  // ↳ Initialisiert offer mit v.QuoteBasket(wish)
                if(offer.Block==""){Accept(v.Checkout(offer));Accept(v.CollectGoods());Drain(v);v=Reload(v);EnterpriseTests.Audit(v,paidIn);}  // ↳ Führt den Zweig aus, wenn offer.Block==""
            }  // ↳ Ende von Bedingung v.PendingPurchase==null&&random…
            var choice=v.Returnables().Where(r=>r.Units>0&&random.Next(2)==0).Select(r=>new BasketLine(r.Key,1+random.Next(r.Units))).ToList();  // ↳ Initialisiert choice mit eine Liste aus v.Returnables().Where(r=>r.Units>0&&random…
            if(choice.Count>0&&v.PendingPurchase==null&&v.QuoteReturn(choice) is {Block:""} note){  // ↳ Führt den Zweig aus, wenn choice.Count>0&&v.PendingPurchase=…
                decimal before=v.F.Money;  // ↳ Initialisiert before mit v.F.Money
                Accept(v.StartReturn(note));  // ↳ Prüft den Erfolg von v.StartReturn(note)
                if(random.Next(4)==0){Wait(v,()=>v.PendingPurchase is {OnBoard:>0});v=Reload(v);EnterpriseTests.Audit(v,paidIn);}  // ↳ Führt den Zweig aus, wenn random.Next(4)==0
                Drain(v);v=Reload(v);  // ↳ Ruft Drain mit v auf
                EnterpriseTests.Audit(v,paidIn);  // ↳ Ruft EnterpriseTests.Audit auf
                Check(v.PendingPurchase==null&&v.F.Money==before+note.Cost,"Erstattung im Zufallslauf "+round);  // ↳ Prüft v.PendingPurchase==null&&v.F…
                trips++;packs+=note.Lines.Sum(l=>l.Units);  // ↳ Erhöht trips um eins
            }  // ↳ Ende von Bedingung choice.Count>0&&v…
            Accept(v.Finish());v=Reload(v);  // ↳ Prüft den Erfolg von v.Finish()
            EnterpriseTests.Audit(v,paidIn);  // ↳ Ruft EnterpriseTests.Audit auf
        }  // ↳ Ende von Zählschleife
        Check(trips>=8&&packs>=20,"zu wenige Rückgaben im Zufallslauf");  // ↳ Prüft „zu wenige Rückgaben im Zufallslauf“
        Console.WriteLine($"OK RÜCKGABE · Erstattung nach Mengenrabatt und Angebotsstufe, drei Tage Frist mit Hinweis, Teilwege von Hand, Gläser, Großpackung und Vorbestellung, {trips} Rückgaben mit {packs} Stück in 40 Tagen, Betriebsrechnung ohne Differenz");  // ↳ Gibt $"OK RÜCKGABE · Erstattung nach… aus
    }  // ↳ Ende von Returns
    static void MixedBasket(){  // ↳ Definiert die Aktion MixedBasket
        var v=Valley.Create(263);  // ↳ Initialisiert v mit Valley.Create(263)
        string[] jars=Valley.RangeGoods.Values.Where(p=>p.Kind==SupplyKind.Küche).Select(p=>p.Key).Take(2).ToArray();  // ↳ Initialisiert jars mit ein Array aus Valley.RangeGoods.Values.Where(p=>p.Kind=…
        var list=new BasketLine[]{new(jars[0],1),new("pea",1)};  // ↳ Initialisiert list mit new BasketLine[]{new(jars[0],1),new("pea"…
        Accept(v.SaveBasket(list));Walk(v,v.Hall.Service);Accept(v.TakeCart(CartSize.Handkorb));  // ↳ Prüft den Erfolg von v.SaveBasket(list)
        var before=ValleyStore.Encode(v);  // ↳ Initialisiert before mit ValleyStore.Encode(v)
        var all=v.PlanShopping();var part=v.PlanShopping(split:true);  // ↳ Initialisiert all mit v.PlanShopping()
        Check(all.Block!=""&&all.Gaps.Single() is {Reason:ShoppingBarrier.Kitchen,Open:1}&&  // ↳ Prüft „Küche und Saat trennen“
              v.QuoteBasket(list).Block==all.Gaps[0].Message&&part.Block==""&&part.Picks.Single()==list[1],"Küche und Saat trennen");  // ↳ Verknüpft die Teilausdrücke mit ==
        Check(!v.StartShopping(part with{Gaps=[]}).Ok&&before.SequenceEqual(ValleyStore.Encode(v)),"Restliste verändert");  // ↳ Prüft „Restliste verändert“
        Accept(v.StartShopping(part));Drain(v);  // ↳ Prüft den Erfolg von v.StartShopping(part)
        Accept(v.PayAtTill(v.TillQuote()));v=Reload(v);  // ↳ Prüft den Erfolg von v.PayAtTill(v.TillQuote())
        Check(v.S.Retail!.List.Single()==list[0]&&v.PendingPurchase!.Total()==1,"Teilkauf erhält Gläser");  // ↳ Prüft „Teilkauf erhält Gläser“
        v=Valley.Create(263);v.F.Money=500;  // ↳ Setzt v auf Valley.Create(263)
        Accept(v.Build("kitchen",new(0,4)));  // ↳ Prüft den Erfolg von v.Build("kitchen",new(0,4))
        Accept(v.SaveBasket([new(jars[0],17),new(jars[1],15)]));  // ↳ Prüft den Erfolg von v.SaveBasket([new(jars[0],17)…
        Walk(v,v.Hall.Service);Accept(v.TakeCart(CartSize.Plattformwagen));  // ↳ Ruft Walk auf
        Accept(v.FetchItem(jars[1],3));Drain(v);  // ↳ Prüft den Erfolg von v.FetchItem(jars[1],3)
        var rest=v.PlanShopping(split:true);  // ↳ Initialisiert rest mit v.PlanShopping(split:true)
        Check(rest.Block==""&&rest.Receipt.Lines.Sum(l=>l.Units)==24&&rest.Gaps.Single() is  // ↳ Prüft „gemeinsame Plätze mit vorbereiteten Gläsern“
            {Reason:ShoppingBarrier.Rack,Held:3,Selected:4,Open:8},"gemeinsame Plätze mit vorbereiteten Gläsern");  // ↳ Beginn von MixedBasket
        Accept(v.StartShopping(rest));Drain(v);Accept(v.PayAtTill(v.TillQuote()));  // ↳ Prüft den Erfolg von v.StartShopping(rest)
        Accept(v.CollectGoods());Drain(v);v=Reload(v);  // ↳ Prüft den Erfolg von v.CollectGoods()
        Check(v.Packs.Stored==24&&v.S.Retail!.List.Single()==new BasketLine(jars[1],8),"Regal nach Ankunft");  // ↳ Prüft „Regal nach Ankunft“
        Console.WriteLine("OK RESTLISTE · gesperrte Küche, nutzbare Saat, Teilzahlung, 24 Plätze für zwei Glasgrößen und acht offene Gläser");  // ↳ Gibt "OK RESTLISTE · gesperrte Küche,… aus
    }  // ↳ Ende von MixedBasket
    static void FullAssortment(){  // ↳ Definiert die Aktion FullAssortment
        var v=Valley.Create(263);v.F.Money=25000;  // ↳ Initialisiert v mit Valley.Create(263)
        Accept(v.Build("kitchen",new(0,4)));  // ↳ Prüft den Erfolg von v.Build("kitchen",new(0,4))
        var all=Valley.RangeGoods.Keys.Order(StringComparer.Ordinal).Select(k=>new BasketLine(k,1)).ToArray();  // ↳ Initialisiert all mit ein Array aus Valley.RangeGoods.Keys.Order…
        Accept(v.SaveBasket(all));  // ↳ Prüft den Erfolg von v.SaveBasket(all)
        int tours=0,trips=0;  // ↳ Legt tours, trips vom Typ int an
        decimal total=0;  // ↳ Initialisiert total mit 0
        HashSet<string> paid=[];  // ↳ Initialisiert paid mit []
        while(v.S.Retail!.List.Count>0){  // ↳ Wiederholt den Block, solange v.S.Retail!.List.Count>0
            Check(tours++<all.Length,"Markttour macht keinen Fortschritt");  // ↳ Prüft „Markttour macht keinen Fortschritt“
            Walk(v,v.Hall.Service);Accept(v.TakeCart(CartSize.Plattformwagen));  // ↳ Ruft Walk auf
            var tour=v.PlanShopping(split:true);  // ↳ Initialisiert tour mit v.PlanShopping(split:true)
            int open=v.S.Retail.List.Count,planned=v.F.Day;  // ↳ Legt open, planned vom Typ int an
            Check(tour.Block==""&&tour.Picks.Length>0&&tour.Left+tour.Picks.Length==open&&  // ↳ Prüft tour.Block==""&&tour.Picks…
                tour.Receipt.Grams<=180000&&tour.Receipt.Millilitres<=300000,"großer Rundgang "+tour.Block);  // ↳ Verknüpft die Teilausdrücke mit <=
            Accept(v.StartShopping(tour));v.Advance(.4);v=Reload(v);Drain(v);  // ↳ Prüft den Erfolg von v.StartShopping(tour)
            var receipt=v.TillQuote();  // ↳ Initialisiert receipt mit v.TillQuote()
            // A round that ends after midnight pays the prices of the new day: offer days may begin or end.
            Check(receipt.Lines.Select(l=>(l.Key,l.Units)).SequenceEqual(tour.Receipt.Lines.Select(l=>(l.Key,l.Units)))&&  // ↳ Prüft „Kasse oder doppelte Ware“
                (v.F.Day!=planned||receipt.Lines.SequenceEqual(tour.Receipt.Lines))&&receipt.Lines.All(l=>paid.Add(l.Key)),"Kasse oder doppelte Ware");  // ↳ Ergänzt die Argumente von Check
            decimal cash=v.F.Money;Accept(v.PayAtTill(receipt));  // ↳ Initialisiert cash mit v.F.Money
            Check(v.F.Money==cash-receipt.Cost&&v.S.Retail!.List.Count==tour.Left,"Rest oder Geldfluss");  // ↳ Prüft „Rest oder Geldfluss“
            total+=receipt.Cost;  // ↳ Ergänzt total um receipt.Cost
            var freight=v.EstimateHaul(null,false);  // ↳ Initialisiert freight mit v.EstimateHaul(null,false)
            Check(freight.Block==""&&freight.Loads.Sum(l=>l.Units)==tour.Picks.Length,"Heimwege "+freight.Block);  // ↳ Prüft freight.Block==""&&freight.Loads…
            trips+=freight.Loads.Length;Accept(v.CollectGoods());  // ↳ Ergänzt trips um freight.Loads.Length
            for(int i=0;i<12000&&v.Busy;i++){v.Advance(1);if(i%471==0)v=Reload(v);}  // ↳ Wiederholt den Schritt, solange i<12000&&v.Busy
            Check(!v.Busy&&v.PendingPurchase==null,"Großbestellung unterwegs");  // ↳ Prüft „Großbestellung unterwegs“
            v=Reload(v);  // ↳ Setzt v auf Reload(v)
        }  // ↳ Ende von while-Schleife
        Check(paid.SetEquals(Valley.RangeGoods.Keys)&&v.S.Retail!.Shelves.Count==all.Length&&  // ↳ Prüft „Saldo der gesamten Liste“
            v.S.Retail.Shelves.Values.All(l=>l.Sold==1&&l.Received==1)&&v.S.Retail.Shelves.Values.Sum(l=>l.Income)==total,"Saldo der gesamten Liste");  // ↳ Ruft All auf
        Console.WriteLine($"OK MARKTLISTE · {paid.Count} unterschiedliche Artikel, {tours} Rundgänge, {trips} Handtransporte, je ein Verkauf und Wareneingang");  // ↳ Gibt $"OK MARKTLISTE · {paid.Count}… aus
    }  // ↳ Ende von FullAssortment
    internal static void DockShift(){  // ↳ Definiert die Aktion DockShift
        var v=Valley.Create(263);  // ↳ Initialisiert v mit Valley.Create(263)
        const string product="compost";  // ↳ Initialisiert product mit "compost"
        int stock=v.InStore(product);  // ↳ Initialisiert stock mit v.InStore(product)
        Walk(v,v.Hall.Service);Accept(v.TakeCart(CartSize.Einkaufswagen));  // ↳ Ruft Walk auf
        Accept(v.FetchItem(product,3));Drain(v);  // ↳ Prüft den Erfolg von v.FetchItem(product,3)
        Walk(v,v.Hall.Checkout);Accept(v.PayAtTill(v.TillQuote()));Accept(v.Hire());  // ↳ Ruft Walk auf
        var paid=v.PendingPurchase!;  // ↳ Initialisiert paid mit v.PendingPurchase!
        decimal cash=v.F.Money;  // ↳ Initialisiert cash mit v.F.Money
        Accept(v.AssignPickup(paid,0,false,false));  // ↳ Prüft den Erfolg von v.AssignPickup(paid,0,false…
        Wait(v,()=>v.Player.At==v.Hall.Dock&&v.Player.Work>.1);  // ↳ Ruft Wait auf
        Check(!v.AssignPickup(paid,0,true,true).Ok,"Keine zweite Person am selben Auftrag");  // ↳ Prüft „Keine zweite Person am selben Auftrag“
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        Check(!v.PausePickup(paid,0,0,0).Ok,"Alter Beleg nach Laden");  // ↳ Prüft „Alter Beleg nach Laden“
        var order=v.PendingPurchase!;  // ↳ Initialisiert order mit v.PendingPurchase!
        Accept(v.PausePickup(order,0,0,0));Accept(v.AssignPickup(order,0,true,true));  // ↳ Prüft den Erfolg von v.PausePickup(order,0,0,0)
        Check(!v.PausePickup(order,0,0,0).Ok&&v.S.Trips==1,"Früherer Träger kann Fahrt nicht stoppen");  // ↳ Prüft „Früherer Träger kann Fahrt nicht stoppen“
        Wait(v,()=>order.OnBoard>0);  // ↳ Ruft Wait auf
        Check(!v.PausePickup(order,0,1,0).Ok&&!v.AssignPickup(order,0,false,true).Ok,"Verladung vor altem Klick");  // ↳ Prüft „Verladung vor altem Klick“
        int first=order.OnBoard;  // ↳ Initialisiert first mit order.OnBoard
        Accept(v.PausePickup(order,0,1,first));  // ↳ Prüft den Erfolg von v.PausePickup(order,0,1,first)
        v=Reload(v);Drain(v);  // ↳ Setzt v auf Reload(v)
        var second=v.PendingPurchase!;  // ↳ Initialisiert second mit v.PendingPurchase!
        Check(first is >0 and <3&&second.Delivered==first&&v.InStore(product)==stock+first&&  // ↳ Prüft „Rest am richtigen Abholort“
            !v.AssignPickup(second,0,false,true).Ok,"Rest am richtigen Abholort");  // ↳ Ergänzt die Argumente von Check
        Accept(v.AssignPickup(second,first,false,true));Drain(v);v=Reload(v);  // ↳ Prüft den Erfolg von v.AssignPickup(second,first…
        Check(v.InStore(product)==stock+3&&v.PendingPurchase==null&&v.F.Money==cash&&v.S.Trips==1,  // ↳ Prüft „Ein Einkauf, zwei Träger und eine gebuchte Schichtfahrt“
            "Ein Einkauf, zwei Träger und eine gebuchte Schichtfahrt");  // ↳ Übergibt "Ein Einkauf, zwei Träger und eine…
        Console.WriteLine("OK RAMPENWECHSEL · vor Verladung an Mira, Nachlauf gesichert, Rest selbst entladen und Beleg nur einmal bezahlt");  // ↳ Gibt "OK RAMPENWECHSEL · vor… aus
    }  // ↳ Ende von DockShift

    static void MixedPickup(){  // ↳ BP-111.02 und BP-065.09 teilen eine gemischte Bestellung an der Rampe.
        var v=Valley.Create(263);v.F.Money=200;  // ↳ Der Einkauf und Miras Schicht sind finanziert.
        Walk(v,v.Hall.Service);Accept(v.TakeCart(CartSize.Einkaufswagen));  // ↳ Der Wagen im Markt fasst mehr als eine Handladung.
        Accept(v.FetchItem("compost",3));Drain(v);  // ↳ Zwei Säcke passen auf den ersten Heimweg.
        Accept(v.FetchItem("pea",1));Drain(v);  // ↳ Die Saat liegt auf dem Beleg hinter dem dritten Sack.
        Walk(v,v.Hall.Checkout);Accept(v.Hire());  // ↳ Miras Schicht vor dem Kassenvergleich bezahlen.
        int bags=v.InStore("compost"),seeds=v.InStore("pea");  // ↳ Nur die tatsächlichen Zugänge zählen.
        var quote=v.TillQuote();double paidAt=v.F.Played;decimal startMoney=v.F.Money;  // ↳ Vor dem Bezahlen den Kassenstand mit bereits gebuchter Schicht sichern.
        v=Reload(v);  // ↳ Die Vorschau nach dem Laden aus dem noch unbezahlten Wagen ermitteln.
        var receipt=v.TillQuote();decimal cash=v.F.Money-receipt.Cost;  // ↳ Einmal den gesamten Einkauf bezahlen.
        Check(receipt.Lines.SequenceEqual(quote.Lines)&&receipt.Cost==quote.Cost&&v.F.Money==startMoney&&v.F.Played==paidAt,"Wagen nach Laden verändert");  // ↳ Ein Blick auf die Kasse ist noch keine Zahlung.
        Accept(v.PayAtTill(receipt));  // ↳ Der Schalter verwaltet jetzt beide Artikel.
        var paidState=ValleyStore.Encode(v);  // ↳ Ein Doppelklick darf weder den Bon noch die Restliste verändern.
        Check(!v.PayAtTill(receipt).Ok&&paidState.SequenceEqual(ValleyStore.Encode(v))&&v.F.Played==paidAt&&v.F.Money==cash,"Kassenwiederholung");  // ↳ Die Zahlung verbraucht keine weitere Wegzeit.
        v=Reload(v);  // ↳ Zwischen Kasse und erstem Auftrag gibt es keinen Träger.
        var route=v.EstimateHaul(null,false);  // ↳ Den neuen Bedarf erst am wiederhergestellten Hof prüfen.
        Check(route.Block==""&&route.Minutes>0&&route.Loads.Select(x=>x.Units).SequenceEqual([2,2])&&  // ↳ Zwei Säcke auf dem ersten Weg, der Rest auf dem zweiten.
            v.PendingPurchase is {Delivered:0,OnBoard:0,Carrier:-1} open&&open.Lines.SequenceEqual(receipt.Lines)&&  // ↳ Die bezahlten Positionen gehören noch vollständig zur Ausgabe.
            v.F.Money==cash&&v.F.Played==paidAt&&v.InStore("compost")==bags&&v.InStore("pea")==seeds,"Kasse bis Rampe");  // ↳ Kein Zugriff vor der ersten Entladung.
        var first=v.PendingPurchase!;  // ↳ Der erste Abruf gilt für die ganze Bestellung.
        Accept(v.AssignPickup(first,0,false,false));  // ↳ Von Hand nur eine Fahrt übernehmen.
        var hand=ValleyStore.Encode(v);  // ↳ Eigene Fahrt vor dem ersten Schritt sichern.
        Check(!v.AssignPickup(first,0,false,false).Ok&&hand.SequenceEqual(ValleyStore.Encode(v))&&  // ↳ Dieselbe Person darf die Fahrt nicht doppelt beginnen.
            first.Carrier==0&&v.F.Played==paidAt&&v.F.Money==cash,"Doppelter Handtransport");  // ↳ Die erste Belegung bleibt erhalten.
        Wait(v,()=>first.OnBoard>0);  // ↳ Die beiden Säcke sind noch unterwegs.
        Check(first.OnBoard==2&&first.Delivered==0&&v.InStore("compost")==bags&&v.InStore("pea")==seeds&&  // ↳ Auf dem Hinweg noch keinen Lagerzugang buchen.
            !v.AssignPickup(first,0,true,true).Ok&&v.S.Trips==0,"Erste Handladung bleibt eindeutig");  // ↳ Kein paralleler Zugriff auf die bezahlte Ware.
        v=Reload(v);Drain(v);v=Reload(v);  // ↳ Während der ersten Fahrt und mit offener Restmenge laden.
        var rest=v.PendingPurchase!;  // ↳ Zwei unterschiedliche Artikel stehen weiter an der Ausgabe.
        Check(rest is {Delivered:2,OnBoard:0,Carrier:-1}&&rest.Slice(2,2).Select(x=>(x.Line.Key,x.Count)).SequenceEqual([("compost",1),("pea",1)])&&  // ↳ Die zweite Position bleibt vollständig offen.
            v.InStore("compost")==bags+2&&v.InStore("pea")==seeds&&v.F.Money==cash,"Restmenge nach Einzelweg");  // ↳ Erst zwei Säcke stehen am Hof.
        Check(!v.AssignPickup(first,2,true,true).Ok&&!v.AssignPickup(rest,0,true,true).Ok&&!v.PayAtTill(receipt).Ok&&  // ↳ Weder alte Referenz noch frühere Menge oder Kassenzettel gelten erneut.
            v.S.Trips==0&&v.F.Money==cash&&rest.Carrier<0,"Veraltete Abholung bleibt ohne Buchung");  // ↳ Kein Weg und kein Geld wurden verbraucht.
        double arrived=v.F.Played;  // ↳ Erst nach Rückweg und Entladung ist die erste Teilmenge nutzbar.
        Check(arrived>paidAt&&v.S.Retail!.Shelves["compost"].Received==2&&v.S.Retail.Shelves["pea"].Received==0,"Erste Fahrt ohne richtigen Wareneingang");  // ↳ Der Bon ist für beide Wege derselbe.
        var paused=Reload(v);var claim=paused.PendingPurchase!;  // ↳ Eigener Abbruchversuch mit unverändertem Rest, ohne den regulären Bedienweg zu ersetzen.
        Accept(paused.AssignPickup(claim,2,true,true));  // ↳ Die Schichtfahrt wird sofort gebunden.
        var held=ValleyStore.Encode(paused);  // ↳ Doppelte Vergabe und konkurrierende Selbstabholung ablehnen.
        Check(!paused.AssignPickup(claim,2,true,true).Ok&&!paused.AssignPickup(claim,2,false,false).Ok&&  // ↳ Beide Abweisungen erfolgen vor einem weiteren Schritt.
            held.SequenceEqual(ValleyStore.Encode(paused))&&paused.S.Trips==1&&paused.F.Played==arrived,"Doppelte Rampenbindung");  // ↳ Die gebuchte Schichtfahrt bleibt einmalig.
        Wait(paused,()=>paused.Helper.At==paused.Hall.Dock&&paused.Helper.Work>.1);  // ↳ Erst nach echtem Hinweg, aber vor dem Verladen abbrechen.
        double atDock=paused.F.Played;  // ↳ Der Hinweg bleibt auch nach dem Abbruch verbraucht.
        paused=Reload(paused);var live=paused.PendingPurchase!;  // ↳ Ein alter Abbruch darf keine neue Belegung lösen.
        Check(!paused.PausePickup(claim,2,1,0).Ok&&paused.S.Trips==1&&live is {Carrier:1,OnBoard:0,Delivered:2},"Veralteter Schichtabbruch");  // ↳ Die aktive Trägerin hat noch nichts verladen.
        Accept(paused.PausePickup(live,2,1,0));  // ↳ Ausschließlich die unverladene Schichtfahrt freigeben.
        Check(!paused.PausePickup(live,2,1,0).Ok&&atDock>arrived&&paused.F.Played==atDock&&paused.F.Money==cash&&  // ↳ Der zweite Abbruch erstattet weder Wegzeit noch Kaufpreis.
            paused.S.Trips==0&&paused.Shift&&paused.Helper.Jobs.Count==0&&live is {Carrier:-1,OnBoard:0,Delivered:2}&&  // ↳ Mira behält ihre bezahlte Schicht, die Fahrt wird wieder frei.
            live.Lines.SequenceEqual(receipt.Lines)&&paused.InStore("compost")==bags+2&&paused.InStore("pea")==seeds,"Abbruch der Mischabholung");  // ↳ Der erste Wareneingang bleibt bestehen.
        paused=Reload(paused);var fresh=paused.EstimateHaul(null,true);  // ↳ Nach dem Abbruch vom jetzigen Standort aus planen.
        Check(fresh.Block==""&&fresh.Minutes>0&&fresh.Loads.Single().Units==2&&paused.F.Played==atDock,"Restfahrt nach Abbruch");  // ↳ Der gebuchte Bon braucht nur noch eine Fahrt.
        Accept(paused.AssignPickup(paused.PendingPurchase!,2,true,true));Drain(paused);paused=Reload(paused);  // ↳ Tatsächliche Einlagerung ohne zweiten Kauf.
        Check(paused.PendingPurchase==null&&paused.S.Trips==1&&paused.F.Money==cash&&paused.F.Played>atDock&&  // ↳ Nur die ausgeführte Fahrt belastet das Schichtkontingent.
            paused.InStore("compost")==bags+3&&paused.InStore("pea")==seeds+1,"Mischabholung nach Umplanung");  // ↳ Eine Erbsensaat und genau ein weiterer Sack sind eingetroffen.
        var direct=Reload(v);Accept(direct.AssignPickup(direct.PendingPurchase!,2,true,true));Drain(direct);  // ↳ Ununterbrochener Referenzweg für die reguläre zweite Fahrt.
        Accept(v.AssignPickup(rest,2,true,true));Wait(v,()=>rest.OnBoard>0);  // ↳ Mira lädt den letzten Sack und die Saat gemeinsam.
        Check(rest is {Carrier:1,OnBoard:2,Delivered:2}&&!v.AssignPickup(rest,2,false,false).Ok&&  // ↳ Unterwegs ist ein Wechsel ausgeschlossen.
            v.InStore("compost")==bags+2&&v.InStore("pea")==seeds,"Zugriff auf Miras Mischladung");  // ↳ Auch die Saat ist noch nicht verfügbar.
        v=Reload(v);Drain(v);v=Reload(v);  // ↳ Die Restlieferung über einen weiteren Neustart abschließen.
        Check(v.PendingPurchase==null&&v.InStore("compost")==bags+3&&v.InStore("pea")==seeds+1&&v.F.Money==cash&&v.S.Trips==1&&  // ↳ Genau eine Schichtfahrt und ein bezahlter Einkauf.
            v.S.Retail!.LastSlip!.Lines.SequenceEqual(receipt.Lines),"Mischladung und Kaufbeleg stimmen nicht überein");  // ↳ Die Teilwege dürfen den ursprünglichen Beleg nicht ersetzen.
        Check(v.F.Played>arrived&&v.F.Played==direct.F.Played&&v.F.Minutes==direct.F.Minutes&&v.F.Money==direct.F.Money&&  // ↳ Das Laden mitten im Transport wiederholt weder Laufzeit noch Schichtkosten.
            v.S.Retail!.Shelves["compost"].Received==3&&v.S.Retail.Shelves["pea"].Received==1&&v.Helper.Jobs.Count==0,"Zeit und Eingang nach Laden");  // ↳ Beide Artikel sind vollständig und nur einmal am Hof verbucht.
        Console.WriteLine("OK RAMPENBILANZ · Kasse, zwei Fahrten, Abbruch am Schalter und erneute Schichtfahrt · Zeit, Besitz und Rest geprüft");  // ↳ Der gesonderte Abbruchzweig bleibt vom normalen Durchlauf unterscheidbar.
        Console.WriteLine("OK MISCHABHOLUNG · zwei Säcke selbst, ein Sack und Erbsensaat mit Mira · Laden, ein Einkauf und eine Schichtfahrt");  // ↳ Den geteilten Transport separat ausweisen.
    }  // ↳ Ende der gemischten Abholung.

    static void ResumePurchase(){  // ↳ Definiert die Aktion ResumePurchase
        // A cart fits the three paid bags. Only two fit on the first walk home.
        var v=Valley.Create(263);  // ↳ Initialisiert v mit Valley.Create(263)
        const string key="compost";  // ↳ Initialisiert key mit "compost"
        int shelf=v.OnShelf(key),stock=v.InStore(key);  // ↳ Legt shelf, stock vom Typ int an
        decimal price=3*v.ShelfPrice(key,1);  // ↳ Initialisiert price mit 3*v.ShelfPrice(key,1)
        Accept(v.SaveBasket([new(key,4)]));  // ↳ Prüft den Erfolg von v.SaveBasket([new(key,4)])
        Walk(v,v.Hall.Service);  // ↳ Ruft Walk auf
        Accept(v.TakeCart(CartSize.Einkaufswagen));  // ↳ Prüft den Erfolg von v.TakeCart(CartSize…
        Accept(v.SetCartLimit(price));  // ↳ Prüft den Erfolg von v.SetCartLimit(price)
        var route=v.PlanShopping(split:true);  // ↳ Initialisiert route mit v.PlanShopping(split:true)
        Check(route.Left==1&&route.Picks.Single()==new BasketLine(key,3),"Einkaufsgrenze");  // ↳ Prüft „Einkaufsgrenze“
        var temp=Directory.CreateTempSubdirectory("Bloom-Markt-");  // ↳ Initialisiert temp mit Directory.CreateTempSubdirectory…
        try{  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
            var store=new ValleyStore(temp.FullName);  // ↳ Initialisiert store mit ein neues Objekt vom Typ ValleyStore
            store.Create(1,v);  // ↳ Ruft store.Create auf
            int restarts=0;  // ↳ Initialisiert restarts mit 0
            void Resume(int held,bool paid,int carried=0,int received=0){  // ↳ Definiert die lokale Funktion Resume
                var before=ValleyStore.Encode(v);  // ↳ Initialisiert before mit ValleyStore.Encode(v)
                store.Save(1,v);  // ↳ Speichert über store.Save
                store=new ValleyStore(temp.FullName);  // ↳ Setzt store auf ein neues Objekt vom Typ ValleyStore
                v=store.Load(1);  // ↳ Setzt v auf store.Load(1)
                restarts++;  // ↳ Erhöht restarts um eins
                var shop=v.S.Retail!;  // ↳ Initialisiert shop mit v.S.Retail!
                decimal cost=paid?price:0;  // ↳ Initialisiert cost mit je nach paid entweder price oder 0
                Check(!store.Recovered&&ValleyStore.Encode(v).SequenceEqual(before),"Abweichender Ladestand "+restarts);  // ↳ Prüft !store.Recovered&&ValleyStore…
                Check(v.F.Money==32-cost&&shop.Capital==240+cost+v.VillageTakings&&shop.List.Single()==new BasketLine(key,paid?1:4),  // ↳ Prüft v.F.Money==32-cost&&shop.Capital…
                    "Kassensaldo oder Restliste "+restarts);  // ↳ Übergibt "Kassensaldo oder Restliste "+restarts
                Check(v.InCart(key)==held&&v.OnShelf(key)==shelf-held-(paid?3:0)-v.VillageBought(key)-v.VillageHeld(key)&&  // ↳ Prüft v.InCart(key)==held&&v.OnShelf…
                    v.InStore(key)==stock+received,"Besitz nach Neustart "+restarts);  // ↳ Verknüpft die Teilausdrücke mit ==
                if(paid){  // ↳ Führt den Zweig aus, wenn paid
                    var item=shop.Shelves[key];  // ↳ Initialisiert item mit shop.Shelves[key]
                    Check(item.Sold==3&&item.Income==price&&item.Received==received&&  // ↳ Prüft item.Sold==3&&item.Income=…
                        shop.LastSlip!.Lines.Single()==new ReceiptLine(key,3,price),"Beleg "+restarts);  // ↳ Verknüpft die Teilausdrücke mit ==
                }  // ↳ Ende von Bedingung paid
                if(paid&&received<3)  // ↳ Prüft v.PendingPurchase is…, falls paid&&received<3
                    Check(v.PendingPurchase is {InHall:true} order&&order.Total()==3&&  // ↳ Prüft v.PendingPurchase is…
                        order.OnBoard==carried&&order.Delivered==received,"Teilübergabe "+restarts);  // ↳ Verknüpft die Teilausdrücke mit ==
                else Check(v.PendingPurchase==null,"Unerwarteter Abholauftrag "+restarts);  // ↳ Führt den Alternativzweig aus
            }  // ↳ Ende von Resume
            Accept(v.StartShopping(route));  // ↳ Prüft den Erfolg von v.StartShopping(route)
            Wait(v,()=>v.Player.Work>0);Resume(0,false);  // ↳ Ruft Wait auf
            Wait(v,()=>v.InCart(key)==3);Resume(3,false);  // ↳ Ruft Wait auf
            Drain(v);Resume(3,false);  // ↳ Ruft Drain mit v auf
            var quote=v.TillQuote();  // ↳ Initialisiert quote mit v.TillQuote()
            Accept(v.PayAtTill(quote));Resume(0,true);  // ↳ Prüft den Erfolg von v.PayAtTill(quote)
            var paidState=ValleyStore.Encode(v);  // ↳ Initialisiert paidState mit ValleyStore.Encode(v)
            Check(!v.PayAtTill(quote).Ok&&!v.StartShopping(route).Ok&&paidState.SequenceEqual(ValleyStore.Encode(v)),  // ↳ Prüft „Wiederholte Bestätigung nach dem Bezahlen“
                "Wiederholte Bestätigung nach dem Bezahlen");  // ↳ Übergibt "Wiederholte Bestätigung nach dem…
            Accept(v.CollectGoods());  // ↳ Prüft den Erfolg von v.CollectGoods()
            Wait(v,()=>v.Player.At==v.Hall.Dock&&v.Player.Work>0);Resume(0,true);  // ↳ Ruft Wait auf
            v.Cancel();Drain(v);Resume(0,true);  // ↳ Ruft v.Cancel auf
            Accept(v.CollectGoods());  // ↳ Prüft den Erfolg von v.CollectGoods()
            Wait(v,()=>v.PendingPurchase?.OnBoard==2);Resume(0,true,2);  // ↳ Ruft Wait auf
            v.Cancel();  // ↳ Ruft v.Cancel auf
            Wait(v,()=>v.Player.At==v.Home.Door&&v.Player.Work>0);Resume(0,true,2);  // ↳ Ruft Wait auf
            Drain(v);Resume(0,true,0,2);  // ↳ Ruft Drain mit v auf
            Accept(v.CollectGoods());  // ↳ Prüft den Erfolg von v.CollectGoods()
            Wait(v,()=>v.PendingPurchase?.OnBoard==1);Resume(0,true,1,2);  // ↳ Ruft Wait auf
            Drain(v);Resume(0,true,0,3);  // ↳ Ruft Drain mit v auf
            Check(!v.CollectGoods().Ok&&!v.PayAtTill(quote).Ok,"Doppelter Bezug nach Entladung");  // ↳ Prüft „Doppelter Bezug nach Entladung“
            Resume(0,true,0,3);  // ↳ Ruft Resume auf
            Console.WriteLine($"OK MARKTNEUSTART · {restarts} Ladestände, zwei Wege, drei Beutel, ein Restposten, eine Zahlung");  // ↳ Gibt $"OK MARKTNEUSTART · {restarts}… aus
        }finally{temp.Delete(true);}  // ↳ Ende von geschützter Abschnitt
    }  // ↳ Ende von ResumePurchase

    static void MarketTours(){  // ↳ Definiert die Aktion MarketTours
        var v=Valley.Create(263);  // ↳ Initialisiert v mit Valley.Create(263)
        Accept(v.SaveBasket([new("compost",1),new("pea",1)]));  // ↳ Prüft den Erfolg von v.SaveBasket([new("compost",1)…
        Check(!v.StartShopping(v.PlanShopping()).Ok&&v.Cart==null,"Fernentnahme");  // ↳ Prüft „Fernentnahme“
        Walk(v,v.Hall.Service);Accept(v.TakeCart(CartSize.Handkorb));  // ↳ Ruft Walk auf
        Check(!v.SetCartLimit(13.499m).Ok&&!v.SetCartLimit(-1).Ok,"ungültiges Budget");  // ↳ Prüft „ungültiges Budget“
        Accept(v.SetCartLimit(13.49m));v=Reload(v);  // ↳ Prüft den Erfolg von v.SetCartLimit(13.49m)
        var below=v.PlanShopping(split:true);  // ↳ Initialisiert below mit v.PlanShopping(split:true)
        Check(v.Cart?.Limit==13.49m&&v.PlanShopping().Block!=""&&below.Left==1&&below.Picks.Single().Key=="compost"&&  // ↳ Prüft „Budget einen Cent zu knapp“
            below.Receipt.Cost<13.50m&&below.Block=="","Budget einen Cent zu knapp");  // ↳ Verknüpft die Teilausdrücke mit <
        Invalid(v,w=>w.S.Retail!.Cart=w.Cart! with{Limit=-1m});  // ↳ Ruft Invalid auf
        Accept(v.SetCartLimit(13.50m));  // ↳ Prüft den Erfolg von v.SetCartLimit(13.50m)
        var before=ValleyStore.Encode(v);var run=v.PlanShopping();  // ↳ Initialisiert before mit ValleyStore.Encode(v)
        Check(run.Block==""&&run.Picks.Length==2&&run.Left==0&&run.Path[^1]==v.Hall.Checkout&&  // ↳ Prüft „Vorschau verändert Welt“
            run.Receipt.Cost==13.50m&&run.Minutes>0&&ValleyStore.Encode(v).SequenceEqual(before),"Vorschau verändert Welt");  // ↳ Verknüpft die Teilausdrücke mit ==
        Cell at=v.Player.At;double metres=0;  // ↳ Initialisiert at mit v.Player.At
        foreach(var cell in run.Path){  // ↳ Verarbeitet jedes cell aus run.Path
            Check(v.Map.Edge(at,cell),"Weg durch Regal");metres+=Math.Sqrt(Math.Pow(cell.X-at.X,2)+Math.Pow(cell.Z-at.Z,2));at=cell;  // ↳ Prüft „Weg durch Regal“
        }  // ↳ Ende von Schleife über run.Path
        Check(Math.Abs(metres-run.Metres)<.01,"Weglänge");  // ↳ Prüft „Weglänge“
        Check(!v.StartShopping(run with{Picks=[new("pea",24)]}).Ok,"geänderte Wunschmenge");  // ↳ Prüft „geänderte Wunschmenge“
        Accept(v.StartShopping(run));  // ↳ Prüft den Erfolg von v.StartShopping(run)
        Check(!v.StartShopping(run).Ok&&!v.Order("walk",v.Home.Door).Ok&&  // ↳ Prüft „zweiter Auftrag springt dazwischen“
            !v.Checkout(v.QuoteBasket([new("pea",1)])).Ok,"zweiter Auftrag springt dazwischen");  // ↳ Ergänzt die Argumente von Check
        Invalid(v,w=>w.Player.Jobs[1]=w.Player.Jobs[0]);  // ↳ Ruft Invalid auf
        Invalid(v,w=>w.Player.Jobs[^1]=new("walk",w.Home.Door));  // ↳ Ruft Invalid auf
        Invalid(v,w=>w.Player.Jobs[0]=w.Player.Jobs[0] with{Goal=w.Hall.Checkout});  // ↳ Ruft Invalid auf
        Invalid(v,w=>{int i=w.Player.Jobs.FindIndex(j=>j.K=="compost");w.Player.Jobs[i]=w.Player.Jobs[i] with{Units=3};});  // ↳ Ruft Invalid auf
        Wait(v,()=>v.Player.Work>0);v=Reload(v);  // ↳ Ruft Wait auf
        Wait(v,()=>v.Cart!.Lines.Count==1);v.Cancel();Drain(v);v=Reload(v);  // ↳ Ruft Wait auf
        Check(v.Cart!.Lines.Count==1&&v.F.Money==32&&v.S.Retail!.List.Count==2&&!v.StartShopping(run).Ok,"Teilergebnis verloren");  // ↳ Prüft „Teilergebnis verloren“
        var rest=v.PlanShopping();  // ↳ Initialisiert rest mit v.PlanShopping()
        Check(rest.Picks.Length==1&&rest.Picks[0].Key!=v.Cart.Lines[0].Key,"doppelt entnommen");  // ↳ Prüft „doppelt entnommen“
        Accept(v.StartShopping(rest));Wait(v,()=>v.Player.Next!=null);v=Reload(v);Drain(v);  // ↳ Prüft den Erfolg von v.StartShopping(rest)
        Check(v.Player.At==v.Hall.Checkout&&v.PendingPurchase==null&&v.F.Money==32&&v.TillQuote().Cost==13.50m,"Kassenpflicht");  // ↳ Prüft „Kassenpflicht“
        var ok=v.TillQuote();Accept(v.SetCartLimit(13.49m));  // ↳ Initialisiert ok mit v.TillQuote()
        Check(!v.PayAtTill(ok).Ok&&v.F.Money==32&&v.S.Retail!.List.Count==2,"veraltete Bestätigung über Limit");  // ↳ Prüft „veraltete Bestätigung über Limit“
        Accept(v.SetCartLimit(null));  // ↳ Prüft den Erfolg von v.SetCartLimit(null)
        Accept(v.PayAtTill(v.TillQuote()));Check(v.S.Retail!.List.Count==0&&v.F.Money==18.50m,"offene Posten");  // ↳ Prüft den Erfolg von v.PayAtTill(v.TillQuote())
        Accept(v.CollectGoods());Drain(v);v=Reload(v);  // ↳ Prüft den Erfolg von v.CollectGoods()
        Check(v.InStore("compost")==1&&v.FreeSeed("pea")==1,"Entladung nach Stopp");  // ↳ Prüft „Entladung nach Stopp“
        v=Valley.Create(263);v.F.Money=500;  // ↳ Setzt v auf Valley.Create(263)
        Walk(v,v.Hall.Service);Accept(v.TakeCart(CartSize.Handkorb));Accept(v.FetchItem("pea",4));Drain(v);  // ↳ Ruft Walk auf
        Accept(v.SaveBasket([new("pea",6)]));Accept(v.SetCartLimit(v.ShelfPrice("pea",5)));  // ↳ Prüft den Erfolg von v.SaveBasket([new("pea",6)])
        var fifth=v.PlanShopping(split:true);  // ↳ Initialisiert fifth mit v.PlanShopping(split:true)
        Check(fifth.Left==1&&fifth.Picks.Single()==new BasketLine("pea",1)&&fifth.Receipt.Cost==v.ShelfPrice("pea",5),"Rabatt und Teilbudget");  // ↳ Prüft „Rabatt und Teilbudget“
        v=Valley.Create(263);v.F.Money=500;  // ↳ Setzt v auf Valley.Create(263)
        Accept(v.SaveBasket([new("compost",3)]));  // ↳ Prüft den Erfolg von v.SaveBasket([new("compost",3)])
        Walk(v,v.Hall.Service);Accept(v.TakeCart(CartSize.Handkorb));  // ↳ Ruft Walk auf
        Check(v.SuggestedCart(0)==CartSize.Einkaufswagen&&v.PlanShopping().Block!="","Überladung");  // ↳ Prüft „Überladung“
        var split=v.PlanShopping(split:true);  // ↳ Initialisiert split mit v.PlanShopping(split:true)
        Check(split.Left==1&&split.Picks.Single()==new BasketLine("compost",2)&&split.Receipt.Grams==6400&&split.Block=="","Teilmenge");  // ↳ Prüft „Teilmenge“
        Accept(v.StartShopping(split));Drain(v);  // ↳ Prüft den Erfolg von v.StartShopping(split)
        Accept(v.PayAtTill(v.TillQuote()));Accept(v.CollectGoods());Drain(v);v=Reload(v);  // ↳ Prüft den Erfolg von v.PayAtTill(v.TillQuote())
        Check(v.S.Retail!.List.Single()==new BasketLine("compost",1)&&v.InStore("compost")==2,"falscher Rest");  // ↳ Prüft „falscher Rest“
        Walk(v,v.Hall.Service);Accept(v.TakeCart(CartSize.Handkorb));  // ↳ Ruft Walk auf
        Accept(v.SaveBasket([new("compost",16)]));  // ↳ Prüft den Erfolg von v.SaveBasket([new("compost",16)]…
        Accept(v.TakeCart(CartSize.Plattformwagen));  // ↳ Prüft den Erfolg von v.TakeCart(CartSize…
        Check(v.PlanShopping().Left==2,"fehlender Nachschub");  // ↳ Prüft „fehlender Nachschub“
        Accept(v.SaveBasket([new("lamp",1)]));v.F.Money=1;  // ↳ Prüft den Erfolg von v.SaveBasket([new("lamp",1)])
        Check(!v.StartShopping(v.PlanShopping()).Ok&&v.Cart!.Lines.Count==0,"fehlendes Geld");  // ↳ Prüft „fehlendes Geld“
        v=Valley.Create(884);v.F.Money=200;  // ↳ Setzt v auf Valley.Create(884)
        Accept(v.SaveBasket([new("pea",1)]));Accept(v.Stake(new(0,"shed",new(0,3),0,0)));  // ↳ Prüft den Erfolg von v.SaveBasket([new("pea",1)])
        var site=v.S.Sites.Single(b=>b.Kind=="yard");  // ↳ Initialisiert site mit den eindeutigen Treffer aus v.S.Sites
        Walk(v,v.Hall.Service);Accept(v.TakeCart(CartSize.Plattformwagen));  // ↳ Ruft Walk auf
        var phase=v.PlanShopping(site.Id,nextOnly:true);  // ↳ Initialisiert phase mit v.PlanShopping(site.Id,nextOnly:true)
        Check(phase.Picks.ToHashSet().SetEquals(v.ShoppingFor(site.Id,true))&&phase.Receipt.Cost<66,"Phasenbedarf");  // ↳ Prüft „Phasenbedarf“
        var all=v.PlanShopping(site.Id);Check(all.Receipt.Cost==66&&all.Block=="","Materialbedarf "+all.Block);  // ↳ Initialisiert all mit v.PlanShopping(site.Id)
        Accept(v.StartShopping(all));Wait(v,()=>v.Player.Work>0);v=Reload(v);Drain(v);  // ↳ Prüft den Erfolg von v.StartShopping(all)
        Check(v.Cart!.Yard==site.Id&&v.Player.At==v.Hall.Checkout,"Bauziel");  // ↳ Prüft „Bauziel“
        var inCart=v.PlanMaterials(site.Id,false,0);  // ↳ Initialisiert inCart mit v.PlanMaterials(site.Id,false,0)
        Check(inCart.Order.Length==0&&inCart.Cost==66&&inCart.Lines.All(r=>r.Cart==r.Buy),"Marktwagen noch unbezahlt");  // ↳ Prüft „Marktwagen noch unbezahlt“
        Accept(v.PayAtTill(v.TillQuote(site.Id)));Accept(v.CollectGoods());Drain(v);Accept(v.Assemble(site.Id));Drain(v);v=Reload(v);  // ↳ Prüft den Erfolg von v.PayAtTill(v.TillQuote(site.Id)…
        Check(v.F.Money==134&&v.By(site.Id)?.Kind=="shed"&&v.S.Retail!.List.Single()==new BasketLine("pea",1),"Bau und eigene Liste");  // ↳ Prüft „Bau und eigene Liste“
        Console.WriteLine("OK RUNDGANG · Vorschau, Regalfolge, Manipulation, Abbruch, Restmenge, Teilladung, Wagenlimit, Rabatt, Kasse und Schuppen für 66 €");  // ↳ Gibt "OK RUNDGANG · Vorschau,… aus
    }  // ↳ Ende von MarketTours
    internal static void MaterialChecks(){  // ↳ Definiert die Aktion MaterialChecks
        var v=Valley.Create(884);  // ↳ Initialisiert v mit Valley.Create(884)
        Accept(v.SaveBasket([new("pea",1)]));  // ↳ Prüft den Erfolg von v.SaveBasket([new("pea",1)])
        Accept(v.Stake(new(0,"shed",new(0,3),0,0)));  // ↳ Prüft den Erfolg von v.Stake(new(0,"shed",new(0,3),0…
        int id=v.S.Sites.Single(b=>b.Kind=="yard").Id;  // ↳ Initialisiert id mit v.S.Sites.Single(b=>b.Kind=="yard").Id
        var before=ValleyStore.Encode(v);  // ↳ Initialisiert before mit ValleyStore.Encode(v)
        var first=v.PlanMaterials(id,true,0);  // ↳ Initialisiert first mit v.PlanMaterials(id,true,0)
        decimal unit=v.ShelfPrice("stoff.stein",1);  // ↳ Initialisiert unit mit v.ShelfPrice("stoff.stein",1)
        Check(first is {Covered:1,Steps:1}&&first.Cost==unit*2&&first.Draft==first.Cost,"Fundament");  // ↳ Prüft „Fundament“
        Check(v.PlanMaterials(id,false,32.01m).Lines.Length==0&&v.PlanMaterials(id,false,.001m).Lines.Length==0&&  // ↳ Prüft „ungültige Rücklagen und Bauziel“
            v.PlanMaterials(-1,false,0).Order.Length==0,"ungültige Rücklagen und Bauziel");  // ↳ Verknüpft die Teilausdrücke mit ==
        for(int cents=0;cents<=3200;cents++){  // ↳ Wiederholt den Schritt, solange cents<=3200
            decimal budget=cents/100m;  // ↳ Initialisiert budget mit cents/100m
            var p=v.PlanMaterials(id,false,32-budget);  // ↳ Initialisiert p mit v.PlanMaterials(id,false,32-budget)
            Check(p.Cost==66&&p.Draft<=budget&&p.Draft==p.Lines.Sum(r=>r.Proposed*r.UnitPrice)&&  // ↳ Prüft p.Cost==66&&p.Draft<=budget&&p…
                p.Lines.All(r=>r.Proposed<=r.Buy&&r.Proposed<=r.Shelf)&&  // ↳ Ruft p.Lines.All auf
                p.Lines.Single(r=>r.Key=="stoff.stein").Proposed==Math.Min(2,(int)(budget/unit)),"Rücklage "+budget);  // ↳ Verknüpft die Teilausdrücke mit ==
        }  // ↳ Ende von Zählschleife
        Check(before.SequenceEqual(ValleyStore.Encode(v)),"Vorschau verändert Welt");  // ↳ Prüft „Vorschau verändert Welt“
        var half=v.PlanMaterials(id,false,32-2*unit+.01m);  // ↳ Initialisiert half mit v.PlanMaterials(id,false,32-2*unit+.01m)
        Check(half.Covered==0&&half.Order.Single()==new BasketLine("stoff.stein",1),"ein Cent zu wenig");  // ↳ Prüft „ein Cent zu wenig“
        var guarded=v.QuoteForSite(id,half.Order,32-unit);  // ↳ Initialisiert guarded mit v.QuoteForSite(id,half.Order,32-unit)
        Check(guarded.Block==""&&v.QuoteForSite(id,half.Order,-1).Block!="","Rücklage am Schalter");  // ↳ Prüft „Rücklage am Schalter“
        v.F.Money=31.99m;  // ↳ Setzt v.F.Money auf 31.99m
        Check(!v.Checkout(guarded).Ok&&v.PendingPurchase==null&&v.F.Money==31.99m,"Rücklage erneut prüfen");  // ↳ Prüft „Rücklage erneut prüfen“
        v.F.Money=32;  // ↳ Setzt v.F.Money auf 32
        var draft=v.QuoteForSite(id,half.Order);  // ↳ Initialisiert draft mit v.QuoteForSite(id,half.Order)
        v.F.Money=unit-.01m;Check(!v.Checkout(draft).Ok&&v.PendingPurchase==null,"veraltete Bestätigung");  // ↳ Setzt v.F.Money auf unit-.01m
        v.F.Money=32;Accept(v.Checkout(draft));  // ↳ Setzt v.F.Money auf 32
        var pending=v.PlanMaterials(id,true,0);  // ↳ Initialisiert pending mit v.PlanMaterials(id,true,0)
        Check(pending.Order.Length==0&&pending.Lines.Single() is {Delivery:1,Buy:1},"Zulauf");  // ↳ Prüft „Zulauf“
        Accept(v.CollectGoods());Wait(v,()=>v.PendingPurchase?.OnBoard==1);  // ↳ Prüft den Erfolg von v.CollectGoods()
        v=Reload(v);Check(v.PlanMaterials(id,true,0).Lines.Single().Delivery==1,"unterwegs");  // ↳ Setzt v auf Reload(v)
        Drain(v);v=Reload(v);  // ↳ Ruft Drain mit v auf
        var rest=v.PlanMaterials(id,true,0);  // ↳ Initialisiert rest mit v.PlanMaterials(id,true,0)
        Check(rest.Lines.Single() is {Local:1,Buy:1,Proposed:1}&&rest.Draft==unit,"Teilmenge");  // ↳ Prüft „Teilmenge“
        Accept(v.Checkout(v.QuoteBasket(rest.Order)));Accept(v.CollectGoods());Drain(v);  // ↳ Prüft den Erfolg von v.Checkout(v.QuoteBasket(rest…
        var home=v.PlanMaterials(id,true,0);  // ↳ Initialisiert home mit v.PlanMaterials(id,true,0)
        Check(home.Lines.Single() is {Home:1,Local:1,Buy:0}&&home.Draft==0,"Hofbestand");  // ↳ Prüft „Hofbestand“
        Accept(v.MoveParts(v.QuoteTransfer(id,nextOnly:true),nextOnly:true));Drain(v);  // ↳ Prüft den Erfolg von v.MoveParts(v.QuoteTransfer(id…
        Accept(v.Assemble(id,false));Drain(v);v=Reload(v);  // ↳ Prüft den Erfolg von v.Assemble(id,false)
        Check(v.ConstructionPlan(v.By(id)!).Step==1&&v.F.Money==32-unit*2&&v.S.Retail!.List.Single()==new BasketLine("pea",1),"Montage und persönliche Liste");  // ↳ Prüft „Montage und persönliche Liste“
        Console.WriteLine("OK MATERIALPLAN · 3.201 Budgets, Centgrenze, Teilkauf, Hauslager, offene Fahrt, Laden und Montage");  // ↳ Gibt "OK MATERIALPLAN · 3.201 Budgets… aus
    }  // ↳ Ende von MaterialChecks
    static readonly HashSet<string> built=[];  // ↳ Baustoffe, die der Eigenbau gekauft, geliefert und vollständig verbaut hat.
    static void Make(string kind){  // ↳ Definiert die Aktion Make
        var v=Valley.Create(884);int capacity=v.Capacity;  // ↳ Initialisiert v mit Valley.Create(884)
        var plan=new Site(0,kind,new(0,3),0,0);  // ↳ Initialisiert plan mit ein neues Objekt vom Typ Site
        Accept(v.Stake(plan));v=Reload(v);  // ↳ Prüft den Erfolg von v.Stake(plan)
        var yard=v.S.Sites.Single(b=>b.Kind=="yard");int id=yard.Id;  // ↳ Initialisiert yard mit den eindeutigen Treffer aus v.S.Sites
        var c=v.ConstructionPlan(yard);  // ↳ Initialisiert c mit v.ConstructionPlan(yard)
        Check(c.Saving>0&&v.F.Money==32&&v.Capacity==capacity&&!v.Assemble(id).Ok,"Planung "+kind);  // ↳ Prüft c.Saving>0&&v.F.Money==32&&v…
        v.F.Money=500;  // ↳ Setzt v.F.Money auf 500
        var rows=v.ShoppingFor(id);var quote=v.QuoteForSite(id,rows);  // ↳ Initialisiert rows mit v.ShoppingFor(id)
        var budget=v.PlanMaterials(id,false,0);  // ↳ Initialisiert budget mit v.PlanMaterials(id,false,0)
        Check(budget.Covered==3&&budget.Draft==quote.Cost&&budget.Order.SequenceEqual(rows),"Gesamtbedarf "+kind);  // ↳ Prüft budget.Covered==3&&budget.Draft=…
        Check(quote.Cost==c.Materials&&rows.Length==c.Parts.Length,"Stückliste");  // ↳ Prüft „Stückliste“
        var counts=Valley.Library.Construction.Plans[kind].Counts;  // ↳ Menge je Baustoff über alle drei Bauphasen.
        Check(rows.Length==counts.Count&&rows.All(r=>counts.GetValueOrDefault(r.Key)==r.Units),"Stückliste nach Bauphasen "+kind);  // ↳ Jeder Baustoff steht mit seiner vollen Menge auf der Einkaufsliste.
        if(kind=="stand"){  // ↳ Führt den Zweig aus, wenn kind=="stand"
            Walk(v,v.Hall.Service);Accept(v.TakeCart(CartSize.Plattformwagen));  // ↳ Ruft Walk auf
            foreach(var l in rows){Accept(v.FetchItem(l.Key,l.Units));Drain(v);}  // ↳ Verarbeitet jedes l aus rows
            Walk(v,v.Hall.Checkout);Accept(v.PayAtTill(v.TillQuote(id)));  // ↳ Ruft Walk auf
        }else Accept(v.Checkout(quote));  // ↳ Ende von Bedingung kind=="stand"
        Check(!v.Assemble(id).Ok&&!v.CanRemoveSite(id).Ok&&!v.Checkout(quote).Ok,"Ware im Markt");  // ↳ Prüft „Ware im Markt“
        Accept(v.CollectGoods(repeat:false));Drain(v);v=Reload(v);  // ↳ Prüft den Erfolg von v.CollectGoods(repeat:false)
        if(v.PendingPurchase!=null){Accept(v.CollectGoods());Drain(v);v=Reload(v);}  // ↳ Führt den Zweig aus, wenn v.PendingPurchase!=null
        Check(v.ConstructionPlan(yard).Parts.All(p=>p.Staged==p.Need&&p.Home==0),"Lieferziel");  // ↳ Prüft „Lieferziel“
        Invalid(v,w=>w.S.Retail!.Works![id].Delivered[rows[0].Key]++);  // ↳ Ruft Invalid auf
        Accept(v.Assemble(id,false));Wait(v,()=>v.Player.Work>0);v=Reload(v);Drain(v);v=Reload(v);  // ↳ Prüft den Erfolg von v.Assemble(id,false)
        Check(v.ConstructionPlan(yard).Step==1,"Teilbau");  // ↳ Prüft „Teilbau“
        Accept(v.Assemble(id,false,true));Drain(v);  // ↳ Prüft den Erfolg von v.Assemble(id,false,true)
        var back=v.QuoteTransfer(id,true);Accept(v.MoveParts(back));Wait(v,()=>v.PendingPurchase?.OnBoard>0);  // ↳ Initialisiert back mit v.QuoteTransfer(id,true)
        v=Reload(v);v.Cancel();Drain(v);v=Reload(v);  // ↳ Setzt v auf Reload(v)
        if(v.PendingPurchase!=null){Accept(v.EndTransfer());Accept(v.MoveParts(v.QuoteTransfer(id,true)));Drain(v);}  // ↳ Führt den Zweig aus, wenn v.PendingPurchase!=null
        Check(v.ConstructionPlan(yard).Parts.All(p=>p.Home==p.Need&&p.Staged==0),"Rückweg");  // ↳ Prüft „Rückweg“
        Accept(v.MoveParts(v.QuoteTransfer(id)));Wait(v,()=>v.PendingPurchase?.OnBoard>0);v=Reload(v);Drain(v);  // ↳ Prüft den Erfolg von v.MoveParts(v.QuoteTransfer(id))
        Accept(v.Assemble(id));Drain(v);v=Reload(v);  // ↳ Prüft den Erfolg von v.Assemble(id)
        // A multi-day site acquires its building date on the final installation.
        int completed=v.F.Day==1?0:v.F.Day;  // ↳ Initialisiert completed mit je nach v.F.Day==1 entweder 0 oder v.F.Day
        Check(v.By(id)==plan with{Id=id,BuiltDay=completed}&&v.F.Money==500-c.Materials&&rows.All(r=>v.InStore(r.Key)==0)&&  // ↳ Prüft v.By(id)==plan with{Id=id…
            (kind!="shed"||v.Capacity==capacity+40),"Fertigstellung "+kind);  // ↳ Ergänzt die Argumente von Check
        built.UnionWith(rows.Select(r=>r.Key));  // ↳ Alle Baustoffe dieses Gebäudetyps sind gekauft, geliefert und verbaut.
        Proven.Mark(ContentProof.Centre,[..rows.Select(r=>r.Key)]);  // ↳ Meldet dieselben Baustoffe an Proven (BP-115.07), Settle im Gartencenter verlangt für jeden Eigenbau-Nachweis diesen Durchlauf.
    }  // ↳ Ende von Make
}  // ↳ Ende von HallTests
