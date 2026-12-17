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
                "freight"=>Panel=="shop"&&Ui.SupplyBoardOpen,
                "deal"=>Panel=="village"&&Ui.DealView,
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
        // Zwei Beete, eines trocken: Kritische Pflanzen nennt das Beet, und "Zum Beet" führt in der Hofansicht dorthin.
        var beds=new List<int>();
        for(int z=0;z<=12&&beds.Count<2;z+=2)for(int x=-2;x<=12&&beds.Count<2;x+=2){
            var c=new Cell(x,z);
            if(!V.Order("hoe",c).Ok)continue;
            for(int i=0;V.Busy&&i<4000;i++)V.Advance(.4);
            Must(V.Order("sow",c,"radish").Ok,"Aussaat");
            for(int i=0;V.Busy&&i<4000;i++)V.Advance(.4);
            beds.Add(V.At(c)!.Id);
        }
        Must(beds.Count==2,"Zwei Beete");
        foreach(int id in beds)V.F.Find(id)!.Soil.Moisture=5;
        Open("ledger");yield return 0;
        Ui.OpenOverview();yield return 0;yield return 0;
        var placed=V.Overview().Where(l=>l.Site>0).ToList();
        Must(placed.Any(l=>l.Key=="plants"&&beds.Contains(l.Site))&&placed.All(l=>Ui.HasAction("Übersicht Ort "+l.Title)),"Kritisches Beet mit Ort");
        regions+=Ui.AuditPremium();
        int jumps=0;
        foreach(var line in placed){
            Open("ledger");yield return 0;
            Ui.OpenOverview();yield return 0;yield return 0;
            Hit("Übersicht Ort "+line.Title);yield return 0;yield return 0;
            Must(Panel=="info"&&Selected==line.Site,$"Ort {line.Site} für {line.Title}");
            jumps++;
            Open("");yield return 0;
        }
        // Tomke fehlt heute: Personal nennt sie, und "Zur Person" öffnet sie im Fenster Personal.
        Must(V.Engage("tomke",Contract.Vollzeit).Ok,"Tomke eingestellt");
        V.S.Staff!.Crew.First(w=>w.Key=="tomke").Sick=V.F.Day;
        Open("ledger");yield return 0;
        Ui.OpenOverview();yield return 0;yield return 0;
        Must(V.Overview().Single(l=>l.Key=="staff").Person=="tomke"&&Ui.HasAction("Übersicht Person Personal"),"Fehlende Person mit Verweis");
        regions+=Ui.AuditPremium();
        Hit("Übersicht Person Personal");yield return 0;yield return 0;
        Must(Panel=="staff"&&Ui.StaffView.Person=="tomke","Zur Person");
        Open("");yield return 0;
        // Liefervertrag über Tomaten ohne Ware im Haus: Lieferungen ist wichtig, und Zeigen öffnet den Vertrag im Dorfhandel.
        Must(V.SignDeal(V.DealQuote("tomato")).Ok,"Liefervertrag geschlossen");
        Open("ledger");yield return 0;
        Ui.OpenOverview();yield return 0;yield return 0;
        var freight=V.Overview().Single(l=>l.Key=="freight");
        Must(freight.Level==2&&freight.Target=="deal"&&freight.Cause.StartsWith("Für die Vertragslieferung in ",StringComparison.Ordinal)&&
            Ui.HasAction("Übersicht Lieferungen"),"Gefährdete Vertragslieferung: "+freight.Cause);
        regions+=Ui.AuditPremium();
        Hit("Übersicht Lieferungen");yield return 0;yield return 0;
        Must(Panel=="village"&&Ui.DealView,"Zum Liefervertrag");
        Hit("Kaufanfragen");yield return 0;yield return 0;
        Must(!Ui.DealView,"Zurück zu den Anfragen");
        Open("");yield return 0;
        GD.Print($"OK BETRIEBSÜBERSICHT IM HOFBUCH · {lines.Count} Zeilen · {reached} Ziele erreicht · {jumps} Sprünge zum Beet · Sprung zur fehlenden Person · Lieferungen zum Lieferplan im Fachmarkt · Sprung zum gefährdeten Liefervertrag · Lesen ohne Wirkung · {regions} Bedienflächen geprüft");
    }
}
