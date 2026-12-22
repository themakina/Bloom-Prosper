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
    static ArrayMesh HangingFruit(string kind,string hue){  // ↳ Dieselbe Baumfrucht erscheint in der Baumschule und am lebenden Baum.
        string key=kind=="apple"?hue:kind+"/"+hue;  // ↳ Apfelsorten behalten den vorhandenen Schlüssel und ihr gewohntes Modell.
        if(skins.TryGetValue(key,out var mesh))return mesh;  // ↳ Alle Früchte der Sorte teilen die fertigen Flächen auch nach einem Kamerawechsel.
        return skins[key]=kind=="apple"?Fruit(hue):FruitShapes.ContainsKey(kind)?FruitMesh(kind,hue):FruitBody(kind,hue);  // ↳ Die Kontur wird nur beim ersten Einsatz berechnet, Birne und Kirsche aus FruitForms.cs.
    }  // ↳ Ende der gemeinsamen Ablage für Fruchtschalen.
    static ArrayMesh FruitBody(string kind,string hue){  // ↳ Die fünf Formen wachsen vom gemeinsamen Stielansatz nach unten.
        var m=new Geometry();const int sides=24,rows=14;  // ↳ Ausreichend Winkel für die feine Naht von Steinobst und den sechsteiligen Kelch.
        var (width,height,shade)=kind switch{  // ↳ Gestaltungsmaße in Metern, keine Änderung von Erntemenge oder Verkaufspreis.
            "plum"=>(.055f,.157f,"af9dd7"),  // ↳ Schlanke Zwetschge mit heller, bläulicher Bereifung.
            "apricot"=>(.071f,.142f,"ffda75"),  // ↳ Die Aprikose ist rund und kleiner als der Pfirsich.
            "peach"=>(.099f,.181f,"ffbc75"),  // ↳ Breite Schultern mit ausgeprägter Naht und warmer Sonnenseite.
            "quince"=>(.111f,.224f,"f6e989"),  // ↳ Unter dem schmalen Hals folgt der kräftige gerippte Bauch.
            _=>(.114f,.218f,"f36b44")};  // ↳ Der Granatapfel trägt den vorspringenden Kelch am unteren Ende.
        bool stone=kind is "peach" or "apricot" or "plum";  // ↳ Die Längsnaht zeichnet nur Steinobst.
        const float start=.052f;  // ↳ Der vorhandene Stiel dringt in die Oberseite ein.
        V Point(float a,float b){  // ↳ Breitenkreis und Längengrad bestimmen die Oberfläche einschließlich Einbuchtungen.
            float c=Cos(a),r=Sin(a);  // ↳ Der erste Pol sitzt am Stiel und der letzte am Blütenrest.
            float side=kind switch{  // ↳ Der Querschnitt hängt von der botanischen Form ab.
                "quince"=>1-.27f*c+.067f*Cos(5*b)*r,  // ↳ Fünf Rippen gehen zum Ansatz hin weich zurück.
                "pomegranate"=>1+.031f*Cos(6*b)*r,  // ↳ Die Schale läuft leicht kantig auf den sechsteiligen Kelch zu.
                _=>1+(kind=="peach"?.17f:.071f)*c-(kind=="peach"?.18f:.095f)*Exp(22*(Cos(b)-1))*r};  // ↳ Die eingesunkene Naht endet vor beiden Polen.
            float drop=.5f*(1-c);  // ↳ Senkrechte Lage zwischen den beiden Enden.
            if(kind=="peach")drop+=.087f*Exp(11*(c-1));  // ↳ Der Pfirsichstiel sitzt in einer kleinen Mulde.
            return Radial(b)*(width*r*side)-Up*(start+height*drop);  // ↳ Der Ansatz bleibt unabhängig von der Aststellung derselbe.
        }  // ↳ Ende der artspezifischen Kontur.
        Color baseColour=new(hue),sun=new(shade);  // ↳ Die Ausgangsfarbe kommt aus der tatsächlich gepflanzten Sorte.
        for(int j=0;j<=rows;j++)for(int i=0;i<sides;i++){  // ↳ Geschlossene Ringe verhindern sichtbare Spalten bei seitlichem Blick.
            float a=j*PI/rows,b=i*Tau/sides;  // ↳ Winkel um die senkrechte Achse des Stiels.
            var cross=(Point(a,b+.005f)-Point(a,b-.005f)).Cross(Point(a+.005f,b)-Point(a-.005f,b));  // ↳ Die Lichtnormale folgt der tatsächlichen Krümmung einschließlich Rippen.
            var normal=j==0?Up:j==rows?-Up:cross.Normalized();  // ↳ An beiden Polen fehlt die Richtung des Breitenkreises.
            float brightness=stone?1-.16f*Exp(24*(Cos(b)-1))*Sin(a):1;  // ↳ Die Obstnaht fängt weniger Licht ein.
            var tint=baseColour.Lerp(sun,.22f*(1+Cos(b+.7f*a)));  // ↳ Eine warme und eine kühle Seite statt gleichmäßiger Färbung.
            int v=m.Add(Point(a,b),normal,Light(tint,brightness,.084f),0,2);  // ↳ Die vorhandenen Wind-, Tau- und Reifwerte gelten auch für die neuen Formen.
            int w=i==sides-1?v-sides+1:v+1;  // ↳ Die letzte Kante schließt am ersten Punkt desselben Ringes.
            if(j>0)m.Quad(v-sides,w-sides,w,v);  // ↳ Benachbarte Ringe zu einer geschlossenen Fruchtschale verbinden.
        }  // ↳ Ende der Schale.
        if(kind=="pomegranate"){  // ↳ Der trockene Kelch bildet die charakteristische Krone auf der Unterseite.
            for(int i=0;i<12;i++){  // ↳ Sechs Spitzen und sechs kurze Zwischenstücke umgeben die offene Mitte.
                var d=Radial(i*Tau/12);float tip=i%2==0?1:0;  // ↳ Die Spitzen stehen über den Ring hinaus.
                int v=m.Add(.019f*d-Up*(start+height-.011f),d,Light(new("8d2721"),1,.084f));  // ↳ Der Ring sitzt im unteren Fruchtpol.
                m.Add((.025f+.01f*tip)*d-Up*(start+height+.016f+.025f*tip),d,Light(new("a04a27"),1,.084f));  // ↳ Die Enden neigen sich nach außen.
                int next=i==11?v-22:v+2;  // ↳ Der erste Punkt des Kelchs folgt unmittelbar auf die Fruchtschale.
                m.Quad(v,next,next+1,v+1);  // ↳ Die Innenseite bleibt offen und zeigt den unteren Pol.
            }  // ↳ Ende des Kelchs.
        }  // ↳ Bei Steinobst bleibt die Unterseite glatt.
        Pedicel(m,kind=="quince"?start+height-.003f:0);  // ↳ Die Quitte hat wie der Apfel einen kleinen Blütenrest am eigenen unteren Ende.
        return m.Bake(V.One);  // ↳ Eine gemeinsame Fläche für alle Instanzen der Baumkrone.
    }  // ↳ Ende der Fruchtform.
    static void Pedicel(Geometry m,float flowerDepth=.225f)  // ↳ Der alte Apfel behält exakt die vorherige Lage des Blütenrests.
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
        if(flowerDepth==0)return;  // ↳ Steinobst benötigt keinen Blütenrest, der Granatapfel hat bereits seinen eigenen Kelch.
        for(int i=0;i<5;i++){  // ↳ Wiederholt den Schritt, solange i<5
            var d=Radial(Tau*i/5);  // ↳ Initialisiert d mit Radial(Tau*i/5)
            var p=-Up*flowerDepth;  // ↳ Der Blütenrest sitzt am tatsächlichen Ende der Frucht.
            var w=d.Cross(Up)*.004f;  // ↳ Initialisiert w mit d.Cross(Up)*.004f
            int a=m.Add(p-w,-Up,new("613f27"));  // ↳ Initialisiert a mit m.Add(p-w,-Up,new("613f27"))
            m.Add(p+w,-Up,new("613f27"));  // ↳ Ergänzt p+w in m
            m.Add(p+.017f*d-Up*.011f,-Up,new("483423"));  // ↳ Ergänzt p+.017f*d-Up*.011f in m
            m.Face(a,a+1,a+2);  // ↳ Ruft m.Face auf
        }  // ↳ Ende von Zählschleife
    }  // ↳ Ende von Pedicel
}  // ↳ Ende von OrchardTree
