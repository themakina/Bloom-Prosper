using Godot;  // ↳ Baut Wände, Böden, Decke und Dach des Eigenheims als ein Netz je Material.
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Darstellung des Eigenheims nach eigenem Grundriss (BP-021.25 bis 021.27). Einzige Quelle ist der HousePlan aus dem Kern.
// Jedes Wandstück ist einen Meter lang und 16 cm dick. Türen und Fenster sitzen mittig mit 80 cm lichter Breite.
// „Ganz“ zeigt Decke, Dach und Giebel nach der gewählten Dachform (HouseRoof im Kern, BP-021.33), „Offen“ volle Wände ohne Dach,
// „Niedrig“ halbe Wände zum Planen (Stufenplan in ROADMAP.md).
// Entwürfe nutzen dasselbe Modell ohne Bodenkontakt. Ursprung ist die Mitte der äußersten Wandecken, wie Site.X und Site.Z.

/// <summary>Wie viel vom Eigenheim zu sehen ist.</summary>
public enum HouseView{Full,Open,Low}  // ↳ Mit Dach, ohne Dach, mit niedrigen Wänden.

public static partial class Architecture  // ↳ Ergänzt den Modellkatalog um das frei geplante Haus.
{  // ↳ Beginn der Hausdarstellung.
    internal const float HomeWall=2.6f,HomeLow=1.05f,HomeThick=.16f,HomeDoor=2.1f,HomeSill=.9f;  // ↳ Wandhöhe, Schnitthöhe, Wanddicke, Türsturz und Brüstung in Metern.
    internal const float OpenFrom=.1f,OpenTo=.9f;  // ↳ Lichte Öffnung im Meterstück, gemeinsam für Modell und Zielhilfe.
    const float HomeFoot=-.2f,HomePlinth=.28f,HomeSkirt=.08f;  // ↳ Wandfuß unter Gelände, Sockel und Fußleiste, Überstand und Neigung liefert das Dachmodell des Kerns.
    static readonly Dictionary<(string,HouseView),(ArrayMesh Mesh,Vector2[] Sole)> homes=[];  // ↳ Gebaute Häuser und Entwürfe nach sichtbarem Zustand.

    internal static Vector3 HomeCentre(HousePlan plan){  // ↳ Mitte zwischen den äußersten Wandecken, beim gebauten Haus gleich Site.X und Site.Z.
        if(plan.WallKeys.Count==0)return Vector3.Zero;  // ↳ Ein leerer Entwurf hat keine Lage.
        int x0=int.MaxValue,z0=int.MaxValue,x1=int.MinValue,z1=int.MinValue;  // ↳ Umgebendes Rechteck der Ecken.
        foreach(var w in plan.WallKeys){x0=Math.Min(x0,w.X);z0=Math.Min(z0,w.Z);x1=Math.Max(x1,w.End.X);z1=Math.Max(z1,w.End.Z);}  // ↳ Anfang und Ende jedes Stücks.
        return new((x0+x1)*.5f,0,(z0+z1)*.5f);  // ↳ Mitte in Hofmetern.
    }  // ↳ Ende von HomeCentre

    internal static MeshInstance3D OwnHome(HousePlan plan,HouseView view,bool draft=false){  // ↳ Hülle je sichtbarem Zustand mit der Einrichtung als Kind, Entwürfe ohne Bodenkontakt.
        var made=HomeMesh(plan,view);  // ↳ Wände, Öffnungen, Böden, Decke und Dach.
        var model=new MeshInstance3D{Name=draft?"Hausentwurf":"Eigenheim",Mesh=made.Mesh};  // ↳ Eigene Instanz für Sichtbarkeit und Lage.
        if(Furnishing(plan,view) is {} inside)model.AddChild(new MeshInstance3D{Name="Einrichtung",Mesh=inside});  // ↳ Möbel im selben Ursprung, verschwinden mit dem Haus.
        if(!draft)bases.Add(model,made.Sole);  // ↳ Nur das gebaute Haus erhält Kontaktschatten am Boden.
        return model;  // ↳ Die Weltansicht setzt die Lage.
    }  // ↳ Ende von OwnHome

    internal static (ArrayMesh Mesh,Vector2[] Sole) HomeMesh(HousePlan plan,HouseView view){  // ↳ Hülle nach Grundriss und Belägen, Umstellen der Möbel baut sie nicht neu.
        var key=(plan.ShellSignature,view);  // ↳ Gleiche Hüllen teilen sich ihr Netz.
        if(homes.TryGetValue(key,out var made))return made;  // ↳ Nur ein neuer Zustand wird gebaut.
        if(homes.Count>=24)homes.Clear();  // ↳ Viele Entwurfsschritte füllen den Vorrat nicht unbegrenzt.
        var b=new Builder();b.Dwelling(plan,view);  // ↳ Wände, Öffnungen, Böden, Decke und Dach.
        return homes[key]=(b.Finish(),b.Sole());  // ↳ Netz und Bodenkontakt gemeinsam merken.
    }  // ↳ Ende von HomeMesh

    // Beläge aus dem Katalog des Kerns: Die Art bestimmt die Oberfläche, der Farbton den Grundton.
    // Grundtöne bleiben hell, die Oberflächen liefern die Struktur.
    static Color Shade(int rgb)=>new(((uint)rgb<<8)|0xffu);  // ↳ Farbwert 0xRRGGBB als deckende Godot-Farbe.
    static (Coat Coat,Color Colour) Covering(string id){  // ↳ Wandbelag je Kennung.
        var m=HouseCatalog.Find(HouseCatalog.Coverings,id)??HouseCatalog.Find(HouseCatalog.Coverings,HouseCatalog.Outer)!;  // ↳ Unbekanntes zeigt den Grundputz.
        return (m.Range switch{"paneel"=>Coat.Timber,"kacheln"=>Coat.Flagstone,"klinker"=>Coat.Brick,"schalung"=>Coat.Siding,"schiefer"=>Coat.Slate,_=>Coat.Lime},Shade(m.Rgb));  // ↳ Holz, Fliesen, Klinker, Schalung und Schiefer, sonst Putz und Tapete.
    }  // ↳ Ende von Covering
    static (Coat Coat,Color Colour) Flooring(string id){  // ↳ Bodenbelag je Kennung.
        var m=HouseCatalog.Find(HouseCatalog.Floors,id)??HouseCatalog.Find(HouseCatalog.Floors,HouseCatalog.Floor)!;  // ↳ Unbekanntes zeigt die Vorgabe.
        return (m.Range switch{"fliesen"=>Coat.Flagstone,"estrich"=>Coat.Mineral,"teppich"=>Coat.Canvas,"linoleum"=>Coat.Lime,_=>Coat.Timber},Shade(m.Rgb));  // ↳ Fliesen, Estrich, Teppich und Linoleum, sonst Holzdielen.
    }  // ↳ Ende von Flooring
    static (Coat Coat,Color Colour) Roofing(string id){  // ↳ Dachdeckung je Kennung, auch für das Flachdach.
        var m=HouseCatalog.Roofing(id)??HouseCatalog.Find(HouseCatalog.Roofs,HouseCatalog.Roof)!;  // ↳ Unbekanntes zeigt die Vorgabe.
        return (m.Range switch{"ziegel"=>Coat.Tile,"kies"=>Coat.RiverStone,"gruen"=>Coat.Run,"bahn"=>Coat.Asphalt,_=>Coat.Slate},Shade(m.Rgb));  // ↳ Schiefer und Holzschindeln teilen die Form kleiner Platten, Kies zeigt Stein, das Gründach bewachsenen Boden, die Bahn glatten Belag.
    }  // ↳ Ende von Roofing
    internal static Material HomeFinish(string covering)=>Material(Covering(covering).Coat);  // ↳ Für Proben: Material eines Wandbelags, auch an Giebel und Attika.
    internal static Material HomeRoofFinish(string roofing)=>Material(Roofing(roofing).Coat);  // ↳ Für Proben: Material einer Dachdeckung.
    static Vector2 Grain(Coat coat,float along,float up)=>coat switch{  // ↳ Laufende Meter statt Stückanfang, damit Fugen über Wandstücke weiterlaufen.
        Coat.Brick=>new(along*.4f,-up*.4f),Coat.Siding=>new(along*.637f,-up*.637f),Coat.Flagstone=>new(along*.313f,-up*.313f),  // ↳ Gleiche Maßstäbe wie an den übrigen Gebäuden.
        Coat.Timber=>new(up*.54f,along*.95f),_=>new(along*.59f,-up*.59f)  // ↳ Holz mit stehender Faser, Putz und Stein gleichmäßig.
    };  // ↳ Ende von Grain

    sealed partial class Builder  // ↳ Wände, Öffnungen, Böden und Dach aus dem Grundriss.
    {  // ↳ Beginn des Hausaufbaus.
        HousePlan homePlan=null!;Vector3 homeCentre;float homeTop;HouseView homeView;  // ↳ Zustand während eines Aufbaus, nur im Hausbau gesetzt.
        Dictionary<(int,int),int>? homeJoints;  // ↳ Zahl der Wandstücke je Rasterecke, erst beim Hausbau angelegt.

        internal void Dwelling(HousePlan plan,HouseView view){  // ↳ Baut das ganze Haus in einem Zug.
            homePlan=plan;homeView=view;homeCentre=HomeCentre(plan);homeTop=view==HouseView.Low?HomeLow:HomeWall;  // ↳ Schnitthöhe nach Ansicht.
            homeJoints=[];  // ↳ Ecken neu zählen.
            foreach(var w in plan.WallKeys){homeJoints[w.Start]=homeJoints.GetValueOrDefault(w.Start)+1;homeJoints[w.End]=homeJoints.GetValueOrDefault(w.End)+1;}  // ↳ Beide Enden jedes Stücks.
            foreach(var w in plan.WallKeys)HomeWallPiece(w);  // ↳ Wände mit Türen und Fenstern.
            foreach(var c in plan.Cells)HomeFloorPiece(c);  // ↳ Böden nur in geschlossenen Räumen.
            if(view!=HouseView.Full)return;  // ↳ Offene und niedrige Ansicht zeigen keine Decke und kein Dach.
            foreach(var c in plan.Cells){var a=HomeLocal(c.X,c.Z)+Y*HomeWall;HomeSheet(Coat.Lime,new("f2ece2"),-Y,a,a+X,a+X+Z,a+Z,Grain(Coat.Lime,c.X,c.Z),Grain(Coat.Lime,c.X+1,c.Z),Grain(Coat.Lime,c.X+1,c.Z+1),Grain(Coat.Lime,c.X,c.Z+1));}  // ↳ Decke je Wohnmeter.
            HomeRoof();  // ↳ Dach nach der gewählten Form über dem ganzen Grundriss.
        }  // ↳ Ende von Dwelling

        Vector3 HomeLocal(float x,float z)=>new(x-homeCentre.X,0,z-homeCentre.Z);  // ↳ Hofmeter in Modellkoordinaten.

        // Ein Viereck mit eigenen Texturkoordinaten. a und b liegen unten und werden leicht abgedunkelt.
        void HomeSheet(Coat coat,Color col,Vector3 outside,Vector3 a,Vector3 b,Vector3 c,Vector3 d,Vector2 ua,Vector2 ub,Vector2 uc,Vector2 ud,float low=1){  // ↳ Wie Panel, aber ohne Stückversatz der Textur.
            if(!surfaces.TryGetValue(coat,out var s)){s=new Batch();surfaces.Add(coat,s);}  // ↳ Eine Oberfläche je Material.
            var cross=(b-a).Cross(c-a);if(cross.LengthSquared()<1e-12f)return;  // ↳ Entartete Flächen entfallen.
            bool flip=cross.Dot(outside)>0;var n=outside.Normalized();int i=s.position.Count;  // ↳ Umlaufsinn nach gewünschter Außenseite.
            s.Add(a,n,ua,Tone(col,low));s.Add(b,n,ub,Tone(col,low));s.Add(c,n,uc,col);s.Add(d,n,ud,col);  // ↳ Vier Ecken.
            s.indices.Add(i);s.indices.Add(i+(flip?2:1));s.indices.Add(i+(flip?1:2));  // ↳ Erstes Dreieck.
            s.indices.Add(i);s.indices.Add(i+(flip?3:2));s.indices.Add(i+(flip?2:3));  // ↳ Zweites Dreieck.
        }  // ↳ Ende von HomeSheet
        void HomeTri(Coat coat,Color col,Vector3 outside,Vector3 a,Vector3 b,Vector3 c,Vector2 ua,Vector2 ub,Vector2 uc){  // ↳ Ein Dreieck des Dachs.
            if(!surfaces.TryGetValue(coat,out var s)){s=new Batch();surfaces.Add(coat,s);}  // ↳ Eine Oberfläche je Material.
            var cross=(b-a).Cross(c-a);if(cross.LengthSquared()<1e-12f)return;  // ↳ Entartete Flächen entfallen.
            bool flip=cross.Dot(outside)>0;var n=outside.Normalized();int i=s.position.Count;  // ↳ Umlaufsinn nach gewünschter Außenseite.
            s.Add(a,n,ua,col);s.Add(b,n,ub,col);s.Add(c,n,uc,col);  // ↳ Drei Ecken.
            s.indices.Add(i);s.indices.Add(i+(flip?2:1));s.indices.Add(i+(flip?1:2));  // ↳ Ein Dreieck.
        }  // ↳ Ende von HomeTri

        // 0 = freies Ende, 1 = gerade fortgesetzt, 2 = Ecke oder Anschluss. Nur Ecken verlängern das Stück um die halbe Wanddicke.
        int HomeEnd(WallKey w,bool atStart){  // ↳ Art des Wandendes.
            var corner=atStart?w.Start:w.End;  // ↳ Betrachtete Rasterecke.
            if(homeJoints!.GetValueOrDefault(corner)<=1)return 0;  // ↳ Kein weiteres Stück an dieser Ecke.
            var next=w.AlongX?new WallKey(atStart?w.X-1:w.X+1,w.Z,true):new WallKey(w.X,atStart?w.Z-1:w.Z+1,false);  // ↳ Gleichgerichtetes Nachbarstück.
            return homePlan.HasWall(next)?1:2;  // ↳ Gerade Fortsetzung oder Ecke.
        }  // ↳ Ende von HomeEnd

        void HomeWallPiece(WallKey w){  // ↳ Ein Meter Wand samt Öffnung, Laibung und Beschlägen.
            var dir=w.AlongX?X:Z;var across=w.AlongX?Z:X;var start=HomeLocal(w.X,w.Z);float g0=w.AlongX?w.X:w.Z;  // ↳ Richtung, Vorderseite, Anfang und laufender Meter.
            int e0=HomeEnd(w,true),e1=HomeEnd(w,false);float t=HomeThick*.5f;  // ↳ Endarten und halbe Dicke.
            float s0=e0==2?-t:0,s1=e1==2?1+t:1;  // ↳ Ecken schließen sich durch die Verlängerung.
            bool low=homeView==HouseView.Low;var cap=low?new Color("5b524a"):new Color("e9e1d3");var reveal=new Color("eee5d6");  // ↳ Schnittfarbe im Grundriss, sonst heller Putz.
            var front=new WallSide(w,true);var back=new WallSide(w,false);  // ↳ Beide gestaltbaren Seiten.
            Vector3 P(float s,float y,float k)=>start+dir*s+across*k+Y*y;  // ↳ Punkt im Wandstück.
            void Skin(WallSide side,float a,float b,float y0,float y1){  // ↳ Eine Seite eines Teilstücks mit Sockel oder Fußleiste.
                float k=side.Front?t:-t;var n=side.Front?across:-across;bool outer=homePlan.Outer(side);  // ↳ Lage und Außenseite.
                var (coat,col)=Covering(homePlan.SideAt(side));  // ↳ Gewählter Belag.
                void Band(Coat c,Color colour,float ya,float yb){  // ↳ Ein waagerechtes Band der Seite.
                    if(yb-ya<.005f)return;  // ↳ Leere Bänder entfallen.
                    HomeSheet(c,colour,n,P(a,ya,k),P(b,ya,k),P(b,yb,k),P(a,yb,k),Grain(c,g0+a,ya),Grain(c,g0+b,ya),Grain(c,g0+b,yb),Grain(c,g0+a,yb),ya<.5f?.9f:1);  // ↳ Unten etwas dunkler.
                }  // ↳ Ende von Band
                if(outer){Band(Coat.Mineral,new("918c80"),y0,Math.Min(y1,HomePlinth));Band(coat,col,Math.Max(y0,HomePlinth),y1);}  // ↳ Außen ein Steinsockel bis 28 cm.
                else{float floor=Math.Max(y0,0);Band(Coat.Timber,new("ece5d8"),floor,Math.Min(y1,HomeSkirt));Band(coat,col,Math.Max(floor,HomeSkirt),y1);}  // ↳ Innen eine helle Fußleiste über dem Boden.
            }  // ↳ Ende von Skin
            void Chunk(float a,float b,float y0,float y1,bool top){  // ↳ Teilstück der Wand mit beiden Seiten und Krone.
                if(b-a<.005f||y1-y0<.005f)return;  // ↳ Leere Teilstücke entfallen.
                Skin(front,a,b,y0,y1);Skin(back,a,b,y0,y1);  // ↳ Vorder- und Rückseite.
                if(top)HomeSheet(Coat.Lime,cap,Y,P(a,y1,-t),P(b,y1,-t),P(b,y1,t),P(a,y1,t),Grain(Coat.Lime,g0+a,-t),Grain(Coat.Lime,g0+b,-t),Grain(Coat.Lime,g0+b,t),Grain(Coat.Lime,g0+a,t));  // ↳ Mauerkrone.
            }  // ↳ Ende von Chunk
            void Reveal(Vector3 n,Vector3 a,Vector3 b,Vector3 c,Vector3 d)=>HomeSheet(Coat.Lime,reveal,n,a,b,c,d,new(0,0),new(.1f,0),new(.1f,.6f),new(0,.6f),.94f);  // ↳ Laibungen und Stirnseiten in hellem Putz.
            if(e0==0)HomeSheet(Coat.Lime,cap,-dir,P(s0,HomeFoot,-t),P(s0,HomeFoot,t),P(s0,homeTop,t),P(s0,homeTop,-t),new(0,0),new(.1f,0),new(.1f,1.6f),new(0,1.6f));  // ↳ Freies Wandende am Anfang.
            if(e1==0)HomeSheet(Coat.Lime,cap,dir,P(s1,HomeFoot,-t),P(s1,HomeFoot,t),P(s1,homeTop,t),P(s1,homeTop,-t),new(0,0),new(.1f,0),new(.1f,1.6f),new(0,1.6f));  // ↳ Freies Wandende am Schluss.
            if(homeView==HouseView.Full)foreach(var side in new[]{front,back})if(homePlan.Outer(side))Above(side);  // ↳ Giebel oder Attika über der Außenseite (BP-021.33).
            void Above(WallSide side){  // ↳ Mauerwerk über der Mauerkrone: Giebel bis unter das Dach, beim Flachdach die Attika.
                var roof=homePlan.RoofModel;float k=side.Front?t:-t;var n=side.Front?across:-across;var (coat,col)=Covering(homePlan.SideAt(side));  // ↳ Dachmodell, Lage, Außenrichtung und Belag der Seite.
                if(roof.Form.Flat){  // ↳ Attika ringsum, außen im Fassadenbelag.
                    float eave=HouseRoof.EaveHeight,crest=eave+RoofCatalog.Parapet;  // ↳ Dachfläche und Oberkante der Attika.
                    HomeSheet(coat,col,n,P(s0,HomeWall,k),P(s1,HomeWall,k),P(s1,crest,k),P(s0,crest,k),Grain(coat,g0+s0,HomeWall),Grain(coat,g0+s1,HomeWall),Grain(coat,g0+s1,crest),Grain(coat,g0+s0,crest));  // ↳ Außenseite.
                    HomeSheet(Coat.Lime,new("d8d1c3"),-n,P(s0,eave,-k),P(s1,eave,-k),P(s1,crest,-k),P(s0,crest,-k),Grain(Coat.Lime,g0+s0,eave),Grain(Coat.Lime,g0+s1,eave),Grain(Coat.Lime,g0+s1,crest),Grain(Coat.Lime,g0+s0,crest),.92f);  // ↳ Innenseite über der Dachfläche in hellem Putz.
                    Bar(s0,s1,crest,crest+.05f,-t-.04f,t+.04f,new("a39d92"),Coat.Mineral);  // ↳ Abdeckung aus Stein mit Tropfkante nach beiden Seiten.
                    return;  // ↳ Attika fertig.
                }  // ↳ Ende der Attika.
                if(!roof.Gables.TryGetValue(side,out var rise))return;  // ↳ Traufseiten tragen keinen Giebel.
                float Crown(float s){float f=Math.Clamp(s,0,1)*4;int i=Math.Min((int)f,3);return HouseRoof.EaveHeight-.1f+rise[i]+(rise[i+1]-rise[i])*(f-i);}  // ↳ Oberkante unter der Untersicht des Dachs, zwischen den fünf Punkten des Kerns gerade.
                for(int u=0;u<4;u++){  // ↳ Vier Viertelmeter, an Ecken bis an die Nachbarwand verlängert.
                    float a=u==0?s0:u*.25f,b=u==3?s1:(u+1)*.25f;  // ↳ Anfang und Ende des Abschnitts.
                    HomeSheet(coat,col,n,P(a,HomeWall,k),P(b,HomeWall,k),P(b,Crown(b),k),P(a,Crown(a),k),Grain(coat,g0+a,HomeWall),Grain(coat,g0+b,HomeWall),Grain(coat,g0+b,Crown(b)),Grain(coat,g0+a,Crown(a)));  // ↳ Giebelfläche im Belag der Fassade.
                }  // ↳ Ende der Abschnitte.
            }  // ↳ Ende von Above
            var kind=homePlan.OpeningAt(w);  // ↳ Tür, Fenster oder geschlossene Wand.
            if(kind==HouseOpening.None){Chunk(s0,s1,HomeFoot,homeTop,true);return;}  // ↳ Geschlossenes Stück.
            float bottom=kind==HouseOpening.Door?0:HomeSill,head=HomeDoor,shown=Math.Min(head,homeTop);  // ↳ Unterkante, Sturz und sichtbare Oberkante der Öffnung.
            Chunk(s0,OpenFrom,HomeFoot,homeTop,true);Chunk(OpenTo,s1,HomeFoot,homeTop,true);  // ↳ Beide Pfeiler neben der Öffnung.
            if(kind==HouseOpening.Window)Chunk(OpenFrom,OpenTo,HomeFoot,Math.Min(bottom,homeTop),homeTop<=bottom);  // ↳ Brüstung unter dem Fenster.
            if(head<homeTop)Chunk(OpenFrom,OpenTo,head,homeTop,true);  // ↳ Sturz über der Öffnung.
            if(shown>bottom){  // ↳ Laibungen nur, wenn die Öffnung im Schnitt sichtbar ist.
                Reveal(dir,P(OpenFrom,bottom,-t),P(OpenFrom,bottom,t),P(OpenFrom,shown,t),P(OpenFrom,shown,-t));  // ↳ Linke Laibung.
                Reveal(-dir,P(OpenTo,bottom,-t),P(OpenTo,bottom,t),P(OpenTo,shown,t),P(OpenTo,shown,-t));  // ↳ Rechte Laibung.
                if(head<homeTop)Reveal(-Y,P(OpenFrom,head,-t),P(OpenTo,head,-t),P(OpenTo,head,t),P(OpenFrom,head,t));  // ↳ Untersicht des Sturzes.
                if(kind==HouseOpening.Window)Reveal(Y,P(OpenFrom,bottom,-t),P(OpenTo,bottom,-t),P(OpenTo,bottom,t),P(OpenFrom,bottom,t));  // ↳ Fensterbank in der Laibung.
            }  // ↳ Ende der Laibungen.
            var white=new Color("f1ebe1");  // ↳ Weiß lackierte Rahmen.
            void Bar(float a,float b,float y0,float y1,float k0,float k1,Color colour,Coat coat=Coat.Timber){  // ↳ Quader im Wandstück zwischen zwei Lagen und zwei Höhen.
                if(b-a<.005f||y1-y0<.005f)return;  // ↳ Im Schnitt verschwundene Teile entfallen.
                Prism(P((a+b)*.5f,(y0+y1)*.5f,(k0+k1)*.5f),dir*((b-a)*.5f),Y*((y1-y0)*.5f),across*((k1-k0)*.5f),colour,coat);  // ↳ Quader mit eigener Richtung.
            }  // ↳ Ende von Bar
            if(kind==HouseOpening.Door){  // ↳ Tür mit Schwelle, Zarge und offenem Blatt.
                Bar(OpenFrom,OpenTo,-.02f,.035f,-t-.01f,t+.01f,new("b9b0a2"),Coat.Mineral);  // ↳ Steinschwelle.
                Bar(OpenFrom,OpenFrom+.05f,0,shown,-t-.012f,t+.012f,white);Bar(OpenTo-.05f,OpenTo,0,shown,-t-.012f,t+.012f,white);  // ↳ Zarge an beiden Seiten.
                if(head<=homeTop)Bar(OpenFrom,OpenTo,head-.05f,head,-t-.012f,t+.012f,white);  // ↳ Zarge oben.
                float side=homePlan.Inside(w.Front)?1:-1;float leaf=Math.Min(head-.06f,homeTop-.03f);  // ↳ Blatt öffnet in den Raum, im Schnitt gekürzt.
                if(leaf>.05f)Prism(P(OpenFrom+.07f,.015f+leaf*.5f,side*(t+.39f)),dir*.02f,Y*(leaf*.5f),across*.39f,new("8a5d3b"),Coat.Joinery);  // ↳ Offenes Türblatt quer zur Wand.
                return;  // ↳ Tür fertig.
            }  // ↳ Ende der Tür.
            if(shown-bottom<.02f)return;  // ↳ Unter dem Schnitt liegt nichts vom Fenster.
            Bar(OpenFrom,OpenFrom+.05f,bottom,shown,-.035f,.035f,white);Bar(OpenTo-.05f,OpenTo,bottom,shown,-.035f,.035f,white);  // ↳ Seitliche Rahmen.
            Bar(OpenFrom,OpenTo,bottom,bottom+.05f,-.035f,.035f,white);Bar(.475f,.525f,bottom,shown,-.035f,.035f,white);  // ↳ Unterer Rahmen und Mittelpfosten.
            if(head<=homeTop)Bar(OpenFrom,OpenTo,head-.05f,head,-.035f,.035f,white);  // ↳ Oberer Rahmen.
            float g1=bottom+.05f,g2=Math.Min(head-.05f,shown);  // ↳ Glasfläche zwischen den Rahmen.
            foreach(float k in new[]{.004f,-.004f})if(g2>g1)HomeSheet(Coat.Pane,new("688591"),across*Math.Sign(k),P(OpenFrom+.05f,g1,k),P(OpenTo-.05f,g1,k),P(OpenTo-.05f,g2,k),P(OpenFrom+.05f,g2,k),new(0,0),new(1,0),new(1,1),new(0,1),.32f);  // ↳ Scheibe von beiden Seiten.
            foreach(var sill in new[]{front,back}){  // ↳ Fensterbank außen aus Stein, innen aus Holz.
                float k=sill.Front?1:-1;bool outer=homePlan.Outer(sill);  // ↳ Seite und Lage.
                if(outer)Bar(OpenFrom-.04f,OpenTo+.04f,bottom-.045f,bottom,k*(t-.01f),k*(t+.06f),new("b8ad9c"),Coat.Mineral);  // ↳ Steinbank mit Tropfkante.
                else Bar(OpenFrom-.03f,OpenTo+.03f,bottom-.03f,bottom,k*(t-.01f),k*(t+.035f),new("9f7148"));  // ↳ Holzbank im Raum.
            }  // ↳ Ende der Fensterbänke.
        }  // ↳ Ende von HomeWallPiece

        void HomeFloorPiece(Cell c){  // ↳ Boden eines Wohnmeters knapp über dem Gelände.
            var (coat,col)=Flooring(homePlan.FloorAt(c));var a=HomeLocal(c.X,c.Z)+Y*.02f;  // ↳ Belag und nordwestliche Ecke.
            Vector2 U(float x,float z)=>coat==Coat.Flagstone?new(x*.313f,z*.313f):new(x*.59f,z*.59f);  // ↳ Laufende Meter für durchgehende Fugen.
            HomeSheet(coat,col,Y,a,a+X,a+X+Z,a+Z,U(c.X,c.Z),U(c.X+1,c.Z),U(c.X+1,c.Z+1),U(c.X,c.Z+1));  // ↳ Ein Meter Boden.
        }  // ↳ Ende von HomeFloorPiece

        // Dach aus dem Höhenfeld des Kerns (HouseRoof, BP-021.33). Rasterpunkte und Feldmitten liegen auf dessen Viertelmeterraster,
        // die Höhen sind also dieselben wie im Voranschlag und im Regenschatten. Jedes Halbmeterfeld folgt mit seiner Diagonale der
        // wahren Mitte, so entstehen Grate, Kehlen, Knicke der Mansarde und der Bogen ohne Sonderfälle. Das Flachdach liegt eben.
        void HomeRoof(){  // ↳ Dachfläche, Untersicht und Stirnbrett.
            if(homePlan.Cells.Count==0)return;  // ↳ Ohne Raum kein Dach.
            var roof=homePlan.RoofModel;var (shell,colour)=Roofing(homePlan.RoofMaterial);  // ↳ Höhenfeld, Deckung und Farbton nach Wahl.
            if(roof.Form.Flat){  // ↳ Flachdach hinter der Attika.
                float y=HouseRoof.EaveHeight;Vector2 U(float x,float z)=>shell==Coat.Asphalt?new(x/3,z/3):new(x*.8f,z*.8f);  // ↳ Höhe und Maßstab der Oberfläche in Hofmetern.
                foreach(var c in homePlan.Cells){var a=HomeLocal(c.X,c.Z)+Y*y;HomeSheet(shell,colour,Y,a,a+X,a+X+Z,a+Z,U(c.X,c.Z),U(c.X+1,c.Z),U(c.X+1,c.Z+1),U(c.X,c.Z+1));}  // ↳ Ein Meter Deckung je Wohnmeter.
                return;  // ↳ Attika entsteht mit den Außenwänden.
            }  // ↳ Ende des Flachdachs.
            float eave=roof.Overhang;const float step=.5f;int nx=(int)Math.Round((homePlan.Width+2*eave)/step),nz=(int)Math.Round((homePlan.Depth+2*eave)/step);  // ↳ Halbmeterraster bis zur Traufe.
            float ox=homePlan.Anchor.X-eave,oz=homePlan.Anchor.Z-eave;  // ↳ Hofmeter des ersten Rasterpunkts.
            var h=new float[nx+1,nz+1];for(int i=0;i<=nx;i++)for(int j=0;j<=nz;j++)h[i,j]=roof.Height(ox+i*step,oz+j*step);  // ↳ Höhe an jedem Rasterpunkt.
            var roofed=new bool[nx,nz];var mid=new float[nx,nz];var crest=new float[nx,nz];  // ↳ Gedeckte Felder, Abstand und Höhe ihrer Mitte.
            for(int i=0;i<nx;i++)for(int j=0;j<nz;j++){float cx=ox+(i+.5f)*step,cz=oz+(j+.5f)*step;mid[i,j]=roof.Signed(cx,cz);crest[i,j]=roof.Height(cx,cz);roofed[i,j]=mid[i,j]>-eave+.01f;}  // ↳ Alles innerhalb des Überstands.
            Vector3 P(int i,int j,float lift=0)=>HomeLocal(ox+i*step,oz+j*step)+Y*(h[i,j]+lift);  // ↳ Rasterpunkt in Modellkoordinaten.
            void Cover(Vector3 a,Vector3 b,Vector3 c){  // ↳ Ein Dreieck der Deckung mit Ziegelreihen entlang der Traufe.
                var n=(b-a).Cross(c-a);if(n.Y<0)n=-n;n=n.Normalized();  // ↳ Normale nach oben.
                var flat=new Vector2(n.X,n.Z);var up=flat.Length()<1e-4f?new Vector2(0,1):-flat.Normalized();var along=new Vector2(up.Y,-up.X);  // ↳ Fallrichtung und Traufrichtung.
                Vector2 U(Vector3 p){var w=new Vector2(p.X+homeCentre.X,p.Z+homeCentre.Z);return new(w.Dot(along)*.0997f,w.Dot(up)*.1465f);}  // ↳ Gleiche Ziegelgröße wie an den übrigen Dächern.
                HomeTri(shell,colour,n,a,b,c,U(a),U(b),U(c));  // ↳ Oberseite.
            }  // ↳ Ende von Cover
            void Under(Vector3 a,Vector3 b,Vector3 c){  // ↳ Untersicht im Überstand aus Holz.
                var lift=Y*-.1f;a+=lift;b+=lift;c+=lift;var n=(b-a).Cross(c-a);if(n.Y>0)n=-n;  // ↳ Zehn Zentimeter unter der Deckung, Normale nach unten.
                Vector2 U(Vector3 p)=>new((p.X+homeCentre.X)*.59f,(p.Z+homeCentre.Z)*.59f);  // ↳ Bretter in Hofmetern.
                HomeTri(Coat.Timber,new("6b4a34"),n,a,b,c,U(a),U(b),U(c));  // ↳ Dunkles Holz.
            }  // ↳ Ende von Under
            for(int i=0;i<nx;i++)for(int j=0;j<nz;j++){  // ↳ Jedes gedeckte Halbmeterfeld.
                if(!roofed[i,j])continue;  // ↳ Außerhalb des Überstands.
                var p00=P(i,j);var p10=P(i+1,j);var p11=P(i+1,j+1);var p01=P(i,j+1);float hc=crest[i,j];  // ↳ Ecken und wahre Mitte.
                bool main=Math.Abs((p00.Y+p11.Y)*.5f-hc)<=Math.Abs((p10.Y+p01.Y)*.5f-hc);  // ↳ Die Diagonale, die der wahren Mitte folgt, bildet Grat oder Kehle.
                var tris=main?new[]{(p00,p10,p11),(p00,p11,p01)}:new[]{(p00,p10,p01),(p10,p11,p01)};  // ↳ Zwei Dreiecke je Feld.
                foreach(var (a,b,c) in tris){Cover(a,b,c);if(mid[i,j]<0)Under(a,b,c);}  // ↳ Untersicht nur außerhalb der Wände.
                void Fascia(int di,int dj,Vector3 a,Vector3 b){  // ↳ Stirnbrett an der Traufe.
                    int ni=i+di,nj=j+dj;if(ni>=0&&nj>=0&&ni<nx&&nj<nz&&roofed[ni,nj])return;  // ↳ Nur am Rand des Dachs, wo kein Nachbarfeld gedeckt ist.
                    var n=new Vector3(di,0,dj);HomeSheet(Coat.Timber,new("7a5238"),n,a-Y*.19f,b-Y*.19f,b+Y*.015f,a+Y*.015f,Grain(Coat.Timber,(a.X+a.Z),-.19f),Grain(Coat.Timber,(b.X+b.Z),-.19f),Grain(Coat.Timber,(b.X+b.Z),.015f),Grain(Coat.Timber,(a.X+a.Z),.015f));  // ↳ Brett vom Dachrand nach unten.
                }  // ↳ Ende von Fascia
                Fascia(0,-1,p00,p10);Fascia(1,0,p10,p11);Fascia(0,1,p11,p01);Fascia(-1,0,p01,p00);  // ↳ Vier Seiten des Felds.
            }  // ↳ Ende der Dachfelder.
        }  // ↳ Ende von HomeRoof
    }  // ↳ Ende des Hausaufbaus.
}  // ↳ Ende der Hausdarstellung.

public partial class WorldView  // ↳ Zeigt Entwurf und gebautes Eigenheim in der Spielwelt.
{  // ↳ Beginn der Entwurfsanzeige.
    MeshInstance3D? homeDraft;  // ↳ Laufender Entwurf aus dem Hausbau.
    string homeDraftKey="";  // ↳ Signatur und Ansicht des gezeigten Entwurfs, leer ohne Entwurf.
    internal bool HomeDrafting=>homeDraftKey!="";  // ↳ Solange ein Entwurf läuft, bleibt das gebaute Haus verborgen.
    internal MeshInstance3D? HomeDraftModel=>homeDraft;  // ↳ Für Proben: das gerade gezeigte Entwurfsmodell.
    internal Node3D? HomeModel=>valley.OwnHouse is {} built&&view.TryGetValue(built.Id,out var shown)?shown.model:null;  // ↳ Für Proben: das Modell des gebauten Hauses, ein Umbau ersetzt es samt Namen.
    internal void ShowHomeDraft(HousePlan? plan,HouseView mode){  // ↳ Tauscht das Entwurfsmodell nur bei geändertem Entwurf oder Ansicht.
        string key=plan==null?"":plan.Signature+"@"+mode;  // ↳ Gleicher Entwurf, gleiche Ansicht, kein Neuaufbau.
        if(key==homeDraftKey)return;  // ↳ Nichts geändert.
        homeDraftKey=key;homeDraft?.QueueFree();homeDraft=null;  // ↳ Altes Entwurfsmodell entfernen.
        if(valley.OwnHouse is {} built&&view.TryGetValue(built.Id,out var shown))shown.model.Visible=plan==null;  // ↳ Das gebaute Haus weicht dem Entwurf.
        if(plan==null||plan.WallKeys.Count==0)return;  // ↳ Ohne Wände gibt es nichts zu zeigen.
        homeDraft=Architecture.OwnHome(plan,mode,true);homeDraft.Position=OnGround(Architecture.HomeCentre(plan));AddChild(homeDraft);  // ↳ Entwurf an seiner Stelle im Hof.
    }  // ↳ Ende von ShowHomeDraft

    MeshInstance3D? cutHome;  // ↳ Modell des gebauten Hauses, für das cutView gilt.
    HouseView cutView=HouseView.Full;  // ↳ Gezeigte Hülle dieses Modells, ein neu gebautes Modell trägt das Dach.
    internal bool HomeRoofLifted=>cutView==HouseView.Open&&cutHome!=null&&cutHome==HomeModel;  // ↳ Für Proben: Decke und Dach sind gerade abgehoben.
    void HomeCutaway(Valley v){  // ↳ Hebt Decke und Dach ab, solange die Hofperson im Haus steht und die Kamera von außen blickt.
        if(v.OwnHouse is not {House:{} plan} built||!view.TryGetValue(built.Id,out var shown)||shown.model is not MeshInstance3D home)return;  // ↳ Ohne gebautes Eigenheim nichts zu tun.
        if(home!=cutHome){cutHome=home;cutView=HouseView.Full;}  // ↳ Nach einem Umbau zeigt das neue Modell zuerst das Dach.
        var want=!Ego&&plan.Inside(v.Player.At)?HouseView.Open:HouseView.Full;  // ↳ Von außen in die Räume sehen, aus den Augen der Hofperson mit Decke.
        if(want==cutView)return;  // ↳ Nur beim Betreten und Verlassen tauschen.
        cutView=want;home.Mesh=Architecture.HomeMesh(plan,want).Mesh;  // ↳ Hülle aus dem Vorrat, die Möbel bleiben als Kind unverändert.
    }  // ↳ Ende von HomeCutaway
}  // ↳ Ende der Entwurfsanzeige.
