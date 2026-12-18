using Bloom;  // ↳ Importiert Bloom
using System.Text.Json.Serialization;  // ↳ Importiert System.Text.Json.Serialization

namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

/// <summary>One finite well, a hand can and the optional shared rain barrel. Legacy moisture goals use whole litres. Metered doses use centilitres.</summary>
public sealed class Irrigation  // ↳ Definiert die Klasse Irrigation
{  // ↳ Beginn von Irrigation
    internal const int Quota = 72;  // ↳ Initialisiert Quota mit 72
    const int PointsPerLitre = 10;  // ↳ Initialisiert PointsPerLitre mit 10

    public int LitresPerCan => 12;  // ↳ LitresPerCan liefert 12
    public int WellCapacity => Quota;  // ↳ WellCapacity liefert Quota
    public int TankCapacity => 60;  // ↳ TankCapacity liefert 60
    public int RainCollection => 24;  // ↳ RainCollection liefert 24

    // The current map has one regional weather cell. Newly dug beds inherit its
    // exposed topsoil reservoir. Planted beds have their own daily uptake.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)]  // ↳ Legt OpenGround vom Typ int an
    public int OpenGround;  // ↳ Ergänzt das Feld OpenGround
    // Fraction of outdoor surfaces still covered at midnight. It is not
    // stored irrigation water and may never increase the usable supply.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)]  // ↳ Legt SnowAtDawn vom Typ int an
    public int SnowAtDawn;  // ↳ Ergänzt das Feld SnowAtDawn
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public WaterLedger? Quality;  // ↳ Legt Quality vom Typ WaterLedger? an
    public decimal Can, Well = Quota;  // ↳ Legt Can, Well vom Typ decimal an
    public decimal Reserve;  // ↳ Legt Reserve vom Typ decimal an
    public decimal Daily, Total, Pumped;  // ↳ Legt Daily, Total, Pumped vom Typ decimal an
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public StationProgram? Program;  // ↳ Legt Program vom Typ StationProgram? an
    public StationProgram Settings()=>Program??new();  // ↳ Settings liefert Program oder ersatzweise new()
    public void RemoveStation(){Program=null;Limit=55;Auto=true;}  // ↳ Definiert die Aktion RemoveStation
    public int Limit = 55;  // ↳ Initialisiert Limit mit 55
    public bool Auto = true;  // ↳ Initialisiert Auto mit true

    // Called exactly once after Game.Finish. Only a built collector can receive rain.
    public void Dawn(bool rain)  // ↳ Definiert die Aktion Dawn
    {  // ↳ Beginn von Dawn
        Validate();  // ↳ Ruft Validate auf
        decimal nextReserve = rain ? Math.Min(TankCapacity, Reserve + RainCollection) : Reserve;  // ↳ Initialisiert nextReserve mit je nach rain entweder Math.Min… oder Reserve
        if (Total + Quota + Can + nextReserve > int.MaxValue)  // ↳ Lehnt die Eingabe mit InvalidDataException ab, falls Total + Quota + Can + nextReserve > int…
            throw new InvalidDataException("Wasserzähler außerhalb des Messbereichs.");  // ↳ Lehnt die Eingabe mit InvalidDataException ab
        Well = Quota;  // ↳ Setzt Well auf Quota
        Daily = 0;  // ↳ Setzt Daily auf 0
        Quality?.Collect(nextReserve-Reserve);  // ↳ Setzt Dawn fort
        Reserve = nextReserve;  // ↳ Setzt Reserve auf nextReserve
    }  // ↳ Ende von Dawn

    public decimal Fill()  // ↳ Definiert Fill mit Rückgabetyp decimal
    {  // ↳ Beginn von Fill
        Validate();  // ↳ Ruft Validate auf
        decimal litres = Math.Min(Well, LitresPerCan - Can);  // ↳ Initialisiert litres mit den kleineren Wert aus (Well, LitresPerCan - Can)
        Quality?.Fill(litres);  // ↳ Setzt Fill fort
        Well -= litres;  // ↳ Zieht litres von Well ab
        Can += litres;  // ↳ Ergänzt Can um litres
        return litres;  // ↳ Liefert litres
    }  // ↳ Ende von Fill

    public decimal Store()  // ↳ Definiert Store mit Rückgabetyp decimal
    {  // ↳ Beginn von Store
        Validate();  // ↳ Ruft Validate auf
        decimal litres = Math.Min(Can, TankCapacity - Reserve);  // ↳ Initialisiert litres mit den kleineren Wert aus (Can, TankCapacity - Reserve)
        Quality?.Move(litres,true);  // ↳ Setzt Store fort
        Can -= litres;  // ↳ Zieht litres von Can ab
        Reserve += litres;  // ↳ Ergänzt Reserve um litres
        return litres;  // ↳ Liefert litres
    }  // ↳ Ende von Store

    static int Litres(int points) => (points + PointsPerLitre - 1) / PointsPerLitre;  // ↳ Litres liefert (points + PointsPerLitre - 1) /…

    // Rain has already entered exposed beds. A sheltered crop may still have a deficit.
    internal static int Deficit(Tile bed)  // ↳ Definiert Deficit mit Rückgabetyp int
    {  // ↳ Beginn von Deficit
        if (!bed.Bed || bed.Crop == "" || bed.Water) return 0;  // ↳ Liefert 0, falls !bed.Bed || bed.Crop == "" || bed.Water
        if (bed.Soil is null || bed.Crop is null || !bed.Soil.ValidMoisture ||  // ↳ Lehnt die Eingabe mit InvalidDataException ab, falls bed.Soil is null || bed.Crop is null ||…
            !Valley.Content.Goods.TryGetValue(bed.Crop, out var crop) || crop.Days < 1)  // ↳ Ergänzt die Bedingung bed.Soil is null || bed.Crop is null ||…
            throw new InvalidDataException("Ungültige Pflanze oder Bodenfeuchte.");  // ↳ Lehnt die Eingabe mit InvalidDataException ab
        return bed.Ready ? 0 : Math.Max(0, Planting.For(bed).Water - bed.Soil.Moisture);  // ↳ Liefert je nach bed.Ready entweder 0 oder Math.Max(0,…
    }  // ↳ Ende von Deficit

    // A reference bed holds 10 l at saturation. Scale the volume per
    // moisture point and draw whole centilitres from the same water ledger.
    static decimal ToLitres(Tile bed,decimal points)=>decimal.Ceiling(Math.Max(0,points)*Decimals.From(bed.SquareMetres)*2.5m)/100m;  // ↳ Rechnet fehlende Feuchte in Liter um. Je m² entsprechen 100 Prozentpunkte 2,5 l.
    public static decimal After(Tile bed,decimal litres)=>Math.Min(100m,decimal.Floor((bed.Soil.ExactMoisture+litres*40m/Decimals.From(bed.SquareMetres))*10m+.00000001m)/10m);  // ↳ Verteilt die Wassergabe auf die tatsächliche Fläche und deckelt die Feuchte bei 100 %.
    internal static decimal Missing(Tile bed){  // ↳ Definiert Missing mit Rückgabetyp decimal
        int points=Deficit(bed);  // ↳ Initialisiert points mit Deficit(bed)
        return points==0?0:ToLitres(bed,points-bed.Soil.Centilitres*.1m);  // ↳ Liefert je nach points==0 entweder 0 oder ToLitres(bed…
    }  // ↳ Ende von Missing

    // Resolve demand at the bed. Rain, growth and nightfall can invalidate a forecast.
    public int Need(Tile bed) => Need(bed,null);  // ↳ Need liefert Need(bed,null)
    public int Need(Tile bed,int? target)  // ↳ Definiert Need mit Rückgabetyp int
    {  // ↳ Beginn von Need
        if(target is <0 or >100)throw new ArgumentOutOfRangeException(nameof(target));  // ↳ Lehnt die Eingabe mit ArgumentOutOfRangeException ab, falls target is <0 or >100
        int gap=Deficit(bed);  // ↳ Initialisiert gap mit Deficit(bed)
        if(gap==0)return 0;  // ↳ Liefert 0, falls gap==0
        if(bed.SquareMetres!=4)return (int)decimal.Ceiling(ToLitres(bed,Math.Max(gap,(target??100)-bed.Soil.Moisture)-bed.Soil.Centilitres*.1m));  // ↳ Liefert (int)decimal.Ceiling(ToLitres(bed,Math.Max…, falls bed.SquareMetres!=4
        return Litres(Math.Max(gap,(target??100)-bed.Soil.Moisture));  // ↳ Liefert Litres(Math.Max(gap,(target??100)-bed.Soil…
    }  // ↳ Ende von Need

    // A null dose retains the pre-0.2.0.21 whole-litre moisture target.
    // Zero adapts exactly to the current deficit. A fixed amount is capped at saturation.
    internal static bool ValidDose(decimal? dose) => dose==null||Measures.Fits(dose.Value,Unit.Litre,0,10);  // ↳ ValidDose liefert dose==null||Measures.Fits(dose.Value,Unit…

    internal static bool ValidPour(decimal? dose,Tile? bed)=>ValidDose(dose)||  // ↳ ValidPour liefert ValidDose(dose)|| bed is…
        bed is {SquareMetres:>4}&&dose is >10 and <=84&&dose%.01m==0;  // ↳ Verknüpft die Teilausdrücke mit &&
    public decimal Required(Tile bed,int? target,decimal? dose)  // ↳ Definiert Required mit Rückgabetyp decimal
    {  // ↳ Beginn von Required
        if(dose==null){  // ↳ Führt den Zweig aus, wenn dose==null
            int need=Need(bed,target);  // ↳ Initialisiert need mit Need(bed,target)
            if(need==0||bed.SquareMetres==4)return need;  // ↳ Liefert need, falls need==0||bed.SquareMetres==4
            return ToLitres(bed,Math.Max(target??100,Planting.For(bed).Water)-bed.Soil.ExactMoisture);  // ↳ Liefert ToLitres(bed,Math.Max(target??100,Planting…
        }  // ↳ Ende von Bedingung dose==null
        if(!ValidPour(dose,bed)||target!=null)throw new ArgumentOutOfRangeException(nameof(dose));  // ↳ Lehnt die Eingabe mit ArgumentOutOfRangeException ab, falls !ValidPour(dose,bed)||target!=null
        decimal gap=Missing(bed);  // ↳ Initialisiert gap mit Missing(bed)
        if(gap==0||dose==0)return gap;  // ↳ Liefert gap, falls gap==0||dose==0
        return Math.Min(dose.Value,ToLitres(bed,100-bed.Soil.ExactMoisture));  // ↳ Liefert den kleineren Wert aus (dose.Value,ToLitres(bed,100-bed.Soil…
    }  // ↳ Ende von Required

    public WaterPreview Preview(Tile bed,int? target,decimal? dose)  // ↳ Definiert Preview mit Rückgabetyp WaterPreview
    {  // ↳ Beginn von Preview
        decimal need=Required(bed,target,dose);  // ↳ Initialisiert need mit Required(bed,target,dose)
        decimal draw=0,can=Can,apply=0;  // ↳ Legt draw, can, apply vom Typ decimal an
        while(apply<need){  // ↳ Wiederholt den Block, solange apply<need
            if(can<need-apply&&draw<Well){  // ↳ Führt den Zweig aus, wenn can<need-apply&&draw<Well
                decimal refill=Math.Min(Well-draw,LitresPerCan-can);can+=refill;draw+=refill;  // ↳ Initialisiert refill mit den kleineren Wert aus (Well-draw,LitresPerCan-can)
            }  // ↳ Ende von Bedingung can<need-apply&&draw<Well
            if(can==0)break;  // ↳ Verlässt den aktuellen Fall oder die Schleife, falls can==0
            decimal give=Math.Min(can,need-apply);apply+=give;can-=give;  // ↳ Initialisiert give mit den kleineren Wert aus (can,need-apply)
        }  // ↳ Ende von while-Schleife
        decimal start=bed.Soil.ExactMoisture;  // ↳ Initialisiert start mit bed.Soil.ExactMoisture
        int goal=bed.Soil.Moisture+Deficit(bed);  // ↳ Initialisiert goal mit bed.Soil.Moisture+Deficit(bed)
        return new(start,After(bed,apply),goal,need,apply,draw,Can+draw-apply,Well-draw){SquareMetres=Decimals.From(bed.SquareMetres)};  // ↳ Liefert eine neue Instanz mit (start,After(bed,apply),goal,need,apply…
    }  // ↳ Ende von Preview

    public decimal Water(Tile bed) => Water(bed,null);  // ↳ Water liefert Water(bed,null)
    internal decimal Water(Tile bed,int? target) => Give(bed,target,null);  // ↳ Water liefert Give(bed,target,null)
    internal decimal Give(Tile bed,int? target,decimal? dose,TrialBook? studies=null)  // ↳ Definiert Give mit Rückgabetyp decimal
    {  // ↳ Beginn von Give
        Validate();  // ↳ Ruft Validate auf
        decimal litres=Math.Min(Can,Required(bed,target,dose));  // ↳ Initialisiert litres mit den kleineren Wert aus (Can,Required(bed,target,dose))
        if(litres==0)return 0;  // ↳ Liefert 0, falls litres==0
        Apply(bed,litres,WaterOrigin.Can,studies);  // ↳ Ruft Apply auf
        return litres;  // ↳ Liefert litres
    }  // ↳ Ende von Give

    internal decimal ContinuePour(Tile bed,decimal remainder,TrialBook? studies){  // ↳ Setzt den offenen Teil derselben Gabe nach dem Nachfüllen oder Laden fort.
        Validate();  // ↳ Ruft Validate auf
        decimal amount=Math.Min(Can,Math.Min(remainder,ToLitres(bed,100-bed.Soil.ExactMoisture)));  // ↳ Begrenzt die Gabe durch Kanneninhalt, offene Auftragsmenge und freie Bodenaufnahme.
        if(amount>0)Apply(bed,amount,WaterOrigin.Can,studies);  // ↳ Ruft Apply auf, falls amount>0
        return amount;  // ↳ Liefert amount
    }  // ↳ Ende von ContinuePour
    public decimal Sprinkle(IEnumerable<Tile> covered)  // ↳ Definiert Sprinkle mit Rückgabetyp decimal
    {  // ↳ Beginn von Sprinkle
        Validate();  // ↳ Ruft Validate auf
        return Dispense(covered,Auto,Limit,Settings(),true);  // ↳ Liefert Dispense(covered,Auto,Limit,Settings()…
    }  // ↳ Ende von Sprinkle

    internal decimal Dispense(IEnumerable<Tile> covered,bool on,int limit,StationProgram program,bool commit,TrialBook? studies=null)=>  // ↳ Dispense liefert Supply(covered,on,limit,program,commit…
        Supply(covered,on,limit,program,commit,studies,null);  // ↳ Ruft Supply auf

    // reached nennt jedes Beet, das die Verteilung erreicht, auch in der Vorschau ohne commit.
    internal decimal Supply(IEnumerable<Tile> covered,bool on,int limit,StationProgram program,bool commit,  // ↳ Definiert Supply mit Rückgabetyp decimal
        TrialBook? studies,Action<Tile,decimal>? applied,Action<Tile>? reached=null)  // ↳ Übernimmt studies vom Typ TrialBook?
    {  // ↳ Beginn von Supply
        if (!on || Reserve == 0) return 0;  // ↳ Liefert 0, falls !on || Reserve == 0
        decimal budget=Math.Min(Reserve,program.Flow(Pumped));  // ↳ Initialisiert budget mit den kleineren Wert aus (Reserve,program.Flow(Pumped))
        decimal initial = budget;  // ↳ Initialisiert initial mit budget
        // An overlapping nozzle must not create another demand. The driest beds go first,
        // stable across reloads. A short dose that cannot enable growth stays in the barrel.
        var plan = covered.DistinctBy(b => b.Id)  // ↳ Initialisiert plan mit ein Array aus covered.DistinctBy(b => b.Id) .Select(b =>…
            .Select(b => (Bed: b, Dose: program.Fine||b.SquareMetres!=4?Missing(b):Litres(Deficit(b))))  // ↳ Ergänzt die Argumente von covered.DistinctBy(b => b.Id…
            .Where(item => item.Dose > 0 && item.Bed.Soil.Moisture < limit)  // ↳ Ergänzt die Argumente von covered.DistinctBy(b => b.Id…
            .OrderBy(item => item.Bed.Soil.ExactMoisture).ThenBy(item => item.Bed.Id).ToArray();  // ↳ Ergänzt die Argumente von covered.DistinctBy(b => b.Id…
        foreach (var (bed, litres) in plan)  // ↳ Setzt Supply fort
        {  // ↳ Beginn von Supply
            if (litres > budget) continue;  // ↳ Wechselt zum nächsten Durchlauf, falls litres > budget
            budget-=litres;  // ↳ Zieht litres von budget ab
            reached?.Invoke(bed);  // ↳ Setzt Supply fort
            if(commit){  // ↳ Führt den Zweig aus, wenn commit
                Apply(bed,litres,WaterOrigin.Tank,studies);  // ↳ Ruft Apply auf
                applied?.Invoke(bed,litres);  // ↳ Setzt Supply fort
                Pumped += litres;  // ↳ Ergänzt Pumped um litres
            }  // ↳ Ende von Bedingung commit
            if (budget == 0) break;  // ↳ Verlässt den aktuellen Fall oder die Schleife, falls budget == 0
        }  // ↳ Ende von Supply
        return initial-budget;  // ↳ Liefert initial-budget
    }  // ↳ Ende von Supply

    internal Blend Consume(decimal litres,WaterOrigin source=WaterOrigin.Can,int bed=0,decimal runoff=0){  // ↳ Definiert Consume mit Rückgabetyp Blend
        decimal available=source switch{WaterOrigin.Well=>Well,WaterOrigin.Tank=>Reserve,_=>Can};  // ↳ Initialisiert available mit den passenden Fall für source
        if(litres<0||litres>available||litres%.01m!=0||!Enum.IsDefined(source))  // ↳ Lehnt die Eingabe mit InvalidOperationException ab, falls litres<0||litres>available||litres%.01m!…
            throw new InvalidOperationException("Ungültige Wasserentnahme.");  // ↳ Lehnt die Eingabe mit InvalidOperationException ab
        Blend part=Quality?.Consume(litres,source,bed,runoff)??default;  // ↳ Initialisiert part mit Quality?.Consume… oder ersatzweise default
        if(source==WaterOrigin.Well)Well-=litres;  // ↳ Zieht litres von Well ab, falls source==WaterOrigin.Well
        else if(source==WaterOrigin.Tank)Reserve-=litres;  // ↳ Sonst gilt die Bedingung source==WaterOrigin.Tank
        else Can-=litres;  // ↳ Führt den Alternativzweig aus
        Total=checked(Total+litres);  // ↳ Setzt Total auf checked(Total+litres)
        Daily+=litres;  // ↳ Ergänzt Daily um litres
        return part;  // ↳ Liefert part
    }  // ↳ Ende von Consume
    void Apply(Tile bed,decimal litres,WaterOrigin source,TrialBook? studies)  // ↳ Definiert die Aktion Apply
    {  // ↳ Beginn von Apply
        decimal runoff=Math.Max(0,litres-(100-bed.Soil.ExactMoisture)*Decimals.From(bed.SquareMetres)/40);  // ↳ Initialisiert runoff mit den größeren Wert aus (0,litres-(100-bed.Soil.ExactMoisture…
        decimal before=Quality?.AppliedCost??0;  // ↳ Initialisiert before mit Quality?.AppliedCost oder ersatzweise 0
        var mix=Consume(litres,source,bed.Id,runoff);  // ↳ Initialisiert mix mit Consume(litres,source,bed.Id,runoff)
        studies?.Watered(bed.Id,litres,source==WaterOrigin.Tank,Quality==null?null:mix,Quality?.Seed??0,  // ↳ Setzt Apply fort
            (Quality?.AppliedCost??0)-before);  // ↳ Übergibt (Quality?.AppliedCost??0)-before
        // The normal growth step consumes this reservoir. The binary Water flag would refill it.
        bed.Soil.SetMoisture(After(bed,litres));  // ↳ Ruft bed.Soil.SetMoisture mit After(bed,litres) auf
    }  // ↳ Ende von Apply

    public void Validate()  // ↳ Definiert die Aktion Validate
    {  // ↳ Beginn von Validate
        if (Program!=null&&!Program.Valid(Pumped))throw new InvalidDataException("Ungültiges Stationsprogramm.");  // ↳ Lehnt die Eingabe mit InvalidDataException ab, falls Program!=null&&!Program.Valid(Pumped)
        if (SnowAtDawn is < 0 or > 100)throw new InvalidDataException("Schneedecke außerhalb von 0 bis 100 %.");  // ↳ Lehnt die Eingabe mit InvalidDataException ab, falls SnowAtDawn is < 0 or > 100
        if (OpenGround is < 0 or > 100)throw new InvalidDataException("Feuchte der Freifläche außerhalb von 0 bis 100 %.");  // ↳ Lehnt die Eingabe mit InvalidDataException ab, falls OpenGround is < 0 or > 100
        if(Can%.01m!=0||Well%.01m!=0||Reserve%.01m!=0||Pumped%.01m!=0||Daily%.01m!=0||Total%.01m!=0)  // ↳ Lehnt die Eingabe mit InvalidDataException ab, falls Can%.01m!=0||Well%.01m!=0||Reserve%.01m!…
            throw new InvalidDataException("Wasser in Schritten von 0,01 l messen.");  // ↳ Lehnt die Eingabe mit InvalidDataException ab
        if (Can < 0 || Can > LitresPerCan || Well < 0 || Well > WellCapacity ||  // ↳ Lehnt die Eingabe mit InvalidDataException ab, falls Can < 0 || Can > LitresPerCan || Well <…
            Reserve < 0 || Reserve > TankCapacity || Limit is < 1 or > 100 ||  // ↳ Verknüpft die Teilausdrücke mit <
            Daily < 0 || Daily > Total || Pumped < 0 || Pumped > Total ||  // ↳ Verknüpft die Teilausdrücke mit <
            Total + Well + Can + Reserve > int.MaxValue ||  // ↳ Verknüpft die Teilausdrücke mit >
            Daily + Well + Can + Reserve > WellCapacity + LitresPerCan + TankCapacity)  // ↳ Verknüpft die Teilausdrücke mit >
            throw new InvalidDataException("Wasserstand, Verbrauch oder Sensorschwelle ungültig.");  // ↳ Lehnt die Eingabe mit InvalidDataException ab
    }  // ↳ Ende von Validate
}  // ↳ Ende von Irrigation

public readonly record struct WaterPreview(decimal Before,decimal After,int Goal,decimal Need,  // ↳ Definiert den Datensatz WaterPreview
    decimal Given,decimal Draw,decimal CanAfter,decimal WellAfter)  // ↳ Übernimmt Given vom Typ decimal
{  // ↳ Beginn von WaterPreview
    public decimal SquareMetres {get;init;}=4;  // ↳ Definiert die Eigenschaft SquareMetres vom Typ decimal
    public decimal Short=>decimal.Ceiling(Math.Max(0,Goal-After)*SquareMetres*2.5m)/100m;  // ↳ Short liefert decimal.Ceiling(Math.Max(0,Goal-After…
    public decimal Runoff=>Math.Max(0,Given-(100-Before)*SquareMetres/40m);  // ↳ Runoff liefert den größeren Wert aus (0,Given-(100-Before)*SquareMetres/40m)
}  // ↳ Ende von WaterPreview

public sealed record StationProgram(int Radius=6,int Quota=60,decimal ServicedAt=0)  // ↳ Definiert den Datensatz StationProgram
{  // ↳ Beginn von StationProgram
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public bool Fine {get;init;}  // ↳ Definiert die Eigenschaft Fine vom Typ bool
    public const int Interval=240;  // ↳ Initialisiert Interval mit 240
    public bool Valid(decimal total)=>Radius is >=1 and <=6&&Quota is >=1 and <=60&&ServicedAt>=0&&ServicedAt<=total&&ServicedAt%.01m==0;  // ↳ Valid liefert Radius is >=1 and <=6&&Quota is >=1 and <…
    public bool Due(decimal total)=>total-ServicedAt>=Interval;  // ↳ Due liefert total-ServicedAt>=Interval
    public int Flow(decimal total)=>Math.Min(Quota,Due(total)?30:60);  // ↳ Flow liefert den kleineren Wert aus (Quota,Due(total)?30:60)
}  // ↳ Ende von StationProgram

public sealed record StationDraft(int Site,bool Auto,int Limit,int Radius,int Quota){public bool Fine{get;init;}}  // ↳ Definiert den Datensatz StationDraft
public sealed record StationEstimate(bool Ok,string Message,int Covered=0,decimal Litres=0);  // ↳ Definiert den Datensatz StationEstimate
public sealed partial class Valley  // ↳ Definiert die Klasse Valley
{  // ↳ Beginn von Valley
    // One sustained rainy day saturates the topsoil (10 l available per 4 m²).
    // Only the daily change collects roof water. Reapplying saturation when a
    // rainy save is loaded cannot create another tank fill or alter water usage.
    internal void RainOnSoil(){  // ↳ Definiert die Aktion RainOnSoil
        if(F.Weather!="rain")return;  // ↳ Beendet den Aufruf, falls F.Weather!="rain"
        S.Water.OpenGround=100;  // ↳ Setzt S.Water.OpenGround auf 100
        var roofs=S.Sites.Where(b=>b.Kind=="glass").Select(b=>b.Id).ToHashSet();  // ↳ Initialisiert roofs mit S.Sites.Where(b=>b.Kind=="glass").Select(b…
        foreach(var bed in F.Tiles)if(!roofs.Contains(bed.Id))bed.Soil.SetMoisture(100);  // ↳ Verarbeitet jedes bed aus F.Tiles
        foreach(var tree in S.Trees)tree.Moisture=4;  // ↳ Verarbeitet jedes tree aus S.Trees
    }  // ↳ Ende von RainOnSoil
    void NewMorning(){  // ↳ Definiert die Aktion NewMorning
        bool rain=F.Weather=="rain";  // ↳ Initialisiert rain mit F.Weather=="rain"
        S.Water.Dawn(rain&&Pump is {} station&&Connected(station.Id));  // ↳ Ruft S.Water.Dawn mit rain&&Pump is {}… auf
        DryWell();  // ↳ Ruft DryWell auf
        foreach(var worker in S.People)worker.SoilMarks=0;  // ↳ Verarbeitet jedes worker aus S.People
        if(rain){  // ↳ Führt den Zweig aus, wenn rain
            RainOnSoil();  // ↳ Ruft RainOnSoil auf
            if(S.Water.Quality is {} q){  // ↳ Führt den Zweig aus, wenn S.Water.Quality is {} q
                foreach(var b in S.Sites)if(b.Kind=="bed")q.Leach(b.Id,.55m);  // ↳ Verarbeitet jedes b aus S.Sites
            }  // ↳ Ende von Bedingung S.Water.Quality is {} q
        }  // ↳ Ende von Bedingung rain
        else S.Water.OpenGround=Math.Max(0,S.Water.OpenGround-25-(DryRule>0?5*DryStage:0));  // ↳ Führt den Alternativzweig aus
    }  // ↳ Ende von NewMorning
    public const decimal ServiceFee=8;  // ↳ Initialisiert ServiceFee mit 8
    public StationDraft? CurrentStation()  // ↳ Definiert CurrentStation mit Rückgabetyp StationDraft?
    {  // ↳ Beginn von CurrentStation
        if(Pump==null)return null;  // ↳ Liefert null, falls Pump==null
        var w=S.Water;var p=w.Settings();  // ↳ Initialisiert w mit S.Water
        return new(Pump.Id,w.Auto,w.Limit,p.Radius,p.Quota){Fine=p.Fine};  // ↳ Liefert eine neue Instanz mit (Pump.Id,w.Auto,w.Limit,p.Radius,p.Quota)
    }  // ↳ Ende von CurrentStation
    IEnumerable<Tile> Irrigated(Site pump,int radius)=>S.Sites.Where(x=>x.Grows&&x.Owner==0&&Range(x,pump)<=radius).Select(x=>F.Find(x.Id)!);  // ↳ Irrigated liefert S.Sites.Where(x=>x.Grows&&x.Owner=…
    internal decimal WaterAtDusk(Site pump){  // ↳ Definiert WaterAtDusk mit Rückgabetyp decimal
        var w=S.Water;var program=w.Settings();  // ↳ Initialisiert w mit S.Water
        return w.Supply(Irrigated(pump,program.Radius),w.Auto,w.Limit,program,true,Diary.Trials,  // ↳ Liefert w.Supply(Irrigated(pump,program.Radius),w…
            (bed,litres)=>PlantState(bed).Record(new(F.Day,"tank",litres)));  // ↳ Übergibt (bed,litres)=>PlantState(bed).Record(new(F…
    }  // ↳ Ende von WaterAtDusk
    public StationEstimate Estimate(StationDraft plan)  // ↳ Definiert Estimate mit Rückgabetyp StationEstimate
    {  // ↳ Beginn von Estimate
        if(Pump is not { Owner:0 } plant||plan.Site!=plant.Id)return new(false,"Die Station ist nicht mehr verfügbar.");  // ↳ Liefert eine neue Instanz mit (false,"Die Station ist nicht mehr…, falls Pump is not { Owner:0 } plant||plan…
        var w=S.Water;var p=w.Settings() with{Radius=plan.Radius,Quota=plan.Quota,Fine=plan.Fine};  // ↳ Initialisiert w mit S.Water
        if(!p.Valid(w.Pumped)||plan.Limit is <1 or >100)return new(false,"Einstellung außerhalb des zulässigen Bereichs.");  // ↳ Liefert eine neue Instanz mit (false,"Einstellung außerhalb des…, falls !p.Valid(w.Pumped)||plan.Limit is <1 or…
        var tiles=Irrigated(plant,p.Radius).ToList();  // ↳ Initialisiert tiles mit eine Liste aus Irrigated(plant,p.Radius)
        bool rain=F.Weather=="rain";  // ↳ Initialisiert rain mit F.Weather=="rain"
        decimal litres=w.Dispense(tiles,plan.Auto,plan.Limit,p,false);  // ↳ Initialisiert litres mit w.Dispense(tiles,plan.Auto,plan.Limit,p…
        return new(true,!plan.Auto?"Automatik aus":rain&&litres>0?"Nur unter Glas bewässern":rain?"Freiland durch Regen versorgt":w.Reserve==0?"Tonne leer":  // ↳ Liefert eine neue Instanz mit (true,!plan.Auto?"Automatik…
            tiles.Count==0?"Keine Beete in Reichweite":litres==0?"Keine passende Dosis":"Verteilung um Mitternacht",tiles.Count,litres);  // ↳ Verknüpft die Teilausdrücke mit ==
    }  // ↳ Ende von Estimate
    public Result ProgramStation(StationDraft plan)  // ↳ Definiert ProgramStation mit Rückgabetyp Result
    {  // ↳ Beginn von ProgramStation
        var proposal=Estimate(plan);  // ↳ Initialisiert proposal mit Estimate(plan)
        if(!proposal.Ok)return Result.No(proposal.Message);  // ↳ Liefert Result.No(proposal.Message), falls !proposal.Ok
        var w=S.Water;  // ↳ Initialisiert w mit S.Water
        w.Program=w.Settings() with{Radius=plan.Radius,Quota=plan.Quota,Fine=plan.Fine};  // ↳ Setzt w.Program auf eine Kopie von w.Settings() mit angepassten Werten
        w.Auto=plan.Auto;w.Limit=plan.Limit;Revision++;  // ↳ Setzt w.Auto auf plan.Auto
        return Result.Yes("Stationsprogramm gespeichert.");  // ↳ Liefert Result.Yes("Stationsprogramm gespeichert."…
    }  // ↳ Ende von ProgramStation
    public Result EmptyStation(int id){  // ↳ Definiert EmptyStation mit Rückgabetyp Result
        if(Pump is not {Owner:0} pump||pump.Id!=id||S.Water.Reserve<=0||Busy)return Result.No("Station nicht bereit.");  // ↳ Liefert Result.No("Station nicht bereit."), falls Pump is not {Owner:0} pump||pump.Id!…
        var w=S.Water;  // ↳ Initialisiert w mit S.Water
        decimal removed=w.Reserve;  // ↳ Initialisiert removed mit w.Reserve
        w.Consume(removed,WaterOrigin.Tank);Revision++;  // ↳ Ruft w.Consume auf
        return Result.Yes(Measures.Show(removed,Unit.Litre)+" abgelassen und im Wasserverbrauch erfasst.");  // ↳ Liefert Result.Yes(Measures.Show(removed,Unit…
    }  // ↳ Ende von EmptyStation
    public Result ServiceStation(int id)  // ↳ Definiert ServiceStation mit Rückgabetyp Result
    {  // ↳ Beginn von ServiceStation
        if(Pump is not {Owner:0} plant||plant.Id!=id)return Result.No("Keine eigene Regenstation.");  // ↳ Liefert Result.No("Keine eigene Regenstation."), falls Pump is not {Owner:0} plant||plant.Id!…
        var w=S.Water;var p=w.Settings();  // ↳ Initialisiert w mit S.Water
        if(!p.Due(w.Pumped))return Result.No("Der Filter ist noch in Ordnung.");  // ↳ Liefert Result.No("Der Filter ist noch in Ordnung…, falls !p.Due(w.Pumped)
        if(F.Money<ServiceFee)return Result.No("Für den Filter fehlen "+Euro.Show(ServiceFee-F.Money)+".");  // ↳ Liefert Result.No("Für den Filter fehlen "+Euro…, falls F.Money<ServiceFee
        Pay("Filterwechsel",ServiceFee);  // ↳ Ruft Pay auf
        w.Program=p with{ServicedAt=w.Pumped};Revision++;  // ↳ Setzt w.Program auf eine Kopie von p mit angepassten Werten
        return Result.Yes("Filter ersetzt. Volle Durchflussleistung verfügbar.");  // ↳ Liefert Result.Yes("Filter ersetzt. Volle…
    }  // ↳ Ende von ServiceStation
}  // ↳ Ende von Valley
