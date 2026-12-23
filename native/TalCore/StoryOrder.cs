using System.Globalization;  // ↳ Liest Stellen und Mindestwerte unabhängig von der Spracheinstellung.
namespace Tal;  // ↳ Ordnet die Kapitelfolge der Talgeschichte dem Tal zu.

// BP-094.19 · Talgeschichte folgt dem Hof. Die Kapitel 2 bis 11 der ersten drei Jahre kommen nicht mehr in fester Folge.
// An dem Morgen, an dem ein Kapitel beginnt, wählt der Kern unter den noch nicht erzählten Kapiteln, deren Fenster die
// Stelle erlaubt, zuerst eines, dessen Thema der Hof schon begonnen hat (Signal), sonst das mit der kleinsten Nummer.
// Eine Wahl gilt nur, wenn die übrigen Kapitel danach noch in ihre Fenster passen, deshalb kommt jedes Kapitel dran.
// Ohne Signal bleibt die Katalogfolge. Hat der Hof das Thema schon begonnen, schreibt die Person eine eigene Fassung des
// Briefs. Ab Kapitel 2 nennt der Brief hinter der Anrede außerdem das Fest des letzten Schautags in seiner Form
// (BP-088.07) oder sonst die beste Medaille dieser Dorfschau. Kapitel 1, Kapitel 12 und spätere Jahre bleiben an ihrer
// Stelle. Gewählt wird ohne Zufallszahl. Folge, Fenster, Signale und Fassungen stehen in Kapitelfolge.psv. Der
// Spielstand hält je Kapitel nur die gewählte Nummer, ob die Fassung galt, und den Schlüssel des Bezugs (Storybook.cs).

// Ein Signal: ein Maß der Talgeschichte mit Anlage und Mindestwert, etwa ein Hühnerstall oder eine erste Medaille.
public sealed record StorySignal(string Measure,string Param,decimal Need);  // ↳ Maß, Anlage und Mindestwert.
// Ein bewegliches Kapitel mit frühester und spätester Stelle, seinen Signalen und der eigenen Fassung des Briefs.
public sealed record ChapterTurn(int Number,int From,int To,StorySignal[] Signals,string Letter);  // ↳ Zeile aus Kapitelfolge.psv.

public static class StoryOrder  // ↳ Liest Kapitelfolge.psv und wählt das nächste Kapitel.
{  // ↳ Beginn von StoryOrder
    public const string Greeting="Hallo {spieler}, ";  // ↳ Anrede am Anfang jedes Briefs, hinter ihr steht der Bezug.
    // Maße, die als Signal taugen: Sie wachsen nur oder beschreiben, was heute auf dem Hof steht.
    static readonly string[] measures=["anfragen","teilnahme","medaille","land","einstellung","saat","kreuzung","glaeser","stamm","treue","eier","fische","premium","erzeugnisse"];  // ↳ Erlaubte Maße eines Signals neben „anlage“.
    public static readonly IReadOnlyDictionary<int,ChapterTurn> Turns=Read();  // ↳ Bewegliche Kapitel nach ihrer Nummer im Katalog.
    // Ein Kapitel oder eine Stelle, an der die Folge wechseln darf. Beide Mengen sind gleich, siehe Read.
    public static bool Movable(int number)=>Turns.ContainsKey(number);  // ↳ Kapitel 2 bis 11 bei zwölf Kapiteln der ersten Jahre.

    static List<ChapterTurn> Parse(){  // ↳ Liest die Zeilen der Kapitelfolge aus der Kernbibliothek.
        using var stream=typeof(StoryOrder).Assembly.GetManifestResourceStream("Kapitelfolge.psv")!;  // ↳ Eingebettete Datei.
        using var file=new StreamReader(stream);  // ↳ Liest zeilenweise.
        List<ChapterTurn> list=[];  // ↳ Gelesene Zeilen.
        while(file.ReadLine() is {} line){  // ↳ Jede nicht leere Zeile ist ein bewegliches Kapitel.
            if(line.Trim().Length==0)continue;  // ↳ Leerzeilen zählen nicht.
            var a=line.Split('|');  // ↳ Art, Kapitel, früheste und späteste Stelle, Signale und Fassung.
            if(a.Length!=6||a[0]!="folge"||!Number(a[1],out int number)||!Number(a[2],out int from)||!Number(a[3],out int to)||  // ↳ Form der Zeile.
               !Signals(a[4],out var signals)||!Letter(a[5])||a[5]!=""&&signals.Length==0)  // ↳ Eine Fassung nur mit Signal.
                throw new InvalidDataException("Kapitelfolge · unvollständige Zeile "+a.ElementAtOrDefault(1));  // ↳ Lehnt die Zeile ab.
            list.Add(new(number,from,to,signals,a[5]));  // ↳ Übernimmt die Zeile.
        }  // ↳ Ende der Zeilen.
        return list;  // ↳ Alle Zeilen in Dateifolge.
    }  // ↳ Ende von Parse
    static bool Number(string text,out int value)=>int.TryParse(text,NumberStyles.None,CultureInfo.InvariantCulture,out value);  // ↳ Ganze Zahl ohne Vorzeichen.
    // Signale: leer oder Alternativen mit „/“, je „anlage:Art“ oder „Maß>=Zahl“.
    static bool Signals(string text,out StorySignal[] signals){  // ↳ Zerlegt die Spalte der Signale.
        signals=[];if(text=="")return true;  // ↳ Ohne Signal bleibt das Kapitel in der Katalogfolge.
        List<StorySignal> list=[];  // ↳ Gelesene Alternativen.
        foreach(var part in text.Split('/')){  // ↳ Jede Alternative für sich.
            if(part.StartsWith("anlage:",StringComparison.Ordinal)&&Chronicle.Facility(part[7..])){list.Add(new("anlage",part[7..],1));continue;}  // ↳ Eine Anlage auf dem eigenen Hof.
            var b=part.Split(">=");  // ↳ Maß und Mindestwert.
            if(b.Length!=2||!measures.Contains(b[0])||!Number(b[1],out int need)||need<1)return false;  // ↳ Nur bekannte Maße ab 1.
            list.Add(new(b[0],"",need));  // ↳ Übernimmt die Alternative.
        }  // ↳ Ende der Alternativen.
        signals=[..list];return true;  // ↳ Alle Alternativen gelesen.
    }  // ↳ Ende von Signals
    // Eine Fassung beginnt mit der Anrede, damit der Bezug dahinter passt, und folgt den Textregeln des Katalogs.
    static bool Letter(string text){  // ↳ Prüft eine Fassung.
        if(text=="")return true;  // ↳ Ohne Fassung gilt der Brief des Katalogs.
        if(text.Length>320||!text.StartsWith(Greeting,StringComparison.Ordinal)||text.Any(char.IsControl)||text.Contains('·'))return false;  // ↳ Länge, Anrede und Zeichen.
        string rest=text.Replace("{spieler}","").Replace("{dorf}","");  // ↳ Ohne erlaubte Platzhalter.
        return !rest.Contains('{')&&!rest.Contains('}');  // ↳ Fremde Platzhalter scheitern.
    }  // ↳ Ende von Letter
    // Prüft die ganze Datei: jedes bewegliche Kapitel einmal, eine lückenlose Folge von Nummern, und jedes Fenster enthält die
    // eigene Nummer und bleibt in diesem Block. So steht jedes feste Kapitel an seiner Stelle, und die Katalogfolge passt immer.
    static Dictionary<int,ChapterTurn> Read(){  // ↳ Liest und prüft die Kapitelfolge.
        var list=Parse();  // ↳ Zeilen der Datei.
        var turns=list.ToDictionary(t=>t.Number);  // ↳ Doppelte Kapitel scheitern hier.
        if(turns.Count==0)return turns;  // ↳ Ohne Datei bleibt die Katalogfolge.
        int low=turns.Keys.Min(),high=turns.Keys.Max();  // ↳ Erster und letzter beweglicher Platz.
        if(low<2||high>=StoryCatalogue.Chapters.Count||high-low+1!=turns.Count||  // ↳ Kapitel 1 und das letzte bleiben fest, der Block ist lückenlos.
           list.Any(t=>t.From<low||t.To>high||t.From>t.Number||t.To<t.Number))  // ↳ Fenster im Block und um die eigene Nummer.
            throw new InvalidDataException("Kapitelfolge · Fenster oder Nummern passen nicht zum Katalog.");  // ↳ Lehnt die Datei ab.
        return turns;  // ↳ Bewegliche Kapitel nach Nummer.
    }  // ↳ Ende von Read

    static PleaDef Probe(StorySignal x)=>new("folge",0,0,"hanna",x.Measure,x.Param,x.Need,"","","",false,false,false,0);  // ↳ Dasselbe Maß wie ein Anliegen, ohne Ausgangswert.
    // Ob der Hof das Thema eines Kapitels heute schon begonnen hat: eine Alternative erreicht ihren Mindestwert.
    internal static bool Begun(State s,int number)=>Turns.TryGetValue(number,out var t)&&t.Signals.Any(x=>StoryCatalogue.Value(s,Probe(x))>=x.Need);  // ↳ Liest nur.
    // Kapitel mit begonnenem Thema, einmal je Wahl gelesen.
    internal static HashSet<int> Begun(State s)=>[..Turns.Keys.Where(n=>Begun(s,n))];  // ↳ Signale nach heutigem Stand.

    // Das Kapitel für die nächste Stelle nach den schon erzählten. Feste Stellen tragen ihr eigenes Kapitel.
    internal static int Next(IReadOnlyList<int> told,IReadOnlySet<int> begun){  // ↳ Wählt ohne Zufallszahl.
        int place=told.Count+1;  // ↳ Die nächste Stelle.
        if(!Movable(place))return place;  // ↳ Kapitel 1, Kapitel 12 und spätere Jahre.
        var rest=Turns.Keys.Except(told).ToList();  // ↳ Noch nicht erzählte bewegliche Kapitel.
        foreach(int n in rest.Where(n=>Turns[n].From<=place).OrderBy(n=>begun.Contains(n)?0:1).ThenBy(n=>n))  // ↳ Begonnenes Thema zuerst, sonst nach Nummer.
            if(Feasible(rest.Where(r=>r!=n),place+1))return n;  // ↳ Nur wenn die übrigen danach in ihre Fenster passen.
        return rest.Count>0?rest.Min():place;  // ↳ Rückfall für unstimmige alte Folgen: das kleinste offene Kapitel.
    }  // ↳ Ende von Next
    // Passen die übrigen Kapitel ab dieser Stelle in ihre Fenster? Je Stelle das Kapitel mit der frühesten spätesten Stelle.
    static bool Feasible(IEnumerable<int> rest,int place){  // ↳ Früheste Frist zuerst ist bei Kapiteln gleicher Länge vollständig.
        var left=rest.ToList();  // ↳ Noch zu verteilende Kapitel.
        for(int p=place;left.Count>0;p++){  // ↳ Stelle um Stelle.
            if(left.Any(n=>Turns[n].To<p))return false;  // ↳ Ein Kapitel hat seine späteste Stelle verpasst.
            var ready=left.Where(n=>Turns[n].From<=p).ToList();  // ↳ Kapitel, die hier stehen dürfen.
            if(ready.Count==0)return false;  // ↳ Die Stelle bliebe leer.
            left.Remove(ready.MinBy(n=>(Turns[n].To,n)));  // ↳ Die knappste Frist zuerst.
        }  // ↳ Ende der Stellen.
        return true;  // ↳ Alle Kapitel finden eine Stelle.
    }  // ↳ Ende von Feasible
    // Erzählte Kapitel und die voraussichtliche Folge der übrigen nach heutigem Stand, für die Übersicht der Geschichte.
    internal static List<int> Plan(IReadOnlyList<int> told,IReadOnlySet<int> begun,int count){  // ↳ Ändert nichts.
        List<int> list=[..told];  // ↳ Erzählte Kapitel bleiben, wie sie sind.
        while(list.Count<count)list.Add(Next(list,begun));  // ↳ Dieselbe Wahl wie am Morgen eines neuen Kapitels.
        return list;  // ↳ Nummern je Stelle.
    }  // ↳ Ende von Plan

    // Bezüge stehen nur in den Briefen der ersten Geschichte: in den beweglichen Kapiteln und im festen Kapitel danach.
    // Spätere Bögen schreiben eigene Briefe, für die Proben und Fenster keinen Platz für einen Satz mehr messen.
    public static bool Cued(int number)=>number>=Turns.Keys.Min()&&number<=Turns.Keys.Max()+1;  // ↳ Kapitel 2 bis 12.
    // Alle Bezüge, die ein Brief tragen kann: drei Medaillen und jede gültige Form je Jahreszeitenfest und Wetterschaden.
    public static IEnumerable<string> CueKeys(){  // ↳ Für Proben der Textlänge.
        for(int medal=1;medal<=3;medal++)yield return $"medaille:{medal}";  // ↳ Bronze, Silber und Gold.
        foreach(var fest in Valley.EventCatalog.Where(e=>e.Fixed))foreach(string hardship in VillageEventBook.Hardships)  // ↳ Jedes Fest mit jedem Schaden.
            foreach(string form in new[]{"gross","dank","still"})  // ↳ Drei Formen.
                if($"{form}:{fest.Key}"+(hardship!=""?":"+hardship:"") is var key&&Cue(key))yield return key;  // ↳ Nur, was der Spielstand annimmt.
    }  // ↳ Ende von CueKeys
    // Brief eines Kapitels mit Platzhaltern: die eigene Fassung, wenn das Thema begonnen war, sonst der Brief des Katalogs.
    public static string LetterOf(ChapterDef def,bool begun)=>begun&&Turns.TryGetValue(def.Number,out var turn)&&turn.Letter!=""?turn.Letter:def.Letter;  // ↳ Fassung oder Katalog.
    // Setzt den Satz eines Bezugs hinter die Anrede, der übrige Brief beginnt dann groß. Ohne Anrede steht der Satz vorn.
    public static string Compose(string letter,string? sentence)=>sentence==null?letter:  // ↳ Ohne Bezug unverändert.
        letter.StartsWith(Greeting,StringComparison.Ordinal)?Greeting+sentence+" "+Capital(letter[Greeting.Length..]):Capital(sentence)+" "+letter;  // ↳ Bezug hinter der Anrede, sonst davor.
    static string Capital(string text)=>text.Length==0?text:char.ToUpperInvariant(text[0])+text[1..];  // ↳ Großer Anfangsbuchstabe nach dem eingefügten Satz.
    // Schlüssel eines Bezugs: „medaille:1“ bis „medaille:3“ oder Form, Fest und Wetterschaden wie „still:sommerfest:duerre“.
    internal static bool Cue(string? cue){  // ↳ Prüft einen gespeicherten Bezug.
        if(cue==null)return true;  // ↳ Ohne Bezug.
        var a=cue.Split(':');  // ↳ Teile des Schlüssels.
        if(a is ["medaille",var medal])return medal is "1" or "2" or "3";  // ↳ Bronze, Silber oder Gold.
        if(a.Length is <2 or >3||a[0] is not ("gross" or "dank" or "still")||!Valley.EventCatalog.Any(e=>e.Fixed&&e.Key==a[1]))return false;  // ↳ Form und Jahreszeitenfest.
        string hardship=a.Length==3?a[2]:"";  // ↳ Wetterschaden der Jahreszeit oder keiner.
        return VillageEventBook.Hardships.Contains(hardship)&&(a.Length==2||hardship!="")&&(a[0]=="gross"||hardship!="");  // ↳ Dank und still nur mit Schaden wie in der Festform.
    }  // ↳ Ende von Cue
}  // ↳ Ende von StoryOrder

public sealed partial class Valley  // ↳ Briefe der Talgeschichte mit Bezug auf den Hof.
{  // ↳ Beginn von Valley
    // Nur für die Messung --geschichte-messung: misst jedes Kapitel an seiner Stelle im Katalog. Im Spiel immer false,
    // der Wert steht nicht im Spielstand.
    internal bool StoryInCatalogueOrder;  // ↳ Schaltet die Wahl nach dem Hof für einen Messhof ab.
    // Kapitelnummern je Stelle bis zum offenen Kapitel.
    List<int> StoryTold(StoryBook b)=>[..Enumerable.Range(1,b.Pages.Count+(b.Opened>0?1:0)).Select(p=>StoryCatalogue.ChapterAt(b,p))];  // ↳ Erzählte Kapitel in ihrer Folge.
    // Stelle eines erzählten Kapitels, 0 für ein Kapitel, das noch nicht begonnen hat.
    public int StoryPlace(int number)=>Story is {} b?StoryTold(b).IndexOf(number)+1:0;  // ↳ Für Hofpost und Fenster.
    // Kapitelnummern je Stelle: erzählte Kapitel und die Folge, die nach heutigem Stand des Hofs kommt.
    public List<int> StoryOrderPlan()=>StoryOrder.Plan(Story is {} b?StoryTold(b):[],StoryOrder.Begun(S),StoryCatalogue.Chapters.Count);  // ↳ Liest nur.
    // Titel je Stelle für die Übersicht der Geschichte.
    public string[] StoryTitles()=>[..StoryOrderPlan().Select(n=>StoryCatalogue.Chapters[n-1].Title)];  // ↳ Erzählt oder voraussichtlich.
    // Bezug eines neuen Kapitels: das Fest des letzten Schautags, wenn es groß, still oder mit Dank gefeiert wurde, sonst
    // die beste Medaille dieser Dorfschau. Kapitel zur Dorfschau mit eigener Fassung nennen keine Medaille ein zweites Mal.
    string? StoryCue(int number,bool begun){  // ↳ Schlüssel für den Spielstand oder null.
        int length=SeasonLength,show=(F.Day-1)/length*length;  // ↳ Letzter Schautag vor heute.
        if(show<1)return null;  // ↳ Vor dem ersten Schautag gibt es nichts zu erzählen.
        if(FeastOf(show) is {} plan&&FestivalSpec(show) is {} fest)return $"{plan.Form}:{fest.Key}"+(plan.Hardship!=""?":"+plan.Hardship:"");  // ↳ Form, Fest und Wetterschaden.
        if(begun&&StoryOrder.Turns.TryGetValue(number,out var turn)&&turn.Signals.Any(x=>x.Measure is "teilnahme" or "medaille"))return null;  // ↳ Die Fassung erzählt schon von der Dorfschau.
        int medal=S.Chronicle?.Judged.Where(e=>e.Day==show).Select(e=>ShowBook.Score(e).Medal).DefaultIfEmpty(0).Max()??0;  // ↳ Beste Medaille dieses Schautags.
        return medal>0?$"medaille:{medal}":null;  // ↳ Bronze, Silber oder Gold.
    }  // ↳ Ende von StoryCue
    // Satz zu einem Bezug, klein beginnend, weil er hinter der Anrede steht.
    public string StoryCueText(string cue){  // ↳ Liest nur den Schlüssel, auch für Proben und Fenster.
        var a=cue.Split(':');  // ↳ Teile des Schlüssels.
        if(a[0]=="medaille")return $"alle reden von deiner {ShowBook.Medals[a[1][0]-'0']}medaille bei der Dorfschau.";  // ↳ Bronze-, Silber- oder Goldmedaille.
        string name=EventSpec(a[1])!.Name;var hard=a.Length==3?HardshipTexts[a[2]]:default;  // ↳ Name des Fests und Satzteile zum Wetterschaden.
        return a[0] switch{  // ↳ Je Form ein Satz.
            "gross"=>$"beim großen {name} sprach das ganze Dorf von deinem Hof.",  // ↳ Reicher Verkauf in der Jahreszeit.
            "dank"=>$"beim {name} dankte dir das Dorf für deine Ware {Lower(hard.Despite)}.",  // ↳ Genug Ware trotz des Schadens.
            _=>$"{Lower(hard.Because)} feierte das Dorf {(name.EndsWith("markt",StringComparison.Ordinal)?"den":"das")} {name} still."  // ↳ Stilles Fest, „den Lichtermarkt“ oder „das Sommerfest“.
        };  // ↳ Ende der Formen.
    }  // ↳ Ende von StoryCueText
    // Brief eines Kapitels: die eigene Fassung, wenn das Thema schon begonnen war, und der Bezug hinter der Anrede, danach
    // Hofname und Dorf statt der Platzhalter.
    string StoryLetter(ChapterDef def,bool begun,string? cue)=>  // ↳ Text für Fenster und Hofpost.
        StoryText(StoryOrder.Compose(StoryOrder.LetterOf(def,begun),cue==null?null:StoryCueText(cue)));  // ↳ Dieselbe Zusammensetzung wie in der Probe der Textlänge.
}  // ↳ Ende von Valley
