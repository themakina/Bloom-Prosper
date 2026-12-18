using Godot;
using V=Godot.Vector3;
namespace Tal;

public static partial class Crops
{
    internal static float GardenHeight(float x,float z,int variant)=>
        Topsoil(x-2*MathF.Floor((x+1)*.5f),z-2*MathF.Floor((z+1)*.5f),variant);

    internal static Node3D FreeBed(BedOutline form,string key,int stage,bool weeds,int variant,int density,bool raised)
    {
        var bed=new Node3D{Name="Beet"};
        var rim=form.Rim.Select(p=>new Vector2(p.X-form.Centre.X,p.Y-form.Centre.Y)).ToArray();
        int[] triangles=Geometry2D.TriangulatePolygon(rim);
        if(triangles.Length<3)throw new InvalidOperationException("Ungültige Beetkontur");
        bed.AddChild(new MeshInstance3D{Name="Krume",Mesh=new Geometry(variant).FreeGround(rim,triangles)});
        Architecture.FormBoards(bed,rim,variant,raised,form);
        if(weeds){
            var wildShape=new Geometry(variant){Stations=RootsAlong(form,rim,triangles,9,variant+97)};
            bed.AddChild(new MeshInstance3D{Name="Beikraut",Mesh=wildShape.Thistles(),ExtraCullMargin=.11f});
        }
        if(stage>0){
            var pattern=Bloom.Planting.For(Valley.Content.Goods[key],density).On(form.Area);
            var shape=new Geometry(variant){Field=form,Stations=form.Roots(pattern.Plants).Select(p=>
                new Vector2(p.X-form.Centre.X,p.Y-form.Centre.Y)).ToArray()};
            bed.AddChild(new MeshInstance3D{Name="Kultur",Mesh=shape.Grow(key,stage,pattern.Across,pattern.Rows),ExtraCullMargin=.12f});
        }
        return bed;
    }

    // Sample within the triangles, including thin and concave sections.
    // Farthest-point spacing balances distance from the edge and neighbours.
    // Neither growth stage nor moisture is part of the seed.
    internal static Vector2[] RootsAlong(BedOutline form,Vector2[] rim,int[] triangles,int count,int variant)
    {
        var random=new Random(4711+variant*239);
        var candidates=new List<(Vector2 point,float clearance)>();
        for(int i=0;i<triangles.Length;i+=3){
            var a=rim[triangles[i]];var b=rim[triangles[i+1]];var c=rim[triangles[i+2]];
            double area=Math.Abs((b-a).Cross(c-a))*.5;
            int samples=1+(int)Math.Ceiling(area/form.Area*count*26);
            for(int j=0;j<samples;j++){
                float u=random.NextSingle(),v=random.NextSingle();
                if(u+v>1){u=1-u;v=1-v;}
                var at=a+(b-a)*u+(c-a)*v;
                float clearance=form.DistanceToRim(at.X+form.Centre.X,at.Y+form.Centre.Y);
                candidates.Add((at,clearance*1.95f));
            }
        }
        var result=new Vector2[count];
        for(int i=0;i<count;i++){
            var best=candidates.MaxBy(p=>p.clearance);
            result[i]=best.point;
            for(int j=0;j<candidates.Count;j++){
                var (p,clearance)=candidates[j];
                candidates[j]=(p,Math.Min(clearance,p.DistanceTo(best.point)));
            }
        }
        return result;
    }

    sealed partial class Geometry
    {
        public Vector2[]? Stations;
        public BedOutline? Field;
        // Two pairs of byte coordinates identify the area's condition and
        // the block of 42 individual plants. Both reference occupied cells.
        byte[] FieldBuffer(BedOutline field){
            var bytes=new byte[positions.Count*4];
            for(int i=0;i<roots.Count;i++){
                var cell=field.Cells[i/PlantSignals.Block];
                int end=i+1<roots.Count?roots[i+1].first:positions.Count;
                for(int j=roots[i].first;j<end;j++){
                    bytes[4*j]=(byte)(field.Anchor.X+36);bytes[4*j+1]=(byte)(field.Anchor.Z+36);
                    bytes[4*j+2]=(byte)(cell.X+36);bytes[4*j+3]=(byte)(cell.Z+36);
                }
            }
            return bytes;
        }
        public ArrayMesh FreeGround(Vector2[] rim,int[] triangles){
            var points=new Dictionary<Vector2,int>();
            int Sample(Vector2 p){
                if(points.TryGetValue(p,out int index))return index;
                float x=p.X,z=p.Y,h=GardenHeight(x,z,variant);
                float H(float a,float b)=>GardenHeight(a,b,variant);
                var n=new V(H(x-.03f,z)-H(x+.03f,z),.065f,H(x,z-.03f)-H(x,z+.03f)).Normalized();
                index=Add(new(x,h,z),n,Tint(new("fffaf1"),.76f+h*2.05f));
                points.Add(p,index);
                return index;
            }
            // The same midpoint depth along shared edges avoids cracks.
            int depth=Math.Clamp((int)Math.Ceiling(Math.Log2(12*Math.Max(1,rim.Max(p=>p.Length())))),3,6);
            while(depth>1&&triangles.Length/3*(1<<(2*depth))>64000)depth--;
            void Fill(Vector2 a,Vector2 b,Vector2 c,int n){
                if(n==1)Face(Sample(a),Sample(b),Sample(c),false,true);
                if(n==0){Face(Sample(a),Sample(b),Sample(c),true,false);return;}
                var ab=(a+b)*.5f;var bc=(b+c)*.5f;var ca=(c+a)*.5f;
                Fill(a,ab,ca,n-1);Fill(ab,b,bc,n-1);Fill(ca,bc,c,n-1);Fill(ab,bc,ca,n-1);
            }
            for(int i=0;i<triangles.Length;i+=3)
                Fill(rim[triangles[i]],rim[triangles[i+1]],rim[triangles[i+2]],depth);
            return Bake(Soil(false));
        }
    }
}

public static partial class Architecture
{
    internal static void FormBoards(Node3D bed,Vector2[] rim,int variant,bool raised,BedOutline form){
        var b=new Builder(317+variant*269);
        if(!Enumerable.Range(0,rim.Length).Any(form.OutsideEdge))return;
        b.FollowRim(rim,raised?FieldLift:0,form);
        bed.AddChild(new MeshInstance3D{Mesh=b.Finish(),Name="Beetrand"});
    }
    sealed partial class Builder
    {
        public void FollowRim(Vector2[] rim,float lift,BedOutline form){
            float sincePost=2;
            for(int i=0;i<rim.Length;i++){
                if(!form.OutsideEdge(i))continue;
                var a=rim[i];var b=rim[(i+1)%rim.Length];
                var start=new Vector3(a.X,0,a.Y);
                var run=new Vector3(b.X-a.X,0,b.Y-a.Y);
                var normal=run.Normalized().Cross(Y);
                int boards=Math.Max(1,(int)Math.Ceiling(run.Length()/1.6f));
                var step=run/boards;
                for(int j=0;j<boards;j++){
                    var joint=start+step*j;
                    var plank=Vary(new("9f7652"),.13f);
                    void Course(float y,float height,float width,float shade)=>
                        Prism(joint+step*.5f+Y*y,step*.5f+step.Normalized()*.006f,Y*(height*.5f),normal*(width*.5f),Tone(plank,shade),Coat.Timber);
                    Course(.041f,.154f,.056f,1);
                    Course(.118f,.009f,.048f,1.21f);
                    if(lift>0){
                        Course(-.097f,.13f,.054f,.86f);
                        Course(-.227f,.13f,.054f,.7f);
                        Course(-.162f,.009f,.058f,.47f);
                    }
                    if(sincePost>.88f||step.Length()>.75f){
                        Prism(joint+Y*((.13f-lift)*.5f),normal*.044f,Y*((.19f+lift)*.5f),step.Normalized()*.044f,Tone(plank,.81f),Coat.Timber);
                        sincePost=0;
                    }
                    sincePost+=step.Length();
                }
            }
        }
    }
}
