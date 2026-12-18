using Bloom;
using Godot;
namespace Tal;

// Five rows per metre in a single shared byte texture. Each crop instance
// reads its root cell, so a wide leaf never borrows its neighbour's diagnosis.
internal sealed class PlantSignals
{
    const int Size=72,Stride=Size*Size*4;
    static ImageTexture? sheet,members;
    const int Across=7,Rows=6;
    internal const int Block=Across*Rows;
    static int Index(Cell c)=>c.X+36+(c.Z+36)*Size;
    static int Index(Site site)=>site.Form==null?(int)Math.Floor(site.X+36)+(int)Math.Floor(site.Z+36)*Size:Index(site.At);
    byte[]? tissue;
    bool changed;
    static ImageTexture MakeMembers()
    {
        using var image=Image.CreateEmpty(Size*Across,Size*Rows,false,Image.Format.Rgba8);
        image.Fill(new(0,0,0,0));
        return ImageTexture.CreateFromImage(image);
    }
    internal static ImageTexture Members()=>members??=MakeMembers();

    static int Offset(int pos,int i)=>4*((pos%Size)*Across+i%Across+(pos/Size*Rows+i/Across)*Size*Across);
    internal Shoot Probe(Site site,int i)
    {
        int p=Index(site);
        if(site.Form is {} shape)p=Index(shape.Cells[i/Block]);
        int k=Offset(p,i%Block);
        return tissue==null?Shoot.Normal:new(tissue[k],tissue[k+1],tissue[k+2],tissue[k+3]);
    }
    void Transfer(int pos,ReadOnlySpan<byte> shoots)
    {
        if(shoots.Length>Rows*Across*4)throw new ArgumentOutOfRangeException(nameof(shoots));
        tissue??=new byte[Stride*Across*Rows];
        for(int i=0;i<shoots.Length;i+=4*Across){
            var source=shoots.Slice(i,Math.Min(shoots.Length-i,4*Across));
            var dest=tissue.AsSpan(Offset(pos,i/4),source.Length);
            if(source.SequenceEqual(dest))continue;
            source.CopyTo(dest);
            changed=true;
        }
    }
    readonly byte[] values=new byte[Stride*5],wiltGoal=new byte[Size*Size];
    readonly HashSet<int> recovering=[];
    readonly List<int> done=[];
    readonly HashSet<int> current=[];
    int lastTick;
    bool dirty=true;

    public static ImageTexture Sheet()
    {
        if(sheet!=null)return sheet;
        using var image=Image.CreateEmpty(Size,5*Size,false,Image.Format.Rgba8);
        image.Fill(new(0,0,0,0));
        return sheet=ImageTexture.CreateFromImage(image);
    }

    internal int FruitLoss(Site site)=>values[4*Stride+4*(Index(site))];
    internal int Wilt(Site site)=>values[4*(Index(site))];
    // The lean and the storm mark exactly as the leaf shader reads them.
    internal (float X,float Z,float Storm) Lodged(Site site)
    {
        int p=4*(Index(site));
        return ((values[p+Stride+2]-128)/127f,(values[p+Stride+3]-128)/127f,values[p+2*Stride+3]/255f);
    }
    internal void Start()=>current.Clear();
    internal void Sample(Valley v,Tile t,Site site)
    {
        int p=4*(Index(site));
        if((uint)p>=Stride)return;
        current.Add(p);
        var a=v.History(t);
        if(a?.Shoots is {} plants){
            if(site.Form==null)Transfer(p/4,plants);
            else for(int i=0;i<plants.Length;i+=4*Block)
                Transfer(Index(site.Form.Cells[i/(4*Block)]),plants.AsSpan(i,Math.Min(4*Block,plants.Length-i)));
        }
        bool dry=!t.Ready&&!v.Game.Wet(t);
        void Write(int offset,int number){
            byte sample=(byte)Math.Clamp(number,0,255);
            if(values[p+offset]!=sample){values[p+offset]=sample;dirty=true;}
        }
        // A partial dose can ease the wilt even before reaching the crop's threshold.
        int goal=dry?Math.Max(1,Planting.For(t).Water):1;
        int lack=dry?Math.Max(0,goal-v.Game.Moisture(t)):0;
        byte target=(byte)(dry?Math.Clamp(72+320*lack/goal,0,255):0);
        wiltGoal[p/4]=target;
        if(target>=values[p]){
            recovering.Remove(p);
            Write(0,target);
        }else recovering.Add(p);
        Write(1,(a?.Stress??0)*255/100);
        Write(2,(a?.Scar??0)*255/100);
        Write(3,Math.Max(0,100-(a?.Vigor??100))*255/100);
        Write(Stride,(a?.Insects??0)*255/100);
        Write(Stride+1,(a?.Infection??0)*255/100);
        Write(Stride+2,128+(int)(127*(a?.LeanX??0)));
        Write(Stride+3,128+(int)(127*(a?.LeanZ??0)));
        float Impact(Injury mask)=>
            a==null?0:Math.Max((a.Causes&mask)!=0?.59f:0,(a.Scars&mask)!=0?a.Scar*.01f:0);
        Write(Stride*2,(int)(Impact(Injury.Heat|Injury.Salt|Injury.Mineral)*255));
        Write(Stride*2+1,(int)(Impact(Injury.Frost)*255));
        Write(Stride*2+2,Math.Max(0,(a?.MatureDays??0)-t.Definition.Days-1)*24);
        // Separate lasting growth from the transient pose during recovery.
        Write(Stride*3,t.Water?255:0);
        Write(Stride*3+1,255*Math.Min(t.Age,t.Definition.Days)/Math.Max(1,t.Definition.Days));
        Write(Stride*3+2,255*v.Game.Moisture(t)/100);
        Write(Stride*3+3,255*Math.Clamp(t.Soil.N,0,100)/100);
        Write(Stride*2+3,(int)(Impact(Injury.Storm|Injury.Wheel)*255));
        // A fruit set is a visual ratio. Only the core awards harvest units.
        bool truss=t.Crop is "tomato" or "berry";
        int units=truss?Math.Max(1,Planting.For(t).Yield):1;
        Write(Stride*4,truss?255*(units-v.Game.HarvestUnits(t))/units:0);
        Write(Stride*4+1,truss&&a is {SetDays:>0}?(int)(a.Pollination*255/(100L*a.SetDays)):128);
        Write(Stride*4+2,truss?t.Crop=="tomato"?255:128:0);
        Write(Stride*4+3,truss&&t.Ready?255:0);
    }

    readonly HashSet<int> previous=[];
    internal void Finish()
    {
        foreach(int p in previous){
            if(current.Contains(p))continue;
            recovering.Remove(p);
            for(int i=0;i<5;i++)Array.Clear(values,p+i*Stride,4);
            dirty=true;
        }
        previous.Clear();
        previous.UnionWith(current);
    }
    internal void Animate(float clock)
    {
        // Integrate in fixed increments of the pause-aware clock. Slow frames
        // catch up without making the plant recover while the game is paused.
        int tick=(int)MathF.Floor(clock*20);
        int delta=Math.Clamp(tick-lastTick,0,51)*5;
        lastTick=tick;
        if(delta>0&&recovering.Count!=0){
            foreach(int p in recovering){
                int target=wiltGoal[p/4];
                values[p]=(byte)Math.Max(target,values[p]-delta);
                if(values[p]==target)done.Add(p);
            }
            foreach(int p in done)recovering.Remove(p);
            done.Clear();
            dirty=true;
        }
        if(changed){
            using var field=Image.CreateFromData(Size*Across,Size*Rows,false,Image.Format.Rgba8,tissue!);
            Members().Update(field);
            changed=false;
        }
        if(!dirty)return;
        using var encoded=Image.CreateFromData(Size,5*Size,false,Image.Format.Rgba8,values);
        Sheet().Update(encoded);
        dirty=false;
    }
}

public partial class WorldView
{
    readonly PlantSignals signals=new();
}
