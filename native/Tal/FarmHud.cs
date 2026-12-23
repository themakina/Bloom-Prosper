using Godot;  // ↳ Importiert Godot
using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Hud  // ↳ Definiert die Klasse Hud
{  // ↳ Beginn von Hud
    // Edge-anchored blocks share one transform for paint, pointer and keyboard focus.
    void FarmHud(){  // ↳ Definiert die Aktion FarmHud
        float z=HudZoom;  // ↳ Initialisiert z mit HudZoom
        var size=ScreenSize;  // ↳ Initialisiert size mit ScreenSize
        BeginBlock(new((size.X-1600*z)*.5f,0),z);  // ↳ Ruft BeginBlock auf
        Header();  // ↳ Ruft Header auf
        EndBlock();  // ↳ Ruft EndBlock auf
        BeginBlock(new((size.X-1600*z)*.5f,size.Y-900*z),z);  // ↳ Ruft BeginBlock auf
        Dock();  // ↳ Ruft Dock auf
        EndBlock();  // ↳ Ruft EndBlock auf
        BeginBlock(new(0,size.Y-900*z),z);  // ↳ Ruft BeginBlock auf
        HelpCorner();  // ↳ Ruft HelpCorner auf
        EndBlock();  // ↳ Ruft EndBlock auf
        BeginBlock(new(size.X-1600*z,size.Y-900*z),z);  // ↳ Ruft BeginBlock auf
        atlas=default;  // ↳ Setzt atlas auf default
        if(!InPanel||StylePrefs.Dock==-1||folded||ScreenSize.Y-260*z>Math.Max(StylePrefs.Y,116)+590*StylePrefs.Size*.01f)Mini();  // ↳ Ruft Mini auf, falls !InPanel||StylePrefs.Dock=…
        EndBlock();  // ↳ Ruft EndBlock auf
        BeginBlock(new(InPanel&&StylePrefs.Dock==-1?35+388*StylePrefs.Size*.01f:0,0),z);  // ↳ Ruft BeginBlock auf
        Navigation();  // ↳ Ruft Navigation auf
        EndBlock();  // ↳ Ruft EndBlock auf
    }  // ↳ Ende von FarmHud

    // Die Leisten stehen in jedem Bild. Ihre Befehle und Texte entstehen deshalb
    // einmal und werden nur bei geändertem Wert neu gebildet.
    // Spalten der Kopfleiste für Kasse, Vorrat, Gießkanne und Brunnen (BP-105.06). Titel und Wert beginnen HeadInset Punkte hinter dem
    // Spaltenstrich, rechts bleiben HeadPad frei. So stehen Beträge wie „35.467,45 €“ oder „99.999,99 €“, jede dreistellige Belegung des
    // Vorrats und jeder Füllstand von Kanne und Brunnen in 22 Punkten. Früher stand nur der Brunnen sicher in voller Größe, Kasse, Vorrat
    // und Kanne schrumpften bei üblichen Werten auf 17 bis 19 Punkte. Der erste Strich steht wie die übrigen fünf Punkte hinter der Fläche davor.
    internal static readonly int[] HeadColumns=[399,580,741,911,1040];  // ↳ Spaltenstriche von links nach rechts, der letzte vor dem Wetter.
    internal const int HeadInset=53,HeadPad=3;  // ↳ Zeichen mit der Mitte 29 Punkte hinter dem Strich, Titel und Wert ab 53 Punkten.
    internal static int HeadRoom(int i)=>HeadColumns[i+1]-HeadColumns[i]-HeadInset-HeadPad;  // ↳ Breite für Titel und Wert der Spalte i.
    internal static string StockText(int stock,int room)=>$"{stock} / {room}";  // ↳ Belegung und Plätze des Vorrats.
    internal static string CanText(decimal can,int litres)=>$"{Measures.Number(can,Unit.Litre)} / {litres} l";  // ↳ Füllstand der Gießkanne.
    static readonly string[] InfoIds=["Info 0","Info 1","Info 2","Info 3"],SpeedIds=["II","1×","2×","4×"];  // ↳ Legt InfoIds, SpeedIds vom Typ string[] an
    static readonly int[] ToolGroup=[0,1,1,2,2,2,2,3,3,3];  // ↳ Initialisiert ToolGroup mit [0,1,1,2,2,2,2,3,3,3]
    static readonly string?[] ToolKeys=[null,null,null,null,null,null,null,"build","land","shop"];  // ↳ Initialisiert ToolKeys mit [null,null,null,null,null,null,null…
    Action[]? toolRuns,speedRuns,infoRuns;  // ↳ Legt toolRuns, speedRuns, infoRuns vom Typ Action[]? an
    Action? flipNav,openFarm,openSaves,openStation,openDay,openHelp,openMenu;  // ↳ Legt flipNav, openFarm, openSaves, openStation, openDay, openHelp, openMenu vom Typ Action? an
    Key farmKey=Key.None;  // ↳ Initialisiert farmKey mit Key.None
    string farmId="";  // ↳ Initialisiert farmId mit ""
    static string Held<K>(ref (K key,string? text) slot,K key,Func<K,string> make) where K:IEquatable<K>{  // ↳ Definiert Held mit Rückgabetyp string
        if(slot.text==null||!slot.key.Equals(key))slot=(key,make(key));  // ↳ Setzt slot auf (key,make(key)), falls slot.text==null||!slot.key.Equals(key)
        return slot.text!;  // ↳ Liefert slot.text!
    }  // ↳ Ende von Held
    (decimal,string?) moneyText,wellText;  // ↳ Legt moneyText, wellText vom Typ (decimal,string?) an
    ((decimal,int),string?) canText;  // ↳ Legt canText vom Typ ((decimal,int),string?) an
    ((int,int),string?) stockText,stampText;  // ↳ Legt stockText, stampText vom Typ ((int,int),string?) an
    (int,string?) areaText,clockText;  // ↳ Legt areaText, clockText vom Typ (int,string?) an
    void Header(){  // ↳ Definiert die Aktion Header
        Card(18,21,1564,78,Pine,Botanical.Sheet);  // ↳ Ruft Card auf
        void Rule(float x)=>DrawLine(new(x,37),new(x,82),new Color(Edge,.55f),1);  // ↳ Definiert die lokale Funktion Rule
        flipNav??=()=>{StylePrefs.CompactNav=!StylePrefs.CompactNav;App.PersistDesk();};  // ↳ Setzt flipNav nur dann auf ()=>{StylePrefs.CompactNav…, wenn der Wert fehlt
        Face(FaceRole.Flat,new(26,30,72,60),"Navigation",flipNav,  // ↳ Ruft Face auf
            tip:StylePrefs.CompactNav?"Navigation mit Beschriftungen einblenden.":"Nur die Symbole der Navigation anzeigen.");  // ↳ Übergibt StylePrefs.CompactNav?"Navigation mit…
        Sign("leaf",63,60,50,Mint);  // ↳ Ruft Sign auf
        var key=App.Shortcut("farm");  // ↳ Initialisiert key mit App.Shortcut("farm")
        if(key!=farmKey||farmId==""){farmKey=key;farmId="Betrieb   "+KeyName(key);}  // ↳ Neue Beschriftung nur bei geänderter Taste, mit dem Zeichen der Tastenübersicht (BP-105.07).
        openFarm??=()=>App.Open("farm");  // ↳ Setzt openFarm nur dann auf ()=>App.Open("farm"), wenn der Wert fehlt
        Face(FaceRole.Flat,new(101,28,234,64),farmId,openFarm);  // ↳ Ruft Face auf
        int owned=0;  // ↳ Initialisiert owned mit 0
        foreach(var plot in S.Land)if(plot.Owner==0)owned++;  // ↳ Verarbeitet jedes plot aus S.Land
        T(Held(ref areaText,ParcelArea*owned,static a=>"Mein Hof   ·   "+AreaText(a)),105,46,229,24,Milk,false,true);  // ↳ Ruft T auf
        if(stampText.Item2==null||stampText.Item1!=(F.Day,F.Year)){stampText=((F.Day,F.Year),$"{F.Stamp}   ·   Tag {F.Day}");}  // ↳ Führt den Zweig aus, wenn stampText.Item2==null||stampText.Item1!=…
        T(stampText.Item2!,105,73,229,16,Sub,false,true);  // ↳ Ruft T auf
        openSaves??=()=>App.Open("profiles");  // ↳ Setzt openSaves nur dann auf ()=>App.Open("profiles"), wenn der Wert fehlt
        Face(FaceRole.Flat,new(339,32,55,56),"Spielstände",openSaves,tip:"Stand sichern, Hof laden oder neues Spiel beginnen.   F2");  // ↳ Ruft Face auf
        Sign("save",367,60,30,Milk);  // ↳ Ruft Sign auf

        var water=S.Water;  // ↳ Initialisiert water mit S.Water
        infoRuns??=[()=>App.Open("ledger"),()=>App.Open("supply"),()=>App.Inspect(V.Well.Id,false),()=>App.Inspect(V.Well.Id,false)];  // ↳ Setzt infoRuns nur dann auf [()=>App.Open("ledger"),()…, wenn der Wert fehlt
        void Value(int i,int start,int end,string icon,string title,string text){  // ↳ Definiert die lokale Funktion Value
            Rule(start);  // ↳ Ruft Rule mit start auf
            Face(FaceRole.Flat,new(start+5,28,end-start-10,63),InfoIds[i],infoRuns![i]);  // ↳ Ruft Face auf
            Sign(icon,start+29,60,i==2?38:34,Mint);  // ↳ Zeichen der Spalte, das der Kanne etwas größer.
            T(title,start+HeadInset,44,end-start-HeadInset-HeadPad,15,Sub);  // ↳ Titel über dem Wert.
            T(text,start+HeadInset,68,end-start-HeadInset-HeadPad,22,Milk,false,true);  // ↳ Wert in 22 Punkten, kleiner nur bei sehr großen Zahlen.
        }  // ↳ Ende von Value
        Value(0,HeadColumns[0],HeadColumns[1],"cash","Kasse",Held(ref moneyText,F.Money,static m=>Euro.Show(m)));  // ↳ Kasse, neu gebildet nur bei geändertem Betrag.
        Value(1,HeadColumns[1],HeadColumns[2],"box","Vorrat",Held(ref stockText,(V.Stock,V.Capacity),static k=>StockText(k.Item1,k.Item2)));  // ↳ Belegung und Plätze des Vorrats.
        Value(2,HeadColumns[2],HeadColumns[3],"water","Gießkanne",Held(ref canText,(water.Can,water.LitresPerCan),static k=>CanText(k.Item1,k.Item2)));  // ↳ Wasser in der Gießkanne.
        Box(HeadColumns[2]+HeadInset,81,82,5,new Color(Ink,.8f),2);  // ↳ Leiste für den Füllstand unter dem Wert der Kanne.
        Box(HeadColumns[2]+HeadInset,81,82*Math.Clamp((float)water.Can/water.LitresPerCan,0,1),5,StylePrefs.ColourAssist?Ice:new("75d1ab"),2);  // ↳ Füllung nach dem Wasser in der Kanne, mit Farbhilfe in Eisblau.
        Value(3,HeadColumns[3],HeadColumns[4],"well","Brunnen",Held(ref wellText,water.Well,static w=>Litres(w)));  // ↳ Wasser im Brunnen.
        Rule(HeadColumns[4]);  // ↳ Strich vor dem Wetter.
        openStation??=()=>App.StartMenu("station");  // ↳ Setzt openStation nur dann auf ()=>App.StartMenu("station"), wenn der Wert fehlt
        Face(FaceRole.Flat,new(1048,31,66,57),"Wetter",openStation);  // ↳ Ruft Face auf
        SkyIcon(new(1085,60));  // ↳ Ruft SkyIcon mit new(1085,60) auf
        openDay??=()=>App.Open("day");  // ↳ Setzt openDay nur dann auf ()=>App.Open("day"), wenn der Wert fehlt
        Face(FaceRole.Flat,new(1115,32,84,55),"Uhrzeit",openDay,tip:"Tagesablauf und Ruhezeit planen.");  // ↳ Ruft Face auf
        T(Held(ref clockText,(int)F.Minutes,static m=>$"{m/60:00}:{m%60:00}"),1115,60,82,27,Milk,false,true);  // ↳ Ruft T auf
        speedRuns??=[()=>App.SpeedMode(0),()=>App.SpeedMode(1),()=>App.SpeedMode(2),()=>App.SpeedMode(4)];  // ↳ Setzt speedRuns nur dann auf [()=>App.SpeedMode(0),()=>App…, wenn der Wert fehlt
        var stop=App.Panel switch{"morning"=>"Schließe zuerst die Morgenrunde.","route"=>"Beende zuerst die Routenplanung.",_=>null};  // ↳ Initialisiert stop mit den passenden Fall für App.Panel
        for(int i=0;i<4;i++){  // ↳ Wiederholt den Schritt, solange i<4
            int speed=i==0?0:1<<(i-1);  // ↳ Initialisiert speed mit je nach i==0 entweder 0 oder 1<<(i-1)
            int x=1207+49*i;  // ↳ Initialisiert x mit 1207+49*i
            bool chosen=speed==0?App.Frozen:!App.Frozen&&App.Speed==speed;  // ↳ Initialisiert chosen mit je nach speed==0 entweder App.Frozen oder !App.Frozen&&App…
            // Tempo ist eine Wahl aus vier Stufen: Messingrahmen und Marke statt Hauptfarbe.
            var fg=Face(FaceRole.Option,new(x,39,42,42),SpeedIds[i],speedRuns[i],chosen,stop==null,stop);  // ↳ Initialisiert fg mit Face(FaceRole.Option,new(x,39,42,42)…
            if(i==0)Sign("pause",x+21,59,19,fg);  // ↳ Ruft Sign auf, falls i==0
            else WriteSized(display,SpeedIds[i],x+3,59,36,20,fg,HorizontalAlignment.Center,true);  // ↳ Führt den Alternativzweig aus
        }  // ↳ Ende von Zählschleife
        Rule(1410);  // ↳ Ruft Rule mit 1410 auf
        Face(FaceRole.Secondary,new(1421,37,147,46),"Ausruhen",openDay);  // ↳ Ruft Face auf
        Sign("moon",1446,60,28,Milk);  // ↳ Ruft Sign auf
        T("Ausruhen",1466,60,94,19,Milk,true,true);  // ↳ Zeichnet den Text „Ausruhen“
    }  // ↳ Ende von Header
    // Werkzeugleiste: zehn Werkzeuge in vier Gruppen. Das gewählte Werkzeug trägt
    // die goldene Platte, hebt sich um vier Punkt und zeigt eine Marke. Es ist
    // eine dauerhafte Auswahl und keine Haupthandlung.
    internal const float DockTop=782,DockHeight=100;  // ↳ Legt DockTop, DockHeight vom Typ float an
    void Dock(){  // ↳ Definiert die Aktion Dock
        Card(237,DockTop,1127,DockHeight,Pine,Botanical.Sheet);  // ↳ Ruft Card auf
        toolRuns??=[..Tools.Select(tool=>(Action)(()=>{if(tool=="sow"&&App.Panel!="seeds")App.Density=App.Desk.SeedDensity(App.Crop);App.SwitchTool(tool);}))];  // ↳ Setzt toolRuns nur dann auf [..Tools.Select(tool=>(Action)…, wenn der Wert fehlt
        float x=252;  // ↳ Initialisiert x mit 252
        for(int i=0;i<Tools.Length;i++){  // ↳ Wiederholt den Schritt, solange i<Tools.Length
            string tool=Tools[i];  // ↳ Initialisiert tool mit Tools[i]
            if(i>0&&ToolGroup[i]!=ToolGroup[i-1]){  // ↳ Führt den Zweig aus, wenn i>0&&ToolGroup[i]!=ToolGroup[i-1]
                DrawLine(new(x+10,DockTop+20),new(x+10,DockTop+DockHeight-20),new Color(Edge,.5f),1);x+=20;  // ↳ Ruft DrawLine auf
            }  // ↳ Ende von Bedingung i>0&&ToolGroup[i]!=ToolGroup[i-1…
            bool active=App.Panel=="shop"?tool=="shop":App.Tool==tool||tool=="build"&&App.Tool is "terrain" or Main.HouseTool;  // ↳ Bauen bleibt auch bei Erdarbeiten und im Hausbau markiert, im Handel nur der Handel.
            float lift=active?4:0;  // ↳ Initialisiert lift mit je nach active entweder 4 oder 0
            var fg=Face(FaceRole.Tool,new(x,DockTop+8-lift,100,DockHeight-16+lift),Captions[i],toolRuns[i],active);  // ↳ Initialisiert fg mit Face(FaceRole.Tool,new(x,DockTop+8-lift…
            float cx=x+50;  // ↳ Initialisiert cx mit x+50
            Sign(tool,cx,DockTop+39-lift,Botanical.ToolSize,fg);  // ↳ Ruft Sign auf
            T(Captions[i],x+3,DockTop+73-lift*.5f,94,18,fg,true,true);  // ↳ Ruft T auf
            if(ToolKeys[i] is {} id)Keycap(x+96,DockTop+22-lift,KeyName(App.Shortcut(id)),fg);  // ↳ Ruft Keycap auf, falls ToolKeys[i] is {} id
            x+=104;  // ↳ Ergänzt x um 104
        }  // ↳ Ende von Zählschleife
    }  // ↳ Ende von Dock
    internal string Bound(string id)=>KeyName(App.Shortcut(id));  // ↳ Name der belegten Taste für Hinweise, wie in der Tastenübersicht (BP-105.07).
    internal static string KeyName(Key key)=>key switch{  // ↳ Zeichen der Taste. Die Anleitungen nutzen es über Explanation.Keys (BP-105.07).
        Key.Pageup=>"Bild↑",Key.Pagedown=>"Bild↓",Key.Up=>"↑",Key.Down=>"↓",Key.Left=>"←",Key.Right=>"→",  // ↳ Für Key.Pageup gilt "Bild↑"
        Key.Home=>"Pos1",Key.End=>"Ende",Key.KpAdd=>"Num +",Key.KpSubtract=>"Num −",_=>key.ToString()  // ↳ Pos1, Ende und Nummernblock mit deutschem Namen, Buchstaben und F4 wie bisher (BP-105.07).
    };  // ↳ Ende von KeyName
    void HelpCorner(){  // ↳ Definiert die Aktion HelpCorner
        Card(22,DockTop+3,169,DockHeight-6,Pine,Botanical.Sheet);  // ↳ Ruft Card auf
        DrawLine(new(40,832),new(174,832),new Color(Edge,.5f),1);  // ↳ Ruft DrawLine auf
        openHelp??=()=>Explain();  // ↳ Setzt openHelp nur dann auf ()=>Explain(), wenn der Wert fehlt
        openMenu??=()=>App.Open("options");  // ↳ Setzt openMenu nur dann auf ()=>App.Open("options"), wenn der Wert fehlt
        void Entry(int y,string icon,string label,Action run,string key,string tip){  // ↳ Definiert die lokale Funktion Entry
            var fg=Face(FaceRole.Flat,new(29,y-20,155,40),label,run,tip:tip);  // ↳ Initialisiert fg mit Face(FaceRole.Flat,new(29,y-20,155,40)…
            Sign(icon,56,y,26,fg);  // ↳ Ruft Sign auf
            T(label,80,y,62,19,fg,false,true);  // ↳ Ruft T auf
            Keycap(178,y,key,fg);  // ↳ Ruft Keycap auf
        }  // ↳ Ende von Entry
        Entry(809,"help","Hilfe",openHelp,"F1","Zum aktuellen Thema oder zur Funktionssuche.   F1   ·   Strg + K");  // ↳ Ruft Entry auf
        Entry(855,"settings","Menü",openMenu,"Esc","Spielmenü, Grafik und persönliche Einstellungen.   Esc");  // ↳ Ruft Entry auf
    }  // ↳ Ende von HelpCorner
    // Hinweise mit laufenden Werten entstehen erst, wenn sie gezeigt werden.
    string? HudTip(string id){  // ↳ Definiert HudTip mit Rückgabetyp string?
        if(id==farmId)return "Hof verwalten, Fläche erweitern und Personal einteilen.   "+Bound("farm");  // ↳ Hinweis zur Schaltfläche „Betrieb“ mit der belegten Taste (BP-105.07).
        if(StylePrefs.CompactNav)switch(id){  // ↳ Führt den Zweig aus, wenn StylePrefs.CompactNav
            case "Hof  H":return "Hof   "+Bound("home")+"   ·   Kamera zum Hof zurückholen.";  // ↳ Hinweis der schmalen Navigation mit der belegten Taste (BP-105.07).
            case "Karte":return "Karte   ·   Übersicht, Kartenebenen und Kameraführung.";  // ↳ Behandelt den Wert "Karte"
            case "Markthalle":return "Markt   Umschalt + "+Bound("shop")+"   ·   Zu Fuß zum Fachmarkt. Korb und Wagen kosten vor Ort nichts.";  // ↳ Hinweis zum Markt mit der belegten Taste (BP-105.07).
            case "Schnell supply":return "Lager   "+Bound("supply")+"   ·   Freie und reservierte Ware samt Haltbarkeit.";  // ↳ Hinweis zum Lager mit der belegten Taste (BP-105.07).
            case "Schnell jobs":return "Arbeit   "+Bound("jobs")+"   ·   Arbeiten verfolgen und Gartenroute planen.";  // ↳ Hinweis zum Arbeitsplan mit der belegten Taste (BP-105.07).
            case "Mehr":return "Mehr   ·   Suche, Nachrichten, Gelände, Rasen und weitere Werkzeuge.";  // ↳ Behandelt den Wert "Mehr"
        }  // ↳ Ende von Fallunterscheidung für id
        return id switch{  // ↳ Liefert den passenden Fall für id
            "Wetter"=>$"{Valley.Content.Weather[F.Weather]}   ·   Wiese {S.Water.OpenGround} % Feuchte. Regenstation und Bewässerung prüfen.   {Bound("station")}",  // ↳ Wetter, Wiesenfeuchte und die belegte Taste der Regenstation (BP-105.07).
            "Auswahl"=>"Hofobjekte anklicken und prüfen. Rechtsklick öffnet die Aktionen am Objekt.",  // ↳ Für "Auswahl" gilt "Hofobjekte anklicken und prüfen.…
            "Jäten"=>"Verunkrautete Beete markieren. Unkraut bremst das Wachstum.",  // ↳ Für "Jäten" gilt "Verunkrautete Beete markieren. Unkraut…
            "Land"=>"Grundstücke ansehen und den Hof erweitern.   "+Bound("land"),  // ↳ Hinweis zu den Grundstücken mit der belegten Taste (BP-105.07).
            _=>null  // ↳ Für _ gilt null
        };  // ↳ Ende von HudTip
    }  // ↳ Ende von HudTip

    // Angaben an den Gartenwerkzeugen: wofür, Kosten, Wirkung, Bedarf, Sperre und Ausweg
    // mit den Werten des Spielstands, auch bei Teilgaben. Sie entstehen erst mit dem
    // sichtbaren Hinweis und gelten eine halbe Sekunde. Die Leiste weist dafür nichts zu.
    (Valley? world,string id,int tick) gardenKey;  // ↳ Legt gardenKey vom Typ (Valley? world,string id,int tick) an
    ActionBrief? gardenBrief;  // ↳ Legt gardenBrief vom Typ ActionBrief? an
    ActionBrief? ToolBrief(string id,Vector2 point){  // ↳ Definiert ToolBrief mit Rückgabetyp ActionBrief?
        bool tool=false;  // ↳ Initialisiert tool mit false
        foreach(var f in faces)if(f.Role==FaceRole.Tool&&f.Id==id&&f.Bounds.HasPoint(point)){tool=true;break;}  // ↳ Verarbeitet jedes f aus faces
        if(!tool)return null;  // ↳ Liefert null, falls !tool
        var key=((Valley?)V,id,(int)(clock*2));  // ↳ Initialisiert key mit ((Valley?)V,id,(int)(clock*2))
        if(gardenKey!=key){gardenKey=key;gardenBrief=GardenBrief(id);}  // ↳ Führt den Zweig aus, wenn gardenKey!=key
        return gardenBrief;  // ↳ Liefert gardenBrief
    }  // ↳ Ende von ToolBrief
    internal ActionBrief? GardenBrief(string id)=>id switch{  // ↳ GardenBrief liefert den passenden Fall für id
        "Beete"=>BedBrief(),"Saatgut"=>SowBrief(),"Gießen"=>WaterBrief(),  // ↳ Für "Beete" gilt BedBrief()
        "Jäten"=>WeedBrief(),"Düngen"=>FeedBrief(),"Ernten"=>HarvestBrief(),  // ↳ Für "Jäten" gilt WeedBrief()
        "Bauen"=>BuildBrief(),"Land"=>LandBrief(),"Handel"=>TradeBrief(),_=>null  // ↳ Für "Bauen" gilt BuildBrief()
    };  // ↳ Ende von GardenBrief
    static string Many(int n,string one,string many)=>n==1?"1 "+one:n+" "+many;  // ↳ Many liefert je nach n==1 entweder "1 "+one oder n+" "+many
    // Grundzeit eines Arbeitsgangs wie in der Hilfe: ohne Wege und ohne Werkzeugbonus.
    static string Minutes(string tool)=>(Valley.Duration(tool)*Valley.ClockRate).ToString("0.#",System.Globalization.CultureInfo.GetCultureInfo("de-DE"))+" Spielminuten";  // ↳ Minutes liefert (Valley.Duration(tool)*Valley.ClockRate)…
    bool Queued(int id,string tool){  // ↳ Definiert Queued mit Rückgabetyp bool
        foreach(var j in V.Player.Jobs)if(j.Id==id&&j.Tool==tool)return true;  // ↳ Verarbeitet jedes j aus V.Player.Jobs
        return false;  // ↳ Liefert false
    }  // ↳ Ende von Queued
    ActionBrief BedBrief(){  // ↳ Definiert BedBrief mit Rückgabetyp ActionBrief
        int empty=0;  // ↳ Initialisiert empty mit 0
        foreach(var t in F.Tiles)if(t.Crop==""&&!Queued(t.Id,"sow"))empty++;  // ↳ Verarbeitet jedes t aus F.Tiles
        return new(  // ↳ Liefert eine neue Instanz mit ( For:F.Tiles.Count==0?"Eigene Wiese ·…
            For:F.Tiles.Count==0?"Eigene Wiese · noch kein Beet":$"Eigene Wiese · {Many(F.Tiles.Count,"Beet","Beete")} angelegt, {empty} davon frei",  // ↳ Übergibt F.Tiles.Count==0?"Eigene Wiese · noch kein…
            Cost:Minutes("hoe")+" Handarbeit je Beet · kein Geld",  // ↳ Übergibt Minutes("hoe")+" Handarbeit je Beet · kein…
            Effect:"Male dein Beet auf die Wiese. Erst „Beete anlegen“ startet die Arbeit.",  // ↳ Legt den Eintrag Effect fest.
            Needs:"Eigene, ebene und freie Fläche");  // ↳ Übergibt "Eigene, ebene und freie Fläche"
    }  // ↳ Ende von BedBrief
    // Der Saatbedarf rechnet wie das Fenster „Saatbedarf“: freie, bezahlte und eingepackte Portionen.
    ActionBrief? SowBrief(){  // ↳ Definiert SowBrief mit Rückgabetyp ActionBrief?
        if(!Valley.Content.Crop(App.Crop)||!Planting.Valid(App.Density))return null;  // ↳ Liefert null, falls !Valley.Content.Crop(App.Crop…
        var crop=Valley.Content.Goods[App.Crop];  // ↳ Initialisiert crop mit Valley.Content.Goods[App.Crop]
        var d=V.PlanOpenSeed(App.Crop,App.Density);  // ↳ Rechnet alle freien Bereiche einschließlich Teilflächen und Aufträgen des Personals.
        int open=d.OpenBeds, fits=d.Fits;  // ↳ Zählt nur lückenlos in Bereichsfolge gedeckte Flächen.
        bool smaller=open>0&&fits==0&&d.Free>=d.Minimum;  // ↳ Eine kleinere Fläche bleibt von Hand wählbar.
        string? way=null;  // ↳ Nennt nur einen tatsächlich passenden nächsten Schritt.
        if(open==0)way="Mit „Beete“ ein Beet anlegen"+(F.Tiles.Any(t=>t.Ready)?" oder ein reifes Beet ernten.":".");  // ↳ Eine belegte Fläche erzeugt keinen Einkaufsvorschlag.
        else if(fits<open){  // ↳ Trennt den freien Bestand vom fehlenden Einkauf.
            int buy=d.Missing-d.Uncovered;  // ↳ Zählt nur zusätzlich erhältliche Portionen.
            way=d.Missing==0?d.Ordered>0?"Die bezahlte Saat abholen. Erst am Hof ist sie nutzbar.":  // ↳ Offene Fracht muss zuerst zum Hof.
                d.Basket>0?"Die Saat im Wagen am Fachmarkt bezahlen.":"Im Fachmarkt „Vorbestellungen“ prüfen.":  // ↳ Nennt den Reiter der noch unbezahlten Saat.
                App.Crop=="radish"&&!F.DailySeed&&d.Missing<=2?"Im „Handel“ heute 2 Radieschensamen gratis abholen.":  // ↳ Bei vollständiger Deckung ist keine weitere Saat nötig.
                buy>0?$"„Handel“ → Fachmarkt: {Many(d.Basket+buy,"Portion","Portionen")} für {Euro.Show(d.Price)}"+  // ↳ Verknüpft die Teilausdrücke mit >
                    (F.Money<d.Price?$" · es fehlen {Euro.Show(d.Price-F.Money)}":d.Uncovered>0?$" · {d.Uncovered} nicht im Regal":"")+".":  // ↳ Vervollständigt die Zuweisung an way
                "Diese Saat ist im Fachmarkt ausverkauft. Eine andere Kultur wählen.";  // ↳ Vervollständigt die Zuweisung an way
        }  // ↳ Ende von Bedingung fits<open
        return new(  // ↳ Liefert eine neue Instanz mit ( For:open==0?"Freie Beete · keins…
            For:open==0?"Freie Beete · keins frei":$"Freie Beete · {open} frei",  // ↳ Übergibt open==0?"Freie Beete · keins frei":$"Freie…
            Cost:open==0?null:$"{Many(d.Required,"Portion","Portionen")} insgesamt · {Minutes("sow")} Grundzeit je Beet",  // ↳ Zeigt den gerundeten Gesamtbedarf statt einer pauschalen Beetgröße.
            Effect:smaller?$"Kleineres Beet mit {Many(d.Minimum,"Portion","Portionen")} einzeln wählen.":  // ↳ Ändert die Reihenfolge der Aussaat nicht.
                fits==0?null:fits<open?$"Teilgabe · {fits} von {open} in Beetfolge, danach {d.NextNeed} nötig.":"Erst der Arbeitsgang verbraucht die Saat.",  // ↳ Der nächste Bereich benötigt die angezeigte Gesamtmenge.
            Needs:$"{crop.Name} · {d.Free} frei"+(d.Ordered>0?$" · {d.Ordered} bezahlt":"")+(d.Basket>0?$" · {d.Basket} im Wagen":"")+(d.Preordered>0?$" · {d.Preordered} vorbestellt":""),  // ↳ Trennt die vier Bestände.
            Block:open==0?"Kein freies Beet.":fits==0&&!smaller?$"Zu wenig Saatgut. Mindestens {Many(d.Minimum,"Portion","Portionen")} nötig.":null,  // ↳ Sperrt nur, wenn selbst der kleinste Bereich nicht gedeckt ist.
            Way:way);  // ↳ Übergibt way
    }  // ↳ Ende von SowBrief
    // Gießen nimmt die eingestellte Menge oder das Feuchteziel des Werkzeugs.
    ActionBrief WaterBrief(){  // ↳ Definiert WaterBrief mit Rückgabetyp ActionBrief
        var w=S.Water;  // ↳ Initialisiert w mit S.Water
        decimal? dose=App.IrrigationLitres;  // ↳ Initialisiert dose mit App.IrrigationLitres
        int? goal=dose==null?App.IrrigationGoal:null;  // ↳ Initialisiert goal mit je nach dose==null entweder App.IrrigationGoa… oder null
        int dry=0;decimal need=0;  // ↳ Initialisiert dry mit 0
        foreach(var t in F.Tiles){  // ↳ Verarbeitet jedes t aus F.Tiles
            if(t.Crop==""||Queued(t.Id,"water")||V.Game.Wet(t)||w.Need(t)==0)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls t.Crop==""||Queued(t.Id,"water")||V.Game…
            dry++;need+=w.Required(t,goal,dose);  // ↳ Erhöht dry um eins
        }  // ↳ Ende von Schleife über F.Tiles
        decimal stock=w.Can+w.Well;  // ↳ Initialisiert stock mit w.Can+w.Well
        // In einer Trockenperiode füllt sich der Brunnen am Morgen nur bis zu seiner Ergiebigkeit.
        var spell=S.Dry is {Rule:>0,Yield:<100} s?s:null;  // ↳ Initialisiert spell mit je nach S.Dry is {Rule:>0… entweder s oder null
        string? way=dry==0||stock>=need?null:spell==null?$"„Ausruhen“ bringt dich zum Morgen. Dann stehen wieder {w.WellCapacity} l im Brunnen.":  // ↳ Initialisiert way mit je nach dry==0||stock>=need entweder null oder spell==null?$"„Au…
            $"„Ausruhen“ bringt am Morgen zurzeit {spell.Well} l."+(V.WaterOffer(1).Ok?" Sofort hilft „Brunnen → Wasserlieferung“.":"");  // ↳ Verknüpft die Teilausdrücke mit +
        return new(  // ↳ Liefert eine neue Instanz mit ( For:dry==0?"Beete mit Wasserbedarf ·…
            For:dry==0?"Beete mit Wasserbedarf · keins":$"Beete mit Wasserbedarf · {dry}, zusammen {Litres(need)}",  // ↳ Übergibt dry==0?"Beete mit Wasserbedarf ·…
            Cost:Minutes("water")+" je Beet · Wasser aus Kanne und Brunnen, kein Geld",  // ↳ Übergibt Minutes("water")+" je Beet · Wasser aus…
            Effect:dry==0?F.Weather=="rain"?"Der Regen versorgt die Beete unter freiem Himmel.":"Alle Beete sind versorgt.":  // ↳ Übergibt dry==0?F.Weather=="rain"?"Der Regen…
                stock>=need?V.Hose!=null&&!V.HoseFrozen?"Deckt den Bedarf. Nahe Beete füllt der Schlauch.":"Deckt den Bedarf. Die Kanne wird am Brunnen nachgefüllt.":stock>0?$"Teilgabe · {Litres(stock)} von {Litres(need)}":null,  // ↳ Mit Schlauchwagen füllt die Figur nahe Beete am Beet (BP-042.09).
            Needs:$"Kanne {Litres(w.Can)} · Brunnen {Litres(w.Well)}",  // ↳ Übergibt $"Kanne {Litres(w.Can)} · Brunnen {Litres…
            Block:dry>0&&stock==0?"Kanne und Brunnen sind leer.":null,  // ↳ Übergibt dry>0&&stock==0?"Kanne und Brunnen sind…
            Way:way);  // ↳ Übergibt way
    }  // ↳ Ende von WaterBrief
    ActionBrief WeedBrief(){  // ↳ Definiert WeedBrief mit Rückgabetyp ActionBrief
        int weedy=0;  // ↳ Initialisiert weedy mit 0
        foreach(var t in F.Tiles)if(t.Weed&&!Queued(t.Id,"weed"))weedy++;  // ↳ Verarbeitet jedes t aus F.Tiles
        return new(  // ↳ Liefert eine neue Instanz mit ( For:weedy==0?"Beete mit Unkraut ·…
            For:weedy==0?"Beete mit Unkraut · keins":$"Beete mit Unkraut · {weedy}",  // ↳ Übergibt weedy==0?"Beete mit Unkraut ·…
            Cost:Minutes("weed")+" Handarbeit je Beet · kein Material",  // ↳ Übergibt Minutes("weed")+" Handarbeit je Beet ·…
            Effect:F.Options.Weeds?"Unkraut bremst das Wachstum. Die Kultur bleibt stehen.":"Unkraut ist in diesem Spielstand ausgeschaltet.");  // ↳ Übergibt F.Options.Weeds?"Unkraut bremst das…
    }  // ↳ Ende von WeedBrief
    ActionBrief FeedBrief(){  // ↳ Definiert FeedBrief mit Rückgabetyp ActionBrief
        int open=0,planned=0;  // ↳ Legt open, planned vom Typ int an
        foreach(var j in V.Player.Jobs)if(j.Tool=="feed")planned++;  // ↳ Verarbeitet jedes j aus V.Player.Jobs
        foreach(var worker in V.Crew)planned+=worker.Body.Jobs.Count(j=>j.Tool=="feed");  // ↳ Auch Kompost für das Personal ist bereits verplant.
        foreach(var t in F.Tiles)if(!t.Feed&&!t.Ready&&!Queued(t.Id,"feed")&&V.StaffHolder("feed",t.Id)==null)open++;  // ↳ Vom Personal belegte Beete sind keine freien Ziele.
        int stock=F.Items.GetValueOrDefault("compost"),free=Math.Max(0,stock-planned),fits=Math.Min(open,free);  // ↳ Trennt den Vorrat am Hof von den verfügbaren Portionen.
        decimal price=V.Game.PurchasePrice("compost",1);  // ↳ Initialisiert price mit V.Game.PurchasePrice("compost",1)
        return new(  // ↳ Liefert eine neue Instanz mit ( For:open==0?"Beete ohne Kompostgabe ·…
            For:open==0?"Beete ohne Kompostgabe · keins":$"Beete ohne Kompostgabe · {open}",  // ↳ Übergibt open==0?"Beete ohne Kompostgabe ·…
            Cost:"1 Portion Kompost und "+Minutes("feed")+" je Beet",  // ↳ Übergibt "1 Portion Kompost und "+Minutes("feed")+"…
            Effect:open==0||fits==0?null:fits<open?$"Teilgabe · Der Kompost reicht für {fits} von {open} Beeten.":"Gibt der Kultur Nährstoffe. Reife Beete brauchen keinen Kompost.",  // ↳ Übergibt open==0||fits==0?null:fits<open?$"Teilgabe…
            Needs:$"Kompost am Hof · {Many(free,"Portion","Portionen")} frei",  // ↳ Übergibt $"Kompost am Hof · {Many(free,"Portion"…
            Block:open>0&&free==0?stock>0?"Kompost bereits eingeplant.":"Kein Kompost am Hof.":null,  // ↳ Unterscheidet eingeplante Portionen vom leeren Vorrat.
            Way:fits<open?$"Im „Handel“ nachkaufen · {Euro.Show(price)} je Portion"+(F.Money<price?$" · es fehlen {Euro.Show(price-F.Money)}":"")+".":null);  // ↳ Übergibt fits<open?$"Im „Handel“ nachkaufen · {Euro…
    }  // ↳ Ende von FeedBrief
    // Eine Ernte kommt ganz oder gar nicht ins Lager. Gezählt wird, wie viele Beete
    // nacheinander Platz finden, die kleinsten zuerst.
    ActionBrief HarvestBrief(){  // ↳ Definiert HarvestBrief mit Rückgabetyp ActionBrief
        int ripe=0,units=0,room=Math.Max(0,V.Capacity-V.Stock),limit=V.LoadLimit,soon=int.MaxValue;  // ↳ Legt ripe, units, room, limit, soon vom Typ int an
        string next="";  // ↳ Initialisiert next mit ""
        var sizes=new List<int>();  // ↳ Initialisiert sizes mit ein neues Objekt vom Typ List<int>
        foreach(var t in F.Tiles){  // ↳ Verarbeitet jedes t aus F.Tiles
            if(t.Crop=="")continue;  // ↳ Wechselt zum nächsten Durchlauf, falls t.Crop==""
            if(!t.Ready){  // ↳ Führt den Zweig aus, wenn !t.Ready
                int left=t.Definition.Days-t.Age;  // ↳ Initialisiert left mit t.Definition.Days-t.Age
                if(left<soon){soon=left;next=Valley.Content.Goods[t.Crop].Name;}  // ↳ Führt den Zweig aus, wenn left<soon
                continue;  // ↳ Wechselt zum nächsten Durchlauf
            }  // ↳ Ende von Bedingung !t.Ready
            if(Queued(t.Id,"harvest")||Queued(t.Id,"save_seed"))continue;  // ↳ Wechselt zum nächsten Durchlauf, falls Queued(t.Id,"harvest")||Queued(t.Id…
            int n=V.Game.HarvestUnits(t);  // ↳ Initialisiert n mit V.Game.HarvestUnits(t)
            ripe++;units+=n;sizes.Add(n);  // ↳ Erhöht ripe um eins
        }  // ↳ Ende von Schleife über F.Tiles
        sizes.Sort();  // ↳ Ruft sizes.Sort auf
        int fits=0,used=0;  // ↳ Legt fits, used vom Typ int an
        foreach(int n in sizes){if(n>limit||used+n>room)break;used+=n;fits++;}  // ↳ Verarbeitet jedes n aus sizes
        bool basket=fits<ripe&&sizes[fits]>limit;  // ↳ Initialisiert basket mit fits<ripe&&sizes[fits]>limit
        string? block=ripe==0||fits>0?null:basket?$"Die Ernte passt nicht in den Korb: {sizes[0]} Stück, der Korb fasst {limit}.":  // ↳ Initialisiert block mit je nach ripe==0||fits>0 entweder null oder basket?$"Die…
            room==0?"Das Lager ist voll.":$"Im Lager sind nur {room} von {sizes[0]} nötigen Plätzen frei.";  // ↳ Verknüpft die Teilausdrücke mit ==
        string? way=fits==ripe?null:basket?$"Im „Handel“: großer Korb {Euro.Show(Valley.BasketCost)}, Schubkarre {Euro.Show(Valley.BarrowPrice)}.":  // ↳ Initialisiert way mit je nach fits==ripe entweder null oder basket?$"Im…
            "Im „Handel“ Ware verkaufen oder im Lager Platz schaffen.";  // ↳ Ergänzt den Wert für way
        return new(  // ↳ Liefert eine neue Instanz mit ( For:ripe>0?$"Reife Beete · {ripe},…
            For:ripe>0?$"Reife Beete · {ripe}, zusammen {units} Stück":soon==int.MaxValue?"Reife Beete · keins, es wächst noch nichts":  // ↳ Übergibt ripe>0?$"Reife Beete · {ripe}, zusammen…
                $"Reife Beete · keins, als Nächstes {next} "+(soon<=1?"morgen":$"in etwa {soon} Tagen"),  // ↳ Verknüpft die Teilausdrücke mit +
            Cost:Minutes("harvest")+" Handarbeit je Beet · kein Geld",  // ↳ Übergibt Minutes("harvest")+" Handarbeit je Beet ·…
            Effect:ripe==0||fits==0?null:fits<ripe?$"Teilgabe · Platz für {fits} von {ripe} Beeten.":"Die Ernte räumt das Beet und kommt ins Lager.",  // ↳ Übergibt ripe==0||fits==0?null:fits<ripe?$"Teilgabe…
            Needs:(room==0?"Lager voll":$"Lager {Many(room,"Platz","Plätze")} frei")+$" · Korb {limit} Stück je Beet",  // ↳ Übergibt (room==0?"Lager voll":$"Lager {Many(room…
            Block:block,Way:way);  // ↳ Übergibt block
    }  // ↳ Ende von HarvestBrief
    // Ohne Geld nennt der Weg nur, was der Spielstand erlaubt: Verkauf und, falls
    // die Kreditregeln es zulassen, die Hofkasse.
    string Funding=>V.Bank.Rules.Risk==CreditRisk.Off?"Im „Handel“ Ware verkaufen.":  // ↳ Funding liefert je nach V.Bank.Rules.Risk=… entweder "Im „Handel“ Ware… oder "Im „Handel“ Ware…
        "Im „Handel“ Ware verkaufen oder unter „Hofbuch“ → „Hofkasse“ einen Kredit prüfen.";  // ↳ Ergänzt die Deklaration von Funding
    // Feste Zahlungen der nächsten Tage wie in der Prognose der Betriebsrechnung: Löhne,
    // Raten, Zinsen, Kühlstrom und Versicherung. Ein Kauf, der sie nicht mehr deckt, wird genannt.
    (decimal pay,int until) Committed(){var f=V.Forecast();return (f.Fixed,f.Last);}  // ↳ Definiert Committed mit Rückgabetyp (decimal pay,int until)
    static string Planned(decimal pay,int until)=>pay>0?$", bis Tag {until} {Euro.Show(pay)} fest verplant":"";  // ↳ Planned liefert je nach pay>0 entweder $", bis Tag… oder ""
    string? Squeeze(decimal price,decimal pay,int until)=>pay>0&&price<=F.Money&&F.Money-price<pay?  // ↳ Squeeze liefert je nach pay>0&&price<=F.Money&&F… entweder $"Erst verkaufen:… oder null
        $"Erst verkaufen: nach dem Kauf fehlen bis Tag {until} {Euro.Show(pay-(F.Money-price))} für feste Zahlungen.":null;  // ↳ Ergänzt die Deklaration von Squeeze
    // Baupläne wie in der Bauliste: Grundpreis je Plan, gebucht erst mit „Platzieren“.
    ActionBrief BuildBrief(){  // ↳ Definiert BuildBrief mit Rückgabetyp ActionBrief
        int built=0,yards=0,plans=0,funded=0;decimal low=0,high=0;  // ↳ Legt built, yards, plans, funded vom Typ int an
        foreach(var b in S.Sites){  // ↳ Verarbeitet jedes b aus S.Sites
            if(b.Owner!=0)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls b.Owner!=0
            if(b.Kind=="yard")yards++;  // ↳ Erhöht yards um eins, falls b.Kind=="yard"
            else if(Array.IndexOf(Spec.Buildable,b.Kind)>=0)built++;  // ↳ Sonst gilt die Bedingung Array.IndexOf(Spec.Buildable,b.Kind)>=0
        }  // ↳ Ende von Schleife über S.Sites
        foreach(var kind in Spec.Buildable){  // ↳ Verarbeitet jedes kind aus Spec.Buildable
            if(!Spec.All.TryGetValue(kind,out var spec)||spec.Price<=0)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls !Spec.All.TryGetValue(kind,out var spec…
            plans++;if(spec.Price<=F.Money)funded++;  // ↳ Erhöht plans um eins
            if(plans==1||spec.Price<low)low=spec.Price;  // ↳ Setzt low auf spec.Price, falls plans==1||spec.Price<low
            if(spec.Price>high)high=spec.Price;  // ↳ Setzt high auf spec.Price, falls spec.Price>high
        }  // ↳ Ende von Schleife über Spec.Buildable
        var (pay,until)=Committed();  // ↳ Setzt var (pay,until) auf Committed()
        return new(  // ↳ Liefert eine neue Instanz mit ( For:$"Eigener Hof · {Many(built…
            For:$"Eigener Hof · {Many(built,"Bauwerk","Bauwerke")}"+(yards>0?$", {Many(yards,"Baustelle","Baustellen")} offen":""),  // ↳ Übergibt $"Eigener Hof · {Many(built,"Bauwerk"…
            Cost:plans==0?null:$"Grundpreis {Euro.Show(low)} bis {Euro.Show(high)} je Plan · Kasse {Euro.Show(F.Money)}"+Planned(pay,until),  // ↳ Übergibt plans==0?null:$"Grundpreis {Euro.Show(low…
            Effect:"Plan wählen, Lage und Preis in der Vorschau prüfen. Erst „Platzieren“ bucht.",  // ↳ Übergibt "Plan wählen, Lage und Preis in der…
            Needs:plans==0?"Eigene, freie Fläche":$"Eigene, freie Fläche · {funded} von {(plans==1?"1 Plan":$"{plans} Plänen")} bezahlbar",  // ↳ Nennt die bezahlbaren Pläne, bei genau einem „von 1 Plan“ (BP-105.06).
            Block:plans>0&&funded==0?$"Für den günstigsten Plan fehlen {Euro.Show(low-F.Money)}.":null,  // ↳ Übergibt plans>0&&funded==0?$"Für den günstigsten…
            Way:plans>0&&funded==0?Funding:plans>0?Squeeze(low,pay,until):null);  // ↳ Übergibt plans>0&&funded==0?Funding:plans>0?Squeeze…
    }  // ↳ Ende von BuildBrief
    // Grundstücke wie im Fenster „Grundstück“: nur angrenzende Flächen stehen zum Kauf.
    ActionBrief LandBrief(){  // ↳ Definiert LandBrief mit Rückgabetyp ActionBrief
        int own=0,offers=0,funded=0;decimal low=0,high=0;  // ↳ Legt own, offers, funded vom Typ int an
        foreach(var q in S.Land){  // ↳ Verarbeitet jedes q aus S.Land
            if(q.Owner==0){own++;continue;}  // ↳ Führt den Zweig aus, wenn q.Owner==0
            if(q.Owner!=-1||!V.Adjacent(q))continue;  // ↳ Wechselt zum nächsten Durchlauf, falls q.Owner!=-1||!V.Adjacent(q)
            offers++;if(q.Price<=F.Money)funded++;  // ↳ Erhöht offers um eins
            if(offers==1||q.Price<low)low=q.Price;  // ↳ Setzt low auf q.Price, falls offers==1||q.Price<low
            if(q.Price>high)high=q.Price;  // ↳ Setzt high auf q.Price, falls q.Price>high
        }  // ↳ Ende von Schleife über S.Land
        string where=$"Tal · {Many(own,"Grundstück","Grundstücke")} deins, {offers} angrenzend zu kaufen";  // ↳ Initialisiert where mit $"Tal · {Many(own,"Grundstück"…
        if(offers==0)return new(For:where,Effect:"Zeigt Grenzen und Eigentum im Tal.",  // ↳ Liefert eine neue Instanz mit (For:where,Effect:"Zeigt Grenzen und…, falls offers==0
            Block:"Alle verfügbaren Flächen gehören schon zu deinem Hof.");  // ↳ Übergibt "Alle verfügbaren Flächen gehören schon zu…
        var (pay,until)=Committed();  // ↳ Setzt var (pay,until) auf Committed()
        return new(  // ↳ Liefert eine neue Instanz mit ( For:where, Cost:(low==high?Euro.Show(low…
            For:where,  // ↳ Übergibt where
            Cost:(low==high?Euro.Show(low):$"{Euro.Show(low)} bis {Euro.Show(high)}")+$" je 576 m² · Kasse {Euro.Show(F.Money)}"+Planned(pay,until),  // ↳ Übergibt (low==high?Euro.Show(low):$"{Euro.Show(low…
            Effect:"Erweitert den Hof um 576 m². Erst „Grundstück kaufen“ bucht.",  // ↳ Übergibt "Erweitert den Hof um 576 m². Erst…
            Needs:$"Gemeinsame Kante mit deinem Hof · {funded} von {offers} bezahlbar",  // ↳ Übergibt $"Gemeinsame Kante mit deinem Hof ·…
            Block:funded==0?$"Für das günstigste Grundstück fehlen {Euro.Show(low-F.Money)}.":null,  // ↳ Übergibt funded==0?$"Für das günstigste Grundstück…
            Way:funded==0?Funding:Squeeze(low,pay,until));  // ↳ Übergibt funded==0?Funding:Squeeze(low,pay,until)
    }  // ↳ Ende von LandBrief
    // Bezahlte Ware am Fachmarkt wartet auf die Abholung, wie im Lernweg.
    ActionBrief TradeBrief(){  // ↳ Definiert TradeBrief mit Rückgabetyp ActionBrief
        int waiting=0;string? carrier=null;  // ↳ Initialisiert waiting mit 0
        if(V.PendingPurchase is {FromShop:true} order){  // ↳ Führt den Zweig aus, wenn V.PendingPurchase is {FromShop:true}…
            waiting=order.Total()-order.Delivered;  // ↳ Setzt waiting auf order.Total()-order.Delivered
            if(order.Carrier>=0)carrier=S.People[order.Carrier].Name;  // ↳ Setzt carrier auf S.People[order.Carrier].Name, falls order.Carrier>=0
        }  // ↳ Ende von Bedingung V.PendingPurchase is…
        return new(  // ↳ Liefert eine neue Instanz mit ( For:"Fachmarkt, Verkauf und Abholung",…
            For:"Fachmarkt, Verkauf und Abholung",  // ↳ Übergibt "Fachmarkt, Verkauf und Abholung"
            Cost:$"Kasse {Euro.Show(F.Money)}",  // ↳ Übergibt $"Kasse {Euro.Show(F.Money)}"
            Effect:"Erst „Direkt bestellen“ oder ein Verkauf bucht.",  // ↳ Übergibt "Erst „Direkt bestellen“ oder ein Verkauf…
            Needs:waiting<=0?null:carrier!=null?$"{carrier} holt den Einkauf · {Many(waiting,"Stück","Stück")}":  // ↳ Übergibt waiting<=0?null:carrier!=null?$"{carrier}…
                $"Abholung · {Many(waiting,"Stück wartet","Stück warten")} bezahlt am Fachmarkt",  // ↳ Vervollständigt den Rückgabewert von TradeBrief
            Way:waiting>0&&carrier==null?"„Handel“ → „Abholung“ starten. Erst am Haus ist die Ware nutzbar.":null);  // ↳ Übergibt waiting>0&&carrier==null?"„Handel“ →…
    }  // ↳ Ende von TradeBrief
}  // ↳ Ende von Hud
