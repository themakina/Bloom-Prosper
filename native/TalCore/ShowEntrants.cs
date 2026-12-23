namespace Tal;  // ↳ Ordnet Mitbewerber und Sonderpreise der Dorfschau dem Tal zu

// BP-094.21 · Mitbewerber und Sonderpreise der Dorfschau. Zu jeder Schau melden in jeder Klasse zwei bis vier Leute aus
// dem Dorf ein Stück an, im ersten Jahr wenige, später mehr und stärkere. Güte, Frische und Saisonware ihres Stücks
// folgen aus Stärke, Spieljahr und einem festen Wurf je Hof, Schautag, Klasse und Person. Dieselbe Schau hat darum
// immer dieselben Mitbewerber mit denselben Punkten, auch nach dem Laden. Ihre Punkte zählen nach denselben Regeln wie
// die des Hofs. Sie bestimmen nur den Platz des Hofs in der Klasse und den Sonderpreis, nie Medaille, Siegel, Rekord
// oder Ansehen. Je Schau stiftet ein Betrieb oder Verein einen Sonderpreis in einer Klasse. Er geht an das beste Stück
// nach seiner Wertung, das mindestens Bronze hat, bei Gleichstand an den Hof. Kein Wurf verbraucht einen Zufallszug,
// nichts wird gespeichert, gebucht oder bezahlt. Die Leute stehen in Mitbewerber.psv, die Preise in Sonderpreise.psv.

// Eine Person aus Mitbewerber.psv: Name, Herkunft im Dorf, Schauklassen, Stärke 1 bis 3, erstes Jahr, eigene Sorten, Waren.
public sealed record ShowEntrant(string Name,string From,string[] Classes,int Skill,int Year,bool Bred,string[] Goods);  // ↳ Unveränderliche Zeile der Tabelle
// Ein Sonderpreis aus Sonderpreise.psv: Stifter im Wesfall, Klasse, Jahreszeiten, Jahr, Wertung und Anlass.
public sealed record ShowPrize(string Sponsor,string Class,int[] Seasons,int Year,string Rule,string Reason)  // ↳ Unveränderliche Zeile der Tabelle
{  // ↳ Beginn von ShowPrize
    public string Title=>"Sonderpreis "+Sponsor;  // ↳ Etwa „Sonderpreis der Mühle“
    public string Aim=>EntrantBook.Aims[Rule];  // ↳ Wofür die Jury ihn vergibt, etwa „für die frischeste Ware“
    public string Need=>EntrantBook.Needs[Rule];  // ↳ Welche Stücke zählen, als ganzer Satz
}  // ↳ Ende von ShowPrize
// Ein angemeldetes Stück. Who ist null für das Stück des Hofs.
public sealed record ShowPiece(ShowEntrant? Who,string Item,ShowScore Score)  // ↳ Ein Stück mit Punkten nach den Regeln der Jury
{  // ↳ Beginn von ShowPiece
    public bool Farm=>Who==null;  // ↳ Stück des eigenen Hofs
}  // ↳ Ende von ShowPiece
// Platz des Hofs in seiner Klasse von Field Stücken. Top ist das beste fremde Stück vor dem Hof, Level das erste
// punktgleiche und Next das beste fremde Stück hinter dem Hof, jeweils null, wenn es keines gibt.
public sealed record ShowPlace(int Place,int Field,ShowPiece? Top,ShowPiece? Level,ShowPiece? Next);  // ↳ Wird bei Bedarf neu berechnet
// Vergabe eines Sonderpreises. Winner ist null, wenn kein Stück die Bedingungen erfüllt.
public sealed record PrizeResult(ShowPrize Prize,ShowPiece? Winner);  // ↳ Wird bei Bedarf neu berechnet

public static class EntrantBook  // ↳ Liest und prüft Mitbewerber und Sonderpreise
{  // ↳ Beginn von EntrantBook
    public const int LastYear=6,Grown=5,Current=2,Shortest=30,Longest=90;  // ↳ Letztes Jahr mit eigenen Preisen und neuen Leuten wie in der Talgeschichte, Jahr, ab dem die Leute nicht mehr stärker werden, Gewicht neuer Leute, Länge des Anlasses
    public static readonly IReadOnlyDictionary<string,string> Aims=new Dictionary<string,string>{  // ↳ Die fünf Wertungen mit ihrem Ziel im Satz
        ["frisch"]="für die frischeste Ware",["guete"]="für die beste Güte",["punkte"]="für das beste Stück",  // ↳ Frische, Gütestufe, Punkte
        ["saison"]="für die beste Saisonware",["sorte"]="für die beste benannte Sorte"};  // ↳ Saisonware und benannte Sorte
    public static readonly IReadOnlyDictionary<string,string> Needs=new Dictionary<string,string>{  // ↳ Welche Stücke je Wertung zählen
        ["frisch"]="Es zählen nur Stücke mit Medaille.",["guete"]="Es zählen nur Stücke mit Medaille.",["punkte"]="Es zählen nur Stücke mit Medaille.",  // ↳ Mindestens Bronze
        ["saison"]="Es zählt nur Saisonware mit Medaille.",["sorte"]="Es zählen nur benannte Sorten mit Medaille."};  // ↳ Dazu Saisonware oder benannte Sorte
    public static readonly IReadOnlyList<ShowEntrant> Entrants=ReadEntrants();  // ↳ Wird einmal beim ersten Zugriff gelesen und geprüft
    public static readonly IReadOnlyList<ShowPrize> Prizes=ReadPrizes();  // ↳ Wird einmal beim ersten Zugriff gelesen und geprüft

    // Größe des Felds ohne den Hof: im ersten Jahr zwei oder drei, im zweiten drei, ab dem dritten drei oder vier.
    public static int FieldSize(int year,uint roll)=>year<=1?2+(int)(roll%2):year==2?3:3+(int)(roll%2);  // ↳ Der Wurf entscheidet nur zwischen zwei Größen
    // Leute, die in einer Klasse und einem Jahr anmelden, in der Reihenfolge der Tabelle.
    public static List<ShowEntrant> Eligible(string cls,int year)=>Entrants.Where(r=>r.Year<=year&&r.Classes.Contains(cls)).ToList();  // ↳ Wer einmal dabei ist, bleibt dabei
    // Preise einer Jahreszeit: bis zum sechsten Jahr die Preise dieses Jahres, danach alle Preise der Jahreszeit.
    public static List<ShowPrize> PrizesOf(int season,int year)=>Prizes.Where(p=>p.Seasons.Contains(season)&&(year>LastYear||p.Year==year)).ToList();  // ↳ Mindestens zwei je Jahreszeit und Jahr
    // Ob ein Stück dieser Ware beim Hof eine benannte Sorte tragen kann: Baumobst mit Sorte, was daraus eingekocht wird,
    // und Erbse, Buschbohne und Kürbis aus eigener Zucht. Dieselbe Regel gilt für die Leute aus dem Dorf.
    public static bool Nameable(string item)=>Valley.TreeFruitKey(item)||Valley.Library.Recipes.ContainsKey(item)||Valley.BreedCrop(item);  // ↳ Wie ShowBook.Score über Cultivar und Line

    // Welches Stück den Preis gewinnt: nur Stücke mit Medaille, für Saisonware und Sorte nur solche. Bei Gleichstand
    // gewinnt das frühere Stück der Liste, der Hof steht darum vorn. null, wenn kein Stück zählt.
    public static ShowPiece? Winner(string rule,IEnumerable<ShowPiece> pieces){  // ↳ Rechnet nur, ändert nichts
        ShowPiece? best=null;long top=-1;  // ↳ Bisher bestes Stück und sein Wert
        foreach(var p in pieces){  // ↳ Geht die Stücke in ihrer Reihenfolge durch
            var s=p.Score;  // ↳ Punkte nach den Regeln der Jury
            if(s.Medal<1||rule=="saison"&&!s.Season||rule=="sorte"&&!s.Named)continue;  // ↳ Ohne Medaille oder ohne verlangte Eigenschaft zählt das Stück nicht
            long value=rule switch{"frisch"=>s.Fresh,"guete"=>s.Grade*1000L+s.Total,_=>s.Total};  // ↳ Frische, Güte vor Punkten oder Punkte
            if(value>top){best=p;top=value;}  // ↳ Nur ein höherer Wert verdrängt das frühere Stück
        }  // ↳ Ende der Stücke
        return best;  // ↳ Gewinner oder null
    }  // ↳ Ende von Winner

    static InvalidDataException Bad(string file,string why,string line)=>new(file+" · "+why+" · "+line);  // ↳ Fehler mit Tabelle, Grund und Zeile
    static IEnumerable<string[]> Rows(string file,int fields){  // ↳ Liest eine eingebettete Tabelle ohne Erläuterungen
        using var stream=typeof(EntrantBook).Assembly.GetManifestResourceStream(file)!;  // ↳ Die Tabelle ist als Ressource eingebettet
        using var reader=new StreamReader(stream);  // ↳ Liest die Tabelle zeilenweise
        while(reader.ReadLine() is {} raw){  // ↳ Geht jede Zeile durch
            string line=raw.Trim();  // ↳ Entfernt Leerraum am Rand
            if(line.Length==0||line[0]=='#')continue;  // ↳ Überspringt Leerzeilen und Erläuterungen
            var a=line.Split('|');  // ↳ Zerlegt die Zeile in ihre Felder
            if(a.Length!=fields||a.Any(string.IsNullOrWhiteSpace)||a.Any(x=>x!=x.Trim()))throw Bad(file,"Zeile unvollständig",line);  // ↳ Genau so viele gefüllte Felder
            yield return a;  // ↳ Liefert die Felder der Zeile
        }  // ↳ Ende der Zeilen
    }  // ↳ Ende von Rows
    static int Digit(string file,string text,int low,int high,string what,string line)=>  // ↳ Eine einzelne Ziffer im erlaubten Bereich
        text.Length==1&&text[0]-'0' is var n&&n>=low&&n<=high?n:throw Bad(file,what+" "+low+" bis "+high,line);  // ↳ Sonst bricht der Start ab

    static IReadOnlyList<ShowEntrant> ReadEntrants(){  // ↳ Liest Mitbewerber.psv
        const string file="Mitbewerber.psv";  // ↳ Name der Ressource
        List<ShowEntrant> all=[];  // ↳ Gesammelte Leute
        HashSet<string> first=[],last=[];  // ↳ Vor- und Nachnamen höchstens einmal
        foreach(var a in Rows(file,7)){  // ↳ Name|Herkunft|Klassen|Stärke|ab Jahr|eigene Sorte|Waren
            string line=string.Join('|',a);  // ↳ Für Fehlermeldungen
            var name=a[0].Split(' ');  // ↳ Vorname und Nachname
            if(name.Length!=2||name.Any(n=>n.Length<2||!char.IsUpper(n[0])||!n.Skip(1).All(char.IsLower)))throw Bad(file,"Name aus Vor- und Nachname",line);  // ↳ Etwa „Hedwig Lenz“
            if(!first.Add(name[0])||!last.Add(name[1]))throw Bad(file,"Vor- oder Nachname doppelt",line);  // ↳ Keine zwei Leute mit gleichem Namensteil
            if(!(a[1].StartsWith("vom ",StringComparison.Ordinal)||a[1].StartsWith("von der ",StringComparison.Ordinal)||a[1].StartsWith("aus dem ",StringComparison.Ordinal)||a[1].StartsWith("aus der ",StringComparison.Ordinal))||a[1].Any(char.IsDigit))  // ↳ Herkunft im Wemfall
                throw Bad(file,"Herkunft mit vom, von der, aus dem oder aus der",line);  // ↳ Etwa „vom Mühlweg“
            var classes=a[2].Split(' ');  // ↳ Eine oder zwei Klassen
            if(classes.Length is <1 or >2||classes.Distinct().Count()!=classes.Length||classes.Any(c=>ShowBook.Class(c)==null))throw Bad(file,"Klassen",line);  // ↳ Nur Klassen der Dorfschau
            int skill=Digit(file,a[3],1,3,"Stärke",line),year=Digit(file,a[4],1,LastYear,"ab Jahr",line);  // ↳ Stärke und erstes Jahr
            bool bred=a[5] switch{"j"=>true,"n"=>false,_=>throw Bad(file,"eigene Sorte j oder n",line)};  // ↳ Zieht eigene Sorten
            var goods=a[6].Split(' ');  // ↳ Waren der Person
            if(goods.Distinct().Count()!=goods.Length||goods.Any(k=>ShowBook.ClassOf(k) is not {} c||!classes.Contains(c.Key)))throw Bad(file,"Ware fremd oder doppelt",line);  // ↳ Nur Waren der eigenen Klassen
            if(classes.Any(c=>goods.Count(k=>ShowBook.ClassOf(k)!.Key==c)<2))throw Bad(file,"je Klasse mindestens zwei Waren",line);  // ↳ Sonst bringt die Person immer dasselbe
            if(bred&&!goods.Any(Nameable))throw Bad(file,"eigene Sorte ohne Ware mit Sorte",line);  // ↳ Die Angabe muss wirken können
            all.Add(new(a[0],a[1],classes,skill,year,bred,goods));  // ↳ Legt die geprüfte Person ab
        }  // ↳ Ende der Zeilen
        foreach(var c in ShowBook.Classes)for(int year=1;year<=LastYear;year++){  // ↳ Jede Klasse in jedem Jahr
            int need=FieldSize(year,1);  // ↳ Größtes Feld des Jahres
            if(all.Count(r=>r.Year<=year&&r.Classes.Contains(c.Key))<need)throw new InvalidDataException($"{file} · zu wenig Leute für {c.Key} im Jahr {year}, nötig {need}");  // ↳ Sonst bleibt ein Feld zu klein
        }  // ↳ Ende der Abdeckung
        return all;  // ↳ Liefert alle Leute
    }  // ↳ Ende von ReadEntrants

    static IReadOnlyList<ShowPrize> ReadPrizes(){  // ↳ Liest Sonderpreise.psv
        const string file="Sonderpreise.psv";  // ↳ Name der Ressource
        List<ShowPrize> all=[];  // ↳ Gesammelte Preise
        HashSet<string> reasons=[];  // ↳ Jeder Anlass höchstens einmal
        foreach(var a in Rows(file,6)){  // ↳ Stifter|Klasse|Jahreszeiten|ab Jahr|Wertung|Anlass
            string line=string.Join('|',a);  // ↳ Für Fehlermeldungen
            if(!(a[0].StartsWith("der ",StringComparison.Ordinal)||a[0].StartsWith("des ",StringComparison.Ordinal))||a[0].Length<7)throw Bad(file,"Stifter im Wesfall mit der oder des",line);  // ↳ Etwa „der Mühle“
            if(ShowBook.Class(a[1]) is not {} cls)throw Bad(file,"Klasse",line);  // ↳ Nur Klassen der Dorfschau
            var seasons=a[2].Split(' ').Select(s=>Digit(file,s,0,3,"Jahreszeit",line)).ToArray();  // ↳ Jahreszeiten 0 bis 3
            if(seasons.Distinct().Count()!=seasons.Length)throw Bad(file,"Jahreszeit doppelt",line);  // ↳ Jede Jahreszeit höchstens einmal
            int year=Digit(file,a[3],1,LastYear,"ab Jahr",line);  // ↳ Jahr des Preises
            if(!Aims.ContainsKey(a[4]))throw Bad(file,"Wertung frisch, guete, punkte, saison oder sorte",line);  // ↳ Nur bekannte Wertungen
            if(a[4]=="saison"&&seasons.Any(s=>!cls.Items.Any(k=>ShowBook.InSeason(k,s))))throw Bad(file,"Saisonpreis ohne Saisonware der Klasse",line);  // ↳ Etwa kein Fruchtgemüse im Winter
            if(a[4]=="sorte"&&!cls.Items.Any(Nameable))throw Bad(file,"Sortenpreis in einer Klasse ohne Sorten",line);  // ↳ Etwa nicht im Stall
            string text=a[5];  // ↳ Anlass als ganzer Satz
            if(text.Length is <Shortest or >Longest||!char.IsUpper(text[0])||text[^1]!='.'||text.Contains("  ")||text.Contains('·')||text.Any(char.IsDigit)||text.Contains('€'))  // ↳ Ein ganzer Satz ohne Zahl und Preis
                throw Bad(file,"Anlass zu lang, zu kurz oder unvollständig",line);  // ↳ Ein fehlerhafter Satz bricht den Start ab
            if(!reasons.Add(text))throw Bad(file,"Anlass doppelt",line);  // ↳ Jeder Anlass höchstens einmal
            all.Add(new(a[0],cls.Key,seasons,year,a[4],text));  // ↳ Legt den geprüften Preis ab
        }  // ↳ Ende der Zeilen
        for(int season=0;season<4;season++)for(int year=1;year<=LastYear;year++)  // ↳ Jede Jahreszeit in jedem Jahr
            if(all.Count(p=>p.Year==year&&p.Seasons.Contains(season))<2)throw new InvalidDataException($"{file} · Jahreszeit {season} im Jahr {year} braucht mindestens zwei Preise");  // ↳ Sonst wechselt der Preis nicht
        return all;  // ↳ Liefert alle Preise
    }  // ↳ Ende von ReadPrizes
}  // ↳ Ende von EntrantBook

public sealed partial class Valley  // ↳ Ergänzt das Tal um Mitbewerber und Sonderpreise
{  // ↳ Beginn von Valley
    const int EntrantChannel=0x52495641,PrizeChannel=0x50524549;  // ↳ Eigene Kanäle „RIVA“ und „PREI“, damit sich keine andere Ziehung verschiebt

    // Feld einer Klasse an einem Schautag ohne den Hof. Die Leute werden ohne Zurücklegen gezogen, wer im laufenden Jahr
    // neu dazukommt, zählt doppelt. Jede Person bringt eine ihrer Waren der Klasse, Saisonware zuerst.
    public static ShowPiece[] EntrantField(uint seed,int day,int year,int season,string cls){  // ↳ Liest nur, verbraucht keinen Zufallszug
        int index=0;  // ↳ Platz der Klasse statt ihres Namens
        while(index<ShowBook.Classes.Count&&ShowBook.Classes[index].Key!=cls)index++;  // ↳ Sucht die Klasse in der Reihenfolge der Schau
        if(index==ShowBook.Classes.Count)return [];  // ↳ Unbekannte Klasse ohne Feld
        uint roll=Mix(Mix(Mix(seed,EntrantChannel),day),index);  // ↳ Fester Wurf je Hof, Schautag und Klasse
        var rows=EntrantBook.Eligible(cls,year);  // ↳ Alle, die in diesem Jahr anmelden
        int story=Math.Clamp(year,1,EntrantBook.LastYear);  // ↳ Jahr, dessen neue Leute doppelt zählen
        int size=Math.Min(rows.Count,EntrantBook.FieldSize(year,Mix(roll,0)));  // ↳ Zwei bis vier Leute
        var drawn=Shuffle(rows,rows.Select(r=>r.Year==story?EntrantBook.Current:1).ToList(),Mix(roll,1)).Take(size);  // ↳ Gemeinsame Mischung wie bei den Nachrichten
        return drawn.Select(r=>EntrantPiece(r,cls,year,season,Mix(roll,2+EntrantIndex(r)))).ToArray();  // ↳ Je Person ein eigener Wurf
    }  // ↳ Ende von EntrantField
    static int EntrantIndex(ShowEntrant r){  // ↳ Platz der Person in der Tabelle
        for(int i=0;i<EntrantBook.Entrants.Count;i++)if(ReferenceEquals(EntrantBook.Entrants[i],r))return i;  // ↳ Dieselbe Zeile, nicht nur derselbe Name
        return -1;  // ↳ Kommt bei Zeilen aus der Tabelle nicht vor
    }  // ↳ Ende von EntrantIndex
    // Stück einer Person: Stärke 1 bis 3 und das Jahr bis zum fünften heben Güte und Frische. Saisonware ist frischer.
    internal static ShowPiece EntrantPiece(ShowEntrant who,string cls,int year,int season,uint roll){  // ↳ Rechnet nur, ändert nichts
        var goods=who.Goods.Where(k=>ShowBook.ClassOf(k)?.Key==cls).ToArray();  // ↳ Waren der Person in dieser Klasse
        var ripe=goods.Where(k=>ShowBook.InSeason(k,season)).ToArray();  // ↳ Davon gerade Saisonware
        var pool=ripe.Length>0?ripe:goods;  // ↳ Saisonware zuerst, sonst jede Ware der Klasse
        string item=pool[Mix(roll,1)%(uint)pool.Length];  // ↳ Fester Wurf für die Ware
        bool inSeason=ShowBook.InSeason(item,season);  // ↳ Saisonware wie beim Hof nach der Jahreszeit des Schautags
        int story=Math.Clamp(year,1,EntrantBook.Grown),s=who.Skill;  // ↳ Ab dem fünften Jahr wachsen die Leute nicht weiter, auch nicht mit den neuen Leuten des sechsten
        int u=(int)(Mix(roll,2)%100),premium=6+8*(s-1)+6*(story-1),low=Math.Max(4,34-6*(s-1)-5*(story-1));  // ↳ Anteile in Prozent für Premium und B
        int grade=u<premium?2:u<100-low?1:0;  // ↳ Premium, A oder B
        int fresh=Math.Clamp((inSeason?58+6*s+3*story:30+4*s+2*story)+(int)(Mix(roll,3)%25),1,100);  // ↳ Frische in Prozent wie beim Hof
        return new(who,item,new ShowScore(grade,fresh,inSeason,who.Bred&&EntrantBook.Nameable(item)));  // ↳ Benannte Sorte nur, wo der Hof auch eine haben kann
    }  // ↳ Ende von EntrantPiece
    // Sonderpreis eines Schautags, bis zum sechsten Jahr aus den Preisen seines Jahres, danach aus allen der Jahreszeit.
    public static ShowPrize? PrizeOf(uint seed,int day,int year,int season){  // ↳ Liest nur, verbraucht keinen Zufallszug
        var rows=EntrantBook.PrizesOf(season,year);  // ↳ Mindestens zwei Preise
        return rows.Count==0?null:rows[(int)(Mix(Mix(seed,PrizeChannel),day)%(uint)rows.Count)];  // ↳ Fester Wurf je Hof und Schautag
    }  // ↳ Ende von PrizeOf

    // Mitbewerber einer Klasse am Schautag day, mit Jahr und Jahreszeit dieses Tages wie bei der Jury.
    public IReadOnlyList<ShowPiece> ShowField(int day,string cls)=>ShowBook.Held(day,SeasonLength)?  // ↳ Nur an Schautagen
        EntrantField(S.Seed,day,Chronicle.YearOf(F,day),ShowBook.Season(day,SeasonLength),cls):[];  // ↳ Andere Tage haben kein Feld
    // Sonderpreis der Schau am Tag day, null an anderen Tagen.
    public ShowPrize? ShowPrizeOn(int day)=>ShowBook.Held(day,SeasonLength)?PrizeOf(S.Seed,day,Chronicle.YearOf(F,day),ShowBook.Season(day,SeasonLength)):null;  // ↳ Ein Preis je Schau
    // Platz eines eingereichten Stücks unter den Mitbewerbern seiner Klasse. Bei Gleichstand liegt der Hof vorn.
    public ShowPlace ShowPlaceOf(ShowEntry e){  // ↳ Rechnet nur, ändert nichts
        var field=ShowField(e.Day,e.Class);  // ↳ Mitbewerber der Klasse an diesem Schautag
        int own=ShowScoreOf(e).Total;  // ↳ Punkte des Hofs
        var ahead=field.Where(r=>r.Score.Total>own).OrderByDescending(r=>r.Score.Total).ToArray();  // ↳ Stücke vor dem Hof, bestes zuerst
        var behind=field.Where(r=>r.Score.Total<own).OrderByDescending(r=>r.Score.Total).FirstOrDefault();  // ↳ Bestes Stück hinter dem Hof
        return new(1+ahead.Length,field.Count+1,ahead.FirstOrDefault(),field.FirstOrDefault(r=>r.Score.Total==own),behind);  // ↳ Platz 1 bis Feldgröße
    }  // ↳ Ende von ShowPlaceOf
    // Vergabe des Sonderpreises am Schautag day. null, solange der Hof in der Preisklasse nichts eingereicht hat: Die Jury
    // vergibt den Preis, wenn das Stück des Hofs auf dem Tisch liegt.
    public PrizeResult? PrizeOutcome(int day){  // ↳ Rechnet nur, ändert nichts
        if(ShowPrizeOn(day) is not {} prize||ShowEntries.LastOrDefault(e=>e.Day==day&&e.Class==prize.Class) is not {} own)return null;  // ↳ Ohne Preis oder ohne eigenes Stück noch offen
        ShowPiece[] pieces=[new(null,own.Item,ShowScoreOf(own)),..ShowField(day,prize.Class)];  // ↳ Hof vorn, dann das Feld
        return new(prize,EntrantBook.Winner(prize.Rule,pieces));  // ↳ Gewinner oder keiner
    }  // ↳ Ende von PrizeOutcome
    // Name, Ware und Punkte eines fremden Stücks, etwa „Hedwig Lenz (Rote Bete, 84 Punkte)“.
    public static string EntrantBrief(ShowPiece p)=>$"{p.Who?.Name??"dein Hof"} ({Content.Goods[p.Item].Name}, {p.Score.Total} Punkte)";  // ↳ Ohne Beugung des Warennamens
    // Platz als Satz, etwa „Platz 2 von 4 hinter Hedwig Lenz (Rote Bete, 88 Punkte).“
    public static string PlaceText(ShowPlace p)=>p.Field<2?"":p.Place switch{  // ↳ Ohne Feld kein Satz, sonst je nach Platz ein anderer Bezug
        1=>p.Level!=null?$"Platz 1 von {p.Field}, punktgleich mit {EntrantBrief(p.Level)}.":$"Platz 1 von {p.Field} vor {EntrantBrief(p.Next!)}.",  // ↳ Vorn mit dem nächsten Stück
        2=>$"Platz 2 von {p.Field} hinter {EntrantBrief(p.Top!)}.",  // ↳ Hinter dem Klassenbesten
        _=>$"Platz {p.Place} von {p.Field}. Die Klasse gewinnt {EntrantBrief(p.Top!)}."};  // ↳ Weiter hinten mit dem Klassenbesten
    // Ergebnis des Sonderpreises als Satz für die Hofpost.
    public static string PrizeText(PrizeResult r)=>r.Winner switch{  // ↳ Hof, eine Person oder niemand
        null=>$"Den {r.Prize.Title} {r.Prize.Aim} vergibt die Jury diesmal nicht. {r.Prize.Need}",  // ↳ Kein Stück erfüllt die Bedingung
        {Farm:true}=>$"Den {r.Prize.Title} {r.Prize.Aim} gewinnst du.",  // ↳ Der Hof gewinnt
        {} w=>$"Den {r.Prize.Title} {r.Prize.Aim} gewinnt {w.Who!.Name} ({PrizeProof(r.Prize.Rule,w)})."};  // ↳ Eine Person aus dem Dorf gewinnt
    // Was beim Gewinn zählte: die Frische, die Güte oder die Punkte, mit und ohne Ware.
    public static string PrizeProof(string rule,ShowPiece w)=>Content.Goods[w.Item].Name+", "+PrizeValue(rule,w);  // ↳ Ware und entscheidender Wert für die Hofpost
    public static string PrizeValue(string rule,ShowPiece w)=>rule switch{  // ↳ Nur der entscheidende Wert für die Schauseite
        "frisch"=>$"Frische {w.Score.Fresh} %","guete"=>$"Güte {Content.Quality[w.Score.Grade]}",_=>$"{w.Score.Total} Punkte"};  // ↳ Wie in der Wertung des Hofs
    // Hofpost am Vorabend der Schau: Stifter, Ziel, Klasse, Bedingung und Anlass. Am Schautag steht der Preis im Fenster.
    string? PrizeNotice(){  // ↳ Liest nur, bucht nichts
        if((F.Day+1)%SeasonLength!=0||ShowPrizeOn(F.Day+1) is not {} p)return null;  // ↳ Nur am Vorabend einer Schau
        return $"Dorfschau · {p.Title} · Morgen vergibt die Jury ihn {p.Aim} in der Klasse {ShowBook.Class(p.Class)!.Name}. {p.Need} {p.Reason}";  // ↳ Führt wie die Ankündigung zur Dorfschau
    }  // ↳ Ende von PrizeNotice
}  // ↳ Ende von Valley
