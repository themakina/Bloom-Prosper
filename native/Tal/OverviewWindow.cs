using Bloom;
using Godot;
namespace Tal;

// Betriebsübersicht im Hofbuch (BP-106.02). Das Fenster zeigt die Zeilen aus Valley.Overview() und rechnet
// selbst nichts. Jede Zeile führt mit "Zeigen" an die Stelle, an der sich die Ursache ändern lässt. Nennt sie ein
// einzelnes Beet, einen Baum oder den Stall, führt "Zum Beet" dorthin in die Hofansicht, nennt sie eine Person,
// öffnet "Zur Person" sie im Fenster Personal. Lieferungen führt zum Lieferplan des Fachmarkts, wo Bestellungen
// unterwegs und Engpässe der Lieferanten stehen (StoreWindow.cs, supplyBoard). Fehlt Ware für die nächste
// Vertragslieferung, öffnet "Zeigen" den Dorfhandel gleich mit dem laufenden Liefervertrag (VillageMarket.cs, dealView).
public partial class Hud
{
    // Eigene Seite im Hofbuch hinter Kette (6) und Betrieb (7).
    internal const int OverviewTab=8;
    static readonly string[] overviewLevels=["ruhig","beachten","wichtig","dringend"];
    internal int ReviewTab=>reviewTab;
    internal int StaffPage=>staffTab;
    internal void OpenOverview()=>OpenReview(OverviewTab);
    // Für die Proben: Der Fachmarkt zeigt den Lieferplan.
    internal bool SupplyBoardOpen=>supplyBoard;

    void OverviewWindow()
    {
        var lines=V.Overview();
        Modal(233,65,1134,746,$"{S.Village}    /    Tag {F.Day}    /    {Euro.Show(F.Money)}","Betriebsübersicht");
        LinkButton(951,111,160,43,"Regeln",()=>OpenRules(),control:"Übersicht Regeln",
            advice:"Betriebsregeln melden sich in der Hofpost, sobald ein Beet zu trocken wird, Saat knapp wird oder Ernte reif ist.");
        LinkButton(781,111,160,43,"Ursachen",()=>OpenCauses(),control:"Übersicht Ursachen",
            advice:"Was Güte und Ernte jedes Beets bestimmt, aus derselben Rechnung wie Wachstum und Ernte.");
        LinkButton(1121,111,160,43,"Tagesbuch",()=>reviewTab=0,control:"Übersicht Tagesbuch");
        for(int i=0;i<lines.Count;i++){
            var line=lines[i];
            float y=192+i*62;
            Box(263,y+5,6,48,ChainTint(line.Level),3);
            T(line.Title,283,y+2,206,19,Ink,false,true);
            T(overviewLevels[line.Level],283,y+30,206,15,line.Level>=2?Rust:Fade);
            float width=line.Site>0||line.Person!=""?558:688;
            T(line.Value,499,y+2,width,19,Ink);
            T(line.Cause,499,y+30,width,15,Fade);
            if(line.Site>0){
                int site=line.Site;
                LinkButton(1067,y+7,130,44,PlaceLabel(site),()=>App.Inspect(site,true),size:16,control:"Übersicht Ort "+line.Title,
                    advice:"Zeigt diesen Ort in der Hofansicht und öffnet seine Angaben.");
            }else if(line.Person!=""){
                string key=line.Person;
                LinkButton(1067,y+7,130,44,"Zur Person",()=>OpenStaff(0,key),size:16,control:"Übersicht Person "+line.Title,
                    advice:"Öffnet diese Person im Fenster Personal.");
            }
            string target=line.Target;
            Button(1207,y+7,130,44,"Zeigen",()=>ShowOverview(target),size:16,control:"Übersicht "+line.Title,
                advice:OverviewAdvice(target));
        }
        T("Jede Zeile stammt aus dem laufenden Spielstand. Zeigen führt zur Ursache.",263,764,1074,16,Fade);
    }

    string PlaceLabel(int site)=>V.By(site)?.Kind switch{"apple"=>"Zum Baum","coop"=>"Zum Stall",_=>"Zum Beet"};

    static string OverviewAdvice(string target)=>target switch{
        "finance"=>"Öffnet die Hofkasse mit Kassenprognose.",
        "staff"=>"Öffnet das Team im Fenster Personal.",
        "tasks"=>"Öffnet die Aufgaben im Fenster Personal.",
        "freight"=>"Öffnet den Lieferplan im Fachmarkt mit den Bestellungen unterwegs.",
        "deal"=>"Öffnet den Liefervertrag im Dorfhandel.",
        "store"=>"Öffnet Handel und Vorräte.",
        "harvest"=>"Wählt die Ernte als Werkzeug.",
        "plants"=>"Öffnet den Gießplan.",
        "causes"=>"Öffnet die Ursachen für Güte und Ertrag je Beet.",
        _=>"Öffnet die Wirkungskette mit Ursache und Rat."
    };

    void ShowOverview(string target){
        switch(target){
            case "finance":OpenFinance();break;
            case "staff":OpenStaff();break;
            case "tasks":OpenStaff(1);break;
            case "freight":OpenStore();supplyBoard=true;break;
            case "deal":dealView=true;dealStamp=null;App.Open("village");break;
            case "store":App.Open("shop");break;
            case "harvest":App.SwitchTool("harvest");break;
            case "plants":App.SwitchTool("water");break;
            case "causes":OpenCauses();break;
            default:OpenChain("",target.StartsWith("chain:",StringComparison.Ordinal)?target[6..]:"");break;
        }
    }
}
