using System.Globalization;  // ↳ Liest Zahlen im Katalog unabhängig von der Spracheinstellung.
using System.Text.Json.Serialization;  // ↳ Blendet den fehlenden Meisterbrief beim Speichern aus.
using Bloom;  // ↳ Nutzt Euro und Ergebnisse des Kerns.
using static Bloom.Result;  // ↳ Kurze Rückmeldungen mit Yes und No.
namespace Tal;  // ↳ Ordnet die Talgeschichte dem Tal zu.

// BP-094.14 · Talgeschichte: zwölf Kapitel für die ersten drei Hofjahre, höchstens eines je Jahreszeit. Seit BP-094.17
// folgen vier Kapitel für das vierte Jahr mit Anliegen zu Bienen, Weidetieren, Umland und Räucherkammer, seit BP-094.18
// vier für das fünfte Jahr mit Orten der Region und Freundschaften im Dorf. Jedes Kapitel
// bringt einen Brief und drei Anliegen von Dorfbewohnern und gilt eine Jahreszeitlänge lang. Ein Anliegen misst nur, was
// der Hof ohnehin bucht, und belohnt allein mit Dank und Ansehen über die Wertung „Nachbarschaft“: kein Geld, keine Ware,
// keine Strafe. Was am Ende eines Kapitels offen ist, bleibt ohne Folgen liegen, und das nächste Kapitel beginnt.
// Texte und Mengen stehen in Talgeschichte.psv. Der Katalog wächst nur am Ende, Kennungen und Maße bleiben unverändert,
// Mengen dürfen in späteren Fassungen nur sinken.

// Ein Anliegen im Spielstand. Base ist der Messwert beim Kapitelbeginn, Need die erbetene Menge, Done der Tag
// der Erfüllung und Aside ein übersprungenes Anliegen.
public sealed record StoryPlea(string Id,decimal Base,decimal Need,int Done=0,bool Aside=false);  // ↳ Ein Anliegen mit Ausgangswert, Bedarf und Ausgang.
// Ein abgeschlossenes Kapitel mit der Jahreszeit seines Beginns, Beginn, Abschluss und seinen Anliegen, wie sie endeten.
public sealed record StoryPage(int Season,int Opened,int Closed,List<StoryPlea> Pleas)  // ↳ Eine Seite der Talgeschichte.
{  // ↳ Beginn von StoryPage
    // BP-094.19: Nummer des Kapitels im Katalog, wenn sie von der Stelle abweicht, ob die eigene Fassung des Briefs galt,
    // und der Schlüssel des Bezugs. Ohne Abweichung fehlen die Felder, ältere Spielstände bleiben gleich.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Chapter{get;init;}  // ↳ 0 heißt: Kapitel mit der Nummer der Stelle.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public bool Begun{get;init;}  // ↳ Das Thema war beim Beginn schon begonnen.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string? Cue{get;init;}  // ↳ Fest oder Medaille vom letzten Schautag.
}  // ↳ Ende von StoryPage
// Die laufende Geschichte. Season und Opened gehören zum offenen Kapitel, ohne offenes Kapitel sind beide 0.
public sealed class StoryBook  // ↳ Spielstandfeld der Talgeschichte, fehlt auf Höfen ohne Geschichte.
{  // ↳ Beginn von StoryBook
    public int Season,Opened;  // ↳ Laufende Jahreszeit seit Spielbeginn und Tag, an dem das offene Kapitel begann.
    public List<StoryPlea> Pleas=[];  // ↳ Anliegen des offenen Kapitels in Katalogfolge.
    public List<StoryPage> Pages=[];  // ↳ Abgeschlossene Kapitel in ihrer Reihenfolge.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Chapter;  // ↳ Katalognummer des offenen Kapitels, 0 bei gleicher Stelle (BP-094.19).
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public bool Begun;  // ↳ Das offene Kapitel nutzt die eigene Fassung des Briefs.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string? Cue;  // ↳ Bezug des offenen Kapitels oder null.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public MasterRecord? Master;  // ↳ Meisterbrief (BP-094.15), fehlt bis zur ersten Wahl oder zum ersten Brief.
}  // ↳ Ende von StoryBook

// Ein Anliegen im Katalog. Measure nennt die Messgröße, Param ihre Anlage. Dauerhafte Maße wachsen nur, deshalb zählt
// der Fortschritt ab dem Wert beim Kapitelbeginn. Zustände wie eine Anlage zählen so, wie sie gerade stehen. Need gilt
// für Jahreszeiten von 14 Tagen. Mengen, die mit jedem Tag wachsen (Scaled), passen sich der gewählten Länge an.
public sealed record PleaDef(string Id,int Chapter,int Slot,string Person,string Measure,string Param,decimal Need,  // ↳ Kennung, Kapitel, Platz, Person und Maß.
    string Title,string Task,string Thanks,bool Lasting,bool Money,bool Scaled,int Row);  // ↳ Texte, Art des Maßes und Zeile im Katalog.
// Ein Kapitel im Katalog mit Brief und seinen drei Anliegen.
public sealed record ChapterDef(int Number,string Title,string Sender,string Letter,PleaDef[] Pleas);  // ↳ Nummer, Titel, Absender, Brief und Anliegen.

public static class StoryCatalogue  // ↳ Liest und prüft den Katalog der Talgeschichte.
{  // ↳ Beginn von StoryCatalogue
    public const int PerChapter=3;  // ↳ Jedes Kapitel hat genau drei Anliegen.
    // Die ersten drei Jahre enden mit Kapitel 12. Nach ihm prüft der Dorfrat den Meisterbrief (BP-094.15), auch wenn
    // danach das vierte, fünfte und sechste Jahr erzählt werden (BP-094.17, BP-094.18, BP-094.22). Jedes spätere Jahr ist ein Abschnitt mit
    // vier Kapiteln, einem je Jahreszeit. Weitere Kapitel kommen nur hinter dem letzten dazu.
    public const int FirstArc=12,ArcYear=4;  // ↳ Kapitel der ersten drei Jahre und Kapitel eines späteren Jahres.
    public static readonly string[] Arcs=["Drei Jahre im Tal","Das vierte Jahr","Das fünfte Jahr","Das sechste Jahr"];  // ↳ Namen der Abschnitte für Übersicht und Hofpost, seit BP-094.22 vier.
    public static int ArcOf(int chapter)=>chapter<=FirstArc?0:Math.Min(Arcs.Length-1,1+(chapter-FirstArc-1)/ArcYear);  // ↳ Abschnitt eines Kapitels, 0 für die ersten drei Jahre.
    public static (int First,int Last) ArcChapters(int arc)=>arc<=0?(1,FirstArc):  // ↳ Die ersten drei Jahre.
        (FirstArc+1+(arc-1)*ArcYear,arc>=Arcs.Length-1?Chapters.Count:FirstArc+arc*ArcYear);  // ↳ Ein späteres Jahr, der letzte Abschnitt bis zum letzten Kapitel.
    // Jahreszeitlängen, die Farm.SetLength erlaubt. Der Katalog nennt seine Mengen für die übliche Länge.
    public const int Shortest=7,Standard=14,Longest=28;  // ↳ Kürzeste, übliche und längste Jahreszeit in Tagen.
    // Haushalte im Dorf mit ihrer Kennung im Spielstand. Mira hilft auf dem Hof, die Küche gehört zum Gasthaus.
    public static readonly IReadOnlyDictionary<string,int> Households=new Dictionary<string,int>{["hanna"]=2,["jonas"]=3,["ida"]=4,["leon"]=5};  // ↳ Person und Haushalt im Dorf.
    static readonly string[] people=["hanna","jonas","ida","leon","mira","emil"];  // ↳ Alle Personen, die schreiben oder bitten.
    // Messgrößen: dauerhaft (wächst nur) oder Zustand, ob der Bedarf ein Geldbetrag ist und ob er mit der Länge der
    // Jahreszeit wächst. Einmalige Schritte wie ein Flurstück oder eine Medaille bleiben bei jeder Länge gleich.
    static readonly IReadOnlyDictionary<string,(bool Lasting,bool Money,bool Scaled)> measures=new Dictionary<string,(bool,bool,bool)>{  // ↳ Erlaubte Maße eines Anliegens.
        ["geerntet"]=(true,false,true),["verkauft"]=(true,false,true),["umsatz"]=(true,true,true),["anfragen"]=(true,false,true),  // ↳ Ernte, Absatz, Warenumsatz und Dorfanfragen.
        ["erzeugnisse"]=(true,false,false),["premium"]=(true,false,true),["eier"]=(true,false,true),["glaeser"]=(true,false,true),  // ↳ Vielfalt, Güte Premium, Eier und Gläser.
        ["saat"]=(true,false,true),["kreuzung"]=(true,false,false),["fische"]=(true,false,true),["einstellung"]=(true,false,false),  // ↳ Eigene Saat, Kreuzungen, Fische und Einstellungen.
        ["teilnahme"]=(true,false,false),["medaille"]=(true,false,false),["land"]=(true,false,false),["ansehen"]=(true,false,true),  // ↳ Dorfschau, Medaillen, Flurstücke und Ansehen.
        ["haushalt"]=(true,false,true),["stamm"]=(false,false,false),["treue"]=(false,false,false),["anlage"]=(false,false,false),  // ↳ Einkäufe eines Haushalts, Stammkunden und Anlagen.
        ["honig"]=(true,false,true),["milch"]=(true,false,true),["wolle"]=(true,false,true),["streifzug"]=(true,false,true),  // ↳ Viertes Jahr (BP-094.17): Honig, Milch, Wolle und Streifzüge wachsen nur.
        ["ort"]=(false,false,false),["freund"]=(false,false,false)};  // ↳ Fünftes Jahr (BP-094.18): ein entdeckter Ort der Region und die erreichte Freundschaftsstufe.
    public static readonly IReadOnlyList<ChapterDef> Chapters=Read();  // ↳ Alle Kapitel in ihrer Reihenfolge.
    public static readonly IReadOnlyDictionary<string,PleaDef> ById=Chapters.SelectMany(c=>c.Pleas).ToDictionary(p=>p.Id);  // ↳ Anliegen nach Kennung.
    public static int Pleas=>ById.Count;  // ↳ Anzahl aller Anliegen der Geschichte.
    static bool Id(string id)=>id is {Length:>0 and <=24}&&id.All(c=>char.IsAsciiLetterLower(c)||char.IsAsciiDigit(c)||c=='_');  // ↳ Kennungen wie bei den Auszeichnungen.
    // Ein Text darf nur die genannten Platzhalter enthalten und weder Trenner noch Steuerzeichen.
    static bool Text(string text,int limit,params string[] holes){  // ↳ Prüft Länge, Zeichen und Platzhalter eines Katalogtexts.
        if(text.Length is 0 or >400||text.Any(char.IsControl)||text.Contains('·')||text.Contains('|'))return false;  // ↳ Leere, zu lange oder unzulässige Texte scheitern.
        string rest=holes.Aggregate(text,(t,h)=>t.Replace(h,""));  // ↳ Entfernt erlaubte Platzhalter.
        return rest.Length<=limit&&!rest.Contains('{')&&!rest.Contains('}');  // ↳ Ohne Platzhalter zählt die Länge, fremde Klammern scheitern.
    }  // ↳ Ende von Text
    static List<ChapterDef> Read(){  // ↳ Liest Talgeschichte.psv aus der Kernbibliothek.
        using var stream=typeof(StoryCatalogue).Assembly.GetManifestResourceStream("Talgeschichte.psv")!;  // ↳ Eingebetteter Katalog.
        using var file=new StreamReader(stream);  // ↳ Liest den Katalog zeilenweise.
        List<ChapterDef> list=[];  // ↳ Fertige Kapitel.
        List<PleaDef> pleas=[];  // ↳ Anliegen des gerade gelesenen Kapitels.
        HashSet<string> ids=[],titles=[],chapters=[];  // ↳ Kennungen und Titel bleiben eindeutig.
        (int Number,string Title,string Sender,string Letter)? open=null;  // ↳ Zuletzt gelesene Kapitelzeile.
        int row=0;  // ↳ Zeile des nächsten Anliegens im Katalog.
        void Close(){  // ↳ Schließt das gelesene Kapitel ab.
            if(open is not {} c)return;  // ↳ Vor der ersten Kapitelzeile gibt es nichts abzuschließen.
            if(pleas.Count!=PerChapter)throw new InvalidDataException($"Talgeschichte · Kapitel {c.Number} braucht {PerChapter} Anliegen.");  // ↳ Genau drei Anliegen je Kapitel.
            list.Add(new(c.Number,c.Title,c.Sender,c.Letter,[..pleas]));pleas.Clear();  // ↳ Übernimmt das Kapitel.
        }  // ↳ Ende von Close
        while(file.ReadLine() is {} line){  // ↳ Jede nicht leere Zeile ist ein Kapitel oder ein Anliegen.
            if(line.Trim().Length==0)continue;  // ↳ Leerzeilen zählen nicht.
            var a=line.Split('|');  // ↳ Felder der Zeile.
            if(a[0]=="kapitel"){  // ↳ Beginnt ein neues Kapitel.
                Close();  // ↳ Schließt das vorige Kapitel ab.
                if(a.Length!=5||!int.TryParse(a[1],NumberStyles.None,CultureInfo.InvariantCulture,out int number)||number!=list.Count+1||  // ↳ Kapitel lückenlos ab 1.
                   a[2].Length is 0 or >40||!Text(a[2],40)||!chapters.Add(a[2])||!people.Contains(a[3])||!Text(a[4],320,"{spieler}","{dorf}"))  // ↳ Titel, Absender und Brief.
                    throw new InvalidDataException("Talgeschichte · unvollständige oder doppelte Kapitelzeile "+a.ElementAtOrDefault(1));  // ↳ Lehnt die Zeile ab.
                open=(number,a[2],a[3],a[4]);continue;  // ↳ Merkt das Kapitel für seine Anliegen.
            }  // ↳ Ende der Kapitelzeile.
            if(a[0]!="anliegen"||a.Length!=9||open is not {} chapter||!Id(a[1])||!ids.Add(a[1])||  // ↳ Anliegen gehören zum zuletzt gelesenen Kapitel.
               !int.TryParse(a[2],NumberStyles.None,CultureInfo.InvariantCulture,out int of)||of!=chapter.Number||!people.Contains(a[3]))  // ↳ Kapitelnummer und Person.
                throw new InvalidDataException("Talgeschichte · unvollständige oder doppelte Zeile "+a.ElementAtOrDefault(1));  // ↳ Lehnt die Zeile ab.
            string measure=a[4].Split(':')[0],param=a[4].Contains(':')?a[4][(a[4].IndexOf(':')+1)..]:"";  // ↳ Maß und seine Anlage.
            if(!measures.TryGetValue(measure,out var kind)||(measure is "anlage" or "ort")!=(param!="")||  // ↳ Nur Anlagen und Orte tragen einen Zusatz.
               measure=="anlage"&&!Chronicle.Facility(param)||measure=="ort"&&RegionHistory.Find(param)?.Seasons.Length!=4||  // ↳ Bekannte Anlage oder ein Ort der Region, den Streifzüge in jeder Jahreszeit finden, auch bei später begonnener Geschichte.
               measure is "haushalt" or "freund"&&!Households.ContainsKey(a[3])||  // ↳ Einkäufe und Freundschaft nur bei einem Haushalt.
               !decimal.TryParse(a[5],NumberStyles.AllowDecimalPoint,CultureInfo.InvariantCulture,out decimal need)||need<1||  // ↳ Bedarf ab 1.
               need!=(kind.Money?Euro.Round(need):decimal.Truncate(need))||measure is "anlage" or "ort"&&need!=1||  // ↳ Ganze Mengen, Geld auf den Cent, eine Anlage oder ein Ort.
               measure=="freund"&&need>Valley.FriendSteps.Length-1||  // ↳ Höchstens die oberste Freundschaftsstufe.
               measure is "stamm" or "treue"&&need>4||a[6].Length is 0 or >40||!titles.Add(a[6])||!Text(a[6],40)||  // ↳ Höchstens vier Haushalte, eindeutige Titel.
               !Text(a[7],90,"{n}","{name}")||!Text(a[8],160,"{spieler}","{dorf}"))  // ↳ Aufgabe und Dank.
                throw new InvalidDataException("Talgeschichte · Maß, Bedarf oder Text bei "+a[1]);  // ↳ Lehnt die Zeile ab.
            pleas.Add(new(a[1],chapter.Number,pleas.Count,a[3],measure,param,need,a[6],a[7],a[8],kind.Lasting,kind.Money,kind.Scaled,row++));  // ↳ Übernimmt das Anliegen.
        }  // ↳ Ende von while-Schleife
        Close();  // ↳ Schließt das letzte Kapitel ab.
        if(list.Count==0)throw new InvalidDataException("Talgeschichte · Katalog ohne Kapitel.");  // ↳ Ohne Kapitel gibt es keine Geschichte.
        return list;  // ↳ Liefert alle Kapitel.
    }  // ↳ Ende von Read

    // Der Messwert eines Anliegens auf diesem Hof. Dauerhafte Maße nutzen dieselben Zähler wie die Auszeichnungen.
    internal static decimal Value(State s,PleaDef d){  // ↳ Liest den aktuellen Wert eines Maßes.
        var f=s.Farm;var c=s.Chronicle;  // ↳ Hof und Chronik.
        return d.Measure switch{  // ↳ Wählt die Messgröße.
            "geerntet"=>f.Collection.Where(e=>!Fishery.IsFish(e.Key)).Sum(e=>(decimal)e.Value),  // ↳ Alle Stück der Hofsammlung aus Beet, Baum, Stall, Bienenstand, Offenstall, Wiese und Umland, ohne Teichfische.
            "verkauft"=>Chronicle.Measure(s,"absatz"),  // ↳ Verkaufte Stück auf allen Wegen.
            "umsatz"=>Chronicle.Measure(s,"umsatz"),  // ↳ Warenumsatz in Euro.
            "anfragen"=>Chronicle.Measure(s,"auftrag"),  // ↳ Erfüllte Dorfanfragen.
            "erzeugnisse"=>Chronicle.Measure(s,"vielfalt"),  // ↳ Verschiedene je geerntete Erzeugnisse.
            "premium"=>Chronicle.Measure(s,"guete"),  // ↳ Stück in Güte Premium.
            "eier"=>Chronicle.Measure(s,"eier"),  // ↳ Gesammelte Eier.
            "glaeser"=>(c?.Jars??0)+f.Log.Made.Values.Sum(),  // ↳ Eingekochte Gläser einschließlich heute.
            "saat"=>Chronicle.Measure(s,"saat"),  // ↳ Portionen eigenes Saatgut.
            "kreuzung"=>Chronicle.Measure(s,"kreuzung"),  // ↳ Kreuzungen im Zuchtbuch.
            "fische"=>Chronicle.Measure(s,"fisch"),  // ↳ Gefangene Fische.
            "einstellung"=>Chronicle.Measure(s,"team"),  // ↳ Einstellungen von Personal.
            "teilnahme"=>c?.Judged.Count??0,  // ↳ Eingereichte Stücke bei Dorfschauen.
            "medaille"=>Chronicle.Measure(s,"schau"),  // ↳ Medaillen der Dorfschau.
            "land"=>Chronicle.Measure(s,"land"),  // ↳ Eigene Flurstücke.
            "ansehen"=>c?.Honours.Sum(h=>HonourBook.ById.TryGetValue(h.Id,out var def)?def.Points:0)??0,  // ↳ Ansehen aus allen eingetragenen Auszeichnungen.
            "haushalt"=>c?.Patrons.GetValueOrDefault(Households[d.Person])?.Units??0,  // ↳ Stück, die dieser Haushalt je bei dir gekauft hat.
            "stamm"=>Chronicle.Measure(s,"stamm"),  // ↳ Haushalte, die heute Stammkunden sind.
            "treue"=>Chronicle.Measure(s,"treue"),  // ↳ Haushalte, die heute treue Stammkunden sind.
            "anlage"=>s.Sites.Any(b=>b.Owner==0&&b.Kind==d.Param)?1:0,  // ↳ Die Anlage steht auf dem eigenen Hof.
            "honig" or "milch" or "wolle" or "streifzug"=>Chronicle.Measure(s,d.Measure),  // ↳ Dieselben lebenslangen Zähler wie die Wertungen für Tiere und Umland (BP-094.16).
            "ort"=>s.Outskirts?.Lore?.ContainsKey(d.Param)==true?1:0,  // ↳ Der Ort steht im Buch des Umlands, entdeckt bleibt entdeckt (BP-093.03).
            "freund"=>s.Friends?.People.Find(f=>f.Id==Households[d.Person])?.Reached??0,  // ↳ Höchste erreichte Stufe mit diesem Haushalt, sie sinkt nie (BP-058.01).
            _=>throw new InvalidDataException("Unbekanntes Maß "+d.Measure)  // ↳ Der Katalog kennt nur geprüfte Maße.
        };  // ↳ Ende der Messgrößen.
    }  // ↳ Ende von Value
    // Bedarf bei einer Jahreszeitlänge in Tagen: Mengen, die mit jedem Tag wachsen, im Verhältnis zu 14 Tagen, mindestens 1.
    public static decimal Scaled(PleaDef d,int length)=>!d.Scaled?d.Need:d.Money?Math.Max(1,Euro.Round(d.Need*length/Standard)):  // ↳ Geld auf den Cent.
        Math.Max(1,Math.Round(d.Need*length/Standard,MidpointRounding.AwayFromZero));  // ↳ Stückzahlen ganz, halbe aufgerundet.
    // Weg zu einem Anliegen: Kennung des Eintrags unter „Möglichkeiten am Hof“, der zur passenden Arbeit führt. Der Eintrag
    // entscheidet selbst nach dem Hofstand, etwa Bauplatz planen statt Stall öffnen, solange der Hühnerstall fehlt. Der Weg
    // bucht nichts. Dorfschau und Medaille öffnet das Spiel auf der Seite Dorfschau der Hofchronik.
    public static string Way(PleaDef d)=>d.Measure switch{  // ↳ Jedes Maß hat genau einen Weg.
        "geerntet" or "premium"=>"harvest","verkauft" or "umsatz"=>"sale","anfragen"=>"village","erzeugnisse"=>"sow",  // ↳ Ernte, Verkauf, Dorfanfragen und neue Kulturen.
        "eier"=>"coop","glaeser"=>"kitchen","saat"=>"seed","kreuzung"=>"breeding","fische"=>"lake","einstellung"=>"crew",  // ↳ Stall, Küche, Saatgut, Zuchtbuch, See und Personal.
        "teilnahme" or "medaille" or "ansehen"=>"chronicle","land"=>"land","haushalt" or "stamm" or "treue"=>"buyers",  // ↳ Hofchronik, Grundstücke und Haushalte.
        "honig"=>"hive","milch" or "wolle"=>Pasture.Kind,"streifzug" or "ort"=>"umland",  // ↳ Bienenstand, Offenstall und Wanderweg, ohne Anlage jeweils der Weg zum Bau.
        "freund"=>"friends",  // ↳ Freunde im Dorf mit Plaudern und Geschenken.
        "anlage"=>d.Param=="terrace"?"stuhl":d.Param,_=>""  // ↳ Hofstand, Hühnerstall, Einkochküche, Bienenstand, Offenstall und Räucherkammer über ihren eigenen Eintrag, die Gartenterrasse über „stuhl“, der sie plant, solange sie fehlt (BP-094.22).
    };  // ↳ Ende der Wege.
    // Fortschritt eines Anliegens: bei dauerhaften Maßen seit dem Kapitelbeginn, bei Zuständen der heutige Stand.
    internal static decimal Progress(State s,PleaDef d,StoryPlea p)=>Value(s,d)-(d.Lasting?p.Base:0);  // ↳ Vergleichswert zum Bedarf.
    internal static bool Met(State s,PleaDef d,StoryPlea p)=>Progress(s,d,p)>=p.Need;  // ↳ Ein Anliegen ist erfüllt, sobald der Bedarf erreicht ist.
    // Erfüllte Anliegen über alle Kapitel. Die Wertung „Nachbarschaft“ zählt sie, sie wachsen nur.
    internal static int Fulfilled(Chronicle? c)=>c?.Story is {} b?b.Pages.Sum(p=>p.Pleas.Count(x=>x.Done>0))+b.Pleas.Count(x=>x.Done>0):0;  // ↳ Zahl der erfüllten Anliegen.
    // Kapitel an einer Stelle der Geschichte ab 1: gespeicherte Nummer oder die Nummer der Stelle (BP-094.19).
    public static int ChapterAt(StoryBook b,int place)=>place<=b.Pages.Count?b.Pages[place-1].Chapter is >0 and var c?c:place:b.Chapter>0?b.Chapter:place;  // ↳ Seite oder offenes Kapitel.
    // Laufende Jahreszeit seit Spielbeginn. Sie bleibt beim Ändern der Jahreszeitlänge erhalten.
    internal static int SeasonIndex(Farm f)=>f.Calendar/f.Options.Length;  // ↳ Jahreszeiten seit dem ersten Frühling.

    // Jede Regel folgt aus der Art, wie die Einträge entstehen. Eine Regel, die im ehrlichen Spiel scheitern könnte,
    // würde das Speichern sperren. Ein gespeicherter Bedarf liegt nie unter dem Katalogwert für die kürzeste Jahreszeit,
    // weil Mengen später nur sinken dürfen. Kennungen und Reihenfolge bleiben fest. Ein Kapitel endet spätestens nach der
    // längsten Jahreszeit, denn jede Nacht prüft den Ablauf mit der gerade gültigen Länge.
    internal static bool Valid(State s,Chronicle c){  // ↳ Prüft das Spielstandfeld der Talgeschichte.
        if(c.Story is not {} b)return true;  // ↳ Höfe ohne Geschichte haben nichts zu prüfen.
        var f=s.Farm;int now=SeasonIndex(f);  // ↳ Hof und laufende Jahreszeit.
        if(b.Pages==null||b.Pleas==null||b.Pages.Count+(b.Opened>0?1:0)>Chapters.Count)return false;  // ↳ Höchstens so viele Kapitel wie im Katalog.
        if(b.Opened==0?b.Season!=0||b.Pleas.Count!=0:b.Opened<c.Since||b.Opened>f.Day||b.Season<0||b.Season>now)return false;  // ↳ Offenes Kapitel mit gültigem Tag und Jahreszeit.
        int first=b.Pages.Count>0?b.Pages[0].Season:b.Season,season=first,closed=c.Since;  // ↳ Erste Jahreszeit, letzte Jahreszeit und letzter Abschluss.
        // BP-094.19: Jedes Kapitel höchstens einmal, ein bewegliches nur an einer beweglichen Stelle, jedes andere an seiner
        // eigenen. Fassung nur bei einem Kapitel mit Fassung, Bezug nur ab der zweiten Stelle bis Kapitel 12 und in bekannter Form.
        HashSet<int> told=[];  // ↳ Schon gesehene Kapitel.
        for(int place=1;place<=b.Pages.Count+(b.Opened>0?1:0);place++){  // ↳ Alle begonnenen Kapitel.
            bool open=place>b.Pages.Count;int stored=open?b.Chapter:b.Pages[place-1]?.Chapter??0,number=stored>0?stored:place;  // ↳ Gespeicherte und gültige Nummer wie in ChapterAt, auch bei fehlender Seite.
            bool begun=open?b.Begun:b.Pages[place-1]?.Begun??false;string? cue=open?b.Cue:b.Pages[place-1]?.Cue;  // ↳ Fassung und Bezug.
            if(stored<0||number>Chapters.Count||!told.Add(number)||number!=place&&!(StoryOrder.Movable(number)&&StoryOrder.Movable(place))||  // ↳ Einmal und an erlaubter Stelle.
               begun&&!(StoryOrder.Turns.TryGetValue(number,out var turn)&&turn.Letter!="")||cue!=null&&(place==1||!StoryOrder.Cued(number)||!StoryOrder.Cue(cue)))return false;  // ↳ Fassung und Bezug nur in den Briefen der ersten Geschichte.
        }  // ↳ Ende der Stellen.
        if(b.Opened==0&&(b.Chapter!=0||b.Begun||b.Cue!=null))return false;  // ↳ Ohne offenes Kapitel keine Angaben dazu.
        bool Pleas(List<StoryPlea> list,int chapter,int opened,int until,bool done){  // ↳ Prüft die Anliegen eines Kapitels.
            var defs=Chapters[chapter-1].Pleas;  // ↳ Die Anliegen dieses Kapitels im Katalog.
            if(list==null||list.Count!=defs.Length)return false;  // ↳ Genau die Anliegen des Katalogs.
            for(int i=0;i<defs.Length;i++){  // ↳ In Katalogfolge.
                var p=list[i];var d=defs[i];  // ↳ Anliegen im Spielstand und im Katalog.
                if(p==null||p.Id!=d.Id||p.Need<Scaled(d,Shortest)||p.Need!=(d.Money?Euro.Round(p.Need):decimal.Truncate(p.Need))||p.Need>1_000_000_000m||  // ↳ Kennung und Bedarf, nie unter dem Katalog.
                   p.Base<0||p.Base!=(d.Money?Euro.Round(p.Base):decimal.Truncate(p.Base))||!d.Lasting&&p.Base!=0||  // ↳ Ausgangswert nur bei dauerhaften Maßen.
                   p.Done!=0&&(p.Aside||p.Done<opened||p.Done>until)||done&&p.Done==0&&!p.Aside)return false;  // ↳ Erfüllt oder übersprungen, nie beides, im Kapitelzeitraum.
                // Dauerhafte Maße wachsen nur: Der Ausgangswert liegt nie über dem heutigen Wert, ein erfülltes Anliegen bleibt belegt.
                if(d.Lasting&&(Value(s,d)<p.Base+(p.Done>0?p.Need:0)))return false;  // ↳ Vergleicht mit dem heutigen Messwert.
            }  // ↳ Ende der Anliegen.
            return true;  // ↳ Alle Anliegen sind stimmig.
        }  // ↳ Ende von Pleas
        for(int k=0;k<b.Pages.Count;k++){  // ↳ Abgeschlossene Kapitel der Reihe nach.
            var page=b.Pages[k];  // ↳ Diese Seite.
            if(page==null||page.Season<first+k||page.Season<season||page.Season>now||page.Opened<closed||  // ↳ Jahreszeit und Beginn in der richtigen Folge.
               page.Closed<page.Opened||page.Closed-page.Opened>Longest||page.Closed>f.Day||  // ↳ Abschluss spätestens nach der längsten Jahreszeit.
               !Pleas(page.Pleas,ChapterAt(b,k+1),page.Opened,page.Closed,true))return false;  // ↳ Alle Anliegen des erzählten Kapitels beantwortet.
            season=page.Season;closed=page.Closed;  // ↳ Nächstes Kapitel beginnt frühestens jetzt.
        }  // ↳ Ende der Seiten.
        if(b.Opened>0&&!(b.Season>=first+b.Pages.Count&&b.Season>=season&&b.Opened>=closed&&f.Day-b.Opened<Longest&&  // ↳ Das offene Kapitel folgt dem letzten und läuft noch.
            Pleas(b.Pleas,ChapterAt(b,b.Pages.Count+1),b.Opened,f.Day,false)))return false;  // ↳ Seine Anliegen sind stimmig.
        return b.Master is not {} master||MasterBook.Valid(master,b,f,c.Since);  // ↳ Briefe und Frist des Meisterbriefs passen zu Kapiteln und Kalender.
    }  // ↳ Ende von Valid
}  // ↳ Ende von StoryCatalogue

// Ansicht eines Anliegens für Seite, Hofpost und Chronik.
public sealed record StoryPleaView(PleaDef Def,string Name,string Role,string Task,string Thanks,decimal Progress,decimal Need,int Done,bool Aside)  // ↳ Anliegen mit Person, Text und Fortschritt.
{  // ↳ Beginn von StoryPleaView
    public bool Open=>Done==0&&!Aside;  // ↳ Weder erfüllt noch übersprungen.
    public double Share=>Done>0?1:(double)Math.Clamp(Progress/Need,0,1);  // ↳ Anteil für die Fortschrittsleiste.
    public string Amount=>Def.Money?$"{Euro.Show(Math.Clamp(Progress,0,Need))} von {Euro.Show(Need)}":  // ↳ Stand in Euro.
        (Def.Measure=="freund"?"Stufe ":"")+$"{Math.Clamp(Progress,0,Need):0} von {Need:0}";  // ↳ Stand in Stück, bei einer Freundschaft die Stufe wie im Fenster der Freunde.
}  // ↳ Ende von StoryPleaView
// Ansicht eines begonnenen Kapitels. Closed ist 0, solange es offen ist. Until ist der letzte Tag des Kapitels: beim offenen
// Kapitel nach der heutigen Jahreszeitlänge, beim abgeschlossenen der Tag des Abschlusses.
public sealed record StoryChapterView(ChapterDef Def,string Sender,string Role,string Letter,int Season,int Opened,int Closed,int Until,StoryPleaView[] Pleas)  // ↳ Kapitel mit Brief und Anliegen.
{  // ↳ Beginn von StoryChapterView
    public bool Open=>Closed==0;  // ↳ Das Kapitel läuft noch.
    public int Fulfilled=>Pleas.Count(p=>p.Done>0);  // ↳ Erfüllte Anliegen.
    public int Place{get;init;}  // ↳ Stelle in der erzählten Folge, ab 1 (BP-094.19). Def.Number ist die Nummer im Katalog.
}  // ↳ Ende von StoryChapterView

public sealed partial class Valley  // ↳ Talgeschichte im Hof.
{  // ↳ Beginn von Valley
    // Die Geschichte gehört zu jedem Hof im Spiel. Proben und Messungen schalten sie ausdrücklich ein.
    public bool StoryOn=>S.Chronicle?.Story!=null;  // ↳ Dieser Hof erzählt die Talgeschichte.
    public void BeginStory(){  // ↳ Schaltet die Talgeschichte für diesen Hof ein.
        var book=Annals;  // ↳ Ältere Höfe erhalten zuerst ihre Chronik.
        if(book.Story!=null)return;  // ↳ Ein zweiter Aufruf ändert nichts.
        book.Story=new();  // ↳ Das erste Kapitel beginnt am Morgen nach dem laufenden Hof.
        Revision++;  // ↳ Ansichten lesen den neuen Stand.
    }  // ↳ Ende von BeginStory
    StoryBook? Story=>S.Chronicle?.Story;  // ↳ Spielstandfeld oder null.
    // Begonnene Kapitel, das offene eingeschlossen.
    public int StoryOpened=>Story is {} b?b.Pages.Count+(b.Opened>0?1:0):0;  // ↳ Zahl der begonnenen Kapitel.
    public bool StoryFinished=>Story is {} b&&b.Pages.Count==StoryCatalogue.Chapters.Count;  // ↳ Alle Kapitel sind erzählt.
    // Name und Rolle einer Person der Geschichte, wie sie heute im Spiel heißt.
    public string StoryPerson(string key)=>key switch{  // ↳ Name der Person.
        "mira"=>Helper.Name,"emil"=>Content.Buyers["inn"].Name,  // ↳ Hofhilfe und Küche des Gasthauses.
        _=>S.People.Find(a=>a.Id==StoryCatalogue.Households[key])?.Name??key};  // ↳ Name des Haushalts.
    public static string StoryRole(string key)=>key switch{"mira"=>"Hilfe auf dem Hof","emil"=>"Küche im Gasthaus",_=>Occupation(StoryCatalogue.Households[key])};  // ↳ Rolle im Dorf.
    // Jahreszeit und Jahr einer laufenden Jahreszeit seit Spielbeginn.
    public static string StorySeason(int index)=>$"{Content.Seasons[index%4]}, Jahr {index/4+1}";  // ↳ Zum Beispiel „Herbst, Jahr 1“.
    string StoryText(string text)=>text.Replace("{spieler}",S.Name).Replace("{dorf}",S.Village);  // ↳ Setzt Name und Dorf ein.
    string StoryAmount(PleaDef d,decimal value)=>d.Money?Euro.Show(value):value.ToString("0",CultureInfo.InvariantCulture);  // ↳ Menge in Stück oder Euro.
    StoryPleaView PleaView(StoryPlea p){  // ↳ Ansicht eines Anliegens aus dem Spielstand.
        var d=StoryCatalogue.ById[p.Id];string name=StoryPerson(d.Person);  // ↳ Katalogzeile und Name.
        return new(d,name,StoryRole(d.Person),d.Task.Replace("{n}",StoryAmount(d,p.Need)).Replace("{name}",name),StoryText(d.Thanks),  // ↳ Texte mit eingesetzten Werten.
            StoryCatalogue.Progress(S,d,p),p.Need,p.Done,p.Aside);  // ↳ Fortschritt und Ausgang.
    }  // ↳ Ende von PleaView
    // Ein begonnenes Kapitel mit Nummer ab 1, null für ein noch nicht begonnenes.
    public StoryChapterView? StoryChapter(int number){  // ↳ Liefert ein Kapitel für Seite und Chronik.
        if(Story is not {} b||number<1||number>StoryOpened)return null;  // ↳ Nur begonnene Kapitel.
        var def=StoryCatalogue.Chapters[StoryCatalogue.ChapterAt(b,number)-1];bool open=number>b.Pages.Count;  // ↳ Erzähltes Kapitel an dieser Stelle und Zustand.
        var (season,opened,closed,pleas)=open?(b.Season,b.Opened,0,b.Pleas):(b.Pages[number-1].Season,b.Pages[number-1].Opened,b.Pages[number-1].Closed,b.Pages[number-1].Pleas);  // ↳ Offenes Kapitel oder Seite.
        var (begun,cue)=open?(b.Begun,b.Cue):(b.Pages[number-1].Begun,b.Pages[number-1].Cue);  // ↳ Fassung und Bezug des Briefs.
        return new(def,StoryPerson(def.Sender),StoryRole(def.Sender),StoryLetter(def,begun,cue),season,opened,closed,open?opened+F.Options.Length-1:closed,[..pleas.Select(PleaView)]){Place=number};  // ↳ Fertige Ansicht mit letztem Tag und Stelle.
    }  // ↳ Ende von StoryChapter
    // Wann das nächste Kapitel beginnt, solange keines offen ist.
    public string StoryWaiting(){  // ↳ Text für die Zeit zwischen zwei Kapiteln.
        if(Story is not {} b)return "Die Talgeschichte ist auf diesem Hof nicht eingeschaltet.";  // ↳ Nur Proben und Messungen laufen ohne Geschichte.
        if(StoryFinished)return $"Alle {StoryCatalogue.Chapters.Count} Kapitel sind erzählt. Die Hofchronik bewahrt jedes Kapitel.";  // ↳ Ende der Geschichte.
        if(b.Opened>0)return "";  // ↳ Ein Kapitel läuft.
        if(b.Pages.Count==0)return "Kapitel 1 beginnt am Morgen nach dem Hofaufbau.";  // ↳ Wartet auf den laufenden Hof.
        int gate=b.Pages[0].Season+b.Pages.Count;  // ↳ Frühester Beginn des nächsten Kapitels.
        return gate<=StoryCatalogue.SeasonIndex(F)?$"Kapitel {b.Pages.Count+1} beginnt am nächsten Morgen.":  // ↳ Die Jahreszeit ist schon erreicht.
            $"Kapitel {b.Pages.Count+1} beginnt im {Content.Seasons[gate%4]} von Jahr {gate/4+1}.";  // ↳ Höchstens ein Kapitel je Jahreszeit.
    }  // ↳ Ende von StoryWaiting
    // Kurzer Stand für das angeheftete Vorhaben.
    public string StoryLine(){  // ↳ Eine Zeile für Hinweisband und Vorhaben.
        if(Story is not {} b)return "Nicht eingeschaltet";  // ↳ Ohne Geschichte.
        if(StoryFinished)return MasterPassed>0?"Alle Kapitel erzählt   ·   Meisterbrief verdient":"Alle Kapitel erzählt";  // ↳ Ende der Geschichte, mit dem verdienten Brief.
        if(b.Opened>0)return $"Kapitel {b.Pages.Count+1}   ·   {b.Pleas.Count(p=>p.Done>0)} von {b.Pleas.Count} Anliegen";  // ↳ Offenes Kapitel mit Stand.
        if(b.Pages.Count==0)return "Beginnt nach dem Hofaufbau";  // ↳ Vor dem ersten Kapitel.
        int gate=b.Pages[0].Season+b.Pages.Count;  // ↳ Frühester Beginn des nächsten Kapitels.
        return gate<=StoryCatalogue.SeasonIndex(F)?$"Kapitel {b.Pages.Count+1} ab morgen":$"Kapitel {b.Pages.Count+1} im {Content.Seasons[gate%4]}";  // ↳ Wartezeit bis zum nächsten Kapitel.
    }  // ↳ Ende von StoryLine

    // Überspringt ein offenes Anliegen oder nimmt es wieder auf. Bis zum Kapitelende lässt sich das ändern. Ein
    // übersprungenes Anliegen kostet nichts und entfällt mit dem Kapitel.
    public Result SetPleaAside(string id,bool aside){  // ↳ Überspringen oder wieder aufnehmen.
        if(Story is not {Opened:>0} b)return No("Gerade ist kein Kapitel der Talgeschichte offen.");  // ↳ Nur im offenen Kapitel.
        int i=b.Pleas.FindIndex(p=>p.Id==id);  // ↳ Stelle des Anliegens.
        if(i<0)return No("Dieses Anliegen gehört nicht zum offenen Kapitel.");  // ↳ Fremde oder alte Anliegen bleiben unverändert.
        var plea=b.Pleas[i];  // ↳ Das gewählte Anliegen.
        if(plea.Done>0)return No("Dieses Anliegen ist schon erfüllt.");  // ↳ Erfüllte Anliegen bleiben erfüllt.
        if(plea.Aside==aside)return No(aside?"Dieses Anliegen ist schon übersprungen.":"Dieses Anliegen ist schon angenommen.");  // ↳ Nichts zu ändern.
        b.Pleas[i]=plea with{Aside=aside};  // ↳ Trägt die Wahl ein.
        if(!aside)ReviewStory();  // ↳ Ein wieder aufgenommenes Anliegen kann schon erfüllt sein.
        Revision++;  // ↳ Ansichten und Hofpost lesen den neuen Stand.
        string name=StoryCatalogue.ById[id].Title;  // ↳ Titel für die Rückmeldung.
        return Yes(aside?$"„{name}“ übersprungen. Das kostet nichts. Bis zum Ende des Kapitels kannst du es wieder aufnehmen.":$"„{name}“ wieder aufgenommen.");  // ↳ Bestätigt die Wahl.
    }  // ↳ Ende von SetPleaAside

    // Trägt erfüllte Anliegen des offenen Kapitels mit dem heutigen Tag ein. Liefert true bei einer Änderung.
    bool ReviewStory(){  // ↳ Vergleicht offene Anliegen mit den Zählern des Hofs.
        if(Story is not {Opened:>0} b)return false;  // ↳ Ohne offenes Kapitel gibt es nichts zu prüfen.
        bool changed=false;  // ↳ Noch keine Änderung.
        for(int i=0;i<b.Pleas.Count;i++){  // ↳ Alle Anliegen des Kapitels.
            var p=b.Pleas[i];  // ↳ Dieses Anliegen.
            if(p.Done>0||p.Aside||!StoryCatalogue.ById.TryGetValue(p.Id,out var d)||!StoryCatalogue.Met(S,d,p))continue;  // ↳ Nur offene, erreichte Anliegen.
            b.Pleas[i]=p with{Done=F.Day};changed=true;  // ↳ Erfüllt am heutigen Tag.
        }  // ↳ Ende der Anliegen.
        return changed;  // ↳ Meldet eine Änderung.
    }  // ↳ Ende von ReviewStory
    // In der Nacht: erfüllte Anliegen eintragen, ein beantwortetes oder abgelaufenes Kapitel schließen und das nächste
    // öffnen, sobald seine Jahreszeit erreicht ist. Das erste Kapitel beginnt am Morgen nach dem laufenden Hof. Ein Kapitel
    // läuft eine Jahreszeitlänge lang. Was danach offen ist, bleibt ohne Folgen liegen.
    void StoryNight(){  // ↳ Schließt und öffnet Kapitel beim Tageswechsel.
        if(Story is not {} b)return;  // ↳ Höfe ohne Geschichte bleiben unverändert.
        ReviewStory();  // ↳ Zuerst alles eintragen, was der Tag erfüllt hat.
        if(b.Opened>0&&(b.Pleas.All(p=>p.Done>0||p.Aside)||F.Day-b.Opened>=F.Options.Length)){  // ↳ Alles beantwortet oder die Zeit des Kapitels ist um.
            b.Pages.Add(new(b.Season,b.Opened,F.Day,[..b.Pleas.Select(p=>p.Done>0?p:p with{Aside=true})]){Chapter=b.Chapter,Begun=b.Begun,Cue=b.Cue});  // ↳ Offenes bleibt liegen, das Kapitel wird mit Nummer, Fassung und Bezug zur Seite der Chronik.
            b.Season=b.Opened=b.Chapter=0;b.Begun=false;b.Cue=null;b.Pleas=[];  // ↳ Kein Kapitel mehr offen.
            Chronicle.Award(S);  // ↳ Die Wertung „Nachbarschaft“ zählt vor dem nächsten Ausgangswert.
            if(StoryFinished&&HelpState.Goal=="story")ConfigureGuide(HelpState with{Goal=null,GoalHidden=false});  // ↳ Nach dem letzten Kapitel bleibt kein Vorhaben angeheftet.
        }  // ↳ Ende des Kapitelschlusses.
        OpenChapter(b);  // ↳ Das nächste Kapitel beginnt, sobald seine Jahreszeit erreicht ist.
        MasterNight();  // ↳ Meisterbrief: Brief zum Jahresende, Prüfung und Brief ohne Frist (BP-094.15).
    }  // ↳ Ende von StoryNight
    // Öffnet das nächste Kapitel, wenn keines läuft und seine Jahreszeit erreicht ist.
    void OpenChapter(StoryBook b){  // ↳ Höchstens ein Kapitel je Jahreszeit.
        if(b.Opened>0||b.Pages.Count>=StoryCatalogue.Chapters.Count)return;  // ↳ Ein Kapitel läuft oder alle sind erzählt.
        int now=StoryCatalogue.SeasonIndex(F);  // ↳ Laufende Jahreszeit.
        if(b.Pages.Count==0?!Established:now<b.Pages[0].Season+b.Pages.Count)return;  // ↳ Erst der laufende Hof, dann höchstens ein Kapitel je Jahreszeit.
        int place=b.Pages.Count+1,number=StoryInCatalogueOrder?place:StoryOrder.Next(StoryTold(b),StoryOrder.Begun(S));  // ↳ Stelle und gewähltes Kapitel nach dem Hof (BP-094.19).
        var chapter=StoryCatalogue.Chapters[number-1];  // ↳ Das gewählte Kapitel im Katalog.
        b.Season=now;b.Opened=F.Day;b.Chapter=number==place?0:number;b.Begun=StoryOrder.Begun(S,number)&&StoryOrder.Turns[number].Letter!="";  // ↳ Beginnt heute, Nummer nur bei Abweichung, Fassung bei begonnenem Thema.
        b.Cue=place>1&&StoryOrder.Cued(number)?StoryCue(number,b.Begun):null;  // ↳ Bezug auf Fest oder Medaille vom letzten Schautag, nicht im ersten Brief und nicht in späteren Bögen.
        b.Pleas=[..chapter.Pleas.Select(d=>new StoryPlea(d.Id,d.Lasting?StoryCatalogue.Value(S,d):0,StoryCatalogue.Scaled(d,F.Options.Length)))];  // ↳ Ausgangswerte vom Kapitelbeginn, Mengen nach der Jahreszeitlänge.
        if(b.Pages.Count==0&&HelpState.Goal==null)ConfigureGuide(HelpState with{Goal="story",GoalHidden=false});  // ↳ Ohne eigenes Vorhaben heftet das erste Kapitel die Geschichte einmal an.
        ReviewStory();  // ↳ Eine schon vorhandene Anlage erfüllt ihr Anliegen sofort.
    }  // ↳ Ende von OpenChapter

    // Merkmal für die Hofpost: begonnene und abgeschlossene Kapitel, alle erfüllten Anliegen, Briefe des Dorfrats und der
    // Tag des verdienten Meisterbriefs.
    sealed record StoryMark(int Opened,int Closed,IReadOnlySet<string> Done,int Trials=0,int Passed=0);  // ↳ Vergleichsstand der Geschichte.
    StoryMark MarkStory()=>Story is {} b?new(StoryOpened,b.Pages.Count,  // ↳ Zählt Kapitel.
        b.Pages.SelectMany(p=>p.Pleas).Concat(b.Pleas).Where(p=>p.Done>0).Select(p=>p.Id).ToHashSet(),MasterTrials.Count,MasterPassed):new(0,0,new HashSet<string>());  // ↳ Erfüllte Anliegen nach Kennung, dazu der Meisterbrief.
    // Meldungen seit dem letzten Vergleich: Dank für erfüllte Anliegen, Abschluss eines Kapitels, Briefe des Dorfrats zum
    // Meisterbrief und der Brief des neuen Kapitels. Die Hofpost zeigt die jüngste Meldung oben, deshalb steht der Brief
    // des neuen Kapitels zuletzt und die Ankündigung des Meisterbriefs direkt davor.
    IEnumerable<string> StoryNews(StoryMark before,StoryMark now){  // ↳ Texte für die Hofpost in zeitlicher Folge.
        if(Story is not {} b)yield break;  // ↳ Ohne Geschichte keine Meldungen.
        var thanks=now.Done.Except(before.Done).Select(id=>StoryCatalogue.ById[id]).OrderBy(d=>d.Row).ToArray();  // ↳ Neu erfüllte Anliegen in Katalogfolge.
        string Thanks(PleaDef d)=>$"Anliegen erfüllt · {d.Title} · {StoryPerson(d.Person)}: {StoryText(d.Thanks)}";  // ↳ Dank der Person.
        foreach(var d in thanks.Where(d=>StoryPlace(d.Chapter)<now.Opened||now.Opened==before.Opened))yield return Thanks(d);  // ↳ Zuerst der Dank im bisherigen Kapitel, nach seiner Stelle.
        if(now.Closed>before.Closed&&b.Pages.Count>=now.Closed){  // ↳ Ein Kapitel ist zu Ende.
            int done=StoryCatalogue.Fulfilled(S.Chronicle);  // ↳ Erfüllte Anliegen insgesamt.
            var page=b.Pages[now.Closed-1];int fulfilled=page.Pleas.Count(p=>p.Done>0);  // ↳ Das abgeschlossene Kapitel.
            int arc=StoryCatalogue.ArcOf(now.Closed);var (first,last)=StoryCatalogue.ArcChapters(arc);  // ↳ Abschnitt des abgeschlossenen Kapitels.
            string next=now.Opened==now.Closed?StoryWaiting():$"{StoryCatalogue.Arcs[Math.Min(arc+1,StoryCatalogue.Arcs.Length-1)]} beginnt.";  // ↳ Beginn des nächsten Abschnitts oder Ankündigung seines Briefs.
            if(now.Closed==StoryCatalogue.Chapters.Count)yield return $"Talgeschichte · {StoryCatalogue.Arcs[^1]} · Alle {StoryCatalogue.Chapters.Count} Kapitel sind erzählt. {done} von {StoryCatalogue.Pleas} Anliegen hast du erfüllt. Jedes Kapitel steht in der Hofchronik.";  // ↳ Abschluss der Geschichte nach dem letzten Jahr.
            else if(now.Closed==StoryCatalogue.FirstArc)yield return $"Talgeschichte · {StoryCatalogue.Arcs[0]} · Die ersten {StoryCatalogue.FirstArc} Kapitel sind erzählt. {done} von {StoryCatalogue.FirstArc*StoryCatalogue.PerChapter} Anliegen hast du erfüllt. "+next;  // ↳ Abschluss der ersten drei Jahre (BP-094.17).
            else if(now.Closed==last){  // ↳ Ein späteres Jahr ist erzählt (BP-094.18).
                int year=b.Pages.Skip(first-1).Take(last-first+1).Sum(p=>p.Pleas.Count(x=>x.Done>0));  // ↳ Erfüllte Anliegen dieses Jahres.
                yield return $"Talgeschichte · {StoryCatalogue.Arcs[arc]} · Kapitel {first} bis {last} sind erzählt. {year} von {(last-first+1)*StoryCatalogue.PerChapter} Anliegen dieses Jahres hast du erfüllt. "+next;  // ↳ Stand des Jahres und was folgt.
            }  // ↳ Ende des Jahresabschlusses.
            else yield return $"Talgeschichte · Kapitel {now.Closed} abgeschlossen · {fulfilled} von {page.Pleas.Count} Anliegen erfüllt."+  // ↳ Ausgang des Kapitels.
                (now.Opened==now.Closed?" "+StoryWaiting():"");  // ↳ Ohne neues Kapitel nennt die Meldung dessen Beginn, sonst folgt gleich der Brief.
        }  // ↳ Ende des Kapitelschlusses.
        foreach(var letter in MasterNews(Math.Min(before.Trials,now.Trials),before.Passed))yield return letter;  // ↳ Zwischenzeugnis, Prüfung oder verdienter Brief.
        if(before.Opened==0&&now.Opened>0)yield return MasterIntro();  // ↳ Mit dem ersten Kapitel kündigt der Dorfrat den Meisterbrief an.
        if(now.Opened>before.Opened&&StoryChapter(now.Opened) is {} c){  // ↳ Ein neues Kapitel hat begonnen.
            yield return $"Talgeschichte · {c.Def.Title} · Kapitel {c.Place} von {StoryCatalogue.Chapters.Count}. {c.Sender} schreibt: {c.Letter}";  // ↳ Brief des Kapitels mit seiner Stelle.
            foreach(var d in thanks.Where(d=>StoryPlace(d.Chapter)==now.Opened))yield return Thanks(d);  // ↳ Danach der Dank für sofort erfüllte Anliegen.
        }  // ↳ Ende des neuen Kapitels.
    }  // ↳ Ende von StoryNews
    // Eine Chronikzeile je abgeschlossenem Kapitel.
    IEnumerable<ChronicleLine> StoryLines(Func<int,int> year){  // ↳ Dauerhafte Einträge der Geschichte.
        for(int n=1;Story is {} b&&n<=b.Pages.Count;n++){  // ↳ Alle abgeschlossenen Kapitel.
            var c=StoryChapter(n)!;  // ↳ Ansicht des Kapitels.
            var names=c.Pleas.Where(p=>p.Done>0).Select(p=>p.Name).Distinct().ToArray();  // ↳ Wem der Hof geholfen hat.
            yield return new(c.Closed,year(c.Closed),"Talgeschichte",$"Kapitel {n} · {c.Def.Title}",  // ↳ Kapitel und Titel.
                $"{c.Fulfilled} von {c.Pleas.Length} Anliegen erfüllt"+(names.Length>0?" · "+string.Join(", ",names):"")+$" · begonnen im {StorySeason(c.Season)}",0);  // ↳ Ausgang und Jahreszeit.
        }  // ↳ Ende der Kapitel.
        foreach(var line in MasterLines(year))yield return line;  // ↳ Prüfungen und der verdiente Meisterbrief.
    }  // ↳ Ende von StoryLines
}  // ↳ Ende von Valley
