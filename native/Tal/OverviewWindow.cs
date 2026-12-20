using Bloom;  // ↳ Importiert Bloom
using Godot;  // ↳ Importiert Godot
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Betriebsübersicht im Hofbuch (BP-106.02). Das Fenster zeigt die Zeilen aus Valley.Overview() und rechnet
// selbst nichts. Jede Zeile führt mit "Zeigen" an die Stelle, an der sich die Ursache ändern lässt. Nennt sie ein
// einzelnes Beet, einen Baum oder den Stall, führt "Zum Beet" dorthin in die Hofansicht, nennt sie eine Person,
// öffnet "Zur Person" sie im Fenster Personal. Lieferungen führt zum Lieferplan des Fachmarkts, wo Bestellungen
// unterwegs und Engpässe der Lieferanten stehen (StoreWindow.cs, StorePane.Supply). Fehlt Ware für die nächste
// Vertragslieferung, öffnet "Zeigen" den Dorfhandel gleich mit dem laufenden Liefervertrag (VillageMarket.cs, dealView).
public partial class Hud  // ↳ Definiert die Klasse Hud
{  // ↳ Beginn von Hud
    // Eigene Seite im Hofbuch hinter Kette (6) und Betrieb (7).
    internal const int OverviewTab=8;  // ↳ Initialisiert OverviewTab mit 8
    static readonly string[] overviewLevels=["ruhig","beachten","wichtig","dringend"];  // ↳ Initialisiert overviewLevels mit ["ruhig","beachten","wichtig","dringend"]
    internal int ReviewTab=>reviewTab;  // ↳ ReviewTab liefert reviewTab
    internal int StaffPage=>staffTab;  // ↳ StaffPage liefert staffTab
    internal void OpenOverview()=>OpenReview(OverviewTab);  // ↳ OpenOverview liefert OpenReview(OverviewTab)
    // Für die Proben: Der Fachmarkt zeigt den Lieferplan.
    internal bool SupplyBoardOpen=>storePane==StorePane.Supply;  // ↳ Erkennt den geöffneten Lieferplan am aktiven Fachmarktreiter.

    void OverviewWindow()  // ↳ Definiert die Aktion OverviewWindow
    {  // ↳ Beginn von OverviewWindow
        var lines=V.Overview();  // ↳ Initialisiert lines mit V.Overview()
        Modal(233,65,1134,746,$"{S.Village}    /    Tag {F.Day}    /    {Euro.Show(F.Money)}","Betriebsübersicht");  // ↳ Ruft Modal auf
        LinkButton(951,111,160,43,"Regeln",()=>OpenRules(),control:"Übersicht Regeln",  // ↳ Ruft LinkButton auf
            advice:"Betriebsregeln melden sich in der Hofpost, sobald ein Beet zu trocken wird, Saat knapp wird oder Ernte reif ist.");  // ↳ Übergibt "Betriebsregeln melden sich in der Hofpost…
        LinkButton(781,111,160,43,"Ursachen",()=>OpenCauses(),control:"Übersicht Ursachen",  // ↳ Ruft LinkButton auf
            advice:"Was Güte und Ernte jedes Beets bestimmt, aus derselben Rechnung wie Wachstum und Ernte.");  // ↳ Übergibt "Was Güte und Ernte jedes Beets bestimmt,…
        LinkButton(1121,111,160,43,"Tagesbuch",()=>reviewTab=0,control:"Übersicht Tagesbuch");  // ↳ Ruft LinkButton auf
        for(int i=0;i<lines.Count;i++){  // ↳ Wiederholt den Schritt, solange i<lines.Count
            var line=lines[i];  // ↳ Initialisiert line mit lines[i]
            float y=192+i*62;  // ↳ Initialisiert y mit 192+i*62
            Box(263,y+5,6,48,ChainTint(line.Level),3);  // ↳ Ruft Box auf
            if(line.Target=="deal"&&V.OnTheRoad.Count>0)LinkButton(281,y-1,205,32,"Lieferungen   ↗",()=>ShowOverview("freight"),size:16,control:"Übersicht Nachschub",advice:"Zur Nachbestellung im Fachmarkt. Zeigen öffnet die Vertragslücke.");  // ↳ Die gefährdete Hofabholung bleibt das vorrangige Ziel.
            else T(line.Title,283,y+2,206,19,Ink,false,true);  // ↳ Ruft T auf
            T(overviewLevels[line.Level],283,y+30,206,15,line.Level>=2?Rust:Fade);  // ↳ Ruft T auf
            float width=line.Site>0||line.Person!=""?558:688;  // ↳ Initialisiert width mit je nach line.Site>0||line.Person!… entweder 558 oder 688
            T(line.Value,499,y+2,width,19,Ink);  // ↳ Ruft T auf
            T(line.Cause,499,y+30,width,15,Fade);  // ↳ Ruft T auf
            if(line.Site>0){  // ↳ Führt den Zweig aus, wenn line.Site>0
                int site=line.Site;  // ↳ Initialisiert site mit line.Site
                LinkButton(1067,y+7,130,44,PlaceLabel(site),()=>App.Inspect(site,true),size:16,control:"Übersicht Ort "+line.Title,  // ↳ Ruft LinkButton auf
                    advice:"Zeigt diesen Ort in der Hofansicht und öffnet seine Angaben.");  // ↳ Übergibt "Zeigt diesen Ort in der Hofansicht und…
            }else if(line.Person!=""){  // ↳ Ende von Bedingung line.Site>0
                string key=line.Person;  // ↳ Initialisiert key mit line.Person
                LinkButton(1067,y+7,130,44,"Zur Person",()=>OpenStaff(0,key),size:16,control:"Übersicht Person "+line.Title,  // ↳ Ruft LinkButton auf
                    advice:"Öffnet diese Person im Fenster Personal.");  // ↳ Übergibt "Öffnet diese Person im Fenster Personal."
            }  // ↳ Ende von Bedingung line.Person!=""
            string target=line.Target;  // ↳ Initialisiert target mit line.Target
            Button(1207,y+7,130,44,"Zeigen",()=>ShowOverview(target),size:16,control:"Übersicht "+line.Title,  // ↳ Bietet „Zeigen“ als Aktion an
                advice:OverviewAdvice(target));  // ↳ Übergibt OverviewAdvice(target)
        }  // ↳ Ende von Zählschleife
        T("Zeigen führt zur Ursache. Der Ernteplan ordnet alle bepflanzten Beete nach Tagen.",263,764,805,16,Fade);  // ↳ Erklärt den zusätzlichen Überblick ohne das Ziel einer bestehenden Zeile zu ändern.
        Button(1097,743,240,44,"Ernteplan",OpenHarvestCalendar,size:17,control:"Ernteplan",advice:"Vergleiche früheste Reife, Güte und Ertrag für jedes Beet.");  // ↳ Öffnet die Tagesgruppen direkt in der pausierten Übersicht.
    }  // ↳ Ende von OverviewWindow

    string PlaceLabel(int site)=>V.By(site)?.Kind switch{"apple"=>"Zum Baum","coop"=>"Zum Stall",_=>"Zum Beet"};  // ↳ PlaceLabel liefert den passenden Fall für V.By(site)?.Kind

    static string OverviewAdvice(string target)=>target switch{  // ↳ OverviewAdvice liefert den passenden Fall für target
        "finance"=>"Öffnet die Hofkasse mit Kassenprognose.",  // ↳ Für "finance" gilt "Öffnet die Hofkasse mit Kassenprognose."
        "staff"=>"Öffnet das Team im Fenster Personal.",  // ↳ Für "staff" gilt "Öffnet das Team im Fenster Personal."
        "tasks"=>"Öffnet die Aufgaben im Fenster Personal.",  // ↳ Für "tasks" gilt "Öffnet die Aufgaben im Fenster Personal."
        "freight"=>"Öffnet den Lieferplan im Fachmarkt mit den Bestellungen unterwegs.",  // ↳ Für "freight" gilt "Öffnet den Lieferplan im Fachmarkt mit…
        "deal"=>"Vergleiche im Dorfhandel Lager, erwartete Ernte und fehlende Stücke bis zum Abholabend.",  // ↳ Verweist zur Ursache der Warnung in der Wochenliste.
        "store"=>"Öffnet Handel und Vorräte.",  // ↳ Für "store" gilt "Öffnet Handel und Vorräte."
        "harvest"=>"Wählt die Ernte als Werkzeug.",  // ↳ Für "harvest" gilt "Wählt die Ernte als Werkzeug."
        "plants"=>"Öffnet den Gießplan.",  // ↳ Für "plants" gilt "Öffnet den Gießplan."
        "causes"=>"Öffnet die Ursachen für Güte und Ertrag je Beet.",  // ↳ Für "causes" gilt "Öffnet die Ursachen für Güte und Ertrag…
        _=>"Öffnet die Wirkungskette mit Ursache und Rat."  // ↳ Für _ gilt "Öffnet die Wirkungskette mit Ursache und…
    };  // ↳ Ende von OverviewAdvice

    void ShowOverview(string target){  // ↳ Definiert die Aktion ShowOverview
        switch(target){  // ↳ Wählt den Fall für target
            case "finance":OpenFinance();break;  // ↳ Behandelt den Wert "finance"
            case "staff":OpenStaff();break;  // ↳ Behandelt den Wert "staff"
            case "tasks":OpenStaff(1);break;  // ↳ Behandelt den Wert "tasks"
            case "freight":  // ↳ Eine Nachbestellung des Marktes darf den privaten Warenkorb nicht ändern.
                var farm=V;var parent=detailReturn;bool rest=reviewBack;var focus=farm.SupplyFocus();  // ↳ Erneut am tatsächlichen Hof prüfen.
                OpenStore(pane:StorePane.Supply);  // ↳ Ohne Artikelschlüssel öffnen, damit keine Einkaufsposition hinzukommt.
                if(focus.Load is {} load){product=load.Key;storeQty=shoppingList.Find(x=>x.Key==product)?.Units??1;}  // ↳ Auch die Regalauskunft betrifft die betroffene Ware.
                overviewOrder=focus.Load;overviewArrival=focus.Day;  // ↳ Vollständige Sendung einschließlich ursprünglicher Fälligkeit und Menge.
                detailReturn=(farm,"Zur Betriebsübersicht",()=>{  // ↳ Der Einstieg in die Übersicht kann selbst einen Rückweg haben.
                    if(V!=farm)return;OpenReview(OverviewTab,rest);detailReturn=parent;  // ↳ Bei Hofwechsel keine fremde Bestellung oder Navigation übernehmen.
                });  // ↳ Ende des Rückwegs.
                break;  // ↳ Kein Wechsel in einen anderen Handelsbereich.  // ↳ Öffnet den Lieferplan direkt über die Hofübersicht.
            case "deal":dealView=true;dealStamp=null;App.Open("village");SelectAgreement(V.DealPriority().Contract);break;  // ↳ Behandelt den Wert "deal"
            case "store":App.Open("shop");break;  // ↳ Behandelt den Wert "store"
            case "harvest":App.SwitchTool("harvest");break;  // ↳ Behandelt den Wert "harvest"
            case "plants":App.SwitchTool("water");break;  // ↳ Behandelt den Wert "plants"
            case "causes":OpenCauses();break;  // ↳ Behandelt den Wert "causes"
            default:OpenChain("",target.StartsWith("chain:",StringComparison.Ordinal)?target[6..]:"");break;  // ↳ Behandelt alle übrigen Werte
        }  // ↳ Ende von Fallunterscheidung für target
    }  // ↳ Ende von ShowOverview
}  // ↳ Ende von Hud
