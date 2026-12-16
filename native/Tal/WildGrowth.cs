using Godot;
using static System.MathF;

namespace Tal;

public partial class Landscape
{
    // One group per occupied patch and life stage. Empty patches allocate
    // neither scene nodes nor instance buffers. Traffic uses the ground texture.
    sealed class Cohort(MultiMesh batch)
    {
        internal readonly List<Transform3D> Poses=[];
        internal int Count=>batch.VisibleInstanceCount;
        internal void Upload()
        {
            if(batch.InstanceCount<Poses.Count)batch.InstanceCount=(int)System.Numerics.BitOperations.RoundUpToPowerOf2((uint)Poses.Count);
            for(int i=0;i<Poses.Count;i++)batch.SetInstanceTransform(i,Poses[i]);
            batch.VisibleInstanceCount=Poses.Count;
        }
    }
    readonly Dictionary<(int Type,int X,int Z),Cohort> thickets=[];
    readonly (ArrayMesh Model,Material Finish)[] layers=new (ArrayMesh,Material)[3];
    uint landscapeSeed;
    int coverDay=-1;
    internal int Thickets=>thickets.Where(x=>x.Key.Type!=2).Sum(x=>x.Value.Count);

    static Geometry Sucker(bool tree)
    {
        var g=new Geometry();
        var u=Up*.96f+Vector3.Right*.046f;
        if(tree)Limb(g,-Up*.035f,u,.028f,.005f,5);
        for(int i=0;i<7;i++){
            var d=Radial(i*2.399963f);
            var cross=d.Cross(Up);
            float h=i/7f;
            var p=tree?u*(.24f+.61f*h):-Up*.032f;
            var end=tree?p+d*(.3f-.119f*h)+Up*(.22f-.113f*h):
                d*(.66f-h*.51f)+Up*(.63f+.31f*h);
            Limb(g,p,end,.014f,.003f,4);
            for(int k=0;k<9;k++){
                var start=p.Lerp(end,.24f+.76f*k/8);
                var outward=((k%2==0?cross:-cross)+d*(.34f+k*.07f)).Normalized();
                var tip=start+outward*(tree?.117f:.23f)+Up*(.016f+.037f*Sin(i+k));
                var mid=start.Lerp(tip,.49f)+Up*.026f;
                var width=outward.Cross(Up)*(tree?.042f:.108f);
                var hue=tree?new Color("75963c"):new Color("638539");
                int a=g.Add(start,Up,Tint(hue,.76f,.37f));
                g.Add(mid-width,Up,Tint(hue,.99f,.72f));
                g.Add(tip,Up,Tint(hue,1.13f,.86f));
                g.Add(mid+width,Up,Tint(hue,.91f,.73f));
                g.Quad(a,a+1,a+2,a+3);
            }
        }
        return g;
    }

    void GrowWild(uint seed,Material foliage,Material mulch)
    {
        landscapeSeed=seed;
        layers[0]=(Sucker(false).Bake(),foliage);
        layers[1]=(Sucker(true).Bake(),foliage);
        var g=new Geometry();
        for(int k=1;k<=13;k++){
            var dir=Radial(k*2.4f);
            var p=dir*Hash(5,k,seed)*.414f+Up*.009f;
            var end=p+Radial(1.41f*k)*.13f;
            var mid=p.Lerp(end,.54f)+Up*.012f;
            var w=(end-p).Cross(Up)*.33f;
            var c=k%3==0?new Color("976331"):new Color("cb8e30");
            int a=g.Add(p,Up,Tint(c,.54f));
            g.Add(mid+w,Up,Tint(c,.91f));g.Add(end,Up,Tint(c,1.22f));
            g.Add(mid-w,Up,Tint(c,.85f));g.Quad(a,a+1,a+2,a+3);
        }
        Limb(g,new(.16f,.015f,-.14f),new(-.21f,.021f,.11f),.014f,.006f,4);
        layers[2]=(g.Bake(),mulch);
    }

    void RefreshBrush(Valley v)
    {
        coverDay=v.CoverRevision;
        foreach(var group in thickets.Values)group.Poses.Clear();
        if(v.Diary.Nature?.Land is {} field){
            for(int i=0;i<Span*Span;i++){
                int brush=field.Wood[i],debris=field.Litter[i];
                if(brush<10&&debris<8)continue;
                int x=i%Span-Border,z=i/Span-Border;
                int j=Index(x,z);
                if((nextMask[j]|nextMask[j+1]|nextMask[j+2])!=0)continue;
                float noise=Hash(x,z,landscapeSeed);
                var origin=new Vector3(x+.28f+.44f*noise,0,z+.31f+.38f*Hash(x,z,landscapeSeed+1));
                origin.Y=(float)v.Elevation(origin.X,origin.Z);
                void Place(int type,float w,float h)
                {
                    var key=(type,(x+Border)/Patch,(z+Border)/Patch);
                    if(!thickets.TryGetValue(key,out var group)){
                        var batch=new MultiMesh{Mesh=layers[type].Model,TransformFormat=MultiMesh.TransformFormatEnum.Transform3D};
                        AddChild(new MultiMeshInstance3D{
                            Name=$"Aufwuchs_{type}_{key.Item2}_{key.Item3}",Multimesh=batch,MaterialOverride=layers[type].Finish,
                            CastShadow=type==2?GeometryInstance3D.ShadowCastingSetting.Off:GeometryInstance3D.ShadowCastingSetting.On,
                            VisibilityRangeEnd=type==2?28:type==0?56:103,ExtraCullMargin=.43f
                        });
                        thickets[key]=group=new(batch);
                    }
                    group.Poses.Add(new(new Basis(Up,Tau*noise).Scaled(new(w,h,w)),origin));
                }
                if(brush>=10){
                    float h=Vegetation.BrushHeight(brush);
                    bool tree=brush>=44&&noise>.32f;
                    Place(tree?1:0,Min(tree?2.11f:1.18f,h*(.81f+.34f*noise)),tree?h:Min(1.38f,h));
                }
                if(debris>=8)Place(2,Min(.94f,.411f+debris*.008f),1);
            }
        }
        foreach(var group in thickets.Values)group.Upload();
    }
}
