using Bloom;
namespace Tal;

// BP-065.03 · The garden centre buys from seven suppliers, and each one needs its own time for a delivery.
// Ordered packs are on the road until the morning they are due. Snow holds every delivery back for a day.
// From the second season on, one supplier runs short for a few days in its busy season. Lead times, the
// snow rule and the shortages are game assumptions, not a model of real trade.
public sealed record Supplier(string Key,string Article,string Name,int Days,int Rush,SupplyKind[] Kinds)
{
    public string The=>Article+" "+Name;
    public string Range=>string.Join(", ",Kinds);
}
// Packs of one article on the road and the morning they are due.
public sealed record Inbound(string Key,int Units,int Due);
// The supplier delivers nothing from the morning of From up to and including the morning of Until.
public sealed record Shortage(Supplier Supplier,int From,int Until);
// What a rack can expect. Next is the morning of the earliest delivery, 0 when nothing is missing.
public sealed record SupplyOutlook(Supplier Supplier,int OnOrder,int Next,int Units,Shortage? Gap,bool Snow);
public sealed record SupplyRow(Supplier Supplier,int OnOrder,int Next,Shortage? Gap,bool Snow,string Status)
{
    // Offer days or a clearance of this supplier, running today or starting tomorrow (Bargains.cs).
    public Bargain? Deal {get;init;}
}

public sealed partial class Valley
{
    public static readonly Supplier[] Suppliers=[
        new("saat","Das","Saatguthaus",1,0,[SupplyKind.Saatgut,SupplyKind.Großpackungen]),
        new("land","Der","Landhandel",1,3,[SupplyKind.Garten,SupplyKind.Tierbedarf]),
        new("glas","Die","Glashütte",2,2,[SupplyKind.Küche]),
        new("bau","Der","Baustoffhandel",2,1,[SupplyKind.Bauteile]),
        new("stauden","Die","Staudengärtnerei",2,0,[SupplyKind.Kräuter,SupplyKind.Blütenstauden,SupplyKind.Kübelpflanzen]),
        new("baumschule","Die","Baumschule",3,2,[SupplyKind.Obstbäume,SupplyKind.Gehölze,SupplyKind.Sträucher]),
        new("werkzeug","Die","Werkzeugschmiede",3,-1,[SupplyKind.Werkzeuge])
    ];
    static readonly Dictionary<SupplyKind,Supplier> Sources=
        Suppliers.SelectMany(s=>s.Kinds.Select(kind=>(kind,s))).ToDictionary(p=>p.kind,p=>p.s);
    public static Supplier SupplierOf(string key)=>Sources[RangeGoods[key].Kind];
    // A postponed delivery is due at most this many mornings ahead: the longest shortage plus the morning after.
    public const int MaxSupplyDelay=4;
    public static int ShortageDays(int seasonLength)=>2+seasonLength/14;

    // One shortage in every season but the very first. It hits a supplier in its busy season: seed and
    // perennials in spring, building material in summer, jars and trees in autumn, feed and compost in
    // winter. It starts on the third day of the season at the earliest, so that the notice two days
    // ahead falls into the same season.
    public Shortage? ShortageOfSeason(int quarter){
        if(quarter<1)return null;
        var busy=Suppliers.Where(s=>s.Rush==quarter%4).ToArray();
        if(busy.Length==0)return null;
        int length=F.Options.Length,days=ShortageDays(length);
        uint draw=Mix(S.Seed,quarter*613+29);
        int from=F.Day-F.Calendar+quarter*length+2+(int)(draw%(uint)(length-days-2));
        return new(busy[(int)((draw>>8)%(uint)busy.Length)],from,from+days-1);
    }
    public Shortage? ShortageOn(int day){
        int calendar=F.Calendar+day-F.Day;
        return calendar>=0&&ShortageOfSeason(calendar/F.Options.Length) is {} gap&&day>=gap.From&&day<=gap.Until?gap:null;
    }
    // The shortage of this season while it is still ahead or running.
    public Shortage? ShortageAhead=>ShortageOfSeason(F.Calendar/F.Options.Length) is {} gap&&gap.Until>=F.Day?gap:null;

    // The morning on which a delivery due on that day really arrives. Tomorrow's weather is the forecast.
    int Expected(Supplier from,int due){
        int day=Math.Max(due,F.Day+1);
        if(day==F.Day+1&&F.Forecast=="snow")day++;
        if(ShortageOn(day) is {} gap&&gap.Supplier==from)day=gap.Until+1;
        return day;
    }
    public IReadOnlyList<Inbound> OnTheRoad=>S.Retail?.Incoming??(IReadOnlyList<Inbound>)[];
    public int OnOrder(string key)=>OnTheRoad.Where(s=>s.Key==key).Sum(s=>s.Units);
    int OpenNeed(string key)=>S.Retail?.Shelves.GetValueOrDefault(key) is {} stock?stock.Sold+stock.Village-stock.Restocked:0;
    public SupplyOutlook Outlook(string key){
        var from=SupplierOf(key);
        int next=0,units=0,ordered=0;
        bool snow=false;
        void Add(int due,int n){
            int day=Expected(from,due);
            if(next!=0&&day>next)return;
            units=day==next?units+n:n;next=day;
            snow=due<=F.Day+1&&F.Forecast=="snow";
        }
        foreach(var load in OnTheRoad.Where(s=>s.Key==key)){ordered+=load.Units;Add(load.Due,load.Units);}
        // Whatever is still missing goes out with tonight's order.
        int open=OpenNeed(key)-ordered;
        if(open>0)Add(F.Day+from.Days,Math.Min(open,RangeGoods[key].Refill));
        var gap=ShortageAhead is {} ahead&&ahead.Supplier==from&&ahead.From<=F.Day+2?ahead:null;
        return new(from,ordered,next,units,gap,next!=0&&snow);
    }
    public string DayName(int day)=>(day-F.Day) switch{<=0=>"heute",1=>"morgen früh",2=>"übermorgen",var n=>$"in {n} Tagen"};
    // One sentence for every place that used to promise goods for the next morning.
    public string RestockNote(string key){
        var o=Outlook(key);
        if(o.Next==0)return "";
        if(o.Gap is {} gap&&o.Next>gap.Until)
            return $"Lieferengpass bis Tag {gap.Until} · Nachschub {DayName(o.Next)}.";
        if(o.Snow)return $"Schnee hält die Lieferung auf. Nachschub {DayName(o.Next)}.";
        return $"Nachschub {DayName(o.Next)} · {o.Units} Stück.";
    }
    // The short form for the catalogue: who delivers the article and when the rack is filled again.
    public string SupplyLine(string key){
        var o=Outlook(key);
        if(o.Next==0)return o.Supplier.Name+" · "+(o.Gap is {} ahead?ahead.From<=F.Day?$"Engpass bis Tag {ahead.Until}":$"Engpass ab Tag {ahead.From}":
            o.Supplier.Days==1?"liefert über Nacht":$"liefert in {o.Supplier.Days} Tagen");
        if(o.Gap is {} gap&&o.Next>gap.Until)return $"Engpass · Nachschub {DayName(o.Next)}";
        return o.Snow?$"Schnee · Nachschub {DayName(o.Next)}":$"Nachschub {DayName(o.Next)} · {o.Units} Stück";
    }
    // The delivery board of the garden centre, one row per supplier. Next includes tonight's order.
    public IEnumerable<SupplyRow> SupplyBoard(){
        var ahead=ShortageAhead;
        var racks=S.Retail?.Shelves.Keys.Select(Outlook).Where(o=>o.Next!=0).ToArray()??[];
        foreach(var from in Suppliers){
            var own=racks.Where(o=>o.Supplier==from).ToArray();
            var gap=ahead!=null&&ahead.Supplier==from&&ahead.From<=F.Day+2?ahead:null;
            bool snow=own.Any(o=>o.Snow);
            var deal=Bargains.Where(b=>b.Supplier==from).MaxBy(b=>b.Percent)??BargainsAhead.FirstOrDefault(b=>b.Supplier==from);
            string status=gap!=null&&gap.From<=F.Day?$"Engpass bis Tag {gap.Until}":gap!=null?$"Engpass ab Tag {gap.From}":
                snow?"Schnee · einen Tag später":deal!=null&&deal.From>F.Day?deal.Clearance?"Saisonschluss ab morgen":"Angebot ab morgen":
                deal!=null?$"{(deal.Clearance?"Saisonschluss":"Angebot")} {deal.Percent} %":
                from.Days==1?"liefert über Nacht":$"liefert in {from.Days} Tagen";
            yield return new(from,own.Sum(o=>o.OnOrder),own.Length==0?0:own.Min(o=>o.Next),gap,snow,status){Deal=deal};
        }
    }
    // The loads on the road with the morning they are expected, earliest first.
    public IEnumerable<(Inbound Load,int Day)> Arrivals()=>OnTheRoad
        .Select(s=>(s,Expected(SupplierOf(s.Key),s.Due))).OrderBy(p=>p.Item2).ThenBy(p=>p.s.Key,StringComparer.Ordinal);
    // One line for the market mailbox on the morning it matters. Without a ledger the farm has not used the market yet.
    public string? SupplyNews(){
        if(S.Retail==null)return null;
        if(ShortageAhead is {} gap){
            string range=string.Join(", ",gap.Supplier.Kinds);
            // When, who and which departments come first: the mailbox card shows only the first two lines.
            if(gap.From==F.Day+2)return $"Lieferengpass von Tag {gap.From} bis Tag {gap.Until} · {gap.Supplier.The} ({range}) liefert dann nicht. Was im Regal steht, bleibt zu kaufen.";
            if(gap.From==F.Day)return $"Lieferengpass bis Tag {gap.Until} · {gap.Supplier.The} ({range}) liefert nicht. Was im Regal steht, bleibt zu kaufen.";
        }
        if(F.Weather=="snow"&&OnTheRoad.Count>0)return "Schnee · Die Lieferwagen kommen heute nicht ins Tal. Nachschub für den Fachmarkt frühestens morgen früh.";
        return null;
    }

    void RestockRetail(){
        if(S.Retail is not {} shop)return;
        ExpireReceipts(shop);
        var road=shop.Incoming??[];
        // Every night the retailer orders what the racks lack and what is not on the road yet.
        foreach(var (key,stock) in shop.Shelves.OrderBy(p=>p.Key,StringComparer.Ordinal)){
            int open=stock.Sold+stock.Village-stock.Restocked-road.Where(s=>s.Key==key).Sum(s=>s.Units);
            int units=Math.Min(open,RangeGoods[key].Refill);
            if(units>0)road.Add(new(key,units,F.Day+SupplierOf(key).Days-1));
        }
        bool snow=F.Weather=="snow";
        var gap=ShortageOn(F.Day);
        List<Inbound> waiting=[];
        // The suppliers whose vans reach the dispatch gate this morning (Preorders.cs).
        HashSet<string> vans=[];
        foreach(var load in road.OrderBy(s=>s.Due).ThenBy(s=>s.Key,StringComparer.Ordinal)){
            if(load.Due>F.Day){waiting.Add(load);continue;}
            if(snow){waiting.Add(load with{Due=F.Day+1});continue;}
            if(gap!=null&&gap.Supplier==SupplierOf(load.Key)){waiting.Add(load with{Due=gap.Until+1});continue;}
            decimal wholesale=Euro.Round(ListPrice(load.Key,1)*.65m);
            if(wholesale<=0)continue;
            // The retailer pays on delivery. What the till cannot cover goes back and is ordered again.
            int units=(int)Math.Min(load.Units,decimal.Floor(shop.Capital/wholesale));
            var stock=shop.Shelves[load.Key];
            stock.Restocked+=units;
            stock.Cost+=wholesale*units;shop.Capital-=wholesale*units;
            if(units>0)vans.Add(SupplierOf(load.Key).Key);
        }
        SettlePreorders(shop,vans);
        shop.Docked=vans.Count==0?null:[..Suppliers.Select(s=>s.Key).Where(vans.Contains)];
        // One entry per article and morning, in a fixed order. An empty road is not stored.
        shop.Incoming=waiting.Count==0?null:[..waiting.GroupBy(s=>(s.Due,s.Key))
            .Select(g=>new Inbound(g.Key.Key,g.Sum(s=>s.Units),g.Key.Due))
            .OrderBy(s=>s.Due).ThenBy(s=>s.Key,StringComparer.Ordinal)];
    }
    bool ValidSupply(RetailLedger shop){
        if(shop.Incoming is not {} road)return true;
        if(road.Count==0)return false;
        for(int i=0;i<road.Count;i++){
            var load=road[i];
            if(load is not {Key:not null,Units:>0}||!shop.Shelves.ContainsKey(load.Key)||
               load.Due<=F.Day||load.Due>F.Day+MaxSupplyDelay)return false;
            if(i>0&&(road[i-1].Due>load.Due||road[i-1].Due==load.Due&&string.CompareOrdinal(road[i-1].Key,load.Key)>=0))return false;
        }
        return road.GroupBy(s=>s.Key).All(g=>g.Sum(s=>(long)s.Units)<=OpenNeedOf(shop.Shelves[g.Key]));
    }
    static int OpenNeedOf(RetailStock stock)=>stock.Sold+stock.Village-stock.Restocked;
}
