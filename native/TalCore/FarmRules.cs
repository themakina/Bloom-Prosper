using System.Text.Json.Serialization;
using Bloom;
using static Bloom.Result;
namespace Tal;

// Betriebsregeln (BP-079.01): Regeln mit Auslöser, Grenze, Tageslimit und Verlauf, die zu jeder vollen Stunde
// ihren Auslöser prüfen und sich in der Hofpost melden. Zweite Stufe: Regeln für trockene Beete, reife Ernte und
// den leeren Brunnen können ihre Handlung vorschlagen (Gießen, Ernten, Wasserlieferung) oder sie selbst ausführen,
// solange die Kosten des Tages das Kostenlimit der Regel nicht übersteigen. Ausgeführt wird immer über dieselben
// Befehle wie von Hand. Je Handlung und Ort steht höchstens ein Vorschlag offen, deshalb bucht keine zweite Regel
// dasselbe doppelt, und das Tageslimit verhindert Schleifen. Fehlt jemand aus dem Team, kann eine Regel die Vertretung
// vorschlagen oder buchen, über dieselben Befehle wie das Fenster Personal (CoverFor, CoverNote, StandIn). Wird der
// Saatvorrat knapp, kann eine Regel die Saat der Kultur auf den meisten Beeten auf die Einkaufsliste des Fachmarkts setzen
// (SaveBasket). Das kostet nichts, gekauft wird erst im Fachmarkt.
// Trifft der Auslöser eines offenen Vorschlags nicht mehr zu (Beet gegossen, abgeerntet, Brunnen oder Saatvorrat wieder
// über der Grenze), führt die Bestätigung nichts aus, und zur nächsten vollen Stunde entfällt er mit Eintrag im Verlauf.
// Ist das Lager voll, schlägt eine Regel vor, die Ware mit dem meisten freien Vorrat in der eigenen Küche einzukochen
// (Prepare) oder auf dem Markt zum selben Preis wie von Hand zu verkaufen (Offer, Ship). Selbst handelt sie dabei nie.
// Ist für heute Nacht Frost angesagt und fallen Beete im Freiland unter ihre Frostgrenze, kann eine Regel Vlies über
// die gefährdetsten Beete vorschlagen oder bis zum Kostenlimit selbst legen, über dasselbe Angebot wie die Wirkungskette
// Spätfrost (FleeceOffer, ConfirmFleece).
public sealed class FarmRule
{
    public string Id{get;set;}="";
    // dry: Feuchte eines bepflanzten Beets unter der Grenze in Prozent. seeds: Samen im Vorrat unter der Grenze.
    // ripe: mindestens so viele erntereife Beete. well: Liter im Brunnen unter der Grenze. store: Lager ab der
    // Grenze in Prozent belegt. cash: Kasse unter der Grenze in Euro. absent: Jemand mit Vertrag fehlt in einer Schicht,
    // die in höchstens so vielen Stunden beginnt, und noch springt niemand ein. deal: Die nächste Lieferung aus dem
    // Liefervertrag (BP-066.06) ist in höchstens so vielen Tagen fällig, und der freie Vorrat in der Vertragsgüte reicht nicht.
    public string Trigger{get;set;}="";
    public int Limit{get;set;}
    // Höchstens so viele Meldungen dieser Regel an einem Spieltag.
    public int Daily{get;set;}=1;
    public bool On{get;set;}=true;
    // Handlung: null meldet nur, "ask" schlägt sie zur Bestätigung vor, "auto" führt sie selbst aus, solange ihre
    // Kosten mit den heutigen eigenen Ausführungen dieser Regel höchstens Budget Euro betragen.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string? Mode{get;set;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Budget{get;set;}
}

// Act: null Meldung, "ask" Vorschlag, "auto" selbst ausgeführt, "yes" bestätigt, "no" verworfen.
// Deed nennt die Handlung, Spent ihre Kosten.
public sealed record RuleRun(int Day,int Minute,string Rule,string Text,int Site)
{
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string? Act{get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string? Deed{get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public decimal Spent{get;init;}
    // Bestätigen und Verwerfen zählen nicht zum Tageslimit der Regel.
    [JsonIgnore] internal bool Counts=>Act is null or "ask" or "auto";
}

// Offener Vorschlag einer Regel. Er gilt bis zum Abend des Tages, an dem die Regel ihn gemacht hat.
// Person nennt bei einer Vertretung die fehlende Person, sonst steht dort nichts. Beim vollen Lager ist Site die Küche
// (cook) oder der Markt (sell).
public sealed record RuleOffer(string Rule,int Day,int Minute,string Action,int Site,int Litres,decimal Cost,string Text)
{
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string? Person{get;init;}
    // Einkaufsliste: Artikel des Fachmarkts (Saatgut) und Stückzahl. Einkochen: Rezept und verbrauchte Zutaten.
    // Verkauf: Ware und Stückzahl. Vlies: Zahl der Beete.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string? Item{get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Units{get;init;}
    // Einkochen und Verkauf: Güte der Ware. Verkauf: Erlös, den der Markt beim Vorschlag zahlt.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Grade{get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public decimal Price{get;init;}
}

public sealed class RuleBook
{
    // Ein Spieltag bringt höchstens MaxRules × 3 gezählte Meldungen und ebenso viele Bestätigungen oder Verwerfungen.
    // Der Verlauf fasst einen solchen vollen Tag. Weil er zeitlich geordnet ist, kürzt das Abschneiden vorn nur frühere
    // Tage, und Tageslimit, Kostenlimit und "derselbe Befund" zählen immer alle heutigen Einträge.
    public const int MaxRules=12,MaxLog=MaxRules*3*2,MaxOffers=6,MaxBudget=200;
    public List<FarmRule> Rules{get;set;}=[];
    public List<RuleRun> Log{get;set;}=[];
    public int Next{get;set;}=1;
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public List<RuleOffer>? Offers{get;set;}

    public static readonly string[] Modes=["ask","auto"];
    // Handlung je Auslöser. Kasse und Vertrag melden nur. Das volle Lager schafft Platz (room) durch Einkochen oder Verkauf.
    public static string? ActionOf(string trigger)=>trigger switch{"dry"=>"water","seeds"=>"list","ripe"=>"harvest","well"=>"delivery","absent"=>"cover",
        "store"=>"room","frost"=>"fleece",_=>null};
    // Handlung eines Vorschlags zu diesem Auslöser.
    public static bool Acts(string trigger,string action)=>trigger=="store"?action is "cook" or "sell":ActionOf(trigger)==action;
    // Einkochen und Verkauf schlägt eine Regel nur vor. Ausführen bestätigt der Spieler selbst.
    public static bool AskOnly(string trigger)=>trigger=="store";
    public const int MaxUnits=999;
    public const decimal MaxPrice=100_000;
    // Höchstens so viele Beete Vlies in einem Vorschlag, wie das größte Kostenlimit bezahlt.
    public static readonly int MaxFleece=(int)(MaxBudget/FrostLedger.Fee);
    // Handlungen, die Geld kosten. Nur für sie lohnt ein Kostenlimit über 0 €.
    public static bool Paid(string trigger)=>trigger is "well" or "absent" or "frost";

    public static readonly string[] Triggers=["dry","seeds","ripe","well","store","cash","absent","deal","frost"];
    public static (int Min,int Max) Range(string trigger)=>trigger switch{
        "dry"=>(5,95),"seeds"=>(1,99),"ripe"=>(1,50),"well"=>(5,70),"store"=>(50,100),"cash"=>(5,1000),"absent"=>(2,36),"deal"=>(0,6),
        "frost"=>(1,50),_=>(0,-1)};

    // Nummer einer Regel aus ihrer Kennung "r<n>", sonst 0.
    public static int Number(string id)=>id.Length>1&&id[0]=='r'&&int.TryParse(id.AsSpan(1),out int n)&&id==$"r{n}"?n:0;

    public static bool Valid(State s){
        if(s.Rules is not {} book)return true;
        var ids=book.Rules.Select(r=>r.Id).ToList();
        return book.Rules.Count<=MaxRules&&book.Log.Count<=MaxLog&&book.Next is >=1 and <=1_000_000&&
            ids.Distinct().Count()==ids.Count&&
            book.Rules.All(r=>Triggers.Contains(r.Trigger)&&Number(r.Id) is var n&&n>=1&&n<book.Next&&
                r.Limit>=Range(r.Trigger).Min&&r.Limit<=Range(r.Trigger).Max&&r.Daily is >=1 and <=3&&
                (r.Mode==null||Modes.Contains(r.Mode)&&ActionOf(r.Trigger)!=null&&!(r.Mode=="auto"&&AskOnly(r.Trigger)))&&r.Budget is >=0 and <=MaxBudget&&(r.Mode=="auto"||r.Budget==0))&&
            book.Log.All(e=>e.Day>=1&&e.Day<=s.Farm.Day&&e.Minute is >=0 and <1440&&e.Text.Length is >0 and <=512&&e.Site>=0&&
                Number(e.Rule) is var n&&n>=1&&n<book.Next&&e.Act is null or "ask" or "auto" or "yes" or "no"&&
                (e.Deed==null||e.Deed.Length is >0 and <=200)&&e.Spent>=0&&e.Spent<=MaxBudget&&Euro.Valid(e.Spent))&&
            (book.Offers==null||book.Offers.Count is >0 and <=MaxOffers&&
                book.Offers.Select(o=>(o.Action,o.Site,o.Person)).Distinct().Count()==book.Offers.Count&&
                book.Offers.All(o=>book.Rules.Any(r=>r.Id==o.Rule&&r.Mode!=null&&Acts(r.Trigger,o.Action))&&
                    o.Day>=1&&o.Day<=s.Farm.Day&&o.Minute is >=0 and <1440&&o.Site>=0&&
                    o.Litres is >=0 and <=Irrigation.Quota&&(o.Action=="delivery")==(o.Litres>0)&&
                    (o.Action=="cover")==(o.Person is {Length:>0 and <=40})&&
                    (o.Action switch{
                        "list"=>o.Item!=null&&Valley.RangeGoods.TryGetValue(o.Item,out var item)&&item.Kind==SupplyKind.Saatgut&&
                            o.Units>=1&&o.Units<=item.Shelf&&o.Grade==0&&o.Price==0,
                        "cook"=>o.Item!=null&&Valley.Content.Recipe(o.Item)&&o.Units==Valley.Content.Goods[o.Item].Count&&
                            o.Cost==Valley.Content.Goods[o.Item].Cost&&o.Grade is >=0 and <=2&&o.Price==0,
                        "sell"=>o.Item!=null&&Valley.Produce(o.Item)&&o.Units is >=1 and <=MaxUnits&&o.Grade is >=0 and <=2&&
                            o.Price>0&&o.Price<=MaxPrice&&Euro.Valid(o.Price)&&o.Cost==0,
                        "fleece"=>o.Item==null&&o.Site==0&&o.Units>=1&&o.Units<=MaxFleece&&o.Grade==0&&o.Price==0&&
                            o.Cost==Euro.Round(o.Units*FrostLedger.Fee),
                        _=>o.Item==null&&o.Units==0&&o.Grade==0&&o.Price==0})&&
                    o.Cost>=0&&o.Cost<=MaxBudget&&Euro.Valid(o.Cost)&&o.Text.Length is >0 and <=200))&&
            book.Log.Zip(book.Log.Skip(1)).All(p=>(p.First.Day,p.First.Minute).CompareTo((p.Second.Day,p.Second.Minute))<=0);
    }
}

public sealed partial class Valley
{
    public IReadOnlyList<FarmRule> FarmRules=>S.Rules?.Rules??(IReadOnlyList<FarmRule>)Array.Empty<FarmRule>();
    public IReadOnlyList<RuleRun> RuleLog=>S.Rules?.Log??(IReadOnlyList<RuleRun>)Array.Empty<RuleRun>();
    public IReadOnlyList<RuleOffer> RuleOffers=>S.Rules?.Offers??(IReadOnlyList<RuleOffer>)Array.Empty<RuleOffer>();

    public static string ModeName(string? mode)=>mode switch{"ask"=>"Vorschlag","auto"=>"Selbst",_=>"Melden"};
    // Was eine Regel mit diesem Auslöser tun kann, für Fenster und Hinweise.
    public static string ActionName(string trigger)=>RuleBook.ActionOf(trigger) switch{
        "water"=>"Beet gießen","harvest"=>"Beet ernten","delivery"=>"Wasser liefern lassen","cover"=>"Vertretung buchen",
        "list"=>"Saat auf die Einkaufsliste","room"=>"Einkochen oder verkaufen","fleece"=>"Vlies auflegen",_=>""};

    public static string RuleTitle(FarmRule r)=>r.Trigger switch{
        "dry"=>$"Beet unter {r.Limit} % Feuchte",
        "seeds"=>$"Saatvorrat unter {r.Limit} Samen",
        "ripe"=>r.Limit==1?"Ein Beet erntereif":$"{r.Limit} Beete erntereif",
        "well"=>$"Brunnen unter {r.Limit} l",
        "store"=>$"Lager ab {r.Limit} % belegt",
        "cash"=>$"Kasse unter {r.Limit} €",
        "absent"=>$"Ausfall binnen {r.Limit} h",
        "deal"=>r.Limit==0?"Vertragsware fehlt am Liefertag":r.Limit==1?"Vertragsware fehlt 1 Tag vorher":$"Vertragsware fehlt {r.Limit} Tage vorher",
        "frost"=>r.Limit==1?"Frost bedroht ein Beet":$"Frost bedroht {r.Limit} Beete",
        _=>r.Trigger
    };

    static string? ModeBlock(string trigger,string? mode,int budget)=>
        mode!=null&&!RuleBook.Modes.Contains(mode)?"Diese Arbeitsweise kennt der Hof nicht.":
        mode!=null&&RuleBook.ActionOf(trigger)==null?"Für diesen Auslöser gibt es noch keine Handlung. Die Regel meldet sich nur.":
        mode=="auto"&&RuleBook.AskOnly(trigger)?"Einkochen und Verkauf schlägt die Regel nur vor. Ausführen bestätigst du selbst.":
        budget<0||budget>RuleBook.MaxBudget?$"Das Kostenlimit liegt zwischen 0 und {RuleBook.MaxBudget} € am Tag.":
        mode!="auto"&&budget!=0?"Ein Kostenlimit gilt nur, wenn die Regel selbst handelt.":null;

    public Result AddRule(string trigger,int limit,int daily=1,string? mode=null,int budget=0){
        if(!RuleBook.Triggers.Contains(trigger))return No("Diesen Auslöser kennt der Hof nicht.");
        var (min,max)=RuleBook.Range(trigger);
        if(limit<min||limit>max)return No($"Die Grenze liegt zwischen {min} und {max}.");
        if(daily is <1 or >3)return No("Eine Regel meldet sich höchstens dreimal am Tag.");
        if(ModeBlock(trigger,mode,budget) is {} block)return No(block);
        var book=S.Rules;
        if(book!=null&&book.Rules.Count>=RuleBook.MaxRules)return No($"Der Hof führt höchstens {RuleBook.MaxRules} Regeln.");
        if(book!=null&&book.Rules.Any(r=>r.Trigger==trigger&&r.Limit==limit))return No("Diese Regel gibt es schon.");
        book=S.Rules??=new();
        var rule=new FarmRule{Id=$"r{book.Next++}",Trigger=trigger,Limit=limit,Daily=daily,Mode=mode,Budget=budget};
        book.Rules.Add(rule);Revision++;
        return Yes($"Regel „{RuleTitle(rule)}“ {ModeDeed(rule)}.");
    }
    static string ModeDeed(FarmRule r)=>r.Mode switch{
        "ask"=>$"schlägt „{ActionName(r.Trigger)}“ vor",
        "auto"=>r.Trigger switch{
            "well"=>$"lässt Wasser bis {r.Budget} € am Tag selbst liefern",
            "absent"=>$"bucht Vertretungen bis {r.Budget} € am Tag selbst",
            "frost"=>$"legt Vlies bis {r.Budget} € am Tag selbst",
            "seeds"=>"setzt Saat selbst auf die Einkaufsliste",
            _=>$"gibt „{ActionName(r.Trigger)}“ selbst in Auftrag"},
        _=>"meldet sich in der Hofpost"};

    // Wechselt die Arbeitsweise einer Regel. Zurück auf Melden verwirft ihre offenen Vorschläge.
    public Result SetRuleMode(string id,string? mode,int budget=0){
        if(S.Rules?.Rules.FirstOrDefault(r=>r.Id==id) is not {} rule)return No("Diese Regel gibt es nicht.");
        if(ModeBlock(rule.Trigger,mode,budget) is {} block)return No(block);
        if(rule.Mode==mode&&rule.Budget==budget)return No("Die Regel arbeitet schon so.");
        rule.Mode=mode;rule.Budget=budget;
        if(mode==null)DropOffers(rule.Id);
        Revision++;
        return Yes($"Regel „{RuleTitle(rule)}“ {ModeDeed(rule)}.");
    }

    void DropOffers(string rule){
        if(S.Rules?.Offers is not {} open)return;
        open.RemoveAll(o=>o.Rule==rule);
        if(open.Count==0)S.Rules.Offers=null;
    }

    // Führt einen offenen Vorschlag über denselben Befehl aus, den das Spiel von Hand nutzt.
    public Result ConfirmRuleOffer(string action,int site,string? person=null){
        if(S.Rules?.Offers?.Find(o=>o.Action==action&&o.Site==site&&o.Person==person) is not {} offer)return No("Diesen Vorschlag gibt es nicht mehr.");
        // Abgelaufene Vorschläge räumt die nächste Prüfung zur vollen Stunde ab. Ein abgelehnter Befehl ändert nichts.
        if(offer.Day<F.Day)return No("Der Vorschlag galt nur bis gestern Abend.");
        // Trifft der Auslöser nicht mehr zu, wird nichts ausgeführt. Der Vorschlag entfällt zur nächsten vollen Stunde.
        if(OfferStale(offer) is {} why)return No($"{why} Der Vorschlag entfällt.");
        var done=RunOffer(offer);
        if(!done.Ok)return done;
        DropOffer(offer);
        LogRule(offer,"yes",$"Vorschlag bestätigt: {offer.Text}.",offer.Cost);
        Revision++;
        return done;
    }
    public Result DropRuleOffer(string action,int site,string? person=null){
        if(S.Rules?.Offers?.Find(o=>o.Action==action&&o.Site==site&&o.Person==person) is not {} offer)return No("Diesen Vorschlag gibt es nicht mehr.");
        DropOffer(offer);
        LogRule(offer,"no",$"Vorschlag verworfen: {offer.Text}.",0);
        Revision++;
        return Yes($"Vorschlag verworfen · {offer.Text}.");
    }
    void DropOffer(RuleOffer offer){
        var open=S.Rules!.Offers!;
        open.Remove(offer);
        if(open.Count==0)S.Rules.Offers=null;
    }
    void LogRule(RuleOffer offer,string act,string text,decimal spent){
        var book=S.Rules!;
        book.Log.Add(new(F.Day,Math.Clamp((int)F.Minutes,0,1439),offer.Rule,text,offer.Site){Act=act,Deed=offer.Text,Spent=spent});
        if(book.Log.Count>RuleBook.MaxLog)book.Log.RemoveRange(0,book.Log.Count-RuleBook.MaxLog);
    }

    // Abbruch eines offenen Vorschlags: Der Grund, wenn sein Auslöser nicht mehr zutrifft, etwa weil es geregnet hat,
    // von Hand gegossen oder geerntet wurde oder der Saatvorrat wieder reicht. null, solange der Vorschlag gilt. Vertretung
    // und Wasserpreis prüft RunOffer selbst.
    string? OfferStale(RuleOffer o){
        if(S.Rules?.Rules.Find(r=>r.Id==o.Rule) is not {} rule)return null;
        var bed=o.Action is "water" or "harvest"?F.Find(o.Site):null;
        switch(o.Action){
            case "water":
                if(bed==null)return null;
                if(bed.Crop=="")return $"Auf Beet {o.Site} wächst nichts mehr.";
                if(bed.Ready)return $"Beet {o.Site} ist inzwischen erntereif.";
                int moist=Game.Moisture(bed);
                return moist>=rule.Limit?$"Beet {o.Site} hat inzwischen {moist} % Feuchte, die Grenze ist {rule.Limit} %.":null;
            case "harvest":
                return bed==null||bed.Ready?null:$"Auf Beet {o.Site} ist nichts mehr erntereif.";
            case "delivery":
                return S.Water.Well>=rule.Limit?$"Im Brunnen stehen inzwischen {Measures.Show(S.Water.Well,Unit.Litre)}, die Grenze ist {rule.Limit} l.":null;
            case "list":{
                int seeds=F.Seeds.Values.Sum();
                return seeds>=rule.Limit?$"Im Vorrat liegen inzwischen {seeds} Samen, die Grenze ist {rule.Limit}.":null;
            }
            case "cook":case "sell":{
                int share=StoreShare();
                if(share<rule.Limit)return $"Das Lager ist inzwischen zu {share} % belegt, die Grenze ist {rule.Limit} %.";
                if(o.Item is not {} item)return null;
                if(o.Action=="cook"){
                    if(By(o.Site) is not {Kind:"kitchen",Owner:0})return "Die Küche gehört nicht mehr zum Hof.";
                    var g=Content.Goods[item];
                    int have=FreeIngredient(g.Input,o.Grade);
                    return have<o.Units?$"Für {g.Name} liegen nur noch {have} × {Content.Goods[g.Input].Name} frei.":null;
                }
                int free=AvailableStock(item,o.Grade);
                if(free<o.Units)return $"Frei liegen nur noch {free} × {Content.Goods[item].Name} in Güte {Content.Quality[o.Grade]}.";
                decimal now=Game.Value(item,o.Grade,o.Units);
                return now!=o.Price?$"Der Markt zahlt inzwischen {Euro.Show(now)} statt {Euro.Show(o.Price)}.":null;
            }
            case "fleece":{
                // Liegt inzwischen Vlies, etwa von Hand gelegt, oder ist die Nacht milder, reicht weniger. Mehr Vlies als
                // nötig legt die Regel nicht.
                int need=FleeceNeed();
                return need==0?"Heute Nacht fällt kein Beet ohne Vlies mehr unter seine Frostgrenze.":
                    need<o.Units?$"Inzwischen reicht Vlies über {Beds(need)}.":null;
            }
            default:return null;
        }
    }
    int StoreShare()=>Capacity>0?Stock*100/Capacity:100;

    // Die Handlung einer Regel zum Befund. null, wenn heute nichts zu tun ist, etwa weil der Brunnen nichts mehr fasst.
    RuleOffer? RulePlan(FarmRule rule,int site,string? person,int minute){
        switch(RuleBook.ActionOf(rule.Trigger)){
            case "water":case "harvest":{
                string tool=RuleBook.ActionOf(rule.Trigger)!;
                if(By(site) is not {Owner:0})return null;
                return new(rule.Id,F.Day,minute,tool,site,0,0,$"Beet {site} {(tool=="water"?"gießen":"ernten")}");
            }
            case "delivery":{
                int room=WaterOffer(1).Room;
                if(room<1||WaterOffer(room) is not {Ok:true} quote)return null;
                return new(rule.Id,F.Day,minute,"delivery",0,room,quote.Cost,$"{room} l Wasser liefern lassen für {Euro.Show(quote.Cost)}");
            }
            case "cover":{
                if(person==null||Employee(person) is not {} w||CoverFor(w) is not {} p||p.Cost>RuleBook.MaxBudget)return null;
                return new(rule.Id,F.Day,minute,"cover",0,0,p.Cost,CoverText(w,p)){Person=person};
            }
            case "list":{
                // Bis zur Grenze der Regel auffüllen, mit der Saat der Kultur auf den meisten Beeten. Steht sie schon in
                // dieser Menge auf der Liste oder wächst nichts mit Saat aus dem Fachmarkt, bleibt es bei der Meldung.
                if(ListSeed() is not {} k)return null;
                var article=RangeGoods[k];
                int units=Math.Clamp(rule.Limit-F.Seeds.Values.Sum(),1,article.Shelf);
                if((S.Retail?.List.Find(l=>l.Key==k)?.Units??0)>=units)return null;
                return new(rule.Id,F.Day,minute,"list",0,0,0,$"{units} × {article.Name} auf die Einkaufsliste"){Item=k,Units=units};
            }
            case "room":{
                // Die Ware mit dem meisten freien Vorrat: in einer eigenen Küche einkochen, sonst auf dem Markt verkaufen,
                // so viel wie ein Gang trägt, zum Preis wie von Hand. Kauft dort niemand zu diesem Preis, bleibt es bei der Meldung.
                if(RoomGood() is not {} pick)return null;
                var (k,q,free)=pick;
                var name=Content.Goods[k].Name;
                if(CookPlan(k,q) is {} cook){
                    var (kitchen,recipe)=cook;
                    var g=Content.Goods[recipe];
                    return new(rule.Id,F.Day,minute,"cook",kitchen,0,g.Cost,
                        $"{g.Count} × {name} in Güte {Content.Quality[q]} zu {g.Name} einkochen für {Euro.Show(g.Cost)}"){Item=recipe,Grade=q,Units=g.Count};
                }
                int n=Math.Min(free,TransportLimit(false));
                decimal price=Game.Value(k,q,n);
                if(n<1||price<=0||price>RuleBook.MaxPrice||!Buyers.Any(b=>b.Wallet>=price))return null;
                return new(rule.Id,F.Day,minute,"sell",Market.Id,0,0,
                    $"{n} × {name} in Güte {Content.Quality[q]} auf dem Markt verkaufen für {Euro.Show(price)}"){Item=k,Grade=q,Units=n,Price=price};
            }
            case "fleece":{
                // Vlies wie in der Wirkungskette, die gefährdetsten Beete zuerst. Selbst legt die Regel so viel, wie das
                // Kostenlimit des Tages noch bezahlt. Reicht es für kein Beet, wird der ganze Bedarf ein Vorschlag.
                int n=Math.Min(FleeceNeed(),RuleBook.MaxFleece);
                if(n<1)return null;
                if(rule.Mode=="auto"){
                    decimal today=S.Rules!.Log.Where(e=>e.Day==F.Day&&e.Rule==rule.Id&&e.Act=="auto").Sum(e=>e.Spent);
                    int afford=(int)Math.Max(0,(rule.Budget-today)/FrostLedger.Fee);
                    if(afford>=1)n=Math.Min(n,afford);
                }
                decimal cost=FleeceOffer(n).Cost;
                return new(rule.Id,F.Day,minute,"fleece",0,0,cost,$"Vlies über {Beds(n)} legen für {Euro.Show(cost)}"){Units=n};
            }
            default:return null;
        }
    }
    // So viele Beete in der Reihenfolge des Vlieses von Hand, dass jedes Beet ohne Vlies darunter ist, das heute Nacht unter
    // seine Frostgrenze fällt. Die Reihenfolge stammt aus dem Angebot der Wirkungskette (wärmeliebend zuerst).
    int FleeceNeed(){
        if(!F.Tiles.Any(t=>FrostThreat(t)&&!Fleeced(t.Id)))return 0;
        var order=FleeceOffer(FrostLedger.Beds).Sites;
        int need=0;
        for(int i=0;i<order.Count;i++)
            if(F.Find(order[i]) is {} t&&FrostThreat(t))need=i+1;
        return need;
    }
    static string Beds(int n)=>n==1?"1 Beet":$"{n} Beete";
    // Ware mit dem meisten freien Vorrat am Haus, bei Gleichstand nach Schlüssel und Güte. Ware, die ein laufender
    // Liefervertrag in seiner Güte oder besser braucht, und Ware, die schon am Herd gebunden ist, bleiben liegen.
    (string K,int Q,int Free)? RoomGood(){
        (string K,int Q,int Free)? best=null;
        foreach(var key in S.Lots.Where(l=>l.Store==0).Select(l=>l.K).Distinct().Order(StringComparer.Ordinal))
            for(int q=0;q<=2;q++){
                if(!Produce(key)||IngredientHeld(key,q)||S.Deal is {} d&&d.K==key&&q>=d.Grade)continue;
                int free=AvailableStock(key,q);
                if(free>(best?.Free??0))best=(key,q,free);
            }
        return best;
    }
    // Eigene Küche mit freiem Platz und ein Rezept für diese Ware: dieselben Bedingungen wie beim Einkochen von Hand
    // (CheckCooking). Ob der Hof gerade beschäftigt ist, prüft erst das Bestätigen.
    (int Kitchen,string Recipe)? CookPlan(string k,int q){
        foreach(var w in S.Workshops.OrderBy(w=>w.Id)){
            if(By(w.Id) is not {Kind:"kitchen",Owner:0})continue;
            foreach(var recipe in Content.Goods.Where(e=>e.Value.Count>0&&e.Value.Input==k).Select(e=>e.Key).Order(StringComparer.Ordinal)){
                var g=Content.Goods[recipe];
                var c=CheckCooking(w.Id,recipe,q);
                if(c.Slots>0&&c.Free>=g.Count&&c.Shortfall==0&&c.Water>=PotWater&&MissingPackage(recipe)==null)return (w.Id,recipe);
            }
        }
        return null;
    }
    Result RunOffer(RuleOffer o){
        switch(o.Action){
            case "water":case "harvest":
                return By(o.Site) is {Owner:0} bed?Order(o.Action,CentreOf(bed)):No("Das Beet gehört nicht mehr zum Hof.");
            case "delivery":{
                var quote=WaterOffer(o.Litres);
                if(quote.Ok&&quote.Cost!=o.Cost)return No("Der Wasserpreis hat sich geändert. Die Regel schlägt die Lieferung neu vor.");
                return ConfirmWaterDelivery(quote);
            }
            case "cover":{
                if(o.Person==null||Employee(o.Person) is not {} w)return No("Diese Person arbeitet nicht mehr auf deinem Hof.");
                if(CoverFor(w) is not {} p)return No(CoverNote(w) is {Length:>0} note?note:$"{w.Name} fehlt heute und morgen in keiner Schicht.");
                if(CoverText(w,p)!=o.Text)return No("Die Vertretung hat sich geändert. Die Regel schlägt sie neu vor.");
                return StandIn(w.Key);
            }
            case "list":{
                if(o.Item is not {} k||!RangeGoods.TryGetValue(k,out var article))return No("Diesen Artikel führt der Fachmarkt nicht mehr.");
                int had=S.Retail?.List.Find(l=>l.Key==k)?.Units??0;
                if(had>=o.Units)return No($"{article.Name} steht schon mit {had} Stück auf der Einkaufsliste.");
                var rows=(S.Retail?.List??[]).Where(l=>l.Key!=k).Append(new(k,o.Units)).ToList();
                var saved=SaveBasket(rows);
                return saved.Ok?Yes($"{o.Units} × {article.Name} steht auf der Einkaufsliste."):saved;
            }
            case "cook":
                if(o.Item==null||By(o.Site) is not {Kind:"kitchen",Owner:0})return No("Die Küche gehört nicht mehr zum Hof.");
                return Prepare(o.Site,o.Item,o.Grade);
            case "sell":{
                // Derselbe Verkauf wie von Hand. Zahlt der Markt inzwischen anderes, wird nichts verkauft.
                if(o.Item==null)return No("Diese Ware gibt es nicht mehr.");
                var name=Content.Goods[o.Item].Name;
                if(Offer(o.Site,o.Item,o.Grade,o.Units) is not {} t)
                    return No(Player.Jobs.Count>0||Player.Next!=null?"Schließe zuerst deine Arbeit ab.":
                        $"Auf dem Markt nimmt gerade niemand {o.Units} × {name} für {Euro.Show(o.Price)}. Der Vorschlag bleibt bis zum Abend offen.");
                if(t.Units!=o.Units||t.Price!=o.Price)
                    return No($"Der Markt zahlt inzwischen {Euro.Show(t.Price)} für {t.Units} × {name}. Der Vorschlag entfällt zur nächsten vollen Stunde.");
                return Ship(t);
            }
            case "fleece":
                // Dasselbe Angebot wie in der Wirkungskette. Fehlt Geld, bleibt der Vorschlag bis zum Abend offen.
                return ConfirmFleece(FleeceOffer(o.Units));
            default:return No("Diese Handlung kennt der Hof nicht.");
        }
    }

    // Saat für die Einkaufsliste: die Kultur auf den meisten Beeten, deren Saat der Fachmarkt als Saatgut führt.
    // Bei gleich vielen Beeten entscheidet der Schlüssel, damit Vorschlag und Probe dasselbe ergeben.
    string? ListSeed()=>F.Tiles.Where(t=>t.Bed&&t.Crop!=""&&RangeGoods.TryGetValue(t.Crop,out var a)&&a.Kind==SupplyKind.Saatgut)
        .GroupBy(t=>t.Crop).OrderByDescending(g=>g.Count()).ThenBy(g=>g.Key,StringComparer.Ordinal).Select(g=>g.Key).FirstOrDefault();

    public Result SwitchRule(string id,bool on){
        if(S.Rules?.Rules.FirstOrDefault(r=>r.Id==id) is not {} rule)return No("Diese Regel gibt es nicht.");
        if(rule.On==on)return No(on?"Die Regel ist schon an.":"Die Regel ist schon aus.");
        rule.On=on;Revision++;
        if(!on)DropOffers(rule.Id);
        return Yes(on?$"Regel „{RuleTitle(rule)}“ ist wieder an.":$"Regel „{RuleTitle(rule)}“ ruht.");
    }

    public Result RemoveRule(string id){
        if(S.Rules?.Rules.FirstOrDefault(r=>r.Id==id) is not {} rule)return No("Diese Regel gibt es nicht.");
        S.Rules.Rules.Remove(rule);DropOffers(rule.Id);Revision++;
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
        // Vorschläge gelten bis zum Abend. Trifft ihr Auslöser nicht mehr zu, entfallen sie mit Eintrag im Verlauf.
        if(book.Offers is {} stale){
            stale.RemoveAll(o=>o.Day<F.Day);
            foreach(var o in stale.ToList())
                if(OfferStale(o) is {} why){stale.Remove(o);LogRule(o,"no",$"Vorschlag entfällt: {why}",0);}
            if(stale.Count==0)book.Offers=null;
        }
        foreach(var rule in book.Rules){
            if(!rule.On||book.Log.Count(e=>e.Day==F.Day&&e.Rule==rule.Id&&e.Counts)>=rule.Daily)continue;
            if(RuleHit(rule) is not {} hit)continue;
            // Derselbe Befund meldet sich am selben Tag nur einmal, auch wenn das Tageslimit höher ist.
            if(book.Log.Any(e=>e.Day==F.Day&&e.Rule==rule.Id&&e.Site==hit.Site&&e.Text==hit.Text))continue;
            string text=hit.Text;string? act=null,deed=null;decimal spent=0;
            if(rule.Mode!=null&&RulePlan(rule,hit.Site,hit.Person,minute) is {} plan){
                // Je Handlung und Ort, bei Vertretungen je Person, steht nur ein Vorschlag offen, auch wenn zwei Regeln ihn auslösen.
                bool open=book.Offers?.Exists(o=>o.Action==plan.Action&&o.Site==plan.Site&&o.Person==plan.Person)==true;
                decimal today=book.Log.Where(e=>e.Day==F.Day&&e.Rule==rule.Id&&e.Act=="auto").Sum(e=>e.Spent);
                string? why=open?"Der Vorschlag steht schon offen.":null;
                if(rule.Mode=="auto"&&!open){
                    if(today+plan.Cost>rule.Budget)why=$"Das Kostenlimit von {rule.Budget} € für heute reicht nicht.";
                    else{
                        var done=RunOffer(plan);
                        if(done.Ok){text+=$" Selbst erledigt: {plan.Text}.";act="auto";deed=plan.Text;spent=plan.Cost;}
                        else why=done.Message;
                    }
                }
                if(act==null&&!open){
                    if((book.Offers?.Count??0)>=RuleBook.MaxOffers)why="Es stehen schon sechs Vorschläge offen.";
                    else{
                        (book.Offers??=[]).Add(plan);
                        text+=$" Vorschlag: {plan.Text}. Bestätigen im Hofbuch unter Regeln.";
                        if(rule.Mode=="auto"&&why!=null)text+=$" Selbst ging es nicht: {why}";
                        act="ask";deed=plan.Text;
                    }
                }
            }
            AddNotice(text,hit.Kind,hit.Site);
            book.Log.Add(new(F.Day,minute,rule.Id,hit.Text,hit.Site){Act=act,Deed=deed,Spent=spent});
            if(book.Log.Count>RuleBook.MaxLog)book.Log.RemoveRange(0,book.Log.Count-RuleBook.MaxLog);
            fired++;
        }
        return fired;
    }

    (string Text,int Site,BulletinKind Kind,string? Person)? RuleHit(FarmRule rule){
        switch(rule.Trigger){
            case "dry":{
                var bed=F.Tiles.Where(t=>t.Crop!=""&&!t.Ready&&Game.Moisture(t)<rule.Limit)
                    .OrderBy(t=>Game.Moisture(t)).ThenBy(t=>t.Id).FirstOrDefault();
                if(bed==null)return null;
                int dry=F.Tiles.Count(t=>t.Crop!=""&&!t.Ready&&Game.Moisture(t)<rule.Limit);
                string more=dry>1?$" Insgesamt {dry} Beete liegen darunter.":"";
                return ($"Regel: {Content.Goods[bed.Crop].Name} auf Beet {bed.Id} hat {Game.Moisture(bed)} % Feuchte, unter {rule.Limit} %.{more}",bed.Id,BulletinKind.Warning,null);
            }
            case "seeds":{
                int seeds=F.Seeds.Values.Sum();
                if(seeds>=rule.Limit)return null;
                return ($"Regel: Im Vorrat liegen noch {seeds} Samen, unter {rule.Limit}. Der Fachmarkt liefert Saatgut nach.",0,BulletinKind.Supply,null);
            }
            case "ripe":{
                int ready=F.Tiles.Count(t=>t.Ready);
                if(ready<rule.Limit)return null;
                var first=F.Tiles.Where(t=>t.Ready).OrderBy(t=>t.Id).First();
                return ($"Regel: {ready} {(ready==1?"Beet ist":"Beete sind")} erntereif, zuerst Beet {first.Id}.",first.Id,BulletinKind.Harvest,null);
            }
            case "well":{
                decimal well=S.Water.Well;
                if(well>=rule.Limit)return null;
                return ($"Regel: Im Brunnen stehen noch {Measures.Show(well,Unit.Litre)}, unter {rule.Limit} l.",0,BulletinKind.Warning,null);
            }
            case "store":{
                int share=StoreShare();
                if(share<rule.Limit)return null;
                return ($"Regel: Das Lager ist zu {share} % belegt, Grenze {rule.Limit} %.",0,BulletinKind.Supply,null);
            }
            case "deal":{
                // Dieselbe Rechnung wie die Abholung am Abend: freier Vorrat in der Vertragsgüte oder besser.
                if(S.Deal is not {} d)return null;
                int left=d.Next-F.Day,stock=DealStock(d.K,d.Grade);
                if(left<0||left>rule.Limit||stock>=d.Units)return null;
                string when=left==0?"heute Abend":left==1?"morgen":$"in {left} Tagen";
                return ($"Regel: Die Vertragslieferung von {d.Units} {Content.Goods[d.K].Name} an {Content.Buyers[d.Buyer].Name} ist {when} fällig, im Vorrat liegen nur {stock}.",
                    0,BulletinKind.Supply,null);
            }
            case "frost":{
                // Dieselbe Warnung wie in Hofpost und Wirkungskette: Beete, deren Nacht heute unter die Frostgrenze ihrer Kultur fällt.
                var (low,stage)=FrostTonight;
                if(stage==0)return null;
                // Zuerst das Beet, das auch das Vlies zuerst deckt. Beete, die schon unter Vlies erfrieren, stehen zuletzt.
                var rank=FleeceOffer(FrostLedger.Beds).Sites.Select((id,i)=>(id,i)).ToDictionary(x=>x.id,x=>x.i);
                var risk=F.Tiles.Where(FrostThreat).OrderBy(t=>rank.TryGetValue(t.Id,out int i)?i:int.MaxValue).ThenBy(t=>t.Id).ToList();
                if(risk.Count==0||risk.Count<rule.Limit)return null;
                var first=risk[0];
                return ($"Regel: {FrostStageName(stage)} erwartet, heute Nacht bis {low} °C. {(risk.Count==1?"1 Beet fällt":$"{risk.Count} Beete fallen")} unter die Frostgrenze, zuerst {Content.Goods[first.Crop].Name} auf Beet {first.Id}.",
                    first.Id,BulletinKind.Warning,null);
            }
            case "cash":{
                if(F.Money>=rule.Limit)return null;
                return ($"Regel: In der Kasse liegen {Euro.Show(F.Money)}, unter {rule.Limit} €.",0,BulletinKind.Warning,null);
            }
            case "absent":{
                // Zuerst die Schicht, die am frühesten beginnt, bei gleicher Zeit nach Kennung.
                Worker? who=null;(int Day,int Start,string Why) gap=default;int lead=int.MaxValue;
                foreach(var w in Crew.OrderBy(c=>c.Key,StringComparer.Ordinal)){
                    if(Uncovered(w) is not {} g)continue;
                    int l=Math.Max(0,(g.Day-F.Day)*1440+g.Start-(int)F.Minutes);
                    if(l>rule.Limit*60||l>=lead)continue;
                    who=w;gap=g;lead=l;
                }
                if(who==null)return null;
                string text=$"Regel: {who.Name} fehlt {(gap.Day==F.Day?"heute":"morgen")} ab {Clock(gap.Start)} Uhr ({gap.Why}), noch springt niemand ein.";
                // Ohne Handlung, oder wenn niemand einspringen kann, nennt die Meldung den Vorschlag oder den Grund wie das Fenster Personal.
                if(rule.Mode==null||CoverFor(who)==null)text+=" "+CoverNote(who);
                return (text,0,BulletinKind.Warning,who.Key);
            }
            default:return null;
        }
    }

    // Die nächste fehlende Vertragsschicht von heute ab jetzt oder morgen, für die noch niemand einspringt.
    // Beginn und Grund stammen aus dem Vorschlag des Fensters Personal, sonst aus der verpassten Schicht.
    (int Day,int Start,string Why)? Uncovered(Worker w){
        if(w.Kind==Contract.Aushilfe||StandInBy(w)!=null||CoverNote(w)=="")return null;
        if(CoverFor(w) is {} p)return (p.Day,p.Start,p.Why);
        int now=(int)F.Minutes;
        for(int d=F.Day;d<=F.Day+1;d++)
            if(MissedShift(w,d) is {} m&&(d>F.Day||m.Start+m.Minutes>now))return (d,d==F.Day?Math.Max(m.Start,now):m.Start,m.Kind);
        return null;
    }
    string CoverText(Worker w,CoverPlan p)=>
        $"{p.Name.Split(' ')[0]} vertritt {w.Name.Split(' ')[0]} am {WeekdayNames[Weekday(p.Day)]} von {Clock(p.Start)} bis {Clock(p.Start+p.Minutes)} Uhr für {Euro.Show(p.Cost)}";
}
