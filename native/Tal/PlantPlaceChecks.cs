using Godot;  // ↳ Bindet Godot; ein.
using Bloom;  // ↳ Bindet Bloom; ein.
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu.

public partial class WorldView  // ↳ Liest die tatsächlich sichtbaren Modelle für die Spielprobe.
{  // ↳ Beginn von PlantPlaceChecks
    internal Vector3I? VisiblePods(int id){  // ↳ Unterscheidet fehlende Modelle von Pflanzen ohne Hülsen.
        if(!specimens.TryGetValue(id,out var sample))return null;  // ↳ Erkennt ein nach der Ernte abgeräumtes Beet.
        var mesh=sample.Mesh.Mesh;  // ↳ Ermittelt mesh für PlantPlaceChecks.
        return mesh.HasMeta("bloom_pods")?mesh.GetMeta("bloom_pods").AsVector3I():null;  // ↳ Liest die Zähler unmittelbar vom Modell in der Szene.
    }  // ↳ Ende von PlantPlaceChecks
    internal ulong PlantModelId(int bed)=>view[bed].model.GetInstanceId();  // ↳ Die Probe erkennt damit, ob die Welt einen geänderten Pflanzplatz übernommen hat.
}  // ↳ Ende von PlantPlaceChecks

public partial class Hud  // ↳ Sendet den Testklick durch die tatsächlich gezeichnete Pflanzkarte.
{  // ↳ Beginn von PlantPlaceChecks
    internal bool ClickPlotPoint(Vector2 delta){  // ↳ Wählt ein Ziel relativ zur Mitte der Beetkarte.
        var map=hits.Single(h=>h.label=="Pflanzkarte").rect;  // ↳ Liest die Trefferfläche in der aktuellen Skalierung.
        return Click(map.GetCenter()+delta*map.Size/new Vector2(617,541));  // ↳ Nutzt denselben Trefferweg wie ein Klick auf der Beetkarte.
    }  // ↳ Ende von ClickPlotPoint
}  // ↳ Ende von ClickPlotPoint

public partial class Main  // ↳ Prüft die Platzwahl und die beiden Erntedurchgänge.
{  // ↳ Beginn von ClickPlotPoint
    IEnumerable<int> PodStageChecks(){  // ↳ Verfolgt Erbse und Buschbohne vom Samen bis zur letzten Ernte.
        if(!Testing)throw new InvalidOperationException("Nur im Testhof.");  // ↳ Erlaubt den vorbereiteten Hof ausschließlich in der Spielprobe.
        phase="Hülsen";  // ↳ Setzt phase auf "Hülsen";
        foreach(string key in new[]{"pea","bean"}){  // ↳ Spielt beide Kulturen unter vergleichbaren Bedingungen.
            LoadWorld(Valley.Create(263));yield return 0;  // ↳ Lädt den festen Testhof und wartet auf die erste Anzeige.
            V.F.Money=500;  // ↳ Setzt V.F.Money auf 500;
            void Work(Result result){Must(result.Ok,result.Message);Drain();}  // ↳ Prüft jeden Auftrag und wartet auf das Ende der Arbeit.
            while(V.F.Season!=1&&V.F.Year==1)Must(V.Finish().Ok,"Sommer für beide Kulturen");  // ↳ Wechselt über echte Tagesabschlüsse zur gemeinsamen Anbauzeit.
            Work(V.Order("hoe",new(0,0)));  // ↳ Bereitet die Erde mit dem üblichen Auftrag vor.
            Work(V.Buy(key,1));  // ↳ Kauft eine Portion der aktuellen Kultur.
            Work(V.Order("sow",new(0,0),key,0));  // ↳ Sät das normale Pflanzmuster aus.
            int id=V.F.Tiles.Single().Id;  // ↳ Setzt id auf V.F.Tiles.Single().Id;
            Tile Bed()=>V.F.Find(id)!;  // ↳ Ergänzt Bed um Tile Bed()=>V.F.Find(id)!;
            var savedSpot=Enumerable.Range(-7,15).Select(n=>new PlantOffset(n*10,66)).First(p=>V.ReviewPlace(id,0,p).OK);  // ↳ Sucht einen freien Platz mit genügend Abstand zu den Nachbarn.
            Must(V.SetPlace(id,0,savedSpot).Ok,"Pflanze vor der ersten Blüte versetzen");  // ↳ Prüft „Pflanze vor der ersten Blüte versetzen“.
            for(int round=0;round<2;round++){  // ↳ Verfolgt jeden der beiden Erntedurchgänge.
                bool flowered=false;  // ↳ Setzt flowered auf false;
                for(int night=0;night<14&&!Bed().Ready;night++){  // ↳ Begrenzt die Wartezeit bis zur Reife im Test.
                    GrowTestDay(Work);yield return 0;yield return 0;  // ↳ Pflegt und beobachtet das Beet nach dem Tageswechsel.
                    var parts=World.VisiblePods(id);  // ↳ Liest die tatsächlich auf dem Modell vorhandenen Blüten und Hülsen.
                    int stage=WorldView.PhaseOf(Bed());  // ↳ Setzt stage auf WorldView.PhaseOf(Bed());
                    if(stage is 1 or 2)Must(parts==Vector3I.Zero,"Keine Hülse an jungen Blättern "+key);  // ↳ Verlangt in den frühen Phasen ein Modell ohne Fruchtansatz.
                    if(stage==3){  // ↳ Prüft die Blüte und die erste Ausbildung der Hülsen gleichzeitig.
                        Must(parts is {X:>0,Y:>0,Z:0}&&Hud.PodStatus(Bed()).Contains("junge Hülsen"),"Von Blüte bis Ansatz "+key+" "+parts);  // ↳ Prüft „ “.
                        flowered=true;  // ↳ Setzt flowered auf true;
                    }  // ↳ Ende von Bed
                }  // ↳ Ende von Bed
                Must(flowered&&Bed().Ready&&World.VisiblePods(id) is {Z:>0,Y:0},"Reife Hülsen am Modell "+key);  // ↳ Prüft „Reife Hülsen am Modell “.
                Must(Hud.PodStatus(Bed()).Contains($"Ernte {round+1} von 2")&&V.PlantPlaces(Bed())[0]==savedSpot.Metres,"Erntedurchgang und versetzte Pflanze");  // ↳ Prüft „Erntedurchgang und versetzte Pflanze“.
                int stock=V.F.Amount(key);  // ↳ Setzt stock auf V.F.Amount(key);
                Work(V.Order("harvest",new(0,0)));yield return 0;yield return 0;  // ↳ Lässt die Ernte vollständig abholen und die Weltanzeige wechseln.
                Must(V.F.Amount(key)>stock,"Nur die Ernte erzeugt Ware");  // ↳ Prüft „Nur die Ernte erzeugt Ware“.
                if(round==0){  // ↳ Prüft die Bedingung (round==0)
                    Must(Bed().Round==1&&World.VisiblePods(id)==Vector3I.Zero&&Hud.PodStatus(Bed()).Contains("wieder aus"),"Nach der Ernte keine alten Hülsen");  // ↳ Prüft „Nach der Ernte keine alten Hülsen“.
                    LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;yield return 0;  // ↳ Lädt den Hof vor der zweiten Ernte erneut.
                    Must(World.VisiblePods(id)==Vector3I.Zero&&V.PlantPlaces(Bed())[0]==savedSpot.Metres,"Nachwuchs und Lage nach dem Laden");  // ↳ Prüft „Nachwuchs und Lage nach dem Laden“.
                }  // ↳ Ende von Bed
            }  // ↳ Ende von Bed
            Must(Bed().Crop==""&&World.VisiblePods(id)==null&&V.History(Bed())==null,"Letzte Ernte räumt Modell und alte Plätze ab");  // ↳ Prüft „&&World.VisiblePods(id)==null&&V.History(Bed())==null,“.
            ValleyStore.Decode(ValleyStore.Encode(V));  // ↳ Ruft ValleyStore.Decode auf.
        }  // ↳ Ende von Bed
        GD.Print("OK HÜLSEN · Erbse und Buschbohne, Blüten, junge und reife Hülsen im Weltmodell, Lagerzugang, erneuter Austrieb, Laden und zweite Ernte");  // ↳ Protokolliert den bestandenen Abschnitt der Spielprobe.
    }  // ↳ Ende von Bed

    IEnumerable<int> PlantPlaceChecks(){  // ↳ Vergleicht die freie Lage in vier Mustern und einem gemalten Beet.
        if(!Testing)throw new InvalidOperationException("Nur im Testhof.");  // ↳ Schützt normale Höfe vor Eingaben der Probe.
        phase="Pflanzplatz";  // ↳ Setzt phase auf "Pflanzplatz";
        foreach(int d in new[]{-2,-1,0,1}){  // ↳ Testet einzeln, weit, normal und eng bepflanzte Beete.
            LoadWorld(Valley.Create(263));yield return 0;  // ↳ Beginnt jedes Saatmuster auf demselben Testhof.
            Must(V.PrepareBeds([new(0,0)],PlotStyle.Marks).Ok,"Normales Beet für den Mustervergleich");Drain();  // ↳ Bereitet jeweils ein eigenes Standardbeet vor.
            var bed=V.S.Sites.Single(b=>b.Kind=="bed");  // ↳ Ermittelt bed für PlantPlaceChecks.
            Must(V.Order("sow",bed.At,"radish",d).Ok,"Aussaat mit gewähltem Abstand");Drain();yield return 0;  // ↳ Sät mit dem aktuellen Abstand aus und lässt den Auftrag abschließen.
            var tile=V.F.Find(bed.Id)!;  // ↳ Ermittelt tile für PlantPlaceChecks.
            int n=Planting.For(tile).Plants;  // ↳ Setzt n auf Planting.For(tile).Plants;
            var before=V.PlantPlaces(tile);  // ↳ Ermittelt before für PlantPlaceChecks.
            if(n==1)Must(V.RootOverlap(tile,0,before).Nearest<0&&V.MoreRoom(tile,0,PlantOffset.At(before[0]))==null,"Einzelpflanze ohne Konkurrenz oder Suchweg");  // ↳ Die einzelne Wurzel ist nie ihr eigener Nachbar.
            var baseline=ValleyStore.Encode(V);  // ↳ Ermittelt baseline für PlantPlaceChecks.
            Must(V.History(tile)?.Positions==null&&n==before.Length,"Bestehende Reihen ohne Zusatzdaten");  // ↳ Prüft „Bestehende Reihen ohne Zusatzdaten“.
            if(n>1)Must(!V.SetPlace(bed.Id,0,PlantOffset.At(before[1])).Ok,"Belegten Nachbarplatz abweisen");  // ↳ Prüft die Bedingung (n>1)Must(!V.SetPlace(bed.Id,0,PlantOffset.At(be…
            Must(!V.SetPlace(bed.Id,0,new(99,0)).Ok&&!V.SetPlace(bed.Id,n,new(0,0)).Ok&&baseline.SequenceEqual(ValleyStore.Encode(V)),"Abstand und falsche Nummer ohne Nebenwirkung");  // ↳ Prüft „Abstand und falsche Nummer ohne Nebenwirkung“.
            var sample=new Rect2(27,42,400,400);  // ↳ Ermittelt sample für PlantPlaceChecks.
            Must(Hud.PickRoot(sample.GetCenter()+new Vector2(26,-94),sample,200)==new PlantOffset(13,-47),"Maßstab und Richtung des Klicks");  // ↳ Prüft „Maßstab und Richtung des Klicks“.
            var proposed=Enumerable.Range(-9,19).SelectMany(e=>Enumerable.Range(-9,19).Select(s=>new PlantOffset(10*e+3,10*s-1)))  // ↳ Ermittelt proposed für PlantPlaceChecks.
                .First(p=>V.ReviewPlace(bed.Id,0,p).OK&&Math.Sign(p.East)!=Math.Sign(before[0].X));  // ↳ Ruft .First auf.
            Ui.OpenNature(bed);yield return 0;Hit("Natur Bestand");yield return 0;  // ↳ Öffnet das eigene Beet und wechselt zum Bestand.
            Hit("Pflanzplatz 1");yield return 0;Hit("Pflanze versetzen");yield return 0;  // ↳ Wählt die erste Pflanze und öffnet die Beetkarte.
            if(d==0){  // ↳ Prüft die Bedingung (d==0)
                KeyPress(Key.F1);yield return 0;  // ↳ Öffnet die Bedienhilfe am angezeigten Beet.
                Must(Ui.GuideTopic=="nature"&&Ui.ToolHelp("nature").Steps.Contains("Zentimeter"),"Hilfe zur genauen Position");  // ↳ Unterscheidet die Pflanzkarte von der allgemeinen Vegetationshilfe.
                KeyPress(Key.Escape);yield return 0;  // ↳ Schließt nur die Erklärung und erhält den Entwurf.
            }  // ↳ Ende von PlantPlaceChecks
            Must(Ui.ClickPlotPoint(new(48.8f,-122)),"Klick auf Pflanzkarte");yield return 0;  // ↳ Prüft „Klick auf Pflanzkarte“.
            Must(Ui.ProposedRoot==new PlantOffset(20,-50),"Zeigerpunkt im Beet bleibt maßstabsgetreu "+Ui.ProposedRoot);  // ↳ Verwendet 244 Bildpunkte je Meter in der quadratischen Beetansicht.
            Ui.Widget<SpinBox>("plant.east.number").Value=proposed.East;yield return 0;  // ↳ Setzt den Zielwert für die Ost-West-Achse.
            Ui.Widget<SpinBox>("plant.south.number").Value=proposed.South;yield return 0;  // ↳ Setzt den Zielwert für die Nord-Süd-Achse.
            Must(Ui.ProposedRoot==proposed&&Ui.HasAction("Platz übernehmen"),"Beide Zentimeterangaben übernommen");  // ↳ Prüft „Beide Zentimeterangaben übernommen“.
            Hit("Zum bisherigen Platz");yield return 0;  // ↳ Wählt „Zum bisherigen Platz“ und lässt die Ansicht aktualisieren.
            Must(!Ui.HasAction("Platz übernehmen")&&baseline.SequenceEqual(ValleyStore.Encode(V)),"Vorschau verwerfen");  // ↳ Prüft „Vorschau verwerfen“.
            Ui.Widget<SpinBox>("plant.east.number").Value=proposed.East;yield return 0;  // ↳ Stellt die breite Position nach dem Rücksetzen erneut ein.
            Ui.Widget<SpinBox>("plant.south.number").Value=proposed.South;yield return 0;  // ↳ Übernimmt die zweite Koordinate erneut.
            ulong old=World.PlantModelId(bed.Id);  // ↳ Ergänzt PlantPlaceChecks um ulong…
            Hit("Platz übernehmen");yield return 0;Open("");yield return 0;yield return 0;  // ↳ Bestätigt den Platz und prüft nach Rückkehr in die Welt die geänderte Lage.
            var actual=V.PlantPlaces(tile);  // ↳ Ermittelt actual für PlantPlaceChecks.
            Must(actual[0]==proposed.Metres&&before.Skip(1).SequenceEqual(actual.Skip(1))&&old!=World.PlantModelId(bed.Id),"Weltmodell erneuert und Nachbarn unverändert");  // ↳ Prüft „Weltmodell erneuert und Nachbarn unverändert“.
            var root=V.RootLocation(tile,0);  // ↳ Ermittelt root für PlantPlaceChecks.
            Must(root==new Cell((int)Math.Floor(bed.X+proposed.East/100d),(int)Math.Floor(bed.Z+proposed.South/100d)),"Wurzel im gewählten Klimafeld");  // ↳ Prüft „Wurzel im gewählten Klimafeld“.
            var saved=ValleyStore.Decode(ValleyStore.Encode(V));  // ↳ Ermittelt saved für PlantPlaceChecks.
            var again=saved.F.Find(bed.Id)!;  // ↳ Ermittelt again für PlantPlaceChecks.
            Must(saved.PlantPlaces(again).SequenceEqual(actual)&&again.Density==d&&saved.F.Money==V.F.Money,"Platz, Menge und Muster bleiben erhalten");  // ↳ Prüft „Platz, Menge und Muster bleiben erhalten“.
            saved.History(again)!.Positions![0]=new(500,500);  // ↳ Verschiebt eine Wurzel absichtlich außerhalb des Beets in einer getrennten Kopie.
            bool rejected=false;  // ↳ Setzt rejected auf false;
            try{ValleyStore.Decode(ValleyStore.Encode(saved));}catch(System.IO.InvalidDataException){rejected=true;}  // ↳ Prüft die Ablehnung der unzulässigen Lage beim Laden.
            Must(rejected&&V.Finish().Ok&&V.RootLocation(tile,0)==root,"Ungültige Koordinate abgewiesen, gewählter Platz nach Tageswechsel erhalten");  // ↳ Prüft „Ungültige Koordinate abgewiesen, gewählter Platz nach Tageswechsel erhalten“.
        }  // ↳ Ende von PlantPlaceChecks
        LoadWorld(Valley.Create(263));yield return 0;  // ↳ Beginnt die Gegenprobe im gezeichneten Beet auf einem neuen Hof.
        Must(V.PrepareBeds([new(0,0),new(1,0),new(2,0),new(2,1),new(2,2)],PlotStyle.Paint).Ok,"L-förmiges Pinselbeet");Drain();  // ↳ Malt die beiden Schenkel des L und lässt das Beet anlegen.
        var shape=V.At(new(0,0))!;  // ↳ Ermittelt shape für PlantPlaceChecks.
        Must(V.Order("sow",shape.At,"radish").Ok,"Aussaat in der L-Form");Drain();yield return 0;  // ↳ Sät in die tatsächlich gemalte Form und wartet auf den Abschluss.
        var crop=V.F.Find(shape.Id)!;  // ↳ Ermittelt crop für PlantPlaceChecks.
        var hole=PlantOffset.At(new System.Numerics.Vector2(.5f,2.5f)-shape.Form!.Centre);  // ↳ Ermittelt hole für PlantPlaceChecks.
        Must(!V.ReviewPlace(shape.Id,0,hole).OK,"Ausgesparte Wiese ist kein Pflanzplatz");  // ↳ Prüft „Ausgesparte Wiese ist kein Pflanzplatz“.
        var nearby=V.MoreRoom(crop,0,hole);  // ↳ Lässt die Suche auch im ausgesparten Teil eines Pinselbeets starten.
        Must(nearby==null||V.ReviewPlace(shape.Id,0,nearby.Value).OK,"Nur gültige Ziele innerhalb der L-Form");  // ↳ Ein fehlender Vorschlag ist zulässig, ein Platz auf der Wiese nie.
        var free=Enumerable.Range(10,80).Select(x=>PlantOffset.At(new System.Numerics.Vector2(2+x*.01f,2.5f)-shape.Form.Centre))  // ↳ Ermittelt free für PlantPlaceChecks.
            .First(p=>V.ReviewPlace(shape.Id,0,p).OK);  // ↳ Ruft .First auf.
        Must(V.SetPlace(shape.Id,0,free).Ok&&V.RootLocation(crop,0)==new Cell(2,2),"Wurzel in anderem Schenkel des Beets");  // ↳ Prüft „Wurzel in anderem Schenkel des Beets“.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;  // ↳ Lädt die verschobene Pflanze mit der vollständigen Beetkontur.
        Must(V.PlantPlaces(V.F.Find(shape.Id)!)[0]==free.Metres,"Gemalter Umriss und individuelle Lage nach dem Laden");  // ↳ Prüft „Gemalter Umriss und individuelle Lage nach dem Laden“.
        foreach(var frame in RootSpaceChecks())yield return frame;  // ↳ Prüft Wuchs, Mangel und Platzsuche in der gezielten und in der vollständigen Spielprobe.
        GD.Print("OK PFLANZPLATZ · vier Saatmuster, Zentimeter, Rand, Abstand, freie L-Form, Klimafeld, Bildwechsel, Abbruch, Laden und Tageswechsel");  // ↳ Protokolliert den bestandenen Abschnitt der Spielprobe.
    }  // ↳ Ende von PlantPlaceChecks
}  // ↳ Ende von PlantPlaceChecks
