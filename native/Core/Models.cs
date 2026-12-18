using System.Text.Json;
using System.Text.Json.Serialization;

namespace Bloom;

public static class Data
{
    public static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web) {
        IncludeFields = true, IgnoreReadOnlyProperties = true, MaxDepth = 48,
        NumberHandling = JsonNumberHandling.Strict
    };
    public static readonly Catalog Book = Read();
    static Catalog Read()
    {
        using var s = typeof(Data).Assembly.GetManifestResourceStream("Catalog")!;
        return JsonSerializer.Deserialize<Catalog>(s, Json)!;
    }
    public static T Copy<T>(T value) => JsonSerializer.Deserialize<T>(JsonSerializer.SerializeToUtf8Bytes(value, Json), Json)!;
}

public sealed class Catalog
{
    public Dictionary<string, Good> Goods = [];
    public Dictionary<string, Decoration> Decor = [];
    public Dictionary<string, Supply> Supplies = [], Upgrades = [];
    public Goal[] Goals = [];
    public string[][] Customers = [];
    public string[] Seasons = [], Quality = [];
    public Dictionary<string, string> Weather = [];
    public Dictionary<string, Place> Buildings = [];
    public Farm Start = new();
    public Dictionary<string, Buyer> Buyers = [];
    public bool Crop(string key) => Goods.TryGetValue(key, out var item) && item.Days > 0;
    public bool Recipe(string key) => Goods.TryGetValue(key, out var item) && item.Count > 0;
}
public sealed class Buyer
{
    public string Name = "", Story = "";
    public string[] Wants = [];
    public decimal Budget; public int Limit, Cooldown, Premium, Weight;
}
public sealed class Good
{
    public string Name = "", Latin = "", Family = "", Input = "", Note = "", Ingredient = "";
    public int Across, Rows;
    public decimal Base, Seed; public int Days, Yield, Water, N, P, K, Count; public decimal Cost; public int Nights, Regrow;
    public int Cycles = 1;
    public int[] Season = [];
    [JsonIgnore] public bool WeeklyDemand,RequiresContainer;
    [JsonIgnore] public int Emergence,Peak;
}
public sealed class Goal { public string Id="", Name="", Stat="", GoalText="", Icon=""; public int Need; public decimal Reward; }
public sealed class Place { public string Name="", Tab=""; public int[] Rect=[], Door=[]; }
public sealed class Decoration { public string Name=""; public int W,H; public decimal Cost; public bool Solid; }
public sealed class Supply { public string Name="", Info=""; public decimal Cost; public decimal[] Levels=[]; }
public sealed class Rules
{
    public int Length=14, Pace=1;
    public bool Auto, Health=true, Market=true, Weeds=true, Advisor=true, Sfx=true, Music, Motion=true,
        Nutrients=true, Reserve=true, Opportunities=true, News=true;
}
public sealed class Dirt
{
    public int N=70, P=70, K=70, Moisture;
    // Integer percentages still drive growth. Ten centilitres represent
    // one point. Never lose a partial point between two measured doses.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public byte Centilitres;
    [JsonIgnore] public decimal ExactMoisture=>Moisture+Centilitres*.1m;
    [JsonIgnore] public bool ValidMoisture=>Moisture is >=0 and <=100&&Centilitres<10&&(Moisture<100||Centilitres==0);
    public void SetMoisture(decimal percent){
        if(percent is <0 or >100||percent%.1m!=0)throw new ArgumentOutOfRangeException(nameof(percent));
        Moisture=(int)percent;
        Centilitres=(byte)((percent-Moisture)*10);
    }
    public bool Deficit;
}
public readonly record struct Point(double X, double Y)
{
    public static Point operator +(Point a, Point b) => new(a.X+b.X,a.Y+b.Y);
    public static Point operator -(Point a, Point b) => new(a.X-b.X,a.Y-b.Y);
    public static Point operator *(Point a, double s) => new(a.X*s,a.Y*s);
    public double Size => Math.Sqrt(X*X+Y*Y);
    public double Cells => Math.Sqrt(X*X/(78*78)+Y*Y/(58*58));
}
public class Position
{
    public double X,Y;
    [JsonIgnore] public Point Pos { get=>new(X,Y); set { X=value.X; Y=value.Y; } }
}
public sealed class Farmer : Position { public int Face; public bool Left; }
public class Target : Position { public int Id; }
public sealed class Tile : Target
{
    public string Kind="bed", Crop="", Last="", Plan="";
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Density;
    public int Age, Round, Care;
    // The spatial game rebuilds this value from the saved outline before validation.
    [JsonIgnore] public double SquareMetres=4;
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int RemainingCrop,PickedCrop;
    public bool Diag, Water, Feed, Weed;
    public Dirt Soil=new();
    public bool Bed => Kind=="bed";
    [JsonIgnore] internal Catalog? LocalBook;
    [JsonIgnore] public Good Definition=>(LocalBook??Data.Book).Goods[Crop];
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Exposure;
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Ripening;
    public bool Ready => Crop!="" && Age>=Definition.Days;
    public Tile At(Point p) { var copy=(Tile)MemberwiseClone(); copy.Pos=p; return copy; }
}
public sealed class Change { public int Add; public decimal Cost; public Tile? Removed; public List<Target>? Moved; }
public sealed class Hens { public bool Fed,Pet; public int Eggs,Joy; }
public sealed class Batch { public int Id,Q,Left; public string K=""; }
public sealed class Order { public int Id,Customer,N; public decimal Reward; public string K=""; }
public sealed class Quote { public int Supply; public double Interest=1; public List<decimal> History=[]; }
public sealed class Daybook
{
    public Dictionary<string,decimal> Income=[], Expense=[];
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public decimal Borrowed;
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public decimal Repaid;
    public decimal Funding=>Borrowed-Repaid;
    public Dictionary<string,int> Harvest=[], Sales=[], Made=[];
    public int[] Grades=[0,0,0];
    public int Grown, Eggs;
    public List<string> Events=[];
    public decimal Gain=>Income.Values.Sum();
    public decimal Cost=>Expense.Values.Sum();
}
public sealed class Report
{
    public int Day,Year,Season,Date;
    public decimal Plus,Minus,Profit,Money;
    public int Health,Xp,Fame,Used,Capacity;
    public Daybook Log=new();
    public Dictionary<string,decimal> Delta=[];
}
public sealed class Offer
{
    public int Id,N;
    public decimal Reward;
    public int Until;
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public bool Cents;
    public int Grade=-1; // -1 preserves the mixed-quality orders of the desktop client.
    public string Buyer="", K="";
}
public sealed class Region
{
    public uint Seed=96321;
    public Dictionary<string,decimal> Wallet=[];
    public Dictionary<string,int> Last=[], Relations=[];
    public Offer? Open;
    public List<string> Memory=[], News=[], Trace=[];
    public int Draws, Deliveries;
}
public sealed class Farm
{
    public int Schema=4, Day, Calendar, Next;
    public decimal Money;
    public int Health, Xp, Fame;
    public double Minutes, Played;
    public uint Rng;
    public string Name="", Weather="", Forecast="";
    public Farmer Player=new();
    public List<Tile> Tiles=[];
    public Dictionary<string,int> Seeds=[], Items=[], Up=[];
    public Dictionary<string,decimal> Stats=[];
    public Dictionary<string,int> Collection=[];
    public Dictionary<string,decimal> Record=[];
    public Dictionary<string,int[]> Bag=[], House=[];
    public List<Batch> Kitchen=[];
    public Hens Chickens=new();
    public Dictionary<string,Quote> Market=[];
    public Daybook Log=new();
    public List<Report> Reports=[];
    public List<Order> Orders=[];
    public List<string> Claimed=[];
    public List<Change> Undo=[];
    public Rules Options=new();
    public bool DailySeed;
    public Region World=new();
    public int Season=>Calendar/Options.Length%4;
    public int Year=>Calendar/(4*Options.Length)+1;
    public int Date=>Calendar%Options.Length+1;
    public string Stamp=>$"{Data.Book.Seasons[Season]} {Date}  ·  Jahr {Year}";
    // Bestand und Suche laufen in jedem Bild der Oberfläche. Schleifen statt LINQ weisen dabei nichts zu.
    public int Used(bool bag){
        int n=0;
        foreach(var counts in (bag?Bag:House).Values)foreach(int count in counts)n=checked(n+count);
        return n;
    }
    public const int ExtraBasketSpace=12;
    public int Capacity(bool bag)=>bag?24+ExtraBasketSpace*Up["bag"]:60+40*Up["house"];
    public int Free(bool bag)=>Capacity(bag)-Used(bag);
    public int Amount(string key)=>Bag[key].Sum()+House[key].Sum();
    public int Stock(string key,int q)=>Bag[key][q]+House[key][q];
    public Tile? Find(int id){
        foreach(var t in Tiles)if(t.Id==id)return t;
        return null;
    }
}
public readonly record struct Result(bool Ok,string Message)
{
    public static Result No(string message)=>new(false,message);
    public static Result Yes(string message)=>new(true,message);
}
