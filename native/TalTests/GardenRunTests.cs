using Tal;  // ↳ Importiert Tal
using Bloom;  // ↳ Importiert Bloom

public static class GardenRunTests  // ↳ Definiert die Klasse GardenRunTests
{  // ↳ Beginn von GardenRunTests
    static void Check(bool ok,string detail){if(!ok)throw new Exception("Gartenroute · "+detail);}  // ↳ Definiert die Aktion Check
    static void Do(Result r)=>Check(r.Ok,r.Message);  // ↳ Do liefert Check(r.Ok,r.Message)
    static GardenRun Draft(Valley v)=>GardenRun.Begin(v)??throw new Exception("Entwurf fehlt");  // ↳ Draft liefert GardenRun.Begin(v) oder ersatzweise throw new Exception…
    static (double metres,double minutes) Finish(Valley v,GardenRun q){  // ↳ Definiert Finish mit Rückgabetyp (double metres,double minutes)
        double m=v.Player.Metres,t=v.F.Minutes;  // ↳ Legt m, t vom Typ double an
        decimal filled=v.S.Water.Well;  // ↳ Initialisiert filled mit v.S.Water.Well
        for(int i=0;v.Busy&&i<20000;i++)v.Advance(.05);  // ↳ Wiederholt den Schritt, solange v.Busy&&i<20000
        Check(!v.Busy,"Aufträge blockiert");  // ↳ Prüft „Aufträge blockiert“
        m=v.Player.Metres-m;t=v.F.Minutes-t;  // ↳ Setzt m auf v.Player.Metres-m
        Check(Math.Abs(q.Metres-m)<1e-5,$"Weg {m} / {q.Metres}");  // ↳ Prüft Math.Abs(q.Metres-m)<1e-5
        Check(Math.Abs(q.Minutes-t)<.11*(q.Stops.Count+1+q.Stops.Count(x=>x.Draw>0)),$"Zeit {t} / {q.Minutes}");  // ↳ Prüft Math.Abs(q.Minutes-t)<.11*(q…
        Check(filled-v.S.Water.Well==q.Stops.Sum(x=>x.Draw),"Brunnen");  // ↳ Prüft „Brunnen“
        return(m,t);  // ↳ Liefert (m,t)
    }  // ↳ Ende von Finish
    static void WaterPlans(byte[] dry){  // ↳ Definiert die Aktion WaterPlans
        var v=ValleyStore.Decode(dry);  // ↳ Initialisiert v mit ValleyStore.Decode(dry)
        var q=Draft(v);  // ↳ Initialisiert q mit Draft(v)
        var area=ValleyStore.Decode(dry);  // ↳ Initialisiert area mit ValleyStore.Decode(dry)
        area.Cancel();  // ↳ Ruft area.Cancel auf
        Check(!area.Area("water",new(-8,0),new(8,5),"",0,101).Ok&&!area.Busy,"Flächenziel");  // ↳ Prüft „Flächenziel“
        Do(area.Area("water",new(-8,0),new(8,5),"",0,0));  // ↳ Ruft Do auf
        Check(area.Player.Jobs.Count==3&&area.Player.Jobs.All(j=>j.WaterTarget==0),"Flächendosis");  // ↳ Prüft „Flächendosis“
        Finish(area,Draft(area));  // ↳ Ruft Finish auf
        Check(area.S.Water.Total==15&&area.F.Tiles.Where(t=>t.Crop!="").All(area.Game.Wet),"15 Liter reichen dreimal");  // ↳ Prüft „15 Liter reichen dreimal“
        Check(q.HasWatering&&q.Stops.Count==3&&q.Stops.All(r=>r.Applied==10),"Legacy-Reserve");  // ↳ Prüft „Legacy-Reserve“
        Check(!q.SetWaterTarget(-1)&&!q.SetWaterTarget(101)&&!q.SetWaterTarget(40,3)&&!q.Changed,"Zielgrenzen");  // ↳ Prüft „Zielgrenzen“
        Check(q.SetWaterTarget(0)&&q.SetWaterTarget(71,1),"Gruppe und Einzelbeet");  // ↳ Prüft „Gruppe und Einzelbeet“
        Check(q.Stops.Select(s=>s.Applied).SequenceEqual(new decimal[]{5,8,5})&&q.Supplied==3,"Radieschen 45 %, ganze Liter");  // ↳ Prüft „Radieschen 45 %, ganze Liter“
        Check(v.Player.Jobs.All(j=>j.WaterTarget==null)&&v.S.Water.Total==0,"Entwurf bucht nicht");  // ↳ Prüft „Entwurf bucht nicht“
        Do(q.Apply(v));  // ↳ Ruft Do mit q.Apply(v) auf
        v=ValleyStore.Decode(ValleyStore.Encode(v));  // ↳ Setzt v auf ValleyStore.Decode(ValleyStore.Encode(v))
        Check(v.Player.Jobs[1].WaterTarget==71&&!q.Apply(v).Ok,"Ziele im Spielstand");  // ↳ Prüft „Ziele im Spielstand“
        var ids=v.Player.Jobs.Select(j=>j.Id).ToArray();  // ↳ Initialisiert ids mit ein Array aus v.Player.Jobs.Select(j=>j.Id)
        Finish(v,Draft(v));  // ↳ Ruft Finish auf
        Check(v.S.Water.Total==18&&v.S.Water.Can+v.S.Water.Well==54&&  // ↳ Prüft „Vorrat und Teilmengen“
            ids.Select(id=>v.F.Find(id)!.Soil.Moisture).SequenceEqual(new[]{50,80,50}),"Vorrat und Teilmengen");  // ↳ Ruft SequenceEqual mit new[]{50,80,50} auf
        v=ValleyStore.Decode(dry);  // ↳ Setzt v auf ValleyStore.Decode(dry)
        v.S.Water.Well=6;  // ↳ Setzt v.S.Water.Well auf 6
        v.F.Find(ids[1])!.Soil.Moisture=24;  // ↳ Setzt v.F.Find(ids[1])!.Soil… auf 24
        v.F.Find(ids[2])!.Soil.Moisture=15;  // ↳ Setzt v.F.Find(ids[2])!.Soil… auf 15
        q=Draft(v);  // ↳ Setzt q auf Draft(v)
        Check(q.Supplied==1&&q.Ration()&&q.Supplied==2&&q.Missing==0&&  // ↳ Prüft „zwei vollständige Gaben statt einer“
            q.Stops.Select(r=>r.Job.Id).SequenceEqual(ids.Skip(1)),"zwei vollständige Gaben statt einer");  // ↳ Ruft SequenceEqual mit ids.Skip(1) auf
        Do(q.Apply(v));  // ↳ Ruft Do mit q.Apply(v) auf
        v=ValleyStore.Decode(ValleyStore.Encode(v));  // ↳ Setzt v auf ValleyStore.Decode(ValleyStore.Encode(v))
        Finish(v,Draft(v));  // ↳ Ruft Finish auf
        Check(v.S.Water.Total==6&&v.S.Water.Well==0&&v.S.Water.Can==0&&  // ↳ Prüft „Sechs-Liter-Runde“
            ids.Select(id=>v.F.Find(id)!.Soil.Moisture).SequenceEqual(new[]{0,54,45}),"Sechs-Liter-Runde");  // ↳ Ruft SequenceEqual mit new[]{0,54,45} auf
        v=ValleyStore.Decode(dry);  // ↳ Setzt v auf ValleyStore.Decode(dry)
        v.S.Water.Well=2;  // ↳ Setzt v.S.Water.Well auf 2
        q=Draft(v);  // ↳ Setzt q auf Draft(v)
        Check(!q.Ration()&&!q.Changed,"keine leere Sparrunde");  // ↳ Prüft „keine leere Sparrunde“
        v.S.Water.Well=10;  // ↳ Setzt v.S.Water.Well auf 10
        Check(!q.SetWaterTarget(55),"veraltete Wassermenge");  // ↳ Prüft „veraltete Wassermenge“
        v.F.Minutes=1439;Check(!Draft(v).Ration(),"kein Kürzen über Mitternacht");  // ↳ Setzt v.F.Minutes auf 1439
        v=ValleyStore.Decode(dry);v.S.Water.Fill();v.Advance(.05);  // ↳ Setzt v auf ValleyStore.Decode(dry)
        q=Draft(v);  // ↳ Setzt q auf Draft(v)
        Check(!q.CanDose(0)&&!q.SetWaterTarget(0,0)&&q.SetWaterTarget(0)&&q.Stops[0].Applied==10,"laufende Gabe geschützt");  // ↳ Prüft „laufende Gabe geschützt“
        Do(q.Apply(v));  // ↳ Ruft Do mit q.Apply(v) auf
        v=ValleyStore.Decode(ValleyStore.Encode(v));  // ↳ Setzt v auf ValleyStore.Decode(ValleyStore.Encode(v))
        Finish(v,Draft(v));  // ↳ Ruft Finish auf
        Check(v.S.Water.Total==20,"angefangene Route nach Laden");  // ↳ Prüft „angefangene Route nach Laden“
        foreach(int bad in new[]{-1,100,int.MaxValue}){  // ↳ Verarbeitet jedes bad aus new[]{-1,100,int.MaxValue}
            v=ValleyStore.Decode(dry);  // ↳ Setzt v auf ValleyStore.Decode(dry)
            v.Player.Jobs[0]=v.Player.Jobs[0] with{WaterTarget=bad};  // ↳ Setzt v.Player.Jobs[0] auf eine Kopie von v.Player.Jobs[0] mit angepassten Werten
            try{ValleyStore.Encode(v);Check(false,"ungültiges Ziel angenommen");}catch(InvalidDataException){}  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
        }  // ↳ Ende von Schleife über new[]{-1,100,int.MaxValue}
        v=ValleyStore.Decode(dry);  // ↳ Setzt v auf ValleyStore.Decode(dry)
        v.Player.Jobs[0]=new TaskOrder("fill",v.Well.Door,v.Well.Id){WaterTarget=0};  // ↳ Setzt v.Player.Jobs[0] auf ein neues Objekt vom Typ TaskOrder
        try{ValleyStore.Encode(v);Check(false,"Ziel am Brunnen angenommen");}catch(InvalidDataException){}  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
        Console.WriteLine("OK Gießplan · 30 → 18 l · bei 6 l zwei statt ein Beet · Restweg · Grenzen · Spielstand");  // ↳ Gibt "OK Gießplan · 30 → 18 l · bei 6… aus
    }  // ↳ Ende von WaterPlans
    public static void Run(){  // ↳ Definiert die Aktion Run
        var v=Valley.Create(263);  // ↳ Initialisiert v mit Valley.Create(263)
        Check(!GardenRun.Suitable(v),"leerer Plan");  // ↳ Prüft „leerer Plan“
        Cell[] beds=[new(7,4),new(-8,0),new(6,0),new(-8,4)];  // ↳ Initialisiert beds mit [new(7,4),new(-8,0),new(6,0),new(-8,4)]
        foreach(var at in beds)Do(v.Order("hoe",at));  // ↳ Verarbeitet jedes at aus beds
        var save=ValleyStore.Encode(v);  // ↳ Initialisiert save mit ValleyStore.Encode(v)
        var q=Draft(v);  // ↳ Initialisiert q mit Draft(v)
        Check(!q.Apply(v).Ok&&q.Suggest()&&q.Minutes<q.InitialMinutes,"Vorschlag");  // ↳ Prüft „Vorschlag“
        Check(ValleyStore.Encode(v).SequenceEqual(save),"reine Vorschau");  // ↳ Prüft „reine Vorschau“
        var old=ValleyStore.Decode(save);  // ↳ Initialisiert old mit ValleyStore.Decode(save)
        Check(!q.Apply(old).Ok,"Profilbindung");  // ↳ Prüft „Profilbindung“
        var before=Finish(old,Draft(old));  // ↳ Initialisiert before mit Finish(old,Draft(old))
        Do(q.Apply(v));Check(!q.Apply(v).Ok&&!q.Omit(0),"kein erneutes Anwenden");  // ↳ Ruft Do mit q.Apply(v) auf
        var after=Finish(v,q);  // ↳ Initialisiert after mit Finish(v,q)
        Check(after.minutes<before.minutes&&v.F.Tiles.Count==4&&old.F.Tiles.Count==4&&old.F.Money==v.F.Money,"gleiche Arbeit");  // ↳ Prüft „gleiche Arbeit“
        Console.WriteLine(FormattableString.Invariant($"OK Gartenroute · vier Beete · {before.metres:F2} m / {before.minutes:F2} min → {after.metres:F2} m / {after.minutes:F2} min"));  // ↳ Gibt FormattableString.Invariant($"OK… aus
        foreach(var at in beds)Do(v.Order("sow",at,"radish"));  // ↳ Verarbeitet jedes at aus beds
        var stale=Draft(v);  // ↳ Initialisiert stale mit Draft(v)
        Check(stale.Omit(1)&&v.FreeSeed("radish")==0,"Saat bleibt bis zur Übernahme reserviert");  // ↳ Prüft „Saat bleibt bis zur Übernahme reserviert“
        v.Advance(.16);  // ↳ Rückt die Simulation um .16 vor
        Check(!stale.Apply(v).Ok,"veraltete Bestätigung");  // ↳ Prüft „veraltete Bestätigung“
        q=Draft(v);  // ↳ Setzt q auf Draft(v)
        var step=v.Player.Next;double fraction=v.Player.Alpha;  // ↳ Initialisiert step mit v.Player.Next
        Check(step!=null&&!q.Swap(0,1)&&!q.Omit(0)&&q.Swap(1,2)&&q.Omit(3),"erster Schritt geschützt");  // ↳ Prüft „erster Schritt geschützt“
        Do(q.Apply(v));  // ↳ Ruft Do mit q.Apply(v) auf
        Check(step==v.Player.Next&&fraction==v.Player.Alpha&&v.FreeSeed("radish")==1,"Freigabe einer Portion");  // ↳ Prüft „Freigabe einer Portion“
        v=ValleyStore.Decode(ValleyStore.Encode(v));Finish(v,Draft(v));  // ↳ Setzt v auf ValleyStore.Decode(ValleyStore.Encode(v))
        Check(v.F.Seeds["radish"]==1&&v.F.Tiles.Count(t=>t.Crop!="")==3,"drei Buchungen");  // ↳ Prüft „drei Buchungen“
        foreach(var at in beds.Take(3))Do(v.Order("water",at));  // ↳ Verarbeitet jedes at aus beds.Take(3)
        var dry=ValleyStore.Encode(v);  // ↳ Initialisiert dry mit ValleyStore.Encode(v)
        WaterPlans(dry);  // ↳ Ruft WaterPlans mit dry auf
        q=Draft(v);  // ↳ Setzt q auf Draft(v)
        Check(q.Stops.Sum(x=>x.Draw)>0&&q.Stops.Any(x=>x.Detour>0)&&q.Missing==0,"Umweg");  // ↳ Prüft „Umweg“
        decimal litres=q.Stops.Sum(x=>x.Applied);  // ↳ Initialisiert litres mit die Summe für q.Stops
        Finish(v,q);  // ↳ Ruft Finish auf
        Check(v.S.Water.Total==litres&&v.S.Water.Can+v.S.Water.Well==72-litres,"Bilanz");  // ↳ Prüft „Bilanz“
        v=ValleyStore.Decode(dry);  // ↳ Setzt v auf ValleyStore.Decode(dry)
        v.S.Water.Well=3;  // ↳ Setzt v.S.Water.Well auf 3
        q=Draft(v);  // ↳ Setzt q auf Draft(v)
        Check(q.Missing==litres-3&&!q.CanSuggest&&!q.Suggest(),"Wassermangel");  // ↳ Prüft „Wassermangel“
        Finish(v,q);Check(v.S.Water.Total==3&&v.S.Water.Can==0,"kein Gratiswasser");  // ↳ Ruft Finish auf
        Proven.Mark(ContentProof.Well,"netz.well");  // ↳ BP-115.07 · Umweg zum Brunnen, Wasserbilanz und kein Wasser über den Vorrat hinaus.
        v=ValleyStore.Decode(save);  // ↳ Setzt v auf ValleyStore.Decode(save)
        for(int i=0;v.Player.Work==0&&i<1000;i++)v.Advance(.04);  // ↳ Wiederholt den Schritt, solange v.Player.Work==0&&i<1000
        double work=v.Player.Work;q=Draft(v);  // ↳ Initialisiert work mit v.Player.Work
        Check(work>0&&q.Swap(1,2)&&!q.Swap(1,0),"Arbeit geschützt");  // ↳ Prüft „Arbeit geschützt“
        Do(q.Apply(v));Check(v.Player.Work==work,"Arbeitsfortschritt");  // ↳ Ruft Do mit q.Apply(v) auf
        Finish(v,q);  // ↳ Ruft Finish auf
        v=ValleyStore.Decode(save);v.F.Minutes=1439;  // ↳ Setzt v auf ValleyStore.Decode(save)
        Check(Draft(v).CrossesNight&&!Draft(v).CanSuggest,"Tagesgrenze");  // ↳ Prüft „Tagesgrenze“
        v=Valley.Create(263);  // ↳ Setzt v auf Valley.Create(263)
        Do(v.Order("walk",new(0,0)));  // ↳ Ruft Do auf
        Check(GardenRun.Begin(v)==null,"kein Eingriff in fremde Prozesse");  // ↳ Prüft „kein Eingriff in fremde Prozesse“
        v=Valley.Create(263);  // ↳ Setzt v auf Valley.Create(263)
        Do(v.Order("hoe",new(2,2)));Do(v.Order("fill",v.Well.Door));Do(v.Order("hoe",new(4,4)));  // ↳ Ruft Do auf
        q=Draft(v);  // ↳ Setzt q auf Draft(v)
        Check(!q.Swap(0,1)&&!q.Swap(0,2)&&!q.CanSuggest&&!q.Omit(-1)&&!q.Omit(3),"Arbeitsgrenzen");  // ↳ Prüft „Arbeitsgrenzen“
        v=Valley.Create(263);  // ↳ Setzt v auf Valley.Create(263)
        for(int z=0;z<=10;z+=2)for(int x=-10;x<=8;x+=2)Do(v.Order("hoe",new(x,z)));  // ↳ Wiederholt den Schritt, solange z<=10
        var full=ValleyStore.Encode(v);  // ↳ Initialisiert full mit ValleyStore.Encode(v)
        var timer=System.Diagnostics.Stopwatch.StartNew();  // ↳ Initialisiert timer mit System.Diagnostics.Stopwatch.StartNew()
        var run=Draft(v);  // ↳ Initialisiert run mit Draft(v)
        Check(run.CanSuggest&&run.Suggest()&&run.Stops.Count==60,"langer Plan");  // ↳ Prüft „langer Plan“
        timer.Stop();  // ↳ Ruft timer.Stop auf
        Check(ValleyStore.Encode(v).SequenceEqual(full)&&run.Stops.Select(x=>x.Job.Goal).Distinct().Count()==60,"große Vorschau");  // ↳ Prüft „große Vorschau“
        Console.WriteLine(FormattableString.Invariant($"OK Routenvergleich · 60 Beete · {run.InitialMinutes:F1} → {run.Minutes:F1} min · Vorschau und Vorschlag {timer.Elapsed.TotalMilliseconds:F2} ms"));  // ↳ Gibt FormattableString.Invariant($"OK… aus
        Console.WriteLine("OK Arbeitsfolge · Teilweg, laufende Arbeit, Saatfreigabe, Profilwechsel, Brunnenumwege, Wassermangel und Tagesgrenze");  // ↳ Gibt "OK Arbeitsfolge · Teilweg,… aus
        Console.WriteLine($"OK TESTNACHWEIS BRUNNEN · {Proven.Settle(ContentProof.Well)} Katalogkarte mit Umweg, Wasserbilanz, Wassermangel und Laden");  // ↳ Vergleicht Nachweis und Durchlauf der Gießprobe.
    }  // ↳ Ende von Run
}  // ↳ Ende von GardenRunTests
