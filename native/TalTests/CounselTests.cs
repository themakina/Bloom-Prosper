using Tal;
using Bloom;
static class CounselTests
{
    static void Check(bool ok,string detail){if(!ok)throw new InvalidOperationException("Hofrat · "+detail);}
    public static void Run(){
        Courses();
        var v=Valley.Create(263);
        var bytes=ValleyStore.Encode(v);
        var first=v.Counsel().ToList();
        Check(first.Single().Topic=="garden"&&v.Counsel(v.F.Money+.01m).First() is {Group:AdviceGroup.Geld,Urgency:0},"Budget oder Einstieg");
        Check(ValleyStore.Encode(v).SequenceEqual(bytes),"Vorschau verändert Geld oder Spielstand");
        v.Remember("topic/garden",launch:true);v.Remember("topic/garden",launch:true);
        Check(ValleyStore.Encode(v).SequenceEqual(bytes),"Reines Navigieren verändert den Spielstand");
        v.FlushNotes();Check(ValleyStore.Decode(ValleyStore.Encode(v)).HelpState.Shelf.Opened.Single()=="garden","Verlauf bei der Sicherung");
        v.Remember("term/Leitfähigkeit EC",true);
        var options=v.HelpState;
        v.ConfigureGuide(options with{Library=options.Shelf with{Silent=[AdviceGroup.Geld],Understood=["pickup"]}});
        var copy=ValleyStore.Decode(ValleyStore.Encode(v));
        Check(copy.HelpState.Shelf.Opened.Single()=="garden"&&copy.HelpState.Shelf.Recent.Single()=="topic/garden"&&
            copy.HelpState.Shelf.Bookmarks.Single()=="term/Leitfähigkeit EC"&&!copy.Counsel(200).Any(x=>x.Group==AdviceGroup.Geld),"Merken und stummschalten");
        Check(!copy.Counsel().Any(x=>x.Topic=="garden")&&copy.Discovery(copy.Possibilities().Single(e=>e.Key=="garden"))=="Geöffnet","Einstieg wiederholt");
        Check(!(options with{Library=new(){Understood=["missing"]}}).Valid()&&
              !(options with{Library=new(){Silent=[AdviceGroup.Geld,AdviceGroup.Geld]}}).Valid()&&
              !(options with{Library=new(){Bookmarks=["a/\n"]}}).Valid(),"Beschädigte Hilfedaten");
        v=Valley.Create(19);v.F.Money=500;
        var bulk=v.QuoteBasket([new("compost",12)]);
        Check(v.Checkout(bulk).Ok&&v.Counsel().Any(a=>a.Topic=="pickup"&&a.Effect.Contains("6 Ladungen")),"Gewicht und Ladungen");
        v=Valley.Create(263);
        v.F.House["radish"][1]=v.F.Capacity(false);
        v.F.Bag["radish"][1]=v.F.Capacity(true)-2;
        v.S.Lots.Add(new(1,"radish",1,v.Stock,v.F.Day,v.F.Day));
        var advice=v.Counsel().ToList();
        Check(v.ForecastNight().Loss==v.Stock&&advice[0].Topic=="night"&&advice.Any(a=>a.Topic=="inventory"),"Frist vor Platzbedarf");
        var keys=Explanation.All.Keys.ToHashSet();
        Check(advice.All(a=>keys.Contains(a.Topic)&&keys.Contains(a.Alternative)&&a.Cause!=""&&a.Effect!=""&&a.Action!=""),"Erklärungen und Wege");
        Check(v.Possibilities().All(x=>keys.Contains(x.Key)&&x.Reason!=""&&x.Link!=""&&x.Detail!=""&&
            Enum.IsDefined(x.Go)&&(x.Go!=Destination.Build||Spec.Buildable.Contains(x.Plan))&&(!x.Planned||!x.Ready)),"Merkmale und Ziele");
        Console.WriteLine("OK HOFRAT · Budget, Kapazität, Nachtverlust, sechs Ladungen, Priorität, Ziele, Profil, Verlauf und beschädigte Daten");
    }
    static void Courses(){
        static void Run(Valley v,Result result){
         Check(result.Ok,result.Message);
         for(int i=0;i<10000&&v.Busy;i++)v.Advance(.05);
         Check(!v.Busy,"Auftrag nicht abgeschlossen");
        }
        static Valley Reload(Valley v)=>ValleyStore.Decode(ValleyStore.Encode(v));
        var g=Valley.Create(263);g.F.Money=500;
        g.StudyCourse("pump_auto",true);
        Check(!g.CheckLesson(),"Ohne Station");
        Cell inside=new(0,0),outside=new(-4,-2);
        Check(g.Build("glass",inside).Ok&&g.Build("pump",new(-3,1)).Ok,"Versuchsaufbau");
        Run(g,g.Order("hoe",outside));
        g.F.Forecast="rain";Check(g.Finish().Ok,"Tagesabschluss");
        Run(g,g.Order("sow",inside,"radish"));Run(g,g.Order("sow",outside,"radish"));
        Check(g.CheckLesson()&&g.CheckLesson()&&!g.CheckLesson(),"Nur Planung");
        g=Reload(g);g.F.Forecast="rain";Check(g.Finish().Ok&&g.S.Water.Pumped==5,"Pumpvorgang");
        Check(g.CheckLesson()&&g.Lesson==null,"Kursende");
        g.StudyCourse("pump_auto",true);
        Check(g.CheckLesson()&&g.CheckLesson()&&!g.CheckLesson(),"Doppelte Anrechnung");
        Console.WriteLine("OK Automatik · Regenstation und Gewächshaus, Prognose, Neuladen, 5 l echte Abgabe, Wiederholung wartet auf neue Abgabe");
        var v=Valley.Create(263);v.F.Money=500;
        v.StudyCourse("move",true);
        Check(!v.CheckLesson()&&v.Build("shed",new(4,3)).Ok&&v.CheckLesson(),"Schuppen");
        int id=v.At(new(4,3))!.Id;
        Check(!v.CheckLesson()&&v.Lesson?.Topic=="cool","Kühlzelle vor der ersten Tour erklären");
        v=Reload(v);
        Check(v.Install(id).Ok&&v.CheckLesson()&&!v.CheckLesson(),"Kühlzelle");
        Run(v,v.Order("hoe",inside));Run(v,v.Order("sow",inside,"radish"));
        Run(v,v.Irrigate(inside,inside,10));
        Check(v.Finish().Ok&&v.Finish().Ok,"Wachstum");
        Run(v,v.Order("harvest",inside));
        var lot=v.S.Lots.First();var plan=v.PlanFreight(new(0,id,1,Lot:lot.Id));
        Check(plan.CanStart&&!v.CheckLesson(),"Frachtvorschau · "+plan.Reason);
        Check(v.Send(plan).Ok&&!v.CheckLesson(),"Nur beauftragt");
        v=Reload(v);
        for(int i=0;i<10000&&v.Busy;i++)v.Advance(.05);
        Check(v.Stored(id)==1&&v.CheckLesson()&&v.VisitGuideView("plans")&&v.Lesson==null,"Entladen");
        Console.WriteLine("OK KÜHLTRANSPORT · Schuppen, Kühlzelle, Beet, Saat, Gießen, Ernte, Fracht, Fortsetzung während der Fahrt, Entladung und Lieferplan");
        var f=Valley.Create(263);
        Check(f.SetMoneyRules(new(CreditRisk.Normal,true,false)).Ok,"Regeln");
        Check(f.AcceptFinance(f.FinancePlan(CreditAction.Borrow,25,2)).Ok,"Kredit");
        f=Reload(f);
        decimal limit=f.F.Money-f.RequiredCash;
        Check(f.RequiredCash>0&&f.Counsel(limit+.01m).Any(x=>x.Topic=="history")&&!f.Counsel(limit).Any(x=>x.Topic=="history"),"Ratenprüfung");
        Console.WriteLine("OK Hofkasse · 25 Euro Kredit, Warnschwelle für nächste Rate bis auf einen Cent geprüft");
    }
}
