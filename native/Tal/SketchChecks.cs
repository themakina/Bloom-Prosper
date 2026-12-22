using Godot;  // ↳ Importiert Godot
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Main  // ↳ Definiert die Klasse Main
{  // ↳ Beginn von Main
    void SketchInput(params Cell[] cells)  // ↳ Definiert die Aktion SketchInput
    {  // ↳ Beginn von SketchInput
        QaInput=true;  // ↳ Setzt QaInput auf true
        try{  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
            Vector2 Screen(Cell c){  // ↳ Definiert die lokale Funktion Screen
                var p=World.Eye.UnprojectPosition(World.OnGround(WorldView.Grid(c) with{Y=0}));  // ↳ Initialisiert p mit World.Eye.UnprojectPosition(World.OnGround…
                Must(!Ui.Covered(p),"Zeichenposition verdeckt "+p);  // ↳ Prüft !Ui.Covered(p)
                return p;  // ↳ Liefert p
            }  // ↳ Ende von Screen
            _Input(new InputEventMouseButton{Position=Screen(cells[0]),ButtonIndex=MouseButton.Left,Pressed=true});  // ↳ Ruft _Input auf
            foreach(var c in cells.Skip(1))  // ↳ Verarbeitet jedes c aus cells.Skip(1)
                _Input(new InputEventMouseMotion{Position=Screen(c),ButtonMask=MouseButtonMask.Left});  // ↳ Ruft _Input auf
            _Input(new InputEventMouseButton{Position=Screen(cells[^1]),ButtonIndex=MouseButton.Left,Pressed=false});  // ↳ Ruft _Input auf
        }finally{QaInput=false;}  // ↳ Ende von geschützter Abschnitt
    }  // ↳ Ende von SketchInput
    Vector2 BrushPoint(int x,int z,int scale=1){  // ↳ Projiziert die Zellmitte des gewählten Rasters auf den Bildschirm.
        var p=World.Eye.UnprojectPosition(World.OnGround(new((x+.5f)/scale,0,(z+.5f)/scale)));  // ↳ Berücksichtigt den tatsächlichen Geländeanstieg.
        Must(GetViewport().GetVisibleRect().HasPoint(p)&&!Ui.Covered(p),"Freie Pinselposition "+p);  // ↳ Verhindert unbemerkte Klicks unter dem Bedienfeld.
        return p;  // ↳ Liefert die lokalen Koordinaten für den Viewport.
    }  // ↳ Ende von BrushPoint
    void BrushEvent(Vector2 p,bool? down=null,bool shift=false){  // ↳ Eine fehlende Tastenänderung bewegt die gedrückte Maus.
        using InputEventMouse e=down is bool pressed  // ↳ Trennt den Tastenwechsel vom Ziehen.
            ?new InputEventMouseButton{ButtonIndex=MouseButton.Left,Pressed=pressed}  // ↳ Drückt oder löst die linke Taste.
            :new InputEventMouseMotion();  // ↳ Führt den Zug unter gehaltener Taste fort.
        e.Position=e.GlobalPosition=p;e.ShiftPressed=shift;  // ↳ Verortet die Eingabe mit dem aktuellen Radierzusatz.
        e.ButtonMask=down==false?0:MouseButtonMask.Left;  // ↳ Erst beim Loslassen ist die Taste wieder frei.
        QaInput=true;  // ↳ Erlaubt nur das folgende Ereignis im Prüfbetrieb.
        try{GetViewport().PushInput(e,true);}  // ↳ Leitet den lokalen Mauspunkt über Godot an Spielfeld und Bedienfläche.
        finally{QaInput=false;}  // ↳ Sperrt weitere Eingaben auch nach einem Fehler.
    }  // ↳ Ende von BrushEvent
    IEnumerable<int> BrushClick(string label){  // ↳ Betätigt ein sichtbares Bedienelement über seine tatsächliche Trefferfläche.
        var p=Ui.ButtonCentre(label);  // ↳ Verwendet die aktuelle Auflösung und Fensterlage.
        BrushEvent(p,true);yield return 0;  // ↳ Lässt die Anzeige auf das Drücken reagieren.
        BrushEvent(p,false);yield return 0;  // ↳ Gibt die Taste vor dem nächsten Weltzug frei.
    }  // ↳ Ende von BrushClick
    IEnumerable<int> BrushCrossing(bool mowing){  // ↳ Prüft Unterbrechung und Abbruch getrennt für Beet und Wiese.
        LoadWorld(Valley.Create(263));  // ↳ Beginnt ohne Aufträge oder Entwurf.
        World.Focus(new(2,0,1),20);World.Pitch=.87f;World.Yaw=0;World.Camera(V,0,true);yield return 0;  // ↳ Hält beide Teilstrecken neben den Schaltflächen frei.
        if(mowing)foreach(var f in BrushClick("Mehr"))yield return f;  // ↳ Öffnet die weiteren Werkzeuge.
        foreach(var f in BrushClick(mowing?"Rasen mähen":"Beete"))yield return f;  // ↳ Wählt den Pinsel über die sichtbare Oberfläche.
        if(!mowing)foreach(var f in BrushClick("Meterpinsel"))yield return f;  // ↳ Prüft getrennte Meterstücke auf dem gewählten Raster.
        var hud=Ui.ButtonCentre("Radierer");  // ↳ Überschreitet ein aktives Bedienelement ohne neuen Tastendruck.
        Vector2 At(int x,int z)=>mowing?BrushPoint(10*x+5,10*z+5,FieldBrush.FineScale):BrushPoint(x,z);  // ↳ Der runde Mähpinsel trifft die Pixelmitte im jeweiligen Meter (BP-046.03).
        BrushEvent(At(0,0),true);yield return 0;  // ↳ Beginnt den ersten Abschnitt.
        BrushEvent(At(1,0));yield return 0;  // ↳ Markiert zwei benachbarte Meter.
        BrushEvent(hud);yield return 0;  // ↳ Unterbricht die Spur im Bedienfeld.
        BrushEvent(At(3,0));yield return 0;  // ↳ Setzt hinter einer freien Zelle wieder an.
        BrushEvent(At(4,0));yield return 0;  // ↳ Ergänzt den zweiten Abschnitt.
        BrushEvent(At(4,0),false);yield return 0;  // ↳ Beendet beide Teilstücke als einen Strich.
        Cell[] expected=mowing?FieldBrush.LawnTrail(new(5,5),new(15,5),0).Concat(FieldBrush.LawnTrail(new(35,5),new(45,5),0))  // ↳ Zwei runde Teilspuren mit Ø 1 m.
            .Where(p=>V.MeadowAllowed(FieldBrush.Metre(p))).ToArray():[new(0,0),new(1,0),new(3,0),new(4,0)];  // ↳ Die Mitte unter dem übersprungenen Bereich muss frei bleiben.
        Must(!mowing||!expected.Any(p=>p.X is >20 and <30),"Keine Brücke über den Meter unter dem Bedienfeld");  // ↳ Zwischen beiden Teilspuren bleibt die Wiese frei.
        bool Intact()=>Draft!=null&&Draft.ToHashSet().SetEquals(expected)&&!Eraser&&!pressWorld&&!V.Busy;  // ↳ Prüft auch versehentliches Umschalten und Buchen.
        Must(Intact(),Tool+" behält nach dem Bedienfeld beide Stücke ohne Brücke");  // ↳ Weder Verwerfen noch Durchzeichnen ist zulässig.
        BrushEvent(At(2,1),true);yield return 0;  // ↳ Beginnt einen weiteren Zug neben der fertigen Spur.
        BrushEvent(hud);yield return 0;  // ↳ Verlässt die Welt erneut.
        BrushEvent(hud,false);yield return 0;  // ↳ Verwirft den neuen Zug beim Loslassen über dem Fenster.
        Must(Intact(),Tool+" verwirft am Bedienfeld nur den neuen Strich");  // ↳ Schützt die vorherige Auswahl.
        BrushEvent(At(2,1),true);yield return 0;  // ↳ Beginnt den unabhängigen Tastaturabbruch.
        BrushEvent(At(3,1));yield return 0;  // ↳ Zieht eine Strecke über freie Wiese.
        KeyPress(Key.Escape);yield return 0;  // ↳ Bricht während der gehaltenen Maustaste ab.
        BrushEvent(At(3,1),false);yield return 0;  // ↳ Das spätere Loslassen darf den Zug nicht reaktivieren.
        Must(Intact(),Tool+" schützt nach Escape die fertigen Teilstücke");  // ↳ Vergleicht unveränderte Zellen nach beiden Abbruchwegen.
    }  // ↳ Ende von BrushCrossing
    IEnumerable<int> BrushWidthInput(){  // ↳ Prüft die erste Weltbewegung direkt nach einer Zahleneingabe.
        LoadWorld(Valley.Create(263));  // ↳ Startet ohne vorherige Pinselspur.
        World.Focus(new(2,0,1),20);World.Pitch=.87f;World.Yaw=0;World.Camera(V,0,true);yield return 0;  // ↳ Platziert die Strichmitte auf freier Wiese.
        Hit("Beete");yield return 0;Hit("Meterpinsel");foreach(var f in Hold(6))yield return f;  // ↳ Wartet auf die Anordnung der Zahleneingabe.
        var edit=Ui.Widget<SpinBox>("brush.number").GetLineEdit();  // ↳ Nutzt das sichtbare Textfeld des Meterpinsels.
        edit.GrabFocus();yield return 0;  // ↳ Lässt Godot den Wechsel in den Eingabemodus durchführen.
        edit.Text="";edit.InsertTextAtCaret("3");  // ↳ Ersetzt die Breite ohne Enter oder gesonderte Übernahme.
        Must(Ui.Editing&&edit.Text=="3","Breite 3 vor dem Verlassen des Zahlenfeldes");  // ↳ Sichert die noch offene Eingabe.
        BrushEvent(BrushPoint(1,1),true);yield return 0;  // ↳ Beginnt den ersten Zug mit demselben Klick, der das Feld verlässt.
        BrushEvent(BrushPoint(2,1));yield return 0;  // ↳ Bewegt den Pinsel um einen Meter nach rechts.
        BrushEvent(BrushPoint(2,1),false);yield return 0;  // ↳ Schließt den Strich ohne weitere Eingabe ab.
        var expected=FieldBrush.Disc(new(1,1),1).Union(FieldBrush.Disc(new(2,1),1));  // ↳ Drei Meter Breite bedeuten einen Meter Radius.
        Must(!Ui.Editing&&BrushRadius==1&&Draft!=null&&Draft.ToHashSet().SetEquals(expected)&&!V.Busy,  // ↳ Prüft die übernommene Breite und den vollständigen ersten Zug.
            $"Direkter Strich nach Zahleneingabe, Radius {BrushRadius}, Fläche {Draft?.Count??0}");  // ↳ Trennt veraltete Breite von einem verschluckten Mausklick.
        GD.Print("OK PINSELBREITE · 3 m ohne Enter, erster Zug mit neuer Breite");  // ↳ Bestätigt die Fokusabgabe über Godot.
    }  // ↳ Ende von BrushWidthInput
    IEnumerable<int> FineBrushInput(){  // ↳ Verfolgt dieselben Zehntelmeter vom Mauszeiger bis zum fertigen Beet.
        LoadWorld(Valley.Create(263));  // ↳ Beginnt auf einem freien Hof.
        World.Focus(new(2,0,1),20);World.Pitch=.87f;World.Yaw=0;World.Camera(V,0,true);yield return 0;  // ↳ Hält fünf Meter neben dem Werkzeugfenster sichtbar.
        Hit("Beete");yield return 0;Hit("Fein 10 cm");yield return 0;  // ↳ Wählt ausdrücklich das Zehn-Zentimeter-Raster.
        Must(FineBed&&FineRadius==0,"Feinste Spitze nach dem Wechsel");  // ↳ Verhindert eine übernommene Meterbreite.
        Vector2 At(int x)=>BrushPoint(x,4,10);  // ↳ Die waagerechte Linie verläuft bei 45 Zentimetern.
        var pixels=Enumerable.Range(0,50).Select(x=>new Cell(x,4)).ToArray();  // ↳ Fünf Meter Länge bei zehn Zentimetern Breite ergeben genau einen halben Quadratmeter.
        bool Matches(IEnumerable<Cell> cells)=>Draft!=null&&Draft.ToHashSet().SetEquals(cells);  // ↳ Vergleicht die tatsächlichen Pixel unabhängig von der Reihenfolge.
        BrushEvent(At(0),true);yield return 0;  // ↳ Setzt dicht am Anfang der ersten Meterzelle an.
        BrushEvent(At(3));yield return 0;  // ↳ Mehrere Pixel innerhalb eines Meters.
        PreviewStroke(new Cell(2,1));  // ↳ Ein Bild mit abweichender Schwebeposition liefert kein weiteres Mausereignis.
        Must(FinePreview.ToHashSet().SetEquals(pixels.Take(4))&&Draft==null&&!V.Busy,"Erste Spur vor dem Loslassen ohne Kameraversatz sichtbar");  // ↳ Prüft die echte Vorschau unabhängig von der Buchung.
        BrushEvent(At(3),false);yield return 0;  // ↳ Beendet den noch zu kleinen Strich.
        Must(Matches(pixels.Take(4))&&FinePreview.ToHashSet().SetEquals(pixels.Take(4)),"Vier sichtbare Pixel in einem Meter");  // ↳ Prüft Vorschau und Auswahl vor Erreichen der Mindestfläche.
        Must(BedPreview is {Ready.Count:0} small&&small.Hint.Contains("0,50")&&!Ui.HasAction("Beete anlegen")&&!V.Busy,"Mindestfläche sichtbar und gesperrt");  // ↳ Erlaubt das Weitermalen ohne vorzeitige Buchung.
        BrushEvent(At(1),true,true);yield return 0;  // ↳ Drückt mit Umschalt auf genau einen Pixel.
        BrushEvent(At(1),false,true);yield return 0;  // ↳ Radiert die erste innere Stelle.
        Must(Matches(pixels.Take(4).Where(c=>c.X!=1)),"Umschalt entfernt nur einen Pixel");  // ↳ Behält beide benachbarten Pixel.
        Hit("Rückgängig");yield return 0;Hit("Radierer");yield return 0;  // ↳ Stellt die Linie wieder her und wechselt das Werkzeug.
        BrushEvent(At(2),true);yield return 0;BrushEvent(At(2),false);yield return 0;  // ↳ Entfernt den anderen Innenpunkt ohne Umschalttaste.
        Must(Matches(pixels.Take(4).Where(c=>c.X!=2)),"Radierer trifft nur den zweiten Innenpunkt");  // ↳ Unterscheidet beide Eingabewege.
        Hit("Rückgängig");yield return 0;Hit("Malen");yield return 0;  // ↳ Kehrt zum ergänzenden Zeichnen zurück.
        Must(Matches(pixels.Take(4)),"Rücknahme stellt die vier Pixel wieder her");  // ↳ Sichert die Basis für die lange Spur.
        BrushEvent(At(3),true);yield return 0;BrushEvent(At(48));yield return 0;  // ↳ Überspringt in einer schnellen Bewegung über vier Meter.
        BrushEvent(At(48),false);yield return 0;  // ↳ Beendet die Fläche knapp unter der Grenze.
        Must(Matches(pixels.Take(49))&&BedPreview is {Ready.Count:0}&&!Ui.HasAction("Beete anlegen"),"49 Pixel bleiben gesperrt");  // ↳ Schließt eine Freigabe durch Aufrunden aus.
        BrushEvent(At(49),true);yield return 0;BrushEvent(At(49),false);yield return 0;  // ↳ Ergänzt nur den letzten Pixel.
        Must(Matches(pixels)&&BedPreview is {Ready.Count:1,Skipped.Count:0,Area:0.5}&&!V.Busy,"50 Pixel bilden ein freigegebenes Beet");  // ↳ Erst die Bestätigung legt einen Auftrag an.
        Shot("Feinpinsel");  // ↳ Optional die Position von Fläche und Werkzeugen im gerenderten Spiel prüfen.
        Hit("Vormerken");yield return 0;  // ↳ Speichert die feine Fläche als Bauphase.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;  // ↳ Lädt die Vorlage über den Spielstand.
        Hit("Beete");yield return 0;Hit("Phase öffnen");yield return 0;  // ↳ Öffnet die gespeicherte Spur über die Oberfläche.
        Must(FineBed&&Matches(pixels)&&!V.Busy,"Vorlage erhält alle Zehntelmeter");  // ↳ Verhindert eine Umdeutung als ganze Meter.
        Hit("Beete anlegen");yield return 0;  // ↳ Erst die Bestätigung erteilt den Auftrag.
        Must(V.Player.Jobs.Count==1,"Ein Auftrag für die feine Spur");  // ↳ Verhindert doppelte Aufträge.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;  // ↳ Prüft den noch ausstehenden Auftrag nach dem Laden.
        bool Exact(BedOutline? form)=>form is {Style:PlotStyle.FinePaint,Area:0.5}&&form.Points.ToHashSet().SetEquals(pixels);  // ↳ Verlangt identische Lage und Fläche.
        Must(Exact(V.Player.Jobs.Single().Form),"Geladener Auftrag bewahrt die Pixelspur");  // ↳ Schützt das Raster im Arbeitsauftrag.
        Drain();yield return 0;  // ↳ Lässt die Arbeit regulär abschließen.
        Must(V.F.Tiles.Count==1&&Exact(V.S.Sites.Single(s=>s.Kind=="bed").Form),"Fertiges Beet entspricht der Vorschau");  // ↳ Vergleicht das fertige Beet mit der ursprünglichen Mausbewegung.
        GD.Print("OK FEINPINSEL 3D · 10 cm, Radieren, Rücknahme, 49 und 50 Pixel, Vorlage, Auftrag und fertiges Beet");  // ↳ Meldet die vollständige Spielprobe.
    }  // ↳ Ende von FineBrushInput
    IEnumerable<int> EarthBrushInput(){  // ↳ Trennt den freien Geländezug vom Wechsel zur bepflanzbaren Erde.
        LoadWorld(Valley.Create(263));  // ↳ Verwendet eine unveränderte Wiese.
        World.Focus(new(2,0,1),20);World.Pitch=.87f;World.Yaw=0;World.Camera(V,0,true);yield return 0;  // ↳ Zeigt beide Schenkel der Winkelspur.
        KeyPress(Key.T);foreach(var f in Hold(6))yield return f;  // ↳ Öffnet das Gelände und wartet auf seinen Regler.
        Ui.Widget<HSlider>("radius").Value=1;yield return 0;  // ↳ Wechselt vom Rechteck auf die freie runde Spitze.
        BrushEvent(BrushPoint(0,0),true);yield return 0;  // ↳ Beginnt auf dem linken Ende.
        BrushEvent(BrushPoint(2,0));yield return 0;  // ↳ Zieht waagerecht bis zur Mitte.
        BrushEvent(BrushPoint(4,0));yield return 0;  // ↳ Markiert die äußere Ecke.
        BrushEvent(BrushPoint(4,2));yield return 0;  // ↳ Wechselt die Richtung.
        BrushEvent(BrushPoint(4,3),false);yield return 0;  // ↳ Ergänzt den letzten Meter erst beim Loslassen.
        Cell[] elbow=[new(0,0),new(1,0),new(2,0),new(3,0),new(4,0),new(4,1),new(4,2),new(4,3)];  // ↳ Die Diagonale zwischen Anfang und Ende bleibt frei.
        Must(Selection is {Radius:1,Stroke:{} path}&&path.SequenceEqual(elbow)&&!V.Busy,"Geländepinsel bewahrt den Winkel und alle Zwischenmeter");  // ↳ Prüft die unverbindliche Mittellinie.
        foreach(var f in BrushClick("Erde malen"))yield return f;  // ↳ Öffnet die Beetfunktion direkt aus dem Gelände.
        Must(InkBed&&Draft==null&&!V.Busy,"Erde malen öffnet den freien Beetpinsel ohne Erdauftrag");  // ↳ Lässt die alte Spur ungebucht.
        GD.Print("OK ERDPINSEL · Winkel statt Diagonale und direkter Wechsel zum freien Beet");  // ↳ Meldet die beiden Geländewege.
    }  // ↳ Ende von EarthBrushInput
    IEnumerable<int> InkBrushInput(){  // ↳ Prüft die freie Rundspitze, die Korrektur und das Versetzen einer mehrteiligen Zeichnung.
        LoadWorld(Valley.Create(263));  // ↳ Beginnt vor jeder Buchung auf der eigenen Wiese.
        World.Focus(new(2,0,1),18);World.Pitch=1.1f;World.Yaw=0;World.Camera(V,0,true);yield return 0;  // ↳ Zeigt alle Ansatzpunkte außerhalb der Schaltflächen.
        foreach(var f in BrushClick("Beete"))yield return f;  // ↳ Verwendet die unmittelbar nach der Auswahl aktive Spitze.
        Must(InkBed&&InkMode=="Malen"&&InkWidth==100&&!Eraser,"Freier Rundpinsel als Einstieg");  // ↳ Eine Breite von einem Meter bedeutet keine Ausrichtung am Feld.
        var left=BrushPoint(30,30,50);var corner=BrushPoint(108,30,50);var bottom=BrushPoint(108,105,50);  // ↳ Setzt die Mitte der Spitze bei 61 Zentimetern an.
        BrushEvent(left,true);yield return 0;BrushEvent(BrushPoint(65,30,50));yield return 0;  // ↳ Zieht waagerecht bis zur ersten Zwischenposition.
        BrushEvent(corner,false);yield return 0;  // ↳ Schließt den ersten Zug bei 2,17 m ab.
        Must(BedPreview is {Ready.Count:1,Painted.Length:1}&&Draft!=null,"Eine freie Pinselspur");  // ↳ Der erste Zug allein muss nutzbar sein.
        double first=BedPreview!.Area;  // ↳ Vergleicht die Fläche vor und nach dem Ansetzen an derselben Stelle.
        BrushEvent(corner,true);yield return 0;BrushEvent(BrushPoint(108,72,50));yield return 0;  // ↳ Beginnt den zweiten Zug im ersten.
        BrushEvent(bottom,false);yield return 0;  // ↳ Formt eine gemeinsame, nach innen offene Winkelfläche.
        Must(BedPreview is {Ready.Count:1,Painted:[var elbow]}&&elbow.Area>first&&elbow.Contains(1.31f,.61f)&&  // ↳ Beide Striche gehören zu genau einem Beet.
            elbow.Contains(2.17f,2.11f)&&!elbow.Contains(.61f,2.11f),"Zwei überlappende Züge ohne gefüllten Rahmen");  // ↳ Die innere Ecke bleibt frei.
        var original=Draft!.ToArray();double area=BedPreview!.Area;  // ↳ Hält den exakten Ausgangszustand der Korrektur fest.
        foreach(var f in BrushClick("Radierer"))yield return f;  // ↳ Aktiviert das Korrekturwerkzeug auf der Leiste.
        Ui.Widget<HSlider>("inkbrush").Value=30;yield return 0;  // ↳ Wählt einen kleineren Durchmesser als die gemalte Spur.
        Must(Eraser&&InkWidth==30,"Radierer mit dreißig Zentimetern Durchmesser");  // ↳ Schließt eine stillschweigende Meterbreite aus.
        var hole=BrushPoint(65,30,50);  // ↳ Die kleine Spitze liegt vollständig im Inneren der Spur.
        BrushEvent(hole,true);yield return 0;BrushEvent(hole,false);yield return 0;  // ↳ Versucht ein nicht darstellbares geschlossenes Loch.
        Must(Note.Contains("Loch")&&Draft!.SequenceEqual(original)&&BedPreview?.Area==area,"Innenloch abgelehnt, Rand unverändert");  // ↳ Der unzulässige Schnitt darf keine Fläche entfernen.
        var edge=BrushPoint(65,6,50);  // ↳ Dieselbe Spitze überlappt hier den oberen Außenrand.
        BrushEvent(edge,true);yield return 0;BrushEvent(edge,false);yield return 0;  // ↳ Schneidet eine offene Bucht aus dem Beet.
        Must(BedPreview is {Ready.Count:1,Painted:[var cut]}&&cut.Area<area&&!cut.Contains(1.31f,.15f),"Radierer schneidet eine offene Bucht");  // ↳ Prüft die Wirkung am richtigen Weltpunkt.
        foreach(var f in BrushClick("Rückgängig"))yield return f;  // ↳ Nimmt ausschließlich den zulässigen Schnitt zurück.
        Must(Draft!.SequenceEqual(original)&&BedPreview?.Area==area,"Rücknahme rekonstruiert jeden Randpunkt");  // ↳ Schützt die vorher zusammengeführten Striche.
        foreach(var f in BrushClick("Malen"))yield return f;  // ↳ Kehrt zum auftragenden Werkzeug zurück.
        foreach(var f in BrushClick("Lösen"))yield return f;  // ↳ Beginnt die zweite Zeichnung ohne einen Arbeitsauftrag.
        Ui.Widget<HSlider>("inkbrush").Value=100;yield return 0;  // ↳ Ein einzelner Abdruck überschreitet nun wieder die Mindestfläche.
        var right=BrushPoint(180,30,50);  // ↳ Drei Meter Abstand lassen eine freie Lücke zwischen beiden Kreisen.
        BrushEvent(left,true);yield return 0;BrushEvent(left,false);yield return 0;  // ↳ Setzt den ersten Abdruck mit einem Klick.
        BrushEvent(right,true);yield return 0;BrushEvent(right,false);yield return 0;  // ↳ Ein neuer Klick darf keine Brücke malen.
        Must(BedPreview is {Ready.Count:2,Painted.Length:2} circles&&circles.Painted.All(b=>Math.Abs(b.Area-Math.PI/4)<.02&&  // ↳ Vergleicht die Kreisfläche mit der mathematischen Fläche für 50 cm Radius.
            !b.Contains(2.11f,.61f))&&Draft!.Count(c=>c==FieldBrush.Break)==1,"Zwei runde Inseln ohne Brücke");  // ↳ Die Zwischenfläche bleibt von beiden Kreisen ausgespart.
        var source=Draft!.ToArray();area=BedPreview!.Area;  // ↳ Trennt die gespeicherte Vorlage vom späteren Entwurf.
        foreach(var f in BrushClick("Vormerken"))yield return f;  // ↳ Legt beide Kreise gemeinsam ab.
        foreach(var f in BrushClick("Vorlage versetzen"))yield return f;  // ↳ Aktiviert die Wahl des neuen Anfangspunkts.
        var target=BrushPoint(73,106,50);  // ↳ Setzt den ersten Randpunkt auf 1,47 m und 2,13 m.
        BrushEvent(target,true);yield return 0;BrushEvent(target,false);yield return 0;  // ↳ Versetzt über den echten Eingabeweg der Bauphasen.
        var shifted=source.Select(c=>c==FieldBrush.Break?c:c.Offset(147-source[0].X,213-source[0].Z));  // ↳ Verschiebt beide Kreise gleich weit, ohne den Inseltrenner zu ändern.
        Must(Draft!.SequenceEqual(shifted)&&BedPreview is {Ready.Count:2} moved&&moved.Area==area&&  // ↳ Auch die Verschiebung innerhalb eines Meters muss vollständig ankommen.
            V.Phase(0)!.Points.SequenceEqual(source)&&!V.Busy,"Versetzte Kreise am Zeiger, gespeicherte Vorlage unverändert");  // ↳ Das Original bleibt ungebucht und unverändert.
        GD.Print("OK FREIER PINSEL · zwei Striche, Lochschutz, Randkorrektur, Rücknahme, getrennte Kreise und zentimetergenaues Versetzen");  // ↳ Meldet die vollständig geprüfte freie Rundspitze.
    }  // ↳ Ende von InkBrushInput.

    IEnumerable<int> InkFillInput(){  // ↳ Prüft die Flächenbildung ausschließlich durch freie Pinselzüge.
        LoadWorld(Valley.Create(263));  // ↳ Beginnt ohne Vorlage und ohne vorhandenen Entwurf.
        World.Focus(new(2.2f,0,3.05f),15);World.Pitch=1.23f;World.Yaw=0;World.Camera(V,0,true);yield return 0;  // ↳ Hält alle Striche außerhalb der Bedienfelder.
        foreach(var f in BrushClick("Beete"))yield return f;  // ↳ Wählt den freien Standardpinsel.
        IEnumerable<int> Stroke(params (int X,int Z)[] line){  // ↳ Sendet pro Zug genau einen Tastendruck und ein Loslassen.
            for(int i=0;i<line.Length;i++){  // ↳ Die Zwischenpunkte bleiben echte Mausbewegungen.
                BrushEvent(BrushPoint(line[i].X,line[i].Z,50),i==0?true:i==line.Length-1?false:null);yield return 0;  // ↳ Setzt jeden Punkt zwischen die Linien des Zehnzentimeterrasters.
            }  // ↳ Ende des Pinselzugs
        }  // ↳ Ende von Stroke
        foreach(var f in BrushClick("Pinsel 20 cm"))yield return f;  // ↳ Legt die Breite für den Vergleich der beiden Schleifen fest.
        foreach(var f in Stroke((40,40),(140,40),(140,140),(40,140),(40,56)))yield return f;  // ↳ Lässt nach Abzug der beiden Pinselradien zwölf Zentimeter offen.
        Must(BedPreview is {Painted:[var open]}&&!open.Contains(1.81f,1.81f)&&!open.Contains(.81f,.97f),"Kleine Lücke lässt das Innere offen");  // ↳ Prüft sowohl die Öffnung als auch den Mittelpunkt.
        foreach(var f in BrushClick("Rückgängig"))yield return f;  // ↳ Entfernt den gesamten offenen Zug.
        foreach(var f in Stroke((40,40),(140,40),(140,140),(40,140),(40,40)))yield return f;  // ↳ Schließt dieselbe Schleife in einem einzigen Zug.
        Must(BedPreview is {Ready.Count:1,Painted:[var closed]}&&closed.Contains(1.81f,1.81f)&&closed.Area>4,"Geschlossene Schleife füllt sich sofort");  // ↳ Eine bloße Randspur wäre deutlich kleiner.
        foreach(var f in BrushClick("Rückgängig"))yield return f;  // ↳ Bereitet die freie S-Linie vor.
        foreach(var f in Stroke((100,15),(50,15),(20,38),(20,84),(50,110),(150,110),(180,135),(180,181),(150,205),(100,205)))yield return f;  // ↳ Legt zwei gegensinnige offene Bögen mit gemeinsamem Mittelstrich an.
        Must(BedPreview is {Painted:[var stroke]}&&!stroke.Contains(1.21f,1.21f)&&!stroke.Contains(2.81f,3.21f),"Beide Bögen vor dem Verbinden offen");  // ↳ Ohne Verbindungsstrich darf noch keine Füllung bestehen.
        var prior=Draft!.ToArray();double lineArea=BedPreview!.Area;  // ↳ Hält jeden Randpunkt für Breitenwechsel und Rücknahme fest.
        foreach(bool removing in new[]{false,true}){  // ↳ Prüft dieselbe Auswahl für Zeichnen und Radieren.
            if(removing)foreach(var f in BrushClick("Radierer"))yield return f;  // ↳ Wechselt nur das Werkzeug.
            foreach(int width in new[]{10,20,30,60,100,200,300}){  // ↳ Deckt alle direkt anwählbaren Durchmesser ab.
                foreach(var f in BrushClick($"Pinsel {width} cm"))yield return f;  // ↳ Betätigt die jeweilige Taste mit der Maus.
                Must(Eraser==removing&&InkWidth==width&&Draft!.SequenceEqual(prior)&&BedPreview?.Area==lineArea,$"Breitenwechsel auf {width} cm ohne Flächenänderung");  // ↳ Verhindert nachträgliche Skalierung.
            }  // ↳ Ende der Schnellwahl
            Ui.Widget<HSlider>("inkbrush").Value=21;yield return 0;  // ↳ Setzt einen Zentimeter oberhalb einer Schnellwahl.
            Must(InkWidth==21&&Eraser==removing&&Draft!.SequenceEqual(prior),"Zentimeterwert behält den Entwurf");  // ↳ Der Regler darf nicht auf die nächste Taste runden.
        }  // ↳ Ende des Werkzeugvergleichs
        foreach(var f in BrushClick("Malen"))yield return f;  // ↳ Schaltet von der Korrektur zurück zum Auftrag.
        foreach(var f in BrushClick("Pinsel 20 cm"))yield return f;  // ↳ Verbindet die Enden mit der ursprünglichen Breite.
        foreach(var f in Stroke((100,205),(100,110),(100,15)))yield return f;  // ↳ Kreuzt den Mittelstrich auf dem Weg zum oberen Ende.
        Must(BedPreview is {Ready.Count:1,Skipped.Count:0,Painted:[var filled]}&&filled.Area>lineArea&&  // ↳ Beide Teilflächen gehören zu einem gemeinsamen Beet.
            filled.Contains(1.21f,1.21f)&&filled.Contains(2.81f,3.21f)&&!filled.Contains(2.51f,1.61f)&&!filled.Contains(1.51f,2.81f),  // ↳ Die gegenüberliegenden Buchten liegen innerhalb der konvexen Hülle und müssen frei bleiben.
            "Zwei gefüllte Bögen mit freien Buchten");  // ↳ Unterscheidet die lokale Füllung von einer Außenhülle.
        var form=BedPreview!.Painted![0];  // ↳ Merkt den endgültigen Rand für den Vergleich nach dem Laden.
        foreach(var f in BrushClick("Rückgängig"))yield return f;  // ↳ Nimmt nur den verbindenden Zug zurück.
        Must(!V.Busy&&Draft!.SequenceEqual(prior)&&BedPreview?.Area==lineArea,"Rücknahme öffnet beide Bögen ohne Auftrag");  // ↳ Auch die automatisch ergänzte Fläche muss wieder verschwinden.
        foreach(var f in BrushClick("Wiederholen"))yield return f;  // ↳ Stellt die beabsichtigte Füllung wieder her.
        Hit("Beete anlegen");Drain();yield return 0;  // ↳ Erst jetzt erhält die Figur einen Auftrag.
        var bed=V.S.Sites.Single(b=>b.Kind=="bed");  // ↳ Beide gefüllten Bögen müssen als ein Beet bewirtschaftbar sein.
        foreach(var f in PointSeedChecks(ValleyStore.Encode(V)))yield return f;  // ↳ Prüft die freie Einzelwahl vor der getrennten Gegenprobe mit Reihen.
        Must(V.Order("sow",bed.At,"radish").Ok,"Radieschen im gefüllten Beet säen");Drain();  // ↳ Nutzt die reguläre Aussaat.
        V.F.Find(bed.Id)!.Age=V.F.Find(bed.Id)!.Definition.Days;  // ↳ Zeigt für die Wurzelprobe die ausgewachsene Pflanzengrafik.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;  // ↳ Baut Beet und Pflanzengrafik aus dem Spielstand auf.
        var plant=V.F.Find(bed.Id)!;  // ↳ Liest die beladene Kultur erneut ein.
        Must(plant.Crop=="radish"&&V.By(bed.Id)!.Form!.Points.SequenceEqual(form.Points),"S-Kontur und Radieschen nach Laden");  // ↳ Prüft die vollständige freie Kontur.
        GrassEdgeChecks(V.By(bed.Id)!);  // ↳ Verwendet die Geometrie des geladenen Beets.
        using var batch=World.CropLayer(bed.Id).SurfaceGetArrays(0);  // ↳ Liest die Wurzelpunkte aus dem tatsächlichen Pflanzenmodell.
        var pivots=System.Runtime.InteropServices.MemoryMarshal.Cast<byte,Half>(batch[(int)Mesh.ArrayType.Custom0].AsByteArray().AsSpan()).ToArray();  // ↳ Entschlüsselt die beiden lokalen Koordinaten pro Scheitelpunkt.
        var roots=new HashSet<Vector2>();  // ↳ Zählt jede Pflanze nur einmal.
        for(int i=0;i<pivots.Length;i+=2)roots.Add(new((float)pivots[i]+form.Centre.X,(float)pivots[i+1]+form.Centre.Y));  // ↳ Rechnet die Positionen in Weltkoordinaten um.
        Must(roots.Count==Bloom.Planting.For(plant).Plants&&roots.All(p=>form.Contains(p.X,p.Y))&&roots.Any(p=>p.Y<2)&&roots.Any(p=>p.Y>2.4f),"Wurzeln in beiden Bögen und keine in den Buchten");  // ↳ Keine Wurzel darf in die freie Wiese ragen.
        GD.Print("OK PINSELFÜLLUNG · sieben Breiten und Zentimeterwert, offener Rand, Schleife, zwei Bögen, Rücknahme, Radieschen und Wurzeln nach Laden");  // ↳ Bestätigt die freie Bedienfolge.
    }  // ↳ Ende von InkFillInput

    void NarrowBankChecks(){  // ↳ Die große Fläche erzwingt eine gröbere Krume, der zwei Zentimeter tiefe Steg muss erhalten bleiben.
        var form=new BedOutline(PlotStyle.InkBed,[new(-16,2600),new(-3200,2600),new(-3200,-3400),new(3200,-3400),  // ↳ Spannt eine 64 mal 60 Meter große Basis auf.
            new(3200,2600),new(80,2600),new(80,2640),new(32,2640),new(32,2602),new(16,2602),new(16,2640),new(-16,2640)]);  // ↳ Die Drittelpunkte der inneren 48-cm-Kante lagen früher in einer endlosen Teilung.
        Must(form.Problem=="","Gültige Großkontur mit schmalem Steg");  // ↳ Nutzt die reguläre Prüfung einer freien Zeichnung.
        var model=Crops.FreeBed(form,"",0,false,0,0,false);  // ↳ Baut die echte Krume ohne Pflanzen oder Brettumrandung.
        try{  // ↳ Prüft das fertige Netz unabhängig von der Anzahl der Vergröberungen.
            var data=model.GetNode<MeshInstance3D>("Krume").Mesh.SurfaceGetArrays(0);  // ↳ Liest nur die tatsächlich verwendete Bodenfläche.
            var points=data[(int)Mesh.ArrayType.Vertex].AsVector3Array();  // ↳ Sichert die berechneten Stützpunkte.
            var faces=data[(int)Mesh.ArrayType.Index].AsInt32Array();  // ↳ Verwendet die sichtbaren Dreiecke.
            Must(points.Length<=128000&&faces.Length<=3*128000,"Großbeet hält das Netzlimit ein");  // ↳ Begrenzt Punkte und Dreiecke getrennt.
            double area=0;  // ↳ Misst die Grundfläche ohne die zusätzliche Neigung des Erdsaums.
            for(int i=0;i<faces.Length;i+=3){  // ↳ Erfasst auch das letzte schmale Dreieck am Steg.
                var p=points[faces[i]];var a=points[faces[i+1]]-p;var b=points[faces[i+2]]-p;  // ↳ Bildet zwei Richtungen in der Beetebene.
                area+=Math.Abs((double)a.X*b.Z-(double)b.X*a.Z)*.5;  // ↳ Addiert die projizierte Dreiecksfläche.
            }  // ↳ Ende der Flächenprobe.
            Must(Math.Abs(area-form.Area)<.001,"Vollständige Krume trotz begrenzter Unterteilung");  // ↳ Ein fehlender Steg von 16 mal 2 Zentimetern überschreitet die Toleranz.
            var loose=(ArrayMesh)model.GetNode<MeshInstance3D>("Krume").Mesh;  // ↳ Liest auch die Schollen des Großbeets.
            Must(loose.GetSurfaceCount()==2&&loose.SurfaceGetArrayLen(1)<=3200*13,"Großbeet begrenzt die Zahl der Schollen");  // ↳ Höchstens 3.200 Schollen mit je bis zu 13 Punkten.
        }finally{model.Free();}  // ↳ Gibt auch bei einer fehlgeschlagenen Probe die große Krume frei.
    }  // ↳ Ende der Prüfung der schmalen Bucht.
    void ClodChecks(Site loaded){  // ↳ Prüft Schollen, Krümel und Stechkante an echten Beetmodellen und am geladenen Beet.
        var ring=Enumerable.Range(0,32).Select(i=>new Cell((int)MathF.Round(250+50*MathF.Cos(i*MathF.Tau/32)),(int)MathF.Round(250+50*MathF.Sin(i*MathF.Tau/32)))).ToArray();  // ↳ Entspricht einem Pinselklick mit einem Meter Breite.
        var form=new BedOutline(PlotStyle.InkBed,ring);  // ↳ Nutzt die reguläre freie Beetform.
        Must(form.Problem=="","Rundbeet für die Schollenprobe");  // ↳ Prüft die Form wie beim Zeichnen.
        var dug=Crops.FreeBed(form,"",0,false,3,0,false);  // ↳ Unbestelltes Beet direkt nach dem Umgraben.
        var again=Crops.FreeBed(form,"",0,false,3,0,false);  // ↳ Zweiter Aufbau mit derselben Variante.
        var sown=Crops.FreeBed(form,"radish",0,false,3,0,false);  // ↳ Frisch gesätes Beet ohne sichtbare Keimlinge.
        var raised=Crops.FreeBed(form,"",0,false,3,0,true);  // ↳ Unbestelltes Hochbeet mit Brettrahmen aus derselben Kontur.
        try{  // ↳ Gibt die Probemodelle in jedem Fall frei.
            ArrayMesh Earth(Node3D bed)=>(ArrayMesh)bed.GetNode<MeshInstance3D>("Krume").Mesh;  // ↳ Liest die echte Krume des Modells.
            // Every lump ends with its peak, the only point whose normal points straight up.
            List<(float Rise,float Reach,float Sink)> Lumps(ArrayMesh mesh){  // ↳ Zerlegt die zweite Oberfläche in einzelne Schollen.
                using var data=mesh.SurfaceGetArrays(1);  // ↳ Liest Schollen und Krümel.
                var points=data[(int)Mesh.ArrayType.Vertex].AsVector3Array();  // ↳ Lage aller Punkte.
                var normals=data[(int)Mesh.ArrayType.Normal].AsVector3Array();  // ↳ Unterscheidet Fuß, Schulter und Kuppe.
                using var soil=mesh.SurfaceGetArrays(0);  // ↳ Liest die Krume als Auflage.
                var ground=soil[(int)Mesh.ArrayType.Vertex].AsVector3Array();  // ↳ Punkte der Krume.
                var faces=soil[(int)Mesh.ArrayType.Index].AsInt32Array();  // ↳ Sichtbare Dreiecke der Krume.
                float Floor(Vector3 p){  // ↳ Bestimmt die Höhe der Krume unter einem Punkt.
                    for(int f=0;f<faces.Length;f+=3){  // ↳ Durchsucht alle Dreiecke der Krume.
                        var a=ground[faces[f]];var u=ground[faces[f+1]]-a;var v=ground[faces[f+2]]-a;  // ↳ Spannt das Dreieck auf.
                        float den=u.X*v.Z-v.X*u.Z;  // ↳ Grundfläche für die baryzentrische Lage.
                        if(MathF.Abs(den)<1e-12f)continue;  // ↳ Überspringt entartete Dreiecke.
                        float s=((p.X-a.X)*v.Z-(p.Z-a.Z)*v.X)/den,t=((p.Z-a.Z)*u.X-(p.X-a.X)*u.Z)/den;  // ↳ Anteile beider Kanten.
                        if(s>=-1e-5f&&t>=-1e-5f&&s+t<=1.00001f)return a.Y+u.Y*s+v.Y*t;  // ↳ Höhe der Krume an dieser Stelle.
                    }  // ↳ Ende der Suche.
                    return float.NaN;  // ↳ Ohne Krume darunter schlägt jeder Vergleich fehl.
                }  // ↳ Ende der Höhenprobe.
                var result=new List<(float,float,float)>();int first=0;  // ↳ Sammelt die Maße jeder Scholle.
                for(int i=0;i<points.Length;i++){  // ↳ Geht die Punkte in Bauordnung durch.
                    if(normals[i].Y<.99f)continue;  // ↳ Fuß und Schulter liegen schräg, nur die Kuppe zeigt nach oben.
                    var feet=Enumerable.Range(first,i-first).Where(j=>(j-first)%2==0).Select(j=>points[j]).ToArray();  // ↳ Jeder zweite Punkt ab dem ersten ist ein Fuß.
                    float sink=feet.Max(p=>p.Y-Floor(p));  // ↳ Negativ, solange alle Füße in der Krume stecken.
                    var middle=new Vector2(feet.Average(p=>p.X),feet.Average(p=>p.Z));  // ↳ Mitte des Fußes unabhängig von der versetzten Kuppe.
                    result.Add((points[i].Y-feet.Average(p=>p.Y),feet.Max(p=>new Vector2(p.X,p.Z).DistanceTo(middle)),float.IsNaN(sink)?1:sink));  // ↳ Höhe, halbe Breite und Eintauchtiefe.
                    first=i+1;  // ↳ Beginnt die nächste Scholle.
                }  // ↳ Ende der Zerlegung.
                return result;  // ↳ Liefert alle Schollen.
            }  // ↳ Ende der Zerlegung.
            var coarse=Lumps(Earth(dug));var fine=Lumps(Earth(sown));  // ↳ Misst beide Zustände.
            Must(Earth(dug).GetSurfaceCount()==2&&Earth(sown).GetSurfaceCount()==2&&Earth(dug).SurfaceGetMaterial(1)==Earth(dug).SurfaceGetMaterial(0),"Schollen als zweite Oberfläche mit dem Material der Krume");  // ↳ Die Feuchteanzeige gilt damit für beide.
            Must(coarse.Count>=form.Area*300&&fine.Count>=form.Area*100&&fine.Count<coarse.Count,"Dichte Schollen nach dem Umgraben, weniger Krümel nach der Saat · "+coarse.Count+" / "+fine.Count);  // ↳ Ein Meter Rundbeet trägt rund 280 Schollen.
            Must(coarse.Average(c=>c.Rise)>2*fine.Average(c=>c.Rise)&&coarse.Max(c=>c.Reach)>.03f&&fine.Max(c=>c.Reach)<.02f,"Grobe Schollen und feine Krümel");  // ↳ Vergleicht Höhe und Breite der Stücke.
            Must(coarse.Concat(fine).All(c=>c.Sink<-.003f),"Alle Füße stecken in der Krume");  // ↳ Keine Scholle schwebt über einer gröberen Innenfläche.
            using var lumps=Earth(dug).SurfaceGetArrays(1);  // ↳ Liest die Punkte für die Randprobe.
            var placed=lumps[(int)Mesh.ArrayType.Vertex].AsVector3Array();  // ↳ Alle Punkte der Schollen.
            Must(placed.All(p=>form.Contains(p.X+form.Centre.X,p.Z+form.Centre.Y)&&form.DistanceToRim(p.X+form.Centre.X,p.Z+form.Centre.Y)>=.01f),"Schollen bleiben innerhalb der Stechkante");  // ↳ Kein Brocken ragt ins Gras.
            using var twice=Earth(again).SurfaceGetArrays(1);  // ↳ Liest den zweiten Aufbau.
            Must(twice[(int)Mesh.ArrayType.Vertex].AsVector3Array().SequenceEqual(placed),"Gleiche Variante ergibt dieselben Schollen");  // ↳ Kein Flackern beim Neuaufbau eines Beets.
            using var soil=Earth(dug).SurfaceGetArrays(0);  // ↳ Liest die Krume samt Farben.
            var ground=soil[(int)Mesh.ArrayType.Vertex].AsVector3Array();var tones=soil[(int)Mesh.ArrayType.Color].AsColorArray();  // ↳ Lage und Farbe jedes Punkts.
            float Bright(Func<float,bool> where)=>Enumerable.Range(0,ground.Length).Where(i=>where(form.DistanceToRim(ground[i].X+form.Centre.X,ground[i].Z+form.Centre.Y))).Average(i=>tones[i].Luminance);  // ↳ Mittlere Helligkeit nach Randabstand.
            float edge=Bright(d=>d<.006f)/Bright(d=>d>.15f);  // ↳ Vergleicht den Fuß der Stechkante mit der Beetmitte.
            Must(edge<.5f,"Dunkle Stechkante · "+edge);  // ↳ Ohne Abdunklung lag das Verhältnis bei etwa 0,7.
            var high=Lumps(Earth(raised));  // ↳ Misst die Schollen im Hochbeet.
            using var framed=Earth(raised).SurfaceGetArrays(1);  // ↳ Liest ihre Punkte für den Abstand zu den Brettern.
            var boxed=framed[(int)Mesh.ArrayType.Vertex].AsVector3Array();  // ↳ Alle Punkte der Schollen im Hochbeet.
            float gap=boxed.Min(p=>form.DistanceToRim(p.X+form.Centre.X,p.Z+form.Centre.Y));  // ↳ Kleinster Abstand zum Umriss, auf dem Bretter und Pfosten stehen.
            Must(Earth(raised).GetSurfaceCount()==2&&high.Count>=form.Area*200&&high.All(c=>c.Sink<-.003f)&&boxed.All(p=>form.Contains(p.X+form.Centre.X,p.Z+form.Centre.Y))&&gap>=Crops.BoardInset+.008f,"Schollen im Hochbeet mit Abstand zu den Brettern · "+high.Count+" / "+gap);  // ↳ Bretter und Pfosten ragen höchstens 4,4 cm nach innen, kein Brocken steckt im Holz.
            Must(World.LooseSoil(loaded.Id) is {} built&&built.GetSurfaceCount()==2&&World.SoilMaterial(loaded.Id) is ShaderMaterial,"Krümel unter der Feuchteanzeige des geladenen Beets");  // ↳ Das Feuchtematerial überdeckt alle Oberflächen der Krume.
            GD.Print($"OK SCHOLLEN · {coarse.Count} Schollen bis {coarse.Max(c=>c.Reach)*200:0.0} cm breit nach dem Umgraben, {fine.Count} Krümel nach der Saat, Stechkante {edge:0.00} der Beetmitte, Hochbeet {high.Count} Schollen ab {gap*100:0.0} cm vom Rand, Füße in der Krume, gleiche Variante, Großbeet begrenzt, geladenes Beet mit Feuchteanzeige");  // ↳ Geometrienachweis ohne Bildvergleich.
        }finally{dug.Free();again.Free();sown.Free();raised.Free();}  // ↳ Gibt die Probemodelle frei.
    }  // ↳ Ende der Schollenprobe.
    void GrassEdgeChecks(Site bed){  // ↳ Das freihändig gezeichnete und wieder geladene S enthält zwei konkave Buchten.
        var land=World.GetChildren().OfType<Landscape>().Single();  // ↳ Den wirklichen Wiesenknoten der Szene verwenden.
        var outer=bed.Form!;land.Sync(V);  // ↳ Prüft die neue Fläche nach dem Laden einschließlich ihrer Grasnarbe.
        Must(land.GrassEdgeMatches(outer),"Beide Buchten und Boden der S-Kurve");  // ↳ Die Kontur muss auch innerhalb angeschnittener Meter sichtbar bleiben.
        Must(World.EarthRimChecks(bed.Id),"Leicht abgestufter Erdsaum ohne Bretter");  // ↳ Richtet sich nach den echten Dreiecken der geladenen Krume.
        var trial=Valley.Create(263);  // ↳ Zweite Probe für dieselbe Meterbelegung mit anderer Kontur.
        var a=new BedOutline(PlotStyle.InkBed,[new(0,0),new(100,0),new(100,70),new(0,70)]);  // ↳ Obere siebzig Zentimeter des Meters.
        var b=new BedOutline(PlotStyle.InkBed,[new(0,30),new(100,30),new(100,100),new(0,100)]);  // ↳ Gleicher Meter und gleiche Fläche, anderer freier Rand.
        Must(a.Problem==""&&b.Problem==""&&a.Cells.SequenceEqual(b.Cells),"Gemeinsamer Belegungsmeter");  // ↳ Die grobe Maske ist für beide Beete gleich.
        trial.S.Sites.Add(new Site(900,"bed",a.Anchor,0,0){Form=a});land.Sync(trial);  // ↳ Nur die Darstellung des unabhängigen Probehofs synchronisieren.
        Must(land.GrassEdgeMatches(a),"Oberer Teil des Meters");  // ↳ Unten bleibt die Wiese stehen.
        trial.S.Sites[^1]=trial.S.Sites[^1] with{Form=b};land.Sync(trial);  // ↳ Keinerlei andere Belegungsänderung.
        Must(land.GrassEdgeMatches(b),"Konturtausch bei identischer Meterbelegung");  // ↳ Alte Fläche wieder mit Gras füllen.
        trial.S.Sites.RemoveAt(trial.S.Sites.Count-1);land.Sync(trial);  // ↳ Den letzten Umriss entfernen.
        Must(land.GrassEdgeMatches(null),"Wiese nach Abriss vollständig");  // ↳ Auch das letzte leere Stück darf nicht in der Maske bleiben.
        land.Sync(V);  // ↳ Die tatsächliche Ansicht wiederherstellen.
        NarrowBankChecks();  // ↳ Prüft die Verfeinerung einer sehr großen Kontur mit schmaler Bucht.
        ClodChecks(bed);  // ↳ Prüft Schollen, Krümel und Stechkante auch am geladenen Beet.
        GD.Print("OK GRASKANTE · beide Buchten, Erdsaum, vier Dichten, geladenes S, Konturwechsel im selben Meter und Abriss");  // ↳ Geometrienachweis, unabhängig von der zusätzlichen Sichtprüfung.
    }  // ↳ Ende der Konturprobe.
    IEnumerable<int> InkBedInput(bool moon){  // ↳ Verfolgt einen gezeichneten Beetrand vom Weltklick bis zum fertigen Boden.
        LoadWorld(Valley.Create(263));  // ↳ Beginnt auf der unbestellten Wiese ohne vorgewähltes Raster.
        void FrameBed(){  // ↳ Hält den gleichen Ausschnitt vor dem Zeichnen und nach dem Laden.
            World.Focus(new(2.2f,0,3.05f),15);World.Pitch=1.23f;World.Yaw=0;World.Camera(V,0,true);  // ↳ Zeigt den Rand und die freie Bucht von oben.
        }  // ↳ Ende von FrameBed
        FrameBed();yield return 0;  // ↳ Wartet auf die aktualisierte Kameraprojektion.
        decimal balance=V.F.Money;  // ↳ Ein ebenerdiges Beet kostet Handarbeit und kein Geld.
        foreach(var f in BrushClick("Beete"))yield return f;  // ↳ Öffnet das Beetwerkzeug über die sichtbare Leiste.
        Must(InkBed&&Layout==PlotStyle.InkBed&&Draft==null&&!RaisedBeds,"Beete startet ohne Raster oder Aufpreis");  // ↳ Schließt eine unbemerkte Vorgabe des Meterpinsels aus.
        string style=moon?"Pinsel und Radierer":"Kontur";  // ↳ Die Sichel entsteht allein aus tatsächlich gemalter und wieder entfernter Erde.
        if(moon){
            Ui.Widget<HSlider>("inkbrush").Value=300;yield return 0;  // ↳ Eine runde Fläche mit drei Metern Durchmesser beginnen.
            var stamp=BrushPoint(85,87,50);  // ↳ Den Pinsel frei innerhalb eines Bodenmeters aufsetzen.
            BrushEvent(stamp,true);yield return 0;BrushEvent(stamp,false);yield return 0;  // ↳ Den Abdruck genauso wie im Spiel setzen.
            Must(BedPreview?.Area>7&&V.PhaseCount==0,"Runde Ausgangsfläche ohne Vorlage");  // ↳ Noch keine Bucht oder fertige Form vorgeben.
            foreach(var f in BrushClick("Radierer"))yield return f;  // ↳ Nur die rechte Seite wieder freilegen.
            Ui.Widget<HSlider>("inkbrush").Value=270;yield return 0;  // ↳ Ein kleinerer Durchmesser formt zwei deutliche Spitzen.
            var bay=BrushPoint(145,87,50);  // ↳ Die zweite Spur schneidet den rechten Rand.
            BrushEvent(bay,true);yield return 0;BrushEvent(bay,false);yield return 0;  // ↳ Nur die verbleibende Fläche soll in die Rechnung eingehen.
            foreach(var f in BrushClick("Malen"))yield return f;  // ↳ Der gezeichnete Rand bleibt beim Wechsel erhalten.
            Must(V.PhaseCount==0&&!Ui.Named("Halbmond"),"Keine vordefinierte Form im Bauplan");  // ↳ Kein Aufruf einer Spezialfunktion.
        }else{
            foreach(var f in BrushClick("Kontur"))yield return f;  // ↳ Zweite Probe mit einer frei gezeichneten Einbuchtung.
            BrushEvent(BrushPoint(6,8,50),true);yield return 0;  // ↳ Die Umrandung am Ziel beginnen.
            Vector2[] edge=[BrushPoint(107,18,50),BrushPoint(206,8,50),BrushPoint(211,97,50),  // ↳ Verläuft vom oberen Knick zum rechten Rand.
                BrushPoint(155,113,50),BrushPoint(182,195,50),BrushPoint(76,213,50)];  // ↳ Spart eine Einbuchtung aus und schwenkt nach links.
            foreach(var p in edge){BrushEvent(p);yield return 0;}  // ↳ Hält die Taste zwischen den Weltpunkten gedrückt.
            BrushEvent(BrushPoint(13,150,50),false);yield return 0;  // ↳ Überlässt dem Werkzeug den letzten Schluss zum Anfang.
        }  // ↳ Ende der beiden Zeichengesten.
        yield return 0;  // ↳ Wartet auf den vollständigen Entwurf im Bild.
        Must(BedPreview is {Ready.Count:1,Skipped.Count:0,Painted.Length:1}&&Ui.HasAction("Beete anlegen")&&!V.Busy&&V.F.Money==balance,  // ↳ Genau eine freie Fläche darf bereitstehen.
            style+" vor Bestätigung · "+BedPreview?.Hint);  // ↳ Nennt bei einer Sperre die Ursache aus der Vorschau.
        var form=BedPreview!.Painted![0];var rim=form.Rim;  // ↳ Misst den gezeichneten Rand unabhängig von den belegten Bodenmetern.
        Must(form.Style==PlotStyle.InkBed&&rim.Count>4&&form.Points.Any(p=>p.X%10!=0&&p.Z%10!=0),style+" mit freien Zentimeterpunkten");  // ↳ Ein Rechteck oder ein Zehn-Zentimeter-Raster reicht nicht.
        double area=0;  // ↳ Summiert gerichtete Trapeze entlang des geschlossenen Außenrands.
        for(int i=0;i<rim.Count;i++){  // ↳ Bezieht die letzte Kante zurück zum ersten Punkt ein.
            var a=rim[i];var b=rim[(i+1)%rim.Count];  // ↳ Liest die beiden sichtbaren Randpunkte in Metern.
            area+=((double)a.X+b.X)*(b.Y-(double)a.Y)/2;  // ↳ Zieht Einbuchtungen mit umgekehrtem Vorzeichen ab.
        }  // ↳ Ende der unabhängigen Flächenmessung.
        area=Math.Abs(area);  // ↳ Die Zeichenrichtung verändert die Fläche nicht.
        Must(area>.5&&Math.Abs(BedPreview.Area-area)<.0001,style+" misst die Kontur statt des Rahmens");  // ↳ Lässt nur die Rundung der sichtbaren Weltkoordinaten zu.
        if(moon){  // ↳ Verlangt eine Wölbung links, zwei rechte Spitzen und freie Erde in der Bucht.
            Must(form.Contains(1.05f,1.75f)&&!form.Contains(2.1f,1.75f)&&rim.Min(p=>p.X)<.3f&&  // ↳ Die Mitte der ausradierten Bucht bleibt ausgespart.
                rim.Any(p=>p.X>2.3f&&p.Y<.65f)&&rim.Any(p=>p.X>2.3f&&p.Y>2.85f),"Zwei Spitzen am gemalten Rand");  // ↳ Beim Abtragen keine rechteckige Kante erzeugen.
            double r=1.5,s=1.35,d=1.2;  // ↳ Unabhängige Kontrolle über die Überschneidung zweier Kreise.
            double x=(d*d+r*r-s*s)/(2*d),h=Math.Sqrt(r*r-x*x);  // ↳ Höhe der gemeinsamen Sehne über der Achse.
            double remaining=Math.PI*r*r-r*r*Math.Acos(x/r)-s*s*Math.Acos((d-x)/s)+d*h;  // ↳ Gerundete Zentimeterpunkte dürfen eine kleine Abweichung erzeugen.
            Must(Math.Abs(area-remaining)<.05,"Gemalte Fläche stimmt mit der Kreisüberschneidung überein");  // ↳ Den Pinsel unabhängig vom angezeigten Umriss messen.
            Shot("Halbmond");  // ↳ Markiert die unverbindliche Vorschau für die gezielte Grafikprüfung.
        }else Must(form.Contains(1.5f,2.2f)&&!form.Contains(4f,2.4f),"Die selbst gezeichnete Einbuchtung bleibt frei");  // ↳ Prüft die Wirkung der Zwischenbewegungen.
        bool Exact(BedOutline? saved)=>saved?.Style==PlotStyle.InkBed&&saved.Points.SequenceEqual(form.Points)&&Math.Abs(saved.Area-area)<.0001;  // ↳ Verlangt dieselbe Zentimeterfolge und Fläche in jedem Speicherzustand.
        if(!moon){  // ↳ Nur der frei gezogene Testumriss wird ausdrücklich vorgemerkt.
            Hit("Vormerken");yield return 0;  // ↳ Merkt den noch unbestellten Entwurf vor.
            LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;  // ↳ Liest die Vorlage aus dem Spielstand.
            Hit("Beete");yield return 0;Hit("Phase öffnen");yield return 0;  // ↳ Öffnet die gespeicherte Freiform ohne manuelle Rasterwahl.
            Must(InkBed&&Exact(BedPreview?.Painted?.Single())&&V.F.Money==balance&&!V.Busy,style+" bleibt als Vorlage ungebucht");  // ↳ Prüft die unveränderte Fläche nach dem Laden.
        }  // ↳ Die gemalte Sichel geht direkt aus dem Pinsel in den Auftrag.
        Hit("Beete anlegen");yield return 0;  // ↳ Bestätigt genau einen Arbeitsauftrag.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;  // ↳ Setzt die Arbeit nach einem zweiten Laden fort.
        Must(Exact(V.Player.Jobs.Single().Form)&&V.F.Money==balance,style+" im geladenen Arbeitsauftrag");  // ↳ Prüft auch die Form innerhalb der Warteschlange.
        Drain();Open("");FrameBed();yield return 0;yield return 0;  // ↳ Zeigt die fertig bearbeitete Erde ohne Werkzeugvorschau.
        if(moon)Shot("Mondbeet");  // ↳ Markiert den fertigen Halbmond im gleichen Kameraausschnitt.
        var saved=ValleyStore.Decode(ValleyStore.Encode(V));  // ↳ Liest zuletzt die dauerhaft angelegte Fläche zurück.
        var site=saved.S.Sites.Single(b=>b.Kind=="bed");  // ↳ Auch die gebogene Kontur bildet genau ein Beet.
        Must(saved.F.Tiles.Count==1&&Exact(site.Form)&&Math.Abs(site.Area-area)<.0001&&saved.F.Money==balance,style+" nach Abschluss und Laden");  // ↳ Prüft dauerhaften Flächenerhalt und die kostenlose Handarbeit.
        GD.Print($"OK {(moon?"HALBMOND":"FREIE BEETKONTUR")} · {rim.Count} Randpunkte · {area:0.0000} m² · 0 € · {(moon?"gemalt und ausradiert":"eigene Kontur vorgemerkt")}, Auftrag und Beet geladen");  // ↳ Trennt die geprüften Eingaben und das Laden der fertig angelegten Erde.
    }  // ↳ Ende von InkBedInput

    IEnumerable<int> PaintChecks()  // ↳ Prüft die freien Striche vom Menü bis zum geladenen Hof.
    {  // ↳ Beginn von PaintChecks
        foreach(var f in OrchardInput())yield return f;  // ↳ Prüft den gezogenen Baum vor den freien Beetformen.
        foreach(var f in InkBrushInput())yield return f;  // ↳ Verbindet freie Striche und prüft Korrektur sowie Vorlagen.
        foreach(var f in InkFillInput())yield return f;  // ↳ Prüft die automatische Füllung mit tatsächlichen Zeigerzügen.
        foreach(var f in InkBedInput(true))yield return f;  // ↳ Prüft den Halbmond mit krummen Zentimetergrenzen.
        foreach(var f in InkBedInput(false))yield return f;  // ↳ Zeichnet und speichert eine eigene Außenkontur.
        foreach(var f in BrushWidthInput())yield return f;  // ↳ Prüft die Fokusabgabe direkt zum ersten Pinselstrich.
        foreach(var f in BrushCrossing(false))yield return f;  // ↳ Prüft den Beetpinsel über dem Bedienfeld.
        foreach(var f in BrushCrossing(true))yield return f;  // ↳ Prüft denselben Bewegungsablauf beim Mähen.
        GD.Print("OK PINSELWECHSEL · Beet und Wiese, zwei Teilstücke ohne Brücke, Fensterabbruch und Escape");  // ↳ Meldet beide bestandenen Eingabewege.
        foreach(var f in FineBrushInput())yield return f;  // ↳ Prüft das feine Beet bis zum Abschluss der Arbeit.
        foreach(var f in EarthBrushInput())yield return f;  // ↳ Prüft den Geländezug und den Wechsel zum freien Malen.
        LoadWorld(Valley.Create(263));  // ↳ Öffnet den Testhof mit seinem tatsächlichen Spielstand.
        World.Focus(new(2,0,1),20);World.Pitch=.87f;World.Yaw=0;World.Camera(V,0,true);yield return 0;  // ↳ Richtet die Kamera für den Mauszug auf die freie Wiese.
        Hit("Beete");yield return 0;  // ↳ Wählt „Beete“ und lässt die Ansicht aktualisieren.
        Hit("Meterpinsel");yield return 0;  // ↳ Behält die ursprüngliche Probe mit acht ganzen Bodenfeldern.
        SketchInput(new(0,0),new(4,0),new(4,3));yield return 0;  // ↳ Führt den Mauszug über die Weltansicht aus.
        Cell[] elbow=[new(0,0),new(1,0),new(2,0),new(3,0),new(4,0),new(4,1),new(4,2),new(4,3)];  // ↳ Erwartet genau acht Wiesenmeter entlang des L.
        Must(Brush&&Draft!=null&&Draft.ToHashSet().SetEquals(elbow)&&!V.Busy,"Der Meterpinsel zeichnet genau das L, die Mitte bleibt frei");  // ↳ Prüft „Der Meterpinsel zeichnet genau das L, die Mitte bleibt frei“.
        Must(BedPreview?.Painted is [var first]&&first.Cells.ToHashSet().SetEquals(elbow)&&first.Rim.Count>8,"Abgerundete zusammenhängende Kontur");  // ↳ Prüft „Abgerundete zusammenhängende Kontur“.
        Plot(2,0);yield return 0;  // ↳ Führt den Mauszug über die Weltansicht aus.
        Must(Draft!.Count==8,"Übermalen lässt den Strich bestehen");  // ↳ Prüft „Übermalen lässt den Strich bestehen“.
        QaInput=true;  // ↳ Setzt QaInput auf true;
        try{  // ↳ Beginnt einen Abschnitt mit Fehlerbehandlung.
            var at=World.Eye.UnprojectPosition(World.OnGround(WorldView.Grid(new(2,0)) with{Y=0}));  // ↳ Ermittelt at für PaintChecks.
            _Input(new InputEventMouseButton{Position=at,ButtonIndex=MouseButton.Left,Pressed=true,ShiftPressed=true});  // ↳ Ruft _Input auf.
            _Input(new InputEventMouseButton{Position=at,ButtonIndex=MouseButton.Left,Pressed=false});  // ↳ Ruft _Input auf.
            Must(Draft!.Count==7,"Umschalt radiert eine Stelle");  // ↳ Prüft „Umschalt radiert eine Stelle“.
            StepPoint(false);  // ↳ Ruft StepPoint auf.
            _Input(new InputEventMouseButton{Position=at,ButtonIndex=MouseButton.Left,Pressed=true});  // ↳ Ruft _Input auf.
            _Input(new InputEventMouseMotion{Position=Vector2.Zero,ButtonMask=MouseButtonMask.Left});  // ↳ Ruft _Input auf.
            _Input(new InputEventKey{Keycode=Key.Escape,Pressed=true});  // ↳ Ruft _Input auf.
            _Input(new InputEventMouseButton{Position=at,ButtonIndex=MouseButton.Left,Pressed=false});  // ↳ Ruft _Input auf.
            Must(Draft!.ToHashSet().SetEquals(elbow)&&!V.Busy,"Abbruch lässt den ersten Strich stehen");  // ↳ Prüft „Abbruch lässt den ersten Strich stehen“.
        }finally{QaInput=false;}  // ↳ Beendet die simulierten Eingaben auch nach einem Fehler.
        Hit("Radierer");yield return 0;Plot(2,0);yield return 0;  // ↳ Wählt „Radierer“ und lässt die Ansicht aktualisieren.
        Must(Draft!.Count==7&&BedPreview!.Ready.Count==2,"Radieren trennt die Inseln");  // ↳ Prüft „Radieren trennt die Inseln“.
        Hit("Rückgängig");yield return 0;Must(Draft!.Count==8,"Ganze Spur zurück");  // ↳ Wählt „Rückgängig“ und lässt die Ansicht aktualisieren.
        Hit("Wiederholen");yield return 0;Must(Draft!.Count==7,"Lücke wiederhergestellt");  // ↳ Wählt „Wiederholen“ und lässt die Ansicht aktualisieren.
        KeyPress(Key.Z,true);yield return 0;Hit("Malen");yield return 0;  // ↳ Sendet den Tastendruck über die normale Eingabe.
        Plot(0,3);yield return 0;  // ↳ Führt den Mauszug über die Weltansicht aus.
        Must(BedPreview!.Ready.Count==2&&!Draft!.Contains(new(2,3))&&V.F.Tiles.Count==0,"Zwei getrennte Striche ohne Kauf");  // ↳ Prüft „Zwei getrennte Striche ohne Kauf“.
        Hit("Vormerken");yield return 0;  // ↳ Wählt „Vormerken“ und lässt die Ansicht aktualisieren.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;  // ↳ Öffnet den Testhof mit seinem tatsächlichen Spielstand.
        Hit("Beete");yield return 0;Hit("Phase öffnen");yield return 0;  // ↳ Wählt „Beete“ und lässt die Ansicht aktualisieren.
        var drawn=elbow.Append(new(0,3)).ToHashSet();  // ↳ Ermittelt drawn für PaintChecks.
        Must(Layout==PlotStyle.Paint&&Draft!.ToHashSet().SetEquals(drawn),"Maske als Vorlage geladen");  // ↳ Prüft „Maske als Vorlage geladen“.
        Hit("Beete anlegen");yield return 0;  // ↳ Wählt „Beete anlegen“ und lässt die Ansicht aktualisieren.
        Must(V.Player.Jobs.Count==2&&V.Player.Jobs.SelectMany(j=>j.Form!.Cells).ToHashSet().SetEquals(drawn),"Beide Arbeitsaufträge entsprechen der Vorschau");  // ↳ Prüft „Beide Arbeitsaufträge entsprechen der Vorschau“.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));Drain();yield return 0;  // ↳ Öffnet den Testhof mit seinem tatsächlichen Spielstand.
        Must(V.F.Tiles.Count==2&&V.At(new(2,2))==null&&V.S.Sites.Where(s=>s.Kind=="bed").SelectMany(s=>s.Cells()).ToHashSet().SetEquals(drawn),"Freie Mitte nach dem Laden");  // ↳ Prüft „Freie Mitte nach dem Laden“.
        var target=V.At(new(0,0))!;  // ↳ Ermittelt target für PaintChecks.
        Must(V.Order("sow",target.At,"radish").Ok,"Gezeichnetes Beet besäen");Drain();  // ↳ Prüft „Gezeichnetes Beet besäen“.
        var copy=ValleyStore.Decode(ValleyStore.Encode(V));  // ↳ Ermittelt copy für PaintChecks.
        Must(copy.F.Find(target.Id)!.Crop=="radish"&&copy.At(new(0,0))!.Form!.Contains(.5f,.5f),"Aussaat und genaue Form nach dem Laden");  // ↳ Prüft „Aussaat und genaue Form nach dem Laden“.
        Must(!V.PrepareBeds([new(0,0),new(2,2)],PlotStyle.Paint).Ok&&!V.Busy,"Belegte Insel bricht den gesamten Auftrag ab");  // ↳ Prüft „Belegte Insel bricht den gesamten Auftrag ab“.
        var circle=FieldBrush.Disc(new(2,2),2).ToArray();  // ↳ Ermittelt circle für PaintChecks.
        Must(circle.Length==13&&!circle.Contains(new(0,0)),"Kreis ohne die Ecken des Quadrats");  // ↳ Prüft „Kreis ohne die Ecken des Quadrats“.
        var ring=V.InspectPaint(circle.Where(p=>p!=new Cell(2,2)).ToArray());  // ↳ Ermittelt ring für PaintChecks.
        Must(ring.Painted!.SelectMany(b=>b.Cells).ToHashSet().SetEquals(circle.Except([new Cell(2,2)])),"Ausgesparte Insel wird nicht gefüllt");  // ↳ Prüft „Ausgesparte Insel wird nicht gefüllt“.
        var diagonal=FieldBrush.Sweep(new(-4,3),new(4,-5)).ToArray();  // ↳ Ermittelt diagonal für PaintChecks.
        Must(diagonal.Length==17&&diagonal.Reverse().SequenceEqual(FieldBrush.Sweep(new(4,-5),new(-4,3))),"Schnelle Diagonale in beiden Richtungen");  // ↳ Prüft „Schnelle Diagonale in beiden Richtungen“.
        GD.Print("OK MALEN · L, Übermalen, Radierer, Rücknahme, zwei Inseln, Aufträge laden, pflanzen, Sperrfall, Loch und Diagonale");  // ↳ Protokolliert den bestandenen Abschnitt der Spielprobe.
        LoadWorld(Valley.Create(263));  // ↳ Öffnet den Testhof mit seinem tatsächlichen Spielstand.
        World.Focus(new(2,0,1),20);World.Pitch=.87f;World.Yaw=0;World.Camera(V,0,true);yield return 0;  // ↳ Richtet die Kamera für den Mauszug auf die freie Wiese.
        Hit("Mehr");yield return 0;Hit("Rasen mähen");yield return 0;  // ↳ Wählt „Mehr“ und lässt die Ansicht aktualisieren.
        Must(Tool=="mowbrush","Der Einstieg ist der freie Mähpinsel");  // ↳ Prüft „Der Einstieg ist der freie Mähpinsel“.
        KeyPress(Key.F1);yield return 0;  // ↳ Sendet den Tastendruck über die normale Eingabe.
        Must(Ui.GuideTopic=="nature"&&Ui.ToolHelp("nature").Risk.Contains("Blühsaum"),"F1 erklärt den Mähpinsel am Werkzeug");  // ↳ Prüft „F1 erklärt den Mähpinsel am Werkzeug“.
        KeyPress(Key.Escape);yield return 0;  // ↳ Prüft „Der Einstieg ist der freie Mähpinsel“.
        Hit("Pinsel größer");yield return 0;Hit("Pinsel größer");yield return 0;  // ↳ Wählt „Pinsel größer“ und lässt die Ansicht aktualisieren.
        var mid=new Cell(25,25);var tap=BrushPoint(mid.X,mid.Z,FieldBrush.FineScale);  // ↳ Pixelmitte im Meter (2,2), unabhängig von Rundungen am Metergitter.
        BrushEvent(tap,true);yield return 0;BrushEvent(tap,false);yield return 0;  // ↳ Ein Tupfer mit Ø 5 m.
        var disc=FieldBrush.LawnTrail(mid,mid,2).Where(p=>V.MeadowAllowed(FieldBrush.Metre(p))).ToHashSet();int full=LawnPixels;  // ↳ Echter Kreis in Zehntelmetern (BP-046.03).
        Must(Draft!=null&&Draft.ToHashSet().SetEquals(disc)&&full==disc.Count(p=>V.FloraAt(FieldBrush.Metre(p)).Cuttable)&&full>1900&&!V.Busy,"Vorschau der runden Mähfläche · "+Valley.MownArea(full));  // ↳ Rund 19,6 m² statt 13 Meterquadraten.
        Hit("Pinsel kleiner");yield return 0;  // ↳ Ø 3 m für den Radierer.
        Hit("Radierer");yield return 0;BrushEvent(tap,true);yield return 0;BrushEvent(tap,false);yield return 0;  // ↳ Radiert die Mitte in derselben runden Form aus.
        var rim=disc.Except(FieldBrush.LawnTrail(mid,mid,1)).ToHashSet();var metres=rim.Select(FieldBrush.Metre).Where(c=>V.FloraAt(c).Cuttable).ToHashSet();  // ↳ Übrig bleibt ein Ring, der Meter (2,2) ist ganz frei.
        var spared=V.FloraAt(new(2,2));int edgeHeight=V.FloraAt(new(2,0)).Height;int area=LawnPixels;  // ↳ Bewuchs der Mitte und am Ringrand vor dem Schnitt.
        Must(Draft!=null&&Draft.ToHashSet().SetEquals(rim)&&!metres.Contains(new(2,2))&&area<full,"Mitte ausradiert · "+Valley.MownArea(area));  // ↳ Die Fläche sinkt um die ausradierten Pixel.
        Hit("Jetzt mähen");yield return 0;  // ↳ Wählt „Jetzt mähen“ und lässt die Ansicht aktualisieren.
        Must(V.Player.Jobs.SelectMany(Valley.MowingSquares).ToHashSet().SetEquals(metres)&&V.Player.Jobs.Sum(Valley.MowingPixels)==area,"Mähauftrag mit freiem Zentrum");  // ↳ Halte und Fläche stimmen mit der Vorschau überein.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));Drain();yield return 0;  // ↳ Öffnet den Testhof mit seinem tatsächlichen Spielstand.
        Must(V.FloraAt(new(2,2))==spared&&V.FloraAt(new(0,0)).Height>23&&V.FloraAt(new(2,0)).Height<edgeHeight,"Nur der gezeichnete Ring wurde gekürzt");  // ↳ Mitte unberührt, Ringrand anteilig gekürzt.
        LoadWorld(Valley.Create(263));yield return 0;  // ↳ Öffnet den Testhof mit seinem tatsächlichen Spielstand.
        Must(V.Order("hoe",new(0,0)).Ok,"Beet neben der Wiese");Drain();yield return 0;  // ↳ Prüft „Beet neben der Wiese“.
        World.Focus(new(2,0,1),20);World.Pitch=.87f;World.Yaw=0;World.Camera(V,0,true);yield return 0;  // ↳ Richtet die Kamera für den Mauszug auf die freie Wiese.
        Hit("Mehr");yield return 0;Hit("Rasen mähen");yield return 0;Hit("Blühsaum");yield return 0;  // ↳ Wählt „Mehr“ und lässt die Ansicht aktualisieren.
        BrushEvent(BrushPoint(25,15,FieldBrush.FineScale),true);yield return 0;BrushEvent(BrushPoint(45,15,FieldBrush.FineScale),false);yield return 0;  // ↳ Zieht die runde Spur von Meter (2,1) nach (4,1).
        Must(Spared.ToHashSet().SetEquals([new Cell(2,1),new Cell(2,2)])&&RoadPreview.Contains(new(3,1))&&RoadPreview.Contains(new(4,1))&&!V.Busy,"Goldener Rand und freie Wiese daneben");  // ↳ Der Saum neben dem Beet bleibt, außen wird gemäht.
        Hit("Mähstrich zurück");yield return 0;Must(Draft==null,"Mähstrich vollständig rückgängig");  // ↳ Wählt „Mähstrich zurück“ und lässt die Ansicht aktualisieren.
        Hit("Mähstrich wiederholen");yield return 0;Hit("Jetzt mähen");Drain();yield return 0;  // ↳ Wählt „Mähstrich wiederholen“ und lässt die Ansicht aktualisieren.
        Must(V.FloraAt(new(2,1)).Flowers>46&&V.FloraAt(new(3,1)).Flowers==9,"Blühsaum bleibt am Beet erhalten");  // ↳ Prüft „Blühsaum bleibt am Beet erhalten“.
        GD.Print("OK BLÜHSAUM · Mähspur zurücknehmen, wiederholen und nur außerhalb des Beetrands schneiden");  // ↳ Protokolliert den bestandenen Abschnitt der Spielprobe.
        foreach(var frame in FreeBuildChecks())yield return frame;  // ↳ Bedient die freien Baukanten und die versetzten Wegenden im Gesamtdurchlauf.
        foreach(var frame in RadiusChecks())yield return frame;  // ↳ Steuert die Schleife mit var frame in RadiusChecks())yield return frame;
        foreach(var frame in LocationChecks())yield return frame;  // ↳ Steuert die Schleife mit var frame in LocationChecks())yield return…
        GD.Print($"OK RUNDPINSEL · Ø 5 m mit {Valley.MownArea(full)} Vorschau, Mitte Ø 3 m ausradiert, {Valley.MownArea(area)} nach Laden anteilig gemäht, Gras in der Mitte erhalten");  // ↳ Protokolliert den bestandenen Abschnitt der Spielprobe.
    }  // ↳ Ende von PaintChecks
    IEnumerable<int> RadiusChecks(){  // ↳ Prüft Kreisgeometrie, Kostengrenzen und das Ergebnis eines gebauten Bogens.
        LoadWorld(Valley.Create(263));  // ↳ Öffnet den Testhof mit seinem tatsächlichen Spielstand.
        World.Focus(new(0,0,2),26);World.Pitch=1.15f;World.Yaw=0;World.Camera(V,0,true);yield return 0;  // ↳ Richtet die Kamera für den Mauszug auf die freie Wiese.
        decimal before=V.F.Money;  // ↳ Ergänzt RadiusChecks um decimal before=V.F.Money;
        Hit("Bauen");yield return 0;Hit("Kiesweg");yield return 0;Hit("Radius");yield return 0;  // ↳ Wählt „Bauen“ und lässt die Ansicht aktualisieren.
        Plot(-4,1,8,0);yield return 0;  // ↳ Führt den Mauszug über die Weltansicht aus.
        Must(RoadOK&&Radial&&ArcPreview?.Radius==6&&V.F.Money==before,"Radius 6 m vor dem Kauf · "+RoadHint);  // ↳ Prüft „Radius 6 m vor dem Kauf · “.
        KeyPress(Key.F1);yield return 0;  // ↳ Sendet den Tastendruck über die normale Eingabe.
        Must(Ui.GuideTopic=="paths"&&Ui.ToolHelp("paths").Risk.Contains("4 m Radius"),"F1 erklärt den Mindestradius");  // ↳ Prüft „F1 erklärt den Mindestradius“.
        KeyPress(Key.Escape);yield return 0;  // ↳ Sendet den Tastendruck über die normale Eingabe.
        Must(Radial&&Draft!=null&&RoadOK,"Hilferückweg erhält den Kreisbogen");  // ↳ Prüft „Hilferückweg erhält den Kreisbogen“.
        var first=ArcPreview!.Layout();  // ↳ Ermittelt first für RadiusChecks.
        Must(first.Spine.All(p=>Math.Abs(System.Numerics.Vector2.Distance(p,first.Centre)-6)<.0001)&&  // ↳ Prüft den Zustand der Spielwelt.
            Math.Abs(first.Length-12*Math.Asin(2.0/3))<.0001,"Alle Bogenpunkte und die Länge stimmen mit dem Kreis überein");  // ↳ Ruft Math.Abs auf.
        Ui.Widget<HSlider>("curve.radius").Value=3;yield return 0;  // ↳ Ergänzt RadiusChecks um Ui.Widget<HSlider>("curve.radius").V…
        Must(!RoadOK&&RoadHint.Contains("Mindestens 4")&&!Ui.Named("Strecke bauen")&&ActivePhase()==null,"Kein Ersatz durch eine Gerade bei zu kleinem Radius");  // ↳ Prüft „Kein Ersatz durch eine Gerade bei zu kleinem Radius“.
        ConfirmStroke();yield return 0;  // ↳ Ruft ConfirmStroke auf.
        Must(V.F.Money==before&&Draft!=null,"Ungültige Kurve bleibt korrigierbar");  // ↳ Prüft „Ungültige Kurve bleibt korrigierbar“.
        Ui.Widget<HSlider>("curve.radius").Value=6;yield return 0;  // ↳ Ergänzt RadiusChecks um Ui.Widget<HSlider>("curve.radius").V…
        Hit("Bogenseite wechseln");yield return 0;  // ↳ Wählt „Bogenseite wechseln“ und lässt die Ansicht aktualisieren.
        var road=RoadPreview.ToHashSet();  // ↳ Ermittelt road für RadiusChecks.
        Must(RoadOK&&road.Any(c=>c.Z>1)&&!road.SetEquals(first.Tiles.Keys),"Gespiegelter Verlauf · "+RoadHint);  // ↳ Prüft „Gespiegelter Verlauf · “.
        var planned=ArcPreview!;  // ↳ Ermittelt planned für RadiusChecks.
        foreach(var (tile,polys) in planned.Layout().Tiles)  // ↳ Steuert die Schleife mit var (tile,polys) in planned.Layout().Tiles)
            Must(polys.SelectMany(p=>p).All(v=>v.At.X>=tile.X&&v.At.X<=tile.X+1&&v.At.Y>=tile.Z&&v.At.Y<=tile.Z+1),"Naht am Feldrand");  // ↳ Prüft „Naht am Feldrand“.
        Hit("Vormerken");yield return 0;  // ↳ Wählt „Vormerken“ und lässt die Ansicht aktualisieren.
        var phase=V.Phase(0)!;  // ↳ Ermittelt phase für RadiusChecks.
        Must(phase.MoveTo(new(-4,0),1) is {Radius:6,ReverseBend:true} turned&&turned.Points[1]==new Cell(-4,8),"Bogen als Vorlage drehen");  // ↳ Prüft „Bogen als Vorlage drehen“.
        Must(!(phase with{Radius=3}).Valid&&!(phase with{Kind="fence"}).Valid&&!(phase with{Style=0}).Valid,"Ungültige Kreisvorlage zurückweisen");  // ↳ Prüft „Ungültige Kreisvorlage zurückweisen“.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;  // ↳ Öffnet den Testhof mit seinem tatsächlichen Spielstand.
        Hit("Bauen");yield return 0;Hit("Phase öffnen");yield return 0;  // ↳ Wählt „Bauen“ und lässt die Ansicht aktualisieren.
        Must(Radial&&RoadOK&&ArcPreview==planned&&road.SetEquals(RoadPreview),"Kreisbogen nach Laden");  // ↳ Prüft „Kreisbogen nach Laden“.
        Hit("Strecke bauen");yield return 0;  // ↳ Wählt „Strecke bauen“ und lässt die Ansicht aktualisieren.
        Must(road.All(c=>V.At(c)?.Arc==planned)&&V.F.Money==before-8.76m&&road.Sum(c=>V.At(c)!.Price)==8.76m,"Preis und belegte Wegfläche");  // ↳ Prüft „Preis und belegte Wegfläche“.
        var again=ValleyStore.Decode(ValleyStore.Encode(V));  // ↳ Ermittelt again für RadiusChecks.
        Must(road.All(c=>again.At(c)?.Arc==planned)&&!again.BuildLine("path",[],arc:planned).Ok,"Kreis nach Laden erhalten und nicht doppelt bezahlt");  // ↳ Prüft „Kreis nach Laden erhalten und nicht doppelt bezahlt“.
        Hit("Bau zurücknehmen");yield return 0;  // ↳ Wählt „Bau zurücknehmen“ und lässt die Ansicht aktualisieren.
        Must(V.F.Money==before&&road.All(c=>V.At(c)==null),"Rücknahme des ganzen Wegs");  // ↳ Prüft „Rücknahme des ganzen Wegs“.
        var half=planned with{Radius=4};  // ↳ Ermittelt half für RadiusChecks.
        Must(Math.Abs(half.Layout().Length-4*Math.PI)<.0001&&(half with{Width=3}).Layout().Tiles.Count>half.Layout().Tiles.Count,"Halbkreis und Wegbreite");  // ↳ Prüft „Halbkreis und Wegbreite“.
        Must(V.BuildLine("fence",[new(0,3)]).Ok&&!V.CheckLine("path",[],arc:planned).Ok&&  // ↳ Prüft „path“.
            !V.BuildLine("path",[],arc:planned).Ok&&V.F.Money==before-2,"Zaun im Bogen stoppt den gesamten Bau ohne Kosten");  // ↳ Ergänzt RadiusChecks um !V.BuildLine("path",[],arc:planned).…
        Must(!V.BuildLine("fence",[],arc:planned).Ok&&V.UndoLine().Ok&&V.BuildLine("path",[],pavers:true,arc:planned).Ok&&  // ↳ Prüft „path“.
            V.F.Money==before-26.27m&&road.Sum(c=>V.At(c)!.Price)==26.27m,"Pflaster nach Entfernen des Hindernisses");  // ↳ Ergänzt RadiusChecks um V.F.Money==before-26.27m&&road.Sum(c…
        yield return 0;  // ↳ Gibt den nächsten Wert zurück und hält den Durchlauf offen.
        GD.Print("OK KREISWEG · 6 m Radius, Mindestmaß, Seite, Naht, Vorlage, Laden, Bau, Preis, Rücknahme, Halbkreis, Hindernis und Pflaster");  // ↳ Protokolliert den bestandenen Abschnitt der Spielprobe.
    }  // ↳ Ende von RadiusChecks
    IEnumerable<int> LocationChecks(){  // ↳ Prüft Eingabegeräte, Winkel, Kosten, erneutes Laden und Verschieben im Spiel.
        LoadWorld(Valley.Create(263));V.F.Money=500;  // ↳ Öffnet den Testhof mit seinem tatsächlichen Spielstand.
        World.Focus(new(0,0,2),23);World.Pitch=1.15f;World.Yaw=0;World.Camera(V,0,true);yield return 0;  // ↳ Richtet die Kamera für den Mauszug auf die freie Wiese.
        Hit("Bauen");yield return 0;Hit("Hofstand");yield return 0;Hit("Frei");yield return 0;  // ↳ Wählt „Bauen“ und lässt die Ansicht aktualisieren.
        void Click(float x,float z,bool ctrl=false){  // ↳ Deklariert void Click
            var p=World.Eye.UnprojectPosition(World.OnGround(new(x,0,z)));  // ↳ Ermittelt p für Click.
            Must(!Ui.Covered(p),"Präziser Baupunkt außerhalb der Fenster");  // ↳ Prüft „Präziser Baupunkt außerhalb der Fenster“.
            QaInput=true;  // ↳ Setzt QaInput auf true;
            try{  // ↳ Beginnt einen Abschnitt mit Fehlerbehandlung.
                foreach(bool down in new[]{true,false})  // ↳ Steuert die Schleife mit bool down in new[]{true,false})
                    _Input(new InputEventMouseButton{Position=p,ButtonIndex=MouseButton.Left,CtrlPressed=ctrl,Pressed=down});  // ↳ Ruft _Input auf.
            }finally{QaInput=false;}  // ↳ Ergänzt Click um }finally{QaInput=false;}
        }  // ↳ Ende von Click
        Click(-.07f,2.26f);yield return 0;  // ↳ Ruft Click auf.
        Site Current()=>Proposed(Anchor!.Value);  // ↳ Ergänzt Current um Site…
        Must(Anchor!=null&&FreeLocation&&Math.Abs(Current().X+.07)<.011&&Math.Abs(Current().Z-2.26)<.011,"Mauspunkt auch westlich der Nullachse");  // ↳ Prüft „Mauspunkt auch westlich der Nullachse“.
        Ui.Widget<SpinBox>("centre.x.number").Value=-1;yield return 0;  // ↳ Ergänzt Current um Ui.Widget<SpinBox>("centre.x.number"…
        Ui.Widget<SpinBox>("centre.z.number").Value=223;yield return 0;  // ↳ Ergänzt Current um Ui.Widget<SpinBox>("centre.z.number"…
        Must(Math.Abs(Current().X+.01)<1e-8&&Current().Z==2.23,"Genauigkeit beider Zahlenfelder");  // ↳ Prüft „Genauigkeit beider Zahlenfelder“.
        KeyPress(Key.Right,true);yield return 0;  // ↳ Sendet den Tastendruck über die normale Eingabe.
        Must(Current().X==0&&Anchor!.Value.X==0,"Ein Zentimeter über die Zellgrenze");  // ↳ Prüft „Ein Zentimeter über die Zellgrenze“.
        QaInput=true;  // ↳ Setzt QaInput auf true;
        try{_Input(new InputEventKey{Pressed=true,CtrlPressed=true,ShiftPressed=true,Keycode=Key.Left});}  // ↳ Beginnt einen Abschnitt mit Fehlerbehandlung.
        finally{QaInput=false;}  // ↳ Führt die Abschlussarbeiten auch nach einem Fehler aus.
        yield return 0;  // ↳ Gibt den nächsten Wert zurück und hält den Durchlauf offen.
        Must(Math.Abs(Current().X+.1)<1e-8&&Anchor!.Value.X==-1,"Zehn Zentimeter über die Nullachse");  // ↳ Prüft „Zehn Zentimeter über die Nullachse“.
        var centre=WorldView.Locate(Current());  // ↳ Ermittelt centre für Current.
        foreach(int degrees in new[]{89,90,91,180,270,359,0,37}){  // ↳ Steuert die Schleife mit int degrees in new[]{89,90,91,180,270,359,0,37})
            Ui.Widget<HSlider>("bearing").Value=degrees;yield return 0;  // ↳ Ergänzt Current um Ui.Widget<HSlider>("bearing").Value=…
            var at=Current();  // ↳ Ermittelt at für Current.
            Must(at.Degrees==degrees&&WorldView.Locate(at)==centre&&at.Has(at.At)&&!at.Has(at.Door)&&TurnHandle()!=null,  // ↳ Prüft den Zustand der Spielwelt.
                "Feste Mitte, erreichbarer Drehgriff und freie Tür bei "+degrees+"°");  // ↳ Ergänzt Current um "Feste Mitte, erreichbarer…
        }  // ↳ Ende von Current
        var plan=Current();  // ↳ Ermittelt plan für Current.
        KeyPress(Key.F1);yield return 0;  // ↳ Sendet den Tastendruck über die normale Eingabe.
        Must(Ui.GuideTopic=="stand"&&Ui.ToolHelp("stand").Steps.Contains("1 cm"),"F1 erklärt die Feineinstellung");  // ↳ Prüft „F1 erklärt die Feineinstellung“.
        KeyPress(Key.Escape);yield return 0;  // ↳ Sendet den Tastendruck über die normale Eingabe.
        Must(plan==Current(),"Hilfe lässt die genaue Lage unverändert");  // ↳ Prüft „Hilfe lässt die genaue Lage unverändert“.
        GD.Print("OK WERKZEUGHILFE · F1 bei Mähpinsel, Kreisweg und freier Platzierung mit Rückkehr zum Entwurf");  // ↳ Protokolliert den bestandenen Abschnitt der Spielprobe.
        Must(SiteCheck(plan).Ok&&Approach!=null,"Zugang zum schräg platzierten Stand · "+SiteCheck(plan).Message);  // ↳ Prüft „Zugang zum schräg platzierten Stand · “.
        Must(!(plan with{Pivot=new(100,0)}).ValidBays&&!(plan with{Kind="path",Skew=0}).ValidBays,  // ↳ Prüft „path“.
            "Keine ungültigen Maße oder Zentimeter für Wege");  // ↳ Ergänzt Current um "Keine ungültigen Maße oder…
        Hit("Vormerken");yield return 0;  // ↳ Wählt „Vormerken“ und lässt die Ansicht aktualisieren.
        Must(V.Phase(0)?.Pivot==plan.Pivot&&V.F.Money==500,"Unbezahlte genaue Vorlage");  // ↳ Prüft „Unbezahlte genaue Vorlage“.
        Hit("Platzieren");yield return 0;  // ↳ Wählt „Platzieren“ und lässt die Ansicht aktualisieren.
        var placed=V.At(plan.At)!;  // ↳ Ermittelt placed für Current.
        Must(placed.Pivot==plan.Pivot&&placed.Degrees==37&&V.F.Money==432&&  // ↳ Prüft den Zustand der Spielwelt.
            !V.BuildSite(plan).Ok&&V.F.Money==432,"Einmalige Zahlung trotz Überschneidung");  // ↳ Ergänzt Current um !V.BuildSite(plan).Ok&&V.F.Money==43…
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;  // ↳ Öffnet den Testhof mit seinem tatsächlichen Spielstand.
        Must(V.By(placed.Id)==placed&&V.Phase(0)?.Pivot==placed.Pivot,"Stand und Vorlage nach Laden");  // ↳ Prüft „Stand und Vorlage nach Laden“.
        BeginMove(placed);yield return 0;  // ↳ Ruft BeginMove auf.
        Must(WorldView.Locate(Current())==centre&&Current().Degrees==37,"Versetzen beginnt am gespeicherten Drehpunkt");  // ↳ Prüft „Versetzen beginnt am gespeicherten Drehpunkt“.
        Nudge(13,-6);yield return 0;  // ↳ Ruft Nudge auf.
        var next=Current();  // ↳ Ermittelt next für Current.
        Must(next.Pivot==new FinePoint(3,17)&&SiteCheck(next).Ok,"Stand knapp über die Zellgrenze versetzen");  // ↳ Prüft „Stand knapp über die Zellgrenze versetzen“.
        Hit("Platzieren");yield return 0;  // ↳ Wählt „Platzieren“ und lässt die Ansicht aktualisieren.
        Must(V.By(placed.Id)!.Pivot==next.Pivot&&V.F.Money==432,"Verschieben behält Identität und Kasse");  // ↳ Prüft „Verschieben behält Identität und Kasse“.
        Hit("Bauen");yield return 0;Hit("Phase öffnen");yield return 0;  // ↳ Wählt „Bauen“ und lässt die Ansicht aktualisieren.
        Must(WorldView.Locate(Current())==centre&&!SiteCheck(Current()).Ok,"Vorlage bleibt unabhängig und meldet das belegte Ziel");  // ↳ Prüft „Vorlage bleibt unabhängig und meldet das belegte Ziel“.
        Hit("Raster");yield return 0;  // ↳ Wählt „Raster“ und lässt die Ansicht aktualisieren.
        Must(!FreeLocation&&Current().Pivot==null,"Zurück ins Bauraster");  // ↳ Prüft „Zurück ins Bauraster“.
        Click(2.12f,2.34f,true);yield return 0;  // ↳ Ruft Click auf.
        Must(FreeLocation&&Math.Abs(Current().X-2.12)<.011,"Strg und Klick aktiviert die freie Mitte");  // ↳ Prüft „Strg und Klick aktiviert die freie Mitte“.
        GD.Print("OK FEINBAU · Mauspunkt, Zentimeter, Zellwechsel, acht Winkel, Eingang, Vorschau, Preis, Sperre, Vorlage, Laden und Versetzen");  // ↳ Protokolliert den bestandenen Abschnitt der Spielprobe.
    }  // ↳ Ende von Current
    IEnumerable<int> SketchChecks()  // ↳ Definiert SketchChecks mit Rückgabetyp IEnumerable<int>
    {  // ↳ Beginn von SketchChecks
        LoadWorld(Valley.Create(263));  // ↳ Ruft LoadWorld mit Valley.Create(263) auf
        World.Focus(new(0,0,2),26);World.Pitch=1.15f;World.Yaw=0;  // ↳ Ruft World.Focus auf
        yield return 0;yield return 0;  // ↳ Gibt 0 als nächsten Wert aus
        decimal cash=V.F.Money;  // ↳ Initialisiert cash mit V.F.Money
        Hit("Bauen");yield return 0;Hit("Kiesweg");yield return 0;  // ↳ Löst „Bauen“ im Test aus
        Hit("Gerade");yield return 0;Hit("Raster");yield return 0;  // ↳ Prüft die bestehende Bauphase mit ganzen Meterfeldern.
        Ui.Widget<HSlider>("path").Value=5;yield return 0;Plot(-5,2,10,0);yield return 0;  // ↳ Setzt Ui.Widget<HSlider>("path")… auf 5
        Must(!RoadOK&&RoadHint.Contains("fehlen")&&!Ui.Named("Strecke bauen"),"Entwurf über Budget");  // ↳ Prüft „Entwurf über Budget“
        Hit("Vormerken");yield return 0;yield return 0;Shot("phases");  // ↳ Löst „Vormerken“ im Test aus
        Must(V.PhaseCount==1&&V.F.Money==cash&&V.At(new(0,2))==null,"Geplant, kein Bau");  // ↳ Prüft „Geplant, kein Bau“
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;  // ↳ Ruft LoadWorld auf
        World.Focus(new(0,0,2),26);World.Pitch=1.15f;World.Yaw=0;  // ↳ Ruft World.Focus auf
        Hit("Bauen");yield return 0;Hit("Phase öffnen");yield return 0;  // ↳ Löst „Bauen“ im Test aus
        Must(PathWidth==5&&!RoadOK&&Draft!=null,"Kostenprognose nach Laden");  // ↳ Prüft „Kostenprognose nach Laden“
        Ui.Widget<HSlider>("path").Value=1;yield return 0;  // ↳ Setzt Ui.Widget<HSlider>("path")… auf 1
        Hit("Vorlage versetzen");yield return 0;Plot(-5,1);yield return 0;  // ↳ Löst „Vorlage versetzen“ im Test aus
        Must(RoadOK&&RoadPreview.Count==11&&V.Phase(0)!.Points[0].Z==2,"Kopie bleibt getrennt");  // ↳ Prüft „Kopie bleibt getrennt“
        Hit("Strecke bauen");yield return 0;  // ↳ Löst „Strecke bauen“ im Test aus
        Must(V.F.Money==cash-11&&V.At(new(0,1))?.Kind=="path","Späterer Bau");  // ↳ Prüft „Späterer Bau“
        Hit("Bau zurücknehmen");yield return 0;  // ↳ Löst „Bau zurücknehmen“ im Test aus
        Hit("Phase löschen");yield return 0;Hit("Phase löschen");yield return 0;  // ↳ Löst „Phase löschen“ im Test aus
        Must(V.PhaseCount==0&&V.F.Money==cash,"Entwurf gelöscht");  // ↳ Prüft „Entwurf gelöscht“
        World.Focus(new(0,0,2),26);World.Pitch=1.15f;World.Yaw=0;yield return 0;  // ↳ Ruft World.Focus auf
        GD.Print("OK Blaupausen · zu teuer, vorgemerkt, geladen, angepasst, verschoben, gebaut, zurückgenommen und gelöscht");  // ↳ Gibt "OK Blaupausen · zu teuer,… aus
        Hit("Kurve");yield return 0;  // ↳ Öffnet die Kurve nach der Rastervorlage.
        if(PrecisePath){Hit("Raster");yield return 0;}  // ↳ Die folgende Vergleichsrechnung verlangt ausdrücklich ganze Meterfelder.
        Plot(-5,1,10,0);  // ↳ Setzt die beiden Enden des bisherigen Rasterbogens.
        Must(Chord!=null&&cash==V.F.Money,"Kein Kauf vor Bestätigung");  // ↳ Prüft „Kein Kauf vor Bestätigung“
        Hover=new(0,6);PreviewStroke(Hover);  // ↳ Setzt Hover auf eine neue Instanz mit (0,6)
        var path=RoadPreview.ToArray();  // ↳ Initialisiert path mit ein Array aus RoadPreview
        Must(RoadOK&&path.Any(c=>c.Z>2),"Bogen in der Vorschau");  // ↳ Prüft „Bogen in der Vorschau“
        yield return 0;yield return 0;Shot("bend");Plot(0,6);yield return 0;Hit("Strecke bauen");yield return 0;  // ↳ Gibt 0 als nächsten Wert aus
        Must(Chord==null&&V.F.Money==cash-path.Length&&path.All(c=>V.At(c)?.Kind=="path"),"Gekaufter Weg entspricht der Vorschau");  // ↳ Prüft „Gekaufter Weg entspricht der Vorschau“
        Hit("Bau zurücknehmen");yield return 0;  // ↳ Löst „Bau zurücknehmen“ im Test aus
        Must(V.F.Money==cash&&path.All(c=>V.At(c)==null),"Preis und Fläche wieder frei");  // ↳ Prüft „Preis und Fläche wieder frei“
        Hit("Gerade");yield return 0;Ui.Widget<HSlider>("path").Value=2;yield return 0;Plot(-4,1,7,0);yield return 0;Hit("Strecke bauen");yield return 0;  // ↳ Löst „Gerade“ im Test aus
        Must(V.F.Money==cash-18&&V.At(new(4,2))?.Kind=="path","Breite und Enden");  // ↳ Prüft „Breite und Enden“
        Hit("Bau zurücknehmen");yield return 0;  // ↳ Löst „Bau zurücknehmen“ im Test aus
        Hit("Holzzaun");yield return 0;Hit("Freihand");yield return 0;  // ↳ Löst „Holzzaun“ im Test aus
        SketchInput(new(-4,1),new(-2,3),new(2,3),new(4,1));yield return 0;Hit("Strecke bauen");yield return 0;  // ↳ Ruft SketchInput auf
        Must(V.At(new(0,3))?.Kind=="fence"&&V.At(new(0,1))==null&&V.F.Money==cash-18,"Gezeichneter Zaun");  // ↳ Prüft „Gezeichneter Zaun“
        Hit("Bau zurücknehmen");yield return 0;  // ↳ Löst „Bau zurücknehmen“ im Test aus
        Hit("Beete");yield return 0;Hit("Beetgruppe");yield return 0;  // ↳ Öffnet die Formen für Gruppen aus einzelnen Vier-Quadratmeter-Beeten.
        Hit("Umriss");yield return 0;Hit("Metergenau");yield return 0;  // ↳ Zieht den Gruppenrand mit frei wählbarem Meteranfang.
        SketchInput(new(-5,-1),new(1,-1),new(1,1),new(-1,1),new(-1,5),new(-5,5));yield return 0;Hit("Beete anlegen");  // ↳ Ruft SketchInput auf
        Must(V.Player.Jobs.Count==14&&V.F.Tiles.Count==0,"L-förmige Auftragsliste");  // ↳ Prüft „L-förmige Auftragsliste“
        Drain();yield return 0;  // ↳ Ruft Drain auf
        Must(V.F.Tiles.Count==14&&V.At(new(-3,3))?.Kind=="bed"&&V.At(new(1,3))==null&&V.F.Money==cash,"Ausgeführte Handarbeit");  // ↳ Prüft „Ausgeführte Handarbeit“
        Open("");World.Focus(new(-1,0,2),15);World.Pitch=.74f;World.Yaw=.34f;  // ↳ Ruft Open mit "" auf
        yield return 0;yield return 0;Shot("angle");  // ↳ Gibt 0 als nächsten Wert aus
        GD.Print("OK PLANUNG · 3 Zeichenmodi · Vorschau entspricht Kauf · Rücknahme · Zaun · 14 Beete über Eck");  // ↳ Gibt "OK PLANUNG · 3 Zeichenmodi ·… aus
        foreach(int frame in PointChecks())yield return frame;  // ↳ Verarbeitet jedes frame aus PointChecks()
        foreach(int frame in BearingChecks())yield return frame;  // ↳ Verarbeitet jedes frame aus BearingChecks()
    }  // ↳ Ende von SketchChecks
    IEnumerable<int> PointChecks(){  // ↳ Definiert PointChecks mit Rückgabetyp IEnumerable<int>
        LoadWorld(Valley.Create(263));  // ↳ Ruft LoadWorld mit Valley.Create(263) auf
        World.Focus(new(0,0,2),26);World.Pitch=1.15f;World.Yaw=0;  // ↳ Ruft World.Focus auf
        yield return 0;yield return 0;  // ↳ Gibt 0 als nächsten Wert aus
        decimal cash=V.F.Money;  // ↳ Initialisiert cash mit V.F.Money
        Vector2 At(int x,int z){  // ↳ Definiert die lokale Funktion At
            Vector2 p=PointScreen(new(x,z))!.Value;  // ↳ Initialisiert p mit PointScreen(new(x,z))!.Value
            Must(!Ui.Covered(p),"Ecke verdeckt "+p);  // ↳ Prüft !Ui.Covered(p)
            return p;  // ↳ Liefert p
        }  // ↳ Ende von At
        void Add(int x,int z){var p=At(x,z);MouseAt(p);MouseAt(p,false);}  // ↳ Definiert die lokale Funktion Add
        Hit("Beete");yield return 0;Hit("Beetgruppe");yield return 0;  // ↳ Wählt die Gruppenwerkzeuge vor dem Bearbeiten der Ecken.
        Hit("Punkte");yield return 0;Hit("Metergenau");yield return 0;  // ↳ Aktiviert die Gruppenform mit einzeln bearbeitbaren Eckpunkten.
        Add(-4,0);Add(2,0);yield return 0;  // ↳ Ruft Add auf
        KeyPress(Key.Enter);  // ↳ Ruft KeyPress mit Key.Enter auf
        Must(!V.Busy&&BedPreview==null&&!Ui.Named("Vormerken"),"Offene Kontur ohne Wirkung");  // ↳ Prüft „Offene Kontur ohne Wirkung“
        Add(2,4);Add(-4,4);yield return 0;  // ↳ Ruft Add auf
        Must(BedPreview?.Ready.Count==6&&Draft?.Count==4&&V.F.Money==cash,"Vier Ecken und sechs Beete");  // ↳ Prüft „Vier Ecken und sechs Beete“
        var mid=Handles(true).First(h=>h.Index==1).Screen;  // ↳ Initialisiert mid mit Handles(true).First(h=>h.Index==1).Screen
        MouseAt(mid);MouseAt(mid,false);yield return 0;  // ↳ Ruft MouseAt mit mid auf
        Must(Draft!.Count==5&&BedPreview?.Ready.Count==6,"Geteilte Kante");  // ↳ Prüft „Geteilte Kante“
        Hit("Punkt löschen");yield return 0;  // ↳ Löst „Punkt löschen“ im Test aus
        Must(Draft.Count==4,"Griff gelöscht");  // ↳ Prüft „Griff gelöscht“
        MouseAt(At(2,4));QaInput=true;  // ↳ Ruft MouseAt mit At(2,4) auf
        try{_Input(new InputEventMouseMotion{Position=At(0,4),ButtonMask=MouseButtonMask.Left});}  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
        finally{QaInput=false;}  // ↳ Führt die Abschlussarbeiten auch im Fehlerfall aus
        Must(BedPreview?.Ready.Count==4&&!V.Busy,"Vorschau während des Ziehens");  // ↳ Prüft „Vorschau während des Ziehens“
        MouseAt(new Vector2(151,252),false);yield return 0;  // ↳ Ruft MouseAt auf
        Must(Draft[2]==new Cell(2,4),"Loslassen über der Leiste");  // ↳ Prüft „Loslassen über der Leiste“
        MouseAt(At(2,4));MouseAt(At(0,4),false);yield return 0;yield return 0;  // ↳ Ruft MouseAt mit At(2,4) auf
        Must(BedPreview?.Ready.Count==4&&V.Player.Jobs.Count==0,"Kante verschoben");  // ↳ Prüft „Kante verschoben“
        Shot("punktbeet");  // ↳ Ruft Shot mit "punktbeet" auf
        KeyPress(Key.Z,true);yield return 0;  // ↳ Ruft KeyPress auf
        Must(BedPreview?.Ready.Count==6,"Rückgängig");  // ↳ Prüft „Rückgängig“
        KeyPress(Key.Y,true);yield return 0;  // ↳ Ruft KeyPress auf
        Must(BedPreview?.Ready.Count==4,"Wiederholen");  // ↳ Prüft „Wiederholen“
        MouseAt(At(0,4));MouseAt(At(-5,2),false);yield return 0;yield return 0;  // ↳ Ruft MouseAt mit At(0,4) auf
        Must(ShapeError.Contains("kreuzen")&&!Ui.Named("Beete anlegen")&&!Ui.Named("Vormerken"),"Selbstschnitt gesperrt");  // ↳ Prüft „Selbstschnitt gesperrt“
        Shot("punktfehler");  // ↳ Ruft Shot mit "punktfehler" auf
        Hit("Rückgängig");yield return 0;Hit("Vormerken");yield return 0;  // ↳ Löst „Rückgängig“ im Test aus
        Must(V.PhaseCount==1&&V.F.Money==cash&&!V.Busy,"Entwurf unverbindlich");  // ↳ Prüft „Entwurf unverbindlich“
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;  // ↳ Ruft LoadWorld auf
        Hit("Beete");yield return 0;Hit("Phase öffnen");yield return 0;  // ↳ Löst „Beete“ im Test aus
        Must(Nodes&&Draft![2]==new Cell(0,4)&&BedPreview?.Ready.Count==4,"Punkte wieder geöffnet");  // ↳ Prüft „Punkte wieder geöffnet“
        Hit("Beete anlegen");yield return 0;  // ↳ Löst „Beete anlegen“ im Test aus
        Must(V.Player.Jobs.Count==4&&V.F.Tiles.Count==0,"Vier Aufträge, keine Sofortanlage");  // ↳ Prüft „Vier Aufträge, keine Sofortanlage“
        Drain();  // ↳ Ruft Drain auf
        Must(V.F.Tiles.Count==4&&V.F.Money==cash,"Handarbeit abgeschlossen");  // ↳ Prüft „Handarbeit abgeschlossen“
        LoadWorld(Valley.Create(263));  // ↳ Ruft LoadWorld mit Valley.Create(263) auf
        World.Focus(new(0,0,2),26);World.Pitch=1.15f;World.Yaw=0;  // ↳ Ruft World.Focus auf
        yield return 0;yield return 0;  // ↳ Gibt 0 als nächsten Wert aus
        Hit("Bauen");yield return 0;Hit("Kiesweg");yield return 0;Hit("Punkte");yield return 0;  // ↳ Löst „Bauen“ im Test aus
        if(PrecisePath){Hit("Raster");yield return 0;}  // ↳ Belegt weiterhin die Bearbeitung und den Feldpreis des bisherigen Punktwegs.
        Ui.Widget<HSlider>("path").Value=1;yield return 0;  // ↳ Setzt Ui.Widget<HSlider>("path")… auf 1
        Add(-4,1);Add(-2,3);Add(4,3);yield return 0;  // ↳ Ruft Add auf
        Must(RoadOK&&Draft?.Count==3&&V.F.Money==cash,"Offene Weglinie");  // ↳ Prüft „Offene Weglinie“
        var before=RoadPreview.ToArray();  // ↳ Initialisiert before mit ein Array aus RoadPreview
        MouseAt(At(-2,3));MouseAt(At(-2,1),false);yield return 0;yield return 0;  // ↳ Ruft MouseAt mit At(-2,3) auf
        Must(RoadOK&&!RoadPreview.SequenceEqual(before)&&V.F.Money==cash,"Weg ändern");  // ↳ Prüft „Weg ändern“
        Shot("punktweg");  // ↳ Ruft Shot mit "punktweg" auf
        var paid=RoadPreview.ToArray();  // ↳ Initialisiert paid mit ein Array aus RoadPreview
        Hit("Strecke bauen");yield return 0;  // ↳ Löst „Strecke bauen“ im Test aus
        Must(paid.All(c=>V.At(c)?.Kind=="path")&&V.F.Money==cash-paid.Length,"Vorschau gleich Bau");  // ↳ Prüft „Vorschau gleich Bau“
        Hit("Bau zurücknehmen");yield return 0;  // ↳ Löst „Bau zurücknehmen“ im Test aus
        Must(V.F.Money==cash&&paid.All(c=>V.At(c)==null),"Strecke zurückgenommen");  // ↳ Prüft „Strecke zurückgenommen“
        Hit("Holzzaun");yield return 0;Hit("Punkte");yield return 0;  // ↳ Löst „Holzzaun“ im Test aus
        Add(-4,1);Add(-4,3);Add(1,3);yield return 0;  // ↳ Ruft Add auf
        Must(RoadOK&&RoadPreview.Count==8&&V.F.Money==cash,"Zaunverlauf mit Ecke");  // ↳ Prüft „Zaunverlauf mit Ecke“
        KeyPress(Key.Delete);yield return 0;  // ↳ Ruft KeyPress mit Key.Delete auf
        Must(RoadPreview.Count==3,"Endpunkt entfernen");  // ↳ Prüft „Endpunkt entfernen“
        Hit("Rückgängig");yield return 0;  // ↳ Löst „Rückgängig“ im Test aus
        Hit("Strecke bauen");yield return 0;  // ↳ Löst „Strecke bauen“ im Test aus
        Must(V.F.Money==cash-16&&V.At(new(-4,2))?.Kind=="fence"&&V.At(new(0,3))?.Kind=="fence","Zaun nach Punkten abgerechnet");  // ↳ Prüft „Zaun nach Punkten abgerechnet“
        Hit("Bau zurücknehmen");yield return 0;  // ↳ Löst „Bau zurücknehmen“ im Test aus
        Must(V.F.Money==cash&&V.At(new(-4,2))==null,"Zaun erstattet");  // ↳ Prüft „Zaun erstattet“
        Open("");yield return 0;  // ↳ Ruft Open mit "" auf
        GD.Print("OK Eckpunkte · Einfügen, Ziehen, UI-Abbruch, Löschen, Strg+Z/Y, Selbstschnitt, Vorlage, vier Handaufträge sowie Weg und Zaun mit Erstattung");  // ↳ Gibt "OK Eckpunkte · Einfügen, Ziehen… aus
    }  // ↳ Ende von PointChecks
}  // ↳ Ende von Main

public partial class Landscape  // ↳ Maskenvergleich für den nativen Spieltest.
{  // ↳ Beginn der Wiesenprobe.
    internal bool GrassEdgeMatches(BedOutline? form){  // ↳ Vergleicht die Scanlinien mit der unabhängigen Punktprüfung am sichtbaren Beetrand.
        if(form==null)return cuts.Count==0&&cutRect==default&&ContinuousSod();  // ↳ Nach Abriss sind alle freien Wiesenmeter wieder verfügbar.
        if(cuts.Count!=1||cuts[0]!=form||grassCut==null||form.Cells.Any(c=>!GrassSpace(mask,Index(c.X,c.Z))))return false;  // ↳ Auch jede angeschnittene Zelle braucht die echte Grasgeometrie.
        var pixels=CutPixels(cuts,out int w,out int h,out var rect);  // ↳ Der gleiche Datenweg wie vor dem Hochladen in den Shader.
        if(rect!=cutRect||w!=grassCut.GetWidth()||h!=grassCut.GetHeight())return false;  // ↳ Prüft die Texturgrenzen bei erneutem Laden.
        int free=0,soil=0;  // ↳ Beide Seiten müssen vorkommen.
        for(int z=2;z<h;z+=5)for(int x=2;x<w;x+=5){  // ↳ Ein unabhängiger Messpunkt alle fünf Zentimeter.
            float u=rect.X+(x+.5f)/(w*rect.Z),v=rect.Y+(z+.5f)/(h*rect.W);  // ↳ Position des Texelzentrums in der Welt.
            if(form.DistanceToRim(u,v)<.0001f)continue;  // ↳ Gleichstand direkt auf der Kante unterliegt der halboffenen Rasterkonvention.
            if(form.Contains(u,v)){if(pixels[z*w+x]!=255)return false;soil++;}  // ↳ Auf der Erde darf kein Halm durchscheinen.
            else{if(pixels[z*w+x]!=0)return false;free++;}  // ↳ Die freien Streifen gehören der Wiese.
        }  // ↳ Ende des Punktvergleichs.
        int previous=density;  // ↳ Keine Grafikeinstellung des Spielers verändern.
        try{for(int level=0;level<4;level++){Density(level);if(!ContinuousSod())return false;}}  // ↳ Die sichtbaren Instanzlisten bleiben auf allen vier Stufen vollständig.
        finally{Density(previous);}  // ↳ Ursprüngliche Dichte zurückholen.
        return free>0&&soil>0;  // ↳ Leere Stichproben erkennen.
    }  // ↳ Ende der Maskenprobe.
}  // ↳ Ende der Wiesenprüfung.
