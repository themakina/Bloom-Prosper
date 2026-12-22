using static Tal.FarmFixtures;  // ↳ Verwendet die gemeinsamen Hofproben für Spielstände.
using Bloom;  // ↳ Importiert Bloom
using Tal;  // ↳ Importiert Tal

static class FinanceTests  // ↳ Definiert die Klasse FinanceTests
{  // ↳ Beginn von FinanceTests
    static void Check(bool ok,string text){if(!ok)throw new Exception("Hofkasse · "+text);}  // ↳ Definiert die Aktion Check
    static void Good(Result r)=>Check(r.Ok,r.Message);  // ↳ Good liefert Check(r.Ok,r.Message)
    static void Reject(Valley v){  // ↳ Definiert die Aktion Reject
        try{ValleyStore.Encode(v);Check(false,"Manipulierte Finanzierung angenommen");}  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
        catch(InvalidDataException){}  // ↳ Behandelt InvalidDataException
    }  // ↳ Ende von Reject
    static void Until(Valley v,int day){  // ↳ Definiert die Aktion Until
        while(v.F.Day<day)Good(v.Finish());  // ↳ Wiederholt den Block, solange v.F.Day<day
    }  // ↳ Ende von Until
    static Valley Loan(bool aid=true,bool insolvency=false,bool closure=false){  // ↳ Definiert Loan mit Rückgabetyp Valley
        var v=Valley.Create(263);  // ↳ Initialisiert v mit Valley.Create(263)
        Good(v.SetMoneyRules(new(CreditRisk.Normal,aid,insolvency,closure)));  // ↳ Ruft Good auf
        Check(v.CreditLimit()==25,"Startlimit");  // ↳ Prüft „Startlimit“
        var quote=v.FinancePlan(CreditAction.Borrow,25,2);  // ↳ Initialisiert quote mit v.FinancePlan(CreditAction.Borrow,25,2)
        Good(v.AcceptFinance(quote));  // ↳ Ruft Good mit v.AcceptFinance(quote) auf
        Check(!v.AcceptFinance(quote).Ok&&!v.SetMoneyRules(new()).Ok,"Doppelabruf oder Regelwechsel");  // ↳ Prüft „Doppelabruf oder Regelwechsel“
        return v;  // ↳ Liefert v
    }  // ↳ Ende von Loan
    static Site[] Lamps(Valley v,int count=4){  // ↳ Definiert Lamps mit Rückgabetyp Site[]
        for(int i=0;i<count;i++)Good(v.Build("lamp",new(i+2,4)));  // ↳ Wiederholt den Schritt, solange i<count
        return v.S.Sites.Where(b=>b.Kind=="lamp").ToArray();  // ↳ Liefert ein Array aus v.S.Sites.Where(b=>b.Kind=="lamp")
    }  // ↳ Ende von Lamps
    static void Terms(){  // ↳ Definiert die Aktion Terms
        int n=0;  // ↳ Initialisiert n mit 0
        foreach(int weeks in new[]{2,4,8})  // ↳ Verarbeitet jedes weeks aus new[]{2,4,8}
        foreach(int bp in new[]{50,100,200})  // ↳ Verarbeitet jedes bp aus new[]{50,100,200}
        for(int cents=500;cents<=20000;cents+=7){  // ↳ Wiederholt den Schritt, solange cents<=20000
            var loan=new FarmLoan(1,8,cents/100m,cents/100m,weeks,bp/10000m);  // ↳ Initialisiert loan mit ein neues Objekt vom Typ FarmLoan
            int open=cents,k=weeks;  // ↳ Legt open, k vom Typ int an
            foreach(var due in loan.Schedule()){  // ↳ Verarbeitet jedes due aus loan.Schedule()
                int payment=(2*open+k)/(2*k),interest=(open*bp+5000)/10000;  // ↳ Legt payment, interest vom Typ int an
                Check(due.Day==8+(weeks-k)*7&&due.Principal*100==payment&&due.Interest*100==interest,"Centvergleich");  // ↳ Prüft „Centvergleich“
                open-=payment;k--;  // ↳ Zieht payment von open ab
            }  // ↳ Ende von Schleife über loan.Schedule()
            Check(k==0&&open==0,"Schlussrate");n++;  // ↳ Prüft „Schlussrate“
        }  // ↳ Ende von Zählschleife
        Console.WriteLine($"OK Raten · {n} Tilgungspläne gegen unabhängige Centrechnung · drei Laufzeiten × drei Zinssätze");  // ↳ Gibt $"OK Raten · {n} Tilgungspläne… aus
    }  // ↳ Ende von Terms
    static void Risk(){  // ↳ Definiert die Aktion Risk
        var v=Loan(false);  // ↳ Initialisiert v mit Loan(false)
        var assets=Lamps(v);  // ↳ Initialisiert assets mit Lamps(v)
        Check(v.F.Money==1&&!v.FinancePlan(CreditAction.Defer).Ok&&!v.FinancePlan(CreditAction.Extend).Ok,"keine Hilfe");  // ↳ Prüft „keine Hilfe“
        Until(v,6);Check(v.CreditWarning()!=null&&v.FarmAdvice().Menu=="finance","Vorwarnung");  // ↳ Ruft Until auf
        Until(v,9);  // ↳ Ruft Until auf
        Check(v.F.Money==1&&v.Bank.Loan?.Due==8&&v.Bank.Cases==0,"kein erzwungener Dispo");  // ↳ Prüft „kein erzwungener Dispo“
        Until(v,120);v=Reload(v);  // ↳ Ruft Until auf
        Check(v.Bank.Cases==0&&v.Bank.Loan!.Balance==25.25m&&v.F.Money==1,"endlose Sandbox und rollierendes Buch");  // ↳ Prüft „endlose Sandbox und rollierendes Buch“
        v=Loan(true,true,true);  // ↳ Setzt v auf Loan(true,true,true)
        assets=Lamps(v);  // ↳ Setzt assets auf Lamps(v)
        Until(v,14);  // ↳ Ruft Until auf
        Check(v.CreditWarning()?.Contains("Tag 15 die Sanierung")==true,"Konkrete Warnung vor Ende der Schonfrist");  // ↳ Prüft „Konkrete Warnung vor Ende der Schonfrist“
        Until(v,15);v=Reload(v);Check(v.Bank.Cases==0,"Schonfrist");  // ↳ Ruft Until auf
        Until(v,16);v=Reload(v);  // ↳ Ruft Until auf
        Check(v.Bank.Loan is {Crisis:15,Carry:.25m,Principal:25}&&v.Bank.Cases==1,"Sanierung erst nach einer Woche");  // ↳ Prüft „Sanierung erst nach einer Woche“
        Check(!v.FinancePlan(CreditAction.Defer).Ok&&!v.FinancePlan(CreditAction.Borrow,5,4).Ok,"keine Flucht aus Vertrag");  // ↳ Prüft „keine Flucht aus Vertrag“
        var offer=v.Buyback(assets[0].Id);  // ↳ Initialisiert offer mit v.Buyback(assets[0].Id)
        Check(offer.Ok&&offer.Price==8.40m&&v.F.Money==1,"Restwert");  // ↳ Prüft „Restwert“
        var fake=offer with{Price=14};  // ↳ Initialisiert fake mit eine Kopie von offer mit angepassten Werten
        Check(!v.SellParts(fake).Ok&&!v.Buyback(v.Home.Id).Ok,"falscher Rückkauf und Unterkunft gesperrt");  // ↳ Prüft „falscher Rückkauf und Unterkunft gesperrt“
        var before=v.Buyers.Sum(b=>b.Wallet);  // ↳ Initialisiert before mit die Summe für v.Buyers
        Good(v.SellParts(offer));  // ↳ Ruft Good mit v.SellParts(offer) auf
        Check(!v.SellParts(offer).Ok&&v.By(offer.Site)==null&&v.Buyers.Sum(b=>b.Wallet)==before-8.40m,"Gegenkonto, Abbau und Wiederholung");  // ↳ Prüft „Gegenkonto, Abbau und Wiederholung“
        v=Reload(v);Until(v,17);v=Reload(v);  // ↳ Setzt v auf Reload(v)
        Check(v.F.Money==8.70m&&v.Bank.Loan!.Principal==24.55m&&v.Bank.Interest==.25m,"Sockel, zuerst Zins");  // ↳ Prüft „Sockel, zuerst Zins“
        foreach(var b in assets.Skip(1))Good(v.SellParts(v.Buyback(b.Id)));  // ↳ Verarbeitet jedes b aus assets.Skip(1)
        Good(v.AcceptFinance(v.FinancePlan(CreditAction.Settle)));  // ↳ Ruft Good auf
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        Check(v.F.Money==9.35m&&v.Bank.Funds==200.25m&&v.Bank.Loan==null&&v.Bank.NextApplication==45,"Neuanfang im selben Hof");  // ↳ Prüft „Neuanfang im selben Hof“
        Until(v,44);  // ↳ Ruft Until auf
        Check(!v.FinancePlan(CreditAction.Borrow,5,2).Ok,"Sperrfrist");  // ↳ Prüft „Sperrfrist“
        Until(v,45);Check(v.CreditLimit()==25&&v.FinancePlan(CreditAction.Borrow,5,2).Ok,"erneut kreditfähig ohne Erlös aus Restwert");  // ↳ Ruft Until auf
        Console.WriteLine("OK Sanierung · Schonfrist, 120 Tage ohne Verfahren, Zinsstopp, 8,00 € geschützt, vier begrenzte Rückkäufe, 9,35 € übrig und neuer Antrag");  // ↳ Gibt "OK Sanierung · Schonfrist, 120… aus
    }  // ↳ Ende von Risk
    public static void Run(){  // ↳ Definiert die Aktion Run
        Terms();  // ↳ Ruft Terms auf
        var v=Valley.Create(263);  // ↳ Initialisiert v mit Valley.Create(263)
        Check(!v.FinancePlan(CreditAction.Borrow,5,4).Ok&&v.Bank.Rules.Risk==CreditRisk.Off,"Handstart");  // ↳ Prüft „Handstart“
        Good(v.SetMoneyRules(new(CreditRisk.Normal)));  // ↳ Ruft Good auf
        byte[] before=ValleyStore.Encode(v);  // ↳ Initialisiert before mit ValleyStore.Encode(v)
        foreach(var invalid in new[]{-1m,0,4.99m,5.001m,25.01m,decimal.MaxValue})  // ↳ Verarbeitet jedes invalid aus new[]{-1m,0,4.99m,5.001m,25.01m,decimal…
            Check(!v.FinancePlan(CreditAction.Borrow,invalid,2).Ok,"Grenze");  // ↳ Prüft „Grenze“
        var offer=v.FinancePlan(CreditAction.Borrow,20,2);  // ↳ Initialisiert offer mit v.FinancePlan(CreditAction.Borrow,20,2)
        Check(!v.FinancePlan(CreditAction.Borrow,20,3).Ok&&offer.AfterCash==52&&offer.FutureInterest==.30m,"Prognose");  // ↳ Prüft „Prognose“
        Check(!v.AcceptFinance(offer with{Principal=25}).Ok&&ValleyStore.Encode(v).SequenceEqual(before),"Angebot ungebucht");  // ↳ Prüft „Angebot ungebucht“
        Lamps(v,1);Check(!v.AcceptFinance(offer).Ok&&v.Bank.Drawn==0,"überholtes Angebot");  // ↳ Ruft Lamps auf
        v=Reload(Loan());  // ↳ Setzt v auf Reload(Loan())
        Check(v.F.Money==57&&v.F.Log.Gain==0&&v.F.Log.Funding==25&&v.Bank.Funds==175,"Fremdkapital kein Gewinn");  // ↳ Prüft „Fremdkapital kein Gewinn“
        Until(v,9);v=Reload(v);  // ↳ Ruft Until auf
        Check(v.F.Money==44.25m&&v.F.Reports[^1].Profit==-.25m&&v.Bank.Loan?.Due==15,"erste Rate");  // ↳ Prüft „erste Rate“
        Until(v,16);v=Reload(v);  // ↳ Ruft Until auf
        var r=v.Review(28);  // ↳ Initialisiert r mit v.Review(28)
        Check(v.F.Money==31.62m&&v.F.Money+v.Bank.Funds==232&&r.Cost==.38m&&r.Opening==32&&r.Change==-.38m&&r.Closing==31.62m,"Schluss, Zins und Gegenbuchung");  // ↳ Prüft „Schluss, Zins und Gegenbuchung“
        v=Loan();  // ↳ Setzt v auf Loan()
        var delay=v.FinancePlan(CreditAction.Defer);Good(v.AcceptFinance(delay));  // ↳ Initialisiert delay mit v.FinancePlan(CreditAction.Defer)
        Check(!v.FinancePlan(CreditAction.Defer).Ok&&v.Bank.Loan is {Due:15,Carry:.25m},"Stundung");  // ↳ Prüft „Stundung“
        Good(v.AcceptFinance(v.FinancePlan(CreditAction.Extend)));  // ↳ Ruft Good auf
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        Check(!v.FinancePlan(CreditAction.Extend).Ok&&v.Bank.Loan!.Next.Total==6.75m,"Umschuldung");  // ↳ Prüft „Umschuldung“
        Until(v,16);v=Reload(v);  // ↳ Ruft Until auf
        Check(v.F.Money==50.25m&&v.Bank.Loan is {Carry:0,Principal:18.75m},"gestundete Zinsen einmal");  // ↳ Prüft „gestundete Zinsen einmal“
        v.S.Finance=v.Bank with{Repaid=0};Reject(v);  // ↳ Setzt v.S.Finance auf eine Kopie von v.Bank mit angepassten Werten
        v=Loan();v.F.Log.Borrowed=24.99m;Reject(v);  // ↳ Setzt v auf Loan()
        v=Loan();v.S.Finance=v.Bank with{Loan=v.Bank.Loan! with{Rate=0}};Reject(v);  // ↳ Setzt v auf Loan()
        v=Loan();v.S.Finance=v.Bank with{Rules=new((CreditRisk)7)};Reject(v);  // ↳ Setzt v auf Loan()
        v=Loan();v.S.Finance=v.Bank with{Loan=v.Bank.Loan! with{Due=15}};Reject(v);  // ↳ Setzt v auf Loan()
        v=Loan();v.S.Finance=v.Bank with{Loan=v.Bank.Loan! with{Deferred=true,Carry=.25m}};Reject(v);  // ↳ Setzt v auf Loan()
        Console.WriteLine("OK Hofkasse · Regelbindung, Grenzen, veralteter Antrag, Zins statt Kreditumsatz, Stundung, Verlängerung und manipulierte Buchungen");  // ↳ Gibt "OK Hofkasse · Regelbindung,… aus
        Risk();  // ↳ Ruft Risk auf
        Closure();  // ↳ Ruft Closure auf
    }  // ↳ Ende von Run
    // Optional closure: only with the recovery procedure, never before four weeks of recovery,
    // and every payment keeps the farm alive for another week.
    static void Closure(){  // ↳ Definiert die Aktion Closure
        Check(!Valley.Create(263).SetMoneyRules(new(CreditRisk.Normal,true,false,true)).Ok,"Aufgabe ohne Verfahren");  // ↳ Prüft „Aufgabe ohne Verfahren“
        var keep=Loan(true,true);Lamps(keep);  // ↳ Initialisiert keep mit Loan(true,true)
        Until(keep,60);  // ↳ Ruft Until auf
        Check(keep.Bank.Loan is {Crisis:15}&&!keep.FarmClosed&&keep.ClosingDay()==0,"ohne Regel bleibt der Hof");  // ↳ Prüft „ohne Regel bleibt der Hof“
        var v=Loan(true,true,true);  // ↳ Initialisiert v mit Loan(true,true,true)
        var lamps=Lamps(v);  // ↳ Initialisiert lamps mit Lamps(v)
        Until(v,16);  // ↳ Ruft Until auf
        Check(v.Bank.Loan is {Crisis:15}&&v.ClosingDay()==43&&v.CreditWarning(true)?.Contains("Abend von Tag 43")==true,"Frist ab Sanierung");  // ↳ Prüft „Frist ab Sanierung“
        Check(v.Restructuring()==null&&v.FinalStatement()==null,"Kein vorzeitiges Ende im ersten Sanierungsmonat");  // ↳ Die Freiwilligkeit bleibt wirksam.
        Until(v,36);Check(v.Restructuring()==null,"Noch acht Abende");  // ↳ Die Eingriffsfrist beginnt am folgenden Tag.
        Until(v,37);Check(v.Restructuring() is {Deadline:43,Payment:0,Shortfall:>0}&&keep.Restructuring()==null,"Nur die vereinbarte letzte Woche");  // ↳ Die andere Betriebsregel bleibt unverändert.
        var cent=Reload(v);cent.F.Money=Financing.ProtectedCash+.01m;  // ↳ Der kleinste Überschuss ergibt einen vollen Cent Rate.
        Check(cent.Restructuring() is {Payment:.01m,Shortfall:0,NewDeadline:44},"Rundung an der Rücklage");  // ↳ Derselbe Abend wie in der Ausführung.
        Good(cent.Finish());Check(cent.ClosingDay()==44&&cent.F.Money==Financing.ProtectedCash,"Rücklage und neuer Termin nach Einzug");  // ↳ Kein vorweggenommener oder doppelter Abzug.
        Until(v,40);  // ↳ Ruft Until auf
        var offer=v.Buyback(lamps[0].Id);var draft=ValleyStore.Encode(v);  // ↳ Genau ein überflüssiger Aufbau für einen kaufbereiten Haushalt.
        var stage=v.Restructuring(offer);  // ↳ Der tatsächliche Preis wird erst bei Freigabe wirksam.
        Check(stage is {Deadline:43,NewDeadline:47,Payment:>0,Shortfall:0}&&v.Restructuring(offer with{Price=offer.Price+1})==null&&draft.SequenceEqual(ValleyStore.Encode(v)),"Vorschau, veraltetes Angebot und Tagesgrenze");  // ↳ Keine verschwundene Lampe im Entwurf.
        Good(v.SellParts(offer));  // ↳ Ausschließlich der normale Bauteilverkauf löst die Zahlung aus.
        Check(v.Restructuring()==stage&&v.Restructuring(offer)==null,"Abendvorschau nach Verkauf und keine zweite Einnahme");  // ↳ Ruft Good auf
        int last=0;bool warned=false;decimal paid=v.Bank.Repaid+v.Bank.Interest;  // ↳ Initialisiert last mit 0
        while(!v.FarmClosed&&v.F.Day<90){  // ↳ Wiederholt den Block, solange !v.FarmClosed&&v.F.Day<90
            int day=v.F.Day;  // ↳ Initialisiert day mit v.F.Day
            if(v.ClosingDay()==day)warned=v.CreditWarning()?.Contains($"Abend von Tag {day} endet der Hof")==true;  // ↳ Setzt warned auf v.CreditWarning()?.Contains($"Abend von…, falls v.ClosingDay()==day
            Good(v.Finish());  // ↳ Ruft Good mit v.Finish() auf
            if(v.Bank.Repaid+v.Bank.Interest>paid){last=day;paid=v.Bank.Repaid+v.Bank.Interest;}  // ↳ Führt den Zweig aus, wenn v.Bank.Repaid+v.Bank.Interest>paid
            if(day%4==0)v=Reload(v);  // ↳ Setzt v auf Reload(v), falls day%4==0
        }  // ↳ Ende von while-Schleife
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        Check(v.FarmClosed&&last>40&&v.Bank.Closed==last+Financing.Silence&&warned,"Ende eine Woche nach der letzten Rate");  // ↳ Prüft „Ende eine Woche nach der letzten Rate“
        var frozen=ValleyStore.Encode(v);var final=v.FinalStatement()!;var actual=v.F.Reports.Single(r=>r.Day==v.Bank.Closed);  // ↳ Nur der abgeschlossene Tag ist maßgeblich.
        Check(final.Day==last+7&&final.Since==15&&final.Cash==actual.Money&&final.Revenue==actual.Plus&&final.Expense==actual.Minus,"Abschlusswerte aus dem Tagesbericht");  // ↳ Keine Werte des ungespielten Folgetags.
        Check(final.History.Count>0&&final.History.All(l=>l.Day<=final.Day)&&final.Balance.Debt+final.Interest==v.Bank.Loan!.Balance&&  // ↳ Zinsen gehören nicht doppelt in die Bilanz.
            final.Balance.Total-final.Balance.Debt==final.Balance.Equity&&frozen.SequenceEqual(ValleyStore.Encode(v)),"Belegte Chronik und Bilanz ohne Wirkung");  // ↳ Lesen darf den Hof nicht verändern.
        Console.WriteLine("OK SCHLUSSBILANZ · sieben Abende, Mindestzahlung, Rücknahme, neue Frist, Chronik und Bericht zum Aufgabetag nach Laden");  // ↳ Die Meldung folgt erst auf den gesamten Ablauf.
        int closed=v.F.Day;double minutes=v.F.Minutes;v.Advance(600);  // ↳ Initialisiert closed mit v.F.Day
        Check(!v.Finish().Ok&&v.F.Day==closed&&v.F.Minutes==minutes&&v.ClosingDay()==0&&  // ↳ Prüft „Stillstand nach der Aufgabe“
            v.CreditWarning()?.StartsWith($"Betriebsaufgabe an Tag {v.Bank.Closed}")==true,"Stillstand nach der Aufgabe");  // ↳ Verknüpft die Teilausdrücke mit ==
        var forged=Reload(v);forged.S.Finance=forged.Bank with{Rules=forged.Bank.Rules with{Closure=false}};Reject(forged);  // ↳ Initialisiert forged mit Reload(v)
        forged=Reload(v);forged.S.Finance=forged.Bank with{Closed=42};Reject(forged);  // ↳ Setzt forged auf Reload(v)
        Console.WriteLine($"OK BETRIEBSAUFGABE · nur mit Verfahren, Frist 28 Tage ab Sanierung, letzte Rate an Tag {last}, Aufgabe an Tag {v.Bank.Closed}, Stillstand, Speichern und Laden, ohne Regel 60 Tage erhalten");  // ↳ Gibt $"OK BETRIEBSAUFGABE · nur mit… aus
    }  // ↳ Ende von Closure
}  // ↳ Ende von FinanceTests
