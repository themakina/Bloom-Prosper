using Godot;  // ↳ Importiert Godot für die Ausgabe der Marker
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// BP-087.01 · Nachrichten aus dem Dorf im Talboten. Die Probe sucht auf einem neuen Hof mit Dorfplatz einen Morgen mit
// freier vierter Zeile, öffnet den Talboten und prüft, dass die Nachricht des Kerns dort in zwei Zeilen steht, beim
// Anzeigen nichts bucht und nach dem Laden gleich bleibt. Jede Nachricht der Tabelle passt in zwei Zeilen der Spalte.
// Kurzlauf: --tal-dorfnachrichten.
public partial class Main  // ↳ Clientprobe der Nachrichten aus dem Dorf
{  // ↳ Beginn von Main
    public IEnumerable<int> NewsChecks(){  // ↳ Probe im Talboten
        phase="Dorfnachrichten";LoadWorld(Valley.NewFarm(263,"Probe",false));Open("");yield return 0;  // ↳ Neuer Hof mit Dorfplatz
        for(int i=0;i<30&&!V.Edition().Contains(V.VillageNews());i++)Must(V.Finish().Ok,"Tag bis zu einer freien Zeile");  // ↳ Höchstens dreißig Tage bis zu einer Nachricht
        string news=V.VillageNews();  // ↳ Heutige Nachricht aus dem Kern
        Must(news!=""&&V.Edition().Contains(news),"Morgen mit Nachricht · "+news);  // ↳ Die Ausgabe des Kerns enthält sie
        var saved=ValleyStore.Encode(V);  // ↳ Spielstand vor dem Anzeigen
        Open("paper");yield return 0;yield return 0;  // ↳ Der Talbote wie über die Werkzeugleiste
        Must(Panel=="paper"&&Ui.PaperRows(news)==2,"Nachricht im Talboten in zwei Zeilen · "+news);  // ↳ Gezeichnet wie die übrigen Meldungen
        int regions=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Keine Überlagerung, Beschriftungen ungekürzt
        Must(saved.SequenceEqual(ValleyStore.Encode(V)),"Anzeige verändert den Spielstand");  // ↳ Lesen bucht nichts und zieht nichts
        LoadWorld(ValleyStore.Decode(saved));yield return 0;Open("paper");yield return 0;yield return 0;  // ↳ Nach dem Laden wieder öffnen
        Must(V.VillageNews()==news&&Ui.PaperRows(news)==2,"Nachricht nach dem Laden · "+V.VillageNews());  // ↳ Dieselbe Zeile an derselben Stelle
        regions+=Ui.AuditPremium();  // ↳ Auch nach dem Laden ohne Überlagerung
        var wide=NewsBook.All.Where(r=>Ui.PaperFit(r.Line)>2).Select(r=>r.Line).ToList();  // ↳ Nachrichten, die mehr als zwei Zeilen bräuchten
        Must(wide.Count==0,"Nachricht länger als zwei Zeilen · "+string.Join(" | ",wide));  // ↳ Jede Nachricht passt
        GD.Print($"OK DORFNACHRICHTEN IM TALBOTEN · „{news}“ in zwei Zeilen, nach dem Laden gleich, ohne Buchung, "+  // ↳ Marker für das Register
            $"alle {NewsBook.All.Count} Nachrichten in zwei Zeilen, {regions} Flächen ohne Überlagerung");  // ↳ Ende des Markers
    }  // ↳ Ende von NewsChecks
}  // ↳ Ende von Main
