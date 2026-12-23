using Godot;  // ↳ Importiert Godot für die Ausgabe der Marker
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// BP-087.03 · Echo der Lieferungen im Talboten. Die Probe schließt auf einem neuen Hof mit Dorfplatz Einzelabholungen der
// Mühle ab, bis am Morgen nach einer Abholung eine Zeile im Talboten frei ist, öffnet ihn und prüft, dass das Echo dort
// in zwei Zeilen steht, beim Anzeigen nichts bucht und nach dem Laden gleich bleibt. Jedes Echo der Tabelle passt mit
// seinem Ort in zwei Zeilen der Spalte. Kurzlauf: --tal-lieferechos.
public partial class Main  // ↳ Clientprobe der Echos der Lieferungen
{  // ↳ Beginn von Main
    public IEnumerable<int> EchoChecks(){  // ↳ Probe im Talboten
        phase="Lieferechos";LoadWorld(Valley.NewFarm(263,"Probe",false));Open("");yield return 0;  // ↳ Neuer Hof mit Dorfplatz
        string echo="";int rounds=0;  // ↳ Sichtbares Echo und Zahl der Abholungen
        while(rounds<8&&echo==""){  // ↳ Höchstens acht Abholungen bis zu einem Morgen mit freier Zeile
            var q=V.DealQuote("radish",new(1,Valley.DealEvery){Start=2},quantity:2);rounds++;  // ↳ Ein Termin mit zwei Radieschen nach zwei Tagen
            Must(V.SignDeal(q).Ok,"Einzelabholung für Radieschen · "+q.Block);  // ↳ Vertrag wie im Fenster Lieferverträge
            while(V.F.Day<q.First)Must(V.Finish().Ok,"Tag bis zur Abholung");  // ↳ Bis zum Morgen des Abholtags
            Stock("radish",q.Units);Must(V.Finish().Ok,"Abholung am Abend");  // ↳ Ware für den Abend, danach der nächste Morgen
            Must(V.DeliveryEcho() is {Length:>0} line&&V.VillageNews()==line,"Echo am Morgen nach der Abholung · "+V.VillageNews());  // ↳ Das Echo nimmt die Stelle der Nachricht ein
            if(V.Edition().Contains(V.DeliveryEcho()))echo=V.DeliveryEcho();  // ↳ Mit freier Zeile im Talboten
            else Must(V.Finish().Ok,"Tag nach der Abholung");  // ↳ Sonst der nächste Vertrag ab morgen
        }  // ↳ Ende der Abholungen
        Must(echo!="","Echo im Talboten nach "+rounds+" Abholungen");  // ↳ Gefunden
        var saved=ValleyStore.Encode(V);  // ↳ Spielstand vor dem Anzeigen
        Open("paper");yield return 0;yield return 0;  // ↳ Der Talbote wie über die Werkzeugleiste
        Must(Panel=="paper"&&Ui.PaperRows(echo)==2,"Echo im Talboten in zwei Zeilen · "+echo);  // ↳ Gezeichnet wie die übrigen Meldungen
        int regions=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Keine Überlagerung, Beschriftungen ungekürzt
        Must(saved.SequenceEqual(ValleyStore.Encode(V)),"Anzeige verändert den Spielstand");  // ↳ Lesen bucht nichts und zieht nichts
        LoadWorld(ValleyStore.Decode(saved));yield return 0;Open("paper");yield return 0;yield return 0;  // ↳ Nach dem Laden wieder öffnen
        Must(V.DeliveryEcho()==echo&&V.VillageNews()==echo&&Ui.PaperRows(echo)==2,"Echo nach dem Laden · "+V.VillageNews());  // ↳ Dieselbe Zeile an derselben Stelle
        regions+=Ui.AuditPremium();  // ↳ Auch nach dem Laden ohne Überlagerung
        var wide=EchoBook.All.Select(r=>EchoBook.Place(r.Buyer)+" · "+r.Text).Where(l=>Ui.PaperFit(l)>2).ToList();  // ↳ Echos, die mehr als zwei Zeilen bräuchten
        Must(wide.Count==0,"Echo länger als zwei Zeilen · "+string.Join(" | ",wide));  // ↳ Jedes Echo passt
        GD.Print($"OK ECHO DER LIEFERUNGEN IM TALBOTEN · „{echo}“ am Morgen nach der {rounds}. Abholung der Mühle in zwei Zeilen, nach dem Laden gleich, "+  // ↳ Marker für das Register
            $"ohne Buchung, alle {EchoBook.All.Count} Echos in zwei Zeilen, {regions} Flächen ohne Überlagerung");  // ↳ Ende des Markers
    }  // ↳ Ende von EchoChecks
}  // ↳ Ende von Main
