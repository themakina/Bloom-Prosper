using System.Globalization;  // ↳ Liest Zahlen der Tabelle unabhängig von der Landeseinstellung
using Bloom;  // ↳ Nutzt Ergebnisse und Daten des Kerns
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// BP-058.19 · Geschichten der Dorfbewohner. Jede der vier Personen erzählt fünf aufeinander aufbauende Geschichten in 25
// Kapiteln: Kapitel 1 und 2 ab Nachbarschaft, 3 und 4 ab Guter Nachbarschaft und so weiter, 9 bis 25 ab Herzensfreundschaft,
// eines nach dem anderen mit mindestens drei Tagen Abstand, ab Kapitel 11 im dritten bis fünften Bogen eine Woche. Erzählt wird beim
// Plaudern: Ist ein Kapitel fällig, steht es als Zeile „story“ unter den heutigen Gesprächszeilen, und die Kernregel nimmt es
// nach Geburtstag, Vorstellung und Fest. Fällt eine andere Zeile, etwa weil das lokale Modell wählt, zählt das Kapitel
// trotzdem, die Rückmeldung nennt es dann mit Titel. Welche Fassung die Person
// erzählt, entscheidet der Hof in diesem Augenblick: Kundenbuch, abgesagte Lieferungen, Bitten der Talgeschichte, Geschenke,
// Ernte, Anlagen, Gläser, Dorfschau, eigenes Saatgut, entdeckte Orte und auf Höfen mit Dorfleben die Haltung des Haushalts
// aus seinen Erinnerungen an Geschäfte mit dem Hof (BP-083.05) und die eingeweihten Dorfprojekte, die der Hof mit Geld und
// Ware fertig gemacht hat (BP-088.05). Manche Fassungen enden mit einer Bitte, etwa
// Tomaten zu schenken. Spätere Kapitel fragen dieselbe Bedingung ab und erzählen je nach Ausgang anders weiter. Der
// Spielstand merkt sich nur die erzählte Fassung je Kapitel und den Tag des letzten Kapitels. Geschichten buchen nichts:
// keine Punkte über das Gespräch hinaus, kein Geld und keine Ware.

// Eine Fassung eines Kapitels aus Freundschaft.psv: Haushalt, Kapitel, Kennung, Bedingungen, Titel, Text und Bitte.
public sealed record TaleRow(int Id,int Number,string Variant,IReadOnlyList<string> When,string Title,string Text,  // ↳ Leere Bedingungen kennzeichnen die letzte Fassung
    IReadOnlyList<string> Wish,string Ask);  // ↳ Bedingung und Text der Bitte, beide leer ohne Bitte

// Ein erzähltes Kapitel für die Anzeige, Texte mit den heutigen Namen.
public sealed record TaleChapter(int Number,string Title,string Text,string Ask);  // ↳ Nummer, Titel, Text und Bitte oder leer

// Was die Freundschaftsseite über die Geschichte einer Person zeigt. Nur Ablesen, nichts wird gebucht. Wish nennt die Bitte
// des zuletzt erzählten Kapitels mit ihrem heutigen Stand, Next den nächsten Schritt der Geschichte.
public sealed record FriendTale(int Told,IReadOnlyList<TaleChapter> Chapters,bool Due,string Wish,bool Granted,string Next);  // ↳ Stand der Geschichte

// Liest und prüft die Kapitelzeilen der Freundschaftstabelle. FriendCards ruft beides beim Laden auf.
public static class FriendTales  // ↳ Katalog der Geschichten
{  // ↳ Beginn von FriendTales
    public const int Chapters=25,Gap=3,Late=11,LateGap=7,TitleLength=32,AskLength=56,NameLength=22;  // ↳ Kapitel je Person in fünf Bögen (seit 23.12., vorher 20 und 15), Abstand in Tagen, erstes Kapitel und Abstand ab dem dritten Bogen, längster Titel, längste Bitte, längster Name wie Valley.Clean
    public static int Stage(int number)=>Math.Min(5,(number+1)/2);  // ↳ Freundschaftsstufe, ab der ein Kapitel erzählt wird: 1 und 2 ab Stufe 1, 9 bis 25 ab Stufe 5
    public static int GapBefore(int number)=>number>=Late?LateGap:Gap;  // ↳ Tage seit dem vorigen Kapitel: drei, im dritten bis fünften Bogen nach der höchsten Stufe eine Woche
    // Platzhalter für Namen. Die vier Haushalte heißen wie im Spielstand, Küche, Mühle und Blumen wie die Dorfanfragen.
    public static readonly IReadOnlyDictionary<string,string> Holes=new Dictionary<string,string>{  // ↳ Platzhalter und Quelle des Namens
        ["{hanna}"]="hanna",["{jonas}"]="jonas",["{ida}"]="ida",["{leon}"]="leon",  // ↳ Haushalte im Dorf, umbenennbar
        ["{emil}"]="inn",["{johann}"]="mill",["{lotte}"]="market"};  // ↳ Abnehmer der Dorfanfragen aus dem Katalog
    // Bedingungen ohne Angabe. Die übrigen tragen ihre Angabe nach einem Doppelpunkt: ernte, geschenkt, kauf, anlage, ort, projekt, kN.
    static readonly string[] plain=["kunde","stamm","absage","anliegen","liegen","liebling","abneigung","glaeser","medaille","schau","saat","zufrieden","skeptisch"];  // ↳ Einfache Bedingungen, die letzten beiden lesen die Haltung des Haushalts
    static bool Key(string s)=>s is {Length:>0 and <=16}&&s.All(c=>char.IsAsciiLetterLower(c)||char.IsAsciiDigit(c)||c=='_');  // ↳ Kennungen wie bei den Anliegen
    static InvalidDataException Bad(string what,string line)=>new("Freundschaft · "+what+" "+line);  // ↳ Eine fehlerhafte Tabelle bricht den Start ab
    // Länge eines Textes, nachdem jeder Platzhalter einen Namen der größten erlaubten Länge bekommen hat.
    public static int Worst(string text)=>Holes.Keys.Aggregate(text,(t,h)=>t.Replace(h,"")).Length+  // ↳ Text ohne Platzhalter
        Holes.Keys.Sum(h=>(text.Length-text.Replace(h,"").Length)/h.Length)*NameLength;  // ↳ plus je Vorkommen ein langer Name
    // Ein Text der Tabelle: nur erlaubte Platzhalter, keine Trenner, mit langen Namen höchstens limit Zeichen.
    internal static bool Text(string text,int low,int limit){  // ↳ Prüft Text, Titel oder Bitte, auch die eigenen Sätze beim Plaudern (FriendCards)
        string rest=Holes.Keys.Aggregate(text,(t,h)=>t.Replace(h,""));  // ↳ Text ohne erlaubte Platzhalter
        return rest.Length>=low&&!rest.Contains('{')&&!rest.Contains('}')&&!rest.Contains('·')&&!rest.Any(char.IsControl)&&Worst(text)<=limit;  // ↳ Länge und Zeichen
    }  // ↳ Ende von Text
    static string[] Conditions(string field)=>field=="–"?[]:field.Split(' ',StringSplitOptions.RemoveEmptyEntries);  // ↳ Bedingungen oder keine
    // Prüft eine Zeile kapitel|Haushalt|Kapitel|Fassung|Bedingung|Titel|Text|Bedingung der Bitte|Bitte. Den Haushalt prüft der Aufrufer.
    public static TaleRow Row(string[] a,string line){  // ↳ Liest eine Fassung
        if(a.Length!=9)throw Bad("Kapitelzeile unvollständig",line);  // ↳ Neun Felder
        int number=int.TryParse(a[2],NumberStyles.None,CultureInfo.InvariantCulture,out int n)&&n is >=1 and <=Chapters?n:throw Bad("Kapitelnummer",line);  // ↳ Kapitel 1 bis 25
        if(!Key(a[3]))throw Bad("Kennung der Fassung",line);  // ↳ Kurze Kennung aus Kleinbuchstaben
        string[] when=Conditions(a[4]),wish=Conditions(a[7]);  // ↳ Bedingungen der Fassung und der Bitte
        if(a[4]!="–"&&(when.Length is 0 or >3||when.Distinct().Count()!=when.Length||!when.All(w=>Known(w,number))))throw Bad("Bedingung",line);  // ↳ Höchstens drei bekannte Bedingungen
        if(a[7]!="–"&&(wish.Length!=1||Back(wish[0])>0||wish[0].StartsWith("projekt:",StringComparison.Ordinal)||!Known(wish[0],number)))throw Bad("Bedingung der Bitte",line);  // ↳ Genau eine Bedingung ohne Rückbezug und ohne Dorfprojekt, denn ein Vorhaben wartet auf das vorige und lässt sich nicht jederzeit erfüllen
        if((a[7]=="–")!=(a[8]=="–")||a[8]!="–"&&!Text(a[8],6,AskLength))throw Bad("Bitte",line);  // ↳ Bitte mit Bedingung und kurzem Text oder gar nicht
        if(!Text(a[5],4,TitleLength)||!Text(a[6],8,Valley.FriendLineLength))throw Bad("Titel oder Text",line);  // ↳ Auch mit langen Namen eine Gesprächszeile
        return new(int.Parse(a[1],CultureInfo.InvariantCulture),number,a[3],when,a[5],a[6],wish,a[8]=="–"?"":a[8]);  // ↳ Geprüfte Fassung
    }  // ↳ Ende von Row
    // Eine einzelne Bedingung ist bekannt, wenn ihr Name und ihre Angabe stimmen. Rückbezüge gelten nur für frühere Kapitel.
    static bool Known(string w,int number){  // ↳ Prüft Name und Angabe
        if(plain.Contains(w))return true;  // ↳ Einfache Bedingung
        int colon=w.IndexOf(':');if(colon<=0)return false;  // ↳ Sonst Name und Angabe
        string head=w[..colon],arg=w[(colon+1)..];  // ↳ Name und Angabe
        bool Goods()=>arg.Split(',') is {Length:>=1 and <=4} goods&&goods.Distinct().Count()==goods.Length&&  // ↳ Ein bis vier verschiedene Waren
            goods.All(k=>Valley.Content.Goods.ContainsKey(k)&&Valley.Produce(k));  // ↳ Nur eigene Erzeugnisse
        return head switch{  // ↳ Je Name die passende Prüfung
            "ernte" or "geschenkt"=>Goods(),  // ↳ In der Hofsammlung oder dieser Person geschenkt
            "kauf"=>int.TryParse(arg,NumberStyles.None,CultureInfo.InvariantCulture,out int units)&&units is >=1 and <=1000,  // ↳ Stückzahl des Haushalts
            "anlage"=>Valley.Plannable(arg),  // ↳ Anlage, die der Hof bauen kann
            "ort"=>RegionHistory.Find(arg)!=null,  // ↳ Ort aus der Geschichte der Region
            "projekt"=>Valley.ProjectSpec(arg)!=null,  // ↳ Vorhaben aus Dorfprojekte.psv, ein falscher Schlüssel hält den Start an
            _=>head.Length>=2&&head[0]=='k'&&int.TryParse(head[1..],NumberStyles.None,CultureInfo.InvariantCulture,out int k)&&k>=1&&k<number&&Key(arg)};  // ↳ Rückbezug auf ein früheres Kapitel
    }  // ↳ Ende von Known
    static int Back(string w)=>w.Length>2&&w[0]=='k'&&w.IndexOf(':') is var c&&c>1&&int.TryParse(w[1..c],NumberStyles.None,CultureInfo.InvariantCulture,out int k)?k:0;  // ↳ Kapitel eines Rückbezugs oder 0
    // Ordnet die Fassungen eines Haushalts nach Kapiteln und prüft: jedes Kapitel vorhanden, Kennungen einmalig, genau eine
    // Fassung ohne Bedingung und diese als letzte, Rückbezüge nur auf vorhandene Fassungen.
    public static IReadOnlyList<IReadOnlyList<TaleRow>> Book(int id,IEnumerable<TaleRow> rows){  // ↳ Kapitel eines Haushalts
        var all=rows.Where(r=>r.Id==id).ToList();  // ↳ Fassungen in Tabellenfolge
        var book=Enumerable.Range(1,Chapters).Select(n=>(IReadOnlyList<TaleRow>)all.Where(r=>r.Number==n).ToArray()).ToArray();  // ↳ Je Kapitel seine Fassungen
        for(int i=0;i<Chapters;i++){  // ↳ Prüft jedes Kapitel
            var c=book[i];  // ↳ Fassungen dieses Kapitels
            if(c.Count==0||c.Select(r=>r.Variant).Distinct().Count()!=c.Count||c.Count(r=>r.When.Count==0)!=1||c[^1].When.Count!=0)  // ↳ Vorhanden, einmalig, eine letzte Fassung ohne Bedingung
                throw new InvalidDataException($"Freundschaft · Kapitel {i+1} bei {id} unvollständig");  // ↳ Eine fehlerhafte Tabelle bricht den Start ab
            foreach(var w in c.SelectMany(r=>r.When).Where(w=>Back(w)>0))  // ↳ Rückbezüge dieses Kapitels
                if(!book[Back(w)-1].Any(r=>r.Variant==w[(w.IndexOf(':')+1)..]))throw new InvalidDataException($"Freundschaft · Rückbezug {w} bei {id}");  // ↳ Die frühere Fassung muss es geben
        }  // ↳ Ende der Kapitel
        return book;  // ↳ Kapitel 1 bis 25
    }  // ↳ Ende von Book
    // Gehört eine Fassung zu diesem Kapitel des Haushalts? Für die Ladeprüfung des Spielstands.
    public static bool Exists(int id,int number,string variant)=>FriendCards.Card(id).Tales[number-1].Any(r=>r.Variant==variant);  // ↳ Bekannte Fassung
}  // ↳ Ende von FriendTales

public sealed partial class Valley  // ↳ Ergänzt das Tal um die Geschichten der Dorfbewohner
{  // ↳ Beginn von Valley
    // Setzt die heutigen Namen in einen Text der Tabelle ein. Öffentlich für die Breitenprobe des Fensters.
    public string TaleText(string text)=>FriendTales.Holes.Aggregate(text,(t,h)=>t.Replace(h.Key,StoryCatalogue.Households.TryGetValue(h.Value,out int id)?  // ↳ Jeder Platzhalter
        Who(id):Content.Buyers[h.Value].Name));  // ↳ Haushalt aus dem Spielstand oder Abnehmer aus dem Katalog
    // Bitten der Person in der Talgeschichte, in abgeschlossenen Kapiteln und im offenen.
    IEnumerable<StoryPlea> TalePleas(int id)=>Story is {} b?b.Pages.SelectMany(p=>p.Pleas).Concat(b.Pleas).Where(p=>  // ↳ Alle Anliegen des Hofs
        StoryCatalogue.ById.TryGetValue(p.Id,out var d)&&StoryCatalogue.Households.GetValueOrDefault(d.Person)==id):[];  // ↳ Nur die dieser Person
    // Trifft eine Bedingung heute zu? Gelesen wird nur der Spielstand, nichts wird gebucht.
    internal bool TaleHolds(int id,Friend? f,string w){  // ↳ Prüft eine Bedingung, für Proben lesbar
        int colon=w.IndexOf(':');string head=colon>0?w[..colon]:w,arg=colon>0?w[(colon+1)..]:"";  // ↳ Name und Angabe der Bedingung
        return head switch{  // ↳ Je Name
            "kunde"=>PatronOf(id)?.Tier(F.Day)>=1,  // ↳ Der Haushalt kauft heute mindestens als Bekannt bei dir
            "stamm"=>PatronOf(id)?.Tier(F.Day)>=2,  // ↳ Heute Stammkunde
            "absage"=>PatronOf(id)?.Letdowns>0,  // ↳ Du hast eine gewählte Lieferung an den Haushalt abgesagt
            "anliegen"=>TalePleas(id).Any(p=>p.Done>0),  // ↳ Eine Bitte der Person in der Talgeschichte erfüllt
            "liegen"=>TalePleas(id).Any(p=>p.Done==0&&p.Aside),  // ↳ Eine Bitte der Person übersprungen oder verfallen
            "liebling"=>f?.Learned.Any(k=>Taste(id,k)==GiftTaste.Loved)==true,  // ↳ Ein Lieblingsgeschenk geschenkt
            "abneigung"=>f?.Learned.Any(k=>Taste(id,k)==GiftTaste.Disliked)==true,  // ↳ Etwas geschenkt, das die Person ablehnt
            "glaeser"=>(S.Chronicle?.Jars??0)+F.Log.Made.Values.Sum()>0,  // ↳ Eingekocht, heute eingeschlossen, wie das Maß der Talgeschichte
            "medaille"=>Chronicle.Measure(S,"schau")>0,  // ↳ Eine Medaille der Dorfschau
            "schau"=>S.Chronicle?.Judged.Count>0,  // ↳ Ein Stück bei einer Dorfschau eingereicht
            "saat"=>Chronicle.Measure(S,"saat")>0,  // ↳ Eigenes Saatgut gewonnen
            "zufrieden"=>MoodWord(Attitude(id)) is "zufrieden" or "dankbar" or "begeistert",  // ↳ Haltung heute mindestens zufrieden, wie das Wort im Fenster. Ohne Dorfleben immer neutral
            "skeptisch"=>MoodWord(Attitude(id)) is "skeptisch" or "enttäuscht" or "verärgert",  // ↳ Haltung heute höchstens skeptisch, ab hier ist auch eine Aussprache möglich
            "ernte"=>arg.Split(',').Any(k=>F.Collection.GetValueOrDefault(k)>0),  // ↳ Eine der Waren in der Hofsammlung
            "geschenkt"=>f!=null&&arg.Split(',').Any(f.Learned.Contains),  // ↳ Eine der Waren dieser Person geschenkt
            "kauf"=>(PatronOf(id)?.Units??0)>=int.Parse(arg,CultureInfo.InvariantCulture),  // ↳ So viele Stück hat der Haushalt bei dir gekauft
            "anlage"=>S.Sites.Any(b=>b.Owner==0&&b.Kind==arg),  // ↳ Die Anlage steht auf dem eigenen Hof
            "ort"=>RegionFound().Any(r=>r.Find.Key==arg),  // ↳ Der Ort ist entdeckt
            "projekt"=>ProjectOpened(arg),  // ↳ Das Dorfprojekt ist eingeweiht, das gibt es nur mit Dorfleben und nur nach Geld und Ware vom Hof
            _=>f?.Tales is {} told&&int.Parse(head[1..],CultureInfo.InvariantCulture)-1 is var i&&i<told.Count&&told[i]==arg};  // ↳ Frühere Fassung eines Kapitels
    }  // ↳ Ende von TaleHolds
    // Die Fassung, die die Person heute als nächstes Kapitel erzählen würde, oder null: ohne nötige Freundschaftsstufe, nach
    // dem letzten Kapitel, vor Ablauf des Abstands oder bei einer Person außerhalb der vier Haushalte.
    internal TaleRow? TaleDue(int id){  // ↳ Fälliges Kapitel in seiner heutigen Fassung
        if(id is <2 or >5||id>=S.People.Count||FriendOf(id) is not {} f)return null;  // ↳ Ohne Freundschaft keine Geschichte
        int told=f.Tales?.Count??0;  // ↳ Schon erzählte Kapitel
        if(told>=FriendTales.Chapters||f.Reached<FriendTales.Stage(told+1)||told>0&&F.Day-f.TaleDay<FriendTales.GapBefore(told+1))return null;  // ↳ Fertig, Stufe fehlt oder zu früh
        return FriendCards.Card(id).Tales[told].First(r=>r.When.All(w=>TaleHolds(id,f,w)));  // ↳ Erste Fassung, deren Bedingungen heute gelten
    }  // ↳ Ende von TaleDue
    internal string? TaleLine(int id)=>TaleDue(id) is {} row?TaleText(row.Text):null;  // ↳ Gesprächszeile des fälligen Kapitels
    public bool TaleReady(int id)=>TaleDue(id)!=null;  // ↳ Das nächste Gespräch erzählt ein Kapitel, für Personenkarte und Fenster
    // Schreibt das erzählte Kapitel fest. Chat ruft das bei jedem Gespräch mit fälligem Kapitel, gleich welche Zeile fiel.
    // named: Eine andere Zeile fiel, die Rückmeldung nennt das Kapitel deshalb hier. Die Bitte folgt in beiden Fällen.
    string TaleTold(Friend f,TaleRow row,bool named){  // ↳ Merkt Fassung und Tag
        (f.Tales??=[]).Add(row.Variant);f.TaleDay=F.Day;  // ↳ Die Fassung steht im Spielstand, spätere Kapitel lesen sie
        return (named?$"   ·   Kapitel {row.Number} von {FriendTales.Chapters}: {row.Title}":"")+(row.Ask!=""?$"   ·   Bitte: {TaleText(row.Ask)}":"");  // ↳ Für die Rückmeldung des Gesprächs
    }  // ↳ Ende von TaleTold
    // Stand einer Bitte: Fortschritt beim Verkauf an den Haushalt, sonst offen oder erfüllt.
    string TaleWish(int id,Friend? f,TaleRow row,out bool granted){  // ↳ Bitte mit ihrem heutigen Stand
        granted=row.Wish.Count==1&&TaleHolds(id,f,row.Wish[0]);  // ↳ Die Bedingung der Bitte gilt heute
        string state=granted?"erfüllt":row.Wish[0].StartsWith("kauf:",StringComparison.Ordinal)?  // ↳ Verkäufe zählen mit
            $"{PatronOf(id)?.Units??0} von {row.Wish[0][5..]}":"offen";  // ↳ Gekaufte Stück bis zur Bitte
        return $"Bitte: {TaleText(row.Ask)}   ·   {state}";  // ↳ Zeile für die Freundschaftsseite
    }  // ↳ Ende von TaleWish
    // Ablesen für die Freundschaftsseite: erzählte Kapitel mit heutigen Namen, die letzte Bitte und der nächste Schritt.
    public FriendTale FriendTale(int id){  // ↳ Stand der Geschichte einer Person
        var f=FriendOf(id);var told=f?.Tales??[];var card=FriendCards.Card(id);  // ↳ Freundschaft, erzählte Fassungen und Angaben
        var rows=told.Select((v,i)=>card.Tales[i].First(r=>r.Variant==v)).ToArray();  // ↳ Erzählte Fassungen in ihrer Folge
        var chapters=rows.Select(r=>new TaleChapter(r.Number,r.Title,TaleText(r.Text),r.Ask==""?"":TaleText(r.Ask))).ToArray();  // ↳ Mit den heutigen Namen
        bool granted=false;string wish=rows.Length>0&&rows[^1].Ask!=""?TaleWish(id,f,rows[^1],out granted):"";  // ↳ Bitte des letzten Kapitels mit Stand
        int next=told.Count+1,level=f?.Reached??0,wait=told.Count==0?0:FriendTales.GapBefore(next)-(F.Day-(f?.TaleDay??0));  // ↳ Nächstes Kapitel, Stufe und Wartetage
        bool due=TaleReady(id);  // ↳ Heute erzählbar
        string line=told.Count>=FriendTales.Chapters?$"Alle {FriendTales.Chapters} Kapitel erzählt.":due?$"Kapitel {next} erzählt {Who(id)} beim nächsten Plaudern.":  // ↳ Fertig oder fällig
            level<FriendTales.Stage(next)?$"Kapitel {next} folgt ab {FriendNames[FriendTales.Stage(next)]}.":wait==1?$"Kapitel {next} folgt morgen.":$"Kapitel {next} folgt in {wait} Tagen.";  // ↳ Stufe oder Abstand fehlt
        return new(told.Count,chapters,due,wish,granted,line);  // ↳ Fertige Ansicht
    }  // ↳ Ende von FriendTale
}  // ↳ Ende von Valley
