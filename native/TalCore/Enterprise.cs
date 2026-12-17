using System.Text.Json;
using System.Text.Json.Serialization;
using Bloom;
namespace Tal;

// The books are saved with their keys in ordinal order. A farm that was loaded in between
// then writes the same bytes as one that kept running, whatever was removed and added on the way.
public sealed class SortedMap<V>:JsonConverter<Dictionary<string,V>>
{
    public override Dictionary<string,V> Read(ref Utf8JsonReader reader,Type type,JsonSerializerOptions options){
        if(reader.TokenType!=JsonTokenType.StartObject)throw new JsonException();
        Dictionary<string,V> map=[];
        while(reader.Read()&&reader.TokenType==JsonTokenType.PropertyName){
            string key=reader.GetString()!;
            reader.Read();
            map[key]=JsonSerializer.Deserialize<V>(ref reader,options)!;
        }
        return map;
    }
    public override void Write(Utf8JsonWriter writer,Dictionary<string,V> value,JsonSerializerOptions options){
        writer.WriteStartObject();
        foreach(var (key,item) in value.OrderBy(p=>p.Key,StringComparer.Ordinal)){
            writer.WritePropertyName(key);
            JsonSerializer.Serialize(writer,item,options);
        }
        writer.WriteEndObject();
    }
}
public sealed class SortedIds<V>:JsonConverter<Dictionary<int,V>>
{
    public override Dictionary<int,V> Read(ref Utf8JsonReader reader,Type type,JsonSerializerOptions options){
        if(reader.TokenType!=JsonTokenType.StartObject)throw new JsonException();
        Dictionary<int,V> map=[];
        while(reader.Read()&&reader.TokenType==JsonTokenType.PropertyName){
            string key=reader.GetString()!;
            if(!int.TryParse(key,System.Globalization.NumberStyles.None,System.Globalization.CultureInfo.InvariantCulture,out int id)||
               id.ToString(System.Globalization.CultureInfo.InvariantCulture)!=key)throw new JsonException();
            reader.Read();
            map[id]=JsonSerializer.Deserialize<V>(ref reader,options)!;
        }
        return map;
    }
    public override void Write(Utf8JsonWriter writer,Dictionary<int,V> value,JsonSerializerOptions options){
        writer.WriteStartObject();
        foreach(var (id,item) in value.OrderBy(p=>p.Key)){
            writer.WritePropertyName(id.ToString(System.Globalization.CultureInfo.InvariantCulture));
            JsonSerializer.Serialize(writer,item,options);
        }
        writer.WriteEndObject();
    }
}

// Sets are saved in a fixed order as well: ordinal for names, ascending for ids.
// A HashSet keeps the order of its history, which made two equal farms write different bytes.
public sealed class SortedNames:JsonConverter<HashSet<string>>
{
    public override HashSet<string> Read(ref Utf8JsonReader reader,Type type,JsonSerializerOptions options)=>
        new(JsonSerializer.Deserialize<string[]>(ref reader,options)??throw new JsonException());
    public override void Write(Utf8JsonWriter writer,HashSet<string> value,JsonSerializerOptions options)=>
        JsonSerializer.Serialize(writer,value.Order(StringComparer.Ordinal).ToArray(),options);
}
public sealed class SortedNumbers:JsonConverter<HashSet<int>>
{
    public override HashSet<int> Read(ref Utf8JsonReader reader,Type type,JsonSerializerOptions options)=>
        new(JsonSerializer.Deserialize<int[]>(ref reader,options)??throw new JsonException());
    public override void Write(Utf8JsonWriter writer,HashSet<int> value,JsonSerializerOptions options)=>
        JsonSerializer.Serialize(writer,value.Order().ToArray(),options);
}

// Betriebsrechnung. The books observe the one booking place and the physical flow of goods.
// Nothing here moves money, creates or removes goods, or changes a price.
public sealed class CostPool
{
    public string K="";
    [JsonConverter(typeof(SortedMap<decimal>))]public Dictionary<string,decimal> Parts=[];
    public decimal Value=>Parts.Values.Sum();
}
public sealed class ProductLine
{
    public int Sold,Lost,Own,Helper;
    public decimal Revenue,Wage,Loss,OwnCost;
    [JsonConverter(typeof(SortedMap<decimal>))]public Dictionary<string,decimal> Parts=[];
    public decimal Cost=>Parts.Values.Sum();
    public decimal Margin=>Revenue-Cost-Wage;
    public decimal Out=>Cost+Loss+OwnCost;
}
public sealed class CostDay
{
    public int Day;
    public decimal Labour,Written,Depreciation,Disposal;
    [JsonConverter(typeof(SortedMap<decimal>))]public Dictionary<string,decimal> Stocked=[],Invested=[];
    [JsonConverter(typeof(SortedMap<ProductLine>))]public Dictionary<string,ProductLine> Products=[];
    public decimal Kept=>Labour+Stocked.Values.Sum()+Invested.Values.Sum();
    public decimal Out=>Written+Products.Values.Sum(p=>p.Out);
}
// Straight-line wear from the day after Day. Life zero never wears (land).
public sealed record Asset(int Day,string Kind,string Name,decimal Cost,int Life,int Site=0)
{
    public decimal Worn(int closed)=>Life<=0?0:Euro.Round(Cost*Math.Clamp(closed-Day,0,Life)/Life);
    public decimal Worth(int closed)=>Cost-Worn(closed);
}
public sealed record SaleNote(int Day,string K,int Units,decimal Value,decimal Cost,string Via,int Buyer);
public sealed class CostBook
{
    public int Since,Closed;
    public decimal Opening,Earned;
    [JsonConverter(typeof(SortedMap<decimal>))]public Dictionary<string,decimal> Inputs=[];
    [JsonConverter(typeof(SortedIds<CostPool>))]public Dictionary<int,CostPool> Centres=[],Lots=[];
    public List<Asset> Assets=[];
    public List<CostDay> Days=[];
    [JsonConverter(typeof(SortedMap<ProductLine>))]public Dictionary<string,ProductLine> Totals=[];
    public List<SaleNote> Notes=[];
    // Prognose: what each of the last nights expected of the till. Absent until the first night.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)]public List<ForecastNote>? Outlooks;
}

public sealed partial class Valley
{
    public const string SeedPart="Saatgut",FeedPart="Dünger",FodderPart="Futter",StockPart="Besatz",InputPart="Zutaten",
        ProcessPart="Verarbeitung",PackPart="Gebinde",CoolingPart="Kühlung",LabourPart="Arbeitslohn",FeePart="Gebühr";
    const int BookDays=112,NoteLimit=40;
    internal CostBook Books=>S.Books??=AdoptBooks(S);

    // Transient context of the entry or task in progress. Never saved, never read across calls.
    TaskOrder? costJob;
    int paySite;
    readonly List<(string Account,string Part,decimal Amount)> heldCost=[];
    readonly record struct OpenSale(int Units,decimal Value,decimal Cost,string? Via,int Buyer);
    readonly Dictionary<string,OpenSale> openSales=[];

    static void Tally(Dictionary<string,decimal> values,string key,decimal amount)=>
        values[key]=values.GetValueOrDefault(key)+amount;
    static void Untally(Dictionary<string,decimal> values,string key,decimal amount){
        decimal left=values.GetValueOrDefault(key)-amount;
        if(left<=0)values.Remove(key);else values[key]=left;
    }
    static ProductLine LineOf(Dictionary<string,ProductLine> rows,string k){
        if(!rows.TryGetValue(k,out var line))rows[k]=line=new();
        return line;
    }
    static bool Pooled(string kind)=>kind is "wege" or "ausstattung" or "material" or "pflanze" or "tier";
    public static bool CollectiveAsset(string kind)=>Pooled(kind);
    public static int AssetYears(string kind)=>kind switch{
        "bau"=>10,"technik"=>8,"wege"=>6,"ausstattung"=>8,"geraet"=>5,"material"=>8,"baum"=>12,"pflanze"=>4,"tier"=>3,_=>0};
    public static string AssetClass(string kind)=>kind switch{
        "bau"=>"Gebäude und Anlagen","technik"=>"Kühltechnik","wege"=>"Wege, Zäune und Leuchten","ausstattung"=>"Hofausstattung",
        "geraet"=>"Geräte und Werkzeug","material"=>"Bauteile","baum"=>"Obstbäume","pflanze"=>"Zierpflanzen","tier"=>"Tiere",
        "land"=>"Grundstücke",_=>"Sonstiges"};
    // Small collective items of one week form a single entry that wears from the following week.
    static int PoolDay(int day)=>((Math.Max(1,day)-1)/7+1)*7;
    static void AddAsset(CostBook book,int day,int year,string kind,string name,decimal cost,int site){
        if(cost<=0)return;
        if(site==0&&Pooled(kind)){day=PoolDay(day);name=AssetClass(kind);}
        int life=AssetYears(kind)*year;
        int i=book.Assets.FindIndex(a=>a.Day==day&&a.Kind==kind&&a.Name==name&&a.Life==life&&a.Site==site);
        if(i<0)book.Assets.Add(new(day,kind,name,cost,life,site));
        else book.Assets[i]=book.Assets[i] with{Cost=book.Assets[i].Cost+cost};
    }
    static IEnumerable<(string Key,int Units,decimal Value)> OnOrder(State s){
        if(s.Retail?.Order is not {FromShop:true} order)yield break;
        foreach(var (line,_,count) in order.Slice(order.Delivered,order.Total())){
            var kind=RangeGoods[line.Key].Kind;
            decimal value=Euro.Round(line.Price*count/line.Units);
            if(kind==SupplyKind.Großpackungen)yield return (SeedOf(line.Key),count*6,value);
            else if(kind is SupplyKind.Saatgut or SupplyKind.Küche||s.Farm.Items.ContainsKey(line.Key))
                yield return (line.Key,count,value);
        }
    }

    // A new farm starts with its seed at list price. Nothing else has a cost yet.
    internal static CostBook OpenBooks(State s){
        var f=s.Farm;
        var book=new CostBook{Since=f.Day,Closed=f.Day-1};
        foreach(var (key,n) in f.Seeds)
            if(n>0&&Content.Crop(key))book.Inputs[key]=Content.Goods[key].Seed*n;
        foreach(var (key,n) in f.Items)
            if(n>0&&Content.Supplies.TryGetValue(key,out var supply)&&supply.Cost>0)book.Inputs[key]=supply.Cost*n;
        if(s.Packs is {} packs)
            foreach(string id in packs.Bought.Keys)
                if(packs.Left(id)>0&&Library.Packaging.TryGetValue(id,out var card))
                    book.Inputs[id]=Euro.Round(card.Container!.Price*packs.Left(id));
        foreach(var (key,_,value) in OnOrder(s))Tally(book.Inputs,key,value);
        book.Opening=f.Money+book.Inputs.Values.Sum()-(s.Finance?.Loan?.Principal??0);
        return book;
    }
    // An older farm receives an opening balance. Supplies count at list price, standing buildings at
    // their price less the wear of their age. Goods already in store keep no production cost.
    // The books begin with the morning of the open day: what its daybook already holds stays the
    // income and expense of that day, exactly as the ledger shows it.
    internal static CostBook AdoptBooks(State s){
        var book=OpenBooks(s);
        var f=s.Farm;
        int year=4*f.Options.Length;
        foreach(var site in s.Sites){
            if(site.Owner!=0||site.Kind is "bed" or "pot" or "yard" or "hut" or "well"||!Spec.All.ContainsKey(site.Kind))continue;
            decimal price=site.Price;
            if(price<=0)continue;
            int built=Math.Clamp(site.BuiltDay,1,f.Day);
            if(site.Kind is "path" or "fence" or "lamp")AddAsset(book,built,year,"wege","",price,0);
            else if(site.Kind=="apple")AddAsset(book,built,year,"baum",FruitName(site.Cultivar),price,site.Id);
            else AddAsset(book,built,year,"bau",site.Spec.Name,price,site.Id);
        }
        if(s.Flow is {} flow)
            foreach(var (id,room) in flow.Rooms.OrderBy(x=>x.Key)){
                AddAsset(book,f.Day,year,"technik","Kühlzelle",Cooler.Price*room.Racks,id);
                if(room.Solar)AddAsset(book,f.Day,year,"technik","Solardach",Cooler.Solar,id);
            }
        if(f.Up.GetValueOrDefault("bag")>0)AddAsset(book,f.Day,year,"geraet","Erntekorb",BasketCost,0);
        if(s.Barrow)AddAsset(book,f.Day,year,"geraet","Schubkarre",BarrowPrice,0);
        if(s.Fishery?.Rod==true)AddAsset(book,f.Day,year,"geraet","Angel",Fishery.RodPrice,0);
        if(s.Retail is {} shop)
            foreach(var (key,shelf) in shop.Shelves.OrderBy(x=>x.Key,StringComparer.Ordinal))
                if(shelf.Received>0&&RangeGoods.TryGetValue(key,out var article)&&article.Kind==SupplyKind.Werkzeuge)
                    AddAsset(book,f.Day,year,"geraet",article.Name,Library.Cards[key].Implement!.Price,0);
        if(s.Land.Any(p=>p.Owner==0&&p.Key!=default)){
            var first=Populate(s.Seed,s.Name,s.Male,s.VillageEdition).S.Land;
            foreach(var parcel in s.Land.Where(p=>p.Owner==0&&p.Key!=default))
                if(first.Find(p=>p.Key==parcel.Key) is {Owner:-1} offer)AddAsset(book,f.Day,year,"land","Grundstück",offer.Price,0);
        }
        book.Opening+=book.Assets.Sum(a=>a.Worth(book.Closed))-(f.Log.Gain-f.Log.Cost);
        return book;
    }

    CostDay CostToday(){
        var days=Books.Days;
        if(days.Count>0&&days[^1].Day==F.Day)return days[^1];
        var row=new CostDay{Day=F.Day};
        days.Add(row);
        return row;
    }
    CostDay? CostRow(int day,bool create){
        var days=Books.Days;
        int i=days.FindIndex(x=>x.Day>=day);
        if(i>=0&&days[i].Day==day)return days[i];
        if(!create)return null;
        var row=new CostDay{Day=day};
        days.Insert(i<0?days.Count:i,row);
        return row;
    }
    // Today's row and the lifetime row of a product always move together.
    ProductLine[] BookLines(string k)=>[LineOf(CostToday().Products,k),LineOf(Books.Totals,k)];
    CostPool CostCentre(int id,string k){
        var centres=Books.Centres;
        if(!centres.TryGetValue(id,out var pool))centres[id]=pool=new();
        if(k!="")pool.K=k;
        return pool;
    }
    CostPool LotCost(Lot lot){
        var pools=Books.Lots;
        if(!pools.TryGetValue(lot.Origin,out var pool))pools[lot.Origin]=pool=new(){K=lot.K};
        return pool;
    }
    string? InputKey(string item)=>item!=""&&(Content.Crop(item)||F.Items.ContainsKey(item)||Library.Packaging.ContainsKey(item))?item:null;
    // Units that share the value of a supply: what is on the farm plus what is paid and still on its way.
    int Supply(string key){
        int n=Content.Crop(key)?F.Seeds.GetValueOrDefault(key):F.Items.TryGetValue(key,out int held)?held:
            Library.Packaging.ContainsKey(key)?Packs.Left(key):0;
        foreach(var (article,units,_) in OnOrder(S))if(article==key)n+=units;
        return n;
    }
    // Moves the cost of n out of `of` units. The last unit takes the exact remainder.
    static decimal MoveCost(CostPool from,int n,int of,Func<CostPool> to,string? fold=null){
        decimal moved=0;
        foreach(string part in from.Parts.Keys.ToArray()){
            decimal value=from.Parts[part],take=n>=of?value:Euro.Round(value*n/of);
            if(take<=0)continue;
            if(take>=value)from.Parts.Remove(part);else from.Parts[part]=value-take;
            Tally(to().Parts,fold??part,take);
            moved+=take;
        }
        return moved;
    }
    void SpreadCost(CostPool drawn,Lot[] lots){
        int total=lots.Sum(l=>l.N);
        foreach(var (part,amount) in drawn.Parts){
            int seen=0;decimal given=0;
            foreach(var lot in lots){
                seen+=lot.N;
                decimal piece=Euro.Round(amount*seen/total)-given;
                given+=piece;
                if(piece>0)Tally(LotCost(lot).Parts,part,piece);
            }
        }
    }
    void UseInput(string key,int before,Func<CostPool> to,string part){
        var inputs=Books.Inputs;
        int used=before-Supply(key);
        if(used<=0||!inputs.TryGetValue(key,out decimal value))return;
        decimal take=used>=before?value:Euro.Round(value*used/before);
        if(take>=value)inputs.Remove(key);else inputs[key]=value-take;
        if(take>0)Tally(to().Parts,part,take);
    }
    void KeepInput(string account,string key,decimal cost){
        Tally(Books.Inputs,key,cost);
        Tally(CostToday().Stocked,account,cost);
    }
    void Capitalise(string account,string kind,string name,decimal cost,int site=0){
        AddAsset(Books,F.Day,4*F.Options.Length,kind,name,cost,site);
        Tally(CostToday().Invested,account,cost);
    }
    void ScrapCentre(int id){
        if(!Books.Centres.Remove(id,out var pool))return;
        WriteOff(pool);
    }
    void WriteOff(CostPool pool){
        decimal value=pool.Value;
        if(value<=0)return;
        if(Produce(pool.K))foreach(var line in BookLines(pool.K))line.Loss+=value;
        else CostToday().Written+=value;
    }
    Dictionary<int,int> UnitsByOrigin(string key,int grade)=>S.Lots.Where(l=>l.K==key&&l.Q==grade)
        .GroupBy(l=>l.Origin).ToDictionary(g=>g.Key,g=>g.Sum(l=>l.N));

    void Pay(string account,decimal cost,string item="",int units=0,int site=0){
        if(!Euro.Valid(cost)||F.Money<cost)throw new InvalidOperationException("Ungültige Zahlung");
        if(cost==0)return;
        paySite=site;
        try{Game.BookMoney(account,-cost,item,units);}
        finally{paySite=0;}
    }

    // Every entry of the booking place arrives here once, after the money has moved.
    void PostEntry(string account,decimal value,string item,int units){
        if(value>0){
            if(account is "Markt" or "Direktverkauf" or "Lieferungen"&&Produce(item)){
                int n=account=="Direktverkauf"?0:units;
                foreach(var line in BookLines(item)){line.Revenue+=value;line.Sold+=n;}
                var sale=openSales.GetValueOrDefault(item);
                openSales[item]=sale with{Units=sale.Units+n,Value=sale.Value+value};
            }
            return;
        }
        decimal cost=-value;
        var job=costJob;
        switch(account){
            case "Saatgut" or "Hofbedarf" or "Gebinde":
                if(InputKey(item) is {} key)KeepInput(account,key,cost);
                break;
            case "Verarbeitung":
                if(job?.Tool=="cook")HoldCost(account,ProcessPart,cost);
                break;
            case "Angeln":
                if(job?.Tool=="fish_catch")HoldCost(account,FeePart,cost);
                break;
            case "Teichbesatz" or "Teichfutter":
                if(job!=null&&By(job.Id)?.Kind=="pond"){
                    Tally(CostCentre(job.Id,job.K).Parts,account=="Teichbesatz"?StockPart:FodderPart,cost);
                    Tally(CostToday().Stocked,account,cost);
                }
                break;
            case "Kühlstrom":
                if(paySite!=0)ChillCost(paySite,cost);
                break;
            case ConstructionAccount:
                if(item is "path" or "fence" or "lamp")Capitalise(account,"wege","",cost);
                else if(item is "cold" or "solar")Capitalise(account,"technik",item=="cold"?"Kühlzelle":"Solardach",cost,paySite);
                else if(paySite!=0&&Spec.All.TryGetValue(item,out var spec))Capitalise(account,"bau",spec.Name,cost,paySite);
                else Capitalise(account,"ausstattung","",cost);
                break;
            case "Ausrüstung" or "Ausbau":
                Capitalise(account,"geraet",item switch{"bag"=>"Erntekorb","barrow"=>"Schubkarre","rod"=>"Angel",_=>"Ausrüstung"},cost);
                break;
            case "Grundstücke":Capitalise(account,"land","Grundstück",cost);break;
            case "Baumschule":
                Capitalise(account,"baum",paySite!=0?FruitName(Library.Varieties.ContainsKey(item)?item:null):AssetClass("baum"),cost,paySite);
                break;
            case "Tierkauf":Capitalise(account,"tier","",cost);break;
            case "Pflanzfilter":
                if(job!=null&&By(job.Id)?.Kind=="pond")Capitalise(account,"bau","Pflanzfilter",cost,job.Id);
                break;
        }
    }
    void HoldCost(string account,string part,decimal cost){
        heldCost.Add((account,part,cost));
        Tally(CostToday().Stocked,account,cost);
    }
    void SettleHeld(CostPool to){
        foreach(var (_,part,amount) in heldCost)Tally(to.Parts,part,amount);
        heldCost.Clear();
    }
    // A fee without a product stays an ordinary expense of the day.
    void ReleaseHeld(){
        foreach(var (account,_,amount) in heldCost)Untally(CostToday().Stocked,account,amount);
        heldCost.Clear();
    }
    // Power of one night belongs to the goods that were cooled in that room.
    void ChillCost(int room,decimal cost){
        var lots=S.Lots.Where(l=>l.Store==room&&Chillable(l)&&InRoom(l)>0).ToArray();
        int total=lots.Sum(InRoom);
        if(total==0)return;
        int seen=0;decimal given=0;
        foreach(var lot in lots){
            seen+=InRoom(lot);
            decimal share=Euro.Round(cost*seen/total)-given;
            given+=share;
            if(share>0)Tally(LotCost(lot).Parts,CoolingPart,share);
        }
        Tally(CostToday().Stocked,"Kühlstrom",cost);
    }
    // The paid receipt of the garden centre decides what becomes a supply and what an asset.
    void KeepPurchase(IEnumerable<ReceiptLine> lines){
        foreach(var line in lines){
            var article=RangeGoods[line.Key];
            switch(article.Kind){
                case SupplyKind.Saatgut or SupplyKind.Küche:KeepInput("Fachmarkt",line.Key,line.Price);break;
                case SupplyKind.Großpackungen:KeepInput("Fachmarkt",SeedOf(line.Key),line.Price);break;
                case SupplyKind.Garten or SupplyKind.Tierbedarf:
                    if(F.Items.ContainsKey(line.Key))KeepInput("Fachmarkt",line.Key,line.Price);
                    break;
                case SupplyKind.Werkzeuge:Capitalise("Fachmarkt","geraet",article.Name,line.Price);break;
                case SupplyKind.Bauteile:Capitalise("Fachmarkt","material","",line.Price);break;
                case SupplyKind.Obstbäume:Capitalise("Fachmarkt","baum",AssetClass("baum"),line.Price);break;
                default:Capitalise("Fachmarkt","pflanze","",line.Price);break;
            }
        }
    }
    // A line taken back on the same day leaves the books as if it had never been built.
    void UnbuildLine(decimal cost){
        var book=Books;
        int day=PoolDay(F.Day);
        int i=book.Assets.FindLastIndex(a=>a.Kind=="wege"&&a.Site==0&&a.Day==day);
        if(i<0)return;
        var entry=book.Assets[i];
        decimal back=Math.Min(cost,entry.Cost);
        if(back>=entry.Cost)book.Assets.RemoveAt(i);else book.Assets[i]=entry with{Cost=entry.Cost-back};
        Untally(CostToday().Invested,ConstructionAccount,back);
    }

    // Wages already booked are assigned to the place of the work. Nothing is booked a second time.
    // Work at a place whose harvest of today is still on the farm belongs to that harvest: picking it
    // and carrying it home. Other work joins the cost of what grows there. Work without a product
    // stays wage without assignment. The choice reads saved state only, so a loaded farm decides alike.
    internal void LabourAt(int site,decimal amount){
        if(amount<=0||amount!=Euro.Round(amount))return;
        decimal open=F.Log.Expense.GetValueOrDefault("Löhne")-(CostRow(F.Day,false)?.Labour??0);
        amount=Math.Min(amount,open);
        if(amount<=0)return;
        var bed=F.Find(site);
        var reaped=S.Lots.Where(l=>l.Source==site&&l.Day==F.Day).MaxBy(l=>l.Origin);
        CostPool pool;
        if(reaped!=null&&(bed==null||bed.Crop==""||bed.Crop==reaped.K))pool=LotCost(reaped);
        else if(CentreAlive(site))
            pool=CostCentre(site,bed is {Crop:not ""}?bed.Crop:S.Flocks.Any(f=>f.Id==site)?"egg":S.Trees.Any(t=>t.Id==site)?FruitOf(By(site)?.Cultivar).Key:"");
        else return;
        Tally(pool.Parts,LabourPart,amount);
        CostToday().Labour+=amount;
    }
    // Bloom Workforce reports every finished task of an employee with the wage of its minutes.
    partial void LabourDone(int site,decimal amount)=>LabourAt(site,amount);

    // Every finished task passes through here. Costs follow what the task really used and produced.
    Result CostedStep(Agent actor,TaskOrder j){
        var book=Books;
        heldCost.Clear();
        int next=F.Next,batches=F.Kitchen.Count,eggs=0,harvests=1;
        string input="",pack="";
        Dictionary<int,int>? stock=null;
        var bed=F.Find(j.Id);
        switch(j.Tool){
            case "sow":input=j.K;break;
            case "feed":input="compost";break;
            case "hen_feed":input="wheat";break;
            case "save_seed":input=bed?.Crop??"";break;
            case "harvest":
                if(bed is {Crop:not ""})harvests=Math.Max(1,bed.Definition.Cycles-bed.Round);
                break;
            case "hen_collect":eggs=S.Flocks.Find(f=>f.Id==j.Id)?.Eggs.Count??0;break;
            case "cook":
                if(Content.Goods.TryGetValue(j.K,out var recipe)&&recipe.Input is {Length:>0} raw)stock=UnitsByOrigin(raw,j.Q);
                if(Library.Recipes.TryGetValue(j.K,out var card))pack=card.Pack;
                break;
            case "snack":stock=UnitsByOrigin(j.K,j.Q);break;
        }
        if(InputKey(input)==null)input="";
        int supply=input==""?0:Supply(input),packs=pack==""?0:Supply(pack);
        costJob=j;
        Result result;
        try{result=Complete(actor,j);}
        finally{costJob=null;}
        var fresh=S.Lots.Where(l=>l.Id>=next&&l.Parent==0).ToArray();
        switch(j.Tool){
            case "sow":UseInput(input,supply,()=>CostCentre(j.Id,j.K),SeedPart);break;
            case "feed":UseInput(input,supply,()=>CostCentre(j.Id,F.Find(j.Id)?.Crop??""),FeedPart);break;
            case "hen_feed":UseInput(input,supply,()=>CostCentre(j.Id,"egg"),FodderPart);break;
            case "save_seed":
                if(input!=""&&Supply(input)>supply&&book.Centres.Remove(j.Id,out var seedbed)&&seedbed.Value>0)
                    Tally(book.Inputs,input,seedbed.Value);
                break;
            case "harvest" or "pick":
                if(fresh.Length>0&&book.Centres.TryGetValue(j.Id,out var grown)){
                    int of=j.Tool=="harvest"&&F.Find(j.Id) is {Crop:not ""}?harvests:1;
                    MoveCost(grown,1,of,()=>LotCost(fresh[0]));
                    if(grown.Parts.Count==0)book.Centres.Remove(j.Id);
                }
                break;
            case "hen_collect":
                if(fresh.Length>0&&book.Centres.TryGetValue(j.Id,out var coop)){
                    var drawn=new CostPool();
                    MoveCost(coop,fresh.Length,Math.Max(eggs,fresh.Length),()=>drawn);
                    SpreadCost(drawn,fresh);
                    if(coop.Parts.Count==0)book.Centres.Remove(j.Id);
                }
                break;
            case "fish_catch":
                if(fresh.Length>0){
                    if(book.Centres.TryGetValue(j.Id,out var pond)){
                        MoveCost(pond,j.Units,j.Units+(PoolAt(j.Id)?.Total??0),()=>LotCost(fresh[0]));
                        if(pond.Parts.Count==0)book.Centres.Remove(j.Id);
                    }
                    if(heldCost.Count>0)SettleHeld(LotCost(fresh[0]));
                }
                break;
            case "fish_give":
                if(result.Ok)ScrapCentre(j.Id);
                break;
            case "cook":
                if(F.Kitchen.Count>batches){
                    var batch=F.Kitchen[^1];
                    var pot=CostCentre(batch.Id,batch.K);
                    foreach(var (origin,n,of) in Withdrawn(stock))
                        if(book.Lots.TryGetValue(origin,out var raw)){
                            MoveCost(raw,n,of,()=>pot,InputPart);
                            if(raw.Parts.Count==0)book.Lots.Remove(origin);
                        }
                    if(pack!="")UseInput(pack,packs,()=>pot,PackPart);
                    SettleHeld(pot);
                    if(pot.Parts.Count==0)book.Centres.Remove(batch.Id);
                }
                break;
            case "jar":
                if(fresh.Length>0&&book.Centres.Remove(j.Units,out var done))
                    foreach(var (part,amount) in done.Parts)Tally(LotCost(fresh[0]).Parts,part,amount);
                break;
            case "snack":
                foreach(var (origin,n,of) in Withdrawn(stock)){
                    var eaten=new CostPool();
                    if(book.Lots.TryGetValue(origin,out var own)){
                        MoveCost(own,n,of,()=>eaten);
                        if(own.Parts.Count==0)book.Lots.Remove(origin);
                    }
                    foreach(var line in BookLines(j.K)){line.Own+=n;line.OwnCost+=eaten.Value;}
                }
                break;
            case "sell" or "handout":FlushSales();break;
        }
        ReleaseHeld();
        return result;
    }
    List<(int Origin,int Units,int Of)> Withdrawn(Dictionary<int,int>? before){
        List<(int,int,int)> gone=[];
        if(before==null)return gone;
        foreach(var (origin,units) in before){
            int left=S.Lots.Where(l=>l.Origin==origin).Sum(l=>l.N);
            if(left<units)gone.Add((origin,units-left,units));
        }
        return gone;
    }

    // Called by every receipt, always before the goods leave the store.
    void GoodsOut(string purpose,int buyer,int staff,(Lot lot,int n)[] items){
        if(purpose=="Umlagerung")return;
        var book=Books;
        bool lost=purpose=="Verlust";
        Dictionary<int,int> taken=[];
        foreach(var (lot,n) in items){
            int origin=lot.Origin;
            decimal cost=0;
            var lines=BookLines(lot.K);
            if(book.Lots.TryGetValue(origin,out var pool)){
                int of=S.Lots.Where(l=>l.Origin==origin).Sum(l=>l.N)-taken.GetValueOrDefault(origin);
                var drawn=new CostPool();
                cost=MoveCost(pool,n,of,()=>drawn);
                if(pool.Parts.Count==0)book.Lots.Remove(origin);
                if(!lost)foreach(var line in lines)foreach(var (part,amount) in drawn.Parts)Tally(line.Parts,part,amount);
            }
            taken[origin]=taken.GetValueOrDefault(origin)+n;
            foreach(var line in lines){
                if(lost){line.Lost+=n;line.Loss+=cost;}
                else if(staff==1)line.Helper+=n;
            }
            if(lost)continue;
            var sale=openSales.GetValueOrDefault(lot.K);
            openSales[lot.K]=sale with{Cost=sale.Cost+cost,Via=purpose,Buyer=buyer};
        }
        if(costJob==null)FlushSales();
    }
    void FlushSales(){
        if(openSales.Count==0)return;
        var notes=Books.Notes;
        foreach(var (k,sale) in openSales)notes.Insert(0,new(F.Day,k,sale.Units,sale.Value,sale.Cost,sale.Via??"",sale.Buyer));
        if(notes.Count>NoteLimit)notes.RemoveRange(NoteLimit,notes.Count-NoteLimit);
        openSales.Clear();
    }

    bool Standing(Asset a)=>a.Kind=="technik"?Cold(a.Site)!=null:By(a.Site)!=null;
    // A bed that was fed before sowing keeps its compost until the next harvest.
    bool CentreAlive(int id)=>F.Find(id) is {} bed&&(bed.Crop!=""||bed.Feed)||S.Flocks.Any(f=>f.Id==id)||F.Kitchen.Any(b=>b.Id==id)||
        S.Trees.Any(t=>t.Id==id)||By(id)?.Kind=="pond"&&PoolAt(id) is {Total:>0};
    Daybook? LogOf(int day)=>day==F.Day?F.Log:F.Reports.Find(r=>r.Day==day)?.Log;
    internal decimal DayResult(int day){
        var log=LogOf(day);
        var row=CostRow(day,false);
        return (log?.Gain??0)-(log?.Cost??0)+(row?.Kept??0)-(row?.Out??0)-(row?.Depreciation??0)-(row?.Disposal??0);
    }
    // Runs once for each closed day, after the spoilage of the night.
    void CloseBooks(Report report){
        var book=Books;
        FlushSales();
        int day=report.Day;
        if(day>book.Closed){
            // A day without wage, wear or disposal needs no row of its own.
            var row=CostRow(day,false);
            CostDay Row()=>row??=CostRow(day,true)!;
            if(row!=null)ShareWage(row,report.Log);
            for(int i=book.Assets.Count-1;i>=0;i--){
                var a=book.Assets[i];
                if(a.Site!=0&&!Standing(a)){
                    Row().Disposal+=a.Worth(book.Closed);
                    book.Assets.RemoveAt(i);
                    continue;
                }
                decimal wear=a.Worn(day)-a.Worn(book.Closed);
                if(wear>0)Row().Depreciation+=wear;
                if(a.Site==0&&Pooled(a.Kind)&&a.Life>0&&day-a.Day>=a.Life)book.Assets.RemoveAt(i);
            }
            for(int d=book.Closed+1;d<=day;d++)book.Earned+=DayResult(d);
            book.Closed=day;
        }
        foreach(int id in book.Centres.Keys.ToArray())
            if(!CentreAlive(id))ScrapCentre(id);
        var origins=S.Lots.Select(l=>l.Origin).ToHashSet();
        foreach(int id in book.Lots.Keys.ToArray())
            if(!origins.Contains(id)&&book.Lots.Remove(id,out var pool))WriteOff(pool);
        foreach(string key in book.Inputs.Keys.ToArray())
            if(Supply(key)==0){
                CostToday().Written+=book.Inputs[key];
                book.Inputs.Remove(key);
            }
        book.Days.RemoveAll(x=>x.Day<F.Day-BookDays);
    }
    // Mira's shift is spread over the pieces she sold that day. Without a sale it stays unassigned.
    // The open day is shared the same way the night will share it.
    static Dictionary<string,decimal> WageShares(CostDay? row,Daybook log){
        Dictionary<string,decimal> shares=[];
        if(row==null)return shares;
        // Assigned work of employees never exceeds their own wages, so Mira's shift stays whole.
        decimal pay=log.Expense.GetValueOrDefault("Aushilfe");
        int total=row.Products.Values.Sum(p=>p.Helper);
        if(pay<=0||total==0)return shares;
        int seen=0;decimal given=0;
        foreach(var (k,line) in row.Products.Where(p=>p.Value.Helper>0).OrderBy(p=>p.Key,StringComparer.Ordinal)){
            seen+=line.Helper;
            decimal share=Euro.Round(pay*seen/total)-given;
            given+=share;
            if(share>0)shares[k]=share;
        }
        return shares;
    }
    void ShareWage(CostDay row,Daybook log){
        foreach(var (k,share) in WageShares(row,log)){
            LineOf(row.Products,k).Wage+=share;
            LineOf(Books.Totals,k).Wage+=share;
        }
    }
}
