using Bloom;  // ↳ Importiert Bloom
using static System.Math;  // ↳ Importiert System.Math

namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// One update after irrigation but before the common growth and bookkeeping
// step. The profile is taken from the plant atlas, including old cultivars.
public readonly record struct PlantRange(int Low,int High,int Hours,int Root,int Stem,bool Flowers)  // ↳ Definiert den Datensatz PlantRange
{  // ↳ Beginn von PlantRange
    public static PlantRange For(PlantProfile p)  // ↳ Definiert For mit Rückgabetyp PlantRange
    {  // ↳ Beginn von For
        var (low,high)=p.Climate switch{"kühl"=>(-4,23),"warm"=>(8,34),_=>(0,30)};  // ↳ Setzt var (low,high) auf den passenden Fall für p.Climate
        return new(low,high,p.Shade?3:p.Climate=="warm"?7:5,p.Root,p.Height,  // ↳ Liefert eine neue Instanz mit (low,high,p.Shade?3:p.Climate=="warm"?7:5…
            p.Use is "Frucht" or "Hülse"||p.Key is "sunflower" or "pumpkin" or "tomato" or "zucchini" or "pea" or "bean");  // ↳ Übergibt p.Use is "Frucht" or "Hülse"||p.Key is…
    }  // ↳ Ende von For
}  // ↳ Ende von PlantRange

public readonly record struct BedSample(LocalClimate Site,Vegetation Soil,PlantRange Range,Injury Causes,  // ↳ Definiert den Datensatz BedSample
    int Water,int Loss,int Burden,int Pollination,int Neighbours,WaterValues? Irrigation);  // ↳ Übernimmt Water vom Typ int

public sealed partial class Valley  // ↳ Definiert die Klasse Valley
{  // ↳ Beginn von Valley
    // Never increase a contracted quantity above the variety/density forecast.
    // Successful pollination can retain a portion at risk and improve the grade.
    GrowthImpact Response(Tile tile)  // ↳ Definiert Response mit Rückgabetyp GrowthImpact
    {  // ↳ Beginn von Response
        if(History(tile) is not {} r)return default;  // ↳ Liefert default, falls History(tile) is not {} r
        var settings=Nature;  // ↳ Initialisiert settings mit Nature
        bool yield=settings.Damage>0;  // ↳ Initialisiert yield mit settings.Damage>0
        // Die Linie verschiebt den möglichen Ertrag. Trockenstress, Fäulnis, Frost, Hagel und Dauerschaden treffen
        // dieselbe Ernte nur einmal: Es gilt der stärkere Verlust, die Mindesternte schützt der Anbaukern.
        var (missing,grade)=DryToll(tile);  // ↳ Setzt var (missing,grade) auf DryToll(tile)
        var rot=WetToll(tile);  // ↳ Initialisiert rot mit WetToll(tile)
        var frost=FrostToll(tile);  // ↳ Initialisiert frost mit FrostToll(tile)
        var hail=HailToll(tile);  // ↳ Initialisiert hail mit HailToll(tile)
        missing=Max(missing,Max(rot.Missing,Max(frost.Missing,hail.Missing)));grade=Min(grade,Min(rot.Grade,Min(frost.Grade,hail.Grade)));  // ↳ Setzt missing auf Max(missing,Max(rot.Missing,Max(frost…
        int damage=yield?DamageGrade(tile,r.GradeChange):0;  // ↳ Initialisiert damage mit je nach yield entweder DamageGrade(tile… oder 0
        return new(Max(yield?r.Missing:0,missing)-BredYield(tile,r),grade<0?grade:damage,  // ↳ Liefert eine neue Instanz mit (Max(yield?r.Missing:0,missing)-BredYield…
            settings.Climate>0||DryRule>0?r.Consumption:0,  // ↳ Übergibt settings.Climate>0||DryRule>0?r…
            r.Last==F.Day&&(settings.Climate>0&&r.Delayed||r.Held==F.Day));  // ↳ Übergibt r.Last==F.Day&&(settings.Climate>0&&r…
    }  // ↳ Ende von Response

    // Die Note aus dem Schadensmodell. Standortstress (Salz, Schatten, Enge, Klima) und Nährstoffmangel kosten die Güte
    // bereits im Anbaukern, das Schadensmodell rechnet dieselben Lasten mit: Auch hier gilt der stärkere Verlust, nicht
    // die Summe (BP-040). Die Ernteversicherung vergleicht mit derselben Regel.
    internal int DamageGrade(Tile tile,int change)=>change<0&&(tile.Exposure>=2||F.Options.Nutrients&&tile.Soil.Deficit)?0:change;  // ↳ DamageGrade liefert je nach change<0&&(tile.Exposure>… entweder 0 oder change

    public static Cell CentreOf(Site b)=>new((int)Floor(b.X),(int)Floor(b.Z));  // ↳ CentreOf liefert eine neue Instanz mit ((int)Floor(b.X),(int)Floor(b.Z))

    public BedSample InspectPlant(Tile t)=>ReadPlant(t,null);  // ↳ Definiert die Aktion InspectPlant.
    BedSample ReadPlant(Tile t,IReadOnlyList<BeeVisit>? activity)  // ↳ Ergänzt ReadPlant um BedSample ReadPlant(Tile…
    {  // ↳ Beginn von InspectPlant
        if(t.Crop==""||By(t.Id) is not {} site)throw new ArgumentException("Kein bepflanztes Beet",nameof(t));  // ↳ Lehnt die Eingabe mit ArgumentException ab, falls t.Crop==""||By(t.Id) is not {} site
        var sky=ClimateAt(site);  // ↳ Initialisiert sky mit ClimateAt(site)
        var centre=CentreOf(site);  // ↳ Initialisiert centre mit CentreOf(site)
        var soil=FloraAt(centre);  // ↳ Initialisiert soil mit FloraAt(centre)
        var botany=Atlas.Profiles[t.Crop];  // ↳ Initialisiert botany mit Atlas.Profiles[t.Crop]
        var traits=PlantRange.For(botany);  // ↳ Initialisiert traits mit PlantRange.For(botany)
        var history=History(t);  // ↳ Initialisiert history mit History(t)
        var pattern=Planting.For(t);  // ↳ Initialisiert pattern mit Planting.For(t)
        var rules=Nature;  // ↳ Initialisiert rules mit Nature
        var q=S.Water.Quality;  // ↳ Initialisiert q mit S.Water.Quality
        WaterValues? source=q?.LastDose?.GetValueOrDefault(t.Id) is {Litres:>0} dose?  // ↳ Initialisiert source mit je nach q?.LastDose?… entweder WaterValues.Mix… oder null
            WaterValues.Mix(dose,S.Seed):null;  // ↳ Ruft WaterValues.Mix auf
        int water=Game.Moisture(t),nearby=0,diversity=0;  // ↳ Legt water, nearby, diversity vom Typ int an
        int required=pattern.Water;  // ↳ Initialisiert required mit pattern.Water
        int demand=Clamp((int)Round(sky.Evaporation*(traits.Root>1?.73:1.07)*(t.Density>0?1.12:1)  // ↳ Initialisiert demand mit Clamp((int)Round(sky.Evaporation*(traits…
            *(1+soil.Compaction*.0018-soil.Humus*.001)),0,24);
        int burden=0;  // ↳ Initialisiert burden mit 0
        var flags=Injury.None;  // ↳ Initialisiert flags mit Injury.None
        void Risk(Injury cause,int amount){flags|=cause;burden+=amount;}  // ↳ Definiert die lokale Funktion Risk
        foreach(var other in F.Tiles){  // ↳ Verarbeitet jedes other aus F.Tiles
            if(other==t||other.Crop==""||other.Age==0)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls other==t||other.Crop==""||other.Age==0
            double dx=other.X-t.X,dz=other.Y-t.Y,d=dx*dx+dz*dz;  // ↳ Legt dx, dz, d vom Typ double an
            if(d>36)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls d>36
            var p=Atlas.Profiles[other.Crop];  // ↳ Initialisiert p mit Atlas.Profiles[other.Crop]
            if(d<=6&&p.Root==traits.Root&&other.Density>=0&&t.Density>=0)nearby++;  // ↳ Erhöht nearby um eins, falls d<=6&&p.Root==traits.Root&&other…
            if(other.Crop!=t.Crop&&other.Age*2>=other.Definition.Days)diversity+=5;  // ↳ Ergänzt diversity um 5, falls other.Crop!=t.Crop&&other.Age*2>=other…
        }  // ↳ Ende von Schleife über F.Tiles
        int flowers=0,count=0;  // ↳ Legt flowers, count vom Typ int an
        {  // ↳ Beginn von InspectPlant
            var meadow=Diary.Nature?.Land;  // ↳ Initialisiert meadow mit Diary.Nature?.Land
            for(int dx=-3;dx<=3;dx++)for(int dz=-3;dz<=3;dz++){  // ↳ Wiederholt den Schritt, solange dx<=3
                var p=centre.Offset(dx,dz);  // ↳ Initialisiert p mit centre.Offset(dx,dz)
                if(!p.Inside||Plot(p)!=Plot(centre))continue;  // ↳ Wechselt zum nächsten Durchlauf, falls !p.Inside||Plot(p)!=Plot(centre)
                count++;  // ↳ Erhöht count um eins
                if(Climate.OpenGround(p))flowers+=meadow?.Flowers[p.Index]??128;  // ↳ Ergänzt flowers um meadow?.Flowers[p.Index]??128, falls Climate.OpenGround(p)
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von InspectPlant
        int visits=traits.Flowers&&t.Age*2>=t.Definition.Days&&!t.Ready&&!sky.Glass?  // ↳ Ordnet den Bestäubungsbonus ausschließlich blühenden Freilandkulturen zu.
            3*(activity??BeeFlights()).Count(v=>v.Bed==t.Id)+HiveVisits():0;  // ↳ Wildbienenbesuche und Punkte der Honigbienen teilen sich die neun Punkte darunter, kein Besuch zählt doppelt.
        int pollination=F.Season==3?0:Clamp(41+Math.Min(9,visits)+Min(18,diversity)+(count==0?17:flowers/count/7)  // ↳ Setzt pollination auf F.Season==3?0:Clamp(41+Math.Min(9…
            +(F.Weather=="sun"?21:F.Weather is "rain" or "snow"?-18:4)-(sky.Glass?16:0)  // ↳ Ergänzt die Argumente von Clamp
            -(int)Max(0,sky.Breeze-4)*3,0,100);  // ↳ Ergänzt die Argumente von Clamp
        if(water<required&&!t.Ready)Risk(Injury.Drought,19+Min(13,(required-water)/3));  // ↳ Ruft Risk auf, falls water<required&&!t.Ready
        bool seedCold=SeedCold(t,history,sky);  // ↳ BP-103.15: Liegt die Saattiefe am Aussaattag unter der Keimgrenze, zählt die erste Nacht wie kalte Luft.
        if(sky.Temperature<traits.Low||sky.GroundTemperature<traits.Low-1||seedCold)Risk(Injury.Frost,sky.Temperature<0?23:11);  // ↳ Kälte durch Luft, Boden am Nachmittag oder kalte Saattiefe, eine Belastung.
        if((flags&Injury.Frost)==0&&sky.Glass&&GlassNight(site) is int night&&night<traits.Low)Risk(Injury.Frost,night<0?23:11);  // ↳ Offene Lüftung in der Nacht lässt die Talkälte ins Gewächshaus (BP-045.01).
        if(sky.Temperature>traits.High||sky.GroundTemperature>traits.High+2)Risk(Injury.Heat,15);  // ↳ Ruft Risk auf, falls sky.Temperature>traits.High||sky…
        if(water>=93&&(history?.HeavyRain??0)>0&&(sky.Ground==SoilKind.Ton||soil.Compaction>74))Risk(Injury.WetRoots,16);  // ↳ Ruft Risk auf, falls water>=93&&(history?.HeavyRain??0)>0&&…
        if(sky.SunHours<traits.Hours&&sky.Shade>.21f)Risk(Injury.Shade,10);  // ↳ Ruft Risk auf, falls sky.SunHours<traits.Hours&&sky.Shade>…
        if(Diary.SiteEffects&&q!=null&&WaterValues.CropLimit(t.Crop) is {} limit&&q.SoilEc(t.Id)>limit)  // ↳ Ruft Risk auf, falls Diary.SiteEffects&&q!=null&&WaterValues…
            Risk(Injury.Salt,15);  // ↳ Ruft Risk auf
        double? buffered=t.Soil.BufferPh is decimal ph?(double)ph:source?.Ph;  // ↳ Bei alten Analysen ohne gespeicherte Pufferung gilt weiterhin der letzte bekannte Wert.
        if((buffered is <5.55 or >7.62||source?.Hardness>19)&&traits.Root<=2)Risk(Injury.Mineral,6);  // ↳ Härte bleibt eine Eigenschaft der Gabe. Beide Belastungen nur einmal werten.
        if(NutrientShortage(t,pattern))  // ↳ Beet, Wurzelvorschau und Nacht erkennen denselben Nährstoffmangel.
            Risk(Injury.Nutrition,13);  // ↳ Ruft Risk auf
        if((nearby>=2&&t.Density>0)||(!sky.Glass&&t.Weed&&F.Options.Weeds))Risk(Injury.Crowding,8);  // ↳ Ruft Risk auf, falls (nearby>=2&&t.Density>0)||(!sky.Glass&&t…
        // Wind counts at the height of the crown, against the limits of the species.
        var gale=WindLoadAt(t,site,centre,DayWind);  // ↳ Initialisiert gale mit WindLoadAt(t,site,centre,DayWind)
        if(gale.Level>=WindStrain.Strained)Risk(Injury.Wind,7);  // ↳ Ruft Risk auf, falls gale.Level>=WindStrain.Strained
        if(rules.Storm>0&&gale.Level>=WindStrain.Lodging)  // ↳ Ruft Risk auf, falls rules.Storm>0&&gale.Level>=WindStrain…
            Risk(Injury.Storm,(gale.Level==WindStrain.Breaking?12:8)*rules.Storm);  // ↳ Ruft Risk auf
        if(rules.Traffic>1&&history?.Wheel>0)Risk(Injury.Wheel,Min(30,history.Wheel));  // ↳ Ruft Risk auf, falls rules.Traffic>1&&history?.Wheel>0
        if(rules.Infestation>0&&history?.Infection>=26)Risk(Injury.Mildew,14);  // ↳ Ruft Risk auf, falls rules.Infestation>0&&history?.Infection>…
        if(rules.Infestation>0&&history?.Insects>=26)Risk(Injury.Insects,12);  // ↳ Ruft Risk auf, falls rules.Infestation>0&&history?.Insects>…
        if(t.Ready&&history?.MatureDays>t.Definition.Days+1)Risk(Injury.Old,9);  // ↳ Ruft Risk auf, falls t.Ready&&history?.MatureDays>t…
        return new(sky,soil,traits,flags,water,demand,Clamp(burden,0,64),pollination,nearby,source);  // ↳ Liefert eine neue Instanz mit (sky,soil,traits,flags,water,demand,Clamp…
    }  // ↳ Ende von InspectPlant

    public int EvaporationLoss(Tile t,BedSample current)=>  // ↳ EvaporationLoss liefert je nach t.Ready||!F.Options… entweder 0 oder Min(36,(current…
        t.Ready||!F.Options.Reserve?0:Min(36,(current.Loss*Nature.Climate+1)/2+DryEvaporation(t));  // ↳ Verknüpft die Teilausdrücke mit ||

    // Persist the shoot angle response in steps of 0.01 %. Last-bit differences
    // in the native trigonometry and in older saves should not accumulate.
    internal static float LeanToLight(float previous,float light)  // ↳ Definiert LeanToLight mit Rückgabetyp float
    {  // ↳ Beginn von LeanToLight
        const int scale=10_000;  // ↳ Initialisiert scale mit 10_000
        int Units(float x)=>(int)Round(Clamp((double)x,-1,1)*scale);  // ↳ Definiert die lokale Funktion Units
        int weighted=71*Units(previous)+29*Units(light);  // ↳ Initialisiert weighted mit 71*Units(previous)+29*Units(light)
        return (weighted+Sign(weighted)*50)/100/(float)scale;  // ↳ Liefert (weighted+Sign(weighted)*50)/100/(float…
    }  // ↳ Ende von LeanToLight

    public static string AphidName(string crop)=>crop switch{  // ↳ Für den Spielvergleich eine typische Blattlaus je Wirt benennen.
        "pea"=>"Erbsenblattlaus","bean"=>"Schwarze Bohnenlaus","radish" or "cabbage"=>"Mehlige Kohlblattlaus",  // ↳ Die Nachbarprüfung bleibt auf dieselbe Kultur beschränkt.
        "carrot"=>"Möhrenblattlaus","lettuce"=>"Salatblattlaus","tomato" or "pepper"=>"Grüne Pfirsichblattlaus",_=>"Blattläuse"  // ↳ Ohne eindeutige Zuordnung nur die Gruppe angeben.
    };  // ↳ Ende der Modellarten.
    readonly record struct PestSource(Site Site,string Crop,bool Mildew,bool Aphids);  // ↳ Vor der ersten Änderung alle ansteckenden Freilandbeete erfassen.
    List<PestSource> PestSources(){  // ↳ Der gleiche Ausgangsbestand gilt für jedes Ziel derselben Nacht.
        List<PestSource> sources=[];  // ↳ Gesunde Beete erzeugen keinen Suchaufwand in der Nachbarschaft.
        foreach(var t in F.Tiles)if(t.Crop!=""&&History(t) is {} r&&(r.Infection>=Outbreak||r.Insects>=Outbreak)&&By(t.Id) is {Kind:"bed"} site)  // ↳ Unter Glas bleibt Befall auf das einzelne Haus begrenzt.
            sources.Add(new(site,t.Crop,r.Infection>=Outbreak,r.Insects>=Outbreak));  // ↳ Keine veränderlichen Akten als Quelle festhalten.
        return sources;  // ↳ Ein heute neu erreichter Schwellenwert wirkt frühestens morgen.
    }  // ↳ Ende der Bestandsaufnahme.
    void LeafPressure(Tile t,PlantHistory r,BedSample sample,int level,List<PestSource>? neighbours){  // ↳ Lokale Belastung und Eintrag aus einem Nachbarbeet getrennt begründen.
        var sky=sample.Site;bool damp=sky.Humidity>70&&sky.Temperature>8,warm=sky.Temperature>16;  // ↳ Dieselben Witterungsgrenzen wie am Ursprung.
        bool spores=damp&&(t.Density>0||t.Weed||sky.Glass),pests=warm&&(t.Weed||sample.Neighbours>=2||sky.Humidity<43);  // ↳ Bereits eigener Befallsdruck hat Vorrang vor einem zweiten Auslöser.
        int fungus=0,aphids=0;double fungusRange=4,aphidRange=3;  // ↳ Sporen reichen im Spiel weiter als überwechselnde Blattläuse.
        if(neighbours is {Count:>0}&&!sky.Glass&&(damp&&!spores||warm&&!pests)&&By(t.Id) is {} target){  // ↳ Bei geeigneter Witterung nur tatsächlich offene Übertragungswege prüfen.
            foreach(var origin in neighbours){  // ↳ Bei Gleichstand entscheidet die kleinere Beetnummer, nie die Reihenfolge im Spielstand.
                int id=origin.Site.Id;if(id==t.Id||origin.Crop!=t.Crop)continue;  // ↳ Keine Selbstansteckung und kein Wirtswechsel.
                double d=Range(target,origin.Site);  // ↳ Luftlinie zwischen den tatsächlichen Beetmitten in Metern.
                if(damp&&!spores&&origin.Mildew&&(d<fungusRange||d==fungusRange&&(fungus==0||id<fungus))){fungus=id;fungusRange=d;}  // ↳ Nur eine Sporenquelle bis einschließlich vier Meter.
                if(warm&&!pests&&origin.Aphids&&(d<aphidRange||d==aphidRange&&(aphids==0||id<aphids))){aphids=id;aphidRange=d;}  // ↳ Nur eine Blattlausquelle bis einschließlich drei Meter.
            }  // ↳ Ende der Nachbarsuche.
        }  // ↳ Ende der Übertragungsprüfung.
        int mold=r.Infection,bugs=r.Insects;  // ↳ Die Zahlen vor der gemeinsamen Abrechnung sichern.
        r.Infection=Clamp(mold+(level>0&&(spores||fungus>0)?Spread(t,9*level):-12),0,100);  // ↳ Die Sortentoleranz wirkt einmal pro Nacht und Befallsart.
        r.Insects=Clamp(bugs+(level>0&&(pests||aphids>0)?Spread(t,8*level):-11),0,100);  // ↳ Der bekannte Rückgang bleibt auch bei deaktivierter Regel erhalten.
        r.Pests=level>0&&mold+bugs+r.Infection+r.Insects>0?new(r.Infection>mold?fungus:0,r.Insects>bugs?aphids:0,mold,bugs,r.Infection,r.Insects):null;  // ↳ Eine gedeckelte Belastung erzeugt keinen erfundenen Fremdeintrag.
    }  // ↳ Ende des Blattbefalls.

    internal void VegetationNight()  // ↳ Definiert die Aktion VegetationNight
    {  // ↳ Beginn von VegetationNight
        // Fruit growth has just been booked. A previous inspection of the
        // orchard must never change the night's geometry or crop outcome.
        climate=null;  // ↳ Setzt climate auf null
        FrostEvening();  // ↳ Ruft FrostEvening auf
        HeatEvening();  // ↳ Ruft HeatEvening auf
        DownpourEvening();  // ↳ Ruft DownpourEvening auf
        StationEvening();  // ↳ Die Wetterstation misst mit demselben Abendklima wie Frost, Hitze und Guss (BP-103.17).
        bool hail=HailToday;  // ↳ Initialisiert hail mit HailToday
        var rules=Nature;  // ↳ Initialisiert rules mit Nature
        var neighbours=rules.Infestation>0?PestSources():null;  // ↳ Ohne eingeschaltete Befallsregel keine zusätzlichen Wege berechnen.
        var activity=BeeFlights();  // ↳ Nutzt am Abend eine gemeinsame Besuchsliste für alle Pflanzen.
        List<Tile>? failed=null;  // ↳ Das Räumen bis nach der letzten Nachbarschaftsmessung aufschieben.
        int delayed=0,injured=0,health=0,thirsty=0,soaked=0,bitten=0;  // ↳ Legt delayed, injured, health, thirsty, soaked, bitten vom Typ int an
        foreach(var t in F.Tiles){  // ↳ Verarbeitet jedes t aus F.Tiles
            if(t.Crop=="")continue;  // ↳ Wechselt zum nächsten Durchlauf, falls t.Crop==""
            var r=PlantState(t);  // ↳ Initialisiert r mit PlantState(t)
            if(r.Last==F.Day)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls r.Last==F.Day
            var a=ReadPlant(t,activity);  // ↳ Berechnet die Tageswerte aus den tatsächlichen Besuchen am Beet.
            var micro=a.Site;  // ↳ Initialisiert micro mit a.Site
            bool dry=a.Causes.HasFlag(Injury.Drought);  // ↳ Initialisiert dry mit a.Causes.HasFlag(Injury.Drought)
            r.Last=F.Day;r.Causes=a.Causes;  // ↳ Setzt r.Last auf F.Day
            r.HeavyRain=a.Water>=93?r.HeavyRain+1:0;  // ↳ Setzt r.HeavyRain auf je nach a.Water>=93 entweder r.HeavyRain+1 oder 0
            r.WaterDeficit=dry?r.WaterDeficit+1:0;  // ↳ Setzt r.WaterDeficit auf je nach dry entweder r.WaterDeficit+1 oder 0
            if(dry&&DryStress(t)){r.Thirst=Min(99,r.Thirst+1);thirsty++;}  // ↳ Führt den Zweig aus, wenn dry&&DryStress(t)
            if(Waterlogged(t,a.Water)){r.Rot=Min(99,r.Rot+1);soaked++;}  // ↳ Führt den Zweig aus, wenn Waterlogged(t,a.Water)
            if(FrostBite(t,micro,a.Range)){r.Frost=Min(99,r.Frost+1);bitten++;}  // ↳ Führt den Zweig aus, wenn FrostBite(t,micro,a.Range)
            if(hail&&Outdoors(t)&&!HailNetted(t.Id))r.Hail=Min(99,r.Hail+1);  // ↳ Setzt r.Hail auf Min(99,r.Hail+1), falls hail&&Outdoors(t)&&!HailNetted(t.Id)
            r.StormDays=(r.Causes&Injury.Storm)!=0?r.StormDays+1:0;  // ↳ Setzt r.StormDays auf je nach (r.Causes&Injury.Storm)!… entweder r.StormDays+1 oder 0
            r.MatureDays=t.Ready?r.MatureDays+1:0;  // ↳ Setzt r.MatureDays auf je nach t.Ready entweder r.MatureDays+1 oder 0
            r.LeanX=LeanToLight(r.LeanX,micro.ToLightX);  // ↳ Setzt r.LeanX auf LeanToLight(r.LeanX,micro.ToLightX)
            r.LeanZ=LeanToLight(r.LeanZ,micro.ToLightZ);  // ↳ Setzt r.LeanZ auf LeanToLight(r.LeanZ,micro.ToLightZ)
            if((r.Causes&Injury.Storm)!=0)LayOver(t,r);  // ↳ Ruft LayOver auf, falls (r.Causes&Injury.Storm)!=0
            LeafPressure(t,r,a,rules.Infestation,neighbours);  // ↳ Wetter, Nachbarbeete und Sortentoleranz gemeinsam einmal auswerten.
            if(r.Infection>=Outbreak||r.Insects>=Outbreak)health++;  // ↳ Erhöht health um eins, falls r.Infection>=Outbreak||r.Insects>…
            if(a.Range.Flowers&&t.Age*2>=t.Definition.Days&&!t.Ready){  // ↳ Führt den Zweig aus, wenn a.Range.Flowers&&t.Age*2>=t.Definition…
                r.Pollination+=a.Pollination;r.SetDays++;  // ↳ Ergänzt r.Pollination um a.Pollination
            }  // ↳ Ende von Bedingung a.Range.Flowers&&t.Age*2>=t…
            int recovery=a.Burden==0?18+(t.Feed?5:0)+a.Soil.Humus/55:6;  // ↳ Initialisiert recovery mit je nach a.Burden==0 entweder 18+(t.Feed?5:0)+a… oder 6
            int burden=Bred(t) is {} line?Genome.Burden(a.Burden,line.Score(Trait.Hardiness)):a.Burden;  // ↳ Initialisiert burden mit je nach Bred(t) is {} line entweder Genome.Burden(a… oder a.Burden
            r.Stress=Clamp(r.Stress+burden-recovery,0,100);  // ↳ Setzt r.Stress auf Clamp(r.Stress+burden-recovery,0,100)
            // A healed plant keeps its older scars. Only new tissue regains
            // vigour. Damage never deletes a bed or the last harvestable unit.
            bool chronic=r.Stress>=48&&a.Burden>0;  // ↳ Initialisiert chronic mit r.Stress>=48&&a.Burden>0
            int damage=0;  // ↳ Initialisiert damage mit 0
            if(rules.Damage>0&&(chronic||r.Wheel>0||r.StormDays>0||r.MatureDays>t.Definition.Days+3)){  // ↳ Führt den Zweig aus, wenn rules.Damage>0&&(chronic||r.Wheel>0||r…
                int shock=r.Wheel/4+r.StormDays*rules.Storm+(chronic?5:0)+(r.MatureDays>t.Definition.Days+3?4:0);  // ↳ Initialisiert shock mit r.Wheel/4+r.StormDays*rules.Storm+…
                damage=Clamp(shock*rules.Damage,0,35);  // ↳ Setzt damage auf Clamp(shock*rules.Damage,0,35)
                if(damage>0){  // ↳ Führt den Zweig aus, wenn damage>0
                    r.Scar=Min(100,r.Scar+damage);  // ↳ Setzt r.Scar auf Min(100,r.Scar+damage)
                    r.Scars|=r.Causes;  // ↳ Aktualisiert r.Scars über |= mit r.Causes
                    injured++;  // ↳ Erhöht injured um eins
                }  // ↳ Ende von Bedingung damage>0
            }  // ↳ Ende von Bedingung rules.Damage>0&&(chronic||r…
            int dead=DevelopShoots(t,r,a,damage);  // ↳ Initialisiert dead mit DevelopShoots(t,r,a,damage)
            if(dead>0&&dead==r.Shoots!.Length/4){(failed??=[]).Add(t);continue;}  // ↳ Abgestorbene Bestände benötigen keine weitere Wachstumsrechnung.
            r.Wheel=0;  // ↳ Setzt r.Wheel auf 0
            r.Vigor=Clamp(100+(r.SeedGrade-1)*4-r.Stress/2-r.Scar/3,16,110);  // ↳ Setzt r.Vigor auf Clamp(100+(r.SeedGrade-1)*4-r.Stress/2-r…
            int load=rules.Climate;  // ↳ Initialisiert load mit rules.Climate
            r.Consumption=EvaporationLoss(t,a);  // ↳ Setzt r.Consumption auf EvaporationLoss(t,a)
            r.Delayed=false;  // ↳ Setzt r.Delayed auf false
            if(!t.Ready&&!dry&&load>0&&r.Stress>44){  // ↳ Führt den Zweig aus, wenn !t.Ready&&!dry&&load>0&&r.Stress>44
                r.Deferred+=load*(r.Stress-32);  // ↳ Ergänzt r.Deferred um load*(r.Stress-32)
                if(r.Deferred>=135){r.Deferred-=135;r.Delayed=true;delayed++;}  // ↳ Führt den Zweig aus, wenn r.Deferred>=135
            }  // ↳ Ende von Bedingung !t.Ready&&!dry&&load>0&&r…
            if(SlowNight(t,r))r.Held=F.Day;  // ↳ Setzt r.Held auf F.Day, falls SlowNight(t,r)
            if(!t.Ready){  // ↳ Führt den Zweig aus, wenn !t.Ready
                int poll=r.SetDays==0?60:(int)(r.Pollination/r.SetDays);  // ↳ Initialisiert poll mit je nach r.SetDays==0 entweder 60 oder (int)(r.Pollinati…
                int factor=r.Stress+r.Scar+(a.Range.Flowers&&poll<33?20:0);  // ↳ Initialisiert factor mit r.Stress+r.Scar+(a.Range…
                int baseYield=Planting.For(t).Yield;  // ↳ Initialisiert baseYield mit Planting.For(t).Yield
                int deficit=factor*rules.Damage/2;  // ↳ Initialisiert deficit mit factor*rules.Damage/2
                r.Missing=Min(baseYield-1,Min(100,(baseYield*deficit+122)/245));  // ↳ Setzt r.Missing auf Min(baseYield-1,Min(100,(baseYield*deficit…
                r.Bonus=poll>=78&&r.Stress<22&&r.Scar==0&&a.Range.Flowers?1:0;  // ↳ Setzt r.Bonus auf je nach poll>=78&&r.Stress<22&&r… entweder 1 oder 0
                int loss=baseYield*dead/Planting.For(t).Plants;  // ↳ Initialisiert loss mit baseYield*dead/Planting.For(t).Plants
                r.Missing=Min(baseYield-1,Max(loss,r.Missing-r.Bonus));  // ↳ Setzt r.Missing auf Min(baseYield-1,Max(loss,r.Missing-r.Bonus…
                r.GradeChange=deficit>=41?-1:r.Bonus>0&&r.SeedGrade>=1?1:0;  // ↳ Setzt r.GradeChange auf je nach deficit>=41 entweder -1 oder r.Bonus>0&&r…
            }  // ↳ Ende von Bedingung !t.Ready
            if(r.Days.Count>=12)r.Days.RemoveAt(0);  // ↳ Ruft r.Days.RemoveAt mit 0 auf, falls r.Days.Count>=12
            r.Days.Add(new(F.Day,a.Water,r.Vigor,r.Stress,r.Scar,(int)Round(micro.SunHours*10),  // ↳ Ergänzt new(F.Day,a.Water,r.Vigor,r… in r.Days
                (int)Round(micro.Temperature),r.Causes));  // ↳ Übergibt (int)Round(micro.Temperature)
        }  // ↳ Ende von Schleife über F.Tiles
        if(failed!=null)foreach(var lost in failed){  // ↳ Alle Nachbarn wurden noch mit derselben Bepflanzung ausgewertet.
            ClearPlant(lost);Stubble(lost);  // ↳ Bestehenden Umbruch ohne Auszahlung oder Saatrückgabe verwenden.
        }  // ↳ Das freie Beet darf in dieser Nacht nicht mehr wachsen.
        if(thirsty>0){  // ↳ Führt den Zweig aus, wenn thirsty>0
            S.Dry!.Thirst=Min(DryLedger.Counter,S.Dry.Thirst+thirsty);  // ↳ Setzt S.Dry!.Thirst auf Min(DryLedger.Counter,S.Dry.Thirst+thirsty…
            F.Log.Events.Add($"Trockenstress auf {thirsty} Beet{(thirsty>1?"en":"")}. Jeder weitere Tag ohne genug Wasser mindert Güte und Menge dieser Ernte.");  // ↳ Ergänzt $"Trockenstress auf {thirsty}… in F.Log.Events
        }  // ↳ Ende von Bedingung thirsty>0
        if(soaked>0){  // ↳ Führt den Zweig aus, wenn soaked>0
            S.Wet!.Rot=Min(DryLedger.Counter,S.Wet.Rot+soaked);  // ↳ Setzt S.Wet!.Rot auf Min(DryLedger.Counter,S.Wet.Rot+soaked)
            F.Log.Events.Add($"Staunässe auf {soaked} Beet{(soaked>1?"en":"")}. Jede weitere Nacht im Wasser mindert Güte und Menge dieser Ernte.");  // ↳ Ergänzt $"Staunässe auf {soaked} Beet{… in F.Log.Events
        }  // ↳ Ende von Bedingung soaked>0
        if(bitten>0){  // ↳ Führt den Zweig aus, wenn bitten>0
            S.Frost!.Bitten=Min(DryLedger.Counter,S.Frost.Bitten+bitten);  // ↳ Setzt S.Frost!.Bitten auf Min(DryLedger.Counter,S.Frost.Bitten…
            F.Log.Events.Add($"Frost auf {bitten} Beet{(bitten>1?"en":"")} im Freiland. Erfrorene Triebe mindern Güte und Menge dieser Ernte.");  // ↳ Ergänzt $"Frost auf {bitten} Beet{… in F.Log.Events
        }  // ↳ Ende von Bedingung bitten>0
        if(delayed>0)F.Log.Events.Add($"Mikroklima · {delayed} Wachstumspausen. Im Pflanzeninspektor Belastung und Pflege prüfen.");  // ↳ Ergänzt $"Mikroklima · {delayed}… in F.Log.Events, falls delayed>0
        if(injured>0)F.Log.Events.Add($"Dauerschäden an {injured} Kulturen. Ursachen und Ernteprognose im Pflanzeninspektor.");  // ↳ Ergänzt $"Dauerschäden an {injured}… in F.Log.Events, falls injured>0
        if(health>0)F.Log.Events.Add($"Blattbefall auf {(health==1?"1 Beet":$"{health} Beeten")}. Unter Vegetation die Pflege prüfen.");  // ↳ Meldet Blattbefall mit passender Einzahl (BP-105.06).
    }  // ↳ Ende von VegetationNight
}  // ↳ Ende von Valley
