using System.Text.Json;  // ↳ Importiert System.Text.Json
using System.Text.Json.Serialization;  // ↳ Importiert System.Text.Json.Serialization

namespace Bloom;  // ↳ Ordnet die Typen dem Namensraum Bloom zu

public static class Data  // ↳ Definiert die Klasse Data
{  // ↳ Beginn von Data
    public static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web) {  // ↳ Initialisiert Json mit eine neue Instanz mit (JsonSerializerDefaults.Web)
        IncludeFields = true, IgnoreReadOnlyProperties = true, MaxDepth = 48,  // ↳ Setzt IncludeFields auf true
        NumberHandling = JsonNumberHandling.Strict  // ↳ Setzt NumberHandling auf JsonNumberHandling.Strict
    };  // ↳ Ende von Anfangswerte
    public static readonly Catalog Book = Read();  // ↳ Initialisiert Book mit Read()
    static Catalog Read()  // ↳ Definiert Read mit Rückgabetyp Catalog
    {  // ↳ Beginn von Read
        using var s = typeof(Data).Assembly.GetManifestResourceStream("Catalog")!;  // ↳ Initialisiert s mit typeof(Data).Assembly…
        return JsonSerializer.Deserialize<Catalog>(s, Json)!;  // ↳ Liefert JsonSerializer.Deserialize<Catalog>(s,…
    }  // ↳ Ende von Read
    public static T Copy<T>(T value) => JsonSerializer.Deserialize<T>(JsonSerializer.SerializeToUtf8Bytes(value, Json), Json)!;  // ↳ Copy liefert JsonSerializer.Deserialize<T>…
}  // ↳ Ende von Data

public sealed class Catalog  // ↳ Definiert die Klasse Catalog
{  // ↳ Beginn von Catalog
    public Dictionary<string, Good> Goods = [];  // ↳ Initialisiert Goods mit []
    public Dictionary<string, Decoration> Decor = [];  // ↳ Initialisiert Decor mit []
    public Dictionary<string, Supply> Supplies = [], Upgrades = [];  // ↳ Legt Supplies, Upgrades vom Typ Dictionary<string, Supply> an
    public Goal[] Goals = [];  // ↳ Initialisiert Goals mit []
    public string[][] Customers = [];  // ↳ Initialisiert Customers mit []
    public string[] Seasons = [], Quality = [];  // ↳ Legt Seasons, Quality vom Typ string[] an
    public Dictionary<string, string> Weather = [];  // ↳ Initialisiert Weather mit []
    public Dictionary<string, Place> Buildings = [];  // ↳ Initialisiert Buildings mit []
    public Farm Start = new();  // ↳ Initialisiert Start mit eine neue Instanz mit ()
    public Dictionary<string, Buyer> Buyers = [];  // ↳ Initialisiert Buyers mit []
    public bool Crop(string key) => Goods.TryGetValue(key, out var item) && item.Days > 0;  // ↳ Crop liefert Goods.TryGetValue(key, out var item) &&…
    public bool Recipe(string key) => Goods.TryGetValue(key, out var item) && item.Count > 0;  // ↳ Recipe liefert Goods.TryGetValue(key, out var item) &&…
}  // ↳ Ende von Catalog
public sealed class Buyer  // ↳ Definiert die Klasse Buyer
{  // ↳ Beginn von Buyer
    public string Name = "", Story = "";  // ↳ Legt Name, Story vom Typ string an
    public string[] Wants = [];  // ↳ Initialisiert Wants mit []
    public decimal Budget; public int Limit, Cooldown, Premium, Weight;  // ↳ Legt Budget vom Typ decimal an
}  // ↳ Ende von Buyer
public sealed class Good  // ↳ Definiert die Klasse Good
{  // ↳ Beginn von Good
    public string Name = "", Latin = "", Family = "", Input = "", Note = "", Ingredient = "";  // ↳ Legt Name, Latin, Family, Input, Note, Ingredient vom Typ string an
    public int Across, Rows;  // ↳ Legt Across, Rows vom Typ int an
    public decimal Base, Seed; public int Days, Yield, Water, N, P, K, Count; public decimal Cost; public int Nights, Regrow;  // ↳ Legt Base, Seed vom Typ decimal an
    public int Cycles = 1;  // ↳ Initialisiert Cycles mit 1
    public int[] Season = [];  // ↳ Initialisiert Season mit []
    [JsonIgnore] public bool WeeklyDemand,RequiresContainer;  // ↳ Legt WeeklyDemand, RequiresContainer vom Typ bool an
    [JsonIgnore] public int Emergence,Peak;  // ↳ Legt Emergence, Peak vom Typ int an
}  // ↳ Ende von Good
public sealed class Goal { public string Id="", Name="", Stat="", GoalText="", Icon=""; public int Need; public decimal Reward; }  // ↳ Definiert die Klasse Goal
public sealed class Place { public string Name="", Tab=""; public int[] Rect=[], Door=[]; }  // ↳ Definiert die Klasse Place
public sealed class Decoration { public string Name=""; public int W,H; public decimal Cost; public bool Solid; }  // ↳ Definiert die Klasse Decoration
public sealed class Supply { public string Name="", Info=""; public decimal Cost; public decimal[] Levels=[]; }  // ↳ Definiert die Klasse Supply
public sealed class Rules  // ↳ Definiert die Klasse Rules
{  // ↳ Beginn von Rules
    public int Length=14, Pace=1;  // ↳ Legt Length, Pace vom Typ int an
    public bool Auto, Health=true, Market=true, Weeds=true, Advisor=true, Sfx=true, Music, Motion=true,  // ↳ Legt Auto, Health, Market, Weeds, Advisor, Sfx, Music, Motion, Nutrients, Reserve, Opportunities, News vom Typ bool an
        Nutrients=true, Reserve=true, Opportunities=true, News=true;  // ↳ Ergänzt das Feld Auto
}  // ↳ Ende von Rules
public sealed class Dirt  // ↳ Definiert die Klasse Dirt
{  // ↳ Beginn von Dirt
    public int N=70, P=70, K=70, Moisture;  // ↳ Legt N, P, K, Moisture vom Typ int an
    // Integer percentages still drive growth. Ten centilitres represent
    // one point. Never lose a partial point between two measured doses.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public byte Centilitres;  // ↳ Legt Centilitres vom Typ byte an
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public SoilLayers? Layers;  // ↳ Ohne aktive Schichtbilanz bleibt das bisherige Speicherformat erhalten.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public decimal? BufferPh;  // ↳ Erst eine bekannte Wassergabe begründet einen modellierten Bodenwert.
    [JsonIgnore] public decimal ExactMoisture=>Moisture+Centilitres*.1m;  // ↳ ExactMoisture liefert Moisture+Centilitres*.1m
    [JsonIgnore] public bool ValidMoisture=>Layers is not {Valid:false}&&(BufferPh is null or >=5.8m and <=7.7m)&&  // ↳ Der Puffer bleibt zwischen dem pH von Regen und Brunnen.
        Moisture is >=0 and <=100&&Centilitres<10&&(Moisture<100||Centilitres==0);  // ↳ Auch der Feinrest darf die Beetkapazität nicht überschreiten.
    public void SetMoisture(decimal percent){  // ↳ Definiert die Aktion SetMoisture
        if(percent is <0 or >100||percent%.1m!=0)throw new ArgumentOutOfRangeException(nameof(percent));  // ↳ Lehnt die Eingabe mit ArgumentOutOfRangeException ab, falls percent is <0 or >100||percent%.1m!=0
        Moisture=(int)percent;  // ↳ Setzt Moisture auf (int)percent
        Centilitres=(byte)((percent-Moisture)*10);  // ↳ Setzt Centilitres auf (byte)((percent-Moisture)*10)
    }  // ↳ Ende von SetMoisture
    public bool Deficit;  // ↳ Legt Deficit vom Typ bool an
}  // ↳ Ende von Dirt
public readonly record struct Point(double X, double Y)  // ↳ Definiert den Datensatz Point
{  // ↳ Beginn von Point
    public static Point operator +(Point a, Point b) => new(a.X+b.X,a.Y+b.Y);  // ↳ Setzt den Ausdruck fort
    public static Point operator -(Point a, Point b) => new(a.X-b.X,a.Y-b.Y);  // ↳ Setzt den Ausdruck fort
    public static Point operator *(Point a, double s) => new(a.X*s,a.Y*s);  // ↳ Setzt den Ausdruck fort
    public double Size => Math.Sqrt(X*X+Y*Y);  // ↳ Size liefert Math.Sqrt(X*X+Y*Y)
    public double Cells => Math.Sqrt(X*X/(78*78)+Y*Y/(58*58));  // ↳ Cells liefert Math.Sqrt(X*X/(78*78)+Y*Y/(58*58))
}  // ↳ Ende von Point
public class Position  // ↳ Definiert die Klasse Position
{  // ↳ Beginn von Position
    public double X,Y;  // ↳ Legt X, Y vom Typ double an
    [JsonIgnore] public Point Pos { get=>new(X,Y); set { X=value.X; Y=value.Y; } }  // ↳ Definiert die Eigenschaft Pos vom Typ Point
}  // ↳ Ende von Position
public sealed class Farmer : Position { public int Face; public bool Left; }  // ↳ Definiert die Klasse Farmer mit Position
public class Target : Position { public int Id; }  // ↳ Definiert die Klasse Target mit Position
public sealed class Tile : Target  // ↳ Definiert die Klasse Tile mit Target
{  // ↳ Beginn von Tile
    public string Kind="bed", Crop="", Last="", Plan="";  // ↳ Legt Kind, Crop, Last, Plan vom Typ string an
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Density;  // ↳ Legt Density vom Typ int an
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int SpotCount;  // ↳ Nur die Punktsaat speichert eine eigene Pflanzenzahl. Null steht für das bisherige Reihenmuster.
    public int Age, Round, Care;  // ↳ Legt Age, Round, Care vom Typ int an
    // The spatial game rebuilds this value from the saved outline before validation.
    [JsonIgnore] public double SquareMetres=4;  // ↳ Initialisiert SquareMetres mit 4
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int RemainingCrop,PickedCrop;  // ↳ Legt RemainingCrop, PickedCrop vom Typ int an
    public bool Diag, Water, Feed, Weed;  // ↳ Legt Diag, Water, Feed, Weed vom Typ bool an
    public Dirt Soil=new();  // ↳ Initialisiert Soil mit eine neue Instanz mit ()
    public bool Bed => Kind=="bed";  // ↳ Bed liefert Kind=="bed"
    [JsonIgnore] internal Catalog? LocalBook;  // ↳ Legt LocalBook vom Typ Catalog? an
    [JsonIgnore] public Good Definition=>(LocalBook??Data.Book).Goods[Crop];  // ↳ Definition liefert (LocalBook??Data.Book).Goods[Crop]
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Exposure;  // ↳ Legt Exposure vom Typ int an
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Ripening;  // ↳ Legt Ripening vom Typ int an
    // Kohlpause (BP-040.04, 040.05, Regeln in CropRotation.cs). Ältere Spielstände ohne diese Felder kennen keine Pause.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int CruciferDay;  // ↳ Spieltag, an dem zuletzt ein Kreuzblütler mit langer Standzeit dieses Beet geräumt hat. Null steht für keinen bekannten.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int CabbagePause;  // ↳ Offene Tage der Kohlpause bei der Aussaat der wachsenden Kohlkultur. Null außerhalb der Pause.
    public bool Ready => Crop!="" && Age>=Definition.Days;  // ↳ Ready liefert Crop!="" && Age>=Definition.Days
    public Tile At(Point p) { var copy=(Tile)MemberwiseClone(); copy.Pos=p; return copy; }  // ↳ Definiert At mit Rückgabetyp Tile
}  // ↳ Ende von Tile
public sealed class Change { public int Add; public decimal Cost; public Tile? Removed; public List<Target>? Moved; }  // ↳ Definiert die Klasse Change
public sealed class Hens { public bool Fed,Pet; public int Eggs,Joy; }  // ↳ Definiert die Klasse Hens
public sealed class Batch { public int Id,Q,Left; public string K=""; }  // ↳ Definiert die Klasse Batch
public sealed class Order { public int Id,Customer,N; public decimal Reward; public string K=""; }  // ↳ Definiert die Klasse Order
public sealed class Quote { public int Supply; public double Interest=1; public List<decimal> History=[]; }  // ↳ Definiert die Klasse Quote
public sealed class Daybook  // ↳ Definiert die Klasse Daybook
{  // ↳ Beginn von Daybook
    public Dictionary<string,decimal> Income=[], Expense=[];  // ↳ Legt Income, Expense vom Typ Dictionary<string,decimal> an
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public decimal Borrowed;  // ↳ Legt Borrowed vom Typ decimal an
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public decimal Repaid;  // ↳ Legt Repaid vom Typ decimal an
    public decimal Funding=>Borrowed-Repaid;  // ↳ Funding liefert Borrowed-Repaid
    public Dictionary<string,int> Harvest=[], Sales=[], Made=[];  // ↳ Legt Harvest, Sales, Made vom Typ Dictionary<string,int> an
    public int[] Grades=[0,0,0];  // ↳ Initialisiert Grades mit [0,0,0]
    public int Grown, Eggs;  // ↳ Legt Grown, Eggs vom Typ int an
    public List<string> Events=[];  // ↳ Initialisiert Events mit []
    public decimal Gain=>Income.Values.Sum();  // ↳ Gain liefert die Summe für Income.Values
    public decimal Cost=>Expense.Values.Sum();  // ↳ Cost liefert die Summe für Expense.Values
}  // ↳ Ende von Daybook
public sealed class Report  // ↳ Definiert die Klasse Report
{  // ↳ Beginn von Report
    public int Day,Year,Season,Date;  // ↳ Legt Day, Year, Season, Date vom Typ int an
    public decimal Plus,Minus,Profit,Money;  // ↳ Legt Plus, Minus, Profit, Money vom Typ decimal an
    public int Health,Xp,Fame,Used,Capacity;  // ↳ Legt Health, Xp, Fame, Used, Capacity vom Typ int an
    public Daybook Log=new();  // ↳ Initialisiert Log mit eine neue Instanz mit ()
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public decimal? RequestBasis;  // ↳ Bewahrt nur an Tagen mit neuer Anfrage den ungerundeten Eröffnungskurs vor der Güte. Alte Abschlüsse bleiben unverändert.
    public Dictionary<string,decimal> Delta=[];  // ↳ Initialisiert Delta mit []
}  // ↳ Ende von Report
public sealed class Offer  // ↳ Definiert die Klasse Offer
{  // ↳ Beginn von Offer
    public int Id,N;  // ↳ Legt Id, N vom Typ int an
    public decimal Reward;  // ↳ Legt Reward vom Typ decimal an
    public int Until;  // ↳ Legt Until vom Typ int an
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public bool Cents;  // ↳ Legt Cents vom Typ bool an
    public int Grade=-1; // -1 preserves the mixed-quality orders of the desktop client.  // ↳ Initialisiert Grade mit -1
    public string Buyer="", K="";  // ↳ Legt Buyer, K vom Typ string an
}  // ↳ Ende von Offer
public sealed class Region  // ↳ Definiert die Klasse Region
{  // ↳ Beginn von Region
    public uint Seed=96321;  // ↳ Initialisiert Seed mit 96321
    public Dictionary<string,decimal> Wallet=[];  // ↳ Initialisiert Wallet mit []
    public Dictionary<string,int> Last=[], Relations=[];  // ↳ Legt Last, Relations vom Typ Dictionary<string,int> an
    public Offer? Open;  // ↳ Legt Open vom Typ Offer? an
    public List<string> Memory=[], News=[], Trace=[];  // ↳ Legt Memory, News, Trace vom Typ List<string> an
    public int Draws, Deliveries;  // ↳ Legt Draws, Deliveries vom Typ int an
}  // ↳ Ende von Region
public sealed class Farm  // ↳ Definiert die Klasse Farm
{  // ↳ Beginn von Farm
    public int Schema=4, Day, Calendar, Next;  // ↳ Legt Schema, Day, Calendar, Next vom Typ int an
    public decimal Money;  // ↳ Legt Money vom Typ decimal an
    public int Health, Xp, Fame;  // ↳ Legt Health, Xp, Fame vom Typ int an
    public double Minutes, Played;  // ↳ Legt Minutes, Played vom Typ double an
    public uint Rng;  // ↳ Legt Rng vom Typ uint an
    public string Name="", Weather="", Forecast="";  // ↳ Legt Name, Weather, Forecast vom Typ string an
    public Farmer Player=new();  // ↳ Initialisiert Player mit eine neue Instanz mit ()
    public List<Tile> Tiles=[];  // ↳ Initialisiert Tiles mit []
    public Dictionary<string,int> Seeds=[], Items=[], Up=[];  // ↳ Legt Seeds, Items, Up vom Typ Dictionary<string,int> an
    public Dictionary<string,decimal> Stats=[];  // ↳ Initialisiert Stats mit []
    public Dictionary<string,int> Collection=[];  // ↳ Initialisiert Collection mit []
    public Dictionary<string,decimal> Record=[];  // ↳ Initialisiert Record mit []
    public Dictionary<string,int[]> Bag=[], House=[];  // ↳ Legt Bag, House vom Typ Dictionary<string,int[]> an
    public List<Batch> Kitchen=[];  // ↳ Initialisiert Kitchen mit []
    public Hens Chickens=new();  // ↳ Initialisiert Chickens mit eine neue Instanz mit ()
    public Dictionary<string,Quote> Market=[];  // ↳ Initialisiert Market mit []
    public Daybook Log=new();  // ↳ Initialisiert Log mit eine neue Instanz mit ()
    public List<Report> Reports=[];  // ↳ Initialisiert Reports mit []
    public List<Order> Orders=[];  // ↳ Initialisiert Orders mit []
    public List<string> Claimed=[];  // ↳ Initialisiert Claimed mit []
    public List<Change> Undo=[];  // ↳ Initialisiert Undo mit []
    public Rules Options=new();  // ↳ Initialisiert Options mit eine neue Instanz mit ()
    public bool DailySeed;  // ↳ Legt DailySeed vom Typ bool an
    public Region World=new();  // ↳ Initialisiert World mit eine neue Instanz mit ()
    public int Season=>Calendar/Options.Length%4;  // ↳ Season liefert Calendar/Options.Length%4
    public int Year=>Calendar/(4*Options.Length)+1;  // ↳ Year liefert Calendar/(4*Options.Length)+1
    public int Date=>Calendar%Options.Length+1;  // ↳ Date liefert Calendar%Options.Length+1
    public string Stamp=>$"{Data.Book.Seasons[Season]} {Date}  ·  Jahr {Year}";  // ↳ Stamp liefert $"{Data.Book.Seasons[Season]} {Date} ·…
    // Bestand und Suche laufen in jedem Bild der Oberfläche. Schleifen statt LINQ weisen dabei nichts zu.
    public int Used(bool bag){  // ↳ Definiert Used mit Rückgabetyp int
        int n=0;  // ↳ Initialisiert n mit 0
        foreach(var counts in (bag?Bag:House).Values)foreach(int count in counts)n=checked(n+count);  // ↳ Verarbeitet jedes counts aus (bag?Bag:House).Values
        return n;  // ↳ Liefert n
    }  // ↳ Ende von Used
    public const int ExtraBasketSpace=12;  // ↳ Initialisiert ExtraBasketSpace mit 12
    // Zusätzliche Lagerplätze aus Kistenregalen in Schuppen (BP-021.32). Der Hof hält den Wert gleich der Summe der Einbauten.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int RackSpace;  // ↳ Ältere Spielstände ohne Regal schreiben das Feld nicht.
    // Tag, an dem ein laufender Hof zuerst ein Beet abgebaut, Teilflächen vereint, neu eingekauft oder Ware zurückgegeben hat. Ab dann bleibt er laufend (BP-136.09).
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Settled;  // ↳ Fehlt das Feld, ergibt sich der laufende Hof wie bisher aus Beeten, Einkauf und Verkäufen.
    public int Capacity(bool bag)=>bag?24+ExtraBasketSpace*Up["bag"]:60+40*Up["house"]+RackSpace;  // ↳ Korb wie bisher, Haus mit Schuppenfeldern und eingebauten Regalplätzen.
    public int Free(bool bag)=>Capacity(bag)-Used(bag);  // ↳ Free liefert Capacity(bag)-Used(bag)
    public int Amount(string key)=>Bag[key].Sum()+House[key].Sum();  // ↳ Amount liefert Bag[key].Sum()+House[key].Sum()
    public int Stock(string key,int q)=>Bag[key][q]+House[key][q];  // ↳ Stock liefert Bag[key][q]+House[key][q]
    public Tile? Find(int id){  // ↳ Definiert Find mit Rückgabetyp Tile?
        foreach(var t in Tiles)if(t.Id==id)return t;  // ↳ Verarbeitet jedes t aus Tiles
        return null;  // ↳ Liefert null
    }  // ↳ Ende von Find
}  // ↳ Ende von Farm
public readonly record struct Result(bool Ok,string Message)  // ↳ Definiert den Datensatz Result
{  // ↳ Beginn von Result
    public static Result No(string message)=>new(false,message);  // ↳ No liefert eine neue Instanz mit (false,message)
    public static Result Yes(string message)=>new(true,message);  // ↳ Yes liefert eine neue Instanz mit (true,message)
}  // ↳ Ende von Result
