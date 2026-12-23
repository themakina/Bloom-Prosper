using Godot;  // ↳ Nutzt Farben, Zeichenflächen und den Bildzähler von Godot.
namespace Tal;  // ↳ Ordnet das Fenster dem Tal zu.

// BP-094.14 · Seitenfenster „Talgeschichte“: zwölf Kapitel für die ersten drei Hofjahre und je vier für das vierte,
// fünfte und sechste Jahr (BP-094.17, BP-094.18, BP-094.22), je Kapitel ein Brief aus dem Dorf und drei Anliegen. Die Übersicht zeigt je
// Abschnitt eine Seite, zwei Pfeile blättern zwischen ihnen. Das Fenster rechnet nichts selbst. Kapitel, Fortschritt,
// Fristen und Texte stammen aus TalCore/Storybook.cs. Einstiege: Hofpost (Brief, Dank, Kapitelende), Hofchronik, das
// angeheftete Vorhaben, die Vorhabenauswahl und die Hofsuche. Überspringen und Wiederaufnehmen sind die einzigen
// Handlungen am Hof. Anheften ändert nur die Hilfeeinstellung. „Zeigen“ führt von einem offenen Anliegen über denselben
// Weg wie die Möglichkeiten am Hof zur passenden Arbeit und bucht dabei nichts.
public partial class Hud  // ↳ Ergänzt die Bedienung um die Talgeschichte.
{  // ↳ Beginn von Hud
    const int StoryLetterRows=7,StoryTaskRows=2,StoryIntroRows=4,StoryRowStep=84,StoryListStep=26;  // ↳ Zeilen für Brief, Aufgabe und Einleitung, Abstand der Anliegen und der Kapitelliste.
    // Einleitung der Übersicht: Ablauf, Belohnung und Freiheit in drei Sätzen.
    internal const string StoryIntro="Jede Jahreszeit bittet dich jemand aus dem Dorf in einem Brief um drei Dinge. Erfüllte Anliegen bringen Ansehen in der Wertung Nachbarschaft. Überspringen kostet nichts.";  // ↳ Höchstens vier Zeilen.
    // Gezeigtes Kapitel je Hof. 0 ist die Übersicht aller Kapitel.
    (Valley? World,int Chapter) storyPage;  // ↳ Ein anderer Hof beginnt neu.
    // Gemerkte Ansicht: Kapitel und Texte entstehen nur bei neuem Hof, neuer Seite, neuem Hofstand oder neuem Tag und
    // sonst alle zwanzig Bilder. So folgt der Fortschritt der Arbeit auf dem Hof, ohne in jedem Bild neu zu rechnen.
    (Valley? World,int Page,int Arc,int Revision,int Day,ulong Tick) storyKey;  // ↳ Stand, zu dem die gemerkten Texte gehören.
    // Abschnitt der Übersicht: 0 für die ersten drei Jahre, danach eines je späterem Jahr, -1 folgt dem offenen oder letzten Kapitel.
    int storyArc=-1;  // ↳ Die Pfeile der Übersicht setzen ihn, jeder andere Weg zur Übersicht beginnt beim laufenden Abschnitt.
    internal int StoryArc=>storyArc>=0?storyArc:StoryCatalogue.ArcOf(Math.Max(1,V.StoryOpened));  // ↳ Für Fenster und Proben: der gezeigte Abschnitt.
    StoryChapterView? storyView;  // ↳ Gemerktes Kapitel oder null für die Übersicht.
    string storyTop="",storyStatus="",storyNext="";  // ↳ Kopfzeile, Stand des Kapitels und Sperrgrund für das Weiterblättern.
    string[] storyTasks=[],storyRows=[],storyWays=[];  // ↳ Aufgaben mit Person, Stand je Kapitel der Übersicht und Erklärung der Wege.
    internal int StoryPage=>storyPage.World==V?storyPage.Chapter:-1;  // ↳ Für die Proben: das gezeigte Kapitel dieses Hofs.
    // Für die Proben: Zeilen und Breite eines Textes in der Leseschrift bei normaler Größe, wie das Fenster sie setzt.
    internal int StoryRows(string text,float width,int size)=>Wrapped(text,width,size,99);  // ↳ Dieselbe Umbruchregel wie Paragraph.
    internal float StoryWidth(string text,int size,bool serif=false)=>(serif?display:Body).GetStringSize(text,fontSize:size).X;  // ↳ Misst wie T bei normaler Schrift.
    // Für die Proben: Kopf, Titel, Text und Zeile einer Meldung, wie die Karte der Hofpost sie zeigt.
    internal (string Head,string Title,string Body,string Line) StoryCard(Bulletin note){  // ↳ Dieselben Wege wie BulletinCard.
        var entry=HonourNote(note);var (body,line)=HonourCard(entry);  // ↳ Kopf und Titel, dann Text und Zeile.
        return (entry.Head,entry.Title,body,line);  // ↳ Alles, was die Karte setzt.
    }  // ↳ Ende von StoryCard

    // Öffnet die Talgeschichte. Ohne Angabe erscheint das offene oder zuletzt erzählte Kapitel, vor dem ersten die Übersicht.
    internal void OpenStory(int chapter=-1){  // ↳ Einstieg aus Hofpost, Chronik, Vorhaben und Suche.
        storyPage=(V,chapter==StoryMasterPage?StoryMasterPage:chapter<0?V.StoryOpened:Math.Clamp(chapter,0,V.StoryOpened));storyArc=-1;  // ↳ Nur begonnene Kapitel oder die Seite Meisterbrief, die Übersicht beim laufenden Abschnitt.
        App.Open("story");  // ↳ Öffnet das Seitenfenster.
    }  // ↳ Ende von OpenStory
    // Kapitel zu einer Meldung der Talgeschichte: Brief über den Kapiteltitel, Kapitelende über die Nummer, Dank über das
    // Anliegen. Titel von Kapiteln und Anliegen sind im Katalog eindeutig. Der Abschluss der Geschichte führt zur Übersicht,
    // jeder Brief des Dorfrats zur Seite Meisterbrief. Mit einem Hof zählt die Stelle in seiner Folge (BP-094.19), ohne
    // Hof die Nummer im Katalog.
    internal static int StoryNoteChapter(Bulletin note,Valley? v=null){  // ↳ Liefert die Stelle des Kapitels, 0 für die Übersicht oder die Seite Meisterbrief.
        int Place(int number)=>v?.StoryPlace(number)??number;  // ↳ Katalognummer zur Stelle in der erzählten Folge.
        var part=note.Text.Split(" · ",3);  // ↳ Kopf, Titel und Text wie bei allen Meldungen der Chronik.
        if(part.Length<3)return 0;  // ↳ Eine fremde Form führt zur Übersicht.
        if(part[0]=="Meisterbrief")return StoryMasterPage;  // ↳ Ankündigung, Zwischenzeugnis, Prüfung und verdienter Brief (BP-094.15).
        if(part[0]=="Anliegen erfüllt")return StoryCatalogue.ById.Values.FirstOrDefault(p=>p.Title==part[1]) is {} plea?Place(plea.Chapter):0;  // ↳ Dank für ein Anliegen, an der Stelle seines Kapitels.
        if(StoryCatalogue.Chapters.FirstOrDefault(c=>c.Title==part[1]) is {} chapter)return Place(chapter.Number);  // ↳ Brief eines Kapitels an seiner Stelle.
        return part[1].Split(' ') is ["Kapitel",var number,"abgeschlossen"]&&int.TryParse(number,out int k)?k:0;  // ↳ Ende eines Kapitels.
    }  // ↳ Ende von StoryNoteChapter

    // Liest Kapitel und Texte neu, sobald sich Hof, Seite, Hofstand oder Tag ändern, sonst alle zwanzig Bilder.
    void StoryRefresh(int page){  // ↳ Hält Texte und Listen aus dem Zeichenweg heraus.
        var key=((Valley?)V,page,StoryArc,V.Revision,F.Day,Engine.GetProcessFrames()/20);  // ↳ Stand dieses Bildes, auch der Abschnitt der Übersicht.
        if(storyKey==key)return;  // ↳ Alles ist schon gemerkt.
        storyKey=key;storyView=V.StoryChapter(page);  // ↳ Kapitel aus dem Kern oder null für die Übersicht.
        int count=StoryCatalogue.Chapters.Count;  // ↳ Alle Kapitel im Katalog, seit BP-094.22 vierundzwanzig.
        if(storyView is {} c){  // ↳ Ein begonnenes Kapitel.
            storyTop=$"Kapitel {page} von {count}";  // ↳ Kopfzeile über dem Titel.
            int left=c.Until-F.Day+1;  // ↳ Verbleibende Tage einschließlich heute.
            string when=c.Open?left>1?$"noch {left} Tage":"heute letzter Tag":c.Closed-1>c.Opened?$"Tag {c.Opened} bis {c.Closed-1}":$"Tag {c.Opened}";  // ↳ Frist des offenen oder Zeitraum des abgeschlossenen Kapitels.
            storyStatus=$"{c.Fulfilled} von {c.Pleas.Length} erfüllt   ·   {when}";  // ↳ Stand und Frist.
            storyTasks=[..c.Pleas.Select(p=>$"{p.Name}: {p.Task}")];  // ↳ Wer was braucht.
            var tips=V.Possibilities().ToDictionary(o=>o.Key);  // ↳ Einträge der Möglichkeiten am Hof nach heutigem Stand.
            storyWays=[..c.Pleas.Select(p=>StoryWayAdvice(p.Def,tips))];  // ↳ Ziel und Sperrgrund je Anliegen für den Hinweis.
            storyNext=page<V.StoryOpened?"":page==count?"Das ist das letzte Kapitel.":  // ↳ Weiterblättern nur zu begonnenen Kapiteln.
                V.StoryWaiting() is {Length:>0} wait?wait:$"Kapitel {page+1} beginnt, wenn dieses endet.";  // ↳ Nennt, wann es weitergeht.
        }else if(page==StoryMasterPage)StoryMasterRefresh();  // ↳ Die Seite Meisterbrief.
        else{  // ↳ Die Übersicht.
            var (first,last)=StoryCatalogue.ArcChapters(StoryArc);  // ↳ Kapitel des gezeigten Abschnitts.
            storyTop=StoryCatalogue.Arcs[StoryArc];  // ↳ Kopfzeile der Übersicht: „Drei Jahre im Tal“ oder „Das vierte Jahr“.
            storyRows=[..StoryCatalogue.Chapters.Skip(first-1).Take(last-first+1).Select(d=>V.StoryChapter(d.Number) is not {} s?"folgt":s.Open?"läuft":$"{s.Fulfilled} von {s.Pleas.Length}")];  // ↳ Stand je Kapitel des Abschnitts.
            storyNext=V.StoryWaiting();  // ↳ Wann das nächste Kapitel beginnt.
        }  // ↳ Ende der Übersicht.
    }  // ↳ Ende von StoryRefresh

    // Erklärt den Weg eines Anliegens: Ziel unter den Möglichkeiten am Hof, dessen Schaltfläche und ein Sperrgrund.
    static string StoryWayAdvice(PleaDef d,Dictionary<string,Opportunity> tips)=>d.Measure is "teilnahme" or "medaille"?  // ↳ Dorfschau und Medaille.
        StoryShowAdvice:StoryTipAdvice(StoryCatalogue.Way(d),tips);  // ↳ Sonst der Eintrag zum Maß.
    const string StoryShowAdvice="Öffnet die Dorfschau in der Hofchronik.";  // ↳ Hinweis der Wege zur Dorfschau, auch beim Meisterbrief.
    // Hinweis zu einem Eintrag unter „Möglichkeiten am Hof“ für Anliegen und Bedingungen des Meisterbriefs.
    static string StoryTipAdvice(string key,Dictionary<string,Opportunity> tips)=>tips.TryGetValue(key,out var o)?  // ↳ Eintrag nach heutigem Stand.
        $"Zeigt „{o.Title}“ ({o.Link}).{(o.Block.Length>0?" "+o.Block:"")}":"Öffnet die Möglichkeiten am Hof.";  // ↳ Nennt einen Sperrgrund, ohne den Weg zu sperren.
    // Folgt dem Weg eines Anliegens. Die Dorfschau liegt in der Hofchronik, alles andere öffnet Launch wie die Möglichkeiten.
    internal void StoryWay(PleaDef d){  // ↳ Bucht nichts und verändert nur Fenster, Werkzeug und Blick.
        if(d.Measure is "teilnahme" or "medaille"){OpenChronicle(ShowTab);return;}  // ↳ Seite Dorfschau.
        Launch(StoryCatalogue.Way(d));  // ↳ Derselbe Weg wie unter „Möglichkeiten am Hof“, Launch prüft den Eintrag neu.
    }  // ↳ Ende von StoryWay

    void StoryPanel(){  // ↳ Zeichnet das Seitenfenster.
        if(storyPage.World!=V){storyPage=(V,V.StoryOpened);storyArc=-1;}  // ↳ Ein anderer Hof beginnt beim offenen oder letzten Kapitel und dessen Abschnitt.
        int page=storyPage.Chapter==StoryMasterPage?StoryMasterPage:Math.Clamp(storyPage.Chapter,0,V.StoryOpened);  // ↳ Nur begonnene Kapitel oder die Seite Meisterbrief.
        StoryRefresh(page);  // ↳ Texte zum heutigen Stand.
        Side(storyTop,"Talgeschichte",630);  // ↳ Rahmen mit Titel und Schließen, endet über der Werkzeugleiste.
        if(storyView is {} c)StoryChapterPage(c);else if(page==StoryMasterPage)StoryMaster();else StoryList();  // ↳ Ein Kapitel, der Meisterbrief oder die Übersicht.
        // Fußzeile: Verweis, Umschalter und Verweis. Jeder Verweis behält seinen Pfeil, der Umschalter seinen Schieber (BP-105.04).
        if(page!=0)LinkButton(Left,702,117,36,"Übersicht",()=>{storyArc=page<StoryMasterPage?StoryCatalogue.ArcOf(page):-1;storyPage=(V,0);},size:15,control:"Alle Kapitel",advice:"Alle Kapitel dieses Abschnitts mit ihrem Stand.");  // ↳ Weg zur Übersicht beim Abschnitt des gezeigten Kapitels.
        else LinkButton(Left,702,117,36,"Meisterbrief",()=>storyPage=(V,StoryMasterPage),size:15,control:"Meisterbrief öffnen",advice:V.MasterSchedule());  // ↳ Von der Übersicht zum Ziel nach drei Jahren, vorher fehlten 17 Punkte für den Pfeil.
        bool pinned=V.HelpState.Goal=="story";  // ↳ Die Geschichte ist das angeheftete Vorhaben.
        SwitchButton(Left+120,702,116,36,"Anheften",()=>Prefs(V.HelpState with{Goal=pinned?null:"story",GoalHidden=false}),  // ↳ Heftet an oder löst, ohne den Hof zu verändern.
            blocked:!V.StoryOn?V.StoryWaiting():pinned||!V.StoryFinished?null:"Alle Kapitel sind erzählt.",on:pinned,size:15,control:"Talgeschichte anheften",  // ↳ Ohne Geschichte oder nach dem letzten Kapitel gibt es nichts anzuheften.
            advice:pinned?"Löst das Vorhaben. Die Geschichte läuft weiter.":"Zeigt den Stand der Geschichte oben als Vorhaben.");  // ↳ Erklärt die Wirkung.
        LinkButton(Left+238,702,109,36,"Hofchronik",()=>OpenChronicle(),size:15,control:"Hofchronik öffnen",advice:"Abgeschlossene Kapitel und die Wertung Nachbarschaft.");  // ↳ Weg zur Chronik.
    }  // ↳ Ende von StoryPanel

    void StoryChapterPage(StoryChapterView c){  // ↳ Brief und Anliegen eines Kapitels.
        int n=c.Place;  // ↳ Stelle des Kapitels in der erzählten Folge, zum Blättern.
        T(c.Def.Title,Left,238,262,20,Ink,false,true);  // ↳ Titel des Kapitels neben den Pfeilen.
        Button(Left+269,223,36,30,"‹",()=>storyPage=(V,n-1),blocked:n>1?null:"Das ist das erste Kapitel.",control:"Voriges Kapitel");  // ↳ Blättert zurück.
        Button(Left+311,223,36,30,"›",()=>storyPage=(V,n+1),blocked:storyNext==""?null:storyNext,control:"Nächstes Kapitel");  // ↳ Blättert zu einem begonnenen Kapitel vor.
        T($"Brief von {c.Sender}   ·   {c.Role}",Left,266,Span,15,Sub);  // ↳ Absender und Rolle im Dorf.
        Paragraph(c.Letter,Left,290,Span,Ink,StoryLetterRows,14,18,grow:true);  // ↳ Der Brief in höchstens sieben Zeilen. Der Platz bis zur Linie bleibt frei, bei großer Schrift darf er wachsen.
        DrawLine(new(Left,412),new(Left+Span,412),Line,1);  // ↳ Trennt Brief und Anliegen.
        T("ANLIEGEN",Left,430,90,14,Green);  // ↳ Überschrift der Anliegen.
        T(storyStatus,Left+90,430,Span-90,14,Sub,false,false,true);  // ↳ Stand und Frist rechtsbündig.
        for(int i=0;i<c.Pleas.Length;i++){  // ↳ Die drei Anliegen des Kapitels.
            var p=c.Pleas[i];int r=450+i*StoryRowStep;  // ↳ Anliegen und Oberkante seiner Zeile.
            T(p.Def.Title,Left,r+13,220,17,p.Open||p.Done>0?Ink:Fade,false,true);  // ↳ Titel, matt bei übersprungenen Anliegen.
            if(p.Done>0)T($"Erfüllt · Tag {p.Done}",Left+224,r+13,123,14,Green,false,false,true);  // ↳ Erfüllt mit Tag.
            else if(!c.Open)T("Nicht erfüllt",Left+224,r+13,123,14,Fade,false,false,true);  // ↳ Liegen geblieben, ohne Folgen.
            else{  // ↳ Im offenen Kapitel lässt sich das Anliegen überspringen oder wieder aufnehmen.
                string id=p.Def.Id;bool aside=p.Aside;  // ↳ Kennung und heutige Wahl für die Handlung.
                Button(Left+237,r,110,26,aside?"Aufnehmen":"Überspringen",()=>App.Act(V.SetPleaAside(id,!aside),true),size:14,  // ↳ Bucht nichts, ändert nur die Wahl im Kapitel.
                    control:(aside?"Wieder aufnehmen ":"Überspringen ")+p.Def.Title,  // ↳ Eindeutiger Name je Anliegen.
                    advice:aside?"Das Anliegen zählt wieder bis zum Ende des Kapitels.":"Kostet nichts. Bis zum Ende des Kapitels kannst du es wieder aufnehmen.");  // ↳ Erklärt die Wirkung.
            }  // ↳ Ende der Handlung.
            Paragraph(storyTasks[i],Left,r+37,Span,p.Open?Sub:Fade,StoryTaskRows,14,17);  // ↳ Wer was braucht, höchstens zwei Zeilen.
            Meter(Left,r+67,92,p.Share,p.Done>0?Green:p.Aside?Fade:Ochre);  // ↳ Fortschritt seit Kapitelbeginn.
            T(p.Amount,Left+98,r+70,172,14,p.Open?Ink:Fade,false,false,true);  // ↳ Stand in Stück oder Euro, auch vierstellige Beträge.
            if(c.Open&&p.Done==0&&!p.Aside){var d=p.Def;  // ↳ Nur ein offenes, nicht übersprungenes Anliegen hat einen Weg.
                LinkButton(Left+275,r+60,72,22,"Zeigen",()=>StoryWay(d),size:14,control:"Weg zu "+d.Title,advice:storyWays[i]);}  // ↳ Weg zur passenden Arbeit.
        }  // ↳ Ende der Anliegen.
    }  // ↳ Ende von StoryChapterPage

    // Hinweis zu einem Abschnitt der Übersicht, etwa „Kapitel 13 bis 16: Das vierte Jahr.“ Vor dem ersten und hinter dem
    // letzten Abschnitt nennt er den Grund der Sperre.
    internal static string StoryArcAdvice(int arc){  // ↳ Für Pfeile und Proben.
        if(arc<0)return "Das sind die ersten Kapitel.";if(arc>=StoryCatalogue.Arcs.Length)return "Weitere Kapitel gibt es noch nicht.";  // ↳ Rand der Übersicht.
        var (first,last)=StoryCatalogue.ArcChapters(arc);return $"Kapitel {first} bis {last}: {StoryCatalogue.Arcs[arc]}.";  // ↳ Kapitel und Name des Abschnitts.
    }  // ↳ Ende von StoryArcAdvice
    void StoryList(){  // ↳ Alle Kapitel eines Abschnitts mit ihrem Stand.
        int arc=StoryArc;var (first,last)=StoryCatalogue.ArcChapters(arc);  // ↳ Gezeigter Abschnitt und seine Kapitel.
        T($"Kapitel {first} bis {last}",Left,238,262,19,Ink,false,true);  // ↳ Überschrift der Übersicht neben den Pfeilen.
        Button(Left+269,223,36,30,"‹",()=>storyArc=arc-1,blocked:arc>0?null:StoryArcAdvice(-1),control:"Frühere Kapitel",  // ↳ Blättert einen Abschnitt zurück.
            advice:StoryArcAdvice(arc-1));  // ↳ Nennt Kapitel und Namen des Ziels.
        Button(Left+311,223,36,30,"›",()=>storyArc=arc+1,blocked:arc<StoryCatalogue.Arcs.Length-1?null:StoryArcAdvice(StoryCatalogue.Arcs.Length),control:"Spätere Kapitel",  // ↳ Blättert einen Abschnitt weiter.
            advice:StoryArcAdvice(arc+1));  // ↳ Nennt Kapitel und Namen des Ziels.
        Paragraph(StoryIntro,Left,266,Span,Sub,StoryIntroRows,14,18);  // ↳ Ablauf und Belohnung.
        if(storyNext!="")Paragraph(storyNext,Left,346,Span,Ochre,2,14,18);  // ↳ Wann es weitergeht.
        for(int i=0;i<storyRows.Length&&first+i<=last;i++){  // ↳ Eine Zeile je Kapitel des Abschnitts.
            int n=first+i,y=392+i*StoryListStep,k=n;bool begun=n<=V.StoryOpened;  // ↳ Nummer, Lage, Nummer für die Handlung und Stand.
            T(n.ToString(),Left,y,22,14,Sub);  // ↳ Nummer des Kapitels.
            T(StoryListTitle(n),Left+24,y,196,15,begun?Ink:Fade);  // ↳ Titel des erzählten oder voraussichtlichen Kapitels an dieser Stelle, matt vor dem Beginn.
            T(storyRows[i],Left+222,y,56,14,storyRows[i]=="läuft"?Ochre:Sub,false,false,true);  // ↳ Stand des Kapitels.
            if(begun)LinkButton(Left+283,y-11,64,22,"Lesen",()=>storyPage=(V,k),size:14,control:$"Kapitel {n} lesen");  // ↳ Öffnet das Kapitel.
        }  // ↳ Ende der Kapitel.
    }  // ↳ Ende von StoryList
    // Titel je Stelle für die Übersicht (BP-094.19): erzählte Kapitel und die voraussichtliche Folge nach heutigem Stand
    // des Hofs. Neu gelesen, sobald sich Hof, Stand oder Tag ändern, nicht in jedem Bild.
    (Valley? World,int Revision,int Day) storyTitleKey;  // ↳ Stand der gemerkten Titel.
    string[] storyTitles=[];  // ↳ Titel je Stelle.
    internal string StoryListTitle(int place){  // ↳ Titel einer Stelle der Übersicht, auch für die Proben.
        var key=((Valley?)V,V.Revision,F.Day);  // ↳ Stand dieses Bildes.
        if(storyTitleKey!=key){storyTitleKey=key;storyTitles=V.StoryTitles();}  // ↳ Liest die Folge einmal je Stand.
        return place>=1&&place<=storyTitles.Length?storyTitles[place-1]:"";  // ↳ Titel oder leer außerhalb der Geschichte.
    }  // ↳ Ende von StoryListTitle
}  // ↳ Ende von Hud
