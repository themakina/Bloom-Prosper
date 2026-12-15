using Godot;
namespace Tal;

public partial class Main
{
    void SketchInput(params Cell[] cells)
    {
        QaInput=true;
        try{
            Vector2 Screen(Cell c){
                var p=World.Eye.UnprojectPosition(World.OnGround(WorldView.Grid(c) with{Y=0}));
                Must(!Ui.Covered(p),"Zeichenposition verdeckt "+p);
                return p;
            }
            _Input(new InputEventMouseButton{Position=Screen(cells[0]),ButtonIndex=MouseButton.Left,Pressed=true});
            foreach(var c in cells.Skip(1))
                _Input(new InputEventMouseMotion{Position=Screen(c),ButtonMask=MouseButtonMask.Left});
            _Input(new InputEventMouseButton{Position=Screen(cells[^1]),ButtonIndex=MouseButton.Left,Pressed=false});
        }finally{QaInput=false;}
    }
    IEnumerable<int> SketchChecks()
    {
        LoadWorld(Valley.Create(263));
        World.Focus(new(0,0,2),26);World.Pitch=1.15f;World.Yaw=0;
        yield return 0;yield return 0;
        decimal cash=V.F.Money;
        Hit("Bauen");yield return 0;Hit("Kiesweg");yield return 0;
        Hit("Gerade");yield return 0;
        Ui.Widget<HSlider>("path").Value=5;yield return 0;Plot(-5,2,10,0);yield return 0;
        Must(!RoadOK&&RoadHint.Contains("fehlen")&&!Ui.Named("Strecke bauen"),"Entwurf über Budget");
        Hit("Vormerken");yield return 0;yield return 0;Shot("phases");
        Must(V.PhaseCount==1&&V.F.Money==cash&&V.At(new(0,2))==null,"Geplant, kein Bau");
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;
        World.Focus(new(0,0,2),26);World.Pitch=1.15f;World.Yaw=0;
        Hit("Bauen");yield return 0;Hit("Phase öffnen");yield return 0;
        Must(PathWidth==5&&!RoadOK&&Draft!=null,"Kostenprognose nach Laden");
        Ui.Widget<HSlider>("path").Value=1;yield return 0;
        Hit("Vorlage versetzen");yield return 0;Plot(-5,1);yield return 0;
        Must(RoadOK&&RoadPreview.Count==11&&V.Phase(0)!.Points[0].Z==2,"Kopie bleibt getrennt");
        Hit("Strecke bauen");yield return 0;
        Must(V.F.Money==cash-11&&V.At(new(0,1))?.Kind=="path","Späterer Bau");
        Hit("Bau zurücknehmen");yield return 0;
        Hit("Phase löschen");yield return 0;Hit("Phase löschen");yield return 0;
        Must(V.PhaseCount==0&&V.F.Money==cash,"Entwurf gelöscht");
        World.Focus(new(0,0,2),26);World.Pitch=1.15f;World.Yaw=0;yield return 0;
        GD.Print("OK Blaupausen · zu teuer, vorgemerkt, geladen, angepasst, verschoben, gebaut, zurückgenommen und gelöscht");
        Hit("Kurve");yield return 0;Plot(-5,1,10,0);
        Must(Chord!=null&&cash==V.F.Money,"Kein Kauf vor Bestätigung");
        Hover=new(0,6);PreviewStroke(Hover);
        var path=RoadPreview.ToArray();
        Must(RoadOK&&path.Any(c=>c.Z>2),"Bogen in der Vorschau");
        yield return 0;yield return 0;Shot("bend");Plot(0,6);yield return 0;Hit("Strecke bauen");yield return 0;
        Must(Chord==null&&V.F.Money==cash-path.Length&&path.All(c=>V.At(c)?.Kind=="path"),"Gekaufter Weg entspricht der Vorschau");
        Hit("Bau zurücknehmen");yield return 0;
        Must(V.F.Money==cash&&path.All(c=>V.At(c)==null),"Preis und Fläche wieder frei");
        Hit("Gerade");yield return 0;Ui.Widget<HSlider>("path").Value=2;yield return 0;Plot(-4,1,7,0);yield return 0;Hit("Strecke bauen");yield return 0;
        Must(V.F.Money==cash-18&&V.At(new(4,2))?.Kind=="path","Breite und Enden");
        Hit("Bau zurücknehmen");yield return 0;
        Hit("Holzzaun");yield return 0;Hit("Freihand");yield return 0;
        SketchInput(new(-4,1),new(-2,3),new(2,3),new(4,1));yield return 0;Hit("Strecke bauen");yield return 0;
        Must(V.At(new(0,3))?.Kind=="fence"&&V.At(new(0,1))==null&&V.F.Money==cash-18,"Gezeichneter Zaun");
        Hit("Bau zurücknehmen");yield return 0;
        Hit("Beete");yield return 0;Hit("Umriss");yield return 0;Hit("Metergenau");yield return 0;
        SketchInput(new(-5,-1),new(1,-1),new(1,1),new(-1,1),new(-1,5),new(-5,5));yield return 0;Hit("Beete anlegen");
        Must(V.Player.Jobs.Count==14&&V.F.Tiles.Count==0,"L-förmige Auftragsliste");
        Drain();yield return 0;
        Must(V.F.Tiles.Count==14&&V.At(new(-3,3))?.Kind=="bed"&&V.At(new(1,3))==null&&V.F.Money==cash,"Ausgeführte Handarbeit");
        Open("");World.Focus(new(-1,0,2),15);World.Pitch=.74f;World.Yaw=.34f;
        yield return 0;yield return 0;Shot("angle");
        GD.Print("OK PLANUNG · 3 Zeichenmodi · Vorschau entspricht Kauf · Rücknahme · Zaun · 14 Beete über Eck");
        foreach(int frame in PointChecks())yield return frame;
        foreach(int frame in BearingChecks())yield return frame;
    }
    IEnumerable<int> PointChecks(){
        LoadWorld(Valley.Create(263));
        World.Focus(new(0,0,2),26);World.Pitch=1.15f;World.Yaw=0;
        yield return 0;yield return 0;
        decimal cash=V.F.Money;
        Vector2 At(int x,int z){
            Vector2 p=PointScreen(new(x,z))!.Value;
            Must(!Ui.Covered(p),"Ecke verdeckt "+p);
            return p;
        }
        void Add(int x,int z){var p=At(x,z);MouseAt(p);MouseAt(p,false);}
        Hit("Beete");yield return 0;Hit("Punkte");yield return 0;Hit("Metergenau");yield return 0;
        Add(-4,0);Add(2,0);yield return 0;
        KeyPress(Key.Enter);
        Must(!V.Busy&&BedPreview==null&&!Ui.Named("Vormerken"),"Offene Kontur ohne Wirkung");
        Add(2,4);Add(-4,4);yield return 0;
        Must(BedPreview?.Ready.Count==6&&Draft?.Count==4&&V.F.Money==cash,"Vier Ecken und sechs Beete");
        var mid=Handles(true).First(h=>h.Index==1).Screen;
        MouseAt(mid);MouseAt(mid,false);yield return 0;
        Must(Draft!.Count==5&&BedPreview?.Ready.Count==6,"Geteilte Kante");
        Hit("Punkt löschen");yield return 0;
        Must(Draft.Count==4,"Griff gelöscht");
        MouseAt(At(2,4));QaInput=true;
        try{_Input(new InputEventMouseMotion{Position=At(0,4),ButtonMask=MouseButtonMask.Left});}
        finally{QaInput=false;}
        Must(BedPreview?.Ready.Count==4&&!V.Busy,"Vorschau während des Ziehens");
        MouseAt(new Vector2(151,252),false);yield return 0;
        Must(Draft[2]==new Cell(2,4),"Loslassen über der Leiste");
        MouseAt(At(2,4));MouseAt(At(0,4),false);yield return 0;yield return 0;
        Must(BedPreview?.Ready.Count==4&&V.Player.Jobs.Count==0,"Kante verschoben");
        Shot("punktbeet");
        KeyPress(Key.Z,true);yield return 0;
        Must(BedPreview?.Ready.Count==6,"Rückgängig");
        KeyPress(Key.Y,true);yield return 0;
        Must(BedPreview?.Ready.Count==4,"Wiederholen");
        MouseAt(At(0,4));MouseAt(At(-5,2),false);yield return 0;yield return 0;
        Must(ShapeError.Contains("kreuzen")&&!Ui.Named("Beete anlegen")&&!Ui.Named("Vormerken"),"Selbstschnitt gesperrt");
        Shot("punktfehler");
        Hit("Rückgängig");yield return 0;Hit("Vormerken");yield return 0;
        Must(V.PhaseCount==1&&V.F.Money==cash&&!V.Busy,"Entwurf unverbindlich");
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;
        Hit("Beete");yield return 0;Hit("Phase öffnen");yield return 0;
        Must(Nodes&&Draft![2]==new Cell(0,4)&&BedPreview?.Ready.Count==4,"Punkte wieder geöffnet");
        Hit("Beete anlegen");yield return 0;
        Must(V.Player.Jobs.Count==4&&V.F.Tiles.Count==0,"Vier Aufträge, keine Sofortanlage");
        Drain();
        Must(V.F.Tiles.Count==4&&V.F.Money==cash,"Handarbeit abgeschlossen");
        LoadWorld(Valley.Create(263));
        World.Focus(new(0,0,2),26);World.Pitch=1.15f;World.Yaw=0;
        yield return 0;yield return 0;
        Hit("Bauen");yield return 0;Hit("Kiesweg");yield return 0;Hit("Punkte");yield return 0;
        Ui.Widget<HSlider>("path").Value=1;yield return 0;
        Add(-4,1);Add(-2,3);Add(4,3);yield return 0;
        Must(RoadOK&&Draft?.Count==3&&V.F.Money==cash,"Offene Weglinie");
        var before=RoadPreview.ToArray();
        MouseAt(At(-2,3));MouseAt(At(-2,1),false);yield return 0;yield return 0;
        Must(RoadOK&&!RoadPreview.SequenceEqual(before)&&V.F.Money==cash,"Weg ändern");
        Shot("punktweg");
        var paid=RoadPreview.ToArray();
        Hit("Strecke bauen");yield return 0;
        Must(paid.All(c=>V.At(c)?.Kind=="path")&&V.F.Money==cash-paid.Length,"Vorschau gleich Bau");
        Hit("Bau zurücknehmen");yield return 0;
        Must(V.F.Money==cash&&paid.All(c=>V.At(c)==null),"Strecke zurückgenommen");
        Hit("Holzzaun");yield return 0;Hit("Punkte");yield return 0;
        Add(-4,1);Add(-4,3);Add(1,3);yield return 0;
        Must(RoadOK&&RoadPreview.Count==8&&V.F.Money==cash,"Zaunverlauf mit Ecke");
        KeyPress(Key.Delete);yield return 0;
        Must(RoadPreview.Count==3,"Endpunkt entfernen");
        Hit("Rückgängig");yield return 0;
        Hit("Strecke bauen");yield return 0;
        Must(V.F.Money==cash-16&&V.At(new(-4,2))?.Kind=="fence"&&V.At(new(0,3))?.Kind=="fence","Zaun nach Punkten abgerechnet");
        Hit("Bau zurücknehmen");yield return 0;
        Must(V.F.Money==cash&&V.At(new(-4,2))==null,"Zaun erstattet");
        Open("");yield return 0;
        GD.Print("OK Eckpunkte · Einfügen, Ziehen, UI-Abbruch, Löschen, Strg+Z/Y, Selbstschnitt, Vorlage, vier Handaufträge sowie Weg und Zaun mit Erstattung");
    }
}
