using Bloom;
namespace Tal;

public partial class Hud
{
    LotStandard policy=new();
    int reviewLot,reviewCount,filterLot,lotOffset,changeOffset;
    bool logVisible;
    ReviewPlan[]? holdAll;
    Inspection[]? inspected;

    void StartReview(){
        policy=V.Standard;
        reviewLot=filterLot=lotOffset=changeOffset=0;
        logVisible=false;inspected=null;holdAll=null;
    }
    void OpenInspection(int id){
        OpenFreight(8);
        reviewLot=id;reviewCount=V.FindLot(id)?.N??1;
        lotOffset=Array.FindIndex(S.Lots.OrderBy(l=>l.Until).ThenBy(l=>l.Id).ToArray(),l=>l.Id==id)/5;
    }
    void RevisePolicy(LotStandard draft){
        policy=draft;inspected=null;holdAll=null;lotOffset=0;
    }
    void InspectionWindow(){
        T("Eigener Prüfplan",171,206,344,23,Ink,false,true);
        T("Mindestgüte",171,247,146,17,Fade);
        Choice("qc.grade",321,229,226,Valley.Content.Quality,policy.Grade,i=>RevisePolicy(policy with{Grade=i}),"Untergrenze. Ändert keine Güte.");
        RangeField("qc.days","Resttage",171,278,376,policy.Days,0,30,n=>RevisePolicy(policy with{Days=n}),"T",hint:"0 schließt den letzten Verkaufstag ein. Kühlung zählt erst nach dem Betrieb.");
        Toggle("qc.traced",171,327,376,"Herkunft belegt",policy.Trace,n=>RevisePolicy(policy with{Trace=n}),"Herkunft des Produkts und erfasster Zutaten prüfen.");
        bool preview=policy!=V.Standard;
        Button(171,377,214,41,"Plan speichern",()=>{
            if(App.Act(V.SaveStandard(policy),true))RevisePolicy(V.Standard);
        },
            blocked:(preview)?null:"Die Prüfregeln sind bereits gespeichert.",primary:preview,size:17);
        CancelButton(394,377,153,41,"Verwerfen",()=>RevisePolicy(V.Standard),
            blocked:(preview)?null:"Keine ungespeicherten Änderungen.",size:17);
        var all=inspected??=S.Lots.Select(l=>V.InspectLot(l,policy)).OrderBy(a=>a.Lot.Until).ThenBy(a=>a.Lot.Id).ToArray();
        int holds=all.Where(r=>r.Hold).Sum(r=>r.Lot.N);
        int alerts=all.Count(r=>!r.Hold&&!r.Meets&&r.CanChange);
        T($"{holds} Stück gesperrt   ·   {alerts} freie Abweichungen",171,455,380,17,Green);
        Hint(preview?"Vorschau. Speichere den Prüfplan oder verwirf deine Änderungen.":
            "Der Plan empfiehlt. Du entscheidest. Eine Sperre verhindert die Nutzung. Kühlung und Alterung laufen weiter.",171,493,369,Fade,17,23);
        if(holdAll==null)Button(171,604,376,47,"Abweichungen auswählen",()=>holdAll=V.ReviewExceptions(),
            blocked:(!preview&&alerts>0)?null:preview?"Speichere zuerst den Prüfplan.":"Keine freien Abweichungen gefunden.",size:17);
        else{
            var plans=holdAll;
            ConfirmButton(171,604,239,47,$"{plans.Sum(p=>p.Units)} Stück sperren",()=>{
                App.Act(V.HoldExceptions(plans),true);StartReview();
            },true,size:17);
            CancelButton(421,604,126,47,"Abbrechen",()=>holdAll=null,size:16);
        }
        Button(171,668,376,44,logVisible?"Zur Prüfung":"Prüfverlauf",()=>{logVisible=!logVisible;holdAll=null;});
        Button(171,725,376,44,"Zum Chargenlager",()=>FreightTab(2));
        if(logVisible){InspectionHistory();return;}
        string[] labels=["Alle","Abweichung","Gesperrt","Passend"];
        for(int i=0;i<4;i++){
            int t=i;
            ChoiceButton(584+i*213,188,203,39,labels[t],()=>{filterLot=t;reviewLot=lotOffset=0;},t==filterLot,size:16);
        }
        var visible=filterLot switch{
            1=>all.Where(a=>!a.Meets&&!a.Hold).ToArray(),2=>all.Where(a=>a.Hold).ToArray(),
            3=>all.Where(a=>a.Meets&&!a.Hold).ToArray(),_=>all};
        if(visible.Length==0){
            Hint(all.Length==0?"Hier erscheint deine erste eingelagerte Ernte. Lege ein Beet an, säe und bringe die reife Ernte zum Haus.":"Keine Treffer. Unter Alle siehst du jede Charge im Betrieb.",593,308,714,Green,20,28);
            if(all.Length==0)Button(593,412,265,50,"Zum Garten",()=>App.StartMenu("garden"),true);
            return;
        }
        lotOffset=Math.Clamp(lotOffset,0,(visible.Length-1)/5);
        var rows=visible.Skip(lotOffset*5).Take(5).ToArray();
        var pick=rows.FirstOrDefault(a=>a.Lot.Id==reviewLot)??rows[0];
        void Select(Lot lot){reviewLot=lot.Id;reviewCount=lot.N;}
        if(reviewLot!=pick.Lot.Id)Select(pick.Lot);
        PageBar(preview?"Erwartete Einstufung":"Nach Ablaufdatum",585,245,835,visible.Length,lotOffset,5,n=>{lotOffset=n;reviewLot=0;});
        int y=285;
        foreach(var row in rows){
            var lot=row.Lot;
            string state=row.Hold?"Gesperrt":!row.CanChange?"Gebunden":row.Meets?"Passend":"Prüfen";
            ChoiceButton(585,y,237,39,$"#{lot.Id}   {Product(lot.K)}",()=>Select(lot),lot.Id==reviewLot,size:17,control:"Prüflos "+lot.Id);
            T($"{lot.N} Stück   ·   {Valley.Content.Quality[lot.Q]}   ·   {row.DaysLeft} Resttage",843,y+20,410,17,Ink);
            T(state,1238,y+20,171,17,state=="Passend"?Green:Rust,false,true,true);
            y+=45;
        }
        ReviewDetail(pick,preview);
    }
    void ReviewDetail(Inspection pick,bool preview){
        var lot=pick.Lot;
        Box(585,528,834,139,Pine,15);
        T($"Ursprung #{lot.Origin}   ·   {OriginTitle(lot.Source)}   ·   {V.DepotName(lot.Store)}",604,554,794,18,Milk,false,true);
        T($"Restlaufzeit {pick.Fresh} %   ·   Tageswert {Euro.Show(pick.Reference)}   ·   Schätzung für {lot.N} Stück",604,585,791,17,Sub);
        string reason=!pick.CanChange?pick.Blocked:!pick.Meets?pick.Findings:pick.Hold?
            "Prüfplan erfüllt. Freigabe macht die Ware wieder nutzbar.":"Die Charge erfüllt den Prüfplan.";
        Hint(reason,604,619,781,Ochre,17,21);
        if(lot.N>1)RangeField("qc.units","Menge",585,684,368,reviewCount,1,lot.N,n=>reviewCount=n,"St.");
        else T("Einzelstück",585,703,344,18,Ink);
        string title=pick.Hold?"Freigeben":"Sperren";
        Button(964,682,224,45,$"{reviewCount} × {title}",()=>{
            var order=V.PlanReview(lot.Id,reviewCount);
            if(App.Act(V.CommitReview(order),true)){
                holdAll=null;inspected=null;reviewLot=0;
                if(S.Inspections is {} book){
                    reviewLot=book.Recent[0].Lot;reviewCount=book.Recent[0].Units;
                    filterLot=0;
                    lotOffset=Array.FindIndex(S.Lots.OrderBy(l=>l.Until).ThenBy(l=>l.Id).ToArray(),l=>l.Id==reviewLot)/5;
                }
            }
        },
            blocked:(!preview&&pick.CanChange&&holdAll==null)?null:preview?"Speichere zuerst den Prüfplan.":holdAll!=null?"Schließe zuerst die Sammelprüfung ab.":pick.Blocked,primary:true,size:17,control:"Menge "+title);
        Button(1199,682,220,45,"Absatz vergleichen",()=>{
            draft=new(lot.Store,Valley.Village,Math.Min(reviewCount,V.TransportLimit(false)),Lot:lot.Id);CompareToday();
        },
            blocked:(pick.CanChange&&!pick.Hold&&!preview)?null:preview?"Speichere zuerst den Prüfplan.":pick.Hold?"Gib die Charge nach der Prüfung frei.":pick.Blocked,size:16);
        T(pick.Hold?"Eine Freigabe verlängert keine Frist. Prüfe vor dem Verkauf die Resttage.":"Lagerplätze bleiben belegt. Gesperrte Ware ist auch für die Küche gesperrt.",586,758,824,16,Fade);
    }
    void InspectionHistory(){
        var notes=S.Inspections?.Recent??[];
        PageBar("Letzte Entscheidungen",589,192,827,notes.Length,changeOffset,6,n=>changeOffset=n);
        if(notes.Length==0)T("Noch keine Sperre oder Freigabe.",589,287,802,20,Fade);
        int y=254;
        foreach(var n in notes.Skip(changeOffset*6).Take(6)){
            T($"Tag {n.Day}   ·   {n.Units} × {Product(n.Item)}   ·   #{n.Lot}   ·   "+(n.Held?"gesperrt":"freigegeben"),589,y,589,18,Ink,false,true);
            T($"Ursprung #{n.Origin}   ·   Ziel {Valley.Content.Quality[n.Standard.Grade]}, {n.Standard.Days} Tage"+(n.Standard.Trace?", mit Beleg":""),589,y+29,582,16,Fade);
            if(V.FindLot(n.Lot)!=null)Button(1197,y-14,218,49,"Charge anzeigen",()=>OpenInspection(n.Lot),size:17,control:"Prüfverlauf "+n.Lot);
            y+=84;
        }
    }
}
