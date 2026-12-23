using System.Text.Json.Serialization;  // ↳ Importiert System.Text.Json.Serialization
using Bloom;  // ↳ Importiert Bloom
using static Bloom.Result;  // ↳ Importiert Bloom.Result
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public sealed class FruitTree  // ↳ Definiert die Klasse FruitTree
{  // ↳ Beginn von FruitTree
    public int Id,Days,Moisture=3,Fruit,RipeDay,LastPick;  // ↳ Legt Id, Days, Moisture, Fruit, RipeDay, LastPick vom Typ int an
    // Nächte mit Blütenfrost im laufenden Jahr. Der nächste Frühling beginnt wieder ohne.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Frost;  // ↳ Legt Frost vom Typ int an
    // Winterruhe seit dem letzten Herbst (BP-103.04). Ohne Eintrag treibt der Baum im Frühling nach dem Kalender aus.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public TreeRest? Rest;  // ↳ Alte Spielstände ohne Feld bleiben gültig.
    // Fallobst unter dem Baum (BP-034.13): alle gefallenen Früchte und wie viele davon schon faulen.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Ground,Rotten;  // ↳ Alte Spielstände ohne Fallobst bleiben gültig.
    public int Stage=>Days<3?0:Days<6?1:Days<9?2:3;  // ↳ Stage liefert je nach Days<3 entweder 0 oder Days<6?1:Days<9?2…
    // Sechs feste Fruchtansätze, mit je drei Bit für bis zu sieben belastete Nächte. Kein Verlauf pro Spieltag.
    public const int Spurs=6,FreshBendMm=65;  // ↳ Die Frucht zieht sofort am Stiel. Das Holz gibt über Nacht weiter nach.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int BoughMemory;  // ↳ Alte Bäume starten ohne angenommene Vorbelastung.
    public int BoughNights(int spur){  // ↳ Liest nur die Vorgeschichte des angesprochenen Fruchtzweigs.
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual((uint)spur,(uint)Spurs);  // ↳ Außerhalb der sechs Ansätze gibt es keine gespeicherte Last.
        return (BoughMemory>>(3*spur))&7;  // ↳ Je Zweig ein Wert zwischen null und sieben.
    }  // ↳ Ende der Abfrage.
    public int ResidualBendMm(int spur)=>BoughNights(spur)*7;  // ↳ Sieben Millimeter Restbiegung je noch wirksamer Nacht.
    public int BoughBendMm(int spur)=>ResidualBendMm(spur)+(spur<Fruit?FreshBendMm:0);  // ↳ Beim Pflücken verschwindet nur die direkte Last.
    internal void RememberLoad(){  // ↳ Misst die eben vergangene Nacht vor Fruchtfall oder neuem Ertrag.
        if(Fruit==0&&BoughMemory==0)return;  // ↳ Bei vollständig entspannten Zweigen ist nichts zu tun.
        int next=0;  // ↳ Liest alle Zweige aus demselben Stand.
        for(int i=0;i<Spurs;i++)next|=Math.Clamp(BoughNights(i)+(i<Fruit?1:-1),0,7)<<(3*i);  // ↳ Ein unbelasteter Ast erholt sich über Nacht.
        BoughMemory=next;  // ↳ Lädt und speichert mit dem zugehörigen Baum.
    }  // ↳ Ende des täglichen Übergangs.
}  // ↳ Ende von FruitTree
// Frucht eines Obstbaums. Die Sorte in Inhalte/sort.json nennt sie im Feld fruit, ohne Angabe ist es der Apfel.
// Name, Mehrzahl, Baum und Ernte stehen hier, damit Texte und Bücher keine Apfelwörter fest einbauen.
public sealed record TreeFruit(string Key,string Name,string Plural,string Tree,string Harvest,string Latin,string Family,  // ↳ Definiert den Datensatz TreeFruit
    decimal Base,int[] Season,bool Raw,string Note);  // ↳ Übernimmt Base vom Typ decimal
public sealed partial class Valley  // ↳ Definiert die Klasse Valley
{  // ↳ Beginn von Valley
    // Der Apfel steht zuerst: Alte Höfe und Bäume ohne Sorte tragen Äpfel.
    public static readonly TreeFruit[] TreeFruits=[  // ↳ Initialisiert TreeFruits mit [ new("apple","Apfel","Äpfel","Apfelbaum"…
        new("apple","Apfel","Äpfel","Apfelbaum","Apfelernte","Malus domestica","Rosengewächse",6,[1,2],true,"Frisch aus dem Obstgarten."),  // ↳ Ergänzt das Feld TreeFruits
        new("quince","Quitte","Quitten","Quittenbaum","Quittenernte","Cydonia oblonga","Rosengewächse",7,[2],false,  // ↳ Ergänzt das Feld TreeFruits
            "Duftende Herbstfrucht. Roh hart, gekocht für Gelee und Brot."),  // ↳ Übergibt "Duftende Herbstfrucht. Roh hart, gekocht…
        new("plum","Zwetschge","Zwetschgen","Zwetschgenbaum","Zwetschgenernte","Prunus domestica","Rosengewächse",5,[1,2],true,  // ↳ Ergänzt das Feld TreeFruits
            "Spätsommerfrucht für Kuchen und Mus."),  // ↳ Übergibt "Spätsommerfrucht für Kuchen und Mus."
        new("apricot","Aprikose","Aprikosen","Aprikosenbaum","Aprikosenernte","Prunus armeniaca","Rosengewächse",8,[1],true,  // ↳ Ergänzt das Feld TreeFruits
            "Frühe Sommerfrucht, druckempfindlich."),  // ↳ Übergibt "Frühe Sommerfrucht, druckempfindlich."
        new("peach","Pfirsich","Pfirsiche","Pfirsichbaum","Pfirsichernte","Prunus persica","Rosengewächse",8,[1],true,  // ↳ Ergänzt das Feld TreeFruits
            "Saftige Sommerfrucht, kurz haltbar."),  // ↳ Übergibt "Saftige Sommerfrucht, kurz haltbar."
        new("pomegranate","Granatapfel","Granatäpfel","Granatapfelbaum","Granatapfelernte","Punica granatum","Weiderichgewächse",12,[2],true,  // ↳ Ergänzt das Feld TreeFruits
            "Wärmeliebend. Braucht einen geschützten, sonnigen Platz."),  // ↳ Übergibt "Wärmeliebend. Braucht einen geschützten,…
        new("pear","Birne","Birnen","Birnbaum","Birnenernte","Pyrus communis","Rosengewächse",6.5m,[1,2],true,  // ↳ Birne (BP-034.03): Sommer- und Herbstsorten, meist mit Pollenspender.
            "Saftige Spätsommer- und Herbstfrucht. Reift nach der Ernte nach."),  // ↳ Hinweis an der Ware.
        new("cherry","Kirsche","Kirschen","Kirschbaum","Kirschernte","Prunus avium","Rosengewächse",9,[1],true,  // ↳ Süßkirsche (BP-034.03): nur im Sommer, kurz haltbar.
            "Kurze Frühsommerernte. Reife Kirschen platzen nach Regen leicht, deshalb rasch verkaufen."),  // ↳ Hinweis an der Ware.
    ];  // ↳ Ergänzt das Feld TreeFruits
    public static bool TreeFruitKey(string key)=>Array.Exists(TreeFruits,t=>t.Key==key);  // ↳ TreeFruitKey liefert Array.Exists(TreeFruits,t=>t.Key==key)
    TreeFruit FruitOn(FruitTree t)=>FruitOf(By(t.Id)?.Cultivar);  // ↳ FruitOn liefert FruitOf(By(t.Id)?.Cultivar)
    // Tragen alle genannten Bäume dieselbe Frucht, heißen sie danach, sonst Obstbäume und Früchte.
    (string Trees,string Fruits) TreeWords(IEnumerable<FruitTree> trees){  // ↳ Definiert TreeWords mit Rückgabetyp (string Trees,string Fruits)
        var kinds=trees.Select(FruitOn).Distinct().ToList();  // ↳ Initialisiert kinds mit eine Liste aus trees.Select(FruitOn).Distinct()
        return kinds.Count==1?(kinds[0].Tree[..^4]+"bäume",kinds[0].Plural):("Obstbäume","Früchte");  // ↳ Liefert je nach kinds.Count==1 entweder (kinds[0].Tree[.… oder ("Obstbäume"…
    }  // ↳ Ende von TreeWords
    // Zahl mit dem Fruchtwort der genannten Bäume, etwa „1 Apfel“, „3 Kirschen“ oder bei gemischten Bäumen „1 Frucht“.
    string FruitCount(IEnumerable<FruitTree> trees,int n){  // ↳ Für die Spätfrostkette (BP-032.17), die verlorene Früchte zählt.
        var kinds=trees.Select(FruitOn).Distinct().ToList();  // ↳ Früchte der genannten Bäume, wie in TreeWords.
        return $"{n} {(kinds.Count==1?(n==1?kinds[0].Name:kinds[0].Plural):n==1?"Frucht":"Früchte")}";  // ↳ Einzahl nur bei genau einer Frucht, so steht nie „1 Äpfel“ da.
    }  // ↳ Ende von FruitCount
    // Obstarten, deren Blüten schon in einer einfachen Frostnacht erfrieren, wie BlossomStage sie bestimmt, etwa „Aprikose, Pfirsich und Granatapfel“.
    static string TenderBlossoms=>WareList([..TreeFruits.Where(t=>Atlas.Profiles.TryGetValue(t.Key,out var p)&&p.Climate=="warm").Select(t=>t.Key)]);  // ↳ Aus dem Klima im Pflanzenatlas, eine neue wärmeliebende Obstart steht damit von selbst im Text.
    // Mehrertrag je Fruchtansatz durch einen passenden Pollenspender über alle Sorten, etwa „1 bis 3“.
    static string PollenBonus{get{  // ↳ Für den Rat der Spätfrostkette, der früher pauschal zwei Äpfel versprach.
        int[] bonus=[..Library.Varieties.Values.Where(v=>v.Orchard!=null).Select(v=>v.Orchard!.Bonus)];  // ↳ Bonus jeder Obstsorte aus Inhalte/sort.json.
        return bonus.Min()==bonus.Max()?$"{bonus.Min()}":$"{bonus.Min()} bis {bonus.Max()}";  // ↳ Eine Zahl, wenn alle Sorten gleich viel gewinnen.
    }}  // ↳ Ende von PollenBonus
    public static TreeFruit FruitOf(string? cultivar)=>  // ↳ FruitOf liefert Array.Find(TreeFruits,t=>t.Key==(cultivar…
        Array.Find(TreeFruits,t=>t.Key==(cultivar is {} id&&Library.Varieties.TryGetValue(id,out var card)?card.Orchard!.Fruit:"apple"))!;  // ↳ Ruft Array.Find auf
    // Keep 3D-only goods and prices out of desktop games, even inside the same process.
    public static Catalog Content {get;}=Data.Copy(Data.Book);  // ↳ Definiert die Eigenschaft Content vom Typ Catalog
    public static BloomContent Library {get;}  // ↳ Definiert die Eigenschaft Library vom Typ BloomContent
    public static PlantAtlas Atlas {get;}  // ↳ Definiert die Eigenschaft Atlas vom Typ PlantAtlas
    static Valley(){  // ↳ Initialisiert eine Instanz von Valley
        // Eggs in the valley are supplied by individual hens, up to six per run.
        // Balance for the new market without editing the original catalog on disk.
        Valley.Content.Goods["egg"].Base=7;  // ↳ Setzt Valley.Content.Goods["egg"]… auf 7
        Fishery.AddGoods(Content);  // ↳ Ruft Fishery.AddGoods mit Content auf
        AddWildflowers(Content);  // ↳ Wiesenblumen aus der eigenen Wiese, siehe Wildflowers.cs.
        Apiary.AddGoods(Content);  // ↳ Honig und Wachs vom Bienenstand (BP-052.01), ohne Zufallszug in der Wochennachfrage.
        // Neue Baumfrüchte folgen der Wochennachfrage ohne Zufallszug, damit Wetter und Saatwürfe alter Höfe gleich bleiben.
        foreach(var t in TreeFruits)  // ↳ Verarbeitet jedes t aus TreeFruits
            if(!Valley.Content.Goods.TryAdd(t.Key,new Good{Name=t.Name,Latin=t.Latin,Family=t.Family,  // ↳ Lehnt die Eingabe mit InvalidOperationException ab, falls !Valley.Content.Goods.TryAdd(t.Key,new…
                Base=t.Base,Yield=6,Season=t.Season,Note=t.Note,WeeklyDemand=t.Key!="apple"}))  // ↳ Setzt Base auf t.Base
                throw new InvalidOperationException(t.Name+" doppelt definiert");  // ↳ Lehnt die Eingabe mit InvalidOperationException ab
        Pasture.AddGoods(Content);  // ↳ Wolle, Garn, Ziegenmilch, Frischkäse und Joghurt der Weidetiere (BP-054.01), ohne Zufallszug in der Wochennachfrage.
        Outskirts.AddGoods(Content);  // ↳ Wildkräuter, Waldfrüchte, Pilze und Bachfische aus dem Umland (BP-093.01), ohne Zufallszug in der Wochennachfrage.
        Smokery.AddGoods(Content);  // ↳ Räucherfisch aus Teich, Dorfsee und Talbach (BP-047.13), nach den Fischen des Umlands und ohne Zufallszug.
        Atlas=PlantAtlas.Install(Content);  // ↳ Setzt Atlas auf PlantAtlas.Install(Content)
        Library=BloomContent.Load(Content,Atlas);  // ↳ Setzt Library auf BloomContent.Load(Content,Atlas)
    }  // ↳ Ende von Valley
    public static bool Produce(string key)=>Fishery.IsFish(key)||key=="egg"||Apiary.IsGood(key)||Pasture.IsGood(key)||key==Wildflower||TreeFruitKey(key)||Valley.Content.Crop(key)||Valley.Content.Recipe(key)||Outskirts.IsGood(key)||Smokery.IsGood(key);  // ↳ Hofware aus Teich, Stall, Bienenstand, Offenstall, Wiese, Obstgarten, Beet, Küche, Umland oder Räucherkammer.
    public FruitTree? Fruit(int id)=>S.Trees.Find(t=>t.Id==id);  // ↳ Fruit liefert S.Trees.Find(t=>t.Id==id)
    public static OrchardSpec? Variety(Site b)=>b.Cultivar is {} id?Library.Varieties[id].Orchard:null;  // ↳ Variety liefert je nach b.Cultivar is {} id entweder Library.Varieties… oder null
    public static string FruitName(string? id)=>id==null?"Apfelbaum":Library.Varieties[id].Name;  // ↳ FruitName liefert je nach id==null entweder "Apfelbaum" oder Library.Varieties…
    // Bestäuben kann nur ein Baum derselben Frucht.
    static bool SameFruit(Site b,Site donor)=>FruitOf(b.Cultivar)==FruitOf(donor.Cultivar);  // ↳ SameFruit liefert FruitOf(b.Cultivar)==FruitOf(donor…
    static double TreeDistanceSquared(Site a,Site b){  // ↳ Vergleicht die festen Grenzen in Quadratzentimetern ohne Rundungsfehler an der Metergrenze.
        double x=Math.Round((a.X-b.X)*100),z=Math.Round((a.Z-b.Z)*100);  // ↳ Beide Stammorte liegen auf ganzen Zentimetern.
        return x*x+z*z;  // ↳ Auch diagonale Abstände bleiben bis zum Vergleich exakt.
    }
    public static bool Compatible(Site b,Site donor){  // ↳ Definiert Compatible mit Rückgabetyp bool
        if(b.Kind!="apple"||donor.Kind!="apple"||donor.Id==b.Id||TreeDistanceSquared(b,donor)>800*800||!SameFruit(b,donor))return false;  // ↳ Liefert false, falls b.Kind!="apple"||donor.Kind!…
        var a=Variety(b);var other=Variety(donor);  // ↳ Initialisiert a mit Variety(b)
        if(other==null)return true;  // ↳ Liefert true, falls other==null
        return other.Donor&&(a==null||b.Cultivar!=donor.Cultivar&&Math.Abs(a.Group-other.Group)<=1);  // ↳ Liefert other.Donor&&(a==null||b.Cultivar!=donor…
    }  // ↳ Ende von Compatible
    public bool Pair(Site b)=>S.Sites.Any(x=>Compatible(b,x)&&Fruit(x.Id)!.Days>=6);  // ↳ Pair liefert ob es einen Treffer in S.Sites gibt
    internal static bool ValidFruit(FruitTree t,Site b){  // ↳ Definiert ValidFruit mit Rückgabetyp bool
        if(!b.ValidBays)return false;  // ↳ Liefert false, falls !b.ValidBays
        var a=Variety(b);int n=a?.Alone??4,full=n+(a?.Bonus??2);  // ↳ Initialisiert a mit Variety(b)
        // Nach Blütenfrost trägt ein Ansatz weniger Äpfel, mindestens einen.
        return (t.Fruit==n||t.Fruit==full||t.Frost>0&&t.Fruit>=1&&t.Fruit<full)&&t.Days>=(a?.First??9)&&t.Days-t.LastPick>=(a?.Interval??6);  // ↳ Liefert (t.Fruit==n||t.Fruit==full||t.Frost>0&&t…
    }  // ↳ Ende von ValidFruit
    public const int WoodLots=4;  // ↳ Initialisiert WoodLots mit 4

    static void Grove(State s,Func<int,int> draw){  // ↳ Definiert die Aktion Grove
        foreach(var p in s.Land.Where(p=>p.Owner!=0)){  // ↳ Verarbeitet jedes p aus s.Land.Where(p=>p.Owner!=0)
            for(int i=0;i<WoodLots+1;i++){  // ↳ Wiederholt den Schritt, solange i<WoodLots+1
                for(int trial=0;trial<24;trial++){  // ↳ Wiederholt den Schritt, solange trial<24
                    var at=new Cell(24*p.Key.X+draw(22)-11,24*p.Key.Z+draw(22)-11);  // ↳ Initialisiert at mit ein neues Objekt vom Typ Cell
                    var tree=new Site(s.Farm.Next,"wood",at,0,p.Owner);  // ↳ Initialisiert tree mit ein neues Objekt vom Typ Site
                    // The middle remains clean arable land. Trees are natural, never prefabricated farm equipment.
                    if(Math.Abs(at.X-24*p.Key.X)<5&&Math.Abs(at.Z-24*p.Key.Z)<5)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls Math.Abs(at.X-24*p.Key.X)<5&&Math.Abs(at…
                    if(s.Sites.Any(b=>b.Kind=="wood"?Range(b,tree)<4:  // ↳ Wechselt zum nächsten Durchlauf, falls s.Sites.Any(b=>b.Kind=="wood"?Range(b…
                        b.Cells().Any(c=>Math.Abs(c.X-at.X)<3&&Math.Abs(c.Z-at.Z)<3)))continue;  // ↳ Ruft b.Cells().Any auf
                    s.Farm.Next++;s.Sites.Add(tree);break;  // ↳ Erhöht s.Farm.Next um eins
                }  // ↳ Ende von Zählschleife
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Schleife über s.Land.Where(p=>p.Owner!=0)
    }  // ↳ Ende von Grove

    Result PrepareSapling(Site b){  // ↳ Definiert PrepareSapling mit Rückgabetyp Result
        if(!SaplingReady(b)&&b.Cultivar is {} key&&InDelivery(key))return No("Erst den bezahlten Jungbaum abholen.");  // ↳ Meldet die Ablehnung „Erst den bezahlten Jungbaum abholen.“, falls !SaplingReady(b)&&b.Cultivar is {}…
        if(F.Money<BuildCost(b,0))return No($"Ein {FruitOf(b.Cultivar).Tree} kostet {Euro.Show(b.Price)}.");  // ↳ Ruft No auf, falls F.Money<BuildCost(b,0)
        var route=Map.Find(Player.Next??Player.At,b.Door);  // ↳ Initialisiert route mit Map.Find(Player.Next??Player.At,b.Door)
        if(route==null)return No("Kein Zugang zum Pflanzloch.");  // ↳ Meldet die Ablehnung „Kein Zugang zum Pflanzloch.“, falls route==null
        Player.Jobs.Add(new("plant",b.Door,K:b.Cultivar??""){TreeSpot=b.Pivot is {} pivot?new SaplingSpot(b.At,pivot):null});  // ↳ Merkt Stamm und Zugang getrennt für freie Pflanzorte vor.
        return Yes(SaplingReady(b)?"Jungbaum aus dem Lager eingeplant.":"Pflanzauftrag vorgemerkt. Zahlung beim Pflanzen.");  // ↳ Ruft Yes auf
    }  // ↳ Ende von PrepareSapling
    Result Plant(TaskOrder job){  // ↳ Führt den geprüften Pflanzauftrag am Ziel aus.
        var variant=job.K;var b=job.SaplingSite(F.Next);  // ↳ Pflanzt genau am vorgesehenen Punkt.
        if(!b.ValidBays||b.Door!=job.Goal)return No("Der Zugang passt nicht zum Pflanzloch.");  // ↳ Prüft denselben Zugang wie im gespeicherten Auftrag.
        var ok=CheckSite(b);if(!ok.Ok)return ok;  // ↳ Initialisiert ok mit CheckSite(b)
        decimal price=BuildCost(b,0);  // ↳ Initialisiert price mit BuildCost(b,0)
        if(F.Money<price)return No("Nicht genug Geld für den Jungbaum.");  // ↳ Meldet die Ablehnung „Nicht genug Geld für den Jungbaum.“, falls F.Money<price
        if(price==0){  // ↳ Führt den Zweig aus, wenn price==0
            var used=Retail().Planted??=[];  // ↳ Initialisiert used mit Retail().Planted??=[]
            used[variant]=used.GetValueOrDefault(variant)+1;  // ↳ Setzt used[variant] auf used.GetValueOrDefault(variant)+1
        }else{  // ↳ Ende von Bedingung price==0
            if(variant!=""&&InDelivery(variant))return No("Der bezahlte Baum ist noch unterwegs.");  // ↳ Meldet die Ablehnung „Der bezahlte Baum ist noch unterwegs.“, falls variant!=""&&InDelivery(variant)
            Pay("Baumschule",price,variant,site:b.Id);  // ↳ Ruft Pay auf
        }  // ↳ Ende von Alternativzweig
        S.Sites.Add(b);F.Next++;S.Trees.Add(new(){Id=b.Id,Moisture=F.Weather=="rain"?4:3});Rebuild();  // ↳ Ergänzt b in S.Sites
        return Yes($"{FruitName(b.Cultivar)} gepflanzt   ·   "+(price==0?"aus dem Lager":"−"+Euro.Show(price)));  // ↳ Ruft Yes auf
    }  // ↳ Ende von Plant
    Result GiveWater(int id){  // ↳ Definiert GiveWater mit Rückgabetyp Result
        var t=Fruit(id)!;  // ↳ Initialisiert t mit Fruit(id)!
        if(F.Weather=="rain"||t.Moisture>=4)return No("Die Wurzeln sind feucht.");  // ↳ Meldet die Ablehnung „Die Wurzeln sind feucht.“, falls F.Weather=="rain"||t.Moisture>=4
        int n=Math.Min((int)S.Water.Can,4-t.Moisture);  // ↳ Initialisiert n mit den kleineren Wert aus ((int)S.Water.Can,4-t.Moisture)
        if(n==0)return No("Kein Wasser mehr in der Kanne.");  // ↳ Meldet die Ablehnung „Kein Wasser mehr in der Kanne.“, falls n==0
        S.Water.Consume(n);t.Moisture+=n;  // ↳ Ruft S.Water.Consume mit n auf
        return Yes($"{FruitOf(By(id)?.Cultivar).Tree}   ·   {n} l gegossen");  // ↳ Ruft Yes auf
    }  // ↳ Ende von GiveWater
    Result Pick(int id){  // ↳ Definiert Pick mit Rückgabetyp Result
        var t=Fruit(id)!;var tree=By(id)!;var fruit=FruitOf(tree.Cultivar);string k=fruit.Key;  // ↳ Initialisiert t mit Fruit(id)!
        if(t.Fruit==0)return No($"Der Baum trägt aktuell keine {fruit.Plural}.");  // ↳ Ruft No auf, falls t.Fruit==0
        if(t.Fruit>Capacity-Stock)return No("Für die ganze Ernte ist zu wenig Platz im Lager.");  // ↳ Meldet die Ablehnung „Für die ganze Ernte ist zu wenig Platz im Lager.“, falls t.Fruit>Capacity-Stock
        int count=t.Fruit;int bag=Math.Min(count,F.Free(true));F.Bag[k][1]+=bag;F.House[k][1]+=count-bag;  // ↳ Initialisiert count mit t.Fruit
        F.Collection[k]=F.Collection.GetValueOrDefault(k)+count;  // ↳ Setzt F.Collection[k] auf F.Collection.GetValueOrDefault(k)+count
        RecordHarvest(k,1,count);  // ↳ Ruft RecordHarvest auf
        F.Log.Harvest[k]=F.Log.Harvest.GetValueOrDefault(k)+count;F.Log.Grades[1]+=count;  // ↳ Setzt F.Log.Harvest[k] auf F.Log.Harvest.GetValueOrDefault(k)+count
        F.Stats["harvests"]++;F.Xp+=3;  // ↳ Erhöht F.Stats["harvests"] um eins
        S.Lots.Add(new(F.Next++,k,1,count,F.Day,F.Day+(Variety(tree)?.Keep??ShelfLife(k))-1){Cultivar=tree.Cultivar,Source=id});  // ↳ Ergänzt new(F.Next++,k,1,count,F.Day,F… in S.Lots
        t.Fruit=0;t.LastPick=t.Days;t.RipeDay=0;  // ↳ Setzt t.Fruit auf 0
        return Yes($"+{count} {fruit.Plural}   ·   aus eigenem Anbau");  // ↳ Ruft Yes auf
    }  // ↳ Ende von Pick
    void FruitNight(){  // ↳ Definiert die Aktion FruitNight
        RestNight();  // ↳ Kältestunden, Ende der Ruhe und Austrieb vor dem Wachstum der Nacht fortschreiben.
        WindfallNight();  // ↳ Liegendes Fallobst fault weiter, bevor neue Früchte fallen.
        foreach(var t in S.Trees){  // ↳ Verarbeitet jedes t aus S.Trees
            if(F.Season!=3&&t.Moisture>0){t.Moisture--;t.Days++;}  // ↳ Führt den Zweig aus, wenn F.Season!=3&&t.Moisture>0
        }  // ↳ Ende von Schleife über S.Trees
        foreach(var t in S.Trees){  // ↳ Verarbeitet jedes t aus S.Trees
            if(t.Fruit>0){  // ↳ Führt den Zweig aus, wenn t.Fruit>0
                if(F.Day+1-t.RipeDay>=7||F.Season==3){  // ↳ Führt den Zweig aus, wenn F.Day+1-t.RipeDay>=7||F.Season==3
                    Drop(t);  // ↳ Die Früchte fallen und bleiben als Fallobst unter dem Baum liegen.
                }  // ↳ Ende von Bedingung F.Day+1-t.RipeDay>=7||F.Season=…
            }else if(F.Season is 1 or 2){  // ↳ Ende von Bedingung t.Fruit>0
                var tree=By(t.Id)!;var a=Variety(tree);  // ↳ Initialisiert tree mit By(t.Id)!
                if(a is {Season:>0}&&a.Season!=F.Season||t.Days<(a?.First??9)||t.Days-t.LastPick<(a?.Interval??6))continue;  // ↳ Wechselt zum nächsten Durchlauf, falls a is {Season:>0}&&a.Season!=F.Season||t…
                int full=(a?.Alone??4)+(Pair(tree)?a?.Bonus??2:0),loss=Math.Min(full-1,BlossomLoss(t));  // ↳ Legt full, loss vom Typ int an
                t.Fruit=full-loss;t.RipeDay=F.Day+1;  // ↳ Setzt t.Fruit auf full-loss
                if(loss>0&&S.Frost is {} frost)frost.Apples=Math.Min(DryLedger.Counter,frost.Apples+loss);  // ↳ Setzt frost.Apples auf den kleineren Wert aus (DryLedger.Counter,frost.Apples+loss), falls loss>0&&S.Frost is {} frost
                F.Log.Events.Add($"{FruitOf(tree.Cultivar).Harvest} bereit   ·   {Measures.Count(t.Fruit,"Frucht","Früchte")}"+(loss>0?$"   ·   {loss} weniger nach Blütenfrost":""));  // ↳ Meldet die reife Ernte im Tagesbericht, eine einzelne Frucht in der Einzahl.
            }  // ↳ Ende von Bedingung F.Season is 1 or 2
        }  // ↳ Ende von Schleife über S.Trees
    }  // ↳ Ende von FruitNight
}  // ↳ Ende von Valley
