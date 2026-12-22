using System.Globalization;  // ↳ Formatiert Gradzahlen mit deutschem Komma.
using System.Text.Json.Serialization;  // ↳ Steuert, welche Angaben der Spielstand schreibt.
using Bloom;  // ↳ Nutzt Ergebnisse und Begriffe des Kerns.
using static Bloom.Result;  // ↳ Kurzformen Yes und No für Rückmeldungen.
namespace Tal;  // ↳ Ordnet die Bodenwärme dem Tal zu.

// BP-103.15 · Bodentemperatur in Saattiefe. Das Hofklima rechnet Luft und Boden an der Oberfläche zur festen Bezugsstunde
// 14 Uhr (ClimateGrid.At). Für eine Saat zählt dagegen die kälteste Stunde in ihrer Tiefe: Der Boden schwingt über den Tag
// um sein Tagesmittel, an der Oberfläche umso stärker, je mehr Sonne der Ort heute bekommt. Nach unten wird die Schwingung
// kleiner und kommt später an, wie eine Wärmewelle im Boden (Dämpfungstiefe je Bodenart). Am kältesten ist es kurz nach
// Sonnenaufgang, am wärmsten am frühen Nachmittag. Eine Messung am Beet kostet Arbeitszeit und hält Uhrzeit, Tiefe und Wert
// fest. Liegt der Morgenwert unter der Keimgrenze der Kultur (Flora/Keimung.psv), warnt der Saatplan, auch wenn die
// Oberfläche nachmittags warm ist. Wärmekeimer (Kulturen mit Klima „warm“ wie Tomate, Bohne, Gurke oder Kürbis) sind bei
// der Keimung kälteempfindlich: Gesät in so kalten Boden, bekommen sie in der ersten Nacht Kälte wie bei kalter Luft
// (PlantResponse.cs). Alle übrigen Kulturen vertragen kühlen Boden, für sie nennt der Saatplan Tiefe und Keimgrenze nur
// zur Auskunft. Keimdauer, Ernteprognose und Saatmenge ändern sich nicht.

// Saattiefe in Zentimetern und Keimgrenze in °C einer Beetkultur. Source nennt den Beleg aus Belege.psv, Basis die
// Tabellenzeile oder die verwandte Kultur, deren Wert übernommen wurde.
public readonly record struct SeedDepth(string Crop,int Depth,int Germ,string Source,string Basis)  // ↳ Eine Zeile aus Keimung.psv.
{  // ↳ Beginn von SeedDepth
    public const int Deepest=12,Coldest=-2,Warmest=20;  // ↳ Grenzen für Tiefe und Keimgrenze, damit ein Tippfehler auffällt.
    static readonly Dictionary<string,SeedDepth> table=Load();  // ↳ Liest die Tabelle einmal beim ersten Zugriff.
    public static IReadOnlyCollection<string> Known=>table.Keys;  // ↳ Alle Beetkulturen mit Saattiefe.
    public static SeedDepth? Of(string crop)=>crop!=null&&table.TryGetValue(crop,out var found)?found:null;  // ↳ Bäume und unbekannte Schlüssel haben keine Saattiefe.
    public bool Chilling=>Valley.Atlas.Profiles[Crop].Climate=="warm";  // ↳ Wärmekeimer nehmen in kaltem Boden Schaden, kühle und milde Kulturen nicht.

    static Dictionary<string,SeedDepth> Load()  // ↳ Liest und prüft Flora/Keimung.psv.
    {  // ↳ Beginn von Load
        static void Check(bool ok,string row){if(!ok)throw new InvalidDataException("Fehler in den Keimwerten · "+row);}  // ↳ Nennt die fehlerhafte Zeile.
        using var stream=typeof(SeedDepth).Assembly.GetManifestResourceStream("Flora.Keimung.psv")!;  // ↳ Die Tabelle liegt wie die Mechanikwerte im Kern.
        using var reader=new StreamReader(stream);  // ↳ Liest die eingebettete Datei.
        var result=new Dictionary<string,SeedDepth>();  // ↳ Sammelt die Kulturen.
        foreach(var row in reader.ReadToEnd().Split('\n',StringSplitOptions.RemoveEmptyEntries).Skip(1)){  // ↳ Überspringt die Kopfzeile.
            var v=row.TrimEnd('\r').Split('|');  // ↳ Kultur, Tiefe, Keimgrenze, Beleg, Grundlage.
            int depth=0,germ=0;  // ↳ Werden nur bei gültiger Zeile gelesen.
            Check(v.Length==5&&Valley.Atlas.Profiles.ContainsKey(v[0])&&!Valley.TreeFruitKey(v[0])&&  // ↳ Nur Beetkulturen aus dem Pflanzenkatalog.
                int.TryParse(v[1],CultureInfo.InvariantCulture,out depth)&&depth is >=1 and <=Deepest&&  // ↳ Ganze Zentimeter.
                int.TryParse(v[2],NumberStyles.AllowLeadingSign,CultureInfo.InvariantCulture,out germ)&&germ is >=Coldest and <=Warmest&&  // ↳ Ganze Grad.
                Valley.Atlas.Sources.ContainsKey(v[3])&&v[4].Length>0,row);  // ↳ Jeder Wert hat einen Beleg und eine Grundlage.
            Check(result.TryAdd(v[0],new(v[0],depth,germ,v[3],v[4])),row);  // ↳ Jede Kultur genau einmal.
        }  // ↳ Ende der Zeilen.
        Check(Valley.Atlas.Profiles.Keys.Where(k=>!Valley.TreeFruitKey(k)).All(result.ContainsKey),"Beetkultur ohne Keimwerte");  // ↳ Keine Beetkultur ohne Saattiefe.
        return result;  // ↳ Die geprüfte Tabelle.
    }  // ↳ Ende von Load
}  // ↳ Ende von SeedDepth

// Bodenwärme eines Tages an einem Ort. Surface ist die Oberfläche um 14 Uhr aus dem Hofklima, Swing die halbe Tagesschwankung
// an der Oberfläche, Damping die Dämpfungstiefe der Bodenart in Zentimetern und Rise die Stunde des Sonnenaufgangs.
public readonly record struct SoilDay(float Surface,float Swing,float Damping,float Rise)  // ↳ Alles, was die Tageswelle im Boden braucht.
{  // ↳ Beginn von SoilDay
    public const int Peak=14;  // ↳ Die Oberfläche ist zur Bezugsstunde des Hofklimas am wärmsten.
    public float Mean=>Surface-Swing;  // ↳ Tagesmittel: Die Welle schwingt gleich weit über und unter dieses Mittel.
    public float Amplitude(int depth)=>Swing*MathF.Exp(-depth/Damping);  // ↳ Mit der Tiefe nimmt die Schwingung ab.
    public float Lag(int depth)=>3.82f*depth/Damping;  // ↳ Verspätung in Stunden: 24 h / 2π je Dämpfungstiefe.
    public float Coldest(int depth)=>Mean-Amplitude(depth);  // ↳ Kälteste Stunde in dieser Tiefe.

    public static SoilDay From(LocalClimate c,bool snow)  // ↳ Leitet die Welle aus dem Klima des Orts ab.
    {  // ↳ Beginn von From
        float swing=(.6f+.29f*c.SunHours)*(snow?.4f:1)*(c.Glass?.8f:1);  // ↳ Sonne heizt tagsüber und lässt nachts abkühlen, Schnee und Glas puffern.
        float damping=c.Ground switch{SoilKind.Sand=>11f,SoilKind.Humus=>9.5f,SoilKind.Ton=>7.5f,_=>8.5f};  // ↳ Sand leitet Wärme tiefer als schwerer Ton.
        return new(c.GroundTemperature,swing,damping,12-c.DayLength/2);  // ↳ Sonnenaufgang liegt eine halbe Tageslänge vor Mittag.
    }  // ↳ Ende von From

    // Temperatur in einer Tiefe zu einer Minute des Tages. Steigt vom Tiefstwert nach Sonnenaufgang bis 14 Uhr und fällt
    // danach bis zum nächsten Sonnenaufgang, beide Hälften als halbe Kosinuswelle, in der Tiefe um Lag verschoben.
    public float At(int depth,double minute)  // ↳ Wert der Tageswelle.
    {  // ↳ Beginn von At
        float low=Rise,high=Peak;  // ↳ Tiefst- und Höchstwert an der Oberfläche.
        float hour=(float)(minute/60)-Lag(depth);  // ↳ Rechnet auf die Oberfläche zurück.
        float h=((hour-low)%24+24)%24+low;  // ↳ Legt die Stunde in den Tag ab Sonnenaufgang.
        float wave=h<=high?-MathF.Cos(MathF.PI*(h-low)/(high-low)):MathF.Cos(MathF.PI*(h-high)/(low+24-high));  // ↳ −1 am Tiefstwert, +1 am Höchstwert.
        return Mean+Amplitude(depth)*wave;  // ↳ Tagesmittel plus gedämpfte Schwingung.
    }  // ↳ Ende von At

    internal static int Tenths(float t)=>(int)MathF.Round(t*10,MidpointRounding.AwayFromZero);  // ↳ Zehntelgrad für Anzeige und Spielstand.
    public static string Degrees(int tenths)=>(tenths/10m).ToString("0.0",CultureInfo.GetCultureInfo("de-DE"))+" °C";  // ↳ Etwa „4,6 °C“.
}  // ↳ Ende von SoilDay

// Eine Messung am Beet: Tag und Minute, Beet, Kultur und Tiefe, gemessener Wert, Tagesmittel und Oberfläche am Nachmittag
// in Zehntelgrad. Ein Eintrag bleibt unverändert, auch wenn das Beet später bepflanzt wird.
public sealed record SoilReading([property:JsonRequired] int Day,[property:JsonRequired] int Minute,[property:JsonRequired] int Site,  // ↳ Wann und wo gemessen wurde.
    [property:JsonRequired] string Crop,[property:JsonRequired] int Depth,[property:JsonRequired] int Value,  // ↳ Für welche Saat, in welcher Tiefe, mit welchem Wert.
    [property:JsonRequired] int Mean,[property:JsonRequired] int Surface)  // ↳ Tagesmittel und Oberfläche am Nachmittag desselben Tages.
{  // ↳ Beginn von SoilReading
    [JsonIgnore] public bool Morning=>Minute<SoilBook.MorningEnd;  // ↳ Nur bis 9 Uhr zählt die Messung als Morgenwert.
}  // ↳ Ende von SoilReading

public sealed class SoilBook  // ↳ Speicherteil der Messungen, fehlt bei Höfen ohne Messung.
{  // ↳ Beginn von SoilBook
    public const int Keep=24,MorningEnd=9*60,Limit=600;  // ↳ Rückschau, Ende des Morgens und Grenze für Zehntelgrad.
    public List<SoilReading> Log=[];  // ↳ Älteste zuerst.
    internal bool Valid(int day,int next)  // ↳ Prüft den Speicherteil beim Laden und Speichern.
    {  // ↳ Beginn von Valid
        if(Log==null||Log.Count is <1 or >Keep)return false;  // ↳ Ein leeres Buch wird nicht gespeichert.
        (int Day,int Minute) previous=(0,0);  // ↳ Messungen folgen in der Zeit aufeinander.
        foreach(var r in Log){  // ↳ Prüft jeden Eintrag.
            if(r==null||r.Day<1||r.Day>day||r.Minute is <0 or >=1440||r.Site<=0||r.Site>=next||  // ↳ Tag, Uhrzeit und Beet müssen möglich sein.
               SeedDepth.Of(r.Crop) is not {} d||d.Depth!=r.Depth||  // ↳ Die Tiefe gehört zur Kultur.
               Math.Abs(r.Value)>Limit||Math.Abs(r.Mean)>Limit||Math.Abs(r.Surface)>Limit||  // ↳ Keine unmöglichen Temperaturen.
               (r.Day,r.Minute).CompareTo(previous)<0)return false;  // ↳ Aufsteigende Reihenfolge.
            previous=(r.Day,r.Minute);  // ↳ Merkt die Zeit für den nächsten Eintrag.
        }  // ↳ Ende der Einträge.
        return true;  // ↳ Der Speicherteil ist stimmig.
    }  // ↳ Ende von Valid
}  // ↳ Ende von SoilBook

public enum SoilVerdict {Unmeasured,Elsewhere,Stale,Late,Cold,Tight,Warm,Sheltered,Hardy}  // ↳ Was der Saatplan aus der letzten Messung schließt.

// Anzeige im Saatplan: Kultur, Tiefe, Keimgrenze, die zugehörige Messung und drei fertige Zeilen. Headline nennt Tiefe und
// Messung, Facts trennt den Messwert vom Tagesmittel und der Oberfläche am Nachmittag, Advice ist die Warnung oder der
// nächste Schritt. Cold heißt, die Saat bekäme bei Aussaat heute in der ersten Nacht Kälte (gemessen unter der Keimgrenze
// oder morgens knapp darüber, während der Tiefstwert darunter lag).
public sealed record SowingSoil(string Crop,int Depth,int Germ,SoilReading? Reading,SoilVerdict Verdict,string Headline,string Facts,string Advice)  // ↳ Alles für drei Zeilen im Saatplan.
{  // ↳ Beginn von SowingSoil
    public bool Cold=>Verdict is SoilVerdict.Cold or SoilVerdict.Tight;  // ↳ Warnstufe des Saatplans.
}  // ↳ Ende von SowingSoil

public sealed partial class Valley  // ↳ Ergänzt das Tal um die Bodenwärme.
{  // ↳ Beginn von Valley
    public SoilDay SoilToday(Site site)=>SoilDay.From(ClimateAt(site),F.Weather=="snow");  // ↳ Dieselbe Klimarechnung wie Pflanzen und Wetterketten.
    public SoilBook? SoilLog=>S.Soil;  // ↳ Messungen für Proben und Anzeigen.

    // Kälte in der ersten Nacht: Liegt der kälteste Wert des Aussaattags in der Saattiefe unter der Keimgrenze eines
    // Wärmekeimers, bekommt die Saat in der Nacht nach der Aussaat Kälte. Der Tiefstwert des Tages steht für die kommende
    // Nacht. Spätere Nächte, kühle und milde Kulturen, Bäume und Neuaustrieb nach einem Schnitt sind nicht betroffen, auch
    // wenn die Keimung wegen Trockenheit noch wartet.
    internal bool SeedCold(Tile t,PlantHistory? history,LocalClimate sky)=>t.Round==0&&t.Age==0&&history?.Started==F.Day&&  // ↳ Nur die Nacht nach der Aussaat.
        SeedDepth.Of(t.Crop) is {Chilling:true} d&&SoilDay.Tenths(SoilDay.From(sky,F.Weather=="snow").Coldest(d.Depth))<d.Germ*10;  // ↳ Vergleicht in Zehntelgrad wie der Saatplan, damit Warnung und Wirkung übereinstimmen.

    // Messung abschließen: Das Beet muss noch frei sein. Der Wert gilt für die Minute nach der Arbeit und die Tiefe der Kultur.
    Result FinishSoilProbe(TaskOrder j)  // ↳ Wird am Ende des Arbeitsgangs aufgerufen.
    {  // ↳ Beginn von FinishSoilProbe
        if(By(j.Id) is not {} b||!ValidSoilProbe(j,b))return No("Das Beet ist nicht mehr frei. Keine Messung.");  // ↳ Keine Messung an einem inzwischen bepflanzten Beet.
        var day=SoilToday(b);var depth=SeedDepth.Of(j.K)!.Value;  // ↳ Klima des Beets und Tiefe der Kultur.
        int minute=Math.Clamp((int)F.Minutes,0,1439);  // ↳ Uhrzeit der Messung.
        var reading=new SoilReading(F.Day,minute,b.Id,j.K,depth.Depth,SoilDay.Tenths(day.At(depth.Depth,minute)),  // ↳ Der Wert zur Minute der Messung.
            SoilDay.Tenths(day.Mean),SoilDay.Tenths(day.Surface));  // ↳ Tagesmittel und Oberfläche desselben Tages.
        var book=S.Soil??=new();book.Log.Add(reading);  // ↳ Legt das Buch bei der ersten Messung an.
        if(book.Log.Count>SoilBook.Keep)book.Log.RemoveAt(0);  // ↳ Hält nur die letzten Messungen.
        Revision++;  // ↳ Saatplan und Fenster lesen den neuen Wert.
        return Yes($"{Content.Goods[j.K].Name} · {depth.Depth} cm tief · {Clock(minute)} Uhr · {SoilDay.Degrees(reading.Value)} · Keimgrenze {depth.Germ} °C");  // ↳ Meldet Kultur, Tiefe, Uhrzeit, Wert und Grenze.
    }  // ↳ Ende von FinishSoilProbe

    // Ein gültiger Messauftrag: eigenes, freies Freilandbeet, Kultur mit Saattiefe, genau dieser Auftrag.
    internal bool ValidSoilProbe(TaskOrder j,Site b)=>b is {Owner:0,Kind:"bed"}&&F.Find(b.Id) is {Crop:""}&&  // ↳ Nur auf freien eigenen Beeten im Freiland.
        SeedDepth.Of(j.K) is {Chilling:true} d&&j==new TaskOrder("soil_probe",b.Door,b.Id,j.K,d.Depth);  // ↳ Tiefe und Ziel gehören zu einem Wärmekeimer und zum Beet.

    // Vorabprüfung für den Handgriff, ohne Auftrag anzulegen.
    Result SoilProbeBlock(Cell p)  // ↳ Wird von CanTend aufgerufen.
    {  // ↳ Beginn von SoilProbeBlock
        if(At(p) is not {Owner:0,Grows:true} site||F.Find(site.Id) is not {} bed)return No("Wähle ein eigenes Beet.");  // ↳ Nur eigene Beete.
        if(site.Kind=="glass")return No("Im Gewächshaus keimt die Saat geschützt. Gemessen wird im Freiland.");  // ↳ Die Gewächshausaussaat beginnt mit einem Wachstumstag Vorsprung.
        if(bed.Crop!="")return No("Gemessen wird vor der Aussaat. Das Beet ist schon bepflanzt.");  // ↳ Die Saattiefe zählt nur vor der Saat.
        if(Map.Find(Player.Next??Player.At,site.Door)==null)return No("Kein Zugang zum Beet.");  // ↳ Die Figur muss hinkommen.
        return Yes("Temperatur in Saattiefe messen.");  // ↳ Die Messung ist möglich.
    }  // ↳ Ende von SoilProbeBlock

    // Letzte Messung an einem Beet, gleich in welcher Tiefe.
    public SoilReading? LastSoil(int site)=>S.Soil?.Log.LastOrDefault(r=>r.Site==site);  // ↳ Neueste Messung zuerst gefunden.

    // Kultur einer Messung am freien Beet: die gewählte Saat, sonst die des Saatplans für genau dieses Beet. Gemessen wird nur
    // für Wärmekeimer, andere Kulturen vertragen kühlen Boden.
    SeedDepth? SoilProbeCrop(int site,string seed)=>  // ↳ Ohne Wärmekeimer kein Handgriff.
        (SeedDepth.Of(seed)??(Diary.Sowing is {} plan&&plan.Site==site?SeedDepth.Of(plan.Crop):null)) is {Chilling:true} d?d:null;  // ↳ Die gewählte Saat hat Vorrang vor dem Saatplan.

    // Vorschau im Weltmenü: Kultur, Tiefe, Keimgrenze und die heutige Messung am Beet in derselben Tiefe.
    string SoilProbeEffect(int site,SeedDepth d)=>$"{Content.Goods[d.Crop].Name} · {d.Depth} cm tief · Keimgrenze {d.Germ} °C"+  // ↳ Was gemessen wird.
        (LastSoil(site) is {} r&&r.Day==F.Day&&r.Depth==d.Depth?$" · zuletzt {Clock(r.Minute)} Uhr {SoilDay.Degrees(r.Value)}":"");  // ↳ Ein heutiger Wert bleibt sichtbar.

    // Was der Saatplan zur Bodenwärme zeigt. Null nur für Pläne ohne Saattiefe. Eine Messung unter der Keimgrenze warnt zu
    // jeder Uhrzeit, denn morgens ist es nie wärmer. Eine Freigabe gibt es nur für einen Morgenwert.
    public SowingSoil? SowingSoil(SeedDraft plan)  // ↳ Liest die letzte Messung am Beet des Plans.
    {  // ↳ Beginn von SowingSoil
        if(SeedDepth.Of(plan.Crop) is not {} d)return null;  // ↳ Ohne Saattiefe keine Aussage.
        string name=Content.Goods[plan.Crop].Name;  // ↳ Anzeigename der Kultur.
        string head=$"{d.Depth} cm tief · keimt ab {d.Germ} °C";  // ↳ Grundzeile ohne heutige Messung.
        const string morning="Morgens vor 9 Uhr am Beet messen.";  // ↳ Der nächste Schritt ohne gültigen Wert.
        SowingSoil Make(SoilReading? r,SoilVerdict v,string line,string facts,string advice)=>new(plan.Crop,d.Depth,d.Germ,r,v,line,facts,advice);  // ↳ Baut die Anzeige.
        if(!d.Chilling)return Make(null,SoilVerdict.Hardy,head,$"{name} verträgt kühlen Boden.","Keine Messung nötig.");  // ↳ Nur Wärmekeimer nehmen Schaden. Kurz wie die Meldung beim Messen, damit auch lange Namen wie Rainfarn-Phacelia in die Zeile passen.
        if(By(plan.Site) is {Kind:"glass"})return Make(null,SoilVerdict.Sheltered,head,"Im Gewächshaus keimt die Saat geschützt.","Keine Messung nötig.");  // ↳ Glas schützt die Keimung.
        var r=LastSoil(plan.Site);  // ↳ Letzte Messung an diesem Beet.
        if(r==null)return Make(null,SoilVerdict.Unmeasured,head,"Noch nicht gemessen.",morning);  // ↳ Lädt zur Messung ein.
        if(r.Depth!=d.Depth)return Make(r,SoilVerdict.Elsewhere,head,$"In {r.Depth} cm gemessen, die Saat liegt {d.Depth} cm tief.",morning);  // ↳ Andere Tiefe, andere Wärme.
        if(r.Day<F.Day)return Make(r,SoilVerdict.Stale,head,$"Zuletzt an Tag {r.Day} gemessen.",morning);  // ↳ Der Boden ändert sich jeden Tag.
        string line=$"{d.Depth} cm tief · {Clock(r.Minute)} Uhr · {SoilDay.Degrees(r.Value)}";  // ↳ Uhrzeit und Wert der Messung.
        string facts=$"Tagesmittel {SoilDay.Degrees(r.Mean)} · Oberfläche 14 Uhr {SoilDay.Degrees(r.Surface)}";  // ↳ Trennt den Messzeitpunkt vom Mittel und der warmen Oberfläche.
        if(r.Value<d.Germ*10)return Make(r,SoilVerdict.Cold,line,facts,$"Unter {d.Germ} °C: Die Saat bekäme Kälte.");  // ↳ Gemessen unter der Keimgrenze.
        if(!r.Morning)return Make(r,SoilVerdict.Late,line,facts,"Kein Morgenwert, morgens ist es kälter.");  // ↳ Ein späterer Wert taugt nicht für die Freigabe.
        bool tight=By(plan.Site) is {} b&&SoilDay.Tenths(SoilToday(b).Coldest(d.Depth))<d.Germ*10;  // ↳ Vor der Messung kann es kälter gewesen sein.
        return tight?Make(r,SoilVerdict.Tight,line,facts,$"Vorher unter {d.Germ} °C: Die Saat bekäme Kälte.")  // ↳ Der Tiefstwert lag unter der Grenze.
            :Make(r,SoilVerdict.Warm,line,facts,$"Über {d.Germ} °C: Die Saat keimt ohne Kälte.");  // ↳ Warm genug für die Keimung.
    }  // ↳ Ende von SowingSoil
}  // ↳ Ende von Valley
