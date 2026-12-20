using Bloom;  // ↳ Importiert Bloom
using Godot;  // ↳ Importiert Godot
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Hud  // ↳ Definiert die Klasse Hud
{  // ↳ Beginn von Hud
    BloomTicket? dayProposal;  // ↳ Legt dayProposal vom Typ BloomTicket? an
    string planAnswer="",planInfo="",deskAction="";  // ↳ Legt planAnswer, planInfo, deskAction vom Typ string an
    // Every comparison of the day. The kernel verifies each alternative before it appears here.
    static readonly (string Label,string Action,string Title,string Tip)[] Desk=[  // ↳ Initialisiert Desk mit [ ("Dorfleben planen","dynamics.outing"…
        ("Dorfleben planen","dynamics.outing","Wege und Begegnungen","Treffpunkte und öffentliche Spazierwege anhand des Wetters vergleichen."),  // ↳ Ergänzt das Feld Desk
        ("Pflegewege vergleichen","botany.route","Beete, Wasser und Wege","Vergleiche Fußwege, Brunnenstopps und gemeinsame Felder mit laufenden Lieferungen und Teamwegen. Wähle vor dem Start selbst."),  // ↳ Zeigt auch die eigene Wahl zwischen mehreren geprüften Möglichkeiten.
        ("Verkaufstour planen",DispatchPlanner.Key,"Verkaufswege im Vergleich","Geprüfte Verkaufswege nach Erlös, Rückkehr, Weg und Haltbarkeit vergleichen."),  // ↳ Ergänzt das Feld Desk
        ("Beetprognose prüfen",SiteOutlook.Key,"Deine Beete bis morgen früh","Feuchte jedes Beets nach der Nacht und die passende Vorsorge."),  // ↳ Ergänzt das Feld Desk
        ("Pflanzensprechstunde",PlantTriage.Key,"Beete mit Befund","Auffällige Beete nach Dringlichkeit, jeweils mit der passenden Behandlung."),  // ↳ Ergänzt das Feld Desk
        ("Hofrat fragen",SituationAdvice.Key,"Was jetzt am meisten hilft","Unter den aktuellen Hinweisen den wichtigsten auswählen.")];  // ↳ Ergänzt das Feld Desk
    void ClearPlanner(){  // ↳ Definiert die Aktion ClearPlanner
        CancelTurn();dayProposal=null;planAnswer=planInfo="";  // ↳ Ruft CancelTurn auf
    }  // ↳ Ende von ClearPlanner
    void PlanToday(bool village)=>PlanDecision(village?"dynamics.outing":"botany.route");  // ↳ PlanToday liefert PlanDecision(village?"dynamics…
    void PlanDecision(string action){  // ↳ Definiert die Aktion PlanDecision
        ClearPlanner();deskAction=action;  // ↳ Ruft ClearPlanner auf
        dayProposal=V.Brain.Prepare(new(action,0,Helper:action==DispatchPlanner.Key&&App.Staff&&V.Shift));  // ↳ Setzt dayProposal auf V.Brain.Prepare(new(action,0,Helper:action…
        if(dayProposal is not {Available:true} ticket)return;  // ↳ Beendet den Aufruf, falls dayProposal is not {Available:true}…
        stopModel=new();  // ↳ Setzt stopModel auf eine neue Instanz mit ()
        suggestion=AskForWindow(ticket,stopModel.Token);  // ↳ Stellt nur die vorbereitete Tagesentscheidung zur Wahl
        PollTalk();  // ↳ Ruft PollTalk auf
    }  // ↳ Ende von PlanDecision
    void CompletePlan(Task<MindAnswer> job,BloomTicket ticket){  // ↳ Definiert die Aktion CompletePlan
        if(!job.IsCompletedSuccessfully){planInfo="Klassische Auswahl nach lokalem Fehler.";return;}  // ↳ Führt den Zweig aus, wenn !job.IsCompletedSuccessfully
        var answer=job.Result;var result=V.Brain.ApplyAnswer(ticket,answer);  // ↳ Initialisiert answer mit job.Result
        planInfo=result.Message;  // ↳ Setzt planInfo auf result.Message
        if(!result.Ok||!answer.FromModel)return;  // ↳ Beendet den Aufruf, falls !result.Ok||!answer.FromModel
        planAnswer=answer.Choice;  // ↳ Setzt planAnswer auf answer.Choice
        if(ticket.State.Options.FirstOrDefault(o=>o.Id==answer.Choice) is {} advised)  // ↳ Setzt planInfo auf (ticket.Selected==answer.Choice?"Lokales…, falls ticket.State.Options.FirstOrDefault(o=>o…
            planInfo=(ticket.Selected==answer.Choice?"Lokales Modell wählt · ":"Lokales Modell rät · ")+Head(advised.Label);  // ↳ Setzt planInfo auf (ticket.Selected==answer.Choice?"Lokales…
    }  // ↳ Ende von CompletePlan
    // An alternative reads as a name and its facts.
    static string Head(string label)=>label.IndexOf(" · ",StringComparison.Ordinal) is var cut and >=0?label[..cut]:label;  // ↳ Head liefert je nach label.IndexOf(" · "… entweder label[..cut] oder label
    // Whether the selected alternative sends somebody on a way.
    static bool StartsWork(BloomTicket t)=>t.Spec.Id switch{  // ↳ StartsWork liefert den passenden Fall für t.Spec.Id
        "dynamics.outing" or SituationAdvice.Key=>false,  // ↳ Für "dynamics.outing" or… gilt false
        SiteOutlook.Key=>t.Selected is "water" or "harvest",  // ↳ Für SiteOutlook.Key gilt t.Selected is "water" or "harvest"
        PlantTriage.Key=>t.Pick?.Kind!="watch",  // ↳ Für PlantTriage.Key gilt t.Pick?.Kind!="watch"
        _=>true};  // ↳ Für _ gilt true
    static string ConfirmLabel(BloomTicket t)=>t.Spec.Id switch{  // ↳ ConfirmLabel liefert den passenden Fall für t.Spec.Id
        "dynamics.outing"=>"Tagesplan übernehmen","botany.route"=>"Pflegeweg starten",DispatchPlanner.Key=>"Tour starten",  // ↳ Für "dynamics.outing" gilt "Tagesplan übernehmen"
        SiteOutlook.Key=>t.Selected=="water"?"Gießrunde starten":t.Selected=="harvest"?"Ernterunde starten":"Vorsorge vermerken",  // ↳ Für SiteOutlook.Key gilt je nach t.Selected=="water" entweder "Gießrunde… oder t.Selected=…
        PlantTriage.Key=>StartsWork(t)?"Behandlung starten":"Beet beobachten",  // ↳ Für PlantTriage.Key gilt je nach StartsWork(t) entweder "Behandlung… oder "Beet beobachten"
        _=>"Hinweis öffnen"};  // ↳ Für _ gilt "Hinweis öffnen"
    void ConfirmDecision(BloomTicket t){  // ↳ Definiert die Aktion ConfirmDecision
        bool work=StartsWork(t),helper=t.Ask.Helper;  // ↳ Legt work, helper vom Typ bool an
        string action=t.Spec.Id,choice=t.Selected;  // ↳ Legt action, choice vom Typ string an
        var result=V.Brain.Commit(t,choice);  // ↳ Initialisiert result mit V.Brain.Commit(t,choice)
        if(!App.Act(result))return;  // ↳ Beendet den Aufruf, falls !App.Act(result)
        ClearPlanner();  // ↳ Ruft ClearPlanner auf
        if(work){App.Open("");View.Track(helper?V.Helper:V.Player);return;}  // ↳ Führt den Zweig aus, wenn work
        if(action=="dynamics.outing"){SelectModule(moduleId);return;}  // ↳ Führt den Zweig aus, wenn action=="dynamics.outing"
        if(action==SituationAdvice.Key&&V.Counsel().FirstOrDefault(r=>r.Topic==choice) is {} hint){  // ↳ Führt den Zweig aus, wenn action==SituationAdvice.Key&&V.Counsel()…
            CloseMind();  // ↳ Ruft CloseMind auf
            if(hint is {Topic:"nature",Site:>0}&&V.By(hint.Site) is {} plant){OpenNature(plant);climateTab=1;}  // ↳ Führt den Zweig aus, wenn hint is {Topic:"nature",Site:>0}&&V.By…
            else Launch(hint.Topic);  // ↳ Führt den Alternativzweig aus
            return;  // ↳ Beendet den Aufruf
        }  // ↳ Ende von Bedingung action==SituationAdvice.Key&&V…
        planInfo=result.Message;  // ↳ Setzt planInfo auf result.Message
    }  // ↳ Ende von ConfirmDecision
    void DayWindow(){  // ↳ Definiert die Aktion DayWindow
        Box(151,248,466,558,Pine,16);  // ↳ Ruft Box auf
        T("Heute im Tal",181,291,385,26,Milk,false,true);  // ↳ Zeichnet den Text „Heute im Tal“
        T(V.DayPlan?.Caption??"Üblicher Tagesablauf",181,336,380,19,Sub);  // ↳ Ruft T auf
        for(int i=0;i<Desk.Length;i++){  // ↳ Wiederholt den Schritt, solange i<Desk.Length
            var entry=Desk[i];  // ↳ Initialisiert entry mit Desk[i]
            // Der geöffnete Vergleich ist eine Auswahl. Die Haupthandlung bleibt das Bestätigen rechts.
            ChoiceButton(181,372+i*68,406,54,entry.Label,()=>PlanDecision(entry.Action),dayProposal!=null&&deskAction==entry.Action,advice:entry.Tip);  // ↳ Ruft ChoiceButton auf
        }  // ↳ Ende von Zählschleife
        if(dayProposal is not {} t){  // ↳ Führt den Zweig aus, wenn dayProposal is not {} t
            T("Eine Entscheidung auswählen",658,290,758,25,Ink,false,true);  // ↳ Zeichnet den Text „Eine Entscheidung auswählen“
            if(planInfo!="")Hint(planInfo,658,340,738,Green,18,25);  // ↳ Ruft Hint auf, falls planInfo!=""
            Hint("Wähle links einen Vergleich. Der Kern prüft jede Möglichkeit, bevor sie hier erscheint. Bei deinen eigenen Entscheidungen kannst du jede geprüfte Alternative selbst wählen. Im Modus Entscheidung darf ein freigegebenes lokales Modell die Auswahl vorschlagen.",658,408,716,Ink,20,30);  // ↳ Ruft Hint auf
            Hint("Einkäufe und Übergaben haben Vorrang. Zum Gießen und Jäten gelten deine Einstellungen der Morgenrunde. Was du hier wählst, merkt sich Bloom Memory als Gewohnheit. Unter Talgeschehen kannst du jede Gewohnheit einzeln vergessen.",658,590,709,Fade,19,28);  // ↳ Ruft Hint auf
            return;  // ↳ Beendet den Aufruf
        }  // ↳ Ende von Bedingung dayProposal is not {} t
        var desk=Desk.FirstOrDefault(x=>x.Action==t.Spec.Id);  // ↳ Initialisiert desk mit den ersten Treffer oder den Standardwert aus Desk
        var policy=V.Policy(t.Spec.Module);  // ↳ Initialisiert policy mit V.Policy(t.Spec.Module)
        bool tour=t.Spec.Id==DispatchPlanner.Key;  // ↳ Initialisiert tour mit t.Spec.Id==DispatchPlanner.Key
        T(desk.Title??DecisionNames.Title(t.Spec.Id),658,283,tour?480:718,27,Ink,false,true);  // ↳ Ruft T auf
        if(tour)SwitchButton(1160,261,270,42,"Mira liefert",()=>{App.Staff=!t.Ask.Helper;PlanDecision(DispatchPlanner.Key);},  // ↳ Ruft SwitchButton auf, falls tour
            blocked:V.Shift||t.Ask.Helper?null:"Mira hat heute keine Schicht.",on:t.Ask.Helper,size:16,control:"Tour Person",  // ↳ Übergibt V.Shift||t.Ask.Helper?null:"Mira hat heute…
            advice:t.Ask.Helper?"Mira übernimmt die Tour. Ausgeschaltet lieferst du selbst, der Vergleich wird neu gerechnet.":"Du lieferst selbst. Eingeschaltet übernimmt Mira die Tour, der Vergleich wird neu gerechnet.");  // ↳ Übergibt t.Ask.Helper?"Mira übernimmt die Tour.…
        Hint(t.Available?t.State.Condition:t.State.Block+" "+t.State.Next,658,332,760,t.Available?Green:Rust,17,23);  // ↳ Ruft Hint auf
        if(!t.Available)return;  // ↳ Beendet den Aufruf, falls !t.Available
        bool waiting=suggestion!=null;  // ↳ Initialisiert waiting mit suggestion!=null
        int step=t.State.Options.Count>4?54:57,y=384;  // ↳ Legt step, y vom Typ int an
        foreach(var option in t.State.Options){  // ↳ Verarbeitet jedes option aus t.State.Options
            bool pick=option.Id==t.Selected,own=t.Spec.Own&&!pick&&!waiting;  // ↳ Legt pick, own vom Typ bool an
            string head=Head(option.Label),detail=head.Length<option.Label.Length?option.Label[(head.Length+3)..]:"";  // ↳ Legt head, detail vom Typ string an
            // Auswahl wie in allen Listen: hellere Platte und Messingmarke.
            Box(655,y,774,step-6,pick?Botanical.Hover:new Color("e4eee7"),10);  // ↳ Ruft Box auf
            if(pick)Box(657,y+(step-30)*.5f,3,24,Botanical.Brass,2);  // ↳ Ruft Box auf, falls pick
            if(detail=="")T(head,670,y+(step-6)*.5f,580,17,pick?Milk:Ink);  // ↳ Ruft T auf, falls detail==""
            else{  // ↳ Führt den Alternativzweig aus
                T(head,670,y+16,580,17,pick?Milk:Ink);  // ↳ Ruft T auf
                T(detail,670,y+37,580,14,pick?Sub:Fade);  // ↳ Ruft T auf
            }  // ↳ Ende von Alternativzweig
            if(own)Button(1262,y+6,160,step-18,option.Id==planAnswer?"Modellrat wählen":"Wählen",()=>{  // ↳ Ruft Button auf, falls own
                var chosen=V.Brain.Choose(t,option.Id);  // ↳ Initialisiert chosen mit V.Brain.Choose(t,option.Id)
                planInfo=chosen.Ok?"Eigene Wahl · "+Head(option.Label):chosen.Message;  // ↳ Setzt planInfo auf je nach chosen.Ok entweder "Eigene Wahl · "… oder chosen.Message
            },size:16,control:"Wählen "+option.Id,advice:"Diese geprüfte Alternative statt des Vorschlags übernehmen.");  // ↳ Ende von anonyme Funktion
            else T(pick?"Auswahl":option.Id==planAnswer?"Modellrat":option.Id==t.State.Native?"Kernvorschlag":"Alternative",1251,y+(step-6)*.5f,154,16,pick?Ochre:Green,false,true,true);  // ↳ Führt den Alternativzweig aus
            y+=step;  // ↳ Ergänzt y um step
        }  // ↳ Ende von Schleife über t.State.Options
        if(waiting){  // ↳ Führt den Zweig aus, wenn waiting
            T("Lokale Auswertung läuft …",662,680,703,18,Fade);  // ↳ Zeichnet den Text „Lokale Auswertung läuft …“
            Button(663,729,381,49,"Klassisch fortfahren",()=>{CancelTurn();planInfo="Klassische Auswahl";});  // ↳ Bietet „Klassisch fortfahren“ als Aktion an
            return;  // ↳ Beendet den Aufruf
        }  // ↳ Ende von Bedingung waiting
        T(planInfo,662,674,753,17,Green);  // ↳ Ruft T auf
        string reason=t.Pick?.Block??t.Pick?.Reason??t.State.Reason;  // ↳ Erklärt beim Beetwechsel das ausgewählte Angebot statt des ersten Vorschlags
        Hint(reason+" "+t.Spec.Risk+".",662,703,757,t.Pick?.Block==null?Fade:Rust,15,20);  // ↳ Hebt eine fehlende Voraussetzung auch vor dem Bestätigen hervor
        string? block=!policy.CanOrder?"Unter Bereiche den Modus und die Auftragsfreigabe prüfen.":  // ↳ Initialisiert block mit je nach !policy.CanOrder entweder "Unter Bereiche… oder StartsWork(t)&&!V…
            StartsWork(t)&&!V.Policy("logistics").CanOrder?"Bloom Logistics erlaubt keine Aufträge.":t.Pick?.Block;  // ↳ Lässt die Auswahl zu und sperrt den Start einer nicht ausführbaren Behandlung
        ConfirmButton(662,752,430,49,ConfirmLabel(t),()=>ConfirmDecision(t),blocked:block,primary:true,advice:t.Spec.Cost);  // ↳ Ruft ConfirmButton auf
        Button(1113,752,315,49,"Freigabe prüfen",()=>{ClearPlanner();mindTab=0;mindQuery="";SelectModule(t.Spec.Module);});  // ↳ Bietet „Freigabe prüfen“ als Aktion an
    }  // ↳ Ende von DayWindow
}  // ↳ Ende von Hud
