using Bloom;
using static Bloom.Result;
namespace Tal;

public readonly record struct Condition(double Hunger,double Thirst,double Fatigue)
{
    public bool Valid=>Hunger is >=0 and <=100 && Thirst is >=0 and <=100 && Fatigue is >=0 and <=100;
    public double WorkRate=>1-Math.Max(0,Math.Max(Fatigue,Math.Max(Hunger,Thirst))-75)*.008;
    public Condition After(double minutes,bool asleep){
        double hours=minutes/60;
        return new(Math.Min(100,Hunger+hours*(asleep?1.8:2.6)),
            Math.Min(100,Thirst+hours*(asleep?2.5:4)),
            Math.Clamp(Fatigue+hours*(asleep?-12.5:5),0,100));
    }
}
public sealed record RestPlan(int Day,int Minute,double Walk,double Sleep,Condition AtWake);
public sealed partial class Valley
{
    public bool Resting=>Player.Jobs.FirstOrDefault()?.Tool=="rest";
    public bool Sleeping=>Resting&&Player.At==Home.Door&&Player.Next==null;
    public double Remaining=>Resting?(Player.Jobs[0].WakeDay-F.Day)*1440+Player.Jobs[0].Units-F.Minutes:0;
    public bool HelperPresent=>Shift||Helper.Next!=null||Helper.Jobs.Count>0;
    public const decimal MealPrice=3;

    public RestPlan? PlanRest(int day,int minute){
        if(Busy||Player.Next!=null||Helper.Next!=null||day<F.Day||day>F.Day+1||
           minute is <0 or >=1440||minute%5!=0)return null;
        var road=Map.Find(Player.At,Home.Door);
        if(road==null)return null;
        var at=Player.At;
        double walk=0;
        foreach(var next in road){walk+=Map.Cost(at,next)*ClockRate;at=next;}
        // Movement completes on a simulation tick. Leave at least one full minute in bed.
        double sleep=(day-F.Day)*1440+minute-F.Minutes-walk;
        if(sleep<1)return null;
        return new(day,minute,walk,sleep,S.Body.After(walk,false).After(sleep,true));
    }
    public Result StartRest(int day,int minute){
        if(PlanRest(day,minute)==null)return No("Schließe die Arbeit ab oder wähle eine spätere Aufstehzeit.");
        Player.Jobs.Add(new("rest",Home.Door,Home.Id,Units:minute){WakeDay=day});
        Revision++;
        return Yes($"Ausruhen bis Tag {day} um {minute/60:00}:{minute%60:00} Uhr");
    }
    public Result Wake(){
        if(!Resting)return No("Keine Ruhezeit aktiv.");
        bool slept=Sleeping;
        Player.Jobs.Clear();Player.Road.Clear();Player.Work=0;Revision++;
        return Yes((slept?"Aufgestanden":"Heimweg beendet")+$"   ·   Tag {F.Day}   ·   {(int)F.Minutes/60:00}:{(int)F.Minutes%60:00} Uhr");
    }

    // Roh essbar: Baumfrüchte außer der Quitte, dazu Gemüse und Beeren, die man frisch vom Beet isst.
    static bool RawSnack(string k)=>k is "radish" or "tomato" or "carrot" or "berry" or "lettuce" or "cucumber" or "watermelon" or "lambslettuce"||
        Array.Exists(TreeFruits,t=>t.Key==k&&t.Raw);
    // One free, unreserved unit of fresh produce. The paid meal is always an explicit alternative.
    public Lot? Snack()=>S.Lots.Where(l=>RawSnack(l.K)&&Free(l)>0).OrderBy(l=>l.Until).ThenBy(l=>l.Q).ThenBy(l=>l.Id).FirstOrDefault();
    public Result Refresh(string action){
        // A footstep in progress is finished first. Only queued work blocks a break.
        if(Player.Jobs.Count!=0)return No("Erst die aktuelle Arbeit beenden.");
        var target=action=="drink"?Well:Home;
        if(action=="drink"){
            if(S.Body.Thirst<1||S.Water.Well<1)return No("Kein Durst oder Brunnen leer.");
        }else if(action is "meal" or "snack"){
            if(S.Body.Hunger<1)return No("Du bist noch satt.");
            if(action=="meal"&&F.Money<MealPrice)return No("Eine Mahlzeit kostet 3,00 €.");
        }else return No("Unbekannte Verpflegung.");
        var lot=action=="snack"?Snack():null;
        if(action=="snack"&&lot==null)return No("Kein frisches Obst oder Gemüse im Lager.");
        if(Map.Find(Player.Next??Player.At,target.Door)==null)return No("Kein Zugang.");
        Player.Jobs.Add(new(action,target.Door,target.Id,lot?.K??"",lot?.Q??0));
        Revision++;
        return Yes(Label(action)+" vorgemerkt");
    }
    internal bool ValidBreak(TaskOrder j){
        if(Player.Jobs.Count!=1||j.Buyer!=0||j.Request!=0)return false;
        if(j.Tool=="rest")return j.Id==Home.Id&&j.Goal==Home.Door&&j.K==""&&j.Q==0&&
            j.WakeDay>=F.Day&&j.WakeDay<=F.Day+1&&j.Units is >=0 and <1440&&j.Units%5==0&&
            Remaining>0&&Player.Work==0&&Helper.Jobs.Count==0&&Helper.Next==null;
        if(j.Tool=="drink")return j==new TaskOrder("drink",Well.Door,Well.Id);
        if(j.Tool=="meal")return j==new TaskOrder("meal",Home.Door,Home.Id);
        return j.Tool=="snack"&&j.Goal==Home.Door&&j.Id==Home.Id&&j.Units==0&&j.Q is >=0 and <=2&&
            RawSnack(j.K)&&AvailableStock(j.K,j.Q)>0;
    }
    Result CompleteBreak(TaskOrder j){
        if(!ValidBreak(j))return No("Die Vorräte reichen nicht mehr aus.");
        var body=S.Body;
        if(j.Tool=="drink"){
            if(S.Water.Well<1)return No("Der Brunnen ist leer.");
            S.Water.Consume(1,WaterOrigin.Well);
            S.Body=body with{Thirst=Math.Max(0,body.Thirst-60)};
            return Yes("Am Brunnen getrunken   ·   1 l");
        }
        if(j.Tool=="meal"){
            if(F.Money<MealPrice)return No("Für die Mahlzeit fehlen 3,00 €.");
            Pay("Verpflegung",MealPrice);
        }else{
            if(!Game.Eat(j.K,j.Q).Ok)return No("Diese Ware ist nicht mehr verfügbar.");
            UseLots(j.K,j.Q,1);
        }
        S.Body=body with{Hunger=Math.Max(0,body.Hunger-(j.Tool=="meal"?65:40))};
        return Yes(j.Tool=="meal"?"Mahlzeit   ·   −3,00 €":$"Gegessen   ·   1 × {Content.Goods[j.K].Name}");
    }
}
