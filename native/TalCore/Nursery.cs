using System.Text.Json;  // ↳ Importiert System.Text.Json
using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public sealed record PotItem(string Plant,SupplyKind Section,string Form,int Height,string Blossom,decimal Price)  // ↳ Definiert den Datensatz PotItem
{  // ↳ Beginn von PotItem
    public int Litres=>Height switch{<45=>2,<85=>4,_=>6};  // ↳ Kübelgröße nach Wuchshöhe. Fachmarkt, Lieferung und Hofatlas nennen dieselbe Literzahl.
    internal sealed record Row(string Plant,string Section,string Form,int Height,string Blossom,decimal Price);  // ↳ Definiert den Datensatz Row
    internal static Dictionary<string,PotItem> Load(){  // ↳ Definiert Load mit Rückgabetyp Dictionary<string,PotItem>
        using var file=typeof(PotItem).Assembly.GetManifestResourceStream("Gartencenter.json")!;  // ↳ Initialisiert file mit typeof(PotItem).Assembly…
        var rows=JsonSerializer.Deserialize<Row[]>(file,Data.Json)!;  // ↳ Initialisiert rows mit JsonSerializer.Deserialize<Row[]>(file…
        Dictionary<string,PotItem> items=[];  // ↳ Initialisiert items mit []
        foreach(var r in rows){  // ↳ Verarbeitet jedes r aus rows
            if(!Valley.Atlas.Names.TryGetValue(r.Plant,out var plant)||plant.Taxon.Group!="Pflanze"||plant.Warning!=""||  // ↳ Lehnt die Eingabe mit InvalidDataException ab, falls !Valley.Atlas.Names.TryGetValue(r.Plant…
               !Enum.TryParse<SupplyKind>(r.Section,out var group)||group is <SupplyKind.Kräuter or >SupplyKind.Kübelpflanzen||  // ↳ Ergänzt die Bedingung !Valley.Atlas.Names.TryGetValue(r.Plant…
               r.Form is not ("Busch" or "Dolde" or "Stern" or "Baum" or "Nadel" or "Strauch" or "Fächer")||  // ↳ Ergänzt die Bedingung !Valley.Atlas.Names.TryGetValue(r.Plant…
               r.Height is <20 or >150||!Euro.Valid(r.Price)||r.Price<=0||r.Blossom.Length!=6||!r.Blossom.All(Uri.IsHexDigit)||  // ↳ Ergänzt die Bedingung !Valley.Atlas.Names.TryGetValue(r.Plant…
               !items.TryAdd(r.Plant,new(r.Plant,group,r.Form,r.Height,r.Blossom,r.Price)))  // ↳ Ergänzt die Bedingung !Valley.Atlas.Names.TryGetValue(r.Plant…
                throw new InvalidDataException("Gartencenter · ungültige Topfpflanze "+r.Plant);  // ↳ Lehnt die Eingabe mit InvalidDataException ab
        }  // ↳ Ende von Schleife über rows
        return items;  // ↳ Liefert items
    }  // ↳ Ende von Load
}  // ↳ Ende von PotItem
public sealed partial class Valley  // ↳ Definiert die Klasse Valley
{  // ↳ Beginn von Valley
    static readonly Lazy<Dictionary<string,PotItem>> Nursery=new(PotItem.Load);  // ↳ Initialisiert Nursery mit eine neue Instanz mit (PotItem.Load)
    public static IReadOnlyDictionary<string,PotItem> Pots=>Nursery.Value;  // ↳ Pots liefert Nursery.Value
    internal static IEnumerable<SupplyItem> GardenGoods(){  // ↳ Definiert GardenGoods mit Rückgabetyp IEnumerable<SupplyItem>
        foreach(var card in Library.Varieties.Values){  // ↳ Verarbeitet jedes card aus Library.Varieties.Values
            var v=card.Orchard!;var fruit=FruitOf(card.Id);  // ↳ Initialisiert v mit card.Orchard!
            yield return new(card.Id,card.Name,SupplyKind.Obstbäume,2800,8900,4,1,  // ↳ Gibt new(card.Id,card.Name,SupplyKind.Obstbäume… als nächsten Wert aus
                $"{fruit.Tree[..^4]}jungbaum · ab Tag {v.First} möglich · Lagerung {v.Keep} Tage. Im Bauplan Sorte wählen.");  // ↳ Übergibt $"{fruit.Tree[..^4]}jungbaum · ab Tag {v…
        }  // ↳ Ende von Schleife über Library.Varieties.Values
        foreach(var (id,g) in Content.Goods.Where(k=>Content.Crop(k.Key)))  // ↳ Setzt GardenGoods fort
            yield return new("bulk."+id,g.Name+" · 6er",SupplyKind.Großpackungen,218,650,8,2,"Sechs Saatportionen. Beim Entladen automatisch aufgeteilt.");  // ↳ Gibt new("bulk."+id,g.Name+" · 6er",SupplyKind… als nächsten Wert aus
        foreach(var (key,p) in Pots){  // ↳ Setzt GardenGoods fort
            var f=Atlas.Names[key];  // ↳ Initialisiert f mit Atlas.Names[key]
            int litres=p.Litres;  // ↳ Übernimmt die gemeinsame Kübelgröße der Topfpflanze.
            yield return new(key,f.Name,p.Section,litres*720,litres*1300,2,1,  // ↳ Gibt new(key,f.Name,p.Section,litres*720… als nächsten Wert aus
                $"{p.Height} cm · {litres} l Topf · zur Gestaltung. Nach Abholung aufstellbar, keine Ernte.");  // ↳ Übergibt $"{p.Height} cm · {litres} l Topf · zur…
        }  // ↳ Ende von GardenGoods
    }  // ↳ Ende von GardenGoods
    public static bool Potted(string key)=>Pots.ContainsKey(key);  // ↳ Potted liefert Pots.ContainsKey(key)
    public static string OfferTime(SupplyKind kind){  // ↳ Verkaufszeit einer Abteilung als Satzteil, gemeinsam für Katalogkarte und Hofatlas.
        var times=OfferSeasons(kind).Select(i=>Content.Seasons[i]).ToArray();  // ↳ Jahreszeiten aus dem Spielkalender, in denen die Abteilung anbietet.
        return times.Length==4?"ganzjährig":"im "+string.Join(", ",times[..^1])+" und "+times[^1];  // ↳ Etwa „im Frühling, Sommer und Herbst“.
    }  // ↳ Ende von OfferTime
    public static string SeedOf(string key)=>key.StartsWith("bulk.",StringComparison.Ordinal)?key[5..]:TradeVarietyOf(key)?.Crop??key;  // ↳ Großpackung und Handelssorte (BP-036.04) führen zur Kultur, sonst bleibt die Kennung.
    public string ShopTerms(SupplyItem p)=>(Potted(p.Key)?Atlas.Names[p.Key].Terms:  // ↳ ShopTerms liefert (Potted(p.Key)?Atlas.Names[p.Key].Terms: p…
        p.Kind==SupplyKind.Obstbäume?$"{FruitOf(p.Key).Tree} Obstbaum Baumschule {FruitOf(p.Key).Name} "+Library.Cards[p.Key].Description:  // ↳ Verknüpft die Teilausdrücke mit ==
        p.Kind is SupplyKind.Saatgut or SupplyKind.Großpackungen?Content.Goods[SeedOf(p.Key)].Latin:"")+OfferTerms(p.Key);  // ↳ Ergänzt die Deklaration von ShopTerms
    bool SaplingReady(Site b)=>b.Cultivar is {} key&&InStore(key)>0;  // ↳ SaplingReady liefert b.Cultivar is {} key&&InStore(key)>0
    internal bool InDelivery(string key)=>PendingPurchase is {} o&&o.Slice(o.Delivered,o.Total()).Any(x=>x.Line.Key==key);  // ↳ InDelivery liefert PendingPurchase is {} o&&o.Slice(o…
    bool ValidNursery(){  // ↳ Definiert ValidNursery mit Rückgabetyp bool
        if(S.Retail?.Planted is {} ledger)  // ↳ Führt den Zweig aus, wenn S.Retail?.Planted is {} ledger
            foreach(var (key,n) in ledger)  // ↳ Setzt ValidNursery fort
                if(!Library.Varieties.ContainsKey(key)||n<1||n>(S.Retail.Shelves.GetValueOrDefault(key)?.Received??0))return false;  // ↳ Liefert false, falls !Library.Varieties.ContainsKey(key…
        foreach(var group in S.Sites.Where(b=>b.Kind=="pot").GroupBy(b=>b.Display!))  // ↳ Verarbeitet jedes group aus S.Sites.Where(b=>b.Kind=="pot").GroupBy(b…
            if((S.Retail?.Shelves.GetValueOrDefault(group.Key)?.Received??0)<group.Count())return false;  // ↳ Liefert false, falls (S.Retail?.Shelves.GetValueOrDefault…
        return true;  // ↳ Liefert true
    }  // ↳ Ende von ValidNursery
}  // ↳ Ende von Valley