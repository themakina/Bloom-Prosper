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
        // Lager: Belegung und, aus der Kassenprognose, was heute Nacht verdirbt. Verderb macht die Zeile mindestens beachtenswert.
        int spoil=v.Forecast().Days[0].Expiring,share=v.Capacity>0?v.Stock*100/v.Capacity:100;
        Check(by["store"].Value==$"{v.Stock} von {v.Capacity} Plätzen belegt"&&by["store"].Level==Math.Max(share>=90?2:share>=75?1:0,spoil>0?1:0)&&
            (spoil>0)==by["store"].Cause.StartsWith($"{spoil} Stück verderben heute Nacht.",StringComparison.Ordinal),$"Lager {when}: {by["store"].Level} · {by["store"].Cause}");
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
        Check(FreightLine(v,by["freight"]),$"Lieferungen {when}: {by["freight"].Level} · {by["freight"].Value} · {by["freight"].Cause}");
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

    // Die Zeile Lieferungen: Bestellungen unterwegs, Engpass eines Lieferanten und die nächste Lieferung aus dem
    // Liefervertrag. Fehlt Vertragsware höchstens DealLead Tage vor der Lieferung, ist die Zeile zu beachten, wenn die
    // Beete die fehlenden Stück bis dahin reif tragen, sonst wichtig, und sie führt zum Vertrag.
    internal static bool FreightLine(Valley v,OverviewLine line){
        var road=v.OnTheRoad;var d=v.Deal;
        int left=d==null?0:Math.Max(0,d.Next-v.F.Day),missing=d==null?0:d.Units-v.DealStock(d.K,d.Grade);
        bool risk=d!=null&&left<=Valley.DealLead&&missing>0,covered=risk&&v.DealGrowing(d!.K,d.Grade,d.Next)>=missing;
        return line.Value==(road.Count==0?"keine unterwegs":$"{road.Count} unterwegs, nächste an Tag {road.Min(x=>x.Due)}")+
                (d!=null?$", Vertragslieferung an Tag {d.Next}":"")&&
            line.Level==(risk?covered?1:2:v.ShortageOn(v.F.Day)!=null?1:0)&&line.Target==(risk?"deal":"freight")&&
            line.Cause.StartsWith(risk?$"Für die Vertragslieferung {(left==0?"heute Abend":left==1?"morgen":$"in {left} Tagen")} fehlen {missing} ":"",StringComparison.Ordinal)&&
            line.Cause.EndsWith(!risk?".":covered?$"reifen auf den Beeten {v.DealGrowing(d!.K,d.Grade,d.Next)}.":$"sonst kostet sie {Euro.Show(d!.Penalty)} Strafe.",StringComparison.Ordinal);
    }

    // Ein Liefervertrag über Tomaten (BP-066.06) in der Zeile Lieferungen: drei Tage vor der ersten Lieferung ohne Ware
    // wichtig mit der Strafe, mit einem reifen Beet, das die fehlenden Stück trägt, zu beachten, mit genug Ware im Haus
    // ruhig. Die Zeile führt zum Vertrag, solange Ware fehlt, und bleibt nach dem Laden gleich.
    static string SupplyContract(){
        const string k="tomato";
        var v=Valley.Create(263);v.F.Money=200;
        var none=v.Overview().Single(l=>l.Key=="freight");
        Check(!none.Value.Contains("Vertrag",StringComparison.Ordinal)&&none.Target=="freight","Ohne Vertrag: "+none.Value);
        var q=v.DealQuote(k);
        Check(v.SignDeal(q).Ok&&v.Deal!.Next-v.F.Day==Valley.DealLead&&v.DealStock(k,q.Grade)==0,"Vertrag ohne Ware im Haus");
        var d=v.Deal;
        string good=Valley.Content.Goods[k].Name;
        var bare=v.Overview().Single(l=>l.Key=="freight");
        Check(v.DealGrowing(k,d.Grade,d.Next)<d.Units&&bare.Level==2&&bare.Target=="deal"&&
            bare.Cause==$"Für die Vertragslieferung in {Valley.DealLead} Tagen fehlen {d.Units} {good}, sonst kostet sie {Euro.Show(d.Penalty)} Strafe."&&
            bare.Value.EndsWith($", Vertragslieferung an Tag {d.Next}",StringComparison.Ordinal),$"Ohne Ware: {bare.Level} · {bare.Value} · {bare.Cause}");
        Same(v,"mit Vertrag ohne Ware");
        // Ein Tomatenbeet, reif vor dem Liefertag. Was es nicht trägt, liegt im Haus.
        Tile? bed=null;
        for(int z=0;z<=12&&bed==null;z+=2)for(int x=-2;x<=12&&bed==null;x+=2){
            var c=new Cell(x,z);var r=v.Order("hoe",c);
            if(!r.Ok)continue;
            Work(v,r);
            if(v.F.Seeds.GetValueOrDefault(k)<1)Work(v,v.Buy(k,1));
            Work(v,v.Order("sow",c,k));
            bed=v.F.Find(v.At(c)!.Id);
        }
        Check(bed is {Crop:k}&&v.Deal==d&&d.Next>=v.F.Day,"Tomaten gesät");
        bed!.Age=bed.Definition.Days;
        int ripe=v.DealGrowing(k,d.Grade,d.Next);
        Check(ripe>0,"Reifes Beet in Vertragsgüte");
        void Store(int n){
            int most=Planting.For(Valley.Content.Goods[k],1).Yield+Valley.YieldRoom(k);
            for(;n>0;n-=most){
                v.F.Bag[k][d.Grade]+=Math.Min(most,n);
                v.S.Lots.Add(new(v.F.Next++,k,d.Grade,Math.Min(most,n),v.F.Day,v.F.Day+Valley.ShelfLife(k)-1));
            }
        }
        if(d.Units>ripe)Store(d.Units-ripe);
        int missing=d.Units-v.DealStock(k,d.Grade);
        var covered=v.Overview().Single(l=>l.Key=="freight");
        Check(missing>0&&missing<=ripe&&covered.Level==1&&covered.Target=="deal"&&covered.Cause.EndsWith($"fehlen {missing} {good}, bis dahin reifen auf den Beeten {ripe}.",StringComparison.Ordinal),
            $"Reifes Beet: {covered.Level} · {covered.Cause}");
        Same(v,"mit Vertrag und reifem Beet");
        Store(missing);
        var ready=v.Overview().Single(l=>l.Key=="freight");
        Check(v.DealStock(k,d.Grade)>=d.Units&&ready.Target=="freight"&&ready.Level==(v.ShortageOn(v.F.Day)!=null?1:0)&&
            (v.OnTheRoad.Count>0||v.ShortageOn(v.F.Day)!=null||ready.Cause=="Die Ware für die Vertragslieferung liegt bereit."),$"Genug Ware: {ready.Level} · {ready.Cause}");
        Same(v,"mit Vertrag und genug Ware");
        return $"Vertragslieferung ohne Ware wichtig, mit reifem Beet ({ripe} Stück) zu beachten, mit genug Ware ruhig";
    }

    // Drei Radieschen ohne Kühlung bis zu ihrem letzten Tag: Erst dann kündigt die Zeile Lager den Verderb an, genau
    // so viel, wie der Tagesabschluss bucht, und ist danach wieder ruhig. Die Übersicht ändert dabei nichts und zeigt nach
    // dem Laden dieselben Zeilen.
    static int Spoilage(){
        const string k="radish";
        var v=Valley.Create(263);
        Check(v.Overview().Single(l=>l.Key=="store").Level==0,"Lager am Start ruhig");
        // Ein Los fasst höchstens die Ernte eines Beets, wie beim Speichern geprüft.
        int most=Planting.For(Valley.Content.Goods[k],1).Yield+Valley.YieldRoom(k),until=v.F.Day+Valley.ShelfLife(k)-1;
        for(int n=3;n>0;n-=most){
            v.F.Bag[k][1]+=Math.Min(most,n);
            v.S.Lots.Add(new(v.F.Next++,k,1,Math.Min(most,n),v.F.Day,until));
        }
        for(int i=0;v.F.Day<until;i++){
            Check(i<30&&!v.Overview().Single(l=>l.Key=="store").Cause.Contains("verderben",StringComparison.Ordinal),$"Vor dem letzten Tag still, Tag {v.F.Day}");
            var night=v.Finish();Check(night.Ok,night.Message);
        }
        var store=v.Overview().Single(l=>l.Key=="store");
        Check(v.Forecast().Days[0].Expiring==3&&store.Level==1&&store.Target=="store"&&
            store.Cause=="3 Stück verderben heute Nacht. Verkaufen, verarbeiten oder kühlen rettet sie.",$"Verderb angekündigt: {store.Level} · {store.Cause}");
        Same(v,"mit verderbender Ware");
        int before=v.S.Spoiled;
        var close=v.Finish();Check(close.Ok,close.Message);
        var after=v.Overview().Single(l=>l.Key=="store");
        Check(v.S.Spoiled-before==3&&!after.Cause.Contains("verderben",StringComparison.Ordinal)&&after.Level==0,
            $"Verderb gebucht wie angekündigt: {v.S.Spoiled-before} · {after.Cause}");
        Same(v,"nach dem Verderb");
        return v.S.Spoiled-before;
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
        string deal=SupplyContract();
        int spoiled=Spoilage();
        Console.WriteLine($"OK BETRIEBSÜBERSICHT · {lines.Count} Zeilen von Kasse bis Wetter · {looks} Blicke über {v.F.Day} Tage · Werte aus Kassenprognose, Wasserbilanz, Lager, Aufträgen, Lieferungen und Wirkungsketten · Aufträge in Arbeit, wartend und blockiert mit Beet und Grund · Auslastung des Personals · Nächte bis zur ersten Reife, {ripe.nights} heruntergezählt und eine trockene Nacht ohne Wachstum · {deal} · Verderb von {spoiled} Stück am letzten Tag angekündigt und genau so gebucht · ohne Änderung am Spielstand · nach dem Laden gleich");
    }
}
