using Bloom;  // ↳ Importiert Bloom
using static Bloom.Result;  // ↳ Importiert Bloom.Result
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public readonly record struct Condition(double Hunger,double Thirst,double Fatigue)  // ↳ Definiert den Datensatz Condition
{  // ↳ Beginn von Condition
    public bool Valid=>Hunger is >=0 and <=100 && Thirst is >=0 and <=100 && Fatigue is >=0 and <=100;  // ↳ Valid liefert Hunger is >=0 and <=100 && Thirst is >=0…
    public double WorkRate=>1-Math.Max(0,Math.Max(Fatigue,Math.Max(Hunger,Thirst))-75)*.008;  // ↳ WorkRate liefert 1-Math.Max(0,Math.Max(Fatigue,Math.Max…
    public Condition After(double minutes,bool asleep){  // ↳ Definiert After mit Rückgabetyp Condition
        double hours=minutes/60;  // ↳ Initialisiert hours mit minutes/60
        return new(Math.Min(100,Hunger+hours*(asleep?1.8:2.6)),  // ↳ Liefert eine neue Instanz mit (Math.Min(100,Hunger+hours*(asleep?1.8:2.6…
            Math.Min(100,Thirst+hours*(asleep?2.5:4)),  // ↳ Übergibt Math.Min(100,Thirst+hours*(asleep?2.5:4))
            Math.Clamp(Fatigue+hours*(asleep?-12.5:5),0,100));  // ↳ Übergibt Math.Clamp(Fatigue+hours*(asleep?-12.5:5)…
    }  // ↳ Ende von After
}  // ↳ Ende von Condition
public sealed record RestPlan(int Day,int Minute,double Walk,double Sleep,Condition AtWake);  // ↳ Definiert den Datensatz RestPlan
public sealed partial class Valley  // ↳ Definiert die Klasse Valley
{  // ↳ Beginn von Valley
    public bool Resting=>Player.Jobs.FirstOrDefault()?.Tool=="rest";  // ↳ Resting liefert Player.Jobs.FirstOrDefault()?.Tool=="rest"
    public bool Sleeping=>Resting&&Player.At==Home.Door&&Player.Next==null;  // ↳ Sleeping liefert Resting&&Player.At==Home.Door&&Player.Next…
    public double Remaining=>Resting?(Player.Jobs[0].WakeDay-F.Day)*1440+Player.Jobs[0].Units-F.Minutes:0;  // ↳ Remaining liefert je nach Resting entweder (Player.Jobs[0]… oder 0
    public bool HelperPresent=>Shift||Helper.Next!=null||Helper.Jobs.Count>0;  // ↳ HelperPresent liefert Shift||Helper.Next!=null||Helper.Jobs…
    public const decimal MealPrice=3;  // ↳ Initialisiert MealPrice mit 3

    public RestPlan? PlanRest(int day,int minute){  // ↳ Definiert PlanRest mit Rückgabetyp RestPlan?
        if(Busy||Player.Next!=null||Helper.Next!=null||day<F.Day||day>F.Day+1||  // ↳ Liefert null, falls Busy||Player.Next!=null||Helper.Next!…
           minute is <0 or >=1440||minute%5!=0)return null;  // ↳ Ergänzt die Bedingung Busy||Player.Next!=null||Helper.Next!…
        var road=Map.Find(Player.At,Home.Door);  // ↳ Initialisiert road mit Map.Find(Player.At,Home.Door)
        if(road==null)return null;  // ↳ Liefert null, falls road==null
        var at=Player.At;  // ↳ Initialisiert at mit Player.At
        double walk=0;  // ↳ Initialisiert walk mit 0
        foreach(var next in road){walk+=Map.Cost(at,next)*ClockRate;at=next;}  // ↳ Verarbeitet jedes next aus road
        // Movement completes on a simulation tick. Leave at least one full minute in bed.
        double sleep=(day-F.Day)*1440+minute-F.Minutes-walk;  // ↳ Initialisiert sleep mit (day-F.Day)*1440+minute-F.Minutes-walk
        if(sleep<1)return null;  // ↳ Liefert null, falls sleep<1
        return new(day,minute,walk,sleep,S.Body.After(walk,false).After(sleep,true));  // ↳ Liefert eine neue Instanz mit (day,minute,walk,sleep,S.Body.After(walk…
    }  // ↳ Ende von PlanRest
    public Result StartRest(int day,int minute){  // ↳ Definiert StartRest mit Rückgabetyp Result
        if(PlanRest(day,minute)==null)return No("Schließe die Arbeit ab oder wähle eine spätere Aufstehzeit.");  // ↳ Ruft No auf, falls PlanRest(day,minute)==null
        Player.Jobs.Add(new("rest",Home.Door,Home.Id,Units:minute){WakeDay=day});  // ↳ Ergänzt new("rest",Home.Door,Home.Id… in Player.Jobs
        Revision++;  // ↳ Erhöht Revision um eins
        return Yes($"Ausruhen bis Tag {day} um {minute/60:00}:{minute%60:00} Uhr");  // ↳ Ruft Yes auf
    }  // ↳ Ende von StartRest
    public Result Wake(){  // ↳ Definiert Wake mit Rückgabetyp Result
        if(!Resting)return No("Keine Ruhezeit aktiv.");  // ↳ Meldet die Ablehnung „Keine Ruhezeit aktiv.“, falls !Resting
        bool slept=Sleeping;  // ↳ Initialisiert slept mit Sleeping
        Player.Jobs.Clear();Player.Road.Clear();Player.Work=0;Revision++;  // ↳ Leert Player.Jobs
        return Yes((slept?"Aufgestanden":"Heimweg beendet")+$"   ·   Tag {F.Day}   ·   {(int)F.Minutes/60:00}:{(int)F.Minutes%60:00} Uhr");  // ↳ Ruft Yes auf
    }  // ↳ Ende von Wake

    // Roh essbar: Baumfrüchte außer der Quitte, dazu Gemüse und Beeren, die man frisch vom Beet isst.
    static bool RawSnack(string k)=>k is "radish" or "tomato" or "carrot" or "berry" or "lettuce" or "cucumber" or "watermelon" or "lambslettuce" or "paprika"||  // ↳ RawSnack liefert k is "radish" or "tomato" or "carrot" or…
        Array.Exists(TreeFruits,t=>t.Key==k&&t.Raw);  // ↳ Ruft Array.Exists auf
    // One free, unreserved unit of fresh produce. The paid meal is always an explicit alternative.
    public Lot? Snack()=>S.Lots.Where(l=>RawSnack(l.K)&&Free(l)>0).OrderBy(l=>l.Until).ThenBy(l=>l.Q).ThenBy(l=>l.Id).FirstOrDefault();  // ↳ Snack liefert den ersten Treffer oder den Standardwert aus S.Lots.Where(l=>RawSnack…
    public Result Refresh(string action){  // ↳ Definiert Refresh mit Rückgabetyp Result
        // A footstep in progress is finished first. Only queued work blocks a break.
        if(Player.Jobs.Count!=0)return No("Erst die aktuelle Arbeit beenden.");  // ↳ Meldet die Ablehnung „Erst die aktuelle Arbeit beenden.“, falls Player.Jobs.Count!=0
        var target=action=="drink"?Well:Home;  // ↳ Initialisiert target mit je nach action=="drink" entweder Well oder Home
        if(action=="drink"){  // ↳ Führt den Zweig aus, wenn action=="drink"
            if(S.Body.Thirst<1||S.Water.Well<1)return No("Kein Durst oder Brunnen leer.");  // ↳ Meldet die Ablehnung „Kein Durst oder Brunnen leer.“, falls S.Body.Thirst<1||S.Water.Well<1
        }else if(action is "meal" or "snack"){  // ↳ Ende von Bedingung action=="drink"
            if(S.Body.Hunger<1)return No("Du bist noch satt.");  // ↳ Meldet die Ablehnung „Du bist noch satt.“, falls S.Body.Hunger<1
            if(action=="meal"&&F.Money<MealPrice)return No("Eine Mahlzeit kostet 3,00 €.");  // ↳ Meldet die Ablehnung „Eine Mahlzeit kostet 3,00 €.“, falls action=="meal"&&F.Money<MealPrice
        }else return No("Unbekannte Verpflegung.");  // ↳ Ende von Bedingung action is "meal" or "snack"
        var lot=action=="snack"?Snack():null;  // ↳ Initialisiert lot mit je nach action=="snack" entweder Snack() oder null
        if(action=="snack"&&lot==null)return No("Kein frisches Obst oder Gemüse im Lager.");  // ↳ Meldet die Ablehnung „Kein frisches Obst oder Gemüse im Lager.“, falls action=="snack"&&lot==null
        if(Map.Find(Player.Next??Player.At,target.Door)==null)return No("Kein Zugang.");  // ↳ Meldet die Ablehnung „Kein Zugang.“, falls Map.Find(Player.Next??Player.At,target…
        Player.Jobs.Add(new(action,target.Door,target.Id,lot?.K??"",lot?.Q??0));  // ↳ Ergänzt new(action,target.Door,target.Id… in Player.Jobs
        Revision++;  // ↳ Erhöht Revision um eins
        return Yes(Label(action)+" vorgemerkt");  // ↳ Ruft Yes auf
    }  // ↳ Ende von Refresh
    internal bool ValidBreak(TaskOrder j){  // ↳ Definiert ValidBreak mit Rückgabetyp bool
        if(Player.Jobs.Count!=1||j.Buyer!=0||j.Request!=0)return false;  // ↳ Liefert false, falls Player.Jobs.Count!=1||j.Buyer!=0||j…
        if(j.Tool=="rest")return j.Id==Home.Id&&j.Goal==Home.Door&&j.K==""&&j.Q==0&&  // ↳ Liefert j.Id==Home.Id&&j.Goal==Home.Door&&j.K=…, falls j.Tool=="rest"
            j.WakeDay>=F.Day&&j.WakeDay<=F.Day+1&&j.Units is >=0 and <1440&&j.Units%5==0&&  // ↳ Verknüpft die Teilausdrücke mit >=
            Remaining>0&&Player.Work==0&&Helper.Jobs.Count==0&&Helper.Next==null;  // ↳ Verknüpft die Teilausdrücke mit >
        if(j.Tool=="drink")return j==new TaskOrder("drink",Well.Door,Well.Id);  // ↳ Liefert j==new TaskOrder("drink",Well.Door,Well.Id…, falls j.Tool=="drink"
        if(j.Tool=="meal")return j==new TaskOrder("meal",Home.Door,Home.Id);  // ↳ Liefert j==new TaskOrder("meal",Home.Door,Home.Id), falls j.Tool=="meal"
        return j.Tool=="snack"&&j.Goal==Home.Door&&j.Id==Home.Id&&j.Units==0&&j.Q is >=0 and <=2&&  // ↳ Liefert j.Tool=="snack"&&j.Goal==Home.Door&&j.Id=…
            RawSnack(j.K)&&AvailableStock(j.K,j.Q)>0;  // ↳ Ruft RawSnack mit j.K auf
    }  // ↳ Ende von ValidBreak
    Result CompleteBreak(TaskOrder j){  // ↳ Definiert CompleteBreak mit Rückgabetyp Result
        if(!ValidBreak(j))return No("Die Vorräte reichen nicht mehr aus.");  // ↳ Meldet die Ablehnung „Die Vorräte reichen nicht mehr aus.“, falls !ValidBreak(j)
        var body=S.Body;  // ↳ Initialisiert body mit S.Body
        if(j.Tool=="drink"){  // ↳ Führt den Zweig aus, wenn j.Tool=="drink"
            if(S.Water.Well<1)return No("Der Brunnen ist leer.");  // ↳ Meldet die Ablehnung „Der Brunnen ist leer.“, falls S.Water.Well<1
            S.Water.Consume(1,WaterOrigin.Well);  // ↳ Ruft S.Water.Consume auf
            S.Body=body with{Thirst=Math.Max(0,body.Thirst-60)};  // ↳ Setzt S.Body auf eine Kopie von body mit angepassten Werten
            return Yes("Am Brunnen getrunken   ·   1 l");  // ↳ Meldet den Erfolg „Am Brunnen getrunken  ·  1 l“
        }  // ↳ Ende von Bedingung j.Tool=="drink"
        if(j.Tool=="meal"){  // ↳ Führt den Zweig aus, wenn j.Tool=="meal"
            if(F.Money<MealPrice)return No("Für die Mahlzeit fehlen 3,00 €.");  // ↳ Meldet die Ablehnung „Für die Mahlzeit fehlen 3,00 €.“, falls F.Money<MealPrice
            Pay("Verpflegung",MealPrice);  // ↳ Ruft Pay auf
        }else{  // ↳ Ende von Bedingung j.Tool=="meal"
            if(!Game.Eat(j.K,j.Q).Ok)return No("Diese Ware ist nicht mehr verfügbar.");  // ↳ Meldet die Ablehnung „Diese Ware ist nicht mehr verfügbar.“, falls !Game.Eat(j.K,j.Q).Ok
            UseLots(j.K,j.Q,1);  // ↳ Ruft UseLots auf
        }  // ↳ Ende von Alternativzweig
        S.Body=body with{Hunger=Math.Max(0,body.Hunger-(j.Tool=="meal"?65:40))};  // ↳ Setzt S.Body auf eine Kopie von body mit angepassten Werten
        return Yes(j.Tool=="meal"?"Mahlzeit   ·   −3,00 €":$"Gegessen   ·   1 × {Content.Goods[j.K].Name}");  // ↳ Ruft Yes auf
    }  // ↳ Ende von CompleteBreak
}  // ↳ Ende von Valley
