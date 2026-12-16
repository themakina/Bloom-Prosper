using Bloom;
using static Bloom.Result;
namespace Tal;

// One shared value per metre corner. The two triangles in a square share the
// NW–SE diagonal. Interior vertices have an integrated weight of exactly 1 m².
public sealed class Relief
{
    const int H = Cell.Half, N = Cell.Side + 1;
    public const int Limit = 24, Grade = 3;
    public sbyte[] Nodes = new sbyte[N * N];
    public int Imported; // tenths of a cubic metre
    public int Stock() => Imported - Nodes.Sum(h => (int)h);
    static int Index(int x,int z) => x + H + (z + H) * N;
    public int At(int x,int z) => Nodes[Index(x,z)];
    internal void Set(int x,int z,int dm) => Nodes[Index(x,z)] = checked((sbyte)dm);

    public double Sample(double x,double z)
    {
        if(x<=-H || x>=H || z<=-H || z>=H)return 0;
        int i=(int)Math.Floor(x), j=(int)Math.Floor(z);
        double u=x-i,v=z-j;
        return .1*((1-Math.Max(u,v))*At(i,j)+Math.Max(u-v,0)*At(i+1,j)
            +Math.Max(v-u,0)*At(i,j+1)+Math.Min(u,v)*At(i+1,j+1));
    }

    public bool Flat(Site site)
    {
        if(site.Kind=="path")return true;
        int h=At(site.At.X,site.At.Z);
        if(site.Angled){
            foreach(var p in site.Cells())
                if(!p.Inside||At(p.X,p.Z)!=h||At(p.X+1,p.Z)!=h||At(p.X,p.Z+1)!=h||At(p.X+1,p.Z+1)!=h)return false;
            return true;
        }
        for(int z=site.At.Z;z<=site.At.Z+site.D;z++)
            for(int x=site.At.X;x<=site.At.X+site.W;x++)
                if(At(x,z)!=h)return false;
        return true;
    }

    internal bool Valid(Valley v,int nativeEnd)
    {
        if(Nodes==null||Nodes.Length!=N*N||Imported is <0 or >200000000||Imported%5!=0||Stock()<0)return false;
        for(int z=-H;z<=H;z++)for(int x=-H;x<=H;x++){
            int h=At(x,z);
            if(Math.Abs(h)>Limit||x<H&&Math.Abs(h-At(x+1,z))>Grade||z<H&&Math.Abs(h-At(x,z+1))>Grade)return false;
            if(h==0)continue;
            for(int i=x-1;i<=x;i++)for(int j=z-1;j<=z;j++)
                if(v.Land(new(i,j))?.Owner!=0)return false;
        }
        foreach(var b in v.S.Sites){
            if(!Flat(b))return false;
            if(b.Id<nativeEnd && b.Cells().Concat(b.Entrance?[b.Door]:Array.Empty<Cell>())
                .Any(c=>At(c.X,c.Z)!=0||At(c.X+1,c.Z)!=0||At(c.X,c.Z+1)!=0||At(c.X+1,c.Z+1)!=0))return false;
        }
        return true;
    }
}

public sealed record EarthPlan(string Mode,Cell A,Cell B,int Step=2)
{
    [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)]
    public int Radius {get;init;}
    [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)]
    public int Target {get;init;}
}
public sealed record EarthDraft(string Message,Relief? Shape=null,int Fill=0,int Cut=0,int Supply=0,Cell[]? Affected=null)
{
    public bool Ok => Shape!=null;
    public decimal Price => Supply/5m*2m;
    public int Seconds => 1+(Fill+Cut+4)/5;
}

public sealed partial class Valley
{
    public double Elevation(double x,double z) => S.Terrain?.Sample(x,z)??0;
    bool Level(Site site) => S.Terrain?.Flat(site)??true;
    public static double Length(TaskOrder j)=>j.Tool switch{
        "mow" when j.Cut!=0=>.64+.295*System.Numerics.BitOperations.PopCount((uint)j.Cut),
        "take_pack" or "give_back"=>.6+.14*j.Units,
        "mount" or "unbolt"=>AssemblySeconds(j),
        "switch_site"=>SwitchDuration(j.K),
        "collect_goods" or "receive_goods"=>Handling(j.Units,j.Tool=="collect_goods"),
        "earth"=>j.Units,"fish_catch"=>CastTime(j),"sow"=>Duration(j.Tool)*(1+.25*j.Density),
        _=>Duration(j.Tool)
    };
    public EarthDraft Survey(EarthPlan plan)
    {
        var (mode,a,b,step)=plan;
        if(!a.Inside||!b.Inside||step is <1 or >8||plan.Radius is <0 or >5||plan.Target is <-24 or >24||
            mode is not ("raise" or "lower" or "level" or "smooth" or "reset" or "target"))return new("Ungültige Geländewahl.");
        if(!Map.Free(a)||!Map.Connected(Home.Door,[a]))return new("Wähle einen erreichbaren Anfangspunkt.");
        int left=Math.Min(a.X,b.X),top=Math.Min(a.Z,b.Z),right=Math.Max(a.X,b.X)+1,end=Math.Max(a.Z,b.Z)+1;
        HashSet<Cell> work=[],corners=[];
        if(plan.Radius==0){
            for(int z=top;z<end;z++)for(int x=left;x<right;x++)work.Add(new(x,z));
        }else{
            int r=plan.Radius;
            foreach(var centre in Shapes.Trail([a,b]))
                for(int dz=-r;dz<=r;dz++)for(int dx=-r;dx<=r;dx++)
                    if(dx*dx+dz*dz<=r*r)work.Add(centre.Offset(dx,dz));
        }
        HashSet<Cell> blocked=[];
        foreach(var site in S.Sites){
            blocked.UnionWith(site.Cells());
            if(site.Entrance)blocked.Add(site.Door);
        }
        foreach(var c in work){
            int x=c.X,z=c.Z;
            corners.Add(c);corners.Add(c.Offset(1,0));corners.Add(c.Offset(0,1));corners.Add(c.Offset(1,1));
            if(Land(c)?.Owner!=0)return new("Wähle nur eigenes Land.");
            if(blocked.Contains(new(x,z)))return new("Hindernis im Arbeitsbereich. Halte auch Zugänge frei.");
        }
        Relief before=S.Terrain??new();
        Relief after=new(){Nodes=(sbyte[])before.Nodes.Clone(),Imported=before.Imported};
        int target=(int)Math.Round(before.Sample(a.X+.5,a.Z+.5)*10,MidpointRounding.AwayFromZero);
        Queue<Cell> pending=new();
        foreach(var corner in corners){
            int x=corner.X,z=corner.Z;
            int h=before.At(x,z);
            int next=mode switch{
                "raise"=>h+step,"lower"=>h-step,"level"=>target,"target"=>plan.Target,"reset"=>0,
                _=>(int)Math.Round((2*h+before.At(Math.Max(-36,x-1),z)+before.At(Math.Min(36,x+1),z)
                    +before.At(x,Math.Max(-36,z-1))+before.At(x,Math.Min(36,z+1)))/6.0)
            };
            if(Math.Abs(next)>Relief.Limit)return new("Maximale Geländehöhe ±2,4 m erreicht.");
            if(next!=h){after.Set(x,z,next);pending.Enqueue(new(x,z));}
        }
        if(pending.Count==0)return new("Das Gelände hat hier bereits die gewünschte Form.");

        // Extend just enough to form a walkable bank. No clipping against other
        // plots, walls or the outer rim. A conflict rejects the entire proposal.
        ReadOnlySpan<(int x,int z)> sides=[(0,-1),(-1,0),(1,0),(0,1)];
        while(pending.TryDequeue(out var p)){
            if(Math.Abs(p.X)>=Cell.Half||Math.Abs(p.Z)>=Cell.Half)return new("Mehr Abstand zum Kartenrand lassen.");
            int h=after.At(p.X,p.Z);
            foreach(var (dx,dz) in sides){
                int x=p.X+dx,z=p.Z+dz,old=after.At(x,z);
                int next=Math.Clamp(old,h-Relief.Grade,h+Relief.Grade);
                if(next==old)continue;
                if(corners.Contains(new(x,z)))return new("Hang zu steil. Wähle eine kleinere Stufe.");
                after.Set(x,z,next);pending.Enqueue(new(x,z));
            }
        }
        int fill=0,cut=0;
        HashSet<Cell> touched=[];
        for(int z=-Cell.Half+1;z<Cell.Half;z++)for(int x=-Cell.Half+1;x<Cell.Half;x++){
            int diff=after.At(x,z)-before.At(x,z);
            if(diff==0)continue;
            fill+=Math.Max(0,diff);cut+=Math.Max(0,-diff);
            for(int i=x-1;i<=x;i++)for(int j=z-1;j<=z;j++){
                Cell c=new(i,j);
                if(!touched.Add(c))continue;
                if(Land(c)?.Owner!=0)return new("Die Böschung reicht auf fremdes Land.");
                if(blocked.Contains(c))return new("Mehr Abstand zu Objekten, Wegen und Eingängen lassen.");
            }
        }
        int supply=(Math.Max(0,fill-cut-before.Stock())+4)/5*5;
        if(after.Imported>200000000-supply)return new("Zu viel Erde im Lager.");
        after.Imported+=supply;
        return new("Böschung eingerechnet",after,fill,cut,supply,touched.OrderBy(c=>c.Index).ToArray());
    }

    public Result OrderEarth(EarthPlan plan)
    {
        if(Busy)return No("Schließe zuerst die laufenden Arbeiten ab.");
        var draft=Survey(plan);
        if(!draft.Ok)return No(draft.Message);
        if(F.Money<draft.Price)return No($"Erde für {Euro.Show(draft.Price)} nötig. Trage zuerst an anderer Stelle Boden ab.");
        S.Earth=plan;
        Player.Jobs.Add(new("earth",plan.A,Units:draft.Seconds));
        return Yes("Erdarbeiten eingeplant. Abbruch bis zum Abschluss kostenlos.");
    }

    Result FinishEarth(TaskOrder job)
    {
        var plan=S.Earth;S.Earth=null;
        if(plan==null)return No("Kein Geländeauftrag vorhanden.");
        var draft=Survey(plan);
        if(!draft.Ok||job.Units!=draft.Seconds)return No("Grundstück verändert. Plane die Fläche neu.");
        if(F.Money<draft.Price)return No("Geld für Erde fehlt. Das Gelände blieb unverändert.");
        Pay("Gartenerde",draft.Price);
        S.Terrain=draft.Shape;
        Rebuild();
        return Yes($"Gelände fertig  ·  Erde übrig {Measures.Show(S.Terrain!.Stock()/10m,Unit.CubicMetre)}  ·  {Euro.Show(draft.Price)}");
    }

    internal bool ValidEarth(int nativeEnd)
    {
        if(S.Terrain!=null&&!S.Terrain.Valid(this,nativeEnd))return false;
        if(S.Earth==null)return S.People.All(a=>a.Jobs.All(j=>j.Tool!="earth"));
        var draft=Survey(S.Earth);
        return draft.Ok&&Player.Jobs.Count==1&&Player.Jobs[0]==new TaskOrder("earth",S.Earth.A,Units:draft.Seconds)
            &&Helper.Jobs.Count==0;
    }
}
