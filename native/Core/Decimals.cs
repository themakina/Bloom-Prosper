namespace Bloom;

// Since .NET 11 a cast from double or float to decimal keeps the exact binary value:
// (decimal)0.955 is 0.9549999999999999600319711134 and rounds to 0.95 instead of 0.96.
// Up to .NET 10 the cast kept 15 significant digits for double and 7 for float, so the
// game's prices, wages and shown lengths moved by a cent or a digit after the switch.
// Decimals.From converts the way .NET 8 to 10 did, on every runtime. It follows
// VarDecFromR8 and VarDecFromR4 of System.Decimal in dotnet/runtime 8.0 to 10.0
// (MIT licence, see native/Licenses/Dotnet-LICENSE.txt): scale to a 15 (7) digit
// integer with the same double operations, round half to even, then drop trailing
// zeros up to 14 (6) places. Game code converts floating values to decimal only here.
public static class Decimals
{
    const int MaxScale=28;
    static readonly double[] Powers=[1,1e1,1e2,1e3,1e4,1e5,1e6,1e7,1e8,1e9,1e10,1e11,1e12,1e13,1e14,
        1e15,1e16,1e17,1e18,1e19,1e20,1e21,1e22,1e23,1e24,1e25,1e26,1e27,1e28];

    public static decimal From(double value)
    {
        // A scale of 10^28 is just above 2^93, so exponents below -94 always round to zero.
        int exp=(int)((BitConverter.DoubleToUInt64Bits(value)>>52)&0x7FF)-1022;
        if(exp<-94)return 0m;
        if(exp>96)throw new OverflowException("Value was either too large or too small for a Decimal.");
        bool negative=value<0;
        double scaled=negative?-value:value;
        // log10(2) * 2^16 = 19728.3 estimates the decimal exponent.
        int power=14-((exp*19728)>>16);
        if(power>=0)scaled*=Powers[power=Math.Min(power,MaxScale)];
        else if(power!=-1||scaled>=1e15)scaled/=Powers[-power];
        else power=0;
        if(scaled<1e14&&power<MaxScale){scaled*=10;power++;}
        ulong digits=(ulong)(long)Math.Round(scaled);
        return digits==0?0m:Compose(digits,power,Math.Min(power,14),negative);
    }

    public static decimal From(float value)
    {
        int exp=(int)((BitConverter.SingleToUInt32Bits(value)>>23)&0xFF)-126;
        if(exp<-94)return 0m;
        if(exp>96)throw new OverflowException("Value was either too large or too small for a Decimal.");
        bool negative=value<0;
        double scaled=negative?-(double)value:value;
        int power=6-((exp*19728)>>16);
        if(power>=0)scaled*=Powers[power=Math.Min(power,MaxScale)];
        else if(power!=-1||scaled>=1e7)scaled/=Powers[-power];
        else power=0;
        if(scaled<1e6&&power<MaxScale){scaled*=10;power++;}
        uint digits=(uint)(int)Math.Round(scaled);
        return digits==0?0m:Compose(digits,power,Math.Min(power,6),negative);
    }

    // Trailing zeros go in steps of 8, 4, 2 and 1 places, never more than spare.
    static decimal Compose(ulong digits,int power,int spare,bool negative)
    {
        if(power<0){
            decimal whole=digits;
            for(int i=power;i<0;i++)whole*=10;
            return negative?-whole:whole;
        }
        foreach(int step in (ReadOnlySpan<int>)[8,4,2,1]){
            ulong unit=(ulong)Powers[step];
            if(spare>=step&&digits%unit==0){digits/=unit;power-=step;spare-=step;}
        }
        return new decimal((int)(uint)digits,(int)(uint)(digits>>32),0,negative,(byte)power);
    }
}
