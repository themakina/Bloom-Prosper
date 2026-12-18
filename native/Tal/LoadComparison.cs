using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Hud  // ↳ Definiert die Klasse Hud
{  // ↳ Beginn von Hud
    Shipment? originalLoad;  // ↳ Legt originalLoad vom Typ Shipment? an
    LoadChoice[] loadChoices=[];  // ↳ Initialisiert loadChoices mit []

    void CompareLoads(){  // ↳ Definiert die Aktion CompareLoads
        loadChoices=V.OtherLoads(draft);  // ↳ Setzt loadChoices auf V.OtherLoads(draft)
        FreightTab(10);  // ↳ Ruft FreightTab mit 10 auf
    }  // ↳ Ende von CompareLoads
    void LoadingHelp(Manifest plan){  // ↳ Definiert die Aktion LoadingHelp
        (string title,Action go,string next) help=plan.Block switch{  // ↳ Initialisiert help mit den passenden Fall für plan.Block
            FreightBlock.Full=>("Kühlzelle öffnen",()=>{fridge=draft.Target;FreightTab(1);},  // ↳ Für FreightBlock.Full gilt ("Kühlzelle öffnen",()=>{fridge=draft…
                "Weiche auf eine andere Zelle aus oder plane den Rücktransport zum Hof. Die Ware bleibt bis zur Abholung in ihrem Lager."),  // ↳ Übergibt "Weiche auf eine andere Zelle aus oder…
            FreightBlock.Work=>("Arbeitsplan",()=>App.Open("jobs"),  // ↳ Für FreightBlock.Work gilt ("Arbeitsplan",()=>App.Open("jobs"), "Lass…
                "Lass die Arbeit zuerst auslaufen. Wenn Mira keine Fahrt mehr frei hat, kannst du die Tour selbst übernehmen."),  // ↳ Übergibt "Lass die Arbeit zuerst auslaufen. Wenn…
            FreightBlock.Households or FreightBlock.Budget or FreightBlock.Demand=>("Nachfrage im Dorf",()=>FreightTab(4),  // ↳ Für FreightBlock.Households or… gilt ("Nachfrage im Dorf",()=>FreightTab(4),…
                "Wähle die Haushalte links einzeln aus oder prüfe eine andere Zusammenstellung. Der Bedarf allein garantiert noch keinen Kauf."),  // ↳ Übergibt "Wähle die Haushalte links einzeln aus…
            FreightBlock.Inspection=>("Prüfsperre ansehen",()=>{  // ↳ Für FreightBlock.Inspection gilt ("Prüfsperre ansehen",()=>{ var saved…
                var saved=draft;  // ↳ Initialisiert saved mit draft
                OpenInspection(draft.Lot>0?draft.Lot:S.Lots.First(l=>l.Store==draft.Source&&l.HeldSince>0).Id);  // ↳ Ruft OpenInspection auf
                draft=saved;  // ↳ Setzt draft auf saved
            },"Kontrolliere Güte und Herkunft. Eine Prüfung hebt die Sperre erst nach deiner Bestätigung auf."),  // ↳ Ende von anonyme Funktion
            FreightBlock.Unfit=>("Chargen ansehen",()=>FreightTab(2),  // ↳ Für FreightBlock.Unfit gilt ("Chargen ansehen",()=>FreightTab(2),…
                "Wähle frische Rohware, deren Haltbarkeit sich noch verlängern lässt. Alternativ kannst du die Ware direkt ins Dorf bringen."),  // ↳ Übergibt "Wähle frische Rohware, deren Haltbarkeit…
            _=>("Bestände prüfen",()=>FreightTab(2),  // ↳ Für _ gilt ("Bestände prüfen",()=>FreightTab(2),…
                "Prüfe, wo deine Ernte liegt und welche Portionen frei sind. Unterwegs, in der Küche oder zur Prüfung gebundene Ware bleibt gesperrt.")  // ↳ Übergibt "Prüfe, wo deine Ernte liegt und welche…
        };  // ↳ Ende von LoadingHelp
        T("Noch keine Ladung",655,235,702,28,Milk,false,true);  // ↳ Zeichnet den Text „Noch keine Ladung“
        Hint(plan.Reason,655,287,712,Sub,21,30);  // ↳ Ruft Hint auf
        Button(655,391,315,46,help.title,help.go,true,true,true);  // ↳ Ruft Button auf
        if(plan.Block!=FreightBlock.Work)  // ↳ Bietet „Alternativen prüfen“ als Aktion an, falls plan.Block!=FreightBlock.Work
            Button(982,391,408,46,"Alternativen prüfen",CompareLoads,false,true,true);  // ↳ Bietet „Alternativen prüfen“ als Aktion an
        T("Nächster Schritt",652,533,700,23,Ink,false,true);  // ↳ Zeichnet den Text „Nächster Schritt“
        Hint(help.next,652,583,718,Fade,19,27);  // ↳ Ruft Hint auf
        var goods=S.Lots.Where(l=>l.Store==draft.Source&&(draft.Lot==0||draft.Lot==l.Id)).ToArray();  // ↳ Initialisiert goods mit ein Array aus S.Lots.Where(l=>l.Store==draft.Source&&…
        int free=goods.Where(l=>!V.IngredientHeld(l.K,l.Q)).Sum(V.Uncommitted);  // ↳ Initialisiert free mit die Summe für goods.Where(l=>!V.IngredientHeld(l.K,l.Q))
        int fit=goods.Where(l=>!V.IngredientHeld(l.K,l.Q)&&Valley.Chillable(l)).Sum(V.Uncommitted);  // ↳ Initialisiert fit mit die Summe für goods.Where(l=>!V.IngredientHeld(l.K,l.Q…
        Box(650,695,745,65,new("e8efe7"),12);  // ↳ Ruft Box auf
        T($"{V.DepotName(draft.Source)}   ·   {goods.Sum(l=>l.N)} Stück in der Auswahl",666,728,354,17,Ink,false,true);  // ↳ Ruft T auf
        T($"{free} frei   ·   {fit} davon kühlbar",1023,728,350,17,Green,false,false,true);  // ↳ Ruft T auf
    }  // ↳ Ende von LoadingHelp
    void LoadComparison(){  // ↳ Definiert die Aktion LoadComparison
        T("Andere Touren",170,210,690,26,Ink,false,true);  // ↳ Zeichnet den Text „Andere Touren“
        Button(1115,188,312,43,"Zurück zum Entwurf",()=>FreightTab(0));  // ↳ Bietet „Zurück zum Entwurf“ als Aktion an
        Hint(cachedTour!.Reason,170,260,1211,Rust,19,25);  // ↳ Ruft Hint auf
        if(loadChoices.Length==0){  // ↳ Führt den Zweig aus, wenn loadChoices.Length==0
            Box(170,332,1258,243,Pine,18);  // ↳ Ruft Box auf
            T("Keine passende Ausweichfahrt gefunden",204,382,1127,26,Milk,false,true);  // ↳ Zeichnet den Text „Keine passende Ausweichfahrt gefunden“
            Hint("Ändere Startlager, Charge oder Ziel in der Tourplanung. Die Vorschau lässt gesperrte Ware, Kapazitätsgrenzen und die Kassen der Haushalte unangetastet.",204,444,1070,Sub,20,29);  // ↳ Ruft Hint auf
            Button(170,615,354,49,"Chargen ansehen",()=>FreightTab(2));  // ↳ Bietet „Chargen ansehen“ als Aktion an
            Button(538,615,362,49,"Haushalte ansehen",()=>FreightTab(4));return;  // ↳ Bietet „Haushalte ansehen“ als Aktion an
        }  // ↳ Ende von Bedingung loadChoices.Length==0
        int index=0;  // ↳ Initialisiert index mit 0
        foreach(var choice in loadChoices){  // ↳ Verarbeitet jedes choice aus loadChoices
            int y=305+137*index++;  // ↳ Initialisiert y mit 305+137*index++
            var p=choice.Plan;var o=p.Options;  // ↳ Initialisiert p mit choice.Plan
            string dest=o.Target==Valley.Village?string.Join(" · ",p.Legs.Skip(1).Select(l=>S.People[l.Person].Name)):V.DepotName(o.Target);  // ↳ Initialisiert dest mit je nach o.Target==Valley.Village entweder string.Join(" · "… oder V.DepotName(o…
            string lots=o.Lot==0?"Automatische Auswahl":"Charge #"+o.Lot;  // ↳ Initialisiert lots mit je nach o.Lot==0 entweder "Automatische… oder "Charge #"+o.Lot
            Box(170,y,1258,125,new("e8efe7"),15);  // ↳ Ruft Box auf
            T(choice.Title,192,y+28,665,21,Ink,false,true);  // ↳ Ruft T auf
            T(V.DepotName(o.Source)+"   ›   "+dest,192,y+65,668,19,Green);  // ↳ Ruft T auf
            T($"{lots}   ·   {p.Count} Stück   ·   {(o.Staff?V.Helper:V.Player).Name}",192,y+98,670,17,Fade);  // ↳ Ruft T auf
            T($"ca. {Math.Ceiling(p.Budget)} Min.",879,y+46,211,20,Ink,false,true);  // ↳ Ruft T auf
            T(o.Target==Valley.Village?Euro.Show(p.Value):"Umlagerung",879,y+81,210,18,Green);  // ↳ Ruft T auf
            Button(1114,y+36,291,51,"Als Entwurf ansehen",()=>{  // ↳ Bietet „Als Entwurf ansehen“ als Aktion an
                originalLoad??=draft;draft=o;quoted=null;FreightTab(0);  // ↳ Setzt originalLoad nur dann auf draft, wenn der Wert fehlt
            },true,control:"Alternative "+index);  // ↳ Ende von anonyme Funktion
        }  // ↳ Ende von Schleife über loadChoices
        T("Erst in der Tourplanung startest du die Fahrt. Dort kannst du zum ursprünglichen Entwurf zurückkehren.",171,748,1246,18,Fade);  // ↳ Ruft T auf
    }  // ↳ Ende von LoadComparison
}  // ↳ Ende von Hud
