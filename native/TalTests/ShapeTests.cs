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
            int use=(int)Math.Ceiling(area/4);
            Check(!v.Order("sow",site.At,"radish").Ok&&!v.Busy,"Zu wenig Saat "+style);
            Check(v.Buy("radish",use-v.F.Seeds["radish"]).Ok,"Saat nachkaufen");
            Check(v.Order("sow",site.At,"radish").Ok&&v.FreeSeed("radish")==0,"Aussaat auf Kontur");
            v=ValleyStore.Decode(ValleyStore.Encode(v));
            Check(v.Player.Jobs.Single().SeedCost==use,"Reservierte Saatmenge");
            for(int n=0;n<2000&&v.Busy;n++)v.Advance(.1);
            Check(ValleyStore.Decode(ValleyStore.Encode(v)).F.Find(site.Id)!.Crop=="radish"&&v.F.Seeds["radish"]==0,"Saat erhalten");
            var tile=v.F.Find(site.Id)!;
            int plants=Bloom.Planting.For(tile).Plants;
            Check(plants==(int)Math.Round(16*area/4,MidpointRounding.AwayFromZero)&&
                shape.Roots(plants).All(p=>shape.Contains(p.X,p.Y)),"Anzahl und tatsächliche Kontur der Pflanzen");
            Check(v.Order("water",site.At).Ok,"Wasser holen");
            for(int n=0;n<10000&&v.Busy;n++)v.Advance(.1);
            Check(!v.Busy&&v.Game.Moisture(tile)==100&&v.S.Water.Total==decimal.Ceiling(Bloom.Decimals.From(area)*250)/100,"Wasser je Fläche "+v.S.Water.Total);
            Check(v.Finish().Ok,"Wachstumsnacht");v=ValleyStore.Decode(ValleyStore.Encode(v));
            Check(v.History(v.F.Find(site.Id)!)?.Shoots?.Length==plants*4,"Individuelle Pflanzengesundheit");
            if(style==PlotStyle.Oval){
                tile=v.F.Find(site.Id)!;
                tile.Age=tile.Definition.Days;
                var ready=v.PlanMorning(new(CareWater.Aus,Harvest:CareHarvest.Alles));
                Check(ready.Harvest==7&&ready.Trips==2&&v.StartMorning(ready).Ok,"7 Einheiten auf zwei Wegen");
                for(int n=0;n<8000&&v.Busy&&v.InHand<6;n++)v.Advance(.1);
                Check(v.InHand==6&&tile.RemainingCrop==1,"Voller Handkorb");
                v=ValleyStore.Decode(ValleyStore.Encode(v));
                for(int n=0;n<8000&&v.Busy;n++)v.Advance(.1);
                Check(!v.Busy&&v.InHand==0&&v.Stock==7&&v.F.Find(site.Id)!.Crop=="","Zweite Lieferung");
            }
        }
        MixedPlanting();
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
        Console.WriteLine("OK FREIBEETE · Kreis, Dreieck und konkaves L, je ein Beet, Saat, zwei Erntewege am Kreis, Weg in der Aussparung, Umbau, Bauphase, Speichern, fremdes Land und Kreuzung");
    }
    static void MixedPlanting(){
        var v=Valley.Create(263);
        void Do(Bloom.Result r){
            Check(r.Ok,r.Message);
            for(int i=0;i<8000&&v.Busy;i++)v.Advance(.1);
            Check(!v.Busy,"Auftrag abgeschlossen");
        }
        Do(v.PrepareBeds([new(0,0),new(4,0),new(4,4),new(0,4)],PlotStyle.Polygon,raised:true));
        var b=v.S.Sites.Single(x=>x.Kind=="bed");
        Do(v.SplitBed(b.Id,false,3));
        var right=v.At(new(3,0))!;
        var left=v.At(new(0,0))!;
        Check(left.Area==12&&right.Area==4&&right.BedNumber==left.Id&&right.Id!=left.Id,"Zwei Teile");
        Check(v.PlanSeed("radish",0,2).Required==4&&v.PlanSeed("radish",1,2).Required==8,"Saatbedarf über beide Bereiche");
        Do(v.Order("sow",left.At,"radish"));Do(v.Buy("chive"));Do(v.Order("sow",right.At,"chive"));
        Check(!v.JoinBed(right.Id).Ok&&!v.SplitBed(left.Id,false,1).Ok&&!v.Dismantle(right.Id).Ok,"Schutz vor Verlust");
        Do(v.ChangeBed(right.Id,false));
        v=ValleyStore.Decode(ValleyStore.Encode(v));
        var t=v.F.Find(left.Id)!;
        Check(v.By(left.Id)?.Raised==false&&v.By(right.Id)?.Raised==false&&v.F.Find(right.Id)?.Crop=="chive","Rahmen und Kulturen");
        var morning=v.PlanMorning(new(CareWater.Auffüllen),[left.Id]);
        Check(morning.Block==""&&morning.Water==30&&morning.Refill==3,"Drei Kannen in Morgenrunde "+morning.Block);
        Check(v.StartMorning(morning).Ok,"Runde starten");
        for(int i=0;i<8000&&v.Busy&&v.S.Water.Total==0;i++)v.Advance(.1);
        Check(v.S.Water.Total==12&&v.Busy,"Erste Kanne");
        v=ValleyStore.Decode(ValleyStore.Encode(v));t=v.F.Find(left.Id)!;
        Do(Bloom.Result.Yes(""));
        Check(v.S.Water.Total==30&&v.Game.Moisture(t)==100&&v.Game.Moisture(v.F.Find(right.Id)!)==0,"Wasser getrennt");
        t.Age=t.Definition.Days;int units=v.Game.HarvestUnits(t);
        Check(units==3*t.Definition.Yield,"Dreifacher Ertrag");
        var harvest=v.PlanMorning(new(CareWater.Aus,Harvest:CareHarvest.Alles),[left.Id]);
        Check(harvest.Harvest==units&&harvest.Trips==1&&harvest.Block=="","Erntevorschau und Wege "+harvest.Block);
        Check(v.Order("harvest",left.At).Ok,"Ernte");
        for(int i=0;i<8000&&v.Busy&&v.Stock==0;i++)v.Advance(.1);
        Check(v.Stock>0&&v.Stock<units&&t.RemainingCrop+v.Stock==units,"Erste Ladung");
        v=ValleyStore.Decode(ValleyStore.Encode(v));
        Do(Bloom.Result.Yes(""));
        Check(v.Stock==units&&v.F.Find(left.Id)!.Crop==""&&v.F.Find(right.Id)!.Crop=="chive","Kein Verlust, keine Doppelernte");
        Do(v.Order("uproot",right.At));Do(v.JoinBed(right.Id));
        v=ValleyStore.Decode(ValleyStore.Encode(v));
        Check(v.F.Tiles.Count==1&&v.By(b.Id)!.Area==16&&v.F.Find(b.Id)!.Soil.ExactMoisture==75,"Wieder vereint");
        var c=Valley.Create(263);
        Check(c.PrepareBeds([new(0,0),new(1,1)],PlotStyle.Rectangle).Ok,"Altes Raster");
        while(c.Busy)c.Advance(.1);
        Check(c.SplitBed(c.At(new(0,0))!.Id,true,1).Ok&&c.F.Tiles.All(p=>p.SquareMetres==2),"Standardbeet halbieren");
        Console.WriteLine("OK MISCHKULTUR · 12 und 4 m², zwei Kulturen, 30 l nur links, drei Kannen, Teilladung geladen, Umbau, Zusammenführen und Standardbeet");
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
