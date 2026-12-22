using static Tal.FarmFixtures;  // ↳ Verwendet die gemeinsamen Hofproben für Spielstände.
using Tal;  // ↳ Importiert Tal
using Bloom;  // ↳ Importiert Bloom
static class CounselTests  // ↳ Definiert die Klasse CounselTests
{  // ↳ Beginn von CounselTests
    static void Check(bool ok,string detail){if(!ok)throw new InvalidOperationException("Hofrat · "+detail);}  // ↳ Definiert die Aktion Check
    public static void Run(){  // ↳ Definiert die Aktion Run
        Courses();  // ↳ Ruft Courses auf
        var v=Valley.Create(263);  // ↳ Initialisiert v mit Valley.Create(263)
        var bytes=ValleyStore.Encode(v);  // ↳ Initialisiert bytes mit ValleyStore.Encode(v)
        var first=v.Counsel().ToList();  // ↳ Initialisiert first mit eine Liste aus v.Counsel()
        Check(first.Single().Topic=="garden"&&v.Counsel(v.F.Money+.01m).First() is {Group:AdviceGroup.Geld,Urgency:0},"Budget oder Einstieg");  // ↳ Prüft „Budget oder Einstieg“
        Check(ValleyStore.Encode(v).SequenceEqual(bytes),"Vorschau verändert Geld oder Spielstand");  // ↳ Prüft „Vorschau verändert Geld oder Spielstand“
        v.Remember("topic/garden",launch:true);v.Remember("topic/garden",launch:true);  // ↳ Ruft v.Remember auf
        Check(ValleyStore.Encode(v).SequenceEqual(bytes),"Reines Navigieren verändert den Spielstand");  // ↳ Prüft „Reines Navigieren verändert den Spielstand“
        v.FlushNotes();Check(ValleyStore.Decode(ValleyStore.Encode(v)).HelpState.Shelf.Opened.Single()=="garden","Verlauf bei der Sicherung");  // ↳ Ruft v.FlushNotes auf
        v.Remember("term/Leitfähigkeit EC",true);  // ↳ Ruft v.Remember auf
        var options=v.HelpState;  // ↳ Initialisiert options mit v.HelpState
        v.ConfigureGuide(options with{Library=options.Shelf with{Silent=[AdviceGroup.Geld],Understood=["pickup"]}});  // ↳ Ruft v.ConfigureGuide auf
        var copy=ValleyStore.Decode(ValleyStore.Encode(v));  // ↳ Initialisiert copy mit ValleyStore.Decode(ValleyStore.Encode(v))
        Check(copy.HelpState.Shelf.Opened.Single()=="garden"&&copy.HelpState.Shelf.Recent.Single()=="topic/garden"&&  // ↳ Prüft „Merken und stummschalten“
            copy.HelpState.Shelf.Bookmarks.Single()=="term/Leitfähigkeit EC"&&!copy.Counsel(200).Any(x=>x.Group==AdviceGroup.Geld),"Merken und stummschalten");  // ↳ Verknüpft die Teilausdrücke mit ==
        Check(!copy.Counsel().Any(x=>x.Topic=="garden")&&copy.Discovery(copy.Possibilities().Single(e=>e.Key=="garden"))=="Geöffnet","Einstieg wiederholt");  // ↳ Prüft „Einstieg wiederholt“
        Check(!(options with{Library=new(){Understood=["missing"]}}).Valid()&&  // ↳ Prüft „Beschädigte Hilfedaten“
              !(options with{Library=new(){Silent=[AdviceGroup.Geld,AdviceGroup.Geld]}}).Valid()&&  // ↳ Ergänzt die Argumente von Check
              !(options with{Library=new(){Bookmarks=["a/\n"]}}).Valid(),"Beschädigte Hilfedaten");  // ↳ Ergänzt die Argumente von Check
        v=Valley.Create(19);v.F.Money=500;  // ↳ Setzt v auf Valley.Create(19)
        var bulk=v.QuoteBasket([new("compost",12)]);  // ↳ Initialisiert bulk mit v.QuoteBasket([new("compost",12)])
        Check(v.Checkout(bulk).Ok&&v.Counsel().Any(a=>a.Topic=="pickup"&&a.Effect.Contains("6 Ladungen")),"Gewicht und Ladungen");  // ↳ Prüft „Gewicht und Ladungen“
        v=Valley.Create(263);  // ↳ Setzt v auf Valley.Create(263)
        v.F.House["radish"][1]=v.F.Capacity(false);  // ↳ Setzt v.F.House["radish"][1] auf v.F.Capacity(false)
        v.F.Bag["radish"][1]=v.F.Capacity(true)-2;  // ↳ Setzt v.F.Bag["radish"][1] auf v.F.Capacity(true)-2
        v.S.Lots.Add(new(1,"radish",1,v.Stock,v.F.Day,v.F.Day));  // ↳ Ergänzt new(1,"radish",1,v.Stock,v.F.Day… in v.S.Lots
        var advice=v.Counsel().ToList();  // ↳ Initialisiert advice mit eine Liste aus v.Counsel()
        Check(v.ForecastNight().Loss==v.Stock&&advice[0].Topic=="night"&&advice.Any(a=>a.Topic=="inventory"),"Frist vor Platzbedarf");  // ↳ Prüft „Frist vor Platzbedarf“
        var keys=Explanation.All.Keys.ToHashSet();  // ↳ Initialisiert keys mit Explanation.All.Keys.ToHashSet()
        Check(advice.All(a=>keys.Contains(a.Topic)&&keys.Contains(a.Alternative)&&a.Cause!=""&&a.Effect!=""&&a.Action!=""),"Erklärungen und Wege");  // ↳ Prüft „Erklärungen und Wege“
        Check(v.Possibilities().All(x=>keys.Contains(x.Key)&&x.Reason!=""&&x.Link!=""&&x.Detail!=""&&  // ↳ Prüft „Merkmale und Ziele“
            Enum.IsDefined(x.Go)&&(x.Go!=Destination.Build||Valley.Plannable(x.Plan))&&(!x.Planned||!x.Ready)),"Merkmale und Ziele");  // ↳ Ein Bauziel muss planbar sein, also ein Bauplan, der Bienenstand (BP-052.01) oder der Offenstall (BP-052.02).
        Console.WriteLine("OK HOFRAT · Budget, Kapazität, Nachtverlust, sechs Ladungen, Priorität, Ziele, Profil, Verlauf und beschädigte Daten");  // ↳ Gibt "OK HOFRAT · Budget, Kapazität,… aus
    }  // ↳ Ende von Run
    static void Courses(){  // ↳ Definiert die Aktion Courses
        static void Run(Valley v,Result result){  // ↳ Definiert die lokale Funktion Run
         Check(result.Ok,result.Message);  // ↳ Prüft result.Ok
         for(int i=0;i<10000&&v.Busy;i++)v.Advance(.05);  // ↳ Wiederholt den Schritt, solange i<10000&&v.Busy
         Check(!v.Busy,"Auftrag nicht abgeschlossen");  // ↳ Prüft „Auftrag nicht abgeschlossen“
        }  // ↳ Ende von Run
        var g=Valley.Create(263);g.F.Money=500;  // ↳ Initialisiert g mit Valley.Create(263)
        g.StudyCourse("pump_auto",true);  // ↳ Ruft g.StudyCourse auf
        Check(!g.CheckLesson(),"Ohne Station");  // ↳ Prüft „Ohne Station“
        Cell inside=new(0,0),outside=new(-4,-2);  // ↳ Legt inside, outside vom Typ Cell an
        Check(g.Build("glass",inside).Ok&&g.Build("pump",new(-3,1)).Ok,"Versuchsaufbau");  // ↳ Prüft „Versuchsaufbau“
        Run(g,g.Order("hoe",outside));  // ↳ Ruft Run auf
        g.F.Forecast="rain";Check(g.Finish().Ok,"Tagesabschluss");  // ↳ Setzt g.F.Forecast auf "rain"
        Run(g,g.Order("sow",inside,"radish"));Run(g,g.Order("sow",outside,"radish"));  // ↳ Ruft Run auf
        Check(g.CheckLesson()&&g.CheckLesson()&&!g.CheckLesson(),"Nur Planung");  // ↳ Prüft „Nur Planung“
        g=Reload(g);g.F.Forecast="rain";Check(g.Finish().Ok&&g.S.Water.Pumped==5,"Pumpvorgang");  // ↳ Setzt g auf Reload(g)
        Check(g.CheckLesson()&&g.Lesson==null,"Kursende");  // ↳ Prüft „Kursende“
        g.StudyCourse("pump_auto",true);  // ↳ Ruft g.StudyCourse auf
        Check(g.CheckLesson()&&g.CheckLesson()&&!g.CheckLesson(),"Doppelte Anrechnung");  // ↳ Prüft „Doppelte Anrechnung“
        Console.WriteLine("OK Automatik · Regenstation und Gewächshaus, Prognose, Neuladen, 5 l echte Abgabe, Wiederholung wartet auf neue Abgabe");  // ↳ Gibt "OK Automatik · Regenstation und… aus
        var v=Valley.Create(263);v.F.Money=500;  // ↳ Initialisiert v mit Valley.Create(263)
        v.StudyCourse("move",true);  // ↳ Ruft v.StudyCourse auf
        Check(!v.CheckLesson()&&v.Build("shed",new(4,3)).Ok&&v.CheckLesson(),"Schuppen");  // ↳ Prüft „Schuppen“
        int id=v.At(new(4,3))!.Id;  // ↳ Initialisiert id mit v.At(new(4,3))!.Id
        Check(!v.CheckLesson()&&v.Lesson?.Topic=="cool","Kühlzelle vor der ersten Tour erklären");  // ↳ Prüft „Kühlzelle vor der ersten Tour erklären“
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        Check(v.Install(id).Ok&&v.CheckLesson()&&!v.CheckLesson(),"Kühlzelle");  // ↳ Prüft „Kühlzelle“
        Run(v,v.Order("hoe",inside));Run(v,v.Order("sow",inside,"radish"));  // ↳ Ruft Run auf
        Run(v,v.Irrigate(inside,inside,10));  // ↳ Ruft Run auf
        Check(v.Finish().Ok&&v.Finish().Ok,"Wachstum");  // ↳ Prüft „Wachstum“
        Run(v,v.Order("harvest",inside));  // ↳ Ruft Run auf
        var lot=v.S.Lots.First();var plan=v.PlanFreight(new(0,id,1,Lot:lot.Id));  // ↳ Initialisiert lot mit v.S.Lots.First()
        Check(plan.CanStart&&!v.CheckLesson(),"Frachtvorschau · "+plan.Reason);  // ↳ Prüft plan.CanStart&&!v.CheckLesson()
        Check(v.Send(plan).Ok&&!v.CheckLesson(),"Nur beauftragt");  // ↳ Prüft „Nur beauftragt“
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        for(int i=0;i<10000&&v.Busy;i++)v.Advance(.05);  // ↳ Wiederholt den Schritt, solange i<10000&&v.Busy
        Check(v.Stored(id)==1&&v.CheckLesson()&&v.VisitGuideView("plans")&&v.Lesson==null,"Entladen");  // ↳ Prüft „Entladen“
        Console.WriteLine("OK KÜHLTRANSPORT · Schuppen, Kühlzelle, Beet, Saat, Gießen, Ernte, Fracht, Fortsetzung während der Fahrt, Entladung und Lieferplan");  // ↳ Gibt "OK KÜHLTRANSPORT · Schuppen,… aus
        var f=Valley.Create(263);  // ↳ Initialisiert f mit Valley.Create(263)
        Check(f.SetMoneyRules(new(CreditRisk.Normal,true,false)).Ok,"Regeln");  // ↳ Prüft „Regeln“
        Check(f.AcceptFinance(f.FinancePlan(CreditAction.Borrow,25,2)).Ok,"Kredit");  // ↳ Prüft „Kredit“
        f=Reload(f);  // ↳ Setzt f auf Reload(f)
        decimal limit=f.F.Money-f.RequiredCash;  // ↳ Initialisiert limit mit f.F.Money-f.RequiredCash
        Check(f.RequiredCash>0&&f.Counsel(limit+.01m).Any(x=>x.Topic=="history")&&!f.Counsel(limit).Any(x=>x.Topic=="history"),"Ratenprüfung");  // ↳ Prüft „Ratenprüfung“
        Console.WriteLine("OK Hofkasse · 25 Euro Kredit, Warnschwelle für nächste Rate bis auf einen Cent geprüft");  // ↳ Gibt "OK Hofkasse · 25 Euro Kredit,… aus
    }  // ↳ Ende von Courses
}  // ↳ Ende von CounselTests
