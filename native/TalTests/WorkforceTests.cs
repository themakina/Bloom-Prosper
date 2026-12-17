using System.Text.Json;
using Bloom;
using Tal;

static class WorkforceTests
{
    static void Check(bool ok,string detail){
        if(!ok)throw new InvalidOperationException("Personal · "+detail);
    }
    static void Accept(Result r)=>Check(r.Ok,r.Message);
    static void Drain(Valley v){
        for(int i=0;i<30000&&v.Busy;i++)v.Advance(.05);
        Check(!v.Busy,"Auftrag nicht abgeschlossen");
    }
    static Valley Reload(Valley v)=>ValleyStore.Decode(ValleyStore.Encode(v));
    static void Until(Valley v,Func<bool> done,string what,int ticks=40000){
        for(int i=0;i<ticks&&!done();i++)v.Advance(.05);
        Check(done(),what);
    }
    static void Clock(Valley v,int minute)=>Until(v,()=>v.F.Minutes>=minute,"Uhrzeit "+minute);
    static decimal Wages(Valley v)=>v.F.Log.Expense.GetValueOrDefault("Löhne");
    static Valley Farm(int beds=6,bool dry=true){
        var v=Valley.Create(263);
        v.F.Seeds["radish"]=40;
        for(int i=0;i<beds;i++)Accept(v.Order("hoe",new(2*(i%6),4*(i/6))));
        Drain(v);
        foreach(var b in v.F.Tiles)Accept(v.Order("sow",v.By(b.Id)!.At,"radish"));
        Drain(v);
        if(dry)foreach(var t in v.F.Tiles)t.Soil.Moisture=10;
        v.F.Money=100;
        return v;
    }
    static Cell At(Valley v,int bed)=>v.By(v.F.Tiles[bed].Id)!.At;

    // Hire, book a shift, real work with one watering can, one wage, reload in between.
    static void FirstShift(){
        var v=Farm();
        v.F.Tiles[1].Weed=v.F.Tiles[4].Weed=true;
        Check(Applicant.All.Count==6&&v.HireBlock("niemand")!=""&&!v.Crew.Any()&&v.StaffTotals==default,"Bewerbungen");
        var empty=ValleyStore.Encode(v);
        Check(!v.BookShift("tomke",v.F.Day,480,240).Ok&&!v.AssignStaff("tomke","water",v.F.Tiles[0].Id).Ok&&
            ValleyStore.Encode(v).SequenceEqual(empty)&&v.S.Staff==null,"Ablehnung ohne Einstellung schreibt Daten");
        Accept(v.Engage("tomke",Contract.Aushilfe));Accept(v.Engage("enno",Contract.Aushilfe));
        var tomke=v.Employee("tomke")!;var enno=v.Employee("enno")!;
        Check(tomke.Rate==3.91m&&enno.Rate==3.34m&&!v.Engage("tomke",Contract.Teilzeit).Ok&&v.StaffTotals.Hires==2&&v.F.Money==100,"Vertrag und Stundenlohn");
        Check(!v.BookShift("tomke",v.F.Day,480,60).Ok&&!v.BookShift("tomke",v.F.Day+2,480,240).Ok&&!v.SetRoster("tomke",21,480).Ok,"Schichtgrenzen");
        Accept(v.BookShift("tomke",v.F.Day,300,240));Accept(v.BookShift("enno",v.F.Day,300,120));
        Check(!v.BookShift("enno",v.F.Day,300,120).Ok&&v.F.Money==100&&v.Payroll.Count==0,"Buchung ohne Vorkasse");
        int start=tomke.Booked!.Start;
        v=Reload(v);
        Until(v,()=>v.Crew.All(w=>w.OnDuty),"Schichtbeginn");
        tomke=v.Employee("tomke")!;enno=v.Employee("enno")!;
        Check(v.F.Money==77.68m&&Wages(v)==22.32m&&v.Payroll.Count==2&&v.Payroll[0]==new WageSlip(1,"tomke",240,15.64m,"Schicht")&&
            v.Payroll[1]==new WageSlip(1,"enno",120,6.68m,"Schicht")&&v.StaffTotals.Shifts==2&&tomke.Until==start+240&&enno.Until==start+120,"Lohn beim Schichtbeginn");
        // One watering can. Tomke holds it, Enno weeds instead, the owner is told why.
        var watering=tomke.Body.Jobs.Single(j=>j.Tool=="water");
        int other=v.F.Tiles.First(t=>t.Id!=watering.Id&&!t.Weed).Id;
        var refusal=v.QuoteStaff("enno","water",other);
        var mine=v.Order("water",v.By(other)!.At);
        Check(v.CanHolder==tomke&&watering.DoseLitres==0&&v.StaffKit(tomke).Contains("Gießkanne")&&
            enno.Body.Jobs.Single().Tool=="weed"&&!v.StaffKit(enno).Any(),"Gießkanne und Ausweichaufgabe");
        Check(!refusal.Ok&&refusal.Reason.Contains("Gießkanne ist für Tomke Harms reserviert")&&refusal.Reason.Contains("bis")&&
            !mine.Ok&&mine.Message.Contains("Gießkanne ist für Tomke Harms reserviert")&&v.Player.Jobs.Count==0,"Gerätekonflikt erklärt");
        var hand=v.ActionsAt(other).Single(x=>x.Key=="water");
        var step=v.NextStep();
        Check(!hand.Ready&&hand.Reason==mine.Message&&step.Stage==StartStage.WaterWork&&step.Waiting&&
            step.Title.Contains(tomke.Name)&&!v.Perform(other,"water").Ok&&v.CanHolder==tomke,
            "Wegweiser und Handgriff dürfen die reservierte Kanne nicht erneut vergeben");
        var weeding=v.Order("weed",v.By(enno.Body.Jobs[0].Id)!.At);
        Check(!weeding.Ok&&weeding.Message.Contains("Enno Brandt ist hier bereits eingeteilt"),"Doppelte Vergabe am Beet");
        var open=v.OpenStaffTasks();
        Check(open.Count==8&&open.Count(t=>t.Holder=="Tomke Harms")==1&&open.Count(t=>t.Holder=="Enno Brandt")==2&&
            v.QuoteStaff("enno","feed",other).Reason.Contains("nicht mehr offen")&&
            v.QuoteStaff("tomke","water",other) is {Ok:true,Cost:>0,Kit:"Gießkanne"} quote&&quote.End>quote.Start&&quote.Start>=v.F.Minutes,"Offene Aufgaben und Angebot");
        // Halfway through a step: reload, then stop. Nothing stays reserved.
        Until(v,()=>tomke.Body.Work>0&&tomke.Body.Jobs[0].Tool=="water","Gießen beginnt");
        var saved=ValleyStore.Encode(v);
        v=ValleyStore.Decode(saved);
        Check(ValleyStore.Encode(v).SequenceEqual(saved),"Neuladen ändert den Stand");
        tomke=v.Employee("tomke")!;enno=v.Employee("enno")!;
        decimal can=v.S.Water.Can;
        Accept(v.StopStaff("tomke"));
        Check(v.CanHolder==null&&tomke.Body.Jobs.Count==0&&!tomke.Auto&&tomke.OnDuty&&v.S.Water.Can==can&&!v.StopStaff("tomke").Ok,"Abbruch gibt die Gießkanne frei");
        Accept(v.Order("water",v.By(other)!.At));
        Check(!v.QuoteStaff("tomke","water",watering.Id).Ok&&v.QuoteStaff("tomke","water",watering.Id).Reason.Contains("bei dir im Einsatz"),"Kanne beim Spieler");
        Drain(v);
        Check(v.Game.Wet(v.F.Find(other)!)&&v.F.Money==77.68m,"Eigener Gießauftrag");
        Accept(v.SetDuties("tomke",tomke.Duties,true));
        Clock(v,start+245);
        v=Reload(v);
        tomke=v.Employee("tomke")!;enno=v.Employee("enno")!;
        Check(!tomke.OnDuty&&!enno.OnDuty&&v.CanHolder==null&&v.WheelHolder==null&&v.F.Tiles.All(t=>v.Game.Wet(t)&&!t.Weed)&&
            v.StaffTotals.Tasks==7&&tomke.Practice["care"]>=5&&enno.Practice["care"]==2,"Arbeit abgeschlossen");
        Check(Wages(v)==22.32m&&v.F.Money==77.68m&&v.Payroll.Count==2&&!v.BookShift("enno",v.F.Day,300,120).Ok&&
            v.BookingBlock("enno",v.F.Day,300,120).Contains("hatte heute schon eine Schicht")&&v.BookShift("enno",v.F.Day+1,480,120).Ok,"Lohn genau einmal");
        Console.WriteLine("OK PERSONAL Erste Schicht · Einstellung, Buchung, 22,32 € Lohn einmal, Gießkanne reserviert, Abbruch, Neuladen, 7 Arbeiten");
    }
    static void Ripen(Valley v){
        foreach(var t in v.F.Tiles){t.Age=t.Definition.Days;t.Soil.Moisture=100;}
    }
    static int Free(Valley v,string key)=>Enumerable.Range(0,3).Sum(q=>v.AvailableStock(key,q));
    static int Lots(Valley v,string key)=>v.S.Lots.Where(l=>l.K==key).Sum(l=>l.N);
    static bool Told(Valley v,string part)=>v.Notices.Any(n=>n.Text.Contains(part));
    static Valley Night(Valley v){
        Accept(v.Finish());v.FlushNotes();
        return Reload(v);
    }
    // Dictionaries keep the order of their history. The comparison of two farms must not depend on it.
    static string Canon(Valley v){
        var text=new System.Text.StringBuilder();
        void Write(System.Text.Json.Nodes.JsonNode? n){
            switch(n){
                case System.Text.Json.Nodes.JsonObject o:
                    text.Append('{');
                    foreach(var p in o.OrderBy(p=>p.Key,StringComparer.Ordinal)){text.Append(p.Key).Append(':');Write(p.Value);text.Append(',');}
                    text.Append('}');break;
                case System.Text.Json.Nodes.JsonArray a:
                    text.Append('[');
                    foreach(var x in a){Write(x);text.Append(',');}
                    text.Append(']');break;
                default:text.Append(n?.ToJsonString()??"null");break;
            }
        }
        Write(System.Text.Json.Nodes.JsonNode.Parse(JsonSerializer.Serialize(v.S,Data.Json)));
        foreach(var p in v.S.People)text.Append('|').Append(string.Join(';',p.Road));
        return text.ToString();
    }
    static bool OneWageADay(Valley v)=>v.Payroll.Where(p=>p.Kind is "Schicht" or "Krank" or "Urlaub")
        .GroupBy(p=>(p.Day,p.Who)).All(g=>g.Count()==1);

    // The crate decides when goods go home. The barrow is one vehicle for the whole farm.
    static void HarvestRun(){
        static (int peak,int runs,Valley v) Day(bool barrow,bool reload){
            var v=Farm(10,false);
            Ripen(v);
            v.S.Barrow=barrow;
            Check(v.LoadLimit==(barrow?Valley.BarrowLimit:Valley.HandLimit),"Tragkraft");
            Accept(v.Engage("enno",Contract.Aushilfe));
            Accept(v.BookShift("enno",v.F.Day,300,180));
            int peak=0,runs=0,last=0;bool saved=false;
            for(int i=0;i<20000;i++){
                var enno=v.Employee("enno")!;
                int n=v.LoadUnits(enno);
                if(n>0){
                    // Goods in the crate hold their place in the store and are not for sale yet.
                    Check(Free(v,"radish")==Lots(v,"radish")-n&&v.Stock==Lots(v,"radish"),"Ware in der Erntekiste");
                    Check((v.WheelHolder==enno)==barrow&&v.LoadLimit==Valley.HandLimit&&
                        v.StaffKit(enno).Contains("Schubkarre")==barrow,"Schubkarre im Einsatz");
                }
                if(last>0&&n==0)runs++;
                peak=Math.Max(peak,n);last=n;
                if(reload&&!saved&&n>=3&&enno.Body.Next!=null){v=Reload(v);saved=true;}
                if(enno.Seen==v.F.Day&&(!enno.OnDuty||n==0&&!v.F.Tiles.Any(t=>t.Ready)&&enno.Body.Jobs.Count==0))break;
                v.Advance(.05);
            }
            Check(!reload||saved,"Zwischenstand mit Ladung");
            return (peak,runs,v);
        }
        var hand=Day(false,false);var cart=Day(true,false);var again=Day(true,true);
        Check(hand.peak==8&&hand.runs==2&&cart.peak==10&&cart.runs==1&&hand.v.F.Minutes>cart.v.F.Minutes,
            $"Erntekiste {hand.peak}/{hand.runs} · Schubkarre {cart.peak}/{cart.runs}");
        Check(Free(hand.v,"radish")==10&&Free(cart.v,"radish")==10&&cart.v.WheelHolder==null&&
            cart.v.LoadLimit==Valley.BarrowLimit&&cart.v.StaffTotals.Tasks==10,"Ernte eingelagert, Schubkarre zurück");
        Check(ValleyStore.Encode(cart.v).SequenceEqual(ValleyStore.Encode(again.v)),"Neuladen mit Ladung ändert den Ablauf");

        // The shift ends early with goods in the barrow. They still go home, the rest stays in the bed.
        var v=Farm(10,false);
        Ripen(v);
        v.S.Barrow=true;
        Accept(v.Engage("enno",Contract.Aushilfe));
        Accept(v.BookShift("enno",v.F.Day,300,180));
        Until(v,()=>v.LoadUnits(v.Employee("enno")!)>=4&&v.Employee("enno")!.Body.Work>0,"Ladung in der Schubkarre");
        var worker=v.Employee("enno")!;
        int open=v.F.Tiles.First(t=>t.Ready&&worker.Body.Jobs.All(j=>j.Id!=t.Id)).Id,room=v.Capacity-v.Stock;
        v.F.House["radish"][1]+=room;
        var full=v.QuoteStaff("enno","harvest",open);
        v.F.House["radish"][1]-=room;
        Check(!full.Ok&&full.Reason=="Im Lager fehlt 1 Platz."&&v.QuoteStaff("enno","harvest",open) is {Ok:true,Kit:"Schubkarre"},"Volles Lager vor der Vergabe");
        decimal money=v.F.Money;
        int carried=v.LoadUnits(worker);
        Accept(v.SendHome("enno"));
        Check(!v.SendHome("enno").Ok,"Schichtende doppelt");
        v=Reload(v);
        Until(v,()=>!v.Employee("enno")!.OnDuty,"Schichtende mit Ladung");
        worker=v.Employee("enno")!;
        Check(worker.Load==null&&v.WheelHolder==null&&v.LoadLimit==Valley.BarrowLimit&&Free(v,"radish")==carried+1&&
            v.F.Tiles.Count(t=>t.Ready)==10-carried-1&&v.F.Money==money&&v.Payroll.Count==1&&Told(v,"Enno Brandt hat die Schicht beendet"),
            "Vorzeitiges Schichtende");
        Console.WriteLine("OK PERSONAL Ernte · Erntekiste 8 Stück mit 2 Wegen, Schubkarre 10 Stück mit 1 Weg, Ware erst am Haus verkäuflich, Schichtende mit Ladung, Neuladen gleich");
    }

    // One leaves, the other takes over. No bed is done twice and nobody is paid twice.
    static void ShiftChange(){
        var v=Farm(12);
        foreach(int i in (int[])[1,4,7,10])v.F.Tiles[i].Weed=true;
        Accept(v.Engage("tomke",Contract.Aushilfe));Accept(v.Engage("enno",Contract.Aushilfe));
        Accept(v.SetDuties("tomke",v.Employee("tomke")!.Duties,false));Accept(v.SetDuties("enno",v.Employee("enno")!.Duties,false));
        int weedy=v.F.Tiles[1].Id;
        Check(v.QuoteStaff("enno","weed",weedy).Reason=="Enno ist nicht im Dienst · keine Schicht gebucht.","Verfügbarkeit ohne Buchung");
        Accept(v.BookShift("tomke",v.F.Day,300,120));Accept(v.BookShift("enno",v.F.Day,300,180));
        Until(v,()=>v.Crew.All(w=>w.OnDuty),"Schichtbeginn");
        var tomke=v.Employee("tomke")!;var enno=v.Employee("enno")!;
        var dry=v.F.Tiles.Where(t=>!t.Weed).Take(4).Select(t=>t.Id).ToArray();
        foreach(int id in dry){
            var assigned=v.AssignStaff("tomke","water",id);
            Check(assigned.Ok&&assigned.Message.Contains("Lohnanteil")&&assigned.Message.Contains("Gießkanne"),"Zuteilung · "+assigned.Message);
        }
        Check(v.QuoteStaff("tomke","water",dry[1]).Reason=="Bereits vorgemerkt."&&
            v.QuoteStaff("enno","water",dry[1]).Reason=="Tomke Harms ist hier bereits eingeteilt."&&
            v.QuoteStaff("enno","water",v.F.Tiles[11].Id).Reason.StartsWith("Die Gießkanne ist für Tomke Harms reserviert, voraussichtlich bis")&&
            tomke.Body.Jobs.Count==4&&v.StaffStatus(tomke).StartsWith("Gießen · Radieschen · Beet ")&&
            v.StaffStatus(enno).StartsWith("wartet auf Arbeit · im Dienst bis "),"Vergabe mit Gerät und Zeit");
        Accept(v.SetDuties("enno",enno.Duties,true));
        Until(v,()=>tomke.Body.Work>0&&tomke.Body.Jobs[0].Tool=="water","Gießen beginnt");
        int begun=tomke.Body.Jobs[0].Id;
        Accept(v.SendHome("tomke"));
        v=Reload(v);
        Until(v,()=>!v.Employee("tomke")!.OnDuty,"Schichtende im Arbeitsschritt");
        tomke=v.Employee("tomke")!;enno=v.Employee("enno")!;
        Check(v.Game.Wet(v.F.Find(begun)!)&&dry.Count(id=>v.Game.Wet(v.F.Find(id)!))==1&&v.CanHolder!=tomke&&tomke.Body.Jobs.Count==0&&
            v.Payroll.Count==2&&v.F.Money==100-7.82m-10.02m,$"Begonnener Schritt endet, Rest wieder offen · {v.Game.Wet(v.F.Find(begun)!)} {dry.Count(id=>v.Game.Wet(v.F.Find(id)!))} {v.CanHolder?.Name} {tomke.Body.Jobs.Count} {v.Payroll.Count} {v.F.Money}");
        for(int i=0;i<30000&&v.F.Tiles.Any(t=>t.Weed||!v.Game.Wet(t));i++){
            v.Advance(.05);
            if(i%400==0)v=Reload(v);
        }
        tomke=v.Employee("tomke")!;enno=v.Employee("enno")!;
        Check(v.F.Tiles.All(t=>!t.Weed&&v.Game.Wet(t))&&v.StaffTotals.Tasks==16&&enno.OnDuty&&v.Payroll.Count==2&&OneWageADay(v)&&
            v.F.Money==100-7.82m-10.02m&&v.BookingBlock("tomke",v.F.Day,300,120).Contains("hatte heute schon eine Schicht"),
            $"Übernahme · {v.StaffTotals.Tasks} Arbeiten");
        Console.WriteLine("OK PERSONAL Schichtwechsel · begonnener Schritt endet, 3 Aufträge wieder offen, Enno übernimmt Gießkanne, 16 Arbeiten je einmal, 2 Lohnzettel");
    }

    // Fixed contracts: weekly plan, sick pay, paid leave, a wage that cannot be paid, severance and resignation.
    static void Contracts(){
        var v=Farm(2,false);
        v.F.Money=400;
        Accept(v.Engage("selma",Contract.Vollzeit));Accept(v.Engage("tomke",Contract.Teilzeit));
        var selma=v.Employee("selma")!;var tomke=v.Employee("tomke")!;
        Check(v.F.Day==1&&Valley.Weekday(1)==0&&selma.Rate==2.94m&&tomke.Rate==3.40m&&selma.Content==65&&tomke.Content==65&&
            v.PlanText(selma)=="Mo Di Mi Do Fr 08:00–16:00"&&v.PlanText(tomke)=="Mo Mi Fr 08:00–12:00"&&
            v.NextShiftText(selma)=="nächste Schicht morgen 08:00–16:00"&&v.NextShiftText(tomke)=="nächste Schicht Mi, Tag 3 08:00–12:00",
            $"Vertrag und Dienstplan · {v.NextShiftText(selma)} · {v.NextShiftText(tomke)}");
        Check(!v.SetRoster("tomke",0b0011111,480).Ok&&!v.SetRoster("tomke",0b0010101,480).Ok&&!v.SetRoster("tomke",0b0101010,485).Ok&&
            !v.BookShift("tomke",v.F.Day,600,120).Ok&&!v.GrantLeave("selma",2).Ok,"Dienstplangrenzen");
        var change=v.SetRoster("tomke",0b0101010,480);
        Check(change.Ok&&change.Message.Contains("Di Do Sa 08:00–12:00")&&change.Message.Contains("kurzfristige Änderung")&&tomke.Content==63,"Dienstplan ändern");
        Clock(v,(int)v.F.Minutes+30);
        Check(v.Payroll.Count==0&&!selma.OnDuty,"Kein Dienst am Tag der Einstellung");
        v=Night(v);
        Clock(v,485);
        selma=v.Employee("selma")!;tomke=v.Employee("tomke")!;
        Check(v.F.Day==2&&selma.OnDuty&&tomke.OnDuty&&selma.Until==960&&tomke.Until==720&&v.Payroll.Count==2&&
            v.Payroll[0]==new WageSlip(2,"selma",480,23.52m,"Schicht")&&v.Payroll[1]==new WageSlip(2,"tomke",240,13.60m,"Schicht")&&
            v.F.Money==362.88m&&v.WagesToday==37.12m,"Lohn nach Dienstplan");
        v=Reload(v);
        Clock(v,725);
        Check(!v.Employee("tomke")!.OnDuty&&v.Employee("selma")!.OnDuty&&v.Payroll.Count==2,"Schichtende nach Plan");
        Clock(v,965);
        Check(!v.Employee("selma")!.OnDuty&&v.Payroll.Count==2,"Ende der Vollzeitschicht");
        v=Night(v);
        Clock(v,485);
        selma=v.Employee("selma")!;tomke=v.Employee("tomke")!;
        Check(v.Payroll.Count==3&&v.Payroll[2]==new WageSlip(3,"selma",480,23.52m,"Schicht")&&!tomke.OnDuty&&
            v.StaffStatus(tomke)=="nächste Schicht morgen 08:00–12:00","Freier Tag in Teilzeit");
        Clock(v,965);
        // Sick tomorrow, paid leave the day after, and a wish for Saturday.
        selma.Sick=4;selma.Holidays=1;tomke.Holidays=1;tomke.Wish=6;
        Check(!v.GrantLeave("selma",3).Ok&&v.GrantLeave("selma",6).Message.Contains("ohnehin frei")&&!v.GrantLeave("enno",5).Ok,"Urlaubsgrenzen");
        Accept(v.GrantLeave("selma",5));
        Check(v.GrantLeave("selma",8).Message.Contains("keinen Urlaubstag mehr offen")&&selma.Holidays==0,"Urlaubskonto");
        var wish=v.DecideLeave("tomke",true);
        Check(wish.Ok&&wish.Message=="Tomke Harms hat am Tag 6 bezahlten Urlaub."&&!v.DecideLeave("tomke",true).Ok&&tomke.Holidays==0,"Urlaubswunsch");
        v=Night(v);
        Clock(v,485);
        Check(v.Payroll.Count==5&&v.Payroll[3]==new WageSlip(4,"selma",480,23.52m,"Krank")&&v.Payroll[4]==new WageSlip(4,"tomke",240,13.60m,"Schicht")&&
            !v.Employee("selma")!.OnDuty&&v.Employee("tomke")!.OnDuty&&Told(v,"Selma Aydin · krank gemeldet · Lohnfortzahlung 23,52 €")&&
            v.StaffStatus(v.Employee("selma")!)=="krank bis Tag 4","Lohnfortzahlung bei Krankheit");
        v=Night(v);
        Clock(v,485);
        Check(v.Payroll.Count==6&&v.Payroll[5]==new WageSlip(5,"selma",480,23.52m,"Urlaub")&&v.Crew.All(w=>!w.OnDuty)&&
            Told(v,"Selma Aydin · im Urlaub · Lohnfortzahlung 23,52 €"),"Bezahlter Urlaub");
        v=Night(v);
        Clock(v,485);
        Check(v.Payroll.Count==7&&v.Payroll[6]==new WageSlip(6,"tomke",240,13.60m,"Urlaub")&&v.Crew.All(w=>!w.OnDuty),"Urlaub nach Wunsch am Samstag");
        v=Night(v);
        Clock(v,600);
        Check(v.F.Day==7&&v.Payroll.Count==7&&v.F.Money==265.12m&&v.WagesToday==0,"Sonntag frei");
        // Monday: the wage is not covered. Nobody works unpaid and nothing is booked later.
        v=Night(v);
        selma=v.Employee("selma")!;
        int content=selma.Content;
        v.F.Money=5;
        Clock(v,485);
        Check(v.Payroll.Count==7&&!selma.OnDuty&&selma.Content==content-12&&v.F.Money==5&&
            Told(v,"Selma Aydin konnte die Schicht nicht antreten. Für den Lohn fehlten 18,52 €."),"Lohn nicht gedeckt");
        v.F.Money=40;
        Clock(v,520);
        var early=v.Dismiss("selma");
        Check(v.Payroll.Count==7&&!selma.OnDuty&&!early.Ok&&early.Message=="Die Abfindung beträgt 47,04 €. Dafür fehlen 7,04 €.","Kein Nachholen, Abfindung nicht gedeckt");
        v.F.Money=265.12m;
        Accept(v.Dismiss("selma"));
        Check(v.Payroll[7]==new WageSlip(8,"selma",0,47.04m,"Abfindung")&&v.Employee("selma")==null&&v.Crew.Count()==1&&
            v.F.Money==218.08m&&v.HireBlock("selma")=="Selma Aydin ist erst ab Tag 15 wieder offen für ein Angebot.","Kündigung mit Abfindung");
        // Trained, but the wage did not follow: three sour nights end in a resignation.
        tomke=v.Employee("tomke")!;
        tomke.Skill["care"]=4;tomke.Content=tomke.Mood=16;
        Check(v.Expected(tomke)==3.55m,"Lohnerwartung nach Aufstieg");
        v=Night(v);v=Night(v);
        Check(v.Employee("tomke") is {Sour:2},"Unzufriedenheit");
        v=Night(v);
        Check(v.F.Day==11&&v.Employee("tomke")==null&&!v.Crew.Any()&&Told(v,"Tomke Harms hat gekündigt")&&
            !v.Payroll.Any(p=>p.Who=="tomke"&&p.Kind=="Abfindung")&&!v.Engage("tomke",Contract.Teilzeit).Ok,"Kündigung durch die Angestellte");
        for(int i=0;i<4;i++)v=Night(v);
        Accept(v.Engage("selma",Contract.Aushilfe));
        Check(v.F.Day==15&&v.Employee("selma")!.Rate==3.68m&&v.StaffTotals.Hires==3&&OneWageADay(v)&&
            v.Payroll.Sum(p=>p.Amount)==400-v.F.Money,"Wiedereinstellung und Lohnsumme");
        Console.WriteLine($"OK PERSONAL Verträge · Wochenplan Voll- und Teilzeit, Lohnfortzahlung Krankheit und Urlaub, ungedeckter Lohn, Abfindung 47,04 €, Kündigung, Lohnsumme {Euro.Show(v.Payroll.Sum(p=>p.Amount))}");
    }

    // Qualification before the assignment, experience from work, courses, specialisation, raise and bonus.
    static void Training(){
        // The barrow is the farm's vehicle: Enno may push it, Tomke needs a first course in transport.
        var yard=Farm(8,false);
        Ripen(yard);yard.S.Barrow=true;yard.F.Money=300;
        Accept(yard.Engage("tomke",Contract.Aushilfe));Accept(yard.Engage("enno",Contract.Aushilfe));
        foreach(var person in yard.Crew.ToList())Accept(yard.SetDuties(person.Key,person.Duties,false));
        Check(Valley.StaffFields.All(f=>f=="trade"||Valley.StaffTools.Any(t=>Valley.Demand(t).Field==f))&&yard.CourseBlock("tomke","animals")==""&&
            yard.Specialise("tomke","animals").Message=="Eine Spezialisierung verlangt Stufe 3 (erfahren) in Tierpflege.","Jedes Fach hat Aufgaben und Kurse");
        Accept(yard.BookShift("tomke",yard.F.Day,300,240));Accept(yard.BookShift("enno",yard.F.Day,300,240));
        Until(yard,()=>yard.Crew.All(p=>p.OnDuty),"Schichtbeginn");
        int ripe=yard.F.Tiles[0].Id;
        Check(yard.QuoteStaff("tomke","harvest",ripe) is {Ok:true,Kit:"Erntekiste"}&&yard.QuoteStaff("enno","harvest",ripe) is {Ok:true,Kit:"Schubkarre"}&&
            !Valley.MayWheel(yard.Employee("tomke")!)&&Valley.MayWheel(yard.Employee("enno")!),"Schubkarre verlangt Transport Stufe 1");
        Accept(yard.AssignStaff("tomke","harvest",ripe));
        Check(yard.WheelHolder==null&&yard.StaffLimit(yard.Employee("tomke")!)==Valley.HandLimit,"Tomke trägt die Erntekiste");
        Accept(yard.StopStaff("tomke"));
        yard=Night(yard);
        Accept(yard.StartCourse("tomke","trade"));
        Check(yard.F.Money==300-7.82m*2-6.68m*2-18&&yard.Employee("tomke")!.Study is {Field:"trade"},"Kurs Transport für 18 €");
        yard=Night(yard);yard=Night(yard);
        Check(Valley.MayWheel(yard.Employee("tomke")!)&&yard.Employee("tomke")!.Study==null,"Tomke darf die Schubkarre schieben");

        var v=Farm(4);
        v.F.Tiles[0].Weed=v.F.Tiles[1].Weed=true;
        v.F.Items["compost"]=3;v.F.Money=300;
        Accept(v.Engage("frieda",Contract.Aushilfe));
        var frieda=v.Employee("frieda")!;
        int feed=Array.IndexOf(Valley.StaffTools,"feed"),pick=Array.IndexOf(Valley.StaffTools,"pick");
        Check(frieda.Rate==2.53m&&frieda.Content==52&&(frieda.Duties>>feed&1)==0&&(frieda.Duties>>pick&1)==0&&Valley.Level(frieda,"care")==1,"Berufseinsteigerin");
        Accept(v.BookShift("frieda",v.F.Day,300,240));
        Until(v,()=>frieda.OnDuty,"Schichtbeginn");
        int bed=v.F.Tiles[3].Id;
        var refusal=v.QuoteStaff("frieda","feed",bed);
        Check(!refusal.Ok&&refusal.Reason=="Düngen verlangt Gartenpflege Stufe 2 (geübt). Frieda hat Stufe 1 (angelernt). Eine Fortbildung hilft."&&
            !v.AssignStaff("frieda","feed",bed).Ok&&v.CourseBlock("frieda","care").Contains("ist im Dienst"),"Qualifikation vor der Vergabe");
        // Six jobs with double experience lead to the next level and to a new duty.
        Until(v,()=>Valley.Level(frieda,"care")==2,"Erfahrung durch Arbeit");
        Check(v.StaffTotals.Tasks==6&&frieda.Practice["care"]==0&&(frieda.Duties>>feed&1)==1&&Told(v,"Frieda Albrecht ist jetzt geübt in Gartenpflege"),"Aufstieg durch Erfahrung");
        Until(v,()=>frieda.Body.Jobs.Count==0&&frieda.Body.Next==null,"Leerlauf");
        Check(v.OpenStaffTasks().Count(t=>t.Tool=="feed"&&!t.Wanted)==4,"Kompost nur auf Zuteilung");
        var quote=v.QuoteStaff("frieda","feed",bed);
        Check(quote is {Ok:true,Kit:"Kompost",Cost:>0},"Angebot nach Aufstieg · "+quote.Reason);
        Accept(v.AssignStaff("frieda","feed",bed));
        Until(v,()=>v.F.Find(bed)!.Feed,"Düngen");
        Check(v.F.Items["compost"]==2&&frieda.Practice["care"]==2&&v.StaffTotals.Tasks==7,"Kompost verbraucht");
        Accept(v.SendHome("frieda"));
        Until(v,()=>!frieda.OnDuty,"Schichtende");
        // A course costs a fee and absence. The wage of the day stays untouched.
        Check(v.F.Money==300-10.12m&&!v.Specialise("frieda","care").Ok,"Stand vor der Fortbildung");
        var course=v.StartCourse("frieda","harvest");
        Check(course.Ok&&course.Message.Contains("zurück ab Tag 3")&&v.F.Money==300-10.12m-36&&v.F.Log.Expense.GetValueOrDefault("Fortbildung")==36&&
            v.Payroll[^1]==new WageSlip(1,"frieda",0,36,"Fortbildung")&&!v.StartCourse("frieda","care").Ok&&
            v.BookingBlock("frieda",2,480,120)=="Frieda Albrecht ist bis Tag 2 auf Fortbildung."&&
            v.StaffStatus(frieda)=="Fortbildung Ernte bis Tag 2","Fortbildung gebucht");
        v=Night(v);v=Night(v);
        frieda=v.Employee("frieda")!;
        Check(v.F.Day==3&&Valley.Level(frieda,"harvest")==2&&frieda.Study==null&&v.StaffTotals.Courses==1&&(frieda.Duties>>pick&1)==1&&
            Told(v,"Frieda Albrecht hat die Fortbildung abgeschlossen · Ernte Stufe 2 (geübt)"),"Fortbildung abgeschlossen");
        Accept(v.StartCourse("frieda","care"));
        v=Night(v);v=Night(v);
        frieda=v.Employee("frieda")!;
        Check(v.F.Day==5&&Valley.Level(frieda,"care")==3&&v.F.Money==300-10.12m-36-54&&v.Expected(frieda)==2.98m,"Zweite Fortbildung");
        // The wage expectation has grown with the skills. A specialist costs more and works faster.
        var job=new TaskOrder("water",v.By(bed)!.Door,bed);
        double before=v.StaffRate(frieda,job);
        Accept(v.Specialise("frieda","care"));
        Check(frieda.Rate==2.93m&&frieda.Focus=="care"&&Math.Abs(v.StaffRate(frieda,job)/before-1.3/1.1)<1e-9&&
            v.Expected(frieda)==3.38m&&!v.Specialise("frieda","care").Ok&&!v.Specialise("frieda","harvest").Ok,"Spezialisierung");
        int content=frieda.Content;
        Accept(v.GiveRaise("frieda"));Accept(v.GiveRaise("frieda"));Accept(v.GiveRaise("frieda"));
        Check(frieda.Rate==3.53m&&frieda.Content==Math.Min(100,content+24)&&frieda.Rate>=v.Expected(frieda),"Lohnerhöhung");
        int mood=frieda.Mood;
        Accept(v.PayBonus("frieda"));
        var twice=v.PayBonus("frieda");
        Check(frieda.Mood==Math.Min(100,mood+15)&&!twice.Ok&&twice.Message.Contains("heute schon eine Prämie")&&
            v.Payroll[^1]==new WageSlip(5,"frieda",0,5,"Prämie")&&v.F.Money==300-10.12m-36-54-5,"Prämie");
        while(v.GiveRaise("frieda").Ok){}
        v=Reload(v);
        frieda=v.Employee("frieda")!;
        Check(frieda.Rate is >8.8m and <=9m&&frieda.Focus=="care"&&v.Payroll.Sum(p=>p.Amount)==300-v.F.Money,"Lohnobergrenze und Lohnbuch");
        Console.WriteLine("OK PERSONAL Fortbildung · Schubkarre erst ab Transport Stufe 1, Kurse in allen vier Fächern, Qualifikation vor Vergabe, Aufstieg nach 6 Arbeiten, 2 Kurse für 90 €, Spezialisierung +20 % Tempo, Lohnerhöhung, Prämie");
    }

    // The owner's own list is the order book. Suitable orders change hands as they were placed.
    static void Handover(){
        var v=Farm(6);
        v.F.Tiles[0].Weed=v.F.Tiles[1].Weed=true;
        v.F.Items["compost"]=2;
        Accept(v.Engage("tomke",Contract.Aushilfe));
        Accept(v.SetDuties("tomke",v.Employee("tomke")!.Duties,false));
        Accept(v.Order("water",At(v,2)));
        Check(v.HandOver("tomke").Message.StartsWith("Tomke Harms ist nicht im Dienst"),"Übergabe ohne Schicht");
        v.Cancel();
        Accept(v.BookShift("tomke",v.F.Day,300,240));
        var tomke=v.Employee("tomke")!;
        Until(v,()=>tomke.OnDuty,"Schichtbeginn");
        Accept(v.Order("water",At(v,2)));Accept(v.Order("water",At(v,3)));Accept(v.Order("weed",At(v,0)));Accept(v.Order("weed",At(v,1)));
        var planned=v.Player.Jobs.ToList();
        Check(planned.Count==4&&v.Player.Work==0&&tomke.OnDuty&&tomke.Body.Jobs.Count==0,"Eigene Auftragsliste · "+string.Join(",",planned.Select(j=>j.Tool)));
        var passed=v.HandOver("tomke");
        Check(passed.Ok&&passed.Message=="4 Aufträge an Tomke Harms übergeben"&&v.Player.Jobs.Count==0&&tomke.Body.Jobs.SequenceEqual(planned)&&
            v.CanHolder==tomke&&!v.Busy,"Übergabe · "+passed.Message);
        v=Reload(v);
        tomke=v.Employee("tomke")!;
        Check(!v.Order("water",At(v,4)).Ok&&!v.HandOver("tomke").Ok,"Kanne nach der Übergabe beim Personal");
        Until(v,()=>tomke.Body.Jobs.Count==0,"Übergebene Aufträge");
        Check(v.StaffTotals.Tasks==4&&v.Game.Wet(v.F.Tiles[2])&&v.Game.Wet(v.F.Tiles[3])&&!v.F.Tiles[0].Weed&&!v.F.Tiles[1].Weed&&
            !v.Game.Wet(v.F.Tiles[4]),"Übergebene Aufträge erledigt");
        // Two orders at one bed stay in one hand, and the watering can only changes hands as a whole.
        Accept(v.Order("water",At(v,4)));Accept(v.Order("feed",At(v,4)));Accept(v.Order("water",At(v,5)));
        var mine=v.Player.Jobs.ToList();
        var kept=v.HandOver("tomke");
        Check(!kept.Ok&&kept.Message=="Mehrere Aufträge am selben Ziel bleiben bei dir."&&v.Player.Jobs.SequenceEqual(mine)&&tomke.Body.Jobs.Count==0,"Übergabe am selben Beet · "+kept.Message);
        Until(v,()=>v.Player.Work>0,"Eigener Schritt beginnt");
        mine=v.Player.Jobs.ToList();
        double work=v.Player.Work;
        var late=v.HandOver("tomke");
        Check(!late.Ok&&v.Player.Jobs.SequenceEqual(mine)&&v.Player.Work==work&&tomke.Body.Jobs.Count==0,"Begonnener eigener Schritt bleibt · "+late.Message);
        Drain(v);
        v=Reload(v);
        Check(v.F.Tiles.Skip(2).All(t=>v.Game.Wet(t))&&v.F.Tiles[4].Feed&&v.F.Items["compost"]==1&&v.StaffTotals.Tasks==4,"Eigene Arbeit abgeschlossen");
        Console.WriteLine("OK PERSONAL Übergabe · 4 eigene Aufträge unverändert an Tomke, Gießkanne wechselt geschlossen, Doppelziel und begonnener Schritt bleiben beim Spieler");
    }

    // Two weeks of farm days with random orders, stops, early ends and building. Every state in between loads unchanged.
    static void TwoWeeks(){
        static (string data,string facts) Play(bool reload){
            var random=new Random(263);
            var v=Farm(8,false);
            v.F.Money=900;v.F.Seeds["radish"]=400;v.F.Items["compost"]=30;v.S.Barrow=true;
            Accept(v.Engage("tomke",Contract.Teilzeit));Accept(v.Engage("frieda",Contract.Vollzeit));Accept(v.Engage("enno",Contract.Aushilfe));
            string[] keys=["tomke","frieda","enno"];
            int saves=0,stops=0,handed=0,built=0,early=0;
            for(int day=0;day<14;day++){
                foreach(var t in v.F.Tiles){
                    if(random.Next(3)==0)t.Soil.Moisture=10;
                    if(t.Crop!=""&&!t.Ready&&random.Next(4)==0)t.Weed=true;
                }
                if(random.Next(2)==0)v.BookShift("enno",v.F.Day,300+5*random.Next(40),120+30*random.Next(9));
                while(v.F.Minutes<1050){
                    v.Advance(1+random.Next(12));
                    string who=keys[random.Next(3)];
                    var tile=v.F.Tiles[random.Next(v.F.Tiles.Count)];
                    var at=v.By(tile.Id)!.At;
                    switch(random.Next(16)){
                        case 0:v.Order("water",at);break;
                        case 1:v.Order("weed",at);break;
                        case 2:v.Order("harvest",at);break;
                        case 3:v.Order("sow",at,"radish");break;
                        case 4:v.Order("feed",at);break;
                        case 5:v.Cancel();break;
                        case 6:if(v.StopStaff(who).Ok)stops++;break;
                        case 7:case 8:v.SetDuties(who,v.Employee(who)!.Duties,true);break;
                        case 9:
                            var free=v.OpenStaffTasks().Where(t=>t.Holder=="").ToList();
                            if(free.Count==0||v.Crew.FirstOrDefault(w=>w.OnDuty) is not {} present)break;
                            var task=free[random.Next(free.Count)];
                            v.Order(task.Tool,v.By(task.Site)!.At);
                            if(v.HandOver(present.Key).Ok)handed++;
                            break;
                        // The six tasks of garden and orchard. This farm keeps no animals.
                        case 10:v.AssignStaff(who,Valley.StaffTools[random.Next(6)],tile.Id);break;
                        case 11:if(random.Next(4)==0&&v.SendHome(who).Ok)early++;break;
                        case 12:if(random.Next(3)==0&&v.F.Tiles.Count<14&&v.Order("hoe",new(2*random.Next(6),4*random.Next(3))).Ok)built++;break;
                        case 13:if(random.Next(6)==0&&v.F.Tiles.Count>6&&v.Dismantle(tile.Id).Ok)built++;break;
                        case 14:if(random.Next(8)==0)v.PayBonus(who);break;
                    }
                    var claims=v.Crew.SelectMany(w=>w.Body.Jobs.Where(j=>Valley.StaffTools.Contains(j.Tool)).Select(j=>j.Id)).ToList();
                    Check(claims.Distinct().Count()==claims.Count&&!claims.Any(id=>v.Player.Jobs.Any(j=>j.Id==id&&j.Tool!="walk")),"Zwei am selben Beet");
                    Check(v.Crew.Count(w=>v.StaffKit(w).Contains("Gießkanne"))<=1&&v.Crew.Count(w=>w.Wheel)<=1&&OneWageADay(v),"Gerät oder Lohn doppelt");
                    v.FlushNotes();
                    bool save=random.Next(3)==0;
                    if(save&&reload){v=Reload(v);saves++;}
                }
                v.Cancel();
                Until(v,()=>!v.Busy&&v.Player.Next==null,"Tagesende");
                Accept(v.Finish());v.FlushNotes();
                if(reload)v=Reload(v);
            }
            var book=v.StaffTotals;
            Check(v.Crew.Count()==3&&book.Shifts>=20&&book.Tasks>=60&&stops>0&&handed>0&&early>0&&built>0&&
                v.Payroll.Count<Valley.PayrollLimit&&v.Payroll.Sum(p=>p.Amount)==900-v.F.Money,
                $"Zwei Wochen · {book.Shifts} Schichten · {book.Tasks} Arbeiten · {stops} Abbrüche · {handed} Übergaben · {early} vorzeitige Enden · {built} Umbauten · Löhne {v.Payroll.Sum(p=>p.Amount)} · Kasse {v.F.Money}");
            return (Canon(v),$"{book.Shifts} Schichten · {book.Tasks} Arbeiten · {stops} Abbrüche · {handed} Übergaben · {early} vorzeitige Schichtenden · {built} Umbauten · {v.Payroll.Count} Lohnzettel"+(reload?$" · {saves} Zwischenstände":""));
        }
        var straight=Play(false);var loaded=Play(true);
        Check(straight.data==loaded.data,"Speichern und Laden ändern den Verlauf");
        Console.WriteLine("OK PERSONAL Zwei Wochen · "+loaded.facts+" · Verlauf mit und ohne Laden gleich");
    }
    // The learning path follows real events. A warning reaches the player once and never again after loading.
    static void Guidance(){
        var v=Farm(2);
        v.BeginObserving();
        var course=Valley.Courses["crew"];
        v.StudyCourse("crew",true);
        Check(v.Lesson==course.Steps[0]&&!v.CheckLesson()&&course.Steps.All(s=>s.Topic=="crew")&&Explanation.All.ContainsKey("crew")&&
            v.Possibilities().Single(o=>o.Key=="crew") is {Go:Destination.Staff},"Lernweg beginnt mit der Einstellung");
        Accept(v.Engage("tomke",Contract.Aushilfe));
        Check(v.CheckLesson()&&v.Lesson==course.Steps[1]&&!v.CheckLesson(),"Einstellung erkannt");
        // A shift that cannot be paid does not begin. The warning is handed out exactly once.
        Accept(v.BookShift("tomke",v.F.Day,480,120));
        decimal cash=v.F.Money;v.F.Money=0;
        Clock(v,481);
        var tomke=v.Employee("tomke")!;
        Check(!tomke.OnDuty&&tomke.Booked==null&&v.Payroll.Count==0&&v.StaffTotals.Shifts==0&&!v.CheckLesson(),"Unbezahlte Schicht beginnt nicht");
        var warned=v.NewStaffWarnings();
        Check(warned.Count==1&&warned[0] is {Kind:BulletinKind.Warning,Path:"crew",Read:false}&&warned[0].Text.Contains("konnte die Schicht nicht antreten")&&
            warned[0].Text.Contains("7,82 €")&&v.NewStaffWarnings().Count==0,"Warnung genau einmal");
        v.FlushNotes();v=Reload(v);v.BeginObserving();
        Check(v.NewStaffWarnings().Count==0&&Told(v,"konnte die Schicht nicht antreten"),"Geladener Hof beginnt still");
        // The next day the shift is paid, and the first finished job completes the path.
        v.F.Money=cash;v=Night(v);v.BeginObserving();
        foreach(var t in v.F.Tiles)t.Soil.Moisture=10;
        Accept(v.BookShift("tomke",v.F.Day,480,120));
        tomke=v.Employee("tomke")!;
        Until(v,()=>tomke.OnDuty,"Schichtbeginn");
        Check(v.CheckLesson()&&v.Lesson==course.Steps[2]&&v.F.Money==cash-7.82m,"Schichtbeginn erkannt");
        Until(v,()=>v.StaffTotals.Tasks>0,"Erste Arbeit");
        Check(v.CheckLesson()&&v.Lesson==null&&v.HelpState.Steps["crew"]==3&&v.NewStaffWarnings().Count==0,"Lernweg abgeschlossen");
        v.FlushNotes();v=Reload(v);
        Check(v.HelpState.Steps["crew"]==3&&v.Payroll.Count==1,"Lernweg nach dem Laden");
        Console.WriteLine("OK PERSONAL Hinweise · Lernweg in 3 Schritten aus Einstellung, Schichtbeginn und erster Arbeit · unbezahlte Schicht beginnt nicht, Warnung genau einmal, nach dem Laden still");
    }

    // Peas kept for seed. A pollinated bed carries a cross that a fresh harvest would discard:
    // employees leave it alone on their own and take it only when the owner assigns it.
    static void SeedBeds(){
        var v=Valley.Create(263);v.F.Money=200;v.F.Seeds["radish"]=40;
        int need=Planting.For(Valley.Content.Goods["pea"],0).Portions;
        var bank=v.Diary.Bank??=new();
        var line=new Strain{Id=bank.Next+1,Crop="pea",Genes=Genome.Founder(v.S.Seed,"pea"),Dam=bank.Next,Generation=1,Filial=2,
            Born=v.F.Day,Last=v.F.Day,Seeds=need,Grade=need,Saved=need};
        bank.Next+=2;bank.Lines.Add(line);bank.Bred++;bank.Top=Math.Max(bank.Top,1);
        v.F.Seeds["pea"]+=need;
        Cell mother=new(0,0),father=new(2,0),plain=new(4,0);
        foreach(var at in new[]{mother,father,plain})Accept(v.Order("hoe",at));
        Drain(v);
        Accept(v.ChooseSeed("pea",line.Id));Accept(v.Order("sow",father,"pea"));Drain(v);
        Accept(v.ChooseSeed("pea",0));Accept(v.Buy("pea",need));Accept(v.Order("sow",mother,"pea"));Drain(v);
        Accept(v.Order("sow",plain,"radish"));Drain(v);
        Tile Bed(Cell at)=>v.F.Find(v.At(at)!.Id)!;
        Check(v.StrainOf(Bed(father)).Id==line.Id&&v.StrainOf(Bed(mother)).Trade&&Bed(plain).Crop=="radish","Aussaat aus Linie und Handelssaat");
        foreach(var t in v.F.Tiles){t.Age=t.Definition.Days-1;t.Soil.Moisture=100;}
        Check(v.InBloom(Bed(mother))&&v.InBloom(Bed(father)),"Blühtag");
        Accept(v.Cross(mother,Bed(father).Id));Drain(v);
        Check(v.PollenOf(Bed(mother))?.Id==line.Id,"Bestäubung");
        Ripen(v);
        int dam=Bed(mother).Id,sire=Bed(father).Id,rows=Bed(plain).Id;
        StaffTask Task(int bed)=>v.OpenStaffTasks().Single(t=>t.Tool=="harvest"&&t.Site==bed);
        Check(Task(dam) is {Wanted:false,Kept:Valley.CrossKept}&&Task(sire).Wanted&&Task(rows).Wanted,"Bestäubtes Beet nur auf Zuteilung");
        // The care plan of the morning round protects seed pods for employees as well.
        Accept(v.SaveMorningSettings(new CareSettings(Harvest:CareHarvest.HülsenSchonen)));
        Check(Task(dam).Kept==Valley.CrossKept&&Task(sire) is {Wanted:false,Kept:"Saat reift"}&&Task(rows).Wanted,"Hülsen schonen gilt für das Personal");
        Accept(v.SaveMorningSettings(null));
        Accept(v.Engage("enno",Contract.Aushilfe));
        Accept(v.BookShift("enno",v.F.Day,300,180));
        Until(v,()=>v.Employee("enno")!.OnDuty,"Schichtbeginn");
        Until(v,()=>v.LoadUnits(v.Employee("enno")!)>0,"Erste Ernte in der Kiste");
        v=Reload(v);
        Until(v,()=>v.Employee("enno") is {} e&&e.Body.Jobs.Count==0&&e.Load==null&&e.Body.Next==null&&!Bed(father).Ready&&!Bed(plain).Ready,"Freie Beete geerntet");
        var enno=v.Employee("enno")!;
        Check(Bed(mother).Ready&&v.PollenOf(Bed(mother))?.Id==line.Id&&v.StaffTotals.Tasks==2&&enno.OnDuty&&Task(dam).Holder=="","Kreuzung bleibt stehen");
        // Assigned by the owner, the bed is harvested like any other. The cross is lost with the fresh harvest.
        var quote=v.QuoteStaff("enno","harvest",dam);
        Check(quote.Ok,"Zuteilung möglich · "+quote.Reason);
        Accept(v.AssignStaff("enno","harvest",dam));
        Until(v,()=>!Bed(mother).Ready&&enno.Body.Jobs.Count==0&&enno.Load==null,"Zugeteilte Ernte");
        v.FlushNotes();
        Check(v.PollenOf(Bed(mother))==null&&v.StaffTotals.Tasks==3&&Told(v,"Die Kreuzung ist verworfen"),"Zuteilung erntet auch das bestäubte Beet");
        Console.WriteLine("OK PERSONAL Saatbeete · bestäubtes Beet bleibt für die Kreuzung stehen, „Hülsen schonen“ gilt auch für das Personal, 2 freie Beete selbstständig geerntet, Zuteilung bleibt möglich, Neuladen dazwischen");
    }

    // A stable with hens and a rooster, bought and supplied by the owner on the first day. The night brings the first eggs.
    const decimal StablePaidIn=568;
    static (Valley v,int coop) Stable(int hens=2,bool rooster=true){
        var v=Valley.Create(263);
        v.F.Money=32+StablePaidIn;
        Accept(v.Build("coop",new(-9,0)));
        int coop=v.S.Flocks.Single().Id;
        for(int i=0;i<hens;i++){Accept(v.Poultry(coop,"hen"));Drain(v);}
        if(rooster){Accept(v.Poultry(coop,"rooster"));Drain(v);}
        Accept(v.Game.Buy("wheat",40));
        Accept(v.Poultry(coop,"feed"));Drain(v);
        Accept(v.Poultry(coop,"water"));Drain(v);
        return (Night(v),coop);
    }
    static int Duty(Worker w,string tool)=>w.Duties>>Array.IndexOf(Valley.StaffTools,tool)&1;
    static bool Stall(string tool)=>tool.StartsWith("hen_",StringComparison.Ordinal);

    // One round at the stable: trough, feed and eggs once each, the watering can reserved, a reload inside every step.
    static void StableRound(){
        var (v,coop)=Stable();
        var flock=v.S.Flocks.Single();
        Accept(v.Order("hoe",new(0,0)));Drain(v);
        v.F.Seeds["radish"]=4;
        Accept(v.Order("sow",new(0,0),"radish"));Drain(v);
        var bed=v.F.Tiles.Single();bed.Soil.Moisture=10;
        Check(v.F.Day==2&&flock is {Need:2,Feed:0,Water:0,CanBreed:true}&&flock.Eggs.Count==2&&v.F.Items["wheat"]==38,"Stall am zweiten Morgen");
        Accept(v.Engage("kalle",Contract.Aushilfe));Accept(v.Engage("tomke",Contract.Aushilfe));
        var kalle=v.Employee("kalle")!;var tomke=v.Employee("tomke")!;
        // The field decides: Kalle may water, feed and collect, grooming takes level 2, Tomke has never kept animals.
        Check(Duty(kalle,"hen_water")==1&&Duty(kalle,"hen_feed")==1&&Duty(kalle,"hen_collect")==1&&Duty(kalle,"hen_care")==0&&
            Valley.StaffTools.Where(Stall).All(tool=>Duty(tomke,tool)==0)&&Valley.StaffTools.Take(6).SequenceEqual(new[]{"water","roots","weed","feed","harvest","pick"}),"Aufgaben nach Fach und Stufe");
        Check(v.QuoteStaff("tomke","hen_feed",coop) is {Ok:false,Code:"skill",Reason:"Hühner füttern verlangt Tierpflege Stufe 1 (angelernt). Tomke hat Stufe 0 (ungelernt). Eine Fortbildung hilft."}&&
            v.QuoteStaff("kalle","hen_care",coop) is {Ok:false,Code:"skill"} groom&&groom.Reason.StartsWith("Hühner pflegen verlangt Tierpflege Stufe 2 (geübt). Kalle hat Stufe 1")&&
            v.QuoteStaff("kalle","hen_feed",coop) is {Ok:false,Code:"duty"}&&v.QuoteStaff("kalle","hen_feed",bed.Id) is {Ok:false,Code:"task"}&&
            v.QuoteStaff("kalle","water",coop) is {Ok:false,Code:"task"}&&v.CourseBlock("tomke","animals")=="","Qualifikation vor der Vergabe");
        var open=v.OpenStaffTasks();
        Check(open.Select(t=>t.Tool).SequenceEqual(new[]{"hen_water","hen_feed","hen_care","hen_collect","water"})&&open.All(t=>t.Holder==""&&t.Wanted)&&
            open[0].Title=="Tränke füllen · Hühnerstall"&&open[3] is {Title:"Eier sammeln · Hühnerstall",Units:1},"Offene Stallarbeit · "+string.Join(", ",open.Select(t=>t.Title)));
        Accept(v.BookShift("kalle",v.F.Day,300,240));
        Until(v,()=>kalle.Body.Jobs.Count>0,"Erste Stallarbeit");
        decimal wage=Valley.ShiftWage(kalle.Rate,240),water=v.S.Water.Total;
        // The trough needs the one watering can. The owner is told who holds it and may still do other work at the stable.
        var mine=v.Order("water",v.By(bed.Id)!.At);
        var same=v.Poultry(coop,"water");
        var hand=v.ActionsAt(coop).Single(x=>x.Key=="hen_water");
        Check(kalle.Body.Jobs.Single().Tool=="hen_water"&&v.CanHolder==kalle&&v.CanUse=="bei Kalle"&&v.StaffKit(kalle).SequenceEqual(new[]{"Gießkanne"})&&
            !mine.Ok&&mine.Message.StartsWith("Die Gießkanne ist für Kalle Voss reserviert (Tränke füllen · Hühnerstall).")&&
            !same.Ok&&same.Message.StartsWith("Kalle Voss ist für diese Stallarbeit bereits eingeteilt (Tränke füllen).")&&
            !hand.Ready&&hand.Reason==same.Message&&v.Player.Jobs.Count==0&&Wages(v)==wage,"Gerätekonflikt an der Tränke · "+mine.Message+" · "+same.Message);
        Check(v.QuoteStaff("kalle","hen_water",coop) is {Ok:false,Code:"taken",Reason:"Bereits vorgemerkt."}&&
            v.QuoteStaff("kalle","hen_feed",coop) is {Ok:true,Kit:"Hühnerfutter",Cost:>0} offer&&offer.Start>=v.F.Minutes&&offer.End>offer.Start&&
            v.QuoteStaff("kalle","hen_collect",coop) is {Ok:true,Kit:"Erntekiste"},"Angebot für Futter und Eier");
        Accept(v.Poultry(coop,"care"));
        Check(v.OpenStaffTasks().Single(t=>t.Tool=="hen_care").Holder=="Du","Pflege beim Hofbesitzer");
        Drain(v);
        Check(flock is {Cared:true,Joy:72},"Eigene Stallpflege neben dem Personal");
        Valley Halfway(string tool){
            Until(v,()=>v.Employee("kalle") is {} k&&k.Body.Work>0&&k.Body.Jobs[0].Tool==tool,"Schritt "+tool);
            var saved=ValleyStore.Encode(v);
            v=ValleyStore.Decode(saved);
            Check(ValleyStore.Encode(v).SequenceEqual(saved),"Neuladen im Schritt "+tool);
            kalle=v.Employee("kalle")!;flock=v.S.Flocks.Single();
            Until(v,()=>kalle.Body.Jobs.FirstOrDefault()?.Tool!=tool,"Abschluss "+tool);
            return v;
        }
        v=Halfway("hen_water");
        Check(flock is {Water:2,Feed:0}&&v.S.Water.Total==water+2&&v.StaffTotals.Tasks==1&&v.CanHolder==null&&v.CanUse=="frei"&&v.Order("water",v.By(v.F.Tiles.Single().Id)!.At).Ok,"Tränke einmal gefüllt, Kanne wieder frei");
        v.Cancel();
        v=Halfway("hen_feed");
        Check(flock is {Water:2,Feed:2}&&v.F.Items["wheat"]==36&&v.StaffTotals.Tasks==2&&!v.Poultry(coop,"feed").Ok,"Futter einmal gebucht");
        // The newest fertile egg stays in the nest while a brood is possible. It is the owner's decision.
        v=Halfway("hen_collect");
        Check(flock.Eggs.Count==1&&flock.CanBreed&&flock.BreedingEgg==flock.Eggs[0]&&v.LoadUnits(kalle)==1&&v.F.Stats["eggs"]==1&&Lots(v,"egg")==1&&
            Free(v,"egg")==0&&v.StaffTotals.Tasks==3&&!v.OpenStaffTasks().Any(t=>t.Tool=="hen_collect")&&
            v.QuoteStaff("kalle","hen_collect",coop) is {Ok:false,Code:"task"},"Ein Ei in der Kiste, das Brutei bleibt");
        Accept(v.Poultry(coop,"breed"));Drain(v);
        Until(v,()=>kalle.Load==null,"Eier am Haus");
        Check(flock is {Brood:Flock.BroodDays}&&flock.Eggs.Count==0&&Free(v,"egg")==1&&v.S.Lots.Single(l=>l.K=="egg") is {Source:var source,Day:2}&&source==coop,"Brut aus dem geschonten Ei, Ei im Lager");
        EnterpriseTests.Audit(v,StablePaidIn);
        // The garden comes after the stable, with the same watering can.
        Until(v,()=>kalle.Body.Jobs.Count==0&&kalle.Body.Next==null&&v.StaffTotals.Tasks==4,"Gießen nach der Stallrunde");
        Accept(v.SendHome("kalle"));
        Until(v,()=>!kalle.OnDuty,"Schichtende");
        v=Reload(v);
        kalle=v.Employee("kalle")!;flock=v.S.Flocks.Single();
        Check(Wages(v)==wage&&v.Payroll.Single()==new WageSlip(2,"kalle",240,wage,"Schicht")&&kalle.Practice["animals"]==3&&kalle.Practice["care"]==1&&
            v.Game.Wet(v.F.Tiles.Single())&&v.OpenStaffTasks().Count==0&&flock is {Water:2,Feed:2,Cared:true}&&v.F.Items["wheat"]==36,"Lohn, Wasser und Futter je einmal");
        EnterpriseTests.Audit(v,StablePaidIn);
        Console.WriteLine($"OK PERSONAL Stallrunde · Tränke 2 l, Futter 2 Portionen und 1 Ei je einmal gebucht, Gießkanne für die Tränke reserviert, Brutei bleibt im Nest, Laden mitten in jedem der 3 Schritte, Lohn {Euro.Show(wage)} einmal");
    }

    // Seven days in which nobody but the staff looks after the stable: Selma on her working days, a booked
    // temp at the weekend and whenever she is ill. Feed, water, eggs and wages once each, with and without loading alike.
    static void StableWeek(){
        static (string data,string facts) Play(bool reload){
            var random=new Random(263);
            var (v,coop)=Stable();
            Accept(v.Poultry(coop,"feed"));Drain(v);
            Accept(v.Poultry(coop,"water"));Drain(v);
            Accept(v.Engage("selma",Contract.Vollzeit));Accept(v.Engage("kalle",Contract.Aushilfe));Accept(v.Engage("frieda",Contract.Aushilfe));
            Check(Valley.StaffTools.Where(Stall).All(tool=>Duty(v.Employee("selma")!,tool)==1)&&v.PlanText(v.Employee("selma")!)=="Mo Di Mi Do Fr 08:00–16:00","Tierwirtin mit allen Stallaufgaben");
            v=Night(v);
            int wheat=v.F.Items["wheat"],saves=0,own=0,ill=0,rounds=0;
            decimal cash=v.F.Money,used=v.S.Water.Total;
            List<string> cover=[];
            for(int day=3;day<=9;day++){
                Check(v.F.Day==day&&v.S.Flocks.Single() is {Feed:0,Water:0,Cared:false},$"Morgen von Tag {day}");
                // The contract decides who comes. A day off or a sick note is covered by a temp booked for two hours.
                var plan=v.PlannedShift(v.Employee("selma")!,day);
                string who=plan is {Kind:"Schicht"}?"selma":new[]{"kalle","frieda"}.First(key=>v.BookingBlock(key,day,480,120)=="");
                if(who=="selma")own++;
                else{
                    Accept(v.BookShift(who,day,480,120));
                    cover.Add($"{Valley.WeekdayNames[Valley.Weekday(day)]} {v.Employee(who)!.Name.Split(' ')[0]}");
                    if(plan!=null)ill++;
                }
                decimal nest=v.F.Stats["eggs"];
                while(v.F.Minutes<1020){
                    v.Advance(1+random.Next(12));
                    v.FlushNotes();
                    bool save=random.Next(4)==0;
                    if(save&&reload){v=Reload(v);saves++;}
                }
                var flock=v.S.Flocks.Single();
                if(v.F.Stats["eggs"]>nest)rounds++;
                Check(flock.Feed==flock.Need&&flock.Water==flock.Need&&(flock.Cared||who!="selma")&&flock.Eggs.Count==1&&flock.CanBreed&&
                    v.Player.Jobs.Count==0&&v.Crew.All(w=>!w.OnDuty&&w.Load==null)&&v.CanHolder==null&&OneWageADay(v)&&
                    v.Payroll.Single(p=>p.Day==day&&p.Kind=="Schicht").Who==who,
                    $"Abend von Tag {day} · {who} · Trog {flock.Feed}/{flock.Water} · gepflegt {flock.Cared} · Nest {flock.Eggs.Count} · Lohnzettel {string.Join(",",v.Payroll.Where(p=>p.Day==day).Select(p=>p.Who+" "+p.Kind))}");
                EnterpriseTests.Audit(v,StablePaidIn);
                if(day==9)break;
                Accept(v.Finish());v.FlushNotes();
                if(reload)v=Reload(v);
            }
            var stall=v.S.Flocks.Single();
            int laid=v.F.Reports.Sum(r=>r.Log.Eggs),collected=(int)v.F.Stats["eggs"];
            decimal wages=v.Payroll.Sum(p=>p.Amount);
            var eggs=v.S.Lots.Where(l=>l.K=="egg").ToArray();
            decimal labour=eggs.Sum(l=>v.Books.Lots.TryGetValue(l.Origin,out var pool)?pool.Parts.GetValueOrDefault(Valley.LabourPart):0)+
                v.Books.Centres.Values.Sum(c=>c.Parts.GetValueOrDefault(Valley.LabourPart));
            Check(v.F.Items["wheat"]==wheat-14&&v.S.Water.Total==used+14&&laid==collected+1&&eggs.Sum(l=>l.N)==collected&&eggs.All(l=>l.Source==coop)&&
                own+cover.Count==7&&own>=3&&cash-v.F.Money==wages&&v.StaffTotals.Shifts==7&&v.StaffTotals.Tasks==14+own+rounds&&stall.Joy>=85&&eggs.Any(l=>l.Q==2)&&
                labour>0&&labour<wages&&v.Earnings(7).IdleLabour==wages-labour,
                $"Woche · Weizen {wheat-v.F.Items["wheat"]} · Wasser {v.S.Water.Total-used} · gelegt {laid} · gesammelt {collected} · Chargen {eggs.Sum(l=>l.N)} · {v.StaffTotals} · eigene Tage {own} · Sammelgänge {rounds} · beste Güte {eggs.Where(l=>l.Q==2).Sum(l=>l.N)} · Löhne {wages} · Kasse {cash-v.F.Money} · Wohlbefinden {stall.Joy} · Lohn auf Eiern {labour} · ohne Zuordnung {v.Earnings(7).IdleLabour}");
            return (Canon(v),$"7 Tage ohne eigene Stallarbeit · Selma Aydin an {own} Tagen, Aushilfe an {cover.Count} ({string.Join(", ",cover)}{(ill>0?$", davon {ill} wegen Krankheit":"")}) · 14 Portionen Futter, 14 l Wasser · {collected} Eier gesammelt, davon {eggs.Where(l=>l.Q==2).Sum(l=>l.N)} in bester Güte · Wohlbefinden {stall.Joy} % · {v.StaffTotals.Tasks} Arbeiten · Löhne {Euro.Show(wages)}, davon {Euro.Show(labour)} auf Eiern und Stall"+(reload?$" · {saves} Zwischenstände":""));
        }
        var straight=Play(false);var loaded=Play(true);
        Check(straight.data==loaded.data,"Speichern und Laden ändern die Stallwoche");
        Console.WriteLine("OK PERSONAL Stallwoche · "+loaded.facts+" · Verlauf mit und ohne Laden gleich");
    }

    // An older staff book takes the stable on with the first step of the clock. Missing feed is said once a day.
    // Two stables share the grain and nothing is promised twice. The owner's own stable order changes hands.
    static void StableRules(){
        var (v,coop)=Stable();
        Accept(v.Engage("selma",Contract.Aushilfe));Accept(v.Engage("kalle",Contract.Aushilfe));
        int stable=Valley.StaffTools.Where(Stall).Sum(tool=>1<<Array.IndexOf(Valley.StaffTools,tool));
        foreach(var w in v.Crew)w.Duties&=~stable;
        v.S.Staff!.Rules=0;
        var old=ValleyStore.Encode(v);
        v=ValleyStore.Decode(old);
        Check(ValleyStore.Encode(v).SequenceEqual(old)&&v.S.Staff!.Rules==0&&v.Crew.All(w=>(w.Duties&stable)==0),"Älteres Personalbuch lädt unverändert");
        v.Advance(.05);
        var selma=v.Employee("selma")!;var kalle=v.Employee("kalle")!;
        Check(v.S.Staff!.Rules==Valley.StaffRules&&(selma.Duties&stable)==stable&&Duty(kalle,"hen_care")==0&&Duty(kalle,"hen_feed")==1&&
            v.Notices.Count(n=>n.Text.StartsWith("Angestellte mit Tierpflege versorgen jetzt auch den Hühnerstall."))==1,"Stallaufgaben nach dem ersten Schritt");
        Accept(v.SetDuties("kalle",kalle.Duties&~(1<<Array.IndexOf(Valley.StaffTools,"hen_feed")),true));
        v=Reload(v);v.Advance(.05);
        Check(Duty(v.Employee("kalle")!,"hen_feed")==0&&v.Notices.Count(n=>n.Text.StartsWith("Angestellte mit Tierpflege"))==1,"Abgeschaltete Aufgabe bleibt aus");
        var damaged=Reload(v);damaged.S.Staff!.Rules=Valley.StaffRules+1;
        try{ValleyStore.Encode(damaged);Check(false,"Unbekannter Regelstand angenommen");}catch(InvalidDataException){}
        // Not enough grain: Selma does the rest of the round and says it once. Bought feed is taken at once.
        v.F.Items["wheat"]=1;v.F.Money+=50;
        Accept(v.BookShift("selma",v.F.Day,v.F.Minutes>=480?(int)Math.Ceiling(v.F.Minutes/5)*5:480,240));
        selma=v.Employee("selma")!;
        var flock=v.S.Flocks.Single();
        Until(v,()=>selma.OnDuty&&flock.Water==flock.Need&&flock.Cared&&selma.Load==null&&selma.Body.Jobs.Count==0&&selma.Body.Next==null,"Stallrunde ohne Futter");
        v.Advance(30);
        string shortText="Für den Hühnerstall fehlt Hühnerfutter. Das Personal kann erst füttern, wenn du nachgekauft hast.";
        var warned=v.NewStaffWarnings();
        Check(flock.Feed==0&&v.F.Items["wheat"]==1&&warned.Count(n=>n.Text==shortText)==1&&v.Notices.Single(n=>n.Text==shortText) is {Count:1,Site:var site}&&site==coop&&
            !v.OpenStaffTasks().Any(t=>t.Tool=="hen_feed")&&v.NewStaffWarnings().Count==0,"Fehlendes Futter einmal gemeldet");
        v.FlushNotes();v=Reload(v);v.BeginObserving();
        selma=v.Employee("selma")!;flock=v.S.Flocks.Single();
        v.Advance(30);
        Check(v.Notices.Single(n=>n.Text==shortText).Count==1&&v.NewStaffWarnings().Count==0,"Nach dem Laden keine zweite Meldung");
        Accept(v.Game.Buy("wheat",5));
        Until(v,()=>flock.Feed==flock.Need,"Fütterung nach dem Kauf");
        Check(v.F.Items["wheat"]==4&&v.Notices.Single(n=>n.Text==shortText).Count==1,"Gekauftes Futter genutzt");
        // A second stable with one hen. Kalle has promised the last two portions to the first one.
        Accept(v.SendHome("selma"));
        Until(v,()=>!selma.OnDuty,"Schichtende");
        Check(v.Build("coop",new(4,1)).Ok,"Zweiter Stall");
        int second=v.S.Flocks.Single(f=>f.Id!=coop).Id;
        Accept(v.Poultry(second,"hen"));Drain(v);
        v=Night(v);
        kalle=v.Employee("kalle")!;selma=v.Employee("selma")!;
        v.F.Items["wheat"]=2;
        Accept(v.SetDuties("kalle",kalle.Duties|stable&~(1<<Array.IndexOf(Valley.StaffTools,"hen_care")),false));
        Accept(v.SetDuties("selma",selma.Duties,false));
        Accept(v.BookShift("kalle",v.F.Day,480,180));Accept(v.BookShift("selma",v.F.Day,480,180));
        Until(v,()=>kalle.OnDuty&&selma.OnDuty,"Schichtbeginn zu zweit");
        var first=v.S.Flocks.Single(f=>f.Id==coop);var other=v.S.Flocks.Single(f=>f.Id==second);
        Check(first is {Need:2,Feed:0}&&other is {Need:1,Feed:0}&&v.OpenStaffTasks().Count(t=>t.Tool=="hen_feed")==2,"Zwei hungrige Ställe");
        Accept(v.AssignStaff("kalle","hen_feed",coop));
        var refused=v.QuoteStaff("selma","hen_feed",second);
        var mine=v.Poultry(second,"feed");
        Check(refused is {Ok:false,Code:"fodder"}&&!mine.Ok&&mine.Message.StartsWith("Das letzte Hühnerfutter ist für das Personal vorgemerkt.")&&v.Player.Jobs.Count==0,
            "Futter nicht doppelt versprochen · "+refused.Reason+" · "+mine.Message);
        Until(v,()=>first.Feed==2,"Fütterung im ersten Stall");
        Check(v.F.Items["wheat"]==0&&other.Feed==0,"Futter einmal verbraucht");
        // The owner's own order changes hands as it was placed. Grooming stays where the level is missing.
        Accept(v.Game.Buy("wheat",2));
        Accept(v.Poultry(second,"feed"));
        var planned=v.Player.Jobs.ToList();
        var passed=v.HandOver("selma");
        Check(passed.Ok&&passed.Message=="1 Auftrag an Selma Aydin übergeben"&&v.Player.Jobs.Count==0&&selma.Body.Jobs.SequenceEqual(planned),"Eigener Stallauftrag übergeben · "+passed.Message);
        v=Reload(v);
        Until(v,()=>v.S.Flocks.Single(f=>f.Id==second).Feed==1,"Übergebene Fütterung");
        Accept(v.Poultry(coop,"care"));
        var kept=v.HandOver("kalle");
        Check(!kept.Ok&&kept.Message.StartsWith("Hühner pflegen verlangt Tierpflege Stufe 2")&&v.Player.Jobs.Single().Tool=="hen_care","Pflege bleibt beim Besitzer · "+kept.Message);
        Drain(v);
        Check(v.F.Items["wheat"]==1&&OneWageADay(v),"Futter und Lohn je einmal");
        EnterpriseTests.Audit(v,StablePaidIn+50);
        Console.WriteLine("OK PERSONAL Stallregeln · älteres Personalbuch übernimmt die Stallarbeit beim ersten Schritt, fehlendes Futter einmal gemeldet und nach dem Kauf genutzt, zwei Ställe ohne doppelt versprochenes Futter, eigener Stallauftrag übergeben, Pflege bleibt ohne Stufe 2 beim Besitzer");
    }

    // A seed line as the seed bank keeps it, without the generations before it.
    static Strain SeedLine(Valley v,string crop,int seeds){
        var bank=v.Diary.Bank??=new();
        var line=new Strain{Id=bank.Next+1,Crop=crop,Dam=bank.Next,Generation=1,Filial=2,Born=v.F.Day,Last=v.F.Day,
            Seeds=seeds,Grade=seeds,Saved=seeds};
        bank.Next+=2;bank.Lines.Add(line);bank.Bred++;bank.Top=Math.Max(bank.Top,1);
        v.F.Seeds[crop]+=seeds;
        return line;
    }
    // Planned sowing changes hands with crop, spacing and seed lot. Its seed stays reserved and is used exactly once.
    static void Sowing(){
        var v=Valley.Create(263);
        v.F.Money=300;v.F.Items["compost"]=1;
        for(int i=0;i<6;i++)Accept(v.Order("hoe",new(2*i,0)));
        Drain(v);
        int radish=Planting.For(Valley.Content.Goods["radish"],0).Portions,pea=Planting.For(Valley.Content.Goods["pea"],0).Portions;
        v.F.Seeds["radish"]=3*radish;
        var line=SeedLine(v,"pea",pea);
        Accept(v.ChooseSeed("pea",line.Id));
        int[] bed=v.F.Tiles.Select(t=>t.Id).ToArray();
        Accept(v.Engage("tomke",Contract.Aushilfe));Accept(v.Engage("enno",Contract.Aushilfe));
        Accept(v.BookShift("tomke",v.F.Day,300,240));Accept(v.BookShift("enno",v.F.Day,300,240));
        var tomke=v.Employee("tomke")!;
        Until(v,()=>tomke.OnDuty&&v.Employee("enno")!.OnDuty,"Schichtbeginn");
        decimal sown=v.F.Stats.GetValueOrDefault("sown");
        Accept(v.Order("sow",At(v,0),"radish"));Accept(v.Order("sow",At(v,1),"radish"));Accept(v.Order("sow",At(v,2),"pea"));
        Accept(v.Order("feed",At(v,3)));Accept(v.Order("sow",At(v,3),"radish"));
        var planned=v.Player.Jobs.ToList();
        Check(planned[2].Line==line.Id&&v.FreeSeed("radish")==0&&v.FreeOf("pea",line.Id)==0&&v.Player.Work==0,"Eigene Aussaat geplant");
        // The rows of the task list and who may take them.
        var rows=v.OpenStaffTasks().Where(t=>t.Tool=="sow").ToList();
        Check(rows.Count==4&&rows.All(t=>t.Holder=="Du")&&rows[2].Title=="Aussäen · Erbse · Beet "+bed[2],"Aussaat in der Aufgabenliste · "+string.Join(" | ",rows.Select(t=>t.Title+" "+t.Holder)));
        var skill=v.QuoteStaff("enno","sow",bed[0]);
        Check(!skill.Ok&&skill.Code=="skill"&&skill.Reason.StartsWith("Aussäen verlangt Gartenpflege Stufe 2"),"Aussaat erst ab Stufe 2 · "+skill.Reason);
        var quote=v.QuoteStaff("tomke","sow",bed[2]);
        Check(quote.Ok&&quote.Kit==$"{v.StrainName(line)} · {(pea==1?"1 Saatportion":$"{pea} Saatportionen")}","Saatposten im Angebot · "+quote.Kit);
        var shared=v.QuoteStaff("tomke","sow",bed[3]);
        Check(!shared.Ok&&shared.Code=="taken"&&shared.Reason.StartsWith("An diesem Beet stehen weitere Aufträge von dir"),"Ein Beet bleibt in einer Hand · "+shared.Reason);
        // One sowing from the list. The seed lot goes with it and stays reserved.
        Accept(v.AssignStaff("tomke","sow",bed[2]));
        Check(tomke.Body.Jobs.SequenceEqual([planned[2]])&&!v.Player.Jobs.Contains(planned[2])&&v.FreeOf("pea",line.Id)==0&&
            v.OpenStaffTasks().Single(t=>t.Site==bed[2]).Holder=="Tomke Harms","Aussaat einzeln übergeben");
        var claim=v.Order("sow",At(v,2),"radish");
        Check(!claim.Ok&&claim.Message.StartsWith("Tomke Harms ist hier bereits eingeteilt (Aussäen)"),"Beet beim Personal · "+claim.Message);
        var spent=v.Order("sow",At(v,4),"pea");
        Check(!spent.Ok&&spent.Message.StartsWith("Zu wenig Saatgut"),"Saat beim Personal vorgemerkt · "+spent.Message);
        // The rest of the plan through the order book. The bed with two orders stays with the player.
        var passed=v.HandOver("tomke");
        Check(passed.Ok&&passed.Message.StartsWith("2 Aufträge an Tomke Harms übergeben")&&passed.Message.EndsWith("Mehrere Aufträge am selben Ziel bleiben bei dir.")&&
            tomke.Body.Jobs.SequenceEqual([planned[2],planned[0],planned[1]])&&v.Player.Jobs.SequenceEqual([planned[3],planned[4]])&&v.FreeSeed("radish")==0,
            "Übergabe mit Aussaat · "+passed.Message);
        v=Reload(v);tomke=v.Employee("tomke")!;
        Check(tomke.Body.Jobs.Count(j=>j.Tool=="sow")==3&&v.FreeSeed("radish")==0&&v.FreeOf("pea",line.Id)==0,"Vorgemerkte Saat nach dem Laden");
        // Saved in the middle of the first sowing.
        Until(v,()=>tomke.Body.Work>0&&tomke.Body.Jobs[0].Tool=="sow","Aussaat beginnt");
        string before=Canon(v);
        v=Reload(v);tomke=v.Employee("tomke")!;
        Check(Canon(v)==before&&tomke.Body.Work>0,"Mitten in der Aussaat gespeichert und geladen");
        Until(v,()=>tomke.Body.Jobs.Count==0&&!v.Busy,"Aussaat erledigt");
        var tiles=v.F.Tiles;
        Check(tiles[0].Crop=="radish"&&tiles[1].Crop=="radish"&&tiles[2].Crop=="pea"&&tiles[3].Crop=="radish"&&tiles[3].Feed&&tiles[4].Crop==""&&
            v.StrainOf(tiles[2]).Id==line.Id&&v.StrainOf(tiles[0]).Trade&&v.Line(line.Id)!.Seeds==0&&v.F.Seeds["radish"]==0&&v.F.Seeds["pea"]==0&&
            v.F.Stats["sown"]==sown+4&&v.StaffTotals.Tasks==3&&tomke.Practice["care"]==3,"Saat genau einmal verbraucht · Linie bleibt · "+
            string.Join(",",tiles.Select(t=>t.Crop+(t.Feed?"+":"")))+$" · Linie {v.StrainOf(tiles[2]).Id}/{line.Id} · Saat {v.F.Seeds["radish"]} {v.F.Seeds["pea"]} · gesät {v.F.Stats["sown"]-sown} · Arbeiten {v.StaffTotals.Tasks} · Übung {tomke.Practice["care"]}");
        decimal labour=bed.Take(3).Sum(id=>v.Books.Centres.TryGetValue(id,out var pool)?pool.Parts.GetValueOrDefault(Valley.LabourPart):0);
        Check(labour>0&&bed.Take(3).All(id=>v.Books.Centres[id].Parts.GetValueOrDefault(Valley.LabourPart)>0)&&v.Payroll.Count==2&&OneWageADay(v),"Lohnanteil auf den gesäten Beeten · "+labour);
        // A sowing left at the end of the shift or by a stop is gone, and its seed is free again.
        v.F.Seeds["radish"]=2*radish;
        Accept(v.Order("sow",At(v,4),"radish"));Accept(v.Order("sow",At(v,5),"radish"));
        Accept(v.AssignStaff("tomke","sow",bed[4]));Accept(v.AssignStaff("tomke","sow",bed[5]));
        Check(v.FreeSeed("radish")==0&&v.Player.Jobs.Count==0,"Zweite Übergabe");
        var stop=v.StopStaff("tomke");
        Check(stop.Ok&&stop.Message.Contains("Die geplante Aussaat ist verworfen, die Saat ist wieder frei.")&&v.FreeSeed("radish")==2*radish&&
            tomke.Body.Jobs.Count==0,"Abbruch gibt die Saat frei · "+stop.Message);
        Accept(v.Order("sow",At(v,4),"radish"));Accept(v.Order("sow",At(v,5),"radish"));
        Accept(v.AssignStaff("tomke","sow",bed[4]));Accept(v.AssignStaff("tomke","sow",bed[5]));
        Accept(v.SendHome("tomke"));
        Until(v,()=>!tomke.OnDuty,"Vorzeitiges Schichtende");
        Check(v.FreeSeed("radish")>=radish&&Told(v,"schafft die Aussaat an ")&&Told(v,"Die Saat ist wieder frei.")&&tiles[5].Crop=="","Schichtende meldet liegengebliebene Aussaat");
        v=Reload(v);
        Console.WriteLine($"OK PERSONAL Aussaat · Erbse aus {v.StrainName(line)} und 2 Beete Radieschen an Tomke übergeben, Saat vorgemerkt, mitten in der Aussaat gespeichert und geladen, Saat genau einmal verbraucht, Linie bleibt, Lohnanteil {Euro.Show(labour)} auf den Beeten, Aussaat ab Gartenpflege Stufe 2, Beet mit zwei Aufträgen bleibt beim Spieler, Abbruch und Schichtende geben die Saat frei");
    }

    // A foreman hands the owner's planned work to the staff at the start of their shift: the colleagues first, the
    // foreman takes what is left or what needs a higher level. Once per shift, also across a reload.
    static void Foreman(){
        static string Plan(Valley v)=>string.Join(";",v.Crew.Select(w=>w.Key+":"+string.Join(",",w.Body.Jobs.Select(j=>j.Tool+j.Id))))+
            "|"+string.Join(",",v.Player.Jobs.Select(j=>j.Tool+j.Id));
        static Valley Day(bool reload){
            var v=Farm(6);
            v.F.Money=400;v.F.Items["compost"]=2;
            Accept(v.Engage("tomke",Contract.Vollzeit));Accept(v.Engage("enno",Contract.Vollzeit));
            Accept(v.Appoint("tomke"));
            v=Night(v);
            Clock(v,478);
            v.F.Tiles[0].Weed=v.F.Tiles[1].Weed=true;
            foreach(var t in v.F.Tiles)t.Soil.Moisture=10;
            Accept(v.Order("water",At(v,2)));Accept(v.Order("water",At(v,3)));Accept(v.Order("weed",At(v,0)));
            Accept(v.Order("weed",At(v,1)));Accept(v.Order("feed",At(v,4)));
            if(reload)v=Reload(v);
            Clock(v,482);
            return v;
        }
        var v=Day(false);var same=Day(true);
        Check(Plan(v)==Plan(same),"Verteilung mit und ohne Laden gleich · "+Plan(v)+" / "+Plan(same));
        var tomke=v.Employee("tomke")!;var enno=v.Employee("enno")!;
        var told=v.Notices.Where(n=>n.Text.Contains(" verteilt ")).Select(n=>n.Text).ToList();
        Check(told.Count==1&&told[0]=="Tomke Harms verteilt 5 Aufträge aus deinem Arbeitsplan · Enno 4, Tomke 1."&&
            v.Player.Jobs.Count==0&&tomke.Body.Jobs.Count(j=>j.Tool=="feed")==1&&enno.Body.Jobs.Count(j=>j.Tool is "water" or "weed")==4,
            "Vorarbeit verteilt · "+string.Join(" | ",told)+" · "+Plan(v));
        v=Reload(v);
        Clock(v,540);
        Check(v.Notices.Count(n=>n.Text.Contains(" verteilt "))==1,"Nach dem Laden nicht noch einmal verteilt");
        Until(v,()=>v.Crew.All(w=>w.Body.Jobs.Count==0),"Verteilte Aufträge");
        Check(!v.F.Tiles[0].Weed&&!v.F.Tiles[1].Weed&&v.Game.Wet(v.F.Tiles[2])&&v.Game.Wet(v.F.Tiles[3])&&v.F.Tiles[4].Feed&&
            v.F.Items["compost"]==1,"Verteilte Aufträge erledigt");
        var again=v.Appoint("tomke");
        Check(!again.Ok&&again.Message=="Tomke Harms führt die Tagesplanung bereits.","Vorarbeit doppelt · "+again.Message);
        Accept(v.Engage("frieda",Contract.Teilzeit));
        var weak=v.Appoint("frieda");
        Check(!weak.Ok&&weak.Message=="Frieda Albrecht braucht in einem Fach mindestens Stufe 3.","Vorarbeit ohne Stufe 3 · "+weak.Message);
        Accept(v.Dismiss("frieda"));
        Accept(v.Engage("kalle",Contract.Aushilfe));
        var spare=v.Appoint("kalle");
        Check(!spare.Ok&&spare.Message=="Die Tagesplanung führt nur, wer einen festen Vertrag hat.","Vorarbeit für Aushilfe · "+spare.Message);
        Accept(v.Appoint("enno"));
        Check(v.Foreman==v.Employee("enno")&&!v.Employee("tomke")!.Lead,"Vorarbeit wechselt");
        Accept(v.Dismiss("enno"));
        v=Reload(v);
        Check(v.Foreman==null&&v.Crew.All(w=>!w.Lead),"Kündigung beendet die Vorarbeit");
        // Without a foreman the plan stays with the owner.
        v=Night(v);
        Clock(v,478);
        foreach(var t in v.F.Tiles)t.Soil.Moisture=10;
        Accept(v.Order("water",At(v,5)));
        Clock(v,482);
        Check(v.Player.Jobs.Any(j=>j.Tool=="water"&&j.Id==v.F.Tiles[5].Id)&&v.Employee("tomke")!.OnDuty&&
            !v.Employee("tomke")!.Body.Jobs.Any(j=>j.Id==v.F.Tiles[5].Id),"Ohne Vorarbeit bleibt der Plan beim Spieler");
        Console.WriteLine("OK PERSONAL Vorarbeit · Tomke verteilt zu Schichtbeginn 5 geplante Aufträge, Enno 4 und Düngen an Tomke, mit und ohne Laden gleich, "+
            "einmal je Schicht · Stufe 3 und fester Vertrag verlangt, Wechsel und Kündigung beenden die Vorarbeit");
    }

    // Mira on fixed weekdays: booked once on such a morning, across loading too, refused without money, ended by the owner.
    static void MiraDays(){
        // The farm log holds the current day.
        static decimal Casual(Valley v)=>v.F.Log.Expense.GetValueOrDefault("Aushilfe");
        static int Told(Valley v,string start)=>v.Notices.Count(n=>n.Text.StartsWith(start));
        var v=Farm();
        Check(v.F.Day==1&&Valley.Weekday(1)==0&&v.F.Minutes>=Valley.MiraMorning&&v.NextMiraDay==0&&v.MiraDays==0,"Montag nach dem Morgen");
        var same=v.PlanMira(0);
        Check(!same.Ok&&same.Message=="Die festen Tage sind unverändert."&&v.S.Staff==null,"Unverändert · "+same.Message);
        var plan=v.PlanMira(1|4);
        Check(plan.Ok&&plan.Message=="Mira kommt fest am Mo, Mi. Der Hof bucht sie an diesen Tagen morgens für je 18,00 €, wenn die Kasse reicht. Erster fester Tag: Tag 3 (Mi).",
            "Feste Tage · "+plan.Message);
        Check(v.MiraDue(1)==0&&v.MiraDue(2)==0&&v.MiraDue(3)==18&&v.MiraDue(8)==18&&v.MiraDue(10)==18,"Fällige feste Tage ab Mittwoch");
        // The cash forecast counts the standing days as fixed payments and names them.
        var outlook=v.Forecast();
        Check(outlook.Days.Single(d=>d.Day==3).Wages==18&&outlook.Days.Where(d=>d.Day!=3).All(d=>d.Wages==0)&&outlook.Fixed==18&&
            v.ExplainForecast(outlook).Any(t=>t.Contains("Löhne 18,00 €, davon Mira an festen Tagen 18,00 €")),
            "Prognose mit festen Tagen · "+string.Join(" | ",v.ExplainForecast(outlook).Take(2)));
        v.Advance(.05);
        Check(!v.Shift&&Casual(v)==0&&v.NextMiraDay==3&&!v.Crew.Any(),"Der begonnene Montag bleibt ungebucht");
        v=Night(v);v.Advance(.05);
        Check(v.F.Day==2&&!v.Shift&&Casual(v)==0,"Dienstag ohne Buchung");
        v=Night(v);
        decimal cash=v.F.Money;
        v.Advance(.05);
        Check(v.F.Day==3&&v.Shift&&v.S.Trips==0&&Casual(v)==18&&v.F.Money==cash-18&&
            Told(v,"Mira ist heute fest gebucht und übernimmt bis zu vier Marktwege · −18,00 €.")==1,"Mittwoch gebucht · "+Casual(v));
        Check(v.MiraDue(3)==0&&v.MiraDue(8)==18,"Gebuchter Mittwoch ist nicht mehr fällig");
        var twice=v.Hire();
        Check(!twice.Ok&&twice.Message=="Mira ist für heute bereits gebucht.","Keine zweite Buchung · "+twice.Message);
        v=Reload(v);Clock(v,600);
        Check(v.Shift&&Casual(v)==18&&Told(v,"Mira ist heute fest gebucht")==1&&v.NextMiraDay==8,"Nach dem Laden genau einmal gebucht");
        // Too little cash: the morning tells why and books nothing.
        v=Night(v);v.Advance(.05);
        var wednesday=v.ForecastChecks().Single(c=>c.Day==3);
        Check(wednesday.Planned==18&&wednesday.Paid==18,$"Abgleich zählt Mira als feste Zahlung · geplant {wednesday.Planned}, bezahlt {wednesday.Paid}");
        var friday=v.PlanMira(1|4|16);
        Check(v.F.Day==4&&friday.Message.EndsWith("Erster fester Tag: morgen (Fr).")&&v.NextMiraDay==5,"Freitag dazu · "+friday.Message);
        v.F.Money=10;
        v=Night(v);v.Advance(.05);
        Check(v.F.Day==5&&!v.Shift&&Casual(v)==0&&Told(v,"Mira ist heute nicht fest gebucht. Eine Schicht kostet 18,00 €.")==1,
            $"Ohne Geld keine Buchung · Tag {v.F.Day} Schicht {v.Shift} Aushilfe {Casual(v)} · "+string.Join(" | ",v.Notices.Select(n=>n.Text).Where(t=>t.StartsWith("Mira"))));
        v=Reload(v);v.F.Money=100;v.Advance(.05);
        Check(!v.Shift&&Casual(v)==0,"Ein abgelehnter Morgen bleibt abgelehnt");
        // Played through the night: the booking comes at 06:00 of the next standing day.
        Accept(v.PlanMira(32));
        Until(v,()=>v.F.Day==6&&v.F.Minutes>=Valley.MiraMorning-5,"Samstag kurz vor 06:00");
        Check(!v.Shift&&Casual(v)==0,"Vor 06:00 nicht gebucht");
        Until(v,()=>v.F.Minutes>=Valley.MiraMorning+1,"Samstag 06:01");
        Check(v.Shift&&Casual(v)==18,"Um 06:00 gebucht · "+Casual(v));
        var stop=v.PlanMira(0);
        Check(stop.Ok&&stop.Message=="Mira kommt nicht mehr an festen Tagen. Einzelne Tage buchst du im Handel."&&v.NextMiraDay==0,"Feste Tage beendet · "+stop.Message);
        v=Night(v);v.Advance(.05);
        Check(v.F.Day==7&&!v.Shift&&Casual(v)==0,"Ohne feste Tage keine Buchung");
        var damaged=Reload(v);damaged.S.Staff!.Mira=128;
        try{ValleyStore.Encode(damaged);Check(false,"Ungültige Wochentage angenommen");}catch(InvalidDataException){}
        damaged=Reload(v);damaged.S.Staff!.MiraDay=v.F.Day+1;
        try{ValleyStore.Encode(damaged);Check(false,"Feste Buchung in der Zukunft angenommen");}catch(InvalidDataException){}
        Console.WriteLine("OK PERSONAL Mira feste Tage · Mo und Mi gebucht ab dem nächsten Morgen, einmal je Tag auch nach dem Laden, 18,00 € unter Aushilfe, "+
            "ohne Geld abgelehnt mit Grund, um 06:00 beim Durchspielen der Nacht, abbestellt ohne Buchung");
    }

    // An absence of a contract shift gets a proposal: the colleague on call who knows most of the duties, booked once.
    static void StandIn(){
        var v=Farm();v.F.Money=500;
        Accept(v.Engage("tomke",Contract.Teilzeit));
        var tomke=v.Employee("tomke")!;
        var none=v.StandIn("tomke");
        Check(v.CoverFor(tomke)==null&&v.CoverNote(tomke)==""&&!none.Ok&&none.Message=="Tomke Harms fehlt heute und morgen in keiner Schicht.","Kein Ausfall · "+none.Message);
        v=Night(v);tomke=v.Employee("tomke")!;
        tomke.Sick=3;
        var alone=v.StandIn("tomke");
        Check(v.F.Day==2&&v.MissedShift(tomke,3) is {Start:480,Minutes:240,Kind:"Krank"}&&v.CoverFor(tomke)==null&&!alone.Ok&&
            alone.Message=="Für Tomke steht keine Aushilfe auf Abruf bereit. Übergib Aufträge an das übrige Personal oder stelle eine Aushilfe ein.","Ohne Aushilfe · "+alone.Message);
        Accept(v.Engage("enno",Contract.Aushilfe));Accept(v.Engage("selma",Contract.Aushilfe));
        var plan=v.CoverFor(tomke)!;
        var sub=v.Employee(plan.Key)!;
        Check(plan is {Day:3,Start:480,Minutes:240,Why:"Krank"}&&plan.Cost==Valley.ShiftWage(sub.Rate,240)&&sub.Kind==Contract.Aushilfe&&
            v.CoverNote(tomke)==$"Vorschlag: {sub.Name} vertritt Tomke am Tag 3 (Mi) von 08:00 bis 12:00 Uhr für {Euro.Show(plan.Cost)}.",
            "Vorschlag · "+v.CoverNote(tomke));
        decimal cash=v.F.Money;
        var booked=v.StandIn("tomke");
        Check(booked.Ok&&booked.Message.StartsWith("Vertretung für Tomke   ·   "+sub.Name+" kommt morgen von 08:00 bis 12:00 Uhr")&&
            sub.Booked==new Booking(3,480,240)&&v.F.Money==cash,"Vertretung gebucht · "+booked.Message);
        var twice=v.StandIn("tomke");
        Check(v.StandInBy(tomke)==sub&&!twice.Ok&&twice.Message==$"{sub.Name} vertritt Tomke am Tag 3 (Mi) von 08:00 bis 12:00 Uhr."&&v.CoverFor(tomke)==null&&
            v.Crew.Count(c=>c.Booked!=null)==1,"Kein zweiter Vorschlag · "+twice.Message);
        v=Reload(v);tomke=v.Employee("tomke")!;
        Check(v.CoverNote(tomke)==twice.Message,"Nach dem Laden besetzt");
        v=Night(v);Clock(v,540);
        tomke=v.Employee("tomke")!;sub=v.Employee(plan.Key)!;
        Check(v.F.Day==3&&!tomke.OnDuty&&sub.OnDuty&&sub.Until==720&&OneWageADay(v)&&
            v.Payroll.Count(p=>p.Day==3&&p.Who=="tomke"&&p.Kind=="Krank")==1&&v.Payroll.Count(p=>p.Day==3&&p.Who==plan.Key&&p.Kind=="Schicht")==1,
            "Je Person ein Lohn am Mittwoch");
        // Leave works the same. On the day itself only the rest of the shift is proposed.
        v=Night(v);tomke=v.Employee("tomke")!;
        tomke.Holidays=1;Accept(v.GrantLeave("tomke",5));
        Check(v.CoverFor(tomke) is {Day:5,Start:480,Minutes:240,Why:"Urlaub"},"Urlaub am Freitag");
        v=Night(v);Clock(v,540);tomke=v.Employee("tomke")!;
        var rest=v.CoverFor(tomke);
        Check(rest is {Day:5,Why:"Urlaub"}&&rest.Start>=540&&rest.Start%5==0&&rest.Start+rest.Minutes<=720&&rest.Minutes>=120&&rest.Minutes%30==0,
            $"Rest des Urlaubstags · {rest?.Start} {rest?.Minutes}");
        Accept(v.StandIn("tomke"));
        Check(v.Crew.Count(c=>c.Booked is {Day:5})==1&&v.CoverFor(tomke)==null,"Vertretung für den Rest des Tages");
        // The stand-in stays longer: one hour at a time, paid at once with a quarter on top, two hours a day at most.
        Until(v,()=>v.Crew.Any(c=>c.Booked==null&&c.OnDuty),"Vertretung im Dienst");
        var late=v.Crew.First(c=>c.OnDuty);
        int until=late.Until,content=late.Content;
        decimal before=v.F.Money,hour=Valley.ShiftWage(late.Rate*1.25m,60);
        var more=v.Overtime(late.Key);
        Check(more.Ok&&late.Until==until+60&&v.F.Money==before-hour&&v.OvertimeToday(late)==60&&late.Content<content&&
            v.Payroll.Count(p=>p.Day==5&&p.Who==late.Key&&p.Kind=="Überstunden")==1&&OneWageADay(v),"Überstunde · "+more.Message);
        Accept(v.Overtime(late.Key));
        var third=v.Overtime(late.Key);
        Check(!third.Ok&&third.Message.EndsWith("macht heute schon 2 Überstunden.")&&late.Until==until+120&&v.F.Money==before-2*hour,"Höchstens zwei Überstunden · "+third.Message);
        v=Reload(v);
        Check(v.OvertimeToday(v.Employee(late.Key)!)==120&&v.Employee(late.Key)!.Until==until+120,"Überstunden nach dem Laden");
        Until(v,()=>!v.Employee(late.Key)!.OnDuty,"Schichtende nach den Überstunden");
        Check(v.F.Minutes>=until+120,"Schicht endet erst nach den Überstunden");
        Console.WriteLine($"OK PERSONAL Vertretung · Krankheit am Mittwoch: Vorschlag {sub.Name.Split(' ')[0]} 08:00–12:00 für {Euro.Show(plan.Cost)}, "+
            "einmal gebucht, danach besetzt auch nach dem Laden, je Person ein Lohn · Urlaub am Freitag ab jetzt für den Rest der Schicht · ohne Aushilfe mit Grund · "+
            $"Überstunden: {late.Name.Split(' ')[0]} bleibt zweimal eine Stunde länger, je {Euro.Show(hour)} mit Zuschlag sofort gebucht, die dritte abgelehnt, nach dem Laden gleich");
    }

    // Six levels: a work area set higher goes first, a single task pinned Sofort before it, begun work runs to its end,
    // low work rises while it waits, everything survives a reload, damaged levels are refused.
    // Urgent work left at the end of a shift: the farm post proposes one paid hour more, once a day and only for urgent work.
    static void Urge(){
        var v=Farm();v.F.Money=200;
        foreach(var t in v.F.Tiles)t.Weed=true;
        Accept(v.Engage("tomke",Contract.Aushilfe));
        Accept(v.BookShift("tomke",v.F.Day,480,120));
        var w=v.Employee("tomke")!;
        int Urged(Valley x)=>x.Notices.Count(n=>n.Text.StartsWith("Tomke Harms hat noch bis",StringComparison.Ordinal));
        Clock(v,575);
        Check(w.OnDuty&&v.UrgentFor(w)==0&&Urged(v)==0,"Ohne dringende Arbeit kein Vorschlag");
        // The same day with weeding on Sehr hoch: half an hour before the end the post proposes the hour once.
        var u=Farm(12);u.F.Money=200;
        foreach(var t in u.F.Tiles)t.Weed=true;
        Accept(u.Engage("tomke",Contract.Aushilfe));
        Accept(u.SetAreaRank("care",2));
        Accept(u.SetAreaRank("water",2));
        // Twelve beds take the owner past eight o'clock: the shift begins at the next half hour.
        int start=((int)u.F.Minutes/30+1)*30;
        Accept(u.BookShift("tomke",u.F.Day,start,120));
        var tomke=u.Employee("tomke")!;
        Clock(u,start+85);
        Check(tomke.OnDuty&&Urged(u)==0,"Vor der letzten halben Stunde still");
        Clock(u,start+95);
        int urgent=u.UrgentFor(tomke);
        Check(urgent>0&&Urged(u)==1&&u.Notices.Single(n=>n.Text.StartsWith("Tomke Harms hat noch bis",StringComparison.Ordinal)) is {Path:"crew"} told&&
            told.Text.Contains($"Überstunde bis {Valley.Clock(start+180)} Uhr")&&tomke.Urged==u.F.Day,"Vorschlag einmal · "+urgent+" · "+u.OvertimeBlock(tomke));
        var back=Reload(u);
        Clock(back,start+115);
        Check(Urged(back)==1&&back.Employee("tomke")!.Urged==back.F.Day,"Nach dem Laden kein zweiter Vorschlag");
        var spoiled=Reload(u);spoiled.Employee("tomke")!.Urged=spoiled.F.Day+1;
        try{ValleyStore.Encode(spoiled);Check(false,"Vorschlag in der Zukunft angenommen");}catch(InvalidDataException){}
        Console.WriteLine($"OK PERSONAL Überstunde vorgeschlagen · Jäten und Gießen auf Sehr hoch, eine halbe Stunde vor Schichtende {urgent} dringende Aufgaben offen, "+
            $"die Hofpost schlägt eine Überstunde bis {Valley.Clock(start+180)} Uhr einmal vor, nach dem Laden nicht noch einmal · ohne dringende Arbeit kein Vorschlag");
    }

    static void Ranks(){
        var v=Farm();v.F.Money=200;
        foreach(int i in (int[])[0,2,4])v.F.Tiles[i].Weed=true;
        Accept(v.Engage("tomke",Contract.Aushilfe));
        var open=v.OpenStaffTasks();
        Check(open.All(t=>t.Rank==Valley.NormalRank&&t.Why=="")&&v.AreaRank("care")==Valley.NormalRank&&v.S.Staff!.Ranks==null,"Ohne Stufen alles Normal");
        Accept(v.SetAreaRank("care",2));
        open=v.OpenStaffTasks();
        Check(open[0] is {Tool:"weed",Rank:2,Why:"Jäten und Kompost"}&&open.Where(t=>t.Tool=="water").All(t=>t.Rank==Valley.NormalRank),"Jäten zuerst · "+open[0].Title);
        var same=v.SetAreaRank("care",2);
        Check(!same.Ok&&!v.SetAreaRank("garden",1).Ok&&!v.SetAreaRank("care",7).Ok,"Unveränderte und ungültige Stufe · "+same.Message);
        int pinned=open.First(t=>t.Tool=="water"&&!v.F.Find(t.Site)!.Weed).Site;
        Accept(v.PinTask("water",pinned,true));
        open=v.OpenStaffTasks();
        Check(open[0] is {Tool:"water",Rank:1,Why:"vorgezogen"}&&open[0].Site==pinned&&!v.PinTask("water",pinned,true).Ok,"Einzeln vorgezogen");
        Accept(v.BookShift("tomke",v.F.Day,480,360));
        var tomke=v.Employee("tomke")!;
        Until(v,()=>tomke.Body.Jobs.Count>0,"Erster Auftrag");
        // Fetching water may come before the watering itself.
        Check(tomke.Body.Jobs.First(j=>j.Tool!="fill") is {Tool:"water"} first&&first.Id==pinned,"Sofort zuerst · "+string.Join(", ",tomke.Body.Jobs.Select(v.StaffJobTitle)));
        Until(v,()=>tomke.Body.Jobs.FirstOrDefault()?.Tool=="weed","Danach Jäten");
        int weeding=tomke.Body.Jobs[0].Id;
        Until(v,()=>v.S.Staff!.Pins==null,"Erledigte Aufgabe verliert die Vorziehung");
        // Begun work runs to its end, even when another task is taken first now.
        Until(v,()=>tomke.Body.Work>0&&tomke.Body.Jobs.FirstOrDefault()?.Tool=="weed","Jäten begonnen");
        weeding=tomke.Body.Jobs[0].Id;
        int next=v.OpenStaffTasks().First(t=>t.Tool=="water"&&t.Holder=="").Site;
        Accept(v.PinTask("water",next,true));
        v.Advance(.05);
        Check(tomke.Body.Jobs.FirstOrDefault() is {Tool:"weed"} job&&job.Id==weeding&&tomke.Body.Work>0,"Begonnene Arbeit läuft weiter");
        Until(v,()=>tomke.Body.Jobs.Any(j=>j.Tool=="water"&&j.Id==next),"Dann die vorgezogene Aufgabe");
        Accept(v.PinTask("water",next,false));
        var saved=ValleyStore.Encode(v);
        Check(ValleyStore.Encode(Reload(v)).SequenceEqual(saved),"Neuladen mit Stufen");
        // Low work rises one level per three hours on duty, never above Normal.
        var w2=Farm();w2.F.Money=200;
        Accept(w2.Engage("tomke",Contract.Aushilfe));
        Accept(w2.SetAreaRank("water",6));
        Accept(w2.SetDuties("tomke",w2.Employee("tomke")!.Duties,false));
        Accept(w2.BookShift("tomke",w2.F.Day,480,360));
        var idle=w2.Employee("tomke")!;
        Until(w2,()=>idle.OnDuty,"Schicht ohne Selbstständigkeit");
        int from=(int)w2.F.Minutes,dry=w2.OpenStaffTasks().First(t=>t.Tool=="water").Site;
        Check(w2.TaskRank("water",dry)==(6,"Gießen"),"Freie Kapazität");
        Clock(w2,from+185);
        Check(w2.TaskRank("water",dry) is (5,var why)&&why=="wartet seit 3 h","Nach drei Stunden eine Stufe höher · "+w2.TaskRank("water",dry));
        w2=Reload(w2);
        Check(w2.TaskRank("water",dry).Rank==5,"Wartezeit nach dem Laden");
        Clock(w2,from+365);
        Check(w2.TaskRank("water",dry).Rank==Valley.NormalRank,"Höchstens bis Normal · "+w2.TaskRank("water",dry));
        Accept(w2.Order("water",w2.By(dry)!.At));
        Drain(w2);
        for(int i=0;i<200;i++)w2.Advance(.05);
        Check(w2.S.Staff!.Waits?.ContainsKey("water "+dry)!=true,"Erledigt vergisst die Wartezeit");
        // A person's own level replaces the level of the farm for this person only.
        var w3=Farm();w3.F.Money=200;
        foreach(int i in (int[])[0,2])w3.F.Tiles[i].Weed=true;
        Accept(w3.Engage("tomke",Contract.Aushilfe));
        Accept(w3.SetAreaRank("care",2));
        Accept(w3.SetPersonRank("tomke","water",1));
        var own=w3.Employee("tomke")!;
        Check(w3.AreaRank(own,"water")==1&&w3.AreaRank(own,"care")==2&&w3.AreaRank("water")==Valley.NormalRank&&
            !w3.SetPersonRank("tomke","water",1).Ok&&!w3.SetPersonRank("tomke","garden",2).Ok&&!w3.SetPersonRank("tomke","water",7).Ok&&
            !w3.SetPersonRank("nobody","water",2).Ok,"Eigene Stufe einmal und gültig");
        Accept(w3.BookShift("tomke",w3.F.Day,480,360));
        Until(w3,()=>own.Body.Jobs.Any(j=>j.Tool!="fill"),"Erster Auftrag mit eigener Stufe");
        Check(own.Body.Jobs.First(j=>j.Tool!="fill").Tool=="water","Eigene Stufe vor der des Hofs · "+string.Join(", ",own.Body.Jobs.Select(w3.StaffJobTitle)));
        Check(ValleyStore.Encode(Reload(w3)).SequenceEqual(ValleyStore.Encode(w3)),"Neuladen mit eigener Stufe");
        Accept(w3.SetPersonRank("tomke","water",0));
        Check(own.Ranks==null&&w3.AreaRank(own,"water")==Valley.NormalRank&&!w3.SetPersonRank("tomke","water",0).Ok,"Wieder wie der Hof");
        var mixed=Reload(w3);mixed.Employee("tomke")!.Ranks=new(){["water"]=9};
        try{ValleyStore.Encode(mixed);Check(false,"Ungültige eigene Stufe angenommen");}catch(InvalidDataException){}
        var damaged=Reload(v);damaged.S.Staff!.Ranks=new(){["care"]=7};
        try{ValleyStore.Encode(damaged);Check(false,"Ungültige Stufe angenommen");}catch(InvalidDataException){}
        damaged=Reload(v);damaged.S.Staff!.Pins=new(){["dig 3"]=1};
        try{ValleyStore.Encode(damaged);Check(false,"Ungültige Vorziehung angenommen");}catch(InvalidDataException){}
        Console.WriteLine("OK PERSONAL Vorrang · Jäten auf Sehr hoch vor dem Gießen, ein Beet Sofort vor allem, begonnene Arbeit läuft zu Ende, "+
            "erledigt endet die Vorziehung · Gießen auf Freie Kapazität steigt nach drei Stunden im Dienst auf Niedrig und höchstens bis Normal, auch nach dem Laden · "+
            "eigene Stufe Sofort für Gießen geht bei Tomke der Stufe des Hofs vor, wieder wie der Hof auf Wunsch · ungültige Stufen abgelehnt");
    }

    public static void Run(){
        FirstShift();
        HarvestRun();
        ShiftChange();
        Contracts();
        Training();
        Handover();
        TwoWeeks();
        SeedBeds();
        Guidance();
        StableRound();
        StableWeek();
        StableRules();
        Sowing();
        Foreman();
        MiraDays();
        StandIn();
        Ranks();
        Urge();
    }
}
