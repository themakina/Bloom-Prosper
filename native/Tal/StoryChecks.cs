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
    // Bedienelemente. Ansehen und Blättern ändern den Spielstand nicht.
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
            "Kapitel 12 beginnt im Frühling von Jahr 3.","Alle 12 Kapitel sind erzählt. Die Hofchronik bewahrt jedes Kapitel."})Must(Ui.StoryRows(wait,span,14)<=2,"Wartetext "+wait);  // ↳ Höchstens zwei Zeilen.
        Fits("3 von 3 erfüllt   ·   heute letzter Tag",14,span-90,"Stand");Fits("3 von 3 erfüllt   ·   Tag 1999 bis 2026",14,span-90,"Zeitraum");  // ↳ Längste Standzeilen.
        Fits("Erfüllt · Tag 2026",14,123,"Erfüllt");Fits("3 von 3",14,56,"Übersicht");  // ↳ Vierstelliger Tag neben dem Titel, Stand in der Liste.

        // Vor dem ersten Kapitel: Die Hofchronik führt in die Übersicht. Alle Kapitel folgen noch, Anheften ist möglich.
        Open("ledger");yield return 0;Hit("Hofchronik");yield return 0;yield return 0;  // ↳ Hofbuch, dann Hofchronik.
        Must(Ui.HasAction("Talgeschichte")&&Ui.TipFor("Talgeschichte")==V.StoryLine(),"Verweis in der Hofchronik");  // ↳ Der Weg steht neben dem Ansehen.
        Shot("talgeschichte-chronik");  // ↳ Haltepunkt für die Sichtprüfung der Chronik.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Keine Überlagerung in der Chronik.
        Hit("Talgeschichte");yield return 0;yield return 0;  // ↳ Folgt dem Verweis.
        Must(Panel=="story"&&Ui.StoryPage==0&&!Ui.HasAction("Kapitel 1 lesen")&&!Ui.HasAction("Alle Kapitel")&&  // ↳ Übersicht ohne begonnenes Kapitel.
            Ui.HasAction("Talgeschichte anheften")&&Ui.HasAction("Hofchronik öffnen"),"Übersicht vor dem ersten Kapitel");  // ↳ Anheften und Rückweg stehen offen.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Prüft die Übersicht.
        Open("");yield return 0;  // ↳ Schließt das Fenster.
        Must(ValleyStore.Encode(V).SequenceEqual(untouched),"Ansehen ändert den Hof nicht");  // ↳ Lesen legt nichts an.

        // Der laufende Hof: Am nächsten Morgen beginnt Kapitel 1. Der Brief steht in der Hofpost, das Vorhaben ist angeheftet.
        V.F.Stats["sold"]=Valley.SeasonedSales;  // ↳ Wie nach zwölf verkauften Stück, ohne die Verkäufe nachzuspielen.
        Must(Act(V.Finish()),"Tagesabschluss");yield return 0;yield return 0;  // ↳ Die Nacht öffnet das erste Kapitel.
        var first=StoryCatalogue.Chapters[0];  // ↳ Katalog des ersten Kapitels.
        Must(V.StoryOpened==1&&V.StoryChapter(1) is {Open:true} opened&&opened.Opened==V.F.Day&&V.HelpState.Goal=="story"&&  // ↳ Offen seit heute und angeheftet.
            Ui.GoalTip("story")==V.StoryLine(),"Kapitel 1 am Morgen");  // ↳ Das Vorhaben zeigt den Stand der Geschichte.
        var letter=News.Single(n=>n.Path=="story");  // ↳ Der Brief ist die einzige Meldung der Geschichte.
        var card=Ui.StoryCard(letter);  // ↳ So zeigt die Karte den Brief.
        Must(card.Head=="Talgeschichte"&&card.Title==first.Title&&  // ↳ Kopf und Titel.
            card.Body.StartsWith($"Kapitel 1 von {StoryCatalogue.Chapters.Count}. {V.StoryPerson(first.Sender)} schreibt: ",StringComparison.Ordinal)&&  // ↳ Brief mit Absender.
            card.Line==V.StoryLine()&&Hud.StoryNoteChapter(letter)==1,"Brief auf der Karte");  // ↳ Zeile mit dem Stand, Ziel ist Kapitel 1.
        Fits(card.Line,15,368,"Kartenzeile");  // ↳ Die Zeile der Karte reicht.

        // Hofpost: Der Filter Auszeichnungen zeigt den Brief, „Zur Talgeschichte“ öffnet das Kapitel.
        Open("inbox");yield return 0;Choose("notice",8);yield return 0;  // ↳ Nur Chronik und Geschichte.
        Must(Ui.HasAction("Zur Talgeschichte"),"Hofpost bietet den Weg zur Talgeschichte");  // ↳ Statt „Zur Hofchronik“.
        regions+=Ui.AuditPremium();  // ↳ Die Hofpost bleibt ohne Überlagerung.
        Hit("Zur Talgeschichte");yield return 0;yield return 0;  // ↳ Folgt dem Weg.
        Must(Panel=="story"&&Ui.StoryPage==1&&News.Single(n=>n.Path=="story").Read,"Hofpost öffnet Kapitel 1");  // ↳ Der Brief gilt als gelesen.
        var view=V.StoryChapter(1)!;  // ↳ Das offene Kapitel aus dem Kern.
        Must(view.Pleas.All(p=>p.Open&&Ui.HasAction("Überspringen "+p.Def.Title))&&Ui.Locked("Voriges Kapitel")&&Ui.Locked("Nächstes Kapitel")&&  // ↳ Drei offene Anliegen, Blättern gesperrt.
            Ui.HasAction("Alle Kapitel")&&Ui.HasAction("Talgeschichte anheften")&&Ui.HasAction("Hofchronik öffnen"),"Kapitel 1 im Fenster");  // ↳ Übersicht, Anheften und Chronik stehen offen.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Prüft das offene Kapitel.

        // Blättern zur Übersicht und zurück ändert nur das Fenster.
        var seen=ValleyStore.Encode(V);  // ↳ Spielstand vor dem Blättern.
        Hit("Alle Kapitel");yield return 0;yield return 0;  // ↳ Zur Übersicht.
        Must(Ui.StoryPage==0&&Ui.HasAction("Kapitel 1 lesen")&&!Ui.HasAction("Kapitel 2 lesen"),"Übersicht mit Kapitel 1");  // ↳ Nur begonnene Kapitel lassen sich lesen.
        Shot("talgeschichte-uebersicht");  // ↳ Haltepunkt für die Sichtprüfung der Übersicht.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Prüft die Übersicht mit offenem Kapitel.
        Hit("Kapitel 1 lesen");yield return 0;yield return 0;  // ↳ Zurück zum Kapitel.
        Must(Ui.StoryPage==1&&ValleyStore.Encode(V).SequenceEqual(seen),"Blättern ändert den Hof nicht");  // ↳ Nur das Fenster wechselt.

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
        Must(V.F.Money==purse&&V.Stock==stock,"Wege ohne Buchung bis Kapitel 2");  // ↳ Auch diese Wege buchen nichts.
        Open("");yield return 0;  // ↳ Schließt das Fenster.
        Must(Ui.FaceIssues.Count==issues,"Bedienregeln\n"+string.Join("\n",Ui.FaceIssues));  // ↳ Keine neuen Befunde der Bedienregeln.
        GD.Print($"OK TALGESCHICHTE FENSTER · {StoryCatalogue.Chapters.Count} Kapitel und {StoryCatalogue.Pleas} Anliegen passen in Fenster und Karte, Briefe in höchstens {letters} Zeilen · "+  // ↳ Meldet das Ergebnis.
            "Hofchronik, Hofpost, Vorhabenauswahl und Hofsuche führen hinein · Brief am Morgen nach dem laufenden Hof mit angeheftetem Vorhaben · Überspringen und Aufnehmen ohne Buchung · "+  // ↳ Wege und Handlungen.
            "Zeigen führt zu Verkauf, Ernte, Dorfanfragen und Dorfschau · "+  // ↳ Die geprüften Wege der Anliegen.
            $"Dank für ein erfülltes Anliegen · Kapitelende nach {length} Tagen mit Brief des zweiten Kapitels · {regions} Bedienflächen ohne Überlagerung · Ansehen ohne Wirkung");  // ↳ Ablauf und geprüfte Flächen.
    }  // ↳ Ende von StoryChecks
}  // ↳ Ende von Main
