using Tal;
using Bloom;

// Betriebsübersicht (BP-106.02): jede Zeile stammt aus der Rechnung ihres Bereichs, die Übersicht
// verändert nichts, und ein geladener Hof zeigt dieselben Zeilen.
static class OverviewTests
{
    static void Check(bool ok,string detail){if(!ok)throw new Exception("Betriebsübersicht · "+detail);}

    static void Same(Valley v,string when,bool reload=true){
        var lines=v.Overview();
        Check(lines.Select(l=>l.Key).SequenceEqual(new[]{"cash","water","plants","staff","tasks","freight","store","harvest","weather"}),"Zeilen "+when);
        Check(lines.All(l=>l.Level is >=0 and <=3&&l.Title!=""&&l.Value!=""&&l.Cause!=""&&v.OverviewTarget(l.Target)),"Stufe oder Ziel "+when);
        var by=lines.ToDictionary(l=>l.Key);
        Check(by["cash"].Value==Euro.Show(v.F.Money)&&(by["cash"].Level==3)==(v.Forecast().Short!=null),"Kasse "+when);
        var (need,supply)=v.WaterBalance;
        Check((by["water"].Level>0)==(need>supply),"Wasser "+when);
        Check(by["store"].Value==$"{v.Stock} von {v.Capacity} Plätzen belegt","Lager "+when);
        // Aufträge getrennt nach in Arbeit, wartend und blockiert, aus derselben Liste wie im Fenster Personal.
        var open=v.OpenStaffTasks();
        int running=open.Count(t=>t.Holder!=""),blocked=open.Count(t=>t.Holder==""&&!t.Wanted),waiting=open.Count(t=>t.Holder==""&&t.Wanted);
        var tasks=by["tasks"];
        var next=open.FirstOrDefault(t=>t.Holder==""&&!t.Wanted)??open.FirstOrDefault(t=>t.Holder=="");
        Check(tasks.Value==(open.Count==0?"keine offen":$"{running} in Arbeit, {waiting} warten, {blocked} blockiert")&&tasks.Level==(blocked>0?1:0)&&
            tasks.Site==(next?.Site??0),$"Aufträge {when}: {tasks.Value} · {tasks.Site}");
        var crew=v.S.Staff?.Crew.Where(w=>!w.Left).ToList()??[];
        int duty=crew.Count(w=>w.OnDuty),busy=crew.Count(w=>w.OnDuty&&w.Body.Jobs.Count>0);
        int away=crew.Count(w=>v.Absent(w,v.F.Day));
        Check(by["staff"].Value==(crew.Count==0?"niemand angestellt":$"{duty} im Dienst, davon {busy} beschäftigt, {away} abwesend")&&busy<=duty,
            $"Personal {when}: {by["staff"].Value}");
        // Die Zeile nennt eine Person genau dann, wenn jemand fehlt oder im Dienst ohne Arbeit ist, während Aufträge warten.
        string who=by["staff"].Person;
        Check((who!="")==(away>0||duty>busy&&waiting>0)&&(who==""||crew.Any(w=>w.Key==who&&(v.Absent(w,v.F.Day)||w.OnDuty&&w.Body.Jobs.Count==0))),
            $"Person der Zeile Personal {when}: {who}");
        // Ein kritisches Beet nennt seinen Ort, ein ruhiger Garten keinen.
        var plants=by["plants"];
        Check((plants.Site!=0)==(plants.Level>0)&&(plants.Site==0||v.F.Find(plants.Site) is {Crop.Length:>0}),$"Ort der kritischen Pflanzen {when}");
        Check(by["freight"].Level==(v.ShortageOn(v.F.Day)!=null?1:0)&&(v.OnTheRoad.Count==0)==(by["freight"].Value=="keine unterwegs"),"Lieferungen "+when);
        Check(HarvestLine(v,by["harvest"]),"Ernte "+when);
        Check(by["weather"].Target=="chain:"+v.LeadingChain,"Wetter "+when);
        // Nur lesen: der Spielstand ist danach bytegleich.
        v.FlushNotes();
        var before=ValleyStore.Encode(v);
        v.Overview();v.FlushNotes();
        Check(before.SequenceEqual(ValleyStore.Encode(v)),"Übersicht verändert den Hof "+when);
        // Ein geladener Hof zeigt dieselben Zeilen.
        var again=ValleyStore.Decode(before).Overview();
        // Hält eine Probe Beete von Hand trocken, rechnet das Laden die Bodenfeuchte aus dem Feld neu. Dann bleibt nur
        // die Zeile des Personals zu vergleichen.
        if(!reload){Check(again.Single(l=>l.Key=="staff")==by["staff"],"Personal nach dem Laden anders "+when);return;}
        Check(again.SequenceEqual(lines),"Nach dem Laden anders "+when+": "+string.Join(" | ",lines.Zip(again).Where(p=>p.First!=p.Second).Select(p=>p.First.Key+": "+p.First.Value+" -> "+p.Second.Value)));
    }

    // Die Zeile der erwarteten Ernten folgt der Rechnung der Seite Ursachen (auch in CauseTests geprüft).
    // Reift noch nichts, nennt sie das wachsende Beet mit den wenigsten fehlenden Wachstumsnächten.
    internal static bool HarvestLine(Valley v,OverviewLine line){
        var crops=v.CropCauses();
        int ready=v.F.Tiles.Count(t=>t.Ready),units=crops.Sum(c=>c.Units),losing=crops.Count(c=>c.Losing);
        var first=v.F.Tiles.Where(t=>t.Crop!=""&&!t.Ready).OrderBy(t=>t.Definition.Days-t.Age).ThenBy(t=>t.Id).FirstOrDefault();
        int nights=first==null?0:first.Definition.Days-first.Age;
        return line.Value==(crops.Count==0?"kein Beet bepflanzt":ready>0?$"{ready} {(ready==1?"Beet":"Beete")} erntereif, {units} Stück erwartet":
                $"{units} Stück aus {(crops.Count==1?"einem Beet":$"{crops.Count} Beeten")}, reif frühestens in {(nights==1?"einer Nacht":$"{nights} Nächten")}")&&
            line.Level==(losing>0?1:0)&&line.Cause.EndsWith(losing>0?$" {losing} von {crops.Count} Beeten verlieren Güte oder Ertrag.":".",StringComparison.Ordinal)&&
            line.Cause.StartsWith(ready>0?"Reife Ware wartet auf die Ernte.":first!=null?$"Zuerst reif: {first.Definition.Name}.":"Noch wächst nichts.",StringComparison.Ordinal)&&
            line.Target==(ready>0||crops.Count==0?"harvest":"causes")&&
            line.Site==(ready>0?v.F.Tiles.First(t=>t.Ready).Id:crops.FirstOrDefault(c=>c.Losing)?.Bed??first?.Id??0)&&
            (first==null||nights is >=1&&nights<=first.Definition.Days);
    }

    static void Work(Valley v,Result r){
        Check(r.Ok,r.Message);
        for(int i=0;v.Busy;i++){Check(i<4000,"Auftrag endet nicht");v.Advance(.4);}
    }

    // Zwei trockene Beete und eine Vollzeitkraft. Ohne Gießen im Pflegeplan bleibt das Gießen liegen und die Zeile
    // nennt Beet und Grund. Mit Gießen nach Bedarf übernimmt das Personal, und die Zeile zählt die Arbeit als laufend.
    static (int blocked,int running,int busy,int looks) Team(){
        var v=Valley.Create(264);v.F.Money=400;
        var planted=new List<Tile>();
        for(int z=0;z<=12&&planted.Count<2;z+=2)for(int x=-2;x<=12&&planted.Count<2;x+=2){
            var c=new Cell(x,z);var r=v.Order("hoe",c);
            if(!r.Ok)continue;
            Work(v,r);
            string crop=v.F.Seeds.Where(p=>p.Value>0).Select(p=>p.Key).OrderBy(k=>k,StringComparer.Ordinal).FirstOrDefault()??"";
            if(crop==""){Work(v,v.Buy("radish",2));crop="radish";}
            Work(v,v.Order("sow",c,crop));
            planted.Add(v.F.Find(v.At(c)!.Id)!);
        }
        Check(planted.Count==2,"Zwei Beete");
        Check(v.Engage("tomke",Contract.Vollzeit).Ok,"Tomke eingestellt");
        // Fehlt Tomke heute, nennt die Zeile Personal sie und ist zu beachten.
        var hand=v.S.Staff!.Crew.First(w=>w.Key=="tomke");
        int sick=hand.Sick;hand.Sick=v.F.Day;
        var absent=v.Overview().Single(l=>l.Key=="staff");
        Check(absent.Person=="tomke"&&absent.Level==1&&absent.Cause=="1 von 1 fehlen heute.",$"Fehlende Person: {absent.Person} · {absent.Cause}");
        hand.Sick=sick;
        Check(v.SaveMorningSettings(v.MorningSettings with{Water=CareWater.Aus}).Ok,"Pflegeplan ohne Gießen");
        foreach(var t in planted)t.Soil.Moisture=5;
        Same(v,"ohne Gießen");
        var tasks=v.Overview().Single(l=>l.Key=="tasks");
        Check(tasks.Level==1&&tasks.Cause.Contains("Pflegeplan ohne Gießen",StringComparison.Ordinal)&&planted.Any(t=>t.Id==tasks.Site),
            $"Blockiertes Gießen mit Beet: {tasks.Value} · {tasks.Cause} · {tasks.Site}");
        var plants=v.Overview().Single(l=>l.Key=="plants");
        Check(planted.Any(t=>t.Id==plants.Site),"Durstiges Beet mit Ort");
        Check(v.SaveMorningSettings(v.MorningSettings with{Water=CareWater.Bedarf}).Ok,"Pflegeplan mit Gießen");
        int blocked=1,running=0,busy=0,looks=1;
        for(int i=0;i<96&&(running==0||busy==0);i++){
            v.Advance(30);
            foreach(var t in planted)if(t.Crop!=""&&!t.Ready)t.Soil.Moisture=Math.Min(t.Soil.Moisture,5);
            // Im Dienst bekommt Tomke das Gießen direkt zugeteilt, falls das Personal es nicht schon selbst nimmt.
            var tomke=v.S.Staff!.Crew.First(w=>w.Key=="tomke");
            if(tomke.OnDuty&&tomke.Body.Jobs.Count==0&&v.OpenStaffTasks().FirstOrDefault(t=>t.Tool=="water"&&t.Holder=="") is {} job)
                v.AssignStaff("tomke","water",job.Site);
            Same(v,$"mit Team nach {(i+1)*30} s",reload:false);looks++;
            var open=v.OpenStaffTasks();
            running+=open.Count(t=>t.Holder!=""&&t.Holder!="Du")>0?1:0;
            busy+=v.Overview().Single(l=>l.Key=="staff").Value.Contains(", davon 1 beschäftigt",StringComparison.Ordinal)?1:0;
        }
        Check(running>0&&busy>0,$"Personal übernimmt das Gießen: {running} / {busy}");
        return (blocked,running,busy,looks);
    }

    // Ein Radieschenbeet, jede Nacht gut gewässert: Die Zeile zählt die Nächte bis zur Reife Nacht für Nacht
    // herunter, führt zu diesem Beet und meldet es am Ende als erntereif. Eine trockene Nacht hält die Zahl an.
    static (int nights,int looks) Ripening(){
        var v=Valley.Create(265);v.F.Money=400;
        Tile? bed=null;
        for(int z=0;z<=12&&bed==null;z+=2)for(int x=-2;x<=12&&bed==null;x+=2){
            var c=new Cell(x,z);var r=v.Order("hoe",c);
            if(!r.Ok)continue;
            Work(v,r);
            if(v.F.Seeds.GetValueOrDefault("radish")<1)Work(v,v.Buy("radish",2));
            Work(v,v.Order("sow",c,"radish"));
            bed=v.F.Find(v.At(c)!.Id);
        }
        Check(bed!=null&&bed.Crop=="radish"&&bed.Age==0,"Radieschen gesät");
        int days=bed!.Definition.Days,counted=0,looks=0,pauseFrom=0,paused=0;
        string Expected(int n)=>$"reif frühestens in {(n==1?"einer Nacht":$"{n} Nächten")}";
        var start=v.Overview().Single(l=>l.Key=="harvest");
        Check(start.Value.EndsWith(Expected(days),StringComparison.Ordinal)&&start.Cause.StartsWith("Zuerst reif: Radieschen.",StringComparison.Ordinal)&&start.Site==bed.Id,
            $"Frisch gesät: {start.Value} · {start.Cause} · {start.Site}");
        int age=bed.Age;
        for(int i=0;i<24*(days+8)&&!bed.Ready;i++){
            // Nach dem ersten Wachstumsschritt bleibt das Beet einen Tag und die Nacht danach trocken: Es legt eine
            // Pause ein, und die Zahl der Nächte bleibt stehen.
            if(counted==1&&pauseFrom==0)pauseFrom=v.F.Day;
            bool thirsty=pauseFrom>0&&v.F.Day==pauseFrom;
            bed.Soil.Moisture=thirsty?0:Math.Max(bed.Soil.Moisture,90);
            int before=v.F.Day;
            v.Advance(30);
            if(bed.Age!=age){
                Check(bed.Age==age+1&&!thirsty,"Ein Wachstumsschritt je feuchter Nacht");
                age=bed.Age;counted++;
            }else if(thirsty&&v.F.Day!=before)paused++;
            var line=v.Overview().Single(l=>l.Key=="harvest");
            if(!bed.Ready)Check(line.Value.EndsWith(Expected(days-bed.Age),StringComparison.Ordinal)&&line.Site==bed.Id,$"Nach {counted} Nächten: {line.Value} · {line.Site}");
            if(i%24==0){Same(v,$"Reife nach {counted} Nächten",reload:false);looks++;}
        }
        var done=v.Overview().Single(l=>l.Key=="harvest");
        Check(bed.Ready&&counted==days&&paused==1&&done.Value.StartsWith("1 Beet erntereif, ",StringComparison.Ordinal)&&done.Site==bed.Id&&done.Target=="harvest",
            $"Reif nach {counted} von {days} Nächten, {paused} Pause: {done.Value}");
        return (counted,looks);
    }

    public static void Run(){
        var v=Valley.Create(263);
        Same(v,"am Start");
        int looks=1;
        // Zwei Tage mit Nacht, Morgen und Wetterwechsel, alle zwei Spielstunden ein Blick.
        for(int i=0;i<48;i++){
            v.Advance(30);
            if(i%2==1){Same(v,$"nach {(i+1)*30} s");looks++;}
        }
        var lines=v.Overview();
        var team=Team();looks+=team.looks;
        var ripe=Ripening();looks+=ripe.looks;
        Console.WriteLine($"OK BETRIEBSÜBERSICHT · {lines.Count} Zeilen von Kasse bis Wetter · {looks} Blicke über {v.F.Day} Tage · Werte aus Kassenprognose, Wasserbilanz, Lager, Aufträgen, Lieferungen und Wirkungsketten · Aufträge in Arbeit, wartend und blockiert mit Beet und Grund · Auslastung des Personals · Nächte bis zur ersten Reife, {ripe.nights} heruntergezählt und eine trockene Nacht ohne Wachstum · ohne Änderung am Spielstand · nach dem Laden gleich");
    }
}
