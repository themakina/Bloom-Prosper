using System.Text.Json.Serialization;  // ↳ Importiert System.Text.Json.Serialization
using Bloom;  // ↳ Importiert Bloom

namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Level 0 keeps the original economy. Existing saves need no eager rewrite.
// Grass and traffic can evolve visually without imposing a production penalty.
public enum NatureRule { Fallow, Spread, Traffic, Climate, Damage, Storm, Infestation }  // ↳ Definiert die Aufzählung NatureRule
public sealed record HabitatSettings(int Fallow=1,int Spread=1,int Traffic=1,int Climate=0,  // ↳ Definiert den Datensatz HabitatSettings
    int Damage=0,int Storm=0,int Infestation=0)  // ↳ Übernimmt Damage vom Typ int
{  // ↳ Beginn von HabitatSettings
    public int this[NatureRule rule]=>rule switch{  // ↳ Setzt HabitatSettings fort
        NatureRule.Fallow=>Fallow,NatureRule.Spread=>Spread,NatureRule.Traffic=>Traffic,  // ↳ Für NatureRule.Fallow gilt Fallow
        NatureRule.Climate=>Climate,NatureRule.Damage=>Damage,NatureRule.Storm=>Storm,  // ↳ Für NatureRule.Climate gilt Climate
        NatureRule.Infestation=>Infestation,_=>throw new ArgumentOutOfRangeException(nameof(rule))  // ↳ Für NatureRule.Infestation gilt Infestation
    };  // ↳ Ende von HabitatSettings
    public bool Valid=>Enum.GetValues<NatureRule>().All(k=>this[k] is >=0 and <=3);  // ↳ Valid liefert Enum.GetValues<NatureRule>().All(k=>this[k…
    public static readonly HabitatSettings Relaxed=new(0,0,0,0,0,0,0);  // ↳ Initialisiert Relaxed mit eine neue Instanz mit (0,0,0,0,0,0,0)
    public static readonly HabitatSettings Natural=new();  // ↳ Initialisiert Natural mit eine neue Instanz mit ()
    public static readonly HabitatSettings Active=new(2,2,2,2,2,2,2);  // ↳ Initialisiert Active mit eine neue Instanz mit (2,2,2,2,2,2,2)
}  // ↳ Ende von HabitatSettings

[Flags]  // ↳ Definiert die Aufzählung Injury
public enum Injury  // ↳ Ergänzt die Deklaration von Injury
{  // ↳ Beginn von Injury
    None=0, Drought=1, Frost=2, Heat=4, WetRoots=8, Shade=16, Salt=32, Mineral=64, Nutrition=128,  // ↳ Definiert den Auswahlwert None
    Crowding=256, Wind=512, Storm=1024, Wheel=2048, Mildew=4096, Insects=8192, Old=16384  // ↳ Definiert den Auswahlwert Crowding
}  // ↳ Ende von Injury

public sealed record Observation(int Day,int Water,int Vigor,int Stress,int Damage,int Light,int Warmth,Injury Causes);  // ↳ Definiert den Datensatz Observation

public sealed record CareNote(int Day,string Tool,decimal Litres=0)  // ↳ Definiert den Datensatz CareNote
{  // ↳ Beginn von CareNote
    // Old entries retain their known day without guessing a time.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public int? Minute {get;init;}  // ↳ Definiert die Eigenschaft Minute vom Typ int?
    // Visible surface water is a projection. The storage and consumption
    // calculations use only the measured soil reservoir.
    public float SurfaceWater(int day,double minutes){  // ↳ Definiert SurfaceWater mit Rückgabetyp float
        if(Tool!="water"||Day!=day||Minute is not int at||at>minutes)return 0;  // ↳ Liefert 0, falls Tool!="water"||Day!=day||Minute is not…
        float duration=24+32*MathF.Sqrt((float)Litres);  // ↳ Initialisiert duration mit 24+32*MathF.Sqrt((float)Litres)
        float t=Math.Clamp(((int)minutes-at)/duration,0,1);  // ↳ Initialisiert t mit den begrenzten Wert aus (((int)minutes-at)/duration,0,1)
        return 1-t*t*(3-2*t);  // ↳ Liefert 1-t*t*(3-2*t)
    }  // ↳ Ende von SurfaceWater
    internal bool Valid(int start,int day)=>Day>=start&&Day<=day&&  // ↳ Valid liefert Day>=start&&Day<=day&& (Minute==null||Tool…
        (Minute==null||Tool=="water"&&Minute is >=0 and <1440)&&(Tool switch{  // ↳ Ergänzt die Deklaration von Valid
        "water" or "tank"=>Measures.Fits(Litres,Unit.Litre,0.01m,Tool=="tank"?60m:12m),  // ↳ Für "water" or "tank" gilt Measures.Fits(Litres,Unit.Litre,0.01m,Tool…
        "sow" or "weed" or "feed" or "nurse"=>Litres==0,  // ↳ Für "sow" or "weed" or "feed"… gilt Litres==0
        _=>false  // ↳ Für _ gilt false
    });  // ↳ Ende von Valid
    public string Describe(int day){  // ↳ Definiert Describe mit Rückgabetyp string
        string when=Day==day?"heute":Day==day-1?"gestern":$"vor {day-Day} Tagen";  // ↳ Initialisiert when mit je nach Day==day entweder "heute" oder Day==day-1?"geste…
        if(Minute is int at)when+=$" um {at/60:00}:{at%60:00}";  // ↳ Ergänzt when um $" um {at/60:00}:{at%60:00}", falls Minute is int at
        string how=Tool switch{  // ↳ Initialisiert how mit den passenden Fall für Tool
            "water"=>"Gießkanne","tank"=>"Regenstation","sow"=>"Aussaat","weed"=>"Gejätet",  // ↳ Für "water" gilt "Gießkanne"
            "feed"=>"Kompost gegeben",_=>"Befall behandelt"  // ↳ Für "feed" gilt "Kompost gegeben"
        };  // ↳ Ende von Describe
        return $"{how}{(Litres>0?" · "+Measures.Show(Litres,Unit.Litre):"")} · {when}";  // ↳ Liefert $"{how}{(Litres>0?" · "+Measures.Show…
    }  // ↳ Ende von Describe
}  // ↳ Ende von CareNote

public sealed record PestNight(int FungusFrom,int AphidsFrom,int FungusBefore,int AphidsBefore,int FungusAfter,int AphidsAfter){  // ↳ Ein abgeschlossener Abend, auch wenn das abgebende Beet inzwischen leer ist.
    internal bool Valid(int id,int next)=>FungusFrom>=0&&FungusFrom<next&&FungusFrom!=id&&AphidsFrom>=0&&AphidsFrom<next&&AphidsFrom!=id&&  // ↳ Nur bereits vergebene fremde Nummern sind als Quelle zulässig. Null steht für örtliche Entwicklung.
        FungusBefore is >=0 and <=100&&AphidsBefore is >=0 and <=100&&FungusAfter is >=0 and <=100&&AphidsAfter is >=0 and <=100&&  // ↳ Auch vergangener Befall bleibt im Bereich der Pflanzenakte.
        (FungusFrom==0||FungusAfter>FungusBefore)&&(AphidsFrom==0||AphidsAfter>AphidsBefore);  // ↳ Ohne Zuwachs darf kein Nachbar verantwortlich gemacht werden.
}  // ↳ Ende des Befallsnachweises.

public sealed class PlantHistory  // ↳ Definiert die Klasse PlantHistory
{  // ↳ Beginn von PlantHistory
    public string Crop="";  // ↳ Initialisiert Crop mit ""
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public byte[]? Shoots;  // ↳ Legt Shoots vom Typ byte[]? an
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int SownSpots;  // ↳ Verhindert die Rückdeutung einer Punktsaat als vollständige Reihe bei fehlender Beetanzahl.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public Dictionary<int,PlantOffset>? Positions;  // ↳ Speichert nur von Hand geänderte Plätze für diese Aussaat.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public CareNote? Care;  // ↳ Legt Care vom Typ CareNote? an
    // Only keep a second entry if other work would hide the last real water dose.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public CareNote? EarlierWater;  // ↳ Legt EarlierWater vom Typ CareNote? an
    [JsonIgnore] public CareNote? LastWater=>Care is {Litres:>0}?Care:EarlierWater;  // ↳ LastWater liefert je nach Care is {Litres:>0} entweder Care oder EarlierWater
    internal void Record(CareNote note){  // ↳ Definiert die Aktion Record
        EarlierWater=note.Litres>0||note.Tool=="sow"?null:LastWater;  // ↳ Setzt EarlierWater auf je nach note.Litres>0||note.Tool=… entweder null oder LastWater
        Care=note;  // ↳ Setzt Care auf note
    }  // ↳ Ende von Record
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public PestNight? Pests;  // ↳ Alte Pflanzenakten bleiben bis zum ersten beobachteten Befall unverändert.
    public int Started,Last,Stress,Scar,Infection,Insects,StormDays,HeavyRain,Wheel,WaterDeficit;  // ↳ Legt Started, Last, Stress, Scar, Infection, Insects, StormDays, HeavyRain, Wheel, WaterDeficit vom Typ int an
    public long Pollination;  // ↳ Legt Pollination vom Typ long an
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int LossDay;  // ↳ Einmalige Einwilligung für genau die kommende Nacht und nur diesen Bestand.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int SeedWear;  // ↳ Die Keimkraftstufe gehört nach dem Säen zum Beet und altert dort nicht weiter.
    public int SetDays,SeedGrade=1,Vigor=100,MatureDays,LastCut,Deferred;  // ↳ Legt SetDays, SeedGrade, Vigor, MatureDays, LastCut, Deferred vom Typ int an
    public int Consumption,Bonus,Missing,GradeChange;  // ↳ Legt Consumption, Bonus, Missing, GradeChange vom Typ int an
    // Nächte dieser Kulturrunde, in denen das Beet während einer trockenen Phase zu wenig Wasser hatte.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Thirst;  // ↳ Legt Thirst vom Typ int an
    // Nächte dieser Kulturrunde, in denen das Beet während einer nassen Phase im Wasser stand.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Rot;  // ↳ Legt Rot vom Typ int an
    // Nächte dieser Kulturrunde, in denen das Freilandbeet im Frühling unter die Frostgrenze seiner Kultur fiel.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Frost;  // ↳ Legt Frost vom Typ int an
    // Hagelschläge dieser Kulturrunde auf das Freilandbeet.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Hail;  // ↳ Legt Hail vom Typ int an
    public float LeanX,LeanZ;  // ↳ Legt LeanX, LeanZ vom Typ float an
    public Injury Causes,Scars;  // ↳ Legt Causes, Scars vom Typ Injury an
    public bool Delayed;  // ↳ Legt Delayed vom Typ bool an
    // Breeding: seed line of this stand (0 = trade seed), pending pollen donor,
    // day of the last genetic growth pause and stress days a hardy line absorbed.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Line,Sire,Held,Spared;  // ↳ Legt Line, Sire, Held, Spared vom Typ int an
    // Kürbis: von Hand bestäubte und gekennzeichnete Blüten in der Reihenfolge der Kennzeichnung (BP-038.20).
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public List<FruitTag>? Fruits;  // ↳ Fehlt in Beständen ohne Kennzeichnung, ältere Spielstände bleiben gleich.
    public List<Observation> Days=[];  // ↳ Initialisiert Days mit []

    internal bool Valid(int day)=>Started>=1&&Started<=day&&(Care==null||Care.Valid(Started,day))&&  // ↳ Valid liefert Started>=1&&Started<=day&&(Care=…
        (EarlierWater==null||Care is {Litres:0,Tool:not "sow"}&&EarlierWater.Litres>0&&EarlierWater.Valid(Started,Care.Day))&&  // ↳ Ergänzt die Deklaration von Valid
        (LossDay==0||LossDay==day&&Last<day&&Shoots!=null)&&  // ↳ Keine alte Freigabe auf eine spätere Nacht übertragen.
        Last>=0&&Last<=day&&  // ↳ Verknüpft die Teilausdrücke mit >=
        Stress is >=0 and <=100&&Scar is >=0 and <=100&&Infection is >=0 and <=100&&Insects is >=0 and <=100&&  // ↳ Ergänzt die Deklaration von Valid
        StormDays>=0&&HeavyRain>=0&&Wheel is >=0 and <=100&&WaterDeficit>=0&&Hail is >=0 and <=99&&  // ↳ Verknüpft die Teilausdrücke mit >=
        SeedWear is >=0 and <=2&&SeedGrade+SeedWear<=2&&(SeedWear==0||Line>0)&&  // ↳ Handelssaat ohne bekannte Lagerzeit hat keine Altersstufe.
        Pollination>=0&&SetDays>=0&&Pollination<=100L*SetDays&&SeedGrade is >=0 and <=2&&  // ↳ Verknüpft die Teilausdrücke mit >=
        Vigor is >=0 and <=115&&MatureDays>=0&&LastCut>=0&&LastCut<=day&&Deferred>=0&&  // ↳ Ergänzt die Deklaration von Valid
        Thirst is >=0 and <=99&&Rot is >=0 and <=99&&Frost is >=0 and <=99&&Consumption is >=0 and <=36&&Bonus is >=0 and <=1&&Missing is >=0 and <=100&&GradeChange is >=-1 and <=1&&  // ↳ Ergänzt die Deklaration von Valid
        Math.Abs(LeanX)<=1&&Math.Abs(LeanZ)<=1&&(int)Causes is >=0 and <=32767&&(int)Scars is >=0 and <=32767&&  // ↳ Verknüpft die Teilausdrücke mit <=
        Line>=0&&Sire>=0&&Held>=0&&Held<=day&&(Held==0||Held>=Started)&&Spared is >=0 and <=2&&  // ↳ Verknüpft die Teilausdrücke mit >=
        (Fruits==null||Fruits.Count is >=1 and <=SeedBank.FruitTags&&Sire==0&&  // ↳ Eine gekennzeichnete Kürbisfrucht schließt die Bestäubung des ganzen Beets aus.
            Fruits.All(f=>f!=null&&f.Sire>=0&&f.Day>=Started&&f.Day<=day)&&Fruits.Select(f=>f.Day).SequenceEqual(Fruits.Select(f=>f.Day).Order()))&&  // ↳ Früchte bleiben in der Reihenfolge ihrer Kennzeichnung und nach der Aussaat.
        Days is {Count:<=12}&&Days.All(o=>o!=null)&&Days.Select(o=>o.Day).SequenceEqual(Days.Select(o=>o.Day).Distinct().Order())&&  // ↳ Ergänzt die Deklaration von Valid
        Days.All(o=>o.Day>=Started&&o.Day<=Last&&o.Water is >=0 and <=100&&o.Vigor is >=0 and <=115&&  // ↳ Ruft Days.All auf
            o.Stress is >=0 and <=100&&o.Damage is >=0 and <=100&&o.Light is >=0 and <=240&&  // ↳ Ergänzt die Argumente von Days.All
            o.Warmth is >=-100 and <=100&&(int)o.Causes is >=0 and <=32767);  // ↳ Ergänzt die Argumente von Days.All
}  // ↳ Ende von PlantHistory

// Eine von Hand bestäubte Kürbisblüte mit Etikett (BP-038.20). Sire ist die Linie des Pollens,
// 0 steht für Pollen der eigenen Linie. Die Fruchtnummer ist die Stelle in PlantHistory.Fruits.
public sealed record FruitTag(int Sire,int Day);  // ↳ Hält Vater und Tag der Bestäubung bis zum Öffnen der Frucht fest.
public sealed record SeedBatch(int Count,int TotalGrade);  // ↳ Definiert den Datensatz SeedBatch
public sealed record WildLeaves(Cell Source,int Day);  // ↳ Ein heute gepflücktes Bündel, ohne eigenen Handelsartikel.
public sealed class Habitat  // ↳ Definiert die Klasse Habitat
{  // ↳ Beginn von Habitat
    public HabitatSettings Settings=new();  // ↳ Initialisiert Settings mit eine neue Instanz mit ()
    public Dictionary<int,PlantHistory> Beds=[];  // ↳ Initialisiert Beds mit []
    public Dictionary<string,SeedBatch> Seeds=[];  // ↳ Initialisiert Seeds mit []
    public Dictionary<int,int> Pruned=[];  // ↳ Initialisiert Pruned mit []
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public GroundCover? Land;  // ↳ Legt Land vom Typ GroundCover? an
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public List<WildBee>? Bees;  // ↳ Ergänzt Valid um [JsonIgnore(Condition=JsonIgnoreCond…
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public WildLeaves? Greens;  // ↳ Nur während des Transports oder der Aufbewahrung am Pflücktag vorhanden.
    public int Seasons;  // ↳ Legt Seasons vom Typ int an
    internal bool Valid(State state)  // ↳ Definiert Valid mit Rückgabetyp bool
    {  // ↳ Beginn von Valid
        if(Bees!=null&&(Bees.Count>Valley.BeeLimit||Bees.Any(b=>!b.Valid)||Bees.Select(b=>b.Nest).Distinct().Count()!=Bees.Count))return false;  // ↳ Prüft die Bedingung (Bees!=null&&(Bees.Count>Valley.BeeLimit||Bees.A…
        if(Settings is not {Valid:true}||Seasons<0||Seasons>state.Farm.Day||Land is {Valid:false}||  // ↳ Liefert false, falls Settings is not {Valid:true}||Seasons<0|…
           Beds==null||Seeds==null||Pruned==null||Beds.Count>state.Farm.Tiles.Count)return false;  // ↳ Verknüpft die Teilausdrücke mit ==
        if(Greens is {} leaves&&(leaves.Day!=state.Farm.Day||!leaves.Source.Inside||Land==null||Land.Flowers[leaves.Source.Index]!=9||  // ↳ Ein Bündel braucht eine am selben Tag abgeerntete Wiese.
            !state.Land.Any(p=>p.Key==Valley.Plot(leaves.Source)&&p.Owner==0)))return false;  // ↳ Keine eingeführten Blätter von fremden Grundstücken.
        foreach(var (id,r) in Beds)  // ↳ Setzt Valid fort
            if(r==null||string.IsNullOrEmpty(r.Crop)||state.Farm.Find(id) is not {} bed||bed.Crop!=r.Crop||  // ↳ Liefert false, falls r==null||string.IsNullOrEmpty(r.Crop…
                r.Pests!=null&&(r.Last<r.Started||!r.Pests.Valid(id,state.Farm.Next))||  // ↳ Befallswege müssen zu einem abgeschlossenen Pflanztag gehören.
                r.SownSpots!=bed.SpotCount||  // ↳ Prüft die Aussaatmenge unabhängig von späteren Standortwechseln.
                r.Fruits!=null&&(!Valley.FruitSeedCrop(bed.Crop)||r.Fruits.Count>Valley.FruitRoom(bed))||  // ↳ Etiketten nur auf Kürbis und höchstens eines je Pflanze (BP-038.20).
                !Valley.ValidShoots(bed,r.Shoots)||!r.Valid(state.Farm.Day)||  // ↳ Ergänzt die Bedingung r==null||string.IsNullOrEmpty(r.Crop…
                r.LossDay!=0&&(Settings.Damage!=3||bed.Ready||!Valley.LastShoot(r))||  // ↳ Nur ein schwer geschädigter einzelner Überlebender kann freigegeben sein.
                !Valley.ValidPositions(state,bed,r.Positions)||  // ↳ Lehnt fremde Indizes, zu enge Abstände und Ziele außerhalb des Beets ab.
                r.LastWater is {Minute:int at} dose&&dose.Day==state.Farm.Day&&at>state.Farm.Minutes)return false;  // ↳ Verknüpft die Teilausdrücke mit &&
        return Seeds.All(x=>Valley.Content.Crop(x.Key)&&x.Value!=null&&x.Value.Count>0&&x.Value.Count<=100_000_000&&  // ↳ Liefert Seeds.All(x=>Valley.Content.Crop(x.Key)&&x…
            x.Value.TotalGrade>=0&&x.Value.TotalGrade<=2*x.Value.Count)&&  // ↳ Verknüpft die Teilausdrücke mit >=
            Pruned.All(x=>x.Value>=1&&x.Value<=state.Farm.Day&&state.Trees.Any(t=>t.Id==x.Key));  // ↳ Ruft Pruned.All auf
    }  // ↳ Ende von Valid
}  // ↳ Ende von Habitat

public sealed partial class Valley  // ↳ Definiert die Klasse Valley
{  // ↳ Beginn von Valley
    Habitat EnvironmentBook()=>Diary.Nature??=new();  // ↳ EnvironmentBook liefert Diary.Nature??=new()
    public HabitatSettings Nature=>Diary.Nature?.Settings??HabitatSettings.Natural;  // ↳ Nature liefert Diary.Nature?… oder ersatzweise HabitatSettings…
    public void SetNature(HabitatSettings settings)  // ↳ Definiert die Aktion SetNature
    {  // ↳ Beginn von SetNature
        if(!settings.Valid)throw new ArgumentOutOfRangeException(nameof(settings));  // ↳ Lehnt die Eingabe mit ArgumentOutOfRangeException ab, falls !settings.Valid
        if(Nature==settings)return;  // ↳ Beendet den Aufruf, falls Nature==settings
        if((Nature.Climate>0)!=(settings.Climate>0))foreach(var bed in F.Tiles)  // ↳ Beim Regelwechsel keine Flüsse aus inaktiven Tagen nachtragen.
            bed.Soil.Layers=settings.Climate>0&&F.Options.Reserve?SoilLayers.Start(bed.Soil.ExactMoisture):null;  // ↳ Bestehende Beete übernehmen ihren wirklichen Vorrat.
        if(settings.Damage!=3)foreach(var plant in EnvironmentBook().Beds.Values)plant.LossDay=0;  // ↳ Eine mildere Einstellung hebt den Verzicht auf Mindesternte sofort auf.
        EnvironmentBook().Settings=settings;  // ↳ Setzt EnvironmentBook().Settings auf settings
        Revision++;  // ↳ Erhöht Revision um eins
    }  // ↳ Ende von SetNature

    public PlantHistory? History(Tile t)=>Diary.Nature?.Beds.GetValueOrDefault(t.Id) is {} state&&state.Crop==t.Crop?state:null;  // ↳ History liefert je nach Diary.Nature?.Beds… entweder state oder null
    PlantHistory PlantState(Tile tile)  // ↳ Definiert PlantState mit Rückgabetyp PlantHistory
    {  // ↳ Beginn von PlantState
        if(History(tile) is {} record)return record;  // ↳ Liefert record, falls History(tile) is {} record
        return EnvironmentBook().Beds[tile.Id]=new(){Crop=tile.Crop,Started=F.Day};  // ↳ Liefert EnvironmentBook().Beds[tile.Id]=new(){Crop…
    }  // ↳ Ende von PlantState
    internal void RemoveNature(int id)  // ↳ Definiert die Aktion RemoveNature
    {  // ↳ Beginn von RemoveNature
        Diary.Nature?.Beds.Remove(id);  // ↳ Setzt RemoveNature fort
        Diary.Nature?.Pruned.Remove(id);  // ↳ Setzt RemoveNature fort
        S.Water.Quality?.LastDose?.Remove(id);  // ↳ Setzt RemoveNature fort
    }  // ↳ Ende von RemoveNature

    public int SeedGrade(string key)=>Diary.Nature?.Seeds.GetValueOrDefault(key) is {} lot?  // ↳ SeedGrade liefert je nach Diary.Nature?.Seeds… entweder Math.Clamp((lot… oder 1
        Math.Clamp((lot.TotalGrade+lot.Count/2)/lot.Count,0,2):1;  // ↳ Ruft Math.Clamp auf

    // Vitality of the saved seed is a state of this stand, not a heritable
    // trait. It travels with the seed lot of the line in the seed bank.
    int RememberSeed(Tile t)  // ↳ Definiert RememberSeed mit Rückgabetyp int
    {  // ↳ Beginn von RememberSeed
        if(History(t) is not {} state)return 1;  // ↳ Liefert 1, falls History(t) is not {} state
        int grade=state.Vigor<65||state.Scar>=35?0:state.Vigor>=93&&state.Stress<15?2:1;  // ↳ Initialisiert grade mit je nach state.Vigor<65||state… entweder 0 oder state.Vigor>…
        Diary.Nature!.Beds.Remove(t.Id);  // ↳ Entfernt t.Id aus Diary.Nature!.Beds
        return grade;  // ↳ Liefert grade
    }  // ↳ Ende von RememberSeed

    // Own lines bring their line and seed vitality. Trade seed keeps the
    // pooled grade that saves from before the seed bank may still hold.
    void StartCrop(Tile t,int line=0)  // ↳ Definiert die Aktion StartCrop
    {  // ↳ Beginn von StartCrop
        var record=PlantState(t);  // ↳ Initialisiert record mit PlantState(t)
        record.SownSpots=t.SpotCount;  // ↳ Bewahrt die gesetzte Anzahl über Tageswechsel und Folgeernten hinweg.
        if(Line(line) is {} strain){  // ↳ Führt den Zweig aus, wenn Line(line) is {} strain
            record.Line=line;  // ↳ Setzt record.Line auf line
            record.SeedWear=strain.Wear;record.SeedGrade=strain.SowingGrade;  // ↳ Die wirksame Keimkraft vor dem Verbrauch der letzten Portion festhalten.
            SeedOut(t.Crop,line,Planting.For(t).Portions);  // ↳ Ruft SeedOut auf
        }else if(Diary.Nature!.Seeds.TryGetValue(t.Crop,out var lot)){  // ↳ Ende von Bedingung Line(line) is {} strain
            record.SeedGrade=SeedGrade(t.Crop);  // ↳ Setzt record.SeedGrade auf SeedGrade(t.Crop)
            int used=Math.Min(Planting.For(t).Portions,lot.Count);  // ↳ Initialisiert used mit den kleineren Wert aus (Planting.For(t).Portions,lot.Count)
            int left=lot.Count-used;  // ↳ Initialisiert left mit lot.Count-used
            if(left==0)Diary.Nature.Seeds.Remove(t.Crop);  // ↳ Entfernt t.Crop aus Diary.Nature.Seeds, falls left==0
            else Diary.Nature.Seeds[t.Crop]=new(left,Math.Clamp(lot.TotalGrade-used*record.SeedGrade,0,2*left));  // ↳ Führt den Alternativzweig aus
        }  // ↳ Ende von Bedingung Diary.Nature!.Seeds.TryGetValue…
    }  // ↳ Ende von StartCrop

    void Stubble(Tile t)  // ↳ Definiert die Aktion Stubble
    {  // ↳ Beginn von Stubble
        if(Diary.Nature is not {} book)return;  // ↳ Beendet den Aufruf, falls Diary.Nature is not {} book
        if(t.Crop==""){book.Beds.Remove(t.Id);return;}  // ↳ Führt den Zweig aus, wenn t.Crop==""
        if(History(t) is not {} r)return;  // ↳ Beendet den Aufruf, falls History(t) is not {} r
        r.LastCut=F.Day;r.MatureDays=r.SetDays=r.Missing=r.Bonus=r.GradeChange=r.Thirst=r.Rot=r.Frost=r.Hail=0;r.Pollination=0;  // ↳ Setzt r.LastCut auf F.Day
        r.Stress/=2;r.Infection/=2;r.Insects/=2;  // ↳ Teilt r.Stress durch 2
        r.Delayed=false;  // ↳ Setzt r.Delayed auf false
        // A fresh harvest takes the pollinated pods with it.
        r.Sire=r.Spared=0;  // ↳ Setzt r.Sire auf r.Spared=0
        r.Fruits=null;  // ↳ Auch gekennzeichnete Kürbisfrüchte gehen mit der Frischernte als Ware vom Beet.
    }  // ↳ Ende von Stubble
}  // ↳ Ende von Valley
