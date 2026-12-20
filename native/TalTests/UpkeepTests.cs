using static Tal.FarmFixtures;  // ↳ Verwendet die gemeinsamen Hofproben für Spielstände.
using Bloom;  // ↳ Importiert Bloom
using Tal;  // ↳ Importiert Tal

// Verschleiß und Wartung der Kühlzellen als freiwillige Regel (BP-071.07).
static class UpkeepTests  // ↳ Definiert die Klasse UpkeepTests
{  // ↳ Beginn von UpkeepTests
    static void Check(bool ok,string text){if(!ok)throw new Exception("Verschleiß · "+text);}  // ↳ Definiert die Aktion Check
    static void Good(Result r)=>Check(r.Ok,r.Message);  // ↳ Good liefert Check(r.Ok,r.Message)
    static void Reject(Valley v){  // ↳ Definiert die Aktion Reject
        try{ValleyStore.Encode(v);Check(false,"Manipulierter Verschleiß angenommen");}  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
        catch(InvalidDataException){}  // ↳ Behandelt InvalidDataException
    }  // ↳ Ende von Reject
    static Valley Cell(bool rule,out int id){  // ↳ Definiert Cell mit Rückgabetyp Valley
        var v=Valley.Create(263);v.F.Money=400;  // ↳ Initialisiert v mit Valley.Create(263)
        Good(v.Build("shed",new(4,3)));  // ↳ Ruft Good auf
        id=v.At(new(4,3))!.Id;  // ↳ Setzt id auf v.At(new(4,3))!.Id
        Good(v.Install(id));  // ↳ Ruft Good mit v.Install(id) auf
        if(rule)Good(v.SetUpkeepRule(true));  // ↳ Ruft Good mit v.SetUpkeepRule(true) auf, falls rule
        return v;  // ↳ Liefert v
    }  // ↳ Ende von Cell
    static void MaintenanceComparison(){  // ↳ Gleicher Hof mit sofortiger Wartung oder späterer Reparatur.
        const string tool="werk.brause";var v=Cell(true,out int site);  // ↳ Der Schuppen erhält eine echte Kühlzelle.
        Good(v.Checkout(v.QuoteBasket([new(tool,1)])));Good(v.CollectGoods());  // ↳ Die Brause zählt erst nach Ankunft.
        for(int i=0;i<5000&&v.Busy;i++)v.Advance(.1);Check(!v.Busy&&v.InStore(tool)==1,"Werkzeug abgeholt");  // ↳ Keine Bestellung als Werkzeug zählen.
        v.S.Upkeep!.Tools=new(){[tool]=Valley.WearDue};v.S.Upkeep.Wear[site]=Valley.WearDue-1;  // ↳ Nur die Brause ist bereits fällig.
        Check(v.ServiceOutlook() is {Today:.29m,Tomorrow:2.92m},"Nächste Nacht erreicht die leere Kühlung die Wartungsgrenze");  // ↳ Auch eine leere Zelle altert.
        v.S.Upkeep.Wear[site]=Valley.WearFail-1;var raw=ValleyStore.Encode(v);var before=v.Forecast();  // ↳ Das nächste Altern löst einen Ausfall aus.
        var plan=v.ServiceOutlook();var cell=plan.Lines.Single(x=>x.Site==site);  // ↳ Die Beträge werden je Anlage nur einmal summiert.
        Check(plan is {Today:2.92m,Tomorrow:10.79m}&&cell is {Wear:99,Next:100,Due:2.63m,Later:10.50m}&&  // ↳ Der Aufschub ersetzt die Wartung durch eine Reparatur.
            before.Fixed==v.Forecast().Fixed&&before.Low==v.Forecast().Low&&raw.SequenceEqual(ValleyStore.Encode(v)),"Freiwillige Wartung ist keine feste Zahlung");  // ↳ Keine Vormerkung beim Lesen.
        decimal cash=v.F.Money;Good(v.Service(site));Check(!v.Service(site).Ok&&v.ServiceOutlook().Today==.29m,"Rest nach Wartung");  // ↳ Die Kühlausgabe verschwindet aus der Vorschau.
        Good(v.ServiceTool(v.ToolService(tool)));v=Reload(v);  // ↳ Die Brause behält nach Laden keinen offenen Bedarf.
        Check(v.F.Money==cash-plan.Today&&v.F.Log.Expense["Instandhaltung"]==plan.Today&&v.ServiceOutlook().Today==0,"Wartung beider Geräte auf den Cent");  // ↳ Eine Ausgabe je Auftrag im Tagesbuch.
        var late=ValleyStore.Decode(raw);Good(late.Finish());late=Reload(late);cash=late.F.Money;  // ↳ Ohne Eingriff altert der Schuppen wie angekündigt.
        Check(late.ServiceOutlook().Today==plan.Tomorrow&&late.Broken(site),"Folgetag mit Ausfall");  // ↳ Nur das Werkzeug bleibt beim gleichen Verschleiß.
        Good(late.ServiceTool(late.ToolService(tool)));Good(late.Service(site));late=Reload(late);  // ↳ Beide Zahlungen in umgekehrter Reihenfolge.
        Check(late.F.Money==cash-plan.Tomorrow&&late.F.Log.Expense["Instandhaltung"]==plan.Tomorrow&&late.S.Upkeep!.Repairs==1,"Reparatur statt doppelter Wartung");  // ↳ Buchungen und Kasse stimmen nach Laden.
        foreach(int limit in new[]{0,1,2}){  // ↳ Begrenzte Summen und beide Zähler auch vor dem Kühlen prüfen.
            var blocked=ValleyStore.Decode(raw);var state=blocked.S.Upkeep!;  // ↳ Für jede Grenze ein unabhängiger Stand.
            if(limit==0)state.Spent=1_000_000_000m;else if(limit==1)state.Services=int.MaxValue;else{state.Repairs=int.MaxValue;state.Wear[site]=100;}  // ↳ Noch zulässige Werte vor der Buchung.
            var image=ValleyStore.Encode(blocked);Check(!blocked.Service(site).Ok&&image.SequenceEqual(ValleyStore.Encode(blocked)),"Wartungsgrenze ohne Kassenabgang");  // ↳ Kein unladbarer Stand durch einen weiteren Auftrag.
        }  // ↳ Ende der Grenzen.
        var loaded=Cell(true,out int cooler);Good(loaded.ConfigureCold(cooler,2,2000));  // ↳ Eine tatsächlich laufende Intensivkühlung altert schneller als eine leere Zelle.
        loaded.F.Bag["apple"][1]++;loaded.S.Lots.Add(new(loaded.F.Next++,"apple",1,1,loaded.F.Day,loaded.F.Day+Valley.ShelfLife("apple")-1));  // ↳ Eine echte Apfelcharge aus dem Haus.
        Good(loaded.Send(loaded.PlanFreight(new(0,cooler,1))));for(int i=0;i<5000&&loaded.Busy;i++)loaded.Advance(.1);  // ↳ Erst nach der Umlagerung entsteht Kühlbedarf.
        loaded.S.Upkeep!.Wear[cooler]=97;var night=loaded.CoolingPlan().Single();var projected=loaded.ServiceOutlook();  // ↳ Die Abnutzung hängt vom tatsächlichen Betrieb ab.
        Check(night.Enabled&&projected.Tomorrow==10.50m&&loaded.ServiceOutlook().Today==2.63m,"Ausfall nur mit Intensivbetrieb");  // ↳ Ohne Kühlung reichte ein weiterer Punkt noch nicht aus.
        Good(loaded.Finish());loaded=Reload(loaded);Check(loaded.Broken(cooler)&&loaded.ServiceOutlook().Today==projected.Tomorrow&&  // ↳ Der echte Morgen muss der Prognose entsprechen.
            loaded.F.Reports[^1].Log.Expense.GetValueOrDefault("Kühlstrom")==night.Cost&&loaded.S.Upkeep!.Spent==0,"Nur Kühlstrom abgerechnet, Reparatur bleibt freiwillig");  // ↳ Keine vorweggenommene Zahlung.
        var off=ValleyStore.Decode(raw);Good(off.SetUpkeepRule(false));Check(off.ServiceOutlook().Lines.Count==0&&!off.Service(site).Ok,"Keine Kosten bei deaktiviertem Verschleiß");  // ↳ Der gespeicherte Verschleiß allein löst nichts aus.
        Console.WriteLine("OK WARTUNGSPLAN · 2,92 € heute oder 10,79 € morgen, Kühlzelle und Brause, echte Zahlungen, drei Buchungsgrenzen und Laden");  // ↳ Eigener Nachweis für die freiwillige Kostenplanung.
    }  // ↳ Ende des Kostenvergleichs.
    public static void Run(){  // ↳ Definiert die Aktion Run
        MaintenanceComparison();  // ↳ Echte Zahlungen bei beiden Zeitpunkten vergleichen.
        var off=Cell(false,out int id);  // ↳ Initialisiert off mit Cell(false,out int id)
        for(int i=0;i<30;i++)Good(off.Finish());  // ↳ Wiederholt den Schritt, solange i<30
        off=Reload(off);  // ↳ Setzt off auf Reload(off)
        Check(off.S.Upkeep==null&&off.WearOf(id)==0&&!off.Broken(id)&&off.ServiceQuote(id).Reason=="Verschleiß und Wartung sind aus.","ohne Regel kein Verschleiß");  // ↳ Prüft „ohne Regel kein Verschleiß“

        var v=Cell(true,out id);  // ↳ Initialisiert v mit Cell(true,out id)
        Check(!v.SetUpkeepRule(true).Ok&&v.ServiceQuote(id) is {Ok:false,Wear:0},"frisch eingebaut");  // ↳ Prüft „frisch eingebaut“
        for(int i=0;i<10;i++)Good(v.Finish());  // ↳ Wiederholt den Schritt, solange i<10
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        Check(v.WearOf(id)==10&&v.CoolingPlan().Single(x=>x.Site==id).Reason=="Kein Kühlbedarf","Alter: ein Punkt je Nacht");  // ↳ Prüft „Alter: ein Punkt je Nacht“
        bool summer=v.F.Season==1;  // ↳ Initialisiert summer mit v.F.Season==1
        int w=v.WearOf(id);v.WearAtDusk([id]);  // ↳ Initialisiert w mit v.WearOf(id)
        Check(v.WearOf(id)==w+2+(summer?1:0),"Nutzung");  // ↳ Prüft „Nutzung“
        Good(v.ConfigureCold(id,2,2000));  // ↳ Ruft Good auf
        w=v.WearOf(id);v.WearAtDusk([id]);  // ↳ Setzt w auf v.WearOf(id)
        Check(v.WearOf(id)==w+3+(summer?1:0),"Belastung im Intensivbetrieb");  // ↳ Prüft „Belastung im Intensivbetrieb“
        var quote=v.ServiceQuote(id);  // ↳ Initialisiert quote mit v.ServiceQuote(id)
        decimal money=v.F.Money;  // ↳ Initialisiert money mit v.F.Money
        Good(v.Service(id));  // ↳ Ruft Good mit v.Service(id) auf
        Check(quote is {Ok:true,Broken:false,Cost:2.63m,Action:"Warten"}&&v.F.Money==money-2.63m&&v.WearOf(id)==0&&  // ↳ Prüft „vorbeugende Wartung über die Buchungsstelle“
            v.S.Upkeep!.Services==1&&v.F.Log.Expense.GetValueOrDefault("Instandhaltung")==2.63m,"vorbeugende Wartung über die Buchungsstelle");  // ↳ Verknüpft die Teilausdrücke mit ==
        Check(!v.Service(id).Ok,"keine doppelte Wartung");  // ↳ Prüft „keine doppelte Wartung“

        v.S.Upkeep!.Wear[id]=Valley.WearDue-1;  // ↳ Setzt v.S.Upkeep!.Wear[id] auf Valley.WearDue-1
        Good(v.Finish());  // ↳ Ruft Good mit v.Finish() auf
        Check(v.WearOf(id)==Valley.WearDue&&v.F.Reports[^1].Log.Events.Any(e=>e.Contains("Wartung fällig")),"Hinweis bei 70 %");  // ↳ Prüft „Hinweis bei 70 %“
        v.S.Upkeep.Wear[id]=Valley.WearFail-1;  // ↳ Setzt v.S.Upkeep.Wear[id] auf Valley.WearFail-1
        Good(v.Finish());v=Reload(v);  // ↳ Ruft Good mit v.Finish() auf
        Check(v.Broken(id)&&v.CoolingPlan().Single(x=>x.Site==id).Reason=="Ausgefallen"&&  // ↳ Prüft „Ausfall bei 100 %“
            v.F.Reports[^1].Log.Events.Any(e=>e.Contains("Kühlzelle ausgefallen")),"Ausfall bei 100 %");  // ↳ Ruft Any auf
        Good(v.Finish());  // ↳ Ruft Good mit v.Finish() auf
        Check(v.WearOf(id)==Valley.WearFail,"nicht über 100 %");  // ↳ Prüft „nicht über 100 %“
        Good(v.SetUpkeepRule(false));  // ↳ Ruft Good mit v.SetUpkeepRule(false) auf
        Check(!v.Broken(id)&&v.CoolingPlan().Single(x=>x.Site==id).Reason!="Ausgefallen"&&!v.Service(id).Ok,"Regel aus ohne Wirkung");  // ↳ Prüft „Regel aus ohne Wirkung“
        Good(v.SetUpkeepRule(true));  // ↳ Ruft Good mit v.SetUpkeepRule(true) auf
        var repair=v.ServiceQuote(id);  // ↳ Initialisiert repair mit v.ServiceQuote(id)
        money=v.F.Money;  // ↳ Setzt money auf v.F.Money
        Good(v.Service(id));  // ↳ Ruft Good mit v.Service(id) auf
        Check(repair is {Ok:true,Broken:true,Cost:10.50m,Action:"Reparieren"}&&v.F.Money==money-10.50m&&!v.Broken(id)&&  // ↳ Prüft „Reparatur“
            v.S.Upkeep!.Repairs==1&&v.S.Upkeep.Spent==13.13m,"Reparatur");  // ↳ Verknüpft die Teilausdrücke mit ==
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        Check(v.UpkeepRule&&v.S.Upkeep!.Services==1&&v.S.Upkeep.Repairs==1&&v.S.Upkeep.Spent==13.13m,"Speichern und Laden");  // ↳ Prüft „Speichern und Laden“
        var forged=Reload(v);forged.S.Upkeep!.Wear[id]=Valley.WearFail+1;Reject(forged);  // ↳ Initialisiert forged mit Reload(v)
        forged=Reload(v);forged.S.Upkeep!.Wear[id+999]=5;Reject(forged);  // ↳ Setzt forged auf Reload(v)
        v.S.Upkeep!.Wear[id]=40;  // ↳ Setzt v.S.Upkeep!.Wear[id] auf 40
        Good(v.ConfigureCold(id,1,200));Good(v.StripCold(id));  // ↳ Ruft Good auf
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        Check(v.WearOf(id)==0&&v.S.Upkeep!.Wear.Count==0,"Rückbau nimmt den Verschleiß mit");  // ↳ Prüft „Rückbau nimmt den Verschleiß mit“
        Console.WriteLine("OK VERSCHLEISS · ohne Regel 30 Nächte ohne Verschleiß · Alter 1, Nutzung 1, Intensiv 1 Punkt je Nacht · Wartung 2,63 € · Hinweis bei 70 % · Ausfall bei 100 % · Reparatur 10,50 € · Regel aus ohne Wirkung · Speichern, Laden und Rückbau");  // ↳ Gibt "OK VERSCHLEISS · ohne Regel 30… aus
    }  // ↳ Ende von Run
}  // ↳ Ende von UpkeepTests
