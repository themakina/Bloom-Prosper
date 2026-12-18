using Tal;  // ↳ Importiert Tal
static class ContourTests  // ↳ Definiert die Klasse ContourTests
{  // ↳ Beginn von ContourTests
    static void Check(bool ok,string requirement){  // ↳ Definiert die Aktion Check
        if(!ok)throw new InvalidOperationException("Eckpunkte · "+requirement);  // ↳ Lehnt die Eingabe mit InvalidOperationException ab, falls !ok
    }  // ↳ Ende von Check
    public static void Run(){  // ↳ Definiert die Aktion Run
        Cell[] l=[new(0,0),new(6,0),new(6,2),new(2,2),new(2,6),new(0,6)];  // ↳ Initialisiert l mit [new(0,0),new(6,0),new(6,2),new(2,2),new(2…
        var cells=Shapes.Beds(l,PlotStyle.Corners);  // ↳ Initialisiert cells mit Shapes.Beds(l,PlotStyle.Corners)
        Check(PlotContour.Measure(l,true)==20&&cells.Count==5&&!cells.Contains(new(2,2)),"L-Fläche und Aussparung");  // ↳ Prüft „L-Fläche und Aussparung“
        Check(Shapes.Beds(l.Reverse().ToArray(),PlotStyle.Corners).SequenceEqual(cells),"Umlaufsinn");  // ↳ Prüft „Umlaufsinn“
        Cell[] diagonal=[new(-4,-4),new(4,-4),new(-4,4)];  // ↳ Initialisiert diagonal mit [new(-4,-4),new(4,-4),new(-4,4)]
        var fitted=Shapes.Beds(diagonal,PlotStyle.Corners);  // ↳ Initialisiert fitted mit Shapes.Beds(diagonal,PlotStyle.Corners)
        Check(fitted.Count==6&&fitted.All(c=>c.X+c.Z<=-4),"Kein herausragender Rand bei diagonaler Fläche");  // ↳ Prüft „Kein herausragender Rand bei diagonaler Fläche“
        Cell[] notch=[new(0,0),new(4,0),new(4,4),new(2,4),new(1,3),new(1,4),new(0,4)];  // ↳ Initialisiert notch mit [new(0,0),new(4,0),new(4,4),new(2,4),new(1…
        Check(Shapes.Beds(notch,PlotStyle.Corners).Count==3,"Schmale Kerbe im Quadrat");  // ↳ Prüft „Schmale Kerbe im Quadrat“
        Cell[] square=[new(-5,1),new(1,1),new(1,5),new(-5,5)];  // ↳ Initialisiert square mit [new(-5,1),new(1,1),new(1,5),new(-5,5)]
        Check(Shapes.Beds(square,PlotStyle.Corners,false).Count==6&&Shapes.Beds(square,PlotStyle.Corners).Count==2,"Negative Koordinaten und Raster");  // ↳ Prüft „Negative Koordinaten und Raster“
        Check(Shapes.Beds(square,PlotStyle.Corners,false,1,0).Count==3&&Shapes.Beds(square,PlotStyle.Corners,false,1,0,true).Count==4,"Reihenlücke und Ausrichtung");  // ↳ Prüft „Reihenlücke und Ausrichtung“
        var v=Valley.Create(263);  // ↳ Initialisiert v mit Valley.Create(263)
        var before=ValleyStore.Encode(v);  // ↳ Initialisiert before mit ValleyStore.Encode(v)
        foreach(Cell[] invalid in new Cell[][]{[],[new(0,0),new(1,1)],[new(0,0),new(3,3),new(0,3),new(3,0)],  // ↳ Verarbeitet jedes invalid aus new Cell[][]{[],[new(0,0),new(1,1)],[new(0…
                 [new(0,0),new(4,0),new(2,0),new(0,3)],[new(0,0),new(1,1),new(0,0)], [new(int.MaxValue,2),new(2,4),new(0,2)]}){  // ↳ Ergänzt die Deklaration von Schleife über new Cell[][]{[],[new(0,0)…
            Check(PlotContour.Problem(invalid,true)!=""&&!v.PrepareBeds(invalid,PlotStyle.Corners).Ok&&  // ↳ Prüft „Unzulässige Kontur gesperrt“
              !v.SavePhase(new("bed",invalid,3)).Ok,"Unzulässige Kontur gesperrt");  // ↳ Ergänzt die Argumente von Check
        }  // ↳ Ende von Schleife über new Cell[][]{[],[new(0,0)…
        Check(ValleyStore.Encode(v).SequenceEqual(before),"Keine Nebenwirkung");  // ↳ Prüft „Keine Nebenwirkung“
        Check(v.SavePhase(new("bed",l,3)).Ok&&v.SavePhase(new("path",[new(0,0),new(3,4)],3)).Ok,"Punkte speichern");  // ↳ Prüft „Punkte speichern“
        v=ValleyStore.Decode(ValleyStore.Encode(v));  // ↳ Setzt v auf ValleyStore.Decode(ValleyStore.Encode(v))
        var rotated=v.Phase(0)!.MoveTo(new(4,0),1)!;  // ↳ Initialisiert rotated mit v.Phase(0)!.MoveTo(new(4,0),1)!
        Check(Shapes.Beds(rotated.Points,PlotStyle.Corners).Count==5&&PlotContour.Measure(v.Phase(1)!.Points,false)==5,"Phasen neu öffnen und drehen");  // ↳ Prüft „Phasen neu öffnen und drehen“
        Check(v.PrepareBeds(l,PlotStyle.Corners).Ok&&v.Player.Jobs.Count==5,"Auftragsfläche");  // ↳ Prüft „Auftragsfläche“
        Check(!v.PrepareBeds(l,PlotStyle.Corners).Ok&&v.Player.Jobs.Count==5,"Keine Doppelarbeit");  // ↳ Prüft „Keine Doppelarbeit“
        Console.WriteLine("OK Flächenmaß · 20 m², Kerbe, Diagonale, Abstände, negative Positionen, Kreuzung, Rücklesen und Doppelauftrag");  // ↳ Gibt "OK Flächenmaß · 20 m², Kerbe,… aus
    }  // ↳ Ende von Run
}  // ↳ Ende von ContourTests
