using Bloom;  // ↳ Nutzt Ergebnisse, Geldbeträge und Freigaben des Kerns.
namespace Tal;  // ↳ Ordnet die Probe dem Tal zu.

// BP-086.03 · Nachbarhöfe als Betriebe. Die Probe prüft das Betriebsbuch der drei Nachbarhöfe: Anlage am ersten Morgen mit
// Börse, keine Betriebsbücher ohne Börse, eine Bilanz je Hof und Morgen über zwei Welten und 168 Tage (Pacht, Löhne,
// Lager, Zinsen, Einrichtung, Saatgut, Erlös, Kredit und Tilgung einzeln nachgerechnet, nie Geld oder Ware aus dem
// Nichts, Hofkasse, Wetter und Zufallsfolge wie ohne Nachbarhöfe), Wachsen und Schrumpfen nur montags nach den Regeln,
// Partien je Feld, einen erzwungenen Kredit mit Abverkauf und Tilgung, eine erzwungene Aufgabe mit Nachfolge, die
// Reaktionen auf deine Verkäufe und auf knappe Ware, den Ernteausfall bei Knappheit, die Marktanteile und Jahresstände,
// ältere Spielstände ohne Betriebsbuch, angehaltene Höfe und beschädigte Betriebsbücher.
public static class RivalFirmTests  // ↳ Bündelt die Proben der Nachbarhöfe als Betriebe.
{  // ↳ Beginn von RivalFirmTests
    static void Check(bool ok,string detail){if(!ok)throw new InvalidOperationException("Nachbarbetriebe · "+detail);}  // ↳ Bricht mit der Kennung dieser Probe ab.
    static Valley Reload(Valley v)=>FarmFixtures.CheckedReload(v,Check);  // ↳ Speichert, lädt und vergleicht die Bytes.
    static int rejected;  // ↳ Abgelehnte beschädigte Spielstände.
    static void Reject(Valley v,string what){  // ↳ Ein beschädigter Spielstand darf nicht gespeichert werden.
        try{ValleyStore.Encode(v);}catch(InvalidDataException){rejected++;return;}  // ↳ Die Ladeprüfung lehnt ab.
        throw new InvalidOperationException("Nachbarbetriebe · beschädigter Spielstand angenommen · "+what);  // ↳ Sonst scheitert die Probe.
    }  // ↳ Ende von Reject
    static RivalFirm Firm(NeighbourFarm f)=>f.Firm??throw new InvalidOperationException("Nachbarbetriebe · Betriebsbuch fehlt bei "+Valley.EstateName(f.Id));  // ↳ Jeder Hof am Markt der Börse hat eines.
    static void Night(Valley v,string what)=>Check(v.Finish().Ok,what);  // ↳ Eine Nacht ohne Spielzug.

    // Stand eines Hofs am Abend, damit der nächste Morgen jede Buchung einzeln nachrechnen kann.
    sealed record Evening(int Fields,int Helpers,int Closed,int Owner,int Changed,decimal Loan,decimal Earned,decimal Spent,long Units,decimal Lease,  // ↳ Felder, Personal, Aufgabe, letzter Umbau, Kredit und Summen.
        decimal Wages,decimal Storage,decimal Interest,decimal Setup,decimal Borrowed,decimal Repaid,decimal Equity,FarmPlan? Plan,FarmOffer? Answer,long GateUnits,decimal GateIncome);  // ↳ Kostenarten, Feld, Lager und Hoftor.
    static Evening Note(NeighbourFarm f){var x=Firm(f);return new(x.Fields,x.Helpers,x.Closed,x.Owner,x.Changed,x.Loan,f.Earned,f.Spent,f.Units,x.Lease,x.Wages,x.Storage,x.Interest,x.Setup,x.Borrowed,x.Repaid,x.Equity,f.Plan,f.Answer,x.GateUnits,x.GateIncome);}  // ↳ Unveränderliche Kopie.

    public static void Run()  // ↳ Führt alle Proben aus und meldet das Ergebnis.
    {  // ↳ Beginn von Run
        rejected=0;  // ↳ Zählt nur diesen Lauf.
        Founding();  // ↳ Anlage und Höfe ohne Börse.
        var (mornings,grown,shrunk,lots,gate)=Ledger();  // ↳ Bilanz je Hof und Morgen.
        decimal loan=Credit();  // ↳ Kredit, Abverkauf und Tilgung.
        int owner=Failure();  // ↳ Aufgabe und Nachfolge.
        string reaction=Reaction();  // ↳ Preiskampf, Ausweichen und knappe Ware.
        int missing=Shortfall();  // ↳ Ernteausfall bei Knappheit.
        string shares=Shares();  // ↳ Marktanteile, Wochen- und Jahresstände.
        Legacy();  // ↳ Ältere Spielstände und angehaltene Höfe.
        Broken();  // ↳ Beschädigte Betriebsbücher.
        Console.WriteLine($"OK BETRIEBSBUCH · Betriebsbuch am ersten Morgen mit Börse, ohne Börse keines · Bilanz an {mornings} Hofmorgen in 2 Welten je 168 Tage: Pacht, Löhne, Lager, Zinsen, Einrichtung, Saatgut, Erlös, Kredit und Tilgung nachgerechnet, Kassen nie negativ, Hofkasse, Wetter und Zufallsfolge wie ohne Nachbarhöfe · "+  // ↳ Ergebniszeile. Eigener Name, denn „OK NACHBARBETRIEBE“ trägt schon die Probe der Nachbarbetriebe in Bloom World.
            $"{grown} Felder gepachtet und {shrunk} zurückgegeben, nur montags nach vier Wochen, {lots} Partien über fünf Stück, {gate} Stück am Hoftor nur am Erntetag und höchstens die Hälfte der Ernte · Kredit {Euro.Show(loan)} bei leerer Kasse, Abverkauf und Tilgung über der Rücklage · Aufgabe ohne Kosten und Nachfolge nach 14 Tagen als Eigentümer {owner} · "+  // ↳ Wachstum, Kredit und Nachfolge.
            $"{reaction} · Ernteausfall {missing} Stück bei Knappheit · {shares} · ältere Spielstände beginnen ihr Betriebsbuch am nächsten Morgen, angehaltene Höfe zahlen nichts · {rejected} beschädigte Betriebsbücher abgelehnt");  // ↳ Reaktion, Anteile und Ladeprüfung.
    }  // ↳ Ende von Run

    // Mit Börse entsteht am ersten Morgen je Hof ein Betriebsbuch, ohne Börse bleibt alles wie in BP-086.01.
    static void Founding()  // ↳ Anlage.
    {  // ↳ Beginn von Founding
        var old=Valley.Create(263);Night(old,"Probenhof ohne Börse");Check(old.Neighbours.Count==0,"Valley.Create ohne Nachbarhöfe");  // ↳ Alte Regel.
        var v=Valley.NewFarm(263);Night(v,"Erster Morgen");  // ↳ Neuer Hof mit Börse.
        foreach(var f in v.Neighbours){  // ↳ Jeder Hof.
            var x=Firm(f);  // ↳ Betriebsbuch.
            Check(x.Since==v.F.Day&&x.Fields==1&&x.Helpers==0&&x.Owner==1&&x.Loan==0&&x.Costs==0&&x.Closed==0&&x.Weeks.Count==1&&x.Years.Count==1,$"{Valley.EstateName(f.Id)} · Anlage mit einem Feld ohne Kosten");  // ↳ Grundstand.
            Check(x.Weeks[0]==x.Years[0]&&x.Weeks[0]==new RivalMark(v.F.Day,0,0,0,0),"Stand der Anlage ohne frühere Lieferung");  // ↳ Anfangsstand.
            Check(Valley.RivalCash(f)==Valley.RivalStart(f.Id)-f.Spent,"Kasse am ersten Morgen aus Startkapital und Saatgut");  // ↳ Noch keine Kosten.
            if(f.Plan is {} p)Check(p.Units is >=3 and <=5,"Ein Feld bringt drei bis fünf Stück");  // ↳ Wie in BP-086.01.
            Check(v.RivalBusiness(f)=="1 Feld"&&(x.Stance!=RivalStance.Calm||Valley.RivalPlan(f)==Valley.RivalStrategy(f.Id)),"Karte am ersten Morgen mit einem Feld und fester Ausrichtung");  // ↳ Noch ohne Anteil und Vorwoche.
        }  // ↳ Ende der Höfe
        Check(v.RivalShareLine()=="Anteile am Markt zählen ab dem ersten Montag.","Vor dem ersten Montag kein Anteil");  // ↳ Zeile unter den Karten.
        Reload(v);  // ↳ Speichern und Laden mit Betriebsbüchern.
        var world=Valley.NewFarm(263);  // ↳ Hof mit Bloom World und angehaltener Börse.
        Check(world.SetMarketCourses(false).Ok&&world.ConfigureMind("world",new(Assistance.Autonomous)).Ok&&!world.RivalsOn&&world.NeighboursAct,"Bloom World ohne Börse");  // ↳ Nur der Tagesentscheid aus BP-086.01.
        for(int day=0;day<10;day++)Night(world,"Nacht unter Bloom World");  // ↳ Zehn Nächte.
        Check(world.Neighbours.Count==3&&world.Neighbours.All(f=>f.Firm==null&&(f.Plan==null||f.Plan.Units is >=3 and <=5)),"Ohne Börse kein Betriebsbuch und höchstens fünf Stück");  // ↳ BP-086.01 unverändert.
        Check(world.Neighbours.All(f=>world.RivalBusiness(f)=="1 Feld · zahlt nur Saatgut"&&Valley.RivalPlan(f)==Valley.RivalStrategy(f.Id))&&world.RivalShareLine()=="Anteile am Markt zählen mit der Börse im Tal.","Karten unter Bloom World ohne Börse");  // ↳ Fenster wie in BP-086.02.
        Reload(world);  // ↳ Speichern und Laden ohne Betriebsbuch.
    }  // ↳ Ende von Founding

    // Bilanz je Hof und Morgen über zwei Welten und 168 Tage mit einem Zwilling ohne Nachbarhöfe.
    static (int Mornings,int Grown,int Shrunk,int Lots,int Gate) Ledger()  // ↳ Jede Buchung einzeln.
    {  // ↳ Beginn von Ledger
        int mornings=0,grown=0,shrunk=0,lots=0,gate=0;  // ↳ Zähler über beide Welten.
        foreach(uint seed in new uint[]{263,9331}){  // ↳ Zwei Welten.
            var v=Valley.NewFarm(seed);var calm=FarmFixtures.Reload(v);Check(calm.SetRivals(false).Ok,"Zwilling ohne Nachbarhöfe");  // ↳ Zwei gleiche Höfe.
            Night(v,"Erster Morgen");Night(calm,"Erster Morgen des Zwillings");  // ↳ Anlage der Betriebsbücher.
            for(int day=2;day<=168;day++){  // ↳ Bis zum Ende des dritten Jahres.
                var evening=v.Neighbours.Select(Note).ToArray();  // ↳ Stand am Abend.
                Night(v,"Nacht mit Nachbarhöfen");Night(calm,"Nacht ohne Nachbarhöfe");  // ↳ Beide schlafen.
                Check(v.F.Money==calm.F.Money&&v.F.Weather==calm.F.Weather&&v.F.Rng==calm.F.Rng,$"Tag {v.F.Day} · Hofkasse, Wetter und Zufallsfolge wie ohne Nachbarhöfe");  // ↳ Die Betriebe zahlen nur aus eigener Kasse.
                bool monday=Valley.Weekday(v.F.Day)==0;int today=v.F.Day;  // ↳ Wochenabschluss.
                foreach(var f in v.Neighbours){  // ↳ Jeder Hof einzeln.
                    var e=evening[f.Id];var x=Firm(f);string who=$"Tag {today} · {Valley.EstateName(f.Id)}";mornings++;  // ↳ Abend, Betriebsbuch und Kennung.
                    Check(Valley.RivalCash(f)>=0&&x.Loan is >=0 and <=RivalFirm.LoanLimit&&x.Borrowed%RivalFirm.LoanStep==0&&x.Repaid%RivalFirm.LoanStep==0,who+" · Kasse und Kredit im Rahmen");  // ↳ Nie Schulden ohne Kredit.
                    Check(x.Borrowed>=e.Borrowed&&x.Repaid>=e.Repaid&&(monday||x.Repaid==e.Repaid),who+" · Tilgung nur montags");  // ↳ Kreditbuchungen.
                    decimal seeds=f.Plan is {} sown&&sown.Sown==today?Valley.SeedCost(sown.Crop,sown.Units):0;  // ↳ Saatgut der heutigen Aussaat.
                    var sale=f.LastDay==today?f.Book!.Sales[0]:null;  // ↳ Heute bezahlte Partie.
                    Check(f.Spent-e.Spent==seeds&&f.Earned-e.Earned==(sale?.Paid??0)&&f.Units-e.Units==(sale?.Units??0),who+" · Saatgut und Erlös genau einmal");  // ↳ Keine zweite Buchung.
                    var door=x.Gate?.Where(g=>g.Day==today).ToArray()??[];int sold=door.Sum(g=>g.Units);  // ↳ Heute am Hoftor verkauft.
                    Check(x.GateUnits-e.GateUnits==sold&&x.GateIncome-e.GateIncome==door.Sum(g=>g.Paid),who+" · Hoftor genau einmal gebucht");  // ↳ Summen und Liste gleich.
                    if(sold>0){  // ↳ Verkauf an Haushalte.
                        Check(e.Answer is not {Left:>0}&&e.Plan is {} harvest&&harvest.Due==today&&door.All(g=>g.K==harvest.Crop&&g.Units is >=1 and <=RivalFirm.GateMax)&&  // ↳ Frische Ernte aus dem Feld.
                            sold<=harvest.Units/2&&door.Select(g=>g.Household).Distinct().Count()==door.Length,who+" · Hoftor nur am Erntetag, höchstens die Hälfte und zwei Stück je Haushalt");  // ↳ Grenzen des Hoftors.
                        var row=Valley.NeighbourNoteOf(v.S.Seed,sold==1?"hoftor1":"hoftor",f.Id,f.Deliveries-(f.LastDay==today?1:0));  // ↳ Satz der Partie, die heute ans Hoftor ging (BP-086.05).
                        string told=NeighbourNoteBook.Compose(row.Text,new Dictionary<string,string>{["stück"]=$"{sold} Stück"});  // ↳ Mit der verkauften Menge.
                        Check(v.Notices.Any(n=>n.Day==today&&n.Text.Contains(Valley.EstateName(f.Id),StringComparison.Ordinal)&&n.Text.EndsWith(" "+told,StringComparison.Ordinal)),who+" · Hofpost nennt den Verkauf am Hoftor");  // ↳ Sichtbar am Ende der Meldung dieses Betriebs.
                        gate+=sold;  // ↳ Für die Ergebniszeile.
                    }  // ↳ Ende des Hoftors
                    if(sale!=null){  // ↳ Herkunft der gelieferten Ware.
                        var from=e.Answer is {Left:>0} lot?(lot.Crop,lot.Units):e.Plan is {} field?(field.Crop,field.Units):("",0);  // ↳ Lager oder Feld vom Vorabend.
                        Check(sale.Crop==from.Item1&&sale.Units>=1&&sale.Units+sold<=from.Item2,who+" · Lieferung und Hoftor nur aus Feld oder Lager, nie mehr als gesät");  // ↳ Keine Ware aus dem Nichts.
                        if(sale.Units>5)lots++;  // ↳ Partie von mehreren Feldern.
                    }  // ↳ Ende der Lieferung
                    if(f.Plan is {} plan&&plan.Sown==today)Check(plan.Units>=3*x.Fields&&plan.Units<=5*x.Fields,who+" · drei bis fünf Stück je Feld");  // ↳ Partie nach heutigen Feldern.
                    if(e.Closed>0){  // ↳ Am Abend aufgegeben.
                        bool handover=x.Owner==e.Owner+1;  // ↳ Heute übernimmt die Nachfolge.
                        Check(x.Costs==e.Lease+e.Wages+e.Storage+e.Interest+e.Setup&&(handover?x.Closed==0&&x.Loan==0&&x.Equity==e.Equity+Valley.RivalStart(f.Id)+e.Loan:x.Closed==e.Closed),who+" · aufgegeben ohne Kosten bis zur Nachfolge");  // ↳ Nachfolge mit Startkapital.
                        continue;  // ↳ Keine Kosten.
                    }  // ↳ Ende des aufgegebenen Hofs
                    if(x.Closed==today){Check(x.Costs==e.Lease+e.Wages+e.Storage+e.Interest+e.Setup&&f.Plan==null&&f.Answer is not {Left:>0},who+" · Aufgabe ohne unbezahlte Kosten");continue;}  // ↳ Heute aufgegeben.
                    decimal storage=e.Answer is {Left:>0} held?Euro.Round(RivalFirm.StorageRate*held.Units):0;  // ↳ Eine Nacht im Lager.
                    decimal interest=monday?Euro.Round(e.Loan*RivalFirm.InterestRate):0;  // ↳ Zinsen der Woche.
                    Check(x.Lease-e.Lease==RivalFirm.LeaseRate*e.Fields&&x.Wages-e.Wages==RivalFirm.WageRate*e.Helpers&&x.Storage-e.Storage==storage&&x.Interest-e.Interest==interest,who+" · Pacht, Löhne, Lager und Zinsen des Vortags");  // ↳ Jede Kostenart.
                    Check(x.Helpers==x.Fields-1&&(x.Fields==e.Fields||monday&&Math.Abs(x.Fields-e.Fields)==1&&x.Changed==today),who+" · Felder ändern sich nur montags um eines");  // ↳ Umbau.
                    Check(x.Setup-e.Setup==(x.Fields>e.Fields?RivalFirm.SetupCost(x.Fields):0),who+" · Einrichtung nur für ein neues Feld");  // ↳ Neue Felder kosten einmal.
                    decimal rebuilt=Valley.RivalCash(f)+x.Setup-e.Setup+seeds;  // ↳ Kasse beim Umbau: vor der Einrichtung des neuen Felds und vor der Aussaat.
                    if(x.Fields>e.Fields){grown++;Check(x.Loan==0&&x.Borrowed==e.Borrowed&&RivalFirm.Growth(f.Id,e.Fields) is decimal need&&rebuilt>=need,who+" · Wachstum nur schuldenfrei mit genug Kasse");}  // ↳ Wachstumsregel.
                    if(x.Fields<e.Fields){shrunk++;Check(x.Weeks[^1].Result<x.Weeks[0].Result,who+" · Schrumpfen nur nach vier Wochen Verlust");}  // ↳ Schrumpfregel.
                    if(monday&&x.Weeks.Count==RivalFirm.WeekMarks&&today-Math.Max(x.Since,e.Changed)>=RivalFirm.Review){  // ↳ Umbau fällig: unabhängig nachrechnen, ob er geschehen musste.
                        decimal result=x.Weeks[^1].Result-x.Weeks[0].Result;  // ↳ Ergebnis der letzten vier Wochen aus den Wochenständen.
                        if(RivalFirm.Growth(f.Id,e.Fields) is decimal need&&x.Borrowed==e.Borrowed&&x.Loan==0&&result>0&&rebuilt>=need)Check(x.Fields==e.Fields+1,who+" · wächst nach vier Wochen Gewinn");  // ↳ Alle Bedingungen erfüllt.
                        if(e.Fields>1&&result<0)Check(x.Fields==e.Fields-1,who+" · schrumpft nach vier Wochen Verlust");  // ↳ Verlust gibt ein Feld zurück.
                    }  // ↳ Ende des fälligen Umbaus
                    if(monday)Check(x.Weeks[^1].Day==today&&x.Weeks.Count<=RivalFirm.WeekMarks,who+" · Wochenstand am Montag");  // ↳ Stand am Ende des Sonntags.
                }  // ↳ Ende der Höfe
                if(day%56==0){v=Reload(v);calm=FarmFixtures.Reload(calm);}  // ↳ Speichern und Laden an jedem Jahresende.
            }  // ↳ Ende der Nächte
            Check(v.Neighbours.All(f=>Firm(f).Years.Count>=3),$"Welt {seed} · Jahresstände");  // ↳ Anlage und zwei Jahreswechsel.
        }  // ↳ Ende der Welten
        Check(grown>=1&&lots>=1&&shrunk>=1&&gate>=1,"Mindestens ein Hof pachtet ein weiteres Feld, liefert größere Partien, gibt ein Feld zurück und verkauft am Hoftor");  // ↳ Wachsen, Schrumpfen und Hoftor finden statt.
        return (mornings,grown,shrunk,lots,gate);  // ↳ Für die Ergebniszeile.
    }  // ↳ Ende von Ledger

    // Bei leerer Kasse leiht der Hof in 50-€-Schritten, verkauft unter Schulden zum Marktwert und tilgt montags.
    static decimal Credit()  // ↳ Kredit.
    {  // ↳ Beginn von Credit
        var v=Valley.NewFarm(182971);Night(v,"Erster Morgen");  // ↳ Anlage.
        if(Valley.Weekday(v.F.Day+1)==0)Night(v,"Kein Montag vor dem Kredit");  // ↳ Zinsen erst nach einer Woche.
        var f=v.Neighbours[0];var x=Firm(f);  // ↳ Hof Lindenau.
        x.Setup+=Valley.RivalCash(f)-1;Check(Valley.RivalCash(f)==1,"Kasse auf einen Euro gesetzt");  // ↳ Als hätte der Hof hohe Kosten gehabt.
        Night(v,"Nacht mit leerer Kasse");x=Firm(f);  // ↳ Pacht fällig.
        decimal loan=x.Loan;  // ↳ Aufgenommener Kredit.
        Check(loan>=RivalFirm.LoanStep&&loan%RivalFirm.LoanStep==0&&Valley.RivalCash(f)>=0,"Kredit in ganzen Schritten deckt die Pacht");  // ↳ Kasse nie negativ.
        Check(v.Notices.Any(n=>n.Day==v.F.Day&&n.Text.StartsWith($"{Valley.EstateName(0)} nimmt einen Kredit über",StringComparison.Ordinal)),"Hofpost meldet den Kredit");  // ↳ Sichtbar.
        Check(Valley.RivalMoney(f).Contains("Kredit "+Euro.Show(x.Loan),StringComparison.Ordinal),"Kredit in der Kassenzeile");  // ↳ Fenster und Hofsuche.
        Check(Valley.RivalPlan(f)==$"Kredit {Euro.Show(x.Loan)} · Abverkauf zum Marktwert","Karte nennt Kredit und Abverkauf");  // ↳ Der Kredit geht der Reaktion vor.
        v=Reload(v);f=v.Neighbours[0];  // ↳ Speichern und Laden mit Kredit.
        bool offered=false;  // ↳ Angebot unter Schulden.
        for(int day=0;day<40&&!offered&&Firm(f).Loan>0;day++){  // ↳ Bis zum nächsten Angebot.
            Night(v,"Nacht mit Kredit");  // ↳ Weiter mit Kredit.
            if(f.Answer is {} offer&&offer.Day==v.F.Day&&Firm(f).Loan>0){Check(offer.Left==0,"Unter Schulden verkauft der Hof zum Marktwert statt zu lagern");offered=true;}  // ↳ Kein Lager unter Kredit.
        }  // ↳ Ende des Angebots
        Check(offered||Firm(f).Loan==0,"Angebot unter Kredit oder Kredit schon getilgt");  // ↳ Eines von beiden geschieht.
        x=Firm(f);decimal need=(x.Fields>=2?RivalFirm.SetupCost(2):0)+(x.Fields>=3?RivalFirm.SetupCost(3):0);  // ↳ Einrichtung, die das Laden mindestens verlangt.
        bool repaid=x.Loan==0,bound=false;  // ↳ Tilgung beobachtet, Rücklage hat sie einmal begrenzt.
        for(int day=0;day<49&&Firm(f).Loan>0;day++){  // ↳ Höchstens sieben Montage.
            x=Firm(f);  // ↳ Betriebsbuch am Abend.
            if(Valley.Weekday(v.F.Day+1)==0){  // ↳ Sonntagabend: Kasse für den Montag setzen, als hätte der Hof so verkauft.
                decimal due=RivalFirm.LeaseRate*x.Fields+RivalFirm.WageRate*x.Helpers+Euro.Round(x.Loan*RivalFirm.InterestRate)+(f.Answer is {Left:>0} lot?Euro.Round(RivalFirm.StorageRate*lot.Units):0);  // ↳ Kosten der Nacht.
                decimal aim=x.Loan+(bound?RivalFirm.Reserve:60)+due;  // ↳ Erst 60 € über dem Kredit, danach genug für die volle Tilgung.
                x.Setup=Math.Max(need,x.Setup-(aim-Valley.RivalCash(f)));  // ↳ Über die Einrichtung, nie unter das, was die Felder verlangen.
            }  // ↳ Ende des Sonntagabends
            var e=Note(f);decimal spent=f.Spent;Night(v,"Nacht bis zur Tilgung");x=Firm(f);  // ↳ Abend und Morgen.
            if(Valley.Weekday(v.F.Day)==0)Check(x.Interest-e.Interest==Euro.Round(e.Loan*RivalFirm.InterestRate),"Montags Zinsen auf den Kredit");  // ↳ Ein Prozent je Woche.
            decimal paid=x.Repaid-e.Repaid;  // ↳ Heute getilgt.
            if(Valley.Weekday(v.F.Day)==0&&x.Borrowed==e.Borrowed){  // ↳ Montag ohne neuen Kredit: Tilgung unabhängig nachrechnen.
                decimal before=Valley.RivalCash(f)+paid+x.Setup-e.Setup+f.Spent-spent;  // ↳ Kasse nach den Kosten, vor Tilgung, Umbau und Aussaat.
                decimal expected=Math.Min(e.Loan,Math.Max(0,Math.Floor((before-RivalFirm.Reserve)/RivalFirm.LoanStep)*RivalFirm.LoanStep));  // ↳ So viel wie möglich, nie in die Rücklage.
                Check(paid==expected,$"Tilgung montags in ganzen Schritten bis zur Rücklage von 100 € (Kasse {Euro.Show(before)}, Kredit {Euro.Show(e.Loan)}, getilgt {Euro.Show(paid)})");  // ↳ Genau nach der Regel.
                if(expected<Math.Min(e.Loan,Math.Floor(before/RivalFirm.LoanStep)*RivalFirm.LoanStep))bound=true;  // ↳ Ohne Rücklage wäre mehr getilgt worden.
            }  // ↳ Ende der nachgerechneten Tilgung
            if(paid==0)continue;repaid=true;  // ↳ Heute keine Tilgung oder Tilgung beobachtet.
            Check(Valley.Weekday(v.F.Day)==0&&paid%RivalFirm.LoanStep==0&&paid<=e.Loan&&Valley.RivalCash(f)+(f.Spent-spent)>=RivalFirm.Reserve,"Tilgung montags in ganzen Schritten über der Rücklage");  // ↳ Tilgungsregel.
        }  // ↳ Ende der Tilgung
        Check(bound,"An einem Montag begrenzt die Rücklage die Tilgung");  // ↳ Der Fall, in dem die Rücklage zählt.
        Check(repaid&&Firm(f).Loan==0,"Kredit vollständig getilgt");  // ↳ Schuldenfrei.
        Check(v.Notices.Any(n=>n.Text==$"{Valley.EstateName(0)} hat den Kredit vollständig getilgt."),"Hofpost meldet die Tilgung");  // ↳ Ende der Schulden.
        Reload(v);  // ↳ Speichern und Laden nach der Tilgung.
        return loan;  // ↳ Für die Ergebniszeile.
    }  // ↳ Ende von Credit

    // Reichen weder Kasse noch Kreditrahmen, gibt der Eigentümer auf. Nach 14 Tagen übernimmt eine Nachfolge.
    static int Failure()  // ↳ Aufgabe und Nachfolge.
    {  // ↳ Beginn von Failure
        var v=Valley.NewFarm(263);Night(v,"Erster Morgen");  // ↳ Anlage.
        var f=v.Neighbours[1];var x=Firm(f);  // ↳ Gärtnerei Sonnenhang.
        x.Borrowed+=RivalFirm.LoanLimit;x.Setup+=Valley.RivalCash(f);  // ↳ Voller Kreditrahmen und leere Kasse.
        Check(Valley.RivalCash(f)==0&&x.Room==0,"Kasse leer und Kreditrahmen ausgeschöpft");  // ↳ Ausgangslage.
        var e=Note(f);  // ↳ Stand vor der Aufgabe.
        Night(v,"Nacht ohne Geld");x=Firm(f);int closed=v.F.Day;  // ↳ Pacht fällig.
        Check(x.Closed==closed&&f.Plan==null&&f.Answer is not {Left:>0}&&x.Fields==1&&x.Helpers==0&&x.Stance==RivalStance.Calm,"Aufgabe räumt Feld, Lager und Personal");  // ↳ Kein Feld mehr.
        Check(x.Lease==e.Lease&&x.Wages==e.Wages&&x.Interest==e.Interest&&Valley.RivalCash(f)==0,"Unbezahlte Kosten werden nicht gebucht");  // ↳ Kasse bleibt bei null.
        Check(v.Notices.Any(n=>n.Day==closed&&n.Text.StartsWith($"{Valley.EstateName(1)} gibt auf",StringComparison.Ordinal)),"Hofpost meldet die Aufgabe");  // ↳ Sichtbar.
        Check(v.RivalField(f)==$"Aufgegeben · Nachfolge ab Tag {closed+RivalFirm.Handover}","Fensterzeile des aufgegebenen Hofs");  // ↳ Fenster.
        Check(!v.PlanNeighbour(f,Valley.RivalCrops(1)[0]).Ok,"Ein aufgegebener Hof sät nicht");  // ↳ Auch kein direkter Befehl.
        v=Reload(v);f=v.Neighbours[1];  // ↳ Speichern und Laden während der Aufgabe.
        decimal costs=Firm(f).Costs;  // ↳ Kosten bei der Aufgabe.
        for(int day=1;day<RivalFirm.Handover;day++){Night(v,"Nacht während der Aufgabe");Check(Firm(f).Closed==closed&&f.Plan==null&&Firm(f).Costs==costs&&v.Planner!=f,"Aufgegeben: keine Kosten, keine Aussaat");}  // ↳ Dreizehn Nächte.
        decimal spent=f.Spent;Night(v,"Tag der Nachfolge");x=Firm(f);  // ↳ Vierzehn Tage nach der Aufgabe.
        Check(x.Closed==0&&x.Owner==2&&x.Loan==0&&x.Equity==Valley.RivalStart(1)+RivalFirm.LoanLimit&&x.Repaid==x.Borrowed,"Nachfolge löst den Kredit ab");  // ↳ Frisches Kapital.
        Check(Valley.RivalCash(f)+(f.Spent-spent)==Valley.RivalStart(1),"Die Nachfolge beginnt mit dem Startkapital");  // ↳ Saatgut des ersten Morgens eingerechnet.
        Check(v.Notices.Any(n=>n.Day==v.F.Day&&n.Text.StartsWith($"{Valley.EstateName(1)} wirtschaftet wieder",StringComparison.Ordinal)),"Hofpost meldet die Nachfolge");  // ↳ Sichtbar.
        for(int day=0;day<20&&f.Plan==null;day++)Night(v,"Nacht bis zur ersten Aussaat der Nachfolge");  // ↳ Die Nachfolge sät.
        Check(f.Plan!=null||f.Answer!=null,"Die Nachfolge wirtschaftet");  // ↳ Wieder am Markt.
        Reload(v);  // ↳ Speichern und Laden mit zweitem Eigentümer.
        return Firm(f).Owner;  // ↳ Für die Ergebniszeile.
    }  // ↳ Ende von Failure

    // Hof Lindenau hält bei deiner meistverkauften Ware dagegen, die Gärtnerei weicht aus, der Bachwiesenhof folgt der Knappheit.
    // An jedem Abend, an dem Lindenau oder Sonnenhang morgen säen kann, entsteht ein Zwilling. Zuerst zeigt der Hof ohne deine
    // Verkäufe seine Wahl, danach verkaufst du im Zwilling am selben Abend zwölf Stück einer Ware, die die Reaktion betrifft.
    static string Reaction()  // ↳ Reaktionen bei der Aussaat.
    {  // ↳ Beginn von Reaction
        string fight="",dodge="",scarce="";  // ↳ Gefundene Wechsel.
        static bool Free(NeighbourFarm f)=>f.Plan==null||f.Answer is {Left:>0};  // ↳ Ohne Feld oder mit Lagerware.
        foreach(uint seed in new uint[]{263,9331,182971,4021}){  // ↳ Mehrere Welten, bis jede Reaktion die Wahl ändert.
            var plain=Valley.NewFarm(seed);  // ↳ Hof ohne deine Verkäufe.
            for(int day=1;day<=140&&(fight==""||dodge=="");day++){  // ↳ Bis beide Reaktionen belegt sind.
                bool soon=plain.Neighbours.Count==0||plain.Neighbours.Take(2).Any(f=>Free(f)||f.Plan!.Due==plain.F.Day+1);  // ↳ Morgen kann Lindenau oder Sonnenhang säen.
                var twin=soon?FarmFixtures.Reload(plain):null;  // ↳ Derselbe Abend.
                Night(plain,"Nacht ohne deine Verkäufe");  // ↳ Wahl ohne Reaktion.
                if(twin==null)continue;  // ↳ Heute sät keiner der beiden.
                Check(plain.Neighbours.All(f=>Firm(f).Stance is not (RivalStance.Fight or RivalStance.Niche)),"Ohne deine Verkäufe kein Preiskampf und kein Ausweichen");  // ↳ Nur bei starken Waren.
                RegionalChoice? Better(int id,decimal mine,decimal other){  // ↳ Eine lohnende Kultur, die die Reaktion vor die heutige Wahl stellt.
                    var f=plain.Neighbours[id];if(f.Plan is not {} p||p.Sown!=plain.F.Day)return null;  // ↳ Nur heute gesät.
                    var rates=plain.SeasonRates(f).Where(c=>c.Price>0).ToArray();decimal best=rates.Single(c=>c.Key==p.Crop).Score;  // ↳ Wert der heutigen Wahl.
                    decimal cash=Valley.RivalCash(f)+Valley.SeedCost(p.Crop,p.Units);  // ↳ Kasse vor der Aussaat.
                    return rates.Where(c=>c.Key!=p.Crop&&c.Score*other>best*mine&&Valley.SeedCost(c.Key,p.Units)<=cash).OrderByDescending(c=>c.Score).FirstOrDefault();  // ↳ Stärkste Alternative.
                }  // ↳ Ende von Better
                var rival=fight==""?Better(0,1m,1.3m):null;var away=dodge==""?Better(1,.6m,1.15m):null;  // ↳ Preiskampf und Ausweichen.
                if(rival==null&&away==null)continue;  // ↳ Heute würde keine Reaktion die Wahl ändern.
                string avoided=away!=null?plain.Neighbours[1].Plan!.Crop:"";  // ↳ Ware der Gärtnerei ohne deine Verkäufe.
                if(rival!=null)twin.F.Log.Sales[rival.Key]=12;if(away!=null)twin.F.Log.Sales[avoided]=12;  // ↳ Als hättest du heute zwölf Stück verkauft.
                Night(twin,"Nacht nach deinen Verkäufen");  // ↳ Wahl mit Reaktion.
                if(rival!=null){  // ↳ Hof Lindenau.
                    var farm=twin.Neighbours[0];var x=Firm(farm);var plan=farm.Plan!;  // ↳ Betriebsbuch und neue Aussaat.
                    Check(plan.Crop==rival.Key&&x.Stance==RivalStance.Fight&&x.Target==rival.Key,"Lindenau baut deine meistverkaufte Ware an");  // ↳ Preiskampf.
                    Check(twin.Notices.Any(n=>n.Text.StartsWith($"{Valley.EstateName(0)} hält bei {Valley.Content.Goods[rival.Key].Name} dagegen",StringComparison.Ordinal)),"Hofpost meldet den Preiskampf");  // ↳ Sichtbar.
                    Check(Valley.RivalPlan(farm)==$"Preiskampf · {Valley.Content.Goods[rival.Key].Name} 12 % unter Anbaukurs","Karte nennt den Preiskampf");  // ↳ Zeile im Fenster.
                    fight=Valley.Content.Goods[rival.Key].Name;  // ↳ Gefunden.
                    if(away==null){  // ↳ Preisgrenze bis zur Lieferung verfolgen, wenn der Zwilling nur dafür dient.
                        for(int wait=0;wait<45&&twin.F.Day<plan.Due;wait++)Night(twin,"Nacht bis zur Lieferung");  // ↳ Bis zum Angebot.
                        Check(farm.Answer is {} offer&&offer.Crop==plan.Crop&&offer.Before==Math.Clamp(Euro.Round(plan.Opening*.88m),.01m,500m),"Preisgrenze 12 % unter dem Anbaukurs");  // ↳ Statt 8 %.
                    }  // ↳ Ende der Lieferung
                    else fight="";  // ↳ Preisgrenze an einem eigenen Abend prüfen.
                }  // ↳ Ende von Lindenau
                if(away!=null){  // ↳ Gärtnerei Sonnenhang.
                    var farm=twin.Neighbours[1];var x=Firm(farm);  // ↳ Betriebsbuch.
                    Check(farm.Plan is {} other&&other.Crop!=avoided&&x.Stance==RivalStance.Niche&&x.Target==avoided,"Gärtnerei weicht deiner Ware aus");  // ↳ Andere Ware gesät.
                    Check(twin.Notices.Any(n=>n.Text==$"{Valley.EstateName(1)} weicht dir bei {Valley.Content.Goods[avoided].Name} aus und baut {Valley.Content.Goods[farm.Plan!.Crop].Name} an."),"Hofpost meldet das Ausweichen");  // ↳ Sichtbar.
                    Check(Valley.RivalPlan(farm)==$"Premium · weicht dir bei {Valley.Content.Goods[avoided].Name} aus","Karte nennt das Ausweichen");  // ↳ Zeile im Fenster.
                    dodge=$"{Valley.Content.Goods[avoided].Name} → {Valley.Content.Goods[farm.Plan!.Crop].Name}";  // ↳ Gefunden.
                }  // ↳ Ende von Sonnenhang
            }  // ↳ Ende der Abende
            if(scarce==""){  // ↳ Bachwiesenhof bei knapper Ware.
                var dry=Valley.NewFarm(seed);Check(dry.SetDryRule(3).Ok,"Strenge Trockenregel");dry.S.Dry!.Shortage=DryLedger.MaxShortage;  // ↳ Als fehlte im Tal fast die Hälfte der Ware.
                Night(dry,"Erster Morgen bei Knappheit");var farm=dry.Neighbours[2];var x=Firm(farm);  // ↳ Bachwiesenhof.
                if(x.Stance==RivalStance.Scarcity){  // ↳ Knappe Ware gefunden.
                    var (_,_,weigh)=dry.RivalReaction(farm,new Dictionary<string,int>());  // ↳ Gewichte dieses Morgens.
                    Check(farm.Plan?.Crop==x.Target&&dry.Scarcity(x.Target)>0&&weigh(x.Target)==(1m+dry.Scarcity(x.Target)/100m)*(dry.F.Market[x.Target].Interest>=1.08?1.1m:1m),"Bachwiesenhof sät knappe Ware und gewichtet sie nach der Knappheit");  // ↳ Gewicht wie beschrieben.
                    Check(dry.Notices.Any(n=>n.Text==$"{Valley.EstateName(2)} setzt auf knappe und gefragte Ware im Tal und baut {Valley.Content.Goods[x.Target].Name} an."),"Hofpost meldet die knappe Ware");  // ↳ Sichtbar.
                    Check(Valley.RivalPlan(farm)==$"Wettbewerb · Knappheit bei {Valley.Content.Goods[x.Target].Name}","Karte nennt die knappe Ware");  // ↳ Zeile im Fenster.
                    scarce=Valley.Content.Goods[x.Target].Name;  // ↳ Gefunden.
                }  // ↳ Ende der Knappheit
            }  // ↳ Ende von Bachwiesenhof
            if(fight!=""&&dodge!=""&&scarce!="")break;  // ↳ Alle drei Reaktionen belegt.
        }  // ↳ Ende der Welten
        Check(fight!=""&&dodge!=""&&scarce!="",$"Alle drei Reaktionen ändern mindestens einmal die Wahl (Preiskampf „{fight}“, Ausweichen „{dodge}“, Knappheit „{scarce}“)");  // ↳ Sonst wirkt die Reaktion nicht.
        return $"Lindenau baut nach zwölf verkauften Stück {fight} an und bietet 12 % unter dem Kurs an, die Gärtnerei weicht aus ({dodge}), der Bachwiesenhof setzt bei Knappheit auf {scarce}";  // ↳ Für die Ergebniszeile.
    }  // ↳ Ende von Reaction

    // Ist eine Ware im Tal knapp, fehlt auch dem Nachbarhof ein Teil der Ernte. Ein Zwilling ohne Knappheit liefert alles.
    static int Shortfall()  // ↳ Ernteausfall.
    {  // ↳ Beginn von Shortfall
        var v=Valley.NewFarm(263);Night(v,"Erster Morgen");  // ↳ Anlage und Aussaat.
        var farm=v.Neighbours.Where(f=>f.Plan!=null).OrderBy(f=>f.Plan!.Due).First();var plan=farm.Plan!;  // ↳ Früheste Lieferung.
        while(v.F.Day+1<plan.Due)Night(v,"Nacht bis zum Vorabend");  // ↳ Vorabend der Ernte.
        var twin=FarmFixtures.Reload(v);var twinFarm=twin.Neighbours[farm.Id];  // ↳ Derselbe Abend ohne Knappheit.
        Check(v.SetDryRule(3).Ok,"Strenge Trockenregel");v.S.Dry!.Shortage=DryLedger.MaxShortage;  // ↳ Fast die Hälfte der Ware fehlt im Tal.
        Night(v,"Erntemorgen bei Knappheit");Night(twin,"Erntemorgen ohne Knappheit");  // ↳ Beide ernten.
        int lost=v.RivalShortfall(farm,plan.Crop,plan.Units);  // ↳ Erwarteter Ausfall nach der Knappheit dieses Morgens.
        int Door(NeighbourFarm f,int day)=>f.Firm?.Gate?.Where(g=>g.Day==day).Sum(g=>g.Units)??0;  // ↳ Heute am Hoftor verkauft.
        int units=(farm.LastDay==v.F.Day?farm.Book!.Sales[0].Units:farm.Answer!.Units)+Door(farm,v.F.Day);  // ↳ Geliefert oder gelagert und am Hoftor verkauft.
        int full=(twinFarm.LastDay==twin.F.Day?twinFarm.Book!.Sales[0].Units:twinFarm.Answer!.Units)+Door(twinFarm,twin.F.Day);  // ↳ Zwilling.
        Check(lost>=1&&units==plan.Units-lost&&full==plan.Units,$"Ernteausfall {lost} von {plan.Units} Stück");  // ↳ Nur die geerntete Menge kommt an den Markt.
        Check(v.Notices.Any(n=>n.Day==v.F.Day&&n.Text.Contains("Wegen der Witterung fehl",StringComparison.Ordinal)),"Hofpost nennt den Ausfall");  // ↳ Sichtbar.
        Reload(v);  // ↳ Speichern und Laden mit kleinerer Partie.
        return lost;  // ↳ Für die Ergebniszeile.
    }  // ↳ Ende von Shortfall

    // Marktanteile zwischen den Wochenständen, Wochenergebnis und Jahresstand.
    static string Shares()  // ↳ Anteile und Stände.
    {  // ↳ Beginn von Shares
        var v=Valley.NewFarm(9331);Night(v,"Erster Morgen");  // ↳ Anlage.
        Check(v.RivalShares()==null&&v.Neighbours.All(f=>Valley.RivalWeekResult(f)==null),"Vor dem ersten Montag keine Anteile");  // ↳ Noch kein Zeitraum.
        var delivered=new List<(int Farm,int Day,int Units)>();  // ↳ Eigene Zählung der Lieferungen.
        while(v.F.Day<58){  // ↳ Bis nach dem ersten Jahreswechsel.
            Night(v,"Nacht für Anteile");  // ↳ Weiter.
            foreach(var f in v.Neighbours)if(f.LastDay==v.F.Day)delivered.Add((f.Id,v.F.Day,f.Book!.Sales[0].Units));  // ↳ Heutige Lieferung.
            foreach(var f in v.Neighbours)foreach(var g in f.Firm?.Gate??[])if(g.Day==v.F.Day)delivered.Add((f.Id,v.F.Day,g.Units));  // ↳ Heute am Hoftor verkauft.
        }  // ↳ Ende der Nächte
        var share=v.RivalShares()??throw new InvalidOperationException("Nachbarbetriebe · keine Anteile nach acht Wochen");  // ↳ Zeitraum vorhanden.
        var weeks=Firm(v.Neighbours[0]).Weeks;  // ↳ Stände des ersten Hofs.
        Check(weeks.Count==RivalFirm.WeekMarks&&weeks.All(m=>Valley.Weekday(m.Day)==0)&&share.From==weeks[0].Day&&share.To==weeks[^1].Day&&share.To-share.From==28,"Vier volle Wochen von Montag zu Montag");  // ↳ Zeitraum.
        foreach(var f in v.Neighbours)Check(share.Farms[f.Id]==delivered.Where(d=>d.Farm==f.Id&&d.Day>=share.From&&d.Day<share.To).Sum(d=>(long)d.Units),$"{Valley.EstateName(f.Id)} · Anteil aus Lieferungen und Hoftor im Zeitraum");  // ↳ Unabhängig gezählt.
        Check(share.Player==0&&share.Percents().Sum()==(share.Total>0?100:0),"Ohne deine Verkäufe gehört der Markt den Nachbarhöfen");  // ↳ Prozente.
        v.F.Reports.First(r=>r.Day>=share.From&&r.Day<share.To).Log.Sales["carrot"]=10;  // ↳ Als hättest du zehn Möhren verkauft.
        var mine=v.RivalShares()!;Check(mine.Player==10&&mine.Percents().Sum()==100&&mine.Percents()[0]>0,"Deine Verkäufe zählen im selben Zeitraum");  // ↳ Dein Anteil.
        foreach(var f in v.Neighbours){var x=Firm(f);Check(Valley.RivalWeekResult(f)==x.Weeks[^1].Result-x.Weeks[^2].Result,"Wochenergebnis aus zwei Ständen");}  // ↳ Für das Fenster.
        int[] seen=mine.Percents();  // ↳ Anteile mit deinen zehn Möhren.
        foreach(var f in v.Neighbours){  // ↳ Karte jedes Hofs.
            var x=Firm(f);decimal week=Valley.RivalWeekResult(f)!.Value;  // ↳ Betriebsbuch und Vorwoche.
            string fields=x.Fields==1?"1 Feld":$"{x.Fields} Felder",helpers=x.Helpers switch{0=>"",1=>" · 1 Erntehilfe",_=>$" · {x.Helpers} Erntehilfen"};  // ↳ Unabhängig geschrieben.
            Check(v.RivalBusiness(f)==$"{fields}{helpers} · Anteil {seen[f.Id+1]} % · Vorwoche {(week>0?"+":"")}{week.ToString("N2",System.Globalization.CultureInfo.GetCultureInfo("de-DE"))} €",$"{Valley.EstateName(f.Id)} · Karte mit Feldern, Anteil und Vorwoche");  // ↳ Zeile im Fenster.
        }  // ↳ Ende der Karten
        Check(v.RivalShareLine()==$"Dein Marktanteil seit Tag {mine.From}: {seen[0]} %","Dein Anteil unter den Karten");  // ↳ Dein Hof steht zuerst.
        Check(v.Neighbours.All(f=>Firm(f).Years.Count==2&&Firm(f).Years[1].Day==57),"Jahresstand am ersten Morgen des zweiten Jahres");  // ↳ Für den Jahresvergleich (BP-086.04).
        int[] p=seen;  // ↳ Für die Ergebniszeile.
        return $"Anteile über vier Wochen von Montag zu Montag aus den Lieferungen, Beispiel {p[0]} % / {p[1]} % / {p[2]} % / {p[3]} %, Jahresstand am Jahreswechsel";  // ↳ Dein Hof zuerst.
    }  // ↳ Ende von Shares

    // Ein Spielstand vor BP-086.03: kein Betriebsbuch und darum auch kein Einkauf am Hoftor. Ausgaben am Hoftor gelten als
    // Einkauf im Fachmarkt, Ware vom Hoftor als gegessen oder verdorben und heute gekaufte Stück nicht als Tagesbedarf.
    static void Unwind(Valley v){  // ↳ Hält Haushaltsbuch, Warenbuch und Vorrat in sich stimmig.
        var l=v.Ledger;  // ↳ Warenbuch der Haushalte.
        foreach(var g in v.Neighbours.SelectMany(f=>f.Firm?.Gate??[]).Where(g=>g.Day==v.F.Day))l.Bought[g.Household-2]-=g.Units;  // ↳ Heutige Käufe am Hoftor.
        foreach(var f in v.Neighbours)f.Firm=null;  // ↳ Ohne Betriebsbuch.
        int kept=l.Food.Where(g=>g.From>0).Sum(g=>g.N),gone=l.Neighbour-kept,eaten=Math.Min(l.Used,gone);  // ↳ Verbleib der Stück vom Hoftor.
        l.Food.RemoveAll(g=>g.From>0);l.Used-=eaten;l.Discarded-=gone-eaten;l.Neighbour=0;  // ↳ Gleichung des Warenbuchs bleibt erhalten.
        var book=v.S.Budgets?.Entries??[];  // ↳ Haushaltsbuch der letzten 14 Tage.
        for(int i=0;i<book.Count;i++)if(book[i].Rival>0)book[i]=book[i] with{Shop=book[i].Shop+book[i].Rival,Rival=0};  // ↳ Gleiche Ausgaben, gleicher Abendstand.
    }  // ↳ Ende von Unwind

    // Ältere Spielstände ohne Betriebsbuch und angehaltene Höfe.
    static void Legacy()  // ↳ Laden und Anhalten.
    {  // ↳ Beginn von Legacy
        var v=Valley.NewFarm(182971);for(int day=0;day<12;day++)Night(v,"Nacht vor dem Altstand");  // ↳ Höfe mit Lieferungen.
        Unwind(v);  // ↳ So sah ein Spielstand vor BP-086.03 aus.
        v=Reload(v);Check(v.Neighbours.All(f=>f.Firm==null),"Altstand ohne Betriebsbuch geladen");  // ↳ Gültig ohne Betriebsbuch.
        var before=v.Neighbours.Select(f=>(f.Units,f.Earned,f.Spent,Cash:Valley.RivalCash(f))).ToArray();  // ↳ Stand am Abend.
        Night(v,"Erster Morgen mit Betriebsbuch");  // ↳ Anlage.
        foreach(var f in v.Neighbours){  // ↳ Jeder Hof.
            var x=Firm(f);var b=before[f.Id];  // ↳ Betriebsbuch und Abend.
            Check(x.Since==v.F.Day&&x.Weeks[0]==new RivalMark(v.F.Day,b.Units,b.Earned,b.Spent,0)&&x.Costs==0,"Anlage übernimmt Lieferungen, Erlös und Saatgut");  // ↳ Bisheriger Stand.
            Check(Valley.RivalCash(f)==b.Cash+(f.Earned-b.Earned)-(f.Spent-b.Spent)+x.GateIncome,"Kasse läuft ohne Sprung weiter");  // ↳ Keine Kosten am Anlagetag, ein Hoftor am Anlagetag zählt mit.
        }  // ↳ Ende der Höfe
        Check(v.SetRivals(false).Ok,"Anhalten");var costs=v.Neighbours.Select(f=>Firm(f).Costs).ToArray();var marks=Firm(v.Neighbours[0]).Weeks.Count;  // ↳ Stand beim Anhalten.
        for(int day=0;day<9;day++)Night(v,"Nacht angehalten");  // ↳ Mehr als eine Woche.
        Check(v.Neighbours.All(f=>Firm(f).Costs==costs[f.Id])&&Firm(v.Neighbours[0]).Weeks.Count==marks,"Angehaltene Höfe zahlen nichts und schreiben keine Stände");  // ↳ Nichts geht verloren.
        Check(v.SetRivals(true).Ok,"Zulassen");for(int day=0;day<7;day++)Night(v,"Nacht nach dem Zulassen");  // ↳ Genau eine Woche, also genau ein Montag.
        Check(v.Neighbours.All(f=>Firm(f).Costs>costs[f.Id])&&Firm(v.Neighbours[0]).Weeks.Count==marks+1,"Nach dem Zulassen wieder Kosten und Wochenstände");  // ↳ Weiter wie zuvor.
        Reload(v);  // ↳ Speichern und Laden.
    }  // ↳ Ende von Legacy

    // Beschädigte Betriebsbücher werden abgelehnt.
    static void Broken()  // ↳ Ladeprüfung.
    {  // ↳ Beginn von Broken
        var v=Valley.NewFarm(263);for(int day=0;day<9;day++)Night(v,"Nacht vor der Ladeprüfung");  // ↳ Mindestens ein Montag.
        var f=v.Neighbours[0];var x=Firm(f);ValleyStore.Encode(v);  // ↳ Gültiger Ausgangsstand.
        void Try(Action spoil,Action heal,string what){spoil();Reject(v,what);heal();ValleyStore.Encode(v);}  // ↳ Beschädigen, ablehnen, wiederherstellen.
        Try(()=>{x.Fields=RivalFirm.MaxFields(0)+1;x.Helpers=x.Fields-1;x.Setup+=320;},()=>{x.Fields=1;x.Helpers=0;x.Setup-=320;},"mehr Felder als erlaubt");  // ↳ Feldgrenze.
        Try(()=>x.Helpers=1,()=>x.Helpers=0,"Erntehilfe ohne Feld");  // ↳ Personal passt zu den Feldern.
        Try(()=>{x.Fields=2;x.Helpers=1;},()=>{x.Fields=1;x.Helpers=0;},"zweites Feld ohne Einrichtung");  // ↳ Einrichtung bezahlt.
        Try(()=>x.Borrowed+=25,()=>x.Borrowed-=25,"Kredit außerhalb der Schritte");  // ↳ Ganze Schritte.
        Try(()=>x.Borrowed+=450,()=>x.Borrowed-=450,"Kredit über dem Rahmen");  // ↳ Höchstens 400 €.
        Try(()=>x.Repaid+=50,()=>x.Repaid-=50,"mehr getilgt als geliehen");  // ↳ Keine Tilgung aus dem Nichts.
        Try(()=>x.Equity=10,()=>x.Equity=0,"Kapital ohne Nachfolge");  // ↳ Kein frisches Geld.
        decimal over=Valley.RivalCash(f)+.01m;Try(()=>x.Setup+=over,()=>x.Setup-=over,"negative Kasse");  // ↳ Kosten über der Kasse.
        Try(()=>{x.Stance=RivalStance.Fight;x.Target="";},()=>x.Stance=RivalStance.Calm,"Preiskampf ohne Ware");  // ↳ Reaktion nennt eine Ware.
        Try(()=>{x.Stance=RivalStance.Fight;x.Target="unbekannt";},()=>{x.Stance=RivalStance.Calm;x.Target="";},"Reaktion auf unbekannte Ware");  // ↳ Nur Feldfrüchte.
        Try(()=>x.Stance=(RivalStance)9,()=>x.Stance=RivalStance.Calm,"unbekannte Reaktion");  // ↳ Nur bekannte Werte.
        Try(()=>x.Closed=v.F.Day+1,()=>x.Closed=0,"Aufgabe in der Zukunft");  // ↳ Kein künftiger Tag.
        var plan=v.Neighbours.First(n=>n.Plan!=null);var planFirm=Firm(plan);  // ↳ Ein Hof mit Feld.
        Try(()=>planFirm.Closed=v.F.Day,()=>planFirm.Closed=0,"aufgegebener Hof mit Feld");  // ↳ Aufgabe räumt das Feld.
        int since=x.Since;Try(()=>x.Since=v.F.Day+1,()=>x.Since=since,"Anlage in der Zukunft");  // ↳ Kein künftiger Tag.
        var mark=x.Weeks[^1];  // ↳ Jüngster Wochenstand.
        Try(()=>x.Weeks[^1]=mark with{Earned=f.Earned+x.GateIncome+1},()=>x.Weeks[^1]=mark,"Stand über dem heutigen Erlös");  // ↳ Stände liegen nie über dem Betrieb mit Hoftor.
        Try(()=>x.Weeks.Insert(0,mark),()=>x.Weeks.RemoveAt(0),"Stände in falscher Reihenfolge");  // ↳ Aufsteigende Tage.
        Try(()=>x.Weeks.Add(mark with{Day=v.F.Day}),()=>x.Weeks.RemoveAt(x.Weeks.Count-1),"Stichtag nur bei einem Hof");  // ↳ Gleiche Stichtage aller Höfe.
        Try(()=>f.Firm=null,()=>f.Firm=x,"Betriebsbuch nur bei zwei Höfen");  // ↳ Alle oder keiner.
        var sown=plan.Plan!;Try(()=>plan.Plan=sown with{Units=plan.Lot+1},()=>plan.Plan=sown,"Partie über fünf Stück je möglichem Feld");  // ↳ Partiegrenze.
        Reload(v);  // ↳ Gültiger Endstand.
    }  // ↳ Ende von Broken
}  // ↳ Ende von RivalFirmTests
