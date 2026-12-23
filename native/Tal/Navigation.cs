using Godot;  // ↳ Importiert Godot
using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Hud  // ↳ Definiert die Klasse Hud
{  // ↳ Beginn von Hud
    string flyout="";  // ↳ Initialisiert flyout mit ""
    bool mapView;  // ↳ Zeigt im Kartenmenü die Kameraführung statt der Ebenen.
    bool enterList;  // ↳ Legt enterList vom Typ bool an
    Rect2 navArea,menuArea;  // ↳ Legt navArea, menuArea vom Typ Rect2 an
    float menuAge;  // ↳ Legt menuAge vom Typ float an
    void OpenList(string page){  // ↳ Definiert die Aktion OpenList
        enterList=HasCursor&&flyout!=page;  // ↳ Setzt enterList auf HasCursor&&flyout!=page
        flyout=flyout==page?"":page;  // ↳ Setzt flyout auf je nach flyout==page entweder "" oder page
        mapView=false;  // ↳ Beim Öffnen bleiben Bodenfeuchte, Reife, Zonen und Vegetation direkt erreichbar.
        menuAge=0;ClearCursor();QueueRedraw();  // ↳ Setzt menuAge auf 0
    }  // ↳ Ende von OpenList
    void CloseList(){flyout="";enterList=false;menuArea=default;}  // ↳ Definiert die Aktion CloseList
    internal bool NavigationEvent(InputEvent input){  // ↳ Definiert NavigationEvent mit Rückgabetyp bool
        if(input is InputEventMouseButton {Pressed:true} wheel&&  // ↳ Liefert true, falls input is InputEventMouseButton…
            wheel.ButtonIndex is MouseButton.WheelUp or MouseButton.WheelDown&&(ZoomAtlas(wheel)||ZoomLand(wheel)))return true;  // ↳ Das Rad zoomt die Minikarte oder über der offenen Landkarte deren Ausschnitt (BP-012.01).
        if(flyout=="")return false;  // ↳ Liefert false, falls flyout==""
        if(input is InputEventKey{Pressed:true,Keycode:Key.Escape}){  // ↳ Führt den Zweig aus, wenn input is InputEventKey{Pressed:true…
            CloseList();ClearCursor();QueueRedraw();return true;  // ↳ Ruft CloseList auf
        }  // ↳ Ende von Bedingung input is InputEventKey{Pressed:t…
        if(input is not InputEventMouseButton{Pressed:true} m)return false;  // ↳ Liefert false, falls input is not InputEventMouseButton{Press…
        if(m.ButtonIndex==MouseButton.Left&&(navArea.HasPoint(m.Position)||menuArea.HasPoint(m.Position)))return false;  // ↳ Liefert false, falls m.ButtonIndex==MouseButton.Left&&…
        CloseList();ClearCursor();QueueRedraw();  // ↳ Ruft CloseList auf
        // Dismissing a menu on the lawn must never place a building or start a job.
        return m.ButtonIndex!=MouseButton.Left||!Covered(m.Position);  // ↳ Liefert m.ButtonIndex!=MouseButton.Left||!Covered…
    }  // ↳ Ende von NavigationEvent
    internal void VisitMarket()=>EnterHall();  // ↳ VisitMarket liefert EnterHall()
    internal Key PadKey(InputEventJoypadButton pad)=>pad.ButtonIndex switch{  // ↳ PadKey liefert den passenden Fall für pad.ButtonIndex
        JoyButton.B=>Key.Escape,  // ↳ Für JoyButton.B gilt Key.Escape
        JoyButton.Start=>Key.F6,  // ↳ Für JoyButton.Start gilt Key.F6
        JoyButton.DpadLeft or JoyButton.DpadRight or JoyButton.DpadUp or JoyButton.DpadDown when !HasCursor=>Key.F6,  // ↳ Für JoyButton.DpadLeft or… gilt Key.F6
        JoyButton.A=>HasCursor?Key.Enter:Key.F6,  // ↳ Für JoyButton.A gilt je nach HasCursor entweder Key.Enter oder Key.F6
        JoyButton.Y when !HasCursor&&!Editing=>App.Shortcut("ego"),  // ↳ Y wechselt wie die Taste der Ego-Ansicht zwischen Hofansicht und Ego-Ansicht (BP-100.08).
        JoyButton.Back when !HasCursor&&!Editing=>App.Shortcut("home"),  // ↳ Zurück führt wie die Taste „Zum eigenen Hof“ zum Hof oder dreht den Blick dorthin (BP-100.08).
        JoyButton.LeftShoulder when !HasCursor&&!Editing=>Key.R,  // ↳ LB dreht wie R den Bauentwurf, eine gerade Strecke oder die Beetvorlage (BP-100.08).
        JoyButton.X when !HasCursor&&!Editing&&App.PadSteps=>Key.Z,  // ↳ X nimmt im Werkzeug, auch im Mähpinsel, wie Strg + Z den letzten Strich oder Punkt zurück, Main setzt dazu Strg (BP-100.08).
        JoyButton.RightStick when !HasCursor&&!Editing&&App.PadSteps=>Key.Y,  // ↳ Der gedrückte rechte Stick stellt wie Strg + Y den zurückgenommenen Strich oder Entwurf wieder her, Main setzt dazu Strg (BP-100.08).
        JoyButton.RightShoulder when !HasCursor&&!Editing=>Key.Enter,  // ↳ RB bestätigt wie Enter einen Entwurf, etwa „Beete anlegen“ oder den Bauplatz, ohne die Leiste zu wählen (BP-100.08).
        JoyButton.DpadLeft=>Key.Left,JoyButton.DpadRight=>Key.Right,  // ↳ Für JoyButton.DpadLeft gilt Key.Left
        JoyButton.DpadUp=>Key.Up,JoyButton.DpadDown=>Key.Down,_=>Key.None  // ↳ Für JoyButton.DpadUp gilt Key.Up
    };  // ↳ Ende von PadKey
    // Seitliche Navigation: Symbol, kurze Beschriftung und leises Kürzel. Der
    // geöffnete Bereich trägt eine getönte Fläche und links eine Messingmarke.
    Action? goHome,openMap,openMarket,openSupply,openJobs,openMore;  // ↳ Legt goHome, openMap, openMarket, openSupply, openJobs, openMore vom Typ Action? an
    void Navigation(){  // ↳ Definiert die Aktion Navigation
        bool small=StylePrefs.CompactNav;  // ↳ Initialisiert small mit StylePrefs.CompactNav
        int w=small?75:224;  // ↳ Initialisiert w mit je nach small entweder 75 oder 224
        Card(18,114,w,338,Pine,Botanical.Sheet);  // ↳ Ruft Card auf
        navArea=ScreenRect(new(18,114,w,338));  // ↳ Setzt navArea auf ScreenRect(new(18,114,w,338))
        void Row(int y,string icon,string label,Key key,string id,Action open,bool chosen=false,bool shift=false,string? info=null){  // ↳ Definiert die lokale Funktion Row
            var fg=Face(FaceRole.Navigation,new(26,y-23,w-16,46),id,open,chosen,tip:small?null:info);  // ↳ Initialisiert fg mit Face(FaceRole.Navigation,new(26,y-23,w-16…
            Sign(icon,small?55:54,y,Botanical.SideSize,fg);  // ↳ Ruft Sign auf
            if(small)return;  // ↳ Beendet den Aufruf, falls small
            T(label,82,y,key==Key.None?96:shift?74:92,20,fg,false,true);  // ↳ Ruft T auf
            Keycap(w+4,y,key==Key.None?"":KeyName(key),fg,shift);  // ↳ Ruft Keycap auf
        }  // ↳ Ende von Row
        goHome??=()=>{CloseList();App.GoHome();};  // ↳ Setzt goHome nur dann auf ()=>{CloseList();App.GoHome(…, wenn der Wert fehlt
        openMap??=()=>{bool open=flyout=="map";CloseList();OpenList(open?"":"map");};  // ↳ Setzt openMap nur dann auf ()=>{bool open=flyout=…, wenn der Wert fehlt
        openMarket??=()=>{CloseList();EnterHall();};  // ↳ Setzt openMarket nur dann auf ()=>{CloseList();EnterHall();}, wenn der Wert fehlt
        openSupply??=()=>{CloseList();App.StartMenu("supply");};  // ↳ Setzt openSupply nur dann auf ()=>{CloseList();App.StartMenu…, wenn der Wert fehlt
        openJobs??=()=>{CloseList();App.StartMenu("jobs");};  // ↳ Setzt openJobs nur dann auf ()=>{CloseList();App.StartMenu…, wenn der Wert fehlt
        openMore??=()=>{bool open=flyout=="other";CloseList();OpenList(open?"":"other");};  // ↳ Setzt openMore nur dann auf ()=>{bool open=flyout=…, wenn der Wert fehlt
        Row(153,"home","Hof",App.Shortcut("home"),"Hof  H",goHome,info:"Kamera zum Hof zurückholen.");  // ↳ Ruft Row auf
        bool map=flyout=="map",more=flyout=="other";  // ↳ Legt map, more vom Typ bool an
        Row(204,"map","Karte",Key.None,"Karte",openMap,map||App.Panel is "zones" or "settlement",info:"Übersicht, Kartenebenen und Kameraführung.");  // ↳ Ruft Row auf
        Row(253,"shop","Markt",App.Shortcut("shop"),"Markthalle",openMarket,App.Panel=="hall",true);  // ↳ Ruft Row auf
        Row(303,"supply","Lager",App.Shortcut("supply"),"Schnell supply",openSupply,App.Panel=="supply");  // ↳ Ruft Row auf
        Row(352,"jobs","Arbeit",App.Shortcut("jobs"),"Schnell jobs",openJobs,App.Panel=="jobs");  // ↳ Ruft Row auf
        DrawLine(new(34,385),new(w+2,385),new Color(Edge,.5f),1);  // ↳ Ruft DrawLine auf
        Row(418,"more","Mehr",Key.None,"Mehr",openMore,more||App.Tool is "mow" or "mowbrush",info:"Suche, Nachrichten, Gelände, Rasen und weitere Werkzeuge.");  // ↳ Ruft Row auf
        int unread=App.News.Count(n=>!n.Read);  // ↳ Initialisiert unread mit App.News.Count(n=>!n.Read)
        if(unread>0)Badge(small?74:166,400,unread);  // ↳ Ruft Badge auf, falls unread>0
    }  // ↳ Ende von Navigation
    void SecondaryNavigation(){  // ↳ Definiert die Aktion SecondaryNavigation
        if(flyout=="")return;  // ↳ Beendet den Aufruf, falls flyout==""
        menuAge=Math.Min(1,menuAge+elapsed/Botanical.EnterTime);  // ↳ Setzt menuAge auf den kleineren Wert aus (1,menuAge+elapsed/Botanical.EnterTime)
        float z=HudZoom;  // ↳ Initialisiert z mit HudZoom
        float x=navArea.End.X/HudZoom+11;  // ↳ Initialisiert x mit navArea.End.X/HudZoom+11
        bool map=flyout=="map";  // ↳ Initialisiert map mit flyout=="map"
        int h=map?374:502;  // ↳ Reiterzeile, vier Einträge je Reiter und drei gemeinsame. Die Schrift der Legende darunter bleibt links frei.
        int top=map?158:180;  // ↳ Initialisiert top mit je nach map entweder 158 oder 180
        var start=new Vector2(x,top)*z;  // ↳ Initialisiert start mit new Vector2(x,top)*z
        if(InPanel&&panelRect.Intersects(new(start,new Vector2(296,h)*z)))  // ↳ Setzt start.X auf den kleineren Wert aus (ScreenSize.X-303*z,panelRect.End.X+10), falls InPanel&&panelRect.Intersects(new(start…
            start.X=Math.Min(ScreenSize.X-303*z,panelRect.End.X+10);  // ↳ Setzt start.X auf den kleineren Wert aus (ScreenSize.X-303*z,panelRect.End.X+10)
        BeginBlock(start,z);  // ↳ Ruft BeginBlock auf
        var r=new Rect2(0,0,296,h);  // ↳ Initialisiert r mit ein neues Objekt vom Typ Rect2
        menuArea=ScreenRect(r);  // ↳ Setzt menuArea auf ScreenRect(r)
        Card(0,0,296,h,Pine);  // ↳ Ruft Card auf
        float y=11;  // ↳ Initialisiert y mit 11
        void Link(string icon,string title,string id,Action run,bool chosen=false,string key="",string? help=null){  // ↳ Definiert die lokale Funktion Link
            var tint=Face(FaceRole.Navigation,new(10,y,276,40),id,()=>{CloseList();run();},chosen,tip:help);  // ↳ Initialisiert tint mit Face(FaceRole.Navigation,new(10,y,276,40)…
            bool favorite=!map&&key!=""&&StylePrefs.Favourite==key;  // ↳ Initialisiert favorite mit !map&&key!=""&&StylePrefs.Favourite==key
            Sign(favorite?"star":icon,34,y+20,24,favorite&&!chosen?Ochre:tint);  // ↳ Ruft Sign auf
            T(title,58,y+20,key==""?212:160,18,tint,false,true);  // ↳ Ruft T auf
            if(key!="")Keycap(280,y+20,KeyName(App.Shortcut(key)),tint);  // ↳ Ruft Keycap auf, falls key!=""
            y+=44;  // ↳ Ergänzt y um 44
        }  // ↳ Ende von Link
        void Layer(string id)=>App.Overlay=App.Overlay==id?"":id;  // ↳ Definiert die lokale Funktion Layer
        if(map){  // ↳ Nur die Karte erhält eine zweite Ansicht. Das Menü „Mehr“ bleibt unverändert.
            void SwitchPage(bool view){mapView=view;ClearCursor();}  // ↳ Ein Mausklick überträgt keinen alten Fokus auf ein neues Ziel.
            TabButton(10,y,135,40,"Ebenen",()=>SwitchPage(false),!mapView,control:"Karte Ebenen",advice:"Bodenfeuchte, Reife, Zonen und Vegetation anzeigen.");  // ↳ Wechselt die Liste ohne Eingriff in die Karte.
            TabButton(151,y,135,40,"Ansicht",()=>SwitchPage(true),mapView,control:"Karte Ansicht",advice:"Das Tal überblicken, zum Dorf springen oder die Kamera führen.");  // ↳ Hält Ortswechsel und Kamera zusammen.
            y+=48;  // ↳ Trennt die Reiter von den vier wählbaren Zielen.
            if(!mapView){  // ↳ Die gewählte Kartenebene bleibt beim Blättern aktiv.
                Link("drop","Bodenfeuchte","Wasser",()=>Layer("water"),App.Overlay=="water",help:"Freie Wiese mit den Beeten vergleichen.");  // ↳ Ruft Link auf
                Link("crop","Reife","Reife",()=>Layer("ready"),App.Overlay=="ready",help:"Reifegrad und Erntereife auf der Karte ablesen.");  // ↳ Ruft Link auf
                Link("layers","Zonen","Zonen",()=>App.StartMenu("zones"),App.Panel=="zones","zones");  // ↳ Ruft Link auf
                Link("leaf","Vegetation","Vegetation",()=>OpenNature(),help:"Standort, Licht, Wind und Pflanzen prüfen.");  // ↳ Ruft Link auf
            }else{  // ↳ Erst die einzelne Aktion verändert den Blick oder öffnet ein Fenster.
                Link("map","Übersicht","Übersicht",App.Overview,key:"overview",help:"Zum gesamten Tal herauszoomen.");  // ↳ Ruft Link auf
                Link("pin",S.Village,S.Village,()=>App.Inspect(V.Market.Id,true),help:"Zum Marktplatz springen.");  // ↳ Ruft Link auf
                Link("people",View.InCloseUp?"Zurück":View.Follow?"Lösen":"Folgen","Figur verfolgen",View.ToggleFollow,View.Follow,"track",  // ↳ Ruft Link auf
                    View.InCloseUp?"Aus der Nahansicht zur Hofansicht zurückkehren.":View.Follow?"Die Kamera löst sich von deiner Figur.":"Die Kamera folgt deiner Figur.");  // ↳ Erklärung passend zur Beschriftung (BP-105.06).
                Link("camera","Kamera","Kameramenü",()=>App.StartMenu("camera"),App.Panel=="camera","camera",  // ↳ Ruft Link auf
                    "Drehen, Neigung und Verfolgerkamera einstellen.");  // ↳ Eigene Erklärung statt des Hinweises zur Auswahl (BP-105.06).
            }  // ↳ Ende der Kartenansicht.
            Link("map","Landkarte","Landkarte",()=>OpenLandMap(),App.Panel=="karte",help:"Gebiete rings um den Hof erkunden. Was du noch nicht kennst, liegt im Nebel.");  // ↳ Auf beiden Reitern erreichbar (BP-012.01).
            Link("shop","Fachmarkt zeigen","Fachmarkt zeigen",()=>View.ShelfView(V.Hall.Entrance),help:"Zum Eingang schauen, ohne die Figur zu bewegen.");  // ↳ Der Kartensprung ist auch mit der Tastatur erreichbar.
            Link("home","Ortsentwicklung","Ortsentwicklung",OpenSettlement,App.Panel=="settlement",help:"Wohnplätze ausweisen, die Nachfrage prüfen und Nachbarn besuchen.");  // ↳ Beide Kartenreiter führen ins Marktviertel.
        }else{  // ↳ Ende von Bedingung map
            Link("find","Hof durchsuchen","Schnell find",()=>App.StartMenu("find"),App.Panel=="find","find");  // ↳ Ruft Link auf
            Link("post","Nachrichten","Schnell inbox",()=>App.StartMenu("inbox"),App.Panel=="inbox","inbox");  // ↳ Ruft Link auf
            // Ungelesene Entdeckungen sind kein gewählter Bereich. Sie bitten um Aufmerksamkeit.
            if(App.News.Any(n=>!n.Read&&n.Kind==BulletinKind.Discovery))Attend("Möglichkeiten");  // ↳ Ruft Attend mit "Möglichkeiten" auf, falls App.News.Any(n=>!n.Read&&n.Kind=…
            Link("unlock","Möglichkeiten","Möglichkeiten",()=>OpenJourney());  // ↳ Ruft Link auf
            Link("mow","Rasen mähen","Rasen mähen",()=>App.SwitchTool(App.Tool is "mow" or "mowbrush"?"look":"mowbrush"),App.Tool is "mow" or "mowbrush",  // ↳ Ruft Link auf.
                help:"Linke Taste halten und malen. Größe mit Strg + Rad ändern. Erst Jetzt mähen startet die Arbeit.");  // ↳ Legt den Eintrag help fest.
            Link("land","Gelände","Gelände",()=>App.StartMenu("terrain"),App.Tool=="terrain","terrain",  // ↳ Ruft Link auf
                "Boden anheben, abtragen, einebnen oder glätten. Die Vorschau bleibt unverbindlich.");  // ↳ Eigene Erklärung statt des Hinweises zur Auswahl (BP-105.06).
            Link("rain","Regenstation","Regenstation",()=>App.StartMenu("station"),App.Panel=="station","station");  // ↳ Ruft Link auf
            Link("home","Betrieb","Hofverwaltung",()=>App.Open("farm"),key:"farm",help:"Hof verwalten, Fläche erweitern und Personal einteilen.");  // ↳ Wie „Betrieb“ in der Kopfzeile (BP-105.06).
            Link("people","Personal","Personal",()=>OpenStaff(),App.Panel=="staff","staff",  // ↳ Ruft Link auf
                "Einstellen, Schichten planen und Hofarbeiten zuteilen.");  // ↳ Übergibt "Einstellen, Schichten planen und…
            Link("cash","Hofbuch","Hofbuch",()=>App.Open("ledger"),key:"ledger",help:"Einnahmen und Ausgaben nachlesen. Guthaben ist kein Gewinn.");  // ↳ Wie die Kasse in der Kopfzeile (BP-105.06).
            Link("book","Wissen durchsuchen","Wissen suchen",()=>Explain("",4),help:"Werkzeuge und Spielmechaniken nachschlagen.   Strg + K");  // ↳ Ruft Link auf
            var fav=Main.Actions.FirstOrDefault(a=>a.Id==StylePrefs.Favourite);  // ↳ Initialisiert fav mit den ersten Treffer oder den Standardwert aus Main.Actions
            if(fav.Id!=null&&fav.Id is not ("terrain" or "station" or "farm" or "staff" or "ledger" or "find" or "inbox"))Link("star",fav.Title,"Favorit",()=>App.StartMenu(fav.Id),App.Panel==fav.Id,fav.Id);  // ↳ Ruft Link auf, falls fav.Id!=null&&fav.Id is not ("terrain"…
            else Link("settings","Bedienung","Bedienung",()=>App.Open("desk"),key:"desk",help:"Darstellung, Fenster und Tasten an dich anpassen.");  // ↳ Eigene Erklärung statt des Hinweises zur Auswahl (BP-105.06).
        }  // ↳ Ende von Alternativzweig
        if(!StylePrefs.Still&&menuAge<1)Box(0,0,r.Size.X,h,new Color(Ink,.39f*(1-menuAge)),17);  // ↳ Ruft Box auf, falls !StylePrefs.Still&&menuAge<1
        if(enterList){cursor=firstHit+(map&&mapView?1:0);keyboardMenu=App.Panel;enterList=false;}  // ↳ Bei Tastatureingabe den gewählten Reiter oder den ersten Eintrag von „Mehr“ fokussieren.
        EndBlock();  // ↳ Ruft EndBlock auf
    }  // ↳ Ende von SecondaryNavigation
    void MapLegend(){  // ↳ Definiert die Aktion MapLegend
        if(App.Overlay is "trial" or "salt"&&App.Tool=="look"){  // ↳ Führt den Zweig aus, wenn App.Overlay is "trial" or "salt"&&App…
            BeginBlock(new Vector2(-6,111)*HudZoom,HudZoom);FieldLegend();EndBlock();  // ↳ Ruft BeginBlock auf
        }else if(App.Overlay is "water" or "ready"){  // ↳ Ende von Bedingung App.Overlay is "trial" or…
            BeginBlock(Vector2.Zero,HudZoom);  // ↳ Ruft BeginBlock auf
            bool signs=App.Tool=="look",water=App.Overlay=="water";  // ↳ Die Zeichenerklärung gilt nur für die schaltbaren Ebenen der Auswahlansicht.
            Card(18,464,261,signs?94:64,Pine,12);  // ↳ Lässt die bisherigen beiden Messzeilen an ihrem Ort.
            if(signs){  // ↳ Erklärt jede Form unmittelbar in der Legende.
                BedIcons(new(!water,false,water,false),water,31,536,Milk);  // ↳ Korb oder Tropfen.
                T(water?"Trocken":"Erntereif",55,536,86,15,Milk);  // ↳ Die Bedeutung hängt nicht von der Farbe ab.
                BedIcons(new(false,!water,false,water),water,145,536,Milk);  // ↳ Verzweigung oder Wellen.
                T(water?"Staunässe":"Kreuzung",169,536,101,15,Milk);  // ↳ Die Kreuzung kann neben dem Erntezeichen stehen.
            }  // ↳ Ende der Erklärungen zur aktiven Ebene.
            T(App.Overlay=="water"?"Bodenfeuchte   ·   0 bis 100 %":"Wachstum   ·   100 % = reif",31,482,235,17,Milk);  // ↳ Ruft T auf
            T(App.Overlay=="water"?$"Wiese   ·   {S.Water.OpenGround} %"+(F.Weather=="rain"?"   ·   Regen":""):"Für Einzelwerte näher zoomen",31,507,235,15,Sub);  // ↳ Ruft T auf
            EndBlock();  // ↳ Ruft EndBlock auf
        }  // ↳ Ende von Bedingung App.Overlay is "water" or…
    }  // ↳ Ende von MapLegend
}  // ↳ Ende von Hud
