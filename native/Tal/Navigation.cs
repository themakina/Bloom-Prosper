using Godot;
using Bloom;
namespace Tal;

public partial class Hud
{
    string flyout="";
    bool enterList;
    Rect2 navArea,menuArea;
    float menuAge;
    void OpenList(string page){
        enterList=HasCursor&&flyout!=page;
        flyout=flyout==page?"":page;
        menuAge=0;ClearCursor();QueueRedraw();
    }
    void CloseList(){flyout="";enterList=false;menuArea=default;}
    internal bool NavigationEvent(InputEvent input){
        if(input is InputEventMouseButton {Pressed:true} wheel&&
            wheel.ButtonIndex is MouseButton.WheelUp or MouseButton.WheelDown&&ZoomAtlas(wheel))return true;
        if(flyout=="")return false;
        if(input is InputEventKey{Pressed:true,Keycode:Key.Escape}){
            CloseList();ClearCursor();QueueRedraw();return true;
        }
        if(input is not InputEventMouseButton{Pressed:true} m)return false;
        if(m.ButtonIndex==MouseButton.Left&&(navArea.HasPoint(m.Position)||menuArea.HasPoint(m.Position)))return false;
        CloseList();ClearCursor();QueueRedraw();
        // Dismissing a menu on the lawn must never place a building or start a job.
        return m.ButtonIndex!=MouseButton.Left||!Covered(m.Position);
    }
    void Keycap(float cx,float cy,string binding,Color fg){
        if(binding==""){Sign("next",cx,cy,20,fg);return;}
        float w=Math.Clamp(Body.GetStringSize(binding,fontSize:14).X+10,24,57);
        Frame(new(cx+12-w,cy-12,w,24),fg,4);
        T(binding,cx+14-w,cy,w-4,14,fg,true);
    }
    internal void VisitMarket()=>EnterHall();
    internal Key PadKey(InputEventJoypadButton pad)=>pad.ButtonIndex switch{
        JoyButton.B=>Key.Escape,
        JoyButton.Start=>Key.F6,
        JoyButton.DpadLeft or JoyButton.DpadRight or JoyButton.DpadUp or JoyButton.DpadDown when !HasCursor=>Key.F6,
        JoyButton.A=>HasCursor?Key.Enter:Key.F6,
        JoyButton.DpadLeft=>Key.Left,JoyButton.DpadRight=>Key.Right,
        JoyButton.DpadUp=>Key.Up,JoyButton.DpadDown=>Key.Down,_=>Key.None
    };
    void Navigation(){
        bool small=StylePrefs.CompactNav;
        int w=small?75:224;
        Card(18,114,w,338,Pine,21);
        navArea=ScreenRect(new(18,114,w,338));
        void Row(int y,string icon,string label,string key,string id,Action open,bool chosen=false,string? info=null){
            var r=new Rect2(26,y-24,w-16,48);
            var fg=ActionFace(r,id,()=>{CloseList();open();},chosen,flat:true,
                tip:small?label+(key!=""?"   "+key:"")+(info!=null?"   ·   "+info:""):info);
            Sign(icon,small?55:61,y,Botanical.SideSize,fg);
            if(small)return;
            T(label,98,y,key.Length>3?69:88,22,fg,false,true);
            Keycap(210,y,key,fg);
        }
        Row(153,"home","Hof",App.Shortcut("home").ToString(),"Hof  H",App.GoHome,info:"Kamera zum Hof zurückholen.");
        bool map=flyout=="map",more=flyout=="other";
        Row(204,"map","Karte","","Karte",()=>OpenList(map?"":"map"),map||App.Panel=="zones","Übersicht, Kartenebenen und Kameraführung.");
        Row(253,"shop","Markt","⇧"+App.Shortcut("shop"),"Markthalle",()=>EnterHall(),App.Panel=="hall","Fachmarkt besuchen.   Umschalt + "+App.Shortcut("shop"));
        Row(303,"supply","Lager",App.Shortcut("supply").ToString(),"Schnell supply",()=>App.StartMenu("supply"),App.Panel=="supply");
        Row(352,"jobs","Arbeit",App.Shortcut("jobs").ToString(),"Schnell jobs",()=>App.StartMenu("jobs"),App.Panel=="jobs");
        DrawLine(new(38,391),new(w-2,391),Edge,1);
        Row(418,"more","Mehr","","Mehr",()=>OpenList(more?"":"other"),more||App.Tool=="mow","Suche, Nachrichten, Gelände, Rasen und weitere Werkzeuge.");
        int unread=App.News.Count(n=>!n.Read);
        if(unread>0){
            Box(small?61:154,397,27,19,Ochre,9);
            T(unread>99?"99+":unread.ToString(),small?61:154,406,27,13,Ink,true);
        }
    }
    void SecondaryNavigation(){
        if(flyout=="")return;
        menuAge=Math.Min(1,menuAge+elapsed/Botanical.EnterTime);
        float z=HudZoom;
        float x=navArea.End.X/HudZoom+11;
        bool map=flyout=="map";
        int h=map?374:502;
        int top=map?158:180;
        var start=new Vector2(x,top)*z;
        if(InPanel&&panelRect.Intersects(new(start,new Vector2(296,h)*z)))
            start.X=Math.Min(ScreenSize.X-303*z,panelRect.End.X+10);
        BeginBlock(start,z);
        var r=new Rect2(0,0,296,h);
        menuArea=ScreenRect(r);
        Card(0,0,296,h,Pine);
        float y=11;
        void Link(string icon,string title,string id,Action run,bool chosen=false,string key="",string? help=null){
            var tint=ActionFace(new(10,y,276,40),id,()=>{CloseList();run();},chosen,flat:true,tip:help);
            bool favorite=!map&&key!=""&&StylePrefs.Favourite==key;
            Sign(favorite?"star":icon,35,y+20,25,favorite&&!chosen?Ochre:tint);
            T(title,59,y+20,key==""?211:154,18,tint,false,true);
            if(key!="")Keycap(261,y+20,App.Shortcut(key).ToString(),tint);
            y+=44;
        }
        void Layer(string id)=>App.Overlay=App.Overlay==id?"":id;
        if(map){
            Link("map","Übersicht","Übersicht",App.Overview,key:"overview",help:"Zum gesamten Tal herauszoomen.");
            Link("drop","Bodenfeuchte","Wasser",()=>Layer("water"),App.Overlay=="water",help:"Freie Wiese mit den Beeten vergleichen.");
            Link("crop","Reife","Reife",()=>Layer("ready"),App.Overlay=="ready",help:"Reifegrad und Erntereife auf der Karte ablesen.");
            Link("layers","Zonen","Zonen",()=>App.StartMenu("zones"),App.Panel=="zones","zones");
            Link("leaf","Vegetation","Vegetation",()=>OpenNature(),help:"Standort, Licht, Wind und Pflanzen prüfen.");
            Link("pin",S.Village,S.Village,()=>App.Inspect(V.Market.Id,true),help:"Zum Marktplatz springen.");
            Link("people",View.InCloseUp?"Zurück":View.Follow?"Lösen":"Folgen","Figur verfolgen",View.ToggleFollow,View.Follow,"track");
            Link("camera","Kamera","Kameramenü",()=>App.StartMenu("camera"),App.Panel=="camera","camera");
        }else{
            Link("find","Hof durchsuchen","Schnell find",()=>App.StartMenu("find"),App.Panel=="find","find");
            Link("post","Nachrichten","Schnell inbox",()=>App.StartMenu("inbox"),App.Panel=="inbox","inbox");
            Link("unlock","Möglichkeiten","Möglichkeiten",()=>OpenJourney(),App.News.Any(n=>!n.Read&&n.Kind==BulletinKind.Discovery));
            Link("mow","Rasen mähen","Rasen mähen",()=>App.SwitchTool(App.Tool=="mow"?"look":"mow"),App.Tool=="mow",
                help:"Quadrat anklicken oder Fläche ziehen. Mäht nur freien eigenen Rasen. Esc beendet die Auswahl.");
            Link("land","Gelände","Gelände",()=>App.StartMenu("terrain"),App.Tool=="terrain","terrain");
            Link("rain","Regenstation","Regenstation",()=>App.StartMenu("station"),App.Panel=="station","station");
            Link("home","Betrieb","Hofverwaltung",()=>App.Open("farm"),key:"farm");
            Link("people","Personal","Personal",()=>OpenStaff(),App.Panel=="staff","staff",
                "Einstellen, Schichten planen und Hofarbeiten zuteilen.");
            Link("cash","Hofbuch","Hofbuch",()=>App.Open("ledger"),key:"ledger");
            Link("book","Wissen durchsuchen","Wissen suchen",()=>Explain("",4),help:"Werkzeuge und Spielmechaniken nachschlagen.   Strg + K");
            var fav=Main.Actions.FirstOrDefault(a=>a.Id==StylePrefs.Favourite);
            if(fav.Id!=null&&fav.Id is not ("terrain" or "station" or "farm" or "staff" or "ledger" or "find" or "inbox"))Link("star",fav.Title,"Favorit",()=>App.StartMenu(fav.Id),App.Panel==fav.Id,fav.Id);
            else Link("settings","Bedienung","Bedienung",()=>App.Open("desk"),key:"desk");
        }
        if(!StylePrefs.Still&&menuAge<1)Box(0,0,r.Size.X,h,new Color(Ink,.39f*(1-menuAge)),17);
        if(enterList){cursor=firstHit;keyboardMenu=App.Panel;enterList=false;}
        EndBlock();
    }
    void MapLegend(){
        if(App.Overlay is "trial" or "salt"&&App.Tool=="look"){
            BeginBlock(new Vector2(-6,111)*HudZoom,HudZoom);FieldLegend();EndBlock();
        }else if(App.Overlay is "water" or "ready"){
            BeginBlock(Vector2.Zero,HudZoom);
            Card(18,464,261,64,Pine,12);
            T(App.Overlay=="water"?"Bodenfeuchte   ·   0 bis 100 %":"Wachstum   ·   100 % = reif",31,482,235,17,Milk);
            T(App.Overlay=="water"?$"Wiese   ·   {S.Water.OpenGround} %"+(F.Weather=="rain"?"   ·   Regen":""):"Für Einzelwerte näher zoomen",31,507,235,15,Sub);
            EndBlock();
        }
    }
}
