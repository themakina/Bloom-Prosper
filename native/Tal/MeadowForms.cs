using Godot;  // ↳ Importiert Godot
using static System.MathF;  // ↳ Importiert System.MathF

namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Landscape  // ↳ Definiert die Klasse Landscape
{  // ↳ Beginn von Landscape
    // Place a shorter layer on the open side of a boundary. Scan only when
    // occupied cells or the terrain change. The alpha channel is water only.
    uint borderSeed;  // ↳ Legt borderSeed vom Typ uint an
    MultiMesh fringeMesh=null!;  // ↳ Initialisiert fringeMesh mit null!
    const int Lavender=4;  // ↳ Initialisiert Lavender mit 4
    readonly Cohort[] wildflowers=new Cohort[5];  // ↳ Initialisiert wildflowers mit new Cohort[5]
    internal int WaysideBlooms=>wildflowers.Sum(c=>c.Count);  // ↳ WaysideBlooms liefert die Summe für wildflowers
    MultiMeshInstance3D fringeNode=null!;  // ↳ Initialisiert fringeNode mit null!
    internal int FringeUpdates {get;private set;}  // ↳ Definiert die Eigenschaft FringeUpdates vom Typ int
    internal int VergeCount=>fringeMesh.VisibleInstanceCount;  // ↳ VergeCount liefert fringeMesh.VisibleInstanceCount
    internal bool RootedFringe {get;private set;}  // ↳ Definiert die Eigenschaft RootedFringe vom Typ bool
    void EdgeLayer(uint seed)  // ↳ Definiert die Aktion EdgeLayer
    {  // ↳ Beginn von EdgeLayer
        borderSeed=seed;  // ↳ Setzt borderSeed auf seed
        fringeMesh=new MultiMesh{Mesh=GrassClump(new Random((int)seed),false,0,true).Bake(),  // ↳ Setzt fringeMesh auf ein neues Objekt vom Typ MultiMesh
            TransformFormat=MultiMesh.TransformFormatEnum.Transform3D};  // ↳ Setzt TransformFormat auf MultiMesh.TransformFormatEnum.Transform3D
        fringeNode=new MultiMeshInstance3D{Name="Wiesenrand",Multimesh=fringeMesh,  // ↳ Setzt fringeNode auf ein neues Objekt vom Typ MultiMeshInstance3D
            MaterialOverride=meadowFinishes[0],ExtraCullMargin=.21f,  // ↳ Setzt MaterialOverride auf meadowFinishes[0]
            CastShadow=GeometryInstance3D.ShadowCastingSetting.Off};  // ↳ Setzt CastShadow auf GeometryInstance3D.ShadowCastingSetting…
        AddChild(fringeNode);  // ↳ Hängt fringeNode in den Szenenbaum ein
        for(int i=0;i<wildflowers.Length;i++){  // ↳ Wiederholt den Schritt, solange i<wildflowers.Length
            var form=GrassClump(new Random(unchecked((int)seed+i*179)),true,i,true).Bake();  // ↳ Initialisiert form mit GrassClump(new Random(unchecked((int)seed…
            var batch=new MultiMesh{Mesh=form,TransformFormat=MultiMesh.TransformFormatEnum.Transform3D};  // ↳ Initialisiert batch mit ein neues Objekt vom Typ MultiMesh
            wildflowers[i]=new(batch);  // ↳ Setzt wildflowers[i] auf eine neue Instanz mit (batch)
            AddChild(new MultiMeshInstance3D{  // ↳ Hängt new MultiMeshInstance3D{… in den Szenenbaum ein
                Multimesh=batch,MaterialOverride=meadowFinishes[1],Name="Wegsaum"+i,  // ↳ Setzt Multimesh auf batch
                VisibilityRangeEnd=43,ExtraCullMargin=.23f,  // ↳ Setzt VisibilityRangeEnd auf 43
                CastShadow=GeometryInstance3D.ShadowCastingSetting.DoubleSided  // ↳ Setzt CastShadow auf GeometryInstance3D.ShadowCastingSetting…
            });  // ↳ Ende von Anfangswerte
        }  // ↳ Ende von Zählschleife
    }  // ↳ Ende von EdgeLayer
    bool OpenCell(int x,int z){  // ↳ Definiert OpenCell mit Rückgabetyp bool
        int i=Index(x,z);  // ↳ Initialisiert i mit Index(x,z)
        return (nextMask[i]|nextMask[i+1]|nextMask[i+2])==0;  // ↳ Liefert (nextMask[i]|nextMask[i+1]|nextMask[i+2])=…
    }  // ↳ Ende von OpenCell
    bool EdgesChanged(){  // ↳ Definiert EdgesChanged mit Rückgabetyp bool
        for(int i=0;i<mask.Length;i+=4)  // ↳ Wiederholt den Schritt, solange i<mask.Length
            if(mask[i]!=nextMask[i]||mask[i+1]!=nextMask[i+1]||mask[i+2]!=nextMask[i+2])return true;  // ↳ Liefert true, falls mask[i]!=nextMask[i]||mask[i+1]!…
        return false;  // ↳ Liefert false
    }  // ↳ Ende von EdgesChanged
    void GrowEdges(){  // ↳ Definiert die Aktion GrowEdges
        if(fringeMesh==null)return;  // ↳ Beendet den Aufruf, falls fringeMesh==null
        List<Transform3D> tufts=[];  // ↳ Initialisiert tufts mit []
        foreach(var group in wildflowers)group.Poses.Clear();  // ↳ Verarbeitet jedes group aus wildflowers
        bool drift;  // ↳ Legt drift vom Typ bool an
        void Run(int x,int z,int dx,int dz){  // ↳ Definiert die lokale Funktion Run
            if(OpenCell(x+dx,z+dz))return;  // ↳ Beendet den Aufruf, falls OpenCell(x+dx,z+dz)
            uint key=borderSeed+(uint)((dx+2*dz+3)*79);  // ↳ Initialisiert key mit borderSeed+(uint)((dx+2*dz+3)*79)
            float strength=Hash(x,z,key+13);  // ↳ Initialisiert strength mit Hash(x,z,key+13)
            // Follow the open side of existing beds and walls. The path mask
            // has priority at every doorway. Denser profiles add smaller companions.
            int neighbour=Index(x+dx,z+dz);  // ↳ Initialisiert neighbour mit Index(x+dx,z+dz)
            if((nextMask[neighbour]==0||strength>.68f)&&strength>.15f&&density>0){  // ↳ Führt den Zweig aus, wenn (nextMask[neighbour]==0||strength>.68f…
                float tint=Noise(x*.274f,z*.274f,key+53)+.29f*(Hash(x,z,key+29)-.5f);  // ↳ Initialisiert tint mit Noise(x*.274f,z*.274f,key+53)+.29f*(Hash(x…
                int form=tint<.302f?0:tint<.582f?1:2;  // ↳ Initialisiert form mit je nach tint<.302f entweder 0 oder tint<.582f?1:2
                int groups=1+(density>=2&&strength>.39f?1:0)+(density==3&&strength>.64f?1:0);  // ↳ Initialisiert groups mit 1+(density>=2&&strength>.39f?1:0)+(density…
                for(int j=0;j<groups;j++){  // ↳ Wiederholt den Schritt, solange j<groups
                    float along=(Hash(x,z,key+(uint)j+19)*.33f-.31f)+j*.186f;  // ↳ Initialisiert along mit (Hash(x,z,key+(uint)j+19)*.33f-.31f)+j*…
                    float offset=.113f+Hash(x,z,key+(uint)j+27)*.178f;  // ↳ Initialisiert offset mit .113f+Hash(x,z,key+(uint)j+27)*.178f
                    float px=x+.5f+dx*offset+dz*along,pz=z+.5f+dz*offset-dx*along;  // ↳ Legt px, pz vom Typ float an
                    float size=(.76f+.48f*Hash(x,z,key+(uint)j+29))*(j==0?1:.73f);  // ↳ Initialisiert size mit (.76f+.48f*Hash(x,z,key+(uint)j+29))*(j=…
                    float rise=(.791f+.87f*strength)*size;  // ↳ Initialisiert rise mit (.791f+.87f*strength)*size
                    var spin=new Basis(Up,Hash(x,z,key+(uint)j+31)*Tau).Scaled(new(size,rise,size));  // ↳ Initialisiert spin mit new Basis(Up,Hash(x,z,key+(uint)j+31)*Tau)…
                    int group=j>0&&strength>.57f?(form+1)%3:form;  // ↳ Initialisiert group mit je nach j>0&&strength>.57f entweder (form+1)%3 oder form
                    if(group==1&&Hash(x,z,key+59)>.49f)group=3;  // ↳ Setzt group auf 3, falls group==1&&Hash(x,z,key+59)>.49f
                    wildflowers[group].Poses.Add(new(spin,new(px,(float)(shown?.Sample(px,pz)??0),pz)));  // ↳ Ergänzt new(spin,new(px,(float)(shown?… in wildflowers[group].Poses
                }  // ↳ Ende von Zählschleife
                // One outer patch per free cell, even where several borders
                // meet. Coarse noise repeats the colour along the verge. The
                // extra row faces the meadow, away from the path or bed.
                if(!drift&&strength>.37f){  // ↳ Führt den Zweig aus, wenn !drift&&strength>.37f
                    drift=true;  // ↳ Setzt drift auf true
                    float hue=Noise(x*.21f,z*.21f,borderSeed+167);  // ↳ Initialisiert hue mit Noise(x*.21f,z*.21f,borderSeed+167)
                    int accent=hue<.36f?0:hue>.64f?1:Lavender;  // ↳ Initialisiert accent mit je nach hue<.36f entweder 0 oder hue>.64f?1:Lavend…
                    int companions=density>=2&&strength>.72f?2:1;  // ↳ Initialisiert companions mit je nach density>=2&&strength>.72f entweder 2 oder 1
                    for(int j=0;j<companions;j++){  // ↳ Wiederholt den Schritt, solange j<companions
                        uint k=key+83+(uint)j*7;  // ↳ Initialisiert k mit key+83+(uint)j*7
                        float along=(j==0?1:-1)*(.167f+.117f*Hash(x,z,k));  // ↳ Initialisiert along mit (j==0?1:-1)*(.167f+.117f*Hash(x,z,k))
                        float offset=-.12f+.135f*Hash(x,z,k+1);  // ↳ Initialisiert offset mit -.12f+.135f*Hash(x,z,k+1)
                        float px=x+.5f+dx*offset+dz*along,pz=z+.5f+dz*offset-dx*along;  // ↳ Legt px, pz vom Typ float an
                        float size=(j==0?.79f:.61f)+.21f*Hash(x,z,k+2);  // ↳ Initialisiert size mit (j==0?.79f:.61f)+.21f*Hash(x,z,k+2)
                        var spin=new Basis(Up,Hash(x,z,k+3)*Tau).Scaled(new(size,size*(.86f+.36f*strength),size));  // ↳ Initialisiert spin mit new Basis(Up,Hash(x,z,k+3)*Tau).Scaled(new…
                        int species=j==0?accent:hue<.5f?1:0;  // ↳ Initialisiert species mit je nach j==0 entweder accent oder hue<.5f?1:0
                        wildflowers[species].Poses.Add(new(spin,new(px,(float)(shown?.Sample(px,pz)??0),pz)));  // ↳ Ergänzt new(spin,new(px,(float)(shown?… in wildflowers[species]…
                    }  // ↳ Ende von Zählschleife
                }  // ↳ Ende von Bedingung !drift&&strength>.37f
            }  // ↳ Ende von Bedingung (nextMask[neighbour]=…
            int steps=density switch{0=>1,1=>2,2=>3,_=>4};  // ↳ Initialisiert steps mit den passenden Fall für density
            for(int i=0;i<steps;i++){  // ↳ Wiederholt den Schritt, solange i<steps
                uint k=key+(uint)(i*11);  // ↳ Initialisiert k mit key+(uint)(i*11)
                if(Hash(x,z,k)>.64f+.33f*strength)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls Hash(x,z,k)>.64f+.33f*strength
                // The first tuft has the same location in all detail profiles.
                float across=(.24f*i+Hash(x,z,k+1)*.84f)%1f-.5f;  // ↳ Initialisiert across mit (.24f*i+Hash(x,z,k+1)*.84f)%1f-.5f
                float scale=.43f+.41f*Hash(x,z,k+2);  // ↳ Initialisiert scale mit .43f+.41f*Hash(x,z,k+2)
                float rise=.31f+.46f*strength+.15f*Hash(x,z,k+3);  // ↳ Initialisiert rise mit .31f+.46f*strength+.15f*Hash(x,z,k+3)
                float offset=.5f-.112f*scale-.164f*Hash(x,z,k+4);  // ↳ Initialisiert offset mit .5f-.112f*scale-.164f*Hash(x,z,k+4)
                float px=x+.5f+dx*offset+dz*across,pz=z+.5f+dz*offset-dx*across;  // ↳ Legt px, pz vom Typ float an
                var rotation=new Basis(Up,Hash(x,z,k+5)*Tau).Scaled(new(scale,rise,scale));  // ↳ Initialisiert rotation mit new Basis(Up,Hash(x,z,k+5)*Tau).Scaled(new…
                tufts.Add(new(rotation,new(px,(float)(shown?.Sample(px,pz)??0),pz)));  // ↳ Ergänzt new(rotation,new(px,(float)… in tufts
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Run
        for(int z=-Border;z<Border;z++)for(int x=-Border;x<Border;x++){  // ↳ Wiederholt den Schritt, solange z<Border
            if(!OpenCell(x,z))continue;  // ↳ Wechselt zum nächsten Durchlauf, falls !OpenCell(x,z)
            drift=false;  // ↳ Setzt drift auf false
            Run(x,z,-1,0);Run(x,z,1,0);Run(x,z,0,-1);Run(x,z,0,1);  // ↳ Ruft Run auf
        }  // ↳ Ende von Zählschleife
        if(fringeMesh.InstanceCount<tufts.Count)fringeMesh.InstanceCount=tufts.Count+128;  // ↳ Setzt fringeMesh.InstanceCount auf tufts.Count+128, falls fringeMesh.InstanceCount<tufts.Count
        RootedFringe=true;  // ↳ Setzt RootedFringe auf true
        foreach(var group in wildflowers){  // ↳ Verarbeitet jedes group aus wildflowers
            foreach(var placement in group.Poses){  // ↳ Verarbeitet jedes placement aus group.Poses
                var p=placement.Origin;  // ↳ Initialisiert p mit placement.Origin
                RootedFringe&=p.IsFinite()&&OpenCell((int)Floor(p.X),(int)Floor(p.Z));  // ↳ Aktualisiert RootedFringe über &= mit p.IsFinite()&&OpenCell((int…
            }  // ↳ Ende von Schleife über group.Poses
            group.Upload();  // ↳ Ruft group.Upload auf
        }  // ↳ Ende von Schleife über wildflowers
        for(int i=0;i<tufts.Count;i++){  // ↳ Wiederholt den Schritt, solange i<tufts.Count
            var p=tufts[i].Origin;  // ↳ Initialisiert p mit tufts[i].Origin
            RootedFringe&=OpenCell((int)Floor(p.X),(int)Floor(p.Z))&&p.IsFinite();  // ↳ Aktualisiert RootedFringe über &= mit OpenCell((int)Floor(p.X),(int…
            fringeMesh.SetInstanceTransform(i,tufts[i]);  // ↳ Ruft fringeMesh.SetInstanceTransform auf
        }  // ↳ Ende von Zählschleife
        fringeMesh.VisibleInstanceCount=tufts.Count;  // ↳ Setzt fringeMesh.VisibleInstanceCoun… auf tufts.Count
        fringeNode.Visible=tufts.Count>0;  // ↳ Setzt fringeNode.Visible auf tufts.Count>0
        FringeUpdates++;  // ↳ Erhöht FringeUpdates um eins
    }  // ↳ Ende von GrowEdges

    // Each variant has two cheaper index buffers on the same stem positions.
    // Alpha carries a growth phase per tuft or a flower head mask.
    static Geometry GrassClump(Random random,bool flowers,int form,bool margin=false)  // ↳ Definiert GrassClump mit Rückgabetyp Geometry
    {  // ↳ Beginn von GrassClump
        var m=new Geometry();  // ↳ Initialisiert m mit ein neues Objekt vom Typ Geometry
        float Next(float a,float b)=>a+(b-a)*random.NextSingle();  // ↳ Definiert die lokale Funktion Next
        const float turn=2.399963f;  // ↳ Initialisiert turn mit 2.399963f
        var leaf=new Color("759448");  // ↳ Initialisiert leaf mit ein neues Objekt vom Typ Color
        void Blade(Vector3 start,Vector3 run,float h,float width,Color ink,bool far,bool outline,float phase)  // ↳ Definiert die lokale Funktion Blade
        {  // ↳ Beginn von Blade
            Vector3 outwards=run.Normalized(),side=outwards.Cross(Up);  // ↳ Legt outwards, side vom Typ Vector3 an
            var ridge=start+Up*(h*.65f)+run*.26f;  // ↳ Initialisiert ridge mit start+Up*(h*.65f)+run*.26f
            var tip=start+Up*h+run;  // ↳ Initialisiert tip mit start+Up*h+run
            var n=(Up*.51f-outwards).Normalized();  // ↳ Initialisiert n mit (Up*.51f-outwards).Normalized()
            var crease=ridge-outwards*(width*.31f);  // ↳ Initialisiert crease mit ridge-outwards*(width*.31f)
            int b=m.Add(start-side*width,n,Tint(ink,.43f,phase));  // ↳ Initialisiert b mit m.Add(start-side*width,n,Tint(ink,.43f…
            m.Add(start+side*width,n,Tint(ink,.5f,phase));  // ↳ Ergänzt start+side*width in m
            m.Add(ridge+side*(width*.78f),(n+side*.36f).Normalized(),Tint(ink,.93f,phase));  // ↳ Ergänzt ridge+side*(width*.78f) in m
            m.Add(ridge-side*(width*.78f),(n-side*.36f).Normalized(),Tint(ink,.85f,phase));  // ↳ Ergänzt ridge-side*(width*.78f) in m
            m.Add(tip,(Up-outwards*.3f).Normalized(),Tint(ink,1.27f,phase));  // ↳ Ergänzt tip in m
            m.Add(crease,n,Tint(ink,1.17f,phase));  // ↳ Ergänzt crease in m
            m.Face(b,b+1,b+5);m.Face(b+1,b+2,b+5);m.Face(b,b+5,b+3);  // ↳ Ruft m.Face auf
            m.Face(b+3,b+5,b+4);m.Face(b+5,b+2,b+4);  // ↳ Ruft m.Face auf
            if(far)m.Far(b,b+1,b+4);  // ↳ Ruft m.Far auf, falls far
            if(outline)m.Horizon(b,b+1,b+4);  // ↳ Ruft m.Horizon auf, falls outline
        }  // ↳ Ende von Blade
        void Stem(Vector3 foot,Vector3 tip,float width,Color c,float phase,bool far,bool outline)  // ↳ Definiert die lokale Funktion Stem
        {  // ↳ Beginn von Stem
            var side=(tip-foot).Normalized().Cross(Vector3.Back).Normalized();  // ↳ Initialisiert side mit (tip-foot).Normalized().Cross(Vector3.Back…
            var w=side*width;  // ↳ Initialisiert w mit side*width
            int b=m.Add(foot-w,Up,Tint(c,.6f,phase));  // ↳ Initialisiert b mit m.Add(foot-w,Up,Tint(c,.6f,phase))
            m.Add(foot+w,Up,Tint(c,.69f,phase));  // ↳ Ergänzt foot+w in m
            m.Add(tip+w*.53f,Up,Tint(c,1.07f,phase));  // ↳ Ergänzt tip+w*.53f in m
            m.Add(tip-w*.53f,Up,Tint(c,.92f,phase));  // ↳ Ergänzt tip-w*.53f in m
            m.Quad(b,b+1,b+2,b+3);  // ↳ Ruft m.Quad auf
            if(far){m.Far(b,b+1,b+2);m.Far(b,b+2,b+3);}  // ↳ Führt den Zweig aus, wenn far
            if(outline){m.Horizon(b,b+1,b+2);m.Horizon(b,b+2,b+3);}  // ↳ Führt den Zweig aus, wenn outline
        }  // ↳ Ende von Stem
        void Clover(Vector3 foot,float a,float phase)  // ↳ Definiert die lokale Funktion Clover
        {  // ↳ Beginn von Clover
            var start=foot+Radial(a)*.021f+Up*Next(.032f,.079f);  // ↳ Initialisiert start mit foot+Radial(a)*.021f+Up*Next(.032f,.079f)
            Stem(foot,start,.0023f,leaf,phase,false,false);  // ↳ Ruft Stem auf
            var green=new Color("50803e");  // ↳ Initialisiert green mit ein neues Objekt vom Typ Color
            for(int j=0;j<3;j++){  // ↳ Wiederholt den Schritt, solange j<3
                var d=Radial(j*Tau/3+a);  // ↳ Initialisiert d mit Radial(j*Tau/3+a)
                float r=Next(.032f,.048f);  // ↳ Initialisiert r mit Next(.032f,.048f)
                var w=d.Cross(Up)*r;  // ↳ Initialisiert w mit d.Cross(Up)*r
                int b=m.Add(start,Up,Tint(green,.57f,phase));  // ↳ Initialisiert b mit m.Add(start,Up,Tint(green,.57f,phase))
                foreach(float t in new[]{.42f,.77f,1f}){  // ↳ Verarbeitet jedes t aus new[]{.42f,.77f,1f}
                    var center=start+d*(r*t)+Up*(r*.23f*t*t);  // ↳ Initialisiert center mit start+d*(r*t)+Up*(r*.23f*t*t)
                    var rim=w*(t==1?.25f:.43f);  // ↳ Initialisiert rim mit w*(t==1?.25f:.43f)
                    var marking=t==.77f?new Color("97b35f"):green;  // ↳ Initialisiert marking mit je nach t==.77f entweder new Color… oder green
                    m.Add(center-rim+Up*.005f,(Up-w*5).Normalized(),Tint(marking,1.07f,phase));  // ↳ Ergänzt center-rim+Up*.005f in m
                    m.Add(center-d*(t==1?.005f:.002f),Up,Tint(marking,.85f,phase));  // ↳ Ergänzt center-d*(t==1?.005f:.002f) in m
                    m.Add(center+rim+Up*.005f,(Up+w*5).Normalized(),Tint(marking,1.03f,phase));  // ↳ Ergänzt center+rim+Up*.005f in m
                }  // ↳ Ende von Schleife über new[]{.42f,.77f,1f}
                m.Face(b,b+1,b+2);m.Face(b,b+2,b+3);  // ↳ Ruft m.Face auf
                for(int k=b+1;k<=b+4;k+=3){m.Quad(k,k+1,k+4,k+3);m.Quad(k+1,k+2,k+5,k+4);}  // ↳ Wiederholt den Schritt, solange k<=b+4
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Clover
        // Cow parsley. The small heads sit on separate spokes of the same
        // umbel. Keep the primary rays and the outer silhouette in the LODs.
        void Umbel(Vector3 foot,float a,int index){  // ↳ Definiert die lokale Funktion Umbel
            var lean=Radial(a)*Next(.047f,.144f);  // ↳ Initialisiert lean mit Radial(a)*Next(.047f,.144f)
            var elbow=foot+Up*Next(.22f,.39f)+lean*.39f;  // ↳ Initialisiert elbow mit foot+Up*Next(.22f,.39f)+lean*.39f
            var crown=elbow+Up*Next(.079f,.202f)+lean;  // ↳ Initialisiert crown mit elbow+Up*Next(.079f,.202f)+lean
            var green=new Color("547338");  // ↳ Initialisiert green mit ein neues Objekt vom Typ Color
            Stem(foot,elbow,.0056f,green,0,true,index==0);  // ↳ Ruft Stem auf
            Stem(elbow,crown,.0041f,green,0,true,index==0);  // ↳ Ruft Stem auf
            for(int j=0;j<4;j++){  // ↳ Wiederholt den Schritt, solange j<4
                var start=foot.Lerp(elbow,.18f+.227f*j);  // ↳ Initialisiert start mit foot.Lerp(elbow,.18f+.227f*j)
                var d=Radial(a+j*turn);  // ↳ Initialisiert d mit Radial(a+j*turn)
                var axis=d*Next(.109f,.196f)+Up*Next(.04f,.147f);  // ↳ Initialisiert axis mit d*Next(.109f,.196f)+Up*Next(.04f,.147f)
                Stem(start,start+axis,.0028f,green,0,j==1,false);  // ↳ Ruft Stem auf
                var side=d.Cross(Up);  // ↳ Initialisiert side mit d.Cross(Up)
                for(int pair=0;pair<5;pair++){  // ↳ Wiederholt den Schritt, solange pair<5
                    var stem=start+axis*(.14f+pair*.149f);  // ↳ Initialisiert stem mit start+axis*(.14f+pair*.149f)
                    for(int sign=-1;sign<=1;sign+=2){  // ↳ Wiederholt den Schritt, solange sign<=1
                        var end=stem+(side*sign+d*.59f)*(.053f-.006f*pair)+Up*.016f;  // ↳ Initialisiert end mit stem+(side*sign+d*.59f)*(.053f-.006f*pair)…
                        var tone=Tint(green,Next(.74f,1.31f),0);  // ↳ Initialisiert tone mit Tint(green,Next(.74f,1.31f),0)
                        var width=d*(.012f-pair*.0014f);  // ↳ Initialisiert width mit d*(.012f-pair*.0014f)
                        int b=m.Add(stem,Up,Tint(green,.52f,0));  // ↳ Initialisiert b mit m.Add(stem,Up,Tint(green,.52f,0))
                        var mid=stem.Lerp(end,.61f)+Up*.014f;  // ↳ Initialisiert mid mit stem.Lerp(end,.61f)+Up*.014f
                        m.Add(mid-width,Up,tone);  // ↳ Ergänzt mid-width in m
                        m.Add(mid+width,Up,tone);  // ↳ Ergänzt mid+width in m
                        m.Add(end,(Up+d*.48f).Normalized(),Tint(tone,1.23f,0));  // ↳ Ergänzt end in m
                        m.Face(b,b+1,b+2);m.Face(b+1,b+3,b+2);  // ↳ Ruft m.Face auf
                        if(pair%2==0)m.Far(b,b+1,b+3);  // ↳ Ruft m.Far auf, falls pair%2==0
                    }  // ↳ Ende von Zählschleife
                }  // ↳ Ende von Zählschleife
            }  // ↳ Ende von Zählschleife
            float radius=Next(.061f,.097f);  // ↳ Initialisiert radius mit Next(.061f,.097f)
            var skew=Radial(Next(0,Tau));  // ↳ Initialisiert skew mit Radial(Next(0,Tau))
            for(int j=0;j<11;j++){  // ↳ Wiederholt den Schritt, solange j<11
                var ray=Radial(a+j*turn);  // ↳ Initialisiert ray mit Radial(a+j*turn)
                float r=radius*Sqrt((j+.36f)/11);  // ↳ Initialisiert r mit radius*Sqrt((j+.36f)/11)
                var head=crown+ray*r+Up*(.059f+.013f*ray.Dot(skew)-r*r*2.7f);  // ↳ Initialisiert head mit crown+ray*r+Up*(.059f+.013f*ray.Dot(skew…
                Stem(crown,head,.0018f,green,0,j%3==0,false);  // ↳ Ruft Stem auf
                float spread=Next(.016f,.03f);  // ↳ Initialisiert spread mit Next(.016f,.03f)
                int eye=m.Add(head,Up,new("eee1b6"));  // ↳ Initialisiert eye mit m.Add(head,Up,new("eee1b6"))
                for(int q=0;q<7;q++){  // ↳ Wiederholt den Schritt, solange q<7
                    var axis=Radial(a+q*Tau/7);  // ↳ Initialisiert axis mit Radial(a+q*Tau/7)
                    float h=Next(.002f,.011f);  // ↳ Initialisiert h mit Next(.002f,.011f)
                    var tip=head+axis*spread+Up*h;  // ↳ Initialisiert tip mit head+axis*spread+Up*h
                    var width=axis.Cross(Up)*(.46f*spread);  // ↳ Initialisiert width mit axis.Cross(Up)*(.46f*spread)
                    var ink=new Color(q%3==1?"eee9db":"fffcec");  // ↳ Initialisiert ink mit ein neues Objekt vom Typ Color
                    m.Add(tip-width,Up,ink);m.Add(tip+width,Up,ink);  // ↳ Ergänzt tip-width in m
                    m.Face(eye,eye+1+2*q,eye+2+2*q);  // ↳ Ruft m.Face auf
                }  // ↳ Ende von Zählschleife
                m.Far(eye+1,eye+5,eye+9);m.Far(eye+1,eye+9,eye+12);  // ↳ Ruft m.Far auf
                if(index==0||j%2==1)m.Horizon(eye+1,eye+5,eye+10);  // ↳ Ruft m.Horizon auf, falls index==0||j%2==1
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Umbel
        if(flowers&&margin&&form==Lavender){  // ↳ Führt den Zweig aus, wenn flowers&&margin&&form==Lavender
            // Silvery opposite leaves below compact spikes. A tapered core
            // carries the colour through both LODs as the small lips drop out.
            var grey=new Color("7c987e");  // ↳ Initialisiert grey mit ein neues Objekt vom Typ Color
            for(int i=0;i<7;i++){  // ↳ Wiederholt den Schritt, solange i<7
                float a=i*turn+Next(-.22f,.22f);  // ↳ Initialisiert a mit i*turn+Next(-.22f,.22f)
                var ray=Radial(a);  // ↳ Initialisiert ray mit Radial(a)
                float spread=Sqrt(i/7f);  // ↳ Initialisiert spread mit Sqrt(i/7f)
                var root=ray*(spread*.082f)-Up*.009f;  // ↳ Initialisiert root mit ray*(spread*.082f)-Up*.009f
                var tip=root+Up*(Next(.522f,.603f)-.166f*spread)+ray*(.132f*spread);  // ↳ Initialisiert tip mit root+Up*(Next(.522f,.603f)-.166f*spread)…
                var baseBud=root.Lerp(tip,.69f);  // ↳ Initialisiert baseBud mit root.Lerp(tip,.69f)
                bool outline=i%2==0;  // ↳ Initialisiert outline mit i%2==0
                Stem(root,baseBud,.0048f,grey,0,true,outline);  // ↳ Ruft Stem auf
                for(int pair=0;pair<3;pair++){  // ↳ Wiederholt den Schritt, solange pair<3
                    var node=root.Lerp(baseBud,.09f+pair*.203f);  // ↳ Initialisiert node mit root.Lerp(baseBud,.09f+pair*.203f)
                    var d=Radial(a+pair*PI*.5f);  // ↳ Initialisiert d mit Radial(a+pair*PI*.5f)
                    for(int sign=-1;sign<=1;sign+=2)  // ↳ Wiederholt den Schritt, solange sign<=1
                        Blade(node,d*(sign*Next(.059f,.114f)),Next(.061f,.13f),  // ↳ Ruft Blade auf
                            .011f,grey,pair==1,outline&&pair==1,0);  // ↳ Übergibt .011f
                }  // ↳ Ende von Zählschleife
                int start=m.Add(baseBud,Up,new("51365e"));  // ↳ Initialisiert start mit m.Add(baseBud,Up,new("51365e"))
                var middle=baseBud.Lerp(tip,.44f);  // ↳ Initialisiert middle mit baseBud.Lerp(tip,.44f)
                for(int k=0;k<4;k++){  // ↳ Wiederholt den Schritt, solange k<4
                    var n=Radial(a+k*PI*.5f);  // ↳ Initialisiert n mit Radial(a+k*PI*.5f)
                    m.Add(middle+n*.023f,(n+Up*.44f).Normalized(),new("8258c0"));  // ↳ Ergänzt middle+n*.023f in m
                }  // ↳ Ende von Zählschleife
                int peak=m.Add(tip,Up,new("b180e1"));  // ↳ Initialisiert peak mit m.Add(tip,Up,new("b180e1"))
                for(int k=0;k<4;k++){  // ↳ Wiederholt den Schritt, solange k<4
                    int u=start+1+k,v=start+1+(k+1)%4;  // ↳ Legt u, v vom Typ int an
                    m.Face(start,u,v);m.Face(peak,v,u);  // ↳ Ruft m.Face auf
                    m.Far(start,u,v);m.Far(peak,v,u);  // ↳ Ruft m.Far auf
                    if(outline){m.Horizon(start,u,v);m.Horizon(peak,v,u);}  // ↳ Führt den Zweig aus, wenn outline
                }  // ↳ Ende von Zählschleife
                for(int tier=0;tier<5;tier++){  // ↳ Wiederholt den Schritt, solange tier<5
                    var at=baseBud.Lerp(tip,.06f+tier*.18f);  // ↳ Initialisiert at mit baseBud.Lerp(tip,.06f+tier*.18f)
                    for(int k=0;k<3;k++){  // ↳ Wiederholt den Schritt, solange k<3
                        var d=Radial(a+k*Tau/3+tier*1.04f);  // ↳ Initialisiert d mit Radial(a+k*Tau/3+tier*1.04f)
                        var side=d.Cross(Up)*.011f;  // ↳ Initialisiert side mit d.Cross(Up)*.011f
                        var lip=at+Up*.014f+d*(.029f-tier*.0026f);  // ↳ Initialisiert lip mit at+Up*.014f+d*(.029f-tier*.0026f)
                        int b=m.Add(at,d,new("553e80"));  // ↳ Initialisiert b mit m.Add(at,d,new("553e80"))
                        var purple=Tint(new("895bca"),Next(.86f,1.08f),1);  // ↳ Initialisiert purple mit Tint(new("895bca"),Next(.86f,1.08f),1)
                        m.Add(lip-side,Up,purple);m.Add(lip+Up*.018f,d,new("bb84f1"));  // ↳ Ergänzt lip-side in m
                        m.Add(lip+side,Up,purple);  // ↳ Ergänzt lip+side in m
                        m.Quad(b,b+1,b+2,b+3);  // ↳ Ruft m.Quad auf
                    }  // ↳ Ende von Zählschleife
                }  // ↳ Ende von Zählschleife
            }  // ↳ Ende von Zählschleife
        }else if(flowers&&margin&&form==3){  // ↳ Ende von Bedingung flowers&&margin&&form==Lavender
            for(int i=0;i<4;i++)Umbel(Radial(turn*i)*Next(.037f,.188f)-Up*.008f,Next(0,Tau),i);  // ↳ Wiederholt den Schritt, solange i<4
        }else if(flowers&&margin&&form==2){  // ↳ Ende von Bedingung flowers&&margin&&form==3
            // Slender whorls on arching meadow sage. Build each flower lip
            // around its calyx and preserve the individual spikes at distance.
            for(int i=0;i<9;i++){  // ↳ Wiederholt den Schritt, solange i<9
                var direction=Radial(i*turn+Next(-.28f,.28f));  // ↳ Initialisiert direction mit Radial(i*turn+Next(-.28f,.28f))
                var foot=direction*Next(.012f,.114f)-Up*.008f;  // ↳ Initialisiert foot mit direction*Next(.012f,.114f)-Up*.008f
                var tip=foot+Up*Next(.339f,.704f)+direction*Next(.056f,.163f);  // ↳ Initialisiert tip mit foot+Up*Next(.339f,.704f)+direction*Next(…
                Stem(foot,tip,.0043f,leaf,0,true,i%2==0);  // ↳ Ruft Stem auf
                for(int j=0;j<5;j++)  // ↳ Wiederholt den Schritt, solange j<5
                    Blade(foot.Lerp(tip,.058f*j),Radial(j*turn+i)*Next(.064f,.123f),Next(.051f,.146f),Next(.009f,.019f),new("687541"),false,false,0);  // ↳ Ruft Blade auf
                for(int j=0;j<8;j++){  // ↳ Wiederholt den Schritt, solange j<8
                    float r=.029f-j*.00179f;  // ↳ Initialisiert r mit .029f-j*.00179f
                    var at=foot.Lerp(tip,.621f+j*.053f);  // ↳ Initialisiert at mit foot.Lerp(tip,.621f+j*.053f)
                    for(int k=0;k<3;k++){  // ↳ Wiederholt den Schritt, solange k<3
                        var d=Radial(k*Tau/3+j*1.029f+i);  // ↳ Initialisiert d mit Radial(k*Tau/3+j*1.029f+i)
                        var w=d.Cross(Up)*r*.38f;  // ↳ Initialisiert w mit d.Cross(Up)*r*.38f
                        var lip=at+Up*(.009f+j*.00081f)+d*r;  // ↳ Initialisiert lip mit at+Up*(.009f+j*.00081f)+d*r
                        var ink=Tint(new Color(k==1?"8852b2":"67469c"),Next(.86f,1.22f),1);  // ↳ Initialisiert ink mit Tint(new Color(k==1?"8852b2":"67469c")…
                        int b=m.Add(at-Up*.007f,d,new("553457"));  // ↳ Initialisiert b mit m.Add(at-Up*.007f,d,new("553457"))
                        m.Add(lip-w,(Up+d*.11f).Normalized(),ink);  // ↳ Ergänzt lip-w in m
                        m.Add(lip+Up*.016f,d,new("c0a3ed"));  // ↳ Ergänzt lip+Up*.016f in m
                        m.Add(lip+w,(Up+d*.11f).Normalized(),ink);  // ↳ Ergänzt lip+w in m
                        m.Quad(b,b+1,b+2,b+3);  // ↳ Ruft m.Quad auf
                        if(k==0||j%2==1)m.Far(b,b+1,b+3);  // ↳ Ruft m.Far auf, falls k==0||j%2==1
                        if(k==0&&j%2==0)m.Horizon(b,b+1,b+3);  // ↳ Ruft m.Horizon auf, falls k==0&&j%2==0
                    }  // ↳ Ende von Zählschleife
                }  // ↳ Ende von Zählschleife
            }  // ↳ Ende von Zählschleife
        }else if(flowers){  // ↳ Ende von Bedingung flowers&&margin&&form==2
            int heads=margin?form==0?5:9:3+form%3;  // ↳ Initialisiert heads mit je nach margin entweder form==0?5:9 oder 3+form%3
            for(int i=0;i<heads;i++){  // ↳ Wiederholt den Schritt, solange i<heads
                float a=i*turn+Next(-.51f,.51f);  // ↳ Initialisiert a mit i*turn+Next(-.51f,.51f)
                int type=margin?form==0?3:0:(form+(i==2?1:0))%3;  // ↳ Initialisiert type mit je nach margin entweder form==0?3:0 oder (form+(i==2?1:0)…
                var foot=Radial(a)*Next(.06f,.261f)-Up*.009f;  // ↳ Initialisiert foot mit Radial(a)*Next(.06f,.261f)-Up*.009f
                var stalk=foot+Up*(margin?Next(.193f,.604f):Next(.169f,.313f))+Radial(a)*.073f;  // ↳ Initialisiert stalk mit foot+Up*(margin?Next(.193f,.604f):Next(…
                bool outline=margin||i<2;  // ↳ Initialisiert outline mit margin||i<2
                Stem(foot,stalk,.0032f,leaf,0,true,outline);  // ↳ Ruft Stem auf
                for(int j=0;j<3;j++)  // ↳ Wiederholt den Schritt, solange j<3
                    Blade(foot.Lerp(stalk,.17f*j),Radial(a+j*turn)*Next(.043f,.082f),Next(.03f,.08f),.012f,leaf,false,false,0);  // ↳ Ruft Blade auf
                var n=(Up+Radial(a)*Next(.1f,.68f)).Normalized();  // ↳ Initialisiert n mit (Up+Radial(a)*Next(.1f,.68f)).Normalized()
                var u=n.Cross(Vector3.Back).Normalized();  // ↳ Initialisiert u mit n.Cross(Vector3.Back).Normalized()
                var v=n.Cross(u);  // ↳ Initialisiert v mit n.Cross(u)
                var petal=new Color(type==3?i%2==0?"e1371a":"ed4d26":type==0?"fff9ec":type==1?"ffca36":"8892e4");  // ↳ Initialisiert petal mit ein neues Objekt vom Typ Color
                var pollen=new Color(type==3?"4b252a":type==2?"514e80":"d88422");  // ↳ Initialisiert pollen mit ein neues Objekt vom Typ Color
                int count=type==3?5:type==0?13:type==1?5:9;  // ↳ Initialisiert count mit je nach type==3 entweder 5 oder type==0?13:type=…
                float r=Next(.029f,.058f)*(type==3?1.36f:type==1?.77f:1);  // ↳ Initialisiert r mit Next(.029f,.058f)*(type==3?1.36f:type==1?…
                int disc=m.Add(stalk+n*.009f,n,new(type==3?"32191b":type==2?"47375d":"ffb637"));  // ↳ Initialisiert disc mit m.Add(stalk+n*.009f,n,new(type=…
                for(int j=0;j<count;j++){  // ↳ Wiederholt den Schritt, solange j<count
                    float t=(j+Next(-.056f,.056f))*Tau/count;  // ↳ Initialisiert t mit (j+Next(-.056f,.056f))*Tau/count
                    var d=u*Cos(t)+v*Sin(t);  // ↳ Initialisiert d mit u*Cos(t)+v*Sin(t)
                    var side=d.Cross(n)*(r*(type==3?.63f:type==1?.54f:.19f));  // ↳ Initialisiert side mit d.Cross(n)*(r*(type==3?.63f:type==1?.54f:…
                    var tip=stalk+d*r+n*(type==3?Next(.016f,.038f):Next(.001f,.014f));  // ↳ Initialisiert tip mit stalk+d*r+n*(type==3?Next(.016f,.038f…
                    var fold=stalk.Lerp(tip,.64f)+n*(type==1?-.004f:.006f);  // ↳ Initialisiert fold mit stalk.Lerp(tip,.64f)+n*(type==1?-.004f:…
                    int b=m.Add(stalk+d*(r*.25f)+n*.005f,n,pollen);  // ↳ Initialisiert b mit m.Add(stalk+d*(r*.25f)+n*.005f,n,pollen)
                    m.Add(fold-side,(n-d*.3f).Normalized(),petal);  // ↳ Ergänzt fold-side in m
                    m.Add(fold+side,(n+d*.3f).Normalized(),petal);  // ↳ Ergänzt fold+side in m
                    m.Add(tip-side*.72f,n,petal);  // ↳ Ergänzt tip-side*.72f in m
                    m.Add(tip+d*(type==2?-.006f:.003f),n,petal);  // ↳ Ergänzt tip+d*(type==2?-.006f:.003f) in m
                    m.Add(tip+side*.72f,n,petal);  // ↳ Ergänzt tip+side*.72f in m
                    m.Face(b,b+1,b+2);m.Quad(b+1,b+3,b+4,b+2);m.Face(b+2,b+4,b+5);  // ↳ Ruft m.Face auf
                    m.Face(disc,b,disc+1+((j+1)%count)*6);  // ↳ Ruft m.Face auf
                    m.Far(disc,b+3,b+5);  // ↳ Ruft m.Far auf
                    if(!margin&&outline&&(type==1||j%2==0))m.Horizon(disc,b+3,b+5);  // ↳ Ruft m.Horizon auf, falls !margin&&outline&&(type==1||j%2==0)
                }  // ↳ Ende von Zählschleife
                if(margin){  // ↳ Führt den Zweig aus, wenn margin
                    // Closed outlines instead of isolated petals in the last LOD.
                    int Tip(int j)=>disc+5+6*(j*count/5);  // ↳ Definiert die lokale Funktion Tip
                    for(int j=1;j<4;j++)m.Horizon(Tip(0),Tip(j),Tip(j+1));  // ↳ Wiederholt den Schritt, solange j<4
                }  // ↳ Ende von Bedingung margin
            }  // ↳ Ende von Zählschleife
        }else{  // ↳ Ende von Bedingung flowers
            int count=margin?6:10+form%4;  // ↳ Initialisiert count mit je nach margin entweder 6 oder 10+form%4
            for(int i=0;i<count;i++){  // ↳ Wiederholt den Schritt, solange i<count
                float a=i*turn+Next(-.29f,.29f),phase=Next(0,.99f);  // ↳ Legt a, phase vom Typ float an
                var foot=Radial(a)*((margin?.044f:.096f)*Sqrt(i))-Up*(margin?.012f:.009f);  // ↳ Initialisiert foot mit Radial(a)*((margin?.044f:.096f)*Sqrt(i)…
                var ink=new Color((i+form)%4==0?"97a750":form%2==0?"708f41":"628847");  // ↳ Initialisiert ink mit ein neues Objekt vom Typ Color
                var hue=Tint(ink,Next(.74f,1.09f));  // ↳ Initialisiert hue mit Tint(ink,Next(.74f,1.09f))
                float h=Next(.095f,.263f)*(i==1?1.32f:1);  // ↳ Initialisiert h mit Next(.095f,.263f)*(i==1?1.32f:1)
                int blades=3+(i+form)%3;  // ↳ Initialisiert blades mit 3+(i+form)%3
                for(int j=0;j<blades;j++){  // ↳ Wiederholt den Schritt, solange j<blades
                    var dir=Radial(j*turn+a*.67f);  // ↳ Initialisiert dir mit Radial(j*turn+a*.67f)
                    var p=foot+dir*.012f;  // ↳ Initialisiert p mit foot+dir*.012f
                    Blade(p,dir*Next(.035f,.101f),h*Next(.45f,1.14f),Next(.006f,.015f),hue,j<2,j==0,phase);  // ↳ Ruft Blade auf
                }  // ↳ Ende von Zählschleife
                if(!margin&&i==1&&form!=2){  // ↳ Führt den Zweig aus, wenn !margin&&i==1&&form!=2
                    var end=foot+Up*(h*1.23f)+Radial(a)*.042f;  // ↳ Initialisiert end mit foot+Up*(h*1.23f)+Radial(a)*.042f
                    var husk=new Color(form%2==0?"bdac6c":"a1ac64");  // ↳ Initialisiert husk mit ein neues Objekt vom Typ Color
                    Stem(foot,end,.0036f,husk,phase,true,false);  // ↳ Ruft Stem auf
                    for(int j=0;j<8;j++){  // ↳ Wiederholt den Schritt, solange j<8
                        var p=end.Lerp(foot,.029f*j);  // ↳ Initialisiert p mit end.Lerp(foot,.029f*j)
                        var d=Radial(j*turn);  // ↳ Initialisiert d mit Radial(j*turn)
                        var seed=p+d*(form%2==0?.005f:.007f+.003f*j)+Up*Next(.012f,.026f);  // ↳ Initialisiert seed mit p+d*(form%2==0?.005f:.007f+.003f*j)…
                        Blade(p,d*(seed-p).Dot(d),seed.Y-p.Y,.004f,husk,j%2==0,false,phase);  // ↳ Ruft Blade auf
                    }  // ↳ Ende von Zählschleife
                }  // ↳ Ende von Bedingung !margin&&i==1&&form!=2
            }  // ↳ Ende von Zählschleife
            // Ribwort grows as scattered basal rosettes between grass
            // clumps. The petiole, lamina and flower stems use one motion
            // phase and the same cut height as the neighbouring sward.
            if(!margin&&form is 1 or 3 or 5){  // ↳ Führt den Zweig aus, wenn !margin&&form is 1 or 3 or 5
                var herbs=new Random(4073+form*811);  // ↳ Initialisiert herbs mit ein neues Objekt vom Typ Random
                float H()=>herbs.NextSingle();  // ↳ Definiert die lokale Funktion H
                int plants=form==1?3:1;  // ↳ Initialisiert plants mit je nach form==1 entweder 3 oder 1
                for(int p=0;p<plants;p++){  // ↳ Wiederholt den Schritt, solange p<plants
                    var centre=Radial(turn*p+.39f)*(.127f+.093f*H())-Up*.009f;  // ↳ Initialisiert centre mit Radial(turn*p+.39f)*(.127f+.093f*H())-Up*…
                    var green=new Color("376238").Lerp(new Color("709434"),H()*.82f);  // ↳ Initialisiert green mit new Color("376238").Lerp(new Color…
                    float phase=H(),angle=H()*Tau;  // ↳ Legt phase, angle vom Typ float an
                    for(int j=0;j<8;j++){  // ↳ Wiederholt den Schritt, solange j<8
                        var d=Radial(j*turn+angle+.69f*H());  // ↳ Initialisiert d mit Radial(j*turn+angle+.69f*H())
                        var side=d.Cross(Up);  // ↳ Initialisiert side mit d.Cross(Up)
                        float spread=.073f+H()*.103f;  // ↳ Initialisiert spread mit .073f+H()*.103f
                        float length=.067f+H()*.123f;  // ↳ Initialisiert length mit .067f+H()*.123f
                        float w=.011f+H()*.018f;  // ↳ Initialisiert w mit .011f+H()*.018f
                        float droop=j*.004f+H()*.03f;  // ↳ Initialisiert droop mit j*.004f+H()*.03f
                        var n=(Up*.83f-d*.41f).Normalized();  // ↳ Initialisiert n mit (Up*.83f-d*.41f).Normalized()
                        int root=m.Add(centre,n,Tint(green,.42f,phase));  // ↳ Initialisiert root mit m.Add(centre,n,Tint(green,.42f,phase))
                        for(int k=0;k<4;k++){  // ↳ Wiederholt den Schritt, solange k<4
                            float t=.19f+.217f*k;  // ↳ Initialisiert t mit .19f+.217f*k
                            float width=w*(k switch{0=>.33f,1=>.87f,2=>1f,_=>.57f});  // ↳ Initialisiert width mit w*(k switch{0=>.33f,1=>.87f,2=>1f,_=>.57f}…
                            var mid=centre+d*(spread*t)+Up*(length*t+Sin(PI*t)*droop);  // ↳ Initialisiert mid mit centre+d*(spread*t)+Up*(length*t+Sin(PI*t…
                            var edge=mid+Up*(width*.24f);  // ↳ Initialisiert edge mit mid+Up*(width*.24f)
                            int v=m.Add(edge-side*width,(n+side*.317f).Normalized(),Tint(green,.61f+.47f*t,phase));  // ↳ Initialisiert v mit m.Add(edge-side*width,(n+side*.317f)…
                            m.Add(mid,n,Tint(green,.764f+.55f*t,phase));  // ↳ Ergänzt mid in m
                            m.Add(edge+side*width,(n-side*.29f).Normalized(),Tint(green,.54f+.59f*t,phase));  // ↳ Ergänzt edge+side*width in m
                            if(k==0){m.Face(root,v,v+1);m.Face(root,v+1,v+2);}  // ↳ Führt den Zweig aus, wenn k==0
                            else{m.Quad(v-3,v-2,v+1,v);m.Quad(v-2,v-1,v+2,v+1);}  // ↳ Führt den Alternativzweig aus
                        }  // ↳ Ende von Zählschleife
                        int tip=m.Add(centre+d*spread+Up*length,n,Tint(green,1.08f,phase));  // ↳ Initialisiert tip mit m.Add(centre+d*spread+Up*length,n,Tint…
                        m.Face(tip-3,tip-2,tip);m.Face(tip-2,tip-1,tip);  // ↳ Ruft m.Face auf
                        if(j<5){  // ↳ Führt den Zweig aus, wenn j<5
                            m.Far(root,root+7,root+9);  // ↳ Ruft m.Far auf
                            m.Far(root+7,tip,root+9);  // ↳ Ruft m.Far auf
                        }  // ↳ Ende von Bedingung j<5
                    }  // ↳ Ende von Zählschleife
                    if(form==3){  // ↳ Führt den Zweig aus, wenn form==3
                        for(int i=0;i<3;i++){  // ↳ Wiederholt den Schritt, solange i<3
                            var stalk=centre+Up*(.264f+.112f*H())+Radial(i*turn+angle)*.067f;  // ↳ Initialisiert stalk mit centre+Up*(.264f+.112f*H())+Radial(i*turn…
                            Stem(centre,stalk,.0021f,green,phase,true,false);  // ↳ Ruft Stem auf
                            Stem(stalk-Up*.004f,stalk+Up*.051f,.008f,new("815c37"),phase,true,false);  // ↳ Ruft Stem auf
                            Stem(stalk+Up*.009f,stalk+Up*.021f,.011f,new("ebd5a5"),phase,false,false);  // ↳ Ruft Stem auf
                        }  // ↳ Ende von Zählschleife
                    }  // ↳ Ende von Bedingung form==3
                }  // ↳ Ende von Zählschleife
            }  // ↳ Ende von Bedingung !margin&&form is 1 or 3 or 5
            // A low, irregular second cohort links the taller tussocks. These
            // fine blades only belong to the closest index buffer. Giving
            // each form its own stream preserves all established roots.
            if(!margin){  // ↳ Führt den Zweig aus, wenn !margin
                // Photographed side shoots in curved, world-oriented fans.
                // Each footprint has its own direction, bow and length. They
                // share the existing wind and trampling field of the 3D blades.
                ReadOnlySpan<(int x,int y,int w,int h,int root)> shoots=[  // ↳ Initialisiert shoots mit [ (709,678,180,339,797),(430,699,202,318…
                    (709,678,180,339,797),(430,699,202,318,540),(361,28,122,294,405),  // ↳ Ergänzt den Wert für shoots
                    (549,366,187,196,667),(281,411,191,142,370),(44,697,134,316,106)];  // ↳ Ergänzt den Wert für shoots
                var fans=new Random(34367+9127*form);  // ↳ Initialisiert fans mit ein neues Objekt vom Typ Random
                for(int j=0;j<7;j++){  // ↳ Wiederholt den Schritt, solange j<7
                    var patch=shoots[(form+j)%shoots.Length];  // ↳ Initialisiert patch mit shoots[(form+j)%shoots.Length]
                    float angle=turn*j+.7f*fans.NextSingle();  // ↳ Initialisiert angle mit turn*j+.7f*fans.NextSingle()
                    var foot=Radial(angle)*(.328f*Sqrt(fans.NextSingle()))-Up*.012f;  // ↳ Initialisiert foot mit Radial(angle)*(.328f*Sqrt(fans.NextSingle(…
                    var ray=Radial(angle+fans.NextSingle()*3);  // ↳ Initialisiert ray mit Radial(angle+fans.NextSingle()*3)
                    var across=ray.Cross(Up);  // ↳ Initialisiert across mit ray.Cross(Up)
                    float len=(.117f+.142f*fans.NextSingle())*(patch.w>patch.h?.62f:1);  // ↳ Initialisiert len mit (.117f+.142f*fans.NextSingle())*(patch…
                    float phase=fans.NextSingle();  // ↳ Initialisiert phase mit fans.NextSingle()
                    float arc=len*(.14f+phase*.47f);  // ↳ Initialisiert arc mit len*(.14f+phase*.47f)
                    var ink=new Color("54712f").Lerp(new Color("90a345"),fans.NextSingle());  // ↳ Initialisiert ink mit new Color("54712f").Lerp(new Color…
                    for(int row=0;row<4;row++){  // ↳ Wiederholt den Schritt, solange row<4
                        float v=row/3f;  // ↳ Initialisiert v mit row/3f
                        for(int col=0;col<3;col++){  // ↳ Wiederholt den Schritt, solange col<3
                            float u=col*.5f;  // ↳ Initialisiert u mit col*.5f
                            float x=(patch.x+patch.w*u-patch.root)*len/patch.h;  // ↳ Initialisiert x mit (patch.x+patch.w*u-patch.root)*len/patch.h
                            var pos=foot+Up*len*v+across*x+ray*(v*v*arc+x*x*2.9f);  // ↳ Initialisiert pos mit foot+Up*len*v+across*x+ray*(v*v*arc+x*x*2…
                            var normal=(Up*(.32f+v)-ray*.65f+across*(x*4.9f)).Normalized();  // ↳ Initialisiert normal mit (Up*(.32f+v)-ray*.65f+across*(x*4.9f))…
                            int b=m.Add(pos,normal,Tint(ink,.55f+.64f*v,phase));  // ↳ Initialisiert b mit m.Add(pos,normal,Tint(ink,.55f+.64f*v…
                            m.GrassUV(new Vector2(patch.x+patch.w*u,patch.y+patch.h*(1-v))/1024f);  // ↳ Ruft m.GrassUV auf
                            if(row>0&&col>0)m.Quad(b-4,b-3,b,b-1);  // ↳ Ruft m.Quad auf, falls row>0&&col>0
                        }  // ↳ Ende von Zählschleife
                    }  // ↳ Ende von Zählschleife
                }  // ↳ Ende von Zählschleife
                var shortBlades=new Random(6517+form*733);  // ↳ Initialisiert shortBlades mit ein neues Objekt vom Typ Random
                for(int i=0;i<38;i++){  // ↳ Wiederholt den Schritt, solange i<38
                    float a=turn*i+.72f*shortBlades.NextSingle();  // ↳ Initialisiert a mit turn*i+.72f*shortBlades.NextSingle()
                    var root=Radial(a)*(.416f*Sqrt(shortBlades.NextSingle()))-Up*.007f;  // ↳ Initialisiert root mit Radial(a)*(.416f*Sqrt(shortBlades…
                    var dir=Radial(6.28f*shortBlades.NextSingle());  // ↳ Initialisiert dir mit Radial(6.28f*shortBlades.NextSingle())
                    var side=dir.Cross(Up)*(.0038f+.0067f*shortBlades.NextSingle());  // ↳ Initialisiert side mit dir.Cross(Up)*(.0038f+.0067f*shortBlades…
                    float h=.041f+.069f*shortBlades.NextSingle();  // ↳ Initialisiert h mit .041f+.069f*shortBlades.NextSingle()
                    float t=shortBlades.NextSingle();  // ↳ Initialisiert t mit shortBlades.NextSingle()
                    var tip=root+Up*h+dir*(h*(.35f+t*.42f));  // ↳ Initialisiert tip mit root+Up*h+dir*(h*(.35f+t*.42f))
                    var n=(Up*.63f-dir).Normalized();  // ↳ Initialisiert n mit (Up*.63f-dir).Normalized()
                    var green=new Color("426933").Lerp(new Color("91a548"),t);  // ↳ Initialisiert green mit new Color("426933").Lerp(new Color…
                    int k=m.Add(root-side,n,Tint(green,.42f,t));  // ↳ Initialisiert k mit m.Add(root-side,n,Tint(green,.42f,t))
                    m.Add(root+side,n,Tint(green,.53f,t));  // ↳ Ergänzt root+side in m
                    m.Add(tip,(Up-dir*.54f).Normalized(),Tint(green,1.21f,t));  // ↳ Ergänzt tip in m
                    m.Face(k,k+1,k+2);  // ↳ Ruft m.Face auf
                }  // ↳ Ende von Zählschleife
            }  // ↳ Ende von Bedingung !margin
            for(int i=0;i<(margin?1:2+form%3);i++)  // ↳ Wiederholt den Schritt, solange i<(margin?1:2+form%3)
                Clover(Radial(turn*i)*(margin?.059f:.174f)-Up*.007f,turn*i,Next(0,.99f));  // ↳ Ruft Clover auf
        }  // ↳ Ende von Alternativzweig
        return m;  // ↳ Liefert m
    }  // ↳ Ende von GrassClump
}  // ↳ Ende von Landscape
