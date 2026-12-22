using Godot;  // ↳ Importiert Godot
using System;  // ↳ Importiert System
using System.Collections.Generic;  // ↳ Importiert System.Collections.Generic
using static System.MathF;  // ↳ Importiert System.MathF

namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// The parcel simulation owns the editable central floodplain. Everything outside
// its bounds is non-interactive landscape, regenerated from the world seed.
public partial class Landscape : Node3D  // ↳ Definiert die Klasse Landscape mit Node3D
{  // ↳ Beginn von Landscape
    const float WaterLevel = -.48f;  // ↳ Initialisiert WaterLevel mit -.48f
    static readonly Vector3 Up = Vector3.Up;  // ↳ Initialisiert Up mit Vector3.Up

    static float Hash(int x, int z, uint seed)  // ↳ Definiert Hash mit Rückgabetyp float
    {  // ↳ Beginn von Hash
        unchecked {  // ↳ Setzt Hash fort
            uint n = (uint)x*0x91548839u ^ (uint)z*0xc683e11du ^ seed;  // ↳ Initialisiert n mit (uint)x*0x91548839u ^ (uint)z*0xc683e11du…
            n ^= n >> 16;  // ↳ Aktualisiert n über ^= mit n >> 16
            n *= 0x7feb352du;  // ↳ Multipliziert n mit 0x7feb352du
            n ^= n >> 15;  // ↳ Aktualisiert n über ^= mit n >> 15
            n *= 0x846ca68bu;  // ↳ Multipliziert n mit 0x846ca68bu
            n ^= n >> 16;  // ↳ Aktualisiert n über ^= mit n >> 16
            return (n >> 8) * (1f / 16777216);  // ↳ Liefert (n >> 8) * (1f / 16777216)
        }  // ↳ Ende von Hash
    }  // ↳ Ende von Hash

    static float Ramp(float a, float b, float value)  // ↳ Definiert Ramp mit Rückgabetyp float
    {  // ↳ Beginn von Ramp
        float t = Math.Clamp((value-a)/(b-a), 0, 1);  // ↳ Initialisiert t mit den begrenzten Wert aus ((value-a)/(b-a), 0, 1)
        return t*t*(3-2*t);  // ↳ Liefert t*t*(3-2*t)
    }  // ↳ Ende von Ramp

    static float Noise(float x, float z, uint seed)  // ↳ Definiert Noise mit Rückgabetyp float
    {  // ↳ Beginn von Noise
        int i = (int)Floor(x), j = (int)Floor(z);  // ↳ Legt i, j vom Typ int an
        float u = Ramp(0,1,x-i), v = Ramp(0,1,z-j);  // ↳ Legt u, v vom Typ float an
        return (Hash(i,j,seed)*(1-u) + Hash(i+1,j,seed)*u)*(1-v)  // ↳ Liefert (Hash(i,j,seed)*(1-u) + Hash(i+1,j,seed)*u…
             + (Hash(i,j+1,seed)*(1-u) + Hash(i+1,j+1,seed)*u)*v;  // ↳ Vervollständigt den Rückgabewert von Noise
    }  // ↳ Ende von Noise

    // The approach is level. Ease the generated hills back in outside the public parcel.
    static float LotMargin(float x,float z,uint seed){  // ↳ Definiert LotMargin mit Rückgabetyp float
        (float u,float v)=Valley.VillageTurn(seed) switch{1=>(z,-x),2=>(-x,-z),3=>(-z,x),_=>(x,z)};  // ↳ Setzt (float u,float v) auf den passenden Fall für Valley.VillageTurn(seed)
        const float reach=8;  // ↳ Die fünf zulässigen Lagen liegen höchstens acht Meter neben der ursprünglichen Achse.
        float hall=Min(Max(Abs(u-50)-14,Abs(v)-14-reach),Max(Abs(u-52.5f)-9.5f,Max(MarketHall.DistrictLimit-v,v+12)-reach));  // ↳ Reserviert die gemeinsame Ebene für Parkplatz und Außenverkauf auch beim Laden eines älteren Hofs.
        float street=Max(Max(36-u,u-76),Max(14-v,v-56)-reach);  // ↳ Hält alle Wohnlagen bis zur äußeren Geländeprobe frei und den landschaftlichen Zwischenspeicher unabhängig vom Spielstand.
        return Min(hall,street);  // ↳ Derselbe Abstand hält Felsen, Gebüsch und Wald aus den künftigen Gärten fern.
    }  // ↳ Ende von LotMargin
    public static float Height(float x, float z, uint seed)  // ↳ Definiert Height mit Rückgabetyp float
    {  // ↳ Beginn von Height
        float edge = Max(Abs(x),Abs(z)) - 36;  // ↳ Initialisiert edge mit Max(Abs(x),Abs(z)) - 36
        if (edge <= 0) return 0;  // ↳ Liefert 0, falls edge <= 0
        float relief = Noise(x*.034f,z*.034f,seed);  // ↳ Initialisiert relief mit Noise(x*.034f,z*.034f,seed)
        float ridge = Noise(x*.0109f,z*.0109f,seed+7);  // ↳ Initialisiert ridge mit Noise(x*.0109f,z*.0109f,seed+7)
        float roughness = Noise(x*.138f,z*.138f,seed+2);  // ↳ Initialisiert roughness mit Noise(x*.138f,z*.138f,seed+2)
        float h = Ramp(0,21,edge)*(.3f + 3.8f*relief + .35f*roughness)  // ↳ Initialisiert h mit Ramp(0,21,edge)*(.3f + 3.8f*relief +…
                + Ramp(10,96,edge)*(3 + 25*ridge + 4*relief)  // ↳ Ergänzt den Wert für h
                + Ramp(58,212,edge)*(9+42*ridge + 8*relief);  // ↳ Ergänzt den Wert für h
        if (z < -36 && z > -80 && x > -29 && x < 63) {  // ↳ Führt den Zweig aus, wenn z < -36 && z > -80 && x > -29 && x < 63
            float vignette = Ramp(41,32,Abs(x-17))*Ramp(20,15,Abs(z+55));  // ↳ Initialisiert vignette mit Ramp(41,32,Abs(x-17))*Ramp(20,15,Abs(z+55)…
            float u=(x-17)/34f, v=(z+55)/13.6f;  // ↳ Legt u, v vom Typ float an
            v += vignette*(.185f*Sin(u*7)+.09f*Cos(u*12)-.065f*Sin(v*6));  // ↳ Ergänzt v um vignette*(.185f*Sin(u*7)+…
            float radius = Sqrt(u*u + v*v) + vignette*((relief-.5f)*.63f + (roughness-.5f)*.28f);  // ↳ Initialisiert radius mit Sqrt(u*u + v*v) + vignette*((relief-.5f)*…
            h *= 1-vignette*(1-Ramp(.9f,1.52f,radius));  // ↳ Multipliziert h mit 1-vignette*(1-Ramp(.9f,1.52f…
            h -= 2.45f * vignette * Ramp(1.15f,.46f,radius) * Ramp(0,5,edge);  // ↳ Zieht 2.45f * vignette * Ramp(1.15f,… von h ab
        }  // ↳ Ende von Bedingung z < -36 && z > -80 && x > -29 &&…
        return h*Ramp(0,8,LotMargin(x,z,seed));  // ↳ Liefert h*Ramp(0,8,LotMargin(x,z,seed))
    }  // ↳ Ende von Height

    // One smooth, indexed patch at each resolution. No per-blade or per-tree nodes.
    sealed partial class Geometry  // ↳ Definiert die Klasse Geometry
    {  // ↳ Beginn von Geometry
        public readonly List<Vector3> Vertices = [], Normals = [];  // ↳ Legt Vertices, Normals vom Typ List<Vector3> an
        public readonly List<Color> Colors = [];  // ↳ Initialisiert Colors mit []
        public readonly List<int> Triangles = [];  // ↳ Initialisiert Triangles mit []
        readonly List<int> distant=[],skyline=[];  // ↳ Legt distant, skyline vom Typ List<int> an
        List<Vector2>? meadowUV;  // ↳ Legt meadowUV vom Typ List<Vector2>? an
        public void GrassUV(Vector2 coord){  // ↳ Definiert die Aktion GrassUV
            meadowUV??=[];  // ↳ Setzt meadowUV nur dann auf [], wenn der Wert fehlt
            while(meadowUV.Count<Vertices.Count-1)meadowUV.Add(Vector2.Zero);  // ↳ Wiederholt den Block, solange meadowUV.Count<Vertices.Count-1
            meadowUV.Add(coord);  // ↳ Ergänzt coord in meadowUV
        }  // ↳ Ende von GrassUV
        public void Horizon(int a,int b,int c){skyline.Add(a);skyline.Add(b);skyline.Add(c);}  // ↳ Definiert die Aktion Horizon
        public void Far(int a,int b,int c){distant.Add(a);distant.Add(b);distant.Add(c);}  // ↳ Definiert die Aktion Far
        public int Add(Vector3 position, Vector3 normal, Color color)  // ↳ Definiert Add mit Rückgabetyp int
        {  // ↳ Beginn von Add
            Vertices.Add(position); Normals.Add(normal); Colors.Add(color);  // ↳ Ergänzt position in Vertices
            return Vertices.Count-1;  // ↳ Liefert Vertices.Count-1
        }  // ↳ Ende von Add
        public void Face(int a,int b,int c)  // ↳ Definiert die Aktion Face
        {  // ↳ Beginn von Face
            Triangles.Add(a); Triangles.Add(b); Triangles.Add(c);  // ↳ Ergänzt a in Triangles
        }  // ↳ Ende von Face
        public void Quad(int a,int b,int c,int d){Face(a,b,c);Face(a,c,d);}  // ↳ Definiert die Aktion Quad
        public void Leaf(Vector3 a,Vector3 b,Vector3 c,Vector3 normal,Color baseColor,Color tip)  // ↳ Definiert die Aktion Leaf
        {  // ↳ Beginn von Leaf
            int i=Add(a,normal,baseColor);  // ↳ Initialisiert i mit Add(a,normal,baseColor)
            Add(b,normal,baseColor); Add(c,normal,tip); Face(i,i+1,i+2);  // ↳ Ruft Add auf
        }  // ↳ Ende von Leaf
        public ArrayMesh Bake(Material? material=null,bool sward=false)  // ↳ Definiert Bake mit Rückgabetyp ArrayMesh
        {  // ↳ Beginn von Bake
            using var arrays = new Godot.Collections.Array();  // ↳ Initialisiert arrays mit ein neues Objekt vom Typ Godot.Collections.Array
            arrays.Resize((int)Mesh.ArrayType.Max);  // ↳ Ruft arrays.Resize auf
            arrays[(int)Mesh.ArrayType.Vertex] = Vertices.ToArray();  // ↳ Setzt arrays[(int)Mesh.ArrayType… auf ein Array aus Vertices
            arrays[(int)Mesh.ArrayType.Normal] = Normals.ToArray();  // ↳ Setzt arrays[(int)Mesh.ArrayType… auf ein Array aus Normals
            arrays[(int)Mesh.ArrayType.Color] = Colors.ToArray();  // ↳ Setzt arrays[(int)Mesh.ArrayType… auf ein Array aus Colors
            arrays[(int)Mesh.ArrayType.Index] = Triangles.ToArray();  // ↳ Setzt arrays[(int)Mesh.ArrayType… auf ein Array aus Triangles
            if(meadowUV!=null){  // ↳ Führt den Zweig aus, wenn meadowUV!=null
                while(meadowUV.Count<Vertices.Count)meadowUV.Add(Vector2.Zero);  // ↳ Wiederholt den Block, solange meadowUV.Count<Vertices.Count
                arrays[(int)Mesh.ArrayType.TexUV]=meadowUV.ToArray();  // ↳ Setzt arrays[(int)Mesh.ArrayType… auf ein Array aus meadowUV
            }  // ↳ Ende von Bedingung meadowUV!=null
            if(hinges!=null){  // ↳ Dieselben Gelenke für alle Pflanzen dieser Wuchsform verwenden
                while(hinges.Count<Vertices.Count)hinges.Add(Vector2.Zero);  // ↳ Unmarkierte Kronenspitzen bleiben am Stamm
                arrays[(int)Mesh.ArrayType.TexUV2]=hinges.ToArray();  // ↳ Nummer und Richtung des Zweigs im Netz mitgeben
            }  // ↳ Übrige Netze brauchen keine zusätzliche Texturkoordinate
            var mesh = new ArrayMesh();  // ↳ Initialisiert mesh mit ein neues Objekt vom Typ ArrayMesh
            using var lods=new Godot.Collections.Dictionary();  // ↳ Initialisiert lods mit ein neues Objekt vom Typ Godot.Collections.Dictionary
            if(distant.Count>0)lods[sward?.023f:.012f]=distant.ToArray();  // ↳ Setzt lods[sward?.023f:.012f] auf ein Array aus distant, falls distant.Count>0
            if(skyline.Count>0)lods[sward?.052f:.031f]=skyline.ToArray();  // ↳ Setzt lods[sward?.052f:.031f] auf ein Array aus skyline, falls skyline.Count>0
            mesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles,arrays,null,lods);  // ↳ Ruft mesh.AddSurfaceFromArrays auf
            if(material!=null)mesh.SurfaceSetMaterial(0,material);  // ↳ Ruft mesh.SurfaceSetMaterial auf, falls material!=null
            return mesh;  // ↳ Liefert mesh
        }  // ↳ Ende von Bake
    }  // ↳ Ende von Geometry

    // R holds coarse grass variation, G and B store independently oriented
    // short strokes. Seamless integer wrapping keeps the fields continuous.
    static Texture2D Turf(uint seed)  // ↳ Definiert Turf mit Rückgabetyp Texture2D
    {  // ↳ Beginn von Turf
        const int size=512;  // ↳ Initialisiert size mit 512
        var pixels = new byte[size*size*4];  // ↳ Initialisiert pixels mit new byte[size*size*4]
        int At(int x,int y) => ((x&(size-1)) + (y&(size-1))*size)*4;  // ↳ Definiert die lokale Funktion At
        for(int y=0;y<size;y++) for(int x=0;x<size;x++) {  // ↳ Wiederholt den Schritt, solange y<size
            int i=At(x,y);  // ↳ Initialisiert i mit At(x,y)
            pixels[i] = (byte)(Hash(x,y,seed)*255);  // ↳ Setzt pixels[i] auf (byte)(Hash(x,y,seed)*255)
            pixels[i+1] = (byte)(Hash(x,y,seed+6)*135);  // ↳ Setzt pixels[i+1] auf (byte)(Hash(x,y,seed+6)*135)
            pixels[i+2] = (byte)(Hash(x,y,seed+21)*135);  // ↳ Setzt pixels[i+2] auf (byte)(Hash(x,y,seed+21)*135)
            // Smooth, seamless variation in the water film between tufts.
            float a=Tau*x/size,b=Tau*y/size;  // ↳ Legt a, b vom Typ float an
            pixels[i+3]=(byte)(126+43*Sin(7*a+4*b)+35*Cos(13*b-6*a)+31*Sin(17*a+11*b));  // ↳ Setzt pixels[i+3] auf (byte)(126+43*Sin(7*a+4*b)+35*Cos(13*b-6*a…
        }  // ↳ Ende von Zählschleife
        var rng = new Random(unchecked((int)seed));  // ↳ Initialisiert rng mit ein neues Objekt vom Typ Random
        for(int k=0;k<71000;k++) {  // ↳ Wiederholt den Schritt, solange k<71000
            int x=rng.Next(size),y=rng.Next(size), channel=k%2+1;  // ↳ Legt x, y, channel vom Typ int an
            float a=rng.NextSingle()*Tau;  // ↳ Initialisiert a mit rng.NextSingle()*Tau
            int length=rng.Next(2,7);  // ↳ Initialisiert length mit rng.Next(2,7)
            int shade=rng.Next(20,178);  // ↳ Initialisiert shade mit rng.Next(20,178)
            for (int j=0;j<length;j++)  // ↳ Wiederholt den Schritt, solange j<length
                pixels[At(x+(int)(j*Cos(a)), y+(int)(j*Sin(a)))+channel] = (byte)(shade+11*j);  // ↳ Setzt pixels[At(x+(int)(j*Cos(a)), y… auf (byte)(shade+11*j)
        }  // ↳ Ende von Zählschleife
        using var img = Image.CreateFromData(size,size,false,Image.Format.Rgba8,pixels);  // ↳ Initialisiert img mit Image.CreateFromData(size,size,false,Image…
        img.GenerateMipmaps();  // ↳ Ruft img.GenerateMipmaps auf
        return ImageTexture.CreateFromImage(img);  // ↳ Liefert ImageTexture.CreateFromImage(img)
    }  // ↳ Ende von Turf

    // No blending or per-pixel noise on these thin foreground surfaces.
    // Roots stay anchored, tips follow a moving gust. Shrink to ground level
    // before each clump leaves the visibility range of its parent sector.
    const string Meadow = """
        shader_type spatial;
        render_mode cull_disabled;
        uniform vec4 climate;
        """+WindField.Code+"\n"+SurfaceSet.Detail+"""
        global uniform vec4 bp_air;
        uniform sampler2D sward_colour : filter_linear_mipmap_anisotropic, repeat_disable;
        uniform sampler2D sward_normal : filter_linear_mipmap_anisotropic, repeat_disable;
        uniform sampler2D sward_rough : filter_linear_mipmap, repeat_disable;
        uniform sampler2D sward_mask : filter_linear_mipmap_anisotropic, repeat_disable;
        uniform sampler2D cover : repeat_disable,filter_linear;
        uniform sampler2D ground_water : filter_linear,repeat_disable;
        """+Drainage+"""
        uniform bool petals;
        uniform bool understorey=false;
        uniform float reach = 48.;
        // Die Maske bezieht sich auf die tatsächliche, auch im Wind bewegte Halmposition.
        uniform sampler2D bed_cut : filter_nearest, repeat_disable;
        uniform vec4 cut_rect = vec4(0.);
        uniform sampler2D open_soil : filter_linear, repeat_disable;
        varying vec2 cut_uv;
        varying vec2 soil_uv;
        varying float dewdrop;
        varying vec3 shade;
        void vertex() {
            dewdrop=0.;
            vec3 anchor=MODEL_MATRIX[3].xyz;
            vec3 p=(MODEL_MATRIX*vec4(VERTEX,1.)).xyz;
            float d=distance(anchor,MAIN_CAM_INV_VIEW_MATRIX[3].xyz);
            float toss=fract(dot(anchor.xz,vec2(51.629,23.147)));
            float bloom=petals?1.-smoothstep(.05,.62,climate.y+climate.z+toss*.17):1.;
            float limit=understorey?min(42.,reach*.82)*(.89+.11*toss):reach*(.74+.26*toss);
            float fade=(1.-smoothstep(limit*.66,limit,d))*bloom;
            if(fade<.0001){
                VERTEX=vec3(0.);
                shade=vec3(0.);
            }else{
                vec4 zone=surroundings(p.xz);
                // Shared root phase bends a stem together with its attached
                // seeds. Vary neighbouring blades even on repeated meshes.
                float growth=fract(5.173*COLOR.a+2.331*toss);
                if(!petals){
                    VERTEX.y*=.67+.61*growth;
                    // Independent, coherent lean per root. Colour.a encodes
                    // the tuft, including the stalk supporting its seed.
                    vec2 lean=vec2(sin(29.3*growth),cos(31.7*growth));
                    VERTEX.xz+=lean*(.147*max(VERTEX.y,0.));
                }
                float height=max(0.,VERTEX.y);
                vec2 flow=breeze(p,petals?.085:.015,zone.r);
                float gust=length(flow);
                // Wet blades lean together, with rooted bases and slower tips.
                float rain_load=climate.w*height*(.73+.27*toss);
                if(petals&&max(abs(anchor.x),abs(anchor.z))<35.99){
                    // Blüten am Wurzelpunkt weich zwischen den Metermitten lesen: eine runde Mähspur
                    // hinterlässt so keine eckigen Lücken im Blütenteppich (BP-046.03).
                    vec4 root=surroundings(anchor.xz);
                    zone.ba=root.ba;
                }
                fade*=petals?smoothstep(.087,.84,zone.a):1.;
                vec2 displacement=height*(flow*(.245+height*.29)+zone.g*vec2(.71,.37));
                if(!petals&&max(abs(anchor.x),abs(anchor.z))<35.99){
                    // The cut line belongs to the root, not to a leaning tip. Die Höhe weich zwischen den
                    // Metermitten lesen, damit eine runde Mähspur keine eckigen Kanten hinterlässt (BP-046.03).
                    float base_height=surroundings(understorey?p.xz:anchor.xz).b;
                    zone.b=mix(zone.b,base_height,1.-smoothstep(.25,.68,min(base_height,zone.b)));
                }
                VERTEX.y*=zone.b*(1.-.88*zone.g)*(1.-.36*rain_load);
                if(!petals&&d<34.&&climate.w>.42){
                    float flow=gutter_flow(understorey?p.xz:anchor.xz,climate.w,d).y;
                    float pressed=smoothstep(.19,.664,flow);
                    VERTEX.y*=1.-.991*pressed;
                    displacement*=1.-.823*pressed;
                }
                displacement+=rain_load*vec2(.073,.032);
                VERTEX.xz+=vec2(dot(MODEL_MATRIX[0].xz,displacement),dot(MODEL_MATRIX[2].xz,displacement));
                if(understorey)VERTEX.y*=fade;else VERTEX*=fade;
                VERTEX.y*=1.-.72*max(climate.z,bp_weather.z);
                vec2 soil=understorey?p.xz:anchor.xz;
                float hue=sin(soil.x*.43+soil.y*.91+sin(soil.x*.97));
                vec3 c=COLOR.rgb;
                if(!petals || COLOR.a<.5){
                    c*=vec3(1.+hue*.12+.21*climate.x,1.+hue*.066,1.-hue*.045);
                    c=mix(c,c*vec3(1.38,.83,.62),climate.y);
                    c=mix(c,vec3(.498,.476,.384),climate.z*.8);
            c=mix(c,vec3(.78,.804,.84),bp_weather.z*smoothstep(.22,.88,toss+height));
                }else if(COLOR.g>.53 && COLOR.b>.57){
                    c*=mix(vec3(1.,.96,.84),vec3(1.,.74,.22),smoothstep(.05,.4,hue));
                    c=mix(c,vec3(.61,.55,1.),smoothstep(.58,.93,-hue));
                }
                // Damp ground darkens the turf by the moisture of its own
                // field, beyond the valley grid by the valley value.
                float field_water=textureLod(ground_water,soil/72.+.5,0.).r;
                float ground=mix(field_water,climate.w,smoothstep(34.,36.,max(abs(soil.x),abs(soil.y))));
                shade=c*(.845+.046*gust+.084*toss)*(1.-.208*ground);
                if(petals&&COLOR.a>.5)shade*=1.18;
                if(!petals){
                    // Slow colour fields bind young and old shoots into swathes.
                    float stand=sin(soil.x*.78+sin(soil.y*.59))+sin(soil.y*1.34+.31*soil.x);
                    float moss=sin(soil.x*3.1+sin(soil.y*4.73))+.62*cos(soil.y*2.15+.81*soil.x);
            stand+=moss*.62;
            shade*=mix(vec3(.562,.672,.787),vec3(1.112,1.041,.891),smoothstep(-1.4,1.72,stand));
                }
                shade*=mix(.574,1.138,smoothstep(.0,understorey?.112:.159,height));
                if(!petals)shade*=mix(vec3(.82,.92,.78),vec3(1.09,1.07,.91),growth);
                dewdrop=smoothstep(.06,.206,height)*smoothstep(.51,.96,growth);
                if(understorey)shade*=vec3(.817,.879,.924);
            }
            cut_uv=((MODEL_MATRIX*vec4(VERTEX,1.)).xz-cut_rect.xy)*cut_rect.zw;
            soil_uv=(MODEL_MATRIX*vec4(VERTEX,1.)).xz/72.+.5;
        }
        void fragment() {
            // Der Rest einer angeschnittenen Wiese bleibt bis an die Kontur durchgehend bewachsen.
            if(cut_rect.z>0. && all(greaterThanEqual(cut_uv,vec2(0.))) && all(lessThan(cut_uv,vec2(1.)))
                && textureLod(bed_cut,cut_uv,0.).r>.5)discard;
            // Offene Erde in Zehntelmetern: die halbe Höhe zwischen den Pixelmitten bildet den runden Rand.
            if(all(greaterThanEqual(soil_uv,vec2(0.))) && all(lessThan(soil_uv,vec2(1.))) && textureLod(open_soil,soil_uv,0.).r>.5)discard;
            vec3 up=VIEW_MATRIX[1].xyz;
            vec3 face=dot(NORMAL,up)<0.?-NORMAL:NORMAL;
            NORMAL=normalize(face+up*.48);
            vec3 fibre=shade;
            float wax=0.;
            if(UV.x>.001){
                // Alpha holds the blade mask with coverage kept at .44 per mip level.
                float alpha=texture(sward_mask,UV).a;
                if(alpha<.44)discard;
                float near_view=detail_weight(length(VERTEX));
                vec3 stalk=texture(sward_colour,UV).rgb;
                float light=dot(stalk,vec3(.21,.7,.09));
                vec3 ink=clamp(stalk/vec3(.333,.402,.163),vec3(.39),vec3(1.63));
                fibre*=mix(vec3(1.),mix(ink,vec3(.45+light*1.72),.4),.84);
                vec2 patch_normal=texture(sward_normal,UV).rg*2.-1.;
                NORMAL=surface_normal(VERTEX,NORMAL,UV,patch_normal,near_view*.88);
                wax=near_view*(texture(sward_rough,UV).r-.8);
            }
            BACKLIGHT=fibre*vec3(1.,.992,.71)*(.25+.277*dewdrop);
            float dew=.72*dewdrop*max(bp_air.x,climate.w*.69)*bp_light.w*(1.-bp_weather.w);
            vec3 ray=mat3(INV_VIEW_MATRIX)*reflect(-VIEW,NORMAL);
            vec3 sparkle=vec3(1.,.89,.62)*dew*pow(max(0.,dot(ray,bp_light.xyz)),38.);
        float sparkle_tip=pow(clamp(dot(ray,bp_light.xyz),0.,1.),102.);
        sparkle+=vec3(1.,.873,.527)*sparkle_tip*min(1.,dewdrop*1.35)*dew*2.1;
            EMISSION=OUTPUT_IS_SRGB?shade*.064+sparkle:shade*shade*.022+sparkle*sparkle;
            ALBEDO=OUTPUT_IS_SRGB?fibre:pow(max(fibre,vec3(0.)),vec3(2.2));
            float film=max(bp_air.x,bp_air.y)*(1.-climate.z)*(1.-bp_air.z);
            float rim=1.-abs(dot(NORMAL,VIEW));
            ALBEDO+=vec3(.025,.037,.036)*rim*rim*film*bp_light.w;
            float glint=film*dewdrop;
            ROUGHNESS=clamp(.84+.44*wax-.29*film-.32*glint,.17,.97);
            SPECULAR=.066+.121*film+.196*glint;
        }
        """;  // ↳ Ergänzt das Feld Meadow

    const string Ripple = """
        shader_type spatial;
        render_mode cull_disabled;
        uniform sampler2D fibres : repeat_enable,filter_linear_mipmap;
        """+WaterLight.Code+"""
        uniform sampler2D riverbank : repeat_disable,filter_linear;
        varying vec2 pos;
        float horizon(vec3 ray, float distance_m){
            vec2 uv=(pos+vec2(55.,91.)+ray.xz*distance_m)/vec2(144.,72.);
            float h=texture(riverbank,uv).r*38.;
            return smoothstep(-1.3,1.3,h-ray.y*distance_m);
        }
        void vertex() {
            pos = VERTEX.xz;
            VERTEX.y += .017 * sin(pos.x*1.07 + pos.y*.85 + bp_wind.w*1.54)
                      + .013 * cos(pos.x*.86 - pos.y*1.33 - bp_wind.w*1.20);
        }
        void fragment() {
            float t=bp_wind.w;
            float a=texture(fibres, pos*vec2(.0018,.009)+vec2(.0007,.0010)*t).r-.5;
            float b=texture(fibres, pos*vec2(.0021,-.0052)+vec2(.0003,.0009)*t).r-.5;
            vec3 n=normalize(vec3(.057*cos(pos.x*1.07+pos.y*.85+t*1.54)+a*.13,1.,b*.21+a*.09));
            n.xz+=capillary(pos)*.61;
            if(bp_weather.y>.03)n.z+=.064*bp_weather.y*rings(pos*1.7,.34);
            n=normalize(n);
            NORMAL = normalize((VIEW_MATRIX * vec4(n,0.)).xyz);
            float sky = pow(1.-clamp(dot(NORMAL,VIEW),0.,1.),2.);
            float sparkle=smoothstep(.35,.76,a+b)*smoothstep(.2,.8,COLOR.r);
            vec3 c=mix(vec3(.251,.328,.271),vec3(.064,.189,.224),COLOR.r);

            vec3 ray=reflect(-(INV_VIEW_MATRIX * vec4(VIEW,0.)).xyz,n);
            ray.y=max(.023,ray.y);
            float screen_tree=0.;
            if(bp_reflections>.5)c=mix(c,atmosphere(ray),.094+sky*.68);
            if(bp_reflections>1.5)screen_tree=max(horizon(ray,8.),horizon(ray,19.));
            if(bp_reflections>2.5)screen_tree=max(screen_tree,max(horizon(ray,4.),horizon(ray,29.)));
            if(bp_reflections<.5)sparkle=0.;
            c=mix(c,vec3(.118,.203,.145),screen_tree*.78);
            c+=vec3(.042,.069,.069)*(a+b) + .196*sparkle;
            c*=.83+.18*texture(fibres,pos*.00022).r;
            ALBEDO = OUTPUT_IS_SRGB ? c : pow(max(c,vec3(0.)),vec3(2.2));
            ROUGHNESS=.34;
            SPECULAR=.16;
        }
        """;  // ↳ Ergänzt das Feld Ripple

    const string Rock = """
        shader_type spatial;
        render_mode cull_disabled;
        uniform sampler2D fibres: repeat_enable,filter_linear_mipmap;
        uniform sampler2D rock_colour : repeat_enable,filter_linear_mipmap_anisotropic;
        uniform sampler2D rock_normal : repeat_enable,filter_linear_mipmap_anisotropic;
        uniform sampler2D rock_rough : repeat_enable,filter_linear_mipmap;
        global uniform vec4 bp_weather;
        global uniform vec4 bp_air;
        """+SurfaceSet.Detail+"""
        varying vec3 pos;
        void vertex(){
            pos=(MODEL_MATRIX*vec4(VERTEX,1.)).xyz;
        }
        void fragment(){
            if(!FRONT_FACING) NORMAL=-NORMAL;
            vec3 grain=texture(fibres,(pos.xz+pos.y*vec2(.73,.83))*.044).rgb;
            float layer = sin((pos.y+.23*pos.x+.17*pos.z)*24.+grain.r*5.);
            vec3 c=COLOR.rgb*(.51+.27*grain.g+.026*layer+.108*(grain.r-grain.b));
            float dry=smoothstep(-.48,-.17,pos.y+.046*grain.g);
            float upward=max(0.,dot(NORMAL,VIEW_MATRIX[1].xyz));
            float rain=bp_air.y*(.46+.54*upward);
            float moss=clamp(.19+.57*(1.-dry)+.36*upward+.24*rain,0.,1.);
            vec3 n=abs((INV_VIEW_MATRIX*vec4(NORMAL,0.)).xyz);
            vec2 uv=pos.xz*.78+pos.y*vec2(.19,.42);
            if(n.y<max(n.x,n.z))uv=(n.x>n.z?pos.zy:pos.xy)*.78;
            vec3 rough_rock=texture(rock_colour,uv).rgb;
            c=mix(c,rough_rock*(.65+.24*grain.g),.33+.46*moss);
            c*=(.64+.36*dry)*(1.-.19*rain);
            c=mix(c,vec3(.81,.85,.89),bp_weather.z*smoothstep(.35,.91,upward));
            ALBEDO=OUTPUT_IS_SRGB?c:pow(c,vec3(2.2));
            ROUGHNESS=.38+.21*dry+.34*texture(rock_rough,uv).r-.23*rain;
            SPECULAR=.28-.12*dry+.09*rain;
            NORMAL=surface_normal(VERTEX,NORMAL,uv,texture(rock_normal,uv).rg*2.-1.,detail_weight(length(VERTEX))*.88);
        }
        """;  // ↳ Ergänzt das Feld Rock

    const string Wind = """
        shader_type spatial;
        render_mode cull_disabled;
        uniform sampler2D fibres: repeat_enable,filter_linear_mipmap;
        """+WindField.Code+"\n"+TreeFinish.Code+"""
        uniform bool foliage;
        uniform bool brush_arms = false;  // ↳ Nur die vier Wildformen lesen Gelenke aus dem zweiten Texturkanal
        uniform bool evergreen;
        uniform float wild_leafout = -1.;
        uniform sampler2D twigs : repeat_enable,filter_linear_mipmap;
        uniform vec4 climate;
        varying vec3 local;
        varying vec3 pigment;
        varying float coverage;
        varying vec3 local_axis;
        varying float foliage_density;
        void vertex(){
            if(brush_arms&&UV2.x>.5&&UV2.x<7.5){  // ↳ Die Hauptkrone und der Stamm bleiben im gewöhnlichen Windmodell
                int arm=int(UV2.x+.5)-1;  // ↳ Die Zweige sind im Netz ab eins durchnummeriert
                float pair=floor(INSTANCE_CUSTOM[arm/2]*255.+.5);  // ↳ Einen Kanal auf acht Bit zurückführen
                float strength=mod(floor(pair/((arm%2)==0?1.:16.)),16.);  // ↳ Die zwei Halbbytes des Kanals einzeln auswerten
                float turn=strength*.024;  // ↳ Höchstens rund 21 Grad zum Stamm drehen
                vec3 axis=vec3(-sin(UV2.y),0.,cos(UV2.y));  // ↳ Die Drehachse steht quer zur Zweigrichtung
                vec3 base=vec3(UV,0.);  // ↳ Der Ansatz liegt auf der Stammachse
                vec3 q=VERTEX-base;  // ↳ Um den Ansatz statt um die Wurzel drehen
                float a=sin(turn),b=cos(turn);  // ↳ Dieselbe Drehung für Blatt und Normale
                VERTEX=base+b*q+a*cross(axis,q)+(1.-b)*dot(axis,q)*axis;  // ↳ Die Länge des Zweigs und die Blattabstände bleiben erhalten
                NORMAL=b*NORMAL+a*cross(axis,NORMAL)+(1.-b)*dot(axis,NORMAL)*axis;  // ↳ Die Beleuchtung folgt dem ausgelenkten Blatt
            }  // ↳ Das gewöhnliche Windspiel folgt der Ausweichbewegung
            local = VERTEX;
            local_axis=NORMAL;
            vec3 tree = MODEL_MATRIX[3].xyz;
            float hue = sin(tree.x*5.31+tree.z*7.7);
            pigment=vec3(1.+hue*.14,1.+hue*.083,1.-hue*.115);
            foliage_density=1.;
            if(foliage && !evergreen){
                // Wald und Gebüsch folgen im Frühling dem Austrieb ihrer Art (LeafoutMap.BindWild).
                vec3 phase=wild_leafout>=0.?phenology_at(tree.xz,wild_leafout,.2):phenology(tree.xz);
                foliage_density=phase.x;
                vec3 copper=mix(vec3(1.75,.59,.56),vec3(1.54,.99,.51),.5+.5*hue);
                pigment*=mix(vec3(1.),copper,phase.y);
            }
            vec3 p=(MODEL_MATRIX*vec4(VERTEX,1.)).xyz;
            vec4 zone=surroundings(p.xz);
            vec2 flow=breeze(p,.42-.35*COLOR.a,zone.r);
            vec2 offset_world=flow*(.118*COLOR.a+.0027*max(p.y,0.));
            VERTEX.xz+=vec2(dot(MODEL_MATRIX[0].xz,offset_world),dot(MODEL_MATRIX[2].xz,offset_world));
            VERTEX.y-=COLOR.a*bp_season.z*(evergreen?.121:.063);
            coverage=1.;
            if(foliage){
                // If the eye is in the windbreak, open just the sight line to the
                // selected ground position. Use the same eye in shadow passes.
                vec3 eye=MAIN_CAM_INV_VIEW_MATRIX[3].xyz;
                vec3 forward=-MAIN_CAM_INV_VIEW_MATRIX[2].xyz;
                vec3 offset=p-eye;
                float depth=max(dot(forward,offset),0.);
                float target=bp_focus.w;
                float lateral=length(offset-depth*forward);
                float along=1.-smoothstep(target-3.,target,depth);
                float centre=1.-smoothstep(1.85+.071*depth,2.52+.103*depth,lateral);
                vec3 trunk=tree-eye;
                trunk.y=max(abs(trunk.y+5.)-5.,0.);
                float clearance=brush_arms?min(6.,length(MODEL_MATRIX[1].xyz)*.65):6.;  // ↳ Niedrige Hecken in der Nahansicht bis kurz vor der Kamera zeigen
                coverage=min(smoothstep(clearance,clearance+.45,length(trunk)),1.-along*centre);  // ↳ Die Sicht auf die aktive Figur weiterhin freihalten
            }
        }
        void fragment(){
            vec3 c=COLOR.rgb;
            float rough=.87;
            if(coverage<.999 && coverage<=fract(52.982*fract(dot(floor(FRAGCOORD.xy),vec2(.06711,.00584))))) discard;
            if(!FRONT_FACING) NORMAL=-NORMAL;
            if(foliage && COLOR.a>.01){
                vec3 axis=abs(cross(dFdx(local),dFdy(local)));
                vec2 uv=axis.z>max(axis.x,axis.y)?local.xy:(axis.y>axis.x?local.xz:local.yz);
                vec3 n=texture(fibres,uv*.022,-.65).rgb;
                vec3 coarse=texture(fibres,uv*.0077).rgb;
                float field=.43*n.r+.37*coarse.r+.20*n.g;
                float bare=(1.-foliage_density)*.71;
                float silhouette=field;
                if(!evergreen){
                    vec3 spray=texture(twigs,uv*.482+coarse.rg*.016,-.28).rgb;
                    float canopy_lod=1.-smoothstep(29.,95.,length(VERTEX));
                    silhouette=mix(field,.43*field+.57*spray.r,canopy_lod);
                    c*=1.+canopy_lod*(.48*(spray.g-.48)+.24*(spray.b-.42));
                }
                if(silhouette<.397+bare) discard;
                c*=vec3(.751,.89,.82)*pigment*(.39+.81*field+.343*(n.b-coarse.g));
                c=mix(c,vec3(.615,.635,.643),climate.z*smoothstep(.45,.87,field)*.82);
                NORMAL=normalize(NORMAL + (VIEW_MATRIX*vec4(n.r-.5,n.g-.4,n.b-.4,0.)).xyz*1.18);
            } else if(foliage){
                c*=bark(local,normalize(local_axis),VERTEX,NORMAL,rough);
            } else {
                c=mix(c,c*vec3(1.26,.86,.72),climate.y);
                c=mix(c,vec3(.557,.496,.377),climate.z*.72);
            }
            c*=.761*(1.-.14*bp_air.y);
            ALBEDO=OUTPUT_IS_SRGB ? c : pow(max(vec3(0.),c),vec3(2.2));
            BACKLIGHT=ALBEDO*(COLOR.a>.01?.26:0.);
            ROUGHNESS=rough;
            SPECULAR=.14;
        }
        """;  // ↳ Ergänzt das Feld Wind

    static readonly Dictionary<string,Shader> programs=[];  // ↳ Initialisiert programs mit []
    // Programs and surface scans survive a farm change. Their per-farm bindings
    // must be released while the render server can still free the texture RIDs.
    readonly List<ShaderMaterial> finishes=[];  // ↳ Initialisiert finishes mit []
    public override void _Notification(int what)  // ↳ Definiert die Aktion _Notification
    {  // ↳ Beginn von _Notification
        if(what!=NotificationPredelete)return;  // ↳ Beendet den Aufruf, falls what!=NotificationPredelete
        foreach(var material in finishes)material.Dispose();  // ↳ Verarbeitet jedes material aus finishes
        finishes.Clear();  // ↳ Leert finishes
        cover?.Dispose();  // ↳ Setzt _Notification fort
        openSoil?.Dispose();  // ↳ Gibt auch die Bodenmaske in Zehntelmetern frei.
        Contacts.Dispose();  // ↳ Gibt Contacts frei
    }  // ↳ Ende von _Notification

    ShaderMaterial Finish(string code,Texture2D? texture=null)  // ↳ Definiert Finish mit Rückgabetyp ShaderMaterial
    {  // ↳ Beginn von Finish
        if(!programs.TryGetValue(code,out var shader))programs[code]=shader=new Shader{Code=code};  // ↳ Setzt programs[code] auf shader=new Shader{Code=code}, falls !programs.TryGetValue(code,out var…
        var material=new ShaderMaterial { Shader=shader };  // ↳ Initialisiert material mit ein neues Objekt vom Typ ShaderMaterial
        finishes.Add(material);  // ↳ Ergänzt material in finishes
        if (texture!=null) material.SetShaderParameter("fibres",texture);  // ↳ Ruft material.SetShaderParameter auf, falls texture!=null
        if(code==Meadow||code==Wind||code==Grass)WindField.Bind(material);  // ↳ Ruft WindField.Bind mit material auf, falls code==Meadow||code==Wind||code==Grass
        if(code==Meadow){  // ↳ Führt den Zweig aus, wenn code==Meadow
            material.SetShaderParameter("cover",cover??throw new InvalidOperationException("Geländemaske fehlt"));  // ↳ Ruft material.SetShaderParameter auf
            material.SetShaderParameter("open_soil",openSoil??throw new InvalidOperationException("Bodenmaske fehlt"));  // ↳ Halme enden am runden Rand offener Erde.
            Haven.Get("Gras","Halme").Bind(material,"sward");  // ↳ Ruft Bind auf
            WindField.BindWater(material);  // ↳ Ruft WindField.BindWater mit material auf
            material.SetShaderParameter("sward_mask",GD.Load<Texture2D>("res://Surfaces/grass_bermuda_01_alpha_1k.jpg"));  // ↳ Ruft material.SetShaderParameter auf
        }  // ↳ Ende von Bedingung code==Meadow
        if(code==Ripple)WorldView.MirrorSky(material);  // ↳ Ruft WorldView.MirrorSky mit material auf, falls code==Ripple
        if(code==Rock)Haven.Get("Stein","Fels").Bind(material,"rock");  // ↳ Ruft Bind auf, falls code==Rock
        if(code==Wind){TreeFinish.Bind(material);material.SetShaderParameter("twigs",Thicket());}  // ↳ Führt den Zweig aus, wenn code==Wind
        return material;  // ↳ Liefert material
    }  // ↳ Ende von Finish

    static float[] Grid()  // ↳ Definiert Grid mit Rückgabetyp float[]
    {  // ↳ Beginn von Grid
        var coords = new List<float>();  // ↳ Initialisiert coords mit ein neues Objekt vom Typ List<float>
        for(int i=1;i<=42;i++) coords.Add(i);  // ↳ Wiederholt den Schritt, solange i<=42
        for(float p=44;p<336;p+=Math.Clamp((p-37)/13,2,9)) coords.Add(p);  // ↳ Wiederholt den Schritt, solange p<336
        var half = coords.ToArray();  // ↳ Initialisiert half mit ein Array aus coords
        coords.Clear();  // ↳ Leert coords
        for(int i=half.Length-1;i>=0;i--) coords.Add(-half[i]);  // ↳ Wiederholt den Schritt, solange i>=0
        coords.Add(0); coords.AddRange(half);  // ↳ Ergänzt 0 in coords
        return coords.ToArray();  // ↳ Liefert ein Array aus coords
    }  // ↳ Ende von Grid

    static Geometry Ground(uint seed, List<(Vector3 centre,float radius)> shade)  // ↳ Definiert Ground mit Rückgabetyp Geometry
    {  // ↳ Beginn von Ground
        var m = new Geometry();  // ↳ Initialisiert m mit ein neues Objekt vom Typ Geometry
        var axis = Grid();  // ↳ Initialisiert axis mit Grid()
        int n=axis.Length;  // ↳ Initialisiert n mit axis.Length
        var elevation=new float[n*n];  // ↳ Initialisiert elevation mit new float[n*n]
        var occlusion=new float[n*n];  // ↳ Initialisiert occlusion mit new float[n*n]
        Array.Fill(occlusion,1f);  // ↳ Ruft Array.Fill auf
        int FirstIndex(float x) {  // ↳ Definiert die lokale Funktion FirstIndex
            int k=Array.BinarySearch(axis,x);  // ↳ Initialisiert k mit Array.BinarySearch(axis,x)
            return k<0?~k:k;  // ↳ Liefert je nach k<0 entweder ~k oder k
        }  // ↳ Ende von FirstIndex
        // Rasterise just the few grid points below each crown.
        foreach(var (centre,radius) in shade) {  // ↳ Setzt Ground fort
            int left=FirstIndex(centre.X-radius), back=FirstIndex(centre.Z-radius);  // ↳ Legt left, back vom Typ int an
            for(int j=back;j<n && axis[j]<=centre.Z+radius;j++)  // ↳ Wiederholt den Schritt, solange j<n && axis[j]<=centre.Z+radius
            for(int i=left;i<n && axis[i]<=centre.X+radius;i++) {  // ↳ Wiederholt den Schritt, solange i<n && axis[i]<=centre.X+radius
                float dx=axis[i]-centre.X,dz=axis[j]-centre.Z;  // ↳ Legt dx, dz vom Typ float an
                float light=.56f+.44f*Ramp(0,radius*radius,dx*dx+dz*dz);  // ↳ Initialisiert light mit .56f+.44f*Ramp(0,radius*radius,dx*dx+dz*dz…
                occlusion[i+j*n]=Min(occlusion[i+j*n],light);  // ↳ Setzt occlusion[i+j*n] auf Min(occlusion[i+j*n],light)
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Ground
        for(int j=0;j<n;j++)for(int i=0;i<n;i++)  // ↳ Wiederholt den Schritt, solange j<n
            elevation[i+j*n]=Height(axis[i],axis[j],seed);  // ↳ Setzt elevation[i+j*n] auf Height(axis[i],axis[j],seed)
        for(int j=0;j<n;j++)for(int i=0;i<n;i++) {  // ↳ Wiederholt den Schritt, solange j<n
            int v=i+j*n;  // ↳ Initialisiert v mit i+j*n
            int l=Math.Max(i-1,0),r=Math.Min(i+1,n-1),b=Math.Max(j-1,0),f=Math.Min(j+1,n-1);  // ↳ Legt l, r, b, f vom Typ int an
            float x=axis[i],z=axis[j], h=elevation[v];  // ↳ Legt x, z, h vom Typ float an
            var normal=new Vector3((elevation[l+j*n]-elevation[r+j*n])/(axis[r]-axis[l]),1,  // ↳ Initialisiert normal mit new Vector3((elevation[l+j*n]-elevation[r…
                (elevation[i+b*n]-elevation[i+f*n])/(axis[f]-axis[b])).Normalized();  // ↳ Übergibt (elevation[i+b*n]-elevation[i+f*n])/(axis…
            float warmth=Noise(x*.084f,z*.084f,seed+2), fine=Noise(x*.45f,z*.45f,seed+1);  // ↳ Legt warmth, fine vom Typ float an
            float bank=Max(Ramp(.03f,-.41f,h),.68f*Ramp(.86f,.53f,normal.Y));  // ↳ Initialisiert bank mit Max(Ramp(.03f,-.41f,h),.68f*Ramp(.86f,.53f…
            m.Add(new(x,h,z),normal,new(warmth,fine,bank,occlusion[v]));  // ↳ Ergänzt new(x,h,z) in m
            if(i>0&&j>0&&!(x>-36&&x<=36&&z>-36&&z<=36))m.Quad(v-n-1,v-n,v,v-1);  // ↳ Ruft m.Quad auf, falls i>0&&j>0&&!(x>-36&&x<=36&&z>-36&&z<=36)
        }  // ↳ Ende von Zählschleife
        return m;  // ↳ Liefert m
    }  // ↳ Ende von Ground

    // A compact elevation field for approximating reflections. Its values are
    // rebuilt from the generated hills and tree cover, never from a backdrop.
    static Texture2D Shore(uint seed,List<(Vector3 centre,float radius)> shade)  // ↳ Definiert Shore mit Rückgabetyp Texture2D
    {  // ↳ Beginn von Shore
        const int w=256,h=128;  // ↳ Legt w, h vom Typ int an
        var pixels=new byte[w*h];  // ↳ Initialisiert pixels mit new byte[w*h]
        static byte Pack(float y)=>(byte)Math.Clamp((y-WaterLevel)*255/38,0,255);  // ↳ Definiert die lokale Funktion Pack
        for(int i=0;i<w;i++)for(int j=0;j<h;j++)  // ↳ Wiederholt den Schritt, solange i<w
            pixels[i+j*w]=Pack(Height((i+.5f)*144/w-55,(j+.5f)*72/h-91,seed));  // ↳ Setzt pixels[i+j*w] auf Pack(Height((i+.5f)*144/w-55,(j+.5f…
        foreach(var (p,radius) in shade) {  // ↳ Setzt Shore fort
            if(radius<1.6f)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls radius<1.6f
            int left=Math.Max(0,(int)Floor((p.X-radius+55)*w/144));  // ↳ Initialisiert left mit den größeren Wert aus (0,(int)Floor((p.X-radius+55)*w/144))
            int back=Math.Max(0,(int)Floor((p.Z-radius+91)*h/72));  // ↳ Initialisiert back mit den größeren Wert aus (0,(int)Floor((p.Z-radius+91)*h/72))
            int right=Math.Min(w,(int)Ceiling((p.X+radius+55)*w/144));  // ↳ Initialisiert right mit den kleineren Wert aus (w,(int)Ceiling((p.X+radius+55)*w/144))
            int front=Math.Min(h,(int)Ceiling((p.Z+radius+91)*h/72));  // ↳ Initialisiert front mit den kleineren Wert aus (h,(int)Ceiling((p.Z+radius+91)*h/72))
            for(int j=back;j<front;j++)for(int i=left;i<right;i++){  // ↳ Wiederholt den Schritt, solange j<front
                float dx=(i+.5f)*144/w-55-p.X,dz=(j+.5f)*72/h-91-p.Z;  // ↳ Legt dx, dz vom Typ float an
                float r=(dx*dx+dz*dz)/(radius*radius);  // ↳ Initialisiert r mit (dx*dx+dz*dz)/(radius*radius)
                if(r<1)pixels[i+j*w]=Math.Max(pixels[i+j*w],Pack(p.Y+(6+radius)*(1-r*.52f)));  // ↳ Setzt pixels[i+j*w] auf den größeren Wert aus (pixels[i+j*w],Pack(p.Y+(6+radius)*(1-r*…, falls r<1
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Shore
        using var img=Image.CreateFromData(w,h,false,Image.Format.R8,pixels);  // ↳ Initialisiert img mit Image.CreateFromData(w,h,false,Image…
        return ImageTexture.CreateFromImage(img);  // ↳ Liefert ImageTexture.CreateFromImage(img)
    }  // ↳ Ende von Shore

    static Geometry Water(uint seed)  // ↳ Definiert Water mit Rückgabetyp Geometry
    {  // ↳ Beginn von Water
        var m=new Geometry();  // ↳ Initialisiert m mit ein neues Objekt vom Typ Geometry
        const int width=177;  // ↳ Initialisiert width mit 177
        for(int j=0;j<=88;j++)for(int i=0;i<width;i++) {  // ↳ Wiederholt den Schritt, solange j<=88
            float x=-27 + i*.5f,z=-80 + j*.5f;  // ↳ Legt x, z vom Typ float an
            float depth=WaterLevel-Height(x,z,seed);  // ↳ Initialisiert depth mit WaterLevel-Height(x,z,seed)
            int v=m.Add(new(x,WaterLevel,z),Up,new(Ramp(-.07f,1.22f,depth),0,0));  // ↳ Initialisiert v mit m.Add(new(x,WaterLevel,z),Up,new(Ramp(-…
            if(i>0&&j>0)m.Quad(v-width-1,v-width,v,v-1);  // ↳ Ruft m.Quad auf, falls i>0&&j>0
        }  // ↳ Ende von Zählschleife
        return m;  // ↳ Liefert m
    }  // ↳ Ende von Water
static Vector3 Radial(float angle)=>new(Cos(angle),0,Sin(angle));  // ↳ Radial liefert eine neue Instanz mit (Cos(angle),0,Sin(angle))
    static Color Tint(Color c,float value,float motion=0) =>  // ↳ Tint liefert eine neue Instanz mit (c.R*value,c.G*value,c.B*value,motion)
        new(c.R*value,c.G*value,c.B*value,motion);  // ↳ Ergänzt die Deklaration von Tint

    static Geometry Outcrop(Random rng)  // ↳ Definiert Outcrop mit Rückgabetyp Geometry
    {  // ↳ Beginn von Outcrop
        // Weathered stones are embedded in the bank. Offset, irregular rings
        // give each block a different tilted top profile and a mossy crown.
        var m=new Geometry();  // ↳ Initialisiert m mit ein neues Objekt vom Typ Geometry
        Color slate=new("938d7b"), lichen=new("9a996e");  // ↳ Legt slate, lichen vom Typ Color an
        const int sides=9;  // ↳ Initialisiert sides mit 9
        var centre=new Vector3(.13f,.64f,-.2f);  // ↳ Initialisiert centre mit ein neues Objekt vom Typ Vector3
        int cap=m.Add(centre,Up,Tint(lichen,.88f));  // ↳ Initialisiert cap mit m.Add(centre,Up,Tint(lichen,.88f))
        for(int j=0;j<4;j++)for(int i=0;i<sides;i++){  // ↳ Wiederholt den Schritt, solange j<4
            float a=Tau*i/sides+.12f*j;  // ↳ Initialisiert a mit Tau*i/sides+.12f*j
            float r=(j==0?.86f:j==3?.61f:1)*(.81f+rng.NextSingle()*.37f);  // ↳ Initialisiert r mit (j==0?.86f:j==3?.61f:1)*(.81f+rng…
            float h=(j==0?-.64f:j==1?.04f:j==2?.31f:.535f)+rng.NextSingle()*.13f;  // ↳ Initialisiert h mit (j==0?-.64f:j==1?.04f:j==2?.31f:.535f)+rng…
            Vector3 at=Radial(a)*new Vector3(r,1,r*.73f)+Up*h;  // ↳ Initialisiert at mit Radial(a)*new Vector3(r,1,r*.73f)+Up*h
            if(j==3)at+=new Vector3(.15f,.0f,-.17f);  // ↳ Ergänzt at um new Vector3(.15f,.0f,-.17f), falls j==3
            var n=(Radial(a)+Up*(j==0?-.23f:j==3?2.36f:.56f)).Normalized();  // ↳ Initialisiert n mit (Radial(a)+Up*(j==0?-.23f:j==3?2.36f:.56f)…
            float shade=.68f+.076f*j+.1f*rng.NextSingle();  // ↳ Initialisiert shade mit .68f+.076f*j+.1f*rng.NextSingle()
            int v=m.Add(at,n,Tint(j==3&&rng.NextSingle()>.35f?lichen:slate,shade));  // ↳ Initialisiert v mit m.Add(at,n,Tint(j==3&&rng.NextSingle()>…
            int next=i==sides-1 ? v-sides+1 : v+1;  // ↳ Initialisiert next mit je nach i==sides-1 entweder v-sides+1 oder v+1
            if(j>0)m.Quad(v-sides,next-sides,next,v);  // ↳ Ruft m.Quad auf, falls j>0
            if(j==3)m.Face(cap,v,next);  // ↳ Ruft m.Face auf, falls j==3
        }  // ↳ Ende von Zählschleife
        return m;  // ↳ Liefert m
    }  // ↳ Ende von Outcrop

    // Every bough has a tapered cross section. Shared normals across each ring
    // and a little variation along the bark prevent a faceted trunk silhouette.
    static void Limb(Geometry m, Vector3 start, Vector3 end, float r0, float r1, int sides)  // ↳ Definiert die Aktion Limb
    {  // ↳ Beginn von Limb
        var axis=(end-start).Normalized();  // ↳ Initialisiert axis mit (end-start).Normalized()
        var side=axis.Cross(Abs(axis.Z)>.8f ? Vector3.Right : Vector3.Back).Normalized();  // ↳ Initialisiert side mit axis.Cross(Abs(axis.Z)>.8f ? Vector3.Right…
        var other=axis.Cross(side);  // ↳ Initialisiert other mit axis.Cross(side)
        Color wood=new("71523a");  // ↳ Initialisiert wood mit eine neue Instanz mit ("71523a")
        int begin=m.Vertices.Count;  // ↳ Initialisiert begin mit m.Vertices.Count
        for(int i=0;i<sides;i++) {  // ↳ Wiederholt den Schritt, solange i<sides
            float a=Tau*i/sides;  // ↳ Initialisiert a mit Tau*i/sides
            var n=side*Cos(a)+other*Sin(a);  // ↳ Initialisiert n mit side*Cos(a)+other*Sin(a)
            float stripe=.91f+.10f*Cos(a*2)+.09f*Sin(a*5);  // ↳ Initialisiert stripe mit .91f+.10f*Cos(a*2)+.09f*Sin(a*5)
            m.Add(start+n*r0,n,Tint(wood,stripe*.76f));  // ↳ Ergänzt start+n*r0 in m
            m.Add(end+n*r1,n,Tint(wood,stripe));  // ↳ Ergänzt end+n*r1 in m
            int j=begin+2*i, k=begin+2*((i+1)%sides);  // ↳ Legt j, k vom Typ int an
            m.Quad(j,j+1,k+1,k);  // ↳ Ruft m.Quad auf
        }  // ↳ Ende von Zählschleife
    }  // ↳ Ende von Limb

    // A branch tip consists of a continuous irregular inner canopy and small,
    // individually oriented sprays. Its underside is shaded by the foliage above.
    static void Crown(Geometry m,Random rng,Vector3 centre,Vector3 size,Color leaves,bool small)  // ↳ Definiert die Aktion Crown
    {  // ↳ Beginn von Crown
        int sides=small?5:7;  // ↳ Initialisiert sides mit je nach small entweder 5 oder 7
        const int rings=2;  // ↳ Initialisiert rings mit 2
        float phase=rng.NextSingle()*Tau;  // ↳ Initialisiert phase mit rng.NextSingle()*Tau
        int bottom=m.Add(centre-Up*size.Y,Vector3.Down,Tint(leaves,.51f,.35f));  // ↳ Initialisiert bottom mit m.Add(centre-Up*size.Y,Vector3.Down,Tint…
        int top=m.Add(centre+Up*size.Y,Up,Tint(leaves,1.19f,.72f));  // ↳ Initialisiert top mit m.Add(centre+Up*size.Y,Up,Tint(leaves,1…
        for(int r=0;r<rings;r++) {  // ↳ Wiederholt den Schritt, solange r<rings
            float y=Sin((r+1)*PI/(rings+1)-PI*.5f);  // ↳ Initialisiert y mit Sin((r+1)*PI/(rings+1)-PI*.5f)
            for (int i=0;i<sides;i++) {  // ↳ Wiederholt den Schritt, solange i<sides
                var outward=Radial(phase+i*Tau/sides+r*.21f)*Sqrt(1-y*y) + Up*y;  // ↳ Initialisiert outward mit Radial(phase+i*Tau/sides+r*.21f)*Sqrt…
                int v=m.Add(centre+outward*size*(.77f+rng.NextSingle()*.53f),  // ↳ Initialisiert v mit m.Add(centre+outward*size*(.77f+rng…
                    (outward+Up*.44f).Normalized(),  // ↳ Übergibt (outward+Up*.44f).Normalized()
                    Tint(leaves,.73f+y*.27f+rng.NextSingle()*.27f,.43f+.16f*y));  // ↳ Übergibt Tint(leaves,.73f+y*.27f+rng.NextSingle()*…
                int next=i==sides-1 ? v-sides+1 : v+1;  // ↳ Initialisiert next mit je nach i==sides-1 entweder v-sides+1 oder v+1
                if(r==0)m.Face(bottom,next,v);  // ↳ Ruft m.Face auf, falls r==0
                else m.Quad(v-sides,next-sides,next,v);  // ↳ Führt den Alternativzweig aus
                if(r==rings-1)m.Face(top,v,next);  // ↳ Ruft m.Face auf, falls r==rings-1
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Zählschleife
        for(int k=0;k<(small?9:20);k++) {  // ↳ Wiederholt den Schritt, solange k<(small?9:20)
            float angle=phase+k*2.399963f;  // ↳ Initialisiert angle mit phase+k*2.399963f
            float y=rng.NextSingle()*1.94f-.97f;  // ↳ Initialisiert y mit rng.NextSingle()*1.94f-.97f
            var radial=Radial(angle)*Sqrt(1-y*y)+Up*y;  // ↳ Initialisiert radial mit Radial(angle)*Sqrt(1-y*y)+Up*y
            var normal=(radial+Up*.56f).Normalized();  // ↳ Initialisiert normal mit (radial+Up*.56f).Normalized()
            float scale=(.39f+rng.NextSingle()*.23f)*size.X;  // ↳ Initialisiert scale mit (.39f+rng.NextSingle()*.23f)*size.X
            var at=centre+radial*size*.78f;  // ↳ Initialisiert at mit centre+radial*size*.78f
            var side=radial.Cross(Up).Normalized()*scale*.55f;  // ↳ Initialisiert side mit radial.Cross(Up).Normalized()*scale*.55f
            var dir=(radial+Up*.24f)*scale;  // ↳ Initialisiert dir mit (radial+Up*.24f)*scale
            var lift=Up*scale*(rng.NextSingle()-.6f);  // ↳ Initialisiert lift mit Up*scale*(rng.NextSingle()-.6f)
            float shade=.86f+y*.24f+rng.NextSingle()*.31f;  // ↳ Initialisiert shade mit .86f+y*.24f+rng.NextSingle()*.31f
            Color shadow=Tint(leaves,shade*.82f,.48f), sun=Tint(leaves,shade*1.12f,.75f);  // ↳ Legt shadow, sun vom Typ Color an
            var sideA=at-side+lift;  // ↳ Initialisiert sideA mit at-side+lift
            var sideB=at+side-lift;  // ↳ Initialisiert sideB mit at+side-lift
            m.Leaf(sideA,sideB,at+side*.4f+dir,normal,shadow,sun);  // ↳ Ruft m.Leaf auf
            if(!small)m.Leaf(sideB,sideA+dir*.42f,at-side*.79f+dir*.92f,normal,shadow,sun);  // ↳ Ruft m.Leaf auf, falls !small
        }  // ↳ Ende von Zählschleife
    }  // ↳ Ende von Crown

    static Geometry Broadleaf(Random rng, Color foliage,bool small)  // ↳ Definiert Broadleaf mit Rückgabetyp Geometry
    {  // ↳ Beginn von Broadleaf
        var m=new Geometry();  // ↳ Initialisiert m mit ein neues Objekt vom Typ Geometry
        var lean=Radial(Tau*rng.NextSingle())*(small?.39f:.46f);  // ↳ Initialisiert lean mit Radial(Tau*rng.NextSingle())*(small?.39f:…
        Vector3 basePoint=Up*-.56f, crotch=Up*(small?1.98f:2.31f)+lean;  // ↳ Legt basePoint, crotch vom Typ Vector3 an
        Limb(m,basePoint,crotch,.27f,.17f,small?5:11);  // ↳ Ruft Limb auf
        Limb(m,crotch,Up*5.7f+lean*1.7f,.17f,.07f,small?4:8);  // ↳ Ruft Limb auf
        if(!small)for(int root=0;root<5;root++)  // ↳ Führt den Zweig aus, wenn !small
            Limb(m,Up*.43f+lean*.17f,Radial(root*1.26f)*.54f-Up*.17f,.17f,.081f,6);  // ↳ Ruft Limb auf
        int boughs=small?6:8;  // ↳ Initialisiert boughs mit je nach small entweder 6 oder 8
        for(int k=0;k<boughs;k++) {  // ↳ Wiederholt den Schritt, solange k<boughs
            float height=(float)k/boughs;  // ↳ Initialisiert height mit (float)k/boughs
            float angle=k*2.399963f+rng.NextSingle()*.21f;  // ↳ Initialisiert angle mit k*2.399963f+rng.NextSingle()*.21f
            var start=crotch+Up*(height*2.58f)+lean*(height*.58f);  // ↳ Initialisiert start mit crotch+Up*(height*2.58f)+lean*(height*.58f…
            var side=Radial(angle+PI/2);  // ↳ Initialisiert side mit Radial(angle+PI/2)
            var dir=Radial(angle);  // ↳ Initialisiert dir mit Radial(angle)
            var mid=start+dir*(1.31f-height*.54f)+Up*(.57f+rng.NextSingle()*.56f);  // ↳ Initialisiert mid mit start+dir*(1.31f-height*.54f)+Up*(.57f+rng…
            Limb(m,start,mid,.115f-height*.056f,.048f,small?3:6);  // ↳ Ruft Limb auf
            int forks=small?1:2;  // ↳ Initialisiert forks mit je nach small entweder 1 oder 2
            for(int j=0;j<forks;j++) {  // ↳ Wiederholt den Schritt, solange j<forks
                var end=mid+dir*(.73f-height*.34f)+side*(j==0?.58f:-.68f)+Up*(.54f+rng.NextSingle()*.68f);  // ↳ Initialisiert end mit mid+dir*(.73f-height*.34f)+side*(j==0?…
                if(!small)Limb(m,mid,end,.058f,.016f,4);  // ↳ Ruft Limb auf, falls !small
                float width=small?1.99f:1.04f+rng.NextSingle()*.49f;  // ↳ Initialisiert width mit je nach small entweder 1.99f oder 1.04f+rng…
                Crown(m,rng,end,new(width,width*(.84f+.42f*height),width*.91f),  // ↳ Ruft Crown auf
                    Tint(foliage,.89f+.20f*height+.11f*rng.NextSingle()),small);  // ↳ Übergibt Tint(foliage,.89f+.20f*height+.11f*rng…
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Zählschleife
        Crown(m,rng,lean*1.42f+Up*7.3f,new(1.7f,1.64f,1.58f),Tint(foliage,1.05f),small);  // ↳ Ruft Crown auf
        return m;  // ↳ Liefert m
    }  // ↳ Ende von Broadleaf

    // Whorls with sagging midribs, pointed tips and offset featherlets.
    static Geometry Spruce(Random rng,bool small)  // ↳ Definiert Spruce mit Rückgabetyp Geometry
    {  // ↳ Beginn von Spruce
        var m=new Geometry();  // ↳ Initialisiert m mit ein neues Objekt vom Typ Geometry
        Limb(m,-Up*.46f,Up*11.4f,.22f,.022f,small?4:8);  // ↳ Ruft Limb auf
        Color needles=new("375537");  // ↳ Initialisiert needles mit eine neue Instanz mit ("375537")
        int count=small?56:64;  // ↳ Initialisiert count mit je nach small entweder 56 oder 64
        for(int i=0;i<count;i++) {  // ↳ Wiederholt den Schritt, solange i<count
            float t=(float)i/count;  // ↳ Initialisiert t mit (float)i/count
            float angle=i*2.399963f+rng.NextSingle()*.51f;  // ↳ Initialisiert angle mit i*2.399963f+rng.NextSingle()*.51f
            var dir=Radial(angle);  // ↳ Initialisiert dir mit Radial(angle)
            var side=Radial(angle+.5f*PI);  // ↳ Initialisiert side mit Radial(angle+.5f*PI)
            float spread=(1-t)*2.12f+.21f;  // ↳ Initialisiert spread mit (1-t)*2.12f+.21f
            var root=Up*(1.85f+t*9.1f);  // ↳ Initialisiert root mit Up*(1.85f+t*9.1f)
            Vector3 At(float u)=>root+dir*(spread*u)+Up*((.78f*t-.48f)*u-.82f*Sin(PI*u));  // ↳ Definiert die lokale Funktion At
            var tip=At(1);  // ↳ Initialisiert tip mit At(1)
            var bend=At(.42f);  // ↳ Initialisiert bend mit At(.42f)
            var light=Tint(needles,.91f+t*.3f+rng.NextSingle()*.2f,.37f);  // ↳ Initialisiert light mit Tint(needles,.91f+t*.3f+rng.NextSingle()*…
            var shadow=Tint(needles,.57f+t*.16f,.19f);  // ↳ Initialisiert shadow mit Tint(needles,.57f+t*.16f,.19f)
            int segments=small?2:5;  // ↳ Initialisiert segments mit je nach small entweder 2 oder 5
            for(int k=0;k<segments;k++) {  // ↳ Wiederholt den Schritt, solange k<segments
                float u=(float)k/segments;  // ↳ Initialisiert u mit (float)k/segments
                var origin=At(u);  // ↳ Initialisiert origin mit At(u)
                var end=At((k+1f)/segments);  // ↳ Initialisiert end mit At((k+1f)/segments)
                float width=spread*(.59f-.52f*u);  // ↳ Initialisiert width mit spread*(.59f-.52f*u)
                for(int sign=-1;sign<=1;sign+=2) {  // ↳ Wiederholt den Schritt, solange sign<=1
                    var normal=(Up+dir*.65f+side*(sign*.62f)).Normalized();  // ↳ Initialisiert normal mit (Up+dir*.65f+side*(sign*.62f)).Normalized(…
                    var fan=side*sign*width;  // ↳ Initialisiert fan mit side*sign*width
                    var point=origin+fan+dir*(.23f*spread)+Up*(.29f*u-.19f+rng.NextSingle()*.17f);  // ↳ Initialisiert point mit origin+fan+dir*(.23f*spread)+Up*(.29f*u-…
                    m.Leaf(origin,end,point,normal,shadow,light);  // ↳ Ruft m.Leaf auf
                    if(!small && k<3) {  // ↳ Führt den Zweig aus, wenn !small && k<3
                        var inner=origin+fan*.53f-Up*.12f;  // ↳ Initialisiert inner mit origin+fan*.53f-Up*.12f
                        m.Leaf(origin,inner,point+Up*.12f,normal,shadow,light);  // ↳ Ruft m.Leaf auf
                        m.Leaf(inner,end,point+dir*.21f-Up*.28f,normal,shadow,light);  // ↳ Ruft m.Leaf auf
                    }  // ↳ Ende von Bedingung !small && k<3
                }  // ↳ Ende von Zählschleife
            }  // ↳ Ende von Zählschleife
            if(!small && i%4==0)Limb(m,root,bend,.043f,.014f,4);  // ↳ Ruft Limb auf, falls !small && i%4==0
            m.Leaf(root,bend+side*.17f,tip,(dir+Up).Normalized(),shadow,light);  // ↳ Ruft m.Leaf auf
        }  // ↳ Ende von Zählschleife
        return m;  // ↳ Liefert m
    }  // ↳ Ende von Spruce

    // The short meadow layers use the same metre grid as WayMap, without
    // drawing its boundaries. Several tuft and flower forms share a material.
    const byte ContourOnly=1;  // ↳ Sperrt den Grasbüschel, ohne den Untergrund eines ganzen Meters umzufärben.
    const int Span=72, Border=Span/2, MaskWidth=Span+2, Patch=12;  // ↳ Legt Span, Border, MaskWidth, Patch vom Typ int an
    // A clump can straddle cell edges. Test all touched cells, including the
    // maximum wind bend, to keep blades and flowers clear of beds and paths.
    readonly record struct Clump(int A,int B,int C,int D,Transform3D Pose)  // ↳ Definiert den Datensatz Clump
    {  // ↳ Beginn von Clump
        static bool Free(byte[] cells,int i,bool flowers)=>GrassSpace(cells,i)&&(!flowers||cells[i+2]==0);  // ↳ Blüten behalten ihre bisherige Wurzelprüfung, Gras wird innerhalb des Meters zugeschnitten.
        public bool Visible(byte[] cells,bool flowers)=>Free(cells,A,flowers)&&Free(cells,B,flowers)&&Free(cells,C,flowers)&&Free(cells,D,flowers);  // ↳ Prüft die vier vom Büschel berührten Ecken.
    }  // ↳ Ende von Clump
    sealed class Sector  // ↳ Definiert die Klasse Sector
    {  // ↳ Beginn von Sector
        public required Clump[] Plants;  // ↳ Legt Plants vom Typ Clump[] an
        public required MultiMesh Batch;  // ↳ Legt Batch vom Typ MultiMesh an
        public Vector3 Center;  // ↳ Legt Center vom Typ Vector3 an
        public float Floor,Ceiling;  // ↳ Legt Floor, Ceiling vom Typ float an
        public int Rate=100;  // ↳ Initialisiert Rate mit 100
        public bool[]? Flowers;  // ↳ Verweist nur bei Blütenbüscheln auf die lebende Wiesenmaske dieser Landschaft.
        public bool Petals=>Flowers!=null;  // ↳ Unterscheidet Blüten von der durchgehenden Grasnarbe.
        public List<Vector3>? FlowerRoots;  // ↳ Merkt ausschließlich die tatsächlich hochgeladenen Blütenwurzeln für die bildlose Prüfung.
        public int SodIndex=-1;  // ↳ Initialisiert SodIndex mit -1
        public bool LowGrass=>SodIndex>=0;  // ↳ LowGrass liefert SodIndex>=0
        public MultiMeshInstance3D Node=null!;  // ↳ Initialisiert Node mit null!
        public void Update(byte[] cells,Relief? relief=null)  // ↳ Definiert die Aktion Update
        {  // ↳ Beginn von Update
            FlowerRoots?.Clear();  // ↳ Entfernt vor dem Neuaufbau auch die Wurzeln gemähter Büschel.
            int count=0;  // ↳ Initialisiert count mit 0
            Floor=float.MaxValue;Ceiling=float.MinValue;  // ↳ Setzt Floor auf float.MaxValue
            foreach(var plant in Plants)  // ↳ Verarbeitet jedes plant aus Plants
                if(plant.Visible(cells,Petals) && (Rate==100 ||  // ↳ Die Grasnarbe bleibt in angeschnittenen Wiesenmetern erhalten.
                    (int)(MathF.Abs(plant.Pose.Origin.X*239.7f+plant.Pose.Origin.Z*151.3f)*100)%100<Rate)){  // ↳ Verknüpft die Teilausdrücke mit <
                    var pose=plant.Pose;  // ↳ Initialisiert pose mit plant.Pose
                    if(Flowers!=null){  // ↳ Prüft die Wurzel unabhängig von der darüber geneigten Blüte.
                        int root=Index((int)MathF.Floor(pose.Origin.X),(int)MathF.Floor(pose.Origin.Z));  // ↳ Auch westlich des Ursprungs zählt die darunterliegende Zelle.
                        if(!Flowers[root]||cells[root]!=0||cells[root+1]!=0||cells[root+2]!=0)continue;  // ↳ Verhindert Blüten auf gemähten oder belegten Bodenmetern.
                    }  // ↳ Ende der Wurzelprüfung.
                    if(relief!=null){  // ↳ Führt den Zweig aus, wenn relief!=null
                    float x=pose.Origin.X,z=pose.Origin.Z;  // ↳ Legt x, z vom Typ float an
                    pose.Origin.Y=(float)relief.Sample(x,z);  // ↳ Setzt pose.Origin.Y auf (float)relief.Sample(x,z)
                    if(LowGrass){  // ↳ Führt den Zweig aus, wenn LowGrass
                        // Tilt the sward with graded land, maintaining its mowing cell.
                        float dx=(float)(relief.Sample(x+.5f,z)-relief.Sample(x-.5f,z));  // ↳ Initialisiert dx mit (float)(relief.Sample(x+.5f,z)-relief…
                        float dz=(float)(relief.Sample(x,z+.5f)-relief.Sample(x,z-.5f));  // ↳ Initialisiert dz mit (float)(relief.Sample(x,z+.5f)-relief…
                        var tilt=new Basis(new Vector3(1,dx,0),Up,new Vector3(0,dz,1));  // ↳ Initialisiert tilt mit ein neues Objekt vom Typ Basis
                        pose.Basis=tilt*pose.Basis;  // ↳ Setzt pose.Basis auf tilt*pose.Basis
                    }  // ↳ Ende von Bedingung LowGrass
                }  // ↳ Ende von Bedingung relief!=null
                    Floor=Min(Floor,pose.Origin.Y);Ceiling=Max(Ceiling,pose.Origin.Y);  // ↳ Setzt Floor auf Min(Floor,pose.Origin.Y)
                    FlowerRoots?.Add(pose.Origin);  // ↳ Übernimmt genau die Position des zugehörigen sichtbaren Büschels.
                    Batch.SetInstanceTransform(count++,pose);  // ↳ Ruft Batch.SetInstanceTransform auf
                }  // ↳ Ende von Bedingung plant.Visible(cells) && (Rate=…
            Batch.VisibleInstanceCount=count;  // ↳ Setzt Batch.VisibleInstanceCount auf count
            if(count==0)Floor=Ceiling=0;  // ↳ Setzt Floor auf Ceiling=0, falls count==0
            // MultiMesh bounds otherwise include unused transforms and can
            // extend from a distant patch back to the origin of the map.
            Batch.CustomAabb=new Aabb(new(Center.X-Patch/2-1,Floor-.3f,Center.Z-Patch/2-1),  // ↳ Setzt Batch.CustomAabb auf ein neues Objekt vom Typ Aabb
                new(Patch+2,Ceiling-Floor+1.75f,Patch+2));  // ↳ Übergibt new(Patch+2,Ceiling-Floor+1.75f,Patch+2)
        }  // ↳ Ende von Update
    }  // ↳ Ende von Sector

    readonly List<Sector> sectors=[];  // ↳ Initialisiert sectors mit []
    readonly List<ShaderMaterial> climates=[];  // ↳ Initialisiert climates mit []
    readonly byte[] mask=new byte[MaskWidth*MaskWidth*4], nextMask=new byte[MaskWidth*MaskWidth*4];  // ↳ Legt mask, nextMask vom Typ byte[] an
    readonly bool[] flowersHere=new bool[MaskWidth*MaskWidth*4];  // ↳ Verwendet dieselbe Zelladresse wie die Belegungsmaske.
    Valley? meadowOwner;  // ↳ Erkennt einen neu geladenen Hof auch bei gleicher Revisionsnummer.
    bool RefreshFlowers(Valley valley){  // ↳ Aktualisiert nach Schnitt, Nachwuchs oder Laden die Freigabe je Wiesenmeter.
        meadowOwner=valley;  // ↳ Verknüpft den letzten Blumenbestand mit diesem Hof.
        bool changed=false;  // ↳ Unveränderte Sichtbarkeit erfordert keinen neuen Aufbau.
        for(int z=-Border;z<Border;z++)for(int x=-Border;x<Border;x++){  // ↳ Liest nur bei einer Änderung der Vegetation das gesamte Raster.
            int i=Index(x,z);  // ↳ Nutzt für beide Blütenschichten dieselbe Wurzelzelle.
            bool blooming=valley.FloraAt(new(x,z)).Flowers>46;  // ↳ Verwendet die Blütenschwelle des Mähens, sodass Restbewuchs noch keine Blüten zeigt.
            if(flowersHere[i]==blooming)continue;  // ↳ Lässt unveränderte Wiesenmeter in Ruhe.
            flowersHere[i]=blooming;changed=true;  // ↳ Merkt Ausfall und Rückkehr gleichermaßen.
        }  // ↳ Ende der Bestandsprüfung.
        return changed;  // ↳ Meldet ausschließlich den Wechsel der sichtbaren Blüten.
    }  // ↳ Ende der Aktualisierung.
    ImageTexture? cover;  // ↳ Legt cover vom Typ ImageTexture? an
    // Offene Erde in Zehntelmetern über die ganze Wiese (BP-046.03): 255 zeigt Erde, 0 Wiese. Linear gefiltert ergibt die
    // halbe Höhe zwischen den Pixelmitten einen runden Rand für Bodenfarbe und Halmschnitt.
    const int SoilWidth=Span*FieldBrush.FineScale;  // ↳ 720 Zehntelmeter je Achse.
    readonly byte[] soilShown=new byte[SoilWidth*SoilWidth],nextSoil=new byte[SoilWidth*SoilWidth];  // ↳ Hochgeladener und neu berechneter Stand.
    ImageTexture? openSoil;  // ↳ Gemeinsame Bodenmaske für Gelände und Wiesenmaterialien.
    internal int SoilUploads {get;private set;}  // ↳ Zählt Übertragungen der Bodenmaske für Proben.
    WayMap? soilMap;int soilCover=-1;  // ↳ Hof und Bewuchsstand der zuletzt berechneten Bodenmaske.
    internal bool SoilShown(Cell pixel)=>Math.Abs(pixel.X+.5)<Border*FieldBrush.FineScale&&Math.Abs(pixel.Z+.5)<Border*FieldBrush.FineScale&&  // ↳ Nur innerhalb der Wiese.
        soilShown[(pixel.Z+Border*FieldBrush.FineScale)*SoilWidth+pixel.X+Border*FieldBrush.FineScale]!=0;  // ↳ Zeigt dieser Zehntelmeter im Bild offene Erde?
    internal byte CoverMark(Cell c,int channel)=>mask[Index(c.X,c.Z)+channel];  // ↳ Wert der Bewuchsmaske eines Meters für Proben.
    Vector4 climate;  // ↳ Legt climate vom Typ Vector4 an
    static int Index(int x,int z)=>((z+Border+1)*MaskWidth+x+Border+1)*4;  // ↳ Index liefert ((z+Border+1)*MaskWidth+x+Border+1)*4
    int density=-1,range=48;  // ↳ Legt density, range vom Typ int an
    internal void CullMeadow(Vector3 eye)  // ↳ Definiert die Aktion CullMeadow
    {  // ↳ Beginn von CullMeadow
        // The vertex shader has already faded everything beyond this range.
        foreach(var s in sectors){  // ↳ Verarbeitet jedes s aus sectors
            var center=s.Center;  // ↳ Initialisiert center mit s.Center
            float dx=Max(0,Abs(center.X-eye.X)-Patch/2);  // ↳ Initialisiert dx mit Max(0,Abs(center.X-eye.X)-Patch/2)
            float dz=Max(0,Abs(center.Z-eye.Z)-Patch/2);  // ↳ Initialisiert dz mit Max(0,Abs(center.Z-eye.Z)-Patch/2)
            float dy=Max(0,Max(s.Floor-eye.Y,eye.Y-s.Ceiling));  // ↳ Initialisiert dy mit Max(0,Max(s.Floor-eye.Y,eye.Y-s.Ceiling))
            float reach=s.LowGrass?Min(42f,range*.82f):range;  // ↳ Initialisiert reach mit je nach s.LowGrass entweder Min(42f,range*… oder range
            bool show=s.Batch.VisibleInstanceCount>0&&dx*dx+dz*dz+dy*dy<reach*reach;  // ↳ Initialisiert show mit s.Batch.VisibleInstanceCount>0&&dx*dx…
            if(s.Node.Visible!=show)s.Node.Visible=show;  // ↳ Setzt s.Node.Visible auf show, falls s.Node.Visible!=show
        }  // ↳ Ende von Schleife über sectors
    }  // ↳ Ende von CullMeadow
    internal int DrawnGrass => sectors.Sum(s=>s.Batch.VisibleInstanceCount);  // ↳ DrawnGrass liefert die Summe für sectors
    internal bool MeadowReadsGround=>meadowFinishes.Count>0&&meadowFinishes.All(m=>m.GetShaderParameter("ground_water").As<Texture2D>()==WindField.Water());  // ↳ MeadowReadsGround liefert meadowFinishes.Count>0&&meadowFinishes.All…
    internal void Density(int level)  // ↳ Definiert die Aktion Density
    {  // ↳ Beginn von Density
        if (level==density) return;  // ↳ Beendet den Aufruf, falls level==density
        density=level;  // ↳ Setzt density auf level
        range=level switch {0=>26,1=>40,2=>52,_=>68};  // ↳ Setzt range auf den passenden Fall für level
        foreach (var sector in sectors)  // ↳ Verarbeitet jedes sector aus sectors
        {  // ↳ Beginn von Schleife über sectors
            sector.Rate=level switch {0=>13,1=>46,2=>75,_=>100};  // ↳ Setzt sector.Rate auf den passenden Fall für level
            if(sector.LowGrass){  // ↳ Führt den Zweig aus, wenn sector.LowGrass
                sector.Rate=100;  // ↳ Setzt sector.Rate auf 100
                sector.Batch.Mesh=sodForms[level].Value[sector.SodIndex];  // ↳ Setzt sector.Batch.Mesh auf sodForms[level].Value[sector.SodIndex]
            }  // ↳ Ende von Bedingung sector.LowGrass
            sector.Node.VisibilityRangeEnd=range+10;  // ↳ Setzt sector.Node.VisibilityRangeEnd auf range+10
            sector.Node.LodBias=level switch{0=>.47f,1=>.74f,2=>1.22f,_=>1.81f};  // ↳ Setzt sector.Node.LodBias auf den passenden Fall für level
            if(sector.LowGrass)sector.Node.LodBias=level switch{0=>.3f,1=>.92f,2=>1.16f,_=>1.51f};  // ↳ Setzt sector.Node.LodBias auf den passenden Fall für level, falls sector.LowGrass
            sector.Update(mask,shown);  // ↳ Ruft sector.Update auf
        }  // ↳ Ende von Schleife über sectors
        GrowEdges();  // ↳ Ruft GrowEdges auf
        foreach (var m in meadowFinishes) m.SetShaderParameter("reach",(float)range);  // ↳ Verarbeitet jedes m aus meadowFinishes
    }  // ↳ Ende von Density

    readonly List<ShaderMaterial> meadowFinishes=[];  // ↳ Initialisiert meadowFinishes mit []
    sealed record PatchData(int X,int Z,Clump[] Plants);  // ↳ Definiert den Datensatz PatchData
    sealed record Sward(uint Seed,ArrayMesh[] Forms,List<PatchData> Patches);  // ↳ Definiert den Datensatz Sward
    static readonly Sward?[] lastSward=new Sward?[2];  // ↳ Initialisiert lastSward mit new Sward?[2]
    static Sward Clumps(uint seed,bool flowers)  // ↳ Definiert Clumps mit Rückgabetyp Sward
    {  // ↳ Beginn von Clumps
        int key=flowers?1:0;  // ↳ Initialisiert key mit je nach flowers entweder 1 oder 0
        if(lastSward[key] is {} old&&old.Seed==seed)return old;  // ↳ Liefert old, falls lastSward[key] is {} old&&old.Seed==seed
        List<PatchData> patches=[];  // ↳ Initialisiert patches mit []
        var random=new Random(unchecked((int)seed));  // ↳ Initialisiert random mit ein neues Objekt vom Typ Random
        var forms=Enumerable.Range(0,6).Select(n=>GrassClump(random,flowers,n).Bake()).ToArray();  // ↳ Initialisiert forms mit ein Array aus Enumerable.Range(0,6).Select(n=>GrassClump…
        for(int z0=-Border;z0<Border;z0+=Patch)for(int x0=-Border;x0<Border;x0+=Patch){  // ↳ Wiederholt den Schritt, solange z0<Border
            List<Clump> clumps=[];  // ↳ Initialisiert clumps mit []
            // Independent deterministic passes share one draw batch per sector.
            uint baseSeed=seed;  // ↳ Initialisiert baseSeed mit seed
            for(int band=0;band<(flowers?1:5);band++){  // ↳ Verteilt leichte Blütengruppen nur einmal und behält die fünf Grasschichten.
            seed=baseSeed+(uint)(band*733);  // ↳ Setzt seed auf baseSeed+(uint)(band*733)
            for(int z=z0;z<z0+Patch;z++)for(int x=x0;x<x0+Patch;x++){  // ↳ Wiederholt den Schritt, solange z<z0+Patch
                float drift=Noise(x*.21f,z*.21f,seed+7);  // ↳ Initialisiert drift mit Noise(x*.21f,z*.21f,seed+7)
                float habitat=Noise(x*.089f,z*.089f,seed+1);  // ↳ Initialisiert habitat mit Noise(x*.089f,z*.089f,seed+1)
                float chance=flowers?.018f+.112f*Ramp(.28f,.78f,drift*.61f+habitat*.39f)  // ↳ Lässt zwischen seltenen Blüteninseln breite, reine Grasflächen.
                    :.39f+.60f*Ramp(.21f,.66f,habitat*.43f+drift*.57f);  // ↳ Ergänzt den Wert für chance
                if(Hash(x,z,seed+33)>chance)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls Hash(x,z,seed+33)>chance
                float size=.63f+.57f*Hash(x,z,seed+19);  // ↳ Initialisiert size mit .63f+.57f*Hash(x,z,seed+19)
                float height=(.61f+.43f*drift+.67f*habitat)*size;  // ↳ Initialisiert height mit (.61f+.43f*drift+.67f*habitat)*size
                if(!flowers)height*=band>=2?.93f:1.17f;  // ↳ Multipliziert height mit band>=2?.93f:1.17f, falls !flowers
                    else height*=.86f+.48f*drift;  // ↳ Führt den Alternativzweig aus
                var at=new Vector3(x+Hash(x,z,seed+18),0,z+Hash(x,z,seed+6));  // ↳ Initialisiert at mit ein neues Objekt vom Typ Vector3
                var rot=new Basis(Up,Hash(x,z,seed+8)*Tau).Scaled(new(size,height,size));  // ↳ Initialisiert rot mit new Basis(Up,Hash(x,z,seed+8)*Tau).Scaled…
                float margin=(flowers?.49f:.518f)*size;  // ↳ Initialisiert margin mit (flowers?.49f:.518f)*size
                int left=(int)Floor(at.X-margin),right=(int)Floor(at.X+margin);  // ↳ Legt left, right vom Typ int an
                int top=(int)Floor(at.Z-margin),bottom=(int)Floor(at.Z+margin);  // ↳ Legt top, bottom vom Typ int an
                clumps.Add(new(Index(left,top),Index(right,top),Index(left,bottom),  // ↳ Ergänzt new(Index(left,top),Index(right… in clumps
                    Index(right,bottom),new(rot,at)));  // ↳ Übergibt Index(right,bottom)
            }  // ↳ Ende von Zählschleife
            }  // ↳ Ende von Zählschleife
            seed=baseSeed;  // ↳ Setzt seed auf baseSeed
            if(clumps.Count!=0)patches.Add(new(x0,z0,clumps.ToArray()));  // ↳ Ergänzt new(x0,z0,clumps.ToArray()) in patches, falls clumps.Count!=0
        }  // ↳ Ende von Zählschleife
        return lastSward[key]=new(seed,forms,patches);  // ↳ Liefert lastSward[key]=new(seed,forms,patches)
    }  // ↳ Ende von Clumps

    // Share immutable placements and index buffers only. Never retain or
    // share a scene's visibility mask, altitude or mutable weather material.
    void MeadowLayer(uint seed,bool flowers)  // ↳ Definiert die Aktion MeadowLayer
    {  // ↳ Beginn von MeadowLayer
        var material=Finish(Meadow);  // ↳ Initialisiert material mit Finish(Meadow)
        material.SetShaderParameter("petals",flowers);  // ↳ Ruft material.SetShaderParameter auf
        climates.Add(material);meadowFinishes.Add(material);  // ↳ Ergänzt material in climates
        var source=Clumps(seed,flowers);  // ↳ Initialisiert source mit Clumps(seed,flowers)
        foreach(var (x0,z0,plants) in source.Patches){  // ↳ Setzt MeadowLayer fort
            var form=source.Forms[(int)(Hash(x0,z0,seed+511)*source.Forms.Length)];  // ↳ Initialisiert form mit source.Forms[(int)(Hash(x0,z0,seed+511…
            var mm=new MultiMesh{Mesh=form,TransformFormat=MultiMesh.TransformFormatEnum.Transform3D,  // ↳ Initialisiert mm mit ein neues Objekt vom Typ MultiMesh
                InstanceCount=plants.Length};  // ↳ Setzt InstanceCount auf plants.Length
            var sector=new Sector{Plants=plants,Batch=mm,Center=new(x0+Patch/2,0,z0+Patch/2),  // ↳ Verbindet die unveränderlichen Pflanzenplätze mit dieser Landschaft.
                Flowers=flowers?flowersHere:null,FlowerRoots=flowers?[]:null};  // ↳ Nur die Blütenschicht benötigt Schnittprüfung und Wurzelliste.
            sector.Update(mask);  // ↳ Ruft sector.Update mit mask auf
            sectors.Add(sector);  // ↳ Ergänzt sector in sectors
            sector.Node=new MultiMeshInstance3D{  // ↳ Setzt sector.Node auf ein neues Objekt vom Typ MultiMeshInstance3D
                Name=(flowers?"Blüten":"Wiese")+x0+"_"+z0,Multimesh=mm,MaterialOverride=material,  // ↳ Setzt Name auf (flowers?"Blüten":"Wiese")+x0+"_"+z0
                VisibilityRangeEnd=59,ExtraCullMargin=.18f,  // ↳ Setzt VisibilityRangeEnd auf 59
                CastShadow=GeometryInstance3D.ShadowCastingSetting.Off  // ↳ Setzt CastShadow auf GeometryInstance3D.ShadowCastingSetting…
            };  // ↳ Ende von Anfangswerte
            AddChild(sector.Node);  // ↳ Hängt sector.Node in den Szenenbaum ein
        }  // ↳ Ende von MeadowLayer
    }  // ↳ Ende von MeadowLayer

    // Only the visual data changes. Doors, real travel times, ownership and
    // planting restrictions still come from the simulation. No per-frame rebuild.
    readonly MeshInstance3D garden=new(){Name="Hofboden",CastShadow=GeometryInstance3D.ShadowCastingSetting.Off};  // ↳ Initialisiert garden mit eine neue Instanz mit ()
    Relief? shown;  // ↳ Legt shown vom Typ Relief? an
    internal readonly GroundContact Contacts=new();  // ↳ Initialisiert Contacts mit eine neue Instanz mit ()
    ShaderMaterial groundFinish=null!;  // ↳ Initialisiert groundFinish mit null!
    internal void GroundShadows<TState>(Dictionary<int,(Node3D model,TState state)> view)=>Contacts.Update(view,groundFinish);  // ↳ Reicht das Modellregister ohne Kopie an die Schattenberechnung weiter.

    // Matching edge positions, texture coordinates and triangle winding keep the
    // permanent surroundings joined to the independently replaceable inner mesh.
    static Geometry Garden(Valley v)  // ↳ Definiert Garden mit Rückgabetyp Geometry
    {  // ↳ Beginn von Garden
        var g=new Geometry();  // ↳ Initialisiert g mit ein neues Objekt vom Typ Geometry
        uint seed=v.S.Seed;  // ↳ Initialisiert seed mit v.S.Seed
        const int n=73;  // ↳ Initialisiert n mit 73
        float H(int x,int z)=>(float)v.Elevation(x,z);  // ↳ Definiert die lokale Funktion H
        for(int z=-36;z<=36;z++)for(int x=-36;x<=36;x++){  // ↳ Wiederholt den Schritt, solange z<=36
            float y=H(x,z);  // ↳ Initialisiert y mit H(x,z)
            var normal=new Vector3(H(x-1,z)-H(x+1,z),2,H(x,z-1)-H(x,z+1)).Normalized();  // ↳ Initialisiert normal mit new Vector3(H(x-1,z)-H(x+1,z),2,H(x,z-1)-H…
            float bank=Mathf.Clamp((1-normal.Y)*11,0,.92f);  // ↳ Initialisiert bank mit den begrenzten Wert aus ((1-normal.Y)*11,0,.92f)
            int k=g.Add(new(x,y,z),normal,new(Noise(x*.084f,z*.084f,seed+2),Noise(x*.45f,z*.45f,seed+1),bank,1));  // ↳ Initialisiert k mit g.Add(new(x,y,z),normal,new(Noise(x*.084f…
            if(x>-36&&z>-36)g.Quad(k-n-1,k-n,k,k-1);  // ↳ Ruft g.Quad auf, falls x>-36&&z>-36
        }  // ↳ Ende von Zählschleife
        return g;  // ↳ Liefert g
    }  // ↳ Ende von Garden

    public void Sync(Valley valley)  // ↳ Definiert die Aktion Sync
    {  // ↳ Beginn von Sync
        var farm=valley.F;  // ↳ Initialisiert farm mit valley.F
        float progress=(farm.Date-1f)/Max(1,farm.Options.Length-1);  // ↳ Initialisiert progress mit (farm.Date-1f)/Max(1,farm.Options.Length-1…
        float heat=Ramp(.46f,1,progress),late=Ramp(.67f,1,progress);  // ↳ Legt heat, late vom Typ float an
        float wet=valley.S.Water.OpenGround*.01f;  // ↳ Initialisiert wet mit valley.S.Water.OpenGround*.01f
        var colours=farm.Season switch{  // ↳ Initialisiert colours mit den passenden Fall für farm.Season
            0=>new Vector4(.36f*heat,0,0,wet),  // ↳ Für 0 gilt ein neues Objekt vom Typ Vector4
            1=>new Vector4(.36f+.64f*heat,.24f*late,0,wet),  // ↳ Für 1 gilt ein neues Objekt vom Typ Vector4
            2=>new Vector4(1-progress,.24f+.76f*Ramp(0,.64f,progress),.235f*late,wet),  // ↳ Für 2 gilt ein neues Objekt vom Typ Vector4
            _=>new Vector4(0,1-.75f*progress,(.235f+.112f*Ramp(0,.36f,progress))*(1-.88f*late),wet)  // ↳ Für _ gilt ein neues Objekt vom Typ Vector4
        };  // ↳ Ende von Sync
        if(climate!=colours){  // ↳ Führt den Zweig aus, wenn climate!=colours
            foreach(var mat in climates)mat.SetShaderParameter("climate",colours);  // ↳ Verarbeitet jedes mat aus climates
            climate=colours;  // ↳ Setzt climate auf colours
        }  // ↳ Ende von Bedingung climate!=colours
        RefreshGrassCut(valley);  // ↳ Auch ein geänderter Umriss in denselben Metern muss die Grasmaske ersetzen.
        Array.Clear(nextMask);  // ↳ Leert Array
        foreach(var site in valley.S.Sites){  // ↳ Verarbeitet jedes site aus valley.S.Sites
            bool foot=RoundFoot(site);  // ↳ Freie Sockel nutzen die Blütensperre der Kontur und keinen vollen Gebäudeabdruck.
            int channel=site.Kind=="path"?0:(site.Grows||foot)?2:1;  // ↳ Der Konturkanal hält Blüten fern, lässt im selben Meter aber Halme stehen.
            // The fourth channel lets the damp margin of a plot meet the turf
            // without treating the glasshouse as exposed ground.
            bool drawn=foot||site.Form?.Style is PlotStyle.InkBed or PlotStyle.FinePaint||site.Fence!=null||site.Arc is {Ends:not null};  // ↳ Die tatsächliche Form besitzt eine eigene Oberfläche.
            int moisture=site.Grows&&!drawn?(valley.F.Find(site.Id)?.Soil.Moisture??0):0;  // ↳ Die freie Wiese neben schmalen Beeten bekommt keinen Feuchtesaum über die ganze Zelle.
            foreach(var p in site.Cells()){  // ↳ Verarbeitet jedes p aus site.Cells()
                int i=Index(p.X,p.Z);  // ↳ Initialisiert i mit Index(p.X,p.Z)
                nextMask[i+channel]=drawn?Math.Max(ContourOnly,nextMask[i+channel]):byte.MaxValue;  // ↳ Eine volle Nachbarfläche oder Tür behält ihren Abdruck.
                if(site.Grows)nextMask[i+3]=(byte)(moisture*255/100);  // ↳ Setzt nextMask[i+3] auf (byte)(moisture*255/100), falls site.Grows
            }  // ↳ Ende von Schleife über site.Cells()
            if(!ChairFinish.Linked(site.Kind)&&site.Entrance&&site.Solid&&site.Door.Inside){  // ↳ Der freie Zustieg zum Stuhl bleibt Wiese und erhält keinen metergroßen Türschwellenabdruck.
                int door=Index(site.Door.X,site.Door.Z);  // ↳ Initialisiert door mit Index(site.Door.X,site.Door.Z)
                nextMask[door]=Math.Max(nextMask[door],(byte)180);  // ↳ Setzt nextMask[door] auf den größeren Wert aus (nextMask[door],(byte)180)
            }  // ↳ Ende von Bedingung site.Entrance&&site.Solid&&site…
        }  // ↳ Ende von Schleife über valley.S.Sites
        // Abgetragene Narbe und junge Ansaat zeigen offene Erde auf den Zehntelmeter genau (BP-046.03). Der Meter erhält nur die
        // Konturkennung: Blüten und Randbüschel bleiben fern, die Halme schneidet die Bodenmaske am runden Rand.
        foreach(var soil in valley.OpenSoil()){int i=Index(soil.X,soil.Z)+2;nextMask[i]=Math.Max(nextMask[i],ContourOnly);}  // ↳ Ganze kahle oder frisch gesäte Meter, ein Bauwerk im selben Meter behält seinen vollen Abdruck.
        foreach(var part in valley.SwardPartCells()){int i=Index(part.X,part.Z)+2;nextMask[i]=Math.Max(nextMask[i],ContourOnly);}  // ↳ Angeschnittene Meter ohne Blüten und Randbüschel.
        if(soilMap!=valley.Map||soilCover!=valley.CoverRevision){  // ↳ Die feine Maske nur nach Laden oder geändertem Bewuchs neu berechnen.
            soilMap=valley.Map;soilCover=valley.CoverRevision;Array.Clear(nextSoil);  // ↳ Merkt den Stand und beginnt ohne offene Erde.
            foreach(var soil in valley.OpenSoil()){  // ↳ Ganze kahle oder frisch gesäte Meter.
                int row=(soil.Z+Border)*FieldBrush.FineScale*SoilWidth+(soil.X+Border)*FieldBrush.FineScale;  // ↳ Erster Zehntelmeter des Meters.
                for(int z=0;z<FieldBrush.FineScale;z++)nextSoil.AsSpan(row+z*SoilWidth,FieldBrush.FineScale).Fill(byte.MaxValue);  // ↳ Alle hundert Zehntelmeter.
            }  // ↳ Ende der ganzen Meter.
            foreach(var pixel in valley.OpenSoilPixels())  // ↳ Offene Zehntelmeter in angeschnittenen Metern.
                nextSoil[(pixel.Z+Border*FieldBrush.FineScale)*SoilWidth+pixel.X+Border*FieldBrush.FineScale]=byte.MaxValue;  // ↳ Genau dieser Zehntelmeter.
            if(!soilShown.AsSpan().SequenceEqual(nextSoil)){  // ↳ Nur geänderte Erde überträgt die Maske.
                nextSoil.CopyTo(soilShown,0);  // ↳ Merkt den gezeigten Stand.
                using var soilImage=Image.CreateFromData(SoilWidth,SoilWidth,false,Image.Format.R8,soilShown);  // ↳ Ein Kanal genügt.
                openSoil!.Update(soilImage);SoilUploads++;  // ↳ Gelände und Halme lesen dieselbe Textur.
            }  // ↳ Ende der Übertragung.
        }  // ↳ Ende der Bodenmaske.
        bool terrainChanged=garden.Mesh==null||shown!=valley.S.Terrain;  // ↳ Initialisiert terrainChanged mit garden.Mesh==null||shown!=valley.S.Terrain
        if(terrainChanged){  // ↳ Führt den Zweig aus, wenn terrainChanged
            garden.Mesh=Garden(valley).Bake();  // ↳ Setzt garden.Mesh auf Garden(valley).Bake()
            shown=valley.S.Terrain;  // ↳ Setzt shown auf valley.S.Terrain
        }  // ↳ Ende von Bedingung terrainChanged
        bool unchanged=!terrainChanged&&mask.AsSpan().SequenceEqual(nextMask);  // ↳ Initialisiert unchanged mit !terrainChanged&&mask.AsSpan()…
        bool fresh=!ReferenceEquals(meadowOwner,valley)||coverDay!=valley.CoverRevision;  // ↳ Prüft den Mähstand vor der Aktualisierung des Revisionszählers.
        bool bloomChanged=fresh&&RefreshFlowers(valley);  // ↳ Auch ohne Neubau kann eine gemähte Wiese anders aussehen.
        if(!unchanged||fresh)RefreshBrush(valley);  // ↳ Aktualisiert den übrigen Bewuchs auch beim Wechsel des Hofs.
        else if(FlowerPlotsChanged(valley))RefreshDandelions(valley);  // ↳ Neue Grundstücke und verlegte Zugänge können ohne Änderung der Grasmaske nutzbar werden.
        if(unchanged&&!bloomChanged)return;  // ↳ Überspringt nur tatsächlich unveränderte Landschaften.
        foreach(var sector in sectors){  // ↳ Teilt die neue Sichtbarkeit mit beiden Wiesenebenen.
            if(terrainChanged||bloomChanged&&sector.Petals){sector.Update(nextMask,shown);continue;}  // ↳ Ein Schnitt allein verändert keine Grasgeometrie.
            if(unchanged)continue;  // ↳ Spart den Vergleich aller Gräser bei reinem Blütenwechsel.
            foreach(var plant in sector.Plants){  // ↳ Verarbeitet jedes plant aus sector.Plants
                if(plant.Visible(mask,sector.Petals)==plant.Visible(nextMask,sector.Petals))continue;  // ↳ Nur die tatsächlich veränderten Instanzlisten neu aufbauen.
                sector.Update(nextMask,shown);  // ↳ Ruft sector.Update auf
                break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
            }  // ↳ Ende von Schleife über sector.Plants
        }  // ↳ Ende von Schleife über sectors
        if(terrainChanged||bloomChanged||EdgesChanged())GrowEdges();  // ↳ Erneuert die festen Wiesenplätze nur bei veränderter Sichtbarkeit.
        if(unchanged)return;  // ↳ Eine reine Mahd braucht keine neue Textur der Gebäudegrundrisse.
        nextMask.CopyTo(mask,0);  // ↳ Ruft nextMask.CopyTo auf
        for(int i=0;i<nextMask.Length;i+=4){  // ↳ Nur die Textur enthält keinen flächigen Abdruck freier Konturen.
            for(int c=0;c<3;c++)if(nextMask[i+c]==ContourOnly)nextMask[i+c]=0;  // ↳ Der vierte Kanal bleibt der Bodenfeuchte vorbehalten.
        }
        using var img=Image.CreateFromData(MaskWidth,MaskWidth,false,Image.Format.Rgba8,nextMask);  // ↳ Die bereits kopierte Bewuchsmaske bleibt für den nächsten Vergleich erhalten.
        cover!.Update(img);  // ↳ Ruft cover!.Update mit img auf
        mask.CopyTo(nextMask,0);  // ↳ Stellt nach dem Bildversand die Konturkennung für Dichtewechsel und Grasränder wieder her.
    }  // ↳ Ende von Sync

    // Tall swathes at the outer verge and reed beds on the waterline.
    static Geometry Verge(Random rng,bool reeds)  // ↳ Definiert Verge mit Rückgabetyp Geometry
    {  // ↳ Beginn von Verge
        var m=new Geometry();  // ↳ Initialisiert m mit ein neues Objekt vom Typ Geometry
        Color[] petals=[new("fff8e4"),new("edc650"),new("b99cc3"),new("e6e5bb")];  // ↳ Initialisiert petals mit [new("fff8e4"),new("edc650"),new("b99cc3")…
        int clumps = reeds?17:37;  // ↳ Initialisiert clumps mit je nach reeds entweder 17 oder 37
        bool flowers=!reeds;  // ↳ Initialisiert flowers mit !reeds
        Color grass = reeds?new("8d9b52"):new("849944");  // ↳ Initialisiert grass mit je nach reeds entweder new("8d9b52") oder new("849944")
        for(int i=0;i<clumps;i++) {  // ↳ Wiederholt den Schritt, solange i<clumps
            float a=rng.NextSingle()*Tau;  // ↳ Initialisiert a mit rng.NextSingle()*Tau
            var basePos=Radial(a)*Sqrt(rng.NextSingle())*(reeds?.47f:1.78f);  // ↳ Initialisiert basePos mit Radial(a)*Sqrt(rng.NextSingle())*(reeds?…
            var hue=Tint(grass,.69f+.33f*rng.NextSingle());  // ↳ Initialisiert hue mit Tint(grass,.69f+.33f*rng.NextSingle())
            float length=(.56f+.44f*rng.NextSingle())*(reeds?1.18f:.52f);  // ↳ Initialisiert length mit (.56f+.44f*rng.NextSingle())*(reeds?1.18f:…
            for(int j=0;j<(flowers?7:4);j++){  // ↳ Wiederholt den Schritt, solange j<(flowers?7:4)
                var dir=Radial(j*2.399963f+a);  // ↳ Initialisiert dir mit Radial(j*2.399963f+a)
                var p=basePos+dir*(flowers?.11f:.04f);  // ↳ Initialisiert p mit basePos+dir*(flowers?.11f:.04f)
                var w=dir.Cross(Up)*(reeds?.029f:.027f);  // ↳ Initialisiert w mit dir.Cross(Up)*(reeds?.029f:.027f)
                var tip=p+(Up+dir*.56f)*length;  // ↳ Initialisiert tip mit p+(Up+dir*.56f)*length
                m.Leaf(p+w,p-w,tip,(Up+dir*.6f).Normalized(),Tint(hue,.56f),  // ↳ Ruft m.Leaf auf
                    Tint(hue,1.22f,reeds?.53f:.36f));  // ↳ Übergibt Tint(hue,1.22f,reeds?.53f:.36f)
            }  // ↳ Ende von Zählschleife
            if(flowers && i%3==0) {  // ↳ Führt den Zweig aus, wenn flowers && i%3==0
                var p=basePos+Up*(length+.095f);  // ↳ Initialisiert p mit basePos+Up*(length+.095f)
                m.Leaf(basePos-Vector3.Right*.013f,basePos+Vector3.Right*.013f,p,Up,Tint(hue,.8f),Tint(hue,.96f,.29f));  // ↳ Ruft m.Leaf auf
                var petal=Tint(petals[rng.Next(petals.Length)],1,.29f);  // ↳ Initialisiert petal mit Tint(petals[rng.Next(petals.Length)],1,…
                for(int j=0;j<5;j++){  // ↳ Wiederholt den Schritt, solange j<5
                    var d=Radial(a+j*Tau/5);  // ↳ Initialisiert d mit Radial(a+j*Tau/5)
                    var w=d.Cross(Up)*.047f;  // ↳ Initialisiert w mit d.Cross(Up)*.047f
                    m.Leaf(p-w,p+w,p+d*.074f+Up*.03f,Up,petal,petal);  // ↳ Ruft m.Leaf auf
                }  // ↳ Ende von Zählschleife
            }  // ↳ Ende von Bedingung flowers && i%3==0
        }  // ↳ Ende von Zählschleife
        return m;  // ↳ Liefert m
    }  // ↳ Ende von Verge

    public void Build(uint seed)  // ↳ Definiert die Aktion Build
    {  // ↳ Beginn von Build
        foreach(Node old in GetChildren()) { RemoveChild(old); old.QueueFree(); }  // ↳ Verarbeitet jedes old aus GetChildren()
        var vista=lastVista?.Seed==seed?lastVista:lastVista=Surroundings(seed);  // ↳ Initialisiert vista mit je nach lastVista?.Seed==seed entweder lastVista oder lastVista…
        var fibres=vista.Grain;  // ↳ Initialisiert fibres mit vista.Grain
        sectors.Clear();  // ↳ Leert sectors
        climates.Clear();meadowFinishes.Clear();density=-1;  // ↳ Leert climates
        LeafoutMap.ClearWild();  // ↳ Die Kronen der vorigen Landschaft lesen keinen Austrieb mehr.
        climate=default;  // ↳ Setzt climate auf default
        cuts.Clear();  // ↳ Beim Weltwechsel erhalten alle neuen Wiesenmaterialien ihre eigene Maske.
        Array.Clear(mask);  // ↳ Leert Array
        var wind=Finish(Wind,fibres);  // ↳ Initialisiert wind mit Finish(Wind,fibres)
        var leafWind=Finish(Wind,fibres);  // ↳ Initialisiert leafWind mit Finish(Wind,fibres)
        leafWind.SetShaderParameter("foliage",true);  // ↳ Ruft leafWind.SetShaderParameter auf
        LeafoutMap.BindWild(leafWind,"shrub");  // ↳ Gebüsch und Jungwuchs treiben wie das Gebüsch aus (BP-103.04).
        var pineWind=Finish(Wind,fibres);  // ↳ Initialisiert pineWind mit Finish(Wind,fibres)
        pineWind.SetShaderParameter("foliage",true);  // ↳ Ruft pineWind.SetShaderParameter auf
        pineWind.SetShaderParameter("evergreen",true);  // ↳ Ruft pineWind.SetShaderParameter auf
        var soil=Finish(Grass,fibres);groundFinish=soil;PrepareGround(soil);  // ↳ Initialisiert soil mit Finish(Grass,fibres)
        garden.MaterialOverride=soil;AddChild(garden);  // ↳ Setzt garden.MaterialOverride auf soil
        using var empty=Image.CreateFromData(MaskWidth,MaskWidth,false,Image.Format.Rgba8,mask);  // ↳ Initialisiert empty mit Image.CreateFromData(MaskWidth,MaskWidth…
        cover=ImageTexture.CreateFromImage(empty);  // ↳ Setzt cover auf ImageTexture.CreateFromImage(empty)
        soil.SetShaderParameter("cover",cover);  // ↳ Ruft soil.SetShaderParameter auf
        Array.Clear(soilShown);soilMap=null;  // ↳ Ein neuer Hof beginnt ohne offene Erde und berechnet die Maske beim ersten Abgleich.
        using(var bare=Image.CreateFromData(SoilWidth,SoilWidth,false,Image.Format.R8,soilShown))openSoil=ImageTexture.CreateFromImage(bare);  // ↳ Leere Bodenmaske in voller Größe.
        soil.SetShaderParameter("open_soil",openSoil);  // ↳ Das Gelände tönt dieselben Zehntelmeter als Erde.
        soil.SetShaderParameter("living_soil",WindField.Soil());  // ↳ Ruft soil.SetShaderParameter auf
        var brushWind=Finish(Wind,fibres);  // ↳ Die gewöhnlichen Baum- und Fernmodelle behalten ihr bisheriges Material
        brushWind.SetShaderParameter("foliage",true);brushWind.SetShaderParameter("brush_arms",true);  // ↳ Gemeinsamen Wind mit lokaler Zweigbewegung verbinden
        GrowWild(seed,brushWind,wind);  // ↳ Ruft GrowWild auf
        climates.AddRange([wind,leafWind,pineWind,brushWind,soil]);  // ↳ Ruft climates.AddRange auf
        MeadowLayer(seed+43,false);  // ↳ Ruft MeadowLayer auf
        MeadowLayer(seed+102,true);  // ↳ Ruft MeadowLayer auf
        SodLayer(seed+371);  // ↳ Ruft SodLayer mit seed+371 auf
        EdgeLayer(seed+233);  // ↳ Ruft EdgeLayer mit seed+233 auf
        Mount(vista,soil,leafWind,pineWind,wind);  // ↳ Ruft Mount auf
    }  // ↳ Ende von Build
}  // ↳ Ende von Landscape
