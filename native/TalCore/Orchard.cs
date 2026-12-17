using System.Text.Json.Serialization;
using Bloom;
using static Bloom.Result;
namespace Tal;

public sealed class FruitTree
{
    public int Id,Days,Moisture=3,Fruit,RipeDay,LastPick;
    // Nächte mit Blütenfrost im laufenden Jahr. Der nächste Frühling beginnt wieder ohne.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Frost;
    public int Stage=>Days<3?0:Days<6?1:Days<9?2:3;
}
// Frucht eines Obstbaums. Die Sorte in Inhalte/sort.json nennt sie im Feld fruit, ohne Angabe ist es der Apfel.
// Name, Mehrzahl, Baum und Ernte stehen hier, damit Texte und Bücher keine Apfelwörter fest einbauen.
public sealed record TreeFruit(string Key,string Name,string Plural,string Tree,string Harvest,string Latin,string Family,
    decimal Base,int[] Season,bool Raw,string Note);
public sealed partial class Valley
{
    // Der Apfel steht zuerst: Alte Höfe und Bäume ohne Sorte tragen Äpfel.
    public static readonly TreeFruit[] TreeFruits=[
        new("apple","Apfel","Äpfel","Apfelbaum","Apfelernte","Malus domestica","Rosengewächse",6,[1,2],true,"Frisch aus dem Obstgarten."),
        new("quince","Quitte","Quitten","Quittenbaum","Quittenernte","Cydonia oblonga","Rosengewächse",7,[2],false,
            "Duftende Herbstfrucht. Roh hart, gekocht für Gelee und Brot."),
        new("plum","Zwetschge","Zwetschgen","Zwetschgenbaum","Zwetschgenernte","Prunus domestica","Rosengewächse",5,[1,2],true,
            "Spätsommerfrucht für Kuchen und Mus."),
        new("apricot","Aprikose","Aprikosen","Aprikosenbaum","Aprikosenernte","Prunus armeniaca","Rosengewächse",8,[1],true,
            "Frühe Sommerfrucht, druckempfindlich."),
        new("peach","Pfirsich","Pfirsiche","Pfirsichbaum","Pfirsichernte","Prunus persica","Rosengewächse",8,[1],true,
            "Saftige Sommerfrucht, kurz haltbar."),
        new("pomegranate","Granatapfel","Granatäpfel","Granatapfelbaum","Granatapfelernte","Punica granatum","Weiderichgewächse",12,[2],true,
            "Wärmeliebend. Braucht einen geschützten, sonnigen Platz."),
    ];
    public static bool TreeFruitKey(string key)=>Array.Exists(TreeFruits,t=>t.Key==key);
    TreeFruit FruitOn(FruitTree t)=>FruitOf(By(t.Id)?.Cultivar);
    // Tragen alle genannten Bäume dieselbe Frucht, heißen sie danach, sonst Obstbäume und Früchte.
    (string Trees,string Fruits) TreeWords(IEnumerable<FruitTree> trees){
        var kinds=trees.Select(FruitOn).Distinct().ToList();
        return kinds.Count==1?(kinds[0].Tree[..^4]+"bäume",kinds[0].Plural):("Obstbäume","Früchte");
    }
    public static TreeFruit FruitOf(string? cultivar)=>
        Array.Find(TreeFruits,t=>t.Key==(cultivar is {} id&&Library.Varieties.TryGetValue(id,out var card)?card.Orchard!.Fruit:"apple"))!;
    // Keep 3D-only goods and prices out of desktop games, even inside the same process.
    public static Catalog Content {get;}=Data.Copy(Data.Book);
    public static BloomContent Library {get;}
    public static PlantAtlas Atlas {get;}
    static Valley(){
        // Eggs in the valley are supplied by individual hens, up to six per run.
        // Balance for the new market without editing the original catalog on disk.
        Valley.Content.Goods["egg"].Base=7;
        Fishery.AddGoods(Content);
        // Neue Baumfrüchte folgen der Wochennachfrage ohne Zufallszug, damit Wetter und Saatwürfe alter Höfe gleich bleiben.
        foreach(var t in TreeFruits)
            if(!Valley.Content.Goods.TryAdd(t.Key,new Good{Name=t.Name,Latin=t.Latin,Family=t.Family,
                Base=t.Base,Yield=6,Season=t.Season,Note=t.Note,WeeklyDemand=t.Key!="apple"}))
                throw new InvalidOperationException(t.Name+" doppelt definiert");
        Atlas=PlantAtlas.Install(Content);
        Library=BloomContent.Load(Content,Atlas);
    }
    public static bool Produce(string key)=>Fishery.IsFish(key)||key=="egg"||TreeFruitKey(key)||Valley.Content.Crop(key)||Valley.Content.Recipe(key);
    public FruitTree? Fruit(int id)=>S.Trees.Find(t=>t.Id==id);
    public static OrchardSpec? Variety(Site b)=>b.Cultivar is {} id?Library.Varieties[id].Orchard:null;
    public static string FruitName(string? id)=>id==null?"Apfelbaum":Library.Varieties[id].Name;
    // Bestäuben kann nur ein Baum derselben Frucht.
    static bool SameFruit(Site b,Site donor)=>FruitOf(b.Cultivar)==FruitOf(donor.Cultivar);
    public static bool Compatible(Site b,Site donor){
        if(b.Kind!="apple"||donor.Kind!="apple"||donor.Id==b.Id||Range(b,donor)>8||!SameFruit(b,donor))return false;
        var a=Variety(b);var other=Variety(donor);
        if(other==null)return true;
        return other.Donor&&(a==null||b.Cultivar!=donor.Cultivar&&Math.Abs(a.Group-other.Group)<=1);
    }
    public bool Pair(Site b)=>S.Sites.Any(x=>Compatible(b,x)&&Fruit(x.Id)!.Days>=6);
    internal static bool ValidFruit(FruitTree t,Site b){
        if(!b.ValidBays)return false;
        var a=Variety(b);int n=a?.Alone??4,full=n+(a?.Bonus??2);
        // Nach Blütenfrost trägt ein Ansatz weniger Äpfel, mindestens einen.
        return (t.Fruit==n||t.Fruit==full||t.Frost>0&&t.Fruit>=1&&t.Fruit<full)&&t.Days>=(a?.First??9)&&t.Days-t.LastPick>=(a?.Interval??6);
    }
    public const int WoodLots=4;

    static void Grove(State s,Func<int,int> draw){
        foreach(var p in s.Land.Where(p=>p.Owner!=0)){
            for(int i=0;i<WoodLots+1;i++){
                for(int trial=0;trial<24;trial++){
                    var at=new Cell(24*p.Key.X+draw(22)-11,24*p.Key.Z+draw(22)-11);
                    var tree=new Site(s.Farm.Next,"wood",at,0,p.Owner);
                    // The middle remains clean arable land. Trees are natural, never prefabricated farm equipment.
                    if(Math.Abs(at.X-24*p.Key.X)<5&&Math.Abs(at.Z-24*p.Key.Z)<5)continue;
                    if(s.Sites.Any(b=>b.Kind=="wood"?Range(b,tree)<4:
                        b.Cells().Any(c=>Math.Abs(c.X-at.X)<3&&Math.Abs(c.Z-at.Z)<3)))continue;
                    s.Farm.Next++;s.Sites.Add(tree);break;
                }
            }
        }
    }

    Result PrepareSapling(Site b){
        if(!SaplingReady(b)&&b.Cultivar is {} key&&InDelivery(key))return No("Erst den bezahlten Jungbaum abholen.");
        if(F.Money<BuildCost(b,0))return No($"Ein {FruitOf(b.Cultivar).Tree} kostet {Euro.Show(b.Price)}.");
        var route=Map.Find(Player.Next??Player.At,b.Door);
        if(route==null)return No("Kein Zugang zum Pflanzloch.");
        Player.Jobs.Add(new("plant",b.Door,K:b.Cultivar??""));
        return Yes(SaplingReady(b)?"Jungbaum aus dem Lager eingeplant.":"Pflanzauftrag vorgemerkt. Zahlung beim Pflanzen.");
    }
    Result Plant(Cell door,string variant){
        var b=new Site(F.Next,"apple",door.Offset(0,-1),0,0){Cultivar=variant==""?null:variant};
        var ok=CheckSite(b);if(!ok.Ok)return ok;
        decimal price=BuildCost(b,0);
        if(F.Money<price)return No("Nicht genug Geld für den Jungbaum.");
        if(price==0){
            var used=Retail().Planted??=[];
            used[variant]=used.GetValueOrDefault(variant)+1;
        }else{
            if(variant!=""&&InDelivery(variant))return No("Der bezahlte Baum ist noch unterwegs.");
            Pay("Baumschule",price,variant,site:b.Id);
        }
        S.Sites.Add(b);F.Next++;S.Trees.Add(new(){Id=b.Id,Moisture=F.Weather=="rain"?4:3});Rebuild();
        return Yes($"{FruitName(b.Cultivar)} gepflanzt   ·   "+(price==0?"aus dem Lager":"−"+Euro.Show(price)));
    }
    Result GiveWater(int id){
        var t=Fruit(id)!;
        if(F.Weather=="rain"||t.Moisture>=4)return No("Die Wurzeln sind feucht.");
        int n=Math.Min((int)S.Water.Can,4-t.Moisture);
        if(n==0)return No("Kein Wasser mehr in der Kanne.");
        S.Water.Consume(n);t.Moisture+=n;
        return Yes($"{FruitOf(By(id)?.Cultivar).Tree}   ·   {n} l gegossen");
    }
    Result Pick(int id){
        var t=Fruit(id)!;var tree=By(id)!;var fruit=FruitOf(tree.Cultivar);string k=fruit.Key;
        if(t.Fruit==0)return No($"Der Baum trägt aktuell keine {fruit.Plural}.");
        if(t.Fruit>Capacity-Stock)return No("Für die ganze Ernte ist zu wenig Platz im Lager.");
        int count=t.Fruit;int bag=Math.Min(count,F.Free(true));F.Bag[k][1]+=bag;F.House[k][1]+=count-bag;
        F.Collection[k]=F.Collection.GetValueOrDefault(k)+count;
        RecordHarvest(k,1,count);
        F.Log.Harvest[k]=F.Log.Harvest.GetValueOrDefault(k)+count;F.Log.Grades[1]+=count;
        F.Stats["harvests"]++;F.Xp+=3;
        S.Lots.Add(new(F.Next++,k,1,count,F.Day,F.Day+(Variety(tree)?.Keep??ShelfLife(k))-1){Cultivar=tree.Cultivar,Source=id});
        t.Fruit=0;t.LastPick=t.Days;t.RipeDay=0;
        return Yes($"+{count} {fruit.Plural}   ·   aus eigenem Anbau");
    }
    void FruitNight(){
        foreach(var t in S.Trees){
            if(F.Season!=3&&t.Moisture>0){t.Moisture--;t.Days++;}
        }
        foreach(var t in S.Trees){
            if(t.Fruit>0){
                if(F.Day+1-t.RipeDay>=7||F.Season==3){
                    F.Log.Events.Add($"{t.Fruit} {FruitOf(By(t.Id)?.Cultivar).Plural} sind vom Baum gefallen.");
                    S.Fallen+=t.Fruit;t.Fruit=0;t.LastPick=t.Days;t.RipeDay=0;
                }
            }else if(F.Season is 1 or 2){
                var tree=By(t.Id)!;var a=Variety(tree);
                if(a is {Season:>0}&&a.Season!=F.Season||t.Days<(a?.First??9)||t.Days-t.LastPick<(a?.Interval??6))continue;
                int full=(a?.Alone??4)+(Pair(tree)?a?.Bonus??2:0),loss=Math.Min(full-1,BlossomLoss(t));
                t.Fruit=full-loss;t.RipeDay=F.Day+1;
                if(loss>0&&S.Frost is {} frost)frost.Apples=Math.Min(DryLedger.Counter,frost.Apples+loss);
                F.Log.Events.Add($"{FruitOf(tree.Cultivar).Harvest} bereit   ·   {t.Fruit} Früchte"+(loss>0?$"   ·   {loss} weniger nach Blütenfrost":""));
            }
        }
    }
}
