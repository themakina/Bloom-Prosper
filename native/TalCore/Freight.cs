using Bloom;
using static Bloom.Result;
namespace Tal;

public sealed record Shipment(int Source,int Target,int Limit,bool Staff=false,int Lot=0,int Mask=15,bool Revenue=false,bool Fastest=true);
public sealed record ParcelLine(int Lot,int N,int Person,decimal Value);
public sealed record FreightLeg(int Site,int Person,List<Cell> Path,double Metres,double Minutes);
public sealed record Manifest(Shipment Options,List<ParcelLine> Lines,List<FreightLeg> Legs,string Reason)
{
    public FreightBlock Block {get;init;}
    public bool CanStart=>Reason==""&&Lines.Count>0;
    public int Count=>Lines.Sum(x=>x.N);
    public decimal Value=>Lines.Sum(x=>x.Value);
    public double Minutes=>Legs.Sum(x=>x.Minutes);
    public double Metres=>Legs.Sum(x=>x.Metres);
    public double Budget=>Minutes+(Legs.Count==0?0:Valley.Turnaround(Legs.Count-1));
}
public sealed class Freight
{
    [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)]
    public int Sheet;
    public int Source,Target,Actor;
    public List<ParcelLine> Lines=[];
    public bool Loaded,Returning;
    public int Units=>Lines.Sum(l=>l.N);
    public int NextBuyer=>Lines[0].Person;
}
public sealed partial class Valley
{
    public const int Village=-1;
    public Freight? Trip=>S.Flow?.Trip;
    public static bool Shipping(string tool)=>tool is "packrun" or "unload" or "handout" or "recall";
    public Site AddressOf(int id)=>Residence(id);
    public int Demand(int id){
        if(id is <2 or >5)return 0;
        int n=id-2;
        int target=3+(int)(Mix(S.Seed,F.Day*7+id)%3)+(ScarceDemand?1:0);
        return Math.Max(0,Math.Min(CupboardSize-Pantry(id),target-(S.Flow?.Bought[n]??0)));
    }
    public bool Favorite(int id,string k)=>id switch{
        2=>Content.Buyers["inn"].Wants.Contains(k)||Fishery.IsFish(k)||k=="egg",
        3=>Content.Buyers["mill"].Wants.Contains(k)||k is "carrot" or "potato" or "chard",
        4=>Content.Buyers["cafe"].Wants.Contains(k)||k is "apple" or "berry" or "lavender",
        5=>Content.Buyers["market"].Wants.Contains(k)||Content.Recipe(k),
        _=>false
    };
    public int DoorPremium(int id,string k)=>Math.Max(0,(Favorite(id,k)?18:4)+TrustBonus(id)+Loyalty(id)+Seal(k)+Focus(k));
    public int Uncommitted(Lot l){
        if(l.HeldSince>0||Carried(l.Id)||CrewCarries(l.Id))return 0;
        int inUse=Trip?.Lines.Where(x=>x.Lot==l.Id).Sum(x=>x.N)??0;
        return l.N-inUse-(Player.Dispatch?.Count(x=>x==l.Id)??0)-(Helper.Dispatch?.Count(x=>x==l.Id)??0);
    }
    public Lot? FindLot(int id)=>S.Lots.Find(l=>l.Id==id);
    decimal PriceAtDoor(Lot lot,int buyer,int extra,int n){
        // Household premium and the taste of an own line form one factor, rounded once per piece.
        decimal total=0;int share=100+DoorPremium(buyer,lot.K)+TastePercent(lot);
        for(int i=0;i<n;i++)
            total+=Euro.Round(Game.Price(lot.K,lot.Q,extra+i)*share/100m);
        return total;
    }
    // Declining marginal price uses the actual delivery order. Each stop
    // charges exactly one wallet and never runs a second stock allocation.
    List<ParcelLine> Reprice(List<ParcelLine> source,IEnumerable<int> order){
        var result=new List<ParcelLine>();
        Dictionary<string,int> sold=[];
        foreach(int id in order){
            foreach(var x in source.Where(x=>x.Person==id)){
                var lot=FindLot(x.Lot)!;
                int offset=sold.GetValueOrDefault(lot.K);
                result.Add(x with{Value=PriceAtDoor(lot,id,offset,x.N)});
                sold[lot.K]=offset+x.N;
            }
        }
        return result;
    }
    static IEnumerable<int[]> Permute(int[] source){
        if(source.Length<=1){yield return source;yield break;}
        foreach(int id in source)
            foreach(var rest in Permute(source.Where(x=>x!=id).ToArray()))yield return [id,..rest];
    }
    internal FreightLeg Drive(Cell from,Cell to,int site,int person,double handling){
        var path=Map.Find(from,to)??throw new InvalidOperationException("Weg unterbrochen.");
        double metres=0,time=handling;
        foreach(var p in path){metres+=Map.Distance(from,p);time+=Map.Cost(from,p);from=p;}
        return new(site,person,path,metres,time*ClockRate);
    }
    double MeetingTime(int id){
        var a=S.People[id];var b=Residence(id);
        var at=a.Next??a.At;
        return Drive(at,Counter(b),b.Id,id,a.Next.HasValue?(1-a.Alpha)*Map.Cost(a.At,at):0).Minutes;
    }
    // Reused only within one paused comparison of door subsets. Nothing
    // survives a quote, so changes to roads and people cannot become stale.
    sealed class QuoteRoutes {
        public FreightLeg? Pickup;
        public readonly Dictionary<int,double> Meetings=[];
        public readonly Dictionary<(Cell,int),FreightLeg> Paths=[];
    }
    public Manifest PlanFreight(Shipment options)=>QuoteFreight(options,null);
    Manifest QuoteFreight(Shipment options,QuoteRoutes? shared){
        Manifest Fail(string why)=>Blocked(why,FreightBlock.Selection);
        Manifest Blocked(string why,FreightBlock block)=>new(options,[],[],why){Block=block};
        var (source,target,limit,staff,focus,mask,high,fast)=options;
        var worker=staff?Helper:Player;
        if(Trip!=null)return Blocked("Es ist bereits eine Lieferung unterwegs.",FreightBlock.Work);
        if(Selling||Resting||S.Earth!=null||Player.Dispatch!=null||Helper.Dispatch!=null)return Blocked("Warte, bis Verkauf oder Arbeit beendet ist.",FreightBlock.Work);
        if(worker.Next!=null||worker.Jobs.Count!=0)return Blocked($"{worker.Name} ist noch beschäftigt.",FreightBlock.Work);
        if(staff&&(!Shift||S.Trips>=4))return Blocked("Mira braucht eine freie Fahrt in ihrer Schicht.",FreightBlock.Work);
        if(limit<1||limit>TransportLimit(staff)||mask is <0 or >15||focus<0)return Fail("Menge oder Auswahl prüfen.");
        if(Depot(source) is not {} start||source==target||target!=Village&&Depot(target)==null)
            return Fail("Wähle zwei verschiedene Lager oder die Dorfrunde.");
        bool sale=target==Village;
        if(sale&&mask==0)return Blocked("Wähle einen oder mehrere Haushalte.",FreightBlock.Households);
        if(!sale&&target!=0){
            if(Cold(target)==null)return Fail("Eine Kühlzelle im Schuppen wird benötigt.");
            limit=Math.Min(limit,RackCapacity(target)-Stored(target));
            if(limit<=0)return Blocked("Kein Platz mehr in dieser Kühlzelle.",FreightBlock.Full);
        }
        var available=S.Lots.Where(l=>l.Store==source&&(focus==0||focus==l.Id)&&Uncommitted(l)>0&&
            !IngredientHeld(l.K,l.Q)&&(sale||target==0||Chillable(l)));
        var choices=(high?available.OrderByDescending(l=>Game.Price(l.K,l.Q)).ThenBy(l=>l.Until):
            available.OrderBy(l=>l.Until).ThenByDescending(l=>Game.Price(l.K,l.Q))).ThenBy(l=>l.Id);
        var selected=new List<ParcelLine>();
        var wallets=Buyers.ToDictionary(p=>p.Id,p=>p.Wallet);
        var left=Buyers.ToDictionary(p=>p.Id,p=>(mask&(1<<(p.Id-2)))==0?0:Demand(p.Id));
        Dictionary<string,int> counts=[];
        foreach(var lot in choices){
            int remaining=Math.Min(limit,Uncommitted(lot));
            if(!sale){
                selected.Add(new(lot.Id,remaining,0,0));limit-=remaining;
            }else{
                int offset=counts.GetValueOrDefault(lot.K);
                foreach(int id in left.Keys.OrderByDescending(i=>DoorPremium(i,lot.K)).ThenByDescending(i=>left[i]).ThenBy(i=>i).ToArray()){
                    int amount=Math.Min(remaining,left[id]);
                    while(amount>0&&PriceAtDoor(lot,id,offset,amount)>wallets[id])amount--;
                    if(amount<=0)continue;
                    decimal value=PriceAtDoor(lot,id,offset,amount);
                    selected.Add(new(lot.Id,amount,id,value));
                    wallets[id]-=value;left[id]-=amount;offset+=amount;limit-=amount;remaining-=amount;
                    if(remaining==0)break;
                }
                counts[lot.K]=offset;
            }
            if(limit==0||sale&&left.Values.Sum()==0)break;
        }
        if(selected.Count==0){
            var issue=LoadingIssue(options,left.Values.Sum());
            return Blocked(issue.Message,issue.Block);
        }
        var pickup=shared?.Pickup??Drive(worker.At,start.Door,start.Id,0,Duration("packrun"));
        if(shared!=null)shared.Pickup=pickup;
        if(!sale){
            var end=Depot(target)!;
            return new(options,selected,[pickup,Drive(start.Door,end.Door,end.Id,0,Duration("unload"))],"");
        }
        int[] people=selected.Select(q=>q.Person).Distinct().ToArray();
        var meetings=shared?.Meetings??new Dictionary<int,double>();
        foreach(int id in people)if(!meetings.ContainsKey(id))meetings.Add(id,MeetingTime(id));
        var paths=shared?.Paths??new Dictionary<(Cell,int),FreightLeg>();
        Manifest? best=null;
        foreach(var order in Permute(people)){
            var cargo=Reprice(selected,order);
            if(order.Any(id=>cargo.Where(l=>l.Person==id).Sum(l=>l.Value)>S.People[id].Wallet))continue;
            List<FreightLeg> legs=[pickup];
            var here=start.Door;
            double minutes=pickup.Minutes;
            foreach(int id in order){
                var site=Residence(id);
                if(!paths.TryGetValue((here,id),out var leg))
                    paths[(here,id)]=leg=Drive(here,site.Door,site.Id,id,0);
                double elapsed=Math.Max(leg.Minutes,meetings[id]-minutes)+Duration("handout")*ClockRate;
                minutes+=elapsed;legs.Add(leg with{Minutes=elapsed});here=site.Door;
            }
            var plan=new Manifest(options,cargo,legs,"");
            if(best==null||fast&&plan.Minutes<best.Minutes-1e-8||!fast&&plan.Value>best.Value)best=plan;
        }
        if(best==null)return Blocked("Das Budget reicht für diese Zusammenstellung nicht.",FreightBlock.Budget);
        if(F.Minutes+best.Budget>=1440-1e-8)return best with{Block=FreightBlock.Late,Reason="Die Zusagen gelten bis Mitternacht. Versuche eine kürzere Runde."};
        return best;
    }
    public Result Send(Manifest expected){
        var plan=PlanFreight(expected.Options);
        if(!plan.CanStart)return No(plan.Reason);
        if(!expected.CanStart||!expected.Lines.SequenceEqual(plan.Lines)||expected.Minutes!=plan.Minutes||
            expected.Metres!=plan.Metres||expected.Legs.Count!=plan.Legs.Count||!plan.Legs.Zip(expected.Legs).All(x=>
                x.First.Site==x.Second.Site&&x.First.Path.SequenceEqual(x.Second.Path)))
            return No("Der Lieferplan hat sich geändert. Vorschau erneut prüfen.");
        var c=plan.Options;
        var f=new Freight{Source=c.Source,Target=c.Target,Lines=plan.Lines,Actor=c.Staff?1:0};
        Ledger.Trip=f;
        var courier=S.People[f.Actor];
        foreach(int id in f.Lines.Select(x=>x.Person).Where(i=>i>0).Distinct()){
            var a=S.People[id];var dest=Residence(id);
            ArrangeHandover(a,new("meet",Counter(dest),dest.Id));
        }
        if(c.Staff)S.Trips++;
        courier.Jobs.Add(FreightJob(f));Revision++;
        return Yes($"{courier.Name} holt {f.Units} Stück ab   ·   {plan.Metres:0.0} m");
    }
    TaskOrder FreightJob(Freight f){
        bool sale=f.Loaded&&!f.Returning&&f.Target==Village;
        int buyer=sale?f.NextBuyer:0;
        Site end=sale?Residence(buyer):Depot(!f.Loaded||f.Returning?f.Source:f.Target)!;
        string tool=!f.Loaded?"packrun":f.Returning?"recall":sale?"handout":"unload";
        string k=FindLot(f.Lines[0].Lot)!.K;
        return new(tool,end.Door,end.Id,k,Units:f.Units,Buyer:buyer);
    }
    void ReleaseVisit(int id){
        var a=S.People[id];a.Jobs.Clear();a.Road.Clear();a.Rest=.5;
    }
    void StopFreight(Freight f){
        var a=S.People[f.Actor];
        if(f.Target==Village&&!f.Returning)
            foreach(int buyer in f.Lines.Select(x=>x.Person).Distinct())ReleaseVisit(buyer);
        a.Work=0;a.Road.Clear();a.Jobs.Clear();
        if(!f.Loaded){
            if(f.Actor==1&&Shift)S.Trips--;
            Ledger.Trip=null;
        }else{
            f.Returning=true;
            a.Jobs.Add(FreightJob(f));
        }
        Revision++;
    }
    void TransferCargo(Freight f){
        foreach(var x in f.Lines){
            int index=S.Lots.FindIndex(l=>l.Id==x.Lot);
            var lot=S.Lots[index];
            if(lot.N==x.N)S.Lots[index]=lot with{Store=f.Target};
            else{
                S.Lots[index]=lot with{N=lot.N-x.N};
                S.Lots.Add(lot with{Id=F.Next++,Parent=lot.Origin,N=x.N,Store=f.Target});
            }
        }
    }
    Result FreightStep(Agent a,TaskOrder job){
        var f=Trip!;
        if(!f.Loaded)f.Loaded=true;
        else if(f.Returning){
            Ledger.Trip=null;
            return Yes($"{f.Units} Stück zurück im {DepotName(f.Source)}.");
        }else if(f.Target!=Village){
            Receipt("Umlagerung",Depot(f.Target)!.Id,0,f.Actor,0,f.Lines.Select(l=>(FindLot(l.Lot)!,l.N)));
            PostRoute(f,f.Units,0,true);
            TransferCargo(f);Ledger.Trip=null;
            return Yes($"{f.Units} Stück eingelagert   ·   {DepotName(f.Target)}");
        }else{
            var b=S.People[f.NextBuyer];
            var products=f.Lines.Where(l=>l.Person==b.Id).ToArray();
            decimal due=products.Sum(x=>x.Value);
            var items=products.Select(l=>(lot:FindLot(l.Lot)!,n:l.N)).ToList();
            int count=items.Sum(p=>p.n);
            if(b.Wallet<due||Demand(b.Id)<count||!Game.CanCreditSale(due,count)||
                !items.GroupBy(p=>(p.lot.K,p.lot.Q)).All(g=>F.Stock(g.Key.K,g.Key.Q)>=g.Sum(p=>p.n))){
                foreach(int id in f.Lines.Select(x=>x.Person).Distinct())ReleaseVisit(id);
                f.Returning=true;a.Jobs.Add(FreightJob(f));
                return No("Übergabe nicht mehr möglich. Restladung geht zurück.");
            }
            ReceiveFood(b.Id,items,false);
            Receipt("Dorfrunde",job.Id,b.Id,f.Actor,due,items);
            foreach(var line in products){
                var l=FindLot(line.Lot)!;
                Game.BookSale(l.K,l.Q,line.N,line.Value);
                Consume(Enumerable.Repeat(l.Id,line.N).ToList());
            }
            b.Wallet-=due;b.Visits++;b.Shopping=new(job.K,count);
            Ledger.Bought[b.Id-2]+=count;
            ReleaseVisit(b.Id);
            f.Lines.RemoveAll(l=>l.Person==b.Id);
            PostRoute(f,count,due,f.Lines.Count==0);
            if(f.Lines.Count==0)Ledger.Trip=null;
            else a.Jobs.Add(FreightJob(f));
            return Yes($"{b.Name}   ·   {count} Stück übergeben   ·   {Euro.Show(due,true)}");
        }
        a.Jobs.Add(FreightJob(f));
        return Yes($"{f.Units} Stück geladen   ·   {DepotName(f.Source)}");
    }
    void FreightMidnight(){
        if(Trip is not {} f)return;
        if(!f.Returning&&(f.Target==Village||f.Lines.Any(x=>FindLot(x.Lot)!.Until<=F.Day)))StopFreight(f);
        if(!f.Loaded)return;
        f.Lines.RemoveAll(x=>FindLot(x.Lot)!.Until<=F.Day);
        var a=S.People[f.Actor];
        if(f.Lines.Count==0){a.Jobs.Clear();a.Road.Clear();a.Work=0;Ledger.Trip=null;}
        else a.Jobs[0]=FreightJob(f);
    }
}
