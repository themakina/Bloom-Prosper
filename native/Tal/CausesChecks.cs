using Godot;
using Bloom;
namespace Tal;

public partial class Main
{
    // Ursachen für Güte und Ertrag im Hofbuch (BP-091.07, erste Stufe). Geprüft werden der Weg über die Übersicht,
    // die leere Seite, die Liste der bepflanzten Beete, die Wahl eines Beets, die Werte aus derselben Rechnung wie im
    // Kern, der Sprung in den Pflanzenverlauf des Beets, der Rückweg, die Zeile der erwarteten Ernten in der Übersicht
    // und die Regeln für Bedienelemente.
    IEnumerable<int> CausesChecks(){
        phase="Ursachen";
        LoadWorld(Valley.Create(263));V.F.Money=400;Open("");yield return 0;
        Ui.OpenOverview();yield return 0;yield return 0;
        Hit("Übersicht Ursachen");yield return 0;yield return 0;
        Must(Panel=="ledger"&&Ui.ReviewTab==Hud.CausesTab&&V.CropCauses().Count==0,"Leere Ursachenseite");
        int regions=Ui.AuditPremium();

        // Zwei Beete aus dem Startsaatgut, das zweite dicht gesät.
        Open("");yield return 0;
        var beds=new List<int>();
        for(int z=0;z<=12&&beds.Count<2;z+=2)for(int x=-2;x<=12&&beds.Count<2;x+=2){
            var c=new Cell(x,z);
            if(!V.Order("hoe",c).Ok)continue;
            for(int i=0;V.Busy&&i<4000;i++)V.Advance(.4);
            var sow=V.Order("sow",c,"radish",beds.Count==1?1:0);
            if(!sow.Ok)sow=V.Order("sow",c,"radish");
            Must(sow.Ok,"Aussaat: "+sow.Message);
            for(int i=0;V.Busy&&i<4000;i++)V.Advance(.4);
            beds.Add(V.At(c)!.Id);
        }
        Must(beds.Count==2,"Zwei Beete");
        Ui.OpenCauses();yield return 0;yield return 0;
        var list=V.CropCauses();
        Must(list.Count==2&&Ui.HasAction($"Ursachen Beet {beds[0]}")&&Ui.HasAction($"Ursachen Beet {beds[1]}"),"Beide Beete in der Liste");
        foreach(var c in list){
            var t=V.F.Find(c.Bed)!;
            Must(c.Grade==V.Game.Grade(t)&&c.Units==V.Game.HarvestUnits(t)&&c.GradeSum==c.Grade&&c.UnitSum==c.Units,$"Beet {c.Bed} wie im Kern");
        }
        regions+=Ui.AuditPremium();
        Hit($"Ursachen Beet {list[^1].Bed}");yield return 0;
        regions+=Ui.AuditPremium();
        Hit("Ursachen Pflanzenverlauf");yield return 0;
        Must(Panel=="nature"&&Ui.MeasuredSite==list[^1].Bed,"Pflanzenverlauf des gewählten Beets");
        Ui.OpenCauses();yield return 0;
        Hit("Ursachen Übersicht");yield return 0;
        Must(Panel=="ledger"&&Ui.ReviewTab==Hud.OverviewTab,"Zurück zur Übersicht");
        var harvest=V.Overview().Single(l=>l.Key=="harvest");
        var first=V.FirstRipening();
        int nights=first==null?0:Valley.NightsToRipe(first);
        Must(harvest.Target=="causes"&&first!=null&&harvest.Cause.StartsWith($"Zuerst reif: {first.Definition.Name}.",StringComparison.Ordinal)&&
            harvest.Value==$"{list.Sum(c=>c.Units)} Stück aus 2 Beeten, reif frühestens in {(nights==1?"einer Nacht":$"{nights} Nächten")}",
            "Erwartete Ernten in der Übersicht · "+harvest.Value+" · "+harvest.Cause);
        Hit("Übersicht Erwartete Ernten");yield return 0;
        Must(Panel=="ledger"&&Ui.ReviewTab==Hud.CausesTab,"Übersicht führt zu den Ursachen");
        Open("");yield return 0;
        GD.Print($"OK URSACHEN IM HOFBUCH · leere Seite · {list.Count} Beete mit Güte und erwarteter Ernte wie im Kern · Beet gewählt · Pflanzenverlauf des Beets · Rückweg zur Übersicht · erwartete Ernten der Übersicht führen hierher · {regions} Bedienflächen geprüft");
    }
}
