using Godot;  // ↳ Importiert Godot
using static System.MathF;  // ↳ Importiert System.MathF
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Landscape  // ↳ Definiert die Klasse Landscape
{  // ↳ Beginn von Landscape
    // Never thin the meadow by removing whole metres. Even on the smallest
    // profile every root keeps the same two low, spreading leaves. Additional
    // shoots share the seed, root and cut height when detail increases.
    static readonly Lazy<ArrayMesh[]>[] sodForms=Enumerable.Range(0,4)  // ↳ Initialisiert sodForms mit ein Array aus Enumerable.Range(0,4) .Select(level=>new…
        .Select(level=>new Lazy<ArrayMesh[]>(()=>Enumerable.Range(0,7).Select(i=>SodForm(i,level)).ToArray())).ToArray();  // ↳ Ergänzt die Argumente von Enumerable.Range(0,4)…
    static ArrayMesh SodForm(int form,int level){  // ↳ Definiert SodForm mit Rückgabetyp ArrayMesh
        var rng=new Random(75913+37*form);  // ↳ Initialisiert rng mit ein neues Objekt vom Typ Random
        var m=new Geometry();  // ↳ Initialisiert m mit ein neues Objekt vom Typ Geometry
        float R()=>rng.NextSingle();  // ↳ Definiert die lokale Funktion R
        Color dark=new("426622"),lime=new("9caf48");  // ↳ Legt dark, lime vom Typ Color an
        int count=level switch{0=>2,1=>4,2=>7,_=>10};  // ↳ Initialisiert count mit den passenden Fall für level
        for(int z=0;z<8;z++)for(int x=0;x<8;x++){  // ↳ Wiederholt den Schritt, solange z<8
            var centre=new Vector3((x+.08f+.84f*R())*.125f-.5f,-.008f,(z+.08f+.84f*R())*.125f-.5f);  // ↳ Initialisiert centre mit ein neues Objekt vom Typ Vector3
            float strength=R(),a=R()*Tau;  // ↳ Legt strength, a vom Typ float an
            var tone=dark.Lerp(lime,strength*.76f+.17f*R());  // ↳ Initialisiert tone mit dark.Lerp(lime,strength*.76f+.17f*R())
            for(int j=0;j<10;j++){  // ↳ Wiederholt den Schritt, solange j<10
                var d=Radial(a+2.4f*j+R()*.71f);  // ↳ Initialisiert d mit Radial(a+2.4f*j+R()*.71f)
                float phase=R(),h=.082f+.064f*strength+.07f*R();  // ↳ Legt phase, h vom Typ float an
                var root=centre+d*(.042f*R());  // ↳ Initialisiert root mit centre+d*(.042f*R())
                float width=R(),lean=R();  // ↳ Legt width, lean vom Typ float an
                if(j>=count)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls j>=count
                root.X=Math.Clamp(root.X,-.482f,.482f);root.Z=Math.Clamp(root.Z,-.482f,.482f);  // ↳ Setzt root.X auf den begrenzten Wert aus (root.X,-.482f,.482f)
                // The first pair spans the spaces between crowns. The finer
                // blades emerge through it at different ages and inclinations.
                bool low=j<2;  // ↳ Initialisiert low mit j<2
                float spread=low?.092f+.049f*lean:h*(.14f+.53f*lean);  // ↳ Initialisiert spread mit je nach low entweder .092f+.049f*lean oder h*(.14f+.53f*lean…
                if(low)h*=.66f;  // ↳ Multipliziert h mit .66f, falls low
                var side=d.Cross(Up)*(low?.016f+.007f*width:.005f+.006f*width);  // ↳ Initialisiert side mit d.Cross(Up)*(low?.016f+.007f*width:.005f+…
                var ridge=root+Up*(h*.69f)+d*spread*.29f;  // ↳ Initialisiert ridge mit root+Up*(h*.69f)+d*spread*.29f
                var tip=root+Up*h+d*spread;  // ↳ Initialisiert tip mit root+Up*h+d*spread
                int k=m.Add(root-side,Up,Tint(tone,.53f,phase));  // ↳ Initialisiert k mit m.Add(root-side,Up,Tint(tone,.53f,phase))
                m.Add(root+side,Up,Tint(tone,.61f,phase));  // ↳ Ergänzt root+side in m
                m.Add(tip,(Up-d*.74f).Normalized(),Tint(tone,low?1.06f:1.26f,phase));  // ↳ Ergänzt tip in m
                if(j<level){  // ↳ Führt den Zweig aus, wenn j<level
                    m.Add(ridge+side*.69f,(Up-d*.88f+side*25).Normalized(),Tint(tone,1.04f,phase));  // ↳ Ergänzt ridge+side*.69f in m
                    m.Add(ridge-side*.63f,(Up-d*.88f-side*25).Normalized(),Tint(tone,.91f,phase));  // ↳ Ergänzt ridge-side*.63f in m
                    m.Face(k,k+1,k+3);m.Face(k,k+3,k+4);m.Face(k+4,k+3,k+2);  // ↳ Ruft m.Face auf
                }else m.Face(k,k+1,k+2);  // ↳ Ende von Bedingung j<level
                if(level>0&&j<2+level)m.Far(k,k+1,k+2);  // ↳ Ruft m.Far auf, falls level>0&&j<2+level
                if(level>0&&low)m.Horizon(k,k+1,k+2);  // ↳ Ruft m.Horizon auf, falls level>0&&low
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Zählschleife
        // Retain full silhouettes at the farm camera. Coarser index buffers
        // discard only upper shoots and never alternate whole root clusters.
        return m.Bake(sward:true);  // ↳ Liefert m.Bake(sward:true)
    }  // ↳ Ende von SodForm

    internal bool ContinuousSod(){  // ↳ Definiert ContinuousSod mit Rückgabetyp bool
        int open=0;  // ↳ Initialisiert open mit 0
        for(int z=-Border;z<Border;z++)for(int x=-Border;x<Border;x++)  // ↳ Wiederholt den Schritt, solange z<Border
            if(OpenCell(x,z))open++;  // ↳ Erhöht open um eins, falls OpenCell(x,z)
        return open>0&&sectors.Where(s=>s.LowGrass).Sum(s=>s.Batch.VisibleInstanceCount)==open;  // ↳ Liefert open>0&&sectors.Where(s=>s.LowGrass).Sum(s…
    }  // ↳ Ende von ContinuousSod

    void SodLayer(uint seed){  // ↳ Definiert die Aktion SodLayer
        var material=Finish(Meadow);  // ↳ Initialisiert material mit Finish(Meadow)
        material.SetShaderParameter("understorey",true);  // ↳ Ruft material.SetShaderParameter auf
        climates.Add(material);meadowFinishes.Add(material);  // ↳ Ergänzt material in climates
        var forms=sodForms[Math.Max(density,0)].Value;  // ↳ Initialisiert forms mit sodForms[Math.Max(density,0)].Value
        for(int z0=-Border;z0<Border;z0+=Patch)for(int x0=-Border;x0<Border;x0+=Patch){  // ↳ Wiederholt den Schritt, solange z0<Border
            var slots=new Clump[Patch*Patch];  // ↳ Initialisiert slots mit new Clump[Patch*Patch]
            int i=0;  // ↳ Initialisiert i mit 0
            for(int z=z0;z<z0+Patch;z++)for(int x=x0;x<x0+Patch;x++){  // ↳ Wiederholt den Schritt, solange z<z0+Patch
                int cell=Index(x,z);  // ↳ Initialisiert cell mit Index(x,z)
                float h=.69f+.56f*Noise(x*.35f,z*.35f,seed)+.27f*Hash(x,z,seed+3);  // ↳ Initialisiert h mit .69f+.56f*Noise(x*.35f,z*.35f,seed)+…
                var rotation=new Basis(Up,Floor(4*Hash(x,z,seed+77))*PI*.5f).Scaled(new(1,h,1));  // ↳ Initialisiert rotation mit new Basis(Up,Floor(4*Hash(x,z,seed+77)…
                slots[i++]=new(cell,cell,cell,cell,new(rotation,new(x+.5f,0,z+.5f)));  // ↳ Setzt slots[i++] auf eine neue Instanz mit (cell,cell,cell,cell,new(rotation,new(x+…
            }  // ↳ Ende von Zählschleife
            int pick=(int)(Hash(x0,z0,seed+100)*forms.Length);  // ↳ Initialisiert pick mit (int)(Hash(x0,z0,seed+100)*forms.Length)
            var mm=new MultiMesh{Mesh=forms[pick],TransformFormat=MultiMesh.TransformFormatEnum.Transform3D,InstanceCount=slots.Length};  // ↳ Initialisiert mm mit ein neues Objekt vom Typ MultiMesh
            var s=new Sector{Plants=slots,Batch=mm,Center=new(x0+Patch/2,0,z0+Patch/2),SodIndex=pick};  // ↳ Initialisiert s mit ein neues Objekt vom Typ Sector
            s.Node=new MultiMeshInstance3D{Name="Grasnarbe"+x0+"_"+z0,Multimesh=mm,MaterialOverride=material,  // ↳ Setzt s.Node auf ein neues Objekt vom Typ MultiMeshInstance3D
                ExtraCullMargin=.14f,CastShadow=GeometryInstance3D.ShadowCastingSetting.Off};  // ↳ Setzt ExtraCullMargin auf .14f
            s.Update(mask);sectors.Add(s);AddChild(s.Node);  // ↳ Ruft s.Update mit mask auf
        }  // ↳ Ende von Zählschleife
    }  // ↳ Ende von SodLayer
}  // ↳ Ende von Landscape
