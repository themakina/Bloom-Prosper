using Godot;  // ↳ Importiert Godot
using V=Godot.Vector3;  // ↳ Verwendet V als Kürzel für Godot.Vector3
using static System.MathF;  // ↳ Importiert System.MathF
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public static partial class Crops  // ↳ Definiert die Klasse Crops
{  // ↳ Beginn von Crops
    sealed partial class Geometry  // ↳ Definiert die Klasse Geometry
    {  // ↳ Beginn von Geometry
        readonly List<Vector2> bladeCoordinates=[],surfaceType=[];  // ↳ Legt bladeCoordinates, surfaceType vom Typ List<Vector2> an
        float flexibility;  // ↳ Legt flexibility vom Typ float an
        // Swing period in steps of 4/255 s and the packed shares for rebound
        // and leaf freedom. Zero leaves the common habit to the shader.
        byte swing,temper;  // ↳ Legt swing, temper vom Typ byte an
        string habit="";  // ↳ Initialisiert habit mit ""
        const int Pod=3;  // ↳ Initialisiert Pod mit 3

        // Store the vector from the stalk to every part of the fruit, including
        // its calyx and achenes. Integer organ codes leave ±0.35 m in UV2.x.
        void LinkFruit(int initial,V stalk)  // ↳ Definiert die Aktion LinkFruit
        {  // ↳ Beginn von LinkFruit
            for(int i=initial;i<positions.Count;i++){  // ↳ Wiederholt den Schritt, solange i<positions.Count
                var delta=positions[i]-stalk;  // ↳ Initialisiert delta mit positions[i]-stalk
                var kind=surfaceType[i].X==2?2:5;  // ↳ Initialisiert kind mit je nach surfaceType[i].X==2 entweder 2 oder 5
                bladeCoordinates[i]=new(delta.X,delta.Z);  // ↳ Setzt bladeCoordinates[i] auf eine neue Instanz mit (delta.X,delta.Z)
                surfaceType[i]=new(kind+delta.Y,surfaceType[i].Y);  // ↳ Setzt surfaceType[i] auf eine neue Instanz mit (kind+delta.Y,surfaceType[i].Y)
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von LinkFruit

        // Specimen-specific edge profile, with a second midrib-to-edge interval
        // in close-up. The distance index buffer preserves the leaf outline.
        void Leaf(V basePoint,V d,float reach,float width,float height,float arch,float curl,  // ↳ Definiert die Aktion Leaf
                  Color color,float ruffle=.09f,int segments=6)  // ↳ Übernimmt color vom Typ Color
        {  // ↳ Beginn von Leaf
            V side=new(-d.Z,0,d.X);  // ↳ Initialisiert side mit eine neue Instanz mit (-d.Z,0,d.X)
            float tilt=Rand(-.28f,.28f),edge=Rand(-1,1);  // ↳ Legt tilt, edge vom Typ float an
            float tipTwist=Rand(-.28f,.28f);  // ↳ Initialisiert tipTwist mit Rand(-.28f,.28f)
            float asymmetry=Rand(-.08f,.08f);  // ↳ Initialisiert asymmetry mit Rand(-.08f,.08f)
            float weight=Rand(.92f,1.08f);  // ↳ Initialisiert weight mit Rand(.92f,1.08f)
            int organ=habit switch{"tomato"=>0,"lettuce"=>1,"pumpkin"=>2,_=>-1};  // ↳ Initialisiert organ mit den passenden Fall für habit
            if(segments>=8&&organ>=0){  // ↳ Führt den Zweig aus, wenn segments>=8&&organ>=0
                Lamina(organ,basePoint,d,reach,width,height,arch,curl,color,tilt,edge,tipTwist,asymmetry,weight);  // ↳ Ruft Lamina auf
                return;  // ↳ Beendet den Aufruf
            }  // ↳ Ende von Bedingung segments>=8&&organ>=0
            bool brassica=habit is "kale" or "kohlrabi" or "radish";  // ↳ Initialisiert brassica mit habit is "kale" or "kohlrabi" or "radish"
            bool lobed=habit is "zucchini" or "pumpkin";  // ↳ Initialisiert lobed mit habit is "zucchini" or "pumpkin"
            bool folded=habit is "lettuce" or "chard" or "kale";  // ↳ Initialisiert folded mit habit is "lettuce" or "chard" or "kale"
            // A maturing compound leaf must not gain a different edge pattern
            // when its blade crosses the size threshold. Keep the LOD indices.
            bool compound=segments>=8&&habit is "tomato" or "berry" or "pea" or "bean";  // ↳ Initialisiert compound mit segments>=8&&habit is "tomato" or "berry"…
            bool tiny=!compound&&!(habit is "lettuce" or "radish"&&segments>=8)&&(reach<.078f||width<.022f);  // ↳ Initialisiert tiny mit !compound&&!(habit is "lettuce" or…
            bool rosette=habit=="radish"&&segments>=8;  // ↳ Initialisiert rosette mit habit=="radish"&&segments>=8
            int steps=tiny?2:rosette?6:4;  // ↳ Initialisiert steps mit je nach tiny entweder 2 oder rosette?6:4
            int stride=steps+1;  // ↳ Initialisiert stride mit steps+1
            if(!tiny&&(ruffle>.17f||lobed))segments=Math.Max(segments,10);  // ↳ Setzt segments auf den größeren Wert aus (segments,10), falls !tiny&&(ruffle>.17f||lobed)
            int start=positions.Count;  // ↳ Initialisiert start mit positions.Count
            for(int i=0;i<=segments;i++){  // ↳ Wiederholt den Schritt, solange i<=segments
                float t=i/(float)segments;  // ↳ Initialisiert t mit i/(float)segments
                if(rosette)t=t*.36f+.32f*(1-Cos(PI*t));  // ↳ Setzt t auf t*.36f+.32f*(1-Cos(PI*t)), falls rosette
                float shape=Pow(Max(0,Sin(PI*t)),folded?.57f:lobed?.64f:.77f);  // ↳ Initialisiert shape mit Pow(Max(0,Sin(PI*t)),folded?.57f:lobed?…
                if(brassica)shape*=.46f+.9f*t;  // ↳ Multipliziert shape mit .46f+.9f*t, falls brassica
                if(lobed)shape*=1.24f-.61f*t;  // ↳ Multipliziert shape mit 1.24f-.61f*t, falls lobed
                if(habit=="sunflower")shape*=1.33f-.79f*t;  // ↳ Multipliziert shape mit 1.33f-.79f*t, falls habit=="sunflower"
                // Preserve paired cotyledons. Only the true leaves carry the
                // lobes of radishes or the broad, toothed berry fan.
                if(segments>=8){  // ↳ Führt den Zweig aus, wenn segments>=8
                    if(habit=="bean")shape*=1.38f-.89f*t;  // ↳ Multipliziert shape mit 1.38f-.89f*t, falls habit=="bean"
                    if(habit=="pea")shape=Pow(shape,.8f)*(.87f+.22f*t);  // ↳ Setzt shape auf Pow(shape,.8f)*(.87f+.22f*t), falls habit=="pea"
                    if(habit=="berry")shape=Pow(shape,.72f)*(.66f+.72f*t);  // ↳ Setzt shape auf Pow(shape,.72f)*(.66f+.72f*t), falls habit=="berry"
                    if(habit=="radish"){  // ↳ Führt den Zweig aus, wenn habit=="radish"
                        float lobes=.62f-.33f*Cos(10*PI*t+.52f*edge);  // ↳ Initialisiert lobes mit .62f-.33f*Cos(10*PI*t+.52f*edge)
                        float terminal=Math.Clamp((t-.4f)*5,0,1);  // ↳ Initialisiert terminal mit den begrenzten Wert aus ((t-.4f)*5,0,1)
                        float end=(.74f+.46f*t)*Pow(Max(0,Sin(PI*t)),.38f);  // ↳ Initialisiert end mit (.74f+.46f*t)*Pow(Max(0,Sin(PI*t)),.38f)
                        shape=shape*lobes*(1-terminal)+end*terminal;  // ↳ Setzt shape auf shape*lobes*(1-terminal)+end*terminal
                    }  // ↳ Ende von Bedingung habit=="radish"
                }  // ↳ Ende von Bedingung segments>=8
                float span=width*((rosette?.006f:.024f)+shape);  // ↳ Initialisiert span mit width*((rosette?.006f:.024f)+shape)
                var along=(d*reach+Up*(height+arch*(4-8*t))).Normalized();  // ↳ Initialisiert along mit (d*reach+Up*(height+arch*(4-8*t)))…
                var top=side.Cross(along).Normalized();  // ↳ Initialisiert top mit side.Cross(along).Normalized()
                var mid=basePoint+d*(t*reach)+Up*(height*t+arch*4*t*(1-t))  // ↳ Initialisiert mid mit basePoint+d*(t*reach)+Up*(height*t…
                    +side*(asymmetry*width*Sin(t*PI))+top*(.012f*width*Sin(t*Tau+edge));  // ↳ Ergänzt den Wert für mid
                var rib=Tint(color,weight*(.67f+.44f*t));  // ↳ Initialisiert rib mit Tint(color,weight*(.67f+.44f*t))
                for(int j=0;j<=steps;j++){  // ↳ Wiederholt den Schritt, solange j<=steps
                    float k=2f*j/steps-1;  // ↳ Initialisiert k mit 2f*j/steps-1
                    float signed=Sign(k);  // ↳ Initialisiert signed mit Sign(k)
                    float wing=Abs(k);  // ↳ Initialisiert wing mit Abs(k)
                    float flutter=.77f*Sin((folded?31:21)*t+k*1.1f+edge)+.23f*Sin(47*t+5*edge-2.8f*k);  // ↳ Initialisiert flutter mit .77f*Sin((folded?31:21)*t+k*1.1f+edge)+…
                    float teeth=lobed?.22f*Cos(6*PI*t+signed*.6f):0;  // ↳ Initialisiert teeth mit je nach lobed entweder .22f*Cos(6*PI*t… oder 0
                    if(rosette)teeth=(.087f-.061f*t)*Sin(10*PI*t+signed*1.28f);  // ↳ Setzt teeth auf (.087f-.061f*t)*Sin(10*PI*t+signed*1.28f), falls rosette
                    if(habit=="berry"&&segments>=8)teeth=i%2==0?-.12f:.08f;  // ↳ Setzt teeth auf je nach i%2==0 entweder -.12f oder .08f, falls habit=="berry"&&segments>=8
                    float reachSide=k*span*(1+wing*(teeth+ruffle*(.48f*flutter-.22f))+asymmetry*signed);  // ↳ Initialisiert reachSide mit k*span*(1+wing*(teeth+ruffle*(…
                    float twist=tilt+t*tipTwist+edge*.11f*Sin(4*t);  // ↳ Initialisiert twist mit tilt+t*tipTwist+edge*.11f*Sin(4*t)
                    float curve=k*(twist+k*curl)+wing*wing*ruffle*flutter*(folded?.86f:.58f);  // ↳ Initialisiert curve mit k*(twist+k*curl)+wing*wing*ruffle*flutter*…
                    float bump=wing==0?.038f:wing<1?-.021f:0;  // ↳ Initialisiert bump mit je nach wing==0 entweder .038f oder wing<1?-.021f:0
                    var p=mid+side*reachSide+top*(span*(curve+bump));  // ↳ Initialisiert p mit mid+side*reachSide+top*(span*(curve+bump))
                    if(!tiny){  // ↳ Führt den Zweig aus, wenn !tiny
                        // Side veins terminate in raised ridges separating the lobes.
                        float lateral=Sin((t-.155f*wing+.032f*edge)*PI*(rosette?12:9));  // ↳ Initialisiert lateral mit Sin((t-.155f*wing+.032f*edge)*PI*…
                        float mouth=wing*(1-.72f*wing);  // ↳ Initialisiert mouth mit wing*(1-.72f*wing)
                        p+=top*span*((.143f*lateral+.079f*Sin(t*47+5*k+edge))*mouth);  // ↳ Ergänzt p um top*span*((.143f*lateral+…
                        if(rosette)p-=along*span*wing*wing*(.19f+.11f*Sin(11*PI*t+edge));  // ↳ Zieht along*span*wing*wing*(.19f+… von p ab, falls rosette
                    }  // ↳ Ende von Bedingung !tiny
                    var n=(top-side*(twist+k*curl*1.68f+wing*ruffle*flutter)).Normalized();  // ↳ Initialisiert n mit (top-side*(twist+k*curl*1.68f…
                    var c=wing==0?rib.Lerp(new("eadc92"),.11f):Tint(rib,.989f+k*.047f+.031f*flutter);  // ↳ Initialisiert c mit je nach wing==0 entweder rib.Lerp(new… oder Tint(rib,.989f+k*…
                    Add(p,n,c,new(k,t),1);  // ↳ Ruft Add auf
                }  // ↳ Ende von Zählschleife
                if(i==0)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls i==0
                int a=start+i*stride;  // ↳ Initialisiert a mit start+i*stride
                for(int j=0;j<steps;j++)Quad(a+j,a+j+1,a+j+1-stride,a+j-stride,true,false);  // ↳ Wiederholt den Schritt, solange j<steps
                if(i%2==0||i==segments){  // ↳ Führt den Zweig aus, wenn i%2==0||i==segments
                    int last=a-stride*(i%2==0?2:1);  // ↳ Initialisiert last mit a-stride*(i%2==0?2:1)
                    if(rosette){  // ↳ Führt den Zweig aus, wenn rosette
                        Quad(a,a+steps/2,last+steps/2,last,false,true);  // ↳ Ruft Quad auf
                        Quad(a+steps/2,a+steps,last+steps,last+steps/2,false,true);  // ↳ Ruft Quad auf
                    }else Quad(a,a+steps,last+steps,last,false,true);  // ↳ Ende von Bedingung rosette
                }  // ↳ Ende von Bedingung i%2==0||i==segments
            }  // ↳ Ende von Zählschleife
            int panel=habit is "tomato" or "berry" or "radish" or "kale" or "mint"?2:0;  // ↳ Initialisiert panel mit je nach habit is "tomato" or… entweder 2 oder 0
            blades.Add((start,positions.Count,panel+(tilt<0?1:0)));  // ↳ Ergänzt (start,positions.Count,panel+… in blades
            if(!tiny){  // ↳ Führt den Zweig aus, wenn !tiny
                for(int row=1;row<segments;row++)for(int col=0;col<=steps;col++){  // ↳ Wiederholt den Schritt, solange row<segments
                    int i=start+row*stride+col;  // ↳ Initialisiert i mit start+row*stride+col
                    var tangent=positions[i+stride]-positions[i-stride];  // ↳ Initialisiert tangent mit positions[i+stride]-positions[i-stride]
                    var span=positions[i+(col==steps?0:1)]-positions[i-(col==0?0:1)];  // ↳ Initialisiert span mit positions[i+(col==steps?0:1)]-positions[i-…
                    var face=span.Cross(tangent).Normalized();  // ↳ Initialisiert face mit span.Cross(tangent).Normalized()
                    if(face.Dot(normals[i])<0)face=-face;  // ↳ Setzt face auf -face, falls face.Dot(normals[i])<0
                    normals[i]=normals[i].Lerp(face,.74f).Normalized();  // ↳ Setzt normals[i] auf normals[i].Lerp(face,.74f).Normalized()
                }  // ↳ Ende von Zählschleife
            }  // ↳ Ende von Bedingung !tiny
        }  // ↳ Ende von Leaf

        // Separate paired cotyledons, the first whorl and the narrow arch of an allium.
        void Seedling(V p,float angle,string key)  // ↳ Definiert die Aktion Seedling
        {  // ↳ Beginn von Seedling
            var top=p+Up*Rand(.081f,.106f);  // ↳ Initialisiert top mit p+Up*Rand(.081f,.106f)
            var (reach,width,green)=key switch{  // ↳ Setzt var (reach,width,green) auf den passenden Fall für key
                "carrot"=>(.048f,.006f,new Color("78a439")),  // ↳ Für "carrot" gilt (.048f,.006f,new Color("78a439"))
                "lavender"=>(.039f,.013f,new Color("80a585")),  // ↳ Für "lavender" gilt (.039f,.013f,new Color("80a585"))
                "sunflower" or "pumpkin" or "zucchini"=>(.099f,.05f,new Color("729c36")),  // ↳ Für "sunflower" or "pumpkin"… gilt (.099f,.05f,new Color("729c36"))
                "pea" or "bean"=>(.068f,.037f,new Color("82af3d")),  // ↳ Für "pea" or "bean" gilt (.068f,.037f,new Color("82af3d"))
                "tomato"=>(.072f,.017f,new Color("6b9431")),  // ↳ Für "tomato" gilt (.072f,.017f,new Color("6b9431"))
                "beet" or "chard"=>(.058f,.016f,new Color("76843f")),  // ↳ Für "beet" or "chard" gilt (.058f,.016f,new Color("76843f"))
                _=>(.055f,.029f,new Color("8cb741"))  // ↳ Für _ gilt (.055f,.029f,new Color("8cb741"))
            };  // ↳ Ende von Seedling
            Color stem=key is "beet" or "chard"?new("b3435f"):new("72982c");  // ↳ Initialisiert stem mit je nach key is "beet" or "chard" entweder new("b3435f") oder new("72982c")
            if(key=="chive"){  // ↳ Führt den Zweig aus, wenn key=="chive"
                for(int j=0;j<4;j++){  // ↳ Wiederholt den Schritt, solange j<4
                    var elbow=p+Up*Rand(.12f,.18f)+Dir(angle+j)*.021f;  // ↳ Initialisiert elbow mit p+Up*Rand(.12f,.18f)+Dir(angle+j)*.021f
                    Stalk(p,elbow,.0037f,.0028f,green);  // ↳ Ruft Stalk auf
                    Stalk(elbow,elbow+Dir(angle+j)*.018f-Up*.026f,.0027f,.0009f,green);  // ↳ Ruft Stalk auf
                }  // ↳ Ende von Zählschleife
                return;  // ↳ Beendet den Aufruf
            }  // ↳ Ende von Bedingung key=="chive"
            Stalk(p,top,.0052f,.0033f,stem);  // ↳ Ruft Stalk auf
            for(int k=0;k<2;k++)Leaf(top,Dir(angle+k*PI),reach,width,Rand(.011f,.027f),.018f,.17f,green,.027f,4);  // ↳ Wiederholt den Schritt, solange k<2
            var bud=top+Up*.018f;  // ↳ Initialisiert bud mit top+Up*.018f
            Stalk(top,bud,.003f,.0021f,stem);  // ↳ Ruft Stalk auf
            for(int i=0;i<2;i++){  // ↳ Wiederholt den Schritt, solange i<2
                var d=Dir(angle+1.57f+PI*i);  // ↳ Initialisiert d mit Dir(angle+1.57f+PI*i)
                if(key=="carrot"){  // ↳ Führt den Zweig aus, wenn key=="carrot"
                    for(int f=-1;f<=1;f++)Blade(bud,Up*.08f+d*.031f+d.Cross(Up)*(.014f*f),.005f,green);  // ↳ Wiederholt den Schritt, solange f<=1
                }else Leaf(bud,d,reach*.67f,width*.79f,i==0?.072f:.049f,.016f,-.21f,Tint(green,1.07f),.11f,4);  // ↳ Ende von Bedingung key=="carrot"
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Seedling
    }  // ↳ Ende von Geometry
}  // ↳ Ende von Crops
