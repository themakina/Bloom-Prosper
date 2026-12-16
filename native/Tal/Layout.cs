using Godot;
using System.Text.Json;
namespace Tal;

public sealed class Desk
{
    public int Size{get;set;}=100;
    public bool ColourAssist{get;set;}
    public bool CompactNav{get;set;}
    public int HudSize{get;set;}=100;
    public int Text{get;set;}=100;
    public int Opacity{get;set;}=100;
    public int Overlay{get;set;}=100;
    public float X{get;set;}=1186;
    public float Y{get;set;}=116;
    public bool Contrast{get;set;}
    public bool Still{get;set;}
    public int Travel{get;set;}=100;
    public int ZoomRate{get;set;}=100;
    public bool FlipX{get;set;}
    public bool FlipY{get;set;}
    public bool FlipZoom{get;set;}
    public bool FastEase{get;set;}
    public bool Pinned{get;set;}
    public bool Quiet{get;set;}
    public int Dock{get;set;}=1;
    public string Favourite{get;set;}="terrain";
    public Dictionary<string,long> Keys{get;set;}=new();
    public void Clamp(){
        HudSize=Math.Clamp(HudSize,80,100);
        Size=Math.Clamp(Size,80,113);Text=Math.Clamp(Text,90,120);
        Opacity=Math.Clamp(Opacity,75,100);Overlay=Math.Clamp(Overlay,20,100);
        Travel=Math.Clamp(Travel,30,180);ZoomRate=Math.Clamp(ZoomRate,25,200);
        Dock=Math.Clamp(Dock,-1,1);Keys??=new();
        if(!float.IsFinite(X+Y)){X=1186;Y=116;}
    }
}

public partial class Main
{
    internal Desk Desk=new();
    int layoutSlot;
    string DeskFile=>Testing?System.IO.Path.Combine(QaDir,"Oberflaeche.cfg"):"user://Oberflaeche.cfg";
    internal void GetDesk(int i){
        layoutSlot=i;
        var cfg=new ConfigFile();
        if(cfg.Load(DeskFile)==Error.Ok){
            try{Desk=JsonSerializer.Deserialize<Desk>(cfg.GetValue("Layout","profil"+i,"{}").AsString())??new();}
            catch(JsonException){Desk=new();}
        }else Desk=new();
        Desk.Clamp();Ui.Unfold();
    }
    internal void PersistDesk(){
        var cfg=new ConfigFile();cfg.Load(DeskFile);
        cfg.SetValue("Layout","aktiv",layoutSlot);
        cfg.SetValue("Layout","profil"+layoutSlot,JsonSerializer.Serialize(Desk));
        if(cfg.Save(DeskFile)!=Error.Ok)Tell("Fensterprofil konnte nicht gespeichert werden.");
    }
    internal int DeskSlot=>layoutSlot;
    internal void InitDesk(){
        var cfg=new ConfigFile();
        if(cfg.Load(DeskFile)==Error.Ok)GetDesk(Math.Clamp(cfg.GetValue("Layout","aktiv",0).AsInt32(),0,1));
    }
}

public partial class Hud
{
    static bool IsSide(string panel)=>panel is "retreat" or "morning" or "hall" or "camera" or "info" or "terrain" or "build" or "garden" or "seeds" or "land" or "zones" or "station" or "find" or "paper" or "inbox" or "jobs" or "route" or "supply" or "waterplan";
    bool side,folded,grab,resize;
    internal bool CameraCaptured=>grab||resize||GetViewport().GuiGetFocusOwner() is Godot.Range range&&range.IsVisibleInTree();
    Rect2 panelRect;
    Vector2 panelOrigin,startDrag,startPanel;
    float panelScale=1,fade=1;
    int startScale,hitStart,deadStart;

    string lastPanel="";
    Desk StylePrefs=>App.Desk;
    internal bool InPanel=>IsSide(App.Panel);
    internal void Unfold(){folded=false;grab=resize=false;lastPanel="";}
    internal Vector2 ToScreen(Vector2 p)=>panelOrigin+(p-new Vector2(Right,116))*panelScale;
    Rect2 Project(Rect2 r)=>new(ToScreen(r.Position),r.Size*panelScale);
    internal void TickUi(float dt){
        if(App.Panel!=lastPanel){folded=false;fade=0;lastPanel=App.Panel;grab=resize=false;}
        fade=StylePrefs.Still?1:Math.Min(1,fade+dt/Botanical.EnterTime);
        AdvanceInk(dt);UpdateHover(dt);LessonTick();
    }
    bool StartPanel(){
        if(!InPanel)return false;
        side=true;hitStart=hits.Count;deadStart=dead.Count;
        var s=StylePrefs;
        panelScale=s.Size*.01f;
        float x=s.Dock==1?ScreenSize.X-26-388*panelScale:s.Dock==-1?24:s.X;
        float y=s.Dock!=0?116:s.Y;
        panelOrigin=new(Math.Clamp(x,10,ScreenSize.X-10-388*panelScale),Math.Clamp(y,102,ScreenSize.Y-130-590*panelScale));
        DrawSetTransform(panelOrigin-new Vector2(Right,116)*panelScale,0,Vector2.One*panelScale);
        if(folded){
            Card(Right,116,388,67,Pine);
            T(PanelTitle(),Left,150,190,20,Milk);
            Button(1410,129,117,41,"Öffnen",()=>folded=false,true);
            Button(1532,129,34,41,"×",()=>App.Open(""),dark:true);
        }
        return folded;
    }
    string PanelTitle()=>App.Panel switch{
        "hall"=>"Fachmarkt","camera"=>"Kamera","station"=>"Regenstation","info"=>App.Target?.Spec.Name??"Auswahl","terrain"=>"Gelände","seeds"=>"Saatgut",
        "nature"=>"Vegetation","retreat"=>"Sitzplatz","morning"=>"Morgenrunde","waterplan"=>"Gießkanne","garden"=>"Garten","build"=>"Bauplanung","find"=>"Suche","inbox"=>"Nachrichten","paper"=>"Der Talbote","jobs"=>"Arbeitsplan","route"=>"Gartenroute",
        "supply"=>"Lager","zones"=>"Zonen",_=>"Grundstück"
    };
    void FinishPanel(){
        if(!side)return;
        if(!folded){
            // Fensterleiste: Halten, Einklappen und Schließen in einer Reihe über dem Titel.
            Button(1472,127,38,32,"–",()=>folded=true,size:21,control:"Einklappen");
            SwitchButton(1396,127,70,32,StylePrefs.Pinned?"Fixiert":"Halten",()=>{
                StylePrefs.Pinned=!StylePrefs.Pinned;App.PersistDesk();
            },StylePrefs.Pinned,size:13,control:"Anheften");
            for(int i=0;i<3;i++)DrawLine(new(Left+i*6,124),new(Left+i*6,130),Fade,2,true);
        }
        if(dead.Count>deadStart){
            panelRect=Project(dead[deadStart]);
            if(!folded){
                var corner=dead[deadStart].End;
                for(int i=6;i<18;i+=5)DrawLine(corner-new Vector2(i+6,6),corner-new Vector2(6,i+6),Fade,1.6f,true);
                if(fade<1)Box(Right,116,388,dead[deadStart].Size.Y,new Color(Ink,(1-fade)*.34f),15);
            }
        }
        for(int i=hitStart;i<hits.Count;i++)hits[i]=(Project(hits[i].rect),hits[i].handler,hits[i].label);
        for(int i=deadStart;i<dead.Count;i++)dead[i]=Project(dead[i]);
        DrawSetTransform(Vector2.Zero,0,Vector2.One);side=false;
    }

    internal bool WindowEvent(InputEvent input){
        if(!InPanel)return false;
        if(input is InputEventMouseMotion move&&(grab||resize)){
            var delta=move.Position-startDrag;
            if(resize)StylePrefs.Size=Math.Clamp(startScale+(int)Math.Round(delta.Y/5.5),80,113);
            else {StylePrefs.X=startPanel.X+delta.X;StylePrefs.Y=startPanel.Y+delta.Y;StylePrefs.Dock=0;}
            QueueRedraw();return true;
        }
        if(input is not InputEventMouseButton m||m.ButtonIndex!=MouseButton.Left)return false;
        if(!m.Pressed){
            if(!grab&&!resize)return false;
            if(grab&&panelOrigin.X<36)StylePrefs.Dock=-1;
            if(grab&&panelOrigin.X+388*panelScale>ScreenSize.X-36)StylePrefs.Dock=1;
            grab=resize=false;App.PersistDesk();return true;
        }
        if(!panelRect.HasPoint(m.Position)||StylePrefs.Pinned||FieldAt(m.Position)||hits.Any(h=>h.rect.HasPoint(m.Position)))return false;
        var local=(m.Position-panelOrigin)/panelScale;
        resize=!folded&&local.X>358&&m.Position.Y>panelRect.End.Y-30*panelScale;
        grab=!resize&&local.Y<88;
        if(grab||resize){startDrag=m.Position;startPanel=panelOrigin;startScale=StylePrefs.Size;return true;}
        return false;
    }
}
