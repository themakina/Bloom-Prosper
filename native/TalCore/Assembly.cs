using System.Text.Json;
using System.Text.Json.Serialization;
using Bloom;
namespace Tal;

// Dimensions describe one packaged unit. The price and all durations are game assumptions.
public sealed record BuildingPack(string Label,int Grams,int Millilitres,decimal Price,int Shelf,int Refill,string Use)
{
    internal bool Valid=>Label is { Length: >0 and <=26 }&&Grams is >0 and <=7000&&
        Millilitres is >0 and <=10000&&Euro.Valid(Price)&&Price is >0 and <=200&&
        Shelf is >0 and <=100&&Refill>0&&Refill<=Shelf&&Use is {Length:>0 and <=100};
}

internal sealed record ConstructionStage(string Name,double Seconds,Dictionary<string,int> Parts);
internal sealed record PhaseLibrary(int Schema,Dictionary<string,ConstructionStage[]> Plans);
internal sealed class BuildBook
{
    internal sealed record Recipe(Spec Outline,ConstructionStage[] Steps,Dictionary<string,int> Counts,decimal UnitPrice);
    internal readonly Dictionary<string,Recipe> Plans=[];
    internal static BuildBook Read(Dictionary<string,ContentCard> cards){
        using var file=typeof(BuildBook).Assembly.GetManifestResourceStream("Bauphasen.json")
            ??throw new InvalidDataException("Bauphasen fehlen.");
        var json=new JsonSerializerOptions(Data.Json){UnmappedMemberHandling=JsonUnmappedMemberHandling.Disallow};
        var library=JsonSerializer.Deserialize<PhaseLibrary>(file,json);
        if(library is not {Schema:1,Plans.Count:>0})throw new InvalidDataException("Version der Bauphasen prüfen.");
        var book=new BuildBook();
        HashSet<string> linked=[];
        foreach(var (kind,phases) in library.Plans){
            if(!Site.Rotatable(kind)||kind=="pond"||phases is not {Length:3})
                throw new InvalidDataException("Bauplan oder Phasenfolge ungültig · "+kind);
            var spec=Spec.All[kind];
            Dictionary<string,int> counts=[];
            decimal price=0;
            foreach(var stage in phases){
                if(stage is not {Name.Length:>0 and <=32,Parts.Count:>0 and <=6,Seconds:>=.25 and <=90})
                    throw new InvalidDataException("Bauphase ungültig · "+kind);
                foreach(var (id,n) in stage.Parts){
                    if(!cards.TryGetValue(id,out var card)||card.Component is not {} p||n is <1 or >12)
                        throw new InvalidDataException("Unpassende Packung · "+id);
                    counts[id]=counts.GetValueOrDefault(id)+n;
                    if(counts[id]*(kind=="shed"?9:1)>p.Shelf)
                        throw new InvalidDataException("Material passt nicht ins Regal · "+id);
                    linked.Add(id);price+=p.Price*n;
                }
            }
            // No profit from buying materials solely to sell the finished structure for salvage,
            // not even with the largest reduction of an offer day (BP-115.03).
            if(Valley.SalvageGain(kind,price,counts.Values.Sum()))
                throw new InvalidDataException("Materialwert zu niedrig für zulässigen Rückkauf · "+kind);
            book.Plans.Add(kind,new(spec with{Name="Baustelle · "+spec.Name,Price=0,
                Benefit="Die Einrichtung wird erst nach der letzten Bauphase nutzbar."},phases,counts,price));
        }
        if(cards.Values.Any(c=>c.Component!=null&&!linked.Contains(c.Id)))
            throw new InvalidDataException("Baustoff ohne Verwendungszweck.");
        return book;
    }
}

public sealed class AssemblyState
{
    // Includes pieces already fitted. The completed step count determines the installed share.
    public Dictionary<string,int> Delivered=[];
    public int Steps;
}

public sealed record PartCount(string Key,int Need,int Installed,int Staged,int Held,int OnRoute,int Home,int Purchased,int Next){
    public int Missing=>Math.Max(0,Need-Installed-Staged-Held-OnRoute);
    public int Buy=>Math.Max(0,Missing-Home-Purchased);
}
public sealed record ConstructionQuote(int Id,string Name,int Step,int Total,string Phase,double Remaining,
    decimal Materials,decimal Turnkey,PartCount[] Parts,string Block)
{
    public decimal Saving=>Turnkey-Materials;
}

public sealed partial class Valley
{
    static Dictionary<string,BuildBook.Recipe> Buildings=>Library.Construction.Plans;
    public static bool HasAssembly(string kind)=>Buildings.ContainsKey(kind);
    internal static Spec SiteSpec(string kind)=>Buildings[kind].Outline;
    internal AssemblyState? WorkAt(int site)=>S.Retail?.Works?.GetValueOrDefault(site);
    public static decimal MaterialPrice(Site b)=>Buildings[b.Outline].UnitPrice*b.Modules;
    internal static bool AssemblyJob(string action)=>action is "mount" or "unbolt";
    internal static double AssemblySeconds(TaskOrder j)=>
        Buildings.TryGetValue(j.K,out var plan)&&j.Q is >=0 and <3
            ?plan.Steps[j.Q].Seconds*(j.Tool=="unbolt"?.65:1):0;

    static int Fitted(Site b,string key,int steps){
        int total=0;
        foreach(var stage in Buildings[b.Outline].Steps){
            total+=Math.Clamp(steps,0,b.Modules)*stage.Parts.GetValueOrDefault(key);
            steps-=b.Modules;
        }
        return total;
    }
    static int InShipment(CollectOrder o,string key,int start,int count)=>
        count<=0?0:o.Slice(start,count).Where(row=>row.Line.Key==key).Sum(row=>row.Count);
    public ConstructionQuote ConstructionPlan(Site site){
        var recipe=Buildings[site.Outline];
        int id=site.Kind=="yard"?site.Id:0;
        var state=WorkAt(id);
        int step=state?.Steps??0;
        int units=site.Modules;
        int phase=step/units;
        var next=recipe.Steps[phase];
        var order=PendingPurchase;
        var details=recipe.Counts.Select(entry=>{
            string key=entry.Key;
            int installed=Fitted(site,key,step);
            int staged=(state?.Delivered.GetValueOrDefault(key)??0)-installed;
            int waiting=0,cargo=0,fromShop=0;
            if(order!=null){
                int aboard=InShipment(order,key,order.Delivered,order.OnBoard);
                int open=InShipment(order,key,order.Delivered+order.OnBoard,order.Total());
                if(order.Yard==id&&id!=0&&order.Leg!=CargoLeg.ToHome){
                    waiting=open;cargo=aboard;
                }else if(order.Leg==CargoLeg.Shopping)fromShop=open+aboard;
            }
            int home=InStore(key);
            if(order is {Leg:CargoLeg.FromHome})
                home-=InShipment(order,key,order.Delivered+order.OnBoard,order.Total());
            return new PartCount(key,entry.Value*units,installed,staged,waiting,cargo,home,fromShop,next.Parts.GetValueOrDefault(key));
        }).ToArray();
        var missing=details.FirstOrDefault(p=>p.Next>p.Staged);
        string block=missing!=null?$"Am Bau fehlen {missing.Next-missing.Staged} × {RangeGoods[missing.Key].Name}.":"";
        string label=next.Name+(units>1?$" · Feld {1+step%units} von {units}":"");
        double duration=recipe.Steps.Select((s,i)=>s.Seconds*Math.Clamp((i+1)*units-step,0,units)).Sum();
        return new(id,Spec.All[site.Outline].Name,step,units*recipe.Steps.Length,label,duration,
            MaterialPrice(site),Spec.All[site.Outline].Price*units,details,block);
    }

    // One reserved footprint, one durable ID. No construction income or new capacity at this point.
    public Result Stake(Site design){
        if(!HasAssembly(design.Kind)||design.Owner!=0||design.BuildAs!=null||design.Id!=0||
           design.Pavers||design.Cultivar!=null)return Result.No("Ein eigener, neuer Bauplan ist erforderlich.");
        if(Busy)return Result.No("Erst die laufende Arbeit abschließen.");
        var check=CheckSite(design);
        if(!check.Ok)return check;
        if(F.Next>=999_999_999)return Result.No("Keine freien Objektnummern mehr.");
        var yard=design with{Id=F.Next++,Kind="yard",BuildAs=design.Kind,BuiltDay=ConstructionDay};
        S.Sites.Add(yard);
        (Retail().Works??=[]).Add(yard.Id,new());
        Rebuild();
        return Result.Yes($"{design.Spec.Name} abgesteckt. Noch keine Kosten. Materialbedarf auf der Baustelle ansehen.");
    }

    static TaskOrder PartTask(Site yard,int index,bool reverse)=>
        new(reverse?"unbolt":"mount",yard.Door,yard.Id,yard.BuildAs!,index/yard.Modules,index+1);
    internal bool ValidAssembly(IReadOnlyList<TaskOrder> jobs){
        if(jobs.Count==0||By(jobs[0].Id) is not {Kind:"yard"} yard||WorkAt(yard.Id) is not {} state||
           Player.Dispatch!=null||Trip?.Actor==0||S.Payload!=null||PendingPurchase?.Yard==yard.Id)return false;
        int n=state.Steps;
        bool reverse=jobs[0].Tool=="unbolt";
        foreach(var j in jobs){
            int index=reverse?n-1:n;
            if(index<0||index>=3*yard.Modules||j!=PartTask(yard,index,reverse))return false;
            n+=reverse?-1:1;
        }
        return Buildings[yard.BuildAs!].Counts.Keys.All(k=>Fitted(yard,k,n)<=state.Delivered.GetValueOrDefault(k));
    }
    public Result Assemble(int id,bool all=true,bool reverse=false){
        if(By(id) is not {Kind:"yard"} yard||WorkAt(id) is not {} state)return Result.No("Keine eigene Baustelle ausgewählt.");
        if(Player.Jobs.Count!=0||Player.Next!=null||Player.Dispatch!=null||Trip?.Actor==0||S.Payload!=null)
            return Result.No("Erst die laufende Arbeit abschließen.");
        if(PendingPurchase?.Yard==id)return Result.No("Erst die Lieferung für diese Baustelle abschließen.");
        if(Map.Find(Player.At,yard.Door)==null)return Result.No("Der Zugang ist versperrt.");
        if(reverse&&state.Steps==0)return Result.No("Bisher nichts montiert.");
        List<TaskOrder> tasks=[];
        int next=state.Steps;
        while(reverse?next>0:next<3*yard.Modules){
            int index=reverse?next-1:next;
            if(!reverse&&Buildings[yard.BuildAs!].Counts.Keys.Any(k=>Fitted(yard,k,next+1)>state.Delivered.GetValueOrDefault(k)))break;
            tasks.Add(PartTask(yard,index,reverse));
            next+=reverse?-1:1;
            if(!all)break;
        }
        if(tasks.Count==0)return Result.No(ConstructionPlan(yard).Block);
        if(!ValidAssembly(tasks))return Result.No("Bitte den Baufortschritt erneut prüfen.");
        Player.Jobs.AddRange(tasks);
        Revision++;
        return Result.Yes($"{(reverse?"Demontage":"Montage")} · {tasks.Count} Arbeitsschritte am {Spec.All[yard.BuildAs!].Name}.");
    }

    Result CompleteAssembly(Agent a,TaskOrder j){
        if(a!=Player||a.At!=j.Goal||!ValidAssembly(a.Jobs))
            throw new InvalidOperationException("Bauauftrag passt nicht zum Materialbestand.");
        var yard=By(j.Id)!;
        var state=WorkAt(j.Id)!;
        bool reverse=j.Tool=="unbolt";
        state.Steps+=reverse?-1:1;
        string label=Buildings[j.K].Steps[j.Q].Name;
        if(state.Steps<yard.Modules*3)
            return Result.Yes($"{label} {(reverse?"abgebaut":"montiert")} · {state.Steps}/{yard.Modules*3} Schritte.");
        var shop=S.Retail!;
        var completed=shop.Built??=[];
        completed[j.K]=completed.GetValueOrDefault(j.K)+yard.Modules;
        shop.Works!.Remove(yard.Id);
        S.Sites.Remove(yard);
        var building=yard with{Kind=j.K,BuildAs=null};
        Install(building,null);
        return Result.Yes(building.Spec.Name+" fertig · "+building.Spec.Benefit);
    }
}
