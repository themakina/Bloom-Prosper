using System.Text.Json;
using Bloom;
namespace Tal;

public sealed record PotItem(string Plant,SupplyKind Section,string Form,int Height,string Blossom,decimal Price)
{
    internal sealed record Row(string Plant,string Section,string Form,int Height,string Blossom,decimal Price);
    internal static Dictionary<string,PotItem> Load(){
        using var file=typeof(PotItem).Assembly.GetManifestResourceStream("Gartencenter.json")!;
        var rows=JsonSerializer.Deserialize<Row[]>(file,Data.Json)!;
        Dictionary<string,PotItem> items=[];
        foreach(var r in rows){
            if(!Valley.Atlas.Names.TryGetValue(r.Plant,out var plant)||plant.Taxon.Group!="Pflanze"||plant.Warning!=""||
               !Enum.TryParse<SupplyKind>(r.Section,out var group)||group is <SupplyKind.Kräuter or >SupplyKind.Kübelpflanzen||
               r.Form is not ("Busch" or "Dolde" or "Stern" or "Baum" or "Nadel" or "Strauch" or "Fächer")||
               r.Height is <20 or >150||!Euro.Valid(r.Price)||r.Price<=0||r.Blossom.Length!=6||!r.Blossom.All(Uri.IsHexDigit)||
               !items.TryAdd(r.Plant,new(r.Plant,group,r.Form,r.Height,r.Blossom,r.Price)))
                throw new InvalidDataException("Gartencenter · ungültige Topfpflanze "+r.Plant);
        }
        return items;
    }
}
public sealed partial class Valley
{
    static readonly Lazy<Dictionary<string,PotItem>> Nursery=new(PotItem.Load);
    public static IReadOnlyDictionary<string,PotItem> Pots=>Nursery.Value;
    internal static IEnumerable<SupplyItem> GardenGoods(){
        foreach(var card in Library.Varieties.Values){
            var v=card.Orchard!;var fruit=FruitOf(card.Id);
            yield return new(card.Id,card.Name,SupplyKind.Obstbäume,2800,8900,4,1,
                $"{fruit.Tree[..^4]}jungbaum · ab Tag {v.First} möglich · Lagerung {v.Keep} Tage. Im Bauplan Sorte wählen.");
        }
        foreach(var (id,g) in Content.Goods.Where(k=>Content.Crop(k.Key)))
            yield return new("bulk."+id,g.Name+" · 6er",SupplyKind.Großpackungen,218,650,8,2,"Sechs Saatportionen. Beim Entladen automatisch aufgeteilt.");
        foreach(var (key,p) in Pots){
            var f=Atlas.Names[key];
            int litres=p.Height switch{<45=>2,<85=>4,_=>6};
            yield return new(key,f.Name,p.Section,litres*720,litres*1300,2,1,
                $"{p.Height} cm · {litres} l Topf · zur Gestaltung. Nach Abholung aufstellbar, keine Ernte.");
        }
    }
    public static bool Potted(string key)=>Pots.ContainsKey(key);
    public static string SeedOf(string key)=>key.StartsWith("bulk.",StringComparison.Ordinal)?key[5..]:key;
    public string ShopTerms(SupplyItem p)=>(Potted(p.Key)?Atlas.Names[p.Key].Terms:
        p.Kind==SupplyKind.Obstbäume?$"{FruitOf(p.Key).Tree} Obstbaum Baumschule {FruitOf(p.Key).Name} "+Library.Cards[p.Key].Description:
        p.Kind is SupplyKind.Saatgut or SupplyKind.Großpackungen?Content.Goods[SeedOf(p.Key)].Latin:"")+OfferTerms(p.Key);
    bool SaplingReady(Site b)=>b.Cultivar is {} key&&InStore(key)>0;
    internal bool InDelivery(string key)=>PendingPurchase is {} o&&o.Slice(o.Delivered,o.Total()).Any(x=>x.Line.Key==key);
    bool ValidNursery(){
        if(S.Retail?.Planted is {} ledger)
            foreach(var (key,n) in ledger)
                if(!Library.Varieties.ContainsKey(key)||n<1||n>(S.Retail.Shelves.GetValueOrDefault(key)?.Received??0))return false;
        foreach(var group in S.Sites.Where(b=>b.Kind=="pot").GroupBy(b=>b.Display!))
            if((S.Retail?.Shelves.GetValueOrDefault(group.Key)?.Received??0)<group.Count())return false;
        return true;
    }
}