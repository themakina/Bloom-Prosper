using Godot;
using static System.MathF;
namespace Tal;

public partial class Landscape
{
    // Never thin the meadow by removing whole metres. Even on the smallest
    // profile every root keeps the same two low, spreading leaves. Additional
    // shoots share the seed, root and cut height when detail increases.
    static readonly Lazy<ArrayMesh[]>[] sodForms=Enumerable.Range(0,4)
        .Select(level=>new Lazy<ArrayMesh[]>(()=>Enumerable.Range(0,7).Select(i=>SodForm(i,level)).ToArray())).ToArray();
    static ArrayMesh SodForm(int form,int level){
        var rng=new Random(75913+37*form);
        var m=new Geometry();
        float R()=>rng.NextSingle();
        Color dark=new("426622"),lime=new("9caf48");
        int count=level switch{0=>2,1=>4,2=>7,_=>10};
        for(int z=0;z<8;z++)for(int x=0;x<8;x++){
            var centre=new Vector3((x+.08f+.84f*R())*.125f-.5f,-.008f,(z+.08f+.84f*R())*.125f-.5f);
            float strength=R(),a=R()*Tau;
            var tone=dark.Lerp(lime,strength*.76f+.17f*R());
            for(int j=0;j<10;j++){
                var d=Radial(a+2.4f*j+R()*.71f);
                float phase=R(),h=.082f+.064f*strength+.07f*R();
                var root=centre+d*(.042f*R());
                float width=R(),lean=R();
                if(j>=count)continue;
                root.X=Math.Clamp(root.X,-.482f,.482f);root.Z=Math.Clamp(root.Z,-.482f,.482f);
                // The first pair spans the spaces between crowns. The finer
                // blades emerge through it at different ages and inclinations.
                bool low=j<2;
                float spread=low?.092f+.049f*lean:h*(.14f+.53f*lean);
                if(low)h*=.66f;
                var side=d.Cross(Up)*(low?.016f+.007f*width:.005f+.006f*width);
                var ridge=root+Up*(h*.69f)+d*spread*.29f;
                var tip=root+Up*h+d*spread;
                int k=m.Add(root-side,Up,Tint(tone,.53f,phase));
                m.Add(root+side,Up,Tint(tone,.61f,phase));
                m.Add(tip,(Up-d*.74f).Normalized(),Tint(tone,low?1.06f:1.26f,phase));
                if(j<level){
                    m.Add(ridge+side*.69f,(Up-d*.88f+side*25).Normalized(),Tint(tone,1.04f,phase));
                    m.Add(ridge-side*.63f,(Up-d*.88f-side*25).Normalized(),Tint(tone,.91f,phase));
                    m.Face(k,k+1,k+3);m.Face(k,k+3,k+4);m.Face(k+4,k+3,k+2);
                }else m.Face(k,k+1,k+2);
                if(level>0&&j<2+level)m.Far(k,k+1,k+2);
                if(level>0&&low)m.Horizon(k,k+1,k+2);
            }
        }
        // Retain full silhouettes at the farm camera. Coarser index buffers
        // discard only upper shoots and never alternate whole root clusters.
        return m.Bake(sward:true);
    }

    internal bool ContinuousSod(){
        int open=0;
        for(int z=-Border;z<Border;z++)for(int x=-Border;x<Border;x++)
            if(OpenCell(x,z))open++;
        return open>0&&sectors.Where(s=>s.LowGrass).Sum(s=>s.Batch.VisibleInstanceCount)==open;
    }

    void SodLayer(uint seed){
        var material=Finish(Meadow);
        material.SetShaderParameter("understorey",true);
        climates.Add(material);meadowFinishes.Add(material);
        var forms=sodForms[Math.Max(density,0)].Value;
        for(int z0=-Border;z0<Border;z0+=Patch)for(int x0=-Border;x0<Border;x0+=Patch){
            var slots=new Clump[Patch*Patch];
            int i=0;
            for(int z=z0;z<z0+Patch;z++)for(int x=x0;x<x0+Patch;x++){
                int cell=Index(x,z);
                float h=.69f+.56f*Noise(x*.35f,z*.35f,seed)+.27f*Hash(x,z,seed+3);
                var rotation=new Basis(Up,Floor(4*Hash(x,z,seed+77))*PI*.5f).Scaled(new(1,h,1));
                slots[i++]=new(cell,cell,cell,cell,new(rotation,new(x+.5f,0,z+.5f)));
            }
            int pick=(int)(Hash(x0,z0,seed+100)*forms.Length);
            var mm=new MultiMesh{Mesh=forms[pick],TransformFormat=MultiMesh.TransformFormatEnum.Transform3D,InstanceCount=slots.Length};
            var s=new Sector{Plants=slots,Batch=mm,Center=new(x0+Patch/2,0,z0+Patch/2),SodIndex=pick};
            s.Node=new MultiMeshInstance3D{Name="Grasnarbe"+x0+"_"+z0,Multimesh=mm,MaterialOverride=material,
                ExtraCullMargin=.14f,CastShadow=GeometryInstance3D.ShadowCastingSetting.Off};
            s.Update(mask);sectors.Add(s);AddChild(s.Node);
        }
    }
}
