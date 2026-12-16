using Bloom;
namespace Tal;

public partial class Hud
{
    readonly List<MorningStep> stepsToday=[];
    MorningPriority focusToday;
    (Valley? world,int day,string[]? keys) preferred;
    // Keep only the user's choices for this day. Never keep a quote or start a follow-up automatically.
    (int[]? area,int[] skip,CareSettings profile)? continuing;
    bool HasContinuation=>continuing!=null&&preferred.world==V&&preferred.day==F.Day;

    void ContinueToday(){
        if(!HasContinuation||continuing is not {} saved||!V.CanPlanMorning)return;
        bool Own(int id)=>V.By(id) is {Grows:true,Owner:0};
        OpenMorning(saved.area?.Where(Own));
        excludedBeds.UnionWith(saved.skip.Where(Own));
        RefreshMorning(saved.profile);
        TodayList(morning!);
    }

    void FrameFirst(){
        stop=0;singleTour=false;
        if(stepsToday.Count>0)FrameStops(stepsToday[0].Stops);
    }

    internal void ResetToday(){
        preferred=default;continuing=null;stepsToday.Clear();
    }
    void TodayList(MorningRound p,bool reset=false){
        ForgetOpinion();careTab=3;
        if(preferred.world!=V||preferred.day!=F.Day){
            preferred=(V,F.Day,null);continuing=null;
            focusToday=MorningPriority.Urgent;
        }
        if(reset)preferred.keys=null;
        stepsToday.Clear();stepsToday.AddRange(V.MorningIdeas(p,focusToday,preferred.keys));
        if(stepsToday.Count==0&&HasContinuation)continuing=null;
        FrameFirst();
    }
    void MoveIdea(int from,int to,bool manual){
        if(from<0||to<0||from>=stepsToday.Count||to>=stepsToday.Count)return;
        if(manual)ForgetOpinion();
        var step=stepsToday[from];
        stepsToday.RemoveAt(from);stepsToday.Insert(to,step);
        preferred=(V,F.Day,stepsToday.Select(x=>x.Key).ToArray());
        if(from==0||to==0)FrameFirst();
        QueueRedraw();
    }
    void TodayPanel(MorningRound p){
        T($"Heute {Valley.Content.Weather[F.Weather]} · morgen {Valley.Content.Weather[F.Forecast]}",Left,238,Span,17,Green);
        string[] labels=["Dringend","Pflege","Kurzer Weg"];
        for(int i=0;i<labels.Length;i++){
            int k=i;
            Button(Left+117*i,264,111,36,labels[i],()=>{focusToday=(MorningPriority)k;TodayList(p,true);},
                (int)focusToday==i,size:15,control:"Priorität "+labels[i]);
        }
        if(stepsToday.Count==0)Hint("Keine ausführbaren Schritte. Prüfe Pflegeprofil, Frist, freie Ware und Wege.",Left,354,Span,Ink);
        for(int i=0;i<stepsToday.Count;i++){
            int n=i,y=310+i*78;
            var step=stepsToday[i];
            Box(Left,y,Span,72,i==0?Mint:new("e7ede5"),10);
            T($"{i+1}   {step.Title}",Left+9,y+15,244,16,Ink,false,true);
            T(step.Reason,Left+9,y+37,253,15,Green);
            T($"{Meters(step.Metres)}   ·   ca. {Math.Ceiling(step.Minutes)} Min.",Left+9,y+57,253,15,Fade);
            Button(Left+266,y+14,35,43,"↑",()=>MoveIdea(n,n-1,true),enabled:n>0,control:"Vorziehen "+i);
            Button(Left+305,y+14,35,43,"↓",()=>MoveIdea(n,n+1,true),enabled:n+1<stepsToday.Count,control:"Später "+i);
        }
        bool whole=careArea==null&&excludedBeds.Count==0&&p.Settings==V.MorningSettings;
        Button(Left,551,Span,37,"Lokale Empfehlung für Schritt 1",()=>{
            RequestOpinion(new("priority.morning",0,Item:string.Join(',',stepsToday.Select(x=>x.Key)),Grade:(int)focusToday),choice=>
                MoveIdea(stepsToday.FindIndex(x=>x.Key==choice.Id),0,false));
        },enabled:whole&&stepsToday.Count>1&&opinionJob==null,size:16,
            advice:"Für mehrere Schritte des gespeicherten Hofprofils. Deine Auswahl kannst du jederzeit selbst sortieren.");
        T(opinionJob!=null?"Lokale Anfrage läuft · freie Wahl":opinionText.StartsWith("Lokale Empfehlung")?
            "Empfehlung vorn · Reihenfolge anpassbar":opinionText!=""?"Manuelle Wahl · lokaler Rat fehlt":
            "Der Weg zeigt Schritt 1. Nur dieser startet.",Left,609,Span,16,Green);
        Button(Left,633,131,43,"Zur Runde",()=>{ForgetOpinion();careTab=0;FrameStops(p.Stops);},size:16);
        Button(Left+140,633,207,43,"Schritt 1 starten",()=>{
            if(stepsToday.Count==0)return;
            if(!App.Act(V.StartStep(stepsToday[0]))){
                RefreshMorning(care);TodayList(morning!);return;
            }
            // If interrupted, the unfinished stop stays first. Completed visits naturally drop out.
            preferred=(V,F.Day,stepsToday.Select(x=>x.Key).ToArray());
            continuing=(careArea?.ToArray(),excludedBeds.ToArray(),p.Settings);
            stepsToday.Clear();
            App.Open("jobs");View.Track(V.Player);
        },true,stepsToday.Count>0,size:16,control:"Heute starten");
    }
}
