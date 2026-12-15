using Godot;
namespace Tal;

public partial class Hud
{
    BloomTicket? dayProposal;
    string planAnswer="",planInfo="";
    void ClearPlanner(){
        CancelTurn();dayProposal=null;planAnswer=planInfo="";
    }
    void PlanToday(bool village){
        ClearPlanner();
        dayProposal=V.Brain.Prepare(new(village?"dynamics.outing":"botany.route",0));
        if(dayProposal is not {Available:true} ticket)return;
        stopModel=new();
        suggestion=V.Brain.AskLocal(ticket,Device,LocalLoad(),stopModel.Token);
        PollTalk();
    }
    void CompletePlan(Task<MindAnswer> job,BloomTicket ticket){
        if(!job.IsCompletedSuccessfully){planInfo="Klassische Auswahl nach lokalem Fehler.";return;}
        var answer=job.Result;var result=V.Brain.ApplyAnswer(ticket,answer);
        planInfo=result.Message;
        if(result.Ok)planAnswer=answer.Choice;
    }
    void DayWindow(){
        Box(151,248,466,558,Pine,16);
        T("Heute im Tal",181,291,385,26,Milk,false,true);
        T(V.DayPlan?.Caption??"Üblicher Tagesablauf",181,336,380,19,Sub);
        Button(181,386,406,54,"Dorfleben planen",()=>PlanToday(true),dark:true,advice:"Treffpunkte und öffentliche Spazierwege anhand des Wetters vergleichen.");
        Hint("Einkäufe und Übergaben haben Vorrang. Nachts kehren die Haushalte heim. Bis Mitternacht gilt die letzte bestätigte Auswahl.",181,484,395,Sub,17,24);
        Button(181,601,406,54,"Pflegewege vergleichen",()=>PlanToday(false),dark:true,advice:"Vorschläge mit tatsächlichen Fußwegen, Brunnenstopps und Wasserrücklage.");
        Hint("Zum Gießen und Jäten gelten deine Einstellungen der Morgenrunde. Ernten und Düngen bleiben außen vor.",181,699,391,Sub,17,24);
        if(dayProposal is not {} t){
            T("Dorfleben oder Pflegewege auswählen",658,290,758,25,Ink,false,true);
            Hint("Wähle links einen Vergleich. Unter Bereiche kannst du Bloom Dynamics und Bloom Botany einzeln einstellen. Im Modus Entscheidung darf ein freigegebenes Modell aus geprüften Varianten wählen.",658,368,716,Ink,20,30);
            Hint("Nur Bloom Dynamics kann auf Wunsch zum Tageswechsel selbstständig einen wetterabhängigen Plan einsetzen. Die automatische Tageswahl erfolgt über die Spielregeln.",658,550,709,Fade,19,28);
            return;
        }
        bool village=t.Spec.Module=="dynamics";
        var policy=V.Policy(t.Spec.Module);
        T(village?"Wege und Begegnungen":"Beete, Wasser und Wege",658,283,718,27,Ink,false,true);
        Hint(t.Available?t.State.Condition:t.State.Block+" "+t.State.Next,658,340,738,t.Available?Green:Rust,18,25);
        if(!t.Available)return;
        int y=396;
        foreach(var option in t.State.Options){
            bool pick=option.Id==t.Selected;
            Box(655,y,774,49,pick?Pine:new Color("e4eee7"),10);
            T(option.Label,670,y+24,572,18,pick?Milk:Ink);
            T(pick?"Auswahl":option.Id==planAnswer?"Modellrat":"Alternative",1251,y+24,154,16,pick?Ochre:Green,false,true,true);
            y+=56;
        }
        if(suggestion!=null){
            T("Lokale Auswertung läuft …",662,668,703,18,Fade);
            Button(663,729,381,49,"Klassisch fortfahren",()=>{CancelTurn();planInfo="Klassische Auswahl";});
            return;
        }
        T(planInfo,662,658,753,17,Green);
        Hint(t.State.Reason+" "+t.Spec.Risk+".",662,697,757,Fade,16,23);
        string? block=!policy.CanOrder?"Unter Bereiche den Modus und die Auftragsfreigabe prüfen.":
            !village&&!V.Policy("logistics").CanOrder?"Bloom Logistics erlaubt keine Aufträge.":null;
        Button(662,752,430,49,village?"Tagesplan übernehmen":"Pflegeweg starten",()=>{
            if(!App.Act(V.Brain.Commit(t,t.Selected)))return;
            ClearPlanner();
            if(village)SelectModule(moduleId);
            else{App.Open("");View.Track(V.Player);}
        },blocked:block,primary:true,advice:t.Spec.Cost);
        Button(1113,752,315,49,"Freigabe prüfen",()=>{ClearPlanner();mindTab=0;mindQuery="";SelectModule(t.Spec.Module);});
    }
}
