using Bloom;
using Godot;
namespace Tal;

public partial class Hud
{
    BloomTicket? dayProposal;
    string planAnswer="",planInfo="",deskAction="";
    // Every comparison of the day. The kernel verifies each alternative before it appears here.
    static readonly (string Label,string Action,string Title,string Tip)[] Desk=[
        ("Dorfleben planen","dynamics.outing","Wege und Begegnungen","Treffpunkte und öffentliche Spazierwege anhand des Wetters vergleichen."),
        ("Pflegewege vergleichen","botany.route","Beete, Wasser und Wege","Vorschläge mit tatsächlichen Fußwegen, Brunnenstopps und Wasserrücklage."),
        ("Verkaufstour planen",DispatchPlanner.Key,"Verkaufswege im Vergleich","Geprüfte Verkaufswege nach Erlös, Rückkehr, Weg und Haltbarkeit vergleichen."),
        ("Beetprognose prüfen",SiteOutlook.Key,"Deine Beete bis morgen früh","Feuchte jedes Beets nach der Nacht und die passende Vorsorge."),
        ("Pflanzensprechstunde",PlantTriage.Key,"Beete mit Befund","Auffällige Beete nach Dringlichkeit, jeweils mit der passenden Behandlung."),
        ("Hofrat fragen",SituationAdvice.Key,"Was jetzt am meisten hilft","Unter den aktuellen Hinweisen den wichtigsten auswählen.")];
    void ClearPlanner(){
        CancelTurn();dayProposal=null;planAnswer=planInfo="";
    }
    void PlanToday(bool village)=>PlanDecision(village?"dynamics.outing":"botany.route");
    void PlanDecision(string action){
        ClearPlanner();deskAction=action;
        dayProposal=V.Brain.Prepare(new(action,0,Helper:action==DispatchPlanner.Key&&App.Staff&&V.Shift));
        if(dayProposal is not {Available:true} ticket)return;
        stopModel=new();
        suggestion=V.Brain.AskLocal(ticket,Device,probeLoad??LocalLoad(),stopModel.Token,probeService);
        PollTalk();
    }
    void CompletePlan(Task<MindAnswer> job,BloomTicket ticket){
        if(!job.IsCompletedSuccessfully){planInfo="Klassische Auswahl nach lokalem Fehler.";return;}
        var answer=job.Result;var result=V.Brain.ApplyAnswer(ticket,answer);
        planInfo=result.Message;
        if(!result.Ok||!answer.FromModel)return;
        planAnswer=answer.Choice;
        if(ticket.State.Options.FirstOrDefault(o=>o.Id==answer.Choice) is {} advised)
            planInfo=(ticket.Selected==answer.Choice?"Lokales Modell wählt · ":"Lokales Modell rät · ")+Head(advised.Label);
    }
    // An alternative reads as a name and its facts.
    static string Head(string label)=>label.IndexOf(" · ",StringComparison.Ordinal) is var cut and >=0?label[..cut]:label;
    // Whether the selected alternative sends somebody on a way.
    static bool StartsWork(BloomTicket t)=>t.Spec.Id switch{
        "dynamics.outing" or SituationAdvice.Key=>false,
        SiteOutlook.Key=>t.Selected is "water" or "harvest",
        PlantTriage.Key=>t.Pick?.Kind!="watch",
        _=>true};
    static string ConfirmLabel(BloomTicket t)=>t.Spec.Id switch{
        "dynamics.outing"=>"Tagesplan übernehmen","botany.route"=>"Pflegeweg starten",DispatchPlanner.Key=>"Tour starten",
        SiteOutlook.Key=>t.Selected=="water"?"Gießrunde starten":t.Selected=="harvest"?"Ernterunde starten":"Vorsorge vermerken",
        PlantTriage.Key=>StartsWork(t)?"Behandlung starten":"Beet beobachten",
        _=>"Hinweis öffnen"};
    void ConfirmDecision(BloomTicket t){
        bool work=StartsWork(t),helper=t.Ask.Helper;
        string action=t.Spec.Id,choice=t.Selected;
        var result=V.Brain.Commit(t,choice);
        if(!App.Act(result))return;
        ClearPlanner();
        if(work){App.Open("");View.Track(helper?V.Helper:V.Player);return;}
        if(action=="dynamics.outing"){SelectModule(moduleId);return;}
        if(action==SituationAdvice.Key&&V.Counsel().FirstOrDefault(r=>r.Topic==choice) is {} hint){
            CloseMind();
            if(hint is {Topic:"nature",Site:>0}&&V.By(hint.Site) is {} plant){OpenNature(plant);climateTab=1;}
            else Launch(hint.Topic);
            return;
        }
        planInfo=result.Message;
    }
    void DayWindow(){
        Box(151,248,466,558,Pine,16);
        T("Heute im Tal",181,291,385,26,Milk,false,true);
        T(V.DayPlan?.Caption??"Üblicher Tagesablauf",181,336,380,19,Sub);
        for(int i=0;i<Desk.Length;i++){
            var entry=Desk[i];
            // Der geöffnete Vergleich ist eine Auswahl. Die Haupthandlung bleibt das Bestätigen rechts.
            ChoiceButton(181,372+i*68,406,54,entry.Label,()=>PlanDecision(entry.Action),dayProposal!=null&&deskAction==entry.Action,advice:entry.Tip);
        }
        if(dayProposal is not {} t){
            T("Eine Entscheidung auswählen",658,290,758,25,Ink,false,true);
            if(planInfo!="")Hint(planInfo,658,340,738,Green,18,25);
            Hint("Wähle links einen Vergleich. Der Kern prüft jede Möglichkeit, bevor sie hier erscheint. Bei deinen eigenen Entscheidungen kannst du jede geprüfte Alternative selbst wählen. Im Modus Entscheidung darf ein freigegebenes lokales Modell die Auswahl vorschlagen.",658,408,716,Ink,20,30);
            Hint("Einkäufe und Übergaben haben Vorrang. Zum Gießen und Jäten gelten deine Einstellungen der Morgenrunde. Was du hier wählst, merkt sich Bloom Memory als Gewohnheit. Unter Talgeschehen kannst du jede Gewohnheit einzeln vergessen.",658,590,709,Fade,19,28);
            return;
        }
        var desk=Desk.FirstOrDefault(x=>x.Action==t.Spec.Id);
        var policy=V.Policy(t.Spec.Module);
        bool tour=t.Spec.Id==DispatchPlanner.Key;
        T(desk.Title??DecisionNames.Title(t.Spec.Id),658,283,tour?480:718,27,Ink,false,true);
        if(tour)SwitchButton(1160,261,270,42,"Mira liefert",()=>{App.Staff=!t.Ask.Helper;PlanDecision(DispatchPlanner.Key);},
            blocked:V.Shift||t.Ask.Helper?null:"Mira hat heute keine Schicht.",on:t.Ask.Helper,size:16,control:"Tour Person",
            advice:t.Ask.Helper?"Mira übernimmt die Tour. Ausgeschaltet lieferst du selbst, der Vergleich wird neu gerechnet.":"Du lieferst selbst. Eingeschaltet übernimmt Mira die Tour, der Vergleich wird neu gerechnet.");
        Hint(t.Available?t.State.Condition:t.State.Block+" "+t.State.Next,658,332,760,t.Available?Green:Rust,17,23);
        if(!t.Available)return;
        bool waiting=suggestion!=null;
        int step=t.State.Options.Count>4?54:57,y=384;
        foreach(var option in t.State.Options){
            bool pick=option.Id==t.Selected,own=t.Spec.Own&&!pick&&!waiting;
            string head=Head(option.Label),detail=head.Length<option.Label.Length?option.Label[(head.Length+3)..]:"";
            // Auswahl wie in allen Listen: hellere Platte und Messingmarke.
            Box(655,y,774,step-6,pick?Botanical.Hover:new Color("e4eee7"),10);
            if(pick)Box(657,y+(step-30)*.5f,3,24,Botanical.Brass,2);
            if(detail=="")T(head,670,y+(step-6)*.5f,580,17,pick?Milk:Ink);
            else{
                T(head,670,y+16,580,17,pick?Milk:Ink);
                T(detail,670,y+37,580,14,pick?Sub:Fade);
            }
            if(own)Button(1262,y+6,160,step-18,option.Id==planAnswer?"Modellrat wählen":"Wählen",()=>{
                var chosen=V.Brain.Choose(t,option.Id);
                planInfo=chosen.Ok?"Eigene Wahl · "+Head(option.Label):chosen.Message;
            },size:16,control:"Wählen "+option.Id,advice:"Diese geprüfte Alternative statt des Vorschlags übernehmen.");
            else T(pick?"Auswahl":option.Id==planAnswer?"Modellrat":option.Id==t.State.Native?"Kernvorschlag":"Alternative",1251,y+(step-6)*.5f,154,16,pick?Ochre:Green,false,true,true);
            y+=step;
        }
        if(waiting){
            T("Lokale Auswertung läuft …",662,680,703,18,Fade);
            Button(663,729,381,49,"Klassisch fortfahren",()=>{CancelTurn();planInfo="Klassische Auswahl";});
            return;
        }
        T(planInfo,662,674,753,17,Green);
        Hint(t.State.Reason+" "+t.Spec.Risk+".",662,703,757,Fade,15,20);
        string? block=!policy.CanOrder?"Unter Bereiche den Modus und die Auftragsfreigabe prüfen.":
            StartsWork(t)&&!V.Policy("logistics").CanOrder?"Bloom Logistics erlaubt keine Aufträge.":null;
        ConfirmButton(662,752,430,49,ConfirmLabel(t),()=>ConfirmDecision(t),blocked:block,primary:true,advice:t.Spec.Cost);
        Button(1113,752,315,49,"Freigabe prüfen",()=>{ClearPlanner();mindTab=0;mindQuery="";SelectModule(t.Spec.Module);});
    }
}
