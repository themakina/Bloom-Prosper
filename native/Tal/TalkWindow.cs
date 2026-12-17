using Bloom;
using Godot;
namespace Tal;

public partial class Hud
{
    BloomTicket? talk;
    Task<MindAnswer>? suggestion;
    CancellationTokenSource? stopModel;
    string proposal="",reply="",tone="",recommendation="";
    bool staleOffer;
    void BeginTalk(int stall,int actor,decimal unit){
        var t=V.Brain.Prepare(new(NeighbourBid.Key,actor,stall,chosen,grade,App.Amount,unit,App.Staff));
        if(t!=null)StartRound(t);
    }
    void CancelTurn(){
        stopModel?.Cancel();stopModel?.Dispose();stopModel=null;suggestion=null;
        reply="Klassische Auswertung";
    }
    void StartRound(BloomTicket t){
        CancelTurn();talk=t;staleOffer=false;tone=recommendation="";
        proposal=t.Ask.Ask>0?t.Ask.Ask.ToString("0.00",System.Globalization.CultureInfo.GetCultureInfo("de-DE")):"";
        if(!t.Available||V.Policy("market").Mode<Assistance.Analysis)return;
        stopModel=new();
        suggestion=V.Brain.AskLocal(t,Device,LocalLoad(),stopModel.Token);
        PollTalk();
    }
    internal void PollTalk(){
        PollOpinion();PollAmends();PollDaily();
        if(suggestion is not {IsCompleted:true} job||talk==null&&dayProposal==null)return;
        CancelTurn();
        if(dayProposal!=null){CompletePlan(job,dayProposal);QueueRedraw();return;}
        if(talk==null)return;
        if(job.IsCompletedSuccessfully){
            var answer=job.Result;
            var status=V.Brain.ApplyAnswer(talk,answer);
            staleOffer=!status.Ok;reply=status.Message;
            if(status.Ok&&answer.FromModel){
                tone=answer.Tone;
                if(talk.Selected!=answer.Choice&&talk.State.Options.FirstOrDefault(o=>o.Id==answer.Choice) is {} hint)
                    recommendation=$"Modellvorschlag {Euro.Show(hint.Unit)} je Stück. Angezeigt ist das klassische Gebot.";
            }
        }else reply="Lokaler Dienst nicht verfügbar · klassische Auswertung";
        QueueRedraw();
    }
    void CloseMind(){
        ForgetOpinion();ForgetAmends();bedDraft=null;ClearPlanner();talk=null;mindOpen=false;forgetPrompt=false;amendsText=forgetHabit="";
    }
    internal bool BackFromMind(){
        if(talk==null&&!mindOpen)return false;
        CloseMind();ClearCursor();QueueRedraw();return true;
    }
    void TalkWindow(){
        var ticket=talk!;var a=ticket.Ask;var q=ticket.State;
        var person=S.People[a.Actor];var policy=V.Policy("market");
        Modal(125,66,1350,755,$"Hofstand   /   {Product(a.Item)}   /   {a.Count} Stück   /   Runde {a.Round+1} von 3","Im Gespräch mit "+person.Name);
        LinkButton(1084,99,276,48,"Zurück zu den Geboten",()=>BackFromMind(),advice:"Ohne Buchung oder Absage zum Vergleich zurückkehren.");
        Box(155,197,447,585,Pine,18);
        Icon(a.Item,223,264,85);
        T(Product(a.Item),286,244,290,26,Milk,false,true);
        T($"{a.Count} Stück   ·   Güte {Valley.Content.Quality[a.Grade]}",286,282,286,18,Sub);
        T(Valley.Occupation(a.Actor),184,354,388,23,Milk,false,true);
        Hint(q.Condition,184,395,373,Sub,18,27);
        var prior=V.Experience(a.Actor);
        T("Aus bisherigen Gesprächen",184,504,380,20,Milk,false,true);
        Hint(prior==null?"Kein Verlauf verfügbar.":$"{prior.Sales} Übergaben · {prior.Refusals} Absagen · {prior.Interrupted} abgebrochene Wege. Bezahlt wurden {Euro.Show(prior.Paid)}.",184,545,374,Sub,18,26);
        T("Deine Preisvorstellung",184,672,390,18,Sub);
        T(a.Ask>0?Euro.Show(a.Ask)+" je Stück":"Offen für ein Gebot",184,722,390,25,Milk,false,true);
        if(!ticket.Available||ticket.Pick is not {} bid){
            T("Heute kein Gebot",651,252,741,28,Rust,false,true);
            Hint(q.Block+" "+q.Next,651,316,717,Ink,21,31);
            return;
        }
        bool waiting=suggestion!=null;
        string pre=tone=="warm"?"Danke für das Angebot! ":tone=="careful"?"Ich muss gut rechnen. ":"";
        T(waiting?"Der lokale Dienst prüft die Optionen …":reply,647,215,733,17,staleOffer?Rust:Green);
        Hint($"„{pre}{q.Reason} Ich biete {Euro.Show(bid.Unit)} je Stück.“",647,263,746,Ink,22,30);
        T(Euro.Show(bid.Total)+" bei Übergabe",647,361,731,31,Green,false,true);
        T($"{(a.Helper?"Mira":S.Name)}   ·   {bid.Metres:0.#} m   ·   ca. {Math.Ceiling(bid.Minutes)} Min.   ·   {a.Count} Stück reserviert ab Zusage",647,411,740,18,Ink);
        Hint(recommendation!=""?recommendation:"Die Kasse ändert sich erst am Ziel. Bei Abbruch bleibt die Ware am Hof und die Lieferung gilt als ausgefallen.",647,458,726,Fade,17,24);
        if(waiting){
            Button(647,573,344,52,"Klassisch fortfahren",CancelTurn,true);
            return;
        }
        string? block=staleOffer?"Erneut aus den Geboten wählen.":!policy.CanOrder?"Nur Auskunft. Prüfe Modus und Rechte im Spielmenü.":
            !V.Policy("logistics").CanOrder?"Im Spielmenü unter Bloom Logistics Aufträge zulassen.":null;
        bool floor=policy.Mode==Assistance.Autonomous;
        bool valid=Euro.TryUnit(proposal,out var unit);
        if(a.Round<2||floor){
            T(floor?"Stückpreis für Gegenangebot oder Mindestpreis für einmalige Freigabe":"Dein Gegenangebot in Euro je Stück",647,537,746,17,Ink,false,true);
            SearchField("talk.price",647,564,274,proposal,x=>proposal=x,"z. B. 3,50");
            if(a.Round<2)Button(944,560,421,48,"Gegenangebot",()=>{
                if(V.Brain.Counter(ticket,unit) is {} next)StartRound(next);
                else{staleOffer=true;reply="Gebot abgelaufen. Bitte erneut anfragen.";}
            },blocked:!valid?"Positiven Preis mit maximal zwei Nachkommastellen eingeben.":staleOffer?reply:null);
        }
        Hint(block??(proposal!=""&&!valid?"Bitte einen positiven Betrag mit höchstens zwei Nachkommastellen eingeben.":q.Next),647,652,744,block!=null||proposal!=""&&!valid?Rust:Green,17,23);
        void Agree(bool minimum){
            if(App.Act(minimum?V.Brain.Approve(ticket,unit):V.Brain.Commit(ticket,ticket.Selected))){
                App.Open("");View.Track(a.Helper?V.Helper:V.Player);
            }
        }
        CancelButton(647,711,219,53,"Absagen",()=>{if(App.Act(V.Brain.Decline(ticket)))BackFromMind();},
            blocked:!policy.CanOrder||staleOffer?block:null,advice:"Ohne Verkauf schließen. Die Absage zählt im Gesprächsverlauf.");
        if(floor)Button(880,711,220,53,"Ab Preis freigeben",()=>Agree(true),blocked:block??(!valid||unit>bid.Unit?"Mindestpreis fehlt oder liegt über dem Gebot.":null),
            advice:"Nur dieses Gebot freigeben, wenn es deinen Mindestpreis erreicht.");
        ConfirmButton(floor?1115:880,711,floor?250:485,53,"Lieferung zusagen",()=>Agree(false),blocked:block,primary:true,
            advice:"Dieses Gebot annehmen. Wunschpreis im Eingabefeld gilt nur für ein Gegenangebot oder die Preisgrenze.");
    }
}
