using Bloom;
using Tal;

static class FinanceTests
{
    static void Check(bool ok,string text){if(!ok)throw new Exception("Hofkasse · "+text);}
    static void Good(Result r)=>Check(r.Ok,r.Message);
    static Valley Reload(Valley v)=>ValleyStore.Decode(ValleyStore.Encode(v));
    static void Reject(Valley v){
        try{ValleyStore.Encode(v);Check(false,"Manipulierte Finanzierung angenommen");}
        catch(InvalidDataException){}
    }
    static void Until(Valley v,int day){
        while(v.F.Day<day)Good(v.Finish());
    }
    static Valley Loan(bool aid=true,bool insolvency=false,bool closure=false){
        var v=Valley.Create(263);
        Good(v.SetMoneyRules(new(CreditRisk.Normal,aid,insolvency,closure)));
        Check(v.CreditLimit()==25,"Startlimit");
        var quote=v.FinancePlan(CreditAction.Borrow,25,2);
        Good(v.AcceptFinance(quote));
        Check(!v.AcceptFinance(quote).Ok&&!v.SetMoneyRules(new()).Ok,"Doppelabruf oder Regelwechsel");
        return v;
    }
    static Site[] Lamps(Valley v,int count=4){
        for(int i=0;i<count;i++)Good(v.Build("lamp",new(i+2,4)));
        return v.S.Sites.Where(b=>b.Kind=="lamp").ToArray();
    }
    static void Terms(){
        int n=0;
        foreach(int weeks in new[]{2,4,8})
        foreach(int bp in new[]{50,100,200})
        for(int cents=500;cents<=20000;cents+=7){
            var loan=new FarmLoan(1,8,cents/100m,cents/100m,weeks,bp/10000m);
            int open=cents,k=weeks;
            foreach(var due in loan.Schedule()){
                int payment=(2*open+k)/(2*k),interest=(open*bp+5000)/10000;
                Check(due.Day==8+(weeks-k)*7&&due.Principal*100==payment&&due.Interest*100==interest,"Centvergleich");
                open-=payment;k--;
            }
            Check(k==0&&open==0,"Schlussrate");n++;
        }
        Console.WriteLine($"OK Raten · {n} Tilgungspläne gegen unabhängige Centrechnung · drei Laufzeiten × drei Zinssätze");
    }
    static void Risk(){
        var v=Loan(false);
        var assets=Lamps(v);
        Check(v.F.Money==1&&!v.FinancePlan(CreditAction.Defer).Ok&&!v.FinancePlan(CreditAction.Extend).Ok,"keine Hilfe");
        Until(v,6);Check(v.CreditWarning()!=null&&v.FarmAdvice().Menu=="finance","Vorwarnung");
        Until(v,9);
        Check(v.F.Money==1&&v.Bank.Loan?.Due==8&&v.Bank.Cases==0,"kein erzwungener Dispo");
        Until(v,120);v=Reload(v);
        Check(v.Bank.Cases==0&&v.Bank.Loan!.Balance==25.25m&&v.F.Money==1,"endlose Sandbox und rollierendes Buch");
        v=Loan(true,true,true);
        assets=Lamps(v);
        Until(v,14);
        Check(v.CreditWarning()?.Contains("Tag 15 die Sanierung")==true,"Konkrete Warnung vor Ende der Schonfrist");
        Until(v,15);v=Reload(v);Check(v.Bank.Cases==0,"Schonfrist");
        Until(v,16);v=Reload(v);
        Check(v.Bank.Loan is {Crisis:15,Carry:.25m,Principal:25}&&v.Bank.Cases==1,"Sanierung erst nach einer Woche");
        Check(!v.FinancePlan(CreditAction.Defer).Ok&&!v.FinancePlan(CreditAction.Borrow,5,4).Ok,"keine Flucht aus Vertrag");
        var offer=v.Buyback(assets[0].Id);
        Check(offer.Ok&&offer.Price==8.40m&&v.F.Money==1,"Restwert");
        var fake=offer with{Price=14};
        Check(!v.SellParts(fake).Ok&&!v.Buyback(v.Home.Id).Ok,"falscher Rückkauf und Unterkunft gesperrt");
        var before=v.Buyers.Sum(b=>b.Wallet);
        Good(v.SellParts(offer));
        Check(!v.SellParts(offer).Ok&&v.By(offer.Site)==null&&v.Buyers.Sum(b=>b.Wallet)==before-8.40m,"Gegenkonto, Abbau und Wiederholung");
        v=Reload(v);Until(v,17);v=Reload(v);
        Check(v.F.Money==8.70m&&v.Bank.Loan!.Principal==24.55m&&v.Bank.Interest==.25m,"Sockel, zuerst Zins");
        foreach(var b in assets.Skip(1))Good(v.SellParts(v.Buyback(b.Id)));
        Good(v.AcceptFinance(v.FinancePlan(CreditAction.Settle)));
        v=Reload(v);
        Check(v.F.Money==9.35m&&v.Bank.Funds==200.25m&&v.Bank.Loan==null&&v.Bank.NextApplication==45,"Neuanfang im selben Hof");
        Until(v,44);
        Check(!v.FinancePlan(CreditAction.Borrow,5,2).Ok,"Sperrfrist");
        Until(v,45);Check(v.CreditLimit()==25&&v.FinancePlan(CreditAction.Borrow,5,2).Ok,"erneut kreditfähig ohne Erlös aus Restwert");
        Console.WriteLine("OK Sanierung · Schonfrist, 120 Tage ohne Verfahren, Zinsstopp, 8,00 € geschützt, vier begrenzte Rückkäufe, 9,35 € übrig und neuer Antrag");
    }
    public static void Run(){
        Terms();
        var v=Valley.Create(263);
        Check(!v.FinancePlan(CreditAction.Borrow,5,4).Ok&&v.Bank.Rules.Risk==CreditRisk.Off,"Handstart");
        Good(v.SetMoneyRules(new(CreditRisk.Normal)));
        byte[] before=ValleyStore.Encode(v);
        foreach(var invalid in new[]{-1m,0,4.99m,5.001m,25.01m,decimal.MaxValue})
            Check(!v.FinancePlan(CreditAction.Borrow,invalid,2).Ok,"Grenze");
        var offer=v.FinancePlan(CreditAction.Borrow,20,2);
        Check(!v.FinancePlan(CreditAction.Borrow,20,3).Ok&&offer.AfterCash==52&&offer.FutureInterest==.30m,"Prognose");
        Check(!v.AcceptFinance(offer with{Principal=25}).Ok&&ValleyStore.Encode(v).SequenceEqual(before),"Angebot ungebucht");
        Lamps(v,1);Check(!v.AcceptFinance(offer).Ok&&v.Bank.Drawn==0,"überholtes Angebot");
        v=Reload(Loan());
        Check(v.F.Money==57&&v.F.Log.Gain==0&&v.F.Log.Funding==25&&v.Bank.Funds==175,"Fremdkapital kein Gewinn");
        Until(v,9);v=Reload(v);
        Check(v.F.Money==44.25m&&v.F.Reports[^1].Profit==-.25m&&v.Bank.Loan?.Due==15,"erste Rate");
        Until(v,16);v=Reload(v);
        var r=v.Review(28);
        Check(v.F.Money==31.62m&&v.F.Money+v.Bank.Funds==232&&r.Cost==.38m&&r.Opening==32&&r.Change==-.38m&&r.Closing==31.62m,"Schluss, Zins und Gegenbuchung");
        v=Loan();
        var delay=v.FinancePlan(CreditAction.Defer);Good(v.AcceptFinance(delay));
        Check(!v.FinancePlan(CreditAction.Defer).Ok&&v.Bank.Loan is {Due:15,Carry:.25m},"Stundung");
        Good(v.AcceptFinance(v.FinancePlan(CreditAction.Extend)));
        v=Reload(v);
        Check(!v.FinancePlan(CreditAction.Extend).Ok&&v.Bank.Loan!.Next.Total==6.75m,"Umschuldung");
        Until(v,16);v=Reload(v);
        Check(v.F.Money==50.25m&&v.Bank.Loan is {Carry:0,Principal:18.75m},"gestundete Zinsen einmal");
        v.S.Finance=v.Bank with{Repaid=0};Reject(v);
        v=Loan();v.F.Log.Borrowed=24.99m;Reject(v);
        v=Loan();v.S.Finance=v.Bank with{Loan=v.Bank.Loan! with{Rate=0}};Reject(v);
        v=Loan();v.S.Finance=v.Bank with{Rules=new((CreditRisk)7)};Reject(v);
        v=Loan();v.S.Finance=v.Bank with{Loan=v.Bank.Loan! with{Due=15}};Reject(v);
        v=Loan();v.S.Finance=v.Bank with{Loan=v.Bank.Loan! with{Deferred=true,Carry=.25m}};Reject(v);
        Console.WriteLine("OK Hofkasse · Regelbindung, Grenzen, veralteter Antrag, Zins statt Kreditumsatz, Stundung, Verlängerung und manipulierte Buchungen");
        Risk();
        Closure();
    }
    // Optional closure: only with the recovery procedure, never before four weeks of recovery,
    // and every payment keeps the farm alive for another week.
    static void Closure(){
        Check(!Valley.Create(263).SetMoneyRules(new(CreditRisk.Normal,true,false,true)).Ok,"Aufgabe ohne Verfahren");
        var keep=Loan(true,true);Lamps(keep);
        Until(keep,60);
        Check(keep.Bank.Loan is {Crisis:15}&&!keep.FarmClosed&&keep.ClosingDay()==0,"ohne Regel bleibt der Hof");
        var v=Loan(true,true,true);
        var lamps=Lamps(v);
        Until(v,16);
        Check(v.Bank.Loan is {Crisis:15}&&v.ClosingDay()==43&&v.CreditWarning(true)?.Contains("Abend von Tag 43")==true,"Frist ab Sanierung");
        Until(v,40);
        Good(v.SellParts(v.Buyback(lamps[0].Id)));
        int last=0;bool warned=false;decimal paid=v.Bank.Repaid+v.Bank.Interest;
        while(!v.FarmClosed&&v.F.Day<90){
            int day=v.F.Day;
            if(v.ClosingDay()==day)warned=v.CreditWarning()?.Contains($"Abend von Tag {day} endet der Hof")==true;
            Good(v.Finish());
            if(v.Bank.Repaid+v.Bank.Interest>paid){last=day;paid=v.Bank.Repaid+v.Bank.Interest;}
            if(day%4==0)v=Reload(v);
        }
        v=Reload(v);
        Check(v.FarmClosed&&last>40&&v.Bank.Closed==last+Financing.Silence&&warned,"Ende eine Woche nach der letzten Rate");
        int closed=v.F.Day;double minutes=v.F.Minutes;v.Advance(600);
        Check(!v.Finish().Ok&&v.F.Day==closed&&v.F.Minutes==minutes&&v.ClosingDay()==0&&
            v.CreditWarning()?.StartsWith($"Betriebsaufgabe an Tag {v.Bank.Closed}")==true,"Stillstand nach der Aufgabe");
        var forged=Reload(v);forged.S.Finance=forged.Bank with{Rules=forged.Bank.Rules with{Closure=false}};Reject(forged);
        forged=Reload(v);forged.S.Finance=forged.Bank with{Closed=42};Reject(forged);
        Console.WriteLine($"OK BETRIEBSAUFGABE · nur mit Verfahren, Frist 28 Tage ab Sanierung, letzte Rate an Tag {last}, Aufgabe an Tag {v.Bank.Closed}, Stillstand, Speichern und Laden, ohne Regel 60 Tage erhalten");
    }
}
