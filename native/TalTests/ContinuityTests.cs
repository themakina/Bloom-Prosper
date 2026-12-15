using Tal;
using Bloom;
static class ContinuityTests
{
    static void Check(bool success,string detail){if(!success)throw new InvalidOperationException(detail);}
    static void Finish(Valley v){v.Advance(60);Check(!v.Busy,"Arbeit hängt");}
    public static void Run(){
        // Protect the distinct desktop contracts. This is not a claim that the 3D client exposes them.
        var valley=Valley.Create(263);
        var desktop=new Game();
        Check(valley.Game.Book.Goods.ContainsKey("apple")&&!desktop.Book.Goods.ContainsKey("apple")&&
              valley.Game.Book.Goods["egg"].Base==7&&!ReferenceEquals(desktop.Book.Goods["egg"],valley.Game.Book.Goods["egg"]),"Getrennte Kataloge");
        Check(ValleyStore.Decode(ValleyStore.Encode(valley)).Game.Book.Goods.ContainsKey("apple"),"Eigenes 3D-Sortiment");
        string dir=Directory.CreateTempSubdirectory("bloom-archive-").FullName;
        try{
            var slots=new Profiles(dir);
            Check(slots.Active==1,"Leeres Profil");
            slots.Write(2,desktop.S);
            string backup=slots.Export(desktop.S);
            Check(slots.Active==2&&Profiles.Read(backup).Money==desktop.S.Money,"Export in eigenem Profil");
        }finally{Directory.Delete(dir,true);}
        var oldWork=new Work(desktop);
        Check(!oldWork.Acting&&!oldWork.Walking,"Ruhende Figur");
        var anchor=new Point(270,410);
        Check(GardenMap.Snap(anchor,true,anchor)==anchor&&GardenMap.Snap(anchor+new Point(77,0),false,anchor)==anchor+new Point(78,0),"Anker");
        var soilTest=new Tile();soilTest.Soil.N=0;desktop.S.Options.Nutrients=true;
        Check(desktop.Advice(soilTest,"radish").Contains("Stickstoff"),"Nährstoffhinweis");
        var probe=desktop.Book.Goods.Values.First(g=>g.Days>0&&Planting.For(g,1).N>g.N);
        string crop=desktop.Book.Goods.Single(e=>ReferenceEquals(e.Value,probe)).Key;
        soilTest.Soil.N=probe.N*(probe.Days+probe.Regrow*(probe.Cycles-1));
        Check(!desktop.Advice(soilTest,crop,0).Contains("Stickstoff")&&desktop.Advice(soilTest,crop,1).Contains("Stickstoff"),"Rat nach Saatdichte");
        desktop.S.Calendar=4*desktop.S.Options.Length+2;
        desktop.SetLength(7);
        Check(desktop.S.Year==2&&desktop.S.Date==3&&desktop.S.Stamp.Contains("Jahr 2"),"Kalenderwechsel");
        desktop.SetLength(0);Check(desktop.S.Options.Length==7,"Ungültige Saison");
        Console.WriteLine("OK Desktop-Bestand · Getrennte Kataloge, Profile, Export, Koordinaten, Leerlauf, Nährstoffrat und Kalender");
        var pump=Valley.Create(263);pump.F.Money=200;
        Check(pump.Player.Action=="idle"&&pump.Owner(-1)=="Zu verkaufen"&&pump.Owner(0)==pump.S.Name&&pump.Owner(1).Contains(pump.S.Village),"Eigentümer");
        Check(pump.Build("pump",new(0,0)).Ok,"Versuchsanlage");
        var config=pump.CurrentStation()!;
        Check(pump.ProgramStation(config with{Limit=65,Auto=false}).Ok,"Programm vor Rückbau");
        pump.S.Water.Reserve=1;
        Check(!pump.Dismantle(pump.Pump!.Id).Ok&&!pump.S.Water.Auto,"Wasser gegen Abriss gesichert");
        pump.S.Water.Reserve=0;
        Check(pump.Dismantle(pump.Pump!.Id).Ok&&pump.S.Water.Program==null&&pump.S.Water.Auto&&pump.S.Water.Limit==55,"Rückbau mit Programm");
        Check(ValleyStore.Decode(ValleyStore.Encode(pump)).Pump==null,"Abbau nachladen");
        Console.WriteLine("OK Rückbau · Testkapital, gefüllte Tonne geschützt, leere Anlage entfernt, Programm gelöscht");
        var v=ValleyStore.Decode(File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory,"Fixtures","Aussaat0206.bloomtal")));
        Check(v.Player.Jobs.Single().Tool=="sow"&&v.FreeSeed("radish")==3,"Auftrag aus 0.2.0.6");
        Finish(v);
        Check(v.F.Tiles.Single() is {Crop:"radish",Density:0}&&v.F.Seeds["radish"]==3,"Altauftrag einmal verbuchen");
        Console.WriteLine("OK Bestand · 0.2.0.6 laufende Aussaat laden, genau einmal buchen, Normabstand");
        foreach(var g in Data.Book.Goods.Values.Where(g=>g.Days>0)){
            var a=Planting.For(g,-1);var b=Planting.For(g);var c=Planting.For(g,1);
            Check(a.RowCm>0&&a.RowCm==b.RowCm&&b.RowCm==c.RowCm&&a.PitchCm>b.PitchCm&&b.PitchCm>c.PitchCm&&a.Water<b.Water&&b.Water<c.Water&&
                b.Water==g.Water&&b.Yield==g.Yield&&b.N==g.N&&c.Water<=100&&c.Portions==2&&a.Plants<c.Plants,g.Name);
        }
        foreach(int d in new[]{-1,0,1}){
            v=Valley.Create(263);
            var p=Planting.For(Data.Book.Goods["radish"],d);
            Cell at=new(0,0);
            Check(v.Order("hoe",at).Ok,"Beet");Finish(v);
            Check(!v.Order("sow",at,"radish",4).Ok,"Ungültige Dichte");
            Check(v.Order("sow",at,"radish",d).Ok&&v.FreeSeed("radish")==4-p.Portions,"Vormerkung");
            Check(Valley.Length(v.Player.Jobs.Single())==Valley.Duration("sow")*(1+d*.25),"Dauer nach Saatdichte");
            v.Cancel(false);
            Check(v.FreeSeed("radish")==4&&v.F.Seeds["radish"]==4,"Storno");
            Check(v.Group([v.At(at)!.Id]).Ok&&v.GroupOrder(v.S.Zones[0].Id,"sow",d).Ok,"Zone");
            v=ValleyStore.Decode(ValleyStore.Encode(v));Finish(v);
            var t=v.F.Tiles.Single();
            var intact=ValleyStore.Encode(v);
            t.Density=-3;
            try{ValleyStore.Encode(v);throw new Exception("Ungültige Pflanzdichte gespeichert");}catch(InvalidDataException){}
            t.Density=d;
            Check(intact.SequenceEqual(ValleyStore.Encode(v)),"Wiederhergestellte Dichte");
            Check(t.Density==d&&v.F.Seeds["radish"]==4-p.Portions&&v.FarmAdvice().Site==t.Id,"Vollzug");
            t.Soil.Moisture=p.Water-1;
            Check(!v.Game.Wet(t)&&v.S.Water.Need(t)>0,"Gießschwelle");
            t.Soil.Moisture=100;int nitrogen=t.Soil.N;
            v.F.Forecast="sun";Check(v.Finish().Ok,"Tagesabschluss");
            Check(t.Age==1&&t.Soil.Moisture==100-p.Water&&t.Soil.N==nitrogen-p.N,"Bodenbilanz");
            var snapshot=ValleyStore.Encode(v);var news=v.Edition().ToArray();
            Check(news.Length>=2&&news.All(x=>!x.Contains("Münzen"))&&news.SequenceEqual(ValleyStore.Decode(snapshot).Edition())
                &&snapshot.SequenceEqual(ValleyStore.Encode(v)),"Ausgabe bei Laden");
            t.Soil.Moisture=100;Check(v.Finish().Ok&&t.Ready,"Reife");
            Check(v.Order("harvest",at).Ok,"Ernte");Finish(v);
            v=ValleyStore.Decode(ValleyStore.Encode(v));
            Check(v.S.Lots.Single().Q==(d==1?0:1),"Qualitätsabzug");
            Check(v.Stock==p.Yield&&v.S.Lots.Single().N==v.Stock&&v.F.Log.Harvest["radish"]==v.Stock&&v.F.Tiles.Single().Density==0,"Erntemenge");
            Console.WriteLine($"OK Saat {d} · {p.Plants} Plätze · {p.Portions} Saat · {p.Water} Wasser · Ernte {v.Stock} · Güte {v.S.Lots.Single().Q}");
        }
        v=Valley.Create(263);
        foreach (var x in new[]{0,3,-3}){Check(v.Order("hoe",new(x,0)).Ok,"Mehrere Beete");Finish(v);}
        Check(v.Area("sow",new(-3,0),new(4,0),"radish",1).Ok&&v.Player.Jobs.Count==2&&v.FreeSeed("radish")==0,"Überbuchung");
        v.Player.Jobs[0]=v.Player.Jobs[0] with{Density=99};
        try{ValleyStore.Encode(v);throw new Exception("Ungültige Dichte gespeichert");}catch(InvalidDataException){}
        Console.WriteLine("OK Platzbedarf · acht Kulturen, Gruppenauftrag, Pflanzenressourcen, Storno und ungültiger Auftrag");
        Console.WriteLine("OK Tagesausgabe · Nachrichten aus dem Kern, Preiswährung, Laden und unveränderte Bilanz");
    }
}
