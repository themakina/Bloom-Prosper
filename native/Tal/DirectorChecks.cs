using Godot;  // ↳ Nutzt die Ausgabe von Godot.
using Bloom;  // ↳ Nutzt Ergebnisse des Kerns.
namespace Tal;  // ↳ Ordnet die Probe dem Tal zu.

public partial class Main  // ↳ Ergänzt die Clientproben um die KI-Spielleitung.
{  // ↳ Beginn von Main
    // KI-Spielleitung im Dorfkalender (BP-088.03). Geprüft werden auf einem neuen Hof die Fußzeile mit dem Dorfrat, die Übernahme
    // am ersten Morgen mit Bloom Dynamics „Täglich automatisch“, die Wahl des Tages in der Fußzeile, der Anlass eines Termins
    // der Spielleitung am Termintag, die Breite aller Fußzeilen und Anlässe, die Rückgabe an den Dorfrat im Modus Klassisch und
    // die Regeln für Bedienelemente. Das Ansehen ändert den Spielstand nicht. Ohne Freigabe am Gerät fragt der Client kein Modell.
    IEnumerable<int> DirectorChecks(){  // ↳ Liefert die Bildschritte der Probe.
        phase="Spielleitung";  // ↳ Benennt Fehlermeldungen dieser Probe.
        LoadWorld(Valley.NewFarm(263));Open("");yield return 0;  // ↳ Neuer Hof mit Dorfplatz.
        int issues=Ui.FaceIssues.Count,regions=0;  // ↳ Befunde der Bedienregeln vor dieser Probe.
        const float span=347;  // ↳ Breite der Seitenkarte wie Span im Fenster.
        void Fits(string text,string where)=>Must(Ui.MarketWidth(text,14)<=span,$"Text passt nicht · {where} · {text}");  // ↳ Misst wie die Fußzeile.
        bool Council()=>Ui.CalendarPlanner().StartsWith("Es plant der Dorfrat",StringComparison.Ordinal);  // ↳ Fußzeile des Dorfrats.
        Open("events");yield return 0;yield return 0;  // ↳ Dorfkalender.
        Must(Panel=="events"&&V.VillageLife&&!V.EventsLed&&V.Director==null&&Council(),"Ohne Spielleitung plant der Dorfrat");  // ↳ Ausgangslage.
        Open("");yield return 0;  // ↳ Schließt den Kalender.

        // Übernahme: Die Freigabe wirkt am nächsten Morgen, nicht sofort.
        Must(V.ConfigureMind("dynamics",new(Assistance.Autonomous)).Ok&&V.Director==null&&Council(),"Die Spielleitung beginnt erst am Morgen");  // ↳ Freigabe wie im Fenster Bloom Intelligence.
        Must(Act(V.Finish()),"Tagesabschluss");yield return 0;  // ↳ Erster Morgen mit Spielleitung.
        Must(V.DirectorOn&&V.EventsLed&&V.Director is {} book&&book.Day==V.F.Day&&V.DirectorNext!=null,"Spielleitung übernimmt am Morgen");  // ↳ Auswahl des Tages steht.
        Open("events");yield return 0;yield return 0;  // ↳ Dorfkalender mit Spielleitung.
        var next=V.DirectorNext!;  // ↳ Vorschlag für morgen.
        string footer=next.Key==DirectorOption.None?"Die Spielleitung plant gerade keinen Termin.":$"Die Spielleitung plant: {Valley.EventSpec(next.Key)!.Name} an Tag {next.Start}";  // ↳ Erwartete Fußzeile.
        Must(Ui.CalendarPlanner()==footer,"Fußzeile nennt die Wahl des Tages · "+Ui.CalendarPlanner());  // ↳ Dieselbe Wahl wie im Kern.
        foreach(string who in new[]{"Die Spielleitung","Das lokale Modell"}){  // ↳ Kernwahl und Modellwahl.
            Fits(who+" plant gerade keinen Termin.","Fußzeile ohne Termin");  // ↳ Ruhe als Wahl.
            foreach(var kind in Valley.EventCatalog.Where(s=>!s.Fixed))Fits($"{who} plant: {kind.Name} an Tag 999","Fußzeile");  // ↳ Jede wählbare Art mit dreistelligem Tag.
        }  // ↳ Ende der Fassungen
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Trefferflächen ohne Überlagerung, Beschriftung ungekürzt.
        Shot("spielleitung-kalender");  // ↳ Haltepunkt für die Bildprobe des Kalenders.
        var untouched=ValleyStore.Encode(V);  // ↳ Spielstand vor dem Ansehen.
        Open("");yield return 0;Open("events");yield return 0;Open("");yield return 0;  // ↳ Schließen und wieder öffnen.
        Must(ValleyStore.Encode(V).SequenceEqual(untouched),"Ansehen ändert den Hof nicht");  // ↳ Lesen verändert nichts.

        // Ein Termin der Spielleitung nennt am Termintag seinen Anlass.
        int nights=0;  // ↳ Nächte bis zu einem Termin der Spielleitung.
        while(nights<40&&V.EventToday is not {By:"leitung"}){Must(Act(V.Finish()),"Tagesabschluss");nights++;yield return 0;}  // ↳ Höchstens 40 Nächte.
        Must(V.EventToday is {By:"leitung"},"Termin der Spielleitung nach "+nights+" Nächten");  // ↳ Die Spielleitung hat geplant.
        var today=V.EventToday!;  // ↳ Heutiger Termin.
        var plan=V.DirectorPlanned(today.Key,today.Start);  // ↳ Eintrag im Verlauf.
        Must(plan!=null&&Ui.EventNote(today)=="Anlass: "+plan.Reason,"Termin nennt den Anlass · "+Ui.EventNote(today));  // ↳ Anlass aus dem Verlauf.
        foreach(var good in Valley.Content.Goods.Where(g=>MarketTape.Traded(g.Key)).Select(g=>g.Value.Name))  // ↳ Jeder Anlass mit jeder Ware passt höchstens um eine Schriftstufe kleiner.
            foreach(string reason in new[]{$"{good} steht an der Börse bei −18,0 %",$"{good} liegt dann auf dem Hof",$"Viel {good} am Markt",$"Nachfrage nach {good} bei −18,0 %"})  // ↳ Alle Anlässe mit Ware, längster Kurs.
                Must(Ui.MarketWidth("Anlass: "+reason,13)<=span,"Anlass passt nicht · "+reason);  // ↳ Write verkleinert bis 13 Punkt, erst dann wird gekürzt.
        Open("events");yield return 0;yield return 0;  // ↳ Kalender am Termintag.
        Must(Panel=="events"&&Ui.HasAction("Termin zeigen"),"Kalender zeigt den heutigen Termin");  // ↳ Mit Weg zum Ort.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Prüft den Kalender am Termintag.
        Shot("spielleitung-termin");  // ↳ Haltepunkt für die Bildprobe des Termins.
        Open("");yield return 0;  // ↳ Schließt den Kalender.

        // Klassisch gibt die Planung am nächsten Morgen zurück, eingetragene Termine bleiben.
        var booked=V.EventsAhead(V.F.Day+1,V.F.Day+Valley.EventHorizon).Where(e=>e.By=="leitung").Select(e=>(e.Key,e.Start)).ToArray();  // ↳ Kommende Termine der Spielleitung.
        Must(V.ConfigureMind("dynamics",new(Assistance.Classic)).Ok,"Bloom Dynamics klassisch");  // ↳ Wechsel wie im Fenster.
        Must(Act(V.Finish()),"Tagesabschluss");yield return 0;  // ↳ Nächster Morgen.
        Must(!V.EventsLed&&V.Director==null&&Council()&&booked.All(b=>V.EventsAhead(b.Start,b.Start).Any(e=>e.Key==b.Key&&e.Start==b.Start)),"Klassisch gibt die Planung an den Dorfrat zurück");  // ↳ Termine bleiben im Kalender.
        Must(Ui.FaceIssues.Count==issues,"Regeln für Bedienelemente · "+string.Join(" | ",Ui.FaceIssues.Skip(issues)));  // ↳ Keine neuen Befunde.
        GD.Print($"OK SPIELLEITUNG IM KALENDER · Übernahme am Morgen, Wahl des Tages in der Fußzeile, Anlass am Termintag nach {nights} Nächten, Rückgabe an den Dorfrat, {booked.Length} Termine behalten, {regions} Bereiche geprüft");  // ↳ Ergebniszeile.
    }  // ↳ Ende von DirectorChecks
}  // ↳ Ende von Main
