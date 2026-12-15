using Bloom;
namespace Tal;

// The simulation boundary is the village. Employment outside the map is an explicit inflow.
// Four shares of the labour cost in local construction are paid from the farm's REAL outlay.
// Plant purchases and farm supplies already finance businesses and are excluded here.
public sealed record PaySlip(int Day,decimal Before,decimal Local,decimal External){
    public decimal Paid=>Local+External;
    public bool Valid(int day,decimal wallet)=>Day==day-1&&Day>0&&Euro.Valid(Before)&&Euro.Valid(Local)&&
        Euro.Valid(External)&&Local<=12m&&External<=39.50m&&Before+Paid<=200m&&wallet<=Before+Paid;
}
public sealed partial class Valley
{
    public static string Occupation(int id)=>id switch{
        2=>"Gastronomie",3=>"Mühle",4=>"Café",5=>"Wochenmarkt",_=>""};
    static readonly decimal[] DailyAllowance=[31.75m,39.50m,27.80m,34.25m];
    public static PaySlip Income(int id,int day,decimal balance,decimal construction){
        if(id is <2 or >5||day<1||!Euro.Valid(balance)||balance>200||!Euro.Valid(construction))
            throw new ArgumentOutOfRangeException();
        decimal room=200m-balance;
        decimal local=Math.Min(room,Math.Min(12m,decimal.Floor(construction*5m)/100m));
        // Stagger the two rest days. Only spendable pay enters the €200 shopping envelope.
        decimal external=(day+id)%7<5?Math.Min(room-local,DailyAllowance[id-2]):0;
        return new(day,balance,local,external);
    }
    void FundHouseholds(Report day){
        decimal construction=day.Log.Expense.GetValueOrDefault(ConstructionAccount);
        foreach(var a in Buyers){
            a.LastPay=Income(a.Id,day.Day,a.Wallet,construction);
            a.Wallet+=a.LastPay.Paid;
        }
    }
}
