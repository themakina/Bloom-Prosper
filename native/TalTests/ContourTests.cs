using Tal;
static class ContourTests
{
    static void Check(bool ok,string requirement){
        if(!ok)throw new InvalidOperationException("Eckpunkte · "+requirement);
    }
    public static void Run(){
        Cell[] l=[new(0,0),new(6,0),new(6,2),new(2,2),new(2,6),new(0,6)];
        var cells=Shapes.Beds(l,PlotStyle.Corners);
        Check(PlotContour.Measure(l,true)==20&&cells.Count==5&&!cells.Contains(new(2,2)),"L-Fläche und Aussparung");
        Check(Shapes.Beds(l.Reverse().ToArray(),PlotStyle.Corners).SequenceEqual(cells),"Umlaufsinn");
        Cell[] diagonal=[new(-4,-4),new(4,-4),new(-4,4)];
        var fitted=Shapes.Beds(diagonal,PlotStyle.Corners);
        Check(fitted.Count==6&&fitted.All(c=>c.X+c.Z<=-4),"Kein herausragender Rand bei diagonaler Fläche");
        Cell[] notch=[new(0,0),new(4,0),new(4,4),new(2,4),new(1,3),new(1,4),new(0,4)];
        Check(Shapes.Beds(notch,PlotStyle.Corners).Count==3,"Schmale Kerbe im Quadrat");
        Cell[] square=[new(-5,1),new(1,1),new(1,5),new(-5,5)];
        Check(Shapes.Beds(square,PlotStyle.Corners,false).Count==6&&Shapes.Beds(square,PlotStyle.Corners).Count==2,"Negative Koordinaten und Raster");
        Check(Shapes.Beds(square,PlotStyle.Corners,false,1,0).Count==3&&Shapes.Beds(square,PlotStyle.Corners,false,1,0,true).Count==4,"Reihenlücke und Ausrichtung");
        var v=Valley.Create(263);
        var before=ValleyStore.Encode(v);
        foreach(Cell[] invalid in new Cell[][]{[],[new(0,0),new(1,1)],[new(0,0),new(3,3),new(0,3),new(3,0)],
                 [new(0,0),new(4,0),new(2,0),new(0,3)],[new(0,0),new(1,1),new(0,0)], [new(int.MaxValue,2),new(2,4),new(0,2)]}){
            Check(PlotContour.Problem(invalid,true)!=""&&!v.PrepareBeds(invalid,PlotStyle.Corners).Ok&&
              !v.SavePhase(new("bed",invalid,3)).Ok,"Unzulässige Kontur gesperrt");
        }
        Check(ValleyStore.Encode(v).SequenceEqual(before),"Keine Nebenwirkung");
        Check(v.SavePhase(new("bed",l,3)).Ok&&v.SavePhase(new("path",[new(0,0),new(3,4)],3)).Ok,"Punkte speichern");
        v=ValleyStore.Decode(ValleyStore.Encode(v));
        var rotated=v.Phase(0)!.MoveTo(new(4,0),1)!;
        Check(Shapes.Beds(rotated.Points,PlotStyle.Corners).Count==5&&PlotContour.Measure(v.Phase(1)!.Points,false)==5,"Phasen neu öffnen und drehen");
        Check(v.PrepareBeds(l,PlotStyle.Corners).Ok&&v.Player.Jobs.Count==5,"Auftragsfläche");
        Check(!v.PrepareBeds(l,PlotStyle.Corners).Ok&&v.Player.Jobs.Count==5,"Keine Doppelarbeit");
        Console.WriteLine("OK Flächenmaß · 20 m², Kerbe, Diagonale, Abstände, negative Positionen, Kreuzung, Rücklesen und Doppelauftrag");
    }
}
