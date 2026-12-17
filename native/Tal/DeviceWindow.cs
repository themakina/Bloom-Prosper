using Bloom;
using Godot;
namespace Tal;

public partial class Hud
{
    void DeviceWindow(){
        T("Auf diesem Rechner",158,273,540,26,Ink,false,true);
        if(OperatingSystem.IsBrowser()){
            Hint("Das lokale Modell ist in der Desktopversion verfügbar. Im Browser gelten die klassischen Regeln.",158,345,754,Ink);
            return;
        }
        var e=draftDevice;
        Toggle("model.enabled",158,317,563,"Lokale Anfragen zulassen",e.Enabled,on=>draftDevice=draftDevice with{Enabled=on},"Nur an 127.0.0.1. Diese Freigabe gehört zum Gerät und folgt keinem Spielstand.");
        // The names the start script gives its three profiles. Any other name is a model of the player's own.
        string[] names=["qwen4-35b-a3b","gemma-4-12b-it","gemma-4-e2b-it"];
        int known=Array.IndexOf(names,e.Name);
        Choice("model.profile",158,381,534,["Qwen4-35B-A3B","Gemma 4 12B IT","Gemma 4 E2B IT","Anderes lokales Modell"],known<0?names.Length:known,
            i=>draftDevice=draftDevice with{Name=i<names.Length?names[i]:""},"Serverkennung übernehmen oder eigenen Namen eingeben.");
        SearchField("model.name",158,440,534,e.Name,s=>draftDevice=draftDevice with{Name=s},"Modellname des lokalen Servers");
        RangeField("model.port","Port",158,503,534,e.Port,1024,65535,n=>draftDevice=draftDevice with{Port=n});
        Choice("model.hardware",158,563,534,["CPU","Hybrid","GPU"],(int)e.Profile,i=>draftDevice=draftDevice with{Profile=(InferenceProfile)i},"Passend zum Start des Modelldienstes einstellen. Hier wird nur die Lastgrenze angewendet.");
        RangeField("model.deadline","Zeitlimit",158,624,534,e.Seconds,1,60,n=>draftDevice=draftDevice with{Seconds=n},"s");
        RangeField("model.ram","RAM frei",158,683,534,e.ReserveMb,128,16384,n=>draftDevice=draftDevice with{ReserveMb=n},"MiB",128);
        if(e.Profile!=InferenceProfile.Cpu)RangeField("model.video","Spiel-VRAM",158,742,534,e.VideoLimitMb,128,65536,n=>draftDevice=draftDevice with{VideoLimitMb=n},"MiB",128);
        Box(741,261,699,543,Pine,19);
        T("Lokales Sprachmodell",773,306,612,26,Milk,false,true);
        Hint("1. Starte den lokalen Dienst über Start-Modell.ps1 im Windows-Paket. Gewichte separat beziehen. Das Spiel lädt kein Modell herunter.",773,369,614,Sub,18,25);
        Hint("2. Namen und Port abgleichen, Anfragen erlauben und speichern. Unter Bereiche den Modus Entscheidung und die gewünschte Freigabe wählen.",773,471,614,Sub,18,25);
        Hint("Nur nötige Fakten und zulässige Optionen gehen an den lokalen Dienst. Bei Fehlern oder hoher Last greifen klassische Regeln. Speichergrenzen gelten für messbare Spielwerte.",773,573,614,Sub,17,24);
        // With a released model the window says whether a request would leave now, and which limit holds it back.
        if(Device.Enabled&&e==Device&&GateNote() is var gate)T(gate,773,655,611,16,gate.StartsWith("Jetzt gesperrt",StringComparison.Ordinal)?Ochre:Mint);
        T(!e.Valid()?"Bitte gültigen Modellnamen und Port eingeben.":e!=Device?"Änderungen noch nicht gespeichert":deviceStatus,773,686,611,17,Ochre);
        Button(773,724,629,52,"Geräteprofil speichern",SaveDevice,blocked:e.Valid()?null:"Modellname mit Buchstaben, Ziffern und - _ . / : eingeben.",primary:true);
    }
    // Bloom Social. The household answers a request to talk things over, natively or through the local model.
    BloomTicket? amends;
    Task<MindAnswer>? amendsJob;
    CancellationTokenSource? amendsStop;
    string amendsText="";
    int amendsActor;
    void ForgetAmends(){
        amendsStop?.Cancel();amendsStop?.Dispose();amendsStop=null;amends=null;amendsJob=null;
    }
    void AskAmends(int actor){
        ForgetAmends();amendsActor=actor;amendsText="";forgetPrompt=false;
        if(V.Brain.Prepare(new(Reconciliation.Key,actor)) is not {} ticket)return;
        if(!ticket.Available){amendsText=ticket.State.Block+" "+ticket.State.Next;return;}
        amends=ticket;
        if(V.Policy("relations").Mode<Assistance.Decision){SettleAmends();return;}
        amendsStop=new();
        amendsJob=V.Brain.AskLocal(ticket,Device,probeLoad??LocalLoad(),amendsStop.Token,probeService);
        PollAmends();
    }
    void PollAmends(){
        if(amendsJob is not {IsCompleted:true} job||amends is not {} ticket)return;
        amendsJob=null;
        if(job.IsCompletedSuccessfully)V.Brain.ApplyAnswer(ticket,job.Result);
        SettleAmends();
        QueueRedraw();
    }
    void SettleAmends(){
        if(amends is not {} ticket)return;
        var result=V.Brain.Commit(ticket,ticket.Selected);
        ForgetAmends();
        amendsText=result.Message;
        App.Act(result);
    }
    void MemoryWindow(){
        T("Haushalt auswählen",158,294,420,24,Ink,false,true);
        Choice("memory.actor",158,349,385,S.People.Skip(2).Take(4).Select(x=>x.Name).ToArray(),relative-2,
            i=>{relative=i+2;forgetPrompt=false;historyPage=0;ForgetAmends();amendsText="";},"Die letzten zwölf Gespräche je Haushalt, getrennt nach Hof.");
        if(!V.Policy("memory").CanRead){Hint("Unter Bereiche → Bloom Memory einschalten. Vorhandene Erinnerungen bleiben erhalten.",160,437,384,Ink);return;}
        var m=V.Experience(relative);
        T($"{m?.Sales??0} Übergaben   ·   {m?.Refusals??0} Absagen",158,443,402,19,Ink);
        T($"{m?.Interrupted??0} abgebrochene Wege",158,486,402,19,Ink);
        T(Euro.Show(m?.Paid??0)+" bezahlt",158,540,402,25,Green,false,true);
        var bond=V.BondWith(relative);
        bool asking=amendsJob!=null&&amendsActor==relative;
        if(bond!=null)T("Vertrauen   ·   "+bond.Mood,158,588,402,19,bond.Confidence>0?Green:bond.Strained?Rust:Ink,false,true);
        Hint(asking?"Der Haushalt überlegt …":amendsText!=""&&amendsActor==relative?amendsText:
            bond is {Promise:true}?"Der Haushalt wartet auf eine verlässliche Lieferung. Die nächste Übergabe zählt doppelt.":
            bond is {Strained:true}?"Nach Abbrüchen oder Absagen kannst du um eine Aussprache bitten. Der Haushalt entscheidet selbst.":
            "Die letzten zwölf Gespräche bleiben im Detail erhalten. Ältere Erfahrungen zählen als Bilanz.",158,624,382,Fade,16,22);
        if(asking)Button(158,690,381,44,"Nicht länger warten",SettleAmends,advice:"Der Haushalt antwortet sofort nach den festen Regeln.");
        else if(bond is {Strained:true} or {Promise:true}){
            var social=V.Policy("relations");
            Button(158,690,381,44,"Um Aussprache bitten",()=>AskAmends(relative),
                blocked:!social.CanOrder?"Unter Bereiche → Bloom Social den Modus Klassisch oder Entscheidung wählen.":
                    bond.Promise?"Der Haushalt wartet auf die zugesagte verlässliche Lieferung.":
                    bond.Talked==F.Day?"Heute habt ihr bereits gesprochen. Morgen ist ein neues Gespräch möglich.":null,
                advice:"Ein Gespräch je Tag. Es kostet nichts und bucht nichts. Der Ausgang wird in der Erinnerung dieses Haushalts vermerkt.");
        }
        if(m!=null)RiskButton(158,742,381,51,forgetPrompt?"Endgültig vergessen":"Gespräche vergessen",()=>{
            if(!forgetPrompt){forgetPrompt=true;return;}
            if(App.Act(V.ForgetTalks(relative)))forgetPrompt=false;
        },forgetPrompt,advice:"Löscht auch die Erfahrungsbilanz und das Wohlwollen dieses Haushalts. Buchungen und laufende Wege bleiben bestehen.");
        Box(590,270,846,529,Pine,17);
        T("Vereinbarungen",620,317,478,24,Milk,false,true);
        if(S.Intelligence?.Pending is {} pending&&pending.Actor==relative)T($"Unterwegs   ·   {Euro.Show(pending.Total)}",1032,318,374,17,Ochre,false,false,true);
        if(m==null){T("Noch kein abgeschlossenes Gespräch.",620,405,758,19,Sub);return;}
        if(m.Recent.Count<=6)historyPage=0;
        int y=391;
        foreach(var e in m.Recent.Skip(historyPage*6).Take(6)){
            T($"Tag {e.Day}   ·   {e.Count} × {Product(e.Item)}",620,y,365,18,Milk);
            T(e.Outcome switch{ConversationEnd.Delivered=>"Bezahlt",ConversationEnd.Cancelled=>"Abgebrochen",_=>"Abgelehnt"},1000,y,219,17,Sub);
            T(Euro.Show(e.Total),1221,y,179,20,Milk,false,true,true);y+=54;
        }
        if(m.Recent.Count>6)Button(623,731,775,44,historyPage==0?"Ältere Gespräche":"Neuere Gespräche",()=>historyPage=1-historyPage,dark:true);
    }
}
