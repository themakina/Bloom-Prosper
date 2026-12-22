using Bloom;  // ↳ Nutzt Meldungen des Kerns.
namespace Tal;  // ↳ Gehört zum Spielkern des Tals.

// BP-093.03 · Geschichte der Region. Orte aus der Geschichte des Tals liegen im Talwald und am Talbach. Ein
// Streifzug entdeckt höchstens einen davon: den ersten noch unentdeckten Ort seines Ziels, dessen Jahreszeit passt
// und dessen Zahl an Streifzügen erreicht ist. Das folgt fest aus dem Spielstand und verbraucht keinen Zufallszug.
// Jeder Ort bleibt, wo er ist, und gehört seinem Eigentümer: kein Lager, kein Verkauf, kein Geld. Der Spielstand
// hält nur Schlüssel und Tag im Buch des Umlands. Die Hofchronik zeigt jeden Ort, die Wertung Heimatkunde zählt ihn.
// BP-093.04 · Der Talhang bringt drei weitere Orte: die Aussichtsbank, die Mauern des alten Weinbergs und ein Hügelgrab.

// Ein Ort aus der Geschichte der Region: Ziel des Streifzugs, Jahreszeiten, in denen er zu sehen ist, Zahl der
// Streifzüge bis zur Entdeckung, Eigentümer im Genitiv, Zustand, Kurzfassung für die Hofchronik und Text fürs Fenster.
public sealed record RegionFind(string Key,string Name,string Place,int[] Seasons,int Trips,string Keeper,string State,string Brief,string Story)  // ↳ Feste Angaben je Ort.
{  // ↳ Beginn von RegionFind
    public string There=>Outskirts.Place(Place)!.There;  // ↳ „im Talwald“ oder „am Talbach“.
    public string Where=>Outskirts.Place(Place)!.Where;  // ↳ „Im Talwald“, „Am Talbach“ oder „Am Talhang“ am Satzanfang.
    public string Owner=>$"Eigentum {Keeper}, {State}";  // ↳ Eigentümer und Zustand in einer Angabe, etwa „Eigentum der Gemeinde, moosbewachsen“.
}  // ↳ Ende von RegionFind

// Feste Daten der Geschichte der Region, je Ort in der Reihenfolge ihrer Entdeckung.
public static class RegionHistory  // ↳ Katalog der historischen Orte.
{  // ↳ Beginn von RegionHistory
    public const string Kind="Heimatkunde";  // ↳ Art der Zeile in der Hofchronik, zugleich Name der Wertung.
    public const string Path="umland";  // ↳ Weg der Meldung in der Hofpost zum Fenster „Umland“.
    public static readonly RegionFind[] Finds=[  // ↳ Je vier Orte im Talwald und am Talbach, drei am Talhang, nach steigender Schwelle.
        new("flurkreuz","Flurkreuz am Waldrand",Outskirts.Forest,[0,1,2,3],1,"der Kirchengemeinde","verwittert",  // ↳ Schon beim ersten Streifzug in den Wald.
            "Holzkreuz von 1911 nach einer guten Ernte",  // ↳ Kurzfassung für die Hofchronik.
            "Ein hölzernes Feldkreuz von 1911, gestiftet nach einer guten Ernte. Bis heute stellt jemand frische Blumen davor."),  // ↳ Text im Fenster.
        new("aussichtsbank","Aussichtsbank von 1902",Outskirts.Hill,[0,1,2,3],1,"des Verschönerungsvereins","gepflegt",  // ↳ Schon beim ersten Gang auf den Hang (BP-093.04).
            "Bank mit Blick über das ganze Tal",  // ↳ Kurzfassung für die Hofchronik.
            "Der Verschönerungsverein stellte die Bank 1902 auf. Von hier sieht man Hof, Dorf und Auensee, bei klarer Luft bis zu den Bergen."),  // ↳ Text im Fenster.
        new("hochwassermarke","Hochwassermarke von 1909",Outskirts.Brook,[0,1,2,3],2,"des Wasserverbands","eingemeißelt",  // ↳ Ab dem zweiten Streifzug.
            "Uferfels mit dem Hochwasserpegel von 1909",  // ↳ Kurzfassung für die Hofchronik.
            "Eine Linie am Uferfels zeigt, wie hoch der Auensee im Frühjahr 1909 stand. Danach baute das Dorf seine Häuser höher am Hang."),  // ↳ Text im Fenster.
        new("koehlerplatz","Köhlerplatz",Outskirts.Forest,[0,1,2,3],4,"des Forsts","überwachsen",  // ↳ Ab dem vierten Streifzug.
            "Holzkohle für die alte Dorfschmiede",  // ↳ Kurzfassung für die Hofchronik.
            "Ein runder Platz mit schwarzer Erde zwischen den Buchen. Hier brannten Köhler früher Holzkohle für die Schmiede im Dorf."),  // ↳ Text im Fenster.
        new("muehlenstelle","Alte Mühlenstelle",Outskirts.Brook,[0,1,2,3],5,"der Gemeinde","nur Mauerreste",  // ↳ Ab dem fünften Streifzug.
            "erste Mühle des Tals vor dem Umzug ins Dorf",  // ↳ Kurzfassung für die Hofchronik.
            "Mauerreste und ein zugewachsener Graben zeigen, wo die erste Mühle des Tals stand. Später zog sie ins Dorf, wo heute Johann mahlt."),  // ↳ Text im Fenster.
        new("weinbergmauern","Alte Weinbergmauern",Outskirts.Hill,[0,1,2,3],6,"der Gemeinde","teils eingestürzt",  // ↳ Ab dem sechsten Streifzug.
            "Trockenmauern vom Weinbau bis 1890",  // ↳ Kurzfassung für die Hofchronik.
            "Bis 1890 wuchs am Südhang Wein. Nach der Reblaus gaben die Winzer auf, in den Trockenmauern wohnen heute Eidechsen."),  // ↳ Text im Fenster.
        new("grenzstein","Grenzstein von 1784",Outskirts.Forest,[3,0],7,"der Gemeinde","moosbewachsen",  // ↳ Nur ohne Laub im Winter und Frühling zu sehen.
            "Grenze des Gemeindewalds seit 1784",  // ↳ Kurzfassung für die Hofchronik.
            "Ein Stein mit zwei eingehauenen Buchstaben trennt seit 1784 den Gemeindewald vom Nachbarwald. Ohne Laub ist er gut zu sehen."),  // ↳ Text im Fenster.
        new("furt","Furt mit Trittsteinen",Outskirts.Brook,[1,2],8,"der Gemeinde","meist überspült",  // ↳ Nur bei niedrigem Wasser im Sommer und Herbst.
            "alter Viehtrieb zur Sommerweide",  // ↳ Kurzfassung für die Hofchronik.
            "Bei niedrigem Wasser tauchen flache Steine auf. Über diese Furt trieben Hirten früher ihr Vieh zur Sommerweide."),  // ↳ Text im Fenster.
        new("huegelgrab","Hügelgrab am Kamm",Outskirts.Hill,[3,0],9,"des Landes","unter Denkmalschutz",  // ↳ Nur ohne hohes Gras im Winter und Frühling zu sehen.
            "Grabhügel aus der Bronzezeit",  // ↳ Kurzfassung für die Hofchronik.
            "Ein flacher Hügel unter alten Eichen. Bei einer Grabung 1936 kam Bronzeschmuck zutage, er liegt heute im Museum der Kreisstadt."),  // ↳ Text im Fenster.
        new("hohlweg","Hohlweg der Salzfuhren",Outskirts.Forest,[2,3],10,"der Gemeinde","tief eingeschnitten",  // ↳ Im Herbst und Winter, wenn der Farn liegt.
            "Weg der Fuhrleute mit Salz und Leinen",  // ↳ Kurzfassung für die Hofchronik.
            "Ein alter Weg zieht tief eingeschnitten den Hang hinauf. Fuhrleute brachten hier einst Salz und Leinen über den Pass."),  // ↳ Text im Fenster.
        new("fischerhuette","Reste der Fischerhütte",Outskirts.Brook,[0,1,2,3],12,"des Fischereivereins","verfallen",  // ↳ Nach vielen Streifzügen.
            "Barsche für das Gasthaus bis 1950",  // ↳ Kurzfassung für die Hofchronik.
            "Ein paar Pfähle im Schilf und ein rostiger Reusenring. Hier fing eine Fischerfamilie bis 1950 Barsche für das Gasthaus."),  // ↳ Text im Fenster.
    ];  // ↳ Ende von Finds
    static readonly Dictionary<string,RegionFind> byKey=Check().ToDictionary(r=>r.Key);  // ↳ Schneller Zugriff für Ladeprüfung und Chronik, nach der Startprüfung.
    public static RegionFind? Find(string key)=>byKey.GetValueOrDefault(key);  // ↳ Ort oder null.
    // Startprüfung der festen Daten: eindeutige Schlüssel, bekannter Ort, gültige Jahreszeiten und steigende Schwellen je Ort.
    static RegionFind[] Check(){  // ↳ Ein Fehler in den Daten fällt beim Start auf, nicht erst im Spiel.
        foreach(var r in Finds)  // ↳ Jeder Ort für sich.
            if(Outskirts.Place(r.Place)==null||r.Seasons.Length is <1 or >4||r.Seasons.Any(i=>i is <0 or >3)||r.Trips<1||  // ↳ Ort, Jahreszeiten und Schwelle.
               Finds.Count(o=>o.Key==r.Key)!=1||Finds.TakeWhile(o=>o!=r).Any(o=>o.Place==r.Place&&o.Trips>=r.Trips)||  // ↳ Eindeutig und je Ort in steigender Folge.
               r.Brief.Length>48||r.Story.Length>150||r.Name.Length>26)  // ↳ Passt in Chronikzeile und Fenster.
                throw new InvalidDataException("Geschichte der Region · ungültiger Ort "+r.Key);  // ↳ Abbruch beim Start.
        return Finds;  // ↳ Geprüfte Daten.
    }  // ↳ Ende von Check
    // Hinweis auf einen noch unentdeckten Ort, etwa „Im Talwald   ·   im Winter und Frühling“. Er verrät weder Namen noch Tag.
    public static string Hint(RegionFind r)=>Outskirts.Place(r.Place)!.Short+"   ·   "+(r.Seasons.Length<4?  // ↳ Ort und Jahreszeit oder Erfahrung.
        "nur im "+string.Join(" und ",r.Seasons.Select(i=>Valley.Content.Seasons[i])):r.Trips<=2?"bei den ersten Streifzügen":r.Trips<=6?"nach einigen Streifzügen":"nach vielen Streifzügen");  // ↳ Je Jahreszeit oder nach Zahl der Streifzüge.
    // Ladeprüfung: nur bekannte Orte, je an einem schon besuchten Ziel, entdeckt zwischen erstem Streifzug und heute,
    // höchstens einer je Streifzug und nie vor der verlangten Zahl an Streifzügen.
    internal static bool Valid(OutskirtsBook b,Farm f)=>b.Lore==null||b.Lore.Count>=1&&b.Lore.Count<=b.Trips&&  // ↳ Höchstens ein Ort je Streifzug.
        b.Lore.All(e=>Find(e.Key) is {} r&&r.Trips<=b.Trips&&b.Visited.ContainsKey(r.Place)&&e.Value>=b.Since&&e.Value<=f.Day);  // ↳ Ziel besucht, Tag im gültigen Bereich.
}  // ↳ Ende von RegionHistory

public sealed partial class Valley  // ↳ Erweitert das Tal um die Geschichte der Region.
{  // ↳ Beginn von Valley
    // Entdeckte Orte mit ihrem Tag, in der Reihenfolge des Katalogs.
    public IReadOnlyList<(RegionFind Find,int Day)> RegionFound()=>  // ↳ Für Fenster, Chronik und Proben.
        RegionHistory.Finds.Where(r=>S.Outskirts?.Lore?.ContainsKey(r.Key)==true).Select(r=>(r,S.Outskirts!.Lore![r.Key])).ToArray();  // ↳ Leer bis zum ersten Fund.
    // Ort, den ein Streifzug an diesem Ziel heute entdeckt, oder null. trips zählt den laufenden Streifzug mit.
    internal RegionFind? RegionDue(string place,int trips)=>Array.Find(RegionHistory.Finds,r=>r.Place==place&&  // ↳ Erster passender Ort im Katalog.
        r.Seasons.Contains(F.Season)&&trips>=r.Trips&&S.Outskirts?.Lore?.ContainsKey(r.Key)!=true);  // ↳ Jahreszeit, Erfahrung und noch nicht entdeckt.
    // Trägt den Ort ins Buch des Umlands ein und meldet ihn in der Hofpost. Aufruf nur aus FinishForay.
    string Discover(OutskirtsBook book,string place){  // ↳ Liefert den Zusatz für die Rückmeldung des Streifzugs.
        if(RegionDue(place,book.Trips) is not {} r)return "";  // ↳ Heute nichts Neues.
        (book.Lore??=[])[r.Key]=F.Day;  // ↳ Schlüssel und Tag. Nach dem Laden steht der Ort schon im Buch und zählt nicht doppelt.
        AddNotice($"Geschichte der Region   ·   {r.Where} entdeckt: {r.Name}. {r.Owner}. Eingetragen in der Hofchronik.",  // ↳ Meldung mit Eigentümer und Zustand.
            BulletinKind.Farm,0,RegionHistory.Path);  // ↳ Hofpost ohne Ort auf dem Hof, mit Weg zum Fenster „Umland“.
        return $"   ·   Entdeckt: {r.Name}";  // ↳ Zusatz für die Rückmeldung.
    }  // ↳ Ende von Discover
    // Zeilen der Hofchronik, je entdecktem Ort eine mit Ziel, Kurzfassung, Eigentümer und Zustand.
    IEnumerable<ChronicleLine> RegionLines(Func<int,int> year)=>RegionFound().Select(e=>new ChronicleLine(e.Day,year(e.Day),RegionHistory.Kind,e.Find.Name,  // ↳ Titel ist der Name des Orts.
        $"{e.Find.Where} · {e.Find.Brief} · {e.Find.Owner}.",0));  // ↳ Eine Zeile, die in die Chronik passt.
}  // ↳ Ende von Valley
