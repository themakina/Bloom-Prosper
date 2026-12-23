using System.Globalization;  // ↳ Liest Zahlen aus den Daten unabhängig von der Sprache des Rechners.
using System.Text.Json;  // ↳ Liest die Antwort von Eurostat.
using Bloom;  // ↳ Nutzt Ergebnisse und Hofpost des Kerns.
using static Bloom.Result;  // ↳ Kurzform für Zusage und Ablehnung.
namespace Tal;  // ↳ Ordnet das Weltmarkt-Modul dem Tal zu.

// BP-066.12 · Weltmarkt-Modul. Wahlweise holt der Client öffentliche Verbraucherpreise für Deutschland von Eurostat
// (Datensatz prc_hicp_minr, jährliche Veränderungsrate, Klassifikation ECOICOP 2 seit 2026). Der Kern erhält davon nur
// eine geprüfte Lesung: Monat, Quelle, die Teuerung aller Waren und die Teuerung von Gemüse, Obst, Milch und Eiern
// sowie Fisch, jeweils in Promille. Steigen die Preise einer Gruppe in der echten Welt schneller als alles andere,
// wird sie im Tal etwas gefragter, sonst etwas weniger: Die Grundstimmung ist der halbe Abstand zur allgemeinen
// Teuerung, höchstens 5 % nach oben oder unten. Die Börse lässt die Kurse dieser Waren nachts zu ihrer Grundstimmung
// statt zur Mitte zurückkehren. Alles andere bleibt: das Band 0,82 bis 1,18, Schwung, Rauschen und Marktmeldungen.
// Der Schalter gilt je Hof und steht im Spielstand. Ohne Schalter, ohne Daten oder ohne Börse rechnet die Nacht genau
// wie bisher. Die Lesung steht mit im Spielstand, ein Hof rechnet nach dem Laden also gleich weiter, auch ohne Internet.
// Der Abruf selbst (Tal/WorldFeed.cs) sendet keine Spielerdaten, er fragt nur feste öffentliche Zahlen ab.

// Eine geprüfte Lesung: Quelle, Monat („2026-11“), Teuerung aller Waren und je Gruppe in Promille zum Vorjahresmonat.
public sealed record WorldReading(string Source,string Period,int Total,Dictionary<string,int> Rates)  // ↳ Unveränderliche Lesung für Spielstand und Fenster.
{  // ↳ Beginn von WorldReading
    public const int Largest=500,Reach=50,LongestSource=80;  // ↳ Höchstens ±50 % Teuerung, höchstens ±5 % Grundstimmung, kurze Quelle.
    public const string Eurostat="Eurostat · Verbraucherpreise Deutschland";  // ↳ Quellenangabe für Fenster und Hofpost.
    public const string TotalCode="TOTAL";  // ↳ Alle Waren und Dienstleistungen.
    // Gruppen des Tals mit ihrer Kennung in ECOICOP 2 und ihrem Namen im Spiel, in fester Reihenfolge.
    public static readonly (string Key,string Code,string Name)[] Groups=[("gemuese","CP0117","Gemüse"),("obst","CP0116","Obst"),("milch","CP0114","Milch und Eier"),("fisch","CP0113","Fisch")];  // ↳ Gemüse umfasst nach Eurostat auch Kartoffeln und Hülsenfrüchte.
    // Prüft Quelle, Monat und Grenzen. Fremde Gruppen und Steuerzeichen werden abgelehnt. Öffentlich, weil auch der
    // Client seinen Zwischenspeicher vor der Anzeige so prüft.
    public bool Valid()=>Source is {Length:>0 and <=LongestSource}&&!Source.Any(char.IsControl)&&Month(Period)!=null&&  // ↳ Quelle und Monat.
        Math.Abs(Total)<=Largest&&Rates is {Count:>0}&&Rates.Count<=Groups.Length&&  // ↳ Teuerung und mindestens eine Gruppe.
        Rates.All(r=>Array.Exists(Groups,g=>g.Key==r.Key)&&Math.Abs(r.Value)<=Largest);  // ↳ Nur bekannte Gruppen in den Grenzen.
    // Grundstimmung einer Gruppe in Promille: der halbe Abstand zur allgemeinen Teuerung, begrenzt auf ±50.
    public int Mood(string group)=>Rates.TryGetValue(group,out int rate)?Math.Clamp((rate-Total)/2,-Reach,Reach):0;  // ↳ Ganzzahlig, rundet zur Null.
    // Monat in Worten, etwa „November 2026“, oder null bei falscher Form.
    public static string? Month(string? period){  // ↳ Erwartet „JJJJ-MM“.
        if(period is not {Length:7}||period[4]!='-'||!int.TryParse(period[..4],NumberStyles.None,CultureInfo.InvariantCulture,out int year)||  // ↳ Jahr in Ziffern.
            !int.TryParse(period[5..],NumberStyles.None,CultureInfo.InvariantCulture,out int month)||year is <1997 or >2199||month is <1 or >12)return null;  // ↳ Monat 1 bis 12 seit Beginn der Reihe.
        return CultureInfo.GetCultureInfo("de-DE").DateTimeFormat.GetMonthName(month)+" "+year;  // ↳ Deutscher Monatsname.
    }  // ↳ Ende von Month
    // Gleicher Inhalt, unabhängig von der Reihenfolge der Gruppen. Der Client vergleicht damit Zwischenspeicher und Spielstand.
    public bool Same(WorldReading o)=>Source==o.Source&&Period==o.Period&&Total==o.Total&&Rates.Count==o.Rates.Count&&Rates.All(r=>o.Rates.TryGetValue(r.Key,out int v)&&v==r.Value);  // ↳ Für den Abgleich mit dem Zwischenspeicher.
    // Eigene Kopie in fester Gruppenfolge, damit gleiche Lesungen gleiche Spielstände schreiben.
    internal WorldReading Copy()=>new(Source,Period,Total,Groups.Where(g=>Rates.ContainsKey(g.Key)).ToDictionary(g=>g.Key,g=>Rates[g.Key]));  // ↳ Trennt die Lesung vom Zwischenspeicher des Clients.

    // Liest eine Antwort im Format JSON-stat 2.0 (Eurostat, Statistik-API 1.0). Erwartet die Dimensionen freq, unit,
    // coicop18, geo und time, wobei unit RCH_A, geo DE und freq M gewählt werden. Gewählt wird der jüngste Monat, für den
    // die Teuerung aller Waren und jeder gelieferten Gruppe vorliegt; eine Schnellschätzung nur für alle Waren zählt
    // also erst, wenn die Gruppen nachziehen. Fremde Felder werden übergangen, fehlende Werte zählen als fehlend.
    public static WorldReading? FromJsonStat(string json,out string error){  // ↳ Liefert null mit Grund bei jeder Abweichung.
        error="";  // ↳ Ohne Fehler leer.
        if(json is not {Length:>0 and <=8_000_000}){error="Leere oder zu große Antwort.";return null;}  // ↳ Grenze gegen übergroße Antworten.
        try{  // ↳ Fehlerhafte Daten führen zu einer Ablehnung, nicht zum Absturz.
            using var doc=JsonDocument.Parse(json,new JsonDocumentOptions{MaxDepth=16});  // ↳ Flache Struktur genügt.
            var root=doc.RootElement;  // ↳ Oberste Ebene.
            if(root.ValueKind!=JsonValueKind.Object||!root.TryGetProperty("id",out var ids)||!root.TryGetProperty("size",out var sizes)||  // ↳ Pflichtfelder.
                !root.TryGetProperty("dimension",out var dims)||!root.TryGetProperty("value",out var values)||ids.ValueKind!=JsonValueKind.Array||sizes.ValueKind!=JsonValueKind.Array){error="Kein Datensatz im Format JSON-stat.";return null;}  // ↳ Form prüfen.
            var names=ids.EnumerateArray().Select(x=>x.GetString()??"").ToArray();var size=sizes.EnumerateArray().Select(x=>x.GetInt32()).ToArray();  // ↳ Dimensionen und Größen.
            if(names.Length!=size.Length||names.Length is <2 or >8||size.Any(s=>s is <1 or >5000)){error="Unerwartete Dimensionen.";return null;}  // ↳ Begrenzte Form.
            int coicop=Array.FindIndex(names,n=>n is "coicop18" or "coicop"),time=Array.IndexOf(names,"time");  // ↳ Warengruppe und Monat.
            if(coicop<0||time<0){error="Warengruppe oder Monat fehlt.";return null;}  // ↳ Beide sind nötig.
            var index=new Dictionary<string,int>[names.Length];  // ↳ Kennung zu Position je Dimension.
            for(int d=0;d<names.Length;d++){  // ↳ Jede Dimension.
                if(!dims.TryGetProperty(names[d],out var dim)||!dim.TryGetProperty("category",out var cat)||!cat.TryGetProperty("index",out var at)){error="Dimension ohne Kennungen: "+names[d];return null;}  // ↳ Kategorie fehlt.
                index[d]=at.ValueKind==JsonValueKind.Array?at.EnumerateArray().Select((x,i)=>(x.GetString()??"",i)).ToDictionary(x=>x.Item1,x=>x.i):  // ↳ Liste der Kennungen.
                    at.EnumerateObject().ToDictionary(p=>p.Name,p=>p.Value.GetInt32());  // ↳ Kennung mit Position.
                if(index[d].Count!=size[d]||index[d].Values.Any(i=>i<0||i>=size[d])){error="Kennungen passen nicht zur Größe: "+names[d];return null;}  // ↳ Stimmige Positionen.
            }  // ↳ Ende der Dimensionen
            var fixedAt=new int[names.Length];  // ↳ Feste Position der übrigen Dimensionen.
            for(int d=0;d<names.Length;d++){  // ↳ Frequenz, Einheit und Land.
                if(d==coicop||d==time)continue;  // ↳ Diese beiden laufen.
                string want=names[d] switch{"unit"=>"RCH_A","geo"=>"DE","freq"=>"M",_=>""};  // ↳ Jährliche Rate, Deutschland, monatlich.
                if(want!=""&&index[d].TryGetValue(want,out int pos))fixedAt[d]=pos;  // ↳ Gesuchte Kennung.
                else if(want==""&&size[d]==1)fixedAt[d]=0;  // ↳ Unbekannte Dimension mit nur einem Wert.
                else{error=$"{names[d]} ohne {(want==""?"eindeutigen Wert":want)}.";return null;}  // ↳ Falsche Einheit, falsches Land oder mehrdeutig.
            }  // ↳ Ende der festen Dimensionen
            var stride=new long[names.Length];long total=1;  // ↳ Schrittweite je Dimension in der flachen Liste.
            for(int d=names.Length-1;d>=0;d--){stride[d]=total;total*=size[d];}  // ↳ Letzte Dimension läuft am schnellsten.
            if(total>2_000_000){error="Zu viele Werte.";return null;}  // ↳ Begrenzte Rechenzeit.
            double? Value(long flat){  // ↳ Wert an einer flachen Position oder null.
                if(values.ValueKind==JsonValueKind.Array)return flat<values.GetArrayLength()&&values[(int)flat] is {ValueKind:JsonValueKind.Number} n?n.GetDouble():null;  // ↳ Dichte Liste mit Lücken als null.
                return values.ValueKind==JsonValueKind.Object&&values.TryGetProperty(flat.ToString(CultureInfo.InvariantCulture),out var v)&&v.ValueKind==JsonValueKind.Number?v.GetDouble():null;  // ↳ Dünne Liste mit Schlüsseln.
            }  // ↳ Ende von Value
            var months=index[time].Select(x=>(Code:Normal(x.Key),Pos:x.Value)).Where(x=>x.Code!=null).OrderBy(x=>x.Code,StringComparer.Ordinal).ToArray();  // ↳ Monate aufsteigend.
            double? At(string code,int monthPos){  // ↳ Rate einer Kennung in einem Monat.
                if(!index[coicop].TryGetValue(code,out int c))return null;  // ↳ Kennung nicht geliefert.
                long flat=0;for(int d=0;d<names.Length;d++)flat+=stride[d]*(d==coicop?c:d==time?monthPos:fixedAt[d]);  // ↳ Flache Position.
                return Value(flat);  // ↳ Wert oder Lücke.
            }  // ↳ Ende von At
            var offered=Groups.Where(g=>months.Any(m=>At(g.Code,m.Pos)!=null)).ToArray();  // ↳ Gruppen mit mindestens einem Wert.
            if(offered.Length==0){error="Keine Warengruppe des Tals in den Daten.";return null;}  // ↳ Nichts zu übernehmen.
            for(int k=months.Length-1;k>=0;k--){  // ↳ Jüngster Monat zuerst.
                var m=months[k];  // ↳ Monat mit Position.
                if(At(TotalCode,m.Pos) is not {} all||offered.Any(g=>At(g.Code,m.Pos)==null))continue;  // ↳ Monat noch unvollständig.
                var reading=new WorldReading(Eurostat,m.Code!,Promille(all),offered.ToDictionary(g=>g.Key,g=>Promille(At(g.Code,m.Pos)!.Value)));  // ↳ Rate in Promille.
                if(!reading.Valid()){error="Werte außerhalb der Grenzen.";return null;}  // ↳ Höchstens ±50 %.
                return reading;  // ↳ Jüngster vollständiger Monat.
            }  // ↳ Ende der Monate
            error="Kein Monat mit allen Werten.";return null;  // ↳ Nur Lücken.
        }catch(Exception e) when(e is JsonException or InvalidOperationException or FormatException or KeyNotFoundException or ArgumentException or OverflowException){  // ↳ Jede Formabweichung.
            error="Daten nicht lesbar: "+e.GetType().Name;return null;  // ↳ Grund ohne Inhalt der Antwort.
        }  // ↳ Ende der Fehlerbehandlung
    }  // ↳ Ende von FromJsonStat
    // Prozent mit einer Nachkommastelle wird zu ganzen Promille, Hälften weg von der Null.
    static int Promille(double percent)=>double.IsFinite(percent)&&Math.Abs(percent)<=100?(int)Math.Round(percent*10,MidpointRounding.AwayFromZero):int.MaxValue;  // ↳ Unsinnige Werte fallen in der Prüfung durch.
    // Monatskennung „2026-11“ oder „2026M11“ in die Form „2026-11“.
    static string? Normal(string code)=>code is {Length:7}&&(code[4]=='-'||code[4]=='M')&&Month(code[..4]+"-"+code[5..]) is not null?code[..4]+"-"+code[5..]:null;  // ↳ Andere Formen werden übergangen.
}  // ↳ Ende von WorldReading

public sealed partial class Valley  // ↳ Ergänzt die Börse um den Weltmarkt.
{  // ↳ Beginn von Valley
    // Gruppe einer Ware im Weltmarkt oder null. Eingekochtes folgt seiner Zutat wie an der Börse. Neue Waren aus Milch
    // oder Honig brauchen hier einen Eintrag, sonst bleiben sie ohne Grundstimmung.
    public static string? WorldGroup(string key)=>Outskirts.WorldGroup(key) is {} wild?wild:  // ↳ Funde aus dem Umland nach ihrer Art (BP-093.01): Fisch, Obst oder Gemüse samt Pilzen.
        Fishery.IsFish(key)||Smokery.IsGood(key)?"fisch":key is "egg" or "milch" or "kaese" or "joghurt" or Pasture.CowMilk?"milch":  // ↳ Teichfisch und Räucherfisch (BP-047.13) unter Fisch, Hühnerei sowie Ziegen- und Kuhmilch, Frischkäse und Joghurt wie bei Eurostat unter Milch, Käse und Eier.
        TreeFruitKey(key)||key=="berry"?"obst":CutFlower(key)?null:Content.Crop(key)?"gemuese":null;  // ↳ Baumobst und Erdbeeren, Schnittblumen ohne, übrige Beetkulturen als Gemüse.
    public static bool WorldFree(string key)=>CutFlower(key)||Apiary.IsGood(key)||Pasture.Durable(key);  // ↳ Bewusst ohne Weltmarkt: Schnittblumen, Honig, Wachs und Kerzen (Eurostat-Gruppe Zucker und Süßwaren wird nicht gelesen) sowie Wolle und Garn.
    public bool WorldOn=>S.Tape is {WorldOn:true};  // ↳ Weltmarkt-Modul für diesen Hof an.
    public WorldReading? WorldPrices=>S.Tape is {WorldOn:true} t?t.World:null;  // ↳ Übernommene Lesung oder null.
    // Grundstimmung einer Ware in Promille. Ohne laufende Börse, ohne Schalter oder ohne Daten null.
    public int WorldMood(string key)=>S.Tape is {Paused:false,WorldOn:true,World:{} w}&&Content.Goods.TryGetValue(key,out var good)&&  // ↳ Nur mit Daten.
        WorldGroup(Content.Recipe(key)?good.Input:key) is {} group?w.Mood(group):0;  // ↳ Eingekochtes nach seiner Zutat.
    // Schalter je Hof. Ausschalten verwirft die Lesung, ab der nächsten Nacht kehren die Kurse wieder zur Mitte zurück.
    public Result SetWorldMarket(bool on){  // ↳ Für Fenster und Proben.
        if(S.Tape is not {} t)return No("Das Weltmarkt-Modul braucht die Börse im Tal. Zuerst die Börse einschalten.");  // ↳ Ältere Höfe schalten die Börse erst im Fenster ein.
        if(t.WorldOn==on)return No(on?"Das Weltmarkt-Modul ist schon an.":"Das Weltmarkt-Modul ist schon aus.");  // ↳ Keine doppelte Umstellung.
        t.WorldOn=on;if(!on){t.World=null;t.WorldSince=0;}  // ↳ Aus heißt: keine Daten mehr im Spielstand.
        Revision++;  // ↳ Kennzeichnet die Änderung für Spielstand und Fenster.
        return Yes(on?"Weltmarkt-Modul eingeschaltet. Mit den ersten Daten wirkt es ab der nächsten Nacht.":"Weltmarkt-Modul ausgeschaltet. Ab der nächsten Nacht kehren die Kurse wieder zur Mitte zurück.");  // ↳ Nennt den Zeitpunkt der Wirkung.
    }  // ↳ Ende von SetWorldMarket
    // Übernimmt eine Lesung. Sie wirkt ab der nächsten Nacht, die Nachfrage von heute bleibt. Ein neuer Monat erscheint in der Hofpost.
    public Result LinkWorld(WorldReading reading){  // ↳ Für den Abruf des Clients und für Proben.
        if(S.Tape is not {WorldOn:true} t)return No("Das Weltmarkt-Modul ist für diesen Hof aus.");  // ↳ Nur mit Schalter.
        if(reading==null||!reading.Valid())return No("Die Weltmarktdaten sind unvollständig oder außerhalb der Grenzen.");  // ↳ Nur geprüfte Lesungen.
        if(t.World is {} old&&old.Same(reading))return No("Diese Weltmarktdaten gelten bereits.");  // ↳ Nichts zu tun.
        bool month=t.World?.Period!=reading.Period;  // ↳ Neuer Monat oder erste Lesung.
        t.World=reading.Copy();t.WorldSince=F.Day;Revision++;  // ↳ Eigene Kopie mit Tag der Übernahme.
        if(month)AddNotice(WorldNotice(t.World),BulletinKind.Market);  // ↳ Neuer Monat als Nachricht im Posteingang, wie die Meldungen der Börse.
        return Yes($"Weltmarkt {WorldReading.Month(reading.Period)} übernommen. Er wirkt ab der nächsten Nacht.");  // ↳ Zeitpunkt der Wirkung.
    }  // ↳ Ende von LinkWorld
    // Hofpost zu einem neuen Monat: Teuerung je Gruppe und allgemein.
    internal static string WorldNotice(WorldReading w)=>$"Weltmarkt · {WorldReading.Month(w.Period)}: "+  // ↳ Monat der Daten.
        string.Join(", ",WorldReading.Groups.Where(g=>w.Rates.ContainsKey(g.Key)).Select(g=>$"{g.Name} {Percent(w.Rates[g.Key])}"))+$" zum Vorjahr, alle Waren {Percent(w.Total)}.";  // ↳ Gruppen und Gesamtteuerung.
    // Für das Modell der Börse: Grundstimmung je Gruppe in einer kurzen Zeile.
    internal string WorldFacts()=>WorldPrices is {} w?" · Weltmarkt "+string.Join(", ",WorldReading.Groups.Where(g=>w.Rates.ContainsKey(g.Key)).Select(g=>$"{g.Name} {Percent(w.Mood(g.Key))}")):"";  // ↳ Leer ohne Daten.
}  // ↳ Ende von Valley
