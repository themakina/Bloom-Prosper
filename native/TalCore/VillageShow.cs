using System.Text.Json.Serialization;
using Bloom;
using static Bloom.Result;
namespace Tal;

// The village show closes every season. One piece of an own, fully traced lot is judged
// by fixed points: never by chance and never against invented rivals. The piece leaves
// the stock, the result is written once into the farm chronicle and pays no money.
public sealed record ShowClass(string Key,string Name,string[] Items);
public sealed record ShowEntry(int Day,string Class,string Item,int Grade,int Fresh,int Lot)
{
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string? Cultivar {get;init;}
    // The named farm variety the piece was grown from. A named line never leaves the
    // breeding book and never loses its name, so the entry can always be compared with it.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Line {get;init;}
    // Whether the product was in season at that show. The jury's finding is written with the
    // entry, so a later change of a growing calendar never rewrites a medal.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public bool Season {get;init;}
}
public readonly record struct ShowScore(int Grade,int Fresh,bool Season,bool Named)
{
    public const int Bronze=55,Silver=70,Gold=85,SeasonBonus=10,NameBonus=5,FreshLimit=30;
    public static readonly int[] GradePoints=[25,40,55];
    public int Quality=>GradePoints[Grade];
    // A third of the freshness in percent: the first tenth of the shelf life scores in full.
    public int Freshness=>Math.Min(FreshLimit,Fresh/3);
    public int Total=>Quality+Freshness+(Season?SeasonBonus:0)+(Named?NameBonus:0);
    public int Medal=>Total>=Gold?3:Total>=Silver?2:Total>=Bronze?1:0;
}
public sealed record ShowCandidate(Lot Lot,ShowScore Score,string Blocked)
{
    public bool Ready=>Blocked=="";
}
// A medal marks the product from the day after the show until the same show returns
// one farm year later. Within a day a seal never changes, so no agreed price can shift.
public sealed record ShowSeal(string Item,int Medal,int Until);
public sealed record MedalCount(int Gold,int Silver,int Bronze,int Entries)
{
    public int Medals=>Gold+Silver+Bronze;
}

public static class ShowBook
{
    public static readonly string[] Medals=["Teilnahme","Bronze","Silber","Gold"];
    public static readonly string[] Names=["Frühjahrsschau","Sommerschau","Erntedankschau","Winterschau"];
    // Most products that can count for the distinction of sealed products at one time.
    public const int SealLimit=12;
    public static readonly IReadOnlyList<ShowClass> Classes=[
        new("wurzel","Wurzeln und Knollen",["radish","carrot","beet","kohlrabi","potato","celery","fennel","onion","garlic"]),
        new("blatt","Blattgemüse",["lettuce","chard","spinach","kale","lambslettuce","broccoli"]),
        new("frucht","Fruchtgemüse und Hülsen",["tomato","pumpkin","zucchini","pea","bean","cucumber","broadbean"]),
        new("kraut","Kräuter und Blüten",["lavender","sunflower","basil","chive","parsley","mint"]),
        new("obst","Obst und Beeren",["apple","berry","watermelon","quince","plum","apricot","peach","pomegranate"]),
        new("tier","Stall und Teich",["egg","carp","tench"]),
        new("glas","Eingemachtes",Valley.Content.Goods.Keys.Where(Valley.Content.Recipe).ToArray())
    ];
    static readonly Dictionary<string,ShowClass> byKey=Classes.ToDictionary(c=>c.Key);
    static readonly Dictionary<string,ShowClass> byItem=Classes.SelectMany(c=>c.Items.Select(k=>(k,c))).ToDictionary(x=>x.k,x=>x.c);
    public static ShowClass? Class(string? key)=>key!=null&&byKey.TryGetValue(key,out var c)?c:null;
    public static ShowClass? ClassOf(string? item)=>item!=null&&byItem.TryGetValue(item,out var c)?c:null;
    // The show is held on the last day of a season.
    public static bool Held(int day,int length)=>day>0&&day%length==0;
    public static int Season(int day,int length)=>(day-1)/length%4;
    public static bool InSeason(string item,int season)=>Valley.Content.Goods[item].Season.Contains(season);
    public static ShowScore Score(ShowEntry e)=>new(e.Grade,e.Fresh,e.Season,e.Cultivar!=null||e.Line!=0);
    // The same products as in the stock: only apples and what is cooked from them carry a variety.
    static bool Named(string item,string cultivar)=>Valley.Library.Varieties.ContainsKey(cultivar)&&
        (Valley.TreeFruitKey(item)||Valley.Library.Recipes.ContainsKey(item));
    // A farm variety counts from the day it was named, for the crop it was bred from.
    static bool Bred(State s,ShowEntry e)=>e.Line>0&&e.Cultivar==null&&
        s.Diary?.Bank?.Lines.Find(l=>l.Id==e.Line) is {Founder:false,Name:not null} line&&line.Crop==e.Item&&line.NamedOn<=e.Day;
    internal static int Sum(Chronicle c,int day)=>c.Judged.Where(e=>e.Day==day).Sum(e=>Score(e).Total);
    internal static int Count(Chronicle? c,int medal)=>c?.Judged.Count(e=>Score(e).Medal>=medal)??0;
    internal static int GoldClasses(Chronicle? c)=>c?.Judged.Where(e=>Score(e).Medal==3).Select(e=>e.Class).Distinct().Count()??0;
    // Newest first, so an equal medal keeps the later end.
    internal static IEnumerable<ShowSeal> Seals(Chronicle? c,int day,int length){
        if(c?.Shows is not {} shows)yield break;
        int span=4*length;
        Dictionary<string,ShowSeal> best=[];
        for(int i=shows.Count-1;i>=0&&shows[i].Day+span>=day;i--){
            var e=shows[i];
            if(e.Day>=day)continue;
            int medal=Score(e).Medal;
            if(medal>(best.GetValueOrDefault(e.Item)?.Medal??0))best[e.Item]=new(e.Item,medal,e.Day+span);
        }
        foreach(var seal in best.Values)yield return seal;
    }

    // Entries are written in order, one per class and show, on the day of the show.
    // Each rule follows from that, so honest play can never fail here.
    internal static bool Valid(State s,Chronicle c){
        var f=s.Farm;
        int length=f.Options.Length,last=0;
        HashSet<string> seen=[];
        // The list is created by the first entry and never emptied.
        if(c.Shows is {Count:0})return false;
        foreach(var e in c.Judged){
            if(e==null||e.Day<c.Since||e.Day>f.Day||e.Day<last||!Held(e.Day,length)||Class(e.Class) is not {} entered||
                e.Item==null||!entered.Items.Contains(e.Item)||e.Grade is <0 or >2||e.Fresh is <1 or >100||e.Lot<1||e.Lot>=f.Next||
                e.Cultivar!=null&&!Named(e.Item,e.Cultivar)||e.Line!=0&&!Bred(s,e))return false;
            if(e.Day!=last){seen.Clear();last=e.Day;}
            if(!seen.Add(e.Class))return false;
        }
        // The record is the best total of one show and exists as soon as one piece was judged.
        if(c.Records.GetValueOrDefault("schau") is not {} mark)return c.Shows==null;
        return mark.Value==Sum(c,mark.Day)&&c.Judged.GroupBy(e=>e.Day).All(g=>g.Sum(e=>Score(e).Total)<=mark.Value);
    }
}

public sealed partial class Valley
{
    public bool ShowToday=>ShowBook.Held(F.Day,F.Options.Length);
    // Today, when the show is held today.
    public int NextShow{get{int n=F.Options.Length;return (F.Day+n-1)/n*n;}}
    public string ShowName(int day)=>ShowBook.Names[ShowBook.Season(day,F.Options.Length)];
    public string ShowDate(){
        int day=NextShow,wait=day-F.Day;
        return wait==0?$"Heute ist {ShowName(day)}.":wait==1?$"Morgen ist {ShowName(day)}.":$"{ShowName(day)} an Tag {day}, in {wait} Tagen.";
    }
    public IReadOnlyList<ShowEntry> ShowEntries=>S.Chronicle?.Judged??Array.Empty<ShowEntry>();
    public ShowScore ShowScoreOf(ShowEntry e)=>ShowBook.Score(e);
    public MedalCount ShowMedals(){
        int gold=ShowBook.Count(S.Chronicle,3),silver=ShowBook.Count(S.Chronicle,2),bronze=ShowBook.Count(S.Chronicle,1);
        return new(gold,silver-gold,bronze-silver,ShowEntries.Count);
    }
    // What the jury sees on that day. Cooling may still add days until then.
    public ShowScore JudgeLot(Lot lot,int day)=>new(lot.Q,Math.Clamp((lot.Until-day+1)*100/(FreshDays(lot)+DayGain(lot)),1,100),
        ShowBook.InSeason(lot.K,ShowBook.Season(day,F.Options.Length)),lot.Cultivar!=null||ShowLine(lot)!=0);
    // The named farm variety a lot was harvested from, 0 for trade seed and unnamed lines.
    public int ShowLine(Lot lot)=>lot.Line!=0&&Line(lot.Line) is {Name:not null}?lot.Line:0;
    // How the notices and the chronicle call the named variety of a judged piece.
    string ShowVariety(ShowEntry e)=>e.Line!=0?"Hofsorte "+StrainName(e.Line):"benannte Sorte";
    string ShowBlock(Lot lot,int day){
        if(lot.Until<day)return lot.Until<F.Day?"Die Charge ist verdorben.":$"Die Charge hält nur bis Tag {lot.Until}, die Schau ist an Tag {day}.";
        if(lot.HeldSince>0)return "Die Charge ist im Prüfplan gesperrt.";
        if(lot.Store!=0)return $"Die Charge liegt in {DepotName(lot.Store)}. Die Dorfschau holt nur am Hoflager ab.";
        if(Carried(lot.Id))return "Erst die Ernte einlagern.";
        if(IngredientHeld(lot.K,lot.Q))return "Diese Güte ist für die Küche oder einen Imbiss eingeplant.";
        if(Uncommitted(lot)<1)return "Die Charge ist für einen Verkauf oder Transport verplant.";
        if(!InspectLot(lot,Standard).Traced)return "Herkunft nicht lückenlos. Die Jury nimmt nur Ware mit vollständigem Nachweis an.";
        return "";
    }
    // Per product the lot that would score best at the next show, free lots first.
    public IReadOnlyList<ShowCandidate> ShowCandidates(string key){
        if(ShowBook.Class(key) is not {} c)return [];
        int day=NextShow;
        return S.Lots.Where(l=>c.Items.Contains(l.K)).Select(l=>new ShowCandidate(l,JudgeLot(l,day),ShowBlock(l,day)))
            .GroupBy(x=>x.Lot.K)
            .Select(g=>g.OrderByDescending(x=>x.Ready).ThenByDescending(x=>x.Score.Total).ThenByDescending(x=>x.Score.Fresh).ThenBy(x=>x.Lot.Id).First())
            .OrderByDescending(x=>x.Ready).ThenByDescending(x=>x.Score.Total).ThenBy(x=>x.Lot.K,StringComparer.Ordinal).ToArray();
    }
    public ShowEntry? EnteredToday(string key)=>S.Chronicle?.Shows?.FindLast(e=>e.Day==F.Day&&e.Class==key);

    public IReadOnlyList<ShowSeal> ShowSeals()=>ShowBook.Seals(S.Chronicle,F.Day,F.Options.Length)
        .OrderByDescending(x=>x.Medal).ThenBy(x=>x.Until).ThenBy(x=>x.Item,StringComparer.Ordinal).ToArray();
    public ShowSeal? SealOf(string item)=>ShowBook.Seals(S.Chronicle,F.Day,F.Options.Length).FirstOrDefault(x=>x.Item==item);
    // Percentage points a household adds at the farm stand and at its door for a product
    // that carries a medal of the show: 1 for bronze, 2 for silver, 3 for gold.
    public int Seal(string item)=>SealOf(item)?.Medal??0;
    // An agreed price may outlive the night in which a seal ends. No seal was ever
    // worth more than the best medal of that product.
    internal int SealBound(string item){
        int best=0;
        foreach(var e in ShowEntries)if(e.Item==item)best=Math.Max(best,ShowBook.Score(e).Medal);
        return best;
    }

    // The best medal the farm ever won in a class, 0 without one.
    public int ClassMedal(string key){
        int best=0;
        foreach(var e in ShowEntries)if(e.Class==key)best=Math.Max(best,ShowScoreOf(e).Medal);
        return best;
    }
    // The four parts of a result with their points, as the jury would read them out.
    public static string ShowText(ShowScore score,string variety="benannte Sorte")=>$"Güte {Content.Quality[score.Grade]} ({score.Quality}) · Frische {score.Fresh} % ({score.Freshness})"+
        (score.Season?$" · Saisonware ({ShowScore.SeasonBonus})":"")+(score.Named?$" · {variety} ({ShowScore.NameBonus})":"");
    // The same parts without their points, for the permanent line in the chronicle.
    public static string ShowBrief(ShowScore score,string variety="benannte Sorte")=>$"Güte {Content.Quality[score.Grade]}, Frische {score.Fresh} %"+
        (score.Season?", Saisonware":"")+(score.Named?", "+variety:"");
    public string ShowBrief(ShowEntry e)=>ShowBrief(ShowScoreOf(e),ShowVariety(e));
    public Result EnterShow(string key,int lotId){
        if(!ShowToday)return No($"Die nächste Dorfschau ist an Tag {NextShow}. Eingereicht wird am Schautag.");
        if(ShowBook.Class(key) is not {} c)return No("Unbekannte Schauklasse.");
        var book=Annals;
        if(EnteredToday(key)!=null)return No($"In der Klasse {c.Name} hast du heute schon eingereicht.");
        if(FindLot(lotId) is not {} lot||!c.Items.Contains(lot.K))return No($"Diese Charge gehört nicht in die Klasse {c.Name}.");
        string blocked=ShowBlock(lot,F.Day);
        if(blocked!="")return No(blocked);
        var entry=new ShowEntry(F.Day,key,lot.K,lot.Q,FreshPercent(lot),lot.Origin){Cultivar=lot.Cultivar,Line=ShowLine(lot),Season=ShowBook.InSeason(lot.K,F.Season)};
        var score=ShowScoreOf(entry);
        // The piece stays with the village. It leaves the stock like any other consumed unit.
        int bag=Math.Min(F.Bag[lot.K][lot.Q],1);
        F.Bag[lot.K][lot.Q]-=bag;F.House[lot.K][lot.Q]-=1-bag;
        ShowCost(lot);
        Consume([lot.Id]);
        (book.Shows??=[]).Add(entry);
        int total=ShowBook.Sum(book,F.Day);
        if(total>(book.Records.GetValueOrDefault("schau")?.Value??0))book.Records["schau"]=new(total,F.Day);
        string name=Content.Goods[lot.K].Name,medal=ShowBook.Medals[score.Medal];
        string result=score.Medal==0?$"Teilnahme mit {name}":$"{medal} für {name}";
        if(F.Log.Events.Count<500)F.Log.Events.Add($"Dorfschau · {result} · {score.Total} Punkte");
        Chronicle.Award(S);
        Revision++;
        return Yes($"{result}   ·   {score.Total} Punkte"+(score.Medal>0?$"   ·   Schausiegel ab morgen bis Tag {F.Day+4*F.Options.Length}":""));
    }
    // Betriebsrechnung: the piece takes its share of the lot's cost out of the stock. It is
    // shown with the units the farm used itself, since no household paid for it.
    void ShowCost(Lot lot){
        int origin=lot.Origin,of=S.Lots.Where(l=>l.Origin==origin).Sum(l=>l.N);
        var given=new CostPool();
        if(Books.Lots.TryGetValue(origin,out var pool)){
            MoveCost(pool,1,of,()=>given);
            if(pool.Parts.Count==0)Books.Lots.Remove(origin);
        }
        foreach(var line in BookLines(lot.K)){line.Own++;line.OwnCost+=given.Value;}
    }
    // What the notices say about one judged piece.
    internal string ShowResult(ShowEntry e){
        var score=ShowScoreOf(e);
        string name=Content.Goods[e.Item].Name;
        return $"Dorfschau · {(score.Medal==0?$"Teilnahme mit {name}":$"{ShowBook.Medals[score.Medal]} für {name}")} · {score.Total} von 100 Punkten in der Klasse {ShowBook.Class(e.Class)!.Name}. {ShowText(score,ShowVariety(e))}.";
    }
    // The evening before and the morning of the show. Nothing has to be entered.
    string? ShowNotice(){
        int n=F.Options.Length;
        if(F.Day%n==0)return $"Dorfschau · Heute ist {ShowName(F.Day)} · Reiche bis zum Abend je Klasse ein Stück aus dem Hoflager ein. Die Wertung steht sofort in der Hofchronik.";
        if((F.Day+1)%n==0)return $"Dorfschau · Morgen ist {ShowName(F.Day+1)} · Frische Ernte, hohe Güte und Saisonware bringen die meisten Punkte.";
        return null;
    }
}
