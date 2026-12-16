using Bloom;
using Godot;
namespace Tal;

public partial class Main
{
    internal int WakeMinute=420;
    internal bool Tomorrow=true;
    internal void GetUp(){
        Act(V.Wake(),true);Paused=false;Save(false);
    }
    internal void Provision(string action){
        if(!Act(V.Refresh(action)))return;
        Open("");Paused=false;World.Track(V.Player);
    }
    void RestInput(InputEvent e){
        if(e is InputEventKey {Pressed:true,Echo:false} k){
            if(k.Keycode==Key.Escape)GetUp();
            else if(k.Keycode==Key.Space)Paused=!Paused;
            else if(k.Keycode==Key.F5)Save();
            else if(k.Keycode==Key.F11)DisplayServer.WindowSetMode(DisplayServer.WindowGetMode()==DisplayServer.WindowMode.Fullscreen?DisplayServer.WindowMode.Windowed:DisplayServer.WindowMode.Fullscreen);
        }
        if(e is InputEventMouseButton {Pressed:true,ButtonIndex:MouseButton.Left} m&&Ui.Click(m.Position)&&Sound)Audio.Click();
        GetViewport().SetInputAsHandled();
    }
}

public partial class Hud
{
    static string Clock(double minute)=>$"{(int)minute/60:00}:{(int)minute%60:00}";
    static string Period(double minutes){
        int n=(int)Math.Round(minutes);
        return $"{n/60} h {n%60:00} min";
    }
    void WakeControl(){
        const string id="wake";
        var s=Field(id,new(366,371,418,39),"Aufstehzeit in Fünf-Minuten-Schritten. Pfeiltasten zur Feinwahl.",()=>{
            var slider=new HSlider{MinValue=0,MaxValue=1435,Step=5,Scrollable=false};
            slider.ValueChanged+=v=>Change(id,(int)v);
            return slider;
        });
        changes[id]=v=>App.WakeMinute=Math.Clamp(v,0,1435);
        s.SetValueNoSignal(App.WakeMinute);
        Button(309,370,44,40,"−",()=>App.WakeMinute-=5,
            blocked:(App.WakeMinute>0)?null:"Früheste Weckzeit erreicht.",control:"Früher");
        Button(798,370,44,40,"+",()=>App.WakeMinute+=5,
            blocked:(App.WakeMinute<1435)?null:"Späteste Weckzeit erreicht.",control:"Später");
        T("00:00",366,429,86,15,Fade);
        T("12:00",525,429,98,15,Fade,true);
        T("23:55",688,429,96,15,Fade,false,false,true);
    }
    void Needs(Condition body,Condition after,bool plan){
        int y=292;
        foreach(var (label,v,next) in new[]{("Müdigkeit",body.Fatigue,after.Fatigue),("Hunger",body.Hunger,after.Hunger),("Durst",body.Thirst,after.Thirst)}){
            T(label,917,y,202,18,Ink);
            T(plan?$"{v:0} %   →   {next:0} %":$"{v:0} %",1124,y,164,18,next>=75?Rust:Green,false,true,true);
            Box(917,y+20,372,10,new("dee5dc"),5);
            if(next>0)Box(917,y+20,Math.Max(2,3.72f*(float)next),10,next>=75?Rust:Green,5);
            if(plan)DrawLine(new(917+(float)v*3.72f,y+14),new(917+(float)v*3.72f,y+35),Ink,2);
            y+=65;
        }
    }
    void RestWindow(){
        int day=F.Day+(App.Tomorrow?1:0);
        bool busy=V.Busy||V.Helper.Next!=null||V.Player.Next!=null;
        var plan=V.PlanRest(day,App.WakeMinute);
        Modal(274,85,1052,720,$"{S.Name}    /    Tag {F.Day}    /    {Clock(F.Minutes)} Uhr","Ausruhen");
        T("Aufstehen",309,231,173,23,Ink,false,true);
        ChoiceButton(515,207,155,47,"Heute",()=>App.Tomorrow=false,!App.Tomorrow);
        ChoiceButton(682,207,160,47,"Morgen",()=>App.Tomorrow=true,App.Tomorrow);
        Box(309,270,533,83,Pine,15);
        T(Clock(App.WakeMinute),330,311,203,42,Milk,false,true);
        T(plan==null?"Zeitraum prüfen":Period(plan.Sleep)+" Ruhe",511,297,303,19,Ochre,false,false,true);
        T(plan==null?"":plan.Walk>.01?$"Heimweg ca. {Math.Ceiling(plan.Walk)} min":"Du bist am Haus",511,328,303,16,Sub,false,false,true);
        WakeControl();
        T("Auf dem Hof",309,477,276,22,Ink,false,true);
        T(F.Stamp,568,477,274,16,Green,false,false,true);
        var forecast=nightReview??=V.ForecastNight();
        int ready=F.Tiles.Count(t=>t.Ready),dry=F.Tiles.Count(t=>t.Crop!=""&&!t.Ready&&!V.Game.Wet(t)),due=forecast.Loss;
        T($"{ready} Beete erntereif    ·    {dry} trocken    ·    {due} gefährdet",309,518,532,18,Ink);
        T($"Heute   {Cash(F.Log.Gain-F.Log.Cost)}     /     {S.Water.Daily} l Wasser     /     Morgen   {Valley.Content.Weather[F.Forecast]}",309,554,532,17,Green);
        string info=busy?"Warte, bis die laufenden Arbeiten abgeschlossen sind.":plan==null?
            "Die Zeit reicht für den Heimweg und die Ruhe nicht aus. Wähle eine spätere Uhrzeit oder morgen.":
            !App.Tomorrow?"Kurze Ruhe am selben Tag. Erst um Mitternacht wachsen Pflanzen und die Tagesbilanz wird gebucht.":
            MissingCare>0?$"In {MissingCare} Ställen fehlen Futter oder Wasser. Vor Mitternacht versorgen, damit die Tiere Eier legen.":
            due>0?$"Bei gleichem Bestand verderben um Mitternacht {due} Stück. Davon kommen {forecast.Recovered} in die Sammelbox.":
            forecast.Saved>0?$"Die Kühlung verlängert heute die Haltbarkeit von {forecast.Saved} Stück. Stromkosten für alle Kühlorte zusammen {Euro.Show(forecast.Cost)}.":
            "Die Welt läuft weiter. Um Mitternacht wachsen versorgte Pflanzen. Wetter, Stall und Markt wechseln zum neuen Tag.";
        Hint(info,309,606,524,busy||plan==null||App.Tomorrow&&(due>0||MissingCare>0)?Rust:Fade,18,24);
        Button(309,704,213,54,MissingCare>0?"Ställe prüfen":"Zurück zum Hof",()=>App.Open(MissingCare>0?"farm":""));
        Button(544,704,298,54,"Bis "+Clock(App.WakeMinute)+" ausruhen",App.EndDay,
            blocked:(plan!=null)?null:info,primary:true,control:"Ruhe beginnen");
        DrawLine(new(879,213),new(879,763),Line,1.4f);
        T(plan==null?"Deine Bedürfnisse":"Jetzt und beim Aufstehen",917,231,383,22,Ink,false,true);
        Needs(S.Body,plan?.AtWake??S.Body,plan!=null);
        Hint("Über 75 % sinkt das Tempo bei der Gartenarbeit um bis zu 20 %. Schlaf lindert Müdigkeit.",917,486,377,Fade,16,21);
        var food=V.Snack();
        Button(917,560,372,44,food==null?"Keine frische Ernte":$"1 × {Valley.Content.Goods[food.K].Name} essen",()=>App.Provision("snack"),
            blocked:(!busy&&food!=null&&S.Body.Hunger>=1)?null:busy?"Warte bis zum Arbeitsende.":food==null?"Keine freie essbare Ernte am Haus.":"Du hast keinen Hunger.",control:"Ernte essen");
        Button(917,613,372,44,$"Mahlzeit am Haus   ·   {Euro.Show(Valley.MealPrice)}",()=>App.Provision("meal"),
            blocked:(!busy&&F.Money>=Valley.MealPrice&&S.Body.Hunger>=1)?null:busy?"Warte bis zum Arbeitsende.":S.Body.Hunger<1?"Du hast keinen Hunger.":$"Es fehlen {Bloom.Euro.Show(Valley.MealPrice-F.Money)}. Prüfe die Hofkasse.",control:"Mahlzeit");
        Button(917,666,372,44,$"Trinken   ·   1 l von {Litres(S.Water.Well)} im Brunnen",()=>App.Provision("drink"),
            blocked:(!busy&&S.Water.Well>=1&&S.Body.Thirst>=1)?null:busy?"Warte bis zum Arbeitsende.":S.Body.Thirst<1?"Du hast keinen Durst.":"Im Brunnen fehlt ein Liter Wasser.",control:"Trinken");
        if(forecast.Items.Length>0||forecast.Demand>0||forecast.Denied>0)
            NoticeButton(917,719,372,44,"Nachtvorschau im Hofbuch",()=>OpenReview(2,true),due>0,control:"Nachtvorschau");
        else T("Essen und Trinken sind eigene Aufträge.",917,743,375,16,Fade);
    }

    void GoodMorning(){
        string icon=F.Weather=="sun"?"sun":"spring";
        string text=Valley.Content.Weather[F.Weather]+"   ·   "+F.Stamp;
        string action="Talbote";
        Action go=()=>App.Open("paper");
        int ready=F.Tiles.Count(t=>t.Ready);
        var ripe=F.Tiles.FirstOrDefault(t=>t.Ready);
        int eggs=S.Flocks.Sum(f=>f.Eggs.Count);
        if(F.World.Open is {} o&&V.AvailableStock(o.K,o.Grade)>=o.N){
            icon=o.K;action="Angebot";
            text=$"{Valley.Content.Buyers[o.Buyer].Name} bietet {Euro.Show(o.Reward)} für {o.N} × {Valley.Content.Goods[o.K].Name}";
            go=()=>App.Open("village");
        }else if(ripe!=null){
            icon=ripe.Crop;action="Zum Beet";
            text=ready==1?$"{Valley.Content.Goods[icon].Name} ist erntereif":$"{ready} Beete sind erntereif";
            go=()=>App.Inspect(ripe.Id,true);
        }else if(eggs>0){
            icon="egg";action="Zum Stall";text=eggs==1?"Ein Ei liegt im Nest":$"{eggs} Eier zum Einsammeln";
            go=()=>App.Inspect(S.Flocks.First(f=>f.Eggs.Count>0).Id,true);
        }else if(F.Tiles.FirstOrDefault(t=>S.Water.Need(t)>0) is {} dry){
            icon=dry.Crop;action="Zum Beet";text=$"{Valley.Content.Goods[icon].Name} braucht Wasser";
            go=()=>App.Inspect(dry.Id,true);
        }else if(F.Tiles.Any(t=>t.Crop!="")){
            int plants=F.Tiles.Count(t=>t.Crop!="");
            action="Reife";text=plants==1?"Ein Beet wächst weiter":$"{plants} Beete im Wachstum";
            go=()=>{App.WakeTime=0;App.Overlay="ready";};
        }
        if(action=="Zum Beet"&&F.Tiles.Count(t=>t.Crop!="")>1){
            action="Morgenrunde";
            go=()=>OpenMorning();
        }
        string greeting=F.Minutes switch{>=300 and <720=>"Guten Morgen",>=720 and <1080=>"Guten Tag",_=>"Willkommen zurück"};
        float y=StylePrefs.Still?114:114-14*Math.Clamp((App.WakeTime-11.7f)/.3f,0,1);
        Card(431,y,575,83,Milk,16);Icon(icon,472,y+42,54);
        T(greeting+", "+S.Name,514,y+25,286,19,Green,false,true);
        T(text,514,y+56,286,17,Ink);
        Button(816,y+20,123,43,action,go,true,control:"Aufwachhinweis");
        Button(949,y+20,40,43,"×",()=>App.WakeTime=0,control:"Hinweis schließen");
    }

    void Night(){
        dead.Add(new(0,0,1600,900));
        var order=V.Player.Jobs[0];
        var b=S.Body;
        Card(318,727,964,133,Pine,19);
        T(Clock(F.Minutes),347,774,162,36,Milk,false,true);
        string status=App.Paused?"Pause":V.Sleeping?S.Name+" ruht sich aus":S.Name+" geht nach Hause";
        T(status,519,764,444,21,Ochre,false,true);
        T($"Tag {F.Day}    /    Wecker   {Clock(order.Units)}    /    noch {Period(V.Remaining)}",519,799,449,17,Sub);
        T($"Müdigkeit   {b.Fatigue:0} %      Hunger   {b.Hunger:0} %      Durst   {b.Thirst:0} %",347,835,616,16,Milk);
        Button(967,767,122,48,App.Paused?"Weiter":"Pause",()=>App.Paused=!App.Paused,false,true,true);
        Button(1101,767,154,48,V.Sleeping?"Aufstehen":"Abbrechen",App.GetUp,true,control:"Aufstehen");
    }
}
