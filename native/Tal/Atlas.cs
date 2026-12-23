using Godot;  // ↳ Importiert Godot
using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Hud  // ↳ Definiert die Klasse Hud
{  // ↳ Beginn von Hud
    internal Rect2 MarketBadge {get;private set;}  // ↳ Das Ziel auf der Minikarte verwendet dieselben Bildschirmkoordinaten wie der Kartensprung.
    Rect2 atlas;  // ↳ Legt atlas vom Typ Rect2 an
    int atlasLevel=2;  // ↳ Initialisiert atlasLevel mit 1
    static readonly float[] UnitsPerMap=[124,78,46,29,18];  // ↳ Initialisiert UnitsPerMap mit [124,78,46,29,18]
    bool ZoomAtlas(InputEventMouseButton m){  // ↳ Definiert ZoomAtlas mit Rückgabetyp bool
        if(!atlas.HasPoint(m.Position)||InPanel&&panelRect.HasPoint(m.Position)||Explaining||App.Panel!=""&&!InPanel)return false;  // ↳ Liefert false, falls !atlas.HasPoint(m.Position…
        atlasLevel=Math.Clamp(atlasLevel+(m.ButtonIndex==MouseButton.WheelUp?1:-1),0,UnitsPerMap.Length-1);  // ↳ Setzt atlasLevel auf den begrenzten Wert aus (atlasLevel+(m.ButtonIndex==MouseButton…
        QueueRedraw();return true;  // ↳ Ruft QueueRedraw auf
    }  // ↳ Ende von ZoomAtlas
    // Kompass und Kamerataste stehen in jedem Bild: Texte nur bei neuem Wert, Dreiecke in einem festen Puffer.
    Action? openCamera;  // ↳ Legt openCamera vom Typ Action? an
    ((Key,int,int),string?) cameraTip;  // ↳ Hinweis zur Kamera, neu gebildet bei anderer Taste, Blickrichtung oder Neigung.
    static readonly Dictionary<string,string> Compass=new(){["N"]="Norden",["NO"]="Nordosten",["O"]="Osten",["SO"]="Südosten",  // ↳ Himmelsrichtungen ausgeschrieben.
        ["S"]="Süden",["SW"]="Südwesten",["W"]="Westen",["NW"]="Nordwesten"};  // ↳ Dieselben acht Abschnitte wie beim Wind.
    // Der Hinweis erklärt die beiden Zahlen neben dem Kompass: Blickrichtung im Uhrzeigersinn ab Norden und Neigung nach unten (BP-105.06).
    internal static string CameraTip(Key key,int heading,int tilt)=>  // ↳ Liefert den Hinweis zur Kamera am Kompass.
        $"Blickrichtung {heading:000}° nach {Compass[Wind.Compass(heading)]}, Neigung {tilt}° nach unten. Drehen, Neigung und Verfolgerkamera.   {KeyName(key)}";  // ↳ Erklärt „032° / 33°“ in Worten, die Taste wie in der Tastenübersicht (BP-105.07).
    ((int,int),string?) bearingText;  // ↳ Legt bearingText vom Typ ((int,int),string?) an
    readonly Vector2[] three=new Vector2[3];  // ↳ Initialisiert three mit new Vector2[3]
    Vector2[] Three(Vector2 a,Vector2 b,Vector2 c){three[0]=a;three[1]=b;three[2]=c;return three;}  // ↳ Definiert Three mit Rückgabetyp Vector2[]
    void Mini(){  // ↳ Definiert die Aktion Mini
        const int x=1400,y=640,sideLength=162;  // ↳ Legt x, y, sideLength vom Typ int an
        Card(x,y,186,242,Pine,21);  // ↳ Ruft Card auf
        openCamera??=()=>App.StartMenu("camera");  // ↳ Setzt openCamera nur dann auf ()=>App.StartMenu("camera"), wenn der Wert fehlt
        var key=App.Shortcut("camera");  // ↳ Initialisiert key mit App.Shortcut("camera")
        var cameraHint=Held(ref cameraTip,(key,View.Heading,View.Tilt),static k=>CameraTip(k.Item1,k.Item2,k.Item3));  // ↳ Bildet den Hinweis nur bei neuem Wert.
        ActionFace(new(x+9,y+6,168,41),"Kamera",openCamera,flat:true,tip:cameraHint);  // ↳ Ruft ActionFace auf
        var origin=new Vector2(1443,666);  // ↳ Initialisiert origin mit ein neues Objekt vom Typ Vector2
        DrawArc(origin,17,0,Mathf.Tau,38,Milk,1.35f,true);  // ↳ Ruft DrawArc auf
        var tip=Vector2.Up.Rotated(-Mathf.DegToRad(View.Heading));  // ↳ Initialisiert tip mit Vector2.Up.Rotated(-Mathf.DegToRad(View…
        var wing=tip.Orthogonal()*4.6f;  // ↳ Initialisiert wing mit tip.Orthogonal()*4.6f
        DrawColoredPolygon(Three(origin+tip*13,origin+wing,origin-wing),Ochre);  // ↳ Ruft DrawColoredPolygon auf
        DrawColoredPolygon(Three(origin-tip*11,origin+wing,origin-wing),Milk);  // ↳ Ruft DrawColoredPolygon auf
        T(Held<(int,int)>(ref bearingText,(View.Heading,View.Tilt),v=>$"{v.Item1:000}°  /  {v.Item2}°"),1468,666,106,20,Milk,true,true);  // ↳ Ruft T auf

        var r=new Rect2(x+12,y+51,sideLength,177);  // ↳ Initialisiert r mit ein neues Objekt vom Typ Rect2
        atlas=ScreenRect(r);  // ↳ Setzt atlas auf ScreenRect(r)
        var limits=r.Grow(-2);  // ↳ Initialisiert limits mit r.Grow(-2)
        float span=UnitsPerMap[atlasLevel],scale=sideLength/span;  // ↳ Legt span, scale vom Typ float an
        var centre=new Vector2(View.Look.X,View.Look.Z);  // ↳ Initialisiert centre mit ein neues Objekt vom Typ Vector2
        if(atlasLevel>0&&Math.Max(MathF.Abs(centre.X),MathF.Abs(centre.Y))<=12)centre=Vector2.Zero;  // ↳ Setzt centre auf Vector2.Zero, falls atlasLevel>0&&Math.Max(MathF.Abs(centre…
        var hall=V.Hall;  // ↳ Alle Kartensymbole folgen derselben Ortsdrehung und demselben Versatz wie die 3D-Welt.
        if(atlasLevel==0){  // ↳ Die äußerste Stufe umfasst auch Halle und Wohnviertel.
            var low=hall.World(-36,Math.Min(-36-hall.Shift,hall.LimitZ));  // ↳ Die alte Region reicht in jeder Richtung bis zur 36-Meter-Grenze.
            var high=hall.World(72,53);  // ↳ Das Viertel reicht über die alte Dorfgrenze hinaus.
            centre=new((low.X+high.X+1)*.5f,(low.Z+high.Z+1)*.5f);  // ↳ Mitten der äußeren Zellen mitteln.
            span=MathF.Max(span,Math.Max(Math.Abs(high.X-low.X),Math.Abs(high.Z-low.Z))+9);scale=sideLength/span;  // ↳ Auch ein längeres Außenlager passt in die Übersicht.
        }  // ↳ Ende der festen Gesamtkarte.
        Vector2 P(double u,double v)=>r.GetCenter()+(new Vector2((float)u,(float)v)-centre)*scale;  // ↳ Definiert die lokale Funktion P
        void Fill(Rect2 box,Color tint){  // ↳ Definiert die lokale Funktion Fill
            if(limits.Intersects(box))DrawRect(limits.Intersection(box),tint);  // ↳ Ruft DrawRect auf, falls limits.Intersects(box)
        }  // ↳ Ende von Fill
        void MarkTree(Vector2 at,float radius,int id){  // ↳ Definiert die lokale Funktion MarkTree
            if(!limits.Grow(-radius*1.3f).HasPoint(at))return;  // ↳ Beendet den Aufruf, falls !limits.Grow(-radius*1.3f).HasPoint(at)
            Color leaf=F.Season switch{0=>new("8da550"),2=>new("ae7d37"),3=>new("939781"),_=>new("79913b")};  // ↳ Initialisiert leaf mit den passenden Fall für F.Season
            DrawCircle(at+new Vector2(.64f,1.05f),radius*.88f,new("364a21"),true,-1,true);  // ↳ Ruft DrawCircle auf
            DrawCircle(at,radius*.79f,leaf.Darkened(.22f),true,-1,true);  // ↳ Ruft DrawCircle auf
            for(int i=0;i<6;i++){  // ↳ Wiederholt den Schritt, solange i<6
                float angle=i*(Mathf.Tau/6)+id*2.399963f;  // ↳ Initialisiert angle mit i*(Mathf.Tau/6)+id*2.399963f
                var dir=new Vector2(Mathf.Sin(angle),Mathf.Cos(angle));  // ↳ Initialisiert dir mit ein neues Objekt vom Typ Vector2
                float size=.36f+.09f*Mathf.Sin(3.2f*i+id);  // ↳ Initialisiert size mit .36f+.09f*Mathf.Sin(3.2f*i+id)
                var tone=dir.Y<0?leaf.Lightened(.056f):leaf.Darkened(.128f);  // ↳ Initialisiert tone mit je nach dir.Y<0 entweder leaf.Lightened(… oder leaf.Darkened(…
                DrawCircle(at+dir*radius*.63f,size*radius,tone,true,-1,true);  // ↳ Ruft DrawCircle auf
            }  // ↳ Ende von Zählschleife
            DrawCircle(at-new Vector2(.21f,.19f)*radius,radius*.44f,leaf,true,-1,true);  // ↳ Ruft DrawCircle auf
        }  // ↳ Ende von MarkTree
        Box(r.Position.X,r.Position.Y,r.Size.X,r.Size.Y,new("364e37"),10);  // ↳ Ruft Box auf
        foreach(var p in S.Land){  // ↳ Verarbeitet jedes p aus S.Land
            var o=P(p.Key.X*24-12,p.Key.Z*24-12);  // ↳ Initialisiert o mit P(p.Key.X*24-12,p.Key.Z*24-12)
            float extent=24*scale;  // ↳ Initialisiert extent mit 24*scale
            var lot=new Rect2(o,new Vector2(extent,extent));  // ↳ Initialisiert lot mit ein neues Objekt vom Typ Rect2
            if(!limits.Intersects(lot))continue;  // ↳ Wechselt zum nächsten Durchlauf, falls !limits.Intersects(lot)
            Fill(lot.Grow(-.45f),p.Owner switch{0=>new("788a49"),1=>new("846d45"),_=>new("536c39")});  // ↳ Ruft Fill auf
            if(p.Owner==0||App.Overlay=="land"){  // ↳ Führt den Zweig aus, wenn p.Owner==0||App.Overlay=="land"
                for(int i=0;i<4;i++){  // ↳ Wiederholt den Schritt, solange i<4
                    var t=lot.Position+(i==2?Vector2.Right:i==3?Vector2.Down:Vector2.Zero)*(extent-.8f);  // ↳ Initialisiert t mit lot.Position+(i==2?Vector2.Right:i=…
                    Fill(new Rect2(t,i%2==0?new(.8f,extent):new(extent,.8f)),new Color(Milk,.52f));  // ↳ Ruft Fill auf
                }  // ↳ Ende von Zählschleife
            }  // ↳ Ende von Bedingung p.Owner==0||App.Overlay=="land"
        }  // ↳ Ende von Schleife über S.Land
        Rect2 Section(int x0,int z0,int x1,int z1){  // ↳ Gegenüberliegende Eckzellen inklusive ihrer Fläche projizieren.
            var a=hall.World(x0,z0);var b=hall.World(x1,z1);  // ↳ Drehung und Marktstandort nicht in der Karte nachbauen.
            return new(P(Math.Min(a.X,b.X),Math.Min(a.Z,b.Z)),new Vector2(Math.Abs(a.X-b.X)+1,Math.Abs(a.Z-b.Z)+1)*scale);  // ↳ Alle vier Ausrichtungen ergeben ein positives Rechteck.
        }  // ↳ Ende der Kartenprojektion.
        var district=Section(36,Math.Min(-14,hall.LimitZ),72,53);  // ↳ Bei großer Vergrößerung am Hof keine Häuser oder Spaziergänger berechnen.
        if(limits.Intersects(district)){  // ↳ Öffentliche Flächen erscheinen unabhängig von den kaufbaren Parzellen.
            Fill(Section(36,-14,63,13),new("887a5e"));  // ↳ Vorplatz und Warenannahme.
            Fill(Section(36,14,72,53),new("617949"));  // ↳ Wohnviertel am Markt.
            Color street=new("cebe92");  // ↳ Dieselbe Farbe an Anschluss, Fußwegen und Straßen.
            Fill(Section(36,1-hall.Shift,40,2-hall.Shift),street);  // ↳ Vorplatz am tatsächlichen Ende der Dorfstraße.
            Fill(Section(39,Math.Min(1,1-hall.Shift),40,44),street);  // ↳ Verbindung zum Eingang und ins Wohngebiet.
            Fill(Section(40,1,44,2),street);  // ↳ Zwei Türen an der Vorderseite.
            Fill(Section(39,22,71,23),street);Fill(Section(39,42,71,43),street);  // ↳ Die beiden Querstraßen.
            foreach(var home in V.QuarterHomes()){  // ↳ Nur bewohnte Parzellen erhalten ein Dach auf der Karte.
                var h=home.Site;var roof=new Rect2(P(h.At.X,h.At.Z),new Vector2(h.W,h.D)*scale);  // ↳ Die Adresse liefert bereits Weltkoordinaten.
                Fill(roof,Milk);Fill(new(roof.Position,roof.Size*new Vector2(1,.55f)),new("b76b48"));  // ↳ Gleiche Darstellung wie bei den Häusern im Ortskern.
            }  // ↳ Ende der Wohnhäuser.
            Fill(Section(MarketHall.Front,hall.LimitZ,MarketHall.Back,MarketHall.South),new("264b54"));  // ↳ Die Fachmarkthalle ist kein Stand am Dorfplatz.
            Fill(Section(MarketHall.Front,MarketHall.North,MarketHall.Back,MarketHall.South).Grow(-1),new("488185"));  // ↳ Hauptgebäude mit sichtbarer Außenkante.
            Fill(Section(MarketHall.Front,1,MarketHall.Front+1,2),Ochre);  // ↳ Eingangsbereich.
            foreach(var w in V.QuarterWalks()){  // ↳ Nur zeitlich aktive Ausflüge darstellen.
                var here=P(w.At.X,w.At.Y);  // ↳ Kein zweites Drehen bereits umgerechneter Personen.
                if(limits.Grow(-2).HasPoint(here))DrawCircle(here,1.7f,Ice,true,-1,true);  // ↳ Der Spieler bleibt durch seine größere goldene Marke erkennbar.
            }  // ↳ Ende der Personenanzeige.
        }  // ↳ Ende der öffentlichen Erweiterung.
        foreach(var b in S.Sites){  // ↳ Verarbeitet jedes b aus S.Sites
            var tint=b.Kind switch{  // ↳ Initialisiert tint mit den passenden Fall für b.Kind
                "path"=>new Color("d4c397"),"market"=>new("ac5645"),"pond" or "lake"=>Ice,  // ↳ Für "path" gilt ein neues Objekt vom Typ Color
                "wood" or "apple"=>new("45672e"),"glass"=>new("d2e5bc"),_=>b.Grows?new("664627"):Milk  // ↳ Für "wood" or "apple" gilt eine neue Instanz mit ("45672e")
            };  // ↳ Ende von Schleife über S.Sites
            var corner=b.Angled?P(b.X-b.W*.5,b.Z-b.D*.5):P(b.At.X,b.At.Z);  // ↳ Bei freier Lage bezeichnet die Ankerzelle keine Gebäudeecke.
            var box=new Rect2(corner,new Vector2(b.W,b.D)*scale);  // ↳ Für rechtwinklige Lagen genügt das genaue Rechteck.
            if(!limits.Intersects(b.Skew==0?box:box.Grow(box.Size.Length()*.5f)))continue;  // ↳ Schräg stehende Gebäude können in den Kartenausschnitt hineinragen.
            if(b.Kind is "wood" or "apple"){MarkTree(P(b.X,b.Z),Math.Clamp(scale*(b.Kind=="wood"?2.56f:1.75f),2,13),b.Id);continue;}  // ↳ Führt den Zweig aus, wenn b.Kind is "wood" or "apple"
            if(b.Grows&&F.Find(b.Id) is {} bed){  // ↳ Führt den Zweig aus, wenn b.Grows&&F.Find(b.Id) is {} bed
                if(App.Overlay=="water")tint=V.Game.Wet(bed)?Ice:Warning;  // ↳ Setzt tint auf je nach V.Game.Wet(bed) entweder Ice oder Warning, falls App.Overlay=="water"
                else if(App.Overlay=="ready")tint=bed.Ready?Ochre:Mint;  // ↳ Sonst gilt die Bedingung App.Overlay=="ready"
                else if(bed.Crop.Length>0&&b.Kind!="glass")tint=new("435827");  // ↳ Sonst gilt die Bedingung bed.Crop.Length>0&&b.Kind!="glass"
            }  // ↳ Ende von Bedingung b.Grows&&F.Find(b.Id) is {} bed
            if(b.Angled){  // ↳ Führt den Zweig aus, wenn b.Angled
                if(b.Skew==0){Fill(box,tint);continue;}  // ↳ Bei freier Verschiebung bleibt die Größe des Bauwerks erhalten.
                var shape=b.Shape;  // ↳ Verwendet dieselben Eckpunkte wie die Kollisionsprüfung.
                Vector2 Corner(double x,double z){var point=shape.World(x,z);return P(point.X,point.Z);}  // ↳ Überträgt den gedrehten Grundriss auf die Karte.
                double w=b.Width*.5,d=b.Depth*.5;  // ↳ Halbe Seitenlängen vor der Drehung.
                Vector2[] outline=[Corner(-w,-d),Corner(w,-d),Corner(w,d),Corner(-w,d)];  // ↳ Umlaufende Kontur ohne Meterstufen.
                if(outline.All(point=>limits.HasPoint(point)))DrawColoredPolygon(outline,tint);  // ↳ Sichtbare Grundrisse benötigen keinen Zuschnitt.
                else{  // ↳ Begrenzt die Zeichnung auf den Kartenrand.
                    Vector2[] clip=[limits.Position,new(limits.End.X,limits.Position.Y),limits.End,new(limits.Position.X,limits.End.Y)];  // ↳ Sichtbarer Kartenausschnitt.
                    foreach(var part in Geometry2D.IntersectPolygons(outline,clip))  // ↳ Zeigt nur den sichtbaren Anteil.
                        if(part.Length>=3&&Geometry2D.TriangulatePolygon(part).Length>0)DrawColoredPolygon(part,tint);  // ↳ Lässt reine Randkontakte aus.
                }
                continue;  // ↳ Wechselt zum nächsten Durchlauf
            }  // ↳ Ende von Bedingung b.Angled
            if(b.Kind!="path")Fill(new(box.Position+Vector2.One,box.Size),new("384526"));  // ↳ Ruft Fill auf, falls b.Kind!="path"
            Fill(box,tint);  // ↳ Ruft Fill auf
            if(b.Kind is "house" or "hut" or "coop" or "shed"){  // ↳ Führt den Zweig aus, wenn b.Kind is "house" or "hut" or "coop" or…
                Fill(new(box.Position+new Vector2(0,box.Size.Y*.54f),box.Size*new Vector2(1,.46f)),new("99513a"));  // ↳ Ruft Fill auf
                Fill(new(box.Position+new Vector2(0,box.Size.Y*.53f),new Vector2(box.Size.X,.93f)),new("685034"));  // ↳ Ruft Fill auf
            }else if(b.Grows&&scale>2){  // ↳ Ende von Bedingung b.Kind is "house" or "hut" or…
                for(float dx=2;dx<box.Size.X;dx+=3)Fill(new(box.Position+new Vector2(dx,0),new(.68f,box.Size.Y)),new Color(Milk,.32f));  // ↳ Wiederholt den Schritt, solange dx<box.Size.X
            }  // ↳ Ende von Bedingung b.Grows&&scale>2
        }  // ↳ Ende von Schleife über S.Sites
        foreach(var a in S.People){  // ↳ Verarbeitet jedes a aus S.People
            if(a==V.Helper&&!V.HelperPresent)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls a==V.Helper&&!V.HelperPresent
            var here=P(a.X,a.Z);  // ↳ Initialisiert here mit P(a.X,a.Z)
            var tint=a==V.Player?Ochre:Ice;  // ↳ Initialisiert tint mit je nach a==V.Player entweder Ochre oder Ice
            if(limits.Grow(-4).HasPoint(here))DrawCircle(here,a==V.Player?3.5f:2.1f,tint,true,-1,true);  // ↳ Ruft DrawCircle auf, falls limits.Grow(-4).HasPoint(here)
            if(a.Jobs.FirstOrDefault()?.Tool is not ("deliver" or "load" or "sell" or "return" or "packrun" or "unload" or "handout" or "recall"))continue;  // ↳ Wechselt zum nächsten Durchlauf, falls a.Jobs.FirstOrDefault()?.Tool is not…
            void Segment(Cell next){  // ↳ Definiert die lokale Funktion Segment
                var there=P(next.X+.5,next.Z+.5);  // ↳ Initialisiert there mit P(next.X+.5,next.Z+.5)
                if(limits.HasPoint(there)&&limits.HasPoint(here))DrawLine(here,there,tint,2.1f,true);  // ↳ Ruft DrawLine auf, falls limits.HasPoint(there)&&limits.HasPoint…
                here=there;  // ↳ Setzt here auf there
            }  // ↳ Ende von Segment
            if(a.Next is Cell step)Segment(step);  // ↳ Ruft Segment mit step auf, falls a.Next is Cell step
            foreach(var next in a.Road)Segment(next);  // ↳ Verarbeitet jedes next aus a.Road
            var goal=a.Jobs[0].Goal;  // ↳ Initialisiert goal mit a.Jobs[0].Goal
            var end=P(goal.X+.5,goal.Z+.5);  // ↳ Initialisiert end mit P(goal.X+.5,goal.Z+.5)
            if(limits.Grow(-4).HasPoint(end))DrawArc(end,4,0,Mathf.Tau,16,tint,1.7f,true);  // ↳ Ruft DrawArc auf, falls limits.Grow(-4).HasPoint(end)
        }  // ↳ Ende von Schleife über S.People
        var focus=P(View.Look.X,View.Look.Z);  // ↳ Initialisiert focus mit P(View.Look.X,View.Look.Z)
        float radius=Math.Clamp(View.Distance*.119f*scale,5,16);  // ↳ Initialisiert radius mit den begrenzten Wert aus (View.Distance*.119f*scale,5,16)
        if(limits.Grow(-radius).HasPoint(focus)){  // ↳ Führt den Zweig aus, wenn limits.Grow(-radius).HasPoint(focus)
            DrawArc(focus,radius,0,Mathf.Tau,40,Milk,2.2f,true);  // ↳ Ruft DrawArc auf
            DrawLine(focus,focus+Vector2.Up.Rotated(Mathf.DegToRad(View.Heading))*radius,Ochre,1.7f,true);  // ↳ Ruft DrawLine auf
        }  // ↳ Ende von Bedingung limits.Grow(-radius).HasPoint…
        var entrance=P(hall.Door.X+.5,hall.Door.Z+.5);  // ↳ Die Markierung sitzt am tatsächlichen Eingang, nie am Marktstand im Dorf.
        var safe=limits.Grow(-13);  // ↳ Das Symbol bleibt beim Zoomen vollständig klickbar.
        var direction=entrance-r.GetCenter();  // ↳ Auch ein Ziel außerhalb des Ausschnitts weist in die richtige Richtung.
        float factor=Math.Max(1f,Math.Max(Math.Abs(direction.X)/(safe.Size.X*.5f),Math.Abs(direction.Y)/(safe.Size.Y*.5f)));  // ↳ Den Strahl bis zum sicheren Rand kürzen.
        var badge=r.GetCenter()+direction/factor;  // ↳ Am Rand schneidet die Richtungslinie das Symbol.
        var target=new Rect2(badge-new Vector2(12,12),new Vector2(24,24));  // ↳ Der übrige Kartenausschnitt bleibt frei anklickbar.
        DrawCircle(badge,11,Ochre,true,-1,true);Sign("shop",badge.X,badge.Y,17,Pine);  // ↳ Der Einkaufswagen ist unabhängig von der Farbe lesbar.
        if(factor>1){  // ↳ Ein kleiner Pfeil markiert den Weg aus dem sichtbaren Ausschnitt.
            var d=direction.Normalized();var winglet=d.Orthogonal()*4;  // ↳ Zwei Flanken entlang der Zielrichtung.
            DrawColoredPolygon(Three(badge+d*14,badge+d*9-winglet,badge+d*9+winglet),Ochre);  // ↳ Kein vorgetäuschter Standort am Kartenrand.
        }  // ↳ Ende der Richtungsanzeige.
        Frame(r,Hot(r)?Milk:Edge,10,2);  // ↳ Ruft Frame auf
        MarketBadge=ScreenRect(target);  // ↳ Das Symbol bleibt Teil der einzigen Kartenfläche.
        hits.Add((r,()=>{  // ↳ Ein Klick hat genau ein Ziel, auch mit skalierter Oberfläche.
            if(MarketBadge.HasPoint(hitPoint)){View.ShowShelf(hall.Entrance);return;}  // ↳ Nur die Kamera zum wirklichen Eingang bewegen, in der Ego-Ansicht in Sichtweite nur den Blick (BP-100.09).
            var pos=atlas.HasPoint(hitPoint)?centre+(hitPoint-atlas.GetCenter())*(span/atlas.Size.X):centre;  // ↳ Restliche Karte an der angeklickten Stelle zentrieren.
            View.Show(new(pos.X,0,pos.Y),Math.Min(View.Distance,28),.2f);  // ↳ Springt zum Ort, in der Ego-Ansicht dreht sich der Blick zu einem Ort in Sichtweite (BP-100.09).
        },"Minikarte"));  // ↳ Ende von anonyme Funktion
        hints.Add((atlas,"Minikarte",true,"Klick zum Ort. Mausrad zoomt. Der Einkaufswagen zeigt den Fachmarkt."));  // ↳ Ergänzt (atlas,"Minikarte",true,"Klick… in hints
        hints.Add((MarketBadge,"Fachmarkt auf Karte",true,"Fachmarkt zeigen · Keine Fahrt und kein Kauf."));  // ↳ Die Markthalle bleibt von der Ortsansicht unterscheidbar.
    }  // ↳ Ende von Mini
}  // ↳ Ende von Hud

public partial class Main
{
    IEnumerable<int> MarketMapChecks(){  // ↳ Startet aus dem Dorf mit geschlossenem Bedienfenster.
        var cash=V.F.Money;var here=V.Player.At;  // ↳ Der reine Kamerasprung darf keinen Beschaffungsweg beginnen.
        Must(Ui.Click(Ui.MarketBadge.GetCenter()),"Minikarte am Fachmarktsymbol anklicken");yield return 0;  // ↳ Das Ziel muss auch außerhalb der kleinen Karte erreichbar sein.
        var door=WorldView.Grid(V.Hall.Entrance);  // ↳ Der echte Innenzugang folgt dem Startwert.
        Must(Math.Abs(World.Target.X-door.X)<.001f&&Math.Abs(World.Target.Z-door.Z)<.001f&&!V.Busy&&V.Player.At==here&&V.F.Money==cash,"Karte führt ohne Lauf oder Kauf in den Fachmarkt");  // ↳ Kein Sprung zum Dorfstand.
        GD.Print("OK MARKTKARTE · Eingang auf der Minikarte, Kamera ohne Wegauftrag und ohne Buchung");  // ↳ Trennt den Kartennachweis vom Ladenbesuch.
    }  // ↳ Ende der Kartenprobe.
}
