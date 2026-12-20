using System.Linq;  // ↳ Zählt Medaillen, Stammkunden und verkaufte Waren.
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Meisterbrief des Tals (BP-094.15). Sechs Bedingungen geben je 0 bis 2 Punkte.
// Die Frist richtet sich nach der Regel des Hofs, benannt nach den geplanten Spielprofilen (BP-007.03).
public enum MasterRule { Gemuetlich, Ausgewogen, Experte }  // ↳ Ohne Frist, Prüfung ab Jahr 3 jedes Jahr oder eine einzige Prüfung am Ende von Jahr 3.

public sealed record MasterPart(string Key,string Name,int Points,string Now,string Next);  // ↳ Eine Bedingung mit Punkten, aktuellem Stand und dem nächsten Schritt.

public sealed record MasterStanding(MasterPart[] Parts,int Year)  // ↳ Stand aller Bedingungen für ein Hofjahr.
{  // ↳ Beginn von MasterStanding
    public int Points=>Parts.Sum(p=>p.Points);  // ↳ Summe der Punkte aller sechs Bedingungen.
    public bool Passed=>Points>=MasterBook.Pass;  // ↳ Bestanden ab der festen Schwelle.
}  // ↳ Ende von MasterStanding

public static class MasterBook  // ↳ Feste Schwellen und Texte des Meisterbriefs.
{  // ↳ Beginn von MasterBook
    public const int Pass=8,Max=12,ExamYear=3;  // ↳ Bestanden ab 8 von 12 Punkten, erste Prüfung am Ende des dritten Jahres (Schwelle vorläufig bis zur Messung).
    public const int RankOne=60,RankTwo=110,PleaOne=18,PleaTwo=27,KindsOne=8,KindsTwo=16,PatronsNeeded=2;  // ↳ Angesehener Betrieb und Musterhof, Anliegen, verschiedene Waren, Haushalte.
    public const decimal ResultTwo=400m;  // ↳ Jahresergebnis für zwei Punkte in Euro, vorläufig bis zur Messung.
    public static readonly string[] RuleNames=["Gemütlich","Ausgewogen","Experte"];  // ↳ Namen der drei Stufen in der Reihenfolge von MasterRule.
    public static readonly string[] RuleTexts=[  // ↳ Erklärung je Stufe für die Übersicht der Talgeschichte.
        "Ohne Frist. Der Dorfrat stellt den Brief aus, sobald alles erfüllt ist.",  // ↳ Gemütlich
        "Prüfung am Ende des dritten Jahres, danach am Ende jedes weiteren Jahres.",  // ↳ Ausgewogen
        "Eine einzige Prüfung am Ende des dritten Jahres."];  // ↳ Experte
    internal static int Grade(decimal value,decimal one,decimal two)=>value>=two?2:value>=one?1:0;  // ↳ Zwei Punkte ab der hohen, einen ab der niedrigen Schwelle.
    internal static string Missing(decimal value,decimal one,decimal two,string unit)=>  // ↳ Abstand zur nächsten Stufe als kurzer Text.
        value>=two?"erfüllt":$"noch {(value>=one?two-value:one-value):0.##} {unit}";  // ↳ Nach zwei Punkten bleibt nichts offen.
}  // ↳ Ende von MasterBook

public sealed partial class Valley  // ↳ Meisterbrief im Hof.
{  // ↳ Beginn von Valley
    // year: geschlossenes Hofjahr für die Prüfung, ohne Angabe das laufende Jahr für die Übersicht.
    public MasterStanding MasterStanding(int? year=null){  // ↳ Wertet die sechs Bedingungen aus, ohne den Spielstand zu ändern.
        var c=S.Chronicle;  // ↳ Hofchronik mit Ehrungen, Anliegen, Schau und Kundschaft.
        int which=year??F.Year;  // ↳ Hofjahr, für das Ergebnis und Vielfalt gelten.
        var page=year is int y?c?.Years.Find(p=>p.Year==y)??Chronicle.Page(F,y):RunningYear();  // ↳ Abgeschlossenes Jahr aus dem Hofbuch oder das laufende Jahr.
        int points=Standing().Points;  // ↳ Ansehen aus allen Ehrungen, wie es die Hofchronik zeigt.
        int pleas=StoryCatalogue.Fulfilled(c);  // ↳ Erfüllte Anliegen der Talgeschichte.
        int medal=ShowBook.Count(c,3)>0?2:ShowBook.Count(c,1)>0?1:0;  // ↳ Gold gibt zwei Punkte, jede andere Medaille einen.
        int regular=c?.Patrons.Values.Count(p=>p.Tier(F.Day)>=2)??0,loyal=c?.Patrons.Values.Count(p=>p.Tier(F.Day)>=3)??0;  // ↳ Haushalte als Stammkunde und als treuer Stammkunde.
        int kinds=F.Reports.Where(r=>Chronicle.YearOf(F,r.Day)==which)  // ↳ Tagesberichte des Hofjahrs, die rollende Liste reicht für ein ganzes Jahr.
            .SelectMany(r=>r.Log.Sales.Where(e=>e.Value>0).Select(e=>e.Key)).Distinct().Count();  // ↳ Verschiedene Waren mit mindestens einem Verkauf.
        decimal result=page?.Result??0;  // ↳ Einnahmen minus Ausgaben des Jahres.
        int patrons=loyal>=MasterBook.PatronsNeeded?2:regular>=MasterBook.PatronsNeeded?1:0;  // ↳ Zwei treue Haushalte geben zwei Punkte, zwei Stammkunden einen.
        MasterPart[] parts=[  // ↳ Feste Reihenfolge für Übersicht, Briefe und Proben.
            new("ansehen","Ansehen",MasterBook.Grade(points,MasterBook.RankOne,MasterBook.RankTwo),$"{points} Ansehen",  // ↳ Rang Angesehener Betrieb oder Musterhof.
                MasterBook.Missing(points,MasterBook.RankOne,MasterBook.RankTwo,"Ansehen")),  // ↳ Abstand zum nächsten Rang dieser Bedingung.
            new("anliegen","Nachbarschaft",MasterBook.Grade(pleas,MasterBook.PleaOne,MasterBook.PleaTwo),$"{pleas} Anliegen erfüllt",  // ↳ Anliegen aus der Talgeschichte.
                MasterBook.Missing(pleas,MasterBook.PleaOne,MasterBook.PleaTwo,"Anliegen")),  // ↳ Abstand in erfüllten Anliegen.
            new("schau","Dorfschau",medal,medal switch{2=>"Goldmedaille",1=>"Medaille",_=>"keine Medaille"},  // ↳ Beste Medaille an der Dorfschau.
                medal switch{2=>"erfüllt",1=>"eine Goldmedaille",_=>"eine Medaille"}),  // ↳ Nächster Schritt an der Schau.
            new("ergebnis","Jahresergebnis",result>0?(result>=MasterBook.ResultTwo?2:1):0,$"{result:0.00} €",  // ↳ Positives Jahr gibt einen Punkt, ein starkes zwei.
                result>=MasterBook.ResultTwo?"erfüllt":result>0?$"noch {MasterBook.ResultTwo-result:0.00} €":"ein positives Jahr"),  // ↳ Abstand in Euro.
            new("kundschaft","Kundschaft",patrons,$"{regular} Stammkunden, {loyal} treu",  // ↳ Haushalte nach ihrer Treue.
                patrons switch{2=>"erfüllt",1=>$"{MasterBook.PatronsNeeded} treue Stammkunden",_=>$"{MasterBook.PatronsNeeded} Stammkunden"}),  // ↳ Nächste Stufe der Kundschaft.
            new("vielfalt","Vielfalt",MasterBook.Grade(kinds,MasterBook.KindsOne,MasterBook.KindsTwo),$"{kinds} Waren verkauft",  // ↳ Verschiedene verkaufte Waren im Jahr.
                MasterBook.Missing(kinds,MasterBook.KindsOne,MasterBook.KindsTwo,"Waren"))];  // ↳ Abstand in verschiedenen Waren.
        return new(parts,which);  // ↳ Stand für Übersicht oder Prüfung.
    }  // ↳ Ende von MasterStanding
}  // ↳ Ende von Valley
