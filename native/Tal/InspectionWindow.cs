using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Hud  // ↳ Definiert die Klasse Hud
{  // ↳ Beginn von Hud
    LotStandard policy=new();  // ↳ Initialisiert policy mit eine neue Instanz mit ()
    int reviewLot,reviewCount,filterLot,lotOffset,changeOffset;  // ↳ Legt reviewLot, reviewCount, filterLot, lotOffset, changeOffset vom Typ int an
    bool logVisible;  // ↳ Legt logVisible vom Typ bool an
    ReviewPlan[]? holdAll;  // ↳ Legt holdAll vom Typ ReviewPlan[]? an
    Inspection[]? inspected;  // ↳ Legt inspected vom Typ Inspection[]? an

    void StartReview(){  // ↳ Definiert die Aktion StartReview
        policy=V.Standard;  // ↳ Setzt policy auf V.Standard
        reviewLot=filterLot=lotOffset=changeOffset=0;  // ↳ Setzt reviewLot auf filterLot=lotOffset=changeOffset=0
        logVisible=false;inspected=null;holdAll=null;  // ↳ Setzt logVisible auf false
    }  // ↳ Ende von StartReview
    void OpenInspection(int id){  // ↳ Definiert die Aktion OpenInspection
        OpenFreight(8);  // ↳ Ruft OpenFreight mit 8 auf
        reviewLot=id;reviewCount=V.FindLot(id)?.N??1;  // ↳ Setzt reviewLot auf id
        lotOffset=Array.FindIndex(S.Lots.OrderBy(l=>l.Until).ThenBy(l=>l.Id).ToArray(),l=>l.Id==id)/5;  // ↳ Setzt lotOffset auf Array.FindIndex(S.Lots.OrderBy(l=>l.Until)…
    }  // ↳ Ende von OpenInspection
    void RevisePolicy(LotStandard draft){  // ↳ Definiert die Aktion RevisePolicy
        policy=draft;inspected=null;holdAll=null;lotOffset=0;  // ↳ Setzt policy auf draft
    }  // ↳ Ende von RevisePolicy
    static bool MatchesReview(Inspection row,int filter)=>filter switch{  // ↳ Gemeinsame Filter für Anzeige und Rückweg aus dem Liefervergleich.
        1=>!row.Meets&&!row.Hold,2=>row.Hold,3=>row.Meets&&!row.Hold,_=>true};  // ↳ Gesperrte Lose bleiben eine eigene Gruppe.
    void InspectionWindow(){  // ↳ Definiert die Aktion InspectionWindow
        T("Eigener Prüfplan",171,206,344,23,Ink,false,true);  // ↳ Zeichnet den Text „Eigener Prüfplan“
        T("Mindestgüte",171,247,146,17,Fade);  // ↳ Zeichnet den Text „Mindestgüte“
        Choice("qc.grade",321,229,226,Valley.Content.Quality,policy.Grade,i=>RevisePolicy(policy with{Grade=i}),"Untergrenze. Ändert keine Güte.");  // ↳ Ruft Choice auf
        RangeField("qc.days","Resttage",171,278,376,policy.Days,0,30,n=>RevisePolicy(policy with{Days=n}),"T",hint:"0 schließt den letzten Verkaufstag ein. Kühlung zählt erst nach dem Betrieb.");  // ↳ Ruft RangeField auf
        Toggle("qc.traced",171,327,376,"Herkunft belegt",policy.Trace,n=>RevisePolicy(policy with{Trace=n}),"Herkunft des Produkts und erfasster Zutaten prüfen.");  // ↳ Ruft Toggle auf
        bool preview=policy!=V.Standard;  // ↳ Initialisiert preview mit policy!=V.Standard
        Button(171,377,214,41,"Plan speichern",()=>{  // ↳ Bietet „Plan speichern“ als Aktion an
            if(App.Act(V.SaveStandard(policy),true))RevisePolicy(V.Standard);  // ↳ Ruft RevisePolicy mit V.Standard auf, falls App.Act(V.SaveStandard(policy),true)
        },  // ↳ Ende von anonyme Funktion
            blocked:(preview)?null:"Die Prüfregeln sind bereits gespeichert.",primary:preview,size:17);  // ↳ Übergibt (preview)?null:"Die Prüfregeln sind…
        CancelButton(394,377,153,41,"Verwerfen",()=>RevisePolicy(V.Standard),  // ↳ Ruft CancelButton auf
            blocked:(preview)?null:"Keine ungespeicherten Änderungen.",size:17);  // ↳ Übergibt (preview)?null:"Keine ungespeicherten…
        var all=inspected??=S.Lots.Select(l=>V.InspectLot(l,policy)).OrderBy(a=>a.Lot.Until).ThenBy(a=>a.Lot.Id).ToArray();  // ↳ Initialisiert all mit inspected??=S.Lots.Select(l=>V.InspectLot…
        int holds=all.Where(r=>r.Hold).Sum(r=>r.Lot.N);  // ↳ Initialisiert holds mit die Summe für all.Where(r=>r.Hold)
        int alerts=all.Count(r=>!r.Hold&&!r.Meets&&r.CanChange);  // ↳ Initialisiert alerts mit all.Count(r=>!r.Hold&&!r.Meets&&r…
        T($"{holds} Stück gesperrt   ·   {alerts} freie Abweichungen",171,455,380,17,Green);  // ↳ Ruft T auf
        Hint(preview?"Vorschau. Speichere den Prüfplan oder verwirf deine Änderungen.":  // ↳ Ruft Hint auf
            "Der Plan empfiehlt. Du entscheidest. Eine Sperre verhindert die Nutzung. Kühlung und Alterung laufen weiter.",171,493,369,Fade,17,23);  // ↳ Ergänzt die Argumente von Hint
        if(holdAll==null)Button(171,604,376,47,"Abweichungen auswählen",()=>holdAll=V.ReviewExceptions(),  // ↳ Bietet „Abweichungen auswählen“ als Aktion an, falls holdAll==null
            blocked:(!preview&&alerts>0)?null:preview?"Speichere zuerst den Prüfplan.":"Keine freien Abweichungen gefunden.",size:17);  // ↳ Übergibt (!preview&&alerts>0)?null:preview?"Speiche…
        else{  // ↳ Führt den Alternativzweig aus
            var plans=holdAll;  // ↳ Initialisiert plans mit holdAll
            ConfirmButton(171,604,239,47,$"{plans.Sum(p=>p.Units)} Stück sperren",()=>{  // ↳ Ruft ConfirmButton auf
                App.Act(V.HoldExceptions(plans),true);StartReview();  // ↳ Ruft App.Act auf
            },true,size:17);  // ↳ Ende von anonyme Funktion
            CancelButton(421,604,126,47,"Abbrechen",()=>holdAll=null,size:16);  // ↳ Ruft CancelButton auf
        }  // ↳ Ende von Alternativzweig
        Button(171,668,376,44,logVisible?"Zur Prüfung":"Prüfverlauf",()=>{logVisible=!logVisible;holdAll=null;});  // ↳ Ruft Button auf
        Button(171,725,376,44,"Zum Chargenlager",()=>FreightTab(2));  // ↳ Bietet „Zum Chargenlager“ als Aktion an
        if(logVisible){InspectionHistory();return;}  // ↳ Führt den Zweig aus, wenn logVisible
        string[] labels=["Alle","Abweichung","Gesperrt","Passend"];  // ↳ Initialisiert labels mit ["Alle","Abweichung","Gesperrt","Passend"]
        for(int i=0;i<4;i++){  // ↳ Wiederholt den Schritt, solange i<4
            int t=i;  // ↳ Initialisiert t mit i
            ChoiceButton(584+i*213,188,203,39,labels[t],()=>{filterLot=t;reviewLot=lotOffset=0;},t==filterLot,size:16);  // ↳ Ruft ChoiceButton auf
        }  // ↳ Ende von Zählschleife
        var visible=filterLot==0?all:all.Where(a=>MatchesReview(a,filterLot)).ToArray();  // ↳ Verwendet dieselbe Sortierung und Auswahl wie die wiederhergestellte Seite.
        if(visible.Length==0){  // ↳ Führt den Zweig aus, wenn visible.Length==0
            Hint(all.Length==0?"Hier erscheint deine erste eingelagerte Ernte. Lege ein Beet an, säe und bringe die reife Ernte zum Haus.":"Keine Treffer. Unter Alle siehst du jede Charge im Betrieb.",593,308,714,Green,20,28);  // ↳ Ruft Hint auf
            if(all.Length==0)Button(593,412,265,50,"Zum Garten",()=>App.StartMenu("garden"),true);  // ↳ Bietet „Zum Garten“ als Aktion an, falls all.Length==0
            return;  // ↳ Beendet den Aufruf
        }  // ↳ Ende von Bedingung visible.Length==0
        lotOffset=Math.Clamp(lotOffset,0,(visible.Length-1)/5);  // ↳ Setzt lotOffset auf den begrenzten Wert aus (lotOffset,0,(visible.Length-1)/5)
        var rows=visible.Skip(lotOffset*5).Take(5).ToArray();  // ↳ Initialisiert rows mit ein Array aus visible.Skip(lotOffset*5).Take(5)
        var pick=rows.FirstOrDefault(a=>a.Lot.Id==reviewLot)??rows[0];  // ↳ Initialisiert pick mit rows.FirstOrDefault… oder ersatzweise rows[0]
        void Select(Lot lot){reviewLot=lot.Id;reviewCount=lot.N;}  // ↳ Definiert die lokale Funktion Select
        if(reviewLot!=pick.Lot.Id)Select(pick.Lot);  // ↳ Ruft Select mit pick.Lot auf, falls reviewLot!=pick.Lot.Id
        PageBar(preview?"Erwartete Einstufung":"Nach Ablaufdatum",585,245,835,visible.Length,lotOffset,5,n=>{lotOffset=n;reviewLot=0;});  // ↳ Ruft PageBar auf
        int y=285;  // ↳ Initialisiert y mit 285
        foreach(var row in rows){  // ↳ Verarbeitet jedes row aus rows
            var lot=row.Lot;  // ↳ Initialisiert lot mit row.Lot
            string state=row.Hold?"Gesperrt":!row.CanChange?"Gebunden":row.Meets?"Passend":"Prüfen";  // ↳ Initialisiert state mit je nach row.Hold entweder "Gesperrt" oder !row.CanChange?"G…
            ChoiceButton(585,y,237,39,$"#{lot.Id}   {Product(lot.K)}",()=>Select(lot),lot.Id==reviewLot,size:17,control:"Prüflos "+lot.Id);  // ↳ Ruft ChoiceButton auf
            T($"{lot.N} Stück   ·   {Valley.Content.Quality[lot.Q]}   ·   {row.DaysLeft} Resttage",843,y+20,410,17,Ink);  // ↳ Ruft T auf
            T(state,1238,y+20,171,17,state=="Passend"?Green:Rust,false,true,true);  // ↳ Ruft T auf
            y+=45;  // ↳ Ergänzt y um 45
        }  // ↳ Ende von Schleife über rows
        ReviewDetail(pick,preview);  // ↳ Ruft ReviewDetail auf
    }  // ↳ Ende von InspectionWindow
    void ReviewDetail(Inspection pick,bool preview){  // ↳ Definiert die Aktion ReviewDetail
        var lot=pick.Lot;  // ↳ Initialisiert lot mit pick.Lot
        Box(585,528,834,139,Pine,15);  // ↳ Ruft Box auf
        T($"Ursprung #{lot.Origin}   ·   {OriginTitle(lot.Source)}   ·   {V.DepotName(lot.Store)}",604,554,794,18,Milk,false,true);  // ↳ Ruft T auf
        T($"Restlaufzeit {pick.Fresh} %   ·   Tageswert {Euro.Show(pick.Reference)}   ·   Schätzung für {lot.N} Stück",604,585,791,17,Sub);  // ↳ Ruft T auf
        string reason=!pick.CanChange?pick.Blocked:!pick.Meets?pick.Findings:pick.Hold?  // ↳ Initialisiert reason mit je nach !pick.CanChange entweder pick.Blocked oder !pick.Meets?pick…
            "Prüfplan erfüllt. Freigabe macht die Ware wieder nutzbar.":"Die Charge erfüllt den Prüfplan.";  // ↳ Ergänzt den Wert für reason
        Hint(reason,604,619,781,Ochre,17,21);  // ↳ Ruft Hint auf
        if(lot.N>1)RangeField("qc.units","Menge",585,684,368,reviewCount,1,lot.N,n=>reviewCount=n,"St.");  // ↳ Ruft RangeField auf, falls lot.N>1
        else T("Einzelstück",585,703,344,18,Ink);  // ↳ Führt den Alternativzweig aus
        string title=pick.Hold?"Freigeben":"Sperren";  // ↳ Initialisiert title mit je nach pick.Hold entweder "Freigeben" oder "Sperren"
        Button(964,682,224,45,$"{reviewCount} × {title}",()=>{  // ↳ Ruft Button auf
            var order=V.PlanReview(lot.Id,reviewCount);  // ↳ Initialisiert order mit V.PlanReview(lot.Id,reviewCount)
            if(App.Act(V.CommitReview(order),true)){  // ↳ Führt den Zweig aus, wenn App.Act(V.CommitReview(order),true)
                holdAll=null;inspected=null;reviewLot=0;  // ↳ Setzt holdAll auf null
                if(S.Inspections is {} book){  // ↳ Führt den Zweig aus, wenn S.Inspections is {} book
                    reviewLot=book.Recent[0].Lot;reviewCount=book.Recent[0].Units;  // ↳ Setzt reviewLot auf book.Recent[0].Lot
                    filterLot=0;  // ↳ Setzt filterLot auf 0
                    lotOffset=Array.FindIndex(S.Lots.OrderBy(l=>l.Until).ThenBy(l=>l.Id).ToArray(),l=>l.Id==reviewLot)/5;  // ↳ Setzt lotOffset auf Array.FindIndex(S.Lots.OrderBy(l=>l.Until)…
                }  // ↳ Ende von Bedingung S.Inspections is {} book
            }  // ↳ Ende von Bedingung App.Act(V.CommitReview(order)…
        },  // ↳ Ende von anonyme Funktion
            blocked:(!preview&&pick.CanChange&&holdAll==null)?null:preview?"Speichere zuerst den Prüfplan.":holdAll!=null?"Schließe zuerst die Sammelprüfung ab.":pick.Blocked,primary:true,size:17,control:"Menge "+title);  // ↳ Übergibt (!preview&&pick.CanChange&&holdAll==null…
        Button(1199,682,220,45,"Absatz vergleichen",()=>{  // ↳ Bietet „Absatz vergleichen“ als Aktion an
            draft=new(lot.Store,Valley.Village,Math.Min(reviewCount,V.TransportLimit(false)),Lot:lot.Id);CompareToday();  // ↳ Setzt draft auf eine neue Instanz mit (lot.Store,Valley.Village,Math.Min…
        },  // ↳ Ende von anonyme Funktion
            blocked:(pick.CanChange&&!pick.Hold&&!preview)?null:preview?"Speichere zuerst den Prüfplan.":pick.Hold?"Gib die Charge nach der Prüfung frei.":pick.Blocked,size:16);  // ↳ Übergibt (pick.CanChange&&!pick.Hold&&!preview…
        T(pick.Hold?"Eine Freigabe verlängert keine Frist. Prüfe vor dem Verkauf die Resttage.":"Lagerplätze bleiben belegt. Gesperrte Ware ist auch für die Küche gesperrt.",586,758,824,16,Fade);  // ↳ Ruft T auf
    }  // ↳ Ende von ReviewDetail
    void InspectionHistory(){  // ↳ Definiert die Aktion InspectionHistory
        var notes=S.Inspections?.Recent??[];  // ↳ Initialisiert notes mit S.Inspections?… oder ersatzweise []
        PageBar("Letzte Entscheidungen",589,192,827,notes.Length,changeOffset,6,n=>changeOffset=n);  // ↳ Ruft PageBar auf
        if(notes.Length==0)T("Noch keine Sperre oder Freigabe.",589,287,802,20,Fade);  // ↳ Zeichnet den Text „Noch keine Sperre oder Freigabe.“, falls notes.Length==0
        int y=254;  // ↳ Initialisiert y mit 254
        foreach(var n in notes.Skip(changeOffset*6).Take(6)){  // ↳ Verarbeitet jedes n aus notes.Skip(changeOffset*6).Take(6)
            T($"Tag {n.Day}   ·   {n.Units} × {Product(n.Item)}   ·   #{n.Lot}   ·   "+(n.Held?"gesperrt":"freigegeben"),589,y,589,18,Ink,false,true);  // ↳ Ruft T auf
            T($"Ursprung #{n.Origin}   ·   Ziel {Valley.Content.Quality[n.Standard.Grade]}, {n.Standard.Days} Tage"+(n.Standard.Trace?", mit Beleg":""),589,y+29,582,16,Fade);  // ↳ Ruft T auf
            if(V.FindLot(n.Lot)!=null)Button(1197,y-14,218,49,"Charge anzeigen",()=>OpenInspection(n.Lot),size:17,control:"Prüfverlauf "+n.Lot);  // ↳ Bietet „Charge anzeigen“ als Aktion an, falls V.FindLot(n.Lot)!=null
            y+=84;  // ↳ Ergänzt y um 84
        }  // ↳ Ende von Schleife über notes.Skip(changeOffset*6)…
    }  // ↳ Ende von InspectionHistory
}  // ↳ Ende von Hud
