using System.Text.Json.Serialization;  // ↳ Importiert System.Text.Json.Serialization
using Bloom;  // ↳ Importiert Bloom
using static Bloom.Result;  // ↳ Importiert Bloom.Result
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public enum CreditRisk { Off, Gentle, Normal, Strict }  // ↳ Definiert die Aufzählung CreditRisk
public enum CreditAction { Borrow, Instalment, Settle, Defer, Extend }  // ↳ Definiert die Aufzählung CreditAction
// Closure is the optional end of a farm that stays unable to pay during recovery.
public sealed record MoneyRules(CreditRisk Risk=CreditRisk.Off,bool Aid=true,bool Insolvency=false,  // ↳ Definiert den Datensatz MoneyRules
    [property:JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] bool Closure=false)  // ↳ Übernimmt Closure vom Typ bool
{  // ↳ Beginn von MoneyRules
    // Game weeks. These are explicit balancing parameters, not real bank rates.
    public decimal Rate=>Risk switch {CreditRisk.Gentle=>.005m,CreditRisk.Normal=>.01m,CreditRisk.Strict=>.02m,_=>0};  // ↳ Rate liefert den passenden Fall für Risk
    public decimal BaseLimit=>Risk switch {CreditRisk.Gentle=>45,CreditRisk.Normal=>25,CreditRisk.Strict=>15,_=>0};  // ↳ BaseLimit liefert den passenden Fall für Risk
}  // ↳ Ende von MoneyRules

public readonly record struct DueAmount(int Day,decimal Principal,decimal Interest)  // ↳ Definiert den Datensatz DueAmount
{  // ↳ Beginn von DueAmount
    public decimal Total=>Principal+Interest;  // ↳ Total liefert Principal+Interest
}  // ↳ Ende von DueAmount

public sealed record FarmLoan(int Start,int Due,decimal Original,decimal Principal,int Weeks,decimal Rate,  // ↳ Definiert den Datensatz FarmLoan
    decimal Carry=0,bool Deferred=false,bool Rescheduled=false,int Crisis=0)  // ↳ Übernimmt Carry vom Typ decimal
{  // ↳ Beginn von FarmLoan
    public decimal Charge=>Carry+(Crisis==0?Euro.Round(Principal*Rate):0);  // ↳ Charge liefert Carry+(Crisis==0?Euro.Round(Principal*Rate…
    public DueAmount Next=>new(Due,Weeks==1?Principal:Euro.Round(Principal/Weeks),Charge);  // ↳ Next liefert eine neue Instanz mit (Due,Weeks==1?Principal:Euro.Round…
    public decimal Balance=>Principal+Charge;  // ↳ Balance liefert Principal+Charge
    public FarmLoan? Advance(int day)=>Weeks==1?null:this with{  // ↳ Advance liefert je nach Weeks==1 entweder null oder this with{…
        Principal=Principal-Next.Principal,Weeks=Weeks-1,Due=Math.Max(day,Due)+7,Carry=0};  // ↳ Setzt Principal auf Principal-Next.Principal
    public IEnumerable<DueAmount> Schedule(int asOf=0){  // ↳ Definiert Schedule mit Rückgabetyp IEnumerable<DueAmount>
        for(FarmLoan? loan=this;loan!=null;loan=loan.Advance(Math.Max(asOf,loan.Due)))yield return loan.Next;  // ↳ Wiederholt den Schritt, solange loan!=null
    }  // ↳ Ende von Schedule
    public bool Valid(MoneyRules rules,int day){  // ↳ Definiert Valid mit Rückgabetyp bool
        if(rules.Risk==CreditRisk.Off||Rate!=rules.Rate||Start<1||Start>day||Due<Start+7||  // ↳ Liefert false, falls rules.Risk==CreditRisk.Off||Rate!=rules…
            Due>day+(Deferred?14:7)||Deferred&&Due<Start+14||Original is <5 or >200||!Euro.Valid(Original)||Principal<=0||Principal>Original||  // ↳ Verknüpft die Teilausdrücke mit >
            !Euro.Valid(Principal)||Weeks<1||Weeks>(Rescheduled?16:8)||!Euro.Valid(Carry)||  // ↳ Ergänzt die Bedingung rules.Risk==CreditRisk.Off||Rate!=rules…
            Carry>Euro.Round(Original*Rate)*2||(Deferred||Rescheduled)&&!rules.Aid)return false;  // ↳ Verknüpft die Teilausdrücke mit >
        if(Crisis!=0)return rules.Insolvency&&Crisis==Due+7&&Crisis<day&&Weeks==1;  // ↳ Liefert rules.Insolvency&&Crisis==Due…, falls Crisis!=0
        return (Carry==0||Deferred&&Carry==Euro.Round(Principal*Rate))&&  // ↳ Liefert (Carry==0||Deferred&&Carry==Euro.Round…
            (!rules.Insolvency||day<=Due+7)&&Next.Principal>0;  // ↳ Vervollständigt den Rückgabewert von Valid
    }  // ↳ Ende von Valid
}  // ↳ Ende von FarmLoan

// One finite village credit fund. Only actually paid interest replenishes it.
// Lifetime counters reconcile to the rolling journal even after individual days expire.
public sealed record Financing(MoneyRules Rules,FarmLoan? Loan=null,int NextApplication=0,  // ↳ Definiert den Datensatz Financing
    decimal Drawn=0,decimal Repaid=0,decimal Interest=0,int Cases=0,  // ↳ Übernimmt Drawn vom Typ decimal
    [property:JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] int Closed=0)  // ↳ Übernimmt Closed vom Typ int
{  // ↳ Beginn von Financing
    public const decimal Initial=200;  // ↳ Initialisiert Initial mit 200
    public const decimal ProtectedCash=8;  // ↳ Initialisiert ProtectedCash mit 8
    // With the closure rule: four weeks of recovery, then a full week without any payment ends the farm.
    public const int Recovery=28,Silence=7;  // ↳ Legt Recovery, Silence vom Typ int an
    public decimal Funds=>Initial-Drawn+Repaid+Interest;  // ↳ Funds liefert Initial-Drawn+Repaid+Interest
    public static bool Valid(State state){  // ↳ Definiert Valid mit Rückgabetyp bool
        var f=state.Farm;  // ↳ Initialisiert f mit state.Farm
        var bank=state.Finance;  // ↳ Initialisiert bank mit state.Finance
        if(bank!=null&&(bank.Rules==null||!Enum.IsDefined(bank.Rules.Risk)||bank.Rules.Closure&&!bank.Rules.Insolvency||  // ↳ Liefert false, falls bank!=null&&(bank.Rules==null||!Enum…
            bank.Closed<0||bank.Closed>f.Day||bank.Closed>0&&(!bank.Rules.Closure||bank.Loan is not {Crisis:>0} open||bank.Closed<open.Crisis+Recovery)||  // ↳ Verknüpft die Teilausdrücke mit <
            bank.Cases<0||bank.Cases>f.Day||bank.NextApplication<0||bank.NextApplication>f.Day+28||  // ↳ Verknüpft die Teilausdrücke mit <
            !Euro.Valid(bank.Drawn)||!Euro.Valid(bank.Repaid)||!Euro.Valid(bank.Interest)||  // ↳ Ergänzt die Bedingung bank!=null&&(bank.Rules==null||!Enum…
            bank.Drawn-bank.Repaid!=(bank.Loan?.Principal??0)||bank.Funds<0||  // ↳ Verknüpft die Teilausdrücke mit !=
            bank.Loan is {} loan&&(!loan.Valid(bank.Rules,f.Day)||loan.Original>bank.Drawn||  // ↳ Verknüpft die Teilausdrücke mit &&
             loan.Start<bank.NextApplication||loan.Crisis>0&&bank.Cases==0)))return false;  // ↳ Verknüpft die Teilausdrücke mit <
        decimal draws=bank?.Drawn??0,repaid=bank?.Repaid??0,interest=bank?.Interest??0;  // ↳ Legt draws, repaid, interest vom Typ decimal an
        for(int i=f.Reports.Count;i>=0;i--){  // ↳ Wiederholt den Schritt, solange i>=0
            var log=i==f.Reports.Count?f.Log:f.Reports[i].Log;  // ↳ Initialisiert log mit je nach i==f.Reports.Count entweder f.Log oder f.Reports[i].Log
            if(log.Borrowed is <0 or >200||log.Repaid is <0 or >200||  // ↳ Liefert false, falls log.Borrowed is <0 or >200||log.Repaid…
               !Euro.Valid(log.Borrowed)||!Euro.Valid(log.Repaid))return false;  // ↳ Ergänzt die Bedingung log.Borrowed is <0 or >200||log.Repaid is…
            decimal paid=log.Expense.GetValueOrDefault("Kreditzinsen");  // ↳ Initialisiert paid mit log.Expense.GetValueOrDefault…
            if(paid>12)return false;  // ↳ Liefert false, falls paid>12
            draws-=log.Borrowed;repaid-=log.Repaid;interest-=paid;  // ↳ Zieht log.Borrowed von draws ab
            if(draws<0||repaid<0||interest<0||draws-repaid is <0 or >200)return false;  // ↳ Liefert false, falls draws<0||repaid<0||interest<0||draws-rep…
        }  // ↳ Ende von Zählschleife
        return f.Day>113||draws==0&&repaid==0&&interest==0;  // ↳ Liefert f.Day>113||draws==0&&repaid==0&&interest=…
    }  // ↳ Ende von Valid
}  // ↳ Ende von Financing

public sealed record RecoveryStep(int Deadline,decimal Cash,decimal Shortfall,decimal Payment,decimal Outstanding,int? NewDeadline);  // ↳ Bedingte Abendvorschau ohne Zusage oder neue Zahlung.
public sealed record ClosingStatement(int Day,int Since,decimal? Revenue,decimal? Expense,decimal? Cash,decimal Interest,BalanceSheet Balance,IReadOnlyList<ChronicleLine> History);  // ↳ Tagesschluss und eingefrorener Buchstand ohne veränderliche Spielobjekte.
public sealed record CreditPlan(CreditAction Action,int Day,decimal Cash,Financing Before,Financing After,  // ↳ Definiert den Datensatz CreditPlan
    decimal Principal,decimal Charge,string Reason)  // ↳ Übernimmt Principal vom Typ decimal
{  // ↳ Beginn von CreditPlan
    public bool Ok=>Reason=="";  // ↳ Ok liefert Reason==""
    public decimal AfterCash=>Cash+Principal-Charge;  // ↳ AfterCash liefert Cash+Principal-Charge
    public decimal FutureInterest=>After.Loan?.Schedule().Sum(p=>p.Interest)??0;  // ↳ FutureInterest liefert After.Loan?.Schedule… oder ersatzweise 0
}  // ↳ Ende von CreditPlan

public sealed partial class Valley  // ↳ Definiert die Klasse Valley
{  // ↳ Beginn von Valley
    static readonly Financing NoCredit=new(new());  // ↳ Initialisiert NoCredit mit eine neue Instanz mit (new())
    public Financing Bank=>S.Finance??NoCredit;  // ↳ Bank liefert S.Finance oder ersatzweise NoCredit
    public Result SetMoneyRules(MoneyRules rules){  // ↳ Definiert SetMoneyRules mit Rückgabetyp Result
        if(rules==null||!Enum.IsDefined(rules.Risk))return No("Wähle ein gültiges Risikoprofil.");  // ↳ Meldet die Ablehnung „Wähle ein gültiges Risikoprofil.“, falls rules==null||!Enum.IsDefined(rules.Risk)
        if(rules.Closure&&!rules.Insolvency)return No("Die Betriebsaufgabe setzt das Verfahren bei Zahlungsunfähigkeit voraus.");  // ↳ Ruft No auf, falls rules.Closure&&!rules.Insolvency
        if(Bank.Loan!=null)return No("Der laufende Vertrag behält seine Regeln bis zur Rückzahlung.");  // ↳ Ruft No auf, falls Bank.Loan!=null
        if(Bank.Rules==rules)return No("Die Einstellungen sind bereits aktiv.");  // ↳ Meldet die Ablehnung „Die Einstellungen sind bereits aktiv.“, falls Bank.Rules==rules
        S.Finance=Bank with{Rules=rules};Revision++;  // ↳ Setzt S.Finance auf eine Kopie von Bank mit angepassten Werten
        return Yes(rules.Risk==CreditRisk.Off?"Kreditaufnahme aus.":"Rahmen der Hofkasse angepasst.");  // ↳ Ruft Yes auf
    }  // ↳ Ende von SetMoneyRules

    public decimal CreditLimit(){  // ↳ Definiert CreditLimit mit Rückgabetyp decimal
        var bank=Bank;  // ↳ Initialisiert bank mit Bank
        if(bank.Rules.Risk==CreditRisk.Off)return 0;  // ↳ Liefert 0, falls bank.Rules.Risk==CreditRisk.Off
        decimal sales=F.Reports.TakeLast(14).Sum(r=>  // ↳ Initialisiert sales mit die Summe für F.Reports.TakeLast(14)
            r.Log.Income.GetValueOrDefault("Markt")+r.Log.Income.GetValueOrDefault("Direktverkauf")+  // ↳ Verknüpft die Teilausdrücke mit +
            r.Log.Income.GetValueOrDefault("Lieferungen"));  // ↳ Ruft r.Log.Income.GetValueOrDefault mit "Lieferungen" auf
        return Math.Min(Math.Min(bank.Funds,200),bank.Rules.BaseLimit+Euro.Round(sales/2));  // ↳ Liefert den kleineren Wert aus (Math.Min(bank.Funds,200),bank.Rules…
    }  // ↳ Ende von CreditLimit

    public CreditPlan FinancePlan(CreditAction action,decimal amount=0,int weeks=0){  // ↳ Definiert FinancePlan mit Rückgabetyp CreditPlan
        var bank=Bank;  // ↳ Initialisiert bank mit Bank
        int day=F.Day;  // ↳ Initialisiert day mit F.Day
        CreditPlan Plan(Financing after,decimal principal=0,decimal charge=0,string error="")=>  // ↳ Definiert die lokale Funktion Plan
            new(action,day,F.Money,bank,after,principal,charge,error);  // ↳ Ergänzt die Deklaration von Plan
        CreditPlan Locked(string reason)=>Plan(bank,error:reason);  // ↳ Definiert die lokale Funktion Locked
        if(action==CreditAction.Borrow){  // ↳ Führt den Zweig aus, wenn action==CreditAction.Borrow
            if(bank.Loan!=null)return Locked("Tilge zuerst den laufenden Kredit.");  // ↳ Liefert Locked("Tilge zuerst den laufenden Kredit…, falls bank.Loan!=null
            if(bank.Rules.Risk==CreditRisk.Off)return Locked("Wähle unter Regeln ein Kreditprofil.");  // ↳ Liefert Locked("Wähle unter Regeln ein…, falls bank.Rules.Risk==CreditRisk.Off
            if(bank.NextApplication>day)return Locked($"Neuer Antrag ab Tag {bank.NextApplication}.");  // ↳ Liefert Locked($"Neuer Antrag ab Tag {bank…, falls bank.NextApplication>day
            if(weeks is not (2 or 4 or 8))return Locked("Wähle 2, 4 oder 8 Wochen.");  // ↳ Liefert Locked("Wähle 2, 4 oder 8 Wochen."), falls weeks is not (2 or 4 or 8)
            if(!Measures.Fits(amount,Unit.Euro,5,CreditLimit()))return Locked($"Erlaubt sind 5,00 € bis {Euro.Show(CreditLimit())}.");  // ↳ Liefert Locked($"Erlaubt sind 5,00 € bis {Euro…, falls !Measures.Fits(amount,Unit.Euro,5…
            if(!Euro.Valid(F.Money+amount)||!Euro.Valid(bank.Drawn+amount))  // ↳ Liefert Locked("Kein Platz im Buchungsrahmen."), falls !Euro.Valid(F.Money+amount)||!Euro.Valid…
                return Locked("Kein Platz im Buchungsrahmen.");  // ↳ Liefert Locked("Kein Platz im Buchungsrahmen.")
            var fresh=new FarmLoan(day,day+7,amount,amount,weeks,bank.Rules.Rate);  // ↳ Initialisiert fresh mit ein neues Objekt vom Typ FarmLoan
            return Plan(bank with{Loan=fresh,Drawn=bank.Drawn+amount},amount);  // ↳ Liefert Plan(bank with{Loan=fresh,Drawn=bank.Drawn…
        }  // ↳ Ende von Bedingung action==CreditAction.Borrow
        if(bank.Loan is not {} loan)return Locked("Kein Kredit offen.");  // ↳ Liefert Locked("Kein Kredit offen."), falls bank.Loan is not {} loan
        if(action is CreditAction.Defer or CreditAction.Extend){  // ↳ Führt den Zweig aus, wenn action is CreditAction.Defer or…
            if(!bank.Rules.Aid)return Locked("Vertrag ohne Stundung und Umschuldung.");  // ↳ Liefert Locked("Vertrag ohne Stundung und…, falls !bank.Rules.Aid
            if(loan.Crisis!=0)return Locked("Der Sanierungsplan gilt bereits.");  // ↳ Liefert Locked("Der Sanierungsplan gilt bereits."), falls loan.Crisis!=0
            if(action==CreditAction.Defer){  // ↳ Führt den Zweig aus, wenn action==CreditAction.Defer
                if(loan.Deferred)return Locked("Die Stundung wurde bereits genutzt.");  // ↳ Liefert Locked("Die Stundung wurde bereits genutzt…, falls loan.Deferred
                return Plan(bank with{Loan=loan with{Due=Math.Max(day,loan.Due)+7,Carry=loan.Charge,Deferred=true}});  // ↳ Liefert Plan(bank with{Loan=loan with{Due=Math.Max…
            }  // ↳ Ende von Bedingung action==CreditAction.Defer
            if(loan.Rescheduled)return Locked("Die Laufzeit wurde schon verlängert.");  // ↳ Liefert Locked("Die Laufzeit wurde schon…, falls loan.Rescheduled
            return Plan(bank with{Loan=loan with{Weeks=loan.Weeks*2,Rescheduled=true}});  // ↳ Liefert Plan(bank with{Loan=loan with{Weeks=loan…
        }  // ↳ Ende von Bedingung action is CreditAction.Defer or…
        if(action is not (CreditAction.Instalment or CreditAction.Settle))return Locked("Unbekannte Aktion.");  // ↳ Liefert Locked("Unbekannte Aktion."), falls action is not (CreditAction.Instalment…
        if(action==CreditAction.Instalment&&day<loan.Due)return Locked($"Einzelrate ab Tag {loan.Due}. Ablösen ist sofort möglich.");  // ↳ Liefert Locked($"Einzelrate ab Tag {loan.Due}.…, falls action==CreditAction…
        decimal principal=action==CreditAction.Settle?loan.Principal:loan.Next.Principal;  // ↳ Initialisiert principal mit je nach action==CreditAction… entweder loan.Principal oder loan.Next…
        decimal cost=principal+loan.Charge;  // ↳ Initialisiert cost mit principal+loan.Charge
        if(F.Money<cost)return Locked($"{Euro.Show(cost-F.Money)} fehlen. Prüfe Verkäufe und die Laufzeit.");  // ↳ Liefert Locked($"{Euro.Show(cost-F.Money)} fehlen.…, falls F.Money<cost
        var next=action==CreditAction.Settle?null:loan.Advance(day);  // ↳ Initialisiert next mit je nach action==CreditAction… entweder null oder loan.Advance(day)
        return Plan(PayDown(bank,next,principal,loan.Charge,day),-principal,loan.Charge);  // ↳ Liefert Plan(PayDown(bank,next,principal,loan…
    }  // ↳ Ende von FinancePlan

    static Financing PayDown(Financing bank,FarmLoan? next,decimal principal,decimal interest,int day)=>  // ↳ PayDown liefert eine Kopie von bank mit angepassten Werten
        bank with{Loan=next,Repaid=bank.Repaid+principal,Interest=bank.Interest+interest,  // ↳ Ergänzt die Deklaration von PayDown
            NextApplication=next==null?day+(bank.Loan!.Crisis>0?28:1):bank.NextApplication};  // ↳ Setzt NextApplication auf je nach next==null entweder day+(bank.Loan!… oder bank.NextApplicat…

    public Result AcceptFinance(CreditPlan plan){  // ↳ Definiert AcceptFinance mit Rückgabetyp Result
        if(plan==null||!plan.Ok)return No(plan?.Reason??"Angebot fehlt.");  // ↳ Ruft No auf, falls plan==null||!plan.Ok
        var actual=FinancePlan(plan.Action,plan.Principal,plan.After?.Loan?.Weeks??0);  // ↳ Initialisiert actual mit FinancePlan(plan.Action,plan.Principal…
        if(plan!=actual)return No("Das Angebot hat sich geändert. Prüfe den neuen Stand.");  // ↳ Meldet die Ablehnung „Das Angebot hat sich geändert. Prüfe den neuen Stand.“, falls plan!=actual
        if(!Game.TransferCredit(plan.Principal,plan.Charge))return No("Die Buchung ist nicht mehr möglich.");  // ↳ Meldet die Ablehnung „Die Buchung ist nicht mehr möglich.“, falls !Game.TransferCredit(plan.Principal,plan…
        S.Finance=actual.After;Revision++;  // ↳ Setzt S.Finance auf actual.After
        return Yes(actual.Action switch{  // ↳ Ruft Yes mit actual.Action switch{… auf
            CreditAction.Borrow=>$"Kredit ausgezahlt · {Euro.Show(plan.Principal)}. Erste Rate an Tag {Bank.Loan!.Due}.",  // ↳ Für CreditAction.Borrow gilt $"Kredit ausgezahlt · {Euro.Show(plan…
            CreditAction.Defer=>$"Zahlung auf Tag {Bank.Loan!.Due} verschoben. Zinsen bleiben offen.",  // ↳ Für CreditAction.Defer gilt $"Zahlung auf Tag {Bank.Loan!.Due}…
            CreditAction.Extend=>$"Verlängert · neue Rate {Euro.Show(Bank.Loan!.Next.Total)}.",  // ↳ Für CreditAction.Extend gilt $"Verlängert · neue Rate {Euro.Show(Bank…
            _=>Bank.Loan==null?"Kredit vollständig getilgt.":$"Rate bezahlt · {Euro.Show(plan.Charge-plan.Principal)}."});  // ↳ Für _ gilt je nach Bank.Loan==null entweder "Kredit vollständ… oder $"Rate bezahlt ·…
    }  // ↳ Ende von AcceptFinance

    // Abendabrechnung der Hofkasse: zuerst die Kreditrate, danach das Finanzamt (BP-071.10). Die Abendmeldung kommt
    // weiter nur von der Bank, Steuern melden sich im Tagesbericht und in der Hofpost.
    string CloseCredit(){  // ↳ Wird am Abend vor dem Tagesabschluss gerufen.
        string bank=CloseLoan();  // ↳ Die Rate behält Vorrang, Sanierung und Betriebsaufgabe bleiben unverändert.
        TaxEvening();  // ↳ Zählt den Vortag, setzt Bescheide fest und zahlt fällige Steuern, soweit die Kasse reicht.
        return bank;  // ↳ Liefert die Meldung der Bank wie bisher.
    }  // ↳ Ende von CloseCredit
    // Never force an overdraft. A missed instalment remains a single outstanding
    // obligation. Formal recovery protects the manual garden and stops new interest.
    string CloseLoan(){  // ↳ Kreditrate, Sanierung und Betriebsaufgabe am Abend.
        if(Bank.Loan is not {} loan||loan.Due>F.Day)return "";  // ↳ Liefert "", falls Bank.Loan is not {} loan||loan.Due>F.Day
        if(loan.Crisis==0){  // ↳ Führt den Zweig aus, wenn loan.Crisis==0
            var rate=FinancePlan(CreditAction.Instalment);  // ↳ Initialisiert rate mit FinancePlan(CreditAction.Instalment)
            if(rate.Ok)return AcceptFinance(rate).Message;  // ↳ Liefert AcceptFinance(rate).Message, falls rate.Ok
            if(!Bank.Rules.Insolvency||F.Day<loan.Due+7)  // ↳ Liefert je nach loan.Due==F.Day entweder "Rate offen ·… oder "", falls !Bank.Rules.Insolvency||F.Day<loan.Due+7
                return loan.Due==F.Day?"Rate offen · Hofkasse prüfen.":"";  // ↳ Liefert je nach loan.Due==F.Day entweder "Rate offen ·… oder ""
            loan=loan with{Carry=loan.Charge,Weeks=1,Crisis=F.Day};  // ↳ Setzt loan auf eine Kopie von loan mit angepassten Werten
            S.Finance=Bank with{Loan=loan,Cases=Bank.Cases+1};  // ↳ Setzt S.Finance auf eine Kopie von Bank mit angepassten Werten
            return "Sanierung · Zinsstopp. 8,00 € bleiben geschützt.";  // ↳ Liefert "Sanierung · Zinsstopp. 8,00 € bleiben…
        }  // ↳ Ende von Bedingung loan.Crisis==0
        decimal payment=RecoveryRate(loan,F.Money);  // ↳ Initialisiert payment mit den kleineren Wert aus (loan.Balance,Euro.Round(Math.Max(0,F…
        if(payment==0)return GiveUp();  // ↳ Liefert GiveUp(), falls payment==0
        decimal charge=Math.Min(loan.Carry,payment),principal=payment-charge;  // ↳ Legt charge, principal vom Typ decimal an
        if(!Game.TransferCredit(-principal,charge))return "Sanierungsrate nicht gebucht. Hofkasse prüfen.";  // ↳ Liefert "Sanierungsrate nicht gebucht. Hofkasse…, falls !Game.TransferCredit(-principal,charge)
        var next=loan.Principal==principal?null:loan with{Principal=loan.Principal-principal,Carry=loan.Carry-charge};  // ↳ Initialisiert next mit je nach loan.Principal==principal entweder null oder loan with{Princip…
        S.Finance=PayDown(Bank,next,principal,charge,F.Day);  // ↳ Setzt S.Finance auf PayDown(Bank,next,principal,charge,F.Day)
        return next==null?"Sanierung abgeschlossen.":$"Sanierungsrate {Euro.Show(payment)}.";  // ↳ Liefert je nach next==null entweder "Sanierung… oder $"Sanierungsrate…
    }  // ↳ Ende von CloseLoan
    static decimal Paid(Daybook log)=>log.Repaid+log.Expense.GetValueOrDefault("Kreditzinsen");  // ↳ Paid liefert log.Repaid+log.Expense.GetValueOrDefault…
    // Evening on which the farm closes unless a payment arrives first. 0 without the closure rule or recovery.
    public int ClosingDay(){  // ↳ Definiert ClosingDay mit Rückgabetyp int
        if(Bank is not {Rules.Closure:true,Closed:0,Loan:{Crisis:>0} loan})return 0;  // ↳ Liefert 0, falls Bank is not {Rules.Closure:true,Closed:0…
        int last=Paid(F.Log)>0?F.Day:0;  // ↳ Initialisiert last mit je nach Paid(F.Log)>0 entweder F.Day oder 0
        for(int i=F.Reports.Count-1;last==0&&i>=0&&F.Reports[i].Day>=F.Day-Financing.Silence;i--)  // ↳ Wiederholt den Schritt, solange last==0&&i>=0&&F.Reports[i].Day>=F…
            if(Paid(F.Reports[i].Log)>0)last=F.Reports[i].Day;  // ↳ Setzt last auf F.Reports[i].Day, falls Paid(F.Reports[i].Log)>0
        return Math.Max(loan.Crisis+Financing.Recovery,last+Financing.Silence);  // ↳ Liefert den größeren Wert aus (loan.Crisis+Financing.Recovery,last…
    }  // ↳ Ende von ClosingDay
    static decimal RecoveryRate(FarmLoan loan,decimal cash)=>Math.Min(loan.Balance,Euro.Round(Math.Max(0,cash-Financing.ProtectedCash)/2));  // ↳ Für Vorschau und tatsächlichen Einzug gilt dieselbe Centgrenze.
    // Kleinste Kasse nach Löhnen, Kühlstrom, Vertragsstrafe und Police (BeforeCredit), mit der der heutige Abend in der
    // Sanierung die Steuern tax ganz bezahlt und am letzten Abend ohne Rate (ClosingDay) wenigstens einen Cent Rate.
    // Die Bank nimmt zuerst die Hälfte über 8,00 €, höchstens die Restschuld (CloseLoan). Das Finanzamt zahlt danach nur aus
    // dem, was über 8,00 € bleibt, nach der letzten Sanierungsrate aus der ganzen Kasse (TaxEvening). Null außerhalb der
    // Sanierung und an Abenden ohne beides: Dort bindet die Sanierung kein Geld, eine Ausgabe senkt nur die Rate.
    // Ratenplan, Ruhefenster, „Heute am Hof“, Kostenhinweis, Hofrat, Betriebsregeln und der Kopf der Hofkasse lesen
    // denselben Betrag (BP-072.06, BP-071.10). Bis zum 23.12. rechneten sie in der Sanierung mit der Kasse vor dem Abend,
    // mit der ganzen Restschuld als nächster Rate oder ohne den geschützten Betrag vor den Steuern.
    decimal RecoveryNeed(decimal tax){  // ↳ tax sind die Steuern des heutigen Abends.
        if(Bank.Loan is not {Crisis:>0} loan)return 0;  // ↳ Außerhalb der Sanierung bindet die fällige Rate selbst (RateOn).
        if(tax<=0)return ClosingDay()==F.Day?Financing.ProtectedCash+.01m:0;  // ↳ Am letzten Abend ein Cent über dem Schutzbetrag, sonst nichts.
        decimal last=Math.Max(Financing.ProtectedCash+2*loan.Balance-.01m,loan.Balance+tax);  // ↳ Tilgt die Rate den Rest, ist danach nichts mehr geschützt.
        return Math.Min(Financing.ProtectedCash+2*tax,last);  // ↳ Sonst teilen sich Bank und Finanzamt jeden Euro über 8,00 €, der kleinere Bedarf gilt.
    }  // ↳ Ende von RecoveryNeed
    // Sanierungsrate und Bedarf des heutigen Abends, wenn nach den Zahlungen vor dem Kredit cash in der Kasse bleibt, für den
    // Kopf der Hofkasse. Außerhalb der Sanierung beides null.
    public (decimal Rate,decimal Need) RecoveryEvening(decimal cash)=>Bank.Loan is {Crisis:>0} loan?(RecoveryRate(loan,cash),RecoveryNeed(TaxTonight)):(0,0);  // ↳ Dieselbe Rechnung wie CloseLoan und TaxEvening.
    public RecoveryStep? Restructuring(SalvageOffer? proposal=null){  // ↳ In den letzten sieben Abenden wird die Rücknahme von Bauteilen mit der nächsten Rate verglichen.
        int end=ClosingDay();  // ↳ Ohne Sanierung und freiwillig vereinbartes Ende gibt es keinen Verkaufsdruck.
        if(end<=0||end-F.Day>=Financing.Silence||Bank.Loan is not {Crisis:>0} loan)return null;  // ↳ Der aktuelle Abend zählt mit.
        if(proposal!=null&&(!proposal.Ok||Buyback(proposal.Site)!=proposal))return null;  // ↳ Kein Betrag aus abgelaufenen oder veränderten Geboten.
        decimal cash=F.Money+(proposal?.Price??0);  // ↳ Nur der ausgewählte reale Haushalt kann diese Summe zahlen.
        decimal free=cash-BeforeCredit(null,cash);  // ↳ Löhne, Kühlstrom, Vertragsstrafe und Police gehen am Abend vor der Bank ab (CloseDate). Bis zum 23.12. zählte die ganze Kasse.
        decimal due=RecoveryRate(loan,free);  // ↳ Auch bei einem Cent über der Rücklage gilt die normale Rundung.
        decimal left=loan.Balance-due;  // ↳ Zinsen und Tilgung zusammen.
        return new(end,cash,Math.Max(0,Financing.ProtectedCash+.01m-free),due,left,  // ↳ Bis zur kleinsten Rate fehlen 8,01 € und was der Abend vorher bucht, abzüglich der Kasse.
            left==0?null:due==0?end:Math.Max(end,F.Day+Financing.Silence));  // ↳ Bei vollständiger Tilgung gibt es kein neues Ende.
    }
    // „Heute am Hof“ am letzten Abend der Sanierung ohne Rate: Bleibt nach Löhnen, Kühlstrom, Vertragsstrafe und Police kein
    // Cent über den geschützten 8,00 €, nimmt die Bank nichts und der Hof endet (GiveUp). Der Schritt nennt den Fehlbetrag und
    // die Posten davor wie das Ruhefenster (BP-072.06, BP-136.10). Bis zum 23.12. schwieg die Zeile an diesem Abend.
    StartStep? RescueStep(){  // ↳ Vor der Nacht nach dem Schritt der Rate.
        if(Bank.Loan is not {Crisis:>0}||ClosingDay()!=F.Day||CreditWarning(true) is not {} warning)return null;  // ↳ Nur am letzten Abend der Sanierung.
        var ahead=AheadOfCredit();decimal first=ahead.Sum(p=>p.Amount),gap=RecoveryNeed(0)-Math.Max(0,F.Money-first);  // ↳ Was vorher abgeht und was danach bis 8,01 € fehlt.
        if(gap<=0)return null;  // ↳ Mit einem Cent Rate verschiebt sich das Ende um eine Woche.
        return new(StartStage.Bank,"bank",$"Für die Sanierungsrate fehlen {Euro.Show(gap)}",warning+  // ↳ Derselbe Fehlbetrag wie im Ruhefenster.
            (first>0?$" Davor gehen heute Abend {Euro.Show(first)} für {Named(ahead)} ab.":"")+" Verkaufe Ware oder biete in der Hofkasse Bauteile an.");  // ↳ Posten davor und Wege zum Geld.
    }  // ↳ Ende von RescueStep
    public ClosingStatement? FinalStatement(){  // ↳ Auch alte geschlossene Höfe können die letzte Bilanz ohne weitere Buchung lesen.
        if(Bank is not {Closed:>0,Loan:{Crisis:>0} loan} bank)return null;  // ↳ Während einer Sanierung bleibt der Ausgang offen.
        var report=F.Reports.LastOrDefault(r=>r.Day==bank.Closed);  // ↳ Der Tag im eingefrorenen Hof kann schon der Folgetag sein.
        var history=ChronicleLines().Where(line=>line.Day<=bank.Closed).ToArray();  // ↳ Keine späteren Einträge in der Abschlusschronik.
        return new(bank.Closed,loan.Crisis,report?.Plus,report?.Minus,report?.Money,loan.Carry,Balance(),history);  // ↳ Fehlende Belege bleiben unbekannt. Zinsrest und Bilanzschuld getrennt zeigen.
    }
    public bool FarmClosed=>Bank.Closed>0;  // ↳ FarmClosed liefert Bank.Closed>0
    string GiveUp(){  // ↳ Definiert GiveUp mit Rückgabetyp string
        int end=ClosingDay();  // ↳ Initialisiert end mit ClosingDay()
        if(end==0||F.Day<end)return "";  // ↳ Liefert "", falls end==0||F.Day<end
        S.Finance=Bank with{Closed=F.Day};Revision++;  // ↳ Setzt S.Finance auf eine Kopie von Bank mit angepassten Werten
        return "Betriebsaufgabe · Der Hof konnte seine Schuld nicht mehr bedienen.";  // ↳ Liefert "Betriebsaufgabe · Der Hof konnte seine…
    }  // ↳ Ende von GiveUp
    public string? CreditWarning(bool persistent=false){  // ↳ Definiert CreditWarning mit Rückgabetyp string?
        if(Bank.Loan is not {} loan)return null;  // ↳ Liefert null, falls Bank.Loan is not {} loan
        if(FarmClosed)return $"Betriebsaufgabe an Tag {Bank.Closed} · {Euro.Show(loan.Balance)} blieben offen.";  // ↳ Liefert $"Betriebsaufgabe an Tag {Bank.Closed} ·…, falls FarmClosed
        if(loan.Crisis>0){  // ↳ Führt den Zweig aus, wenn loan.Crisis>0
            int end=ClosingDay();  // ↳ Initialisiert end mit ClosingDay()
            if(!persistent&&(end==0||end-F.Day is not (7 or 2 or 0)))return null;  // ↳ Liefert null, falls !persistent&&(end==0||end-F.Day is not…
            return $"Sanierung · {Euro.Show(loan.Balance)} offen. 8,00 € sind geschützt."+  // ↳ Liefert $"Sanierung · {Euro.Show(loan.Balance)}…
                (end>0?$" Ohne Sanierungsrate bis zum Abend von Tag {end} endet der Hof.":"");  // ↳ Vervollständigt den Rückgabewert von CreditWarning
        }  // ↳ Ende von Bedingung loan.Crisis>0
        int left=loan.Due-F.Day;  // ↳ Initialisiert left mit loan.Due-F.Day
        if(left>2||!persistent&&left is not (2 or 0 or -6))return null;  // ↳ Liefert null, falls left>2||!persistent&&left is not (2 or 0…
        string time=left<0?$"seit Tag {loan.Due} offen":left==0?"heute fällig":$"an Tag {loan.Due} fällig";  // ↳ Initialisiert time mit je nach left<0 entweder $"seit Tag {loan… oder left==0?"heute…
        var (gap,first)=RateGap(loan);  // ↳ Fehlbetrag nach dem, was der heutige Abend vorher bucht, wie im Ruhefenster (BP-071.10).
        string consequence=Bank.Rules.Insolvency&&gap>0&&left<=0  // ↳ Initialisiert consequence mit je nach Bank.Rules.Insolvency&&ga… entweder $" Ohne Zahlung… oder ""
            ?$" Ohne Zahlung beginnt am Abend von Tag {loan.Due+7} die Sanierung.":"";  // ↳ Ergänzt den Wert für consequence
        string missing=gap<=0?"":first<=0?$" Es fehlen {Euro.Show(gap)}.":  // ↳ Ohne Zahlungen davor bleibt der bisherige Satz.
            $" Nach den {(left>0?"Zahlungen von heute Abend":"übrigen Zahlungen des Abends")} fehlen {Euro.Show(gap)}.";  // ↳ Nennt, dass Löhne, Kühlstrom, Police oder Steuern vorher abgehen.
        return $"Rate {Euro.Show(loan.Next.Total)} {time}."+missing+consequence;  // ↳ Rate, Termin, Fehlbetrag und Folge.
    }  // ↳ Ende von CreditWarning
}  // ↳ Ende von Valley
