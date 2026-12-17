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

        string acts=Actions();
        Console.WriteLine($"OK BETRIEBSREGELN · {v.FarmRules.Count} Regeln · {v.RuleLog.Count} Einträge im Verlauf · Auslöser Feuchte, Saatvorrat, Ernte, Brunnen, Lager und Kasse · Tageslimit und volle Stunde · ruhend und entfernt · nach dem Laden gleich · ungültiger Spielstand abgelehnt · {acts}");
    }

    // Zweite Stufe: Vorschlag mit Bestätigung, selbst ausgeführt bis zum Kostenlimit, nichts doppelt.
    static string Actions()
    {
        var v=Valley.Create(264);v.F.Money=400;
        Cell? at=null;
        for(int z=0;z<=10&&at==null;z+=2)for(int x=-2;x<=10&&at==null;x+=2){
            var c=new Cell(x,z);var r=v.Order("hoe",c);
            if(!r.Ok)continue;
            Work(v,r);at=c;
        }
        Check(at!=null,"Kein Beet für die Handlung");
        Work(v,v.Order("sow",at!.Value,"radish"));
        var bed=v.F.Find(v.At(at.Value)!.Id)!;
        int wet=v.Game.Moisture(bed);
        Check(wet<90,$"Beet zu feucht für die Probe ({wet} %)");

        Check(!v.AddRule("seeds",10,1,"ask").Ok&&!v.AddRule("dry",90,1,"later").Ok&&!v.AddRule("dry",90,1,"ask",5).Ok&&
            !v.AddRule("well",20,1,"auto",201).Ok&&v.S.Rules==null,"Ungültige Arbeitsweisen abgelehnt");
        Check(v.AddRule("dry",95,1,"ask").Ok&&v.AddRule("dry",90,1,"ask").Ok,"Zwei Vorschlagsregeln für dasselbe Beet");
        Check(v.CheckRules()==2&&v.RuleOffers.Count==1&&v.RuleOffers[0] is {Rule:"r1",Action:"water"} offer&&offer.Site==bed.Id&&
            v.RuleLog[0].Act=="ask"&&v.RuleLog[1].Act==null&&v.Player.Jobs.Count==0,"Ein Vorschlag, kein doppelter, noch kein Auftrag");

        var data=ValleyStore.Encode(v);
        Check(ValleyStore.Encode(ValleyStore.Decode(data)).SequenceEqual(data)&&ValleyStore.Decode(data).RuleOffers.Count==1,"Vorschlag nach dem Laden");

        Check(v.ConfirmRuleOffer("water",bed.Id).Ok&&v.RuleOffers.Count==0&&v.Player.Jobs.Count>0&&v.RuleLog[^1].Act=="yes"&&
            !v.ConfirmRuleOffer("water",bed.Id).Ok,"Bestätigt über den Gießbefehl");
        for(int i=0;v.Busy;i++){Check(i<4000,"Gießen endet nicht");v.Advance(.4);}
        Check(v.Game.Moisture(bed)>wet,"Beet gegossen");

        // Brunnen in einer Trockenzeit: 15 l fehlen, die Lieferung kostet 4,50 €.
        var d=v.S.Dry??=new DryLedger();
        d.Rule=1;d.Table=60;v.S.Water.Well=12m;
        var quote=v.WaterOffer(v.WaterOffer(1).Room);
        Check(quote is {Ok:true,Litres:15}&&quote.Cost==4.50m,$"Wasserangebot {quote.Litres} l {quote.Cost} {quote.Reason}");
        Check(v.AddRule("well",20,2,"auto",4).Ok&&v.CheckRules()==1&&v.RuleOffers.Count==1&&v.RuleOffers[0] is {Action:"delivery",Litres:15,Cost:4.50m}&&
            v.RuleLog[^1].Act=="ask"&&v.S.Water.Well==12m,"Über dem Kostenlimit nur ein Vorschlag");
        Check(v.DropRuleOffer("delivery",0).Ok&&v.RuleOffers.Count==0&&v.RuleLog[^1].Act=="no","Vorschlag verworfen");
        Check(v.SetRuleMode("r3","auto",10).Ok&&!v.SetRuleMode("r3","auto",10).Ok&&!v.SetRuleMode("r3","ask",10).Ok,"Kostenlimit angehoben");
        decimal money=v.F.Money;v.S.Water.Well=10m;
        Check(v.CheckRules()==1&&v.RuleLog[^1] is {Act:"auto",Spent:4.50m}&&v.S.Water.Well==25m&&v.F.Money==money-4.50m&&d.Bought==15,
            "Selbst geliefert bis zum Kostenlimit");
        Check(v.AddRule("well",30,1,"auto",50).Ok&&v.CheckRules()==1&&v.RuleLog[^1].Act==null&&v.F.Money==money-4.50m&&d.Bought==15,
            "Zweite Regel liefert nicht doppelt");
        Check(v.CheckRules()==0&&v.RuleLog.Count(e=>e.Act=="auto")==1,"Keine Schleife");
        Check(v.SetRuleMode("r1",null).Ok&&v.FarmRules[0].Mode==null,"Zurück auf Melden");

        data=ValleyStore.Encode(v);
        Check(ValleyStore.Encode(ValleyStore.Decode(data)).SequenceEqual(data),"Arbeitsweisen nach dem Laden");
        v.FarmRules[0].Budget=5;
        bool refused=false;
        try{ValleyStore.Decode(ValleyStore.Encode(v));}catch(InvalidDataException){refused=true;}
        Check(refused,"Kostenlimit ohne eigene Handlung beim Laden");
        v.FarmRules[0].Budget=0;
        return "Vorschlag bestätigt und verworfen · selbst geliefert bis zum Kostenlimit · nichts doppelt";
    }
}
