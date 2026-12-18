using Godot;  // ↳ Importiert Godot
using V=Godot.Vector3;  // ↳ Verwendet V als Kürzel für Godot.Vector3
using static System.MathF;  // ↳ Importiert System.MathF
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

internal static class FruitFinish  // ↳ Definiert die Klasse FruitFinish
{  // ↳ Beginn von FruitFinish
    // The mask stays in the rest coordinates of the leaf as the canopy bends.
    // A small glint only appears where the observer can see the convex cap.
    internal const string Water="""
        vec3 dew(vec3 point,float wetness,vec3 normal,vec3 eye,vec3 sun,inout float polish) {
            vec2 uv=point.xz+point.y*vec2(.68,-.91);
            vec2 grid=uv*57.;
            vec2 cell=floor(grid);
            vec3 seed=fract(vec3(cell.xyx)*vec3(.1031,.11369,.13787));
            seed+=dot(seed,seed.yzx+19.19);
            seed=fract((seed.xxy+seed.yzz)*seed.zyx);
            vec2 v=fract(grid)-.21-.58*seed.xy;
            float radius=.058+.146*seed.z*seed.z;
            float depth=1.-smoothstep(.46,.98,dot(v,v)/(radius*radius));
            float bead=depth*smoothstep(seed.y*.79,.2+seed.y*.79,wetness);
            vec3 half_dir=normalize(sun+eye+vec3(.0001));
            vec3 cap=normalize(normal+vec3(v/radius,.0)*.78);
            float flash=pow(max(0.,dot(cap,half_dir)),19.);
            polish=mix(polish,.16,bead);
            return vec3(.81,.929,1.)*bead*(.041+.62*flash)*(.19+.81*bp_light.w);
        }
        float dew_amount(){
            float film=bp_air.y*bp_air.y;
            return max(max(film,bp_weather.y),bp_air.x)*(1.-bp_air.z)*(1.-bp_weather.z);
        }

        """;  // ↳ Ergänzt das Feld Water
}  // ↳ Ende von FruitFinish

public static partial class OrchardTree  // ↳ Definiert die Klasse OrchardTree
{  // ↳ Beginn von OrchardTree
    // The local origin is the end of the real branch. A tube and two folds
    // avoid a vanishing stem at grazing camera angles.
    static void Pedicel(Geometry m)  // ↳ Definiert die Aktion Pedicel
    {  // ↳ Beginn von Pedicel
        const int segments=7;  // ↳ Initialisiert segments mit 7
        for(int j=0;j<=3;j++){  // ↳ Wiederholt den Schritt, solange j<=3
            var center=new V(Sin(j*1.87f)*.007f,-.026f*j,.004f*Sin(j*3.1f));  // ↳ Initialisiert center mit ein neues Objekt vom Typ V
            for(int i=0;i<segments;i++){  // ↳ Wiederholt den Schritt, solange i<segments
                var d=Radial(i*Tau/segments);  // ↳ Initialisiert d mit Radial(i*Tau/segments)
                float radius=j==0?.0068f:j==3?.0057f:.0043f;  // ↳ Initialisiert radius mit je nach j==0 entweder .0068f oder j==3?.0057f:…
                int a=m.Add(center+d*radius,d,Light(new(i%2==0?"73512f":"876034"),1,.084f));  // ↳ Initialisiert a mit m.Add(center+d*radius,d,Light(new(i%2=…
                if(j==0)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls j==0
                int next=i==segments-1?a-segments+1:a+1;  // ↳ Initialisiert next mit je nach i==segments-1 entweder a-segments+1 oder a+1
                m.Quad(a-segments,next-segments,next,a);  // ↳ Ruft m.Quad auf
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Zählschleife
        var basePoint=new V(.006f,-.021f,0);  // ↳ Initialisiert basePoint mit ein neues Objekt vom Typ V
        const int rows=7;  // ↳ Initialisiert rows mit 7
        for(int j=0;j<=rows;j++){  // ↳ Wiederholt den Schritt, solange j<=rows
            float t=(float)j/rows,width=.038f*Pow(Max(0,Sin(PI*t)),.84f);  // ↳ Legt t, width vom Typ float an
            var spine=basePoint+new V(.157f*t,.093f*t-.047f*t*t,.033f*t);  // ↳ Initialisiert spine mit basePoint+new V(.157f*t,.093f*t-.047f*t*t,…
            var mid=Light(new("8b9e43"),1,.08f+.29f*t);  // ↳ Initialisiert mid mit Light(new("8b9e43"),1,.08f+.29f*t)
            var margin=Light(new("446127"),1,.08f+.29f*t);  // ↳ Initialisiert margin mit Light(new("446127"),1,.08f+.29f*t)
            int a=m.Add(spine+new V(.006f,-.012f,-width)*Sin(PI*t),new(0,.92f,-.38f),margin);  // ↳ Initialisiert a mit m.Add(spine+new V(.006f,-.012f,-width)*Sin…
            m.Add(spine,Up,mid);  // ↳ Ergänzt spine in m
            m.Add(spine+new V(-.006f,-.008f,width)*Sin(PI*t),new(0,.94f,.33f),margin);  // ↳ Ergänzt spine+new V(-.006f,-.008f,width… in m
            if(j!=0){m.Quad(a-3,a-2,a+1,a);m.Quad(a-2,a-1,a+2,a+1);}  // ↳ Führt den Zweig aus, wenn j!=0
        }  // ↳ Ende von Zählschleife
        for(int i=0;i<5;i++){  // ↳ Wiederholt den Schritt, solange i<5
            var d=Radial(Tau*i/5);  // ↳ Initialisiert d mit Radial(Tau*i/5)
            var p=-Up*.225f;  // ↳ Initialisiert p mit -Up*.225f
            var w=d.Cross(Up)*.004f;  // ↳ Initialisiert w mit d.Cross(Up)*.004f
            int a=m.Add(p-w,-Up,new("613f27"));  // ↳ Initialisiert a mit m.Add(p-w,-Up,new("613f27"))
            m.Add(p+w,-Up,new("613f27"));  // ↳ Ergänzt p+w in m
            m.Add(p+.017f*d-Up*.011f,-Up,new("483423"));  // ↳ Ergänzt p+.017f*d-Up*.011f in m
            m.Face(a,a+1,a+2);  // ↳ Ruft m.Face auf
        }  // ↳ Ende von Zählschleife
    }  // ↳ Ende von Pedicel
}  // ↳ Ende von OrchardTree
