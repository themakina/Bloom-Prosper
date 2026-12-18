using Tal;  // ↳ Importiert Tal
using Bloom;  // ↳ Importiert Bloom
static class ContinuityTests  // ↳ Definiert die Klasse ContinuityTests
{  // ↳ Beginn von ContinuityTests
    static void Check(bool success,string detail){if(!success)throw new InvalidOperationException(detail);}  // ↳ Definiert die Aktion Check
    static void Finish(Valley v){v.Advance(60);Check(!v.Busy,"Arbeit hängt");}  // ↳ Definiert die Aktion Finish
    public static void Run(){  // ↳ Definiert die Aktion Run
        // Protect the distinct desktop contracts. This is not a claim that the 3D client exposes them.
        var valley=Valley.Create(263);  // ↳ Initialisiert valley mit Valley.Create(263)
        var desktop=new Game();  // ↳ Initialisiert desktop mit ein neues Objekt vom Typ Game
        Check(valley.Game.Book.Goods.ContainsKey("apple")&&!desktop.Book.Goods.ContainsKey("apple")&&  // ↳ Prüft „Getrennte Kataloge“
              valley.Game.Book.Goods["egg"].Base==7&&!ReferenceEquals(desktop.Book.Goods["egg"],valley.Game.Book.Goods["egg"]),"Getrennte Kataloge");  // ↳ Verknüpft die Teilausdrücke mit ==
        Check(ValleyStore.Decode(ValleyStore.Encode(valley)).Game.Book.Goods.ContainsKey("apple"),"Eigenes 3D-Sortiment");  // ↳ Prüft „Eigenes 3D-Sortiment“
        string dir=Directory.CreateTempSubdirectory("bloom-archive-").FullName;  // ↳ Initialisiert dir mit Directory.CreateTempSubdirectory…
        try{  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
            var slots=new Profiles(dir);  // ↳ Initialisiert slots mit ein neues Objekt vom Typ Profiles
            Check(slots.Active==1,"Leeres Profil");  // ↳ Prüft „Leeres Profil“
            slots.Write(2,desktop.S);  // ↳ Gibt 2 aus
            string backup=slots.Export(desktop.S);  // ↳ Initialisiert backup mit slots.Export(desktop.S)
            Check(slots.Active==2&&Profiles.Read(backup).Money==desktop.S.Money,"Export in eigenem Profil");  // ↳ Prüft „Export in eigenem Profil“
        }finally{Directory.Delete(dir,true);}  // ↳ Ende von geschützter Abschnitt
        var oldWork=new Work(desktop);  // ↳ Initialisiert oldWork mit ein neues Objekt vom Typ Work
        Check(!oldWork.Acting&&!oldWork.Walking,"Ruhende Figur");  // ↳ Prüft „Ruhende Figur“
        var anchor=new Point(270,410);  // ↳ Initialisiert anchor mit ein neues Objekt vom Typ Point
        Check(GardenMap.Snap(anchor,true,anchor)==anchor&&GardenMap.Snap(anchor+new Point(77,0),false,anchor)==anchor+new Point(78,0),"Anker");  // ↳ Prüft „Anker“
        var soilTest=new Tile();soilTest.Soil.N=0;desktop.S.Options.Nutrients=true;  // ↳ Initialisiert soilTest mit ein neues Objekt vom Typ Tile
        Check(desktop.Advice(soilTest,"radish").Contains("Stickstoff"),"Nährstoffhinweis");  // ↳ Prüft „Nährstoffhinweis“
        var probe=desktop.Book.Goods.Values.First(g=>g.Days>0&&Planting.For(g,1).N>g.N);  // ↳ Initialisiert probe mit desktop.Book.Goods.Values.First(g=>g…
        string crop=desktop.Book.Goods.Single(e=>ReferenceEquals(e.Value,probe)).Key;  // ↳ Initialisiert crop mit desktop.Book.Goods.Single(e…
        soilTest.Soil.N=probe.N*(probe.Days+probe.Regrow*(probe.Cycles-1));  // ↳ Setzt soilTest.Soil.N auf probe.N*(probe.Days+probe.Regrow*(probe…
        Check(!desktop.Advice(soilTest,crop,0).Contains("Stickstoff")&&desktop.Advice(soilTest,crop,1).Contains("Stickstoff"),"Rat nach Saatdichte");  // ↳ Prüft „Rat nach Saatdichte“
        desktop.S.Calendar=4*desktop.S.Options.Length+2;  // ↳ Setzt desktop.S.Calendar auf 4*desktop.S.Options.Length+2
        desktop.SetLength(7);  // ↳ Ruft desktop.SetLength mit 7 auf
        Check(desktop.S.Year==2&&desktop.S.Date==3&&desktop.S.Stamp.Contains("Jahr 2"),"Kalenderwechsel");  // ↳ Prüft „Kalenderwechsel“
        desktop.SetLength(0);Check(desktop.S.Options.Length==7,"Ungültige Saison");  // ↳ Ruft desktop.SetLength mit 0 auf
        Console.WriteLine("OK Desktop-Bestand · Getrennte Kataloge, Profile, Export, Koordinaten, Leerlauf, Nährstoffrat und Kalender");  // ↳ Gibt "OK Desktop-Bestand · Getrennte… aus
        var pump=Valley.Create(263);pump.F.Money=200;  // ↳ Initialisiert pump mit Valley.Create(263)
        Check(pump.Player.Action=="idle"&&pump.Owner(-1)=="Zu verkaufen"&&pump.Owner(0)==pump.S.Name&&pump.Owner(1).Contains(pump.S.Village),"Eigentümer");  // ↳ Prüft „Eigentümer“
        Check(pump.Build("pump",new(0,0)).Ok,"Versuchsanlage");  // ↳ Prüft „Versuchsanlage“
        var config=pump.CurrentStation()!;  // ↳ Initialisiert config mit pump.CurrentStation()!
        Check(pump.ProgramStation(config with{Limit=65,Auto=false}).Ok,"Programm vor Rückbau");  // ↳ Prüft „Programm vor Rückbau“
        pump.S.Water.Reserve=1;  // ↳ Setzt pump.S.Water.Reserve auf 1
        Check(!pump.Dismantle(pump.Pump!.Id).Ok&&!pump.S.Water.Auto,"Wasser gegen Abriss gesichert");  // ↳ Prüft „Wasser gegen Abriss gesichert“
        pump.S.Water.Reserve=0;  // ↳ Setzt pump.S.Water.Reserve auf 0
        Check(pump.Dismantle(pump.Pump!.Id).Ok&&pump.S.Water.Program==null&&pump.S.Water.Auto&&pump.S.Water.Limit==55,"Rückbau mit Programm");  // ↳ Prüft „Rückbau mit Programm“
        Check(ValleyStore.Decode(ValleyStore.Encode(pump)).Pump==null,"Abbau nachladen");  // ↳ Prüft „Abbau nachladen“
        Console.WriteLine("OK Rückbau · Testkapital, gefüllte Tonne geschützt, leere Anlage entfernt, Programm gelöscht");  // ↳ Gibt "OK Rückbau · Testkapital,… aus
        var v=ValleyStore.Decode(File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory,"Fixtures","Aussaat0206.bloomtal")));  // ↳ Initialisiert v mit ValleyStore.Decode(File.ReadAllBytes(Path…
        Check(v.Player.Jobs.Single().Tool=="sow"&&v.FreeSeed("radish")==3,"Auftrag aus 0.2.0.6");  // ↳ Prüft „Auftrag aus 0.2.0.6“
        Finish(v);  // ↳ Ruft Finish mit v auf
        Check(v.F.Tiles.Single() is {Crop:"radish",Density:0}&&v.F.Seeds["radish"]==3,"Altauftrag einmal verbuchen");  // ↳ Prüft „Altauftrag einmal verbuchen“
        Console.WriteLine("OK Bestand · 0.2.0.6 laufende Aussaat laden, genau einmal buchen, Normabstand");  // ↳ Gibt "OK Bestand · 0.2.0.6 laufende… aus
        foreach(var g in Data.Book.Goods.Values.Where(g=>g.Days>0)){  // ↳ Verarbeitet jedes g aus Data.Book.Goods.Values.Where(g=>g.Days>0)
            var a=Planting.For(g,-1);var b=Planting.For(g);var c=Planting.For(g,1);  // ↳ Initialisiert a mit Planting.For(g,-1)
            Check(a.RowCm>0&&a.RowCm==b.RowCm&&b.RowCm==c.RowCm&&a.PitchCm>b.PitchCm&&b.PitchCm>c.PitchCm&&a.Water<b.Water&&b.Water<c.Water&&  // ↳ Prüft a.RowCm>0&&a.RowCm==b.RowCm&&b…
                b.Water==g.Water&&b.Yield==g.Yield&&b.N==g.N&&c.Water<=100&&c.Portions==2&&a.Plants<c.Plants,g.Name);  // ↳ Verknüpft die Teilausdrücke mit ==
        }  // ↳ Ende von Schleife über Data.Book.Goods.Values.Where…
        foreach(int d in new[]{-1,0,1}){  // ↳ Verarbeitet jedes d aus new[]{-1,0,1}
            v=Valley.Create(263);  // ↳ Setzt v auf Valley.Create(263)
            var p=Planting.For(Data.Book.Goods["radish"],d);  // ↳ Initialisiert p mit Planting.For(Data.Book.Goods["radish"],d)
            Cell at=new(0,0);  // ↳ Initialisiert at mit eine neue Instanz mit (0,0)
            Check(v.Order("hoe",at).Ok,"Beet");Finish(v);  // ↳ Prüft „Beet“
            Check(!v.Order("sow",at,"radish",4).Ok,"Ungültige Dichte");  // ↳ Prüft „Ungültige Dichte“
            Check(v.Order("sow",at,"radish",d).Ok&&v.FreeSeed("radish")==4-p.Portions,"Vormerkung");  // ↳ Prüft „Vormerkung“
            Check(Valley.Length(v.Player.Jobs.Single())==Valley.Duration("sow")*(1+d*.25),"Dauer nach Saatdichte");  // ↳ Prüft „Dauer nach Saatdichte“
            v.Cancel(false);  // ↳ Ruft v.Cancel mit false auf
            Check(v.FreeSeed("radish")==4&&v.F.Seeds["radish"]==4,"Storno");  // ↳ Prüft „Storno“
            Check(v.Group([v.At(at)!.Id]).Ok&&v.GroupOrder(v.S.Zones[0].Id,"sow",d).Ok,"Zone");  // ↳ Prüft „Zone“
            v=ValleyStore.Decode(ValleyStore.Encode(v));Finish(v);  // ↳ Setzt v auf ValleyStore.Decode(ValleyStore.Encode(v))
            var t=v.F.Tiles.Single();  // ↳ Initialisiert t mit den eindeutigen Treffer aus v.F.Tiles
            var intact=ValleyStore.Encode(v);  // ↳ Initialisiert intact mit ValleyStore.Encode(v)
            t.Density=-3;  // ↳ Setzt t.Density auf -3
            try{ValleyStore.Encode(v);throw new Exception("Ungültige Pflanzdichte gespeichert");}catch(InvalidDataException){}  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
            t.Density=d;  // ↳ Setzt t.Density auf d
            Check(intact.SequenceEqual(ValleyStore.Encode(v)),"Wiederhergestellte Dichte");  // ↳ Prüft „Wiederhergestellte Dichte“
            Check(t.Density==d&&v.F.Seeds["radish"]==4-p.Portions&&v.FarmAdvice().Site==t.Id,"Vollzug");  // ↳ Prüft „Vollzug“
            t.Soil.Moisture=p.Water-1;  // ↳ Setzt t.Soil.Moisture auf p.Water-1
            Check(!v.Game.Wet(t)&&v.S.Water.Need(t)>0,"Gießschwelle");  // ↳ Prüft „Gießschwelle“
            t.Soil.Moisture=100;int nitrogen=t.Soil.N;  // ↳ Setzt t.Soil.Moisture auf 100
            v.F.Forecast="sun";Check(v.Finish().Ok,"Tagesabschluss");  // ↳ Setzt v.F.Forecast auf "sun"
            Check(t.Age==1&&t.Soil.Moisture==100-p.Water&&t.Soil.N==nitrogen-p.N,"Bodenbilanz");  // ↳ Prüft „Bodenbilanz“
            var snapshot=ValleyStore.Encode(v);var news=v.Edition().ToArray();  // ↳ Initialisiert snapshot mit ValleyStore.Encode(v)
            Check(news.Length>=2&&news.All(x=>!x.Contains("Münzen"))&&news.SequenceEqual(ValleyStore.Decode(snapshot).Edition())  // ↳ Prüft „Ausgabe bei Laden“
                &&snapshot.SequenceEqual(ValleyStore.Encode(v)),"Ausgabe bei Laden");  // ↳ Ergänzt die Argumente von Check
            t.Soil.Moisture=100;Check(v.Finish().Ok&&t.Ready,"Reife");  // ↳ Setzt t.Soil.Moisture auf 100
            Check(v.Order("harvest",at).Ok,"Ernte");Finish(v);  // ↳ Prüft „Ernte“
            v=ValleyStore.Decode(ValleyStore.Encode(v));  // ↳ Setzt v auf ValleyStore.Decode(ValleyStore.Encode(v))
            Check(v.S.Lots.Single().Q==(d==1?0:1),"Qualitätsabzug");  // ↳ Prüft „Qualitätsabzug“
            Check(v.Stock==p.Yield&&v.S.Lots.Single().N==v.Stock&&v.F.Log.Harvest["radish"]==v.Stock&&v.F.Tiles.Single().Density==0,"Erntemenge");  // ↳ Prüft „Erntemenge“
            Console.WriteLine($"OK Saat {d} · {p.Plants} Plätze · {p.Portions} Saat · {p.Water} Wasser · Ernte {v.Stock} · Güte {v.S.Lots.Single().Q}");  // ↳ Gibt $"OK Saat {d} · {p.Plants}… aus
        }  // ↳ Ende von Schleife über new[]{-1,0,1}
        v=Valley.Create(263);  // ↳ Setzt v auf Valley.Create(263)
        foreach (var x in new[]{0,3,-3}){Check(v.Order("hoe",new(x,0)).Ok,"Mehrere Beete");Finish(v);}  // ↳ Verarbeitet jedes x aus new[]{0,3,-3}
        Check(v.Area("sow",new(-3,0),new(4,0),"radish",1).Ok&&v.Player.Jobs.Count==2&&v.FreeSeed("radish")==0,"Überbuchung");  // ↳ Prüft „Überbuchung“
        v.Player.Jobs[0]=v.Player.Jobs[0] with{Density=99};  // ↳ Setzt v.Player.Jobs[0] auf eine Kopie von v.Player.Jobs[0] mit angepassten Werten
        try{ValleyStore.Encode(v);throw new Exception("Ungültige Dichte gespeichert");}catch(InvalidDataException){}  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
        Console.WriteLine("OK Platzbedarf · acht Kulturen, Gruppenauftrag, Pflanzenressourcen, Storno und ungültiger Auftrag");  // ↳ Gibt "OK Platzbedarf · acht Kulturen,… aus
        Console.WriteLine("OK Tagesausgabe · Nachrichten aus dem Kern, Preiswährung, Laden und unveränderte Bilanz");  // ↳ Gibt "OK Tagesausgabe · Nachrichten… aus
    }  // ↳ Ende von Run
}  // ↳ Ende von ContinuityTests
