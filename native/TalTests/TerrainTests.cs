using Tal;
public static class TerrainTests
{
    static void Check(bool ok,string detail){if(!ok)throw new Exception("Gelände · "+detail);}
    static Valley Reload(Valley v)=>ValleyStore.Decode(ValleyStore.Encode(v));
    static void Corrupt(Valley v,Action<Valley> edit)
    {
        var copy=Reload(v);edit(copy);
        try{ValleyStore.Encode(copy);}catch(InvalidDataException){return;}
        throw new Exception("Ungültiges Gelände speicherbar");
    }
    static void Run(Valley v,EarthPlan plan)
    {
        var r=v.OrderEarth(plan);Check(r.Ok,r.Message);
        v.Advance(100);Check(!v.Busy&&v.S.Earth==null,"Auftrag nicht abgeschlossen");
    }
    public static void Run()
    {
        var v=Valley.Create(263);
        var up=new EarthPlan("raise",new(-1,-1),new(0,0),4);
        var down=up with{Mode="lower"};
        Check(Reload(v).S.Terrain==null,"ebener Altstand");
        Check(!v.Survey(new("raise",v.Home.Door,v.Home.Door)).Ok,"Hauseingang");
        Check(!v.Survey(new("lower",v.Well.At,v.Well.At)).Ok,"Brunnen");
        Check(!v.Survey(new("raise",new(11,0),new(11,0))).Ok,"Böschung über Eigentumsgrenze");
        Check(!v.Survey(up with{Step=9}).Ok&&!v.Survey(up with{A=new(int.MaxValue,0)}).Ok,"Planbereich");
        var d=v.Survey(up);
        Check(d.Ok&&d.Fill==48&&d.Cut==0&&d.Supply==50&&d.Price==20&&v.S.Terrain==null,"Volumen mit Böschung");
        Check(v.OrderEarth(up).Ok&&!v.Order("hoe",new(2,2)).Ok&&!v.Build("path",new(4,4)).Ok,"exklusiver Auftrag");
        v.Advance(.35);v=Reload(v);v.Cancel();v.Advance(10);
        Check(v.S.Earth==null&&v.F.Money==32&&v.S.Terrain==null,"Abbruch auf Laufweg");
        Check(v.OrderEarth(up).Ok,"neuer Auftrag");
        for(int i=0;i<1000&&v.Player.Work<1;i++)v.Advance(.05);
        Check(v.Player.Work>=1,"sichtbare Arbeit");
        Corrupt(v,w=>w.Player.Jobs[0]=w.Player.Jobs[0] with{Units=1});
        Corrupt(v,w=>w.S.Earth=null);
        var poor=Reload(v);poor.F.Money=0;poor.Advance(50);
        Check(poor.S.Terrain==null&&!poor.Busy&&!poor.OrderEarth(up).Ok,"zu wenig Geld beim Abschluss");
        var retry=Reload(v);retry.Cancel();
        Check(retry.F.Money==32&&retry.S.Terrain==null,"Abbruch bei Erdarbeiten");
        var w=Reload(v);
        v.Advance(25);w.Advance(25);
        Check(v.F.Money==12&&v.F.Log.Expense["Gartenerde"]==20&&w.F.Money==v.F.Money
            &&v.S.Terrain!.Stock()==2&&w.S.Terrain!.Nodes.SequenceEqual(v.S.Terrain.Nodes),"keine Doppelbuchung");
        Check(Math.Abs(v.Elevation(.2,.3)-.4)<1e-8,"Plateauhöhe");
        Cell low=new(-3,0),high=new(-2,0);
        Check(v.Map.Distance(low,high)>1&&v.Map.Cost(low,high)>v.Map.Cost(high,low),"Strecke und Steigung");
        Check(!v.CheckSite(new(0,"shed",new(-3,-1),0,0)).Ok&&!v.Order("hoe",high).Ok
            &&v.InspectBeds([high]).Ready.Count==0&&!v.BuildLine("fence",[high]).Ok,"Fundamentprüfung");
        Check(w.BuildLine("path",[low,high]).Ok&&w.Map.Cost(low,high)<v.Map.Cost(low,high)
            &&!w.Survey(down).Ok,"befestigter Hang und Bestandsschutz");
        Reload(w);
        var bed=Reload(v);
        Check(bed.Order("hoe",up.A).Ok,"Terrassenbeet");
        bed.Advance(10);bed=Reload(bed);
        Check(bed.At(up.A)?.Kind=="bed"&&!bed.Survey(down).Ok,"Beet bleibt geschützt");
        Corrupt(v,t=>t.S.Terrain!.Nodes=[1]);
        Corrupt(v,t=>t.S.Terrain!.Nodes[0]=1);
        Corrupt(v,t=>t.S.Terrain!.Nodes[36*73+36]=14);
        Corrupt(v,t=>t.S.Terrain!.Imported=0);
        Run(v,up with{Mode="reset",A=new(-3,-3),B=new(2,2)});
        Check(v.S.Terrain!.Stock()==50&&v.F.Money==12,"Vorrat ohne Erstattung");
        Run(v,up);
        Check(v.F.Money==12&&v.S.Terrain.Stock()==2,"Wiederverwendung");
        Run(v,up with{Mode="smooth",A=new(-3,-3),B=new(2,2)});
        Run(v,up with{Mode="level",A=new(-4,-4),B=new(3,3)});
        Check(v.S.Terrain.Nodes.All(h=>h==0),"Einebnen auf Startpunkt");
        Run(v,down);
        Check(v.S.Terrain.Stock()==98,"Grube und Aushub");
        Reload(v);
        for(uint seed=1;seed<=12;seed++){
            var land=Valley.Create(seed);land.F.Money=300;
            var terrace=new EarthPlan("raise",new(-2,-2),new(1,1),2);
            Run(land,terrace);
            Check(land.Order("walk",land.Home.Door).Ok,"Bauplatz verlassen");land.Advance(30);
            Check(land.Build("shed",terrace.A).Ok&&Reload(land).F.Up["house"]==1,"Schuppen auf Terrasse");
        }
        var nursery=Valley.Create(263);nursery.F.Money=200;
        Run(nursery,new("raise",new(-2,-2),new(2,1)));
        Check(nursery.Order("walk",nursery.Home.Door).Ok,"Standort verlassen");nursery.Advance(30);
        Check(nursery.Build("glass",new(-2,-2)).Ok,"Gewächshaus auf 20 cm Sockel");
        Check(nursery.Order("sow",new(0,0),"radish").Ok,"Aussaat im Glashaus");
        nursery.Advance(30);
        var plant=Reload(nursery).F.Tiles.Single();
        Check(plant.Crop=="radish"&&plant.Age==1&&nursery.F.Seeds["radish"]==3,"Wachstumsvorsprung und Saatmenge");
        var catalogue=Bloom.Data.Book.Goods.Values.Where(g=>g.Days>0).ToArray();
        Check(catalogue.Length==8&&catalogue.All(c=>c.Name.Length>0&&c.Latin.Length>0&&c.Family.Length>0),"botanische Angaben");
        Console.WriteLine("OK Gewächshaus · Terrassenbau, Saatmenge und Wachstumsvorsprung · acht Gartenkulturen mit Namen und Familie");
        // Compare both sides of the material account across varied cuts, slopes and reloads.
        var parcel=Valley.Create(263);parcel.F.Money=20000;
        var random=new Random(781);decimal booked=0;int accepted=0;
        string[] modes=["raise","lower","level","smooth","reset"];
        for(int i=0;i<180;i++){
            Cell anchor=new(random.Next(-9,9),random.Next(-9,9));
            var p=new EarthPlan(modes[i%5],anchor,anchor.Offset(random.Next(4),random.Next(4)),2<<random.Next(3));
            var result=parcel.Survey(p);int before=parcel.S.Terrain?.Stock()??0;
            if(!result.Ok){
                Check(!parcel.OrderEarth(p).Ok&&!parcel.Busy,"abgewiesener Auftrag");
                continue;
            }
            Run(parcel,p);accepted++;booked+=result.Price;
            Check(parcel.F.Money==20000-booked&&parcel.S.Terrain!.Stock()==before+result.Cut+result.Supply-result.Fill&&
                parcel.S.Terrain.Nodes.SequenceEqual(result.Shape!.Nodes),"Vorschau, Buchung und Ausführung");
            parcel=Reload(parcel);
        }
        Check(accepted>60,"zu wenige erfolgreiche Varianten");
        Console.WriteLine($"OK Erdbilanz · 180 Varianten · {accepted} ausgeführt und neu geladen · {180-accepted} abgelehnt · {booked} € abgerechnet");
        Console.WriteLine("OK Gelände · 12 Startwelten, Böschungen, 4,8 m³ Auftrag, 20 € Zukauf, Abbruch, Neustart, Steigung, Wege und Terrassenbau");
    }
}
