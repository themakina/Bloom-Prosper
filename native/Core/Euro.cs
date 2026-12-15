using System.Globalization;
namespace Bloom;

public static class Euro
{
    static readonly CultureInfo German=CultureInfo.GetCultureInfo("de-DE");
    public static decimal Round(decimal value)=>decimal.Round(value,2,MidpointRounding.AwayFromZero);
    public static bool Valid(decimal value)=>value>=0 && value<=1_000_000_000m && value==Round(value);
    public static string Show(decimal value,bool signed=false)=>
        (signed&&value>0?"+":"")+value.ToString("N2",German)+" €";

    // No thousands separators, exponent, signs or implicit rounding in a player's asking price.
    public static bool TryUnit(string text,out decimal amount){
        amount=0;
        var s=text.Trim().Replace('.',',');
        int comma=s.IndexOf(',');
        if(s.Length is 0 or >13||comma==0||comma>=0&&(s.Length-comma is <2 or >3))return false;
        if(!decimal.TryParse(s,NumberStyles.AllowDecimalPoint,German,out decimal value)||value<=0||!Valid(value))return false;
        amount=value;
        return true;
    }
}
