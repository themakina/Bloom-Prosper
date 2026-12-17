using System.Text.Json.Serialization;
using Bloom;
using static Bloom.Result;
namespace Tal;

public enum CreditRisk { Off, Gentle, Normal, Strict }
public enum CreditAction { Borrow, Instalment, Settle, Defer, Extend }
// Closure is the optional end of a farm that stays unable to pay during recovery.
public sealed record MoneyRules(CreditRisk Risk=CreditRisk.Off,bool Aid=true,bool Insolvency=false,
    [property:JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] bool Closure=false)
{
    // Game weeks. These are explicit balancing parameters, not real bank rates.
    public decimal Rate=>Risk switch {CreditRisk.Gentle=>.005m,CreditRisk.Normal=>.01m,CreditRisk.Strict=>.02m,_=>0};
    public decimal BaseLimit=>Risk switch {CreditRisk.Gentle=>45,CreditRisk.Normal=>25,CreditRisk.Strict=>15,_=>0};
}

public readonly record struct DueAmount(int Day,decimal Principal,decimal Interest)
{
    public decimal Total=>Principal+Interest;
}

public sealed record FarmLoan(int Start,int Due,decimal Original,decimal Principal,int Weeks,decimal Rate,
    decimal Carry=0,bool Deferred=false,bool Rescheduled=false,int Crisis=0)
{
    public decimal Charge=>Carry+(Crisis==0?Euro.Round(Principal*Rate):0);
    public DueAmount Next=>new(Due,Weeks==1?Principal:Euro.Round(Principal/Weeks),Charge);
    public decimal Balance=>Principal+Charge;
    public FarmLoan? Advance(int day)=>Weeks==1?null:this with{
        Principal=Principal-Next.Principal,Weeks=Weeks-1,Due=Math.Max(day,Due)+7,Carry=0};
    public IEnumerable<DueAmount> Schedule(int asOf=0){
        for(FarmLoan? loan=this;loan!=null;loan=loan.Advance(Math.Max(asOf,loan.Due)))yield return loan.Next;
    }
    public bool Valid(MoneyRules rules,int day){
        if(rules.Risk==CreditRisk.Off||Rate!=rules.Rate||Start<1||Start>day||Due<Start+7||
            Due>day+(Deferred?14:7)||Deferred&&Due<Start+14||Original is <5 or >200||!Euro.Valid(Original)||Principal<=0||Principal>Original||
            !Euro.Valid(Principal)||Weeks<1||Weeks>(Rescheduled?16:8)||!Euro.Valid(Carry)||
            Carry>Euro.Round(Original*Rate)*2||(Deferred||Rescheduled)&&!rules.Aid)return false;
        if(Crisis!=0)return rules.Insolvency&&Crisis==Due+7&&Crisis<day&&Weeks==1;
        return (Carry==0||Deferred&&Carry==Euro.Round(Principal*Rate))&&
            (!rules.Insolvency||day<=Due+7)&&Next.Principal>0;
    }
}

// One finite village credit fund. Only actually paid interest replenishes it.
// Lifetime counters reconcile to the rolling journal even after individual days expire.
public sealed record Financing(MoneyRules Rules,FarmLoan? Loan=null,int NextApplication=0,
    decimal Drawn=0,decimal Repaid=0,decimal Interest=0,int Cases=0,
    [property:JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] int Closed=0)
{
    public const decimal Initial=200;
    public const decimal ProtectedCash=8;
    // With the closure rule: four weeks of recovery, then a full week without any payment ends the farm.
    public const int Recovery=28,Silence=7;
    public decimal Funds=>Initial-Drawn+Repaid+Interest;
    public static bool Valid(State state){
        var f=state.Farm;
        var bank=state.Finance;
        if(bank!=null&&(bank.Rules==null||!Enum.IsDefined(bank.Rules.Risk)||bank.Rules.Closure&&!bank.Rules.Insolvency||
            bank.Closed<0||bank.Closed>f.Day||bank.Closed>0&&(!bank.Rules.Closure||bank.Loan is not {Crisis:>0} open||bank.Closed<open.Crisis+Recovery)||
            bank.Cases<0||bank.Cases>f.Day||bank.NextApplication<0||bank.NextApplication>f.Day+28||
            !Euro.Valid(bank.Drawn)||!Euro.Valid(bank.Repaid)||!Euro.Valid(bank.Interest)||
            bank.Drawn-bank.Repaid!=(bank.Loan?.Principal??0)||bank.Funds<0||
            bank.Loan is {} loan&&(!loan.Valid(bank.Rules,f.Day)||loan.Original>bank.Drawn||
             loan.Start<bank.NextApplication||loan.Crisis>0&&bank.Cases==0)))return false;
        decimal draws=bank?.Drawn??0,repaid=bank?.Repaid??0,interest=bank?.Interest??0;
        for(int i=f.Reports.Count;i>=0;i--){
            var log=i==f.Reports.Count?f.Log:f.Reports[i].Log;
            if(log.Borrowed is <0 or >200||log.Repaid is <0 or >200||
               !Euro.Valid(log.Borrowed)||!Euro.Valid(log.Repaid))return false;
            decimal paid=log.Expense.GetValueOrDefault("Kreditzinsen");
            if(paid>12)return false;
            draws-=log.Borrowed;repaid-=log.Repaid;interest-=paid;
            if(draws<0||repaid<0||interest<0||draws-repaid is <0 or >200)return false;
        }
        return f.Day>113||draws==0&&repaid==0&&interest==0;
    }
}

public sealed record CreditPlan(CreditAction Action,int Day,decimal Cash,Financing Before,Financing After,
    decimal Principal,decimal Charge,string Reason)
{
    public bool Ok=>Reason=="";
    public decimal AfterCash=>Cash+Principal-Charge;
    public decimal FutureInterest=>After.Loan?.Schedule().Sum(p=>p.Interest)??0;
}

public sealed partial class Valley
{
    static readonly Financing NoCredit=new(new());
    public Financing Bank=>S.Finance??NoCredit;
    public Result SetMoneyRules(MoneyRules rules){
        if(rules==null||!Enum.IsDefined(rules.Risk))return No("Wähle ein gültiges Risikoprofil.");
        if(rules.Closure&&!rules.Insolvency)return No("Die Betriebsaufgabe setzt das Verfahren bei Zahlungsunfähigkeit voraus.");
        if(Bank.Loan!=null)return No("Der laufende Vertrag behält seine Regeln bis zur Rückzahlung.");
        if(Bank.Rules==rules)return No("Die Einstellungen sind bereits aktiv.");
        S.Finance=Bank with{Rules=rules};Revision++;
        return Yes(rules.Risk==CreditRisk.Off?"Kreditaufnahme aus.":"Rahmen der Hofkasse angepasst.");
    }

    public decimal CreditLimit(){
        var bank=Bank;
        if(bank.Rules.Risk==CreditRisk.Off)return 0;
        decimal sales=F.Reports.TakeLast(14).Sum(r=>
            r.Log.Income.GetValueOrDefault("Markt")+r.Log.Income.GetValueOrDefault("Direktverkauf")+
            r.Log.Income.GetValueOrDefault("Lieferungen"));
        return Math.Min(Math.Min(bank.Funds,200),bank.Rules.BaseLimit+Euro.Round(sales/2));
    }

    public CreditPlan FinancePlan(CreditAction action,decimal amount=0,int weeks=0){
        var bank=Bank;
        int day=F.Day;
        CreditPlan Plan(Financing after,decimal principal=0,decimal charge=0,string error="")=>
            new(action,day,F.Money,bank,after,principal,charge,error);
        CreditPlan Locked(string reason)=>Plan(bank,error:reason);
        if(action==CreditAction.Borrow){
            if(bank.Loan!=null)return Locked("Tilge zuerst den laufenden Kredit.");
            if(bank.Rules.Risk==CreditRisk.Off)return Locked("Wähle unter Regeln ein Kreditprofil.");
            if(bank.NextApplication>day)return Locked($"Neuer Antrag ab Tag {bank.NextApplication}.");
            if(weeks is not (2 or 4 or 8))return Locked("Wähle 2, 4 oder 8 Wochen.");
            if(!Measures.Fits(amount,Unit.Euro,5,CreditLimit()))return Locked($"Erlaubt sind 5,00 € bis {Euro.Show(CreditLimit())}.");
            if(!Euro.Valid(F.Money+amount)||!Euro.Valid(bank.Drawn+amount))
                return Locked("Kein Platz im Buchungsrahmen.");
            var fresh=new FarmLoan(day,day+7,amount,amount,weeks,bank.Rules.Rate);
            return Plan(bank with{Loan=fresh,Drawn=bank.Drawn+amount},amount);
        }
        if(bank.Loan is not {} loan)return Locked("Kein Kredit offen.");
        if(action is CreditAction.Defer or CreditAction.Extend){
            if(!bank.Rules.Aid)return Locked("Vertrag ohne Stundung und Umschuldung.");
            if(loan.Crisis!=0)return Locked("Der Sanierungsplan gilt bereits.");
            if(action==CreditAction.Defer){
                if(loan.Deferred)return Locked("Die Stundung wurde bereits genutzt.");
                return Plan(bank with{Loan=loan with{Due=Math.Max(day,loan.Due)+7,Carry=loan.Charge,Deferred=true}});
            }
            if(loan.Rescheduled)return Locked("Die Laufzeit wurde schon verlängert.");
            return Plan(bank with{Loan=loan with{Weeks=loan.Weeks*2,Rescheduled=true}});
        }
        if(action is not (CreditAction.Instalment or CreditAction.Settle))return Locked("Unbekannte Aktion.");
        if(action==CreditAction.Instalment&&day<loan.Due)return Locked($"Einzelrate ab Tag {loan.Due}. Ablösen ist sofort möglich.");
        decimal principal=action==CreditAction.Settle?loan.Principal:loan.Next.Principal;
        decimal cost=principal+loan.Charge;
        if(F.Money<cost)return Locked($"{Euro.Show(cost-F.Money)} fehlen. Prüfe Verkäufe und die Laufzeit.");
        var next=action==CreditAction.Settle?null:loan.Advance(day);
        return Plan(PayDown(bank,next,principal,loan.Charge,day),-principal,loan.Charge);
    }

    static Financing PayDown(Financing bank,FarmLoan? next,decimal principal,decimal interest,int day)=>
        bank with{Loan=next,Repaid=bank.Repaid+principal,Interest=bank.Interest+interest,
            NextApplication=next==null?day+(bank.Loan!.Crisis>0?28:1):bank.NextApplication};

    public Result AcceptFinance(CreditPlan plan){
        if(plan==null||!plan.Ok)return No(plan?.Reason??"Angebot fehlt.");
        var actual=FinancePlan(plan.Action,plan.Principal,plan.After?.Loan?.Weeks??0);
        if(plan!=actual)return No("Das Angebot hat sich geändert. Prüfe den neuen Stand.");
        if(!Game.TransferCredit(plan.Principal,plan.Charge))return No("Die Buchung ist nicht mehr möglich.");
        S.Finance=actual.After;Revision++;
        return Yes(actual.Action switch{
            CreditAction.Borrow=>$"Kredit ausgezahlt · {Euro.Show(plan.Principal)}. Erste Rate an Tag {Bank.Loan!.Due}.",
            CreditAction.Defer=>$"Zahlung auf Tag {Bank.Loan!.Due} verschoben. Zinsen bleiben offen.",
            CreditAction.Extend=>$"Verlängert · neue Rate {Euro.Show(Bank.Loan!.Next.Total)}.",
            _=>Bank.Loan==null?"Kredit vollständig getilgt.":$"Rate bezahlt · {Euro.Show(plan.Charge-plan.Principal)}."});
    }

    // Never force an overdraft. A missed instalment remains a single outstanding
    // obligation. Formal recovery protects the manual garden and stops new interest.
    string CloseCredit(){
        if(Bank.Loan is not {} loan||loan.Due>F.Day)return "";
        if(loan.Crisis==0){
            var rate=FinancePlan(CreditAction.Instalment);
            if(rate.Ok)return AcceptFinance(rate).Message;
            if(!Bank.Rules.Insolvency||F.Day<loan.Due+7)
                return loan.Due==F.Day?"Rate offen · Hofkasse prüfen.":"";
            loan=loan with{Carry=loan.Charge,Weeks=1,Crisis=F.Day};
            S.Finance=Bank with{Loan=loan,Cases=Bank.Cases+1};
            return "Sanierung · Zinsstopp. 8,00 € bleiben geschützt.";
        }
        decimal payment=Math.Min(loan.Balance,Euro.Round(Math.Max(0,F.Money-Financing.ProtectedCash)/2));
        if(payment==0)return GiveUp();
        decimal charge=Math.Min(loan.Carry,payment),principal=payment-charge;
        if(!Game.TransferCredit(-principal,charge))return "Sanierungsrate nicht gebucht. Hofkasse prüfen.";
        var next=loan.Principal==principal?null:loan with{Principal=loan.Principal-principal,Carry=loan.Carry-charge};
        S.Finance=PayDown(Bank,next,principal,charge,F.Day);
        return next==null?"Sanierung abgeschlossen.":$"Sanierungsrate {Euro.Show(payment)}.";
    }
    static decimal Paid(Daybook log)=>log.Repaid+log.Expense.GetValueOrDefault("Kreditzinsen");
    // Evening on which the farm closes unless a payment arrives first. 0 without the closure rule or recovery.
    public int ClosingDay(){
        if(Bank is not {Rules.Closure:true,Closed:0,Loan:{Crisis:>0} loan})return 0;
        int last=Paid(F.Log)>0?F.Day:0;
        for(int i=F.Reports.Count-1;last==0&&i>=0&&F.Reports[i].Day>=F.Day-Financing.Silence;i--)
            if(Paid(F.Reports[i].Log)>0)last=F.Reports[i].Day;
        return Math.Max(loan.Crisis+Financing.Recovery,last+Financing.Silence);
    }
    public bool FarmClosed=>Bank.Closed>0;
    string GiveUp(){
        int end=ClosingDay();
        if(end==0||F.Day<end)return "";
        S.Finance=Bank with{Closed=F.Day};Revision++;
        return "Betriebsaufgabe · Der Hof konnte seine Schuld nicht mehr bedienen.";
    }
    public string? CreditWarning(bool persistent=false){
        if(Bank.Loan is not {} loan)return null;
        if(FarmClosed)return $"Betriebsaufgabe an Tag {Bank.Closed} · {Euro.Show(loan.Balance)} blieben offen.";
        if(loan.Crisis>0){
            int end=ClosingDay();
            if(!persistent&&(end==0||end-F.Day is not (7 or 2 or 0)))return null;
            return $"Sanierung · {Euro.Show(loan.Balance)} offen. 8,00 € sind geschützt."+
                (end>0?$" Ohne Sanierungsrate bis zum Abend von Tag {end} endet der Hof.":"");
        }
        int left=loan.Due-F.Day;
        if(left>2||!persistent&&left is not (2 or 0 or -6))return null;
        string time=left<0?$"seit Tag {loan.Due} offen":left==0?"heute fällig":$"an Tag {loan.Due} fällig";
        decimal gap=loan.Next.Total-F.Money;
        string consequence=Bank.Rules.Insolvency&&gap>0&&left<=0
            ?$" Ohne Zahlung beginnt am Abend von Tag {loan.Due+7} die Sanierung.":"";
        return $"Rate {Euro.Show(loan.Next.Total)} {time}."+(gap>0?$" Es fehlen {Euro.Show(gap)}.":"")+consequence;
    }
}
