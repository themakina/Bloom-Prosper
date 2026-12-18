using Bloom;  // ↳ Importiert Bloom
using Tal;  // ↳ Importiert Tal

// Verschleiß und Wartung der Kühlzellen als freiwillige Regel (BP-071.07).
static class UpkeepTests  // ↳ Definiert die Klasse UpkeepTests
{  // ↳ Beginn von UpkeepTests
    static void Check(bool ok,string text){if(!ok)throw new Exception("Verschleiß · "+text);}  // ↳ Definiert die Aktion Check
    static void Good(Result r)=>Check(r.Ok,r.Message);  // ↳ Good liefert Check(r.Ok,r.Message)
    static Valley Reload(Valley v)=>ValleyStore.Decode(ValleyStore.Encode(v));  // ↳ Reload liefert ValleyStore.Decode(ValleyStore.Encode(v))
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
    public static void Run(){  // ↳ Definiert die Aktion Run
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
