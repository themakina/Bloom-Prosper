using Godot;  // ↳ Baut die Möbel des Eigenheims als ein Netz je Material.
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Darstellung der Einrichtung im Eigenheim (BP-021.28 Aufstellen, BP-021.36 Katalog). Einzige Quelle ist der HousePlan mit seinen Stücken.
// Jedes Stück entsteht in eigenen Achsen: x quer über die Breite, y nach oben ab Fußboden, z von der Rückseite (−) zur Bedienseite (+).
// Alle Formen bleiben 8 cm innerhalb ihrer Standfläche und unter der Decke. So ragen sie weder in Wände noch in Nachbarstücke (FurnishChecks).
// Die Baupläne der 132 Formen stehen in FurnitureForms.cs (Sitzen, Tische, Betten, Schränke) und FurnitureFittings.cs (übrige Gruppen).
// Möbelmaterialien reagieren nicht auf Regen, Frost oder Schnee. Holz und Stoff nutzen die Aufnahmen aus Haven/Katalog.psv.
// Stücke in Obergeschossen stehen eine Geschosshöhe je Geschoss höher (BP-021.31). Über dem Schnitt der Ansicht bleiben sie ausgeblendet.

public static partial class Architecture  // ↳ Ergänzt den Modellkatalog um die Möbel im eigenen Haus.
{  // ↳ Beginn der Möbeldarstellung.
    const float FurnishInset=.08f,FurnishFloor=.02f,FurnishCeiling=HomeWall-FurnishFloor,FurnishSill=HomeSill-FurnishFloor;  // ↳ Randabstand, Fußbodenhöhe, Decke und Fensterbrett in Stückachsen.
    static readonly Dictionary<(string,bool,int),ArrayMesh> furnishings=[];  // ↳ Gebaute Einrichtungen nach Lage, Stücken, niedriger Ansicht und oberstem gezeigtem Geschoss.
    static readonly Dictionary<string,ArrayMesh> loosePieces=[];  // ↳ Einzelne Stücke für Vorschau und gehaltenes Stück.

    internal static ArrayMesh? Furnishing(HousePlan plan,HouseView view,int cut=HouseCatalog.MaxStoreys-1){  // ↳ Ein Netz für alle Möbel eines Hauses bis zum Schnitt, ohne Möbel keines.
        cut=HomeCut(plan,view,cut);if(!plan.Furniture.Any(i=>i.Level<=cut))return null;  // ↳ Leere Häuser und ausgeblendete Geschosse brauchen keinen Knoten.
        var centre=HomeCentre(plan);  // ↳ Die Lage hängt am Grundriss.
        var key=($"{centre.X},{centre.Z}#"+string.Join("|",plan.Furniture.Select(i=>$"{i.Id}:{i.Piece}:{i.X},{i.Z}:{i.Facing}:{i.Level}")),view==HouseView.Low,cut);  // ↳ Eigene Namen ändern das Bild nicht, mit und ohne Dach stehen dieselben Stücke.
        if(furnishings.TryGetValue(key,out var made))return made;  // ↳ Gleiche Einrichtung, gleiches Netz.
        if(furnishings.Count>=24)furnishings.Clear();  // ↳ Viele Entwurfsschritte füllen den Vorrat nicht unbegrenzt.
        var b=new Builder();b.Furnish(plan,view,cut);  // ↳ Alle Stücke bis zum Schnitt in einem Zug.
        return furnishings[key]=b.Finish();  // ↳ Merken und liefern.
    }  // ↳ Ende von Furnishing

    internal static ArrayMesh LoosePiece(string code){  // ↳ Ein ungedrehtes Stück um die Mitte seiner Standfläche, für Vorschau und Zeiger.
        if(loosePieces.TryGetValue(code,out var made))return made;  // ↳ Jedes Stück wird nur einmal gebaut.
        if(!FurnitureCatalog.TryParse(code,out var piece,out var shade))throw new ArgumentException("Unbekanntes Möbelstück "+code);  // ↳ Nur Katalogstücke.
        var b=new Builder();b.PlacePiece(piece,shade.Id,0);  // ↳ Ohne Ablage und Drehung.
        return loosePieces[code]=b.Finish();  // ↳ Merken und liefern.
    }  // ↳ Ende von LoosePiece

    // Farbreihe und Farbton bestimmen Material und Grundton des Hauptteils. Feste Teile wie Beschläge, Bettwäsche und Blätter haben eigene Töne.
    static (Coat Coat,Color Colour) FurnitureFinish(FurniturePiece p,string shade){  // ↳ Material und Farbe der gewählten Variante.
        var s=Array.Find(p.Shades,x=>x.Id==shade)??p.Shades[0];  // ↳ Ein unbekannter Farbton zeigt den ersten der Reihe.
        var coat=p.Palette switch{  // ↳ Material nach Farbreihe.
            "holz"=>shade is "weiss" or "schwarz"?Coat.Lacquer:Coat.Furnish,  // ↳ Lackiertes Holz deckt die Maserung.
            "stoff" or "teppich" or "fell" or "geflecht"=>Coat.Cushion,  // ↳ Gewebe, Flor, Fell und Geflecht matt mit Fadenbild.
            "leder"=>Coat.Hide,  // ↳ Leder halbmatt.
            "metall"=>shade is "messing" or "kupfer" or "chrom"?Coat.Chrome:Coat.Lacquer,  // ↳ Blankes Metall spiegelt, lackiertes nicht.
            "rahmen"=>shade switch{"gold" or "silber"=>Coat.Chrome,"eiche"=>Coat.Furnish,_=>Coat.Lacquer},  // ↳ Vergoldet, Eiche oder gestrichen.
            "glas"=>Coat.Linen,  // ↳ Opal- und Farbglas leuchtet abends wie die Fenster.
            _=>Coat.Lacquer  // ↳ Lack, Keramik, Emaille und Töpfe glatt.
        };  // ↳ Ende der Materialwahl.
        return (coat,Shade(s.Rgb));  // ↳ Grundton aus dem Katalog.
    }  // ↳ Ende von FurnitureFinish

    internal static Material FurnitureMaterial(FurniturePiece p,string shade)=>Material(FurnitureFinish(p,shade).Coat);  // ↳ Für Proben und Vorschau: Material des Hauptteils einer Variante.

    static Shader? interiorGrain,interiorPlain;  // ↳ Zwei Varianten des Möbelmaterials, mit und ohne Aufnahme.
    const string InteriorCode="""
        shader_type spatial;
        render_mode diffuse_burley;
        uniform float rough=.5;
        uniform float metal=0.;
        uniform float sheen=.5;
        #ifdef GRAIN
        uniform sampler2D grain_colour : repeat_enable, filter_linear_mipmap_anisotropic;
        uniform sampler2D grain_normal : repeat_enable, filter_linear_mipmap;
        uniform sampler2D grain_rough : repeat_enable, filter_linear_mipmap;
        uniform vec3 mean=vec3(.5);
        uniform float repeat=1.;
        uniform float strength=.7;
        uniform float relief=.4;
        uniform bool across=false;
        """+"\n"+SurfaceSet.Detail+"\n"+"""
        #endif
        void fragment(){
            vec3 body=COLOR.rgb;
            float r=rough;
            #ifdef GRAIN
            vec2 uv=(across?UV.yx:UV)*repeat;
            float close=detail_weight(length(VERTEX));
            body*=mix(vec3(1.),clamp(texture(grain_colour,uv).rgb/mean,vec3(.35),vec3(1.6)),strength);
            NORMAL=surface_normal(VERTEX,NORMAL,uv,texture(grain_normal,uv).rg*2.-1.,relief*close);
            r=clamp(r+.3*(texture(grain_rough,uv).r-.5),.08,1.);
            #endif
            ALBEDO=OUTPUT_IS_SRGB?body:pow(max(body,vec3(.001)),vec3(2.2));
            ROUGHNESS=r;
            METALLIC=metal;
            SPECULAR=sheen;
        }
        """;  // ↳ Möbel im Haus ohne Regen, Reif und Schnee; Grundton aus der Eckfarbe, Holz und Stoff mit Aufnahme, Zeilenumbrüche halten #endif am Zeilenanfang.

    static Material InteriorFinish(Coat type){  // ↳ Möbelmaterial: Holz, Polster, Lack, Leder und blankes Metall.
        bool grain=type is Coat.Furnish or Coat.Cushion;  // ↳ Nur Holz und Stoff tragen eine Aufnahme.
        var shader=grain?(interiorGrain??=new Shader{Code="#define GRAIN\n"+InteriorCode}):(interiorPlain??=new Shader{Code=InteriorCode});  // ↳ Je Variante ein Shader.
        var finish=new ShaderMaterial{Shader=shader,ResourceName=type switch{Coat.Furnish=>"Möbelholz",Coat.Cushion=>"Polsterstoff",Coat.Lacquer=>"Lack und Keramik",Coat.Hide=>"Leder",_=>"Blankes Metall"}};  // ↳ Eigener Name je Material für die Materialübersicht.
        var (rough,metal,sheen)=type switch{Coat.Furnish=>(.5f,0f,.42f),Coat.Cushion=>(.9f,0f,.2f),Coat.Lacquer=>(.32f,0f,.5f),Coat.Hide=>(.55f,0f,.38f),_=>(.28f,.85f,.5f)};  // ↳ Rauheit, Metallanteil und Glanz je Material.
        finish.SetShaderParameter("rough",rough);finish.SetShaderParameter("metal",metal);finish.SetShaderParameter("sheen",sheen);  // ↳ Oberfläche ohne Wetter.
        if(type==Coat.Furnish){  // ↳ Feine Holzaufnahme wie bei Fensterleisten.
            Haven.Bind(Haven.Id("Holz","Beschlag"),finish,"grain");finish.SetShaderParameter("mean",new Vector3(.258f,.189f,.129f));  // ↳ Mittelwert der Aufnahme hält den Farbton der Variante.
            finish.SetShaderParameter("across",true);finish.SetShaderParameter("relief",.3f);  // ↳ Fasern entlang der Bretter, flaches Relief.
        }  // ↳ Ende des Holzes.
        if(type==Coat.Cushion){  // ↳ Baumwollgewebe wie bei Markisen, ohne Nässe.
            Haven.Bind(Haven.Id("Textil"),finish,"grain");finish.SetShaderParameter("mean",new Vector3(.761f,.669f,.615f));  // ↳ Mittelwert der Aufnahme hält den Farbton der Variante.
            finish.SetShaderParameter("repeat",6.4f);finish.SetShaderParameter("strength",.55f);finish.SetShaderParameter("relief",.45f);  // ↳ Feines Fadenbild.
        }  // ↳ Ende des Stoffs.
        return finish;  // ↳ Der Aufrufer merkt sich das Material.
    }  // ↳ Ende von InteriorFinish

    // Feste Töne für Beschläge, Wäsche, Pflanzen und Kleinteile. Die Variante färbt nur das Hauptteil.
    static readonly Color porcelain=new("f3f1eb"),bedLinen=new("ece6d9"),duvet=new("e2dacb"),inkBlack=new("2d2a27"),walnut=new("5e4130"),  // ↳ Porzellan, Laken, Decke, Schwarz und dunkles Holz.
        counterTop=new("d6d0c3"),brassFit=new("c9a35d"),steelFit=new("c1c6ca"),ironFit=new("3b3b3a"),leafDark=new("4c6a39"),leafLight=new("70904a"),  // ↳ Arbeitsplatte, Messing, Stahl, Eisen und zwei Blattgrün.
        potEarth=new("4a3a2b"),flameGlow=new("f7dca4"),mirrorGlass=new("d9e3e7"),paperWhite=new("f0e9d6"),corkBoard=new("b38b5c"),shadeCream=new("efe3c8");  // ↳ Erde, Flamme, Spiegel, Papier, Kork und Lampenschirm.
    static readonly Color[] spines=[new("7b3b42"),new("404d68"),new("52695a"),new("a8563b"),new("c49f48"),new("5c3c2a"),new("8195a8"),new("efe1bf"),new("3b3734"),new("7c8b5d")];  // ↳ Buchrücken und Gläser in zehn Tönen.
    static readonly Color[] blossoms=[new("d9534f"),new("f2c14e"),new("f4f1ea"),new("b07cc6"),new("e98aa6"),new("f08a3c")];  // ↳ Blütenfarben für Vasen, Kästen und Bilder.

    sealed partial class Builder  // ↳ Möbel aus einfachen Körpern im Rahmen eines Stücks.
    {  // ↳ Beginn des Möbelbaus.
        Coat pieceCoat;Color pieceColour;  // ↳ Hauptmaterial und Grundton des Stücks im Bau.

        internal void Furnish(HousePlan plan,HouseView view,int cut){  // ↳ Alle Stücke bis zum Schnitt an ihre Stelle im Haus.
            var centre=HomeCentre(plan);  // ↳ Gleiche Mitte wie das Hausmodell.
            foreach(var item in plan.Furniture){  // ↳ In Reihenfolge der Kennungen.
                var kind=item.Kind;  // ↳ Katalogeintrag des Stücks.
                if(item.Level>cut)continue;  // ↳ Geschosse über dem Schnitt sind ausgeblendet (BP-021.31).
                bool low=view==HouseView.Low&&item.Level==cut;  // ↳ Nur das geschnittene Geschoss hat halbhohe Wände.
                if(low&&kind.Mount is FurnitureMount.Wall or FurnitureMount.Window or FurnitureMount.Ceiling)continue;  // ↳ Über halbhohen Wänden schweben keine Bilder und Lampen.
                float lift=kind.Mount==FurnitureMount.Surface?(plan.Furniture.FirstOrDefault(o=>o.Level==item.Level&&o.Kind.Stands&&o.Covers(item.At))?.Kind.Shelf??0)*.01f:0;  // ↳ Ablagestücke stehen auf der Ablage ihres Möbels im selben Geschoss.
                lift+=item.Level*HouseCatalog.Storey;  // ↳ Oben eine Geschosshöhe je Geschoss höher.
                PlacePiece(kind,item.Shade,item.Id,lift,item.X+item.Wide*.5f-centre.X,item.Z+item.Deep*.5f-centre.Z,item.Facing);  // ↳ Mitte der Standfläche in Modellachsen.
            }  // ↳ Ende der Stücke.
            Face();  // ↳ Grundlage für weitere Bauteile zurücksetzen.
        }  // ↳ Ende von Furnish

        internal void PlacePiece(FurniturePiece kind,string shade,int id,float lift=0,float x=0,float z=0,int facing=0){  // ↳ Ein Stück in eigenen Achsen um die Mitte seiner Standfläche.
            Face(x,z,facing);origin+=Y*(FurnishFloor+lift);  // ↳ Auf dem Fußboden oder der Ablage, gedreht wie im Grundriss.
            rnd=new(9173+id);  // ↳ Bücher, Blätter und Flicken sehen für dasselbe Stück immer gleich aus.
            (pieceCoat,pieceColour)=FurnitureFinish(kind,shade);  // ↳ Material und Ton der gewählten Variante.
            FurnitureForm(kind.Form,kind.Width,kind.Depth);  // ↳ Form nach Katalog.
        }  // ↳ Ende von PlacePiece

        // Grundkörper in Stückachsen. Panel rechnet über origin und basis in Modellachsen um.
        void Slab(float x0,float x1,float y0,float y1,float z0,float z1,Color c,Coat k)=>  // ↳ Quader zwischen zwei Ecken in beliebiger Reihenfolge.
            Prism(new((x0+x1)*.5f,(y0+y1)*.5f,(z0+z1)*.5f),X*(Math.Abs(x1-x0)*.5f),Y*(Math.Abs(y1-y0)*.5f),Z*(Math.Abs(z1-z0)*.5f),c,k);  // ↳ Mitte und halbe Kanten.
        void Body(float x0,float x1,float y0,float y1,float z0,float z1,float tone=1)=>Slab(x0,x1,y0,y1,z0,z1,Tone(pieceColour,tone),pieceCoat);  // ↳ Quader im Hauptmaterial, auf Wunsch heller oder dunkler.
        void Pillar(float x,float z,float y0,float y1,float r,Color c,Coat k,float top=-1,int sides=8)=>Turn(new(x,y0,z),new(x,y1,z),r,top<0?r:top,c,k,sides);  // ↳ Senkrechter Zylinder oder Kegelstumpf.
        void Strut(Vector3 a,Vector3 b,float r,Color c,Coat k,int sides=6)=>Turn(a,b,r,r,c,k,sides);  // ↳ Runder Stab zwischen zwei Punkten.
        void Lump(Vector3 p,float rx,float ry,float rz,Color c,Coat k,int bands=5,int sides=8){  // ↳ Ellipsoid mit eigenem Material.
            Vector3 n(float u,float v)=>new(MathF.Cos(u)*MathF.Cos(v),MathF.Sin(v),MathF.Sin(u)*MathF.Cos(v));  // ↳ Punkt auf der Einheitskugel.
            Vector3 Pos(Vector3 q)=>p+new Vector3(q.X*rx,q.Y*ry,q.Z*rz);  // ↳ Gestreckt auf die drei Halbachsen.
            for(int i=0;i<bands;i++)for(int j=0;j<sides;j++){  // ↳ Bänder von unten nach oben, Felder rundum.
                float u=Mathf.Tau*j/sides,v=Mathf.Pi*(i/(float)bands-.5f);  // ↳ Winkel des Felds.
                var a=n(u,v);var b=n(u+Mathf.Tau/sides,v);var d=n(u,v+Mathf.Pi/bands);var e=n(u+Mathf.Tau/sides,v+Mathf.Pi/bands);  // ↳ Vier Ecken.
                if(i==0){a=d;d=b;}  // ↳ Am Südpol ein Dreieck.
                Panel(k,c,a+b+e,Pos(a),Pos(b),Pos(e),i==0||i==bands-1?null:Pos(d),.9f);  // ↳ Am Nordpol ebenfalls ein Dreieck.
            }  // ↳ Ende der Felder.
        }  // ↳ Ende von Lump
        void Hoop(Vector3 centre,Vector3 axis,float r,float t,Color c,Coat k,int n=12){  // ↳ Ring aus kurzen Stäben um eine Achse.
            var e=axis.Cross(Math.Abs(axis.Normalized().Y)<.99f?Y:X).Normalized();var f=axis.Normalized().Cross(e);  // ↳ Zwei Richtungen in der Ringebene.
            for(int i=0;i<n;i++){float a=Mathf.Tau*i/n,b=Mathf.Tau*(i+1)/n;Strut(centre+(e*Mathf.Cos(a)+f*Mathf.Sin(a))*r,centre+(e*Mathf.Cos(b)+f*Mathf.Sin(b))*r,t,c,k,5);}  // ↳ Je Abschnitt ein Stab.
        }  // ↳ Ende von Hoop
        void Blade(Vector3 a,Vector3 tip,Vector3 side,Color c){  // ↳ Beidseitiges Blatt als Raute zwischen Ansatz und Spitze.
            var m=(a+tip)*.5f;var n=(tip-a).Cross(side);  // ↳ Mitte und Flächenrichtung.
            Panel(Coat.Lacquer,c,n,a,m+side,tip,m-side);Panel(Coat.Lacquer,c,-n,a,m+side,tip,m-side);  // ↳ Vorder- und Rückseite.
        }  // ↳ Ende von Blade
        void Tilted(Vector3 centre,Vector3 right,Vector3 slope,float thick,Color c,Coat k)=>Prism(centre,right,slope,right.Cross(slope).Normalized()*thick,c,k);  // ↳ Schräge Platte, etwa ein Pult.
        void Pull(float x,float y,float z)=>Lump(new(x,y,z+.012f),.014f,.014f,.014f,brassFit,Coat.Chrome,3,6);  // ↳ Messingknopf vor einer Front.
        void DrawerFront(float x0,float x1,float y0,float y1,float z){  // ↳ Schubladenfront mit einem oder zwei Knöpfen.
            Body(x0,x1,y0,y1,z,z+.018f,1.04f);  // ↳ Etwas heller als der Korpus.
            float mid=(x0+x1)*.5f,y=(y0+y1)*.5f;  // ↳ Mitte der Front.
            if(x1-x0>.6f){Pull(mid-(x1-x0)*.25f,y,z+.018f);Pull(mid+(x1-x0)*.25f,y,z+.018f);}else Pull(mid,y,z+.018f);  // ↳ Breite Fronten mit zwei Knöpfen.
        }  // ↳ Ende von DrawerFront
        void DoorFront(float x0,float x1,float y0,float y1,float z,int handle){  // ↳ Tür mit Füllung und Knopf auf der Griffseite.
            Body(x0,x1,y0,y1,z,z+.018f,1.03f);  // ↳ Rahmen der Tür.
            if(x1-x0>.16f&&y1-y0>.16f)Body(x0+.05f,x1-.05f,y0+.05f,y1-.05f,z+.018f,z+.026f,1.08f);  // ↳ Erhabene Füllung.
            Pull(handle>0?x1-.04f:handle<0?x0+.04f:(x0+x1)*.5f,Math.Clamp((y0+y1)*.5f,y0+.08f,Math.Max(y0+.08f,1.05f)),z+.018f);  // ↳ Knopf auf Griffhöhe.
        }  // ↳ Ende von DoorFront
        void Pot(float r0,float r1,float h,Color c,float x=0,float y=0,float z=0){  // ↳ Pflanztopf mit Erde, Boden an der Stelle (x, y, z).
            Pillar(x,z,y,y+h,r0,c,Coat.Lacquer,r1,14);Pillar(x,z,y+h-.025f,y+h,r1+.012f,Tone(c,.95f),Coat.Lacquer,-1,14);  // ↳ Konischer Topf mit Rand.
            Pillar(x,z,y+h,y+h+.004f,r1-.004f,potEarth,Coat.Cushion,-1,14);  // ↳ Erde knapp über dem Rand.
        }  // ↳ Ende von Pot
        Color Spine()=>spines[rnd.Next(spines.Length)];  // ↳ Zufälliger, aber je Stück fester Buchton.
        void Books(float x0,float x1,float y,float z0,float z1,float fill=.8f){  // ↳ Reihe stehender Bücher auf einem Brett.
            for(float x=x0;x<x1-.03f;){  // ↳ Von links nach rechts bis zum Ende des Bretts.
                float w=.025f+.035f*rnd.NextSingle(),h=(z1-z0)>.12f?.2f+.1f*rnd.NextSingle():.14f;  // ↳ Breite und Höhe des Buchs.
                if(rnd.NextSingle()<fill)Slab(x,Math.Min(x+w,x1),y,y+h,z0,z0+Math.Min(.2f,z1-z0),Spine(),Coat.Cushion);  // ↳ Lücken lockern die Reihe auf.
                x+=w+.003f;  // ↳ Schmaler Spalt.
            }  // ↳ Ende der Reihe.
        }  // ↳ Ende von Books

        void FurnitureForm(string form,int w,int d){  // ↳ Wählt den Bauplan der Form, jede Form im Katalog braucht einen.
            float hx=w*.5f-FurnishInset,zb=-d*.5f+FurnishInset,zf=d*.5f-FurnishInset;  // ↳ Nutzbare halbe Breite, Rück- und Vorderkante.
            switch(form){  // ↳ Formen in Katalogreihenfolge.
                case "stuhl":Chair(0);break;case "sprossenstuhl":Chair(1);break;case "polsterstuhl":Chair(2);break;  // ↳ Stühle mit Latten, Sprossen oder Polster.
                case "hocker":Stool();break;case "barhocker":BarStool();break;case "sitzsack":Beanbag();break;case "pouf":Pouf();break;  // ↳ Sitze ohne Lehne.
                case "sessel":Armchair(0);break;case "ohrensessel":Armchair(1);break;case "clubsessel":Armchair(2);break;  // ↳ Sessel mit niedriger, hoher oder runder Lehne.
                case "schaukelstuhl":Rocker();break;case "sitzbank":SettleBench(hx);break;case "truhenbank":ChestBench(hx);break;  // ↳ Schaukelstuhl und Bänke.
                case "sofa":Sofa(hx,w,false);break;case "ledersofa":Sofa(hx,w,true);break;case "chaiselongue":Chaise(hx);break;  // ↳ Sofas und Liege.
                case "tisch":Table(hx);break;case "bauerntisch":FarmTable(hx);break;case "rundtisch":RoundTable();break;  // ↳ Esstische.
                case "couchtisch":LowTable();break;case "beistelltisch":SideTable(.55f,false);break;case "teetisch":SideTable(.62f,true);break;  // ↳ Niedrige und runde Beistelltische.
                case "schreibtisch":Desk(hx);break;case "sekretaer":Bureau();break;case "konsole":WallTable();break;  // ↳ Arbeits- und Wandtische.
                case "klapptisch":DropLeaf();break;case "bistrotisch":Bistro();break;  // ↳ Kleine Tische.
                case "bett":Bed(hx,zb,zf,w,0);break;case "himmelbett":Bed(hx,zb,zf,w,1);break;case "bauernbett":Bed(hx,zb,zf,w,2);break;  // ↳ Betten mit Kopfteil, Himmel oder bemalten Wangen.
                case "metallbett":MetalBed(hx,zb,zf);break;case "kinderbett":Bed(hx,zb,zf,w,3);break;case "etagenbett":Bunk(hx,zb,zf);break;  // ↳ Metallbett, Kinderbett und Etagenbett.
                case "tagesbett":Daybed(hx,zb,zf);break;case "wiege":Cradle();break;case "nachttisch":Nightstand();break;  // ↳ Tagesbett, Wiege und Nachttisch.
                case "bettbank":BedBench(hx);break;case "futon":Futon(hx,zb,zf);break;  // ↳ Bank am Bettende und Futon.
                case "schrank":Wardrobe(hx,false);break;case "bauernschrank":Wardrobe(hx,true);break;case "spind":Locker();break;  // ↳ Kleiderschränke und Spind.
                case "kommode":Dresser(hx);break;case "regal":Bookcase(hx,w);break;case "vitrine":Cabinet();break;  // ↳ Kommode, Regal und Vitrine.
                case "sideboard":Sideboard(hx);break;case "truhe":Chest();break;case "leiterregal":LadderShelf();break;  // ↳ Anrichte, Truhe und Leiterregal.
                case "wandregal":WallShelf();break;case "garderobe":CoatRack();break;case "schuhschrank":ShoeCabinet();break;case "kleiderstaender":CoatStand();break;  // ↳ Flur und Wand.
                case "spuele":Sink(hx,w);break;case "herd":Cooker();break;case "holzherd":Stove();break;case "kuehlschrank":Fridge();break;  // ↳ Spüle, Herde und Kühlschrank.
                case "unterschrank":BaseCabinet(false);break;case "schubladen":BaseCabinet(true);break;case "kochinsel":Island(hx);break;  // ↳ Unterschränke und Kochinsel.
                case "haengeschrank":WallCabinet();break;case "buffet":KitchenDresser(hx);break;case "geschirrspueler":Dishwasher();break;  // ↳ Hängeschrank, Küchenbuffet und Geschirrspüler.
                case "hochschrank":Pantry();break;case "gewuerzregal":SpiceRack();break;case "backofen":BreadOven();break;  // ↳ Vorratsschrank, Gewürzregal und Brotbackofen.
                case "kaffeemaschine":CoffeeMaker();break;case "brotkasten":BreadBin();break;  // ↳ Kleingeräte auf der Arbeitsplatte.
                case "waschbecken":Basin();break;case "waschtisch":Vanity(hx,w);break;case "toilette":Toilet();break;  // ↳ Waschbecken, Waschtisch und Toilette.
                case "badewanne":Bathtub(hx,false);break;case "klauenwanne":Bathtub(hx,true);break;case "dusche":Shower();break;  // ↳ Wannen und Dusche.
                case "waschmaschine":Washer();break;case "spiegelschrank":MirrorCabinet();break;case "handtuchhalter":TowelRail();break;  // ↳ Waschmaschine und Badwand.
                case "badregal":BathShelf();break;case "waeschekorb":Hamper();break;case "spiegel":Mirror(false);break;case "spiegelrund":Mirror(true);break;  // ↳ Regal, Korb und Spiegel.
                case "stehlampe":FloorLamp();break;case "bogenlampe":ArcLamp();break;case "leselampe":ReadingLamp();break;case "deckenfluter":Uplight();break;  // ↳ Stehleuchten.
                case "tischlampe":TableLamp();break;case "arbeitslampe":DeskLamp();break;case "kerzenleuchter":Candelabra();break;case "petroleumlampe":OilLamp();break;  // ↳ Leuchten auf der Ablage.
                case "haengelampe":Pendant(false);break;case "pendel":Pendant(true);break;case "kronleuchter":Chandelier();break;  // ↳ Deckenleuchten.
                case "wandleuchte":Sconce();break;case "laterne":Lantern();break;  // ↳ Wandleuchte und Laterne.
                case "palme":Palm();break;case "baeumchen":Fig();break;case "monstera":Monstera();break;case "zitrus":Citrus(false);break;case "olive":Citrus(true);break;  // ↳ Kübelpflanzen.
                case "farn":Fern();break;case "blumenstaender":PlantStand();break;case "kaktus":Cactus();break;case "kraeuter":Herbs();break;  // ↳ Farn, Ständer, Kaktus und Kräuter.
                case "vase":Vase();break;case "orchidee":Orchid();break;case "ampel":HangingPlant();break;case "bonsai":Bonsai();break;case "blumenkasten":WindowBox();break;  // ↳ Vase, Orchidee, Ampel, Bonsai und Blumenkasten.
                case "bildquer":Picture(.4f,.28f,1.62f,0);break;case "bildhoch":Picture(.25f,.35f,1.65f,1);break;case "bildklein":Picture(.17f,.22f,1.66f,2);break;  // ↳ Bilder quer, hoch und klein.
                case "wanduhr":WallClock();break;case "wandteppich":Tapestry();break;case "kranz":WallWreath();break;case "vorhang":Curtain();break;  // ↳ Uhr, Wandteppich, Kranz und Vorhang.
                case "teppich":Rug(hx,zb,zf,w,d);break;case "rundteppich":RoundRug();break;case "flickenteppich":RagRug(hx,zb,zf);break;case "fell":Sheepskin();break;  // ↳ Teppiche und Fell.
                case "werkbank":Workbench(hx);break;case "hobelbank":JoinersBench(hx);break;case "naehtisch":SewingTable();break;case "staffelei":Easel();break;  // ↳ Werkbänke, Nähtisch und Staffelei.
                case "klavier":Piano();break;case "lesepult":Lectern();break;case "webstuhl":Loom(hx);break;case "spinnrad":SpinningWheel();break;  // ↳ Klavier, Pult, Webstuhl und Spinnrad.
                case "toepferscheibe":PottersWheel();break;case "spieltisch":GameTable();break;case "globus":Globe();break;  // ↳ Töpferscheibe, Spieltisch und Globus.
                case "werkzeugwand":ToolBoard();break;case "pinnwand":PinBoard();break;case "fernrohr":Telescope();break;case "gitarre":Guitar();break;  // ↳ Wände für Werkzeug und Zettel, Fernrohr und Gitarre.
                default:throw new InvalidOperationException("Möbelform fehlt "+form);  // ↳ Ein neues Katalogstück ohne Bauplan fällt in der Spielprobe auf.
            }  // ↳ Ende der Formwahl.
        }  // ↳ Ende von FurnitureForm
    }  // ↳ Ende des Möbelbaus.
}  // ↳ Ende der Möbeldarstellung.
