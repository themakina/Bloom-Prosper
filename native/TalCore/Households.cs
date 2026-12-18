using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// The simulation boundary is the village. Employment outside the map is an explicit inflow.
// Four shares of the labour cost in local construction are paid from the farm's REAL outlay.
// Plant purchases and farm supplies already finance businesses and are excluded here.
public sealed record PaySlip(int Day,decimal Before,decimal Local,decimal External){  // ↳ Definiert den Datensatz PaySlip
    public decimal Paid=>Local+External;  // ↳ Paid liefert Local+External
    public bool Valid(int day,decimal wallet)=>Day==day-1&&Day>0&&Euro.Valid(Before)&&Euro.Valid(Local)&&  // ↳ Valid liefert Day==day-1&&Day>0&&Euro.Valid(Before…
        Euro.Valid(External)&&Local<=12m&&External<=39.50m&&Before+Paid<=200m&&wallet<=Before+Paid;  // ↳ Ruft Euro.Valid mit External auf
}  // ↳ Ende von PaySlip
public sealed partial class Valley  // ↳ Definiert die Klasse Valley
{  // ↳ Beginn von Valley
    public static string Occupation(int id)=>id switch{  // ↳ Occupation liefert den passenden Fall für id
        2=>"Gastronomie",3=>"Mühle",4=>"Café",5=>"Wochenmarkt",_=>""};  // ↳ Für 2 gilt "Gastronomie"
    static readonly decimal[] DailyAllowance=[31.75m,39.50m,27.80m,34.25m];  // ↳ Initialisiert DailyAllowance mit [31.75m,39.50m,27.80m,34.25m]
    public static PaySlip Income(int id,int day,decimal balance,decimal construction){  // ↳ Definiert Income mit Rückgabetyp PaySlip
        if(id is <2 or >5||day<1||!Euro.Valid(balance)||balance>200||!Euro.Valid(construction))  // ↳ Lehnt die Eingabe mit ArgumentOutOfRangeException ab, falls id is <2 or >5||day<1||!Euro.Valid…
            throw new ArgumentOutOfRangeException();  // ↳ Lehnt die Eingabe mit ArgumentOutOfRangeException ab
        decimal room=200m-balance;  // ↳ Initialisiert room mit 200m-balance
        decimal local=Math.Min(room,Math.Min(12m,decimal.Floor(construction*5m)/100m));  // ↳ Initialisiert local mit den kleineren Wert aus (room,Math.Min(12m,decimal.Floor…
        // Stagger the two rest days. Only spendable pay enters the €200 shopping envelope.
        decimal external=(day+id)%7<5?Math.Min(room-local,DailyAllowance[id-2]):0;  // ↳ Initialisiert external mit je nach (day+id)%7<5 entweder Math.Min… oder 0
        return new(day,balance,local,external);  // ↳ Liefert eine neue Instanz mit (day,balance,local,external)
    }  // ↳ Ende von Income
    void FundHouseholds(Report day){  // ↳ Definiert die Aktion FundHouseholds
        decimal construction=day.Log.Expense.GetValueOrDefault(ConstructionAccount);  // ↳ Initialisiert construction mit day.Log.Expense.GetValueOrDefault…
        foreach(var a in Buyers){  // ↳ Verarbeitet jedes a aus Buyers
            a.LastPay=Income(a.Id,day.Day,a.Wallet,construction);  // ↳ Setzt a.LastPay auf Income(a.Id,day.Day,a.Wallet,construction)
            Earn(a,a.LastPay);  // ↳ Ruft Earn auf
        }  // ↳ Ende von Schleife über Buyers
    }  // ↳ Ende von FundHouseholds
}  // ↳ Ende von Valley
