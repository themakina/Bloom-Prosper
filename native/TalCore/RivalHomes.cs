using System.Text.Json.Serialization;  // ↳ Optionale Felder bleiben bei älteren Spielständen unsichtbar.
using Bloom;  // ↳ Geldbeträge und Spielkern.
namespace Tal;  // ↳ Ordnet den Hofverkauf der Nachbarhöfe dem Tal zu.

// BP-086.03 · Nachbarhöfe als eigene Betriebe, zweite Stufe: Verkauf an die Haushalte. Am Erntetag verkauft ein Hof mit
// Betriebsbuch bis zur Hälfte seiner frischen Ernte am Hoftor, bevor der Rest an den Regionalmarkt geht. Ein Haushalt
// kauft dort höchstens zwei Stück, wenn sein Zug zum Nachbarn größer ist als seine Bindung an deinen Hof (GatePullOf).
// Der Zug ist der Preisvorteil gegen den heutigen Marktpreis in Prozent, dazu 6 für eine Lieblingsware und 10, wenn er
// seit drei Tagen oder noch nie bei dir eingekauft hat. Die Bindung ist 5 plus Vertrauen aus den Wirkungsketten,
// Treueaufschlag aus dem Kundenbuch und die Erinnerungen des Haushalts an deinen Hof (BP-083.05, MemoryPoints, −6 bis +6,
// derselbe Anteil wie an der Haustür). Der Kauf läuft durch dieselben Bücher wie ein Kauf bei dir: Geldbörse und
// Haushaltsbuch (Spend), Vorrat (Logistics.Food) und Tagesbedarf (Logistics.Bought). Das Geld kommt in die Kasse des
// Nachbarhofs. Hofkasse, Lager und Kundenbuch deines Hofs bleiben unberührt. War der Haushalt in den letzten sieben
// Tagen dein Kunde und hat er in dieser Zeit noch nicht beim Nachbarn gekauft, meldet die Hofpost den Kundenwechsel mit
// seinem Grund. Ohne Börse mit Nachbarhöfen gibt es kein Hoftor.

// Ein Verkauf am Hoftor: Tag, Haushalt, Ware in Güte Standard, Stück, Betrag und der stärkste Grund des Haushalts.
public sealed record GateSale(int Day,int Household,string K,int Units,decimal Paid,string Reason)  // ↳ Im Betriebsbuch des Nachbarhofs.
{  // ↳ Beginn von GateSale
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public bool Switch {get;init;}  // ↳ Dieser Verkauf war ein gemeldeter Kundenwechsel.
}  // ↳ Ende von GateSale

// Zug eines Haushalts zum Hoftor und seine Bindung an deinen Hof für eine Ware, mit dem stärksten Grund.
public sealed record GatePull(int Household,string K,decimal Price,int Discount,int Favour,int Neglect,int Trust,int Loyalty,int Memory,string Reason)  // ↳ Nur für Kern, Fenster und Proben, nie gespeichert. Memory sind die Prozentpunkte aus den Erinnerungen.
{  // ↳ Beginn von GatePull
    public int Pull=>Discount+Favour+Neglect;  // ↳ Preisvorteil, Lieblingsware und Abwesenheit zusammen.
    public int Bond=>RivalFirm.Bond+Trust+Loyalty+Memory;  // ↳ Grundtreue, Vertrauen, Treueaufschlag und Erinnerungen zusammen, schlechte Erinnerungen lockern die Bindung.
    public bool Buys=>Pull>Bond;  // ↳ Erst ein größerer Zug als die Bindung lockt den Haushalt ans Hoftor.
}  // ↳ Ende von GatePull

public sealed partial class Valley  // ↳ Erweitert das Tal um den Hofverkauf der Nachbarhöfe.
{  // ↳ Beginn von Valley
    // Preisfaktor eines Hofs gegen den Marktpreis: im Preiskampf 12 % unter deiner Ware, sonst nach seiner Ausrichtung.
    internal static decimal RivalFactor(NeighbourFarm farm,string crop)=>farm.Firm is {Stance:RivalStance.Fight} fight&&fight.Target==crop?.88m:farm.Id switch{0=>.92m,1=>1.06m,_=>.98m};  // ↳ Dieselben Faktoren am Regionalmarkt (NeighbourPrice) und am Hoftor.
    // Stückpreis am Hoftor: heutiger Marktpreis eines Stücks in Güte Standard mal Preisfaktor, auf den Cent.
    public decimal GatePrice(NeighbourFarm farm,string k)=>Math.Clamp(Euro.Round(Game.Price(k,1)*RivalFactor(farm,k)),.01m,500m);  // ↳ Ohne Mengenabschlag, wie ein einzelner Einkauf.
    // Zug und Bindung eines Haushalts für eine Ware des Hofs. Der Grund ist der größte Anteil am Zug, ein verstimmter
    // Haushalt nennt sein Vertrauen. Ändert nichts am Spielstand.
    public GatePull GatePullOf(NeighbourFarm farm,int id,string k){  // ↳ Für Hoftor, Hofbuch und Proben.
        decimal market=Game.Price(k,1),price=GatePrice(farm,k);  // ↳ Marktpreis und Preis am Hoftor für ein Stück.
        int discount=market>0?(int)Math.Round((market-price)*100/market,MidpointRounding.AwayFromZero):0;  // ↳ Preisvorteil in ganzen Prozent, bei Premiumpreisen negativ.
        int favour=Favorite(id,k)?RivalFirm.Favour:0;  // ↳ Lieblingsware wie an der Haustür.
        var patron=PatronOf(id);int away=patron==null?0:F.Day-patron.Last;  // ↳ Letzter Einkauf bei dir laut Kundenbuch.
        int neglect=patron==null||away>=RivalFirm.Absent?RivalFirm.Neglect:0;  // ↳ Ohne Einkauf bei dir seit drei Tagen oder überhaupt.
        int trust=TrustBonus(id),loyalty=Loyalty(id),memory=MemoryPoints(id,k);  // ↳ Bindung aus Wirkungsketten, Kundenbuch und Erinnerungen an deinen Hof, ohne Dorfleben ist memory null.
        string reason=new (int Part,string Text)[]{  // ↳ Reihenfolge entscheidet bei gleichen Anteilen.
            (neglect,patron==null?"noch nie bei dir eingekauft":$"seit {away} Tagen kein Einkauf bei dir"),  // ↳ Abwesenheit zuerst.
            (discount,$"{discount} % unter dem Marktpreis"),  // ↳ Dann der Preisvorteil.
            (favour,$"{Content.Goods[k].Name} ist Lieblingsware"),  // ↳ Dann die Lieblingsware.
            (-memory,memory<0?GateGrudge(id):""),  // ↳ Dann eine schlechte Erinnerung an deinen Hof, der Satz nur bei schlechter Erinnerung.
            (-trust,$"Vertrauen zu deinem Hof {TrustName(trust)}")}  // ↳ Zuletzt ein verstimmter Haushalt.
            .Where(x=>x.Part>0).OrderByDescending(x=>x.Part).Select(x=>x.Text).FirstOrDefault()??"";  // ↳ Ohne positiven Anteil kein Grund.
        return new(id,k,price,discount,favour,neglect,trust,loyalty,memory,reason);  // ↳ Nie gespeichert.
    }  // ↳ Ende von GatePullOf
    // Grund aus den Erinnerungen: die stärkste wirksame schlechte Erinnerung des Haushalts mit ihrer Zeile wie in der
    // Hofpost des Gedächtnisses, etwa „erinnert sich an „Kopfsalat · Übergabe abgesagt““. Nur gefragt, wenn sie den Zug stärkt.
    string GateGrudge(int id)=>Strongest(HomeCircle,HomeKey(id),-1) is {} n?$"erinnert sich an „{MemoryText(n)}“":"schlechte Erinnerung an deinen Hof";  // ↳ Höchstens 80 Zeichen im Beleg, die längste Ware mit der längsten Zeile passt.
    // Hat der Haushalt in den letzten sieben Tagen schon an einem Hoftor gekauft?
    bool GateRecent(int id)=>Neighbours.Any(f=>f.Firm?.Gate?.Any(g=>g.Household==id&&g.Day>F.Day-RivalFirm.Recent)==true);  // ↳ Höchstens eine Wechselmeldung je Haushalt und Woche.

    // Am Erntetag: Bis zur Hälfte der frischen Ernte geht am Hoftor an Haushalte, deren Zug größer ist als ihre Bindung,
    // der stärkste Zug zuerst. Jeder Haushalt kauft höchstens zwei Stück, so viele wie Bedarf, Vorratsplatz und Geldbörse
    // erlauben. Liefert die verkauften Stück, der Rest geht an den Regionalmarkt.
    internal int RivalGate(NeighbourFarm farm,string k,int units){  // ↳ Aus NeighbourDawn, vor dem Angebot am Regionalmarkt, und aus der Probe.
        if(farm.Firm is not {Closed:0} firm||!RivalsOn)return 0;  // ↳ Nur mit Betriebsbuch an der Börse und ohne Aufgabe.
        int left=units/2,sold=0;string good=Content.Goods[k].Name;  // ↳ Mindestens die Hälfte bleibt für den Regionalmarkt.
        var homes=Buyers.Select(a=>(Home:a,Pull:GatePullOf(farm,a.Id,k))).Where(x=>x.Pull.Buys)  // ↳ Nur Haushalte, die der Nachbar lockt.
            .OrderByDescending(x=>x.Pull.Pull-x.Pull.Bond).ThenBy(x=>x.Home.Id).ToArray();  // ↳ Der stärkste Zug zuerst, bei Gleichstand nach Haushalt.
        foreach(var (a,pull) in homes){  // ↳ Höchstens vier Haushalte.
            int afford=(int)Math.Min(RivalFirm.GateMax,decimal.Floor(a.Wallet/pull.Price));  // ↳ Höchstens zwei Stück, so viele, wie die Geldbörse trägt.
            int n=Math.Min(left,Math.Min(Demand(a.Id),afford));  // ↳ Dazu Rest der Hälfte und Bedarf mit Vorratsplatz.
            if(n<1)continue;  // ↳ Kein Bedarf, kein Platz oder kein Geld.
            decimal paid=pull.Price*n;  // ↳ Stückpreis mal Menge, auf den Cent.
            bool change=PatronOf(a.Id) is {} p&&F.Day-p.Last<=RivalFirm.Recent&&!GateRecent(a.Id);  // ↳ Dein Kunde der letzten Woche, noch ohne Kauf am Hoftor.
            Spend(a,paid,rival:true);  // ↳ Geldbörse und Haushaltsbuch wie bei jedem Einkauf.
            Ledger.Food.Add(new(a.Id,0,k,1,n,F.Day,F.Day+ShelfLife(k)-1){From=farm.Id+1});  // ↳ Vorrat ohne Charge deines Hofs, frisch geerntet in Güte Standard.
            Ledger.Neighbour+=n;Ledger.Bought[a.Id-2]+=n;  // ↳ Warenbuch der Haushalte und heutiger Bedarf wie bei einer Dorfrunde.
            firm.GateUnits+=n;firm.GateIncome+=paid;(firm.Gate??=[]).Add(new(F.Day,a.Id,k,n,paid,pull.Reason){Switch=change});  // ↳ Kasse und Betriebsbuch des Nachbarhofs.
            if(change)AddNotice($"{a.Name} kauft {good} jetzt bei {EstateName(farm.Id)}: {pull.Reason}.",BulletinKind.Market,Residence(a.Id).Id,"buyers");  // ↳ Kundenwechsel mit Grund, neu in der Hofpost.
            left-=n;sold+=n;  // ↳ Weiter mit dem nächsten Haushalt.
            if(left==0)break;  // ↳ Die Hälfte der Ernte ist verkauft.
        }  // ↳ Ende der Haushalte
        RivalGateTrim(firm);  // ↳ Ältere Verkäufe fallen aus dem Betriebsbuch.
        if(sold>0)Revision++;  // ↳ Spielstand und Fenster neu.
        return sold;  // ↳ Der Rest geht an den Regionalmarkt.
    }  // ↳ Ende von RivalGate
    // Verkäufe am Hoftor bleiben 28 Tage im Betriebsbuch, Summen seit Beginn bleiben erhalten.
    void RivalGateTrim(RivalFirm firm){  // ↳ Morgens und nach jedem Hoftor.
        if(firm.Gate==null)return;  // ↳ Ohne Verkauf nichts zu tun.
        firm.Gate.RemoveAll(g=>g.Day<=F.Day-RivalFirm.GateDays);  // ↳ Älter als 28 Tage.
        if(firm.Gate.Count==0)firm.Gate=null;  // ↳ Keine leere Liste im Spielstand.
    }  // ↳ Ende von RivalGateTrim
    // Stück, die ein Hof in den letzten sieben Tagen einschließlich heute am Hoftor verkaufte.
    public static int GateWeek(NeighbourFarm farm,int day)=>farm.Firm?.Gate?.Where(g=>g.Day>day-HouseholdBook.Week).Sum(g=>g.Units)??0;  // ↳ Für Fenster und Proben.
    // Jüngster Verkauf am Hoftor an einen Haushalt in den letzten sieben Tagen, mit Hof, oder null.
    public (NeighbourFarm Farm,GateSale Sale)? LastGate(int id)=>Neighbours.SelectMany(f=>(f.Firm?.Gate??[]).Select(g=>(Farm:f,Sale:g)))  // ↳ Alle Höfe.
        .Where(x=>x.Sale.Household==id&&x.Sale.Day>F.Day-HouseholdBook.Week).OrderByDescending(x=>x.Sale.Day).ThenBy(x=>x.Farm.Id)  // ↳ Neuester zuerst.
        .Select(x=>((NeighbourFarm,GateSale)?)x).FirstOrDefault();  // ↳ Für Hofbuch und Proben.

    // Ladeprüfung über die Bücher hinweg: Stück am Hoftor aller Höfe gleich dem Zugang im Warenbuch der Haushalte, je
    // Haushalt und Tag im Haushaltsbuch genau die Beträge am Hoftor, und Vorrat vom Nachbarn nur aus einem Hoftorverkauf.
    internal static bool ValidGate(State s){  // ↳ Nach Haushaltsbuch und Warenbuch.
        var farms=s.Intelligence?.Farms?.Where(n=>n?.Firm!=null).ToArray()??[];  // ↳ Höfe mit Betriebsbuch.
        var sales=farms.SelectMany(n=>(n.Firm!.Gate??[]).Where(g=>g!=null).Select(g=>(Farm:n.Id,Sale:g))).ToArray();  // ↳ Gespeicherte Verkäufe der letzten 28 Tage.
        if(farms.Sum(n=>n.Firm!.GateUnits)!=(s.Flow?.Neighbour??0))return false;  // ↳ Jedes Stück vom Hoftor steht im Warenbuch der Haushalte.
        int day=s.Farm.Day;var spent=s.Budgets?.Entries.Where(e=>e!=null).ToArray()??[];  // ↳ Haushaltsbuch der letzten 14 Tage.
        foreach(var e in spent)if(e.Rival!=sales.Where(x=>x.Sale.Day==e.Day&&x.Sale.Household==e.Household).Sum(x=>x.Sale.Paid))return false;  // ↳ Ausgaben bei Nachbarhöfen genau aus dem Hoftor.
        foreach(var (_,g) in sales)if(g.Day>day-HouseholdBook.Days&&!spent.Any(e=>e.Day==g.Day&&e.Household==g.Household))return false;  // ↳ Kein Verkauf ohne Eintrag im Haushaltsbuch.
        foreach(var item in s.Flow?.Food??[])  // ↳ Vorrat der Haushalte.
            if(item!=null&&item.From>0&&item.Bought>day-RivalFirm.GateDays&&  // ↳ Vom Nachbarn und noch im Betriebsbuch.
               !sales.Any(x=>x.Farm==item.From-1&&x.Sale.Day==item.Bought&&x.Sale.Household==item.Household&&x.Sale.K==item.K&&x.Sale.Units>=item.N))return false;  // ↳ Passender Verkauf am Hoftor.
        return true;  // ↳ Alle Bücher passen zusammen.
    }  // ↳ Ende von ValidGate
}  // ↳ Ende von Valley
