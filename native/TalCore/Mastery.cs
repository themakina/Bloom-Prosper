using System.Text.Json.Serialization;  // ↳ Blendet leere Felder beim Speichern aus.
using Bloom;  // ↳ Nutzt Euro und Ergebnisse des Kerns.
using static Bloom.Result;  // ↳ Kurze Rückmeldungen mit Yes und No.
namespace Tal;  // ↳ Ordnet den Meisterbrief dem Tal zu.

// BP-094.15 · Meisterbrief des Tals: das Ziel nach den ersten drei Jahren der Talgeschichte. Sechs Bedingungen geben je 0
// bis 2 Punkte, ab 7 von 12 Punkten stellt der Dorfrat den Brief aus. Ein Jahr der Geschichte sind vier Kapitel, nach
// Kapitel 12 vier Jahreszeiten, auch während das vierte Jahr erzählt wird (BP-094.17). Am Ende des ersten und zweiten
// Jahres schreibt der Dorfrat ein Zwischenzeugnis. Die Frist folgt der Regel
// des Hofs, benannt nach den geplanten Spielprofilen (BP-007.03): Gemütlich ohne Frist, Ausgewogen mit Prüfung nach dem
// dritten Jahr und danach jedes Jahr, Experte mit einer einzigen Prüfung. Die Wahl gilt bis zur ersten Prüfung. Die
// Belohnung ist Ehre: Brief, Eintrag in der Hofchronik und Titel. Kein Geld, keine Ware, kein zusätzliches Ansehen.

public enum MasterRule { Gemuetlich, Ausgewogen, Experte }  // ↳ Frist nach Spielmodus, im Spielstand als Zahl 0 bis 2.

// Ein Brief des Dorfrats zum Ende eines Jahres der Talgeschichte: Tag, Jahr und Punkte je Bedingung in fester Folge.
public sealed record MasterTrial(int Day,int Year,int[] Parts)  // ↳ Zwischenzeugnis, Prüfung oder Jahresstand.
{  // ↳ Beginn von MasterTrial
    public int Points=>Parts.Sum();  // ↳ Summe der Punkte, wird nicht gespeichert.
}  // ↳ Ende von MasterTrial

// Spielstand des Meisterbriefs am StoryBook. Er fehlt, solange die Vorgabe gilt und der Dorfrat noch nicht geschrieben hat.
public sealed class MasterRecord  // ↳ Feld Master der Talgeschichte.
{  // ↳ Beginn von MasterRecord
    public MasterRule Rule=MasterRule.Ausgewogen;  // ↳ Gewählte Frist.
    public List<MasterTrial> Trials=[];  // ↳ Briefe zum Jahresende in zeitlicher Folge.
    public int Passed;  // ↳ Tag, an dem der Brief verdient war, sonst 0.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public int[]? Parts;  // ↳ Punkte je Bedingung an diesem Tag, sonst nicht gespeichert.
}  // ↳ Ende von MasterRecord

// Eine Bedingung mit Punkten, heutigem Stand und dem nächsten Schritt.
public sealed record MasterPart(string Key,string Name,int Points,string Now,string Next);  // ↳ Zeile der Übersicht und Grundlage der Briefe.

// Stand aller sechs Bedingungen an einem Tag.
public sealed record MasterStanding(MasterPart[] Parts)  // ↳ Ergebnis der Auswertung, ändert den Hof nicht.
{  // ↳ Beginn von MasterStanding
    public int Points=>Parts.Sum(p=>p.Points);  // ↳ Summe aller Punkte.
    public bool Passed=>Points>=MasterBook.Pass;  // ↳ Verdient ab der festen Schwelle.
    public MasterPart Weakest=>Parts.OrderBy(p=>p.Points).First();  // ↳ Die Bedingung mit den wenigsten Punkten, bei Gleichstand die erste.
    internal int[] Marks=>[..Parts.Select(p=>p.Points)];  // ↳ Punkte je Bedingung für den Spielstand.
}  // ↳ Ende von MasterStanding

public static class MasterBook  // ↳ Feste Schwellen, Namen und Prüfregeln des Meisterbriefs.
{  // ↳ Beginn von MasterBook
    public const int Pass=7,Max=12,PerYear=4;  // ↳ Verdient ab 7 von 12 Punkten, vier Kapitel oder Jahreszeiten je Jahr.
    // Schwellen nach der Messung mit drei Spielweisen über drei Jahre, je ohne und mit Dorfschau (Tal.Tests
    // --meisterbrief-messung 6 185): In der ersten Prüfung kommt ein Hof mit Ausbau auf 6 Punkte, mit Dorfschau auf 8 bis
    // 10 und besteht. Ein Hof ohne Ausbau kommt auf 4, mit Dorfschau auf 6, ein nachlässiger auf 2 oder 3 Punkte.
    public const int RankOne=60,RankTwo=110;  // ↳ Ränge Angesehener Betrieb und Musterhof.
    public const int PleaOne=18,PleaTwo=27;  // ↳ Die Hälfte und drei Viertel der 36 Anliegen der ersten drei Jahre, spätere Prüfungen zählen das vierte Jahr mit.
    public const decimal ResultOne=2000m,ResultTwo=4000m;  // ↳ Jahresergebnis der letzten vier Jahreszeiten in Euro.
    public const int BuildOne=4,BuildTwo=6;  // ↳ Verschiedene Anlagen auf dem eigenen Hof.
    public const int KindsOne=8,KindsTwo=12;  // ↳ Verschiedene verkaufte Waren in den letzten vier Jahreszeiten.
    public static int ExamYear=>StoryCatalogue.FirstArc/PerYear;  // ↳ Drei Jahre bei zwölf Kapiteln, auch mit dem vierten Jahr der Talgeschichte (BP-094.17).
    public static readonly string[] Keys=["ansehen","anliegen","schau","ergebnis","ausbau","vielfalt"];  // ↳ Bedingungen in fester Folge.
    public static readonly string[] Names=["Ansehen","Nachbarschaft","Dorfschau","Jahresergebnis","Hofausbau","Vielfalt"];  // ↳ Namen im Spiel in derselben Folge.
    public static readonly string[] RuleNames=["Gemütlich","Ausgewogen","Experte"];  // ↳ Namen der drei Stufen in der Folge von MasterRule.
    public static readonly string[] RuleTexts=[  // ↳ Erklärung je Stufe für Fenster und Rückmeldung.
        $"Ohne Frist. Der Dorfrat stellt den Brief aus, sobald {Pass} Punkte erreicht sind.",  // ↳ Gemütlich
        "Prüfung nach dem dritten Jahr der Talgeschichte, danach jedes Jahr wieder.",  // ↳ Ausgewogen
        "Eine einzige Prüfung nach dem dritten Jahr der Talgeschichte."];  // ↳ Experte
    internal static int Grade(decimal value,decimal one,decimal two)=>value>=two?2:value>=one?1:0;  // ↳ Zwei Punkte ab der hohen, einen ab der niedrigen Schwelle.
    // Punkte und Texte der sechs Bedingungen aus den Kennzahlen eines Tages. Hof, Fenster, Briefe und Proben nutzen
    // dieselbe Rechnung, die Proben auch mit erdachten Grenzwerten.
    public static MasterStanding Rate(int fame,int pleas,int medal,decimal result,int built,int kinds){  // ↳ Ansehen, Anliegen, Medaille 0 bis 2, Euro, Anlagen, Waren.
        static string Count(decimal n,string one,string many)=>n==1?$"1 {one}":$"{n:0} {many}";  // ↳ Einzahl nur bei genau eins.
        static string Step(decimal value,decimal one,decimal two,Func<decimal,string> rest)=>value>=two?"erfüllt":rest(value>=one?two-value:one-value);  // ↳ Abstand zur nächsten Stufe.
        static string Rank(int need)=>HonourBook.Ranks.First(r=>r.Points==need).Title;  // ↳ Name des Rangs an der Schwelle.
        return new([  // ↳ Feste Folge wie Keys.
            new("ansehen","Ansehen",Grade(fame,RankOne,RankTwo),$"{fame} Ansehen",  // ↳ Rang Angesehener Betrieb oder Musterhof.
                Step(fame,RankOne,RankTwo,n=>$"noch {n:0} bis {Rank(fame>=RankOne?RankTwo:RankOne)}")),  // ↳ Abstand zum nächsten Rang.
            new("anliegen","Nachbarschaft",Grade(pleas,PleaOne,PleaTwo),$"{Count(pleas,"Anliegen","Anliegen")} erfüllt",  // ↳ Anliegen aus der Talgeschichte.
                Step(pleas,PleaOne,PleaTwo,n=>"noch "+Count(n,"Anliegen","Anliegen"))),  // ↳ Abstand in erfüllten Anliegen.
            new("schau","Dorfschau",Math.Clamp(medal,0,2),medal>=2?"Goldmedaille":medal==1?"Medaille":"keine Medaille",  // ↳ Beste Medaille an der Dorfschau.
                medal>=2?"erfüllt":medal==1?"noch eine Goldmedaille":"noch eine Medaille"),  // ↳ Nächster Schritt an der Schau.
            new("ergebnis","Jahresergebnis",Grade(result,ResultOne,ResultTwo),$"{Euro.Show(result)} in vier Jahreszeiten",  // ↳ Ergebnis des letzten Jahres.
                Step(result,ResultOne,ResultTwo,n=>"noch "+Euro.Show(n))),  // ↳ Abstand in Euro.
            new("ausbau","Hofausbau",Grade(built,BuildOne,BuildTwo),Count(built,"Anlage","verschiedene Anlagen"),  // ↳ Hofstand, Stall, Küche und weitere Anlagen.
                Step(built,BuildOne,BuildTwo,n=>"noch "+Count(n,"Anlage","Anlagen"))),  // ↳ Abstand in Anlagen.
            new("vielfalt","Vielfalt",Grade(kinds,KindsOne,KindsTwo),Count(kinds,"Ware","Waren")+" verkauft",  // ↳ Verschiedene verkaufte Waren im letzten Jahr.
                Step(kinds,KindsOne,KindsTwo,n=>"noch "+Count(n,"Ware","Waren")))]);  // ↳ Abstand in verschiedenen Waren.
    }  // ↳ Ende von Rate
    // Punkte je Bedingung in einer Zeile, etwa für die Hofchronik.
    public static string Summary(int[] parts)=>string.Join(", ",parts.Select((p,i)=>$"{Names[i]} {p}"));  // ↳ „Ansehen 1, Nachbarschaft 2, …“
    // Abgeschlossene Jahre der Talgeschichte: je vier erzählte Kapitel, nach Kapitel 12 je vier Jahreszeiten, auch
    // während das vierte Jahr der Talgeschichte erzählt wird (BP-094.17).
    internal static int Years(StoryBook b,Farm f){  // ↳ Zählt nur, was Kapitel und Kalender belegen.
        int told=b.Pages.Count,all=StoryCatalogue.FirstArc;  // ↳ Erzählte Kapitel und die Kapitel der ersten drei Jahre.
        if(told<all)return told/PerYear;  // ↳ Vor dem Ende der ersten drei Jahre zählen die Kapitel.
        int since=StoryCatalogue.SeasonIndex(f)-(b.Pages[all-1].Season+1);  // ↳ Jahreszeiten nach der von Kapitel 12, die Kapitel des vierten Jahres ändern nichts.
        return ExamYear+Math.Max(0,since/PerYear);  // ↳ Danach zählt jedes volle Jahr.
    }  // ↳ Ende von Years
    // Jahreszeit seit Spielbeginn, in der ein Jahr nach Kapitel 12 endet.
    internal static int YearEnd(StoryBook b,int year)=>b.Pages[StoryCatalogue.FirstArc-1].Season+1+PerYear*(year-ExamYear);  // ↳ Gilt für Jahre nach dem dritten, gezählt ab Kapitel 12.
    static bool Marks(int[]? parts)=>parts is {Length:6}&&parts.All(p=>p is >=0 and <=2);  // ↳ Sechs Bedingungen mit je 0 bis 2 Punkten.

    // Jede Regel folgt aus der Art, wie die Einträge entstehen: höchstens ein Brief je Jahr, das Jahr ist belegt, nach dem
    // verdienten Brief kommt nichts mehr, eine bestandene Prüfung ist der verdiente Brief. Punkte vergangener Tage lassen
    // sich nicht nachrechnen und werden nur auf ihren Bereich geprüft. Der Brief bringt weder Geld noch Ware.
    internal static bool Valid(MasterRecord m,StoryBook b,Farm f,int since){  // ↳ Prüft das Feld Master beim Laden und Speichern.
        if(!Enum.IsDefined(m.Rule)||m.Trials==null)return false;  // ↳ Bekannte Frist und eine Liste.
        int years=Years(b,f),first=b.Pages.Count>0?b.Pages[0].Opened:b.Opened,last=0,lastDay=0;  // ↳ Belegte Jahre, Beginn von Kapitel 1, Vorgänger.
        for(int i=0;i<m.Trials.Count;i++){  // ↳ Briefe in zeitlicher Folge.
            var t=m.Trials[i];  // ↳ Dieser Brief.
            if(t==null||!Marks(t.Parts)||t.Year<=last||t.Year>years||t.Day<=lastDay||t.Day>f.Day||first<1||t.Day<Math.Max(first,since))return false;  // ↳ Folge, Jahr und Tag.
            if(t.Year<=ExamYear?b.Pages.Count<PerYear*t.Year||t.Day<b.Pages[PerYear*t.Year-1].Closed:  // ↳ Ein Jahr der Geschichte endet mit seinem vierten Kapitel.
               m.Rule==MasterRule.Experte||t.Day<=b.Pages[StoryCatalogue.FirstArc-1].Closed)return false;  // ↳ Experte prüft nur einmal, spätere Jahre folgen Kapitel 12, auch während des vierten Jahres.
            bool counts=m.Rule!=MasterRule.Gemuetlich&&t.Year>=ExamYear;  // ↳ Prüfungen mit fester Frist. Bei Gemütlich kann ein Brief aus der Zeit vor dem Wechsel stammen.
            if(counts&&t.Points>=Pass&&(i!=m.Trials.Count-1||m.Passed!=t.Day))return false;  // ↳ Eine bestandene Prüfung ist der verdiente Brief.
            last=t.Year;lastDay=t.Day;  // ↳ Nächster Brief folgt später.
        }  // ↳ Ende der Briefe.
        if(m.Passed==0)return m.Parts==null;  // ↳ Ohne verdienten Brief keine Punkte des Tages.
        if(!Marks(m.Parts)||m.Parts!.Sum()<Pass||m.Passed>f.Day||first<1||m.Passed<Math.Max(first,since)||lastDay>m.Passed)return false;  // ↳ Verdient, belegt und zuletzt.
        return m.Rule==MasterRule.Gemuetlich||m.Trials.Count>0&&m.Trials[^1] is {} exam&&exam.Day==m.Passed&&exam.Year>=ExamYear&&  // ↳ Sonst nur mit bestandener Prüfung.
            exam.Parts.SequenceEqual(m.Parts!);  // ↳ Mit denselben Punkten.
    }  // ↳ Ende von Valid
}  // ↳ Ende von MasterBook

public sealed partial class Valley  // ↳ Meisterbrief im Hof.
{  // ↳ Beginn von Valley
    MasterRecord? Master=>Story?.Master;  // ↳ Spielstandfeld oder null.
    public MasterRule MasterRule=>Master?.Rule??MasterRule.Ausgewogen;  // ↳ Gewählte Frist, sonst die Vorgabe.
    public int MasterPassed=>Master?.Passed??0;  // ↳ Tag des verdienten Briefs oder 0.
    public IReadOnlyList<MasterTrial> MasterTrials=>Master is {} m?m.Trials:[];  // ↳ Briefe des Dorfrats zum Jahresende.
    public string? MasterTitle=>MasterPassed>0?"Meisterbetrieb des Tals":null;  // ↳ Titel des Hofs nach dem verdienten Brief.
    // Probenwert: Ersetzt in der Kernprobe die Auswertung der Nacht, damit Prüfung und Brief ohne lange Spielzeit
    // geprüft werden können. Das Spiel setzt ihn nie, der Spielstand kennt ihn nicht.
    internal MasterStanding? MasterProbe;  // ↳ Nur für Tal.Tests.

    // Warum sich die Frist nicht mehr ändern lässt, sonst null.
    public string? MasterRuleBlock()=>Story==null?"Die Talgeschichte ist auf diesem Hof nicht eingeschaltet.":  // ↳ Ohne Geschichte kein Meisterbrief.
        MasterPassed>0?"Der Meisterbrief ist verdient. Die Frist bleibt, wie sie war.":  // ↳ Nach dem Brief ändert sich nichts mehr.
        MasterTrials.Any(t=>t.Year>=MasterBook.ExamYear)?"Seit dem Ende des dritten Jahres gilt die gewählte Frist.":null;  // ↳ Ab der ersten Prüfung fest.
    // Wählt die Frist. Das bucht nichts und ist bis zur ersten Prüfung beliebig oft möglich.
    public Result SetMasterRule(MasterRule rule){  // ↳ Gemütlich, Ausgewogen oder Experte.
        if(!Enum.IsDefined(rule))return No("Unbekannte Frist für den Meisterbrief.");  // ↳ Nur die drei Stufen.
        if(MasterRuleBlock() is {} block)return No(block);  // ↳ Gesperrt mit Grund.
        string name=MasterBook.RuleNames[(int)rule];  // ↳ Name der Stufe.
        if(rule==MasterRule)return Yes($"Meisterbrief · {name} gilt bereits.");  // ↳ Nichts zu ändern, der Spielstand bleibt gleich.
        (Story!.Master??=new()).Rule=rule;Revision++;  // ↳ Trägt die Wahl ein, Ansichten lesen den neuen Stand.
        return Yes($"Meisterbrief · {name} · {MasterBook.RuleTexts[(int)rule]}");  // ↳ Bestätigt die Wahl mit ihrer Wirkung.
    }  // ↳ Ende von SetMasterRule

    // Wertet die sechs Bedingungen für heute aus, ohne den Hof zu ändern. Jahresergebnis und Vielfalt gelten für die
    // letzten vier Jahreszeiten aus denselben Tagesberichten wie das Hofbuch.
    public MasterStanding MasterStanding(){  // ↳ Grundlage für Fenster, Briefe und Prüfung.
        var c=S.Chronicle;  // ↳ Hofchronik mit Ehrungen, Geschichte und Schau.
        int points=c?.Honours.Sum(h=>HonourBook.ById.TryGetValue(h.Id,out var d)?d.Points:0)??0;  // ↳ Ansehen wie in der Hofchronik, ohne sie anzulegen.
        int pleas=StoryCatalogue.Fulfilled(c);  // ↳ Erfüllte Anliegen der Talgeschichte.
        int medal=ShowBook.Count(c,3)>0?2:ShowBook.Count(c,1)>0?1:0;  // ↳ Gold gibt zwei Punkte, jede andere Medaille einen.
        int span=MasterBook.PerYear*F.Options.Length;  // ↳ Tage von vier Jahreszeiten.
        var days=F.Reports.Skip(Math.Max(0,F.Reports.Count-span)).ToArray();  // ↳ Die rollende Liste reicht bis zu 112 Tage zurück, also ein Jahr.
        decimal result=Chronicle.Sum(F.Year,days.Select(r=>(r.Log,r.Plus,r.Minus))).Result;  // ↳ Einnahmen minus Ausgaben wie auf der Jahresseite.
        int built=(int)Chronicle.Measure(S,"ausbau");  // ↳ Verschiedene Anlagen wie in der Wertung Ausbau.
        int kinds=days.SelectMany(r=>r.Log.Sales.Where(e=>e.Value>0).Select(e=>e.Key)).Distinct().Count();  // ↳ Verschiedene Waren mit mindestens einem Verkauf.
        return MasterBook.Rate(points,pleas,medal,result,built,kinds);  // ↳ Punkte und Texte aus denselben Schwellen.
    }  // ↳ Ende von MasterStanding

    // Weg „Zeigen“ einer Bedingung als Schlüssel unter „Möglichkeiten am Hof“. Nachbarschaft und Dorfschau öffnet die Seite
    // selbst im laufenden Kapitel und in der Hofchronik, sie haben keinen eigenen Eintrag. Beim Hofausbau führt der Weg zur
    // günstigsten Anlage, die dem Hof noch fehlt, die Terrasse plant der Eintrag „stuhl“.
    public string MasterWay(string key)=>key switch{  // ↳ Bucht nichts, liest nur den Hof.
        "ansehen"=>"chronicle",  // ↳ Auszeichnungen und Ansehen in der Hofchronik.
        "ergebnis"=>"sale",  // ↳ Verkauf bringt das Geld des Jahres.
        "vielfalt"=>"sow",  // ↳ Jede neue Ware beginnt mit einer Aussaat.
        "ausbau"=>Spec.All.Where(e=>Chronicle.Facility(e.Key)&&!S.Sites.Any(b=>b.Owner==0&&b.Kind==e.Key))  // ↳ Anlagen der Wertung Hofausbau, die noch fehlen.
            .OrderBy(e=>e.Value.Price).ThenBy(e=>e.Key,StringComparer.Ordinal)  // ↳ Die günstigste zuerst, bei gleichem Preis fest geordnet.
            .Select(e=>e.Key=="terrace"?"stuhl":e.Key).FirstOrDefault()??"construction",  // ↳ Sonst Bauen mit Materialliste.
        _=>""  // ↳ Nachbarschaft und Dorfschau.
    };  // ↳ Ende von MasterWay

    // Wann der Dorfrat wieder schreibt, als kurzer Satz für Fenster und Briefe.
    public string MasterSchedule(){  // ↳ Folgt der gewählten Frist.
        if(Story is not {} b)return StoryWaiting();  // ↳ Ohne Geschichte derselbe Hinweis wie im Fenster.
        if(Master is {Passed:>0} m)return $"Verdient an Tag {m.Passed} mit {m.Parts!.Sum()} von {MasterBook.Max} Punkten.";  // ↳ Der Brief ist verdient.
        int last=MasterTrials.LastOrDefault()?.Year??0,exam=MasterBook.ExamYear,chapter=StoryCatalogue.FirstArc;  // ↳ Letzter Brief, Prüfjahr und Kapitel 12 als Ende der ersten drei Jahre.
        if(MasterRule==MasterRule.Gemuetlich)return $"Ohne Frist: Der Brief kommt am Morgen, nachdem {MasterBook.Pass} Punkte erreicht sind.";  // ↳ Jederzeit.
        if(MasterRule==MasterRule.Experte)return last>=exam?"Die einzige Prüfung ist vorbei. Dein Hof spielt frei weiter.":$"Die einzige Prüfung folgt, wenn Kapitel {chapter} endet.";  // ↳ Einmal.
        if(last<exam)return $"Die Prüfung folgt, wenn Kapitel {chapter} endet, danach jedes Jahr wieder.";  // ↳ Ausgewogen vor der ersten Prüfung.
        int end=MasterBook.YearEnd(b,last+1);  // ↳ Jahreszeit, mit der das nächste Jahr nach Kapitel 12 endet.
        return $"Die nächste Prüfung folgt am ersten Morgen im {Content.Seasons[end%4]} von Jahr {end/4+1}.";  // ↳ Benannt wie der Beginn der Kapitel.
    }  // ↳ Ende von MasterSchedule
    // Kurzer Stand für Karten der Hofpost: der Titel nach dem verdienten Brief, sonst die heutigen Punkte.
    public string MasterLine()=>MasterPassed>0?$"{MasterTitle}   ·   seit Tag {MasterPassed}":  // ↳ Verdient.
        $"Heute {MasterStanding().Points} von {MasterBook.Max} Punkten   ·   verdient ab {MasterBook.Pass}";  // ↳ Stand nach der heutigen Auswertung.

    // In der Nacht nach den Kapiteln: Brief zum Ende eines Jahres der Geschichte, Prüfung ab dem dritten Jahr und bei
    // Gemütlich der Brief, sobald alles erfüllt ist. Ein älterer Hof mit schon erzählten Jahren bekommt nur den Brief
    // zum zuletzt beendeten Jahr. Nach dem verdienten Brief bleibt alles, wie es ist.
    void MasterNight(){  // ↳ Aufruf aus StoryNight.
        if(Story is not {} b||StoryOpened==0||b.Master is {Passed:>0})return;  // ↳ Erst ab Kapitel 1 und nur bis zum Brief.
        var rule=MasterRule;int years=MasterBook.Years(b,F),last=MasterTrials.LastOrDefault()?.Year??0,exam=MasterBook.ExamYear;  // ↳ Frist, belegte Jahre, letzter Brief.
        MasterStanding? standing=null;  // ↳ Wird nur bei Bedarf ausgewertet.
        MasterStanding Now()=>standing??=MasterProbe??MasterStanding();  // ↳ Einmal je Nacht.
        if(years>last&&!(rule==MasterRule.Experte&&last>=exam)){  // ↳ Ein Jahr ist zu Ende, Experte nur bis zur einen Prüfung.
            var m=b.Master??=new();  // ↳ Spielstandfeld bei Bedarf anlegen.
            int year=rule==MasterRule.Experte?Math.Min(years,exam):years;  // ↳ Experte prüft genau das dritte Jahr.
            m.Trials.Add(new(F.Day,year,Now().Marks));  // ↳ Brief mit den Punkten des Tages.
            if((year>=exam||rule==MasterRule.Gemuetlich)&&Now().Passed){m.Passed=F.Day;m.Parts=Now().Marks;}  // ↳ Bestandene Prüfung oder erfüllt ohne Frist.
        }  // ↳ Ende des Jahresbriefs.
        if(rule==MasterRule.Gemuetlich&&b.Master is {Passed:0} open&&Now().Passed){open.Passed=F.Day;open.Parts=Now().Marks;}  // ↳ Ohne Frist an jedem Morgen möglich.
    }  // ↳ Ende von MasterNight

    // Ankündigung des Dorfrats zum ersten Kapitel.
    string MasterIntro()=>$"Meisterbrief · Ein Ziel für drei Jahre · Der Dorfrat von {S.Village} schreibt: Wer im Tal gut wirtschaftet, bekommt den Meisterbrief. "+  // ↳ Wer schreibt und worum es geht.
        $"Sechs Dinge zählen mit je bis zu zwei Punkten: Ansehen, Nachbarschaft, Dorfschau, Jahresergebnis, Hofausbau und Vielfalt. Ab {MasterBook.Pass} von {MasterBook.Max} Punkten ist der Brief verdient. "+  // ↳ Bedingungen und Schwelle.
        MasterRule switch{MasterRule.Gemuetlich=>"Du hast keine Frist.",MasterRule.Experte=>"Es gibt eine einzige Prüfung nach dem dritten Jahr.",_=>"Geprüft wird nach dem dritten Jahr, danach jedes Jahr wieder."}+  // ↳ Frist der gewählten Stufe.
        " Die Frist wählst du in der Talgeschichte unter Meisterbrief.";  // ↳ Weg zur Wahl.
    // Rat zur schwächsten Bedingung.
    static string MasterAdvice(MasterStanding s)=>s.Parts.All(p=>p.Points==2)?"Alle Bedingungen sind erfüllt.":$"Am meisten fehlt bei {s.Weakest.Name}: {s.Weakest.Next}.";  // ↳ Ein Satz.
    // Stand eines gespeicherten Briefs aus seinen Punkten, mit dem heutigen Rat.
    MasterStanding MasterAt(int[] parts){  // ↳ Punkte des Briefs, Texte von heute.
        var now=MasterStanding();  // ↳ Heutige Texte für den nächsten Schritt.
        return new([..now.Parts.Select((p,i)=>p with{Points=parts[i]})]);  // ↳ Punkte wie gespeichert.
    }  // ↳ Ende von MasterAt
    // Briefe seit dem letzten Vergleich: Zwischenzeugnis, Jahresstand, nicht bestandene Prüfung und der verdiente Brief.
    IEnumerable<string> MasterNews(int before,int passed){  // ↳ Texte für die Hofpost in zeitlicher Folge.
        if(Master is not {} m)yield break;  // ↳ Ohne Spielstandfeld keine Briefe.
        string score(MasterTrial t)=>$"{t.Points} von {MasterBook.Max} Punkten, verdient ab {MasterBook.Pass}.";  // ↳ Punkte und Schwelle.
        for(int i=before;i<m.Trials.Count;i++){  // ↳ Neue Briefe zum Jahresende.
            var t=m.Trials[i];  // ↳ Dieser Brief.
            if(m.Passed==t.Day)continue;  // ↳ Der verdiente Brief folgt unten.
            string advice=MasterAdvice(MasterAt(t.Parts));  // ↳ Rat zur schwächsten Bedingung.
            if(t.Year<MasterBook.ExamYear)  // ↳ Erstes und zweites Jahr.
                yield return $"Meisterbrief · Zwischenzeugnis nach Jahr {t.Year} · {score(t)} {advice} {MasterSchedule()}";  // ↳ Stand mit Rat und Frist.
            else if(m.Rule==MasterRule.Gemuetlich)  // ↳ Ohne Frist ein Jahresstand.
                yield return $"Meisterbrief · Stand nach Jahr {t.Year} · {score(t)} {advice} {MasterSchedule()}";  // ↳ Stand mit Rat.
            else yield return $"Meisterbrief · Prüfung nicht bestanden · Der Dorfrat hat deinen Hof nach Jahr {t.Year} geprüft: {score(t)} {advice} "+  // ↳ Ergebnis der Prüfung.
                (m.Rule==MasterRule.Experte?"Im Modus Experte gibt es keine zweite Prüfung. Dein Hof spielt frei weiter.":"Die nächste Prüfung ist in einem Jahr.");  // ↳ Wie es weitergeht.
        }  // ↳ Ende der Jahresbriefe.
        if(m.Passed>0&&passed==0)  // ↳ Der Brief ist seit dem letzten Vergleich verdient.
            yield return $"Meisterbrief · Meisterbetrieb des Tals · Der Dorfrat von {S.Village} schreibt: {S.Name}, mit {m.Parts!.Sum()} von {MasterBook.Max} Punkten ist dein Hof ein Meisterbetrieb des Tals. "+  // ↳ Glückwunsch des Dorfrats.
                "Der Meisterbrief steht ab heute in der Hofchronik. Das Spiel geht frei weiter.";  // ↳ Kein Ende des Spiels.
    }  // ↳ Ende von MasterNews
    // Einträge der Hofchronik: jede Prüfung und der verdiente Brief.
    IEnumerable<ChronicleLine> MasterLines(Func<int,int> year){  // ↳ Dauerhafte Einträge, aus dem Spielstand abgeleitet.
        if(Master is not {} m)yield break;  // ↳ Ohne Spielstandfeld keine Einträge.
        foreach(var t in m.Trials.Where(t=>t.Year>=MasterBook.ExamYear&&m.Rule!=MasterRule.Gemuetlich&&t.Day!=m.Passed))  // ↳ Nicht bestandene Prüfungen.
            yield return new(t.Day,year(t.Day),"Meisterbrief",$"Meisterprüfung nach Jahr {t.Year} nicht bestanden",$"{t.Points} von {MasterBook.Max} Punkten · {MasterBook.Summary(t.Parts)}",0);  // ↳ Ausgang im Titel, damit die Punkte je Bedingung in eine Zeile passen.
        if(m.Passed>0)  // ↳ Der verdiente Brief.
            yield return new(m.Passed,year(m.Passed),"Meisterbrief","Meisterbrief des Tals",$"{m.Parts!.Sum()} von {MasterBook.Max} Punkten · {MasterBook.Summary(m.Parts!)}",0);  // ↳ Titel und Punkte.
    }  // ↳ Ende von MasterLines
}  // ↳ Ende von Valley
