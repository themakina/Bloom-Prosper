using Bloom;  // ↳ Nutzt Ergebnisse, Geldbeträge und Freigaben des Kerns.
namespace Tal;  // ↳ Ordnet die Probe dem Tal zu.

// BP-086.02 · Nachbarhöfe am Markt. Neue Höfe mit Börse bringen Hof Lindenau, Gärtnerei Sonnenhang und Bachwiesenhof ohne
// Bloom World an den Regionalmarkt. Die Probe prüft, dass ältere Höfe unverändert bleiben, die drei Betriebe am ersten Morgen
// nach der Kernregel säen, Saatgut nur aus ihrer eigenen Kasse bezahlen, Hofkasse, Wetter und Zufallsfolge nicht berühren,
// nur Saisonkulturen ihres eigenen Sortiments anbauen, über 120 Tage in drei Welten liefern und dabei das Marktangebot
// erhöhen, einer vom Hof überfüllten Ware ausweichen, bei überfülltem Markt ihre Partie zurückhalten, sich anhalten und
// wieder zulassen lassen, unter Bloom World wie bisher vom Tagesentscheid geführt werden und beschädigte Kassen ablehnen.
public static class RivalTests  // ↳ Bündelt die Proben der Nachbarhöfe am Markt.
{  // ↳ Beginn von RivalTests
    static void Check(bool ok,string detail){if(!ok)throw new InvalidOperationException("Nachbarhöfe am Markt · "+detail);}  // ↳ Bricht mit der Kennung dieser Probe ab.
    static Valley Reload(Valley v)=>FarmFixtures.CheckedReload(v,Check);  // ↳ Speichert, lädt und vergleicht die Bytes.
    static readonly uint[] Seeds=[263,9331,182971];  // ↳ Dieselben Welten wie die Langläufe der Börse.
    static int rejected;  // ↳ Abgelehnte beschädigte Spielstände.
    static void Reject(Valley v,string what){  // ↳ Ein beschädigter Spielstand darf nicht gespeichert werden.
        try{ValleyStore.Encode(v);}catch(InvalidDataException){rejected++;return;}  // ↳ Die Ladeprüfung lehnt ab.
        throw new InvalidOperationException("Nachbarhöfe am Markt · beschädigter Spielstand angenommen · "+what);  // ↳ Sonst scheitert die Probe.
    }  // ↳ Ende von Reject
    static decimal SeedSum(Valley v)=>v.Neighbours.Sum(f=>f.Spent);  // ↳ Saatgut aller Betriebe.

    public static void Run()  // ↳ Führt alle Proben aus und meldet das Ergebnis.
    {  // ↳ Beginn von Run
        rejected=0;  // ↳ Zählt nur diesen Lauf.
        int planted=Founding();  // ↳ Gründung und erster Morgen.
        var (deliveries,units,stored,idle)=Season();  // ↳ Drei Welten über 120 Tage.
        string dodge=Dodge();  // ↳ Ausweichen vor einer überfüllten Ware.
        Hold();  // ↳ Zurückhalten bei überfülltem Markt.
        Toggle();  // ↳ Anhalten, Zulassen und Bloom World.
        Broken();  // ↳ Beschädigte Kassen.
        Console.WriteLine($"OK NACHBARHÖFE AM MARKT · Valley.Create unverändert ohne Betriebe · neuer Hof: {planted} von 3 Betrieben säen am ersten Morgen nach der Kernregel, Saatgut aus eigener Kasse, ohne Geld kein Saatgut mit „Gärtnerei Sonnenhang · kein Geld für das Saatgut.“, Hofkasse, Wetter und Zufallsfolge unberührt · "+  // ↳ Gründung samt dem Grund bei leerer Kasse.
            $"{Seeds.Length} Welten je 120 Tage: {deliveries} Lieferungen mit {units} Stück erhöhen das Marktangebot, {stored} Partien zurückgehalten, nur Saisonkulturen des eigenen Sortiments, {idle} Betriebstage ohne lohnende Kultur, Kassen nie negativ · "+  // ↳ Saison und Markt.
            $"{dodge} · Premiumgärtnerei lagert bei überfülltem Markt · Anhalten und Zulassen ab morgen früh, ältere Spielstände mit Börse beginnen angehalten, unter Bloom World plant der Tagesentscheid · {rejected} beschädigte Spielstände abgelehnt");  // ↳ Schalter und Ladeprüfung.
    }  // ↳ Ende von Run

    // Valley.Create bleibt ohne Betriebe, ein neuer Hof bekommt sie am ersten Morgen.
    static int Founding()  // ↳ Gründung, erster Morgen und Unabhängigkeit von der Hofkasse.
    {  // ↳ Beginn von Founding
        var old=Valley.Create(263);  // ↳ Probenhof wie bisher.
        Check(!old.RivalsOn&&!old.NeighboursAct&&old.Finish().Ok&&old.Neighbours.Count==0,"Valley.Create bleibt ohne Nachbarhöfe");  // ↳ Alte Regel unverändert.
        var v=Valley.NewFarm(263);  // ↳ Gründung wie im Spiel.
        Check(v.RivalsOn&&v.NeighboursAct&&v.Neighbours.Count==0&&v.RivalArrivals().Count==0,"Neuer Hof mit Nachbarhöfen, die am ersten Morgen beginnen");  // ↳ Am Gründungstag noch ohne Betriebe.
        var calm=Reload(v);Check(calm.SetRivals(false).Ok&&!calm.RivalsOn&&!calm.SetRivals(false).Ok,"Zwilling ohne Nachbarhöfe");  // ↳ Derselbe Hof ohne Konkurrenz.
        Check(v.Finish().Ok&&calm.Finish().Ok,"Erste Nacht");  // ↳ Beide schlafen.
        Check(v.Neighbours.Count==3&&calm.Neighbours.Count==0,"Drei Betriebe am ersten Morgen");  // ↳ Nur mit Konkurrenz.
        Check(v.F.Money==calm.F.Money&&v.F.Weather==calm.F.Weather&&v.F.Rng==calm.F.Rng,"Hofkasse, Wetter und Zufallsfolge unberührt");  // ↳ Die Betriebe zahlen aus eigener Kasse.
        int planted=v.Neighbours.Count(f=>f.Plan!=null);  // ↳ Betriebe mit Aussaat.
        Check(planted>=2,"Mindestens zwei Betriebe säen im Frühling");  // ↳ Der Frühling hat Kulturen für alle Sortimente.
        foreach(var f in v.Neighbours){  // ↳ Jeder Betrieb.
            Check(Valley.RivalCash(f)==Valley.RivalStart(f.Id)-f.Spent&&f.Earned==0,"Kasse aus Startkapital und Saatgut");  // ↳ Noch kein Erlös.
            if(f.Plan is not {} p){Check(f.Spent==0,"Ohne Aussaat kein Saatgut");continue;}  // ↳ Ruhende Fläche.
            Check(p.OwnPrice&&p.SalesSignals&&p.Sown==v.F.Day&&f.Spent==Valley.SeedCost(p.Crop,p.Units)&&f.Spent>0,$"{Valley.EstateName(f.Id)} · eigene Preisgrenze und Saatgut");  // ↳ Kernregel mit Marktvergleich.
            Check(Valley.Content.Goods[p.Crop].Season.Contains(v.F.Season)&&Valley.RivalCrops(f.Id).Contains(p.Crop),$"{Valley.EstateName(f.Id)} · Saisonkultur aus dem eigenen Sortiment");  // ↳ Nur Ware der Jahreszeit.
        }  // ↳ Ende der Betriebe
        Check(v.Neighbours.Where(f=>f.Plan!=null).Select(f=>f.Plan!.Crop).Distinct().Count()==planted,"Keine zwei Betriebe mit derselben Kultur");  // ↳ Wie unter Bloom World.
        var arrivals=v.RivalArrivals();  // ↳ Angekündigte Partien.
        Check(arrivals.Count==planted&&arrivals.SequenceEqual(arrivals.OrderBy(a=>a.Day).ThenBy(a=>a.Farm))&&arrivals.All(a=>a.Day>v.F.Day&&a.After<=a.Now&&a.Change<=0&&!a.Stored),"Ankündigungen mit Preiswirkung");  // ↳ Früheste zuerst, Preis sinkt oder bleibt.
        Check(arrivals.All(a=>a.After==v.Game.Price(a.Crop,1,a.Units)&&a.Now==v.Game.Price(a.Crop)),"Preiswirkung über den Preisweg des Markts");  // ↳ Kein zweiter Preisweg.
        // Ohne Geld in der eigenen Kasse sät ein Betrieb nicht. Der Grund steht ohne Fall hinter dem Namen, bis zum 23.12. hieß er
        // „Gärtnerei Sonnenhang fehlt das Geld für das Saatgut.“
        var broke=Reload(v);var poor=broke.Neighbours.Single(f=>Valley.EstateName(f.Id)=="Gärtnerei Sonnenhang");  // ↳ Der Betrieb, dessen Name einen Artikel verlangt hätte.
        poor.Plan=null;poor.Rest=0;poor.Spent=Valley.RivalStart(poor.Id)+poor.Earned;  // ↳ Leere Kasse ohne Plan, eingelegt ohne Buchung.
        var choice=broke.SeasonChoices(poor).FirstOrDefault();  // ↳ Eine Kultur der Jahreszeit aus dem eigenen Sortiment.
        Result? refused=choice==null?null:broke.PlanNeighbour(poor,choice.Key);  // ↳ Versuch einer Aussaat ohne Geld, ohne Kultur der Jahreszeit leer.
        Check(refused is {Ok:false,Message:"Gärtnerei Sonnenhang · kein Geld für das Saatgut."}&&poor.Plan==null&&Valley.RivalCash(poor)==0,"Ohne Geld kein Saatgut · "+refused?.Message);  // ↳ Grund, keine Aussaat und unveränderte Kasse.
        Reload(v);  // ↳ Speichern und Laden mit Betrieben.
        return planted;  // ↳ Für die Ergebniszeile.
    }  // ↳ Ende von Founding

    // Drei Welten über 120 Tage ohne Spielzug, mit einem Zwilling ohne Nachbarhöfe.
    static (int Deliveries,int Units,int Stored,int Idle) Season()  // ↳ Lieferungen, Saison und Kassen.
    {  // ↳ Beginn von Season
        int deliveries=0,units=0,stored=0,idle=0;  // ↳ Zähler über alle Welten.
        foreach(var seed in Seeds){  // ↳ Jede Welt einzeln.
            var v=Valley.NewFarm(seed);var calm=FarmFixtures.Reload(v);Check(calm.SetRivals(false).Ok,"Zwilling ohne Nachbarhöfe");  // ↳ Zwei gleiche Höfe.
            for(int day=1;day<=120;day++){  // ↳ Hundertzwanzig Nächte.
                Check(v.Finish().Ok&&calm.Finish().Ok,"Tagesabschluss ohne Spielzug");  // ↳ Beide schlafen.
                Check(v.F.Weather==calm.F.Weather&&v.F.Rng==calm.F.Rng&&v.F.Money==calm.F.Money,$"Tag {v.F.Day} · Wetter, Zufallsfolge und Hofkasse wie ohne Nachbarhöfe");  // ↳ Unabhängig vom Hof.
                foreach(var f in v.Neighbours){  // ↳ Jeder Betrieb.
                    Check(Valley.RivalCash(f)>=0&&f.Spent>=0,$"Tag {v.F.Day} · Kasse nie negativ");  // ↳ Nur bezahlbares Saatgut.
                    if(f.Plan is {} p&&p.Sown==v.F.Day){  // ↳ Heute gesät.
                        Check(Valley.Content.Goods[p.Crop].Season.Contains(v.F.Season)&&Valley.RivalCrops(f.Id).Contains(p.Crop)&&p.OwnPrice,$"Tag {v.F.Day} · {p.Crop} in der Saison, aus dem eigenen Sortiment, mit eigener Preisgrenze");  // ↳ Saisonkultur.
                    }  // ↳ Ende der Aussaat
                    if(f.LastDay==v.F.Day&&f.Book?.Sales[0] is {} sale&&sale.Day==v.F.Day){  // ↳ Heute geliefert.
                        deliveries++;units+=sale.Units;  // ↳ Zählt die Lieferung.
                        Check(v.F.Market[sale.Crop].Supply-calm.F.Market[sale.Crop].Supply>=sale.Units,$"Tag {v.F.Day} · Lieferung erhöht das Marktangebot");  // ↳ Wirkung über Quote.Supply.
                    }  // ↳ Ende der Lieferung
                    if(f.Answer is {Left:>0,Attempts:1} hold&&hold.Day==v.F.Day)stored++;  // ↳ Heute zurückgehaltene Partie.
                    if(f.Plan==null&&f.Answer is not {Left:>0}&&f.Rest!=v.F.Day)idle++;  // ↳ Ohne lohnende Kultur.
                }  // ↳ Ende der Betriebe
                Check(v.RivalArrivals().All(a=>a.Day>v.F.Day&&a.After<=a.Now),$"Tag {v.F.Day} · Ankündigungen");  // ↳ Immer künftige Partien.
                if(day%30==0)v=Reload(v);  // ↳ Speichern und Laden mitten im Jahr.
            }  // ↳ Ende der Nächte
            Check(v.Neighbours.Sum(f=>f.Deliveries)>=6&&calm.Neighbours.Count==0,$"Welt {seed} · Lieferungen über das Jahr");  // ↳ Die Betriebe wirtschaften.
        }  // ↳ Ende der Welten
        return (deliveries,units,stored,idle);  // ↳ Für die Ergebniszeile.
    }  // ↳ Ende von Season

    // Überfüllt der Hof den Markt mit der Ware, die ein Betrieb morgen säen würde, wählt der Betrieb eine andere.
    static string Dodge()  // ↳ Reaktion auf den Markt.
    {  // ↳ Beginn von Dodge
        var v=Valley.NewFarm(263);  // ↳ Gründungstag, alle drei Betriebe sind morgen frei.
        var flood=FarmFixtures.Reload(v);  // ↳ Derselbe Abend.
        Check(v.Finish().Ok,"Nacht ohne Überangebot");  // ↳ Vergleichsnacht.
        var first=v.Neighbours[0].Plan;Check(first!=null,"Hof Lindenau sät am ersten Morgen");  // ↳ Wahl ohne Überangebot.
        flood.F.Market[first!.Crop].Supply=40;  // ↳ Als hätte der Hof heute vierzig Stück dieser Ware verkauft.
        Check(flood.Finish().Ok,"Nacht mit Überangebot");  // ↳ Dieselbe Nacht.
        var other=flood.Neighbours[0].Plan;  // ↳ Wahl mit Überangebot.
        Check(other==null||other.Crop!=first.Crop,"Ausweichen vor einer überfüllten Ware");  // ↳ Der Betrieb meidet die Ware.
        return $"Hof Lindenau weicht nach 40 verkauften Stück {Valley.Content.Goods[first.Crop].Name} auf {(other==null?"eine Ruhepause":Valley.Content.Goods[other.Crop].Name)} aus";  // ↳ Für die Ergebniszeile.
    }  // ↳ Ende von Dodge

    // Am Abend vor der Lieferung der Premiumgärtnerei überfüllt der Hof den Markt: sie lagert, statt billig zu verkaufen.
    static void Hold()  // ↳ Preisgrenze am Markt.
    {  // ↳ Beginn von Hold
        var v=Valley.NewFarm(263);  // ↳ Neuer Hof.
        for(int day=0;day<40&&(day==0||v.Neighbours[1].Plan==null);day++)Check(v.Finish().Ok,"Nacht bis zur Aussaat der Gärtnerei");  // ↳ Bis Sonnenhang sät.
        var farm=v.Neighbours[1];var plan=farm.Plan??throw new InvalidOperationException("Nachbarhöfe am Markt · Sonnenhang sät nicht");Check(plan.OwnPrice,"Sonnenhang sät mit eigener Preisgrenze");  // ↳ Premiumbetrieb.
        for(int day=0;day<40&&v.F.Day+1<plan.Due;day++)Check(v.Finish().Ok,"Nacht bis zum Vorabend");  // ↳ Bis zum Abend vor der Lieferung.
        Check(v.F.Day+1==plan.Due&&farm.Plan==plan,"Vorabend der Lieferung");  // ↳ Morgen bietet die Gärtnerei an.
        v.F.Market[plan.Crop].Supply=60;  // ↳ Der Hof hat den Markt heute überfüllt.
        Check(v.Finish().Ok,"Liefermorgen");  // ↳ Die Gärtnerei bietet an.
        Check(farm.Answer is {} answer&&answer.Crop==plan.Crop&&(answer.Left==answer.Units&&!answer.Sold||answer.Clearance),"Partie zurückgehalten oder als letzter Versuch abverkauft");  // ↳ Preisgrenze schützt vor billigem Verkauf.
        Check(v.Notices.Any(n=>n.Day==v.F.Day&&n.Text.Contains(Valley.EstateName(1),StringComparison.Ordinal)&&n.Text.Contains(" × "+Valley.Content.Goods[plan.Crop].Name,StringComparison.Ordinal)),"Hofpost nennt die Gärtnerei");  // ↳ Sichtbar für den Spieler, der Satz kann auch mit dem Gebot beginnen (BP-086.05).
        if(farm.Answer is {Left:>0}){var stock=v.RivalArrivals().Single(a=>a.Farm==1);Check(stock.Stored&&stock.Day==v.F.Day+1&&v.RivalField(farm).StartsWith("Lager",StringComparison.Ordinal),"Gelagerte Partie für morgen angekündigt");}  // ↳ Lager im Fenster.
        Reload(v);  // ↳ Speichern und Laden mit Lagerpartie.
    }  // ↳ Ende von Hold

    // Anhalten, Zulassen und Bloom World.
    static void Toggle()  // ↳ Schalter und Tagesentscheid.
    {  // ↳ Beginn von Toggle
        var v=Valley.NewFarm(9331);Check(v.Finish().Ok,"Erster Morgen");  // ↳ Betriebe säen.
        var plans=v.Neighbours.Select(f=>f.Plan).ToArray();decimal spent=SeedSum(v);  // ↳ Stand vor dem Anhalten.
        Check(v.SetRivals(false).Ok&&!v.RivalsOn&&!v.NeighboursAct,"Anhalten");  // ↳ Ab morgen ohne Konkurrenz.
        for(int day=0;day<20;day++)Check(v.Finish().Ok,"Nächte ohne Nachbarhöfe");  // ↳ Zwanzig Nächte.
        Check(v.Neighbours.Select(f=>f.Plan).SequenceEqual(plans)&&SeedSum(v)==spent&&v.Neighbours.All(f=>f.Deliveries==0),"Angehalten: kein Anbau und keine Lieferung, Felder und Kassen bleiben");  // ↳ Nichts geht verloren.
        Check(v.SetRivals(true).Ok&&v.RivalsOn,"Zulassen");  // ↳ Wieder am Markt.
        Check(v.RivalArrivals().All(a=>a.Day>v.F.Day),"Überfällige Partien frühestens morgen");  // ↳ Nach der Pause.
        Check(v.Finish().Ok&&v.Neighbours.Any(f=>f.Deliveries>0||f.Answer!=null),"Nach dem Zulassen wird angeboten");  // ↳ Die Partien kommen an den Markt.
        var older=Valley.NewFarm(9331);older.S.Tape!.Rivals=false;older=Reload(older);  // ↳ Spielstand mit Börse aus der Zeit vor den Nachbarhöfen, das Feld fehlt in der Datei.
        Check(!older.RivalsOn&&older.Finish().Ok&&older.Neighbours.Count==0&&older.SetRivals(true).Ok&&older.Finish().Ok&&older.Neighbours.Count==3,"Älterer Spielstand mit Börse beginnt angehalten und lässt sich zulassen");  // ↳ Keine Überraschung beim Laden.
        var paused=Valley.NewFarm(9331);Check(paused.SetMarketCourses(false).Ok&&!paused.RivalsOn&&paused.Finish().Ok&&paused.Neighbours.Count==0,"Angehaltene Börse ohne Nachbarhöfe");  // ↳ Die Konkurrenz gehört zur Börse.
        var world=Valley.NewFarm(9331);Check(world.ConfigureMind("world",new(Assistance.Autonomous)).Ok&&!world.RivalRule&&world.NeighboursAct,"Bloom World führt");  // ↳ Tagesentscheid statt Kernregel.
        Check(world.Finish().Ok&&world.Neighbours.Count(f=>f.Plan!=null)==1,"Unter Bloom World plant der Tagesentscheid einen Betrieb je Morgen");  // ↳ Wie in BP-086.01.
        Reload(world);  // ↳ Speichern und Laden.
    }  // ↳ Ende von Toggle

    // Beschädigte Kassen werden abgelehnt.
    static void Broken()  // ↳ Ladeprüfung.
    {  // ↳ Beginn von Broken
        var v=Valley.NewFarm(182971);Check(v.Finish().Ok&&v.Neighbours.Count==3,"Betriebe vorhanden");  // ↳ Ausgangsstand.
        var farm=v.Neighbours.First(f=>f.Plan!=null);decimal spent=farm.Spent;  // ↳ Ein Betrieb mit Saatgut.
        farm.Spent=-1;Reject(v,"negatives Saatgut");  // ↳ Kein Geld aus dem Nichts.
        farm.Spent=Valley.RivalStart(farm.Id)+farm.Earned+.01m;Reject(v,"mehr Saatgut als Kasse");  // ↳ Keine Schulden.
        farm.Spent=.001m;Reject(v,"Saatgut unter einem Cent");  // ↳ Nur Centbeträge.
        farm.Spent=spent;ValleyStore.Encode(v);  // ↳ Wieder gültig.
    }  // ↳ Ende von Broken
}  // ↳ Ende von RivalTests
