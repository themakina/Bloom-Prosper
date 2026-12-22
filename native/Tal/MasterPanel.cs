using Godot;  // ↳ Nutzt Linien und Farben von Godot.
namespace Tal;  // ↳ Ordnet die Seite dem Tal zu.

// BP-094.15 · Seite „Meisterbrief“ der Talgeschichte: das Ziel für die ersten drei Jahre mit der Wahl der Frist und dem
// Stand der sechs Bedingungen. Die Seite rechnet nichts selbst. Punkte, Texte, Frist und Sperrgrund stammen aus
// TalCore/Mastery.cs. Einstiege: die Übersicht der Talgeschichte und jeder Brief des Dorfrats in der Hofpost. Die Wahl
// der Frist ist die einzige Handlung und bucht nichts. „Zeigen“ führt von jeder Bedingung mit offenem Punkt zur
// passenden Arbeit, wie bei den Anliegen der Kapitel.
public partial class Hud  // ↳ Ergänzt die Talgeschichte um den Meisterbrief.
{  // ↳ Beginn von Hud
    internal const int StoryMasterPage=99,StoryMasterLabel=108,StoryMasterName=140,StoryMasterPoints=127;  // ↳ Seitennummer hinter den zwölf Kapiteln, Breiten von Überschrift, Name und Punkten.
    // Einleitung der Seite: Bedingungen, Schwelle und Lohn in höchstens drei Zeilen.
    internal static readonly string StoryMasterIntro=$"Sechs Dinge zählen mit je bis zu zwei Punkten. Ab {MasterBook.Pass} von {MasterBook.Max} Punkten stellt der Dorfrat den Meisterbrief aus. Lohn sind Titel und Eintrag in der Hofchronik.";  // ↳ Kein Geld, keine Ware.
    MasterStanding? storyMaster;  // ↳ Gemerkter Stand der Bedingungen.
    string storySchedule="",storyScore="";  // ↳ Gemerkte Frist und Summe der Punkte.
    string?[] storyMasterWays=[];  // ↳ Hinweis je Bedingung zu ihrem Weg, null ohne Weg.
    // Liest Stand, Frist und Summe neu. Aufruf aus StoryRefresh, also nur bei neuem Stand oder alle zwanzig Bilder.
    void StoryMasterRefresh(){  // ↳ Hält die Auswertung aus dem Zeichenweg heraus.
        storyTop="Ziel für die ersten Jahre";  // ↳ Kopfzeile über dem Titel.
        storyMaster=V.MasterStanding();storySchedule=V.MasterSchedule();  // ↳ Stand und Frist aus dem Kern.
        storyScore=$"{storyMaster.Points} von {MasterBook.Max} Punkten   ·   verdient ab {MasterBook.Pass}";  // ↳ Punkte von heute, auch nach dem Brief.
        var tips=V.Possibilities().ToDictionary(o=>o.Key);  // ↳ Einträge der Möglichkeiten am Hof nach heutigem Stand.
        bool open=V.StoryChapter(V.StoryOpened) is {Open:true};  // ↳ Nur ein laufendes Kapitel hat Anliegen, die noch zählen.
        storyMasterWays=[..storyMaster.Parts.Select(p=>p.Points>=2?null:p.Key switch{  // ↳ Zwei Punkte sind das Höchste, dann gibt es keinen Weg.
            "anliegen"=>open?"Öffnet das laufende Kapitel mit seinen Anliegen.":null,  // ↳ Zwischen den Kapiteln wächst die Nachbarschaft nicht.
            "schau"=>StoryShowAdvice,  // ↳ Seite Dorfschau in der Hofchronik.
            var key=>StoryTipAdvice(V.MasterWay(key),tips)})];  // ↳ Eintrag unter „Möglichkeiten am Hof“ mit Sperrgrund.
    }  // ↳ Ende von StoryMasterRefresh

    // Folgt dem Weg einer Bedingung: Anliegen im laufenden Kapitel, Dorfschau in der Hofchronik, sonst wie unter
    // „Möglichkeiten am Hof“. Hofausbau führt zur günstigsten Anlage, die noch fehlt.
    internal void StoryMasterWay(string key){  // ↳ Bucht nichts und verändert nur Fenster, Werkzeug und Blick.
        if(key=="anliegen"){storyPage=(V,V.StoryOpened);return;}  // ↳ Das Kapitel zeigt seine Anliegen mit eigenen Wegen.
        if(key=="schau"){OpenChronicle(ShowTab);return;}  // ↳ Seite Dorfschau.
        Launch(V.MasterWay(key));  // ↳ Derselbe Weg wie unter „Möglichkeiten am Hof“, Launch prüft den Eintrag neu.
    }  // ↳ Ende von StoryMasterWay

    void StoryMaster(){  // ↳ Zeichnet die Seite.
        if(storyMaster is not {} s)return;  // ↳ Erst nach dem ersten Lesen.
        T(V.MasterPassed>0?"Meisterbetrieb des Tals":"Meisterbrief des Tals",Left,238,Span,19,Ink,false,true);  // ↳ Nach dem Brief der Titel des Hofs.
        Paragraph(StoryMasterIntro,Left,266,Span,Sub,3,14,18);  // ↳ Bedingungen, Schwelle und Lohn.
        T("FRIST",Left,330,Span,14,Green);  // ↳ Überschrift der Wahl.
        string? block=V.MasterRuleBlock();  // ↳ Grund, warum die Wahl fest ist, sonst null.
        for(int i=0;i<MasterBook.RuleNames.Length;i++){var rule=(MasterRule)i;  // ↳ Drei Stufen nebeneinander, zusammen so breit wie die Seite.
            ChoiceButton(Left+i*118,346,111,32,MasterBook.RuleNames[i],()=>App.Act(V.SetMasterRule(rule),true),block,V.MasterRule==rule,size:15,  // ↳ Bucht nichts, ändert nur die Frist.
                control:"Frist "+MasterBook.RuleNames[i],advice:MasterBook.RuleTexts[i]);}  // ↳ Erklärt die Wirkung, gesperrt mit Grund.
        Paragraph(storySchedule,Left,394,Span,Ochre,2,14,18);  // ↳ Wann der Dorfrat schreibt oder prüft.
        DrawLine(new(Left,434),new(Left+Span,434),Line,1);  // ↳ Trennt Frist und Bedingungen.
        T("BEDINGUNGEN",Left,452,StoryMasterLabel,14,Green);  // ↳ Überschrift der Bedingungen.
        T(storyScore,Left+StoryMasterLabel,452,Span-StoryMasterLabel,14,Sub,false,false,true);  // ↳ Summe rechtsbündig.
        for(int i=0;i<s.Parts.Length;i++){var p=s.Parts[i];int r=478+i*37;  // ↳ Eine Bedingung je Zeile.
            T(p.Name,Left,r,StoryMasterName,16,Ink,false,true);  // ↳ Name der Bedingung.
            T(p.Points==1?"1 Punkt":$"{p.Points} Punkte",Left+StoryMasterName,r,StoryMasterPoints,14,p.Points==2?Green:p.Points==1?Ochre:Fade,false,false,true);  // ↳ Punkte rechtsbündig vor dem Weg, Farbe nach Stufe.
            if(storyMasterWays.ElementAtOrDefault(i) is {} advice){string key=p.Key;  // ↳ Nur mit offenem Punkt.
                LinkButton(Left+275,r-10,72,20,"Zeigen",()=>StoryMasterWay(key),size:13,control:"Weg zu "+p.Name,advice:advice);}  // ↳ Weg zur passenden Arbeit in der Zeile des Namens.
            T($"{p.Now}   ·   {p.Next}",Left,r+18,Span,13,Sub);  // ↳ Stand und nächster Schritt.
        }  // ↳ Ende der Bedingungen.
    }  // ↳ Ende von StoryMaster
}  // ↳ Ende von Hud
