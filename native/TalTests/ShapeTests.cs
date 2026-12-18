using Tal;

public static class ShapeTests
{
    static void Check(bool yes,string fact){if(!yes)throw new Exception("Planung · "+fact);}
    internal static void FreeBeds(){
        Cell[] corners=[new(0,0),new(6,0),new(6,2),new(2,2),new(2,6),new(0,6)];
        foreach(var style in new[]{PlotStyle.Oval,PlotStyle.Triangle,PlotStyle.Polygon}){
            var v=Valley.Create(263);
            Cell[] points=style==PlotStyle.Polygon?corners:[new(0,0),new(5,5)];
            var shape=new BedOutline(style,points);
            double area=style switch{PlotStyle.Polygon=>20,PlotStyle.Oval=>9*Math.PI,_=>18};
            Check(shape.Problem==""&&Math.Abs(shape.Area-area)<.001&&(style==PlotStyle.Oval?!shape.Contains(.1f,.1f):shape.Cells.Count<36),"Form und Fläche "+style);
            Check(v.SavePhase(new("bed",points,(int)style){Raised=true}).Ok,"Vorlage");
            Check(v.PrepareBeds(points,style,raised:true).Ok&&v.Player.Jobs.Count==1,"ein Auftrag "+style);
            v=ValleyStore.Decode(ValleyStore.Encode(v));
            Check(v.Phase(0)?.Style==(int)style&&v.Player.Jobs.Single().Form?.Area==shape.Area,"Auftrag laden");
            for(int n=0;n<2000&&v.Busy;n++)v.Advance(.1);
            var site=v.At(shape.Anchor)!;
            Check(site is {Raised:true}&&v.F.Tiles.Count==1&&site.Cells().SequenceEqual(shape.Cells),"Umriss angelegt");
            Check(!v.PrepareBeds(points,style).Ok&&v.ChangeBed(site.Id,false).Ok,"Belegung und Umbau");
            if(style==PlotStyle.Polygon)
                Check(v.At(new(4,4))==null&&v.BuildLine("path",[new(4,4)]).Ok,"Weg in der Aussparung");
            v=ValleyStore.Decode(ValleyStore.Encode(v));
            Check(v.By(site.Id) is {Raised:false,Form:not null} plot&&plot.Area==shape.Area&&
                plot.Cells().All(c=>v.At(c)==plot),"Freies Beet nach Neustart");
            Check(v.Order("sow",site.At,"radish").Ok,"Aussaat auf Kontur");
            for(int n=0;n<2000&&v.Busy;n++)v.Advance(.1);
            Check(ValleyStore.Decode(ValleyStore.Encode(v)).F.Find(site.Id)!.Crop=="radish","Saat erhalten");
        }
        var g=Valley.Create(263);
        var rotated=new Blueprint("bed",[new(0,0),new(2,4)],(int)PlotStyle.Triangle).MoveTo(new(4,0),1)!;
        Check(g.PrepareBeds(rotated.Points,PlotStyle.Triangle,turn:rotated.Direction).Ok,"Quer gedrehtes Dreieck");
        var triangle=ValleyStore.Decode(ValleyStore.Encode(g)).Player.Jobs.Single().Form!;
        Check(triangle.Turn==1&&triangle.Rim[0].X==5&&triangle.Rim[0].Y==1.5f&&triangle.Width==5&&triangle.Depth==3,"Spitze nach rechts und Neuladen");
        g.Cancel();
        Check(!g.PrepareBeds([new(0,0),new(3,3),new(3,0),new(0,3)],PlotStyle.Polygon).Ok&&
            !g.PrepareBeds([g.Home.At,g.Home.At],PlotStyle.Oval).Ok&&
            !g.PrepareBeds([new(10,10),new(22,22)],PlotStyle.Triangle).Ok&&!g.Busy,"Ungültige Konturen");
        Check(g.PrepareBeds([new(0,0),new(0,2),new(6,4)],PlotStyle.Marks).Ok&&g.Player.Jobs.Count==3,"Pinsel ohne Verbindung");
        Console.WriteLine("OK FREIBEETE · Kreis, Dreieck und konkaves L, je ein Beet, Saat, Weg in der Aussparung, Umbau, Bauphase, Speichern, fremdes Land und Kreuzung");
    }
    public static void Run()
    {
        FreeBeds();
        Cell a=new(-6,-4),b=new(6,4);
        for(int w=1;w<=3;w++){
            var straight=Shapes.Trail([a,new(6,-4)],w);
            Check(straight.Count==w*(12+w)&&straight.Distinct().Count()==straight.Count,"Breite und Mehrfachberechnung");
        }
        var curve=Shapes.Bend(a,new(-4,7),b);
        Check(curve.First()==a&&curve.Last()==b&&curve.Any(c=>c.Z>2&&c.X<=0),"Kurvenverlauf");
        Check(Shapes.Trail(curve).ToHashSet().SetEquals(Shapes.Trail(curve.AsEnumerable().Reverse().ToArray())),"Gegenrichtung");
        for(int i=1;i<curve.Count;i++)
            Check(Math.Abs(curve[i-1].Z-curve[i].Z)<=1&&Math.Abs(curve[i-1].X-curve[i].X)<=1,"Lücke");
        Check(Shapes.Trail([a,b,a]).Count==13,"doppelt gezeichnet");
        Check(Shapes.Trail([new(35,0)],3).Any(p=>!p.Inside),"Rand nicht still kürzen");
        Check(Shapes.Trail([new(int.MaxValue,int.MinValue),a]).Count==0,"ungültige Position");

        Cell[] corners=[new(0,0),new(6,0),new(6,2),new(2,2),new(2,6),new(0,6)];
        var plan=Shapes.Beds(corners,PlotStyle.Outline);
        Check(plan.Count==12&&plan.Contains(new(0,4))&&!plan.Contains(new(4,4)),"konkaves L");
        Check(plan.SequenceEqual(Shapes.Beds(corners.Reverse().ToArray(),PlotStyle.Outline)),"Richtung der Kontur");
        Check(Shapes.Beds([new(-3,-3)],PlotStyle.Rectangle).Single()==new Cell(-4,-4),"negativ gerastert");
        Check(Shapes.Beds([new(-3,-3)],PlotStyle.Rectangle,false).Single()==new Cell(-3,-3),"frei gesetzt");
        Check(Shapes.Beds([new(-2,0),new(2,0),new(2,4)],PlotStyle.Stroke).Count==5,"Pinselstrich");
        var v=Valley.Create(263);
        var original=ValleyStore.Encode(v);
        Check(!v.PrepareBeds([v.Home.At],PlotStyle.Rectangle).Ok&&
            !v.PrepareBeds([new(14,14)],PlotStyle.Stroke).Ok&&
            !v.PrepareBeds([v.Home.Door],PlotStyle.Stroke,false).Ok,"Schutz von Bau und Land");
        Check(original.SequenceEqual(ValleyStore.Encode(v)),"Vorschau verändert Welt");
        Check(v.PrepareBeds(corners,PlotStyle.Outline).Ok&&v.Player.Jobs.Count==12,"alle gültigen Aufträge");
        Check(!v.PrepareBeds(corners,PlotStyle.Outline).Ok,"zweiter Auftrag");
        v.Advance(.35);
        v=ValleyStore.Decode(ValleyStore.Encode(v));
        for(int n=0;n<1000&&v.Busy;n++)v.Advance(.2);
        Check(!v.Busy&&v.F.Tiles.Count==12&&plan.All(p=>v.At(p)?.Kind=="bed")&&v.At(new(4,4))==null,"Form nach Laden");
        var free=v.InspectBeds([new(-5,5),new(-4,5),new(14,5)]);
        Check(free.Area==4&&free.Skipped.Count==2,"Zusammenstoß und Grenze");
        Check(v.PrepareBeds([new(-5,5)],PlotStyle.Stroke,false).Ok,"ungerade Meterposition");
        v.Cancel();
        Check(v.At(new(-5,5))==null&&ValleyStore.Decode(ValleyStore.Encode(v)).F.Tiles.Count==12,"Stopp");
        Console.WriteLine("OK Beetplanung · Umriss, Pinsel, Meterpositionen, freie Lücke, Kollision, 12 Aufträge, Neustart und Abbruch");
    }
}
