using Godot;
using Bloom;
namespace Tal;

public partial class Hud:Control
{
    internal Main App=null!;
    Valley V=>App.V;
    Farm F=>V.F;
    State S=>V.S;
    WorldView View=>App.World;
    public Font Body=null!;
    Font display=null!;
    public static readonly Color Ink=new("133137"),Pine=new("102b30"),Milk=new("f9fcfb"),White=new("ffffff"),
        Mint=new("c1eee0"),Sub=new("b1ccce"),Fade=new("597269"),Ochre=new("ffc76b"),Rust=new("994222"),
        Coral=new("fe927a"),Line=new("dae2d9"),Deep=new("1c4248"),Green=new("196c65"),Slate=new("25474e"),Ice=new("77dfef");
    static readonly string[] Tools=["look","hoe","sow","water","weed","feed","harvest","build","land","shop"];
    static readonly string[] Captions=["Auswahl","Beete","Saatgut","Gießen","Jäten","Düngen","Ernten","Bauen","Land","Handel"];
    static readonly string[] Pictures=["hand","hoe","seed","water","weed","compost","basket","build","sign","shop"];
    readonly Dictionary<string,Texture2D> art=[];
    readonly Dictionary<(Color,int,bool),StyleBoxFlat> styles=[];
    readonly List<(Rect2 rect,Action handler,string label)> hits=[];
    readonly List<Rect2> dead=[];
    public static StyleBoxFlat Style(Color c,int r,bool shadow=false){
        var box=new StyleBoxFlat{BgColor=c,CornerDetail=8,AntiAliasing=true};
        box.SetCornerRadiusAll(r);
        if(shadow){box.ShadowColor=new Color(0,.045f,.03f,.28f);box.ShadowSize=10;box.ShadowOffset=new(0,5);}
        return box;
    }
    public override void _Ready(){
        Body=GD.Load<Font>("res://Art/Nunito.ttf");
        display=new FontVariation{BaseFont=Body,VariationEmbolden=.52f};MakeTheme();
    }
    internal bool Click(Vector2 p){
        for(int i=hits.Count-1;i>=0;i--)if(!(InPanel&&panelRect.HasPoint(p)&&i<hitStart)&&hits[i].rect.HasPoint(p)){var run=hits[i].handler;hits.Clear();run();QueueRedraw();return true;}
        if(!Explaining&&hints.LastOrDefault(t=>t.bounds.HasPoint(p)) is {allowed:false,label:not null} stop){
            Explain(TopicFor(stop.label),6,stop.tip??FallbackTip(stop.label));return true;
        }
        return false;
    }
    internal bool HasAction(string name)=>hits.Any(x=>x.label==name);
    internal bool Named(string name){
        var row=hits.LastOrDefault(x=>x.label==name);
        return row.handler!=null&&Click(row.rect.GetCenter());
    }
    internal bool Covered(Vector2 p)=>FieldAt(p)||dead.Any(r=>r.HasPoint(p))||hits.Any(h=>h.rect.HasPoint(p));
    void Box(float x,float y,float w,float h,Color c,int r=10,bool shadow=false){
        var key=(c,r,shadow);
        if(!styles.TryGetValue(key,out var box))styles[key]=box=Style(c,r,shadow);
        DrawStyleBox(box,new(x,y,w,h));
    }
    void Card(float x,float y,float w,float h,Color c,int r=17){
        dead.Add(new(x,y,w,h));Box(x,y,w,h,side&&!StylePrefs.Contrast?new Color(c,StylePrefs.Opacity*.01f):c,r,true);
    }
    void Icon(string key,float x,float y,float size){
        if(key is "lake" or "pond" or "carp" or "tench"){FishIcon(key,x,y,size);return;}
        if(Flora.Profiles.TryGetValue(key,out var form)&&form.Added){GardenIcon(form.Model,x,y,size);return;}
        if(Valley.Content.Recipe(key)||key=="kitchen"){JarIcon(key,x,y,size);return;}
        if(key=="apple"){
            float s=size*.5f;
            DrawLine(new(x,y-s*.28f),new(x+s*.18f,y-s*.91f),new("62311a"),s*.14f,true);
            DrawCircle(new(x-s*.22f,y+s*.12f),s*.61f,new("b12e27"));
            DrawCircle(new(x+s*.22f,y+s*.07f),s*.61f,new("d64430"));
            DrawCircle(new(x-s*.27f,y-s*.05f),s*.3f,new("ed6644"));
            DrawCircle(new(x-s*.35f,y-s*.13f),s*.12f,Milk);
            DrawLine(new(x,y-s*.58f),new(x-s*.43f,y-s*.79f),new("639534"),s*.24f,true);return;
        }
        if(!art.TryGetValue(key,out var t))art[key]=t=GD.Load<Texture2D>($"res://Art/{key}.webp");
        var dims=t.GetSize();var rect=dims*(size/Math.Max(dims.X,dims.Y));
        DrawTextureRect(t,new(new Vector2(x,y)-rect*.5f,rect),false);
    }
    void T(string text,float x,float y,float w,int size,Color c,bool center=false,bool serif=false,bool right=false){
        if(!Explaining&&hoverAge>=.45f&&w>=18&&text.Length>0){
            var area=new Rect2(x,y-size*.65f,w,size*1.3f);
            if((side?Project(area):area).HasPoint(hoverPoint)&&text.Any(char.IsDigit))valueAtPointer=text;
        }
        var font=serif?display:Body;
        if(StylePrefs.Contrast)c=c==Fade||c==Green?new Color("071d14"):c==Sub?Milk:c;
        size=Math.Min(size+3,(int)Math.Round(size*StylePrefs.Text*.01f));
        while(size>13&&font.GetStringSize(text,fontSize:size).X>w)size--;
        DrawString(font,new(x,y+size*.35f),text,right?HorizontalAlignment.Right:center?HorizontalAlignment.Center:HorizontalAlignment.Left,w,size,c);
    }
    void Hint(string text,float x,float y,float width,Color c,int size=18,int line=24){
        string s="";foreach(var part in text.Split(' ')){
            string next=s==""?part:s+" "+part;
            if(Body.GetStringSize(next,fontSize:size).X>width&&s!=""){T(s,x,y,width,size,c);y+=line;s=part;}
            else s=next;
        }T(s,x,y,width,size,c);
    }
    bool Hot(Rect2 r)=>(side?Project(r):r).HasPoint(GetLocalMousePosition());
    // A single condition controls availability and the explanation, including keyboard navigation.
    void Button(float x,float y,float w,float h,string title,Action handler,string? blocked,bool primary=false,bool dark=false,int size=18,string? control=null,string? advice=null)=>
        Button(x,y,w,h,title,handler,primary,blocked==null,dark,size,control,blocked??advice);
    void Button(float x,float y,float w,float h,string title,Action handler,bool primary=false,bool enabled=true,bool dark=false,int size=18,string? control=null,string? advice=null){
        Rect2 r=new(x,y,w,h);bool hover=Hot(r)&&enabled;
        Color back=!enabled?(dark?Deep:new("e4e6df")):primary?(hover?new("ffd68c"):Ochre):dark?(hover?Green:Slate):(hover?new("c4e8d7"):new("e2ece5"));
        Box(x,y,w,h,back,Math.Min(9,(int)h/3));
        bool explainable=!enabled&&w>112&&Body.GetStringSize(title,fontSize:size).X<w-43;
        if(explainable)T("?",x+w-30,y+h/2,24,16,dark?Ochre:Ink,true,true);
        T(title,x+6,y+h/2,w-(explainable?35:12),size,!enabled?(dark?Sub:Fade):!primary&&dark?Milk:Ink,true);
        if(enabled)hits.Add((r,handler,control??title));
        hints.Add((side?Project(r):r,control??title,enabled,advice));
    }
    void Header(){
        Card(24,22,386,76,Pine);
        Icon("bloom",65,60,54);
        T("Mein Hof   ·   "+AreaText(FarmArea),106,47,181,23,Milk,false,true);
        T($"{F.Stamp}   ·   Tag {F.Day}",106,77,181,16,Sub);
        Button(294,38,102,44,"Spielstände",()=>App.Open("profiles"),false,true,true,16);
        Card(426,22,581,76,Pine);
        var water=S.Water;
        string[] labels=["KASSE","VORRAT","GIESSKANNE","BRUNNEN"];
        string[] values=[Euro.Show(F.Money),$"{V.Stock} / {V.Capacity}",$"{Measures.Number(water.Can,Unit.Litre)} / {water.LitresPerCan} l",Litres(water.Well)];
        for(int i=0;i<4;i++){
            int x=430+i*143;
            if(i!=0)DrawLine(new(x,42),new(x,78),Slate,2);
            T(labels[i],x+16,45,113,14,Sub);
            T(values[i],x+16,74,115,23,i==0?Ochre:i>=2?Ice:Milk,false,true);
            if(Hot(new Rect2(x,22,140,76)))Box(x+16,92,106,3,i==0?Ochre:Ice,1);
            int k=i;hits.Add((new(x,22,140,76),()=>{if(k==0||k==1)App.Open(k==0?"ledger":"supply");else{App.Open("info");App.Selected=V.Well.Id;}},"Info "+i));
        }
        Card(1023,22,553,76,Pine);
        SkyIcon(new(1058,60));
        T(Valley.Content.Weather[F.Weather],1087,45,92,16,Sub);
        T($"{(int)F.Minutes/60:00}:{(int)F.Minutes%60:00}",1087,72,86,24,Milk,false,true);
        int[] speeds=[0,1,2,4];
        for(int i=0;i<4;i++){
            int n=speeds[i];
            Button(1173+i*53,38,47,44,n==0?"II":n+"×",()=>App.SpeedMode(n),
                blocked:App.Panel=="morning"?"Schließe zuerst die Morgenrunde.":App.Panel!="route"?null:"Schließe die Routenplanung, um die Zeit fortzusetzen.",primary:n==0?App.Frozen:n==App.Speed&&!App.Frozen,dark:true,size:18);
        }
        Button(1397,38,160,44,"Ausruhen",()=>App.Open("day"),false,true,true,18);
    }
    void Dock(){
        Card(213,781,1174,100,Pine);
        for(int i=0;i<Tools.Length;i++){
            string tool=Tools[i];float x=224+i*115;
            var rect=new Rect2(x,790,110,82);
            bool active=App.Tool==tool||tool=="build"&&App.Tool=="terrain"||tool=="shop"&&App.Panel=="shop";
            if(active||Hot(rect))Box(x,790,110,82,active?Ochre:Slate,12);
            if(active)Box(x+32,784,46,4,Ochre,2);
            Icon(tool=="sow"&&active?App.Crop:Pictures[i],x+55,816,42);
            T(Captions[i],x+5,854,100,18,active?Ink:Milk,true);
            hits.Add((rect,()=>App.SwitchTool(tool),Captions[i]));
        }
        Card(24,781,174,100,Pine);
        Button(34,791,74,36,"Hilfe  ?",()=>Explain(),false,true,true,16,"Hilfe");
        Button(114,791,74,36,"Menü",()=>App.Open("options"),false,true,true,16);
        Button(34,833,154,38,"Betrieb   "+App.Shortcut("farm"),()=>App.Open("farm"),false,true,true);
    }
    void Mini(){
        Card(1403,704,173,177,Pine);
        Vector2 P(double x,double z)=>new(1489.5f+(float)x*1.98f,792.5f+(float)z*1.98f);
        foreach(var p in S.Land){
            var origin=P(p.Key.X*24-12,p.Key.Z*24-12);
            float span=p.Owner==0?24*1.98f:47;
            DrawRect(new(origin,new(span,span)),p.Owner==0?new("6f9962"):p.Owner==1?new("b8a47a"):new("38564a"));
        }
        foreach(var b in S.Sites){
            var c=b.Grows?new Color("86573a"):b.Kind=="path"?new Color("e2d9b4"):b.Kind=="market"?Coral:Milk;
            if(b.Angled){foreach(var q in b.Cells())DrawRect(new(P(q.X,q.Z),new(2,2)),c);}
            else DrawRect(new(P(b.At.X,b.At.Z),new(1.95f*b.W,1.95f*b.D)),c);
        }
        foreach(var a in S.People.Take(2)){
            if(a.Jobs.FirstOrDefault()?.Tool is not ("deliver" or "load" or "sell" or "return" or "packrun" or "unload" or "handout" or "recall"))continue;
            var here=P(a.X,a.Z);
            var tint=a==V.Player?Ochre:Ice;
            void Segment(Cell next){
                var there=P(next.X+.5,next.Z+.5);
                DrawLine(here,there,tint,2.2f,true);
                here=there;
            }
            if(a.Next is Cell step)Segment(step);
            foreach(var next in a.Road)Segment(next);
            var goal=a.Jobs[0].Goal;
            DrawArc(P(goal.X+.5,goal.Z+.5),4,0,Mathf.Tau,16,tint,1.7f,true);
        }
        foreach(var a in S.People)if(a!=V.Helper||V.HelperPresent)DrawCircle(P(a.X,a.Z),a==V.Player?4:2.1f,a==V.Player?Ochre:Ink);
        var centre=P(View.Look.X,View.Look.Z);
        float extent=Math.Clamp(View.Distance*.43f,5,36);
        var front=Vector2.Up.Rotated(Mathf.DegToRad(View.Heading));
        DrawArc(centre,extent,0,Mathf.Tau,40,White,1.4f,true);
        DrawLine(centre,centre+front*extent,Ochre,2,true);
        DrawCircle(centre+front*extent,3,Ochre);
        hits.Add((new(1417,721,145,145),()=>{
            var c=(GetLocalMousePosition()-new Vector2(1489.5f,792.5f))/1.98f;
            View.Focus(new(c.X,0,c.Y),Math.Min(View.Distance,28));},"Minikarte"));
    }
    void Navigation(){
        Card(24,116,539,52,Pine,13);
        Button(32,123,100,38,"Hof  H",App.GoHome,false,true,true,17);
        Button(139,123,136,38,S.Village,()=>App.Inspect(V.Market.Id,true),false,true,true,17);
        Button(282,123,129,38,(View.InCloseUp?"Zurück  ":View.Follow?"Lösen  ":"Folgen  ")+App.Shortcut("track"),View.ToggleFollow,View.Follow,true,true,17);
        Card(24,179,539,46,Pine,12);
        Button(418,185,139,34,"Vegetation",()=>OpenNature(),App.Panel=="nature",true,true,16,
            advice:"Wähle einen Standort. Prüfe dort Licht, Wind, Boden und Pflanzen oder passe die Regeln an.");
        Button(421,123,136,38,"Markt besuchen",()=>EnterHall(),false,true,true,17,"Markthalle");
        Button(31,185,93,34,"Karte",App.Overview,false,true,true,16);
        Button(130,185,94,34,"Wasser",()=>App.Overlay=App.Overlay=="water"?"":"water",App.Overlay=="water",true,true,16);
        Button(331,185,81,34,"Zonen",()=>App.Open(App.Panel=="zones"?"":"zones"),App.Panel=="zones",true,true,16);
        Button(230,185,95,34,"Reife",()=>App.Overlay=App.Overlay=="ready"?"":"ready",App.Overlay=="ready",true,true,16);
    }
    void Status(){
        if(App.Panel=="morning"){
            if(careTab==3&&App.NoteTime<=0&&ViewedStep is {} step){TodayStatus(step);return;}
            Card(421,704,763,54,Pine,15);
            T(App.NoteTime>0?App.Note:"Planung pausiert die Uhr   ·   Nummer anklicken für Beetdetails",438,731,729,18,Milk,true);
            return;
        }
        if(App.Panel=="route"){
            Card(421,704,763,54,Pine,15);T(garden?.Options.Count>0?
                (comparing>0?"Vergleich   ·   Kein Kauf   ·   Zurück über deine Ausrüstung":"Erntewege   ·   Gestrichelt zum Haus   ·   Nummer auswählen"):
                "Gartenroute   ·   Nummer auswählen   ·   Esc verwirft die Vorschau",438,731,729,19,Milk,true);return;
        }
        if(V.Busy){
            int y=V.Player.Jobs.Count>0&&V.Helper.Jobs.Count>0?624:698;
            foreach(var a in new[]{V.Player,V.Helper}){
                if(a.Jobs.Count==0)continue;
                var j=a.Jobs[0];
                Card(24,y,364,63,Pine);
                var focus=new Rect2(31,y+4,253,55);
                var highlight=View.Tracking(a)?Ochre:Hot(focus)?Mint:Milk;
                if(Hot(focus))Box(31,y+4,253,55,new Color("29433c"),10);
                hits.Add((focus,()=>View.CloseUp(a),"Folgen "+a.Id));
                T(a.Name+"   /   "+Valley.Label(j.Tool),42,y+20,210,17,highlight);
                var mark=new Vector2(264,y+31);
                DrawArc(mark,8,0,Mathf.Tau,24,highlight,1.4f,true);
                DrawCircle(mark,View.Tracking(a)?4:2,highlight);
                foreach(var p in new[]{Vector2.Up,Vector2.Down,Vector2.Left,Vector2.Right})
                    DrawLine(mark+p*6,mark+p*12,highlight,1.5f,true);
                bool staff=a==V.Helper;
                int units=Valley.Shipping(j.Tool)||j.Tool is "sell" or "load" or "return"?j.Units:staff?0:V.InHand;
                string status=units>0?(j.Tool=="load"?"Abholung":!staff&&V.HasBarrow?"Schubkarre":"Korb")+$"   ·   {units} / {V.TransportLimit(staff)} Stück":
                    $"{a.Jobs.Count} Auftrag"+(a.Jobs.Count==1?"":"e")+(a.Next!=null?"   ·   unterwegs":a.Work>0?"   ·   in Arbeit":"   ·   wartet");
                if(j.Tool=="earth"&&a.Work>0)status=$"Erdarbeiten   ·   {100*a.Work/j.Units:0} %";
                if(a.Work>0&&Valley.Length(j)>0){
                    double done=Math.Clamp(a.Work/Valley.Length(j),0,1);
                    Box(42,y+56,232,3,Slate,1);
                    Box(42,y+56,Math.Max(1,232*(float)done),3,Ochre,1);
                    if(units==0){
                        string quantity=j.Tool=="sow"?$"{j.SeedCost} × Saat":j.Tool is "water" or "roots"?Litres(Math.Min(S.Water.Can,V.WaterRequired(j)))+" Wasser":a.Jobs.Count>1?"danach "+Valley.Label(a.Jobs[1].Tool):"in Arbeit";
                        status=$"{(int)(100*done)} %   ·   "+quantity;
                    }
                }
                if(j.Tool=="mow"&&j.Cut>0){
                    int left=a.Jobs.Sum(task=>System.Numerics.BitOperations.PopCount((uint)task.Cut));
                    status=$"Noch {left} m²   ·   "+(a.Work>0?$"{100*a.Work/Valley.Length(j):0} %":"unterwegs");
                }
                T(status,42,y+42,210,15,Sub);
                if(j.Tool is "deliver" or "return" or "recall"&&a.Jobs.Count==1)T("Zum Haus",286,y+32,97,16,Mint,true);
                else Button(291,y+10,84,43,"Stopp",()=>V.Cancel(staff),false,true,true,16);
                y+=74;
            }
        }
        if(TodayReturn())return;
        if(App.NoteTime>0&&App.Note!=""){
            int top=View.InCloseUp?116:704;
            Card(421,top,763,54,Pine,15);T(App.Note,438,top+27,729,20,Milk,true);
        }else if(App.Drawing){SketchStatus();}
        else if(App.Panel!="land"&&App.Panel!="build"){
            string tip=App.Tool switch{
                "mow"=>"Klick für 1 m²   ·   Fläche ziehen zum Mähen   ·   Schnittgut wird Mulch   ·   Esc",
                "terrain"=>"Fläche ziehen   ·   Vorschau prüfen   ·   Auftrag bestätigen   ·   Esc verwirft",
                "zones"=>"Beete anklicken oder Auswahl ziehen. Erneut wählen entfernt sie aus der Auswahl.",
                "hoe"=>"Auf eigener Wiese ziehen   ·   2 × 2 m je Beet   ·   Rechtsklick beendet",
                "sow"=>Valley.Content.Goods[App.Crop].Name+"   ·   Freie Beete anklicken oder Auswahl ziehen",
                "water"=>"Beete markieren   ·   Bei Bedarf holt deine Figur Wasser am Brunnen",
                "harvest" or "weed" or "feed"=>"Einzelnes Beet anklicken oder über mehrere Beete ziehen",
                _ when S.Body.WorkRate<1=>"Ausruhen   ·   Müdigkeit, Hunger und Durst beeinflussen dein Arbeitstempo.",
                _ when MissingCare>0=>App.Shortcut("farm")+"   ·   Im Stall fehlt noch Futter oder Wasser.",
                _ when DueToday>0=>$"Heute fällig   ·   {DueToday} Waren   ·   Im Betrieb prüfen oder verkaufen.",
                _ when S.Workshops.Any(w=>w.Ready.Count>0)=>App.Shortcut("farm")+"   ·   Frische Gläser in der Einkochküche abholen.",
                _ when S.Flocks.Any(f=>f.Eggs.Count>0)=>App.Shortcut("farm")+"   ·   Die Hühner haben Eier gelegt.",
                _ when App.Panel=="info"&&App.Target is {Kind:"market"}=>"Wähle einen Namen für das Wohnhaus oder begleite jemanden mit „Folgen“.",
                _ when App.Panel=="info"&&App.Target is {Owner:>1}=>"Am Dorfplatz kannst du deine Ernte anbieten und die Einkaufsetats vergleichen.",
                _ when V.Buyers.Any(View.Tracking)=>"F löst die Kamera. Über den Ortsnamen kommst du zurück zum Markt.",
                _ when F.Tiles.Count==0=>"Wähle Beete und ziehe deine erste Reihe auf der Wiese.",
                _ when F.Tiles.All(t=>t.Crop=="")&&V.Stock==0=>"Wähle Saatgut und markiere deine Beete.",
                _ when F.Tiles.Any(t=>t.Ready)=>"Erntereife Pflanzen   ·   Ernten wählen und über die Reihe ziehen.",
                _ when F.Tiles.Any(t=>t.Crop!=""&&!V.Game.Wet(t))=>"Durstige Pflanzen   ·   Wähle Gießen und markiere deine Beete.",
                _ when V.Stock>0=>"Im Handel kannst du frische Ware verkaufen.",
                _=>"Ausruhen   ·   Stelle ein, wann du aufstehen möchtest."
            };
            if(!V.Busy){Card(447,712,706,46,Pine,14);T(tip,464,735,672,18,Milk,true);}
        }
    }
    public override void _Draw(){
        if(App==null||App.V==null||Body==null)return;
        hits.Clear();dead.Clear();live.Clear();hints.Clear();valueAtPointer="";
        if(Explaining){GuideSheet();HideUnused();GuideTip();DrawCursor();return;}
        if(V.Resting){Night();HideUnused();return;}
        Marks();DrawSeatAccess();DrawGardenRun();DrawShopPath();Header();Dock();Navigation();Mini();Compass();Status();QuickBar();PhaseTray();
        if(App.WakeTime>0&&App.Panel==""&&App.Tool=="look"&&!V.Busy)GoodMorning();
        if(App.Panel=="route"&&garden is {} run&&run.Current(V))ShowLoad(run);
        if(!StartPanel())switch(App.Panel){
            case "camera":CameraPanel();break;
            case "context":ContextMenu();break;
            case "graphics":case "desk":goto case "options";
            case "find":Finder();break;
            case "jobs":WorkPlan();break;
            case "retreat":SeatPanel();break;
            case "morning":MorningPanel();break;
            case "route":GardenRoute();break;
            case "inbox":Inbox();break;
            case "paper":Paper();break;
            case "station":StationPanel();break;
            case "supply":Supply();break;
            case "waterplan":WaterTool();break;
            case "seeds":Seeds();break;
            case "zones":Zones();break;
            case "hall":HallPanel();break;
            case "info":Info();break;
            case "build":BuildPanel();break;
            case "terrain":EarthPanel();break;
            case "garden":GardenPanel();break;
            case "land":PlotPanel();break;
            case "nature":case "flock":case "fishery":case "preserves":case "catalog":case "freight":case "flora":case "farm":case "shop":case "day":case "profiles":case "village":case "ledger":case "help":case "options":
                hits.Clear();dead.Clear();live.Clear();hints.Clear();valueAtPointer="";dead.Add(new(0,0,1600,900));DrawRect(new(0,0,1600,900),new Color(.01f,.06f,.06f,.56f));
                if(App.Panel=="nature")NatureWindow();
                else if(App.Panel=="graphics")VisualWindow();
                else if(App.Panel=="fishery"&&App.Target is {Kind:"pond" or "lake"} pool)FishingWindow(pool);
                else if(App.Panel=="flock"&&App.Target is {Kind:"coop"} flock)PoultryWindow(flock);
                else if(App.Panel=="preserves"&&App.Target is {Kind:"kitchen"} kitchen)KitchenWindow(kitchen);
                else if(App.Panel=="flora")PlantBook();
                else if(App.Panel=="catalog")CatalogWindow();
                else if(App.Panel=="freight")FreightWindow();
                else if(App.Panel=="farm")FarmWindow();
                else if(App.Panel=="shop")Shop();else if(App.Panel=="profiles")Profiles();else if(App.Panel=="day")Day();
                else if(App.Panel=="village")VillageMarket();else if(App.Panel=="ledger")Ledger();else if(App.Panel=="desk")DeskWindow();else Help();
                if(App.NoteTime>0){Box(353,816,894,56,Pine,14);T(App.Note,370,844,860,19,Milk,true);}
                break;
        }
        FinishPanel();HideUnused();LiveMeter();GuideRibbon();HoverTip();DrawCursor();
    }
}

public partial class Hud
{
    void SkyIcon(Vector2 at){
        var kind=F.Weather;
        bool night=F.Minutes<345||F.Minutes>1155;
        void Sun(Vector2 p){
            if(night){
                DrawCircle(p,13,Milk,true,-1,true);
                DrawCircle(p+new Vector2(6,-5),11,Pine,true,-1,true);
                DrawCircle(p+new Vector2(11,-9),1.8f,Ochre,true,-1,true);
                return;
            }
            DrawCircle(p,11,Ochre,true,-1,true);
            for(int i=0;i<8;i++){
                var d=Vector2.Right.Rotated(Mathf.Tau*i/8);
                DrawLine(p+d*15,p+d*20,Ochre,2.6f,true);
            }
        }
        if(kind=="sun"){Sun(at);return;}
        if(kind=="cloud")Sun(at+new Vector2(5,-3));
        Vector2 centre=at+new Vector2(0,kind=="cloud"?7:-3);
        DrawCircle(centre+new Vector2(-11,1),7,Milk,true,-1,true);
        DrawCircle(centre+new Vector2(-1,-5),11,Milk,true,-1,true);
        DrawCircle(centre+new Vector2(10,0),8,Milk,true,-1,true);
        DrawLine(centre+new Vector2(-11,3),centre+new Vector2(10,3),Milk,10,true);
        if(kind=="mist"){
            for(int i=0;i<2;i++)DrawLine(at+new Vector2(-14+6*i,10+i*6),at+new Vector2(11+4*i,10+i*6),Sub,2.3f,true);
        }else if(kind is "rain" or "snow"){
            for(int i=-1;i<=1;i++){
                var p=at+new Vector2(10*i,11);
                if(kind=="snow")DrawCircle(p,2.7f,Ice,true,-1,true);
                else DrawLine(p,p+new Vector2(-3,6),Ice,2.6f,true);
            }
        }
    }
}
