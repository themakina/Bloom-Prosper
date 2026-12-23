using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Hud  // ↳ Definiert die Klasse Hud
{  // ↳ Beginn von Hud
    readonly List<MorningStep> stepsToday=[];  // ↳ Initialisiert stepsToday mit []
    internal const string FirstStep="Das ist schon der erste Schritt.";  // ↳ Hinweis an „↑“ beim ersten Schritt der Runde, die Probe vergleicht damit.
    internal const string LastStep="Das ist schon der letzte Schritt.";  // ↳ Hinweis an „↓“ beim letzten Schritt der Runde.
    internal const string NoStepToday="Keine ausführbaren Schritte. Prüfe Pflegeprofil, Frist, freie Ware und Wege.";  // ↳ Hinweis der leeren Liste und Grund an „Schritt 1 starten“.
    // Die lokale Empfehlung ordnet mehrere Schritte der ganzen Runde. Jede Sperre nennt, was ihr fehlt, und den Rückweg.
    internal const string AdviceFewSteps="Eine Empfehlung braucht mindestens zwei Schritte zur Wahl.";  // ↳ Grund bei keinem oder nur einem Schritt.
    internal const string AdviceOwnArea="Nur für alle Beete. In einer eigenen Auswahl ordnest du selbst.";  // ↳ Grund in einer Runde für markierte Beete.
    internal const string AdviceSkipped="Nur ohne ausgelassene Beete. Unter „Beete“ kannst du sie wieder einbeziehen.";  // ↳ Grund, wenn in dieser Runde Beete ausgelassen sind.
    internal const string AdviceOwnCare="Nur mit dem gespeicherten Pflegeprofil. Unter „Profil“ kannst du die geänderte Pflege merken.";  // ↳ Grund bei einer Pflegewahl, die vom gemerkten Profil abweicht.
    MorningPriority focusToday;  // ↳ Legt focusToday vom Typ MorningPriority an
    (Valley? world,int day,string[]? keys) preferred;  // ↳ Legt preferred vom Typ (Valley? world,int day,string[]? keys) an
    // Keep only the user's choices for this day. Never keep a quote or start a follow-up automatically.
    (int[]? area,int[] skip,CareSettings profile)? continuing;  // ↳ Legt continuing vom Typ (int[]? area,int[] skip,CareSettings… an
    bool HasContinuation=>continuing!=null&&preferred.world==V&&preferred.day==F.Day;  // ↳ HasContinuation liefert continuing!=null&&preferred.world=…

    void ContinueToday(){  // ↳ Definiert die Aktion ContinueToday
        if(!HasContinuation||continuing is not {} saved||!V.CanPlanMorning)return;  // ↳ Beendet den Aufruf, falls !HasContinuation||continuing is not {}…
        bool Own(int id)=>V.By(id) is {Grows:true,Owner:0};  // ↳ Definiert die lokale Funktion Own
        OpenMorning(saved.area?.Where(Own));  // ↳ Ruft OpenMorning mit saved.area?.Where(Own) auf
        excludedBeds.UnionWith(saved.skip.Where(Own));  // ↳ Ruft excludedBeds.UnionWith mit saved.skip.Where(Own) auf
        RefreshMorning(saved.profile);  // ↳ Ruft RefreshMorning mit saved.profile auf
        TodayList(morning!);  // ↳ Ruft TodayList mit morning! auf
    }  // ↳ Ende von ContinueToday

    int readingToday;  // ↳ Legt readingToday vom Typ int an
    bool stopDetail;  // ↳ Legt stopDetail vom Typ bool an
    MorningStep? ViewedStep=>stepsToday.ElementAtOrDefault(readingToday);  // ↳ ViewedStep liefert stepsToday.ElementAtOrDefault(readingToday…
    internal string PreviewKey=>ViewedStep?.Key??"";  // ↳ PreviewKey liefert ViewedStep?.Key oder ersatzweise ""
    void FrameToday(int index=0){  // ↳ Definiert die Aktion FrameToday
        readingToday=index;stop=0;singleTour=false;stopDetail=false;  // ↳ Setzt readingToday auf index
        if(ViewedStep is {} step)FrameStops(step.Stops);  // ↳ Ruft FrameStops mit step.Stops auf, falls ViewedStep is {} step
    }  // ↳ Ende von FrameToday
    void ShowToday(int index){  // ↳ Definiert die Aktion ShowToday
        if(index<0||index>=stepsToday.Count)return;  // ↳ Beendet den Aufruf, falls index<0||index>=stepsToday.Count
        ForgetOpinion();  // ↳ Ruft ForgetOpinion auf
        FrameToday(index);  // ↳ Ruft FrameToday mit index auf
    }  // ↳ Ende von ShowToday
    void TodayStatus(MorningStep step){  // ↳ Definiert die Aktion TodayStatus
        string eta=Clock((F.Minutes+Math.Ceiling(step.Minutes))%1440);  // ↳ Initialisiert eta mit Clock((F.Minutes+Math.Ceiling(step.Minutes…
        if(F.Minutes+Math.Ceiling(step.Minutes)>=1440)eta="morgen "+eta;  // ↳ Setzt eta auf "morgen "+eta, falls F.Minutes+Math.Ceiling(step.Minutes)>…
        Card(421,688,763,70,Pine,15);  // ↳ Ruft Card auf
        T($"Vorschau {readingToday+1}   ·   {step.Title}   ·   ab jetzt bis etwa {eta} Uhr",436,709,733,18,Milk,true,true);  // ↳ Ruft T auf
        string info=step.Reason;  // ↳ Initialisiert info mit step.Reason
        if(stopDetail&&step.Stops.ElementAtOrDefault(stop) is {} leg){  // ↳ Führt den Zweig aus, wenn stopDetail&&step.Stops…
            var action=Valley.Label(leg.Job.Tool);  // ↳ Initialisiert action mit Valley.Label(leg.Job.Tool)
            string goods=leg.Draw>0?" · "+Measures.Show(leg.Draw,Unit.Litre)+" nachfüllen":  // ↳ Initialisiert goods mit je nach leg.Draw>0 entweder " · "+Measures… oder leg.Applied>0?" ·…
                leg.Applied>0?" · "+Measures.Show(leg.Applied,Unit.Litre)+" an die Wurzeln":  // ↳ Verknüpft die Teilausdrücke mit >
                leg.Picked>0?" · "+leg.Picked+" Stück":"";  // ↳ Verknüpft die Teilausdrücke mit >
            info=$"Halt {stop+1} von {step.Stops.Count}   ·   {action}{goods}   ·   {Meters(leg.Metres)}   ·   ca. {Math.Ceiling(leg.Minutes)} Min.";  // ↳ Setzt info auf $"Halt {stop+1} von {step.Stops.Count} ·…
        }  // ↳ Ende von Bedingung stopDetail&&step.Stops…
        T(info,436,737,733,17,Mint,true);  // ↳ Ruft T auf
    }  // ↳ Ende von TodayStatus
    bool TodayReturn(){  // ↳ Definiert TodayReturn mit Rückgabetyp bool
        if(App.Panel!=""||App.Tool!="look"||App.Drawing||!HasContinuation||!V.CanPlanMorning||V.Busy)return false;  // ↳ Liefert false, falls App.Panel!=""||App.Tool!="look"||App…
        Card(421,701,763,57,Pine,15);  // ↳ Ruft Card auf
        T(App.NoteTime>0&&App.Note!=""?App.Note:"Nächsten Weg prüfen und bei Bedarf neu ordnen",436,730,455,17,Milk,true);  // ↳ Ruft T auf
        Button(901,709,213,41,"Heute fortsetzen",ContinueToday,true,size:17,control:"Heute fortsetzen",  // ↳ Bietet „Heute fortsetzen“ als Aktion an
            advice:"Die Vorschau prüft Bedarf und Wege neu. Du startest nur einen Schritt.");  // ↳ Übergibt "Die Vorschau prüft Bedarf und Wege neu.…
        Button(1123,709,49,41,"×",ResetToday,false,true,true,22,control:"Runde ausblenden",  // ↳ Bietet „×“ als Aktion an
            advice:"Die Reihenfolge für heute vergessen. Laufende Aufträge bleiben erhalten.");  // ↳ Übergibt "Die Reihenfolge für heute vergessen.…
        return true;  // ↳ Liefert true
    }  // ↳ Ende von TodayReturn

    internal void ResetToday(){  // ↳ Definiert die Aktion ResetToday
        preferred=default;continuing=null;stepsToday.Clear();readingToday=0;stopDetail=false;  // ↳ Setzt preferred auf default
    }  // ↳ Ende von ResetToday
    void TodayList(MorningRound p,bool reset=false){  // ↳ Definiert die Aktion TodayList
        ForgetOpinion();careTab=3;  // ↳ Ruft ForgetOpinion auf
        if(preferred.world!=V||preferred.day!=F.Day){  // ↳ Führt den Zweig aus, wenn preferred.world!=V||preferred.day!=F.Day
            preferred=(V,F.Day,null);continuing=null;  // ↳ Setzt preferred auf (V,F.Day,null)
            focusToday=MorningPriority.Urgent;  // ↳ Setzt focusToday auf MorningPriority.Urgent
        }  // ↳ Ende von Bedingung preferred.world!=V||preferred…
        if(reset)preferred.keys=null;  // ↳ Setzt preferred.keys auf null, falls reset
        stepsToday.Clear();stepsToday.AddRange(V.MorningIdeas(p,focusToday,preferred.keys));  // ↳ Leert stepsToday
        if(stepsToday.Count==0&&HasContinuation)continuing=null;  // ↳ Setzt continuing auf null, falls stepsToday.Count==0&&HasContinuation
        FrameToday();  // ↳ Ruft FrameToday auf
    }  // ↳ Ende von TodayList
    void MoveIdea(int from,int to,bool manual){  // ↳ Definiert die Aktion MoveIdea
        if(from<0||to<0||from>=stepsToday.Count||to>=stepsToday.Count)return;  // ↳ Beendet den Aufruf, falls from<0||to<0||from>=stepsToday…
        if(manual)ForgetOpinion();  // ↳ Ruft ForgetOpinion auf, falls manual
        var step=stepsToday[from];  // ↳ Initialisiert step mit stepsToday[from]
        stepsToday.RemoveAt(from);stepsToday.Insert(to,step);  // ↳ Ruft stepsToday.RemoveAt mit from auf
        preferred=(V,F.Day,stepsToday.Select(x=>x.Key).ToArray());  // ↳ Setzt preferred auf (V,F.Day,stepsToday.Select(x=>x.Key)…
        FrameToday();  // ↳ Ruft FrameToday auf
        QueueRedraw();  // ↳ Ruft QueueRedraw auf
    }  // ↳ Ende von MoveIdea
    void TodayPanel(MorningRound p){  // ↳ Definiert die Aktion TodayPanel
        T($"Heute {Valley.Content.Weather[F.Weather]} · morgen {Valley.Content.Weather[F.Forecast]}",Left,238,Span,17,Green);  // ↳ Ruft T auf
        string[] labels=["Dringend","Pflege","Kurzer Weg"];  // ↳ Initialisiert labels mit ["Dringend","Pflege","Kurzer Weg"]
        for(int i=0;i<labels.Length;i++){  // ↳ Wiederholt den Schritt, solange i<labels.Length
            int k=i;  // ↳ Initialisiert k mit i
            TabButton(Left+117*i,264,111,36,labels[i],()=>{focusToday=(MorningPriority)k;TodayList(p,true);},  // ↳ Ruft TabButton auf
                (int)focusToday==i,size:15,control:"Priorität "+labels[i]);  // ↳ Übergibt (int)focusToday==i
        }  // ↳ Ende von Zählschleife
        if(stepsToday.Count==0)Hint(NoStepToday,Left,354,Span,Ink);  // ↳ Erklärt die leere Liste mit demselben Text wie die gesperrte Starttaste.
        for(int i=0;i<stepsToday.Count;i++){  // ↳ Wiederholt den Schritt, solange i<stepsToday.Count
            int n=i,y=310+i*78;  // ↳ Legt n, y vom Typ int an
            var step=stepsToday[i];  // ↳ Initialisiert step mit stepsToday[i]
            // Zeile wie in allen Listen: Die Auswahl zeigt die hellere Platte mit Messingmarke, nie die Farbe
            // der Haupthandlung. Die Pfeile rechts sind eigene Mengentasten neben der Trefferfläche der Zeile.
            Box(Left,y,Span,72,Deep,10);  // ↳ Ruft Box auf
            RowFace(new(Left,y,260,72),"Weg ansehen "+i,()=>ShowToday(n),i==readingToday,  // ↳ Ruft RowFace auf
                tip:step.Reason+" · Weg zeigen, ohne die Reihenfolge zu ändern.");  // ↳ Übergibt step.Reason+" · Weg zeigen, ohne die…
            T($"{i+1}   {step.Title}",Left+9,y+15,244,16,Ink,false,true);  // ↳ Ruft T auf
            var why=step.Reason;  // ↳ Initialisiert why mit step.Reason
            if(Body.GetStringSize(why,fontSize:13).X>253){  // ↳ Führt den Zweig aus, wenn Body.GetStringSize(why,fontSize:13)…
                int end=why.IndexOf(',');  // ↳ Initialisiert end mit why.IndexOf(',')
                why=(end>0&&end<35?why[..end]:why[..Math.Min(26,why.Length)])+" …";  // ↳ Setzt why auf (end>0&&end<35?why[..end]:why[..Math.Min…
            }  // ↳ Ende von Bedingung Body.GetStringSize(why…
            T(why,Left+9,y+37,253,15,Green);  // ↳ Ruft T auf
            T($"{Meters(step.Metres)}   ·   ca. {Math.Ceiling(step.Minutes)} Min.",Left+9,y+57,253,15,Fade);  // ↳ Ruft T auf
            // Die Pfeile sind Mengentasten. Am Anfang und am Ende der Runde bleiben sie matt und nennen am Zeiger den Grund (BP-136.01).
            PageButton(Left+266,y+14,35,43,"↑",()=>MoveIdea(n,n-1,true),blocked:n>0?null:FirstStep,control:"Vorziehen "+i);  // ↳ Zieht den Schritt eine Stelle vor.
            PageButton(Left+305,y+14,35,43,"↓",()=>MoveIdea(n,n+1,true),blocked:n+1<stepsToday.Count?null:LastStep,control:"Später "+i);  // ↳ Schiebt den Schritt eine Stelle nach hinten.
        }  // ↳ Ende von Zählschleife
        string? adviceBlock=stepsToday.Count<2?AdviceFewSteps:careArea!=null?AdviceOwnArea:  // ↳ Wählt den ersten fehlenden Teil: zwei Schritte, alle Beete,
            excludedBeds.Count>0?AdviceSkipped:p.Settings!=V.MorningSettings?AdviceOwnCare:null;  // ↳ kein ausgelassenes Beet und das gemerkte Pflegeprofil. Sonst bleibt die Empfehlung frei.
        if(opinionJob!=null)Busy("Lokale Empfehlung für Schritt 1");  // ↳ Zeigt während der laufenden Anfrage Verarbeitung statt einer Sperre und nimmt keine zweite an.
        Button(Left,551,Span,37,"Lokale Empfehlung für Schritt 1",()=>{  // ↳ Bietet „Lokale Empfehlung für Schritt 1“ als Aktion an
            RequestOpinion(new("priority.morning",0,Item:string.Join(',',stepsToday.Select(x=>x.Key)),Grade:(int)focusToday),choice=>  // ↳ Ruft RequestOpinion auf
                MoveIdea(stepsToday.FindIndex(x=>x.Key==choice.Id),0,false));  // ↳ Ruft MoveIdea auf
        },adviceBlock,size:16,  // ↳ Gesperrt nennt die Schaltfläche am Zeiger und über F8 den Grund, frei den Ratstext.
            advice:"Für mehrere Schritte des gespeicherten Hofprofils. Deine Auswahl kannst du jederzeit selbst sortieren.");  // ↳ Übergibt "Für mehrere Schritte des gespeicherten…
        T(opinionJob!=null?"Lokale Anfrage läuft · freie Wahl":opinionText.StartsWith("Lokale Empfehlung")?  // ↳ Ruft T auf
            "Empfehlung vorn · Reihenfolge anpassbar":opinionText!=""?ManualNotice:  // ↳ Ergänzt die Argumente von T
            "Zeile zeigt Weg · Nummer zeigt Halt",Left,609,Span,16,Green);  // ↳ Ergänzt die Argumente von T
        Button(Left,633,131,43,"Zur Runde",()=>{ForgetOpinion();careTab=0;FrameStops(p.Stops);},size:16);  // ↳ Bietet „Zur Runde“ als Aktion an
        if(readingToday>0&&ViewedStep!=null){  // ↳ Führt den Zweig aus, wenn readingToday>0&&ViewedStep!=null
            Button(Left+140,633,207,43,"An die erste Stelle",()=>MoveIdea(readingToday,0,true),true,size:16,control:"Als Erstes wählen");  // ↳ Bietet „An die erste Stelle“ als Aktion an
            return;  // ↳ Beendet den Aufruf
        }  // ↳ Ende von Bedingung readingToday>0&&ViewedStep!=null
        Button(Left+140,633,207,43,"Schritt 1 starten",()=>{  // ↳ Bietet „Schritt 1 starten“ als Aktion an
            if(stepsToday.Count==0)return;  // ↳ Beendet den Aufruf, falls stepsToday.Count==0
            if(!App.Act(V.StartStep(stepsToday[0]))){  // ↳ Führt den Zweig aus, wenn !App.Act(V.StartStep(stepsToday[0]))
                RefreshMorning(care);TodayList(morning!);return;  // ↳ Ruft RefreshMorning mit care auf
            }  // ↳ Ende von Bedingung !App.Act(V.StartStep(stepsToday…
            // If interrupted, the unfinished stop stays first. Completed visits naturally drop out.
            preferred=(V,F.Day,stepsToday.Select(x=>x.Key).ToArray());  // ↳ Setzt preferred auf (V,F.Day,stepsToday.Select(x=>x.Key)…
            continuing=(careArea?.ToArray(),excludedBeds.ToArray(),p.Settings);  // ↳ Setzt continuing auf (careArea?.ToArray(),excludedBeds.ToArray(…
            stepsToday.Clear();  // ↳ Leert stepsToday
            App.Open("jobs");View.Track(V.Player);  // ↳ Ruft App.Open mit "jobs" auf
        },blocked:stepsToday.Count>0?null:NoStepToday,primary:true,size:16,control:"Heute starten");  // ↳ Ohne ausführbaren Schritt bleibt der Start gesperrt und nennt den Grund der leeren Liste.
    }  // ↳ Ende von TodayPanel
}  // ↳ Ende von Hud
