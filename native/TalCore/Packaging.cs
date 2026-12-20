using Bloom;  // ↳ Importiert Bloom
using static Bloom.Result;  // ↳ Importiert Bloom.Result
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public sealed class ContainerStock  // ↳ Definiert die Klasse ContainerStock
{  // ↳ Beginn von ContainerStock
    public int Since;  // ↳ Legt Since vom Typ int an
    public Dictionary<string,int> Bought=[],Used=[];  // ↳ Legt Bought, Used vom Typ Dictionary<string,int> an
    public decimal Paid;  // ↳ Legt Paid vom Typ decimal an
    // A filled vessel belongs to exactly one batch until pickup or spoilage.
    public Dictionary<int,string> Origins=[];  // ↳ Initialisiert Origins mit []
    public int Left(string id)=>Bought.GetValueOrDefault(id)-Used.GetValueOrDefault(id);  // ↳ Left liefert Bought.GetValueOrDefault(id)-Used…
    public int Stored=>Bought.Keys.Sum(Left);  // ↳ Stored liefert die Summe für Bought.Keys
}  // ↳ Ende von ContainerStock
public sealed record BatchPlan(ContentCard Recipe,ContentCard Vessel,int Available,int Empty,decimal Cost,  // ↳ Definiert den Datensatz BatchPlan
    decimal RawValue,decimal ProductValue,int Nights,bool NeedPurchase,int OutputGrade,string? Origin)  // ↳ Übernimmt RawValue vom Typ decimal
{  // ↳ Beginn von BatchPlan
    public decimal Margin=>ProductValue-RawValue-Cost;  // ↳ Margin liefert ProductValue-RawValue-Cost
    public decimal PerNight=>Euro.Round(Margin/Nights);  // ↳ PerNight liefert den gerundeten Wert aus (Margin/Nights)
}  // ↳ Ende von BatchPlan
public sealed partial class Valley  // ↳ Definiert die Klasse Valley
{  // ↳ Beginn von Valley
    public ContainerStock Packs=>S.Packs!;  // ↳ Packs liefert S.Packs!
    public const int Rack=24;  // ↳ Initialisiert Rack mit 24
    internal static void StartPacks(State s){  // ↳ Definiert die Aktion StartPacks
        var f=s.Farm;  // ↳ Initialisiert f mit s.Farm
        s.Packs=new(){Since=f.Day};  // ↳ Setzt s.Packs auf eine neue Instanz mit ()
        foreach(string key in Library.Recipes.Keys){  // ↳ Verarbeitet jedes key aus Library.Recipes.Keys
            f.Market.Add(key,new());f.House.Add(key,new int[3]);f.Bag.Add(key,new int[3]);  // ↳ Ergänzt key in f.Market
        }  // ↳ Ende von Schleife über Library.Recipes.Keys
    }  // ↳ Ende von StartPacks
    internal static void CheckPacks(State s){  // ↳ Definiert die Aktion CheckPacks
        var p=s.Packs!;  // ↳ Initialisiert p mit s.Packs!
        if(p.Since<1||p.Since>s.Farm.Day||!Euro.Valid(p.Paid)||p.Bought.Any(x=>x.Value is <=0 or >100_000_000||!Library.Packaging.ContainsKey(x.Key))||  // ↳ Lehnt die Eingabe mit InvalidDataException ab, falls p.Since<1||p.Since>s.Farm.Day||!Euro…
            p.Used.Any(x=>x.Value<=0||x.Value>p.Bought.GetValueOrDefault(x.Key))||p.Stored>Rack||  // ↳ Ruft p.Used.Any auf
            (p.Bought.Count>0&&p.Paid==0)||p.Bought.Count==0&&p.Paid!=0)  // ↳ Ergänzt die Bedingung p.Since<1||p.Since>s.Farm.Day||!Euro.Valid…
            throw new InvalidDataException("Ungültiger Gebindebestand");  // ↳ Lehnt die Eingabe mit InvalidDataException ab
        if(p.Origins.Any(x=>!Library.Varieties.ContainsKey(x.Value)||!s.Farm.Kitchen.Any(b=>b.Id==x.Key&&Library.Recipes.ContainsKey(b.K))))  // ↳ Lehnt die Eingabe mit InvalidDataException ab, falls p.Origins.Any(x=>!Library.Varieties…
            throw new InvalidDataException("Herkunft ohne Ansatz");  // ↳ Lehnt die Eingabe mit InvalidDataException ab
        foreach(var id in Library.Packaging.Keys){  // ↳ Verarbeitet jedes id aus Library.Packaging.Keys
            int count=s.Farm.Kitchen.Count(b=>Library.Recipes.TryGetValue(b.K,out var r)&&r.Pack==id);  // ↳ Initialisiert count mit s.Farm.Kitchen.Count(b=>Library.Recipes…
            count+=s.Lots.Where(l=>Library.Recipes.TryGetValue(l.K,out var r)&&r.Pack==id).Sum(l=>l.N);  // ↳ Ergänzt count um s.Lots.Where(l=>Library…
            if(count>p.Used.GetValueOrDefault(id))throw new InvalidDataException("Mehr Produkte als Gebinde");  // ↳ Lehnt die Eingabe mit InvalidDataException ab, falls count>p.Used.GetValueOrDefault(id)
        }  // ↳ Ende von Schleife über Library.Packaging.Keys
    }  // ↳ Ende von CheckPacks
    public static decimal PackQuote(string id,int quantity){  // ↳ Definiert PackQuote mit Rückgabetyp decimal
        if(quantity is <1 or >Rack||!Library.Packaging.TryGetValue(id,out var p))return 0;  // ↳ Liefert 0, falls quantity is <1 or >Rack||!Library…
        return Euro.Round(quantity*p.Container!.Price*(quantity>=6?.90m:1m));  // ↳ Liefert den gerundeten Wert aus (quantity*p.Container!.Price*(quantity>=6?…
    }  // ↳ Ende von PackQuote
    public Result BuyPacks(string id,int quantity){  // ↳ Definiert BuyPacks mit Rückgabetyp Result
        if(PendingPurchase!=null)return No(Returning?"Erst die Rückgabe abschließen oder beenden.":"Ausstehende Lieferung zuerst einlagern.");  // ↳ Ruft No auf, falls PendingPurchase!=null
        decimal due=PackQuote(id,quantity);  // ↳ Initialisiert due mit PackQuote(id,quantity)
        if(due==0)return No("Bitte ein Gebinde und eine gültige Menge wählen.");  // ↳ Meldet die Ablehnung „Bitte ein Gebinde und eine gültige Menge wählen.“, falls due==0
        if(S.Workshops.Count==0)return No("Das Gebinderegal gehört zur eigenen Einkochküche.");  // ↳ Meldet die Ablehnung „Das Gebinderegal gehört zur eigenen Einkochküche.“, falls S.Workshops.Count==0
        if(Packs.Stored+quantity>Rack)return No(Rack-Packs.Stored==1?"Nur noch 1 Platz im Gebinderegal.":$"Nur noch {Rack-Packs.Stored} Plätze im Gebinderegal.");  // ↳ Ruft No auf, falls Packs.Stored+quantity>Rack
        if(due>F.Money)return No($"Es fehlen {Euro.Show(due-F.Money)}.");  // ↳ Ruft No auf, falls due>F.Money
        if(!Euro.Valid(Packs.Paid+due)||Packs.Bought.GetValueOrDefault(id)>100_000_000-quantity)return No("Einkaufsgrenze erreicht.");  // ↳ Meldet die Ablehnung „Einkaufsgrenze erreicht.“, falls !Euro.Valid(Packs.Paid+due)||Packs…
        Pay("Gebinde",due,id,quantity);  // ↳ Ruft Pay auf
        Packs.Bought[id]=Packs.Bought.GetValueOrDefault(id)+quantity;  // ↳ Setzt Packs.Bought[id] auf Packs.Bought.GetValueOrDefault(id)…
        Packs.Paid+=due;  // ↳ Ergänzt Packs.Paid um due
        return Yes($"{quantity} × {Library.Packaging[id].Name} geliefert   ·   −{Euro.Show(due)}");  // ↳ Ruft Yes auf
    }  // ↳ Ende von BuyPacks
    internal ContentCard? MissingPackage(string key)=>Library.Recipes.TryGetValue(key,out var r)&&Packs.Left(r.Pack)<1?Library.Packaging[r.Pack]:null;  // ↳ MissingPackage liefert je nach Library.Recipes… entweder Library.Packaging… oder null
    bool UsePackage(string key){  // ↳ Definiert UsePackage mit Rückgabetyp bool
        if(!Library.Recipes.TryGetValue(key,out var r)||Packs.Left(r.Pack)<1)return false;  // ↳ Liefert false, falls !Library.Recipes.TryGetValue(key,out var…
        Packs.Used[r.Pack]=Packs.Used.GetValueOrDefault(r.Pack)+1;  // ↳ Setzt Packs.Used[r.Pack] auf Packs.Used.GetValueOrDefault(r.Pack)+1
        return true;  // ↳ Liefert true
    }  // ↳ Ende von UsePackage
    // Preview follows the exact same FEFO allocation as the physical withdrawal.
    string? SourceLot(string fruit,CookingSpec c,int grade){  // ↳ Definiert SourceLot mit Rückgabetyp string?
        var ids=Allocate(fruit,grade,c.Count);  // ↳ Initialisiert ids mit Allocate(fruit,grade,c.Count)
        if(ids.Count!=c.Count)return null;  // ↳ Liefert null, falls ids.Count!=c.Count
        var origins=S.Lots.Where(l=>ids.Contains(l.Id)).Select(l=>l.Cultivar).Distinct().Take(2).ToArray();  // ↳ Initialisiert origins mit ein Array aus S.Lots.Where(l=>ids.Contains(l.Id)).Select…
        return origins.Length==1?origins[0]:null;  // ↳ Liefert je nach origins.Length==1 entweder origins[0] oder null
    }  // ↳ Ende von SourceLot
    public BatchPlan ForecastBatch(string key,int grade){  // ↳ Definiert ForecastBatch mit Rückgabetyp BatchPlan
        if(grade is <0 or >2||!Library.Recipes.TryGetValue(key,out var r))throw new ArgumentException(key);  // ↳ Lehnt die Eingabe mit ArgumentException ab, falls grade is <0 or >2||!Library.Recipes…
        var p=Library.Packaging[r.Pack];var g=r.Cooking!;  // ↳ Initialisiert p mit Library.Packaging[r.Pack]
        // Zutat ist die Frucht der bevorzugten Sorte: Apfel, Zwetschge, Quitte und weitere Baumfrüchte.
        string fruit=Content.Goods[key].Input;  // ↳ Initialisiert fruit mit Content.Goods[key].Input
        int left=Packs.Left(p.Id);  // ↳ Initialisiert left mit Packs.Left(p.Id)
        string? origin=SourceLot(fruit,g,grade);  // ↳ Initialisiert origin mit SourceLot(fruit,g,grade)
        int quality=origin==g.Preferred?Math.Min(2,grade+1):grade;  // ↳ Initialisiert quality mit je nach origin==g.Preferred entweder Math.Min(2,grade… oder grade
        return new(r,p,FreeIngredient(fruit,grade),left,g.Cost+p.Container!.Price,  // ↳ Liefert eine neue Instanz mit (r,p,FreeIngredient(fruit,grade),left,g…
            Game.Value(fruit,grade,g.Count),Game.Price(key,quality),g.Nights,left==0,quality,origin);  // ↳ Übergibt Game.Value(fruit,grade,g.Count)
    }  // ↳ Ende von ForecastBatch
}  // ↳ Ende von Valley
