using System.Globalization;  // ↳ Kennungen und Zahlen ohne Landeseinstellung lesen und schreiben.
using System.Text.Json;  // ↳ Misst den Speicherbedarf je Person mit denselben Einstellungen wie der Spielstand.
using System.Text.Json.Serialization;  // ↳ Lässt leere Felder aus dem Spielstand weg.
using Bloom;  // ↳ Ergebnisse, Katalog und Speichereinstellungen des Kerns.
using static Bloom.Result;  // ↳ Kurzformen Yes und No für Rückmeldungen.
namespace Tal;  // ↳ Ordnet die Typen dem Tal zu.

// BP-083.05 · Gedächtnis der Menschen im Tal. Die vier Haushalte, die Vertragsbetriebe aus dem Katalog und die
// Angestellten merken sich Geschäfte mit dem Hof: Premiumgüte, faire und sehr hohe Preise, im Vorrat verdorbene Ware,
// abgesagte Übergaben, Lieferungen und Verträge, ausgebliebenen Lohn, Überstunden, Prämien, Urlaub und Fortbildung.
// Jede Art aus Erinnerungen.psv hat ein Gewicht und eine Halbwertszeit. Die Haltung einer Person ist die Summe der
// heutigen Stärken ihrer Erinnerungen von vor heute. Sie bleibt über einen ganzen Spieltag gleich, so ändern sich
// Haustürpreis, Gebotsgrenze, Nachfrage und Vertragsangebot nur über Nacht. Je Person bleiben nach der Nacht höchstens
// zwölf Erinnerungen, am Tag kommen höchstens sechs neue dazu. Nur Höfe mit Dorfleben (VillageLife) erinnern, ältere
// Höfe und der Probenhof Valley.Create bleiben unverändert. Gespräche, Geschenke und Bitten der Freundschaft (BP-058)
// und die Talgeschichte zählen hier bewusst nicht, damit dieselbe Tat nicht zweimal wirkt.
public sealed record Recollection(int Day,string Kind,int Weight)  // ↳ Tag, Art aus Erinnerungen.psv und Gewicht in ganzen Punkten.
{  // ↳ Beginn von Recollection
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string? Ware {get;init;}  // ↳ Ware der Erinnerung, fehlt bei Lohn, Urlaub und Aussprache.
}  // ↳ Ende von Recollection
public sealed class Remembrance  // ↳ Was genau eine Person sich über den Hof merkt.
{  // ↳ Beginn von Remembrance
    public string Circle="",Who="";  // ↳ Kreis (haushalt, betrieb, personal) und Kennung (Haushalt 2 bis 5, Katalogschlüssel des Betriebs, Schlüssel der Arbeitskraft).
    public List<Recollection> Notes=[];  // ↳ Nach Tag aufsteigend, je Tag, Art und Ware höchstens ein Eintrag.
}  // ↳ Ende von Remembrance
public sealed class MemoryBook  // ↳ Spielstandteil der Erinnerungen, fehlt bis zur ersten Erinnerung.
{  // ↳ Beginn von MemoryBook
    public List<Remembrance> People=[];  // ↳ Je Person ein eigener Eintrag, kein Austausch zwischen Personen oder Kreisen.
}  // ↳ Ende von MemoryBook
public sealed record MemoryKind(string Key,string Circle,int Weight,int HalfLife,bool Ware,string Line,string Saying);  // ↳ Eine Zeile aus Erinnerungen.psv.
public sealed record MemoryLine(int Day,string Kind,string? Ware,int Weight,int Strength,bool Active,string Text);  // ↳ Für Anzeige und Proben: Stärke heute in Punkten, Active erst ab dem Morgen nach dem Ereignis.

public static class MemoryCatalog  // ↳ Liest und prüft Erinnerungen.psv einmal beim ersten Zugriff.
{  // ↳ Beginn von MemoryCatalog
    public static readonly string[] Circles=[Valley.HomeCircle,Valley.FirmCircle,Valley.CrewCircle];  // ↳ Die drei getrennten Kreise.
    public static readonly IReadOnlyDictionary<string,MemoryKind> Kinds=Read();  // ↳ Alle Arten nach Schlüssel.
    static IReadOnlyDictionary<string,MemoryKind> Read(){  // ↳ Liest die eingebettete Tabelle.
        using var stream=typeof(MemoryCatalog).Assembly.GetManifestResourceStream("Erinnerungen.psv")!;  // ↳ Die Tabelle ist als Ressource im Kern eingebettet.
        using var file=new StreamReader(stream);  // ↳ Liest zeilenweise.
        Dictionary<string,MemoryKind> kinds=new(StringComparer.Ordinal);  // ↳ Schlüssel ohne Landeseinstellung.
        while(file.ReadLine() is {} raw){  // ↳ Geht jede Zeile durch.
            string line=raw.Trim();  // ↳ Entfernt Leerraum am Rand.
            if(line.Length==0||line[0]=='#')continue;  // ↳ Überspringt Leerzeilen und Erläuterungen.
            var a=line.Split('|');  // ↳ Zerlegt die Zeile in ihre Felder.
            if(a.Length!=7||a.Any(string.IsNullOrWhiteSpace))throw Bad("unvollständige Zeile",line);  // ↳ Genau sieben gefüllte Felder.
            if(!Circles.Contains(a[1]))throw Bad("unbekannter Kreis",line);  // ↳ Nur Haushalt, Betrieb oder Personal.
            if(!int.TryParse(a[2],NumberStyles.AllowLeadingSign,CultureInfo.InvariantCulture,out int weight)||weight==0||Math.Abs(weight)>20)  // ↳ Gewicht von ±1 bis ±20 Punkten.
                throw Bad("Gewicht",line);  // ↳ Null oder zu große Gewichte brechen den Start ab.
            if(!int.TryParse(a[3],NumberStyles.None,CultureInfo.InvariantCulture,out int half)||half is <1 or >120)throw Bad("Halbwertszeit",line);  // ↳ Ein Tag bis vier Jahreszeiten.
            bool ware=a[4] switch{"ja"=>true,"nein"=>false,_=>throw Bad("Angabe zur Ware",line)};  // ↳ Mit oder ohne Ware.
            if(!Text(a[5],40)||!Text(a[6],Valley.FriendLineLength-40)||a[6].Contains("{ware}",StringComparison.Ordinal)!=ware||a[5].Contains('{'))  // ↳ Zeile kurz, Satz passt mit Warenname in eine Gesprächszeile.
                throw Bad("Text",line);  // ↳ {ware} nur im Satz und genau bei Erinnerungen mit Ware.
            if(!kinds.TryAdd(a[0],new(a[0],a[1],weight,half,ware,a[5],a[6])))throw Bad("doppelte Art",line);  // ↳ Jede Art genau einmal.
        }  // ↳ Ende der Zeilen.
        foreach(string circle in Circles)if(!kinds.Values.Any(k=>k.Circle==circle))throw Bad("Kreis ohne Art",circle);  // ↳ Jeder Kreis braucht mindestens eine Art.
        return kinds;  // ↳ Geprüfte Arten.
    }  // ↳ Ende von Read
    static bool Text(string s,int max)=>s.Length>=3&&s.Length<=max&&!s.Contains('·')&&!s.Any(char.IsControl);  // ↳ Passt in eine Zeile und enthält keinen Trenner der Anzeige.
    static InvalidDataException Bad(string what,string line)=>new($"Erinnerungen · {what}: {line}");  // ↳ Eine fehlerhafte Tabelle bricht den Start ab.
}  // ↳ Ende von MemoryCatalog

public sealed partial class Valley  // ↳ Gedächtnis der Menschen im Tal.
{  // ↳ Beginn von Valley
    public const string HomeCircle="haushalt",FirmCircle="betrieb",CrewCircle="personal";  // ↳ Kreise mit getrenntem Wissen.
    public const int MemoryCap=12,MemoryDaily=6,MemoryRange=50,MemoryLimit=6;  // ↳ Zwölf Erinnerungen nach der Nacht, sechs neue am Tag, Haltung ±50, Preiswirkung ±6 Prozentpunkte.
    public const int MemoryAngry=-30,MemoryFond=20,FirmGrudge=-20,CrewTie=15,CrewLoad=6;  // ↳ Weniger Einkauf, Nachsicht, kein neuer Vertrag, Wirkung auf Angestellte, Last der Überstunden.
    public bool MemoryOn=>VillageLife;  // ↳ Nur Höfe mit Dorfleben erinnern.
    static string HomeKey(int id)=>id.ToString(CultureInfo.InvariantCulture);  // ↳ Haushalt 2 bis 5 als Kennung im Spielstand.
    Remembrance? Track(string circle,string who)=>S.Memory?.People.Find(p=>p.Circle==circle&&p.Who==who);  // ↳ Wissen genau einer Person.

    // Stärke in Tausendstel Punkten am Tag day: je volle Halbwertszeit die Hälfte, dazwischen eine gerade Linie zur
    // nächsten Hälfte. Nur ganze Zahlen, so ergeben Laden, Linux und Windows dieselbe Haltung.
    internal static long Strength(Recollection r,int day){  // ↳ Stärke einer Erinnerung an einem Tag.
        int age=day-r.Day;  // ↳ Alter in Spieltagen.
        if(age<0||!MemoryCatalog.Kinds.TryGetValue(r.Kind,out var kind))return 0;  // ↳ Künftige oder unbekannte Erinnerungen wirken nicht.
        int halves=age/kind.HalfLife,rest=age%kind.HalfLife;  // ↳ Ganze Halbwertszeiten und angebrochener Rest.
        if(halves>=40)return 0;  // ↳ Nach vierzig Halbierungen bleibt nichts.
        long value=r.Weight*1000L/(1L<<halves);  // ↳ Gewicht nach den ganzen Halbierungen, zur Null hin gerundet.
        return value-value*rest/(2L*kind.HalfLife);  // ↳ Im angebrochenen Abschnitt gleichmäßig zur nächsten Hälfte.
    }  // ↳ Ende von Strength
    static long Points(long milli)=>milli>=0?(milli+500)/1000:-((-milli+500)/1000);  // ↳ Tausendstel auf ganze Punkte, halbe Punkte von der Null weg.
    static bool Effective(Recollection r,int day)=>r.Day<day;  // ↳ Eine Erinnerung wirkt ab dem Morgen nach dem Ereignis.
    int Disposition(string circle,string who){  // ↳ Haltung einer Person heute, −50 bis +50.
        if(!MemoryOn||Track(circle,who) is not {} t)return 0;  // ↳ Ohne Dorfleben oder Erinnerung neutral.
        long sum=0;foreach(var n in t.Notes)if(Effective(n,F.Day))sum+=Strength(n,F.Day);  // ↳ Nur Erinnerungen von vor heute zählen.
        return (int)Math.Clamp(Points(sum),-MemoryRange,MemoryRange);  // ↳ Feste Grenze für jede Person.
    }  // ↳ Ende von Disposition
    public int Attitude(int id)=>id is >=2 and <=5?Disposition(HomeCircle,HomeKey(id)):0;  // ↳ Haltung eines Haushalts zum Hof, über den Tag gleich.
    public int FirmAttitude(string buyer)=>Disposition(FirmCircle,buyer);  // ↳ Haltung eines Vertragsbetriebs.
    public int CrewAttitude(string key)=>Disposition(CrewCircle,key);  // ↳ Haltung einer Arbeitskraft.
    public static string MoodWord(int attitude)=>attitude switch{  // ↳ Ein Wort für die Haltung, höchstens zehn Zeichen.
        <=MemoryAngry=>"verärgert",<=-12=>"enttäuscht",<=-4=>"skeptisch",<=3=>"neutral",<=11=>"zufrieden",<MemoryFond+10=>"dankbar",_=>"begeistert"};  // ↳ Grenzen bei −30, −12, −4, +3, +11 und +29 Punkten.
    public string AttitudeName(int id)=>MoodWord(Attitude(id));  // ↳ Haltung eines Haushalts in Worten.
    public bool Remembers(int id)=>MemoryOn&&id is >=2 and <=5&&Track(HomeCircle,HomeKey(id)) is {Notes.Count:>0};  // ↳ Der Haushalt hat mindestens eine Erinnerung.

    // Prozentpunkte auf Gebote am Hofstand und den Preis an der Haustür: je acht Punkte Haltung einer, dazu je vier Punkte
    // aus Erinnerungen an genau diese Ware einer, höchstens vier. Zusammen höchstens sechs in jede Richtung.
    public int MemoryPoints(int id,string k){  // ↳ Wirkung der Erinnerungen eines Haushalts auf den Preis einer Ware.
        if(!MemoryOn||id is <2 or >5||Track(HomeCircle,HomeKey(id)) is not {} t)return 0;  // ↳ Ohne Erinnerung kein Anteil.
        long ware=0;foreach(var n in t.Notes)if(n.Ware==k&&Effective(n,F.Day))ware+=Strength(n,F.Day);  // ↳ Nur Erinnerungen an genau diese Ware.
        int general=Attitude(id)/8,special=(int)Math.Clamp(Points(ware)/4,-4,4);  // ↳ Zur Null hin gerundet, damit kleine Erinnerungen keinen Preis bewegen.
        return Math.Clamp(general+special,-MemoryLimit,MemoryLimit);  // ↳ Feste Grenze, auch für die Gebotsgrenze nach dem Laden.
    }  // ↳ Ende von MemoryPoints
    internal int MemoryBound=>MemoryOn?MemoryLimit:0;  // ↳ Fester Spielraum der Gebotsgrenze, unabhängig vom Tag, damit Zusagen über Mitternacht gültig bleiben.
    internal int MemoryRestraint(int id)=>Attitude(id)<=MemoryAngry?1:0;  // ↳ Ein verärgerter Haushalt kauft eine Portion weniger.

    // Für Anzeige und Proben: neueste Erinnerungen zuerst, mit heutiger Stärke.
    public IReadOnlyList<MemoryLine> Recollections(int id)=>id is >=2 and <=5?Lines(HomeCircle,HomeKey(id)):[];  // ↳ Erinnerungen eines Haushalts.
    public IReadOnlyList<MemoryLine> FirmRecollections(string buyer)=>Lines(FirmCircle,buyer);  // ↳ Erinnerungen eines Betriebs.
    public IReadOnlyList<MemoryLine> CrewRecollections(string key)=>Lines(CrewCircle,key);  // ↳ Erinnerungen einer Arbeitskraft.
    IReadOnlyList<MemoryLine> Lines(string circle,string who){  // ↳ Gemeinsame Aufbereitung aller Kreise.
        if(!MemoryOn||Track(circle,who) is not {} t)return [];  // ↳ Ohne Erinnerung leer.
        return t.Notes.Select(n=>new MemoryLine(n.Day,n.Kind,n.Ware,n.Weight,(int)Points(Strength(n,F.Day)),Effective(n,F.Day),MemoryText(n)))  // ↳ Stärke und Text je Erinnerung.
            .OrderByDescending(x=>x.Day).ThenByDescending(x=>Math.Abs(x.Strength)).ThenBy(x=>x.Kind,StringComparer.Ordinal).ToArray();  // ↳ Neueste zuerst, dann die stärkere.
    }  // ↳ Ende von Lines
    string WareName(string k)=>Content.Goods.TryGetValue(k,out var g)?g.Name:k;  // ↳ Name der Ware wie im übrigen Spiel.
    string MemoryText(Recollection n)=>MemoryCatalog.Kinds.TryGetValue(n.Kind,out var kind)?  // ↳ Zeile der Übersicht.
        (n.Ware is {} k?$"{WareName(k)}   ·   {kind.Line}":kind.Line):n.Kind;  // ↳ Mit Ware vorn, sonst nur die Zeile.
    Recollection? Strongest(string circle,string who,int sign=0){  // ↳ Wirksame Erinnerung mit der größten Stärke, wahlweise nur gute oder schlechte.
        if(!MemoryOn||Track(circle,who) is not {} t)return null;  // ↳ Ohne Erinnerung keine.
        return t.Notes.Where(n=>Effective(n,F.Day)&&(sign==0||Math.Sign(n.Weight)==sign))  // ↳ Nur ab heute wirksame Erinnerungen.
            .OrderByDescending(n=>Math.Abs(Strength(n,F.Day))).ThenByDescending(n=>n.Day).ThenBy(n=>n.Kind,StringComparer.Ordinal).FirstOrDefault();  // ↳ Feste Reihenfolge bei gleicher Stärke.
    }  // ↳ Ende von Strongest
    // Ein Satz in der ersten Person über die stärkste wirksame Erinnerung, leer ohne Erinnerung. Für Gespräche im Dorf.
    public string MemoryRemark(int id)=>id is >=2 and <=5&&Strongest(HomeCircle,HomeKey(id)) is {} n?Saying(n):"";  // ↳ Satz eines Haushalts.
    public string FirmRemark(string buyer)=>Strongest(FirmCircle,buyer) is {} n?Saying(n):"";  // ↳ Satz eines Betriebs.
    public string CrewRemark(string key)=>Strongest(CrewCircle,key) is {} n?Saying(n):"";  // ↳ Satz einer Arbeitskraft.
    string Saying(Recollection n)=>MemoryCatalog.Kinds[n.Kind].Saying.Replace("{ware}",n.Ware is {} k?WareName(k):"",StringComparison.Ordinal);  // ↳ Ware in den Satz einsetzen.

    // Wirkung in Worten für die Übersicht.
    public string MemoryEffect(int id){  // ↳ Was die Erinnerungen eines Haushalts heute bewirken.
        if(!Remembers(id))return "";  // ↳ Ohne Erinnerung kein Satz.
        int attitude=Attitude(id),general=attitude/8;  // ↳ Haltung und allgemeiner Anteil.
        var wares=Recollections(id).Where(x=>x.Active&&x.Ware!=null).Select(x=>x.Ware!).Distinct().ToArray();  // ↳ Waren mit wirksamer Erinnerung.
        string? ware=wares.Where(k=>MemoryPoints(id,k)!=general).OrderByDescending(k=>Math.Abs(MemoryPoints(id,k)-general)).ThenBy(k=>k,StringComparer.Ordinal).FirstOrDefault();  // ↳ Ware mit der deutlichsten eigenen Wirkung.
        List<string> parts=[];  // ↳ Teilsätze.
        if(general!=0||ware==null)parts.Add($"Gebote {Signed(general)} %");  // ↳ Wirkung auf alle Waren.
        if(ware!=null)parts.Add($"{WareName(ware)} {Signed(MemoryPoints(id,ware))} %");  // ↳ Wirkung auf die Ware mit eigener Erinnerung.
        if(attitude<=MemoryAngry)parts.Add("kauft eine Portion weniger");  // ↳ Weniger Nachfrage.
        else if(attitude>=MemoryFond)parts.Add("nimmt kleine Fehler nicht übel");  // ↳ Nachsicht.
        return string.Join("   ·   ",parts);  // ↳ Ein Satz für die Zeile.
    }  // ↳ Ende von MemoryEffect
    static string Signed(int n)=>n>0?$"+{n}":n<0?$"−{-n}":"±0";  // ↳ Vorzeichen wie in der Preisaufschlüsselung.
    public string FirmEffect(string buyer){  // ↳ Was die Erinnerungen eines Betriebs heute bewirken.
        if(!MemoryOn||Track(FirmCircle,buyer) is not {Notes.Count:>0})return "";  // ↳ Ohne Erinnerung kein Satz.
        return FirmAttitude(buyer)<=FirmGrudge?$"kein neuer Liefervertrag vor Tag {FirmOpenDay(buyer)}":"neue Lieferverträge möglich";  // ↳ Sperre mit Tag oder offen.
    }  // ↳ Ende von FirmEffect
    public string CrewEffect(string key){  // ↳ Was die Erinnerungen einer Arbeitskraft heute bewirken.
        if(!MemoryOn||Track(CrewCircle,key) is not {Notes.Count:>0})return "";  // ↳ Ohne Erinnerung kein Satz.
        int attitude=CrewAttitude(key);  // ↳ Haltung heute.
        string mood=attitude>=CrewTie?"Zufriedenheit +1 je Nacht":attitude<=-CrewTie?"Zufriedenheit −1 je Nacht":"";  // ↳ Wirkung über Nacht.
        string extra=attitude<=-CrewTie?"keine Überstunden":attitude<CrewTie&&OvertimeLoad(key)>=CrewLoad?"lehnt weitere Überstunden ab":"";  // ↳ Wirkung auf Überstunden.
        return string.Join("   ·   ",new[]{mood,extra}.Where(x=>x!=""))is {Length:>0} text?text:"keine Wirkung";  // ↳ Beide Teile oder ein Hinweis.
    }  // ↳ Ende von CrewEffect

    // Betriebe: Unter −20 Punkten schließt der Betrieb keinen neuen Liefervertrag. Laufende Verträge bleiben.
    internal string FirmRefusal(string buyer){  // ↳ Sperrgrund für DealQuote, leer ohne Sperre.
        if(!MemoryOn||FirmAttitude(buyer)>FirmGrudge||!Content.Buyers.TryGetValue(buyer,out var b))return "";  // ↳ Ohne Groll keine Sperre.
        string why=Strongest(FirmCircle,buyer,-1) is {} n?MemoryText(n):"früheren Lieferungen";  // ↳ Stärkster Ärger als Grund.
        return $"{b.Name} schließt nach „{why}“ vorerst keinen neuen Vertrag. Wieder ab Tag {FirmOpenDay(buyer)}.";  // ↳ Grund und Tag, ab dem die Sperre ohne neuen Ärger endet.
    }  // ↳ Ende von FirmRefusal
    internal int FirmOpenDay(string buyer){  // ↳ Erster Tag, an dem die Haltung ohne neue Erinnerung über der Sperre liegt.
        if(Track(FirmCircle,buyer) is not {} t)return F.Day;  // ↳ Ohne Erinnerung sofort.
        for(int day=F.Day+1;day<=F.Day+400;day++){  // ↳ Höchstens gut drei Jahreszeiten voraus.
            long sum=0;foreach(var n in t.Notes)if(Effective(n,day))sum+=Strength(n,day);  // ↳ Dieselbe Rechnung wie am jeweiligen Tag.
            if(Math.Clamp(Points(sum),-MemoryRange,MemoryRange)>FirmGrudge)return day;  // ↳ Erster freier Tag.
        }  // ↳ Ende der Vorschau.
        return F.Day+400;  // ↳ Grenze der Vorschau.
    }  // ↳ Ende von FirmOpenDay

    // Angestellte: Unter −15 Punkten keine Überstunde. Ohne gute Haltung lehnt ab, wer zuletzt sechs Punkte Überstunden trägt.
    int OvertimeLoad(string key){  // ↳ Last der wirksamen Überstunden in Punkten.
        if(Track(CrewCircle,key) is not {} t)return 0;  // ↳ Ohne Erinnerung keine Last.
        long sum=0;foreach(var n in t.Notes)if(n.Kind=="ueberstunde"&&Effective(n,F.Day))sum-=Strength(n,F.Day);  // ↳ Überstunden zählen positiv als Last.
        return (int)Points(sum);  // ↳ Ganze Punkte.
    }  // ↳ Ende von OvertimeLoad
    internal string CrewRefusal(Worker w){  // ↳ Sperrgrund für OvertimeBlock, leer ohne Sperre.
        if(!MemoryOn)return "";  // ↳ Ohne Dorfleben wie bisher.
        int attitude=CrewAttitude(w.Key);string first=w.Name.Split(' ')[0];  // ↳ Haltung und Vorname.
        if(attitude<=-CrewTie)return $"{first} ist verstimmt und macht heute keine Überstunde.";  // ↳ Schlechte Erfahrungen.
        if(attitude<CrewTie&&OvertimeLoad(w.Key)>=CrewLoad)return $"{first} hat zuletzt oft länger gearbeitet und lehnt heute ab.";  // ↳ Zu viele Überstunden in kurzer Zeit.
        return "";  // ↳ Bereit.
    }  // ↳ Ende von CrewRefusal
    internal int CrewMood(string key)=>!MemoryOn?0:CrewAttitude(key) switch{>=CrewTie=>1,<=-CrewTie=>-1,_=>0};  // ↳ Zufriedenheit über Nacht.

    // Neue Erinnerung mit dem heutigen Tag. Gleiche Art und Ware am selben Tag fassen sich bis zum doppelten Gewicht
    // zusammen. Ein wohlgesonnener Haushalt nimmt Ärger nur halb so schwer. Mehr als sechs neue am Tag fallen weg.
    internal void Memorize(string circle,string who,string kind,string? ware=null,int? weight=null){  // ↳ Einziger Weg, auf dem Erinnerungen entstehen.
        if(!MemoryOn||!MemoryCatalog.Kinds.TryGetValue(kind,out var def)||def.Circle!=circle||def.Ware!=(ware!=null))return;  // ↳ Nur passende Arten auf Höfen mit Dorfleben.
        int w=weight??def.Weight;  // ↳ Gewicht aus der Tabelle oder ausdrücklich, etwa bei der Aussprache.
        if(Math.Sign(w)!=Math.Sign(def.Weight))return;  // ↳ Eine Art behält ihr Vorzeichen.
        if(circle==HomeCircle&&w<0&&int.TryParse(who,NumberStyles.None,CultureInfo.InvariantCulture,out int id)&&Attitude(id)>=MemoryFond)  // ↳ Nachsicht bei guter Haltung.
            w=Math.Min(-1,w/2);  // ↳ Halbes Gewicht, mindestens ein Punkt.
        var book=S.Memory??=new();  // ↳ Spielstandteil mit der ersten Erinnerung anlegen.
        var track=Track(circle,who);  // ↳ Wissen dieser Person.
        if(track==null){track=new(){Circle=circle,Who=who};book.People.Add(track);}  // ↳ Erste Erinnerung dieser Person.
        int cap=2*Math.Abs(def.Weight),same=track.Notes.FindIndex(n=>n.Day==F.Day&&n.Kind==kind&&n.Ware==ware);  // ↳ Höchstes Gewicht und gleiche Erinnerung von heute.
        if(same>=0){  // ↳ Zusammenfassen.
            var old=track.Notes[same];  // ↳ Bisherige Erinnerung von heute.
            track.Notes[same]=old with{Weight=Math.Clamp(old.Weight+w,-cap,cap)};  // ↳ Bis zum doppelten Gewicht.
        }else if(track.Notes.Count(n=>n.Day==F.Day)<MemoryDaily){  // ↳ Höchstens sechs neue am Tag.
            track.Notes.Add(new(F.Day,kind,Math.Clamp(w,-cap,cap)){Ware=ware});  // ↳ Hinten, die Liste bleibt nach Tag geordnet.
        }  // ↳ Weitere fallen weg.
        Revision++;  // ↳ Ansichten lesen den neuen Stand.
    }  // ↳ Ende von Memorize

    // Nach den Geschäften des Tages und vor dem Tageswechsel: schwache Erinnerungen vergessen, je Person die zwölf
    // stärksten behalten und gerechnet für den neuen Tag melden, wer sich jetzt abwendet. Danach bleibt der Stand bis
    // zum nächsten Morgen unverändert, neue Erinnerungen wirken erst ab dem Tag danach.
    void MemoryNight(){  // ↳ Aufräumen vor dem Tageswechsel.
        if(!MemoryOn||S.Memory is not {} book)return;  // ↳ Ohne Erinnerungen nichts zu tun.
        int next=F.Day+1;  // ↳ Stärke am neuen Tag.
        List<string> notes=[];  // ↳ Meldungen für die Hofpost.
        foreach(var t in book.People.ToArray()){  // ↳ Jede Person für sich.
            int before=Disposition(t.Circle,t.Who);  // ↳ Haltung des endenden Tages.
            t.Notes.RemoveAll(n=>Points(Strength(n,next))==0);  // ↳ Vergessen, was morgen unter einem halben Punkt liegt.
            if(t.Notes.Count>MemoryCap){  // ↳ Je Person höchstens zwölf.
                var keep=t.Notes.OrderByDescending(n=>Math.Abs(Strength(n,next))).ThenByDescending(n=>n.Day).ThenBy(n=>n.Kind,StringComparer.Ordinal)  // ↳ Die stärksten, bei Gleichstand die neueren.
                    .ThenBy(n=>n.Ware??"",StringComparer.Ordinal).Take(MemoryCap).ToHashSet();  // ↳ Feste Reihenfolge für gleiche Eingaben.
                t.Notes.RemoveAll(n=>!keep.Contains(n));  // ↳ Die Reihenfolge nach Tag bleibt.
            }  // ↳ Ende der Obergrenze.
            if(t.Notes.Count==0){book.People.Remove(t);continue;}  // ↳ Vergessene Personen verschwinden aus dem Spielstand.
            long sum=0;foreach(var n in t.Notes)sum+=Strength(n,next);  // ↳ Haltung am neuen Tag, alle Erinnerungen sind dann wirksam.
            int after=(int)Math.Clamp(Points(sum),-MemoryRange,MemoryRange);  // ↳ Gleiche Grenze wie am Tag.
            if(t.Circle==HomeCircle&&before>MemoryAngry&&after<=MemoryAngry&&int.TryParse(t.Who,NumberStyles.None,CultureInfo.InvariantCulture,out int id))  // ↳ Ein Haushalt wird verärgert.
                notes.Add($"Erinnerung · {S.People[id].Name} ist verärgert über „{MemoryText(Strongest(t,next,-1)!)}“ und kauft ab morgen eine Portion weniger.");  // ↳ Grund und Folge.
            if(t.Circle==FirmCircle&&before>FirmGrudge&&after<=FirmGrudge&&Content.Buyers.TryGetValue(t.Who,out var b))  // ↳ Ein Betrieb wendet sich ab.
                notes.Add($"Erinnerung · {b.Name} schließt nach „{MemoryText(Strongest(t,next,-1)!)}“ vorerst keinen neuen Liefervertrag.");  // ↳ Laufende Verträge bleiben.
        }  // ↳ Ende der Personen.
        if(book.People.Count==0)S.Memory=null;  // ↳ Ohne Erinnerungen fehlt der Abschnitt wieder.
        foreach(string text in notes)AddNotice(text,BulletinKind.Warning,0,"memory");  // ↳ Die Hofpost führt zu den Erinnerungen.
    }  // ↳ Ende von MemoryNight
    static Recollection? Strongest(Remembrance t,int day,int sign)=>t.Notes.Where(n=>Math.Sign(n.Weight)==sign)  // ↳ Stärkste gute oder schlechte Erinnerung an einem Tag.
        .OrderByDescending(n=>Math.Abs(Strength(n,day))).ThenByDescending(n=>n.Day).ThenBy(n=>n.Kind,StringComparer.Ordinal).FirstOrDefault();  // ↳ Feste Reihenfolge.

    // Löscht das Wissen genau einer Person. Andere Personen, Kreise, Verträge und Buchungen bleiben. Während einer Dorfrunde
    // zu diesem Haushalt bleibt der vereinbarte Preis gebunden, darum erst danach.
    public Result ForgetPeople(string circle,string who){  // ↳ Vergessen auf Wunsch, etwa mit „Gespräche vergessen“.
        if(S.Memory is not {} book||book.People.FindIndex(p=>p.Circle==circle&&p.Who==who) is var i&&i<0)return No("Keine Erinnerung für diese Person.");  // ↳ Nichts zu löschen.
        if(circle==HomeCircle&&int.TryParse(who,NumberStyles.None,CultureInfo.InvariantCulture,out int id)&&id is >=2 and <=5&&S.People[id].Jobs.Any(j=>j.Tool=="meet"))  // ↳ Laufende Lieferung an die Haustür.
            return No($"{S.People[id].Name} wartet gerade auf eine Lieferung. Danach kannst du die Erinnerungen löschen.");  // ↳ Der Preis der Dorfrunde bleibt gültig.
        book.People.RemoveAt(i);  // ↳ Nur diese Person vergisst.
        if(book.People.Count==0)S.Memory=null;  // ↳ Leerer Abschnitt fällt weg.
        Revision++;  // ↳ Ansichten und Modellkontext lesen den neuen Stand.
        return Yes("Erinnerungen dieser Person gelöscht.");  // ↳ Bestätigung.
    }  // ↳ Ende von ForgetPeople
    // Für die Messung über zehn Spieljahre: Zahl der Erinnerungen und Bytes im Spielstand je Person.
    public (int Entries,int Bytes) MemoryFootprint(string circle,string who)=>Track(circle,who) is {} t?  // ↳ Getrennt von Hofchronik und Kundenbuch.
        (t.Notes.Count,JsonSerializer.SerializeToUtf8Bytes(t,Data.Json).Length):(0,0);  // ↳ Mit denselben Einstellungen wie der Spielstand.

    // Prüft den Abschnitt beim Laden: bekannte Kreise und Personen, Arten mit passendem Kreis, Vorzeichen und Grenzen,
    // Ware nur bei Arten mit Ware, Tage geordnet und nicht in der Zukunft, höchstens zwölf ältere und sechs heutige.
    internal bool ValidMemory(){  // ↳ Ladeprüfung des Gedächtnisses.
        if(S.Memory is not {} book)return true;  // ↳ Höfe ohne Erinnerung.
        if(!MemoryOn||book.People is not {Count:>0}||book.People.Any(p=>p==null||p.Notes==null||p.Circle==null||p.Who==null))return false;  // ↳ Nur mit Dorfleben und nie leer.
        if(book.People.Select(p=>(p.Circle,p.Who)).Distinct().Count()!=book.People.Count)return false;  // ↳ Je Person ein Eintrag.
        foreach(var p in book.People){  // ↳ Jede Person für sich.
            bool known=p.Circle switch{  // ↳ Kennung passt zum Kreis.
                HomeCircle=>p.Who is "2" or "3" or "4" or "5",  // ↳ Die vier Haushalte.
                FirmCircle=>Content.Buyers.ContainsKey(p.Who),  // ↳ Betriebe aus dem Katalog.
                CrewCircle=>S.Staff?.Crew.Any(w=>w.Key==p.Who&&!w.Left)==true,  // ↳ Nur wer noch auf dem Hof arbeitet.
                _=>false};  // ↳ Unbekannter Kreis.
            if(!known||p.Notes.Count==0)return false;  // ↳ Keine leeren oder fremden Einträge.
            int previous=0,today=0,older=0;  // ↳ Reihenfolge und Zählung.
            HashSet<(int,string,string?)> seen=[];  // ↳ Je Tag, Art und Ware ein Eintrag.
            foreach(var n in p.Notes){  // ↳ Jede Erinnerung.
                if(n==null||n.Kind==null||!MemoryCatalog.Kinds.TryGetValue(n.Kind,out var def)||def.Circle!=p.Circle)return false;  // ↳ Bekannte Art im richtigen Kreis.
                if(n.Day<1||n.Day>F.Day||n.Day<previous||!seen.Add((n.Day,n.Kind,n.Ware)))return false;  // ↳ Geordnet, nicht in der Zukunft, ohne Doppel.
                if(n.Weight==0||Math.Sign(n.Weight)!=Math.Sign(def.Weight)||Math.Abs(n.Weight)>2*Math.Abs(def.Weight))return false;  // ↳ Vorzeichen und Grenze der Art.
                if(def.Ware!=(n.Ware!=null)||n.Ware!=null&&!Content.Goods.ContainsKey(n.Ware))return false;  // ↳ Ware nur, wo die Art sie kennt.
                if(n.Day==F.Day)today++;else{older++;if(Points(Strength(n,F.Day))==0)return false;}  // ↳ Ältere wurden über Nacht aufgeräumt.
                previous=n.Day;  // ↳ Nächster Vergleich.
            }  // ↳ Ende der Erinnerungen.
            if(today>MemoryDaily||older>MemoryCap)return false;  // ↳ Feste Obergrenzen je Person.
        }  // ↳ Ende der Personen.
        return true;  // ↳ Gültig.
    }  // ↳ Ende von ValidMemory
}  // ↳ Ende von Valley
