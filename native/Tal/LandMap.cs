using Godot;  // ↳ Nutzt Flächen, Linien und Farben von Godot.
using Bloom;  // ↳ Nutzt Ergebnisse und Waren des Kerns.
namespace Tal;  // ↳ Ordnet das Fenster dem Tal zu.

// BP-012.01 · Fenster „Landkarte“: die Gegend rings um den Hof in Gebieten zu 72 × 72 m, Norden oben. Links die Karte
// mit Nebel, Zoom über Plus, Minus und das Mausrad, Verschieben über die Pfeile. Rechts Legende und das gewählte Gebiet
// mit Landschaft, Ort, Funden, Gehzeit und „Erkunden“. Das Fenster rechnet nichts selbst: Wissensstand, Namen, Funde,
// Sperrgrund und Start stammen aus Tracts.cs im Spielkern, der Gang ist derselbe Streifzug wie im Fenster „Umland“.
// Einstiege: Kartenmenü der Navigation, Fenster „Umland“, Hofsuche und das Schild am Hofrand während eines Gangs.
// BP-012.02 · Verlassene Orte tragen ein Kistenzeichen, rechts stehen eine von drei Fassungen ihrer Geschichte und die
// Behältnisse. Der Verweis „Fundstücke“ zeigt statt Legende und Gebiet die elf Sammlungen auf zwei Seiten zum Blättern,
// auf der ersten darunter die Ausrüstung, jedes Stück in der Farbe seiner Seltenheit.
// BP-012.03 · Nachbardörfer und die Kleinstadt tragen eine Ladenmarkise, rechts stehen Art, Markttag und „Ins Dorf“. Die
// Dorfansicht mit Läden, Leuten und Handel steht in TownView.cs.
// BP-012.05 · Erkundete Gebiete mit Land zum Kauf tragen ein Fähnchen, die eigene Außenfläche auf goldenem Grund. Rechts
// stehen Nutzung, Größe und Preis, „Zur Fläche“ öffnet die Flächenansicht aus OutfieldView.cs.
public partial class Hud  // ↳ Ergänzt die Bedienung um die Landkarte.
{  // ↳ Beginn von Hud
    // Kantenlängen des Ausschnitts in Gebieten, von nah bis zur ganzen Reichweite von 40 Gebieten in jede Richtung.
    internal static readonly int[] LandSpans=[5,9,15,25,41,81];  // ↳ Ungerade, damit ein Gebiet genau in der Mitte liegt.
    internal int landZoom=1;  // ↳ Stufe in LandSpans, zu Beginn 9 × 9 Gebiete. Bleibt zwischen zwei Besuchen erhalten.
    internal Tract landCentre;  // ↳ Gebiet in der Mitte des Ausschnitts, zu Beginn der Hof.
    internal Tract landPick;  // ↳ Gewähltes Gebiet für die rechte Seite.
    internal Rect2 landArea;  // ↳ Fläche der Karte im Bild, für Mausrad und Probe.
    internal bool landFinds;  // ↳ Rechts die Fundstücke statt Legende und Gebiet (BP-012.02).
    internal int landShelf;  // ↳ Seite der Fundstücke, auf der ersten steht die Ausrüstung.
    internal const float LandX=792,LandW=602;  // ↳ Linker Rand und Breite der rechten Spalte, auch für die Breitenproben.
    static readonly Color Haze=new("33433e"),HazeLight=new("44564f"),Farmland=new("e2c78f"),Townland=new("c98f5e");  // ↳ Nebel in zwei Tönen, Hof und Dorf.

    // Öffnet die Landkarte. Ohne Vorgabe ist das schnellste unerkundete Gebiet am Nebelrand gewählt, der Hof liegt
    // in der Mitte. Liegt die Vorgabe außerhalb dieses Ausschnitts, rückt sie selbst in die Mitte.
    internal void OpenLandMap(Tract? pick=null,bool finds=false){  // ↳ Kartenmenü, Umland, Hofsuche und Schild am Hofrand.
        int span=LandSpans[landZoom];landPick=pick??LandSuggest();landFinds=finds;landTown=landPlot=false;landShelf=0;  // ↳ Ausschnitt, Wahl und rechte Seite ab der ersten Seite der Fundstücke, ohne Dorf- und Flächenansicht.
        landCentre=Math.Max(Math.Abs(landPick.X),Math.Abs(landPick.Z))<=span/2?default:ClampLand(landPick,span);  // ↳ Hof in der Mitte, wenn die Wahl hineinpasst.
        App.Open("karte");  // ↳ Großes Fenster.
    }  // ↳ Ende von OpenLandMap
    // Vorschlag zum Erkunden: das unerkundete erreichbare Gebiet mit dem kürzesten Gang, Ring für Ring vom Hof aus.
    // Ist alles erkundet oder der Rand verbaut, bleibt der Hof gewählt.
    Tract LandSuggest(){  // ↳ Einmal beim Öffnen gerechnet.
        Tract best=default;int fastest=int.MaxValue;  // ↳ Noch kein Kandidat.
        for(int r=1;r<=Countryside.Reach&&fastest==int.MaxValue;r++)  // ↳ Endet mit dem ersten Ring, der einen Kandidaten hat.
            for(int x=-r;x<=r;x++)for(int z=-r;z<=r;z++){  // ↳ Alle Gebiete im Quadrat des Rings.
                var t=new Tract(x,z);  // ↳ Kandidat.
                if(t.Ring!=r||V.Explored(t)||!V.Reachable(t)||V.Gate(t) is not {} gate)continue;  // ↳ Nur der Rand des Rings, unerkundet, erreichbar und mit Ausgang.
                int minutes=V.TractMinutes(t,gate);  // ↳ Hin, dort und zurück, mit Wanderstiefeln kürzer.
                if(minutes<fastest){fastest=minutes;best=t;}  // ↳ Bei Gleichstand bleibt das zuerst gefundene, also das westlichere.
            }  // ↳ Ende der Schleife über den Ring
        return best;  // ↳ Vorschlag oder Hof.
    }  // ↳ Ende von LandSuggest
    // Mitte so begrenzen, dass der Ausschnitt nicht über die Reichweite hinausragt.
    internal static Tract ClampLand(Tract c,int span){int lim=Math.Max(0,Countryside.Reach-span/2);return new(Math.Clamp(c.X,-lim,lim),Math.Clamp(c.Z,-lim,lim));}  // ↳ Bei 81 × 81 Gebieten bleibt der Hof in der Mitte.
    // Gebiet unter einem Punkt der Karte. Spalten laufen nach Osten, Zeilen nach Süden, denn Norden ist oben.
    internal static Tract LandTractAt(Rect2 map,Vector2 p,Tract centre,int span){  // ↳ Für Klick, Zeiger, Mausrad und Probe.
        float cell=map.Size.X/span;  // ↳ Kantenlänge eines Gebiets im Bild.
        int i=Math.Clamp((int)MathF.Floor((p.X-map.Position.X)/cell),0,span-1),j=Math.Clamp((int)MathF.Floor((p.Y-map.Position.Y)/cell),0,span-1);  // ↳ Spalte und Zeile, am Rand begrenzt.
        return new(centre.X-span/2+i,centre.Z-span/2+j);  // ↳ Gebiet in Koordinaten der Landkarte.
    }  // ↳ Ende von LandTractAt
    // Mausrad über der Karte: näher oder weiter, das Gebiet unter dem Zeiger bleibt ungefähr an seinem Platz.
    bool ZoomLand(InputEventMouseButton m){  // ↳ Aufruf aus NavigationEvent.
        if(App.Panel!="karte"||Explaining||!landArea.HasPoint(m.Position))return false;  // ↳ Nur über der offenen Karte.
        int before=LandSpans[landZoom];var at=LandTractAt(landArea,m.Position,landCentre,before);  // ↳ Ausschnitt und Gebiet unter dem Zeiger.
        landZoom=Math.Clamp(landZoom+(m.ButtonIndex==MouseButton.WheelUp?-1:1),0,LandSpans.Length-1);  // ↳ Rad nach vorn zeigt weniger, größere Gebiete.
        int after=LandSpans[landZoom];double f=(double)after/before;  // ↳ Neuer Ausschnitt und Verhältnis.
        landCentre=ClampLand(new(at.X-(int)Math.Round((at.X-landCentre.X)*f),at.Z-(int)Math.Round((at.Z-landCentre.Z)*f)),after);  // ↳ Abstand zur Mitte schrumpft oder wächst mit.
        QueueRedraw();return true;  // ↳ Das Rad bewegt nicht zugleich die Kamera.
    }  // ↳ Ende von ZoomLand
    // „648 m“ oder „1,1 km“ für die Breite des Ausschnitts.
    internal static string LandScale(int span)=>span*Tract.Size<1000?$"{span*Tract.Size} m breit":(span*Tract.Size/1000.0).ToString("0.0",System.Globalization.CultureInfo.GetCultureInfo("de-DE"))+" km breit";  // ↳ Wie die Schlauchlänge.
    // Was die Landschaft in der nächsten Jahreszeit bietet, etwa „Im Sommer: Heidelbeeren“.
    internal static string LandNext(Landform form,int season){  // ↳ Wie ForayNext für die Orte des Umlands.
        int next=(season+1)%4;var names=Countryside.GoodsAt(form,next).Select(g=>g.Name).ToArray();  // ↳ Waren der nächsten Jahreszeit.
        return $"Im {Valley.Content.Seasons[next]}: "+(names.Length==0?"nichts":string.Join(", ",names));  // ↳ Zum Beispiel „Im Winter: Schlehen, Hagebutten“.
    }  // ↳ Ende von LandNext
    // Himmelsrichtung eines Gebiets vom Hof aus, etwa „Nordwesten“. Norden ist −Z.
    internal static string LandBearing(Tract t)=>Compass[Wind.Compass((int)Math.Round((Math.Atan2(t.X,-t.Z)*180/Math.PI+360)%360))];  // ↳ Dieselben acht Richtungen wie Kamera und Wind.
    // Abstand in Worten.
    internal static string LandRing(Tract t)=>t.Ring<=1?"neben dem Hof":$"{t.Ring} Gebiete vom Hof";  // ↳ Auch über Eck gezählt.

    // Ansicht je Gebiet des Ausschnitts mit Farbe, dazu Zahl der erkundeten Gebiete und Orte. Neu gerechnet nur bei
    // neuem Hof, neuem Buch, neuer Erkundung oder anderem Ausschnitt.
    (Valley? World,SurveyBook? Book,int Count,int Relics,Tract Centre,int Span) landKey;  // ↳ Stand der gemerkten Ansicht, mit Fundstücken wegen des Fernglases.
    (TractView View,Color Tint)[] landGrid=[];int landExplored,landSights;  // ↳ Gemerkte Ansicht und Zähler.
    (TractView View,Color Tint)[] LandGrid(int span){  // ↳ Zeile für Zeile von Nordwesten nach Südosten.
        var key=((Valley?)V,S.Survey,S.Survey?.Explored.Count??0,V.RelicCount,landCentre,span);  // ↳ Alles, wovon Nebel und Namen abhängen.
        if(landKey==key)return landGrid;  // ↳ Unverändert.
        landKey=key;var grid=new (TractView,Color)[span*span];int h=span/2;  // ↳ Neue Ansicht.
        for(int k=0;k<grid.Length;k++){  // ↳ Jedes Gebiet des Ausschnitts.
            var view=V.TractInfo(new(landCentre.X-h+k%span,landCentre.Z-h+k/span));  // ↳ Wissensstand aus dem Kern.
            grid[k]=(view,LandTint(view));  // ↳ Mit Farbe.
        }  // ↳ Ende der Schleife über den Ausschnitt
        landExplored=S.Survey?.Explored.Count??0;landSights=V.SightsFound();  // ↳ Für die Zeile unter dem Zoom.
        return landGrid=grid;  // ↳ Gemerkt.
    }  // ↳ Ende von LandGrid
    // Farbe eines Gebiets: Nebel mit leichter Wolkung, Hof und Dorf eigen, Überblicktes blass, Erkundetes voll.
    Color LandTint(TractView v)=>v.Level switch{  // ↳ Je Wissensstand.
        TractLevel.Fog=>Haze.Lerp(HazeLight,Wind.Noise(S.Seed,v.Tract.X,v.Tract.Z,12)*.7f),  // ↳ Fest je Gebiet, kein Flackern.
        TractLevel.Farm=>Farmland,TractLevel.Village=>Townland,  // ↳ Hof und Dorf.
        TractLevel.Seen=>new Color(v.Form!.Color).Lerp(Haze,.5f),  // ↳ Aus der Ferne gesehen.
        _=>new Color(v.Form!.Color)};  // ↳ Erkundet oder Ort des Umlands.

    void LandMap(){  // ↳ Zeichnet das große Fenster.
        Modal(176,100,1248,697,"Umgebung des Hofs    /    Norden oben    /    1 Gebiet = 72 × 72 m","Landkarte");  // ↳ Rahmen, Kopf und Schließen.
        float back=LinkFit("Zum Umland",17);  // ↳ Breite des Verweises mit Pfeil.
        LinkButton(1328-back,135,back,44,"Zum Umland",()=>OpenOutskirts(),size:17,control:"Landkarte Umland",  // ↳ Flach in der Kopfzeile, rechts vor dem Schließen.
            advice:"Talwald, Talbach und Talhang am Wanderweg mit den Funden dieser Jahreszeit.",across:true);  // ↳ ↗ hinüber ins Seitenfenster.
        bool aside=landFinds||landTown||landPlot;string side=aside?"Gewähltes Gebiet":$"Fundstücke {V.RelicCount} / {Relics.Items.Length}";float wide=LinkFit(side,17);  // ↳ Verweis auf die andere rechte Seite.
        LinkButton(1328-back-12-wide,135,wide,44,side,()=>{landFinds=!aside;landTown=landPlot=false;},size:17,control:"Landkarte Fundstücke",  // ↳ Aus Fundstücken, Dorf oder Fläche zurück zum Gebiet, sonst zu den Fundstücken.
            advice:aside?"Zurück zu Landschaft, Ort und Weg des gewählten Gebiets.":$"Gefundene Stücke in {Relics.Collections} Sammlungen und die Ausrüstung für Streifzüge.");  // ↳ Was die andere Seite zeigt.
        int span=LandSpans[landZoom];landCentre=ClampLand(landCentre,span);  // ↳ Ausschnitt in Gebieten, nach dem Herauszoomen innerhalb der Reichweite.
        var grid=LandGrid(span);  // ↳ Ansicht je Gebiet.
        LandCanvas(span,grid);  // ↳ Karte links.
        if(landTown){TownView();return;}  // ↳ Dorfansicht mit Läden und Handel über die ganze rechte Spalte (BP-012.03).
        if(landPlot){OutfieldView();return;}  // ↳ Flächenansicht mit Kauf, Gang und Weg über die ganze rechte Spalte (BP-012.05).
        LandControls(span);  // ↳ Zoom, Verschieben und Zustand rechts oben.
        if(landFinds){LandFinds();return;}  // ↳ Fundstücke statt Legende und Gebiet (BP-012.02).
        LandLegend();  // ↳ Farben und Zeichen.
        LandChoice(V.TractInfo(landPick));  // ↳ Gewähltes Gebiet rechts unten.
    }  // ↳ Ende von LandMap

    // Die Karte: Flächen, Schraffur am Nebelrand, Zeichen, Namen in der nächsten Stufe, Wahl und laufender Gang.
    void LandCanvas(int span,(TractView View,Color Tint)[] grid){  // ↳ 556 × 556 Punkte auf dunkler Karte.
        Card(200,214,568,568,Pine,12);  // ↳ Dunkler Grund mit Rand.
        var map=new Rect2(206,220,556,556);var screen=ScreenRect(map);landArea=screen;  // ↳ Fläche im Fenster und im Bild.
        float cell=map.Size.X/span;bool fine=cell>=13,signs=cell>=22,names=cell>=100;var rumour=CityRumour;  // ↳ Fugen ab 13, Zeichen ab 22, Namen ab 100 Punkten, Gebiet der Stadt aus den Erzählungen.
        Vector2 Corner(int k)=>map.Position+new Vector2(k%span,k/span)*cell;  // ↳ Linke obere Ecke eines Gebiets.
        for(int k=0;k<grid.Length;k++)DrawRect(new Rect2(Corner(k),cell,cell).Grow(fine?-.5f:0),grid[k].Tint);  // ↳ Flächen mit feiner Fuge.
        if(fine)for(int k=0;k<grid.Length;k++)if(grid[k].View.Level==TractLevel.Seen){var c=Corner(k);DrawLine(c+new Vector2(0,cell),c+new Vector2(cell,0),new Color(Haze,.45f),1);}  // ↳ Schräge Linie über Überblicktem, ergibt eine Schraffur.
        if(signs)for(int k=0;k<grid.Length;k++){  // ↳ Zeichen je Gebiet.
            var (v,tint)=grid[k];var c=Corner(k)+new Vector2(cell,cell)*.5f;  // ↳ Mitte des Gebiets.
            float lift=names?-10:0;  // ↳ Mit Namen rückt das Zeichen nach oben.
            if(v.Level is TractLevel.Known or TractLevel.Seen&&V.TownIn(v.Tract) is {} near)TownSign(new(c.X,c.Y+lift),cell*.5f,near.Town,v.Level==TractLevel.Known?1:.55f,  // ↳ Nachbardorf oder Stadt, aus der Ferne blass (BP-012.03).
                v.Level==TractLevel.Known&&V.OpenWish(near,F.Day)!=null);  // ↳ Goldener Punkt bei offenem Wunsch der Woche (BP-012.04).
            else if(v.Level==TractLevel.Fog&&rumour==v.Tract)TownSign(new(c.X,c.Y+lift),cell*.5f,true,.55f);  // ↳ Die Stadt aus den Erzählungen im Dorf.
            switch(v.Level){  // ↳ Hof, Dorf, Ort des Umlands oder entdeckter Ort.
                case TractLevel.Farm:Sign("home",c.X,c.Y+lift,cell*.5f,Ink);break;  // ↳ Haus.
                case TractLevel.Village:Sign("pin",c.X,c.Y+lift,cell*.46f,Ink);break;  // ↳ Ortsmarke.
                case TractLevel.Outskirts:if(V.PlaceIn(v.Tract) is {} place)Icon(place.Key,c.X,c.Y+lift,cell*.62f);break;  // ↳ Wald, Bach oder Hang.
                case TractLevel.Known when v.Sight!=null:LandSight(c+new Vector2(cell*.3f,-cell*.3f),Math.Clamp(cell*.12f,3,9));break;  // ↳ Raute oben rechts.
                case TractLevel.Known when v.Site!=null:LandRelic(c+new Vector2(cell*.3f,-cell*.3f),Math.Clamp(cell*.12f,3,9),V.RelicOpen(v.Tract)>0);break;  // ↳ Kiste oben rechts, golden mit offenen Behältnissen.
                case TractLevel.Known when V.OutfieldIn(v.Tract)!=null:PlotSign(new(c.X,c.Y+lift),cell*.42f,V.PlotAt(v.Tract)!=null);break;  // ↳ Fähnchen in der Mitte, auf goldenem Grund im eigenen Besitz (BP-012.05).
            }  // ↳ Ende von switch
            if(!names)continue;  // ↳ Namen nur in der nächsten Stufe.
            string label=v.Level==TractLevel.Outskirts&&V.PlaceIn(v.Tract) is {} spot?spot.Short:v.Level==TractLevel.Known&&V.TownIn(v.Tract) is {} named?named.Name:v.Name;  // ↳ Kurzname der Orte des Umlands, Name des Nachbarorts.
            if(label!=""&&SkyWidth(label,13)<=cell-10)T(label,c.X-cell*.5f+5,c.Y+cell*.5f-17,cell-10,14,Botanical.Luma(tint)>.5f?Ink:Milk,true);  // ↳ Nur ohne Kürzung, Farbe nach Helligkeit.
        }  // ↳ Ende der Zeichen
        int h=span/2;  // ↳ Halber Ausschnitt.
        Rect2? Area(Tract t)=>Math.Abs(t.X-landCentre.X)<=h&&Math.Abs(t.Z-landCentre.Z)<=h?new(map.Position+new Vector2(t.X-landCentre.X+h,t.Z-landCentre.Z+h)*cell,cell,cell):null;  // ↳ Fläche eines Gebiets, null außerhalb.
        if(Foraying is {} job&&(Tract.FromKey(job.K)??Townships.FromKey(job.K)??Outfields.FromKey(job.K)) is {} trip&&Area(trip) is {} going){  // ↳ Laufender Gang in ein Gebiet, einen Nachbarort oder zur eigenen Fläche.
            float pulse=StylePrefs.Still?1:.55f+.45f*MathF.Sin(clock*Botanical.PulseRate);  // ↳ Ruhig bei reduzierter Bewegung.
            DrawRect(going.Grow(-1.5f),new Color(Ochre,pulse),false,3);  // ↳ Goldener Rahmen.
        }  // ↳ Ende des laufenden Gangs
        if(Area(landPick) is {} chosen){DrawRect(chosen.Grow(1),Pine,false,4);DrawRect(chosen,Colors.White,false,2);}  // ↳ Gewähltes Gebiet wie das Feld der Naturkarte.
        hits.Add((map,()=>{landPick=LandTractAt(screen,GetLocalMousePosition(),landCentre,span);landFinds=landTown=landPlot=false;},"Landkarte Gebiet"));  // ↳ Klick wählt das Gebiet und zeigt es rechts, auch aus Fundstücken, Dorf- und Flächenansicht.
        if(Hot(map))valueAtPointer=LandHover(V.TractInfo(LandTractAt(screen,GetLocalMousePosition(),landCentre,span)));  // ↳ Name oder Wissensstand am Zeiger.
    }  // ↳ Ende von LandCanvas
    // Raute für einen entdeckten Ort, golden mit dunklem Rand.
    void LandSight(Vector2 c,float r){  // ↳ Auf Karte und in der Legende.
        DrawColoredPolygon([c+new Vector2(0,-r-1.5f),c+new Vector2(r+1.5f,0),c+new Vector2(0,r+1.5f),c+new Vector2(-r-1.5f,0)],Pine);  // ↳ Rand.
        DrawColoredPolygon([c+new Vector2(0,-r),c+new Vector2(r,0),c+new Vector2(0,r),c+new Vector2(-r,0)],Ochre);  // ↳ Fläche.
    }  // ↳ Ende von LandSight
    // Kiste für einen verlassenen Ort: golden, solange ein Behältnis offen ist, danach grau (BP-012.02).
    void LandRelic(Vector2 c,float r,bool open){  // ↳ Auf Karte, in der Legende und rechts beim Gebiet.
        var body=new Rect2(c.X-r-1.5f,c.Y-r*.75f-1.5f,2*r+3,1.5f*r+3);  // ↳ Breiter als hoch, mit Rand.
        DrawRect(body,Pine);DrawRect(body.Grow(-1.5f),open?Ochre:Sub);  // ↳ Rand und Fläche.
        DrawLine(new(c.X-r,c.Y-r*.2f),new(c.X+r,c.Y-r*.2f),Pine,Math.Max(1,r*.25f));  // ↳ Deckel.
    }  // ↳ Ende von LandRelic
    // Zeile am Zeiger über der Karte.
    string LandHover(TractView v)=>TownHover(v)??PlotHover(v)??v.Level switch{  // ↳ Nachbarort, Außenfläche oder je Wissensstand.
        TractLevel.Fog=>$"Im Nebel   ·   {LandRing(v.Tract)}",  // ↳ Nur der Abstand.
        TractLevel.Seen=>$"Unerkundet   ·   aus der Ferne {v.Form!.Name}",  // ↳ Landschaft ohne Namen.
        TractLevel.Known=>$"{v.Name}   ·   {v.Form!.Name}"+(v.Sight!=null?$"   ·   {v.Mark}":v.Site!=null?$"   ·   {Relics.SiteName(S.Seed,v.Tract,v.Site)}":""),  // ↳ Flurname, Landschaft und Ort oder verlassener Ort.
        _=>v.Name};  // ↳ Hof, Dorf oder Ort des Umlands.

    // Rechts oben: Zoom mit Maßstab, Zählung, laufender Gang und das Steuerkreuz.
    void LandControls(int span){  // ↳ Über der Legende.
        void Move(int dx,int dz){int step=Math.Max(1,span/3);landCentre=ClampLand(new(landCentre.X+dx*step,landCentre.Z+dz*step),span);}  // ↳ Ein Drittel des Ausschnitts je Klick.
        string? Edge(int dx,int dz)=>ClampLand(new(landCentre.X+dx,landCentre.Z+dz),span)==landCentre?"Weiter reicht die Karte in diese Richtung nicht.":null;  // ↳ Grund am Zeiger, solange die Richtung am Rand der Reichweite endet.
        Button(LandX,222,40,40,"−",()=>landZoom++,blocked:landZoom<LandSpans.Length-1?null:"Die ganze Reichweite ist schon zu sehen.",size:20,  // ↳ Weiter heraus.
            control:"Landkarte weiter",advice:"Mehr Gebiete zeigen, jedes kleiner. Auch mit dem Mausrad über der Karte.");  // ↳ Erklärung.
        T($"{span} × {span} Gebiete",LandX+52,233,200,17,Ink,false,true);T(LandScale(span),LandX+52,254,200,14,Fade);  // ↳ Ausschnitt und Maßstab.
        Button(LandX+262,222,40,40,"+",()=>landZoom--,blocked:landZoom>0?null:"Näher geht die Karte nicht.",size:20,  // ↳ Näher heran.
            control:"Landkarte näher",advice:"Weniger Gebiete zeigen, jedes größer. Bei 5 × 5 Gebieten stehen die Namen auf der Karte.");  // ↳ Erklärung.
        string count=landExplored==0?"Noch kein Gebiet erkundet":$"{landExplored} {(landExplored==1?"Gebiet":"Gebiete")} erkundet   ·   {landSights} {(landSights==1?"Ort":"Orte")} entdeckt";  // ↳ Fortschritt.
        T(count,LandX,296,458,17,Ink,false,true);  // ↳ Erste Zeile.
        string state=Foraying is {} job&&Tract.FromKey(job.K) is {} trip?(V.Roaming?$"Unterwegs {V.TractThere(trip)}"+(V.ForayBack is {} home?$", zurück gegen {Valley.Clock(Math.Min(home,24*60-1))} Uhr":""):"Unterwegs zum Hofrand"):  // ↳ Laufender Gang.
            Foraying is {} deal&&Townships.FromKey(deal.K)!=null?(V.Roaming?$"Unterwegs nach {V.ForayName(deal.K)}"+(V.ForayBack is {} back?$", zurück gegen {Valley.Clock(Math.Min(back,24*60-1))} Uhr":""):"Unterwegs zum Hofrand"):  // ↳ Handelsgang in einen Nachbarort (BP-012.03).
            Foraying is {} outing&&Outfields.FromKey(outing.K) is {} field&&V.OutfieldIn(field) is {} plot?(V.Roaming?PlotTrip(plot,true,458):"Unterwegs zum Hofrand"):  // ↳ Gang zur eigenen Fläche, zur Not nur mit der Nutzung (BP-012.05).
            "Ein Gang je Gebiet und Tag. Weiter draußen dauert er länger.";  // ↳ Regel in einem Satz.
        T(state,LandX,322,458,15,Fade);  // ↳ Zweite Zeile.
        float cx=LandX+LandW-86;  // ↳ Linke Kante der mittleren Spalte des Kreuzes.
        PageButton(cx,222,40,40,"↑",()=>Move(0,-1),blocked:Edge(0,-1),control:"Landkarte Norden",advice:"Ausschnitt nach Norden verschieben.");  // ↳ Norden ist oben. Wie die Zoomtasten blättert das Kreuz und ist am Rand nur matt (BP-105.02).
        PageButton(cx-46,268,40,40,"←",()=>Move(-1,0),blocked:Edge(-1,0),control:"Landkarte Westen",advice:"Ausschnitt nach Westen verschieben.");  // ↳ Links.
        PageButton(cx,268,40,40,"Hof",()=>landCentre=default,blocked:landCentre==default?"Der Hof liegt schon in der Mitte.":null,size:15,control:"Landkarte Hof",advice:"Den Hof in die Mitte der Karte rücken.");  // ↳ Zurück zur Mitte.
        PageButton(cx+46,268,40,40,"→",()=>Move(1,0),blocked:Edge(1,0),control:"Landkarte Osten",advice:"Ausschnitt nach Osten verschieben.");  // ↳ Rechts.
        PageButton(cx,314,40,40,"↓",()=>Move(0,1),blocked:Edge(0,1),control:"Landkarte Süden",advice:"Ausschnitt nach Süden verschieben.");  // ↳ Unten.
        DrawLine(new(LandX,368),new(LandX+LandW,368),Line,1);  // ↳ Trennt Steuerung und Legende.
    }  // ↳ Ende von LandControls

    // Legende in vier Spalten: acht Landschaften, Hof und Dorf, Unerkundetes, Nebel, entdeckter Ort, Fundstelle, Dorf und
    // Stadt sowie Land zum Kauf und eigene Fläche.
    void LandLegend(){  // ↳ Unter der Steuerung.
        int i=0;  // ↳ Laufende Nummer des Eintrags.
        void Chip(Color c,string name,bool hatch=false,bool sight=false,bool relic=false,bool town=false,bool city=false,bool plot=false,bool own=false){  // ↳ Farbfeld mit Namen.
            float x=LandX+i%4*151,y=384+i/4*20;i++;  // ↳ Zeilenweise in vier Spalten zu 151 Punkten, fünf Reihen zu 20 Punkten.
            if(plot)PlotSign(new(x+8,y),16,own,onPaper:true);  // ↳ Fähnchen statt Farbfeld (BP-012.05), zum Kauf in der Farbe des Namens daneben.
            else if(town||city)TownSign(new(x+8,y),16,city,1,onPaper:true);  // ↳ Markise statt Farbfeld (BP-012.03), in der Farbe des Namens daneben.
            else if(sight)LandSight(new(x+8,y),5);  // ↳ Raute statt Farbfeld.
            else if(relic)LandRelic(new(x+8,y),6,true);  // ↳ Kiste statt Farbfeld (BP-012.02).
            else{DrawRect(new(x,y-8,16,16),c);if(hatch)DrawLine(new(x,y+8),new(x+16,y-8),new Color(Haze,.6f),1);DrawRect(new(x,y-8,16,16),new Color(Ink,.35f),false,1);}  // ↳ Farbfeld mit Rand, Überblicktes schraffiert.
            T(name,x+24,y,124,15,Ink);  // ↳ Name, auch bei großer Schrift ohne Kürzung.
        }  // ↳ Ende von Chip
        foreach(var f in Countryside.Landforms)Chip(new(f.Color),f.Name);  // ↳ Die acht Landschaften in Kernreihenfolge.
        Chip(Farmland,"Hof");  // ↳ Dein Hof.
        Chip(Townland,"Dorf");  // ↳ Das Dorf, sein Name steht auf der Karte und beim Wählen.
        Chip(new Color(Countryside.Landforms[0].Color).Lerp(Haze,.5f),"Unerkundet",true);  // ↳ Blass und schraffiert.
        Chip(Haze,"Nebel");  // ↳ Unbekannt.
        Chip(Ochre,"Entdeckter Ort",sight:true);  // ↳ Raute.
        Chip(Ochre,"Fundstelle",relic:true);  // ↳ Kiste eines verlassenen Orts (BP-012.02).
        Chip(Ink,"Nachbardorf",town:true);Chip(Ochre,"Kleinstadt",city:true);  // ↳ Orte zum Handeln (BP-012.03).
        Chip(Ink,"Land zu kaufen",plot:true);Chip(Ochre,"Eigene Fläche",plot:true,own:true);  // ↳ Außenflächen (BP-012.05).
        DrawLine(new(LandX,480),new(LandX+LandW,480),Line,1);  // ↳ Trennt Legende und Auswahl.
    }  // ↳ Ende von LandLegend

    // Rechts unten: das gewählte Gebiet mit Name, Landschaft, Ort, Funden, Weg und der passenden Handlung.
    void LandChoice(TractView v){  // ↳ Unter der Legende bis zum Fensterrand.
        var t=v.Tract;var place=v.Level==TractLevel.Outskirts?V.PlaceIn(t):null;  // ↳ Gebiet und Ort des Umlands.
        var town=V.TownIn(t);bool heard=town!=null&&(v.Level==TractLevel.Seen||town.Town&&v.Level==TractLevel.Fog);  // ↳ Nachbarort im Gebiet, aus der Ferne gesehen oder als Gerücht.
        if(v.Level==TractLevel.Known&&town!=null){TownChoice(town);return;}  // ↳ Erkundeter Nachbarort mit „Ins Dorf“ (BP-012.03).
        string title=heard?(town!.Town?$"Kleinstadt {town.Name}":"Dächer in der Ferne"):v.Level switch{TractLevel.Fog=>"Im Nebel",TractLevel.Seen=>"Unerkundetes Gebiet",_=>v.Name};  // ↳ Name erst nach dem Erkunden, die Stadt kennt man vom Hörensagen.
        string sub=v.Level switch{  // ↳ Zweite Zeile.
            TractLevel.Farm=>"Mitte der Karte   ·   72 × 72 m",  // ↳ Der Hof.
            TractLevel.Village=>"Dorf mit Fachmarkt und Wohnviertel",  // ↳ Das Dorf.
            TractLevel.Outskirts=>$"Ort des Umlands   ·   {v.Form?.Name}",  // ↳ Talwald, Talbach oder Talhang.
            TractLevel.Known=>$"{v.Form!.Name}   ·   erkundet am Tag {v.Day}   ·   {LandRing(t)}",  // ↳ Landschaft und Tag.
            TractLevel.Seen=>$"Aus der Ferne: {v.Form!.Name}   ·   {LandRing(t)}",  // ↳ Landschaft schon sichtbar.
            _=>$"{LandRing(t)}   ·   im {LandBearing(t)}"};  // ↳ Im Nebel nur Abstand und Richtung.
        string note=v.Level switch{  // ↳ Erklärung in höchstens zwei Zeilen.
            TractLevel.Farm=>"Von hier führen Feldwege in jede Richtung. Ein Gang beginnt am Hofrand, der dem Gebiet am nächsten liegt.",  // ↳ Ausgang.
            TractLevel.Village=>"Das Dorf erreichst du über die Straße. Auf dem Markt verkaufst du, im Fachmarkt kaufst du ein.",  // ↳ Anderer Weg.
            TractLevel.Outskirts=>place?.Note??"",  // ↳ Text des Orts.
            _ when heard&&town!.Town=>$"Im Dorf erzählen sie von {town.Name}: ein großer Markt, der fast alles kauft und gut zahlt. Der Weg ist weit. Erkunde die Gebiete dorthin.",  // ↳ Gerücht von der Stadt (BP-012.03).
            TractLevel.Seen when heard=>"Aus der Ferne siehst du Dächer und einen Kirchturm. Wer dort wohnt und was die Leute kaufen, zeigt der erste Gang.",  // ↳ Ein Dorf in der Ferne.
            TractLevel.Fog=>"Was hier liegt, zeigt sich, wenn du ein Gebiet daneben erkundest. Ein Aussichtspunkt überblickt "+(V.LookoutRange==Countryside.Lookout?"drei":"mit dem Fernglas fünf")+" Gebiete in jede Richtung.",  // ↳ Wie man den Nebel lichtet.
            _=>v.Form!.Note};  // ↳ Landschaft.
        T(title,LandX,504,LandW,24,Ink,false,true);T(sub,LandX,530,LandW,15,Green);Paragraph(note,LandX,554,LandW,Ink,2,15,20);  // ↳ Kopf und Erklärung.
        if(v.Level==TractLevel.Known&&v.Sight is {} sight){  // ↳ Entdeckter Ort im Gebiet.
            LandSight(new(LandX+7,600),5);T(v.Mark,LandX+20,600,LandW-20,17,Ink,false,true);Paragraph(sight.Note,LandX,622,LandW,Fade,2,14,18);  // ↳ Raute, Name und Text.
        }else if(v.Level==TractLevel.Known&&v.Site is {} site){  // ↳ Verlassener Ort im Gebiet (BP-012.02).
            var boxes=V.RelicBoxes(t);int done=boxes.Count(b=>b.Searched);  // ↳ Behältnisse und durchsuchte.
            LandRelic(new(LandX+8,600),6,done<boxes.Count);T(Relics.SiteName(S.Seed,t,site)+"   ·   "+LandBoxes(done,boxes.Count),LandX+22,600,LandW-22,17,Ink,false,true);  // ↳ Kiste, Name und Zustand.
            Paragraph(Relics.SiteStory(S.Seed,t,site),LandX,622,LandW,Fade,2,14,18);  // ↳ Eine der drei Fassungen der Geschichte, fest je Gebiet.
            hints.Add((new(LandX,590,LandW,20),"Fundstelle",true,string.Join("   ·   ",boxes.Select(b=>b.Box+(b.Searched?b.Relic is {} r?$": {r.Name}":": nur Kleinkram":": noch zu")))));  // ↳ Behältnisse mit Inhalt am Zeiger.
        }else if(v.Level==TractLevel.Seen)Paragraph("Flurname, Orte, Funde und Land zum Kauf zeigt der erste Gang. Danach siehst du auch die Gebiete ringsum.",LandX,600,LandW,Fade,2,14,18);  // ↳ Was das Erkunden bringt.
        else if(v.Level==TractLevel.Known&&V.OutfieldIn(t) is {} field)PlotBrief(field);  // ↳ Außenfläche mit Nutzung, Größe und Preis oder Stand (BP-012.05).
        else if(v.Level==TractLevel.Known)T("Kein besonderer Ort in diesem Gebiet",LandX,600,LandW,14,Fade);  // ↳ Ehrlich statt leer.
        if(v.Level is TractLevel.Farm or TractLevel.Village||place!=null){  // ↳ Diese Gebiete erreicht man auf anderen Wegen.
            string link=v.Level==TractLevel.Farm?"Grundstücke":v.Level==TractLevel.Village?"Zum Marktplatz":"Zum Umland";  // ↳ Passender Weg.
            if(place!=null){var quote=RoamQuote(place.Key);var first=Outskirts.At(place.Key,F.Season).FirstOrDefault();if(first!=null)Icon(first.Key,LandX+18,684,36);  // ↳ Funde wie im Fenster Umland.
                T(ForayRange(quote),LandX+44,670,LandW-44,15,quote.Most==0?Rust:Green);T(ForayNext(place.Key,F.Season),LandX+44,692,LandW-44,14,Fade);T($"{place.Minutes} Min. ab dem Wanderweg",LandX+44,714,LandW-44,14,Fade);}  // ↳ Spanne, Ausblick und Dauer.
            LinkButton(LandX,736,LinkFit(link,17),38,link,()=>{if(v.Level==TractLevel.Farm)App.Open("land");else if(v.Level==TractLevel.Village)App.Inspect(V.Market.Id,true);else OpenOutskirts();},size:17,  // ↳ Weg in das zuständige Fenster.
                control:"Landkarte "+link,advice:v.Level==TractLevel.Farm?"Grundstücke ansehen und den Hof erweitern.":v.Level==TractLevel.Village?"Zum Marktplatz springen.":"Streifzug über den Wanderweg im Fenster Umland.",across:true);  // ↳ Nennt das Ziel.
            return;  // ↳ Kein Streifzug von hier.
        }  // ↳ Ende der festen Gebiete
        var plan=RoamQuote(t.Key);var gate=V.Gate(t);  // ↳ Vorschau aus dem Kern und Ausgang am Hofrand.
        if(v.Level==TractLevel.Known&&v.Form is {} form){  // ↳ Funde nur in erkundeten Gebieten.
            var first=Countryside.GoodsAt(form,F.Season).FirstOrDefault();if(first!=null)Icon(first.Key,LandX+18,684,36);  // ↳ Zeichen der Ware dieser Jahreszeit.
            T(ForayRange(plan),LandX+44,670,LandW-44,15,plan.Most==0?Rust:Green);T(LandNext(form,F.Season),LandX+44,692,LandW-44,14,Fade);  // ↳ Spanne und Ausblick.
        }  // ↳ Ende der Funde
        int walk=gate is {} g?V.TractWalk(t,g):0;  // ↳ Weg vom Ausgang in Minuten, mit Wanderstiefeln kürzer.
        if(v.Level!=TractLevel.Fog)T(gate==null?"Kein freier Weg zum Hofrand in dieser Richtung.":$"Im {LandBearing(t)}   ·   {walk} Min. hin, {Countryside.Work} Min. dort, {walk} Min. zurück",LandX,714,LandW,14,Fade);  // ↳ Dauer des Gangs.
        int minutes=gate==null?0:2*walk+Countryside.Work;bool search=v.Level==TractLevel.Known&&V.RelicOpen(t)>0;  // ↳ Wie Countryside.Minutes, dazu offene Behältnisse.
        var land=v.Level==TractLevel.Known?V.OutfieldIn(t):null;float wide=land==null?LandW:(LandW-8)/2;  // ↳ Mit Außenfläche teilen sich Gang und Flächenansicht die Reihe (BP-012.05).
        Button(LandX,736,wide,38,(search?"Hingehen und durchsuchen":v.Level==TractLevel.Known?"Wieder hingehen":"Erkunden")+(minutes>0&&v.Level!=TractLevel.Fog?$"   ·   {minutes} Min.":""),()=>{if(App.Act(V.Foray(plan),true))App.Open("");},  // ↳ Startet genau die gezeigte Vorschau und gibt den Blick frei.
            blocked:plan.Ok?null:plan.Problem,primary:plan.Ok,size:17,control:"Gebiet erkunden",  // ↳ Sperrgrund aus dem Kern.
            advice:search?$"Hingehen, sammeln und die offenen Behältnisse durchsuchen. Der Rucksack fasst {V.PackSize} Fundstücke.":  // ↳ Mit Fundstelle.
                v.Level==TractLevel.Known?"Noch einmal hingehen und sammeln, was die Jahreszeit bietet.":"Hingehen und das Gebiet aufdecken. Danach siehst du die Gebiete ringsum.");  // ↳ Was der Gang bringt.
        if(land!=null)Button(LandX+wide+8,736,wide,38,"Zur Fläche",()=>ShowOutfield(t),size:17,control:"Zur Fläche",  // ↳ Wechselt zur Flächenansicht.
            advice:V.PlotAt(t)!=null?"Ertrag, Weg und Gang zur eigenen Fläche ansehen.":"Preis, Ertrag und Verkäufer der Fläche ansehen und sie kaufen.");  // ↳ Was die Ansicht bietet.
    }  // ↳ Ende von LandChoice

    // Zustand der Behältnisse in Worten, etwa „1 von 3 Behältnissen durchsucht“.
    internal static string LandBoxes(int done,int all)=>done==0?(all==1?"1 Behältnis":$"{all} Behältnisse"):done>=all?"durchsucht":$"{done} von {all} Behältnissen durchsucht";  // ↳ Für die Zeile beim Gebiet.
    // Farbe einer Seltenheit: Salbei für gewöhnlich, Blau für selten, Gold für kostbar.
    internal static Color RarityTint(Rarity r)=>r switch{Rarity.Common=>Mint,Rarity.Rare=>Ice,_=>Ochre};  // ↳ Wie Seltenheiten in Spielen üblich.
    // Sammlungen einer Seite der Fundstücke: die erste zeigt fünf und darunter die Ausrüstung, jede weitere bis zu sechs.
    internal static RelicSet[] LandShelf(int page)=>[..Relics.Sets.Where(s=>!s.Gear).Skip(page==0?0:5+(page-1)*6).Take(page==0?5:6)];  // ↳ In Katalogreihenfolge.
    internal static int LandShelves=>1+(Math.Max(0,Relics.Collections-5)+5)/6;  // ↳ Zwei Seiten bei elf Sammlungen.
    // Rechts statt Legende und Gebiet: die Sammlungen in Kacheln zum Blättern, auf der ersten Seite darunter die Ausrüstung
    // mit Wirkung (BP-012.02).
    void LandFinds(){  // ↳ Unter der Steuerung bis zum Fensterrand.
        int pages=LandShelves;landShelf=Math.Clamp(landShelf,0,pages-1);  // ↳ Seite im gültigen Bereich.
        T("Fundstücke",LandX,400,250,24,Ink,false,true);  // ↳ Kopf.
        PageButton(LandX+LandW-347,381,95,38,"Zurück",()=>landShelf--,blocked:landShelf>0?null:"Das ist schon die erste Seite der Sammlungen.",size:16,  // ↳ Vorige Seite.
            control:"Fundstücke zurück",advice:"Die vorige Seite der Sammlungen zeigen.");  // ↳ Name für Probe und Hinweiszeile.
        T($"{landShelf+1} / {pages}",LandX+LandW-248,400,148,17,Ink,true);  // ↳ Seite in der Mitte zwischen den Schaltflächen.
        PageButton(LandX+LandW-95,381,95,38,"Weiter",()=>landShelf++,blocked:landShelf+1<pages?null:"Weitere Sammlungen gibt es nicht.",size:16,  // ↳ Nächste Seite.
            control:"Fundstücke weiter",advice:"Die nächste Seite der Sammlungen zeigen.");  // ↳ Name für Probe und Hinweiszeile.
        T($"{V.RelicCount} von {Relics.Items.Length} gefunden   ·   je Gang {V.PackSize} Stücke   ·   weiter draußen seltenere",LandX,426,LandW,14,Fade);  // ↳ Stand und Regeln in einer Zeile, mit Kraxe vier Stücke.
        float y=452;  // ↳ Erste Sammlung der Seite.
        foreach(var set in LandShelf(landShelf)){  // ↳ Sammlungen dieser Seite in Katalogreihenfolge.
            var own=Relics.In(set).ToArray();int got=own.Count(i=>V.HasRelic(i.Key));  // ↳ Stücke und gefundene.
            T(set.Name,LandX,y,LandW-90,16,Ink,false,true);T($"{got} / {own.Length}",LandX+LandW-90,y,90,15,got==own.Length?Green:Fade,false,false,true);  // ↳ Name und Stand.
            hints.Add((new(LandX,y-10,LandW,20),"Sammlung "+set.Name,true,LandSetTip(set,got,own.Length)));  // ↳ Am Namen: wo die Stücke am ehesten liegen.
            for(int k=0;k<own.Length;k++)LandChip(own[k],LandX+k*101,y+14,95);  // ↳ Bis zu sechs Kacheln in einer Reihe.
            y+=54;  // ↳ Nächste Sammlung.
        }  // ↳ Ende der Sammlungen
        if(landShelf>0)return;  // ↳ Die Ausrüstung steht nur auf der ersten Seite.
        var gear=Relics.Sets.Single(s=>s.Gear);var tools=Relics.In(gear).ToArray();  // ↳ Ausrüstung für Streifzüge.
        T(gear.Name,LandX,y+2,LandW-90,16,Ink,false,true);T($"{tools.Count(i=>V.HasRelic(i.Key))} / {tools.Length}",LandX+LandW-90,y+2,90,15,Fade,false,false,true);  // ↳ Name und Stand.
        for(int k=0;k<tools.Length;k++){  // ↳ Zwei Spalten.
            var r=tools[k];bool got=V.HasRelic(r.Key);float x=LandX+k%2*301,line=y+26+k/2*24;  // ↳ Lage.
            var dot=new Rect2(x,line-7,14,14);if(got)DrawRect(dot,RarityTint(r.Rarity));DrawRect(dot,RarityTint(r.Rarity),false,1.5f);  // ↳ Voll, wenn gefunden.
            T($"{r.Name}   ·   {r.Effect}",x+22,line,279,14,got?Ink:Fade);  // ↳ Name und Wirkung, auch vor dem Fund.
            hints.Add((new(x,line-10,301,20),"Fundstück "+r.Name,true,LandRelicTip(r,got)));  // ↳ Erklärung am Zeiger und in der Hinweiszeile.
        }  // ↳ Ende der Ausrüstung
    }  // ↳ Ende von LandFinds
    // Erklärung einer Sammlung: Stand und die Arten verlassener Orte, an denen ihre Stücke zuerst liegen. So lässt sich eine
    // Sammlung gezielt vervollständigen.
    internal static string LandSetTip(RelicSet set,int got,int all)=>$"{got} von {all} gefunden   ·   am ehesten in: {setHomes[set.Key]}";  // ↳ Für Zeiger, Hinweiszeile und Probe.
    // Orte je Sammlung als Aufzählung mit „und“ vor dem letzten, einmal aus dem Katalog gebildet.
    static readonly Dictionary<string,string> setHomes=Relics.Sets.ToDictionary(set=>set.Key,set=>{  // ↳ Schlüssel der Sammlung zu ihren Orten.
        var homes=Relics.Sites.Where(s=>s.Themes.Contains(set.Key)).Select(s=>s.Name).ToArray();  // ↳ Orte in Katalogreihenfolge.
        return homes.Length<=1?string.Concat(homes):string.Join(", ",homes[..^1])+" und "+homes[^1];});  // ↳ Ein Ort allein oder die Aufzählung.
    // Kachel eines Fundstücks: gefunden mit Farbe und kurzem Namen, sonst nur der Rahmen in der Farbe seiner Seltenheit.
    void LandChip(Relic r,float x,float y,float w){  // ↳ 24 Punkte hoch.
        var box=new Rect2(x,y,w,24);bool got=V.HasRelic(r.Key);var tint=RarityTint(r.Rarity);  // ↳ Fläche, Besitz und Farbe.
        if(got)DrawRect(box,new Color(tint,.55f));DrawRect(box,tint,false,1.5f);  // ↳ Fläche nur nach dem Fund, Rahmen immer.
        T(got?r.Short:"?",x,y+12,w,13,got?Ink:Fade,true);  // ↳ Kurzer Name oder Fragezeichen.
        hints.Add((box,"Fundstück "+r.Name,true,LandRelicTip(r,got)));  // ↳ Erklärung am Zeiger und in der Hinweiszeile.
    }  // ↳ Ende von LandChip
    // Erklärung eines Fundstücks: Name, Seltenheit und Beschreibung, vor dem Fund nur die Seltenheit und bei Ausrüstung die Wirkung.
    internal static string LandRelicTip(Relic r,bool got)=>got?$"{r.Name}   ·   {Relics.RarityName(r.Rarity)}   ·   {r.Note}":  // ↳ Gefunden.
        $"Noch nicht gefunden   ·   {Relics.RarityName(r.Rarity)}"+(r.Effect!=""?$"   ·   {r.Effect}":"")+"   ·   "+r.Rarity switch{  // ↳ Vor dem Fund mit Hinweis, wo suchen.
            Rarity.Common=>"Nahe am Hof am häufigsten.",Rarity.Rare=>"Weiter draußen häufiger.",_=>"Vor allem weit draußen."};  // ↳ Wie Relics.Odds je Ring.
}  // ↳ Ende von Hud
