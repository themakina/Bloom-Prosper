using Bloom;
namespace Tal;

public partial class Hud
{
    int repeatDays,routeListPage,confirmRoute;
    string RouteName(Shipment r)=>V.DepotName(r.Source)+"   ›   "+(r.Target==Valley.Village?
        string.Join(", ",V.Buyers.Where(a=>(r.Mask&(1<<(a.Id-2)))!=0).Select(a=>a.Name)):V.DepotName(r.Target));
    string CrewName(Shipment s)=>(s.Staff?"Mira":S.Name)+$"   ·   bis {s.Limit} Stück";
    string SortName(Shipment s)=>(s.Revenue?"Warenwert":"Fälligkeit")+(s.Target==Valley.Village?s.Fastest?"   ·   schnellste Runde":"   ·   höchster Erlös":"");
    void PlanBook(){
        var current=V.FindRoute(draft);
        string reason=V.PlanObstacle(draft);
        T("Aktueller Entwurf",170,213,465,24,Ink,false,true);
        Box(169,251,457,181,Pine,16);
        T(RouteName(draft),189,285,418,20,Milk,false,true);
        T(CrewName(draft),189,324,418,18,Sub);
        T(SortName(draft),189,358,418,17,Sub);
        T(current==null?"Neue Vorlage":$"Gespeichert als Plan #{current.Id}",189,398,411,17,Ochre);
        T("Erinnerung",170,471,199,20,Green,false,true);
        T(repeatDays==0?"Nur manuell":repeatDays==1?"Täglich":$"Alle {repeatDays} Tage",381,472,241,18,Green,false,false,true);
        RangeField("tour.days","Abstand",170,498,454,repeatDays,0,56,n=>repeatDays=n,"Tage",hint:"0 bedeutet nur manuell. Der Termin läuft ab der letzten vollständig abgeschlossenen Tour.");
        Hint(reason!=""?reason:"Der Plan merkt sich die Einstellungen. Waren, Preise und Wege werden vor jeder Fahrt neu berechnet. Bestätige die Tour selbst, auch wenn Mira hilft.",170,572,440,reason==""?Fade:Rust,17,23);
        Button(170,678,452,47,current==null?"Entwurf speichern":current.Interval==repeatDays?"Schon gespeichert":"Erinnerung ändern",()=>{
            if(App.Act(V.SaveRoute(draft,repeatDays)))confirmRoute=routeListPage=0;
        },
            blocked:(reason==""&&current?.Interval!=repeatDays)?null:reason!=""?reason:"Dieser Plan ist bereits gespeichert.",primary:true,control:"Lieferplan speichern");
        Button(170,735,452,42,"Zur Planung",()=>FreightTab(0));
        var plans=V.RouteBook.OrderBy(x=>x.Next==0?int.MaxValue:x.Next).ThenBy(x=>x.Id).ToArray();
        routeListPage=Math.Clamp(routeListPage,0,Math.Max(0,(plans.Length-1)/3));
        PageBar($"Lieferpläne   ·   {V.DueRoutes} fällig",664,196,758,plans.Length,routeListPage,3,n=>{routeListPage=n;confirmRoute=0;});
        if(plans.Length==0){
            T("Einmal planen, wiederverwenden",665,314,729,26,Ink,false,true);
            Hint("Wähle unter „Tour planen“ die Abholstelle, die Menge und zum Beispiel nur zwei Haushalte. Speichere hier die Runde ohne feste Charge. Das geht auch mit leerem Lager.",666,381,637,Fade,20,30);
            T("Kein automatischer Kauf. Keine laufende Gebühr.",666,540,709,18,Green);return;
        }
        int row=0;
        foreach(var plan in plans.Skip(routeListPage*3).Take(3)){
            var r=plan.Rules;
            int y=246+181*row++;
            var issue=V.PlanObstacle(r);
            bool due=plan.Next>0&&plan.Next<=F.Day;
            bool locked=V.Trip?.Sheet==plan.Id;
            bool remove=plan.Id==confirmRoute;
            Box(659,y,770,170,new("e5eee7"),14);
            T($"#{plan.Id}   ·   "+RouteName(r),679,y+24,543,19,Ink,false,true);
            T(locked?"Unterwegs":plan.Interval==0?"Manuell":due?"Jetzt fällig":"Tag "+plan.Next,1228,y+24,180,18,due?Rust:Green,false,true,true);
            T(CrewName(r)+"    /    "+SortName(r),679,y+55,727,16,Fade);
            string log=$"{plan.Completed} vollständig   ·   {plan.Units} übergeben   ·   {Euro.Show(plan.Revenue)} Erlös";
            T(remove?"Nur den Plan löschen? Die bisherigen Belege bleiben erhalten.":issue.Length==0?log:issue,679,y+89,719,17,remove||issue!=""?Rust:Ink);
            Button(680,y+115,352,39,remove?"Abbrechen":"Laden und prüfen",()=>{
                if(remove){confirmRoute=0;return;}
                draft=r;repeatDays=plan.Interval;FreightTab(0);
            },
                blocked:(remove||issue==""&&!locked)?null:locked?"Beende zuerst die aktive Lieferung.":issue,primary:!remove,control:"Vorlage "+plan.Id);
            RiskButton(1047,y+115,360,39,remove?"Löschen bestätigen":"Plan löschen",()=>{
                if(remove){App.Act(V.ForgetRoute(plan.Id));confirmRoute=0;}
                else confirmRoute=plan.Id;
            },
                blocked:(!locked)?null:"Beende zuerst die aktive Lieferung.",armed:remove,control:"Plan löschen "+plan.Id);
        }
    }
}
