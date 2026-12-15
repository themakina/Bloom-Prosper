namespace Tal;

public sealed record DisplayBay(Cell Shelf,Cell Access,string Product,int Run,int Position);

// Append a public parcel to the village street. The original terrain, cadastral grid
// and 5184 serialized coordinates stay unchanged. These are also the renderer's dimensions.
public sealed class MarketHall
{
    internal const int Width=28,Depth=58,Count=Width*Depth;
    public const int Front=43,Back=61,North=-12,South=11;
    public readonly int Turn;
    readonly bool[] free=new bool[Count];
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
    public DisplayBay? Bay(Cell c)=>bays.GetValueOrDefault(c);
    public DisplayBay Bay(string key)=>products[key];
    static Cell Rotate(Cell c,int n){
        for(int i=0;i<n;++i)c=new(-1-c.Z,c.X);
        return c;
    }
    public Cell Local(Cell p)=>Rotate(p,(4-Turn)%4);
    public Cell World(int x,int z)=>Rotate(new(x,z),Turn);
    public bool Contains(Cell p)=>Local(p) is {X:>=36 and <64,Z:>=-44 and <14};
    public bool Indoors(Cell p)=>Local(p) is {X:>=Front and <=Back,Z:>=-44 and <=South};
    internal int Index(Cell p){
        var c=Local(p);
        return (c.Z+44)*Width+c.X-36;
    }
    internal Cell At(int slot)=>World(slot%Width+36,slot/Width-44);
    internal bool Free(Cell p)=>Contains(p)&&free[Index(p)];
    internal MarketHall(int turn){
        Turn=turn;
        var goods=Valley.RangeGoods.Values.OrderBy(p=>p.Kind).ThenBy(p=>p.Key,StringComparer.Ordinal).ToArray();
        int inside=goods.Count(p=>p.Kind<=SupplyKind.Werkzeuge);
        if(inside>40||goods.Length-inside>120)throw new InvalidDataException("Weitere Regalreihe für das Sortiment einplanen.");
        for(int i=0;i<goods.Length;i++){
            int run=i/5,pos=i%5,x=47+7*(run%2)+pos,z=-9+(run/2)*4;
            if(i>=inside){
                int outside=i-inside;run=8+outside/6;pos=outside%6;x=46+8*(run%2)+pos;z=-15-outside/12*3;
            }
            var bay=new DisplayBay(World(x,z),World(x,z+1),goods[i].Key,run,pos);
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