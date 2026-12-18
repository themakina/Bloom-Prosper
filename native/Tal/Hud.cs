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
    public static readonly Color Ink=Botanical.Ink,Pine=Botanical.Pine,Milk=Botanical.Ivory,White=Colors.White,
        Mint=Botanical.Sage,Sub=Botanical.Soft,Fade=new("597269"),Ochre=Botanical.Gold,Rust=new("994222"),
        Coral=Botanical.Error,Line=Botanical.Rule,Deep=Botanical.Deep,Green=new("2a7155"),Slate=new("204736"),Ice=Botanical.Info;
    static readonly string[] Tools=["look","hoe","sow","water","weed","feed","harvest","build","land","shop"];
    static readonly string[] Captions=["Auswahl","Beete","Saatgut","Gießen","Jäten","Düngen","Ernten","Bauen","Land","Handel"];
    readonly Dictionary<string,Texture2D> art=[];
    readonly Dictionary<(Color,int,bool),StyleBoxFlat> styles=[];
    readonly List<(Rect2 rect,Action handler,string label)> hits=[];
    readonly List<Rect2> dead=[];
    public static StyleBoxFlat Style(Color c,int r,bool shadow=false){
        var box=new StyleBoxFlat{BgColor=c,CornerDetail=8,AntiAliasing=true};
        box.SetCornerRadiusAll(r);
        if(shadow){box.ShadowColor=new Color(Botanical.Shade,.38f);box.ShadowSize=Botanical.Shadow;box.ShadowOffset=new(0,5);}
        return box;
    }
    public override void _Ready(){
        Body=Botanical.Reading(Botanical.TextWeight);strong=Botanical.Reading(Botanical.LabelWeight);
        display=Botanical.Heading();TextureFilter=TextureFilterEnum.LinearWithMipmaps;MakeTheme();
    }
    // „repeat“ ist der zweite Druck eines Doppelklicks. Traf der erste die
    // Oberfläche, löst der zweite höchstens dieselbe, wiederholbare Schaltfläche
    // noch einmal aus. Er bucht nicht doppelt und erreicht weder eine Schaltfläche,
    // die inzwischen an dieselbe Stelle gerückt ist, noch die Welt dahinter.
    bool pressOnHud;
    internal bool Click(Vector2 p,bool repeat=false){
        for(int i=hits.Count-1;i>=0;i--)if(!(InPanel&&panelRect.HasPoint(p)&&i<hitStart)&&hits[i].rect.HasPoint(p)){
            var hit=hits[i];var role=RoleAt(i);
            if(repeat&&pressOnHud&&(hit.label!=lastLabel||Guarded(role))){Acknowledge(hit.rect);return true;}
            Acknowledge(hit.rect);lastLabel=hit.label;pressOnHud=true;
            int serial=App.NoteSerial;
            hits.Clear();hit.handler();
            if(App.NoteSerial!=serial&&role!=null&&(App.NoteFailed||role is not (FaceRole.Tool or FaceRole.Navigation or FaceRole.Tab or FaceRole.Flat)))
                Echo(hit.label,App.NoteFailed);
            QueueRedraw();return true;
        }
        if(repeat&&pressOnHud)return true;
        pressOnHud=false;
        if(!Explaining&&hints.LastOrDefault(t=>t.bounds.HasPoint(p)) is {allowed:false,label:not null} stop){
            Explain(TopicFor(stop.label),6,stop.tip??FallbackTip(stop.label));return true;
        }
        return false;
    }
    internal bool HasAction(string name)=>hits.Any(x=>x.label==name);
    // Also finds a control that is shown but blocked, for example a purchase without enough money.
    internal bool Shows(string name)=>hits.Any(x=>x.label==name)||hints.Any(x=>x.label==name);
    internal bool Named(string name){
        var row=hits.LastOrDefault(x=>x.label==name);
        return row.handler!=null&&Click(row.rect.GetCenter());
    }
    internal bool Covered(Vector2 p)=>FieldAt(p)||dead.Any(r=>r.HasPoint(p))||hits.Any(h=>h.rect.HasPoint(p));
    void Box(float x,float y,float w,float h,Color c,int r=10,bool shadow=false){
        if(w<=0||h<=0)return;
        if(h>=16&&w>=14&&c.A>.55f){
            c=Botanical.Surface(c);
            paper.Add((ScreenRect(new(x,y,w,h)),c));
        }
        r=Botanical.Corner(r,w,h);
        if(styles.Count>768)styles.Clear();
        var key=(c,r,shadow);
        if(!styles.TryGetValue(key,out var box))styles[key]=box=Style(c,r,shadow);
        DrawStyleBox(box,new(x,y,w,h));
    }
    void Card(float x,float y,float w,float h,Color c,int r=17){
        var panel=new Rect2(x,y,w,h);
        dead.Add(panel);
        var tone=Botanical.Surface(c);
        float alpha=StylePrefs.Contrast?1:StylePrefs.Opacity*.01f*Botanical.Opacity;
        Box(x,y,w,h,new Color(tone,alpha),r,true);
        Frame(panel,StylePrefs.Contrast?Milk:new Color(Botanical.Edge,.62f),r);
        // Innenkante: ein feines Licht unter der oberen Kontur gibt der Karte Tiefe.
        int corner=Botanical.Corner(r,w,h);
        if(!StylePrefs.Contrast&&h>=40&&w>2*corner+8)DrawLine(new(x+corner,y+1.5f),new(x+w-corner,y+1.5f),new Color(1,1,1,.055f),1);
    }
    void Icon(string key,float x,float y,float size){
        if(key is "lake" or "pond" or "carp" or "tench"){FishIcon(key,x,y,size);return;}
        if(Flora.Profiles.TryGetValue(key,out var form)&&form.Added){GardenIcon(form.Model,x,y,size);return;}
        if(Valley.Content.Recipe(key)||key=="kitchen"){JarIcon(key,x,y,size);return;}
        if(Valley.TreeFruitKey(key)){
            // Baumfrüchte zeigen das Apfelzeichen in der Farbe ihrer ersten Sorte, der Apfel bleibt rot.
            string? hue=key=="apple"?null:Valley.Library.Varieties.Values.Select(c=>c.Orchard!).FirstOrDefault(o=>o.Fruit==key)?.Color;
            Color shade=hue==null?new("b12e27"):new Color(hue).Darkened(.2f),body=hue==null?new("d64430"):new Color(hue),
                shine=hue==null?new("ed6644"):new Color(hue).Lightened(.25f);
            float s=size*.5f;
            DrawLine(new(x,y-s*.28f),new(x+s*.18f,y-s*.91f),new("62311a"),s*.14f,true);
            DrawCircle(new(x-s*.22f,y+s*.12f),s*.61f,shade);
            DrawCircle(new(x+s*.22f,y+s*.07f),s*.61f,body);
            DrawCircle(new(x-s*.27f,y-s*.05f),s*.3f,shine);
            DrawCircle(new(x-s*.35f,y-s*.13f),s*.12f,Milk);
            DrawLine(new(x,y-s*.58f),new(x-s*.43f,y-s*.79f),new("639534"),s*.24f,true);return;
        }
        if(!art.TryGetValue(key,out var t))art[key]=t=GD.Load<Texture2D>($"res://Art/{key}.webp");
        var dims=t.GetSize();var rect=dims*(size/Math.Max(dims.X,dims.Y));
        DrawTextureRect(t,new(new Vector2(x,y)-rect*.5f,rect),false);
    }
    string clippedAtPointer="";
    void T(string text,float x,float y,float w,int size,Color c,bool center=false,bool serif=false,bool right=false){
        if(!Explaining&&hoverAge>=Botanical.TipTime&&w>=18&&text.Length>0){
            var area=new Rect2(x,y-size*.65f,w,size*1.3f);
            if(ScreenRect(area).HasPoint(hoverPoint)&&text.Any(char.IsDigit))valueAtPointer=text;
        }
        Write(serif?display:Body,text,x,y,w,size,c,right?HorizontalAlignment.Right:center?HorizontalAlignment.Center:HorizontalAlignment.Left);
    }
    void Hint(string text,float x,float y,float width,Color c,int size=18,int line=24){
        string s="";foreach(var part in text.Split(' ')){
            string next=s==""?part:s+" "+part;
            if(Body.GetStringSize(next,fontSize:size).X>width&&s!=""){T(s,x,y,width,size,c);y+=line;s=part;}
            else s=next;
        }T(s,x,y,width,size,c);
    }
    bool Hot(Rect2 r)=>ScreenRect(r).HasPoint(MouseAt);
    // A single condition controls availability and the explanation, including keyboard navigation.
    void Button(float x,float y,float w,float h,string title,Action handler,string? blocked,bool primary=false,bool dark=false,int size=18,string? control=null,string? advice=null)=>
        Button(x,y,w,h,title,handler,primary,blocked==null,dark,size,control,blocked??advice);
    void Button(float x,float y,float w,float h,string title,Action handler,bool primary=false,bool enabled=true,bool dark=false,int size=18,string? control=null,string? advice=null){
        FaceButton(primary?FaceRole.Primary:FaceRole.Secondary,new(x,y,w,h),title,handler,false,enabled,size,control,advice);
    }
    (string,string?) sowTip;
    (int,string?) careTip,dueTip;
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
                // Folgen ist eine Zeile wie in allen Listen: Folgt die Kamera, trägt sie Platte und Messingmarke.
                bool tracking=View.Tracking(a);
                var ink=Face(FaceRole.Flat,new(31,y+4,253,55),FollowId(a.Id),()=>View.CloseUp(a),tracking);
                var highlight=tracking?Ochre:ink;
                T(FollowTitle(a,j.Tool),42,y+20,210,17,highlight);
                var mark=new Vector2(264,y+31);
                DrawArc(mark,8,0,Mathf.Tau,24,highlight,1.4f,true);
                DrawCircle(mark,tracking?4:2,highlight);
                foreach(var p in Cross)DrawLine(mark+p*6,mark+p*12,highlight,1.5f,true);
                bool staff=a==V.Helper;
                int units=Valley.Shipping(j.Tool)||j.Tool is "sell" or "load" or "return"?j.Units:staff?0:V.InHand;
                string status=units>0?(j.Tool=="load"?"Abholung":!staff&&V.HasBarrow?"Schubkarre":"Korb")+$"   ·   {units} / {V.TransportLimit(staff)} Stück":
                    $"{a.Jobs.Count} Auftrag"+(a.Jobs.Count==1?"":"e")+(a.Next!=null?"   ·   unterwegs":a.Work>0?"   ·   in Arbeit":"   ·   wartet");
                if(j.Tool=="earth"&&a.Work>0)status=$"Erdarbeiten   ·   {100*a.Work/j.Units:0} %";
                if(!staff&&V.TillPlace(0)>0)status=$"Kassenschlange   ·   Platz {V.TillPlace(0)+1}";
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
        StaffStrip(!V.Busy?721:(V.Player.Jobs.Count>0&&V.Helper.Jobs.Count>0?624:698)-48);
        if(TodayReturn())return;
        if(App.Tool is "mow" or "mowbrush"){
            bool brush=App.Tool=="mowbrush";
            Card(416,687,753,74,Pine,15);
            ChoiceButton(426,700,110,43,"Rechteck",()=>App.SwitchTool("mow"),!brush,dark:true,size:16,control:"Mährechteck");
            ChoiceButton(541,700,108,43,"Pinsel",()=>App.SwitchTool("mowbrush"),brush,dark:true,size:16,control:"Mähpinsel");
            string help=brush?"Ziehen ergänzt. Umschalt entfernt.":"Klicken oder Fläche ziehen.";
            string hint=brush?$"{App.RoadPreview.Count} m² · Strg + Z zurück":"Schnittgut bleibt als Mulch.";
            if(App.NoteTime>0&&App.Note!="")Hint(App.Note,664,704,336,Milk,15,19);
            else{T(help,664,708,336,16,Milk);T(hint,664,735,336,16,Sub);}
            if(brush)Button(1000,700,156,43,"Jetzt mähen",App.ConfirmStroke,
                blocked:App.Draft==null?"Markiere zuerst hohes Gras.":V.Busy?"Warte, bis die Arbeit beendet ist.":null,primary:true,size:16);
            else T("Esc beendet",1000,725,156,16,Sub,true);
        }else if(App.NoteTime>0&&App.Note!=""){
            int top=View.InCloseUp&&ScreenSize.Y<940?116:704;
            Toast(new(421,top,763,54),App.Note,App.NoteFailed);
        }else if(StartTip()){}
        else if(App.Drawing){SketchStatus();}
        else if(App.Panel is not ("land" or "build" or "waterplan")&&(App.Tool!="look"||App.Panel!=""||MissingCare+DueToday>0||F.Tiles.Count==0)){
            // Texte mit Werten entstehen nur, wenn sich der Wert ändert. Die Zeile steht in jedem Bild.
            int missing=MissingCare,due=DueToday;
            string tip=App.Tool switch{
                "terrain"=>"Fläche ziehen   ·   Vorschau prüfen   ·   Auftrag bestätigen   ·   Esc verwirft",
                "zones"=>"Beete anklicken oder Auswahl ziehen. Erneut wählen entfernt sie aus der Auswahl.",
                "hoe"=>"Auf eigener Wiese ziehen   ·   2 × 2 m je Beet   ·   Rechtsklick beendet",
                "sow"=>Held(ref sowTip,App.Crop,static c=>Valley.Content.Goods[c].Name+"   ·   Freie Beete anklicken oder Auswahl ziehen"),
                "water"=>"Beete markieren   ·   Bei Bedarf holt deine Figur Wasser am Brunnen",
                "harvest" or "weed" or "feed"=>"Einzelnes Beet anklicken oder über mehrere Beete ziehen",
                _ when S.Body.WorkRate<1=>"Ausruhen   ·   Müdigkeit, Hunger und Durst beeinflussen dein Arbeitstempo.",
                _ when missing>0=>Held(ref careTip,(int)App.Shortcut("farm"),static k=>(Key)k+"   ·   Im Stall fehlt noch Futter oder Wasser."),
                _ when due>0=>Held(ref dueTip,due,static n=>$"Heute fällig   ·   {n} Waren   ·   Im Betrieb prüfen oder verkaufen."),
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
    // Jedes Bild misst seinen Speicherbedarf. Die Proben lesen daraus, ob die
    // Oberfläche im Leerlauf ohne unnötige Zuweisungen auskommt.
    public override void _Draw(){
        long start=GC.GetAllocatedBytesForCurrentThread();
        if(Sheet)FaceSheet();else Paint();
        DrawBytes=GC.GetAllocatedBytesForCurrentThread()-start;
        if(App is {Testing:true,V:not null}&&Body!=null)LintFaces();
    }
    void Paint(){
        if(App==null||App.V==null||Body==null)return;
        paper.Clear();hits.Clear();dead.Clear();live.Clear();hints.Clear();clippedAtPointer=valueAtPointer="";BeginFaces();
        if(sheet!=null){
            ShadeWorld();BeginBlock(CentreOffset);ProductView(sheet);EndBlock();HideUnused();HoverTip();DrawCursor();return;
        }
        if(Explaining){
            ShadeWorld();BeginBlock(CentreOffset);GuideSheet();EndBlock();
            HideUnused();GuideTip();DrawCursor();return;
        }
        if(V.Resting){BeginBlock(CentreOffset);Night();EndBlock();HideUnused();return;}
        if(App.Panel is "" or "context"||InPanel){
            Marks();StartMarks();DrawSeatAccess();DrawGardenRun();DrawShopPath();FarmHud();MapLegend();
            float z=HudZoom;
            BeginBlock(new((ScreenSize.X-1600*z)*.5f,ScreenSize.Y-900*z),z);
            Status();PhaseTray();
            EndBlock();
        }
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
            case "mixed":MixedBedPanel();break;
            case "build":BuildPanel();break;
            case "terrain":EarthPanel();break;
            case "garden":GardenPanel();break;
            case "land":PlotPanel();break;
            case "nature":case "staff":case "flock":case "fishery":case "preserves":case "catalog":case "freight":case "flora":case "seedbank":case "farm":case "shop":case "day":case "profiles":case "village":case "ledger":case "help":case "options":
                hits.Clear();dead.Clear();live.Clear();hints.Clear();faces.Clear();clipped.Clear();clippedAtPointer=valueAtPointer="";ShadeWorld();BeginBlock(CentreOffset);
                if(App.Panel=="nature")NatureWindow();
                else if(App.Panel=="graphics")VisualWindow();
                else if(App.Panel=="fishery"&&App.Target is {Kind:"pond" or "lake"} pool)FishingWindow(pool);
                else if(App.Panel=="flock"&&App.Target is {Kind:"coop"} flock)PoultryWindow(flock);
                else if(App.Panel=="preserves"&&App.Target is {Kind:"kitchen"} kitchen)KitchenWindow(kitchen);
                else if(App.Panel=="flora")PlantBook();
                else if(App.Panel=="seedbank")SeedBankWindow();
                else if(App.Panel=="catalog")CatalogWindow();
                else if(App.Panel=="freight")FreightWindow();
                else if(App.Panel=="farm")FarmWindow();
                else if(App.Panel=="staff")StaffWindow();
                else if(App.Panel=="shop")Shop();else if(App.Panel=="profiles")Profiles();else if(App.Panel=="day")Day();
                else if(App.Panel=="village")VillageMarket();else if(App.Panel=="ledger")Ledger();else if(App.Panel=="desk")DeskWindow();else Help();
                if(App.NoteTime>0)WindowToast();
                EndBlock();
                break;
        }
        FinishPanel();HideUnused();LiveMeter();
        if(App.Panel!=""&&!InPanel&&App.Panel!="context"){BeginBlock(CentreOffset);GuideRibbon();EndBlock();}
        else {GuideRibbon();BulletinCard();ObjectReading();SecondaryNavigation();}
        StartPointer();HoverTip();DrawCursor();
    }
    // Feste Texte der Folgezeilen, je Person und Aufgabe einmal gebildet statt in jedem Bild.
    static readonly Vector2[] Cross=[Vector2.Up,Vector2.Down,Vector2.Left,Vector2.Right];
    readonly Dictionary<int,string> followIds=[];
    readonly Dictionary<(string name,string tool),string> followTitles=[];
    string FollowId(int id)=>followIds.TryGetValue(id,out var label)?label:followIds[id]="Folgen "+id;
    string FollowTitle(Agent a,string tool){
        if(followTitles.TryGetValue((a.Name,tool),out var title))return title;
        if(followTitles.Count>64)followTitles.Clear();
        return followTitles[(a.Name,tool)]=a.Name+"   /   "+Valley.Label(tool);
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
