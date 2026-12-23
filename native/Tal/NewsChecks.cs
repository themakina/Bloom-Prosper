using Godot;  // ↳ Importiert Godot für die Ausgabe der Marker
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// BP-087.01 · Nachrichten aus dem Dorf im Talboten. Die Probe sucht auf einem neuen Hof mit Dorfplatz einen Morgen mit
// freier vierter Zeile, öffnet den Talboten und prüft, dass die Nachricht des Kerns dort in zwei Zeilen steht, beim
// Anzeigen nichts bucht und nach dem Laden gleich bleibt. Jede Nachricht der Tabelle passt in zwei Zeilen der Spalte.
// Kurzlauf: --tal-dorfnachrichten.
// BP-087.02 · Danach sucht die Probe einen Morgen mit einer Nachricht zur Wetterlage, zeigt sie im Talboten und setzt die
// Meldungen des Kerns auf Preis, Ernte und Wetter, bei freier Kopfzeile auch Hofküche. Die Nachricht steht dann an Stelle
// der Erntezeile, alle Meldungen passen ohne Überlagerung, danach ist der Spielstand unverändert.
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
        foreach(int frame in WeatherNewsChecks())yield return frame;  // ↳ Nachrichten zur Wetterlage (BP-087.02)
    }  // ↳ Ende von NewsChecks

    // Ein Morgen mit Nachricht zur Wetterlage und höchstens einer Zeile darüber, damit Preis, Ernte und Wetter daneben passen.
    bool LageMorning(){  // ↳ Prüft den heutigen Morgen
        string line=V.VillageNews();var edition=V.Edition().ToList();  // ↳ Nachricht und Ausgabe
        var row=NewsBook.All.FirstOrDefault(r=>r.Line==line);  // ↳ Zeile der Tabelle
        return row!=null&&NewsBook.Situations.Contains(row.Weather)&&edition.Contains(line)&&edition.IndexOf(line)<=1&&V.F.World.News.Count>=2;  // ↳ Lage sichtbar, Platz für die Platzprobe
    }  // ↳ Ende von LageMorning

    IEnumerable<int> WeatherNewsChecks(){  // ↳ Nachricht zur Wetterlage im Talboten
        phase="Dorfnachrichten zur Wetterlage";LoadWorld(Valley.NewFarm(263,"Probe",false));Open("");yield return 0;  // ↳ Neuer Hof mit Frost im Frühling und Trockenheit im Sommer
        for(int i=0;i<80&&!LageMorning();i++)Must(V.Finish().Ok,"Tag bis zu einer Nachricht zur Wetterlage");  // ↳ Höchstens achtzig Tage
        string news=V.VillageNews(),lage=V.NewsSituation;  // ↳ Nachricht und Lage des Morgens
        Must(LageMorning()&&lage!="",$"Morgen mit Nachricht zur Wetterlage · {news} · {lage}");  // ↳ Gefunden
        var saved=ValleyStore.Encode(V);int taken=V.Edition().ToList().IndexOf(news);  // ↳ Spielstand und Zeilen über der Nachricht
        Open("paper");yield return 0;yield return 0;  // ↳ Der Talbote wie über die Werkzeugleiste
        Must(Panel=="paper"&&Ui.PaperRows(news)==2,"Nachricht zur Lage in zwei Zeilen · "+news);  // ↳ Gezeichnet wie die übrigen Meldungen
        int regions=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Keine Überlagerung, Beschriftungen ungekürzt
        var keep=V.F.World.News.ToList();string harvest="Auf dem Hof wurden gestern 12 Produkte eingesammelt.";  // ↳ Echte Meldungen und eine Erntezeile wie im Kern
        List<string> full=taken==0?[keep[0],"In der Hofküche fertig geworden: Erdbeermarmelade.",harvest,keep[^1]]:[keep[0],harvest,keep[^1]];  // ↳ Mit Hofküche, wenn keine Kopfzeile darüber steht
        V.F.World.News.Clear();V.F.World.News.AddRange(full);yield return 0;yield return 0;  // ↳ Volle Meldungen des Kerns im Talboten
        var edition=V.Edition().ToList();  // ↳ Ausgabe mit voller Meldungsliste
        Must(edition.Count==4&&edition.Contains(news)&&!edition.Any(Valley.HarvestLine)&&Ui.PaperRows(news)==2&&(taken>0||edition.Contains(full[1])),  // ↳ Nur die Erntezeile weicht
            "Nachricht an Stelle der Erntezeile · "+string.Join(" | ",edition));  // ↳ Fehlermeldung mit Ausgabe
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Vier Meldungen ohne Überlagerung
        V.F.World.News.Clear();V.F.World.News.AddRange(keep);yield return 0;  // ↳ Echte Meldungen zurück
        Must(saved.SequenceEqual(ValleyStore.Encode(V)),"Anzeige verändert den Spielstand");  // ↳ Lesen bucht nichts und zieht nichts
        GD.Print($"OK DORFNACHRICHTEN ZUR WETTERLAGE IM TALBOTEN · „{news}“ am Morgen mit {NewsBook.SituationName(lage)} in zwei Zeilen, mit Preis, "+(taken==0?"Hofküche, ":"")+  // ↳ Marker für das Register
            $"Ernte und Wetter vier Meldungen ohne Erntezeile, {regions} Flächen ohne Überlagerung, Spielstand unverändert");  // ↳ Ende des Markers
    }  // ↳ Ende von WeatherNewsChecks
}  // ↳ Ende von Main
