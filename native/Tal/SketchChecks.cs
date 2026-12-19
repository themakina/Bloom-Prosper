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
    IEnumerable<int> PaintChecks()  // ↳ Prüft die freien Striche vom Menü bis zum geladenen Hof.
    {  // ↳ Beginn von PaintChecks
        LoadWorld(Valley.Create(263));  // ↳ Öffnet den Testhof mit seinem tatsächlichen Spielstand.
        World.Focus(new(2,0,1),20);World.Pitch=.87f;World.Yaw=0;World.Camera(V,0,true);yield return 0;  // ↳ Richtet die Kamera für den Mauszug auf die freie Wiese.
        Hit("Beete");yield return 0;  // ↳ Wählt „Beete“ und lässt die Ansicht aktualisieren.
        SketchInput(new(0,0),new(4,0),new(4,3));yield return 0;  // ↳ Führt den Mauszug über die Weltansicht aus.
        Cell[] elbow=[new(0,0),new(1,0),new(2,0),new(3,0),new(4,0),new(4,1),new(4,2),new(4,3)];  // ↳ Erwartet genau acht Wiesenmeter entlang des L.
        Must(Brush&&Draft!=null&&Draft.ToHashSet().SetEquals(elbow)&&!V.Busy,"Der Einstieg zeichnet genau das L, die Mitte bleibt frei");  // ↳ Prüft „Der Einstieg zeichnet genau das L, die Mitte bleibt frei“.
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
        Must(PaintBed&&Draft!.ToHashSet().SetEquals(drawn),"Maske als Vorlage geladen");  // ↳ Prüft „Maske als Vorlage geladen“.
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
        Plot(2,2);yield return 0;  // ↳ Führt den Mauszug über die Weltansicht aus.
        Must(Draft!=null&&Draft.ToHashSet().SetEquals(circle)&&!V.Busy,"Vorschau der runden Mähfläche");  // ↳ Prüft „Vorschau der runden Mähfläche“.
        Hit("Pinsel kleiner");yield return 0;Hit("Pinsel kleiner");yield return 0;  // ↳ Wählt „Pinsel kleiner“ und lässt die Ansicht aktualisieren.
        Hit("Radierer");yield return 0;Plot(2,2);yield return 0;  // ↳ Wählt „Radierer“ und lässt die Ansicht aktualisieren.
        var spared=V.FloraAt(new(2,2));  // ↳ Ermittelt spared für PaintChecks.
        Hit("Jetzt mähen");yield return 0;  // ↳ Wählt „Jetzt mähen“ und lässt die Ansicht aktualisieren.
        Must(V.Player.Jobs.SelectMany(Valley.MowingSquares).ToHashSet().SetEquals(circle.Except([new Cell(2,2)])),"Mähauftrag mit freiem Zentrum");  // ↳ Prüft „Mähauftrag mit freiem Zentrum“.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));Drain();yield return 0;  // ↳ Öffnet den Testhof mit seinem tatsächlichen Spielstand.
        Must(V.FloraAt(new(2,2))==spared&&V.FloraAt(new(0,0)).Height>23&&V.FloraAt(new(2,0)).Height==23,"Nur der gezeichnete Ring wurde gekürzt");  // ↳ Prüft „Nur der gezeichnete Ring wurde gekürzt“.
        LoadWorld(Valley.Create(263));yield return 0;  // ↳ Öffnet den Testhof mit seinem tatsächlichen Spielstand.
        Must(V.Order("hoe",new(0,0)).Ok,"Beet neben der Wiese");Drain();yield return 0;  // ↳ Prüft „Beet neben der Wiese“.
        World.Focus(new(2,0,1),20);World.Pitch=.87f;World.Yaw=0;World.Camera(V,0,true);yield return 0;  // ↳ Richtet die Kamera für den Mauszug auf die freie Wiese.
        Hit("Mehr");yield return 0;Hit("Rasen mähen");yield return 0;Hit("Blühsaum");yield return 0;  // ↳ Wählt „Mehr“ und lässt die Ansicht aktualisieren.
        Plot(2,1,2,0);yield return 0;  // ↳ Führt den Mauszug über die Weltansicht aus.
        Must(Spared.SequenceEqual([new Cell(2,1)])&&RoadPreview.Count==2&&!V.Busy,"Goldener Rand und zwei Meter freie Wiese");  // ↳ Prüft „Goldener Rand und zwei Meter freie Wiese“.
        Hit("Mähstrich zurück");yield return 0;Must(Draft==null,"Mähstrich vollständig rückgängig");  // ↳ Wählt „Mähstrich zurück“ und lässt die Ansicht aktualisieren.
        Hit("Mähstrich wiederholen");yield return 0;Hit("Jetzt mähen");Drain();yield return 0;  // ↳ Wählt „Mähstrich wiederholen“ und lässt die Ansicht aktualisieren.
        Must(V.FloraAt(new(2,1)).Flowers>46&&V.FloraAt(new(3,1)).Flowers==9,"Blühsaum bleibt am Beet erhalten");  // ↳ Prüft „Blühsaum bleibt am Beet erhalten“.
        GD.Print("OK BLÜHSAUM · Mähspur zurücknehmen, wiederholen und nur außerhalb des Beetrands schneiden");  // ↳ Protokolliert den bestandenen Abschnitt der Spielprobe.
        foreach(var frame in FreeBuildChecks())yield return frame;  // ↳ Bedient die freien Baukanten und die versetzten Wegenden im Gesamtdurchlauf.
        foreach(var frame in RadiusChecks())yield return frame;  // ↳ Steuert die Schleife mit var frame in RadiusChecks())yield return frame;
        foreach(var frame in LocationChecks())yield return frame;  // ↳ Steuert die Schleife mit var frame in LocationChecks())yield return…
        GD.Print("OK RUNDPINSEL · 13 m² Vorschau, 1 m² ausradiert, 12 m² nach Laden gemäht, Gras in der Mitte erhalten");  // ↳ Protokolliert den bestandenen Abschnitt der Spielprobe.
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
        Hit("Kurve");yield return 0;Plot(-5,1,10,0);  // ↳ Löst „Kurve“ im Test aus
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
        Hit("Beete");yield return 0;Hit("Umriss");yield return 0;Hit("Metergenau");yield return 0;  // ↳ Löst „Beete“ im Test aus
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
        Hit("Beete");yield return 0;Hit("Punkte");yield return 0;Hit("Metergenau");yield return 0;  // ↳ Löst „Beete“ im Test aus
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
