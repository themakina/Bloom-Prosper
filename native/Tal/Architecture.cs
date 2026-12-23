using Godot;  // ↳ Importiert Godot
using System;  // ↳ Importiert System
using System.Collections.Generic;  // ↳ Importiert System.Collections.Generic

namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

/// <summary>Metres, +Z entrance, origin at the ground under the centre. Geometry is visual only.</summary>
public static partial class Architecture  // ↳ Definiert die Klasse Architecture
{  // ↳ Beginn von Architecture
    internal const float LampOffset=-.136f,LampRadius=.18f;  // ↳ Leuchtenmodell und Grasnarbe beziehen sich auf dieselbe Sockelmitte und Stellfläche.
    // These are also the endpoints of the worker's stream in local coordinates.
    internal static readonly Vector3 WellLip=new(.183f,1.116f,.701f),  // ↳ Legt WellLip, TapLip, ReturnBowl vom Typ Vector3 an
        TapLip=new(.237f,1.116f,.701f),ReturnBowl=new(.237f,.402f,.676f);  // ↳ Ergänzt das Feld WellLip
    internal const float GlassWidth=4.783f,GlassDepth=(float)(2*Valley.GlassFront),GlassEave=2.112f,GlassRise=.939f;  // ↳ Legt GlassWidth, GlassDepth, GlassEave, GlassRise vom Typ float an
    // One instance per building, one draw surface per material. The stock belongs to
    // the simulation. A stall only displays the number of items that fit on its table.
    static readonly Dictionary<(string,int),ArrayMesh> cache = new();  // ↳ Initialisiert cache mit eine neue Instanz mit ()
    static readonly Dictionary<ArrayMesh,Vector2[]> soles=[];  // ↳ Initialisiert soles mit []
    static Mesh? lantern;  // ↳ Legt lantern vom Typ Mesh? an
    public static Node3D Model(string kind,int stock=0,string crop="")  // ↳ Definiert Model mit Rückgabetyp Node3D
    {  // ↳ Beginn von Model
        int variation = kind switch {  // ↳ Initialisiert variation mit den passenden Fall für kind
            "house"=> (stock & int.MaxValue)%15,  // ↳ Für "house" gilt (stock & int.MaxValue)%15
            "hut"=>15+(stock & int.MaxValue)%5,  // ↳ Für "hut" gilt 15+(stock & int.MaxValue)%5
            "inn"=>20+(stock & int.MaxValue)%5,  // ↳ Für "inn" gilt 20+(stock & int.MaxValue)%5
            "terrace"=>(stock & int.MaxValue)%12,  // ↳ Für "terrace" gilt (stock & int.MaxValue)%12
            "border"=>(stock & int.MaxValue)%12,  // ↳ Für "border" gilt (stock & int.MaxValue)%12
            "shed"=>Math.Clamp(stock,1,27),  // ↳ Für "shed" gilt den begrenzten Wert aus (stock,1,27)
            Pasture.Kind=>Math.Clamp(stock,0,FoldValve*2-1),  // ↳ Offenstall: Schafe × 5 + Ziegen + Rinder × 25, Weidetränke + 75, also 0 bis 149, siehe FoldModel.cs.
            _=>0  // ↳ Für _ gilt 0
        };  // ↳ Ende von Model
        if(!cache.TryGetValue((kind,variation),out var mesh)){  // ↳ Führt den Zweig aus, wenn !cache.TryGetValue((kind,variation),out…
            var b=new Builder();  // ↳ Initialisiert b mit ein neues Objekt vom Typ Builder
            switch(kind){  // ↳ Wählt den Fall für kind
                case "house" when variation<5: b.Home(6,6,variation,false,false);break;  // ↳ Ergänzt die Deklaration von Fallunterscheidung für kind
                case "hut" or "house" or "inn": b.VillageHouse((HouseForm)(variation/5),variation%5);break;  // ↳ Ergänzt die Deklaration von Fallunterscheidung für kind
                case "market": b.Stall(true);break;  // ↳ Behandelt den Wert "market"
                case "stand": b.Stall(false);break;  // ↳ Behandelt den Wert "stand"
                case "fence": b.Fence();break;  // ↳ Behandelt den Wert "fence"
                case "pump": b.Pump();break;  // ↳ Behandelt den Wert "pump"
                case "shed":  // ↳ Behandelt den Wert "shed"
                    int bays=1+(variation-1)%3,rows=1+(variation-1)%9/3;  // ↳ Legt bays, rows vom Typ int an
                    b.Storage(bays,rows);  // ↳ Ruft b.Storage auf
                    if(variation>9)b.Refrigeration(bays,rows,variation>18);  // ↳ Ruft b.Refrigeration auf, falls variation>9
                    break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
                case "coop": b.Coop();break;  // ↳ Behandelt den Wert "coop"
                case "hive": b.Hive();break;  // ↳ Bienenstand der Imkerei aus HiveModel.cs.
                case Smokery.Kind: b.Smokehouse();break;  // ↳ Räucherkammer aus SmokeModel.cs (BP-047.13).
                case "kitchen": b.PreservingHouse();break;  // ↳ Behandelt den Wert "kitchen"
                case "well": b.Well();break;  // ↳ Behandelt den Wert "well"
                case Pasture.Kind: b.Fold(variation%FoldValve%FoldCow/5,variation%5,variation%FoldValve/FoldCow,variation>=FoldValve);break;  // ↳ Offenstall mit Schafen, Ziegen, Rindern und Tränke aus FoldModel.cs (BP-051.03).
                case "lamp" or "lantern": b.Lamp();break;  // ↳ Ergänzt die Deklaration von Fallunterscheidung für kind
                case "border": b.Border(variation);break;  // ↳ Behandelt den Wert "border"
                case "parasol": b.GardenParasol(ChairFinish.Original,0);break;  // ↳ Der gemeinsame Modellkatalog liefert Geometrie und Bodenkontakt des Sockels.
                case "bistro": b.GardenTable(ChairFinish.Original);break;  // ↳ Die Platzvorschau ersetzt den Grundton durch die tatsächliche Ausführung.
                case "planter": b.GardenPot(ChairFinish.Original,ChairFinish.Grass,0,variation);break;  // ↳ Vorschau eines einzeln greifbaren Pflanzkübels.
                case "chair": b.GardenSeat(ChairFinish.Original,1);break;  // ↳ Liefert den freien Stuhl mit seinen vier echten Bodenkontakten für den Schatten.
                case "terrace": b.Terrace(variation);break;  // ↳ Behandelt den Wert "terrace"
                case "glass": b.Glasshouse();break;  // ↳ Behandelt den Wert "glass"
                default: throw new ArgumentOutOfRangeException(nameof(kind),kind,"Unbekannter Gebäudetyp");  // ↳ Behandelt alle übrigen Werte
            }  // ↳ Ende von Fallunterscheidung für kind
            mesh=b.Finish();  // ↳ Setzt mesh auf b.Finish()
            cache[(kind,variation)]=mesh;  // ↳ Setzt cache[(kind,variation)] auf mesh
            soles[mesh]=b.Sole();  // ↳ Setzt soles[mesh] auf b.Sole()
        }  // ↳ Ende von Bedingung !cache.TryGetValue((kind…
        var model=new MeshInstance3D{ Name=kind, Mesh=mesh };  // ↳ Initialisiert model mit ein neues Objekt vom Typ MeshInstance3D
        if(kind is "parasol" or "terrace")model.CastShadow=GeometryInstance3D.ShadowCastingSetting.DoubleSided;  // ↳ Auch die fast senkrechten Falten werfen am Tisch und auf der Wiese beidseitig Schatten.
        bases.Add(model,soles[mesh]);  // ↳ Ergänzt model in bases
        if(kind=="glass")SlidingDoor(model);  // ↳ Ruft SlidingDoor mit model auf, falls kind=="glass"
        if(kind=="shed"){  // ↳ Führt den Zweig aus, wenn kind=="shed"
            int bays=1+(variation-1)%3,rows=1+(variation-1)%9/3;  // ↳ Legt bays, rows vom Typ int an
            Haven.Place(model,Haven.Prop.Hose,new(2*bays-.279f,.94f,1.5f*rows-1.511f),Mathf.Pi*.5f);  // ↳ Ruft Haven.Place auf
        }  // ↳ Ende von Bedingung kind=="shed"
        if(kind is "pump" or "well")SightGauge(model,kind=="well");  // ↳ Ruft SightGauge auf, falls kind is "pump" or "well"
        if(kind is "lamp" or "lantern"){  // ↳ Führt den Zweig aus, wenn kind is "lamp" or "lantern"
            var lamp=new OmniLight3D{  // ↳ Initialisiert lamp mit ein neues Objekt vom Typ OmniLight3D
                Name="Light", Position=new(.28f,2.52f,0), OmniRange=7.8f,  // ↳ Setzt Name auf "Light"
                LightColor=new Color("ffce81"), LightEnergy=3.0f, Visible=false  // ↳ Setzt LightColor auf ein neues Objekt vom Typ Color
            };  // ↳ Ende von Anfangswerte
            // The illuminated panes inherit the same visibility as the light source.
            lantern??=new BoxMesh{  // ↳ Setzt lantern nur dann auf new BoxMesh{ Size=new(.37f,…, wenn der Wert fehlt
                Size=new(.37f,.043f,.158f),  // ↳ Setzt Size auf eine neue Instanz mit (.37f,.043f,.158f)
                Material=new StandardMaterial3D{ShadingMode=BaseMaterial3D.ShadingModeEnum.Unshaded,  // ↳ Setzt Material auf ein neues Objekt vom Typ StandardMaterial3D
                    AlbedoColor=new Color("fff3be")}  // ↳ Setzt AlbedoColor auf ein neues Objekt vom Typ Color
            };  // ↳ Ende von Anfangswerte
            lamp.AddChild(new MeshInstance3D{Mesh=lantern,Position=Y*.064f,  // ↳ Hängt new MeshInstance3D{Mesh=lantern… in den Szenenbaum ein
                CastShadow=GeometryInstance3D.ShadowCastingSetting.Off});  // ↳ Setzt CastShadow auf GeometryInstance3D.ShadowCastingSetting…
            model.AddChild(lamp);  // ↳ Hängt lamp in den Szenenbaum ein
        }  // ↳ Ende von Bedingung kind is "lamp" or "lantern"
        if(kind is "market" or "stand" && stock>0) Display(model,kind=="market",stock,crop);  // ↳ Ruft Display auf, falls kind is "market" or "stand" && stock>0
        return model;  // ↳ Liefert model
    }  // ↳ Ende von Model

    enum Coat { Lime, Timber, Iron, Glass, Mineral, Pane, Linen, Brick, Tile, Joinery, Flagstone, Canvas, Stoneware, Herb, RiverStone, Terracotta, Slate, Siding, HallFloor, Asphalt, Run, Furnish, Cushion, Lacquer, Hide, Chrome }  // ↳ Materialarten der Modelle, die letzten fünf nur für Möbel im Haus ohne Wetter
    sealed class Batch  // ↳ Definiert die Klasse Batch
    {  // ↳ Beginn von Batch
        public readonly List<Vector3> position=[],normal=[];  // ↳ Legt position, normal vom Typ List<Vector3> an
        public readonly List<Vector2> uv=[];  // ↳ Initialisiert uv mit []
        public readonly List<Color> color=[];  // ↳ Initialisiert color mit []
        public readonly List<int> indices=[],far=[],silhouette=[];  // ↳ Legt indices, far, silhouette vom Typ List<int> an
        public readonly List<(int Start,int End)> closeOnly=[];  // ↳ Initialisiert closeOnly mit []
        public void Add(Vector3 p,Vector3 n,Vector2 u,Color c){  // ↳ Definiert die Aktion Add
            position.Add(p);normal.Add(n);uv.Add(u);color.Add(c);  // ↳ Ergänzt p in position
        }  // ↳ Ende von Add
        public void Attach(ArrayMesh mesh,Coat coat){  // ↳ Definiert die Aktion Attach
            using var a=new Godot.Collections.Array();  // ↳ Initialisiert a mit ein neues Objekt vom Typ Godot.Collections.Array
            a.Resize((int)Mesh.ArrayType.Max);  // ↳ Ruft a.Resize auf
            a[(int)Mesh.ArrayType.Vertex]=position.ToArray();  // ↳ Setzt a[(int)Mesh.ArrayType.Vertex] auf ein Array aus position
            a[(int)Mesh.ArrayType.Normal]=normal.ToArray();  // ↳ Setzt a[(int)Mesh.ArrayType.Normal] auf ein Array aus normal
            a[(int)Mesh.ArrayType.Color]=color.ToArray();  // ↳ Setzt a[(int)Mesh.ArrayType.Color] auf ein Array aus color
            a[(int)Mesh.ArrayType.TexUV]=uv.ToArray();  // ↳ Setzt a[(int)Mesh.ArrayType.TexUV] auf ein Array aus uv
            a[(int)Mesh.ArrayType.Index]=indices.ToArray();  // ↳ Setzt a[(int)Mesh.ArrayType.Index] auf ein Array aus indices
            if(coatings.ContainsKey(coat)||coat is Coat.Glass or Coat.Pane or Coat.Terracotta)  // ↳ Setzt a[(int)Mesh.ArrayType.Tangent] auf SurfaceSet.Frames(position,normal,uv…, falls coatings.ContainsKey(coat)||coat is Coat…
                a[(int)Mesh.ArrayType.Tangent]=SurfaceSet.Frames(position,normal,uv,indices);  // ↳ Setzt a[(int)Mesh.ArrayType.Tangent] auf SurfaceSet.Frames(position,normal,uv…
            if(closeOnly.Count>0&&far.Count==0){  // ↳ Führt den Zweig aus, wenn closeOnly.Count>0&&far.Count==0
                int i=0;  // ↳ Initialisiert i mit 0
                foreach(var (start,end) in closeOnly){  // ↳ Setzt Attach fort
                    for(;i<start;i++)far.Add(indices[i]);  // ↳ Wiederholt den Schritt, solange i<start
                    i=end;  // ↳ Setzt i auf end
                }  // ↳ Ende von Bedingung closeOnly.Count>0&&far.Count==0
                for(;i<indices.Count;i++)far.Add(indices[i]);  // ↳ Wiederholt den Schritt, solange i<indices.Count
            }  // ↳ Ende von Bedingung closeOnly.Count>0&&far.Count==0
            using var lods=new Godot.Collections.Dictionary();  // ↳ Initialisiert lods mit ein neues Objekt vom Typ Godot.Collections.Dictionary
            if(far.Count>0&&far.Count<indices.Count)lods[.011f]=far.ToArray();  // ↳ Setzt lods[.011f] auf ein Array aus far, falls far.Count>0&&far.Count<indices.Count
            if(silhouette.Count>0&&silhouette.Count<far.Count)lods[.024f]=silhouette.ToArray();  // ↳ Setzt lods[.024f] auf ein Array aus silhouette, falls silhouette.Count>0&&silhouette.Count<far…
            mesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles,a,null,lods);  // ↳ Ruft mesh.AddSurfaceFromArrays auf
            mesh.SurfaceSetMaterial(mesh.GetSurfaceCount()-1,Material(coat));  // ↳ Ruft mesh.SurfaceSetMaterial auf
        }  // ↳ Ende von Attach
    }  // ↳ Ende von Batch
    static readonly Vector3 X=Vector3.Right,Y=Vector3.Up,Z=Vector3.Back;  // ↳ Legt X, Y, Z vom Typ Vector3 an
    static readonly Color  // ↳ Legt timber, oak, old, shadow, chalk, stone, iron, zinc, brass, tile, window, reflect vom Typ Color an
        timber=new("805438"),oak=new("9f7148"),old=new("563b2b"),shadow=new("382a24"),  // ↳ Ergänzt das Feld timber
        chalk=new("f5e6ca"),stone=new("928574"),iron=new("435153"),zinc=new("536464"),  // ↳ Ergänzt das Feld timber
        brass=new("dbab5e"),tile=new("ac5336"),window=new("37525a"),reflect=new("65929e");  // ↳ Ergänzt das Feld timber
    static Color Tone(Color c,float s)=>new(c.R*s,c.G*s,c.B*s);  // ↳ Tone liefert eine neue Instanz mit (c.R*s,c.G*s,c.B*s)
    sealed partial class Builder  // ↳ Definiert die Klasse Builder
    {  // ↳ Beginn von Builder
        Random rnd;  // ↳ Legt rnd vom Typ Random an
        public Builder(int seed=7313){rnd=new(seed);}  // ↳ Initialisiert eine Instanz von Builder
        readonly Dictionary<Coat,Batch> surfaces=[];  // ↳ Initialisiert surfaces mit []
        Basis basis=Basis.Identity;  // ↳ Initialisiert basis mit Basis.Identity
        Vector3 origin;  // ↳ Legt origin vom Typ Vector3 an
        float Rand(float lo,float hi)=>lo+(hi-lo)*rnd.NextSingle();  // ↳ Rand liefert lo+(hi-lo)*rnd.NextSingle()
        Color Vary(Color c,float range=.085f)=>Tone(c,Rand(1-range,1+range));  // ↳ Vary liefert Tone(c,Rand(1-range,1+range))
        public ArrayMesh Finish(){  // ↳ Definiert Finish mit Rückgabetyp ArrayMesh
            var m=new ArrayMesh();  // ↳ Initialisiert m mit ein neues Objekt vom Typ ArrayMesh
            foreach(var pair in surfaces)pair.Value.Attach(m,pair.Key);  // ↳ Verarbeitet jedes pair aus surfaces
            return m;  // ↳ Liefert m
        }  // ↳ Ende von Finish
        void Face(float x=0,float z=0,int turns=0){  // ↳ Definiert die Aktion Face
            origin=new(x,0,z);basis=new Basis(Y,turns*Mathf.Pi*.5f);  // ↳ Setzt origin auf eine neue Instanz mit (x,0,z)
        }  // ↳ Ende von Face
        // Godot front faces wind clockwise. Desired outside normal determines winding.
        void Panel(Coat coat,Color col,Vector3 outside,Vector3 a,Vector3 b,Vector3 c,Vector3? last=null,float shade=1)  // ↳ Definiert die Aktion Panel
        {  // ↳ Beginn von Panel
            if(!surfaces.TryGetValue(coat,out var s)){s=new Batch();surfaces.Add(coat,s);}  // ↳ Führt den Zweig aus, wenn !surfaces.TryGetValue(coat,out var s)
            var d=last??c;  // ↳ Initialisiert d mit last oder ersatzweise c
            Vector3 cross=(b-a).Cross(c-a);  // ↳ Initialisiert cross mit (b-a).Cross(c-a)
            if(cross.LengthSquared()<1e-14f)return;  // ↳ Beendet den Aufruf, falls cross.LengthSquared()<1e-14f
            bool flip=cross.Dot(outside)>0;  // ↳ Initialisiert flip mit cross.Dot(outside)>0
            var n=basis*(flip?cross:-cross).Normalized();  // ↳ Initialisiert n mit basis*(flip?cross:-cross).Normalized()
            float w=a.DistanceTo(b),h=a.DistanceTo(d);  // ↳ Legt w, h vom Typ float an
            var u=new Vector2(w*.59f,0);  // ↳ Initialisiert u mit ein neues Objekt vom Typ Vector2
            var v=new Vector2(0,h*.59f);  // ↳ Initialisiert v mit ein neues Objekt vom Typ Vector2
            if((coat is Coat.Timber or Coat.Joinery or Coat.Furnish)&&h>w){u=new(0,w*.95f);v=new(h*.54f,0);}  // ↳ Hohe Bretter aus Bauholz, Leisten und Möbelholz bekommen die Maserung längs
            var p=new Vector2((s.position.Count%571)*.027f,(s.position.Count%349)*.043f);  // ↳ Initialisiert p mit ein neues Objekt vom Typ Vector2
            if(coat is Coat.Tile or Coat.Slate){p*=.34f;u*=.169f;v*=.211f;}  // ↳ Führt den Zweig aus, wenn coat is Coat.Tile or Coat.Slate
            if(coat==Coat.Flagstone){u*=.53f;v*=.53f;}  // ↳ Führt den Zweig aus, wenn coat==Coat.Flagstone
            if(coat is Coat.Pane or Coat.Glass){p=Vector2.Zero;u=Vector2.Right;v=Vector2.Down;}  // ↳ Führt den Zweig aus, wenn coat is Coat.Pane or Coat.Glass
            int i=s.position.Count;  // ↳ Initialisiert i mit s.position.Count
            // Mortar courses keep the same height over the triangular gable.
            Vector2 UV(Vector3 q,Vector2 flat)=>coat switch{  // ↳ Definiert die lokale Funktion UV
                Coat.Run=>new(q.X/2.3f,q.Z/2.3f),  // ↳ Für Coat.Run gilt eine neue Instanz mit (q.X/2.3f,q.Z/2.3f)
                Coat.Brick=>new(q.X*.4f,-q.Y*.4f),  // ↳ Für Coat.Brick gilt eine neue Instanz mit (q.X*.4f,-q.Y*.4f)
                Coat.Siding=>new(q.X*.637f,-q.Y*.637f),  // ↳ Für Coat.Siding gilt eine neue Instanz mit (q.X*.637f,-q.Y*.637f)
                Coat.HallFloor when Math.Abs(outside.Y)>.001f=>new(q.X*.5f,q.Z*.5f),  // ↳ Für Coat.HallFloor gilt eine neue Instanz mit (q.X*.5f,q.Z*.5f)
                Coat.Asphalt when Math.Abs(outside.Y)>.001f=>new(q.X/3,q.Z/3),  // ↳ Für Coat.Asphalt gilt eine neue Instanz mit (q.X/3,q.Z/3)
                _=>flat  // ↳ Für _ gilt flat
            };  // ↳ Ende von UV
            s.Add(origin+basis*a,n,UV(a,p),Tone(col,shade));  // ↳ Ergänzt origin+basis*a in s
            s.Add(origin+basis*b,n,UV(b,p+u),Tone(col,shade));  // ↳ Ergänzt origin+basis*b in s
            s.Add(origin+basis*c,n,UV(c,p+u+v),col);  // ↳ Ergänzt origin+basis*c in s
            s.indices.Add(i);s.indices.Add(i+(flip?2:1));s.indices.Add(i+(flip?1:2));  // ↳ Ergänzt i in s.indices
            if(last.HasValue){  // ↳ Führt den Zweig aus, wenn last.HasValue
                s.Add(origin+basis*d,n,UV(d,p+v),col);  // ↳ Ergänzt origin+basis*d in s
                s.indices.Add(i);s.indices.Add(i+(flip?3:2));s.indices.Add(i+(flip?2:3));  // ↳ Ergänzt i in s.indices
            }  // ↳ Ende von Bedingung last.HasValue
        }  // ↳ Ende von Panel
        void Prism(Vector3 centre,Vector3 right,Vector3 up,Vector3 front,Color c,Coat coat)  // ↳ Definiert die Aktion Prism
        {  // ↳ Beginn von Prism
            void Side(Vector3 outAxis,Vector3 a,Vector3 b){  // ↳ Definiert die lokale Funktion Side
                var p=centre+outAxis;  // ↳ Initialisiert p mit centre+outAxis
                Panel(coat,c,outAxis,p-a-b,p+a-b,p+a+b,p-a+b,coat==Coat.Iron?1:.94f);  // ↳ Ruft Panel auf
            }  // ↳ Ende von Side
            Side(front,right,up);Side(-front,right,up);Side(right,front,up);Side(-right,front,up);  // ↳ Ruft Side auf
            Side(up,right,front);Side(-up,right,front);  // ↳ Ruft Side auf
        }  // ↳ Ende von Prism
        void Box(float x,float y,float z,float w,float h,float d,Color c,Coat coat=Coat.Timber)  // ↳ Box liefert Prism(new(x,y,z),X*(w*.5f),Y*(h*.5f),Z*(d*…
            =>Prism(new(x,y,z),X*(w*.5f),Y*(h*.5f),Z*(d*.5f),c,coat);  // ↳ Bestimmt das Ergebnis aus Prism(new(x,y,z),X*(w*.5f),Y*(h*.5f),Z*(d*…
        void Beam(Vector3 a,Vector3 b,float w,float d,Color c,Coat coat=Coat.Timber)  // ↳ Definiert die Aktion Beam
        {  // ↳ Beginn von Beam
            var axis=(b-a).Normalized();  // ↳ Initialisiert axis mit (b-a).Normalized()
            var across=(Math.Abs(axis.Z)<.99f?axis.Cross(Z):axis.Cross(Y)).Normalized();  // ↳ Initialisiert across mit (Math.Abs(axis.Z)<.99f?axis.Cross(Z):axis…
            Prism((a+b)*.5f,across*(w*.5f),(b-a)*.5f,across.Cross(axis)*(d*.5f),c,coat);  // ↳ Ruft Prism auf
        }  // ↳ Ende von Beam
        // Rounded metalwork, pottery, cut stone and produce all use the same revolved profiles.
        void Turn(Vector3 a,Vector3 b,float r,float end,Color c,Coat coat=Coat.Iron,int sides=10,bool cap=true,bool inner=false)  // ↳ Definiert die Aktion Turn
        {  // ↳ Beginn von Turn
            var axis=(b-a).Normalized();  // ↳ Initialisiert axis mit (b-a).Normalized()
            var e=axis.Cross(Math.Abs(axis.Z)<.99f?Z:X).Normalized();var f=axis.Cross(e);  // ↳ Initialisiert e mit axis.Cross(Math.Abs(axis.Z)<.99f?Z:X)…
            Vector3 Radial(int i)=>e*Mathf.Cos(Mathf.Tau*i/sides)+f*Mathf.Sin(Mathf.Tau*i/sides);  // ↳ Definiert die lokale Funktion Radial
            for(int i=0;i<sides;i++){  // ↳ Wiederholt den Schritt, solange i<sides
                var l=Radial(i);var q=Radial(i+1);  // ↳ Initialisiert l mit Radial(i)
                Panel(coat,c,inner?-l-q:l+q,a+l*r,a+q*r,b+q*end,b+l*end);  // ↳ Ruft Panel auf
                if(!cap)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls !cap
                if(end>0)Panel(coat,c,axis,b,b+l*end,b+q*end);  // ↳ Ruft Panel auf, falls end>0
                if(r>0)Panel(coat,c,-axis,a,a+l*r,a+q*r);  // ↳ Ruft Panel auf, falls r>0
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Turn
        void Round(Vector3 p,float r,float h,Color c){  // ↳ Definiert die Aktion Round
            const int bands=5,sides=8;  // ↳ Legt bands, sides vom Typ int an
            Vector3 n(float u,float v)=>new(MathF.Cos(u)*MathF.Cos(v),MathF.Sin(v),MathF.Sin(u)*MathF.Cos(v));  // ↳ Definiert die lokale Funktion n
            Vector3 Pos(Vector3 normal)=>p+new Vector3(normal.X*r,normal.Y*h,normal.Z*r);  // ↳ Definiert die lokale Funktion Pos
            for(int i=0;i<bands;i++)for(int j=0;j<sides;j++){  // ↳ Wiederholt den Schritt, solange i<bands
                float u=Mathf.Tau*j/sides,v=Mathf.Pi*(i/(float)bands-.5f);  // ↳ Legt u, v vom Typ float an
                var a=n(u,v);var b=n(u+Mathf.Tau/sides,v);  // ↳ Initialisiert a mit n(u,v)
                var d=n(u,v+Mathf.Pi/bands);var e=n(u+Mathf.Tau/sides,v+Mathf.Pi/bands);  // ↳ Initialisiert d mit n(u,v+Mathf.Pi/bands)
                if(i==0){a=d;d=b;}  // ↳ Führt den Zweig aus, wenn i==0
                Panel(Coat.Lime,c,a+b+e,Pos(a),Pos(b),Pos(e),i==0||i==bands-1?null:Pos(d),.87f);  // ↳ Ruft Panel auf
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Round

        // Overlapping ceramic rows, weathered eaves, ridge caps and zinc downpipes.
        void Roof(float w,float d,float eave,float rise,Color colour,bool gutter=true,bool patina=false,bool slate=false)  // ↳ Definiert die Aktion Roof
        {  // ↳ Beginn von Roof
            float a=w*.5f,b=d*.5f;  // ↳ Legt a, b vom Typ float an
            var shell=slate?Coat.Slate:Coat.Tile;  // ↳ Initialisiert shell mit je nach slate entweder Coat.Slate oder Coat.Tile
            int rows=(int)Math.Ceiling(Math.Sqrt(b*b+rise*rise)/(slate?.33:.34));  // ↳ Schieferreihen bis 33 cm statt 26 cm wie die großen Platten im Zielbild, Ziegel unverändert.
            int count=(int)Math.Ceiling(w/(slate?.34:.206));  // ↳ Schieferplatten bis 34 cm statt 26 cm breit, Ziegel unverändert.
            float spacing=w/count;  // ↳ Initialisiert spacing mit w/count
            foreach(int side in new[]{-1,1}){  // ↳ Verarbeitet jedes side aus new[]{-1,1}
                Vector3 ridge=Y*(eave+rise),edge=new(0,eave,b*side);  // ↳ Legt ridge, edge vom Typ Vector3 an
                var n=new Vector3(0,b,rise*side).Normalized();  // ↳ Initialisiert n mit new Vector3(0,b,rise*side).Normalized()
                Prism((edge+ridge)*.5f-n*.048f,X*a,(ridge-edge)*.5f,n*.055f,old,Coat.Timber);  // ↳ Ruft Prism auf
                Box(0,eave-.07f,b*side,w,.16f,.098f,timber);  // ↳ Ruft Box auf
                for(int row=0;row<rows;row++){  // ↳ Wiederholt den Schritt, solange row<rows
                    var lo=edge.Lerp(ridge,(float)row/rows)+n*.035f;  // ↳ Initialisiert lo mit edge.Lerp(ridge,(float)row/rows)+n*.035f
                    var hi=edge.Lerp(ridge,(float)(row+1)/rows)+n*.014f;  // ↳ Initialisiert hi mit edge.Lerp(ridge,(float)(row+1)/rows)+n*…
                    bool shifted=slate&&(row&1)!=0;  // ↳ Initialisiert shifted mit slate&&(row&1)!=0
                    for(int i=0;i<count+(shifted?1:0);i++){  // ↳ Wiederholt den Schritt, solange i<count+(shifted?1:0)
                        float x=-a+(i-(shifted?.5f:0))*spacing;  // ↳ Initialisiert x mit -a+(i-(shifted?.5f:0))*spacing
                        // Split slate comes from one quarry. Keep each course close in tone.
                        Color clay=Vary(colour,slate?.055f:.12f);  // ↳ Initialisiert clay mit Vary(colour,slate?.055f:.12f)
                        if(patina){  // ↳ Führt den Zweig aus, wenn patina
                            // Mineral staining along the drip edge and at overlaps.
                            float wear=.35f+.29f*MathF.Sin(i*.51f+row*.89f)+.22f*MathF.Cos(i*.87f-row*.94f);  // ↳ Initialisiert wear mit .35f+.29f*MathF.Sin(i*.51f+row*.89f)+…
                            clay=clay.Lerp(new Color("645440"),Math.Max(0,wear)*(slate?row==0?.2f:.05f:row==0?.79f:.38f));  // ↳ Schiefer bräunt an der Traufe nur leicht und bleibt blaugrau, Ziegel unverändert.
                        }  // ↳ Ende von Bedingung patina
                        float start=Math.Max(x,-a),finish=Math.Min(x+spacing,a);  // ↳ Legt start, finish vom Typ float an
                        Pantile(lo,hi,n,start,finish-start,clay,patina,row,i,shell);  // ↳ Ruft Pantile auf
                    }  // ↳ Ende von Zählschleife
                }  // ↳ Ende von Zählschleife
                foreach(int dir in new[]{-1,1})  // ↳ Verarbeitet jedes dir aus new[]{-1,1}
                    Beam(edge+X*(dir*a),ridge+X*(dir*a),.155f,.11f,old);  // ↳ Ruft Beam auf
                if(gutter){  // ↳ Führt den Zweig aus, wenn gutter
                    float z=(b+.094f)*side;  // ↳ Initialisiert z mit (b+.094f)*side
                    Turn(new(-a,eave-.067f,z),new(a,eave-.067f,z),.066f,.066f,zinc,Coat.Iron,8);  // ↳ Ruft Turn auf
                    float px=(a-.53f)*side;  // ↳ Initialisiert px mit (a-.53f)*side
                    var knee=new Vector3(px,eave-.34f,z-side*.44f);  // ↳ Initialisiert knee mit ein neues Objekt vom Typ Vector3
                    Turn(new(px,eave-.063f,z),knee,.047f,.047f,zinc);  // ↳ Ruft Turn auf
                    Turn(knee,new(px,.12f,knee.Z),.047f,.047f,zinc);  // ↳ Ruft Turn auf
                    Drainage(a,eave,z,side,knee);  // ↳ Ruft Drainage auf
                    for(float y=.58f;y<eave-.33f;y+=1.24f)Turn(new(px,y,knee.Z),new(px,y+.055f,knee.Z),.059f,.059f,iron);  // ↳ Wiederholt den Schritt, solange y<eave-.33f
                }  // ↳ Ende von Bedingung gutter
            }  // ↳ Ende von Schleife über new[]{-1,1}
            int beginning=surfaces[shell].indices.Count;  // ↳ Initialisiert beginning mit surfaces[shell].indices.Count
            int caps=(int)Math.Ceiling(w/CapLength);  // ↳ Initialisiert caps mit (int)Math.Ceiling(w/CapLength)
            float top=eave+rise+CapLift;  // ↳ Initialisiert top mit eave+rise+CapLift
            for(int i=0;i<caps;i++){  // ↳ Wiederholt den Schritt, solange i<caps
                float x=-a+i*w/caps;  // ↳ Initialisiert x mit -a+i*w/caps
                Turn(new(x,top,0),new(x+w/caps,top,0),CapStart,CapEnd,Vary(colour),shell,10);  // ↳ Ruft Turn auf
            }  // ↳ Ende von Zählschleife
            var roof=surfaces[shell];  // ↳ Initialisiert roof mit surfaces[shell]
            // The ridge stays intact across both roof pitches at every distance.
            for(int i=beginning;i<roof.indices.Count;i++){  // ↳ Wiederholt den Schritt, solange i<roof.indices.Count
                roof.far.Add(roof.indices[i]);  // ↳ Ergänzt roof.indices[i] in roof.far
                roof.silhouette.Add(roof.indices[i]);  // ↳ Ergänzt roof.indices[i] in roof.silhouette
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Roof
        void Window(float x,float y,float width,float height,Color paint,bool shutters,bool flowers=false)  // ↳ Definiert die Aktion Window
        {  // ↳ Beginn von Window
            Box(x,y,.035f,width+.18f,height+.18f,.084f,old);  // ↳ Ruft Box auf
            Box(x,y,.087f,width+.09f,height+.084f,.064f,chalk);  // ↳ Ruft Box auf
            // The dark lower pane and sky-lit transom reflect a different part of the landscape.
            Panel(Coat.Pane,new Color("688591"),Z,new(x-width/2,y-height/2,.132f),  // ↳ Ruft Panel auf
                new(x+width/2,y-height/2,.132f),new(x+width/2,y+height/2,.132f),new(x-width/2,y+height/2,.132f),.32f);  // ↳ Übergibt new(x+width/2,y-height/2,.132f)
            Box(x,y,.158f,.043f,height,.04f,chalk);  // ↳ Ruft Box auf
            Box(x,y+.15f,.158f,width,.038f,.04f,chalk);  // ↳ Ruft Box auf
            Box(x,y-height*.5f-.085f,.12f,width+.32f,.11f,.285f,stone,Coat.Lime);  // ↳ Ruft Box auf
            Box(x,y+height*.5f+.106f,.082f,width+.26f,.09f,.19f,timber);  // ↳ Ruft Box auf
            if(shutters)foreach(int side in new[]{-1,1}){  // ↳ Führt den Zweig aus, wenn shutters
                float at=x+side*(width*.5f+.281f);  // ↳ Initialisiert at mit x+side*(width*.5f+.281f)
                Box(at,y,.051f,.365f,height+.086f,.08f,Tone(paint,.66f));  // ↳ Ruft Box auf
                for(int k=-1;k<=1;k++)Box(at+k*.115f,y,.094f,.109f,height+.052f,.025f,Vary(paint));  // ↳ Wiederholt den Schritt, solange k<=1
                foreach(float f in new[]{-.365f,.365f})Box(at,y+height*f,.114f,.385f,.068f,.026f,paint);  // ↳ Verarbeitet jedes f aus new[]{-.365f,.365f}
            }  // ↳ Ende von Schleife über new[]{-1,1}
            if(!flowers)return;  // ↳ Beendet den Aufruf, falls !flowers
            float box=y-height*.5f;  // ↳ Initialisiert box mit y-height*.5f
            Box(x,box-.047f,.232f,width+.046f,.178f,.197f,timber);  // ↳ Ruft Box auf
            Box(x,box+.032f,.232f,width+.11f,.051f,.24f,oak);  // ↳ Ruft Box auf
            for(int j=0;j<7;j++){  // ↳ Wiederholt den Schritt, solange j<7
                var p=new Vector3(x+(j-3)*width*.137f,box+Rand(.099f,.156f),.244f+Rand(-.045f,.058f));  // ↳ Initialisiert p mit ein neues Objekt vom Typ Vector3
                Round(p,.093f,.082f,Vary(new Color("657838"),.17f));  // ↳ Ruft Round auf
                Blossom(p+Y*.078f+Z*Rand(.02f,.075f),.063f,Vary(j%3==0?chalk:new Color("c6433c")),j*1.7f);  // ↳ Ruft Blossom auf
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Window
        // The narrow trellis is part of the facade. It never yields harvestable goods.
        void Trellis(float x,float y,float tilt)  // ↳ Definiert die Aktion Trellis
        {  // ↳ Beginn von Trellis
            foreach(float side in new[]{-1f,1f})Box(x+side*.093f,y*.48f,.093f,.028f,y*.954f,.03f,timber);  // ↳ Verarbeitet jedes side aus new[]{-1f,1f}
            for(float pos=.33f;pos<y;pos+=.249f)Box(x,pos,.119f,.281f,.027f,.036f,timber);  // ↳ Wiederholt den Schritt, solange pos<y
            for(int vine=0;vine<3;vine++){  // ↳ Wiederholt den Schritt, solange vine<3
                Vector3 p=new(x,.061f,.147f);  // ↳ Initialisiert p mit eine neue Instanz mit (x,.061f,.147f)
                int nodes=vine==0?25:17;  // ↳ Initialisiert nodes mit je nach vine==0 entweder 25 oder 17
                for(int i=1;i<=nodes;i++){  // ↳ Wiederholt den Schritt, solange i<=nodes
                    float ratio=i/25f;  // ↳ Initialisiert ratio mit i/25f
                    Vector3 q=new(x+MathF.Sin(ratio*12+vine*4)*.076f+tilt*ratio*ratio*ratio,  // ↳ Initialisiert q mit eine neue Instanz mit (x+MathF.Sin(ratio*12+vine*4)*.076f…
                        y*ratio,.153f+Rand(-.026f,.066f));  // ↳ Übergibt y*ratio
                    Beam(p,q,.012f,.012f,new Color("6b6433"));  // ↳ Ruft Beam auf
                    for(int j=0;i>2&&j<4;j++){  // ↳ Wiederholt den Schritt, solange i>2&&j<4
                        Vector3 leaf=q+new Vector3((j%2==0?1:-1)*Rand(.064f,.142f),Rand(-.182f,.063f),Rand(.015f,.088f));  // ↳ Initialisiert leaf mit q+new Vector3((j%2==0?1:-1)*Rand(.064f,…
                        var tint=Vary(j==1?new Color("748041"):new Color("4a6431"),.195f);  // ↳ Initialisiert tint mit Vary(j==1?new Color("748041"):new Color…
                        Leaf(q,leaf,Rand(.04f,.068f),tint);  // ↳ Ruft Leaf auf
                    }  // ↳ Ende von Zählschleife
                    p=q;  // ↳ Setzt p auf q
                }  // ↳ Ende von Zählschleife
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Trellis
        void Door(float height,float width,Color paint,bool pane)  // ↳ Definiert die Aktion Door
        {  // ↳ Beginn von Door
            Box(0,height*.5f+.065f,.031f,width+.24f,height+.13f,.102f,old);  // ↳ Ruft Box auf
            int n=(int)MathF.Round(width/.164f);  // ↳ Initialisiert n mit (int)MathF.Round(width/.164f)
            for(int i=0;i<n;i++)Box(-width*.5f+width*(i+.5f)/n,height*.5f,.1f,width/n-.007f,height,.062f,Vary(paint));  // ↳ Wiederholt den Schritt, solange i<n
            Box(0,height+.106f,.105f,width+.401f,.165f,.222f,timber);  // ↳ Ruft Box auf
            foreach(float y in new[]{.331f,height-.16f}){  // ↳ Verarbeitet jedes y aus new[]{.331f,height-.16f}
                Box(0,y,.145f,width,.104f,.048f,Tone(paint,.91f));  // ↳ Ruft Box auf
                Box(-width*.46f,y,.178f,.231f,.046f,.032f,iron,Coat.Iron);  // ↳ Ruft Box auf
            }  // ↳ Ende von Schleife über new[]{.331f,height-.16f}
            if(pane){  // ↳ Führt den Zweig aus, wenn pane
                Box(0,1.52f,.147f,.565f,.601f,.045f,oak);  // ↳ Ruft Box auf
                Box(0,1.52f,.173f,.477f,.507f,.025f,window,Coat.Iron);  // ↳ Ruft Box auf
                Box(0,1.52f,.194f,.027f,.511f,.026f,chalk);  // ↳ Ruft Box auf
                Box(0,1.52f,.194f,.482f,.027f,.026f,chalk);  // ↳ Ruft Box auf
            }  // ↳ Ende von Bedingung pane
            Turn(new(width*.365f,1,.128f),new(width*.365f,1,.207f),.061f,.037f,brass);  // ↳ Ruft Turn auf
            Box(0,.086f,.19f,width+.47f,.172f,.39f,stone,Coat.Lime);  // ↳ Ruft Box auf
        }  // ↳ Ende von Door
        void Foundation(float w,float d,float y)  // ↳ Definiert die Aktion Foundation
        {  // ↳ Beginn von Foundation
            Box(0,y/2,0,w+.07f,y,d+.07f,Tone(stone,.7f),Coat.Lime);  // ↳ Ruft Box auf
            for(int k=0;k<4;k++){  // ↳ Wiederholt den Schritt, solange k<4
                bool front=k%2==0;  // ↳ Initialisiert front mit k%2==0
                float z=(front?d:w)*.5f;  // ↳ Initialisiert z mit (front?d:w)*.5f
                Face(front?0:k==1?z:-z,front?k==0?z:-z:0,k);  // ↳ Ruft Face auf
                float span=front?w:d;  // ↳ Initialisiert span mit je nach front entweder w oder d
                for(int row=0;row<2;row++){  // ↳ Wiederholt den Schritt, solange row<2
                    float a=-span*.5f;  // ↳ Initialisiert a mit -span*.5f
                    while(a<span*.5f-.01f){  // ↳ Wiederholt den Block, solange a<span*.5f-.01f
                        float l=Math.Min(Rand(.27f,.67f),span*.5f-a);  // ↳ Initialisiert l mit den kleineren Wert aus (Rand(.27f,.67f),span*.5f-a)
                        if(span*.5f-a-l<.15f)l=span*.5f-a;  // ↳ Setzt l auf span*.5f-a, falls span*.5f-a-l<.15f
                        Box(a+l*.5f,y*(row+.5f)*.5f,.025f,l-.012f,y*.5f-.014f,Rand(.068f,.092f),Vary(stone,.16f),Coat.Lime);  // ↳ Ruft Box auf
                        a+=l;  // ↳ Ergänzt a um l
                    }  // ↳ Ende von while-Schleife
                }  // ↳ Ende von Zählschleife
            }  // ↳ Ende von Zählschleife
            Face();  // ↳ Ruft Face auf
        }  // ↳ Ende von Foundation
        // A small standing-seam dormer. Its side cheeks taper into the pitched roof.
        void Dormer(float x,float h,float z,Color render,Color frame)  // ↳ Definiert die Aktion Dormer
        {  // ↳ Beginn von Dormer
            float y=h+1.66f;  // ↳ Initialisiert y mit h+1.66f
            float peak=y+.371f;  // ↳ Initialisiert peak mit y+.371f
            var slate=new Color("4c5d5e");  // ↳ Initialisiert slate mit ein neues Objekt vom Typ Color
            Box(x,h+1.089f,z-.057f,1.22f,1.142f,.114f,render,Coat.Lime);  // ↳ Ruft Box auf
            Panel(Coat.Lime,render,Z,new(x-.61f,y,z),new(x+.61f,y,z),new(x,peak,z));  // ↳ Ruft Panel auf
            for(int side=-1;side<=1;side+=2){  // ↳ Wiederholt den Schritt, solange side<=1
                float at=x+side*.61f;  // ↳ Initialisiert at mit x+side*.61f
                Panel(Coat.Lime,render,X*side,new(at,h+.5f,z),new(at,y,z),new(at,y,.33f));  // ↳ Ruft Panel auf
                Box(at,h+1.108f,z,.083f,1.12f,.101f,frame);  // ↳ Ruft Box auf
                var edge=new Vector3(x+side*.707f,y,z+.189f);  // ↳ Initialisiert edge mit ein neues Objekt vom Typ Vector3
                var tip=new Vector3(x,peak,z+.189f);  // ↳ Initialisiert tip mit ein neues Objekt vom Typ Vector3
                var rail=edge-tip;  // ↳ Initialisiert rail mit edge-tip
                Prism((edge+tip)*.5f-Z*.994f,rail*.5f,Y*.042f,Z*.995f,slate,Coat.Iron);  // ↳ Ruft Prism auf
                Beam(edge,tip,.091f,.091f,old);  // ↳ Ruft Beam auf
                for(int seam=1;seam<=3;seam++){  // ↳ Wiederholt den Schritt, solange seam<=3
                    var p=tip+rail*(seam*.313f)+Y*.042f;  // ↳ Initialisiert p mit tip+rail*(seam*.313f)+Y*.042f
                    Beam(p,p-Z*1.964f,.026f,.018f,Tone(slate,1.25f),Coat.Iron);  // ↳ Ruft Beam auf
                }  // ↳ Ende von Zählschleife
            }  // ↳ Ende von Zählschleife
            Box(x,y-.054f,z,1.246f,.103f,.091f,frame);  // ↳ Ruft Box auf
            Box(x,h+1.159f,z+.015f,.79f,.829f,.043f,old);  // ↳ Ruft Box auf
            Box(x,h+1.159f,z+.043f,.694f,.736f,.024f,chalk);  // ↳ Ruft Box auf
            Panel(Coat.Iron,reflect,Z,new(x-.303f,h+.853f,z+.069f),new(x+.303f,h+.853f,z+.069f),  // ↳ Ruft Panel auf
                new(x+.303f,h+1.479f,z+.069f),new(x-.303f,h+1.479f,z+.069f),.343f);  // ↳ Übergibt new(x+.303f,h+1.479f,z+.069f)
            Box(x,h+1.159f,z+.069f,.034f,.675f,.033f,chalk);  // ↳ Ruft Box auf
            Box(x,h+1.159f,z+.069f,.651f,.037f,.034f,chalk);  // ↳ Ruft Box auf
            Turn(new(x,peak,z+.21f),new(x,peak,.056f),.051f,.048f,slate,Coat.Iron,9);  // ↳ Ruft Turn auf
        }  // ↳ Ende von Dormer
        // Wrought-iron bracket, brass edge and a carved wheat sheaf for the village inn.
        void InnSign(float z)  // ↳ Definiert die Aktion InnSign
        {  // ↳ Beginn von InnSign
            var black=new Color("2a3333");  // ↳ Initialisiert black mit ein neues Objekt vom Typ Color
            var gold=new Color("eab561");  // ↳ Initialisiert gold mit ein neues Objekt vom Typ Color
            var board=new Color("30463f");  // ↳ Initialisiert board mit ein neues Objekt vom Typ Color
            Box(0,4.629f,z+.236f,.138f,.088f,.474f,black,Coat.Iron);  // ↳ Ruft Box auf
            Box(0,4.46f,z+.077f,.142f,.388f,.112f,black,Coat.Iron);  // ↳ Ruft Box auf
            Beam(new(0,4.303f,z+.098f),new(0,4.623f,z+.416f),.066f,.065f,black,Coat.Iron);  // ↳ Ruft Beam auf
            float front=z+.425f;  // ↳ Initialisiert front mit z+.425f
            Turn(new(-.565f,4.643f,front),new(.565f,4.643f,front),.029f,.029f,black);  // ↳ Ruft Turn auf
            foreach(int side in new[]{-1,1}){  // ↳ Verarbeitet jedes side aus new[]{-1,1}
                Turn(new(.563f*side,4.64f,front),new(.625f*side,4.64f,front),.051f,.031f,gold);  // ↳ Ruft Turn auf
                Turn(new(.324f*side,4.625f,front),new(.324f*side,4.179f,front),.019f,.019f,black);  // ↳ Ruft Turn auf
            }  // ↳ Ende von Schleife über new[]{-1,1}
            Turn(new(0,3.911f,front-.069f),new(0,3.911f,front),.555f,.556f,old,Coat.Timber,28);  // ↳ Ruft Turn auf
            Turn(new(0,3.911f,front),new(0,3.911f,front+.037f),.536f,.526f,gold,Coat.Iron,28);  // ↳ Ruft Turn auf
            Turn(new(0,3.911f,front+.037f),new(0,3.911f,front+.062f),.486f,.482f,board,Coat.Timber,28);  // ↳ Ruft Turn auf
            for(int stalk=-1;stalk<=1;stalk++){  // ↳ Wiederholt den Schritt, solange stalk<=1
                var foot=new Vector3(-stalk*.115f,3.575f,front+.079f);  // ↳ Initialisiert foot mit ein neues Objekt vom Typ Vector3
                var top=new Vector3(stalk*.249f,4.24f-Math.Abs(stalk)*.125f,front+.079f);  // ↳ Initialisiert top mit ein neues Objekt vom Typ Vector3
                var along=(top-foot).Normalized();  // ↳ Initialisiert along mit (top-foot).Normalized()
                var across=along.Cross(Z);  // ↳ Initialisiert across mit along.Cross(Z)
                Turn(foot,top,.015f,.011f,gold,Coat.Iron,6);  // ↳ Ruft Turn auf
                for(int j=0;j<4;j++)foreach(int side in new[]{-1,1}){  // ↳ Wiederholt den Schritt, solange j<4
                    var p=top-along*(j*.066f+.084f);  // ↳ Initialisiert p mit top-along*(j*.066f+.084f)
                    var other=p+across*(side*.065f)+along*.081f;  // ↳ Initialisiert other mit p+across*(side*.065f)+along*.081f
                    Turn(p,other,.031f,.008f,gold,Coat.Iron,7);  // ↳ Ruft Turn auf
                }  // ↳ Ende von Schleife über new[]{-1,1}
            }  // ↳ Ende von Zählschleife
            Box(0,3.735f,front+.098f,.195f,.061f,.033f,brass,Coat.Iron);  // ↳ Ruft Box auf
        }  // ↳ Ende von InnSign
        void GardenPot(float x,float z,Color petals)  // ↳ Definiert die Aktion GardenPot
        {  // ↳ Beginn von GardenPot
            var clay=new Color("ab6241");  // ↳ Initialisiert clay mit ein neues Objekt vom Typ Color
            Crock(new(x,0,z),.193f,.343f,clay);  // ↳ Ruft Crock auf
            for(int i=0;i<16;i++){  // ↳ Wiederholt den Schritt, solange i<16
                float angle=i*2.39f;  // ↳ Initialisiert angle mit i*2.39f
                var p=new Vector3(x,.334f,z);  // ↳ Initialisiert p mit ein neues Objekt vom Typ Vector3
                var dir=new Vector3(Mathf.Cos(angle),0,Mathf.Sin(angle));  // ↳ Initialisiert dir mit ein neues Objekt vom Typ Vector3
                Lamina(p,p+dir*Rand(.135f,.208f)+Y*Rand(.063f,.29f),Y+dir*.43f,.049f,Vary(new Color("596f37")),false);  // ↳ Ruft Lamina auf
                if(i%2==0){  // ↳ Führt den Zweig aus, wenn i%2==0
                    var tip=p+dir*.125f+Y*Rand(.168f,.351f);  // ↳ Initialisiert tip mit p+dir*.125f+Y*Rand(.168f,.351f)
                    Beam(p,tip,.009f,.009f,new Color("688140"));  // ↳ Ruft Beam auf
                    Blossom(tip,.059f,Vary(petals),angle);  // ↳ Ruft Blossom auf
                }  // ↳ Ende von Bedingung i%2==0
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von GardenPot
        // Cascades rooted inside the railing or sill. Leaves do not extend into a path cell.
        void Garland(float x,float y,float z,float w,float drop,Color petals)  // ↳ Definiert die Aktion Garland
        {  // ↳ Beginn von Garland
            var baseColour=new Color("465c29");  // ↳ Initialisiert baseColour mit ein neues Objekt vom Typ Color
            int stems=(int)(w/.135f);  // ↳ Initialisiert stems mit (int)(w/.135f)
            for(int j=0;j<stems;j++){  // ↳ Wiederholt den Schritt, solange j<stems
                float at=x-w*.5f+w*(j+.5f)/stems;  // ↳ Initialisiert at mit x-w*.5f+w*(j+.5f)/stems
                var start=new Vector3(at,y,z);  // ↳ Initialisiert start mit ein neues Objekt vom Typ Vector3
                var last=start;  // ↳ Initialisiert last mit start
                float length=drop*Rand(.44f,1);  // ↳ Initialisiert length mit drop*Rand(.44f,1)
                for(int i=1;i<=5;i++){  // ↳ Wiederholt den Schritt, solange i<=5
                    var p=start+new Vector3(Mathf.Sin(i+j)*.043f,-length*i/5,.04f*Mathf.Sin(Mathf.Pi*i/5));  // ↳ Initialisiert p mit start+new Vector3(Mathf.Sin(i+j)*.043f…
                    Beam(last,p,.011f,.011f,baseColour);  // ↳ Ruft Beam auf
                    for(int side=-1;side<=1;side+=2){  // ↳ Wiederholt den Schritt, solange side<=1
                        var tint=Vary(i==1?new Color("799144"):baseColour,.19f);  // ↳ Initialisiert tint mit Vary(i==1?new Color("799144"):baseColour,…
                        Lamina(p,p+new Vector3(side*Rand(.046f,.119f),Rand(-.101f,.056f),Rand(.023f,.047f)),Z+Y*.42f,.043f,tint,false);  // ↳ Ruft Lamina auf
                    }  // ↳ Ende von Zählschleife
                    if(i==1||i==3&&j%2==0){  // ↳ Führt den Zweig aus, wenn i==1||i==3&&j%2==0
                        var flower=p+new Vector3(.027f*MathF.Cos(j),.061f*MathF.Sin(j*5.13f),.063f);  // ↳ Initialisiert flower mit p+new Vector3(.027f*MathF.Cos(j),…
                        Beam(p,flower,.005f,.005f,baseColour);  // ↳ Ruft Beam auf
                        Coneflower(flower,(Z+Y*.317f).Normalized(),.052f,Vary(petals),7,j*1.56f+i);  // ↳ Ruft Coneflower auf
                    }  // ↳ Ende von Bedingung i==1||i==3&&j%2==0
                    last=p;  // ↳ Setzt last auf p
                }  // ↳ Ende von Zählschleife
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Garland
        void CottageBench(float z,float side)  // ↳ Definiert die Aktion CottageBench
        {  // ↳ Beginn von CottageBench
            float x=side*1.423f;  // ↳ Initialisiert x mit side*1.423f
            foreach(int k in new[]{-1,1}){  // ↳ Verarbeitet jedes k aus new[]{-1,1}
                float at=x+.63f*k;  // ↳ Initialisiert at mit x+.63f*k
                Box(at,.463f,z+.152f,.093f,.918f,.085f,old);  // ↳ Ruft Box auf
                Box(at,.231f,z+.422f,.085f,.456f,.085f,timber);  // ↳ Ruft Box auf
                Box(at,.401f,z+.301f,.092f,.081f,.377f,timber);  // ↳ Ruft Box auf
            }  // ↳ Ende von Schleife über new[]{-1,1}
            for(int k=0;k<3;k++){  // ↳ Wiederholt den Schritt, solange k<3
                Box(x,.481f,z+.18f+.117f*k,1.548f,.064f,.108f,Vary(oak));  // ↳ Ruft Box auf
                Box(x,.688f+k*.094f,z+.202f,1.548f,.079f,.046f,Vary(timber));  // ↳ Ruft Box auf
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von CottageBench
        // The small cottage has recessed openings. The six panes sit behind a
        // limewashed reveal, with a folded curtain between the mullions and glass.
        void CottageWall(float span,float h,bool front,bool flowers,Color paint,Color plaster)  // ↳ Definiert die Aktion CottageWall
        {  // ↳ Beginn von CottageWall
            const float top=2.025f,bottom=.945f;  // ↳ Legt top, bottom vom Typ float an
            float spanX=front?1.54f:.932f;  // ↳ Initialisiert spanX mit je nach front entweder 1.54f oder .932f
            float half=front?.436f:.391f;  // ↳ Initialisiert half mit je nach front entweder .436f oder .391f
            void Wall(float l,float r,float lo,float hi,float shadow)  // ↳ Definiert die lokale Funktion Wall
                =>Panel(Coat.Mineral,plaster,Z,new(l,lo,0),new(r,lo,0),new(r,hi,0),new(l,hi,0),shadow);  // ↳ Bestimmt das Ergebnis aus Panel(Coat.Mineral,plaster,Z,new(l,lo,0)…
            Wall(-span/2,span/2,.443f,bottom,.77f);  // ↳ Ruft Wall auf
            Wall(-span/2,span/2,top,h,.98f);  // ↳ Ruft Wall auf
            Wall(-span/2,-spanX-half,bottom,top,.97f);  // ↳ Ruft Wall auf
            Wall(spanX+half,span/2,bottom,top,.97f);  // ↳ Ruft Wall auf
            Wall(-spanX+half,spanX-half,bottom,top,.97f);  // ↳ Ruft Wall auf
            Box(0,.485f,.032f,span-.168f,.058f,.092f,Vary(stone),Coat.Mineral);  // ↳ Ruft Box auf
            foreach(int wing in new[]{-1,1}){  // ↳ Verarbeitet jedes wing aus new[]{-1,1}
                float x=wing*spanX;  // ↳ Initialisiert x mit wing*spanX
                Box(x,1.485f,-.175f,2*half+.045f,1.10f,.034f,new Color("4a676b"),Coat.Pane);  // ↳ Ruft Box auf
                foreach(int dir in new[]{-1,1}){  // ↳ Verarbeitet jedes dir aus new[]{-1,1}
                    float edge=x+dir*half;  // ↳ Initialisiert edge mit x+dir*half
                    Box(edge+dir*.025f,1.485f,-.071f,.058f,1.098f,.162f,Tone(plaster,.81f),Coat.Mineral);  // ↳ Ruft Box auf
                    Box(edge-dir*.018f,1.485f,-.023f,.047f,1.086f,.056f,chalk);  // ↳ Ruft Box auf
                    // Tied linen drapes. Their edges taper towards the middle.
                    Vector3 Cloth(int j,float y,float amount)=>new(edge-dir*(.014f+amount*j/6),y,-.115f+.014f*(j%2));  // ↳ Definiert die lokale Funktion Cloth
                    for(int i=0;i<6;i++){  // ↳ Wiederholt den Schritt, solange i<6
                        var linen=Tone(new Color("bdaf95"),i%2==0?.93f:.68f);  // ↳ Initialisiert linen mit Tone(new Color("bdaf95"),i%2==0?.93f:.68f)
                        var p=Cloth(i,1.354f,.081f);  // ↳ Initialisiert p mit Cloth(i,1.354f,.081f)
                        var q=Cloth(i+1,1.354f,.081f);  // ↳ Initialisiert q mit Cloth(i+1,1.354f,.081f)
                        Panel(Coat.Linen,linen,Z,p,q,Cloth(i+1,top,.287f),Cloth(i,top,.287f),.71f);  // ↳ Ruft Panel auf
                        Panel(Coat.Linen,linen,Z,Cloth(i,bottom,.211f),Cloth(i+1,bottom,.211f),q,p,.52f);  // ↳ Ruft Panel auf
                    }  // ↳ Ende von Zählschleife
                    Box(x,1.485f+dir*.526f,-.026f,half*2,.056f,.062f,chalk);  // ↳ Ruft Box auf
                    Box(x,1.485f+dir*.168f,-.009f,half*2,.028f,.043f,chalk);  // ↳ Ruft Box auf
                    if(!front)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls !front
                    // Each shutter clears both the window reveal and the door jamb.
                    float at=edge+dir*.248f;  // ↳ Initialisiert at mit edge+dir*.248f
                    for(int j=-1;j<=1;j++)  // ↳ Wiederholt den Schritt, solange j<=1
                        Box(at+j*.118f,1.484f,.04f,.113f,1.083f,.056f,Vary(paint,.109f));  // ↳ Ruft Box auf
                    foreach(int k in new[]{-1,1}){  // ↳ Verarbeitet jedes k aus new[]{-1,1}
                        float y=1.485f+k*.382f;  // ↳ Initialisiert y mit 1.485f+k*.382f
                        Box(at,y,.08f,.361f,.085f,.039f,Vary(paint));  // ↳ Ruft Box auf
                        Box(at-dir*.10f,y,.106f,.213f,.032f,.018f,iron,Coat.Iron);  // ↳ Ruft Box auf
                        Turn(new(edge+dir*.044f,y-.064f,.098f),new(edge+dir*.044f,y+.064f,.098f),.013f,.013f,iron,Coat.Iron,6);  // ↳ Ruft Turn auf
                    }  // ↳ Ende von Schleife über new[]{-1,1}
                    Beam(new(at-dir*.134f,1.139f,.084f),new(at+dir*.134f,1.834f,.084f),.056f,.031f,Vary(paint));  // ↳ Ruft Beam auf
                }  // ↳ Ende von Schleife über new[]{-1,1}
                Panel(Coat.Glass,new Color("9bb2bf"),Z,new(x-half,bottom,-.06f),new(x+half,bottom,-.06f),  // ↳ Ruft Panel auf
                    new(x+half,top,-.06f),new(x-half,top,-.06f),.29f);  // ↳ Übergibt new(x+half,top,-.06f)
                Box(x,1.485f,.003f,.047f,1.045f,.058f,chalk);  // ↳ Ruft Box auf
                Box(x,bottom-.052f,.025f,half*2+.171f,.103f,.381f,Vary(stone),Coat.Mineral);  // ↳ Ruft Box auf
                Box(x,top+.064f,-.018f,half*2+.274f,.128f,.281f,Vary(timber));  // ↳ Ruft Box auf
                if(!flowers)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls !flowers
                // Tapered clay window box, iron brackets and trailing flowers.
                Box(x,.931f,.195f,.821f,.156f,.203f,new Color("a75b3b"),Coat.Mineral);  // ↳ Ruft Box auf
                Box(x,1.006f,.194f,.868f,.049f,.244f,new Color("bc6c4a"),Coat.Mineral);  // ↳ Ruft Box auf
                Box(x,1.032f,.189f,.768f,.01f,.174f,shadow);  // ↳ Ruft Box auf
                foreach(int k in new[]{-1,1}){  // ↳ Verarbeitet jedes k aus new[]{-1,1}
                    float u=x+.277f*k;  // ↳ Initialisiert u mit x+.277f*k
                    Box(u,.797f,.171f,.047f,.05f,.347f,iron,Coat.Iron);  // ↳ Ruft Box auf
                    Box(u,.894f,.329f,.045f,.218f,.028f,iron,Coat.Iron);  // ↳ Ruft Box auf
                    Beam(new(u,.631f,.011f),new(u,.791f,.276f),.038f,.032f,iron,Coat.Iron);  // ↳ Ruft Beam auf
                }  // ↳ Ende von Schleife über new[]{-1,1}
                for(int j=0;j<20;j++){  // ↳ Wiederholt den Schritt, solange j<20
                    var root=new Vector3(x+Rand(-.35f,.35f),1.032f,Rand(.139f,.258f));  // ↳ Initialisiert root mit ein neues Objekt vom Typ Vector3
                    var bud=root+new Vector3(Rand(-.079f,.079f),Rand(.08f,.226f),Rand(.012f,.116f));  // ↳ Initialisiert bud mit root+new Vector3(Rand(-.079f,.079f),Rand(…
                    var stem=Vary(new Color("536835"),.213f);  // ↳ Initialisiert stem mit Vary(new Color("536835"),.213f)
                    Beam(root,bud,.006f,.006f,stem);  // ↳ Ruft Beam auf
                    for(int i=0;i<3;i++){  // ↳ Wiederholt den Schritt, solange i<3
                        float angle=i*2.35f+j;  // ↳ Initialisiert angle mit i*2.35f+j
                        var leaf=root.Lerp(bud,.18f+i*.21f);  // ↳ Initialisiert leaf mit root.Lerp(bud,.18f+i*.21f)
                        Leaf(leaf,leaf+new Vector3(.087f*Mathf.Cos(angle),Rand(-.038f,.074f),.08f*Mathf.Sin(angle)),.037f,Vary(stem));  // ↳ Ruft Leaf auf
                    }  // ↳ Ende von Zählschleife
                    if(j%2==0){  // ↳ Führt den Zweig aus, wenn j%2==0
                        var petals=Vary(j%6==0?chalk:new Color("be3941"));  // ↳ Initialisiert petals mit Vary(j%6==0?chalk:new Color("be3941"))
                        for(int i=0;i<5;i++){  // ↳ Wiederholt den Schritt, solange i<5
                            float a=i*Mathf.Tau/5+j;  // ↳ Initialisiert a mit i*Mathf.Tau/5+j
                            Leaf(bud,bud+new Vector3(Mathf.Cos(a)*.047f,Mathf.Sin(a)*.044f,.017f),.019f,petals);  // ↳ Ruft Leaf auf
                        }  // ↳ Ende von Zählschleife
                        Round(bud+Z*.013f,.011f,.013f,brass);  // ↳ Ruft Round auf
                    }  // ↳ Ende von Bedingung j%2==0
                }  // ↳ Ende von Zählschleife
            }  // ↳ Ende von Schleife über new[]{-1,1}
        }  // ↳ Ende von CottageWall
        void CottageDoor(Color paint)  // ↳ Definiert die Aktion CottageDoor
        {  // ↳ Beginn von CottageDoor
            const float width=.94f;  // ↳ Initialisiert width mit .94f
            Door(2.121f,width,paint,true);  // ↳ Ruft Door auf
            Box(0,1.52f,.187f,.466f,.503f,.003f,new Color("304648"),Coat.Pane);  // ↳ Ruft Box auf
            // Recessed lower panel, brass handle and iron kick strip.
            foreach(int side in new[]{-1,1}){  // ↳ Verarbeitet jedes side aus new[]{-1,1}
                Box(side*.361f,.735f,.145f,.053f,.693f,.034f,Tone(paint,1.126f));  // ↳ Ruft Box auf
                Box(0,.735f+side*.343f,.145f,.767f,.066f,.034f,Tone(paint,1.126f));  // ↳ Ruft Box auf
                float y=side>0?1.962f:.33f;  // ↳ Initialisiert y mit je nach side>0 entweder 1.962f oder .33f
                for(int i=0;i<3;i++)Turn(new(-.527f+i*.089f,y,.194f),new(-.527f+i*.089f,y,.204f),.009f,.009f,brass,Coat.Iron,6);  // ↳ Wiederholt den Schritt, solange i<3
            }  // ↳ Ende von Schleife über new[]{-1,1}
            Box(0,.226f,.134f,width,.074f,.029f,iron,Coat.Iron);  // ↳ Ruft Box auf
            Turn(new(.344f,1,.213f),new(.201f,1,.213f),.017f,.023f,brass);  // ↳ Ruft Turn auf
            Box(.344f,.923f,.168f,.072f,.172f,.016f,iron,Coat.Iron);  // ↳ Ruft Box auf
            Box(0,.034f,.444f,1.267f,.068f,.189f,new Color("a7947b"),Coat.Mineral);  // ↳ Ruft Box auf
            // Folded zinc drip cover fixed to a pair of small knee braces.
            var joint=new Vector3(0,2.426f,.065f);  // ↳ Initialisiert joint mit ein neues Objekt vom Typ Vector3
            var span=new Vector3(0,-.157f,.424f);  // ↳ Initialisiert span mit ein neues Objekt vom Typ Vector3
            Prism(joint+span*.5f,X*.778f,Y*.032f,span*.5f,zinc,Coat.Iron);  // ↳ Ruft Prism auf
            for(int j=-2;j<=2;j++){  // ↳ Wiederholt den Schritt, solange j<=2
                var p=joint+X*(j*.365f)+Y*.037f;  // ↳ Initialisiert p mit joint+X*(j*.365f)+Y*.037f
                Beam(p,p+span,.019f,.019f,iron,Coat.Iron);  // ↳ Ruft Beam auf
            }  // ↳ Ende von Zählschleife
            foreach(int k in new[]{-1,1})  // ↳ Verarbeitet jedes k aus new[]{-1,1}
                Beam(new(k*.612f,2.053f,.023f),new(k*.612f,2.241f,.399f),.066f,.066f,timber);  // ↳ Ruft Beam auf
        }  // ↳ Ende von CottageDoor
        // Volumes stay inside the plot. The entrance faces +Z, aligned with the door cell.
        static readonly Color graphite=new("34444f"), aluminium=new("b6cad2"), concrete=new("c8c9c4");  // ↳ Legt graphite, aluminium, concrete vom Typ Color an
        void Glazing(float x,float low,float width,float height,int lights,float offset=.06f,Color? trim=null)  // ↳ Definiert die Aktion Glazing
        {  // ↳ Beginn von Glazing
            float y=low+height*.5f;  // ↳ Initialisiert y mit low+height*.5f
            Box(x,y,offset,width+.1f,height+.1f,.099f,trim??graphite,Coat.Iron);  // ↳ Ruft Box auf
            var glass=new Color("3b5f6e");  // ↳ Initialisiert glass mit ein neues Objekt vom Typ Color
            float bay=width/lights;  // ↳ Initialisiert bay mit width/lights
            for(int i=0;i<lights;i++){  // ↳ Wiederholt den Schritt, solange i<lights
                float at=x-width*.5f+bay*(i+.5f);  // ↳ Initialisiert at mit x-width*.5f+bay*(i+.5f)
                Box(at,y,offset+.056f,bay-.044f,height,.013f,Vary(glass,.13f),Coat.Pane);  // ↳ Ruft Box auf
                // Recessed blind behind the reflected sky.
                float l=at-bay*.5f+.027f,z=offset+.064f;  // ↳ Legt l, z vom Typ float an
                for(int blind=0;blind<2;blind++){  // ↳ Wiederholt den Schritt, solange blind<2
                    float yBlind=low+height-.041f-.078f*blind;  // ↳ Initialisiert yBlind mit low+height-.041f-.078f*blind
                    Box(at,yBlind,z+.008f,bay-.044f,.058f,.009f,new("716865"),Coat.Linen);  // ↳ Ruft Box auf
                }  // ↳ Ende von Zählschleife
                if(i==0)for(int j=0;j<4;j++)  // ↳ Führt den Zweig aus, wenn i==0
                    Box(l+.027f+j*.042f,y,z+.004f,.041f,height,.004f,Vary(new("a29987"),.11f),Coat.Linen);  // ↳ Ruft Box auf
            }  // ↳ Ende von Zählschleife
            Box(x,low-.059f,offset+.026f,width+.17f,.042f,.193f,aluminium,Coat.Iron);  // ↳ Ruft Box auf
        }  // ↳ Ende von Glazing
        void Cladding(float x,float bottom,float top,float span,Color cedar){  // ↳ Definiert die Aktion Cladding
            float h=top-bottom;  // ↳ Initialisiert h mit top-bottom
            int n=(int)Math.Ceiling(span/.121f);  // ↳ Initialisiert n mit (int)Math.Ceiling(span/.121f)
            Box(x,top-h/2,.016f,span,h,.03f,Tone(cedar,.35f));  // ↳ Ruft Box auf
            for(int j=0;j<n;j++)  // ↳ Wiederholt den Schritt, solange j<n
                Box(x+span*((j+.5f)/n-.5f),top-h/2,.046f,span/n-.014f,h,.061f,Vary(cedar,.13f));  // ↳ Ruft Box auf
        }  // ↳ Ende von Cladding
        void StandingSeam(float w,float d,float level,float slope,Color metal)  // ↳ Definiert die Aktion StandingSeam
        {  // ↳ Beginn von StandingSeam
            // The orthogonal cross section runs continuously to the gutter.
            Vector3 axis=Z+Y*slope,normal=(Y-Z*slope).Normalized();  // ↳ Legt axis, normal vom Typ Vector3 an
            Vector3 pivot=Y*level;  // ↳ Initialisiert pivot mit Y*level
            Prism(pivot,X*(w*.5f),normal*.082f,axis*(d*.5f),metal,Coat.Iron);  // ↳ Ruft Prism auf
            int ribs=(int)Math.Ceiling(w/.433f);  // ↳ Initialisiert ribs mit (int)Math.Ceiling(w/.433f)
            for(int i=0;i<=ribs;i++){  // ↳ Wiederholt den Schritt, solange i<=ribs
                float x=(i/(float)ribs-.5f)*w;  // ↳ Initialisiert x mit (i/(float)ribs-.5f)*w
                Prism(pivot+X*x+normal*.092f,X*.013f,normal*.022f,axis*(d*.5f),Tone(metal,1.32f),Coat.Iron);  // ↳ Ruft Prism auf
            }  // ↳ Ende von Zählschleife
            foreach(int k in new[]{-1,1}){  // ↳ Verarbeitet jedes k aus new[]{-1,1}
                Prism(pivot+axis*(k*d*.5f),X*(w*.5f),normal*.113f,axis*.024f,graphite,Coat.Iron);  // ↳ Ruft Prism auf
                Prism(pivot+axis*(k*d*.5f)-Y*.123f,X*(w*.5f-.08f),normal*.027f,axis*.042f,new("d19a68"),Coat.Timber);  // ↳ Ruft Prism auf
            }  // ↳ Ende von Schleife über new[]{-1,1}
            var back=pivot-axis*(d*.5f)-Y*.067f;  // ↳ Initialisiert back mit pivot-axis*(d*.5f)-Y*.067f
            Turn(back-X*(w*.5f),back+X*(w*.5f),.061f,.061f,graphite);  // ↳ Ruft Turn auf
            var pipe=back+X*(w*.5f-.447f);  // ↳ Initialisiert pipe mit back+X*(w*.5f-.447f)
            Turn(pipe,pipe with{Y=.12f},.047f,.047f,graphite);  // ↳ Ruft Turn auf
        }  // ↳ Ende von StandingSeam
        public void Home(float w,float d,int variant,bool modest,bool inn)  // ↳ Definiert die Aktion Home
        {  // ↳ Beginn von Home
            var cedar=new Color(new[]{"c78a52","b78156","a76d49","c69669","aa845f"}[variant]);  // ↳ Initialisiert cedar mit ein neues Objekt vom Typ Color
            var plaster=new Color(new[]{"e0dfd4","dcdad4","cfdbda","dbd2c5","cbd4da"}[variant]);  // ↳ Initialisiert plaster mit ein neues Objekt vom Typ Color
            var accent=inn?new Color("137674"):new Color(new[]{"16756e","466773","405256","a75238","416f68"}[variant]);  // ↳ Initialisiert accent mit je nach inn entweder new Color… oder new Color(new[…
            bool upper=inn||!modest&&variant%2==1;  // ↳ Initialisiert upper mit inn||!modest&&variant%2==1
            float width=w-.86f,depth=d-1.42f,ex=width*.5f,ez=depth*.5f;  // ↳ Legt width, depth, ex, ez vom Typ float an
            const float floor=.225f;  // ↳ Initialisiert floor mit .225f
            float h=inn?3.13f:2.86f;  // ↳ Initialisiert h mit je nach inn entweder 3.13f oder 2.86f
            float slope=upper?0:modest?.139f:.086f;  // ↳ Initialisiert slope mit je nach upper entweder 0 oder modest?.139f:…
            Box(0,.098f,0,width+.07f,.29f,depth+.045f,concrete,Coat.Mineral);  // ↳ Ruft Box auf
            Box(0,(floor+h)/2,0,width,h-floor,depth,plaster,Coat.Lime);  // ↳ Ruft Box auf
            if(!upper){  // ↳ Führt den Zweig aus, wenn !upper
                for(int k=-1;k<=1;k+=2)  // ↳ Wiederholt den Schritt, solange k<=1
                    Panel(Coat.Lime,plaster,X*k,new(k*ex,h,-ez),new(k*ex,h,ez),new(k*ex,h+2*ez*slope,ez));  // ↳ Ruft Panel auf
                Box(0,h+ez*slope,ez-.022f,width,2*ez*slope,.044f,plaster,Coat.Lime);  // ↳ Ruft Box auf
            }  // ↳ Ende von Bedingung !upper
            foreach(int i in new[]{0,1,2,3}){  // ↳ Verarbeitet jedes i aus new[]{0,1,2,3}
                bool wide=i%2==0;  // ↳ Initialisiert wide mit i%2==0
                Face(wide?0:i==1?ex:-ex,wide?i==0?ez:-ez:0,i);  // ↳ Ruft Face auf
                float span=wide?width:depth;  // ↳ Initialisiert span mit je nach wide entweder width oder depth
                if(i==0){  // ↳ Führt den Zweig aus, wenn i==0
                    float entry=inn?.02f:.51f;  // ↳ Initialisiert entry mit je nach inn entweder .02f oder .51f
                    Cladding(entry-.05f,floor,h+2*slope*ez-.015f,1.75f,cedar);  // ↳ Ruft Cladding auf
                    Box(entry,1.309f,.117f,1.055f,2.188f,.105f,graphite,Coat.Iron);  // ↳ Ruft Box auf
                    Box(entry,1.3f,.174f,.92f,2.116f,.023f,accent,Coat.Iron);  // ↳ Ruft Box auf
                    Glazing(entry-.205f,.502f,.246f,1.645f,1,.141f);  // ↳ Ruft Glazing auf
                    Box(entry+.333f,1.248f,.227f,.032f,.486f,.062f,aluminium,Coat.Iron);  // ↳ Ruft Box auf
                    Box(entry-.71f,1.414f,.119f,.134f,.292f,.084f,graphite,Coat.Iron);  // ↳ Ruft Box auf
                    Box(entry-.71f,1.449f,.163f,.099f,.129f,.015f,aluminium,Coat.Iron);  // ↳ Ruft Box auf
                    float left=entry-.925f+span*.5f-.54f,right=span*.5f-entry-1.36f;  // ↳ Legt left, right vom Typ float an
                    Glazing(-span*.5f+.273f+left*.5f,.462f,left,1.823f,left>2?3:2);  // ↳ Ruft Glazing auf
                    Glazing(span*.5f-.265f-right*.5f,inn?.462f:.855f,right,inn?1.823f:1.43f,inn?3:1);  // ↳ Ruft Glazing auf
                    Box(0,.061f,.418f,span-.119f,.122f,.567f,concrete,Coat.Mineral);  // ↳ Ruft Box auf
                    for(int j=0;j<6;j++)  // ↳ Wiederholt den Schritt, solange j<6
                        Box(0,.161f,.063f+.09f*j,span-.155f,.079f,.084f,Vary(cedar));  // ↳ Ruft Box auf
                    Box(0,2.576f,.321f,span+.066f,.129f,.685f,inn?accent:graphite,Coat.Iron);  // ↳ Ruft Box auf
                    Box(0,2.505f,.322f,span-.054f,.034f,.619f,cedar);  // ↳ Ruft Box auf
                    if(inn){  // ↳ Führt den Zweig aus, wenn inn
                        Box(0,2.688f,.636f,span,.307f,.079f,accent,Coat.Iron);  // ↳ Ruft Box auf
                        for(int j=0;j<4;j++)  // ↳ Wiederholt den Schritt, solange j<4
                            Box(-span*.5f+.23f+.129f*j,2.69f,.679f,.069f,.208f,.02f,plaster,Coat.Lime);  // ↳ Ruft Box auf
                    }  // ↳ Ende von Bedingung inn
                    GardenPot(-ex+.31f,.401f,new("f6784e"));GardenPot(ex-.354f,.417f,new("fcbe36"));  // ↳ Ruft GardenPot auf
                    if(!inn){  // ↳ Führt den Zweig aus, wenn !inn
                        Box(-1.449f,.332f,.374f,1.236f,.395f,.359f,graphite,Coat.Iron);  // ↳ Ruft Box auf
                        Garland(-1.449f,.54f,.523f,1.115f,.168f,new("f96473"));  // ↳ Ruft Garland auf
                    }  // ↳ Ende von Bedingung !inn
                }else{  // ↳ Ende von Bedingung i==0
                    Cladding(-span*.313f,floor,h-.019f,.372f*span,cedar);  // ↳ Ruft Cladding auf
                    Glazing(.146f*span,inn?.483f:.805f,.503f*span,inn?1.938f:1.49f,wide||inn?3:2);  // ↳ Ruft Glazing auf
                    if(i==2)Glazing(-.302f*span,.943f,.678f,1.32f,1,.103f);  // ↳ Ruft Glazing auf, falls i==2
                }  // ↳ Ende von Alternativzweig
            }  // ↳ Ende von Schleife über new[]{0,1,2,3}
            Face();  // ↳ Ruft Face auf
            if(upper){  // ↳ Führt den Zweig aus, wenn upper
                Box(0,h+.029f,0,width+.369f,.18f,depth+.382f,graphite,Coat.Iron);  // ↳ Ruft Box auf
                float fw=width-.525f,fd=depth-.754f;  // ↳ Legt fw, fd vom Typ float an
                Box(.16f,h+1.482f,-.329f,fw,2.75f,fd,plaster,Coat.Lime);  // ↳ Ruft Box auf
                for(int i=0;i<4;i++){  // ↳ Wiederholt den Schritt, solange i<4
                    bool wide=i%2==0;  // ↳ Initialisiert wide mit i%2==0
                    Face(.16f+(wide?0:i==1?fw/2:-fw/2),-.329f+(wide?i==0?fd/2:-fd/2:0),i);  // ↳ Ruft Face auf
                    float span=wide?fw:fd;  // ↳ Initialisiert span mit je nach wide entweder fw oder fd
                    Cladding(-span*.318f,h+.131f,h+2.848f,.33f*span,cedar);  // ↳ Ruft Cladding auf
                    Glazing(-span*.308f,h+.638f,.225f*span,1.718f,inn?2:1,.096f);  // ↳ Ruft Glazing auf
                    Glazing(span*.163f,h+.346f,.489f*span,2.038f,inn?4:2);  // ↳ Ruft Glazing auf
                    if(i==0){  // ↳ Führt den Zweig aus, wenn i==0
                        Box(0,h+.151f,.578f,fw+.187f,.184f,1.222f,plaster,Coat.Lime);  // ↳ Ruft Box auf
                        Box(0,h+.741f,1.142f,fw,1,.026f,new("82b8b8"),Coat.Glass);  // ↳ Ruft Box auf
                        Box(0,h+1.234f,1.142f,fw+.048f,.047f,.044f,graphite,Coat.Iron);  // ↳ Ruft Box auf
                        for(int n=0;n<=4;n++)Box(fw*(n*.25f-.5f),h+.735f,1.142f,.038f,1,.046f,graphite,Coat.Iron);  // ↳ Wiederholt den Schritt, solange n<=4
                        foreach(int k in new[]{-1,1}){  // ↳ Verarbeitet jedes k aus new[]{-1,1}
                            Box(k*fw*.5f,h+.741f,.579f,.023f,1,1.132f,new("82b8b8"),Coat.Glass);  // ↳ Ruft Box auf
                            Box(k*fw*.5f,h+1.234f,.579f,.044f,.047f,1.148f,graphite,Coat.Iron);  // ↳ Ruft Box auf
                        }  // ↳ Ende von Schleife über new[]{-1,1}
                    }  // ↳ Ende von Bedingung i==0
                }  // ↳ Ende von Zählschleife
                Face(.16f,-.329f);  // ↳ Ruft Face auf
                StandingSeam(fw+.468f,fd+.513f,h+2.942f,0,new("53636c"));  // ↳ Ruft StandingSeam auf
            }else StandingSeam(width+.562f,depth+.735f,h+ez*slope+.082f,slope,new(modest?"495c67":"596671"));  // ↳ Ende von Bedingung upper
            Face();  // ↳ Ruft Face auf
        }  // ↳ Ende von Home
        void Chimney(float x,float z,float y)  // ↳ Definiert die Aktion Chimney
        {  // ↳ Beginn von Chimney
            Box(x,y+.825f,z,.615f,1.65f,.559f,Tone(stone,.87f),Coat.Lime);  // ↳ Ruft Box auf
            for(int j=0;j<7;j++){  // ↳ Wiederholt den Schritt, solange j<7
                for(int k=-1;k<=1;k+=2){  // ↳ Wiederholt den Schritt, solange k<=1
                    Box(x+k*.148f,y+.72f+j*.14f,z,.289f,.127f,.582f,Vary(new Color("9b6147")),Coat.Lime);  // ↳ Ruft Box auf
                }  // ↳ Ende von Zählschleife
            }  // ↳ Ende von Zählschleife
            Box(x,y+1.732f,z,.714f,.104f,.682f,stone,Coat.Lime);  // ↳ Ruft Box auf
            foreach(float at in new[]{-.151f,.151f}){  // ↳ Verarbeitet jedes at aus new[]{-.151f,.151f}
                Turn(new(x+at,y+1.732f,z),new(x+at,y+1.99f,z),.113f,.1f,tile,Coat.Lime);  // ↳ Ruft Turn auf
                Turn(new(x+at,y+1.98f,z),new(x+at,y+2.037f,z),.121f,.121f,tile,Coat.Lime);  // ↳ Ruft Turn auf
                Turn(new(x+at,y+2.037f,z),new(x+at,y+2.041f,z),.089f,.089f,shadow,Coat.Lime,10,false);  // ↳ Ruft Turn auf
                Panel(Coat.Lime,shadow,Y,new(x+at-.065f,y+2.041f,z-.065f),new(x+at+.065f,y+2.041f,z-.065f),  // ↳ Ruft Panel auf
                    new(x+at+.065f,y+2.041f,z+.065f),new(x+at-.065f,y+2.041f,z+.065f));  // ↳ Übergibt new(x+at+.065f,y+2.041f,z+.065f)
            }  // ↳ Ende von Schleife über new[]{-.151f,.151f}
        }  // ↳ Ende von Chimney
        // Slatted door assembly shared by all sizes of garden store.
        public void Shed()  // ↳ Definiert die Aktion Shed
        {  // ↳ Beginn von Shed
            Box(0,.058f,.151f,2.911f,.116f,.359f,concrete,Coat.Mineral);  // ↳ Ruft Box auf
            Box(0,1.264f,.086f,2.631f,2.388f,.1f,graphite,Coat.Iron);  // ↳ Ruft Box auf
            var paint=new Color("496a66");  // ↳ Initialisiert paint mit ein neues Objekt vom Typ Color
            for(int j=0;j<14;j++){  // ↳ Wiederholt den Schritt, solange j<14
                float h=.212f+j*.158f;  // ↳ Initialisiert h mit .212f+j*.158f
                Box(0,h,.148f,2.471f,.15f,.064f,Vary(paint,.047f),Coat.Iron);  // ↳ Ruft Box auf
                Box(0,h+.062f,.182f,2.47f,.013f,.009f,Tone(paint,1.31f),Coat.Iron);  // ↳ Ruft Box auf
            }  // ↳ Ende von Zählschleife
            Glazing(0,1.621f,2.205f,.262f,4,.216f);  // ↳ Ruft Glazing auf
            foreach(int k in new[]{-1,1})  // ↳ Verarbeitet jedes k aus new[]{-1,1}
                Box(k*1.272f,1.211f,.174f,.109f,2.293f,.079f,aluminium,Coat.Iron);  // ↳ Ruft Box auf
            Box(0,.72f,.2f,.37f,.066f,.068f,graphite,Coat.Iron);  // ↳ Ruft Box auf
            Box(0,2.408f,.144f,2.746f,.131f,.203f,graphite,Coat.Iron);  // ↳ Ruft Box auf
        }  // ↳ Ende von Shed
        // The entire run is part of the footprint. Its floor is the landscape at y=0.
        // The flock, nest contents and troughs are attached separately by the world view.
        public void Coop()  // ↳ Definiert die Aktion Coop
        {  // ↳ Beginn von Coop
            // The litter is slightly above the foundation and follows
            // the yard's orientation. Keep the hatch and gate clear.
            Panel(Coat.Run,new Color("81562e"),Y,new(-2.87f,.007f,-2.36f),new(2.87f,.007f,-2.36f),  // ↳ Ruft Panel auf
                new(2.87f,.007f,2.36f),new(-2.87f,.007f,2.36f));  // ↳ Übergibt new(2.87f,.007f,2.36f)
            const float x=2.515f, rear=-2.251f, front=-.804f, eave=CoopEave;  // ↳ Legt x, rear, front, eave vom Typ float an
            var red=new Color("c95032");  // ↳ Initialisiert red mit ein neues Objekt vom Typ Color
            var trim=new Color("e6dac1");  // ↳ Initialisiert trim mit ein neues Objekt vom Typ Color
            var slate=new Color("42536a");  // ↳ Blaugrauer Schiefer wie das Dach im Zielbild, vorher grauer und dunkler.
            Box(0,1.04f,-1.527f,2*x,1.65f,front-rear,shadow);  // ↳ Ruft Box auf
            foreach(int side in new[]{-1,1}){  // ↳ Verarbeitet jedes side aus new[]{-1,1}
                float end=side*x;  // ↳ Initialisiert end mit side*x
                for(int p=-1;p<=1;p++)  // ↳ Wiederholt den Schritt, solange p<=1
                    Box(p*x,.157f,-1.53f+side*.65f,.208f,.314f,.19f,stone,Coat.Lime);  // ↳ Ruft Box auf
                // Narrow gable, timber bracing and a louvred vent on each end.
                Face(end,-1.527f,side);  // ↳ Ruft Face auf
                Box(0,1.07f,0,1.478f,1.615f,.076f,red);  // ↳ Ruft Box auf
                Panel(Coat.Timber,red,Z,new(-.74f,eave,.032f),new(.74f,eave,.032f),new(0,2.52f,.032f));  // ↳ Ruft Panel auf
                Box(0,1.75f,.05f,1.493f,.11f,.068f,trim);  // ↳ Ruft Box auf
                Box(0,1.19f,.065f,.621f,.59f,.08f,trim);  // ↳ Ruft Box auf
                for(int row=0;row<5;row++)  // ↳ Wiederholt den Schritt, solange row<5
                    Prism(new(0,.977f+row*.102f,.121f),X*.269f,new(0,.051f,-.023f),new(0,.011f,.023f),old,Coat.Timber);  // ↳ Ruft Prism auf
                Face(0,side>0?front:rear,side>0?0:2);  // ↳ Ruft Face auf
                Weatherboards(x,red);  // ↳ Ruft Weatherboards auf
                foreach(int dir in new[]{-1,1}){  // ↳ Verarbeitet jedes dir aus new[]{-1,1}
                    Box(dir*x,1.052f,.05f,.114f,1.624f,.105f,trim);  // ↳ Ruft Box auf
                    float pane=dir*1.526f;  // ↳ Initialisiert pane mit dir*1.526f
                    Window(pane,1.034f,1.079f,.772f,red,false);  // ↳ Ruft Window auf
                    foreach(float jamb in new[]{-.519f,.519f}){  // ↳ Verarbeitet jedes jamb aus new[]{-.519f,.519f}
                        Box(pane+jamb,1.034f,.141f,.059f,.858f,.054f,Vary(chalk,.13f));  // ↳ Ruft Box auf
                        for(int j=0;j<2;j++)Box(pane+jamb,.797f+.452f*j,.171f,.048f,.058f,.024f,iron,Coat.Iron);  // ↳ Wiederholt den Schritt, solange j<2
                    }  // ↳ Ende von Schleife über new[]{-.519f,.519f}
                    if(side>0&&dir<0){  // ↳ Führt den Zweig aus, wenn side>0&&dir<0
                        Climber(-2.246f,1.72f,1,new("f9d8bd"));  // ↳ Ruft Climber auf
                        Climber(-1.961f,.89f,1,new("ffc4b7"));  // ↳ Ruft Climber auf
                    }  // ↳ Ende von Bedingung side>0&&dir<0
                }  // ↳ Ende von Schleife über new[]{-1,1}
                Box(0,1.795f,.067f,5.17f,.11f,.083f,trim);  // ↳ Ruft Box auf
                if(side>0)ZincPail(new(-1.414f,0,.343f));  // ↳ Ruft ZincPail mit new(-1.414f,0,.343f) auf, falls side>0
                Box(0,.266f,.081f,5.195f,.143f,.111f,old);  // ↳ Ruft Box auf
                if(side<0){  // ↳ Führt den Zweig aus, wenn side<0
                    Box(0,.958f,.064f,1.097f,1.276f,.045f,trim);  // ↳ Ruft Box auf
                    for(int i=-2;i<=2;i++)Box(i*.195f,.938f,.091f,.19f,1.148f,.042f,Vary(timber));  // ↳ Wiederholt den Schritt, solange i<=2
                    foreach(float y in new[]{.501f,1.42f})Box(-.346f,y,.124f,.373f,.056f,.032f,iron,Coat.Iron);  // ↳ Verarbeitet jedes y aus new[]{.501f,1.42f}
                    Box(.344f,.947f,.137f,.178f,.077f,.033f,brass,Coat.Iron);  // ↳ Ruft Box auf
                }  // ↳ Ende von Bedingung side<0
            }  // ↳ Ende von Schleife über new[]{-1,1}
            Face(0,CoopRidge);  // ↳ Ruft Face auf
            Roof(CoopSpan,1.73f,eave,CoopRise,slate,true,true,true);  // ↳ Ruft Roof auf
            // Raised sliding pop door, open hatch and a cleated ramp.
            Face(0,front);  // ↳ Ruft Face auf
            Box(0,.66f,.075f,.603f,.664f,.077f,new Color("211a14"));  // ↳ Ruft Box auf
            for(int j=-2;j<=2;j++)Box(j*.11f,1.346f,.1f,.106f,.647f,.045f,Vary(oak));  // ↳ Wiederholt den Schritt, solange j<=2
            foreach(int side in new[]{-1,1}){  // ↳ Verarbeitet jedes side aus new[]{-1,1}
                Box(side*.327f,.991f,.125f,.081f,1.386f,.076f,trim);  // ↳ Ruft Box auf
                Box(0,1.344f+side*.237f,.144f,.545f,.073f,.05f,timber);  // ↳ Ruft Box auf
                Box(side*.197f,1.344f+side*.237f,.183f,.131f,.052f,.026f,iron,Coat.Iron);  // ↳ Ruft Box auf
                Turn(new(side*.392f,1.531f,.182f),new(side*.392f,1.64f,.182f),.019f,.019f,zinc,Coat.Iron,8);  // ↳ Ruft Turn auf
            }  // ↳ Ende von Schleife über new[]{-1,1}
            Vector3 slope=new(0,-.303f,.568f),normal=new Vector3(0,.568f,.303f).Normalized();  // ↳ Legt slope, normal vom Typ Vector3 an
            Vector3 start=new(0,.309f,.123f);  // ↳ Initialisiert start mit eine neue Instanz mit (0,.309f,.123f)
            Prism(start+slope*.5f,X*.328f,normal*.027f,slope*.5f,oak,Coat.Timber);  // ↳ Ruft Prism auf
            for(int i=1;i<=5;i++)  // ↳ Wiederholt den Schritt, solange i<=5
                Prism(start+slope*(i/6f)+normal*.043f,X*.314f,normal*.019f,slope*.036f,timber,Coat.Timber);  // ↳ Ruft Prism auf
            // Thin dark mesh leaves the birds in view at grazing camera angles.
            void RunFence(float span,int bays,int sharedEnd=0)  // ↳ Definiert die lokale Funktion RunFence
            {  // ↳ Beginn von RunFence
                for(int i=0;i<=bays;i++){  // ↳ Wiederholt den Schritt, solange i<=bays
                    if(sharedEnd<0&&i==0||sharedEnd>0&&i==bays)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls sharedEnd<0&&i==0||sharedEnd>0&&i==bays
                    float post=span*((float)i/bays-.5f);  // ↳ Initialisiert post mit span*((float)i/bays-.5f)
                    Box(post,.455f,0,.098f,.91f,.103f,Vary(oak));  // ↳ Ruft Box auf
                    Box(post,.924f,0,.108f,.041f,.111f,old);  // ↳ Ruft Box auf
                }  // ↳ Ende von Zählschleife
                foreach(float y in new[]{.101f,.817f})Box(0,y,-.028f,span,.079f,.066f,timber);  // ↳ Verarbeitet jedes y aus new[]{.101f,.817f}
                var wire=new Color("636657");  // ↳ Initialisiert wire mit ein neues Objekt vom Typ Color
                for(int i=1;i<6;i++)Box(0,.097f+i*.119f,.01f,span,.009f,.009f,wire,Coat.Iron);  // ↳ Wiederholt den Schritt, solange i<6
                int wires=(int)MathF.Ceiling(span/.128f);  // ↳ Initialisiert wires mit (int)MathF.Ceiling(span/.128f)
                for(int i=1;i<wires;i++)Box(span*((float)i/wires-.5f),.454f,.013f,.009f,.711f,.009f,wire,Coat.Iron);  // ↳ Wiederholt den Schritt, solange i<wires
            }  // ↳ Ende von RunFence
            foreach(int side in new[]{-1,1}){  // ↳ Verarbeitet jedes side aus new[]{-1,1}
                Face(side*2.88f,0,side);RunFence(4.79f,4);  // ↳ Ruft Face auf
                Face(side*2.70f,-2.371f,2);RunFence(.36f,1,-side);  // ↳ Ruft Face auf
                Face(side*1.829f,2.37f);RunFence(2.102f,2,side);  // ↳ Ruft Face auf
            }  // ↳ Ende von Schleife über new[]{-1,1}
            Face(0,2.37f);  // ↳ Ruft Face auf
            for(int j=-5;j<=5;j++)  // ↳ Wiederholt den Schritt, solange j<=5
                Box(j*.127f,.418f,0,.093f,.758f,.055f,Vary(oak));  // ↳ Ruft Box auf
            foreach(float y in new[]{.191f,.727f}){  // ↳ Verarbeitet jedes y aus new[]{.191f,.727f}
                Box(0,y,.051f,1.368f,.097f,.056f,old);  // ↳ Ruft Box auf
                Box(-.604f,y,.092f,.371f,.052f,.029f,iron,Coat.Iron);  // ↳ Ruft Box auf
            }  // ↳ Ende von Schleife über new[]{.191f,.727f}
            Beam(new(-.643f,.229f,.052f),new(.642f,.688f,.052f),.086f,.056f,timber);  // ↳ Ruft Beam auf
            Box(.668f,.726f,.097f,.269f,.044f,.035f,brass,Coat.Iron);  // ↳ Ruft Box auf
            Face();  // ↳ Ruft Face auf
        }  // ↳ Ende von Coop

        public void PreservingHouse()  // ↳ Definiert die Aktion PreservingHouse
        {  // ↳ Beginn von PreservingHouse
            const float width=4.236f,depth=2.662f,eave=2.505f,rise=1.245f;  // ↳ Legt width, depth, eave, rise vom Typ float an
            var plaster=new Color("f0f3e8");  // ↳ Initialisiert plaster mit ein neues Objekt vom Typ Color
            var paint=new Color("416860");  // ↳ Initialisiert paint mit ein neues Objekt vom Typ Color
            var clay=new Color("49616c");  // ↳ Initialisiert clay mit ein neues Objekt vom Typ Color
            Box(0,eave/2,0,width,eave,depth,plaster,Coat.Lime);  // ↳ Ruft Box auf
            Foundation(width,depth,.478f);  // ↳ Ruft Foundation auf
            foreach(int side in new[]{-1,1}){  // ↳ Verarbeitet jedes side aus new[]{-1,1}
                Face(side*width*.5f,0,side);  // ↳ Ruft Face auf
                Panel(Coat.Lime,plaster,Z,new(-depth/2,eave,0),new(depth/2,eave,0),new(0,eave+rise,0));  // ↳ Ruft Panel auf
                foreach(int end in new[]{-1,1}){  // ↳ Verarbeitet jedes end aus new[]{-1,1}
                    float x=end*depth/2;  // ↳ Initialisiert x mit end*depth/2
                    for(int course=0;course<14;course++){  // ↳ Wiederholt den Schritt, solange course<14
                        float brick=course%2==0?.317f:.143f;  // ↳ Initialisiert brick mit je nach course%2==0 entweder .317f oder .143f
                        Box(x-end*(brick*.5f-.048f),.55f+course*.138f,.028f,brick,.126f,.137f,Vary(clay),Coat.Lime);  // ↳ Ruft Box auf
                        Box(x,.55f+course*.138f,.129f-brick*.5f,.113f,.126f,.347f-brick*.46f,Vary(clay),Coat.Lime);  // ↳ Ruft Box auf
                    }  // ↳ Ende von Zählschleife
                    Beam(new(x,eave,.058f),new(0,eave+rise*.86f,.058f),.113f,.089f,timber);  // ↳ Ruft Beam auf
                }  // ↳ Ende von Schleife über new[]{-1,1}
                Box(0,eave-.07f,.05f,depth+.13f,.114f,.108f,old);  // ↳ Ruft Box auf
                Window(0,1.434f,1.004f,1.149f,paint,true);  // ↳ Ruft Window auf
                Window(0,2.934f,.521f,.416f,paint,false);  // ↳ Ruft Window auf
            }  // ↳ Ende von Schleife über new[]{-1,1}
            Face(0,-depth/2,2);  // ↳ Ruft Face auf
            Window(-.996f,1.455f,1.177f,.945f,paint,false);  // ↳ Ruft Window auf
            Window(.996f,1.455f,1.177f,.945f,paint,false);  // ↳ Ruft Window auf
            Face();  // ↳ Ruft Face auf
            Roof(4.765f,3.456f,eave,rise,clay);  // ↳ Ruft Roof auf
            Chimney(-1.154f,-.68f,2.716f);  // ↳ Ruft Chimney auf
            Face(0,depth/2);  // ↳ Ruft Face auf
            Door(2.065f,1.027f,paint,true);  // ↳ Ruft Door auf
            Window(-1.321f,1.47f,.932f,1.041f,paint,false,true);  // ↳ Ruft Window auf
            GardenPot(-1.085f,.373f,new Color("e7a434"));  // ↳ Ruft GardenPot auf
            // Copper canopy, folded seams and timber brackets.
            Vector3 top=new(0,2.406f,.028f),slope=new(0,-.215f,.587f);  // ↳ Legt top, slope vom Typ Vector3 an
            Prism(top+slope*.5f,X*.78f,Y*.033f,slope*.5f,paint,Coat.Iron);  // ↳ Ruft Prism auf
            for(int j=-2;j<=2;j++){  // ↳ Wiederholt den Schritt, solange j<=2
                var seam=top+X*(j*.365f)+Y*.037f;  // ↳ Initialisiert seam mit top+X*(j*.365f)+Y*.037f
                Beam(seam,seam+slope,.02f,.017f,Tone(paint,1.32f),Coat.Iron);  // ↳ Ruft Beam auf
            }  // ↳ Ende von Zählschleife
            Box(0,2.176f,.611f,1.58f,.073f,.048f,Tone(paint,1.15f),Coat.Iron);  // ↳ Ruft Box auf
            foreach(int side in new[]{-1,1})  // ↳ Verarbeitet jedes side aus new[]{-1,1}
                Beam(new(.67f*side,1.919f,.052f),new(.67f*side,2.172f,.521f),.052f,.052f,timber);  // ↳ Ruft Beam auf
            // Empty stoneware and glass jars on an open drying rack. No saleable stock here.
            const float centre=1.307f;  // ↳ Initialisiert centre mit 1.307f
            Box(centre,1.464f,.031f,1.18f,1.442f,.096f,shadow);  // ↳ Ruft Box auf
            foreach(int side in new[]{-1,1})Box(centre+side*.597f,1.466f,.166f,.079f,1.456f,.284f,paint);  // ↳ Verarbeitet jedes side aus new[]{-1,1}
            for(int row=0;row<=3;row++){  // ↳ Wiederholt den Schritt, solange row<=3
                float y=.776f+row*.461f;  // ↳ Initialisiert y mit .776f+row*.461f
                Box(centre,y,.191f,1.312f,.072f,.352f,Vary(oak));  // ↳ Ruft Box auf
                if(row==3)break;  // ↳ Verlässt den aktuellen Fall oder die Schleife, falls row==3
                for(int i=-2;i<=2;i++){  // ↳ Wiederholt den Schritt, solange i<=2
                    Vector3 p=new(centre+i*.209f,y+.036f,.215f);  // ↳ Initialisiert p mit eine neue Instanz mit (centre+i*.209f,y+.036f,.215f)
                    float h=Rand(.144f,.217f);  // ↳ Initialisiert h mit Rand(.144f,.217f)
                    Color c=(row+i)%3==0?chalk:new Color("94ada1");  // ↳ Initialisiert c mit je nach (row+i)%3==0 entweder chalk oder new Color…
                    Turn(p,p+Y*h,.071f,.082f,c,Coat.Lime,9,false);  // ↳ Ruft Turn auf
                    Turn(p+Y*h,p+Y*(h+.042f),.082f,.057f,c,Coat.Lime,9,false);  // ↳ Ruft Turn auf
                    Turn(p+Y*(h+.042f),p+Y*(h+.082f),.057f,.061f,c,Coat.Lime,9);  // ↳ Ruft Turn auf
                    Turn(p+Y*(h+.082f),p+Y*(h+.084f),.048f,.048f,old,Coat.Lime,9);  // ↳ Ruft Turn auf
                }  // ↳ Ende von Zählschleife
            }  // ↳ Ende von Zählschleife
            Face();  // ↳ Ruft Face auf
        }  // ↳ Ende von PreservingHouse
        void WellRing()  // ↳ Definiert die Aktion WellRing
        {  // ↳ Beginn von WellRing
            // The damp plinth extends below the graded terrain, including the downhill lip.
            Box(0,-.076f,.017f,1.708f,.222f,1.738f,new("5f6055"),Coat.Mineral);  // ↳ Ruft Box auf
            Box(0,.053f,.017f,1.725f,.08f,1.756f,concrete,Coat.Mineral);  // ↳ Ruft Box auf
            for(int i=-1;i<=1;i+=2){  // ↳ Wiederholt den Schritt, solange i<=1
                Box(.841f*i,.095f,.017f,.04f,.008f,1.70f,new("9e9989"),Coat.Mineral);  // ↳ Ruft Box auf
                Box(0,.095f,.878f*i+.017f,1.71f,.008f,.025f,new("9e9989"),Coat.Mineral);  // ↳ Ruft Box auf
            }  // ↳ Ende von Zählschleife
            Box(0,.11f,.097f,1.148f,.072f,1.251f,graphite,Coat.Iron);  // ↳ Ruft Box auf
            Box(0,.257f,.291f,.94f,.207f,1.069f,new("3f5659"),Coat.Iron);  // ↳ Ruft Box auf
            for(int i=-1;i<=1;i+=2){  // ↳ Wiederholt den Schritt, solange i<=1
                Box(.498f*i,.322f,.29f,.112f,.397f,1.148f,concrete,Coat.Mineral);  // ↳ Ruft Box auf
                Box(0,.322f,.29f+.537f*i,.906f,.397f,.079f,concrete,Coat.Mineral);  // ↳ Ruft Box auf
            }  // ↳ Ende von Zählschleife
            // A rolled rim, short rails and a trapped drain under the strainer.
            var edge=new Color("565040");  // ↳ Initialisiert edge mit ein neues Objekt vom Typ Color
            for(int i=-1;i<=1;i+=2){  // ↳ Wiederholt den Schritt, solange i<=1
                Box(i*.482f,.522f,.29f,.119f,.024f,1.161f,edge,Coat.Flagstone);  // ↳ Ruft Box auf
                Box(0,.522f,.29f+.537f*i,.863f,.024f,.086f,edge,Coat.Flagstone);  // ↳ Ruft Box auf
                Box(0,.368f,.304f+.418f*i,.911f,.023f,.039f,iron,Coat.Iron);  // ↳ Ruft Box auf
                Box(i*.44f,.414f,.292f,.007f,.105f,1.001f,new("666251"),Coat.Mineral);  // ↳ Ruft Box auf
            }  // ↳ Ende von Zählschleife
            Turn(new(0,.358f,.32f),new(0,.369f,.32f),.181f,.172f,graphite,Coat.Iron,24);  // ↳ Ruft Turn auf
            Turn(new(0,.369f,.32f),new(0,.37f,.32f),.149f,.149f,new("151f1d"),Coat.Iron,24);  // ↳ Ruft Turn auf
            // Drain grate, no water is taken from the player's stock to dress the model.
            for(int j=-7;j<=7;j++)  // ↳ Wiederholt den Schritt, solange j<=7
                Box(j*.057f,.379f,.304f,.033f,.021f,.948f,aluminium,Coat.Iron);  // ↳ Ruft Box auf
        }  // ↳ Ende von WellRing
        public void Well()  // ↳ Definiert die Aktion Well
        {  // ↳ Beginn von Well
            WellRing();  // ↳ Ruft WellRing auf
            var enamel=new Color("2c6058");  // ↳ Initialisiert enamel mit ein neues Objekt vom Typ Color
            var stem=new Vector3(0,0,-.469f);  // ↳ Initialisiert stem mit ein neues Objekt vom Typ Vector3
            Turn(stem+Y*.085f,stem+Y*.182f,.287f,.283f,graphite,Coat.Iron,24);  // ↳ Ruft Turn auf
            Turn(stem+Y*.18f,stem+Y*.285f,.228f,.179f,enamel,Coat.Iron,24);  // ↳ Ruft Turn auf
            for(int i=0;i<8;i++){  // ↳ Wiederholt den Schritt, solange i<8
                var foot=stem+Y*.181f+X.Rotated(Y,i*Mathf.Tau/8)*.248f;  // ↳ Initialisiert foot mit stem+Y*.181f+X.Rotated(Y,i*Mathf.Tau/8)*…
                Turn(foot,foot+Y*.022f,.021f,.02f,brass,Coat.Iron,6);  // ↳ Ruft Turn auf
                Turn(foot+Y*.022f,foot+Y*.032f,.012f,.011f,graphite);  // ↳ Ruft Turn auf
            }  // ↳ Ende von Zählschleife
            var tube=WellTube;  // ↳ Initialisiert tube mit WellTube
            var one=Y*.88f;  // ↳ Initialisiert one mit Y*.88f
            Box(tube.X,tube.Y+.44f,tube.Z-.026f,.126f,.932f,.018f,chalk,Coat.Iron);  // ↳ Ruft Box auf
            for(int i=0;i<=12;i++)  // ↳ Wiederholt den Schritt, solange i<=12
                Box(tube.X-.042f,tube.Y+i*.88f/12,tube.Z-.014f,i%2==0?.038f:.019f,.006f,.006f,graphite,Coat.Iron);  // ↳ Ruft Box auf
            foreach(var end in new[]{tube,tube+one}){  // ↳ Verarbeitet jedes end aus new[]{tube,tube+one}
                Turn(new(0,end.Y,-.469f),end,.032f,.032f,enamel);  // ↳ Ruft Turn auf
                Turn(end-Y*.031f,end+Y*.031f,.034f,.034f,brass,Coat.Iron,12);  // ↳ Ruft Turn auf
            }  // ↳ Ende von Schleife über new[]{tube,tube+one}
            Turn(tube,tube+one,.023f,.023f,reflect,Coat.Glass,12,false);  // ↳ Ruft Turn auf
            Turn(stem+Y*.271f,stem+Y*1.49f,.165f,.137f,enamel,Coat.Iron,24);  // ↳ Ruft Turn auf
            foreach(float y in new[]{.288f,1.091f,1.381f,1.491f})  // ↳ Verarbeitet jedes y aus new[]{.288f,1.091f,1.381f,1.491f}
                Turn(stem+Y*y,stem+Y*(y+.047f),.181f,.181f,aluminium,Coat.Iron,16);  // ↳ Ruft Turn auf
            var head=stem+Y*1.54f;  // ↳ Initialisiert head mit stem+Y*1.54f
            Turn(head,head+Y*.158f,.14f,.086f,enamel,Coat.Iron,20);  // ↳ Ruft Turn auf
            Turn(head-Z*.151f,head+Z*.151f,.081f,.081f,graphite,Coat.Iron,16);  // ↳ Ruft Turn auf
            Turn(head+Z*.151f,head+Z*.174f,.056f,.048f,brass,Coat.Iron,6);  // ↳ Ruft Turn auf
            Turn(head+Z*.174f,head+Z*.186f,.029f,.029f,graphite);  // ↳ Ruft Turn auf
            Turn(head+Y*.158f,head+Y*.198f,.094f,.072f,graphite,Coat.Iron,20);  // ↳ Ruft Turn auf
            var elbow=WellLip+Y*.151f;  // ↳ Initialisiert elbow mit WellLip+Y*.151f
            Turn(stem+Y*1.278f,elbow,.084f,.054f,aluminium);  // ↳ Ruft Turn auf
            Turn(elbow+Y*.036f,WellLip,.057f,.057f,aluminium);  // ↳ Ruft Turn auf
            Turn(WellLip+Y*.025f,WellLip,.062f,.062f,brass);  // ↳ Ruft Turn auf
            Turn(WellLip,WellLip-Y*.003f,.044f,.044f,graphite);  // ↳ Ruft Turn auf
            Turn(stem+Y*.866f,elbow-Z*.244f,.028f,.023f,enamel,Coat.Iron);  // ↳ Ruft Turn auf
            var lever=head+new Vector3(.384f,-.176f,0);  // ↳ Initialisiert lever mit head+new Vector3(.384f,-.176f,0)
            Turn(head,lever,.058f,.044f,graphite);  // ↳ Ruft Turn auf
            Turn(lever,lever+new Vector3(.32f,-.358f,0),.044f,.031f,graphite);  // ↳ Ruft Turn auf
            var grip=new Vector3(.675f,1.034f,-.469f);  // ↳ Initialisiert grip mit ein neues Objekt vom Typ Vector3
            var axis=new Vector3(.165f,-.187f,0);  // ↳ Initialisiert axis mit ein neues Objekt vom Typ Vector3
            Turn(grip,grip+axis,.044f,.044f,new("a37545"),Coat.Joinery,16);  // ↳ Ruft Turn auf
            foreach(var tip in new[]{grip,grip+axis})  // ↳ Verarbeitet jedes tip aus new[]{grip,grip+axis}
                Turn(tip-axis*.048f,tip+axis*.048f,.047f,.047f,brass,Coat.Iron,16);  // ↳ Ruft Turn auf
        }  // ↳ Ende von Well
        public void Glasshouse()  // ↳ Definiert die Aktion Glasshouse
        {  // ↳ Beginn von Glasshouse
            float w=GlassWidth,d=GlassDepth,h=GlassEave;  // ↳ Legt w, d, h vom Typ float an
            float a=w*.5f,b=d*.5f,ridge=h+GlassRise;  // ↳ Legt a, b, ridge vom Typ float an
            var frame=new Color("38574b");  // ↳ Initialisiert frame mit ein neues Objekt vom Typ Color
            var glazing=new Color("9fcacc");  // ↳ Initialisiert glazing mit ein neues Objekt vom Typ Color
            Foundation(w-.082f,d-.082f,.296f);  // ↳ Ruft Foundation auf
            Box(0,.139f,0,w,.278f,d,new Color("5b4330"),Coat.Lime);  // ↳ Ruft Box auf
            Box(0,.062f,b+.171f,1.067f,.154f,.348f,new Color("948577"),Coat.Flagstone);  // ↳ Ruft Box auf
            for(int edge=0;edge<2;edge++){  // ↳ Wiederholt den Schritt, solange edge<2
                float side=edge==0?1:-1;  // ↳ Initialisiert side mit je nach edge==0 entweder 1 oder -1
                float z=b*side,x=a*side;  // ↳ Legt z, x vom Typ float an
                if(side<0)Box(0,.328f,z,w,.093f,.092f,frame,Coat.Iron);  // ↳ Ruft Box auf, falls side<0
                else foreach(int k in new[]{-1,1})  // ↳ Führt den Alternativzweig aus
                    Box(k*(a+.46f)/2,.328f,z,a-.46f,.093f,.092f,frame,Coat.Iron);  // ↳ Ruft Box auf
                Box(0,h,z,w,.072f,.083f,frame,Coat.Iron);  // ↳ Ruft Box auf
                if(side<0)Box(0,1.212f,z,w,.051f,.059f,frame,Coat.Iron);  // ↳ Ruft Box auf, falls side<0
                else foreach(int k in new[]{-1,1})  // ↳ Führt den Alternativzweig aus
                    Box(k*(a+.46f)/2,1.212f,z,a-.46f,.051f,.059f,frame,Coat.Iron);  // ↳ Ruft Box auf
                Box(x,.328f,0,.092f,.093f,d,frame,Coat.Iron);  // ↳ Ruft Box auf
                Box(x,h,0,.088f,.088f,d,frame,Coat.Iron);  // ↳ Ruft Box auf
                Box(x,1.206f,0,.061f,.063f,d,frame,Coat.Iron);  // ↳ Ruft Box auf
                Beam(new(x,.323f,z),new(x,h,0),.046f,.053f,frame,Coat.Iron);  // ↳ Ruft Beam auf
                for(int i=0;i<=8;i++){  // ↳ Wiederholt den Schritt, solange i<=8
                    float u=-a+w*i/8f;  // ↳ Initialisiert u mit -a+w*i/8f
                    if(side<0||i!=4)Box(u,h/2,z,.046f,h,.061f,frame,Coat.Iron);  // ↳ Ruft Box auf, falls side<0||i!=4
                    var end=side>0&&i==2?new Vector3(u,h+GlassRise*.5f,z*.5f):new Vector3(u,ridge,0);  // ↳ Initialisiert end mit je nach side>0&&i==2 entweder new Vector3(u,h… oder new Vector3(u…
                    Beam(new(u,h,z),end,.047f,.056f,frame,Coat.Iron);  // ↳ Ruft Beam auf
                }  // ↳ Ende von Zählschleife
                for(int j=-2;j<=2;j++){  // ↳ Wiederholt den Schritt, solange j<=2
                    float u=b*j/3f;  // ↳ Initialisiert u mit b*j/3f
                    float top=h+(1-Math.Abs(j)/3f)*GlassRise;  // ↳ Initialisiert top mit h+(1-Math.Abs(j)/3f)*GlassRise
                    Box(x,top/2,u,.057f,top,.046f,frame,Coat.Iron);  // ↳ Ruft Box auf
                }  // ↳ Ende von Zählschleife
                Box(0,(h+ridge)/2,z*.5f,w,.054f,.062f,frame,Coat.Iron);  // ↳ Ruft Box auf
                // Individually bowed panes between actual rails. The two missing
                // upper bays are occupied only by the hinged sash in Conservatory.
                for(int i=0;i<8;i++){  // ↳ Wiederholt den Schritt, solange i<8
                    float l=-a+i*Bay,r=l+Bay;  // ↳ Legt l, r vom Typ float an
                    if(side>0&&i==3)r=-.47f;  // ↳ Setzt r auf -.47f, falls side>0&&i==3
                    if(side>0&&i==4)l=.47f;  // ↳ Setzt l auf .47f, falls side>0&&i==4
                    for(int tier=0;tier<2;tier++){  // ↳ Wiederholt den Schritt, solange tier<2
                        float bottom=tier==0?.336f:1.212f,top=tier==0?1.212f:h;  // ↳ Legt bottom, top vom Typ float an
                        Panel(Coat.Glass,glazing,Z*side,new(l,bottom,z),new(r,bottom,z),new(r,top,z),new(l,top,z));  // ↳ Ruft Panel auf
                        if(tier==1&&side>0&&i is 1 or 2)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls tier==1&&side>0&&i is 1 or 2
                        float start=tier*.5f,end=start+.5f;  // ↳ Legt start, end vom Typ float an
                        Vector3 RoofPoint(float dx,float t)=>new(dx,h+GlassRise*t,z*(1-t));  // ↳ Definiert die lokale Funktion RoofPoint
                        float first=-a+i*Bay;  // ↳ Initialisiert first mit -a+i*Bay
                        Panel(Coat.Glass,glazing,Y,RoofPoint(first,start),RoofPoint(first+Bay,start),  // ↳ Ruft Panel auf
                            RoofPoint(first+Bay,end),RoofPoint(first,end));  // ↳ Übergibt RoofPoint(first+Bay,end)
                    }  // ↳ Ende von Zählschleife
                }  // ↳ Ende von Zählschleife
                for(int j=-3;j<3;j++){  // ↳ Wiederholt den Schritt, solange j<3
                    float lo=b*j/3f,hi=b*(j+1)/3f;  // ↳ Legt lo, hi vom Typ float an
                    Panel(Coat.Glass,glazing,X*side,new(x,.336f,lo),new(x,.336f,hi),new(x,h,hi),new(x,h,lo));  // ↳ Ruft Panel auf
                    var topLo=new Vector3(x,h+GlassRise*(1-Math.Abs(j)/3f),lo);  // ↳ Initialisiert topLo mit ein neues Objekt vom Typ Vector3
                    var topHi=new Vector3(x,h+GlassRise*(1-Math.Abs(j+1)/3f),hi);  // ↳ Initialisiert topHi mit ein neues Objekt vom Typ Vector3
                    if(j==-3||j==2)  // ↳ Ruft Panel auf, falls j==-3||j==2
                        Panel(Coat.Glass,glazing,X*side,new(x,h,lo),new(x,h,hi),j==-3?topHi:topLo);  // ↳ Ruft Panel auf
                    else Panel(Coat.Glass,glazing,X*side,new(x,h,lo),new(x,h,hi),topHi,topLo);  // ↳ Führt den Alternativzweig aus
                }  // ↳ Ende von Zählschleife
                if(side>0)Box(-2*Bay+.364f,h+GlassRise*.5f-.037f,z*.5f,.054f,.062f,.052f,aluminium,Coat.Iron);  // ↳ Ruft Box auf, falls side>0
                Bench(1.546f*side,b,frame);  // ↳ Ruft Bench auf
                GlassDrain((int)side,frame);  // ↳ Ruft GlassDrain auf
            }  // ↳ Ende von Zählschleife
            Box(0,ridge,0,w,.105f,.131f,frame,Coat.Iron);  // ↳ Ruft Box auf
            RidgeCover();  // ↳ Ruft RidgeCover auf
            foreach(int k in new[]{-1,1})Box(.476f*k,1.203f,b,.042f,1.816f,.068f,frame,Coat.Iron);  // ↳ Verarbeitet jedes k aus new[]{-1,1}
            Box(-.524f,2.128f,b+.033f,2.176f,.045f,.055f,aluminium,Coat.Iron);  // ↳ Ruft Box auf
            Box(-.524f,.304f,b+.042f,2.176f,.021f,.067f,graphite,Coat.Iron);  // ↳ Ruft Box auf
        }  // ↳ Ende von Glasshouse
        public void Lamp()  // ↳ Definiert die Aktion Lamp
        {  // ↳ Beginn von Lamp
            float x=LampOffset;  // ↳ Hält Mast und Bodenausschnitt an derselben Stelle.
            void Ring(float lo,float hi,float r,float end,Color c)=>Turn(new(x,lo,0),new(x,hi,0),r,end,c,Coat.Iron,12);  // ↳ Definiert die lokale Funktion Ring
            Ring(0,.091f,LampRadius,LampRadius,graphite);  // ↳ Ruft Ring auf
            Ring(.091f,.448f,.098f,.082f,graphite);  // ↳ Ruft Ring auf
            Ring(.448f,2.658f,.069f,.046f,graphite);  // ↳ Ruft Ring auf
            Ring(.464f,.482f,.083f,.083f,aluminium);  // ↳ Ruft Ring auf
            Box(.174f,2.649f,0,.634f,.096f,.203f,graphite,Coat.Iron);  // ↳ Ruft Box auf
            Box(.28f,2.589f,0,.368f,.027f,.152f,aluminium,Coat.Iron);  // ↳ Ruft Box auf
        }  // ↳ Ende von Lamp
        public void Stall(bool village)  // ↳ Definiert die Aktion Stall
        {  // ↳ Beginn von Stall
            float w=village?4.947f:2.95f,d=village?2.798f:1.829f;  // ↳ Legt w, d vom Typ float an
            float a=w/2-.224f,b=d/2-.207f;  // ↳ Legt a, b vom Typ float an
            Color canopy=new(village?"178881":"305e6a");  // ↳ Initialisiert canopy mit eine neue Instanz mit (village?"178881":"305e6a")
            // Single tensioned, pitched canopy on a powder-coated aluminium stand.
            foreach(int side in new[]{-1,1}){  // ↳ Verarbeitet jedes side aus new[]{-1,1}
                foreach(int end in new[]{-1,1}){  // ↳ Verarbeitet jedes end aus new[]{-1,1}
                    float x=side*a,z=end*b;  // ↳ Legt x, z vom Typ float an
                    Box(x,1.13f,z,.087f,2.26f,.087f,graphite,Coat.Iron);  // ↳ Ruft Box auf
                    Box(x,.116f,z,.118f,.232f,.118f,aluminium,Coat.Iron);  // ↳ Ruft Box auf
                    Beam(new(x,1.929f,z),new(x-side*.321f,2.223f,z),.052f,.055f,graphite,Coat.Iron);  // ↳ Ruft Beam auf
                }  // ↳ Ende von Schleife über new[]{-1,1}
                Box(0,2.224f,b*side,w-.041f,.111f,.086f,graphite,Coat.Iron);  // ↳ Ruft Box auf
                Box(side*a,2.224f,0,.092f,.103f,d-.152f,graphite,Coat.Iron);  // ↳ Ruft Box auf
            }  // ↳ Ende von Schleife über new[]{-1,1}
            Vector3 Cloth(float x,float t)=>new(x,2.297f+.178f*t,d*(t-.5f));  // ↳ Definiert die lokale Funktion Cloth
            Vector3 Flap(float t)=>Cloth((t-.5f)*w,1)-Y*.239f;  // ↳ Definiert die lokale Funktion Flap
            Panel(Coat.Lime,canopy,Y,Cloth(-w/2,0),Cloth(w/2,0),Cloth(w/2,1),Cloth(-w/2,1));  // ↳ Ruft Panel auf
            Box(0,2.266f,0,w,.053f,d-.011f,canopy,Coat.Lime);  // ↳ Ruft Box auf
            foreach(int side in new[]{-1,1}){  // ↳ Verarbeitet jedes side aus new[]{-1,1}
                float x=side*w/2;  // ↳ Initialisiert x mit side*w/2
                Panel(Coat.Lime,canopy,X*side,Cloth(x,0)-Y*.06f,Cloth(x,1)-Y*.239f,Cloth(x,1),Cloth(x,0));  // ↳ Ruft Panel auf
            }  // ↳ Ende von Schleife über new[]{-1,1}
            Panel(Coat.Lime,canopy,Z,Flap(0),Flap(1),Cloth(w/2,1),Cloth(-w/2,1));  // ↳ Ruft Panel auf
            Box(0,2.243f,d*.5f,w,.031f,.029f,new("f4c27a"),Coat.Lime);  // ↳ Ruft Box auf
            float span=2*a-.26f,zTable=b-.267f;  // ↳ Legt span, zTable vom Typ float an
            Box(0,.784f,zTable,span+.139f,.078f,.804f,oak);  // ↳ Ruft Box auf
            foreach(int dir in new[]{-1,1}){  // ↳ Verarbeitet jedes dir aus new[]{-1,1}
                float x=(span/2-.068f)*dir;  // ↳ Initialisiert x mit (span/2-.068f)*dir
                Box(x,.38f,zTable,.094f,.76f,.665f,old);  // ↳ Ruft Box auf
                Box(0,.382f,zTable-.268f,span,.114f,.081f,timber);  // ↳ Ruft Box auf
            }  // ↳ Ende von Schleife über new[]{-1,1}
            int boards=(int)MathF.Ceiling(span/.179f);  // ↳ Initialisiert boards mit (int)MathF.Ceiling(span/.179f)
            for(int i=0;i<boards;i++)  // ↳ Wiederholt den Schritt, solange i<boards
                Box(span*((i+.5f)/boards-.5f),.42f,zTable+.302f,span/boards-.008f,.716f,.048f,Vary(timber));  // ↳ Ruft Box auf
            Box(0,.173f,zTable+.336f,span+.065f,.11f,.045f,oak);  // ↳ Ruft Box auf
            Box(0,.703f,zTable+.336f,span+.065f,.101f,.045f,oak);  // ↳ Ruft Box auf
            int boxes=village?6:3;  // ↳ Initialisiert boxes mit je nach village entweder 6 oder 3
            float step=span/boxes;  // ↳ Initialisiert step mit span/boxes
            for(int j=0;j<boxes;j++){  // ↳ Wiederholt den Schritt, solange j<boxes
                float x=step*(j+.5f-boxes*.5f);  // ↳ Initialisiert x mit step*(j+.5f-boxes*.5f)
                float width=step-.044f;  // ↳ Initialisiert width mit step-.044f
                Box(x,.857f,zTable,width,.063f,.604f,shadow);  // ↳ Ruft Box auf
                foreach(int side in new[]{-1,1}){  // ↳ Verarbeitet jedes side aus new[]{-1,1}
                    for(int row=0;row<2;row++){  // ↳ Wiederholt den Schritt, solange row<2
                        Box(x,.903f+.077f*row,zTable+side*.291f,width,.066f,.032f,oak);  // ↳ Ruft Box auf
                        Box(x+side*(width*.5f-.019f),.933f,zTable,.038f,.186f,.564f,timber);  // ↳ Ruft Box auf
                    }  // ↳ Ende von Zählschleife
                }  // ↳ Ende von Schleife über new[]{-1,1}
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Stall
        public void Fence()  // ↳ Definiert die Aktion Fence
        {  // ↳ Beginn von Fence
            foreach(float side in new[]{-1f,1f}){  // ↳ Verarbeitet jedes side aus new[]{-1f,1f}
                float x=.438f*side;  // ↳ Initialisiert x mit .438f*side
                Box(x,.545f,0,.119f,1.09f,.132f,Vary(oak));  // ↳ Ruft Box auf
                Box(x,1.108f,0,.124f,.043f,.134f,old);  // ↳ Ruft Box auf
                foreach(float y in new[]{.394f,.861f})  // ↳ Verarbeitet jedes y aus new[]{.394f,.861f}
                    Turn(new(x,y,.107f),new(x,y,.137f),.017f,.017f,iron,Coat.Iron,6);  // ↳ Ruft Turn auf
            }  // ↳ Ende von Schleife über new[]{-1f,1f}
            foreach(float y in new[]{.394f,.861f})  // ↳ Verarbeitet jedes y aus new[]{.394f,.861f}
                Box(0,y,.098f,.991f,.111f,.064f,timber);  // ↳ Ruft Box auf
        }  // ↳ Ende von Fence
        public void Pump()  // ↳ Definiert die Aktion Pump
        {  // ↳ Beginn von Pump
            // A steel stand raises the barrel above the gravity-fed discharge hose.
            var green=new Color("426353");  // ↳ Initialisiert green mit ein neues Objekt vom Typ Color
            var alloy=new Color("adb3ad");  // ↳ Initialisiert alloy mit ein neues Objekt vom Typ Color
            Box(0,.061f,0,1.89f,.122f,1.72f,stone,Coat.Lime);  // ↳ Ruft Box auf
            foreach(float side in new[]{-1f,1f}){  // ↳ Verarbeitet jedes side aus new[]{-1f,1f}
                Box(-.33f+.351f*side,.226f,-.04f,.107f,.212f,.781f,timber);  // ↳ Ruft Box auf
                Box(-.33f,.336f,-.04f+.32f*side,.966f,.097f,.185f,oak);  // ↳ Ruft Box auf
            }  // ↳ Ende von Schleife über new[]{-1f,1f}
            Vector3 Tank(float y)=>new(-.33f,y,-.04f);  // ↳ Definiert die lokale Funktion Tank
            Wheel(Tank(0),green,Coat.Iron,32,(0,.386f),(.422f,.386f),(.434f,.402f),(.431f,.433f),  // ↳ Ruft Wheel auf
                (.45f,.763f),(.473f,1.17f),(.481f,1.457f),(.469f,1.491f),(.371f,1.532f),(.088f,1.54f));  // ↳ Übergibt (.45f,.763f)
            HoseReel();  // ↳ Ruft HoseReel auf
            foreach(float y in new[]{.411f,.714f,1.28f,1.431f}){  // ↳ Verarbeitet jedes y aus new[]{.411f,.714f,1.28f,1.431f}
                float r=.449f+.051f*(y-.386f);  // ↳ Initialisiert r mit .449f+.051f*(y-.386f)
                Turn(Tank(y),Tank(y+.049f),r,r,zinc,Coat.Iron,24);  // ↳ Ruft Turn auf
            }  // ↳ Ende von Schleife über new[]{.411f,.714f,1.28f,1…
            Turn(Tank(1.529f),Tank(1.936f),.091f,.091f,alloy,Coat.Iron);  // ↳ Ruft Turn auf
            Turn(Tank(1.932f),Tank(2.223f),.093f,.618f,zinc,Coat.Iron,18,false);  // ↳ Ruft Turn auf
            Turn(Tank(1.942f),Tank(2.223f),.089f,.609f,alloy,Coat.Iron,18,false,true);  // ↳ Ruft Turn auf
            Turn(Tank(2.201f),Tank(2.248f),.631f,.631f,iron,Coat.Iron,18,false);  // ↳ Ruft Turn auf
            Turn(Tank(.535f),new(-.33f,.535f,.686f),.045f,.045f,brass);  // ↳ Ruft Turn auf
            Turn(new(-.33f,.535f,.68f),new(-.33f,.387f,.68f),.048f,.048f,brass);  // ↳ Ruft Turn auf
            Turn(new(-.33f,.535f,.555f),new(-.33f,.647f,.555f),.023f,.023f,zinc);  // ↳ Ruft Turn auf
            Turn(new(-.439f,.647f,.555f),new(-.221f,.647f,.555f),.024f,.024f,new Color("b24837"));  // ↳ Ruft Turn auf
            // Fill spout above the open recovery bowl, connected back to the pump.
            var elbow=TapLip+Y*.128f;  // ↳ Initialisiert elbow mit TapLip+Y*.128f
            Turn(new(.573f,elbow.Y,-.147f),elbow-Z*.533f,.033f,.033f,zinc);  // ↳ Ruft Turn auf
            Turn(elbow-Z*.533f,elbow,.035f,.035f,brass);  // ↳ Ruft Turn auf
            Turn(elbow+Y*.023f,TapLip,.034f,.038f,brass);  // ↳ Ruft Turn auf
            Turn(TapLip+Y*.021f,TapLip,.046f,.046f,zinc);  // ↳ Ruft Turn auf
            Turn(TapLip,TapLip-Y*.003f,.031f,.031f,graphite);  // ↳ Ruft Turn auf
            var sink=ReturnBowl;  // ↳ Initialisiert sink mit ReturnBowl
            Turn(sink-Y*.054f,sink-Y*.232f,.041f,.053f,alloy);  // ↳ Ruft Turn auf
            Turn(sink-Y*.224f,new(.412f,.178f,-.147f),.046f,.046f,zinc);  // ↳ Ruft Turn auf
            Wheel(sink,alloy,Coat.Iron,24,(.043f,-.091f),(.163f,-.019f),(.181f,.038f),(.19f,.04f),(.192f,.051f),  // ↳ Ruft Wheel auf
                (.172f,.051f),(.15f,.003f),(.037f,-.075f));  // ↳ Übergibt (.172f,.051f)
            Turn(sink-Y*.08f,sink-Y*.074f,.04f,.04f,graphite);  // ↳ Ruft Turn auf
            // Controller, distribution pipe and a small tilted photovoltaic panel.
            Turn(new(.573f,.121f,-.147f),new(.573f,1.574f,-.147f),.057f,.057f,zinc);  // ↳ Ruft Turn auf
            Turn(new(.046f,.643f,-.147f),new(.572f,.643f,-.147f),.039f,.039f,iron);  // ↳ Ruft Turn auf
            Turn(new(.412f,.619f,-.147f),new(.412f,.112f,-.147f),.042f,.042f,iron);  // ↳ Ruft Turn auf
            Box(.572f,1.035f,-.037f,.449f,.497f,.213f,alloy,Coat.Iron);  // ↳ Ruft Box auf
            Box(.572f,1.091f,.071f,.316f,.187f,.025f,window,Coat.Iron);  // ↳ Ruft Box auf
            Turn(new(.668f,.884f,.055f),new(.668f,.884f,.1f),.04f,.04f,iron);  // ↳ Ruft Turn auf
            Vector3 centre=new(.575f,1.592f,-.156f);  // ↳ Initialisiert centre mit eine neue Instanz mit (.575f,1.592f,-.156f)
            Vector3 facing=new(0,.8f,.6f), vertical=new(0,.6f,-.8f);  // ↳ Legt facing, vertical vom Typ Vector3 an
            Prism(centre,X*.391f,facing*.035f,vertical*.615f,alloy,Coat.Iron);  // ↳ Ruft Prism auf
            for(int i=0;i<4;i++)for(int j=0;j<6;j++){  // ↳ Wiederholt den Schritt, solange i<4
                var p=centre+X*((i-1.5f)*.181f)+vertical*((j-2.5f)*.191f)+facing*.039f;  // ↳ Initialisiert p mit centre+X*((i-1.5f)*.181f)+vertical*((j-2…
                Prism(p,X*.087f,facing*.011f,vertical*.093f,new Color("283c53"),Coat.Iron);  // ↳ Ruft Prism auf
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Pump
        void Leaf(Vector3 origin,Vector3 tip,float width,Color c){  // ↳ Definiert die Aktion Leaf
            var direction=(tip-origin).Normalized();  // ↳ Initialisiert direction mit (tip-origin).Normalized()
            Lamina(origin,tip,Mathf.Abs(direction.Y)>.89f?Z:Y,width,c,false);  // ↳ Ruft Lamina auf
        }  // ↳ Ende von Leaf
        // A single apple with a recessed stem on the blossom axis. The stall repeats
        // this mesh once per displayed unit, independent of the number of crates.
        void Apple()  // ↳ Definiert die Aktion Apple
        {  // ↳ Beginn von Apple
            ReadOnlySpan<float> radii=[.002f,.044f,.068f,.087f,.093f,.079f,.053f,.025f,.001f];  // ↳ Initialisiert radii mit [.002f,.044f,.068f,.087f,.093f,.079f,.053f…
            ReadOnlySpan<float> levels=[-.092f,-.103f,-.085f,-.04f,.003f,.044f,.066f,.059f,.041f];  // ↳ Initialisiert levels mit [-.092f,-.103f,-.085f,-.04f,.003f,.044f,…
            const int n=16;  // ↳ Initialisiert n mit 16
            for(int j=0;j<n;j++){  // ↳ Wiederholt den Schritt, solange j<n
                float a=j*Mathf.Tau/n,b=(j+1)*Mathf.Tau/n;  // ↳ Legt a, b vom Typ float an
                static Vector3 Rim(float angle,float r,float y){  // ↳ Definiert die lokale Funktion Rim
                    float lobe=Mathf.Cos(angle*5);  // ↳ Initialisiert lobe mit Mathf.Cos(angle*5)
                    float radius=r*(1+.035f*lobe);  // ↳ Initialisiert radius mit r*(1+.035f*lobe)
                    return new(Mathf.Cos(angle)*radius,y+.003f*lobe,Mathf.Sin(angle)*radius);  // ↳ Liefert eine neue Instanz mit (Mathf.Cos(angle)*radius,y+.003f*lobe…
                }  // ↳ Ende von Rim
                float blush=Math.Max(0,Mathf.Cos(a+.61f));  // ↳ Initialisiert blush mit den größeren Wert aus (0,Mathf.Cos(a+.61f))
                var skin=new Color("a9201a").Lerp(new Color("db782b"),blush*blush);  // ↳ Initialisiert skin mit new Color("a9201a").Lerp(new Color…
                for(int i=1;i<levels.Length;i++){  // ↳ Wiederholt den Schritt, solange i<levels.Length
                    var p=Rim(a,radii[i-1],levels[i-1]);  // ↳ Initialisiert p mit Rim(a,radii[i-1],levels[i-1])
                    var q=Rim(b,radii[i-1],levels[i-1]);  // ↳ Initialisiert q mit Rim(b,radii[i-1],levels[i-1])
                    var r=Rim(b,radii[i],levels[i]);  // ↳ Initialisiert r mit Rim(b,radii[i],levels[i])
                    var t=Rim(a,radii[i],levels[i]);  // ↳ Initialisiert t mit Rim(a,radii[i],levels[i])
                    var outwards=i<=1?-Y:i>=7?Y:new Vector3(Mathf.Cos(a),0,Mathf.Sin(a));  // ↳ Initialisiert outwards mit je nach i<=1 entweder -Y oder i>=7?Y:new…
                    Panel(Coat.Lime,Tone(skin,i<4?.81f+i*.039f:1),outwards,p,q,r,t,.956f);  // ↳ Ruft Panel auf
                }  // ↳ Ende von Zählschleife
            }  // ↳ Ende von Zählschleife
            Turn(Y*.037f,new(.018f,.109f,-.012f),.006f,.004f,old,Coat.Timber,6);  // ↳ Ruft Turn auf
            Leaf(new(.012f,.085f,-.005f),new(-.074f,.119f,.014f),.03f,new Color("758235"));  // ↳ Ruft Leaf auf
        }  // ↳ Ende von Apple
        // A single packaged item, measured from the inside floor of the stall's crate.
        // No lettering, so these labels remain legible as coloured shapes at a distance.
        void Preserve(bool jam)  // ↳ Definiert die Aktion Preserve
        {  // ↳ Beginn von Preserve
            const float floor=-.106f;  // ↳ Initialisiert floor mit -.106f
            var fruit=jam?new Color("882338"):new Color("c6411e");  // ↳ Initialisiert fruit mit je nach jam entweder new Color… oder new Color…
            var lid=jam?new Color("983146"):new Color("376044");  // ↳ Initialisiert lid mit je nach jam entweder new Color… oder new Color…
            var edge=new Color("a6c2b9");  // ↳ Initialisiert edge mit ein neues Objekt vom Typ Color
            void Ring(float lo,float hi,float r,float end,Color c,Coat coat=Coat.Iron)  // ↳ Definiert die lokale Funktion Ring
                =>Turn(Y*lo,Y*hi,r,end,c,coat,16,false);  // ↳ Bestimmt das Ergebnis aus Turn(Y*lo,Y*hi,r,end,c,coat,16,false)
            Ring(floor,-.087f,.075f,.086f,edge);  // ↳ Ruft Ring auf
            Ring(-.087f,.101f,.081f,.081f,fruit,Coat.Lime);  // ↳ Ruft Ring auf
            Ring(.101f,.123f,.081f,.065f,fruit,Coat.Lime);  // ↳ Ruft Ring auf
            Ring(-.087f,.102f,.086f,.086f,edge,Coat.Glass);  // ↳ Ruft Ring auf
            Ring(.102f,.13f,.086f,.069f,edge,Coat.Glass);  // ↳ Ruft Ring auf
            Ring(-.027f,.069f,.087f,.087f,chalk,Coat.Lime);  // ↳ Ruft Ring auf
            Ring(-.025f,-.019f,.088f,.088f,lid);  // ↳ Ruft Ring auf
            Ring(.061f,.067f,.088f,.088f,lid);  // ↳ Ruft Ring auf
            // Berry or tomato medallion. The top rim catches the light on the approach.
            Round(new(0,.018f,.086f),.027f,.028f,Tone(fruit,1.21f));  // ↳ Ruft Round auf
            Leaf(new(0,.039f,.096f),new(.033f,.056f,.092f),.012f,new Color("477238"));  // ↳ Ruft Leaf auf
            Turn(Y*.121f,Y*.154f,.077f,.077f,lid,Coat.Iron,16);  // ↳ Ruft Turn auf
            Ring(.148f,.155f,.079f,.079f,brass);  // ↳ Ruft Ring auf
            Turn(Y*.155f,Y*.157f,.036f,.036f,chalk,Coat.Lime,12);  // ↳ Ruft Turn auf
        }  // ↳ Ende von Preserve
        void Egg()  // ↳ Definiert die Aktion Egg
        {  // ↳ Beginn von Egg
            // A moulded pulp cup keeps the pale shell visible above the bench slats.
            var pulp=new Color("b49772");  // ↳ Initialisiert pulp mit ein neues Objekt vom Typ Color
            Turn(-Y*.106f,-Y*.037f,.047f,.077f,pulp,Coat.Lime,10);  // ↳ Ruft Turn auf
            Turn(-Y*.037f,-Y*.011f,.077f,.077f,Tone(pulp,1.11f),Coat.Lime,10,false);  // ↳ Ruft Turn auf
            ReadOnlySpan<float> r=[.028f,.055f,.063f,.059f,.045f,.024f,0];  // ↳ Initialisiert r mit [.028f,.055f,.063f,.059f,.045f,.024f,0]
            ReadOnlySpan<float> y=[-.037f,-.014f,.011f,.042f,.077f,.103f,.112f];  // ↳ Initialisiert y mit [-.037f,-.014f,.011f,.042f,.077f,.103f,…
            for(int i=1;i<r.Length;i++)  // ↳ Wiederholt den Schritt, solange i<r.Length
                Turn(Y*y[i-1],Y*y[i],r[i-1],r[i],Tone(chalk,.79f+.035f*i),Coat.Lime,14,false);  // ↳ Ruft Turn auf
        }  // ↳ Ende von Egg
        public void Produce(string crop)  // ↳ Definiert die Aktion Produce
        {  // ↳ Beginn von Produce
            var green=new Color("6d8935");  // ↳ Initialisiert green mit ein neues Objekt vom Typ Color
            var light=new Color("98af49");  // ↳ Initialisiert light mit ein neues Objekt vom Typ Color
            if(Pasture.IsGood(crop)){FoldGoods(crop);return;}  // ↳ Milch, Käse, Wolle und Garn aus FoldModel.cs.
            if(Smokery.IsGood(crop)){SmokedGoods(crop);return;}  // ↳ Räucherfische aus SmokeModel.cs (BP-047.13).
            if(Fishery.IsFish(crop)){FishBody(crop);return;}  // ↳ Führt den Zweig aus, wenn Fishery.IsFish(crop)
            if(crop=="apple"){Apple();return;}  // ↳ Führt den Zweig aus, wenn crop=="apple"
            if(crop=="egg"){Egg();return;}  // ↳ Führt den Zweig aus, wenn crop=="egg"
            if(Apiary.IsGood(crop)){HiveGoods(crop);return;}  // ↳ Honig im Glas, Wachsplatten und Kerzen aus HiveModel.cs.
            if(Valley.Content.Recipe(crop)){Preserve(crop is "jam" or "aspic" or "beetjar");return;}  // ↳ Führt den Zweig aus, wenn Valley.Content.Recipe(crop)
            if(crop is "rose" or "lily" or "zinnia" or "cosmos" or Valley.Wildflower){CutStems(crop);return;}  // ↳ Gebundene Rosen, Lilien, Zinnien, Schmuckkörbchen oder Wiesenblumen im Korb, siehe BloomForms.cs
            if(crop is "sunflower" or "lavender" or "phacelia"){  // ↳ Führt den Zweig aus, wenn crop is "sunflower", "lavender" or "phacelia"
                int count=crop=="sunflower"?1:7;  // ↳ Initialisiert count mit je nach crop=="sunflower" entweder 1 oder 7
                for(int i=0;i<count;i++){  // ↳ Wiederholt den Schritt, solange i<count
                    var blossom=new Vector3(count==1?0:(i-3)*.028f,Rand(.061f,.134f),Rand(.021f,.081f));  // ↳ Initialisiert blossom mit ein neues Objekt vom Typ Vector3
                    Turn(new(0,-.077f,-.114f),blossom,.008f,.009f,green,Coat.Lime,5,false);  // ↳ Ruft Turn auf
                    if(count==1){  // ↳ Führt den Zweig aus, wenn count==1
                        Round(blossom,.055f,.054f,new Color("5b3821"));  // ↳ Ruft Round auf
                        for(int k=0;k<15;k++)  // ↳ Wiederholt den Schritt, solange k<15
                            Leaf(blossom,blossom+new Vector3(Mathf.Cos(k*Mathf.Tau/15),Mathf.Sin(k*Mathf.Tau/15),0)*.136f,.026f,new Color("f5b136"));  // ↳ Ruft Leaf auf
                    }else{  // ↳ Ende von Bedingung count==1
                        Round(blossom,.019f,.05f,Vary(new Color(crop=="phacelia"?"6f72c4":"875ca8")));  // ↳ Zeichnet die Blütenähre, bei Phacelia blauviolett
                    }  // ↳ Ende von Alternativzweig
                }  // ↳ Ende von Zählschleife
            }else if(crop is "kohlrabi" or "beet"){  // ↳ Ende von Bedingung crop is "sunflower" or…
                bool red=crop=="beet";  // ↳ Initialisiert red mit crop=="beet"
                Round(Vector3.Zero,.103f,.087f,red?new Color("852d44"):light);  // ↳ Ruft Round auf
                Turn(-Y*.063f,-Y*.135f+X*.028f,.026f,.003f,red?new Color("652735"):chalk,Coat.Lime,7);  // ↳ Ruft Turn auf
                for(int n=-2;n<=2;n++){  // ↳ Wiederholt den Schritt, solange n<=2
                    var stem=new Vector3(.045f*n,.126f,Rand(-.065f,.065f));  // ↳ Initialisiert stem mit ein neues Objekt vom Typ Vector3
                    Turn(Y*.062f,stem,.009f,.006f,red?new Color("ad3e51"):light,Coat.Lime,6);  // ↳ Ruft Turn auf
                    Leaf(stem,stem+Y*.05f+X*(.019f*n),.026f,green);  // ↳ Ruft Leaf auf
                }  // ↳ Ende von Zählschleife
            }else if(crop is "bean" or "pea" or "zucchini" or "cucumber" or "broadbean"){  // ↳ Ende von Bedingung crop is "kohlrabi" or "beet"
                bool squash=crop is "zucchini" or "cucumber";  // ↳ Initialisiert squash mit crop is "zucchini" or "cucumber"
                for(int j=0;j<(squash?2:8);j++){  // ↳ Wiederholt den Schritt, solange j<(squash?2:8)
                    float r=squash?.054f:crop=="bean"?.013f:.021f;  // ↳ Initialisiert r mit je nach squash entweder .054f oder crop=="bean"?…
                    var m=new Vector3(squash?(j-.5f)*.1f:Rand(-.09f,.09f),squash?0:j*.012f-.044f,0);  // ↳ Initialisiert m mit ein neues Objekt vom Typ Vector3
                    var end=m+new Vector3(.011f,.027f,-.104f);  // ↳ Initialisiert end mit m+new Vector3(.011f,.027f,-.104f)
                    var col=Vary(squash?new Color(crop=="cucumber"?"4d7d3b":"426331"):crop is "bean" or "broadbean"?green:light);  // ↳ Initialisiert col mit Vary(squash?new Color(crop=…
                    Turn(m+new Vector3(-.021f,0,.101f),m,r*.67f,r,col,Coat.Lime,9);  // ↳ Ruft Turn auf
                    Turn(m,end,r,r*.49f,col,Coat.Lime,9);  // ↳ Ruft Turn auf
                    Turn(end,end-Y*.014f-X*.022f,r*.5f,.008f,green,Coat.Lime,6);  // ↳ Ruft Turn auf
                }  // ↳ Ende von Zählschleife
            }else if(crop is "kale" or "chard" or "spinach" or "basil" or "chive" or "lambslettuce" or "parsley" or "mint" or "broccoli" or "romanesco" or "oilradish"){  // ↳ Ende von Bedingung crop is "bean" or "pea" or…
                bool thin=crop=="chive";  // ↳ Initialisiert thin mit crop=="chive"
                for(int j=0;j<(thin?27:13);j++){  // ↳ Wiederholt den Schritt, solange j<(thin?27:13)
                    var stem=new Vector3(Rand(-.045f,.045f),.012f,Rand(-.025f,.033f));  // ↳ Initialisiert stem mit ein neues Objekt vom Typ Vector3
                    var tip=new Vector3(Rand(-.114f,.114f),Rand(.108f,.172f),Rand(-.093f,.093f));  // ↳ Initialisiert tip mit ein neues Objekt vom Typ Vector3
                    var col=Vary(crop is "kale" or "broccoli"?new Color("346346"):crop=="romanesco"?new Color("8fb446"):green);  // ↳ Romanesco liegt hellgrün in der Kiste, Kohl und Brokkoli dunkel
                    Turn(-Y*.111f+stem*.48f,stem,thin?.004f:.009f,.005f,crop=="chard"?new Color("d76246"):light,Coat.Lime,5);  // ↳ Ruft Turn auf
                    if(thin)Turn(stem,tip,.004f,.002f,col,Coat.Lime,5);else Leaf(stem,tip,crop=="basil"?.023f:.044f,col);  // ↳ Ruft Turn auf, falls thin
                }  // ↳ Ende von Zählschleife
            }else if(crop is "carrot" or "parsnip" or "scorzonera"){  // ↳ Möhren, Pastinaken und Schwarzwurzeln liegen als Wurzeln mit Laub in der Kiste.
                for(int j=-1;j<=1;j++){  // ↳ Wiederholt den Schritt, solange j<=1
                    var top=new Vector3(j*.071f,.051f,-.061f);  // ↳ Initialisiert top mit ein neues Objekt vom Typ Vector3
                    Turn(new(.052f*j,-.045f,.122f),top,.008f,crop switch{"parsnip"=>.052f,"scorzonera"=>.026f,_=>.045f},Vary(new Color(crop switch{"parsnip"=>"e6d9b0","scorzonera"=>"3b2e26",_=>"eb7920"})),Coat.Lime,9);  // ↳ Die Pastinake ist cremeweiß und breit, die Schwarzwurzel dunkel und schlank.
                    Leaf(top,top+Y*.116f+X*(.037f*j),.032f,green);  // ↳ Ruft Leaf auf
                }  // ↳ Ende von Zählschleife
            }else if(crop=="radicchio"){  // ↳ Radicchio liegt als fester, weinroter Kopf mit hellen Rippen in der Kiste.
                Round(Vector3.Zero,.078f,.084f,Vary(new Color("8c2440")));  // ↳ Der feste Kopf.
                for(int i=0;i<6;i++){  // ↳ Sechs lose Außenblätter.
                    float a=i*Mathf.Tau/6;  // ↳ Richtung des Blatts.
                    Leaf(-Y*.06f,new Vector3(Mathf.Cos(a)*.1f,Rand(.03f,.08f),Mathf.Sin(a)*.095f),.045f,i%2==0?new Color("7a1f38"):new Color("e8dfe2"));  // ↳ Weinrote Blätter mit hellen Rippen.
                }  // ↳ Ende von Zählschleife
            }else if(crop=="lettuce"){  // ↳ Ende von Bedingung crop=="carrot"
                Round(Vector3.Zero,.093f,.101f,light);  // ↳ Ruft Round auf
                for(int i=0;i<14;i++){  // ↳ Wiederholt den Schritt, solange i<14
                    float a=i*Mathf.Tau/14;  // ↳ Initialisiert a mit i*Mathf.Tau/14
                    Leaf(-Y*.081f,new Vector3(Mathf.Cos(a)*.126f,Rand(.052f,.13f),Mathf.Sin(a)*.119f),.058f,i%2==0?light:green);  // ↳ Ruft Leaf auf
                }  // ↳ Ende von Zählschleife
            }else if(crop=="pumpkin"){  // ↳ Ende von Bedingung crop=="lettuce"
                for(int i=0;i<8;i++){  // ↳ Wiederholt den Schritt, solange i<8
                    float a=i*Mathf.Tau/8;  // ↳ Initialisiert a mit i*Mathf.Tau/8
                    Round(new Vector3(Mathf.Cos(a)*.06f,0,Mathf.Sin(a)*.06f),.062f,.096f,Vary(new Color("d38421")));  // ↳ Ruft Round auf
                }  // ↳ Ende von Zählschleife
                Turn(Y*.062f,Y*.144f,.021f,.012f,old,Coat.Timber,6);  // ↳ Ruft Turn auf
            }else if(crop is "paprika" or "chili"){  // ↳ Paprika als kantige Früchte, Chili als schmale Schoten.
                bool hot=crop=="chili";  // ↳ Unterscheidet die Schoten von der Gemüsepaprika.
                for(int i=0;i<(hot?7:3);i++){  // ↳ Sieben Schoten oder drei Früchte in der Kiste.
                    if(hot){  // ↳ Schoten liegen schräg nebeneinander.
                        var m=new Vector3(Rand(-.08f,.08f),i*.009f-.03f,Rand(-.03f,.03f));  // ↳ Ansatz der Schote.
                        var end=m+new Vector3(.018f,.012f,-.096f);  // ↳ Spitze der Schote.
                        Turn(m,end,.012f,.002f,Vary(new Color("b3201b")),Coat.Lime,7);  // ↳ Rote, spitz zulaufende Schote.
                        Turn(m,m+new Vector3(-.006f,.014f,.016f),.004f,.003f,green,Coat.Lime,5);  // ↳ Kurzer grüner Stiel.
                    }else{  // ↳ Gemüsepaprika.
                        var p=new Vector3(Mathf.Cos(i*2.39f)*.061f,i*.028f-.013f,Mathf.Sin(i*2.39f)*.061f);  // ↳ Lage wie bei den runden Früchten.
                        Round(p,.058f,.074f,Vary(new Color(i==2?"4f7d2c":"c8321e")));  // ↳ Zwei rote und eine grüne Frucht, etwas höher als breit.
                        Turn(p+Y*.068f,p+Y*.096f+X*.01f,.008f,.006f,green,Coat.Lime,5);  // ↳ Kurzer grüner Stiel.
                    }  // ↳ Ende der Unterscheidung
                }  // ↳ Ende von Zählschleife
            }else if(crop=="leek"){  // ↳ Lauchstangen liegen nebeneinander, unten weiß, oben blaugrün.
                for(int i=0;i<3;i++){  // ↳ Drei Stangen nebeneinander.
                    var m=new Vector3((i-1)*.048f,i%2*.01f-.03f,.1f);  // ↳ Wurzelende der Stange vorn in der Kiste.
                    var neck=m+new Vector3(.004f*(i-1),.004f,-.11f);  // ↳ Übergang vom weißen Schaft zu den Blättern.
                    Turn(m,neck,.019f,.018f,Vary(new Color("e9ecd6")),Coat.Lime,8);  // ↳ Weißer Schaft.
                    Turn(neck,neck+new Vector3(.01f*(i-1),.02f,-.09f),.018f,.012f,Vary(new Color("4f7d4a")),Coat.Lime,6);  // ↳ Blaugrüne Blätter.
                }  // ↳ Ende von Zählschleife
            }else if(crop=="aubergine"){  // ↳ Auberginen liegen als längliche, dunkelviolette Früchte in der Kiste.
                for(int i=0;i<3;i++){  // ↳ Drei Früchte nebeneinander.
                    var m=new Vector3((i-1)*.052f,i%2*.012f-.02f,Rand(-.012f,.012f));  // ↳ Mitte der Frucht, die mittlere liegt etwas höher.
                    var end=m+new Vector3(.01f*(i-1),.004f,-.09f);  // ↳ Unteres, dickeres Ende der Frucht.
                    Turn(m,end,.026f,.034f,Vary(new Color("4a2448")),Coat.Lime,8);  // ↳ Zum Ende hin dicker wie eine reife Aubergine.
                    Turn(m,m+new Vector3(0,.012f,.02f),.012f,.004f,green,Coat.Lime,5);  // ↳ Grüner Kelch mit kurzem Stiel.
                }  // ↳ Ende von Zählschleife
            }else{  // ↳ Ende von Bedingung crop=="pumpkin"
                bool berry=crop=="berry",radish=crop=="radish";  // ↳ Legt berry, radish vom Typ bool an
                int n=berry?11:3;  // ↳ Initialisiert n mit je nach berry entweder 11 oder 3
                for(int i=0;i<n;i++){  // ↳ Wiederholt den Schritt, solange i<n
                    float r=berry?.035f:.064f;  // ↳ Initialisiert r mit je nach berry entweder .035f oder .064f
                    var p=new Vector3(Mathf.Cos(i*2.39f)*.061f,berry?i*.009f-.028f:i*.028f-.013f,Mathf.Sin(i*2.39f)*.061f);  // ↳ Initialisiert p mit ein neues Objekt vom Typ Vector3
                    Round(p,r,r*(berry?1.27f:.922f),Vary(new Color(radish?"b22b4a":berry?"9a2736":"c73d26")));  // ↳ Ruft Round auf
                    if(radish)Turn(p-Y*r,p-Y*.106f,.019f,.002f,chalk,Coat.Lime,5);  // ↳ Ruft Turn auf, falls radish
                    float span=radish?.105f:berry?.023f:.044f;  // ↳ Initialisiert span mit je nach radish entweder .105f oder berry?.023f:.044f
                    Leaf(p+Y*r*.796f,p+Y*(r+span)+X*.022f,span*.38f,green);  // ↳ Ruft Leaf auf
                }  // ↳ Ende von Zählschleife
            }  // ↳ Ende von Alternativzweig
        }  // ↳ Ende von Produce
    }  // ↳ Ende von Builder
    static readonly Dictionary<string,ArrayMesh> bundles=[];  // ↳ Initialisiert bundles mit []
    static void Display(Node3D booth,bool village,int units,string crop)  // ↳ Definiert die Aktion Display
    {  // ↳ Beginn von Display
        bool packaged=Fishery.IsFish(crop)||crop=="egg"||Valley.Content.Recipe(crop)||Apiary.IsGood(crop)||Pasture.IsGood(crop)||Smokery.IsGood(crop);  // ↳ Verpackte Waren stehen auf dem Tisch, auch Honig und Wachs der Imkerei, Milch, Käse, Wolle und Garn der Weidetiere und Räucherfisch.
        if(!packaged&&crop!="apple"&&crop!=Valley.Wildflower&&!Valley.Content.Crop(crop))return;  // ↳ Zeigt Beetkulturen, Äpfel, Wiesenblumen und verpackte Ware in der Auslage.
        if(!bundles.TryGetValue(crop,out var product)){  // ↳ Führt den Zweig aus, wenn !bundles.TryGetValue(crop,out var…
            var b=new Builder();b.Produce(crop);  // ↳ Initialisiert b mit ein neues Objekt vom Typ Builder
            product=b.Finish();bundles.Add(crop,product);  // ↳ Setzt product auf b.Finish()
        }  // ↳ Ende von Bedingung !bundles.TryGetValue(crop,out…
        int count=Math.Min(units,village?24:14);  // ↳ Initialisiert count mit den kleineren Wert aus (units,village?24:14)
        var group=new MultiMesh{ TransformFormat=MultiMesh.TransformFormatEnum.Transform3D, Mesh=product, InstanceCount=count };  // ↳ Initialisiert group mit ein neues Objekt vom Typ MultiMesh
        int crates=village?6:3;  // ↳ Initialisiert crates mit je nach village entweder 6 oder 3
        float span=(village?4.947f:2.95f)-.708f,step=span/crates;  // ↳ Legt span, step vom Typ float an
        float zTable=(village?2.798f:1.829f)*.5f-.474f;  // ↳ Initialisiert zTable mit (village?2.798f:1.829f)*.5f-.474f
        for(int j=0;j<count;j++){  // ↳ Wiederholt den Schritt, solange j<count
            float x=step*(j%crates+.5f-crates*.5f);  // ↳ Initialisiert x mit step*(j%crates+.5f-crates*.5f)
            int shelf=j/crates;  // ↳ Initialisiert shelf mit j/crates
            float dx=shelf==4?0:shelf%2==0?-.134f:.134f;  // ↳ Initialisiert dx mit je nach shelf==4 entweder 0 oder shelf%2==0?-…
            float dz=shelf==4?0:shelf<2?.13f:-.13f;  // ↳ Initialisiert dz mit je nach shelf==4 entweder 0 oder shelf<2?.13f:-…
            var p=new Vector3(x+dx,shelf==4&&!packaged?1.09f:.995f,zTable+dz);  // ↳ Initialisiert p mit ein neues Objekt vom Typ Vector3
            if(Fishery.IsFish(crop)||Smokery.IsGood(crop)){dx=0;dz=.186f-shelf*.107f;p=new(x,.996f,zTable+dz);}  // ↳ Frischer und geräucherter Fisch liegen in Reihen hintereinander.
            float turn=crop=="apple"?j*2.39f:Mathf.Sin(j*1.6f)*.218f;  // ↳ Initialisiert turn mit je nach crop=="apple" entweder j*2.39f oder Mathf.Sin(j*1.6f…
            group.SetInstanceTransform(j,new Transform3D(new Basis(Y,turn),p));  // ↳ Ruft group.SetInstanceTransform auf
        }  // ↳ Ende von Zählschleife
        booth.AddChild(new MultiMeshInstance3D{Name="Auslage",Multimesh=group});  // ↳ Hängt new MultiMeshInstance3D{Name… in den Szenenbaum ein
    }  // ↳ Ende von Display
}  // ↳ Ende von Architecture
