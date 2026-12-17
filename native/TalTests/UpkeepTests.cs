using Bloom;
using Tal;

// Verschleiß und Wartung der Kühlzellen als freiwillige Regel (BP-071.07).
static class UpkeepTests
{
    static void Check(bool ok,string text){if(!ok)throw new Exception("Verschleiß · "+text);}
    static void Good(Result r)=>Check(r.Ok,r.Message);
    static Valley Reload(Valley v)=>ValleyStore.Decode(ValleyStore.Encode(v));
    static void Reject(Valley v){
        try{ValleyStore.Encode(v);Check(false,"Manipulierter Verschleiß angenommen");}
        catch(InvalidDataException){}
    }
    static Valley Cell(bool rule,out int id){
        var v=Valley.Create(263);v.F.Money=400;
        Good(v.Build("shed",new(4,3)));
        id=v.At(new(4,3))!.Id;
        Good(v.Install(id));
        if(rule)Good(v.SetUpkeepRule(true));
        return v;
    }
    public static void Run(){
        var off=Cell(false,out int id);
        for(int i=0;i<30;i++)Good(off.Finish());
        off=Reload(off);
        Check(off.S.Upkeep==null&&off.WearOf(id)==0&&!off.Broken(id)&&off.ServiceQuote(id).Reason=="Verschleiß und Wartung sind aus.","ohne Regel kein Verschleiß");

        var v=Cell(true,out id);
        Check(!v.SetUpkeepRule(true).Ok&&v.ServiceQuote(id) is {Ok:false,Wear:0},"frisch eingebaut");
        for(int i=0;i<10;i++)Good(v.Finish());
        v=Reload(v);
        Check(v.WearOf(id)==10&&v.CoolingPlan().Single(x=>x.Site==id).Reason=="Kein Kühlbedarf","Alter: ein Punkt je Nacht");
        bool summer=v.F.Season==1;
        int w=v.WearOf(id);v.WearAtDusk([id]);
        Check(v.WearOf(id)==w+2+(summer?1:0),"Nutzung");
        Good(v.ConfigureCold(id,2,2000));
        w=v.WearOf(id);v.WearAtDusk([id]);
        Check(v.WearOf(id)==w+3+(summer?1:0),"Belastung im Intensivbetrieb");
        var quote=v.ServiceQuote(id);
        decimal money=v.F.Money;
        Good(v.Service(id));
        Check(quote is {Ok:true,Broken:false,Cost:2.63m,Action:"Warten"}&&v.F.Money==money-2.63m&&v.WearOf(id)==0&&
            v.S.Upkeep!.Services==1&&v.F.Log.Expense.GetValueOrDefault("Instandhaltung")==2.63m,"vorbeugende Wartung über die Buchungsstelle");
        Check(!v.Service(id).Ok,"keine doppelte Wartung");

        v.S.Upkeep!.Wear[id]=Valley.WearDue-1;
        Good(v.Finish());
        Check(v.WearOf(id)==Valley.WearDue&&v.F.Reports[^1].Log.Events.Any(e=>e.Contains("Wartung fällig")),"Hinweis bei 70 %");
        v.S.Upkeep.Wear[id]=Valley.WearFail-1;
        Good(v.Finish());v=Reload(v);
        Check(v.Broken(id)&&v.CoolingPlan().Single(x=>x.Site==id).Reason=="Ausgefallen"&&
            v.F.Reports[^1].Log.Events.Any(e=>e.Contains("Kühlzelle ausgefallen")),"Ausfall bei 100 %");
        Good(v.Finish());
        Check(v.WearOf(id)==Valley.WearFail,"nicht über 100 %");
        Good(v.SetUpkeepRule(false));
        Check(!v.Broken(id)&&v.CoolingPlan().Single(x=>x.Site==id).Reason!="Ausgefallen"&&!v.Service(id).Ok,"Regel aus ohne Wirkung");
        Good(v.SetUpkeepRule(true));
        var repair=v.ServiceQuote(id);
        money=v.F.Money;
        Good(v.Service(id));
        Check(repair is {Ok:true,Broken:true,Cost:10.50m,Action:"Reparieren"}&&v.F.Money==money-10.50m&&!v.Broken(id)&&
            v.S.Upkeep!.Repairs==1&&v.S.Upkeep.Spent==13.13m,"Reparatur");
        v=Reload(v);
        Check(v.UpkeepRule&&v.S.Upkeep!.Services==1&&v.S.Upkeep.Repairs==1&&v.S.Upkeep.Spent==13.13m,"Speichern und Laden");
        var forged=Reload(v);forged.S.Upkeep!.Wear[id]=Valley.WearFail+1;Reject(forged);
        forged=Reload(v);forged.S.Upkeep!.Wear[id+999]=5;Reject(forged);
        v.S.Upkeep!.Wear[id]=40;
        Good(v.ConfigureCold(id,1,200));Good(v.StripCold(id));
        v=Reload(v);
        Check(v.WearOf(id)==0&&v.S.Upkeep!.Wear.Count==0,"Rückbau nimmt den Verschleiß mit");
        Console.WriteLine("OK VERSCHLEISS · ohne Regel 30 Nächte ohne Verschleiß · Alter 1, Nutzung 1, Intensiv 1 Punkt je Nacht · Wartung 2,63 € · Hinweis bei 70 % · Ausfall bei 100 % · Reparatur 10,50 € · Regel aus ohne Wirkung · Speichern, Laden und Rückbau");
    }
}
