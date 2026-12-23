using Godot;  // ↳ Importiert Godot
using System.Text.Json;  // ↳ Importiert System.Text.Json
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public sealed class Desk  // ↳ Definiert die Klasse Desk
{  // ↳ Beginn von Desk
    public int Size{get;set;}=100;  // ↳ Definiert die Eigenschaft Size vom Typ int
    public bool ColourAssist{get;set;}  // ↳ Definiert die Eigenschaft ColourAssist vom Typ bool
    public bool DetailedJobs{get;set;}  // ↳ Für jedes Bedienprofil die ausführliche Arbeitsliste getrennt merken.
    public bool CompactNav{get;set;}  // ↳ Definiert die Eigenschaft CompactNav vom Typ bool
    public int HudSize{get;set;}=100;  // ↳ Definiert die Eigenschaft HudSize vom Typ int
    public int Text{get;set;}=100;  // ↳ Definiert die Eigenschaft Text vom Typ int
    public int Opacity{get;set;}=100;  // ↳ Definiert die Eigenschaft Opacity vom Typ int
    public int Overlay{get;set;}=100;  // ↳ Definiert die Eigenschaft Overlay vom Typ int
    public float X{get;set;}=1186;  // ↳ Definiert die Eigenschaft X vom Typ float
    public float Y{get;set;}=116;  // ↳ Definiert die Eigenschaft Y vom Typ float
    public bool Contrast{get;set;}  // ↳ Definiert die Eigenschaft Contrast vom Typ bool
    public bool Still{get;set;}  // ↳ Definiert die Eigenschaft Still vom Typ bool
    public int Travel{get;set;}=100;  // ↳ Definiert die Eigenschaft Travel vom Typ int
    public int ZoomRate{get;set;}=100;  // ↳ Definiert die Eigenschaft ZoomRate vom Typ int
    public bool FlipX{get;set;}  // ↳ Definiert die Eigenschaft FlipX vom Typ bool
    public bool FlipY{get;set;}  // ↳ Definiert die Eigenschaft FlipY vom Typ bool
    public bool FlipZoom{get;set;}  // ↳ Definiert die Eigenschaft FlipZoom vom Typ bool
    public bool FastEase{get;set;}  // ↳ Definiert die Eigenschaft FastEase vom Typ bool
    public bool EgoMouse{get;set;}=true;  // ↳ Mausblick mit Fadenkreuz in der Ego-Ansicht (BP-100.04), ältere Profile ohne Eintrag schalten ihn ein.
    public int PadRate{get;set;}=100;  // ↳ Stick-Tempo des rechten Sticks in Prozent (BP-100.08), ältere Profile ohne Eintrag gelten mit 100.
    public bool Pinned{get;set;}  // ↳ Definiert die Eigenschaft Pinned vom Typ bool
    public bool Quiet{get;set;}  // ↳ Definiert die Eigenschaft Quiet vom Typ bool
    public int Dock{get;set;}=1;  // ↳ Definiert die Eigenschaft Dock vom Typ int
    public string Favourite{get;set;}="terrain";  // ↳ Definiert die Eigenschaft Favourite vom Typ string
    public Dictionary<string,long> Keys{get;set;}=new();  // ↳ Definiert die Eigenschaft Keys vom Typ Dictionary<string,long>
    public int RowDensity{get;set;}  // ↳ Wählt für neue Reihensaaten dieses Profils die normale Dichte, wenn kein Wert gespeichert ist.
    public Dictionary<string,int> SeedOverrides{get;set;}=new();  // ↳ Speichert nur ausdrücklich abweichend gewählte Kulturen.
    public int SeedDensity(string crop)=>SeedOverrides.GetValueOrDefault(crop,RowDensity);  // ↳ Eine persönliche Kulturvorgabe hat Vorrang vor der gemeinsamen Einstellung.
    public const int PadSlow=50,PadFast=200;  // ↳ Grenzen des Stick-Tempos in Prozent, gleich für Regler und geladene Profile.
    public void Clamp(){  // ↳ Definiert die Aktion Clamp
        if(RowDensity is < -1 or >1)RowDensity=0;  // ↳ Ungültige Profildaten führen zur normalen Aussaat.
        SeedOverrides=(SeedOverrides??new()).Where(p=>p.Value is >=-1 and <=1&&Valley.Content.Crop(p.Key)).ToDictionary();  // ↳ Übernimmt nur vorhandene Kulturen und zulässige Reihenmuster.
        HudSize=Math.Clamp(HudSize,80,100);  // ↳ Setzt HudSize auf den begrenzten Wert aus (HudSize,80,100)
        Size=Math.Clamp(Size,80,113);Text=Math.Clamp(Text,90,120);  // ↳ Setzt Size auf den begrenzten Wert aus (Size,80,113)
        Opacity=Math.Clamp(Opacity,75,100);Overlay=Math.Clamp(Overlay,20,100);  // ↳ Setzt Opacity auf den begrenzten Wert aus (Opacity,75,100)
        Travel=Math.Clamp(Travel,30,180);ZoomRate=Math.Clamp(ZoomRate,25,200);  // ↳ Setzt Travel auf den begrenzten Wert aus (Travel,30,180)
        PadRate=Math.Clamp(PadRate,PadSlow,PadFast);  // ↳ Stick-Tempo nur im Bereich des Reglers.
        Dock=Math.Clamp(Dock,-1,1);Keys??=new();  // ↳ Setzt Dock auf den begrenzten Wert aus (Dock,-1,1)
        if(!float.IsFinite(X+Y)){X=1186;Y=116;}  // ↳ Führt den Zweig aus, wenn !float.IsFinite(X+Y)
    }  // ↳ Ende von Clamp
}  // ↳ Ende von Desk

public partial class Main  // ↳ Definiert die Klasse Main
{  // ↳ Beginn von Main
    internal Desk Desk=new();  // ↳ Initialisiert Desk mit eine neue Instanz mit ()
    int layoutSlot;  // ↳ Legt layoutSlot vom Typ int an
    string DeskFile=>Testing?System.IO.Path.Combine(QaDir,"Oberflaeche.cfg"):"user://Oberflaeche.cfg";  // ↳ DeskFile liefert je nach Testing entweder System.IO.Path… oder "user://Oberflaec…
    internal void GetDesk(int i){  // ↳ Definiert die Aktion GetDesk
        layoutSlot=i;  // ↳ Setzt layoutSlot auf i
        var cfg=new ConfigFile();  // ↳ Initialisiert cfg mit ein neues Objekt vom Typ ConfigFile
        if(cfg.Load(DeskFile)==Error.Ok){  // ↳ Führt den Zweig aus, wenn cfg.Load(DeskFile)==Error.Ok
            try{Desk=JsonSerializer.Deserialize<Desk>(cfg.GetValue("Layout","profil"+i,"{}").AsString())??new();}  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
            catch(JsonException){Desk=new();}  // ↳ Behandelt JsonException
        }else Desk=new();  // ↳ Ende von Bedingung cfg.Load(DeskFile)==Error.Ok
        Desk.Clamp();Ui.Unfold();  // ↳ Ruft Desk.Clamp auf
    }  // ↳ Ende von GetDesk
    internal void PersistDesk(){  // ↳ Definiert die Aktion PersistDesk
        var cfg=new ConfigFile();cfg.Load(DeskFile);  // ↳ Initialisiert cfg mit ein neues Objekt vom Typ ConfigFile
        cfg.SetValue("Layout","aktiv",layoutSlot);  // ↳ Ruft cfg.SetValue auf
        cfg.SetValue("Layout","profil"+layoutSlot,JsonSerializer.Serialize(Desk));  // ↳ Ruft cfg.SetValue auf
        if(cfg.Save(DeskFile)!=Error.Ok)Tell("Fensterprofil konnte nicht gespeichert werden.");  // ↳ Ruft Tell auf, falls cfg.Save(DeskFile)!=Error.Ok
    }  // ↳ Ende von PersistDesk
    internal int DeskSlot=>layoutSlot;  // ↳ DeskSlot liefert layoutSlot
    internal void InitDesk(){  // ↳ Definiert die Aktion InitDesk
        var cfg=new ConfigFile();  // ↳ Initialisiert cfg mit ein neues Objekt vom Typ ConfigFile
        if(cfg.Load(DeskFile)==Error.Ok)GetDesk(Math.Clamp(cfg.GetValue("Layout","aktiv",0).AsInt32(),0,1));  // ↳ Ruft GetDesk auf, falls cfg.Load(DeskFile)==Error.Ok
    }  // ↳ Ende von InitDesk
}  // ↳ Ende von Main

public partial class Hud  // ↳ Definiert die Klasse Hud
{  // ↳ Beginn von Hud
    internal static bool IsSide(string panel)=>panel is "retreat" or "morning" or "hall" or "camera" or "info" or "terrain" or Main.HouseTool or "build" or "garden" or "seeds" or "land" or "zones" or "station" or "find" or "paper" or "sky" or "rain" or "hose" or "umland" or "soil" or "friends" or "boerse" or "rivals" or "story" or "events" or "projekt" or FestTasks.Tool or "inbox" or "jobs" or "route" or "supply" or "waterplan" or "settlement" or "mixed"; // ↳ Seitenfenster neben dem Hof mit Kopf- und Werkzeugleiste, Lage und Größe nach den Einstellungen, auch die Mischkultur und das Fenster „Beim Fest mitmachen“ (BP-088.06). Für das Gamepad: Daneben klickt A am Fadenkreuz in die Welt (BP-100.08).
    bool side,folded,grab,resize;  // ↳ Legt side, folded, grab, resize vom Typ bool an
    internal bool CameraCaptured=>grab||resize||GetViewport().GuiGetFocusOwner() is Godot.Range range&&range.IsVisibleInTree();  // ↳ CameraCaptured liefert grab||resize||GetViewport()…
    Rect2 panelRect;  // ↳ Legt panelRect vom Typ Rect2 an
    Vector2 panelOrigin,startDrag,startPanel;  // ↳ Legt panelOrigin, startDrag, startPanel vom Typ Vector2 an
    float panelScale=1,fade=1;  // ↳ Legt panelScale, fade vom Typ float an
    int startScale,hitStart,deadStart;  // ↳ Legt startScale, hitStart, deadStart vom Typ int an

    string lastPanel="";  // ↳ Initialisiert lastPanel mit ""
    Desk StylePrefs=>App.Desk;  // ↳ StylePrefs liefert App.Desk
    internal bool InPanel=>IsSide(App.Panel);  // ↳ InPanel liefert IsSide(App.Panel)
    internal void Unfold(){jobOverview=false;jobPage=0;folded=false;grab=resize=false;lastPanel="";}  // ↳ Bei jedem Öffnen die erste Arbeitsseite und das gespeicherte Profil verwenden.
    internal Vector2 ToScreen(Vector2 p)=>panelOrigin+(p-new Vector2(Right,116))*panelScale;  // ↳ ToScreen liefert panelOrigin+(p-new Vector2(Right,116)…
    Rect2 Project(Rect2 r)=>new(ToScreen(r.Position),r.Size*panelScale);  // ↳ Project liefert eine neue Instanz mit (ToScreen(r.Position),r.Size*panelScale)
    internal void TickUi(float dt){  // ↳ Definiert die Aktion TickUi
        if(App.Panel!=lastPanel){folded=false;fade=0;lastPanel=App.Panel;grab=resize=false;}  // ↳ Führt den Zweig aus, wenn App.Panel!=lastPanel
        fade=StylePrefs.Still?1:Math.Min(1,fade+dt/Botanical.EnterTime);  // ↳ Setzt fade auf je nach StylePrefs.Still entweder 1 oder Math.Min(1,fade…
        AdvanceInk(dt);UpdateHover(dt);LessonTick();  // ↳ Ruft AdvanceInk mit dt auf
    }  // ↳ Ende von TickUi
    void PositionPanel(int height){  // ↳ Richtet Anzeige und Trefferflächen an der tatsächlichen Fensterhöhe aus.
        var s=StylePrefs;  // ↳ Initialisiert s mit StylePrefs
        float bottom=App.Panel=="garden"&&StartGuided?154:130;  // ↳ Im Lernweg muss unter dem Beetfenster auch der goldene Wegweiser über der Leiste bleiben.
        panelScale=Math.Min(s.Size*.01f,(ScreenSize.Y-102-bottom)/height);  // ↳ Die Kopfzeile belegt weitere 102 Pixel.
        float x=s.Dock==1?ScreenSize.X-26-388*panelScale:s.Dock==-1?24:s.X;  // ↳ Initialisiert x mit je nach s.Dock==1 entweder ScreenSize… oder s.Dock==-1?24:s.X
        float y=s.Dock!=0?116:s.Y;  // ↳ Initialisiert y mit je nach s.Dock!=0 entweder 116 oder s.Y
        panelOrigin=new(Math.Clamp(x,10,ScreenSize.X-10-388*panelScale),Math.Clamp(y,102,Math.Max(102,ScreenSize.Y-bottom-height*panelScale)));  // ↳ Hält den Platz für die Leiste auch bei frei verschobenem Fenster ein.
        DrawSetTransform(panelOrigin-new Vector2(Right,116)*panelScale,0,Vector2.One*panelScale);  // ↳ Ruft DrawSetTransform auf
    }  // ↳ Ende der Platzierung des Seitenfensters.
    bool StartPanel(){  // ↳ Definiert StartPanel mit Rückgabetyp bool
        if(!InPanel)return false;  // ↳ Liefert false, falls !InPanel
        side=true;hitStart=hits.Count;deadStart=dead.Count;paneInk=inked.Count;paneFace=faces.Count;panePaper=paper.Count;  // ↳ Ab hier zählen Treffer, Sperrflächen, Beschriftungen, Flächen und Kästen zum Seitenfenster.
        strayMarks=0;  // ↳ Ab hier zählen auch Umrisse, die das Fenster selbst auf den Boden zeichnet.
        PositionPanel(590);  // ↳ Die Standardhöhe hält den bisherigen Rand zur Werkzeugleiste frei.
        if(folded){  // ↳ Führt den Zweig aus, wenn folded
            Card(Right,116,388,67,Pine);  // ↳ Ruft Card auf
            T(PanelTitle(),Left,150,190,20,Milk);  // ↳ Ruft T auf
            Button(1410,129,117,41,"Öffnen",()=>folded=false,true);  // ↳ Bietet „Öffnen“ als Aktion an
            Button(1532,129,34,41,"×",()=>App.Open(""),dark:true);  // ↳ Bietet „×“ als Aktion an
        }  // ↳ Ende von Bedingung folded
        return folded;  // ↳ Liefert folded
    }  // ↳ Ende von StartPanel
    string PanelTitle()=>App.Panel switch{  // ↳ PanelTitle liefert den passenden Fall für App.Panel
        "hall"=>"Fachmarkt","camera"=>"Kamera","station"=>"Regenstation","info"=>App.Target?.Spec.Name??"Auswahl","terrain"=>"Gelände",Main.HouseTool=>"Hausbau","seeds"=>"Saatgut",  // ↳ Für "hall" gilt "Fachmarkt"
        "nature"=>"Vegetation","retreat"=>"Sitzplatz","morning"=>"Morgenrunde","waterplan"=>"Gießkanne","garden"=>"Garten","build"=>"Bauplanung","find"=>"Suche","inbox"=>"Nachrichten","paper"=>"Der Talbote","jobs"=>"Arbeitsplan","route"=>"Gartenroute",  // ↳ Für "nature" gilt "Vegetation"
        "supply"=>"Lager","zones"=>"Zonen","settlement"=>"Ortsentwicklung","sky"=>"Wetterstation","story"=>"Talgeschichte","boerse"=>"Börse im Tal","events"=>"Dorfkalender","projekt"=>"Dorfprojekt",FestTasks.Tool=>"Beim Fest mitmachen","friends"=>"Freunde im Dorf","rivals"=>"Nachbarhöfe am Markt","rain"=>"Regenmesser","hose"=>"Schlauchwagen","umland"=>"Umland","soil"=>"Bodenarten","mixed"=>"Mischkultur",_=>"Grundstück"  // ↳ Titel des eingeklappten Seitenfensters, für die Mischkultur „Mischkultur“ und für die Festaufgaben „Beim Fest mitmachen“ statt des Ersatztitels „Grundstück“.
    };  // ↳ Ende von PanelTitle
    void FinishPanel(){  // ↳ Definiert die Aktion FinishPanel
        if(!side)return;  // ↳ Beendet den Aufruf, falls !side
        if(!folded){  // ↳ Führt den Zweig aus, wenn !folded
            // Fensterleiste: Halten, Einklappen und Schließen in einer Reihe über dem Titel.
            Button(1472,127,38,32,"–",()=>folded=true,size:21,control:"Einklappen");  // ↳ Bietet „–“ als Aktion an
            SwitchButton(1396,127,70,32,StylePrefs.Pinned?"Fixiert":"Halten",()=>{  // ↳ Ruft SwitchButton auf
                StylePrefs.Pinned=!StylePrefs.Pinned;App.PersistDesk();  // ↳ Setzt StylePrefs.Pinned auf !StylePrefs.Pinned
            },StylePrefs.Pinned,size:13,control:"Anheften");  // ↳ Ende von anonyme Funktion
            for(int i=0;i<3;i++)DrawLine(new(Left+i*6,124),new(Left+i*6,130),Fade,2,true);  // ↳ Wiederholt den Schritt, solange i<3
        }  // ↳ Ende von Bedingung !folded
        if(dead.Count>deadStart){  // ↳ Führt den Zweig aus, wenn dead.Count>deadStart
            panelRect=Project(dead[deadStart]);  // ↳ Setzt panelRect auf Project(dead[deadStart])
            if(!folded){  // ↳ Führt den Zweig aus, wenn !folded
                if(App.Testing)paneFloor=PaneFloor();  // ↳ Nur Proben messen den Boden des offenen Fensters, vor Griffecke und Einblendung (BP-105.05).
                var corner=dead[deadStart].End;  // ↳ Initialisiert corner mit dead[deadStart].End
                for(int i=6;i<18;i+=5)DrawLine(corner-new Vector2(i+6,6),corner-new Vector2(6,i+6),Fade,1.6f,true);  // ↳ Wiederholt den Schritt, solange i<18
                if(fade<1)Box(Right,116,388,dead[deadStart].Size.Y,new Color(Ink,(1-fade)*.34f),15);  // ↳ Ruft Box auf, falls fade<1
            }  // ↳ Ende von Bedingung !folded
        }  // ↳ Ende von Bedingung dead.Count>deadStart
        for(int i=hitStart;i<hits.Count;i++)hits[i]=(Project(hits[i].rect),hits[i].handler,hits[i].label);  // ↳ Wiederholt den Schritt, solange i<hits.Count
        for(int i=deadStart;i<dead.Count;i++)dead[i]=Project(dead[i]);  // ↳ Wiederholt den Schritt, solange i<dead.Count
        DrawSetTransform(Vector2.Zero,0,Vector2.One);side=false;  // ↳ Ruft DrawSetTransform auf
    }  // ↳ Ende von FinishPanel

    internal bool WindowEvent(InputEvent input){  // ↳ Definiert WindowEvent mit Rückgabetyp bool
        if(TitleEvent(input))return true;  // ↳ Enter und Esc führen vom Titelbild ins Spiel (BP-006.03).
        if(!InPanel)return false;  // ↳ Liefert false, falls !InPanel
        if(input is InputEventMouseMotion move&&(grab||resize)){  // ↳ Führt den Zweig aus, wenn input is InputEventMouseMotion move&&…
            var delta=move.Position-startDrag;  // ↳ Initialisiert delta mit move.Position-startDrag
            if(resize)StylePrefs.Size=Math.Clamp(startScale+(int)Math.Round(delta.Y/5.5),80,113);  // ↳ Setzt StylePrefs.Size auf den begrenzten Wert aus (startScale+(int)Math.Round(delta.Y/5.5)…, falls resize
            else {StylePrefs.X=startPanel.X+delta.X;StylePrefs.Y=startPanel.Y+delta.Y;StylePrefs.Dock=0;}  // ↳ Führt den Alternativzweig aus
            QueueRedraw();return true;  // ↳ Ruft QueueRedraw auf
        }  // ↳ Ende von Bedingung input is InputEventMouseMotion…
        if(input is not InputEventMouseButton m||m.ButtonIndex!=MouseButton.Left)return false;  // ↳ Liefert false, falls input is not InputEventMouseButton m||m…
        if(!m.Pressed){  // ↳ Führt den Zweig aus, wenn !m.Pressed
            if(!grab&&!resize)return false;  // ↳ Liefert false, falls !grab&&!resize
            if(grab&&panelOrigin.X<36)StylePrefs.Dock=-1;  // ↳ Setzt StylePrefs.Dock auf -1, falls grab&&panelOrigin.X<36
            if(grab&&panelOrigin.X+388*panelScale>ScreenSize.X-36)StylePrefs.Dock=1;  // ↳ Setzt StylePrefs.Dock auf 1, falls grab&&panelOrigin.X+388*panelScale>Scree…
            grab=resize=false;App.PersistDesk();return true;  // ↳ Setzt grab auf resize=false
        }  // ↳ Ende von Bedingung !m.Pressed
        if(!panelRect.HasPoint(m.Position)||StylePrefs.Pinned||FieldAt(m.Position)||hits.Any(h=>h.rect.HasPoint(m.Position)))return false;  // ↳ Liefert false, falls !panelRect.HasPoint(m.Position…
        var local=(m.Position-panelOrigin)/panelScale;  // ↳ Initialisiert local mit (m.Position-panelOrigin)/panelScale
        resize=!folded&&local.X>358&&m.Position.Y>panelRect.End.Y-30*panelScale;  // ↳ Setzt resize auf !folded&&local.X>358&&m.Position…
        grab=!resize&&local.Y<88;  // ↳ Setzt grab auf !resize&&local.Y<88
        if(grab||resize){startDrag=m.Position;startPanel=panelOrigin;startScale=StylePrefs.Size;return true;}  // ↳ Führt den Zweig aus, wenn grab||resize
        return false;  // ↳ Liefert false
    }  // ↳ Ende von WindowEvent
}  // ↳ Ende von Hud
