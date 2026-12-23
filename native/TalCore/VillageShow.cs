using System.Text.Json.Serialization;  // ↳ Importiert System.Text.Json.Serialization
using Bloom;  // ↳ Importiert Bloom
using static Bloom.Result;  // ↳ Importiert Bloom.Result
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Die Dorfschau schließt jede Jahreszeit. Ein Stück aus einer eigenen, lückenlos belegten Charge wird nach festen
// Punkten gewertet, nie nach Zufall. Medaille, Siegel und Rekord hängen nur an diesen Punkten. Die Leute aus dem Dorf
// (BP-094.21, ShowEntrants.cs) bestimmen nur Platz und Sonderpreis. Den Platz nennen die Hofpost und die Unterseite
// Mitbewerber. Die Rückmeldung beim Einreichen bleibt wie bisher, so behält ihre Zeile im Tagebuch des Hofbuchs die
// volle Schrift (Regel „Kleinstschrift“, BP-105.06). Das Stück verlässt das Lager, die Wertung steht einmal in der
// Hofchronik und bringt kein Geld.
public sealed record InnInvitation(int Line,int ShowDay,int Origin,int Accepted=0,int Declined=0,int Until=0){  // ↳ Ein eigener Schauposten begründet höchstens eine Einladung je Linie.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int FirstDay {get;init;}  // ↳ Ein bisher nicht belieferter Brief bleibt beim Speichern bytegleich.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int SecondDay {get;init;}  // ↳ Ein zweiter Spieltag schließt die Lieferung ab.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string? FinishedName {get;init;}  // ↳ Der Sortenname am zweiten Übergabetag bleibt auch nach einer Umbenennung erhalten.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int RepeatDay {get;init;}  // ↳ Ohne bezahlte Folgeernte bleibt der bisherige Brief unverändert.
    [JsonIgnore] public string Dish=>$"Erbsensuppe aus deiner Sorte {FinishedName}";  // ↳ Die Speisekarte zeigt den historischen Namen statt eines neuen Warenpostens.
    [JsonIgnore] public int Days=>SecondDay>0?2:FirstDay>0?1:0;  // ↳ Keine eigene veränderliche Zählung neben den beiden Belegtagen.
    [JsonIgnore] public bool Pending=>Accepted==0&&Declined==0;  // ↳ Ohne Entscheidung läuft noch keine Frist.
    public bool Active(int day)=>Accepted>0&&day>=Accepted&&day<=Until;  // ↳ Der letzte Saisontag zählt vollständig mit.
    public long RepeatUntil(Farm farm)=>SecondDay>0&&FinishedName!=null&&farm.Options.Length is 7 or 14 or 28  // ↳ Nur ein abgeschlossenes Gericht erhält eine eigene Frist im Hofkalender.
        ?(4L*Chronicle.YearOf(farm,SecondDay)+2)*farm.Options.Length:0;  // ↳ Nach dem Abschlussjahr folgen zwei weitere Jahreszeiten bis zum letzten Sommertag.
    bool InRepeatSeason(Farm farm,int day){  // ↳ Vorschau und Speicherprüfung verwenden dieselbe Frist im Folgejahr.
        long end=RepeatUntil(farm);  // ↳ Ausgangspunkt ist der zweite Liefertag, unabhängig von der heutigen Saat und späteren Umbenennungen.
        return end>0&&day>end-2L*farm.Options.Length&&day<=end;  // ↳ Das ganze Frühjahr und der ganze Sommer des unmittelbar folgenden Jahres zählen.
    }  // ↳ Spätere Jahreswechsel eröffnen keine weitere Bestellung.
    public bool RepeatOpen(Farm farm)=>RepeatDay==0&&InRepeatSeason(farm,farm.Day);  // ↳ Die erste passende Übergabe schließt die Nachfrage, auch bei verborgenem Gruß.
    internal static int End(int day,int length){  // ↳ Die erste vollständige geeignete Jahreszeit beginnt frühestens am Tag der Annahme.
        if(day<1||length is not (7 or 14 or 28))return 0;  // ↳ Rechnet nur mit unterstützten Kalendern.
        long block=((long)day+length-2)/length;  // ↳ Am ersten Tag darf die laufende Saison zählen, danach erst die nächste.
        for(int i=0;i<4;i++,block++){  // ↳ Ein Hofjahr reicht für die Suche nach der nächsten Erbsensaison.
            if(!ShowBook.InSeason("pea",(int)(block%4)))continue;  // ↳ Verwendet dieselben Saisondaten wie die Jury.
            long last=(block+1)*length;  // ↳ Die Berechnung darf am Ende des Kalenders nicht überlaufen.
            return last<=int.MaxValue?(int)last:0;  // ↳ Eine nicht darstellbare Frist kann nicht angenommen werden.
        }  // ↳ Ende der Kalendersuche.
        return 0;  // ↳ Ohne geeignete Saison entsteht keine Frist.
    }  // ↳ Ende der Fristberechnung.
    internal static bool Valid(Farm farm,Chronicle book){  // ↳ Nur die Einladung selbst ist neu, der Schaubefund bleibt der Herkunftsnachweis.
        if(book.Invitations is not {} rows)return true;  // ↳ Auch ein alter Hof mit früheren Erbsenwertungen bleibt ohne Rückwirkung gültig.
        if(rows.Count==0||rows.Count>SeedBank.Room||rows.Count>book.Judged.Count)return false;  // ↳ Die Liste entsteht erst bei der ersten geeigneten Einreichung.
        int last=0;HashSet<int> seen=[];  // ↳ Schautage sind geordnet und eine Linie kommt nur einmal vor.
        foreach(var item in rows){  // ↳ Prüft offene, abgelehnte und angenommene Einladungen gemeinsam.
            if(item==null||item.Line<=0||!seen.Add(item.Line)||item.ShowDay<=last||item.ShowDay>farm.Day)return false;  // ↳ Eine Klasse kann nicht zwei Einladungen am gleichen Tag auslösen.
            if(!book.Judged.Any(e=>e.Day==item.ShowDay&&e.Class=="frucht"&&e.Item=="pea"&&e.Line==item.Line&&e.Lot==item.Origin))return false;  // ↳ Keine fremde Linie oder bloße Anzeige ohne Einreichung.
            if(item.Accepted!=0){  // ↳ Das gespeicherte Ende muss exakt zum Tag der Annahme passen.
                if(item.Declined!=0||item.Accepted<item.ShowDay||item.Accepted>farm.Day||item.Until<=0||item.Until!=End(item.Accepted,farm.Options.Length))return false;  // ↳ Eine Verlängerung oder doppelte Entscheidung ist ausgeschlossen.
            }else if(item.Until!=0||item.Declined!=0&&(item.Declined<item.ShowDay||item.Declined>farm.Day))return false;  // ↳ Auch eine Ablehnung hat einen echten Entscheidungstag.
            if(item.FirstDay!=0&&(!item.Active(item.FirstDay)||item.FirstDay>farm.Day))return false;  // ↳ Ein Beitrag setzt einen aktiven Brief und einen erreichten Spieltag voraus.
            if(item.SecondDay!=0&&(item.FirstDay==0||item.SecondDay<=item.FirstDay||!item.Active(item.SecondDay)||item.SecondDay>farm.Day))return false;  // ↳ Eine weitere Fahrt am selben Tag zählt nicht.
            if((item.SecondDay!=0)!=(item.FinishedName!=null))return false;  // ↳ Nur der zweite bestätigte Liefertag erzeugt den dauerhaften Karteneintrag und verlangt dessen Namen.
            if(item.RepeatDay!=0&&(item.RepeatDay>farm.Day||!item.InRepeatSeason(farm,item.RepeatDay)))return false;  // ↳ Eine gespeicherte Folgeernte braucht ein Gericht und einen bereits erreichten Tag im Folgefenster.
            if(item.FinishedName is {} name&&(name.Length<2||Valley.CleanName(name)!=name))return false;  // ↳ Der Name bei Abschluss bleibt auch nach einer späteren Umbenennung der Sorte gültig.
            last=item.ShowDay;  // ↳ Lässt ältere Schauen ohne Einladung unverändert.
        }  // ↳ Ende der Einträge.
        return true;  // ↳ Sämtliche Fristen und Bezüge passen.
    }  // ↳ Ende der Speicherprüfung.
}  // ↳ Ende des dauerhaften Einladungseintrags.
public sealed record InnPreview(InnInvitation Entry,int Day,int Until,string Name,string Advice);  // ↳ Vor der Entscheidung zeigt das Fenster genau die später geprüften Daten.
public sealed record ShowClass(string Key,string Name,string[] Items);  // ↳ Definiert den Datensatz ShowClass
public sealed record ShowEntry(int Day,string Class,string Item,int Grade,int Fresh,int Lot)  // ↳ Definiert den Datensatz ShowEntry
{  // ↳ Beginn von ShowEntry
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string? Cultivar {get;init;}  // ↳ Definiert die Eigenschaft Cultivar vom Typ string?
    // The named farm variety the piece was grown from. A named line never leaves the
    // breeding book and never loses its name, so the entry can always be compared with it.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Line {get;init;}  // ↳ Definiert die Eigenschaft Line vom Typ int
    // Whether the product was in season at that show. The jury's finding is written with the
    // entry, so a later change of a growing calendar never rewrites a medal.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public bool Season {get;init;}  // ↳ Definiert die Eigenschaft Season vom Typ bool
}  // ↳ Ende von ShowEntry
public readonly record struct ShowScore(int Grade,int Fresh,bool Season,bool Named)  // ↳ Definiert den Datensatz ShowScore
{  // ↳ Beginn von ShowScore
    public const int Bronze=55,Silver=70,Gold=85,SeasonBonus=10,NameBonus=5,FreshLimit=30;  // ↳ Legt Bronze, Silver, Gold, SeasonBonus, NameBonus, FreshLimit vom Typ int an
    public static readonly int[] GradePoints=[25,40,55];  // ↳ Initialisiert GradePoints mit [25,40,55]
    public int Quality=>GradePoints[Grade];  // ↳ Quality liefert GradePoints[Grade]
    // A third of the freshness in percent: the first tenth of the shelf life scores in full.
    public int Freshness=>Math.Min(FreshLimit,Fresh/3);  // ↳ Freshness liefert den kleineren Wert aus (FreshLimit,Fresh/3)
    public int Total=>Quality+Freshness+(Season?SeasonBonus:0)+(Named?NameBonus:0);  // ↳ Total liefert Quality+Freshness+(Season?SeasonBonus:0)+…
    public int Medal=>Total>=Gold?3:Total>=Silver?2:Total>=Bronze?1:0;  // ↳ Medal liefert je nach Total>=Gold entweder 3 oder Total>=Silver?2:T…
}  // ↳ Ende von ShowScore
public sealed record ShowCandidate(Lot Lot,ShowScore Score,string Blocked)  // ↳ Definiert den Datensatz ShowCandidate
{  // ↳ Beginn von ShowCandidate
    public bool Ready=>Blocked=="";  // ↳ Ready liefert Blocked==""
}  // ↳ Ende von ShowCandidate
// A medal marks the product from the day after the show until the same show returns
// one farm year later. Within a day a seal never changes, so no agreed price can shift.
public sealed record ShowSeal(string Item,int Medal,int Until);  // ↳ Definiert den Datensatz ShowSeal
public sealed record MedalCount(int Gold,int Silver,int Bronze,int Entries)  // ↳ Definiert den Datensatz MedalCount
{  // ↳ Beginn von MedalCount
    public int Medals=>Gold+Silver+Bronze;  // ↳ Medals liefert Gold+Silver+Bronze
}  // ↳ Ende von MedalCount

public static class ShowBook  // ↳ Definiert die Klasse ShowBook
{  // ↳ Beginn von ShowBook
    public static readonly string[] Medals=["Teilnahme","Bronze","Silber","Gold"];  // ↳ Initialisiert Medals mit ["Teilnahme","Bronze","Silber","Gold"]
    public static readonly string[] Names=["Frühjahrsschau","Sommerschau","Erntedankschau","Winterschau"];  // ↳ Initialisiert Names mit ["Frühjahrsschau","Sommerschau"…
    // Most products that can count for the distinction of sealed products at one time.
    public const int SealLimit=12;  // ↳ Initialisiert SealLimit mit 12
    public static readonly IReadOnlyList<ShowClass> Classes=[  // ↳ Initialisiert Classes mit [ new("wurzel","Wurzeln und Knollen",…
        new("wurzel","Wurzeln und Knollen",["radish","carrot","beet","kohlrabi","potato","celery","fennel","onion","garlic","parsnip","scorzonera"]),  // ↳ Pastinake und Schwarzwurzel zeigen sich bei den Wurzeln.
        new("blatt","Blattgemüse",["lettuce","chard","spinach","kale","lambslettuce","broccoli","romanesco","oilradish","leek","radicchio"]),  // ↳ Ergänzt das Feld Classes. Romanesco und Ölrettich zählen als Kohlgemüse zu den Blättern, Lauch und Radicchio zeigen sich ebenfalls hier.
        new("frucht","Fruchtgemüse und Hülsen",["tomato","pumpkin","zucchini","pea","bean","cucumber","broadbean","paprika","chili","aubergine","marone"]),  // ↳ Ergänzt das Feld Classes. Maronenpilze aus dem Talwald zeigen sich als Fruchtkörper hier (BP-093.01).
        new("kraut","Kräuter und Blüten",["lavender","sunflower","basil","chive","parsley","mint","phacelia","rose","lily","zinnia","cosmos",Valley.Wildflower,"baerlauch","loewenzahn","holunderbluete"]),  // ↳ Ergänzt das Feld Classes. Phacelia kommt mit ihren Blüten in diese Klasse, Bärlauch aus dem Talwald sowie Löwenzahn und Holunderblüten vom Talhang zu den Kräutern.
        new("obst","Obst und Beeren",["apple","berry","watermelon","quince","plum","apricot","peach","pomegranate","pear","cherry","heidelbeere","schlehe","holunderbeere","hagebutte"]),  // ↳ Ergänzt das Feld Classes. Heidelbeeren und Schlehen aus dem Talwald, Holunderbeeren und Hagebutten vom Talhang zählen zu den Beeren.
        new("tier","Stall, Teich und Bienen",["egg","carp","tench","honig","wachs","kerze","milch","kaese","joghurt","wolle","garn",..Outskirts.Goods.Where(g=>g.Place==Outskirts.Brook).Select(g=>g.Key),..Smokery.Goods.Select(g=>g.Key),Pasture.CowMilk]),  // ↳ Eier, Fische, Honig, Wachs und Kerzen vom Bienenstand, Milch, Käse, Joghurt, Wolle und Garn aus dem Offenstall, alle Fischarten aus Talbach und Auensee (BP-047.14), die Räucherfische (BP-047.13) und hinten die Kuhmilch der Rinder (BP-051.03) teilen sich eine Klasse.
        new("glas","Eingemachtes",Valley.Content.Goods.Keys.Where(Valley.Content.Recipe).ToArray())  // ↳ Ergänzt das Feld Classes
    ];  // ↳ Ergänzt das Feld Classes
    static readonly Dictionary<string,ShowClass> byKey=Classes.ToDictionary(c=>c.Key);  // ↳ Initialisiert byKey mit Classes.ToDictionary(c=>c.Key)
    static readonly Dictionary<string,ShowClass> byItem=Classes.SelectMany(c=>c.Items.Select(k=>(k,c))).ToDictionary(x=>x.k,x=>x.c);  // ↳ Initialisiert byItem mit Classes.SelectMany(c=>c.Items.Select(k=>(k…
    public static ShowClass? Class(string? key)=>key!=null&&byKey.TryGetValue(key,out var c)?c:null;  // ↳ Class liefert je nach key!=null&&byKey… entweder c oder null
    public static ShowClass? ClassOf(string? item)=>item!=null&&byItem.TryGetValue(item,out var c)?c:null;  // ↳ ClassOf liefert je nach item!=null&&byItem… entweder c oder null
    // The show is held on the last day of a season.
    public static bool Held(int day,int length)=>day>0&&day%length==0;  // ↳ Held liefert day>0&&day%length==0
    public static int Season(int day,int length)=>(day-1)/length%4;  // ↳ Season liefert (day-1)/length%4
    public static bool InSeason(string item,int season)=>Valley.Content.Goods[item].Season.Contains(season);  // ↳ InSeason liefert Valley.Content.Goods[item].Season.Contains…
    public static ShowScore Score(ShowEntry e)=>new(e.Grade,e.Fresh,e.Season,e.Cultivar!=null||e.Line!=0);  // ↳ Score liefert eine neue Instanz mit (e.Grade,e.Fresh,e.Season,e.Cultivar!…
    // The same products as in the stock: only apples and what is cooked from them carry a variety.
    static bool Named(string item,string cultivar)=>Valley.Library.Varieties.ContainsKey(cultivar)&&  // ↳ Named liefert Valley.Library.Varieties.ContainsKey…
        (Valley.TreeFruitKey(item)||Valley.Library.Recipes.ContainsKey(item));  // ↳ Ergänzt die Deklaration von Named
    // A farm variety counts from the day it was named, for the crop it was bred from.
    static bool Bred(State s,ShowEntry e)=>e.Line>0&&e.Cultivar==null&&  // ↳ Bred liefert e.Line>0&&e.Cultivar==null&& s.Diary?…
        s.Diary?.Bank?.Lines.Find(l=>l.Id==e.Line) is {Founder:false,Name:not null} line&&line.Crop==e.Item&&line.NamedOn<=e.Day;  // ↳ Ergänzt die Deklaration von Bred
    internal static int Sum(Chronicle c,int day)=>c.Judged.Where(e=>e.Day==day).Sum(e=>Score(e).Total);  // ↳ Sum liefert die Summe für c.Judged.Where(e=>e.Day==day)
    internal static int Count(Chronicle? c,int medal)=>c?.Judged.Count(e=>Score(e).Medal>=medal)??0;  // ↳ Count liefert c?.Judged.Count(e… oder ersatzweise 0
    internal static int GoldClasses(Chronicle? c)=>c?.Judged.Where(e=>Score(e).Medal==3).Select(e=>e.Class).Distinct().Count()??0;  // ↳ GoldClasses liefert c?.Judged.Where(e… oder ersatzweise 0
    // Newest first, so an equal medal keeps the later end.
    internal static IEnumerable<ShowSeal> Seals(Chronicle? c,int day,int length){  // ↳ Definiert Seals mit Rückgabetyp IEnumerable<ShowSeal>
        if(c?.Shows is not {} shows)yield break;  // ↳ Beendet die Folge, falls c?.Shows is not {} shows
        int span=4*length;  // ↳ Initialisiert span mit 4*length
        Dictionary<string,ShowSeal> best=[];  // ↳ Initialisiert best mit []
        for(int i=shows.Count-1;i>=0&&shows[i].Day+span>=day;i--){  // ↳ Wiederholt den Schritt, solange i>=0&&shows[i].Day+span>=day
            var e=shows[i];  // ↳ Initialisiert e mit shows[i]
            if(e.Day>=day)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls e.Day>=day
            int medal=Score(e).Medal;  // ↳ Initialisiert medal mit Score(e).Medal
            if(medal>(best.GetValueOrDefault(e.Item)?.Medal??0))best[e.Item]=new(e.Item,medal,e.Day+span);  // ↳ Setzt best[e.Item] auf eine neue Instanz mit (e.Item,medal,e.Day+span), falls medal>(best.GetValueOrDefault(e.Item)?…
        }  // ↳ Ende von Zählschleife
        foreach(var seal in best.Values)yield return seal;  // ↳ Verarbeitet jedes seal aus best.Values
    }  // ↳ Ende von Seals

    // Entries are written in order, one per class and show, on the day of the show.
    // Each rule follows from that, so honest play can never fail here.
    internal static bool Valid(State s,Chronicle c){  // ↳ Definiert Valid mit Rückgabetyp bool
        var f=s.Farm;  // ↳ Initialisiert f mit s.Farm
        int length=f.Options.Length,last=0;  // ↳ Legt length, last vom Typ int an
        HashSet<string> seen=[];  // ↳ Initialisiert seen mit []
        // The list is created by the first entry and never emptied.
        if(c.Shows is {Count:0})return false;  // ↳ Liefert false, falls c.Shows is {Count:0}
        foreach(var e in c.Judged){  // ↳ Verarbeitet jedes e aus c.Judged
            if(e==null||e.Day<c.Since||e.Day>f.Day||e.Day<last||!Held(e.Day,length)||Class(e.Class) is not {} entered||  // ↳ Liefert false, falls e==null||e.Day<c.Since||e.Day>f.Day||e…
                e.Item==null||!entered.Items.Contains(e.Item)||e.Grade is <0 or >2||e.Fresh is <1 or >100||e.Lot<1||e.Lot>=f.Next||  // ↳ Verknüpft die Teilausdrücke mit ==
                e.Cultivar!=null&&!Named(e.Item,e.Cultivar)||e.Line!=0&&!Bred(s,e))return false;  // ↳ Verknüpft die Teilausdrücke mit &&
            if(e.Day!=last){seen.Clear();last=e.Day;}  // ↳ Führt den Zweig aus, wenn e.Day!=last
            if(!seen.Add(e.Class))return false;  // ↳ Liefert false, falls !seen.Add(e.Class)
        }  // ↳ Ende von Schleife über c.Judged
        // The record is the best total of one show and exists as soon as one piece was judged.
        if(c.Records.GetValueOrDefault("schau") is not {} mark)return c.Shows==null;  // ↳ Liefert c.Shows==null, falls c.Records.GetValueOrDefault("schau") is…
        return mark.Value==Sum(c,mark.Day)&&c.Judged.GroupBy(e=>e.Day).All(g=>g.Sum(e=>Score(e).Total)<=mark.Value);  // ↳ Liefert mark.Value==Sum(c,mark.Day)&&c.Judged…
    }  // ↳ Ende von Valid
}  // ↳ Ende von ShowBook

public sealed partial class Valley  // ↳ Definiert die Klasse Valley
{  // ↳ Beginn von Valley
    public IReadOnlyList<InnInvitation> InnLetters=>S.Chronicle?.Invitations??(IReadOnlyList<InnInvitation>)Array.Empty<InnInvitation>();  // ↳ Beim Lesen keine Chronik oder leere Liste anlegen.
    public InnInvitation? InnLetter(int line)=>S.Chronicle?.Invitations?.Find(x=>x.Line==line);  // ↳ Auch eine umbenannte Sorte bleibt dieselbe Linie.
    void InviteToInn(ShowEntry entry,Chronicle book){  // ↳ Nur die gerade erfolgreich abgegebene Ernte darf eine neue Einladung erzeugen.
        if(entry is not {Class:"frucht",Item:"pea",Line:>0}||InnLetter(entry.Line)!=null)return;  // ↳ Medaille, Güte und laufender Vertrag sind keine Voraussetzungen.
        (book.Invitations??=[]).Add(new(entry.Line,entry.Day,entry.Lot));  // ↳ Der Bezug gilt auch für eine inzwischen verbrauchte Teilcharge.
    }  // ↳ Ende der einmaligen Einladung.
    public IEnumerable<InnInvitation> InnMenu()=>InnLetters.Where(x=>x.FinishedName!=null).OrderByDescending(x=>x.SecondDay).ThenBy(x=>x.Line);  // ↳ Die Menüfolge hängt weder vom begrenzten Belegbuch noch von der heutigen Saat ab.
    public Shipment? InnRoute(int line)=>InnRoutes(line).FirstOrDefault();  // ↳ Für den bisherigen Vorschlag bleibt die älteste passende Charge vorn.
    public IReadOnlyList<Shipment> InnRoutes(int line){  // ↳ Der Brief zeigt die möglichen Startlager ohne eine Reservierung.
        if(InnLetter(line) is not {Days:<2} letter||!letter.Active(F.Day)||letter.FirstDay==F.Day)return [];  // ↳ Keine unnötige zweite Fahrt am selben Tag nahelegen.
        return InnPeaRoutes(line);  // ↳ Für den ersten Brief gilt weiterhin die vereinbarte Frist für zwei getrennte Tage.
    }  // ↳ Ende der Auswahl für den ursprünglichen Brief.
    public IReadOnlyList<Shipment> RepeatRoutes(int line)=>InnLetter(line)?.RepeatOpen(F)==true?InnPeaRoutes(line):[];  // ↳ Nur das passende Gericht kann im Folgejahr eine weitere Erbse anfragen.
    IReadOnlyList<Shipment> InnPeaRoutes(int line){  // ↳ Beide Anlässe verwenden dieselben freien Chargen und die normale Nachfrage des Gasthauses.
        int buyer=Buyers.Single(a=>AddressOf(a.Id).Kind=="inn").Id;  // ↳ Die Adresse verknüpft die Figur mit dem Betrieb unabhängig von beiden Namen.
        return S.Lots.Where(l=>l.K=="pea"&&l.Line==line&&(FreeForSale(l)>0||FreeCooled(l)>0))  // ↳ Es zählt nur die benannte Ernte, auch aus der Kühlzelle.
            .OrderBy(l=>l.Until).ThenBy(l=>l.Id)  // ↳ Die kürzeste Haltbarkeit hat Vorrang, bei Gleichstand die kleinere Nummer.
            .Select(l=>new Shipment(l.Store,Village,1,Lot:l.Id,Mask:1<<(buyer-2))).ToArray();  // ↳ Jede Fahrt bezeichnet eine Erbse genau einer Charge für das Gasthaus.
    }  // ↳ Der gewöhnliche Ladeschein prüft die gewählte Fahrt erneut.
    void CountInnDays(IEnumerable<(Lot lot,int n)> items){  // ↳ Der Aufrufer übergibt die vor dem Verbrauch festgehaltenen Chargen dieses Hauses.
        if(S.Chronicle?.Invitations is not {} records)return;  // ↳ Keine Anlage neuer Daten auf Höfen ohne Einladung.
        foreach(int line in items.Where(x=>x.n>0&&x.lot.K=="pea"&&x.lot.Line>0).Select(x=>x.lot.Line).Distinct()){  // ↳ Prüft gemischte Ladungen und mehrere Lose derselben Linie.
            int index=records.FindIndex(x=>x.Line==line);  // ↳ Aussehen, Güte und Sortenname ersetzen die Liniennummer nicht.
            if(index<0)continue;  // ↳ Ohne passenden Brief bleibt die Dorfrunde ein gewöhnlicher Verkauf.
            var entry=records[index];  // ↳ Ein bereits bestätigter Tag wird niemals verschoben.
            if(entry.RepeatOpen(F)){  // ↳ Die Dorfrunde hat die passende Erbse bereits am Gasthaus abgerechnet.
                records[index]=entry with{RepeatDay=F.Day};  // ↳ Nur den ersten Folgetag festhalten, ohne die Suppe oder ihre beiden Liefertage zu verändern.
                Revision++;continue;  // ↳ Die Auswahl sofort schließen, ohne erneut zu zahlen oder einen weiteren Brief auszulösen.
            }  // ↳ Weitere Verkäufe derselben Sorte bleiben gewöhnliche Lieferungen.
            if(!entry.Active(F.Day)||entry.FirstDay>=F.Day||entry.SecondDay!=0)continue;  // ↳ Nur ein weiterer echter Tag innerhalb der Frist ist möglich.
            records[index]=entry.FirstDay==0?entry with{FirstDay=F.Day}:entry with{SecondDay=F.Day,FinishedName=Line(line)!.Name};  // ↳ Hält den Namen genau einmal beim zweiten bestätigten Tag fest.
            Revision++;  // ↳ Der Brief zeigt den neuen Stand direkt nach der Übergabe an.
        }  // ↳ Ende der tatsächlich gelieferten Erbsenlinien.
    }  // ↳ Ende des Nachweises ohne weitere Zahlung.
    public InnPreview? PreviewInn(int line){  // ↳ Beurteilt die derzeitigen Möglichkeiten ohne Buchung oder Festlegung.
        if(InnLetter(line) is not {} entry||Line(line) is not {Founder:false,Crop:"pea",Name:{} name})return null;  // ↳ Kein Ersatz durch Handelssaat oder eine gleichnamige Linie.
        int end=entry.Pending?InnInvitation.End(F.Day,F.Options.Length):entry.Until;  // ↳ Späteres Ansehen verschiebt nie eine bereits angenommene Frist.
        string advice="";  // ↳ Der Hinweis verändert keine Aufträge oder Beetwahl.
        if(entry.Pending||entry.Active(F.Day)){  // ↳ Nach Ende oder Ablehnung wird keine Aussaat mehr nahegelegt.
            bool growing=BedsOf("pea",line).Any();  // ↳ Auch ohne übrige Saat kann diese Linie noch auf einem Beet stehen.
            int seed=FreeOf("pea",line);  // ↳ Wartende Aussaaten zählen nicht als freie Saat.
            bool empty=F.Tiles.Any(t=>t.Crop==""&&By(t.Id) is {Grows:true,Owner:0});  // ↳ Prüft den aktuellen Pflanzenbestand, ohne einen freien Arbeitsweg zu versprechen.
            advice=growing?"Diese Linie wächst bereits auf deinem Hof.":"Für diese Linie "+(seed==0?"ist keine freie Saat vorhanden.":empty?$"{(seed==1?"ist":"sind")} {Measures.Count(seed,"Saatportion","Saatportionen")} frei. Prüfe Beet und Saatbedarf.":"fehlt ein leeres Beet.");  // ↳ Eine fehlende Portion wird niemals durch eine andere Linie ersetzt, eine freie Portion steht in der Einzahl.
            if(entry.Pending&&!growing&&(seed==0||!empty)&&end>0)advice+=$" Du kannst ab Tag {end-F.Options.Length+1} erneut prüfen.";  // ↳ Das Angebot bleibt ohne Annahme auch später erreichbar.
        }  // ↳ Ende der Anbauauskunft.
        return new(entry,F.Day,end,name,advice);  // ↳ Die Anzeige enthält auch den aktuellen Namen zur Bestätigung.
    }  // ↳ Ende der Vorschau.
    public Result AnswerInn(InnPreview shown,bool accept){  // ↳ Eine Antwort ändert nur den Einladungsstatus.
        if(shown?.Entry is not {Pending:true} old||PreviewInn(old.Line)!=shown)return No("Die Einladung hat sich geändert. Prüfe Sorte und Frist erneut.");  // ↳ Keine veraltete Frist, Wiederholung oder fremde Linie übernehmen.
        if(accept&&shown.Until==0)return No("Die nächste Erbsensaison liegt außerhalb des Kalenders.");  // ↳ Ablehnen bleibt auch am Kalenderende möglich.
        var rows=S.Chronicle!.Invitations!;  // ↳ Die soeben bestätigte Vorschau belegt den vorhandenen Eintrag.
        rows[rows.IndexOf(old)]=accept?old with{Accepted=F.Day,Until=shown.Until}:old with{Declined=F.Day};  // ↳ Keine Reservierung, Vertragsänderung, Zahlung oder Rangänderung.
        Revision++;  // ↳ Aktualisiert alle Ansichten des freiwilligen Vorhabens.
        return Yes(accept?$"Einladung angenommen. Sie gilt bis einschließlich Tag {shown.Until}.":"Einladung abgelehnt. Dein Ansehen bleibt gleich.");  // ↳ Die Entscheidung bleibt beim erneuten Öffnen sichtbar.
    }  // ↳ Ende der Antwort.
    public bool ShowToday=>ShowBook.Held(F.Day,F.Options.Length);  // ↳ ShowToday liefert ShowBook.Held(F.Day,F.Options.Length)
    // Today, when the show is held today.
    public int NextShow{get{int n=F.Options.Length;return (F.Day+n-1)/n*n;}}  // ↳ Definiert die Eigenschaft NextShow vom Typ int
    public string ShowName(int day)=>ShowBook.Names[ShowBook.Season(day,F.Options.Length)];  // ↳ ShowName liefert ShowBook.Names[ShowBook.Season(day,F…
    public string ShowDate(){  // ↳ Definiert ShowDate mit Rückgabetyp string
        int day=NextShow,wait=day-F.Day;  // ↳ Legt day, wait vom Typ int an
        return wait==0?$"Heute ist {ShowName(day)}.":wait==1?$"Morgen ist {ShowName(day)}.":$"{ShowName(day)} an Tag {day}, in {wait} Tagen.";  // ↳ Liefert je nach wait==0 entweder $"Heute ist… oder wait==1?$"Morgen…
    }  // ↳ Ende von ShowDate
    public IReadOnlyList<ShowEntry> ShowEntries=>S.Chronicle?.Judged??Array.Empty<ShowEntry>();  // ↳ ShowEntries liefert S.Chronicle?.Judged oder ersatzweise Array.Empty<ShowEntr…
    public ShowScore ShowScoreOf(ShowEntry e)=>ShowBook.Score(e);  // ↳ ShowScoreOf liefert ShowBook.Score(e)
    public MedalCount ShowMedals(){  // ↳ Definiert ShowMedals mit Rückgabetyp MedalCount
        int gold=ShowBook.Count(S.Chronicle,3),silver=ShowBook.Count(S.Chronicle,2),bronze=ShowBook.Count(S.Chronicle,1);  // ↳ Legt gold, silver, bronze vom Typ int an
        return new(gold,silver-gold,bronze-silver,ShowEntries.Count);  // ↳ Liefert eine neue Instanz mit (gold,silver-gold,bronze-silver…
    }  // ↳ Ende von ShowMedals
    // What the jury sees on that day. Cooling may still add days until then.
    public ShowScore JudgeLot(Lot lot,int day)=>new(lot.Q,Math.Clamp((lot.Until-day+1)*100/(FreshDays(lot)+DayGain(lot)),1,100),  // ↳ JudgeLot liefert eine neue Instanz mit (lot.Q,Math.Clamp((lot.Until-day+1)*100/…
        ShowBook.InSeason(lot.K,ShowBook.Season(day,F.Options.Length)),lot.Cultivar!=null||ShowLine(lot)!=0);  // ↳ Übergibt ShowBook.InSeason(lot.K,ShowBook.Season…
    // The named farm variety a lot was harvested from, 0 for trade seed and unnamed lines.
    public int ShowLine(Lot lot)=>lot.Line!=0&&Line(lot.Line) is {Name:not null}?lot.Line:0;  // ↳ ShowLine liefert je nach lot.Line!=0&&Line(lot… entweder lot.Line oder 0
    // How the notices and the chronicle call the named variety of a judged piece.
    string ShowVariety(ShowEntry e)=>e.Line!=0?"Hofsorte "+StrainName(e.Line):"benannte Sorte";  // ↳ ShowVariety liefert je nach e.Line!=0 entweder "Hofsorte "… oder "benannte Sorte"
    string ShowBlock(Lot lot,int day){  // ↳ Definiert ShowBlock mit Rückgabetyp string
        if(lot.Until<day)return lot.Until<F.Day?"Die Charge ist verdorben.":$"Die Charge hält nur bis Tag {lot.Until}, die Schau ist an Tag {day}.";  // ↳ Liefert je nach lot.Until<F.Day entweder "Die Charge ist… oder $"Die Charge hält…, falls lot.Until<day
        if(lot.HeldSince>0)return "Die Charge ist im Prüfplan gesperrt.";  // ↳ Liefert "Die Charge ist im Prüfplan gesperrt.", falls lot.HeldSince>0
        if(lot.Store!=0)return $"Die Charge liegt in {DepotName(lot.Store)}. Die Dorfschau holt nur am Hoflager ab.";  // ↳ Liefert $"Die Charge liegt in {DepotName(lot.Store…, falls lot.Store!=0
        if(Carried(lot.Id))return "Erst die Ernte einlagern.";  // ↳ Liefert "Erst die Ernte einlagern.", falls Carried(lot.Id)
        if(IngredientHeld(lot.K,lot.Q))return "Diese Güte ist für die Küche oder einen Imbiss eingeplant.";  // ↳ Liefert "Diese Güte ist für die Küche oder einen…, falls IngredientHeld(lot.K,lot.Q)
        if(Uncommitted(lot)<1)return BoundStems(lot.Id)>0?FlowerHold:"Die Charge ist für einen Verkauf oder Transport verplant.";  // ↳ Liefert "Die Charge ist für einen Verkauf oder…, falls Uncommitted(lot)<1
        if(!InspectLot(lot,Standard).Traced)return "Herkunft nicht lückenlos. Die Jury nimmt nur Ware mit vollständigem Nachweis an.";  // ↳ Liefert "Herkunft nicht lückenlos. Die Jury nimmt…, falls !InspectLot(lot,Standard).Traced
        return "";  // ↳ Liefert ""
    }  // ↳ Ende von ShowBlock
    // Per product the lot that would score best at the next show, free lots first.
    IEnumerable<ShowCandidate> ShowStock(string key){  // ↳ Beide Ansichten prüfen dieselben Chargen zum selben Schautag.
        if(ShowBook.Class(key) is not {} c)return [];  // ↳ Unbekannte Klassen bieten keine Ware an.
        int day=NextShow;  // ↳ Auch gesperrte Posten erhalten eine nachvollziehbare Vorschau.
        return S.Lots.Where(l=>c.Items.Contains(l.K)).Select(l=>new ShowCandidate(l,JudgeLot(l,day),ShowBlock(l,day)));  // ↳ Bewertet jedes Los ohne Verbrauch oder Reservierung.
    }  // ↳ Ende der gemeinsamen Schauprüfung.
    public IReadOnlyList<ShowCandidate> ShowLots(string key)=>ShowStock(key)  // ↳ Zeigt alle Chargen einschließlich gesperrter Teilmengen.
        .OrderBy(p=>p.Lot.K,StringComparer.Ordinal).ThenBy(p=>p.Lot.Id).ToArray();  // ↳ Nachbarposten einer Kultur behalten ihre Reihenfolge auch bei einer Sperre.
    public IReadOnlyList<ShowCandidate> ShowCandidates(string key){  // ↳ Der schnelle Weg bleibt bei einer Empfehlung je Erzeugnis.
        return ShowStock(key)  // ↳ Die bisherigen Vorrangregeln für freie Ware, Punkte und Frische bleiben erhalten.
            .GroupBy(x=>x.Lot.K)  // ↳ Ergänzt die Argumente von S.Lots.Where(l=>c.Items…
            .Select(g=>g.OrderByDescending(x=>x.Ready).ThenByDescending(x=>x.Score.Total).ThenByDescending(x=>x.Score.Fresh).ThenBy(x=>x.Lot.Id).First())  // ↳ Ergänzt die Argumente von S.Lots.Where(l=>c.Items…
            .OrderByDescending(x=>x.Ready).ThenByDescending(x=>x.Score.Total).ThenBy(x=>x.Lot.K,StringComparer.Ordinal).ToArray();  // ↳ Ergänzt die Argumente von S.Lots.Where(l=>c.Items…
    }  // ↳ Ende von ShowCandidates
    public ShowEntry? EnteredToday(string key)=>S.Chronicle?.Shows?.FindLast(e=>e.Day==F.Day&&e.Class==key);  // ↳ EnteredToday liefert S.Chronicle?.Shows?.FindLast(e=>e.Day==F…

    public IReadOnlyList<ShowSeal> ShowSeals()=>ShowBook.Seals(S.Chronicle,F.Day,F.Options.Length)  // ↳ ShowSeals liefert ein Array aus ShowBook.Seals(S.Chronicle,F.Day,F.Options…
        .OrderByDescending(x=>x.Medal).ThenBy(x=>x.Until).ThenBy(x=>x.Item,StringComparer.Ordinal).ToArray();  // ↳ Ergänzt die Argumente von ShowBook.Seals(S.Chronicle,F…
    public ShowSeal? SealOf(string item)=>ShowBook.Seals(S.Chronicle,F.Day,F.Options.Length).FirstOrDefault(x=>x.Item==item);  // ↳ SealOf liefert den ersten Treffer oder den Standardwert aus ShowBook.Seals(S…
    // Percentage points a household adds at the farm stand and at its door for a product
    // that carries a medal of the show: 1 for bronze, 2 for silver, 3 for gold.
    public int Seal(string item)=>SealOf(item)?.Medal??0;  // ↳ Seal liefert SealOf(item)?.Medal oder ersatzweise 0
    // An agreed price may outlive the night in which a seal ends. No seal was ever
    // worth more than the best medal of that product.
    internal int SealBound(string item){  // ↳ Definiert SealBound mit Rückgabetyp int
        int best=0;  // ↳ Initialisiert best mit 0
        foreach(var e in ShowEntries)if(e.Item==item)best=Math.Max(best,ShowBook.Score(e).Medal);  // ↳ Verarbeitet jedes e aus ShowEntries
        return best;  // ↳ Liefert best
    }  // ↳ Ende von SealBound

    // The best medal the farm ever won in a class, 0 without one.
    public int ClassMedal(string key){  // ↳ Definiert ClassMedal mit Rückgabetyp int
        int best=0;  // ↳ Initialisiert best mit 0
        foreach(var e in ShowEntries)if(e.Class==key)best=Math.Max(best,ShowScoreOf(e).Medal);  // ↳ Verarbeitet jedes e aus ShowEntries
        return best;  // ↳ Liefert best
    }  // ↳ Ende von ClassMedal
    // The four parts of a result with their points, as the jury would read them out.
    public static string ShowText(ShowScore score,string variety="benannte Sorte")=>$"Güte {Content.Quality[score.Grade]} ({score.Quality}) · Frische {score.Fresh} % ({score.Freshness})"+  // ↳ ShowText liefert $"Güte {Content.Quality[score.Grade]}…
        (score.Season?$" · Saisonware ({ShowScore.SeasonBonus})":"")+(score.Named?$" · {variety} ({ShowScore.NameBonus})":"");  // ↳ Ergänzt die Deklaration von ShowText
    // The same parts without their points, for the permanent line in the chronicle.
    public static string ShowBrief(ShowScore score,string variety="benannte Sorte")=>$"Güte {Content.Quality[score.Grade]}, Frische {score.Fresh} %"+  // ↳ ShowBrief liefert $"Güte {Content.Quality[score.Grade]},…
        (score.Season?", Saisonware":"")+(score.Named?", "+variety:"");  // ↳ Ergänzt die Deklaration von ShowBrief
    public string ShowBrief(ShowEntry e)=>ShowBrief(ShowScoreOf(e),ShowVariety(e));  // ↳ ShowBrief liefert ShowBrief(ShowScoreOf(e),ShowVariety(e))
    public Result EnterShow(string key,int lotId){  // ↳ Definiert EnterShow mit Rückgabetyp Result
        if(!ShowToday)return No($"Die nächste Dorfschau ist an Tag {NextShow}. Eingereicht wird am Schautag.");  // ↳ Ruft No auf, falls !ShowToday
        if(ShowBook.Class(key) is not {} c)return No("Unbekannte Schauklasse.");  // ↳ Meldet die Ablehnung „Unbekannte Schauklasse.“, falls ShowBook.Class(key) is not {} c
        if(EnteredToday(key)!=null)return No($"In der Klasse {c.Name} hast du heute schon eingereicht.");  // ↳ Ruft No auf, falls EnteredToday(key)!=null
        if(FindLot(lotId) is not {} lot||!c.Items.Contains(lot.K))return No($"Diese Charge gehört nicht in die Klasse {c.Name}.");  // ↳ Ruft No auf, falls FindLot(lotId) is not {} lot||!c.Items…
        string blocked=ShowBlock(lot,F.Day);  // ↳ Initialisiert blocked mit ShowBlock(lot,F.Day)
        if(blocked!="")return No(blocked);  // ↳ Ruft No mit blocked auf, falls blocked!=""
        var book=Annals;  // ↳ Erst nach der letzten Prüfung darf eine bisher fehlende Chronik entstehen.
        var entry=new ShowEntry(F.Day,key,lot.K,lot.Q,FreshPercent(lot),lot.Origin){Cultivar=lot.Cultivar,Line=ShowLine(lot),Season=ShowBook.InSeason(lot.K,F.Season)};  // ↳ Initialisiert entry mit ein neues Objekt vom Typ ShowEntry
        var score=ShowScoreOf(entry);  // ↳ Initialisiert score mit ShowScoreOf(entry)
        // The piece stays with the village. It leaves the stock like any other consumed unit.
        int bag=Math.Min(F.Bag[lot.K][lot.Q],1);  // ↳ Initialisiert bag mit den kleineren Wert aus (F.Bag[lot.K][lot.Q],1)
        F.Bag[lot.K][lot.Q]-=bag;F.House[lot.K][lot.Q]-=1-bag;  // ↳ Zieht bag von F.Bag[lot.K][lot.Q] ab
        ShowCost(lot);  // ↳ Ruft ShowCost mit lot auf
        Consume([lot.Id]);  // ↳ Ruft Consume mit [lot.Id] auf
        (book.Shows??=[]).Add(entry);  // ↳ Ergänzt entry in (book.Shows??=[])
        InviteToInn(entry,book);  // ↳ Erst der verbuchte Schaubefund lädt die eigene Erbsenlinie ein.
        int total=ShowBook.Sum(book,F.Day);  // ↳ Initialisiert total mit die Summe für ShowBook
        if(total>(book.Records.GetValueOrDefault("schau")?.Value??0))book.Records["schau"]=new(total,F.Day);  // ↳ Setzt book.Records["schau"] auf eine neue Instanz mit (total,F.Day), falls total>(book.Records.GetValueOrDefault…
        string name=Content.Goods[lot.K].Name,medal=ShowBook.Medals[score.Medal];  // ↳ Legt name, medal vom Typ string an
        string result=score.Medal==0?$"Teilnahme mit {name}":$"{medal} für {name}";  // ↳ Initialisiert result mit je nach score.Medal==0 entweder $"Teilnahme mit… oder $"{medal} für…
        if(F.Log.Events.Count<500)F.Log.Events.Add($"Dorfschau · {result} · {score.Total} Punkte");  // ↳ Ergänzt $"Dorfschau · {result} · {score… in F.Log.Events, falls F.Log.Events.Count<500
        Chronicle.Award(S);  // ↳ Ruft Chronicle.Award mit S auf
        Revision++;  // ↳ Erhöht Revision um eins
        return Yes($"{result}   ·   {score.Total} Punkte"+(score.Medal>0?$"   ·   Schausiegel ab morgen bis Tag {F.Day+4*F.Options.Length}":""));  // ↳ Ruft Yes auf
    }  // ↳ Ende von EnterShow
    // Betriebsrechnung: the piece takes its share of the lot's cost out of the stock. It is
    // shown with the units the farm used itself, since no household paid for it.
    void ShowCost(Lot lot){  // ↳ Definiert die Aktion ShowCost
        int origin=lot.Origin,of=S.Lots.Where(l=>l.Origin==origin).Sum(l=>l.N);  // ↳ Legt origin, of vom Typ int an
        var given=new CostPool();  // ↳ Initialisiert given mit ein neues Objekt vom Typ CostPool
        if(Books.Lots.TryGetValue(origin,out var pool)){  // ↳ Führt den Zweig aus, wenn Books.Lots.TryGetValue(origin,out var…
            MoveCost(pool,1,of,()=>given);  // ↳ Ruft MoveCost auf
            if(pool.Parts.Count==0)Books.Lots.Remove(origin);  // ↳ Entfernt origin aus Books.Lots, falls pool.Parts.Count==0
        }  // ↳ Ende von Bedingung Books.Lots.TryGetValue(origin…
        foreach(var line in BookLines(lot.K)){line.Own++;line.OwnCost+=given.Value;}  // ↳ Verarbeitet jedes line aus BookLines(lot.K)
    }  // ↳ Ende von ShowCost
    // What the notices say about one judged piece.
    internal string ShowResult(ShowEntry e){  // ↳ Definiert ShowResult mit Rückgabetyp string
        var score=ShowScoreOf(e);  // ↳ Initialisiert score mit ShowScoreOf(e)
        string name=Content.Goods[e.Item].Name;  // ↳ Initialisiert name mit Content.Goods[e.Item].Name
        string place=PlaceText(ShowPlaceOf(e)),prize=PrizeOutcome(e.Day) is {} won&&won.Prize.Class==e.Class?" "+PrizeText(won):"";  // ↳ Platz und Sonderpreis der Klasse (BP-094.21)
        return $"Dorfschau · {(score.Medal==0?$"Teilnahme mit {name}":$"{ShowBook.Medals[score.Medal]} für {name}")} · {score.Total} von 100 Punkten in der Klasse {ShowBook.Class(e.Class)!.Name}. {ShowText(score,ShowVariety(e))}."+  // ↳ Wertung wie bisher vorn
            (place==""?"":" "+place)+prize;  // ↳ Danach Platz und, in der Preisklasse, der Sonderpreis
    }  // ↳ Ende von ShowResult
    // The evening before and the morning of the show. Nothing has to be entered.
    string? ShowNotice(){  // ↳ Definiert ShowNotice mit Rückgabetyp string?
        int n=F.Options.Length;  // ↳ Initialisiert n mit F.Options.Length
        if(F.Day%n==0)return $"Dorfschau · Heute ist {ShowName(F.Day)} · Reiche bis zum Abend je Klasse ein Stück aus dem Hoflager ein. Die Wertung steht sofort in der Hofchronik."+FestivalSentence(F.Day)+FestCall(F.Day);  // ↳ Liefert $"Dorfschau · Heute ist {ShowName(F.Day)}…, falls F.Day%n==0. Dahinter Fest und Festaufgabe (BP-088.07, BP-088.06).
        if((F.Day+1)%n==0)return $"Dorfschau · Morgen ist {ShowName(F.Day+1)} · Frische Ernte, hohe Güte und Saisonware bringen die meisten Punkte."+FestivalSentence(F.Day+1)+FestCall(F.Day+1);  // ↳ Liefert $"Dorfschau · Morgen ist {ShowName(F.Day+1…, falls (F.Day+1)%n==0. Dahinter Fest und Festaufgabe (BP-088.07, BP-088.06).
        return null;  // ↳ Liefert null
    }  // ↳ Ende von ShowNotice
}  // ↳ Ende von Valley
