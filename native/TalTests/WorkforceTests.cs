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
        for(int i=0;i<beds;i++)Accept(v.Order("hoe",new(2*i,0)));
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
    public static void Run(){
        FirstShift();
    }
}
