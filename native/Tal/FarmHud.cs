using Godot;
using Bloom;
namespace Tal;

public partial class Hud
{
    // Edge-anchored blocks share one transform for paint, pointer and keyboard focus.
    void FarmHud(){
        float z=HudZoom;
        var size=ScreenSize;
        BeginBlock(new((size.X-1600*z)*.5f,0),z);
        Header();
        EndBlock();
        BeginBlock(new((size.X-1600*z)*.5f,size.Y-900*z),z);
        Dock();
        EndBlock();
        BeginBlock(new(0,size.Y-900*z),z);
        HelpCorner();
        EndBlock();
        BeginBlock(new(size.X-1600*z,size.Y-900*z),z);
        atlas=default;
        if(!InPanel||StylePrefs.Dock==-1||folded||ScreenSize.Y-260*z>Math.Max(StylePrefs.Y,116)+590*StylePrefs.Size*.01f)Mini();
        EndBlock();
        BeginBlock(new(InPanel&&StylePrefs.Dock==-1?35+388*StylePrefs.Size*.01f:0,0),z);
        Navigation();
        EndBlock();
    }

    // Die Leisten stehen in jedem Bild. Ihre Befehle und Texte entstehen deshalb
    // einmal und werden nur bei geändertem Wert neu gebildet.
    static readonly string[] InfoIds=["Info 0","Info 1","Info 2","Info 3"],SpeedIds=["II","1×","2×","4×"];
    static readonly int[] ToolGroup=[0,1,1,2,2,2,2,3,3,3];
    static readonly string?[] ToolKeys=[null,null,null,null,null,null,null,"build","land","shop"];
    Action[]? toolRuns,speedRuns,infoRuns;
    Action? flipNav,openFarm,openSaves,openStation,openDay,openHelp,openMenu;
    Key farmKey=Key.None;
    string farmId="";
    static string Held<K>(ref (K key,string? text) slot,K key,Func<K,string> make) where K:IEquatable<K>{
        if(slot.text==null||!slot.key.Equals(key))slot=(key,make(key));
        return slot.text!;
    }
    (decimal,string?) moneyText,wellText;
    ((decimal,int),string?) canText;
    ((int,int),string?) stockText,stampText;
    (int,string?) areaText,clockText;
    void Header(){
        Card(18,21,1564,78,Pine,Botanical.Sheet);
        void Rule(float x)=>DrawLine(new(x,37),new(x,82),new Color(Edge,.55f),1);
        flipNav??=()=>{StylePrefs.CompactNav=!StylePrefs.CompactNav;App.PersistDesk();};
        Face(FaceRole.Flat,new(26,30,72,60),"Navigation",flipNav,
            tip:StylePrefs.CompactNav?"Navigation mit Beschriftungen einblenden.":"Nur die Symbole der Navigation anzeigen.");
        Sign("leaf",63,60,50,Mint);
        var key=App.Shortcut("farm");
        if(key!=farmKey||farmId==""){farmKey=key;farmId="Betrieb   "+key;}
        openFarm??=()=>App.Open("farm");
        Face(FaceRole.Flat,new(101,28,234,64),farmId,openFarm);
        int owned=0;
        foreach(var plot in S.Land)if(plot.Owner==0)owned++;
        T(Held(ref areaText,ParcelArea*owned,static a=>"Mein Hof   ·   "+AreaText(a)),105,46,229,24,Milk,false,true);
        if(stampText.Item2==null||stampText.Item1!=(F.Day,F.Year)){stampText=((F.Day,F.Year),$"{F.Stamp}   ·   Tag {F.Day}");}
        T(stampText.Item2!,105,73,229,16,Sub,false,true);
        openSaves??=()=>App.Open("profiles");
        Face(FaceRole.Flat,new(339,32,55,56),"Spielstände",openSaves,tip:"Stand sichern, Hof laden oder neues Spiel beginnen.   F2");
        Sign("save",367,60,30,Milk);

        var water=S.Water;
        infoRuns??=[()=>App.Open("ledger"),()=>App.Open("supply"),()=>App.Inspect(V.Well.Id,false),()=>App.Inspect(V.Well.Id,false)];
        void Value(int i,int start,int end,string icon,string title,string text){
            Rule(start);
            Face(FaceRole.Flat,new(start+5,28,end-start-10,63),InfoIds[i],infoRuns![i]);
            Sign(icon,start+35,60,i==2?38:34,Mint);
            T(title,start+63,44,end-start-70,15,Sub);
            T(text,start+63,68,end-start-70,22,Milk,false,true);
        }
        Value(0,409,571,"cash","Kasse",Held(ref moneyText,F.Money,static m=>Euro.Show(m)));
        Value(1,571,719,"box","Vorrat",Held(ref stockText,(V.Stock,V.Capacity),static k=>$"{k.Item1} / {k.Item2}"));
        Value(2,719,885,"water","Gießkanne",Held(ref canText,(water.Can,water.LitresPerCan),static k=>$"{Measures.Number(k.Item1,Unit.Litre)} / {k.Item2} l"));
        Box(782,81,82,5,new Color(Ink,.8f),2);
        Box(782,81,82*Math.Clamp((float)water.Can/water.LitresPerCan,0,1),5,StylePrefs.ColourAssist?Ice:new("75d1ab"),2);
        Value(3,885,1040,"well","Brunnen",Held(ref wellText,water.Well,static w=>Litres(w)));
        Rule(1040);
        openStation??=()=>App.StartMenu("station");
        Face(FaceRole.Flat,new(1048,31,66,57),"Wetter",openStation);
        SkyIcon(new(1085,60));
        openDay??=()=>App.Open("day");
        Face(FaceRole.Flat,new(1115,32,84,55),"Uhrzeit",openDay,tip:"Tagesablauf und Ruhezeit planen.");
        T(Held(ref clockText,(int)F.Minutes,static m=>$"{m/60:00}:{m%60:00}"),1115,60,82,27,Milk,false,true);
        speedRuns??=[()=>App.SpeedMode(0),()=>App.SpeedMode(1),()=>App.SpeedMode(2),()=>App.SpeedMode(4)];
        var stop=App.Panel switch{"morning"=>"Schließe zuerst die Morgenrunde.","route"=>"Beende zuerst die Routenplanung.",_=>null};
        for(int i=0;i<4;i++){
            int speed=i==0?0:1<<(i-1);
            int x=1207+49*i;
            bool chosen=speed==0?App.Frozen:!App.Frozen&&App.Speed==speed;
            // Tempo ist eine Wahl aus vier Stufen: Messingrahmen und Marke statt Hauptfarbe.
            var fg=Face(FaceRole.Option,new(x,39,42,42),SpeedIds[i],speedRuns[i],chosen,stop==null,stop);
            if(i==0)Sign("pause",x+21,59,19,fg);
            else WriteSized(display,SpeedIds[i],x+3,59,36,20,fg,HorizontalAlignment.Center,true);
        }
        Rule(1410);
        Face(FaceRole.Secondary,new(1421,37,147,46),"Ausruhen",openDay);
        Sign("moon",1446,60,28,Milk);
        T("Ausruhen",1466,60,94,19,Milk,true,true);
    }
    // Werkzeugleiste: zehn Werkzeuge in vier Gruppen. Das gewählte Werkzeug trägt
    // die goldene Platte, hebt sich um vier Punkt und zeigt eine Marke. Es ist
    // eine dauerhafte Auswahl und keine Haupthandlung.
    internal const float DockTop=782,DockHeight=100;
    void Dock(){
        Card(237,DockTop,1127,DockHeight,Pine,Botanical.Sheet);
        toolRuns??=[..Tools.Select(tool=>(Action)(()=>App.SwitchTool(tool)))];
        float x=252;
        for(int i=0;i<Tools.Length;i++){
            string tool=Tools[i];
            if(i>0&&ToolGroup[i]!=ToolGroup[i-1]){
                DrawLine(new(x+10,DockTop+20),new(x+10,DockTop+DockHeight-20),new Color(Edge,.5f),1);x+=20;
            }
            bool active=App.Panel=="shop"?tool=="shop":App.Tool==tool||tool=="build"&&App.Tool=="terrain";
            float lift=active?4:0;
            var fg=Face(FaceRole.Tool,new(x,DockTop+8-lift,100,DockHeight-16+lift),Captions[i],toolRuns[i],active);
            float cx=x+50;
            Sign(tool,cx,DockTop+39-lift,Botanical.ToolSize,fg);
            T(Captions[i],x+3,DockTop+73-lift*.5f,94,18,fg,true,true);
            if(ToolKeys[i] is {} id)Keycap(x+96,DockTop+22-lift,KeyName(App.Shortcut(id)),fg);
            x+=104;
        }
    }
    static string KeyName(Key key)=>key switch{
        Key.Pageup=>"Bild↑",Key.Pagedown=>"Bild↓",Key.Up=>"↑",Key.Down=>"↓",Key.Left=>"←",Key.Right=>"→",
        Key.KpAdd=>"Num +",Key.KpSubtract=>"Num −",_=>key.ToString()
    };
    void HelpCorner(){
        Card(22,DockTop+3,169,DockHeight-6,Pine,Botanical.Sheet);
        DrawLine(new(40,832),new(174,832),new Color(Edge,.5f),1);
        openHelp??=()=>Explain();
        openMenu??=()=>App.Open("options");
        void Entry(int y,string icon,string label,Action run,string key,string tip){
            var fg=Face(FaceRole.Flat,new(29,y-20,155,40),label,run,tip:tip);
            Sign(icon,56,y,26,fg);
            T(label,80,y,62,19,fg,false,true);
            Keycap(178,y,key,fg);
        }
        Entry(809,"help","Hilfe",openHelp,"F1","Zum aktuellen Thema oder zur Funktionssuche.   F1   ·   Strg + K");
        Entry(855,"settings","Menü",openMenu,"Esc","Spielmenü, Grafik und persönliche Einstellungen.   Esc");
    }
    // Hinweise mit laufenden Werten entstehen erst, wenn sie gezeigt werden.
    string? HudTip(string id){
        if(id==farmId)return "Hof verwalten, Fläche erweitern und Personal einteilen.   "+App.Shortcut("farm");
        if(StylePrefs.CompactNav)switch(id){
            case "Hof  H":return "Hof   "+App.Shortcut("home")+"   ·   Kamera zum Hof zurückholen.";
            case "Karte":return "Karte   ·   Übersicht, Kartenebenen und Kameraführung.";
            case "Markthalle":return "Markt   Umschalt + "+App.Shortcut("shop")+"   ·   Zu Fuß zum Fachmarkt. Korb und Wagen kosten vor Ort nichts.";
            case "Schnell supply":return "Lager   "+App.Shortcut("supply")+"   ·   Freie und reservierte Ware samt Haltbarkeit.";
            case "Schnell jobs":return "Arbeit   "+App.Shortcut("jobs")+"   ·   Arbeiten verfolgen und Gartenroute planen.";
            case "Mehr":return "Mehr   ·   Suche, Nachrichten, Gelände, Rasen und weitere Werkzeuge.";
        }
        return id switch{
            "Wetter"=>$"{Valley.Content.Weather[F.Weather]}   ·   Wiese {S.Water.OpenGround} % Feuchte. Regenstation und Bewässerung prüfen.   {App.Shortcut("station")}",
            "Auswahl"=>"Hofobjekte anklicken und prüfen. Rechtsklick öffnet die Aktionen am Objekt.",
            "Jäten"=>"Verunkrautete Beete markieren. Unkraut bremst das Wachstum.",
            "Land"=>"Grundstücke ansehen und den Hof erweitern.   "+App.Shortcut("land"),
            _=>null
        };
    }
}
