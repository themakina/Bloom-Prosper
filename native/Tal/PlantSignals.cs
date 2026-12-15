using Bloom;
using Godot;
namespace Tal;

// Three rows per metre in a single shared byte texture. Each crop instance
// reads its root cell, so a wide leaf never borrows its neighbour's diagnosis.
internal sealed class PlantSignals
{
    const int Size=72,Stride=Size*Size*4;
    static ImageTexture? sheet;
    readonly byte[] values=new byte[Stride*3];
    readonly HashSet<int> recovering=[];
    readonly List<int> done=[];
    readonly HashSet<int> current=[];
    float next;
    bool dirty=true;

    public static ImageTexture Sheet()
    {
        if(sheet!=null)return sheet;
        using var image=Image.CreateEmpty(Size,3*Size,false,Image.Format.Rgba8);
        image.Fill(new(0,0,0,0));
        return sheet=ImageTexture.CreateFromImage(image);
    }

    internal int Wilt(Site site)=>values[4*((int)Math.Floor(site.X+36)+(int)Math.Floor(site.Z+36)*Size)];
    internal void Start()=>current.Clear();
    internal void Sample(Valley v,Tile t,Site site)
    {
        int p=4*((int)Math.Floor(site.X+36)+(int)Math.Floor(site.Z+36)*Size);
        if((uint)p>=Stride)return;
        current.Add(p);
        var a=v.History(t);
        bool dry=!t.Ready&&!v.Game.Wet(t);
        void Write(int offset,int number){
            byte sample=(byte)Math.Clamp(number,0,255);
            if(values[p+offset]!=sample){values[p+offset]=sample;dirty=true;}
        }
        if(dry){
            recovering.Remove(p);
            Write(0,255);
        }else if(values[p]!=0)recovering.Add(p);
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
        Write(Stride*2+3,(int)(Impact(Injury.Storm|Injury.Wheel)*255));
    }

    readonly HashSet<int> previous=[];
    internal void Finish()
    {
        foreach(int p in previous){
            if(current.Contains(p))continue;
            recovering.Remove(p);
            for(int i=0;i<3;i++)Array.Clear(values,p+i*Stride,4);
            dirty=true;
        }
        previous.Clear();
        previous.UnionWith(current);
    }
    internal void Animate(float clock)
    {
        if(clock>=next&&recovering.Count!=0){
            foreach(int p in recovering){
                values[p]=(byte)Math.Max(0,values[p]-10);
                if(values[p]==0)done.Add(p);
            }
            foreach(int p in done)recovering.Remove(p);
            done.Clear();
            dirty=true;
            next=clock+.085f;
        }
        if(!dirty)return;
        using var encoded=Image.CreateFromData(Size,3*Size,false,Image.Format.Rgba8,values);
        Sheet().Update(encoded);
        dirty=false;
    }
}

public partial class WorldView
{
    readonly PlantSignals signals=new();
}
