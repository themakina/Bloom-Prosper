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

    int readingToday;
    bool stopDetail;
    MorningStep? ViewedStep=>stepsToday.ElementAtOrDefault(readingToday);
    internal string PreviewKey=>ViewedStep?.Key??"";
    void FrameToday(int index=0){
        readingToday=index;stop=0;singleTour=false;stopDetail=false;
        if(ViewedStep is {} step)FrameStops(step.Stops);
    }
    void ShowToday(int index){
        if(index<0||index>=stepsToday.Count)return;
        ForgetOpinion();
        FrameToday(index);
    }
    void TodayStatus(MorningStep step){
        string eta=Clock((F.Minutes+Math.Ceiling(step.Minutes))%1440);
        if(F.Minutes+Math.Ceiling(step.Minutes)>=1440)eta="morgen "+eta;
        Card(421,688,763,70,Pine,15);
        T($"Vorschau {readingToday+1}   ·   {step.Title}   ·   ab jetzt bis etwa {eta} Uhr",436,709,733,18,Milk,true,true);
        string info=step.Reason;
        if(stopDetail&&step.Stops.ElementAtOrDefault(stop) is {} leg){
            var action=Valley.Label(leg.Job.Tool);
            string goods=leg.Draw>0?" · "+Measures.Show(leg.Draw,Unit.Litre)+" nachfüllen":
                leg.Applied>0?" · "+Measures.Show(leg.Applied,Unit.Litre)+" an die Wurzeln":
                leg.Picked>0?" · "+leg.Picked+" Stück":"";
            info=$"Halt {stop+1} von {step.Stops.Count}   ·   {action}{goods}   ·   {Meters(leg.Metres)}   ·   ca. {Math.Ceiling(leg.Minutes)} Min.";
        }
        T(info,436,737,733,17,Mint,true);
    }
    bool TodayReturn(){
        if(App.Panel!=""||App.Tool!="look"||App.Drawing||!HasContinuation||!V.CanPlanMorning||V.Busy)return false;
        Card(421,701,763,57,Pine,15);
        T(App.NoteTime>0&&App.Note!=""?App.Note:"Nächsten Weg prüfen und bei Bedarf neu ordnen",436,730,455,17,Milk,true);
        Button(901,709,213,41,"Heute fortsetzen",ContinueToday,true,size:17,control:"Heute fortsetzen",
            advice:"Die Vorschau prüft Bedarf und Wege neu. Du startest nur einen Schritt.");
        Button(1123,709,49,41,"×",ResetToday,false,true,true,22,control:"Runde ausblenden",
            advice:"Die Reihenfolge für heute vergessen. Laufende Aufträge bleiben erhalten.");
        return true;
    }

    internal void ResetToday(){
        preferred=default;continuing=null;stepsToday.Clear();readingToday=0;stopDetail=false;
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
        FrameToday();
    }
    void MoveIdea(int from,int to,bool manual){
        if(from<0||to<0||from>=stepsToday.Count||to>=stepsToday.Count)return;
        if(manual)ForgetOpinion();
        var step=stepsToday[from];
        stepsToday.RemoveAt(from);stepsToday.Insert(to,step);
        preferred=(V,F.Day,stepsToday.Select(x=>x.Key).ToArray());
        FrameToday();
        QueueRedraw();
    }
    void TodayPanel(MorningRound p){
        T($"Heute {Valley.Content.Weather[F.Weather]} · morgen {Valley.Content.Weather[F.Forecast]}",Left,238,Span,17,Green);
        string[] labels=["Dringend","Pflege","Kurzer Weg"];
        for(int i=0;i<labels.Length;i++){
            int k=i;
            TabButton(Left+117*i,264,111,36,labels[i],()=>{focusToday=(MorningPriority)k;TodayList(p,true);},
                (int)focusToday==i,size:15,control:"Priorität "+labels[i]);
        }
        if(stepsToday.Count==0)Hint("Keine ausführbaren Schritte. Prüfe Pflegeprofil, Frist, freie Ware und Wege.",Left,354,Span,Ink);
        for(int i=0;i<stepsToday.Count;i++){
            int n=i,y=310+i*78;
            var step=stepsToday[i];
            var pick=new Godot.Rect2(Left,y,260,72);
            // Auswahl wie in allen Listen: hellere Platte und Messingmarke, nie die Farbe der Haupthandlung.
            Box(Left,y,Span,72,i==readingToday?Botanical.Hover:Hot(pick)?Slate:Deep,10);
            if(i==readingToday)Box(Left+2,y+24,3,24,Botanical.Brass,2);
            hits.Add((pick,()=>ShowToday(n),"Weg ansehen "+i));
            hints.Add((side?Project(pick):pick,"Weg ansehen "+i,true,step.Reason+" · Weg zeigen, ohne die Reihenfolge zu ändern."));
            T($"{i+1}   {step.Title}",Left+9,y+15,244,16,Ink,false,true);
            var why=step.Reason;
            if(Body.GetStringSize(why,fontSize:13).X>253){
                int end=why.IndexOf(',');
                why=(end>0&&end<35?why[..end]:why[..Math.Min(26,why.Length)])+" …";
            }
            T(why,Left+9,y+37,253,15,Green);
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
            "Empfehlung vorn · Reihenfolge anpassbar":opinionText!=""?ManualNotice:
            "Zeile zeigt Weg · Nummer zeigt Halt",Left,609,Span,16,Green);
        Button(Left,633,131,43,"Zur Runde",()=>{ForgetOpinion();careTab=0;FrameStops(p.Stops);},size:16);
        if(readingToday>0&&ViewedStep!=null){
            Button(Left+140,633,207,43,"An die erste Stelle",()=>MoveIdea(readingToday,0,true),true,size:16,control:"Als Erstes wählen");
            return;
        }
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
