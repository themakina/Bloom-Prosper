using Godot;  // ↳ Nutzt das Suchfeld von Godot.
using Bloom;  // ↳ Nutzt Euro für Geldbeträge in den Aufgaben.
namespace Tal;  // ↳ Ordnet die Probe dem Tal zu.

public partial class Main  // ↳ Ergänzt die Clientproben um die Talgeschichte.
{  // ↳ Beginn von Main
    // Talgeschichte (BP-094.14). Geprüft werden die Texte aller Kapitel und Anliegen in Fenster und Hofpostkarte, auch mit
    // langem Hofnamen und den Mengen der längsten Jahreszeit, der Weg aus der Hofchronik vor dem ersten Kapitel, der Brief
    // am Morgen nach dem laufenden Hof mit angeheftetem Vorhaben, die Wege aus Hofpost, Vorhabenauswahl und Hofsuche,
    // Blättern und Übersicht, die Wege „Zeigen“ zu Verkauf, Ernte, Dorfanfragen und Dorfschau ohne Buchung,
    // Überspringen und Wiederaufnehmen, ein erfülltes Anliegen mit Dank, Lösen und Anheften, der
    // Weg zur Hofchronik, das Kapitelende nach einer Jahreszeit mit dem Brief des zweiten Kapitels und die Regeln für
    // Bedienelemente. Ansehen und Blättern ändern den Spielstand nicht. Dazu der Meisterbrief (BP-094.15): Texte der Seite
    // mit Grenzwerten, Ankündigung auf der Karte, Wege aus Hofpost und Übersicht, Wahl der Frist ohne Buchung. Seit dem
    // vierten Jahr (BP-094.17) zeigt die Übersicht Abschnitte, die Pfeile blättern zwischen ihnen und nennen ihr Ziel. Das
    // fünfte Jahr (BP-094.18) bringt den dritten Abschnitt und Wege zu Orten der Region und zu den Freunden im Dorf, das
    // sechste (BP-094.22) den vierten Abschnitt und den Weg zur Planung der Gartenterrasse.
    IEnumerable<int> StoryChecks(){  // ↳ Liefert die Bildschritte der Probe.
        phase="Talgeschichte";  // ↳ Benennt Fehlermeldungen dieser Probe.
        var farm=Valley.Create(263);farm.BeginStory();LoadWorld(farm);Open("");yield return 0;  // ↳ Neuer Hof, der die Geschichte erzählt.
        int issues=Ui.FaceIssues.Count,regions=0;  // ↳ Befunde der Bedienregeln vor dieser Probe und geprüfte Flächen.
        var untouched=ValleyStore.Encode(V);  // ↳ Spielstand vor dem Ansehen.
        const float span=347;  // ↳ Breite der Seitenkarte wie Span im Fenster.
        void Fits(string text,int size,float width,string where,bool serif=false)=>  // ↳ Misst einen Text in der Schrift des Fensters.
            Must(Ui.StoryWidth(text,size,serif)<=width,$"Text passt nicht · {where} · {text} · {Ui.StoryWidth(text,size,serif):0} von {width:0} Pixeln");  // ↳ Nennt Ort, Text und Breite.

        // Alle Texte des Katalogs mit einem Hofnamen von 22 Zeichen und den Mengen der längsten Jahreszeit.
        const string name="Gemüsehof Sonnenwiesen";  // ↳ Längster erlaubter Hofname aus üblichen Buchstaben.
        int letters=0;  // ↳ Höchste Zeilenzahl eines Briefs.
        foreach(var c in StoryCatalogue.Chapters){  // ↳ Jedes Kapitel.
            letters=Math.Max(letters,Ui.StoryRows(c.Letter.Replace("{spieler}",name).Replace("{dorf}",V.S.Village),span,14));  // ↳ Zeilen des Briefs im Fenster.
            Fits(c.Title,20,262,"Kapiteltitel",true);Fits(c.Title,21,325,"Kartentitel",true);Fits(c.Title,15,196,"Übersicht");  // ↳ Titel im Fenster, auf der Karte und in der Liste.
            Fits($"Brief von {V.StoryPerson(c.Sender)}   ·   {Valley.StoryRole(c.Sender)}",15,span,"Absender");  // ↳ Absenderzeile.
            foreach(var p in c.Pleas){  // ↳ Jedes Anliegen.
                decimal most=StoryCatalogue.Scaled(p,StoryCatalogue.Longest);  // ↳ Größte Menge bei langer Jahreszeit.
                string amount=p.Money?Euro.Show(most):most.ToString("0",System.Globalization.CultureInfo.InvariantCulture);  // ↳ Menge wie im Spiel.
                string person=V.StoryPerson(p.Person);  // ↳ Name im Spiel.
                Must(Ui.StoryRows($"{person}: {p.Task.Replace("{n}",amount).Replace("{name}",person)}",span,14)<=2,$"Aufgabe zu lang · {p.Id}");  // ↳ Höchstens zwei Zeilen.
                Fits(p.Title,17,220,"Anliegen",true);Fits(p.Title,21,325,"Kartentitel",true);Fits($"{amount} von {amount}",14,172,"Stand");  // ↳ Titel, Karte und Stand zwischen Leiste und „Zeigen“.
            }  // ↳ Ende der Anliegen.
        }  // ↳ Ende der Kapitel.
        Must(letters<=7,$"Brief mit {letters} Zeilen");  // ↳ Jeder Brief passt in sieben Zeilen.
        Must(Ui.StoryRows(Hud.StoryIntro,span,14)<=4,"Einleitung der Übersicht");  // ↳ Die Einleitung passt in vier Zeilen.
        foreach(var wait in new[]{"Kapitel 1 beginnt am Morgen nach dem Hofaufbau.",  // ↳ Längste Wartetexte.
            "Kapitel 12 beginnt im Frühling von Jahr 3.","Kapitel 13 beginnt im Frühling von Jahr 4.","Kapitel 17 beginnt im Frühling von Jahr 5.",  // ↳ Auch der Beginn des vierten und fünften Jahres.
            "Kapitel 21 beginnt im Frühling von Jahr 6.",  // ↳ Und der Beginn des sechsten Jahres (BP-094.22).
            $"Alle {StoryCatalogue.Chapters.Count} Kapitel sind erzählt. Die Hofchronik bewahrt jedes Kapitel."})Must(Ui.StoryRows(wait,span,14)<=2,"Wartetext "+wait);  // ↳ Höchstens zwei Zeilen.
        for(int arc=0;arc<StoryCatalogue.Arcs.Length;arc++){var (from,to)=StoryCatalogue.ArcChapters(arc);Fits($"Kapitel {from} bis {to}",19,262,"Überschrift der Übersicht",true);}  // ↳ Überschrift neben den Pfeilen.
        Fits("3 von 3 erfüllt   ·   heute letzter Tag",14,span-90,"Stand");Fits("3 von 3 erfüllt   ·   Tag 1999 bis 2026",14,span-90,"Zeitraum");  // ↳ Längste Standzeilen.
        Fits("Erfüllt · Tag 2026",14,123,"Erfüllt");Fits("3 von 3",14,56,"Übersicht");  // ↳ Vierstelliger Tag neben dem Titel, Stand in der Liste.
        // Meisterbrief: Einleitung, Fristen, Bedingungen an den Schwellen und mit großen Beträgen, Karte und Hofchronik.
        Must(Ui.StoryRows(Hud.StoryMasterIntro,span,14)<=3,"Einleitung des Meisterbriefs");  // ↳ Höchstens drei Zeilen.
        foreach(var plan in new[]{"Die Prüfung folgt, wenn Kapitel 12 endet, danach jedes Jahr wieder.","Die einzige Prüfung folgt, wenn Kapitel 12 endet.",  // ↳ Alle Fristtexte.
            "Die einzige Prüfung ist vorbei. Dein Hof spielt frei weiter.",$"Ohne Frist: Der Brief kommt am Morgen, nachdem {MasterBook.Pass} Punkte erreicht sind.",  // ↳ Experte und Gemütlich.
            "Die nächste Prüfung folgt am ersten Morgen im Frühling von Jahr 99.","Verdient an Tag 2026 mit 12 von 12 Punkten."})Must(Ui.StoryRows(plan,span,14)<=2,"Frist "+plan);  // ↳ Höchstens zwei Zeilen.
        foreach(var rule in MasterBook.RuleNames)Fits(rule,15,95,"Frist");  // ↳ Stufe auf ihrer Schaltfläche.
        foreach(var rate in new[]{MasterBook.Rate(0,0,0,-12345.67m,0,0),MasterBook.Rate(59,17,0,1999.99m,3,7),MasterBook.Rate(109,26,1,3999.99m,5,11),  // ↳ Leer, knapp unter den Schwellen, große Verluste.
            MasterBook.Rate(MasterBook.RankOne,MasterBook.PleaOne,1,MasterBook.ResultOne,MasterBook.BuildOne,MasterBook.KindsOne),MasterBook.Rate(418,36,2,123456.78m,9,60)})  // ↳ Untere Schwelle und alles erfüllt.
            foreach(var part in rate.Parts){Fits(part.Name,16,Hud.StoryMasterName,"Bedingung",true);Fits($"{part.Now}   ·   {part.Next}",13,span,"Stand der Bedingung");}  // ↳ Name vor Punkten und Weg, Zeile darunter.
        Fits("BEDINGUNGEN",14,Hud.StoryMasterLabel,"Überschrift");Fits("12 von 12 Punkten   ·   verdient ab 7",14,span-Hud.StoryMasterLabel,"Summe");Fits("2 Punkte",14,Hud.StoryMasterPoints,"Punkte");  // ↳ Kopfzeile der Bedingungen, Punkte vor dem Weg.
        Fits($"Heute 12 von {MasterBook.Max} Punkten   ·   verdient ab {MasterBook.Pass}",15,368,"Kartenzeile Meisterbrief");Fits("Meisterbetrieb des Tals   ·   seit Tag 2026",15,368,"Kartenzeile verdient");  // ↳ Zeile der Hofpostkarte.
        foreach(var title in new[]{"Ein Ziel für drei Jahre","Zwischenzeugnis nach Jahr 2","Stand nach Jahr 12","Prüfung nicht bestanden","Meisterbetrieb des Tals"})Fits(title,21,325,"Kartentitel",true);  // ↳ Titel der Briefe auf der Karte.
        Fits("Meisterprüfung nach Jahr 12 nicht bestanden",17,470,"Chroniktitel",true);  // ↳ Titel der Zeile in der Hofchronik.
        Fits($"12 von 12 Punkten · {MasterBook.Summary([2,2,2,2,2,2])}",14,702,"Chronikzeile");  // ↳ Längster Text der Hofchronik.

        // Vor dem ersten Kapitel: Die Hofchronik führt in die Übersicht. Alle Kapitel folgen noch, Anheften ist möglich.
        Open("ledger");yield return 0;Hit("Hofchronik");yield return 0;yield return 0;  // ↳ Hofbuch, dann Hofchronik.
        Must(Ui.HasAction("Talgeschichte")&&Ui.TipFor("Talgeschichte")==V.StoryLine(),"Verweis in der Hofchronik");  // ↳ Der Weg steht neben dem Ansehen.
        Shot("talgeschichte-chronik");  // ↳ Haltepunkt für die Sichtprüfung der Chronik.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Keine Überlagerung in der Chronik.
        Hit("Talgeschichte");yield return 0;yield return 0;  // ↳ Folgt dem Verweis.
        Must(Panel=="story"&&Ui.StoryPage==0&&!Ui.HasAction("Kapitel 1 lesen")&&!Ui.HasAction("Alle Kapitel")&&  // ↳ Übersicht ohne begonnenes Kapitel.
            Ui.HasAction("Talgeschichte anheften")&&Ui.HasAction("Hofchronik öffnen")&&Ui.HasAction("Meisterbrief öffnen"),"Übersicht vor dem ersten Kapitel");  // ↳ Anheften, Rückweg und Meisterbrief stehen offen.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Prüft die Übersicht.
        Open("");yield return 0;  // ↳ Schließt das Fenster.
        Must(ValleyStore.Encode(V).SequenceEqual(untouched),"Ansehen ändert den Hof nicht");  // ↳ Lesen legt nichts an.

        // Der laufende Hof: Am nächsten Morgen beginnt Kapitel 1. Der Brief steht in der Hofpost, das Vorhaben ist angeheftet.
        V.F.Stats["sold"]=Valley.SeasonedSales;  // ↳ Wie nach zwölf verkauften Stück, ohne die Verkäufe nachzuspielen.
        Must(Act(V.Finish()),"Tagesabschluss");yield return 0;yield return 0;  // ↳ Die Nacht öffnet das erste Kapitel.
        var first=StoryCatalogue.Chapters[0];  // ↳ Katalog des ersten Kapitels.
        Must(V.StoryOpened==1&&V.StoryChapter(1) is {Open:true} opened&&opened.Opened==V.F.Day&&V.HelpState.Goal=="story"&&  // ↳ Offen seit heute und angeheftet.
            Ui.GoalTip("story")==V.StoryLine(),"Kapitel 1 am Morgen");  // ↳ Das Vorhaben zeigt den Stand der Geschichte.
        var letter=News.Single(n=>n.Path=="story"&&n.Text.StartsWith("Talgeschichte · ",StringComparison.Ordinal));  // ↳ Der Brief des Kapitels, daneben nur die Ankündigung des Meisterbriefs.
        Must(News.Count(n=>n.Path=="story")==2,"Brief und Ankündigung");  // ↳ Zwei Meldungen der Geschichte am ersten Morgen.
        var card=Ui.StoryCard(letter);  // ↳ So zeigt die Karte den Brief.
        Must(card.Head=="Talgeschichte"&&card.Title==first.Title&&  // ↳ Kopf und Titel.
            card.Body.StartsWith($"Kapitel 1 von {StoryCatalogue.Chapters.Count}. {V.StoryPerson(first.Sender)} schreibt: ",StringComparison.Ordinal)&&  // ↳ Brief mit Absender.
            card.Line==V.StoryLine()&&Hud.StoryNoteChapter(letter)==1,"Brief auf der Karte");  // ↳ Zeile mit dem Stand, Ziel ist Kapitel 1.
        Fits(card.Line,15,368,"Kartenzeile");  // ↳ Die Zeile der Karte reicht.

        // Hofpost: Der Filter Auszeichnungen zeigt den Brief, „Zur Talgeschichte“ öffnet das Kapitel.
        Open("inbox");yield return 0;Choose("notice",8);yield return 0;  // ↳ Nur Chronik und Geschichte.
        Must(Ui.HasAction("Zur Talgeschichte"),"Hofpost bietet den Weg zur Talgeschichte");  // ↳ Statt „Zur Hofchronik“.
        regions+=Ui.AuditPremium();  // ↳ Die Hofpost bleibt ohne Überlagerung.
        var intro=News.Single(n=>n.Path=="story"&&n.Text.StartsWith("Meisterbrief · ",StringComparison.Ordinal));  // ↳ Die Ankündigung des Dorfrats in der Zeile unter dem Brief.
        Hit("Zur Talgeschichte");yield return 0;yield return 0;  // ↳ Folgt dem Weg der unteren Zeile.
        Must(Panel=="story"&&Ui.StoryPage==Hud.StoryMasterPage&&News.Single(n=>n.Text==intro.Text).Read,"Hofpost öffnet den Meisterbrief");  // ↳ Die Ankündigung gilt als gelesen.
        Ui.OpenChronicle(letter);yield return 0;yield return 0;  // ↳ Wie „Ansehen“ auf der Karte des Briefs.
        Must(Panel=="story"&&Ui.StoryPage==1,"Brief öffnet Kapitel 1");  // ↳ Der Brief führt zu seinem Kapitel.
        var view=V.StoryChapter(1)!;  // ↳ Das offene Kapitel aus dem Kern.
        Must(view.Pleas.All(p=>p.Open&&Ui.HasAction("Überspringen "+p.Def.Title))&&Ui.Locked("Voriges Kapitel")&&Ui.Locked("Nächstes Kapitel")&&  // ↳ Drei offene Anliegen, Blättern gesperrt.
            Ui.HasAction("Alle Kapitel")&&Ui.HasAction("Talgeschichte anheften")&&Ui.HasAction("Hofchronik öffnen"),"Kapitel 1 im Fenster");  // ↳ Übersicht, Anheften und Chronik stehen offen.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Prüft das offene Kapitel.
        // Das Kapitel ist höher als die Grundhöhe der Seitenfenster. Bei 1280 × 720 und 113 % Größe lag der Verweis „Alle Kapitel“
        // über „Handel“ und „Land“ in der Werkzeugleiste. Jetzt rückt das Fenster zusammen und endet über der Leiste (BP-105.04).
        var storyDesk=Desk;var storyWindow=GetWindow().Size;bool storyBorder=GetWindow().Borderless;var storyIssues=Ui.FaceIssues.ToHashSet();  // ↳ Einstellungen, Fenster und bisherige Befunde für den Rückweg merken.
        foreach(int frame in UseFormat(new(1280,720)))yield return frame;  // ↳ Das kleinste geprüfte Format.
        Desk=new(){HudSize=100,Size=113,Text=120,Still=true,Contrast=true,CompactNav=true};yield return 0;yield return 0;  // ↳ Größte Bedienelemente wie in der Formatprüfung.
        Must(Panel=="story"&&Ui.StoryPage==1&&Ui.HasAction("Alle Kapitel"),"Kapitel 1 bei 1280 × 720");Ui.AuditFaces();  // ↳ Dasselbe Kapitel, die Regelprüfung meldet jede Überlagerung.
        var storyCovered=Ui.FaceIssues.Except(storyIssues).ToArray();  // ↳ Nur neue Befunde dieser Probe zählen.
        Desk=storyDesk;GetWindow().Borderless=storyBorder;GetWindow().Size=storyWindow;for(int i=0;i<4;i++)yield return 0;  // ↳ Einstellungen, Rahmen und Fenstergröße wie vor der Probe.
        Must(storyCovered.Length==0,"Kapitel über der Werkzeugleiste · "+string.Join(" / ",storyCovered));  // ↳ Ohne Zusammenrücken überdeckt „Alle Kapitel“ die Leiste.

        // Blättern zur Übersicht und zurück ändert nur das Fenster.
        var seen=ValleyStore.Encode(V);  // ↳ Spielstand vor dem Blättern.
        Hit("Alle Kapitel");yield return 0;yield return 0;  // ↳ Zur Übersicht.
        Must(Ui.StoryPage==0&&Ui.HasAction("Kapitel 1 lesen")&&!Ui.HasAction("Kapitel 2 lesen"),"Übersicht mit Kapitel 1");  // ↳ Nur begonnene Kapitel lassen sich lesen.
        Shot("talgeschichte-uebersicht");  // ↳ Haltepunkt für die Sichtprüfung der Übersicht.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Prüft die Übersicht mit offenem Kapitel.
        // Das vierte Jahr (BP-094.17): Die Übersicht beginnt beim Abschnitt des offenen Kapitels, die Pfeile blättern.
        Must(Ui.StoryArc==0&&Ui.Locked("Frühere Kapitel")&&Ui.TipFor("Frühere Kapitel")=="Das sind die ersten Kapitel."&&Ui.HasAction("Spätere Kapitel"),"Erster Abschnitt");  // ↳ Kapitel 1 bis 12.
        Must(Ui.TipFor("Spätere Kapitel")=="Kapitel 13 bis 16: Das vierte Jahr.","Hinweis zum vierten Jahr");  // ↳ Der Pfeil nennt sein Ziel.
        Hit("Spätere Kapitel");yield return 0;yield return 0;  // ↳ Zum vierten Jahr.
        Must(Ui.StoryPage==0&&Ui.StoryArc==1&&!Ui.HasAction($"Kapitel {StoryCatalogue.FirstArc+1} lesen")&&!Ui.HasAction("Kapitel 1 lesen")&&  // ↳ Noch nicht begonnen, ohne Kapitel 1.
            !Ui.Locked("Spätere Kapitel")&&Ui.TipFor("Spätere Kapitel")=="Kapitel 17 bis 20: Das fünfte Jahr."&&Ui.TipFor("Frühere Kapitel")=="Kapitel 1 bis 12: Drei Jahre im Tal.","Übersicht des vierten Jahres");  // ↳ Mittlerer Abschnitt mit beiden Zielen.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Prüft den zweiten Abschnitt.
        Hit("Spätere Kapitel");yield return 0;yield return 0;  // ↳ Zum fünften Jahr (BP-094.18).
        Must(Ui.StoryPage==0&&Ui.StoryArc==2&&!Ui.HasAction("Kapitel 17 lesen")&&!Ui.Locked("Spätere Kapitel")&&  // ↳ Dritter Abschnitt, noch nicht begonnen.
            Ui.TipFor("Spätere Kapitel")=="Kapitel 21 bis 24: Das sechste Jahr."&&Ui.TipFor("Frühere Kapitel")=="Kapitel 13 bis 16: Das vierte Jahr.","Übersicht des fünften Jahres");  // ↳ Beide Ziele, seit BP-094.22 auch das sechste Jahr.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Prüft den dritten Abschnitt.
        Hit("Spätere Kapitel");yield return 0;yield return 0;  // ↳ Zum sechsten Jahr (BP-094.22).
        Must(Ui.StoryPage==0&&Ui.StoryArc==3&&!Ui.HasAction("Kapitel 21 lesen")&&Ui.Locked("Spätere Kapitel")&&  // ↳ Letzter Abschnitt, noch nicht begonnen.
            Ui.TipFor("Spätere Kapitel")=="Weitere Kapitel gibt es noch nicht."&&Ui.TipFor("Frühere Kapitel")=="Kapitel 17 bis 20: Das fünfte Jahr.","Übersicht des sechsten Jahres");  // ↳ Rand mit Grund.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Prüft den vierten Abschnitt.
        for(int back=0;back<3;back++){Hit("Frühere Kapitel");yield return 0;yield return 0;}  // ↳ Zurück zu den ersten drei Jahren.
        Must(Ui.StoryArc==0&&Ui.HasAction("Kapitel 1 lesen"),"Zurück zum ersten Abschnitt");  // ↳ Kapitel 1 lässt sich wieder lesen.
        Hit("Kapitel 1 lesen");yield return 0;yield return 0;  // ↳ Zurück zum Kapitel.
        Must(Ui.StoryPage==1&&ValleyStore.Encode(V).SequenceEqual(seen),"Blättern ändert den Hof nicht");  // ↳ Nur das Fenster wechselt.

        // Meisterbrief: Die Ankündigung führt wie „Ansehen“ auf der Karte zur Seite Meisterbrief. Die Frist lässt sich bis
        // zur ersten Prüfung wählen und bucht nichts. Die Übersicht führt hin und zurück.
        var notice=Ui.StoryCard(intro);  // ↳ So zeigt die Karte die Ankündigung.
        Must(notice.Head=="Meisterbrief"&&notice.Title=="Ein Ziel für drei Jahre"&&notice.Body.StartsWith($"Der Dorfrat von {V.S.Village} schreibt: ",StringComparison.Ordinal)&&  // ↳ Kopf, Titel und Absender.
            notice.Line==V.MasterLine()&&Hud.StoryNoteChapter(intro)==Hud.StoryMasterPage,"Ankündigung auf der Karte");  // ↳ Punkte von heute, Ziel ist die Seite Meisterbrief.
        Fits(notice.Line,15,368,"Kartenzeile Meisterbrief");  // ↳ Die Zeile der Karte reicht.
        Ui.OpenChronicle(intro);yield return 0;yield return 0;  // ↳ Wie „Ansehen“ auf der Karte.
        Must(Panel=="story"&&Ui.StoryPage==Hud.StoryMasterPage&&MasterBook.RuleNames.All(r=>Ui.HasAction("Frist "+r))&&Ui.HasAction("Alle Kapitel")&&  // ↳ Drei Fristen und der Weg zur Übersicht.
            !Ui.HasAction("Meisterbrief öffnen")&&Ui.TipFor("Frist Experte")==MasterBook.RuleTexts[2],"Seite Meisterbrief");  // ↳ Hinweis mit der Wirkung.
        Shot("talgeschichte-meisterbrief");  // ↳ Haltepunkt für die Sichtprüfung der Seite.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Prüft die Seite Meisterbrief.
        Must(ValleyStore.Encode(V).SequenceEqual(seen),"Seite Meisterbrief ohne Wirkung");  // ↳ Ansehen ändert den Hof nicht.
        decimal purse0=V.F.Money;  // ↳ Kasse vor der Wahl.
        Hit("Frist Experte");yield return 0;yield return 0;  // ↳ Wählt Experte.
        Must(V.MasterRule==MasterRule.Experte&&Note.Contains("Experte",StringComparison.Ordinal)&&V.F.Money==purse0&&Ui.StoryPage==Hud.StoryMasterPage,"Frist Experte");  // ↳ Gewählt, ohne Buchung.
        Hit("Frist Ausgewogen");yield return 0;yield return 0;  // ↳ Zurück zur Vorgabe.
        Must(V.MasterRule==MasterRule.Ausgewogen&&V.F.Money==purse0,"Frist Ausgewogen");  // ↳ Beliebig oft bis zur ersten Prüfung.
        Hit("Alle Kapitel");yield return 0;yield return 0;  // ↳ Zur Übersicht.
        Must(Ui.StoryPage==0&&Ui.HasAction("Meisterbrief öffnen")&&Ui.TipFor("Meisterbrief öffnen")==V.MasterSchedule(),"Übersicht mit Meisterbrief");  // ↳ Der Weg nennt die Frist.
        Hit("Meisterbrief öffnen");yield return 0;yield return 0;  // ↳ Wieder zur Seite.
        Must(Ui.StoryPage==Hud.StoryMasterPage,"Übersicht führt zum Meisterbrief");  // ↳ Hin und zurück.
        // Wege der Bedingungen: „Zeigen“ steht bei jeder Bedingung mit offenem Punkt, die Nachbarschaft im laufenden Kapitel.
        // Die Wege führen zum Kapitel, zur Dorfschau, zum Verkauf und zur günstigsten fehlenden Anlage und buchen nichts.
        var standing=V.MasterStanding();decimal purse1=V.F.Money;int stock1=V.Stock;  // ↳ Punkte von heute, Kasse und Lager davor.
        Must(V.StoryChapter(1) is {Open:true}&&standing.Parts.All(p=>Ui.HasAction("Weg zu "+p.Name)==p.Points<2)&&standing.Parts.Any(p=>p.Points<2)&&  // ↳ Weg nur mit offenem Punkt.
            Ui.TipFor("Weg zu Dorfschau")=="Öffnet die Dorfschau in der Hofchronik."&&Ui.TipFor("Weg zu Jahresergebnis").StartsWith("Zeigt „Ernte verkaufen“",StringComparison.Ordinal),"Wege der Bedingungen");  // ↳ Hinweise nennen das Ziel.
        Hit("Weg zu Nachbarschaft");yield return 0;yield return 0;  // ↳ Zum laufenden Kapitel.
        Must(Panel=="story"&&Ui.StoryPage==1&&Ui.HasAction("Weg zu "+view.Pleas[0].Def.Title),"Weg zur Nachbarschaft");  // ↳ Das Kapitel zeigt die Anliegen mit ihren Wegen.
        Ui.OpenStory(Hud.StoryMasterPage);yield return 0;yield return 0;  // ↳ Zurück zum Meisterbrief.
        Hit("Weg zu Dorfschau");yield return 0;yield return 0;  // ↳ Zur Dorfschau.
        Must(Panel=="ledger"&&Ui.ChronicleView.Tab==4,"Weg zur Dorfschau aus dem Meisterbrief");  // ↳ Seite Dorfschau der Hofchronik.
        Ui.OpenStory(Hud.StoryMasterPage);yield return 0;yield return 0;  // ↳ Zurück zum Meisterbrief.
        Hit("Weg zu Jahresergebnis");yield return 0;yield return 0;  // ↳ Zum Verkauf.
        Must(Panel=="shop","Weg zum Jahresergebnis");  // ↳ Der Handel öffnet sich wie unter den Möglichkeiten am Hof.
        Ui.OpenStory(Hud.StoryMasterPage);yield return 0;yield return 0;  // ↳ Zurück zum Meisterbrief.
        string way=V.MasterWay("ausbau"),facility=way=="stuhl"?"terrace":way;  // ↳ Günstigste fehlende Anlage, die Terrasse plant „stuhl“.
        Hit("Weg zu Hofausbau");yield return 0;yield return 0;  // ↳ Zur Planung der Anlage.
        Must(way!="construction"&&Tool=="build"&&Panel=="build"&&Plan==facility,"Weg zur fehlenden Anlage "+facility);  // ↳ Bauplanung ohne Kauf.
        SwitchTool("look");Ui.OpenStory(Hud.StoryMasterPage);yield return 0;yield return 0;  // ↳ Planung verlassen, zurück zum Meisterbrief.
        Must(Panel=="story"&&Ui.StoryPage==Hud.StoryMasterPage&&V.F.Money==purse1&&V.Stock==stock1,"Wege der Bedingungen ohne Buchung");  // ↳ Kasse und Lager unverändert.
        Ui.OpenStory(1);yield return 0;yield return 0;  // ↳ Zurück zum offenen Kapitel.

        // Wege: Jedes offene Anliegen bietet „Zeigen“. Der Weg folgt dem Eintrag unter „Möglichkeiten am Hof“ und bucht nichts.
        Must(view.Pleas.All(p=>Ui.HasAction("Weg zu "+p.Def.Title)&&Ui.TipFor("Weg zu "+p.Def.Title).StartsWith("Zeigt „",StringComparison.Ordinal)),"Wege der offenen Anliegen");  // ↳ Drei Wege mit Ziel im Hinweis.
        decimal purse=V.F.Money;int stock=V.Stock;  // ↳ Kasse und Lager vor den Wegen.
        var market=view.Pleas.Single(p=>p.Def.Measure=="verkauft");  // ↳ Das Anliegen mit verkauften Stück.
        Hit("Weg zu "+market.Def.Title);yield return 0;yield return 0;  // ↳ Folgt dem Weg zum Verkauf.
        Must(Panel=="shop","Weg zum Verkauf");  // ↳ Der Handel öffnet sich wie unter den Möglichkeiten am Hof.
        Ui.OpenStory();yield return 0;yield return 0;  // ↳ Zurück zum offenen Kapitel.
        var crop=view.Pleas.Single(p=>p.Def.Measure=="geerntet");var reap=V.Possibilities().Single(o=>o.Key=="harvest").Go;  // ↳ Erntewunsch und heutiges Ziel der Ernte.
        Hit("Weg zu "+crop.Def.Title);yield return 0;yield return 0;  // ↳ Folgt dem Weg zur Ernte.
        Must(reap==Destination.Map?Panel==""&&Overlay=="ready":reap==Destination.Harvest&&Tool=="harvest","Weg zur Ernte "+reap);  // ↳ Wachstumskarte ohne reifes Beet, sonst das Erntewerkzeug.
        Must(V.F.Money==purse&&V.Stock==stock,"Wege ohne Buchung");  // ↳ Kasse und Lager bleiben unverändert.
        Overlay="";Ui.OpenStory();yield return 0;yield return 0;  // ↳ Karte aus, zurück zum Kapitel.
        Must(Panel=="story"&&Ui.StoryPage==1,"Zurück zur Talgeschichte");  // ↳ Das Fenster zeigt wieder Kapitel 1.

        // Überspringen und Wiederaufnehmen: kostenlos, mit Meldung und neuer Schaltfläche.
        var skip=view.Pleas[1];decimal cash=V.F.Money;  // ↳ Das zweite Anliegen und die Kasse davor.
        Hit("Überspringen "+skip.Def.Title);yield return 0;yield return 0;  // ↳ Überspringt es.
        Must(V.StoryChapter(1)!.Pleas[1].Aside&&Ui.HasAction("Wieder aufnehmen "+skip.Def.Title)&&V.F.Money==cash&&!Ui.HasAction("Weg zu "+skip.Def.Title)&&  // ↳ Wahl und Schaltfläche, kein Weg, keine Buchung.
            Note.Contains("übersprungen",StringComparison.Ordinal),"Überspringen");  // ↳ Rückmeldung nennt die Wahl.
        Hit("Wieder aufnehmen "+skip.Def.Title);yield return 0;yield return 0;  // ↳ Nimmt es wieder auf.
        Must(!V.StoryChapter(1)!.Pleas[1].Aside&&Ui.HasAction("Überspringen "+skip.Def.Title)&&Ui.HasAction("Weg zu "+skip.Def.Title)&&V.F.Money==cash,"Wieder aufnehmen");  // ↳ Wieder offen, mit Weg.

        // Ein erfülltes Anliegen: Der nächste fertige Handgriff trägt es ein, die Hofpost dankt, die Zeile zeigt den Tag.
        var sale=view.Pleas.Single(p=>p.Def.Measure=="verkauft");  // ↳ Das Anliegen mit verkauften Stück.
        V.F.Stats["sold"]+=sale.Need;  // ↳ Wie nach den erbetenen Verkäufen.
        Must(Act(V.Order("hoe",new(0,0))),"Beet");Drain();ObserveHof();yield return 0;yield return 0;  // ↳ Ein Handgriff mit Abschluss.
        var thanks=News.SingleOrDefault(n=>n.Path=="story"&&n.Text.StartsWith($"Anliegen erfüllt · {sale.Def.Title} · ",StringComparison.Ordinal));  // ↳ Dank der Person.
        Must(V.StoryChapter(1)!.Pleas.Single(p=>p.Def.Id==sale.Def.Id).Done==V.F.Day&&thanks!=null&&Hud.StoryNoteChapter(thanks)==1&&  // ↳ Erfüllt am heutigen Tag, Dank führt zu Kapitel 1.
            Ui.StoryCard(thanks).Head=="Anliegen erfüllt"&&!Ui.HasAction("Überspringen "+sale.Def.Title)&&!Ui.HasAction("Weg zu "+sale.Def.Title),"Erfülltes Anliegen mit Dank");  // ↳ Weder Überspringen noch Weg.
        Shot("talgeschichte-kapitel");  // ↳ Haltepunkt für die Sichtprüfung des offenen Kapitels.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Prüft die Zeile mit erfülltem Anliegen.

        // Lösen und wieder anheften über den Umschalter, dann die Vorhabenauswahl.
        Hit("Talgeschichte anheften");yield return 0;  // ↳ Löst das Vorhaben.
        Must(V.HelpState.Goal==null&&Panel=="story","Vorhaben gelöst");  // ↳ Das Fenster bleibt offen.
        Hit("Talgeschichte anheften");yield return 0;  // ↳ Heftet wieder an.
        Must(V.HelpState.Goal=="story","Vorhaben angeheftet");  // ↳ Die Geschichte ist wieder das Vorhaben.
        Ui.GoalMenu();yield return 0;yield return 0;  // ↳ Möglichkeiten mit der Vorhabenauswahl.
        Must(Ui.HasAction("Ziel wählen story")&&Ui.TipFor("Ziel wählen story")==V.StoryLine(),"Talgeschichte in der Vorhabenauswahl");  // ↳ Vierter Weg neben den drei Karten.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Prüft die Auswahl.
        Hit("Ziel wählen story");yield return 0;yield return 0;  // ↳ Weiter zum Vorhaben.
        Must(Panel=="story"&&Ui.StoryPage==1&&V.HelpState.Goal=="story","Vorhaben öffnet die Talgeschichte");  // ↳ Das offene Kapitel.

        // Weg zur Hofchronik und zurück über die Hofsuche.
        Hit("Hofchronik öffnen");yield return 0;yield return 0;  // ↳ Weg zur Chronik.
        Must(Panel=="ledger"&&Ui.ChronicleView.Tab==0,"Weg zur Hofchronik");  // ↳ Die Chronik mit den Wertungen.
        Open("find");yield return 0;  // ↳ Öffnet die Hofsuche.
        var global=Ui.Widget<LineEdit>("global");  // ↳ Das Suchfeld.
        global.GrabFocus();global.Text="Anliegen";global.EmitSignal(LineEdit.SignalName.TextChanged,global.Text);yield return 0;  // ↳ Tippt einen Begriff aus der Geschichte.
        Hit("Treffer Talgeschichte");yield return 0;yield return 0;  // ↳ Wählt den Treffer.
        Must(Panel=="story"&&Ui.StoryPage==1,"Hofsuche führt zur Talgeschichte");  // ↳ Das offene Kapitel.

        // Kapitelende: Nach einer Jahreszeit endet Kapitel 1, Offenes bleibt ohne Folgen liegen, und am selben Morgen
        // beginnt Kapitel 2 mit seinem Brief.
        Open("");yield return 0;  // ↳ Schließt das Fenster für die Nächte.
        int begun=view.Opened,length=V.F.Options.Length;  // ↳ Kapitelbeginn und Jahreszeitlänge.
        for(int night=0;night<length&&V.StoryOpened<2;night++){Must(Act(V.Finish()),"Tagesabschluss");yield return 0;}  // ↳ Höchstens eine Jahreszeit.
        var closed=V.StoryChapter(1)!;var second=V.StoryChapter(2);  // ↳ Erstes und zweites Kapitel aus dem Kern.
        Must(V.F.Day==begun+length&&!closed.Open&&closed.Fulfilled==1&&closed.Closed==V.F.Day&&  // ↳ Ende genau nach einer Jahreszeit.
            second is {Open:true}&&second.Opened==V.F.Day,"Kapitel 2 nach einer Jahreszeit");  // ↳ Das zweite Kapitel beginnt am selben Morgen.
        var ending=News.Single(n=>n.Path=="story"&&n.Text.StartsWith("Talgeschichte · Kapitel 1 abgeschlossen · 1 von 3 Anliegen erfüllt.",StringComparison.Ordinal));  // ↳ Meldung zum Kapitelende.
        Must(Hud.StoryNoteChapter(ending)==1&&News.Any(n=>n.Path=="story"&&Hud.StoryNoteChapter(n)==2&&n.Text.StartsWith($"Talgeschichte · {StoryCatalogue.Chapters[1].Title} · ",StringComparison.Ordinal))&&  // ↳ Brief des zweiten Kapitels.
            V.ChronicleLines().Any(l=>l.Kind=="Talgeschichte"&&l.Title==$"Kapitel 1 · {first.Title}"),"Kapitelende in Hofpost und Chronik");  // ↳ Eintrag in der Hofchronik.
        Ui.OpenChronicle(ending);yield return 0;yield return 0;  // ↳ Wie „Ansehen“ auf der Karte.
        Must(Panel=="story"&&Ui.StoryPage==1&&closed.Pleas.All(p=>!Ui.HasAction("Überspringen "+p.Def.Title)&&!Ui.HasAction("Wieder aufnehmen "+p.Def.Title)&&!Ui.HasAction("Weg zu "+p.Def.Title))&&  // ↳ Ein abgeschlossenes Kapitel lässt sich nur lesen.
            Ui.HasAction("Nächstes Kapitel")&&Ui.Locked("Voriges Kapitel"),"Abgeschlossenes Kapitel im Fenster");  // ↳ Weiter zum zweiten Kapitel.
        Shot("talgeschichte-ende");  // ↳ Haltepunkt für die Sichtprüfung des abgeschlossenen Kapitels.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Prüft das abgeschlossene Kapitel.
        Hit("Nächstes Kapitel");yield return 0;yield return 0;  // ↳ Blättert zum zweiten Kapitel.
        Must(Ui.StoryPage==2&&Ui.HasAction("Voriges Kapitel")&&Ui.Locked("Nächstes Kapitel")&&second!.Pleas.All(p=>Ui.HasAction("Überspringen "+p.Def.Title)),"Kapitel 2 im Fenster");  // ↳ Neues Kapitel mit offenen Anliegen.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Prüft das zweite Kapitel.
        var ask=second!.Pleas.Single(p=>p.Def.Measure=="anfragen");  // ↳ Die erste Dorfanfrage.
        Hit("Weg zu "+ask.Def.Title);yield return 0;yield return 0;  // ↳ Folgt dem Weg zu den Dorfanfragen.
        Must(Panel=="village","Weg zu den Dorfanfragen");  // ↳ Der Dorfhandel öffnet sich wie unter den Möglichkeiten am Hof.
        Ui.StoryWay(StoryCatalogue.ById["mitmachen"]);yield return 0;yield return 0;  // ↳ Weg des Anliegens zur Dorfschau aus Kapitel 3.
        Must(Panel=="ledger"&&Ui.ChronicleView.Tab==4,"Weg zur Dorfschau");  // ↳ Seite Dorfschau der Hofchronik.
        Ui.StoryWay(StoryCatalogue.ById["aus_dem_talwald"]);yield return 0;yield return 0;  // ↳ Weg des Streifzugs aus Kapitel 13 (BP-094.17).
        Must(Panel=="umland","Weg ins Umland");  // ↳ Dasselbe Fenster wie unter den Möglichkeiten am Hof.
        Ui.StoryWay(StoryCatalogue.ById["alte_muehlenstelle"]);yield return 0;yield return 0;  // ↳ Weg zu einem Ort der Region aus Kapitel 17 (BP-094.18).
        Must(Panel=="umland","Weg zum Ort");  // ↳ Orte findet der Streifzug.
        Ui.StoryWay(StoryCatalogue.ById["platz_im_cafe"]);yield return 0;yield return 0;  // ↳ Weg zu einer Freundschaft aus Kapitel 17.
        Must(Panel=="friends","Weg zu den Freunden im Dorf");  // ↳ Plaudern und Geschenke im Fenster der Freunde.
        Ui.StoryWay(StoryCatalogue.ById["platz_zum_ausruhen"]);yield return 0;yield return 0;  // ↳ Weg zur Gartenterrasse aus Kapitel 21 (BP-094.22).
        Must(!V.S.Sites.Any(b=>b.Owner==0&&b.Kind=="terrace")&&Tool=="build"&&Panel=="build"&&Plan=="terrace","Weg zur Planung der Gartenterrasse");  // ↳ Ohne Terrasse plant der Weg sie wie „Terrasse planen“.
        SwitchTool("look");yield return 0;  // ↳ Verlässt die Planung ohne Bau.
        Must(V.F.Money==purse&&V.Stock==stock,"Wege ohne Buchung bis Kapitel 2");  // ↳ Auch diese Wege buchen nichts.
        Open("");yield return 0;  // ↳ Schließt das Fenster.
        Must(Ui.FaceIssues.Count==issues,"Bedienregeln\n"+string.Join("\n",Ui.FaceIssues));  // ↳ Keine neuen Befunde der Bedienregeln.
        GD.Print($"OK TALGESCHICHTE FENSTER · {StoryCatalogue.Chapters.Count} Kapitel und {StoryCatalogue.Pleas} Anliegen passen in Fenster und Karte, Briefe in höchstens {letters} Zeilen · "+  // ↳ Meldet das Ergebnis.
            "Hofchronik, Hofpost, Vorhabenauswahl und Hofsuche führen hinein · Brief am Morgen nach dem laufenden Hof mit angeheftetem Vorhaben · Überspringen und Aufnehmen ohne Buchung · "+  // ↳ Wege und Handlungen.
            "Zeigen führt zu Verkauf, Ernte, Dorfanfragen, Dorfschau und Umland · "+  // ↳ Die geprüften Wege der Anliegen.
            $"Dank für ein erfülltes Anliegen · Kapitelende nach {length} Tagen mit Brief des zweiten Kapitels · {regions} Bedienflächen ohne Überlagerung · Kapitel bei 1280 × 720 und 113 % über der Werkzeugleiste · Ansehen ohne Wirkung");  // ↳ Ablauf und geprüfte Flächen.
        GD.Print($"OK MEISTERBRIEF FENSTER · Seite mit drei Fristen und sechs Bedingungen, alle Texte auch an den Schwellen und mit großen Beträgen ungekürzt · "+  // ↳ Eigener Beleg für BP-094.15.
            "Ankündigung am ersten Morgen auf der Hofpostkarte mit den Punkten von heute · Hofpost und Übersicht führen zur Seite · Wahl der Frist ohne Buchung · "+  // ↳ Wege und Handlungen.
            "Zeigen führt zu Kapitel, Dorfschau, Verkauf und fehlender Anlage · Ansehen ohne Wirkung");  // ↳ Wege der Bedingungen.
        GD.Print($"OK VIERTES JAHR IM FENSTER · Übersicht in {StoryCatalogue.Arcs.Length} Abschnitten, Kapitel 1 bis {StoryCatalogue.FirstArc}, 13 bis 16, 17 bis 20 und 21 bis {StoryCatalogue.Chapters.Count} · "+  // ↳ Eigener Beleg für BP-094.17.
            "Pfeile nennen ihr Ziel, blättern und sperren am Rand mit Grund · Briefe, Titel und Aufgaben des vierten Jahres passen · Zeigen führt ins Umland · Ansehen ohne Wirkung");  // ↳ Wege und Texte.
        GD.Print("OK FÜNFTES JAHR IM FENSTER · Briefe, Titel und Aufgaben zu Orten der Region und Freundschaften passen · Wartetext vor Kapitel 17 in zwei Zeilen · "+  // ↳ Eigener Beleg für BP-094.18.
            "Zeigen führt bei einem Ort ins Umland und bei einer Freundschaft zu den Freunden im Dorf · dritter Abschnitt der Übersicht mit beiden Zielen · Ansehen ohne Wirkung");  // ↳ Wege und Texte.
        GD.Print("OK SECHSTES JAHR IM FENSTER · Briefe, Titel und Aufgaben der zwölf Anliegen passen · Wartetext vor Kapitel 21 in zwei Zeilen · "+  // ↳ Eigener Beleg für BP-094.22.
            "vierter Abschnitt der Übersicht mit Sperre am Rand · Zeigen führt bei der Gartenterrasse zur Bauplanung ohne Kauf · Ansehen ohne Wirkung");  // ↳ Wege und Texte.
    }  // ↳ Ende von StoryChecks
}  // ↳ Ende von Main
