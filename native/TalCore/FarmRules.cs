using Bloom;
using static Bloom.Result;
namespace Tal;

// Betriebsregeln (BP-079.01), erste Stufe: Regeln mit Auslöser, Grenze, Tageslimit und Verlauf, die als
// Hinweis in der Hofpost melden. Eine Regel prüft zu jeder vollen Stunde ihren Auslöser. Sie reserviert
// nichts und handelt nicht selbst, deshalb kann sie weder doppelt buchen noch eine Schleife auslösen. Vorschlag
// mit Bestätigung, teilautomatische und automatische Ausführung folgen in späteren Stufen.
public sealed class FarmRule
{
    public string Id{get;set;}="";
    // dry: Feuchte eines bepflanzten Beets unter der Grenze in Prozent. seeds: Samen im Vorrat unter der Grenze.
    // ripe: mindestens so viele erntereife Beete. well: Liter im Brunnen unter der Grenze. store: Lager ab der
    // Grenze in Prozent belegt. cash: Kasse unter der Grenze in Euro.
    public string Trigger{get;set;}="";
    public int Limit{get;set;}
    // Höchstens so viele Meldungen dieser Regel an einem Spieltag.
    public int Daily{get;set;}=1;
    public bool On{get;set;}=true;
}

public sealed record RuleRun(int Day,int Minute,string Rule,string Text,int Site);

public sealed class RuleBook
{
    public const int MaxRules=12,MaxLog=60;
    public List<FarmRule> Rules{get;set;}=[];
    public List<RuleRun> Log{get;set;}=[];
    public int Next{get;set;}=1;

    public static readonly string[] Triggers=["dry","seeds","ripe","well","store","cash"];
    public static (int Min,int Max) Range(string trigger)=>trigger switch{
        "dry"=>(5,95),"seeds"=>(1,99),"ripe"=>(1,50),"well"=>(5,70),"store"=>(50,100),"cash"=>(5,1000),_=>(0,-1)};

    // Nummer einer Regel aus ihrer Kennung "r<n>", sonst 0.
    public static int Number(string id)=>id.Length>1&&id[0]=='r'&&int.TryParse(id.AsSpan(1),out int n)&&id==$"r{n}"?n:0;

    public static bool Valid(State s){
        if(s.Rules is not {} book)return true;
        var ids=book.Rules.Select(r=>r.Id).ToList();
        return book.Rules.Count<=MaxRules&&book.Log.Count<=MaxLog&&book.Next is >=1 and <=1_000_000&&
            ids.Distinct().Count()==ids.Count&&
            book.Rules.All(r=>Triggers.Contains(r.Trigger)&&Number(r.Id) is var n&&n>=1&&n<book.Next&&
                r.Limit>=Range(r.Trigger).Min&&r.Limit<=Range(r.Trigger).Max&&r.Daily is >=1 and <=3)&&
            book.Log.All(e=>e.Day>=1&&e.Day<=s.Farm.Day&&e.Minute is >=0 and <1440&&e.Text.Length is >0 and <=512&&e.Site>=0&&
                Number(e.Rule) is var n&&n>=1&&n<book.Next)&&
            book.Log.Zip(book.Log.Skip(1)).All(p=>(p.First.Day,p.First.Minute).CompareTo((p.Second.Day,p.Second.Minute))<=0);
    }
}

public sealed partial class Valley
{
    public IReadOnlyList<FarmRule> FarmRules=>S.Rules?.Rules??(IReadOnlyList<FarmRule>)Array.Empty<FarmRule>();
    public IReadOnlyList<RuleRun> RuleLog=>S.Rules?.Log??(IReadOnlyList<RuleRun>)Array.Empty<RuleRun>();

    public static string RuleTitle(FarmRule r)=>r.Trigger switch{
        "dry"=>$"Beet unter {r.Limit} % Feuchte",
        "seeds"=>$"Saatvorrat unter {r.Limit} Samen",
        "ripe"=>r.Limit==1?"Ein Beet erntereif":$"{r.Limit} Beete erntereif",
        "well"=>$"Brunnen unter {r.Limit} l",
        "store"=>$"Lager ab {r.Limit} % belegt",
        "cash"=>$"Kasse unter {r.Limit} €",
        _=>r.Trigger
    };

    public Result AddRule(string trigger,int limit,int daily=1){
        if(!RuleBook.Triggers.Contains(trigger))return No("Diesen Auslöser kennt der Hof nicht.");
        var (min,max)=RuleBook.Range(trigger);
        if(limit<min||limit>max)return No($"Die Grenze liegt zwischen {min} und {max}.");
        if(daily is <1 or >3)return No("Eine Regel meldet sich höchstens dreimal am Tag.");
        var book=S.Rules;
        if(book!=null&&book.Rules.Count>=RuleBook.MaxRules)return No($"Der Hof führt höchstens {RuleBook.MaxRules} Regeln.");
        if(book!=null&&book.Rules.Any(r=>r.Trigger==trigger&&r.Limit==limit))return No("Diese Regel gibt es schon.");
        book=S.Rules??=new();
        var rule=new FarmRule{Id=$"r{book.Next++}",Trigger=trigger,Limit=limit,Daily=daily};
        book.Rules.Add(rule);Revision++;
        return Yes($"Regel „{RuleTitle(rule)}“ meldet sich in der Hofpost.");
    }

    public Result SwitchRule(string id,bool on){
        if(S.Rules?.Rules.FirstOrDefault(r=>r.Id==id) is not {} rule)return No("Diese Regel gibt es nicht.");
        if(rule.On==on)return No(on?"Die Regel ist schon an.":"Die Regel ist schon aus.");
        rule.On=on;Revision++;
        return Yes(on?$"Regel „{RuleTitle(rule)}“ ist wieder an.":$"Regel „{RuleTitle(rule)}“ ruht.");
    }

    public Result RemoveRule(string id){
        if(S.Rules?.Rules.FirstOrDefault(r=>r.Id==id) is not {} rule)return No("Diese Regel gibt es nicht.");
        S.Rules.Rules.Remove(rule);Revision++;
        // Der Verlauf bleibt, damit frühere Meldungen nachvollziehbar sind.
        return Yes($"Regel „{RuleTitle(rule)}“ entfernt.");
    }

    // Wird aus Advance mit der Uhrzeit vor und nach dem Teilschritt aufgerufen. Prüft genau einmal je volle Stunde.
    internal void RulesBetween(double from,double to){
        if(S.Rules is not {Rules.Count:>0})return;
        if(Math.Floor(to/60)<=Math.Floor(from/60))return;
        CheckRules();
    }

    // Prüft alle eingeschalteten Regeln und gibt zurück, wie viele sich gemeldet haben.
    public int CheckRules(){
        if(S.Rules is not {} book)return 0;
        int fired=0,minute=Math.Clamp((int)F.Minutes,0,1439);
        foreach(var rule in book.Rules){
            if(!rule.On||book.Log.Count(e=>e.Day==F.Day&&e.Rule==rule.Id)>=rule.Daily)continue;
            if(RuleHit(rule) is not {} hit)continue;
            // Derselbe Befund meldet sich am selben Tag nur einmal, auch wenn das Tageslimit höher ist.
            if(book.Log.Any(e=>e.Day==F.Day&&e.Rule==rule.Id&&e.Site==hit.Site&&e.Text==hit.Text))continue;
            AddNotice(hit.Text,hit.Kind,hit.Site);
            book.Log.Add(new(F.Day,minute,rule.Id,hit.Text,hit.Site));
            if(book.Log.Count>RuleBook.MaxLog)book.Log.RemoveRange(0,book.Log.Count-RuleBook.MaxLog);
            fired++;
        }
        return fired;
    }

    (string Text,int Site,BulletinKind Kind)? RuleHit(FarmRule rule){
        switch(rule.Trigger){
            case "dry":{
                var bed=F.Tiles.Where(t=>t.Crop!=""&&!t.Ready&&Game.Moisture(t)<rule.Limit)
                    .OrderBy(t=>Game.Moisture(t)).ThenBy(t=>t.Id).FirstOrDefault();
                if(bed==null)return null;
                int dry=F.Tiles.Count(t=>t.Crop!=""&&!t.Ready&&Game.Moisture(t)<rule.Limit);
                string more=dry>1?$" Insgesamt {dry} Beete liegen darunter.":"";
                return ($"Regel: {Content.Goods[bed.Crop].Name} auf Beet {bed.Id} hat {Game.Moisture(bed)} % Feuchte, unter {rule.Limit} %.{more}",bed.Id,BulletinKind.Warning);
            }
            case "seeds":{
                int seeds=F.Seeds.Values.Sum();
                if(seeds>=rule.Limit)return null;
                return ($"Regel: Im Vorrat liegen noch {seeds} Samen, unter {rule.Limit}. Der Fachmarkt liefert Saatgut nach.",0,BulletinKind.Supply);
            }
            case "ripe":{
                int ready=F.Tiles.Count(t=>t.Ready);
                if(ready<rule.Limit)return null;
                var first=F.Tiles.Where(t=>t.Ready).OrderBy(t=>t.Id).First();
                return ($"Regel: {ready} {(ready==1?"Beet ist":"Beete sind")} erntereif, zuerst Beet {first.Id}.",first.Id,BulletinKind.Harvest);
            }
            case "well":{
                decimal well=S.Water.Well;
                if(well>=rule.Limit)return null;
                return ($"Regel: Im Brunnen stehen noch {Measures.Show(well,Unit.Litre)}, unter {rule.Limit} l.",0,BulletinKind.Warning);
            }
            case "store":{
                int room=Capacity,share=room>0?Stock*100/room:100;
                if(share<rule.Limit)return null;
                return ($"Regel: Das Lager ist zu {share} % belegt, Grenze {rule.Limit} %.",0,BulletinKind.Supply);
            }
            case "cash":{
                if(F.Money>=rule.Limit)return null;
                return ($"Regel: In der Kasse liegen {Euro.Show(F.Money)}, unter {rule.Limit} €.",0,BulletinKind.Warning);
            }
            default:return null;
        }
    }
}
