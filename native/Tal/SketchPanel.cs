using Godot;  // ↳ Importiert Godot

namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Hud  // ↳ Definiert die Klasse Hud
{  // ↳ Beginn von Hud
    void BrushRing(float x,float z,float radius,float height){  // ↳ Projiziert eine runde Spitze am gewählten Weltpunkt ohne zusätzliche Rasterung.
        Vector2[] edge=new Vector2[41];  // ↳ Reserviert die Punkte für einen geschlossenen Pinselring.
        for(int i=0;i<edge.Length;i++){  // ↳ Steuert die Schleife mit int i=0;i<edge.Length;i++)
            var offset=Vector2.FromAngle(i*Mathf.Tau/40)*radius;  // ↳ Nutzt den Radius der tatsächlich aktiven Spitze.
            var p=View.OnGround(new(x+offset.X,height,z+offset.Y));  // ↳ Folgt der Bodenhöhe um den angegebenen Mittelpunkt.
            if(View.Eye.IsPositionBehind(p))return;  // ↳ Prüft die Bedingung (View.Eye.IsPositionBehind(p))return;
            edge[i]=View.Eye.UnprojectPosition(p);  // ↳ Setzt edge[i] auf View.Eye.UnprojectPosition(p);
        }  // ↳ Ende von BrushRing
        DrawPolyline(edge,Pine,4,true);  // ↳ Zeichnet die Orientierungshilfe in der Weltansicht.
        DrawPolyline(edge,App.Removing?Coral:Milk,2,true);  // ↳ Zeichnet die Orientierungshilfe in der Weltansicht.
        if(App.Removing)DrawLine(edge[5],edge[25],Coral,2,true);  // ↳ Prüft die Bedingung (App.Removing)DrawLine(edge[5],edge[25],Coral,2…
    }  // ↳ Ende von BrushRing
    readonly HashSet<Cell> finePixels=[];  // ↳ Verwendet dieselbe Arbeitsfläche für die rote Spur und danach für die Pinselspitze.
    void PixelEdges(IEnumerable<Cell> pixels,Color ink,bool tip){  // ↳ Zeigt die genaue Grundfläche auch dann, wenn noch keine gültige Beetkontur vorliegt.
        finePixels.Clear();finePixels.UnionWith(pixels);  // ↳ Bewertet jedes Pixel einmal, selbst wenn zwei Striche einander kreuzen.
        const int scale=FieldBrush.FineScale;  // ↳ Die Weltkoordinaten der Pixel folgen demselben Raster wie das angelegte Beet.
        int Horizontal(Cell p)=>(finePixels.Contains(p.Offset(0,-1))?0:1)|(finePixels.Contains(p.Offset(0,1))?0:4);  // ↳ Ermittelt die freien Kanten im Norden und Süden.
        foreach(var p in finePixels){  // ↳ Fasst nebeneinanderliegende Pixel mit denselben Außenkanten zu Streifen zusammen.
            int sides=Horizontal(p);var west=p.Offset(-1,0);  // ↳ An der Metergrenze beginnt wegen möglicher Geländewechsel immer ein neuer Streifen.
            if(p.X%scale!=0&&finePixels.Contains(west)&&Horizontal(west)==sides)continue;  // ↳ Der linke Nachbar zeichnet diesen Abschnitt bereits mit.
            int width=1;var east=p.Offset(1,0);  // ↳ Die kleinste Spitze trifft genau ein Pixel.
            while(east.X%scale!=0&&finePixels.Contains(east)&&Horizontal(east)==sides){width++;east=east.Offset(1,0);}  // ↳ Verlängert bis zum nächsten Knick, Loch oder Bodenmeter.
            int edges=sides|(finePixels.Contains(west)?0:8)|(finePixels.Contains(east)?0:2);  // ↳ Innere Streifengrenzen erhalten keine sichtbare Linie.
            float x=p.X/(float)scale,z=p.Z/(float)scale,w=width/(float)scale;  // ↳ Auch westlich und nördlich des Ursprungs bleiben die Zehntelmeter erhalten.
            if(tip)Boundary(x,z,w,1f/scale,Pine,0,4,0,edges);  // ↳ Eine dunkle Unterkante hält die Spitze auf heller Erde erkennbar.
            Boundary(x,z,w,1f/scale,ink,tip?.16f:.38f,2,0,edges);  // ↳ Projiziert direkt auf den Boden, damit der Zeiger beim Neigen der Kamera nicht versetzt erscheint.
        }  // ↳ Ende der Pixelstreifen.
    }  // ↳ Ende von PixelEdges.
    void FineMarks(){  // ↳ Trennt das gezeichnete Beet von der beweglichen Spitze.
        if(App.BedPreview is {Painted:{} fields} plan){  // ↳ Geprüfte Beetformen haben bereits die Konturen des späteren 3D-Modells.
            foreach(var field in fields)MarkForm(field,plan.Skipped.Contains(field.Anchor)?Coral:Mint,.38f,2,App.RaisedBeds,0);  // ↳ Auch bei einem Hochbeet bleibt die Zeichenebene auf der Wiese.
        }else if(App.FinePreview.Count>0)PixelEdges(App.FinePreview,App.FinePreview.Count<FieldBrush.MinFinePixels?Ochre:Coral,false);  // ↳ Zu kleine oder unzulässige Flächen bleiben zum Ergänzen und Radieren sichtbar.
        if(App.FineHover is Cell c&&!Covered(GetLocalMousePosition()))  // ↳ Über dem Fenster gibt es keinen Stempel auf der Wiese.
            PixelEdges(FieldBrush.FineDisc(c,App.FineRadius),App.Removing?Coral:Milk,true);  // ↳ Die Spitze entspricht genau der nächsten Änderung, auch am Kartenrand.
    }  // ↳ Ende von FineMarks.
    int lawnShown=-1;List<System.Numerics.Vector2[]> lawnLoops=[],sparedLoops=[];  // ↳ Umrisse der Mähspur, nur bei einer neuen Vorschau neu berechnet.
    void LawnMarks(){  // ↳ Zeigt die runde Wiesenspur als glatte Linie statt als Meterquadrate (BP-046.03, BP-035.05).
        if(lawnShown!=App.LawnRevision){  // ↳ Die Vorschau hat sich geändert.
            lawnShown=App.LawnRevision;var spared=App.Spared.ToHashSet();  // ↳ Meter, die der Blühsaum stehen lässt.
            lawnLoops=FieldBrush.Outline(App.LawnPreview.ToList());  // ↳ Die ganze gemalte Spur auf der eigenen Wiese.
            sparedLoops=spared.Count==0?[]:FieldBrush.Outline(App.LawnPreview.Where(p=>spared.Contains(FieldBrush.Metre(p))).ToList());  // ↳ Der Teil der Spur im Blühsaum.
        }  // ↳ Ende der Neuberechnung.
        foreach(var loop in sparedLoops)GroundLoop(loop,Ochre);  // ↳ Gold zeigt den stehenbleibenden Saum.
        foreach(var loop in lawnLoops)GroundLoop(loop,App.RoadOK?Mint:Coral);  // ↳ Grün mähbar, Rot gesperrt.
        if(App.FineHover is Cell tip&&!Covered(GetLocalMousePosition()))  // ↳ Über einem Fenster gibt es keine Spitze auf der Wiese.
            BrushRing((tip.X+.5f)/FieldBrush.FineScale,(tip.Z+.5f)/FieldBrush.FineScale,(2*App.BrushRadius+1)/2f,.22f);  // ↳ Der Ring sitzt genau am Zeiger und hat den gewählten Durchmesser.
    }  // ↳ Ende der Mähspur.
    void GroundLoop(System.Numerics.Vector2[] loop,Color ink,bool strong=true){  // ↳ Projiziert einen geschlossenen Linienzug auf den Boden.
        var line=new Vector2[loop.Length+1];  // ↳ Der letzte Punkt schließt den Zug.
        for(int i=0;i<loop.Length;i++){  // ↳ Jeder Knick des Umrisses.
            var p=View.OnGround(new(loop[i].X,.2f,loop[i].Y));  // ↳ Folgt der Geländehöhe knapp über dem Gras.
            if(View.Eye.IsPositionBehind(p))return;  // ↳ Hinter der Kamera nichts zeichnen.
            line[i]=View.Eye.UnprojectPosition(p);  // ↳ Weltpunkt in Bildschirmkoordinaten.
        }  // ↳ Ende der Punkte.
        line[^1]=line[0];  // ↳ Schließt den Umriss.
        if(strong)DrawPolyline(line,Pine,4,true);  // ↳ Dunkle Unterkante für hellen Boden, nur bei der Vorschau.
        DrawPolyline(line,ink,strong?2:1.4f,true);  // ↳ Farbige Linie in Zustandsfarbe, beim laufenden Halt schmaler.
    }  // ↳ Ende des Linienzugs.
    void SketchMarks()  // ↳ Definiert die Aktion SketchMarks
    {  // ↳ Beginn von SketchMarks
        if(App.InkBed){InkMarks();return;}  // ↳ Verwendet die Zentimeterkontur ohne überlagerte Feldgrenzen.
        if(App.FineBed){FineMarks();return;}  // ↳ Das Zehn-Zentimeter-Raster behält seine Pixelränder.
        if(App.FineLawn){LawnMarks();return;}  // ↳ Mähen, Abtragen und Ansaat zeigen denselben glatten Umriss ohne Meterquadrate.
        if(App.RoundBrush&&App.Hover is Cell centre&&!Covered(GetLocalMousePosition()))  // ↳ Zeigt die Meterbreite nur über freier Wiese.
            BrushRing(centre.X+.5f,centre.Z+.5f,App.BrushRadius+.5f,.22f);  // ↳ Der Beetpinsel im Meterraster behält seine Spitze.
        if(App.Tool=="hoe"){  // ↳ Führt den Zweig aus, wenn App.Tool=="hoe"
            if(App.BedPreview is not {} beds)return;  // ↳ Beendet den Aufruf, falls App.BedPreview is not {} beds
            if(beds.Painted is {} fields){  // ↳ Prüft die Bedingung (beds.Painted is {} fields)
                foreach(var field in fields)MarkForm(field,beds.Skipped.Contains(field.Anchor)?Coral:Mint,.38f,2,App.RaisedBeds);  // ↳ Steuert die Schleife mit var field in…
                return;  // ↳ Beendet den Aufruf.
            }  // ↳ Ende von SketchMarks
            if(beds.Form is {} shape){  // ↳ Führt den Zweig aus, wenn beds.Form is {} shape
                MarkForm(shape,beds.Ready.Count==1?Mint:Coral,.32f,2,App.RaisedBeds);  // ↳ Ruft MarkForm auf
                return;  // ↳ Beendet den Aufruf
            }  // ↳ Ende von Bedingung beds.Form is {} shape
            foreach(var p in beds.Ready)Boundary(p.X,p.Z,2,2,Mint,.34f,1.8f,App.RaisedBeds?Architecture.FieldLift+.13f:.13f);  // ↳ Verarbeitet jedes p aus beds.Ready
            foreach(var p in beds.Skipped)Boundary(p.X,p.Z,2,2,Coral,.22f,1.8f);  // ↳ Verarbeitet jedes p aus beds.Skipped
            return;  // ↳ Beendet den Aufruf
        }  // ↳ Ende von Bedingung App.Tool=="hoe"
        var stroke=App.RoadPreview;  // ↳ Initialisiert stroke mit App.RoadPreview
        var outline=stroke.ToHashSet();  // ↳ Initialisiert outline mit stroke.ToHashSet()
        var tint=App.RoadOK?Mint:Coral;  // ↳ Initialisiert tint mit je nach App.RoadOK entweder Mint oder Coral
        var existing=S.Sites.Where(b=>b.Owner==0&&b.Kind==App.Plan).Select(b=>b.At).ToHashSet();  // ↳ Initialisiert existing mit S.Sites.Where(b=>b.Owner==0&&b.Kind==App…
        if(App.PrecisePath&&App.ArcPreview is {} arc){  // ↳ Prüft die Bedingung (App.Radial&&App.ArcPreview is {} arc)
            ArcMarks(arc,existing,tint);MergeMarks();  // ↳ Zeigt die neue Wegfläche und die Felder, die „Einmünden“ ganz belegt.
            return;  // ↳ Beendet den Aufruf.
        }  // ↳ Ende von SketchMarks
        foreach(var p in stroke){  // ↳ Verarbeitet jedes p aus stroke
            int edges=(outline.Contains(p.Offset(0,-1))?0:1)|(outline.Contains(p.Offset(1,0))?0:2)|  // ↳ Initialisiert edges mit (outline.Contains(p.Offset(0,-1))?0:1)|…
                (outline.Contains(p.Offset(0,1))?0:4)|(outline.Contains(p.Offset(-1,0))?0:8);  // ↳ Ergänzt den Wert für edges
            Boundary(p.X,p.Z,1,1,existing.Contains(p)?Ice:tint,.45f,2.4f,edges:edges);  // ↳ Ruft Boundary auf
            if(App.Plan=="path"&&App.Pavers&&!existing.Contains(p)&&View.Distance<48)  // ↳ Ruft Boundary auf, falls App.Plan=="path"&&App.Pavers&&!existing…
                Boundary(p.X+.1f,p.Z+.14f,.8f,.72f,Pine,.06f,1.1f);  // ↳ Ruft Boundary auf
        }  // ↳ Ende von Schleife über stroke
        MergeMarks();  // ↳ Auch eine Rasterstrecke kann in einen gezeichneten Weg münden.
        if(App.Chord is {} bend&&App.Hover is Cell hand){  // ↳ Führt den Zweig aus, wenn App.Chord is {} bend&&App.Hover is Cell…
            Vector3 a=WorldView.Grid(bend.a),b=WorldView.Grid(bend.b),control=WorldView.Grid(hand);  // ↳ Legt a, b, control vom Typ Vector3 an
            a=View.OnGround(a);b=View.OnGround(b);control=View.OnGround(control);  // ↳ Setzt a auf View.OnGround(a)
            var camera=View.Eye;  // ↳ Initialisiert camera mit View.Eye
            if(camera.IsPositionBehind(a)||camera.IsPositionBehind(b)||camera.IsPositionBehind(control))return;  // ↳ Beendet den Aufruf, falls camera.IsPositionBehind(a)||camera…
            var u=camera.UnprojectPosition(a);var v=camera.UnprojectPosition(b);var m=camera.UnprojectPosition(control);  // ↳ Initialisiert u mit camera.UnprojectPosition(a)
            DrawDashedLine(u,m,Milk,1.75f,7);DrawDashedLine(m,v,Milk,1.75f,7);  // ↳ Ruft DrawDashedLine auf
            foreach(var point in new[]{u,m,v}){  // ↳ Verarbeitet jedes point aus new[]{u,m,v}
                DrawCircle(point,7,Pine);  // ↳ Ruft DrawCircle auf
                DrawCircle(point,4,point==m?Ochre:Milk);  // ↳ Ruft DrawCircle auf
            }  // ↳ Ende von Schleife über new[]{u,m,v}
        }  // ↳ Ende von Bedingung App.Chord is {} bend&&App.Hover…
    }  // ↳ Ende von SketchMarks

    string BedTradeoff(bool raised){  // ↳ Definiert BedTradeoff mit Rückgabetyp string
        string weed=F.Options.Weeds?raised?"Halbes Unkrautrisiko":"Normales Unkrautrisiko":"Unkraut aus";  // ↳ Initialisiert weed mit je nach F.Options.Weeds entweder raised?"Halbes… oder "Unkraut aus"
        string water=!F.Options.Reserve?"Reserve aus":raised?$"−{Bloom.Game.RaisedDrain} Pkt. Feuchte":"kein Mehrbedarf";  // ↳ Initialisiert water mit je nach !F.Options.Reserve entweder "Reserve aus" oder raised?$"−{Bloom…
        return weed+" · "+water;  // ↳ Liefert weed+" · "+water
    }  // ↳ Ende von BedTradeoff
    string BedAdvice(bool raised){  // ↳ Definiert BedAdvice mit Rückgabetyp string
        string effect=raised?$"Bei Wachstum halbiert sich die Chance auf neues Unkraut. Das Beet verliert dabei nachts bis zu {Bloom.Game.RaisedDrain} zusätzliche Prozentpunkte Bodenfeuchte.":  // ↳ Initialisiert effect mit je nach raised entweder $"Bei Wachstum… oder "Die Erde hält…
            "Die Erde hält mehr Wasser als im Hochbeet. Bei Wachstum gilt die normale Chance auf neues Unkraut.";  // ↳ Ergänzt den Wert für effect
        return effect+(!F.Options.Weeds?" Unkraut ist ausgeschaltet.":"")+(!F.Options.Reserve?" Ohne Wasserreserve entfällt der Unterschied beim Wasser.":"");  // ↳ Liefert effect+(!F.Options.Weeds?" Unkraut ist…
    }  // ↳ Ende von BedAdvice
    string FineArea(){  // ↳ Auch gesperrte Spuren zeigen die wirklich markierte Fläche statt null fertiger Beete.
        decimal area=App.FinePreview.Count/(decimal)(FieldBrush.FineScale*FieldBrush.FineScale);  // ↳ Ein Pixel trägt genau einen Hundertstel Quadratmeter bei.
        return area.ToString("0.00",System.Globalization.CultureInfo.GetCultureInfo("de-DE"))+" m²";  // ↳ Zeigt den Unterschied zwischen 0,49 und 0,50 m² unabhängig von der Rechnersprache.
    }  // ↳ Ende von FineArea.
    string? BedSwitchReason()=>App.Drag!=null?"Beende zuerst den Strich.":App.Draft==null?null:  // ↳ Verhindert einen unbemerkten Verlust der Zeichnung beim Wechsel.
        "Lege die Beete an oder löse den Entwurf vor dem Wechsel.";  // ↳ Ein bewusstes Lösen gibt auch einen gesperrten Entwurf frei.
    void BrushMode(){  // ↳ Hält die drei Ausrichtungen an derselben Stelle der Pinselansicht.
        var blocked=BedSwitchReason();  // ↳ Die gespeicherten Punkte eines Strichs behalten ihre Einheit.
        ChoiceButton(Left,468,111,37,"Frei",()=>{  // ↳ Führt aus beiden festen Rastern zum freien Zeichnen zurück.
            if(App.InkBed)return;  // ↳ Ein erneuter Klick verändert das aktive Werkzeug nicht.
            App.Layout=PlotStyle.InkBed;App.ResetDrawing();App.InkTool("Malen");  // ↳ Beginnt den leeren Entwurf wieder mit der freien Rundspitze.
        },blocked,App.InkBed,size:16,advice:"Folge der Maus ohne Raster. Die Breite stellst du in Zentimetern ein.");  // ↳ Erklärt den Unterschied zwischen Ausrichtung und Breite.
        ChoiceButton(Left+118,468,111,37,"10 cm",()=>App.SetFineBed(true),blocked,App.FineBed,size:16,control:"Fein 10 cm",  // ↳ Behält die bisherige Steuerkennung für das feine Raster.
            advice:"Male in einem Raster von 10 × 10 cm. Für ein Beet brauchst du mindestens 50 Felder.");  // ↳ Nennt die Größe und die Mindestfläche.
        ChoiceButton(Left+236,468,111,37,"1 m",()=>App.SetFineBed(false),blocked,App.Layout==PlotStyle.Paint,size:16,control:"Meterpinsel",  // ↳ Bewahrt den Meterpinsel als ausdrückliche Rasterwahl.
            advice:"Richte die Spitze auf ganze Meterfelder aus. Die Breite bestimmt, wie viele Felder du auf einmal markierst.");  // ↳ Beschreibt die Wirkung auf die Spur.
    }  // ↳ Ende von BrushMode.
    void GardenPanel()  // ↳ Zeigt zuerst die Art der Anlage und darunter nur die passenden Formen.
    {  // ↳ Beginn von GardenPanel
        Side("Garten   /   Handarbeit","Beete anlegen",630);  // ↳ Öffnet die gemeinsame Beetplanung.
        bool group=!App.PaintBed&&!App.SingleBed;  // ↳ Auch geladene Vorlagen wählen den Reiter anhand ihrer tatsächlichen Form.
        void SelectForm(PlotStyle layout){  // ↳ Wechselt die Zeichenart innerhalb der gemeinsamen Planung.
            if(App.Layout!=layout){  // ↳ Bewahrt beim erneuten Anwählen derselben Form die Zeichnung.
                App.ResetDrawing();App.Layout=layout;App.NoteTime=0;App.PlanTurn=0;  // ↳ Beginnt eine neue Form ohne alte Drehung.
            }  // ↳ Ende des Formwechsels.
            App.Eraser=false;  // ↳ Ein gewähltes Zeichenwerkzeug ergänzt wieder eine Fläche.
            if(App.InkBed)App.InkTool("Malen");else App.UpdateDraft();  // ↳ Aktualisiert die Vorschau passend zur neuen Form.
        }  // ↳ Ende von SelectForm.
        var blocked=BedSwitchReason();  // ↳ Der andere Reiter bleibt bei einem offenen Entwurf geschützt.
        TabButton(Left,224,168,37,"Einzelformen",()=>{if(group)SelectForm(PlotStyle.InkBed);},group?blocked:null,!group,size:16,  // ↳ Öffnet die freie Zeichnung nur beim tatsächlichen Reiterwechsel.
            advice:"Zeichne einzelne Beete. Mit dem Pinsel kannst du mehrere getrennte Flächen anlegen.");  // ↳ Auch getrennte Pinselinseln bleiben möglich.
        TabButton(Left+178,224,169,37,"Beetgruppe",()=>{if(!group)SelectForm(PlotStyle.Rectangle);},group?null:blocked,group,size:16,  // ↳ Beginnt eine neue Gruppe mit einer rechteckigen Anordnung.
            advice:"Ordne Beete von je 2 × 2 m an und passe die Abstände vor dem Anlegen an.");  // ↳ Beschreibt die gemeinsame Größe aller Gruppenformen.
        void Form(int index,string label,PlotStyle layout,string tip,string? control=null){  // ↳ Teilt die zweite Zeile in vier gleich hohe Schaltflächen.
            ChoiceButton(Left+88*index,269,83,37,label,()=>SelectForm(layout),App.Layout==layout,size:15,control:control,advice:tip);  // ↳ Die bisherige Kennung bleibt auch bei neuer Beschriftung erhalten.
        }  // ↳ Ende von Form.
        if(group){  // ↳ Jede Gruppenform plant einzelne Beete mit vier Quadratmetern.
            Form(0,"Rechteck",PlotStyle.Rectangle,"Ziehe ein Rechteck für mehrere Beete von je 2 × 2 m auf.");  // ↳ Verteilt die Beete in einem Rechteck.
            Form(1,"Stempel",PlotStyle.Marks,"Setze Beete mit je 2 × 2 m. Ein weiterer Klick entfernt einen Stempel.","Gruppen");  // ↳ Hält den bisherigen Gruppenpinsel erreichbar.
            Form(2,"Umriss",PlotStyle.Outline,"Zeichne den Rand der Gruppe. Nur ganze Beete passen hinein.");  // ↳ Füllt einen frei gezogenen Rand mit ganzen Beeten.
            Form(3,"Punkte",PlotStyle.Corners,"Setze die Ecken der Gruppe und verschiebe sie bei Bedarf.");  // ↳ Bietet nachträglich verstellbare Eckpunkte.
        }else{  // ↳ Jede zusammenhängende Fläche bildet ein eigenes Beet.
            Form(0,"Pinsel",App.PaintBed?App.Layout:PlotStyle.InkBed,"Male frei oder wähle unter dem Pinsel ein Raster.");  // ↳ Beim erneuten Anklicken bleibt ein gewähltes Pinselraster erhalten.
            Form(1,"Oval",PlotStyle.Oval,"Für einen Kreis gleich breit und hoch ziehen. Sonst entsteht ein Oval.");  // ↳ Zeigt die runde Einzelbeetform.
            Form(2,"Dreieck",PlotStyle.Triangle,"Von der Spitze zur Grundseite ziehen.");  // ↳ Verwendet die bestehende Dreiecksform.
            Form(3,"Freiform",PlotStyle.Polygon,"Ein einzelnes Beet mit eigenen Ecken zeichnen.");  // ↳ Öffnet das Zeichnen mit einzelnen Eckpunkten.
        }  // ↳ Ende der Formauswahl.
        if(App.InkBed)InkControls();  // ↳ Zeigt den freien Pinsel zunächst ohne Raster.
        else if(App.PaintBed){  // ↳ Bietet nach ausdrücklicher Wahl die festen Breiten an.
            if(App.FineBed)RangeField("finebrush","Breite",Left,321,Span,10+20*App.FineRadius,10,50,n=>App.SetFineRadius((n-10)/20),"cm",20,  // ↳ Drei Spitzen treffen ein, drei oder fünf Pixel in der Breite.
                hint:"Jedes Pixel misst 10 × 10 cm. Umschalt radiert. Strg + Mausrad ändert die Breite.");  // ↳ Die Pixelgröße in der Spielwelt bleibt beim Zoomen gleich.
            else RangeField("brush","Breite",Left,321,Span,2*App.BrushRadius+1,1,2*FieldBrush.Limit+1,n=>App.SetBrush((n-1)/2),"m",2,  // ↳ Behält die bisherige Meterbreite und die Kennung des Reglers.
                hint:"Für kleinere Schritte wähle „10 cm“. Strg + Mausrad ändert die Breite für den nächsten Zug.");  // ↳ Verweist für feine Formen auf den Rasterwechsel.
            ChoiceButton(Left,369,168,37,"Malen",()=>{if(App.Eraser)App.ToggleEraser();},!App.Eraser,size:16);  // ↳ Zeigt „Malen“ mit der zugehörigen Bedienaktion.
            ChoiceButton(Left+178,369,169,37,"Radierer",()=>{if(!App.Eraser)App.ToggleEraser();},App.Eraser,size:16);  // ↳ Zeigt „Radierer“ mit der zugehörigen Bedienaktion.
            Button(Left,413,168,37,"Rückgängig",()=>App.StepPoint(false),blocked:App.HasUndo?null:"Zeichne den ersten Strich.",size:16);  // ↳ Zeigt „Rückgängig“ mit der zugehörigen Bedienaktion.
            Button(Left+178,413,169,37,"Wiederholen",()=>App.StepPoint(true),blocked:App.HasRedo?null:"Nimm zuerst einen Strich zurück.",size:16);  // ↳ Zeigt „Wiederholen“ mit der zugehörigen Bedienaktion.
            BrushMode();  // ↳ Bietet dieselbe Rasterwahl wie im freien Pinsel.
        }else if(App.SingleBed){  // ↳ Wechselt zum Alternativzweig.
            T("Ein zusammenhängendes Beet",Left,338,Span,20,Green,false,true);  // ↳ Zeichnet den Text „Ein zusammenhängendes Beet“
            Hint(App.Nodes?"Ecken anklicken und ziehen. Entf löscht die markierte Ecke. Die letzte Kante schließt sich automatisch.":  // ↳ Ruft Hint auf
                App.Layout==PlotStyle.Oval?"Ziehe Breite und Höhe auf. Für einen Kreis wähle gleiche Maße.":"Von der Spitze zur Grundseite ziehen. +90° dreht das Beet. Für ein schiefes Dreieck mit Freiform drei Ecken setzen.",  // ↳ Verknüpft die Teilausdrücke mit ==
                Left,367,Span,Fade,16,20);  // ↳ Übergibt Left
            Hint("Die Fläche bestimmt den Bedarf. Für mehrere Kulturen danach das leere Beet wählen und aufteilen.",Left,449,Span,Green,16,20);  // ↳ Ruft Hint auf
        }else{  // ↳ Ende von Bedingung App.SingleBed
            ChoiceButton(Left,321,168,37,"2-m-Raster",()=>{App.Aligned=true;App.UpdateDraft();},App.Aligned,size:16);  // ↳ Ruft ChoiceButton auf
            ChoiceButton(Left+178,321,169,37,"Metergenau",()=>{App.Aligned=false;App.UpdateDraft();},!App.Aligned,size:16);  // ↳ Ruft ChoiceButton auf
            RangeField("rows","Reihenlücke",Left,376,Span,App.RowGap,0,4,n=>{App.RowGap=n;App.UpdateDraft();},"m");  // ↳ Ruft RangeField auf
            RangeField("beds","Beetlücke",Left,422,Span,App.BedGap,0,4,n=>{App.BedGap=n;App.UpdateDraft();},"m");  // ↳ Ruft RangeField auf
            Toggle("across",Left,470,214,"Reihen drehen",App.Across,v=>{App.Across=v;App.UpdateDraft();},"Abstände über die andere Achse anwenden");  // ↳ Ruft Toggle auf
            Button(Left+224,470,123,36,"Vorgaben",()=>{App.RowGap=App.BedGap=0;App.Across=App.RaisedBeds=false;App.Aligned=true;App.UpdateDraft();},size:16);  // ↳ Bietet „Vorgaben“ als Aktion an
        }  // ↳ Ende von Alternativzweig
        ChoiceButton(Left,516,168,37,"Ebenerdig",()=>App.RaisedBeds=false,!App.RaisedBeds,size:16,advice:BedAdvice(false));  // ↳ Ruft ChoiceButton auf
        ChoiceButton(Left+178,516,169,37,"Hochbeet",()=>App.RaisedBeds=true,App.RaisedBeds,size:16,advice:BedAdvice(true));  // ↳ Ruft ChoiceButton auf
        Box(Left,562,Span,62,Pine,13);  // ↳ Ruft Box auf
        var plan=App.BedPreview;  // ↳ Initialisiert plan mit App.BedPreview
        int nBeds=plan?.Ready.Count??0;  // ↳ Initialisiert nBeds mit plan?.Ready.Count oder ersatzweise 0
        bool small=App.FineBed&&App.FinePreview.Count<FieldBrush.MinFinePixels;  // ↳ Zeigt den Fortschritt zum ersten nutzbaren Beet.
        string fineState=small?$"{App.FinePreview.Count} / {FieldBrush.MinFinePixels} Pixel":plan is {Hint.Length:>0}?"gesperrt":$"{nBeds} bereit";  // ↳ Bis zur Mindestgröße zum Weitermalen einladen.
        T(App.InkBed?InkSummary():App.FineBed?$"{FineArea()} · {fineState}":  // ↳ Verwendet dieselbe Pixelzahl wie die Fachprüfung.
            App.PaintBed?$"{plan?.Area??0:0.##} m² · {nBeds} bereit · {plan?.Skipped.Count??0} gesperrt":plan?.Form is {} form?$"{form.Width} × {form.Depth} m · {form.Area:0.##} m² · 1 Beet":  // ↳ Zeigt den Hinweis zur aktuellen Auswahl.
            $"{nBeds*4} m² · {nBeds} Saatportionen · {plan?.Skipped.Count??0} ausgelassen",Left+12,580,323,15,Milk);  // ↳ Ergänzt die Argumente von T
        T(BedTradeoff(App.RaisedBeds),Left+12,605,323,15,Sub);  // ↳ Ruft T auf
        bool stop=plan is {Hint.Length:>0}&&(App.InkBed||App.PaintBed||nBeds==0);  // ↳ Auch ein ganz gesperrtes Rechteck nennt den tatsächlichen Grund an der Schaltfläche.
        Hint(App.InkBed?InkHint():App.PaintBed&&App.PadAim&&!stop?PadPaintHint("Mit A und Stick malen, ↑ ↓ ändern die Breite."):App.FineBed&&App.FinePreview.Count==0?"Ziehe mit der linken Maustaste über die Wiese. 50 Pixel ergeben 0,50 m².":App.PaintBed?(stop?plan!.Hint:App.Draft==null?"Strg + Mausrad ändert die Größe. Umschalt entfernt.":"Enter legt die Beete an. Strg + Z nimmt einen Strich zurück."):App.SingleBed?(App.ShapeError!=""?App.ShapeError:plan?.Hint is {Length:>0} reason?reason:"Grün passt. Rot markiert eine gesperrte Fläche."):  // ↳ Zeigt den Hinweis zur aktuellen Auswahl, mit dem Gamepad bei Beeten mit Pinsel die Knöpfe statt Maus und Rad (BP-100.08).
            App.Brush?"Ziehen ergänzt. Klick auf Markierung oder Umschalt + Ziehen entfernt. Strg + Z macht rückgängig.":  // ↳ Ergänzt die Argumente von Hint
            App.Nodes?"Nur ganze Beete passen in den Umriss. Entf löscht die gewählte Ecke.":  // ↳ Ergänzt die Argumente von Hint
            App.Draft!=null?"Abstände bis zur Bestätigung anpassen. Aussaat separat unter Saatgut.":  // ↳ Verknüpft die Teilausdrücke mit !=
            App.Layout==PlotStyle.Outline?"Eine freie Kontur zeichnen. Beim Loslassen schließt sich der Umriss.":  // ↳ Verknüpft die Teilausdrücke mit ==
            "Eine Fläche aufziehen. Jedes Beet misst 2 × 2 m.",Left,App.FineBed?638:642,Span,Fade,App.FineBed?15:16,App.FineBed?17:20);  // ↳ Ergänzt die Argumente von Hint
        if(MeadowReturn()!=null)Button(Left,689,101,43,"Zur Wiese",ShowOwnMeadow,size:16,  // ↳ Ein ausdrücklicher Klick ersetzt das Lösen auf vollständig fremdem Grund.
            advice:"Auswahl lösen und einen freien Platz auf deiner Wiese zeigen. Es wird kein Beet angelegt.");  // ↳ Erklärt die Kamerafahrt und die unverbindliche Auswahl.
        else Button(Left,689,101,43,"Lösen",App.ResetDrawing,  // ↳ Bei nutzbaren eigenen Punkten bleiben die vorhandenen Korrekturmöglichkeiten bestehen.
            blocked:App.Draft!=null?null:"Zeichne zuerst den Verlauf.",size:16);  // ↳ Eine leere Auswahl kann nicht gelöst werden.
        Button(Left+111,689,236,43,"Beete anlegen",App.ConfirmStroke,  // ↳ Bietet „Beete anlegen“ als Aktion an
            blocked:stop?plan!.Hint:(App.Draft!=null&&nBeds>0)?null:"Markiere einen freien Platz auf deiner Wiese.",primary:true);  // ↳ Legt den Eintrag blocked fest.
    }  // ↳ Ende von GardenPanel

    void MergeMarks(){foreach(var p in App.MergeFields)Boundary(p.X,p.Z,1,1,Ochre,.3f,2.4f);}  // ↳ Rahmt jedes gemeinsame Meterfeld ganz ein, das „Einmünden“ vollständig mit Weg belegt (BP-015.01).
    void ArcMarks(CircularWalk arc,HashSet<Cell> existing,Color tint){  // ↳ Projiziert die tatsächlichen Wegflächen, die Mittellinie und die beiden Enden.
        var shape=arc.Layout();  // ↳ Ermittelt shape für ArcMarks.
        if(App.Chord!=null&&arc.Bend is {} control)CurveHandles(arc,control);  // ↳ Verbindet die festen Enden mit dem aktuellen Kontrollpunkt.
        if(shape.Spine.Count<2){  // ↳ Prüft die Bedingung (shape.Spine.Count<2)
            Boundary(arc.Start.X,arc.Start.Z,1,1,Ochre,.22f,2);  // ↳ Ruft Boundary auf.
            if(arc.End!=arc.Start)Boundary(arc.End.X,arc.End.Z,1,1,Coral,.22f,2);  // ↳ Prüft die Bedingung (arc.End!=arc.Start)Boundary(arc.End.X,arc.End.Z…
            return;  // ↳ Beendet den Aufruf.
        }  // ↳ Ende von ArcMarks
        if(App.Plan=="path")foreach(var (cell,patches) in shape.Tiles){  // ↳ Steuert die Schleife mit var (cell,patches) in shape.Tiles)
            Color[] color=[(existing.Contains(cell)?Ice:tint) with{A=.52f}];  // ↳ Ergänzt ArcMarks um Color[]…
            foreach(var patch in patches){  // ↳ Steuert die Schleife mit var patch in patches)
                Vector2 a=default,b=default;  // ↳ Ergänzt ArcMarks um Vector2 a=default,b=default;
                for(int i=0;i<patch.Count;i++){  // ↳ Steuert die Schleife mit int i=0;i<patch.Count;i++)
                    var v=patch[i].At;  // ↳ Ermittelt v für ArcMarks.
                    var point=View.OnGround(new(v.X,.14f,v.Y));  // ↳ Ermittelt point für ArcMarks.
                    if(View.Eye.IsPositionBehind(point))break;  // ↳ Prüft die Bedingung (View.Eye.IsPositionBehind(point))break;
                    var c=View.Eye.UnprojectPosition(point);  // ↳ Ermittelt c für ArcMarks.
                    if(i==0)a=c;  // ↳ Prüft die Bedingung (i==0)a=c;
                    if(i>=2)DrawPrimitive([a,b,c],color,[]);  // ↳ Prüft die Bedingung (i>=2)DrawPrimitive([a,b,c],color,[]);
                    b=c;  // ↳ Setzt b auf c;
                }  // ↳ Ende von ArcMarks
            }  // ↳ Ende von ArcMarks
        }  // ↳ Ende von ArcMarks
        Vector2[] line=new Vector2[shape.Spine.Count];  // ↳ Ergänzt ArcMarks um Vector2[] line=new…
        for(int i=0;i<line.Length;i++){  // ↳ Steuert die Schleife mit int i=0;i<line.Length;i++)
            var p=shape.Spine[i];  // ↳ Ermittelt p für ArcMarks.
            var v=View.OnGround(new(p.X,.17f,p.Y));  // ↳ Ermittelt v für ArcMarks.
            if(View.Eye.IsPositionBehind(v))return;  // ↳ Prüft die Bedingung (View.Eye.IsPositionBehind(v))return;
            line[i]=View.Eye.UnprojectPosition(v);  // ↳ Setzt line[i] auf View.Eye.UnprojectPosition(v);
        }  // ↳ Ende von ArcMarks
        DrawPolyline(line,Pine,4,true);DrawPolyline(line,tint,2,true);  // ↳ Zeichnet die Orientierungshilfe in der Weltansicht.
        if(App.Plan=="fence")foreach(var cell in App.RoadPreview)  // ↳ Zeigt bei Zäunen die vom Kern vorgesehenen Pfosten.
            foreach(var post in FenceTrace.For(arc)[cell].Posts){  // ↳ Nutzt dieselben Stützpunkte wie die gebaute Strecke.
                var at=View.OnGround(new(post.X,.18f,post.Y));  // ↳ Passt die Markierung der Bodenhöhe an.
                if(!View.Eye.IsPositionBehind(at))DrawCircle(View.Eye.UnprojectPosition(at),3,Milk);  // ↳ Blendet Pfosten hinter der Kamera aus.
            }  // ↳ Ende der Pfostenvorschau.
        DrawCircle(line[0],5,Milk);DrawCircle(line[^1],5,tint);  // ↳ Ruft DrawCircle auf.
    }  // ↳ Ende von ArcMarks
    void LaneControls()  // ↳ Definiert die Aktion LaneControls
    {  // ↳ Beginn von LaneControls
        bool path=App.Plan=="path";  // ↳ Trennlinie zwischen einzelnen Zäunen und einer begehbaren Fläche.
        string? blockedMode=!App.StraightPath&&(App.Chord!=null||App.Draft!=null||App.Drag!=null)?"Verwirf oder baue zuerst die gezeichnete Strecke.":null;  // ↳ Verhindert Maßstabswechsel bei laufenden Kurven und Punktfolgen.
        string[] styles=path?["Gerade","Kurve","Freihand","Punkte","Radius"]:["Gerade","Kurve","Freihand","Punkte"];  // ↳ Ergänzt LaneControls um string[]…
        int[] widths=path?[65,58,77,64,67]:[83,83,83,83];  // ↳ Ergänzt LaneControls um int[]…
        int left=Left;  // ↳ Setzt left auf Left;
        for(int i=0;i<styles.Length;i++){  // ↳ Wiederholt den Schritt, solange i<styles.Length
            int index=i;  // ↳ Initialisiert index mit i
            ChoiceButton(left,449,widths[i],37,styles[i],()=>{  // ↳ Ruft ChoiceButton auf.
                App.ResetDrawing();App.Trace=(Main.TraceMode)index;  // ↳ Ruft App.ResetDrawing auf
            },(int)App.Trace==i,size:path?14:15);  // ↳ Ergänzt LaneControls um },(int)App.Trace==i,size:path?14:15)…
            left+=widths[i]+(path?4:5);  // ↳ Aktualisiert left über += mit widths[i]+(path?4:5);
        }  // ↳ Ende von Zählschleife
        if(App.Plan=="path"){  // ↳ Führt den Zweig aus, wenn App.Plan=="path"
            RangeField("path","Breite",Left,496,Span,App.PathWidth,1,5,n=>{App.PathWidth=n;App.UpdateDraft();},"m");  // ↳ Ruft RangeField auf
            if(App.Radial){  // ↳ Die Kreisbogenbedienung belegt anstelle des Rasterumschalters dieselbe Zeile.
                RangeField("curve.radius","Radius",Left,539,Span,App.BendRadius,1,72,n=>{App.BendRadius=n;App.UpdateDraft();},"m",hint:"Kleiner Radius für enge Bögen. Der Durchmesser muss mindestens bis zum Ende reichen.");  // ↳ Zeigt „Radius“ mit der zugehörigen Bedienaktion.
                SwitchButton(Left,585,134,37,"Seite   ·   R",App.FlipBend,on:App.ReverseBend,size:16,control:"Bogenseite wechseln");  // ↳ Zeigt „Seite   ·   R“ mit der zugehörigen Bedienaktion.
            }  // ↳ Ende von LaneControls
            Choice("paving",App.Radial?Left+143:Left,585,App.Radial?Span-143:Span,App.Radial?["Kies · 1 €/m²","Pflaster · 3 €/m²"]:["Kies     ·     1 €/m²     ·     2,45 m/s","Pflaster     ·     3 €/m²     ·     2,85 m/s"],  // ↳ Ruft Choice auf.
                App.Pavers?1:0,n=>{App.Pavers=n==1;App.UpdateDraft();},"Nur neu angelegte Stücke werden berechnet.");  // ↳ Übergibt App.Pavers?1:0
        }else{  // ↳ Ende von Bedingung App.Plan=="path"
            if(App.StraightPath)Button(Left,496,Span,36,$"Einzelstück drehen    ·    R    {App.PlanTurn*90}°",App.TurnLane,size:17);  // ↳ Wählt die Achse eines geklickten Zaunstücks.
            else T("Holzzaun   ·   "+styles[(int)App.Trace],Left,517,Span,16,Fade);  // ↳ Zeigt die aktuelle Zeichenart ohne wirkungslose Drehoption.
            T(App.PrecisePath?"2 € je angefangenem Meter":"2 € je Rasterfeld",Left,603,Span,16,Fade);  // ↳ Der Kern ermittelt die Anzahl der einzelnen Abschnitte.
        }  // ↳ Ende der Zaunoptionen.
        if(!App.Radial){  // ↳ Zeigt die gleiche Ausrichtung für Wege und Zäune.
            ChoiceButton(Left,539,168,37,"Frei",()=>App.AlignPath(true),blockedMode,App.FreeStraight,size:16,advice:"Setzt Enden und Zwischenpunkte zentimetergenau.");  // ↳ Zeigt die freie Ausrichtung mit ihren genauen Punkten.
            ChoiceButton(Left+176,539,171,37,"Raster",()=>App.AlignPath(false),blockedMode,!App.FreeStraight,size:16,advice:"Verwendet ganze Meterfelder einschließlich beider Enden.");  // ↳ Erhält die bisherige Zeichenweise auf Wunsch.
        }  // ↳ Ende der Ausrichtungswahl.
        Twofold(App.RoadHint!=""?App.RoadHint:"Strecke auf der Wiese ziehen",Left,648,Span,15,App.RoadOK||App.RoadHint==""?Ink:Rust,true,19,14);  // ↳ Hinweis zur aktuellen Auswahl, lange Angaben in zwei Zeilen über den Tasten (BP-105.05).
        bool pending=App.Chord!=null||App.Draft!=null;  // ↳ Initialisiert pending mit App.Chord!=null||App.Draft!=null
        Button(Left,678,132,42,pending?"Verwerfen":"Rücknahme",()=>{if(App.Nodes&&App.Draft!=null)App.ResetDrawing();else App.UndoDrawing();},  // ↳ Zeigt „Verwerfen“ mit der zugehörigen Bedienaktion.
            blocked:(pending||V.CanUndoLine)?null:"Es gibt keine Kurve oder neue Strecke zum Zurücknehmen.",size:16,control:pending?"Kurve abbrechen":"Bau zurücknehmen");  // ↳ Übergibt (pending||V.CanUndoLine)?null:"Es gibt…
        Button(Left+142,678,205,42,App.MergeOffer?"Einmünden":"Strecke bauen",App.ConfirmStroke,  // ↳ Trifft die Strecke einen gezeichneten Weg, heißt die Bauaktion „Einmünden“.
            blocked:(App.Draft!=null&&App.RoadOK)?null:App.Draft==null?"Setze die Punkte der Strecke.":App.ShapeError!=""?App.ShapeError:"Prüfe Zugang, Guthaben und Verlauf.",primary:true,size:17,  // ↳ Übergibt (App.Draft!=null&&App.RoadOK)?null:App…
            advice:App.MergeOffer?"Verbindet die Strecke mit dem vorhandenen Weg. Die markierten gemeinsamen Meterfelder werden ganz belegt, im Belag des vorhandenen Wegs.":null);  // ↳ Erklärt vor der Wahl, was die Einmündung am vorhandenen Weg ändert.
    }  // ↳ Ende von LaneControls
    void SketchStatus()  // ↳ Definiert die Aktion SketchStatus
    {  // ↳ Beginn von SketchStatus
        string hint,detail;  // ↳ Legt hint, detail vom Typ string an
        bool issue=false;  // ↳ Initialisiert issue mit false
        if(App.LaneTool){  // ↳ Führt den Zweig aus, wenn App.LaneTool
            hint=App.Trace switch{  // ↳ Setzt hint auf den passenden Fall für App.Trace
                Main.TraceMode.Curve when App.Chord!=null=>"Bogen mit der Maus formen. Klicken zum Fixieren.",  // ↳ Für Main.TraceMode.Curve gilt "Bogen mit der Maus formen. Klicken zum…
                Main.TraceMode.Curve=>"Vom Anfang bis zum Ende ziehen, dann Bogen formen.",  // ↳ Für Main.TraceMode.Curve gilt "Vom Anfang bis zum Ende ziehen, dann…
                Main.TraceMode.Radius=>"Vom Anfang zum Ende ziehen. R wechselt die Bogenseite.",  // ↳ Benennt die Richtung der Krümmung.
                Main.TraceMode.Straight when App.PrecisePath=>"Klick setzt ein Meterstück. R dreht es. Ziehen bestimmt die Länge.",  // ↳ Erklärt den Unterschied vor dem ersten Zug.
                Main.TraceMode.Freehand=>"Maustaste halten und frei zeichnen. Loslassen zum Planen.",  // ↳ Für Main.TraceMode.Freehand gilt "Maustaste halten und frei zeichnen.…
                _=>"Klicken oder eine gerade Strecke ziehen."  // ↳ Für _ gilt "Klicken oder eine gerade Strecke ziehen."
            };  // ↳ Ende von Bedingung App.LaneTool
            if(App.Draft!=null)hint=App.Radial?"Radius und Breite anpassen. R wechselt die Seite. Enter baut.":"Entwurf anpassen, dann bestätigen. Esc verwirft.";  // ↳ Prüft die Bedingung (App.Draft!=null)hint=App.Radial?"Radius und…
            detail=App.RoadHint!=""?App.RoadHint:App.Plan=="path"?"Kiesweg   ·   1 € je m²":"Holzzaun   ·   2 € je Segment";  // ↳ Setzt detail auf je nach App.RoadHint!="" entweder App.RoadHint oder App.Plan=…
            issue=!App.RoadOK&&App.RoadHint!="";  // ↳ Setzt issue auf !App.RoadOK&&App.RoadHint!=""
        }else{  // ↳ Ende von Bedingung App.LaneTool
            var plan=App.BedPreview;  // ↳ Initialisiert plan mit App.BedPreview
            int blocked=plan?.Skipped.Count??0;  // ↳ Initialisiert blocked mit plan?.Skipped.Count oder ersatzweise 0
            issue=blocked>0||(App.InkBed||App.FineBed)&&plan is {Hint.Length:>0};  // ↳ Eine zu kleine Feinspur ist auch ohne fertige Kontur gesperrt.
            hint=App.InkBed?InkHint():App.PaintBed?(plan?.Hint is {Length:>0} why?why:App.PadAim?PadPaintHint("Mit A und Stick malen, ↑ ↓ ändern die Breite."):App.Draft==null?"Ziehe mit der linken Maustaste. Mehrere Striche sind möglich.":"Weiterzeichnen oder mit Enter anlegen. Umschalt radiert.") : issue?$"{blocked} ausgelassen   ·   {plan!.Hint}":"Die Figur legt die Beete von Hand an. Orange zeigt offene Arbeiten.";  // ↳ Hinweis der unteren Leiste, bei Beeten mit Pinsel und Gamepad dieselben Knöpfe wie im Fenster (BP-100.08).
            detail=App.InkBed?InkDetail():App.FineBed?$"{10+20*App.FineRadius} cm breit   ·   {App.FinePreview.Count} Pixel   ·   {FineArea()}":  // ↳ Neben der Spur stehen die gewählte Breite und die tatsächliche Fläche.
                plan==null?"Boden auswählen":$"{plan.Ready.Count} "+(plan.Ready.Count==1?"Beet":"Beete")+$"   ·   {plan.Area:0.##} m²";  // ↳ Setzt detail auf je nach plan==null entweder "Boden auswählen" oder $"{plan.Ready…
        }  // ↳ Ende von Alternativzweig
        if(App.Nodes)PointTools(ref detail,ref hint,ref issue);  // ↳ Ruft PointTools auf, falls App.Nodes
        Card(416,687,753,74,Pine,15);  // ↳ Ruft Card auf
        T(detail,433,710,719,21,issue?Coral:Ochre,true);  // ↳ Ruft T auf
        T(hint,433,740,719,17,Milk,true);  // ↳ Ruft T auf
    }  // ↳ Ende von SketchStatus
}  // ↳ Ende von Hud

public partial class Hud  // ↳ Definiert die Klasse Hud
{  // ↳ Beginn von Hud
    void PhaseTray(){  // ↳ Definiert die Aktion PhaseTray
        if(App.FreeLocation&&App.Anchor is Cell cell&&App.Pivot is FinePoint point){  // ↳ Prüft die Bedingung (App.FreeLocation&&App.Anchor is Cell…
            int x=cell.X*100+point.X,z=cell.Z*100+point.Z;  // ↳ Setzt x auf cell.X*100+point.X,z=cell.Z*100+po…
            Card(436,562,729,51,Pine,13);  // ↳ Ruft Card auf.
            RangeField("centre.x","Ost",449,569,342,x,-3600,3599,v=>App.Nudge(v-x,0),"cm",dark:true,hint:"Lage der Mitte ab der Kartenmitte. Negative Werte liegen westlich.");  // ↳ Zeigt „Ost“ mit der zugehörigen Bedienaktion.
            RangeField("centre.z","Süd",807,569,342,z,-3600,3599,v=>App.Nudge(0,v-z),"cm",dark:true,hint:"Lage der Mitte ab der Kartenmitte. Negative Werte liegen nördlich.");  // ↳ Zeigt „Süd“ mit der zugehörigen Bedienaktion.
        }  // ↳ Ende von PhaseTray
        if(!App.CanPlan)return;  // ↳ Beendet den Aufruf, falls !App.CanPlan
        bool active=(App.Draft!=null||App.Anchor!=null)&&App.ShapeError==""&&(!App.PrecisePath||App.ActivePhase()!=null);  // ↳ Setzt active auf (App.Draft!=null||App.Anchor!=null…
        if(!active&&V.PhaseCount==0)return;  // ↳ Beendet den Aufruf, falls !active&&V.PhaseCount==0
        int index=Math.Clamp(App.PhaseIndex,0,Math.Max(0,V.PhaseCount-1));  // ↳ Initialisiert index mit den begrenzten Wert aus (App.PhaseIndex,0,Math.Max(0,V…
        var b=S.Plans?.ElementAtOrDefault(index);  // ↳ Initialisiert b mit S.Plans?.ElementAtOrDefault(index)
        Card(436,619,729,59,Pine,13);  // ↳ Ruft Card auf
        Button(446,629,110,39,"Vormerken",App.Remember,  // ↳ Bietet „Vormerken“ als Aktion an
            blocked:(active)?null:"Zeichne einen gültigen Grundriss oder wähle einen freien Standort.",dark:true,size:16);  // ↳ Übergibt (active)?null:"Zeichne einen gültigen…
        SwitchButton(563,629,90,39,App.ShiftPhase?"Ziel wählen":"Versetzen",()=>{App.ShiftPhase=!App.ShiftPhase;App.ErasePhase=false;  // ↳ Ruft SwitchButton auf
            if(App.ShiftPhase)App.Tell("Klicke auf den neuen Ausgangspunkt. Esc bricht ab.");},  // ↳ Ruft App.Tell mit "Klicke auf den neuen… auf, falls App.ShiftPhase
            blocked:(active)?null:"Zeichne einen gültigen Grundriss oder wähle einen freien Standort.",on:App.ShiftPhase,dark:true,size:15,control:"Vorlage versetzen");  // ↳ Übergibt (active)?null:"Zeichne einen gültigen…
        Button(660,629,67,39,"+90°",()=>{if(App.ActivePhase() is {} d)App.ShiftPlan(d.Anchor,1);},  // ↳ Dreht auch einen feinen Entwurf um den gespeicherten Anker in Weltmetern.
            blocked:(active)?null:"Zeichne einen gültigen Grundriss oder wähle einen freien Standort.",dark:true,size:15);  // ↳ Übergibt (active)?null:"Zeichne einen gültigen…
        if(b==null){T("Entwurf für später speichern   ·   kostenlos",745,649,399,16,Sub,true);return;}  // ↳ Führt den Zweig aus, wenn b==null
        Button(738,629,47,39,"‹",()=>{App.PhaseIndex=(index+V.PhaseCount-1)%V.PhaseCount;App.ErasePhase=false;},  // ↳ Bietet „‹“ als Aktion an
            blocked:(V.PhaseCount>1)?null:"Erst bei mehreren gespeicherten Bauphasen kannst du wechseln.",dark:true,size:22,control:"Phase zurück");  // ↳ Übergibt (V.PhaseCount>1)?null:"Erst bei mehreren…
        Button(791,629,202,39,$"{index+1}/{V.PhaseCount}   {(b.Raised?"Hochbeet":Spec.All[b.Kind].Name)} öffnen",()=>App.Recall(b),false,true,true,15,"Phase öffnen");  // ↳ Bietet „Phase öffnen“ als Aktion an
        Button(999,629,47,39,"›",()=>{App.PhaseIndex=(index+1)%V.PhaseCount;App.ErasePhase=false;},  // ↳ Bietet „›“ als Aktion an
            blocked:(V.PhaseCount>1)?null:"Erst bei mehreren gespeicherten Bauphasen kannst du wechseln.",dark:true,size:22,control:"Phase weiter");  // ↳ Übergibt (V.PhaseCount>1)?null:"Erst bei mehreren…
        RiskButton(1052,629,103,39,App.ErasePhase?"Ja, löschen":"Löschen",()=>{  // ↳ Ruft RiskButton auf
            if(!App.ErasePhase){App.ErasePhase=true;return;}  // ↳ Führt den Zweig aus, wenn !App.ErasePhase
            App.Act(V.RemovePhase(index),true);App.ErasePhase=false;App.PhaseIndex=Math.Max(0,index-1);  // ↳ Ruft App.Act auf
        },App.ErasePhase,true,true,15,"Phase löschen");  // ↳ Ende von anonyme Funktion
    }  // ↳ Ende von PhaseTray
}  // ↳ Ende von Hud

public partial class Hud  // ↳ Definiert die Klasse Hud
{  // ↳ Beginn von Hud
    bool crossCut;  // ↳ Legt crossCut vom Typ bool an
    int cutPosition;  // ↳ Legt cutPosition vom Typ int an
    (Site Site,bool Cross,int Cut)? splitKey;  // ↳ Legt splitKey vom Typ (Site Site,bool Cross,int Cut)? an
    BedOutline[] pieces=[];  // ↳ Initialisiert pieces mit []
    void OpenMixedBed(Site site){  // ↳ Definiert die Aktion OpenMixedBed
        App.Open("mixed");App.Selected=site.Id;  // ↳ Ruft App.Open mit "mixed" auf
        crossCut=site.D>site.W;  // ↳ Setzt crossCut auf site.D>site.W
        cutPosition=Math.Max(1,Math.Max(site.D,site.W)/2);  // ↳ Setzt cutPosition auf den größeren Wert aus (1,Math.Max(site.D,site.W)/2)
        splitKey=null;  // ↳ Setzt splitKey auf null
        App.Focus(site);  // ↳ Ruft App.Focus mit site auf
    }  // ↳ Ende von OpenMixedBed
    // Teile der geplanten Teilung, neu berechnet nur bei anderem Beet, anderer Richtung oder anderer Trennlinie.
    BedOutline[] SplitPieces(Site b){  // ↳ Gemeinsame Quelle für die Vorschau auf dem Beet und die Flächen im Fenster.
        if(splitKey!=(b,crossCut,cutPosition)){  // ↳ Führt den Zweig aus, wenn sich Beet, Richtung oder Trennlinie geändert haben.
            splitKey=(b,crossCut,cutPosition);  // ↳ Merkt die Wahl, zu der die Teile gehören.
            pieces=b.Field().Divide(b.BedNumber,crossCut,cutPosition);  // ↳ Teilt die Beetfläche, ungültig mit weniger als zwei Teilen.
        }  // ↳ Ende der Neuberechnung.
        return pieces;  // ↳ Liefert die Teile.
    }  // ↳ Ende von SplitPieces
    // Die Vorschau der Teilung gehört zu den Weltmarken wie der Zugang zum Sitzplatz. Sie liegt unter dem Seitenfenster und bleibt
    // auf dem Beet, auch wenn das Fenster vergrößert oder links angedockt ist. Bisher zeichnete das Fenster sie selbst über seine Karte.
    void DrawSplitPreview(){  // ↳ Grün und Gold auf den beiden Teilen des Beets.
        if(App.Panel!="mixed"||App.Target is not {Kind:"bed"} b||SplitPieces(b) is not [var green,var gold])return;  // ↳ Nur bei offener Mischkultur mit gültiger Teilung.
        MarkForm(green,Mint,.36f,3,b.Raised);MarkForm(gold,Ochre,.36f,3,b.Raised);  // ↳ Zeichnet beide Teile mit den Weltmarken, also unter dem Fenster.
    }  // ↳ Ende von DrawSplitPreview
    void MixedBedPanel(){  // ↳ Definiert die Aktion MixedBedPanel
        if(App.Target is not {Kind:"bed"} b)return;  // ↳ Beendet den Aufruf, falls App.Target is not {Kind:"bed"} b
        Side($"Beet {b.BedNumber}   /   {b.Area:0.##} m²","Mischkultur",580);  // ↳ Ruft Side auf
        Hint("Unterteile die freie Fläche. Jeder Bereich lässt sich einzeln säen, gießen und ernten.",Left,234,Span,Ink,17,21);  // ↳ Ruft Hint auf
        void SetAxis(bool cross){  // ↳ Definiert die lokale Funktion SetAxis
            crossCut=cross;cutPosition=Math.Max(1,(cross?b.D:b.W)/2);  // ↳ Setzt crossCut auf cross
        }  // ↳ Ende von SetAxis
        ChoiceButton(Left,296,169,38,"Links / rechts",()=>SetAxis(false),!crossCut,size:16);  // ↳ Ruft ChoiceButton auf
        ChoiceButton(Left+177,296,170,38,"Oben / unten",()=>SetAxis(true),crossCut,size:16);  // ↳ Ruft ChoiceButton auf
        int extent=crossCut?b.D:b.W;  // ↳ Initialisiert extent mit je nach crossCut entweder b.D oder b.W
        if(extent>2)RangeField("mixed.cut","Teilen bei",Left,350,Span,cutPosition,1,extent-1,value=>cutPosition=value,"m");  // ↳ Ruft RangeField auf, falls extent>2
        else T(extent==2?"In der Mitte teilen · 1 m":"Hier ist keine weitere Teilung möglich.",Left,369,Span,16,Fade);  // ↳ Führt den Alternativzweig aus
        bool valid=SplitPieces(b).Length==2;  // ↳ Zwei Teile mit der gewählten Richtung und Trennlinie, ihre Vorschau zeichnet DrawSplitPreview.
        if(valid){  // ↳ Führt den Zweig aus, wenn valid
            Box(Left,400,Span,48,Pine,10);  // ↳ Ruft Box auf
            T($"Grün    {pieces[0].Area:0.##} m²",Left+12,424,154,17,Mint);  // ↳ Ruft T auf
            T($"Gold    {pieces[1].Area:0.##} m²",Left+180,424,154,17,Ochre);  // ↳ Ruft T auf
        }else Hint("Jeder Teil braucht mindestens 0,5 m² und eine zusammenhängende Fläche.",Left,405,Span,Rust,16,20);  // ↳ Ende von Bedingung valid
        Button(Left,461,Span,42,"Bereich teilen",()=>{  // ↳ Bietet „Bereich teilen“ als Aktion an
            if(App.Act(V.SplitBed(b.Id,crossCut,cutPosition),true))App.Inspect(b.Id,false);  // ↳ Ruft App.Inspect auf, falls App.Act(V.SplitBed(b.Id,crossCut…
        },blocked:V.Busy?"Zuerst die Arbeit abschließen.":valid?null:"Ändere die Richtung oder die Position.",primary:true);  // ↳ Ende von anonyme Funktion
        int n=S.Sites.Count(s=>s.BedNumber==b.BedNumber);  // ↳ Initialisiert n mit S.Sites.Count(s=>s.BedNumber==b.BedNumber)
        T(n==1?"Ein gemeinsamer Beetrand":$"Beet {b.BedNumber} hat {n} Bereiche.",Left,532,Span,17,Green);  // ↳ Ruft T auf
        Button(Left,555,Span,40,"Alle Bereiche vereinen",()=>{  // ↳ Bietet „Alle Bereiche vereinen“ als Aktion an
            if(App.Act(V.JoinBed(b.Id),true))App.Inspect(b.BedNumber,true);  // ↳ Ruft App.Inspect auf, falls App.Act(V.JoinBed(b.Id),true)
        },blocked:n==1?"Dieses Beet ist noch nicht geteilt.":S.Sites.Any(s=>s.BedNumber==b.BedNumber&&F.Find(s.Id)?.Crop!="")?"Erst alle Bereiche leeren.":null,size:16);  // ↳ Ende von anonyme Funktion
        Button(Left,611,Span,40,"Zum Beet",()=>App.Inspect(b.Id,false),size:16);  // ↳ Bietet „Zum Beet“ als Aktion an
    }  // ↳ Ende von MixedBedPanel
}  // ↳ Ende von Hud
