using System.Globalization;
namespace Bloom;

// Simulated quantities are stored in the unit named here. Display never writes back into physics.
public enum Unit { Kilogram, Litre, Metre, SquareMetre, CubicMetre, Hour, KilowattHour, Celsius, MetresPerSecond, Euro, Percent }
public static class Measures
{
    static readonly CultureInfo German=CultureInfo.GetCultureInfo("de-DE");
    static (string Suffix,int Digits) Scale(Unit unit)=>unit switch {
        Unit.Kilogram=>("kg",3), Unit.Litre=>("l",2), Unit.Metre=>("m",2), Unit.SquareMetre=>("m²",2),
        Unit.CubicMetre=>("m³",1),Unit.Hour=>("h",2),Unit.KilowattHour=>("kWh",3),Unit.Celsius=>("°C",1),
        Unit.MetresPerSecond=>("m/s",2),Unit.Euro=>("€",2),Unit.Percent=>("%",2), _=>throw new ArgumentOutOfRangeException(nameof(unit))};
    public static decimal Step(Unit unit)=>Scale(unit).Digits switch {1=>.1m,2=>.01m,3=>.001m,_=>1m};
    public static string Symbol(Unit unit)=>Scale(unit).Suffix;
    public static string Entry(decimal amount,Unit unit)=>
        unit==Unit.Litre?amount.ToString("0.0#",German):amount.ToString("F"+Scale(unit).Digits,German);
    public static bool Fits(decimal amount,Unit unit,decimal min,decimal max)=>
        amount>=min&&amount<=max&&amount%Step(unit)==0;
    public static string Number(decimal value,Unit unit){
        if(unit==Unit.Euro)return Entry(value,unit);
        int digits=Scale(unit).Digits;
        return decimal.Round(value,digits,MidpointRounding.AwayFromZero)
            .ToString("#,##0."+new string('#',digits),German);
    }
    public static string Show(decimal value,Unit unit)=>Number(value,unit)+" "+Scale(unit).Suffix;
    public static bool TryRead(string input,Unit unit,out decimal amount){
        amount=0;
        var s=input.Trim().Replace('.',',');
        int comma=s.IndexOf(',');
        if(s.Length is 0 or >18||comma==0||comma>=0&&(s.Length==comma+1||s.Length-comma-1>Scale(unit).Digits))return false;
        if(!decimal.TryParse(s,NumberStyles.AllowDecimalPoint|NumberStyles.AllowLeadingSign,German,out decimal value)
            ||value<0&&unit!=Unit.Celsius&&unit!=Unit.Metre)return false;
        amount=value;return true;
    }
}
