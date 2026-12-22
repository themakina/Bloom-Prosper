using Godot;  // ↳ Importiert Godot
using System;  // ↳ Importiert System
using System.Collections.Generic;  // ↳ Importiert System.Collections.Generic
using V = Godot.Vector3;  // ↳ Verwendet V als Kürzel für Godot.Vector3
using static System.MathF;  // ↳ Importiert System.MathF

namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

/// <summary>Two batched surfaces per planted bed. Shared geometry depends only on the visual state.</summary>
public static partial class Crops  // ↳ Definiert die Klasse Crops
{  // ↳ Beginn von Crops
    const float Step = 2.39996323f; // Golden angle between successive leaves.  // ↳ Initialisiert Step mit 2.39996323f
    static readonly V Up = V.Up;  // ↳ Initialisiert Up mit V.Up
    static readonly Nursery<(int variant,bool wet,int across,int deep)> Earth = new(220_000);  // ↳ Initialisiert Earth mit eine neue Instanz mit (220_000)
    static readonly Nursery<(string key,int stage,int variant,int density,bool trained)> Plants = new(1_240_000);  // ↳ Initialisiert Plants mit eine neue Instanz mit (1_240_000)
    const int Variants=4;  // ↳ Initialisiert Variants mit 4
    static readonly ArrayMesh?[] wild=new ArrayMesh?[Variants];  // ↳ Initialisiert wild mit new ArrayMesh?[Variants]
    static StandardMaterial3D? drySoil, wetSoil;  // ↳ Legt drySoil, wetSoil vom Typ StandardMaterial3D? an

    // Bounded by actual vertices. A change of scene must not pin every age,
    // planting density and variety ever visited. Godot keeps live instances alive.
    sealed class Nursery<TKey>(int limit) where TKey:notnull  // ↳ Definiert die Klasse Nursery
    {  // ↳ Beginn von Nursery
        readonly LinkedList<TKey> usage=new();  // ↳ Initialisiert usage mit eine neue Instanz mit ()
        readonly Dictionary<TKey,(ArrayMesh Mesh,LinkedListNode<TKey> Entry,int Weight)> entries=[];  // ↳ Initialisiert entries mit []
        int vertices;  // ↳ Legt vertices vom Typ int an
        internal bool TryGetValue(TKey key,out ArrayMesh mesh)  // ↳ Definiert TryGetValue mit Rückgabetyp bool
        {  // ↳ Beginn von TryGetValue
            if(!entries.TryGetValue(key,out var value)){mesh=null!;return false;}  // ↳ Führt den Zweig aus, wenn !entries.TryGetValue(key,out var value)
            usage.Remove(value.Entry);  // ↳ Entfernt value.Entry aus usage
            usage.AddLast(value.Entry);  // ↳ Ruft usage.AddLast mit value.Entry auf
            mesh=value.Mesh;  // ↳ Setzt mesh auf value.Mesh
            return true;  // ↳ Liefert true
        }  // ↳ Ende von TryGetValue
        internal ArrayMesh this[TKey key]  // ↳ Setzt Nursery fort
        {  // ↳ Beginn von Nursery
            set {  // ↳ Setzt Nursery fort
                int weight=value.SurfaceGetArrayLen(0);  // ↳ Initialisiert weight mit value.SurfaceGetArrayLen(0)
                while(usage.First is {} head&&vertices+weight>limit){  // ↳ Wiederholt den Block, solange usage.First is {} head&&vertices…
                    vertices-=entries[head.Value].Weight;  // ↳ Zieht entries[head.Value].Weight von vertices ab
                    usage.RemoveFirst();  // ↳ Ruft usage.RemoveFirst auf
                    entries.Remove(head.Value);  // ↳ Entfernt head.Value aus entries
                }  // ↳ Ende von while-Schleife
                entries.Add(key,(value,usage.AddLast(key),weight));  // ↳ Ergänzt key in entries
                vertices+=weight;  // ↳ Ergänzt vertices um weight
            }  // ↳ Ende von set
        }  // ↳ Ende von Nursery
    }  // ↳ Ende von Nursery

    // A block of 2 × 2 adjacent beds uses all four forms, regardless of build
    // order. Signed shifts keep the two-metre grid continuous across zero.
    internal static int Variant(uint seed,Cell at)  // ↳ Definiert Variant mit Rückgabetyp int
    {  // ↳ Beginn von Variant
        return Valley.BedVariant(seed,at);  // ↳ Verwendet dieselbe Variante für die Kartenansicht und die Pflanzzeichnung.
    }  // ↳ Ende von Variant

    // Age, harvest eligibility and dampness are supplied by the simulation. No per-plant process.
    public static Node3D Model(string crop,int phase,bool wet,bool weeds,int variant)=>Model(crop,phase,wet,weeds,variant,0);  // ↳ Model liefert Model(crop,phase,wet,weeds,variant,0)
    public static Node3D Model(string crop,int phase,bool wet,bool weeds,int variant,int density,bool sheltered=false)=>  // ↳ Definiert die Aktion Model.
        PlantedModel(crop,phase,wet,weeds,variant,density,sheltered,null);  // ↳ Nutzt ohne eigene Plätze wie zuvor die geteilten Pflanzenmodelle.
    internal static Node3D PlantedModel(string crop,int phase,bool wet,bool weeds,int variant,int density,bool sheltered,Vector2[]? placed)  // ↳ Definiert die Aktion PlantedModel.
    {  // ↳ Beginn von Model
        int v=variant & (Variants-1);  // ↳ Initialisiert v mit variant & (Variants-1)
        int stage = Math.Clamp(phase,0,4);  // ↳ Initialisiert stage mit den begrenzten Wert aus (phase,0,4)
        var bed = new Node3D { Name = "Beet" };  // ↳ Initialisiert bed mit ein neues Objekt vom Typ Node3D
        // Species spacing controls planting holes and contact shadows as well as root position.
        var pattern=crop==""?default:Bloom.Planting.For(Valley.Content.Goods[crop],density);  // ↳ Initialisiert pattern mit je nach crop=="" entweder default oder Bloom.Planting…
        var (across,deep)=(pattern.Across,pattern.Rows);  // ↳ Setzt var (across,deep) auf (pattern.Across,pattern.Rows)
        ArrayMesh soil;  // ↳ Ergänzt PlantedModel um ArrayMesh soil;
        if(placed!=null)soil=new Geometry(v){Stations=placed}.Ground(wet,across,deep);  // ↳ Individuelle Pflanzlöcher bleiben auf dieses Beet begrenzt.
        else if(!Earth.TryGetValue((v,wet,across,deep),out soil))  // ↳ Prüft die Bedingung (!Earth.TryGetValue((v,wet,across,deep),out…
            Earth[(v,wet,across,deep)]=soil=new Geometry(v).Ground(wet,across,deep);  // ↳ Setzt Earth[(v,wet,across,deep)] auf soil=new Geometry(v).Ground(wet,across…
        bed.AddChild(new MeshInstance3D { Name = "Krume", Mesh = soil });  // ↳ Hängt new MeshInstance3D { Name =… in den Szenenbaum ein
        if(weeds)bed.AddChild(new MeshInstance3D{  // ↳ Hängt new MeshInstance3D{ Name… in den Szenenbaum ein, falls weeds
            Name="Beikraut",Mesh=wild[v]??=new Geometry(v).Thistles(),ExtraCullMargin=.11f  // ↳ Setzt Name auf "Beikraut"
        });  // ↳ Ende von Anfangswerte
        if(stage==0 || across==0)return bed;  // ↳ Liefert bed, falls stage==0 || across==0
        bool trained=sheltered&&crop=="tomato"&&stage>1;  // ↳ Initialisiert trained mit sheltered&&crop=="tomato"&&stage>1
        ArrayMesh vines;  // ↳ Ergänzt PlantedModel um ArrayMesh vines;
        if(placed!=null)vines=new Geometry(v){Stations=placed}.Grow(crop,stage,across,deep,trained);  // ↳ Erzeugt ein gemeinsames Modell aus den handgesetzten Positionen.
        else if(!Plants.TryGetValue((crop,stage,v,density,trained),out vines))  // ↳ Prüft die Bedingung (!Plants.TryGetValue((crop,stage,v,density,train…
            Plants[(crop,stage,v,density,trained)] = vines = new Geometry(v).Grow(crop,stage,across,deep,trained);  // ↳ Setzt Plants[(crop,stage,v,density… auf vines = new Geometry(v).Grow(crop,stage…
        bed.AddChild(new MeshInstance3D { Name = "Kultur", Mesh = vines, ExtraCullMargin = .12f });  // ↳ Hängt new MeshInstance3D { Name =… in den Szenenbaum ein
        return bed;  // ↳ Liefert bed
    }  // ↳ Ende von Model

    // The metered can changes one percentage point per tenth of a litre.
    // Share materials across all beds and only create the exact levels used.
    static readonly StandardMaterial3D?[] moisture = new StandardMaterial3D?[101];  // ↳ Initialisiert moisture mit new StandardMaterial3D?[101]
    internal static StandardMaterial3D Topcoat(int level)=>SoilMoisture(Math.Clamp(level,0,10)*10);  // ↳ Topcoat liefert SoilMoisture(Math.Clamp(level,0,10)*10)
    internal static StandardMaterial3D SoilMoisture(int percent)  // ↳ Definiert SoilMoisture mit Rückgabetyp StandardMaterial3D
    {  // ↳ Beginn von SoilMoisture
        int band=Math.Clamp(percent,0,100);  // ↳ Initialisiert band mit den begrenzten Wert aus (percent,0,100)
        if(moisture[band] is {} found)return found;  // ↳ Liefert found, falls moisture[band] is {} found
        var surface=(StandardMaterial3D)Soil(false).Duplicate();  // ↳ Initialisiert surface mit (StandardMaterial3D)Soil(false).Duplicate(…
        float saturation=band*.01f;  // ↳ Initialisiert saturation mit band*.01f
        surface.AlbedoColor=Colors.White.Lerp(new Color(.46f,.49f,.543f),saturation*(1.26f-.26f*saturation));  // ↳ Setzt surface.AlbedoColor auf Colors.White.Lerp(new Color(.46f,.49f,…
        surface.Roughness=.97f-.51f*saturation;  // ↳ Setzt surface.Roughness auf .97f-.51f*saturation
        surface.MetallicSpecular=.12f+.19f*saturation;  // ↳ Setzt surface.MetallicSpecular auf .12f+.19f*saturation
        return moisture[band]=surface;  // ↳ Liefert moisture[band]=surface
    }  // ↳ Ende von SoilMoisture

    // All plants, stones and weed roots use exactly the same soil function.
    internal static float Topsoil(float x,float z,int variant)  // ↳ Definiert Topsoil mit Rückgabetyp float
    {  // ↳ Beginn von Topsoil
        float rim=.941f+.015f*Sin(35*z+6*x)+.009f*Sin(29*x-19*z);  // ↳ Initialisiert rim mit .941f+.015f*Sin(35*z+6*x)+.009f*Sin…
        float edge=Math.Clamp((rim-Max(Abs(x),Abs(z)))*8.5f,0,1);  // ↳ Initialisiert edge mit den begrenzten Wert aus ((rim-Max(Abs(x),Abs(z)))*8.5f,0,1)
        float ridge=.025f*Cos((x+.012f*Sin(z*6+variant))*14.28f);  // ↳ Initialisiert ridge mit .025f*Cos((x+.012f*Sin(z*6+variant))*14…
        float uneven=.009f*Sin(x*31+z*13+variant)+.006f*Cos(z*39-x*9);  // ↳ Initialisiert uneven mit .009f*Sin(x*31+z*13+variant)+.006f*Cos…
        float meeting=Mathf.SmoothStep(.884f,1,Max(Abs(x),Abs(z)));  // ↳ Initialisiert meeting mit Mathf.SmoothStep(.884f,1,Max(Abs(x),Abs(z)…
        return Mathf.Lerp(MathF.Max(.049f,-.012f+edge*(.113f-ridge+uneven)),.061f,meeting);  // ↳ Liefert Mathf.Lerp(MathF.Max(.049f,-.012f+edge*(…
    }  // ↳ Ende von Topsoil

    static StandardMaterial3D Soil(bool wet)  // ↳ Definiert Soil mit Rückgabetyp StandardMaterial3D
    {  // ↳ Beginn von Soil
        if((wet ? wetSoil : drySoil) is { } existing)return existing;  // ↳ Liefert existing, falls (wet ? wetSoil : drySoil) is { }…
        var result=new StandardMaterial3D {  // ↳ Initialisiert result mit ein neues Objekt vom Typ StandardMaterial3D
            VertexColorUseAsAlbedo=true, VertexColorIsSrgb=true, Roughness=wet?.62f:.96f,  // ↳ Setzt VertexColorUseAsAlbedo auf true
            MetallicSpecular=wet?.25f:.12f, CullMode=BaseMaterial3D.CullModeEnum.Disabled  // ↳ Setzt MetallicSpecular auf je nach wet entweder .25f oder .12f
        };  // ↳ Ende von Anfangswerte
        Haven.Get("Erde").Bind(result,.81f);  // ↳ Ruft Haven.Get("Erde").Bind auf
        if(wet)wetSoil=result; else drySoil=result;  // ↳ Setzt wetSoil auf result, falls wet
        return result;  // ↳ Liefert result
    }  // ↳ Ende von Soil

    // What the leaf shader reads of a species at one growth stage. A young
    // plant is shorter and swings faster.
    internal static (float Give,byte Swing,byte Temper,float Period) Sway(string crop,int stage)  // ↳ Definiert Sway mit Rückgabetyp (float Give,byte Swing,byte Temper,float…
    {  // ↳ Beginn von Sway
        var plant=PlantMechanics.Of(crop);  // ↳ Initialisiert plant mit PlantMechanics.Of(crop)
        float size=stage switch{1=>.26f,2=>.655f,3=>.875f,_=>1};  // ↳ Initialisiert size mit den passenden Fall für stage
        float period=.3f+(plant.Period-.3f)*Pow(size,.8f);  // ↳ Initialisiert period mit .3f+(plant.Period-.3f)*Pow(size,.8f)
        byte swing=(byte)Math.Clamp((int)Round(period*63.75f),1,255);  // ↳ Initialisiert swing mit (byte)Math.Clamp((int)Round(period*63.75f)…
        byte temper=(byte)((int)Round(plant.Spring*15)*16+(int)Round(plant.Leaf*15));  // ↳ Initialisiert temper mit (byte)((int)Round(plant.Spring*15)*16+(int…
        return (plant.Give,swing,temper,period);  // ↳ Liefert (plant.Give,swing,temper,period)
    }  // ↳ Ende von Sway

    static V Dir(float a)=>new(Cos(a),0,Sin(a));  // ↳ Dir liefert eine neue Instanz mit (Cos(a),0,Sin(a))
    static Color Tint(Color c,float b)=>new(Math.Clamp(c.R*b,0,1),Math.Clamp(c.G*b,0,1),Math.Clamp(c.B*b,0,1));  // ↳ Tint liefert eine neue Instanz mit (Math.Clamp(c.R*b,0,1),Math.Clamp(c.G*b,0…

    sealed partial class Geometry(int variant)  // ↳ Definiert die Klasse Geometry
    {  // ↳ Beginn von Geometry
        Random random = new(27419 + variant*1103);  // ↳ Initialisiert random mit eine neue Instanz mit (27419 + variant*1103)
        readonly List<V> positions=[], normals=[];  // ↳ Legt positions, normals vom Typ List<V> an
        readonly List<Color> colors=[];  // ↳ Initialisiert colors mit []
        readonly List<int> near=[], distant=[];  // ↳ Legt near, distant vom Typ List<int> an
        float Rand(float a,float b)=>a+random.NextSingle()*(b-a);  // ↳ Rand liefert a+random.NextSingle()*(b-a)
        int Add(V p,V n,Color c,Vector2 uv=default,int kind=0)  // ↳ Definiert Add mit Rückgabetyp int
        {  // ↳ Beginn von Add
            if(flexibility>0){  // ↳ Führt den Zweig aus, wenn flexibility>0
                bladeCoordinates.Add(uv);  // ↳ Ergänzt uv in bladeCoordinates
                surfaceType.Add(new(kind,flexibility));  // ↳ Ergänzt new(kind,flexibility) in surfaceType
            }  // ↳ Ende von Bedingung flexibility>0
            positions.Add(p); normals.Add(n); colors.Add(c);  // ↳ Ergänzt p in positions
            return positions.Count-1;  // ↳ Liefert positions.Count-1
        }  // ↳ Ende von Add
        void Face(int a,int b,int c,bool detailed=true,bool far=true)  // ↳ Definiert die Aktion Face
        {  // ↳ Beginn von Face
            var n=(positions[b]-positions[a]).Cross(positions[c]-positions[a]);  // ↳ Initialisiert n mit (positions[b]-positions[a]).Cross…
            if(n.LengthSquared()<1e-16f)return;  // ↳ Beendet den Aufruf, falls n.LengthSquared()<1e-16f
            if(n.Dot(normals[a]+normals[b]+normals[c])>0)(b,c)=(c,b);  // ↳ Setzt (b,c) auf (c,b), falls n.Dot(normals[a]+normals[b]+normals[c]…
            if(detailed){near.Add(a);near.Add(b);near.Add(c);}  // ↳ Führt den Zweig aus, wenn detailed
            if(far){distant.Add(a);distant.Add(b);distant.Add(c);}  // ↳ Führt den Zweig aus, wenn far
        }  // ↳ Ende von Face
        void Quad(int a,int b,int c,int d,bool detailed=true,bool far=true)  // ↳ Definiert die Aktion Quad
        {  // ↳ Beginn von Quad
            Face(a,b,c,detailed,far);Face(a,c,d,detailed,far);  // ↳ Ruft Face auf
        }  // ↳ Ende von Quad
        // One pivot for every contiguous shoot. Four bytes per vertex keep the
        // position identical in all detail levels without making a mesh per bed.
        readonly List<(int first,V point)> roots=[];  // ↳ Initialisiert roots mit []
        // A hinge includes its stalk, forks and leaflets. Four bytes describe
        // the signed lever in its vertical plane, maximum angle and compass bearing.
        readonly List<(int first,int end,V pivot,V ray,float bend)> joints=[];  // ↳ Initialisiert joints mit []
        void Hinge(int first,V origin,V direction,float bend)=>  // ↳ Hinge liefert joints.Add((first,positions.Count,origin…
            joints.Add((first,positions.Count,origin,direction,bend));  // ↳ Ergänzt (first,positions.Count,origin… in joints

        // Mark the rigid gourd and the part of its stem above the runner.
        // Its lowest vertex already includes the variety's height and lean.
        readonly List<(int start,int neck,int bottom,int end,V root)> gourds=[];  // ↳ Initialisiert gourds mit []
        byte[] BranchBuffer(){  // ↳ Definiert BranchBuffer mit Rückgabetyp byte[]
            var encoded=new byte[positions.Count*4];  // ↳ Initialisiert encoded mit new byte[positions.Count*4]
            static byte Pack(float metres)=>(byte)Math.Clamp(Round(128+metres*160),0,255);  // ↳ Definiert die lokale Funktion Pack
            foreach(var (first,end,pivot,ray,bend) in joints){  // ↳ Setzt BranchBuffer fort
                byte angle=(byte)Round(bend*510);  // ↳ Initialisiert angle mit (byte)Round(bend*510)
                byte bearing=(byte)Round((Atan2(ray.Z,ray.X)/Tau+.5f)*255);  // ↳ Initialisiert bearing mit (byte)Round((Atan2(ray.Z,ray.X)/Tau+.5f…
                for(int n=first;n<end;n++){  // ↳ Wiederholt den Schritt, solange n<end
                    var arm=positions[n]-pivot;  // ↳ Initialisiert arm mit positions[n]-pivot
                    int i=n*4;  // ↳ Initialisiert i mit n*4
                    encoded[i]=Pack(ray.Dot(arm));encoded[i+1]=Pack(arm.Y);  // ↳ Setzt encoded[i] auf Pack(ray.Dot(arm))
                    encoded[i+2]=angle;encoded[i+3]=bearing;  // ↳ Setzt encoded[i+2] auf angle
                }  // ↳ Ende von Zählschleife
            }  // ↳ Ende von BranchBuffer
            foreach(var (start,neck,bottom,end,root) in gourds){  // ↳ Setzt BranchBuffer fort
                var foot=positions[bottom];  // ↳ Initialisiert foot mit positions[bottom]
                byte x=Pack(foot.X-root.X),z=Pack(foot.Z-root.Z);  // ↳ Legt x, z vom Typ byte an
                byte rest=(byte)Math.Clamp(Round((foot.Y+.062f)*1000),0,255);  // ↳ Initialisiert rest mit (byte)Math.Clamp(Round((foot.Y+.062f)*1000…
                for(int n=start;n<end;n++){  // ↳ Wiederholt den Schritt, solange n<end
                    if(n<neck&&(n-start)%2==0)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls n<neck&&(n-start)%2==0
                    encoded[n*4]=x;encoded[n*4+1]=z;  // ↳ Setzt encoded[n*4] auf x
                    encoded[n*4+2]=(byte)(240+variant);encoded[n*4+3]=rest;  // ↳ Setzt encoded[n*4+2] auf (byte)(240+variant)
                }  // ↳ Ende von Zählschleife
            }  // ↳ Ende von BranchBuffer
            return encoded;  // ↳ Liefert encoded
        }  // ↳ Ende von BranchBuffer

        // Keep one sky column per 25 mm and shoot, independent of plant yaw.
        // This is a soft, local canopy occlusion term for diffuse light only.
        // One bake per mesh variant, shared by every plot and both LODs.
        readonly List<(int first,int end,int profile)> blades=[];  // ↳ Initialisiert blades mit []
        byte[] Tissue()  // ↳ Definiert Tissue mit Rückgabetyp byte[]
        {  // ↳ Beginn von Tissue
            var data=new byte[positions.Count*4];  // ↳ Initialisiert data mit new byte[positions.Count*4]
            foreach(var (first,end,profile) in blades)  // ↳ Setzt Tissue fort
                for(int i=first;i<end;i++)data[i*4]=(byte)(profile+1);  // ↳ Wiederholt den Schritt, solange i<end
            if(swing!=0)for(int i=0;i<positions.Count;i++){data[i*4+2]=swing;data[i*4+3]=temper;}  // ↳ Führt den Zweig aus, wenn swing!=0
            const int n=64;  // ↳ Initialisiert n mit 64
            var sky=new float[n*n];  // ↳ Initialisiert sky mit new float[n*n]
            for(int t=0;t<roots.Count;t++){  // ↳ Wiederholt den Schritt, solange t<roots.Count
                Array.Clear(sky);  // ↳ Leert Array
                var (from,basePoint)=roots[t];  // ↳ Setzt var (from,basePoint) auf roots[t]
                int until=t==roots.Count-1?positions.Count:roots[t+1].first;  // ↳ Initialisiert until mit je nach t==roots.Count-1 entweder positions.Count oder roots[t+1].first
                int Column(V p){  // ↳ Definiert die lokale Funktion Column
                    int x=Math.Clamp((int)(32+(p.X-basePoint.X)*40),2,n-3);  // ↳ Initialisiert x mit den begrenzten Wert aus ((int)(32+(p.X-basePoint.X)*40),2,n-3)
                    int z=Math.Clamp((int)(32+(p.Z-basePoint.Z)*40),2,n-3);  // ↳ Initialisiert z mit den begrenzten Wert aus ((int)(32+(p.Z-basePoint.Z)*40),2,n-3)
                    return x+z*n;  // ↳ Liefert x+z*n
                }  // ↳ Ende von Column
                for(int i=from;i<until;i++){  // ↳ Wiederholt den Schritt, solange i<until
                    if(data[4*i]==0&&surfaceType[i].X!=7)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls data[4*i]==0&&surfaceType[i].X!=7
                    var p=positions[i];  // ↳ Initialisiert p mit positions[i]
                    int cell=Column(p);  // ↳ Initialisiert cell mit Column(p)
                    sky[cell]=Max(sky[cell],p.Y);  // ↳ Setzt sky[cell] auf Max(sky[cell],p.Y)
                }  // ↳ Ende von Zählschleife
                for(int i=from;i<until;i++){  // ↳ Wiederholt den Schritt, solange i<until
                    var p=positions[i];  // ↳ Initialisiert p mit positions[i]
                    int k=Column(p);  // ↳ Initialisiert k mit Column(p)
                    float Cap(int offset)=>Math.Clamp((sky[k+offset]-p.Y-.012f)*11,0,1);  // ↳ Definiert die lokale Funktion Cap
                    float shade=Cap(0)*2+Cap(1)+Cap(-1)+Cap(n)+Cap(-n)+  // ↳ Initialisiert shade mit Cap(0)*2+Cap(1)+Cap(-1)+Cap(n)+Cap(-n)+…
                        Cap(n*2-2)+Cap(n*2+2)+Cap(-2*n-2)+Cap(-2*n+2);  // ↳ Ruft Cap mit n*2-2 auf
                    data[4*i+1]=(byte)Math.Clamp(Round(shade*25.5f),0,255);  // ↳ Setzt data[4*i+1] auf (byte)Math.Clamp(Round(shade*25.5f),0,255)
                }  // ↳ Ende von Zählschleife
            }  // ↳ Ende von Zählschleife
            return data;  // ↳ Liefert data
        }  // ↳ Ende von Tissue

        byte[] PivotBuffer(){  // ↳ Definiert PivotBuffer mit Rückgabetyp byte[]
            var bytes=new byte[positions.Count*4];  // ↳ Initialisiert bytes mit new byte[positions.Count*4]
            var pairs=System.Runtime.InteropServices.MemoryMarshal.Cast<byte,Half>(bytes.AsSpan());  // ↳ Initialisiert pairs mit System.Runtime.InteropServices…
            for(int i=0;i<roots.Count;i++){  // ↳ Wiederholt den Schritt, solange i<roots.Count
                var (first,point)=roots[i];  // ↳ Setzt var (first,point) auf roots[i]
                int end=i+1<roots.Count?roots[i+1].first:positions.Count;  // ↳ Initialisiert end mit je nach i+1<roots.Count entweder roots[i+1].first oder positions.Count
                Half x=(Half)point.X,z=(Half)point.Z;  // ↳ Legt x, z vom Typ Half an
                for(int n=first;n<end;n++){pairs[n*2]=x;pairs[n*2+1]=z;}  // ↳ Wiederholt den Schritt, solange n<end
            }  // ↳ Ende von Zählschleife
            return bytes;  // ↳ Liefert bytes
        }  // ↳ Ende von PivotBuffer
        ArrayMesh Bake(Material material,ArrayMesh? into=null)  // ↳ Hängt bei Bedarf eine weitere Oberfläche an ein vorhandenes Netz an.
        {  // ↳ Beginn von Bake
            var mesh=into??new ArrayMesh();  // ↳ Ohne Vorgabe entsteht wie bisher ein neues Netz.
            using var arrays=new Godot.Collections.Array();  // ↳ Initialisiert arrays mit ein neues Objekt vom Typ Godot.Collections.Array
            arrays.Resize((int)Mesh.ArrayType.Max);  // ↳ Ruft arrays.Resize auf
            arrays[(int)Mesh.ArrayType.Vertex]=positions.ToArray();  // ↳ Setzt arrays[(int)Mesh.ArrayType… auf ein Array aus positions
            arrays[(int)Mesh.ArrayType.Normal]=normals.ToArray();  // ↳ Setzt arrays[(int)Mesh.ArrayType… auf ein Array aus normals
            arrays[(int)Mesh.ArrayType.Color]=colors.ToArray();  // ↳ Setzt arrays[(int)Mesh.ArrayType… auf ein Array aus colors
            arrays[(int)Mesh.ArrayType.Index]=near.ToArray();  // ↳ Setzt arrays[(int)Mesh.ArrayType… auf ein Array aus near
            if(material is StandardMaterial3D){  // ↳ Führt den Zweig aus, wenn material is StandardMaterial3D
                float offset=variant*.371f;  // ↳ Initialisiert offset mit variant*.371f
                arrays[(int)Mesh.ArrayType.TexUV]=positions.ConvertAll(p=>new Vector2(p.X*.56f+offset,p.Z*.56f-offset)).ToArray();  // ↳ Setzt arrays[(int)Mesh.ArrayType… auf ein Array aus positions.ConvertAll(p=>new Vector2(p.X*…
                arrays[(int)Mesh.ArrayType.Tangent]=SurfaceSet.Planar(normals);  // ↳ Setzt arrays[(int)Mesh.ArrayType… auf SurfaceSet.Planar(normals)
            }  // ↳ Ende von Bedingung material is StandardMaterial3D
            Mesh.ArrayFormat format=0;  // ↳ Initialisiert format mit 0
            if(flexibility>0){  // ↳ Führt den Zweig aus, wenn flexibility>0
                arrays[(int)Mesh.ArrayType.Custom0]=PivotBuffer();  // ↳ Setzt arrays[(int)Mesh.ArrayType… auf PivotBuffer()
                format=Mesh.ArrayFormat.FormatCustom0|  // ↳ Setzt format auf Mesh.ArrayFormat.FormatCustom0| (Mesh…
                    (Mesh.ArrayFormat)((long)Mesh.ArrayCustomFormat.RgHalf<<(int)Mesh.ArrayFormat.FormatCustom0Shift);  // ↳ Vervollständigt die Zuweisung an format
                if(joints.Count!=0){  // ↳ Führt den Zweig aus, wenn joints.Count!=0
                    arrays[(int)Mesh.ArrayType.Custom1]=BranchBuffer();  // ↳ Setzt arrays[(int)Mesh.ArrayType… auf BranchBuffer()
                    format|=Mesh.ArrayFormat.FormatCustom1|  // ↳ Aktualisiert format über |= mit Mesh.ArrayFormat…
                        (Mesh.ArrayFormat)((long)Mesh.ArrayCustomFormat.Rgba8Unorm<<(int)Mesh.ArrayFormat.FormatCustom1Shift);  // ↳ Vervollständigt die Zuweisung an format
                }  // ↳ Ende von Bedingung joints.Count!=0
                if(Field!=null){  // ↳ Führt den Zweig aus, wenn Field!=null
                    arrays[(int)Mesh.ArrayType.Custom3]=FieldBuffer(Field);  // ↳ Setzt arrays[(int)Mesh.ArrayType… auf FieldBuffer(Field)
                    format|=Mesh.ArrayFormat.FormatCustom3|  // ↳ Aktualisiert format über |= mit Mesh.ArrayFormat…
                        (Mesh.ArrayFormat)((long)Mesh.ArrayCustomFormat.Rgba8Unorm<<(int)Mesh.ArrayFormat.FormatCustom3Shift);  // ↳ Vervollständigt die Zuweisung an format
                }  // ↳ Ende von Bedingung Field!=null
                arrays[(int)Mesh.ArrayType.Custom2]=Tissue();  // ↳ Setzt arrays[(int)Mesh.ArrayType… auf Tissue()
                format|=Mesh.ArrayFormat.FormatCustom2|  // ↳ Aktualisiert format über |= mit Mesh.ArrayFormat…
                    (Mesh.ArrayFormat)((long)Mesh.ArrayCustomFormat.Rgba8Unorm<<(int)Mesh.ArrayFormat.FormatCustom2Shift);  // ↳ Vervollständigt die Zuweisung an format
                arrays[(int)Mesh.ArrayType.TexUV]=bladeCoordinates.ToArray();  // ↳ Setzt arrays[(int)Mesh.ArrayType… auf ein Array aus bladeCoordinates
                arrays[(int)Mesh.ArrayType.TexUV2]=surfaceType.ToArray();  // ↳ Setzt arrays[(int)Mesh.ArrayType… auf ein Array aus surfaceType
            }  // ↳ Ende von Bedingung flexibility>0
            using var lods=new Godot.Collections.Dictionary();  // ↳ Initialisiert lods mit ein neues Objekt vom Typ Godot.Collections.Dictionary
            if(distant.Count>0 && distant.Count<near.Count)lods[.026f]=distant.ToArray();  // ↳ Setzt lods[.026f] auf ein Array aus distant, falls distant.Count>0 && distant.Count<near…
            mesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles,arrays,null,lods,format);  // ↳ Ruft mesh.AddSurfaceFromArrays auf
            mesh.SurfaceSetMaterial(mesh.GetSurfaceCount()-1,material);  // ↳ Belegt immer die soeben angefügte Oberfläche, bei neuen Netzen also die erste.
            return mesh;  // ↳ Liefert mesh
        }  // ↳ Ende von Bake

        float Height(float x,float z)=>Bank!=null?Bank.Height(new(x,z),variant,out _,out _):  // ↳ Setzt auch Beikraut und einzelne Wurzeln auf die Böschung.
            Stations==null?Topsoil(x,z,variant):GardenHeight(x,z,variant);  // ↳ Bewahrt die bisherige Höhe aller anderen Beete.
        V SoilPoint(float x,float z)=>new(x,Height(x,z),z);  // ↳ SoilPoint liefert eine neue Instanz mit (x,Height(x,z),z)
        // The same seed displaces a plant and its hollow. Keep row spacing
        // plausible even on the widest/most densely planted beds.
        Vector2 Station(int i,int j,int across,int deep)  // ↳ Definiert Station mit Rückgabetyp Vector2
        {  // ↳ Beginn von Station
            var point=Valley.RowPoint(i,j,across,deep,variant);  // ↳ Bewahrt Lage und Versatz der ursprünglichen Reihen in der gemeinsamen Berechnung.
            return new(point.X,point.Y);  // ↳ Liefert new(point.X,point.Y)
        }  // ↳ Ende von Station
        float Occlusion(float x,float z,int across,int deep)  // ↳ Definiert Occlusion mit Rückgabetyp float
        {  // ↳ Beginn von Occlusion
            if(across==0)return 0;  // ↳ Liefert 0, falls across==0
            int i=Math.Clamp((int)((x/1.77f+.5f)*across),0,across-1);  // ↳ Initialisiert i mit den begrenzten Wert aus ((int)((x/1.77f+.5f)*across),0,across-1)
            int j=Math.Clamp((int)((z/1.76f+.5f)*deep),0,deep-1);  // ↳ Initialisiert j mit den begrenzten Wert aus ((int)((z/1.76f+.5f)*deep),0,deep-1)
            float r=float.MaxValue;  // ↳ Setzt r auf float.MaxValue;
            if(Stations==null)r=Station(i,j,across,deep).DistanceSquaredTo(new(x,z));  // ↳ Behält für unveränderte Reihen die schnelle Berechnung der Bodenmulde.
            else foreach(var point in Stations)r=Min(r,point.DistanceSquaredTo(new(x,z)));  // ↳ Zeichnet bei handgesetzten Pflanzen die Mulde direkt unter dem Stamm.
            return .74f*Exp(-160f*r)+.26f*Exp(-24f*r);  // ↳ Liefert .74f*Exp(-160f*r)+.26f*Exp(-24f*r)
        }  // ↳ Ende von Occlusion
        public ArrayMesh Ground(bool wet,int across,int deep)  // ↳ Definiert Ground mit Rückgabetyp ArrayMesh
        {  // ↳ Beginn von Ground
            var earth = new Color(wet?"f0ebe9":"fffaf1");  // ↳ Initialisiert earth mit ein neues Objekt vom Typ Color
            const int count=32, stride=count+1;  // ↳ Legt count, stride vom Typ int an
            for(int j=0;j<=count;j++)for(int i=0;i<=count;i++){  // ↳ Wiederholt den Schritt, solange j<=count
                float u=i*2f/count-1, v=j*2f/count-1;  // ↳ Legt u, v vom Typ float an
                float x=u+Rand(-.012f,.012f)*(i==0||i==count?0:1);  // ↳ Initialisiert x mit u+Rand(-.012f,.012f)*(i==0||i==count?0:1)
                float z=v+Rand(-.012f,.012f)*(j==0||j==count?0:1);  // ↳ Initialisiert z mit v+Rand(-.012f,.012f)*(j==0||j==count?0:1)
                var p=SoilPoint(x,z);  // ↳ Initialisiert p mit SoilPoint(x,z)
                float pocket=Occlusion(x,z,across,deep);  // ↳ Initialisiert pocket mit Occlusion(x,z,across,deep)
                p.Y-=pocket*(.016f-.005f*pocket)*(1-Mathf.SmoothStep(.83f,1,Max(Abs(x),Abs(z))));  // ↳ Zieht pocket*(.016f-.005f*pocket)*… von p.Y ab
                V n=new V(Height(x-.03f,z)-Height(x+.03f,z),.063f,Height(x,z-.03f)-Height(x,z+.03f)).Normalized();  // ↳ Initialisiert n mit new V(Height(x-.03f,z)-Height(x+.03f,z),…
                float rim=Math.Clamp((Max(Abs(x),Abs(z))-.80f)*6.25f,0,1);  // ↳ Initialisiert rim mit den begrenzten Wert aus ((Max(Abs(x),Abs(z))-.80f)*6.25f,0,1)
                var edge=earth.Lerp(new Color("bdaf83"),rim*(.6f+.28f*Sin(31*x-18*z)));  // ↳ Initialisiert edge mit earth.Lerp(new Color("bdaf83"),rim*(.6f+…
                int a=Add(p,n,Tint(edge,Rand(.94f,1.04f)*(.76f+p.Y*2.05f)*(1-.55f*pocket)));  // ↳ Initialisiert a mit Add(p,n,Tint(edge,Rand(.94f,1.04f)*(.76f+p…
                if(i>0&&j>0)Quad(a,a-1,a-1-stride,a-stride,true,false);  // ↳ Ruft Quad auf, falls i>0&&j>0
                if(i>=2&&j>=2&&i%2==0&&j%2==0)Quad(a,a-2,a-2-2*stride,a-2*stride,false,true);  // ↳ Ruft Quad auf, falls i>=2&&j>=2&&i%2==0&&j%2==0
            }  // ↳ Ende von Zählschleife
            // The roots of each stone or piece of litter sample the actual
            // triangulated soil including planting hollows and vertex jitter.
            V Surface(float x,float z){  // ↳ Definiert die lokale Funktion Surface
                int column=Math.Clamp((int)((x+1)*count*.5f),1,count-2);  // ↳ Initialisiert column mit den begrenzten Wert aus ((int)((x+1)*count*.5f),1,count-2)
                int row=Math.Clamp((int)((z+1)*count*.5f),1,count-2);  // ↳ Initialisiert row mit den begrenzten Wert aus ((int)((z+1)*count*.5f),1,count-2)
                for(int j=row-1;j<=row+1;j++)for(int i=column-1;i<=column+1;i++){  // ↳ Wiederholt den Schritt, solange j<=row+1
                    int k=j*stride+i;  // ↳ Initialisiert k mit j*stride+i
                    var a=positions[k];  // ↳ Initialisiert a mit positions[k]
                    var b=positions[k+stride+1];  // ↳ Initialisiert b mit positions[k+stride+1]
                    var u=b-a;  // ↳ Initialisiert u mit b-a
                    for(int t=0;t<2;t++){  // ↳ Wiederholt den Schritt, solange t<2
                        var v=positions[k+(t==0?1:stride)]-a;  // ↳ Initialisiert v mit positions[k+(t==0?1:stride)]-a
                        float den=u.X*v.Z-v.X*u.Z;  // ↳ Initialisiert den mit u.X*v.Z-v.X*u.Z
                        float w=((x-a.X)*v.Z-(z-a.Z)*v.X)/den;  // ↳ Initialisiert w mit ((x-a.X)*v.Z-(z-a.Z)*v.X)/den
                        float h=((z-a.Z)*u.X-(x-a.X)*u.Z)/den;  // ↳ Initialisiert h mit ((z-a.Z)*u.X-(x-a.X)*u.Z)/den
                        if(w>=-.00001f&&h>=-.00001f&&h+w<=1.00001f)return a+u*w+v*h;  // ↳ Liefert a+u*w+v*h, falls w>=-.00001f&&h>=-.00001f&&h+w<=1.00001f
                    }  // ↳ Ende von Zählschleife
                }  // ↳ Ende von Zählschleife
                return SoilPoint(x,z);  // ↳ Liefert SoilPoint(x,z)
            }  // ↳ Ende von Surface
            for(int i=0;i<156;i++){  // ↳ Wiederholt den Schritt, solange i<156
                var p=Surface(Rand(-.89f,.89f),Rand(-.89f,.89f));  // ↳ Initialisiert p mit Surface(Rand(-.89f,.89f),Rand(-.89f,.89f))
                bool mineral=i%6==0;  // ↳ Initialisiert mineral mit i%6==0
                var c=mineral?new Color("63574b").Lerp(new("ab9d87"),Rand(.07f,1)):earth;  // ↳ Initialisiert c mit je nach mineral entweder new Color… oder earth
                c=Tint(c,Rand(.71f,1.08f));  // ↳ Setzt c auf Tint(c,Rand(.71f,1.08f))
                float rx=i>=84?Rand(.006f,.018f):Rand(.012f,.043f),rz=rx*Rand(.58f,1),h=rx*Rand(.31f,.83f);  // ↳ Legt rx, rz, h vom Typ float an
                var axis=Dir(Rand(0,Tau));  // ↳ Initialisiert axis mit Dir(Rand(0,Tau))
                var side=axis.Cross(Up);  // ↳ Initialisiert side mit axis.Cross(Up)
                int countSides=i>=84?4:5+i%3,start=positions.Count;  // ↳ Legt countSides, start vom Typ int an
                for(int j=0;j<countSides;j++){  // ↳ Wiederholt den Schritt, solange j<countSides
                    float a=Tau*j/countSides;  // ↳ Initialisiert a mit Tau*j/countSides
                    var d=(axis*(rx*Cos(a))+side*(rz*Sin(a)))*Rand(.83f,1.09f);  // ↳ Initialisiert d mit (axis*(rx*Cos(a))+side*(rz*Sin(a)))*Rand(…
                    var floor=Surface(p.X+d.X,p.Z+d.Z);  // ↳ Initialisiert floor mit Surface(p.X+d.X,p.Z+d.Z)
                    var n=d.Normalized();  // ↳ Initialisiert n mit d.Normalized()
                    Add(floor-Up*.006f,n,new Color(Tint(c,.49f),mineral?.48f:1));  // ↳ Ruft Add auf
                    var shoulder=p+d*Rand(.64f,.91f)+Up*h*Rand(.42f,.83f);  // ↳ Initialisiert shoulder mit p+d*Rand(.64f,.91f)+Up*h*Rand(.42f,.83f)
                    Add(shoulder,(n+Up*.75f).Normalized(),new Color(Tint(c,Rand(.78f,1.06f)),mineral?.48f:1));  // ↳ Ruft Add auf
                }  // ↳ Ende von Zählschleife
                int peak=Add(p+Up*h,Up,new Color(c,mineral?.48f:1));  // ↳ Initialisiert peak mit Add(p+Up*h,Up,new Color(c,mineral?.48f:1))
                for(int j=0;j<countSides;j++){  // ↳ Wiederholt den Schritt, solange j<countSides
                    int a=start+2*j,b=start+2*((j+1)%countSides);  // ↳ Legt a, b vom Typ int an
                    Quad(a,b,b+1,a+1,true,false);  // ↳ Ruft Quad auf
                    Face(a+1,b+1,peak,true,false);  // ↳ Ruft Face auf
                }  // ↳ Ende von Zählschleife
            }  // ↳ Ende von Zählschleife
            // Smaller loose crumbs are grouped near stone pockets and furrow breaks.
            // One mesh contains both the near scatter and the clear distant ridges.
            for(int j=0;j<93;j++){  // ↳ Wiederholt den Schritt, solange j<93
                float sx=Rand(-.914f,.914f),sz=Rand(-.914f,.914f);  // ↳ Legt sx, sz vom Typ float an
                int nearby=random.Next(2,7);  // ↳ Initialisiert nearby mit random.Next(2,7)
                for(int i=0;i<nearby;i++){  // ↳ Wiederholt den Schritt, solange i<nearby
                    var centre=Surface(sx+Rand(-.052f,.052f),sz+Rand(-.052f,.052f));  // ↳ Initialisiert centre mit Surface(sx+Rand(-.052f,.052f),sz+Rand(-…
                    float r=Rand(.0024f,.014f),length=Rand(.56f,1.96f);  // ↳ Legt r, length vom Typ float an
                    var x=Dir(Rand(0,Tau));var z=x.Cross(Up);  // ↳ Initialisiert x mit Dir(Rand(0,Tau))
                    var dust=earth.Lerp(new("9a886a"),Rand(.07f,.45f));  // ↳ Initialisiert dust mit earth.Lerp(new("9a886a"),Rand(.07f,.45f))
                    bool grit=Rand(0,1)<.27f;  // ↳ Initialisiert grit mit Rand(0,1)<.27f
                    if(grit)dust=new Color("5b5146").Lerp(new("baa684"),Rand(.02f,.86f));  // ↳ Setzt dust auf new Color("5b5146").Lerp(new("baa684")…, falls grit
                    var tint=Tint(dust,Rand(.71f,1.11f));  // ↳ Initialisiert tint mit Tint(dust,Rand(.71f,1.11f))
                    float layer=grit?.48f:1;  // ↳ Initialisiert layer mit je nach grit entweder .48f oder 1
                    int first=positions.Count;  // ↳ Initialisiert first mit positions.Count
                    for(int k=0;k<4;k++){  // ↳ Wiederholt den Schritt, solange k<4
                        float a=k*Tau/4;  // ↳ Initialisiert a mit k*Tau/4
                        var side=x*(length*Cos(a))+z*Sin(a);  // ↳ Initialisiert side mit x*(length*Cos(a))+z*Sin(a)
                        var at=centre+side*r;  // ↳ Initialisiert at mit centre+side*r
                        var p=Surface(at.X,at.Z);  // ↳ Initialisiert p mit Surface(at.X,at.Z)
                        Add(p-Up*.0018f,(side+Up*.44f).Normalized(),new Color(Tint(tint,.61f),layer));  // ↳ Ruft Add auf
                    }  // ↳ Ende von Zählschleife
                    Add(centre+Up*(r*Rand(.56f,.92f)),Up,new Color(tint,layer));  // ↳ Ruft Add auf
                    for(int k=0;k<4;k++)Face(first+k,first+(k+1)%4,first+4,true,false);  // ↳ Wiederholt den Schritt, solange k<4
                }  // ↳ Ende von Zählschleife
            }  // ↳ Ende von Zählschleife
            for(int i=0;i<32;i++){  // ↳ Wiederholt den Schritt, solange i<32
                var p=Surface(Rand(-.816f,.816f),Rand(-.816f,.816f));  // ↳ Initialisiert p mit Surface(Rand(-.816f,.816f),Rand(-.816f,…
                var d=Dir(Rand(0,Tau));  // ↳ Initialisiert d mit Dir(Rand(0,Tau))
                var side=d.Cross(Up);  // ↳ Initialisiert side mit d.Cross(Up)
                float size=Rand(.036f,.105f),bend=Rand(-.024f,.024f);  // ↳ Legt size, bend vom Typ float an
                int first=positions.Count;  // ↳ Initialisiert first mit positions.Count
                bool husk=i%3==0;  // ↳ Initialisiert husk mit i%3==0
                var straw=husk?new Color("996134"):new Color("ceac67");  // ↳ Initialisiert straw mit je nach husk entweder new Color… oder new Color…
                float width=husk?.017f:.0046f;  // ↳ Initialisiert width mit je nach husk entweder .017f oder .0046f
                for(int j=0;j<5;j++){  // ↳ Wiederholt den Schritt, solange j<5
                    float t=j*.25f;  // ↳ Initialisiert t mit j*.25f
                    var mid=p+d*(t*size)+side*(t*t*bend);  // ↳ Initialisiert mid mit p+d*(t*size)+side*(t*t*bend)
                    var fold=side*width*(.13f+.87f*Sin(PI*(.02f+.98f*t)));  // ↳ Initialisiert fold mit side*width*(.13f+.87f*Sin(PI*(.02f+.98f*t)…
                    var center=Surface(mid.X,mid.Z);  // ↳ Initialisiert center mit Surface(mid.X,mid.Z)
                    float lift=.003f*Sin(PI*t);  // ↳ Initialisiert lift mit .003f*Sin(PI*t)
                    var c=Tint(straw,Rand(.77f,1.01f));  // ↳ Initialisiert c mit Tint(straw,Rand(.77f,1.01f))
                    Add(Surface(mid.X-fold.X,mid.Z-fold.Z)+Up*(.002f+lift),Up,new Color(c,.2f));  // ↳ Ruft Add auf
                    Add(center+Up*(.001f+lift*2),Up,new Color(Tint(c,.72f),.2f));  // ↳ Ruft Add auf
                    Add(Surface(mid.X+fold.X,mid.Z+fold.Z)+Up*(.002f+lift),Up,new Color(c,.2f));  // ↳ Ruft Add auf
                    if(j==0)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls j==0
                    int k=first+j*3;  // ↳ Initialisiert k mit first+j*3
                    Quad(k-3,k-2,k+1,k,true,false);  // ↳ Ruft Quad auf
                    Quad(k-2,k-1,k+2,k+1,true,false);  // ↳ Ruft Quad auf
                }  // ↳ Ende von Zählschleife
            }  // ↳ Ende von Zählschleife
            return Bake(Soil(wet));  // ↳ Liefert Bake(Soil(wet))
        }  // ↳ Ende von Ground

        public ArrayMesh Thistles()  // ↳ Definiert Thistles mit Rückgabetyp ArrayMesh
        {  // ↳ Beginn von Thistles
            flexibility=.043f;  // ↳ Setzt flexibility auf .043f
            for(int i=0;i<9;i++){  // ↳ Wiederholt den Schritt, solange i<9
                var at=Stations?[i]??new Vector2(Rand(-.74f,.74f),Rand(-.8f,.8f));  // ↳ Initialisiert at mit Stations?[i] oder ersatzweise new Vector2(Rand(-…
                var p=SoilPoint(at.X,at.Y)-Up*.016f;  // ↳ Initialisiert p mit SoilPoint(at.X,at.Y)-Up*.016f
                roots.Add((positions.Count,p));  // ↳ Ergänzt (positions.Count,p) in roots
                var tip=p+Dir(i)*.047f+Up*Rand(.18f,.39f);  // ↳ Initialisiert tip mit p+Dir(i)*.047f+Up*Rand(.18f,.39f)
                Stalk(p,tip,.008f,.003f,new("8b8b31"));  // ↳ Ruft Stalk auf
                for(int j=0;j<9;j++)  // ↳ Wiederholt den Schritt, solange j<9
                    Blade(p.Lerp(tip,j*.075f),Dir(j*Step+i)*Rand(.064f,.132f)+Up*Rand(.01f,.09f),.021f,new("9eaf38"));  // ↳ Ruft Blade auf
                Flower(tip,Up,.048f,10,new("facc36"),new("b5780b"));  // ↳ Ruft Flower auf
            }  // ↳ Ende von Zählschleife
            return Bake(Leaves());  // ↳ Liefert Bake(Leaves())
        }  // ↳ Ende von Thistles

        static (V a,V b) Basis(V axis)  // ↳ Definiert Basis mit Rückgabetyp (V a,V b)
        {  // ↳ Beginn von Basis
            V a=axis.Cross(Abs(axis.Y)<.95f ? Up : V.Forward).Normalized();  // ↳ Initialisiert a mit axis.Cross(Abs(axis.Y)<.95f ? Up : V…
            return(a,axis.Cross(a));  // ↳ Liefert (a,axis.Cross(a))
        }  // ↳ Ende von Basis
        void Stalk(V from,V to,float r,float end,Color c,bool detail=false, int organ=0)  // ↳ Definiert die Aktion Stalk
        {  // ↳ Beginn von Stalk
            var (a,b)=Basis((to-from).Normalized());  // ↳ Setzt var (a,b) auf Basis((to-from).Normalized())
            int start=positions.Count;  // ↳ Initialisiert start mit positions.Count
            const int sides=6;  // ↳ Initialisiert sides mit 6
            for(int i=0;i<sides;i++){  // ↳ Wiederholt den Schritt, solange i<sides
                float t=i*Tau/sides;  // ↳ Initialisiert t mit i*Tau/sides
                var n=a*Cos(t)+b*Sin(t);  // ↳ Initialisiert n mit a*Cos(t)+b*Sin(t)
                Add(from+n*r,n,Tint(c,.74f),default,organ);Add(to+n*end,n,c,default,organ);  // ↳ Ruft Add auf
            }  // ↳ Ende von Zählschleife
            for(int i=0;i<sides;i++){  // ↳ Wiederholt den Schritt, solange i<sides
                int m=start+i*2,n=start+(i+1)%sides*2;  // ↳ Legt m, n vom Typ int an
                Quad(m,m+1,n+1,n,true,false);  // ↳ Ruft Quad auf
                if(!detail&&i%2==0){n=start+(i+2)%sides*2;Quad(m,m+1,n+1,n,false,true);}  // ↳ Führt den Zweig aus, wenn !detail&&i%2==0
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Stalk
        void Bulb(V p,V axis,float radius,float height,Color c,int slices=8,int rings=4,  // ↳ Definiert die Aktion Bulb
                  float taper=0,float lobes=0,bool detail=false,int organ=2)  // ↳ Übernimmt taper vom Typ float
        {  // ↳ Beginn von Bulb
            var (u,v)=Basis(axis);  // ↳ Setzt var (u,v) auf Basis(axis)
            int start=positions.Count;  // ↳ Initialisiert start mit positions.Count
            for(int j=0;j<=rings;j++){  // ↳ Wiederholt den Schritt, solange j<=rings
                float h=-Cos(PI*j/rings),rad=Sin(PI*j/rings)*(1+h*taper);  // ↳ Legt h, rad vom Typ float an
                if(j==0||j==rings)rad=0;  // ↳ Setzt rad auf 0, falls j==0||j==rings
                for(int i=0;i<slices;i++){  // ↳ Wiederholt den Schritt, solange i<slices
                    float a=Tau*i/slices,g=Sin(8*a)*lobes;  // ↳ Legt a, g vom Typ float an
                    var direction=u*Cos(a)+v*Sin(a);  // ↳ Initialisiert direction mit u*Cos(a)+v*Sin(a)
                    var n=(direction*(rad*height)+axis*((h-taper*rad*rad)*radius)  // ↳ Initialisiert n mit (direction*(rad*height)+axis*(…
                            -(v*Cos(a)-u*Sin(a))*(8*Cos(8*a)*lobes*rad*height)).Normalized();  // ↳ Ergänzt die Argumente von (direction*(rad*height)…
                    var pos=p+axis*(height*h)+direction*(radius*rad*(1+g));  // ↳ Initialisiert pos mit p+axis*(height*h)+direction*(radius*rad*(1…
                    Add(pos,n,Tint(c,(.88f+.14f*h)*(1+g)),new(pos.X-p.X,pos.Z-p.Z),organ);  // ↳ Ruft Add auf
                }  // ↳ Ende von Zählschleife
            }  // ↳ Ende von Zählschleife
            for(int j=1;j<=rings;j++)for(int i=0;i<slices;i++){  // ↳ Wiederholt den Schritt, solange j<=rings
                int a=start+j*slices+i,b=start+j*slices+(i+1)%slices;  // ↳ Legt a, b vom Typ int an
                Quad(a,b,b-slices,a-slices,true,false);  // ↳ Ruft Quad auf
                int span=rings>=4?2:1;  // ↳ Initialisiert span mit je nach rings>=4 entweder 2 oder 1
                if(detail||i%2!=0||j%span!=0)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls detail||i%2!=0||j%span!=0
                int width=slices>=8?2:1;  // ↳ Initialisiert width mit je nach slices>=8 entweder 2 oder 1
                b=start+j*slices+(i+width)%slices;  // ↳ Setzt b auf start+j*slices+(i+width)%slices
                Quad(a,b,b-span*slices,a-span*slices,false,true);  // ↳ Ruft Quad auf
                if(width==1){  // ↳ Führt den Zweig aus, wenn width==1
                    int next=start+j*slices+(i+2)%slices;  // ↳ Initialisiert next mit start+j*slices+(i+2)%slices
                    Quad(b,next,next-span*slices,b-span*slices,false,true);  // ↳ Ruft Quad auf
                }  // ↳ Ende von Bedingung width==1
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Bulb
        void Blade(V root,V d,float width,Color color,bool detail=false)  // ↳ Definiert die Aktion Blade
        {  // ↳ Beginn von Blade
            var n=Abs(d.Normalized().Y)<.99f ? Up : V.Forward;  // ↳ Initialisiert n mit je nach Abs(d.Normalized().Y)<… entweder Up oder V.Forward
            var side=n.Cross(d).Normalized()*width;  // ↳ Initialisiert side mit n.Cross(d).Normalized()*width
            var mid=root+d*.52f;  // ↳ Initialisiert mid mit root+d*.52f
            int a=Add(root,n,Tint(color,.63f));  // ↳ Initialisiert a mit Add(root,n,Tint(color,.63f))
            Add(mid+side,(n+side*6).Normalized(),color);  // ↳ Ruft Add auf
            Add(root+d,n,Tint(color,1.08f));  // ↳ Ruft Add auf
            Add(mid-side,(n-side*6).Normalized(),color);  // ↳ Ruft Add auf
            Quad(a,a+1,a+2,a+3,true,!detail);  // ↳ Ruft Quad auf
        }  // ↳ Ende von Blade

        void Flower(V center,V axis,float size,int count,Color color,Color heart)  // ↳ Definiert die Aktion Flower
        {  // ↳ Beginn von Flower
            var (u,v)=Basis(axis);  // ↳ Setzt var (u,v) auf Basis(axis)
            float disk=size*(count>=16?.49f:.33f);  // ↳ Initialisiert disk mit size*(count>=16?.49f:.33f)
            Bulb(center,axis,disk,disk*.32f,heart,count>=16?16:8,4,organ:0);  // ↳ Ruft Bulb auf
            for(int i=0;i<count;i++){  // ↳ Wiederholt den Schritt, solange i<count
                float a=i*Tau/count;  // ↳ Initialisiert a mit i*Tau/count
                var d=u*Cos(a)+v*Sin(a);  // ↳ Initialisiert d mit u*Cos(a)+v*Sin(a)
                float width=count>=16 ? 2.62f : 3.8f;  // ↳ Initialisiert width mit je nach count>=16 entweder 2.62f oder 3.8f
                var w=(u*-Sin(a)+v*Cos(a))*size*Min(.33f,width/count);  // ↳ Initialisiert w mit (u*-Sin(a)+v*Cos(a))*size*Min(.33f…
                var tip=center+d*size*Rand(.88f,1.07f)+axis*size*Rand(-.22f,.14f);  // ↳ Initialisiert tip mit center+d*size*Rand(.88f,1.07f)…
                var mid=center+d*size*.69f+axis*size*Rand(.012f,.114f);  // ↳ Initialisiert mid mit center+d*size*.69f+axis*size*Rand(.012f,…
                int Petal(V point,V normal,Color hue) =>  // ↳ Definiert die lokale Funktion Petal
                    Add(point,normal,hue,new(point.X-center.X,point.Z-center.Z),4);  // ↳ Ruft Add auf
                int k=Petal(center+d*disk*.74f,axis,count>=16 ? new Color("c76410") : Tint(color,.77f));  // ↳ Initialisiert k mit Petal(center+d*disk*.74f,axis,count>=16 ?…
                if(count>=16){  // ↳ Führt den Zweig aus, wenn count>=16
                    // Asymmetrical ligules around the floret disk, two rows per ray.
                    var ridge=axis*size*Rand(.035f,.066f);  // ↳ Initialisiert ridge mit axis*size*Rand(.035f,.066f)
                    var skew=d*size*Rand(.075f,.161f);  // ↳ Initialisiert skew mit d*size*Rand(.075f,.161f)
                    Petal(mid-w,(axis-d*.21f).Normalized(),Tint(color,.89f));  // ↳ Ruft Petal auf
                    Petal(tip-w*.48f-skew,axis,Tint(color,.96f));  // ↳ Ruft Petal auf
                    Petal(tip+ridge*.43f,axis,color);  // ↳ Ruft Petal auf
                    Petal(tip+w*.53f-skew*.72f,axis,Tint(color,.96f));  // ↳ Ruft Petal auf
                    Petal(mid+w,(axis+d*.26f).Normalized(),Tint(color,.86f));  // ↳ Ruft Petal auf
                    Petal(mid+ridge,axis,Tint(color,1.05f));  // ↳ Ruft Petal auf
                    for(int j=0;j<6;j++)Face(k+j,k+(j+1)%6,k+6,true,false);  // ↳ Wiederholt den Schritt, solange j<6
                    Quad(k,k+1,k+3,k+5,false,true);  // ↳ Ruft Quad auf
                    continue;  // ↳ Wechselt zum nächsten Durchlauf
                }  // ↳ Ende von Bedingung count>=16
                if(count==5){  // ↳ Führt den Zweig aus, wenn count==5
                    // Rounded, overlapping strawberry blossom petals.
                    var lap=w*1.13f;  // ↳ Initialisiert lap mit w*1.13f
                    Petal(mid-lap,axis,Tint(color,.93f));  // ↳ Ruft Petal auf
                    Petal(tip-lap*.64f-d*(size*.073f),axis,color);  // ↳ Ruft Petal auf
                    Petal(tip,axis,color);  // ↳ Ruft Petal auf
                    Petal(tip+lap*.64f-d*(size*.073f),axis,color);  // ↳ Ruft Petal auf
                    Petal(mid+lap,axis,Tint(color,.96f));  // ↳ Ruft Petal auf
                    Petal(mid+axis*size*.067f,axis,color);  // ↳ Ruft Petal auf
                    for(int j=0;j<6;j++)Face(k+j,k+(j+1)%6,k+6,true,false);  // ↳ Wiederholt den Schritt, solange j<6
                    Quad(k,k+1,k+3,k+5,false,true);  // ↳ Ruft Quad auf
                    continue;  // ↳ Wechselt zum nächsten Durchlauf
                }  // ↳ Ende von Bedingung count==5
                Petal(mid-w,(axis-d*.32f).Normalized(),Tint(color,.96f));  // ↳ Ruft Petal auf
                Petal(tip,axis,color);  // ↳ Ruft Petal auf
                Petal(mid+w,(axis+d*.15f).Normalized(),Tint(color,1.04f));  // ↳ Ruft Petal auf
                Petal(mid+axis*size*.075f,axis,Tint(color,count>=16?.99f:1.04f));  // ↳ Ruft Petal auf
                for(int j=0;j<4;j++)Face(k+j,k+(j+1)%4,k+4,true,false);  // ↳ Wiederholt den Schritt, solange j<4
                Quad(k,k+1,k+2,k+3,false,true);  // ↳ Ruft Quad auf
            }  // ↳ Ende von Zählschleife
            if(count>=16)for(int j=0;j<61;j++){  // ↳ Führt den Zweig aus, wenn count>=16
                float r=Sqrt(j/61f);  // ↳ Initialisiert r mit Sqrt(j/61f)
                var seed=center+(u*Cos(j*Step)+v*Sin(j*Step))*(disk*.91f*r)+axis*(disk*.315f*Sqrt(1-r*r));  // ↳ Initialisiert seed mit center+(u*Cos(j*Step)+v*Sin(j*Step))*…
                Bulb(seed,axis,.056f*disk,.06f*disk,new("ac752f"),4,2,detail:true,organ:0);  // ↳ Ruft Bulb auf
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Flower

        public ArrayMesh Grow(string key,int stage,int across,int deep,bool trained=false)  // ↳ Definiert Grow mit Rückgabetyp ArrayMesh
        {  // ↳ Beginn von Grow
            habit=key;  // ↳ Setzt habit auf key
            // The table that decides about wind damage also moves the plant:
            // how far it gives, how slowly it swings and how freely its leaves play.
            var sway=Sway(key,stage);  // ↳ Initialisiert sway mit Sway(key,stage)
            flexibility=sway.Give;  // ↳ Setzt flexibility auf sway.Give
            swing=sway.Swing;  // ↳ Setzt swing auf sway.Swing
            temper=sway.Temper;  // ↳ Setzt temper auf sway.Temper
            int plantCount=Stations?.Length??across*deep;  // ↳ Initialisiert plantCount mit Stations?.Length oder ersatzweise across*deep
            for(int index=0;index<plantCount;index++){  // ↳ Wiederholt den Schritt, solange index<plantCount
                int i=index%across,j=index/across;  // ↳ Legt i, j vom Typ int an
                // Changing the previous plant's geometry must never move its neighbours.
                random=new Random(1451+variant*751+i*67+j*13);  // ↳ Setzt random auf ein neues Objekt vom Typ Random
                var station=Stations?[j*across+i]??Station(i,j,across,deep);  // ↳ Initialisiert station mit Stations?[j*across+i… oder ersatzweise Station(i,j,across…
                var p=SoilPoint(station.X,station.Y)-Up*.033f;  // ↳ Initialisiert p mit SoilPoint(station.X,station.Y)-Up*.033f
                float s=(stage switch{1=>.26f,2=>.655f,3=>.875f,_=>1})*Rand(.89f,1.083f);  // ↳ Initialisiert s mit (stage switch{1=>.26f,2=>.655f,3=>.875f,_…
                float a=Rand(0,Tau);  // ↳ Initialisiert a mit Rand(0,Tau)
                float width=Rand(.84f,1.13f),height=Rand(.91f,1.12f);  // ↳ Legt width, height vom Typ float an
                spanScale=width;riseScale=height;  // ↳ Setzt spanScale auf width
                var lean=Dir(a+1.83f)*Rand(.014f,.093f);  // ↳ Initialisiert lean mit Dir(a+1.83f)*Rand(.014f,.093f)
                int first=positions.Count;  // ↳ Initialisiert first mit positions.Count
                roots.Add((first,p));  // ↳ Ergänzt (first,p) in roots
                int hingeStart=joints.Count;  // ↳ Initialisiert hingeStart mit joints.Count
                float baseFlex=flexibility;  // ↳ Initialisiert baseFlex mit flexibility
                flexibility*=Rand(.79f,1.18f);  // ↳ Multipliziert flexibility mit Rand(.79f,1.18f)
                if(stage==1)Seedling(p,a,key);  // ↳ Ruft Seedling auf, falls stage==1
                else switch(key){  // ↳ Führt den Alternativzweig aus
                    case "radish": Roots(p,s,a,false,stage);break;  // ↳ Behandelt den Wert "radish"
                    case "carrot": Roots(p,s,a,true,stage);break;  // ↳ Behandelt den Wert "carrot"
                    case "lettuce": Lettuce(p,s,a,stage);break;  // ↳ Behandelt den Wert "lettuce"
                    case "berry": Strawberry(p,s,a,stage);break;  // ↳ Behandelt den Wert "berry"
                    case "tomato": Tomatoes(p,s,a,stage,trained);break;  // ↳ Behandelt den Wert "tomato"
                    case "pumpkin": Pumpkin(p,s,a,stage);break;  // ↳ Behandelt den Wert "pumpkin"
                    case "lavender": Lavender(p,s,a,stage);break;  // ↳ Behandelt den Wert "lavender"
                    case "sunflower": Sunflower(p,s,a,stage);break;  // ↳ Behandelt den Wert "sunflower"
                    default: CatalogueForm(key,p,s,a,stage);break;  // ↳ Behandelt alle übrigen Werte
                }  // ↳ Ende von Fallunterscheidung für key
                flexibility=baseFlex;  // ↳ Setzt flexibility auf baseFlex
                // The same affine growth habit is repeated at each phenophase.
                var shape=new V(width,height,width);  // ↳ Initialisiert shape mit ein neues Objekt vom Typ V
                for(int h=hingeStart;h<joints.Count;h++){  // ↳ Wiederholt den Schritt, solange h<joints.Count
                    var hinge=joints[h];  // ↳ Initialisiert hinge mit joints[h]
                    var offset=hinge.pivot-p;  // ↳ Initialisiert offset mit hinge.pivot-p
                    hinge.pivot=p+offset*shape+lean*offset.Y;  // ↳ Setzt hinge.pivot auf p+offset*shape+lean*offset.Y
                    joints[h]=hinge;  // ↳ Setzt joints[h] auf hinge
                }  // ↳ Ende von Zählschleife
                for(int n=first;n<positions.Count;n++){  // ↳ Wiederholt den Schritt, solange n<positions.Count
                    // Alpha carries a local index. The opaque shader reads four bytes per root.
                    colors[n]=new(colors[n],(Field==null?1+index:129+index%PlantSignals.Block)/255f);  // ↳ Setzt colors[n] auf eine neue Instanz mit (colors[n],(Field==null?1+index:129…
                    var q=positions[n]-p;  // ↳ Initialisiert q mit positions[n]-p
                    positions[n]=p+q*shape+lean*q.Y;  // ↳ Setzt positions[n] auf p+q*shape+lean*q.Y
                    var norm=normals[n];  // ↳ Initialisiert norm mit normals[n]
                    normals[n]=new V(norm.X/width,(norm.Y-lean.Dot(norm)/width)/height,norm.Z/width).Normalized();  // ↳ Setzt normals[n] auf new V(norm.X/width,(norm.Y-lean.Dot(norm…
                    if(surfaceType[n].X==4)bladeCoordinates[n]*=width;  // ↳ Multipliziert bladeCoordinates[n] mit width, falls surfaceType[n].X==4
                    else if(MathF.Round(surfaceType[n].X) is 2 or 5){  // ↳ Sonst gilt die Bedingung MathF.Round(surfaceType[n].X) is 2 or 5
                        float type=MathF.Round(surfaceType[n].X);  // ↳ Initialisiert type mit den gerundeten Wert aus (surfaceType[n].X)
                        float lever=(surfaceType[n].X-type);  // ↳ Initialisiert lever mit (surfaceType[n].X-type)
                        var offset=bladeCoordinates[n]*width+new Vector2(lean.X,lean.Z)*lever;  // ↳ Initialisiert offset mit bladeCoordinates[n]*width+new Vector2(lean…
                        bladeCoordinates[n]=offset;  // ↳ Setzt bladeCoordinates[n] auf offset
                        surfaceType[n]=new(type+lever*height,surfaceType[n].Y);  // ↳ Setzt surfaceType[n] auf eine neue Instanz mit (type+lever*height,surfaceType[n].Y)
                    }  // ↳ Ende von Bedingung MathF.Round(surfaceType[n].X) is…
                }  // ↳ Ende von Zählschleife
            }  // ↳ Ende von Zählschleife
            var mesh=Bake(Leaves());  // ↳ Schließt das gemeinsame Blatt- und Fruchtmodell einmal je Wachstumsphase ab.
            if(key is "pea" or "bean")mesh.SetMeta("bloom_pods",new Vector3I(podFlowers,greenPods,ripePods));  // ↳ Verknüpft die Anzahlen der tatsächlich erzeugten Blüten und Hülsen mit dem jeweiligen Modell.
            return mesh;  // ↳ Übergibt das fertige Modell ohne Eingriff in die Warenmenge.
        }  // ↳ Ende von Grow
        // The root stays embedded in its own furrow. A carrot has a flat,
        // sometimes green shoulder, a radish a swollen neck with a pale heel.
        V Shoulder(V p,float s,float angle,bool carrot,int stage)  // ↳ Definiert Shoulder mit Rückgabetyp V
        {  // ↳ Beginn von Shoulder
            float fullness=Rand(.87f,1.08f),rib=Rand(.029f,.083f),narrow=Rand(.83f,1);  // ↳ Legt fullness, rib, narrow vom Typ float an
            float emerge=Rand(.79f,1.12f);  // ↳ Initialisiert emerge mit Rand(.79f,1.12f)
            var body=carrot?new Color("d86d22").Lerp(new("ea9134"),Rand(0,1)):  // ↳ Initialisiert body mit je nach carrot entweder new Color… oder new Color…
                new Color("97222e").Lerp(new("da233b"),Rand(.07f,.88f));  // ↳ Ruft Lerp auf
            var bud=carrot?body.Lerp(new("77823a"),Rand(.18f,.71f)):new Color("d9655c");  // ↳ Initialisiert bud mit je nach carrot entweder body.Lerp(new… oder new Color…
            if(stage==2)return p+Up*.023f;  // ↳ Liefert p+Up*.023f, falls stage==2
            float radius=(carrot?.039f:.057f)*s*fullness*(stage==3?.76f:1);  // ↳ Initialisiert radius mit (carrot?.039f:.057f)*s*fullness*(stage==3?…
            float depth=(carrot?.115f:.073f)*s;  // ↳ Initialisiert depth mit (carrot?.115f:.073f)*s
            float exposed=radius*emerge*(carrot?.58f:.91f);  // ↳ Initialisiert exposed mit radius*emerge*(carrot?.58f:.91f)
            var x=Dir(angle);  // ↳ Initialisiert x mit Dir(angle)
            var z=x.Cross(Up);  // ↳ Initialisiert z mit x.Cross(Up)
            // The root sits in the planting hollow. Even a small young
            // carrot still needs its green collar above the surrounding soil.
            var centre=p+Up*Max((carrot?.011f:-.006f)/riseScale,.043f/riseScale-exposed);  // ↳ Initialisiert centre mit p+Up*Max((carrot?.011f:-.006f)/riseScale,…
            ReadOnlySpan<float> profile=carrot?[.43f,.68f,.9f,.99f,1,.92f,.67f,.32f,0]:  // ↳ Initialisiert profile mit je nach carrot entweder [.43f,.68f,.9f,… oder [.085f,.38f,.76f,…
                [.085f,.38f,.76f,.91f,1,.93f,.73f,.37f,0];  // ↳ Ergänzt den Wert für profile
            float HeightAt(int row)=>row<=4?depth*(row*.25f-1):exposed*Sin((row-4)*PI/8);  // ↳ Definiert die lokale Funktion HeightAt
            int start=positions.Count;  // ↳ Initialisiert start mit positions.Count
            const int columns=18;  // ↳ Initialisiert columns mit 18
            for(int j=0;j<=8;j++){  // ↳ Wiederholt den Schritt, solange j<=8
                float h=HeightAt(j);  // ↳ Initialisiert h mit HeightAt(j)
                int a=Math.Max(0,j-1),b=Math.Min(8,j+1);  // ↳ Legt a, b vom Typ int an
                float rise=HeightAt(b)-HeightAt(a),slope=radius*(profile[b]-profile[a]);  // ↳ Legt rise, slope vom Typ float an
                var ink=j<3&&!carrot?new Color("efdeb9").Lerp(body,j*.44f):j>5?body.Lerp(bud,(j-5)/3f):body;  // ↳ Initialisiert ink mit je nach j<3&&!carrot entweder new Color… oder j>5?body.Lerp(bud…
                for(int i=0;i<columns;i++){  // ↳ Wiederholt den Schritt, solange i<columns
                    float t=i*Tau/columns;  // ↳ Initialisiert t mit i*Tau/columns
                    float groove=Cos(4*t+angle+.17f*j);  // ↳ Initialisiert groove mit Cos(4*t+angle+.17f*j)
                    var radial=x*Cos(t)+z*(narrow*Sin(t));  // ↳ Initialisiert radial mit x*Cos(t)+z*(narrow*Sin(t))
                    var normal=((x*Cos(t)+z*(Sin(t)/narrow))*rise-Up*slope).Normalized();  // ↳ Initialisiert normal mit ((x*Cos(t)+z*(Sin(t)/narrow)…
                    var q=centre+Up*h+radial*(radius*profile[j]*(1+rib*groove))+x*(.085f*h);  // ↳ Initialisiert q mit centre+Up*h+radial*(radius*profile[j]*(1…
                    Add(q,normal,Tint(ink,(.82f+.033f*j)*(1+.053f*groove)),new(i/(float)columns,j*.125f),6);  // ↳ Ruft Add auf
                }  // ↳ Ende von Zählschleife
                if(j==0)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls j==0
                for(int i=0;i<columns;i++){  // ↳ Wiederholt den Schritt, solange i<columns
                    int u=start+j*columns+i,v=start+j*columns+(i+1)%columns;  // ↳ Legt u, v vom Typ int an
                    Quad(u,v,v-columns,u-columns,true,false);  // ↳ Ruft Quad auf
                    if((j&1)!=0||(i&1)!=0)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls (j&1)!=0||(i&1)!=0
                    v=start+j*columns+(i+2)%columns;  // ↳ Setzt v auf start+j*columns+(i+2)%columns
                    Quad(u,v,v-2*columns,u-2*columns,false,true);  // ↳ Ruft Quad auf
                }  // ↳ Ende von Zählschleife
            }  // ↳ Ende von Zählschleife
            return centre+Up*(exposed-.009f*s)+x*(exposed*.085f);  // ↳ Liefert centre+Up*(exposed-.009f*s)+x*(exposed*…
        }  // ↳ Ende von Shoulder

        void Roots(V p,float s,float angle,bool carrot,int stage)  // ↳ Definiert die Aktion Roots
        {  // ↳ Beginn von Roots
            p=Shoulder(p,s,angle,carrot,stage);  // ↳ Setzt p auf Shoulder(p,s,angle,carrot,stage)
            int shoots=carrot?random.Next(7,10):random.Next(8,12);  // ↳ Initialisiert shoots mit je nach carrot entweder random.Next(7,10) oder random.Next(8,12)
            float spread=Rand(.86f,1.21f),erect=Rand(.83f,1.09f);  // ↳ Legt spread, erect vom Typ float an
            float petiole=Rand(0,1);  // ↳ Initialisiert petiole mit Rand(0,1)
            // Outer leaves emerge first. A new stage adds inner shoots without
            // changing the compass bearing or curvature of the established ones.
            int visible=shoots-(stage==2?2:stage==3?1:0);  // ↳ Initialisiert visible mit shoots-(stage==2?2:stage==3?1:0)
            for(int i=0;i<visible;i++){  // ↳ Wiederholt den Schritt, solange i<visible
                float age=i/(float)(shoots-1);  // ↳ Initialisiert age mit i/(float)(shoots-1)
                var d=Dir(angle+Step*i+Rand(-.19f,.19f));  // ↳ Initialisiert d mit Dir(angle+Step*i+Rand(-.19f,.19f))
                float h=(carrot?Rand(.326f,.501f):Rand(.21f,.339f))*s*erect;  // ↳ Initialisiert h mit (carrot?Rand(.326f,.501f):Rand(.21f,.339f)…
                float reach=s*spread*(carrot?Rand(.174f,.263f):Rand(.146f,.218f))*(1-.74f*age);  // ↳ Initialisiert reach mit s*spread*(carrot?Rand(.174f,.263f):Rand(…
                var stem=d*reach+Up*(h*(.69f+.47f*age));  // ↳ Initialisiert stem mit d*reach+Up*(h*(.69f+.47f*age))
                var c=Tint(carrot?new("709337"):new("478230"),Rand(.88f,1.09f));  // ↳ Initialisiert c mit Tint(carrot?new("709337"):new("478230")…
                c=c.Lerp(new Color("a4be54"),age*.29f);  // ↳ Setzt c auf c.Lerp(new Color("a4be54"),age*.29f)
                int first=positions.Count;  // ↳ Initialisiert first mit positions.Count
                if(carrot)CarrotFrond(p,stem,d,s,c);  // ↳ Ruft CarrotFrond auf, falls carrot
                else{  // ↳ Führt den Alternativzweig aus
                    var tip=p+stem*.48f;  // ↳ Initialisiert tip mit p+stem*.48f
                    var middle=p+stem*.19f+Up*.012f*s;  // ↳ Initialisiert middle mit p+stem*.19f+Up*.012f*s
                    var blush=new Color("a9af54").Lerp(new("a04c51"),petiole*(1-age*.66f));  // ↳ Initialisiert blush mit new Color("a9af54").Lerp(new("a04c51")…
                    Stalk(p,middle,.0058f*s,.0046f*s,blush);  // ↳ Ruft Stalk auf
                    Stalk(middle,tip,.0046f*s,.0033f*s,blush.Lerp(c,.68f));  // ↳ Ruft Stalk auf
                    Leaf(tip,d,s*(.201f-.099f*age),s*Rand(.081f,.111f),h*(.314f+.393f*age),  // ↳ Ruft Leaf auf
                         (.051f-.023f*age)*s,Rand(-.25f,.21f),c,.129f,24);  // ↳ Übergibt (.051f-.023f*age)*s
                }  // ↳ Ende von Alternativzweig
                Hinge(first,p,d,(carrot?.322f:.371f)-.151f*age);  // ↳ Ruft Hinge auf
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Roots
        void Lettuce(V p,float s,float angle,int stage)  // ↳ Definiert die Aktion Lettuce
        {  // ↳ Beginn von Lettuce
            // The outside leaves spread while the youngest leaves close over the heart.
            int wrappers=random.Next(8,12), head=random.Next(11,16);  // ↳ Legt wrappers, head vom Typ int an
            float cup=Rand(.69f,1.22f),rim=Rand(.79f,1.24f),turn=Step+Rand(-.138f,.138f);  // ↳ Legt cup, rim, turn vom Typ float an
            float rimFlush=Math.Clamp((1.014f-rim)*5.76f,0,.90f);  // ↳ Initialisiert rimFlush mit den begrenzten Wert aus ((1.014f-rim)*5.76f,0,.90f)
            float close=stage==2?.18f:stage==3?.62f:1;  // ↳ Initialisiert close mit je nach stage==2 entweder .18f oder stage==3?.62f:1
            var shade=new Color("316c30").Lerp(new("608e35"),Rand(0,1));  // ↳ Initialisiert shade mit new Color("316c30").Lerp(new("608e35")…
            int grown=wrappers+(int)(head*(.47f+.53f*close));  // ↳ Initialisiert grown mit wrappers+(int)(head*(.47f+.53f*close))
            Stalk(p,p+Up*.129f*s,.023f*s,.015f*s,new("abcd66"));  // ↳ Ruft Stalk auf
            for(int i=0;i<grown;i++){  // ↳ Wiederholt den Schritt, solange i<grown
                float t=Math.Clamp((i-wrappers+2f)/(head+1),0,1);  // ↳ Initialisiert t mit den begrenzten Wert aus ((i-wrappers+2f)/(head+1),0,1)
                var d=Dir(angle+i*turn+Rand(-.14f,.14f));  // ↳ Initialisiert d mit Dir(angle+i*turn+Rand(-.14f,.14f))
                float fold=t*close, spread=Rand(.89f,1.09f);  // ↳ Legt fold, spread vom Typ float an
                var color=shade.Lerp(new("a7c44e"),Math.Clamp(.128f*i/wrappers+.59f*t,0,1));  // ↳ Initialisiert color mit shade.Lerp(new("a7c44e"),Math.Clamp(…
                var from=p+Up*s*(.028f+.052f*t)+d*(.019f*s*t);  // ↳ Initialisiert from mit p+Up*s*(.028f+.052f*t)+d*(.019f*s*t)
                float rise=i<wrappers?Rand(.082f,.154f):.167f+.099f*cup*t;  // ↳ Initialisiert rise mit je nach i<wrappers entweder Rand(.082f,.154f) oder .167f+.099f*cup*t
                int start=positions.Count;  // ↳ Initialisiert start mit positions.Count
                Leaf(from,d,s*spread*(.307f-.081f*t-.147f*fold),  // ↳ Ruft Leaf auf
                    (.169f-.064f*t)*s*spread,s*rise*(1.09f+.15f*t),s*(.087f+.034f*fold),  // ↳ Übergibt (.169f-.064f*t)*s*spread
                    .25f+.57f*t*cup,Tint(color,Rand(.91f,1.065f)),.197f*rim,18);  // ↳ Übergibt .25f+.57f*t*cup
                if(rimFlush>0)for(int k=start;k<positions.Count;k++){  // ↳ Führt den Zweig aus, wenn rimFlush>0
                    var at=bladeCoordinates[k];  // ↳ Initialisiert at mit bladeCoordinates[k]
                    float red=rimFlush*(1-.85f*t)*Mathf.SmoothStep(.49f,1,at.Y+.27f*Abs(at.X));  // ↳ Initialisiert red mit rimFlush*(1-.85f*t)*Mathf.SmoothStep(.49f…
                    colors[k]=colors[k].Lerp(new("893834"),red);  // ↳ Setzt colors[k] auf colors[k].Lerp(new("893834"),red)
                }  // ↳ Ende von Zählschleife
                Hinge(start,from,d,.079f+.11f*(1-t)*cup);  // ↳ Ruft Hinge auf
            }  // ↳ Ende von Zählschleife
            if(stage>=3){  // ↳ Führt den Zweig aus, wenn stage>=3
                int layers=stage==4?7:4;  // ↳ Initialisiert layers mit je nach stage==4 entweder 7 oder 4
                for(int j=0;j<layers;j++){  // ↳ Wiederholt den Schritt, solange j<layers
                    var d=Dir(angle+(j+grown)*turn);  // ↳ Initialisiert d mit Dir(angle+(j+grown)*turn)
                    float u=j/(float)layers;  // ↳ Initialisiert u mit j/(float)layers
                    // Curl the young leaves over the head in opposite arcs.
                    var from=p+Up*(.079f+.038f*u)*s;  // ↳ Initialisiert from mit p+Up*(.079f+.038f*u)*s
                    float breadth=(.052f-.025f*u)*s;  // ↳ Initialisiert breadth mit (.052f-.025f*u)*s
                    int first=positions.Count;  // ↳ Initialisiert first mit positions.Count
                    Leaf(from,d,breadth*.93f,breadth,s*(.117f-.025f*u),  // ↳ Ruft Leaf auf
                        s*(.067f-.031f*u),1.01f-.163f*u,Tint(new("bfd957"),.96f+.12f*u),.155f,10);  // ↳ Übergibt s*(.067f-.031f*u)
                    Hinge(first,from,d,.067f);  // ↳ Ruft Hinge auf
                }  // ↳ Ende von Zählschleife
                // Older leaves spread under the upright wrappers. Append them
                // after the heart so all existing leaf shapes keep their seed.
                for(int i=0;i<4;i++){  // ↳ Wiederholt den Schritt, solange i<4
                    var d=Dir(angle+(i+.41f)*Tau/4+Rand(-.19f,.19f));  // ↳ Initialisiert d mit Dir(angle+(i+.41f)*Tau/4+Rand(-.19f,.19f))
                    var basePoint=p+Up*.042f*s;  // ↳ Initialisiert basePoint mit p+Up*.042f*s
                    int first=positions.Count;  // ↳ Initialisiert first mit positions.Count
                    Leaf(basePoint,d,Rand(.365f,.418f)*s,Rand(.153f,.196f)*s,  // ↳ Ruft Leaf auf
                        .061f*s,.083f*s,.21f,Tint(shade,Rand(.83f,1.04f)),.184f,14);  // ↳ Übergibt .061f*s
                    Hinge(first,basePoint,d,.103f);  // ↳ Ruft Hinge auf
                }  // ↳ Ende von Zählschleife
            }  // ↳ Ende von Bedingung stage>=3
        }  // ↳ Ende von Lettuce
        void Strawberry(V p,float s,float angle,int stage)  // ↳ Definiert die Aktion Strawberry
        {  // ↳ Beginn von Strawberry
            int leafCount=random.Next(5,8);  // ↳ Initialisiert leafCount mit random.Next(5,8)
            float arch=Rand(.88f,1.08f);  // ↳ Initialisiert arch mit Rand(.88f,1.08f)
            var petiole=new Color("7d9031").Lerp(new("975036"),Rand(.09f,.64f));  // ↳ Initialisiert petiole mit new Color("7d9031").Lerp(new("975036")…
            var leafInk=new Color("387336").Lerp(new("699738"),Rand(.09f,.71f));  // ↳ Initialisiert leafInk mit new Color("387336").Lerp(new("699738")…
            for(int j=0;j<leafCount;j++){  // ↳ Wiederholt den Schritt, solange j<leafCount
                float age=j/(leafCount-1f),a=angle+j*Step+Rand(-.19f,.19f);  // ↳ Legt age, a vom Typ float an
                var d=Dir(a);  // ↳ Initialisiert d mit Dir(a)
                float rise=(.129f+.113f*age)*Rand(.93f,1.19f)*arch;  // ↳ Initialisiert rise mit (.129f+.113f*age)*Rand(.93f,1.19f)*arch
                var centre=p+(d*((.197f-.118f*age)*Rand(.81f,1.09f))+Up*rise)*s;  // ↳ Initialisiert centre mit p+(d*((.197f-.118f*age)*Rand(.81f,1.09f))…
                var bend=p.Lerp(centre,.51f)+Up*(.018f*s);  // ↳ Initialisiert bend mit p.Lerp(centre,.51f)+Up*(.018f*s)
                int start=positions.Count;  // ↳ Initialisiert start mit positions.Count
                Stalk(p,bend,.0051f*s,.0041f*s,petiole);  // ↳ Ruft Stalk auf
                Stalk(bend,centre,.0041f*s,.0033f*s,petiole.Lerp(leafInk,.65f));  // ↳ Ruft Stalk auf
                float spread=Rand(.97f,1.35f),fan=Rand(.89f,1.1f)*(1.08f-.22f*age);  // ↳ Legt spread, fan vom Typ float an
                for(int k=-1;k<=1;k++){  // ↳ Wiederholt den Schritt, solange k<=1
                    var green=Tint(leafInk,Rand(.83f,1.08f)+age*.1f);  // ↳ Initialisiert green mit Tint(leafInk,Rand(.83f,1.08f)+age*.1f)
                    float length=(k==0?.151f:.119f)*fan*Rand(.96f,1.08f);  // ↳ Initialisiert length mit (k==0?.151f:.119f)*fan*Rand(.96f,1.08f)
                    Leaf(centre,Dir(a+k*spread+Rand(-.08f,.08f)),length*s,.062f*fan*s,  // ↳ Ruft Leaf auf
                        (.004f+.042f*age)*s,Rand(.022f,.038f)*s,-.31f,green,.12f,12);  // ↳ Übergibt (.004f+.042f*age)*s
                }  // ↳ Ende von Zählschleife
                Hinge(start,p,d,.327f-.157f*age);  // ↳ Ruft Hinge auf
            }  // ↳ Ende von Zählschleife
            if(stage<3)return;  // ↳ Beendet den Aufruf, falls stage<3
            int trusses=random.Next(2,5);  // ↳ Initialisiert trusses mit random.Next(2,5)
            float turn=Rand(1.02f,1.53f);  // ↳ Initialisiert turn mit Rand(1.02f,1.53f)
            for(int j=0;j<trusses;j++){  // ↳ Wiederholt den Schritt, solange j<trusses
                var d=Dir(angle+turn+j*Step+Rand(-.29f,.29f));  // ↳ Initialisiert d mit Dir(angle+turn+j*Step+Rand(-.29f,.29f))
                int arms=random.Next(2,4);  // ↳ Initialisiert arms mit random.Next(2,4)
                float height=Rand(.161f,.203f);  // ↳ Initialisiert height mit Rand(.161f,.203f)
                var fork=p+(d*Rand(.11f,.153f)+Up*height)*s;  // ↳ Initialisiert fork mit p+(d*Rand(.11f,.153f)+Up*height)*s
                var shoulder=p.Lerp(fork,.56f)+Up*(.026f*s);  // ↳ Initialisiert shoulder mit p.Lerp(fork,.56f)+Up*(.026f*s)
                Stalk(p,shoulder,.005f*s,.0042f*s,petiole);  // ↳ Ruft Stalk auf
                Stalk(shoulder,fork,.0042f*s,.0037f*s,new("68802b"));  // ↳ Ruft Stalk auf
                for(int k=0;k<arms;k++){  // ↳ Wiederholt den Schritt, solange k<arms
                    float age=Math.Clamp(1-.15f*j-.195f*k+.071f*Sin(angle+2*j),0,1);  // ↳ Initialisiert age mit den begrenzten Wert aus (1-.15f*j-.195f*k+.071f*Sin(angle+2*j),0,1…
                    float load=(stage==4?.74f+.3f*age:.49f)*Rand(.9f,1.04f);  // ↳ Initialisiert load mit (stage==4?.74f+.3f*age:.49f)*Rand(.9f,1…
                    float side=k switch{0=>-.085f,1=>.079f,_=>0};  // ↳ Initialisiert side mit den passenden Fall für k
                    var ray=d*(k==2?.172f:.092f)+d.Cross(Up)*side;  // ↳ Initialisiert ray mit d*(k==2?.172f:.092f)+d.Cross(Up)*side
                    var top=fork+(ray+Up*Rand(.069f,.11f))*s;  // ↳ Initialisiert top mit fork+(ray+Up*Rand(.069f,.11f))*s
                    if(stage==3?age<.89f:age<.53f){  // ↳ Führt den Zweig aus, wenn stage==3?age<.89f:age<.53f
                        Stalk(fork,top,.0037f*s,.002f*s,new("62812c"));  // ↳ Ruft Stalk auf
                        Flower(top,(d*.58f+Up).Normalized(),s*.044f,5,new("fffbed"),new("fcc945"));  // ↳ Ruft Flower auf
                        continue;  // ↳ Wechselt zum nächsten Durchlauf
                    }  // ↳ Ende von Bedingung stage==3?age<.89f:age<.53f
                    var end=top+(d*.045f-Up*(.09f*load))*s;  // ↳ Initialisiert end mit top+(d*.045f-Up*(.09f*load))*s
                    FruitStem(fork,top,end,s);  // ↳ Ruft FruitStem auf
                    var ink=stage==3?new Color("bfd179"):age<.69f?  // ↳ Initialisiert ink mit je nach stage==3 entweder new Color… oder age<.69f? new…
                        new Color("efcd7b").Lerp(new("ee5336"),(age-.53f)/.16f):  // ↳ Ruft Lerp auf
                        new Color("ee5336").Lerp(new("9f1323"),(age-.69f)/.31f);  // ↳ Ruft Lerp auf
                    Berry(end,s*load,ink);  // ↳ Ruft Berry auf
                }  // ↳ Ende von Zählschleife
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Strawberry

        void Tomatoes(V p,float s,float angle,int stage,bool trained)  // ↳ Definiert die Aktion Tomatoes
        {  // ↳ Beginn von Tomatoes
            V main=p;  // ↳ Initialisiert main mit p
            Color green=new("35682d");  // ↳ Initialisiert green mit eine neue Instanz mit ("35682d")
            // Draw all foliage first. Flower petals and fruit consume different
            // random samples and must never reposition a later branch.
            Span<V> joints=stackalloc V[4];  // ↳ Initialisiert joints mit stackalloc V[4]
            float turn=Step+Rand(-.14f,.14f), arch=Rand(-.26f,.34f);  // ↳ Legt turn, arch vom Typ float an
            int pairs=random.Next(3,5);  // ↳ Initialisiert pairs mit random.Next(3,5)
            // Leaves on indeterminate plants part around fruit-bearing trusses.
            float internode=Rand(.163f,.195f);  // ↳ Initialisiert internode mit Rand(.163f,.195f)
            // A cordon grown under glass sets its lower clusters in front of
            // the foliage and carries its tips up towards the pitched roof.
            // Keep the roots, cultivar, stake feet and spacing unchanged.
            if(trained){  // ↳ Führt den Zweig aus, wenn trained
                internode=(.195f+.011f*Sin(angle*2.7f))/riseScale;  // ↳ Setzt internode auf (.195f+.011f*Sin(angle*2.7f))/riseScale
                s=Math.Min(1.02f,s+(stage==3?.103f:.047f));  // ↳ Setzt s auf den kleineren Wert aus (1.02f,s+(stage==3?.103f:.047f))
            }  // ↳ Ende von Bedingung trained
            for(int j=0;j<9;j++){  // ↳ Wiederholt den Schritt, solange j<9
                var d=Dir(angle+j*turn);  // ↳ Initialisiert d mit Dir(angle+j*turn)
                var next=p+(Up*(j+1)*internode+Dir(angle+arch*j)*(.013f*(j+1))+d*Rand(.007f,.019f))*s;  // ↳ Initialisiert next mit p+(Up*(j+1)*internode+Dir(angle+arch*j)*(…
                Stalk(main,next,s*(.021f-j*.0017f),s*(.019f-j*.0017f),green);  // ↳ Ruft Stalk auf
                main=next;  // ↳ Setzt main auf next
                if(j==0)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls j==0
                if(j is 3 or 4 or 6 or 8)joints[j/2-1]=main;  // ↳ Setzt joints[j/2-1] auf main, falls j is 3 or 4 or 6 or 8
                float reach=(.404f-.016f*j)*Rand(.84f,1.16f);  // ↳ Initialisiert reach mit (.404f-.016f*j)*Rand(.84f,1.16f)
                var branch=main+(d*reach+Up*(Rand(.124f,.236f)+(trained?.044f:0)))*s;  // ↳ Initialisiert branch mit main+(d*reach+Up*(Rand(.124f,.236f)+…
                var bend=main.Lerp(branch,.55f)+Up*(.048f*s);  // ↳ Initialisiert bend mit main.Lerp(branch,.55f)+Up*(.048f*s)
                int first=positions.Count;  // ↳ Initialisiert first mit positions.Count
                Stalk(main,bend,.009f*s,.006f*s,green);  // ↳ Ruft Stalk auf
                Stalk(bend,branch,.006f*s,.003f*s,green);  // ↳ Ruft Stalk auf
                var side=d.Cross(Up);  // ↳ Initialisiert side mit d.Cross(Up)
                int leaflets=j>=7?2:random.Next(2,5);  // ↳ Initialisiert leaflets mit je nach j>=7 entweder 2 oder random.Next(2,5)
                for(int k=0;k<leaflets;k++){  // ↳ Wiederholt den Schritt, solange k<leaflets
                    float along=.21f+.59f*k/(leaflets-1);  // ↳ Initialisiert along mit .21f+.59f*k/(leaflets-1)
                    var bud=along<.55f?main.Lerp(bend,along/.55f):bend.Lerp(branch,(along-.55f)/.45f);  // ↳ Initialisiert bud mit je nach along<.55f entweder main.Lerp(bend… oder bend.Lerp(branch,…
                    for(int sign=-1;sign<=1;sign+=2){  // ↳ Wiederholt den Schritt, solange sign<=1
                        var e=(side*sign+d*(.22f+.26f*k)).Normalized();  // ↳ Initialisiert e mit (side*sign+d*(.22f+.26f*k)).Normalized()
                        float size=s*(.84f+.12f*k)*Rand(.87f,1.135f);  // ↳ Initialisiert size mit s*(.84f+.12f*k)*Rand(.87f,1.135f)
                        float breadth=j<=5?.089f:.078f;  // ↳ Initialisiert breadth mit je nach j<=5 entweder .089f oder .078f
                        Leaf(bud,e,.174f*size,breadth*size,-.039f*size,.065f*size,-.33f,  // ↳ Ruft Leaf auf
                            Tint(green,Rand(.83f,1.26f)),.19f,10);  // ↳ Übergibt Tint(green,Rand(.83f,1.26f))
                    }  // ↳ Ende von Zählschleife
                }  // ↳ Ende von Zählschleife
                Leaf(branch,d,(j<=5?.243f:.209f)*s,.081f*s,-.082f*s,.061f*s,-.31f,new("618e36"),.22f,10);  // ↳ Ruft Leaf auf
                // Intercalary leaflets on the lower rachis share its hinge.
                // Use the branch angle for variation without rerolling trusses.
                if(j<=5)for(int sign=-1;sign<=1;sign+=2){  // ↳ Führt den Zweig aus, wenn j<=5
                    var ray=(side*sign-d*.37f).Normalized();  // ↳ Initialisiert ray mit (side*sign-d*.37f).Normalized()
                    float twist=Sin(angle+j+sign);  // ↳ Initialisiert twist mit Sin(angle+j+sign)
                    Lamina(0,main.Lerp(bend,.63f),ray,.123f*s,.055f*s,-.031f*s,.038f*s,-.27f,  // ↳ Ruft Lamina auf
                        Tint(green,1.18f),.14f*sign,twist,twist*.18f,.04f*sign,1);  // ↳ Übergibt Tint(green,1.18f)
                }  // ↳ Ende von Zählschleife
                Hinge(first,main,d,.376f-.015f*j);  // ↳ Ruft Hinge auf
            }  // ↳ Ende von Zählschleife
            Cane(p,joints[0],joints[2],angle,internode);  // ↳ Ruft Cane auf
            if(stage>=3)for(int j=0;j<pairs;j++){  // ↳ Führt den Zweig aus, wenn stage>=3
                float facing=angle+(j==0?3:2*j+2)*turn+.81f;  // ↳ Initialisiert facing mit angle+(j==0?3:2*j+2)*turn+.81f
                if(trained&&j<2)facing=Atan2(p.Z,p.X)+.49f*Sin(facing)+(j==0?.51f:-.51f);  // ↳ Setzt facing auf Atan2(p.Z,p.X)+.49f*Sin(facing)+(j==0?…, falls trained&&j<2
                TomatoTruss(joints[j],s,facing,j,stage,trained);  // ↳ Ruft TomatoTruss auf
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Tomatoes
        float spanScale,riseScale;  // ↳ Legt spanScale, riseScale vom Typ float an
        void Pumpkin(V p,float s,float angle,int stage)  // ↳ Definiert die Aktion Pumpkin
        {  // ↳ Beginn von Pumpkin
            // Jointed runners remain attached to their own crown. Place each leaf on a petiole.
            float bend=Rand(-.56f,.56f), spread=Rand(.88f,1.11f);  // ↳ Legt bend, spread vom Typ float an
            int nodes=random.Next(5,7);  // ↳ Initialisiert nodes mit random.Next(5,7)
            var stem=new Color("7c9737");  // ↳ Initialisiert stem mit ein neues Objekt vom Typ Color
            var joint=p;  // ↳ Initialisiert joint mit p
            V socket=p, flower=p;  // ↳ Legt socket, flower vom Typ V an
            for(int side=0;side<2;side++){  // ↳ Wiederholt den Schritt, solange side<2
                joint=p;  // ↳ Setzt joint auf p
                for(int i=0;i<nodes-side;i++){  // ↳ Wiederholt den Schritt, solange i<nodes-side
                    var d=Dir(angle+side*2.83f+bend*i*.41f);  // ↳ Initialisiert d mit Dir(angle+side*2.83f+bend*i*.41f)
                    var next=joint+d*(s*.091f*spread)+Up*s*(i==0?.058f:.009f*Sin(i*2.04f));  // ↳ Initialisiert next mit joint+d*(s*.091f*spread)+Up*s*(i==0?.058f:…
                    Stalk(joint,next,.014f*s,.011f*s,stem);  // ↳ Ruft Stalk auf
                    joint=next;  // ↳ Setzt joint auf next
                    var outwards=Dir(angle+side*2.83f+bend*i*.41f+(i%2==0?1:-1)*Rand(.83f,1.68f));  // ↳ Initialisiert outwards mit Dir(angle+side*2.83f+bend*i*.41f+(i%2=…
                    float size=s*(1-.076f*i)*Rand(.89f,1.11f);  // ↳ Initialisiert size mit s*(1-.076f*i)*Rand(.89f,1.11f)
                    // Leave headroom for the arched leaf blade above the joint.
                    // Even the tallest habit must fit the signed hinge buffer.
                    float reach=Min(.192f/spanScale,Rand(.141f,.207f)*size);  // ↳ Initialisiert reach mit Min(.192f/spanScale,Rand(.141f,.207f)*size…
                    float rise=Min(.568f/riseScale,Rand(.338f,.638f)*size);  // ↳ Initialisiert rise mit Min(.568f/riseScale,Rand(.338f,.638f)*size…
                    var petiole=joint+outwards*reach+Up*rise;  // ↳ Initialisiert petiole mit joint+outwards*reach+Up*rise
                    var elbow=joint.Lerp(petiole,.57f)+Up*(.032f*size);  // ↳ Initialisiert elbow mit joint.Lerp(petiole,.57f)+Up*(.032f*size)
                    int first=positions.Count;  // ↳ Initialisiert first mit positions.Count
                    Stalk(joint,elbow,.014f*size,.010f*size,stem);  // ↳ Ruft Stalk auf
                    Stalk(elbow,petiole,.010f*size,.007f*size,stem);  // ↳ Ruft Stalk auf
                    var green=Tint(new("4f7934"),Rand(.84f,1.15f));  // ↳ Initialisiert green mit Tint(new("4f7934"),Rand(.84f,1.15f))
                    Leaf(petiole,outwards,.342f*size,.259f*size,-.081f*size,.126f*size,-.37f,green,.17f,14);  // ↳ Ruft Leaf auf
                    Hinge(first,joint,outwards,.276f-.017f*i);  // ↳ Ruft Hinge auf
                    if(i==nodes-2||i==1)Tendril(joint,outwards,size,side==0?1:-1);  // ↳ Ruft Tendril auf, falls i==nodes-2||i==1
                    if(i==nodes-2&&side==0)socket=joint;  // ↳ Setzt socket auf joint, falls i==nodes-2&&side==0
                    if(i==nodes-2&&side==1)flower=joint;  // ↳ Setzt flower auf joint, falls i==nodes-2&&side==1
                }  // ↳ Ende von Zählschleife
            }  // ↳ Ende von Zählschleife
            if(stage<3)return;  // ↳ Beendet den Aufruf, falls stage<3
            var axis=Dir(angle+bend*1.54f);  // ↳ Initialisiert axis mit Dir(angle+bend*1.54f)
            float radius=Rand(.198f,.269f)*s*(stage==4?1:.56f),h=radius*Rand(.75f,.91f);  // ↳ Legt radius, h vom Typ float an
            var center=p+(socket-p+axis*(radius+.056f*s)).LimitLength(.74f/spanScale);  // ↳ Initialisiert center mit p+(socket-p+axis*(radius+.056f*s))…
            var basePoint=p+(center-p)*spanScale;  // ↳ Initialisiert basePoint mit p+(center-p)*spanScale
            center.Y=p.Y+(Height(basePoint.X,basePoint.Z)-p.Y)/riseScale+h*.94f;  // ↳ Setzt center.Y auf p.Y+(Height(basePoint.X,basePoint.Z)-p.Y…
            var nub=center+Up*(h*.794f);  // ↳ Initialisiert nub mit center+Up*(h*.794f)
            var tip=nub+(Up*.061f-axis*.049f)*s;  // ↳ Initialisiert tip mit nub+(Up*.061f-axis*.049f)*s
            var neck=center-axis*(radius*1.09f)+Up*h*.58f;  // ↳ Initialisiert neck mit center-axis*(radius*1.09f)+Up*h*.58f
            int startStem=positions.Count;  // ↳ Initialisiert startStem mit positions.Count
            Stalk(socket,neck,.012f*s,.017f*s,stem);  // ↳ Ruft Stalk auf
            int startNeck=positions.Count;  // ↳ Initialisiert startNeck mit positions.Count
            Stalk(neck,tip,.017f*s,.022f*s,stem);  // ↳ Ruft Stalk auf
            Stalk(tip,nub,.022f*s,.036f*s,new("596e28"));  // ↳ Ruft Stalk auf
            for(int i=0;i<6;i++){  // ↳ Wiederholt den Schritt, solange i<6
                var cap=nub+Dir(angle+i*Tau/6)*(.35f*radius)+Up*(.059f*h);  // ↳ Initialisiert cap mit nub+Dir(angle+i*Tau/6)*(.35f*radius)+Up*(…
                Stalk(tip.Lerp(nub,.36f),cap,.011f*s,.003f*s,new("878432"),true);  // ↳ Ruft Stalk auf
            }  // ↳ Ende von Zählschleife
            int bottom=positions.Count;  // ↳ Initialisiert bottom mit positions.Count
            var colour=stage==4?new Color("d87319").Lerp(new("f5a132"),Rand(0,1)):new("96a438");  // ↳ Initialisiert colour mit je nach stage==4 entweder new Color… oder new("96a438")
            Rind(center,radius,h,colour,angle,9+(int)(Abs(Sin(angle*3.1f))*4));  // ↳ Ruft Rind auf
            gourds.Add((startStem,startNeck,bottom,positions.Count,p));  // ↳ Ergänzt (startStem,startNeck,bottom… in gourds
            var bud=flower+(-axis*.116f+Up*Rand(.228f,.364f))*s;  // ↳ Initialisiert bud mit flower+(-axis*.116f+Up*Rand(.228f,.364f)…
            Stalk(flower,bud,.011f*s,.007f*s,stem);  // ↳ Ruft Stalk auf
            Flower(bud,(Up-axis*.58f).Normalized(),.11f*s,5,new("ffc137"),new("ed7c10"));  // ↳ Ruft Flower auf
            // Late blossoms branch independently of the fruit on the other runner.
            if(Sin(angle*13f)>.04f){  // ↳ Führt den Zweig aus, wenn Sin(angle*13f)>.04f
                var tip2=flower+(axis.Cross(Up)*.22f+Up*.309f)*s;  // ↳ Initialisiert tip2 mit flower+(axis.Cross(Up)*.22f+Up*.309f)*s
                Stalk(flower,tip2,.009f*s,.007f*s,stem);  // ↳ Ruft Stalk auf
                Flower(tip2,(Up+axis*.88f).Normalized(),.082f*s,5,new("ffce2c"),new("ed7c10"));  // ↳ Ruft Flower auf
            }  // ↳ Ende von Bedingung Sin(angle*13f)>.04f
            // Low crown leaves fill the gaps between the two runners, away
            // from the fruit. The stem and lamina wilt around the same base.
            for(int sign=-1;sign<=1;sign+=2){  // ↳ Wiederholt den Schritt, solange sign<=1
                var ray=Dir(angle+sign*1.52f+bend*.23f);  // ↳ Initialisiert ray mit Dir(angle+sign*1.52f+bend*.23f)
                var tipLeaf=p+(ray*.193f+Up*Rand(.239f,.317f))*s;  // ↳ Initialisiert tipLeaf mit p+(ray*.193f+Up*Rand(.239f,.317f))*s
                int first=positions.Count;  // ↳ Initialisiert first mit positions.Count
                Stalk(p,tipLeaf,.015f*s,.009f*s,stem);  // ↳ Ruft Stalk auf
                Leaf(tipLeaf,ray,.393f*s,.276f*s,-.077f*s,.096f*s,-.34f,  // ↳ Ruft Leaf auf
                    Tint(new("497637"),Rand(.88f,1.06f)),.17f,14);  // ↳ Übergibt Tint(new("497637"),Rand(.88f,1.06f))
                Hinge(first,p,ray,.212f);  // ↳ Ruft Hinge auf
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Pumpkin
        void Lavender(V p,float s,float angle,int stage)  // ↳ Definiert die Aktion Lavender
        {  // ↳ Beginn von Lavender
            for(int i=0;i<26;i++){  // ↳ Wiederholt den Schritt, solange i<26
                var d=Dir(angle+i*Step);  // ↳ Initialisiert d mit Dir(angle+i*Step)
                float r=Sqrt(i/26f);  // ↳ Initialisiert r mit Sqrt(i/26f)
                var color=Tint(new("72917b"),Rand(.85f,1.11f));  // ↳ Initialisiert color mit Tint(new("72917b"),Rand(.85f,1.11f))
                var shaft=(d*(.245f*r)+Up*(Rand(.43f,.64f)-r*r*.21f))*s;  // ↳ Initialisiert shaft mit (d*(.245f*r)+Up*(Rand(.43f,.64f)-r*r*.21f)…
                var end=p+shaft;  // ↳ Initialisiert end mit p+shaft
                Stalk(p,end,.005f*s,.0033f*s,color);  // ↳ Ruft Stalk auf
                var n=shaft.Normalized();  // ↳ Initialisiert n mit shaft.Normalized()
                var side=d.Cross(Up);  // ↳ Initialisiert side mit d.Cross(Up)
                for(int j=0;j<4;j++){  // ↳ Wiederholt den Schritt, solange j<4
                    var bud=p+shaft*(.12f+.128f*j);  // ↳ Initialisiert bud mit p+shaft*(.12f+.128f*j)
                    for(int k=-1;k<=1;k+=2)  // ↳ Wiederholt den Schritt, solange k<=1
                        Blade(bud,(Up*.115f+(d+side*k)*(.071f-.004f*j))*s,.022f*s,color,j==3);  // ↳ Ruft Blade auf
                }  // ↳ Ende von Zählschleife
                if(stage<3)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls stage<3
                var violet=Tint(stage==4?new("8861bb"):new("776197"),Rand(.84f,1.22f));  // ↳ Initialisiert violet mit Tint(stage==4?new("8861bb"):new("776197")…
                Bulb(end,n,.015f*s,.053f*s,violet,6,4,-.17f);  // ↳ Ruft Bulb auf
                if(stage==4)for(int j=-1;j<=1;j++){  // ↳ Führt den Zweig aus, wenn stage==4
                    var petal=end+n*(.034f*j*s)+Dir(angle+i+j*Step)*.009f*s;  // ↳ Initialisiert petal mit end+n*(.034f*j*s)+Dir(angle+i+j*Step)*…
                    Bulb(petal,n,.014f*s,.02f*s,Tint(violet,Rand(1.05f,1.22f)),4,2,detail:true);  // ↳ Ruft Bulb auf
                }  // ↳ Ende von Zählschleife
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Lavender
        void Sunflower(V p,float s,float angle,int stage)  // ↳ Definiert die Aktion Sunflower
        {  // ↳ Beginn von Sunflower
            var green=new Color("538335");  // ↳ Initialisiert green mit ein neues Objekt vom Typ Color
            var d=Dir(angle);  // ↳ Initialisiert d mit Dir(angle)
            var top=p+(Up*Rand(1.4f,1.89f)+d*.069f)*s;  // ↳ Initialisiert top mit p+(Up*Rand(1.4f,1.89f)+d*.069f)*s
            Stalk(p,top,.026f*s,.019f*s,green);  // ↳ Ruft Stalk auf
            for(int j=0;j<10;j++){  // ↳ Wiederholt den Schritt, solange j<10
                var side=Dir(angle+j*Step);  // ↳ Initialisiert side mit Dir(angle+j*Step)
                var bud=p.Lerp(top,.164f+.079f*j);  // ↳ Initialisiert bud mit p.Lerp(top,.164f+.079f*j)
                var start=bud+(side*.116f+Up*.067f)*s;  // ↳ Initialisiert start mit bud+(side*.116f+Up*.067f)*s
                Stalk(bud,start,.008f*s,.005f*s,green);  // ↳ Ruft Stalk auf
                Leaf(start,side,(.306f-j*.012f)*s,.146f*s,-.085f*s,.089f*s,-.49f,  // ↳ Ruft Leaf auf
                    Tint(green,Rand(.82f,1.17f)),.1f,8);  // ↳ Übergibt Tint(green,Rand(.82f,1.17f))
            }  // ↳ Ende von Zählschleife
            if(stage<3){  // ↳ Führt den Zweig aus, wenn stage<3
                Bulb(top+Up*(.018f*s),Up,.065f*s,.075f*s,new("6e8e34"),8,4);  // ↳ Ruft Bulb auf
                for(int j=0;j<6;j++){  // ↳ Wiederholt den Schritt, solange j<6
                    var young=Dir(angle+Step*j);  // ↳ Initialisiert young mit Dir(angle+Step*j)
                    Leaf(top-Up*(.031f*s),young,.078f*s,.045f*s,.125f*s,.012f*s,.48f,new("7c9f39"),.1f,4);  // ↳ Ruft Leaf auf
                }  // ↳ Ende von Zählschleife
                return;  // ↳ Beendet den Aufruf
            }  // ↳ Ende von Bedingung stage<3
            V face=Dir(1.26f+Rand(-.35f,.35f));  // ↳ Initialisiert face mit Dir(1.26f+Rand(-.35f,.35f))
            var axis=(face+Up*Rand(.41f,.84f)).Normalized();  // ↳ Initialisiert axis mit (face+Up*Rand(.41f,.84f)).Normalized()
            var center=top+axis*.089f*s;  // ↳ Initialisiert center mit top+axis*.089f*s
            Stalk(top,center,.02f*s,.025f*s,green);  // ↳ Ruft Stalk auf
            Bulb(center-axis*.037f*s,axis,.112f*s,.072f*s,new("759440"),12,4);  // ↳ Ruft Bulb auf
            if(stage==4){  // ↳ Führt den Zweig aus, wenn stage==4
                Flower(center-axis*.013f*s,axis,.188f*s,22,new("db8314"),new("613c1a"));  // ↳ Ruft Flower auf
                Flower(center,axis,.207f*s,25,new("ffbd19"),new("5a381e"));  // ↳ Ruft Flower auf
            }  // ↳ Ende von Bedingung stage==4
            else  // ↳ Führt den Alternativzweig aus
                Flower(center,axis,.118f*s,18,new("e4b322"),new("90811c"));  // ↳ Ruft Flower auf
        }  // ↳ Ende von Sunflower
    }  // ↳ Ende von Geometry
}  // ↳ Ende von Crops
