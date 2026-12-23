using Godot;  // ↳ Baut Wände, Böden, Decke und Dach des Eigenheims als ein Netz je Material.
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Darstellung des Eigenheims nach eigenem Grundriss (BP-021.25 bis 021.27). Einzige Quelle ist der HousePlan aus dem Kern.
// Jedes Wandstück ist einen Meter lang und 16 cm dick. Türen und Fenster sitzen mittig mit 80 cm lichter Breite.
// „Ganz“ zeigt Decke, Dach und Giebel nach der gewählten Dachform (HouseRoof im Kern, BP-021.33), „Offen“ volle Wände ohne Dach,
// „Niedrig“ halbe Wände zum Planen (Stufenplan in ROADMAP.md).
// Entwürfe nutzen dasselbe Modell ohne Bodenkontakt. Ursprung ist die Mitte der äußersten Wandecken, wie Site.X und Site.Z.
// Obergeschosse (BP-021.31) stehen je 2,90 m höher. „Offen“ und „Niedrig“ schneiden über dem gewählten Geschoss ab, darunter
// stehen die Geschosse vollständig mit Decken, Treppen und den Flachdächern frei liegender Decken.

/// <summary>Wie viel vom Eigenheim zu sehen ist.</summary>
public enum HouseView{Full,Open,Low}  // ↳ Mit Dach, ohne Dach, mit niedrigen Wänden.

public static partial class Architecture  // ↳ Ergänzt den Modellkatalog um das frei geplante Haus.
{  // ↳ Beginn der Hausdarstellung.
    internal const float HomeWall=2.6f,HomeLow=1.05f,HomeThick=.16f,HomeDoor=2.1f,HomeSill=.9f;  // ↳ Wandhöhe, Schnitthöhe, Wanddicke, Türsturz und Brüstung in Metern.
    internal const float OpenFrom=.1f,OpenTo=.9f;  // ↳ Lichte Öffnung im Meterstück, gemeinsam für Modell und Zielhilfe.
    const float HomeFoot=-.2f,HomePlinth=.28f,HomeSkirt=.08f;  // ↳ Wandfuß unter Gelände, Sockel und Fußleiste, Überstand und Neigung liefert das Dachmodell des Kerns.
    static readonly Dictionary<(string,HouseView,int),(ArrayMesh Mesh,Vector2[] Sole)> homes=[];  // ↳ Gebaute Häuser und Entwürfe nach sichtbarem Zustand und Schnittgeschoss.

    internal static Vector3 HomeCentre(HousePlan plan){  // ↳ Mitte zwischen den äußersten Wandecken, beim gebauten Haus gleich Site.X und Site.Z.
        if(plan.WallKeys.Count==0)return Vector3.Zero;  // ↳ Ein leerer Entwurf hat keine Lage.
        int x0=int.MaxValue,z0=int.MaxValue,x1=int.MinValue,z1=int.MinValue;  // ↳ Umgebendes Rechteck der Ecken.
        foreach(var w in plan.WallKeys){x0=Math.Min(x0,w.X);z0=Math.Min(z0,w.Z);x1=Math.Max(x1,w.End.X);z1=Math.Max(z1,w.End.Z);}  // ↳ Anfang und Ende jedes Stücks.
        return new((x0+x1)*.5f,0,(z0+z1)*.5f);  // ↳ Mitte in Hofmetern.
    }  // ↳ Ende von HomeCentre

    // Oberstes gezeigtes Geschoss: „Ganz“ zeigt alle Geschosse samt Dach, die übrigen Ansichten enden am gewählten Geschoss.
    // Ein Schnitt über dem obersten Geschoss zeigt dessen Decke als Fläche, auf der das nächste Geschoss entsteht.
    internal static int HomeCut(HousePlan plan,HouseView view,int cut)=>view==HouseView.Full?plan.Levels-1:Math.Clamp(cut,0,HouseCatalog.MaxStoreys-1);  // ↳ Schnittgeschoss je Ansicht.

    internal static MeshInstance3D OwnHome(HousePlan plan,HouseView view,bool draft=false,int cut=HouseCatalog.MaxStoreys-1){  // ↳ Hülle je sichtbarem Zustand und Schnitt mit der Einrichtung als Kind, Entwürfe ohne Bodenkontakt.
        var made=HomeMesh(plan,view,cut);  // ↳ Wände, Öffnungen, Böden, Treppen, Decken und Dach bis zum Schnitt.
        var model=new MeshInstance3D{Name=draft?"Hausentwurf":"Eigenheim",Mesh=made.Mesh};  // ↳ Eigene Instanz für Sichtbarkeit und Lage.
        if(Furnishing(plan,view,cut) is {} inside)model.AddChild(new MeshInstance3D{Name="Einrichtung",Mesh=inside});  // ↳ Möbel bis zum Schnitt im selben Ursprung, verschwinden mit dem Haus.
        if(!draft)bases.Add(model,made.Sole);  // ↳ Nur das gebaute Haus erhält Kontaktschatten am Boden.
        return model;  // ↳ Die Weltansicht setzt die Lage.
    }  // ↳ Ende von OwnHome

    internal static (ArrayMesh Mesh,Vector2[] Sole) HomeMesh(HousePlan plan,HouseView view,int cut=HouseCatalog.MaxStoreys-1){  // ↳ Hülle nach Grundriss, Belägen und Schnitt, Umstellen der Möbel baut sie nicht neu.
        cut=HomeCut(plan,view,cut);var key=(plan.ShellSignature,view,cut);  // ↳ Gleiche Hüllen mit gleichem Schnitt teilen sich ihr Netz.
        if(homes.TryGetValue(key,out var made))return made;  // ↳ Nur ein neuer Zustand wird gebaut.
        if(homes.Count>=24)homes.Clear();  // ↳ Viele Entwurfsschritte füllen den Vorrat nicht unbegrenzt.
        var b=new Builder();b.Dwelling(plan,view,cut);  // ↳ Alle Geschosse bis zum Schnitt.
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
        HousePlan homePlan=null!;Vector3 homeCentre;float homeTop,homeBase;HouseView homeView;int homeLevel,homeCut,homeCovered;  // ↳ Zustand während eines Aufbaus: Schnitthöhe und Boden des Geschosses, Ansicht, Geschoss, Schnitt und Grenze der Flachdächer.
        Dictionary<(int,int),int>? homeJoints;  // ↳ Zahl der Wandstücke je Rasterecke im laufenden Geschoss, erst beim Hausbau angelegt.

        // Geschosse von unten nach oben (BP-021.31). Wände unter dem Schnitt reichen bis an die Wand darüber, Böden und Decken
        // bleiben über Treppen offen, frei liegende Decken unter dem obersten Geschoss tragen ein Flachdach mit Attika.
        internal void Dwelling(HousePlan plan,HouseView view,int cut){  // ↳ Baut das Haus bis zum Schnittgeschoss in einem Zug.
            homePlan=plan;homeView=view;homeCentre=HomeCentre(plan);homeCut=cut;homeCovered=view==HouseView.Full?plan.TopLevel:cut;  // ↳ Grundriss, Ansicht, Lage, Schnitt und Geschosse mit Flachdach über frei liegender Decke.
            for(int level=0;level<=Math.Min(cut,plan.Levels-1);level++){  // ↳ Jedes Geschoss bis zum Schnitt.
                homeLevel=level;homeBase=level*HouseCatalog.Storey;homeTop=view==HouseView.Low&&level==cut?HomeLow:HomeWall;  // ↳ Boden des Geschosses, nur das geschnittene Geschoss zeigt halbe Wände.
                homeJoints=[];var walls=plan.WallsOn(level);var holes=plan.HolesOn(level);  // ↳ Ecken je Geschoss neu zählen, Wände und Treppenöffnungen im Boden.
                foreach(var w in walls){homeJoints[w.Start]=homeJoints.GetValueOrDefault(w.Start)+1;homeJoints[w.End]=homeJoints.GetValueOrDefault(w.End)+1;}  // ↳ Beide Enden jedes Stücks.
                foreach(var w in walls)HomeWallPiece(w);  // ↳ Wände mit Türen und Fenstern.
                foreach(var c in plan.CellsOn(level))if(!holes.Contains(c))HomeFloorPiece(c);  // ↳ Böden nur in geschlossenen Räumen, über einer Treppe offen.
                HomeHoleRims(holes);  // ↳ Stirnseite der Decke rund um jede Treppenöffnung.
                foreach(var st in plan.StairsOn(level))HomeStair(st);  // ↳ Treppen, die in diesem Geschoss stehen.
                if(view!=HouseView.Full&&level==cut)continue;  // ↳ Offene und niedrige Ansicht zeigen über dem Schnitt keine Decke.
                var above=plan.HolesOn(level+1);  // ↳ Öffnungen in der Decke über den Treppen dieses Geschosses.
                foreach(var c in plan.CellsOn(level))if(!above.Contains(c)){var a=HomeLocal(c.X,c.Z)+Y*(homeBase+HomeWall);HomeSheet(Coat.Lime,new("f2ece2"),-Y,a,a+X,a+X+Z,a+Z,Grain(Coat.Lime,c.X,c.Z),Grain(Coat.Lime,c.X+1,c.Z),Grain(Coat.Lime,c.X+1,c.Z+1),Grain(Coat.Lime,c.X,c.Z+1));}  // ↳ Decke je Wohnmeter.
                if(level<homeCovered)HomeTerrace(above);  // ↳ Frei liegende Decke unter dem obersten Geschoss als Flachdach.
            }  // ↳ Ende der Geschosse.
            if(view==HouseView.Full)HomeRoof();  // ↳ Dach nach der gewählten Form über dem obersten Geschoss mit Räumen.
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
            return homePlan.HasWall(next,homeLevel)?1:2;  // ↳ Gerade Fortsetzung oder Ecke im selben Geschoss.
        }  // ↳ Ende von HomeEnd

        void HomeWallPiece(WallKey w){  // ↳ Ein Meter Wand samt Öffnung, Laibung und Beschlägen.
            var dir=w.AlongX?X:Z;var across=w.AlongX?Z:X;var start=HomeLocal(w.X,w.Z)+Y*homeBase;float g0=w.AlongX?w.X:w.Z;  // ↳ Richtung, Vorderseite, Anfang auf dem Geschossboden und laufender Meter.
            float top=homeLevel<homeCut&&homePlan.HasWall(w,homeLevel+1)?HouseCatalog.Storey+HomeFoot:homeTop;  // ↳ Steht darüber eine Wand, reicht diese bis an deren Fuß, sonst bis zur Schnitthöhe.
            int e0=HomeEnd(w,true),e1=HomeEnd(w,false);float t=HomeThick*.5f;  // ↳ Endarten und halbe Dicke.
            float s0=e0==2?-t:0,s1=e1==2?1+t:1;  // ↳ Ecken schließen sich durch die Verlängerung.
            bool low=top<HomeWall;var cap=low?new Color("5b524a"):new Color("e9e1d3");var reveal=new Color("eee5d6");  // ↳ Schnittfarbe im niedrig geschnittenen Geschoss, sonst heller Putz.
            var front=new WallSide(w,true);var back=new WallSide(w,false);  // ↳ Beide gestaltbaren Seiten.
            Vector3 P(float s,float y,float k)=>start+dir*s+across*k+Y*y;  // ↳ Punkt im Wandstück.
            void Skin(WallSide side,float a,float b,float y0,float y1){  // ↳ Eine Seite eines Teilstücks mit Sockel oder Fußleiste.
                float k=side.Front?t:-t;var n=side.Front?across:-across;bool outer=homePlan.Outer(side,homeLevel);  // ↳ Lage und Außenseite im eigenen Geschoss.
                var (coat,col)=Covering(homePlan.SideAt(side,homeLevel));  // ↳ Gewählter Belag.
                void Band(Coat c,Color colour,float ya,float yb){  // ↳ Ein waagerechtes Band der Seite.
                    if(yb-ya<.005f)return;  // ↳ Leere Bänder entfallen.
                    HomeSheet(c,colour,n,P(a,ya,k),P(b,ya,k),P(b,yb,k),P(a,yb,k),Grain(c,g0+a,ya),Grain(c,g0+b,ya),Grain(c,g0+b,yb),Grain(c,g0+a,yb),ya<.5f?.9f:1);  // ↳ Unten etwas dunkler.
                }  // ↳ Ende von Band
                if(outer&&homeLevel==0){Band(Coat.Mineral,new("918c80"),y0,Math.Min(y1,HomePlinth));Band(coat,col,Math.Max(y0,HomePlinth),y1);}  // ↳ Außen im Erdgeschoss ein Steinsockel bis 28 cm.
                else if(outer)Band(coat,col,y0,y1);  // ↳ Oben läuft die Fassade ohne Sockel weiter.
                else{float floor=Math.Max(y0,0);Band(Coat.Timber,new("ece5d8"),floor,Math.Min(y1,HomeSkirt));Band(coat,col,Math.Max(floor,HomeSkirt),y1);}  // ↳ Innen eine helle Fußleiste über dem Boden.
            }  // ↳ Ende von Skin
            void Chunk(float a,float b,float y0,float y1,bool top){  // ↳ Teilstück der Wand mit beiden Seiten und Krone.
                if(b-a<.005f||y1-y0<.005f)return;  // ↳ Leere Teilstücke entfallen.
                Skin(front,a,b,y0,y1);Skin(back,a,b,y0,y1);  // ↳ Vorder- und Rückseite.
                if(top)HomeSheet(Coat.Lime,cap,Y,P(a,y1,-t),P(b,y1,-t),P(b,y1,t),P(a,y1,t),Grain(Coat.Lime,g0+a,-t),Grain(Coat.Lime,g0+b,-t),Grain(Coat.Lime,g0+b,t),Grain(Coat.Lime,g0+a,t));  // ↳ Mauerkrone.
            }  // ↳ Ende von Chunk
            void Reveal(Vector3 n,Vector3 a,Vector3 b,Vector3 c,Vector3 d)=>HomeSheet(Coat.Lime,reveal,n,a,b,c,d,new(0,0),new(.1f,0),new(.1f,.6f),new(0,.6f),.94f);  // ↳ Laibungen und Stirnseiten in hellem Putz.
            if(e0==0)HomeSheet(Coat.Lime,cap,-dir,P(s0,HomeFoot,-t),P(s0,HomeFoot,t),P(s0,top,t),P(s0,top,-t),new(0,0),new(.1f,0),new(.1f,1.6f),new(0,1.6f));  // ↳ Freies Wandende am Anfang.
            if(e1==0)HomeSheet(Coat.Lime,cap,dir,P(s1,HomeFoot,-t),P(s1,HomeFoot,t),P(s1,top,t),P(s1,top,-t),new(0,0),new(.1f,0),new(.1f,1.6f),new(0,1.6f));  // ↳ Freies Wandende am Schluss.
            if(homeView==HouseView.Full||homeLevel<homeCovered)foreach(var side in new[]{front,back})if(homePlan.Outer(side,homeLevel))Above(side);  // ↳ Giebel, Attika des Flachdachs oder Brüstung über einer frei liegenden Decke (BP-021.33, BP-021.31).
            void Above(WallSide side){  // ↳ Mauerwerk über der Mauerkrone: Giebel bis unter das Dach, beim Flachdach und über frei liegenden Decken die Attika.
                if(top>HomeWall)return;  // ↳ Steht oben eine Wand, geht die Fassade dort weiter.
                bool main=homeView==HouseView.Full&&homeLevel==homePlan.TopLevel;var inner=(side.Front?back:front).Facing;  // ↳ Über dem obersten Geschoss mit Räumen sitzt das Dach, dahinter liegt die Zelle der Wand.
                if(!main&&(homeLevel>=homeCovered||!homePlan.Inside(inner,homeLevel)||homePlan.Inside(inner,homeLevel+1)||homePlan.HolesOn(homeLevel+1).Contains(inner)))return;  // ↳ Unter dem Dach nur am Rand einer frei liegenden Decke.
                var roof=homePlan.RoofModel;float k=side.Front?t:-t;var n=side.Front?across:-across;var (coat,col)=Covering(homePlan.SideAt(side,homeLevel));  // ↳ Dachmodell, Lage, Außenrichtung und Belag der Seite.
                if(!main||roof.Form.Flat){  // ↳ Attika ringsum, außen im Fassadenbelag.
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
            var kind=homePlan.OpeningAt(w,homeLevel);  // ↳ Tür, Fenster oder geschlossene Wand.
            if(kind==HouseOpening.None){Chunk(s0,s1,HomeFoot,top,true);return;}  // ↳ Geschlossenes Stück.
            float bottom=kind==HouseOpening.Door?0:HomeSill,head=HomeDoor,shown=Math.Min(head,top);  // ↳ Unterkante, Sturz und sichtbare Oberkante der Öffnung.
            Chunk(s0,OpenFrom,HomeFoot,top,true);Chunk(OpenTo,s1,HomeFoot,top,true);  // ↳ Beide Pfeiler neben der Öffnung.
            if(kind==HouseOpening.Window)Chunk(OpenFrom,OpenTo,HomeFoot,Math.Min(bottom,top),top<=bottom);  // ↳ Brüstung unter dem Fenster.
            if(head<top)Chunk(OpenFrom,OpenTo,head,top,true);  // ↳ Sturz über der Öffnung.
            if(shown>bottom){  // ↳ Laibungen nur, wenn die Öffnung im Schnitt sichtbar ist.
                Reveal(dir,P(OpenFrom,bottom,-t),P(OpenFrom,bottom,t),P(OpenFrom,shown,t),P(OpenFrom,shown,-t));  // ↳ Linke Laibung.
                Reveal(-dir,P(OpenTo,bottom,-t),P(OpenTo,bottom,t),P(OpenTo,shown,t),P(OpenTo,shown,-t));  // ↳ Rechte Laibung.
                if(head<top)Reveal(-Y,P(OpenFrom,head,-t),P(OpenTo,head,-t),P(OpenTo,head,t),P(OpenFrom,head,t));  // ↳ Untersicht des Sturzes.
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
                if(head<=top)Bar(OpenFrom,OpenTo,head-.05f,head,-t-.012f,t+.012f,white);  // ↳ Zarge oben.
                float side=homePlan.Inside(w.Front,homeLevel)?1:-1;float leaf=Math.Min(head-.06f,top-.03f);  // ↳ Blatt öffnet in den Raum, im Schnitt gekürzt.
                if(leaf>.05f)Prism(P(OpenFrom+.07f,.015f+leaf*.5f,side*(t+.39f)),dir*.02f,Y*(leaf*.5f),across*.39f,new("8a5d3b"),Coat.Joinery);  // ↳ Offenes Türblatt quer zur Wand.
                return;  // ↳ Tür fertig.
            }  // ↳ Ende der Tür.
            if(shown-bottom<.02f)return;  // ↳ Unter dem Schnitt liegt nichts vom Fenster.
            Bar(OpenFrom,OpenFrom+.05f,bottom,shown,-.035f,.035f,white);Bar(OpenTo-.05f,OpenTo,bottom,shown,-.035f,.035f,white);  // ↳ Seitliche Rahmen.
            Bar(OpenFrom,OpenTo,bottom,bottom+.05f,-.035f,.035f,white);Bar(.475f,.525f,bottom,shown,-.035f,.035f,white);  // ↳ Unterer Rahmen und Mittelpfosten.
            if(head<=top)Bar(OpenFrom,OpenTo,head-.05f,head,-.035f,.035f,white);  // ↳ Oberer Rahmen.
            float g1=bottom+.05f,g2=Math.Min(head-.05f,shown);  // ↳ Glasfläche zwischen den Rahmen.
            foreach(float k in new[]{.004f,-.004f})if(g2>g1)HomeSheet(Coat.Pane,new("688591"),across*Math.Sign(k),P(OpenFrom+.05f,g1,k),P(OpenTo-.05f,g1,k),P(OpenTo-.05f,g2,k),P(OpenFrom+.05f,g2,k),new(0,0),new(1,0),new(1,1),new(0,1),.32f);  // ↳ Scheibe von beiden Seiten.
            foreach(var sill in new[]{front,back}){  // ↳ Fensterbank außen aus Stein, innen aus Holz.
                float k=sill.Front?1:-1;bool outer=homePlan.Outer(sill,homeLevel);  // ↳ Seite und Lage im eigenen Geschoss.
                if(outer)Bar(OpenFrom-.04f,OpenTo+.04f,bottom-.045f,bottom,k*(t-.01f),k*(t+.06f),new("b8ad9c"),Coat.Mineral);  // ↳ Steinbank mit Tropfkante.
                else Bar(OpenFrom-.03f,OpenTo+.03f,bottom-.03f,bottom,k*(t-.01f),k*(t+.035f),new("9f7148"));  // ↳ Holzbank im Raum.
            }  // ↳ Ende der Fensterbänke.
        }  // ↳ Ende von HomeWallPiece

        void HomeFloorPiece(Cell c){  // ↳ Boden eines Wohnmeters knapp über dem Geschossboden.
            var (coat,col)=Flooring(homePlan.FloorAt(c,homeLevel));var a=HomeLocal(c.X,c.Z)+Y*(homeBase+.02f);  // ↳ Belag und nordwestliche Ecke.
            Vector2 U(float x,float z)=>coat==Coat.Flagstone?new(x*.313f,z*.313f):new(x*.59f,z*.59f);  // ↳ Laufende Meter für durchgehende Fugen.
            HomeSheet(coat,col,Y,a,a+X,a+X+Z,a+Z,U(c.X,c.Z),U(c.X+1,c.Z),U(c.X+1,c.Z+1),U(c.X,c.Z+1));  // ↳ Ein Meter Boden.
        }  // ↳ Ende von HomeFloorPiece

        // Stirnseite der Decke rund um eine Treppenöffnung, von der Decke darunter bis zum Boden dieses Geschosses (BP-021.31).
        void HomeHoleRims(IReadOnlyCollection<Cell> holes){  // ↳ Rand der Öffnung im Boden.
            foreach(var c in holes)foreach(var (dx,dz) in new[]{(1,0),(-1,0),(0,1),(0,-1)}){  // ↳ Vier Kanten jeder offenen Zelle.
                if(holes.Contains(new(c.X+dx,c.Z+dz)))continue;  // ↳ Zwischen zwei offenen Zellen liegt keine Kante.
                int x0=dx>0?c.X+1:c.X,z0=dz>0?c.Z+1:c.Z,x1=dx==0?c.X+1:x0,z1=dz==0?c.Z+1:z0;  // ↳ Anfang und Ende der Kante.
                var a=HomeLocal(x0,z0);var b=HomeLocal(x1,z1);float y0=homeBase-HouseCatalog.Storey+HomeWall,y1=homeBase+.02f;  // ↳ Von der Decke darunter bis zum Boden.
                HomeSheet(Coat.Lime,new("e9e2d6"),new(-dx,0,-dz),a+Y*y0,b+Y*y0,b+Y*y1,a+Y*y1,Grain(Coat.Lime,x0+z0,y0),Grain(Coat.Lime,x1+z1,y0),Grain(Coat.Lime,x1+z1,y1),Grain(Coat.Lime,x0+z0,y1));  // ↳ Heller Putz zur Öffnung hin.
            }  // ↳ Ende der Kanten.
        }  // ↳ Ende von HomeHoleRims

        // Frei liegende Decke eines unteren Geschosses als Flachdach (HouseRoof.Terrace im Kern), die Attika entsteht mit den Außenwänden.
        void HomeTerrace(IReadOnlyCollection<Cell> holes){  // ↳ Deckung über den Wohnmetern ohne Raum darüber.
            var (shell,colour)=Roofing(homePlan.TerraceMaterial);float y=homeBase+HouseRoof.EaveHeight;  // ↳ Deckung wie im Kern und Höhe der Fläche.
            Vector2 U(float x,float z)=>shell==Coat.Asphalt?new(x/3,z/3):new(x*.8f,z*.8f);  // ↳ Gleicher Maßstab wie beim Flachdach.
            foreach(var c in homePlan.CellsOn(homeLevel)){  // ↳ Jeder Wohnmeter des Geschosses.
                if(homePlan.Inside(c,homeLevel+1)||holes.Contains(c))continue;  // ↳ Unter einem Raum und über einer Treppe liegt keine Deckung.
                var a=HomeLocal(c.X,c.Z)+Y*y;HomeSheet(shell,colour,Y,a,a+X,a+X+Z,a+Z,U(c.X,c.Z),U(c.X+1,c.Z),U(c.X+1,c.Z+1),U(c.X,c.Z+1));  // ↳ Ein Meter Deckung.
            }  // ↳ Ende der Wohnmeter.
        }  // ↳ Ende von HomeTerrace

        // Treppen (BP-021.31) aus Form und Ausführung im Katalog des Kerns. Gerade und gewinkelte Läufe folgen den Stufenzellen,
        // im Winkel liegt ein Podest. Die Wendeltreppe windet sich mit dünnen Platten um eine Spindel. Alle Stufen steigen gleich
        // hoch bis zum Boden darüber. Offene Seiten tragen ein Geländer, oben umgibt eine Brüstung die Öffnung bis auf den Austritt.
        const float StairHand=.9f,StairMargin=.03f;  // ↳ Höhe des Handlaufs über den Stufen und Luft der Stufen zum Rand.
        readonly record struct StairRun((int U,int V) Cell,(int U,int V) In,(int U,int V) Out,int First,int Count);  // ↳ Eine Stufenzelle: Lage, Richtung hinein und hinaus, erste Stufe und Zahl ihrer Stufen.
        static StairRun[] StairRuns(StairKind kind){  // ↳ Stufenzellen eines Laufs in eigenen Achsen, ein Richtungswechsel wird zum Podest.
            var path=kind.Path;var dirs=new (int U,int V)[path.Length+1];  // ↳ Richtung vor jeder Zelle und hinter der letzten.
            for(int i=0;i<=path.Length;i++){var a=i==0?kind.Foot:path[i-1];var b=i<path.Length?path[i]:kind.Exit;dirs[i]=(b.U-a.U,b.V-a.V);}  // ↳ Vom Antritt bis zum Austritt.
            int corners=0;for(int i=0;i<path.Length;i++)if(dirs[i]!=dirs[i+1])corners++;  // ↳ Zahl der Podeste.
            int straight=path.Length-corners,per=straight==0?1:Math.Max(1,(int)Math.Round((16f-corners)/straight));  // ↳ Rund sechzehn Stufen je Treppe, ein Podest zählt als eine.
            var runs=new StairRun[path.Length];int first=0;  // ↳ Stufen von unten nach oben durchzählen.
            for(int i=0;i<path.Length;i++){int n=dirs[i]==dirs[i+1]?per:1;runs[i]=new(path[i],dirs[i],dirs[i+1],first,n);first+=n;}  // ↳ Gerade Zellen mit mehreren Stufen, Podeste mit einer.
            return runs;  // ↳ Fertig.
        }  // ↳ Ende von StairRuns
        static (float From,float To) SpiralSweep(StairKind kind){  // ↳ Winkel der Wendel am Antritt und am Austritt um die Mitte der Fläche.
            var o=new Vector2(kind.Width*.5f,kind.Depth*.5f);float Angle(Vector2 p)=>Mathf.Atan2(p.Y-o.Y,p.X-o.X);  // ↳ Mitte und Winkel eines Punkts.
            float Next(float prev,float a){while(a-prev>Mathf.Pi)a-=Mathf.Tau;while(a-prev<-Mathf.Pi)a+=Mathf.Tau;return a;}  // ↳ Nächster Winkel ohne Sprung über eine volle Drehung.
            Vector2 Edge((int U,int V) a,(int U,int V) b)=>new((a.U+b.U+1)*.5f,(a.V+b.V+1)*.5f);  // ↳ Mitte der Kante zwischen zwei Zellen.
            float from=Angle(Edge(kind.Foot,kind.Path[0])),t=from;  // ↳ Beginn an der Kante zum Antritt.
            foreach(var c in kind.Path)t=Next(t,Angle(new(c.U+.5f,c.V+.5f)));  // ↳ Über die Mitten der Stufenzellen in Laufrichtung.
            return (from,Next(t,Angle(Edge(kind.Path[^1],kind.Exit))));  // ↳ Ende an der Kante zum Austritt.
        }  // ↳ Ende von SpiralSweep
        static Vector2 SpiralRim(StairKind kind,float t,float inset){  // ↳ Punkt auf dem Rand der Wendelfläche in Richtung t.
            var o=new Vector2(kind.Width*.5f,kind.Depth*.5f);var r=new Vector2(Mathf.Cos(t),Mathf.Sin(t));  // ↳ Mitte und Richtung.
            float s=Math.Min((o.X-inset)/Math.Max(Math.Abs(r.X),1e-4f),(o.Y-inset)/Math.Max(Math.Abs(r.Y),1e-4f));return o+r*s;  // ↳ Bis zur näheren Seite des Rechtecks.
        }  // ↳ Ende von SpiralRim
        static IEnumerable<Vector2> SpiralCorners(StairKind kind,float t0,float t1,float inset){  // ↳ Ecken der Wendelfläche zwischen zwei Winkeln in Laufrichtung.
            var o=new Vector2(kind.Width*.5f,kind.Depth*.5f);float hw=o.X-inset,hd=o.Y-inset,lo=Math.Min(t0,t1),hi=Math.Max(t0,t1);var found=new List<(float At,Vector2 Corner)>();  // ↳ Halbe Maße und Winkelbereich.
            foreach(var c in new Vector2[]{new(hw,hd),new(-hw,hd),new(-hw,-hd),new(hw,-hd)}){float b=Mathf.Atan2(c.Y,c.X);for(int j=-2;j<=3;j++){float a=b+Mathf.Tau*j;if(a>lo&&a<hi)found.Add((a,o+c));}}  // ↳ Jede Ecke in jeder Umdrehung.
            return (t1>t0?found.OrderBy(f=>f.At):found.OrderByDescending(f=>f.At)).Select(f=>f.Corner);  // ↳ In der Reihenfolge des Laufs.
        }  // ↳ Ende von SpiralCorners
        static List<Vector2[]> StairTreads(StairKind kind){  // ↳ Trittflächen in eigenen Achsen der Treppe, von unten nach oben.
            var list=new List<Vector2[]>();const float m=StairMargin;  // ↳ Luft zu Wand und Nachbarstufe.
            if(kind.Id=="wendel"){  // ↳ Keilstufen um die Spindel.
                var o=new Vector2(kind.Width*.5f,kind.Depth*.5f);var (a0,a1)=SpiralSweep(kind);const int n=16;const float r0=.1f;  // ↳ Mitte, Winkelbereich, Stufenzahl und Abstand zur Spindel.
                Vector2 Ray(float t)=>new(Mathf.Cos(t),Mathf.Sin(t));  // ↳ Richtung eines Winkels.
                for(int k=0;k<n;k++){  // ↳ Jede Keilstufe.
                    float t0=a0+(a1-a0)*k/n,t1=a0+(a1-a0)*(k+1)/n;var ring=new List<Vector2>{o+Ray(t0)*r0,SpiralRim(kind,t0,m)};  // ↳ An der Spindel beginnen, dann nach außen.
                    ring.AddRange(SpiralCorners(kind,t0,t1,m));ring.Add(SpiralRim(kind,t1,m));ring.Add(o+Ray(t1)*r0);list.Add([..ring]);  // ↳ Über die Ecken der Fläche zurück zur Spindel.
                }  // ↳ Ende der Keilstufen.
                return list;  // ↳ Fertig.
            }  // ↳ Ende der Wendel.
            foreach(var r in StairRuns(kind)){  // ↳ Jede Stufenzelle.
                var c=new Vector2(r.Cell.U+.5f,r.Cell.V+.5f);  // ↳ Mitte der Zelle.
                if(r.In!=r.Out){list.Add([c+new Vector2(-.5f+m,-.5f+m),c+new Vector2(.5f-m,-.5f+m),c+new Vector2(.5f-m,.5f-m),c+new Vector2(-.5f+m,.5f-m)]);continue;}  // ↳ Podest im Winkel über die ganze Zelle.
                var d=new Vector2(r.In.U,r.In.V);var a=new Vector2(-d.Y,d.X)*(.5f-m);var entry=c-d*.5f;  // ↳ Laufrichtung, halbe Breite und Kante, über die der Lauf die Zelle betritt.
                for(int s=0;s<r.Count;s++){var p0=entry+d*((float)s/r.Count);var p1=entry+d*((s+1f)/r.Count);list.Add([p0-a,p1-a,p1+a,p0+a]);}  // ↳ Gleich tiefe Stufen entlang des Laufs.
            }  // ↳ Ende der Stufenzellen.
            return list;  // ↳ Fertig.
        }  // ↳ Ende von StairTreads
        void StairSlab(Vector3[] ring,float y0,float y1,Color c,Coat coat){  // ↳ Senkrechter Körper über einer konvexen Grundfläche zwischen zwei Höhen.
            if(y1-y0<.005f||ring.Length<3)return;  // ↳ Leere Körper entfallen.
            var mid=Vector3.Zero;foreach(var p in ring)mid+=p;mid/=ring.Length;mid.Y=0;  // ↳ Mitte der Grundfläche.
            Vector3 At(Vector3 p,float y)=>p with{Y=y};Vector2 U(Vector3 p)=>new((p.X+homeCentre.X)*.59f,(p.Z+homeCentre.Z)*.59f);  // ↳ Punkt in einer Höhe und Textur in Hofmetern.
            for(int i=1;i+1<ring.Length;i++){  // ↳ Fächer über die Grundfläche.
                HomeTri(coat,c,Y,At(ring[0],y1),At(ring[i],y1),At(ring[i+1],y1),U(ring[0]),U(ring[i]),U(ring[i+1]));  // ↳ Trittfläche.
                HomeTri(coat,Tone(c,.8f),-Y,At(ring[0],y0),At(ring[i],y0),At(ring[i+1],y0),U(ring[0]),U(ring[i]),U(ring[i+1]));  // ↳ Unterseite etwas dunkler.
            }  // ↳ Ende des Fächers.
            for(int i=0;i<ring.Length;i++){  // ↳ Jede Seite des Körpers.
                var a=ring[i];var b=ring[(i+1)%ring.Length];var edge=b-a;edge.Y=0;if(edge.LengthSquared()<1e-8f)continue;  // ↳ Kante der Grundfläche, entartete entfallen.
                var n=new Vector3(edge.Z,0,-edge.X);if(n.Dot((a+b)*.5f-mid)<0)n=-n;  // ↳ Senkrecht zur Kante nach außen.
                float u0=(a.X+a.Z+homeCentre.X+homeCentre.Z)*.59f,u1=u0+edge.Length()*.59f;  // ↳ Laufende Meter entlang der Kante.
                HomeSheet(coat,c,n,At(a,y0),At(b,y0),At(b,y1),At(a,y1),new(u0,-y0*.59f),new(u1,-y0*.59f),new(u1,-y1*.59f),new(u0,-y1*.59f),.92f);  // ↳ Stirnseite, unten leicht dunkler.
            }  // ↳ Ende der Seiten.
        }  // ↳ Ende von StairSlab
        void HomeStair(HouseStair st){  // ↳ Stufen, Geländer und Brüstung einer Treppe in ihrem Geschoss.
            if(!StairCatalog.TryParse(st.Piece,out var kind,out var finish))return;  // ↳ Unbekannte Treppen entfallen.
            var colour=Shade(finish.Rgb);var coat=finish.Id switch{"weiss"=>Coat.Lacquer,"stein"=>Coat.Mineral,"stahl"=>Coat.Iron,_=>Coat.Timber};  // ↳ Ton und Oberfläche der Ausführung: Lack, Naturstein, Stahl oder Holz.
            bool solid=finish.Id=="stein",spiral=kind.Id=="wendel";  // ↳ Stein als Block bis zum Boden, die Wendel mit dünnen Platten.
            var rail=solid?new Color("3f4144"):Tone(colour,finish.Id is "weiss" or "stahl"?.92f:.78f);var railCoat=solid?Coat.Iron:coat;  // ↳ Handlauf etwas dunkler, am Steinlauf aus dunklem Stahl.
            float cx=st.X+st.Wide*.5f,cz=st.Z+st.Deep*.5f;  // ↳ Mitte der Fläche in Hofmetern.
            var (rx,rz)=st.Facing switch{0=>(1,0),1=>(0,-1),2=>(-1,0),_=>(0,1)};var (ax,az)=st.Facing switch{0=>(0,1),1=>(1,0),2=>(0,-1),_=>(-1,0)};  // ↳ Querachse und Richtung nach vorn wie HouseStair.Spot.
            Vector3 At(Vector2 p,float y){float lu=p.X-kind.Width*.5f,lv=p.Y-kind.Depth*.5f;return HomeLocal(cx+rx*lu+ax*lv,cz+rz*lu+az*lv)+Y*(homeBase+y);}  // ↳ Punkt in eigenen Achsen über dem Geschossboden.
            bool Walled((int U,int V) a,(int U,int V) b,int level)=>homePlan.HasWall(WallKey.Between(st.Spot(a.U,a.V),st.Spot(b.U,b.V)),level);  // ↳ Wand zwischen zwei Zellen in eigenen Achsen.
            bool cut=homeView==HouseView.Low&&homeLevel==homeCut;  // ↳ Im niedrigen Schnitt endet die Treppe an der Schnitthöhe.
            var treads=StairTreads(kind);float rise=HouseCatalog.Storey/(treads.Count+1);float Top(int k)=>(k+1)*rise;  // ↳ Trittflächen, gleiche Steigung bis zum Boden darüber und Höhe jeder Stufe.
            for(int k=0;k<treads.Count;k++){  // ↳ Jede Stufe als Körper.
                if(cut&&Top(k)>homeTop)break;  // ↳ Über dem Schnitt nichts mehr.
                float bottom=solid?0:spiral?Top(k)-.06f:Math.Max(0,Top(k)-.24f);  // ↳ Block, dünne Platte oder Band mit Sägezahn darunter.
                StairSlab([..treads[k].Select(p=>At(p,0))],homeBase+bottom,homeBase+Top(k),Tone(colour,k%2==0?1:.95f),coat);  // ↳ Stufen im Wechsel minimal heller.
            }  // ↳ Ende der Stufen.
            if(cut)return;  // ↳ Im Schnitt kein Geländer.
            void Rail(Vector3 a,Vector3 b,float w=.05f)=>Beam(a,b,w,w,rail,railCoat);  // ↳ Handlauf oder Stab.
            bool gallery=homeLevel<homeCut&&homeLevel+1<homePlan.Levels;float cap=HouseCatalog.Storey+.02f;  // ↳ Ob oben die Brüstung zu sehen ist, und der Boden darüber.
            bool Rim((int U,int V) c,(int U,int V) next)=>gallery&&(next.U<0||next.V<0||next.U>=kind.Width||next.V>=kind.Depth)&&!Walled(c,next,homeLevel+1);  // ↳ Kante, an der oben die Brüstung steht.
            void Hand(Vector2 a,Vector2 b,float ha,float hb,float top){  // ↳ Handlauf zwischen zwei Punkten, über dem Boden darüber übernimmt die Brüstung.
                if(ha>top&&hb>top)return;  // ↳ Ganz über dem Boden darüber.
                if(ha>top){a=a.Lerp(b,(ha-top)/(ha-hb));ha=top;}else if(hb>top){b=b.Lerp(a,(hb-top)/(hb-ha));hb=top;}  // ↳ Am Rand der Öffnung enden.
                Rail(At(a,ha),At(b,hb));  // ↳ Handlauf.
            }  // ↳ Ende von Hand
            void Balusters(Vector2 a,Vector2 b,Func<Vector2,(float Low,float High)> span,float top=float.MaxValue){  // ↳ Senkrechte Stäbe im Abstand von 25 cm zwischen Stufe und Handlauf.
                for(float f=.125f;f<1;f+=.25f){var p=a.Lerp(b,f);var (lo,hi)=span(p);if(hi-lo>.05f&&hi<=top)Rail(At(p,lo),At(p,hi),.025f);}  // ↳ Ohne Stab auf den Ecken, die zwei Kanten teilen, und über dem Boden darüber.
            }  // ↳ Ende von Balusters
            (Vector2 A,Vector2 B) Edge((int U,int V) c,(int U,int V) d){  // ↳ Kante einer Zelle in Richtung d.
                float u=c.U,v=c.V;return d switch{(1,0)=>(new(u+1,v),new(u+1,v+1)),(-1,0)=>(new(u,v),new(u,v+1)),(0,1)=>(new(u,v+1),new(u+1,v+1)),_=>(new(u,v),new(u+1,v))};  // ↳ Vier Kanten im Raster.
            }  // ↳ Ende von Edge
            (int U,int V)[] sides=[(1,0),(-1,0),(0,1),(0,-1)];  // ↳ Vier Richtungen.
            if(spiral){  // ↳ Spindel und äußerer Handlauf der Wendel.
                var o=new Vector2(kind.Width*.5f,kind.Depth*.5f);var (a0,a1)=SpiralSweep(kind);const int n=16;  // ↳ Mitte, Winkelbereich und Stufenzahl wie bei den Stufen.
                Turn(At(o,0),At(o,HouseCatalog.Storey+StairHand),.07f,.07f,rail,railCoat,12);  // ↳ Spindel vom Boden bis zur Höhe der Brüstung darüber.
                float Lift(float t)=>rise*(1+n*(t-a0)/(a1-a0))+StairHand;float top=gallery?cap:float.MaxValue;  // ↳ Handlauf steigt mit dem Winkel, oben übernimmt die Brüstung.
                var points=new List<(Vector2 P,float T)>();  // ↳ Punkte des Handlaufs mit ihrem Winkel.
                for(int k=0;k<=n;k++){float t=a0+(a1-a0)*k/n;points.Add((SpiralRim(kind,t,.06f),t));if(k<n){float t1=a0+(a1-a0)*(k+1)/n;foreach(var c in SpiralCorners(kind,t,t1,.06f))points.Add((c,a0+(a1-a0)*(k+.5f)/n));}}  // ↳ Rand an jeder Stufe und an den Ecken dazwischen.
                for(int i=0;i+1<points.Count;i++)Hand(points[i].P,points[i+1].P,Lift(points[i].T),Lift(points[i+1].T),top);  // ↳ Handlauf in Abschnitten.
                for(int k=0;k<n;k++){float t=a0+(a1-a0)*(k+.5f)/n;var p=SpiralRim(kind,t,.06f);if(Lift(t)<=top)Rail(At(p,Top(k)),At(p,Lift(t)),.025f);}  // ↳ Ein Stab je Stufe.
            }else{  // ↳ Geländer an den offenen Seiten der Läufe und Podeste.
                foreach(var r in StairRuns(kind)){  // ↳ Jede Stufenzelle.
                    var c=new Vector2(r.Cell.U+.5f,r.Cell.V+.5f);var d=new Vector2(r.In.U,r.In.V);var entry=c-d*.5f;  // ↳ Mitte, Laufrichtung und Eintrittskante.
                    float start=r.First==0?0:Top(r.First-1),end=Top(r.First+r.Count-1);bool landing=r.In!=r.Out;  // ↳ Höhe vor und nach der Zelle.
                    float Height(Vector2 p)=>landing?end:start+(end-start)*Math.Clamp((p-entry).Dot(d),0,1);  // ↳ Höhe der Stufenkante unter einem Punkt.
                    float Tread(Vector2 p)=>landing?end:Top(r.First+Math.Clamp((int)((p-entry).Dot(d)*r.Count),0,r.Count-1));  // ↳ Trittfläche unter einem Punkt.
                    foreach(var side in sides){  // ↳ Jede Kante der Zelle.
                        if(side==(-r.In.U,-r.In.V)||side==r.Out)continue;  // ↳ Über Eintritts- und Austrittskante läuft der Weg.
                        var next=(U:r.Cell.U+side.U,V:r.Cell.V+side.V);bool wall=Walled(r.Cell,next,homeLevel);var (a,b)=Edge(r.Cell,side);var shift=-new Vector2(side.U,side.V)*(wall?.12f:.04f);a+=shift;b+=shift;  // ↳ An einer Wand ein Wandhandlauf mit Abstand, sonst am Rand.
                        float top=!wall&&Rim(r.Cell,next)?cap:float.MaxValue;  // ↳ Unter der Brüstung oben endet das Geländer am Boden darüber.
                        Hand(a,b,Height(a)+StairHand,Height(b)+StairHand,top);  // ↳ Handlauf parallel zu den Stufen.
                        if(!wall)Balusters(a,b,p=>(Tread(p),Height(p)+StairHand),top);  // ↳ Offene Seite mit Stäben.
                        if(!wall&&r.First==0)Rail(At(a.Lerp(b,(a-entry).Dot(d)<.5f?0:1),0),At(a.Lerp(b,(a-entry).Dot(d)<.5f?0:1),StairHand+.05f),.07f);  // ↳ Antrittspfosten am Fuß des Geländers.
                    }  // ↳ Ende der Kanten.
                    if(landing&&!solid)foreach(var q in new Vector2[]{new(-.4f,-.4f),new(.4f,-.4f),new(.4f,.4f),new(-.4f,.4f)})Rail(At(c+q,0),At(c+q,end-.24f),.07f);  // ↳ Vier Stützen unter dem Podest.
                }  // ↳ Ende der Stufenzellen.
            }  // ↳ Ende der Geländer.
            if(!gallery)return;  // ↳ Die Brüstung oben nur, wenn das Geschoss darüber zu sehen ist.
            float y=HouseCatalog.Storey+StairHand;var last=kind.Path[^1];  // ↳ Höhe der Brüstung und letzte Stufenzelle.
            for(int v=0;v<kind.Depth;v++)for(int u=0;u<kind.Width;u++)foreach(var side in sides){  // ↳ Jede Kante der Fläche.
                var next=(U:u+side.U,V:v+side.V);  // ↳ Zelle hinter der Kante.
                if(!Rim((u,v),next)||(u,v)==last&&next==kind.Exit)continue;  // ↳ Nur am Rand der Öffnung ohne Wand oben, am Austritt bleibt sie offen.
                var (a,b)=Edge((u,v),side);var shift=-new Vector2(side.U,side.V)*.04f;a+=shift;b+=shift;  // ↳ Knapp innerhalb der Öffnung.
                Rail(At(a,y),At(b,y));Balusters(a,b,p=>(HouseCatalog.Storey+.02f,y));  // ↳ Handlauf und Stäbe auf dem Boden oben.
            }  // ↳ Ende der Brüstung.
        }  // ↳ Ende von HomeStair

        // Dach aus dem Höhenfeld des Kerns (HouseRoof, BP-021.33). Rasterpunkte und Feldmitten liegen auf dessen Viertelmeterraster,
        // die Höhen sind also dieselben wie im Voranschlag und im Regenschatten. Jedes Halbmeterfeld folgt mit seiner Diagonale der
        // wahren Mitte, so entstehen Grate, Kehlen, Knicke der Mansarde und der Bogen ohne Sonderfälle. Das Flachdach liegt eben.
        void HomeRoof(){  // ↳ Dachfläche, Untersicht und Stirnbrett.
            var cells=homePlan.CellsOn(homePlan.TopLevel);if(cells.Count==0)return;  // ↳ Ohne Raum kein Dach, es liegt auf dem obersten Geschoss mit Räumen.
            var roof=homePlan.RoofModel;var (shell,colour)=Roofing(homePlan.RoofMaterial);  // ↳ Höhenfeld, Deckung und Farbton nach Wahl.
            if(roof.Form.Flat){  // ↳ Flachdach hinter der Attika.
                float y=roof.Base+HouseRoof.EaveHeight;Vector2 U(float x,float z)=>shell==Coat.Asphalt?new(x/3,z/3):new(x*.8f,z*.8f);  // ↳ Höhe über dem Boden des obersten Geschosses und Maßstab der Oberfläche in Hofmetern.
                foreach(var c in cells){var a=HomeLocal(c.X,c.Z)+Y*y;HomeSheet(shell,colour,Y,a,a+X,a+X+Z,a+Z,U(c.X,c.Z),U(c.X+1,c.Z),U(c.X+1,c.Z+1),U(c.X,c.Z+1));}  // ↳ Ein Meter Deckung je Wohnmeter.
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
    internal void ShowHomeDraft(HousePlan? plan,HouseView mode,int cut=HouseCatalog.MaxStoreys-1){  // ↳ Tauscht das Entwurfsmodell nur bei geändertem Entwurf, Ansicht oder Schnitt.
        string key=plan==null?"":plan.Signature+"@"+mode+"@"+Architecture.HomeCut(plan,mode,cut);  // ↳ Gleicher Entwurf, gleiche Ansicht und gleiches Geschoss, kein Neuaufbau.
        if(key==homeDraftKey)return;  // ↳ Nichts geändert.
        homeDraftKey=key;homeDraft?.QueueFree();homeDraft=null;  // ↳ Altes Entwurfsmodell entfernen.
        if(valley.OwnHouse is {} built&&view.TryGetValue(built.Id,out var shown))shown.model.Visible=plan==null;  // ↳ Das gebaute Haus weicht dem Entwurf.
        if(plan==null||plan.WallKeys.Count==0)return;  // ↳ Ohne Wände gibt es nichts zu zeigen.
        homeDraft=Architecture.OwnHome(plan,mode,true,cut);homeDraft.Position=OnGround(Architecture.HomeCentre(plan));AddChild(homeDraft);  // ↳ Entwurf bis zum gewählten Geschoss an seiner Stelle im Hof.
    }  // ↳ Ende von ShowHomeDraft

    MeshInstance3D? cutHome;  // ↳ Modell des gebauten Hauses, für das cutView gilt.
    HouseView cutView=HouseView.Full;int cutLevel=HouseCatalog.MaxStoreys-1;  // ↳ Gezeigte Hülle und Schnittgeschoss dieses Modells, ein neu gebautes Modell trägt das Dach.
    internal bool HomeRoofLifted=>cutView==HouseView.Open&&cutHome!=null&&cutHome==HomeModel;  // ↳ Für Proben: Decke und Dach sind gerade abgehoben.
    internal int HomeShownLevel=>HomeRoofLifted?cutLevel:-1;  // ↳ Für Proben: oberstes gezeigtes Geschoss bei abgehobenem Dach, sonst −1.
    // Steht die Hofperson im Haus, zeigt das Modell ihr Geschoss offen und blendet die Geschosse darüber aus (BP-021.31).
    // Auf der Treppe wechselt die Ansicht kurz vor dem oberen Boden. Die Möbel folgen demselben Schnitt.
    void HomeCutaway(Valley v){  // ↳ Hebt Decke und Dach ab, solange die Hofperson im Haus steht und die Kamera von außen blickt.
        if(v.OwnHouse is not {House:{} plan} built||!view.TryGetValue(built.Id,out var shown)||shown.model is not MeshInstance3D home)return;  // ↳ Ohne gebautes Eigenheim nichts zu tun.
        if(home!=cutHome){cutHome=home;cutView=HouseView.Full;cutLevel=HouseCatalog.MaxStoreys-1;}  // ↳ Nach einem Umbau zeigt das neue Modell zuerst das Dach.
        int floor=Person.Stairway(v,v.Player)?.Level??0;  // ↳ Geschoss der Hofperson, oben nur während einer Tätigkeit dort.
        var want=!Ego&&(floor>0||plan.Inside(v.Player.At))?HouseView.Open:HouseView.Full;int level=want==HouseView.Open?floor:HouseCatalog.MaxStoreys-1;  // ↳ Von außen in ihr Geschoss sehen, aus den Augen der Hofperson mit Decke.
        if(want==cutView&&level==cutLevel)return;  // ↳ Nur beim Betreten, Verlassen und Wechsel des Geschosses tauschen.
        Uncover(built.Id);  // ↳ Ausgeblendete Flächen vor dem Tausch zurücksetzen, solange die alten Netze noch hängen.
        cutView=want;cutLevel=level;home.Mesh=Architecture.HomeMesh(plan,want,level).Mesh;  // ↳ Hülle aus dem Vorrat.
        if(home.GetNodeOrNull<MeshInstance3D>("Einrichtung") is {} inside)inside.Mesh=Architecture.Furnishing(plan,want,level);  // ↳ Möbel über dem Schnitt verschwinden mit ihrem Geschoss.
    }  // ↳ Ende von HomeCutaway
}  // ↳ Ende der Entwurfsanzeige.
