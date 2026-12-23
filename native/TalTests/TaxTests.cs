using static Tal.FarmFixtures;  // ↳ Verwendet die gemeinsamen Hofproben für Spielstände.
using Bloom;  // ↳ Nutzt Euro und Ergebnisse des Kerns.
namespace Tal;  // ↳ Ordnet die Probe dem Tal zu.

// BP-071.10 · Steuern auf den Hofgewinn. Tarifwerte nach § 32a EStG 2026 und Prüfung fremder Tarife, die Rechnung des
// Bescheids mit Freibetrag, Verlustvortrag und Schätzung, der Jahreslauf auf einem Hof über drei Steuerjahre mit
// Erklärung, Bescheid, Nachzahlung, Vorauszahlungen, Säumnis- und Verspätungszuschlag, Erstattung und angekündigtem
// Tarif, manipulierte Spielstände und ein gespielter Hof über zwei Jahre, dessen Steuerjahr Tag für Tag aus Tagesbuch
// und Betriebsrechnung nachgerechnet wird. Alles läuft über die gewöhnlichen Befehle des Kerns.
public static class TaxTests  // ↳ Bündelt die Kernproben der Steuern.
{  // ↳ Beginn von TaxTests
    static void Check(bool ok,string detail){if(!ok)throw new InvalidOperationException("Steuern · "+detail);}  // ↳ Bricht mit der Kennung dieser Probe ab.
    static void Good(Result r)=>Check(r.Ok,r.Message);  // ↳ Verlangt eine erfolgreiche Aktion.
    static void Refused(Result r,string start,string what)=>Check(!r.Ok&&r.Message.StartsWith(start,StringComparison.Ordinal),what+" · "+r.Message);  // ↳ Verlangt eine Ablehnung mit dem erwarteten Grund.
    static void Reject(Valley v,string what){  // ↳ Ein manipulierter Spielstand darf nicht gespeichert werden.
        try{ValleyStore.Encode(v);Check(false,"Manipulation angenommen · "+what);}  // ↳ Das Speichern muss scheitern.
        catch(InvalidDataException){}  // ↳ Die Spielstandprüfung lehnt ab.
    }  // ↳ Ende von Reject
    static void Until(Valley v,int day){while(v.F.Day<day)Good(v.Finish());}  // ↳ Beendet Tage bis zum gewünschten Tag.
    // Lässt den Tag bis Mitternacht laufen wie die Ruhe im Spiel: Schichten am Abend beginnen und buchen ihren Lohn, bevor
    // der Tageswechsel Rate und Steuern abrechnet. Finish schließt den Tag dagegen sofort, eine spätere Schicht entfällt.
    static void Dusk(Valley v){int day=v.F.Day;for(int i=0;i<48&&v.F.Day==day;i++)v.Advance(60/Valley.ClockRate);Check(v.F.Day==day+1,"Mitternacht nicht erreicht");}  // ↳ In Schritten von 60 Spielminuten.
    static void Work(Valley v,Result r){  // ↳ Nimmt einen Auftrag an und spielt ihn mit Heimweg zu Ende.
        Good(r);for(int i=0;i<9000&&(v.Busy||v.Player.Next!=null||v.Helper.Next!=null);i++)v.Advance(1/Valley.ClockRate);  // ↳ Höchstens 9.000 Spielminuten in Schritten von einer Minute.
        Check(!v.Busy&&v.Player.Next==null&&v.Helper.Next==null,"Arbeit hängt · "+v.Message);  // ↳ Der Auftrag ist erledigt.
    }  // ↳ Ende von Work
    static Valley Reload(Valley v)=>CheckedReload(v,Check);  // ↳ Vergleicht die Speicherbytes nach dem Laden.
    // Summe eines Kontos über alle aufbewahrten Tagesbücher und das heutige.
    static decimal Booked(Valley v,string account,bool income)=>  // ↳ Einnahmen oder Ausgaben eines Kontos.
        v.F.Reports.Select(r=>r.Log).Append(v.F.Log).Sum(log=>(income?log.Income:log.Expense).GetValueOrDefault(account));  // ↳ Alle Tage zusammen.
    static bool Noted(Valley v,string start)=>v.Notices.Any(n=>n.Text.StartsWith("Finanzamt · "+start,StringComparison.Ordinal));  // ↳ Steht die Meldung in der Hofpost?
    static bool Logged(Valley v,string start)=>v.F.Reports.Select(r=>r.Log).Append(v.F.Log).Any(log=>log.Events.Any(e=>e.StartsWith("Finanzamt · "+start,StringComparison.Ordinal)));  // ↳ Steht die Zeile im Tagesbericht?
    static TaxYear Year(Valley v,int year)=>v.Taxes!.Years.Single(y=>y.Year==year);  // ↳ Das Steuerjahr im Steuerbuch.
    // Ein Steuerjahr mit festen Summen für die Rechenproben.
    static TaxYear Sample(int days,decimal revenue,decimal expenses,decimal depreciation,decimal prepaid=0)=>  // ↳ Baut ein abgeschlossenes Jahr.
        new(){Year=1,From=1,To=days,Days=days,Revenue=revenue,Sales=revenue,Expenses=expenses,Depreciation=depreciation,Prepaid=prepaid,Closed=true};  // ↳ Alle Tage steuerpflichtig.

    public static void Run(){  // ↳ Führt alle Proben der Steuern aus.
        Tariff();  // ↳ Tarif 2026 und Prüfung fremder Tarife.
        Notice();  // ↳ Rechnung von Erklärung und Bescheid.
        Years();  // ↳ Drei Steuerjahre auf einem Hof.
        Manipulated();  // ↳ Manipulierte Spielstände.
        Farm();  // ↳ Gespielter Hof über zwei Jahre.
        Outlook();  // ↳ Steuern in der Kassenprognose (BP-071.08).
        DayLine();  // ↳ Finanzamt in „Heute am Hof“ (BP-136.10).
        Budget();  // ↳ Steuern des Abends bleiben vor einem Kauf gebunden (BP-091.01, BP-131.01).
        Evening();  // ↳ Rate vor den Steuern in „Heute am Hof“ und im Ruhefenster.
        Ahead();  // ↳ Löhne des Abends vor Rate und Steuern in „Heute am Hof“ und in der Kreditwarnung.
        Pickup();  // ↳ Vertragsstrafe vor der Rate, Löhne und Strafe im Kostenhinweis vor einem Kauf.
        Guide();  // ↳ Hilfethema der Steuerseite und Eintrag unter „Möglichkeiten am Hof“ (BP-071.10).
        Recovery();  // ↳ Sanierungsabend mit Lohn, Steuern und Betriebsregel wie Bank und Finanzamt (BP-072.06).
        RecoveryForecast();  // ↳ Siebentageprognose in der Sanierung wie die gespielten Abende (BP-071.08, BP-072.06).
    }  // ↳ Ende von Run

    // Tarif 2026 an den Zonengrenzen und in jeder Zone, Stetigkeit an den Grenzen und Ablehnung fehlerhafter Tarife.
    static void Tariff(){  // ↳ Prüft den Tarif.
        var t=TaxTariff.Y2026;  // ↳ Der Standardtarif.
        (decimal Income,decimal Tax)[] points=[(0,0),(12_348,0),(12_349,0),(15_394,511),(17_799,1_034),(19_305,1_399),(20_000,1_570),  // ↳ Grundfreibetrag und Zonen 2 und 3.
            (21_325,1_901),(69_878,18_213),(69_879,18_213),(100_000,30_864),(277_825,105_550),(300_000,115_529),(12_348.99m,0),(-500,0)];  // ↳ 42 %, 45 %, Centbeträge und negative Einkommen.
        foreach(var (income,tax) in points)Check(t.Tax(income)==tax,$"Tarif bei {income} € ergibt {t.Tax(income)} statt {tax}");  // ↳ Vergleicht mit der Handrechnung.
        Check(t.Check()==null,"Tarif 2026 gültig · "+t.Check());  // ↳ Der eigene Tarif besteht die Prüfung.
        (TaxTariff Bad,string Reason)[] wrong=[  // ↳ Je ein Fehler.
            (t with{Law=1999},"Das Tarifjahr"),(t with{Edge2=12_000m},"Die Zonengrenzen"),(t with{Edge3=69_878.5m},"Die Zonengrenzen"),  // ↳ Jahr und Grenzen.
            (t with{R4=.7m},"Koeffizienten"),(t with{R5=.4m},"Koeffizienten"),(t with{A2=-1m},"Koeffizienten"),  // ↳ Sätze und Koeffizienten.
            (t with{Allowance=20_000m},"Freibetrag"),(t with{FlatVat=.3m},"Freibetrag"),(t with{C3=1_134.87m},"Der Tarif springt"),  // ↳ Freibetrag, Durchschnittssatz, Sprung.
            (t with{D4=31_135.63m,D5=39_470.38m,C3=1_034.87m},"Der Tarif springt")];  // ↳ Sprung an der Grenze zu Zone 4.
        foreach(var (bad,reason) in wrong)Check(bad.Check() is {} r&&r.StartsWith(reason,StringComparison.Ordinal),$"Fehlerhafter Tarif nicht erkannt · {reason} · {bad.Check()}");  // ↳ Jeder Fehler wird benannt.
        var next=t with{Law=2027,Allowance=1_000m};  // ↳ Ein abweichender, gültiger Tarif.
        Check(next.Check()==null&&next.Tax(20_000)==1_570,"Tarif mit höherem Freibetrag gültig");  // ↳ Der Freibetrag ändert den Tarif nicht.
        Check(Valley.FlatVatIn(5_000,t)==361.78m&&Valley.FlatVatIn(0,t)==0,"Durchschnittssatz im Verkaufserlös");  // ↳ 7,8 % im Bruttobetrag.
        Console.WriteLine($"OK STEUERN TARIF · § 32a EStG 2026 an {points.Length} Punkten von 0 € bis 300.000 € auf den Euro genau · {wrong.Length} fehlerhafte Tarife abgelehnt · Durchschnittssatz 7,8 % aus 5.000,00 € Verkauf {Euro.Show(Valley.FlatVatIn(5_000,t))}");  // ↳ Beleg für den Prüflauf.
    }  // ↳ Ende von Tariff

    // Erklärung und Bescheid aus festen Jahressummen: Hochrechnung auf 365 Tage, anteiliger Freibetrag, Verlustvortrag,
    // Verlustjahr, Schätzung mit Aufschlag und Verspätungszuschlag, Freibetragsgrenze und Erstattung.
    static void Notice(){  // ↳ Prüft die Rechnung des Bescheids.
        var t=TaxTariff.Y2026;  // ↳ Tarif 2026.
        var plain=Valley.Assess(Sample(56,6_000,2_500,400),0,t,false);  // ↳ 3.100 € Gewinn in 56 Tagen.
        Check(plain is {Days:56,Profit:3_100,Base:3_100,Allowance:138.08m,Carry:0,Taxable:2_961.92m,Annual:19_305,Yearly:1_399,Tax:214.64m,LateFee:0,Loss:0,Estimated:false}&&  // ↳ Hochgerechnet 19.305 €, davon 56/365.
            plain.Balance==214.64m,"Bescheid ohne Vortrag · "+plain);  // ↳ Nachzahlung in voller Höhe.
        var carried=Valley.Assess(Sample(56,6_000,2_500,400),1_000,t,false);  // ↳ Dasselbe Jahr mit 1.000 € Verlustvortrag.
        Check(carried is {Carry:1_000,Taxable:1_961.92m,Annual:12_787,Yearly:63,Tax:9.66m,Loss:0},"Bescheid mit Verlustvortrag · "+carried);  // ↳ Der Vortrag wird ganz verrechnet.
        var part=Valley.Assess(Sample(56,6_000,2_500,400),5_000,t,false);  // ↳ Ein größerer Vortrag als der Gewinn.
        Check(part is {Carry:2_961.92m,Taxable:0,Tax:0,Loss:2_038.08m},"Vortrag größer als Gewinn · "+part);  // ↳ Der Rest bleibt vorgetragen.
        var loss=Valley.Assess(Sample(56,1_000,1_500,100),250,t,false);  // ↳ Ein Verlustjahr.
        Check(loss is {Profit:-600,Base:-600,Allowance:0,Carry:0,Taxable:0,Tax:0,Loss:850},"Verlustjahr · "+loss);  // ↳ Der Verlust erhöht den Vortrag.
        var estimate=Valley.Assess(Sample(56,6_000,2_500,400,160.98m),0,t,true);  // ↳ Schätzung nach Fristablauf.
        Check(estimate is {Estimated:true,Base:3_410,Allowance:138.08m,Taxable:3_271.92m,Annual:21_325,Yearly:1_901,Tax:291.66m,LateFee:3.84m}&&  // ↳ 10 % Aufschlag, Mindestzuschlag 25 € je Monat anteilig.
            estimate.Balance==134.52m,"Schätzung · "+estimate);  // ↳ Steuer und Zuschlag abzüglich Vorauszahlungen.
        var guessLoss=Valley.Assess(Sample(56,1_000,1_500,100),250,t,true);  // ↳ Eine Schätzung erkennt keinen Verlust an.
        Check(guessLoss is {Base:0,Tax:0,LateFee:0,Loss:250},"Schätzung im Verlustjahr · "+guessLoss);  // ↳ Der Vortrag bleibt unverändert.
        var rich=Valley.Assess(Sample(56,10_000,0,0),0,t,false);  // ↳ Hochgerechnet über 30.700 €.
        Check(rich is {Allowance:0,Annual:65_178}&&rich.Tax==decimal.Floor(t.Tax(65_178)*56m/365*100)/100,"Freibetragsgrenze · "+rich);  // ↳ Ohne Freibetrag.
        var refund=Valley.Assess(Sample(56,6_000,2_500,400,272.39m),0,t,false);  // ↳ Zu hohe Vorauszahlungen.
        Check(refund.Balance==214.64m-272.39m,"Erstattung · "+refund);  // ↳ Negativer Saldo ist eine Erstattung.
        var shortYear=Valley.Assess(Sample(14,1_500,625,100),0,t,false);  // ↳ Nur eine Jahreszeit steuerpflichtig.
        Check(shortYear is {Allowance:34.52m,Annual:19_305}&&shortYear.Tax==decimal.Floor(1_399m*14/365*100)/100,"Teiljahr · "+shortYear);  // ↳ Freibetrag und Steuer anteilig.
        var raised=Valley.Assess(Sample(56,6_000,2_500,400),600,t with{Law=2027,Allowance=1_000m},false);  // ↳ Angekündigter Tarif mit höherem Freibetrag.
        Check(raised is {Allowance:153.42m,Carry:600,Taxable:2_346.58m,Annual:15_294,Yearly:491,Tax:75.33m,Loss:0},"Tarif mit 1.000 € Freibetrag · "+raised);  // ↳ Freibetrag 1.000 € anteilig.
        var empty=Valley.Assess(new TaxYear{Year=2,Prepaid=53.66m,Closed=true},120,t,false);  // ↳ Ein Jahr ohne steuerpflichtigen Tag.
        Check(empty is {Days:0,Tax:0,Loss:120}&&empty.Balance==-53.66m,"Jahr ohne Tage erstattet die Vorauszahlung · "+empty);  // ↳ Nur die Vorauszahlung kommt zurück.
        Console.WriteLine($"OK STEUERN BESCHEID · 3.100,00 € Gewinn in 56 Tagen ergeben hochgerechnet 19.305 € und {Euro.Show(plain.Tax)} Steuer · Freibetrag {Euro.Show(plain.Allowance)} anteilig bis 30.700 € · Verlustvortrag ganz, teilweise und aus Verlustjahr · Schätzung {Euro.Show(estimate.Tax)} mit Verspätungszuschlag {Euro.Show(estimate.LateFee)} ohne Verlust · Teiljahr, Erstattung und Tarif mit 1.000 € Freibetrag");  // ↳ Beleg für den Prüflauf.
    }  // ↳ Ende von Notice

    // Drei Steuerjahre auf einem ruhigen Hof mit gesetzten Jahressummen: Beginn, Zählung, Jahresabschluss, Erklärung,
    // Bescheid, Nachzahlung, Vorauszahlungen, Säumnis, Schätzung, Erstattung, Tarifankündigung, Ende und Wiederbeginn.
    static void Years(){  // ↳ Spielt die Steuerjahre durch.
        var v=Valley.Create(263);  // ↳ Frischer Hof.
        Check(v.F.Options.Length==14,"Vierzehn Tage je Jahreszeit");  // ↳ Die Handrechnung gilt für 56 Tage im Jahr.
        Check(v.Taxes==null&&!v.Taxed&&v.TaxReturn()==null&&v.TaxTonight==0&&v.TaxReturnBlock()!=null&&!LogicAudit.Raw(v).Contains("\"taxes\"",StringComparison.Ordinal),"Ohne Regel kein Steuerbuch");  // ↳ Höfe ohne Regel speichern nichts.
        Refused(v.SetTaxRule(false),"Es läuft keine Steuerpflicht","Ende ohne Beginn");  // ↳ Nichts zu beenden.
        Refused(v.ProposeTaxTariff(TaxTariff.Y2026,"Probe"),"Ohne Steuerpflicht","Tarif ohne Steuerbuch");  // ↳ Kein Tarif ohne Regel.
        Refused(v.FileTaxReturn(Valley.Assess(Sample(56,1,0,0),0,TaxTariff.Y2026,false)),"Keine Erklärung offen","Erklärung ohne Steuerbuch");  // ↳ Keine Abgabe ohne Jahr.
        v.F.Money=5_000;  // ↳ Genug Geld für alle Zahlungen.
        Good(v.SetTaxRule(true));Refused(v.SetTaxRule(true),"Die Steuerpflicht läuft bereits","Doppelter Beginn");  // ↳ Beginn genau einmal.
        var b=v.Taxes!;  // ↳ Das neue Steuerbuch.
        Check(b is {Since:1,Ended:0,Counted:0,Paid:0,Prepay:0}&&v.Taxed&&b.Years.Count==0,"Steuerbuch am ersten Tag");  // ↳ Zählt ab heute.
        v=Reload(v);  // ↳ Das Steuerbuch übersteht das Laden.

        // Jahr 1 zählt Tag für Tag. Der letzte Tag kommt erst am ersten Abend von Jahr 2 dazu.
        Until(v,57);b=v.Taxes!;  // ↳ Ende von Jahr 1.
        Check(Year(v,1) is {Days:55,From:1,To:55,Closed:false}&&v.TaxYearNow==null,"Jahr 1 vor dem letzten Zähltag · Tage "+Year(v,1).Days);  // ↳ Gezählt bis vorgestern.
        Until(v,58);  // ↳ Erster Abend von Jahr 2 schließt Jahr 1.
        var y1=Year(v,1);  // ↳ Das abgeschlossene Jahr.
        Check(y1 is {Days:56,To:56,Closed:true,Filed:0,Notice:null}&&v.PendingTaxYear==y1&&v.TaxReturnBlock()==null,"Jahr 1 abgeschlossen");  // ↳ Die Erklärung ist möglich.
        Check(Noted(v,"Die Steuererklärung für Jahr 1 liegt bereit")&&Logged(v,"Die Steuererklärung für Jahr 1 liegt bereit"),"Hinweis auf die Erklärung");  // ↳ Hofpost und Tagesbericht.
        Check(v.TaxDeadline(y1)==70&&v.NextPrepayDay==71&&v.TaxMonth==5,"Frist Ende Frühling, Vorauszahlung im Sommer");  // ↳ Tag 70 ist der letzte Frühlingstag von Jahr 2.
        y1.Revenue=6_000;y1.Sales=5_000;y1.Expenses=2_500;y1.Depreciation=400;  // ↳ Feste Summen für die Handrechnung.
        var draft=v.TaxReturn()!;  // ↳ Vorschau der Erklärung.
        Check(draft is {Year:1,Tax:214.64m,Annual:19_305,Estimated:false}&&draft.Balance==214.64m,"Vorschau der Erklärung · "+draft);  // ↳ Wie in der Rechenprobe.
        string before=LogicAudit.Raw(v);  // ↳ Spielstand vor der veralteten Abgabe.
        y1.Revenue=6_001;Refused(v.FileTaxReturn(draft),"Die Zahlen haben sich geändert","Veraltete Erklärung");y1.Revenue=6_000;  // ↳ Neue Zahlen verlangen eine neue Vorschau.
        Check(LogicAudit.Raw(v)==before,"Abgelehnte Abgabe ändert nichts");  // ↳ Kein Byte anders.
        Good(v.FileTaxReturn(v.TaxReturn()!));Refused(v.FileTaxReturn(v.TaxReturn()!),"Die Erklärung für Jahr 1 ist abgegeben","Zweite Abgabe");  // ↳ Abgabe genau einmal.
        Check(y1.Filed==58&&v.PendingTaxYear==y1&&v.TaxReturnBlock()!.StartsWith("Die Erklärung für Jahr 1 ist abgegeben",StringComparison.Ordinal),"Abgabe vermerkt");  // ↳ Der Bescheid folgt am Abend.
        v=Reload(v);  // ↳ Abgabe übersteht das Laden.

        // Bescheid am selben Abend, Nachzahlung nach einem Monat, Vorauszahlung je Jahreszeit.
        Until(v,59);b=v.Taxes!;y1=Year(v,1);  // ↳ Abend der Abgabe.
        Check(y1.Assessed==58&&y1.Notice is {Tax:214.64m,Estimated:false}&&v.PendingTaxYear==null&&v.LastAssessed==y1,"Bescheid für Jahr 1");  // ↳ Der Bescheid steht.
        Check(b.Prepay==53.66m&&b.Open.SequenceEqual([new TaxDue(1,TaxClaim.Settlement,214.64m,63)]),"Nachzahlung bis Tag 63 · Vorauszahlung 53,66 €");  // ↳ Jahressteuer 1.399 € mal 14/365.
        Check(Noted(v,"Steuerbescheid für Jahr 1 · Steuer 214,64 €, Nachzahlung 214,64 € bis Tag 63. Vorauszahlung ab jetzt 53,66 € je Jahreszeit."),"Meldung zum Bescheid");  // ↳ Hofpost nennt Betrag, Frist und Vorauszahlung.
        Check(Year(v,2) is {Days:1,From:57,To:57}&&v.TaxYearNow==Year(v,2),"Jahr 2 zählt");  // ↳ Der erste Tag von Jahr 2 ist gezählt.
        Until(v,63);Check(v.TaxTonight==214.64m,"Heute fällig");  // ↳ Die Hofkasse kennt den Betrag des Abends.
        decimal cash=v.F.Money;Until(v,64);b=v.Taxes!;  // ↳ Zahlung am Fälligkeitsabend.
        Check(b.Paid==214.64m&&b.Open.Count==0&&v.F.Reports[^1].Log.Expense.GetValueOrDefault(TaxBook.Tax)==214.64m&&v.F.Money-cash==v.F.Reports[^1].Log.Gain-v.F.Reports[^1].Log.Cost,"Nachzahlung über die Buchungsstelle");  // ↳ Genau ein Betrag im Tagesbuch.
        var week=v.Earnings(7);  // ↳ Betriebsrechnung der letzten sieben Tage.
        Check(week.Taxes==214.64m&&week.Running.All(x=>x.Name!=TaxBook.Tax)&&week.Result==week.Contribution-week.Losses-week.IdleLabour-week.Overheads-week.Depreciation-week.Disposal+week.Other-week.Interest-214.64m,"Steuern in eigener Zeile");  // ↳ Nicht unter den laufenden Kosten.
        Until(v,72);b=v.Taxes!;  // ↳ Erster Abend des Sommers.
        Check(Year(v,2).Prepaid==53.66m&&b.Paid==268.30m&&Logged(v,"Vorauszahlung für Jahr 2 bezahlt: 53,66 €"),"Vorauszahlung im Sommer");  // ↳ Dem Jahr gutgeschrieben.

        // Säumnis: Ohne Geld bleibt die Vorauszahlung offen, nach einem angefangenen Monat kommt 1 % auf 50 € dazu.
        Until(v,85);v.F.Money=10;Until(v,86);b=v.Taxes!;  // ↳ Herbstbeginn mit leerer Kasse.
        Check(b.Open.SequenceEqual([new TaxDue(2,TaxClaim.Prepayment,53.66m,85)])&&v.F.Money==10&&Noted(v,"Vorauszahlung 53,66 € heute nicht gedeckt"),"Ungedeckte Vorauszahlung bleibt offen");  // ↳ Keine Überziehung.
        Until(v,87);b=v.Taxes!;  // ↳ Ein Tag nach der Fälligkeit.
        Check(b.Open.SequenceEqual([new TaxDue(2,TaxClaim.Prepayment,53.66m,85){Charged=1},new TaxDue(2,TaxClaim.Surcharge,.5m,86)])&&v.TaxTonight==54.16m&&  // ↳ 1 % von 50 €.
            Noted(v,"Säumniszuschlag 0,50 € auf Vorauszahlung für Jahr 2"),"Säumniszuschlag nach einem Monat");  // ↳ Hofpost warnt.
        v=Reload(v);v.F.Money=5_000;Until(v,88);b=v.Taxes!;  // ↳ Mit Geld wird beides am Abend bezahlt.
        Check(b.Open.Count==0&&b.Paid==322.46m&&Year(v,2).Prepaid==107.32m&&v.F.Reports[^1].Log.Expense.GetValueOrDefault(TaxBook.Charges)==.5m,"Rückstand und Zuschlag bezahlt");  // ↳ Zuschlag auf eigenem Konto.

        // Jahr 2 ohne Erklärung: Nach Ende des Frühlings schätzt das Finanzamt mit Aufschlag und Verspätungszuschlag.
        Until(v,114);b=v.Taxes!;var y2=Year(v,2);  // ↳ Jahr 2 ist abgeschlossen.
        Check(y2 is {Closed:true,Days:56,Prepaid:160.98m}&&Year(v,3).Prepaid==53.66m&&b.Paid==429.78m&&v.TaxDeadline(y2)==126,"Jahr 2 abgeschlossen, Vorauszahlung Jahr 3");  // ↳ Drei Vorauszahlungen in Jahr 2.
        y2.Revenue=6_000;y2.Sales=6_000;y2.Expenses=2_500;y2.Depreciation=400;  // ↳ Feste Summen.
        Until(v,127);  // ↳ Erster Sommertag von Jahr 3.
        Refused(v.FileTaxReturn(v.TaxReturn()!),"Die Frist ist abgelaufen","Abgabe nach Fristende");  // ↳ Jetzt schätzt das Finanzamt.
        Until(v,128);b=v.Taxes!;y2=Year(v,2);  // ↳ Abend der Schätzung.
        Check(y2.Notice is {Estimated:true,Tax:291.66m,LateFee:3.84m,Prepaid:160.98m}&&y2.Filed==0&&Noted(v,"Steuerbescheid für Jahr 2 nach Schätzung"),"Schätzung nach Fristende");  // ↳ Wie in der Rechenprobe.
        Check(b.Prepay==72.91m&&Year(v,3).Prepaid==126.57m&&b.Open.SequenceEqual([new TaxDue(2,TaxClaim.Settlement,130.68m,132),new TaxDue(2,TaxClaim.LateFee,3.84m,132)]),"Neue Vorauszahlung und Nachzahlung");  // ↳ Vorauszahlung aus der geschätzten Jahressteuer.
        Until(v,133);b=v.Taxes!;  // ↳ Zahlung nach einem Monat.
        Check(b.Open.Count==0&&b.Paid==637.21m&&Booked(v,TaxBook.Charges,false)==4.34m,"Nachzahlung und Verspätungszuschlag bezahlt");  // ↳ Zuschläge 0,50 € und 3,84 €.

        // Tarifankündigung für das nächste Jahr, mit Prüfung von Tarif und Quelle.
        var raised=TaxTariff.Y2026 with{Law=2027,Allowance=1_000m};  // ↳ Höherer Freibetrag.
        Refused(v.ProposeTaxTariff(TaxTariff.Y2026 with{R4=.7m},"Probe"),"Koeffizienten","Ungültiger Tarif");  // ↳ Wird nicht angekündigt.
        Refused(v.ProposeTaxTariff(raised," "),"Nenne die Quelle","Tarif ohne Quelle");  // ↳ Herkunft ist Pflicht.
        Refused(v.ProposeTaxTariff(raised,new string('Q',81)),"Nenne die Quelle","Zu lange Quelle");  // ↳ Höchstens 80 Zeichen.
        Good(v.ProposeTaxTariff(raised,"Probe Steuerdaten"));b=v.Taxes!;  // ↳ Gilt ab Jahr 4.
        Check(b.Next==raised&&b.NextFrom==4&&b.Source=="Probe Steuerdaten"&&v.TaxTariffNow==TaxTariff.Y2026,"Ankündigung gilt erst im nächsten Jahr");  // ↳ Jahr 3 behält seinen Tarif.
        v=Reload(v);  // ↳ Die Ankündigung übersteht das Laden.

        // Jahr 3 mit Verlust: Erklärung, Erstattung aller Vorauszahlungen, Verlustvortrag. Jahr 4 hat den neuen Tarif.
        Until(v,170);b=v.Taxes!;var y3=Year(v,3);  // ↳ Jahr 3 ist abgeschlossen.
        Check(y3 is {Closed:true,Prepaid:272.39m}&&Year(v,4).Tariff==raised&&b.Tariff==raised&&b.Next==null&&v.TaxTariffNow==raised,"Neuer Tarif ab Jahr 4");  // ↳ Die Ankündigung ist eingelöst.
        y3.Revenue=1_000;y3.Sales=1_000;y3.Expenses=1_500;y3.Depreciation=100;  // ↳ Ein Verlustjahr.
        Good(v.FileTaxReturn(v.TaxReturn()!));cash=v.F.Money;  // ↳ Erklärung mit Verlust.
        Until(v,171);b=v.Taxes!;y3=Year(v,3);  // ↳ Bescheid am Abend.
        Check(y3.Notice is {Tax:0,Loss:600}&&b.Loss==600&&b.Prepay==0&&b.Refunded==272.39m&&v.F.Reports[^1].Log.Income.GetValueOrDefault(TaxBook.Refund)==272.39m&&  // ↳ Erstattung über die Buchungsstelle.
            v.F.Money-cash==v.F.Reports[^1].Log.Gain-v.F.Reports[^1].Log.Cost&&Noted(v,"Steuerbescheid für Jahr 3 · Steuer 0,00 €, Erstattung 272,39 €."),"Erstattung und Verlustvortrag");  // ↳ Kasse wächst um die Erstattung.
        Check(v.Earnings(2).Taxes==-272.39m,"Erstattung mindert die Steuerzeile");  // ↳ Nicht unter sonstigen Erträgen.
        var y4=Year(v,4);  // ↳ Das laufende Jahr mit dem neuen Tarif.
        var copy=new TaxYear{Year=4,From=1,To=56,Days=56,Revenue=6_000,Expenses=2_500,Depreciation=400,Prepaid=y4.Prepaid,Closed=true};  // ↳ Dieselben Summen wie Jahr 1.
        Check(y4.Prepaid==72.91m&&Valley.Assess(copy,b.Loss,y4.Tariff!,false) is {Allowance:153.42m,Carry:600,Tax:75.33m,Loss:0},"Jahr 4 mit Vortrag und neuem Tarif");  // ↳ Wie in der Rechenprobe.

        // Ende der Steuerpflicht: Ab dem Endtag zählt kein Tag mehr.
        Good(v.SetTaxRule(false));Refused(v.SetTaxRule(false),"Es läuft keine Steuerpflicht","Doppeltes Ende");  // ↳ Ende genau einmal.
        Until(v,174);  // ↳ Drei weitere Abende.
        Check(Year(v,4) is {Days:2,From:169,To:170}&&!v.Taxed&&v.Taxes!.Ended==171,"Nach dem Ende zählt kein Tag");  // ↳ Tage 169 und 170 zählen.
        v=Reload(v);  // ↳ Beendete Pflicht übersteht das Laden.

        // Ende und Beginn am selben Tag heben sich auf. Nach einem Ende beginnt die Pflicht erst im nächsten Jahr wieder.
        var w=Valley.Create(11);Good(w.SetTaxRule(true));Until(w,3);  // ↳ Zweiter Hof mit Pflicht ab Tag 1.
        Good(w.SetTaxRule(false));Good(w.SetTaxRule(true));  // ↳ Ende und Widerruf am selben Tag.
        Check(w.Taxes is {Since:1,Ended:0},"Widerruf am selben Tag");  // ↳ Der Beginn bleibt.
        Until(w,5);Good(w.SetTaxRule(false));Until(w,8);  // ↳ Ende an Tag 5.
        string still=LogicAudit.Raw(w);Refused(w.SetTaxRule(true),"Die Steuerpflicht für Jahr 1 ist beendet. Ein neuer Beginn ist ab Jahr 2 möglich.","Wiederbeginn im selben Jahr");  // ↳ Keine Pause einzelner Tage.
        Check(LogicAudit.Raw(w)==still&&Year(w,1) is {Days:4,From:1,To:4}&&w.Taxes is {Since:1,Ended:5},"Nach dem Ende zählt kein Tag · Tage "+Year(w,1).Days);  // ↳ Tage 1 bis 4.
        Until(w,57);Check(w.F.Year==2&&w.TaxRuleBlock(true)==null,"Im nächsten Jahr wieder möglich");Good(w.SetTaxRule(true));Until(w,60);  // ↳ Beginn am ersten Tag von Jahr 2.
        Check(Year(w,2) is {Days:2,From:57,To:58}&&Year(w,1) is {Days:4,Closed:true}&&w.Taxes is {Since:57,Ended:0},"Wiederbeginn im nächsten Jahr · Tage "+Year(w,2).Days);  // ↳ Tag 59 wird morgen gezählt.
        w=Reload(w);  // ↳ Der Wiederbeginn übersteht das Laden.
        var z=Valley.Create(11);Good(z.SetTaxRule(true));Until(z,57);Good(z.SetTaxRule(false));Until(z,58);  // ↳ Ende am ersten Tag eines Jahres vor jeder Zählung.
        Refused(z.SetTaxRule(true),"Die Steuerpflicht für Jahr 2 ist beendet","Wiederbeginn nach Ende am Jahresanfang");  // ↳ Auch dann kein ausgelassener Tag.
        Console.WriteLine($"OK STEUERN JAHRESLAUF · Jahr 1 erklärt, Bescheid {Euro.Show(Year(v,1).Notice!.Tax)} und Nachzahlung nach einem Monat · Vorauszahlung {Euro.Show(53.66m)} je Jahreszeit, bei leerer Kasse offen, Säumniszuschlag 0,50 € · Jahr 2 geschätzt {Euro.Show(Year(v,2).Notice!.Tax)} mit Verspätungszuschlag · Jahr 3 Verlust mit Erstattung {Euro.Show(272.39m)} und Vortrag {Euro.Show(600)} · Tarifankündigung ab Jahr 4 · Ende nach Tag 170, Wiederbeginn erst im nächsten Jahr · {Euro.Show(v.Taxes!.Paid)} gezahlt");  // ↳ Beleg für den Prüflauf.
    }  // ↳ Ende von Years

    // Kassenprognose mit Steuern: Nachzahlung, Vorauszahlung und Rückstand stehen an ihrem Abend unter den festen Zahlungen,
    // mit demselben Betrag wie in der Hofkasse. Engpass, Sätze, Ergebnis, Betriebsübersicht, Wochenansicht vor einer Ausgabe
    // und der Abgleich am nächsten Morgen kennen sie. Ohne Steuerpflicht fällt keine Vorauszahlung an (BP-071.10, BP-071.08).
    static void Outlook(){  // ↳ Prüft die Prognose eines Hofs mit Steuerpflicht.
        var v=Valley.Create(263);v.F.Money=5_000;Good(v.SetTaxRule(true));  // ↳ Derselbe Hof wie im Jahreslauf.
        Until(v,58);var y1=v.PendingTaxYear!;y1.Revenue=6_000;y1.Sales=5_000;y1.Expenses=2_500;y1.Depreciation=400;  // ↳ 3.100 € Gewinn in Jahr 1.
        Good(v.FileTaxReturn(v.TaxReturn()!));  // ↳ Der Bescheid kommt heute Abend.
        Check(v.Forecast().Taxes==0,"Ein Bescheid zählt erst ab dem Morgen danach");  // ↳ Die Nachzahlung entsteht erst am Abend.
        Until(v,59);var f=v.Forecast();  // ↳ Morgen nach dem Bescheid, Woche von Tag 59 bis 65.
        Check(f.Days.Select(d=>d.Tax).SequenceEqual([0,0,0,0,214.64m,0,0])&&f.Taxes==214.64m&&f.Days[4].Fixed-f.Days[4].Tax==f.Days[4].Wages+f.Days[4].Instalment+f.Days[4].Interest+f.Days[4].Cooling+f.Days[4].Cover,  // ↳ Nur am Fälligkeitsabend.
            "Nachzahlung an Tag 63 · "+string.Join("/",f.Days.Select(d=>d.Tax)));  // ↳ Nennt alle Abende im Fehlerfall.
        var free=Reload(v);free.Taxes!.Open.Clear();var g=free.Forecast();  // ↳ Derselbe Hof ohne die Forderung.
        Check(f.Days.Zip(g.Days).All(p=>p.First.Low==p.Second.Low-(p.First.Day>=63?214.64m:0)&&p.First.High==p.Second.High-(p.First.Day>=63?214.64m:0))&&  // ↳ Ab dem Abend fehlt der Betrag in beiden Verläufen.
            f.Result==g.Result-214.64m&&f.Fixed==g.Fixed+214.64m,"Kasse ohne und mit Verkauf, Ergebnis nach Steuern");  // ↳ Wie die Betriebsrechnung.
        var said=v.ExplainForecast(f);  // ↳ Die Sätze der Prognoseseite.
        Check(said.Any(x=>x.Contains("Steuern 214,64 €",StringComparison.Ordinal)),"Sätze nennen die Steuern · "+string.Join(" / ",said));  // ↳ Unter den festen Zahlungen.
        Check(v.AfterExpense(10) is {} after&&after.Taxes==214.64m&&after.Days[4].Low==f.Days[4].Low-10,"Wochenansicht vor einer Ausgabe");  // ↳ F1 Kosten und Folgen rechnet ebenso.

        // Am Fälligkeitstag: Hofkasse und Prognose nennen denselben Betrag und mit zu wenig Geld denselben Fehlbetrag.
        Until(v,63);v.F.Money=100;f=v.Forecast();  // ↳ Zu wenig Geld für die Nachzahlung.
        decimal night=v.ForecastNight().Cost;  // ↳ Kühlstrom des Abends wie in der Hofkasse.
        Check(v.TaxTonight==214.64m&&f.Days[0].Tax==v.TaxTonight&&f.Short is {Day:63} gap&&-gap.Low==214.64m-100+night+f.Days[0].Wages,"Fehlbetrag wie in der Hofkasse · "+f.Days[0].Low);  // ↳ Ohne Lohn gleich dem Kopf der Hofkasse.
        said=v.ExplainForecast(f);  // ↳ Die Sätze mit Engpass.
        Check(said.Any(x=>x.StartsWith($"Ohne Verkäufe reicht die Kasse nicht. Am Abend von Tag 63 fehlen {Euro.Show(-f.Days[0].Low)}. Dann fällt eine Schicht aus, eine Rate bleibt offen oder das Finanzamt erhebt Säumniszuschlag.",StringComparison.Ordinal)),  // ↳ Die Folge der offenen Steuer.
            "Engpass nennt den Säumniszuschlag · "+string.Join(" / ",said));  // ↳ Nennt die Sätze im Fehlerfall.
        Check(v.Overview().Single(x=>x.Key=="cash") is {Level:3} cash&&cash.Cause==$"Die Kassenprognose sieht die Kasse an Tag 63 mit {Euro.Show(f.Days[0].Low)} im Minus.","Betriebsübersicht warnt");  // ↳ Zahlungsfähigkeit rot.
        v.F.Money=5_000;Until(v,64);  // ↳ Mit Geld wird die Nachzahlung bezahlt.
        var check=v.ForecastChecks().Single(c=>c.Day==63);  // ↳ Abgleich des Abends mit der Notiz vom Morgen.
        Check(check.Planned==214.64m&&check.Paid==214.64m&&check.Extras.All(x=>x.Name!=TaxBook.Tax)&&v.ExplainCheck(check).Contains("Feste Zahlungen wie geplant 214,64 €",StringComparison.Ordinal),  // ↳ Keine ungeplante Ausgabe.
            "Abgleich zählt die Steuer zu den festen Zahlungen · "+v.ExplainCheck(check));  // ↳ Nennt den Satz im Fehlerfall.

        // Vorauszahlung am ersten Abend des Sommers, nur solange die Steuerpflicht läuft.
        Until(v,66);f=v.Forecast();  // ↳ Woche von Tag 66 bis 72.
        Check(v.NextPrepayDay==71&&v.Taxes!.Prepay==53.66m&&f.Days.Select(d=>d.Tax).SequenceEqual([0,0,0,0,0,53.66m,0]),"Vorauszahlung an Tag 71 · "+string.Join("/",f.Days.Select(d=>d.Tax)));  // ↳ Erster Sommertag.
        var off=Reload(v);Good(off.SetTaxRule(false));  // ↳ Ende der Steuerpflicht auf einer Kopie.
        Check(off.Forecast().Taxes==0&&off.TaxTonight==0,"Ohne Steuerpflicht keine Vorauszahlung");  // ↳ Wie TaxEvening.
        Until(v,71);Check(v.TaxTonight==53.66m&&v.Forecast().Days[0].Tax==53.66m,"Vorauszahlung heute");  // ↳ Hofkasse und Prognose gleich.
        Until(v,72);check=v.ForecastChecks().Single(c=>c.Day==71);  // ↳ Abgleich nach dem Sommerabend.
        Check(check.Planned==53.66m&&check.Paid==53.66m&&check.Verdict==0,"Vorauszahlung wie geplant · "+v.ExplainCheck(check));  // ↳ Im Rahmen der Spanne.

        // Rückstand: Eine offene Vorauszahlung und ihr Säumniszuschlag zählen nur heute, kein Betrag erscheint zweimal.
        Until(v,85);v.F.Money=10;Until(v,87);f=v.Forecast();  // ↳ Herbstbeginn mit leerer Kasse, ein Tag nach der Fälligkeit.
        Check(v.TaxTonight==54.16m&&f.Days[0].Tax==54.16m&&f.Taxes==54.16m&&f.Short is {Day:87},"Rückstand mit Zuschlag nur heute · "+string.Join("/",f.Days.Select(d=>d.Tax)));  // ↳ 53,66 € und 0,50 €.
        v.F.Money=5_000;Until(v,88);Check(v.Taxes!.Open.Count==0&&v.Forecast().Taxes==0,"Rückstand bezahlt");  // ↳ Danach nichts mehr offen.
        Console.WriteLine($"OK STEUERN PROGNOSE · Kassenprognose mit Steuern: Nachzahlung {Euro.Show(214.64m)} an Tag 63 und Vorauszahlung {Euro.Show(53.66m)} am ersten Sommerabend unter den festen Zahlungen, beide Kassenverläufe und das Ergebnis danach · Fehlbetrag wie in der Hofkasse, Engpass nennt den Säumniszuschlag, Betriebsübersicht warnt, Wochenansicht vor einer Ausgabe gleich · Abgleich zählt die Steuern als geplant · Rückstand mit Zuschlag nur heute · ohne Steuerpflicht keine Vorauszahlung");  // ↳ Eigener Nachweis.
    }  // ↳ Ende von Outlook

    // „Heute am Hof“ nennt das Finanzamt vor der Nacht: eine Erklärung kurz vor Fristende und Steuern, für die das Geld an
    // einem der nächsten drei Abende fehlt, zusammengezählt wie die Kasse sie zahlt. Mit Geld, nach der Abgabe und ohne
    // Steuerbuch bleibt die Zeile beim Alltag (BP-071.10, BP-136.10).
    static void DayLine(){  // ↳ Prüft die Zeile auf einem laufenden Hof mit Steuerpflicht.
        var v=Valley.Create(263);v.F.Money=5_000;Good(v.SetTaxRule(true));  // ↳ Derselbe Hof wie im Jahreslauf.
        v.F.Stats["revenue"]=90;v.F.Stats["sold"]=Valley.SeasonedSales;  // ↳ Ein laufender Hof, „Heute am Hof“ nennt den Alltag.
        Until(v,58);var y1=v.PendingTaxYear!;y1.Revenue=6_000;y1.Sales=5_000;y1.Expenses=2_500;y1.Depreciation=400;  // ↳ Jahr 1 mit 3.100 € Gewinn.
        string usual=v.NextStep().Title;  // ↳ Die Zeile ohne Finanzamt.
        Check(v.NextStep().Tool!="tax"&&v.TaxDeadline(y1)==70,"Frist noch weit · "+usual);  // ↳ Zwölf Tage vor Fristende kein Hinweis.
        Until(v,68);var step=v.NextStep();  // ↳ Zwei Tage vor Fristende.
        Check(step is {Stage:StartStage.Bank,Tool:"tax",Title:"Steuererklärung für Jahr 1 abgeben"}&&  // ↳ Die Erklärung wartet.
            step.Detail=="Gib sie bis Tag 70 ab. Danach schätzt das Finanzamt den Gewinn mit 10 % Aufschlag und Verspätungszuschlag. Die Erklärung liegt in der Hofkasse unter Steuern.",  // ↳ Frist und Folge.
            "Frist der Erklärung · "+step.Title+" · "+step.Detail);  // ↳ Nennt die Zeile im Fehlerfall.
        var last=Reload(v);Until(last,70);Check(last.NextStep().Detail.StartsWith("Gib sie heute ab.",StringComparison.Ordinal),"Letzter Tag der Frist · "+last.NextStep().Detail);  // ↳ Am Fristende heute.
        Until(last,71);Check(last.NextStep().Tool!="tax"&&last.PendingTaxYear!=null,"Nach Fristende kein Hinweis mehr · "+last.NextStep().Title);  // ↳ Dann schätzt das Finanzamt ohnehin.
        Good(v.FileTaxReturn(v.TaxReturn()!));Check(v.NextStep().Tool!="tax","Nach der Abgabe still · "+v.NextStep().Title);  // ↳ Der Bescheid kommt heute Abend.
        Until(v,71);v.F.Money=250;step=v.NextStep();  // ↳ Vorauszahlung heute, Nachzahlung an Tag 73, einzeln je gedeckt.
        Check(v.TaxDueOn(71)==53.66m&&v.TaxDueOn(72)==0&&v.TaxDueOn(73)==214.64m&&  // ↳ Zwei Zahlungen in drei Abenden.
            step is {Stage:StartStage.Bank,Tool:"tax",Title:"Für die Steuern fehlen 18,30 €"}&&step.Detail.StartsWith("Bis zum Abend von Tag 73 verlangt das Finanzamt 268,30 €. Was offen bleibt, kostet je angefangenen Monat 1 % Säumniszuschlag.",StringComparison.Ordinal),  // ↳ Zusammen nicht gedeckt.
            "Vorauszahlung und Nachzahlung zusammen · "+step.Title+" · "+step.Detail);  // ↳ Nennt die Zeile im Fehlerfall.
        v.F.Money=5_000;Check(v.NextStep().Title==usual,"Mit Geld wieder der Alltag · "+v.NextStep().Title);  // ↳ Kein Hinweis bei gedeckten Steuern.
        Until(v,73);v.F.Money=100;step=v.NextStep();  // ↳ Fälligkeitstag mit zu wenig Geld, die Vorauszahlung ist bezahlt.
        Check(step.Title=="Für die Steuern fehlen 114,64 €"&&step.Detail.StartsWith("Heute Abend verlangt das Finanzamt 214,64 €.",StringComparison.Ordinal),"Heute fällig · "+step.Title+" · "+step.Detail);  // ↳ Heute Abend.
        var closed=Reload(v);Good(closed.SetTaxRule(false));Check(closed.NextStep().Tool=="tax","Offene Beträge bleiben nach dem Ende");  // ↳ Wie TaxEvening.
        v.F.Money=5_000;Until(v,74);Check(v.Taxes!.Open.Count==0&&v.NextStep().Title==usual,"Bezahlt, wieder der Alltag");  // ↳ Nichts mehr offen.
        Check(Valley.Create(263).NextStep().Tool!="tax","Ohne Steuerbuch nie");  // ↳ Höfe ohne Regel.
        Console.WriteLine($"OK STEUERN TAGESZEILE · „Heute am Hof“ nennt zwei Tage vor Fristende „Steuererklärung für Jahr 1 abgeben“ mit Frist und Schätzung, nach der Abgabe und nach Fristende nicht mehr · fehlen für die Steuern der nächsten drei Abende zusammen Mittel (Vorauszahlung 53,66 € und Nachzahlung 214,64 € bei 250 € Kasse), nennt sie Betrag, Abend und Säumniszuschlag, mit Geld wieder der Alltag · Ohne Steuerbuch nie");  // ↳ Eigener Nachweis.
    }  // ↳ Ende von DayLine

    // Vor einem Kauf bleiben die Steuern des Abends gebunden wie die nächste Rate: Hofrat, Kostenhinweis und Nachtvorschau
    // rechnen mit derselben Summe wie Hofkasse und Prognose. Ohne Steuern bleiben alle Texte wie bisher (BP-071.10).
    static void Budget(){  // ↳ Prüft das gebundene Geld vor einer Ausgabe.
        var v=Valley.Create(263);v.F.Money=5_000;Good(v.SetTaxRule(true));  // ↳ Derselbe Hof wie im Jahreslauf.
        Until(v,58);var y1=v.PendingTaxYear!;y1.Revenue=6_000;y1.Sales=5_000;y1.Expenses=2_500;y1.Depreciation=400;  // ↳ 3.100 € Gewinn in Jahr 1.
        Good(v.FileTaxReturn(v.TaxReturn()!));Until(v,63);v.F.Money=400;  // ↳ Die Nachzahlung von 214,64 € ist heute Abend fällig.
        static Recommendation? Hint(Valley x,decimal spend)=>x.Counsel(spend).FirstOrDefault(r=>r.Title=="Budget vor dem Kauf");  // ↳ Der Hinweis des Hofrats zum Kauf.
        decimal night=v.ForecastNight().Cost;  // ↳ Kühlstrom des Abends.
        Check(v.TaxTonight==214.64m&&v.RequiredCash==0&&v.BoundCash==214.64m&&  // ↳ Ohne Kredit bindet nur das Finanzamt.
            v.Spending(100)=="Einmalig 100,00 € · danach 300,00 €. Kein laufender Kredit. Steuern heute Abend · 214,64 €.","Gebundenes Geld mit Steuern · "+v.Spending(100));  // ↳ Kosten und Folgen nennen den Betrag.
        Check(Hint(v,100)==null&&Hint(v,400-214.64m-night)==null,"Gedeckter Kauf ohne Hinweis");  // ↳ Bis zur Grenze still.
        var warn=Hint(v,200);  // ↳ Nach dem Kauf blieben 200 € für 214,64 € Steuern.
        Check(warn is {Group:AdviceGroup.Geld,Urgency:0}&&warn.Cause==v.Spending(200)&&  // ↳ Dringend wie die Rate.
            warn.Effect==$"Nach der nächsten Rate, den Steuern des Abends und geschätztem Kühlstrom blieben {Euro.Show(200-214.64m-night)}. Weitere Umsätze sind offen.","Kauf gefährdet die Steuern · "+warn?.Effect);  // ↳ Nennt die Steuern als Grund.
        var calm=Valley.Create(263);calm.F.Money=400;  // ↳ Derselbe Hof ohne Steuerbuch.
        Check(calm.BoundCash==0&&Hint(calm,200)==null&&calm.Spending(200)=="Einmalig 200,00 € · danach 200,00 €. Kein laufender Kredit.","Ohne Steuern wie bisher · "+calm.Spending(200));  // ↳ Alte Texte unverändert.
        Until(v,64);v.F.Money=400;Check(v.TaxTonight==0&&v.BoundCash==0&&Hint(v,200)==null,"Nach der Zahlung frei");  // ↳ Die Steuer ist bezahlt.
        Console.WriteLine($"OK STEUERN BUDGET · Am Fälligkeitstag bindet die Nachzahlung 214,64 € wie eine Rate · Kosten und Folgen nennen „Steuern heute Abend“, der Hofrat warnt bei 200 € Kauf und 400 € Kasse, bis {Euro.Show(400-214.64m-night)} still · ohne Steuerbuch und nach der Zahlung wie bisher");  // ↳ Eigener Nachweis.
    }  // ↳ Ende von Budget

    // Am Abend bucht die Bank die Rate vor dem Finanzamt (CloseCredit). „Heute am Hof“ und der Hinweis des Ruhefensters
    // rechnen deshalb die Rate vor den Steuern: Reicht die Kasse für jede Zahlung allein, aber nicht für beide, nennen sie
    // den Fehlbetrag. Der gespielte Abend zahlt danach die Rate und lässt die Nachzahlung offen (BP-071.10, BP-136.10).
    static void Evening(){  // ↳ Prüft Rate und Steuern am selben Abend.
        var v=Valley.Create(263);v.F.Money=5_000;Good(v.SetTaxRule(true));  // ↳ Derselbe Hof wie im Jahreslauf.
        v.F.Stats["revenue"]=90;v.F.Stats["sold"]=Valley.SeasonedSales;  // ↳ Ein laufender Hof, „Heute am Hof“ nennt den Alltag.
        Good(v.SetMoneyRules(new(CreditRisk.Normal,true,false)));Until(v,56);Good(v.AcceptFinance(v.FinancePlan(CreditAction.Borrow,20,2)));  // ↳ Kleiner Kredit, erste Rate an Tag 63.
        Until(v,58);var y1=v.PendingTaxYear!;y1.Revenue=6_000;y1.Sales=5_000;y1.Expenses=2_500;y1.Depreciation=400;  // ↳ 3.100 € Gewinn in Jahr 1.
        Good(v.FileTaxReturn(v.TaxReturn()!));Until(v,61);v.F.Money=220;  // ↳ Zwei Tage vor Rate und Nachzahlung.
        decimal rate=v.Bank.Loan!.Next.Total,both=rate+214.64m;  // ↳ Beide Zahlungen am Abend von Tag 63.
        Check(v.Bank.Loan.Due==63&&v.RateOn(61)==0&&v.RateOn(63)==rate&&v.TaxDueOn(63)==214.64m&&rate is >5 and <20,"Rate und Nachzahlung am selben Abend · "+rate);  // ↳ Ausgangslage.
        var step=v.NextStep();  // ↳ Jede Zahlung allein wäre gedeckt, zusammen nicht.
        Check(step is {Stage:StartStage.Bank,Tool:"tax"}&&step.Title==$"Für die Steuern fehlen {Euro.Show(both-220)}"&&  // ↳ Fehlbetrag nach der Rate.
            step.Detail.StartsWith($"Bis zum Abend von Tag 63 verlangt das Finanzamt 214,64 €, vorher bucht die Bank die Rate von {Euro.Show(rate)} ab. Was offen bleibt",StringComparison.Ordinal),  // ↳ Nennt die Rate davor.
            "Rate vor den Steuern · "+step.Title+" · "+step.Detail);  // ↳ Nennt die Zeile im Fehlerfall.
        Check(v.NightBill(0)==null,"Ruhefenster erst am Abend der Zahlung");  // ↳ Heute ist nichts fällig.
        Until(v,63);v.F.Money=220;  // ↳ Der Abend mit beiden Zahlungen.
        Check(v.NextStep().Title==$"Für die Steuern fehlen {Euro.Show(both-220)}"&&v.NextStep().Detail.StartsWith("Heute Abend verlangt das Finanzamt 214,64 €, vorher bucht die Bank",StringComparison.Ordinal),"Heute Abend · "+v.NextStep().Detail);  // ↳ Heute Abend.
        Check(v.NightBill(0)==$"Heute Abend verlangen Bank und Finanzamt {Euro.Show(both)}. Es fehlen {Euro.Show(both-220)}. Verkaufe vorher Ware, sonst fällt auf die Steuern Säumniszuschlag an.","Ruhefenster · "+v.NightBill(0));  // ↳ Die Rate ist gedeckt, die Steuern nicht.
        Check(v.NightBill(10)==$"Heute Abend verlangen Bank und Finanzamt {Euro.Show(both)}. Nach den übrigen Zahlungen des Abends fehlen {Euro.Show(both-210)}. Verkaufe vorher Ware, sonst fällt auf die Steuern Säumniszuschlag an.","Übrige Zahlungen vor der Rate · "+v.NightBill(10));  // ↳ Der Strom wird zuerst gebucht.
        v.F.Money=rate-1;  // ↳ Nicht einmal die Rate ist gedeckt.
        Check(v.NextStep().Tool=="bank"&&v.NightBill(0)==$"Heute Abend verlangen Bank und Finanzamt {Euro.Show(both)}. Es fehlen {Euro.Show(both-rate+1)}. Verkaufe vorher Ware, sonst bleiben Rate und Steuern offen.","Beides offen · "+v.NightBill(0));  // ↳ Erst die Bank.
        v.F.Money=both;Check(v.NightBill(0)==null&&v.NightBill(.01m)!=null&&v.NextStep().Tool is not ("tax" or "bank"),"Gedeckt still");  // ↳ Bis auf den Cent.
        v.F.Money=220;var night=Reload(v);Until(night,64);  // ↳ Der gespielte Abend mit derselben Kasse.
        Check(night.Bank.Loan!.Due==70&&night.Taxes!.Open.Any(d=>d is {Kind:TaxClaim.Settlement,Amount:214.64m})&&night.F.Money==220-rate,"Abend zahlt die Rate, die Nachzahlung bleibt offen");  // ↳ Reihenfolge wie angekündigt.
        var tax=Valley.Create(263);tax.F.Money=5_000;Good(tax.SetTaxRule(true));Until(tax,58);  // ↳ Hof ohne Kredit.
        y1=tax.PendingTaxYear!;y1.Revenue=6_000;y1.Sales=5_000;y1.Expenses=2_500;y1.Depreciation=400;Good(tax.FileTaxReturn(tax.TaxReturn()!));Until(tax,63);tax.F.Money=200;  // ↳ Nur die Nachzahlung.
        Check(tax.NightBill(0)=="Heute Abend verlangt das Finanzamt 214,64 €. Es fehlen 14,64 €. Verkaufe vorher Ware, sonst fällt auf die Steuern Säumniszuschlag an.","Nur Steuern · "+tax.NightBill(0));  // ↳ Ohne Bank.
        var loan=Valley.Create(263);loan.F.Money=5_000;Good(loan.SetMoneyRules(new(CreditRisk.Normal,true,false)));Until(loan,56);Good(loan.AcceptFinance(loan.FinancePlan(CreditAction.Borrow,20,2)));Until(loan,63);loan.F.Money=5;  // ↳ Nur die Rate.
        Check(loan.NightBill(0)==$"Heute Abend bucht die Bank die Rate von {Euro.Show(loan.RateOn(63))} ab. Es fehlen {Euro.Show(loan.RateOn(63)-5)}. Verkaufe vorher Ware, sonst bleibt die Rate offen.","Nur Rate · "+loan.NightBill(0));  // ↳ Ohne Finanzamt.
        decimal open=loan.RateOn(63);Until(loan,64);  // ↳ Die Rate bleibt offen, die Bank versucht es jeden Abend wieder.
        Check(loan.Bank.Loan!.Due==63&&loan.F.Money==5&&loan.RateOn(64)==open&&loan.NightBill(0)!.StartsWith($"Heute Abend bucht die Bank die Rate von {Euro.Show(open)} ab.",StringComparison.Ordinal),"Überfällige Rate · "+loan.NightBill(0));  // ↳ Auch am Tag danach.
        Check(Valley.Create(263).NightBill(0)==null,"Ohne Kredit und Steuern still");  // ↳ Neue Höfe.
        // Die Police eines wachsenden versicherten Beets bucht der Abend vor der Bank, das Ruhefenster rechnet sie wie die Prognose.
        var cover=Valley.Create(1);cover.F.Money=5_000;Good(cover.SetMoneyRules(new(CreditRisk.Normal,true,false)));Good(cover.TakeCover());  // ↳ Police vor der Aussaat.
        Work(cover,cover.PrepareBeds([new(0,0),new(4,0),new(4,2),new(0,2)],PlotStyle.Polygon));var site=cover.S.Sites.Single(x=>x.Kind=="bed");  // ↳ Ein Beet im Freien.
        if(cover.F.Seeds["radish"]<2)Work(cover,cover.Buy("radish",2-cover.F.Seeds["radish"]));Work(cover,cover.Order("sow",site.At,"radish"));  // ↳ Rettich für 8 m², versichert.
        Good(cover.AcceptFinance(cover.FinancePlan(CreditAction.Borrow,20,2)));cover.S.Finance=cover.Bank with{Loan=cover.Bank.Loan! with{Due=cover.F.Day}};  // ↳ Die erste Rate heute Abend, nur für diese Probe.
        decimal premium=cover.CoverPremium(cover.F.Find(site.Id)!),first=cover.RateOn(cover.F.Day);cover.F.Money=first+premium-.01m;  // ↳ Ohne Police reichte die Kasse genau.
        Check(premium>0&&first>0&&cover.NightBill(0)==$"Heute Abend bucht die Bank die Rate von {Euro.Show(first)} ab. Nach den übrigen Zahlungen des Abends fehlen 0,01 €. Verkaufe vorher Ware, sonst bleibt die Rate offen.","Police vor der Rate · "+cover.NightBill(0));  // ↳ Wie die Prognose.
        cover.F.Money+=.01m;Check(cover.NightBill(0)==null,"Police und Rate gedeckt");  // ↳ Bis auf den Cent.
        // Eine Schicht, die heute Abend noch beginnt, bucht ihren Lohn ebenfalls vor der Bank, auch während der Ruhe.
        cover.F.Money=5_000;Good(cover.Engage("enno",Contract.Aushilfe));Good(cover.BookShift("enno",cover.F.Day,1200,120));  // ↳ Aushilfe von 20 bis 22 Uhr.
        decimal wage=Valley.ShiftWage(cover.Employee("enno")!.Rate,120);cover.F.Money=first+premium+wage-.01m;  // ↳ Ohne den Lohn reichte die Kasse.
        Check(wage>0&&cover.NightBill(0)==$"Heute Abend bucht die Bank die Rate von {Euro.Show(first)} ab. Nach den übrigen Zahlungen des Abends fehlen 0,01 €. Verkaufe vorher Ware, sonst bleibt die Rate offen.","Lohn vor der Rate · "+cover.NightBill(0));  // ↳ Wie die Prognose.
        cover.F.Money+=.01m;Check(cover.NightBill(0)==null,"Lohn, Police und Rate gedeckt");  // ↳ Bis auf den Cent.
        Console.WriteLine($"OK STEUERN ABEND · Rate {Euro.Show(rate)} und Nachzahlung 214,64 € am selben Abend, 220,00 € Kasse: „Heute am Hof“ meldet zwei Tage vorher {Euro.Show(both-220)} Fehlbetrag und nennt die Rate davor, das Ruhefenster am Abend den Fehlbetrag mit und ohne Kühlstrom davor · ohne Geld für die Rate erst die Bank, mit {Euro.Show(both)} still · der Abend zahlt die Rate und lässt die Nachzahlung offen · nur Steuern, nur Rate auch am Tag nach der Fälligkeit und neuer Hof eigene Texte · Police eines versicherten Beets ({Euro.Show(premium)}) und Lohn einer Abendschicht ({Euro.Show(wage)}) gehen wie in der Prognose vor die Rate");  // ↳ Ergebnis.
    }  // ↳ Ende von Evening

    // Vor Rate und Steuern bucht der Abend offene Löhne, Kühlstrom und Police (CloseDate). „Heute am Hof“, Kreditwarnung und
    // Ruhefenster nennen deshalb denselben Fehlbetrag, und der gespielte Abend bestätigt ihn: Einen Cent darunter bleibt die
    // Rate oder die Steuer offen, genau darauf ist sie bezahlt. Vor einer Rate am nächsten Tag zählen auch die Steuern von
    // heute. Bis zum 23.12. verglichen Zeile und Kreditwarnung nur Rate und Steuern mit der Kasse (BP-071.10, BP-136.10).
    static void Ahead(){  // ↳ Prüft Ennos Lohn vor Rate und Steuern.
        var v=Valley.Create(263);v.F.Money=5_000;Good(v.SetTaxRule(true));  // ↳ Derselbe Hof wie in der Abendprobe.
        v.F.Stats["revenue"]=90;v.F.Stats["sold"]=Valley.SeasonedSales;  // ↳ Ein laufender Hof, „Heute am Hof“ nennt den Alltag.
        Good(v.SetMoneyRules(new(CreditRisk.Normal,true,false)));Until(v,57);var plain=ValleyStore.Encode(v);  // ↳ Kreditregeln ohne Sanierung, Stand ohne Kredit für die Steuerprobe.
        Good(v.AcceptFinance(v.FinancePlan(CreditAction.Borrow,20,2)));Until(v,58);  // ↳ Kleiner Kredit, erste Rate an Tag 64.
        static void File(Valley x){var y=x.PendingTaxYear!;y.Revenue=6_000;y.Sales=5_000;y.Expenses=2_500;y.Depreciation=400;Good(x.FileTaxReturn(x.TaxReturn()!));}  // ↳ Jahr 1 mit 3.100 € Gewinn, Nachzahlung an Tag 63.
        File(v);Until(v,63);Good(v.Engage("enno",Contract.Aushilfe));Good(v.BookShift("enno",63,1200,120));  // ↳ Enno arbeitet heute von 20 bis 22 Uhr.
        decimal rate=v.Bank.Loan!.Next.Total,wage=Valley.ShiftWage(v.Employee("enno")!.Rate,120);  // ↳ Rate morgen, Lohn heute Abend.
        Check(v.Bank.Loan.Due==64&&v.TaxTonight==214.64m&&v.RateOn(63)==0&&wage>0&&v.ForecastNight().Cost==0&&v.F.Tiles.All(t=>!v.Covered(t)),  // ↳ Ohne Kühlstrom und Police.
            $"Ausgangslage · Rate an Tag {v.Bank.Loan.Due} · Steuern {v.TaxTonight} · Lohn {wage}");  // ↳ Nennt die Lage im Fehlerfall.
        string later=$"Rate {Euro.Show(rate)} an Tag 64 fällig.",today=$"Rate {Euro.Show(rate)} heute fällig.";  // ↳ Anfang der Kreditwarnung vor und an der Fälligkeit.
        // Am Vortag: Lohn und Steuern von heute Abend gehen vor der Rate ab, die Kasse reicht für alles bis auf einen Cent.
        v.F.Money=rate+wage+214.64m-.01m;var step=v.NextStep();  // ↳ Ohne Lohn und Steuern reichte sie für die Rate.
        Check(step is {Stage:StartStage.Bank,Tool:"bank",Title:"Für die Rate fehlen 0,01 €"}&&v.CreditWarning(true)==later+" Nach den Zahlungen von heute Abend fehlen 0,01 €."&&  // ↳ Zeile und Warnung nennen denselben Cent.
            step.Detail.StartsWith(v.CreditWarning(true)!,StringComparison.Ordinal)&&v.NightBill(0)==null,  // ↳ Heute Abend sind Lohn und Steuern selbst gedeckt.
            "Rate morgen nach Lohn und Steuern · "+step.Title+" · "+v.CreditWarning(true));  // ↳ Nennt Zeile und Warnung im Fehlerfall.
        var poor=Reload(v);Dusk(poor);  // ↳ Der gespielte Abend: Lohn und Steuern gehen ab, für die Rate bleibt ein Cent zu wenig.
        Check(poor.F.Money==rate-.01m&&poor.Taxes!.Open.Count==0&&poor.NextStep().Title=="Für die Rate fehlen 0,01 €"&&  // ↳ Am Tag der Rate derselbe Cent.
            poor.CreditWarning(true)==today+" Es fehlen 0,01 €.","Am Tag der Rate · "+poor.CreditWarning(true));  // ↳ Ohne Zahlungen davor der bisherige Satz.
        Until(poor,65);Check(poor.Bank.Loan!.Due==64&&poor.F.Money==rate-.01m,"Rate bleibt offen");  // ↳ Die Bank bucht nur die ganze Rate.
        v.F.Money=rate+wage+214.64m;Check(v.NextStep().Tool is not ("bank" or "tax")&&v.CreditWarning(true)==later,"Genau gedeckt still · "+v.CreditWarning(true));  // ↳ Mit dem Cent kein Fehlbetrag.
        Dusk(v);Check(v.F.Money==rate&&v.Taxes!.Open.Count==0,"Lohn und Steuern bezahlt, die Rate bleibt in der Kasse");  // ↳ Die Rate folgt am Abend von Tag 64.
        // Am Tag der Rate: Enno arbeitet wieder abends, sein Lohn geht vor der Rate ab. Zeile, Warnung und Ruhefenster gleich.
        v.F.Money=5_000;Good(v.BookShift("enno",64,1200,120));v.F.Money=rate+wage-.01m;  // ↳ Buchen verlangt den Lohn in der Kasse, danach reicht sie ohne den Lohn genau.
        string night=$"Heute Abend bucht die Bank die Rate von {Euro.Show(rate)} ab. Nach den übrigen Zahlungen des Abends fehlen 0,01 €. Verkaufe vorher Ware, sonst bleibt die Rate offen.";  // ↳ Ruhefenster.
        Check(v.NextStep().Title=="Für die Rate fehlen 0,01 €"&&v.NightBill(v.ForecastNight().Cost)==night&&  // ↳ Zeile und Ruhefenster.
            v.CreditWarning(true)==today+" Nach den übrigen Zahlungen des Abends fehlen 0,01 €.",  // ↳ Dieselben Worte wie im Ruhefenster.
            "Lohn vor der Rate · "+v.NextStep().Title+" · "+v.CreditWarning(true));  // ↳ Nennt Zeile und Warnung im Fehlerfall.
        var late=Reload(v);Dusk(late);Check(late.Bank.Loan!.Due==64&&late.F.Money==rate-.01m,"Nach dem Lohn bleibt die Rate offen");  // ↳ Wie angekündigt.
        v.F.Money=rate+wage;Check(v.NextStep().Tool!="bank"&&v.CreditWarning(true)==today&&v.NightBill(0)==null,"Lohn und Rate gedeckt");  // ↳ Bis auf den Cent.
        Dusk(v);Check(v.Bank.Loan!.Due==71&&v.F.Money==0,"Lohn und Rate bezahlt");  // ↳ Die nächste Rate eine Woche später.
        // Steuern ohne Kredit: Der Lohn geht vor dem Finanzamt ab, die Zeile nennt ihn mit Betrag.
        var t=ValleyStore.Decode(plain);Until(t,58);File(t);Until(t,63);Good(t.Engage("enno",Contract.Aushilfe));Good(t.BookShift("enno",63,1200,120));  // ↳ Derselbe Hof ohne Kredit.
        t.F.Money=214.64m+wage-.01m;step=t.NextStep();  // ↳ Ohne den Lohn reichte die Kasse für die Nachzahlung.
        Check(step is {Stage:StartStage.Bank,Tool:"tax",Title:"Für die Steuern fehlen 0,01 €"}&&  // ↳ Fehlbetrag nach dem Lohn.
            step.Detail.StartsWith($"Heute Abend verlangt das Finanzamt 214,64 €. Davor gehen heute Abend {Euro.Show(wage)} für Löhne ab. Was offen bleibt",StringComparison.Ordinal)&&  // ↳ Nennt Betrag und Posten.
            t.NightBill(0)=="Heute Abend verlangt das Finanzamt 214,64 €. Nach den übrigen Zahlungen des Abends fehlen 0,01 €. Verkaufe vorher Ware, sonst fällt auf die Steuern Säumniszuschlag an.",  // ↳ Wie das Ruhefenster.
            "Steuern nach dem Lohn · "+step.Title+" · "+step.Detail);  // ↳ Nennt die Zeile im Fehlerfall.
        var owed=Reload(t);Dusk(owed);Check(owed.Taxes!.Open.Any(d=>d is {Kind:TaxClaim.Settlement,Amount:214.64m})&&owed.F.Money==214.64m-.01m,"Nachzahlung bleibt offen");  // ↳ Das Finanzamt nimmt nur den ganzen Betrag.
        t.F.Money=214.64m+wage;Check(t.NextStep().Tool!="tax"&&t.NightBill(0)==null,"Lohn und Steuern gedeckt");Dusk(t);Check(t.Taxes!.Open.Count==0&&t.F.Money==0,"Lohn und Steuern bezahlt");  // ↳ Bis auf den Cent.
        Console.WriteLine($"OK STEUERN ABENDFOLGE · Am Vortag der Rate zählt „Heute am Hof“ Ennos Lohn von {Euro.Show(wage)} und die Nachzahlung von 214,64 € vor der Rate von {Euro.Show(rate)}, ein Cent darunter „Für die Rate fehlen 0,01 €“ wie die Kreditwarnung, der gespielte Abend lässt die Rate offen, genau darauf bezahlt · "+  // ↳ Ergebnis der Probe.
            "am Tag der Rate nennen Zeile, Kreditwarnung und Ruhefenster nach dem Lohn denselben Cent · Steuern ohne Kredit ebenso, mit „Davor gehen heute Abend … für Löhne ab“");  // ↳ Fortsetzung.
    }  // ↳ Ende von Ahead

    // Eine verpasste Vertragsabholung kostet am Abend nach Löhnen und Kühlstrom eine Strafe, soweit die Kasse reicht, erst
    // danach folgen Police, Rate und Steuern (CloseDate, DealsAtDusk). „Heute am Hof“, Kreditwarnung und Ruhefenster rechnen
    // sie deshalb wie der Kopf der Hofkasse vor der Rate, der gespielte Abend bestätigt den Cent. Vor einem Kauf warnt der
    // Kostenhinweis zuerst vor offenen Löhnen, Hofrat und Nachtvorschau nennen sie. Allein warnt die Strafe nie, denn sie
    // nimmt nur, was in der Kasse ist. Bis zum 23.12. zählten Zeile, Kreditwarnung und Ruhefenster die Strafe nicht, und die
    // Hinweise vor einem Kauf kannten nur Steuern und Rate (BP-071.10, BP-131.01).
    static void Pickup(){  // ↳ Strafe und Lohn vor der Rate, in der Zeile und vor einem Kauf.
        var v=Valley.Create(263);v.F.Stats["revenue"]=90;v.F.Stats["sold"]=Valley.SeasonedSales;  // ↳ Ein laufender Hof wie in der Abendfolge.
        Good(v.SetMoneyRules(new(CreditRisk.Normal,true,false)));Good(v.AcceptFinance(v.FinancePlan(CreditAction.Borrow,24m,2)));  // ↳ Kleiner Kredit ohne Sanierung, erste Rate an Tag 8.
        Good(v.SignDeal(v.DealQuote("radish",new(2,4))));Until(v,8);  // ↳ Radieschen-Vertrag wie in der Probe der Hofkasse, im Haus liegt keine Ware.
        decimal rate=v.Bank.Loan!.Next.Total,fee=v.Deal!.Penalty;  // ↳ Rate und volle Strafe des heutigen Abends.
        Check(v.Bank.Loan.Due==8&&v.Deal.Next==8&&v.DealStock("radish",v.Deal.Grade)<v.Deal.Units&&fee>0&&v.ForecastNight().Cost==0&&v.TaxTonight==0,  // ↳ Ohne Ware, Kühlstrom und Steuern.
            $"Ausgangslage · Rate {rate} an Tag {v.Bank.Loan.Due} · Abholung an Tag {v.Deal.Next} · Strafe {fee}");  // ↳ Nennt die Lage im Fehlerfall.
        string today=$"Rate {Euro.Show(rate)} heute fällig.";  // ↳ Anfang der Kreditwarnung am Ratentag.
        // Am Abholabend mit Rate: Die Strafe geht vor der Rate ab, die Kasse reicht für alles bis auf einen Cent.
        v.F.Money=fee+rate-.01m;var step=v.NextStep();  // ↳ Ohne Strafe reichte die Kasse für die Rate.
        Check(v.EveningCosts(0)==(0m,0m,fee,0m)&&step is {Stage:StartStage.Bank,Tool:"bank",Title:"Für die Rate fehlen 0,01 €"}&&  // ↳ Die Strafe geht vor der Rate ab.
            v.CreditWarning(true)==today+" Nach den übrigen Zahlungen des Abends fehlen 0,01 €."&&step.Detail.StartsWith(v.CreditWarning(true)!,StringComparison.Ordinal)&&  // ↳ Dieselben Worte wie im Ruhefenster.
            v.NightBill(0)==$"Heute Abend bucht die Bank die Rate von {Euro.Show(rate)} ab. Nach den übrigen Zahlungen des Abends fehlen 0,01 €. Verkaufe vorher Ware, sonst bleibt die Rate offen.",  // ↳ Ruhefenster.
            "Strafe vor der Rate · "+step.Title+" · "+v.CreditWarning(true));  // ↳ Nennt Zeile und Warnung im Fehlerfall.
        var poor=Reload(v);Dusk(poor);Check(poor.Bank.Loan!.Due==8&&poor.F.Money==rate-.01m,"Nach der Strafe bleibt die Rate offen");  // ↳ Wie angekündigt.
        v.F.Money=fee+rate;Check(v.NextStep().Tool!="bank"&&v.CreditWarning(true)==today&&v.NightBill(0)==null,"Strafe und Rate gedeckt");  // ↳ Mit dem Cent kein Fehlbetrag.
        Check(v.SpendingRisk(0)==$"Danach {Euro.Show(fee+rate)}"&&v.SpendingRisk(.01m)=="Nächste Rate gefährdet",  // ↳ Vor einem Kauf zählt dieselbe Strafe.
            "Kostenhinweis nach der Strafe · "+v.SpendingRisk(.01m));  // ↳ Nennt den Hinweis im Fehlerfall.
        var paid=Reload(v);Dusk(paid);Check(paid.Bank.Loan!.Due==15&&paid.F.Money==0,"Strafe und Rate bezahlt");  // ↳ Die nächste Rate eine Woche später.
        // Allein warnt die Strafe nicht: Sie nimmt nur, was nach dem Kauf noch in der Kasse ist.
        var d=Valley.Create(263);Good(d.SignDeal(d.DealQuote("radish",new(2,4))));int pickup=d.Deal!.Next;Until(d,pickup);  // ↳ Derselbe Vertrag ohne Kredit, am ersten Abholabend.
        Check(d.Bank.Loan==null&&d.Deal is {} open&&open.Next==pickup&&d.EveningCosts(0).Penalty>0&&d.SpendingRisk(d.F.Money)=="Danach 0,00 €"&&  // ↳ Ohne Rate kein Hinweis.
            d.SpendingRisk(d.F.Money+.01m)=="Guthaben reicht nicht"&&d.NightBill(0)==null,"Strafe allein ohne Warnung · "+d.SpendingRisk(d.F.Money));  // ↳ Nur fehlendes Guthaben.
        // Offener Lohn vor einem Kauf: Kostenhinweis, Hofrat und Nachtvorschau nennen ihn vor der nächsten Rate.
        var w=Valley.Create(263);w.F.Money=5_000;Good(w.SetMoneyRules(new(CreditRisk.Normal,true,false)));Good(w.AcceptFinance(w.FinancePlan(CreditAction.Borrow,20,2)));  // ↳ Rate in einer Woche.
        Good(w.Engage("enno",Contract.Aushilfe));Good(w.BookShift("enno",w.F.Day,1200,120));  // ↳ Enno arbeitet heute von 20 bis 22 Uhr.
        decimal next=w.RequiredCash,wage=Valley.ShiftWage(w.Employee("enno")!.Rate,120);  // ↳ Nächste Rate und Lohn heute Abend.
        static Recommendation? Hint(Valley x,decimal spend)=>x.Counsel(spend).FirstOrDefault(r=>r.Title=="Budget vor dem Kauf");  // ↳ Der Hinweis des Hofrats zum Kauf.
        w.F.Money=wage+next+10;  // ↳ Lohn und Rate gedeckt, 10 € frei.
        Check(w.EveningCosts(0)==(wage,0m,0m,0m)&&w.Bank.Loan!.Due>w.F.Day&&w.TaxTonight==0&&w.ForecastNight().Cost==0&&  // ↳ Nur der Lohn geht heute Abend ab.
            w.SpendingRisk(10)==$"Danach {Euro.Show(wage+next)}"&&w.SpendingRisk(10.01m)=="Nächste Rate gefährdet"&&  // ↳ Danach die Rate wie bisher.
            w.SpendingRisk(next+10.01m)=="Löhne heute gefährdet"&&w.SpendingRisk(wage+next+10.01m)=="Guthaben reicht nicht",  // ↳ Zuerst der Lohn.
            $"Kostenhinweis mit Lohn {wage} · "+w.SpendingRisk(next+10.01m));  // ↳ Nennt den Hinweis im Fehlerfall.
        Check(Hint(w,10)==null&&Hint(w,10.01m) is {Effect:var effect}&&effect==$"Nach der nächsten Rate, den offenen Löhnen und geschätztem Kühlstrom blieben {Euro.Show(-.01m)}. Weitere Umsätze sind offen.",  // ↳ Der Hofrat nennt den Lohn.
            "Hofrat mit Lohn · "+Hint(w,10.01m)?.Effect);  // ↳ Nennt den Hinweis im Fehlerfall.
        Check(w.NightRest(0)=="Nach Strom, Löhnen und nächster Rate blieben 10,00 € ohne weitere Buchungen.","Nachtvorschau mit Lohn · "+w.NightRest(0));  // ↳ Der Lohn steht vor der Rate.
        var calm=Valley.Create(263);calm.F.Money=400;  // ↳ Ohne Kredit, Lohn und Steuern wie bisher.
        Check(calm.NightRest(0)=="Nach Strom und nächster Rate blieben 400,00 € ohne weitere Buchungen."&&calm.SpendingRisk(100)=="Danach 300,00 €","Ohne Posten wie bisher");  // ↳ Alte Texte unverändert.
        Console.WriteLine($"OK STEUERN ABHOLABEND · Am Ratentag nimmt eine verpasste Vertragsabholung {Euro.Show(fee)} Strafe vor der Rate von {Euro.Show(rate)}, ein Cent darunter nennen „Heute am Hof“, Kreditwarnung und Ruhefenster „fehlen 0,01 €“, "+  // ↳ Ergebnis der Probe.
            $"der gespielte Abend lässt die Rate offen, genau gedeckt zahlt er Strafe und Rate · ohne Kredit warnt die Strafe nie · Ennos Lohn von {Euro.Show(wage)} vor einem Kauf: „Löhne heute gefährdet“, danach die Rate, Hofrat und Nachtvorschau nennen ihn");  // ↳ Fortsetzung.
    }  // ↳ Ende von Pickup

    // Manipulierte Steuerbücher werden beim Speichern und Laden abgelehnt.
    static void Manipulated(){  // ↳ Prüft die Spielstandprüfung.
        var v=Valley.Create(263);v.F.Money=5_000;Good(v.SetTaxRule(true));Until(v,58);  // ↳ Jahr 1 abgeschlossen.
        var y1=Year(v,1);y1.Revenue=6_000;y1.Expenses=2_500;y1.Depreciation=400;  // ↳ Gewinn wie in der Rechenprobe.
        Good(v.FileTaxReturn(v.TaxReturn()!));Until(v,64);  // ↳ Bescheid und Nachzahlung.
        var b=v.Taxes!;y1=Year(v,1);var notice=y1.Notice!;decimal sales=y1.Sales;  // ↳ Gültiger Ausgangsstand.
        Check(b.Paid==214.64m,"Ausgangsstand bezahlt");  // ↳ Zahlung im Tagesbuch.
        (Action Break,Action Mend,string What)[] cases=[  // ↳ Je eine Manipulation mit Rücknahme.
            (()=>b.Paid+=.01m,()=>b.Paid-=.01m,"Zahlung ohne Tagesbuch"),  // ↳ Mehr gezahlt als gebucht.
            (()=>b.Refunded=1,()=>b.Refunded=0,"Erstattung ohne Tagesbuch"),  // ↳ Erstattung ohne Buchung.
            (()=>y1.Notice=notice with{Tax=notice.Tax-1},()=>y1.Notice=notice,"Bescheid mit falscher Steuer"),  // ↳ Bescheid passt nicht zur Rechnung.
            (()=>y1.Revenue+=1,()=>y1.Revenue-=1,"Jahressumme nach dem Bescheid"),  // ↳ Bescheid passt nicht mehr zum Jahr.
            (()=>y1.Filed=0,()=>y1.Filed=58,"Erklärter Bescheid ohne Abgabe"),  // ↳ Schätzung und Abgabe widersprechen sich.
            (()=>y1.Assessed=0,()=>y1.Assessed=58,"Bescheid ohne Tag"),  // ↳ Bescheid braucht seinen Tag.
            (()=>b.Counted=v.F.Day,()=>b.Counted=v.F.Day-2,"Gezählter Tag in der Zukunft"),  // ↳ Heute ist noch nicht abgeschlossen.
            (()=>b.Since=0,()=>b.Since=1,"Steuerbuch ohne Beginn"),  // ↳ Ohne Beginn kein Buch.
            (()=>b.Since=60,()=>b.Since=1,"Wiederbeginn mitten im laufenden Jahr"),  // ↳ Tage 57 bis 59 sind schon gezählt.
            (()=>b.Loss=-1,()=>b.Loss=0,"Negativer Verlustvortrag"),  // ↳ Nur Eurobeträge ab null.
            (()=>b.Open.Add(new(2,TaxClaim.Settlement,-5,70)),()=>b.Open.Clear(),"Negative Forderung"),  // ↳ Forderungen sind positiv.
            (()=>b.Open.Add(new(2,(TaxClaim)9,5,70)),()=>b.Open.Clear(),"Unbekannte Forderung"),  // ↳ Nur bekannte Arten.
            (()=>b.Open.AddRange(Enumerable.Range(0,TaxBook.Limit+1).Select(i=>new TaxDue(2,TaxClaim.Surcharge,1,64))),()=>b.Open.Clear(),"Zu viele Forderungen"),  // ↳ Begrenzte Liste.
            (()=>{b.Next=TaxTariff.Y2026 with{R4=.7m};b.NextFrom=3;},()=>{b.Next=null;b.NextFrom=0;},"Ungültiger angekündigter Tarif"),  // ↳ Tarife werden beim Laden geprüft.
            (()=>b.Next=TaxTariff.Y2026,()=>b.Next=null,"Ankündigung ohne Jahr"),  // ↳ Tarif und Jahr gehören zusammen.
            (()=>b.Source=new string('Q',81),()=>b.Source=null,"Zu lange Quelle"),  // ↳ Höchstens 80 Zeichen.
            (()=>y1.Sales=y1.Revenue+1,()=>y1.Sales=sales,"Verkäufe über den Einnahmen"),  // ↳ Verkäufe sind ein Teil der Einnahmen.
            (()=>b.Years.Reverse(),()=>b.Years.Reverse(),"Jahre ungeordnet"),  // ↳ Jahre stehen aufsteigend.
            (()=>v.S.Taxes=null,()=>v.S.Taxes=b,"Steuerzahlung ohne Steuerbuch"),  // ↳ Gebuchte Steuern brauchen ihr Buch.
        ];  // ↳ Ende der Fälle
        foreach(var (broken,mend,what) in cases){broken();Reject(v,what);mend();}  // ↳ Keiner dieser Stände darf gespeichert werden.
        var r=Reload(v);  // ↳ Der echte Stand bleibt gültig.
        Check(r.Taxes is {Paid:214.64m}&&Year(r,1).Notice==notice,"Gültiger Stand nach den Proben");  // ↳ Die Proben hinterlassen keine Spuren.
        Console.WriteLine($"OK STEUERN SPIELSTAND · {cases.Length} manipulierte Steuerbücher abgelehnt (Zahlungen und Erstattungen gegen Tagesbuch, Bescheid gegen Rechnung, Tage, Beträge, Forderungen, Tarife, Reihenfolge) · gültiges Steuerbuch lädt bytegleich");  // ↳ Beleg für den Prüflauf.
    }  // ↳ Ende von Manipulated

    // Ein gespielter Hof aus dem Bilanzversuch mit Steuerpflicht ab Tag 1: Jedes Steuerjahr stimmt Tag für Tag mit
    // Tagesbuch und Betriebsrechnung überein, Jahr 1 wird ohne Erklärung geschätzt, zwei geladene Kopien bleiben gleich.
    static void Farm(){  // ↳ Prüft einen gespielten Hof.
        Valley? played=null;  // ↳ Der Hof aus dem Versuch.
        BalanceTrials.Play(263,112,setup:x=>{played=x;Good(x.SetTaxRule(true));});  // ↳ Zwei Jahre mit Ausbau und Verkauf.
        var v=played!;var b=v.Taxes!;  // ↳ Hof und Steuerbuch nach dem Versuch.
        Check(v.F.Day==113&&b.Counted==111,"Zwei Jahre gespielt bis Tag "+v.F.Day);  // ↳ Gezählt bis vorgestern.
        var books=v.Books;  // ↳ Die Betriebsrechnung mit Abschreibung je Tag.
        foreach(var year in new[]{1,2}){  // ↳ Rechnet beide Jahre nach.
            decimal revenue=0,sales=0,expenses=0,wear=0;int days=0;  // ↳ Summen aus dem Tagesbuch.
            foreach(var report in v.F.Reports.Where(r=>r.Year==year&&r.Day<=b.Counted)){  // ↳ Jeder gezählte Tag des Jahres.
                var log=report.Log;var row=books.Days.Find(d=>d.Day==report.Day);  // ↳ Tagesbuch und Zeile der Betriebsrechnung.
                revenue+=log.Gain-log.Income.GetValueOrDefault(TaxBook.Refund);  // ↳ Einnahmen ohne Erstattung.
                sales+=log.Income.Where(p=>p.Key is "Markt" or "Direktverkauf" or "Lieferungen").Sum(p=>p.Value);  // ↳ Verkaufskonten.
                expenses+=Math.Max(0,log.Cost-log.Expense.GetValueOrDefault(TaxBook.Tax)-log.Expense.GetValueOrDefault(TaxBook.Charges)-(row?.Invested.Values.Sum()??0));  // ↳ Ausgaben ohne Steuern und Anschaffungen.
                wear+=(row?.Depreciation??0)+(row?.Disposal??0);days++;  // ↳ Abschreibung und Abgänge.
            }  // ↳ Ende der Tage
            var y=Year(v,year);  // ↳ Das Steuerjahr im Buch.
            Check(y.Days==days&&y.Revenue==revenue&&y.Sales==sales&&y.Expenses==expenses&&y.Depreciation==wear,  // ↳ Tag für Tag gleich.
                $"Jahr {year} · Buch {y.Days} Tage {y.Revenue}/{y.Expenses}/{y.Depreciation}, Tagesbuch {days} Tage {revenue}/{expenses}/{wear}");  // ↳ Nennt beide Seiten.
        }  // ↳ Ende der Jahre
        var y1=Year(v,1);  // ↳ Das erste Jahr.
        Check(y1.Days==56&&y1.Revenue>0&&y1.Notice is {Estimated:true}&&y1.Assessed==71,"Jahr 1 nach Fristende geschätzt");  // ↳ Niemand hat erklärt.
        decimal taxes=Booked(v,TaxBook.Tax,false)+Booked(v,TaxBook.Charges,false)-Booked(v,TaxBook.Refund,true);  // ↳ Steuern im Tagesbuch.
        Check(b.Paid-b.Refunded==taxes&&v.Earnings(112).Taxes==taxes&&TaxBook.Valid(v.S),"Steuern im Tagesbuch und in der Betriebsrechnung");  // ↳ Dieselbe Summe an allen Stellen.
        var a=Reload(v);var c=Reload(v);Until(a,120);Until(c,120);  // ↳ Zwei geladene Kopien spielen eine Woche weiter.
        Check(ValleyStore.Encode(a).SequenceEqual(ValleyStore.Encode(c)),"Zwei geladene Kopien gleich");  // ↳ Die Abendabrechnung ist bestimmt.
        Console.WriteLine($"OK STEUERN BETRIEB · Bilanzversuch Hof 263 über 112 Tage mit Steuerpflicht · Jahr 1 Gewinn {Euro.Show(y1.Profit)}, geschätzt {Euro.Show(y1.Notice!.Tax)} Steuer · beide Steuerjahre Tag für Tag gleich Tagesbuch und Betriebsrechnung · {Euro.Show(taxes)} Steuern in Tagesbuch, Steuerbuch und Steuerzeile · geladene Kopien gleich");  // ↳ Beleg für den Prüflauf.
    }  // ↳ Ende von Farm

    // Das Hilfethema der Steuerseite (BP-071.10): Weg in die Hofkasse, Schritte auf der Seite und Folgen mit den Sätzen
    // des Steuerbuchs, dazu ein Eintrag unter „Möglichkeiten am Hof“ auf jedem Hof. Bis zum 23.12. erklärte F1 dort den
    // Kredit, und der Wegweiser kannte die Steuern nicht.
    static void Guide(){  // ↳ Prüft Thema, Suchwörter und Eintrag.
        var e=Explanation.All["tax"];  // ↳ Das Thema der Steuerseite.
        Check(e.Path=="Öffne im Hofbuch die Hofkasse und wähle unter „Kassenstand“ die „Steuern“."&&  // ↳ Weg wie in der Spielprobe.
            e.Here.StartsWith("Im „Überblick“ beginnst oder beendest du die freiwillige Steuerpflicht",StringComparison.Ordinal)&&  // ↳ Erster Schritt auf der Seite.
            e.First=="bank"&&e.Second=="enterprise","Weg und Schritte der Steuerhilfe · "+e.Path);  // ↳ Querverweise zur Hofkasse und zur Betriebsrechnung.
        string[] rates=[$"Ab {TaxBook.PrepayFloor:0} € Jahressteuer",$"{TaxBook.Surcharge*100:0} % Säumniszuschlag",$"{(TaxBook.Estimate-1)*100:0} % Aufschlag"];  // ↳ Untergrenze der Vorauszahlung, Säumnis und Schätzung aus dem Steuerbuch.
        Check(rates.All(r=>e.Risk.Contains(r,StringComparison.Ordinal)),"Folgen mit den Sätzen des Steuerbuchs · "+e.Risk);  // ↳ Ändert sich ein Satz, fällt der alte Text auf.
        string[] words=["Steuererklärung","Finanzamt","Vorauszahlung","Säumniszuschlag","Bescheid"];  // ↳ Wörter, unter denen die Hilfe die Steuern findet.
        Check(words.All(w=>e.Index.Contains(DiscoverySearch.Normalize(w),StringComparison.Ordinal)),"Suchwörter der Steuerhilfe");  // ↳ Die Hilfesuche führt zu den Steuern.
        var taxed=Valley.Create(263);Good(taxed.SetTaxRule(true));  // ↳ Hof mit Steuerpflicht ab heute.
        foreach(var v in new[]{Valley.Create(263),Valley.NewFarm(263),taxed}){  // ↳ Älterer Hof, neuer Hof und Hof mit Regel.
            byte[] before=ValleyStore.Encode(v);  // ↳ Stand vor dem Lesen.
            Check(v.Possibilities().Single(o=>o.Key=="tax") is {Go:Destination.ShowTaxes,Ready:true,Area:GuideArea.Betrieb,Title:"Steuern auf den Hofgewinn",Link:"Steuern öffnen"},  // ↳ Offen, auch ohne Regel.
                "Eintrag der Steuern unter Möglichkeiten am Hof");  // ↳ Nennt den Schritt.
            Check(ValleyStore.Encode(v).SequenceEqual(before),"Lesen ändert den Hof nicht");  // ↳ Die Hilfe bucht nichts.
        }  // ↳ Ende der Höfe
        Console.WriteLine($"OK STEUERN WEGWEISER · Thema mit Weg in die Hofkasse unter „Kassenstand“, Schritten auf der Seite und Folgen mit {TaxBook.PrepayFloor:0} € Untergrenze der Vorauszahlung, {TaxBook.Surcharge*100:0} % Säumniszuschlag und {(TaxBook.Estimate-1)*100:0} % Schätzaufschlag · Suchwörter Steuererklärung, Finanzamt, Vorauszahlung, Säumniszuschlag und Bescheid · Eintrag „Steuern auf den Hofgewinn“ auf älterem und neuem Hof und mit Regel offen · Lesen ändert den Hof nicht");  // ↳ Beleg für den Prüflauf.
    }  // ↳ Ende von Guide

    // In der Sanierung nimmt die Bank jeden Abend nach Löhnen, Kühlstrom, Vertragsstrafe und Police die Hälfte über 8,00 €
    // (CloseLoan), das Finanzamt zahlt danach nur, was über 8,00 € bleibt (TaxEvening), und am letzten Abend ohne Rate endet
    // der Hof ohne einen Cent über dem Schutzbetrag (GiveUp). Ratenplan, „Heute am Hof“, Ruhefenster, Kostenhinweis, Hofrat,
    // Nachtvorschau und Betriebsregeln rechnen mit derselben Kasse, der gespielte Abend bestätigt den Cent. An gewöhnlichen
    // Abenden bindet die Sanierung vor einem Kauf kein Geld. Bis zum 23.12. versprach der Ratenplan am letzten Abend eine Rate
    // aus der Kasse vor dem Abend, Kostenhinweis und Hofrat warnten vor jeder Ausgabe mit der ganzen Restschuld als nächster
    // Rate an einem vergangenen Tag, und Ruhefenster und Zeile schwiegen zum letzten Abend und zum Schutzbetrag vor den
    // Steuern (BP-072.06, BP-071.10, BP-131.01, BP-079.01).
    static void Recovery(){  // ↳ Sanierungsabend mit Lohn, Steuern und Betriebsregel.
        var v=Valley.Create(263);v.F.Stats["revenue"]=90;v.F.Stats["sold"]=Valley.SeasonedSales;  // ↳ Ein laufender Hof wie in der Abendfolge.
        Good(v.SetMoneyRules(new(CreditRisk.Normal,true,true,true)));Good(v.AcceptFinance(v.FinancePlan(CreditAction.Borrow,25,2)));v.F.Money=1;  // ↳ Sanierung und Betriebsaufgabe, ohne Geld für die erste Rate.
        Until(v,20);decimal debt=v.Bank.Loan!.Balance;  // ↳ Sanierung seit Tag 15, ohne Rate endet der Hof an Tag 43.
        Check(v.Bank.Loan is {Crisis:15}&&v.ClosingDay()==43&&v.TaxTonight==0&&v.ForecastNight().Cost==0&&debt is >25 and <26,  // ↳ Ohne Steuern und Kühlstrom.
            $"Ausgangslage · Sanierung seit {v.Bank.Loan.Crisis} · Ende {v.ClosingDay()} · Restschuld {debt}");  // ↳ Nennt die Lage im Fehlerfall.
        // Gewöhnlicher Abend: Ein Kauf senkt nur die Rate, gefährdet ist nichts.
        var day=Reload(v);day.F.Money=100;  // ↳ Eine Kopie mit Geld, der Hof selbst bleibt bis zum letzten Abend ohne Rate.
        string plan=$"Sanierung · {Euro.Show(debt)} offen, die Bank nimmt jeden Abend die Hälfte über 8,00 €.";  // ↳ Statt „Nächste Rate an Tag 8“.
        Check(day.RequiredCash==0&&day.BoundCash==0&&day.SpendingRisk(80)=="Danach 20,00 €"&&day.Spending(80)=="Einmalig 80,00 € · danach 20,00 €. "+plan&&  // ↳ Kostenhinweis und Kosten und Folgen.
            day.Counsel(80).All(r=>r.Title!="Budget vor dem Kauf")&&day.NightBill(0)==null&&day.NextStep().Tool!="bank",  // ↳ Hofrat, Ruhefenster und Zeile still.
            "Gewöhnlicher Sanierungsabend ohne Bindung · "+day.SpendingRisk(80)+" · "+day.Spending(80));  // ↳ Nennt die Texte im Fehlerfall.
        string rest=$"Nach Strom und Sanierungsrate blieben {Euro.Show(100-debt)} ohne weitere Buchungen.";  // ↳ Die Hälfte über 8,00 € übersteigt die Restschuld, die Bank nimmt den Rest.
        Check(day.NightRest(0)==rest,"Nachtvorschau · "+day.NightRest(0));Dusk(day);  // ↳ Danach der gespielte Abend.
        Check(day.Bank.Loan==null&&day.F.Money==100-debt,"Der Abend tilgt den Rest wie angekündigt");  // ↳ Dieselbe Rechnung wie die Bank.
        // Letzter Abend: Enno arbeitet von 20 bis 22 Uhr, sein Lohn geht vor der Bank ab.
        Until(v,43);v.F.Money=5_000;Good(v.Engage("enno",Contract.Aushilfe));Good(v.BookShift("enno",43,1200,120));  // ↳ Buchen verlangt den Lohn in der Kasse.
        decimal wage=Valley.ShiftWage(v.Employee("enno")!.Rate,120);v.F.Money=Financing.ProtectedCash+wage;  // ↳ Nach dem Lohn bleiben genau 8,00 €, kein Cent Rate.
        var stage=v.Restructuring();var step=v.NextStep();var budget=v.Counsel(.01m).FirstOrDefault(r=>r.Title=="Budget vor dem Kauf");  // ↳ Ratenplan, Zeile und Hofrat.
        string bill="Heute ist der letzte Abend ohne Sanierungsrate, die Bank nimmt die Hälfte über 8,00 €. Nach den übrigen Zahlungen des Abends fehlen 0,01 €. Verkaufe vorher Ware, sonst endet der Hof.";  // ↳ Ruhefenster.
        Check(v.ClosingDay()==43&&wage>0&&stage is {Deadline:43,Payment:0,Shortfall:.01m,NewDeadline:43}&&  // ↳ Der Ratenplan rechnet nach dem Lohn.
            step is {Stage:StartStage.Bank,Tool:"bank",Title:"Für die Sanierungsrate fehlen 0,01 €"}&&  // ↳ „Heute am Hof“ mit demselben Cent.
            step.Detail==v.CreditWarning(true)+$" Davor gehen heute Abend {Euro.Show(wage)} für Löhne ab. Verkaufe Ware oder biete in der Hofkasse Bauteile an."&&  // ↳ Mit dem Lohn davor.
            v.NightBill(0)==bill&&v.SpendingRisk(.01m)=="Sanierungsrate heute Abend gefährdet"&&  // ↳ Ruhefenster und Kostenhinweis.
            v.NightRest(0)=="Nach Strom, Löhnen und Sanierungsrate blieben -0,01 € ohne weitere Buchungen."&&  // ↳ Nachtvorschau mit dem Fehlbetrag.
            budget?.Effect=="Nach der Sanierungsrate, den offenen Löhnen und geschätztem Kühlstrom blieben -0,02 €. Weitere Umsätze sind offen.",  // ↳ Hofrat vor einem Kauf über einen Cent.
            $"Letzter Abend nach dem Lohn · {stage} · {step.Title} · {step.Detail} · {v.NightBill(0)} · {v.NightRest(0)} · {budget?.Effect}");  // ↳ Nennt alle Texte im Fehlerfall.
        var end=Reload(v);Dusk(end);  // ↳ Der gespielte Abend mit derselben Kasse.
        Check(end.FarmClosed&&end.Bank.Closed==43&&end.F.Money==Financing.ProtectedCash,"Ohne Cent über 8,00 € endet der Hof");  // ↳ Wie angekündigt.
        // Betriebsregel: Eine Wasserlieferung, nach der der Cent fehlte, wird ein Vorschlag (BP-079.01).
        var held=Reload(v);var dry=held.S.Dry??=new DryLedger();dry.Rule=1;dry.Table=60;held.S.Water.Well=12m;  // ↳ Dem Brunnen fehlen Liter wie in der Probe der Betriebsregeln.
        Good(held.AddRule("well",70,1,"auto",RuleBook.MaxBudget));var quote=held.WaterOffer(held.WaterOffer(1).Room);  // ↳ Die Regel liefert selbst bis 200 €.
        held.F.Money=Financing.ProtectedCash+wage+quote.Cost;var wait=Reload(held);  // ↳ Mit der Lieferung blieben nach dem Lohn genau 8,00 €.
        string ask=$"Selbst ging es nicht: Heute Abend braucht die Kasse {Euro.Show(wage+8.01m)} für Löhne und Sanierung. Mit diesem Auftrag fehlten 0,01 €.";  // ↳ Grund in der Hofpost.
        Check(quote.Ok&&quote.Cost>0&&wait.CheckRules()==1&&wait.RuleOffers.SingleOrDefault() is {Action:"delivery"}&&wait.Notices.Any(n=>n.Text.EndsWith(ask,StringComparison.Ordinal))&&  // ↳ Nichts geliefert, nichts bezahlt.
            wait.F.Money==Financing.ProtectedCash+wage+quote.Cost,"Lieferung wartet auf den Cent · "+(wait.Notices.FirstOrDefault()?.Text??"keine Meldung"));  // ↳ Zeigt die Meldung, falls sie abweicht.
        held.F.Money+=.01m;Check(held.CheckRules()==1&&held.RuleLog.LastOrDefault() is {Act:"auto"} auto&&auto.Spent==quote.Cost&&held.F.Money==Financing.ProtectedCash+wage+.01m,"Mit dem Cent liefert die Regel selbst");  // ↳ Danach bleibt genau ein Cent Rate.
        // Ein Cent mehr: eine Rate von 0,01 €, das Ende rückt eine Woche weiter.
        v.F.Money+=.01m;  // ↳ Nach dem Lohn bleiben 8,01 €.
        Check(v.Restructuring() is {Payment:.01m,Shortfall:0,NewDeadline:50}&&v.NextStep().Tool!="bank"&&v.NightBill(0)==null&&  // ↳ Ratenplan, Zeile und Ruhefenster.
            v.NightRest(0)=="Nach Strom, Löhnen und Sanierungsrate blieben 8,00 € ohne weitere Buchungen.","Ein Cent reicht · "+v.NightRest(0));  // ↳ Nachtvorschau wie der Abend.
        Dusk(v);Check(!v.FarmClosed&&v.ClosingDay()==50&&v.F.Money==Financing.ProtectedCash,"Ein Cent Rate verschiebt das Ende auf Tag 50");  // ↳ Wie angekündigt.
        // Steuern in der Sanierung ohne Betriebsaufgabe: Die Bank nimmt zuerst ihre Hälfte, 8,00 € bleiben auch vor dem Finanzamt.
        var t=Valley.Create(263);t.F.Money=5_000;Good(t.SetTaxRule(true));t.F.Stats["revenue"]=90;t.F.Stats["sold"]=Valley.SeasonedSales;  // ↳ Steuerbuch und laufender Hof.
        Good(t.SetMoneyRules(new(CreditRisk.Normal,true,true)));Good(t.AcceptFinance(t.FinancePlan(CreditAction.Borrow,25,2)));t.F.Money=1;  // ↳ Sanierung ohne Betriebsaufgabe.
        Until(t,20);var calm=ValleyStore.Encode(t);t.S.Taxes!.Open.Add(new(t.F.Year,TaxClaim.Settlement,10m,t.F.Day));  // ↳ 10 € Abschlusszahlung heute, kleiner als die Restschuld.
        t.F.Money=27.99m;var due=t.NextStep();  // ↳ Mit 28,00 € reichte es: 10 € für die Bank, 10 € für das Finanzamt, 8 € geschützt.
        Check(t.ClosingDay()==0&&t.BoundCash==28&&t.SpendingRisk(0)=="Steuern heute Abend gefährdet"&&  // ↳ Bedarf und Kostenhinweis.
            t.NightBill(0)=="Heute Abend nimmt die Bank die Hälfte über 8,00 €, danach verlangt das Finanzamt 10,00 €. Es fehlen 0,01 €. Verkaufe vorher Ware, sonst fällt auf die Steuern Säumniszuschlag an."&&  // ↳ Ruhefenster.
            due is {Stage:StartStage.Bank,Tool:"tax",Title:"Für die Steuern fehlen 0,01 €"}&&  // ↳ „Heute am Hof“ mit demselben Cent.
            due.Detail.StartsWith("Heute Abend verlangt das Finanzamt 10,00 €. Vorher nimmt die Bank die Hälfte über 8,00 € als Sanierungsrate, und 8,00 € bleiben geschützt. Was offen bleibt",StringComparison.Ordinal)&&  // ↳ Erklärt den Bedarf.
            t.NightRest(0)=="Nach Strom, Steuern und Sanierungsrate blieben -0,01 € ohne weitere Buchungen.","Steuern in der Sanierung · "+t.NightBill(0)+" · "+due.Title+" · "+t.NightRest(0));  // ↳ Nachtvorschau.
        var open=Reload(t);Dusk(open);Check(open.Taxes!.Open.Sum(d=>d.Amount)==10&&open.F.Money==17.99m,"Ein Cent darunter bleiben die Steuern offen");  // ↳ Die Bank nimmt 10 €, für das Finanzamt bleibt zu wenig über 8,00 €.
        t.F.Money=28;Check(t.NightBill(0)==null&&t.NextStep().Tool!="tax"&&t.SpendingRisk(0)=="Danach 28,00 €","Genau gedeckt still");  // ↳ Bis auf den Cent.
        Dusk(t);Check(t.Taxes!.Open.Count==0&&t.F.Money==Financing.ProtectedCash,"Bank und Finanzamt bezahlt, 8,00 € bleiben");  // ↳ Wie angekündigt.
        // Steuern über der Restschuld: Die letzte Sanierungsrate tilgt den Rest, danach zahlt das Finanzamt aus der ganzen Kasse.
        var last=ValleyStore.Decode(calm);last.S.Taxes!.Open.Add(new(last.F.Year,TaxClaim.Settlement,30m,last.F.Day));  // ↳ 30 € Steuern bei 25,25 € Restschuld.
        decimal need=Math.Max(Financing.ProtectedCash+2*debt-.01m,debt+30);last.F.Money=need-.01m;  // ↳ Ein Cent unter dem Bedarf.
        Check(need==58.49m&&last.BoundCash==need&&last.NightBill(0)?.Contains("Es fehlen 0,01 €.",StringComparison.Ordinal)==true,"Bedarf nach der letzten Rate · "+last.NightBill(0));  // ↳ Weniger als 8 € und doppelte Steuern.
        var short_=Reload(last);Dusk(short_);Check(short_.Bank.Loan is {Crisis:15} &&short_.Taxes!.Open.Sum(d=>d.Amount)==30,"Ein Cent darunter bleibt ein Cent Schuld und die Steuern offen");  // ↳ Die Rate tilgt nicht ganz.
        last.F.Money=need;Check(last.NightBill(0)==null,"Genau der Bedarf");Dusk(last);  // ↳ Mit dem Cent tilgt die Rate den Rest.
        Check(last.Bank.Loan==null&&last.Taxes!.Open.Count==0&&last.F.Money==need-debt-30,"Sanierung abgeschlossen, Steuern aus der ganzen Kasse");  // ↳ Danach ist nichts mehr geschützt.
        Console.WriteLine($"OK STEUERN SANIERUNG · Gewöhnlicher Abend der Sanierung ohne gebundenes Geld vor einem Kauf, Kosten und Folgen mit „die Bank nimmt jeden Abend die Hälfte über 8,00 €“, Nachtvorschau wie der gespielte Abend · "+  // ↳ Eigene Zeile für den Nachweis.
            $"letzter Abend nach {Euro.Show(wage)} Lohn mit 8,00 € übrig: Ratenplan ohne Rate mit 0,01 € Fehlbetrag, „Heute am Hof“, Ruhefenster, Kostenhinweis, Hofrat und Nachtvorschau mit demselben Cent, der Abend beendet den Hof, ein Cent mehr verschiebt das Ende auf Tag 50, "+  // ↳ Fortsetzung.
            $"eine Wasserlieferung wartet um den Cent · 10,00 € Steuern mit 28,00 € Bedarf, 30,00 € nach der letzten Sanierungsrate mit {Euro.Show(need)}, je ein Cent darunter bleiben sie offen");  // ↳ Fortsetzung.
    }  // ↳ Ende von Recovery

    // Siebentageprognose in der Sanierung (BP-071.08, BP-072.06, BP-071.10). Sie zahlt Steuern Forderung für Forderung über
    // dem geschützten Betrag wie TaxEvening und nennt mit der Regel Betriebsaufgabe den Abend, an dem der Hof endet. Jeder
    // Fall wird danach Abend für Abend gespielt und mit dem Verlauf ohne Verkauf verglichen. Bis zum 23.12. zog die Prognose
    // dort alle Steuern ab, auch unter 8,00 €, und rechnete über das Ende des Hofs hinaus.
    static void RecoveryForecast(){  // ↳ Vier Steuerfälle und zwei Fälle der Betriebsaufgabe.
        static void Played(Valley v,MoneyForecast f,string what){  // ↳ Spielt die Abende einer Kopie und vergleicht Kasse, offene Steuern und Ende.
            var copy=Reload(v);  // ↳ Der geprüfte Hof bleibt unverändert.
            foreach(var d in f.Days){  // ↳ Jeder Abend der Prognose.
                Dusk(copy);decimal open=copy.Taxes?.Open.Sum(x=>x.Amount)??0;  // ↳ Der gespielte Abend und was danach beim Finanzamt offen ist.
                Check(copy.F.Money==d.Low&&(copy.FarmClosed||open==d.TaxOpen)&&copy.FarmClosed==(f.Closing==d.Day),  // ↳ Kasse, Steuern und Ende wie vorhergesagt.
                    $"{what} · Tag {d.Day} gespielt {copy.F.Money} offen {open} Ende {copy.Bank.Closed}, vorhergesagt {d.Low} offen {d.TaxOpen} Ende {f.Closing}");  // ↳ Nennt die Abweichung.
                if(copy.FarmClosed)return;  // ↳ Danach steht die Zeit still.
            }  // ↳ Ende der Abende
        }  // ↳ Ende von Played
        var t=Valley.Create(263);t.F.Money=5_000;Good(t.SetTaxRule(true));t.F.Stats["revenue"]=90;t.F.Stats["sold"]=Valley.SeasonedSales;  // ↳ Steuerbuch und laufender Hof wie in Recovery.
        Good(t.SetMoneyRules(new(CreditRisk.Normal,true,true)));Good(t.AcceptFinance(t.FinancePlan(CreditAction.Borrow,25,2)));t.F.Money=1;  // ↳ Sanierung ohne Betriebsaufgabe.
        Until(t,20);var calm=ValleyStore.Encode(t);  // ↳ Tag 20 mit 25,25 € Restschuld als Ausgang.
        Valley Taxed(decimal cash,params (int Ago,decimal Amount)[] claims){  // ↳ Kopie mit Forderungen, die vor Ago Tagen fällig wurden.
            var v=ValleyStore.Decode(calm);foreach(var c in claims)v.S.Taxes!.Open.Add(new(v.F.Year,TaxClaim.Settlement,c.Amount,v.F.Day-c.Ago));v.F.Money=cash;return v;  // ↳ Wie RuleTests.Tonight.
        }  // ↳ Ende von Taxed
        // 10 € Steuern mit 15 €: Die Bank nimmt 3,50 €, für das Finanzamt bleibt zu wenig über 8,00 €.
        var open=Taxed(15,(0,10m));var f=open.Forecast();  // ↳ Die ganze Woche bleiben die Steuern offen.
        Check(f.Days[0] is {Tax:0,TaxOpen:10,Low:11.50m}&&f.Taxes==0&&f.TaxBacklog?.Day==20&&f.Days.All(d=>d.TaxOpen==10)&&  // ↳ Ohne Abzug unter den Schutzbetrag.
            open.ExplainForecast(f).Contains("Ohne Verkäufe bleiben am Abend von Tag 20 Steuern von 10,00 € offen. In der Sanierung nimmt die Bank zuerst die Hälfte über 8,00 €, und 8,00 € bleiben auch vor dem Finanzamt geschützt. Auf offene Steuern erhebt das Finanzamt Säumniszuschlag."),  // ↳ Der Satz dazu.
            "Prognose mit offenen Steuern · "+string.Join(" / ",f.Days.Select(d=>$"{d.Tax}+{d.TaxOpen}:{d.Low}")));  // ↳ Zeigt den Verlauf.
        Played(open,f,"Steuern offen");  // ↳ Der Abend lässt sie ebenso offen.
        // 3 € von gestern und 10 € von heute mit 24 €: Die ältere Forderung passt, die zweite nicht mehr.
        var part=Taxed(24,(1,3m),(0,10m));f=part.Forecast();  // ↳ Forderung für Forderung wie TaxEvening.
        Check(f.Days[0] is {Tax:3,TaxOpen:10,Low:13}&&f.Taxes==3,"Prognose mit einer bezahlten Forderung · "+string.Join(" / ",f.Days.Select(d=>$"{d.Tax}+{d.TaxOpen}:{d.Low}")));  // ↳ 16 € nach der Rate, 3 € passen, 10 € nicht.
        Played(part,f,"Eine von zwei Forderungen");  // ↳ Wie gespielt.
        // 30 € Steuern bei 25,25 € Restschuld: Genau mit dem Bedarf tilgt die Rate den Rest, ein Cent darunter zahlt erst der nächste Abend.
        var whole=Taxed(58.49m,(0,30m));f=whole.Forecast();  // ↳ Danach zahlt die ganze Kasse.
        Check(f.Days[0] is {Tax:30,TaxOpen:0,Low:3.24m}&&f.TaxBacklog==null,"Prognose mit dem Bedarf · "+string.Join(" / ",f.Days.Select(d=>$"{d.Tax}+{d.TaxOpen}:{d.Low}")));  // ↳ Bank und Finanzamt am selben Abend.
        Played(whole,f,"Genau der Bedarf");  // ↳ Wie gespielt.
        var later=Taxed(58.48m,(0,30m));f=later.Forecast();  // ↳ Ein Cent darunter bleibt ein Cent Schuld.
        Check(f.Days[0] is {Tax:0,TaxOpen:30,Low:33.24m}&&f.Days[1] is {Instalment:.01m,Tax:30,TaxOpen:0,Low:3.23m},"Prognose mit der letzten Rate am nächsten Abend · "+string.Join(" / ",f.Days.Select(d=>$"{d.Instalment}/{d.Tax}+{d.TaxOpen}:{d.Low}")));  // ↳ Nach dem letzten Cent zahlt das Finanzamt.
        Played(later,f,"Ein Cent unter dem Bedarf");  // ↳ Wie gespielt.
        // Betriebsaufgabe: Mit 1 € fließt keine Rate, der Hof endet an Tag 43. Mit 30 € fließt jeden Abend eine.
        var v=Valley.Create(263);v.F.Stats["revenue"]=90;v.F.Stats["sold"]=Valley.SeasonedSales;  // ↳ Laufender Hof wie in Recovery.
        Good(v.SetMoneyRules(new(CreditRisk.Normal,true,true,true)));Good(v.AcceptFinance(v.FinancePlan(CreditAction.Borrow,25,2)));v.F.Money=1;  // ↳ Mit Betriebsaufgabe.
        Until(v,37);f=v.Forecast();var buy=v.AfterExpense(.5m);  // ↳ Die letzten sieben Abende.
        Check(v.ClosingDay()==43&&f is {Closing:43,ClosingAfterSale:43,Last:43}&&buy is {Closing:43}&&  // ↳ Ohne und mit Verkauf, ohne Lager dasselbe Ende.
            v.ExplainForecast(f).Contains("Ohne Verkäufe endet der Hof am Abend von Tag 43, weil dann eine ganze Woche keine Sanierungsrate geflossen ist."),  // ↳ Wie Ratenplan und Hofkasse.
            "Prognose mit dem Ende des Hofs · "+string.Join(" · ",v.ExplainForecast(f)));  // ↳ Zeigt die Sätze.
        Played(v,f,"Ende des Hofs");  // ↳ Der Abend beendet den Hof.
        Check(v.Overview().Single(x=>x.Key=="cash") is {Level:3,Cause:"Ohne Verkäufe endet der Hof am Abend von Tag 43, weil eine ganze Woche keine Sanierungsrate fließt."}&&  // ↳ Betriebsübersicht.
            v.Possibilities().Single(x=>x.Key=="enterprise").Detail.Contains("Ohne Verkauf endet der Hof am Abend von Tag 43. ",StringComparison.Ordinal),  // ↳ Eintrag unter „Möglichkeiten am Hof“.
            "Übersicht und Möglichkeiten mit dem Ende des Hofs · "+v.Overview().Single(x=>x.Key=="cash").Cause);  // ↳ Zeigt die Zeile.
        // Mit Ware im Lager rechnet der Verlauf mit Verkauf eine eigene Rate. Sechs Äpfel retten den Hof, ein Apfel nicht.
        Valley Apples(int n,decimal cash){var a=Reload(v);a.F.Money=cash;a.S.Lots.Add(new(a.F.Next++,"apple",1,n,a.F.Day,a.F.Day+Valley.ShelfLife("apple")-1));return a;}  // ↳ Wie ContentTests, nur für die Rechnung.
        var six=Apples(6,1);f=six.Forecast();  // ↳ Mit Verkauf fließt am ersten Abend eine Rate.
        Check(f is {Closing:43,ClosingAfterSale:0}&&f.Stock>0&&f.Days[0].High<f.Cash+f.Stock&&  // ↳ Die Bank nimmt die Hälfte über 8,00 €.
            six.ExplainForecast(f).Contains("Ohne Verkäufe endet der Hof am Abend von Tag 43, weil dann eine ganze Woche keine Sanierungsrate geflossen ist. Verkaufst du Lager und Ernte zum heutigen Marktpreis, fließt eine Rate und der Hof bleibt.")&&  // ↳ Rettung durch Verkauf.
            six.ExplainForecast(f).Any(x=>x.StartsWith("Im Lager liegen 6 Stück.",StringComparison.Ordinal)),  // ↳ Mehrzahl beim Lager.
            $"Verkauf rettet den Hof · Lager {f.Stock} · "+string.Join(" · ",six.ExplainForecast(f)));  // ↳ Zeigt die Sätze.
        var single=Apples(1,0);f=single.Forecast();  // ↳ Ein Apfel bringt die leere Kasse nicht über 8,00 €.
        Check(f is {Closing:43,ClosingAfterSale:43}&&f.Stock>0&&f.Cash+f.Stock<=Financing.ProtectedCash&&  // ↳ Auch mit Verkauf keine Rate.
            single.ExplainForecast(f).Contains("Ohne Verkäufe endet der Hof am Abend von Tag 43, weil dann eine ganze Woche keine Sanierungsrate geflossen ist. Auch mit dem Verkauf von Lager und Ernte endet er am Abend von Tag 43.")&&  // ↳ Ebenso verloren.
            single.ExplainForecast(f).Any(x=>x.StartsWith("Im Lager liegt 1 Stück.",StringComparison.Ordinal)),  // ↳ Einzahl beim Lager (BP-105.06).
            $"Verkauf reicht nicht · Lager {f.Stock} · "+string.Join(" · ",single.ExplainForecast(f)));  // ↳ Zeigt die Sätze.
        v.F.Money=30;f=v.Forecast();  // ↳ Mit Geld fließt jeden Abend eine Rate.
        Check(f is {Closing:0,ClosingAfterSale:0}&&!v.ExplainForecast(f).Any(x=>x.Contains("endet der Hof",StringComparison.Ordinal))&&  // ↳ Jede Rate schiebt das Ende.
            !v.Overview().Single(x=>x.Key=="cash").Cause.Contains("endet",StringComparison.Ordinal)&&!v.Possibilities().Single(x=>x.Key=="enterprise").Detail.Contains("endet",StringComparison.Ordinal),"Prognose ohne Ende mit Raten");  // ↳ Auch Übersicht und Möglichkeiten.
        Played(v,f,"Raten jeden Abend");  // ↳ Wie gespielt.
        Console.WriteLine("OK STEUERN PROGNOSE SANIERUNG · Siebentageprognose in der Sanierung wie die gespielten Abende: 10,00 € Steuern bleiben bei 15,00 € offen, von 3,00 € und 10,00 € bei 24,00 € nur die ältere bezahlt, "+  // ↳ Eigene Zeile für den Nachweis.
            "30,00 € mit 58,49 € am selben Abend und mit einem Cent weniger nach der letzten Rate am nächsten · mit Betriebsaufgabe endet der Hof an Tag 43 ohne Rate wie vorhergesagt, "+  // ↳ Fortsetzung.
            "sechs Äpfel im Lager („Im Lager liegen 6 Stück.“) retten ihn mit Verkauf, ein Apfel bei leerer Kasse („Im Lager liegt 1 Stück.“) nicht, mit 30,00 € fließt jeden Abend eine");  // ↳ Fortsetzung.
    }  // ↳ Ende von RecoveryForecast
}  // ↳ Ende von TaxTests
