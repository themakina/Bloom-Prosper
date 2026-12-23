using Godot;  // ↳ Ausgabe der Ergebniszeile.
namespace Tal;  // ↳ Ordnet die Probe dem Tal zu.

public partial class Main  // ↳ Ergänzt die Clientproben um die Folge der Talgeschichte.
{  // ↳ Beginn von Main
    // Talgeschichte folgt dem Hof (BP-094.19). Geprüft werden alle Briefe der ersten Geschichte mit eigener Fassung und
    // jedem Bezug auf Fest oder Medaille bei langem Hofnamen, die Übersicht mit der voraussichtlichen Folge vor und nach
    // dem Bau eines Hühnerstalls, der Brief von Kapitel 6 an Stelle 4 auf der Hofpostkarte, die Wege von Brief, Dank und
    // Übersicht zu dieser Stelle, das Blättern zur Stelle davor und die Regeln für Bedienelemente. Ansehen und Blättern
    // ändern den Spielstand nicht.
    IEnumerable<int> StoryOrderChecks(){  // ↳ Liefert die Bildschritte der Probe.
        phase="Talgeschichte nach dem Hof";  // ↳ Benennt Fehlermeldungen dieser Probe.
        const float span=347;const string name="Gemüsehof Sonnenwiesen";  // ↳ Breite der Seitenkarte und längster üblicher Hofname.

        // Ein Hof mit Geschichte: Kapitel 1 bis 3 vergehen ohne Anliegen, vor dem vierten steht ein Hühnerstall.
        var farm=Valley.Create(263);farm.F.Money=3000;farm.BeginStory();  // ↳ Genug Geld für den Stall.
        farm.F.Stats["sold"]=Valley.SeasonedSales;Must(farm.Finish().Ok,"Laufender Hof");  // ↳ Wie nach zwölf verkauften Stück, am Morgen beginnt Kapitel 1.
        bool built=false;  // ↳ Steht der Stall schon?
        for(int r=2;r<14&&!built;r++)for(int x=-r;x<=r&&!built;x++)for(int z=-r;z<=r&&!built;z++)  // ↳ Ring um Ring um die Hofmitte.
            built=(Math.Abs(x)==r||Math.Abs(z)==r)&&farm.Build("coop",new(x,z)).Ok;  // ↳ Der erste angenommene Platz genügt, über den Bauweg des Spiels.
        Must(built,"Hühnerstall auf dem Probenhof");  // ↳ Ohne Stall gibt es nichts zu prüfen.
        for(int night=0;night<200&&farm.StoryOpened<3;night++){  // ↳ Höchstens drei Jahreszeiten.
            foreach(var p in farm.StoryChapter(farm.StoryOpened)!.Pleas.Where(p=>p.Open))Must(farm.SetPleaAside(p.Def.Id,true).Ok,"Überspringen");  // ↳ Alles Offene beiseite, wie „Überspringen“.
            Must(farm.Finish().Ok,"Nacht vor Kapitel 4");  // ↳ Der nächste Morgen.
        }  // ↳ Ende der Nächte.
        foreach(var p in farm.StoryChapter(3)!.Pleas.Where(p=>p.Open))Must(farm.SetPleaAside(p.Def.Id,true).Ok,"Überspringen");  // ↳ Auch Stelle 3 bleibt ohne Anliegen.
        Must(farm.StoryOpened==3&&farm.StoryOrderPlan().Take(5).SequenceEqual([1,2,3,6,4]),"Kapitel 6 rückt auf Stelle 4");  // ↳ Voraussichtliche Folge mit dem Stall.
        LoadWorld(farm);Open("");yield return 0;  // ↳ Lädt den Hof in den Client.
        int issues=Ui.FaceIssues.Count,regions=0;  // ↳ Befunde der Bedienregeln vor dieser Probe und geprüfte Flächen.

        // Jeder Brief der ersten Geschichte, mit und ohne eigene Fassung, mit jedem Bezug, passt in sieben Zeilen.
        int rows=0,letters=0;  // ↳ Höchste Zeilenzahl und Zahl der geprüften Briefe.
        foreach(var c in StoryCatalogue.Chapters.Where(c=>StoryOrder.Cued(c.Number)))  // ↳ Kapitel 2 bis 12.
            foreach(bool begun in StoryOrder.Turns.TryGetValue(c.Number,out var turn)&&turn.Letter!=""?new[]{false,true}:[false])  // ↳ Katalog und Fassung.
                foreach(string? cue in StoryOrder.CueKeys().Prepend(null)){  // ↳ Ohne Bezug und mit jedem Bezug.
                    string text=StoryOrder.Compose(StoryOrder.LetterOf(c,begun),cue==null?null:V.StoryCueText(cue)).Replace("{spieler}",name).Replace("{dorf}",V.S.Village);  // ↳ Wie im Spiel zusammengesetzt.
                    rows=Math.Max(rows,Ui.StoryRows(text,span,14));letters++;  // ↳ Zeilen im Fenster.
                }  // ↳ Ende der Bezüge.
        Must(rows<=7,$"Brief mit Bezug in {rows} Zeilen");  // ↳ Wie jeder Brief des Katalogs höchstens sieben Zeilen.

        // Vor Kapitel 4: Die Übersicht zeigt die Folge nach dem Stall, Stelle 4 ist noch matt.
        var untouched=ValleyStore.Encode(V);  // ↳ Spielstand vor dem Ansehen.
        Ui.OpenStory(0);yield return 0;yield return 0;  // ↳ Übersicht der Geschichte.
        Must(Panel=="story"&&Ui.StoryPage==0&&Ui.StoryListTitle(3)==StoryCatalogue.Chapters[2].Title&&  // ↳ Stelle 3 erzählt Kapitel 3.
            Ui.StoryListTitle(4)==StoryCatalogue.Chapters[5].Title&&Ui.StoryListTitle(5)==StoryCatalogue.Chapters[3].Title&&  // ↳ Kapitel 6 vor Kapitel 4.
            Ui.HasAction("Kapitel 3 lesen")&&!Ui.HasAction("Kapitel 4 lesen"),"Übersicht mit voraussichtlicher Folge");  // ↳ Nur begonnene Stellen lassen sich lesen.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Prüft die Übersicht.
        Open("");yield return 0;  // ↳ Schließt das Fenster für die Nächte.
        Must(ValleyStore.Encode(V).SequenceEqual(untouched),"Übersicht ändert den Hof nicht");  // ↳ Lesen legt nichts an.

        // Stelle 4: Kapitel 6 beginnt mit eigener Fassung, der schon gebaute Stall erfüllt sein Anliegen sofort.
        for(int night=0;night<=V.F.Options.Length&&V.StoryOpened<4;night++){Must(Act(V.Finish()),"Tagesabschluss");yield return 0;}  // ↳ Höchstens eine Jahreszeit.
        var egg=V.StoryChapter(4)!;var coop=egg.Pleas.Single(p=>p.Def.Measure=="anlage");  // ↳ Kapitel an Stelle 4 und sein Stallanliegen.
        Must(egg is {Open:true,Place:4,Def.Number:6}&&V.Annals.Story! is {Chapter:6,Begun:true}&&  // ↳ Kapitel 6 an Stelle 4 mit Fassung.
            egg.Letter==StoryOrder.Turns[6].Letter.Replace("{spieler}",V.S.Name).Replace("{dorf}",V.S.Village)&&coop.Done==egg.Opened,"Kapitel 6 an Stelle 4");  // ↳ Fassung ohne Bezug, Stall sofort erfüllt.
        var letter=News.Single(n=>n.Path=="story"&&n.Text.StartsWith($"Talgeschichte · {egg.Def.Title} · ",StringComparison.Ordinal));  // ↳ Brief in der Hofpost.
        var card=Ui.StoryCard(letter);  // ↳ So zeigt die Karte den Brief.
        Must(card.Title==egg.Def.Title&&card.Body.StartsWith($"Kapitel 4 von {StoryCatalogue.Chapters.Count}. {egg.Sender} schreibt: {egg.Letter}",StringComparison.Ordinal)&&  // ↳ Stelle statt Katalognummer.
            Hud.StoryNoteChapter(letter,V)==4,"Brief auf der Karte");  // ↳ Ziel ist Stelle 4.
        var thanks=News.Single(n=>n.Path=="story"&&n.Text.StartsWith($"Anliegen erfüllt · {coop.Def.Title} · ",StringComparison.Ordinal));  // ↳ Dank für den Stall.
        Must(Hud.StoryNoteChapter(thanks,V)==4,"Dank führt zu Stelle 4");  // ↳ Nicht zu Kapitelnummer 6.
        untouched=ValleyStore.Encode(V);  // ↳ Spielstand vor dem Ansehen.
        Ui.OpenChronicle(letter);yield return 0;yield return 0;  // ↳ Wie „Ansehen“ auf der Karte des Briefs.
        Must(Panel=="story"&&Ui.StoryPage==4&&!Ui.HasAction("Überspringen "+coop.Def.Title)&&  // ↳ Stelle 4, Stall erfüllt.
            egg.Pleas.Where(p=>p.Open).All(p=>Ui.HasAction("Überspringen "+p.Def.Title))&&Ui.HasAction("Voriges Kapitel")&&Ui.Locked("Nächstes Kapitel"),"Kapitel 6 im Fenster");  // ↳ Offenes lässt sich überspringen.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Prüft das Kapitel an Stelle 4.
        Hit("Voriges Kapitel");yield return 0;yield return 0;  // ↳ Blättert zur Stelle davor.
        Must(Ui.StoryPage==3&&V.StoryChapter(3)!.Def.Number==3,"Blättern nach Stellen");  // ↳ Stelle 3 zeigt Kapitel 3.
        Hit("Alle Kapitel");yield return 0;yield return 0;  // ↳ Zur Übersicht.
        Must(Ui.StoryPage==0&&Ui.StoryListTitle(4)==egg.Def.Title&&Ui.StoryListTitle(5)==StoryCatalogue.Chapters[3].Title&&Ui.HasAction("Kapitel 4 lesen"),"Übersicht nach Kapitelbeginn");  // ↳ Erzählt und voraussichtlich.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Prüft die Übersicht.
        Hit("Kapitel 4 lesen");yield return 0;yield return 0;  // ↳ Öffnet Stelle 4 aus der Übersicht.
        Must(Ui.StoryPage==4,"Übersicht führt zu Stelle 4");  // ↳ Dieselbe Stelle wie der Brief.
        Open("");yield return 0;  // ↳ Schließt das Fenster.
        Must(ValleyStore.Encode(V).SequenceEqual(untouched),"Ansehen ändert den Hof nicht");  // ↳ Blättern legt nichts an.
        Must(Ui.FaceIssues.Count==issues,"Bedienregeln\n"+string.Join("\n",Ui.FaceIssues));  // ↳ Keine neuen Befunde der Bedienregeln.
        GD.Print($"OK TALGESCHICHTE FOLGE IM FENSTER · {letters} Briefe mit Fassung und Bezug in höchstens {rows} Zeilen · "+  // ↳ Meldet das Ergebnis.
            $"Übersicht zeigt nach dem Hühnerstall Kapitel 6 an Stelle 4 · Brief mit eigener Fassung und „Kapitel 4 von {StoryCatalogue.Chapters.Count}“ auf der Hofpostkarte · "+  // ↳ Folge und Brief.
            $"Brief, Dank und Übersicht führen zu Stelle 4, Blättern nach Stellen · {regions} Bedienflächen ohne Überlagerung · Ansehen ohne Wirkung");  // ↳ Wege und Regeln.
    }  // ↳ Ende von StoryOrderChecks
}  // ↳ Ende von Main
