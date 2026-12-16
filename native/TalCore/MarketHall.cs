namespace Tal;

public sealed record DisplayBay(Cell Shelf,Cell Access,string Product,int Run,int Position);

// Append a public parcel to the village street. The original terrain, cadastral grid
// and 5184 serialized coordinates stay unchanged. These are also the renderer's dimensions.
public sealed class MarketHall
{
    internal const int Width=28;
    public int LimitZ {get;}
    public int OutsideRows=>(-14-LimitZ)/3;
    internal int Count=>Width*(14-LimitZ);
    public static int DistrictLimit=>layout.Value.Limit;
    static readonly Lazy<(string[] Items,int Limit)> layout=new(()=>Arrange(Valley.RangeGoods.Values));
    public const int Front=43,Back=61,North=-12,South=11;
    public readonly int Turn;
    readonly bool[] free;
    readonly Dictionary<Cell,DisplayBay> bays=[];
    readonly Dictionary<string,DisplayBay> products=[];
    public IReadOnlyCollection<DisplayBay> Bays=>bays.Values;
    public Cell Door=>World(Front,1);
    public Cell Entrance=>World(Front+1,1);
    public Cell Dock=>World(Front-1,9);
    public Cell Checkout=>World(46,4);
    public Cell Counter=>World(45,4);
    public Cell Carts=>World(44,-1);
    public Cell Service=>World(45,-1);
    // The floor marks lead south from the till. Later places follow the back partition.
    public const int TillPlaces=5;
    public Cell Queue(int place)=>place switch{0=>Checkout,1=>World(46,5),2=>World(46,6),_=>World(44+place,6)};
    public DisplayBay? Bay(Cell c)=>bays.GetValueOrDefault(c);
    public DisplayBay Bay(string key)=>products[key];
    static Cell Rotate(Cell c,int n){
        for(int i=0;i<n;++i)c=new(-1-c.Z,c.X);
        return c;
    }
    public Cell Local(Cell p)=>Rotate(p,(4-Turn)%4);
    public Cell World(int x,int z)=>Rotate(new(x,z),Turn);
    public bool Contains(Cell p){
        var (x,z)=Local(p);
        return x>=36&&x<64&&z>=LimitZ&&z<14;
    }
    public bool Indoors(Cell p){
        var (x,z)=Local(p);
        return x>=Front&&x<=Back&&z>=LimitZ&&z<=South;
    }
    internal int Index(Cell p){
        var c=Local(p);
        return (c.Z-LimitZ)*Width+c.X-36;
    }
    internal Cell At(int slot)=>World(slot%Width+36,slot/Width+LimitZ);
    internal bool Free(Cell p)=>Contains(p)&&free[Index(p)];

    // The shipped coordinates are part of saved routes. Extend behind the
    // existing rows even if a new key would sort before a historic seed bag.
    static (string[] Items,int Limit) Arrange(IEnumerable<SupplyItem> goods){
        using var file=typeof(MarketHall).Assembly.GetManifestResourceStream("Regalplan.psv")!;
        using var reader=new StreamReader(file);
        var remaining=goods.ToDictionary(p=>p.Key,StringComparer.Ordinal);
        var slots=new List<string>();
        while(reader.ReadLine() is {} row)
            foreach(var key in row.Split('|')){
                if(!remaining.Remove(key))throw new InvalidDataException("Regal ohne Ware: "+key);
                slots.Add(key);
            }
        slots.AddRange(remaining.Values.OrderBy(p=>p.Kind).ThenBy(p=>p.Key,StringComparer.Ordinal).Select(p=>p.Key));
        int limit=Math.Min(-44,-17-3*((slots.Count-41)/12));
        return (slots.ToArray(),limit);
    }
    internal MarketHall(int turn):this(turn,layout.Value){}
    internal MarketHall(int turn,IEnumerable<SupplyItem> goods):this(turn,Arrange(goods)){}
    MarketHall(int turn,(string[] Items,int Limit) plan){
        Turn=turn;
        LimitZ=plan.Limit;
        free=new bool[Count];
        for(int i=0;i<plan.Items.Length;i++){
            int run=i/5,pos=i%5,x=47+7*(run%2)+pos,z=-9+(run/2)*4;
            if(i>=40){
                int outside=i-40;run=8+outside/6;pos=outside%6;x=46+8*(run%2)+pos;z=-15-outside/12*3;
            }
            var bay=new DisplayBay(World(x,z),World(x,z+1),plan.Items[i],run,pos);
            bays.Add(bay.Shelf,bay);products.Add(bay.Product,bay);
        }
        for(int i=0;i<Count;i++){
            var p=At(i);var (x,z)=Local(p);
            bool forecourt=x<Front&&(x>36||z is 1 or 2);
            bool hall=x>Front&&x<Back&&z>North&&z<7;
            bool doorway=x==Front&&z is 1 or 2||z==North&&x is 52 or 53;
            if(z<North){forecourt=false;hall=x>Front&&x<Back;}
            free[i]=(forecourt||hall||doorway)&&p!=Carts&&p!=Counter&&p!=World(45,5)&&!bays.ContainsKey(p);
        }
    }
}

public sealed partial class Valley
{
    public MarketHall Hall {get;}
}
