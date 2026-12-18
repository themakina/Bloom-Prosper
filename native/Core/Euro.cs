using System.Globalization;  // ↳ Importiert System.Globalization
namespace Bloom;  // ↳ Ordnet die Typen dem Namensraum Bloom zu

public static class Euro  // ↳ Definiert die Klasse Euro
{  // ↳ Beginn von Euro
    static readonly CultureInfo German=CultureInfo.GetCultureInfo("de-DE");  // ↳ Initialisiert German mit CultureInfo.GetCultureInfo("de-DE")
    public static decimal Round(decimal value)=>decimal.Round(value,2,MidpointRounding.AwayFromZero);  // ↳ Round liefert den gerundeten Wert aus (value,2,MidpointRounding.AwayFromZero)
    public static bool Valid(decimal value)=>value>=0 && value<=1_000_000_000m && value==Round(value);  // ↳ Valid liefert value>=0 && value<=1_000_000_000m && value…
    public static string Show(decimal value,bool signed=false)=>  // ↳ Show liefert (signed&&value>0?"+":"")+value.ToString…
        (signed&&value>0?"+":"")+value.ToString("N2",German)+" €";  // ↳ Verknüpft die Teilausdrücke mit +

    // No thousands separators, exponent, signs or implicit rounding in a player's asking price.
    public static bool TryUnit(string text,out decimal amount){  // ↳ Definiert TryUnit mit Rückgabetyp bool
        amount=0;  // ↳ Setzt amount auf 0
        var s=text.Trim().Replace('.',',');  // ↳ Initialisiert s mit text.Trim().Replace('.',',')
        int comma=s.IndexOf(',');  // ↳ Initialisiert comma mit s.IndexOf(',')
        if(s.Length is 0 or >13||comma==0||comma>=0&&(s.Length-comma is <2 or >3))return false;  // ↳ Liefert false, falls s.Length is 0 or >13||comma==0||comma>…
        if(!decimal.TryParse(s,NumberStyles.AllowDecimalPoint,German,out decimal value)||value<=0||!Valid(value))return false;  // ↳ Liefert false, falls !decimal.TryParse(s,NumberStyles…
        amount=value;  // ↳ Setzt amount auf value
        return true;  // ↳ Liefert true
    }  // ↳ Ende von TryUnit
}  // ↳ Ende von Euro
