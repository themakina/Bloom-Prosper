using System.Globalization;  // ↳ Importiert System.Globalization
namespace Bloom;  // ↳ Ordnet die Typen dem Namensraum Bloom zu

// Simulated quantities are stored in the unit named here. Display never writes back into physics.
public enum Unit { Kilogram, Litre, Metre, SquareMetre, CubicMetre, Hour, KilowattHour, Celsius, MetresPerSecond, Euro, Percent }  // ↳ Definiert die Aufzählung Unit
public static class Measures  // ↳ Definiert die Klasse Measures
{  // ↳ Beginn von Measures
    public static T MedianOfSorted<T>(IReadOnlyList<T> sorted) where T:System.Numerics.IFloatingPoint<T>{  // ↳ Erwartet aufsteigend sortierte Messwerte und erhält auch halbe Minuten oder Cent.
        if(sorted.Count==0)throw new ArgumentException("Für den Median fehlt eine Messung.",nameof(sorted));  // ↳ Eine leere Reihe ist keine gemessene Null.
        int middle=sorted.Count/2;  // ↳ Bei gerader Anzahl bezeichnet der Index den oberen der beiden mittleren Werte.
        if(sorted.Count%2!=0)return sorted[middle];  // ↳ Bei ungerader Anzahl steht genau ein Wert in der Mitte.
        return (sorted[middle-1]+sorted[middle])/T.CreateChecked(2);  // ↳ Mittelt beide Nachbarn vor der Rundung in der jeweiligen Ausgabe.
    }  // ↳ Ende der gemeinsamen Medianberechnung.

    static readonly CultureInfo German=CultureInfo.GetCultureInfo("de-DE");  // ↳ Initialisiert German mit CultureInfo.GetCultureInfo("de-DE")
    // Das Spiel ist deutsch. Zahlen stehen deshalb auf jedem Rechner mit Komma vor den Nachkommastellen und Punkt zwischen
    // den Tausendern, auch in Texten ohne ausdrückliche Kultur wie „{x:0.0} h“ (BP-105). Spiel und Kernproben rufen das beim
    // Start einmal auf. Gespeichert wird weiter kulturunabhängig über JSON und InvariantCulture.
    public static void UseGerman(){  // ↳ Stellt das Zahlenformat des ganzen Prozesses auf Deutsch, unabhängig von der Spracheinstellung.
        CultureInfo.DefaultThreadCurrentCulture=German;CultureInfo.DefaultThreadCurrentUICulture=German;  // ↳ Gilt auch für Hintergrundaufgaben, etwa die lokale KI.
        CultureInfo.CurrentCulture=German;CultureInfo.CurrentUICulture=German;  // ↳ Gilt sofort für den laufenden Thread.
    }  // ↳ Ende von UseGerman
    // Große Zählwerte mit Tausenderpunkt, etwa „10.777 m zu Fuß“. Gerundet wird wie bisher mit dem Format „0“.
    public static string Count(double value)=>value.ToString("#,0",German);  // ↳ Unter 1.000 bleibt die Zahl unverändert, etwa „12“.
    public static string Count(decimal value)=>value.ToString("#,0",German);  // ↳ Dieselbe Schreibweise für die Hofzähler aus Stats.
    public static string Count(long value)=>value.ToString("#,0",German);  // ↳ Ganze Stückzahlen, etwa aus der Hofchronik.
    // Gezählte Dinge in Meldungen und Kurzangaben stehen bei genau einem Stück in der Einzahl, sonst in der Mehrzahl mit
    // Tausenderpunkt (BP-105.06). Ein Verb im selben Satz richtet sich mit Verb nach derselben Zahl.
    public static string Count(long value,string one,string many)=>value==1?"1 "+one:Count(value)+" "+many;  // ↳ Etwa „1 Glas“, „0 Gläser“ und „1.200 Gläser“.
    // Das Verb nach einer Stückzahl. „Stück“ bleibt gleich, das Verb nicht: „1 Stück fehlt“, „2 Stück fehlen“ (BP-105.06).
    // Fehlende Menge einer Ware mit Malzeichen: „fehlt 1 × Rinnenset“, „fehlen 3 × Rinnenset“ (BP-105.06).
    public static string Lack(long value,string what)=>$"{Verb(value,"fehlt","fehlen")} {value} × {what}";  // ↳ Ort und Satzende stehen beim Aufrufer.
    public static string Verb(long value,string one,string many)=>value==1?one:many;  // ↳ Einzahl nur bei genau einem Stück, auch null zählt in der Mehrzahl.
    static (string Suffix,int Digits) Scale(Unit unit)=>unit switch {  // ↳ Scale liefert den passenden Fall für unit
        Unit.Kilogram=>("kg",3), Unit.Litre=>("l",2), Unit.Metre=>("m",2), Unit.SquareMetre=>("m²",2),  // ↳ Für Unit.Kilogram gilt ("kg",3)
        Unit.CubicMetre=>("m³",1),Unit.Hour=>("h",2),Unit.KilowattHour=>("kWh",3),Unit.Celsius=>("°C",1),  // ↳ Für Unit.CubicMetre gilt ("m³",1)
        Unit.MetresPerSecond=>("m/s",2),Unit.Euro=>("€",2),Unit.Percent=>("%",2), _=>throw new ArgumentOutOfRangeException(nameof(unit))};  // ↳ Für Unit.MetresPerSecond gilt ("m/s",2)
    public static decimal Step(Unit unit)=>Scale(unit).Digits switch {1=>.1m,2=>.01m,3=>.001m,_=>1m};  // ↳ Step liefert den passenden Fall für Scale(unit).Digits
    public static string Symbol(Unit unit)=>Scale(unit).Suffix;  // ↳ Symbol liefert Scale(unit).Suffix
    public static string Entry(decimal amount,Unit unit)=>  // ↳ Entry liefert je nach unit==Unit.Litre entweder amount.ToString… oder amount.ToString…
        unit==Unit.Litre?amount.ToString("0.0#",German):amount.ToString("F"+Scale(unit).Digits,German);  // ↳ Verknüpft die Teilausdrücke mit ==
    public static bool Fits(decimal amount,Unit unit,decimal min,decimal max)=>  // ↳ Fits liefert amount>=min&&amount<=max&&amount%Step(unit…
        amount>=min&&amount<=max&&amount%Step(unit)==0;  // ↳ Verknüpft die Teilausdrücke mit &&
    public static string Number(decimal value,Unit unit){  // ↳ Definiert Number mit Rückgabetyp string
        if(unit==Unit.Euro)return Entry(value,unit);  // ↳ Liefert Entry(value,unit), falls unit==Unit.Euro
        int digits=Scale(unit).Digits;  // ↳ Initialisiert digits mit Scale(unit).Digits
        return decimal.Round(value,digits,MidpointRounding.AwayFromZero)  // ↳ Liefert decimal.Round(value,digits…
            .ToString("#,##0."+new string('#',digits),German);  // ↳ Ergänzt die Argumente von decimal.Round(value,digits…
    }  // ↳ Ende von Number
    public static string Show(decimal value,Unit unit)=>Number(value,unit)+" "+Scale(unit).Suffix;  // ↳ Show liefert Number(value,unit)+" "+Scale(unit).Suffix
    // Gewicht ruhig lesbar (BP-105.06): unter einem Kilogramm in zehn Gramm, darüber in hundert Gramm. Abgerundet,
    // damit eine Anzeige nie mehr verspricht als vorhanden ist. Bienenstand, Weidetiere, Hühnerstall und Laub am Teich schreiben so.
    public static string Weight(long grams)=>grams==0?"0 kg":Math.Abs(grams)<1000?$"{grams/10*10} g":Show(grams/100/10m,Unit.Kilogram);  // ↳ Etwa 370 g, 2,1 kg und 1.234,5 kg statt drei Nachkommastellen.
    public static bool TryRead(string input,Unit unit,out decimal amount){  // ↳ Definiert TryRead mit Rückgabetyp bool
        amount=0;  // ↳ Setzt amount auf 0
        var s=input.Trim().Replace('.',',');  // ↳ Initialisiert s mit input.Trim().Replace('.',',')
        int comma=s.IndexOf(',');  // ↳ Initialisiert comma mit s.IndexOf(',')
        if(s.Length is 0 or >18||comma==0||comma>=0&&(s.Length==comma+1||s.Length-comma-1>Scale(unit).Digits))return false;  // ↳ Liefert false, falls s.Length is 0 or >18||comma==0||comma>…
        if(!decimal.TryParse(s,NumberStyles.AllowDecimalPoint|NumberStyles.AllowLeadingSign,German,out decimal value)  // ↳ Liefert false, falls !decimal.TryParse(s,NumberStyles…
            ||value<0&&unit!=Unit.Celsius&&unit!=Unit.Metre)return false;  // ↳ Ergänzt die Bedingung !decimal.TryParse(s,NumberStyles…
        amount=value;return true;  // ↳ Setzt amount auf value
    }  // ↳ Ende von TryRead
}  // ↳ Ende von Measures
