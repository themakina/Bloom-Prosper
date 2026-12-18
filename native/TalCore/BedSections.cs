using System.Numerics;
using System.Text.Json.Serialization;
using Bloom;
using static Bloom.Result;
namespace Tal;

public sealed record BedSlice(int Parent,int Left,int Top,int Right,int Bottom)
{
    [JsonIgnore] public bool Valid=>Parent>0&&Left>=-Cell.Half&&Top>=-Cell.Half&&Right<=Cell.Half&&Bottom<=Cell.Half&&Left<Right&&Top<Bottom;
    internal Vector2[] Clip(Vector2[] rim){
        // Sutherland-Hodgman. Keep edges on the cut, omit repeated corner points.
        void Side(bool horizontal,float limit,bool greater){
            if(rim.Length==0)return;
            var result=new List<Vector2>();
            float Coord(Vector2 p)=>horizontal?p.Y:p.X;
            bool Inside(Vector2 p)=>greater?Coord(p)>=limit:Coord(p)<=limit;
            void Add(Vector2 p){
                if(result.Count==0||Vector2.DistanceSquared(result[^1],p)>1e-10f)result.Add(p);
            }
            var prev=rim[^1];
            foreach(var next in rim){
                if(Inside(prev)!=Inside(next)){
                    var hit=Vector2.Lerp(prev,next,(limit-Coord(prev))/(Coord(next)-Coord(prev)));
                    Add(horizontal?new(hit.X,limit):new(limit,hit.Y));
                }
                if(Inside(next))Add(next);
                prev=next;
            }
            if(result.Count>1&&Vector2.DistanceSquared(result[0],result[^1])<1e-10f)result.RemoveAt(result.Count-1);
            rim=result.ToArray();
        }
        Side(false,Left,true);Side(false,Right,false);Side(true,Top,true);Side(true,Bottom,false);
        return rim;
    }
}

public sealed partial class BedOutline
{
    static double Surface(Vector2[] rim){
        double twice=0;
        for(int i=0;i<rim.Length;i++){
            var a=rim[i];var b=rim[(i+1)%rim.Length];
            twice+=(double)a.X*b.Y-(double)a.Y*b.X;
        }
        return Math.Abs(twice)*.5;
    }
    bool CoversSegment(Vector2 a,Vector2 b){
        var mid=(a+b)*.5f;
        if(DistanceToRim(mid.X,mid.Y)<.0001f)return true;
        if(!Contains(mid.X,mid.Y))return false;
        // A new internal edge is horizontal or vertical. A crossing with
        // the original rim would join two islands with a zero-width bridge.
        bool x=a.X==b.X;
        float Along(Vector2 p)=>x?p.Y:p.X;
        float Perp(Vector2 p)=>x?p.X:p.Y;
        float lo=Math.Min(Along(a),Along(b)),hi=Math.Max(Along(a),Along(b));
        for(int i=0;i<Rim.Count;i++){
            var u=Rim[i];var v=Rim[(i+1)%Rim.Count];
            if(Perp(u)==Perp(v))continue;
            float t=(Perp(a)-Perp(u))/(Perp(v)-Perp(u));
            if(t<0||t>1)continue;
            float cut=Along(Vector2.Lerp(u,v,t));
            if(cut>lo+.0001f&&cut<hi-.0001f)return false;
        }
        return true;
    }
    public bool OutsideEdge(int index){
        if(Outer==null)return true;
        var mid=(Rim[index]+Rim[(index+1)%Rim.Count])*.5f;
        return Outer.DistanceToRim(mid.X,mid.Y)<.0001f;
    }
    public BedOutline[] Divide(int parent,bool horizontal,int offset){
        int left=Cells.Min(c=>c.X),top=Cells.Min(c=>c.Z);
        var all=Slice??new(parent,left,top,Cells.Max(c=>c.X)+1,Cells.Max(c=>c.Z)+1);
        int x=left+offset,z=top+offset;
        var one=horizontal?all with{Bottom=z}:all with{Right=x};
        var two=horizontal?all with{Top=z}:all with{Left=x};
        if(!one.Valid||!two.Valid||offset<=0||offset>=(horizontal?Depth:Width))return [];
        var a=new BedOutline(Style,points,Turn,one);
        var b=new BedOutline(Style,points,Turn,two);
        if(a.Problem!=""||b.Problem!=""||Math.Abs(a.Area+b.Area-Area)>.0001||
            !Cells.ToHashSet().SetEquals(a.Cells.Concat(b.Cells))||a.Cells.Count+b.Cells.Count!=Cells.Count)return [];
        return [a,b];
    }
}

public sealed partial record Site
{
    [JsonIgnore] public int BedNumber=>Form?.Slice?.Parent??Id;
    public BedOutline Field()=>Form??new(PlotStyle.Rectangle,[At,At.Offset(1,1)]);
}

public sealed partial class Valley
{
    internal static bool ValidSections(State s){
        foreach(var pieces in s.Sites.Where(b=>b.Form?.Slice!=null).GroupBy(b=>b.BedNumber)){
            var parent=pieces.FirstOrDefault(b=>b.Id==pieces.Key);
            if(parent?.Form?.Outer is not {} outer||pieces.Count()<2)return false;
            if(pieces.Any(b=>b.Raised!=parent.Raised||b.Form!.Style!=outer.Style||b.Form.Turn!=outer.Turn||
                !b.Form.Points.SequenceEqual(outer.Points)))return false;
            if(!outer.Cells.ToHashSet().SetEquals(pieces.SelectMany(b=>b.Cells()))||
                Math.Abs(pieces.Sum(b=>b.Area)-outer.Area)>.001)return false;
        }
        return true;
    }

    bool SectionBusy(int id)=>F.Find(id) is not {Crop:""}||InTrial(id)||
        S.Staff?.Crew.Any(w=>w.Body.Jobs.Any(j=>j.Id==id))==true;
    public Result SplitBed(int id,bool horizontal,int offset){
        if(By(id) is not {Kind:"bed",Owner:0} site||Busy||SectionBusy(id))return No("Erst die Arbeit abschließen und den gewählten Bereich leeren.");
        var parts=site.Field().Divide(site.BedNumber,horizontal,offset);
        if(parts.Length!=2||S.Sites.Count>=Cell.Count)return No("Wähle zwei zusammenhängende Bereiche mit je mindestens 0,5 m².");
        if(!Map.Connected(Home.Door,parts.Select(p=>p.Anchor)))return No("Beide Bereiche müssen erreichbar sein.");
        var first=site with{At=parts[0].Anchor,Form=parts[0]};
        var second=site with{Id=F.Next++,At=parts[1].Anchor,Form=parts[1]};
        var t=F.Find(id)!;
        var other=t.At(new(second.At.X,second.At.Z));
        other.Id=second.Id;other.SquareMetres=second.Area;
        var d=t.Soil;
        other.Soil=new(){N=d.N,P=d.P,K=d.K,Deficit=d.Deficit};
        other.Soil.SetMoisture(d.ExactMoisture);
        t.Pos=new(first.At.X,first.At.Z);t.SquareMetres=first.Area;
        if(S.Water.Quality is {} q&&q.Root.TryGetValue(id,out var salt)){
            var share=decimal.Round(salt*Decimals.From((second.Area/site.Area)),12);
            if(share>0)q.Root[second.Id]=share;
            if(share<salt)q.Root[id]=salt-share;else q.Root.Remove(id);
        }
        S.Sites[S.Sites.IndexOf(site)]=first;S.Sites.Add(second);F.Tiles.Add(other);
        foreach(var zone in S.Zones.Where(z=>z.Beds.Contains(id)))zone.Beds.Add(second.Id);
        climate=null;Rebuild();
        return Yes($"Ein Beet · {first.Area:0.##} und {second.Area:0.##} m². Wähle für jeden Bereich eigenes Saatgut.");
    }

    public Result JoinBed(int id){
        if(By(id) is not {Kind:"bed",Owner:0,Form.Outer:{} outer} part)return No("Dieses Beet ist nicht unterteilt.");
        var group=S.Sites.Where(b=>b.BedNumber==part.BedNumber).ToArray();
        if(Busy||group.Any(b=>SectionBusy(b.Id)))return No("Erst alle Bereiche leeren und Arbeiten abschließen.");
        var main=By(part.BedNumber)!;
        var t=F.Find(main.Id)!;
        decimal Mean(Func<Tile,decimal> read)=>group.Sum(b=>read(F.Find(b.Id)!)*Decimals.From(b.Area))/Decimals.From(outer.Area);
        var soil=new Dirt{N=(int)Math.Round(Mean(x=>x.Soil.N)),P=(int)Math.Round(Mean(x=>x.Soil.P)),K=(int)Math.Round(Mean(x=>x.Soil.K))};
        soil.SetMoisture(Math.Round(Mean(x=>x.Soil.ExactMoisture),1));
        var site=main with{At=outer.Style==PlotStyle.Rectangle?outer.Points[0]:outer.Anchor,Form=outer.Style==PlotStyle.Rectangle?null:outer};
        S.Sites[S.Sites.IndexOf(main)]=site;
        t.SquareMetres=outer.Area;t.Soil=soil;t.Pos=new(site.At.X,site.At.Z);
        foreach(var b in group.Where(b=>b.Id!=main.Id)){
            if(S.Water.Quality is {} q&&q.Root.Remove(b.Id,out var salt))q.Root[main.Id]=q.Root.GetValueOrDefault(main.Id)+salt;
            foreach(var zone in S.Zones.Where(z=>z.Beds.Remove(b.Id))){
                if(!zone.Beds.Contains(main.Id)){zone.Beds.Add(main.Id);zone.Beds.Sort();}
            }
            RemoveNature(b.Id);F.Tiles.RemoveAll(x=>x.Id==b.Id);S.Sites.Remove(b);
        }
        climate=null;Rebuild();
        return Yes("Die Bereiche bilden wieder eine gemeinsame Anbaufläche.");
    }
}
