using System.Globalization;  // ↳ Liest Zahlen der Datentabelle unabhängig von der Landeseinstellung
using System.Text.Json.Serialization;  // ↳ Lässt neue Speicherfelder weg, solange sie leer sind
using Bloom;  // ↳ Importiert Bloom
using static Bloom.Result;  // ↳ Importiert Bloom.Result
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Freundschaft im Dorf (BP-058.01, BP-058.15 bis BP-058.17, Geschichten BP-058.19 in VillageTales.cs). Die Hoffigur pflegt persönliche Beziehungen zu den vier
// Dorfhaushalten. Punkte entstehen nur aus echten Begegnungen und Geschenken. Sie verändern weder Vertrauen noch
// Treuepunkte, Gebote, Preise oder Lieferpflichten. Briefe und Gegengeschenke kommen beim Erreichen einer Stufe, das
// Nachlassen ohne Kontakt rechnet der Kern beim Lesen. Deshalb braucht die Freundschaft keinen eigenen Tageshaken.

public enum GiftTaste { Disliked, Neutral, Liked, Loved }  // ↳ Wirkung eines Geschenks von Abneigung bis Lieblingsgeschenk

// Speicherteil einer Freundschaft. Die Punkte gelten am letzten Kontakttag.
public sealed class Friend  // ↳ Freundschaft der Hoffigur mit einem Dorfhaushalt
{  // ↳ Beginn von Friend
    public int Id;  // ↳ Dorfhaushalt 2 bis 5
    public int Points;  // ↳ Punkte am letzten Kontakttag, nie unter der erreichten Stufe
    public int Contact;  // ↳ Letzter Tag mit Gespräch oder Geschenk, 0 für noch nie
    public int Talked;  // ↳ Tag des letzten Plauderns, 0 für noch nie
    public int Minute;  // ↳ Spielminute des letzten Plauderns für die Gesprächsgeste der Figuren
    public string Line="";  // ↳ Zuletzt gesagte Zeile für die Anzeige
    public int Reached;  // ↳ Höchste erreichte Stufe von 0 bis 5
    public List<int> Gifts=[];  // ↳ Tage der gewöhnlichen Geschenke der letzten sieben Tage
    public int BirthdayGift;  // ↳ Tag des letzten Geburtstagsgeschenks, 0 für noch nie
    public List<string> Learned=[];  // ↳ Waren, deren Wirkung die Hoffigur beim Schenken erlebt hat
    public int Seeded;  // ↳ Tag des letzten Saatguts zur Jahreszeit ab Stufe 5, 0 für noch nie
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public List<string>? Tales;  // ↳ Erzählte Fassung je Kapitel der Geschichte (BP-058.19), fehlt vor dem ersten Kapitel
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int TaleDay;  // ↳ Tag des zuletzt erzählten Kapitels, 0 vor dem ersten
    // Prüft den Speicherteil beim Laden. Zeitpunkte, Stufe, Geschenke und gemerkte Waren bleiben in ihren Grenzen.
    internal bool Valid(int day)=>Id is >=2 and <=5&&Points is >=0 and <=Valley.FriendMax&&  // ↳ Haushalt und Punkte liegen im erlaubten Bereich
        Reached==Valley.FriendLevelOf(Points)&&(Contact>0||Points==0)&&Contact>=0&&Contact<=day&&  // ↳ Die Stufe folgt aus den Punkten, Punkte nur nach einem Kontakt
        Talked>=0&&Talked<=Contact&&Minute is >=0 and <1440&&Line!=null&&Line.Length<=Valley.FriendLineLength&&  // ↳ Das letzte Gespräch liegt nicht nach dem letzten Kontakt
        !Line.Any(char.IsControl)&&(Talked>0||Line=="")&&Gifts!=null&&Gifts.Count<=Valley.FriendGiftsPerWeek&&  // ↳ Eine Zeile gibt es nur nach einem Gespräch
        Gifts.All(d=>d>=1&&d<=Contact)&&Gifts.Distinct().Count()==Gifts.Count&&BirthdayGift>=0&&BirthdayGift<=Contact&&  // ↳ Geschenktage liegen bis zum letzten Kontakt
        !Gifts.Contains(BirthdayGift)&&Learned!=null&&Learned.Count<=Valley.FriendLearned&&  // ↳ Ein Tag zählt nur einmal als Geschenk
        Learned.Distinct().Count()==Learned.Count&&Learned.All(k=>k!=null&&Valley.Content.Goods.ContainsKey(k))&&  // ↳ Gemerkt werden nur bekannte Waren
        Seeded>=0&&Seeded<=Contact&&(Seeded==0||Reached==5)&&  // ↳ Saatgut zur Jahreszeit gibt es nur bei einem Kontakt ab Herzensfreundschaft
        (Tales==null?TaleDay==0:Tales.Count is >=1 and <=FriendTales.Chapters&&FriendTales.Stage(Tales.Count)<=Reached&&  // ↳ Kapitel nur, soweit die Stufe sie freigibt
        TaleDay>=1&&TaleDay<=Talked&&Tales.Select((v,i)=>v!=null&&FriendTales.Exists(Id,i+1,v)).All(ok=>ok));  // ↳ Erzählt beim Plaudern, nur bekannte Fassungen
}  // ↳ Ende von Friend

// Alle Freundschaften eines Hofs. Fehlt bei Höfen, deren Hoffigur noch mit niemandem geplaudert hat.
public sealed class FriendLedger  // ↳ Speicherteil der Freundschaften im Spielstand
{  // ↳ Beginn von FriendLedger
    public List<Friend> People=[];  // ↳ Höchstens ein Eintrag je Dorfhaushalt
    internal bool Valid(int day)=>People is {Count:>=1 and <=4}&&People.All(f=>f!=null&&f.Valid(day))&&  // ↳ Jeder Eintrag ist für sich gültig
        People.Select(f=>f.Id).Distinct().Count()==People.Count;  // ↳ Kein Haushalt erscheint doppelt
}  // ↳ Ende von FriendLedger

// Feste Angaben je Dorfhaushalt aus Freundschaft.psv: Vorstellung, Geburtstag, Lieblingsgeschenke, Abneigung, Gegengeschenk,
// Tipp, Briefe, Kapitel der Geschichte und die eigenen Sätze beim Plaudern. Die Lieblingsgeschenke sind bewusst wenige, damit
// sie im Spiel etwas Besonderes bleiben.
public sealed record NeighbourCard(int Id,string Hello,int BirthSeason,int BirthPart,IReadOnlyList<string> Loves,IReadOnlyList<string> Dislikes,  // ↳ Datenzeile einer Person
    string DislikeReason,string Seed,string Tip,IReadOnlyList<string> Letters,IReadOnlyList<IReadOnlyList<TaleRow>> Tales,  // ↳ Briefe für Stufe 1 bis 5, Fassungen der Kapitel 1 bis 15
    IReadOnlyDictionary<string,IReadOnlyList<string>> Voice);  // ↳ Eigene Sätze je Anlass wie „weather|rain“ (BP-058.15)

public static class FriendCards  // ↳ Lädt die festen Angaben der vier Dorfhaushalte
{  // ↳ Beginn von FriendCards
    public static readonly string[] Tips=["wunsch","wetter","haustuer","markt"];  // ↳ Erlaubte Arten des Tipps ab Stufe 2
    // Anlässe der eigenen Stimme beim Plaudern (BP-058.15): Kennung der Gesprächszeile, Fall und die Platzhalter, die jeder Satz nennt.
    // Die drei Anlässe zum eigenen Tag (BP-058.18) und die Grüße am Markttag und beim Wanderhändler stehen am Ende, so beginnt
    // die Reihe der übrigen Anlässe wie bisher.
    public static readonly (string Key,string[] Holes)[] Voices=[("birthday|today",[]),("feast|today",["{fest}"]),("weather|sun",[]),("weather|cloud",[]),("weather|mist",[]),("weather|rain",[]),("weather|snow",[]),  // ↳ Geburtstag, Fest und Wetter von heute
        ("season|any",["{zeit}","{ware}"]),("farm|ripe1",[]),("farm|ripe",["{n}"]),("farm|growing1",[]),("farm|growing",["{n}"]),  // ↳ Jahreszeit mit Ware und der Blick auf den Hof
        ("patron|today",[]),("patron|yesterday",[]),("patron|days",["{n}"]),("show|today",["{schau}"]),("show|tomorrow",["{schau}"]),("show|soon",["{schau}","{n}"]),  // ↳ Einkauf und Dorfschau
        ("neighbour|work",[]),("neighbour|winter",[]),("neighbour|rest",[]),  // ↳ Der eigene Tag: Arbeit, Arbeit im Winter und Ruhetag
        ("market|today",[]),("trader|today",[])];  // ↳ Gruß am Markttag und beim Wanderhändler
    public static int VoiceIndex(string key)=>Array.FindIndex(Voices,v=>v.Key==key);  // ↳ Stelle des Anlasses in der Liste, −1 für einen unbekannten
    // Ansage für morgen hinter dem Wettersatz. Sie ist für alle Personen gleich, nur der Satz zum heutigen Wetter ist eigen.
    public static readonly IReadOnlyDictionary<string,string> Tomorrow=new Dictionary<string,string>{["rain"]="Morgen soll es regnen.",["snow"]="Morgen soll es schneien.",  // ↳ Regen oder Schnee
        ["mist"]="Morgen früh soll Nebel aufziehen.",["cloud"]="Morgen soll es bewölkt sein.",["sun"]="Morgen soll die Sonne scheinen."};  // ↳ Nebel, Wolken oder Sonne
    // Setzt Zahl, Dorfschau, Jahreszeit, Ware und Fest ein. Die Namen der Personen setzt Valley.TaleText danach ein.
    public static string Fill(string text,int n,string show,string season,string ware,string fest)=>text.Replace("{n}",n.ToString(CultureInfo.InvariantCulture))  // ↳ Zahl der Beete, Tage oder Einkaufstage
        .Replace("{schau}",show).Replace("{zeit}",season).Replace("{ware}",ware).Replace("{fest}",fest);  // ↳ Name der Schau, Jahreszeit, Ware und Fest
    // Ein Satz mit den längsten möglichen Angaben, für die Längenprüfung beim Laden und die Breitenprobe des Fensters.
    public static string Longest(string text)=>Fill(text,9999,ShowBook.Names.MaxBy(n=>n.Length)!,Valley.Content.Seasons.MaxBy(n=>n.Length)!,  // ↳ Vierstellige Zahl, längste Schau und Jahreszeit
        Valley.Content.Goods.Values.Select(g=>g.Name).MaxBy(n=>n.Length)!,Valley.EventCatalog.Where(e=>e.Fixed).Select(e=>e.Name).MaxBy(n=>n.Length)!);  // ↳ längster Warenname und längstes Fest
    // Prüft eine Zeile stimme|Haushalt|Thema|Fall|Satz: bekannter Anlass, jeder seiner Platzhalter, sonst nur Namen wie bei den
    // Kapiteln. Mit den längsten Angaben bleibt der Satz eine Gesprächszeile, beim Wetter samt der längsten Ansage für morgen.
    static bool Spoken(string[] a){  // ↳ Den Haushalt prüft der Aufrufer
        int at=VoiceIndex(a[2]+"|"+a[3]);  // ↳ Thema und Fall
        if(a.Length!=5||at<0||!Voices[at].Holes.All(a[4].Contains))return false;  // ↳ Fünf Felder, bekannter Anlass, alle seine Platzhalter
        int room=Valley.FriendLineLength-(a[2]=="weather"?1+Tomorrow.Values.Max(t=>t.Length):0);  // ↳ Beim Wetter bleibt Platz für die Ansage
        return FriendTales.Text(Longest(a[4]),8,room);  // ↳ Nur Namen als weitere Platzhalter, keine Trenner, längste Fassung passt
    }  // ↳ Ende von Spoken
    public static readonly IReadOnlyDictionary<int,NeighbourCard> All=Read();  // ↳ Wird einmal beim ersten Zugriff gelesen und geprüft
    public static NeighbourCard Card(int id)=>All[id];  // ↳ Liefert die Angaben eines Haushalts 2 bis 5
    static bool Text(string s)=>s.Length is >=8 and <=Valley.FriendLineLength&&!s.Contains('·')&&!s.Contains('|')&&!s.Any(char.IsControl);  // ↳ Texte passen in eine Gesprächszeile und enthalten keine Trenner
    static int Number(string s,int low,int high)=>int.TryParse(s,NumberStyles.None,CultureInfo.InvariantCulture,out int n)&&n>=low&&n<=high?n:  // ↳ Liest eine ganze Zahl im erlaubten Bereich
        throw new InvalidDataException("Freundschaft · Zahl außerhalb des Bereichs: "+s);  // ↳ Eine fehlerhafte Tabelle bricht den Start ab
    static IReadOnlyDictionary<int,NeighbourCard> Read(){  // ↳ Liest Freundschaft.psv aus der Programmdatei
        using var stream=typeof(FriendCards).Assembly.GetManifestResourceStream("Freundschaft.psv")!;  // ↳ Die Tabelle ist als Ressource eingebettet
        using var file=new StreamReader(stream);  // ↳ Liest die Tabelle zeilenweise
        Dictionary<int,string[]> people=[];  // ↳ Personenzeilen je Haushalt
        Dictionary<(int,int),string> letters=[];  // ↳ Briefe je Haushalt und Stufe
        List<TaleRow> tales=[];  // ↳ Fassungen der Kapitel aller Haushalte in Tabellenfolge
        bool Keep(TaleRow tale){tales.Add(tale);return true;}  // ↳ Merkt eine geprüfte Fassung
        Dictionary<(int,string),List<string>> voices=[];  // ↳ Eigene Sätze je Haushalt und Anlass in Tabellenfolge
        bool Say(int id,string[] a){  // ↳ Merkt einen geprüften Satz der eigenen Stimme
            if(!Spoken(a))return false;  // ↳ Unbekannter Anlass, fehlender Platzhalter oder zu lang
            if(!voices.TryGetValue((id,a[2]+"|"+a[3]),out var said))voices[(id,a[2]+"|"+a[3])]=said=[];  // ↳ Erster Satz zu diesem Anlass
            if(said.Contains(a[4]))return false;said.Add(a[4]);return true;  // ↳ Derselbe Satz zweimal ist ein Fehler
        }  // ↳ Ende von Say
        while(file.ReadLine() is {} raw){  // ↳ Geht jede Zeile durch
            string line=raw.Trim();  // ↳ Entfernt Leerraum am Rand
            if(line.Length==0||line[0]=='#')continue;  // ↳ Überspringt Leerzeilen und Erläuterungen
            var a=line.Split('|');  // ↳ Zerlegt die Zeile in ihre Felder
            if(a.Length<4||a.Any(string.IsNullOrWhiteSpace))throw new InvalidDataException("Freundschaft · unvollständige Zeile "+line);  // ↳ Kein Feld darf fehlen
            int id=Number(a[1],2,5);  // ↳ Nur die vier Dorfhaushalte haben Freundschaften
            bool added=a[0] switch{  // ↳ Ordnet die Zeile nach ihrer Art zu
                "person"=>a.Length==10&&people.TryAdd(id,a),  // ↳ Eine Personenzeile je Haushalt
                "brief"=>a.Length==4&&Text(a[3])&&letters.TryAdd((id,Number(a[2],1,5)),a[3]),  // ↳ Ein Brief je Haushalt und Stufe
                "kapitel"=>Keep(FriendTales.Row(a,line)),  // ↳ Fassung eines Kapitels (BP-058.19), doppelte Kennungen prüft FriendTales.Book
                "stimme"=>Say(id,a),  // ↳ Eigener Satz beim Plaudern (BP-058.15)
                _=>false};  // ↳ Unbekannte Arten sind ein Fehler
            if(!added)throw new InvalidDataException("Freundschaft · unbekannte oder doppelte Zeile "+line);  // ↳ Doppelte oder fehlerhafte Zeilen brechen ab
        }  // ↳ Ende der Zeilen
        Dictionary<int,NeighbourCard> all=[];  // ↳ Fertige Angaben je Haushalt
        for(int id=2;id<=5;id++){  // ↳ Jeder Dorfhaushalt braucht eine vollständige Karte
            if(!people.TryGetValue(id,out var p))throw new InvalidDataException("Freundschaft · Person fehlt "+id);  // ↳ Ohne Personenzeile kein Start
            string[] dislikes=p[5].Split(' ',StringSplitOptions.RemoveEmptyEntries);  // ↳ Abneigungen als Warenschlüssel
            string[] loves=p[9].Split(' ',StringSplitOptions.RemoveEmptyEntries);  // ↳ Lieblingsgeschenke als Warenschlüssel
            if(loves.Length is <3 or >6||loves.Distinct().Count()!=loves.Length||!loves.All(k=>Valley.Content.Goods.ContainsKey(k)&&Valley.Produce(k))||loves.Intersect(dislikes).Any())  // ↳ Wenige eigene Erzeugnisse, keine doppelt, keine zugleich abgelehnt
                throw new InvalidDataException("Freundschaft · Lieblingsgeschenke ungültig "+id);  // ↳ Eine fehlerhafte Tabelle bricht den Start ab
            // Bis zu zwölf Abneigungen, damit eine Abneigung gegen Fisch alle neun Fischarten des Tals nennen kann (BP-047.14).
            if(!Text(p[2])||!Text(p[6])||dislikes.Length is <1 or >12||!dislikes.All(Valley.Content.Goods.ContainsKey)||  // ↳ Texte und Abneigungen müssen gültig sein
               !Valley.Content.Crop(p[7])||!Tips.Contains(p[8]))throw new InvalidDataException("Freundschaft · Person unvollständig "+id);  // ↳ Gegengeschenk ist eine Kultur, der Tipp eine bekannte Art
            var mail=Enumerable.Range(1,5).Select(n=>letters.TryGetValue((id,n),out var t)?t:throw new InvalidDataException($"Freundschaft · Brief {n} fehlt bei {id}")).ToArray();  // ↳ Für jede Stufe ein Brief
            var voice=Voices.ToDictionary(v=>v.Key,v=>(IReadOnlyList<string>)(voices.TryGetValue((id,v.Key),out var said)?said:  // ↳ Zu jedem Anlass mindestens ein eigener Satz
                throw new InvalidDataException($"Freundschaft · Stimme {v.Key} fehlt bei {id}")));  // ↳ Sonst bricht der Start ab
            all[id]=new(id,p[2],Number(p[3],0,3),Number(p[4],1,12),loves,dislikes,p[6],p[7],p[8],mail,FriendTales.Book(id,tales),voice);  // ↳ Legt die geprüfte Karte mit allen 15 Kapiteln und der eigenen Stimme ab
        }  // ↳ Ende der Haushalte
        return all;  // ↳ Liefert die vier Karten
    }  // ↳ Ende von Read
}  // ↳ Ende von FriendCards

public sealed record ChatLine(string Id,string Text);  // ↳ Eine erlaubte Gesprächszeile mit fester Kennung

// Was die Freundschaftsseite über eine Person zeigt. Nur Ablesen, nichts wird gebucht.
public sealed record FriendView(int Id,string Name,int Points,int Level,string Stage,int Floor,int Next,bool TalkedToday,string Line,  // ↳ Stand der Freundschaft
    int GiftsThisWeek,bool GiftToday,bool BirthdayKnown,string Birthday,bool BirthdayToday,string Meet,int IdleDays);  // ↳ Geschenke, Geburtstag und Begegnung

public sealed partial class Valley  // ↳ Ergänzt das Tal um Freundschaften
{  // ↳ Beginn von Valley
    public const int FriendMax=1000,FriendTalk=12,FriendGrace=7,FriendFade=3,FriendGiftsPerWeek=2;  // ↳ Höchstwert, Punkte je Gespräch, Schonfrist, Nachlassen je Tag, Geschenke je Woche
    public const int FriendLearned=64,FriendLineLength=160,FriendRelief=3,FriendSeeds=3,FriendSeasonSeeds=2,FriendGesture=4;  // ↳ Gemerkte Waren, Zeilenlänge, Müdigkeit, Saatgut, Gestendauer in Spielminuten
    public const double FriendReach=3,FriendDoor=2.5;  // ↳ Höchstabstand draußen und an der Haustür in Metern
    public static readonly int[] FriendSteps=[0,60,180,360,600,900];  // ↳ Punkte, ab denen die Stufen 0 bis 5 gelten
    public static readonly string[] FriendNames=["Fremd","Nachbarschaft","Gute Nachbarschaft","Freundschaft","Enge Freundschaft","Herzensfreundschaft"];  // ↳ Namen der Stufen, bewusst anders als Kundenbuch und Vertrauen
    // Kurzfassung dessen, was eine Stufe bringt, für die Freundschaftsseite. Gleiche Folge wie die Briefe in Rewards.
    public static string FriendPerk(int level)=>level switch{  // ↳ Wirkung der Stufe in wenigen Worten
        1=>"Lieblingsgeschenke und Geburtstag erfahren",2=>"Tipps beim Plaudern, alle Vorlieben bekannt",3=>"Saatgut als Dank",  // ↳ Stufen 1 bis 3
        4=>$"Plaudern senkt die Müdigkeit um {FriendRelief} Prozentpunkte",5=>"Saatgut zu jeder Jahreszeit",_=>""};  // ↳ Stufen 4 und 5, sonst nichts
    public static int FriendLevelOf(int points){  // ↳ Stufe zu einer Punktzahl
        int level=0;  // ↳ Beginnt bei Fremd
        while(level<5&&points>=FriendSteps[level+1])level++;  // ↳ Steigt, solange die nächste Schwelle erreicht ist
        return level;  // ↳ Liefert die Stufe
    }  // ↳ Ende von FriendLevelOf
    Friend? FriendOf(int id)=>S.Friends?.People.Find(f=>f.Id==id);  // ↳ Vorhandener Speicherteil oder nichts
    Friend Befriend(int id){  // ↳ Legt den Speicherteil erst beim ersten Kontakt an
        var book=S.Friends??=new();  // ↳ Der Hof bekommt sein Freundschaftsbuch beim ersten Gespräch oder Geschenk
        if(book.People.Find(f=>f.Id==id) is {} known)return known;  // ↳ Bestehende Freundschaft fortsetzen
        var fresh=new Friend{Id=id};  // ↳ Neue Freundschaft ohne Punkte
        book.People.Add(fresh);book.People.Sort((a,b)=>a.Id.CompareTo(b.Id));  // ↳ Feste Reihenfolge nach Haushalt für gleiche Spielstände
        return fresh;  // ↳ Liefert den neuen Eintrag
    }  // ↳ Ende von Befriend
    // Nach der Schonfrist ohne Kontakt sinken die Punkte täglich, nie unter die Schwelle der erreichten Stufe.
    static int Current(Friend f,int day){  // ↳ Punkte an einem Tag einschließlich Nachlassen
        if(f.Contact==0)return f.Points;  // ↳ Ohne Kontakt gibt es nichts zu verlieren
        long idle=Math.Max(0L,(long)day-f.Contact-FriendGrace);  // ↳ Tage nach der Schonfrist
        return (int)Math.Max(FriendSteps[f.Reached],f.Points-FriendFade*idle);  // ↳ Die erreichte Stufe bleibt erhalten
    }  // ↳ Ende von Current
    public int FriendPoints(int id)=>FriendOf(id) is {} f?Current(f,F.Day):0;  // ↳ Heutige Punkte einer Freundschaft
    public int FriendLevel(int id)=>FriendOf(id)?.Reached??0;  // ↳ Erreichte Stufe, lesbar für Talgeschichte und andere Bereiche
    public bool TalkedToday(int id)=>FriendOf(id)?.Talked==F.Day;  // ↳ Heute schon geplaudert
    string Who(int id)=>S.People[id].Name;  // ↳ Aktueller Name der Person, auch nach einer Umbenennung

    // Geburtstage verteilen sich über die vier Jahreszeiten. Der Tag skaliert mit der Länge der Jahreszeit und fällt nie auf den Schautag.
    public static int BirthDate(NeighbourCard card,int length)=>1+(Math.Max(1,length)-1)*card.BirthPart/14;  // ↳ Tag innerhalb der Jahreszeit
    public (int Season,int Date) Birthday(int id)=>(FriendCards.Card(id).BirthSeason,BirthDate(FriendCards.Card(id),F.Options.Length));  // ↳ Jahreszeit und Tag des Geburtstags
    public string BirthdayText(int id)=>Birthday(id) is var b?$"{Content.Seasons[b.Season]} {b.Date}":"";  // ↳ Geburtstag wie im Kalender, etwa „Frühling 5“
    public bool BirthdayToday(int id)=>id is >=2 and <=5&&Birthday(id) is var b&&b.Season==F.Season&&b.Date==F.Date;  // ↳ Hat die Person heute Geburtstag
    // Weiß die Hoffigur heute vom Geburtstag? Ab Nachbarschaft immer, wie Hofpost und Talbote. Davor erst am Tag selbst bei
    // der Person: solange ihr euch begegnet und nach einem Gespräch oder Geschenk an diesem Tag. So nennt das Fenster einen
    // fremden Geburtstag nicht aus der Ferne. Die dreifachen Punkte eines Geschenks gelten unabhängig davon.
    public bool BirthdayNoticed(int id)=>BirthdayToday(id)&&(FriendLevel(id)>=1||MeetBlock(id)==""||  // ↳ Bekannt oder gerade beisammen.
        FriendOf(id) is {} f&&(f.Talked==F.Day||f.BirthdayGift==F.Day||f.Gifts.Contains(F.Day)));  // ↳ Heute schon geplaudert oder beschenkt, auch danach aus der Ferne.
    public Agent? BirthdayChild(){  // ↳ Die Person mit Geburtstag heute, für den Talboten
        for(int id=2;id<=5;id++)if(BirthdayToday(id))return S.People[id];  // ↳ Höchstens eine Person je Tag
        return null;  // ↳ Heute hat niemand Geburtstag
    }  // ↳ Ende von BirthdayChild
    // Zeile zum Dorfleben im Talboten (BP-058.17 mit BP-088.01): der nächste Termin aus dem Dorfkalender und ein bekannter
    // Geburtstag. Ohne Termin steht der Geburtstag allein und führt zu den Freunden im Dorf. Mit Termin bleibt der Verweis
    // beim Dorfkalender, der Geburtstag folgt Ort und Zeit eines Termins heute oder ersetzt sie bei einem späteren Termin.
    // Ohne beides berichtet die Zeile an Aufruf, Bau und Einweihung von einem Dorfprojekt und führt zu dessen Fenster.
    public (string Head,string Detail,string Panel) VillageHeadline(){  // ↳ Kopf, zweite Zeile und Ziel des Verweises
        var (head,detail)=EventHeadline();  // ↳ Termin heute oder in den nächsten drei Tagen, sonst leer
        string? name=BirthdayChild() is {} a&&FriendLevel(a.Id)>=1?a.Name:null;  // ↳ Nur ein bekannter Geburtstag wie in der Hofpost
        if(head==""&&name==null)return ProjectHeadline() is {Head.Length:>0} project?(project.Head,project.Detail,"projekt"):("","","");  // ↳ Ohne Termin und Geburtstag ein Dorfprojekt an seinen Tagen (BP-088.05), sonst nichts.
        if(head=="")return ($"Dorfleben · Heute hat {name} Geburtstag","Ein Geschenk zählt heute dreifach","friends");  // ↳ Geburtstag allein
        if(name==null)return (head,detail,"events");  // ↳ Termin allein
        return (head,EventToday!=null?$"{detail} · {name} hat Geburtstag":$"Heute hat {name} Geburtstag","events");  // ↳ Termin heute mit Geburtstag dahinter, späterer Termin mit Geburtstag statt Ort
    }  // ↳ Ende von VillageHeadline
    // Dieselbe Zeile in einem Stück für den Talboten im Kern, "" ohne Termin und ohne bekannten Geburtstag.
    public string VillageLine()=>VillageHeadline() is {Head.Length:>0} line?$"{line.Head} {line.Detail}":"";  // ↳ Kopf und zweite Zeile mit Leerzeichen
    // Hofpost am Morgen: bekannte Geburtstage heute und morgen. Bekannt ist ein Geburtstag ab Stufe 1.
    internal IEnumerable<(string Text,int Site)> FriendNews(){  // ↳ Meldungen zum Geburtstag für die Hofpost, mit dem Wohnhaus als Ort
        int length=F.Options.Length;  // ↳ Länge der Jahreszeit
        int season=F.Season,date=F.Date+1;  // ↳ Kalendertag von morgen
        if(date>length){date=1;season=(season+1)%4;}  // ↳ Morgen beginnt eine neue Jahreszeit
        for(int id=2;id<=5;id++){  // ↳ Prüft alle vier Haushalte
            if(FriendLevel(id)<1)continue;  // ↳ Unbekannte Geburtstage bleiben ungenannt
            var b=Birthday(id);  // ↳ Geburtstag der Person
            if(b.Season==F.Season&&b.Date==F.Date)yield return ($"Heute hat {Who(id)} Geburtstag. Ein Geschenk zählt heute dreifach.",HomeOf(id));  // ↳ Erinnerung am Tag selbst
            else if(b.Season==season&&b.Date==date)yield return ($"Morgen hat {Who(id)} Geburtstag. Ein Geschenk zählt dann dreifach.",HomeOf(id));  // ↳ Vorwarnung am Vortag
        }  // ↳ Ende der Haushalte
    }  // ↳ Ende von FriendNews

    // Begegnung: draußen höchstens drei Meter, zu Hause an der Haustür, solange Licht brennt.
    static double Gap(Agent me,double x,double z)=>Math.Sqrt((me.X-x)*(me.X-x)+(me.Z-z)*(me.Z-z));  // ↳ Abstand in Metern auf dem Boden
    public string MeetBlock(int id){  // ↳ Grund, warum gerade keine Begegnung möglich ist, leer bei Begegnung
        if(id is <2 or >5||id>=S.People.Count)return "Wähle eine Person aus dem Dorf.";  // ↳ Nur die vier Dorfhaushalte
        var a=S.People[id];  // ↳ Die gewählte Person
        if(Indoors(a)){  // ↳ Die Person ist zu Hause
            if(!WindowsLit(a))return $"{a.Name} schläft. Morgen bist du an der Haustür wieder willkommen.";  // ↳ Nachts klopft niemand
            var door=Residence(id).Door;  // ↳ Haustür der Person
            return Gap(Player,door.X+.5,door.Z+.5)<=FriendDoor?"":$"{a.Name} ist zu Hause. Geh zur Haustür.";  // ↳ An der Haustür ist ein Gespräch möglich
        }  // ↳ Ende von zu Hause
        double gap=Gap(Player,a.X,a.Z);  // ↳ Abstand zur Person draußen
        return gap<=FriendReach?"":$"{a.Name} ist {Math.Round(gap).ToString("0",CultureInfo.InvariantCulture)} m entfernt. Geh näher heran.";  // ↳ Nennt den Abstand als nächsten Schritt
    }  // ↳ Ende von MeetBlock
    // Ziel für „Hingehen“: dort, wo die Person nach ihrem Tagesplan ist, wenn die Hoffigur ankommt. Zu Hause an der Haustür.
    public Cell MeetingPoint(int id){  // ↳ Feld, zu dem die Hoffigur geht
        var a=S.People[id];  // ↳ Die gewählte Person
        var now=Indoors(a)?Residence(id).Door:a.Next!=null||a.Jobs.Count>0?Routine(a,F.Minutes).At:a.At;  // ↳ Haustür, Ziel des laufenden Wegs oder Standplatz
        double minutes=WalkMinutes(now);  // ↳ Gehzeit der Hoffigur dorthin
        if(minutes<=0||F.Minutes+minutes>=1440||a.Jobs.FirstOrDefault()?.Tool=="meet")return now;  // ↳ Ohne Weg, über Mitternacht oder bei einer Übergabe bleibt das jetzige Ziel
        return Routine(a,F.Minutes+minutes).At;  // ↳ Der Tagesplan bei Ankunft, denn die Person geht derweil weiter
    }  // ↳ Ende von MeetingPoint
    // Gehzeit der Hoffigur in Spielminuten über denselben Weg und dieselben Kosten wie die Simulation.
    double WalkMinutes(Cell goal){  // ↳ Schätzt die Ankunft
        var at=Player.Next??Player.At;  // ↳ Nächstes Feld der Hoffigur
        if(at==goal||Map.Find(at,goal) is not {} road)return 0;  // ↳ Ohne Weg keine Schätzung
        double seconds=0;  // ↳ Summe der Schrittkosten
        foreach(var next in road){seconds+=Map.Cost(at,next);at=next;}  // ↳ Jeder Schritt mit seinen Kosten
        return seconds*ClockRate;  // ↳ In Spielminuten wie die Wegeschätzung der Handgriffe
    }  // ↳ Ende von WalkMinutes
    public Result GoMeet(int id){  // ↳ Schickt die Hoffigur zur Person
        if(id is <2 or >5||id>=S.People.Count)return No("Wähle eine Person aus dem Dorf.");  // ↳ Nur die vier Dorfhaushalte
        if(MeetBlock(id)=="")return Yes($"{Who(id)} steht schon bei dir.");  // ↳ Kein Weg nötig
        var goal=MeetingPoint(id);  // ↳ Treffpunkt bei Ankunft
        if(MeetAsleep(id,goal) is {} asleep)return No(asleep);  // ↳ Kein vergeblicher Weg in der Nacht
        var walk=Order("walk",goal);  // ↳ Gewöhnlicher Gehauftrag über den vorhandenen Weg
        return walk.Ok?Yes($"Unterwegs zu {Who(id)}"):walk;  // ↳ Meldet Weg oder Sperrgrund
    }  // ↳ Ende von GoMeet
    // Zu Hause zählt das Licht bei Ankunft. GoMeet und die Vorschau nennen denselben Grund.
    string? MeetAsleep(int id,Cell goal){  // ↳ Grund gegen einen Weg zu einer schlafenden Person, sonst null.
        var a=S.People[id];  // ↳ Die gewählte Person.
        return goal==Residence(id).Door&&!AwakeAt(a,F.Minutes+WalkMinutes(goal))?  // ↳ Wach bei Ankunft an der Haustür?
            $"Bis du dort bist, schläft {a.Name}. Morgen bist du an der Haustür wieder willkommen.":null;  // ↳ Wortgleich mit der bisherigen Ablehnung.
    }  // ↳ Ende von MeetAsleep
    // Vorschau für „Hingehen“ ohne Wirkung: derselbe Grund, mit dem GoMeet ablehnen würde, leer, wenn der Weg beginnen
    // kann oder die Person schon bei der Hoffigur steht. So sperren Fenster und Personenkarte vor dem Klick (BP-058.01).
    public string MeetWalkBlock(int id){  // ↳ Grund gegen „Hingehen“ oder leer.
        if(id is <2 or >5||id>=S.People.Count)return "Wähle eine Person aus dem Dorf.";  // ↳ Nur die vier Dorfhaushalte.
        if(MeetBlock(id)=="")return "";  // ↳ Schon beisammen, kein Weg nötig.
        var goal=MeetingPoint(id);  // ↳ Derselbe Treffpunkt wie bei GoMeet.
        if(MeetAsleep(id,goal) is {} asleep)return asleep;  // ↳ Schlaf bei Ankunft.
        List<TaskOrder> draft=[..Player.Jobs];  // ↳ Kopie der Arbeitsliste, die eigene bleibt unberührt.
        var walk=StageTask(draft,"walk",goal,"",0,100,null);  // ↳ Dieselben Prüfungen wie der Gehauftrag, etwa ein laufender Besuch.
        if(!walk.Ok)return walk.Message;  // ↳ Grund des Gehauftrags.
        return Map.Find(Player.Next??Player.At,draft[^1].Goal)==null?"Kein Zugang zu diesem Ziel.":"";  // ↳ Den Weg prüft der Gehauftrag nur in der eigenen Liste, hier eigens.
    }  // ↳ Ende von MeetWalkBlock

    // Gesprächszeilen aus dem tatsächlichen Spielstand. Das lokale Modell darf nur unter diesen Zeilen wählen. Geburtstag, Fest,
    // Gruß am Markttag und beim Wanderhändler, Wetter, Jahreszeit, Blick auf den Hof, Einkauf und Dorfschau sagt jede Person mit
    // eigenen Sätzen aus Freundschaft.psv (BP-058.15).
    public IReadOnlyList<ChatLine> ChatLines(int id){  // ↳ Alle heute erlaubten Zeilen einer Person
        if(id is <2 or >5||id>=S.People.Count)return [];  // ↳ Nur die vier Dorfhaushalte
        var card=FriendCards.Card(id);var f=FriendOf(id);  // ↳ Angaben und Stand der Freundschaft
        List<ChatLine> lines=[];  // ↳ Sammelt die Zeilen
        void Add(string key,string? text){if(text is {Length:>0 and <=FriendLineLength})lines.Add(new(key,text));}  // ↳ Nur vorhandene Zeilen passender Länge
        if(BirthdayToday(id))Add("birthday",Voice(id,"birthday|today"));  // ↳ Am Geburtstag zuerst, in eigenen Worten
        if(f is not {Contact:>0})Add("hello","Schön, dich kennenzulernen. "+card.Hello);  // ↳ Vorstellung beim ersten Gespräch
        if(FeastTalk(id))Add("feast",Voice(id,"feast|today",fest:EventToday!.Name));  // ↳ Auf dem Fest in eigenen Worten, alle vier Festnamen stehen mit „zum“
        if(MarketTalk(id) is {} greet)Add(greet,Voice(id,greet+"|today"));  // ↳ Am Markttag oder beim Wanderhändler ein eigener Gruß, solange die Person dort ist
        Add("weather",WeatherTalk(id));  // ↳ Wetter heute in eigenen Worten und die Ansage für morgen
        Add("show",ShowTalk(id));  // ↳ Dorfschau in den nächsten Tagen
        if(PatronOf(id) is {} patron)Add("patron",PatronTalk(id,patron));  // ↳ Einkäufe beim Hof aus dem Kundenbuch
        Add("memory",MemoryRemark(id));  // ↳ Stärkste wirksame Erinnerung des Haushalts an Geschäfte mit dem Hof, nur mit Dorfleben (BP-083.05)
        Add("season",SeasonTalk(id));  // ↳ Lieblingsware der Jahreszeit
        Add("farm",FarmTalk(id));  // ↳ Was die Person vom Hof sieht
        Add("neighbour",NeighbourTalk(id));  // ↳ Mit Dorfleben der heutige Tag der Person (BP-058.18), sonst der Treffpunkt der Nachbarn am Gasthof
        Add("project",ProjectTalk(id));  // ↳ Dorfprojekt dieses Haushalts: was fehlt, der Bau und eine Woche lang das Ergebnis (BP-088.05)
        Add("story",TaleLine(id));  // ↳ Das fällige Kapitel der Geschichte ab Nachbarschaft, sonst nichts (BP-058.19)
        return lines;  // ↳ Liefert die erlaubten Zeilen
    }  // ↳ Ende von ChatLines
    // Kernregel: Geburtstag, Vorstellung, Fest, Gruß am Markttag oder beim Wanderhändler und ein fälliges Kapitel gehen vor,
    // sonst wechselt das Thema von Tag zu Tag fest. Ein fälliges Kapitel erzählt Chat auch hinter einem Gruß.
    public ChatLine? NativeChat(int id,IReadOnlyList<ChatLine> lines){  // ↳ Zeile der Kernregel
        if(lines.Count==0)return null;  // ↳ Ohne Zeilen kein Gespräch
        if(lines.FirstOrDefault(l=>l.Id is "birthday" or "hello" or "feast" or "market" or "trader" or "story") is {} first)return first;  // ↳ Besondere Anlässe zuerst, in dieser Folge, das Kapitel nach Fest oder Gruß
        return lines[(int)(Mix(S.Seed,unchecked(F.Day*31+id))%(uint)lines.Count)];  // ↳ Festes Tagesthema je Person und Spielstand
    }  // ↳ Ende von NativeChat
    // Eigener Satz der Person zu einem Anlass (BP-058.15). Die Sätze eines Anlasses kommen Tag für Tag der Reihe nach, wo die
    // Reihe beginnt, legt der Spielstand je Person und Anlass fest. So klingt jede Person anders und dasselbe Wetter morgen neu.
    // Wer nur an jedem zweiten Tag einen Satz sagt, wie beim eigenen Tag, zählt die Reihe mit turn statt mit dem Tag.
    internal string Voice(int id,string key,int n=0,string show="",string ware="",string fest="",int turn=-1){  // ↳ Satz mit den Angaben von heute
        var said=FriendCards.Card(id).Voice[key];  // ↳ Sätze der Person zu diesem Anlass
        int start=(int)(Mix(S.Seed,unchecked(id*97+FriendCards.VoiceIndex(key)))%(uint)said.Count);  // ↳ Anfang der Reihe je Spielstand, Person und Anlass
        int step=turn<0?F.Day:turn;  // ↳ Ohne turn rückt die Reihe jeden Tag weiter, sonst bei jedem neuen turn
        return TaleText(FriendCards.Fill(said[(start+step)%said.Count],n,show,Content.Seasons[F.Season],ware,fest));  // ↳ Satz von heute mit Zahl, Schau, Jahreszeit, Ware, Fest und Namen
    }  // ↳ Ende von Voice
    string WeatherTalk(int id){  // ↳ Wetter heute in eigenen Worten und Ansage für morgen
        string today=Voice(id,"weather|"+(F.Weather is "rain" or "snow" or "mist" or "cloud"?F.Weather:"sun"));  // ↳ Satz zum heutigen Wetter, Unbekanntes zählt wie bisher als Sonne
        if(F.Forecast==F.Weather||F.Forecast=="")return today;  // ↳ Ohne Wechsel genügt ein Satz
        return today+" "+(FriendCards.Tomorrow.TryGetValue(F.Forecast,out var next)?next:FriendCards.Tomorrow["sun"]);  // ↳ Ansage für morgen, Unbekanntes wie bisher als Sonne
    }  // ↳ Ende von WeatherTalk
    string? ShowTalk(int id){  // ↳ Erinnerung an die Dorfschau
        int days=NextShow-F.Day;  // ↳ Tage bis zur nächsten Schau
        return days switch{0=>Voice(id,"show|today",0,ShowName(F.Day)),1=>Voice(id,"show|tomorrow",1,ShowName(NextShow)),  // ↳ Heute oder morgen
            2 or 3=>Voice(id,"show|soon",days,ShowName(NextShow)),_=>null};  // ↳ Kurz davor, sonst kein Thema
    }  // ↳ Ende von ShowTalk
    string? PatronTalk(int id,Patron p)=>F.Day==p.Last?Voice(id,"patron|today"):F.Day-1==p.Last?Voice(id,"patron|yesterday"):  // ↳ Einkauf heute oder gestern
        p.Days>=Patron.Known?Voice(id,"patron|days",p.Days):null;  // ↳ Sonst die Zahl der Einkaufstage
    string? SeasonTalk(int id){  // ↳ Eine Lieblingsware der Person, die jetzt Saison hat
        var season=Content.Goods.Where(g=>g.Value.Season.Contains(F.Season)).Select(g=>g.Key).Order(StringComparer.Ordinal).ToArray();  // ↳ Waren, die jetzt Saison haben
        var fresh=season.Where(FriendCards.Card(id).Loves.Contains).ToArray();  // ↳ Zuerst ein Lieblingsgeschenk, so weist das Gespräch auf ein passendes Geschenk hin
        if(fresh.Length==0)fresh=season.Where(k=>Favorite(id,k)).ToArray();  // ↳ Sonst eine Ware, die der Haushalt an der Haustür gern kauft
        if(fresh.Length==0)return null;  // ↳ Ohne Saisonware kein Thema
        string pick=fresh[(int)(Mix(S.Seed,unchecked(F.Day*7+id))%(uint)fresh.Length)];  // ↳ Feste Wahl je Tag
        return Voice(id,"season|any",ware:Content.Goods[pick].Name);  // ↳ Nennt Jahreszeit und Ware in eigenen Worten, die Ware am Satzende
    }  // ↳ Ende von SeasonTalk
    string? FarmTalk(int id){  // ↳ Was die Person vom Weg aus auf dem Hof sieht
        int ripe=F.Tiles.Count(t=>t.Ready),growing=F.Tiles.Count(t=>t.Crop!="");  // ↳ Erntereife und bestellte Beete
        if(ripe>0)return Voice(id,ripe==1?"farm|ripe1":"farm|ripe",ripe);  // ↳ Erntereife zuerst
        return growing>0?Voice(id,growing==1?"farm|growing1":"farm|growing",growing):null;  // ↳ Sonst die bestellten Beete, ein einzelnes in der Einzahl (bis zum 23.12. „1 Beete in Kultur“)
    }  // ↳ Ende von FarmTalk
    string NeighbourTalk(int id)=>VillageLife&&DayTalk(id) is {} day?day:  // ↳ Mit Dorfplatz erzählt die Person von ihrem heutigen Tag (BP-058.18).
        id==2?$"Mittags kommen {Who(3)}, {Who(4)} und {Who(5)} gern zu mir in den Gasthof.":  // ↳ Im Gasthof sieht man alle beim Mittag
        $"Mittags treffe ich {Who(id^1)} oft am Gasthof.";  // ↳ Die Nachbarn treffen sich mittags am Gasthof
    // Tipp ab Stufe 2. Er nennt nur Angaben, die der Spielstand gerade enthält.
    internal string? TipTalk(int id){  // ↳ Hilfreiche Auskunft der Person
        string? Name(string k)=>Content.Goods.TryGetValue(k,out var g)?g.Name:null;  // ↳ Anzeigename einer Ware
        switch(FriendCards.Card(id).Tip){  // ↳ Art des Tipps dieser Person
            case "wunsch":  // ↳ Gefragteste Lieblingsware
                var wish=F.Market.Where(q=>Favorite(id,q.Key)&&Content.Goods.ContainsKey(q.Key)).OrderByDescending(q=>q.Value.Interest).ThenBy(q=>q.Key,StringComparer.Ordinal).Select(q=>q.Key).FirstOrDefault();  // ↳ Höchste Nachfrage unter den Lieblingswaren
                return wish==null?null:$"Tipp: Meine Gäste fragen gerade oft nach {Name(wish)}.";  // ↳ Nennt die Ware
            case "wetter":  // ↳ Wetter von morgen mit Folge für die Beete
                return F.Forecast switch{"rain"=>"Tipp: Morgen regnet es. Das Freiland musst du dann nicht gießen.","snow"=>"Tipp: Morgen schneit es. Denk an empfindliche Beete.",  // ↳ Regen oder Schnee
                    "sun"=>"Tipp: Morgen wird es sonnig. Die Beete trocknen schneller aus.","cloud"=>"Tipp: Morgen bleibt es bewölkt und trocken.",  // ↳ Sonne oder Wolken
                    "mist"=>"Tipp: Morgen früh liegt Nebel im Tal.",_=>null};  // ↳ Nebel
            case "haustuer":  // ↳ Höchster Aufschlag an der eigenen Haustür
                var door=Content.Goods.Keys.Where(Produce).Select(k=>(k,p:DoorPremium(id,k))).OrderByDescending(x=>x.p).ThenBy(x=>x.k,StringComparer.Ordinal).FirstOrDefault();  // ↳ Ware mit dem höchsten Haustüraufschlag
                return door.k==null?null:$"Tipp: Für {Name(door.k)} zahle ich an meiner Haustür {door.p} % Aufschlag.";  // ↳ Nennt Ware und Aufschlag
            case "markt":  // ↳ Gefragteste Ware am Markt
                var top=F.Market.Where(q=>Content.Goods.ContainsKey(q.Key)&&Produce(q.Key)).OrderByDescending(q=>q.Value.Interest).ThenBy(q=>q.Key,StringComparer.Ordinal).Select(q=>q.Key).FirstOrDefault();  // ↳ Höchste Nachfrage aller Erzeugnisse
                return top==null?null:$"Tipp: Am Markt gerade am gefragtesten: {Name(top)}.";  // ↳ Nennt die Ware ohne Verb, so passt der Satz zu Möhre wie zu Heidelbeeren (bis zum 23.12. „Am Markt ist Heidelbeeren gerade am gefragtesten“).
            default:return null;  // ↳ Unbekannte Art gibt keinen Tipp
        }  // ↳ Ende der Tipparten
    }  // ↳ Ende von TipTalk

    // Plaudern: einmal am Tag bei echter Begegnung. Die Punkte hängen nicht von der Zeile ab, auch nicht bei einer Modellwahl.
    // Am Jahreszeitenfest zählt ein Gespräch doppelt, solange die Person beim Fest ist (BP-058.15 mit BP-088.01).
    public bool FeastTalk(int id)=>id is >=2 and <=5&&id<S.People.Count&&EventToday is {Spec.Fixed:true}&&AtEvent(S.People[id]);  // ↳ Nur feste Feste und nur dort, wo das Dorf feiert
    // Am Markttag und beim Wanderhändler grüßt die Person mit einem eigenen Satz wie am Fest, solange sie dort ist. Das Gespräch
    // zählt dabei einfach. Liefert die Kennung der Zeile, „market“ oder „trader“, sonst null.
    internal string? MarketTalk(int id)=>id is >=2 and <=5&&id<S.People.Count&&EventToday is {Spec.Fixed:false} e&&AtEvent(S.People[id])  // ↳ Nur wählbare Termine und nur dort, wo das Dorf hingeht
        ?e.Spec.Kind=="visit"?"trader":"market":null;  // ↳ Besuch des Händlers oder Markttag
    public int ChatGain(int id)=>(FeastTalk(id)?2*FriendTalk:FriendTalk)+ProjectEffect("plaudern");  // ↳ Punkte des nächsten Gesprächs, mit der Café-Terrasse (BP-088.05) vier mehr.
    public string ChatBlock(int id){  // ↳ Grund gegen ein Gespräch, leer wenn möglich
        string meet=MeetBlock(id);  // ↳ Zuerst die Begegnung
        if(meet!="")return meet;  // ↳ Ohne Begegnung kein Gespräch
        return TalkedToday(id)?$"Mit {Who(id)} hast du heute schon geplaudert. Morgen gibt es Neues.":"";  // ↳ Ein Gespräch je Tag
    }  // ↳ Ende von ChatBlock
    public Result Chat(int id,string? line=null){  // ↳ Bucht ein Gespräch mit der Person
        string block=ChatBlock(id);  // ↳ Prüft Begegnung und Tageslimit
        if(block!="")return No(block);  // ↳ Nennt den Grund
        var lines=ChatLines(id);  // ↳ Heute erlaubte Zeilen
        var said=line==null?NativeChat(id,lines):lines.FirstOrDefault(l=>l.Id==line);  // ↳ Gewählte oder Kernzeile
        if(said==null)return No("Diese Zeile passt gerade nicht. Bitte erneut plaudern.");  // ↳ Fremde Zeilen sind nicht erlaubt
        var tale=TaleDue(id);  // ↳ Fälliges Kapitel vor jeder Änderung. Es zählt bei jeder Zeile, die Wahl des Modells ändert keine Folge (BP-058.19)
        var f=Befriend(id);  // ↳ Speicherteil anlegen oder fortsetzen
        int before=f.Reached;  // ↳ Stufe vor dem Gespräch
        int gain=ChatGain(id);  // ↳ Feste Punkte je Gespräch, am Fest doppelt
        Gain(f,gain);  // ↳ Schreibt die Punkte gut
        f.Talked=F.Day;f.Minute=Math.Clamp((int)(F.Minutes+1e-8),0,1439);f.Line=said.Text;  // ↳ Merkt Tag, Minute und Zeile
        bool told=tale!=null&&said.Id=="story";  // ↳ Die Person sagt den Text des Kapitels selbst
        string extra=tale!=null?TaleTold(f,tale,!told):"";  // ↳ Weitere Folgen des Gesprächs, zuerst das Kapitel, falls eine andere Zeile fiel, und seine Bitte
        if(before>=2&&TipTalk(id) is {} tip)extra+="   ·   "+tip;  // ↳ Ab Gute Nachbarschaft gibt es einen Tipp
        if(before>=4&&Math.Min(S.Body.Fatigue,FriendRelief) is var relief&&relief>0){  // ↳ Ab Enge Freundschaft tut ein Gespräch gut
            S.Body=S.Body with{Fatigue=S.Body.Fatigue-relief};  // ↳ Senkt die Müdigkeit wie eine kurze Pause
            extra+=$"   ·   Müdigkeit −{Percent(relief)} %";  // ↳ Nennt die Erholung
        }  // ↳ Ende der Erholung
        extra+=Rewards(f,before)+SeasonGift(f);  // ↳ Briefe neuer Stufen und Saatgut zur Jahreszeit
        Revision++;  // ↳ Neuer Hofstand für Angebote und Anzeige
        string head=told?$"{Who(id)} erzählt Kapitel {tale!.Number} von {FriendTales.Chapters}: {tale.Title}":$"{Who(id)}: „{said.Text}“";  // ↳ Ein Kapitel steht mit Titel in der Meldung, sein Text auf der Seite „Geschichte“
        return Yes($"{head}   ·   +{gain} Freundschaft"+(FeastTalk(id)?" am Fest":"")+extra);  // ↳ Meldet Zeile oder Kapitel und Punkte, „am Fest“ nur am Fest, nicht für den Gesprächsbonus des Dorfprojekts (BP-088.05)
    }  // ↳ Ende von Chat
    // Schreibt das Nachlassen fest, rechnet die neuen Punkte und hebt die Stufe. Liefert nichts, die Stufe steht im Eintrag.
    void Gain(Friend f,int delta){  // ↳ Gemeinsamer Punkteweg für Gespräch und Geschenk
        f.Points=Current(f,F.Day);  // ↳ Nachlassen seit dem letzten Kontakt festschreiben
        f.Points=Math.Clamp(f.Points+delta,FriendSteps[f.Reached],FriendMax);  // ↳ Nie unter die erreichte Stufe, nie über den Höchstwert
        f.Reached=Math.Max(f.Reached,FriendLevelOf(f.Points));  // ↳ Stufe folgt den Punkten nach oben
        f.Contact=F.Day;  // ↳ Heute ist Kontakttag
    }  // ↳ Ende von Gain
    // Für jede neu erreichte Stufe ein Brief in der Hofpost und die Wirkung der Stufe.
    string Rewards(Friend f,int before){  // ↳ Briefe und Gegengeschenke neuer Stufen
        string summary="";  // ↳ Kurzfassung für die Rückmeldung
        var card=FriendCards.Card(f.Id);string name=Who(f.Id);  // ↳ Angaben und Name der Person
        for(int level=before+1;level<=f.Reached;level++){  // ↳ Jede neue Stufe genau einmal
            string reward=level switch{  // ↳ Wirkung der Stufe
                1=>$"Lieblingsgeschenke: {string.Join(", ",LovedNames(f.Id))}. Geburtstag: {BirthdayText(f.Id)}.",  // ↳ Verrät alle Lieblingsgeschenke und den Geburtstag
                2=>$"Ab jetzt verrät {name} beim Plaudern einen Tipp und alle Vorlieben.",  // ↳ Tipp und alle Vorlieben
                3=>GiveSeeds(card.Seed,FriendSeeds,name) is var n&&n>0?$"Im Umschlag: {Portions(n)} {Content.Goods[card.Seed].Name}.":"",  // ↳ Saatgut als Gegengeschenk
                4=>$"Plaudern mit {name} senkt ab jetzt deine Müdigkeit um {FriendRelief} Prozentpunkte.",  // ↳ Erholung im Gespräch
                _=>$"Zu jeder Jahreszeit bringt {name} dir Saatgut mit."};  // ↳ Saatgut je Jahreszeit
            AddNotice($"Brief von {name}   ·   {card.Letters[level-1]} {reward}".TrimEnd(),BulletinKind.Farm,HomeOf(f.Id),"friends");  // ↳ Brief in der Hofpost mit Weg zur Freundschaftsseite
            summary=$"   ·   Neue Stufe: {FriendNames[level]}   ·   Brief in der Hofpost";  // ↳ Nennt die höchste neue Stufe
        }  // ↳ Ende der neuen Stufen
        return summary;  // ↳ Liefert die Kurzfassung
    }  // ↳ Ende von Rewards
    int HomeOf(int id)=>Residence(id).Id;  // ↳ Wohnhaus der Person für den Ortsverweis der Meldung
    // Saatgut ohne Kosten, gebucht wie eigene Saat: der Bestand wächst, der Einkaufswert bleibt.
    int GiveSeeds(string crop,int portions,string from){  // ↳ Legt geschenkte Saatportionen ins Lager
        if(!Content.Crop(crop)||!F.Seeds.TryGetValue(crop,out int stock))return 0;  // ↳ Nur bekannte Kulturen mit Saatplatz
        int n=Math.Min(portions,100_000_000-stock);  // ↳ Hält die Obergrenze des Saatlagers ein
        if(n<=0)return 0;  // ↳ Volles Saatlager nimmt nichts mehr auf
        F.Seeds[crop]=stock+n;  // ↳ Saatgut ins Lager
        if(F.Log.Events.Count<500)F.Log.Events.Add($"Geschenk · {Portions(n)} {Content.Goods[crop].Name} von {from}");  // ↳ Vermerk im Tagesbuch
        return n;  // ↳ Liefert die Zahl der Portionen
    }  // ↳ Ende von GiveSeeds
    // Ab Herzensfreundschaft bringt die Person beim ersten Gespräch jeder Jahreszeit Saatgut einer Lieblingskultur mit.
    string SeasonGift(Friend f){  // ↳ Saatgut zur Jahreszeit
        if(f.Reached<5)return "";  // ↳ Erst ab Stufe 5
        int length=Math.Max(1,F.Options.Length),season=F.Calendar/length;  // ↳ Fortlaufende Jahreszeit seit Spielbeginn, der Kalender zählt ab Tag 1 mit 0
        if(f.Seeded>0&&(f.Seeded-1)/length==season)return "";  // ↳ In dieser Jahreszeit schon geschenkt
        var fresh=Content.Goods.Keys.Where(k=>Content.Crop(k)&&F.Seeds.ContainsKey(k)&&Content.Goods[k].Season.Contains(F.Season))  // ↳ Kulturen mit Saatzeit jetzt
            .Order(StringComparer.Ordinal).ToList();  // ↳ Feste Reihenfolge
        var crops=fresh.Where(FriendCards.Card(f.Id).Loves.Contains).ToList();  // ↳ Zuerst Lieblingskulturen der Person
        string own=FriendCards.Card(f.Id).Seed;  // ↳ Gegengeschenk der Stufe 3 als Ersatz
        if(crops.Count==0&&fresh.Contains(own))crops.Add(own);  // ↳ Ohne Lieblingskultur in der Saison das eigene Saatgut
        if(crops.Count==0)crops=fresh;  // ↳ Sonst irgendeine Kultur, die jetzt gesät wird
        if(crops.Count==0)return "";  // ↳ In dieser Jahreszeit passt keine Saat
        string pick=crops[(int)(Mix(S.Seed,unchecked(season*8+f.Id))%(uint)crops.Count)];  // ↳ Feste Wahl je Jahreszeit
        int n=GiveSeeds(pick,FriendSeasonSeeds,Who(f.Id));  // ↳ Saatgut ins Lager
        f.Seeded=F.Day;  // ↳ Diese Jahreszeit ist erledigt
        return n>0?$"   ·   {Who(f.Id)} bringt {Portions(n)} {Content.Goods[pick].Name} mit":"";  // ↳ Nennt das Saatgut
    }  // ↳ Ende von SeasonGift

    // Für die Figuren: Wer gerade miteinander plaudert, höchstens vier Spielminuten lang und solange beide nah beieinander stehen.
    public Agent? ChatPartner(Agent a){  // ↳ Gesprächspartner einer Figur oder nichts
        Friend? f=ReferenceEquals(a,Player)?S.Friends?.People.Where(x=>x.Talked==F.Day).OrderByDescending(x=>x.Minute).FirstOrDefault():  // ↳ Für die Hoffigur das jüngste Gespräch
            a.Id is >=2 and <=5&&a.Id<S.People.Count&&ReferenceEquals(a,S.People[a.Id])?FriendOf(a.Id):null;  // ↳ Für einen Dorfhaushalt seine Freundschaft
        if(f==null||f.Talked!=F.Day)return null;  // ↳ Heute kein Gespräch
        double since=F.Minutes-f.Minute;  // ↳ Spielminuten seit dem Gespräch
        if(since<0||since>FriendGesture)return null;  // ↳ Die Geste dauert nur kurz
        var other=S.People[f.Id];  // ↳ Der Dorfhaushalt des Gesprächs
        if(Gap(Player,other.X,other.Z)>FriendReach)return null;  // ↳ Wer weitergeht, beendet die Geste
        return ReferenceEquals(a,Player)?other:Player;  // ↳ Liefert das Gegenüber
    }  // ↳ Ende von ChatPartner

    // Ablesen für die Freundschaftsseite. Bucht nichts.
    public FriendView Friendship(int id){  // ↳ Stand einer Freundschaft
        var f=FriendOf(id);int points=f==null?0:Current(f,F.Day),level=f?.Reached??0;  // ↳ Heutige Punkte und Stufe
        int week=f?.Gifts.Count(d=>d>F.Day-7)??0;  // ↳ Gewöhnliche Geschenke der letzten sieben Tage
        return new(id,Who(id),points,level,FriendNames[level],FriendSteps[level],level<5?FriendSteps[level+1]:FriendMax,f?.Talked==F.Day,f?.Line??"",  // ↳ Punkte, Stufe und Gespräch
            week,f!=null&&(f.Gifts.Contains(F.Day)||f.BirthdayGift==F.Day),level>=1,level>=1?BirthdayText(id):"",BirthdayNoticed(id),MeetBlock(id),  // ↳ Geschenke, Geburtstag nur so weit bekannt und Begegnung
            f is {Contact:>0}?F.Day-f.Contact:-1);  // ↳ Tage seit dem letzten Kontakt, −1 für noch nie
    }  // ↳ Ende von Friendship
}  // ↳ Ende von Valley

// Bloom Social: Das lokale Modell darf wählen, welche der erlaubten Zeilen die Person sagt. Punkte und Folgen bleiben gleich.
public sealed class FriendChat:IBloomAdapter  // ↳ Gesprächszeile beim Plaudern
{  // ↳ Beginn von FriendChat
    public const string Key="relations.chat";  // ↳ Kennung der Aktion
    public ActionSpec Spec {get;}=new(Key,"relations",Pulse.Open,Authority.Dispatch,  // ↳ Aktion im Modul Bloom Social
        "Begegnung mit einer Person aus dem Dorf, ein Gespräch je Tag","Keine Kosten","Freundschaft pflegen",  // ↳ Voraussetzung, Kosten und Nutzen
        "Keine Wirkung auf Preise, Gebote oder Vertrauen","Nur Zeilen aus dem aktuellen Spielstand",["households","memory"],Priority:2){  // ↳ Risiko, Prüfung und Abhängigkeiten
        Brief="Du sprichst für eine Person aus dem Dorf, mit der die Hoffigur plaudert. Wähle genau eine der angebotenen Zeilen, die zu Wetter, Anlass und Freundschaft passt. Erfinde nichts. Die Punkte hängen nicht von deiner Wahl ab."};  // ↳ Auftrag für das lokale Modell
    public Snapshot Read(Valley v,Intention i){  // ↳ Erlaubte Zeilen ohne Buchung
        if(i.Actor is <2 or >5)return Snapshot.Refuse("Anfrage ungültig.","Eine Person aus dem Dorf wählen.");  // ↳ Nur die vier Dorfhaushalte
        string block=v.ChatBlock(i.Actor);  // ↳ Begegnung und Tageslimit
        if(block!="")return Snapshot.Refuse(block,"Hingehen und dann plaudern.");  // ↳ Nennt Grund und nächsten Schritt
        var lines=v.ChatLines(i.Actor);  // ↳ Heute erlaubte Zeilen
        if(v.NativeChat(i.Actor,lines) is not {} native)return Snapshot.Refuse("Gerade gibt es nichts zu erzählen.","Später erneut plaudern.");  // ↳ Ohne Zeile kein Gespräch
        var view=v.Friendship(i.Actor);  // ↳ Stand der Freundschaft für die Fakten
        string facts=$"{Valley.Occupation(i.Actor)} · {view.Stage} · Stufe {view.Level} von 5 · Wetter {Valley.Content.Weather.GetValueOrDefault(v.F.Weather,v.F.Weather)}";  // ↳ Knappe Fakten ohne Personennamen
        return new(facts,"",FormattableString.Invariant($"{i.Actor}/{v.F.Day}/{view.Level}/{string.Join('/',lines.Select(l=>l.Id+":"+l.Text))}"),  // ↳ Fingerabdruck aus Zeilen und Stufe
            lines.Select(l=>new OptionNote(l.Id,l.Text)).ToArray(),native.Id,view.Stage,"Plaudern bringt immer gleich viele Punkte."){GardenFacts=facts};  // ↳ Zeilen als Wahlmöglichkeiten
    }  // ↳ Ende von Read
    public Result Check(Valley v,Intention i,OptionNote o)=>v.ChatBlock(i.Actor) is {Length:0}?Yes("Gespräch möglich."):No(v.ChatBlock(i.Actor));  // ↳ Prüft erneut Begegnung und Tageslimit
    public Result Execute(Valley v,Intention i,OptionNote o)=>v.Chat(i.Actor,o.Id);  // ↳ Bucht über den gemeinsamen Gesprächsweg
}  // ↳ Ende von FriendChat
