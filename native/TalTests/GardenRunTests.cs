using Tal;
using Bloom;

public static class GardenRunTests
{
    static void Check(bool ok,string detail){if(!ok)throw new Exception("Gartenroute · "+detail);}
    static void Do(Result r)=>Check(r.Ok,r.Message);
    static GardenRun Draft(Valley v)=>GardenRun.Begin(v)??throw new Exception("Entwurf fehlt");
    static (double metres,double minutes) Finish(Valley v,GardenRun q){
        double m=v.Player.Metres,t=v.F.Minutes;
        decimal filled=v.S.Water.Well;
        for(int i=0;v.Busy&&i<20000;i++)v.Advance(.05);
        Check(!v.Busy,"Aufträge blockiert");
        m=v.Player.Metres-m;t=v.F.Minutes-t;
        Check(Math.Abs(q.Metres-m)<1e-5,$"Weg {m} / {q.Metres}");
        Check(Math.Abs(q.Minutes-t)<.11*(q.Stops.Count+1+q.Stops.Count(x=>x.Draw>0)),$"Zeit {t} / {q.Minutes}");
        Check(filled-v.S.Water.Well==q.Stops.Sum(x=>x.Draw),"Brunnen");
        return(m,t);
    }
    static void WaterPlans(byte[] dry){
        var v=ValleyStore.Decode(dry);
        var q=Draft(v);
        var area=ValleyStore.Decode(dry);
        area.Cancel();
        Check(!area.Area("water",new(-8,0),new(8,5),"",0,101).Ok&&!area.Busy,"Flächenziel");
        Do(area.Area("water",new(-8,0),new(8,5),"",0,0));
        Check(area.Player.Jobs.Count==3&&area.Player.Jobs.All(j=>j.WaterTarget==0),"Flächendosis");
        Finish(area,Draft(area));
        Check(area.S.Water.Total==15&&area.F.Tiles.Where(t=>t.Crop!="").All(area.Game.Wet),"15 Liter reichen dreimal");
        Check(q.HasWatering&&q.Stops.Count==3&&q.Stops.All(r=>r.Applied==10),"Legacy-Reserve");
        Check(!q.SetWaterTarget(-1)&&!q.SetWaterTarget(101)&&!q.SetWaterTarget(40,3)&&!q.Changed,"Zielgrenzen");
        Check(q.SetWaterTarget(0)&&q.SetWaterTarget(71,1),"Gruppe und Einzelbeet");
        Check(q.Stops.Select(s=>s.Applied).SequenceEqual(new decimal[]{5,8,5})&&q.Supplied==3,"Radieschen 45 %, ganze Liter");
        Check(v.Player.Jobs.All(j=>j.WaterTarget==null)&&v.S.Water.Total==0,"Entwurf bucht nicht");
        Do(q.Apply(v));
        v=ValleyStore.Decode(ValleyStore.Encode(v));
        Check(v.Player.Jobs[1].WaterTarget==71&&!q.Apply(v).Ok,"Ziele im Spielstand");
        var ids=v.Player.Jobs.Select(j=>j.Id).ToArray();
        Finish(v,Draft(v));
        Check(v.S.Water.Total==18&&v.S.Water.Can+v.S.Water.Well==54&&
            ids.Select(id=>v.F.Find(id)!.Soil.Moisture).SequenceEqual(new[]{50,80,50}),"Vorrat und Teilmengen");
        v=ValleyStore.Decode(dry);
        v.S.Water.Well=6;
        v.F.Find(ids[1])!.Soil.Moisture=24;
        v.F.Find(ids[2])!.Soil.Moisture=15;
        q=Draft(v);
        Check(q.Supplied==1&&q.Ration()&&q.Supplied==2&&q.Missing==0&&
            q.Stops.Select(r=>r.Job.Id).SequenceEqual(ids.Skip(1)),"zwei vollständige Gaben statt einer");
        Do(q.Apply(v));
        v=ValleyStore.Decode(ValleyStore.Encode(v));
        Finish(v,Draft(v));
        Check(v.S.Water.Total==6&&v.S.Water.Well==0&&v.S.Water.Can==0&&
            ids.Select(id=>v.F.Find(id)!.Soil.Moisture).SequenceEqual(new[]{0,54,45}),"Sechs-Liter-Runde");
        v=ValleyStore.Decode(dry);
        v.S.Water.Well=2;
        q=Draft(v);
        Check(!q.Ration()&&!q.Changed,"keine leere Sparrunde");
        v.S.Water.Well=10;
        Check(!q.SetWaterTarget(55),"veraltete Wassermenge");
        v.F.Minutes=1439;Check(!Draft(v).Ration(),"kein Kürzen über Mitternacht");
        v=ValleyStore.Decode(dry);v.S.Water.Fill();v.Advance(.05);
        q=Draft(v);
        Check(!q.CanDose(0)&&!q.SetWaterTarget(0,0)&&q.SetWaterTarget(0)&&q.Stops[0].Applied==10,"laufende Gabe geschützt");
        Do(q.Apply(v));
        v=ValleyStore.Decode(ValleyStore.Encode(v));
        Finish(v,Draft(v));
        Check(v.S.Water.Total==20,"angefangene Route nach Laden");
        foreach(int bad in new[]{-1,100,int.MaxValue}){
            v=ValleyStore.Decode(dry);
            v.Player.Jobs[0]=v.Player.Jobs[0] with{WaterTarget=bad};
            try{ValleyStore.Encode(v);Check(false,"ungültiges Ziel angenommen");}catch(InvalidDataException){}
        }
        v=ValleyStore.Decode(dry);
        v.Player.Jobs[0]=new TaskOrder("fill",v.Well.Door,v.Well.Id){WaterTarget=0};
        try{ValleyStore.Encode(v);Check(false,"Ziel am Brunnen angenommen");}catch(InvalidDataException){}
        Console.WriteLine("OK Gießplan · 30 → 18 l · bei 6 l zwei statt ein Beet · Restweg · Grenzen · Spielstand");
    }
    public static void Run(){
        var v=Valley.Create(263);
        Check(!GardenRun.Suitable(v),"leerer Plan");
        Cell[] beds=[new(7,4),new(-8,0),new(6,0),new(-8,4)];
        foreach(var at in beds)Do(v.Order("hoe",at));
        var save=ValleyStore.Encode(v);
        var q=Draft(v);
        Check(!q.Apply(v).Ok&&q.Suggest()&&q.Minutes<q.InitialMinutes,"Vorschlag");
        Check(ValleyStore.Encode(v).SequenceEqual(save),"reine Vorschau");
        var old=ValleyStore.Decode(save);
        Check(!q.Apply(old).Ok,"Profilbindung");
        var before=Finish(old,Draft(old));
        Do(q.Apply(v));Check(!q.Apply(v).Ok&&!q.Omit(0),"kein erneutes Anwenden");
        var after=Finish(v,q);
        Check(after.minutes<before.minutes&&v.F.Tiles.Count==4&&old.F.Tiles.Count==4&&old.F.Money==v.F.Money,"gleiche Arbeit");
        Console.WriteLine(FormattableString.Invariant($"OK Gartenroute · vier Beete · {before.metres:F2} m / {before.minutes:F2} min → {after.metres:F2} m / {after.minutes:F2} min"));
        foreach(var at in beds)Do(v.Order("sow",at,"radish"));
        var stale=Draft(v);
        Check(stale.Omit(1)&&v.FreeSeed("radish")==0,"Saat bleibt bis zur Übernahme reserviert");
        v.Advance(.16);
        Check(!stale.Apply(v).Ok,"veraltete Bestätigung");
        q=Draft(v);
        var step=v.Player.Next;double fraction=v.Player.Alpha;
        Check(step!=null&&!q.Swap(0,1)&&!q.Omit(0)&&q.Swap(1,2)&&q.Omit(3),"erster Schritt geschützt");
        Do(q.Apply(v));
        Check(step==v.Player.Next&&fraction==v.Player.Alpha&&v.FreeSeed("radish")==1,"Freigabe einer Portion");
        v=ValleyStore.Decode(ValleyStore.Encode(v));Finish(v,Draft(v));
        Check(v.F.Seeds["radish"]==1&&v.F.Tiles.Count(t=>t.Crop!="")==3,"drei Buchungen");
        foreach(var at in beds.Take(3))Do(v.Order("water",at));
        var dry=ValleyStore.Encode(v);
        WaterPlans(dry);
        q=Draft(v);
        Check(q.Stops.Sum(x=>x.Draw)>0&&q.Stops.Any(x=>x.Detour>0)&&q.Missing==0,"Umweg");
        decimal litres=q.Stops.Sum(x=>x.Applied);
        Finish(v,q);
        Check(v.S.Water.Total==litres&&v.S.Water.Can+v.S.Water.Well==72-litres,"Bilanz");
        v=ValleyStore.Decode(dry);
        v.S.Water.Well=3;
        q=Draft(v);
        Check(q.Missing==litres-3&&!q.CanSuggest&&!q.Suggest(),"Wassermangel");
        Finish(v,q);Check(v.S.Water.Total==3&&v.S.Water.Can==0,"kein Gratiswasser");
        v=ValleyStore.Decode(save);
        for(int i=0;v.Player.Work==0&&i<1000;i++)v.Advance(.04);
        double work=v.Player.Work;q=Draft(v);
        Check(work>0&&q.Swap(1,2)&&!q.Swap(1,0),"Arbeit geschützt");
        Do(q.Apply(v));Check(v.Player.Work==work,"Arbeitsfortschritt");
        Finish(v,q);
        v=ValleyStore.Decode(save);v.F.Minutes=1439;
        Check(Draft(v).CrossesNight&&!Draft(v).CanSuggest,"Tagesgrenze");
        v=Valley.Create(263);
        Do(v.Order("walk",new(0,0)));
        Check(GardenRun.Begin(v)==null,"kein Eingriff in fremde Prozesse");
        v=Valley.Create(263);
        Do(v.Order("hoe",new(2,2)));Do(v.Order("fill",v.Well.Door));Do(v.Order("hoe",new(4,4)));
        q=Draft(v);
        Check(!q.Swap(0,1)&&!q.Swap(0,2)&&!q.CanSuggest&&!q.Omit(-1)&&!q.Omit(3),"Arbeitsgrenzen");
        v=Valley.Create(263);
        for(int z=0;z<=10;z+=2)for(int x=-10;x<=8;x+=2)Do(v.Order("hoe",new(x,z)));
        var full=ValleyStore.Encode(v);
        var timer=System.Diagnostics.Stopwatch.StartNew();
        var run=Draft(v);
        Check(run.CanSuggest&&run.Suggest()&&run.Stops.Count==60,"langer Plan");
        timer.Stop();
        Check(ValleyStore.Encode(v).SequenceEqual(full)&&run.Stops.Select(x=>x.Job.Goal).Distinct().Count()==60,"große Vorschau");
        Console.WriteLine(FormattableString.Invariant($"OK Routenvergleich · 60 Beete · {run.InitialMinutes:F1} → {run.Minutes:F1} min · Vorschau und Vorschlag {timer.Elapsed.TotalMilliseconds:F2} ms"));
        Console.WriteLine("OK Arbeitsfolge · Teilweg, laufende Arbeit, Saatfreigabe, Profilwechsel, Brunnenumwege, Wassermangel und Tagesgrenze");
    }
}
