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
    void Header(){
        Card(18,21,1564,78,Pine,21);
        void Rule(float x)=>DrawLine(new(x,37),new(x,82),Edge,1);
        var p=StylePrefs;
        ActionFace(new(26,30,72,60),"Navigation",()=>{
            p.CompactNav=!p.CompactNav;App.PersistDesk();
        },flat:true,tip:p.CompactNav?"Navigation mit Beschriftungen einblenden.":"Nur die Symbole der Navigation anzeigen.");
        Sign("leaf",63,60,54,Mint);
        string farm="Betrieb   "+App.Shortcut("farm");
        ActionFace(new(101,28,234,64),farm,()=>App.Open("farm"),flat:true,tip:"Hof verwalten, Fläche erweitern und Personal einteilen.   "+App.Shortcut("farm"));
        T("Mein Hof   ·   "+AreaText(FarmArea),105,46,229,24,Milk,false,true);
        T($"{F.Stamp}   ·   Tag {F.Day}",105,73,229,16,Milk,false,true);
        ActionFace(new(339,32,55,56),"Spielstände",()=>App.Open("profiles"),flat:true,tip:"Stand sichern, Hof laden oder neues Spiel beginnen.   F2");
        Sign("save",367,60,32,Milk);

        var water=S.Water;
        void Value(int i,int start,int end,string key,string title,string text,Action open){
            Rule(start);
            ActionFace(new(start+5,28,end-start-10,63),"Info "+i,open,flat:true);
            Sign(key,start+36,59,i==2?44:37,Milk);
            T(title,start+65,43,end-start-72,16,Milk,false,true);
            T(text,start+65,68,end-start-72,22,Milk,false,true);
        }
        Value(0,409,571,"cash","Kasse",Euro.Show(F.Money),()=>App.Open("ledger"));
        Value(1,571,719,"box","Vorrat",$"{V.Stock} / {V.Capacity}",()=>App.Open("supply"));
        Value(2,719,885,"water","Gießkanne",$"{Measures.Number(water.Can,Unit.Litre)} / {water.LitresPerCan} l",()=>App.Inspect(V.Well.Id,false));
        Box(742,81,120,6,Slate,3);
        Box(742,81,120*Math.Clamp((float)water.Can/water.LitresPerCan,0,1),6,StylePrefs.ColourAssist?Ice:new("75d1ab"),3);
        Value(3,885,1040,"well","Brunnen",Litres(water.Well),()=>App.Inspect(V.Well.Id,false));
        Rule(1040);
        ActionFace(new(1048,31,66,57),"Wetter",()=>App.StartMenu("station"),flat:true,
            tip:$"{Valley.Content.Weather[F.Weather]}   ·   Wiese {water.OpenGround} % Feuchte. Regenstation und Bewässerung prüfen.   {App.Shortcut("station")}");
        SkyIcon(new(1085,60));
        ActionFace(new(1115,32,84,55),"Uhrzeit",()=>App.Open("day"),flat:true,tip:"Tagesablauf und Ruhezeit planen.");
        T($"{(int)F.Minutes/60:00}:{(int)F.Minutes%60:00}",1115,60,82,27,Milk,false,true);
        for(int i=0;i<4;i++){
            int speed=i==0?0:1<<(i-1);
            int x=1207+49*i;
            bool chosen=speed==0?App.Frozen:!App.Frozen&&App.Speed==speed;
            var stop=App.Panel switch{"morning"=>"Schließe zuerst die Morgenrunde.","route"=>"Beende zuerst die Routenplanung.",_=>null};
            var label=i==0?"II":speed+"×";
            var fg=ActionFace(new(x,39,42,42),label,()=>App.SpeedMode(speed),chosen,stop==null,stop,10,sage:true);
            Frame(new(x,39,42,42),chosen?Mint:new Color(Line,.42f),10);
            if(i==0)Sign("pause",x+21,60,21,fg);
            else T(label,x+3,60,36,21,fg,true,true);
        }
        Rule(1410);
        ActionFace(new(1421,37,147,46),"Ausruhen",()=>App.Open("day"),radius:13);
        Sign("moon",1446,60,34,Milk);
        T("Ausruhen",1469,60,90,19,Milk,true,true);
    }
    void Dock(){
        Card(237,769,1127,113,Pine,22);
        for(int i=0;i<Tools.Length;i++){
            string tool=Tools[i];
            float cx=304+110.4f*i;
            if(i is 1 or 3 or 7)DrawLine(new(cx-56,794),new(cx-56,864),Edge,1);
            bool active=App.Panel=="shop"?tool=="shop":App.Tool==tool||tool=="build"&&App.Tool=="terrain";
            var r=new Rect2(cx-51,777,102,97);
            var fg=ActionFace(r,Captions[i],()=>App.SwitchTool(tool),active,radius:18,flat:true);
            if(active)Frame(r,new("ffdb83"),18);
            Sign(tool,cx,812,Botanical.ToolSize,fg);
            T(Captions[i],cx-49,851,98,20,fg,true,true);
        }
    }
    void HelpCorner(){
        Card(22,783,169,97,Pine,20);
        DrawLine(new(40,831),new(174,831),Edge,1);
        void Entry(int y,string icon,string label,Action run,string tip){
            ActionFace(new(29,y-19,155,38),label,run,flat:true,tip:tip);
            Sign(icon,66,y,32,Milk);
            T(label,96,y,81,21,Milk,false,true);
        }
        Entry(808,"help","Hilfe",()=>Explain(),"Zum aktuellen Thema oder zur Funktionssuche.   F1   ·   Strg + K");
        Entry(853,"settings","Menü",()=>App.Open("options"),"Spielmenü, Grafik und persönliche Einstellungen.   Esc");
    }
}
