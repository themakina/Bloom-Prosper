using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public sealed record Grocery(int Household,int Lot,string K,int Q,int N,int Bought,int Until)  // ↳ Definiert den Datensatz Grocery
{  // ↳ Beginn von Grocery
    // BP-086.03: 0 für Ware deines Hofs aus Charge Lot, 1 bis 3 für Ware vom Hoftor eines Nachbarhofs ohne Charge.
    [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)] public int From {get;init;}  // ↳ Ältere Spielstände kennen nur Ware deines Hofs.
}  // ↳ Ende von Grocery
public sealed record StandBid(int Person,int Units,decimal Limit,double Metres,int Fresh,int Likes,int Supplies,string Reason)  // ↳ Definiert den Datensatz StandBid
{  // ↳ Beginn von StandBid
    public bool Accepts=>Reason=="";  // ↳ Accepts liefert Reason==""
    // Aufschlag oder Abschlag in Prozent aus dem Vertrauen des Haushalts.
    public int Trust {get;init;}  // ↳ Definiert die Eigenschaft Trust vom Typ int
    public int DemandBoost {get;init;}  // ↳ Definiert die Eigenschaft DemandBoost vom Typ int
    public int Taste {get;init;}  // ↳ Zeigt den tatsächlich wirksamen Geschmacksanteil an diesem Gebot.
    public int Memory {get;init;}  // ↳ Prozentpunkte aus den Erinnerungen des Haushalts an den Hof und diese Ware (BP-083.05).
    internal int BidPoints {get;init;}  // ↳ Definiert die Eigenschaft BidPoints vom Typ int
    internal double Wait {get;init;}  // ↳ Definiert die Eigenschaft Wait vom Typ double
    public int Loyal {get;init;}  // ↳ Definiert die Eigenschaft Loyal vom Typ int
    // Prozentpunkte für ein gültiges Schausiegel des Erzeugnisses.
    public int Seal {get;init;}  // ↳ Definiert die Eigenschaft Seal vom Typ int
    // Prozentpunkte für einen laufenden Schwerpunkt des Hofs in der Schauklasse des Erzeugnisses.
    public int Focus {get;init;}  // ↳ Definiert die Eigenschaft Focus vom Typ int
}  // ↳ Ende von StandBid

public sealed record StandSheet(IReadOnlyList<StandBid> Bids,IReadOnlyDictionary<int,Trade> Deals,Trade? Preferred);  // ↳ Definiert den Datensatz StandSheet

// Percentage points relative to the market value of the complete lot.
// A sixth unit of household need is possible only during regional scarcity.
internal static class StandPricing  // ↳ Definiert die Klasse StandPricing
{  // ↳ Beginn von StandPricing
    internal const int Preference=21, Need=3;  // ↳ Legt Preference, Need vom Typ int an
    internal const decimal MaxUnit=200m;  // ↳ Initialisiert MaxUnit mit 200m
    internal static int NormalCap(bool liked)=>124+(liked?Preference:0);  // ↳ NormalCap liefert 124+(liked?Preference:0)
    internal static int AgreementCap(bool liked)=>NormalCap(liked)+Need+DryLedger.TrustLimit;  // ↳ AgreementCap liefert NormalCap(liked)+Need+DryLedger.TrustLimit

    internal static int Basic(int fresh,int preference,int needed,int stored,double metres)=>  // ↳ Basic liefert 97+preference+fresh*12/100…
        97+preference+fresh*12/100+Need*needed-4*stored-(int)Math.Min(14,metres*.25);  // ↳ Verknüpft die Teilausdrücke mit -
}  // ↳ Ende von StandPricing

public sealed partial class Valley  // ↳ Definiert die Klasse Valley
{  // ↳ Beginn von Valley
    // Bounded household inventory. Only the regional outlets can forward
    // bulk purchases. A direct, individually priced sale needs a real buyer.
    public const int CupboardSize=6;  // ↳ Initialisiert CupboardSize mit 6
    public int Pantry(int id)=>S.Flow?.Food.Where(x=>x.Household==id).Sum(x=>x.N)??0;  // ↳ Pantry liefert S.Flow?.Food.Where(x… oder ersatzweise 0
    public int Consumption(int id)=>id switch{2=>3,3=>2,4=>1,5=>2,_=>0};  // ↳ Consumption liefert den passenden Fall für id
    void ReceiveFood(int id,IEnumerable<(Lot lot,int n)> stock,bool regional){  // ↳ Definiert die Aktion ReceiveFood
        int space=CupboardSize-Pantry(id);  // ↳ Initialisiert space mit CupboardSize-Pantry(id)
        foreach(var (l,n) in stock){  // ↳ Setzt ReceiveFood fort
            int stored=Math.Min(space,n);  // ↳ Initialisiert stored mit den kleineren Wert aus (space,n)
            if(stored>0)Ledger.Food.Add(new(id,l.Origin,l.K,l.Q,stored,F.Day,l.Until));  // ↳ Ergänzt new(id,l.Origin,l.K,l.Q,stored,F… in Ledger.Food, falls stored>0
            NoteServed(id,n,l.Q);  // ↳ Ruft NoteServed auf
            Ledger.Purchases+=n;  // ↳ Ergänzt Ledger.Purchases um n
            if(regional)Ledger.Forwarded+=n-stored;  // ↳ Ergänzt Ledger.Forwarded um n-stored, falls regional
            else if(n>stored)throw new InvalidOperationException("Vorratsplatz fehlt.");  // ↳ Sonst gilt die Bedingung n>stored
            space-=stored;  // ↳ Zieht stored von space ab
        }  // ↳ Ende von ReceiveFood
    }  // ↳ Ende von ReceiveFood
    // Am Abend essen die Haushalte, die Ware mit der frühesten Frist zuerst, gleich ob von dir oder vom Hoftor eines
    // Nachbarhofs. Was danach abläuft, verdirbt.
    void Meals(){  // ↳ Definiert die Aktion Meals
        for(int id=2;id<=5;id++){  // ↳ Wiederholt den Schritt, solange id<=5
            int need=Consumption(id);  // ↳ Initialisiert need mit Consumption(id)
            foreach(var food in Ledger.Food.Where(x=>x.Household==id).OrderBy(x=>x.Until).ThenBy(x=>x.Lot).ToArray()){  // ↳ Verarbeitet jedes food aus Ledger.Food.Where(x=>x.Household==id)…
                if(need==0)break;  // ↳ Verlässt den aktuellen Fall oder die Schleife, falls need==0
                int n=Math.Min(need,food.N);  // ↳ Initialisiert n mit den kleineren Wert aus (need,food.N)
                need-=n;Ledger.Used+=n;  // ↳ Zieht n von need ab
                int index=Ledger.Food.IndexOf(food);  // ↳ Initialisiert index mit Ledger.Food.IndexOf(food)
                if(n==food.N)Ledger.Food.RemoveAt(index);else Ledger.Food[index]=food with{N=food.N-n};  // ↳ Ruft Ledger.Food.RemoveAt mit index auf, falls n==food.N
            }  // ↳ Ende von Schleife über Ledger.Food.Where(x=>x…
        }  // ↳ Ende von Zählschleife
        MemorizeSpoiled(Ledger.Food.Where(g=>g.Until<=F.Day));  // ↳ Fast abgelaufen gekaufte Ware, die jetzt verdirbt, wird zur Beschwerde des Haushalts (BP-083.05).
        Ledger.Discarded+=Ledger.Food.Where(g=>g.Until<=F.Day).Sum(g=>g.N);  // ↳ Ergänzt Ledger.Discarded um Ledger.Food.Where(g=>g.Until<…
        Ledger.Food.RemoveAll(g=>g.Until<=F.Day);  // ↳ Ruft Ledger.Food.RemoveAll mit g=>g.Until<=F.Day auf
    }  // ↳ Ende von Meals
    static bool ValidMeals(State s,Logistics p){  // ↳ Definiert ValidMeals mit Rückgabetyp bool
        if(p.Food.Count>4*CupboardSize||p.Purchases<0||p.Neighbour<0||p.Used<0||p.Discarded<0||p.Forwarded<0||  // ↳ Zähler nie negativ, Käufe am Hoftor eingeschlossen.
           p.Food.Any(g=>g.Household is <2 or >5||g.N is <1 or >CupboardSize||  // ↳ Ruft p.Food.Any auf
               (g.From==0?g.Lot<1||g.Lot>=s.Farm.Next:g.From is <0 or >NeighbourFarm.Count||g.Lot!=0||g.Q!=1||!Content.Crop(g.K))||  // ↳ Charge deines Hofs oder Feldfrucht vom Hoftor in Güte Standard ohne Charge.
               g.Q is <0 or >2||!Produce(g.K)||g.Bought<1||g.Bought>s.Farm.Day||g.Until<s.Farm.Day||g.Until-g.Bought>365))return false;  // ↳ Ergänzt die Argumente von p.Food.Any
        return p.Food.GroupBy(g=>g.Household).All(group=>group.Sum(g=>g.N)<=CupboardSize)&&  // ↳ Liefert p.Food.GroupBy(g=>g.Household).All(group…
            p.Food.Where(g=>g.From>0).Sum(g=>g.N)<=p.Neighbour&&  // ↳ Vorrat vom Hoftor nie über die dort gekauften Stück.
            (long)p.Purchases+p.Neighbour==(long)p.Used+p.Discarded+p.Forwarded+p.Food.Sum(g=>g.N)&&p.Purchases<=p.Sales;  // ↳ Jedes Stück bei dir oder am Hoftor ist gegessen, verdorben, weitergegeben oder im Vorrat.
    }  // ↳ Ende von ValidMeals

    // Only the input price is a player's choice. Each household weighs the
    // same lots that would be dispatched, its current needs and its walk.
    public IReadOnlyList<StandBid> Bids(int id,string k,int q,int n,decimal ask)=>HouseholdBids(id,k,q,n,ask,out _);  // ↳ Die reine Gebotsabfrage behält ihren bisherigen Aufruf.
    IReadOnlyList<StandBid> HouseholdBids(int id,string k,int q,int n,decimal ask,out List<int>? selected){  // ↳ Der Preisvergleich übernimmt die bereits für die Frische ausgewählten Stücke.
        selected=null;  // ↳ Eine gesperrte Abfrage liefert keine verwendbare Auswahl.
        if(By(id) is not {Kind:"stand",Owner:0} stand||!Produce(k)||q is <0 or >2||n is <1 or >24||  // ↳ Liefert [], falls By(id) is not {Kind:"stand",Owner:0}…
            !Euro.Valid(ask)||AvailableStock(k,q)<n||IngredientHeld(k,q))return [];  // ↳ Ergänzt die Bedingung By(id) is not {Kind:"stand",Owner:0}…
        selected=Allocate(k,q,n);  // ↳ Eine gemeinsame Chargenfolge für alle Haushalte und deren spätere Zusagen.
        var lots=selected.Select(key=>FindLot(key)!).ToArray();  // ↳ Die Frische ergibt sich aus genau diesen Stücken.
        if(lots.Length!=n)return [];  // ↳ Liefert [], falls lots.Length!=n
        int taste=lots.Sum(TastePercent)/n;  // ↳ Jedes zugeteilte Stück zählt einmal, Bruchteile eines Prozentpunkts entfallen zur Null.
        var age=lots.Sum(FreshPercent)/n;  // ↳ Initialisiert age mit lots.Sum(FreshPercent)/n
        decimal market=Game.Value(k,q,n);  // ↳ Initialisiert market mit Game.Value(k,q,n)
        var offers=new List<StandBid>();  // ↳ Initialisiert offers mit ein neues Objekt vom Typ List<StandBid>
        int seal=Seal(k),focus=Focus(k);  // ↳ Legt seal, focus vom Typ int an
        foreach(var a in Buyers){  // ↳ Verarbeitet jedes a aus Buyers
            int same=S.Flow?.Food.Where(x=>x.Household==a.Id&&x.K==k).Sum(x=>x.N)??0;  // ↳ Initialisiert same mit S.Flow?.Food.Where(x… oder ersatzweise 0
            int demand=Demand(a.Id),like=Favorite(a.Id,k)?StandPricing.Preference:0;  // ↳ Legt demand, like vom Typ int an
            var route=CustomerPath(a,stand);  // ↳ Initialisiert route mit CustomerPath(a,stand)
            double distance=route?.Metres??0;  // ↳ Initialisiert distance mit route?.Metres oder ersatzweise 0
            int basic=StandPricing.Basic(age,like,demand,same,distance);  // ↳ Initialisiert basic mit StandPricing.Basic(age,like,demand,same…
            // Do not let a negative relationship create more headroom for the
            // daily focus, or a positive one displace an earned demand bonus.
            int boost=DemandPull(k,like>0,basic);  // ↳ Initialisiert boost mit DemandPull(k,like>0,basic)
            int trust=TrustBonus(a.Id),loyal=Loyalty(a.Id);  // ↳ Legt trust, loyal vom Typ int an
            int points=basic+boost+trust+loyal+seal+focus;  // ↳ Initialisiert points mit basic+boost+trust+loyal+seal+focus
            int flavour=taste<=0?taste:Math.Min(taste,Math.Max(0,TasteCeiling(a.Id,k)-points));  // ↳ Die bereits für Altzusagen geltende Gebotsgrenze bleibt auch bei ausgezeichneter Ware verbindlich.
            points+=flavour;  // ↳ Ein gemeinsamer Faktor verhindert einen zweiten Aufschlag auf bereits gerundete Preise.
            int memory=MemoryPoints(a.Id,k);  // ↳ Erinnerungen des Haushalts an den Hof und an diese Ware, höchstens sechs Punkte in jede Richtung (BP-083.05).
            points+=memory;  // ↳ Nach dem Geschmack, so bleibt dessen Anteil unverändert und die Grenze StandCeiling hält.
            decimal value=Euro.Round(market*points/100);  // ↳ Initialisiert value mit den gerundeten Wert aus (market*points/100)
            decimal budget=Math.Min(value,a.Wallet);  // ↳ Initialisiert budget mit den kleineren Wert aus (value,a.Wallet)
            decimal limit=Math.Min(StandPricing.MaxUnit,decimal.Floor(budget*100/n)/100);  // ↳ Initialisiert limit mit den kleineren Wert aus (StandPricing.MaxUnit,decimal.Floor…
            string reason=route==null?"Kein Zugang":demand<n?"Vorrat reicht":a.Wallet<ask*n?"Etat zu klein":  // ↳ Initialisiert reason mit je nach route==null entweder "Kein Zugang" oder demand<n?"Vorrat…
                limit<ask?"Preis zu hoch":"";  // ↳ Verknüpft die Teilausdrücke mit <
            offers.Add(new(a.Id,demand,limit,distance,age,like,same,reason){Wait=route?.Seconds??0,Trust=trust,DemandBoost=boost,Loyal=loyal,Seal=seal,Focus=focus,Taste=flavour,Memory=memory,BidPoints=points});  // ↳ Ergänzt new(a.Id,demand,limit,distance… in offers
        }  // ↳ Ende von Schleife über Buyers
        return offers.OrderByDescending(x=>x.Accepts).ThenByDescending(x=>x.Limit).ThenBy(x=>x.Metres).ThenBy(x=>x.Person).ToArray();  // ↳ Liefert ein Array aus offers.OrderByDescending(x=>x.Accepts)…
    }  // ↳ Ende von Bids
    // One quote for the whole comparison. There is no cache in the
    // simulation: Ship obtains a new quote for the actual selected customer.
    public bool SellerAvailable(bool staff)=>CanSell(staff?Helper:Player,staff);  // ↳ Eine Vormerkung kann die Übergabe bereits vor dem nächsten Zeitschritt blockieren.
    public StandSheet CompareStand(int id,string key,int q,int units,bool staff,decimal ask){  // ↳ Definiert CompareStand mit Rückgabetyp StandSheet
        var bids=HouseholdBids(id,key,q,units,ask,out var selected);  // ↳ Die Gebotsliste und die Ladung stammen aus derselben Prüfung.
        var deals=new Dictionary<int,Trade>();  // ↳ Initialisiert deals mit ein neues Objekt vom Typ Dictionary<int,Trade>
        Trade? preferred=null;  // ↳ Initialisiert preferred mit null
        var seller=staff?Helper:Player;  // ↳ Initialisiert seller mit je nach staff entweder Helper oder Player
        if(selected!=null&&bids.Any(b=>b.Accepts)&&CanSell(seller,staff)&&units<=TransportLimit(staff)&&  // ↳ Nur lieferbare Gebote erhalten eine Entnahmevorschau.
           SellerPath(seller,By(id)!) is {} walk){  // ↳ Ruft SellerPath auf
            var load=new TradeLoad(selected);  // ↳ Alle Käufer vergleichen dieselbe Ladung, ohne sie mehrfach zu kopieren.
            foreach(var bid in bids){  // ↳ Verarbeitet jedes bid aus bids
                decimal price=ask==0?bid.Limit:ask;  // ↳ Initialisiert price mit je nach ask==0 entweder bid.Limit oder ask
                if(!bid.Accepts||price<=0||price>bid.Limit)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls !bid.Accepts||price<=0||price>bid.Limit
                double minutes=(Math.Max(walk.Seconds,bid.Wait)+Duration("sell"))*ClockRate;  // ↳ Initialisiert minutes mit (Math.Max(walk.Seconds,bid.Wait)+Duration…
                var deal=new Trade(id,bid.Person,key,q,units,price*units,walk.Metres,minutes,staff)  // ↳ Initialisiert deal mit ein neues Objekt vom Typ Trade
                    {UnitPrice=price,SelectedBuyer=bid.Person,BidPoints=bid.BidPoints,Load=load};  // ↳ Auch bei unverändertem Gebot muss die bestätigte Herkunft stimmen.
                deals.Add(bid.Person,deal);  // ↳ Ergänzt bid.Person in deals
                if(preferred==null&&ask>0)preferred=deal with{SelectedBuyer=0};  // ↳ Setzt preferred auf eine Kopie von deal mit angepassten Werten, falls preferred==null&&ask>0
            }  // ↳ Ende von Schleife über bids
        }  // ↳ Ende von Bedingung bids.Any(b=>b.Accepts)&&CanSell…
        return new(bids,deals,preferred);  // ↳ Liefert eine neue Instanz mit (bids,deals,preferred)
    }  // ↳ Ende von CompareStand

    // Acceptance survives midnight. Never allow a forged price above the
    // strongest possible individual bid, even when reloading a night trip.
    internal bool AgreedAtStand(TaskOrder sale,Site stand,decimal market){  // ↳ Definiert AgreedAtStand mit Rückgabetyp bool
        if(stand.Kind!="stand"||stand.Owner!=0||sale.Buyer is <2 or >5||!Euro.Valid(sale.UnitPrice))return false;  // ↳ Liefert false, falls stand.Kind!="stand"||stand.Owner!…
        decimal due=sale.UnitPrice*sale.Units;  // ↳ Initialisiert due mit sale.UnitPrice*sale.Units
        if(!sale.Direct)return sale.BidPoints==0&&due<=market+Bonus(sale,market);  // ↳ Liefert sale.BidPoints==0&&due<=market+Bonus(sale…, falls !sale.Direct
        // Legacy tasks predate the two weather-related modifiers. Never give
        // such a task new price headroom just because the format was extended.
        int limit=sale.BidPoints==0?  // ↳ Initialisiert limit mit je nach sale.BidPoints==0 entweder StandPricing… oder sale.BidPoints
            StandPricing.NormalCap(Favorite(sale.Buyer,sale.K))+LoyaltyBound(sale.Buyer):sale.BidPoints;  // ↳ Verknüpft die Teilausdrücke mit +
        if(limit<=0||limit>StandCeiling(sale.Buyer,sale.K)||sale.UnitPrice>StandPricing.MaxUnit)return false;  // ↳ Liefert false, falls limit<=0||limit>StandCeiling(sale.Buyer…
        return sale.Request==0&&sale.Cents&&sale.Units<=CupboardSize-Pantry(sale.Buyer)&&  // ↳ Liefert sale.Request==0&&sale.Cents&&sale.Units<…
            due<=Euro.Round(market*limit/100);  // ↳ Verknüpft die Teilausdrücke mit <=
    }  // ↳ Ende von AgreedAtStand
}  // ↳ Ende von Valley
