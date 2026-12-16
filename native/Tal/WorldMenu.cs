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
    internal Agent? Met=>Panel=="context"&&Who>=0&&Who<V.S.People.Count?V.S.People[Who]:null;
    // Runs one handgriff. Messages and the bulletin name the object even without an open menu.
    internal bool DoAt(Site b,string key){
        int before=Selected;
        Selected=b.Id;
        bool ok=Act(V.Perform(b.Id,key,Crop,Density));
        Selected=before;
        if(ok&&Panel=="context")Open("");
        return ok;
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
    static string HandTip(WorldAction a)=>!a.Ready?a.Reason:
        a.Effect+(a.Needs==""?"":"   ·   braucht "+a.Needs)+"   ·   "+Lasting(a.Minutes)+(a.Metres>=1?$" mit {a.Metres:0} m Weg":"");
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
    void ContextMenu(){
        if(App.Met is {} someone){PersonCard(someone);return;}
        if(App.Target is not {} b)return;
        var rows=Handgriffe(b);
        string state=ObjectState(b);
        bool foreign=b.Owner!=0&&b.Kind is not ("market" or "stand" or "pond" or "lake");
        string? link=b.Kind switch{
            "market"=>"Markt besuchen","stand"=>"Verkauf vorbereiten","pond" or "lake"=>"Fischerei öffnen",
            _ when b.Owner!=0=>null,
            "pump"=>"Bewässerung planen","coop"=>"Hühner versorgen","kitchen"=>"Einkochen","hut" or "shed"=>"Vorräte ansehen",
            _ when b.Grows=>F.Find(b.Id) is {Crop:""}?"Saatgut auswählen":null,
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
                _ when b.Grows=>()=>App.SwitchTool("sow"),
                _=>()=>App.Open("jobs")
            },size:16,control:link);
            y+=44;
        }
        Button(12,y,w-24,38,"Objekthilfe   ·   Folgen   F1",()=>Explain("",6),size:16,control:"Objekthilfe");
        EndPopup();
    }

    void PersonCard(Agent a){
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

    internal const float AppleMark=4.8f;
    // A world marker that starts its handgriff. Without a key it opens the menu at the object.
    // A plate is a control only in selection mode. With a tool in hand, in another panel and between
    // the racks of the garden centre every click belongs to the world behind it.
    bool Touch(Rect2 r){
        if(!coverHook){coverHook=true;Draw+=KeepCovers;}
        return App.Tool=="look"&&!App.Drawing&&App.Panel is "" or "info" or "context"&&
            !Racks(r.GetCenter())&&!Racks(r.Position+new Vector2(0,r.Size.Y/2))&&!Racks(r.End-new Vector2(0,r.Size.Y/2));
    }
    bool Racks(Vector2 p)=>App.ToCell(p) is {} under&&V.Hall.Contains(under);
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
    // People are picked in front of the nearest wall or ground point. A minimum
    // pointer radius keeps distant figures reachable.
    internal Agent? PickPerson(Valley v,Vector2 cursor){
        var origin=Eye.ProjectRayOrigin(cursor);
        Pick(v,cursor,out float wall);
        Agent? found=null;
        float best=float.PositiveInfinity;
        foreach(var a in v.S.People){
            var figure=people[a.Id];
            if(!figure.Visible)continue;
            var feet=figure.GlobalPosition;
            var low=feet+Vector3.Up*.45f;
            var high=feet+Vector3.Up*(figure.HeadHeight+.14f);
            if(Eye.IsPositionBehind(low)||Eye.IsPositionBehind(high))continue;
            float depth=origin.DistanceTo(low.Lerp(high,.5f));
            if(depth>wall+2.2f||depth>=best)continue;
            Vector2 from=Eye.UnprojectPosition(low),to=Eye.UnprojectPosition(high);
            float reach=Math.Max(9,(to-from).Length()*.19f);
            var along=to-from;
            float t=along.LengthSquared()<.01f?0:Math.Clamp((cursor-from).Dot(along)/along.LengthSquared(),0,1);
            if(cursor.DistanceTo(from+along*t)>reach)continue;
            found=a;best=depth;
        }
        return found;
    }
}
