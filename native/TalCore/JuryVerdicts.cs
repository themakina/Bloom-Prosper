using Bloom;  // ↳ Gemeinsame Typen des Kerns
namespace Tal;  // ↳ Namensraum der Talsimulation

// BP-094.20 · Urteile der Jury bei der Dorfschau. Zu jeder Wertung spricht die Jury zwei Sätze aus Jury.psv: einen Befund
// über das eingereichte Stück und ein Urteil, das die Medaille würdigt oder nennt, wo die meisten Punkte fehlten. Die Wahl
// folgt fest aus Startwert, Schautag und Klasse. Sie verbraucht keinen Zufallszug, bucht nichts und ändert weder Punkte,
// Medaille, Schausiegel noch Hofchronik. Ein Satz zur Ware kommt häufiger als einer zur Klasse, einer zur Klasse häufiger
// als ein allgemeiner. Die Dorfschau kennt keine Mitbewerber, darum vergleicht kein Satz mit anderen Höfen.

public enum JuryPart{Befund,Urteil}  // ↳ Befund über das Stück, Urteil über die Wertung

// Eine Zeile aus Jury.psv. Goods nennt Warenschlüssel, Classes Schauklassen, beide leer heißt jede Klasse. Conditions nennt
// beim Befund Zustände des Stücks, beim Urteil Wertungen mit oder ohne Hebel. Beim Befund heißt leer jeder Zustand.
public sealed record JuryLine(JuryPart Part,string[] Goods,string[] Classes,string[] Conditions,string Text)  // ↳ Satz der Jury mit seinen Bedingungen
{  // ↳ Beginn von JuryLine
    // Wie genau die Zeile zum Stück passt: 2 für die genannte Ware, 1 für ihre Klasse, 0 für jede Klasse, -1 gar nicht.
    public int Fit(string item,string cls)=>Goods.Contains(item)?2:Classes.Contains(cls)?1:Goods.Length==0&&Classes.Length==0?0:-1;  // ↳ Ware vor Klasse vor allgemein
}  // ↳ Ende von JuryLine

// Was die Jury an einem Stück abliest: Zustand, Wertung, der Teil mit den meisten fehlenden Punkten, die Punkte bis zur
// nächsten Medaille und deren Name. Unter Gold gibt es immer einen Hebel, bei Gold und voller Punktzahl keinen.
public readonly record struct JuryView(string State,string Medal,string Lever,int Missing,string Next);  // ↳ Ansicht einer Wertung

public static class JuryBook  // ↳ Liest und prüft die Sätze der Jury
{  // ↳ Beginn von JuryBook
    // Satzlänge, Grenze für ein altes und für ein prächtiges Stück in Prozent Frische, Gewichte für Ware, Klasse und Bedingung.
    public const int Shortest=18,Longest=72,Stale=50,Splendid=85,Precise=4,Classed=2,Specific=2,Exact=3;  // ↳ Feste Grenzen und Gewichte
    public static readonly string[] States=["pracht","gut","einfach","alt"];  // ↳ Zustände des Stücks im Befund
    public static readonly string[] Medals=["teilnahme","bronze","silber","gold","hundert"];  // ↳ Wertungen im Urteil, hundert ist Gold mit voller Punktzahl
    public static readonly string[] Levers=["guete","frische","saison"];  // ↳ Teile der Wertung, die das Urteil als Hebel nennt
    public static readonly IReadOnlyList<JuryLine> All=Read();  // ↳ Wird einmal beim ersten Zugriff gelesen und geprüft

    // Zustand des Stücks: alt unter der Hälfte der Frische, einfach in Güte B, prächtig in Premium ab 85 % Frische.
    public static string State(ShowScore s)=>s.Fresh<Stale?"alt":s.Grade==0?"einfach":s.Grade==2&&s.Fresh>=Splendid?"pracht":"gut";  // ↳ Frische geht der Güte vor
    // Wertung als Schlüssel. Hundert Punkte haben eigene Sätze und zählen nicht als gewöhnliches Gold.
    public static string Medal(ShowScore s)=>s.Total>=100?"hundert":Medals[s.Medal];  // ↳ Teilnahme bis Gold oder volle Punktzahl
    // Der Teil der Wertung mit den meisten fehlenden Punkten, nur unter Gold. Saisonware zählt nur bei Waren mit einer
    // Saison. Bei Gleichstand gilt die Reihenfolge Güte, Frische, Saison. Die benannte Sorte bringt höchstens fünf Punkte
    // und kann unter Gold nie allein vorn liegen, darum ist sie kein Hebel.
    public static string Lever(ShowScore s,bool seasonal){  // ↳ Hebel des Urteils
        if(s.Medal==3)return "";  // ↳ Gold braucht keinen Hebel
        int quality=ShowScore.GradePoints[^1]-s.Quality,fresh=ShowScore.FreshLimit-s.Freshness;  // ↳ Fehlende Punkte bei Güte und Frische
        int season=!s.Season&&seasonal?ShowScore.SeasonBonus:0;  // ↳ Fehlende Saisonpunkte nur bei Waren mit Saison
        return quality>=fresh&&quality>=season?"guete":fresh>=season?"frische":"saison";  // ↳ Meiste fehlende Punkte, bei Gleichstand der frühere Teil
    }  // ↳ Ende von Lever
    // Alles, was die Jury für die Wahl der Sätze braucht.
    public static JuryView View(ShowScore s,bool seasonal){  // ↳ Ansicht einer Wertung
        int next=s.Medal switch{0=>ShowScore.Bronze,1=>ShowScore.Silver,2=>ShowScore.Gold,_=>0};  // ↳ Schwelle der nächsten Medaille
        return new(State(s),Medal(s),Lever(s,seasonal),next==0?0:next-s.Total,s.Medal<3?ShowBook.Medals[s.Medal+1]:"");  // ↳ Zustand, Wertung, Hebel, Abstand und nächste Medaille
    }  // ↳ Ende von View

    // Gewicht der Bedingung einer Zeile für eine Wertung, 0 wenn sie nicht passt. Beim Befund zählt ein genannter Zustand
    // doppelt. Beim Urteil zählt Wertung mit Hebel dreifach, Wertung oder Hebel allein doppelt.
    public static int Condition(JuryLine row,JuryView view){  // ↳ Passt die Bedingung zur Wertung?
        if(row.Part==JuryPart.Befund)return row.Conditions.Length==0?1:row.Conditions.Contains(view.State)?Specific:0;  // ↳ Jeder Zustand oder der genannte
        int best=0;  // ↳ Stärkste passende Angabe der Zeile
        foreach(string token in row.Conditions){  // ↳ Jede Angabe der Zeile
            var part=token.Split(':');  // ↳ Wertung und Hebel
            string lever=part.Length>1?part[1]:"";  // ↳ Hebel, leer für jede Ursache
            bool medal=part[0]==view.Medal||part[0]=="*"&&view.Medal is "teilnahme" or "bronze" or "silber";  // ↳ Stern heißt jede Wertung unter Gold
            if(!medal||lever!=""&&lever!=view.Lever)continue;  // ↳ Wertung oder Hebel passt nicht
            best=Math.Max(best,part[0]!="*"&&lever!=""?Exact:Specific);  // ↳ Wertung mit Hebel ist am genauesten
        }  // ↳ Ende der Angaben
        return best;  // ↳ 0, wenn keine Angabe passt
    }  // ↳ Ende von Condition

    // Sätze, die für Teil, Ware, Klasse und Wertung in Frage kommen, mit Gewicht und in der Reihenfolge der Tabelle.
    // Anders als bei den Anfragen verdrängt keine Stufe die andere, jede passende Zeile bleibt wählbar.
    public static IReadOnlyList<(JuryLine Row,int Weight)> Candidates(JuryPart part,string item,string cls,JuryView view){  // ↳ Auswahl ohne Zufall
        List<(JuryLine,int)> list=[];  // ↳ Passende Sätze mit Gewicht
        foreach(var row in All){  // ↳ Jede Zeile der Tabelle
            if(row.Part!=part)continue;  // ↳ Nur Befund oder nur Urteil
            int fit=row.Fit(item,cls),condition=Condition(row,view);  // ↳ Wie genau Ware und Bedingung passen
            if(fit<0||condition==0)continue;  // ↳ Zeile passt nicht
            list.Add((row,(fit==2?Precise:fit==1?Classed:1)*condition));  // ↳ Ware vierfach, Klasse doppelt, dazu das Gewicht der Bedingung
        }  // ↳ Ende der Zeilen
        return list;  // ↳ Leer, wenn nichts passt
    }  // ↳ Ende von Candidates

    // Wählt einen Satz nach Gewicht. Der Wurf kommt von außen, damit dieselbe Wertung immer dieselben Sätze zeigt.
    public static JuryLine? Pick(JuryPart part,string item,string cls,JuryView view,uint roll){  // ↳ Liefert null ohne passende Zeile
        var list=Candidates(part,item,cls,view);  // ↳ Passende Sätze mit Gewicht
        int total=list.Sum(c=>c.Weight);  // ↳ Summe der Gewichte
        if(total==0)return null;  // ↳ Kein Satz passt
        int at=(int)(roll%(uint)total);  // ↳ Stelle in der Gewichtsfolge
        foreach(var (row,weight) in list){  // ↳ Zeilen in Tabellenreihenfolge
            if(at<weight)return row;  // ↳ Die Stelle liegt in dieser Zeile
            at-=weight;  // ↳ Weiter zur nächsten Zeile
        }  // ↳ Ende der Zeilen
        return null;  // ↳ Wird nie erreicht, weil die Stelle unter der Summe liegt
    }  // ↳ Ende von Pick

    // Setzt Name und Abstand der nächsten Medaille ein. Ein Punkt steht in der Einzahl.
    public static string Fill(string text,JuryView view)=>text.Replace("{naechste}",view.Next)  // ↳ Name der nächsten Medaille
        .Replace("{punkte}",view.Missing==1?"1 Punkt":$"{view.Missing} Punkte");  // ↳ Fehlende Punkte mit passender Zahlform

    static IReadOnlyList<JuryLine> Read(){  // ↳ Liest Jury.psv aus der eingebetteten Ressource
        using var stream=typeof(JuryBook).Assembly.GetManifestResourceStream("Jury.psv")!;  // ↳ Die Tabelle ist Teil der Bibliothek
        using var file=new StreamReader(stream);  // ↳ Zeilenweise lesen
        List<JuryLine> all=[];  // ↳ Gelesene Sätze
        HashSet<string> texts=[];  // ↳ Jeder Satz steht nur einmal in der Tabelle
        static InvalidDataException Bad(string why,string line)=>new("Jury · "+why+" · "+line);  // ↳ Fehler mit der betroffenen Zeile
        while(file.ReadLine() is {} raw){  // ↳ Bis zum Ende der Datei
            string line=raw.Trim();  // ↳ Ränder ohne Bedeutung
            if(line.Length==0||line[0]=='#')continue;  // ↳ Leerzeilen und Kommentare überspringen
            var a=line.Split('|');  // ↳ Teil, Waren oder Klassen, Bedingung, Satz
            if(a.Length!=4||a.Any(string.IsNullOrWhiteSpace))throw Bad("Zeile unvollständig",line);  // ↳ Vier gefüllte Felder
            var part=a[0] switch{"befund"=>JuryPart.Befund,"urteil"=>JuryPart.Urteil,_=>throw Bad("Teil ist befund oder urteil",line)};  // ↳ Art des Satzes
            var tokens=a[1].Split(' ',StringSplitOptions.RemoveEmptyEntries);  // ↳ Waren, Klassen oder Stern
            if(tokens.Distinct().Count()!=tokens.Length||tokens.Contains("*")&&tokens.Length>1)throw Bad("Waren doppelt oder * mit weiteren",line);  // ↳ Stern steht allein
            string[] goods=tokens.Where(t=>ShowBook.ClassOf(t)!=null).ToArray(),classes=tokens.Where(t=>ShowBook.Class(t)!=null).ToArray();  // ↳ Waren der Schau und Schauklassen
            if(tokens[0]!="*"&&goods.Length+classes.Length!=tokens.Length)throw Bad("Ware gehört zu keiner Schauklasse oder Klasse unbekannt",line);  // ↳ Nur Waren, die eingereicht werden können
            string[] conditions=a[2]=="*"?[]:a[2].Split(' ',StringSplitOptions.RemoveEmptyEntries);  // ↳ Stern heißt jede Bedingung
            if(conditions.Distinct().Count()!=conditions.Length)throw Bad("Bedingung doppelt",line);  // ↳ Jede Angabe einmal
            if(part==JuryPart.Befund&&!conditions.All(States.Contains))throw Bad("Zustand ist pracht, gut, einfach oder alt",line);  // ↳ Bekannte Zustände
            if(part==JuryPart.Urteil&&(conditions.Length==0||!conditions.All(Valid)))throw Bad("Wertung wie gold, silber:frische oder *:guete",line);  // ↳ Bekannte Wertungen und Hebel
            string text=a[3];  // ↳ Satz der Jury
            bool gaps=text.Contains("{naechste}")||text.Contains("{punkte}");  // ↳ Platzhalter für die nächste Medaille
            if(gaps&&(part!=JuryPart.Urteil||conditions.Any(c=>c.Split(':')[0] is "gold" or "hundert")))throw Bad("Platzhalter nur im Urteil unter Gold",line);  // ↳ Über Gold gibt es keine nächste Medaille
            string plain=text.Replace("{naechste}","Silber").Replace("{punkte}","12 Punkte");  // ↳ Satz mit typischen Werten für die Längenprüfung
            if(plain.Length is <Shortest or >Longest||!char.IsUpper(plain[0])||plain[^1] is not ('.' or '!')||plain.Contains("  ")||  // ↳ Länge, Großbuchstabe und Satzende
                plain.Contains('·')||plain.Contains('„')||plain.Contains('“')||plain.Contains('{')||plain.Contains('}')||plain.Any(char.IsControl))  // ↳ Keine Trenner, Anführungszeichen, fremden Platzhalter oder Steuerzeichen
                throw Bad("Satz zu lang, zu kurz oder unvollständig",line);  // ↳ Meldet die Zeile
            if(!texts.Add(text))throw Bad("Satz doppelt",line);  // ↳ Gleicher Wortlaut nur einmal
            all.Add(new(part,goods,classes,conditions,text));  // ↳ Satz übernehmen
        }  // ↳ Ende der Datei
        return all;  // ↳ Alle Sätze in Tabellenreihenfolge
        static bool Valid(string token){  // ↳ Wertung, Wertung mit Hebel oder Stern mit Hebel
            var p=token.Split(':');  // ↳ Wertung und Hebel
            if(p.Length>2||!(p[0]=="*"||Medals.Contains(p[0])))return false;  // ↳ Bekannte Wertung oder Stern
            if(p.Length==1)return p[0]!="*";  // ↳ Stern braucht einen Hebel
            return Levers.Contains(p[1])&&p[0] is not ("gold" or "hundert");  // ↳ Gold und volle Punktzahl haben keinen Hebel
        }  // ↳ Ende von Valid
    }  // ↳ Ende von Read
}  // ↳ Ende von JuryBook

public sealed partial class Valley  // ↳ Urteil der Jury am Hof
{  // ↳ Beginn des Valley-Teils
    const int JuryChannel=0x4A555259;  // ↳ Eigener Kanal des Wurfs, damit die Jury keine andere Folge berührt
    // Urteil der Jury zu einer Wertung: Befund und Urteil in einem Absatz. Fest je Hof, Schautag und Klasse, auch nach
    // dem Laden. Leer nur für eine Wertung, deren Ware oder Klasse das Spiel nicht kennt.
    public string JuryVerdict(ShowEntry e){  // ↳ Zwei Sätze zur Wertung
        int cls=-1;  // ↳ Stelle der Klasse in der Dorfschau
        for(int i=0;i<ShowBook.Classes.Count;i++)if(ShowBook.Classes[i].Key==e.Class)cls=i;  // ↳ Klasse suchen
        if(cls<0||!Content.Goods.TryGetValue(e.Item,out var good))return "";  // ↳ Unbekannte Wertung bleibt ohne Urteil
        var view=JuryBook.View(ShowScoreOf(e),good.Season.Length>0);  // ↳ Zustand, Wertung und Hebel
        uint roll=Mix(Mix(Mix(S.Seed,JuryChannel),e.Day),cls);  // ↳ Fester Wurf je Hof, Schautag und Klasse
        var finding=JuryBook.Pick(JuryPart.Befund,e.Item,e.Class,view,Mix(roll,1));  // ↳ Befund über das Stück
        var verdict=JuryBook.Pick(JuryPart.Urteil,e.Item,e.Class,view,Mix(roll,2));  // ↳ Urteil über die Wertung
        return finding==null||verdict==null?"":finding.Text+" "+JuryBook.Fill(verdict.Text,view);  // ↳ Beide Sätze in einem Absatz
    }  // ↳ Ende von JuryVerdict
}  // ↳ Ende des Valley-Teils
