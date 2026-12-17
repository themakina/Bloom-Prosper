using Godot;
using Bloom;
namespace Tal;

// Client probe for staff (BP-025, BP-024, BP-057). It walks the paths of a player:
// into the window, through hiring and the first booked shift, across a conflict about
// the one watering can to exactly one wage, and through saving and loading in mid-shift.
public partial class Main
{
    IEnumerable<int> StaffChecks(){
        phase="Personal";
        var primary=Store;int slot=Slot;Store=new(System.IO.Path.Combine(QaDir,"personal"));
        LoadWorld(Valley.Create(263));Open("");yield return 0;
        byte[] untouched=ValleyStore.Encode(V);
        void Tab(string name,int tab){
            Hit("Personal "+name);Must(Panel=="staff"&&Ui.StaffView.Tab==tab,"Abschnitt "+name);
        }
        void Until(Func<bool> done,string what){
            for(int i=0;i<9000&&!done();i++)V.Advance(.1);
            Must(done(),what);ObserveHof();
        }

        // Every way into the window. A farm without staff starts at the applications.
        Hit("Mehr");yield return 0;Hit("Personal");yield return 0;
        Must(Panel=="staff"&&Frozen&&Ui.StaffView is {Tab:2,Applicant:"tomke"}&&Applicant.All.All(a=>Ui.HasAction("Bewerbung "+a.Key)),"Mehr › Personal zeigt sechs Bewerbungen");
        int controls=Ui.AuditPremium();Shot("personal-bewerbungen");
        Hit("Bewerbung selma");yield return 0;
        Must(Ui.StaffView.Applicant=="selma","Bewerbung mit Tierpflege");Ui.AuditPremium();Shot("personal-tierpflege");
        Hit("Bewerbung tomke");yield return 0;
        Tab("Team",0);yield return 0;
        Must(Ui.HasAction("Bewerbungen ansehen"),"Leeres Team mit Rückweg");controls+=Ui.AuditPremium();
        Tab("Aufgaben",1);yield return 0;controls+=Ui.AuditPremium();
        Tab("Lohnbuch",3);yield return 0;controls+=Ui.AuditPremium();
        Tab("Vorrang",4);yield return 0;controls+=Ui.AuditPremium();
        KeyPress(Key.F1);yield return 0;
        Must(Ui.Explaining&&Ui.GuideTopic=="crew","Kontexthilfe im Fenster Personal");Ui.AuditSheet();
        KeyPress(Key.Escape);yield return 0;
        Open("");yield return 0;
        KeyPress(Key.X);yield return 0;Must(Panel=="staff","Taste X öffnet das Personal");
        KeyPress(Key.X);yield return 0;Must(Panel=="","Taste X schließt es wieder");
        Open("farm");yield return 0;Hit("Personal öffnen");yield return 0;Must(Panel=="staff","Betrieb führt zum Personal");
        Open("jobs");yield return 0;Hit("Hilfe und Lohn prüfen");yield return 0;Must(Panel=="staff","Arbeitsplan führt zum Personal");
        Open("find");yield return 0;
        var global=Ui.Widget<LineEdit>("global");
        global.GrabFocus();global.Text="Dienstplan";global.EmitSignal(LineEdit.SignalName.TextChanged,global.Text);yield return 0;
        Hit("Treffer Personal");yield return 0;Must(Panel=="staff","Hofsuche führt zum Personal");
        Open("");yield return 0;
        Ui.Explain("crew");yield return 0;Hit("Folgen prüfen");yield return 0;Hit("Entscheidung öffnen");yield return 0;
        Must(Panel=="staff"&&Ui.StaffView.Tab==2,"Hofrat führt zu den Bewerbungen");
        Open("");yield return 0;
        Must(V.S.Staff==null&&ValleyStore.Encode(V).SequenceEqual(untouched),"Lesen ändert den Hof nicht");
        GD.Print("OK PERSONAL FENSTER · Mehr, Taste X, Betrieb, Arbeitsplan, Hofsuche, Hofrat und Kontexthilfe führen hinein · 5 Abschnitte, 6 Bewerbungen · ",controls," Bedienflächen ohne Überlagerung · unveränderter Hof");

        // Four radish beds, sown by the owner and dry on the first morning.
        Cell[] beds=[new(0,0),new(2,0),new(4,0),new(6,0)];
        foreach(var at in beds){
            Must(Act(V.Order("hoe",at)),"Beet");Drain();
            Must(Act(V.Order("sow",at,"radish")),"Saat");Drain();
        }
        int[] ids=beds.Select(c=>V.At(c)!.Id).ToArray();
        decimal cash=V.F.Money;
        Must(V.OpenStaffTasks().Count(t=>t.Tool=="water")==4&&V.F.Minutes<480,"Vier trockene Beete vor acht Uhr");

        // Hiring costs nothing. The wage of a booked shift is due when the shift begins.
        Ui.OpenStaff();yield return 0;
        Hit("Bewerbung enno");yield return 0;Must(Ui.StaffView.Applicant=="enno","Bewerbung auswählen");
        Hit("Bewerbung tomke");yield return 0;
        Hit("Einstellen Aushilfe auf Abruf");yield return 0;
        var tomke=V.Employee("tomke")!;
        Must(tomke is {Kind:Contract.Aushilfe,Rate:3.91m,OnDuty:false}&&V.F.Money==cash&&Ui.StaffView is {Tab:0,Person:"tomke"}&&
            V.StaffTotals.Hires==1,"Einstellung ohne Kosten");
        controls=Ui.AuditPremium();Shot("personal-team");
        for(int i=0;i<4;i++){Hit("Dauer früher");yield return 0;}
        Must(!Ui.HasAction("Dauer früher"),"Kürzeste Schicht sind zwei Stunden");
        Hit("Schicht heute buchen");yield return 0;
        Must(tomke.Booked is {Start:480,Minutes:120} booked&&booked.Day==V.F.Day&&V.F.Money==cash&&V.Payroll.Count==0&&
            Ui.HasAction("Buchung absagen")&&!Ui.HasAction("Schicht heute buchen"),"Buchung noch ohne Lohn");
        Hit("Team Zuständigkeit");yield return 0;Hit("Selbstständig");yield return 0;
        Must(!tomke.Auto,"Wartet auf Zuteilung");controls+=Ui.AuditPremium();
        Open("");yield return 0;
        Until(()=>tomke.OnDuty,"Schichtbeginn um acht");
        const decimal wage=7.82m;
        Must(V.F.Money==cash-wage&&V.Payroll.Count==1&&V.Payroll[0]==new WageSlip(V.F.Day,"tomke",120,wage,"Schicht")&&
            tomke is {From:480,Until:600,Booked:null}&&V.WagesToday==wage,"Lohn beim Schichtbeginn gebucht");
        World.Camera(V,0,true);yield return 0;
        Must(World.CrewShown("tomke")&&Ui.HasAction("Personal im Dienst"),"Figur und Anzeige im Dienst");
        Shot("personal-hof");
        // Her name plate is a way into the window, like the plates of the other people on the farm.
        Must(Tool=="look"&&Ui.HasAction("Personal tomke"),"Namensschild im Dienst");
        Hit("Personal tomke");yield return 0;
        Must(Panel=="staff"&&Ui.StaffView is {Tab:0,Person:"tomke"}&&!Ui.HasAction("Personal tomke"),"Namensschild öffnet das Personal");
        Open("");yield return 0;

        // The owner takes the one watering can. The table says so and offers nothing it cannot keep.
        Must(Act(V.Order("water",beds[0])),"Eigener Gießauftrag");
        Ui.OpenStaff(1);yield return 0;
        var refused=V.QuoteStaff("tomke","water",ids[1]);
        Must(V.CanUse=="bei dir"&&Ui.StaffView.Rows==4&&refused is {Ok:false,Code:"can"}&&refused.Reason.StartsWith("Die Gießkanne ist bei dir im Einsatz.")&&
            Ui.StaffCell("tomke","water",ids[1])=="Kanne belegt"&&!Ui.HasAction($"Zuteilen tomke water {ids[1]}")&&
            Ui.StaffCell("tomke","water",ids[0])=="vergeben","Gerätekonflikt in der Aufgabenliste");
        controls+=Ui.AuditPremium();Shot("personal-konflikt");
        // Handing over moves the owner's own order to her unchanged, together with the watering can.
        Tab("Team",0);yield return 0;Hit("Team Zuständigkeit");yield return 0;
        Hit("Aufträge übergeben");yield return 0;
        Must(V.Player.Jobs.Count==0&&tomke.Body.Jobs.Count==1&&tomke.Body.Jobs[0] is {Tool:"water"} handed&&handed.Id==ids[0]&&
            V.CanUse=="bei Tomke"&&!Ui.HasAction("Aufträge übergeben"),"Übergabe mit Gießkanne");
        Open("");yield return 0;
        Until(()=>tomke.Body.Jobs.Count==0,"Übergebenes Beet gegossen");
        Must(V.Game.Wet(V.F.Find(ids[0])!)&&V.CanUse=="frei"&&V.StaffTotals.Tasks==1&&V.F.Money==cash-wage,"Übergebener Auftrag erledigt, Gießkanne frei");

        // Now the same job has a time and a share of the wage. One click assigns it.
        Ui.OpenStaff(1);yield return 0;
        var quote=V.QuoteStaff("tomke","water",ids[1]);
        string offer=$"{Valley.Clock((int)quote.Start)}–{Valley.Clock((int)Math.Ceiling(quote.End))} · {Euro.Show(quote.Cost)}";
        Must(quote is {Ok:true,Kit:"Gießkanne"}&&quote.Cost>0&&quote.End<=tomke.Until&&Ui.StaffView.Rows==3&&
            Ui.StaffCell("tomke","water",ids[1])==offer,"Zeit und Lohnanteil je Aufgabe");
        Hit($"Zuteilen tomke water {ids[1]}");yield return 0;
        Must(tomke.Body.Jobs.Count==1&&V.CanUse=="bei Tomke"&&Ui.StaffCell("tomke","water",ids[1])=="eingeteilt"&&V.F.Money==cash-wage,"Zuteilung ohne weitere Kosten");
        Hit($"Zuteilen tomke water {ids[2]}");yield return 0;Hit($"Zuteilen tomke water {ids[3]}");yield return 0;
        Must(tomke.Body.Jobs.Count==3,"Drei Aufträge bei Tomke");controls+=Ui.AuditPremium();
        Open("");yield return 0;
        Must(!Act(V.Order("water",beds[2]))&&V.Message.StartsWith("Tomke Harms ist hier bereits eingeteilt")&&V.Player.Jobs.Count==0,"Kein zweiter Einsatz am selben Beet");

        // Stopping frees the can at once. Afterwards the work is open again and can be assigned anew.
        Ui.OpenStaff(0,"tomke");yield return 0;
        // Die rechte Spalte zeigt einen Bereich zur Zeit: erst Schicht, dann Zuständigkeit.
        Must(Ui.HasAction("Schicht beenden")&&!Ui.HasAction("Aufträge stoppen"),"Team im Dienst");controls+=Ui.AuditPremium();
        Hit("Team Zuständigkeit");yield return 0;Must(Ui.HasAction("Aufträge stoppen")&&!Ui.HasAction("Schicht beenden"),"Zuständigkeit im Dienst");
        Hit("Aufträge stoppen");yield return 0;
        Must(tomke.Body.Jobs.Count==0&&!tomke.Auto&&V.CanUse=="frei"&&V.OpenStaffTasks().Count(t=>t.Holder=="")==3,"Abbruch gibt Gießkanne und Aufträge frei");
        // Set to work on her own again, she takes the nearest open job without a click.
        Hit("Selbstständig");yield return 0;
        Must(tomke.Auto,"Arbeitet wieder selbstständig");
        Open("");yield return 0;
        Until(()=>tomke.Body.Jobs.Count>0,"Tomke greift selbst zu");
        Must(tomke.Body.Jobs.Any(j=>j.Tool=="water")&&tomke.Body.Jobs.Count(j=>j.Tool=="water")==1&&V.CanUse=="bei Tomke"&&V.Player.Jobs.Count==0,"Selbstständige Übernahme");
        GD.Print("OK PERSONAL SPIEL · Tomke Harms als Aushilfe eingestellt, Schicht 08:00–10:00 gebucht, Lohn ",Euro.Show(wage)," einmal beim Schichtbeginn · Namensschild führt ins Fenster · Gießkanne erst beim Spieler („Kanne belegt“), eigener Auftrag samt Gießkanne übergeben und erledigt · Zuteilung mit Zeit und Lohnanteil ",Euro.Show(quote.Cost)," · Abbruch gibt die Gießkanne frei, danach greift sie selbstständig zu · ",controls," Bedienflächen ohne Überlagerung");

        // Save while she is on her way. After loading she finishes the three beds on her own and nothing is booked twice.
        Until(()=>tomke.Body.Next!=null||tomke.Body.Work>0,"Tomke unterwegs");
        Slot=3;Must(Save(false),"Speichern in der Schicht");
        var farm=V;Load(3);yield return 0;
        tomke=V.Employee("tomke")!;
        Must(V!=farm&&!Store.Recovered&&tomke is {OnDuty:true,Auto:true,Body.Jobs.Count:>=1}&&V.Payroll.Count==1&&V.F.Money==cash-wage&&
            ValleyStore.Encode(V).SequenceEqual(ValleyStore.Encode(farm)),"Schicht nach dem Laden");
        World.Camera(V,0,true);yield return 0;
        Must(World.CrewShown("tomke"),"Figur nach dem Laden");
        Until(()=>tomke.Body.Jobs.Count==0,"Drei Beete gegossen");
        Must(ids.All(id=>V.Game.Wet(V.F.Find(id)!))&&V.StaffTotals.Tasks==4&&V.Payroll.Count==1&&V.F.Money==cash-wage&&V.CanUse=="frei","Vier Arbeiten je einmal, ein Lohn");
        Until(()=>!tomke.OnDuty,"Schichtende um zehn");
        World.Camera(V,0,true);yield return 0;
        Must(V.Payroll.Count==1&&V.F.Money==cash-wage&&!World.CrewShown("tomke")&&!Ui.HasAction("Personal im Dienst")&&
            V.BookingBlock("tomke",V.F.Day,720,120)=="Tomke Harms hatte heute schon eine Schicht.","Nach der Schicht");
        Ui.OpenStaff(3);yield return 0;
        Must(Ui.StaffView.Tab==3,"Lohnbuch");controls=Ui.AuditPremium();Shot("personal-lohnbuch");

        // A fixed contract: weekly plan, then the end of the contract with the severance named before it is paid.
        Tab("Bewerbungen",2);yield return 0;
        Hit("Bewerbung kalle");yield return 0;Hit("Einstellen Teilzeit");yield return 0;
        var kalle=V.Employee("kalle")!;
        Must(kalle is {Kind:Contract.Teilzeit,Rate:2.60m,Days:0b0010101,Start:480}&&Ui.StaffView is {Tab:0,Person:"kalle"}&&V.F.Money==cash-wage,"Teilzeitvertrag");
        controls+=Ui.AuditPremium();Shot("personal-teilzeit");
        Hit("Diensttag Mo");yield return 0;
        Must(!Ui.HasAction("Dienstplan speichern"),"Zwei Tage sind kein Teilzeitplan");
        Hit("Diensttag Do");yield return 0;Hit("Dienstbeginn später");yield return 0;
        Hit("Dienstplan speichern");yield return 0;
        Must(kalle is {Days:0b0011100,Start:510},"Dienstplan Mi, Do und Fr ab 08:30");
        Hit("Team Lohn und Entwicklung");yield return 0;Hit("Kündigen");yield return 0;
        Must(Ui.HasAction("Kündigung bestätigen")&&Ui.HasAction("Kündigung abbrechen")&&!Ui.HasAction("Kündigen"),"Rückfrage vor der Kündigung");
        Ui.AuditPremium();
        Hit("Kündigung abbrechen");yield return 0;Must(V.Employee("kalle")!=null&&Ui.HasAction("Kündigen"),"Abbruch behält den Vertrag");
        Hit("Kündigen");yield return 0;Hit("Kündigung bestätigen");yield return 0;
        const decimal severance=10.40m;
        Must(V.Employee("kalle")==null&&V.Crew.Count()==1&&V.F.Money==cash-wage-severance&&V.Payroll.Count==2&&
            V.Payroll[^1]==new WageSlip(V.F.Day,"kalle",0,severance,"Abfindung")&&V.HireBlock("kalle").Contains("erst ab Tag"),"Abfindung einmal gebucht");
        Slot=2;Must(Save(false),"Speichern nach der Kündigung");
        var before=V;Load(2);yield return 0;
        Must(V!=before&&!Store.Recovered&&V.Crew.Count()==1&&V.Payroll.Count==2&&V.F.Money==cash-wage-severance&&
            ValleyStore.Encode(V).SequenceEqual(ValleyStore.Encode(before)),"Personal nach dem Laden");
        Ui.OpenStaff();yield return 0;
        Must(Ui.StaffView is {Tab:0,Person:"tomke"},"Fenster nach dem Laden");
        GD.Print("OK PERSONAL LADEN · mitten in der Schicht gespeichert, drei Beete nach dem Laden selbstständig und je einmal gegossen, weiter 1 Lohnzettel über ",Euro.Show(wage)," · Teilzeitvertrag mit Dienstplan, Kündigung nach Rückfrage, Abfindung ",Euro.Show(severance)," einmal · Hofkasse ",Euro.Show(V.F.Money));

        // Development of a fixed contract on a new farm with 32 €: course, raise, bonus,
        // a shift the farm cannot pay and a wish for leave.
        Open("");LoadWorld(Valley.Create(263));yield return 0;
        cash=V.F.Money;
        Ui.OpenStaff();yield return 0;
        Hit("Bewerbung frieda");yield return 0;Hit("Einstellen Vollzeit");yield return 0;
        var frieda=V.Employee("frieda")!;
        Must(frieda is {Kind:Contract.Vollzeit,Rate:2.02m,Days:0b0011111,Start:480,Holidays:0}&&Ui.StaffView is {Tab:0,Person:"frieda"}&&
            !Ui.HasAction("Urlaub geben")&&!Ui.HasAction("Spezialisieren"),"Vollzeitvertrag ohne Urlaubstag");
        Must(Ui.Locked("Tagesplanung")&&Ui.TipFor("Tagesplanung")=="Frieda Albrecht braucht in einem Fach mindestens Stufe 3."&&V.Foreman==null,
            "Tagesplanung verlangt Stufe 3 · "+Ui.TipFor("Tagesplanung"));
        Hit("Team Lohn und Entwicklung");yield return 0;Choose("staff-course",2);yield return 0;
        Must(!Ui.HasAction("Fortbildung buchen")&&!Ui.HasAction("Spezialisieren")&&V.CourseBlock("frieda","animals")=="Die Fortbildung kostet 36,00 €.","Kurs Tierpflege übersteigt die Kasse");
        Choose("staff-course",3);yield return 0;
        Hit("Fortbildung buchen");yield return 0;
        Must(frieda.Study is {Field:"trade"} study&&study.Until==V.F.Day+1&&V.F.Money==cash-18&&V.Payroll[^1]==new WageSlip(V.F.Day,"frieda",0,18m,"Fortbildung")&&
            !Ui.HasAction("Fortbildung buchen"),"Kurs einmal gebucht");
        Hit("Lohn erhöhen");yield return 0;
        Must(frieda is {Rate:2.22m,Raises:1}&&V.F.Money==cash-18,"Lohnerhöhung ohne Sofortkosten");
        Hit("Prämie zahlen");yield return 0;
        Must(V.F.Money==cash-23&&V.Payroll[^1]==new WageSlip(V.F.Day,"frieda",0,5m,"Prämie")&&!Ui.HasAction("Prämie zahlen"),"Prämie einmal am Tag");
        controls=Ui.AuditPremium();
        Open("");yield return 0;
        // The course takes the next day, without a shift and without a wage. Afterwards she may push the barrow.
        for(int i=0;i<2;i++){var night=V.Finish();Must(night.Ok,night.Message);ObserveHof();}
        yield return 0;
        Must(V.F.Day==3&&frieda.Study==null&&Valley.Level(frieda,"trade")==1&&Valley.MayWheel(frieda)&&V.Payroll.Count==2,"Kurs abgeschlossen, Kurstag ohne Lohn");
        // The wage of her first shift is higher than the till. The shift does not begin, and a card says why.
        decimal till=V.F.Money,due=Valley.ShiftWage(frieda.Rate,480);
        Must(till<due&&V.PlannedShift(frieda,V.F.Day) is {Kind:"Schicht",Start:480},"Kasse unter dem Schichtlohn");
        Ui.ForgetAnnouncements();
        Until(()=>V.F.Minutes>=481,"Acht Uhr am dritten Tag");yield return 0;yield return 0;
        Must(!frieda.OnDuty&&V.Payroll.Count==2&&V.F.Money==till&&V.Notices.Any(n=>n.Text.Contains("konnte die Schicht nicht antreten"))&&
            Ui.CardPath=="crew"&&Ui.HasAction("Meldung ansehen"),"Unbezahlte Schicht mit Karte · "+Ui.CardPath);
        Hit("Meldung ansehen");yield return 0;
        Must(Panel=="staff"&&Ui.StaffView is {Tab:0,Person:"frieda"},"Karte führt zum Personal");
        // The first day of leave comes after two weeks, the wish by chance in a night. Both are set by hand here.
        int free=Enumerable.Range(V.F.Day+2,7).First(d=>V.PlannedShift(frieda,d) is {Kind:"Schicht"});
        frieda.Holidays=1;frieda.Wish=free;yield return 0;
        Must(Ui.HasAction("Urlaub genehmigen")&&Ui.HasAction("Urlaub ablehnen")&&!Ui.HasAction("Urlaub geben"),"Urlaubswunsch im Team");
        controls+=Ui.AuditPremium();
        Hit("Urlaub genehmigen");yield return 0;
        Must(frieda is {Wish:0,Holidays:0,Off:[var off]}&&off==free&&V.PlannedShift(frieda,free) is {Kind:"Urlaub"}&&!Ui.HasAction("Urlaub geben"),"Urlaub genehmigt");
        Slot=3;Must(Save(false),"Speichern mit Urlaub");
        before=V;Load(3);yield return 0;
        frieda=V.Employee("frieda")!;
        Must(V!=before&&!Store.Recovered&&frieda is {Rate:2.22m,Raises:1,Wish:0,Off:[var kept]}&&kept==free&&Valley.Level(frieda,"trade")==1&&
            ValleyStore.Encode(V).SequenceEqual(ValleyStore.Encode(before)),"Entwicklung nach dem Laden");
        GD.Print("OK PERSONAL ENTWICKLUNG · Frieda Albrecht in Vollzeit · Kurs Handel und Transport für 18,00 € mit einem Kurstag ohne Lohn, danach Schubkarre erlaubt · ",
            Euro.Show(frieda.Rate)," je Stunde nach der Lohnerhöhung, Prämie 5,00 € einmal am Tag · Schicht über ",Euro.Show(due)," bei ",Euro.Show(till),
            " Kasse beginnt nicht, Karte führt ins Fenster · Urlaub am Tag ",free," genehmigt und nach dem Laden erhalten · ",controls," Bedienflächen ohne Überlagerung");

        // Stable work (BP-025.06) on a new farm: two hens and a rooster, supplied by the owner on the first day.
        // Selma Aydin comes as a temp. She fills the trough with the one watering can, feeds and collects,
        // the owner grooms beside her, and the newest fertile egg stays in the nest for a brood.
        Open("");LoadWorld(Valley.Create(263));V.F.Money=500;yield return 0;
        Must(Act(V.Build("coop",new(-9,0))),"Stall gebaut");
        int coop=V.S.Flocks.Single().Id;
        foreach(var bird in new[]{"hen","hen","rooster"}){Must(Act(V.Poultry(coop,bird)),"Tier "+bird);Drain();}
        Must(Act(V.Game.Buy("wheat",20)),"Futter gekauft");
        foreach(var care in new[]{"feed","water"}){Must(Act(V.Poultry(coop,care)),"Erster Tag "+care);Drain();}
        var dawn=V.Finish();Must(dawn.Ok,dawn.Message);ObserveHof();yield return 0;
        var flock=V.S.Flocks.Single();
        Must(flock is {Feed:0,Water:0,Cared:false,CanBreed:true}&&flock.Eggs.Count==2&&V.F.Items["wheat"]==18,"Stall am zweiten Morgen");
        Ui.OpenStaff();yield return 0;
        Hit("Bewerbung selma");yield return 0;Hit("Einstellen Aushilfe auf Abruf");yield return 0;
        var selma=V.Employee("selma")!;
        string[] stable=Valley.StaffTools.Where(tool=>tool.StartsWith("hen_",StringComparison.Ordinal)).ToArray();
        Hit("Team Zuständigkeit");yield return 0;
        Must(selma is {Kind:Contract.Aushilfe,Auto:true}&&Ui.StaffView is {Tab:0,Person:"selma"}&&stable.Length==4&&
            stable.All(tool=>Ui.HasAction("Aufgabe "+tool)&&(Ui.ModeOf("Aufgabe "+tool)&FaceMode.Selected)!=0),"Stallarbeit ab der Einstellung");
        Hit("Team Schicht");yield return 0;
        for(int i=0;i<10&&Ui.HasAction("Dauer früher");i++){Hit("Dauer früher");yield return 0;}
        for(int i=0;i<4;i++){Hit("Dauer später");yield return 0;}
        controls=Ui.AuditPremium();
        Hit("Schicht heute buchen");yield return 0;
        Must(selma.Booked is {Start:480,Minutes:240},"Schicht 08:00–12:00 gebucht");
        decimal purse=V.F.Money,pay=Valley.ShiftWage(selma.Rate,240);
        Open("");yield return 0;
        Until(()=>selma.Body.Jobs.Count>0,"Erste Stallarbeit");
        Must(selma.Body.Jobs.Single().Tool=="hen_water"&&V.CanUse=="bei Selma"&&V.F.Money==purse-pay&&V.Payroll.Count==1,"Selma füllt die Tränke mit der Gießkanne");
        World.Camera(V,0,true);yield return 0;
        Must(World.CrewShown("selma"),"Figur am Stall");
        // The coop window names who is at work. The owner cannot take the same step twice.
        Open("info");Selected=coop;yield return 0;Hit("Stall öffnen");yield return 0;
        Must(Panel=="flock"&&Ui.Locked("Tränke füllen")&&Ui.TipFor("Tränke füllen").StartsWith("Selma Aydin ist für diese Stallarbeit bereits eingeteilt (Tränke füllen).")&&
            Ui.Locked("Kanne füllen")&&Ui.TipFor("Kanne füllen").StartsWith("Die Gießkanne ist für Selma Aydin reserviert (Tränke füllen · Hühnerstall).")&&
            Ui.HasAction("Pflegen")&&Ui.HasAction("Eier sammeln"),"Stallfenster nennt die Zuständige");
        controls+=Ui.AuditPremium();Shot("personal-stall");
        // In the task table the owner takes the grooming. Selma leaves it to him.
        Ui.OpenStaff(1);yield return 0;
        Must(Ui.StaffCell("selma","hen_water",coop)=="eingeteilt"&&Ui.HasAction($"Selbst hen_care {coop}"),"Stallarbeit in der Aufgabenliste");
        controls+=Ui.AuditPremium();
        Hit($"Selbst hen_care {coop}");yield return 0;
        Must(V.Player.Jobs.Count==1&&V.OpenStaffTasks().Single(t=>t.Tool=="hen_care").Holder=="Du"&&Ui.StaffCell("selma","hen_care",coop)=="vergeben","Pflege beim Hofbesitzer");
        Open("");yield return 0;
        Drain();
        Must(flock.Cared&&selma.Body.Jobs.All(j=>j.Tool!="hen_care"),"Eigene Pflege neben dem Personal");
        // Save inside her next step at the stable. After loading, every step is booked once.
        Until(()=>selma.Body.Work>0&&selma.Body.Jobs.FirstOrDefault()?.Tool is "hen_feed" or "hen_collect","Nächster Schritt am Stall");
        string step=selma.Body.Jobs[0].Tool;
        Slot=3;Must(Save(false),"Speichern am Stall");
        var penned=V;Load(3);yield return 0;
        selma=V.Employee("selma")!;flock=V.S.Flocks.Single();
        Must(V!=penned&&!Store.Recovered&&selma is {OnDuty:true,Body.Jobs.Count:1}&&ValleyStore.Encode(V).SequenceEqual(ValleyStore.Encode(penned)),"Stallrunde nach dem Laden");
        Until(()=>selma.Body.Jobs.Count==0&&selma.Load==null&&!V.OpenStaffTasks().Any(t=>t.Tool.StartsWith("hen_",StringComparison.Ordinal)),"Stallrunde beendet");
        Must(flock is {Water:2,Feed:2,Cared:true,CanBreed:true}&&flock.Eggs.Count==1&&flock.Eggs[0].Fertile&&V.F.Items["wheat"]==16&&V.F.Stats["eggs"]==1&&
            V.StaffTotals.Tasks==3&&V.Payroll.Count==1&&V.F.Money==purse-pay&&V.CanUse=="frei","Tränke, Futter und Eier je einmal, ein Lohn");
        Open("info");Selected=coop;yield return 0;Hit("Stall öffnen");yield return 0;
        Must(Ui.HasAction("Ei ausbrüten")&&Ui.TipFor("Tränke füllen")=="Die Tränke ist ausreichend gefüllt."&&Ui.TipFor("Füttern")=="Der Futtervorrat reicht aus.","Brutei im Nest, Stall versorgt");
        controls+=Ui.AuditPremium();
        GD.Print("OK PERSONAL STALL · Selma Aydin als Aushilfe mit allen vier Stallaufgaben eingestellt, Schicht 08:00–12:00, Lohn ",Euro.Show(pay)," einmal · ",
            "Tränke mit der Gießkanne, Stallfenster sperrt Tränke und Kanne mit ihrem Namen · Pflege aus der Aufgabenliste selbst übernommen · ",
            "mitten in „",Valley.Label(step),"“ gespeichert und geladen · Futter 2 Portionen, Tränke 2 l, 1 Ei je einmal, Brutei bleibt im Nest · ",controls," Bedienflächen ohne Überlagerung");

        // Sowing (BP-025.08) stays the owner's plan: crop, spacing and seed lot. Tomke takes one planned bed
        // from the task list and the others through the order book. The seed stays reserved until she sows.
        Open("");LoadWorld(Valley.Create(263));V.F.Money=300;yield return 0;
        Cell[] plots=[new(0,0),new(2,0),new(4,0)];
        foreach(var at in plots){Must(Act(V.Order("hoe",at)),"Beet für die Aussaat");Drain();}
        int[] plot=plots.Select(c=>V.At(c)!.Id).ToArray();
        int portions=Planting.For(Valley.Content.Goods["radish"],0).Portions;
        V.F.Seeds["radish"]=3*portions;
        Ui.OpenStaff();yield return 0;
        Hit("Bewerbung tomke");yield return 0;Hit("Einstellen Aushilfe auf Abruf");yield return 0;
        var sower=V.Employee("tomke")!;
        Hit("Team Zuständigkeit");yield return 0;
        Must(Ui.StaffView is {Tab:0,Person:"tomke"}&&!Ui.HasAction("Aufgabe sow")&&Ui.HasAction("Aufgabe feed"),"Aussaat ohne eigenen Schalter");
        Hit("Team Schicht");yield return 0;
        for(int i=0;i<10&&Ui.HasAction("Dauer früher");i++){Hit("Dauer früher");yield return 0;}
        for(int i=0;i<4;i++){Hit("Dauer später");yield return 0;}
        controls=Ui.AuditPremium();
        Hit("Schicht heute buchen");yield return 0;
        // She waits for the owner's plan, so that nothing but the sowing is counted.
        Hit("Team Zuständigkeit");yield return 0;Hit("Selbstständig");yield return 0;
        Must(sower.Booked is {Start:480,Minutes:240}&&!sower.Auto,"Schicht 08:00–12:00 gebucht");
        decimal wallet=V.F.Money,shift=Valley.ShiftWage(sower.Rate,240);
        Open("");yield return 0;
        Until(()=>sower.OnDuty,"Schichtbeginn für die Aussaat");
        foreach(var at in plots)Must(Act(V.Order("sow",at,"radish")),"Aussaat geplant");
        Must(V.Player.Jobs.Count==3&&V.FreeSeed("radish")==0&&V.Player.Work==0,"Drei Beete Radieschen geplant");
        Ui.OpenStaff(1);yield return 0;
        var sowing=V.QuoteStaff("tomke","sow",plot[1]);
        string slot1=$"{Valley.Clock((int)sowing.Start)}–{Valley.Clock((int)Math.Ceiling(sowing.End))} · {Euro.Show(sowing.Cost)}";
        Must(Ui.StaffView.Rows==3&&sowing.Ok&&sowing.Kit==$"Handelssaat · {(portions==1?"1 Saatportion":$"{portions} Saatportionen")}"&&
            Ui.StaffCell("tomke","sow",plot[1])==slot1&&Ui.HasAction($"Zuteilen tomke sow {plot[1]}"),"Aussaat in der Aufgabenliste");
        controls+=Ui.AuditPremium();Shot("personal-aussaat");
        Hit($"Zuteilen tomke sow {plot[1]}");yield return 0;
        Must(V.Player.Jobs.Count==2&&sower.Body.Jobs.Single() is {Tool:"sow",K:"radish"} first&&first.Id==plot[1]&&V.FreeSeed("radish")==0&&
            Ui.StaffCell("tomke","sow",plot[1])=="eingeteilt"&&V.OpenStaffTasks().Count(t=>t.Holder=="Du")==2,"Ein Beet aus der Liste übernommen");
        Tab("Team",0);yield return 0;Hit("Team Zuständigkeit");yield return 0;
        Hit("Aufträge übergeben");yield return 0;
        Must(V.Player.Jobs.Count==0&&sower.Body.Jobs.Count==3&&sower.Body.Jobs.All(j=>j.Tool=="sow"&&j.K=="radish")&&V.FreeSeed("radish")==0,"Übrige Aussaat übergeben");
        controls+=Ui.AuditPremium();
        Open("");yield return 0;
        Until(()=>sower.Body.Work>0&&sower.Body.Jobs[0].Tool=="sow","Tomke beginnt die Aussaat");
        World.Camera(V,0,true);yield return 0;
        Must(World.CrewShown("tomke"),"Figur am Beet");
        Slot=3;Must(Save(false),"Speichern mitten in der Aussaat");
        var seeded=V;Load(3);yield return 0;
        sower=V.Employee("tomke")!;
        Must(V!=seeded&&!Store.Recovered&&sower.Body.Work>0&&ValleyStore.Encode(V).SequenceEqual(ValleyStore.Encode(seeded)),"Aussaat nach dem Laden");
        Until(()=>sower.Body.Jobs.Count==0,"Aussaat beendet");
        Must(plot.All(id=>V.F.Find(id)!.Crop=="radish")&&V.F.Seeds["radish"]==0&&V.StaffTotals.Tasks==3&&V.Payroll.Count==1&&V.F.Money==wallet-shift,
            $"Drei Beete gesät, Saat und Lohn je einmal · {V.F.Seeds["radish"]} Saat · {V.StaffTotals.Tasks} Arbeiten · {V.Payroll.Count} Lohnzettel");
        GD.Print("OK PERSONAL AUSSAAT · Tomke Harms übernimmt 3 geplante Beete Radieschen, eines aus der Aufgabenliste (",slot1,"), zwei über „Meine Aufträge übergeben“ · ",
            "Saat bleibt vorgemerkt · mitten in der Aussaat gespeichert und geladen · Saat genau einmal verbraucht, Lohn ",Euro.Show(shift)," einmal · ",controls," Bedienflächen ohne Überlagerung");
        // The day planning (BP-025.07): Tomke with a fixed contract leads the day. At the start of her shift the
        // planned watering goes to the staff on duty. Once per shift, also after loading.
        Open("");LoadWorld(Valley.Create(263));V.F.Money=300;yield return 0;
        Cell[] planBeds=[new(0,0),new(2,0)];
        foreach(var at in planBeds){Must(Act(V.Order("hoe",at)),"Beet für die Tagesplanung");Drain();}
        V.F.Seeds["radish"]=10;
        foreach(var at in planBeds){Must(Act(V.Order("sow",at,"radish")),"Aussaat für die Tagesplanung");Drain();}
        Ui.OpenStaff();yield return 0;
        Hit("Bewerbung tomke");yield return 0;Hit("Einstellen Vollzeit");yield return 0;
        var lead=V.Employee("tomke")!;
        Must(lead.Kind==Contract.Vollzeit&&Ui.HasAction("Tagesplanung")&&V.Foreman==null,"Tagesplanung für Vollzeit frei");
        Hit("Tagesplanung");yield return 0;
        Must(lead.Lead&&V.Foreman==lead&&Ui.HasAction("Tagesplanung"),"Tomke führt die Tagesplanung");
        controls=Ui.AuditPremium();
        Open("");yield return 0;
        var turn=V.Finish();Must(turn.Ok,turn.Message);ObserveHof();yield return 0;
        Until(()=>V.F.Minutes>=478,"Morgen vor der Schicht");
        foreach(var t in V.F.Tiles)t.Soil.Moisture=10;
        foreach(var at in planBeds)Must(Act(V.Order("water",at)),"Gießen geplant");
        Until(()=>lead.OnDuty,"Schichtbeginn der Vorarbeiterin");yield return 0;
        var told=V.Notices.FirstOrDefault(n=>n.Text.Contains(" verteilt "));
        Must(V.Player.Jobs.Count==0&&lead.Body.Jobs.Count(j=>j.Tool=="water")==2&&told?.Text=="Tomke Harms verteilt 2 Aufträge aus deinem Arbeitsplan · Tomke 2.",
            "Plan zu Schichtbeginn verteilt · "+told?.Text+" · "+string.Join(",",V.Player.Jobs.Select(j=>j.Tool))+" · "+string.Join(",",lead.Body.Jobs.Select(j=>j.Tool)));
        Slot=3;Must(Save(false),"Speichern nach der Verteilung");
        var planned=V;Load(3);yield return 0;
        lead=V.Employee("tomke")!;
        Must(V!=planned&&!Store.Recovered&&lead.Lead&&ValleyStore.Encode(V).SequenceEqual(ValleyStore.Encode(planned)),"Tagesplanung nach dem Laden");
        Until(()=>lead.Body.Jobs.Count==0,"Verteilte Aufträge erledigt");
        Must(V.Notices.Count(n=>n.Text.Contains(" verteilt "))==1&&V.F.Tiles.All(t=>V.Game.Wet(t)),"Einmal verteilt, Beete gegossen");
        GD.Print("OK PERSONAL VORARBEIT · Tomke Harms in Vollzeit führt die Tagesplanung, zu Schichtbeginn gehen 2 geplante Gießaufträge an das Personal, ",
            "nach dem Laden nicht noch einmal · ",controls," Bedienflächen ohne Überlagerung");
        // Mira on a fixed weekday, chosen in the staff window: that morning the farm books her once, also after loading.
        Open("");LoadWorld(Valley.Create(263));V.F.Money=100;yield return 0;
        Ui.OpenStaff();yield return 0;
        int miraFrom=V.F.Day,weekday=Valley.Weekday(miraFrom+1);
        string dayName=Valley.WeekdayNames[weekday];
        Must(Ui.HasAction("Mira fest "+dayName)&&V.MiraDays==0&&V.NextMiraDay==0,"Feste Tage für Mira wählbar");
        Hit("Mira fest "+dayName);yield return 0;
        Must(V.MiraDays==1<<weekday&&V.NextMiraDay==miraFrom+1&&!V.Shift,"Mira fest am "+dayName);
        controls=Ui.AuditPremium();
        Open("");yield return 0;
        var sleep=V.Finish();Must(sleep.Ok,sleep.Message);ObserveHof();yield return 0;
        Until(()=>V.Shift,"Mira am festen Morgen gebucht");yield return 0;
        decimal casual=V.F.Log.Expense.GetValueOrDefault("Aushilfe");
        Slot=3;Must(Save(false),"Speichern nach der festen Buchung");
        var standing=V;Load(3);yield return 0;
        double later=V.F.Minutes+30;
        Until(()=>V.F.Minutes>=later,"Halbe Stunde nach der Buchung");
        Must(V!=standing&&V.Shift&&casual==Valley.ShiftCost&&V.F.Log.Expense.GetValueOrDefault("Aushilfe")==casual&&
            V.Notices.Count(n=>n.Text.StartsWith("Mira ist heute fest gebucht"))==1,"Einmal gebucht, auch nach dem Laden");
        GD.Print("OK PERSONAL MIRA · im Personalfenster fest am ",dayName," gewählt, am nächsten Morgen einmal für ",Euro.Show(casual),
            " gebucht, nach dem Laden nicht noch einmal · ",controls," Bedienflächen ohne Überlagerung");
        // A contract shift missed tomorrow: the staff window proposes the colleague on call and books the stand-in once.
        Open("");LoadWorld(Valley.Create(263));V.F.Money=300;yield return 0;
        int missed=V.F.Day+1,wd=Valley.Weekday(missed);
        Must(Act(V.Engage("tomke",Contract.Teilzeit,1<<wd|1<<(wd+2)%7|1<<(wd+4)%7,480))&&Act(V.Engage("enno",Contract.Aushilfe)),"Team für die Vertretung");
        V.Employee("tomke")!.Sick=missed;
        Ui.OpenStaff(0,"tomke");yield return 0;
        Must(Ui.HasAction("Vertretung buchen")&&V.CoverFor(V.Employee("tomke")!) is {Key:"enno",Start:480,Minutes:240}&&V.Employee("enno")!.Booked==null,"Vertretung vorgeschlagen");
        Hit("Vertretung buchen");yield return 0;
        Must(V.Employee("enno")!.Booked==new Booking(missed,480,240)&&V.StandInBy(V.Employee("tomke")!)?.Key=="enno"&&!Ui.HasAction("Vertretung buchen"),"Vertretung gebucht");
        controls=Ui.AuditPremium();
        Slot=3;Must(Save(false),"Speichern mit Vertretung");
        var covered=V;Load(3);yield return 0;
        Must(V!=covered&&V.Employee("enno")!.Booked!=null&&V.CoverFor(V.Employee("tomke")!)==null,"Vertretung nach dem Laden");
        Open("");yield return 0;
        var rest=V.Finish();Must(rest.Ok,rest.Message);ObserveHof();yield return 0;
        Until(()=>V.Employee("enno")!.OnDuty,"Vertretung beginnt");yield return 0;
        Must(V.F.Day==missed&&!V.Employee("tomke")!.OnDuty&&V.Payroll.Count(p=>p.Day==missed&&p.Who=="enno"&&p.Kind=="Schicht")==1&&
            V.Payroll.Count(p=>p.Day==missed&&p.Who=="tomke"&&p.Kind=="Krank")==1,"Je Person ein Lohn");
        // The stand-in stays an hour longer, chosen in the staff window.
        var stay=V.Employee("enno")!;
        int shiftEnd=stay.Until;
        Ui.OpenStaff(0,"enno");yield return 0;
        Must(Ui.HasAction("Überstunde"),"Überstunde wählbar · "+V.OvertimeBlock(stay));
        Hit("Überstunde");yield return 0;
        Must(stay.Until==shiftEnd+60&&V.OvertimeToday(stay)==60&&V.Payroll.Count(p=>p.Day==missed&&p.Who=="enno"&&p.Kind=="Überstunden")==1,"Eine Stunde länger");
        int overtimeControls=Ui.AuditPremium();
        GD.Print("OK PERSONAL VERTRETUNG · Tomke morgen krank, im Personalfenster Enno als Vertretung von 08:00 bis 12:00 Uhr gebucht, ",
            "nach dem Laden besetzt, am Tag ",missed," je Person ein Lohn, Enno bleibt eine Stunde länger bis ",Valley.Clock(stay.Until)," Uhr · ",
            controls," und ",overtimeControls," Bedienflächen ohne Überlagerung");
        // Levels of the work: weeding before watering, one dry bed before everything, both chosen in the staff window.
        Open("");LoadWorld(Valley.Create(263));V.F.Money=300;yield return 0;
        foreach(var at in beds){
            Must(Act(V.Order("hoe",at)),"Beet für den Vorrang");Drain();
            Must(Act(V.Order("sow",at,"radish")),"Saat für den Vorrang");Drain();
        }
        foreach(int i in (int[])[0,2])V.F.Tiles[i].Weed=true;
        Must(Act(V.Engage("tomke",Contract.Aushilfe)),"Team für den Vorrang");
        Ui.OpenStaff(4);yield return 0;
        Must(Ui.StaffView.Tab==4&&Ui.HasAction("Vorrang Jäten und Kompost Sehr hoch"),"Abschnitt Vorrang");
        Hit("Vorrang Jäten und Kompost Sehr hoch");yield return 0;
        Must(V.AreaRank("care")==2&&V.OpenStaffTasks()[0] is {Tool:"weed",Rank:2},"Jäten auf Sehr hoch");
        controls=Ui.AuditPremium();
        Hit("Vorrang für Tomke");yield return 0;
        Hit("Vorrang Tomke Ernte Niedrig");yield return 0;
        Must(V.AreaRank(V.Employee("tomke")!,"harvest")==5&&V.AreaRank("harvest")==Valley.NormalRank&&Ui.HasAction("Vorrang Tomke Ernte Wie Hof"),"Eigene Stufe für Tomke");
        int ownControls=Ui.AuditPremium();
        Hit("Vorrang Hof");yield return 0;
        Tab("Aufgaben",1);yield return 0;
        int dry=V.OpenStaffTasks().First(t=>t.Tool=="water"&&t.Holder==""&&!V.F.Find(t.Site)!.Weed).Site;
        Hit($"Sofort water {dry}");yield return 0;
        Must(V.PinOf("water",dry)==1&&V.OpenStaffTasks()[0] is {Tool:"water",Rank:1} top&&top.Site==dry,"Beet vorgezogen");
        int listControls=Ui.AuditPremium();
        Slot=3;Must(Save(false),"Speichern mit Vorrang");
        var ranked=V;Load(3);yield return 0;
        Must(V!=ranked&&V.AreaRank("care")==2&&V.PinOf("water",dry)==1&&Valley.OwnRank(V.Employee("tomke")!,"harvest")==5,"Vorrang nach dem Laden");
        Open("");yield return 0;
        var worker=V.Employee("tomke")!;
        Must(Act(V.BookShift("tomke",V.F.Day,480,360)),"Schicht für den Vorrang");
        Until(()=>worker.Body.Jobs.Any(j=>j.Tool!="fill"),"Erster Auftrag nach Vorrang");
        Must(worker.Body.Jobs.First(j=>j.Tool!="fill") is {Tool:"water"} rankedJob&&rankedJob.Id==dry,"Vorgezogenes Beet zuerst");
        Until(()=>worker.Body.Jobs.FirstOrDefault()?.Tool=="weed","Danach Jäten");
        Must(V.OpenStaffTasks().Any(t=>t.Tool=="water"&&t.Holder==""),"Jäten vor dem übrigen Gießen");
        Until(()=>V.PinOf("water",dry)==0,"Gegossenes Beet verliert die Vorziehung");
        GD.Print("OK PERSONAL VORRANG · im Personalfenster Jäten und Kompost auf Sehr hoch, für Tomke die Ernte auf Niedrig und ein trockenes Beet mit Sofort vorgezogen, ",
            "nach dem Laden unverändert · Tomke gießt zuerst das vorgezogene Beet und jätet danach vor dem übrigen Gießen · ",
            controls,", ",ownControls," und ",listControls," Bedienflächen ohne Überlagerung");
        // The camera probe follows without a frame of its own. Leave no window behind.
        Open("");yield return 0;
        Store=primary;Slot=slot;
    }
}
