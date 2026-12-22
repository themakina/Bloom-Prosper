using System.Globalization;  // ↳ Importiert System.Globalization
using System.Reflection;  // ↳ Importiert System.Reflection
using System.Reflection.Emit;  // ↳ Importiert System.Reflection.Emit
using Bloom;  // ↳ Importiert Bloom
using Tal;  // ↳ Importiert Tal

// Since .NET 11 (decimal)x keeps the exact binary value of a double or float. Prices,
// wages and shown lengths use Decimals.From, which converts like .NET 8 to 10. The
// expected texts below are what (decimal)x returned under .NET 8.0.34.
static class DecimalTests  // ↳ Definiert die Klasse DecimalTests
{  // ↳ Beginn von DecimalTests
    static void Check(bool ok,string text){if(!ok)throw new Exception("Dezimalumrechnung · "+text);}  // ↳ Definiert die Aktion Check
    static string Text(decimal d)=>d.ToString(CultureInfo.InvariantCulture);  // ↳ Text liefert d.ToString(CultureInfo.InvariantCulture)
    static void Overflow(Func<decimal> convert,string text){  // ↳ Definiert die Aktion Overflow
        try{convert();Check(false,text);}catch(OverflowException){}  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
    }  // ↳ Ende von Overflow

    // Positive control for the scan below: this conversion must be found.
    static decimal Direct(double value)=>(decimal)value;  // ↳ Direct liefert (decimal)value

    static readonly Dictionary<short,OperandType> Operands=typeof(OpCodes)  // ↳ Initialisiert Operands mit typeof(OpCodes) .GetFields(BindingFlags…
        .GetFields(BindingFlags.Public|BindingFlags.Static).Select(f=>(OpCode)f.GetValue(null)!)  // ↳ Ergänzt die Argumente von typeof(OpCodes) .GetFields
        .ToDictionary(o=>o.Value,o=>o.OperandType);  // ↳ Ergänzt die Argumente von typeof(OpCodes) .GetFields…

    static bool Banned(MethodBase m)=>m.GetParameters() is [{ParameterType:var from}]&&  // ↳ Banned liefert m.GetParameters() is [{ParameterType:var…
        (from==typeof(double)||from==typeof(float))&&  // ↳ Ergänzt die Deklaration von Banned
        (m.DeclaringType==typeof(decimal)&&(m.Name=="op_Explicit"||m is ConstructorInfo)||  // ↳ Ergänzt die Deklaration von Banned
         m.DeclaringType==typeof(Convert)&&m.Name=="ToDecimal");  // ↳ Verknüpft die Teilausdrücke mit &&

    // Walks the IL of every method and reports calls of a floating to decimal conversion.
    static List<string> DirectConversions(Assembly assembly,out int methods){  // ↳ Definiert DirectConversions mit Rückgabetyp List<string>
        var found=new List<string>();methods=0;  // ↳ Initialisiert found mit ein neues Objekt vom Typ List<string>
        const BindingFlags all=BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Instance|  // ↳ Initialisiert all mit BindingFlags.Public|BindingFlags…
            BindingFlags.Static|BindingFlags.DeclaredOnly;  // ↳ Ergänzt den Wert für all
        foreach(var type in assembly.GetTypes())  // ↳ Verarbeitet jedes type aus assembly.GetTypes()
        foreach(MethodBase method in type.GetMethods(all).Cast<MethodBase>().Concat(type.GetConstructors(all))){  // ↳ Verarbeitet jedes method aus type.GetMethods(all).Cast<MethodBase>()…
            if(method.GetMethodBody()?.GetILAsByteArray() is not {} il)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls method.GetMethodBody()?.GetILAsByteArray…
            methods++;  // ↳ Erhöht methods um eins
            for(int i=0;i<il.Length;){  // ↳ Wiederholt den Schritt, solange i<il.Length
                short code=il[i]==0xFE?(short)(0xFE00|il[i+1]):il[i];  // ↳ Initialisiert code mit je nach il[i]==0xFE entweder (short)(0xFE00|il… oder il[i]
                i+=il[i]==0xFE?2:1;  // ↳ Ergänzt i um il[i]==0xFE?2:1
                var operand=Operands[code];  // ↳ Initialisiert operand mit Operands[code]
                if(operand==OperandType.InlineMethod){  // ↳ Führt den Zweig aus, wenn operand==OperandType.InlineMethod
                    MethodBase? target=null;  // ↳ Initialisiert target mit null
                    try{target=method.Module.ResolveMethod(BitConverter.ToInt32(il,i),  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
                        type.IsGenericType?type.GetGenericArguments():null,  // ↳ Übergibt type.IsGenericType?type…
                        method.IsGenericMethod?method.GetGenericArguments():null);}  // ↳ Übergibt method.IsGenericMethod?method…
                    catch(ArgumentException){}  // ↳ Behandelt ArgumentException
                    if(target!=null&&Banned(target))found.Add($"{type.FullName}.{method.Name}");  // ↳ Ergänzt $"{type.FullName}.{method.Name}" in found, falls target!=null&&Banned(target)
                }  // ↳ Ende von Bedingung operand==OperandType…
                i+=operand switch{  // ↳ Ergänzt i um operand switch{ OperandType…
                    OperandType.InlineNone=>0,  // ↳ Für OperandType.InlineNone gilt 0
                    OperandType.ShortInlineBrTarget or OperandType.ShortInlineI or OperandType.ShortInlineVar=>1,  // ↳ Für OperandType.ShortInlineBrT… gilt 1
                    OperandType.InlineVar=>2,  // ↳ Für OperandType.InlineVar gilt 2
                    OperandType.InlineI8 or OperandType.InlineR=>8,  // ↳ Für OperandType.InlineI8 or… gilt 8
                    OperandType.InlineSwitch=>4+4*BitConverter.ToInt32(il,i),  // ↳ Für OperandType.InlineSwitch gilt 4+4*BitConverter.ToInt32(il,i)
                    _=>4};  // ↳ Für _ gilt 4
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Schleife über type.GetMethods(all)…
        return found;  // ↳ Liefert found
    }  // ↳ Ende von DirectConversions

    public static void Run(){  // ↳ Definiert die Aktion Run
        foreach(var (value,expected) in new[]{(.955,"0.955"),(1.0/3,"0.333333333333333"),(2.675,"2.675"),(.1+.2,"0.3"),  // ↳ Setzt Run fort
            (1e15,"1000000000000000"),(123456789012345678.0,"123456789012346000"),(7.9e28,"79000000000000000000000000000"),  // ↳ Setzt Run fort
            (5e-29,"0"),(1.23e-20,"0.0000000000000000000123"),(-123.4567,"-123.4567"),(655.925,"655.925"),(0.0,"0"),(-0.0,"0")})  // ↳ Setzt Run fort
            Check(Text(Decimals.From(value))==expected,$"{value:R} ergibt {Text(Decimals.From(value))} statt {expected}");  // ↳ Prüft Text(Decimals.From(value))=…
        foreach(var (value,expected) in new[]{(14.1f,"14.1"),(.01f,"0.010"),(3.2f,"3.2"),(1e-7f,"0.0000001"),(16777216f,"16777220")})  // ↳ Setzt Run fort
            Check(Text(Decimals.From(value))==expected,$"{value:R}f ergibt {Text(Decimals.From(value))} statt {expected}");  // ↳ Prüft Text(Decimals.From(value))=…
        Overflow(()=>Decimals.From(1e29),"1e29");  // ↳ Ruft Overflow auf
        Overflow(()=>Decimals.From(double.NaN),"NaN");  // ↳ Ruft Overflow auf
        Overflow(()=>Decimals.From(float.PositiveInfinity),"Unendlich");  // ↳ Ruft Overflow auf
        // A price of 1 € at 95.5 % interest stays at 0.96 € as under .NET 8 to 10.
        Check(Euro.Round(1m*Decimals.From(.955))==.96m,"Cent an der Halbcent-Grenze");  // ↳ Prüft „Cent an der Halbcent-Grenze“

        var control=DirectConversions(typeof(DecimalTests).Assembly,out _);  // ↳ Initialisiert control mit DirectConversions(typeof(DecimalTests)…
        Check(control.Contains("DecimalTests.Direct"),"Gegenprobe der Suche: "+string.Join(", ",control));  // ↳ Prüft control.Contains("DecimalTests…
        int methods=0;var direct=new List<string>();  // ↳ Initialisiert methods mit 0
        foreach(var assembly in new[]{typeof(Euro).Assembly,typeof(Valley).Assembly}){  // ↳ Verarbeitet jedes assembly aus new[]{typeof(Euro).Assembly,typeof(Valley)…
            direct.AddRange(DirectConversions(assembly,out int n));methods+=n;  // ↳ Ruft direct.AddRange auf
        }  // ↳ Ende von Schleife über new[]{typeof(Euro).Assembly…
        Check(direct.Count==0,"direkte Umrechnung statt Decimals.From in "+string.Join(", ",direct.Distinct()));  // ↳ Prüft direct.Count==0
        Check(methods>1000,"zu wenige Methoden durchsucht");  // ↳ Prüft „zu wenige Methoden durchsucht“
        Console.WriteLine($"OK Dezimalumrechnung · wie bis .NET 10 auf 15 Stellen, 0,955 bleibt 0,955 und ergibt 0,96 €, keine direkte Umrechnung in Kern und Spielregeln ({methods} Methoden)");  // ↳ Gibt $"OK Dezimalumrechnung · wie bis… aus
        GermanNumbers();  // ↳ Zahlenformat unabhängig von der Spracheinstellung des Rechners (BP-105).
    }  // ↳ Ende von Run

    // Befund der Fertig-Liste (BP-105): Auf Rechnern ohne deutsche Spracheinstellung standen Zahlen ohne ausdrückliche Kultur
    // mit Punkt, etwa „9.8 h“ neben „1,07 m/s“, und große Summen ohne Tausenderpunkt, etwa „10777 m zu Fuß“. Measures.UseGerman
    // stellt das Spiel beim Start auf Deutsch, Measures.Count setzt den Tausenderpunkt in Summen über Jahre.
    static void GermanNumbers(){  // ↳ Simuliert einen englisch eingestellten Rechner und stellt danach den Spielstart nach.
        var game=CultureInfo.CurrentCulture;var others=CultureInfo.DefaultThreadCurrentCulture;  // ↳ Stand der Kernproben vor der Probe.
        try{  // ↳ Die übrigen Proben laufen danach mit demselben Format weiter.
            var english=CultureInfo.GetCultureInfo("en-US");  // ↳ Ein englisch eingestelltes Windows.
            CultureInfo.CurrentCulture=english;CultureInfo.DefaultThreadCurrentCulture=english;  // ↳ So startet der Prozess dort.
            Check($"{9.8:0.0} h"=="9.8 h","Gegenprobe: englische Einstellung schreibt einen Punkt");  // ↳ Ohne Umstellung bliebe der Befund bestehen.
            Measures.UseGerman();  // ↳ Derselbe Aufruf wie beim Start von Spiel und Proben.
            Check(CultureInfo.CurrentCulture.Name=="de-DE"&&$"{9.8:0.0} h"=="9,8 h"&&$"{1.07:0.00} m/s"=="1,07 m/s","Komma auch ohne ausdrückliche Kultur · "+$"{9.8:0.0} h");  // ↳ Wie „1,07 m/s“ aus Measures.
            string later=Task.Run(()=>$"{2.5:0.0} l").GetAwaiter().GetResult();  // ↳ Hintergrundaufgaben, etwa die lokale KI, formatieren ebenso.
            Check(later=="2,5 l","Komma auch in Hintergrundaufgaben · "+later);  // ↳ DefaultThreadCurrentCulture gilt für neue Threads.
            Check(Measures.Count(10777.4)=="10.777"&&Measures.Count(12)=="12"&&Measures.Count(1_234_567)=="1.234.567","Tausenderpunkt · "+Measures.Count(10777.4));  // ↳ Gerundet wie bisher mit „0“.
            var page=new YearPage(3,12345,10777,25000m,12000m,0,"pea",1500,0m);  // ↳ Ein starkes Jahr mit großen Summen.
            string text=Valley.PageText(page);  // ↳ Die Jahresseite der Hofchronik.
            Check(text.StartsWith("12.345 Stück geerntet · 10.777 verkauft · Ergebnis +13.000,00 €",StringComparison.Ordinal)&&text.EndsWith("mit 1.500 Stück.",StringComparison.Ordinal),"Jahresseite · "+text);  // ↳ Vorher „12345 Stück geerntet“.
            Console.WriteLine($"OK ZAHLEN DEUTSCH · englischer Rechner schreibt nach dem Start 9,8 h und 1,07 m/s, auch in Hintergrundaufgaben · Summen mit Tausenderpunkt, 10.777 m und „{text[..text.IndexOf(" ·",StringComparison.Ordinal)]}“");  // ↳ Meldet die geprüften Schreibweisen.
        }finally{CultureInfo.CurrentCulture=game;CultureInfo.DefaultThreadCurrentCulture=others;}  // ↳ Stellt den Stand der Kernproben wieder her.
    }  // ↳ Ende der Probe zum Zahlenformat
}  // ↳ Ende von DecimalTests
