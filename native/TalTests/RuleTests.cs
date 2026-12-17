using Tal;
using Bloom;

// Betriebsregeln (BP-079.01, erste Stufe): Auslöser, Grenzen, Tageslimit, volle Stunde, Verlauf, Abschalten,
// Entfernen, Speichern und Laden, Ablehnung ungültiger Spielstände.
static class RuleTests
{
    static void Check(bool ok,string detail){if(!ok)throw new Exception("Betriebsregeln · "+detail);}
    static void Work(Valley v,Result r)
    {
        Check(r.Ok,r.Message);
        for(int i=0;v.Busy;i++){Check(i<4000,"Auftrag endet nicht");v.Advance(.4);}
    }

    public static void Run()
    {
        var v=Valley.Create(263);v.F.Money=400;
        Check(v.CheckRules()==0&&v.S.Rules==null,"Ohne Regel keine Meldung und kein Eintrag im Spielstand");
        Check(!v.AddRule("rain",5).Ok&&!v.AddRule("dry",3).Ok&&!v.AddRule("dry",96).Ok&&!v.AddRule("dry",40,4).Ok&&!v.AddRule("seeds",0).Ok&&v.S.Rules==null,
            "Ungültige Regeln abgelehnt");

        // Ein bepflanztes Beet aus dem Startsaatgut.
        Cell? at=null;
        for(int z=0;z<=10&&at==null;z+=2)for(int x=-2;x<=10&&at==null;x+=2){
            var c=new Cell(x,z);var r=v.Order("hoe",c);
            if(!r.Ok)continue;
            Work(v,r);at=c;
        }
        Check(at!=null,"Kein Beet");
        Work(v,v.Order("sow",at!.Value,"radish"));
        var bed=v.F.Find(v.At(at.Value)!.Id)!;
        Check(bed.Crop=="radish","Saat auf dem Beet");

        Check(v.AddRule("dry",95).Ok&&v.AddRule("seeds",10).Ok&&v.AddRule("ripe",1,2).Ok,"Drei Regeln");
        Check(!v.AddRule("dry",95).Ok&&v.FarmRules.Count==3,"Doppelte Regel abgelehnt");
        Check(v.FarmRules.Select(r=>r.Id).SequenceEqual(new[]{"r1","r2","r3"})&&v.FarmRules.All(r=>r.On),"Kennungen in Reihenfolge");

        // Erste Prüfung: Die Erwartung kommt aus denselben Werten, die das Spiel zeigt.
        bool dry=v.Game.Moisture(bed)<95,few=v.F.Seeds.Values.Sum()<10,ripe=v.F.Tiles.Any(t=>t.Ready);
        int notes=v.Notices.Count;
        int fired=v.CheckRules();
        Check(fired==(dry?1:0)+(few?1:0)+(ripe?1:0)&&fired>0,$"Erste Prüfung meldet {fired}");
        Check(v.RuleLog.Count==fired&&v.RuleLog.All(e=>e.Day==v.F.Day&&e.Text.StartsWith("Regel: ",StringComparison.Ordinal)),"Verlauf der ersten Prüfung");
        Check(!dry||v.RuleLog.Any(e=>e.Rule=="r1"&&e.Site==bed.Id),"Trockenes Beet mit Ort");
        v.FlushNotes();
        Check(v.Notices.Count>notes,"Meldungen in der Hofpost");

        // Gleicher Befund am selben Tag: keine zweite Meldung, kein Schleifenlauf.
        Check(v.CheckRules()==0&&v.RuleLog.Count==fired,"Tageslimit und gleicher Befund");

        // Neue Regel meldet sich zur nächsten vollen Stunde, nicht sofort.
        Check(v.AddRule("seeds",20).Ok,"Vierte Regel");
        int log=v.RuleLog.Count;
        for(int i=0;i<31;i++)v.Advance(1);
        Check(v.RuleLog.Count==log+1&&v.RuleLog[^1].Rule=="r4"&&v.RuleLog[^1].Minute%60==0,"Volle Stunde");

        // Abschalten und Entfernen. Der Verlauf bleibt.
        Check(v.SwitchRule("r2",false).Ok&&!v.SwitchRule("r2",false).Ok&&v.RemoveRule("r4").Ok&&!v.RemoveRule("r4").Ok&&
            v.FarmRules.Count==3&&v.RuleLog.Any(e=>e.Rule=="r4"),"Abschalten und Entfernen");

        // Speichern und Laden ergeben dieselben Regeln, denselben Verlauf und dieselben Daten.
        var data=ValleyStore.Encode(v);
        var copy=ValleyStore.Decode(data);
        Check(ValleyStore.Encode(copy).SequenceEqual(data)&&copy.FarmRules.Count==3&&copy.RuleLog.Count==v.RuleLog.Count&&
            copy.FarmRules.Zip(v.FarmRules).All(p=>p.First.Id==p.Second.Id&&p.First.Trigger==p.Second.Trigger&&p.First.Limit==p.Second.Limit&&
                p.First.Daily==p.Second.Daily&&p.First.On==p.Second.On),"Speichern und Laden");

        // Nächster Tag: Die ruhende Regel bleibt still, die anderen dürfen sich wieder melden.
        var close=v.Finish();Check(close.Ok,close.Message);
        v.CheckRules();
        Check(v.RuleLog.All(e=>e.Rule!="r2"||e.Day<v.F.Day),"Ruhende Regel meldet sich nicht");
        Check(v.AddRule("seeds",15).Ok&&v.FarmRules[^1].Id=="r5","Kennung wird nicht wiederverwendet");

        // Brunnen, Lager und Kasse: Erwartung aus denselben Werten, die das Spiel zeigt.
        Check(!v.AddRule("well",71).Ok&&!v.AddRule("store",45).Ok&&!v.AddRule("cash",1001).Ok,"Grenzen für Brunnen, Lager und Kasse");
        Check(v.AddRule("well",70).Ok&&v.AddRule("store",50).Ok&&v.AddRule("cash",1000).Ok,"Regeln für Brunnen, Lager und Kasse");
        v.S.Water.Well=12m;
        bool lowWell=v.S.Water.Well<70,full=(v.Capacity>0?v.Stock*100/v.Capacity:100)>=50,poor=v.F.Money<1000;
        int before=v.RuleLog.Count(e=>e.Rule is "r6" or "r7" or "r8");
        v.CheckRules();
        var late=v.RuleLog.Where(e=>e.Rule is "r6" or "r7" or "r8").ToList();
        Check(late.Count-before==(lowWell?1:0)+(full?1:0)+(poor?1:0)&&poor&&late.Any(e=>e.Rule=="r8"&&e.Text.Contains(Euro.Show(v.F.Money)))&&
            late.Any(e=>e.Rule=="r6"&&e.Text.Contains(Measures.Show(12m,Unit.Litre))),
            $"Brunnen {lowWell}, Lager {full}, Kasse {poor}");
        Check(Valley.RuleTitle(v.FarmRules[^1])=="Kasse unter 1000 €"&&Valley.RuleTitle(v.FarmRules[^2])=="Lager ab 50 % belegt"&&
            Valley.RuleTitle(v.FarmRules[^3])=="Brunnen unter 70 l","Titel der neuen Regeln");

        // Ein ungültiger Spielstand wird beim Laden abgelehnt.
        v.FarmRules[0].Limit=500;
        bool refused=false;
        try{ValleyStore.Decode(ValleyStore.Encode(v));}catch(InvalidDataException){refused=true;}
        Check(refused,"Ungültige Grenze beim Laden");
        v.FarmRules[0].Limit=95;

        Console.WriteLine($"OK BETRIEBSREGELN · {v.FarmRules.Count} Regeln · {v.RuleLog.Count} Einträge im Verlauf · Auslöser Feuchte, Saatvorrat, Ernte, Brunnen, Lager und Kasse · Tageslimit und volle Stunde · ruhend und entfernt · nach dem Laden gleich · ungültiger Spielstand abgelehnt");
    }
}
