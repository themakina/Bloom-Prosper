using Bloom;
using static Bloom.Result;
namespace Tal;

// Lot is the only inventory. These snapshots are for provenance and never grant stock.
public sealed record Ingredient(int Lot,int Source,string K,int Q,int N,int Day,string? Cultivar);
public sealed record DeliveryEntry(int Day,int Place,int Buyer,int Staff,string Purpose,decimal Value,
    Ingredient[] Goods,Ingredient[] Inputs);
public sealed class Logistics
{
    public Dictionary<int,ColdRoom> Rooms=[];
    public Dictionary<int,List<Ingredient>> Inputs=[];
    public List<DeliveryEntry> Receipts=[];
    public List<EnergyDay> Meter=[];
    [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public CompostBin? Bin;
    [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public List<RouteSheet>? Book;
    public Freight? Trip;
    public List<Grocery> Food=[];
    public int Purchases,Used,Discarded,Forwarded;
    public int[] Bought=new int[4];
    public decimal Paid,Energy,SelfUsed,Turnover;
    public int Sales,Transfers,Lost;
}
public sealed class ColdRoom
{
    public int Racks,Mode=1,Ceiling=200;
    public bool Solar;
    public decimal Paid;
    public int ExtraDays;
}
public sealed record EnergyDay(int Day,decimal Usage,decimal Solar,decimal Cost,int Extra,int Stopped);
public sealed record NightQuote(int Site,int Eligible,decimal Load,decimal Sun,decimal Cost,int Extra,bool Enabled,string Reason)
{
    public decimal Grid=>Load-Sun;
    public int Saved {get;init;}
    public decimal Available {get;init;}
}

public sealed record CoolingChoice(NightQuote Room,decimal Total,int OtherStops);

public sealed partial class Valley
{
    internal Logistics Ledger=>S.Flow??=new();
    public static CoolingSpec Cooler=>Library.Cards["modul.kalt"].Cooling!;
    public ColdRoom? Cold(int id)=>S.Flow?.Rooms.GetValueOrDefault(id);
    public int RackCapacity(int id)=>(Cold(id)?.Racks??0)*Cooler.Slots;
    public int Stored(int id)=>S.Lots.Where(l=>l.Store==id).Sum(l=>l.N);
    public string DepotName(int id)=>id==0?"Hoflager":"Schuppen "+id;
    public Site? Depot(int id)=>id==0?Home:By(id) is {Kind:"shed",Owner:0} b?b:null;
    public Result Install(int id,bool solar=false){
        if(Busy)return No("Schließe zuerst laufende Arbeiten ab.");
        if(id<=0||Depot(id) is not {} site)return No("Wähle einen eigenen Schuppen.");
        var cold=Cold(id);
        if(solar&&(cold==null||cold.Solar))return No("Erst die Kühlzelle einbauen. Pro Dach ist eine Solaranlage möglich.");
        if(!solar&&cold?.Racks>=site.Modules)return No("Erweitere zuerst den Schuppen.");
        decimal cost=solar?Cooler.Solar:Cooler.Price;
        if(F.Money<cost||!Euro.Valid(F.Log.Cost+cost))return No($"Für den Einbau brauchst du {Euro.Show(cost)}.");
        Pay(ConstructionAccount,cost,solar?"solar":"cold",site:id);
        cold??=Ledger.Rooms[id]=new();
        if(solar)cold.Solar=true;else cold.Racks++;
        Revision++;
        return Yes((solar?"Solardach montiert":"Kühlzelle eingebaut")+$"   ·   −{Euro.Show(cost)}");
    }
    public Result ConfigureCold(int id,int mode,int ceiling){
        if(Cold(id) is not {} c||mode is <0 or >2||ceiling is <0 or >2000)
            return No("Wähle einen Kühlbetrieb und ein Tageslimit von 0 bis 20 €.");
        c.Mode=mode;c.Ceiling=ceiling;Revision++;
        return Yes(mode==0?"Kühlung aus. Die Ware altert normal.":$"Stromlimit je Tag   ·   {Euro.Show(ceiling/100m)}");
    }
    public Result StripCold(int id){
        if(Busy||Cold(id)==null||Stored(id)!=0)return No("Erst alle Aufträge beenden und die Zelle leeren.");
        Ledger.Rooms.Remove(id);S.Upkeep?.Wear.Remove(id);Revision++;
        return Yes("Kühleinrichtung und Solartechnik abgebaut. Kein Verkaufserlös.");
    }
    static int FreshDays(Lot l)=>TreeFruitKey(l.K)&&l.Cultivar!=null?Library.Varieties[l.Cultivar].Orchard!.Keep:ShelfLife(l.K);
    public static int ExtraLimit(Lot l)=>!Produce(l.K)||Content.Recipe(l.K)?0:Math.Min(10,FreshDays(l));
    public static int DayGain(Lot l)=>l.Cooling/3;
    public static bool Chillable(Lot l)=>l.Cooling<ExtraLimit(l)*3;
    static int AdvanceCredit(Lot l,int mode)=>Math.Min(l.Cooling+mode,ExtraLimit(l)*3);
    int InRoom(Lot l)=>l.N-(Trip is {Loaded:true} t?t.Lines.Where(x=>x.Lot==l.Id).Sum(x=>x.N):0);

    // One settlement per simulated day. Solar represents self-consumption
    // over the period. There is no battery, feed-in credit or implicit loan.
    public IReadOnlyList<NightQuote> CoolingPlan()=>ProjectCooling(0,0,0);
    public CoolingChoice[] CompareCooling(int site,int ceiling){
        if(Cold(site)==null||ceiling is <0 or >2000)return [];
        var choices=new CoolingChoice[3];
        for(int mode=0;mode<choices.Length;mode++){
            var night=ProjectCooling(site,mode,ceiling);
            choices[mode]=new(night.Single(x=>x.Site==site),night.Where(x=>x.Enabled).Sum(x=>x.Cost),
                night.Count(x=>x.Site!=site&&!x.Enabled&&x.Eligible>0&&Cold(x.Site)!.Mode!=0));
        }
        return choices;
    }
    // Only the chosen site's settings differ. Earlier rooms still draw from the
    // same cash and later rooms see the remaining balance, just as at midnight.
    IReadOnlyList<NightQuote> ProjectCooling(int site,int proposal,int ceiling){
        if(S.Flow==null||S.Flow.Rooms.Count==0)return [];
        var result=new List<NightQuote>();
        decimal cash=F.Money,spent=F.Log.Cost,heat=1+HeatCoolingShare/100m;
        foreach(var (id,c) in S.Flow.Rooms.OrderBy(x=>x.Key)){
            int n=0,extra=0,saved=0;
            int mode=id==site?proposal:c.Mode;
            int limit=id==site?ceiling:c.Ceiling;
            decimal available=cash;
            foreach(var l in S.Lots){
                if(l.Store!=id||!Chillable(l))continue;
                int units=InRoom(l);
                n+=units;
                if(AdvanceCredit(l,mode)/3>DayGain(l)){
                    extra+=units;
                    if(l.Until==F.Day)saved+=units;
                }
            }
            decimal weather=F.Weather switch{"sun"=>1,"cloud"=>.62m,"rain"=>.28m,"snow"=>.12m,_=>.45m};
            decimal demand=Euro.Round((Cooler.Idle*((n+Cooler.Slots-1)/Cooler.Slots)+Cooler.Load*n)*
                (mode==2?1.65m:1)*(F.Season==1?1.3m:F.Season==3?.7m:1)*heat);
            decimal own=c.Solar?Math.Min(demand,Euro.Round(Cooler.Peak*weather*(F.Season==3?.45m:1m))):0;
            decimal cost=Euro.Round((demand-own)*Cooler.Tariff);
            string reason=mode==0?"Aus":Broken(id)?"Ausgefallen":n==0?"Kein Kühlbedarf":cost>limit/100m?"Limit überschritten":
                cost>cash?"Kasse reicht nicht":!Euro.Valid(spent+cost)?"Buchungsgrenze":"Aktiv";
            bool run=reason=="Aktiv";
            if(run){cash-=cost;spent+=cost;}
            if(n==0||mode==0)demand=own=cost=0;
            result.Add(new(id,n,demand,own,cost,run?extra:0,run,reason){Saved=run?saved:0,Available=available});
        }
        return result;
    }
    void CoolAtDusk(){
        if(S.Flow==null)return;
        Meals();
        Array.Clear(Ledger.Bought);
        if(Ledger.Rooms.Count==0)return;
        decimal energy=0,sun=0,paid=0;int extra=0,stopped=0;
        var ran=new HashSet<int>();
        foreach(var line in CoolingPlan()){
            var room=Cold(line.Site)!;
            if(!line.Enabled){
                if(line.Eligible>0&&room.Mode!=0){
                    stopped++;F.Log.Events.Add($"{DepotName(line.Site)} · {line.Reason}, keine Kühlung.");
                }
                continue;
            }
            Pay("Kühlstrom",line.Cost,site:line.Site);ran.Add(line.Site);
            room.Paid+=line.Cost;room.ExtraDays+=line.Extra;
            energy+=line.Load;sun+=line.Sun;paid+=line.Cost;extra+=line.Extra;
            for(int i=S.Lots.Count-1;i>=0;i--){
                var l=S.Lots[i];
                if(l.Store!=line.Site||!Chillable(l))continue;
                int count=InRoom(l);
                if(count<=0)continue;
                // A part already carried away keeps its previous remaining life.
                int target=i;
                if(count<l.N){
                    S.Lots[i]=l with{N=l.N-count};
                    l=l with{Id=F.Next++,Parent=l.Origin,N=count};
                    target=S.Lots.Count;S.Lots.Add(l);
                }
                int credits=AdvanceCredit(l,room.Mode);
                S.Lots[target]=l with{Cooling=credits,Until=l.Until+credits/3-DayGain(l)};
            }
        }
        Ledger.Paid+=paid;Ledger.SelfUsed+=sun;Ledger.Energy+=energy;
        Ledger.Meter.Insert(0,new(F.Day,energy,sun,paid,extra,stopped));
        if(Ledger.Meter.Count>28)Ledger.Meter.RemoveAt(28);
        if(energy>0)F.Log.Events.Add($"Kühlung · {energy:0.00} kWh · {sun:0.00} vom Dach · {extra} Portionstage gewonnen.");
        WearAtDusk(ran);
    }
    static Ingredient OriginOf(Lot l,int count)=>new(l.Origin,l.Source,l.K,l.Q,count,l.Day,l.Cultivar);
    List<Ingredient> Ingredients(string key,int q,int n)=>Allocate(key,q,n).GroupBy(x=>x)
        .Select(g=>OriginOf(S.Lots.First(l=>l.Id==g.Key),g.Count())).ToList();
    void Receipt(string purpose,int site,int buyer,int staff,decimal total,IEnumerable<(Lot lot,int n)> stock){
        var annals=Annals;
        var items=stock.ToArray();
        GoodsOut(purpose,buyer,staff,items);
        var e=new DeliveryEntry(F.Day,site,buyer,staff,purpose,total,
            items.Select(x=>OriginOf(x.lot,x.n)).ToArray(),items.SelectMany(x=>x.lot.Inputs??[]).ToArray());
        var ledger=Ledger;
        ledger.Receipts.Insert(0,e);
        if(ledger.Receipts.Count>64)ledger.Receipts.RemoveAt(64);
        int units=items.Sum(i=>i.n);
        if(purpose=="Verlust")ledger.Lost+=units;
        else if(purpose=="Umlagerung")ledger.Transfers+=units;
        else{
            ledger.Sales+=units;ledger.Turnover+=total;
            annals.Handover(F.Day,total);
            if(purpose!="Anfrage")annals.Serve(buyer,F.Day,units,items.Where(i=>i.lot.Q==2).Sum(i=>i.n),total);
        }
    }
    void SaleReceipt(Agent seller,TaskOrder job,decimal price){
        if(job.Request==0){
            ReceiveFood(job.Buyer,seller.Dispatch!.GroupBy(x=>x).Select(g=>(FindLot(g.Key)!,g.Count())),!job.Direct);
        }
        Receipt(job.Request>0?"Anfrage":By(job.Id)!.Kind=="stand"?"Hofstand":"Markt",job.Id,job.Buyer,seller.Id,price,
            seller.Dispatch!.GroupBy(x=>x).Select(g=>(S.Lots.First(l=>l.Id==g.Key),g.Count())));
    }
}

public sealed partial class Valley
{
    static bool ValidIngredient(Farm f,Ingredient item)=>item.Lot>0&&item.Lot<f.Next&&item.Source>=0&&item.Source<item.Lot&&
        item.Q is >=0 and <=2&&item.Day>0&&item.Day<=f.Day&&item.N is >=1 and <=24&&Produce(item.K)&&
        (item.Cultivar==null||Library.Varieties.ContainsKey(item.Cultivar)&&(TreeFruitKey(item.K)||Library.Recipes.ContainsKey(item.K)));
    static bool ValidInputs(Farm f,string k,int day,List<Ingredient> parts)=>Content.Recipe(k)&&parts.Count is >0 and <=24&&
        parts.All(x=>ValidIngredient(f,x)&&x.Day<=day&&x.K==Content.Goods[k].Input&&x.Q==parts[0].Q)&&
        parts.Sum(x=>x.N)==Content.Goods[k].Count;
    internal static bool ValidLot(State s,Lot l){
        if(l.HeldSince!=0&&(s.Inspections==null||l.HeldSince<l.Day||l.HeldSince>s.Farm.Day))return false;
        if(l.Cultivar!=null&&(l.Day<s.Packs!.Since||!Library.Varieties.ContainsKey(l.Cultivar)||
            !TreeFruitKey(l.K)&&!Library.Recipes.ContainsKey(l.K)))return false;
        if(l.Store!=0&&(s.Flow==null||!s.Flow.Rooms.ContainsKey(l.Store)||Content.Recipe(l.K)))return false;
        return l.Source>=0&&l.Source<l.Origin&&l.Parent>=0&&l.Parent<l.Id&&
            l.Cooling>=0&&l.Cooling<=ExtraLimit(l)*3&&l.Cooling<=2*(s.Farm.Day-l.Day)&&
            l.Until==l.Day+FreshDays(l)-1+DayGain(l)&&
            (l.Inputs==null||ValidInputs(s.Farm,l.K,l.Day,l.Inputs)&&l.Inputs.All(x=>x.Lot<l.Id)&&
                (l.Cultivar==null||l.Inputs.All(x=>x.Cultivar==l.Cultivar)));
    }
    internal static bool ValidLedger(State s){
        if(s.Flow is not {} p)return true;
        var f=s.Farm;
        if(!ValidMeals(s,p)||p.Bought.Length!=4||p.Receipts.Count>64||p.Meter.Count>28||
           !Euro.Valid(p.Paid)||!Euro.Valid(p.Turnover)||p.Sales<0||p.Transfers<0||p.Lost<0||p.Lost>s.Spoiled||
           p.Energy<0||p.SelfUsed<0||p.SelfUsed>p.Energy||p.Rooms.Count>s.Sites.Count)return false;
        for(int i=0;i<4;i++)if(p.Bought[i] is <0 or >5||p.Bought[i]>p.Food.Where(g=>g.Household==i+2).Sum(g=>g.N))return false;
        foreach(var (id,r) in p.Rooms){
            if(s.Sites.Find(x=>x.Id==id) is not {Kind:"shed",Owner:0} shed||r.Mode is <0 or >2||r.Ceiling is <0 or >2000||
               r.Racks<1||r.Racks>shed.Modules||!Euro.Valid(r.Paid)||r.Paid>p.Paid||r.ExtraDays<0||
               s.Lots.Where(x=>x.Store==id).Sum(x=>x.N)>r.Racks*Cooler.Slots)return false;
        }
        foreach(var (id,parts) in p.Inputs)
            if(!f.Kitchen.Any(b=>b.Id==id&&ValidInputs(f,b.K,f.Day,parts)&&parts.All(x=>x.Lot<id)))return false;
        int previous=f.Day;
        foreach(var m in p.Meter){
            if(m.Day>=previous||m.Day<1||m.Usage<0||m.Solar<0||m.Solar>m.Usage||!Euro.Valid(m.Cost)||m.Extra<0||m.Stopped<0)return false;
            previous=m.Day;
        }
        previous=f.Day;
        foreach(var e in p.Receipts){
            if(e.Day>previous||e.Day<1||e.Place<0||e.Place>=f.Next||e.Staff is <0 or >1||
               e.Goods.Length is <1 or >24||e.Goods.Sum(x=>x.N)>24||e.Inputs.Length>144||
               !e.Goods.Concat(e.Inputs).All(x=>ValidIngredient(f,x)&&x.Day<=e.Day)||!Euro.Valid(e.Value))return false;
            if(e.Purpose is "Verlust" or "Umlagerung"?e.Value!=0||e.Buyer!=0:
                e.Purpose is not ("Dorfrunde" or "Hofstand" or "Markt" or "Anfrage")||e.Buyer is <2 or >5||e.Value<=0)return false;
            previous=e.Day;
        }
        return true;
    }
    internal bool ValidTrip(){
        var waiting=Buyers.Where(a=>a.Jobs.Any(j=>j.Tool=="meet")).ToArray();
        if(Trip is not {} f)return true;
        if(f.Actor is <0 or >1||f.Source==f.Target||Depot(f.Source)==null||f.Lines.Count is <1 or >24||
            f.Returning&&!f.Loaded||f.Lines.Any(x=>x.N is <1 or >24)||f.Units>TransportLimit(f.Actor==1)||
            f.Actor==1&&Shift&&S.Trips==0||S.People.Take(2).Any(a=>a.Dispatch!=null))return false;
        foreach(var part in f.Lines.GroupBy(x=>x.Lot))
            if(FindLot(part.Key) is not {} l||l.Store!=f.Source||l.HeldSince>0||Carried(l.Id)||part.Sum(x=>x.N)>l.N)return false;
        var actor=S.People[f.Actor];
        if(f.Target==Village){
            if(f.Lines.Any(x=>x.Person is <2 or >5||!Euro.Valid(x.Value)||x.Value==0))return false;
            var ids=f.Lines.Select(x=>x.Person).Distinct().ToArray();
            if(f.Returning){
                if(waiting.Length!=0)return false;
            }else{
                if(waiting.Length!=ids.Length||!Reprice(f.Lines,ids).SequenceEqual(f.Lines))return false;
                foreach(int id in ids){
                    var a=S.People[id];var home=Residence(id);
                    var items=f.Lines.Where(x=>x.Person==id);
                    if(items.Sum(x=>x.Value)>a.Wallet||items.Sum(x=>x.N)>Demand(id)||
                        a.Jobs.FirstOrDefault()!=new TaskOrder("meet",Counter(home),home.Id))return false;
                    if(f.Loaded&&id==f.NextBuyer&&actor.Work>0&&(a.Next!=null||a.At!=Counter(home)))return false;
                }
            }
        }else if(waiting.Length!=0||Depot(f.Target)==null||f.Lines.Any(x=>x.Person!=0||x.Value!=0)||
            f.Lines.DistinctBy(x=>x.Lot).Count()!=f.Lines.Count||f.Target>0&&
            (f.Units+Stored(f.Target)>RackCapacity(f.Target)||f.Lines.Any(x=>ExtraLimit(FindLot(x.Lot)!)==0)))return false;
        return actor.Jobs.Count==1&&actor.Jobs[0]==FreightJob(f);
    }
}
