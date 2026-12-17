using Bloom;
using Godot;
namespace Tal;

// What the valley decides by itself, and what the farm has decided: the day's demand,
// the neighbouring farms, the decisions of this session and the habits kept in the save.
public partial class Hud
{
    int habitPage;
    string forgetHabit="",dailyNote="";
    Task<MindAnswer>? dailyJob;
    BloomTicket? dailyTicket;
    CancellationTokenSource? dailyStop;
    Valley? dailyWorld;
    internal string DailyNote=>dailyNote;
    internal bool DailyPending=>dailyJob!=null;

    // The kernel has already decided at daybreak. A released local model may revise each
    // daily decision once while the game goes on. Nothing waits for its answer.
    void PollDaily(){
        if(dailyWorld!=V){
            dailyStop?.Cancel();dailyStop?.Dispose();dailyStop=null;
            dailyJob=null;dailyTicket=null;dailyWorld=V;dailyNote="";
        }
        if(dailyJob==null){
            if(V.S.Intelligence==null||V.Resting||!Device.Enabled&&probeService==null)return;
            if(V.Brain.NextDaily() is not {} ticket)return;
            dailyTicket=ticket;dailyStop=new();
            dailyNote="Lokales Modell prüft   ·   "+DecisionNames.Title(ticket.Spec.Id);
            dailyJob=V.Brain.AskLocal(ticket,Device,probeLoad??LocalLoad(),dailyStop.Token,probeService);
            return;
        }
        if(!dailyJob.IsCompleted||dailyTicket is not {} asked)return;
        var job=dailyJob;
        dailyJob=null;dailyTicket=null;dailyStop?.Dispose();dailyStop=null;
        string title=DecisionNames.Title(asked.Spec.Id);
        if(!job.IsCompletedSuccessfully){dailyNote="Kernregel bleibt   ·   "+title;QueueRedraw();return;}
        var answer=job.Result;
        var result=V.Brain.Revise(asked,answer);
        if(result.Ok&&answer.FromModel){
            dailyNote="Lokales Modell   ·   "+title;
            App.Act(Result.Yes("Lokales Modell · "+result.Message));
        }else dailyNote="Kernregel bleibt   ·   "+title+"   ·   "+(answer.FromModel?result.Message:answer.Status.Split(" · ")[0]);
        QueueRedraw();
    }

    void PulseWindow(){
        Box(151,248,466,558,Pine,16);
        T("Heute gefragt",181,291,385,26,Milk,false,true);
        var economy=V.Policy("economy");
        bool lively=economy.Mode==Assistance.Autonomous;
        if(V.DemandToday is {} focus){
            Icon(focus.Item,207,348,44);
            T(Product(focus.Item),240,338,330,22,Ochre,false,true);
            T(focus.Cause,240,366,330,16,Sub);
            Hint("Haushalte bieten am Hofstand heute mehr dafür, höchstens bis zur Grenze des Stands.",181,404,395,Sub,16,22);
        }else Hint(lively?"Heute gibt es keine besondere Nachfrage. Morgen entscheidet das Dorf neu.":
            "Unter Bereiche → Bloom Economy den Modus Täglich automatisch wählen. Dann fragt das Dorf jeden Tag eine Ware besonders nach.",181,340,395,Sub,17,24);
        T("Nachbarbetriebe",181,474,385,24,Milk,false,true);
        var farms=V.Neighbours;
        if(farms.Count==0||V.Policy("world").Mode!=Assistance.Autonomous&&farms.All(f=>f.Plan==null&&f.Deliveries==0))
            Hint("Unter Bereiche → Bloom World den Modus Täglich automatisch wählen. Dann wählen drei Nachbarbetriebe ihre Kulturen selbst und liefern an den Regionalmarkt.",181,518,395,Sub,17,24);
        else for(int i=0;i<farms.Count;i++){
            var farm=farms[i];
            int y=516+i*96;
            T(Valley.EstateName(farm.Id),181,y,395,19,Milk,false,true);
            T(farm.Plan is {} plan?$"{Product(plan.Crop)}   ·   {plan.Units} Stück   ·   Lieferung an Tag {plan.Due}":farm.Rest==V.F.Day?"Die Fläche ruht heute   ·   morgen wird wieder angebaut":"Die Fläche ruht",181,y+27,395,17,Sub);
            T(farm.Deliveries==0?"Noch keine Lieferung":$"{(farm.Deliveries==1?"1 Lieferung":farm.Deliveries+" Lieferungen")}   ·   {farm.Units} Stück   ·   {Euro.Show(farm.Earned)}",181,y+52,395,16,Mint);
        }

        T("Zuletzt entschieden",658,283,420,25,Ink,false,true);
        T(dailyNote,1084,285,346,15,Green,false,false,true);
        var trail=V.Brain.Trail;
        if(trail.Count==0)Hint("Noch ist nichts entschieden. Das Protokoll nennt zu jeder Entscheidung, ob eine Kernregel, das lokale Modell oder du selbst gewählt hast. Die letzten 24 Einträge bleiben mit dem Hof gespeichert.",658,332,740,Fade,17,24);
        int row=320;
        for(int i=trail.Count-1;i>=Math.Max(0,trail.Count-5);i--){
            var e=trail[i];
            Box(655,row,774,41,new Color("e4eee7"),9);
            T($"Tag {e.Day}   {e.Minute/60:00}:{e.Minute%60:00}",670,row+21,118,15,Fade);
            T(DecisionNames.Title(e.Action),794,row+21,172,16,Ink,false,true);
            T(e.Label,972,row+21,300,15,Ink);
            T(DecisionNames.Source(e),1278,row+21,138,15,e.Changed?Rust:Green,false,false,true);
            row+=47;
        }

        T("Gewohnheiten des Hofes",658,590,420,24,Ink,false,true);
        if(!V.Policy("memory").CanRead){
            Hint("Bloom Memory ist ausgeschaltet. Gemerktes bleibt erhalten und wirkt erst wieder, wenn du den Bereich einschaltest.",658,632,740,Fade,17,24);
            return;
        }
        var habits=V.Habits.OrderByDescending(h=>h.Value.Last).ThenBy(h=>h.Key,StringComparer.Ordinal).ToArray();
        if(habits.Length==0){
            Hint("Noch nichts gemerkt. Bloom Memory zählt, welche Art von Alternative du bei eigenen Entscheidungen wählst. Ab drei Entscheidungen mit klarer Mehrheit richtet sich der Vorschlag des Kerns danach.",658,632,740,Fade,17,24);
            return;
        }
        int pages=(habits.Length+2)/3;
        habitPage=Math.Clamp(habitPage,0,pages-1);
        if(pages>1)PageButton(1230,568,200,40,$"Seite {habitPage+1} von {pages}   ›",()=>{habitPage=(habitPage+1)%pages;forgetHabit="";},size:16,control:"Gewohnheiten blättern");
        int line=622;
        foreach(var (key,habit) in habits.Skip(habitPage*3).Take(3)){
            Box(655,line,774,50,new Color("e4eee7"),10);
            T(DecisionNames.Title(key),670,line+25,176,17,Ink,false,true);
            T(habit.Preferred is {} kind?$"Gewohnt   ·   {DecisionNames.Kind(key,kind)}   ·   {habit.Picks[kind]} von {habit.Total}":
                (habit.Total==1?"1 Entscheidung":habit.Total+" Entscheidungen")+"   ·   noch keine klare Gewohnheit",852,line+25,366,16,Ink);
            RiskButton(1230,line+5,190,40,forgetHabit==key?"Wirklich vergessen":"Vergessen",()=>{
                if(forgetHabit!=key){forgetHabit=key;return;}
                if(App.Act(V.ForgetHabit(key)))forgetHabit="";
            },forgetHabit==key,size:16,control:"Gewohnheit vergessen "+key,advice:"Löscht nur diese Gewohnheit. Aufträge, Verkäufe und Belege bleiben erhalten.");
            line+=58;
        }
    }
}
