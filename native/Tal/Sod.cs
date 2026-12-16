using Godot;
using static System.MathF;
namespace Tal;

public partial class Landscape
{
    // One rooted understorey per open metre. Four quarter-turns preserve the
    // footprint, including along paths where a wide tuft would be rejected.
    static readonly Lazy<ArrayMesh[]> sodForms=new(()=>Enumerable.Range(0,7).Select(SodForm).ToArray());
    static ArrayMesh SodForm(int form){
        var rng=new Random(75913+37*form);
        var m=new Geometry();
        float R()=>rng.NextSingle();
        Color dark=new("49712d"),lime=new("9daf48");
        for(int z=0;z<8;z++)for(int x=0;x<8;x++){
            var centre=new Vector3((x+R())*.124f-.496f,-.009f,(z+R())*.124f-.496f);
            float strength=R(),a=R()*Tau;
            var tone=dark.Lerp(lime,strength*.76f+.17f*R());
            for(int j=0;j<4;j++){
                var d=Radial(a+2.4f*j+R()*.71f);
                float phase=R(),h=.058f+.076f*strength+.061f*R();
                var root=centre+d*(.026f*R());
                root.X=Math.Clamp(root.X,-.482f,.482f);root.Z=Math.Clamp(root.Z,-.482f,.482f);
                var side=d.Cross(Up)*(.006f+.008f*R());
                var ridge=root+Up*(h*.62f)+d*h*.13f;
                var tip=root+Up*h+d*h*(.24f+.51f*R());
                int k=m.Add(root-side,Up,Tint(tone,.54f,phase));
                m.Add(root+side,Up,Tint(tone,.61f,phase));
                m.Add(tip,(Up-d*.74f).Normalized(),Tint(tone,1.33f,phase));
                if(j==0){
                    m.Add(ridge+side*.65f,(Up-d*.88f+side*25).Normalized(),Tint(tone,1.08f,phase));
                    m.Add(ridge-side*.63f,(Up-d*.88f-side*25).Normalized(),Tint(tone,.91f,phase));
                    m.Face(k,k+1,k+3);m.Face(k,k+3,k+4);m.Face(k+4,k+3,k+2);
                }else m.Face(k,k+1,k+2);
                if(j<2)m.Far(k,k+1,k+2);
                if(j==0)m.Horizon(k,k+1,k+2);
            }
        }
        return m.Bake();
    }

    void SodLayer(uint seed){
        var material=Finish(Meadow);
        material.SetShaderParameter("understorey",true);
        climates.Add(material);meadowFinishes.Add(material);
        var forms=sodForms.Value;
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
            var s=new Sector{Plants=slots,Batch=mm,Center=new(x0+Patch/2,0,z0+Patch/2),LowGrass=true};
            s.Node=new MultiMeshInstance3D{Name="Grasnarbe"+x0+"_"+z0,Multimesh=mm,MaterialOverride=material,
                ExtraCullMargin=.14f,CastShadow=GeometryInstance3D.ShadowCastingSetting.Off};
            s.Update(mask);sectors.Add(s);AddChild(s.Node);
        }
    }
}
