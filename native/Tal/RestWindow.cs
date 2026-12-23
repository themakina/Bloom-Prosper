using Bloom;  // ↳ Importiert Bloom
using Godot;  // ↳ Importiert Godot
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Main  // ↳ Definiert die Klasse Main
{  // ↳ Beginn von Main
    internal int WakeMinute=420;  // ↳ Initialisiert WakeMinute mit 420
    internal bool Tomorrow=true;  // ↳ Initialisiert Tomorrow mit true
    internal void GetUp(){  // ↳ Definiert die Aktion GetUp
        Act(V.Wake(),true);Paused=false;Save(false);  // ↳ Ruft Act auf
    }  // ↳ Ende von GetUp
    internal void Provision(string action){  // ↳ Definiert die Aktion Provision
        if(!Act(V.Refresh(action)))return;  // ↳ Beendet den Aufruf, falls !Act(V.Refresh(action))
        Open("");Paused=false;World.Track(V.Player);  // ↳ Ruft Open mit "" auf
    }  // ↳ Ende von Provision
    void RestInput(InputEvent e){  // ↳ Definiert die Aktion RestInput
        if(e is InputEventKey {Pressed:true,Echo:false} k){  // ↳ Führt den Zweig aus, wenn e is InputEventKey {Pressed:true…
            if(k.Keycode==Key.Escape)GetUp();  // ↳ Ruft GetUp auf, falls k.Keycode==Key.Escape
            else if(k.Keycode==Key.Space)Paused=!Paused;  // ↳ Sonst gilt die Bedingung k.Keycode==Key.Space
            else if(k.Keycode==Key.F5)Save();  // ↳ Sonst gilt die Bedingung k.Keycode==Key.F5
            else if(k.Keycode==Key.F11)DisplayServer.WindowSetMode(DisplayServer.WindowGetMode()==DisplayServer.WindowMode.Fullscreen?DisplayServer.WindowMode.Windowed:DisplayServer.WindowMode.Fullscreen);  // ↳ Sonst gilt die Bedingung k.Keycode==Key.F11
        }  // ↳ Ende von Bedingung e is InputEventKey {Pressed:true…
        if(e is InputEventMouseButton {Pressed:true,ButtonIndex:MouseButton.Left} m&&Ui.Click(m.Position)&&Sound)Audio.Click();  // ↳ Ruft Audio.Click auf, falls e is InputEventMouseButton {Pressed:true…
        GetViewport().SetInputAsHandled();  // ↳ Ruft GetViewport().SetInputAsHandled auf
    }  // ↳ Ende von RestInput
}  // ↳ Ende von Main

public partial class Hud  // ↳ Definiert die Klasse Hud
{  // ↳ Beginn von Hud
    // Warnung vor der Nacht. Hühner legen ohne Futter und Wasser keine Eier, Weidetiere verlieren Gesundheit (BP-052.02).
    // Bis zum 22.12. nannte das Fenster nur die Eier, obwohl der Stallhinweis auch Offenställe zählt. Seit den Rindern
    // (BP-051.03) heißen Schafe, Ziegen und Rinder hier gemeinsam Weidetiere wie im Hofatlas.
    internal static string CareWarning(int stalls,int folds)=>(stalls==1?"In einem Stall":$"In {stalls} Ställen")+" fehlt Futter oder Wasser. Vor Mitternacht versorgen, "+  // ↳ Anzahl der Ställe, ein einzelner in der Einzahl.
        (folds<=0?"damit die Hühner Eier legen.":folds>=stalls?"sonst verlieren die Weidetiere Gesundheit.":"damit die Hühner Eier legen und die Weidetiere gesund bleiben.");  // ↳ Folge je nachdem, ob Hühnerställe, Offenställe oder beide betroffen sind.
    // Warnung vor der Nacht für Bienenstände, deren Vorrat nicht für die Zehrung reicht (BP-052.01). Bis zum 22.12. nannte
    // das Fenster hungernde Bienen nicht, ein spät im Herbst gekauftes Volk verhungerte so im Winter ohne Hinweis.
    internal static string HiveWarning(int hives)=>hives==1?  // ↳ Ein Stand in der Einzahl.
        "Am Bienenstand reicht das Futter nicht für die Nacht. Gib vor Mitternacht Winterfutter, sonst verliert das Volk ein Fünftel seiner Bienen.":  // ↳ Ein Volk.
        $"An {hives} Bienenständen reicht das Futter nicht für die Nacht. Gib vor Mitternacht Winterfutter, sonst verlieren die Völker ein Fünftel ihrer Bienen.";  // ↳ Mehrere Völker.
    internal string RestInfo{get;private set;}="";  // ↳ Zuletzt gezeigter Hinweis des Ruhefensters, für die Spielprobe.
    // Erster Bienenstand mit zu knappem Vorrat, sein Fenster öffnet „Bienenstand öffnen“ wie „Öffnen“ in der Hofübersicht.
    Site? ShortHive=>S.Sites.Where(b=>b.Kind=="hive"&&b.Owner==0).OrderBy(b=>b.Id).FirstOrDefault(b=>V.Colony(b.Id) is {} h&&V.HiveShort(h));  // ↳ Stände in Bauordnung.
    static string Clock(double minute)=>$"{(int)minute/60:00}:{(int)minute%60:00}";  // ↳ Clock liefert $"{(int)minute/60:00}:{(int)minute%60:00}"
    static string Period(double minutes){  // ↳ Definiert Period mit Rückgabetyp string
        int n=(int)Math.Round(minutes);  // ↳ Initialisiert n mit (int)Math.Round(minutes)
        return $"{n/60} h {n%60:00} min";  // ↳ Liefert $"{n/60} h {n%60:00} min"
    }  // ↳ Ende von Period
    void WakeControl(){  // ↳ Definiert die Aktion WakeControl
        const string id="wake";  // ↳ Initialisiert id mit "wake"
        var s=Field(id,new(366,371,418,39),"Aufstehzeit in Fünf-Minuten-Schritten. Pfeiltasten zur Feinwahl.",()=>{  // ↳ Initialisiert s mit Field(id,new(366,371,418,39),"Aufstehzeit…
            var slider=new HSlider{MinValue=0,MaxValue=1435,Step=5,Scrollable=false};  // ↳ Initialisiert slider mit ein neues Objekt vom Typ HSlider
            slider.ValueChanged+=v=>Change(id,(int)v);  // ↳ Ergänzt slider.ValueChanged um v=>Change(id,(int)v)
            return slider;  // ↳ Liefert slider
        });  // ↳ Ende von anonyme Funktion
        changes[id]=v=>App.WakeMinute=Math.Clamp(v,0,1435);  // ↳ Setzt changes[id] auf v=>App.WakeMinute=Math.Clamp(v,0,1435)
        s.SetValueNoSignal(App.WakeMinute);  // ↳ Ruft s.SetValueNoSignal mit App.WakeMinute auf
        Button(309,370,44,40,"−",()=>App.WakeMinute-=5,  // ↳ Bietet „−“ als Aktion an
            blocked:(App.WakeMinute>0)?null:"Früheste Weckzeit erreicht.",control:"Früher");  // ↳ Übergibt (App.WakeMinute>0)?null:"Früheste Weckzeit…
        Button(798,370,44,40,"+",()=>App.WakeMinute+=5,  // ↳ Bietet „+“ als Aktion an
            blocked:(App.WakeMinute<1435)?null:"Späteste Weckzeit erreicht.",control:"Später");  // ↳ Übergibt (App.WakeMinute<1435)?null:"Späteste…
        T("00:00",366,429,86,15,Fade);  // ↳ Zeichnet den Text „00:00“
        T("12:00",525,429,98,15,Fade,true);  // ↳ Zeichnet den Text „12:00“
        T("23:55",688,429,96,15,Fade,false,false,true);  // ↳ Zeichnet den Text „23:55“
    }  // ↳ Ende von WakeControl
    void Needs(Condition body,Condition after,bool plan){  // ↳ Definiert die Aktion Needs
        int y=292;  // ↳ Initialisiert y mit 292
        foreach(var (label,v,next) in new[]{("Müdigkeit",body.Fatigue,after.Fatigue),("Hunger",body.Hunger,after.Hunger),("Durst",body.Thirst,after.Thirst)}){  // ↳ Setzt Needs fort
            T(label,917,y,202,18,Ink);  // ↳ Ruft T auf
            T(plan?$"{v:0} %   →   {next:0} %":$"{v:0} %",1124,y,164,18,next>=75?Rust:Green,false,true,true);  // ↳ Ruft T auf
            Box(917,y+20,372,10,new("dee5dc"),5);  // ↳ Ruft Box auf
            if(next>0)Box(917,y+20,Math.Max(2,3.72f*(float)next),10,next>=75?Rust:Green,5);  // ↳ Ruft Box auf, falls next>0
            if(plan)DrawLine(new(917+(float)v*3.72f,y+14),new(917+(float)v*3.72f,y+35),Ink,2);  // ↳ Ruft DrawLine auf, falls plan
            y+=65;  // ↳ Ergänzt y um 65
        }  // ↳ Ende von Needs
    }  // ↳ Ende von Needs
    // Weg zum Schlafplatz unter der Weckzeit, auch für Proben: am Landhaus der Heimweg, nach dem Umzug der Weg zum Bett.
    internal string RestWay(RestPlan? plan)=>plan==null?"":plan.Walk>.01?$"{(V.LivesInHome?"Weg zum Bett":"Heimweg")} ca. {Math.Ceiling(plan.Walk)} min":V.LivesInHome?"Du bist am Bett":"Du bist am Haus";  // ↳ Dieselbe Vorhersage wie die Ruhe.
    void RestWindow(){  // ↳ Definiert die Aktion RestWindow
        int day=F.Day+(App.Tomorrow?1:0);  // ↳ Initialisiert day mit F.Day+(App.Tomorrow?1:0)
        bool busy=V.Busy||V.Helper.Next!=null||V.Player.Next!=null;  // ↳ Initialisiert busy mit V.Busy||V.Helper.Next!=null||V.Player…
        var plan=V.PlanRest(day,App.WakeMinute);  // ↳ Initialisiert plan mit V.PlanRest(day,App.WakeMinute)
        Modal(274,85,1052,720,$"{S.Name}    /    Tag {F.Day}    /    {Clock(F.Minutes)} Uhr","Ausruhen");  // ↳ Ruft Modal auf
        T("Aufstehen",309,231,173,23,Ink,false,true);  // ↳ Zeichnet den Text „Aufstehen“
        ChoiceButton(515,207,155,47,"Heute",()=>App.Tomorrow=false,!App.Tomorrow);  // ↳ Ruft ChoiceButton auf
        ChoiceButton(682,207,160,47,"Morgen",()=>App.Tomorrow=true,App.Tomorrow);  // ↳ Ruft ChoiceButton auf
        Box(309,270,533,83,Pine,15);  // ↳ Ruft Box auf
        T(Clock(App.WakeMinute),330,311,203,42,Milk,false,true);  // ↳ Ruft T auf
        T(plan==null?"Zeitraum prüfen":Period(plan.Sleep)+" Ruhe",511,297,303,19,Ochre,false,false,true);  // ↳ Ruft T auf
        bool bed=V.LivesInHome;  // ↳ Nach dem Umzug schläft die Hofperson im Bett des Eigenheims (BP-021.41).
        T(RestWay(plan),511,328,303,16,Sub,false,false,true);  // ↳ Weg zum Schlafplatz, im Eigenheim zum Bett.
        WakeControl();  // ↳ Ruft WakeControl auf
        T("Auf dem Hof",309,477,276,22,Ink,false,true);  // ↳ Zeichnet den Text „Auf dem Hof“
        T(F.Stamp,568,477,274,16,Green,false,false,true);  // ↳ Ruft T auf
        var forecast=nightReview??=V.ForecastNight();  // ↳ Initialisiert forecast mit nightReview??=V.ForecastNight()
        int ready=F.Tiles.Count(t=>t.Ready),dry=F.Tiles.Count(t=>t.Crop!=""&&!t.Ready&&!V.Game.Wet(t)),due=forecast.Loss;  // ↳ Legt ready, dry, due vom Typ int an
        T($"{Many(ready,"Beet","Beete")} erntereif    ·    {dry} trocken    ·    {due} gefährdet",309,518,532,18,Ink);  // ↳ Ein einzelnes Beet steht in der Einzahl.
        T($"Heute   {Cash(F.Log.Gain-F.Log.Cost)}     /     {S.Water.Daily} l Wasser     /     Morgen   {Valley.Content.Weather[F.Forecast]}",309,554,532,17,Green);  // ↳ Ruft T auf
        string? bill=App.Tomorrow?V.NightBill(forecast.Cost):null;  // ↳ Rate und Steuern dieses Abends, nur wenn die Ruhe über den Abend geht (BP-071.10).
        string info=busy?"Warte, bis die laufenden Arbeiten abgeschlossen sind.":plan==null?  // ↳ Initialisiert info mit je nach busy entweder "Warte, bis die… oder plan==null? "Die…
            "Die Zeit reicht für den Heimweg und die Ruhe nicht aus. Wähle eine spätere Uhrzeit oder morgen.":  // ↳ Ergänzt den Wert für info
            !App.Tomorrow?"Kurze Ruhe am selben Tag. Erst um Mitternacht wachsen Pflanzen und die Tagesbilanz wird gebucht.":  // ↳ Ergänzt den Wert für info
            MissingCare>0?CareWarning(MissingCare,V.FoldsShort):  // ↳ Unversorgte Ställe mit der Folge für Hühner und Weidetiere.
            V.HivesShort>0?HiveWarning(V.HivesShort):  // ↳ Danach Bienen, deren Vorrat nicht für die Nacht reicht.
            bill!=null?bill:  // ↳ Dann Geld, das Bank oder Finanzamt heute Abend fehlt. Bis zum 22.12. nannte das Fenster beides nicht.
            due>0?$"Bei gleichem Bestand verderben um Mitternacht {due} Stück. Davon kommen {forecast.Recovered} in die Sammelbox.":  // ↳ Verknüpft die Teilausdrücke mit >
            forecast.Saved>0?$"Die Kühlung verlängert heute die Haltbarkeit von {forecast.Saved} Stück. Stromkosten für alle Kühlorte zusammen {Euro.Show(forecast.Cost)}.":  // ↳ Verknüpft die Teilausdrücke mit >
            "Die Welt läuft weiter. Um Mitternacht wachsen versorgte Pflanzen. Wetter, Stall und Markt wechseln zum neuen Tag.";  // ↳ Ergänzt den Wert für info
        RestInfo=info;  // ↳ Für die Spielprobe.
        Hint(info,309,606,524,busy||plan==null||App.Tomorrow&&(due>0||MissingCare>0||V.HivesShort>0||bill!=null)?Rust:Fade,18,24);  // ↳ Warnungen in Rost, sonst blass.
        var hive=MissingCare>0?null:ShortHive;  // ↳ Ohne offene Ställe führt die Schaltfläche zum knappen Bienenstand.
        bool cash=MissingCare==0&&hive==null&&bill!=null;  // ↳ Danach zur Hofkasse, wenn Geld für den Abend fehlt.
        Button(309,704,213,54,MissingCare>0?"Ställe prüfen":hive!=null?"Bienenstand öffnen":cash?"Hofkasse öffnen":"Zurück zum Hof",()=>{  // ↳ Ställe, Bienenstand, Hofkasse oder zurück zum Hof.
            if(hive!=null){App.Open("flock");App.Selected=hive.Id;return;}  // ↳ Das Fenster der Imkerei mit dem Futter.
            if(cash){if(V.RateOn(F.Day)>0||V.ClosingDay()==F.Day&&V.Restructuring() is {Payment:0})OpenFinance();else{OpenReview(3);OpenTaxes();}return;}  // ↳ Mit Rate oder am letzten Abend der Sanierung ohne Rate der Ratenplan wie in „Heute am Hof“, sonst die Seite Steuern. Bis zum 23.12. führte der letzte Abend zu den Steuern.
            App.Open(MissingCare>0?"farm":"");  // ↳ Hofübersicht mit den Ställen oder zurück zum Hof.
        });  // ↳ Ende der Schaltfläche.
        Button(544,704,298,54,"Bis "+Clock(App.WakeMinute)+" ausruhen",App.EndDay,  // ↳ Bietet „Ruhe beginnen“ als Aktion an
            blocked:(plan!=null)?null:info,primary:true,control:"Ruhe beginnen");  // ↳ Übergibt (plan!=null)?null:info
        DrawLine(new(879,213),new(879,763),Line,1.4f);  // ↳ Ruft DrawLine auf
        T(plan==null?"Deine Bedürfnisse":"Jetzt und beim Aufstehen",917,231,383,22,Ink,false,true);  // ↳ Ruft T auf
        Needs(S.Body,plan?.AtWake??S.Body,plan!=null);  // ↳ Ruft Needs auf
        Hint(bed?LivingSleep:"Über 75 % sinkt das Tempo bei der Gartenarbeit um bis zu 20 %. Schlaf lindert Müdigkeit.",917,486,377,Fade,16,21);  // ↳ Im Eigenheim Bett, Komfort und Raumwirkung, sonst die Folge hoher Müdigkeit.
        var food=V.Snack();  // ↳ Initialisiert food mit V.Snack()
        Button(917,560,372,44,food==null?"Keine frische Ernte":$"1 × {Valley.Content.Goods[food.K].Name} essen",()=>App.Provision("snack"),  // ↳ Bietet „Ernte essen“ als Aktion an
            blocked:(!busy&&food!=null&&S.Body.Hunger>=1)?null:busy?"Warte bis zum Arbeitsende.":food==null?"Keine freie essbare Ernte am Haus.":"Du hast keinen Hunger.",control:"Ernte essen");  // ↳ Übergibt (!busy&&food!=null&&S.Body.Hunger>=1…
        var stove=V.HomeRefresh("meal");var tap=V.HomeRefresh("drink");  // ↳ Herd und Spüle im Eigenheim nach dem Umzug, sonst Landhaus und Brunnen.
        Button(917,613,372,44,$"{(stove!=null?"Kochen im Eigenheim":"Mahlzeit am Haus")}   ·   {Euro.Show(Valley.MealPrice)}",()=>App.Provision("meal"),  // ↳ Gleiche Buchung „Verpflegung“ an Herd oder Landhaus.
            blocked:(!busy&&F.Money>=Valley.MealPrice&&S.Body.Hunger>=1)?null:busy?"Warte bis zum Arbeitsende.":S.Body.Hunger<1?"Du hast keinen Hunger.":$"Es fehlen {Bloom.Euro.Show(Valley.MealPrice-F.Money)}. Prüfe die Hofkasse.",control:"Mahlzeit");  // ↳ Übergibt (!busy&&F.Money>=Valley.MealPrice&&S.Body…
        Button(917,666,372,44,tap!=null?$"Trinken   ·   {tap.Label} im Eigenheim":$"Trinken   ·   1 l von {Litres(S.Water.Well)} im Brunnen",()=>App.Provision("drink"),  // ↳ Im Eigenheim Leitungswasser, sonst ein Liter aus dem Brunnen.
            blocked:(!busy&&(tap!=null||S.Water.Well>=1)&&S.Body.Thirst>=1)?null:busy?"Warte bis zum Arbeitsende.":S.Body.Thirst<1?"Du hast keinen Durst.":"Im Brunnen fehlt ein Liter Wasser.",control:"Trinken");  // ↳ Leitungswasser braucht keinen Brunnen.
        if(forecast.Items.Length>0||forecast.Demand>0||forecast.Denied>0)  // ↳ Ruft NoticeButton auf, falls forecast.Items.Length>0||forecast…
            NoticeButton(917,719,372,44,"Nachtvorschau im Hofbuch",()=>OpenReview(2,true),due>0,control:"Nachtvorschau");  // ↳ Ruft NoticeButton auf
        else T("Essen und Trinken sind eigene Aufträge.",917,743,375,16,Fade);  // ↳ Führt den Alternativzweig aus
    }  // ↳ Ende von RestWindow

    void GoodMorning(){  // ↳ Definiert die Aktion GoodMorning
        string icon=F.Weather=="sun"?"sun":"spring";  // ↳ Initialisiert icon mit je nach F.Weather=="sun" entweder "sun" oder "spring"
        string text=Valley.Content.Weather[F.Weather]+"   ·   "+F.Stamp;  // ↳ Initialisiert text mit Valley.Content.Weather[F.Weather]+" · "+F…
        string action="Talbote";  // ↳ Initialisiert action mit "Talbote"
        Action go=()=>App.Open("paper");  // ↳ Initialisiert go mit ()=>App.Open("paper")
        int ready=F.Tiles.Count(t=>t.Ready);  // ↳ Initialisiert ready mit F.Tiles.Count(t=>t.Ready)
        var ripe=F.Tiles.FirstOrDefault(t=>t.Ready);  // ↳ Initialisiert ripe mit den ersten Treffer oder den Standardwert aus F.Tiles
        int eggs=S.Flocks.Sum(f=>f.Eggs.Count);  // ↳ Initialisiert eggs mit die Summe für S.Flocks
        if(F.World.Open is {} o&&V.AvailableStock(o.K,o.Grade)>=o.N){  // ↳ Führt den Zweig aus, wenn F.World.Open is {} o&&V.AvailableStock(o…
            icon=o.K;action="Angebot";  // ↳ Setzt icon auf o.K
            text=$"{Valley.Content.Buyers[o.Buyer].Name} bietet {Euro.Show(o.Reward)} für {o.N} × {Valley.Content.Goods[o.K].Name}";  // ↳ Setzt text auf $"{Valley.Content.Buyers[o.Buyer].Name}…
            go=()=>App.Open("village");  // ↳ Setzt go auf ()=>App.Open("village")
        }else if(ripe!=null){  // ↳ Ende von Bedingung F.World.Open is {} o&&V…
            icon=ripe.Crop;action="Zum Beet";  // ↳ Setzt icon auf ripe.Crop
            text=ready==1?$"{Valley.Content.Goods[icon].Name} ist erntereif":$"{ready} Beete sind erntereif";  // ↳ Setzt text auf je nach ready==1 entweder $"{Valley.Content… oder $"{ready} Beete…
            go=()=>App.Inspect(ripe.Id,true);  // ↳ Setzt go auf ()=>App.Inspect(ripe.Id,true)
        }else if(eggs>0){  // ↳ Ende von Bedingung ripe!=null
            icon="egg";action="Zum Stall";text=eggs==1?"Ein Ei liegt im Nest":$"{eggs} Eier zum Einsammeln";  // ↳ Setzt icon auf "egg"
            go=()=>App.Inspect(S.Flocks.First(f=>f.Eggs.Count>0).Id,true);  // ↳ Setzt go auf ()=>App.Inspect(S.Flocks.First(f=>f.Eggs…
        }else if(F.Tiles.FirstOrDefault(t=>S.Water.Need(t)>0) is {} dry){  // ↳ Ende von Bedingung eggs>0
            icon=dry.Crop;action="Zum Beet";text=$"{Valley.Content.Goods[icon].Name} braucht Wasser";  // ↳ Setzt icon auf dry.Crop
            go=()=>App.Inspect(dry.Id,true);  // ↳ Setzt go auf ()=>App.Inspect(dry.Id,true)
        }else if(F.Tiles.Any(t=>t.Crop!="")){  // ↳ Ende von Bedingung F.Tiles.FirstOrDefault(t=>S…
            int plants=F.Tiles.Count(t=>t.Crop!="");  // ↳ Initialisiert plants mit F.Tiles.Count(t=>t.Crop!="")
            action="Reife";text=plants==1?"Ein Beet wächst weiter":$"{plants} Beete im Wachstum";  // ↳ Setzt action auf "Reife"
            go=()=>{App.WakeTime=0;App.Overlay="ready";};  // ↳ Setzt go auf ()=>{App.WakeTime=0;App.Overlay="ready";}
        }  // ↳ Ende von Bedingung F.Tiles.Any(t=>t.Crop!="")
        if(action=="Zum Beet"&&F.Tiles.Count(t=>t.Crop!="")>1){  // ↳ Führt den Zweig aus, wenn action=="Zum Beet"&&F.Tiles.Count(t=>t…
            action="Morgenrunde";  // ↳ Setzt action auf "Morgenrunde"
            go=()=>OpenMorning();  // ↳ Setzt go auf ()=>OpenMorning()
        }  // ↳ Ende von Bedingung action=="Zum Beet"&&F.Tiles…
        string greeting=F.Minutes switch{>=300 and <720=>"Guten Morgen",>=720 and <1080=>"Guten Tag",_=>"Willkommen zurück"};  // ↳ Initialisiert greeting mit den passenden Fall für F.Minutes
        float y=StylePrefs.Still?114:114-14*Math.Clamp((App.WakeTime-11.7f)/.3f,0,1);  // ↳ Initialisiert y mit je nach StylePrefs.Still entweder 114 oder 114-14*Math.Clamp…
        Card(431,y,575,83,Milk,16);Icon(icon,472,y+42,54);  // ↳ Ruft Card auf
        T(greeting+", "+S.Name,514,y+25,286,19,Green,false,true);  // ↳ Ruft T auf
        T(text,514,y+56,286,17,Ink);  // ↳ Ruft T auf
        Button(816,y+20,123,43,action,go,true,control:"Aufwachhinweis");  // ↳ Bietet „Aufwachhinweis“ als Aktion an
        Button(949,y+20,40,43,"×",()=>App.WakeTime=0,control:"Hinweis schließen");  // ↳ Bietet „×“ als Aktion an
    }  // ↳ Ende von GoodMorning

    void Night(){  // ↳ Definiert die Aktion Night
        dead.Add(new(0,0,1600,900));  // ↳ Ergänzt new(0,0,1600,900) in dead
        var order=V.Player.Jobs[0];  // ↳ Initialisiert order mit V.Player.Jobs[0]
        var b=S.Body;  // ↳ Initialisiert b mit S.Body
        Card(318,727,964,133,Pine,19);  // ↳ Ruft Card auf
        T(Clock(F.Minutes),347,774,162,36,Milk,false,true);  // ↳ Ruft T auf
        string status=App.Paused?"Pause":V.Sleeping?S.Name+" ruht sich aus":S.Name+" geht nach Hause";  // ↳ Initialisiert status mit je nach App.Paused entweder "Pause" oder V.Sleeping?S.Name…
        T(status,519,764,444,21,Ochre,false,true);  // ↳ Ruft T auf
        T($"Tag {F.Day}    /    Wecker   {Clock(order.Units)}    /    noch {Period(V.Remaining)}",519,799,449,17,Sub);  // ↳ Ruft T auf
        T($"Müdigkeit   {b.Fatigue:0} %      Hunger   {b.Hunger:0} %      Durst   {b.Thirst:0} %",347,835,616,16,Milk);  // ↳ Ruft T auf
        Button(967,767,122,48,App.Paused?"Weiter":"Pause",()=>App.Paused=!App.Paused,false,true,true);  // ↳ Ruft Button auf
        Button(1101,767,154,48,V.Sleeping?"Aufstehen":"Abbrechen",App.GetUp,true,control:"Aufstehen");  // ↳ Bietet „Aufstehen“ als Aktion an
    }  // ↳ Ende von Night
}  // ↳ Ende von Hud
