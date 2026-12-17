using Bloom;
using static Bloom.Result;
namespace Tal;

public sealed class ContainerStock
{
    public int Since;
    public Dictionary<string,int> Bought=[],Used=[];
    public decimal Paid;
    // A filled vessel belongs to exactly one batch until pickup or spoilage.
    public Dictionary<int,string> Origins=[];
    public int Left(string id)=>Bought.GetValueOrDefault(id)-Used.GetValueOrDefault(id);
    public int Stored=>Bought.Keys.Sum(Left);
}
public sealed record BatchPlan(ContentCard Recipe,ContentCard Vessel,int Available,int Empty,decimal Cost,
    decimal RawValue,decimal ProductValue,int Nights,bool NeedPurchase,int OutputGrade,string? Origin)
{
    public decimal Margin=>ProductValue-RawValue-Cost;
    public decimal PerNight=>Euro.Round(Margin/Nights);
}
public sealed partial class Valley
{
    public ContainerStock Packs=>S.Packs!;
    public const int Rack=24;
    internal static void StartPacks(State s){
        var f=s.Farm;
        s.Packs=new(){Since=f.Day};
        foreach(string key in Library.Recipes.Keys){
            f.Market.Add(key,new());f.House.Add(key,new int[3]);f.Bag.Add(key,new int[3]);
        }
    }
    internal static void CheckPacks(State s){
        var p=s.Packs!;
        if(p.Since<1||p.Since>s.Farm.Day||!Euro.Valid(p.Paid)||p.Bought.Any(x=>x.Value is <=0 or >100_000_000||!Library.Packaging.ContainsKey(x.Key))||
            p.Used.Any(x=>x.Value<=0||x.Value>p.Bought.GetValueOrDefault(x.Key))||p.Stored>Rack||
            (p.Bought.Count>0&&p.Paid==0)||p.Bought.Count==0&&p.Paid!=0)
            throw new InvalidDataException("Ungültiger Gebindebestand");
        if(p.Origins.Any(x=>!Library.Varieties.ContainsKey(x.Value)||!s.Farm.Kitchen.Any(b=>b.Id==x.Key&&Library.Recipes.ContainsKey(b.K))))
            throw new InvalidDataException("Herkunft ohne Ansatz");
        foreach(var id in Library.Packaging.Keys){
            int count=s.Farm.Kitchen.Count(b=>Library.Recipes.TryGetValue(b.K,out var r)&&r.Pack==id);
            count+=s.Lots.Where(l=>Library.Recipes.TryGetValue(l.K,out var r)&&r.Pack==id).Sum(l=>l.N);
            if(count>p.Used.GetValueOrDefault(id))throw new InvalidDataException("Mehr Produkte als Gebinde");
        }
    }
    public static decimal PackQuote(string id,int quantity){
        if(quantity is <1 or >Rack||!Library.Packaging.TryGetValue(id,out var p))return 0;
        return Euro.Round(quantity*p.Container!.Price*(quantity>=6?.90m:1m));
    }
    public Result BuyPacks(string id,int quantity){
        if(PendingPurchase!=null)return No("Ausstehende Lieferung zuerst einlagern.");
        decimal due=PackQuote(id,quantity);
        if(due==0)return No("Bitte ein Gebinde und eine gültige Menge wählen.");
        if(S.Workshops.Count==0)return No("Das Gebinderegal gehört zur eigenen Einkochküche.");
        if(Packs.Stored+quantity>Rack)return No($"Nur noch {Rack-Packs.Stored} Plätze im Gebinderegal.");
        if(due>F.Money)return No($"Es fehlen {Euro.Show(due-F.Money)}.");
        if(!Euro.Valid(Packs.Paid+due)||Packs.Bought.GetValueOrDefault(id)>100_000_000-quantity)return No("Einkaufsgrenze erreicht.");
        Pay("Gebinde",due,id,quantity);
        Packs.Bought[id]=Packs.Bought.GetValueOrDefault(id)+quantity;
        Packs.Paid+=due;
        return Yes($"{quantity} × {Library.Packaging[id].Name} geliefert   ·   −{Euro.Show(due)}");
    }
    internal ContentCard? MissingPackage(string key)=>Library.Recipes.TryGetValue(key,out var r)&&Packs.Left(r.Pack)<1?Library.Packaging[r.Pack]:null;
    bool UsePackage(string key){
        if(!Library.Recipes.TryGetValue(key,out var r)||Packs.Left(r.Pack)<1)return false;
        Packs.Used[r.Pack]=Packs.Used.GetValueOrDefault(r.Pack)+1;
        return true;
    }
    // Preview follows the exact same FEFO allocation as the physical withdrawal.
    string? SourceLot(string fruit,CookingSpec c,int grade){
        var ids=Allocate(fruit,grade,c.Count);
        if(ids.Count!=c.Count)return null;
        var origins=S.Lots.Where(l=>ids.Contains(l.Id)).Select(l=>l.Cultivar).Distinct().Take(2).ToArray();
        return origins.Length==1?origins[0]:null;
    }
    public BatchPlan ForecastBatch(string key,int grade){
        if(grade is <0 or >2||!Library.Recipes.TryGetValue(key,out var r))throw new ArgumentException(key);
        var p=Library.Packaging[r.Pack];var g=r.Cooking!;
        // Zutat ist die Frucht der bevorzugten Sorte: Apfel, Zwetschge, Quitte und weitere Baumfrüchte.
        string fruit=Content.Goods[key].Input;
        int left=Packs.Left(p.Id);
        string? origin=SourceLot(fruit,g,grade);
        int quality=origin==g.Preferred?Math.Min(2,grade+1):grade;
        return new(r,p,FreeIngredient(fruit,grade),left,g.Cost+p.Container!.Price,
            Game.Value(fruit,grade,g.Count),Game.Price(key,quality),g.Nights,left==0,quality,origin);
    }
}
