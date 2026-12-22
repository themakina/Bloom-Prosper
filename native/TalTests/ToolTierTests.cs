using static Tal.FarmFixtures;  // ↳ Verwendet die gemeinsamen Hofproben für Spielstände.
using Bloom;  // ↳ Importiert Bloom
using Tal;  // ↳ Importiert Tal

// BP-023.10 · Mehrere Werkzeuge je Handgriff. Je Arbeit wirkt das schnellste abgeholte Werkzeug, ein zweites addiert nichts.
// Die Probe kauft jede eingebettete Werkzeugkarte und belegt damit die Stufe „Getestet“ im Katalog (BloomContent.Configure).
// Kurzlauf: dotnet native/TalTests/bin/Release/net11.0/Tal.Tests.dll --werkzeugstufen
static class ToolTierTests  // ↳ Bündelt die Proben der Werkzeugstufen.
{  // ↳ Beginn von ToolTierTests
    static void Check(bool ok,string detail){if(!ok)throw new InvalidOperationException("Werkzeugstufen · "+detail);}  // ↳ Meldet jede Abweichung mit dem Namen dieser Probe.
    static void Accept(Result r)=>Check(r.Ok,r.Message);  // ↳ Verlangt einen erfolgreichen Spielschritt.
    static void Until(Valley v,Func<bool> done,string what){  // ↳ Lässt die Zeit in kleinen Schritten laufen, bis die Bedingung gilt.
        for(int i=0;i<40000&&!done();i++)v.Advance(.05);  // ↳ Dieselbe Obergrenze wie in der Personalprobe.
        Check(done(),what+" · "+v.Message);  // ↳ Nennt den hängenden Schritt mit der letzten Hofmeldung.
    }  // ↳ Ende von Until
    static void Drain(Valley v)=>Until(v,()=>!v.Busy&&v.Player.Next==null,"Auftrag hängt");  // ↳ Wartet, bis die Hofperson alle Wege beendet hat.
    static ContentCard[] Cards=>Valley.Library.Cards.Values.Where(c=>c.Implement!=null).OrderBy(c=>c.Id,StringComparer.Ordinal).ToArray();  // ↳ Alle eingebetteten Werkzeugkarten in fester Reihenfolge.
    static ContentCard? Fastest(string action,IReadOnlySet<string> owned)=>  // ↳ Erwartung ohne ToolsFor: Unter den vorhandenen Werkzeugen gewinnt das höchste Tempo.
        Cards.Where(c=>c.Implement!.Action==action&&owned.Contains(c.Id)).MaxBy(c=>c.Implement!.Percent);  // ↳ Ohne Werkzeug für die Arbeit bleibt das Ergebnis leer.
    static double Bonus(Valley v,TaskOrder job)=>v.Rate(v.Player,job)/Valley.WorkSpeed(job,v.S.Body)-1;  // ↳ Trennt den Werkzeugbonus von der körperlichen Verfassung.
    static readonly string[] Upgraded=["hoe","pick","sow","weed","harvest","feed","plant","mount","water","prune","uproot","mow","cross","save_seed","nurse"];  // ↳ Die fünfzehn Handgriffe mit zweiter Stufe seit BP-023.10, neue Handgriffe dürfen mit einem Werkzeug beginnen.

    static string[] Catalog(){  // ↳ Prüft Stufenliste, Grundwerkzeug und Fachmarktregal je Handgriff.
        var actions=Cards.Select(c=>c.Implement!.Action).Distinct().Order(StringComparer.Ordinal).ToArray();  // ↳ Alle Handgriffe mit mindestens einem Werkzeug.
        var hall=new MarketHall(0);  // ↳ Baut die Halle mit dem eingebetteten Regalplan.
        foreach(string a in actions){  // ↳ Prüft jeden Handgriff einzeln.
            var tiers=Valley.ToolsFor(a);  // ↳ Die Stufen stehen schnellstes Werkzeug zuerst.
            Check(tiers.Count==Cards.Count(c=>c.Implement!.Action==a)&&(tiers.Count>=2||!Upgraded.Contains(a)),a+" · Stufenliste");  // ↳ Die Liste enthält jede Karte des Handgriffs, die fünfzehn Arbeiten aus BP-023.10 haben mindestens zwei Stufen.
            Check(tiers.Zip(tiers.Skip(1)).All(p=>p.First.Implement!.Percent>p.Second.Implement!.Percent&&  // ↳ Jede bessere Stufe arbeitet schneller als die nächstlangsamere …
                p.First.Implement!.Price>p.Second.Implement!.Price),a+" · schneller kostet mehr");  // ↳ … und kostet mehr, sonst wäre die langsamere Stufe wertlos.
            Check(Valley.ToolsByWork.Value[a]==tiers[^1],a+" · Grundwerkzeug");  // ↳ Das Grundwerkzeug je Handgriff ist die langsamste Stufe.
            Check(tiers.All(c=>Valley.RangeGoods.TryGetValue(c.Id,out var item)&&item.Kind==SupplyKind.Werkzeuge&&item.Shelf==1&&  // ↳ Jede Stufe steht genau einmal im Werkzeugregal …
                hall.Bays.Count(b=>b.Product==c.Id)==1),a+" · Regal im Fachmarkt");  // ↳ … und hat einen eigenen Regalplatz in der Halle.
        }  // ↳ Ende der Handgriffe.
        Check(Valley.ToolsFor("hoe").Select(c=>c.Id).SequenceEqual(["werk.edelspaten","werk.spaten","werk.sauzahn","werk.rolle"])&&  // ↳ Boden lockern hat vier Stufen, Sauzahn und Rollkultivator liegen unter dem Grabespaten …
            Valley.ToolsFor("nurse").Select(c=>c.Id).SequenceEqual(["werk.kopflupe","werk.schere","werk.pinzette"]),"Stufen aus dem Katalog");  // ↳ … und die Bypass-Schere zwischen Pinzette und Kopflupe.
        Check(Upgraded.All(actions.Contains)&&Valley.ToolsByWork.Value.Count==actions.Length&&Valley.ToolsFor("walk").Count==0,"Handgriffe ohne Werkzeug");  // ↳ Wege und andere Arbeiten bekommen keine Stufenliste.
        return actions;  // ↳ Gibt die geprüften Handgriffe an die Kaufproben weiter.
    }  // ↳ Ende von Catalog

    // Kauft je Runde eine Stufe jedes Handgriffs, bezahlt, lädt, holt ab und lädt erneut wie im Spiel.
    static Valley Rounds(uint seed,string[] actions,bool slowFirst,out decimal spent){  // ↳ Kauft alle Stufen in der gewählten Reihenfolge.
        var v=Valley.Create(seed);v.F.Money=2000m;spent=0;  // ↳ Genug Geld für alle Werkzeuge beider Stufen.
        var at=new Cell(0,0);  // ↳ Die Arbeitsrate hängt nicht vom Ort ab, eine feste Zelle genügt.
        int depth=actions.Max(a=>Valley.ToolsFor(a).Count);  // ↳ Anzahl der Stufen des längsten Handgriffs.
        HashSet<string> owned=[];  // ↳ Bereits abgeholte Werkzeugkarten.
        for(int k=0;k<depth;k++){  // ↳ Eine Einkaufsrunde je Stufe.
            var basket=actions.Select(a=>Valley.ToolsFor(a)).Where(t=>t.Count>k)  // ↳ Je Handgriff genau ein neues Werkzeug …
                .Select(t=>new BasketLine(t[slowFirst?t.Count-1-k:k].Id,1)).ToArray();  // ↳ … von der langsamsten oder von der schnellsten Stufe aus.
            var offer=v.QuoteBasket(basket);decimal cash=v.F.Money;  // ↳ Die Vorschau bucht noch nichts.
            Check(offer.Block==""&&offer.Cost==basket.Sum(l=>Valley.Library.Cards[l.Key].Implement!.Price)&&  // ↳ Die Kasse verlangt den Katalogpreis jeder Stufe …
                basket.All(l=>v.ListPrice(l.Key,1)==Valley.Library.Cards[l.Key].Implement!.Price),"Preis der Runde "+(k+1)+" "+offer.Block);  // ↳ … auch im Listenpreis des Fachmarkts.
            Accept(v.Checkout(offer));v=Reload(v);spent+=offer.Cost;  // ↳ Bezahlt und lädt die Bestellung vor der Abholung.
            Check(v.F.Money==cash-offer.Cost&&actions.All(a=>v.WorkTool(new(a,at))?.Id==Fastest(a,owned)?.Id),"Wirkung vor der Abholung");  // ↳ Bezahlt, aber noch nicht am Hof, ändert kein Tempo.
            Accept(v.CollectGoods());Drain(v);v=Reload(v);  // ↳ Holt die Werkzeuge ab und lädt den Hof erneut.
            owned.UnionWith(basket.Select(l=>l.Key));  // ↳ Merkt die abgeholten Karten.
            foreach(string a in actions){  // ↳ Prüft jede Arbeit nach dem Wareneingang.
                var job=new TaskOrder(a,at);var best=Fastest(a,owned)!;  // ↳ Erwartet das schnellste vorhandene Werkzeug.
                Check(v.WorkTool(job)?.Id==best.Id&&Math.Abs(Bonus(v,job)-best.Implement!.Percent*.01)<1e-8,a+" · Runde "+(k+1));  // ↳ Nur das schnellste Werkzeug zählt, die Boni addieren sich nicht.
            }  // ↳ Ende der Arbeitsraten.
        }  // ↳ Ende der Einkaufsrunden.
        decimal before=v.F.Money;  // ↳ Ein abgelehnter Kauf darf nichts buchen.
        Check(Cards.All(c=>v.InStore(c.Id)==1&&!v.Checkout(v.QuoteBasket([new(c.Id,1)])).Ok)&&v.F.Money==before,"Jedes Werkzeug einmal");  // ↳ Jede Karte liegt einmal am Hof, ein zweiter Kauf bleibt gesperrt.
        return v;  // ↳ Gibt den voll ausgestatteten Hof weiter.
    }  // ↳ Ende von Rounds

    // Die Aushilfe nutzt das schnellste Werkzeug, solange die Hofperson nicht selbst dieselbe Arbeit hat (CrewWork.StaffImplement).
    static void Staff(){  // ↳ Prüft die Werkzeugwahl beim Personal.
        var v=Valley.Create(263);v.F.Money=500m;v.F.Seeds["radish"]=40;  // ↳ Hof mit Saat und Geld für zwei Jätwerkzeuge und eine Schicht.
        foreach(int x in new[]{0,2})Accept(v.Order("hoe",new(x,4)));  // ↳ Legt zwei Beete an.
        Drain(v);  // ↳ Wartet auf die Bodenarbeit.
        foreach(var b in v.F.Tiles)Accept(v.Order("sow",v.By(b.Id)!.At,"radish"));  // ↳ Sät auf beiden Beeten Radieschen.
        Drain(v);  // ↳ Wartet auf die Aussaat.
        foreach(var t in v.F.Tiles){t.Soil.Moisture=100;t.Weed=true;}  // ↳ Feuchte Beete mit Unkraut, Jäten ist die einzige offene Arbeit.
        Accept(v.Checkout(v.QuoteBasket([new("werk.pendel",1),new("werk.radhacke",1)])));Accept(v.CollectGoods());Drain(v);  // ↳ Kauft und holt beide Stufen des Jätens.
        Accept(v.Engage("enno",Contract.Aushilfe));Accept(v.BookShift("enno",v.F.Day,300,120));  // ↳ Stellt eine Aushilfe für zwei Stunden ab sofort ein.
        v=Reload(v);  // ↳ Die Schicht beginnt in einem geladenen Hof.
        Until(v,()=>v.Employee("enno") is {OnDuty:true} w&&w.Body.Jobs.Any(j=>j.Tool=="weed"),"Aushilfe beginnt zu jäten");  // ↳ Wartet auf Schichtbeginn und Aufgabenwahl.
        var enno=v.Employee("enno")!;var job=enno.Body.Jobs.First(j=>j.Tool=="weed");  // ↳ Die Jätarbeit der Aushilfe.
        string slow=Valley.Library.Cards["werk.pendel"].Name,fast=Valley.Library.Cards["werk.radhacke"].Name;  // ↳ Namen beider Stufen wie in der Ausrüstungszeile.
        Check(v.StaffKit(enno).Contains(fast)&&!v.StaffKit(enno).Contains(slow),"Aushilfe jätet mit der "+fast);  // ↳ Die Aushilfe erhält die schnellere Stufe.
        double rate=v.StaffRate(enno,job);  // ↳ Arbeitstempo der Aushilfe mit der Radhacke.
        var other=v.F.Tiles.First(t=>t.Id!=job.Id&&t.Weed);  // ↳ Das zweite Beet mit Unkraut.
        Accept(v.Order("weed",v.By(other.Id)!.At));  // ↳ Die Hofperson jätet selbst und behält das schnellste Werkzeug.
        Check(v.WorkTool(v.Player.Jobs.Single(j=>j.Tool=="weed"))?.Id=="werk.radhacke"&&!v.StaffKit(enno).Any(n=>n==fast||n==slow)&&  // ↳ Die Hofperson hat Vorrang, das Ersatzwerkzeug geht noch nicht an die Aushilfe.
            Math.Abs(rate/v.StaffRate(enno,job)-1.44)<1e-8,"Ersatzwerkzeug fürs Personal ist ein offener Folgeschritt (TECHNICAL_DEBT.md)");  // ↳ Ohne Werkzeug fehlen der Aushilfe genau die 44 Prozent der Radhacke.
    }  // ↳ Ende von Staff

    // Nahtstelle zum Werkzeugverschleiß des parallelen Zweigs codex/hofausbau, siehe TECHNICAL_DEBT.md „Werkzeugstufen und Werkzeugverschleiß“.
    // Auf main fehlen FarmTools und Upkeep.Tools, die Probe wartet dann. Nach dem Zusammenführen muss sie ohne Änderung grün werden.
    static string WearSeam(Valley v,string[] actions){  // ↳ Prüft Wartungsliste, Speicherung und Ersatz bei Ausfall über alle Stufen.
        var list=typeof(Valley).GetMethod("FarmTools",Type.EmptyTypes);  // ↳ Wartungsliste der Werkzeuge im Hofbuch, sobald es sie gibt.
        var wear=typeof(Upkeep).GetField("Tools");  // ↳ Verschleiß je Werkzeugkarte, sobald es ihn gibt.
        if(list==null&&wear==null)return "Verschleißnaht wartet auf Werkzeugverschleiß";  // ↳ Auf main nutzt sich noch kein Werkzeug ab.
        var owned=Cards.Where(c=>v.InStore(c.Id)>0).Select(c=>c.Id).ToArray();  // ↳ Alle abgeholten Werkzeuge beider Stufen.
        if(list!=null){  // ↳ Die Wartung muss jedes vorhandene Werkzeug anbieten.
            var shown=((IEnumerable<ContentCard>)list.Invoke(v,null)!).Select(c=>c.Id).ToHashSet();  // ↳ Liest die angebotenen Werkzeuge.
            Check(owned.All(shown.Contains),"Wartungsliste ohne bessere Stufen · FarmTools über alle Werkzeugkarten führen (TECHNICAL_DEBT.md)");  // ↳ Bessere Stufen dürfen in der Wartung nicht fehlen.
        }  // ↳ Ende der Wartungsliste.
        if(wear!=null){  // ↳ Speicherung und Ausfall mit Verschleiß an allen Werkzeugen.
            Accept(v.SetUpkeepRule(true));  // ↳ Schaltet die freiwillige Regel ein.
            wear.SetValue(v.S.Upkeep,owned.ToDictionary(id=>id,_=>Valley.WearDue));  // ↳ Mehr Werkzeuge mit Verschleiß, als es Handgriffe gibt.
            try{v=Reload(v);}  // ↳ Der Spielstand muss alle Stufen tragen.
            catch(InvalidDataException){Check(false,"Verschleiß aller Stufen nicht speicherbar · ValidUpkeep an allen Werkzeugkarten messen (TECHNICAL_DEBT.md)");}  // ↳ Benennt die Grenze aus ToolsByWork.
            foreach(string a in actions){  // ↳ Fällt die beste Stufe aus, arbeitet die nächste intakte.
                var tiers=Valley.ToolsFor(a);var job=new TaskOrder(a,new(0,0));  // ↳ Stufen dieses Handgriffs.
                ((Dictionary<string,int>)wear.GetValue(v.S.Upkeep)!)[tiers[0].Id]=Valley.WearFail;  // ↳ Die schnellste Stufe fällt aus.
                Check(v.WorkTool(job)?.Id==tiers.ElementAtOrDefault(1)?.Id,a+" · Ersatz bei Ausfall · WorkTool über ToolsFor mit Verschleißfilter (TECHNICAL_DEBT.md)");  // ↳ Das nächste intakte Werkzeug springt ein, ohne Ersatz bleibt Handarbeit.
            }  // ↳ Ende der Ausfälle.
            Reload(v);  // ↳ Auch ausgefallene Werkzeuge bleiben speicherbar.
        }  // ↳ Ende der Verschleißprobe.
        return "Verschleißnaht geprüft";  // ↳ Meldet die aktive Nahtstelle.
    }  // ↳ Ende von WearSeam

    public static void Run(){  // ↳ Führt alle Proben der Werkzeugstufen aus.
        var actions=Catalog();  // ↳ Zuerst die Daten, dann Kauf und Arbeit.
        var full=Rounds(263,actions,true,out decimal spent);  // ↳ Von der langsamsten zur schnellsten Stufe.
        Rounds(61,actions,false,out decimal again);  // ↳ Von der schnellsten zur langsamsten Stufe: Ein späterer langsamer Kauf verdrängt nichts.
        Check(spent==again,"Gleicher Preis in beiden Reihenfolgen");  // ↳ Die Kaufreihenfolge ändert die Gesamtkosten nicht.
        Staff();  // ↳ Werkzeugwahl der Aushilfe.
        string seam=WearSeam(full,actions);  // ↳ Nahtstelle zum Werkzeugverschleiß.
        Console.WriteLine($"OK WERKZEUGSTUFEN · {Cards.Length} Werkzeuge für {actions.Length} Handgriffe in bis zu {actions.Max(a=>Valley.ToolsFor(a).Count)} Stufen für {Euro.Show(spent)} · schnellstes Werkzeug zählt ohne Doppelbonus in beiden Kaufreihenfolgen, Laden, Doppelkauf, Aushilfe mit Radhacke · {seam}");  // ↳ Belegt die geprüften Wirkungen im Kernprotokoll.
    }  // ↳ Ende von Run
}  // ↳ Ende von ToolTierTests
