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

    // Angaben an den Gartenwerkzeugen: wofür, Kosten, Wirkung, Bedarf, Sperre und Ausweg
    // mit den Werten des Spielstands, auch bei Teilgaben. Sie entstehen erst mit dem
    // sichtbaren Hinweis und gelten eine halbe Sekunde. Die Leiste weist dafür nichts zu.
    (Valley? world,string id,int tick) gardenKey;
    ActionBrief? gardenBrief;
    ActionBrief? ToolBrief(string id,Vector2 point){
        bool tool=false;
        foreach(var f in faces)if(f.Role==FaceRole.Tool&&f.Id==id&&f.Bounds.HasPoint(point)){tool=true;break;}
        if(!tool)return null;
        var key=((Valley?)V,id,(int)(clock*2));
        if(gardenKey!=key){gardenKey=key;gardenBrief=GardenBrief(id);}
        return gardenBrief;
    }
    internal ActionBrief? GardenBrief(string id)=>id switch{
        "Beete"=>BedBrief(),"Saatgut"=>SowBrief(),"Gießen"=>WaterBrief(),
        "Jäten"=>WeedBrief(),"Düngen"=>FeedBrief(),"Ernten"=>HarvestBrief(),
        "Bauen"=>BuildBrief(),"Land"=>LandBrief(),"Handel"=>TradeBrief(),_=>null
    };
    static string Many(int n,string one,string many)=>n==1?"1 "+one:n+" "+many;
    // Grundzeit eines Arbeitsgangs wie in der Hilfe: ohne Wege und ohne Werkzeugbonus.
    static string Minutes(string tool)=>(Valley.Duration(tool)*Valley.ClockRate).ToString("0.#",System.Globalization.CultureInfo.GetCultureInfo("de-DE"))+" Spielminuten";
    bool Queued(int id,string tool){
        foreach(var j in V.Player.Jobs)if(j.Id==id&&j.Tool==tool)return true;
        return false;
    }
    ActionBrief BedBrief(){
        int empty=0;
        foreach(var t in F.Tiles)if(t.Crop==""&&!Queued(t.Id,"sow"))empty++;
        return new(
            For:F.Tiles.Count==0?"Eigene Wiese · noch kein Beet":$"Eigene Wiese · {Many(F.Tiles.Count,"Beet","Beete")} angelegt, {empty} davon frei",
            Cost:Minutes("hoe")+" Handarbeit je Beet · kein Geld",
            Effect:"Lockert 2 × 2 m je Beet. Erst die Bestätigung erteilt den Auftrag.",
            Needs:"Eigene, ebene und freie Fläche");
    }
    // Der Saatbedarf rechnet wie das Fenster „Saatbedarf“: freie, bezahlte und eingepackte Portionen.
    ActionBrief? SowBrief(){
        if(!Valley.Content.Crop(App.Crop)||!Planting.Valid(App.Density))return null;
        var crop=Valley.Content.Goods[App.Crop];
        int open=0,ripe=0;
        foreach(var t in F.Tiles){
            if(t.Crop==""&&!Queued(t.Id,"sow"))open++;
            else if(t.Ready)ripe++;
        }
        int each=Planting.For(crop,App.Density).Portions;
        var d=V.PlanSeed(App.Crop,App.Density,Math.Clamp(open,1,Valley.SeedPlanBeds));
        int fits=Math.Min(open,Math.Max(0,d.Free)/each);
        string? way=null;
        if(open==0)way="Mit „Beete“ ein Beet anlegen"+(ripe>0?" oder ein reifes Beet ernten.":".");
        else if(fits<open){
            // Der Preis gilt für alles, was danach im Wagen liegt, auch schon Eingepacktes.
            int buy=d.Missing-d.Uncovered;
            way=App.Crop=="radish"&&!F.DailySeed&&d.Missing<=2?"Im „Handel“ heute 2 Radieschensamen gratis abholen.":
                d.Missing==0?d.Ordered>0?"Die bezahlte Saat abholen. Erst am Hof ist sie nutzbar.":"Die Saat im Wagen am Fachmarkt bezahlen.":
                buy>0?$"„Handel“ → Fachmarkt: {Many(d.Basket+buy,"Portion","Portionen")} für {Euro.Show(d.Price)}"+
                    (F.Money<d.Price?$" · es fehlen {Euro.Show(d.Price-F.Money)}":d.Uncovered>0?$" · {d.Uncovered} nicht im Regal":"")+".":
                "Diese Saat ist im Fachmarkt ausverkauft. Eine andere Kultur wählen.";
        }
        return new(
            For:open==0?"Freie Beete · keins frei":$"Freie Beete · {open} frei",
            Cost:$"{Many(each,"Portion","Portionen")} {crop.Name} und {Minutes("sow")} je Beet",
            Effect:open==0||fits==0?null:fits<open?$"Teilgabe · Die Saat reicht für {fits} von {open} Beeten.":"Erst der Arbeitsgang verbraucht die Saat.",
            Needs:$"{crop.Name} · {Many(d.Free,"Portion","Portionen")} frei"+(d.Ordered>0?$" · {d.Ordered} bezahlt":"")+(d.Basket>0?$" · {d.Basket} im Wagen":""),
            Block:open==0?"Kein freies Beet.":fits==0?$"Zu wenig Saatgut für ein Beet: {Many(each,"Portion","Portionen")} nötig.":null,
            Way:way);
    }
    // Gießen nimmt die eingestellte Menge oder das Feuchteziel des Werkzeugs.
    ActionBrief WaterBrief(){
        var w=S.Water;
        decimal? dose=App.IrrigationLitres;
        int? goal=dose==null?App.IrrigationGoal:null;
        int dry=0;decimal need=0;
        foreach(var t in F.Tiles){
            if(t.Crop==""||Queued(t.Id,"water")||V.Game.Wet(t)||w.Need(t)==0)continue;
            dry++;need+=w.Required(t,goal,dose);
        }
        decimal stock=w.Can+w.Well;
        // In einer Trockenperiode füllt sich der Brunnen am Morgen nur bis zu seiner Ergiebigkeit.
        var spell=S.Dry is {Rule:>0,Yield:<100} s?s:null;
        string? way=dry==0||stock>=need?null:spell==null?$"„Ausruhen“ bringt dich zum Morgen. Dann stehen wieder {w.WellCapacity} l im Brunnen.":
            $"„Ausruhen“ bringt am Morgen zurzeit {spell.Well} l."+(V.WaterOffer(1).Ok?" Sofort hilft „Brunnen → Wasserlieferung“.":"");
        return new(
            For:dry==0?"Beete mit Wasserbedarf · keins":$"Beete mit Wasserbedarf · {dry}, zusammen {Litres(need)}",
            Cost:Minutes("water")+" je Beet · Wasser aus Kanne und Brunnen, kein Geld",
            Effect:dry==0?F.Weather=="rain"?"Der Regen versorgt die Beete unter freiem Himmel.":"Alle Beete sind versorgt.":
                stock>=need?"Deckt den Bedarf. Die Kanne wird am Brunnen nachgefüllt.":stock>0?$"Teilgabe · {Litres(stock)} von {Litres(need)}":null,
            Needs:$"Kanne {Litres(w.Can)} · Brunnen {Litres(w.Well)}",
            Block:dry>0&&stock==0?"Kanne und Brunnen sind leer.":null,
            Way:way);
    }
    ActionBrief WeedBrief(){
        int weedy=0;
        foreach(var t in F.Tiles)if(t.Weed&&!Queued(t.Id,"weed"))weedy++;
        return new(
            For:weedy==0?"Beete mit Unkraut · keins":$"Beete mit Unkraut · {weedy}",
            Cost:Minutes("weed")+" Handarbeit je Beet · kein Material",
            Effect:F.Options.Weeds?"Unkraut bremst das Wachstum. Die Kultur bleibt stehen.":"Unkraut ist in diesem Spielstand ausgeschaltet.");
    }
    ActionBrief FeedBrief(){
        int open=0,planned=0;
        foreach(var j in V.Player.Jobs)if(j.Tool=="feed")planned++;
        foreach(var t in F.Tiles)if(!t.Feed&&!t.Ready&&!Queued(t.Id,"feed"))open++;
        int free=Math.Max(0,F.Items.GetValueOrDefault("compost")-planned),fits=Math.Min(open,free);
        decimal price=V.Game.PurchasePrice("compost",1);
        return new(
            For:open==0?"Beete ohne Kompostgabe · keins":$"Beete ohne Kompostgabe · {open}",
            Cost:"1 Portion Kompost und "+Minutes("feed")+" je Beet",
            Effect:open==0||fits==0?null:fits<open?$"Teilgabe · Der Kompost reicht für {fits} von {open} Beeten.":"Gibt der Kultur Nährstoffe. Reife Beete brauchen keinen Kompost.",
            Needs:$"Kompost am Hof · {Many(free,"Portion","Portionen")} frei",
            Block:open>0&&free==0?"Kein Kompost am Hof.":null,
            Way:fits<open?$"Im „Handel“ nachkaufen · {Euro.Show(price)} je Portion"+(F.Money<price?$" · es fehlen {Euro.Show(price-F.Money)}":"")+".":null);
    }
    // Eine Ernte kommt ganz oder gar nicht ins Lager. Gezählt wird, wie viele Beete
    // nacheinander Platz finden, die kleinsten zuerst.
    ActionBrief HarvestBrief(){
        int ripe=0,units=0,room=Math.Max(0,V.Capacity-V.Stock),limit=V.LoadLimit,soon=int.MaxValue;
        string next="";
        var sizes=new List<int>();
        foreach(var t in F.Tiles){
            if(t.Crop=="")continue;
            if(!t.Ready){
                int left=t.Definition.Days-t.Age;
                if(left<soon){soon=left;next=Valley.Content.Goods[t.Crop].Name;}
                continue;
            }
            if(Queued(t.Id,"harvest")||Queued(t.Id,"save_seed"))continue;
            int n=V.Game.HarvestUnits(t);
            ripe++;units+=n;sizes.Add(n);
        }
        sizes.Sort();
        int fits=0,used=0;
        foreach(int n in sizes){if(n>limit||used+n>room)break;used+=n;fits++;}
        bool basket=fits<ripe&&sizes[fits]>limit;
        string? block=ripe==0||fits>0?null:basket?$"Die Ernte passt nicht in den Korb: {sizes[0]} Stück, der Korb fasst {limit}.":
            room==0?"Das Lager ist voll.":$"Im Lager sind nur {room} von {sizes[0]} nötigen Plätzen frei.";
        string? way=fits==ripe?null:basket?$"Im „Handel“: großer Korb {Euro.Show(Valley.BasketCost)}, Schubkarre {Euro.Show(Valley.BarrowPrice)}.":
            "Im „Handel“ Ware verkaufen oder im Lager Platz schaffen.";
        return new(
            For:ripe>0?$"Reife Beete · {ripe}, zusammen {units} Stück":soon==int.MaxValue?"Reife Beete · keins, es wächst noch nichts":
                $"Reife Beete · keins, als Nächstes {next} "+(soon<=1?"morgen":$"in etwa {soon} Tagen"),
            Cost:Minutes("harvest")+" Handarbeit je Beet · kein Geld",
            Effect:ripe==0||fits==0?null:fits<ripe?$"Teilgabe · Platz für {fits} von {ripe} Beeten.":"Die Ernte räumt das Beet und kommt ins Lager.",
            Needs:(room==0?"Lager voll":$"Lager {Many(room,"Platz","Plätze")} frei")+$" · Korb {limit} Stück je Beet",
            Block:block,Way:way);
    }
    // Ohne Geld nennt der Weg nur, was der Spielstand erlaubt: Verkauf und, falls
    // die Kreditregeln es zulassen, die Hofkasse.
    string Funding=>V.Bank.Rules.Risk==CreditRisk.Off?"Im „Handel“ Ware verkaufen.":
        "Im „Handel“ Ware verkaufen oder unter „Hofbuch“ → „Hofkasse“ einen Kredit prüfen.";
    // Feste Zahlungen der nächsten Tage wie in der Prognose der Betriebsrechnung: Löhne,
    // Raten, Zinsen, Kühlstrom und Versicherung. Ein Kauf, der sie nicht mehr deckt, wird genannt.
    (decimal pay,int until) Committed(){var f=V.Forecast();return (f.Fixed,f.Last);}
    static string Planned(decimal pay,int until)=>pay>0?$", bis Tag {until} {Euro.Show(pay)} fest verplant":"";
    string? Squeeze(decimal price,decimal pay,int until)=>pay>0&&price<=F.Money&&F.Money-price<pay?
        $"Erst verkaufen: nach dem Kauf fehlen bis Tag {until} {Euro.Show(pay-(F.Money-price))} für feste Zahlungen.":null;
    // Baupläne wie in der Bauliste: Grundpreis je Plan, gebucht erst mit „Platzieren“.
    ActionBrief BuildBrief(){
        int built=0,yards=0,plans=0,funded=0;decimal low=0,high=0;
        foreach(var b in S.Sites){
            if(b.Owner!=0)continue;
            if(b.Kind=="yard")yards++;
            else if(Array.IndexOf(Spec.Buildable,b.Kind)>=0)built++;
        }
        foreach(var kind in Spec.Buildable){
            if(!Spec.All.TryGetValue(kind,out var spec)||spec.Price<=0)continue;
            plans++;if(spec.Price<=F.Money)funded++;
            if(plans==1||spec.Price<low)low=spec.Price;
            if(spec.Price>high)high=spec.Price;
        }
        var (pay,until)=Committed();
        return new(
            For:$"Eigener Hof · {Many(built,"Bauwerk","Bauwerke")}"+(yards>0?$", {Many(yards,"Baustelle","Baustellen")} offen":""),
            Cost:plans==0?null:$"Grundpreis {Euro.Show(low)} bis {Euro.Show(high)} je Plan · Kasse {Euro.Show(F.Money)}"+Planned(pay,until),
            Effect:"Plan wählen, Lage und Preis in der Vorschau prüfen. Erst „Platzieren“ bucht.",
            Needs:plans==0?"Eigene, freie Fläche":$"Eigene, freie Fläche · {funded} von {plans} Plänen bezahlbar",
            Block:plans>0&&funded==0?$"Für den günstigsten Plan fehlen {Euro.Show(low-F.Money)}.":null,
            Way:plans>0&&funded==0?Funding:plans>0?Squeeze(low,pay,until):null);
    }
    // Grundstücke wie im Fenster „Grundstück“: nur angrenzende Flächen stehen zum Kauf.
    ActionBrief LandBrief(){
        int own=0,offers=0,funded=0;decimal low=0,high=0;
        foreach(var q in S.Land){
            if(q.Owner==0){own++;continue;}
            if(q.Owner!=-1||!V.Adjacent(q))continue;
            offers++;if(q.Price<=F.Money)funded++;
            if(offers==1||q.Price<low)low=q.Price;
            if(q.Price>high)high=q.Price;
        }
        string where=$"Tal · {Many(own,"Grundstück","Grundstücke")} deins, {offers} angrenzend zu kaufen";
        if(offers==0)return new(For:where,Effect:"Zeigt Grenzen und Eigentum im Tal.",
            Block:"Alle verfügbaren Flächen gehören schon zu deinem Hof.");
        var (pay,until)=Committed();
        return new(
            For:where,
            Cost:(low==high?Euro.Show(low):$"{Euro.Show(low)} bis {Euro.Show(high)}")+$" je 576 m² · Kasse {Euro.Show(F.Money)}"+Planned(pay,until),
            Effect:"Erweitert den Hof um 576 m². Erst „Grundstück kaufen“ bucht.",
            Needs:$"Gemeinsame Kante mit deinem Hof · {funded} von {offers} bezahlbar",
            Block:funded==0?$"Für das günstigste Grundstück fehlen {Euro.Show(low-F.Money)}.":null,
            Way:funded==0?Funding:Squeeze(low,pay,until));
    }
    // Bezahlte Ware am Fachmarkt wartet auf die Abholung, wie im Lernweg.
    ActionBrief TradeBrief(){
        int waiting=0;string? carrier=null;
        if(V.PendingPurchase is {FromShop:true} order){
            waiting=order.Total()-order.Delivered;
            if(order.Carrier>=0)carrier=S.People[order.Carrier].Name;
        }
        return new(
            For:"Fachmarkt, Verkauf und Abholung",
            Cost:$"Kasse {Euro.Show(F.Money)}",
            Effect:"Erst „Direkt bestellen“ oder ein Verkauf bucht.",
            Needs:waiting<=0?null:carrier!=null?$"{carrier} holt den Einkauf · {Many(waiting,"Stück","Stück")}":
                $"Abholung · {Many(waiting,"Stück wartet","Stück warten")} bezahlt am Fachmarkt",
            Way:waiting>0&&carrier==null?"„Handel“ → „Abholung“ starten. Erst am Haus ist die Ware nutzbar.":null);
    }
}
