using System.Text.Json;  // ↳ Importiert System.Text.Json
using System.Text.Json.Serialization;  // ↳ Importiert System.Text.Json.Serialization
using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// The books are saved with their keys in ordinal order. A farm that was loaded in between
// then writes the same bytes as one that kept running, whatever was removed and added on the way.
public sealed class SortedMap<V>:JsonConverter<Dictionary<string,V>>  // ↳ Definiert die Klasse SortedMap mit JsonConverter<Dictionary<string,V>>
{  // ↳ Beginn von SortedMap
    public override Dictionary<string,V> Read(ref Utf8JsonReader reader,Type type,JsonSerializerOptions options){  // ↳ Definiert Read mit Rückgabetyp Dictionary<string,V>
        if(reader.TokenType!=JsonTokenType.StartObject)throw new JsonException();  // ↳ Lehnt die Eingabe mit JsonException ab, falls reader.TokenType!=JsonTokenType…
        Dictionary<string,V> map=[];  // ↳ Initialisiert map mit []
        while(reader.Read()&&reader.TokenType==JsonTokenType.PropertyName){  // ↳ Wiederholt den Block, solange reader.Read()&&reader.TokenType=…
            string key=reader.GetString()!;  // ↳ Initialisiert key mit reader.GetString()!
            reader.Read();  // ↳ Ruft reader.Read auf
            map[key]=JsonSerializer.Deserialize<V>(ref reader,options)!;  // ↳ Setzt map[key] auf JsonSerializer.Deserialize<V>(ref reader…
        }  // ↳ Ende von while-Schleife
        return map;  // ↳ Liefert map
    }  // ↳ Ende von Read
    public override void Write(Utf8JsonWriter writer,Dictionary<string,V> value,JsonSerializerOptions options){  // ↳ Definiert die Aktion Write
        writer.WriteStartObject();  // ↳ Ruft writer.WriteStartObject auf
        foreach(var (key,item) in value.OrderBy(p=>p.Key,StringComparer.Ordinal)){  // ↳ Setzt Write fort
            writer.WritePropertyName(key);  // ↳ Ruft writer.WritePropertyName mit key auf
            JsonSerializer.Serialize(writer,item,options);  // ↳ Ruft JsonSerializer.Serialize auf
        }  // ↳ Ende von Write
        writer.WriteEndObject();  // ↳ Ruft writer.WriteEndObject auf
    }  // ↳ Ende von Write
}  // ↳ Ende von SortedMap
public sealed class SortedIds<V>:JsonConverter<Dictionary<int,V>>  // ↳ Definiert die Klasse SortedIds mit JsonConverter<Dictionary<int,V>>
{  // ↳ Beginn von SortedIds
    public override Dictionary<int,V> Read(ref Utf8JsonReader reader,Type type,JsonSerializerOptions options){  // ↳ Definiert Read mit Rückgabetyp Dictionary<int,V>
        if(reader.TokenType!=JsonTokenType.StartObject)throw new JsonException();  // ↳ Lehnt die Eingabe mit JsonException ab, falls reader.TokenType!=JsonTokenType…
        Dictionary<int,V> map=[];  // ↳ Initialisiert map mit []
        while(reader.Read()&&reader.TokenType==JsonTokenType.PropertyName){  // ↳ Wiederholt den Block, solange reader.Read()&&reader.TokenType=…
            string key=reader.GetString()!;  // ↳ Initialisiert key mit reader.GetString()!
            if(!int.TryParse(key,System.Globalization.NumberStyles.None,System.Globalization.CultureInfo.InvariantCulture,out int id)||  // ↳ Lehnt die Eingabe mit JsonException ab, falls !int.TryParse(key,System.Globalization…
               id.ToString(System.Globalization.CultureInfo.InvariantCulture)!=key)throw new JsonException();  // ↳ Verknüpft die Teilausdrücke mit !=
            reader.Read();  // ↳ Ruft reader.Read auf
            map[id]=JsonSerializer.Deserialize<V>(ref reader,options)!;  // ↳ Setzt map[id] auf JsonSerializer.Deserialize<V>(ref reader…
        }  // ↳ Ende von while-Schleife
        return map;  // ↳ Liefert map
    }  // ↳ Ende von Read
    public override void Write(Utf8JsonWriter writer,Dictionary<int,V> value,JsonSerializerOptions options){  // ↳ Definiert die Aktion Write
        writer.WriteStartObject();  // ↳ Ruft writer.WriteStartObject auf
        foreach(var (id,item) in value.OrderBy(p=>p.Key)){  // ↳ Setzt Write fort
            writer.WritePropertyName(id.ToString(System.Globalization.CultureInfo.InvariantCulture));  // ↳ Ruft writer.WritePropertyName auf
            JsonSerializer.Serialize(writer,item,options);  // ↳ Ruft JsonSerializer.Serialize auf
        }  // ↳ Ende von Write
        writer.WriteEndObject();  // ↳ Ruft writer.WriteEndObject auf
    }  // ↳ Ende von Write
}  // ↳ Ende von SortedIds

// Sets are saved in a fixed order as well: ordinal for names, ascending for ids.
// A HashSet keeps the order of its history, which made two equal farms write different bytes.
public sealed class SortedNames:JsonConverter<HashSet<string>>  // ↳ Definiert die Klasse SortedNames mit JsonConverter<HashSet<string>>
{  // ↳ Beginn von SortedNames
    public override HashSet<string> Read(ref Utf8JsonReader reader,Type type,JsonSerializerOptions options)=>  // ↳ Read liefert eine neue Instanz mit (JsonSerializer.Deserialize<string[]>(ref…
        new(JsonSerializer.Deserialize<string[]>(ref reader,options)??throw new JsonException());  // ↳ Ergänzt die Deklaration von Read
    public override void Write(Utf8JsonWriter writer,HashSet<string> value,JsonSerializerOptions options)=>  // ↳ Write liefert JsonSerializer.Serialize(writer,value…
        JsonSerializer.Serialize(writer,value.Order(StringComparer.Ordinal).ToArray(),options);  // ↳ Ruft JsonSerializer.Serialize auf
}  // ↳ Ende von SortedNames
public sealed class SortedNumbers:JsonConverter<HashSet<int>>  // ↳ Definiert die Klasse SortedNumbers mit JsonConverter<HashSet<int>>
{  // ↳ Beginn von SortedNumbers
    public override HashSet<int> Read(ref Utf8JsonReader reader,Type type,JsonSerializerOptions options)=>  // ↳ Read liefert eine neue Instanz mit (JsonSerializer.Deserialize<int[]>(ref…
        new(JsonSerializer.Deserialize<int[]>(ref reader,options)??throw new JsonException());  // ↳ Ergänzt die Deklaration von Read
    public override void Write(Utf8JsonWriter writer,HashSet<int> value,JsonSerializerOptions options)=>  // ↳ Write liefert JsonSerializer.Serialize(writer,value…
        JsonSerializer.Serialize(writer,value.Order().ToArray(),options);  // ↳ Ruft JsonSerializer.Serialize auf
}  // ↳ Ende von SortedNumbers

// Betriebsrechnung. The books observe the one booking place and the physical flow of goods.
// Nothing here moves money, creates or removes goods, or changes a price.
public sealed class CostPool  // ↳ Definiert die Klasse CostPool
{  // ↳ Beginn von CostPool
    public string K="";  // ↳ Initialisiert K mit ""
    [JsonConverter(typeof(SortedMap<decimal>))]public Dictionary<string,decimal> Parts=[];  // ↳ Initialisiert Parts mit []
    public decimal Value=>Parts.Values.Sum();  // ↳ Value liefert die Summe für Parts.Values
}  // ↳ Ende von CostPool
public sealed class ProductLine  // ↳ Definiert die Klasse ProductLine
{  // ↳ Beginn von ProductLine
    public int Sold,Lost,Own,Helper;  // ↳ Legt Sold, Lost, Own, Helper vom Typ int an
    public decimal Revenue,Wage,Loss,OwnCost;  // ↳ Legt Revenue, Wage, Loss, OwnCost vom Typ decimal an
    [JsonConverter(typeof(SortedMap<decimal>))]public Dictionary<string,decimal> Parts=[];  // ↳ Initialisiert Parts mit []
    public decimal Cost=>Parts.Values.Sum();  // ↳ Cost liefert die Summe für Parts.Values
    public decimal Margin=>Revenue-Cost-Wage;  // ↳ Margin liefert Revenue-Cost-Wage
    public decimal Out=>Cost+Loss+OwnCost;  // ↳ Out liefert Cost+Loss+OwnCost
}  // ↳ Ende von ProductLine
public sealed class CostDay  // ↳ Definiert die Klasse CostDay
{  // ↳ Beginn von CostDay
    public int Day;  // ↳ Legt Day vom Typ int an
    public decimal Labour,Written,Depreciation,Disposal;  // ↳ Legt Labour, Written, Depreciation, Disposal vom Typ decimal an
    // BP-065.23 · Buchwert der zurückgegebenen Vorräte. Die Gutschrift ist eine eigene Einnahme.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public decimal Returned;  // ↳ Legt Returned vom Typ decimal an
    [JsonConverter(typeof(SortedMap<decimal>))]public Dictionary<string,decimal> Stocked=[],Invested=[];  // ↳ Legt Stocked, Invested vom Typ Dictionary<string,decimal> an
    [JsonConverter(typeof(SortedMap<ProductLine>))]public Dictionary<string,ProductLine> Products=[];  // ↳ Initialisiert Products mit []
    public decimal Kept=>Labour+Stocked.Values.Sum()+Invested.Values.Sum();  // ↳ Kept liefert Labour+Stocked.Values.Sum()+Invested…
    public decimal Out=>Written+Returned+Products.Values.Sum(p=>p.Out);  // ↳ Out liefert Written+Returned+Products.Values.Sum(p=>p…
}  // ↳ Ende von CostDay
// Straight-line wear from the day after Day. Life zero never wears (land).
public sealed record Asset(int Day,string Kind,string Name,decimal Cost,int Life,int Site=0)  // ↳ Definiert den Datensatz Asset
{  // ↳ Beginn von Asset
    public decimal Worn(int closed)=>Life<=0?0:Euro.Round(Cost*Math.Clamp(closed-Day,0,Life)/Life);  // ↳ Worn liefert je nach Life<=0 entweder 0 oder Euro.Round…
    public decimal Worth(int closed)=>Cost-Worn(closed);  // ↳ Worth liefert Cost-Worn(closed)
}  // ↳ Ende von Asset
public sealed record SaleNote(int Day,string K,int Units,decimal Value,decimal Cost,string Via,int Buyer);  // ↳ Definiert den Datensatz SaleNote
public sealed class CostBook  // ↳ Definiert die Klasse CostBook
{  // ↳ Beginn von CostBook
    public int Since,Closed;  // ↳ Legt Since, Closed vom Typ int an
    public decimal Opening,Earned;  // ↳ Legt Opening, Earned vom Typ decimal an
    [JsonConverter(typeof(SortedMap<decimal>))]public Dictionary<string,decimal> Inputs=[];  // ↳ Initialisiert Inputs mit []
    [JsonConverter(typeof(SortedIds<CostPool>))]public Dictionary<int,CostPool> Centres=[],Lots=[];  // ↳ Legt Centres, Lots vom Typ Dictionary<int,CostPool> an
    public List<Asset> Assets=[];  // ↳ Initialisiert Assets mit []
    public List<CostDay> Days=[];  // ↳ Initialisiert Days mit []
    [JsonConverter(typeof(SortedMap<ProductLine>))]public Dictionary<string,ProductLine> Totals=[];  // ↳ Initialisiert Totals mit []
    public List<SaleNote> Notes=[];  // ↳ Initialisiert Notes mit []
    // Prognose: what each of the last nights expected of the till. Absent until the first night.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)]public List<ForecastNote>? Outlooks;  // ↳ Legt Outlooks vom Typ List<ForecastNote>? an
}  // ↳ Ende von CostBook

public sealed partial class Valley  // ↳ Definiert die Klasse Valley
{  // ↳ Beginn von Valley
    public const string SeedPart="Saatgut",FeedPart="Dünger",FodderPart="Futter",StockPart="Besatz",InputPart="Zutaten",  // ↳ Legt SeedPart, FeedPart, FodderPart, StockPart, InputPart, ProcessPart, PackPart, CoolingPart, LabourPart, FeePart vom Typ string an
        ProcessPart="Verarbeitung",PackPart="Gebinde",CoolingPart="Kühlung",LabourPart="Arbeitslohn",FeePart="Gebühr";  // ↳ Ergänzt das Feld SeedPart
    const string BatteryAssetName="Batteriespeicher";  // ↳ Kauf und Eröffnungsbilanz benennen dieselbe Anlage gleich.
    const int BookDays=112,NoteLimit=40;  // ↳ Legt BookDays, NoteLimit vom Typ int an
    internal CostBook Books=>S.Books??=AdoptBooks(S);  // ↳ Books liefert S.Books??=AdoptBooks(S)

    // Transient context of the entry or task in progress. Never saved, never read across calls.
    TaskOrder? costJob;  // ↳ Legt costJob vom Typ TaskOrder? an
    int paySite;  // ↳ Legt paySite vom Typ int an
    readonly List<(string Account,string Part,decimal Amount)> heldCost=[];  // ↳ Initialisiert heldCost mit []
    readonly record struct OpenSale(int Units,decimal Value,decimal Cost,string? Via,int Buyer);  // ↳ Definiert den Datensatz OpenSale
    readonly Dictionary<string,OpenSale> openSales=[];  // ↳ Initialisiert openSales mit []

    static void Tally(Dictionary<string,decimal> values,string key,decimal amount)=>  // ↳ Tally liefert values[key]=values.GetValueOrDefault(key)…
        values[key]=values.GetValueOrDefault(key)+amount;  // ↳ Setzt values[key] auf values.GetValueOrDefault(key)+amount
    static void Untally(Dictionary<string,decimal> values,string key,decimal amount){  // ↳ Definiert die Aktion Untally
        decimal left=values.GetValueOrDefault(key)-amount;  // ↳ Initialisiert left mit values.GetValueOrDefault(key)-amount
        if(left<=0)values.Remove(key);else values[key]=left;  // ↳ Entfernt key aus values, falls left<=0
    }  // ↳ Ende von Untally
    static ProductLine LineOf(Dictionary<string,ProductLine> rows,string k){  // ↳ Definiert LineOf mit Rückgabetyp ProductLine
        if(!rows.TryGetValue(k,out var line))rows[k]=line=new();  // ↳ Setzt rows[k] auf line=new(), falls !rows.TryGetValue(k,out var line)
        return line;  // ↳ Liefert line
    }  // ↳ Ende von LineOf
    static bool Pooled(string kind)=>kind is "wege" or "ausstattung" or "material" or "pflanze" or "tier";  // ↳ Pooled liefert kind is "wege" or "ausstattung" or…
    public static bool CollectiveAsset(string kind)=>Pooled(kind);  // ↳ CollectiveAsset liefert Pooled(kind)
    public static int AssetYears(string kind)=>kind switch{  // ↳ AssetYears liefert den passenden Fall für kind
        "bau"=>10,"technik"=>8,"wege"=>6,"ausstattung"=>8,"geraet"=>5,"material"=>8,"baum"=>12,"pflanze"=>4,"tier"=>3,_=>0};  // ↳ Für "bau" gilt 10
    public static string AssetClass(string kind)=>kind switch{  // ↳ AssetClass liefert den passenden Fall für kind
        "bau"=>"Gebäude und Anlagen","technik"=>"Kühltechnik","wege"=>"Wege, Zäune und Leuchten","ausstattung"=>"Hofausstattung",  // ↳ Für "bau" gilt "Gebäude und Anlagen"
        "geraet"=>"Geräte und Werkzeug","material"=>"Bauteile","baum"=>"Obstbäume","pflanze"=>"Zierpflanzen","tier"=>"Tiere",  // ↳ Für "geraet" gilt "Geräte und Werkzeug"
        "land"=>"Grundstücke",_=>"Sonstiges"};  // ↳ Für "land" gilt "Grundstücke"
    // Small collective items of one week form a single entry that wears from the following week.
    static int PoolDay(int day)=>((Math.Max(1,day)-1)/7+1)*7;  // ↳ PoolDay liefert ((Math.Max(1,day)-1)/7+1)*7
    static void AddAsset(CostBook book,int day,int year,string kind,string name,decimal cost,int site){  // ↳ Definiert die Aktion AddAsset
        if(cost<=0)return;  // ↳ Beendet den Aufruf, falls cost<=0
        if(site==0&&Pooled(kind)){day=PoolDay(day);name=AssetClass(kind);}  // ↳ Führt den Zweig aus, wenn site==0&&Pooled(kind)
        int life=AssetYears(kind)*year;  // ↳ Initialisiert life mit AssetYears(kind)*year
        int i=book.Assets.FindIndex(a=>a.Day==day&&a.Kind==kind&&a.Name==name&&a.Life==life&&a.Site==site);  // ↳ Initialisiert i mit book.Assets.FindIndex(a=>a.Day==day&&a…
        if(i<0)book.Assets.Add(new(day,kind,name,cost,life,site));  // ↳ Ergänzt new(day,kind,name,cost,life,site… in book.Assets, falls i<0
        else book.Assets[i]=book.Assets[i] with{Cost=book.Assets[i].Cost+cost};  // ↳ Führt den Alternativzweig aus
    }  // ↳ Ende von AddAsset
    static IEnumerable<(string Key,int Units,decimal Value)> OnOrder(State s){  // ↳ Definiert OnOrder mit Rückgabetyp IEnumerable<(string Key,int Units,decimal…
        if(s.Retail?.Order is not {FromShop:true} order)yield break;  // ↳ Beendet die Folge, falls s.Retail?.Order is not {FromShop:true}…
        foreach(var (line,_,count) in order.Slice(order.Delivered,order.Total())){  // ↳ Setzt OnOrder fort
            var kind=RangeGoods[line.Key].Kind;  // ↳ Initialisiert kind mit RangeGoods[line.Key].Kind
            decimal value=Euro.Round(line.Price*count/line.Units);  // ↳ Initialisiert value mit den gerundeten Wert aus (line.Price*count/line.Units)
            if(kind==SupplyKind.Großpackungen)yield return (SeedOf(line.Key),count*6,value);  // ↳ Gibt (SeedOf(line.Key),count*6,value) als nächsten Wert aus, falls kind==SupplyKind.Großpackungen
            else if(kind is SupplyKind.Saatgut or SupplyKind.Küche||s.Farm.Items.ContainsKey(line.Key))  // ↳ Sonst gilt die Bedingung kind is SupplyKind.Saatgut or SupplyKind…
                yield return (kind==SupplyKind.Saatgut?SeedOf(line.Key):line.Key,count,value);  // ↳ Saat einer Handelssorte zählt zum Saatvorrat ihrer Kultur.
        }  // ↳ Ende von OnOrder
    }  // ↳ Ende von OnOrder

    // A new farm starts with its seed at list price. Nothing else has a cost yet.
    internal static CostBook OpenBooks(State s){  // ↳ Definiert OpenBooks mit Rückgabetyp CostBook
        var f=s.Farm;  // ↳ Initialisiert f mit s.Farm
        var book=new CostBook{Since=f.Day,Closed=f.Day-1};  // ↳ Initialisiert book mit ein neues Objekt vom Typ CostBook
        foreach(var (key,n) in f.Seeds)  // ↳ Setzt OpenBooks fort
            if(n>0&&Content.Crop(key))book.Inputs[key]=Content.Goods[key].Seed*n;  // ↳ Setzt book.Inputs[key] auf Content.Goods[key].Seed*n, falls n>0&&Content.Crop(key)
        foreach(var (key,n) in f.Items)  // ↳ Setzt OpenBooks fort
            if(n>0&&Content.Supplies.TryGetValue(key,out var supply)&&supply.Cost>0)book.Inputs[key]=supply.Cost*n;  // ↳ Setzt book.Inputs[key] auf supply.Cost*n, falls n>0&&Content.Supplies.TryGetValue(key…
        if(s.Packs is {} packs)  // ↳ Führt den Zweig aus, wenn s.Packs is {} packs
            foreach(string id in packs.Bought.Keys)  // ↳ Verarbeitet jedes id aus packs.Bought.Keys
                if(packs.Left(id)>0&&Library.Packaging.TryGetValue(id,out var card))  // ↳ Setzt book.Inputs[id] auf den gerundeten Wert aus (card.Container!.Price*packs.Left(id)), falls packs.Left(id)>0&&Library.Packaging…
                    book.Inputs[id]=Euro.Round(card.Container!.Price*packs.Left(id));  // ↳ Setzt book.Inputs[id] auf den gerundeten Wert aus (card.Container!.Price*packs.Left(id))
        foreach(var (key,_,value) in OnOrder(s))Tally(book.Inputs,key,value);  // ↳ Setzt OpenBooks fort
        book.Opening=f.Money+book.Inputs.Values.Sum()-(s.Finance?.Loan?.Principal??0);  // ↳ Setzt book.Opening auf f.Money+book.Inputs.Values.Sum()-(s…
        return book;  // ↳ Liefert book
    }  // ↳ Ende von OpenBooks
    // An older farm receives an opening balance. Supplies count at list price, standing buildings at
    // their price less the wear of their age. Goods already in store keep no production cost.
    // The books begin with the morning of the open day: what its daybook already holds stays the
    // income and expense of that day, exactly as the ledger shows it.
    internal static CostBook AdoptBooks(State s){  // ↳ Definiert AdoptBooks mit Rückgabetyp CostBook
        var book=OpenBooks(s);  // ↳ Initialisiert book mit OpenBooks(s)
        var f=s.Farm;  // ↳ Initialisiert f mit s.Farm
        int year=4*f.Options.Length;  // ↳ Initialisiert year mit 4*f.Options.Length
        foreach(var site in s.Sites){  // ↳ Verarbeitet jedes site aus s.Sites
            if(site.Owner!=0||site.Kind is "bed" or "pot" or "yard" or "hut" or "well"||!Spec.All.ContainsKey(site.Kind))continue;  // ↳ Wechselt zum nächsten Durchlauf, falls site.Owner!=0||site.Kind is "bed" or…
            decimal price=site.Price;  // ↳ Initialisiert price mit site.Price
            if(price<=0)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls price<=0
            int built=Math.Clamp(site.BuiltDay,1,f.Day);  // ↳ Initialisiert built mit den begrenzten Wert aus (site.BuiltDay,1,f.Day)
            if(site.Kind is "path" or "fence" or "lamp")AddAsset(book,built,year,"wege","",price,0);  // ↳ Ruft AddAsset auf, falls site.Kind is "path" or "fence" or "lamp"
            else if(site.Kind=="apple")AddAsset(book,built,year,"baum",FruitName(site.Cultivar),price,site.Id);  // ↳ Sonst gilt die Bedingung site.Kind=="apple"
            else AddAsset(book,built,year,"bau",site.Spec.Name,price,site.Id);  // ↳ Führt den Alternativzweig aus
        }  // ↳ Ende von Schleife über s.Sites
        if(s.Flow is {} flow)  // ↳ Führt den Zweig aus, wenn s.Flow is {} flow
            foreach(var (id,room) in flow.Rooms.OrderBy(x=>x.Key)){  // ↳ Setzt AdoptBooks fort
                AddAsset(book,f.Day,year,"technik","Kühlzelle",Cooler.Price*room.Racks,id);  // ↳ Ruft AddAsset auf
                if(room.Solar)AddAsset(book,f.Day,year,"technik","Solardach",Cooler.Solar,id);  // ↳ Ruft AddAsset auf, falls room.Solar
                if(room.Battery!=null)AddAsset(book,f.Day,year,"technik",BatteryAssetName,Cooler.Battery,id);  // ↳ Jeden vorhandenen Speicher einmal dem richtigen Schuppen zuordnen.
            }  // ↳ Ende von Bedingung s.Flow is {} flow
        if(f.Up.GetValueOrDefault("bag")>0)AddAsset(book,f.Day,year,"geraet","Erntekorb",BasketCost,0);  // ↳ Ruft AddAsset auf, falls f.Up.GetValueOrDefault("bag")>0
        if(s.Barrow)AddAsset(book,f.Day,year,"geraet","Schubkarre",BarrowPrice,0);  // ↳ Ruft AddAsset auf, falls s.Barrow
        if(s.Fishery?.Rod==true)AddAsset(book,f.Day,year,"geraet","Angel",Fishery.RodPrice,0);  // ↳ Ruft AddAsset auf, falls s.Fishery?.Rod==true
        if(s.Retail is {} shop)  // ↳ Führt den Zweig aus, wenn s.Retail is {} shop
            foreach(var (key,shelf) in shop.Shelves.OrderBy(x=>x.Key,StringComparer.Ordinal))  // ↳ Setzt AdoptBooks fort
                if(shelf.Received>0&&RangeGoods.TryGetValue(key,out var article)&&article.Kind==SupplyKind.Werkzeuge)  // ↳ Ruft AddAsset auf, falls shelf.Received>0&&RangeGoods.TryGetValue…
                    AddAsset(book,f.Day,year,"geraet",article.Name,Library.Cards[key].Implement!.Price,0);  // ↳ Ruft AddAsset auf
        if(s.Land.Any(p=>p.Owner==0&&p.Key!=default)){  // ↳ Führt den Zweig aus, wenn s.Land.Any(p=>p.Owner==0&&p.Key!=default…
            var first=Populate(s.Seed,s.Name,s.Male,s.VillageEdition).S.Land;  // ↳ Initialisiert first mit Populate(s.Seed,s.Name,s.Male,s…
            foreach(var parcel in s.Land.Where(p=>p.Owner==0&&p.Key!=default))  // ↳ Verarbeitet jedes parcel aus s.Land.Where(p=>p.Owner==0&&p.Key!=default…
                if(first.Find(p=>p.Key==parcel.Key) is {Owner:-1} offer)AddAsset(book,f.Day,year,"land","Grundstück",offer.Price,0);  // ↳ Ruft AddAsset auf, falls first.Find(p=>p.Key==parcel.Key) is…
        }  // ↳ Ende von Bedingung s.Land.Any(p=>p.Owner==0&&p.Key!…
        if(s.Outfields is {} owned)foreach(var (key,plot) in owned.Plots.OrderBy(p=>p.Value.Order)){  // ↳ Außenflächen mit ihrem gezahlten Preis (BP-012.05).
            AddAsset(book,f.Day,year,"land",Outfields.Asset,plot.Price,0);  // ↳ Grundstück, das nicht zur Hoffläche zählt.
            if(plot.Path>0&&Tract.Parse(key) is {} at)AddAsset(book,f.Day,year,"wege","",Outfields.PathPrice(at),0);  // ↳ Der hergerichtete Weg wie die Wege am Hof.
        }  // ↳ Ende der Außenflächen
        book.Opening+=book.Assets.Sum(a=>a.Worth(book.Closed))-(f.Log.Gain-f.Log.Cost);  // ↳ Ergänzt book.Opening um book.Assets.Sum(a=>a.Worth…
        return book;  // ↳ Liefert book
    }  // ↳ Ende von AdoptBooks

    CostDay CostToday(){  // ↳ Definiert CostToday mit Rückgabetyp CostDay
        var days=Books.Days;  // ↳ Initialisiert days mit Books.Days
        if(days.Count>0&&days[^1].Day==F.Day)return days[^1];  // ↳ Liefert days[^1], falls days.Count>0&&days[^1].Day==F.Day
        var row=new CostDay{Day=F.Day};  // ↳ Initialisiert row mit ein neues Objekt vom Typ CostDay
        days.Add(row);  // ↳ Ergänzt row in days
        return row;  // ↳ Liefert row
    }  // ↳ Ende von CostToday
    CostDay? CostRow(int day,bool create){  // ↳ Definiert CostRow mit Rückgabetyp CostDay?
        var days=Books.Days;  // ↳ Initialisiert days mit Books.Days
        int i=days.FindIndex(x=>x.Day>=day);  // ↳ Initialisiert i mit days.FindIndex(x=>x.Day>=day)
        if(i>=0&&days[i].Day==day)return days[i];  // ↳ Liefert days[i], falls i>=0&&days[i].Day==day
        if(!create)return null;  // ↳ Liefert null, falls !create
        var row=new CostDay{Day=day};  // ↳ Initialisiert row mit ein neues Objekt vom Typ CostDay
        days.Insert(i<0?days.Count:i,row);  // ↳ Ruft days.Insert auf
        return row;  // ↳ Liefert row
    }  // ↳ Ende von CostRow
    // Today's row and the lifetime row of a product always move together.
    ProductLine[] BookLines(string k)=>[LineOf(CostToday().Products,k),LineOf(Books.Totals,k)];  // ↳ BookLines liefert [LineOf(CostToday().Products,k),LineOf…
    CostPool CostCentre(int id,string k){  // ↳ Definiert CostCentre mit Rückgabetyp CostPool
        var centres=Books.Centres;  // ↳ Initialisiert centres mit Books.Centres
        if(!centres.TryGetValue(id,out var pool))centres[id]=pool=new();  // ↳ Setzt centres[id] auf pool=new(), falls !centres.TryGetValue(id,out var pool)
        if(k!="")pool.K=k;  // ↳ Setzt pool.K auf k, falls k!=""
        return pool;  // ↳ Liefert pool
    }  // ↳ Ende von CostCentre
    CostPool LotCost(Lot lot){  // ↳ Definiert LotCost mit Rückgabetyp CostPool
        var pools=Books.Lots;  // ↳ Initialisiert pools mit Books.Lots
        if(!pools.TryGetValue(lot.Origin,out var pool))pools[lot.Origin]=pool=new(){K=lot.K};  // ↳ Setzt pools[lot.Origin] auf pool=new(){K=lot.K}, falls !pools.TryGetValue(lot.Origin,out var…
        return pool;  // ↳ Liefert pool
    }  // ↳ Ende von LotCost
    string? InputKey(string item)=>item!=""&&(Content.Crop(item)||F.Items.ContainsKey(item)||Library.Packaging.ContainsKey(item))?item:null;  // ↳ InputKey liefert je nach item!=""&&(Content.Crop… entweder item oder null
    // Units that share the value of a supply: what is on the farm plus what is paid and still on its way.
    int Supply(string key){  // ↳ Definiert Supply mit Rückgabetyp int
        if(key==Pasture.HayKey)return S.Pasture?.Purchased??0;  // ↳ Gekauftes Heu zählt in Gramm auf dem gemeinsamen Heuboden, die Ballen sind sofort dort (BP-052.02).
        int n=Content.Crop(key)?F.Seeds.GetValueOrDefault(key):F.Items.TryGetValue(key,out int held)?held:  // ↳ Initialisiert n mit je nach Content.Crop(key) entweder F.Seeds.GetValueO… oder F.Items.TryGetVal…
            Library.Packaging.ContainsKey(key)?Packs.Left(key):0;  // ↳ Sucht key in Library.Packaging
        foreach(var (article,units,_) in OnOrder(S))if(article==key)n+=units;  // ↳ Setzt Supply fort
        return n;  // ↳ Liefert n
    }  // ↳ Ende von Supply
    // Moves the cost of n out of `of` units. The last unit takes the exact remainder.
    static decimal MoveCost(CostPool from,int n,int of,Func<CostPool> to,string? fold=null){  // ↳ Definiert MoveCost mit Rückgabetyp decimal
        decimal moved=0;  // ↳ Initialisiert moved mit 0
        foreach(string part in from.Parts.Keys.ToArray()){  // ↳ Verarbeitet jedes part aus from.Parts.Keys.ToArray()
            decimal value=from.Parts[part],take=n>=of?value:Euro.Round(value*n/of);  // ↳ Legt value, take vom Typ decimal an
            if(take<=0)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls take<=0
            if(take>=value)from.Parts.Remove(part);else from.Parts[part]=value-take;  // ↳ Entfernt part aus from.Parts, falls take>=value
            Tally(to().Parts,fold??part,take);  // ↳ Ruft Tally auf
            moved+=take;  // ↳ Ergänzt moved um take
        }  // ↳ Ende von Schleife über from.Parts.Keys.ToArray()
        return moved;  // ↳ Liefert moved
    }  // ↳ Ende von MoveCost
    void SpreadCost(CostPool drawn,Lot[] lots){  // ↳ Definiert die Aktion SpreadCost
        int total=lots.Sum(l=>l.N);  // ↳ Initialisiert total mit die Summe für lots
        foreach(var (part,amount) in drawn.Parts){  // ↳ Setzt SpreadCost fort
            int seen=0;decimal given=0;  // ↳ Initialisiert seen mit 0
            foreach(var lot in lots){  // ↳ Verarbeitet jedes lot aus lots
                seen+=lot.N;  // ↳ Ergänzt seen um lot.N
                decimal piece=Euro.Round(amount*seen/total)-given;  // ↳ Initialisiert piece mit Euro.Round(amount*seen/total)-given
                given+=piece;  // ↳ Ergänzt given um piece
                if(piece>0)Tally(LotCost(lot).Parts,part,piece);  // ↳ Ruft Tally auf, falls piece>0
            }  // ↳ Ende von Schleife über lots
        }  // ↳ Ende von SpreadCost
    }  // ↳ Ende von SpreadCost
    void UseInput(string key,int before,Func<CostPool> to,string part){  // ↳ Definiert die Aktion UseInput
        var inputs=Books.Inputs;  // ↳ Initialisiert inputs mit Books.Inputs
        int used=before-Supply(key);  // ↳ Initialisiert used mit before-Supply(key)
        if(used<=0||!inputs.TryGetValue(key,out decimal value))return;  // ↳ Beendet den Aufruf, falls used<=0||!inputs.TryGetValue(key,out…
        decimal take=used>=before?value:Euro.Round(value*used/before);  // ↳ Initialisiert take mit je nach used>=before entweder value oder Euro.Round…
        if(take>=value)inputs.Remove(key);else inputs[key]=value-take;  // ↳ Entfernt key aus inputs, falls take>=value
        if(take>0)Tally(to().Parts,part,take);  // ↳ Ruft Tally auf, falls take>0
    }  // ↳ Ende von UseInput
    // Heu vom Heuboden (BP-052.02): Gekauftes Heu ist wie Hühnerfutter Vorrat, bis eine Gruppe es frisst. Jeder Ballen kostet
    // gleich viel, darum trägt jedes gefressene Gramm gekauften Heus denselben Anteil. Er geht nach Futterbedarf auf die
    // Kostenstellen der Tiere dieser Gruppe. Heu aus der eigenen Mahd kostet nichts.
    internal void HayEaten(Herd h,int before){  // ↳ before ist das gekaufte Heu vor der Fütterung dieser Gruppe in Gramm.
        int need=h.Animals.Sum(a=>a.Profile.Feed),seen=0;decimal given=0;  // ↳ Futterbedarf der Gruppe und Stand der Verteilung.
        if(need<=0)return;  // ↳ Eine leere Gruppe frisst nichts, der Vorrat behält seinen Wert.
        var eaten=new CostPool();  // ↳ Buchwert des gefressenen Heus.
        UseInput(Pasture.HayKey,before,()=>eaten,FodderPart);  // ↳ Anteil nach Gramm, wer den Boden leert, nimmt den ganzen Restwert.
        foreach(var a in h.Animals){  // ↳ Tiere in Einzugsfolge.
            seen+=a.Profile.Feed;decimal share=Euro.Round(eaten.Value*seen/need)-given;given+=share;  // ↳ Anteil nach dem Bedarf des Tiers, ohne Rundungsrest.
            if(share>0)Tally(CostCentre(a.Id,a.Profile.Product).Parts,FodderPart,share);  // ↳ Schafe tragen es zur Wolle, Ziegen zur Milch.
        }  // ↳ Ende der Tiere.
    }  // ↳ Ende von HayEaten
    // Freie eigene Saat zum anteiligen Buchwert abschreiben. Reservierte Portionen behalten ihren Wert.
    void DropInput(string key,int before){  // ↳ Definiert die Aktion DropInput
        decimal value=RemoveStockValue(key,before,null);  // ↳ Initialisiert value mit RemoveStockValue(key,before,null)
        if(value>0)CostToday().Written+=value;  // ↳ Ergänzt CostToday().Written um value, falls value>0
    }  // ↳ Ende von DropInput
    // BP-065.23 · Eine Rückgabe wird erst bei Übergabe bezahlt. Ein verlorener Mengenrabatt
    // bleibt Teil des Buchwerts der übrigen Packungen und erhöht deren spätere Verbrauchskosten.
    void ReturnInput(string key,int before,decimal refund){  // ↳ Definiert die Aktion ReturnInput
        decimal value=RemoveStockValue(key,before,refund);  // ↳ Initialisiert value mit RemoveStockValue(key,before,refund)
        if(value>0)CostToday().Returned+=value;  // ↳ Ergänzt CostToday().Returned um value, falls value>0
    }  // ↳ Ende von ReturnInput
    decimal RemoveStockValue(string key,int before,decimal? refund){  // ↳ Definiert RemoveStockValue mit Rückgabetyp decimal
        var inputs=Books.Inputs;  // ↳ Initialisiert inputs mit Books.Inputs
        int gone=before-Supply(key);  // ↳ Initialisiert gone mit before-Supply(key)
        if(gone<=0||!inputs.TryGetValue(key,out decimal value))return 0;  // ↳ Liefert 0, falls gone<=0||!inputs.TryGetValue(key,out…
        decimal take=gone>=before?value:refund.HasValue?Math.Min(value,refund.Value):Euro.Round(value*gone/before);  // ↳ Initialisiert take mit je nach gone>=before entweder value oder refund.HasValue?M…
        if(take>=value)inputs.Remove(key);else inputs[key]=value-take;  // ↳ Entfernt key aus inputs, falls take>=value
        return take;  // ↳ Liefert take
    }  // ↳ Ende von UseInput
    void KeepInput(string account,string key,decimal cost){  // ↳ Definiert die Aktion KeepInput
        Tally(Books.Inputs,key,cost);  // ↳ Ruft Tally auf
        Tally(CostToday().Stocked,account,cost);  // ↳ Ruft Tally auf
    }  // ↳ Ende von KeepInput
    void Capitalise(string account,string kind,string name,decimal cost,int site=0){  // ↳ Definiert die Aktion Capitalise
        AddAsset(Books,F.Day,4*F.Options.Length,kind,name,cost,site);  // ↳ Ruft AddAsset auf
        Tally(CostToday().Invested,account,cost);  // ↳ Ruft Tally auf
    }  // ↳ Ende von Capitalise
    void DisposeCooling(int id){  // ↳ Beim Abbau bleibt der Schuppen erhalten und kann noch am selben Tag neu ausgestattet werden.
        var book=Books;  // ↳ Den letzten abgeschlossenen Tag als Stichtag für die Restwerte verwenden.
        for(int i=book.Assets.Count-1;i>=0;i--){  // ↳ Alle Einbauten dieses Standorts entfernen, auch nach schrittweisem Ausbau.
            var asset=book.Assets[i];  // ↳ Andere Kühlhäuser und Gebäude behalten ihre eigenen Anlagenkarten.
            if(asset.Kind!="technik"||asset.Site!=id)continue;  // ↳ Nur die abgebaute Kühltechnik ausbuchen.
            CostToday().Disposal+=asset.Worth(book.Closed);  // ↳ Der Abgang mindert das Ergebnis ohne Erstattung an der Kasse.
            book.Assets.RemoveAt(i);  // ↳ Beim Tagesabschluss darf kein zweiter Abgang anfallen.
        }  // ↳ Frühere Einträge behalten beim Entfernen ihre Position.
    }  // ↳ Ende der Ausbuchung der Kühltechnik.
    // Teilabgang einer Anlage am Standort, etwa verkaufte Möbel eines Hauses (BP-021.37). Jede passende Karte verliert denselben
    // Anteil ihrer Anschaffungskosten. Der Unterschied der Restwerte geht als Abgang ins Ergebnis, damit Abschreibung und Abgang
    // zusammen genau die Anschaffung ergeben. Ein voller Anteil entfernt die Karten.
    void DisposeShare(int site,string kind,string name,decimal part,decimal whole){  // ↳ part und whole in derselben Einheit, etwa Katalogpreise.
        if(part<=0||whole<=0)return;  // ↳ Nichts abzugeben.
        var book=Books;  // ↳ Stichtag ist der letzte abgeschlossene Tag wie bei DisposeCooling.
        for(int i=book.Assets.Count-1;i>=0;i--){  // ↳ Alle Karten dieser Anlage, auch aus verschiedenen Kauftagen.
            var asset=book.Assets[i];  // ↳ Karte im Anlagenbuch.
            if(asset.Site!=site||asset.Kind!=kind||asset.Name!=name)continue;  // ↳ Nur die genannte Anlage am Standort.
            var kept=asset with{Cost=part>=whole?0:asset.Cost-Euro.Round(asset.Cost*part/whole)};  // ↳ Verbleibende Anschaffungskosten.
            CostToday().Disposal+=asset.Worth(book.Closed)-kept.Worth(book.Closed);  // ↳ Restwert des abgegebenen Teils mindert das Ergebnis.
            if(kept.Cost<=0)book.Assets.RemoveAt(i);else book.Assets[i]=kept;  // ↳ Leere Karten verschwinden.
        }  // ↳ Ende der Karten.
    }  // ↳ Ende von DisposeShare
    void ScrapCentre(int id){  // ↳ Definiert die Aktion ScrapCentre
        if(!Books.Centres.Remove(id,out var pool))return;  // ↳ Beendet den Aufruf, falls !Books.Centres.Remove(id,out var pool)
        WriteOff(pool);  // ↳ Ruft WriteOff mit pool auf
    }  // ↳ Ende von ScrapCentre
    void WriteOff(CostPool pool){  // ↳ Definiert die Aktion WriteOff
        decimal value=pool.Value;  // ↳ Initialisiert value mit pool.Value
        if(value<=0)return;  // ↳ Beendet den Aufruf, falls value<=0
        if(Produce(pool.K))foreach(var line in BookLines(pool.K))line.Loss+=value;  // ↳ Führt den Zweig aus, wenn Produce(pool.K)
        else CostToday().Written+=value;  // ↳ Führt den Alternativzweig aus
    }  // ↳ Ende von WriteOff
    Dictionary<int,int> UnitsByOrigin(string key,int grade)=>S.Lots.Where(l=>l.K==key&&l.Q==grade)  // ↳ UnitsByOrigin liefert S.Lots.Where(l=>l.K==key&&l.Q==grade)…
        .GroupBy(l=>l.Origin).ToDictionary(g=>g.Key,g=>g.Sum(l=>l.N));  // ↳ Ergänzt die Argumente von S.Lots.Where(l=>l.K==key&&l…

    void Pay(string account,decimal cost,string item="",int units=0,int site=0){  // ↳ Definiert die Aktion Pay
        if(!Euro.Valid(cost)||F.Money<cost)throw new InvalidOperationException("Ungültige Zahlung");  // ↳ Lehnt die Eingabe mit InvalidOperationException ab, falls !Euro.Valid(cost)||F.Money<cost
        if(cost==0)return;  // ↳ Beendet den Aufruf, falls cost==0
        paySite=site;  // ↳ Setzt paySite auf site
        try{Game.BookMoney(account,-cost,item,units);}  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
        finally{paySite=0;}  // ↳ Führt die Abschlussarbeiten auch im Fehlerfall aus
    }  // ↳ Ende von Pay

    // Every entry of the booking place arrives here once, after the money has moved.
    void PostEntry(string account,decimal value,string item,int units){  // ↳ Definiert die Aktion PostEntry
        if(value>0){  // ↳ Führt den Zweig aus, wenn value>0
            if(account is "Markt" or "Direktverkauf" or "Lieferungen"&&Produce(item)){  // ↳ Führt den Zweig aus, wenn account is "Markt" or "Direktverkauf" or…
                int n=account=="Direktverkauf"?0:units;  // ↳ Initialisiert n mit je nach account=="Direktverkauf" entweder 0 oder units
                foreach(var line in BookLines(item)){line.Revenue+=value;line.Sold+=n;}  // ↳ Verarbeitet jedes line aus BookLines(item)
                var sale=openSales.GetValueOrDefault(item);  // ↳ Initialisiert sale mit openSales.GetValueOrDefault(item)
                openSales[item]=sale with{Units=sale.Units+n,Value=sale.Value+value};  // ↳ Setzt openSales[item] auf eine Kopie von sale mit angepassten Werten
            }  // ↳ Ende von Bedingung account is "Markt" or…
            return;  // ↳ Beendet den Aufruf
        }  // ↳ Ende von Bedingung value>0
        decimal cost=-value;  // ↳ Initialisiert cost mit -value
        var job=costJob;  // ↳ Initialisiert job mit costJob
        switch(account){  // ↳ Wählt den Fall für account
            case "Saatgut" or "Hofbedarf" or "Gebinde":  // ↳ Ergänzt die Deklaration von Fallunterscheidung für account
                if(InputKey(item) is {} key)KeepInput(account,key,cost);  // ↳ Ruft KeepInput auf, falls InputKey(item) is {} key
                break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
            case "Verarbeitung":  // ↳ Material eines Verarbeitungsgangs.
                if(job?.Tool is "cook" or Smokery.Tool or "pas_cheese" or "pas_yogurt")HoldCost(account,ProcessPart,cost);  // ↳ Wie am Herd tragen Späne, Lab und Salz sowie Kultur und Gläser die neue Charge.
                break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
            case "Heu":  // ↳ Heuballen für den Heuboden der Offenställe (BP-052.02).
                if(job is {Tool:"pas_hay"})KeepInput(account,Pasture.HayKey,cost);  // ↳ Vorrat zum Einkaufswert wie Hühnerfutter, zu Kosten wird er erst beim Fressen.
                break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
            case "Bienenfutter":  // ↳ Zuckerlösung am Bienenstand (BP-052.01).
                if(job is {Tool:"bee_feed"}){  // ↳ Nur die Gabe an ein Volk, wie das Futter am Teich.
                    Tally(CostCentre(job.Id,"honig").Parts,FodderPart,cost);  // ↳ Das Futter trägt der nächste Honig dieses Stands.
                    Tally(CostToday().Stocked,account,cost);  // ↳ Aktiviert im Bestand statt im laufenden Aufwand.
                }  // ↳ Ende der Gabe.
                break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
            case "Imkereibedarf":  // ↳ Gläser der Honigernte und Dochte der Kerzen (BP-052.01).
                if(job is {Tool:"bee_harvest" or "bee_candle"})HoldCost(account,job.Tool=="bee_harvest"?PackPart:ProcessPart,cost);  // ↳ Erst die neue Charge trägt sie, wie Gebinde und Verarbeitung am Herd.
                break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
            case "Angeln":  // ↳ Behandelt den Wert "Angeln"
                if(job?.Tool=="fish_catch")HoldCost(account,FeePart,cost);  // ↳ Ruft HoldCost auf, falls job?.Tool=="fish_catch"
                break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
            case Outskirts.Account:  // ↳ Tageskarte am Talbach (BP-093.01).
                if(job?.Tool==Outskirts.Tool)HoldCost(account,FeePart,cost);  // ↳ Wie die Tageskarte am Dorfsee trägt sie der Fang dieses Gangs, ohne Fang bleibt sie Aufwand des Tages.
                break;  // ↳ Andere Zahlungen auf dieses Konto gibt es nicht.
            case "Teichbesatz" or "Teichfutter":  // ↳ Ergänzt die Deklaration von Fallunterscheidung für account
                if(job!=null&&By(job.Id)?.Kind=="pond"){  // ↳ Führt den Zweig aus, wenn job!=null&&By(job.Id)?.Kind=="pond"
                    Tally(CostCentre(job.Id,job.K).Parts,account=="Teichbesatz"?StockPart:FodderPart,cost);  // ↳ Ruft Tally auf
                    Tally(CostToday().Stocked,account,cost);  // ↳ Ruft Tally auf
                }  // ↳ Ende von Bedingung job!=null&&By(job.Id)?.Kind=…
                break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
            case "Kühlstrom":  // ↳ Behandelt den Wert "Kühlstrom"
                if(paySite!=0)ChillCost(paySite,cost);  // ↳ Ruft ChillCost auf, falls paySite!=0
                break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
            case PondCare.Account:  // ↳ Strom für Belüfter und Eisfreihalter (BP-047.09, 047.10).
                if(paySite!=0&&By(paySite)?.Kind=="pond"&&PoolAt(paySite) is {Total:>0} pond){  // ↳ Mit Besatz trägt der Fischbestand den Strom wie das Futter.
                    Tally(CostCentre(paySite,pond.Carp.Total>=pond.Tench.Total?"carp":"tench").Parts,PondCare.Account,cost);  // ↳ Kostenstelle des Teichs unter der häufigeren Art.
                    Tally(CostToday().Stocked,account,cost);  // ↳ Aktiviert im Bestand statt im laufenden Aufwand.
                }  // ↳ Ohne Fische bleibt der Strom laufender Aufwand des Tages.
                break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
            case ConstructionAccount:  // ↳ Behandelt den Wert ConstructionAccount
                if(item is "path" or "fence" or "lamp")Capitalise(account,"wege","",cost);  // ↳ Ruft Capitalise auf, falls item is "path" or "fence" or "lamp"
                else if(item=="battery")Capitalise(account,"technik",BatteryAssetName,cost,paySite);  // ↳ Den gezahlten Preis am Einbauort über die Nutzungsdauer der Kühltechnik abschreiben.
                else if(item is "cold" or "solar")Capitalise(account,"technik",item=="cold"?"Kühlzelle":"Solardach",cost,paySite);  // ↳ Sonst gilt die Bedingung item is "cold" or "solar"
                else if(item==FurnitureItem&&paySite!=0)Capitalise(account,"ausstattung",FurnitureAsset,cost,paySite);  // ↳ Möbel des Eigenheims als Hofausstattung am Haus, mit dem Haus abgehend (BP-021.36).
                else if(paySite!=0&&Spec.All.TryGetValue(item,out var spec))Capitalise(account,"bau",spec.Name,cost,paySite);  // ↳ Sonst gilt die Bedingung paySite!=0&&Spec.All.TryGetValue(item,out…
                else Capitalise(account,"ausstattung","",cost);  // ↳ Führt den Alternativzweig aus
                break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
            case "Ausrüstung" or "Ausbau":  // ↳ Ergänzt die Deklaration von Fallunterscheidung für account
                Capitalise(account,"geraet",item switch{"bag"=>"Erntekorb","barrow"=>"Schubkarre","rod"=>"Angel","station"=>"Wetterstation","gauge"=>"Regenmesser","hose"=>"Schlauchwagen","aerator"=>"Teichbelüfter","deicer"=>"Eisfreihalter","vent"=>"Fensteröffner","shade"=>"Schattiergewebe",  // ↳ Korb, Karre, Angel, Wetterstation, Teichgeräte, Glasgeräte und Küchenzubehör erscheinen mit eigenem Namen unter den Anlagen.
                    "sieve"=>"Durchwurfsieb","worms"=>"Wurmkiste","trog"=>"Weidetränke",_=>KitchenToolName(item)??"Ausrüstung"},cost,  // ↳ Sieb und Wurmkiste der Kompostecke (BP-048.05, BP-048.03) und die Weidetränke am Offenstall (BP-051.03) ebenso.
                    item is "aerator" or "deicer" or "trog"?paySite:0);  // ↳ Teichgeräte gehören zum Teich, die Weidetränke zu ihrem Offenstall, beide gehen beim Abbau mit ab.
                break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
            case "Grundstücke":Capitalise(account,"land","Grundstück",cost);break;  // ↳ Behandelt den Wert "Grundstücke"
            case Outfields.Account:  // ↳ Außenflächen weit draußen (BP-012.05): die Fläche als Grundstück ohne Abschreibung, der Weg wie die Wege am Hof.
                if(item=="weg")Capitalise(account,"wege","",cost);else Capitalise(account,"land",Outfields.Asset,cost);  // ↳ Name „Außenfläche“ hält sie aus der Hoffläche heraus.
                break;  // ↳ Andere Zahlungen auf dieses Konto gibt es nicht.
            case "Baumschule":  // ↳ Behandelt den Wert "Baumschule"
                Capitalise(account,"baum",paySite!=0?FruitName(Library.Varieties.ContainsKey(item)?item:null):AssetClass("baum"),cost,paySite);  // ↳ Ruft Capitalise auf
                break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
            case "Tierkauf":Capitalise(account,"tier","",cost);break;  // ↳ Behandelt den Wert "Tierkauf"
            case "Pflanzfilter":  // ↳ Behandelt den Wert "Pflanzfilter"
                if(job!=null&&By(job.Id)?.Kind=="pond")Capitalise(account,"bau","Pflanzfilter",cost,job.Id);  // ↳ Ruft Capitalise auf, falls job!=null&&By(job.Id)?.Kind=="pond"
                break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
        }  // ↳ Ende von Fallunterscheidung für account
    }  // ↳ Ende von PostEntry
    void HoldCost(string account,string part,decimal cost){  // ↳ Definiert die Aktion HoldCost
        heldCost.Add((account,part,cost));  // ↳ Ergänzt (account,part,cost) in heldCost
        Tally(CostToday().Stocked,account,cost);  // ↳ Ruft Tally auf
    }  // ↳ Ende von HoldCost
    void SettleHeld(CostPool to){  // ↳ Definiert die Aktion SettleHeld
        foreach(var (_,part,amount) in heldCost)Tally(to.Parts,part,amount);  // ↳ Setzt SettleHeld fort
        heldCost.Clear();  // ↳ Leert heldCost
    }  // ↳ Ende von SettleHeld
    // A fee without a product stays an ordinary expense of the day.
    void ReleaseHeld(){  // ↳ Definiert die Aktion ReleaseHeld
        foreach(var (account,_,amount) in heldCost)Untally(CostToday().Stocked,account,amount);  // ↳ Setzt ReleaseHeld fort
        heldCost.Clear();  // ↳ Leert heldCost
    }  // ↳ Ende von ReleaseHeld
    // Power of one night belongs to the goods that were cooled in that room.
    void ChillCost(int room,decimal cost){  // ↳ Definiert die Aktion ChillCost
        var lots=S.Lots.Where(l=>l.Store==room&&Chillable(l)&&InRoom(l)>0).ToArray();  // ↳ Initialisiert lots mit ein Array aus S.Lots.Where(l=>l.Store==room&&Chillable(l…
        int total=lots.Sum(InRoom);  // ↳ Initialisiert total mit die Summe für lots
        if(total==0)return;  // ↳ Beendet den Aufruf, falls total==0
        int seen=0;decimal given=0;  // ↳ Initialisiert seen mit 0
        foreach(var lot in lots){  // ↳ Verarbeitet jedes lot aus lots
            seen+=InRoom(lot);  // ↳ Ergänzt seen um InRoom(lot)
            decimal share=Euro.Round(cost*seen/total)-given;  // ↳ Initialisiert share mit Euro.Round(cost*seen/total)-given
            given+=share;  // ↳ Ergänzt given um share
            if(share>0)Tally(LotCost(lot).Parts,CoolingPart,share);  // ↳ Ruft Tally auf, falls share>0
        }  // ↳ Ende von Schleife über lots
        Tally(CostToday().Stocked,"Kühlstrom",cost);  // ↳ Ruft Tally auf
    }  // ↳ Ende von ChillCost
    // The paid receipt of the garden centre decides what becomes a supply and what an asset.
    // Mitbringsel aus den Orten (BP-012.08) laufen mit ihrem eigenen Konto über dieselbe Zuordnung.
    void KeepPurchase(IEnumerable<ReceiptLine> lines,string account="Fachmarkt"){  // ↳ Ohne Konto wie bisher der Fachmarkt, sonst etwa „Dorfläden“.
        foreach(var line in lines){  // ↳ Verarbeitet jedes line aus lines
            var article=RangeGoods[line.Key];  // ↳ Initialisiert article mit RangeGoods[line.Key]
            switch(article.Kind){  // ↳ Wählt den Fall für article.Kind
                case SupplyKind.Saatgut or SupplyKind.Küche:KeepInput(account,SeedOf(line.Key),line.Price);break;  // ↳ Sortensaat erhöht den Buchwert der Saat ihrer Kultur, Gläser bleiben unter ihrer Kennung.
                case SupplyKind.Großpackungen:KeepInput(account,SeedOf(line.Key),line.Price);break;  // ↳ Behandelt den Wert SupplyKind.Großpackungen
                case SupplyKind.Garten or SupplyKind.Tierbedarf:  // ↳ Ergänzt die Deklaration von Fallunterscheidung für article.Kind
                    if(F.Items.ContainsKey(line.Key))KeepInput(account,line.Key,line.Price);  // ↳ Ruft KeepInput auf, falls F.Items.ContainsKey(line.Key)
                    break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
                case SupplyKind.Werkzeuge:Capitalise(account,"geraet",article.Name,line.Price);break;  // ↳ Behandelt den Wert SupplyKind.Werkzeuge
                case SupplyKind.Bauteile:Capitalise(account,"material","",line.Price);break;  // ↳ Behandelt den Wert SupplyKind.Bauteile
                case SupplyKind.Obstbäume:Capitalise(account,"baum",AssetClass("baum"),line.Price);break;  // ↳ Behandelt den Wert SupplyKind.Obstbäume
                default:Capitalise(account,"pflanze","",line.Price);break;  // ↳ Behandelt alle übrigen Werte
            }  // ↳ Ende von Fallunterscheidung für article.Kind
        }  // ↳ Ende von Schleife über lines
    }  // ↳ Ende von KeepPurchase
    // A line taken back on the same day leaves the books as if it had never been built.
    void UnbuildLine(decimal cost){  // ↳ Definiert die Aktion UnbuildLine
        var book=Books;  // ↳ Initialisiert book mit Books
        int day=PoolDay(F.Day);  // ↳ Initialisiert day mit PoolDay(F.Day)
        int i=book.Assets.FindLastIndex(a=>a.Kind=="wege"&&a.Site==0&&a.Day==day);  // ↳ Initialisiert i mit book.Assets.FindLastIndex(a=>a.Kind=…
        if(i<0)return;  // ↳ Beendet den Aufruf, falls i<0
        var entry=book.Assets[i];  // ↳ Initialisiert entry mit book.Assets[i]
        decimal back=Math.Min(cost,entry.Cost);  // ↳ Initialisiert back mit den kleineren Wert aus (cost,entry.Cost)
        if(back>=entry.Cost)book.Assets.RemoveAt(i);else book.Assets[i]=entry with{Cost=entry.Cost-back};  // ↳ Ruft book.Assets.RemoveAt mit i auf, falls back>=entry.Cost
        Untally(CostToday().Invested,ConstructionAccount,back);  // ↳ Ruft Untally auf
    }  // ↳ Ende von UnbuildLine

    // Wages already booked are assigned to the place of the work. Nothing is booked a second time.
    // Work at a place whose harvest of today is still on the farm belongs to that harvest: picking it
    // and carrying it home. Other work joins the cost of what grows there. Work without a product
    // stays wage without assignment. The choice reads saved state only, so a loaded farm decides alike.
    internal void LabourAt(int site,decimal amount){  // ↳ Definiert die Aktion LabourAt
        if(amount<=0||amount!=Euro.Round(amount))return;  // ↳ Beendet den Aufruf, falls amount<=0||amount!=Euro.Round(amount)
        decimal open=F.Log.Expense.GetValueOrDefault("Löhne")-(CostRow(F.Day,false)?.Labour??0);  // ↳ Initialisiert open mit F.Log.Expense.GetValueOrDefault("Löhne")-…
        amount=Math.Min(amount,open);  // ↳ Setzt amount auf den kleineren Wert aus (amount,open)
        if(amount<=0)return;  // ↳ Beendet den Aufruf, falls amount<=0
        var bed=F.Find(site);  // ↳ Initialisiert bed mit F.Find(site)
        var reaped=S.Lots.Where(l=>l.Source==site&&l.Day==F.Day).MaxBy(l=>l.Origin);  // ↳ Initialisiert reaped mit S.Lots.Where(l=>l.Source==site&&l.Day==F…
        CostPool pool;  // ↳ Legt pool vom Typ CostPool an
        if(reaped!=null&&(bed==null||bed.Crop==""||bed.Crop==reaped.K))pool=LotCost(reaped);  // ↳ Setzt pool auf LotCost(reaped), falls reaped!=null&&(bed==null||bed.Crop=…
        else if(CentreAlive(site))  // ↳ Sonst gilt die Bedingung CentreAlive(site)
            pool=CostCentre(site,bed is {Crop:not ""}?bed.Crop:S.Flocks.Any(f=>f.Id==site)?"egg":S.Trees.Any(t=>t.Id==site)?FruitOf(By(site)?.Cultivar).Key:"");  // ↳ Setzt pool auf CostCentre(site,bed is {Crop:not ""}?bed…
        else return;  // ↳ Führt den Alternativzweig aus
        Tally(pool.Parts,LabourPart,amount);  // ↳ Ruft Tally auf
        CostToday().Labour+=amount;  // ↳ Ergänzt CostToday().Labour um amount
    }  // ↳ Ende von LabourAt
    // Bloom Workforce reports every finished task of an employee with the wage of its minutes.
    partial void LabourDone(int site,decimal amount)=>LabourAt(site,amount);  // ↳ LabourDone liefert LabourAt(site,amount)

    // Every finished task passes through here. Costs follow what the task really used and produced.
    public (int Fresh,int Seed,int Sale) WorkReceipts{get;private set;}  // ↳ Nur für die laufende Ansicht zählen, beim Laden ohne alte Bestätigungen beginnen.
    Result CostedStep(Agent actor,TaskOrder j){  // ↳ Definiert CostedStep mit Rückgabetyp Result
        var book=Books;  // ↳ Initialisiert book mit Books
        heldCost.Clear();  // ↳ Leert heldCost
        int next=F.Next,batches=F.Kitchen.Count,eggs=0,harvests=1;  // ↳ Legt next, batches, eggs, harvests vom Typ int an
        string input="",pack="";  // ↳ Legt input, pack vom Typ string an
        Dictionary<int,int>? stock=null;  // ↳ Initialisiert stock mit null
        Dictionary<int,int>? yields=null;int hay=0;  // ↳ Vlies und Euter je Weidetier sowie der Heuvorrat vor der Arbeit (BP-052.02).
        var bed=F.Find(j.Id);  // ↳ Merkt das verarbeitete Beet vor dem Erntegang.
        int pickedBefore=bed?.PickedCrop??0;  // ↳ Die letzte Ladung setzt den Zähler zurück. Frühere Körbe sind bereits bewertet.
        var growth=Growth(bed);  // ↳ Kultur und Alter des Beets vor der Arbeit für das Ortsklima merken.
        switch(j.Tool){  // ↳ Wählt den Fall für j.Tool
            case "sow":input=j.K;break;  // ↳ Behandelt den Wert "sow"
            case "feed":input="compost";break;  // ↳ Behandelt den Wert "feed"
            case "hen_feed":input="wheat";break;  // ↳ Behandelt den Wert "hen_feed"
            case "save_seed":input=bed?.Crop??"";break;  // ↳ Behandelt den Wert "save_seed"
            case "harvest":  // ↳ Behandelt den Wert "harvest"
                if(bed is {Crop:not ""})harvests=Math.Max(1,bed.Definition.Cycles-bed.Round);  // ↳ Setzt harvests auf den größeren Wert aus (1,bed.Definition.Cycles-bed.Round), falls bed is {Crop:not ""}
                break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
            case "hen_collect":eggs=S.Flocks.Find(f=>f.Id==j.Id)?.Eggs.Count??0;break;  // ↳ Behandelt den Wert "hen_collect"
            case "cook":  // ↳ Behandelt den Wert "cook"
                if(Content.Goods.TryGetValue(j.K,out var recipe)&&recipe.Input is {Length:>0} raw)stock=UnitsByOrigin(raw,j.Q);  // ↳ Setzt stock auf UnitsByOrigin(raw,j.Q), falls Content.Goods.TryGetValue(j.K,out var…
                if(Library.Recipes.TryGetValue(j.K,out var card))pack=card.Pack;  // ↳ Setzt pack auf card.Pack, falls Library.Recipes.TryGetValue(j.K,out var…
                break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
            case "snack":stock=UnitsByOrigin(j.K,j.Q);break;  // ↳ Behandelt den Wert "snack"
            case Smokery.Tool:stock=UnitsByOrigin(j.K,j.Q);break;  // ↳ Räuchern (BP-047.13): Herkunft der frischen Fische vor dem Gang merken.
            case "pas_spin":stock=UnitsByOrigin("wolle",j.Q);break;  // ↳ Verspinnen (BP-054.01): Herkunft der Wolle vor dem Gang merken.
            case "pas_cheese" or "pas_yogurt":stock=UnitsByOrigin("milch",j.Q);break;  // ↳ Käse und Joghurt: Herkunft der Milch vor dem Gang merken.
            case "pas_shear" or "pas_milk":yields=HerdAt(j.Id)?.Animals.ToDictionary(a=>a.Id,a=>a.Wool+a.Udder);break;  // ↳ Vlies und Euter je Tier vor Schur oder Melken.
            case "pas_sort":hay=S.Pasture?.Purchased??0;break;  // ↳ Gekauftes Heu vor dem Aussortieren.
        }  // ↳ Ende von Fallunterscheidung für j.Tool
        if(InputKey(input)==null)input="";  // ↳ Setzt input auf "", falls InputKey(input)==null
        int supply=input==""?0:Supply(input),packs=pack==""?0:Supply(pack);  // ↳ Legt supply, packs vom Typ int an
        costJob=j;  // ↳ Setzt costJob auf j
        Result result;  // ↳ Legt result vom Typ Result an
        try{result=Complete(actor,j);}  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
        finally{costJob=null;}  // ↳ Führt die Abschlussarbeiten auch im Fehlerfall aus
        Reshade(growth,bed);  // ↳ Nach Ernte, Aussaat oder Räumen rechnet das Ortsklima mit der neuen Wuchshöhe (BP-046.01).
        var fresh=S.Lots.Where(l=>l.Id>=next&&l.Parent==0).ToArray();  // ↳ Initialisiert fresh mit ein Array aus S.Lots.Where(l=>l.Id>=next&&l.Parent==0)
        switch(j.Tool){  // ↳ Wählt den Fall für j.Tool
            case "sow":UseInput(input,supply,()=>CostCentre(j.Id,j.K),SeedPart);break;  // ↳ Behandelt den Wert "sow"
            case "feed":UseInput(input,supply,()=>CostCentre(j.Id,F.Find(j.Id)?.Crop??""),FeedPart);break;  // ↳ Behandelt den Wert "feed"
            case "hen_feed":UseInput(input,supply,()=>CostCentre(j.Id,"egg"),FodderPart);break;  // ↳ Behandelt den Wert "hen_feed"
            case "save_seed":  // ↳ Behandelt den Wert "save_seed"
                if(input!=""&&Supply(input)>supply&&book.Centres.Remove(j.Id,out var seedbed)&&seedbed.Value>0)  // ↳ Ruft Tally auf, falls input!=""&&Supply(input)>supply&&book…
                    Tally(book.Inputs,input,seedbed.Value);  // ↳ Ruft Tally auf
                break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
            case "harvest" or "pick":  // ↳ Ergänzt die Deklaration von Fallunterscheidung für j.Tool
                if(fresh.Length>0&&book.Centres.TryGetValue(j.Id,out var grown)){  // ↳ Führt den Zweig aus, wenn fresh.Length>0&&book.Centres.TryGetValue…
                    int n=fresh[0].N,of=n;  // ↳ Einmalige vollständige Ernten übernehmen den Rest der Kosten.
                    if(j.Tool=="harvest"&&bed is {Crop:not ""}){  // ↳ Ein Teil der Ernte steht noch oder die Pflanze treibt wieder aus.
                        int left=n+bed.RemainingCrop;  // ↳ Zählt die vor diesem Gang noch unbewerteten Stücke der laufenden Runde.
                        of=left+(harvests-1)*(pickedBefore+left);  // ↳ Jede weitere Runde behält wie bisher einen vollen Rundenanteil.
                    }  // ↳ Ende der Aufteilung zwischen Ladungen und Kulturrunden
                    MoveCost(grown,n,of,()=>LotCost(fresh[0]));  // ↳ Überträgt nur den Anteil dieser Ladung. Der letzte Gang übernimmt den Centrest.
                    if(grown.Parts.Count==0)book.Centres.Remove(j.Id);  // ↳ Entfernt j.Id aus book.Centres, falls grown.Parts.Count==0
                }  // ↳ Ende von Bedingung fresh.Length>0&&book.Centres…
                break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
            case "hen_collect":  // ↳ Behandelt den Wert "hen_collect"
                if(fresh.Length>0&&book.Centres.TryGetValue(j.Id,out var coop)){  // ↳ Führt den Zweig aus, wenn fresh.Length>0&&book.Centres.TryGetValue…
                    var drawn=new CostPool();  // ↳ Initialisiert drawn mit ein neues Objekt vom Typ CostPool
                    MoveCost(coop,fresh.Length,Math.Max(eggs,fresh.Length),()=>drawn);  // ↳ Ruft MoveCost auf
                    SpreadCost(drawn,fresh);  // ↳ Ruft SpreadCost auf
                    if(coop.Parts.Count==0)book.Centres.Remove(j.Id);  // ↳ Entfernt j.Id aus book.Centres, falls coop.Parts.Count==0
                }  // ↳ Ende von Bedingung fresh.Length>0&&book.Centres…
                break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
            case "fish_catch":  // ↳ Behandelt den Wert "fish_catch"
                if(fresh.Length>0){  // ↳ Führt den Zweig aus, wenn fresh.Length>0
                    if(book.Centres.TryGetValue(j.Id,out var pond)){  // ↳ Führt den Zweig aus, wenn book.Centres.TryGetValue(j.Id,out var…
                        MoveCost(pond,j.Units,j.Units+(PoolAt(j.Id)?.Total??0),()=>LotCost(fresh[0]));  // ↳ Ruft MoveCost auf
                        if(pond.Parts.Count==0)book.Centres.Remove(j.Id);  // ↳ Entfernt j.Id aus book.Centres, falls pond.Parts.Count==0
                    }  // ↳ Ende von Bedingung book.Centres.TryGetValue(j.Id…
                    if(heldCost.Count>0)SettleHeld(LotCost(fresh[0]));  // ↳ Ruft SettleHeld mit LotCost(fresh[0]) auf, falls heldCost.Count>0
                }  // ↳ Ende von Bedingung fresh.Length>0
                break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
            case Outskirts.Tool:  // ↳ Streifzug (BP-093.01): Bis zum 23.12. blieb die Tageskarte des Talbachs Aufwand des Tages, die Fische gingen ohne Kosten ins Lager.
                if(heldCost.Count>0&&fresh.Length>0){var fee=new CostPool();SettleHeld(fee);SpreadCost(fee,fresh);}  // ↳ Die Karte verteilt sich nach Stück auf Forelle und Barsch des Gangs. Wald und Hang kosten nichts.
                if(Townships.FromKey(j.K)!=null)FlushSales();  // ↳ Ein Handelsgang ins Nachbardorf schreibt seine Verkaufsbelege gleich nach der Rückkehr, wie ein Verkauf an der Haustür (BP-012.03). Er kauft keine Tageskarte.
                break;  // ↳ Ohne Fang gibt ReleaseHeld die Karte als Aufwand des Tages frei.
            case "fish_give":  // ↳ Behandelt den Wert "fish_give"
                if(result.Ok)ScrapCentre(j.Id);  // ↳ Ruft ScrapCentre mit j.Id auf, falls result.Ok
                break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
            case "uproot":  // ↳ Kultur entfernen: Saat, Kompost und Lohn der gerodeten Kultur sind sofort ihr Verlust.
                if(result.Ok)ScrapCentre(j.Id);  // ↳ Wie in der Nacht, nur sofort; eine neue Aussaat am selben Tag beginnt mit leerer Kostenstelle.
                break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
            case "cook":  // ↳ Behandelt den Wert "cook"
                if(F.Kitchen.Count>batches){  // ↳ Führt den Zweig aus, wenn F.Kitchen.Count>batches
                    var batch=F.Kitchen[^1];  // ↳ Initialisiert batch mit F.Kitchen[^1]
                    var pot=CostCentre(batch.Id,batch.K);  // ↳ Initialisiert pot mit CostCentre(batch.Id,batch.K)
                    foreach(var (origin,n,of) in Withdrawn(stock))  // ↳ Setzt CostedStep fort
                        if(book.Lots.TryGetValue(origin,out var raw)){  // ↳ Führt den Zweig aus, wenn book.Lots.TryGetValue(origin,out var raw…
                            MoveCost(raw,n,of,()=>pot,InputPart);  // ↳ Ruft MoveCost auf
                            if(raw.Parts.Count==0)book.Lots.Remove(origin);  // ↳ Entfernt origin aus book.Lots, falls raw.Parts.Count==0
                        }  // ↳ Ende von Bedingung book.Lots.TryGetValue(origin,out…
                    if(pack!="")UseInput(pack,packs,()=>pot,PackPart);  // ↳ Ruft UseInput auf, falls pack!=""
                    SettleHeld(pot);  // ↳ Ruft SettleHeld mit pot auf
                    if(pot.Parts.Count==0)book.Centres.Remove(batch.Id);  // ↳ Entfernt batch.Id aus book.Centres, falls pot.Parts.Count==0
                }  // ↳ Ende von Bedingung F.Kitchen.Count>batches
                break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
            case Smokery.Tool or "pas_spin" or "pas_cheese" or "pas_yogurt":  // ↳ Räuchern (BP-047.13) sowie Garn, Käse und Joghurt (BP-054.01): Die verbrauchte Ware und das Material des Gangs gehen auf die neue Charge wie am Herd.
                if(fresh.Length>0){  // ↳ Nur ein gelungener Gang legt eine neue Charge an.
                    foreach(var (origin,n,of) in Withdrawn(stock))  // ↳ Jede Herkunft der verbrauchten Fische, Wolle oder Milch.
                        if(book.Lots.TryGetValue(origin,out var used)){  // ↳ Ware mit eigenen Kosten, etwa Futter, Heu oder Tageskarte.
                            MoveCost(used,n,of,()=>LotCost(fresh[0]),InputPart);  // ↳ Anteil der verbrauchten Stücke als Zutat der neuen Charge.
                            if(used.Parts.Count==0)book.Lots.Remove(origin);  // ↳ Eine ganz verbrauchte Charge hinterlässt keine leere Kostenstelle.
                        }  // ↳ Ende der Herkunft.
                    SettleHeld(LotCost(fresh[0]));  // ↳ Späne, Lab und Salz oder Kultur und Gläser dieses Gangs, beim Spinnen nichts.
                }  // ↳ Ende der neuen Charge.
                break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
            case "bee_harvest":  // ↳ Honigernte (BP-052.01): Das Futter des Volks seit der letzten Ernte und die Gläser gehen in den Honig.
                if(fresh.FirstOrDefault(l=>l.K=="honig") is {} honey){  // ↳ Wachsplatten bleiben ein Nebenerzeugnis ohne Kosten.
                    if(book.Centres.Remove(j.Id,out var hive))foreach(var (part,amount) in hive.Parts)Tally(LotCost(honey).Parts,part,amount);  // ↳ Die ganze Kostenstelle des Stands, wie beim Abfüllen eines Glases.
                    SettleHeld(LotCost(honey));  // ↳ Die Gläser dieser Ernte als Gebinde.
                }  // ↳ Ohne volles Glas bleibt das Futter auf dem Stand.
                break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
            case "bee_candle":  // ↳ Kerzen tragen die Dochte ihres Gangs, das Wachs aus der Honigernte kostet nichts.
                if(fresh.Length>0)SettleHeld(LotCost(fresh[0]));  // ↳ Wie Lab und Salz am Frischkäse.
                break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
            case "bee_give":  // ↳ Ein abgegebenes Volk nimmt sein Futter mit.
                if(result.Ok)ScrapCentre(j.Id);  // ↳ Sofort Verlust des Honigs wie beim abgegebenen Fisch, ein neues Volk am selben Tag beginnt ohne fremde Kosten.
                break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
            case "pas_shear" or "pas_milk":  // ↳ Schur und Melken (BP-052.02): Jedes Tier, das Wolle oder Milch gab, gibt seine Kostenstelle an die neue Charge seiner Ware.
                if(fresh.Length>0&&yields!=null&&HerdAt(j.Id) is {} herd)  // ↳ Nur mit neuer Charge aus Wolle oder Milch.
                    foreach(var a in herd.Animals)  // ↳ Tiere in Einzugsfolge.
                        if(yields.GetValueOrDefault(a.Id)>a.Wool+a.Udder&&Array.Find(fresh,l=>l.K==a.Profile.Product) is {} lot&&book.Centres.Remove(a.Id,out var fed))  // ↳ Nur geschorene oder gemolkene Tiere, und nur in die Charge ihrer Ware: Ein Melkgang mit Ziegen und Kühen ergibt Ziegenmilch und Kuhmilch, jede trägt das Heu ihrer Tiere (BP-051.03).
                            foreach(var (part,amount) in fed.Parts)Tally(LotCost(lot).Parts,part,amount);  // ↳ Das Heu seit der letzten Schur oder dem letzten Melken.
                break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
            case "pas_sort":  // ↳ Verdorbenes Heu verlässt den Vorrat mit seinem Buchwert.
                if(result.Ok&&hay>0){var spoilt=new CostPool();UseInput(Pasture.HayKey,hay,()=>spoilt,FodderPart);CostToday().Written+=spoilt.Value;}  // ↳ Anteil nach Gramm unter Verderb wie abgelaufene Saat, das übrige Heu behält seinen Wert.
                break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
            case "jar":  // ↳ Behandelt den Wert "jar"
                if(fresh.Length>0&&book.Centres.Remove(j.Units,out var done))  // ↳ Führt den Zweig aus, wenn fresh.Length>0&&book.Centres.Remove(j…
                    foreach(var (part,amount) in done.Parts)Tally(LotCost(fresh[0]).Parts,part,amount);  // ↳ Setzt CostedStep fort
                break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
            case "snack":  // ↳ Behandelt den Wert "snack"
                foreach(var (origin,n,of) in Withdrawn(stock)){  // ↳ Setzt CostedStep fort
                    var eaten=new CostPool();  // ↳ Initialisiert eaten mit ein neues Objekt vom Typ CostPool
                    if(book.Lots.TryGetValue(origin,out var own)){  // ↳ Führt den Zweig aus, wenn book.Lots.TryGetValue(origin,out var own…
                        MoveCost(own,n,of,()=>eaten);  // ↳ Ruft MoveCost auf
                        if(own.Parts.Count==0)book.Lots.Remove(origin);  // ↳ Entfernt origin aus book.Lots, falls own.Parts.Count==0
                    }  // ↳ Ende von Bedingung book.Lots.TryGetValue(origin,out…
                    foreach(var line in BookLines(j.K)){line.Own+=n;line.OwnCost+=eaten.Value;}  // ↳ Verarbeitet jedes line aus BookLines(j.K)
                }  // ↳ Ende von Fallunterscheidung für j.Tool
                break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
            case "sell" or "handout":FlushSales();break;  // ↳ Ergänzt die Deklaration von Fallunterscheidung für j.Tool
        }  // ↳ Ende von Fallunterscheidung für j.Tool
        ReleaseHeld();  // ↳ Ruft ReleaseHeld auf
        if(result.Ok){  // ↳ Erst der abgeschlossene Handgriff zählt, auch bei Aushilfe und Dorfrunde.
            var receipts=WorkReceipts;  // ↳ Mehrere Abschlüsse im selben Zeitschritt bleiben unterscheidbar.
            if(j.Tool=="harvest"&&fresh.Length>0)receipts.Fresh++;  // ↳ Die frische Charge ist tatsächlich angelegt.
            else if(j.Tool=="save_seed")receipts.Seed++;  // ↳ Die Saat ist in der Saatgutbank gebucht.
            else if(j.Tool is "sell" or "handout")receipts.Sale++;  // ↳ Die Übergabe ist bezahlt, Abholung und Rückweg bleiben stumm.
            WorkReceipts=receipts;  // ↳ Die Zähler gehören weder zur Kasse noch zum Spielstand.
        }  // ↳ Ende der Ausführungsbestätigung.
        return result;  // ↳ Liefert result
    }  // ↳ Ende von CostedStep
    List<(int Origin,int Units,int Of)> Withdrawn(Dictionary<int,int>? before){  // ↳ Definiert Withdrawn mit Rückgabetyp List<(int Origin,int Units,int Of)>
        List<(int,int,int)> gone=[];  // ↳ Initialisiert gone mit []
        if(before==null)return gone;  // ↳ Liefert gone, falls before==null
        foreach(var (origin,units) in before){  // ↳ Setzt Withdrawn fort
            int left=S.Lots.Where(l=>l.Origin==origin).Sum(l=>l.N);  // ↳ Initialisiert left mit die Summe für S.Lots.Where(l=>l.Origin==origin)
            if(left<units)gone.Add((origin,units-left,units));  // ↳ Ergänzt (origin,units-left,units) in gone, falls left<units
        }  // ↳ Ende von Withdrawn
        return gone;  // ↳ Liefert gone
    }  // ↳ Ende von Withdrawn

    // Called by every receipt, always before the goods leave the store.
    void GoodsOut(string purpose,int buyer,int staff,(Lot lot,int n)[] items){  // ↳ Definiert die Aktion GoodsOut
        if(purpose=="Umlagerung")return;  // ↳ Beendet den Aufruf, falls purpose=="Umlagerung"
        var book=Books;  // ↳ Initialisiert book mit Books
        bool lost=purpose=="Verlust";  // ↳ Initialisiert lost mit purpose=="Verlust"
        Dictionary<int,int> taken=[];  // ↳ Initialisiert taken mit []
        foreach(var (lot,n) in items){  // ↳ Setzt GoodsOut fort
            int origin=lot.Origin;  // ↳ Initialisiert origin mit lot.Origin
            decimal cost=0;  // ↳ Initialisiert cost mit 0
            var lines=BookLines(lot.K);  // ↳ Initialisiert lines mit BookLines(lot.K)
            if(book.Lots.TryGetValue(origin,out var pool)){  // ↳ Führt den Zweig aus, wenn book.Lots.TryGetValue(origin,out var…
                int of=S.Lots.Where(l=>l.Origin==origin).Sum(l=>l.N)-taken.GetValueOrDefault(origin);  // ↳ Initialisiert of mit S.Lots.Where(l=>l.Origin==origin).Sum(l=>l…
                var drawn=new CostPool();  // ↳ Initialisiert drawn mit ein neues Objekt vom Typ CostPool
                cost=MoveCost(pool,n,of,()=>drawn);  // ↳ Setzt cost auf MoveCost(pool,n,of,()=>drawn)
                if(pool.Parts.Count==0)book.Lots.Remove(origin);  // ↳ Entfernt origin aus book.Lots, falls pool.Parts.Count==0
                if(!lost)foreach(var line in lines)foreach(var (part,amount) in drawn.Parts)Tally(line.Parts,part,amount);  // ↳ Führt den Zweig aus, wenn !lost
            }  // ↳ Ende von Bedingung book.Lots.TryGetValue(origin,out…
            taken[origin]=taken.GetValueOrDefault(origin)+n;  // ↳ Setzt taken[origin] auf taken.GetValueOrDefault(origin)+n
            foreach(var line in lines){  // ↳ Verarbeitet jedes line aus lines
                if(lost){line.Lost+=n;line.Loss+=cost;}  // ↳ Führt den Zweig aus, wenn lost
                else if(staff==1&&Shift)line.Helper+=n;  // ↳ Nur der heutige Dienst erhält die Stückzahl für die noch offene Tagesabrechnung.
            }  // ↳ Ende von Schleife über lines
            if(lost)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls lost
            if(staff==1&&!Shift)LateShiftUnits(lot.K,n);  // ↳ Eine nach Mitternacht beendete Fahrt gehört noch zum bezahlten Einsatz.
            var sale=openSales.GetValueOrDefault(lot.K);  // ↳ Initialisiert sale mit openSales.GetValueOrDefault(lot.K)
            openSales[lot.K]=sale with{Cost=sale.Cost+cost,Via=purpose,Buyer=buyer};  // ↳ Setzt openSales[lot.K] auf eine Kopie von sale mit angepassten Werten
        }  // ↳ Ende von GoodsOut
        if(costJob==null)FlushSales();  // ↳ Ruft FlushSales auf, falls costJob==null
    }  // ↳ Ende von GoodsOut
    void FlushSales(){  // ↳ Definiert die Aktion FlushSales
        if(openSales.Count==0)return;  // ↳ Beendet den Aufruf, falls openSales.Count==0
        var notes=Books.Notes;  // ↳ Initialisiert notes mit Books.Notes
        foreach(var (k,sale) in openSales)notes.Insert(0,new(F.Day,k,sale.Units,sale.Value,sale.Cost,sale.Via??"",sale.Buyer));  // ↳ Setzt FlushSales fort
        if(notes.Count>NoteLimit)notes.RemoveRange(NoteLimit,notes.Count-NoteLimit);  // ↳ Ruft notes.RemoveRange auf, falls notes.Count>NoteLimit
        openSales.Clear();  // ↳ Leert openSales
    }  // ↳ Ende von FlushSales

    bool Standing(Asset a)=>a.Kind=="technik"?Cold(a.Site)!=null:By(a.Site)!=null;  // ↳ Standing liefert je nach a.Kind=="technik" entweder Cold(a.Site)!… oder By(a.Site)!=null
    // A bed that was fed before sowing keeps its compost until the next harvest.
    bool CentreAlive(int id)=>F.Find(id) is {} bed&&(bed.Crop!=""||bed.Feed)||S.Flocks.Any(f=>f.Id==id)||F.Kitchen.Any(b=>b.Id==id)||  // ↳ CentreAlive liefert F.Find(id) is {} bed&&(bed.Crop!=""||bed…
        S.Trees.Any(t=>t.Id==id)||By(id)?.Kind=="pond"&&PoolAt(id) is {Total:>0}||  // ↳ Bäume und besetzte Teiche.
        S.Apiary is {} bees&&bees.Hives.Any(h=>h.Id==id&&!h.Empty)||S.Pasture is {} p&&p.Herds.Any(h=>h.Animals.Any(a=>a.Id==id));  // ↳ Ein lebendes Volk am Stand oder ein Weidetier hält seine Kostenstelle, sonst wird sie in der Nacht Verlust.
    Daybook? LogOf(int day)=>day==F.Day?F.Log:F.Reports.Find(r=>r.Day==day)?.Log;  // ↳ LogOf liefert je nach day==F.Day entweder F.Log oder F.Reports.Find(r…
    internal decimal DayResult(int day){  // ↳ Definiert DayResult mit Rückgabetyp decimal
        var log=LogOf(day);  // ↳ Initialisiert log mit LogOf(day)
        var row=CostRow(day,false);  // ↳ Initialisiert row mit CostRow(day,false)
        return (log?.Gain??0)-(log?.Cost??0)+(row?.Kept??0)-(row?.Out??0)-(row?.Depreciation??0)-(row?.Disposal??0);  // ↳ Liefert (log?.Gain??0)-(log?.Cost??0)+(row?…
    }  // ↳ Ende von DayResult
    // Runs once for each closed day, after the spoilage of the night.
    void CloseBooks(Report report){  // ↳ Definiert die Aktion CloseBooks
        var book=Books;  // ↳ Initialisiert book mit Books
        FlushSales();  // ↳ Ruft FlushSales auf
        int day=report.Day;  // ↳ Initialisiert day mit report.Day
        if(day>book.Closed){  // ↳ Führt den Zweig aus, wenn day>book.Closed
            // A day without wage, wear or disposal needs no row of its own.
            var row=CostRow(day,false);  // ↳ Initialisiert row mit CostRow(day,false)
            CostDay Row()=>row??=CostRow(day,true)!;  // ↳ Definiert die lokale Funktion Row
            if(row!=null)ShareWage(row,report.Log);  // ↳ Ruft ShareWage auf, falls row!=null
            for(int i=book.Assets.Count-1;i>=0;i--){  // ↳ Wiederholt den Schritt, solange i>=0
                var a=book.Assets[i];  // ↳ Initialisiert a mit book.Assets[i]
                if(a.Site!=0&&!Standing(a)){  // ↳ Führt den Zweig aus, wenn a.Site!=0&&!Standing(a)
                    Row().Disposal+=a.Worth(book.Closed);  // ↳ Ergänzt Row().Disposal um a.Worth(book.Closed)
                    book.Assets.RemoveAt(i);  // ↳ Ruft book.Assets.RemoveAt mit i auf
                    continue;  // ↳ Wechselt zum nächsten Durchlauf
                }  // ↳ Ende von Bedingung a.Site!=0&&!Standing(a)
                decimal wear=a.Worn(day)-a.Worn(book.Closed);  // ↳ Initialisiert wear mit a.Worn(day)-a.Worn(book.Closed)
                if(wear>0)Row().Depreciation+=wear;  // ↳ Ergänzt Row().Depreciation um wear, falls wear>0
                if(a.Site==0&&Pooled(a.Kind)&&a.Life>0&&day-a.Day>=a.Life)book.Assets.RemoveAt(i);  // ↳ Ruft book.Assets.RemoveAt mit i auf, falls a.Site==0&&Pooled(a.Kind)&&a…
            }  // ↳ Ende von Zählschleife
            for(int d=book.Closed+1;d<=day;d++)book.Earned+=DayResult(d);  // ↳ Wiederholt den Schritt, solange d<=day
            book.Closed=day;  // ↳ Setzt book.Closed auf day
        }  // ↳ Ende von Bedingung day>book.Closed
        foreach(int id in book.Centres.Keys.ToArray())  // ↳ Verarbeitet jedes id aus book.Centres.Keys.ToArray()
            if(!CentreAlive(id))ScrapCentre(id);  // ↳ Ruft ScrapCentre mit id auf, falls !CentreAlive(id)
        var origins=S.Lots.Select(l=>l.Origin).ToHashSet();  // ↳ Initialisiert origins mit S.Lots.Select(l=>l.Origin).ToHashSet()
        foreach(int id in book.Lots.Keys.ToArray())  // ↳ Verarbeitet jedes id aus book.Lots.Keys.ToArray()
            if(!origins.Contains(id)&&book.Lots.Remove(id,out var pool))WriteOff(pool);  // ↳ Ruft WriteOff mit pool auf, falls !origins.Contains(id)&&book.Lots.Remove…
        foreach(string key in book.Inputs.Keys.ToArray())  // ↳ Verarbeitet jedes key aus book.Inputs.Keys.ToArray()
            if(Supply(key)==0){  // ↳ Führt den Zweig aus, wenn Supply(key)==0
                CostToday().Written+=book.Inputs[key];  // ↳ Ergänzt CostToday().Written um book.Inputs[key]
                book.Inputs.Remove(key);  // ↳ Entfernt key aus book.Inputs
            }  // ↳ Ende von Bedingung Supply(key)==0
        book.Days.RemoveAll(x=>x.Day<F.Day-BookDays);  // ↳ Ruft book.Days.RemoveAll auf
    }  // ↳ Ende von CloseBooks
    // Mira's shift is spread over the pieces she sold that day. Without a sale it stays unassigned.
    // The open day is shared the same way the night will share it.
    void LateShiftUnits(string key,int units){  // ↳ Nur den Produktanteil der vorigen Schicht ändern, Erlös und Warenabgang bleiben beim tatsächlichen Verkauf.
        int day=S.Shifts;  // ↳ Während eines laufenden Verkaufs ist keine neue Schicht buchbar.
        if(day!=F.Day-1||day<Books.Since||LogOf(day) is not {} log||log.Expense.GetValueOrDefault("Aushilfe")<=0)return;  // ↳ Keinen Verkaufslohn vor einer alten Eröffnungsbilanz erfinden.
        var row=CostRow(day,true)!;  // ↳ Eine Schicht ohne vorherigen Verkauf braucht eventuell ihre erste Produktzeile.
        foreach(var (k,line) in row.Products){  // ↳ Nur die bisher verteilten Anteile dieser einen Schicht zurücknehmen.
            if(line.Helper==0||line.Wage==0)continue;  // ↳ Herstelllohn und andere Tage bleiben unberührt.
            var total=LineOf(Books.Totals,k);total.Wage=Math.Max(0,total.Wage-line.Wage);line.Wage=0;  // ↳ Keine zweite Belastung beim folgenden Verteilen im Gesamtbuch.
        }  // ↳ Der Schichtlohn selbst bleibt unverändert im Tagesbericht.
        LineOf(row.Products,key).Helper+=units;LineOf(Books.Totals,key).Helper+=units;  // ↳ Ein neu verkauftes Stück zählt einmal zum ursprünglichen Dienst.
        ShareWage(row,log);  // ↳ Die vorhandene centgenaue Aufteilung erneut mit allen Stücken der Schicht durchführen.
    }  // ↳ Ende der Zuordnung nach Mitternacht.
    static Dictionary<string,decimal> WageShares(CostDay? row,Daybook log){  // ↳ Definiert WageShares mit Rückgabetyp Dictionary<string,decimal>
        Dictionary<string,decimal> shares=[];  // ↳ Initialisiert shares mit []
        if(row==null)return shares;  // ↳ Liefert shares, falls row==null
        // Assigned work of employees never exceeds their own wages, so Mira's shift stays whole.
        decimal pay=log.Expense.GetValueOrDefault("Aushilfe");  // ↳ Initialisiert pay mit log.Expense.GetValueOrDefault("Aushilfe")
        int total=row.Products.Values.Sum(p=>p.Helper);  // ↳ Initialisiert total mit die Summe für row.Products.Values
        if(pay<=0||total==0)return shares;  // ↳ Liefert shares, falls pay<=0||total==0
        int seen=0;decimal given=0;  // ↳ Initialisiert seen mit 0
        foreach(var (k,line) in row.Products.Where(p=>p.Value.Helper>0).OrderBy(p=>p.Key,StringComparer.Ordinal)){  // ↳ Setzt WageShares fort
            seen+=line.Helper;  // ↳ Ergänzt seen um line.Helper
            decimal share=Euro.Round(pay*seen/total)-given;  // ↳ Initialisiert share mit Euro.Round(pay*seen/total)-given
            given+=share;  // ↳ Ergänzt given um share
            if(share>0)shares[k]=share;  // ↳ Setzt shares[k] auf share, falls share>0
        }  // ↳ Ende von WageShares
        return shares;  // ↳ Liefert shares
    }  // ↳ Ende von WageShares
    void ShareWage(CostDay row,Daybook log){  // ↳ Definiert die Aktion ShareWage
        foreach(var (k,share) in WageShares(row,log)){  // ↳ Setzt ShareWage fort
            LineOf(row.Products,k).Wage+=share;  // ↳ Ergänzt LineOf(row.Products,k).Wage um share
            LineOf(Books.Totals,k).Wage+=share;  // ↳ Ergänzt LineOf(Books.Totals,k).Wage um share
        }  // ↳ Ende von ShareWage
    }  // ↳ Ende von ShareWage
}  // ↳ Ende von Valley
