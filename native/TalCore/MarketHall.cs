namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public sealed record DisplayBay(Cell Shelf,Cell Access,string Product,int Run,int Position);  // ↳ Definiert den Datensatz DisplayBay

// Append a public parcel to the village street. The original terrain, cadastral grid
// and 5184 serialized coordinates stay unchanged. These are also the renderer's dimensions.
public sealed class MarketHall  // ↳ Definiert die Klasse MarketHall
{  // ↳ Beginn von MarketHall
    internal const int Width=28;  // ↳ Initialisiert Width mit 28
    public int LimitZ {get;}  // ↳ Definiert die Eigenschaft LimitZ vom Typ int
    public int OutsideRows=>(-14-LimitZ)/3;  // ↳ OutsideRows liefert (-14-LimitZ)/3
    internal int Count=>Width*(14-LimitZ);  // ↳ Count liefert Width*(14-LimitZ)
    public static int DistrictLimit=>layout.Value.Limit;  // ↳ DistrictLimit liefert layout.Value.Limit
    static readonly Lazy<(string[] Items,int Limit)> layout=new(()=>Arrange(Valley.RangeGoods.Values));  // ↳ Initialisiert layout mit eine neue Instanz mit (()=>Arrange(Valley.RangeGoods.Values))
    public const int Front=43,Back=61,North=-12,South=11;  // ↳ Legt Front, Back, North, South vom Typ int an
    public readonly int Turn;  // ↳ Legt Turn vom Typ int an
    public int Shift {get;}  // ↳ Verschiebt Fachmarkt und Wohnviertel entlang der örtlichen Südachse vor der Drehung.
    readonly bool[] free;  // ↳ Legt free vom Typ bool[] an
    readonly Dictionary<Cell,DisplayBay> bays=[];  // ↳ Initialisiert bays mit []
    readonly Dictionary<string,DisplayBay> products=[];  // ↳ Initialisiert products mit []
    public IReadOnlyCollection<DisplayBay> Bays=>bays.Values;  // ↳ Bays liefert bays.Values
    public Cell Door=>World(Front,1);  // ↳ Door liefert World(Front,1)
    public Cell Entrance=>World(Front+1,1);  // ↳ Entrance liefert World(Front+1,1)
    public Cell Dock=>World(Front-1,9);  // ↳ Dock liefert World(Front-1,9)
    public Cell Checkout=>World(46,4);  // ↳ Checkout liefert World(46,4)
    public Cell Counter=>World(45,4);  // ↳ Counter liefert World(45,4)
    public Cell Carts=>World(44,-1);  // ↳ Carts liefert World(44,-1)
    public Cell Service=>World(45,-1);  // ↳ Service liefert World(45,-1)
    // The floor marks lead south from the till. Later places follow the back partition.
    public const int TillPlaces=5;  // ↳ Initialisiert TillPlaces mit 5
    public Cell Queue(int place)=>place switch{0=>Checkout,1=>World(46,5),2=>World(46,6),_=>World(44+place,6)};  // ↳ Queue liefert den passenden Fall für place
    public DisplayBay? Bay(Cell c)=>bays.GetValueOrDefault(c);  // ↳ Bay liefert bays.GetValueOrDefault(c)
    public DisplayBay Bay(string key)=>products[key];  // ↳ Bay liefert products[key]
    static Cell Rotate(Cell c,int n){  // ↳ Definiert Rotate mit Rückgabetyp Cell
        for(int i=0;i<n;++i)c=new(-1-c.Z,c.X);  // ↳ Wiederholt den Schritt, solange i<n
        return c;  // ↳ Liefert c
    }  // ↳ Ende von Rotate
    public Cell Local(Cell p)=>Rotate(p,(4-Turn)%4).Offset(0,-Shift);  // ↳ Nimmt zuerst die Dorfrotation und dann den Versatz zurück.
    public Cell World(int x,int z)=>Rotate(new(x,z+Shift),Turn);  // ↳ Verwendet dieselbe Lage für Türen, Regalzugänge und Häuser im Quartier.
    public bool Contains(Cell p){  // ↳ Definiert Contains mit Rückgabetyp bool
        var (x,z)=Local(p);  // ↳ Setzt var (x,z) auf Local(p)
        return x>=36&&x<64&&z>=LimitZ&&z<14;  // ↳ Liefert x>=36&&x<64&&z>=LimitZ&&z<14
    }  // ↳ Ende von Contains
    public bool Indoors(Cell p){  // ↳ Definiert Indoors mit Rückgabetyp bool
        var (x,z)=Local(p);  // ↳ Setzt var (x,z) auf Local(p)
        return x>=Front&&x<=Back&&z>=LimitZ&&z<=South;  // ↳ Liefert x>=Front&&x<=Back&&z>=LimitZ&&z<=South
    }  // ↳ Ende von Indoors
    internal int Index(Cell p){  // ↳ Definiert Index mit Rückgabetyp int
        var c=Local(p);  // ↳ Initialisiert c mit Local(p)
        return (c.Z-LimitZ)*Width+c.X-36;  // ↳ Liefert (c.Z-LimitZ)*Width+c.X-36
    }  // ↳ Ende von Index
    internal Cell At(int slot)=>World(slot%Width+36,slot/Width+LimitZ);  // ↳ At liefert World(slot%Width+36,slot/Width+LimitZ)
    internal bool Free(Cell p)=>Contains(p)&&free[Index(p)];  // ↳ Free liefert Contains(p)&&free[Index(p)]

    // Die ersten 187 Waren belegen die bisherigen Regalorte. Hinter dem Granatapfel
    // bleiben neun Plätze für gespeicherte Wege frei. Neue Ware beginnt eine Reihe weiter.
    const int OriginalItems=187;  // ↳ Bewahrt die Grenze des bisherigen Regalplans in allen vier Ausrichtungen.
    const int FirstExtension=189;  // ↳ Auch die zehn freien Plätze neben Brause und Baumsäge gehören zu alten Laufwegen.
    static int ShelfSlot(int index)=>index<OriginalItems?index:index<FirstExtension?index+9:index+19;  // ↳ Überspringt nur die bisher begehbaren Plätze der angefangenen Reihe.
    static (string[] Items,int Limit) Arrange(IEnumerable<SupplyItem> goods){  // ↳ Definiert Arrange mit Rückgabetyp (string[] Items,int Limit)
        using var file=typeof(MarketHall).Assembly.GetManifestResourceStream("Regalplan.psv")!;  // ↳ Initialisiert file mit typeof(MarketHall).Assembly…
        using var reader=new StreamReader(file);  // ↳ Initialisiert reader mit ein neues Objekt vom Typ StreamReader
        var remaining=goods.ToDictionary(p=>p.Key,StringComparer.Ordinal);  // ↳ Initialisiert remaining mit goods.ToDictionary(p=>p.Key,StringComparer…
        var slots=new List<string>();  // ↳ Initialisiert slots mit ein neues Objekt vom Typ List<string>
        while(reader.ReadLine() is {} row)  // ↳ Wiederholt den Block, solange reader.ReadLine() is {} row
            foreach(var key in row.Split('|')){  // ↳ Verarbeitet jedes key aus row.Split('|')
                if(!remaining.Remove(key))throw new InvalidDataException("Regal ohne Ware: "+key);  // ↳ Lehnt die Eingabe mit InvalidDataException ab, falls !remaining.Remove(key)
                slots.Add(key);  // ↳ Ergänzt key in slots
            }  // ↳ Ende von Schleife über row.Split('|')
        slots.AddRange(remaining.Values.OrderBy(p=>p.Kind).ThenBy(p=>p.Key,StringComparer.Ordinal).Select(p=>p.Key));  // ↳ Ruft slots.AddRange auf
        int limit=Math.Min(-44,-17-3*((ShelfSlot(slots.Count-1)-40)/12));  // ↳ Richtet die Hallentiefe nach der letzten belegten Regalreihe aus.
        return (slots.ToArray(),limit);  // ↳ Liefert (slots.ToArray(),limit)
    }  // ↳ Ende von Arrange
    internal MarketHall(int turn,int shift=0):this(turn,layout.Value,shift){}  // ↳ Bestehende Grundrissproben verwenden weiter die Mittellage.
    internal MarketHall(int turn,IEnumerable<SupplyItem> goods,int shift=0):this(turn,Arrange(goods),shift){}  // ↳ Auch erweiterte Sortimente behalten den gewählten Standort.
    MarketHall(int turn,(string[] Items,int Limit) plan,int shift){  // ↳ Legt alle Zugänge relativ zum ausgewählten Standort an.
        if(shift is not (-8 or -4 or 0 or 4 or 8))throw new ArgumentOutOfRangeException(nameof(shift));  // ↳ Jede erlaubte Lage erreicht die beiden festen Anschlusszellen der Straße.
        Shift=shift;  // ↳ Setzt die Position vor der Erzeugung der Regale und der Wegmaske.
        Turn=turn;  // ↳ Setzt Turn auf turn
        LimitZ=plan.Limit;  // ↳ Setzt LimitZ auf plan.Limit
        free=new bool[Count];  // ↳ Setzt free auf new bool[Count]
        for(int i=0;i<plan.Items.Length;i++){  // ↳ Wiederholt den Schritt, solange i<plan.Items.Length
            int run=i/5,pos=i%5,x=47+7*(run%2)+pos,z=-9+(run/2)*4;  // ↳ Legt run, pos, x, z vom Typ int an
            if(i>=40){  // ↳ Führt den Zweig aus, wenn i>=40
                int outside=ShelfSlot(i)-40;  // ↳ Zählt hinter der alten Halle nur die räumlich verfügbaren Regalorte.
                run=8+outside/6;pos=outside%6;  // ↳ Ordnet sechs Fächer einem Gang zu.
                x=46+8*(run%2)+pos;z=-15-outside/12*3;  // ↳ Platziert je zwei Regale nebeneinander mit drei Feldern Abstand zur nächsten Reihe.
                if(i>=FirstExtension)run--;  // ↳ Lässt den freien Gang gegenüber der Baumsäge bei der Zählung aus.
                if(i>=OriginalItems)run--;  // ↳ Nummeriert die sichtbaren Gänge ohne den freigehaltenen leeren Gang.
            }  // ↳ Ende von Bedingung i>=40
            var bay=new DisplayBay(World(x,z),World(x,z+1),plan.Items[i],run,pos);  // ↳ Initialisiert bay mit ein neues Objekt vom Typ DisplayBay
            bays.Add(bay.Shelf,bay);products.Add(bay.Product,bay);  // ↳ Ergänzt bay.Shelf in bays
        }  // ↳ Ende von Zählschleife
        for(int i=0;i<Count;i++){  // ↳ Wiederholt den Schritt, solange i<Count
            var p=At(i);var (x,z)=Local(p);  // ↳ Initialisiert p mit At(i)
            bool forecourt=x<Front&&(x>36||z+Shift is 1 or 2);  // ↳ Nur die beiden festen Straßenanschlüsse öffnen die Kartenkante zum durchgehenden Vorplatz.
            bool hall=x>Front&&x<Back&&z>North&&z<7;  // ↳ Initialisiert hall mit x>Front&&x<Back&&z>North&&z<7
            bool doorway=x==Front&&z is 1 or 2||z==North&&x is 52 or 53;  // ↳ Initialisiert doorway mit x==Front&&z is 1 or 2||z==North&&x is 52…
            if(z<North){forecourt=false;hall=x>Front&&x<Back;}  // ↳ Führt den Zweig aus, wenn z<North
            free[i]=(forecourt||hall||doorway)&&p!=Carts&&p!=Counter&&p!=World(45,5)&&!bays.ContainsKey(p);  // ↳ Setzt free[i] auf (forecourt||hall||doorway)&&p!=Carts&&p!…
        }  // ↳ Ende von Zählschleife
    }  // ↳ Ende von MarketHall
}  // ↳ Ende von MarketHall

public sealed partial class Valley  // ↳ Definiert die Klasse Valley
{  // ↳ Beginn von Valley
    public MarketHall Hall {get;}  // ↳ Definiert die Eigenschaft Hall vom Typ MarketHall
}  // ↳ Ende von Valley
