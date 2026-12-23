using Godot;  // ↳ Nutzt Farben und Rechtecke von Godot.
using Bloom;  // ↳ Nutzt Ergebnisse des Kerns.
namespace Tal;  // ↳ Ordnet das Fenster dem Tal zu.

// BP-088.06 · Seitenfenster „Beim Fest mitmachen“. Reiter „Heute“: die Aufgabe des heutigen Jahreszeitenfests oder, ohne
// Fest, die des nächsten, mit dem ausrufenden Haushalt, der nötigen Ware, der freien Menge im Hoflager, Dauer und
// Freundschaft. „Mitmachen“ schickt die Hofperson zum Festplatz. Reiter „Festbuch“: alle Teilnahmen mit Ware und Dank
// aus der Hofchronik. Das Fenster rechnet nichts selbst: Aufgabe, Ware, Punkte und Sperrgründe stammen aus
// FestivalTasks.cs, das Mitmachen bucht JoinFest. Einstiege: Dorfkalender, Hofsuche, Möglichkeiten am Hof und Hilfe.
public partial class Hud  // ↳ Ergänzt die Bedienung um das Fenster „Beim Fest mitmachen“.
{  // ↳ Beginn von Hud
    bool festBook;  // ↳ Reiter „Festbuch“ statt der heutigen Aufgabe.
    // Gemerkte Vorschau und Festbuch. Sie gelten je Hof, Hofstand, Tag und zehn Spielminuten wie im Dorfkalender.
    (Valley? World,int Revision,int Day,int Slot) festKey;  // ↳ Hofstand, zu dem die gemerkten Werte gehören.
    FestQuote? festQuote;  // ↳ Vorschau des heutigen Mitmachens.
    int festFree;  // ↳ Freie Stück für die gezeigte Aufgabe im Hoflager.
    IReadOnlyList<ChronicleLine> festLines=[];  // ↳ Zeilen des Festbuchs aus der Hofchronik, neueste zuerst.
    internal bool FestBookTab=>festBook;  // ↳ Für Proben: Reiter „Festbuch“ ist offen.
    internal FestQuote? FestShown=>festQuote;  // ↳ Für Proben: die gezeigte Vorschau.
    internal int FestShownFree=>festFree;  // ↳ Für Proben: die gezeigte freie Menge.
    internal IReadOnlyList<ChronicleLine> FestBookRows=>festLines;  // ↳ Für Proben: die gezeigten Zeilen des Festbuchs.
    const int FestBookRowsShown=4;  // ↳ Höchstens vier Teilnahmen im Fenster, die übrigen in der Hofchronik.

    // Öffnet das Fenster. Jeder Einstieg beginnt mit der Aufgabe, der Reiter selbst wählt das Festbuch.
    internal void OpenFest(bool book=false){festBook=book;App.Open(FestTasks.Tool);}  // ↳ Klare erste Seite.

    void FestWindow(){  // ↳ Zeichnet das Seitenfenster.
        Side($"Dorfleben   /   {EventDay(F.Day)}","Beim Fest mitmachen",610);  // ↳ Rahmen mit Titel und Schließen, endet über der Werkzeugleiste.
        if(!V.VillageLife){  // ↳ Ältere Ortsanlage ohne Dorfplatz.
            Hint(V.PreviewFest().Problem+" Beginne dafür einen neuen Hof.",Left,244,Span,Ink,17,23);  // ↳ Erklärt die Grenze mit dem Satz des Kerns.
            LinkButton(Left,676,Span,34,"Zum Dorfkalender",()=>App.Open("events"),size:15,control:"Zum Dorfkalender");  // ↳ Rückweg zum Dorfkalender.
            return;  // ↳ Mehr gibt es auf diesem Hof nicht.
        }  // ↳ Ende von Bedingung !V.VillageLife
        var key=((Valley?)V,V.Revision,F.Day,(int)F.Minutes/10);  // ↳ Hofstand dieses Bildes.
        if(festKey!=key){  // ↳ Neu lesen nur bei neuem Hofstand oder nach zehn Spielminuten.
            festKey=key;festQuote=V.PreviewFest();  // ↳ Dieselbe Prüfung wie beim Mitmachen.
            festFree=(V.FestToday??V.FestNext) is var (_,task)?V.FestFree(task):0;  // ↳ Freie Ware für die gezeigte Aufgabe.
            festLines=V.ChronicleLines().Where(l=>l.Kind=="Fest").ToArray();  // ↳ Teilnahmen aus der Hofchronik, neueste zuerst.
        }  // ↳ Ende von Bedingung festKey!=key
        TabButton(Left,222,169,34,"Heute",()=>festBook=false,!festBook,size:15,control:"Fest Heute",  // ↳ Erster Reiter, linke Hälfte.
            advice:"Die Aufgabe des heutigen oder nächsten Jahreszeitenfests.");  // ↳ Nennt den Inhalt vor dem Klick.
        TabButton(Left+178,222,169,34,$"Festbuch   {festLines.Count}",()=>festBook=true,festBook,size:15,control:"Fest Festbuch",  // ↳ Zweiter Reiter mit Zähler, rechte Hälfte.
            advice:"Alle Feste, bei denen der Hof mitgemacht hat.");  // ↳ Nennt den Inhalt vor dem Klick.
        var shown=V.FestToday??V.FestNext;  // ↳ Heutiges oder nächstes Fest mit Aufgabe.
        if(festBook)FestBookPage();  // ↳ Liste der Teilnahmen.
        else FestTodayPage(shown);  // ↳ Aufgabe mit Mitmachen.
        LinkButton(Left,676,170,34,"Zum Dorfkalender",()=>App.Open("events"),size:15,control:"Zum Dorfkalender",advice:"Feste, Markttage und Besuche im Dorf");  // ↳ Rückweg zum Dorfleben.
        if(shown is var (_,t)&&t.Person<S.People.Count)  // ↳ Weg zur Freundschaft mit dem ausrufenden Haushalt.
            LinkButton(Left+177,676,170,34,"Zu "+V.FestText(t,"{wer}"),()=>OpenFriend(t.Person),size:15,control:"Fest Freundschaft",  // ↳ Rechts daneben bis zum Rand.
                advice:"Freunde im Dorf: Plaudern und Geschenke. Mitmachen bringt Freundschaft mit diesem Haushalt.",across:true);  // ↳ Nennt den Zweck vor dem Klick, ↗ hinüber.
    }  // ↳ Ende von FestWindow

    // Reiter „Heute“: Fest, Aufgabe, Ausruf, Bedarf, Wirkung und die Schaltfläche „Mitmachen“ oder der Dank.
    void FestTodayPage((ValleyEventDate Feast,FestTask Task)? shown){  // ↳ Aufruf aus FestWindow.
        if(shown is not var (e,t)){  // ↳ Kein Fest im Kalender, etwa am letzten Tag vor dem Wechsel.
            Hint(festQuote?.Problem??"Heute ist kein Fest im Dorf.",Left,276,Span,Ink,17,23);  // ↳ Satz des Kerns.
            return;  // ↳ Nichts weiter zu zeigen.
        }  // ↳ Ende von Bedingung shown is not var (e,t)
        bool today=e.Start==F.Day;  // ↳ Heute ist das Fest.
        T(FestHead(e,today),Left,286,Span-118,15,Sub);  // ↳ Fest und Zeit, rechts daneben „Zeigen“.
        Button(Left+Span-112,268,112,34,"Zeigen",()=>App.Focus(V.EventSite(e)),size:16,control:"Fest zeigen",advice:$"Zeigt den {e.Spec.Spot} mit dem Festplatz vor dem Fachmarkt.");  // ↳ Führt die Kamera zum Festplatz, das Fenster bleibt offen.
        T(t.Name,Left,322,Span,26,Ink,false,true);  // ↳ Name der Aufgabe über die ganze Breite.
        T($"{e.Spec.Spot}   ·   Aufruf von {V.FestText(t,"{wer}")}",Left,350,Span,15,Ink);  // ↳ Ort und Haushalt.
        Paragraph(V.FestText(t,t.Call),Left,374,Span,Ink,2,15,20);  // ↳ Aufruf in höchstens zwei Zeilen.
        DrawLine(new(Left,414),new(Left+Span,414),Line,1);  // ↳ Trennt den Aufruf vom Bedarf.
        T("Was die Aufgabe braucht",Left,432,Span,15,Sub);  // ↳ Überschrift.
        Paragraph(t.Need,Left,456,Span,Ink,2,16,20);  // ↳ Ware und Menge aus dem Hoflager, mehrere Waren in zwei Zeilen.
        int y=460+20*Math.Min(2,Rows(t.Need,Span,16).Count);  // ↳ Die folgenden Zeilen rücken bei einem zweizeiligen Bedarf nach unten.
        T($"Im Hoflager frei: {festFree}   ·   {t.Minutes} Minuten am Festplatz",Left,y,Span,14,festFree>=t.Count?Fade:Ochre);  // ↳ Freie Menge, knapp in Ocker.
        Paragraph(FestGain(t),Left,y+22,Span,Green,2,14,18);  // ↳ Wirkung ohne Geld.
        if(today&&V.FestJoinOn(F.Day) is {} done){  // ↳ Heute schon mitgemacht.
            var line=festLines.FirstOrDefault(l=>l.Day==done.Day);  // ↳ Eintrag in der Hofchronik.
            T("Mitgemacht",Left,y+72,Span,17,Green,false,true);  // ↳ Klare Rückmeldung.
            if(line!=null)Paragraph(line.Text,Left,y+96,Span,Ink,4,14,18);  // ↳ Ware, Güte, Gewicht und Dank in höchstens vier Zeilen.
            return;  // ↳ Keine Schaltfläche mehr.
        }  // ↳ Ende von Bedingung today&&V.FestJoinOn(F.Day) is {} done
        var quote=festQuote;  // ↳ Vorschau von heute.
        string give=today&&quote is {Pick.Count:>0} q?"Du gibst: "+Valley.FestWares(q.Pick):"";  // ↳ Die Ware, die das Mitmachen nehmen würde.
        if(give!="")Paragraph(give,Left,y+66,Span,Ink,3,14,18);  // ↳ Vor dem Klick sichtbar, in höchstens drei Zeilen über der Schaltfläche.
        string? why=!today?$"{e.Name} ist erst {EventWhen(e.Start)}.":quote is {Ok:true}?null:quote?.Problem??"Heute ist kein Fest im Dorf.";  // ↳ Sperrgrund aus dem Kern.
        Button(Left,620,Span,40,"Mitmachen",()=>{if(App.Act(V.JoinFest(),true)){App.Open("");View.Track(V.Player);}},blocked:why,primary:true,size:17,control:"Fest Mitmachen",  // ↳ Haupthandlung, danach folgt die Kamera der Hofperson zum Festplatz wie beim Räuchern.
            advice:$"Die Hofperson geht zum Festplatz und arbeitet dort {t.Minutes} Minuten. Die Ware verlässt das Hoflager erst dort.");  // ↳ Was der Klick auslöst.
    }  // ↳ Ende von FestTodayPage

    // Kopfzeile über der Aufgabe neben „Zeigen“: „Frühlingsfest   ·   14 bis 20 Uhr“ am Festtag, sonst „Frühlingsfest morgen“.
    internal string FestHead(ValleyEventDate e,bool today)=>today?$"{e.Name}   ·   {EventHours(e.Spec)}":$"{e.Name} {EventWhen(e.Start)}";  // ↳ Für Fenster und Probe.
    // Wirkung einer Aufgabe in Worten, für das Fenster und die Probe der Zeilenlänge.
    internal string FestGain(FestTask t)=>$"+{t.Friendship} Freundschaft mit {V.FestText(t,"{wer}")}, +{t.Share} mit den drei anderen Haushalten, +{FestTasks.GradeBonus} je Gütestufe. Kein Geld.";  // ↳ Punkte aus der Tabelle.

    // Reiter „Festbuch“: die letzten Teilnahmen mit Tag, Aufgabe, Ware und Dank, die übrigen in der Hofchronik.
    // Zeile unter dem Titel im Festbuch, etwa „Tag 7   ·   2 × Schnittlauch … · Dein Kranz hängt jetzt am Maibaum.“
    internal static string FestBookText(ChronicleLine line)=>$"Tag {line.Day}   ·   {line.Text}";  // ↳ Für Fenster und Probe.
    void FestBookPage(){  // ↳ Aufruf aus FestWindow.
        if(festLines.Count==0){  // ↳ Noch keine Teilnahme.
            T("Noch keine Teilnahme",Left,272,Span,15,Sub);  // ↳ Klare Auskunft.
            Paragraph("An jedem Jahreszeitenfest ruft ein Haushalt eine kleine Aufgabe aus. Machst du mit, steht sie hier und in der Hofchronik.",Left,300,Span,Fade,4,15,20);  // ↳ Erklärt den Weg dorthin.
            return;  // ↳ Nichts weiter zu zeigen.
        }  // ↳ Ende von Bedingung festLines.Count==0
        T(festLines.Count==1?"Ein Fest mitgefeiert":$"{festLines.Count} Feste mitgefeiert",Left,272,Span,15,Sub);  // ↳ Zähler über der Liste.
        int y=298;  // ↳ Erste Zeile.
        foreach(var line in festLines.Take(FestBookRowsShown)){  // ↳ Neueste zuerst.
            T(line.Title,Left,y,Span,16,Ink,false,true);  // ↳ Aufgabe und Fest über die ganze Breite.
            Paragraph(FestBookText(line),Left,y+20,Span,Fade,3,13,17);  // ↳ Tag, Ware, Güte, Gewicht und Dank in höchstens drei Zeilen.
            y+=76;  // ↳ Nächste Teilnahme.
        }  // ↳ Ende von Schleife über festLines
        if(festLines.Count>FestBookRowsShown)  // ↳ Ältere Teilnahmen.
            LinkButton(Left,y,LinkFit("Ältere in der Hofchronik",14),27,"Ältere in der Hofchronik",()=>OpenChronicle(),size:14,control:"Fest Hofchronik",advice:"Alle Teilnahmen stehen in der Hofchronik.");  // ↳ Weg zu allen Einträgen.
    }  // ↳ Ende von FestBookPage
}  // ↳ Ende von Hud
