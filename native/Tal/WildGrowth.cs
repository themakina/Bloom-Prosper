using Godot;  // ↳ Importiert Godot
using static System.MathF;  // ↳ Importiert System.MathF

namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Landscape  // ↳ Definiert die Klasse Landscape
{  // ↳ Beginn von Landscape
    // One group per occupied patch and life stage. Empty patches allocate
    // neither scene nodes nor instance buffers. Traffic uses the ground texture.
    sealed class Cohort(MultiMesh batch)  // ↳ Definiert die Klasse Cohort
    {  // ↳ Beginn von Cohort
        internal readonly List<Transform3D> Poses=[];  // ↳ Initialisiert Poses mit []
        internal int Count=>batch.VisibleInstanceCount;  // ↳ Count liefert batch.VisibleInstanceCount
        internal void Upload()  // ↳ Definiert die Aktion Upload
        {  // ↳ Beginn von Upload
            if(batch.InstanceCount<Poses.Count)batch.InstanceCount=(int)System.Numerics.BitOperations.RoundUpToPowerOf2((uint)Poses.Count);  // ↳ Setzt batch.InstanceCount auf (int)System.Numerics.BitOperations…, falls batch.InstanceCount<Poses.Count
            for(int i=0;i<Poses.Count;i++)batch.SetInstanceTransform(i,Poses[i]);  // ↳ Wiederholt den Schritt, solange i<Poses.Count
            batch.VisibleInstanceCount=Poses.Count;  // ↳ Setzt batch.VisibleInstanceCount auf Poses.Count
        }  // ↳ Ende von Upload
    }  // ↳ Ende von Cohort
    readonly Dictionary<(int Type,int X,int Z),Cohort> thickets=[];  // ↳ Initialisiert thickets mit []
    readonly (ArrayMesh Model,Material Finish)[] layers=new (ArrayMesh,Material)[5];  // ↳ Zwei weitere geteilte Modelle für Krone und Heckenkörper.
    internal int WildCount(int type)=>thickets.Where(x=>x.Key.Type==type).Sum(x=>x.Value.Count);  // ↳ Sichtbare Einträge der tatsächlich hochgeladenen Modellgruppen prüfen.
    uint landscapeSeed;  // ↳ Legt landscapeSeed vom Typ uint an
    int coverDay=-1;  // ↳ Initialisiert coverDay mit -1
    internal int Thickets=>thickets.Where(x=>x.Key.Type!=2).Sum(x=>x.Value.Count);  // ↳ Thickets liefert die Summe für thickets.Where(x=>x.Key.Type!=2)

    static Geometry Sucker(bool tree)  // ↳ Definiert Sucker mit Rückgabetyp Geometry
    {  // ↳ Beginn von Sucker
        var g=new Geometry();  // ↳ Initialisiert g mit ein neues Objekt vom Typ Geometry
        var u=Up*.96f+Vector3.Right*.046f;  // ↳ Initialisiert u mit Up*.96f+Vector3.Right*.046f
        if(tree)Limb(g,-Up*.035f,u,.028f,.005f,5);  // ↳ Ruft Limb auf, falls tree
        for(int i=0;i<7;i++){  // ↳ Wiederholt den Schritt, solange i<7
            var d=Radial(i*2.399963f);  // ↳ Initialisiert d mit Radial(i*2.399963f)
            var cross=d.Cross(Up);  // ↳ Initialisiert cross mit d.Cross(Up)
            float h=i/7f;  // ↳ Initialisiert h mit i/7f
            var p=tree?u*(.24f+.61f*h):-Up*.032f;  // ↳ Initialisiert p mit je nach tree entweder u*(.24f+.61f*h) oder -Up*.032f
            var end=tree?p+d*(.3f-.119f*h)+Up*(.22f-.113f*h):  // ↳ Initialisiert end mit je nach tree entweder p+d*(.3f-.119f*h)… oder d*(.66f-h*.51f)…
                d*(.66f-h*.51f)+Up*(.63f+.31f*h);  // ↳ Verknüpft die Teilausdrücke mit +
            Limb(g,p,end,.014f,.003f,4);  // ↳ Ruft Limb auf
            for(int k=0;k<9;k++){  // ↳ Wiederholt den Schritt, solange k<9
                var start=p.Lerp(end,.24f+.76f*k/8);  // ↳ Initialisiert start mit p.Lerp(end,.24f+.76f*k/8)
                var outward=((k%2==0?cross:-cross)+d*(.34f+k*.07f)).Normalized();  // ↳ Initialisiert outward mit ((k%2==0?cross:-cross)+d*(.34f+k*.07f))…
                var tip=start+outward*(tree?.117f:.23f)+Up*(.016f+.037f*Sin(i+k));  // ↳ Initialisiert tip mit start+outward*(tree?.117f:.23f)+Up*(.016f+…
                var mid=start.Lerp(tip,.49f)+Up*.026f;  // ↳ Initialisiert mid mit start.Lerp(tip,.49f)+Up*.026f
                var width=outward.Cross(Up)*(tree?.042f:.108f);  // ↳ Initialisiert width mit outward.Cross(Up)*(tree?.042f:.108f)
                var hue=tree?new Color("75963c"):new Color("638539");  // ↳ Initialisiert hue mit je nach tree entweder new Color… oder new Color…
                int a=g.Add(start,Up,Tint(hue,.76f,.37f));  // ↳ Initialisiert a mit g.Add(start,Up,Tint(hue,.76f,.37f))
                g.Add(mid-width,Up,Tint(hue,.99f,.72f));  // ↳ Ergänzt mid-width in g
                g.Add(tip,Up,Tint(hue,1.13f,.86f));  // ↳ Ergänzt tip in g
                g.Add(mid+width,Up,Tint(hue,.91f,.73f));  // ↳ Ergänzt mid+width in g
                g.Quad(a,a+1,a+2,a+3);  // ↳ Ruft g.Quad auf
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Zählschleife
        return g;  // ↳ Liefert g
    }  // ↳ Ende von Sucker

    static Geometry WildCrown(bool hedge){  // ↳ Ein Baum trägt seine Krone oben, eine Hecke verzweigt sich schon am Fuß.
        var g=new Geometry();var rng=new System.Random(hedge?191:313);  // ↳ Die Form bleibt unabhängig vom Spielzufall.
        var leaves=hedge?new Color("668039"):new Color("617d35");  // ↳ Geschlossene Hecken tragen etwas helleres Laub.
        if(!hedge)Limb(g,-Up*.021f,Up*.88f,.102f,.025f,7);  // ↳ Stamm bis in die oberste Blattgruppe.
        for(int k=0;k<5;k++){  // ↳ Seitliche Äste rings um die Krone.
            var dir=Radial(k*Tau/5);  // ↳ Jede Seite bekommt eine eigene Verzweigung.
            var start=hedge?-Up*.025f:Up*(.31f+.063f*k);  // ↳ Untere Äste bei Bäumen oberhalb des Stammfußes.
            var end=dir*(hedge?.32f:.39f-.025f*k)+Up*(hedge?.52f+.07f*(k%2):.60f+.046f*k);  // ↳ Bäume verjüngen sich nach oben.
            Limb(g,start,end,hedge?.043f:.053f,.014f,5);  // ↳ Der Ast endet im dichten Blattkörper.
            Crown(g,rng,end,hedge?new(.40f,.41f,.40f):new(.39f,.17f,.39f),leaves,true);  // ↳ Die untere Belaubung benachbarter Hecken trifft sich am gemeinsamen Rand.
        }  // ↳ Ende der Seitenäste.
        Crown(g,rng,Up*(hedge?.74f:.82f),hedge?new(.47f,.26f,.47f):new(.49f,.18f,.49f),leaves,true);  // ↳ Der Scheitel liegt auf der normierten Höhe eins.
        return g;  // ↳ Alle Standorte verwenden dasselbe Modell je Form.
    }  // ↳ Ende der Gehölzformen.

    void GrowWild(uint seed,Material foliage,Material mulch)  // ↳ Einmalige Modelle für das gesamte Tal.
    {  // ↳ Beginn von GrowWild
        landscapeSeed=seed;  // ↳ Setzt landscapeSeed auf seed
        layers[0]=(Sucker(false).Bake(),foliage);  // ↳ Setzt layers[0] auf (Sucker(false).Bake(),foliage)
        layers[3]=(WildCrown(false).Bake(),foliage);  // ↳ Ausgewachsener Wildbaum.
        layers[4]=(WildCrown(true).Bake(),foliage);  // ↳ Seitlich geschlossener Heckenkörper.
        layers[1]=(Sucker(true).Bake(),foliage);  // ↳ Setzt layers[1] auf (Sucker(true).Bake(),foliage)
        var g=new Geometry();  // ↳ Initialisiert g mit ein neues Objekt vom Typ Geometry
        for(int k=1;k<=13;k++){  // ↳ Wiederholt den Schritt, solange k<=13
            var dir=Radial(k*2.4f);  // ↳ Initialisiert dir mit Radial(k*2.4f)
            var p=dir*Hash(5,k,seed)*.414f+Up*.009f;  // ↳ Initialisiert p mit dir*Hash(5,k,seed)*.414f+Up*.009f
            var end=p+Radial(1.41f*k)*.13f;  // ↳ Initialisiert end mit p+Radial(1.41f*k)*.13f
            var mid=p.Lerp(end,.54f)+Up*.012f;  // ↳ Initialisiert mid mit p.Lerp(end,.54f)+Up*.012f
            var w=(end-p).Cross(Up)*.33f;  // ↳ Initialisiert w mit (end-p).Cross(Up)*.33f
            var c=k%3==0?new Color("976331"):new Color("cb8e30");  // ↳ Initialisiert c mit je nach k%3==0 entweder new Color… oder new Color…
            int a=g.Add(p,Up,Tint(c,.54f));  // ↳ Initialisiert a mit g.Add(p,Up,Tint(c,.54f))
            g.Add(mid+w,Up,Tint(c,.91f));g.Add(end,Up,Tint(c,1.22f));  // ↳ Ergänzt mid+w in g
            g.Add(mid-w,Up,Tint(c,.85f));g.Quad(a,a+1,a+2,a+3);  // ↳ Ergänzt mid-w in g
        }  // ↳ Ende von Zählschleife
        Limb(g,new(.16f,.015f,-.14f),new(-.21f,.021f,.11f),.014f,.006f,4);  // ↳ Ruft Limb auf
        layers[2]=(g.Bake(),mulch);  // ↳ Setzt layers[2] auf (g.Bake(),mulch)
    }  // ↳ Ende von GrowWild

    readonly Cohort?[] ferns=new Cohort?[4];  // ↳ Initialisiert ferns mit new Cohort?[4]
    internal int FernCount=>ferns.Sum(s=>s?.Count??0);  // ↳ FernCount liefert die Summe für ferns

    // Sample the damp fringe of shaded sites, independent of order in the save.
    // The clearance mask is shared with the meadow. Mowing, a path or a new
    // building therefore clears the same cells in both layers.
    void RefreshFerns(Valley v){  // ↳ Definiert die Aktion RefreshFerns
        foreach(var group in ferns)group?.Poses.Clear();  // ↳ Verarbeitet jedes group aus ferns
        var seen=new HashSet<int>();  // ↳ Initialisiert seen mit ein neues Objekt vom Typ HashSet<int>
        foreach(var site in v.S.Sites){  // ↳ Verarbeitet jedes site aus v.S.Sites
            if(site.Kind is not ("wood" or "apple" or "pond" or "lake" or "border"))continue;  // ↳ Wechselt zum nächsten Durchlauf, falls site.Kind is not ("wood" or "apple" or…
            int range=site.Kind=="border"?1:2;  // ↳ Initialisiert range mit je nach site.Kind=="border" entweder 1 oder 2
            for(int z=site.At.Z-range;z<site.At.Z+site.D+range;z++)  // ↳ Wiederholt den Schritt, solange z<site.At.Z+site.D+range
            for(int x=site.At.X-range;x<site.At.X+site.W+range;x++){  // ↳ Wiederholt den Schritt, solange x<site.At.X+site.W+range
                var p=new Cell(x,z);  // ↳ Initialisiert p mit ein neues Objekt vom Typ Cell
                if(!p.Inside)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls !p.Inside
                int k=Index(x,z);  // ↳ Initialisiert k mit Index(x,z)
                if((nextMask[k]|nextMask[k+1]|nextMask[k+2])!=0||!seen.Add(k))continue;  // ↳ Wechselt zum nächsten Durchlauf, falls (nextMask[k]|nextMask[k+1]|nextMask[k+2]…
                var turf=v.FloraAt(p);  // ↳ Initialisiert turf mit v.FloraAt(p)
                if(turf.Height<49||turf.Shrubs>=44||turf.Tracks>=80)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls turf.Height<49||turf.Shrubs>=44||turf…
                float chance=Hash(x,z,landscapeSeed+71);  // ↳ Initialisiert chance mit Hash(x,z,landscapeSeed+71)
                if(chance>.295f+.186f*Hash(x/3,z/3,landscapeSeed+23))continue;  // ↳ Wechselt zum nächsten Durchlauf, falls chance>.295f+.186f*Hash(x/3,z/3…
                int variant=Math.Min(3,(int)(Hash(x,z,landscapeSeed+72)*4));  // ↳ Initialisiert variant mit den kleineren Wert aus (3,(int)(Hash(x,z,landscapeSeed+72)*4))
                float a=Hash(x,z,landscapeSeed+73);  // ↳ Initialisiert a mit Hash(x,z,landscapeSeed+73)
                float b=Hash(x,z,landscapeSeed+74);  // ↳ Initialisiert b mit Hash(x,z,landscapeSeed+74)
                var position=new Vector3(x+.38f+.24f*a,0,z+.38f+.24f*b);  // ↳ Initialisiert position mit ein neues Objekt vom Typ Vector3
                position.Y=(float)v.Elevation(position.X,position.Z)-.005f;  // ↳ Setzt position.Y auf (float)v.Elevation(position.X,position.Z)-…
                float width=(.59f+.296f*a)*Min(1,turf.Cover*1.41f);  // ↳ Initialisiert width mit (.59f+.296f*a)*Min(1,turf.Cover*1.41f)
                float height=(.84f+.52f*b)*Min(1,turf.Cover*1.16f);  // ↳ Initialisiert height mit (.84f+.52f*b)*Min(1,turf.Cover*1.16f)
                var basis=new Basis(Up,Tau*Hash(x,z,landscapeSeed+75)).Scaled(new(width,height,width));  // ↳ Initialisiert basis mit new Basis(Up,Tau*Hash(x,z,landscapeSeed+75…
                if(ferns[variant]==null){  // ↳ Führt den Zweig aus, wenn ferns[variant]==null
                    var mesh=Haven.Model(Haven.Prop.Fern).Parts[variant].Mesh;  // ↳ Initialisiert mesh mit Haven.Model(Haven.Prop.Fern).Parts[variant…
                    var batch=new MultiMesh{Mesh=mesh,TransformFormat=MultiMesh.TransformFormatEnum.Transform3D};  // ↳ Initialisiert batch mit ein neues Objekt vom Typ MultiMesh
                    AddChild(new MultiMeshInstance3D{  // ↳ Hängt new MultiMeshInstance3D{… in den Szenenbaum ein
                        Multimesh=batch,Name="Wurmfarn"+variant,ExtraCullMargin=.21f,  // ↳ Setzt Multimesh auf batch
                        VisibilityRangeEnd=38,VisibilityRangeEndMargin=3,  // ↳ Setzt VisibilityRangeEnd auf 38
                        CastShadow=GeometryInstance3D.ShadowCastingSetting.DoubleSided  // ↳ Setzt CastShadow auf GeometryInstance3D.ShadowCastingSetting…
                    });  // ↳ Ende von Anfangswerte
                    ferns[variant]=new(batch);  // ↳ Setzt ferns[variant] auf eine neue Instanz mit (batch)
                }  // ↳ Ende von Bedingung ferns[variant]==null
                ferns[variant]!.Poses.Add(new(basis,position));  // ↳ Ergänzt new(basis,position) in ferns[variant]!.Poses
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Schleife über v.S.Sites
        foreach(var group in ferns)group?.Upload();  // ↳ Verarbeitet jedes group aus ferns
    }  // ↳ Ende von RefreshFerns

    void RefreshBrush(Valley v)  // ↳ Definiert die Aktion RefreshBrush
    {  // ↳ Beginn von RefreshBrush
        coverDay=v.CoverRevision;  // ↳ Setzt coverDay auf v.CoverRevision
        RefreshFerns(v);  // ↳ Ruft RefreshFerns mit v auf
        RefreshDandelions(v);  // ↳ Gleicht alle sammelbaren Löwenzahnrosetten auch bei niedriger Grasdichte ab.
        foreach(var group in thickets.Values)group.Poses.Clear();  // ↳ Verarbeitet jedes group aus thickets.Values
        if(v.Diary.Nature?.Land is {} field){  // ↳ Führt den Zweig aus, wenn v.Diary.Nature?.Land is {} field
            for(int i=0;i<Span*Span;i++){  // ↳ Wiederholt den Schritt, solange i<Span*Span
                int brush=field.Wood[i],debris=field.Litter[i];  // ↳ Legt brush, debris vom Typ int an
                if(brush<10&&debris<8)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls brush<10&&debris<8
                int x=i%Span-Border,z=i/Span-Border;  // ↳ Legt x, z vom Typ int an
                int j=Index(x,z);  // ↳ Initialisiert j mit Index(x,z)
                if((nextMask[j]|nextMask[j+1]|nextMask[j+2])!=0)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls (nextMask[j]|nextMask[j+1]|nextMask[j+2]…
                float noise=Hash(x,z,landscapeSeed);  // ↳ Initialisiert noise mit Hash(x,z,landscapeSeed)
                var origin=brush>=Vegetation.Stem?new Vector3(x+.5f,0,z+.5f):new Vector3(x+.28f+.44f*noise,0,z+.31f+.38f*Hash(x,z,landscapeSeed+1));  // ↳ Verholzte Kronen stehen mittig auf ihrem Schattenmeter.
                origin.Y=(float)v.Elevation(origin.X,origin.Z);  // ↳ Setzt origin.Y auf (float)v.Elevation(origin.X,origin.Z)
                void Place(int type,float w,float h)  // ↳ Definiert die lokale Funktion Place
                {  // ↳ Beginn von Place
                    var key=(type,(x+Border)/Patch,(z+Border)/Patch);  // ↳ Initialisiert key mit (type,(x+Border)/Patch,(z+Border)/Patch)
                    if(!thickets.TryGetValue(key,out var group)){  // ↳ Führt den Zweig aus, wenn !thickets.TryGetValue(key,out var group)
                        var batch=new MultiMesh{Mesh=layers[type].Model,TransformFormat=MultiMesh.TransformFormatEnum.Transform3D};  // ↳ Initialisiert batch mit ein neues Objekt vom Typ MultiMesh
                        AddChild(new MultiMeshInstance3D{  // ↳ Hängt new MultiMeshInstance3D{ Name… in den Szenenbaum ein
                            Name=$"Aufwuchs_{type}_{key.Item2}_{key.Item3}",Multimesh=batch,MaterialOverride=layers[type].Finish,  // ↳ Setzt Name auf $"Aufwuchs_{type}_{key.Item2}_{key.Item3}"
                            CastShadow=type==2?GeometryInstance3D.ShadowCastingSetting.Off:GeometryInstance3D.ShadowCastingSetting.On,  // ↳ Setzt CastShadow auf je nach type==2 entweder GeometryInstance3… oder GeometryInstance3…
                            VisibilityRangeEnd=type==2?28:type==0?56:103,ExtraCullMargin=.43f  // ↳ Setzt VisibilityRangeEnd auf je nach type==2 entweder 28 oder type==0?56:103
                        });  // ↳ Ende von Anfangswerte
                        thickets[key]=group=new(batch);  // ↳ Setzt thickets[key] auf group=new(batch)
                    }  // ↳ Ende von Bedingung !thickets.TryGetValue(key,out…
                    group.Poses.Add(new(new Basis(Up,Tau*noise).Scaled(new(w,h,w)),origin));  // ↳ Ergänzt new(new Basis(Up,Tau*noise)… in group.Poses
                }  // ↳ Ende von Place
                if(brush>=10){  // ↳ Führt den Zweig aus, wenn brush>=10
                    float h=Vegetation.BrushHeight(brush);  // ↳ Initialisiert h mit Vegetation.BrushHeight(brush)
                    bool tree=brush>=Vegetation.Stem||brush>=44&&noise>.32f;  // ↳ Einzelne kräftige Stämme wachsen sichtbar nach oben.
                    if(brush>=Vegetation.Crown)Place(3,Min(1.57f,h*.335f),h);  // ↳ Ausgereifte Krone mit begehbarem Unterwuchs.
                    else if(brush>=Vegetation.Stem&&v.WildHedge(new(x,z)))Place(4,1.02f,h);  // ↳ Die seitlichen Äste schließen den Heckenstreifen.
                    else Place(tree?1:0,Min(tree?2.11f:1.18f,h*(.81f+.34f*noise)),tree?h:Min(1.38f,h));  // ↳ Der bisherige Austrieb bleibt im jungen Bestand erhalten.
                }  // ↳ Ende von Bedingung brush>=10
                if(debris>=8)Place(2,Min(.94f,.411f+debris*.008f),1);  // ↳ Ruft Place auf, falls debris>=8
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Bedingung v.Diary.Nature?.Land is {} field
        foreach(var group in thickets.Values)group.Upload();  // ↳ Verarbeitet jedes group aus thickets.Values
    }  // ↳ Ende von RefreshBrush
}  // ↳ Ende von Landscape

public partial class WorldView  // ↳ Testzugriff auf die tatsächlich gezeichneten Gruppen.
{  // ↳ Keine zusätzliche Arbeit im Zeichenlauf.
    internal int WildTrees=>land.WildCount(3);  // ↳ Hochgeladene Baumkronen.
    internal int WildHedges=>land.WildCount(4);  // ↳ Hochgeladene Heckenmeter.
}  // ↳ Ende der Sichtprüfung.
