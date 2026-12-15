using Bloom;
namespace Tal;

public partial class Hud
{
    Shipment? originalLoad;
    LoadChoice[] loadChoices=[];

    void CompareLoads(){
        loadChoices=V.OtherLoads(draft);
        FreightTab(10);
    }
    void LoadingHelp(Manifest plan){
        (string title,Action go,string next) help=plan.Block switch{
            FreightBlock.Full=>("Kühlzelle öffnen",()=>{fridge=draft.Target;FreightTab(1);},
                "Weiche auf eine andere Zelle aus oder plane den Rücktransport zum Hof. Die Ware bleibt bis zur Abholung in ihrem Lager."),
            FreightBlock.Work=>("Arbeitsplan",()=>App.Open("jobs"),
                "Lass die Arbeit zuerst auslaufen. Wenn Mira keine Fahrt mehr frei hat, kannst du die Tour selbst übernehmen."),
            FreightBlock.Households or FreightBlock.Budget or FreightBlock.Demand=>("Nachfrage im Dorf",()=>FreightTab(4),
                "Wähle die Haushalte links einzeln aus oder prüfe eine andere Zusammenstellung. Der Bedarf allein garantiert noch keinen Kauf."),
            FreightBlock.Inspection=>("Prüfsperre ansehen",()=>{
                var saved=draft;
                OpenInspection(draft.Lot>0?draft.Lot:S.Lots.First(l=>l.Store==draft.Source&&l.HeldSince>0).Id);
                draft=saved;
            },"Kontrolliere Güte und Herkunft. Eine Prüfung hebt die Sperre erst nach deiner Bestätigung auf."),
            FreightBlock.Unfit=>("Chargen ansehen",()=>FreightTab(2),
                "Wähle frische Rohware, deren Haltbarkeit sich noch verlängern lässt. Alternativ kannst du die Ware direkt ins Dorf bringen."),
            _=>("Bestände prüfen",()=>FreightTab(2),
                "Prüfe, wo deine Ernte liegt und welche Portionen frei sind. Unterwegs, in der Küche oder zur Prüfung gebundene Ware bleibt gesperrt.")
        };
        T("Noch keine Ladung",655,235,702,28,Milk,false,true);
        Hint(plan.Reason,655,287,712,Sub,21,30);
        Button(655,391,315,46,help.title,help.go,true,true,true);
        if(plan.Block!=FreightBlock.Work)
            Button(982,391,408,46,"Alternativen prüfen",CompareLoads,false,true,true);
        T("Nächster Schritt",652,533,700,23,Ink,false,true);
        Hint(help.next,652,583,718,Fade,19,27);
        var goods=S.Lots.Where(l=>l.Store==draft.Source&&(draft.Lot==0||draft.Lot==l.Id)).ToArray();
        int free=goods.Where(l=>!V.IngredientHeld(l.K,l.Q)).Sum(V.Uncommitted);
        int fit=goods.Where(l=>!V.IngredientHeld(l.K,l.Q)&&Valley.Chillable(l)).Sum(V.Uncommitted);
        Box(650,695,745,65,new("e8efe7"),12);
        T($"{V.DepotName(draft.Source)}   ·   {goods.Sum(l=>l.N)} Stück in der Auswahl",666,728,354,17,Ink,false,true);
        T($"{free} frei   ·   {fit} davon kühlbar",1023,728,350,17,Green,false,false,true);
    }
    void LoadComparison(){
        T("Andere Touren",170,210,690,26,Ink,false,true);
        Button(1115,188,312,43,"Zurück zum Entwurf",()=>FreightTab(0));
        Hint(cachedTour!.Reason,170,260,1211,Rust,19,25);
        if(loadChoices.Length==0){
            Box(170,332,1258,243,Pine,18);
            T("Keine passende Ausweichfahrt gefunden",204,382,1127,26,Milk,false,true);
            Hint("Ändere Startlager, Charge oder Ziel in der Tourplanung. Die Vorschau lässt gesperrte Ware, Kapazitätsgrenzen und die Kassen der Haushalte unangetastet.",204,444,1070,Sub,20,29);
            Button(170,615,354,49,"Chargen ansehen",()=>FreightTab(2));
            Button(538,615,362,49,"Haushalte ansehen",()=>FreightTab(4));return;
        }
        int index=0;
        foreach(var choice in loadChoices){
            int y=305+137*index++;
            var p=choice.Plan;var o=p.Options;
            string dest=o.Target==Valley.Village?string.Join(" · ",p.Legs.Skip(1).Select(l=>S.People[l.Person].Name)):V.DepotName(o.Target);
            string lots=o.Lot==0?"Automatische Auswahl":"Charge #"+o.Lot;
            Box(170,y,1258,125,new("e8efe7"),15);
            T(choice.Title,192,y+28,665,21,Ink,false,true);
            T(V.DepotName(o.Source)+"   ›   "+dest,192,y+65,668,19,Green);
            T($"{lots}   ·   {p.Count} Stück   ·   {(o.Staff?V.Helper:V.Player).Name}",192,y+98,670,17,Fade);
            T($"ca. {Math.Ceiling(p.Budget)} Min.",879,y+46,211,20,Ink,false,true);
            T(o.Target==Valley.Village?Euro.Show(p.Value):"Umlagerung",879,y+81,210,18,Green);
            Button(1114,y+36,291,51,"Als Entwurf ansehen",()=>{
                originalLoad??=draft;draft=o;quoted=null;FreightTab(0);
            },true,control:"Alternative "+index);
        }
        T("Erst in der Tourplanung startest du die Fahrt. Dort kannst du zum ursprünglichen Entwurf zurückkehren.",171,748,1246,18,Fade);
    }
}
