using Bloom;  // ↳ Importiert Bloom
using System.Text.Json.Serialization;  // ↳ Importiert System.Text.Json.Serialization

namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

/// <summary>One finite well, a hand can and the optional shared rain barrel. Legacy moisture goals use whole litres. Metered doses use centilitres.</summary>
public sealed class Irrigation  // ↳ Definiert die Klasse Irrigation
{  // ↳ Beginn von Irrigation
    internal Func<int,SoilKind?>? BedGround;  // ↳ Die örtliche Bodenart wird von der Spielwelt bereitgestellt, nie aus einer Probe geraten.
    internal const int Quota = 72;  // ↳ Initialisiert Quota mit 72
    const int PointsPerLitre = 10;  // ↳ Initialisiert PointsPerLitre mit 10

    public int LitresPerCan => 12;  // ↳ LitresPerCan liefert 12
    public int WellCapacity => Quota;  // ↳ WellCapacity liefert Quota
    public int TankCapacity => 60 + Cistern;  // ↳ Grundtonne der Regenstation mit 60 l plus eingebaute Regenzisternen.
    // Zusätzliche Liter aus Regenzisternen an der Regenstation (BP-021.32). Ältere Stände ohne Feld haben keine,
    // die Ladeprüfung vergleicht den Wert mit den eingebauten Zisternen.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Cistern { get; set; }  // ↳ Höfe ohne Zisterne speichern das Feld nicht.
    public int RainCollection => 24;  // ↳ RainCollection liefert 24

    // The current map has one regional weather cell. Newly dug beds inherit its
    // exposed topsoil reservoir. Planted beds have their own daily uptake.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)]  // ↳ Legt OpenGround vom Typ int an
    public int OpenGround;  // ↳ Ergänzt das Feld OpenGround
    // Fraction of outdoor surfaces still covered at midnight. It is not
    // stored irrigation water and may never increase the usable supply.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)]  // ↳ Legt SnowAtDawn vom Typ int an
    public int SnowAtDawn;  // ↳ Ergänzt das Feld SnowAtDawn
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)]  // ↳ Alte und vollständig trockene Höfe behalten ihre bisherige Darstellung im Spielstand.
    public RoadFilm? RoadAtDawn;  // ↳ Regionaler Oberflächenfilm in Zehntelmillimetern, nie entnehmbares Gießwasser.
    // Tag, an dem Beete im Regenschatten ihren Teil des Regens bekommen haben (BP-103.14). Lädt ein Spielstand an einem
    // Regentag, bekommen sie ihn nicht ein zweites Mal.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)]  // ↳ Fehlt in Spielständen ohne Regenschatten.
    public int Soaked;  // ↳ Tag der letzten Teilgabe aus Regen.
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
    // roofs: zusätzliche Liter aus Traufrinnen an Schuppen (BP-021.32), die Tonne bleibt bei TankCapacity begrenzt.
    public void Dawn(bool rain, int roofs = 0)  // ↳ Definiert die Aktion Dawn
    {  // ↳ Beginn von Dawn
        Validate();  // ↳ Ruft Validate auf
        if (roofs < 0) throw new ArgumentOutOfRangeException(nameof(roofs));  // ↳ Rinnen liefern nie negative Mengen.
        decimal nextReserve = rain ? Math.Min(TankCapacity, Reserve + RainCollection + roofs) : Reserve;  // ↳ Station und Rinnen füllen dieselbe Tonne bis zur Obergrenze.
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
    internal static decimal Buffered(SoilKind ground,decimal prior,WaterValues source,decimal litresPerMetre){  // ↳ Modellindex für die langfristige Bodenreaktion, keine chemische Laboranalyse.
        double capacity=ground switch{SoilKind.Sand=>2,SoilKind.Lehm=>5,SoilKind.Humus=>8,_=>10};  // ↳ Liter pro Quadratmeter bis zur halben Annäherung an den Wasserwert.
        double retained=Math.Pow(.5,(double)litresPerMetre/capacity);  // ↳ Mehrere Teilgaben haben bis auf die letzte Nachkommastelle denselben Einfluss.
        return Math.Round(Decimals.From(source.Ph+((double)prior-source.Ph)*retained),6);  // ↳ Die Modellgrenze liegt zwischen bisherigem Puffer und gemessener Gabe.
    }  // ↳ Ende der pH-Fortschreibung.
    void Apply(Tile bed,decimal litres,WaterOrigin source,TrialBook? studies)  // ↳ Definiert die Aktion Apply
    {  // ↳ Beginn von Apply
        decimal runoff=Math.Max(0,litres-(100-bed.Soil.ExactMoisture)*Decimals.From(bed.SquareMetres)/40);  // ↳ Initialisiert runoff mit den größeren Wert aus (0,litres-(100-bed.Soil.ExactMoisture…
        decimal before=Quality?.AppliedCost??0;  // ↳ Initialisiert before mit Quality?.AppliedCost oder ersatzweise 0
        var mix=Consume(litres,source,bed.Id,runoff);  // ↳ Initialisiert mix mit Consume(litres,source,bed.Id,runoff)
        studies?.Watered(bed.Id,litres,source==WaterOrigin.Tank,Quality==null?null:mix,Quality?.Seed??0,  // ↳ Setzt Apply fort
            (Quality?.AppliedCost??0)-before);  // ↳ Übergibt (Quality?.AppliedCost??0)-before
        // The normal growth step consumes this reservoir. The binary Water flag would refill it.
        if(Quality is {} book&&BedGround?.Invoke(bed.Id) is {} ground&&WaterValues.Mix(mix,book.Seed) is {} known&&litres>runoff){  // ↳ Nur bekannte, tatsächlich aufgenommene Gaben puffern. Altwasser bleibt unbekannt.
            decimal volume=(litres-runoff)/Decimals.From(bed.SquareMetres);  // ↳ Doppelte Beetfläche benötigt die doppelte Menge für dieselbe Änderung.
            bed.Soil.BufferPh=Buffered(ground,bed.Soil.BufferPh??7m,known,volume);  // ↳ Ohne Vorgeschichte beginnt der Modellboden neutral.
        }  // ↳ Ende der Pufferung ohne zusätzliche Entnahme.
        bed.Soil.SetMoisture(After(bed,litres));  // ↳ Ruft bed.Soil.SetMoisture mit After(bed,litres) auf
    }  // ↳ Ende von Apply

    // Passt der heutige Wasserstand in eine Tonne dieser Größe? Dieselbe Tagesbilanz wie beim Laden in Validate,
    // so bleibt ein Spielstand nach dem Ausbau einer Zisterne ladbar.
    public bool Holds(int capacity) => Reserve <= capacity && Daily + Well + Can + Reserve <= WellCapacity + LitresPerCan + capacity;  // ↳ Inhalt und heutiger Verbrauch passen in die kleinere Tonne.
    public void Validate()  // ↳ Definiert die Aktion Validate
    {  // ↳ Beginn von Validate
        if (Program!=null&&!Program.Valid(Pumped))throw new InvalidDataException("Ungültiges Stationsprogramm.");  // ↳ Lehnt die Eingabe mit InvalidDataException ab, falls Program!=null&&!Program.Valid(Pumped)
        if (Cistern is < 0 or > 600)throw new InvalidDataException("Zisterne außerhalb von 0 bis 600 l.");  // ↳ Höchstens eine Zisterne mit der größten erlaubten Menge.
        if (SnowAtDawn is < 0 or > 100)throw new InvalidDataException("Schneedecke außerhalb von 0 bis 100 %.");  // ↳ Lehnt die Eingabe mit InvalidDataException ab, falls SnowAtDawn is < 0 or > 100
        if(RoadAtDawn is {} film&&(film.Liquid is <0 or >RoadFilm.Limit||film.Ice is <0 or >RoadFilm.Limit||  // ↳ Beide Anteile vor dem Addieren begrenzen.
            film.Liquid+film.Ice is 0 or >RoadFilm.Limit))throw new InvalidDataException("Wasserfilm und Wegeseis außerhalb der gemeinsamen Kapazität.");  // ↳ Trockene Flächen haben keinen eigenen Eintrag.
        if (OpenGround is < 0 or > 100)throw new InvalidDataException("Feuchte der Freifläche außerhalb von 0 bis 100 %.");  // ↳ Lehnt die Eingabe mit InvalidDataException ab, falls OpenGround is < 0 or > 100
        if (Soaked < 0)throw new InvalidDataException("Tag des Regens im Boden ungültig.");  // ↳ Kein Tag vor Spielbeginn.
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
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int BatterySite {get;init;}  // ↳ Ohne Anschluss bleibt das Speicherformat der Regenstation erhalten.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int KeepWh {get;init;}  // ↳ Dieser Teil der Ladung bleibt vor der Pumpe geschützt.
    public bool Valid(decimal total)=>Radius>=1&&Radius<=(BatterySite==0?Valley.BaseReach:Valley.SolarReach)&&  // ↳ Ohne Anschluss bleiben höchstens sechs Meter zulässig.
        BatterySite>=0&&KeepWh>=0&&KeepWh%10==0&&KeepWh<=(BatterySite==0?0:Valley.Cooler.Capacity*1000)&&  // ↳ Die Reserve zählt ganze Zehnwattstunden bis zum tatsächlichen Speicherinhalt bei voller Ladung.
        Quota is >=1 and <=60&&ServicedAt>=0&&ServicedAt<=total&&ServicedAt%.01m==0;  // ↳ Filterstand und Tagesmenge gelten für beide Betriebsarten.
    public bool Due(decimal total)=>total-ServicedAt>=Interval;  // ↳ Due liefert total-ServicedAt>=Interval
    public int Flow(decimal total)=>Math.Min(Quota,Due(total)?30:60);  // ↳ Flow liefert den kleineren Wert aus (Quota,Due(total)?30:60)
}  // ↳ Ende von StationProgram

public sealed record StationDraft(int Site,bool Auto,int Limit,int Radius,int Quota){  // ↳ Noch unverbindliche Einstellungen für genau diese Station.
    public bool Fine{get;init;}  // ↳ Behält die gewählte Dosierung bei.
    public int BatterySite{get;init;}  // ↳ Null bedeutet Grundbetrieb ohne Stromanschluss.
    public int KeepWh{get;init;}  // ↳ Nur die Pumpe muss diese Reserve unangetastet lassen.
    internal StationProgram ApplyTo(StationProgram current)=>current with{Radius=Radius,Quota=Quota,Fine=Fine,BatterySite=BatterySite,KeepWh=KeepWh};  // ↳ Vorschau und Bestätigung übernehmen dieselben Werte und erhalten die Filterwartung.
}  // ↳ Ende des Stationsentwurfs.
public sealed record StationEstimate(bool Ok,string Message,int Covered=0,decimal Litres=0){  // ↳ Die Anzahl in Reichweite kann größer als die Zahl vollständiger Gaben sein.
    public int EffectiveRadius{get;init;}  // ↳ Heute nutzbare Entfernung in Metern.
    public int Served{get;init;}  // ↳ Anzahl tatsächlich versorgbarer Beete.
    public int Distant{get;init;}  // ↳ Davon nur mit Pumpenstrom erreichbare Beete.
    public decimal Available{get;init;}  // ↳ Vorhandene Ladung nach der Kühlung vor Pumpe und neuem Solarertrag.
    public decimal PumpEnergy{get;init;}  // ↳ Ein Pumpenlauf je Abend mit mindestens einer vollständigen Ferngabe.
    public string PowerReason{get;init;}="";  // ↳ Begründet die verfügbare Reichweite.
}  // ↳ Ende der Abendvorschau.
public sealed partial class Valley  // ↳ Definiert die Klasse Valley
{  // ↳ Beginn von Valley
    // One sustained rainy day saturates the topsoil (10 l available per 4 m²) where the rain arrives in full. In the
    // lee of a roof a bed gets only its share of the day's rain (BP-103.14): 1 mm adds 40 points, at most up to 100 %.
    // Only the daily change collects roof water. Reapplying saturation when a rainy save is loaded cannot create another
    // tank fill or alter water usage, and a partial share is given once a day (Water.Soaked).
    internal void RainOnSoil(){  // ↳ Definiert die Aktion RainOnSoil
        if(F.Weather!="rain")return;  // ↳ Beendet den Aufruf, falls F.Weather!="rain"
        S.Water.OpenGround=100;  // ↳ Setzt S.Water.OpenGround auf 100
        float rain=RainToday;bool given=S.Water.Soaked==F.Day;  // ↳ Tagesmenge und ob die Teilgaben heute schon verteilt sind.
        foreach(var bed in F.Tiles){  // ↳ Jede Pflanzfläche.
            var site=By(bed.Id);  // ↳ Ort der Fläche.
            if(site?.Kind=="glass")continue;  // ↳ Unter Glas kommt kein Regen an.
            float share=site==null?1:RainShareOf(site);  // ↳ Anteil des Regens auf dieser Fläche.
            if(share>=1){bed.Soil.SetMoisture(100);continue;}  // ↳ Voller Regen sättigt den Boden wie bisher.
            if(given)continue;  // ↳ Teilgaben nur einmal am Tag.
            int tenths=(int)MathF.Round(rain*share*400);  // ↳ 40 Punkte je Millimeter, in Zehntelpunkten.
            bed.Soil.SetMoisture(Math.Min(100m,bed.Soil.ExactMoisture+tenths*.1m));  // ↳ Im Regenschatten nur der eigene Teil.
        }  // ↳ Ende von Schleife über F.Tiles
        S.Water.Soaked=F.Day;  // ↳ Merkt den Tag der Teilgaben.
        foreach(var tree in S.Trees)tree.Moisture=4;  // ↳ Verarbeitet jedes tree aus S.Trees
    }  // ↳ Ende von RainOnSoil
    void NewMorning(){  // ↳ Definiert die Aktion NewMorning
        bool rain=F.Weather=="rain";  // ↳ Initialisiert rain mit F.Weather=="rain"
        S.Water.Dawn(rain&&Pump is {} station&&Connected(station.Id),GutterLitres);  // ↳ Nur bei Regen und offenem Zulauf, Traufrinnen tragen ihren Anteil bei.
        DryWell();  // ↳ Ruft DryWell auf
        foreach(var worker in S.People)worker.SoilMarks=worker.StoredMarks=0;  // ↳ Verarbeitet jedes worker aus S.People
        if(rain){  // ↳ Führt den Zweig aus, wenn rain
            RainOnSoil();  // ↳ Ruft RainOnSoil auf
            GaugesAtDawn();  // ↳ Die Regenmesser sammeln denselben Anteil wie der Boden an ihrem Platz (BP-103.14).
            if(S.Water.Quality is {} q){  // ↳ Führt den Zweig aus, wenn S.Water.Quality is {} q
                foreach(var b in S.Sites)if(b.Kind=="bed")q.Leach(b.Id,.55m);  // ↳ Verarbeitet jedes b aus S.Sites
            }  // ↳ Ende von Bedingung S.Water.Quality is {} q
        }  // ↳ Ende von Bedingung rain
        else{  // ↳ Ohne Regen trocknet die Freifläche.
            S.Water.OpenGround=Math.Max(0,S.Water.OpenGround-25-(DryRule>0?5*DryStage:0));  // ↳ Führt den Alternativzweig aus
            GaugesAtDawn();  // ↳ Verschwundene Plätze werden auch an trockenen Tagen geräumt.
        }  // ↳ Ende des Alternativzweigs
    }  // ↳ Ende von NewMorning
    public const decimal ServiceFee=8;  // ↳ Initialisiert ServiceFee mit 8
    public const int BaseReach=6,SolarReach=9;  // ↳ Nur mit Strom aus dem gewählten Schuppen lässt sich der Radius erweitern.
    public const decimal PumpKwh=.01m;  // ↳ Im Spiel benötigt der Druckaufbau einmal 10 Wh pro genutztem Abend.
    public StationDraft? CurrentStation(){  // ↳ Entwurf mit dem wirksamen Programm der vorhandenen Station füllen.
        if(Pump is not {Owner:0} pump)return null;  // ↳ Nur eigene Anlagen dürfen Energie entnehmen.
        var w=S.Water;var p=w.Settings();  // ↳ Altstände ohne Programm verwenden die bisherigen Standardwerte.
        return new(pump.Id,w.Auto,w.Limit,p.Radius,p.Quota){Fine=p.Fine,BatterySite=p.BatterySite,KeepWh=p.KeepWh};  // ↳ Die Verbindung verweist auf den gewählten Schuppen.
    }  // ↳ Ende des geladenen Stationsprogramms.
    void DisconnectStation(int id){  // ↳ Beim Rückbau der Kühltechnik fällt nur die zugehörige Erweiterung weg.
        if(S.Water.Program is {} p&&p.BatterySite==id)  // ↳ Unabhängige Speicher und Stationen bleiben unberührt.
            S.Water.Program=p with{Radius=Math.Min(BaseReach,p.Radius),BatterySite=0,KeepWh=0};  // ↳ Behalte kleinere Kreise, Automatik, Filterstand und Dosierung bei.
    }  // ↳ Ende der Trennung.
    IEnumerable<Tile> Irrigated(Site pump,int radius)=>S.Sites.Where(x=>x.Grows&&x.Owner==0&&Range(x,pump)<=radius).Select(x=>F.Find(x.Id)!);  // ↳ Der Abstand wird im Hof an den tatsächlichen Positionen gemessen.
    internal decimal WaterAtDusk(Site pump,bool boosted){  // ↳ Die Entscheidung über die bisherige Ladung stammt aus der gemeinsamen Abendabrechnung.
        var w=S.Water;var program=w.Settings();  // ↳ Für Wasser und Filter gilt weiter dasselbe Stationsprogramm.
        int radius=boosted?program.Radius:Math.Min(BaseReach,program.Radius);  // ↳ Heute neu geladene Energie erst am nächsten Abend verwenden.
        return w.Supply(Irrigated(pump,radius),w.Auto,w.Limit,program,true,Diary.Trials,  // ↳ Genau eine Abbuchung je erreichter Pflanzfläche.
            (bed,litres)=>PlantState(bed).Record(new(F.Day,"tank",litres)));  // ↳ Herkunft und Pflegedaten den versorgten Beeten zuordnen.
    }  // ↳ Ende der Bewässerung.
    public StationEstimate Estimate(StationDraft plan)=>StationPreview(plan,null);  // ↳ Keine Einstellungen verändern oder Reserven abbuchen.
    StationEstimate StationPreview(StationDraft plan,Action<Tile>? reached){  // ↳ Tageshilfe und Bedienfenster verwenden denselben verfügbaren Strom.
        decimal left=0;  // ↳ Ohne angeschlossenen Akku bleibt der Grundbetrieb frei.
        if(plan.BatterySite>0&&Cold(plan.BatterySite)?.Battery is {} storage){  // ↳ Nur einen bestehenden Speicher in die Kühlrechnung einbeziehen.
            var night=CoolingPlan().FirstOrDefault(n=>n.Site==plan.BatterySite);  // ↳ Kühlung hat Vorrang, auch vor einem geänderten Pumpenentwurf.
            left=storage.Charge-(night is {Enabled:true}?night.Discharge:0);  // ↳ Bei einem Kühlstopp ist die angezeigte Entladung nur ein Bedarf.
        }  // ↳ Ende der verfügbaren Anfangsladung.
        return EvaluateStation(plan,left,reached);  // ↳ Verteile für den Entwurf mit dessen eigener Reichweite und Rücklage.
    }  // ↳ Ende der Vorschau mit Kühlung.
    StationEstimate EvaluateStation(StationDraft plan,decimal left,Action<Tile>? reached=null){  // ↳ Die Stromrechnung ruft nur diese rückwirkungsfreie Wasserverteilung auf.
        if(Pump is not {Owner:0} plant||plan.Site!=plant.Id)return new(false,"Die Station ist nicht mehr verfügbar.");  // ↳ Veraltete Entwürfe nicht auf eine neue Anlage übertragen.
        var w=S.Water;var p=plan.ApplyTo(w.Settings());  // ↳ Die Wartungsgrenze hängt vom bisherigen Durchsatz ab.
        if(!p.Valid(w.Pumped)||plan.Limit is <1 or >100)return new(false,"Einstellung außerhalb des zulässigen Bereichs.");  // ↳ Ungültige Eingaben verändern weder Vorrat noch Programm.
        var battery=p.BatterySite==0?null:Cold(p.BatterySite)?.Battery;  // ↳ Die Kennung darf nie stillschweigend einen Ersatzspeicher auswählen.
        if(p.BatterySite!=0&&(battery==null||Depot(p.BatterySite)==null))return new(false,"Speicher fehlt. Wähle den Anschluss neu.");  // ↳ Ein abgebautes Dach erfordert eine neue Auswahl.
        bool extend=p.Radius>BaseReach;  // ↳ Kleine Kreise benötigen keinen Druckaufbau.
        bool powered=extend&&battery is {Hold:false}&&left>=p.KeepWh/1000m+PumpKwh;  // ↳ Gesperrte Ladung und die letzte geschützte Zehnwattstunde bleiben im Akku.
        int radius=powered?p.Radius:Math.Min(p.Radius,BaseReach);  // ↳ Ohne genügend Energie bleibt der normale Kreis erhalten.
        var tiles=Irrigated(plant,radius).ToList();int served=0,distant=0;  // ↳ Erreichbare und tatsächlich versorgte Beete getrennt zählen.
        decimal litres=w.Supply(tiles,plan.Auto,plan.Limit,p,false,null,null,bed=>{  // ↳ Trockene Beete zuerst und nur vollständige Gaben wie am Abend.
            served++;reached?.Invoke(bed);  // ↳ Nur diese Beete darf die Tageshilfe beim manuellen Gießen überspringen.
            if(powered&&By(bed.Id) is {} site&&Range(site,plant)>BaseReach)distant++;  // ↳ Die Randlinie bei genau sechs Metern bleibt stromfrei.
        });  // ↳ Ohne Ausführung bleiben Wasser und Filter unverändert.
        bool rain=F.Weather=="rain";  // ↳ Unter Glas kann auch bei Regen eine Dosis nötig sein.
        string why=!plan.Auto?"Automatik aus":rain&&litres>0?"Unter Glas und im Regenschatten bewässern":rain?"Freiland durch Regen versorgt":w.Reserve==0?"Tonne leer":  // ↳ Erkläre ausbleibende oder eingeschränkte Bewässerung.
            tiles.Count==0?"Keine Beete in Reichweite":litres==0?"Keine passende Dosis":"Verteilung um Mitternacht";  // ↳ Fehlender Bedarf und ungeeignete Standorte bleiben unterscheidbar.
        string power=!extend?"Bis 6 m ohne Strom":battery!.Hold?"Reserve am Speicher gehalten":left<PumpKwh?"Nach Kühlung fehlen 10 Wh":  // ↳ Ein Haltebefehl wirkt auch bei vollem Speicher.
            !powered?"Rücklage schützt die Ladung":distant==0?"Kein Fernbeet bewässert":"10 Wh für den Druckaufbau";  // ↳ Nur eine echte zusätzliche Wassergabe löst eine Entnahme aus.
        return new(true,why,tiles.Count,litres){EffectiveRadius=radius,Served=served,Distant=distant,Available=left,  // ↳ Reichweite, Menge und erfasste Beete gehören zum selben Entwurf.
            PumpEnergy=distant>0?PumpKwh:0,PowerReason=power};  // ↳ Mehrere entfernte Beete teilen einen Pumpenlauf.
    }  // ↳ Ende des gemeinsamen Abendplans.
    public Result ProgramStation(StationDraft plan)  // ↳ Definiert ProgramStation mit Rückgabetyp Result
    {  // ↳ Beginn von ProgramStation
        var proposal=Estimate(plan);  // ↳ Initialisiert proposal mit Estimate(plan)
        if(!proposal.Ok)return Result.No(proposal.Message);  // ↳ Liefert Result.No(proposal.Message), falls !proposal.Ok
        var w=S.Water;  // ↳ Initialisiert w mit S.Water
        w.Program=plan.ApplyTo(w.Settings());  // ↳ Setzt w.Program auf eine Kopie von w.Settings() mit angepassten Werten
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
