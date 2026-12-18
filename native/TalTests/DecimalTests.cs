using System.Globalization;
using System.Reflection;
using System.Reflection.Emit;
using Bloom;
using Tal;

// Since .NET 11 (decimal)x keeps the exact binary value of a double or float. Prices,
// wages and shown lengths use Decimals.From, which converts like .NET 8 to 10. The
// expected texts below are what (decimal)x returned under .NET 8.0.34.
static class DecimalTests
{
    static void Check(bool ok,string text){if(!ok)throw new Exception("Dezimalumrechnung · "+text);}
    static string Text(decimal d)=>d.ToString(CultureInfo.InvariantCulture);
    static void Overflow(Func<decimal> convert,string text){
        try{convert();Check(false,text);}catch(OverflowException){}
    }

    // Positive control for the scan below: this conversion must be found.
    static decimal Direct(double value)=>(decimal)value;

    static readonly Dictionary<short,OperandType> Operands=typeof(OpCodes)
        .GetFields(BindingFlags.Public|BindingFlags.Static).Select(f=>(OpCode)f.GetValue(null)!)
        .ToDictionary(o=>o.Value,o=>o.OperandType);

    static bool Banned(MethodBase m)=>m.GetParameters() is [{ParameterType:var from}]&&
        (from==typeof(double)||from==typeof(float))&&
        (m.DeclaringType==typeof(decimal)&&(m.Name=="op_Explicit"||m is ConstructorInfo)||
         m.DeclaringType==typeof(Convert)&&m.Name=="ToDecimal");

    // Walks the IL of every method and reports calls of a floating to decimal conversion.
    static List<string> DirectConversions(Assembly assembly,out int methods){
        var found=new List<string>();methods=0;
        const BindingFlags all=BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Instance|
            BindingFlags.Static|BindingFlags.DeclaredOnly;
        foreach(var type in assembly.GetTypes())
        foreach(MethodBase method in type.GetMethods(all).Cast<MethodBase>().Concat(type.GetConstructors(all))){
            if(method.GetMethodBody()?.GetILAsByteArray() is not {} il)continue;
            methods++;
            for(int i=0;i<il.Length;){
                short code=il[i]==0xFE?(short)(0xFE00|il[i+1]):il[i];
                i+=il[i]==0xFE?2:1;
                var operand=Operands[code];
                if(operand==OperandType.InlineMethod){
                    MethodBase? target=null;
                    try{target=method.Module.ResolveMethod(BitConverter.ToInt32(il,i),
                        type.IsGenericType?type.GetGenericArguments():null,
                        method.IsGenericMethod?method.GetGenericArguments():null);}
                    catch(ArgumentException){}
                    if(target!=null&&Banned(target))found.Add($"{type.FullName}.{method.Name}");
                }
                i+=operand switch{
                    OperandType.InlineNone=>0,
                    OperandType.ShortInlineBrTarget or OperandType.ShortInlineI or OperandType.ShortInlineVar=>1,
                    OperandType.InlineVar=>2,
                    OperandType.InlineI8 or OperandType.InlineR=>8,
                    OperandType.InlineSwitch=>4+4*BitConverter.ToInt32(il,i),
                    _=>4};
            }
        }
        return found;
    }

    public static void Run(){
        foreach(var (value,expected) in new[]{(.955,"0.955"),(1.0/3,"0.333333333333333"),(2.675,"2.675"),(.1+.2,"0.3"),
            (1e15,"1000000000000000"),(123456789012345678.0,"123456789012346000"),(7.9e28,"79000000000000000000000000000"),
            (5e-29,"0"),(1.23e-20,"0.0000000000000000000123"),(-123.4567,"-123.4567"),(655.925,"655.925"),(0.0,"0"),(-0.0,"0")})
            Check(Text(Decimals.From(value))==expected,$"{value:R} ergibt {Text(Decimals.From(value))} statt {expected}");
        foreach(var (value,expected) in new[]{(14.1f,"14.1"),(.01f,"0.010"),(3.2f,"3.2"),(1e-7f,"0.0000001"),(16777216f,"16777220")})
            Check(Text(Decimals.From(value))==expected,$"{value:R}f ergibt {Text(Decimals.From(value))} statt {expected}");
        Overflow(()=>Decimals.From(1e29),"1e29");
        Overflow(()=>Decimals.From(double.NaN),"NaN");
        Overflow(()=>Decimals.From(float.PositiveInfinity),"Unendlich");
        // A price of 1 € at 95.5 % interest stays at 0.96 € as under .NET 8 to 10.
        Check(Euro.Round(1m*Decimals.From(.955))==.96m,"Cent an der Halbcent-Grenze");

        var control=DirectConversions(typeof(DecimalTests).Assembly,out _);
        Check(control.Contains("DecimalTests.Direct"),"Gegenprobe der Suche: "+string.Join(", ",control));
        int methods=0;var direct=new List<string>();
        foreach(var assembly in new[]{typeof(Euro).Assembly,typeof(Valley).Assembly}){
            direct.AddRange(DirectConversions(assembly,out int n));methods+=n;
        }
        Check(direct.Count==0,"direkte Umrechnung statt Decimals.From in "+string.Join(", ",direct.Distinct()));
        Check(methods>1000,"zu wenige Methoden durchsucht");
        Console.WriteLine($"OK Dezimalumrechnung · wie bis .NET 10 auf 15 Stellen, 0,955 bleibt 0,955 und ergibt 0,96 €, keine direkte Umrechnung in Kern und Spielregeln ({methods} Methoden)");
    }
}
