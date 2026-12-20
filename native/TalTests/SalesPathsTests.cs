using Tal;  // ↳ Importiert Tal
using System.Diagnostics;  // ↳ Importiert System.Diagnostics
using System.Text.Json;  // ↳ Importiert System.Text.Json

public static partial class LogisticsTests  // ↳ Definiert die Klasse LogisticsTests
{  // ↳ Beginn von LogisticsTests
    static void ColdHintChecks(){  // ↳ Verfolgt dieselben drei Äpfel vom Haus über die Kühlzelle zu beiden Absatzwegen.
        var v=Valley.Create(263);v.F.Money=520;  // ↳ Legt einen Hof mit ausreichendem Ausbaukapital an.
        int cold=Build(v,new(4,3));Supply(v,"apple",3);  // ↳ Nutzt die regulär ausgebaute Kühlzelle und eine einheitliche Güte.
        var market=v.Offer(v.Market.Id,"apple",1,3)!;  // ↳ Merkt das ursprüngliche Marktangebot für die Gegenprobe.
        Check(market.Units==3&&v.NextStep().Detail.StartsWith("3 Stück liegen im Haus."),"Ausgangsbestand am Haus");  // ↳ Der Hinweis stimmt mit der Abholung überein.
        Yes(v.Send(v.PlanFreight(new(0,cold,3))));  // ↳ Reserviert alle drei Stück für den Transport.
        Check(v.FreeForSale("apple",1)==0&&v.ColdSaleHint()==null,"Reservierung doppelt angeboten");  // ↳ Vor dem Laden ist keine zweite Zusage möglich.
        Until(v,()=>v.Trip!.Loaded);v=Reload(v);  // ↳ Lädt den Hof mit Ware auf dem Weg.
        Check(v.FreeForSale("apple",1)==0&&v.ColdSaleHint()==null,"Ladung doppelt angeboten");  // ↳ Auch die laufende Fahrt zählt an keinem der beiden Orte.
        Until(v,()=>!v.Busy);v=Reload(v);  // ↳ Prüft die neue Lagerzuordnung nach Ankunft und Laden.
        var before=ValleyStore.Encode(v);var hint=v.NextStep();  // ↳ Der Erstverkauf bleibt eine reine Auskunft.
        Check(hint is {Stage:StartStage.Stock,Tool:"freight",Units:3}&&hint.Site==cold&&v.FindLot(hint.SaleLot)?.Store==cold,"Kühlcharge im Einstieg");  // ↳ Der Einstieg verweist auf den tatsächlichen Lagerort.
        var ask=v.ColdShipment(hint)!;var study=v.CompareSales(ask);  // ↳ Verwendet dieselbe Vorschau wie die Schaltfläche im Handel.
        Check(ask.Source==cold&&ask.Lot==hint.SaleLot&&ask.Limit==3&&study.Options.Count>0&&  // ↳ Der Vergleich ist auf diese Charge beschränkt.
            study.Options.All(o=>o.Delivery!=null&&o.Stock.All(id=>id==ask.Lot))&&before.SequenceEqual(ValleyStore.Encode(v)),"Vorschau oder Fernverkauf");  // ↳ Kein Marktweg und keine automatische Buchung.
        Check(v.Offer(v.Market.Id,"apple",1,3)==null&&!v.Ship(market).Ok,"Markt holt in der Kühlzelle ab");  // ↳ Auch das alte Angebot ist jetzt ungültig.
        var day=Reload(v);day.F.Stats["sold"]=Valley.SeasonedSales;  // ↳ Schaltet für die Gegenprobe nur den Tageshinweis frei.
        Check(day.ColdShipment(day.NextStep())==ask,"Abweichende Lagerwahl im Tageshinweis");  // ↳ Beide Hinweise wählen dieselbe Charge.
        Supply(day,"apple",2);  // ↳ Neben den drei gekühlten Äpfeln liegen zwei gleicher Güte im Haus.
        Check(day.NextStep().Detail.StartsWith("2 Stück liegen zum Verkauf bereit.")&&day.Offer(day.Market.Id,"apple",1,5)?.Units==2,"Mischbestand im Handel");  // ↳ Höchstens zwei Stück können zum Markt.
        var route=study.Options.First();var poor=Reload(v);  // ↳ Prüft dasselbe Angebot bei veränderten Käuferbudgets.
        foreach(var buyer in poor.Buyers)buyer.Wallet=0;  // ↳ Keine Haustür kann noch ein Stück bezahlen.
        var none=poor.CompareSales(ask);  // ↳ Die leere Vorschau muss den tatsächlichen Ablehnungsgrund liefern.
        Check(!poor.TakeSale(route).Ok&&none.Options.Count==0&&none.Note.Contains("bezahlen")&&poor.Trip==null,"Kaufkraft vor Freigabe");  // ↳ Eine veraltete Zusage löst keine Fahrt aus.
        Send(poor,ask with{Target=0});  // ↳ Prüft die angebotene Alternative über die echte Rückfahrt ins Haus.
        Check(poor.ColdShipment(hint)==null&&poor.FreeForSale("apple",1)==3&&poor.Offer(poor.Market.Id,"apple",1,3)==null,"Umlagern füllt keine Käuferkasse");  // ↳ Der Lagerort genügt erst bei vorhandener Kaufkraft.
        var backed=Reload(v);Send(backed,ask with{Target=0});  // ↳ Wiederholt die Hausfahrt mit dem ursprünglichen Käuferbudget.
        Check(backed.ColdShipment(hint)==null&&backed.Offer(backed.Market.Id,"apple",1,3)?.Units==3,"Hausweg nach Umlagerung");  // ↳ Der alte Kühlhinweis erlischt und alle drei Stücke sind am Markt verkäuflich.
        var busy=Reload(v);Yes(busy.Order("walk",new(1,1)));  // ↳ Die vorgesehene Transportperson übernimmt einen anderen Auftrag.
        Check(!busy.TakeSale(route).Ok&&busy.Trip==null,"Transportperson inzwischen belegt");  // ↳ Die Freigabe lässt den anderen Auftrag bestehen.
        var expired=Reload(v);int index=expired.S.Lots.FindIndex(l=>l.Id==ask.Lot);  // ↳ Verändert isoliert die Frist bei gleichem Tag und gleicher Uhrzeit.
        expired.S.Lots[index]=expired.S.Lots[index] with{Until=expired.F.Day-1};  // ↳ Simuliert eine abgelaufene Charge ohne einen Tageswechsel als zweite Sperre.
        Check(expired.ColdShipment(hint)==null&&!expired.TakeSale(route).Ok,"Ablauf vor Freigabe");  // ↳ Auch das zuvor gültige Angebot wird erneut geprüft.
        var held=Reload(v);Yes(held.CommitReview(held.PlanReview(ask.Lot,3)));  // ↳ Sperrt den Kühlbestand über die reguläre Warenprüfung.
        Check(held.ColdSaleHint()==null&&!held.TakeSale(route).Ok,"Gesperrte Kühlware im Angebot");  // ↳ Eine gesperrte Charge erreicht weder Vergleich noch Verkauf.
        decimal balance=v.F.Money;Work(v,v.TakeSale(route));  // ↳ Liefert erst nach ausdrücklicher Bestätigung aus der Kühlzelle.
        Check(v.Stock==3-route.Count&&v.F.Money==balance+route.Value,"Menge und Erlös der Dorfübergabe");  // ↳ Menge und Zahlung entsprechen genau dem geprüften Angebot.
        Console.WriteLine("OK KÜHLHINWEIS · Haus, Kühlzelle, Ladung, Sperre und Mischbestand nach Laden · Freigabe, Dorfübergabe und Rückfahrt");  // ↳ Meldet den Nachweis erst nach beiden realen Transporten.
    }  // ↳ Ende der Lagerortprobe.
    static void SalesPaths(){  // ↳ Definiert die Aktion SalesPaths
        ColdHintChecks();  // ↳ Prüft vor dem allgemeinen Vergleich den Weg aus den Verkaufshinweisen.
        var v=Valley.Create(263);v.F.Money=520;  // ↳ Initialisiert v mit Valley.Create(263)
        Yes(v.Build("stand",new(0,5)));  // ↳ Ruft Yes auf
        var stall=v.At(new(0,5))!;  // ↳ Initialisiert stall mit v.At(new(0,5))!
        int cold=Build(v,new(4,3));  // ↳ Initialisiert cold mit Build(v,new(4,3))
        var manual=new Shipment(0,Valley.Village,6);  // ↳ Initialisiert manual mit ein neues Objekt vom Typ Shipment
        Check(v.CompareSales(manual).Options.Count==0&&v.CompareSales(manual with{Limit=7}).Options.Count==0,  // ↳ Prüft „Leerer oder zu großer Vergleich“
            "Leerer oder zu großer Vergleich");  // ↳ Übergibt "Leerer oder zu großer Vergleich"
        int first=Supply(v,"apple",6),second=Supply(v,"apple",2);  // ↳ Legt first, second vom Typ int an
        var saved=ValleyStore.Encode(v);  // ↳ Initialisiert saved mit ValleyStore.Encode(v)
        var proposal=manual with{Lot=first};  // ↳ Initialisiert proposal mit eine Kopie von manual mit angepassten Werten
        var list=v.CompareSales(proposal);  // ↳ Initialisiert list mit v.CompareSales(proposal)
        bool Door(SalePath o)=>o.Delivery!=null;  // ↳ Definiert die lokale Funktion Door
        Check(list.Options.Any(Door)&&list.Options.Count(t=>!Door(t))==2,"Markt und eigener Stand im Vergleich");  // ↳ Prüft „Markt und eigener Stand im Vergleich“
        Check(list.Options.All(t=>t.Stock.All(i=>i==first)&&t.Count<=6&&t.Value>0),"Falsche Ware in Vergleich");  // ↳ Prüft „Falsche Ware in Vergleich“
        Check(v.CompareSales(manual with{Lot=second}).Options.All(Door),"Verkauf einer älteren statt gewählter Charge");  // ↳ Prüft „Verkauf einer älteren statt gewählter Charge“
        Check(v.CompareSales(proposal with{Mask=0}).Options.Count==0&&v.CompareSales(proposal with{Target=cold}).Options.Count==0,"Verbotene Auswahl");  // ↳ Prüft „Verbotene Auswahl“
        var small=v.CompareSales(proposal with{Mask=3});  // ↳ Initialisiert small mit v.CompareSales(proposal with{Mask=3})
        Check(small.Options.Count>0&&small.Options.All(o=>Door(o)&&o.Buyers.All(id=>id is 2 or 3)),"Zielwahl");  // ↳ Prüft „Zielwahl“
        var cash=list.Select(PathPriority.Revenue,1440,1);  // ↳ Initialisiert cash mit list.Select(PathPriority.Revenue,1440,1)
        var shortWay=list.Select(PathPriority.Distance,1440,1);  // ↳ Initialisiert shortWay mit list.Select(PathPriority.Distance,1440,1)
        var fast=list.Select(PathPriority.Deadline,1440,1);  // ↳ Initialisiert fast mit list.Select(PathPriority.Deadline,1440,1)
        Check(fast.First().Budget==list.Options.Min(o=>o.Budget)&&shortWay.First().Metres==list.Options.Min(o=>o.Metres)&&  // ↳ Prüft „Vergleichssortierung“
            cash.First().Value==list.Options.Max(o=>o.Value),"Vergleichssortierung");  // ↳ Verknüpft die Teilausdrücke mit ==
        int window=fast.First().Required;  // ↳ Initialisiert window mit fast.First().Required
        Check(fast.Length>1&&list.Select(PathPriority.Expiry,window-1,1).Length==0&&  // ↳ Prüft „Zeit- oder Mengenbudget“
            list.Select(PathPriority.Revenue,window,1).Length>0&&  // ↳ Verknüpft die Teilausdrücke mit >
            list.Select(PathPriority.Revenue,1440,6).All(o=>o.Count==6),"Zeit- oder Mengenbudget");  // ↳ Ruft All mit o=>o.Count==6 auf
        var relax=list.Adapt(window-1,1);  // ↳ Initialisiert relax mit list.Adapt(window-1,1)
        var max=list.Options.Max(x=>x.Count);  // ↳ Initialisiert max mit list.Options.Max(x=>x.Count)
        Check(relax is {FewerUnits:null}&&relax.MoreTime==window&&list.Adapt(window,1)==null&&  // ↳ Prüft „Vorgeschlagene Grenzen“
            list.Adapt(1440,max+1)?.FewerUnits==max,"Vorgeschlagene Grenzen");  // ↳ Verknüpft die Teilausdrücke mit ==
        var exactly=list.Select(PathPriority.Revenue,1440,1,cash[0]);  // ↳ Initialisiert exactly mit list.Select(PathPriority.Revenue,1440,1…
        Check(exactly.All(o=>o.Stock.Order().SequenceEqual(cash[0].Stock.Order()))&&exactly.Contains(cash[0])&&  // ↳ Prüft „Identische Ladung“
            list.Select(PathPriority.Expiry,1440,1,cash[0] with{Stock=[second]}).Length==0,"Identische Ladung");  // ↳ Verknüpft die Teilausdrücke mit ==
        Check(saved.SequenceEqual(ValleyStore.Encode(v)),"Vergleich hat gebucht");  // ↳ Prüft „Vergleich hat gebucht“
        foreach(var option in list.Options){  // ↳ Verarbeitet jedes option aus list.Options
            var w=ValleyStore.Decode(saved);  // ↳ Initialisiert w mit ValleyStore.Decode(saved)
            decimal start=w.F.Money;  // ↳ Initialisiert start mit w.F.Money
            Check(!w.TakeSale(option with{Stock=[second]}).Ok,"Falsche Charge angenommen");  // ↳ Prüft „Falsche Charge angenommen“
            Yes(w.TakeSale(option));  // ↳ Ruft Yes mit w.TakeSale(option) auf
            Check(!w.TakeSale(option).Ok&&w.F.Money==start,"Doppelstart oder vorzeitige Zahlung");  // ↳ Prüft „Doppelstart oder vorzeitige Zahlung“
            w=Reload(w);Until(w,()=>!w.Busy);  // ↳ Setzt w auf Reload(w)
            Check(w.F.Money==start+option.Value&&w.Stock==8-option.Count&&w.FindLot(second)?.N==2,"Angebot und Übergabe");  // ↳ Prüft „Angebot und Übergabe“
            if(option.CounterSale is {} counter)Check(counter.Stall==w.Market.Id||counter.Stall==stall.Id,"Standortbezug");  // ↳ Prüft „Standortbezug“, falls option.CounterSale is {} counter
        }  // ↳ Ende von Schleife über list.Options
        var stale=Reload(v);stale.Advance(.1);  // ↳ Initialisiert stale mit Reload(v)
        Check(list.Options.All(o=>!stale.TakeSale(o).Ok),"Alte Zusage");  // ↳ Prüft „Alte Zusage“
        var tight=v.PlanFreight(proposal);  // ↳ Initialisiert tight mit v.PlanFreight(proposal)
        v.F.Minutes=1440-tight.Minutes-.11;  // ↳ Setzt v.F.Minutes auf 1440-tight.Minutes-.11
        Check(!v.PlanFreight(proposal).CanStart,"Zu knapp vor der letzten Übergabe");  // ↳ Prüft „Zu knapp vor der letzten Übergabe“
        v.F.Minutes=1440-tight.Budget-.01;  // ↳ Setzt v.F.Minutes auf 1440-tight.Budget-.01
        var safe=v.PlanFreight(proposal);  // ↳ Initialisiert safe mit v.PlanFreight(proposal)
        int lastDay=v.F.Day;  // ↳ Initialisiert lastDay mit v.F.Day
        Work(v,v.Send(safe));  // ↳ Ruft Work auf
        Check(v.F.Day==lastDay&&v.S.Flow!.Turnover==tight.Value,"Mit Reserve vor Tagesende");  // ↳ Prüft „Mit Reserve vor Tagesende“
        v=ValleyStore.Decode(saved);  // ↳ Setzt v auf ValleyStore.Decode(saved)
        v.F.Minutes=1439.95;  // ↳ Setzt v.F.Minutes auf 1439.95
        Check(v.CompareSales(proposal).Options.Count==0,"Zu späte Runde");  // ↳ Prüft „Zu späte Runde“
        v=ValleyStore.Decode(saved);Send(v,new(0,cold,3,Lot:first));  // ↳ Setzt v auf ValleyStore.Decode(saved)
        var relocated=v.CompareSales(new(cold,Valley.Village,3,Lot:first));  // ↳ Initialisiert relocated mit v.CompareSales(new(cold,Valley.Village,3…
        Check(relocated.Options.Count==0,"Unbekannte Charge nach Teilung");  // ↳ Prüft „Unbekannte Charge nach Teilung“
        var refrigerated=v.CompareSales(new(cold,Valley.Village,3));  // ↳ Initialisiert refrigerated mit v.CompareSales(new(cold,Valley.Village,3))
        Check(refrigerated.Options.Count>0&&refrigerated.Options.All(Door),"Marktverkauf direkt aus Kühlraum");  // ↳ Prüft „Marktverkauf direkt aus Kühlraum“
        Yes(v.Hire());Yes(v.Finish());for(int c=0;c<3;c++)Supply(v,"carp");Yes(v.Finish());Yes(v.Hire());  // ↳ Ruft Yes mit v.Hire() auf
        var help=manual with{Staff=true};  // ↳ Initialisiert help mit eine Kopie von manual mit angepassten Werten
        var urgent=v.CompareSales(help).Select(PathPriority.Expiry,1440,1);  // ↳ Initialisiert urgent mit v.CompareSales(help).Select(PathPriority…
        Check(urgent[0].Due==3&&urgent.All(t=>t.Staff&&Door(t)),"Fälligkeit und Personal");  // ↳ Prüft „Fälligkeit und Personal“
        Yes(v.SaveRoute(urgent[0].Delivery!.Options,3));  // ↳ Ruft Yes auf
        Work(v,v.TakeSale(urgent[0]));  // ↳ Ruft Work auf
        Check(v.S.Trips==1&&v.RouteBook.Single().Completed==1&&v.RouteBook.Single().Revenue==urgent[0].Value,"Eingetragene Runde");  // ↳ Prüft „Eingetragene Runde“
        Console.WriteLine($"OK Absatzwege · {cash.Length} Angebote einzeln nachgeladen und ausgeführt · {cash.First().Value:F2} EUR Höchsterlös · {window} Min. kürzeste Zeit · Mengen, Markt, Stand, Charge, erteilte Ziele und bezahlte Hilfe");  // ↳ Gibt $"OK Absatzwege · {cash.Length}… aus
    }  // ↳ Ende von SalesPaths

    // Matched initial stock, location and wallets. Follow each objective on
    // a separate copy, measuring projected times against the actual handover.
    public static void PathWindow(int start,int worlds,int years){  // ↳ Definiert die Aktion PathWindow
        if(start<0||worlds<1||years is <1 or >100)throw new ArgumentOutOfRangeException();  // ↳ Lehnt die Eingabe mit ArgumentOutOfRangeException ab, falls start<0||worlds<1||years is <1 or >100
        for(int index=start;index<start+worlds;index++){  // ↳ Wiederholt den Schritt, solange index<start+worlds
            uint seed=unchecked(263u+2654435761u*(uint)index);  // ↳ Initialisiert seed mit unchecked(263u+2654435761u*(uint)index)
            var farm=Valley.Create(seed);farm.F.Money=300;  // ↳ Initialisiert farm mit Valley.Create(seed)
            var rand=new Random(1923+index);  // ↳ Initialisiert rand mit ein neues Objekt vom Typ Random
            for(int i=0;i<400;i++){  // ↳ Wiederholt den Schritt, solange i<400
                if(farm.Build("stand",new(rand.Next(-10,9),rand.Next(-10,9)),rand.Next(4)).Ok)break;  // ↳ Verlässt den aktuellen Fall oder die Schleife, falls farm.Build("stand",new(rand.Next(-10,9)…
            }  // ↳ Ende von Zählschleife
            Check(farm.S.Sites.Any(x=>x.Owner==0&&x.Kind=="stand"),"Hofstand fehlt");  // ↳ Prüft „Hofstand fehlt“
            var baseline=ValleyStore.Encode(farm);  // ↳ Initialisiert baseline mit ValleyStore.Encode(farm)
            foreach(var order in Enum.GetValues<PathPriority>()){  // ↳ Verarbeitet jedes order aus Enum.GetValues<PathPriority>()
                var v=ValleyStore.Decode(baseline);  // ↳ Initialisiert v mit ValleyStore.Decode(baseline)
                int received=0,cases=0,loads=0,urgent=0,none=0,market=0,stand=0,doors=0,miss=0,peak=0,cap=0;  // ↳ Legt received, cases, loads, urgent, none, market, stand, doors, miss, peak, cap vom Typ int an
                double error=0,worstLength=0,moving=0;  // ↳ Legt error, worstLength, moving vom Typ double an
                decimal opening=v.F.Money;  // ↳ Initialisiert opening mit v.F.Money
                var measurements=new List<double>();  // ↳ Initialisiert measurements mit ein neues Objekt vom Typ List<double>
                for(int day=1;day<=56*years;day++){  // ↳ Wiederholt den Schritt, solange day<=56*years
                    string[] sequence=["carp","egg","apple","radish","carp","tomato","berry"];  // ↳ Initialisiert sequence mit ["carp","egg","apple","radish","carp"…
                    int n=Math.Min(2+(day*7+index)%5,v.F.Free(true));  // ↳ Initialisiert n mit den kleineren Wert aus (2+(day*7+index)%5,v.F.Free(true))
                    if(n>0){var kind=sequence[(day-1)%7];if(kind=="apple")Supply(v,kind,n);else for(int i=0;i<n;i++)Supply(v,kind);received+=n;}  // ↳ Führt den Zweig aus, wenn n>0
                    var oldest=v.S.Lots.OrderBy(l=>l.Until).ThenBy(l=>l.Id).FirstOrDefault();  // ↳ Initialisiert oldest mit den ersten Treffer oder den Standardwert aus v.S.Lots.OrderBy(l=>l…
                    var query=new Shipment(0,-1,6,Lot:day%2!=0?oldest?.Id??0:0);  // ↳ Initialisiert query mit ein neues Objekt vom Typ Shipment
                    int budget=(day%5) switch{1=>30,2=>45,3=>60,4=>90,_=>120};  // ↳ Initialisiert budget mit den passenden Fall für (day%5)
                    var snap=ValleyStore.Encode(v);  // ↳ Initialisiert snap mit ValleyStore.Encode(v)
                    long begin=Stopwatch.GetTimestamp();  // ↳ Initialisiert begin mit Stopwatch.GetTimestamp()
                    var study=v.CompareSales(query);  // ↳ Initialisiert study mit v.CompareSales(query)
                    var options=study.Select(order,budget,1);  // ↳ Initialisiert options mit study.Select(order,budget,1)
                    measurements.Add(Stopwatch.GetElapsedTime(begin).TotalMilliseconds);  // ↳ Ergänzt Stopwatch.GetElapsedTime(begin)… in measurements
                    cases+=study.Options.Count;peak=Math.Max(peak,study.Options.Count);  // ↳ Ergänzt cases um study.Options.Count
                    if(options.Length<study.Options.Count)cap++;  // ↳ Erhöht cap um eins, falls options.Length<study.Options.Count
                    Check(snap.SequenceEqual(ValleyStore.Encode(v)),"Veränderte Vorschau");  // ↳ Prüft „Veränderte Vorschau“
                    if(options.Length!=0){  // ↳ Führt den Zweig aus, wenn options.Length!=0
                        var sale=options[0];  // ↳ Initialisiert sale mit options[0]
                        if(sale.Delivery!=null)doors++;  // ↳ Erhöht doors um eins, falls sale.Delivery!=null
                        else if(sale.CounterSale!.Stall==v.Market.Id)market++;else stand++;  // ↳ Sonst gilt die Bedingung sale.CounterSale!.Stall==v.Market.Id
                        int held=v.Stock;  // ↳ Initialisiert held mit v.Stock
                        double metres=v.Player.Metres;  // ↳ Initialisiert metres mit v.Player.Metres
                        decimal cash=v.F.Money;  // ↳ Initialisiert cash mit v.F.Money
                        Yes(v.TakeSale(sale));  // ↳ Ruft Yes mit v.TakeSale(sale) auf
                        if(day%3==0){v=Reload(v);loads++;}  // ↳ Führt den Zweig aus, wenn day%3==0
                        Until(v,()=>!v.Busy);  // ↳ Ruft Until auf
                        Check(v.F.Day==day&&v.F.Money==cash+sale.Value&&held==v.Stock+sale.Count,"Übergabe weicht ab");  // ↳ Prüft „Übergabe weicht ab“
                        double duration=v.F.Minutes-sale.Start;  // ↳ Initialisiert duration mit v.F.Minutes-sale.Start
                        error=Math.Max(error,Math.Abs(duration-sale.Minutes));  // ↳ Setzt error auf den größeren Wert aus (error,Math.Abs(duration-sale.Minutes))
                        worstLength=Math.Max(worstLength,Math.Abs(v.Player.Metres-metres-sale.Metres));  // ↳ Setzt worstLength auf den größeren Wert aus (worstLength,Math.Abs(v.Player…
                        if(duration>budget+.000001)miss++;  // ↳ Erhöht miss um eins, falls duration>budget+.000001
                        Check(duration<=sale.Budget+.00001,"Zeitreserve unterschritten");  // ↳ Prüft „Zeitreserve unterschritten“
                        moving+=duration;urgent+=sale.Due;  // ↳ Ergänzt moving um duration
                    }else none++;  // ↳ Ende von Bedingung options.Length!=0
                    Yes(v.Finish());  // ↳ Ruft Yes mit v.Finish() auf
                    var flow=v.S.Flow;  // ↳ Initialisiert flow mit v.S.Flow
                    Check(received==v.Stock+v.S.Spoiled+(flow?.Sales??0)&&v.F.Money==opening+(flow?.Turnover??0),"Umläufe");  // ↳ Prüft „Umläufe“
                }  // ↳ Ende von Zählschleife
                measurements.Sort();  // ↳ Ruft measurements.Sort auf
                double Percentile(double p)=>Math.Round(measurements[(int)Math.Ceiling(p*measurements.Count)-1],3);  // ↳ Definiert die lokale Funktion Percentile
                var log=v.S.Flow!;  // ↳ Initialisiert log mit v.S.Flow!
                Console.WriteLine(JsonSerializer.Serialize(new{  // ↳ Gibt JsonSerializer.Serialize(new{… aus
                    index,seed,years,order=order.ToString(),received,log.Sales,log.Lost,stock=v.Stock,  // ↳ Ergänzt die Argumente von JsonSerializer.Serialize
                    log.Turnover,opening,end=v.F.Money,loads,urgent,market,stand,doors,none,miss,cap,cases,peak,  // ↳ Ergänzt die Argumente von JsonSerializer.Serialize
                    minutes=Math.Round(moving,2),metres=Math.Round(v.Player.Metres,2),error=Math.Round(error,4),  // ↳ Ergänzt die Argumente von JsonSerializer.Serialize
                    worstLength=Math.Round(worstLength,6),p50ms=Percentile(.50),p95ms=Percentile(.95),p99ms=Percentile(.99)  // ↳ Ergänzt die Argumente von JsonSerializer.Serialize
                }));  // ↳ Ende von Schleife über Enum.GetValues<PathPriority>…
            }  // ↳ Ende von Schleife über Enum.GetValues<PathPriority>…
        }  // ↳ Ende von Zählschleife
    }  // ↳ Ende von PathWindow
}  // ↳ Ende von LogisticsTests
