using Godot;
using Bloom;
namespace Tal;

public partial class Main
{
    // Betriebsübersicht im Hofbuch (BP-106.02). Geprüft werden der Weg aus dem Hofbuch, eine Zeile mit
    // Zeigen je Bereich, die Regeln für Bedienelemente, dass Lesen den Hof nicht verändert, und dass jedes
    // Zeigen an seinem Ziel ankommt. Die Werte selbst prüft die Kernprobe OK BETRIEBSÜBERSICHT.
    IEnumerable<int> OverviewChecks(){
        phase="Betriebsübersicht";
        LoadWorld(Valley.Create(263));V.F.Money=400;Open("");yield return 0;
        var quiet=ValleyStore.Encode(V);
        // Über die Übersicht zurück aufs Tagesbuch, gleich welche Seite eine frühere Probe offen ließ.
        Ui.OpenOverview();yield return 0;yield return 0;
        Hit("Übersicht Tagesbuch");yield return 0;yield return 0;
        Must(Panel=="ledger"&&Ui.ReviewTab==0,"Zurück zum Tagesbuch");
        // Die Hofbuchseite mit der neuen Schaltfläche in der unteren Reihe hält dieselben Regeln ein.
        int regions=Ui.AuditPremium();
        Hit("Betriebsübersicht");yield return 0;yield return 0;
        var lines=V.Overview();
        Must(Panel=="ledger"&&Ui.ReviewTab==Hud.OverviewTab&&lines.Count==9&&lines.All(l=>Ui.HasAction("Übersicht "+l.Title)),"Eine Zeile je Bereich");
        regions+=Ui.AuditPremium();
        Open("");yield return 0;
        Must(ValleyStore.Encode(V).SequenceEqual(quiet),"Lesen änderte den Hof");

        int reached=0;
        foreach(var line in lines){
            Open("ledger");yield return 0;
            Ui.OpenOverview();yield return 0;yield return 0;
            Hit("Übersicht "+line.Title);yield return 0;yield return 0;
            bool ok=line.Target switch{
                "finance"=>Panel=="ledger"&&Ui.ReviewTab==3,
                "staff"=>Panel=="staff",
                "tasks"=>Panel=="staff"&&Ui.StaffPage==1,
                "freight"=>Panel=="freight",
                "store"=>Panel=="shop",
                "harvest"=>Tool=="harvest",
                "plants"=>Tool=="water"&&Panel=="waterplan",
                "causes"=>Panel=="ledger"&&Ui.ReviewTab==Hud.CausesTab,
                var t=>Panel=="ledger"&&Ui.ReviewTab==Hud.ChainTab&&"chain:"+Ui.ChainName==t
            };
            Must(ok,$"Ziel {line.Target} für {line.Title}");
            reached++;
            if(Tool!="look")SwitchTool("look");
            Open("");yield return 0;
        }
        GD.Print($"OK BETRIEBSÜBERSICHT IM HOFBUCH · {lines.Count} Zeilen · {reached} Ziele erreicht · Lesen ohne Wirkung · {regions} Bedienflächen geprüft");
    }
}
