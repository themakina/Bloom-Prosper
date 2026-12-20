using System.Text.Json.Serialization;  // ↳ Importiert System.Text.Json.Serialization

namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Litres by origin, complementary to the authoritative volume in Irrigation.
// A pre-existing barrel is never silently relabelled as pure rainwater.
public readonly record struct Blend(decimal Well=0,decimal Rain=0,decimal Pure=0,decimal Legacy=0)  // ↳ Definiert den Datensatz Blend
{  // ↳ Beginn von Blend
    [JsonIgnore] public decimal Litres=>Well+Rain+Pure+Legacy;  // ↳ Litres liefert Well+Rain+Pure+Legacy
    internal bool Valid=>Well>=0&&Rain>=0&&Pure>=0&&Legacy>=0&&Litres<=int.MaxValue;  // ↳ Valid liefert Well>=0&&Rain>=0&&Pure>=0&&Legacy>…
    public static Blend operator +(Blend a,Blend b)=>new(a.Well+b.Well,a.Rain+b.Rain,a.Pure+b.Pure,a.Legacy+b.Legacy);  // ↳ Setzt den Ausdruck fort
    public static Blend operator -(Blend a,Blend b)=>new(a.Well-b.Well,a.Rain-b.Rain,a.Pure-b.Pure,a.Legacy-b.Legacy);  // ↳ Setzt den Ausdruck fort
    public Blend Portion(decimal litres){  // ↳ Definiert Portion mit Rückgabetyp Blend
        if(litres<0||litres>Litres)throw new ArgumentOutOfRangeException(nameof(litres));  // ↳ Lehnt die Eingabe mit ArgumentOutOfRangeException ab, falls litres<0||litres>Litres
        if(litres==0)return default;  // ↳ Liefert default, falls litres==0
        if(litres==Litres)return this;  // ↳ Liefert this, falls litres==Litres
        decimal residual=litres,remaining=Litres;  // ↳ Legt residual, remaining vom Typ decimal an
        decimal Share(decimal available){  // ↳ Definiert die lokale Funktion Share
            if(available==0||residual==0)return 0;  // ↳ Liefert 0, falls available==0||residual==0
            decimal left=remaining-available;  // ↳ Initialisiert left mit remaining-available
            // Allocate any fractional residual to the last nonempty source, never to an absent one.
            decimal amount=Math.Clamp(decimal.Round(residual*available/remaining,12),Math.Max(0,residual-left),Math.Min(residual,available));  // ↳ Initialisiert amount mit den begrenzten Wert aus (decimal.Round(residual*available/remainin…
            remaining=left;residual-=amount;  // ↳ Setzt remaining auf left
            return amount;  // ↳ Liefert amount
        }  // ↳ Ende von Share
        return new(Share(Well),Share(Rain),Share(Pure),Share(Legacy));  // ↳ Liefert eine neue Instanz mit (Share(Well),Share(Rain),Share(Pure),Share…
    }  // ↳ Ende von Portion
}  // ↳ Ende von Blend

// Simplified closed carbonate buffer at 25 °C. These are game scenarios, not local measurements.
// Compute inorganic carbon from each source, mix it and alkalinity by volume, then solve charge balance.
public readonly record struct WaterValues(decimal Salt,decimal Ec,decimal Calcium,decimal Magnesium,decimal Alkalinity,double Ph)  // ↳ Definiert den Datensatz WaterValues
{  // ↳ Beginn von WaterValues
    public decimal Hardness=>Calcium/7.14m+Magnesium/4.34m;  // ↳ Hardness liefert Calcium/7.14m+Magnesium/4.34m
    const double K1=4.4668359215e-7,K2=4.6773514129e-11,Kw=1e-14;  // ↳ Legt K1, K2, Kw vom Typ double an
    static double Fraction(double h)=>(K1*h+2*K1*K2)/(h*h+K1*h+K1*K2);  // ↳ Fraction liefert (K1*h+2*K1*K2)/(h*h+K1*h+K1*K2)
    static double Carbon(double ph,double alk){  // ↳ Definiert Carbon mit Rückgabetyp double
        double h=Math.Pow(10,-ph);  // ↳ Initialisiert h mit Math.Pow(10,-ph)
        return (alk*.001+h-Kw/h)/Fraction(h);  // ↳ Liefert (alk*.001+h-Kw/h)/Fraction(h)
    }  // ↳ Ende von Carbon
    static double Balance(double carbon,double alkalinity){  // ↳ Definiert Balance mit Rückgabetyp double
        double lo=3,hi=11;  // ↳ Legt lo, hi vom Typ double an
        for(int i=0;i<42;i++){  // ↳ Wiederholt den Schritt, solange i<42
            double mid=(lo+hi)*.5,h=Math.Pow(10,-mid);  // ↳ Legt mid, h vom Typ double an
            if(carbon*Fraction(h)+Kw/h-h<alkalinity*.001)lo=mid;  // ↳ Setzt lo auf mid, falls carbon*Fraction(h)+Kw/h-h<alkalinity*…
            else hi=mid;  // ↳ Führt den Alternativzweig aus
        }  // ↳ Ende von Zählschleife
        return (lo+hi)*.5;  // ↳ Liefert (lo+hi)*.5
    }  // ↳ Ende von Balance
    public static decimal WellSalts(uint seed)=>.32m+(seed%4)*.26m;  // ↳ WellSalts liefert .32m+(seed%4)*.26m
    public static decimal SaltGrams(Blend blend,uint seed)=>WellSalts(seed)*(blend.Well+blend.Pure*.1m)+.032m*blend.Rain;  // ↳ SaltGrams liefert WellSalts(seed)*(blend.Well+blend.Pure*.1m…
    public static WaterValues? Mix(Blend mix,uint seed){  // ↳ Definiert Mix mit Rückgabetyp WaterValues?
        if(!mix.Valid||mix.Litres<=0||mix.Legacy>0)return null;  // ↳ Liefert null, falls !mix.Valid||mix.Litres<=0||mix.Legacy>0
        decimal salt=SaltGrams(mix,seed)/mix.Litres;  // ↳ Initialisiert salt mit SaltGrams(mix,seed)/mix.Litres
        decimal mineral=1+(seed%4)*.4m;  // ↳ Initialisiert mineral mit 1+(seed%4)*.4m
        decimal raw=mix.Well/mix.Litres,pure=mix.Pure/mix.Litres,rain=mix.Rain/mix.Litres;  // ↳ Legt raw, pure, rain vom Typ decimal an
        decimal rock=mineral*(raw+.1m*pure);  // ↳ Initialisiert rock mit mineral*(raw+.1m*pure)
        decimal alk=2*rock+.04m*rain;  // ↳ Initialisiert alk mit 2*rock+.04m*rain
        double carbon=(double)raw*Carbon(7.7,(double)(2*mineral))+(double)pure*Carbon(6.7,(double)(.2m*mineral))+  // ↳ Initialisiert carbon mit (double)raw*Carbon(7.7,(double)(2*mineral)…
            (double)rain*Carbon(5.8,.04);  // ↳ Verknüpft die Teilausdrücke mit *
        return new(salt,salt/.64m,42*rock+2*rain,11*rock+rain,alk,Balance(carbon,(double)alk));  // ↳ Liefert eine neue Instanz mit (salt,salt/.64m,42*rock+2*rain,11*rock…
    }  // ↳ Ende von Mix
    // EC of the root-zone extract, not EC of the incoming irrigation water.
    public static decimal? CropLimit(string crop)=>crop switch{  // ↳ CropLimit liefert den passenden Fall für crop
        "bean" or "carrot"=>1m,"radish"=>1.2m,"lettuce"=>1.3m,"tomato"=>2.5m,_=>null  // ↳ Für "bean" or "carrot" gilt 1m
    };  // ↳ Ende von CropLimit
}  // ↳ Ende von WaterValues

public enum WaterOrigin { Well, Can, Tank }  // ↳ Definiert die Aufzählung WaterOrigin
public sealed record WaterReading(int Day,WaterOrigin Place,Blend Sample,bool Lab);  // ↳ Definiert den Datensatz WaterReading
public sealed record WaterRecipe(decimal Well,decimal Barrel,bool Filter){  // ↳ Definiert den Datensatz WaterRecipe
    [JsonIgnore] public decimal Input=>Filter?2*Well:Well;  // ↳ Input liefert je nach Filter entweder 2*Well oder Well
    [JsonIgnore] public decimal Brine=>Input-Well;  // ↳ Brine liefert Input-Well
    [JsonIgnore] public decimal Energy=>Input*(Filter?.006m:0);  // ↳ Energy liefert Input*(Filter?.006m:0)
    [JsonIgnore] public decimal Price=>Filter?Bloom.Euro.Round(.25m+.06m*Input):0;  // ↳ Price liefert je nach Filter entweder Bloom.Euro.Round(… oder 0
    [JsonIgnore] public bool Valid=>Well is >=0 and <=12&&Barrel is >=0 and <=12&&  // ↳ Valid liefert Well is >=0 and <=12&&Barrel is >=0 and <…
        Well+Barrel is >0 and <=12&&Well%.1m==0&&Barrel%.1m==0&&(!Filter||Well>0);  // ↳ Verknüpft die Teilausdrücke mit +
}  // ↳ Ende von WaterRecipe

public sealed record FilterPower([property:JsonRequired] int Site,[property:JsonRequired] int KeepWh,[property:JsonRequired] decimal Well,  // ↳ Für genau eine Aufbereitung gelten Schuppen, Nachtreserve und Menge in der Kanne.
    [property:JsonRequired] decimal Charge,[property:JsonRequired] bool Held){  // ↳ Die Zusage enthält den angezeigten Speicherstand und seine Freigabe.
    [JsonIgnore] public WaterRecipe Recipe=>new(Well,0,true);  // ↳ Der unveränderte Diensttarif gilt als Vergleich.
    [JsonIgnore] public bool Valid=>Site>0&&KeepWh>=0&&KeepWh%10==0&&KeepWh<=Valley.Cooler.Capacity*1000&&  // ↳ Die Reserve in ganzen Speicherschritten vorgeben.
        Charge>=0&&Charge<=Valley.Cooler.Capacity&&Charge%.01m==0&&Recipe.Valid;  // ↳ Nur mögliche Angebote mit regulärer Filtermenge laden.
    [JsonIgnore] public decimal Battery=>Held?0:Math.Min(Math.Max(0,Charge-KeepWh/1000m),decimal.Floor(Recipe.Energy*100)/100);  // ↳ Nur volle 10 Wh aus der bereits gespeicherten Ladung nehmen.
    [JsonIgnore] public decimal Grid=>Recipe.Energy-Battery;  // ↳ Auch Bruchteile unterhalb eines Speicherschritts benötigen Netzstrom.
    [JsonIgnore] public decimal GridCost=>Bloom.Euro.Round(Grid*Valley.Cooler.Tariff);  // ↳ Auf den tatsächlichen Restbezug einmal den Netzpreis anwenden.
    [JsonIgnore] public decimal Saving=>decimal.Floor(Battery*Valley.Cooler.Tariff*100)/100;  // ↳ Nur vollständig durch Eigenstrom gedeckte Cent erstatten.
    [JsonIgnore] public decimal Discount=>GridCost+Saving;  // ↳ Der Dienst zieht den übernommenen Netzanteil und das Eigenstromguthaben vom Pauschalpreis ab.
    [JsonIgnore] public decimal Service=>Recipe.Price-Discount;  // ↳ Die Arbeit am Brunnen bleibt eine bezahlte Leistung.
    [JsonIgnore] public decimal Total=>Service+GridCost;  // ↳ Einmalige Gesamtbuchung mit dem tatsächlich benötigten Reststrom.
}  // ↳ Ohne ausdrückliche Anschlusswahl gilt weiterhin der volle Pauschalpreis.
public sealed record FilterMeter([property:JsonRequired] decimal Litres,[property:JsonRequired] decimal Battery,  // ↳ Nur auf dem Hof versorgte Aufbereitungen seit Beginn der Bilanz zählen.
    [property:JsonRequired] decimal GridCost,[property:JsonRequired] decimal Saved){  // ↳ Beträge gehören bereits zu den Wasserbuchungen.
    [JsonIgnore] public decimal Energy=>new WaterRecipe(Litres,0,true).Energy;  // ↳ Die Energie je Eingangsliter ist auch für die Summe linear.
    [JsonIgnore] public decimal Grid=>Energy-Battery;  // ↳ Der Netzanteil ergibt sich aus der Energiebilanz.
    internal bool Valid(decimal rejected,decimal paid)=>Litres>0&&Litres<=rejected&&Litres%.1m==0&&  // ↳ Die produzierte Reinwassermenge entspricht dem Konzentrat.
        Battery>=0&&Battery<=Energy&&Battery%.01m==0&&Bloom.Euro.Valid(GridCost)&&GridCost<=paid&&  // ↳ Keine Entnahme ohne passenden Verbrauch oder mehrfach gezahlte Gebühr zulassen.
        GridCost<=2*Grid*Valley.Cooler.Tariff&&Bloom.Euro.Valid(Saved)&&Saved<=Battery*Valley.Cooler.Tariff;  // ↳ Gerundete Cent kosten höchstens das Doppelte des exakten Restpreises.
}  // ↳ Stromkosten der Kühlräume bleiben getrennt.
public sealed class WaterLedger  // ↳ Definiert die Klasse WaterLedger
{  // ↳ Beginn von WaterLedger
    // One mineral balance for the whole farm, with a sparse root-zone reservoir per used bed.
    public uint Seed;  // ↳ Legt Seed vom Typ uint an
    public decimal InitialTotal,InitialLegacy,Withdrawn,Caught,Rejected;  // ↳ Legt InitialTotal, InitialLegacy, Withdrawn, Caught, Rejected vom Typ decimal an
    public Blend Can,Tank,Used;  // ↳ Legt Can, Tank, Used vom Typ Blend an
    public Dictionary<int,decimal> Root=[];  // ↳ Initialisiert Root mit []
    // Source of the last actual application, kept apart from the salt mass.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public Dictionary<int,Blend>? LastDose;  // ↳ Legt LastDose vom Typ Dictionary<int,Blend>? an
    [JsonIgnore] internal Dictionary<int,Blend> Applied=>LastDose??=[];  // ↳ Applied liefert LastDose??=[]
    public decimal Out;  // ↳ Legt Out vom Typ decimal an
    // Cash is paid once, on collection. Unrounded cost shares follow mixed water
    // through the two vessels. A final withdrawal takes the entire residual.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public FilterMeter? Power;  // ↳ Alte Wasserbücher enthalten keine selbst versorgten Aufträge.
    public decimal TreatmentPaid,CanCost,TankCost;  // ↳ Legt TreatmentPaid, CanCost, TankCost vom Typ decimal an
    [JsonIgnore] public decimal AppliedCost=>TreatmentPaid-CanCost-TankCost;  // ↳ AppliedCost liefert TreatmentPaid-CanCost-TankCost
    static decimal Share(ref decimal amount,decimal litres,decimal available){  // ↳ Definiert Share mit Rückgabetyp decimal
        if(litres==0||amount==0)return 0;  // ↳ Liefert 0, falls litres==0||amount==0
        decimal taken=available==litres?amount:decimal.Round(amount*litres/available,12);  // ↳ Initialisiert taken mit je nach available==litres entweder amount oder decimal.Round…
        amount-=taken;  // ↳ Zieht taken von amount ab
        return taken;  // ↳ Liefert taken
    }  // ↳ Ende von Share
    public List<WaterReading> Samples=[];  // ↳ Initialisiert Samples mit []
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public WaterRecipe? Favourite;  // ↳ Legt Favourite vom Typ WaterRecipe? an
    public int Since;  // ↳ Legt Since vom Typ int an
    public decimal SoilEc(int id)=>Root.GetValueOrDefault(id)/6.4m;  // ↳ SoilEc liefert Root.GetValueOrDefault(id)/6.4m
    public decimal BrineGrams()=>Rejected*WaterValues.WellSalts(Seed)*1.9m;  // ↳ BrineGrams liefert Rejected*WaterValues.WellSalts(Seed)*1.9m
    public decimal TotalGrams()=>Withdrawn*WaterValues.WellSalts(Seed)+Caught*.032m;  // ↳ TotalGrams liefert Withdrawn*WaterValues.WellSalts(Seed)…
    public decimal FoundGrams()=>Out+Root.Values.Sum()+WaterValues.SaltGrams(Can+Tank,Seed)+BrineGrams();  // ↳ FoundGrams liefert Out+Root.Values.Sum()+WaterValues…

    public bool Valid(Irrigation w,int day,uint seed){  // ↳ Definiert Valid mit Rückgabetyp bool
        if(Seed!=seed||Since<1||Since>day||InitialTotal<0||InitialTotal>w.Total||InitialLegacy is <0 or >72||  // ↳ Liefert false, falls Seed!=seed||Since<1||Since>day||InitialT…
           Withdrawn<0||Caught<0||Rejected<0||Withdrawn>72m*(day-Since+1)||Caught>24m*(day-Since)||  // ↳ Verknüpft die Teilausdrücke mit <
           Power!=null&&!Power.Valid(Rejected,TreatmentPaid)||  // ↳ Keine Strombelege ohne entsprechende Wassermenge laden.
           !Bloom.Euro.Valid(TreatmentPaid)||TreatmentPaid>Rejected*2.7m||TreatmentPaid<Rejected*.1m||  // ↳ Ergänzt die Bedingung Seed!=seed||Since<1||Since>day||InitialTot…
           CanCost<0||TankCost<0||CanCost>Can.Litres*2.7m||TankCost>Tank.Litres*2.7m||AppliedCost<0||  // ↳ Verknüpft die Teilausdrücke mit <
           Rejected*2>Withdrawn||Out<0||!Can.Valid||!Tank.Valid||!Used.Valid||  // ↳ Verknüpft die Teilausdrücke mit >
           Can.Litres!=w.Can||Tank.Litres!=w.Reserve||InitialTotal+Used.Litres+Rejected!=w.Total||  // ↳ Verknüpft die Teilausdrücke mit !=
           Can+Tank+Used!=new Blend(Withdrawn-2*Rejected,Caught,Rejected,InitialLegacy)||  // ↳ Verknüpft die Teilausdrücke mit !=
           Root==null||Root.Any(kv=>kv.Key<=0||kv.Value<=0)||Math.Abs(TotalGrams()-FoundGrams())>.00000001m||  // ↳ Verknüpft die Teilausdrücke mit ==
           Favourite is {Valid:false}||Samples is not {Count:<=24})return false;  // ↳ Ergänzt die Bedingung Seed!=seed||Since<1||Since>day||InitialTot…
        int previous=day;  // ↳ Initialisiert previous mit day
        foreach(var s in Samples){  // ↳ Verarbeitet jedes s aus Samples
            if(s==null||s.Day<Since||s.Day>previous||!Enum.IsDefined(s.Place)||!s.Sample.Valid||  // ↳ Liefert false, falls s==null||s.Day<Since||s…
                s.Sample.Litres!=.1m||s.Sample.Legacy!=0||s.Place==WaterOrigin.Well&&s.Sample!=new Blend(.1m))return false;  // ↳ Verknüpft die Teilausdrücke mit !=
            previous=s.Day;  // ↳ Setzt previous auf s.Day
        }  // ↳ Ende von Schleife über Samples
        return true;  // ↳ Liefert true
    }  // ↳ Ende von Valid

    internal void Collect(decimal rain){Caught+=rain;Tank+=new Blend(Rain:rain);}  // ↳ Definiert die Aktion Collect
    internal void Fill(decimal litres,bool filter=false,FilterPower? supply=null){  // ↳ Erst vor Ort gehen Kosten und Strom mit der neuen Mischung ins Wasserbuch ein.
        Withdrawn+=filter?2*litres:litres;  // ↳ Ergänzt Withdrawn um filter?2*litres:litres
        if(filter){  // ↳ Führt den Zweig aus, wenn filter
            decimal price=supply?.Total??new WaterRecipe(litres,0,true).Price;  // ↳ Die Kanne erhält den tatsächlich bezahlten Anteil.
            if(supply!=null)Power=new((Power?.Litres??0)+litres,(Power?.Battery??0)+supply.Battery,  // ↳ Die dienstliche Pauschale löst keine Buchung am Hofzähler aus.
                (Power?.GridCost??0)+supply.GridCost,(Power?.Saved??0)+supply.Saving);  // ↳ Erfassung zur Kontrolle ohne erneute Zahlung.
            TreatmentPaid+=price;CanCost+=price;  // ↳ Ergänzt TreatmentPaid um price
            Rejected+=litres;Can+=new Blend(Pure:litres);  // ↳ Ergänzt Rejected um litres
        }  // ↳ Ende von Bedingung filter
        else Can+=new Blend(litres);  // ↳ Führt den Alternativzweig aus
    }  // ↳ Ende von Fill
    internal void Move(decimal litres,bool toTank){  // ↳ Definiert die Aktion Move
        var part=(toTank?Can:Tank).Portion(litres);  // ↳ Initialisiert part mit (toTank?Can:Tank).Portion(litres)
        if(toTank){  // ↳ Führt den Zweig aus, wenn toTank
            TankCost+=Share(ref CanCost,litres,Can.Litres);  // ↳ Ergänzt TankCost um Share(ref CanCost,litres,Can…
            Can-=part;Tank+=part;  // ↳ Zieht part von Can ab
        }else{  // ↳ Ende von Bedingung toTank
            CanCost+=Share(ref TankCost,litres,Tank.Litres);  // ↳ Ergänzt CanCost um Share(ref TankCost,litres,Tank…
            Tank-=part;Can+=part;  // ↳ Zieht part von Tank ab
        }  // ↳ Ende von Alternativzweig
    }  // ↳ Ende von Move
    internal Blend Consume(decimal litres,WaterOrigin source,int bed=0,decimal runoff=0){  // ↳ Definiert Consume mit Rückgabetyp Blend
        Blend part;  // ↳ Legt part vom Typ Blend an
        switch(source){  // ↳ Wählt den Fall für source
            case WaterOrigin.Well:Withdrawn+=litres;part=new(litres);break;  // ↳ Behandelt den Wert WaterOrigin.Well
            case WaterOrigin.Tank:part=Tank.Portion(litres);Share(ref TankCost,litres,Tank.Litres);Tank-=part;break;  // ↳ Behandelt den Wert WaterOrigin.Tank
            default:part=Can.Portion(litres);Share(ref CanCost,litres,Can.Litres);Can-=part;break;  // ↳ Behandelt alle übrigen Werte
        }  // ↳ Ende von Fallunterscheidung für source
        Used+=part;  // ↳ Ergänzt Used um part
        var salt=WaterValues.SaltGrams(part,Seed);  // ↳ Initialisiert salt mit WaterValues.SaltGrams(part,Seed)
        if(bed==0)Out+=salt;  // ↳ Ergänzt Out um salt, falls bed==0
        else {  // ↳ Führt den Alternativzweig aus
            if(litres>0)Applied[bed]=part;  // ↳ Setzt Applied[bed] auf part, falls litres>0
            if(salt>0)Root[bed]=Root.GetValueOrDefault(bed)+salt;  // ↳ Setzt Root[bed] auf Root.GetValueOrDefault(bed)+salt, falls salt>0
            if(runoff>0)Leach(bed,runoff/(10+runoff));  // ↳ Ruft Leach auf, falls runoff>0
        }  // ↳ Ende von Alternativzweig
        return part;  // ↳ Liefert part
    }  // ↳ Ende von Consume
    internal void Leach(int id,decimal fraction){  // ↳ Definiert die Aktion Leach
        if(!Root.TryGetValue(id,out var before))return;  // ↳ Beendet den Aufruf, falls !Root.TryGetValue(id,out var before)
        decimal after=Math.Min(before,decimal.Round(before*(1-fraction),12));  // ↳ Initialisiert after mit den kleineren Wert aus (before,decimal.Round(before*(1-fraction)…
        Out+=before-after;  // ↳ Ergänzt Out um before-after
        if(after==0)Root.Remove(id);  // ↳ Entfernt id aus Root, falls after==0
        else Root[id]=after;  // ↳ Führt den Alternativzweig aus
    }  // ↳ Ende von Leach
}  // ↳ Ende von WaterLedger
