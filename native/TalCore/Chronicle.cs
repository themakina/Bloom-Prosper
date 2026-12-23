using System.Globalization;  // ↳ Importiert System.Globalization
using System.Text.Json.Serialization;  // ↳ Importiert System.Text.Json.Serialization
using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// A distinction is entered once, stamped by the simulation and tied to the measured
// value that justified it. Nothing here pays money, creates a duty or blocks an action.
public sealed record Honour(string Id,int Day,decimal Proof);  // ↳ Definiert den Datensatz Honour
// One completed farm year, summed while every daily report of that year still exists.
public sealed record YearPage(int Year,int Harvest,int Sold,decimal Income,decimal Cost,int Prime,string Crop,int CropUnits,decimal BestDay)  // ↳ Definiert den Datensatz YearPage
{  // ↳ Beginn von YearPage
    [JsonIgnore] public decimal Result=>Income-Cost;  // ↳ Result liefert Income-Cost
}  // ↳ Ende von YearPage
public sealed record Mark(decimal Value,int Day);  // ↳ Definiert den Datensatz Mark

// Purchase history of one household. Trust grows with each day of purchase, faster with
// Premium goods, and falls with cancelled handovers. A long pause rests the status
// without deleting the history. The next purchase restores it.
public sealed record Patron(int Since,int Last,int Days,int Units,int Prime,int PrimeDays,int PrimeLast,decimal Paid,int Letdowns)  // ↳ Definiert den Datensatz Patron
{  // ↳ Beginn von Patron
    public const int Known=5,Regular=14,Loyal=32,Pause=10,Away=28,Step=2;  // ↳ Legt Known, Regular, Loyal, Pause, Away, Step vom Typ int an
    public static readonly int[] Steps=[Known,Regular,Loyal];  // ↳ Initialisiert Steps mit [Known,Regular,Loyal]
    public static readonly string[] Names=["Laufkundschaft","Bekannt","Stammkunde","Treuer Stammkunde"];  // ↳ Initialisiert Names mit ["Laufkundschaft","Bekannt","Stammkunde"…
    [JsonIgnore] public int Score=>Math.Max(0,Days+PrimeDays-2*Letdowns);  // ↳ Score liefert den größeren Wert aus (0,Days+PrimeDays-2*Letdowns)
    [JsonIgnore] public int Earned=>Score>=Loyal?3:Score>=Regular?2:Score>=Known?1:0;  // ↳ Earned liefert je nach Score>=Loyal entweder 3 oder Score>=Regular?2:…
    public int Rested(int day)=>day-Last>Away?2:day-Last>Pause?1:0;  // ↳ Rested liefert je nach day-Last>Away entweder 2 oder day-Last>Pause?1:…
    public int Tier(int day)=>Math.Max(0,Earned-Rested(day));  // ↳ Tier liefert den größeren Wert aus (0,Earned-Rested(day))
    internal Patron Served(int day,int units,int prime,decimal paid)=>this with{  // ↳ Served liefert eine Kopie von this mit angepassten Werten
        Last=day,Days=Days+(Last==day?0:1),Units=Units+units,Prime=Prime+prime,  // ↳ Setzt Last auf day
        PrimeDays=PrimeDays+(prime>0&&PrimeLast!=day?1:0),PrimeLast=prime>0?day:PrimeLast,Paid=Paid+paid};  // ↳ Setzt PrimeDays auf PrimeDays+(prime>0&&PrimeLast!=day?1:0)
    internal bool Valid(int day,int visits)=>Since>=1&&Since<=Last&&Last<=day&&Days>=1&&Days<=Last-Since+1&&Days<=visits&&  // ↳ Valid liefert Since>=1&&Since<=Last&&Last<=day&&Days>…
        Units>=Days&&Prime>=0&&Prime<=Units&&PrimeDays>=0&&PrimeDays<=Math.Min(Days,Prime)&&  // ↳ Verknüpft die Teilausdrücke mit >=
        (PrimeLast==0?PrimeDays==0:PrimeDays>=1&&PrimeLast>=Since&&PrimeLast<=Last)&&  // ↳ Ergänzt die Deklaration von Valid
        Paid>0&&Euro.Valid(Paid)&&Letdowns is >=0 and <=1_000_000;  // ↳ Verknüpft die Teilausdrücke mit >
}  // ↳ Ende von Patron

// A track with a limit counts a current state, such as regular customers. All other
// tracks are lifetime counters, so a stored proof can always be compared with the books.
// Base is what every farm starts with, so that progress begins at zero.
public sealed record HonourTrack(string Key,string Name,string Unit,string One="",bool Money=false,int Limit=0,int Base=0)  // ↳ Definiert den Datensatz HonourTrack
{  // ↳ Beginn von HonourTrack
    public bool Lasting=>Limit==0;  // ↳ Lasting liefert Limit==0
    public string Show(decimal value)=>Money?Euro.Show(value):$"{value:0} {(value==1&&One!=""?One:Unit)}";  // ↳ Show liefert je nach Money entweder Euro.Show(value) oder $"{value:0} {…
    public string Ratio(decimal value,decimal need)=>Money?$"{Euro.Show(value)} von {Euro.Show(need)}":$"{value:0} / {Show(need)}";  // ↳ Ratio liefert je nach Money entweder $"{Euro.Show… oder $"{value:0} /…
    // Progress towards a tier in one short line: the name of the track, unless the unit
    // already names it, and for money what is still missing.
    public string Aim(decimal value,decimal need)=>Money?$"{Name}   ·   noch {Euro.Show(Math.Max(0,need-value))}":  // ↳ Aim liefert je nach Money entweder $"{Name} · noch… oder Unit.Contains…
        Unit.Contains(Name,StringComparison.OrdinalIgnoreCase)?Ratio(value,need):$"{Name}   ·   {Ratio(value,need)}";  // ↳ Sucht Name in Unit
    // The measured value with the name of its track, unless the unit already names it.
    public string Proof(decimal value)=>Show(value) is var shown&&(shown.Contains(Name,StringComparison.OrdinalIgnoreCase)||  // ↳ Proof liefert je nach Show(value) is var… entweder shown oder $"{Name} {shown}"
        value==1&&One!=""&&Name.StartsWith(One,StringComparison.OrdinalIgnoreCase))?shown:$"{Name} {shown}";  // ↳ Verknüpft die Teilausdrücke mit &&
}  // ↳ Ende von HonourTrack
// Row is the place in the catalogue, which only ever grows at its end.
public sealed record HonourDef(string Id,HonourTrack Track,int Tier,decimal Need,int Points,string Title,string Text,int Row);  // ↳ Definiert den Datensatz HonourDef

public static class HonourBook  // ↳ Definiert die Klasse HonourBook
{  // ↳ Beginn von HonourBook
    public static readonly IReadOnlyList<HonourTrack> Tracks=[  // ↳ Initialisiert Tracks mit [ new("ernte","Ernte","Ernten","Ernte"),…
        new("ernte","Ernte","Ernten","Ernte"),  // ↳ Ergänzt das Feld Tracks
        new("absatz","Absatz","Stück verkauft"),  // ↳ Ergänzt das Feld Tracks
        new("umsatz","Warenumsatz","€",Money:true),  // ↳ Ergänzt das Feld Tracks
        new("vielfalt","Vielfalt","Erzeugnisse","Erzeugnis"),  // ↳ Ergänzt das Feld Tracks
        new("guete","Güte Premium","Stück"),  // ↳ Ergänzt das Feld Tracks
        new("auftrag","Dorfanfragen","Anfragen","Anfrage"),  // ↳ Ergänzt das Feld Tracks
        new("stamm","Stammkunden","Haushalte","Haushalt",Limit:4),  // ↳ Ergänzt das Feld Tracks
        new("treue","Treue Stammkunden","Haushalte","Haushalt",Limit:4),  // ↳ Ergänzt das Feld Tracks
        new("jahre","Hofjahre","Jahre","Jahr"),  // ↳ Ergänzt das Feld Tracks
        new("tag","Bester Tag","€",Money:true),  // ↳ Ergänzt das Feld Tracks
        new("land","Hofgröße","Flurstücke","Flurstück",Base:1),  // ↳ Ergänzt das Feld Tracks
        new("eier","Hühnerhaltung","Eier","Ei"),  // ↳ Ergänzt das Feld Tracks
        new("obst","Streuobst","Früchte","Frucht"),  // ↳ Zählt die Früchte aller Obstbäume vom Apfel bis zur Kirsche, darum Früchte statt Äpfel (bis zum 23.12. „Äpfel“).
        new("fisch","Fischerei","Fische","Fisch"),  // ↳ Ergänzt das Feld Tracks
        new("glas","Einkochküche","Gläser","Glas"),  // ↳ Ergänzt das Feld Tracks
        new("saat","Eigenes Saatgut","Portionen","Portion"),  // ↳ Ergänzt das Feld Tracks
        new("tilgung","Kredit getilgt","€",Money:true),  // ↳ Ergänzt das Feld Tracks
        new("ausbau","Hofausbau","Anlagen","Anlage",Limit:12),  // ↳ Höchstens zwölf verschiedene Anlagen, Bienenstand, Offenstall und Räucherkammer (BP-047.13) eingeschlossen.
        new("schau","Dorfschau","Medaillen","Medaille"),  // ↳ Ergänzt das Feld Tracks
        new("gold","Goldmedaillen","Goldmedaillen","Goldmedaille"),  // ↳ Ergänzt das Feld Tracks
        new("klassen","Klassen mit Gold","Klassen mit Gold","Klasse mit Gold"),  // ↳ Ergänzt das Feld Tracks
        new("siegel","Schausiegel","Erzeugnisse","Erzeugnis",Limit:ShowBook.SealLimit),  // ↳ Ergänzt das Feld Tracks
        // Lifetime counters of the breeding book and of the staff book. Both only ever grow.
        new("linie","Zuchtbuch","Linien","Linie"),  // ↳ Ergänzt das Feld Tracks
        new("kreuzung","Kreuzungen","Kreuzungen","Kreuzung"),  // ↳ Ergänzt das Feld Tracks
        new("sorte","Hofsorten","Hofsorten","Hofsorte"),  // ↳ Ergänzt das Feld Tracks
        new("samenfest","Samenfeste Linien","samenfeste Linien","samenfeste Linie"),  // ↳ Ergänzt das Feld Tracks
        new("generation","Generationen","Generationen","Generation"),  // ↳ Ergänzt das Feld Tracks
        new("selten","Seltene Linien","seltene Linien","seltene Linie"),  // ↳ Ergänzt das Feld Tracks
        new("mutation","Mutationen","Mutationen","Mutation"),  // ↳ Ergänzt das Feld Tracks
        new("team","Personal","Einstellungen","Einstellung"),  // ↳ Ergänzt das Feld Tracks
        new("schicht","Schichten","Schichten","Schicht"),  // ↳ Ergänzt das Feld Tracks
        new("arbeit","Teamarbeit","Arbeiten","Arbeit"),  // ↳ Ergänzt das Feld Tracks
        new("kurs","Fortbildungen","Fortbildungen","Fortbildung"),  // ↳ Ergänzt das Feld Tracks
        // Erfüllte Anliegen der Talgeschichte (BP-094.14). Ein Anliegen bleibt erfüllt, die Zahl wächst nur.
        new("anliegen","Nachbarschaft","Anliegen","Anliegen"),  // ↳ Zählt erfüllte Anliegen aller Kapitel.
        // Entdeckte Orte der Geschichte der Region (BP-093.03). Ein entdeckter Ort bleibt im Buch, die Zahl wächst nur.
        new("region","Heimatkunde","Orte","Ort"),  // ↳ Zählt entdeckte Orte in Talwald, Talbach und Talhang.
        // Lebenslange Zähler der Tierhaltung und des Umlands (BP-094.16). Sie wachsen nur, auch nach Abgabe der Tiere,
        // Abbau der Anlage oder einer Pause. Neue Wertungen stehen immer am Ende, so bleiben Seiten und Auswahl gleich.
        new("honig","Imkerei","Gläser Honig","Glas Honig"),  // ↳ Geerntete Gläser Honig aller Bienenstände (BP-052.01).
        new("wolle","Schäferei","Portionen Wolle","Portion Wolle"),  // ↳ Geschorene Portionen Schurwolle der Schafe (BP-052.02). Der kurze Name hält „100 / 100 Portionen Wolle“ in der Zielzeile.
        new("milch","Ziegenhaltung","Liter Milch","Liter Milch"),  // ↳ Gemolkene Liter Ziegenmilch (BP-052.02).
        new("streifzug","Streifzüge","Streifzüge","Streifzug"),  // ↳ Streifzüge in Talwald, Talbach und Talhang (BP-093.01), auch ohne Fund.
        // Fundstücke aus verlassenen Orten der Landkarte (BP-012.02). Ein Fundstück bleibt im Besitz, die Zahlen wachsen nur.
        new("fund","Fundstücke","Fundstücke","Fundstück"),  // ↳ Zählt gefundene Stücke samt Ausrüstung.
        new("sammlung","Sammlungen","Sammlungen","Sammlung"),  // ↳ Vollständige Sammlungen ohne die Ausrüstung, sie bleiben vollständig.
        new("dorf","Dorfprojekte","Dorfprojekte","Dorfprojekt"),  // ↳ Eingeweihte Dorfprojekte mit Beitrag des Hofs (BP-088.05), höchstens sieben.
        // Gefangene Fischarten aus Teich, Dorfsee, Talbach und Auensee (BP-047.14). Eine gefangene Art bleibt im Buch, die Zahl wächst nur.
        new("fischarten","Fischarten","Fischarten","Fischart")  // ↳ Höchstens neun, die letzte Stufe verlangt den seltenen Wels.
    ];  // ↳ Ergänzt das Feld Tracks
    // Size of the catalogue in the versions whose saves did not record it yet.
    public const int Early=82;  // ↳ Initialisiert Early mit 82
    public static readonly IReadOnlyList<HonourDef> All=Read();  // ↳ Initialisiert All mit Read()
    public static readonly IReadOnlyDictionary<string,HonourDef> ById=All.ToDictionary(h=>h.Id);  // ↳ Initialisiert ById mit All.ToDictionary(h=>h.Id)
    public static readonly IReadOnlyDictionary<string,HonourDef[]> ByTrack=Tracks.ToDictionary(t=>t.Key,t=>All.Where(h=>h.Track==t).ToArray());  // ↳ Initialisiert ByTrack mit Tracks.ToDictionary(t=>t.Key,t=>All.Where…
    // Reputation is the sum of all entered distinctions. A rank is a title and opens places for the
    // focus of the farm, never a requirement for basic play.
    public static readonly (int Points,string Title)[] Ranks=[(0,"Neuer Hof"),(8,"Bekannter Garten"),(25,"Geschätzter Hof"),  // ↳ Initialisiert Ranks mit [(0,"Neuer Hof"),(8,"Bekannter Garten"),…
        (60,"Angesehener Betrieb"),(110,"Musterhof"),(170,"Aushängeschild des Tals"),(250,"Legende des Tals")];  // ↳ Ergänzt das Feld Ranks
    public static readonly int Total=All.Sum(h=>h.Points);  // ↳ Initialisiert Total mit die Summe für All
    public static int Rank(int points){  // ↳ Definiert Rank mit Rückgabetyp int
        int rank=0;  // ↳ Initialisiert rank mit 0
        while(rank+1<Ranks.Length&&points>=Ranks[rank+1].Points)rank++;  // ↳ Wiederholt den Block, solange rank+1<Ranks.Length&&points>=Ranks[rank+1]…
        return rank;  // ↳ Liefert rank
    }  // ↳ Ende von Rank
    static bool Id(string id)=>id is {Length:>0 and <=24}&&id.All(c=>char.IsAsciiLetterLower(c)||char.IsAsciiDigit(c)||c=='_');  // ↳ Id liefert id is {Length:>0 and <=24}&&id.All(c=>char…
    // A notice names a distinction by its title, so titles are unique and free of the separator.
    static List<HonourDef> Read(){  // ↳ Definiert Read mit Rückgabetyp List<HonourDef>
        using var stream=typeof(HonourBook).Assembly.GetManifestResourceStream("Ehrungen.psv")!;  // ↳ Initialisiert stream mit typeof(HonourBook).Assembly…
        using var file=new StreamReader(stream);  // ↳ Initialisiert file mit ein neues Objekt vom Typ StreamReader
        var tracks=Tracks.ToDictionary(t=>t.Key);  // ↳ Initialisiert tracks mit Tracks.ToDictionary(t=>t.Key)
        List<HonourDef> list=[];  // ↳ Initialisiert list mit []
        HashSet<string> ids=[],titles=[];  // ↳ Legt ids, titles vom Typ HashSet<string> an
        while(file.ReadLine() is {} line){  // ↳ Wiederholt den Block, solange file.ReadLine() is {} line
            if(line.Trim().Length==0)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls line.Trim().Length==0
            var a=line.Split('|');  // ↳ Initialisiert a mit line.Split('|')
            if(a.Length!=6||a.Any(string.IsNullOrWhiteSpace)||!Id(a[0])||!ids.Add(a[0])||!tracks.TryGetValue(a[1],out var track)||  // ↳ Lehnt die Eingabe mit InvalidDataException ab, falls a.Length!=6||a.Any(string…
               !decimal.TryParse(a[2],NumberStyles.None,CultureInfo.InvariantCulture,out decimal need)||need<1||  // ↳ Ergänzt die Bedingung a.Length!=6||a.Any(string…
               !int.TryParse(a[3],NumberStyles.None,CultureInfo.InvariantCulture,out int points)||points is <1 or >13||  // ↳ Ergänzt die Bedingung a.Length!=6||a.Any(string…
               a[4].Length>40||a[5].Length>120||!titles.Add(a[4])||a[4].Contains('·')||a[5].Contains('·'))  // ↳ Verknüpft die Teilausdrücke mit >
                throw new InvalidDataException("Ehrungen · unvollständige oder doppelte Zeile "+a[0]);  // ↳ Lehnt die Eingabe mit InvalidDataException ab
            var prior=list.LastOrDefault(h=>h.Track==track);  // ↳ Initialisiert prior mit list.LastOrDefault(h=>h.Track==track)
            if(prior!=null&&(need<=prior.Need||points<prior.Points)||prior==null&&need<=track.Base||!track.Lasting&&need>track.Limit)  // ↳ Lehnt die Eingabe mit InvalidDataException ab, falls prior!=null&&(need<=prior…
                throw new InvalidDataException("Ehrungen · Stufenfolge oder Obergrenze bei "+a[0]);  // ↳ Lehnt die Eingabe mit InvalidDataException ab
            list.Add(new(a[0],track,list.Count(h=>h.Track==track),need,points,a[4],a[5],list.Count));  // ↳ Ergänzt new(a[0],track,list.Count(h=>h… in list
        }  // ↳ Ende von while-Schleife
        if(tracks.Values.Any(t=>list.All(h=>h.Track!=t)))throw new InvalidDataException("Ehrungen · Wertung ohne Stufe.");  // ↳ Lehnt die Eingabe mit InvalidDataException ab, falls tracks.Values.Any(t=>list.All(h=>h…
        return list;  // ↳ Liefert list
    }  // ↳ Ende von Read
}  // ↳ Ende von HonourBook

public sealed class Chronicle  // ↳ Definiert die Klasse Chronicle
{  // ↳ Beginn von Chronicle
    public int Since;  // ↳ Legt Since vom Typ int an
    // Lifetime totals that the daily reports forget after 112 days.
    public int Prime,Jars;  // ↳ Legt Prime, Jars vom Typ int an
    public List<Honour> Honours=[];  // ↳ Initialisiert Honours mit []
    public List<YearPage> Years=[];  // ↳ Initialisiert Years mit []
    public Dictionary<string,Mark> Records=[];  // ↳ Initialisiert Records mit []
    public Dictionary<int,Patron> Patrons=[];  // ↳ Initialisiert Patrons mit []
    // Every piece judged at a village show, in the order of entry. Absent until the first
    // entry, so that a save without shows keeps the exact fields it was written with.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public List<ShowEntry>? Shows;  // ↳ Legt Shows vom Typ List<ShowEntry>? an
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public List<InnInvitation>? Invitations;  // ↳ Ältere Höfe behalten ohne neue Einreichung ihre bisherige Feldstruktur.
    [JsonIgnore] internal IReadOnlyList<ShowEntry> Judged=>Shows??(IReadOnlyList<ShowEntry>)Array.Empty<ShowEntry>();  // ↳ Judged liefert Shows oder ersatzweise (IReadOnlyList<ShowE…
    // Rows of the catalogue this farm has been compared with. When a newer version knows
    // more, the tiers its books already prove are entered once without a notice.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Known;  // ↳ Legt Known vom Typ int an
    [JsonIgnore] internal int Seen=>Known==0?HonourBook.Early:Known;  // ↳ Seen liefert je nach Known==0 entweder HonourBook.Early oder Known
    // The classes of the village show the farm puts its weight on, in the order chosen.
    // Absent until the first choice, so older saves keep their exact fields.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public List<FocusEntry>? Focus;  // ↳ Legt Focus vom Typ List<FocusEntry>? an
    // Kapitel und Anliegen der Talgeschichte (BP-094.14). Fehlt auf Höfen ohne Geschichte, ältere Stände behalten ihre Felder.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public StoryBook? Story;  // ↳ Offenes Kapitel und abgeschlossene Seiten.
    // Festbuch: je Teilnahme an einem Jahreszeitenfest ein Eintrag (BP-088.06). Fehlt ohne Teilnahme, ältere Stände behalten ihre Felder.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public List<FestJoin>? Joined;  // ↳ Tag, Aufgabe, Güte, Ware und Gewicht je Fest.
    // Sammelbuch: je Erzeugnis der Tag des ersten Mals und die beste Güte (BP-090.05). Fehlt bis zum ersten Erzeugnis, ältere Stände behalten ihre Felder.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public Dictionary<string,AlbumEntry>? Album;  // ↳ Erzeugnis zu Eintrag in der Folge des Eintragens.

    public static readonly IReadOnlyDictionary<string,string> RecordNames=new Dictionary<string,string>{  // ↳ Initialisiert RecordNames mit ein neues Objekt vom Typ Dictionary<string,string>
        ["gewinn"]="Bestes Tagesergebnis",["ernte"]="Größte Tagesernte",["absatz"]="Stärkster Verkaufstag",  // ↳ Setzt ["gewinn"] auf "Bestes Tagesergebnis"
        ["kasse"]="Höchster Kassenstand",["verkauf"]="Größte Übergabe",["jahr"]="Bestes Hofjahr",["schau"]="Beste Dorfschau"};  // ↳ Setzt ["kasse"] auf "Höchster Kassenstand"
    static readonly string[] daily=["gewinn","ernte","absatz","kasse"];  // ↳ Initialisiert daily mit ["gewinn","ernte","absatz","kasse"]
    static decimal Daily(string key,Report r)=>key switch{  // ↳ Daily liefert den passenden Fall für key
        "gewinn"=>r.Profit,"ernte"=>r.Log.Harvest.Values.Sum(),"absatz"=>r.Log.Sales.Values.Sum(),_=>r.Money};  // ↳ Für "gewinn" gilt r.Profit
    // Anlagen der Wertung Hofausbau und des Meisterbriefs: alle planbaren Bauten außer Weg, Zaun und Leuchte, seit dem
    // 22.12.2026 auch Bienenstand (BP-052.01), Offenstall (BP-052.02) und Räucherkammer (BP-047.13), die neben dem Baumenü geplant werden.
    internal static bool Facility(string kind)=>kind is "stand" or "shed" or "pump" or "glass" or "apple" or "coop" or "kitchen" or "pond" or "terrace" or "hive" or Pasture.Kind or Smokery.Kind;  // ↳ Zwölf Arten, jede zählt einmal.
    internal static int YearOf(Farm f,int day)=>(day-1)/(4*f.Options.Length)+1;  // ↳ YearOf liefert (day-1)/(4*f.Options.Length)+1

    // Fischarten, die der Hof schon einmal gefangen hat (BP-047.14): Karpfen und Schleie aus Teich und Dorfsee und jede Art
    // aus Talbach und Auensee. Die Hofchronik zählt jeden Fang, deshalb wächst die Zahl nur.
    internal static int FishKinds(Farm f)=>Fishery.Species.Count(x=>f.Collection.GetValueOrDefault(x.Key)>0)+  // ↳ Teichfische.
        Outskirts.Goods.Count(g=>g.Place==Outskirts.Brook&&f.Collection.GetValueOrDefault(g.Key)>0);  // ↳ Wildfische vom Bach und aus dem See.
    internal static decimal Measure(State s,string track){  // ↳ Definiert Measure mit Rückgabetyp decimal
        var f=s.Farm;  // ↳ Initialisiert f mit s.Farm
        return track switch{  // ↳ Liefert den passenden Fall für track
            "ernte"=>f.Stats["harvests"],  // ↳ Für "ernte" gilt f.Stats["harvests"]
            "absatz"=>f.Stats["sold"],  // ↳ Für "absatz" gilt f.Stats["sold"]
            "umsatz"=>f.Stats["revenue"],  // ↳ Für "umsatz" gilt f.Stats["revenue"]
            "vielfalt"=>f.Collection.Count(e=>e.Value>0),  // ↳ Für "vielfalt" gilt f.Collection.Count(e=>e.Value>0)
            "guete"=>(s.Chronicle?.Prime??0)+f.Log.Grades[2],  // ↳ Für "guete" gilt (s.Chronicle?.Prime??0)+f.Log.Grades[2]
            "auftrag"=>f.Stats["orders"],  // ↳ Für "auftrag" gilt f.Stats["orders"]
            "stamm"=>s.Chronicle?.Patrons.Values.Count(p=>p.Tier(f.Day)>=2)??0,  // ↳ Für "stamm" gilt s.Chronicle?.Patrons… oder ersatzweise 0
            "treue"=>s.Chronicle?.Patrons.Values.Count(p=>p.Tier(f.Day)>=3)??0,  // ↳ Für "treue" gilt s.Chronicle?.Patrons… oder ersatzweise 0
            "jahre"=>f.Year-1,  // ↳ Für "jahre" gilt f.Year-1
            "tag"=>f.Record["profit"],  // ↳ Für "tag" gilt f.Record["profit"]
            "land"=>s.Land.Count(p=>p.Owner==0),  // ↳ Für "land" gilt s.Land.Count(p=>p.Owner==0)
            "eier"=>f.Stats["eggs"],  // ↳ Für "eier" gilt f.Stats["eggs"]
            "obst"=>Valley.TreeFruits.Sum(t=>f.Collection.GetValueOrDefault(t.Key)),  // ↳ Für "obst" gilt die Summe für Valley.TreeFruits
            "fisch"=>f.Collection.Where(e=>Fishery.IsFish(e.Key)||Outskirts.Find(e.Key)?.Place==Outskirts.Brook).Sum(e=>e.Value),  // ↳ Fang aus Teich und Dorfsee, seit dem 22.12.2026 auch alle Fische von Talbach und Auensee.
            "glas"=>s.Chronicle?.Jars??0,  // ↳ Für "glas" gilt s.Chronicle?.Jars oder ersatzweise 0
            "saat"=>s.Diary?.OwnSeeds.Values.Sum()??0,  // ↳ Für "saat" gilt s.Diary?.OwnSeeds… oder ersatzweise 0
            "tilgung"=>s.Finance?.Repaid??0,  // ↳ Für "tilgung" gilt s.Finance?.Repaid oder ersatzweise 0
            "ausbau"=>s.Sites.Where(b=>b.Owner==0&&Facility(b.Kind)).Select(b=>b.Kind).Distinct().Count(),  // ↳ Für "ausbau" gilt s.Sites.Where(b=>b.Owner==0&&Facility(b…
            "schau"=>ShowBook.Count(s.Chronicle,1),  // ↳ Für "schau" gilt ShowBook.Count(s.Chronicle,1)
            "gold"=>ShowBook.Count(s.Chronicle,3),  // ↳ Für "gold" gilt ShowBook.Count(s.Chronicle,3)
            "klassen"=>ShowBook.GoldClasses(s.Chronicle),  // ↳ Für "klassen" gilt ShowBook.GoldClasses(s.Chronicle)
            "siegel"=>Math.Min(ShowBook.SealLimit,ShowBook.Seals(s.Chronicle,f.Day,f.Options.Length).Count()),  // ↳ Für "siegel" gilt den kleineren Wert aus (ShowBook.SealLimit,ShowBook.Seals(s…
            "linie"=>s.Diary?.Bank?.Bred??0,  // ↳ Für "linie" gilt s.Diary?.Bank?.Bred oder ersatzweise 0
            "kreuzung"=>s.Diary?.Bank?.Crossed??0,  // ↳ Für "kreuzung" gilt s.Diary?.Bank?… oder ersatzweise 0
            "sorte"=>s.Diary?.Bank?.Named??0,  // ↳ Für "sorte" gilt s.Diary?.Bank?.Named oder ersatzweise 0
            "samenfest"=>s.Diary?.Bank?.Stable??0,  // ↳ Für "samenfest" gilt s.Diary?.Bank?… oder ersatzweise 0
            "generation"=>s.Diary?.Bank?.Top??0,  // ↳ Für "generation" gilt s.Diary?.Bank?.Top oder ersatzweise 0
            "selten"=>s.Diary?.Bank?.Rare??0,  // ↳ Für "selten" gilt s.Diary?.Bank?.Rare oder ersatzweise 0
            "mutation"=>s.Diary?.Bank?.Mutations??0,  // ↳ Für "mutation" gilt s.Diary?.Bank?… oder ersatzweise 0
            "team"=>s.Staff?.Hires??0,  // ↳ Für "team" gilt s.Staff?.Hires oder ersatzweise 0
            "schicht"=>s.Staff?.Shifts??0,  // ↳ Für "schicht" gilt s.Staff?.Shifts oder ersatzweise 0
            "arbeit"=>s.Staff?.Tasks??0,  // ↳ Für "arbeit" gilt s.Staff?.Tasks oder ersatzweise 0
            "kurs"=>s.Staff?.Courses??0,  // ↳ Für "kurs" gilt s.Staff?.Courses oder ersatzweise 0
            "anliegen"=>StoryCatalogue.Fulfilled(s.Chronicle),  // ↳ Erfüllte Anliegen der Talgeschichte, ohne Geschichte 0.
            "region"=>s.Outskirts?.Lore?.Count??0,  // ↳ Entdeckte Orte der Geschichte der Region, vor dem ersten Streifzug 0.
            "honig"=>s.Apiary?.Jars??0,  // ↳ Insgesamt geerntete Gläser Honig, ohne Bienenstand 0 (BP-094.16).
            "wolle"=>s.Pasture?.Wool??0,  // ↳ Insgesamt geschorene Portionen Wolle, ohne Offenstall 0.
            "milch"=>s.Pasture?.Milk??0,  // ↳ Insgesamt gemolkene Liter Ziegenmilch, ohne Offenstall 0.
            "streifzug"=>s.Outskirts?.Trips??0,  // ↳ Zahl der Streifzüge ins Umland, vor dem ersten 0.
            "fund"=>s.Survey?.Relics?.Count??0,  // ↳ Gefundene Fundstücke, vor dem ersten Fund 0 (BP-012.02).
            "sammlung"=>s.Survey?.Relics is {} owned?Relics.Sets.Count(set=>!set.Gear&&Relics.In(set).All(i=>owned.ContainsKey(i.Key))):0,  // ↳ Vollständige Sammlungen.
            "dorf"=>Valley.ProjectsOpened(s),  // ↳ Eingeweihte Dorfprojekte, ohne Dorfleben 0 (BP-088.05).
            "fischarten"=>FishKinds(f),  // ↳ Gefangene Fischarten, vor dem ersten Fang 0 (BP-047.14).
            _=>throw new InvalidDataException("Unbekannte Wertung "+track)  // ↳ Für _ gilt throw new InvalidDataException("Unbekannte…
        };  // ↳ Ende von Measure
    }  // ↳ Ende von Measure

    // Tiers of one track are entered in order. Several can fall on the same day,
    // for example when an older farm receives its first chronicle. With a first row,
    // only tiers from that row of the catalogue on are entered.
    internal static List<Honour> Award(State s,int from=0){  // ↳ Definiert Award mit Rückgabetyp List<Honour>
        var book=s.Chronicle!;  // ↳ Initialisiert book mit s.Chronicle!
        List<Honour> fresh=[];  // ↳ Initialisiert fresh mit []
        Dictionary<string,int> earned=[];  // ↳ Initialisiert earned mit []
        foreach(var h in book.Honours)  // ↳ Verarbeitet jedes h aus book.Honours
            if(HonourBook.ById.TryGetValue(h.Id,out var def))earned[def.Track.Key]=earned.GetValueOrDefault(def.Track.Key)+1;  // ↳ Setzt earned[def.Track.Key] auf earned.GetValueOrDefault(def.Track.Key)+1, falls HonourBook.ById.TryGetValue(h.Id,out var…
        foreach(var (key,tiers) in HonourBook.ByTrack){  // ↳ Setzt Award fort
            int have=earned.GetValueOrDefault(key);  // ↳ Initialisiert have mit earned.GetValueOrDefault(key)
            if(have>=tiers.Length)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls have>=tiers.Length
            decimal value=Measure(s,key);  // ↳ Initialisiert value mit Measure(s,key)
            for(int i=have;i<tiers.Length&&value>=tiers[i].Need&&tiers[i].Row>=from;i++){  // ↳ Wiederholt den Schritt, solange i<tiers.Length&&value>=tiers[i]…
                var entry=new Honour(tiers[i].Id,s.Farm.Day,value);  // ↳ Initialisiert entry mit ein neues Objekt vom Typ Honour
                book.Honours.Add(entry);fresh.Add(entry);  // ↳ Ergänzt entry in book.Honours
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Award
        return fresh;  // ↳ Liefert fresh
    }  // ↳ Ende von Award

    internal void Note(Report r){  // ↳ Definiert die Aktion Note
        foreach(string key in daily){  // ↳ Verarbeitet jedes key aus daily
            decimal value=Daily(key,r);  // ↳ Initialisiert value mit Daily(key,r)
            if(value>0&&value>(Records.GetValueOrDefault(key)?.Value??0))Records[key]=new(value,r.Day);  // ↳ Setzt Records[key] auf eine neue Instanz mit (value,r.Day), falls value>0&&value>(Records…
        }  // ↳ Ende von Schleife über daily
    }  // ↳ Ende von Note
    internal void Bind(YearPage page,Farm f){  // ↳ Definiert die Aktion Bind
        Years.Add(page);  // ↳ Ergänzt page in Years
        if(page.Result>0&&page.Result>(Records.GetValueOrDefault("jahr")?.Value??0))  // ↳ Setzt Records["jahr"] auf eine neue Instanz mit (page.Result,page.Year*4*f.Options.Length), falls page.Result>0&&page.Result>(Records…
            Records["jahr"]=new(page.Result,page.Year*4*f.Options.Length);  // ↳ Setzt Records["jahr"] auf eine neue Instanz mit (page.Result,page.Year*4*f.Options.Length)
    }  // ↳ Ende von Bind
    internal void Handover(int day,decimal paid){  // ↳ Definiert die Aktion Handover
        if(paid>(Records.GetValueOrDefault("verkauf")?.Value??0))Records["verkauf"]=new(paid,day);  // ↳ Setzt Records["verkauf"] auf eine neue Instanz mit (paid,day), falls paid>(Records.GetValueOrDefault…
    }  // ↳ Ende von Handover
    internal void Serve(int buyer,int day,int units,int prime,decimal paid)=>  // ↳ Serve liefert Patrons[buyer]=(Patrons.GetValueOrDefault…
        Patrons[buyer]=(Patrons.GetValueOrDefault(buyer)??new(day,0,0,0,0,0,0,0,0)).Served(day,units,prime,paid);  // ↳ Setzt Patrons[buyer] auf (Patrons.GetValueOrDefault(buyer)??new(day…
    // Trust can only be lost by a household that has bought before.
    internal bool Letdown(int buyer){  // ↳ Definiert Letdown mit Rückgabetyp bool
        if(!Patrons.TryGetValue(buyer,out var p))return false;  // ↳ Liefert false, falls !Patrons.TryGetValue(buyer,out var p)
        Patrons[buyer]=p with{Letdowns=Math.Min(1_000_000,p.Letdowns+1)};  // ↳ Setzt Patrons[buyer] auf eine Kopie von p mit angepassten Werten
        return true;  // ↳ Liefert true
    }  // ↳ Ende von Letdown

    internal static YearPage Sum(int year,IEnumerable<(Daybook Log,decimal Plus,decimal Minus)> days){  // ↳ Definiert Sum mit Rückgabetyp YearPage
        int harvest=0,sold=0,prime=0;  // ↳ Legt harvest, sold, prime vom Typ int an
        decimal income=0,cost=0;  // ↳ Legt income, cost vom Typ decimal an
        decimal? best=null;  // ↳ Initialisiert best mit null
        Dictionary<string,int> crops=[];  // ↳ Initialisiert crops mit []
        foreach(var (log,plus,minus) in days){  // ↳ Setzt Sum fort
            foreach(var (key,n) in log.Harvest){harvest+=n;crops[key]=crops.GetValueOrDefault(key)+n;}  // ↳ Setzt Sum fort
            sold+=log.Sales.Values.Sum();prime+=log.Grades[2];income+=plus;cost+=minus;  // ↳ Ergänzt sold um log.Sales.Values.Sum()
            best=best is {} b?Math.Max(b,plus-minus):plus-minus;  // ↳ Setzt best auf je nach best is {} b entweder Math.Max(b… oder plus-minus
        }  // ↳ Ende von Sum
        var top=crops.Where(e=>e.Value>0).OrderByDescending(e=>e.Value).ThenBy(e=>e.Key,StringComparer.Ordinal).FirstOrDefault();  // ↳ Initialisiert top mit den ersten Treffer oder den Standardwert aus crops.Where(e=>e.Value>0…
        return new(year,harvest,sold,income,cost,prime,top.Key??"",top.Value,best??0);  // ↳ Liefert eine neue Instanz mit (year,harvest,sold,income,cost,prime,top…
    }  // ↳ Ende von Sum
    // Null unless every day of that year is still present in the rolling daily reports.
    internal static YearPage? Page(Farm f,int year){  // ↳ Definiert Page mit Rückgabetyp YearPage?
        int span=4*f.Options.Length,first=(year-1)*span+1,oldest=f.Day-f.Reports.Count;  // ↳ Legt span, first, oldest vom Typ int an
        if(year<1||first<oldest||year*span>=f.Day)return null;  // ↳ Liefert null, falls year<1||first<oldest||year*span>=f.Day
        return Sum(year,f.Reports.Skip(first-oldest).Take(span).Select(r=>(r.Log,r.Plus,r.Minus)));  // ↳ Liefert Sum(year,f.Reports.Skip(first-oldest).Take…
    }  // ↳ Ende von Page

    // An older farm starts with what its books can still prove: lifetime counters, the
    // rolling daily reports and the last receipts. Everything else stays unrecorded.
    internal static Chronicle Begin(State s){  // ↳ Definiert Begin mit Rückgabetyp Chronicle
        var f=s.Farm;  // ↳ Initialisiert f mit s.Farm
        var c=s.Chronicle=new(){Since=f.Day,Known=HonourBook.All.Count};  // ↳ Initialisiert c mit s.Chronicle=new(){Since=f.Day,Known…
        // Never more than the harvest book carries. Below zero only where an early
        // version counted today's Premium without entering it in that book.
        long harvested=f.Collection.Values.Sum(n=>(long)n);  // ↳ Initialisiert harvested mit die Summe für f.Collection.Values
        c.Prime=(int)Math.Clamp(Math.Min(f.Reports.Sum(r=>(long)r.Log.Grades[2]),harvested-f.Log.Grades[2]),int.MinValue,int.MaxValue);  // ↳ Setzt c.Prime auf (int)Math.Clamp(Math.Min(f.Reports.Sum(r=>…
        c.Jars=f.Reports.Sum(r=>r.Log.Made.Values.Sum());  // ↳ Setzt c.Jars auf die Summe für f.Reports
        foreach(var r in f.Reports)c.Note(r);  // ↳ Verarbeitet jedes r aus f.Reports
        for(int year=1;year<f.Year;year++)if(Page(f,year) is {} page)c.Bind(page,f);  // ↳ Wiederholt den Schritt, solange year<f.Year
        if(s.Flow is {} flow)foreach(var e in Enumerable.Reverse(flow.Receipts)){  // ↳ Führt den Zweig aus, wenn s.Flow is {} flow
            if(e.Purpose is not ("Markt" or "Hofstand" or "Dorfrunde" or "Anfrage"))continue;  // ↳ Wechselt zum nächsten Durchlauf, falls e.Purpose is not ("Markt" or "Hofstand"…
            c.Handover(e.Day,e.Value);  // ↳ Ruft c.Handover auf
            if(e.Purpose!="Anfrage")c.Serve(e.Buyer,e.Day,e.Goods.Sum(g=>g.N),e.Goods.Where(g=>g.Q==2).Sum(g=>g.N),e.Value);  // ↳ Ruft c.Serve auf, falls e.Purpose!="Anfrage"
        }  // ↳ Ende von Schleife über Enumerable.Reverse(flow…
        // Receipts and reports of very old versions may predate today's counters. Keep what
        // reconciles. A chronicle without pages, records and customers is valid for every farm.
        if(!Valid(s)){c.Patrons.Clear();c.Records.Remove("verkauf");}  // ↳ Führt den Zweig aus, wenn !Valid(s)
        if(!Valid(s)){c.Records.Clear();c.Years.Clear();c.Jars=0;}  // ↳ Führt den Zweig aus, wenn !Valid(s)
        Award(s);  // ↳ Ruft Award mit s auf
        return c;  // ↳ Liefert c
    }  // ↳ Ende von Begin

    internal static bool Valid(State s){  // ↳ Definiert Valid mit Rückgabetyp bool
        if(s.Chronicle is not {} c)return true;  // ↳ Liefert true, falls s.Chronicle is not {} c
        var f=s.Farm;  // ↳ Initialisiert f mit s.Farm
        // Each rule below follows from how the entries are written, for every farm whose
        // other books are valid. A rule that could fail in honest play would block saving.
        long prime=(long)c.Prime+f.Log.Grades[2];  // ↳ Initialisiert prime mit (long)c.Prime+f.Log.Grades[2]
        if(c.Since<1||c.Since>f.Day||c.Known!=0&&c.Known<HonourBook.Early||c.Honours==null||c.Years==null||c.Records==null||c.Patrons==null||  // ↳ Liefert false, falls c.Since<1||c.Since>f.Day||c.Known!=0&&c…
            c.Honours.Count>HonourBook.All.Count||c.Jars<0||c.Jars>(long)f.Day*f.Next||  // ↳ Verknüpft die Teilausdrücke mit >
            prime<0||prime>f.Collection.Values.Sum(n=>(long)n))return false;  // ↳ Verknüpft die Teilausdrücke mit <
        // Before the distinctions, which count medals from these entries.
        if(!ShowBook.Valid(s,c))return false;  // ↳ Liefert false, falls !ShowBook.Valid(s,c)
        if(!InnInvitation.Valid(f,c))return false;  // ↳ Die Schauprüfung hat Herkunft, Sortenname und Linie bereits bestätigt.
        Dictionary<string,int> tiers=[];  // ↳ Initialisiert tiers mit []
        int previous=c.Since;  // ↳ Initialisiert previous mit c.Since
        foreach(var h in c.Honours){  // ↳ Verarbeitet jedes h aus c.Honours
            if(h==null||h.Id==null||!HonourBook.ById.TryGetValue(h.Id,out var def)||h.Day<previous||h.Day>f.Day)return false;  // ↳ Liefert false, falls h==null||h.Id==null||!HonourBook.ById…
            previous=h.Day;  // ↳ Setzt previous auf h.Day
            int tier=tiers.GetValueOrDefault(def.Track.Key);  // ↳ Initialisiert tier mit tiers.GetValueOrDefault(def.Track.Key)
            if(def.Tier!=tier||h.Proof<def.Need||h.Proof!=Euro.Round(h.Proof)||  // ↳ Liefert false, falls def.Tier!=tier||h.Proof<def.Need||h…
                h.Proof>(def.Track.Lasting?Measure(s,def.Track.Key):def.Track.Limit))return false;  // ↳ Verknüpft die Teilausdrücke mit >
            tiers[def.Track.Key]=tier+1;  // ↳ Setzt tiers[def.Track.Key] auf tier+1
        }  // ↳ Ende von Schleife über c.Honours
        // After the distinctions, whose days open the places of a focus.
        if(!FocusBook.Valid(c,f))return false;  // ↳ Liefert false, falls !FocusBook.Valid(c,f)
        if(!StoryCatalogue.Valid(s,c))return false;  // ↳ Kapitel, Jahreszeiten und Anliegen der Talgeschichte passen zu den Zählern des Hofs.
        if(!FestTasks.Valid(s,c))return false;  // ↳ Je Jahreszeitenfest höchstens eine Teilnahme mit passender Ware (BP-088.06).
        if(!AlbumBook.Valid(s,c))return false;  // ↳ Je Erzeugnis höchstens ein Eintrag mit Tag und Güte im Rahmen (BP-090.05).
        int span=4*f.Options.Length,last=0;  // ↳ Legt span, last vom Typ int an
        foreach(var y in c.Years){  // ↳ Verarbeitet jedes y aus c.Years
            if(y==null||y.Year<=last||y.Year>=f.Year||y.Harvest<0||y.Sold<0||y.Prime<0||y.Income<0||y.Cost<0||  // ↳ Liefert false, falls y==null||y.Year<=last||y.Year>=f.Year||y…
                y.Income!=Euro.Round(y.Income)||y.Cost!=Euro.Round(y.Cost)||y.BestDay!=Euro.Round(y.BestDay)||  // ↳ Verknüpft die Teilausdrücke mit !=
                y.BestDay>y.Income||y.BestDay<-y.Cost||y.Crop==null||  // ↳ Verknüpft die Teilausdrücke mit >
                (y.Crop==""?y.CropUnits!=0:!Valley.Produce(y.Crop)||y.CropUnits<1||y.CropUnits>y.Harvest))return false;  // ↳ Ergänzt die Bedingung y==null||y.Year<=last||y.Year>=f.Year||y…
            last=y.Year;  // ↳ Setzt last auf y.Year
            if(Page(f,y.Year) is {} exact&&exact!=y)return false;  // ↳ Liefert false, falls Page(f,y.Year) is {} exact&&exact!=y
        }  // ↳ Ende von Schleife über c.Years
        for(int year=YearOf(f,c.Since);year<f.Year;year++)if(c.Years.All(y=>y.Year!=year))return false;  // ↳ Wiederholt den Schritt, solange year<f.Year
        foreach(var (key,m) in c.Records){  // ↳ Setzt Valid fort
            if(m==null||!RecordNames.ContainsKey(key)||m.Value<=0||m.Value!=Euro.Round(m.Value)||m.Day<1||m.Day>(key is "verkauf" or "schau"?f.Day:f.Day-1))return false;  // ↳ Liefert false, falls m==null||!RecordNames.ContainsKey(key…
            if(key=="verkauf"){  // ↳ Führt den Zweig aus, wenn key=="verkauf"
                if(s.Flow==null||m.Value>s.Flow.Turnover)return false;  // ↳ Liefert false, falls s.Flow==null||m.Value>s.Flow.Turnover
            }else if(key=="schau"){  // ↳ Ende von Bedingung key=="verkauf"
                // Compared with the entries of the shows below.
            }else if(key=="jahr"){  // ↳ Ende von Bedingung key=="schau"
                if(m.Day%span!=0||c.Years.Find(y=>y.Year==m.Day/span) is not {} page||page.Result!=m.Value||  // ↳ Liefert false, falls m.Day%span!=0||c.Years.Find(y=>y.Year==m…
                    c.Years.Any(y=>y.Result>m.Value))return false;  // ↳ Ruft c.Years.Any mit y=>y.Result>m.Value auf
            }else{  // ↳ Ende von Bedingung key=="jahr"
                if(key is "ernte" or "absatz"&&m.Value%1!=0||key=="gewinn"&&m.Value>f.Record["profit"])return false;  // ↳ Liefert false, falls key is "ernte" or "absatz"&&m.Value%1!…
                // Every day closed since the chronicle began was compared with the record.
                foreach(var r in f.Reports){  // ↳ Verarbeitet jedes r aus f.Reports
                    decimal value=Daily(key,r);  // ↳ Initialisiert value mit Daily(key,r)
                    if(r.Day>=c.Since&&value>m.Value||r.Day==m.Day&&value!=m.Value)return false;  // ↳ Liefert false, falls r.Day>=c.Since&&value>m.Value||r.Day==m…
                }  // ↳ Ende von Schleife über f.Reports
            }  // ↳ Ende von Alternativzweig
        }  // ↳ Ende von Valid
        long units=0;decimal paid=0;  // ↳ Initialisiert units mit 0
        foreach(var (id,p) in c.Patrons){  // ↳ Setzt Valid fort
            if(id is <2 or >5||p==null||!p.Valid(f.Day,s.People[id].Visits))return false;  // ↳ Liefert false, falls id is <2 or >5||p==null||!p.Valid(f.Day…
            units+=p.Units;paid+=p.Paid;  // ↳ Ergänzt units um p.Units
        }  // ↳ Ende von Valid
        return c.Patrons.Count==0||s.Flow!=null&&units<=s.Flow.Sales&&paid<=s.Flow.Turnover;  // ↳ Liefert c.Patrons.Count==0||s.Flow!=null&&units<=s…
    }  // ↳ Ende von Valid
}  // ↳ Ende von Chronicle

public sealed record Standing(int Points,int Rank,string Title,int Floor,int Ceiling,string Next,int Honours,int Total);  // ↳ Definiert den Datensatz Standing
public sealed record TrackState(HonourTrack Track,decimal Value,int Earned,HonourDef[] Tiers)  // ↳ Definiert den Datensatz TrackState
{  // ↳ Beginn von TrackState
    public HonourDef? Next=>Earned<Tiers.Length?Tiers[Earned]:null;  // ↳ Next liefert je nach Earned<Tiers.Length entweder Tiers[Earned] oder null
    public HonourDef? Latest=>Earned>0?Tiers[Earned-1]:null;  // ↳ Latest liefert je nach Earned>0 entweder Tiers[Earned-1] oder null
    public int Points=>Tiers.Take(Earned).Sum(t=>t.Points);  // ↳ Points liefert die Summe für Tiers.Take(Earned)
    // Share of the way from the last entered tier to the next one.
    public double Progress{get{  // ↳ Definiert die Eigenschaft Progress vom Typ double
        if(Next is not {} next)return 1;  // ↳ Liefert 1, falls Next is not {} next
        decimal floor=Latest?.Need??Track.Base;  // ↳ Initialisiert floor mit Latest?.Need oder ersatzweise Track.Base
        return (double)Math.Clamp((Value-floor)/(next.Need-floor),0,1);  // ↳ Liefert (double)Math.Clamp((Value-floor)/(next…
    }}  // ↳ Ende von get
}  // ↳ Ende von TrackState
public sealed record ChronicleLine(int Day,int Year,string Kind,string Title,string Text,int Points)  // ↳ Die Chronikzeile ist eine Ansicht und kein zusätzliches Speicherfeld.
{  // ↳ Verweist bei einem Gericht unmittelbar auf die abgeschlossene Einladung.
    public int InnLine {get;init;}  // ↳ Nur die echte Liniennummer führt zum Gericht, auch bei gleichen oder inzwischen geänderten Namen.
}  // ↳ Ende der Chronikzeile.

public sealed partial class Valley  // ↳ Definiert die Klasse Valley
{  // ↳ Beginn von Valley
    public Chronicle Annals=>S.Chronicle??Chronicle.Begin(S);  // ↳ Annals liefert S.Chronicle oder ersatzweise Chronicle.Begin(S)
    public Patron? PatronOf(int id)=>S.Chronicle?.Patrons.GetValueOrDefault(id);  // ↳ PatronOf liefert S.Chronicle?.Patrons.GetValueOrDefault(id)
    // Percentage points a household adds to its own valuation at the farm stand and at its door.
    public int Loyalty(int id)=>PatronOf(id) is {} p?Patron.Step*p.Tier(F.Day):0;  // ↳ Loyalty liefert je nach PatronOf(id) is {} p entweder Patron.Step*p… oder 0
    // An agreed price may outlive midnight, when a pause can rest the status. The earned
    // level only changes through a purchase or through cancelling that very agreement.
    internal int LoyaltyBound(int id)=>PatronOf(id) is {} p?Patron.Step*p.Earned:0;  // ↳ LoyaltyBound liefert je nach PatronOf(id) is {} p entweder Patron.Step*p… oder 0
    public Standing Standing(){  // ↳ Definiert Standing mit Rückgabetyp Standing
        var book=Annals;  // ↳ Initialisiert book mit Annals
        var ranks=HonourBook.Ranks;  // ↳ Initialisiert ranks mit HonourBook.Ranks
        int points=book.Honours.Sum(h=>HonourBook.ById[h.Id].Points),rank=HonourBook.Rank(points);  // ↳ Legt points, rank vom Typ int an
        bool top=rank+1==ranks.Length;  // ↳ Initialisiert top mit rank+1==ranks.Length
        return new(points,rank,ranks[rank].Title,ranks[rank].Points,top?0:ranks[rank+1].Points,top?"":ranks[rank+1].Title,  // ↳ Liefert eine neue Instanz mit (points,rank,ranks[rank].Title,ranks[rank]…
            book.Honours.Count,HonourBook.All.Count);  // ↳ Übergibt book.Honours.Count
    }  // ↳ Ende von Standing
    public IReadOnlyList<TrackState> HonourTracks(){  // ↳ Definiert HonourTracks mit Rückgabetyp IReadOnlyList<TrackState>
        var book=Annals;  // ↳ Initialisiert book mit Annals
        var earned=book.Honours.GroupBy(h=>HonourBook.ById[h.Id].Track.Key).ToDictionary(g=>g.Key,g=>g.Count());  // ↳ Initialisiert earned mit book.Honours.GroupBy(h=>HonourBook.ById[h…
        return HonourBook.Tracks.Select(t=>new TrackState(t,Chronicle.Measure(S,t.Key),earned.GetValueOrDefault(t.Key),HonourBook.ByTrack[t.Key])).ToArray();  // ↳ Liefert ein Array aus HonourBook.Tracks.Select(t=>new TrackState…
    }  // ↳ Ende von HonourTracks
    // The running year from the same daily books that will form its page.
    public YearPage RunningYear()=>Chronicle.Sum(F.Year,F.Reports.Where(r=>Chronicle.YearOf(F,r.Day)==F.Year)  // ↳ RunningYear liefert die Summe für Chronicle
        .Select(r=>(r.Log,r.Plus,r.Minus)).Append((F.Log,F.Log.Gain,F.Log.Cost)));  // ↳ Ergänzt die Argumente von F.Reports.Where(r=>Chronicle…
    public static string PageText(YearPage p)=>$"{Measures.Count(p.Harvest)} Stück geerntet · {Measures.Count(p.Sold)} verkauft · Ergebnis {Euro.Show(p.Result,true)}"+  // ↳ Jahressummen mit Tausenderpunkt, etwa „12.345 Stück geerntet“ (BP-105).
        (p.Crop==""?".":$" · Kultur des Jahres {Content.Goods[p.Crop].Name} mit {Measures.Count(p.CropUnits)} Stück.");  // ↳ Auch die Stückzahl der Kultur des Jahres.
    public static string RecordText(string key,Mark m)=>key switch{  // ↳ RecordText liefert den passenden Fall für key
        "gewinn"=>$"{Euro.Show(m.Value,true)} Ergebnis an einem Tag.",  // ↳ Für "gewinn" gilt $"{Euro.Show(m.Value,true)} Ergebnis an…
        "ernte"=>$"{m.Value:0} Stück an einem Tag geerntet.",  // ↳ Für "ernte" gilt $"{m.Value:0} Stück an einem Tag geerntet…
        "absatz"=>$"{m.Value:0} Stück an einem Tag verkauft.",  // ↳ Für "absatz" gilt $"{m.Value:0} Stück an einem Tag verkauft…
        "kasse"=>$"{Euro.Show(m.Value)} am Abend in der Hofkasse.",  // ↳ Für "kasse" gilt $"{Euro.Show(m.Value)} am Abend in der…
        "verkauf"=>$"{Euro.Show(m.Value)} bei einer einzelnen Übergabe.",  // ↳ Für "verkauf" gilt $"{Euro.Show(m.Value)} bei einer einzelnen…
        "schau"=>$"{m.Value:0} Punkte bei einer Dorfschau.",  // ↳ Für "schau" gilt $"{m.Value:0} Punkte bei einer Dorfschau."
        _=>$"{Euro.Show(m.Value,true)} Jahresergebnis."  // ↳ Für _ gilt $"{Euro.Show(m.Value,true)} Jahresergebnis…
    };  // ↳ Ende von RecordText
    // Every permanent entry of the farm history, newest first. The search reaches all years.
    public IReadOnlyList<ChronicleLine> ChronicleLines(string query="",int year=0){  // ↳ Definiert ChronicleLines mit Rückgabetyp IReadOnlyList<ChronicleLine>
        var book=Annals;  // ↳ Initialisiert book mit Annals
        int span=4*F.Options.Length;  // ↳ Initialisiert span mit 4*F.Options.Length
        int Year(int day)=>Chronicle.YearOf(F,day);  // ↳ Definiert die lokale Funktion Year
        List<ChronicleLine> lines=[new(book.Since,Year(book.Since),"Hof",book.Since==1?"Hof gegründet":"Hofchronik begonnen",  // ↳ Initialisiert lines mit [new(book.Since,Year(book.Since),"Hof"…
            book.Since==1?$"{FirstLeader} beginnt in {FoundingVillage} mit einem Landhaus, einem Brunnen und sechs Saatportionen.":  // ↳ Gründungsort und gründende Person folgen keiner späteren Umbenennung oder Übergabe.
            "Frühere Tage sind so weit eingetragen, wie Hofbuch und Belege sie noch nachweisen.",0)];  // ↳ Ergänzt den Wert für lines
        foreach(var p in book.Years)lines.Add(new(p.Year*span,p.Year,"Jahresseite",$"Jahr {p.Year} abgeschlossen",PageText(p),0));  // ↳ Verarbeitet jedes p aus book.Years
        foreach(var t in Takeovers)lines.Add(new(t.Day,Year(t.Day),"Hofübergabe",$"Hofübergabe an {t.To}",TakeoverText(t),0));  // ↳ Jede bestätigte Übergabe bleibt mit ihrer Bilanz in der Chronik.
        foreach(var (key,m) in book.Records.OrderBy(e=>e.Value.Day).ThenBy(e=>e.Key,StringComparer.Ordinal))  // ↳ Setzt ChronicleLines fort
            lines.Add(new(m.Day,Year(m.Day),"Rekord",Chronicle.RecordNames[key],RecordText(key,m),0));  // ↳ Ergänzt new(m.Day,Year(m.Day),"Rekord"… in lines
        foreach(var h in book.Honours){  // ↳ Verarbeitet jedes h aus book.Honours
            var def=HonourBook.ById[h.Id];  // ↳ Initialisiert def mit HonourBook.ById[h.Id]
            lines.Add(new(h.Day,Year(h.Day),"Auszeichnung",def.Title,$"{def.Text} Beleg · {def.Track.Proof(h.Proof)}.",def.Points));  // ↳ Ergänzt new(h.Day,Year(h.Day)… in lines
        }  // ↳ Ende von Schleife über book.Honours
        foreach(var e in book.Judged){  // ↳ Verarbeitet jedes e aus book.Judged
            var score=ShowScoreOf(e);  // ↳ Initialisiert score mit ShowScoreOf(e)
            string name=Content.Goods[e.Item].Name;  // ↳ Initialisiert name mit Content.Goods[e.Item].Name
            lines.Add(new(e.Day,Year(e.Day),"Dorfschau",(score.Medal==0?$"Teilnahme mit {name}":$"{ShowBook.Medals[score.Medal]} für {name}")+$" · {score.Total} Punkte",  // ↳ Ergänzt new(e.Day,Year(e.Day)… in lines
                $"{ShowName(e.Day)} · {ShowBrief(e)} · Charge #{e.Lot}.",0));  // ↳ Übergibt $"{ShowName(e.Day)} · {ShowBrief(e)} ·…
        }  // ↳ Ende von Schleife über book.Judged
        foreach(var meal in InnMenu()){  // ↳ Genau eine bleibende Zeile je abgeschlossener Einladung, ohne zweiten Buchungsweg.
            lines.Add(new(meal.SecondDay,Year(meal.SecondDay),"Gasthaus",meal.Dish,  // ↳ Die Chronik findet auch den damaligen Namen der Hofsorte.
                $"{ShowName(meal.ShowDay)} an Tag {meal.ShowDay} · Linie {meal.Line} · Charge #{meal.Origin} · geliefert an Tag {meal.FirstDay} und {meal.SecondDay}.",0){InnLine=meal.Line});  // ↳ Nennt den Schaubefund und beide tatsächlichen Übergaben zusammen.
        }  // ↳ Ende der dauerhaften Speisekarteneinträge.
        foreach(var e in book.Focus??[]){  // ↳ Verarbeitet jedes e aus book.Focus??[]
            if(e.From>F.Day)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls e.From>F.Day
            var c=ShowBook.Class(e.Class)!;  // ↳ Initialisiert c mit ShowBook.Class(e.Class)!
            lines.Add(new(e.From,Year(e.From),"Schwerpunkt",$"Schwerpunkt {c.Name}",  // ↳ Ergänzt new(e.From,Year(e.From)… in lines
                (e.Until==0?$"Seit Tag {e.From}":e.Until<F.Day?$"Von Tag {e.From} bis Tag {e.Until}":$"Seit Tag {e.From}, endet nach Tag {e.Until}")+  // ↳ Übergibt (e.Until==0?$"Seit Tag {e.From}":e.Until<F…
                $" · +{FocusBook.Bonus} % am Hofstand und an der Haustür für {c.Items.Length} Erzeugnisse.",0));  // ↳ Ergänzt die Argumente von lines.Add
        }  // ↳ Ende von Schleife über book.Focus??[]
        // A named line stays in the breeding book for good, so its entry needs no copy here.
        foreach(var line in S.Diary?.Bank?.Lines.Where(l=>l.Name!=null)??[])  // ↳ Verarbeitet jedes line aus S.Diary?.Bank?.Lines.Where(l=>l.Name!=null…
            lines.Add(new(line.NamedOn,Year(line.NamedOn),"Hofsorte",$"{StrainTitle(line)} benannt",  // ↳ Ergänzt new(line.NamedOn,Year(line… in lines
                $"{Standing(line)} · Generation {line.Generation} am Hof · Sortenstabilität {line.Stability} % · Seltenheit {RarityName(line.Rarity)}.",0));  // ↳ Übergibt $"{Standing(line)} · Generation {line…
        lines.AddRange(StoryLines(Year));  // ↳ Eine Zeile je abgeschlossenem Kapitel der Talgeschichte.
        lines.AddRange(SkillLines(Year));  // ↳ Je erreichter Fertigkeitsstufe eine Zeile mit ihrem Tag (BP-056.08).
        lines.AddRange(RegionLines(Year));  // ↳ Je entdecktem Ort aus der Geschichte der Region eine Zeile mit Tag und Eigentümer (BP-093.03).
        lines.AddRange(FestLines(Year));  // ↳ Je Teilnahme an einem Jahreszeitenfest eine Zeile mit Aufgabe, Ware und Dank (BP-088.06).
        var tokens=DiscoverySearch.Prepare(query);  // ↳ Initialisiert tokens mit DiscoverySearch.Prepare(query)
        return lines.Select((line,index)=>(line,index))  // ↳ Liefert ein Array aus lines.Select((line,index)=>(line,index))…
            .Where(x=>(year==0||x.line.Year==year)&&(tokens.Length==0||DiscoverySearch.Rank(DiscoverySearch.Normalize(x.line.Title),  // ↳ Ergänzt die Argumente von lines.Select((line,index)=>…
                DiscoverySearch.Normalize($"{x.line.Title} {x.line.Text} {x.line.Kind} Jahr {x.line.Year} Tag {x.line.Day}"),tokens)>=0))  // ↳ Übergibt DiscoverySearch.Normalize($"{x.line.Title}…
            .OrderByDescending(x=>x.line.Day).ThenByDescending(x=>x.index).Select(x=>x.line).ToArray();  // ↳ Ergänzt die Argumente von lines.Select((line,index)=>…
    }  // ↳ Ende von ChronicleLines

    // Called after completed work, before and after each daily close. A command without
    // a work step, such as a land purchase, is entered with the next tick of the clock.
    int reviewed=-1;  // ↳ Initialisiert reviewed mit -1
    void ReviewHonours(){  // ↳ Definiert die Aktion ReviewHonours
        _=Annals;  // ↳ Setzt _ auf Annals
        bool story=ReviewStory();  // ↳ Erfüllte Anliegen zuerst, ihre Auszeichnung folgt im selben Durchgang.
        if(Chronicle.Award(S).Count>0){story|=ReviewStory();Revision++;}  // ↳ Neues Ansehen kann ein Anliegen erfüllen.
        else if(story)Revision++;  // ↳ Auch ein erfülltes Anliegen ohne Auszeichnung ändert die Ansicht.
    }  // ↳ Ende von ReviewHonours
    // A farm saved by an earlier version may already prove tiers that this catalogue adds.
    // They are entered under the day of loading, before the notices start to compare.
    void AdoptCatalogue(){  // ↳ Definiert die Aktion AdoptCatalogue
        var book=Annals;  // ↳ Initialisiert book mit Annals
        if(book.Seen>=HonourBook.All.Count)return;  // ↳ Beendet den Aufruf, falls book.Seen>=HonourBook.All.Count
        Chronicle.Award(S,book.Seen);  // ↳ Ruft Chronicle.Award auf
        book.Known=HonourBook.All.Count;  // ↳ Setzt book.Known auf HonourBook.All.Count
        Revision++;  // ↳ Erhöht Revision um eins
    }  // ↳ Ende von AdoptCatalogue
    void ReviewChanges(){  // ↳ Definiert die Aktion ReviewChanges
        if(reviewed==Revision)return;  // ↳ Beendet den Aufruf, falls reviewed==Revision
        ReviewHonours();  // ↳ Ruft ReviewHonours auf
        reviewed=Revision;  // ↳ Setzt reviewed auf Revision
    }  // ↳ Ende von ReviewChanges
    void ChronicleNight(Chronicle book,Report report){  // ↳ Definiert die Aktion ChronicleNight
        book.Prime+=report.Log.Grades[2];  // ↳ Ergänzt book.Prime um report.Log.Grades[2]
        book.Jars+=report.Log.Made.Values.Sum();  // ↳ Ergänzt book.Jars um report.Log.Made.Values.Sum()
        book.Note(report);  // ↳ Ruft book.Note mit report auf
        int year=Chronicle.YearOf(F,report.Day);  // ↳ Initialisiert year mit Chronicle.YearOf(F,report.Day)
        if(year!=F.Year&&book.Years.All(p=>p.Year!=year)&&Chronicle.Page(F,year) is {} page)book.Bind(page,F);  // ↳ Ruft book.Bind auf, falls year!=F.Year&&book.Years.All(p=>p.Year!…
        if(year!=F.Year&&!HelpState.GoalHidden){  // ↳ Nur die echte Nacht zum nächsten Frühjahr löst den Gruß aus, niemals Laden oder Lesen.
            foreach(var meal in InnMenu().Where(x=>Chronicle.YearOf(F,x.SecondDay)==year)){  // ↳ Jede im abgelaufenen Jahr aufgenommene Suppe bekommt genau einen Gruß.
                AddNotice($"Speisekarte · Linie {meal.Line} · {Content.Buyers["inn"].Name} fragt, ob du „{meal.FinishedName}“ wieder anbaust. Die Suppe bleibt auf der Karte.",BulletinKind.Honour,path:"chronicle");  // ↳ Berücksichtigt stumme Meldungen und lässt das angeheftete Ziel unangetastet.
            }  // ↳ Ende der einmaligen Erinnerung.
        }  // ↳ Ende des Frühlingsgrußes.
        StoryNight();  // ↳ Talgeschichte: Anliegen eintragen, Kapitel schließen und das nächste öffnen.
        AlbumNight(book,report.Day);  // ↳ Sammelbuch: Nachtrag aus Erntebuch und Lager, dann die Meldung zu allem, was heute neu dazukam (BP-090.05).
        Chronicle.Award(S);  // ↳ Ruft Chronicle.Award mit S auf
    }  // ↳ Ende von ChronicleNight
}  // ↳ Ende von Valley
