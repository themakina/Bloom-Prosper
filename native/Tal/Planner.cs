using Godot;  // ↳ Importiert Godot
using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Hud  // ↳ Definiert die Klasse Hud
{  // ↳ Beginn von Hud
    // Grenzen stehen in jedem Bild, auf der Karte dutzendfach. Die Ecken liegen deshalb in festen Puffern.
    readonly Vector3[] corners=new Vector3[4];  // ↳ Initialisiert corners mit new Vector3[4]
    readonly Vector2[] screenCorners=new Vector2[4];  // ↳ Initialisiert screenCorners mit new Vector2[4]
    void Boundary(float x,float z,float w,float d,Color c,float opacity=.14f,float stroke=2,float height=.13f,int edges=15){  // ↳ Definiert die Aktion Boundary
        if(side)strayMarks++;  // ↳ Rechteck auf dem Boden aus einem Seitenfenster: Die Regel „Weltmarke im Fenster“ meldet es.
        var cam=View.Eye;  // ↳ Initialisiert cam mit View.Eye
        var source=corners;var p=screenCorners;  // ↳ Initialisiert source mit corners
        source[0]=new(x,height,z);source[1]=new(x+w,height,z);source[2]=new(x+w,height,z+d);source[3]=new(x,height,z+d);  // ↳ Setzt source[0] auf eine neue Instanz mit (x,height,z)
        for(int i=0;i<4;i++){  // ↳ Wiederholt den Schritt, solange i<4
            if(S.Terrain!=null)source[i]=View.OnGround(source[i]);  // ↳ Setzt source[i] auf View.OnGround(source[i]), falls S.Terrain!=null
            if(cam.IsPositionBehind(source[i]))return;  // ↳ Beendet den Aufruf, falls cam.IsPositionBehind(source[i])
        }  // ↳ Ende von Zählschleife
        for(int i=0;i<4;i++)p[i]=cam.UnprojectPosition(source[i]);  // ↳ Wiederholt den Schritt, solange i<4
        opacity*=StylePrefs.Overlay*.01f;  // ↳ Multipliziert opacity mit StylePrefs.Overlay*.01f
        if(opacity>0){  // ↳ Führt den Zweig aus, wenn opacity>0
            if(Math.Abs((p[1]-p[0]).Cross(p[2]-p[0]))>.01f)DrawColoredPolygon(Three(p[0],p[1],p[2]),new Color(c,opacity));  // ↳ Ruft DrawColoredPolygon auf, falls Math.Abs((p[1]-p[0]).Cross(p[2]-p[0]))>…
            if(Math.Abs((p[2]-p[0]).Cross(p[3]-p[0]))>.01f)DrawColoredPolygon(Three(p[0],p[2],p[3]),new Color(c,opacity));  // ↳ Ruft DrawColoredPolygon auf, falls Math.Abs((p[2]-p[0]).Cross(p[3]-p[0]))>…
        }  // ↳ Ende von Bedingung opacity>0
        for(int i=0;i<4;i++)if((edges&(1<<i))!=0)DrawLine(p[i],p[(i+1)%4],c,stroke,true);  // ↳ Wiederholt den Schritt, solange i<4
    }  // ↳ Ende von Boundary
    internal Dictionary<int,BedSigns>? DrawnBedSigns;  // ↳ Nur während der Spielprobe werden sichtbare Beetbeschriftungen nachgewiesen.
    // Breite eines Schilds in der Hofansicht: mindestens least, sonst so breit wie der Text in 15 Punkten mit Rand, höchstens 560 (BP-105.05).
    int LabelFit(string title,int least)=>Math.Min(560,Math.Max(least,(int)MathF.Ceiling(Body.GetStringSize(title,fontSize:15).X)+12));  // ↳ Für Mark und HandMark.
    // Schilder der Hofansicht im aktuellen Bild, in der Reihenfolge des Zeichnens. Namen sind Namensschilder, das Marktschild
    // und die Marken der Handgriffe, Marken sind Messwerte und Vorschauen, Orte die Schilder Mein Hof, Dorf und Bodenpreis.
    // Ein Namensschild rückt neben frühere Namen, ein Ortsschild weicht allen Schildern (BP-134.04).
    internal enum PlateKind{Mark,Name,Place}  // ↳ Art eines Schilds für das Ausweichen und die Spielprobe.
    readonly List<(Rect2 Box,PlateKind Kind,string Title)> worldPlates=[];  // ↳ Wird zu Beginn jedes Bildes in Marks geleert.
    internal IReadOnlyList<(Rect2 Box,PlateKind Kind,string Title)> WorldPlates=>worldPlates;  // ↳ Schilder des letzten Bildes für die Spielprobe.
    // Index des ersten Schilds, das r berührt: nur Namen oder alle Schilder.
    int PlateHit(Rect2 r,bool names){  // ↳ Schleife statt Abfrage, denn sie läuft für jedes Schild in jedem Bild.
        for(int i=0;i<worldPlates.Count;i++)  // ↳ Jedes frühere Schild.
            if((!names||worldPlates[i].Kind==PlateKind.Name)&&worldPlates[i].Box.Grow(2).Intersects(r))return i;  // ↳ Zwei Punkte Abstand zählen mit.
        return -1;  // ↳ Frei.
    }  // ↳ Ende von Blocked
    // Freie Lage für ein Namensschild: Berührt es einen früheren Namen, rückt es auf derselben Höhe daneben, auf die Seite
    // näher am Anker, am Bildrand auf die andere. Nach sechs Versuchen ohne freien Platz bleibt es wie bisher über dem Anker.
    Rect2 SettlePlate(Rect2 r,float anchor,string title){  // ↳ anchor ist die Bildschirmmitte der Figur oder des Objekts.
        var start=r;  // ↳ Lage direkt über dem Anker.
        for(int round=0;round<6;round++){  // ↳ Höchstens sechs Ausweichschritte.
            int hit=PlateHit(r,true);  // ↳ Erster berührter Name.
            if(hit<0){worldPlates.Add((r,PlateKind.Name,title));return r;}  // ↳ Frei: eintragen und verwenden.
            var q=worldPlates[hit].Box;  // ↳ Das Hindernis.
            float right=q.End.X+4,left=q.Position.X-r.Size.X-4;  // ↳ Rechts oder links daneben mit vier Punkten Abstand.
            bool near=Math.Abs(right+r.Size.X/2-anchor)<=Math.Abs(left+r.Size.X/2-anchor);  // ↳ Rechts liegt näher am Anker.
            float x=near?right:left;  // ↳ Erster Versuch auf der nahen Seite.
            if(x<0||x+r.Size.X>ScreenSize.X)x=near?left:right;  // ↳ Am Bildrand die andere Seite.
            r.Position=new(x,r.Position.Y);  // ↳ Gleiche Höhe, so bleibt die Verbindungslinie unter den Schildern.
        }  // ↳ Ende der Versuche.
        worldPlates.Add((start,PlateKind.Name,title));return start;  // ↳ Ohne freien Platz wie bisher.
    }  // ↳ Ende von Settle
    // Bruchteil der Strecke a→b, der im Rechteck r liegt, als (From,To), leer als (1,0). Schnitt an den vier Kanten.
    static (float From,float To) Crossing(Vector2 a,Vector2 b,Rect2 r){  // ↳ Für die Verbindungslinien der Schilder.
        float t0=0,t1=1;var d=b-a;  // ↳ Ganze Strecke als Ausgang.
        bool Clip(float p,float q){  // ↳ Begrenzt die Strecke an einer Kante, false heißt ganz außen.
            if(p==0)return q>=0;  // ↳ Parallel zur Kante: innen oder außen.
            float t=q/p;  // ↳ Schnittpunkt mit der Kante.
            if(p<0){if(t>t1)return false;if(t>t0)t0=t;}  // ↳ Eintritt in das Rechteck.
            else{if(t<t0)return false;if(t<t1)t1=t;}  // ↳ Austritt aus dem Rechteck.
            return true;  // ↳ Ein Rest liegt innen.
        }  // ↳ Ende von Clip
        return Clip(-d.X,a.X-r.Position.X)&&Clip(d.X,r.End.X-a.X)&&Clip(-d.Y,a.Y-r.Position.Y)&&Clip(d.Y,r.End.Y-a.Y)&&t0<t1?(t0,t1):(1,0);  // ↳ Links, rechts, oben, unten.
    }  // ↳ Ende von Crossing
    readonly List<(float From,float To)> leaderGaps=[];  // ↳ Abschnitte einer Verbindungslinie unter früheren Schildern, je Linie neu.
    // Verbindungslinie vom Anker zur nahen Kante des Schilds, auch wenn es seitlich ausgewichen ist. Wo sie über ein früheres
    // Schild liefe, setzt sie aus, damit keine Linie durch dessen Schrift geht.
    void Leader(Vector2 anchor,Rect2 r,Color c){  // ↳ Über dem Anker zur Unterkante, darunter zur Oberkante.
        var end=new Vector2(Math.Clamp(anchor.X,r.Position.X+8,r.End.X-8),anchor.Y<r.Position.Y?r.Position.Y+1:r.End.Y-1);  // ↳ Senkrecht, solange das Schild über dem Anker steht.
        leaderGaps.Clear();  // ↳ Neue Linie.
        foreach(var (box,_,_) in worldPlates)  // ↳ Jedes Schild dieses Bildes außer dem eigenen.
            if(box!=r&&Crossing(anchor,end,box) is var (from,to)&&from<to)leaderGaps.Add((from,to));  // ↳ Abschnitt unter dem Schild.
        leaderGaps.Sort();  // ↳ Von der Figur zum Schild.
        float at=0;  // ↳ Bisher gezeichnet bis hier.
        foreach(var (from,to) in leaderGaps){  // ↳ Jede Lücke.
            if(from>at)DrawLine(anchor.Lerp(end,at),anchor.Lerp(end,from),c,2);  // ↳ Stück vor der Lücke.
            at=Math.Max(at,to);  // ↳ Hinter der Lücke weiter.
        }  // ↳ Ende der Lücken.
        if(at<1)DrawLine(anchor.Lerp(end,at),end,c,2);  // ↳ Letztes Stück bis zum Schild.
    }  // ↳ Ende von Leader
    // Ortsschilder warten bis zum Ende von Marks und weichen dann allen Schildern dieses Bildes: zuerst unter den Anker,
    // ist auch dort belegt, fehlt das Schild in diesem Bild. Die farbige Grenze der Fläche bleibt (BP-134.04).
    readonly List<(Vector3 Point,string Title,Color Fore,int Width)> placeSigns=[];  // ↳ Feste Liste ohne neuen Speicher je Bild.
    void PlaceMarks(){  // ↳ Zeichnet die gesammelten Ortsschilder.
        foreach(var (point,title,fore,width) in placeSigns){  // ↳ Jedes Ortsschild dieses Bildes.
            var ground=View.OnGround(point);  // ↳ Auf dem Gelände wie jede Marke.
            if(View.Eye.IsPositionBehind(ground))continue;  // ↳ Hinter der Kamera nichts zeichnen.
            var p=View.Eye.UnprojectPosition(ground);  // ↳ Anker im Bild.
            if(p.Y<100*HudZoom+30||p.Y>ScreenSize.Y-124*HudZoom-18||p.X<width/2||p.X>ScreenSize.X-width/2)continue;  // ↳ Dieselben Grenzen wie in Mark.
            var r=new Rect2(p.X-width/2,p.Y-39,width,30);  // ↳ Wie bisher über dem Anker.
            if(PlateHit(r,false)>=0)r.Position=new(r.Position.X,p.Y+9);  // ↳ Belegt: unter den Anker.
            if(PlateHit(r,false)>=0||r.End.Y>ScreenSize.Y-124*HudZoom)continue;  // ↳ Auch dort belegt oder an der Werkzeugleiste: entfällt.
            worldPlates.Add((r,PlateKind.Place,title));  // ↳ Spätere Ortsschilder weichen auch diesem.
            Box(r.Position.X,r.Position.Y,width,30,Pine,9);  // ↳ Dieselbe Platte wie jede Marke.
            T(title,r.Position.X+5,r.Position.Y+15,width-10,15,fore,true);  // ↳ Name oder Preis in der Farbe der Fläche.
            Leader(p,r,Pine);  // ↳ Verbindung zur Flächenmitte.
        }  // ↳ Ende der Ortsschilder.
        placeSigns.Clear();  // ↳ Das nächste Bild sammelt neu.
    }  // ↳ Ende von PlaceMarks
    void Mark(Vector3 point,string title,Color background,Color fore,int width,Tile? bed=null,bool name=false){  // ↳ Bei Bedarf teilen sich Messwert und Beetzeichen denselben Weltpunkt. name trägt das Schild als Namen ein.
        point=View.OnGround(point);  // ↳ Setzt point auf View.OnGround(point)
        if(View.Eye.IsPositionBehind(point))return;  // ↳ Beendet den Aufruf, falls View.Eye.IsPositionBehind(point)
        var p=View.Eye.UnprojectPosition(point);  // ↳ Initialisiert p mit View.Eye.UnprojectPosition(point)
        if(p.Y<100*HudZoom+(bed==null?30:0)||p.Y>ScreenSize.Y-124*HudZoom-18||p.X<width/2||p.X>ScreenSize.X-width/2)return;  // ↳ Schließt Anker hinter der Bedienleiste aus.
        var anchor=p;  // ↳ Die Verbindungslinie soll stets zum echten Beet zeigen.
        if(bed!=null){  // ↳ Erst nach dem Sichttest die tatsächlichen Zustände der freiwilligen Ebene ermitteln.
            bool water=App.Overlay=="water";  // ↳ Die Feuchtekarte trennt Wassermangel und Staunässe, die Reifekarte Ernte und Zucht.
            var signs=V.Signs(bed);  // ↳ Dieselbe Pflanze und Bodenmessung wie im Inspektor, unabhängig von Wetter und Blattbewegung.
            int icons=IconWidth(signs,water);  // ↳ Bei reifer Kreuzung bleiben beide Zeichen nebeneinander sichtbar.
            float scale=Math.Clamp(Math.Max(HudZoom,StylePrefs.Text*.01f),.95f,1.25f);  // ↳ Nimmt Rücksicht auf große Schrift bei gleichbleibendem Platz für den Messwert.
            float height=39+(icons>0?23*scale:0);  // ↳ Ermittelt den vollständigen Platzbedarf von Zahl und Zeichen.
            if(p.Y-height<100*HudZoom)p.Y+=height+9;  // ↳ An der Kopfzeile sitzt die Beschriftung unter dem Anker statt darüber.
            if(icons>0){  // ↳ Ein schlichtes Prozentfeld ohne Befund braucht keine zweite Zeile.
                float top=p.Y-height;  // ↳ Verwendet dieselbe Höhe für beide Ausrichtungen.
                if(top<100*HudZoom)return;  // ↳ Am oberen Rand kein halbes Zeichen über die Statusleiste legen.
                Box(p.X-width/2,top,width,p.Y-24-top,background,9);  // ↳ Ein ruhiger Hintergrund erhält die Konturen auch vor hellem Regen.
                BeginBlock(new(p.X-icons*scale*.5f,top+12*scale),scale);  // ↳ Verankert die Zeichengruppe mittig in Bildpunkten.
                BedIcons(signs,water,0,0,Milk);EndBlock();  // ↳ Nutzt die Formen des Inspektors ohne Trefferfläche oder Animation.
                if(SeedSight!=null)SeedSightTrace(-1,p.X-icons*scale*.5f,top,icons*scale,23*scale);  // ↳ Prüft die Höhe des tatsächlichen Symbolbereichs.
            }  // ↳ Ende der zusätzlichen Zeichenzeile.
            if(DrawnBedSigns!=null)DrawnBedSigns[bed.Id]=water?new(false,false,signs.Dry,signs.Soggy):new(signs.Ready,signs.Cross,false,false);  // ↳ Hält nur die auf dieser Ebene dargestellten Zustände der Probe fest.
        }  // ↳ Ende der freiwilligen Beetbeschriftung.
        Box(p.X-width/2,p.Y-39,width,30,background,9);  // ↳ Der Messwert bleibt auch bei unauffälligem Beet stehen.
        worldPlates.Add((new(p.X-width/2,p.Y-39,width,30),name?PlateKind.Name:PlateKind.Mark,title));  // ↳ Ortsschilder weichen dieser Platte, Namensschilder nur, wenn sie ein Name ist.
        if(SeedSight!=null&&(title.Contains('%')||title=="Reif"))SeedSightTrace(0,p.X-width/2,p.Y-39,width,30);  // ↳ Erfasst genau die gezeichnete Beschriftungsfläche.
        T(title,p.X-width/2+5,p.Y-24,width-10,15,fore,true);  // ↳ Ruft T auf
        DrawLine(anchor+new Vector2(0,p.Y>anchor.Y?10:-10),anchor,background,2);  // ↳ Verbindet das Beet mit der jeweils nahen Kante des Schilds.
    }  // ↳ Ende von Mark
    // Adjacent purchases belong to a single holding. Only draw its outer boundary.
    int FieldEdges(Cell key){  // ↳ Definiert FieldEdges mit Rückgabetyp int
        int edges=15;  // ↳ Initialisiert edges mit 15
        foreach(var lot in S.Land){  // ↳ Verarbeitet jedes lot aus S.Land
            if(lot.Owner!=0)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls lot.Owner!=0
            if(lot.Key==key.Offset(0,-1))edges&=~1;  // ↳ Aktualisiert edges über &= mit ~1, falls lot.Key==key.Offset(0,-1)
            if(lot.Key==key.Offset(1,0))edges&=~2;  // ↳ Aktualisiert edges über &= mit ~2, falls lot.Key==key.Offset(1,0)
            if(lot.Key==key.Offset(0,1))edges&=~4;  // ↳ Aktualisiert edges über &= mit ~4, falls lot.Key==key.Offset(0,1)
            if(lot.Key==key.Offset(-1,0))edges&=~8;  // ↳ Aktualisiert edges über &= mit ~8, falls lot.Key==key.Offset(-1,0)
        }  // ↳ Ende von Schleife über S.Land
        return edges;  // ↳ Liefert edges
    }  // ↳ Ende von FieldEdges
    void Marks(){  // ↳ Definiert die Aktion Marks
        DrawnBedSigns?.Clear();  // ↳ Ein Ebenenwechsel darf für die Spielprobe keine alten Einträge vortäuschen.
        SeedSight?.Clear();  // ↳ Zählt ausschließlich die Zeichen des aktuellen Bildes.
        worldPlates.Clear();placeSigns.Clear();  // ↳ Jedes Bild ordnet seine Schilder neu (BP-134.04).
        bool land=App.Panel=="land";  // ↳ Initialisiert land mit App.Panel=="land"
        SeedMarkers();  // ↳ Ruft SeedMarkers auf
        ParcelMarkers(land);  // ↳ Grenzen sofort, Ortsschilder gesammelt.
        if(land){PlaceMarks();return;}  // ↳ Beim Landkauf stehen nur Grenzen und Ortsschilder in der Welt.
        if(App.Tool=="terrain")Topography();  // ↳ Ruft Topography auf, falls App.Tool=="terrain"
        if(App.Tool==Main.HouseTool)HouseMarks();  // ↳ Raster, Zug und Ziel des Hausbaus.
        FarmMarkers();  // ↳ Ruft FarmMarkers auf
        IrrigationMarkers();  // ↳ Ruft IrrigationMarkers auf
        PlacementMarkers();  // ↳ Ruft PlacementMarkers auf
        PlanMarks();  // ↳ Ruft PlanMarks auf
        TrailMark();  // ↳ Wegweiser ins Umland über dem Wanderweg (BP-093.01).
        PersonMarkers();  // ↳ Ruft PersonMarkers auf
        PlaceMarks();  // ↳ Ortsschilder nach allen Namen und Marken, damit sie ihnen ausweichen.
        if(FenceDraft!=null)FenceMarks();  // ↳ Die Zaunvorschau liegt in der Welt hinter der Bedienfläche.
        if(App.PointSeedsActive)PointSeedMarks();  // ↳ Zeichnet die auswählbaren Nummern über den Feldbeschriftungen.
    }  // ↳ Ende von Marks

    void SeedMarkers(){  // ↳ Definiert die Aktion SeedMarkers
        if(App.PointSeedsActive)return;  // ↳ Die Punktsaat wird erst nach den Messwerten auf das Feld gezeichnet.
        if(PlanningSeed)return;  // ↳ Der Saatplan markiert seine eigene Fläche und bietet keinen Direktauftrag im Hof an.
        if(App.Tool=="sow" && App.Hover is Cell plantCell && V.At(plantCell) is {Grows:true,Owner:0} target && F.Find(target.Id) is {Crop:""} bed){  // ↳ Die Vorschau folgt der berührten Nutzfläche.
            var pattern=Planting.For(Valley.Content.Goods[App.Crop],App.Density).On(bed.SquareMetres);  // ↳ Verwendet dieselbe Fläche wie der Auftrag.
            bool enough=V.FreeSeed(App.Crop)>=pattern.Portions&&(!V.BankCrop(App.Crop)||V.SeedPlan(App.Crop,App.Density,bed.SquareMetres).Ok);  // ↳ Auch bei Zuchtlinien und gekauften Sorten muss ein einzelner Saatposten reichen.
            Outline(target,enough?Mint:Coral,.22f,3.8f);  // ↳ Ruft Outline auf
            var roots=target.Form?.Roots(pattern.Plants);  // ↳ Initialisiert roots mit target.Form?.Roots(pattern.Plants)
            for(int k=0;k<pattern.Plants;k++){  // ↳ Wiederholt den Schritt, solange k<pattern.Plants
                int i=k%pattern.Across,j=k/pattern.Across;  // ↳ Legt i, j vom Typ int an
                var offset=roots!=null?new Vector3(roots[k].X-(float)target.X,0,roots[k].Y-(float)target.Z):  // ↳ Initialisiert offset mit je nach roots!=null entweder new Vector3(roots… oder new Vector3((i+…
                    new Vector3((i+.5f-pattern.Across*.5f)*1.77f/pattern.Across,0,(j+.5f-pattern.Rows*.5f)*1.76f/pattern.Rows);  // ↳ Ergänzt den Wert für offset
                var point=View.OnGround(WorldView.Locate(target)+offset.Rotated(Vector3.Up,-Mathf.DegToRad(target.Degrees)))+Vector3.Up*(target.Kind=="glass"?.50f:Architecture.BedLift(target)+.24f);  // ↳ Initialisiert point mit View.OnGround(WorldView.Locate(target)…
                if(View.Eye.IsPositionBehind(point))continue;  // ↳ Wechselt zum nächsten Durchlauf, falls View.Eye.IsPositionBehind(point)
                var screen=View.Eye.UnprojectPosition(point);  // ↳ Initialisiert screen mit View.Eye.UnprojectPosition(point)
                DrawCircle(screen,5,Pine);  // ↳ Ruft DrawCircle auf
                if(enough)DrawCircle(screen,3,Ochre);  // ↳ Ruft DrawCircle auf, falls enough
                else DrawLine(screen-new Vector2(3,0),screen+new Vector2(3,0),Coral,2);  // ↳ Führt den Alternativzweig aus
            }  // ↳ Ende von Zählschleife
            if(densityView)return;  // ↳ Der Vergleich nennt die Plätze und den Verbrauch bereits neben der Fläche.
            Mark(WorldView.Locate(target)+Vector3.Up*(target.Raised?Architecture.FieldLift+1.1f:1.1f),enough?$"{Many(pattern.Plants,"Platz","Plätze")} · {pattern.Portions} × Saat":"Saatgut fehlt",Pine,enough?Ochre:Coral,178);  // ↳ Marke über dem Beet mit Plätzen in passender Einzahl, sonst der fehlende Saatgut-Hinweis (BP-105.06).
        }  // ↳ Ende von Bedingung App.Tool=="sow" && App.Hover is…
    }  // ↳ Ende von SeedMarkers

    static readonly Color Unowned=new("c2c2bf");  // ↳ Initialisiert Unowned mit eine neue Instanz mit ("c2c2bf")
    readonly Dictionary<decimal,string> priceTags=[];  // ↳ Initialisiert priceTags mit []
    string PriceTag(decimal price){  // ↳ Definiert PriceTag mit Rückgabetyp string
        if(priceTags.TryGetValue(price,out var tag))return tag;  // ↳ Liefert tag, falls priceTags.TryGetValue(price,out var tag)
        if(priceTags.Count>128)priceTags.Clear();  // ↳ Leert priceTags, falls priceTags.Count>128
        return priceTags[price]=Euro.Show(price);  // ↳ Liefert priceTags[price]=Euro.Show(price)
    }  // ↳ Ende von PriceTag
    void ParcelMarkers(bool land){  // ↳ Definiert die Aktion ParcelMarkers
        if(land||App.Tool is "build" or "hoe" or "terrain"||View.Distance>= MapZoom){  // ↳ Führt den Zweig aus, wenn land||App.Tool is "build" or "hoe" or…
            foreach(var p in S.Land){  // ↳ Verarbeitet jedes p aus S.Land
                if(!(land||p.Owner==0||View.Distance>=MapZoom))continue;  // ↳ Wechselt zum nächsten Durchlauf, falls !(land||p.Owner==0||View.Distance>…
                int x=p.Key.X*24,z=p.Key.Z*24;  // ↳ Legt x, z vom Typ int an
                var color=p.Owner==0?Ochre:p.Owner==1?Ice:V.Adjacent(p)?Mint:Unowned;  // ↳ Initialisiert color mit je nach p.Owner==0 entweder Ochre oder p.Owner==1?Ice:V…
                bool pick=land&&App.PlotKey==p.Key&&p.Owner==-1;  // ↳ Initialisiert pick mit land&&App.PlotKey==p.Key&&p.Owner==-1
                Boundary(x-12,z-12,24,24,color,land?(pick?.28f:.115f):0,pick?4:1.75f,edges:p.Owner==0?FieldEdges(p.Key):15);  // ↳ Ruft Boundary auf
                if((land||View.Distance>=MapZoom)&&(p.Owner!=0||p.Key==default)&&(land||p.Owner!=1))  // ↳ Außerhalb des Landkaufs nennt das Marktschild das Dorf, ein zweites Schild entfällt.
                    placeSigns.Add((new(x,.1f,z),p.Owner==0?"Mein Hof":p.Owner==1?S.Village:PriceTag(V.LandPrice(p)),color,126));  // ↳ Ortsschild für PlaceMarks, das anderen Schildern ausweicht.
            }  // ↳ Ende von Schleife über S.Land
        }  // ↳ Ende von Bedingung land||App.Tool is "build" or…
    }  // ↳ Ende von ParcelMarkers

    void FarmMarkers(){  // ↳ Definiert die Aktion FarmMarkers
        if(View.Distance<54&&App.Panel is "" or "info"){  // ↳ Führt den Zweig aus, wenn View.Distance<54&&App.Panel is "" or…
            foreach(var f in S.Flocks.Where(f=>f.Birds.Count>0||f.Eggs.Count>0)){  // ↳ Verarbeitet jedes f aus S.Flocks.Where(f=>f.Birds.Count>0||f.Eggs…
                bool hungry=f.Need>f.Feed||f.Need>f.Water;  // ↳ Initialisiert hungry mit f.Need>f.Feed||f.Need>f.Water
                if(hungry)HandMark(V.By(f.Id)!,3.1f,"Versorgung offen","",Coral,149);  // ↳ Ruft HandMark auf, falls hungry
                else if(f.Eggs.Count>0)HandMark(V.By(f.Id)!,3.1f,$"{f.Eggs.Count} im Nest","hen_collect",Ochre,105);  // ↳ Sonst gilt die Bedingung f.Eggs.Count>0
                else if(f.Brood>0)Mark(WorldView.Locate(V.By(f.Id)!)+Vector3.Up*3.1f,"Brut läuft",Pine,Ochre,105);  // ↳ Sonst gilt die Bedingung f.Brood>0
            }  // ↳ Ende von Schleife über S.Flocks.Where(f=>f.Birds…
            foreach(var w in S.Workshops.Where(w=>w.Ready.Count>0))  // ↳ Verarbeitet jedes w aus S.Workshops.Where(w=>w.Ready.Count>0)
                HandMark(V.By(w.Id)!,4.3f,$"{w.Ready.Count} abholbereit","jar",Ochre,134);  // ↳ Ruft HandMark auf
        }  // ↳ Ende von Bedingung View.Distance<54&&App.Panel is…
        foreach(var tree in S.Trees.Where(t=>t.Fruit>0))HandMark(V.By(tree.Id)!,AppleMark,$"{tree.Fruit} {Valley.FruitOf(V.By(tree.Id)!.Cultivar).Plural}","pick",Ochre,88);  // ↳ Verarbeitet jedes tree aus S.Trees.Where(t=>t.Fruit>0)
        if(App.Panel=="zones")foreach(var id in App.GroupIds){  // ↳ Führt den Zweig aus, wenn App.Panel=="zones"
            if(V.By(id) is {} marked)Outline(marked,Ochre,.26f,3.8f);  // ↳ Ruft Outline auf, falls V.By(id) is {} marked
        }  // ↳ Ende von Schleife über App.GroupIds
        if(!Designing&&App.Target is {} s){  // ↳ Die Grundrissmarkierung würde bei der Nahansicht quer durch die Holzschalung laufen.
            if(s.Kind=="terrace"&&s.ChairColours.InStore(App.TerracePart))return;  // ↳ Bei Lagerwahl keine scheinbare Weltposition markieren.
            if(s.Kind=="terrace"&&ChairFinish.Piece(App.TerracePart))s=V.FurnitureLocation(s,App.TerracePart);  // ↳ Für freie Einzelstücke den wirklichen Standort statt des entfernten Tisches markieren.
            if(s.Solid&&s.Entrance&&Site.Rotatable(s.Kind))Boundary(s.Door.X,s.Door.Z,1,1,Ochre,.22f,2);  // ↳ Am Sockel gibt es keinen Eingang, am Stuhl bleibt der Zugang sichtbar.
            else Outline(s,Ochre,.06f,2);  // ↳ Führt den Alternativzweig aus
        }  // ↳ Ende von Bedingung App.Target is {} s
    }  // ↳ Ende von FarmMarkers

    void IrrigationMarkers(){  // ↳ Definiert die Aktion IrrigationMarkers
        PumpView=null;  // ↳ Eine alte Prognose darf weder nach einem Hofwechsel noch im nächsten Bild weitergelten.
        if(App.Overlay is "trial" or "salt"&&App.Tool=="look")FieldMarks();  // ↳ Ruft FieldMarks auf, falls App.Overlay is "trial" or "salt"&&App…
        else if(App.Overlay is "water" or "ready"||App.Tool is "water" or "harvest"){  // ↳ Sonst gilt die Bedingung App.Overlay is "water" or "ready"||App…
            bool wet=App.Overlay=="water"||App.Tool=="water";  // ↳ Initialisiert wet mit App.Overlay=="water"||App.Tool=="water"
            foreach(var b in S.Sites.Where(q=>q.Grows)){  // ↳ Verarbeitet jedes b aus S.Sites.Where(q=>q.Grows)
                var bed=F.Find(b.Id)!;  // ↳ Initialisiert bed mit F.Find(b.Id)!
                // The tool reads the actual target. The map layer remains
                    // available for a comparison of the entire holding.
                    bool local=App.Overlay==""&&App.Tool=="water"&&!App.Drawing;  // ↳ Initialisiert local mit App.Overlay==""&&App.Tool=="water"&&!App…
                    if(local&&(App.Hover is not Cell focus||V.At(focus)?.Id!=b.Id))continue;  // ↳ Wechselt zum nächsten Durchlauf, falls local&&(App.Hover is not Cell focus||V…
                    float ratio=bed.Crop==""?0:(float)bed.Age/Valley.Content.Goods[bed.Crop].Days;  // ↳ Initialisiert ratio mit je nach bed.Crop=="" entweder 0 oder (float)bed…
                var color=wet?bed.Crop==""?(bed.Soil.Moisture>0?Ice:Milk):V.Game.Wet(bed)?Ice:Coral:bed.Ready?Ochre:Mint;  // ↳ Initialisiert color mit je nach wet entweder bed.Crop==""?(bed… oder bed.Ready?Ochre:M…
                Outline(b,color,local?.035f:.19f,1.8f);  // ↳ Ruft Outline auf
                if(App.PointSeedsActive&&App.PointSeedBed==b.Id)continue;  // ↳ Lässt die Kartenebene bestehen, hält aber das gewählte Beet für die Saatnummern frei.
                if(View.Distance<33){  // ↳ Zeigt die anderen Werte weiterhin in der Nahansicht.
                    decimal dose=App.Tool=="water"&&b.Owner==0&&!InvalidAmount("water.litres")  // ↳ Initialisiert dose mit je nach App.Tool=="water"&&b… entweder S.Water.Preview… oder 0
                        ?S.Water.Preview(bed,App.IrrigationLitres==null?App.IrrigationGoal:null,App.IrrigationLitres).Given:0;  // ↳ Ergänzt den Wert für dose
                    string caption=wet?V.Game.Moisture(bed)+" %":bed.Ready?"Reif":$"{ratio*100:0} %";  // ↳ Initialisiert caption mit je nach wet entweder V.Game.Moisture… oder bed.Ready?"Reif":…
                    if(dose>0)caption+="  +"+Litres(dose);  // ↳ Ergänzt caption um " +"+Litres(dose), falls dose>0
                    bool compare=App.Tool=="look"&&App.Overlay is "water" or "ready";  // ↳ Die Werkzeuge behalten ihre bisherigen Angaben zu Menge und Ziel.
                    var anchor=compare?LivingAir.BloomCentre(b):WorldView.Locate(b);  // ↳ Nutzt bei einer ausgesparten Beetmitte den bewährten Anker der Blüten.
                    float lift=compare&&b.Kind=="glass"?2.45f:(b.Raised?Architecture.FieldLift:0)+.75f;  // ↳ Hebt die Kartenanzeige über Hochbeet oder Glas.
                    Mark(anchor+Vector3.Up*lift,caption,Pine,color,dose>0?101:compare?68:59,compare?bed:null);  // ↳ Prozentwerte und Werkzeugvorschau bleiben getrennt von der optionalen Einordnung.
                }  // ↳ Ende von Bedingung View.Distance<33
            }  // ↳ Ende von Schleife über S.Sites.Where(q=>q.Grows)
        }  // ↳ Ende von Bedingung App.Overlay is "water" or…
        if(App.Tool=="build"&&App.Plan=="pump"||App.Target?.Kind=="pump"){  // ↳ Führt den Zweig aus, wenn App.Tool=="build"&&App.Plan=="pump"||App…
            var centre=App.Target?.Kind=="pump"?App.Target:(App.Anchor??App.Hover) is Cell h?App.Proposed(h):null;  // ↳ Initialisiert centre mit je nach App.Target?.Kind=="pump" entweder App.Target oder (App.Anchor??App…
            if(centre!=null){  // ↳ Führt den Zweig aus, wenn centre!=null
                var plan=V.Pump is {} pump&&(centre.Id==pump.Id||App.Moving==pump.Id)?App.Station??V.CurrentStation():null;  // ↳ Eine noch nicht gebaute Station hat keinen Speicheranschluss.
                int radius=Valley.BaseReach;  // ↳ Die Bauvorschau zeigt die Grundreichweite.
                if(plan!=null){  // ↳ Im Programm zählt der Entwurf, beim Betrachten die gespeicherte Einstellung.
                    if(App.Panel=="station"||plan.BatterySite!=0||App.Moving==plan.Site)PumpView=V.Estimate(plan);  // ↳ Vermeidet eine zweite Verteilungsrechnung im Seitenfenster.
                    radius=PumpView is {Ok:true} forecast?forecast.EffectiveRadius:Math.Min(plan.Radius,Valley.BaseReach);  // ↳ Zeigt bei fehlender Reserve nur die wirksame Reichweite.
                }  // ↳ Ende der Reichweitenwahl.
                var pts=Enumerable.Range(0,49).Select(i=>WorldView.Locate(centre)+Vector3.Up*.25f+Vector3.Right.Rotated(Vector3.Up,i*Mathf.Tau/48)*radius).Select(View.OnGround).ToArray();  // ↳ Zeichnet den Abendradius um den tatsächlichen Standort.
                if(pts.All(p=>!View.Eye.IsPositionBehind(p)))DrawPolyline(pts.Select(p=>View.Eye.UnprojectPosition(p)).ToArray(),Ice,2,true);  // ↳ Ruft DrawPolyline auf, falls pts.All(p=>!View.Eye.IsPositionBehind(p)…
            }  // ↳ Ende von Bedingung centre!=null
        }  // ↳ Ende von Bedingung App.Tool=="build"&&App.Plan=…
    }  // ↳ Ende von IrrigationMarkers

    (Valley? world,Cell first,Cell last,int revision,int ground) lawnKey;  // ↳ Legt lawnKey vom Typ (Valley? world,Cell first,Cell last,int… an
    Cell[] lawn=[];  // ↳ Initialisiert lawn mit []
    void LawnMark(Cell cursor){  // ↳ Definiert die Aktion LawnMark
        if(V.Player.Jobs.Count>0)return;  // ↳ Beendet den Aufruf, falls V.Player.Jobs.Count>0
        var origin=App.Drag??cursor;  // ↳ Initialisiert origin mit App.Drag oder ersatzweise cursor
        var key=(V,origin,cursor,V.Revision,V.GroundRevision);  // ↳ Initialisiert key mit (V,origin,cursor,V.Revision,V…
        if(lawnKey!=key){  // ↳ Führt den Zweig aus, wenn lawnKey!=key
            lawnKey=key;  // ↳ Setzt lawnKey auf key
            lawn=V.Lawn(origin,cursor).ToArray();  // ↳ Setzt lawn auf ein Array aus V.Lawn(origin,cursor)
        }  // ↳ Ende von Bedingung lawnKey!=key
        if(lawn.Length<=192)  // ↳ Führt den Zweig aus, wenn lawn.Length<=192
            foreach(var p in lawn)Boundary(p.X,p.Z,1,1,Mint,.146f,1,.195f);  // ↳ Verarbeitet jedes p aus lawn
        Boundary(Math.Min(origin.X,cursor.X),Math.Min(origin.Z,cursor.Z),  // ↳ Ruft Boundary auf
            Math.Abs(origin.X-cursor.X)+1,Math.Abs(origin.Z-cursor.Z)+1,  // ↳ Übergibt Math.Abs(origin.X-cursor.X)+1
            lawn.Length>0?Mint:Coral,.04f,2.4f,.195f);  // ↳ Übergibt lawn.Length>0?Mint:Coral
        Mark(WorldView.Grid(cursor)+Vector3.Up*.43f,lawn.Length>0?$"Mähen · {lawn.Length} m²":"Kein Schnitt",Pine,Milk,132);  // ↳ Ruft Mark auf
    }  // ↳ Ende von LawnMark

    int traceShown=-1;List<System.Numerics.Vector2[]> traceLoops=[];HashSet<Cell> traceMetres=[];  // ↳ Umriss und Meter der beauftragten runden Mähspur.
    void PlacementMarkers(){  // ↳ Definiert die Aktion PlacementMarkers
        if(lawnKey.world!=null&&App.Tool!="mow"){lawnKey=default;lawn=[];}  // ↳ Führt den Zweig aus, wenn lawnKey.world!=null&&App.Tool!="mow"
        if(App.Drawing&&App.Draft!=null){SketchMarks();if(App.Nodes)DrawPoints();}  // ↳ Führt den Zweig aus, wenn App.Drawing&&App.Draft!=null
        if((App.Anchor!=null||!Covered(GetLocalMousePosition()))&&App.placement is Cell c&&App.Draft==null){  // ↳ Führt den Zweig aus, wenn (App.Anchor!=null||!Covered…
            if(App.Tool=="mow")LawnMark(c);  // ↳ Ruft LawnMark mit c auf, falls App.Tool=="mow"
            else if(App.Tool=="mowbrush")SketchMarks();  // ↳ Sonst gilt die Bedingung App.Tool=="mowbrush"
            else if(App.Tool=="terrain"){}  // ↳ Sonst gilt die Bedingung App.Tool=="terrain"
            else if(App.Tool=="build"){  // ↳ Sonst gilt die Bedingung App.Tool=="build"
                var b=App.Proposed(c);  // ↳ Initialisiert b mit App.Proposed(c)
                if(App.LaneTool){  // ↳ Führt den Zweig aus, wenn App.LaneTool
                    SketchMarks();  // ↳ Ruft SketchMarks auf
                }else{  // ↳ Ende von Bedingung App.LaneTool
                    var status=App.SiteCheck(b);var tint=!status.Ok?Coral:App.GardenMove!=null||F.Money>=V.BuildCost(b,App.Moving)?Mint:Ochre;  // ↳ Beim vorhandenen Stuhl zählt der freie Zugang, ohne Preisprüfung für einen Neubau.
                    if(b.Angled&&!App.FreeLocation&&App.Anchor!=null){  // ↳ Im freien Modus zeichnet nur der exakte Umriss die Baufläche nach.
                        foreach(var cell in b.Cells())Boundary(cell.X,cell.Z,1,1,new Color(tint,.25f),.048f,.7f);  // ↳ Verarbeitet jedes cell aus b.Cells()
                    }  // ↳ Ende von Bedingung b.Angled&&App.Anchor!=null
                    Outline(b,tint,.28f,3.8f);  // ↳ Ruft Outline auf
                    if(b.Kind=="parasol")BrushRing((float)b.X,(float)b.Z,(float)Site.ParasolRadius,.14f);  // ↳ Die weiße Linie zeigt den Dachradius über dem Boden, das farbige Quadrat den Sockel.
                    ShowApproach(b);  // ↳ Ruft ShowApproach mit b auf
                    if(b.Entrance)Boundary(b.Door.X,b.Door.Z,1,1,Ochre,.5f);  // ↳ Ruft Boundary auf, falls b.Entrance
                    if(!status.Ok)Mark(WorldView.Locate(b),status.Message,Pine,Coral,LabelFit(status.Message,334));  // ↳ Das Schild wächst mit dem Sperrgrund, damit er ganz lesbar bleibt (BP-105.05).
                }  // ↳ Ende von Alternativzweig
            }else if(App.Tool=="hoe"){  // ↳ Ende von Bedingung App.Tool=="build"
                SketchMarks();  // ↳ Ruft SketchMarks auf
            }else if(App.Tool=="zones"&&App.Drag is Cell start){  // ↳ Ende von Bedingung App.Tool=="hoe"
                var paint=App.ZoneFootprint(start,c);  // ↳ Initialisiert paint mit App.ZoneFootprint(start,c)
                foreach(var b in S.Sites.Where(b=>b.Grows&&b.Owner==0&&b.Cells().Any(paint.Contains)))  // ↳ Verarbeitet jedes b aus S.Sites.Where(b=>b.Grows&&b.Owner==0&&b…
                    Outline(b,App.GroupIds.Contains(b.Id)?Coral:Mint,.31f,3.8f);  // ↳ Ruft Outline auf
            }else if(App.Drag is Cell a&&App.Tool!="look"){  // ↳ Ende von Bedingung App.Tool=="zones"&&App.Drag is…
                Boundary(Math.Min(a.X,c.X),Math.Min(a.Z,c.Z),Math.Abs(a.X-c.X)+1,Math.Abs(a.Z-c.Z)+1,Mint,.2f);  // ↳ Ruft Boundary auf
            }else if(V.At(c) is {} at&&at.Kind!="path"){  // ↳ Ende von Bedingung App.Drag is Cell a&&App.Tool!…
                Outline(at,White,.08f);  // ↳ Ruft Outline auf
            }  // ↳ Ende von Bedingung V.At(c) is {} at&&at.Kind!…
        }  // ↳ Ende von Bedingung (App.Anchor!=null||!Covered…
        if(App.MowTrace.Pixels.Count>0&&(App.MowTrace.Owner!=V||!V.Player.Jobs.Any(j=>j.Tool=="mow"))){App.MowTrace.Pixels.Clear();traceShown=-1;}  // ↳ Nach der letzten Mahd oder nach dem Laden gilt die gemerkte Spur nicht mehr, der Umriss entsteht beim nächsten Auftrag neu.
        if(App.Tool is "mow" or "mowbrush"&&!View.InCloseUp&&V.Player.Jobs.FirstOrDefault() is {Tool:"mow"} next){  // ↳ Zeigt die laufende Mahd.
            bool traced=App.MowTrace.Pixels.Count>0;  // ↳ Mindestens eine runde Spur wartet noch auf ihre Halte.
            if(traced){  // ↳ Die ganze Spur bleibt bis zum letzten Halt als ein runder Umriss stehen, ohne gerade Schnittkanten der Halte (BP-046.03).
                if(traceShown!=App.MowTrace.Pixels.Count){traceShown=App.MowTrace.Pixels.Count;traceLoops=FieldBrush.Outline(App.MowTrace.Pixels);traceMetres=App.MowTrace.Pixels.Select(FieldBrush.Metre).ToHashSet();}  // ↳ Die Spur wächst nur durch weitere Aufträge, daher genügt ihre Größe als Merkmal für die Neuberechnung.
                foreach(var loop in traceLoops)GroundLoop(loop,Ochre,false);  // ↳ Schmale Linie ohne Schatten, wie bisher zurückhaltend.
            }  // ↳ Ende der runden Spur.
            if(!traced||!Valley.MowingSquares(next).Any(traceMetres.Contains))  // ↳ Rechteck und ältere Spielstände mähen ganze Meter.
                foreach(var p in Valley.MowingSquares(next))Boundary(p.X,p.Z,1,1,Ochre,.07f,1.4f,.12f);  // ↳ Zeigt deren nächsten Halt wie bisher als Meterfelder.
        }  // ↳ Ende der laufenden Mahd.
        if((App.Tool=="hoe"||App.Tool=="look"&&!View.InCloseUp)&&App.Panel is not ("retreat" or "morning" or "route"))  // ↳ Führt den Zweig aus, wenn (App.Tool=="hoe"||App.Tool=…
            foreach(var pending in V.Player.Jobs.Where(j=>j.Tool=="hoe"))  // ↳ Verarbeitet jedes pending aus V.Player.Jobs.Where(j=>j.Tool=="hoe")
                if(pending.Form is {} form)MarkForm(form,Ochre,.18f,1.7f,pending.Raised);  // ↳ Ruft MarkForm auf, falls pending.Form is {} form
                else Boundary(pending.Goal.X,pending.Goal.Z,2,2,Ochre,.18f,1.7f,pending.Raised?Architecture.FieldLift+.13f:.13f);  // ↳ Führt den Alternativzweig aus
    }  // ↳ Ende von PlacementMarkers

    (string Key,string? Text) marketPlate;  // ↳ Text des Marktschilds, neu nur mit neuem Dorfnamen.
    void PersonMarkers(){  // ↳ Definiert die Aktion PersonMarkers
        // Das Marktschild steht fest und kommt zuerst, die Namen der Figuren rücken daneben (BP-134.04).
        if(View.Distance>30)Mark(WorldView.Locate(V.Market)+Vector3.Up*3.5f,Held(ref marketPlate,S.Village,static v=>v+"  ·  Markt"),Pine,Milk,157,name:true);  // ↳ Nennt Dorf und Markt, ab 30 m Abstand.
        if(!View.InCloseUp&&App.Panel is not ("retreat" or "morning" or "route")&&(View.Distance>18||V.Busy)){  // ↳ Führt den Zweig aus, wenn !View.InCloseUp&&App.Panel is not…
            PersonMark(V.Player,S.Name,Pine,Milk,Math.Clamp(48+S.Name.Length*6,76,151));  // ↳ Ruft PersonMark auf
            if(V.Shift)PersonMark(V.Helper,"Mira",Deep,Ochre,68);  // ↳ Ruft PersonMark auf, falls V.Shift
        }  // ↳ Ende von Bedingung !View.InCloseUp&&App.Panel is…
        // Employees work on their own. Their names stay readable at every distance and lead to the staff window.
        if(!View.InCloseUp&&App.Panel is not ("retreat" or "morning" or "route"))  // ↳ Führt den Zweig aus, wenn !View.InCloseUp&&App.Panel is not…
            foreach(var w in V.Crew)  // ↳ Verarbeitet jedes w aus V.Crew
                if(w.OnDuty)CrewMark(w);  // ↳ Ruft CrewMark mit w auf, falls w.OnDuty
        foreach(var resident in V.Buyers){  // ↳ Verarbeitet jedes resident aus V.Buyers
            if(!View.Tracking(resident))continue;  // ↳ Wechselt zum nächsten Durchlauf, falls !View.Tracking(resident)
            PersonMark(resident,resident.Name+"  ·  "+V.Whereabouts(resident),Pine,Milk,206);  // ↳ Ruft PersonMark auf
        }  // ↳ Ende von Schleife über V.Buyers
    }  // ↳ Ende von PersonMarkers
    const int MapZoom=60;  // ↳ Initialisiert MapZoom mit 60
    const int Right=1186,Left=1206,Span=347;  // ↳ Legt Right, Left, Span vom Typ int an
    // Kopfzeile neben der Fensterleiste. Reicht der Platz nicht, entfällt der letzte
    // Zusatz hinter einem Trenner. So endet die Zeile nie mit Auslassungspunkten.
    readonly Dictionary<string,string> heads=[];  // ↳ Initialisiert heads mit []
    string SideHead(string top){  // ↳ Definiert SideHead mit Rückgabetyp string
        if(heads.TryGetValue(top,out var fit))return fit;  // ↳ Liefert fit, falls heads.TryGetValue(top,out var fit)
        if(heads.Count>96)heads.Clear();  // ↳ Leert heads, falls heads.Count>96
        fit=Caps(top);  // ↳ Kopfzeile in Großbuchstaben, ein Einheitenzeichen hinter einer Zahl wie in „4 m²“ bleibt klein.
        while(Body.GetStringSize(fit,fontSize:13).X>179){  // ↳ Wiederholt den Block, solange Body.GetStringSize(fit,fontSize:13).X>179
            int cut=Math.Max(fit.LastIndexOf('/'),fit.LastIndexOf('·'));  // ↳ Initialisiert cut mit den größeren Wert aus (fit.LastIndexOf('/'),fit.LastIndexOf('·')…
            if(cut<=0)break;  // ↳ Verlässt den aktuellen Fall oder die Schleife, falls cut<=0
            fit=fit[..cut].TrimEnd();  // ↳ Setzt fit auf fit[..cut].TrimEnd()
        }  // ↳ Ende von while-Schleife
        return heads[top]=fit;  // ↳ Liefert heads[top]=fit
    }  // ↳ Ende von SideHead
    void Side(string top,string title,int height=541)=>MarkSide(null,top,title,height);  // ↳ Alle bisherigen Seitenfenster behalten ihren vollständigen Titel.
    void MarkSide(Site? site,string top,string title,int height){  // ↳ Nur die Grundansicht eines eigenen Stücks erhält den Zugang zu seinem Kennzeichen.
        if(height>590)PositionPanel(height);  // ↳ Jedes Seitenfenster über der Grundhöhe rückt bei großer Darstellung zusammen und endet über der Werkzeugleiste, etwa Arbeitsplan mit Liefervertrag, Talgeschichte und Sitzplatz.
        Card(Right,116,388,height,Milk);  // ↳ Ruft Card auf
        T(SideHead(top),Left,149,179,15,Green);  // ↳ Ruft T auf
        if(site is {Owner:0})MarkHeading(site,title);  // ↳ Lässt die Bedienelemente rechts oben frei.
        else PanelTitle(title,Left,181,300,29,20,Ink);  // ↳ Fremde Stücke und Fachansichten zeigen nur die Bezeichnung, eine sehr lange in zwei Zeilen.
        Button(1516,127,38,32,"×",()=>{if(App.Panel=="retreat")CancelSeats();else App.Open("");},size:23);  // ↳ Auch das Schließkreuz erhält bei der Sitzplatzberatung den eigenen Bauplatz.
        DrawLine(new(Left,210),new(1554,210),Line,1.5f);  // ↳ Ruft DrawLine auf
    }  // ↳ Ende von Side
    internal string ZoneWarning{get;private set;}="";  // ↳ Zuletzt im Zonenfenster gezeigte Warnung zur Kohlpause, leer ohne Warnung (BP-040.04).
    // Erster Schritt im Zonenfenster, solange weder Beete markiert noch eine gespeicherte Zone gewählt ist (BP-105.05).
    internal const string ZoneLead="Markiere Beete auf der Karte, einzeln per Klick oder mit der gewählten Form. Danach säst, gießt, jätest, düngst und erntest du sie hier gemeinsam.";  // ↳ Ersetzt die gesperrten Aufträge der leeren Auswahl.
    void Zones(){  // ↳ Definiert die Aktion Zones
        var groups=S.Zones;  // ↳ Initialisiert groups mit S.Zones
        int idx=groups.FindIndex(g=>g.Id==App.GroupId);  // ↳ Initialisiert idx mit groups.FindIndex(g=>g.Id==App.GroupId)
        var group=idx<0?null:groups[idx];  // ↳ Initialisiert group mit je nach idx<0 entweder null oder groups[idx]
        bool saved=group!=null&&App.GroupIds.SetEquals(group.Beds)&&App.GroupCrop==group.Crop;  // ↳ Initialisiert saved mit group!=null&&App.GroupIds.SetEquals(group…
        var beds=App.GroupIds.Select(id=>F.Find(id)).OfType<Tile>().ToArray();  // ↳ Initialisiert beds mit ein Array aus App.GroupIds.Select(id=>F.Find(id))…
        // Kohl auf Beeten in laufender Kohlpause: Die Warnung steht schon vor dem Auftrag unter der Saatwahl (BP-040.04).
        ZoneWarning=Valley.PauseWarning(V.PausedBeds(App.GroupIds,App.GroupCrop));  // ↳ Leer, solange keine Saat dieser Auswahl in eine Kohlpause fiele.
        string[] warn=[];int warnSize=15;  // ↳ Zeilen und Grad der Warnung.
        if(ZoneWarning!=""){var flow=Flow(ZoneWarning+".",Span,15);warn=[..flow.Lines];warnSize=flow.Shown;}  // ↳ Gemeinsamer Umbruch in einem Grad, lange Beetlisten laufen in weitere Zeilen. Kopie, weil Rows seinen Puffer beim nächsten Aufruf neu füllt.
        int dy=warn.Length==0?0:warn.Length*20+4;  // ↳ Ohne Warnung bleibt das Fenster wie bisher, mit Warnung rücken Speichern und Aufträge je Zeile 20 Punkte tiefer.
        bool idle=beds.Length==0&&group==null;  // ↳ Neue Zone ohne markierte Beete: Aufträge, Anzeigen, Morgenrunde und Auflösen hätten noch kein Ziel (BP-105.05).
        Side("Mehrfachauswahl    /    "+Bound("zones"),idx<0?"Neue Zone":$"Zone {idx+1} von {groups.Count}",(idle?540:587)+dy);  // ↳ Das Fenster wächst um die Warnung, ohne Auswahl endet es unter „Alle reifen“. Der Kopf nennt die belegte Taste (BP-105.07).
        if(groups.Count>0){  // ↳ Blättern gibt es erst mit gespeicherten Zonen.
            Button(Left,222,86,37,"Vorige",()=>App.SelectGroup(groups[(idx<=0?groups.Count:idx)-1]));  // ↳ Wählt die vorige gespeicherte Zone, von der ersten aus die letzte.
            Button(Left+94,222,94,37,"Nächste",()=>App.SelectGroup(groups[(idx+1)%groups.Count]));  // ↳ Wählt die nächste gespeicherte Zone, nach der letzten wieder die erste.
        }else T("Keine Zone gespeichert",Left,240,188,15,Fade);  // ↳ Statt zweier gesperrter Platten ein ruhiger Satz an ihrem Platz (BP-105.05).
        if(!idle)Button(Left+196,222,151,37,"Neue Zone",()=>App.SelectGroup(null));  // ↳ Beginnt eine neue Auswahl; in der leeren Auswahl ohne Wirkung und deshalb nicht gezeigt.
        Choice("selection",Left,267,Span,["Auswahl   ·   Rechteck","Auswahl   ·   Pinsel","Auswahl   ·   Freihand"],(int)App.ZoneShape,  // ↳ Ruft Choice auf
            i=>{App.ZoneShape=(PlotStyle)i;App.ResetDrawing();},"Ziehe über die Beete, um sie der Auswahl hinzuzufügen oder aus ihr zu entfernen.");  // ↳ Übergibt i=>{App.ZoneShape=(PlotStyle)i;App…
        T($"{Many(beds.Length,"Beet","Beete")}   ·   {beds.Count(b=>b.Ready)} reif   ·   {beds.Count(b=>!b.Ready&&b.Crop!=""&&!V.Game.Wet(b))} trocken",Left,321,Span,17,Green);  // ↳ Kopfzeile der Gruppe, „1 Beet“ statt „1 Beete“ (BP-105.06).
        Icon(App.GroupCrop,Left+23,361,42);  // ↳ Ruft Icon auf
        Button(Left+52,339,Span-52,42,Valley.Content.Goods[App.GroupCrop].Name+" × "+V.FreeSeed(App.GroupCrop)+"  ·  "+Planting.For(Valley.Content.Goods[App.GroupCrop],App.Density).PitchCm+" cm"+"   ›",()=>{  // ↳ Ruft Button auf
            var crops=Main.CropsList;App.GroupCrop=crops[(Array.IndexOf(crops,App.GroupCrop)+1)%crops.Length];  // ↳ Initialisiert crops mit Main.CropsList
        });  // ↳ Ende von anonyme Funktion
        for(int i=0;i<warn.Length;i++)T(warn[i],Left,398+20*i,Span,warnSize,Rust,exact:true);  // ↳ Zeichnet die Warnung direkt unter der gewählten Saat, alle Zeilen in einem Grad.
        Button(Left,397+dy,Span,45,saved?"Auswahl gespeichert":"Zone speichern",()=>{  // ↳ Speichert Auswahl und Saat, unter einer Warnung entsprechend tiefer.
            if(App.Act(V.Group(App.GroupIds,App.GroupId,App.GroupCrop)))App.SelectGroup(group??groups.Last());  // ↳ Ruft App.SelectGroup mit group??groups.Last() auf, falls App.Act(V.Group(App.GroupIds,App.GroupId…
        },  // ↳ Ende von anonyme Funktion
            blocked:(!saved&&beds.Length>0)?null:saved?"Die Auswahl ist bereits gespeichert.":"Markiere Beete für die Zone.",primary:true);  // ↳ Übergibt (!saved&&beds.Length>0)?null:saved?"Die…
        if(idle){  // ↳ Ohne markierte Beete erklärt ein kurzer Absatz den nächsten Schritt statt acht gesperrter Platten (BP-105.05).
            var (lead,leadSize)=Flow(ZoneLead,Span-28,16);  // ↳ Gemeinsamer Umbruch in einem Grad; T greift nicht auf den Zeilenpuffer zu.
            Box(Left,454,Span,lead.Count*22+26,Pine,12);  // ↳ Dunkle Karte wie die Zusammenfassung der Morgenrunde, so hoch wie der Absatz.
            for(int i=0;i<lead.Count;i++)T(lead[i],Left+14,478+22*i,Span-28,leadSize,Milk,exact:true);  // ↳ Eine Zeile je 22 Punkte, alle im Grad des Absatzes.
        }else{  // ↳ Mit Auswahl oder gespeicherter Zone stehen alle Aufträge bereit.
            string[] tools=["sow","water","weed","feed","harvest"];  // ↳ Initialisiert tools mit ["sow","water","weed","feed","harvest"]
            for(int i=0;i<tools.Length;i++){  // ↳ Wiederholt den Schritt, solange i<tools.Length
                string tool=tools[i];  // ↳ Initialisiert tool mit tools[i]
                Button(Left+178*(i%2),460+dy+i/2*47,168,41,Valley.Label(tool),()=>{  // ↳ Öffnet bei Gießaufträgen zuerst die Verbrauchsvorschau für die gespeicherte Zone.
                    if(tool=="water")OpenMorning(App.GroupIds,new(CareWater.Auffüllen,Weed:false,Keep:V.MorningSettings.Keep,IncludeTrials:V.MorningSettings.IncludeTrials));  // ↳ Plant nur das Gießen unter Beachtung von Rücklage und Versuchsschutz.
                    else App.Act(V.GroupOrder(App.GroupId,tool,App.Density));  // ↳ Alle anderen Gruppenaufträge behalten ihren bisherigen Bedienweg.
                },  // ↳ Ende der Werkzeugwahl.
                    blocked:(saved)?null:"Speichere die Beetgruppe vor dem gemeinsamen Auftrag.",control:tool=="water"?"Zone gießen":null,  // ↳ Aufträge erst nach dem Speichern, Gießen behält seine Kennung.
                    advice:tool=="sow"&&ZoneWarning!=""?ZoneWarning+".":null);  // ↳ „Aussäen“ nennt beim Zeigen dieselben Beete mit Kohlpause.
            }  // ↳ Ende von Zählschleife
            Button(Left+178,554+dy,168,41,"Anzeigen",()=>{  // ↳ Bietet „Anzeigen“ als Aktion an
                View.Focus(new((float)beds.Average(t=>t.X)+1,0,(float)beds.Average(t=>t.Y)+1),31);View.Pitch=.93f;  // ↳ Ruft View.Focus auf
            },  // ↳ Ende von anonyme Funktion
                blocked:(beds.Length>0)?null:"Die Gruppe enthält keine Beete.");  // ↳ Übergibt (beds.Length>0)?null:"Die Gruppe enthält…
        }  // ↳ Ende der Aufträge
        void Pick(bool dry){  // ↳ Definiert die lokale Funktion Pick
            App.GroupIds=S.Sites.Where(b=>b.Owner==0&&b.Grows&&F.Find(b.Id) is {} t&&(dry?t.Crop!=""&&!t.Ready&&!V.Game.Wet(t):t.Ready)).Select(b=>b.Id).ToHashSet();  // ↳ Setzt App.GroupIds auf S.Sites.Where(b=>b.Owner==0&&b.Grows&&F…
        }  // ↳ Ende von Pick
        Button(Left,602+dy,168,34,"Alle reifen",()=>Pick(false),size:15);  // ↳ Bietet „Alle reifen“ als Aktion an
        Button(Left+178,602+dy,168,34,"Alle trockenen",()=>Pick(true),size:15);  // ↳ Bietet „Alle trockenen“ als Aktion an
        if(idle)return;  // ↳ Ohne Auswahl enden die Bedienelemente mit „Alle reifen“ und „Alle trockenen“.
        Button(Left,643+dy,168,42,"Morgenrunde",()=>OpenMorning(App.GroupIds),false,beds.Length>0,size:16,control:"Bereich pflegen",  // ↳ Bietet „Morgenrunde“ als Aktion an
            advice:beds.Length>0?"Nur markierte Beete prüfen. Die Zone muss nicht gespeichert sein.":"Markiere zuerst mindestens ein Beet.");  // ↳ Übergibt beds.Length>0?"Nur markierte Beete prüfen.…
        Button(Left+178,643+dy,168,42,"Gruppe auflösen",()=>{groups.Remove(group!);App.SelectGroup(null);App.Tell("Die Beete bleiben erhalten.");},  // ↳ Löst die gespeicherte Gruppe auf, die Beete bleiben.
            blocked:(group!=null)?null:"Wähle eine gespeicherte Gruppe.",control:"Gruppierung auflösen");  // ↳ Kurzer Titel passt neben „Morgenrunde“ in 16 Punkten, die Kennung bleibt (BP-105.02).
    }  // ↳ Ende von Zones
    internal void SyncSeeds()=>seedPage=Math.Max(0,Array.IndexOf(Main.CropsList,App.Crop))/SeedRows;  // ↳ SyncSeeds liefert seedPage=Math.Max(0,Array.IndexOf(Main…
    void Seeds(){  // ↳ Definiert die Aktion Seeds
        if(App.PointSeedsActive){PointSeedPanel();return;}  // ↳ Wechselt innerhalb derselben Saatkarte zur Einzelplatzierung.
        if(densityView){DensityPanel();return;}  // ↳ Ersetzt die Sortenliste vorübergehend durch den Vergleich der vier Saatmuster.
        if(planningSeed){SeedDemandPanel();return;}  // ↳ Führt den Zweig aus, wenn planningSeed
        if(seedArea!=0&&(V.By(seedArea) is not {Grows:true,Owner:0} site||site.Form?.Slice!=seedSlice||F.Find(seedArea) is not {Crop:""})){  // ↳ Ein geänderter Zuschnitt ist kein sicherer Ersatz für die gewählte Fläche.
            seedArea=0;App.Tell("Der Bereich ist geändert oder belegt. Wähle ein freies Beet neu.");  // ↳ Löst nur die örtliche Auswahl und behält den gespeicherten Saatplan.
        }  // ↳ Ende der Zielprüfung.
        Side(App.HasWaitingPoints?"":"Garten   /   Aussaat","Saatgut",614);  // ↳ Zeigt die normale Auswahl der Beetkulturen.
        // Kopf mit Rückweg zum Punktentwurf und Weg zur Punktsaat als Verweise, Platten stehen erst im Inhalt (BP-105.05).
        if(App.HasWaitingPoints)LinkButton(Left,127,LinkFit("Zum Entwurf",15),32,"Zum Entwurf",App.ResumePoints,size:15,control:"Punktentwurf öffnen",  // ↳ Den Rückweg getrennt vom gespeicherten flächigen Saatplan anbieten.
            advice:"Die vor dem Fachmarktbesuch gemerkten Punkte prüfen und weiterbearbeiten.");  // ↳ Nur die Vorschau wieder öffnen.
        int row=0;  // ↳ Initialisiert row mit 0
        string? pointBlock=seedArea!=0&&V.By(seedArea) is not {Kind:"bed",Owner:0}?"Wähle ein eigenes Freilandbeet.":null;  // ↳ Gewächshäuser behalten ihr bestehendes Saatmuster.
        LinkButton(Left+133,169,106,34,"Punktsaat",()=>App.BeginPointSeeds(seedArea),enabled:pointBlock==null,size:15,  // ↳ Startet ohne Saatverbrauch und übernimmt ein gezielt aufgerufenes Beet.
            advice:pointBlock??"Erst die Kultur wählen, dann jede Pflanze einzeln im Beet setzen.");  // ↳ Gesperrt nennt der Hinweis den Grund, sonst die Reihenfolge.
        Button(Left+244,169,38,34,"‹",()=>seedPage--,  // ↳ Hält den bisherigen Rückweg neben der Punktsaat bereit.
            blocked:seedPage>0?null:"Du bist am Anfang der Liste.",size:23,control:"Saat zurück");  // ↳ Sperrt den Anfang der Liste.
        PageButton(Left+287,169,60,34,$"{seedPage+1}/{(Main.CropsList.Length+SeedRows-1)/SeedRows} ›",()=>seedPage++,  // ↳ Zeigt Seitennummer und Seitenzahl im verbleibenden Platz.
            blocked:(seedPage+1)*SeedRows<Main.CropsList.Length?null:"Es gibt keine weiteren Einträge.",size:15,control:"Saat weiter");  // ↳ Bewahrt die bisherige Bedienkennung.
        foreach(var k in Main.CropsList.Skip(seedPage*SeedRows).Take(SeedRows)){  // ↳ Verarbeitet jedes k aus Main.CropsList.Skip(seedPage*SeedRows)…
            var good=Valley.Content.Goods[k];int y=217+row++*35;  // ↳ Initialisiert good mit Valley.Content.Goods[k]
            Rect2 r=new(Left,y,Span,32);bool selected=App.Crop==k;  // ↳ Initialisiert r mit eine neue Instanz mit (Left,y,Span,32)
            int moist=Planting.StartWater(good,App.Density),stock=V.FreeSeed(k);  // ↳ Legt moist, stock vom Typ int an
            RowCard(r,good.Name,()=>{if(App.Crop!=k)App.Density=App.Desk.SeedDensity(k);App.Crop=k;App.Tool="sow";},selected,radius:Botanical.Control,  // ↳ Ruft RowCard auf
                tip:$"{good.Name}   ·   reif nach {good.Days} {(good.Days==1?"Nacht":"Nächten")}   ·   braucht {moist} % Bodenfeuchte   ·   "+  // ↳ Übergibt $"{good.Name} · reif nach {good.Days} {…
                (stock==1?"1 Saatportion frei":stock>0?$"{stock} Saatportionen frei":"kein Saatgut, Nachschub über „Bedarf & Einkauf“"));  // ↳ Ergänzt die Argumente von RowCard
            Icon(k,Left+18,y+16,27);  // ↳ Ruft Icon auf
            T(good.Name,Left+38,y+16,139,17,selected?Milk:Ink);  // ↳ Ruft T auf
            T($"{good.Days} {(good.Days==1?"Tag":"Tage")} · {moist} %",Left+177,y+16,101,15,selected?Sub:Fade);  // ↳ Ruft T auf
            T("× "+stock,Left+277,y+16,60,17,selected?Ochre:Ink,false,false,true);  // ↳ Ruft T auf
        }  // ↳ Ende von Schleife über Main.CropsList.Skip…
        var chosen=seedArea>0?V.By(seedArea):App.Hover is {} cell?V.At(cell):null;  // ↳ Ein ausdrücklich ausgewählter Bereich behält Vorrang vor der Mausposition.
        var area=chosen is {Grows:true,Owner:0}&&F.Find(chosen.Id) is {} plot?plot.SquareMetres:4;  // ↳ Verwendet dieselbe Anbaufläche wie der Auftrag.
        var p=Planting.For(Valley.Content.Goods[App.Crop],App.Density).On(area);  // ↳ Initialisiert p mit Planting.For(Valley.Content.Goods[App.Crop…
        Choice("density",Left,503,201,sowChoices,App.Density==-2?3:App.Density+1,PickDensity,  // ↳ Derselbe Index wie im Pflanzenbuch, zusätzlich eine frei verteilbare Anzahl.
            "Pflanzdichte auswählen oder die Anzahl im Beet verteilen. Wirkung zeigt alle Unterschiede.");  // ↳ Erläutert die Auswahl ohne die Liste zu überladen.
        Button(Left+209,503,138,37,"Wirkung",()=>{densitySite=seedArea;densityView=true;},size:16,control:"Dichtewirkung",  // ↳ Die Vergleichsansicht reserviert keine Saat.
            advice:"Ertrag, Güte, Verbrauch und persönliche Vorgaben vergleichen.");  // ↳ Macht den Weg zu den Voreinstellungen auffindbar.  // ↳ Ruft DensityChoice auf
        T(area!=4?$"{area:0.##} m²   ·   {Many(p.Plants,"Pflanzplatz","Pflanzplätze")}":Valley.Content.Goods[App.Crop].Name+(p.Plants==1?"   ·   Einzelpflanze":$"   ·   {p.Across} × {p.Rows}   ·   {p.PitchCm} × {p.RowCm} cm"),Left,559,Span,17,Green);  // ↳ Fläche und Pflanzplätze in passender Einzahl, beim Standardbeet Name und Raster (BP-105.06).
        T(area!=4?$"{p.Portions} × Saat  ·  max. {p.Yield}  ·  voll {Math.Ceiling(area*250)/100:0.##} l":$"{p.Portions} × Saat   ·   max. {p.Yield}   ·   Wasser {p.Water} %",Left,584,Span,17,Ink);  // ↳ Ruft T auf
        // One bed takes its seed from one lot. Trade seed comes first unless a line was chosen in the seed bank.
        var lot=V.BankCrop(App.Crop)?V.SeedPlan(App.Crop,App.Density,area):null;  // ↳ Zeigt den Saatposten bei Zuchtkulturen und bei Kulturen mit gekaufter Handelssorte (BP-036.04), sonst nur die Saatmenge.
        bool short_=V.FreeSeed(App.Crop)<p.Portions;  // ↳ Initialisiert short_ mit V.FreeSeed(App.Crop)<p.Portions
        T(short_?$"{V.FreeSeed(App.Crop)} frei · {V.OrderedSeed(App.Crop)} bezahlt · {p.Portions} nötig":lot is {Ok:false}?"Saatposten reicht nicht   ·   Saatgutbank öffnen":  // ↳ Noch nicht abgeladene Bestellungen ersetzen keine freie Saat.
            p.GradePenalty>0?"Weniger Licht. Mehrertrag braucht N, P, K.":"Bodenbedarf pro Tag   ·   N "+p.N+"   P "+p.P+"   K "+p.K,Left,609,Span,16,Fade);  // ↳ Verknüpft die Teilausdrücke mit >
        Button(Left,631,166,38,"Pflanzenbuch",()=>OpenPlant(Flora.Profiles[App.Crop].Ref));  // ↳ Bietet „Pflanzenbuch“ als Aktion an
        // Die naheliegende Handlung ist die, die den Mangel behebt: Saat nachkaufen oder einen anderen Saatposten wählen.
        Button(Left+174,631,170,38,"Bedarf & Einkauf",()=>{  // ↳ Bietet „Bedarf & Einkauf“ als Aktion an
            if(seedArea!=0&&!App.Act(V.RememberSowing(seedArea,App.Crop,App.Density)))return;  // ↳ Merkt den konkreten Bereich erst auf Wunsch.
            planningSeed=true;desiredBeds=1;  // ↳ Setzt planningSeed auf true
        },short_,size:16,control:"Saatgut nachkaufen",advice:"Freie Saat, vorgemerkte Beete und Lieferungen prüfen. Vergleiche Einzelportionen mit Sechserpacks.");  // ↳ Ende von anonyme Funktion
        bool saved=V.Diary.Sowing!=null;  // ↳ Der allgemeine Saatdialog bietet auch nach dem Laden den letzten Bereich an.
        if(V.Diary.Sowing is {} plan)Button(Left+174,679,170,38,"Zum Saatplan",()=>ResumeSeedPlan(plan),size:16,control:"Saatplan öffnen",  // ↳ Kehrt zum Entwurf zurück und führt ihn nicht aus.
            advice:$"{Valley.Content.Goods[plan.Crop].Name} für Bereich {plan.Site} erneut prüfen. Erst die Freigabe plant die Aussaat.");  // ↳ Erklärt den Unterschied zwischen Rückkehr und Auftrag.
        Button(Left,679,saved?166:Span,38,saved?"Saatgutbank":lot==null?"Saatgutbank   ·   Zuchtbuch":$"Saatgutbank   ·   {lot.Name}   ·   {lot.Free} frei",()=>OpenSeedBank(lot==null?null:App.Crop,lot?.Line??0),  // ↳ Bietet „Saatgutbank“ als Aktion an
            !short_&&lot is {Ok:false},size:16,control:"Saatgutbank",advice:lot==null?"Eigene Linien und Sorten von Erbse und Buschbohne ansehen.":  // ↳ Übergibt !short_&&lot is {Ok:false}
            lot.Ok?"Mit diesem Saatposten wird das nächste Beet bestellt. In der Saatgutbank wählst du eine andere Linie.":lot.Reason);  // ↳ Ergänzt die Argumente von Button
    }  // ↳ Ende von Seeds
    void GardenMovePanel(Site table,int number){  // ↳ Die freie Stellung hat dieselben Griffe wie andere Bauplätze, aber keine Einkaufsliste.
        bool shade=number==ChairFinish.Parasol;  // ↳ Die Teilenummer bestimmt die Hinweise, nicht die Anzahl der freien Stühle.
        Side(number>=ChairFinish.Table?"Garten   /   "+PieceKind(number):shade?"Garten   /   Schirm":"Garten   /   Stuhl","Frei stellen",489);  // ↳ Dieselbe schmale Stellansicht für beide Möbel.
        T(PartLabel(table,number),Left,236,Span,18,Ink,false,true);  // ↳ Das persönliche Kennzeichen bleibt mit dem ausgewählten Stück verbunden.
        Hint(shade?"Klicke auf die Wiese. Ziehe den Sockel im Quadrat. Der Kreis zeigt den Dachrand.":"Klicke auf die Wiese. Ziehe das Stück oder verschiebe es mit Strg und Pfeiltasten um 1 cm.",Left,270,Span,Fade,16,22);  // ↳ Beim Schirm sind Sockel und Dach getrennt zu beachten.
        RangeField("bearing","Winkel",Left,339,Span,App.Bearing,0,359,App.TurnTo,"°",hint:"Winkel eingeben, den goldenen Griff ziehen oder mit R um 90° drehen.");  // ↳ Die Drehung verwendet die bekannte Gradsteuerung.
        T("Goldener Griff zum Drehen · R für 90°",Left,403,Span,16,Green);  // ↳ Drehen ist auch ohne Maus möglich.
        bool placed=App.Anchor.HasValue;  // ↳ Eine schwebende Vorschau ohne Klick kann noch nicht bestätigt werden.
        var check=App.Anchor is Cell at?App.SiteCheck(App.Proposed(at)):Result.No("Wähle zuerst einen Standort auf der Wiese.");  // ↳ Der gleiche Befund färbt auch den Umriss in der Welt.
        Box(Left,429,Span,97,Pine,12);  // ↳ Die Begründung bleibt neben dem Ziel sichtbar.
        T(number>=ChairFinish.Table?"Dein Stück · kostenlos":shade?"Eigener Schirm · kostenlos":"Eigener Stuhl · kostenlos",Left+12,450,Span-24,16,Milk);  // ↳ Für das vorhandene Stück entstehen keine Anschaffungskosten.
        Hint(check.Ok?(shade?"Sockel und Schirmdach haben Platz.":number>=ChairFinish.Grass?"Platz frei. Die Wege bleiben offen.":"Platz frei. Der Eingang ist erreichbar."):check.Message,Left+12,478,Span-24,check.Ok?Milk:placed?Coral:Ochre,15,19);  // ↳ Bei Konflikten die konkrete Begründung des Kerns zeigen, am Schirm keinen Eingang versprechen.
        Button(Left,545,145,42,"Abbrechen",App.BackToPiece,size:16,control:number>=ChairFinish.Table?"Stellplatz abbrechen":shade?"Schirmplatz abbrechen":"Stuhlplatz abbrechen",advice:"Unverändert zur Einzelkarte zurück.");  // ↳ Nach dem Abbruch dasselbe Stück anzeigen.
        ConfirmButton(Left+154,545,193,42,"Platzieren",App.Place,blocked:check.Ok?null:check.Message,primary:true,size:17,control:"Platzieren");  // ↳ Erst diese Bestätigung oder Enter wendet den freien Standort an.
    }  // ↳ Ende des vom Baukatalog getrennten Stuhlentwurfs.
    void BuildPanel(){  // ↳ Definiert die Aktion BuildPanel
        App.SitePreviewPending=false;  // ↳ Ersetzt die Trefferliste aus der Bewegung durch Befehle für den sichtbaren Entwurf.
        if(App.GardenMove is {} seat){GardenMovePanel(seat.Table,seat.Number);return;}  // ↳ Keine andere Bauart und keine Preisaktion auf diesem Entwurf anbieten.
        string Label(string k)=>k switch{"apple"=>"apple","pump"=>"sprinkler","glass"=>"sprout","stand"=>"shop","terrace"=>"build","shed"=>"build","path"=>"stone",_=>k};  // ↳ Definiert die lokale Funktion Label
        // Der Verweis zum Dorfsee steht an der Stelle des Titels. Der Titel entfällt dann, statt verdeckt unter ihm zu liegen (BP-105.04).
        // Vorher lag die Platte „Zum Dorfsee   ↗“ über dem Titel „Bauplätze“.
        var lake=App.Moving==0?S.Sites.Find(x=>x.Kind=="lake"):null;  // ↳ Nur bei neuen Bauten und wenn das Tal einen Dorfsee hat.
        Side("Hof   /   Bauplanung",lake!=null?"":App.Moving==0?"Bauplätze":App.Plan=="shed"?"Umbau":"Versetzen",App.LaneTool||Site.FreePosition(App.Plan)?630:578);  // ↳ Kopf mit Ort, Titel oder Verweis und Höhe je nach Bauart.
        // Der Weg zum Gelände ist ein Verweis rechts im Kopf, wie „Zum Bauen“ zurück. Vorher stand er dort als Platte (BP-105.05).
        string terrain="Gelände   "+Bound("terrain");float reach=LinkFit(terrain,17);  // ↳ Beschriftung mit der belegten Taste und Breite samt Pfeil (BP-105.07).
        LinkButton(Left+Span-reach,161,reach,38,terrain,()=>App.Open("terrain"),size:17,control:"Gelände",advice:"Boden anheben, abtragen, einebnen oder glätten. Die Vorschau bleibt unverbindlich.");  // ↳ Rechtsbündig in der Titelzeile, ↗ hinüber zu den Erdarbeiten.
        int i=0;  // ↳ Initialisiert i mit 0
        var b=App.Proposed(App.Anchor??App.Hover??new(0,0));  // ↳ Initialisiert b mit App.Proposed(App.Anchor??App.Hover??new(0…
        if(App.Moving!=0&&V.By(App.Moving) is {Kind:"shed"} depot)StoreOptions(depot,b);  // ↳ Ruft StoreOptions auf, falls App.Moving!=0&&V.By(App.Moving) is…
        else foreach(var k in Spec.Buildable){  // ↳ Führt den Alternativzweig aus
            int x=Left+(i%2)*177,y=213+(i/2)*37;i++;  // ↳ Legt x, y vom Typ int an
            var spec=Spec.All[k];var rect=new Rect2(x,y,170,34);  // ↳ Initialisiert spec mit Spec.All[k]
            bool active=k==App.Plan;  // ↳ Initialisiert active mit k==App.Plan
            RowCard(rect,spec.Name,()=>{App.ResetDrawing();if(k!="path"&&App.Trace==Main.TraceMode.Radius)App.Trace=Main.TraceMode.Straight;App.Plan=k;App.Pivot=Site.FreePosition(k)?new FinePoint(50,50):null;App.Bays=App.DepthRows=1;App.Moving=0;App.PlanTurn=App.Fine=0;App.NoteTime=0;App.RefreshSite();},active);  // ↳ Ruft RowCard auf.
            Icon(Label(k),x+21,y+17,28);  // ↳ Ruft Icon auf
            T(k=="path"&&App.Pavers?"Pflasterweg":spec.Name,x+42,y+17,120,16,active?Milk:Ink);  // ↳ Ruft T auf
        }  // ↳ Ende von Schleife über Spec.Buildable
        // Verweis statt Platte im Fensterkopf. Er führt hinüber zum See und heißt deshalb ohne „Zum“: Mit „Zum“ zeigte der Pfeil
        // zurück wie bei „Zum Brunnen“ am Schlauchwagen, hier zeigt er ↗ wie bei „Hofbuch“ im Talboten (BP-105.05).
        if(lake!=null)  // ↳ Nur bei neuen Bauten in einem Tal mit Dorfsee.
            LinkButton(Left,161,LinkFit("Dorfsee",17),38,"Dorfsee",()=>App.Inspect(lake.Id,true),size:17,control:"Dorfsee",advice:"Zeigt den Dorfsee und öffnet seine Karte.");  // ↳ Kamera zum See und Inspektor, Breite nach der Beschriftung samt Pfeil.
        if(App.LaneTool){LaneControls();return;}  // ↳ Führt den Zweig aus, wenn App.LaneTool
        bool placed=App.Anchor.HasValue;  // ↳ Initialisiert placed mit App.Anchor.HasValue
        decimal cost=V.BuildCost(b,App.Moving);  // ↳ Initialisiert cost mit V.BuildCost(b,App.Moving)
        var status=placed?App.SiteCheck(b):default;  // ↳ Initialisiert status mit je nach placed entweder App.SiteCheck(b) oder default
        int turnTop=502;  // ↳ Zeile der vier Winkeltasten, unter einem dreizeiligen Hinweis zehn Punkte tiefer.
        if(b.Kind=="shed"){  // ↳ Führt den Zweig aus, wenn b.Kind=="shed"
            RangeField("bays","Breite",Left,442,Span,App.Bays,1,3,n=>{App.Bays=n;App.RefreshSite();},"× 4 m",hint:"Pro Feld 4 × 3 m, 40 Lagerplätze und 85 €. Bestand wird angerechnet.");  // ↳ Ruft RangeField auf
            RangeField("rows.shed","Tiefe",Left,482,Span,App.DepthRows,1,3,n=>{App.DepthRows=n;App.RefreshSite();},"× 3 m",hint:"Jede Reihe ergänzt alle Tore um 3 m Lagertiefe.");  // ↳ Ruft RangeField auf
        }else if(b.Kind=="pond"){  // ↳ Ende von Bedingung b.Kind=="shed"
            RangeField("width.pond","Breite",Left,442,Span,App.Bays,1,3,n=>{App.Bays=n;App.RefreshSite();},"× 5 m",hint:"Ein Abschnitt mit 20 m² und acht Plätzen kostet 82,50 € inklusive Erstfüllung.");  // ↳ Ruft RangeField auf
            T("Erstfüllung inklusive   ·   Besatz zusätzlich",Left,498,Span,16,Fade);  // ↳ Zeichnet den Text „Erstfüllung inklusive  ·  Besatz zusätzlich“
        }else if(b.Kind=="apple"){  // ↳ Ende von Bedingung b.Kind=="pond"
            Choice("sapling",Left,441,Span,treeChoices,App.Sapling==null?0:Array.IndexOf(treeKeys,App.Sapling)+1,  // ↳ Ruft Choice auf
                n=>{App.Sapling=n==0?null:treeKeys[n-1];App.RefreshSite();},"Sortenpreis, Erntezeit und Lagerung im Hofatlas vergleichen.");  // ↳ Übergibt n=>{App.Sapling=n==0?null:treeKeys[n-1…
            var a=Valley.Variety(b);  // ↳ Initialisiert a mit Valley.Variety(b)
            T($"{HarvestWindow(a)}   ·   {Many(a?.Keep??12,"Tag","Tage")} lagerfähig",Left,496,Span,16,Ink);  // ↳ Erntefenster und Lagerdauer, „1 Tag“ in der Einzahl (BP-105.06).
        }else if(b.Kind=="terrace"&&App.Moving==0){  // ↳ Ende von Bedingung b.Kind=="apple"
            Button(Left,444,Span,46,"Sitzplatz gestalten",OpenSeats,primary:!placed,control:"Sitzplatz gestalten");  // ↳ Nach der Standortwahl ist nur der Bauauftrag hervorgehoben.
            T("Kostenlose Vorschau · mit oder ohne KI",Left,503,Span,15,Fade);  // ↳ Zeichnet den Text „Kostenlose Vorschau · mit oder ohne KI“
        }else if(b.Display is {} display){  // ↳ Ende von Bedingung b.Kind=="terrace"&&App.Moving==0
            T($"{Valley.RangeGoods[display].Name}   ·   {V.InStore(display)} im Lager",Left,461,Span,18,Green);  // ↳ Ruft T auf
            T("Topfstandort anklicken. Einlagern über den Inspektor.",Left,486,Span,15,Fade);  // ↳ Zeichnet den Text „Topfstandort anklicken. Einlagern über den Inspektor.“
        }else if(b.Kind=="lamp"&&App.Moving==0){  // ↳ Ende von Bedingung b.Display is {} display
            int stored=V.InStore("lamp");  // ↳ Initialisiert stored mit V.InStore("lamp")
            int due=V.PendingPurchase is {} order?order.Slice(order.Delivered,order.Total()).Where(x=>x.Line.Key=="lamp").Sum(x=>x.Count):0;  // ↳ Initialisiert due mit je nach V.PendingPurchase is {}… entweder order.Slice(order… oder 0
            Button(Left,443,Span,42,stored>0?$"Bausatz aus Lager ({stored}) · Fachmarkt":due>0?$"Abholung · {due} bestellt":"Bausatz abholen · "+Euro.Show(V.ShelfPrice("lamp",1)),  // ↳ Bietet „Bausatz planen“ als Aktion an
                ()=>OpenStore("lamp",1),size:17,control:"Bausatz planen");  // ↳ Übergibt ()=>OpenStore("lamp",1)
        }else{  // ↳ Übrige Bauten: Nutzen des Baus als Hinweis.
            string benefit=b.Kind=="path"&&App.Moving>0?"Beim Versetzen bleibt der Belag erhalten.":b.Spec.Benefit;  // ↳ Beim Versetzen eines Wegs gilt der Hinweis zum Belag.
            Hint(benefit,Left,460,Span,Fade,16,19);  // ↳ Zwei, beim Offenstall drei Zeilen.
            if(Rows(benefit,Span,16,true).Count>2)turnTop=512;  // ↳ Eine dritte Zeile endet sonst in den Winkeltasten darunter (BP-105.04).
        }  // ↳ Ende von Bedingung b.Kind=="lamp"&&App.Moving==0
        if(Site.FreePosition(b.Kind)){  // ↳ Die Position lässt sich unabhängig von den erlaubten Drehwinkeln einstellen.
            ChoiceButton(Left,682,85,36,"Raster",()=>App.Precision(false),!App.FreeLocation,size:16,advice:"Setzt die Mitte auf das Bauraster zurück.");  // ↳ Zeigt „Raster“ mit der zugehörigen Bedienaktion.
            ChoiceButton(Left+92,682,72,36,"Frei",()=>App.Precision(true),App.FreeLocation,size:16,advice:"Klicke auf die Wiese und ziehe die Grundfläche. Über dem Menü oder mit Esc brichst du den Zug ab. Strg + Pfeil bewegt um 1 cm, mit Umschalt um 10 cm.");  // ↳ Die Hilfe zur freien Platzierung bleibt auch bei fehlendem Geld erreichbar.
            T(App.FreeLocation?"Strg + Pfeil · 1 cm":"Strg + Klick · frei",Left+173,700,174,16,Green);  // ↳ Erklärt den nächsten präzisen Schritt für beide Modi.
        }  // ↳ Beendet die Wahl zwischen freier und eingerasteter Mitte.
        if(Site.Rotatable(b.Kind)){  // ↳ Nur drehbare Bauten tragen einen stufenlosen Winkelregler.
            RangeField("bearing","Winkel",Left,522,Span,App.Bearing,0,359,App.TurnTo,"°",hint:"Winkel eintippen, Regler oder goldenen Griff ziehen. R dreht um 90°. Esc verwirft den Drehzug.");  // ↳ Ruft RangeField auf
        }else if(App.Plan!="apple"){  // ↳ Ende von Bedingung Site.Rotatable(b.Kind)
            for(int n=0;n<4;n++){  // ↳ Wiederholt den Schritt, solange n<4
                int turn=n;ChoiceButton(Left+n*88,turnTop,82,35,n*90+"°",()=>App.TurnTo(turn*90),n==App.PlanTurn,size:16);  // ↳ Vier Winkel in einer Zeile unter dem Hinweis.
            }  // ↳ Ende von Zählschleife
        }else{  // ↳ Ende von Bedingung App.Plan!="apple"
            Button(Left,513,128,34,"Hofatlas",()=>OpenCatalog(App.Sapling??"sort.discovery"),size:16);  // ↳ Bietet „Hofatlas“ als Aktion an
            T(!placed?"4 m Abstand":V.Pair(b)?"Pollen verfügbar":S.Sites.Any(x=>Valley.Compatible(b,x))?"Partner zu jung":"Kein Spender in 8 m",Left+138,530,Span-138,16,Green);  // ↳ Ruft T auf
        }  // ↳ Ende von Alternativzweig
        string extra=b.Kind=="pond"?$"  ·  {(V.PoolAt(App.Moving)?.Reeds==true?6:8)*b.Modules} Fische":b.Kind=="shed"?$"  ·  {40*b.Modules} Plätze":"";  // ↳ Initialisiert extra mit je nach b.Kind=="pond" entweder $" · {(V.PoolAt… oder b.Kind=="shed"?$"…
        string route=placed&&status.Ok&&App.Approach!=null?$"  ·  Weg {Measures.Show(Decimals.From(App.ApproachLength()),Unit.Metre)}":"";  // ↳ Initialisiert route mit je nach placed&&status.Ok&&App… entweder $" · Weg… oder ""
        if(App.Moving==0&&Valley.HasAssembly(b.Kind)){  // ↳ Bietet den Vergleich nur für Neubauten mit eigener Montage an.
            T($"{b.Width} × {b.Depth} m{extra}",Left,route==""?578:569,195,16,Ink);  // ↳ Zeigt den Hinweis zur aktuellen Auswahl.
            if(route!="")T(route.Trim(),Left,588,195,15,Green);  // ↳ Zeigt die Weglänge weiterhin direkt neben dem Vergleich.
            Button(Left+201,561,146,36,"Bauvergleich",()=>ShowBuildReview(b),size:16,control:"Bauvergleich",advice:"Vergleiche Auftrag und Eigenbau. Prüfe Zeit, Teile und Geld vor dem Abstecken.");  // ↳ Zeigt „Bauvergleich“ mit der zugehörigen Bedienaktion.
        }else T($"{b.Width} × {b.Depth} m{extra}{route}",Left,578,Span,17,Ink,true);  // ↳ Behält für Versetzen und Direktbau die volle Breite.
        string why=V.Busy?"Laufende Arbeiten zuerst abschließen.":placed&&!status.Ok?status.Message:  // ↳ Initialisiert why mit je nach V.Busy entweder "Laufende… oder placed&&!status…
            F.Money<cost?$"Es fehlen {Euro.Show(cost-F.Money)}. Planen ist kostenlos.":  // ↳ Verknüpft die Teilausdrücke mit <
            App.Moving==0&&V.FeeNote(b) is {Length:>0} fee?fee:  // ↳ Begründet bei weiteren Gewächshäusern und Schuppen den höheren Preis (BP-014.06).
            !placed?b.Kind=="apple"?"Standort anklicken. Baum bleibt am Pflanzort.":App.FreeLocation?"Wiese anklicken, dann Fläche ziehen.":"Standort anklicken. R dreht die Vorschau.":  // ↳ Vor dem ersten Klick das Ziehen nur im freien Modus anbieten.
            b.Kind=="shed"&&App.Moving>0&&cost>0?$"+{40*(b.Modules-V.By(App.Moving)!.Modules)} Plätze. Bestand angerechnet.":  // ↳ Bei Erweiterungen hat der konkrete Preis Vorrang.
            App.FreeLocation?"Grundfläche ziehen · Esc verwirft den Zug.":Site.Rotatable(b.Kind)?"Goldener Griff zum Drehen · Linie zum Eingang":"Standort frei. Erneut klicken zum Verschieben.";  // ↳ Die freie Vorschau lässt sich auch abseits der Mitte greifen.
        Hint(why,Left,604,Span,placed&&!status.Ok||F.Money<cost?Rust:Fade,15,17);  // ↳ Ruft Hint auf
        if(App.Moving==0&&Valley.HasAssembly(b.Kind)){  // ↳ Führt den Zweig aus, wenn App.Moving==0&&Valley.HasAssembly(b.Kind…
            bool valid=placed&&status.Ok&&!V.Busy;  // ↳ Initialisiert valid mit placed&&status.Ok&&!V.Busy
            Button(Left,635,62,42,"Lösen",()=>{App.Anchor=null;App.RefreshSite();},  // ↳ Bietet „Lösen“ als Aktion an
                blocked:(placed)?null:"Klicke zuerst einen Standort auf der Karte an.",size:15);  // ↳ Übergibt (placed)?null:"Klicke zuerst einen…
            ConfirmButton(Left+68,635,136,42,"Eigenbau "+Euro.Show(V.SelfBuildPrice(b)),()=>{  // ↳ Nennt Material und eine fällige Baugebühr zusammen.
                if(App.SitePreviewPending)return;  // ↳ Ein schneller Klick nach dem Abbruch darf die verworfene Baustelle nicht abstecken.
                if(App.Act(V.Stake(b),true))App.Inspect(S.Sites.Last().Id,false);  // ↳ Ruft App.Inspect auf, falls App.Act(V.Stake(b),true)
            },  // ↳ Ende von anonyme Funktion
                blocked:(valid)?V.FeeGap(b):!placed?"Wähle zuerst einen Standort.":why,primary:true,size:15,control:"Eigenbau");  // ↳ Ein freier Platz genügt, solange die Kasse eine fällige Baugebühr deckt.
            Button(Left+210,635,137,42,"Auftrag "+Euro.Show(cost),App.Place,  // ↳ Bietet „Platzieren“ als Aktion an
                blocked:(valid&&F.Money>=cost)?null:why,size:15,control:"Platzieren");  // ↳ Übergibt (valid&&F.Money>=cost)?null:why
            return;  // ↳ Beendet den Aufruf
        }  // ↳ Ende von Bedingung App.Moving==0&&Valley…
        Button(Left,635,108,42,"Lösen",()=>{App.Anchor=null;App.RefreshSite();},  // ↳ Bietet „Lösen“ als Aktion an
            blocked:(placed)?null:"Klicke zuerst einen Standort auf der Karte an.",size:16);  // ↳ Übergibt (placed)?null:"Klicke zuerst einen…
        ConfirmButton(Left+117,635,230,42,(App.Moving==0?"Auftrag":cost>0?"Ausbauen":"Versetzen")+"   ·   "+Euro.Show(cost),App.Place,  // ↳ Ruft ConfirmButton auf
            blocked:(placed&&status.Ok&&!V.Busy&&F.Money>=cost)?null:why,primary:true,size:17,control:"Platzieren");  // ↳ Übergibt (placed&&status.Ok&&!V.Busy&&F.Money>=cost…
    }  // ↳ Ende von BuildPanel
    const int ParcelArea=24*24;  // ↳ Initialisiert ParcelArea mit 24*24
    int FarmArea=>ParcelArea*S.Land.Count(p=>p.Owner==0);  // ↳ FarmArea liefert ParcelArea*S.Land.Count(p=>p.Owner==0)
    static string AreaText(int area)=>Measures.Show(area,Unit.SquareMetre);  // ↳ AreaText liefert Measures.Show(area,Unit.SquareMetre)
    void PlotPanel(){  // ↳ Definiert die Aktion PlotPanel
        var p=S.Land.Find(p=>p.Key==App.PlotKey);  // ↳ Initialisiert p mit S.Land.Find(p=>p.Key==App.PlotKey)
        var offers=S.Land.Where(q=>q.Owner==-1&&V.Adjacent(q)).ToList();  // ↳ Angrenzende freie Flächen, vor dem Fenster gezählt, weil sie seine Höhe bestimmen.
        // Das Fenster endet rund 30 Punkte unter seinem untersten Inhalt (BP-105.05): ohne freie Fläche unter dem Hinweis statt über 210 leeren
        // Punkten, ohne Auswahl und an einer Fläche ohne Verkauf unter der Hoffläche danach. Nur der Kauf braucht die volle Höhe.
        Side("Grundstücke   /   "+Bound("land"),"Hof erweitern",offers.Count==0?300:p==null||p.Owner!=-1?400:480);  // ↳ Mit Kaufangebot so hoch wie bisher, der Kopf nennt die belegte Taste (BP-105.07).
        int area=FarmArea;  // ↳ Initialisiert area mit FarmArea
        T(AreaText(area),Left,245,Span,32,Green,false,true);  // ↳ Ruft T auf
        T("Dein Hof   ·   "+S.Name,Left,280,Span,18,Fade);  // ↳ Ruft T auf
        if(offers.Count==0){  // ↳ Führt den Zweig aus, wenn offers.Count==0
            Hint("Alle verfügbaren Flächen gehören jetzt zu deinem Hof. Das Dorf bleibt im Besitz der Gemeinde.",Left,325,Span,Green,18,26);  // ↳ Ruft Hint auf
            return;  // ↳ Beendet den Aufruf
        }  // ↳ Ende von Bedingung offers.Count==0
        Hint("Klicke auf eine grün markierte Fläche neben deinem Hof. Jeder Kauf erweitert ihn um 576 m² (24 × 24 m).",Left,320,Span,Fade,18,25);  // ↳ Ruft Hint auf
        DrawLine(new(Left,401),new(Left+Span,401),Line,1.5f);  // ↳ Ruft DrawLine auf
        if(p==null){  // ↳ Führt den Zweig aus, wenn p==null
            T($"Angrenzende Flächen ab {Euro.Show(offers.Min(V.LandPrice))}",Left,439,Span,20,Green,false,true);  // ↳ Ruft T auf
            T($"Hoffläche danach   ·   {AreaText(area+ParcelArea)}",Left,478,Span,19,Ink);  // ↳ Ruft T auf
            return;  // ↳ Beendet den Aufruf
        }  // ↳ Ende von Bedingung p==null
        if(p.Owner!=-1){  // ↳ Führt den Zweig aus, wenn p.Owner!=-1
            T(p.Owner==0?"Bereits Teil deines Hofs":"Gemeindeland   ·   "+S.Village,Left,441,Span,20,Ink);  // ↳ Ruft T auf
            T("Diese Fläche steht nicht zum Verkauf.",Left,479,Span,17,Fade);  // ↳ Zeichnet den Text „Diese Fläche steht nicht zum Verkauf.“
            return;  // ↳ Beendet den Aufruf
        }  // ↳ Ende von Bedingung p.Owner!=-1
        decimal price=V.LandPrice(p);  // ↳ Initialisiert price mit V.LandPrice(p)
        bool adjacent=V.Adjacent(p),funded=F.Money>=price;  // ↳ Legt adjacent, funded vom Typ bool an
        T(adjacent?$"Hoffläche danach   ·   {AreaText(area+ParcelArea)}":"Keine gemeinsame Grundstückskante",Left,435,Span,20,adjacent?Green:Rust,false,true);  // ↳ Ruft T auf
        Button(Left,463,Span,52,$"Grundstück kaufen   ·   {Euro.Show(price)}",()=>App.Act(V.BuyLand(p.Key),true),  // ↳ Ruft Button auf
            blocked:(adjacent&&funded)?null:!adjacent?"Wähle ein angrenzendes Grundstück.":"Das Guthaben reicht für dieses Grundstück nicht aus.",primary:true);  // ↳ Übergibt (adjacent&&funded)?null:!adjacent?"Wähle…
        T(!adjacent?"Kaufe zuerst eine angrenzende Fläche.":funded?$"Restguthaben    {Euro.Show(F.Money-price)}":$"Für den Kauf fehlen {Euro.Show(price-F.Money)}.",Left,549,Span,17,adjacent&&funded?Green:Rust,true);  // ↳ Ruft T auf
        // The player sees why the price is above the parcel's own price (BP-010).
        if(price!=p.Price){  // ↳ Nur wenn Zukäufe den Preis heben.
            int bought=S.Land.Count(q=>q.Owner==0)-1;  // ↳ Zugekaufte Flächen ohne den Ausgangshof.
            T($"Grundpreis {Euro.Show(p.Price)}   ·   +{Valley.LandStep*100*bought:0} % für {Many(bought,"Zukauf","Zukäufe")}",Left,583,Span,17,Fade,true);  // ↳ Passt in eine Zeile (BP-105.05).
        }  // ↳ Ende des Aufschlags
    }  // ↳ Ende von PlotPanel
    void FreshHarvest(Main.HarvestConsent choice){  // ↳ Der Verlust der gekreuzten Saat wird vor eigener und zugeteilter Frischernte benannt.
        Side($"Beet {choice.Site}   /   Zucht","Kreuzung aufgeben?",466);  // ↳ Die Beetnummer macht die Reichweite der Wahl eindeutig.
        string source=V.Line(choice.Father) is {} sire?V.StrainName(sire):"nicht mehr vorhanden";  // ↳ Verweist auf den tatsächlichen Pollenspender.
        string actor=choice.Worker is {Length:>0} key?V.Employee(key)?.Name??"Gartenkraft":"Du";  // ↳ Unterscheidet Einzelernte und Personalauftrag.
        Hint($"Pollenspender {source}",Left,234,Span,Green,17,21);  // ↳ Der Name der Linie bleibt lesbar, auch nach einer Umbenennung.
        Hint($"Frischernte durch {actor} · {choice.Units} Stück. Die Kreuzung auf diesem Beet geht verloren.",Left,300,Span,Rust,17,22);  // ↳ Der Hinweis bezieht sich nur auf diese Mutterpflanze.
        string time=choice.Nights==0?"jetzt möglich":choice.Nights==1?"nach einer Nacht möglich":$"nach {choice.Nights} Nächten möglich";  // ↳ Stammt aus derselben Reifeprognose wie die Tageshilfe.
        Hint("Saat gewinnen ist "+time+". Wähle dafür „Kreuzung behalten“.",Left,392,Span,Ink,17,22);  // ↳ Der sichere Ausweg bleibt die erste Handlung.
        Button(Left,462,Span,44,"Kreuzung behalten",()=>App.DecideFresh(choice,false),true,size:17);  // ↳ Bricht ohne Entnahme von Saat oder Ware ab.
        RiskButton(Left,516,Span,44,"Kreuzung aufgeben und ernten",()=>App.DecideFresh(choice,true),armed:true,size:16);  // ↳ Abgesetzte Taste verhindert unmittelbares Durchklicken beim Ernten.
    }  // ↳ Ende der Entscheidung am Beet.
    // Woher das Beet sein Wasser bekommt, über dem Balken der Bodenreserve. Jede Fassung nennt den Wert des Balkens, auch unter Glas
    // und bei Regen. Früher stand dort „Unter Glas   ·   kein direkter Regen“ über einem Balken ohne Zahl (BP-105.06).
    internal static string WaterSource(bool glass,bool rain,int reserve)=>glass?$"Unter Glas ohne Regen  ·  Bodenreserve {reserve} %":  // ↳ Engere Abstände, damit die Zeile in 16 Punkten passt.
        rain?$"Regen bewässert   ·   Bodenreserve {reserve} %":$"Freiland   ·   Bodenreserve {reserve} %";  // ↳ Für das Beetfenster und die Lesbarkeitsprobe.
    ((bool,bool,int) Key,string? Text) waterSource;  // ↳ Text über dem Balken, neu nur bei anderem Ort, Wetter oder Wert.
    internal (int Id,BedSigns Signs) InspectorSigns;  // ↳ Der zuletzt gezeichnete Befund gehört genau zur ausgewählten Fläche.
    static int IconWidth(BedSigns state,bool water)=>20*(water?(state.Dry||state.Soggy?1:0):(state.Ready?1:0)+(state.Cross?1:0));  // ↳ Für jedes sichtbare Zeichen einen eigenen Platz vorsehen.
    void BedIcons(BedSigns state,bool water,float x,float y,Color color){  // ↳ Feste Linien in derselben Skalierung wie die Schrift, auch bei reduzierter Bewegung.
        void Stroke(float a,float b,float c,float d)=>DrawLine(new(x+a,y+b),new(x+c,y+d),color,2,true);  // ↳ Die Zeichen werden in Bildschirmkoordinaten gezeichnet.
        if(water){  // ↳ Bei ungeklärtem Blattbild kein Trockenheitssymbol aus dem Aussehen ableiten.
            if(state.Soggy){  // ↳ Zwei Wellen zeigen den bestätigten Wasserstau.
                for(int row=-3;row<=3;row+=6){  // ↳ Die Wellen bleiben auch ohne Farberkennung voneinander getrennt.
                    Stroke(1,row,5,row-2);Stroke(5,row-2,12,row+2);Stroke(12,row+2,16,row);  // ↳ Zwei seitliche Kämme mit einem Tal.
                }  // ↳ Ende der Wellen.
            }else if(state.Dry){  // ↳ Ein Tropfen zeigt aktuellen Wasserbedarf.
                Stroke(8,-8,3,1);Stroke(8,-8,13,1);  // ↳ Die Spitze weist nach oben.
                DrawArc(new(x+8,y+1),5,0,Mathf.Pi,12,color,2,true);  // ↳ Den unteren Tropfenrand abrunden.
            }  // ↳ Ende der Wasserzeichen.
            return;  // ↳ Auf der Feuchteebene keine Erntesymbole.
        }  // ↳ Ende der Messanzeige.
        if(state.Ready){  // ↳ Ein Erntekorb kennzeichnet den möglichen Schnitt.
            Stroke(1,-2,15,-2);Stroke(1,-2,4,6);Stroke(4,6,12,6);Stroke(12,6,15,-2);  // ↳ Korb mit flachem Boden.
            DrawArc(new(x+8,y-2),5,Mathf.Pi,Mathf.Tau,12,color,2,true);  // ↳ Bogenhenkel über dem Korbrand.
            x+=20;  // ↳ Für eine gleichzeitig bestehende Kreuzung weiter nach rechts rücken.
        }  // ↳ Ende der Erntereife.
        if(state.Cross){  // ↳ Ein gegabelter Zweig erinnert an beide Eltern der Saat.
            Stroke(8,7,8,0);Stroke(8,0,3,-5);Stroke(8,0,13,-5);  // ↳ Die beiden Linien laufen in einem Stiel zusammen.
            DrawCircle(new(x+3,y-5),2.5f,color);DrawCircle(new(x+13,y-5),2.5f,color);  // ↳ Beide Eltern als deutliche Endpunkte zeigen.
        }  // ↳ Ende des Kreuzungszeichens.
    }  // ↳ Ende der gemeinsamen Symbolzeichnung.
    ParasolLoad? shownWind;  // ↳ Enthält nur die zuletzt in der geöffneten Schirmkarte gezeichnete Schätzung.
    internal ParasolLoad? WindLoad=>App.Panel=="info"&&App.TerracePart==ChairFinish.Parasol?shownWind:null;  // ↳ Die Bedienprobe liest dieselben Werte wie der Spieler.
    string windHint="";  // ↳ Speichert nur die auf der aktuellen Karte gezeigte Empfehlung.
    internal string WindHint=>WindLoad.HasValue?windHint:"";  // ↳ Die Empfehlung ist als Text und unabhängig von der Warnfarbe erkennbar.
    void ParasolControls(Site site,Func<bool> current){  // ↳ Dieselbe Bedienung gilt am Tisch und auf der Wiese.
        bool folded=site.ChairColours.Folded;  // ↳ Die gespeicherte Stellung bestimmt die nächste Aktion.
        var load=V.ParasolWind(site);shownWind=load;  // ↳ Die örtliche Böe am aktuellen Mast genau einmal für alle Zeilen abfragen.
        bool caution=folded?load.OpenMoment>=load.Limit:load.Recommended;  // ↳ Beim geschlossenen Schirm zählt vor dem Öffnen der Vergleich bei derselben Böe.
        windHint=folded?(caution?"Gefaltet lassen · starke Böe":"Gefaltet · kleinere Windfläche"):  // ↳ Die Warnung bleibt auch nach dem Zuklappen verständlich.
            caution?"Offen · Zuklappen empfohlen":"Offen · große Dachfläche";  // ↳ Die Entscheidung über die Stellung trifft immer der Spieler.
        string? foldBlock=folded?null:V.VaseFoldBlock(site,site.ChairColours with{Folded=true});  // ↳ Vor dem Zuklappen die Stellung der Vase berücksichtigen.
        if(foldBlock!=null)windHint="Vase abholen oder Schirm versetzen";  // ↳ Den Grund auch ohne Mauszeiger am Schirm anzeigen.
        string action=folded?"Aufspannen":"Zuklappen";  // ↳ Das Angebot bezeichnet die nächste Stellung, die Anzeige darunter die aktuelle.
        Button(Left,414,Span,42,action,()=>{  // ↳ Ein Klick ändert die Stellung ohne Farbauftrag oder Kauf.
            if(!current()){App.Tell("Wähle den Schirm erneut.");return;}  // ↳ Eine alte Taste darf keinen anderen Schirm bedienen.
            App.Act(V.FoldParasol(site,!folded));  // ↳ Auch ein zweiter Klick verlangt noch die gezeigte Ausgangslage.
        },blocked:foldBlock,primary:load.Recommended,size:17,control:action,advice:folded?"Kostenlos öffnen. Prüfe vorher die Windlast.":"Kostenlos schließen. Der Platz zum Öffnen bleibt reserviert.");  // ↳ Keine stillschweigende Verschiebung des Straußes.
        Box(Left,467,Span,148,Pine,12);  // ↳ Fünf kurze Zeilen lassen Platz für den Rückweg und das Kennzeichen.
        T(WindHint,Left+12,488,Span-24,17,caution?Ochre:Mint);  // ↳ Die Stellung und die Empfehlung sind zugleich sichtbar.
        T($"Böe {Speed(load.Gust)} · Kraft {Metric(load.Force)} N",Left+12,516,Span-24,16,Milk);  // ↳ Böengeschwindigkeit und Windkraft haben unterschiedliche Einheiten.
        T($"Kippmoment ca. {Metric(load.Moment)} Nm",Left+12,541,Span-24,16,Milk);  // ↳ Das geschätzte Moment gilt für die gerade sichtbare Stellung.
        T($"Modellvergleich {Metric(load.Limit)} Nm",Left+12,566,Span-24,16,Milk);  // ↳ Der Vergleichswert ist eine Spielannahme, keine Sicherheitsgrenze.
        T(folded?$"Offen ca. {Metric(load.OpenMoment)} Nm · F1":"Spielschätzung · Hilfe mit F1",Left+12,593,Span-24,15,caution?Ochre:Milk);  // ↳ Vor dem Aufspannen den Einfluss der größeren Fläche einschätzen.
    }  // ↳ Ende der Windanzeige.
    Site? aislePlan;  // ↳ Pro ausgewähltem Haus einen Entwurf halten, auch wenn gerade ein Weg läuft.
    int aisleCm;  // ↳ Gewünschter Abstand hinter der Tür in ganzen Zentimetern.
    void GlassAccess(Site house,float y){  // ↳ Der Arbeitsbereich über der Zeile bleibt für Saat und Pflege erhalten.
        int? target=V.AisleTarget(house.Id);  // ↳ Beim Laden den tatsächlichen Auftrag zeigen.
        if(!ReferenceEquals(aislePlan,house)){aislePlan=house;aisleCm=target is >0?target.Value:188;}  // ↳ Hausmitte als Ausgangslage.
        RangeField("glass.aisle","Mittelgang",Left,y,Span,aisleCm,Valley.AisleMin,Valley.AisleMax,cm=>aisleCm=cm,"cm",  // ↳ Regler und genaue Eingabe setzen nur den Entwurf.
            hint:"Abstand hinter der Schiebetür. Die Arbeitstische bleiben frei. Erst mit Betreten oder Weitergehen setzt du dich in Bewegung.");  // ↳ Am Ausgang bleibt der Hof frei zugänglich.
        string? reason=V.AisleBlock(house);  // ↳ Sperrgrund mit demselben Ziel wie der später ausgeführte Befehl.
        Button(Left,y+44,target==null?Span:169,40,target==null?"Gewächshaus betreten":"Weitergehen",()=>{  // ↳ Auch bei einer belegten Kultur den freien Gang anbieten.
            if(App.Act(V.VisitGlass(house,aisleCm)))App.Focus(house);  // ↳ Die Karte bleibt zur Wahl einer zweiten Stelle geöffnet.
        },blocked:reason??(target==aisleCm?"Dieses Ziel ist schon gewählt.":null),size:16,control:"Gang betreten",  // ↳ Mehrfachklicks erzeugen keinen zweiten Weg.
            advice:"Du kannst zwischen den Arbeitstischen stehen bleiben. Der Rundgang gießt und erntet nichts.");  // ↳ Spielerisch von der Pflege unterscheiden.
        if(target!=null)Button(Left+177,y+44,170,40,target==0?"Auf dem Rückweg":"Hinausgehen",()=>App.Act(V.VisitGlass(house,0)),  // ↳ Den aktuellen Ort bis zum Erreichen der Tür erhalten.
            blocked:target==0?"Du gehst bereits hinaus.":null,size:16,control:"Gang verlassen",advice:"Durch die Schiebetür zum Eingang zurückgehen.");  // ↳ Nur für das tatsächlich besuchte Haus.
    }  // ↳ Ein Schließen der Karte ändert die Zielwahl im Auftrag nicht.
    Site? cupTable;bool tealCup,missedCup,cupDirty;  // ↳ Eine Vorschau ist an exakt eine Tischkarte gebunden.
    internal CupSpot? CupDraft{get;private set;}  // ↳ Die Lage bleibt bis zur ausdrücklichen Bestätigung ein Entwurf.
    internal void OpenCup(Site table,bool teal){  // ↳ Weltklick und Tischkarte öffnen dasselbe Einzelstück.
        if(App.Panel!="info"||App.TerracePart!=ChairFinish.Table||!ReferenceEquals(App.Target,table)||table.ChairColours.InStore(ChairFinish.Table))return;  // ↳ Nichts aus dem Lager oder einer veralteten Karte bearbeiten.
        DismissEdit();ClearCursor();cupTable=table;tealCup=teal;CupDraft=table.ChairColours.Cup(teal);missedCup=false;cupDirty=false;  // ↳ Mit der bestätigten Position beginnen.
    }  // ↳ Ende des Kartenwechsels.
    internal bool CloseCup(){  // ↳ Zu genau diesem Tisch zurückkehren.
        if(cupTable==null)return false;  // ↳ Kein anderer Handgriff wird abgebrochen.
        View.ShowChair(null,null);cupTable=null;CupDraft=null;cupDirty=false;DismissEdit();ClearCursor();return true;  // ↳ Die Vorschau durch das tatsächliche Modell ersetzen.
    }  // ↳ Ende der Rückkehr.
    void PreviewCup(CupSpot? next){  // ↳ Alle Eingaben führen zur selben Prüfung.
        if(CupDraft==null)return;  // ↳ Nach dem Schließen keine Werte mehr übernehmen.
        missedCup=next==null;CupDraft=next??CupDraft;cupDirty=true;  // ↳ Einen Fehlklick nicht auf die Tischkante verschieben.
    }  // ↳ Ende der Entwurfsänderung.
    internal void PlaceCupAt(Vector2 cursor){  // ↳ Die gemeinsame Tischfläche für die Wahl mit der Maus nutzen.
        if(cupTable==null||CupDraft is not {} spot)return;  // ↳ Nur bei geöffneter Einzelansicht stellen.
        PreviewCup(View.VasePoint(cupTable,cursor) is {} p&&Math.Abs(p.X)<=.3755f&&Math.Abs(p.Y)<=.3755f?spot with{Xmm=(int)Math.Round(p.X*1000),Zmm=(int)Math.Round(p.Y*1000)}:null);  // ↳ Den Winkel beim Verschieben unverändert lassen.
    }  // ↳ Ende der Lagewahl.
    bool CupCard(Site table){  // ↳ Die ausgewählte Tasse mit Untertasse und Henkel anzeigen.
        if(CupDraft is not {} spot)return false;  // ↳ Ohne Auftrag zur normalen Tischansicht.
        if(!ReferenceEquals(table,cupTable)){CloseCup();return false;}  // ↳ Keine fremde Änderung überschreiben.
        bool teal=tealCup;string? reason=missedCup?"Klicke auf die freie Tischplatte.":V.CupBlock(table,teal,spot);  // ↳ Die spätere Zusage verwendet denselben Sperrgrund.
        if(cupDirty){  // ↳ Auch mehrere Eingaben pro Bild brauchen nur eine Modellvorschau.
            var layout=table.ChairColours;  // ↳ Die ungewählte Tasse bleibt an ihrem Platz.
            View.ShowChair(table,reason==null?layout.WithCup(teal,spot):layout);cupDirty=false;  // ↳ Keine Überschneidung im Modell zeigen.
        }  // ↳ Ende des Modellwechsels.
        Side($"Terrasse #{table.Id} · Gartentisch",teal?"Tasse Petrol":"Tasse Creme",623);  // ↳ Die Farbe benennt das Stück auch nach einem Platztausch.
        T("Mit Untertasse · auf Tischplatte klicken",Left,235,Span,16,Green);  // ↳ Keine der beiden Komponenten zurücklassen.
        T("Millimeter ab Tischmitte",Left,265,Span,15,Ink);  // ↳ In der Ausrichtung des jeweiligen Tisches messen.
        void Change(Func<CupSpot,CupSpot> change){if(CupDraft is {} current&&tealCup==teal&&ReferenceEquals(cupTable,table))PreviewCup(change(current));}  // ↳ Nur noch aktuelle Reglerwerte annehmen.
        RangeField("cup.x","Quer",Left,298,Span,spot.Xmm,-375,375,x=>Change(p=>p with{Xmm=x}),"mm",hint:"Ab der Mitte nach rechts positiv.");  // ↳ Die örtliche Querrichtung einstellen.
        RangeField("cup.z","Tiefe",Left,346,Span,spot.Zmm,-375,375,z=>Change(p=>p with{Zmm=z}),"mm",hint:"Ab der Mitte zum vorderen Rand positiv.");  // ↳ Die örtliche Tiefe ändern.
        RangeField("cup.turn","Henkel",Left,394,Span,spot.Degrees,0,359,a=>Change(p=>p with{Degrees=a}),"°",hint:"Drehung ab der ursprünglichen Henkellage.");  // ↳ Die Tasse um ihre Mitte drehen.
        Button(Left,452,Span,40,"Originalplatz zeigen",()=>PreviewCup(teal?CupSpot.Teal:CupSpot.Cream),size:16,control:"Tasse zurücksetzen");  // ↳ Den anderen Teller niemals automatisch verrücken.
        Hint(reason??"Kostenlos. Beim Versetzen bleibt die Tasse auf dem Tisch.",Left,523,Span,reason==null?Green:Rust,16,22);  // ↳ Abstand und Kosten vor der Freigabe zeigen.
        Button(Left,638,153,43,"Zum Tisch",()=>CloseCup(),size:16,control:"Tasse abbrechen");  // ↳ Abbruch ohne Umbuchung.
        Button(Left+161,638,186,43,"Übernehmen",()=>{  // ↳ Nur diese gezeigte Stellung freigeben.
            if(CupDraft==spot&&!missedCup&&tealCup==teal&&ReferenceEquals(cupTable,table)&&App.Act(V.MoveCup(table,teal,spot)))CloseCup();  // ↳ Farbe, Tisch und Lage gemeinsam prüfen.
        },blocked:reason,primary:true,size:16,control:"Tasse übernehmen");  // ↳ Keine Tasse doppelt bewegen.
        return true;  // ↳ Nur die eigene Karte anzeigen.
    }  // ↳ Ende der Tassenkarte.
    Site? vaseTable;Bouquet? vaseBefore;bool missedVase;  // ↳ Die Vorschau kennt genau eine Terrasse und ihren aktuellen Strauß.
    internal VaseSpot? VaseDraft{get;private set;}  // ↳ Keine Eingabe aus der Karte in den Spielstand übernehmen.
    internal void OpenVase(Site site){  // ↳ Aus Tischkarte und Welt dieselbe Einzelansicht öffnen.
        if(App.Panel!="info"||App.TerracePart!=ChairFinish.Table||!ReferenceEquals(App.Target,site)||S.Bouquet is not {Phase:BouquetPhase.Vase} bunch||bunch.Terrace!=site.Id)return;  // ↳ Nur eine aufgestellte Vase ist beweglich.
        DismissEdit();ClearCursor();vaseTable=site;vaseBefore=bunch;VaseDraft=bunch.Spot??VaseSpot.Original;missedVase=false;  // ↳ Vom bisherigen Standort aus beginnen.
    }  // ↳ Ende der Auswahl.
    internal bool CloseVase(){  // ↳ Beim Abbruch die tatsächliche Position wieder zeigen.
        if(vaseTable is not {} table)return false;  // ↳ Kein Eingriff in andere Ansichten.
        if(S.Bouquet is {} actual&&actual.Terrace==table.Id&&ReferenceEquals(V.By(table.Id),table))View.ShowVase(table,actual.Spot??VaseSpot.Original);  // ↳ Auch nach einer Übernahme gilt die tatsächliche Lage.
        vaseTable=null;vaseBefore=null;VaseDraft=null;missedVase=false;DismissEdit();ClearCursor();return true;  // ↳ Die Tischkarte bleibt nach Abbruch erreichbar.
    }  // ↳ Ende der Rückkehr.
    void PreviewVase(VaseSpot? next){  // ↳ Nur ein gültiger Entwurf erscheint auf dem Tisch.
        if(vaseTable is not {} table||vaseBefore is not {} flowers||VaseDraft==null)return;  // ↳ Kein später Reglerwert nach dem Schließen.
        missedVase=next==null;VaseDraft=next??VaseDraft;  // ↳ Bei einem Fehlklick die Werte behalten und die Zusage sperren.
        View.ShowVase(table,next!=null&&V.VaseBlock(table,flowers,next)==null?next:flowers.Spot??VaseSpot.Original);  // ↳ Das Modell folgt nur einer erlaubten Stelle.
    }  // ↳ Ende des Entwurfs.
    internal void PlaceVaseAt(Vector2 cursor){  // ↳ Die echte Projektionsfläche gilt auch am versetzten Tisch.
        if(VaseDraft is not {} spot||vaseTable is not {} table)return;  // ↳ Die Karte wurde bereits geschlossen.
        PreviewVase(View.VasePoint(table,cursor) is {} p?spot with{Xmm=(int)Math.Round(p.X*1000),Zmm=(int)Math.Round(p.Y*1000)}:null);  // ↳ Den getroffenen Millimeter ohne Raster übernehmen.
    }  // ↳ Ende der Mauswahl.
    bool VaseCard(Site site){  // ↳ Nur die Vase verändern, nicht das zugehörige Möbel.
        if(VaseDraft is not {} spot||vaseBefore is not {} before)return false;  // ↳ Normale Tischkarte ohne Entwurf.
        if(!ReferenceEquals(site,vaseTable)||!ReferenceEquals(S.Bouquet,before)){CloseVase();return false;}  // ↳ Verwelkte Stiele und neue Tischlagen verwerfen die alte Freigabe.
        string? reason=missedVase?"Klicke auf die freie Tischplatte.":V.VaseBlock(site,before,spot);  // ↳ Die Anzeige verwendet dieselbe Prüfung wie die Übernahme.
        Side($"Terrasse #{site.Id} · Gartentisch","Vase stellen",623);  // ↳ Die Bindung zum Tisch eindeutig benennen.
        T($"{before.Length} × {Product(before.K)}",Left,231,Span,18,Green,false,true);  // ↳ Die noch vorhandenen Stiele ausweisen.
        T("Klicke auf die Platte oder gib Millimeter ein.",Left,265,Span,15,Ink);  // ↳ Der Nullpunkt ist die Mitte der Tischplatte.
        void Change(Func<VaseSpot,VaseSpot> change){if(VaseDraft is {} current&&ReferenceEquals(vaseBefore,before))PreviewVase(change(current));}  // ↳ Auch unmittelbar aufeinanderfolgende Zahlen übernehmen.
        RangeField("vase.x","Quer",Left,298,Span,spot.Xmm,-410,410,x=>Change(p=>p with{Xmm=x}),"mm",hint:"Ab der Mitte nach rechts positiv.");  // ↳ Den örtlichen Abstand zur Mitte angeben.
        RangeField("vase.z","Tiefe",Left,346,Span,spot.Zmm,-410,410,z=>Change(p=>p with{Zmm=z}),"mm",hint:"Ab der Mitte zum vorderen Tischrand positiv.");  // ↳ Bei Drehung bleibt die lokale Tiefe erhalten.
        RangeField("vase.turn","Winkel",Left,394,Span,spot.Degrees,0,359,a=>Change(p=>p with{Degrees=a}),"°",hint:"Die Vase am gewählten Platz drehen.");  // ↳ Die Blüten mitdrehen.
        Button(Left,452,Span,40,"Originalplatz zeigen",()=>PreviewVase(VaseSpot.Original),size:16,control:"Vase zurücksetzen");  // ↳ Auch die Rücknahme ist zunächst eine Vorschau.
        Hint(reason??"Kostenlos. Die Vase bleibt beim Versetzen auf diesem Tisch.",Left,523,Span,reason==null?Green:Rust,16,22);  // ↳ Gescheiterte und zulässige Positionen unterscheiden.
        Button(Left,638,153,43,"Zum Tisch",()=>CloseVase(),size:16,control:"Vase abbrechen");  // ↳ Ohne Umstellen zur Karte zurückkehren.
        Button(Left+161,638,186,43,"Übernehmen",()=>{  // ↳ Nur diese gezeigte Position bestätigen.
            if(VaseDraft==spot&&!missedVase&&ReferenceEquals(vaseBefore,before)&&App.Act(V.MoveVase(site,before,spot)))CloseVase();  // ↳ Eine zwischenzeitlich veränderte Lage bleibt unberührt.
        },blocked:reason,primary:true,size:16,control:"Vase übernehmen");  // ↳ Keine Zahlung und kein zusätzlicher Transportauftrag.
        return true;  // ↳ Keine weiteren Karten über die Vorschau zeichnen.
    }  // ↳ Ende der Vasenkarte.
    void TableOrPot(Site site,int part,Func<bool> current){  // ↳ Ort, Nutzung und Aussehen gelten für das gewählte Stück.
        var place=V.FurnitureLocation(site,part);  // ↳ Die Karte folgt dem Modell.
        T($"Dein Hof · Terrasse {site.Id} · {TableSide(part)}",Left,431,Span,16,Green);  // ↳ Eine zweite gleichnamige Pflanze bleibt unterscheidbar.
        T($"Standort {place.X:0.00} / {place.Z:0.00} m · {place.Degrees}°",Left,461,Span,16,Ink);  // ↳ Fläche und aktuelle Drehung im Garten.
        if(part!=ChairFinish.Table){  // ↳ Bei den bepflanzten Kübeln entfällt die Tischbedienung.
            Hint("Die Bepflanzung bleibt beim Versetzen erhalten. Der Anstrich ändert nur den ausgewählten Kübel.",Left,508,Span,Fade,16,22);return;  // ↳ Keine erfundene Ernte aus Zierpflanzen.
        }  // ↳ Die Vase folgt dem Tisch automatisch.
        bool collect=V.TableFlowers(site.Id)!=null;  // ↳ Auch teilweise verwelkte Sträuße können zurück.
        string? blocked=V.Busy?"Beende zuerst die laufende Arbeit.":collect?null:S.Bouquet?.Phase!=BouquetPhase.Bound?"Binde zuerst einen Strauß im Handel.":Valley.VaseLanding(site);  // ↳ Vor einer Lieferung den Platz zwischen den beiden Tassen prüfen.
        bool shown=collect&&S.Bouquet is {Phase:BouquetPhase.Vase};  // ↳ Die Vase nur vor dem Abholen verstellen.
        Button(Left,483,shown?195:Span,41,collect?"Strauß zurückholen":"Strauß aufstellen",()=>{  // ↳ Die Lieferwege auf der Tischkarte erhalten.
            if(current())App.Act(collect?V.CollectBouquet(site.Id):V.PlaceBouquet(site.Id));  // ↳ Der tatsächliche Weg führt zum freien Tisch.
        },blocked:blocked,size:17,control:"Tischvase",advice:"Strauß zwischen Haus und Tisch tragen. Die Haltbarkeit bleibt gleich.");  // ↳ Keine zweite Ware.
        if(shown)Button(Left+202,483,145,41,"Vase stellen",()=>{if(current())OpenVase(site);},blocked:blocked,size:15,control:"Vase stellen",advice:"Vase auf dieser Tischplatte verschieben und drehen.");  // ↳ Der Tastenweg bleibt auch unter dem Schirm möglich.
        else Hint(blocked??"Der Tisch nimmt Geschirr und Vase mit.",Left,539,Span,Fade,15,18);  // ↳ Die Lieferbedingung vor dem Start erklären.
        Button(Left,579,169,39,"Tasse Creme",()=>{if(current())OpenCup(site,false);},size:16,control:"Tasse Creme");  // ↳ Die helle Tasse über ihre eigene Karte öffnen.
        Button(Left+177,579,170,39,"Tasse Petrol",()=>{if(current())OpenCup(site,true);},size:16,control:"Tasse Petrol");  // ↳ Die dunkle Tasse unabhängig von der Lage auswählen.
    }  // ↳ Zur Terrasse führt der gemeinsame Rückweg der Einzelkarte.
    void PieceCard(Site site,int part){  // ↳ Die Einzelkarte bietet ausschließlich Aktionen für das getroffene Möbelstück.
        if(part==ChairFinish.Table&&CupCard(site))return;  // ↳ Nach dem Umstellen direkt zurück zur Tischkarte.
        if(part==ChairFinish.Table&&VaseCard(site))return;  // ↳ Von der Vase führt der Rückweg immer zuerst zum Tisch.
        bool shade=part==ChairFinish.Parasol;var finish=site.ChairColours;  // ↳ Nur die wirksame Ausstattung dieser Terrasse anzeigen.
        string title=PartLabel(site,part);var mark=V.MarkOf(site.Id,part);  // ↳ Ein eigener Name gehört immer zum selben Stück.
        bool outside=finish.Garden(part)!=null;  // ↳ Die Zuordnung gilt für genau dieses Stück, unabhängig von den anderen beiden Plätzen.
        bool seat=part is 1 or 2;string kind=shade?"Schirm":seat?"Stuhl":part==ChairFinish.Table?"Tisch":"Kübel";  // ↳ Nur die Art steht in der Kopfzeile, der Name ist frei.
        bool stored=finish.InStore(part);  // ↳ Dieselbe Einzelkarte begleitet das Stück zwischen Lager und Hof.
        Side((stored?"Möbellager":outside?"Garten":"Terrasse")+" · "+kind,"",622);  // ↳ Die Schirmkarte nutzt für Last und Stellung denselben Platz wie der Stuhl für seine Pausenwahl.
        int inset=mark==null?0:30;  // ↳ Das Symbol verschiebt nur den Schriftbeginn.
        if(mark!=null)MarkIcon(Left+11,181,mark.Shape,mark.Colour);  // ↳ Form und Farbe bleiben auch bei gleichem Namen unterscheidbar.
        T(title,Left+inset,181,Span-inset,mark==null?25:18,Ink,false,true);  // ↳ Lange Eigennamen erhalten eine kleinere Schrift.
        Box(Left,223,Span,65,Pine,12);  // ↳ Auf dunklem Grund sind die tatsächlichen Farbmuster gut erkennbar.
        if(shade){  // ↳ Die zehn Stoffbahnen entsprechen der aktuellen Schirmgestaltung.
            var style=finish.Style(site.Id);  // ↳ Auch bisher ungefärbte Schirme haben eine eindeutige Grundfarbe.
            T("Stoff",Left+13,242,205,16,Milk);T("Mast",Left+272,242,64,16,Milk);  // ↳ Den Holzton vom Stoff unterscheiden.
            for(int i=0;i<10;i++)WoodSample(Left+22+24*i,268,style.Colour(i));  // ↳ Das Bahnmuster in derselben Reihenfolge wie am Modell zeigen.
            WoodSample(Left+291,268,finish.Sample(part,ChairPart.Mast,site.Id));  // ↳ Die Farbe des Masts bleibt unabhängig.
        }else if(part==ChairFinish.Table){  // ↳ Platte und Fuß getrennt vergleichen.
            WoodSample(Left+23,255,finish.Sample(part,ChairPart.Platte,site.Id));T("Platte",Left+44,255,122,17,Milk);  // ↳ Lasur.
            WoodSample(Left+194,255,finish.Sample(part,ChairPart.Fuß,site.Id));T("Fuß",Left+215,255,119,17,Milk);  // ↳ Metall.
        }else if(!seat){  // ↳ Nur die ausgewählte Keramik anzeigen.
            WoodSample(Left+23,255,finish.Sample(part,ChairPart.Keramik,site.Id));T("Keramik · "+TableSide(part),Left+44,255,270,17,Milk);  // ↳ Blätter und Blüten behalten ihre Farbe.
        }else{
            WoodSample(Left+23,255,finish.Sample(part,ChairPart.Sitzfläche,site.Id));T("Sitzfläche",Left+44,255,126,17,Milk);  // ↳ Die Sitzlatten haben ihren eigenen Anstrich.
            WoodSample(Left+194,255,finish.Sample(part,ChairPart.Gestell,site.Id));T("Gestell",Left+215,255,119,17,Milk);  // ↳ Der Rahmen kann getrennt davon gestaltet werden.
        }  // ↳ Ende der Materialanzeige.
        bool Current()=>App.Panel=="info"&&App.TerracePart==part&&ReferenceEquals(App.Target,site);  // ↳ Kein alter Klick darf ein zwischenzeitlich anderes Möbelstück bearbeiten.
        if(stored){  // ↳ Im Lager gibt es keine Benutzung, Windmessung oder unsichtbare Lackierung.
            shownWind=null;  // ↳ Veraltete Werte der Schirmkarte verwerfen.
            var back=App.TableReturn(site,part);  // ↳ Der frühere Platz kann inzwischen gesperrt sein.
            T("Eingelagert",Left,317,Span,21,Ink);  // ↳ Der Standort bleibt auch ohne Farbe eindeutig.
            Hint("Farbe und Kennzeichen bleiben erhalten. Beide Stellplätze sind kostenlos.",Left,353,Span,Fade,16,22);  // ↳ Kein Zweitkauf.
            Button(Left,433,Span,44,"Zurückstellen",()=>{if(Current()&&App.Act(V.PlaceGardenFurniture(site,part,null),true))App.InspectPiece(site.Id,part,true);},blocked:back.Ok?null:back.Message,size:17,control:"Zurückstellen",advice:"Zurück an den Platz auf deiner Terrasse.");  // ↳ Bei geänderter Lage erneut prüfen.
            Button(Left,488,Span,44,"Frei stellen",()=>{if(Current())App.BeginGardenMove(site,part);},size:17,control:"Frei stellen",advice:"Im Garten platzieren. Abbrechen lässt das Stück im Lager.");  // ↳ Verwendet dieselbe Platzprüfung wie der Umzug.
            Hint("Hofsuche · Eingelagert oder den eigenen Namen eingeben.",Left,550,Span,Fade,16,21);  // ↳ Die Suche beruht auf der dauerhaften Kennung.
            Button(Left,628,Span,41,"Kennzeichen",()=>{if(Current())OpenMark(site.Id,part);},size:17);  // ↳ Auch im Lager lassen sich gleichartige Stücke benennen.
            LinkButton(Left,679,Span,41,"Zur Terrasse",()=>{if(Current())App.Inspect(site.Id,true);},size:17);  // ↳ Direkter Rückweg zum Besitzer.
            return;  // ↳ Keine weiteren Stellplatzaktionen.
        }
        Button(Left,304,Span,46,"Gestalten",()=>{  // ↳ Die Vorschau öffnet das gewählte Stück direkt.
            if(!Current())return;ClearCursor();SelectChair(site,part,shade?ChairPart.Stoff:seat?ChairPart.Sitzfläche:part==ChairFinish.Table?ChairPart.Platte:ChairPart.Keramik);  // ↳ Beim Schirm mit dem Stoff und beim Stuhl mit dem Sitz beginnen.
        },control:kind+" gestalten",advice:"Farbe und Kosten vor dem Auftrag prüfen.");  // ↳ Die markierte Hauptaktion bleibt bei starkem Wind dem Zuklappen vorbehalten.
        bool occupied=seat&&V.OccupiedChair(site)==part;  // ↳ Die Null für einen freien Tisch bezeichnet niemals einen belegten Schirm.
        if(outside){  // ↳ Am Gartensitz und am freistehenden Schirm gilt derselbe Rückweg.
            var back=App.TableReturn(site,part);  // ↳ Am Tisch muss auch für das zurückkehrende Dach Platz sein.
            Button(Left,361,169,42,part>=ChairFinish.Table?"Zurückstellen":"Zum Tisch",()=>{if(Current()&&App.Act(V.PlaceGardenFurniture(site,part,null),true))App.InspectPiece(site.Id,part,true);},  // ↳ Nur das gewählte Stück kehrt unmittelbar zum Tisch zurück.
                blocked:back.Ok?null:back.Message,size:16,control:part>=ChairFinish.Table?"Zurückstellen":"Zum Tisch",advice:"Kostenlos an den ursprünglichen Platz zurückstellen.");  // ↳ Kein Abbau und keine Neubuchung.
        }else if(seat)Button(Left,361,169,42,occupied?"Nur Vorschau":"Stuhl stellen",()=>{if(Current())SelectChairMove(site,part);},size:16,control:"Stuhl stellen",advice:occupied?"Erst nach der Pause kannst du diesen Stuhl verschieben.":"Diesen Stuhl am Tisch verschieben und drehen.");  // ↳ Die Feineinstellung am Tisch bleibt den Stühlen vorbehalten.
        bool full=!seat&&!outside;  // ↳ Am Tisch braucht der Schirm noch keinen Rückweg.
        Button(full?Left:Left+177,361,full?Span:170,42,"Frei stellen",()=>{if(Current())App.BeginGardenMove(site,part);},blocked:occupied?"Beende zuerst die Pause auf diesem Stuhl.":null,  // ↳ Der Schirm bekommt keine künstliche Pausensperre.
            size:16,control:"Frei stellen",advice:"Auf der Wiese platzieren, ziehen und drehen. Erst Platzieren bestätigt den neuen Ort.");  // ↳ Erneutes Versetzen beginnt am bestehenden Standort.
        if(shade)ParasolControls(site,Current);
        else if(!seat)TableOrPot(site,part,Current);  // ↳ Tische und Kübel bieten keine Sitzpause an.  // ↳ Nur ein Schirm kann aufgespannt werden.
        else{  // ↳ Beide Stühle behalten ihre eigenen Pausenaktionen.
            bool chosen=part==(finish.SecondChair==true?2:1);var reason=V.PauseChairBlock(site);  // ↳ Nur ein Stuhl hat eine persönliche Pausenwahl.
            var block=V.PauseHereBlock(site,part);  // ↳ Der Auftrag prüft dieselben Bedingungen noch einmal beim Klick.
            Button(Left,414,Span,42,"Hier sitzen",()=>{if(Current())App.Act(V.PauseHere(site,part));},blocked:block,primary:block==null,size:17,control:"Hier sitzen",advice:"Einmal hier sitzen. Dein Pausenplatz bleibt gleich.");  // ↳ Nur der ausdrücklich angeklickte Stuhl erhält einen Auftrag.
            T(block==null?V.RestEffect():$"Pause · {Valley.PauseMinutes} Minuten",Left,478,Span,16,block==null?Green:Fade);  // ↳ Nur eine mögliche Pause zeigt den errechneten Nutzen aus derselben Vorschau wie das Kontextmenü.
            Hint(block??"Nur diesmal. Dein Pausenplatz bleibt gleich.",Left,502,Span,block==null?Fade:Rust,16,21);  // ↳ Auch ohne Mauszeiger bleibt der konkrete Sperrgrund sichtbar.
            ChoiceButton(Left,544,Span,42,"Als Pausenplatz",()=>{  // ↳ Diese Wahl merkt den Stuhl ohne einen Weg zu starten.
                if(!Current())return;var result=V.SetPauseChair(site,part);  // ↳ Vor der Änderung prüft der Kern erneut die Belegung.
                App.Act(result.Ok?result with{Message="Pausenplatz · "+title}:result);  // ↳ Die Rückmeldung verwendet denselben Namen wie die Einzelkarte.
            },blocked:reason,selected:chosen,size:17,advice:"Für künftige Pausen merken, ohne loszugehen.");  // ↳ Die bisherige Sperre schützt eine laufende Pause.
            T(chosen?"Dein bevorzugter Pausenplatz.":"Für spätere Pausen merken.",Left,606,Span,16,chosen?Green:Fade);  // ↳ Die persönliche Wahl bezeichnet auch auf der Wiese weiterhin denselben Stuhl.
        }  // ↳ Ende der Stuhlaktionen.
        const int y=628;  // ↳ Beide Karten enden an denselben sichtbaren Rückwegen.
        Button(Left+177,y,170,41,"Einlagern",()=>{  // ↳ Nur dieses Stück abstellen, die übrigen bleiben nutzbar.
            if(Current()&&App.Act(V.StoreFurniture(site,part),true))App.InspectPiece(site.Id,part,false);  // ↳ Die Lagerkarte bietet sofort beide Rückwege an.
        },blocked:V.StoreFurnitureBlock(site,part),size:16,control:"Einlagern",advice:"Kostenlos ins Möbellager legen. Über die Hofsuche wieder aufstellen.");  // ↳ Die Belegung wird bei Ausführung erneut kontrolliert.
        Button(Left,y,169,41,"Kennzeichen",()=>{if(Current())OpenMark(site.Id,part);},size:17,advice:"Name und Zeichen für dieses Stück ändern.");  // ↳ Die Kennzeichnung betrifft genau dieses Teil.
        LinkButton(Left,y+51,Span,41,"Zur Terrasse",()=>{if(Current())App.Inspect(site.Id,outside);},size:17);  // ↳ Von beiden frei stehenden Möbelarten führt der Rückweg zum ursprünglichen Tisch.
    }  // ↳ Ende der Einzelkarte.
    internal Site? FenceDraft {get;private set;}  // ↳ Die angeklickte Strebe bleibt während des gesamten Entwurfs der Bezugspunkt.
    Site[] fenceSource=[],fenceTarget=[];  // ↳ Die Welt zeigt nur die verbliebenen Teile und den zugehörigen Versatz.
    Cell fenceStep;Cell? fenceDrag;  // ↳ Beim Ziehen bleibt der zuletzt geprüfte Zielpunkt bis zum Loslassen erhalten.
    Result fenceCheck;int fenceRevision;bool fenceBusy;  // ↳ Wegeprüfung nach Änderungen oder nach Ende einer laufenden Arbeit erneuern.
    void StartFence(Site b){  // ↳ Einstieg ausschließlich vom eigenen Inspektor aus.
        if(!ReferenceEquals(b,App.Target)||b.Fence==null)return;  // ↳ Alte Schaltflächen binden keine andere Linie.
        App.RemovePrompt=false;ClearCursor();FenceDraft=b;UpdateFence(default);  // ↳ Eine noch offene Abbaufrage verfällt beim Wechsel.
    }  // ↳ Ende von StartFence.
    void UpdateFence(Cell step){  // ↳ Nur beim Setzen des Zielpunkts eine neue Wegekarte berechnen.
        if(FenceDraft is not {} b||!ReferenceEquals(b,App.Target))return;  // ↳ Keine Eingaben aus bereits geschlossenen Fenstern übernehmen.
        fenceSource=S.Sites.Where(s=>s.Fence==b.Fence).ToArray();  // ↳ Frühere Lücken bleiben auch auf der Zeichnung leer.
        fenceStep=step;fenceDrag=null;fenceRevision=V.Revision;fenceBusy=V.Busy;  // ↳ Die Vorschau ist an den Zustand dieses Hofs gebunden.
        fenceCheck=V.CheckFenceShift(b,step,out fenceTarget);QueueRedraw();  // ↳ Zeige den ersten konkreten Sperrgrund direkt am Entwurf.
    }  // ↳ Ende von UpdateFence.
    internal bool CloseFence(){  // ↳ Abbrechen, Esc, Laden und Kartenwechsel verwerfen nur die Vorschau.
        if(FenceDraft==null)return false;  // ↳ Andere Bedienwege unverändert lassen.
        FenceDraft=null;fenceSource=fenceTarget=[];fenceDrag=null;DismissEdit();ClearCursor();return true;  // ↳ Keine gespeicherten Referenzen auf die vorige Welt.
    }  // ↳ Ende von CloseFence.
    static System.Numerics.Vector2 FenceGrip(Site selected){  // ↳ Als Griff dient die Mitte einer tatsächlich vorhandenen Strebe.
        var piece=FenceTrace.For(selected.Fence!)[selected.At];var rail=piece.Spans[piece.Spans.Count/2];  // ↳ Auch eine gebogene Strecke behält einen Punkt auf dem Holz.
        return (rail.A+rail.B)*.5f;  // ↳ Der Mittelpunkt folgt dem Verlauf statt der Meterzelle.
    }  // ↳ Ende von FenceGrip.
    internal void AimFence(Vector2 screen,bool release){  // ↳ Klicken oder ziehen bestimmt nur das Ziel der Vorschau.
        fenceDrag=null;  // ↳ Außerhalb der Welt bleibt der zuletzt geprüfte Zielpunkt bestehen.
        if(FenceDraft is not {} b||Covered(screen)||View.Ground(screen) is not {} hit)return;  // ↳ Kein Ziel hinter einem Bedienelement übernehmen.
        var grip=FenceGrip(b);var step=new Cell(Mathf.RoundToInt((hit.X-grip.X)*100),Mathf.RoundToInt((hit.Z-grip.Y)*100));  // ↳ Zentimeter relativ zum bisherigen Griff.
        if(release)UpdateFence(step);else fenceDrag=step;  // ↳ Während der Bewegung zeichnen, erst beim Loslassen auf Begehbarkeit prüfen.
    }  // ↳ Ende von AimFence.
    void FenceMarks(){  // ↳ Vorschau im Kartenraum mit unveränderter Position jedes gemeinsamen Pfostens.
        if(FenceDraft is not {} b||!ReferenceEquals(b,App.Target))return;  // ↳ Die Ansicht gehört genau einem Objekt.
        var delta=fenceDrag??fenceStep;var colour=fenceDrag!=null||delta==default?Ochre:fenceCheck.Ok?Mint:Coral;  // ↳ Eine noch ungeprüfte Position erhält keine Freigabefarbe.
        Vector2? Screen(System.Numerics.Vector2 p){  // ↳ Die Zielkontur am Boden anheben und ins Bild projizieren.
            var point=View.OnGround(new(p.X+delta.X/100f,.14f,p.Y+delta.Z/100f));  // ↳ Gleiche Zentimeter wie in der Prüfung.
            return View.Eye.IsPositionBehind(point)?null:View.Eye.UnprojectPosition(point);  // ↳ Linien hinter der Kamera auslassen.
        }  // ↳ Ende der Projektion.
        var trace=FenceTrace.For(b.Fence!);  // ↳ Auch bei vielen Abschnitten nur eine Zuordnung je Bild.
        foreach(var part in fenceSource){  // ↳ Die Vorlage kann abgebautes Holz enthalten, die Auswahl umfasst ausschließlich den Bestand.
            foreach(var rail in trace[part.At].Spans)if(Screen(rail.A) is {} a&&Screen(rail.B) is {} end)DrawLine(a,end,colour,4,true);  // ↳ Jedes vorhandene Holzstück einzeln zeichnen.
            foreach(var post in trace[part.At].Posts)if(Screen(post) is {} at)DrawCircle(at,4,Milk);  // ↳ Pfosten an der wirklichen Stelle hervorheben.
        }  // ↳ Ende der sichtbaren Streben.
        if(Screen(FenceGrip(b)) is {} centre){DrawCircle(centre,8,Pine);DrawCircle(centre,5,colour);}  // ↳ Zeigt den auf die Maus bezogenen Griff.
    }  // ↳ Ende der Vorschau.
    void FencePanel(Site selected){  // ↳ Die Zahlung bleibt unverändert, eine Übernahme erfordert eine gültige neue Lage.
        if(fenceRevision!=V.Revision||fenceBusy!=V.Busy)UpdateFence(fenceStep);  // ↳ Die laufende Simulation kann die Freigabe ändern.
        Side("Vorschau · Holzzaun","Zaunlinie versetzen",543);  // ↳ Die Vorschau ersetzt vorübergehend den Inspektor.
        Hint("Klicke auf den Boden oder ziehe den markierten Griff ans Ziel. Lücken bleiben frei.",Left,236,Span,Ink,16,22);  // ↳ Auch eine reine Korrektur über die Zahlen ist möglich.
        RangeField("fence.x","Ost",Left,315,Span,fenceStep.X,-7199,7199,x=>UpdateFence(fenceStep with{X=x}),"cm",hint:"Negative Werte verschieben den Zaun nach Westen.");  // ↳ Exakte Eingabe auf der ersten Achse.
        RangeField("fence.z","Süd",Left,366,Span,fenceStep.Z,-7199,7199,z=>UpdateFence(fenceStep with{Z=z}),"cm",hint:"Negative Werte verschieben den Zaun nach Norden.");  // ↳ Exakte Eingabe auf der zweiten Achse.
        T($"Wert bleibt {Euro.Show(fenceSource.Sum(s=>s.Price))} · Kosten 0 €",Left,440,Span,17,Ink);  // ↳ Nur die vorhandenen Preisanteile zeigen.
        Hint(fenceCheck.Message,Left,473,Span,fenceCheck.Ok?Green:Rust,16,22);  // ↳ Das Hindernis bleibt auch ohne Maus sichtbar.
        Button(Left,551,Span,37,"Ausgangslage zeigen",()=>UpdateFence(default),size:16);  // ↳ Auf die bisherige Position zurückkehren.
        Button(Left,602,130,40,"Abbrechen",()=>CloseFence(),size:16,control:"Zaunumzug abbrechen");  // ↳ Ohne Buchung oder Bewegung zum Inspektor.
        var step=fenceStep;var shown=fenceTarget;  // ↳ Bestätigung an die zuletzt gezeichnete Auswahl binden.
        Button(Left+138,602,209,40,"Zaun hierher",()=>{  // ↳ Erst dieser Klick verändert den Hof.
            if(!ReferenceEquals(FenceDraft,selected)||!ReferenceEquals(shown,fenceTarget))return;  // ↳ Kein Doppelklick und keine veraltete Vorschau.
            var result=V.MoveFence(selected,step,shown);  // ↳ Zum Abschluss auch Personen und Wege erneut prüfen.
            if(result.Ok){App.Act(result);App.Inspect(selected.Id,false);}else{UpdateFence(step);App.Tell(result.Message);}  // ↳ Bei Sperre den Entwurf zur Korrektur beibehalten.
        },primary:true,blocked:fenceCheck.Ok?null:fenceCheck.Message,size:17);  // ↳ Identischer Sperrgrund am Knopf und im Text.
    }  // ↳ Ende des Versetzens.

    PotLoss? pendingPots;  // ↳ Merkt nur den Inhalt der ersten Abbauanfrage, niemals eine dauerhafte Freigabe.
    int potsPage;  // ↳ Weitere Sorten und Güten bleiben bei voller Küche erreichbar.
    internal string PotWarning{get;private set;}="";  // ↳ Die Bedienprobe liest den gezeichneten Verlusthinweis beider Abbauwege.
    void ConfirmPotLoss(PotLoss loss){  // ↳ Zeigt statt der normalen Herdaktionen die konkrete Folge des Abbaus.
        PotWarning=loss.Warning;  // ↳ Der Verlust umfasst auch Reste unterhalb einer Glasfüllung.
        T(PotWarning,Left,246,Span,17,Rust);  // ↳ Die Gesamtmenge bleibt auf jeder Seite sichtbar.
        T(loss.Yield,Left,279,Span,16,Ink);  // ↳ Kein Zusammenrechnen verschiedener Rezepte zu einem Glas.
        var items=loss.Details.Split(" · ");  // ↳ Der Inhalt stammt aus der unveränderlichen ersten Anfrage.
        PageBar("Topfreste",Left,303,Span,items.Length,potsPage,5,n=>potsPage=n);  // ↳ Bis zu fünf Einzelposten pro Seite.
        int y=358;  // ↳ Freiraum zwischen dem Mengenhinweis und der Bestätigung lassen.
        foreach(string item in items.Skip(potsPage*5).Take(5)){  // ↳ Jede Güte behält ihre eigene Zeile.
            T(item,Left,y,Span,16,Ink);y+=34;  // ↳ Zeigt Rezept, Güte und die betroffenen Milliliter.
        }  // ↳ Ende der Einzelmengen.
        Hint("Beim Versetzen bleiben die Reste erhalten. Ein Neubau startet leer.",Left,526,Span,Fade,16,21);  // ↳ Bietet eine Alternative ohne Warenverlust.
        Button(Left,602,169,40,"Behalten",()=>{App.RemovePrompt=false;pendingPots=null;});  // ↳ Verwirft die Freigabe und bleibt auf der Küchenkarte.
        var check=V.CanRemoveSite(loss.Kitchen.Id);  // ↳ Auch nach der ersten Wahl bleiben neue Aufträge geschützt.
        RiskButton(Left+177,602,170,40,"Bestätigen",()=>{  // ↳ Die gleiche Taste wie beim gewöhnlichen Abbau.
            if(!App.RemovePrompt||pendingPots!=loss||App.Target?.Id!=loss.Kitchen.Id)return;  // ↳ Ein alter Klick kann keine andere Küche entfernen.
            App.RemovePrompt=false;pendingPots=null;  // ↳ Auch eine abgewiesene Freigabe muss neu geprüft werden.
            if(App.Act(V.Dismantle(loss.Kitchen.Id,loss),true))App.Open("");  // ↳ Der Kern vergleicht alle Mengen unmittelbar vor der Entnahme.
        },blocked:check.Ok?null:check.Message,armed:true,advice:loss.Details);  // ↳ Die einzelnen Topfreste sind auch am Knopf nachlesbar.
    }  // ↳ Keine eigene Buchung für das Verwerfen.
    internal string HousePlanShown {get;private set;}="";  // ↳ Für Proben: der Tagesablauf in der Hausansicht einer Person aus dem Dorf (BP-058.18).
    void Info(){  // ↳ Definiert die Aktion Info
        PotWarning="";  // ↳ Nur eine sichtbare Verlustfrage zählt als Warnung.
        if(!App.RemovePrompt)pendingPots=null;  // ↳ Ein erneutes Öffnen übernimmt keine alte Freigabe.
        shownWind=null;windHint="";  // ↳ Nie die Empfehlung der vorigen Schirmkarte in eine andere Ansicht mitnehmen.
        var b=App.Target;if(b==null)return;  // ↳ Initialisiert b mit App.Target
        if(App.FreshChoice is {} choice&&choice.Site==b.Id){FreshHarvest(choice);return;}  // ↳ Zeigt am gewählten Beet nur die Folgen der offenen Entscheidung.
        if(FenceDraft is {} fenceOwner){  // ↳ Ein Wechsel der Karte verwirft die unbestätigte Bewegung.
            if(ReferenceEquals(fenceOwner,b)){FencePanel(fenceOwner);return;}  // ↳ Nur die ursprünglich gegriffene Strebe steuert diese Linie.
            CloseFence();  // ↳ Kein Entwurf darf zu einem anderen Objekt wechseln.
        }  // ↳ Ende der Kartenprüfung.
        if(MarkPanel(b))return;  // ↳ Auch eine eigene Baustelle hat einen Namen unabhängig vom Baufortschritt.
        if(b.Kind=="yard"){ConstructionPanel(b);return;}  // ↳ Führt den Zweig aus, wenn b.Kind=="yard"
        if(ChairDraft is {} move){  // ↳ Die Lagewahl teilt sich den Inspektor mit der Farbwahl.
            if(ReferenceEquals(move.Before,b)){ChairPlacement(move);return;}  // ↳ Nur die unveränderte Terrasse nimmt einen Stellvorschlag an.
            CloseStain();  // ↳ Verwirft einen inzwischen ungültigen Entwurf ohne Wirkung auf das neue Ziel.
        }  // ↳ Ende der Stellvorschau.
        if(b.Kind=="terrace"&&chairPaint!=null){ChairPanel(b);return;}  // ↳ Behält die Terrasse als Ziel für beide Plätze.
        if(b is {Kind:"terrace",Owner:0}&&ChairFinish.Piece(App.TerracePart)){PieceCard(b,App.TerracePart);return;}  // ↳ Die aktive Gestaltung hat Vorrang, danach folgt die Einzelkarte vor den Bauaktionen.
        if(b.Kind=="hut"&&stain!=null){StainPanel(b);return;}  // ↳ Die Gestaltungsansicht ersetzt nur den Inhalt des eigenen Hausfensters.
        var tile=F.Find(b.Id);  // ↳ Initialisiert tile mit F.Find(b.Id)
        var invitation=b.Kind=="inn"?InnAtDoor():null;  // ↳ Nur am Gasthaus nach einer aktuellen Einladung suchen.
        bool bredBed=b.Owner==0&&b.Grows&&tile is {Crop.Length:>0}&&Valley.SeedCrop(tile.Crop);  // ↳ Initialisiert bredBed mit b.Owner==0&&b.Grows&&tile is {Crop…
        bool lineBed=bredBed||b.Owner==0&&b.Grows&&tile is {Crop.Length:>0}&&V.StrainOf(tile).Variety!=null;  // ↳ Ein Beet mit gekaufter Handelssorte nennt seine Saat wie eine Zuchtkultur, Kreuzungen bleiben bei bredBed (BP-036.04).
        bool outdoor=b.Kind=="bed"&&b.Owner==0;  // ↳ Initialisiert outdoor mit b.Kind=="bed"&&b.Owner==0
        bool divide=outdoor&&tile is {Crop:""};  // ↳ Initialisiert divide mit outdoor&&tile is {Crop:""}
        string heading=outdoor&&b.Form?.Slice!=null?$"Teil · Beet {b.BedNumber}":outdoor?(b.Raised?"Hochbeet":"Ebenerdig"):V.Owner(b.Owner);  // ↳ Auch nach der Aussaat bleibt die gemeinsame Beetnummer sichtbar.
        MarkSide(b,$"{heading}   /   {b.Area:0.##} m²   ·   {b.Id}",tile is {Crop.Length:>0}?Valley.Content.Goods[tile.Crop].Name:b.Pavers?"Pflasterweg":b.Kind=="apple"?Valley.FruitName(b.Cultivar):b.Spec.Name,(lineBed?593:543)+(b.Kind=="glass"?96:0)+(invitation!=null||outdoor||tile!=null&&Bloom.Game.PerennialHerb(tile.Crop)?50:0));  // ↳ Behält bei eigenen Stücken die fachliche Überschrift neben der Kennzeichnung.
        if(App.RemovePrompt&&pendingPots is {} loss&&loss.Kitchen.Id==b.Id){ConfirmPotLoss(loss);return;}  // ↳ Der Verlust wird vor der Bestätigung auf der Küchenkarte aufgeschlüsselt.
        if(tile is {Crop.Length:>0}){  // ↳ Führt den Zweig aus, wenn tile is {Crop.Length:>0}
            var p=Planting.For(tile);  // ↳ Initialisiert p mit Planting.For(tile)
            T(p.Plants==1?"Einzelpflanze":b.Form!=null?$"{p.Plants} Plätze in der Kontur":$"{p.Plants} Plätze   ·   {p.PitchCm} × {p.RowCm} cm",Left,235,tile.Crop==""?Span:186,17,Green);  // ↳ Ruft T auf
            int units=V.Game.HarvestUnits(tile),bred=V.LineYield(tile);  // ↳ Legt units, bred vom Typ int an
            // A line with a low yield level is no care problem: name the cause instead of asking for compost.
            bool lean=units<p.Yield&&bred<0&&units-bred>=p.Yield;  // ↳ Initialisiert lean mit units<p.Yield&&bred<0&&units-bred>=p.Yield
            Twofold(tile.RemainingCrop>0?$"Teilernte · {units} noch auf dem Beet":lean?$"Ertragsschwache Linie   ·   {units} statt {p.Yield}":units<p.Yield  // ↳ Ertrag und Zustand des Beets, bei Enge in zwei Zeilen statt in 13 Punkten.
                ?V.Nature.Damage>0&&V.History(tile)?.Missing>0?$"Umweltfolgen · {units} statt {p.Yield} · Standort prüfen":  // ↳ Ergänzt die Argumente von Twofold
                tile.Ready||tile.Feed?$"Nährstoffmangel · Ertrag {units} statt {p.Yield}":$"Ertrag {units} von {p.Yield} · Kompost prüfen"  // ↳ Verknüpft die Teilausdrücke mit ||
                :(tile.Ready?$"Ertrag {units}   ·   Erntereife erreicht":$"Mindestfeuchte {p.Water} %   ·   Ertrag {units}")+(bred>0?"   ·   ertragreiche Linie":""),  // ↳ Ergänzt die Argumente von Twofold
                Left,260,Span,16,units<p.Yield&&!lean?Rust:Fade,false,19,15,0);  // ↳ Eine zweite Zeile zu 15 Punkten rückt darunter, über der Zeile steht der Verweis ins Pflanzenbuch (BP-105.06).
        }else if(b.Kind is "house" or "hut" or "inn"){  // ↳ Ende von Bedingung tile is {Crop.Length:>0}
            var addr=V.AddressOf(b);  // ↳ Initialisiert addr mit V.AddressOf(b)
            T(addr.Street+"   ·   "+addr.Name,Left,238,Span,19,Green);  // ↳ Ruft T auf
            T("Baujahr "+addr.Year+"   ·   "+addr.Detail,Left,269,Span,16,Fade);  // ↳ Ruft T auf
        }else if(b.Kind=="shed")Hint($"{b.Width} × {b.Depth} m   ·   {b.Degrees}°   ·   {40*b.Modules} Lagerplätze",Left,236,Span,Green);  // ↳ Ende von Bedingung b.Kind is "house" or "hut" or…
        else Hint(b.Pavers?"Pflaster verkürzt den Arbeitsweg. Tempo 2,85 m/s.":b.Spec.Benefit,Left,236,Span,Fade);  // ↳ Führt den Alternativzweig aus
        if(b.Grows&&tile!=null){  // ↳ Führt den Zweig aus, wenn b.Grows&&tile!=null
            string status=tile.Crop==""?"Frei für die Aussaat":Bloom.Game.PerennialHerb(tile.Crop)&&tile.Ready? $"Schnittreif · {Many(tile.Definition.Regrow,"Nacht","Nächte")} bis zur Ernte":tile.Round>0&&!tile.Ready?$"Austrieb · noch {Many(tile.Definition.Days-tile.Age,"Wachstumsnacht","Wachstumsnächte")}":tile.Ready?"Erntereif":$"{Flora.Profiles[tile.Crop].Stage(tile)}   ·   {tile.Age} / {tile.Definition.Days} Tage";  // ↳ Zustand des Beets, Nächte und Wachstumsnächte in passender Einzahl (BP-105.06).
            var signs=V.Signs(tile);InspectorSigns=(tile.Id,signs);  // ↳ Genau den gerade gezeichneten Befund an die Fläche binden.
            int labels=IconWidth(signs,false),waterLabel=IconWidth(signs,true);  // ↳ Ohne aktive Signale die volle Breite nutzen.
            if(signs.Cross)status=signs.Ready?"Erntereif · Kreuzung":$"Kreuzung · {tile.Age} / {tile.Definition.Days} Tage";  // ↳ Die Kreuzung bleibt beim Erreichen der Erntereife sichtbar.
            BedIcons(signs,false,Left,302,TextOn(new(Left,302),Green));  // ↳ Die Zeichen übernehmen den Kontrast der Überschrift.
            T(status,Left+labels,302,Span-labels,22,Green,false,true);  // ↳ Den Status auch ohne Farbunterscheidung lesbar machen.
            Meter(Left,318,Span,tile.Crop==""?0:(double)tile.Age/Valley.Content.Goods[tile.Crop].Days,Green);  // ↳ Ruft Meter auf
            BedIcons(signs,true,Left,342,TextOn(new(Left,342),Ink));  // ↳ Trockenes Beet und Wurzelstau getrennt darstellen.
            string moisture=signs.Dry?"Wasserbedarf":signs.Soggy?"Staunässe":"Feuchte";  // ↳ Ohne Befund nur den Messwert nennen.
            T($"{moisture} {V.Game.Moisture(tile)} % · N {tile.Soil.N}  P {tile.Soil.P}  K {tile.Soil.K}",Left+waterLabel,342,Span-waterLabel,17,Ink);  // ↳ Beim Befund alle drei Nährstoffe erhalten.
            string note=tile.Weed?"Unkraut senkt die Qualität":tile.Crop==""?V.Game.Advice(tile,App.Crop,App.Density):"Erwartete Güte   ·   "+Valley.Content.Quality[V.Game.Grade(tile)];  // ↳ Unkraut, Rat für die Aussaat oder erwartete Güte.
            if(tile.Crop=="")Twofold(note,Left,377,Span,17,Fade,false,18,15);  // ↳ Am freien Beet bis über „Saatgut wählen“ zwei Zeilen Platz (BP-105.05).
            else T(note,Left,377,220,17,Fade);  // ↳ Bei bepflanzten Beeten bleibt neben Güte oder Unkraut der Einstieg zur Blattansicht frei.
            // Ruhiges Beetfenster (BP-105.05): Blattbild und Pflanzenbuch öffnen eigene Fenster und stehen deshalb als Verweise ohne Platte.
            if(tile.Crop!="")LinkButton(Left+226,359,121,37,"Blattbild",()=>{  // ↳ Verweis zur Blattansicht am Standort, funktioniert ohne Sprachmodell.
                if(V.By(b.Id)!=b||F.Find(b.Id)!=tile||tile.Crop==""){App.Tell("Wähle das bepflanzte Beet erneut.");return;}  // ↳ Verwendet nur die noch gültige Fläche.
                OpenNature(b);climateTab=1;ShowLeafGuide(tile);  // ↳ Ermittelt auch bei einer freien Kontur den tatsächlichen Messpunkt.
            },size:16,control:"Blattbild",advice:"Vergleiche Blattform, aktuelle Belastung und ältere Spuren auf diesem Beet.");  // ↳ Eine Sichtprüfung verbraucht keine Vorräte, Pfeil ↗ zeigt den Weg hinüber.
            string source=Held(ref waterSource,(b.Kind=="glass",F.Weather=="rain",tile.Soil.Moisture),static k=>WaterSource(k.Item1,k.Item2,k.Item3));  // ↳ Wasserquelle mit dem Wert des Balkens darunter, neu nur bei neuem Wert.
            if(tile.Crop!=""){  // ↳ Führt den Zweig aus, wenn tile.Crop!=""
                LinkButton(Left+193,217,154,33,"Pflanzenbuch",()=>OpenPlant(Flora.Profiles[tile.Crop].Ref),size:15);  // ↳ Verweis ins Pflanzenbuch der Kultur, ohne Platte.
                bool pollinated=bredBed&&signs.Cross;  // ↳ Kreuzungsschutz und Hinweis folgen derselben Mutterpflanze.
                if(tile.Ready&&Valley.SeedCrop(tile.Crop)){  // ↳ Führt den Zweig aus, wenn tile.Ready&&Valley.SeedCrop(tile.Crop)
                    if(tile.RemainingCrop>0)Twofold(V.BloomState(tile),Left,487,Span,16,Green);  // ↳ Auch nach zwei Nächten ist nur die Resternte möglich. Bei Enge zwei Zeilen zu 15 Punkten.
                    else if(tile.Ripening==2){  // ↳ Nur unangebrochene Hülsen gelangen zur Saatentscheidung.
                        // Das Beet verwendet für Sperrgrund, Vorschau und Arbeitsplan denselben Handgriff wie das Menü.
                        Deed(b,"save_seed",Left,468,Span,37,false,15,"Saat gewinnen",  // ↳ Verwendet für die Saatgewinnung dieselben Sperrgründe und Prognosen wie im Objektmenü.
                            pollinated?"Statt Ernte   ·   Kreuzungssaat nehmen und räumen":"Statt Ernte   ·   Saat nehmen und räumen",  // ↳ Übergibt pollinated?"Statt Ernte · Kreuzungssaat…
                            (pollinated?"Die Saat trägt die Anlagen von Mutter und Pollenspender. Eine Frischernte würde die Kreuzung verwerfen.":"Die Saat kommt als eigener Posten in die Saatgutbank.")+  // ↳ Übergibt (pollinated?"Die Saat trägt die Anlagen…
                                (V.Selecting(tile) is {} chosen?$" Mit der Auslese auf {Genome.Traits[(int)chosen]} bleibt von {V.SelectionPool} Nachkommen der beste, dafür {V.SeedPortions(tile)} statt {Many(V.Game.HarvestUnits(tile),"Saatportion","Saatportionen")}.":""));  // ↳ Mit Auslese nennt der Hinweis die Saatportionen nach Auslese und ohne, „1 Saatportion“ in der Einzahl (BP-105.06).
                    }else Twofold((pollinated?"Bestäubt   ·   für die Saat":"Für Saatgut")+(tile.Ripening==1?" noch eine Nacht":" noch zwei Nächte")+" stehen lassen",Left,487,Span,16,Green);  // ↳ Ende von Bedingung tile.Ripening==2. Sonst nennt die Zeile die Nächte bis zur Saat, bei Enge in zwei Zeilen zu 15 Punkten.
                }else if(pollinated)Twofold(V.BloomState(tile)+"   ·   ausreifen lassen",Left,487,Span,16,Green);  // ↳ Bestäubtes Beet: Herkunft des Pollens und nächster Schritt, bei Enge in zwei Zeilen zu 15 Punkten (BP-105.06).
                else if(bredBed&&V.InBloom(tile))Button(Left,468,Span,37,"Blüht heute   ·   Kreuzung planen",()=>OpenSeedBank(bed:b.Id),size:15,control:"Kreuzung planen",  // ↳ Sonst gilt die Bedingung bredBed&&V.InBloom(tile)
                    advice:"Öffnet die Saatgutbank mit diesem Beet als Mutter. Dort wählst du den Pollenspender.");  // ↳ Übergibt "Öffnet die Saatgutbank mit diesem Beet…
                else if(Flora.Profiles[tile.Crop].Added&&V.Diary.SiteEffects&&b.Kind!="glass"){  // ↳ Sonst gilt die Bedingung Flora.Profiles[tile.Crop].Added&&V.Diary…
                    var env=V.Outlook(tile,tile.Crop,tile.Density);  // ↳ Initialisiert env mit V.Outlook(tile,tile.Crop,tile.Density)
                    Twofold((tile.Ready?"Bei Ernte":env.Message)+$"   ·   Stress {tile.Exposure}/2",Left,487,Span,16,env.Stress?Rust:Green);  // ↳ Standort und Stress, bei Enge in zwei Zeilen zu 15 Punkten.
                }else Twofold(source,Left,487,Span,16,Green);  // ↳ Herkunft der Saat, bei Enge in zwei Zeilen zu 15 Punkten.
            }else T(source,Left,487,Span,17,Green);  // ↳ Ende von Bedingung tile.Crop!=""
            Meter(Left,514,Span,tile.Soil.Moisture*.01,Green);  // ↳ Ruft Meter auf
            string t=tile.Crop==""?"sow":tile.Ready?"harvest":tile.Weed?"weed":"water";  // ↳ Initialisiert t mit je nach tile.Crop=="" entweder "sow" oder tile.Ready?"harve…
            bool sow=t=="sow",dry=S.Water.Need(tile)>0;  // ↳ Legt sow, dry vom Typ bool an
            bool counsel=!sow&&CanAskPlant,extraWater=!sow&&!counsel&&t!="water"&&dry;  // ↳ Auch neben Ernte oder Jäten muss ein trockenes Beet ohne Modell gegossen werden können.
            bool pair=counsel||extraWater,siteFirst=false;  // ↳ Zwei große Tasten reichen aus, wenn keine weitere Arbeit ansteht.
            if(sow)Button(Left,412,166,48,"Saatgut wählen",()=>ChooseSeedsAt(b),true);  // ↳ Der Aussaatweg bleibt unverändert.
            else{  // ↳ Folgt der Reihenfolge des Objektmenüs und seinen Sperrgründen.
                bool lead=Deed(b,t,Left,412,pair?100:166,48,t=="water"?null:!dry,16,t=="water"?"Beet gießen":null);  // ↳ Hebt nötige Arbeit weiterhin hervor.
                if(counsel)Button(Left+107,412,127,48,t!="water"&&dry?"Rat & Gießen":"Pflanzenrat",  // ↳ Der zusätzliche Zugang setzt eine örtliche Modellfreigabe voraus.
                    ()=>OpenCounsel(b),!lead,size:16,control:"Pflanzenrat");  // ↳ Erst ein Klick prüft das Modell.
                else if(extraWater)Deed(b,"water",Left+107,412,127,48,true,16,"Beet gießen");  // ↳ Verwendet dieselbe Vorschau und Ausführung wie das gewöhnliche Gießen.
                else siteFirst=!lead;  // ↳ Ohne vorrangige Arbeit führt die Hauptaktion zum Standort.
            }
            Button(Left+(pair?241:175),412,pair?106:172,48,"Standort",()=>OpenNature(b),siteFirst,size:16,  // ↳ Standort und Verlauf bleiben unabhängig vom Modell verfügbar.
                advice:"Licht, Wind, Verlauf und Pflanzenpflege prüfen.");  // ↳ Übergibt "Licht, Wind, Verlauf und Pflanzenpflege…
        }else if(b.Kind=="apple"&&V.Fruit(b.Id) is {} t){  // ↳ Ende von Bedingung b.Grows&&tile!=null
            var variety=Valley.Variety(b);int first=variety?.First??9;  // ↳ Initialisiert variety mit Valley.Variety(b)
            T(t.Fruit>0?$"{t.Fruit} {Valley.FruitOf(b.Cultivar).Plural} erntereif":t.Days<first?$"Jungbaum   ·   {t.Days} von {first} Tagen":"Ausgewachsen",Left,310,Span,21,Green,false,true);  // ↳ Ruft T auf
            T($"Wurzelwasser   {t.Moisture}/4 l    ·    "+(V.Pair(b)?$"Bestäubung +{variety?.Bonus??2}":"Kein Spender"),Left,345,Span,17,Ink);  // ↳ Ruft T auf
            T(HarvestWindow(variety)+"   ·   "+(variety?.Keep??12)+" Tage lagerfähig",Left,377,Span,16,Fade);  // ↳ Ruft T auf
            // Hofatlas und Standort sind eigene Fenster: Verweise ohne Platte, Pflücken und Wurzelgabe bleiben die Handlungen (BP-105.05).
            LinkButton(Left,509,176,39,"Sorten im Hofatlas",()=>OpenCatalog(b.Cultivar??"sort.discovery"),size:16);  // ↳ Verweis in den Hofatlas zur Sorte des Baums, endet vier Punkte über „Kamera zentrieren“. Breit genug für den Pfeil (BP-105.04).
            LinkButton(Left+184,509,163,39,"Krone & Standort",()=>OpenNature(b),size:16);  // ↳ Verweis zu Krone und Standort des Baums, in derselben Zeile unter der Pflückfrist.
            Deed(b,"roots",Left,404,166,45);  // ↳ Ruft Deed auf
            Deed(b,"pick",Left+175,404,172,45,true,control:"Pflücken");  // ↳ Ruft Deed auf
            if(t.Fruit>0||t.BoughMemory!=0){  // ↳ Dieselben sechs Zweige wie am Baum, in der Reihenfolge der Fruchtansätze.
                string bend=string.Join("  ",Enumerable.Range(0,FruitTree.Spurs).Select(t.BoughBendMm));  // ↳ In Millimetern am Stiel, ohne momentane Böen.
                T($"Astsenkung (mm)   {bend}",Left,461,Span,16,Fade,false,true);  // ↳ Auch nach dem Pflücken bleibt die schrittweise Erholung sichtbar.
            }  // ↳ Unbelasteten Jungbäumen keine leere Messreihe hinzufügen.
            if(t.Fruit>0)T($"Bis Tag {t.RipeDay+6} pflücken. Frost beendet die Ernte.",Left,493,Span,16,Rust);  // ↳ Ruft T auf, falls t.Fruit>0
        }else if(b.Kind=="coop"){  // ↳ Ende von Bedingung b.Kind=="apple"&&V.Fruit(b.Id)…
            var flock=S.Flocks.Single(x=>x.Id==b.Id);  // ↳ Initialisiert flock mit den eindeutigen Treffer aus S.Flocks
            T($"{flock.Birds.Count} / 6 Tiere   ·   {Many(flock.Eggs.Count,"Ei","Eier")}",Left,314,Span,22,Green,false,true);  // ↳ Bestand und Eier im Stall, „1 Ei“ in der Einzahl (BP-105.06).
            T(FlockHint(flock),Left,356,Span,17,Ink);  // ↳ Ruft T auf
            // The daily care comes from the menu catalogue. The window stays the main action only while none of it is due.
            bool lead=Deed(b,"hen_collect",Left,384,170,40,null,16)|Deed(b,"hen_feed",Left+177,384,170,40,null,16)  // ↳ Initialisiert lead mit Deed(b,"hen_collect",Left,384,170,40,null…
                |Deed(b,"hen_water",Left,430,170,40,null,16)|Deed(b,"hen_care",Left+177,430,170,40,null,16);  // ↳ Ergänzt den Wert für lead
            Button(Left,478,170,44,"Stall öffnen",()=>App.Open("flock"),!lead,size:17);  // ↳ Bietet „Stall öffnen“ als Aktion an
            LinkButton(Left+177,478,170,44,"Auslauf ansehen",()=>Visit(b),size:17);  // ↳ Ruft LinkButton auf
        }else if(b.Kind=="kitchen"){  // ↳ Ende von Bedingung b.Kind=="coop"
            var w=V.Stove(b.Id)!;  // ↳ Initialisiert w mit V.Stove(b.Id)!
            T($"{w.Batches.Count} / 3 Plätze   ·   {w.Ready.Count} fertig",Left,314,Span,22,Green,false,true);  // ↳ Ruft T auf
            T(StoveHint(w),Left,356,Span,17,Ink);  // ↳ Ruft T auf
            bool lead=Deed(b,"jar",Left,388,Span,44,null,17);  // ↳ Initialisiert lead mit Deed(b,"jar",Left,388,Span,44,null,17)
            Button(Left,442,Span,48,"Küche öffnen",()=>App.Open("preserves"),!lead);  // ↳ Bietet „Küche öffnen“ als Aktion an
            LinkButton(Left,498,Span,41,"Küche ansehen",()=>Visit(b));  // ↳ Ruft LinkButton auf
        }else if(b.Kind=="well"){  // ↳ Ende von Bedingung b.Kind=="kitchen"
            T($"Brunnen   ·   {Measures.Number(S.Water.Well,Unit.Litre)} / {S.Water.WellCapacity} l",Left,320,Span,22,Ink);  // ↳ Ruft T auf
            T($"Gießkanne   ·   {Measures.Number(S.Water.Can,Unit.Litre)} / {S.Water.LitresPerCan} l",Left,362,Span,22,Ink);  // ↳ Ruft T auf
            Deed(b,"fill",Left,394,Span,44,true);  // ↳ Ruft Deed auf
            // Wasserbuch und Wasserlieferung sind eigene Fenster: Verweise, damit Kanne füllen allein als Handlung steht.
            LinkButton(Left,445,Span,44,"Wasserbuch · Mischen & Prüfen",()=>OpenWater(),size:17,control:"Wasserbuch");  // ↳ Ruft LinkButton auf
            LinkButton(Left,496,Span,44,"Wasserlieferung",OpenWellSupply,size:17,  // ↳ Ruft LinkButton auf
                advice:"Prüfe den Morgenvorrat, die Trockenperiode und die heute lieferbare Wassermenge.");  // ↳ Übergibt "Prüfe den Morgenvorrat, die…
            // Der Schlauchwagen steht unter dem Zuweg in der sonst freien Zeile des Brunnens (BP-042.09).
            LinkButton(Left,602,Span,40,V.Hose==null?"Schlauchwagen":V.HoseFrozen?"Schlauchwagen · eingefroren":$"Schlauchwagen · {HoseCart.Length} m",  // ↳ Nennt Zustand und Länge.
                ()=>App.Open("hose"),size:17,control:"Schlauchwagen",advice:"Kanne an nahen Beeten füllen statt am Brunnen.");  // ↳ Öffnet das Fenster des Wagens.
        }else if(b.Kind=="pump"){  // ↳ Ende von Bedingung b.Kind=="well"
            var w=S.Water;  // ↳ Initialisiert w mit S.Water
            T($"Tonne   {Measures.Number(w.Reserve,Unit.Litre)} / {w.TankCapacity} l   ·   Heute {(PumpView is {Ok:true} pumpPlan?pumpPlan.EffectiveRadius:w.Settings().Radius)} m",Left,314,Span,20,Ink);  // ↳ Ruft T auf
            Button(Left,345,Span,45,"Programm und Wartung",()=>App.Open("station"),true);  // ↳ Bietet „Programm und Wartung“ als Aktion an
            T(w.Auto?$"Automatik unter {w.Limit} %   ·   {w.Settings().Quota} l pro Tag":"Automatik ist aus",Left,411,Span,16,Fade);  // ↳ Ruft T auf
            T($"{Measures.Show(w.Pumped,Unit.Litre)} verteilt   ·   Regenfang "+(V.Connected(b.Id)?"aktiv":"gesperrt"),Left,436,Span,15,Fade);  // ↳ Ruft T auf
            Deed(b,"store",Left,456,Span,42);  // ↳ Ruft Deed auf
            Deed(b,"valve",Left,508,Span,37,size:16,control:"Regenzulauf");  // ↳ Ruft Deed auf
        }else if(b.Kind is "pond" or "lake"&&V.PoolAt(b.Id) is {} p){  // ↳ Ende von Bedingung b.Kind=="pump"
            T($"{p.Adults} groß   ·   {Many(p.Total-p.Adults,"Jungfisch","Jungfische")}",Left,322,Span,22,Green,false,true);  // ↳ Besatz des Teichs, „1 Jungfisch“ in der Einzahl (BP-105.06).
            T($"Wasserqualität   {p.Quality} %",Left,363,Span,17,Ink);  // ↳ Ruft T auf
            Meter(Left,384,Span,p.Quality*.01,Green);  // ↳ Ruft Meter auf
            Button(Left,414,Span,48,b.Owner==1?"Am Dorfsee angeln":"Teich bewirtschaften",()=>App.Open("fishery"),true,control:"Fischerei");  // ↳ Bietet „Fischerei“ als Aktion an
            T(b.Owner==1?$"Heute noch {Many(2-p.Taken,"Fang","Fänge")} am See":p.Total>0?"Umbau erst nach Entnahme oder Abgabe.":"Ohne Besatz kannst du den Teich umbauen.",Left,500,Span,16,Fade);  // ↳ Verbleibende Fänge am See in passender Einzahl, sonst Hinweise zum Umbau (BP-105.06).
        }else if(b.Kind is "stand" or "market"){  // ↳ Ende von Bedingung b.Kind is "pond" or "lake"&&V…
            if(b.Kind=="stand")Button(Left,337,Span,48,"Waren anbieten",()=>{App.Open("shop");App.OfferId=b.Id;},true);  // ↳ Bietet „Waren anbieten“ als Aktion an, falls b.Kind=="stand"
            else{  // ↳ Führt den Alternativzweig aus
                Button(Left,280,169,42,"Waren anbieten",()=>{App.Open("shop");App.OfferId=b.Id;},true);  // ↳ Bietet „Waren anbieten“ als Aktion an
                // Wege in andere Fenster und zu den Häusern sind Verweise. Platten tragen nur Handlungen.
                LinkButton(Left+177,280,170,42,"Dorfhandel",()=>App.Open("village"));  // ↳ Ruft LinkButton auf
                LinkButton(Left,328,169,36,V.PendingPurchase==null?"Schnellbestellung":V.Returning?"Rückgabe":"Abholung",()=>OpenStore(),size:16,control:"Fachmarkt");  // ↳ Ruft LinkButton auf
                Button(Left+177,328,170,36,"Markt besuchen",()=>EnterHall(),false,size:16,control:"Besuch starten");  // ↳ Bietet „Markt besuchen“ als Aktion an
                int y=371;  // ↳ Initialisiert y mit 371
                foreach(var guest in V.Buyers){  // ↳ Verarbeitet jedes guest aus V.Buyers
                    var lot=S.Sites.First(x=>x.Owner==guest.Id);  // ↳ Initialisiert lot mit S.Sites.First(x=>x.Owner==guest.Id)
                    LinkButton(Left,y,95,36,guest.Name,()=>App.Inspect(lot.Id,true),size:16,control:"Haus "+guest.Name);  // ↳ Ruft LinkButton auf
                    T(V.Whereabouts(guest),Left+104,y+18,146,16,Ink);  // ↳ Ruft T auf
                    // Folgen lenkt nur die Kamera: leise wie ein Verweis, damit die Liste ruhig bleibt.
                    FaceButton(FaceRole.Flat,new(Left+260,y,87,36),"Folgen",()=>{App.Open("");View.Track(guest);},false,true,15,"Besuch "+guest.Name,null);  // ↳ Ruft FaceButton auf
                    y+=43;  // ↳ Ergänzt y um 43
                }  // ↳ Ende von Schleife über V.Buyers
                if(S.Sites.Find(x=>x.Kind=="lake") is {} lake)  // ↳ Weg zum Dorfsee, falls das Tal einen hat.
                    LinkButton(Left,602,Span,40,"Zum Dorfsee",()=>App.Inspect(lake.Id,true),across:true);  // ↳ Öffnet das Fenster des Sees als Verweis ↗ hinüber, wie „Zum Dorfplatz“ bei den Häusern (BP-105.05).
                else T("Name öffnet das Haus und den Einkaufsetat.",Left,619,Span,15,Fade);  // ↳ Führt den Alternativzweig aus
            }  // ↳ Ende von Alternativzweig
        }else if(b.Display is {} label){  // ↳ Ende von Bedingung b.Kind is "stand" or "market"
            var pot=Valley.Pots[label];  // ↳ Initialisiert pot mit Valley.Pots[label]
            T(Valley.Atlas.Names[label].Taxon.Latin,Left,320,Span,20,Green);  // ↳ Ruft T auf
            T($"{pot.Section}   ·   {pot.Height} cm   ·   {V.InStore(label)} im Lager",Left,355,Span,17,Ink);  // ↳ Ruft T auf
            LinkButton(Left,390,Span,42,"Im Pflanzenbuch nachsehen",()=>OpenPlant(label));  // ↳ Verweis ↗ ins Pflanzenbuch, eine Platte trägt nur den Gang ins Gartencenter.
            Button(Left,443,Span,42,"Zum Gartencenter",()=>EnterHall(label));  // ↳ Bietet „Zum Gartencenter“ als Aktion an
        }else if(b.Kind=="hut"){  // ↳ Ende von Bedingung b.Display is {} label
            int ware=S.Lots.Sum(V.FreeForSale);  // ↳ Kühlraum, laufende Aufträge und gesperrte Chargen nicht als verkaufsbereit zählen.
            T($"Vorrat   {V.Stock} / {V.Capacity}   ·   "+(ware>0?$"{ware} Stück im Haus frei":"keine freie Ware im Haus"),Left,312,Span,18,Ink);  // ↳ Ruft T auf
            Button(Left,602,169,40,"Ausruhen",()=>App.Open("day"),size:16,control:"Haus Ausruhen",advice:"Aufstehzeit wählen. Über Nacht wachsen versorgte Pflanzen.");  // ↳ Bietet „Ausruhen“ als Aktion an
            Button(Left+177,602,170,40,"Ernte verkaufen",()=>App.Open("shop"),  // ↳ Bietet „Ernte verkaufen“ als Aktion an
                blocked:ware>0?null:S.Lots.Count==0?"Im Haus liegt noch keine Ernte. Ernte zuerst ein reifes Beet.":"Im Haus ist keine Ware frei. Prüfe Lagerort, Reservierungen und Sperren.",primary:true,size:16,control:"Haus Verkauf",advice:"Öffnet den Handel mit Käufern, Wegen und Erlösen.");  // ↳ Übergibt ware>0?null:"Im Haus liegt noch keine…
            // Wege in andere Fenster sind Verweise ↗ in gleichen Abständen, Platten tragen nur Handlungen am Haus (BP-105.05).
            LinkButton(Left,340,Span,40,"Figur und Spielstände",()=>App.Open("profiles"));  // ↳ Verweis zu Figur und Spielständen.
            LinkButton(Left,384,Span,40,V.Bin==null?"Komposter planen":V.Bin.Ready?"Kompost sieben":"Komposter am Haus",()=>OpenFreight(5),control:"Komposter am Haus");  // ↳ Verweis zur Kompostecke, die Beschriftung nennt, was dort ansteht.
            LinkButton(Left,428,Span,40,V.Returning?"Rückgabe an den Markt":V.PendingPurchase!=null?"Einkauf und Abholung":"Hauslager   ·   Marktwaren",()=>{OpenStore();storedOnly=V.PendingPurchase==null;},control:"Marktlager");  // ↳ Verweis zum Marktlager, bei offenem Einkauf oder Rückgabe mit deren Namen.
            Button(Left,486,169,42,"Gestalten",()=>{ClearCursor();SelectWall(HouseSide.Eingang);},size:16,control:"Haus gestalten",advice:"Wähle Holz, Putz oder Fensterrahmen einer Seite. Erst der Auftrag kostet Geld.");  // ↳ Platte, weil sie die unverbindliche Vorschau am echten Haus startet, mit Abstand zu den Verweisen darüber.
            // Der Hausbau beginnt am eigenen Landhaus. Im Kopf der Bauplanung fand ein dritter Verweis neben „Dorfsee“ und „Gelände“ schon
            // bei normaler Schrift keinen Platz, der volle Clientlauf meldete die Überlagerung mit „Gelände“ (BP-021.25, BP-105.04).
            LinkButton(Left+177,486,170,42,"Eigenheim",()=>App.Open(Main.HouseTool),size:16,control:"Eigenheim",  // ↳ ↗ hinüber in den Hausbau.
                advice:V.OwnHouse==null?"Ein eigenes Haus nach eigenem Grundriss neben dem Landhaus planen.":"Eigenheim umbauen. Nur Neues kostet.");  // ↳ Erklärung je nach Stand.
        }  // ↳ Ende von Bedingung b.Kind=="hut"
        else if(b.Kind=="terrace"&&b.Owner==0){  // ↳ Am Boden bleibt die Terrasse selbst ausgewählt.
            T("Möbel auswählen",Left,361,Span,21,Ink,false,true);  // ↳ Die Möbel werden in der Hofansicht direkt getroffen.
            Hint("Klicke auf einen Stuhl oder den Schirm. „Frei stellen“ bringt das Stück in den Garten, „Zum Tisch“ zurück. Unter „Gestalten“ änderst du die Farben.",Left,398,Span,Fade,16,23);  // ↳ Die Terrasse erklärt den gemeinsamen Weg für ihre drei Stücke.
        }  // ↳ Ende der Hinweise auf die Möbel.
        else if(b is {Fence:not null,Owner:0}){  // ↳ Nur freie Zaunlinien haben mehrere zusammengehörige Teilstücke.
            Button(Left,334,Span,42,"Zaunlinie versetzen",()=>StartFence(b),true);  // ↳ Bewahrt die ursprüngliche Form mit sämtlichen Lücken.
            Hint("Verschiebe alle verbliebenen Streben gemeinsam. Abbauen entfernt nur dieses Stück.",Left,404,Span,Fade,16,22);  // ↳ Einzelabbau und gemeinsamer Umzug sind getrennte Entscheidungen.
        }  // ↳ Ende der Zaunwahl.
        else if(b.Kind=="lamp"){  // ↳ Sonst gilt die Bedingung b.Kind=="lamp"
            var control=Valley.ControlFor(b)!;  // ↳ Initialisiert control mit Valley.ControlFor(b)!
            Deed(b,"switch",Left,342,Span,42,true,control:"Leuchtenschalter");  // ↳ Ruft Deed auf
            Button(Left,394,Span,42,S.Lights?"Lichtautomatik ausstellen":"Lichtautomatik einschalten",App.V.ToggleLights);  // ↳ Ruft Button auf
            Hint(control.Effect,Left,469,Span,Fade,16,20);  // ↳ Ruft Hint auf
        }  // ↳ Ende von Bedingung b.Kind=="lamp"
        else if(b.Kind=="shed"){  // ↳ Sonst gilt die Bedingung b.Kind=="shed"
            T($"Gesamtlager   ·   {V.Stock} / {V.Capacity}",Left,292,Span,22,Ink);  // ↳ Bestand aller Lager direkt unter Maß und Plätzen des Schuppens.
            Hint("Verbreitere die Front oder ergänze Lagerfläche nach hinten. Ein Modul bringt 40 Plätze für 85 €.",Left,336,Span,Fade,17,22);  // ↳ Drei Zeilen enden über „Kühlung“, vorher lief die dritte Zeile in die Schaltfläche (BP-105.06).
            if(b.Owner==0)Button(Left,414,Span,39,V.Cold(b.Id)==null?"Kühlzelle planen":$"Kühlung   ·   {V.Stored(b.Id)} / {V.RackCapacity(b.Id)}",()=>OpenFreight(1,b.Id),control:"Kühltechnik");  // ↳ Bietet „Kühltechnik“ als Aktion an, falls b.Owner==0
            if(b.Modules<9&&b.Owner==0)Button(Left,460,Span,42,"Lager ausbauen",()=>App.BeginMove(b),true);  // ↳ Bietet „Lager ausbauen“ als Aktion an, falls b.Modules<9&&b.Owner==0
        }  // ↳ Ende von Bedingung b.Kind=="shed"
        else if(b.Owner>1){  // ↳ Sonst gilt die Bedingung b.Owner>1
            var a=S.People[b.Owner];  // ↳ Initialisiert a mit S.People[b.Owner]
            var note=V.Companion(a) is {} neighbour?"Im Gespräch mit "+neighbour.Name:V.Whereabouts(a);  // ↳ Initialisiert note mit je nach V.Companion(a) is {}… entweder "Im Gespräch mit… oder V.Whereabouts(a)
            T(a.Name+"   ·   "+note,Left,316,Span,20,Ink);  // ↳ Ruft T auf
            Button(Left,602,169,40,a.Name+" folgen",()=>{App.Open("");View.Track(a);},true);  // ↳ Ruft Button auf
            LinkButton(Left+177,602,170,40,"Zum Dorfplatz",()=>App.Inspect(V.Market.Id,true),across:true);  // ↳ Öffnet den Dorfplatz, ↗ hinüber statt ← zurück (BP-105.05).
            T($"Einkaufsetat   ·   {Euro.Show(a.Wallet)}",Left,359,Span,19,Fade);  // ↳ Ruft T auf
            T($"Bisherige Einkäufe   ·   {a.Visits}",Left,391,Span,19,Fade);  // ↳ Ruft T auf
            T("Zusatzeinkommen   /   "+Valley.Occupation(a.Id),Left,422,Span,17,Green);  // ↳ Beruf und Einkommen, etwas höher für den Tagesablauf darunter (BP-058.18).
            if(a.LastPay is {} pay){  // ↳ Führt den Zweig aus, wenn a.LastPay is {} pay
                T($"Tag {pay.Day}   ·   Regionaler Lohn   {Euro.Show(pay.External)}",Left,448,Span,17,Ink);  // ↳ Lohn der letzten Abrechnung.
                T($"Anteil am Hofausbau   {Euro.Show(pay.Local)}",Left,472,Span,17,Ink);  // ↳ Anteil aus dem Dorf.
                T("Einkaufsetat bis 200 €   ·   zwei Ruhetage pro Woche",Left,496,Span,15,Fade);  // ↳ Zeichnet den Text „Einkaufsetat bis 200 €  ·  zwei Ruhetage pro Woche“
            }else T("Erste Abrechnung um Mitternacht",Left,450,Span,16,Fade);  // ↳ Ende von Bedingung a.LastPay is {} pay
            string today=V.PlanLine(a.Id);  // ↳ Heutiger Tagesablauf mit Uhrzeit und Ort, ohne Dorfplatz leer (BP-058.18).
            if(today!="")Paragraph(today,Left,522,Span,Sub,2,14,17);  // ↳ Zwei Zeilen über „Kamera zentrieren“.
            if(App.Testing)HousePlanShown=today;  // ↳ Hält die gezeichnete Zeile für die Probe fest.
        }  // ↳ Ende von Bedingung b.Owner>1
        // Zentrieren bewegt nur die Kamera und steht deshalb ohne Platte neben den Handlungen am Objekt.
        bool feed=b.Owner==0&&b.Grows&&tile is {Crop.Length:>0};  // ↳ Bepflanzte eigene Flächen zeigen Kompost samt möglichem Sperrgrund.
        bool path=b.Owner==0&&(Site.Rotatable(b.Kind)||b.Kind=="well");  // ↳ Der Zuweg behält Vorrang vor dem Versuch.
        var study=tile==null||path?null:V.Diary.Trials?.OpenAt(tile.Id);  // ↳ Ein laufender Vergleich bleibt neben der Pflege erreichbar.
        bool extra=path||study!=null;  // ↳ Bestimmt die Anzahl der benötigten Plätze.
        if(feed||extra){  // ↳ Auf bepflanzten Flächen bleiben Düngen und Pflege direkt erreichbar.
            bool narrow=feed&&extra;  // ↳ Versuch oder Zuweg erhalten bei Bedarf einen vierten Platz.
            int width=feed?narrow?73:109:169;  // ↳ Die Kamera teilt sich die Zeile mit den verfügbaren Handgriffen.
            FaceButton(FaceRole.Flat,new(Left,552,width,40),narrow?"Fokus":"Zentrieren",()=>App.Focus(b),false,true,16,"Kamera zentrieren",null);  // ↳ Behält die bisherige Kamerafunktion links.
            if(feed){  // ↳ Beide Pflegearten behalten eigene Sperrgründe und Prognosen.
                Deed(b,"feed",Left+width+6,552,narrow?76:109,40,false,15,"Beet düngen");  // ↳ Düngen verbraucht eine Portion Kompost.
                Deed(b,"nurse",Left+(narrow?161:230),552,narrow?77:117,40,false,15,"Pflanzen pflegen","Pflegen");  // ↳ Pflegen behandelt ausschließlich die aktuelle Kultur.
            }  // ↳ Ende der Pflanzenpflege.
            float x=Left+(narrow?244:177),w=narrow?103:170;  // ↳ Eine zusätzliche Schaltfläche belegt die rechte Spalte.
            if(path)Button(x,552,w,40,narrow?"Zuweg":"Zuweg planen",()=>App.PlanWalk(b),size:16,control:"Zuweg planen");  // ↳ Der Zugang bleibt auch im bepflanzten Gewächshaus verfügbar.
            else if(study!=null)Button(x,552,w,40,"Vergleich "+(study.A.Id==b.Id?"A":"B"),()=>BackToTrial(study.Number),size:narrow?14:16,control:"Versuch öffnen");  // ↳ Der Vergleich führt weiterhin zum passenden Beet.
        }else if(b.Kind=="inn"&&V.InnMenu().FirstOrDefault() is {} soup){  // ↳ Nur am Gasthaus öffnet die Küche ihre dauerhaft erweiterte Speisekarte.
            FaceButton(FaceRole.Flat,new(Left,552,169,40),"Zentrieren",()=>App.Focus(b),false,true,16,"Kamera zentrieren",null);  // ↳ Behält den bisherigen Kamerasprung.
            Button(Left+177,552,170,40,"Speisekarte",()=>OpenInnMenu(soup.Line),size:16,control:"Speisekarte",advice:soup.Dish);  // ↳ Das jüngste Gericht erscheint zuerst, weitere bleiben erreichbar.
        }else if(b.House!=null&&b.Owner==0){  // ↳ Am Eigenheim führen die Plätze daneben zum Einrichten (BP-021.36) und zum Wohnen (BP-021.41).
            FaceButton(FaceRole.Flat,new(Left,552,109,40),"Zentrieren",()=>App.Focus(b),false,true,16,"Kamera zentrieren",null);  // ↳ Kamera wie bei den anderen geteilten Zeilen links, drei Plätze wie bei Düngen und Pflegen.
            Button(Left+115,552,113,40,"Einrichten",App.OpenFurnish,size:16,control:"Haus einrichten",advice:"Möbel, Küche, Bad, Leuchten, Pflanzen und Wandschmuck aufstellen.");  // ↳ Öffnet den Hausbau im Reiter „Einrichten“.
            Button(Left+234,552,113,40,"Wohnen",App.OpenLiving,size:16,control:"Im Haus wohnen",advice:V.S.MovedIn?"Du wohnst hier. Räume, Bett und Handgriffe im Haus.":"Einziehen, Räume mit Nutzung und Wirkung, Kochen, Lesen, Duschen und Baden.");  // ↳ Öffnet den Hausbau im Reiter „Wohnen“.
        }else FaceButton(FaceRole.Flat,new(Left,552,Span,40),"Kamera zentrieren",()=>App.Focus(b),false,true,18,null,null);  // ↳ Ohne Eintrag ändert sich das Hausfenster nicht.
        if(b.Kind=="bed"&&S.Water.Quality is {} analysis)  // ↳ Bietet „Bodenbilanz“ als Aktion an, falls b.Kind=="bed"&&S.Water.Quality is {}…
            Button(Left,602,169,40,"Salz · "+Fixed(analysis.SoilEc(b.Id))+" dS/m",()=>OpenWater(2,b.Id),size:15,control:"Bodenbilanz");  // ↳ Bietet „Bodenbilanz“ als Aktion an
        if(b.Owner==0&&b.Kind is not ("hut" or "well")){  // ↳ Führt den Zweig aus, wenn b.Owner==0&&b.Kind is not ("hut" or…
            if(b.House!=null)Button(Left,602,169,40,"Umbauen",()=>App.Open(Main.HouseTool),size:16,control:"Haus umbauen",advice:"Räume, Türen, Fenster und Beläge ändern. Nur Neues kostet.");  // ↳ Das Eigenheim ändert seinen Grundriss im Hausbau statt zu wandern (BP-021.25).
            else if(b.Kind is not ("bed" or "wood" or "apple"))Button(Left,602,169,40,b.Kind=="pond"?"Umbauen":"Versetzen",()=>App.BeginMove(b),  // ↳ Versetzen oder beim Teich Umbauen, nicht bei Beeten und Bäumen.
                blocked:V.LineMoveBlock(b)??(b.Kind=="pond"&&V.PoolAt(b.Id)!.Total>0?"Gib vor dem Umbau die Fische ab.":null));  // ↳ Bei einer freien Linie vor dem Wechsel in den Rasterentwurf den passenden Ausweg anzeigen.
            if(tile is {Crop.Length:>0}&&b.Grows){  // ↳ Führt den Zweig aus, wenn tile is {Crop.Length:>0}&&b.Grows
                bool armed=App.UprootTarget==b.Id;  // ↳ Initialisiert armed mit App.UprootTarget==b.Id
                RiskButton(Left+177,602,170,40,armed?"Ja, entfernen":"Kultur entfernen",()=>{  // ↳ Ruft RiskButton auf
                    if(!armed){  // ↳ Führt den Zweig aus, wenn !armed
                        App.UprootTarget=b.Id;  // ↳ Setzt App.UprootTarget auf b.Id
                        App.Tell("Mit Wurzeln entfernen? Keine Ernte oder Saat zurück. Das Beet bleibt.");  // ↳ Ruft App.Tell auf
                        return;  // ↳ Beendet den Aufruf
                    }  // ↳ Ende von Bedingung !armed
                    App.UprootTarget=0;  // ↳ Setzt App.UprootTarget auf 0
                    if(App.Act(V.Order("uproot",b.At)))App.Open("");  // ↳ Ruft App.Open mit "" auf, falls App.Act(V.Order("uproot",b.At))
                },armed,size:16,control:armed?"Entfernen bestätigen":"Kultur entfernen",advice:"Auch vor der Reife möglich. Das Beet bleibt erhalten.");  // ↳ Ende von anonyme Funktion
            }else if(b.Form?.Slice!=null)Button(Left+177,602,170,40,"Bereiche zeigen",()=>OpenMixedBed(b),size:16);  // ↳ Ende von Bedingung tile is {Crop.Length:>0}&&b…
            else{  // ↳ Zeigt die tatsächliche Abbausperre bereits vor der Bestätigung.
                var removal=V.CanRemoveSite(b.Id);  // ↳ Berücksichtigt auch Aufträge des Personals am ausgewählten Objekt.
                bool confirming=App.RemovePrompt;  // ↳ Ein zweiter Klick auf die unveränderte erste Ansicht bestätigt keinen Verlust.
                RiskButton(Left+177,602,170,40,confirming?"Bestätigen":b.Kind=="pot"?"Einlagern":"Abbauen",()=>{  // ↳ Erst der neu gezeichnete Knopf führt den Abbau aus.
                    if(App.Target?.Id!=b.Id||App.RemovePrompt!=confirming)return;  // ↳ Die Anfrage gehört genau zum ausgewählten Objekt.
                    if(!confirming){  // ↳ Bei Resten ersetzt die genaue Aufstellung die einfache Nachfrage.
                        pendingPots=b.Kind=="kitchen"?V.KitchenLoss(b.Id):null;potsPage=0;  // ↳ Ab jetzt gelten nur die ermittelten Mengen.
                        App.RemovePrompt=true;return;  // ↳ Die erste Wahl bucht nichts.
                    }  // ↳ Ohne Rest bleibt es beim gewohnten Ablauf.
                    App.RemovePrompt=false;  // ↳ Bei zwischenzeitlich hinzugekommenem Rest erneut nachfragen.
                    if(App.Act(V.Dismantle(b.Id),true))App.Open("");  // ↳ Ohne ausdrückliche Restfreigabe entfernt der Kern nur eine leere Küche.
                },blocked:removal.Ok?null:removal.Message,armed:confirming);  // ↳ Nennt bei einem gebundenen Ziel die zuständige Person.
            }  // ↳ Ende der Abbauauswahl.
        }  // ↳ Ende von Bedingung b.Owner==0&&b.Kind is not ("hut"…
        if(invitation!=null){  // ↳ Der Eingang bleibt auch mit vorhandener Speisekarte und Dorfführung nutzbar.
            string name=V.StrainName(invitation.Line);  // ↳ Bei gleichnamigen Gerichten verweist der Klick auf genau diese Zuchtlinie.
            string state=invitation.Pending?"Einladung":$"Geliefert {invitation.Days}/2";  // ↳ Nur bestätigte Liefertage mitzählen.
            string detail=MissingInnDay(invitation)?TooLateForDish:invitation.Pending?"Brief lesen und frei entscheiden.":invitation.FirstDay==F.Day?"Heute schon geliefert. Der nächste Liefertag ist frühestens morgen.":  // ↳ Ein zweiter Verkauf am selben Tag erfüllt den Wunsch nicht.
                invitation.Days==1?$"Noch ein Liefertag bis einschließlich Tag {invitation.Until}.":$"Noch zwei Liefertage bis einschließlich Tag {invitation.Until}.";  // ↳ Das Ende der angenommenen Einladung ist verbindlich gespeichert.
            Button(Left,652,Span,40,$"{state} · {name} ›",()=>ReturnToInn(invitation.Line),size:16,control:"Gasthausbrief vor Ort",  // ↳ Vom Gebäude direkt zur Erntewahl statt über weitere Fenster.
                advice:$"{name} · Linie {invitation.Line} · {detail} Weitere Briefe kannst du dort durchblättern.");  // ↳ Die Entscheidung und Buchung bleiben im normalen Bedienweg.
        }  // ↳ Nach zwei Liefertagen führt die Speisekarte zum abgeschlossenen Brief.
        bool perennial=tile!=null&&Bloom.Game.PerennialHerb(tile.Crop)&&b.Owner==0;  // ↳ Initialisiert perennial mit tile!=null&&Bloom.Game.PerennialHerb(tile…
        if(perennial){  // ↳ Führt den Zweig aus, wenn perennial
            Deed(b,"cutback",Left,652,170,40,false,15,"Zurückschneiden");  // ↳ Ruft Deed auf
            if(!outdoor)T("Wurzeln bleiben",Left+181,672,166,15,Green);  // ↳ Zeichnet den Text „Wurzeln bleiben“, falls !outdoor
        }  // ↳ Ende von Bedingung perennial
        if(outdoor){  // ↳ Führt den Zweig aus, wenn outdoor
            if(divide)Button(Left,652,170,40,"Mischkultur",()=>OpenMixedBed(b),size:16,control:"Mischkultur",  // ↳ Bietet „Mischkultur“ als Aktion an, falls divide
                advice:"Dieses Beet in getrennt bepflanzbare Bereiche unterteilen oder wieder vereinen.");  // ↳ Übergibt "Dieses Beet in getrennt bepflanzbare…
            Button(Left+(perennial||divide?177:0),lineBed?702:652,perennial||divide?170:Span,40,perennial||divide?(b.Raised?"Ebenerdig":"Zum Hochbeet"):b.Raised?"Wieder ebenerdig anlegen":"Zum Hochbeet umbauen",()=>{  // ↳ Bietet „Beet umbauen“ als Aktion an
                if(!App.Act(V.ChangeBed(b.Id,!b.Raised),true))return;  // ↳ Beendet den Aufruf, falls !App.Act(V.ChangeBed(b.Id,!b.Raised)…
                App.RemovePrompt=false;  // ↳ Setzt App.RemovePrompt auf false
                View.UpdateBedFocus(V.By(b.Id)!);  // ↳ Ruft View.UpdateBedFocus mit V.By(b.Id)! auf
            },blocked:V.Busy?"Schließe zuerst die laufenden Arbeiten ab.":null,size:16,control:"Beet umbauen",  // ↳ Ende von anonyme Funktion
                advice:BedAdvice(!b.Raised)+" Kostenlos. Kultur, Erde und Feldversuch bleiben erhalten.");  // ↳ Übergibt BedAdvice(!b.Raised)+" Kostenlos. Kultur,…
        }  // ↳ Ende von Bedingung outdoor
        if(b is {Kind:"glass",Owner:0})GlassAccess(b,lineBed||perennial?702:652);  // ↳ Den Rundgang unter die tatsächlich vorhandenen Kulturaktionen setzen, auch unter den Saatposten einer gekauften Handelssorte.
        if(lineBed){  // ↳ Zeigt die Saat des Beets bei Zuchtlinien, Handelssaat der Zuchtkulturen und gekauften Handelssorten.
            var strain=V.StrainOf(tile!);  // ↳ Initialisiert strain mit V.StrainOf(tile!)
            Button(Left,652,Span,40,$"{V.StrainName(strain)}   ·   {Valley.Standing(strain)}   ›",()=>OpenSeedBank(bed:b.Id,tab:0),size:15,control:"Zuchtbuch",  // ↳ Bietet „Zuchtbuch“ als Aktion an
                advice:"Merkmale, Stammbaum und Herkunft dieser Saat in der Saatgutbank ansehen.");  // ↳ Übergibt "Merkmale, Stammbaum und Herkunft dieser…
        }  // ↳ Ende von Bedingung lineBed
    }  // ↳ Ende von Info
}  // ↳ Ende von Hud
