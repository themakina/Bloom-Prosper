using Godot;
using Bloom;
namespace Tal;

// Direct work on the things in the world. Every row comes from Valley.ActionsAt,
// so the menu, the markers and the booking share a single rule and forecast.
public partial class Main
{
    internal Vector2 Popup;
    internal int Who=-1;
    internal void Context(Site b,Vector2 at){
        Open("context");Selected=b.Id;Who=-1;Popup=at;
    }
    internal void Meet(Agent a,Vector2 at){
        Open("context");Selected=0;Who=a.Id;Popup=at;
    }
    internal Agent? Met=>Panel=="context"&&Who>=0?WorldView.Someone(V,Who):null;
    // Runs one handgriff. Messages and the bulletin name the object even without an open menu.
    // A step behind other work also names its place in the work plan, the number on its badge.
    internal bool DoAt(Site b,string key){
        int before=Selected;
        Selected=b.Id;
        var queued=V.Player.Jobs.ToArray();
        var result=V.Perform(b.Id,key,Crop,Density);
        if(result.Ok&&PlanStep(b.Id,queued) is int step and >1)result=result with{Message=result.Message+$"   ·   Schritt {step} im Arbeitsplan"};
        bool ok=Act(result);
        Selected=before;
        if(ok&&Panel=="context")Open("");
        return ok;
    }
    int? PlanStep(int site,TaskOrder[] queued){
        var jobs=V.Player.Jobs;
        for(int i=jobs.Count-1;i>=0;i--){
            if(jobs[i].Id!=site)continue;
            bool known=false;
            foreach(var old in queued)known|=ReferenceEquals(old,jobs[i]);
            if(!known)return i+1;
        }
        return null;
    }
    // The body opens the person card. Feet and ground keep their usual meaning.
    bool Greet(Vector2 at,Cell cell){
        if(Tool!="look"||Panel is not ("" or "info" or "context")||V.Hall.Contains(cell))return false;
        if(World.PickPerson(V,at) is not {} who)return false;
        Meet(who,at);return true;
    }
}

public partial class Hud
{
    readonly Dictionary<int,((Valley world,int revision,int minute,Cell at,Cell? next,int jobs,decimal can,decimal well,string seed,int density,int stock) stamp,IReadOnlyList<WorldAction> rows)> handCache=[];
    // Probing every planning command costs a few milliseconds. One list per object and game minute is enough.
    IReadOnlyList<WorldAction> Handgriffe(Site b){
        var p=V.Player;
        var stamp=(V,V.Revision,(int)F.Minutes,p.At,p.Next,p.Jobs.Count,S.Water.Can,S.Water.Well,App.Crop,App.Density,V.Stock);
        if(handCache.TryGetValue(b.Id,out var held)&&held.stamp==stamp)return held.rows;
        if(handCache.Count>16)handCache.Clear();
        var rows=V.ActionsAt(b.Id,App.Crop,App.Density);
        handCache[b.Id]=(stamp,rows);
        return rows;
    }
    static string Lasting(double minutes){
        int n=(int)Math.Round(minutes);
        return n<1?"sofort":n<90?$"≈ {n} min":$"≈ {n/60} h {n%60:00} min";
    }
    internal static string HandTip(WorldAction a)=>!a.Ready?a.Reason:
        a.Effect+(a.Needs==""?"":"   ·   braucht "+a.Needs)+"   ·   "+Lasting(a.Minutes)+(a.Metres>=1?$" mit {a.Metres:0} m Weg":"");
    // A button of the object inspector that runs a handgriff of the catalogue. Label, availability, reason and
    // forecast come from the same entry as the menu row, so inspector and menu cannot drift apart.
    // Without an explicit emphasis the button takes the highlighted step of the menu. The result tells
    // the card whether this button is its main action.
    // A card may name the step in its own words and explain it. Availability, reason and forecast stay those of the catalogue.
    readonly Dictionary<(int site,string key),(WorldAction act,string? advice,string tip,ActionBrief brief,Action run)> deeds=[];
    bool Deed(Site b,string key,float x,float y,float w,float h,bool? primary=false,int size=18,string? control=null,
        string? label=null,string? advice=null){
        WorldAction? act=null;
        foreach(var row in Handgriffe(b))if(row.Key==key){act=row;break;}
        if(act==null)return false;
        if(!deeds.TryGetValue((b.Id,key),out var held)||!ReferenceEquals(held.act,act)||held.advice!=advice){
            if(deeds.Count>32)deeds.Clear();
            int site=b.Id;
            string tip=HandTip(act);
            held=(act,advice,act.Ready&&advice!=null?advice+"   ·   "+tip:tip,DeedBrief(act),()=>{if(V.By(site) is {} at)App.DoAt(at,key);});
            deeds[(b.Id,key)]=held;
        }
        string id=control??act.Label;
        bool lead=primary??act.Primary;
        Button(x,y,w,h,label??act.Label,held.run,lead,act.Ready,false,size,id,held.tip);
        Brief(id,held.brief);
        return lead;
    }
    static ActionBrief DeedBrief(WorldAction a)=>a.Ready
        ?new(Cost:(a.Money>0?Euro.Show(a.Money)+"   ·   ":"")+Lasting(a.Minutes)+(a.Metres>=1?$" mit {a.Metres:0} m Weg":""),
            Effect:a.Effect==""?null:a.Effect,Needs:a.Needs==""?null:a.Needs)
        :new(Block:a.Reason);
    int Wrapped(string text,float width,int size,int max){
        int lines=1;string line="";
        foreach(var word in text.Split(' ',StringSplitOptions.RemoveEmptyEntries)){
            string next=line==""?word:line+" "+word;
            if(line!=""&&Body.GetStringSize(next,fontSize:size).X>width){
                if(lines==max)return max;
                lines++;line=word;
            }else line=next;
        }
        return lines;
    }
    // Opens beside the pointer between status bar and tools, flips at the right edge and shrinks on small windows.
    void BeginPopup(float w,float h){
        float z=HudZoom,top=105*z,bottom=ScreenSize.Y-138*z;
        // The hint line above the tools stays readable as long as the menu fits above it.
        if(h*z<=bottom-58*z-top)bottom-=58*z;
        if(h*z>bottom-top)z=(bottom-top)/h;
        float x=App.Popup.X+6;
        if(x+w*z>ScreenSize.X-24)x=App.Popup.X-6-w*z;
        x=Math.Clamp(x,24,Math.Max(24,ScreenSize.X-w*z-24));
        float y=Math.Clamp(App.Popup.Y-24*z,top,Math.Max(top,bottom-h*z));
        // A click on the menu never reaches a marker or a button beneath it.
        var card=new Rect2(Mathf.Round(x),Mathf.Round(y),w*z,h*z);
        for(int i=hits.Count-1;i>=0;i--){
            if(Outside(hits[i].rect,card) is {} open)hits[i]=(open,hits[i].handler,hits[i].label);
            else hits.RemoveAt(i);
        }
        for(int i=hints.Count-1;i>=0;i--){
            if(Outside(hints[i].bounds,card) is {} open)hints[i]=(open,hints[i].label,hints[i].allowed,hints[i].tip);
            else hints.RemoveAt(i);
        }
        menuFirst=hints.Count;
        BeginBlock(card.Position,z);
    }
    // The largest part of an area that a card leaves free. Slivers do not count.
    static Rect2? Outside(Rect2 r,Rect2 card){
        if(!card.Intersects(r))return r;
        Rect2? best=null;
        void Keep(float left,float top,float right,float bottom){
            if(right-left<12||bottom-top<12)return;
            var part=new Rect2(left,top,right-left,bottom-top);
            if(best is not {} held||part.Area>held.Area)best=part;
        }
        Keep(r.Position.X,r.Position.Y,card.Position.X,r.End.Y);
        Keep(card.End.X,r.Position.Y,r.End.X,r.End.Y);
        Keep(r.Position.X,r.Position.Y,r.End.X,card.Position.Y);
        Keep(r.Position.X,card.End.Y,r.End.X,r.End.Y);
        return best;
    }
    // Markers are drawn first, so every later card lies above them. The cards of the previous
    // frame tell where. A marker keeps only the hit area that stays visible.
    readonly List<Rect2> covers=[];
    readonly HashSet<string> hidden=[];
    int markCards=-1;
    bool coverHook;
    // Runs before every redraw, while the cards of the last frame are still known.
    void KeepCovers(){
        covers.Clear();
        for(int i=Math.Clamp(markCards,0,dead.Count);i<dead.Count;i++)covers.Add(dead[i]);
        markCards=-1;
    }
    // Call directly after a marker has added its hit area and hint.
    void Uncover(Rect2 r){
        if(markCards<0)hidden.Clear();
        markCards=dead.Count;
        Rect2? open=r;
        foreach(var card in covers){
            if(open is not {} rest)break;
            open=Outside(rest,card);
        }
        if(open==r)return;
        hidden.Add(hits[^1].label);
        if(open is {} seen){
            hits[^1]=(seen,hits[^1].handler,hits[^1].label);
            hints[^1]=(seen,hints[^1].label,hints[^1].allowed,hints[^1].tip);
        }else{hits.RemoveAt(hits.Count-1);hints.RemoveAt(hints.Count-1);}
    }
    // The frame and its controls stay known, so a check can tell the menu from the HUD around it.
    Rect2 worldMenu;
    int menuFirst,menuEnd,menuCard;
    void EndPopup(){
        EndBlock();
        menuCard=dead.Count-1;worldMenu=dead[menuCard];menuEnd=hints.Count;
    }
    const int MenuWidth=348;
    // Windows that belong to one object and came with the drought chain and the seed bank.
    internal const string WellLink="Wasserlieferung",CrossLink="Kreuzung planen";
    // The seed parent of a cross: the rule of the core, the same day the details offer it.
    internal bool CrossOpen(Site b)=>b is {Grows:true,Owner:0}&&F.Find(b.Id) is {Crop.Length:>0} bed&&V.CanMother(bed).Ok;
    void ContextMenu(){
        if(App.Who>=0){
            // An employee leaves the farm at the end of the shift, and the card goes with the figure.
            if(App.Met is {} someone)PersonCard(someone);else App.Open("");
            return;
        }
        if(App.Target is not {} b)return;
        var rows=Handgriffe(b);
        string state=ObjectState(b);
        bool foreign=b.Owner!=0&&b.Kind is not ("market" or "stand" or "pond" or "lake");
        bool cross=CrossOpen(b);
        string? link=b.Kind switch{
            "market"=>"Markt besuchen","stand"=>"Verkauf vorbereiten","pond" or "lake"=>"Fischerei öffnen",
            _ when b.Owner!=0=>null,
            "pump"=>"Bewässerung planen","coop"=>"Hühner versorgen","kitchen"=>"Einkochen","hut" or "shed"=>"Vorräte ansehen",
            "well"=>WellLink,
            _ when b.Grows=>F.Find(b.Id) is {Crop:""}?"Saatgut auswählen":cross?CrossLink:null,
            _=>V.Player.Jobs.Count>0?"Arbeitsplan öffnen":null
        };
        const float w=MenuWidth;
        int lines=Wrapped(state,w-32,15,3);
        float h=76+lines*18+8+24+rows.Sum(a=>(a.Ready?44:40)+4)+4+(foreign?24:0)+44+(link!=null?44:0)+38+12;
        BeginPopup(w,h);
        Card(0,0,w,h,Milk);
        T(b.Pavers?"Pflasterweg":b.Spec.Name,16,27,w-76,22,Ink,false,true);
        Button(w-52,10,40,36,"×",()=>App.Open(""));
        T($"{V.Owner(b.Owner)}   ·   {b.Width} × {b.Depth} m   ·   Nr. {b.Id}",16,56,w-32,15,Fade);
        Paragraph(state,16,84,w-32,Ink,3,15,18);
        float y=76+lines*18+8;
        T("HANDGRIFFE",16,y+11,150,13,Green);
        T("Dauer mit Weg",w-166,y+11,150,13,Fade,false,false,true);
        y+=24;
        if(foreign){T("Nur ansehen   ·   fremdes Eigentum",16,y+10,w-32,15,Fade);y+=24;}
        foreach(var a in rows){
            var row=a;
            float height=a.Ready?44:40;
            var r=new Rect2(12,y,w-24,height);
            // Der naheliegende Handgriff ist die Haupthandlung der Karte, die übrigen sind Kontextzeilen.
            var ink=Face(a.Primary&&a.Ready?FaceRole.Primary:FaceRole.Context,r,a.Label,()=>App.DoAt(b,row.Key),false,a.Ready,HandTip(a));
            if(a.Ready){
                T(a.Label,24,y+14,w-150,17,ink);
                T(Lasting(a.Minutes),w-126,y+14,102,15,ink,false,false,true);
                T(a.Effect+(a.Needs==""?"":"   ·   "+a.Needs),24,y+32,w-48-(a.Metres>=1?74:0),14,a.Primary?ink:Sub);
                if(a.Metres>=1)T($"{a.Metres:0} m Weg",w-126,y+32,102,13,a.Primary?ink:Sub,false,false,true);
            }else{
                Sign("lock",29,y+13,15,ink);
                T(a.Label,44,y+13,w-68,16,ink);
                T(a.Reason,44,y+29,w-68,14,Sub);
            }
            y+=height+4;
        }
        y+=4;
        float half=(w-30)/2;
        Button(12,y,half,38,"Details öffnen",()=>App.Inspect(b.Id,false),size:16,
            advice:"Alle Werte, Einstellungen und Umbauten dieses Objekts im Seitenfenster.");
        Button(18+half,y,half,38,"Hierher zoomen",()=>App.Inspect(b.Id,true),size:16,
            advice:"Kamera auf das Objekt richten und die Details öffnen.");
        y+=44;
        if(link!=null){
            if(b.Kind=="market"){
                Button(12,y,half,38,link,()=>EnterHall(),!rows.Any(a=>a.Primary&&a.Ready),size:16,
                    advice:"Zum Eingang gehen, einen Wagen nehmen und die Regale selbst besuchen.");
                Button(18+half,y,half,38,"Bestellen & abholen",()=>OpenStore(),size:15,control:"Fachmarkt und Abholung",
                    advice:"Öffne Sortiment, Einkaufsliste und die Ausgabe bezahlter Ware.");
            }else Button(12,y,w-24,38,link+"   ›",b.Kind switch{
                "stand"=>()=>{App.Open("shop");App.OfferId=b.Id;},
                "pond" or "lake"=>()=>App.Open("fishery"),
                "pump"=>()=>App.Open("station"),"coop"=>()=>App.Open("flock"),"kitchen"=>()=>App.Open("preserves"),
                "hut" or "shed"=>()=>App.Open("supply"),
                "well"=>OpenWellSupply,
                _ when cross=>()=>OpenSeedBank(bed:b.Id),
                _ when b.Grows=>()=>App.SwitchTool("sow"),
                _=>()=>App.Open("jobs")
            },size:16,control:link,advice:link switch{
                WellLink=>"Prüfe den Morgenvorrat, die Trockenperiode und die heute lieferbare Wassermenge.",
                CrossLink=>"Öffnet die Saatgutbank mit diesem Beet als Mutter. Dort wählst du den Pollenspender.",
                _=>null
            });
            y+=44;
        }
        Button(12,y,w-24,38,"Objekthilfe   ·   Folgen   F1",()=>Explain("",6),size:16,control:"Objekthilfe");
        EndPopup();
    }

    void PersonCard(Agent a){
        if(V.Crew.FirstOrDefault(w=>w.Body==a) is {} hand){CrewCard(hand);return;}
        bool mine=a==V.Player,staff=a==V.Helper;
        var job=a.Jobs.FirstOrDefault();
        string role=mine?"Hofleitung":staff?"Aushilfe":"Im Dorf   ·   "+Valley.Occupation(a.Id);
        string doing=!mine&&!staff?V.Companion(a) is {} neighbour?"Im Gespräch mit "+neighbour.Name:V.Whereabouts(a):
            job==null?"Bereit für einen Auftrag":
            Valley.Label(job.Tool)+"   ·   "+(a.Next!=null?"auf dem Weg":a.Work>0?"in Arbeit":"vorbereitet")+(a.Jobs.Count>1?$"   ·   danach {a.Jobs.Count-1} weitere":"");
        // Waiting at a busy till reads like the status line of the farm.
        if(mine&&V.TillPlace(0)>0)doing=$"Kassenschlange   ·   Platz {V.TillPlace(0)+1}";
        string detail=mine?$"Hunger {S.Body.Hunger:0} %   ·   Durst {S.Body.Thirst:0} %   ·   Müdigkeit {S.Body.Fatigue:0} %":
            staff?(V.Shift?"Heute im Dienst":"Heute nicht gebucht"):$"Einkaufsetat   ·   {Euro.Show(a.Wallet)}   ·   {a.Visits} Einkäufe";
        const float w=MenuWidth;
        bool stoppable=(mine||staff)&&job!=null&&(a.Jobs.Count>1||job.Tool is not ("deliver" or "return"));
        float h=132+44+44+((mine||staff)&&job!=null?44:0)+8;
        BeginPopup(w,h);
        Card(0,0,w,h,Milk);
        Sign("people",30,30,30,Mint);
        T(mine?S.Name:a.Name,54,27,w-114,22,Ink,false,true);
        Button(w-52,10,40,36,"×",()=>App.Open(""));
        T(role,16,62,w-32,15,Fade);
        T(doing,16,90,w-32,17,Ink);
        T(detail,16,114,w-32,14,mine&&S.Body.WorkRate<1?Rust:Fade);
        float y=132,half=(w-30)/2;
        bool tracked=View.Tracking(a)&&View.Follow;
        Button(12,y,half,38,tracked?"Kamera lösen":"Folgen",()=>{
            if(tracked){View.Follow=false;App.Open("");}else{App.Open("");View.Track(a);}
        },!tracked,size:16,control:"Person folgen",advice:"Die Kamera begleitet die Person. F löst die Verfolgung.");
        Button(18+half,y,half,38,"Nahansicht",()=>{App.Open("");View.CloseUp(a);},size:16,control:"Person nah",
            advice:"Aus der Nähe zusehen. Zurück über die Kamerataste.");
        y+=44;
        if(mine){
            Button(12,y,half,38,"Ausruhen",()=>App.Open("day"),size:16,control:"Person ausruhen",
                advice:"Schlafen, essen und trinken planen. Hunger, Durst und Müdigkeit senken dein Arbeitstempo.");
            Button(18+half,y,half,38,"Arbeitsplan",()=>App.Open("jobs"),size:16,control:"Person Arbeitsplan",
                advice:"Alle geplanten Aufträge in ihrer Reihenfolge.");
        }else if(staff){
            Button(12,y,half,38,"Arbeitsplan",()=>App.Open("jobs"),size:16,control:"Person Arbeitsplan",
                advice:"Alle geplanten Aufträge in ihrer Reihenfolge.");
            Button(18+half,y,half,38,"Hilfe und Lohn",()=>App.Open("farm"),size:16,control:"Person Betrieb",
                advice:"Schichten buchen und Lohnkosten prüfen.");
        }else{
            var lot=S.Sites.First(x=>x.Owner==a.Id);
            Button(12,y,half,38,"Wohnhaus",()=>App.Inspect(lot.Id,true),size:16,control:"Person Wohnhaus",
                advice:"Haus, Einkaufsetat und bisherige Einkäufe ansehen.");
            Button(18+half,y,half,38,"Dorfhandel",()=>App.Open("village"),size:16,control:"Person Dorfhandel",
                advice:"Anfragen aus dem Dorf und Preisverlauf prüfen.");
        }
        y+=44;
        if((mine||staff)&&job!=null)
            CancelButton(12,y,w-24,38,"Arbeit abbrechen",()=>{V.Cancel(staff);App.Open("");},
                blocked:stoppable?null:"Hier gibt es keine abbrechbare Arbeit mehr. Prüfe laufende Rückwege.",size:16,control:"Person Stopp");
        EndPopup();
    }

    // An employee on duty: the order at hand, the end of the shift and how the person feels.
    // Contract, duties and wage stay in the staff window, which the card opens at this person.
    void CrewCard(Worker w){
        var a=w.Body;
        var job=a.Jobs.FirstOrDefault();
        string key=w.Key,first=FirstName(w);
        string role=$"{Valley.ContractName(w.Kind)}   ·   im Dienst bis {Valley.Clock(w.Until)} Uhr";
        string doing=job!=null?V.StaffJobTitle(job):F.Minutes>=w.Until?"Beendet die Schicht":"Wartet auf Arbeit";
        string progress=job!=null?(a.Next!=null?"auf dem Weg":a.Work>0?"in Arbeit":"vorbereitet")+(a.Jobs.Count>1?$"   ·   danach {a.Jobs.Count-1} weitere":""):
            w.Auto?"Übernimmt offene Hofarbeiten selbst":"Selbstständige Arbeit ist ausgeschaltet";
        int held=a.Jobs.Count(j=>Valley.StaffTools.Contains(j.Tool));
        // Own orders that the staff could take over, counted like the hand-over: an order already begun stays.
        int offer=V.Player.Jobs.Skip(V.Player.Work>0?1:0).Count(j=>Valley.StaffTools.Contains(j.Tool));
        const float width=MenuWidth;
        float h=156+44+44+(offer>0?44:0)+(job!=null?44:0)+8;
        BeginPopup(width,h);
        Card(0,0,width,h,Milk);
        Sign("people",30,30,30,Mint);
        T(w.Name,54,27,width-114,22,Ink,false,true);
        Button(width-52,10,40,36,"×",()=>App.Open(""));
        T(role,16,62,width-32,15,Fade);
        T(doing,16,90,width-32,17,Ink);
        T(progress,16,114,width-32,14,Fade);
        T($"Motivation {w.Mood} %   ·   Zufriedenheit {w.Content} %",16,138,width-32,14,w.Mood<30||w.Content<30?Rust:Fade);
        float y=156,half=(width-30)/2;
        bool tracked=View.Tracking(a)&&View.Follow;
        Button(12,y,half,38,tracked?"Kamera lösen":"Folgen",()=>{
            if(tracked){View.Follow=false;App.Open("");}else{App.Open("");View.Track(a);}
        },!tracked,size:16,control:"Person folgen",advice:$"Die Kamera begleitet {first} bis zum Schichtende. F löst die Verfolgung.");
        Button(18+half,y,half,38,"Nahansicht",()=>{App.Open("");View.CloseUp(a);},size:16,control:"Person nah",
            advice:"Aus der Nähe zusehen. Zurück über die Kamerataste.");
        y+=44;
        Button(12,y,half,38,"Personal",()=>OpenStaff(0,key),size:16,control:"Person Personal",
            advice:$"Vertrag, Schichten, Fähigkeiten und Lohn von {first}.");
        Button(18+half,y,half,38,"Aufgaben",()=>OpenStaff(1,key),size:16,control:"Person Aufgaben",
            advice:"Offene Hofarbeiten, wer sie übernehmen kann und was sie kosten.");
        y+=44;
        if(offer>0){
            Button(12,y,width-24,38,offer==1?"Meinen Auftrag übergeben":$"Meine {offer} Aufträge übergeben",()=>App.Act(V.HandOver(key),true),
                blocked:F.Minutes>=w.Until?$"Die Schicht von {first} endet gerade.":null,size:16,control:"Person übergeben",
                advice:$"Passende Aufträge aus deinem Arbeitsplan wechseln unverändert zu {first}. Die Gießkanne wechselt nur für alle Gießaufträge zusammen.");
            y+=44;
        }
        if(job!=null)
            CancelButton(12,y,width-24,38,held>0?$"{held} {(held==1?"Auftrag":"Aufträge")} stoppen":"Aufträge stoppen",()=>{App.Act(V.StopStaff(key),true);App.Open("");},
                blocked:held>0?null:$"Keine offenen Aufträge. {first} lagert nur noch die Ernte ein.",size:16,control:"Person Stopp",
                advice:$"Gibt Gießkanne und Schubkarre sofort frei. Ernte in der Kiste wird noch eingelagert. Danach wartet {first} auf deine Zuteilung.");
        EndPopup();
    }

    // Planned work at its place. Every own order that belongs to an object or a new bed gets a numbered
    // badge there, the order at hand first. Several orders at one place share a badge. Like every plate
    // it is a control only in selection mode, outside the garden centre and without another window,
    // and then it opens the work plan.
    internal const int PlanPlaces=6;
    // The list follows the queues and is rebuilt only when an order comes, goes or the map changes,
    // so a long plan costs no garbage per frame. Each queue ends with a null in the snapshot.
    (Valley? world,int revision) planKey;
    readonly List<TaskOrder?> planSeen=[];
    readonly List<(Vector3 ground,bool now,string id,string text,string tip,Action open,bool own)> planPlaces=[];
    // Badges of neighbouring places, or of two people at one bed, would cover each other. A later badge
    // moves to the right of an earlier one at the same height, so every number stays readable and clickable.
    readonly List<Rect2> planDrawn=[];
    Action? openPlan;
    // Employees on duty show their orders the same way, on their own plate and with their initial.
    // Their badge opens their tasks in the staff window.
    void PlanMarks(){
        if(View.InCloseUp||View.Distance>=MapZoom||App.Panel is "retreat" or "morning" or "route")return;
        if(V.Player.Jobs.Count==0&&!CrewPlans())return;
        if(!SamePlan())ListPlan();
        planDrawn.Clear();
        foreach(var p in planPlaces)PlanBadge(p.ground,p.now,p.id,p.text,p.tip,p.open,p.own);
    }
    bool CrewPlans(){
        if(S.Staff is not {} book)return false;
        foreach(var w in book.Crew)if(!w.Left&&w.OnDuty&&w.Body.Jobs.Count>0)return true;
        return false;
    }
    bool SamePlan(){
        if(planKey!=(V,V.Revision))return false;
        int k=0;
        if(!Unchanged(V.Player.Jobs,ref k))return false;
        if(S.Staff is {} book)
            foreach(var w in book.Crew)if(!w.Left&&w.OnDuty&&!Unchanged(w.Body.Jobs,ref k))return false;
        return k==planSeen.Count;
    }
    bool Unchanged(List<TaskOrder> jobs,ref int k){
        if(k+jobs.Count>=planSeen.Count)return false;
        for(int i=0;i<jobs.Count;i++)if(!ReferenceEquals(planSeen[k+i],jobs[i]))return false;
        k+=jobs.Count;
        return planSeen[k++]==null;
    }
    void ListPlan(){
        planKey=(V,V.Revision);
        planSeen.Clear();planPlaces.Clear();
        var keys=new List<string>();
        openPlan??=()=>App.Open("jobs");
        Place(V.Player.Jobs,"","",openPlan,"Öffnet den Arbeitsplan.");
        if(S.Staff is {} book)
            foreach(var w in book.Crew){
                if(w.Left||!w.OnDuty)continue;
                string key=w.Key,first=FirstName(w);
                Place(w.Body.Jobs,first[..1],key+" ",()=>OpenStaff(1,key),$"Öffnet die Aufgaben von {first}.",w.Name);
            }
        void Place(List<TaskOrder> jobs,string initial,string prefix,Action open,string click,string? who=null){
            planSeen.AddRange(jobs);planSeen.Add(null);
            int from=planPlaces.Count;
            bool own=who==null;
            for(int i=0;i<jobs.Count;i++){
                var j=jobs[i];
                if(!own&&!Valley.StaffTools.Contains(j.Tool))continue;
                Vector3 ground;string key;
                if(j.Id!=0&&V.By(j.Id) is {} site){ground=WorldView.Locate(site);key="site "+site.Id;}
                else if(own&&j.Tool=="hoe"){ground=new(j.Goal.X+1,0,j.Goal.Z+1);key=$"bed {j.Goal.X} {j.Goal.Z}";}
                else continue;
                string step=$"{i+1}. "+(own?Valley.Label(j.Tool):V.StaffJobTitle(j));
                int known=keys.IndexOf(prefix+key);
                if(known>=0){var p=planPlaces[known];planPlaces[known]=p with{text=p.text+"·"+(i+1),tip=p.tip+"   ·   "+step};}
                else if(planPlaces.Count-from<PlanPlaces){
                    keys.Add(prefix+key);
                    planPlaces.Add((ground,i==0,"Plan "+prefix+(i+1),initial+(i+1),(who==null?"":who+"   ·   ")+step,open,own));
                }
            }
            for(int k=from;k<planPlaces.Count;k++)planPlaces[k]=planPlaces[k] with{tip=planPlaces[k].tip+"   ·   "+click};
        }
    }
    void PlanBadge(Vector3 ground,bool now,string id,string text,string tip,Action open,bool own){
        var point=View.OnGround(ground+Vector3.Up*1.25f);
        if(View.Eye.IsPositionBehind(point))return;
        var p=View.Eye.UnprojectPosition(point);
        float width=Math.Max(30,16+text.Length*9);
        if(p.Y<100*HudZoom+30||p.Y>ScreenSize.Y-124*HudZoom-18||p.X<width/2||p.X>ScreenSize.X-width/2)return;
        var r=new Rect2(p.X-width/2,p.Y-15,width,30);
        for(int moved=0,k=0;k<planDrawn.Count&&moved<=2*PlanPlaces;k++){
            if(!planDrawn[k].Grow(2).Intersects(r))continue;
            r.Position=new(planDrawn[k].End.X+4,r.Position.Y);
            moved++;k=-1;
        }
        if(r.End.X>ScreenSize.X)return;
        planDrawn.Add(r);
        bool reach=Touch(r);
        Box(r.Position.X,r.Position.Y,width,30,own?Pine:Deep,15);
        if(reach){
            Face(FaceRole.Flat,r,id,open,tip:tip,radius:15);
            Uncover(r);
            if(Hot(r))Frame(r,Edge,15);
        }
        T(text,r.Position.X+4,p.Y,width-8,16,now?Milk:Ochre,true);
    }

    internal const float AppleMark=4.8f;
    // A world marker that starts its handgriff. Without a key it opens the menu at the object.
    // A plate is a control only in selection mode. With a tool in hand, in another panel and between
    // the racks of the garden centre every click belongs to the world behind it.
    bool Touch(Rect2 r){
        if(!coverHook){coverHook=true;Draw+=KeepCovers;}
        if(App.Tool!="look"||App.Drawing||App.Panel is not ("" or "info" or "context"))return false;
        if(HallOutline() is not {} hall||!hall.Intersects(r))return true;
        if(!Racks(r.GetCenter())&&!Racks(r.Position+new Vector2(0,r.Size.Y/2))&&!Racks(r.End-new Vector2(0,r.Size.Y/2)))return true;
        rackPlates++;
        return false;
    }
    bool Racks(Vector2 p){
        rackProbes++;
        return App.ToCell(p) is {} under&&V.Hall.Contains(under);
    }
    // A pick through the world costs about as much as thirty buttons. Only a plate over the outline
    // of the garden centre needs one, and in most views the outline is nowhere near a plate.
    int rackProbes,rackPlates;
    (Valley world,Transform3D eye,float fov,Vector2 size) hallView;
    Rect2? hallOutline;
    readonly Vector3[] hallCorners=new Vector3[8];
    Rect2? HallOutline(){
        var eye=View.Eye;
        var frame=eye.GlobalTransform;
        var key=(V,frame,eye.Fov,ScreenSize);
        if(key==hallView)return hallOutline;
        hallView=key;
        var hall=V.Hall;
        Cell a=hall.World(36,hall.LimitZ),b=hall.World(63,13);
        float x0=Math.Min(a.X,b.X)-2,x1=Math.Max(a.X,b.X)+3,z0=Math.Min(a.Z,b.Z)-2,z1=Math.Max(a.Z,b.Z)+3;
        // The box around hall and yard in camera space. The camera looks along −Z.
        var inverse=frame.AffineInverse();
        for(int i=0;i<8;i++)hallCorners[i]=inverse*View.OnGround(new Vector3((i&1)==0?x0:x1,(i&2)==0?-1:14,(i&4)==0?z0:z1));
        float front=-(eye.Near+.05f);
        bool seen=false;
        Vector2 low=new(float.MaxValue,float.MaxValue),high=new(float.MinValue,float.MinValue);
        void Add(Vector3 local){
            var point=eye.UnprojectPosition(frame*local);
            low=new(Math.Min(low.X,point.X),Math.Min(low.Y,point.Y));high=new(Math.Max(high.X,point.X),Math.Max(high.Y,point.Y));
            seen=true;
        }
        // Every edge is cut at the near plane, so a box beside or below the camera keeps a true outline.
        for(int i=0;i<8;i++)for(int bit=1;bit<8;bit<<=1){
            if((i&bit)!=0)continue;
            Vector3 from=hallCorners[i],to=hallCorners[i|bit];
            bool first=from.Z<front,second=to.Z<front;
            if(!first&&!second)continue;
            var cut=first&&second?from:from.Lerp(to,(front-from.Z)/(to.Z-from.Z));
            Add(first?from:cut);Add(second?to:cut);
        }
        return hallOutline=seen?new Rect2(low,high-low).Grow(24):null;
    }
    void HandMark(Site b,float lift,string title,string key,Color fore,int width){
        var point=View.OnGround(WorldView.Locate(b)+Vector3.Up*lift);
        if(View.Eye.IsPositionBehind(point))return;
        var p=View.Eye.UnprojectPosition(point);
        width+=18;
        if(p.Y<100*HudZoom+30||p.Y>ScreenSize.Y-124*HudZoom-18||p.X<width/2||p.X>ScreenSize.X-width/2)return;
        var r=new Rect2(p.X-width/2,p.Y-39,width,30);
        if(!Touch(r)){Mark(WorldView.Locate(b)+Vector3.Up*lift,title,Pine,fore,width-18);return;}
        string? tip=key==""?"Öffnet die Handgriffe an diesem Objekt.":null;
        if(tip==null&&Hot(r)&&Handgriffe(b).FirstOrDefault(a=>a.Key==key) is {} row)tip=row.Label+"   ·   "+HandTip(row);
        tip??=key switch{
            "pick"=>"Äpfel pflücken. Die Figur geht zum Baum und bringt die Ernte ins Lager.",
            "hen_collect"=>"Eier sammeln. Die Figur geht zum Stall und legt die Eier ins Lager.",
            "jar"=>"Fertige Gläser abholen und einlagern.",_=>"Öffnet die Handgriffe an diesem Objekt."
        };
        var ink=ActionFace(r,$"Welt {(key==""?"menu":key)} {b.Id}",()=>{if(key=="")App.Context(b,p);else App.DoAt(b,key);},tip:tip,radius:9);
        Uncover(r);
        T(title,r.Position.X+6,p.Y-24,width-30,15,ink==Milk?fore:ink,true);
        Sign("next",r.End.X-13,p.Y-24,13,ink==Milk?fore:ink);
        DrawLine(p+new Vector2(0,-10),p,Slate,2);
    }
    // Name plates open the person card.
    void PersonMark(Agent a,string title,Color background,Color fore,int width){
        var point=View.OnGround(Person.Drawn(V,a)+Vector3.Up*2.08f);
        if(View.Eye.IsPositionBehind(point))return;
        var p=View.Eye.UnprojectPosition(point);
        if(p.Y<100*HudZoom+30||p.Y>ScreenSize.Y-124*HudZoom-18||p.X<width/2||p.X>ScreenSize.X-width/2)return;
        var r=new Rect2(p.X-width/2,p.Y-39,width,30);
        bool reach=!V.Hall.Contains(a.At)&&Touch(r);
        Box(r.Position.X,r.Position.Y,width,30,background,9);
        // Erreichbare Schilder sind Bedienelemente der gemeinsamen Gestaltung: Hover, Druck und Fokus wie überall.
        if(reach){
            Face(FaceRole.Flat,r,"Person "+a.Id,()=>App.Meet(a,p),tip:"Zeigt, was "+(a==V.Player?S.Name:a.Name)+" gerade tut, und bietet Folgen, Nahansicht und Arbeitsplan.",radius:9);
            Uncover(r);
            if(Hot(r))Frame(r,Edge,9);
        }
        T(title,r.Position.X+5,p.Y-24,width-10,15,fore,true);
        DrawLine(p+new Vector2(0,-10),p,background,2);
    }
}

public partial class WorldView
{
    // Village people and Mira keep one figure each. Employees have theirs only while their shift runs.
    internal static Agent? Someone(Valley v,int id)=>id>=0&&id<v.S.People.Count?v.S.People[id]:v.Crew.FirstOrDefault(w=>w.OnDuty&&w.Body.Id==id)?.Body;
    internal Person? FigureOf(Valley v,Agent a){
        if(a.Id>=0&&a.Id<v.S.People.Count)return people[a.Id];
        return v.Crew.FirstOrDefault(w=>w.Body==a) is {} w?crew.GetValueOrDefault(w.Key):null;
    }
    // People are picked in front of the nearest wall or ground point. A minimum
    // pointer radius keeps distant figures reachable. Employees on duty count like everyone else.
    internal Agent? PickPerson(Valley v,Vector2 cursor){
        var origin=Eye.ProjectRayOrigin(cursor);
        Pick(v,cursor,out float wall);
        Agent? found=null;
        float best=float.PositiveInfinity;
        void Consider(Agent a,Person figure){
            if(!figure.Visible)return;
            var feet=figure.GlobalPosition;
            var low=feet+Vector3.Up*.45f;
            var high=feet+Vector3.Up*(figure.HeadHeight+.14f);
            if(Eye.IsPositionBehind(low)||Eye.IsPositionBehind(high))return;
            float depth=origin.DistanceTo(low.Lerp(high,.5f));
            if(depth>wall+2.2f||depth>=best)return;
            Vector2 from=Eye.UnprojectPosition(low),to=Eye.UnprojectPosition(high);
            float reach=Math.Max(9,(to-from).Length()*.19f);
            var along=to-from;
            float t=along.LengthSquared()<.01f?0:Math.Clamp((cursor-from).Dot(along)/along.LengthSquared(),0,1);
            if(cursor.DistanceTo(from+along*t)>reach)return;
            found=a;best=depth;
        }
        foreach(var a in v.S.People)Consider(a,people[a.Id]);
        foreach(var w in v.Crew)
            if(w.OnDuty&&crew.TryGetValue(w.Key,out var figure))Consider(w.Body,figure);
        return found;
    }
}
