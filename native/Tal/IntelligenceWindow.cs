using Bloom;
using Godot;
using System.Text.Json;
using System.Diagnostics;
namespace Tal;

public partial class Hud
{
    bool mindOpen,forgetPrompt;
    int mindTab,relative=2,historyPage;
    string moduleId="market",mindQuery="",deviceStatus="";
    BloomTicket? inspection,mindCare,deskPreview;
    // How a module with a decision of its own appears under "Bereiche".
    sealed record ModuleFace(Assistance[] Modes,bool Rights,bool Budget,string Go="",string Action="",int Tab=-1);
    static readonly Assistance[] Linked=[Assistance.Off,Assistance.Classic],Informed=[..Linked,Assistance.Analysis],
        Choosing=[..Informed,Assistance.Decision],Complete=[..Choosing,Assistance.Autonomous],EveryDay=[..Linked,Assistance.Autonomous];
    static ModuleFace Face(string id)=>id switch{
        "market"=>new(Complete,true,true,"Zum Handel"),
        "dynamics"=>new(Complete,true,true,"Zur Tagesplanung","dynamics.outing",3),
        "botany"=>new(Choosing,true,true,"Zur Tagesplanung","botany.route",3),
        "logistics"=>new(Choosing,true,true,"Zur Tagesplanung",DispatchPlanner.Key,3),
        "climate"=>new(Choosing,true,true,"Zur Tagesplanung",SiteOutlook.Key,3),
        "advisor"=>new(Choosing,false,true,"Zur Tagesplanung",SituationAdvice.Key,3),
        "relations"=>new(Choosing,false,true,"Zu den Gesprächen",Tab:2),
        "economy" or "world"=>new(EveryDay,true,true,"Zum Talgeschehen",Tab:4),
        "memory"=>new(Informed,false,false,"Zum Gedächtnis",Tab:4),
        "households"=>new(Linked,false,false),
        _=>new(Informed,false,false)};
    ModelEndpoint? device;
    ModelEndpoint draftDevice=new();
    string DevicePath=>App.Testing?Path.Combine(App.QaDir,"KI.json"):ProjectSettings.GlobalizePath("user://KI.json");
    ModelEndpoint Device=>device??=ReadDevice();
    ModelEndpoint ReadDevice(){
        if(OperatingSystem.IsBrowser())return new();
        try{
            var f=new FileInfo(DevicePath);
            if(f.Exists&&f.Length<=2048&&JsonSerializer.Deserialize<ModelEndpoint>(File.ReadAllText(f.FullName)) is {} ep&&ep.Valid())return ep;
        }catch(Exception e) when(e is IOException or UnauthorizedAccessException or JsonException){}
        return new();
    }
    void SaveDevice(){
        if(OperatingSystem.IsBrowser()||!draftDevice.Valid())return;
        try{
            File.WriteAllText(DevicePath+".tmp",JsonSerializer.Serialize(draftDevice));
            File.Move(DevicePath+".tmp",DevicePath,true);
            device=draftDevice;deviceStatus="Auf diesem Gerät gespeichert.";
        }catch(Exception e) when(e is IOException or UnauthorizedAccessException){
            deviceStatus="Speichern fehlgeschlagen. Prüfe den Schreibzugriff.";
        }
    }
    double lastTime,lastCpu,loadCpu;
    MachineLoad LocalLoad(){
        if(OperatingSystem.IsBrowser())return new(1,0);
        using var self=Process.GetCurrentProcess();
        double now=Time.GetTicksMsec()*.001,cpu=self.TotalProcessorTime.TotalSeconds;
        if(lastTime>0&&now-lastTime>.1)loadCpu=Math.Clamp((cpu-lastCpu)/(now-lastTime)/System.Environment.ProcessorCount,0,1);
        if(now-lastTime>.1){lastTime=now;lastCpu=cpu;}
        long vram=(long)(RenderingServer.GetRenderingInfo(RenderingServer.RenderingInfo.VideoMemUsed)/1048576);
        return MachineLoad.Local(loadCpu,vram>0?vram:null);
    }
    // What the load guard measures right now. The window reads it once a second.
    double gateAt=-1;
    MachineLoad gateLoad;
    string GateNote(bool fresh=false){
        double now=Time.GetTicksMsec()*.001;
        if(fresh||gateAt<0||now-gateAt>=1){gateAt=now;gateLoad=probeLoad??LocalLoad();}
        string limit=gateLoad.Limit(Device);
        if(limit!="")return "Jetzt gesperrt   ·   "+limit;
        string spare=gateLoad.SpareMb>=10240?$"{gateLoad.SpareMb/1024} GiB":$"{gateLoad.SpareMb} MiB";
        return $"Jetzt möglich   ·   {spare} Arbeitsspeicher frei   ·   Spiel nutzt {gateLoad.Cpu*100:0} % des Prozessors";
    }
    void OpenMind(){
        mindOpen=true;mindTab=0;forgetPrompt=false;mindQuery="";deviceStatus="";
        draftDevice=Device;SelectModule("market");
    }
    void SelectModule(string id){
        moduleId=id;mindCare=inspection=deskPreview=null;
        if(!V.Policy(id).CanRead)return;
        foreach(var spec in ActionDirectory.Standard.In(id)){
            if(spec.Right==Authority.Read)inspection=V.Brain.Prepare(new(spec.Id,0));
            if(spec.Id=="botany.nurse"&&V.UrgentPlant() is {} plant)mindCare=V.Brain.Prepare(new(spec.Id,0,plant.Id));
        }
        if(Face(id) is {Action:{Length:>0} action}&&id is not ("botany" or "dynamics"))deskPreview=V.Brain.Prepare(new(action,0));
    }
    // What a module without a comparison of its own reports about the running day.
    string? LiveNote(string id,ModulePolicy p)=>id switch{
        "economy"=>V.DemandToday is {} d?$"Heute gefragt · {Product(d.Item)}. {d.Cause}. Haushalte bieten am Hofstand dafür mehr.":
            p.Mode==Assistance.Autonomous?"Heute gibt es keine besondere Nachfrage. Morgen entscheidet das Dorf neu.":
            "Im Modus Täglich automatisch wählt das Dorf jeden Morgen eine gefragte Ware aus Saison, Wetter und Vortagespreisen.",
        "world"=>V.Neighbours.Count==0||p.Mode!=Assistance.Autonomous?"Im Modus Täglich automatisch wählen drei Nachbarbetriebe ihre Kulturen selbst und liefern an den Regionalmarkt.":
            string.Join("   ·   ",V.Neighbours.Select(f=>Valley.EstateName(f.Id)+" "+(f.Plan is {} plan?$"{Product(plan.Crop)} bis Tag {plan.Due}":"ruht"))),
        "relations"=>"Frühere Übergaben, Absagen und Abbrüche beeinflussen weitere Gebote. Nach Ärger kannst du unter Gespräche um eine Aussprache bitten.",
        _=>deskPreview is {} t?t.Available?t.State.Condition:t.State.Block+" "+t.State.Next:null};
    void IntelligenceWindow(){
        Modal(113,50,1374,800,$"{S.Village}    /    Spielmenü    /    Tag {F.Day}","Bloom Intelligence");
        LinkButton(1179,85,195,44,"Zum Spielmenü",()=>BackFromMind());
        string[] tabs=["Bereiche","Lokales Modell","Gespräche","Tagesplanung","Talgeschehen"];
        for(int i=0;i<tabs.Length;i++){
            int tab=i;
            TabButton(151+i*180,174,170,46,tabs[i],()=>OpenMindTab(tab),mindTab==tab);
        }
        T(Device.Enabled?"Lokal   ·   "+Device.Name:"Klassisch   ·   lokales Modell aus",1060,195,382,17,Green,false,true,true);
        if(mindTab==1)DeviceWindow();
        else if(mindTab==2)MemoryWindow();
        else if(mindTab==3)DayWindow();
        else if(mindTab==4)PulseWindow();
        else ModuleWindow();
    }
    void OpenMindTab(int tab){
        ClearPlanner();ForgetAmends();mindTab=tab;forgetPrompt=false;forgetHabit="";
    }
    void ModuleWindow(){
        var modules=BloomDirectory.List.Where(m=>string.Join(" ",m.Id,m.Name,m.Purpose,m.Inputs,m.Decision).Contains(mindQuery,StringComparison.OrdinalIgnoreCase)).ToArray();
        Box(150,249,466,562,Pine,17);
        T("Zuständigkeiten",175,285,401,23,Milk,false,true);
        SearchField("mind.query",175,320,415,mindQuery,q=>{mindQuery=q;}, "Suchen, z. B. Wasser oder Personal");
        if(modules.Length==0){T("Kein Treffer. Suche kürzen.",175,417,410,18,Sub);return;}
        int index=Array.FindIndex(modules,m=>m.Id==moduleId);
        if(index<0){SelectModule(modules[0].Id);index=0;}
        Choice("mind.module",175,383,415,modules.Select(m=>m.Name).ToArray(),index,i=>SelectModule(modules[i].Id),"Bereich auswählen. Vorbereitete Bereiche sind gekennzeichnet.");
        var m=modules[index];
        T($"System {m.System:00}   ·   {modules.Length} Treffer",175,462,405,16,Sub);
        Hint(m.Purpose+".",175,507,404,Milk,20,26);
        Hint("Grundlage · "+m.Inputs+".",175,592,396,Sub,17,24);
        Hint("Grenze · "+m.Boundary+".",175,685,396,Sub,17,24);
        var p=V.Policy(moduleId);
        var face=Face(m.Id);
        bool market=m.Id=="market",linked=m.Id=="households",daily=face.Modes==EveryDay;
        bool active=linked||ActionDirectory.Standard.In(m.Id).Count>0;
        string badge=!active?"Vorbereitet":linked?"Mit dem Hofstand verknüpft":daily?"Entscheidet täglich selbst":face.Budget?"Aktion verfügbar":"Auskunft";
        T(m.Name,662,278,487,29,Ink,false,true);
        T(badge,1154,278,282,17,Green,false,true,true);
        if(!active){
            Hint($"Vorgesehen · {m.Decision}. Hier gibt es bislang keinen eigenen KI-Zugriff. Die normale Spielfunktion bleibt davon unberührt.",662,355,739,Ink,20,29);
            return;
        }
        void Set(ModulePolicy policy){
            if(V.ConfigureMind(m.Id,policy).Ok){App.RememberGarden();SelectModule(m.Id);}
        }
        string[] modes=face.Modes.Select(x=>x switch{Assistance.Off=>"Aus",Assistance.Classic=>"Klassisch",Assistance.Analysis=>"Analyse",
            Assistance.Decision=>"Entscheidung",_=>market?"Autonom mit Preisgrenze":"Täglich automatisch"}).ToArray();
        T("Modus",662,337,205,17,Fade);
        // A stored mode that this module does not offer shows as the nearest lower one.
        Choice("mind.mode",882,318,548,modes,Math.Max(0,Array.FindLastIndex(face.Modes,x=>x<=p.Mode)),
            i=>Set(p with{Mode=face.Modes[i]}),"Aus betrifft nur diese Unterstützung. Verbindliche Spielregeln gelten immer.");
        if(linked||!p.CanRead){
            Hint(!p.CanRead?"Diesen Bereich einschalten, um seine Unterstützung zu nutzen.":"Einzelne Haushalte handeln am eigenen Hofstand über freie Ware.",662,401,723,Ink,20,29);
            return;
        }
        if(face.Rights){
            T("Freigabe",662,397,188,17,Fade);
            Choice("mind.right",882,378,548,["Nur lesen","Vorschläge","Auftrag nach Zustimmung"],(int)p.Permission,
                i=>Set(p with{Permission=(Authority)i}),daily?"Ohne Auftragsfreigabe ruht die tägliche Entscheidung.":"Eine Lieferung setzt Freigaben im Markt und in der Logistik voraus.");
        }
        int[] times=[5,15,60,180];
        if(!face.Budget){
            T("Mindestabstand",662,457,212,17,Fade);
            Choice("mind.interval",882,438,548,times.Select(x=>x+" Spielminuten").ToArray(),Array.IndexOf(times,p.Interval),
                i=>Set(p with{Interval=times[i]}),"Mindestabstand für automatische Berichte ab Analyse bei passenden Ereignissen.");
        }else{
            T("Modellbudget",662,457,212,17,Fade);
            Choice("mind.tier",882,438,548,["Klein · 320","Ausgewogen · 512","Detailliert · 768"],(int)p.Tier,i=>Set(p with{Tier=(ModelTier)i}),"Obergrenze des Kontextbudgets, bei Last reduziert.");
        }
        if(market)RangeField("mind.strength","Intensität",662,497,768,p.Strength,1,3,i=>Set(p with{Strength=i}),hint:"Stärkere Reaktion auf Vorgeschichte und Verhandlungsrunden.");
        Box(659,560,776,159,new("e4eee7"),15);
        string live=LiveNote(m.Id,p)??inspection?.State.Condition??"Handel → Kundengebote → Verhandeln. Dort wählst du einen Haushalt und kannst zwei Gegenangebote machen.";
        Hint(live,681,595,726,Ink,19,26);
        string tip=market?p.Mode switch{
            Assistance.Classic=>"Preis und Gespräch folgen den klassischen Regeln.",
            Assistance.Analysis=>"Das Modell darf beraten. Über diesen Dialog ist keine Zusage möglich.",
            Assistance.Autonomous=>"Der Mindestpreis gilt nur für eine einzelne Freigabe.",
            _=>"Das Modell darf ein geprüftes Gebot wählen. Du bestätigst die Lieferung."}:
            daily?(p.Mode==Assistance.Autonomous?"Der Kern entscheidet am Morgen. Ein freigegebenes lokales Modell darf einmal am Tag ändern.":
                "Klassisch zeigt nur, was zur Wahl stünde. Nichts davon wirkt auf das Spiel."):
            m.Id=="relations"?(p.Mode>=Assistance.Decision?"Bei einer Aussprache darf ein freigegebenes lokales Modell für den Haushalt antworten.":"Bei einer Aussprache antwortet der Haushalt nach festen Regeln."):
            V.Brain.Notice(m.Id) is {} n?"Letzter Bericht · "+n:m.Decision+".";
        Hint(tip,681,664,720,Green,16,22);
        // Liegt ein Pflegevorschlag zur Bestätigung vor, ist er die Haupthandlung.
        if(market)Button(662,749,366,46,"Zum Handel",()=>App.Open("shop"),mindCare==null);
        else if(face.Go!="")Button(662,749,366,46,face.Go,()=>{
            OpenMindTab(face.Tab);
            if(face.Action!="")PlanDecision(face.Action);
        },mindCare==null);
        if(mindCare is {} ticket)ConfirmButton(662,493,366,46,"Beet "+ticket.Ask.Site+" pflegen",()=>{
            if(App.Act(V.Brain.Commit(ticket,ticket.Selected))){App.Open("");View.Track(V.Player);}
        },blocked:!p.CanOrder?"Nur Auskunft. Modus und Rechte prüfen.":ticket.Available?null:ticket.State.Block,
          advice:ticket.State.Condition+" "+ticket.Spec.Cost,primary:true);
        Button(1050,749,382,46,"Bereich zurücksetzen",()=>Set(new()));
    }
}
