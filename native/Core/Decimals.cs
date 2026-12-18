namespace Bloom;  // ↳ Ordnet die Typen dem Namensraum Bloom zu

// Since .NET 11 a cast from double or float to decimal keeps the exact binary value:
// (decimal)0.955 is 0.9549999999999999600319711134 and rounds to 0.95 instead of 0.96.
// Up to .NET 10 the cast kept 15 significant digits for double and 7 for float, so the
// game's prices, wages and shown lengths moved by a cent or a digit after the switch.
// Decimals.From converts the way .NET 8 to 10 did, on every runtime. It follows
// VarDecFromR8 and VarDecFromR4 of System.Decimal in dotnet/runtime 8.0 to 10.0
// (MIT licence, see native/Licenses/Dotnet-LICENSE.txt): scale to a 15 (7) digit
// integer with the same double operations, round half to even, then drop trailing
// zeros up to 14 (6) places. Game code converts floating values to decimal only here.
public static class Decimals  // ↳ Definiert die Klasse Decimals
{  // ↳ Beginn von Decimals
    const int MaxScale=28;  // ↳ Initialisiert MaxScale mit 28
    static readonly double[] Powers=[1,1e1,1e2,1e3,1e4,1e5,1e6,1e7,1e8,1e9,1e10,1e11,1e12,1e13,1e14,  // ↳ Initialisiert Powers mit [1,1e1,1e2,1e3,1e4,1e5,1e6,1e7,1e8,1e9…
        1e15,1e16,1e17,1e18,1e19,1e20,1e21,1e22,1e23,1e24,1e25,1e26,1e27,1e28];  // ↳ Ergänzt das Feld Powers

    public static decimal From(double value)  // ↳ Definiert From mit Rückgabetyp decimal
    {  // ↳ Beginn von From
        // A scale of 10^28 is just above 2^93, so exponents below -94 always round to zero.
        int exp=(int)((BitConverter.DoubleToUInt64Bits(value)>>52)&0x7FF)-1022;  // ↳ Initialisiert exp mit (int)((BitConverter.DoubleToUInt64Bits…
        if(exp<-94)return 0m;  // ↳ Liefert 0m, falls exp<-94
        if(exp>96)throw new OverflowException("Value was either too large or too small for a Decimal.");  // ↳ Lehnt die Eingabe mit OverflowException ab, falls exp>96
        bool negative=value<0;  // ↳ Initialisiert negative mit value<0
        double scaled=negative?-value:value;  // ↳ Initialisiert scaled mit je nach negative entweder -value oder value
        // log10(2) * 2^16 = 19728.3 estimates the decimal exponent.
        int power=14-((exp*19728)>>16);  // ↳ Initialisiert power mit 14-((exp*19728)>>16)
        if(power>=0)scaled*=Powers[power=Math.Min(power,MaxScale)];  // ↳ Multipliziert scaled mit Powers[power=Math.Min(power…, falls power>=0
        else if(power!=-1||scaled>=1e15)scaled/=Powers[-power];  // ↳ Sonst gilt die Bedingung power!=-1||scaled>=1e15
        else power=0;  // ↳ Führt den Alternativzweig aus
        if(scaled<1e14&&power<MaxScale){scaled*=10;power++;}  // ↳ Führt den Zweig aus, wenn scaled<1e14&&power<MaxScale
        ulong digits=(ulong)(long)Math.Round(scaled);  // ↳ Initialisiert digits mit (ulong)(long)Math.Round(scaled)
        return digits==0?0m:Compose(digits,power,Math.Min(power,14),negative);  // ↳ Liefert je nach digits==0 entweder 0m oder Compose(digits…
    }  // ↳ Ende von From

    public static decimal From(float value)  // ↳ Definiert From mit Rückgabetyp decimal
    {  // ↳ Beginn von From
        int exp=(int)((BitConverter.SingleToUInt32Bits(value)>>23)&0xFF)-126;  // ↳ Initialisiert exp mit (int)((BitConverter.SingleToUInt32Bits…
        if(exp<-94)return 0m;  // ↳ Liefert 0m, falls exp<-94
        if(exp>96)throw new OverflowException("Value was either too large or too small for a Decimal.");  // ↳ Lehnt die Eingabe mit OverflowException ab, falls exp>96
        bool negative=value<0;  // ↳ Initialisiert negative mit value<0
        double scaled=negative?-(double)value:value;  // ↳ Initialisiert scaled mit je nach negative entweder -(double)value oder value
        int power=6-((exp*19728)>>16);  // ↳ Initialisiert power mit 6-((exp*19728)>>16)
        if(power>=0)scaled*=Powers[power=Math.Min(power,MaxScale)];  // ↳ Multipliziert scaled mit Powers[power=Math.Min(power…, falls power>=0
        else if(power!=-1||scaled>=1e7)scaled/=Powers[-power];  // ↳ Sonst gilt die Bedingung power!=-1||scaled>=1e7
        else power=0;  // ↳ Führt den Alternativzweig aus
        if(scaled<1e6&&power<MaxScale){scaled*=10;power++;}  // ↳ Führt den Zweig aus, wenn scaled<1e6&&power<MaxScale
        uint digits=(uint)(int)Math.Round(scaled);  // ↳ Initialisiert digits mit (uint)(int)Math.Round(scaled)
        return digits==0?0m:Compose(digits,power,Math.Min(power,6),negative);  // ↳ Liefert je nach digits==0 entweder 0m oder Compose(digits…
    }  // ↳ Ende von From

    // Trailing zeros go in steps of 8, 4, 2 and 1 places, never more than spare.
    static decimal Compose(ulong digits,int power,int spare,bool negative)  // ↳ Definiert Compose mit Rückgabetyp decimal
    {  // ↳ Beginn von Compose
        if(power<0){  // ↳ Führt den Zweig aus, wenn power<0
            decimal whole=digits;  // ↳ Initialisiert whole mit digits
            for(int i=power;i<0;i++)whole*=10;  // ↳ Wiederholt den Schritt, solange i<0
            return negative?-whole:whole;  // ↳ Liefert je nach negative entweder -whole oder whole
        }  // ↳ Ende von Bedingung power<0
        foreach(int step in (ReadOnlySpan<int>)[8,4,2,1]){  // ↳ Verarbeitet jedes step aus (ReadOnlySpan<int>)[8,4,2,1]
            ulong unit=(ulong)Powers[step];  // ↳ Initialisiert unit mit (ulong)Powers[step]
            if(spare>=step&&digits%unit==0){digits/=unit;power-=step;spare-=step;}  // ↳ Führt den Zweig aus, wenn spare>=step&&digits%unit==0
        }  // ↳ Ende von Schleife über (ReadOnlySpan<int>)[8,4,2,1]
        return new decimal((int)(uint)digits,(int)(uint)(digits>>32),0,negative,(byte)power);  // ↳ Liefert ein neues Objekt vom Typ decimal
    }  // ↳ Ende von Compose
}  // ↳ Ende von Decimals
