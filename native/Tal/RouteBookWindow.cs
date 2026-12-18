using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Hud  // ↳ Definiert die Klasse Hud
{  // ↳ Beginn von Hud
    int repeatDays,routeListPage,confirmRoute;  // ↳ Legt repeatDays, routeListPage, confirmRoute vom Typ int an
    string RouteName(Shipment r)=>V.DepotName(r.Source)+"   ›   "+(r.Target==Valley.Village?  // ↳ RouteName liefert V.DepotName(r.Source)+" › "+(r.Target=…
        string.Join(", ",V.Buyers.Where(a=>(r.Mask&(1<<(a.Id-2)))!=0).Select(a=>a.Name)):V.DepotName(r.Target));  // ↳ Ruft string.Join auf
    string CrewName(Shipment s)=>(s.Staff?"Mira":S.Name)+$"   ·   bis {s.Limit} Stück";  // ↳ CrewName liefert (s.Staff?"Mira":S.Name)+$" · bis {s.Limit}…
    string SortName(Shipment s)=>(s.Revenue?"Warenwert":"Fälligkeit")+(s.Target==Valley.Village?s.Fastest?"   ·   schnellste Runde":"   ·   höchster Erlös":"");  // ↳ SortName liefert (s.Revenue?"Warenwert":"Fälligkeit")+(s…
    void PlanBook(){  // ↳ Definiert die Aktion PlanBook
        var current=V.FindRoute(draft);  // ↳ Initialisiert current mit V.FindRoute(draft)
        string reason=V.PlanObstacle(draft);  // ↳ Initialisiert reason mit V.PlanObstacle(draft)
        T("Aktueller Entwurf",170,213,465,24,Ink,false,true);  // ↳ Zeichnet den Text „Aktueller Entwurf“
        Box(169,251,457,181,Pine,16);  // ↳ Ruft Box auf
        T(RouteName(draft),189,285,418,20,Milk,false,true);  // ↳ Ruft T auf
        T(CrewName(draft),189,324,418,18,Sub);  // ↳ Ruft T auf
        T(SortName(draft),189,358,418,17,Sub);  // ↳ Ruft T auf
        T(current==null?"Neue Vorlage":$"Gespeichert als Plan #{current.Id}",189,398,411,17,Ochre);  // ↳ Ruft T auf
        T("Erinnerung",170,471,199,20,Green,false,true);  // ↳ Zeichnet den Text „Erinnerung“
        T(repeatDays==0?"Nur manuell":repeatDays==1?"Täglich":$"Alle {repeatDays} Tage",381,472,241,18,Green,false,false,true);  // ↳ Ruft T auf
        RangeField("tour.days","Abstand",170,498,454,repeatDays,0,56,n=>repeatDays=n,"Tage",hint:"0 bedeutet nur manuell. Der Termin läuft ab der letzten vollständig abgeschlossenen Tour.");  // ↳ Ruft RangeField auf
        Hint(reason!=""?reason:"Der Plan merkt sich die Einstellungen. Waren, Preise und Wege werden vor jeder Fahrt neu berechnet. Bestätige die Tour selbst, auch wenn Mira hilft.",170,572,440,reason==""?Fade:Rust,17,23);  // ↳ Ruft Hint auf
        Button(170,678,452,47,current==null?"Entwurf speichern":current.Interval==repeatDays?"Schon gespeichert":"Erinnerung ändern",()=>{  // ↳ Bietet „Lieferplan speichern“ als Aktion an
            if(App.Act(V.SaveRoute(draft,repeatDays)))confirmRoute=routeListPage=0;  // ↳ Setzt confirmRoute auf routeListPage=0, falls App.Act(V.SaveRoute(draft,repeatDays))
        },  // ↳ Ende von anonyme Funktion
            blocked:(reason==""&&current?.Interval!=repeatDays)?null:reason!=""?reason:"Dieser Plan ist bereits gespeichert.",primary:true,control:"Lieferplan speichern");  // ↳ Übergibt (reason==""&&current?.Interval!=repeatDays…
        Button(170,735,452,42,"Zur Planung",()=>FreightTab(0));  // ↳ Bietet „Zur Planung“ als Aktion an
        var plans=V.RouteBook.OrderBy(x=>x.Next==0?int.MaxValue:x.Next).ThenBy(x=>x.Id).ToArray();  // ↳ Initialisiert plans mit ein Array aus V.RouteBook.OrderBy(x=>x.Next==0?int…
        routeListPage=Math.Clamp(routeListPage,0,Math.Max(0,(plans.Length-1)/3));  // ↳ Setzt routeListPage auf den begrenzten Wert aus (routeListPage,0,Math.Max(0,(plans…
        PageBar($"Lieferpläne   ·   {V.DueRoutes} fällig",664,196,758,plans.Length,routeListPage,3,n=>{routeListPage=n;confirmRoute=0;});  // ↳ Ruft PageBar auf
        if(plans.Length==0){  // ↳ Führt den Zweig aus, wenn plans.Length==0
            T("Einmal planen, wiederverwenden",665,314,729,26,Ink,false,true);  // ↳ Zeichnet den Text „Einmal planen, wiederverwenden“
            Hint("Wähle unter „Tour planen“ die Abholstelle, die Menge und zum Beispiel nur zwei Haushalte. Speichere hier die Runde ohne feste Charge. Das geht auch mit leerem Lager.",666,381,637,Fade,20,30);  // ↳ Ruft Hint auf
            T("Kein automatischer Kauf. Keine laufende Gebühr.",666,540,709,18,Green);return;  // ↳ Zeichnet den Text „Kein automatischer Kauf. Keine laufende Gebühr.“
        }  // ↳ Ende von Bedingung plans.Length==0
        int row=0;  // ↳ Initialisiert row mit 0
        foreach(var plan in plans.Skip(routeListPage*3).Take(3)){  // ↳ Verarbeitet jedes plan aus plans.Skip(routeListPage*3).Take(3)
            var r=plan.Rules;  // ↳ Initialisiert r mit plan.Rules
            int y=246+181*row++;  // ↳ Initialisiert y mit 246+181*row++
            var issue=V.PlanObstacle(r);  // ↳ Initialisiert issue mit V.PlanObstacle(r)
            bool due=plan.Next>0&&plan.Next<=F.Day;  // ↳ Initialisiert due mit plan.Next>0&&plan.Next<=F.Day
            bool locked=V.Trip?.Sheet==plan.Id;  // ↳ Initialisiert locked mit V.Trip?.Sheet==plan.Id
            bool remove=plan.Id==confirmRoute;  // ↳ Initialisiert remove mit plan.Id==confirmRoute
            Box(659,y,770,170,new("e5eee7"),14);  // ↳ Ruft Box auf
            T($"#{plan.Id}   ·   "+RouteName(r),679,y+24,543,19,Ink,false,true);  // ↳ Ruft T auf
            T(locked?"Unterwegs":plan.Interval==0?"Manuell":due?"Jetzt fällig":"Tag "+plan.Next,1228,y+24,180,18,due?Rust:Green,false,true,true);  // ↳ Ruft T auf
            T(CrewName(r)+"    /    "+SortName(r),679,y+55,727,16,Fade);  // ↳ Ruft T auf
            string log=$"{plan.Completed} vollständig   ·   {plan.Units} übergeben   ·   {Euro.Show(plan.Revenue)} Erlös";  // ↳ Initialisiert log mit $"{plan.Completed} vollständig · {plan…
            T(remove?"Nur den Plan löschen? Die bisherigen Belege bleiben erhalten.":issue.Length==0?log:issue,679,y+89,719,17,remove||issue!=""?Rust:Ink);  // ↳ Ruft T auf
            Button(680,y+115,352,39,remove?"Abbrechen":"Laden und prüfen",()=>{  // ↳ Ruft Button auf
                if(remove){confirmRoute=0;return;}  // ↳ Führt den Zweig aus, wenn remove
                draft=r;repeatDays=plan.Interval;FreightTab(0);  // ↳ Setzt draft auf r
            },  // ↳ Ende von anonyme Funktion
                blocked:(remove||issue==""&&!locked)?null:locked?"Beende zuerst die aktive Lieferung.":issue,control:"Vorlage "+plan.Id);  // ↳ Übergibt (remove||issue==""&&!locked…
            RiskButton(1047,y+115,360,39,remove?"Löschen bestätigen":"Plan löschen",()=>{  // ↳ Ruft RiskButton auf
                if(remove){App.Act(V.ForgetRoute(plan.Id));confirmRoute=0;}  // ↳ Führt den Zweig aus, wenn remove
                else confirmRoute=plan.Id;  // ↳ Führt den Alternativzweig aus
            },  // ↳ Ende von anonyme Funktion
                blocked:(!locked)?null:"Beende zuerst die aktive Lieferung.",armed:remove,control:"Plan löschen "+plan.Id);  // ↳ Übergibt (!locked)?null:"Beende zuerst die aktive…
        }  // ↳ Ende von Schleife über plans.Skip(routeListPage*3)…
    }  // ↳ Ende von PlanBook
}  // ↳ Ende von Hud
