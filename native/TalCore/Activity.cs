using Bloom;
using System.Text.Json.Serialization;
using static Bloom.Result;
namespace Tal;

public sealed record TaskOrder(string Tool,Cell Goal,int Id=0,string K="",int Q=0,int Units=0,int Buyer=0){
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public BedOutline? Form {get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public bool CutBack {get;init;}
    internal Site BedSite(int id)=>new(id,"bed",Goal,0,0){Raised=Raised,Form=Form};
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public bool Raised {get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Density {get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Request {get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int WakeDay {get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public decimal Agreed {get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public bool Direct {get;init;}
    // Total quoted percentage on both sides of the agreement. Zero denotes a legacy price.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int BidPoints {get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public bool Cents {get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public decimal UnitPrice {get;init;}
    // Null retains the full reservoir for existing saves. Zero means just the crop's current demand.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public int? WaterTarget {get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public decimal? DoseLitres {get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Cut {get;init;}
    // Seed lot of a sowing, fixed when the order is placed (0 = trade seed),
    // and the bed of the pollen donor of a cross.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Line {get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Mate {get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public decimal PourLeft {get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public decimal PourGoal {get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int SeedUnits {get;init;}
    [JsonIgnore] public int SeedCost=>Tool!="sow"?0:SeedUnits>0?SeedUnits:Planting.For(Valley.Content.Goods[K],Density).Portions;
}
// Visual receipt of the latest handover. Never a second, saleable stock of goods.
public sealed record Purchase(string K,int Units);
public sealed class Agent
{
    public int Id;
    public decimal Wallet;
    public int Visits;
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public Purchase? Shopping;
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public PaySlip? LastPay;
    public string Name="";
    public Cell At;
    public Cell? Next;
    public double Alpha,Metres,Rest,Work;
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int SoilMarks;
    // Accumulate on successful work only, never per frame or queued action.
    internal void Stain(TaskOrder job,int moisture){
        int exposure=job.Tool switch{
            "earth" or "hoe" or "sift"=>24,
            "uproot" or "plant" or "weed" or "blend" or "fish_filter"=>16,
            "harvest" or "sow" or "feed" or "fish_clean"=>10,
            "water" or "roots" or "mow" or "hen_care"=>6,
            _=>0
        };
        SoilMarks=Math.Min(100,SoilMarks+exposure*(100+moisture)/100);
    }
    public List<TaskOrder> Jobs=[];
    [JsonIgnore] public Queue<Cell> Road=new();
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public List<int>? Dispatch;
    public double X=>At.X+.5+((Next?.X??At.X)-At.X)*Alpha;
    public double Z=>At.Z+.5+((Next?.Z??At.Z)-At.Z)*Alpha;
    public string Action=>Next!=null?Jobs.FirstOrDefault()?.Tool is "sell" or "deliver" or "return" or "unload" or "handout" or "recall"?"carry":"walk":
        Work<=0?"idle":Jobs.FirstOrDefault()?.Tool??"idle";
}
public sealed record Trade(int Stall,int Buyer,string K,int Q,int Units,decimal Price,double Metres,double Minutes,bool Staff){
    public int Request {get;init;}
    public decimal UnitPrice {get;init;}
    public int SelectedBuyer {get;init;}
    internal int BidPoints {get;init;}
}
public sealed partial class Valley
{
    public static double Duration(string tool)=>tool switch{
        "collect_goods"=>1.35,"receive_goods"=>1.05,"draw_well"=>2.8,"draw_tank"=>2.3,"purify"=>6.0,"water_sample"=>3.1,"empty_can"=>1.2,
        "blend"=>3.8,"sift"=>2.5,"packrun"=>1.4,"handout"=>1.8,"unload" or "recall"=>1.15,
        "uproot"=>2.3,"mow"=>3.3,"prune"=>3.8,"nurse"=>2.6,"save_seed"=>2.35,"cross"=>3.4,"sit"=>PauseMinutes/ClockRate,
        "return" or "deliver"=>1.05,"load"=>1.15,"cook"=>3.25,"jar"=>1.3,"hen_feed"=>1.45,"hen_water"=>1.65,"hen_care"=>2,"hen_breed"=>1.6,"hen_collect"=>1.5,
        "fish_filter"=>4.5,"fish_catch"=>5,"fish_stock"=>2.2,"fish_clean"=>3.6,"fish_feed"=>1.65,"fish_give"=>2.5,
        "take_pack" or "give_back"=>.6,"pick"=>2.5,"plant"=>2.9,"roots"=>1.55,"hoe"=>1.65,"sow"=>1.05,"water"=>1.55,"harvest"=>1.25,"sell"=>1.8,"walk"=>0,_=>1
    };
    public static string Label(string tool)=>tool switch{
        "mount"=>"Montieren","unbolt"=>"Demontieren",
        "switch_site"=>"Anschluss bedienen","collect_goods"=>"Einkauf verladen","receive_goods"=>"Einkauf entladen",
        "draw_well"=>"Brunnen dosieren","draw_tank"=>"Regenwasser holen","purify"=>"Wasser aufbereiten",
        "water_sample"=>"Wasser prüfen","empty_can"=>"Kanne leeren",
        "blend"=>"Kompost ansetzen","sift"=>"Kompost sieben","packrun"=>"Ladung abholen","unload"=>"Ware einlagern","handout"=>"Dorfrunde","recall"=>"Rücktransport",
        "uproot"=>"Pflanzen entfernen","mow"=>"Mähen","prune"=>"Krone schneiden","nurse"=>"Pflanzen pflegen","save_seed"=>"Saatgut gewinnen","cross"=>"Blüten kreuzen",
        "rest"=>"Ausruhen","drink"=>"Wasser trinken","meal"=>"Mahlzeit","snack"=>"Eigene Ernte essen","sit"=>"Pause machen",
        "earth"=>"Erdarbeiten","return"=>"Rücktransport","deliver"=>"Einlagern","load"=>"Ware abholen","cook"=>"Einkochen","jar"=>"Glas abholen","hen_hen"=>"Henne einziehen lassen","hen_rooster"=>"Hahn einziehen lassen",
        "hen_water"=>"Tränke füllen","hen_feed"=>"Hühner füttern","hen_care"=>"Hühner pflegen","hen_collect"=>"Eier sammeln",
        "hen_breed"=>"Brut beginnen","hen_give"=>"Huhn abgeben","fish_filter"=>"Schilf setzen","fish_catch"=>"Angeln","fish_stock"=>"Fische einsetzen","fish_clean"=>"Teich pflegen","fish_feed"=>"Zufüttern","fish_give"=>"Fische abgeben",
        "pick"=>"Äpfel pflücken","plant"=>"Baum pflanzen","roots"=>"Baum gießen","hoe"=>"Boden lockern","sow"=>"Aussäen","fill"=>"Wasser holen","water"=>"Gießen","harvest"=>"Ernten",
        "take_pack"=>"Einpacken","give_back"=>"Zurückstellen","weed"=>"Jäten","feed"=>"Düngen","sell"=>"Verkaufen","store"=>"Tonne füllen","walk"=>"Gehen",_=>"Bummeln"
    };
    public static int ShelfLife(string crop)=>Library.Recipes.TryGetValue(crop,out var r)?r.Cooking!.Keep:Atlas.Freshness.TryGetValue(crop,out int days)?days:crop switch{"carp" or "tench"=>2,"broth" or "aspic"=>10,"egg"=>8,"sauce"=>28,"jam"=>42,"berry" or "lettuce"=>3,"apple"=>12,"tomato"=>5,"radish"=>6,"sunflower" or "lavender"=>14,_=>9};
    public bool Shift=>S.Shifts==F.Day;
    public bool Selling=>Trip is {Target:Village,Returning:false}||Player.Jobs.Concat(Helper.Jobs).Any(j=>j.Tool=="sell");
    public int Reserved=>(Trip?.Units??0)+Player.Jobs.Concat(Helper.Jobs).Where(j=>j.Tool=="sell").Sum(j=>j.Units);
    public const decimal ShiftCost=18m,BasketCost=45m;
    public Result Hire(){
        if(Shift)return No("Mira ist für heute bereits gebucht.");
        if(Helper.Jobs.Count!=0||Helper.Next!=null||Helper.Work>0||Helper.Road.Count!=0)
            return No("Mira ist noch unterwegs.");
        if(F.Money<ShiftCost)return No($"Eine Schicht kostet {Euro.Show(ShiftCost)}.");
        var start=S.Sites.First(x=>x.Kind=="inn").Door;
        if(Map.Find(start,Home.Door)==null)return No("Mira hat keinen Zugang zum Hoflager.");
        Pay("Aushilfe",ShiftCost);S.Shifts=F.Day;S.Trips=0;
        Helper.At=start;
        return Yes($"Mira übernimmt heute bis zu vier Marktwege.  −{Euro.Show(ShiftCost)}");
    }
    public Result Upgrade(){
        if(F.Up["bag"]>0)return No("Du hast bereits den großen Erntekorb.");
        if(F.Money<BasketCost)return No($"Ein großer Erntekorb kostet {Euro.Show(BasketCost)}.");
        Pay("Ausrüstung",BasketCost,"bag");F.Up["bag"]=1;Revision++;return Yes($"Erntekorb   ·   bis zu 14 Stück je Verkauf   ·   −{Euro.Show(BasketCost)}");
    }
    public Result Buy(string key,int units=1){
        if(!Valley.Content.Crop(key)&&key!="compost")return No("Kein Angebot.");
        return Game.Buy(key,units);
    }
    public int FreeSeed(string key)=>FreeSeed(key,Player.Jobs);
    // Sowings handed to the staff keep their seed as well.
    int FreeSeed(string key,List<TaskOrder> jobs)=>F.Seeds[key]-jobs.Concat(StaffSowing).Where(j=>j.Tool=="sow"&&j.K==key).Sum(j=>j.SeedCost);
    public Result Order(string tool,Cell at,string key="")=>Order(tool,at,key,0);
    public Result Order(string tool,Cell at,string key,int density)=>Order(tool,at,key,density,100);
    Result Order(string tool,Cell at,string key,int density,int target)=>QueueTask(tool,at,key,density,target,null);
    Result QueueTask(string tool,Cell at,string key,int density,int target,decimal? dose)=>
        StageTask(Player.Jobs,tool,at,key,density,target,dose);

    // A separate list is a draft. GardenRun checks its complete path, including
    // all refills and returns. Standalone commands still check their own path.
    Result StageTask(List<TaskOrder> jobs,string tool,Cell at,string key,int density,int target,decimal? dose,int mate=0){
        if(Trip?.Actor==0||jobs.Any(j=>GardenWork(j.Tool)||j.Tool=="switch_site"||ShelfJob(j.Tool)||AssemblyJob(j.Tool)||SupplyJob(j.Tool)||WaterWork(j.Tool)||j.Tool is "rest" or "drink" or "meal" or "snack" or "sit" or "cook" or "jar" or "plant" or "earth" or "blend" or "sift"||j.Tool.StartsWith("fish_",StringComparison.Ordinal)||j.Tool.StartsWith("hen_",StringComparison.Ordinal)))
            return No("Erst den aktuellen Besuch abschließen.");
        if(jobs.Count>=WorkLimit)return No("Erst die Auftragsliste abarbeiten.");
        if(!at.Inside&&(tool!="walk"||!Hall.Contains(at)))return No("Außerhalb der Region.");
        var obj=At(at);
        bool cutBack=tool=="cutback";
        if(cutBack){
            if(obj is not {Grows:true,Owner:0}||F.Find(obj.Id) is not {} herb||!Bloom.Game.PerennialHerb(herb.Crop))
                return No("Nur Schnittlauch, Lavendel oder Minze zurückschneiden.");
            tool="harvest";key=herb.Crop;
        }
        if(obj?.Kind=="apple")tool=tool switch{"harvest"=>"pick","water"=>"roots",_=>tool};
        if(StaffClaim(tool,obj,jobs) is {} claim)return No(claim);
        TaskOrder job;
        switch(tool){
            case "mow":case "prune":case "nurse":case "uproot":
                if(jobs.Count!=0)return No("Für die Pflanzenpflege zuerst den laufenden Auftrag abschließen.");
                var care=CanTend(tool,at);
                if(!care.Ok)return care;
                job=tool=="mow"?new(tool,at):new(tool,obj!.Door,obj.Id,tool=="uproot"?F.Find(obj.Id)!.Crop:"");
                break;
            case "walk":
                var goal=obj is {Solid:true,Entrance:true}?obj.Door:at;
                if(!Map.Free(goal))return No("Dieser Platz ist blockiert.");
                job=new(tool,goal);break;
            case "hoe":
                if(jobs.Any(j=>j.Tool=="hoe"&&j.BedSite(0).Cells().Any(new Site(0,"bed",at,0,0).Has)))return No("Hier ist bereits ein Beet geplant.");
                var valid=CheckSite(new(0,"bed",at,0,0));if(!valid.Ok)return valid;
                job=new(tool,at);break;
            case "pick":case "roots":
                if(obj==null||obj.Kind!="apple"||Fruit(obj.Id) is not {} tree)return No("Wähle einen Apfelbaum.");
                if(tool=="pick"&&tree.Fruit==0)return No($"Noch keine reifen {FruitOf(obj.Cultivar).Plural}.");
                if(tool=="roots"&&(tree.Moisture==4||F.Weather=="rain"))return No("Die Wurzeln sind feucht.");
                job=new(tool,obj.Door,obj.Id);break;
            case "fill":job=new(tool,Well.Door,Well.Id);break;
            case "store":
                if(Pump==null)return No("Baue zuerst eine Regenstation.");
                job=new(tool,Pump.Door,Pump.Id);break;
            default:
                if(obj==null||!obj.Grows||obj.Owner!=0||F.Find(obj.Id) is not {} bed)return No("Wähle ein Beet oder Gewächshaus.");
                if(jobs.Any(j=>j.Id==obj.Id&&(j.Tool=="save_seed"||tool=="save_seed")))return No("Beet bereits verplant.");
                int source=0;
                switch(tool){
                    case "save_seed":
                        var ripe=CanSaveSeed(bed);
                        if(!ripe.Ok)return ripe;
                        key=bed.Crop;
                        break;
                    case "cross":
                        var pair=CanCross(bed,mate);
                        if(!pair.Ok)return pair;
                        key=bed.Crop;
                        break;
                    case "sow":
                        if(!Valley.Content.Crop(key))return No("Wähle zuerst eine Saat.");
                        if(bed.Crop!="")return No($"Hier wächst schon {bed.Definition.Name}. Wähle ein freies Beet.");
                        if(!Planting.Valid(density))return No("Ungültiger Pflanzabstand.");
                        int free=FreeSeed(key,jobs),portions=Planting.For(Valley.Content.Goods[key],density).On(bed.SquareMetres).Portions;
                        if(free<portions)return No($"Zu wenig Saatgut. Für {bed.SquareMetres:0.##} m² brauchst du {portions} Portionen, {free} frei.");
                        var seed=Source(key,portions,jobs);
                        if(!seed.Ok)return No(seed.Reason);
                        source=seed.Line;
                        break;
                    case "water":
                        if(bed.Crop=="")return No("Hier ist noch nichts gesät. Gieße nach der Aussaat.");
                        if(Game.Wet(bed)||S.Water.Need(bed)==0)return No(F.Weather=="rain"&&obj.Kind=="bed"?"Der Regen hat dieses Beet bewässert.":"Keine Bewässerung nötig.");
                        if(S.Water.Can+S.Water.Well==0)return No("Der Brunnen füllt sich über Nacht.");
                        break;
                    case "harvest":if(!bed.Ready)return No(Unripe(bed));break;
                    case "weed":if(jobs.Any(j=>j.Id==obj.Id&&j.Tool=="harvest"))return No("Ernte bereits vorgemerkt.");if(!bed.Weed)return No("Kein Unkraut.");break;
                    case "feed":
                        if(F.Items["compost"]<=jobs.Count(j=>j.Tool=="feed"))return No("Kompost fehlt. Im Handel nachkaufen.");
                        if(bed.Feed||bed.Ready)return No("Hier ist kein Kompost nötig.");
                        break;
                    default:return No("Unbekannter Auftrag.");
                }
                job=new(tool,obj.Door,obj.Id,key){
                    CutBack=cutBack,Density=tool=="sow"?density:0,
                    SeedUnits=tool=="sow"&&bed.SquareMetres!=4?Planting.For(Content.Goods[key],density).On(bed.SquareMetres).Portions:0,
                    WaterTarget=tool=="water"&&target<100?target:null,
                    DoseLitres=tool=="water"?dose:null,
                    Line=source,Mate=tool=="cross"?mate:0
                };break;
        }
        if(jobs.Any(j=>j.Id==job.Id&&j.Goal==job.Goal&&j.Tool==tool))return No("Schon vorgemerkt.");
        if(ReferenceEquals(jobs,Player.Jobs)&&Map.Find(Player.Next??Player.At,job.Goal)==null)return No("Kein Zugang zu diesem Ziel.");
        jobs.Add(job);
        return Yes((cutBack?"Rückschnitt":Label(tool))+" vorgemerkt");
    }
    public Result Area(string tool,Cell start,Cell end,string key="")=>Area(tool,start,end,key,0);
    public Result Area(string tool,Cell start,Cell end,string key,int density)=>Area(tool,start,end,key,density,100);
    public Result Area(string tool,Cell start,Cell end,string key,int density,int target)=>
        PlanArea(tool,start,end,key,density,target,null);
    public Result Irrigate(Cell start,Cell end,decimal dose)=>
        PlanArea("water",start,end,"",0,100,dose);
    Result PlanArea(string tool,Cell start,Cell end,string key,int density,int target,decimal? dose){
        if(!Irrigation.ValidDose(dose))return No("Bitte 0 bis 10 Liter mit bis zu zwei Dezimalstellen auswählen.");
        if(target is <0 or >100||tool!="water"&&target!=100)return No("Ungültiges Gießziel.");
        if(!start.Inside||!end.Inside)return No("Ziehe die Auswahl innerhalb der Region.");
        if(tool=="mow")return MowLawn(start,end);
        int left=Math.Min(start.X,end.X),right=Math.Max(start.X,end.X),top=Math.Min(start.Z,end.Z),bottom=Math.Max(start.Z,end.Z);
        var cells=new List<Cell>();
        if(tool=="hoe"){
            for(int z=top;z<=bottom;z+=2){
                int last=left+(right-left)/2*2;
                for(int x=left;x<=right;x+=2)cells.Add(new(((z-top)/2%2==0?x:last-x+left),z));
            }
        }else{
            cells=S.Sites.Where(b=>(b.Grows||b.Kind=="apple"&&tool is "water" or "harvest")&&b.Cells().Any(p=>p.X>=left&&p.X<=right&&p.Z>=top&&p.Z<=bottom))
                .OrderBy(x=>x.At.Z).ThenBy(x=>x.At.X).Select(x=>x.At).ToList();
        }
        if(cells.Count==0)return No(F.Tiles.Count>0?"In der Auswahl liegen keine Beete.":"Hier gibt es noch kein Beet. Lege zuerst über „Beete“ eines an.");
        int n=0;string detail="";
        foreach(var c in cells){
            var r=QueueTask(tool,c,key,density,target,dose);
            if(r.Ok)n++;else detail=r.Message;
        }
        if(n==0)return No(detail);
        return Yes($"{Label(tool)}   ·   {n} von {cells.Count}"+(detail!=""?"   ·   "+detail:""));
    }
    public void Cancel(bool staff=false)=>Halt(staff,true);
    // The simulation also stops work on its own, at midnight or when a path is lost.
    // Only a cancellation the player chose costs a household's trust.
    void Halt(bool staff,bool chosen){
        if(!staff)S.Earth=null;
        var a=staff?Helper:Player;
        if(StopCollection(a))return;
        if(Trip is {} f&&f.Actor==a.Id){
            StopFreight(f);Say(f.Loaded?"Restladung wird zum Abholort zurückgetragen.":"Ladung freigegeben.");return;
        }
        if(a.Jobs.FirstOrDefault()?.Tool is "deliver" or "return"){
            a.Jobs.RemoveRange(1,a.Jobs.Count-1);Revision++;
            Say("Die laufende Einlagerung wird beendet. Folgeaufträge gestoppt.");return;
        }
        var outbound=a.Jobs.FirstOrDefault();
        string letdown="";
        foreach(var job in a.Jobs.Where(j=>j.Tool=="sell")){
            ResolveTalk(a,job,false);
            var b=S.People[job.Buyer];b.Jobs.Clear();b.Road.Clear();b.Rest=0;
            // The household was already called to the counter. A request is a business matter.
            if(chosen&&job.Request==0&&S.Chronicle?.Letdown(job.Buyer)==true)letdown=$" {b.Name} merkt sich die Absage.";
            if(staff&&Shift)S.Trips--;
        }
        a.Work=0;a.Jobs.Clear();a.Road.Clear();Revision++;
        // Whoever stops on the way to the till gives up the place in the line at once.
        if(!staff&&!PlayerQueues)LeaveLine(0);
        // Keep a half-finished footstep. Snapping back would change the distance on every cancellation.
        if(outbound is {Tool:"sell"}){
            a.Jobs.Add(new("return",Home.Door,Home.Id,outbound.K,outbound.Q,outbound.Units));
            Say("Verkauf abgesagt. Die Ware wird zum Haus zurückgebracht."+letdown);
            return;
        }
        a.Dispatch=null;
        if(!staff&&S.Payload!=null){
            Player.Jobs.Add(ReturnToStore());
            Say("Weitere Arbeiten gestoppt. Deine Ernte wird noch eingelagert.");
        }else Say("Warteschlange geleert. Offene Verkäufe wurden nicht gebucht."+letdown);
    }
    public Trade? Offer(int stallId,string key,int quality,int wanted,bool staff=false)=>
        Quote(stallId,key,quality,wanted,staff,null);
    Trade? Quote(int stallId,string key,int quality,int wanted,bool staff,Offer? request)=>
        PriceTrade(stallId,key,quality,wanted,staff,request,0);
    public Trade? StandOffer(int id,string key,int quality,int count,bool staff,decimal unit)=>
        unit>0&&Euro.Valid(unit)?PriceTrade(id,key,quality,count,staff,null,unit):null;
    public Trade? PersonalOffer(int id,string key,int quality,int count,bool staff,decimal unit,int customer)=>
        customer is >=2 and <=5&&unit>0&&Euro.Valid(unit)?PriceTrade(id,key,quality,count,staff,null,unit,customer):null;
    internal static decimal Premium(decimal total)=>Euro.Round(total/10);
    internal decimal BasePrice(TaskOrder job)=>job.Agreed>0?job.Agreed:job.Cents?
        Game.Value(job.K,job.Q,job.Units):Game.LegacyValue(job.K,job.Q,job.Units);
    internal static decimal Bonus(TaskOrder job,decimal sum)=>job.Cents?Premium(sum):decimal.Truncate((sum+5)/10);
    bool CanSell(Agent seller,bool staff)=>S.Earth==null&&Trip==null&&!Selling&&seller.Jobs.Count==0&&
        seller.Next==null&&(!staff||Shift&&S.Trips<4);
    (double Metres,double Seconds)? SellerPath(Agent seller,Site stall){
        var pickup=Map.Find(seller.At,Home.Door);
        var route=Map.Find(Home.Door,stall.Door);
        if(pickup==null||route==null)return null;
        double metres=0,time=Duration("load");
        var at=seller.At;
        foreach(var p in pickup.Concat(route)){
            metres+=Map.Distance(at,p);
            time+=Map.Cost(at,p);at=p;
        }
        return (metres,time);
    }
    (double Metres,double Seconds)? CustomerPath(Agent buyer,Site stall){
        var at=buyer.Next??buyer.At;
        var other=Map.Find(at,Counter(stall));
        if(other==null)return null;
        double distance=0,wait=buyer.Next.HasValue?(1-buyer.Alpha)*Map.Cost(buyer.At,at):0;
        foreach(var p in other){wait+=Map.Cost(at,p);distance+=Map.Distance(at,p);at=p;}
        return (distance,wait);
    }
    Trade? PriceTrade(int stallId,string key,int quality,int wanted,bool staff,Offer? request,decimal unit,int recipient=0){
        if(IngredientHeld(key,quality)||!Produce(key)||quality is <0 or >2||wanted<1)return null;
        var stall=By(stallId);
        if(stall==null||stall.Kind is not ("market" or "stand"))return null;
        var seller=staff?Helper:Player;
        if(!CanSell(seller,staff))return null;
        if(unit!=0){
            // An explicit bid covers the chosen quantity. Never shrink it silently.
            var sheet=CompareStand(stallId,key,quality,wanted,staff,unit);
            return recipient==0?sheet.Preferred:sheet.Deals.GetValueOrDefault(recipient);
        }
        int n=Math.Min(wanted,Math.Min(TransportLimit(staff),AvailableStock(key,quality)));
        if(n<=0)return null;
        if(request!=null&&(request.N!=n||request.Until<F.Day||F.World.Wallet[request.Buyer]<request.Reward))return null;
        decimal price=request?.Reward??Game.Value(key,quality,n);
        if(stall.Kind=="stand")price+=Premium(price);
        var buyer=request!=null?Courier(request):Buyers.Where(x=>x.Wallet>=price).OrderBy(x=>x.Visits).ThenByDescending(x=>x.Wallet).FirstOrDefault();
        if(buyer==null||SellerPath(seller,stall) is not {} walk||CustomerPath(buyer,stall) is not {} other)return null;
        return new(stall.Id,buyer.Id,key,quality,n,price,walk.Metres,(Math.Max(walk.Seconds,other.Seconds)+Duration("sell"))*ClockRate,staff)
            {Request=request?.Id??0};
    }
    internal Cell Counter(Site stall){
        foreach(var (dx,dz) in new (int,int)[]{(1,0),(-1,0),(0,1),(0,-1)}){
            var cell=stall.Door.Offset(dx,dz);
            if(Map.Free(cell))return cell;
        }
        return stall.Door;
    }
    List<TaskOrder> DeliveryJobs(Trade t)=>[
        new("load",Home.Door,Home.Id,t.K,t.Q,t.Units,t.Buyer){Request=t.Request},
        new("sell",By(t.Stall)!.Door,t.Stall,t.K,t.Q,t.Units,t.Buyer){Request=t.Request,Cents=t.Request==0,UnitPrice=t.UnitPrice,Direct=t.UnitPrice>0,BidPoints=t.BidPoints}
    ];
    public Result Ship(Trade offer){
        var t=offer.SelectedBuyer!=0?PersonalOffer(offer.Stall,offer.K,offer.Q,offer.Units,offer.Staff,offer.UnitPrice,offer.SelectedBuyer):offer.UnitPrice!=0?StandOffer(offer.Stall,offer.K,offer.Q,offer.Units,offer.Staff,offer.UnitPrice):offer.Request==0?Offer(offer.Stall,offer.K,offer.Q,offer.Units,offer.Staff):RequestQuote(offer.Staff);
        if(t!=offer)
            return No("Angebot geändert. Bitte neu auswählen.");
        var seller=t.Staff?Helper:Player;
        var dispatch=Allocate(t.K,t.Q,t.Units);
        if(dispatch.Count!=t.Units)return No("Diese Menge ist nicht mehr frei.");
        seller.Dispatch=dispatch;
        var shop=By(t.Stall)!;
        var buyer=S.People[t.Buyer];
        ArrangeHandover(buyer,new("meet",Counter(shop),shop.Id){Request=t.Request,UnitPrice=t.UnitPrice,BidPoints=t.BidPoints});
        seller.Jobs.AddRange(DeliveryJobs(t));
        if(t.Staff)S.Trips++;
        Revision++;return Yes($"{buyer.Name} erwartet {t.Units} × {Valley.Content.Goods[t.K].Name} für {Euro.Show(t.Price)}.");
    }
    Result Close(Agent seller,TaskOrder job){
        var buyer=S.People[job.Buyer];
        var meeting=buyer.Jobs.FirstOrDefault();
        if(job.Request!=0){
            decimal agreed=F.World.Open?.Reward??0;
            var receipt=Game.Accept(job.Request);
            buyer.Jobs.Clear();buyer.Road.Clear();buyer.Rest=3;
            if(receipt.Ok){SaleReceipt(seller,job,agreed);NoteServed(job.Buyer,job.Units,job.Q);Consume(seller.Dispatch!);seller.Dispatch=null;buyer.Visits++;buyer.Shopping=new(job.K,job.Units);}
            return receipt;
        }
        buyer.Jobs.Clear();buyer.Road.Clear();buyer.Rest=3;
        var shop=By(job.Id);
        if(shop==null||shop.Kind is not ("market" or "stand")||seller.At!=shop.Door||
            meeting is not {Tool:"meet"}||meeting.Id!=shop.Id||buyer.At!=meeting.Goal||buyer.Next!=null||
            job.Units<1||job.Units>TransportLimit(seller==Helper)||seller.Dispatch?.Count!=job.Units)
            return No("Die Übergabe wurde abgebrochen.");
        decimal sum=BasePrice(job);
        decimal bonus=shop.Kind=="stand"?Bonus(job,sum):0;
        if(job.UnitPrice!=0){
            decimal total=job.UnitPrice*job.Units;
            if(!AgreedAtStand(job,shop,sum))return No("Stückpreis ungültig.");
            sum=Math.Min(sum,total);bonus=total-sum;
        }
        if(buyer.Wallet<sum+bonus||!Game.CanCreditSale(sum+bonus,job.Units))return No("Die Übergabe wurde abgebrochen.");
        var r=Game.BookSale(job.K,job.Q,job.Units,sum);
        if(!r.Ok)return r;
        if(bonus>0){
            Game.BookMoney("Direktverkauf", bonus, job.K);
            F.Stats["revenue"]+=bonus;
        }
        Spend(buyer,sum+bonus);buyer.Visits++;buyer.Shopping=new(job.K,job.Units);
        SaleReceipt(seller,job,sum+bonus);
        Consume(seller.Dispatch);
        seller.Dispatch=null;
        return Yes($"{buyer.Name}   ·   {job.Units} × {Valley.Content.Goods[job.K].Name}   ·   {Euro.Show(sum+bonus,true)}");
    }
    void UseLots(string key,int grade,int units){
        var items=Allocate(key,grade,units);
        if(items.Count!=units)throw new InvalidOperationException("Fehlende Warencharge.");
        Consume(items);
    }
    Result Complete(Agent actor,TaskOrder j){
        if(AssemblyJob(j.Tool))return CompleteAssembly(actor,j);
        if(j.Tool=="switch_site")return TurnSwitch(actor,j);
        if(GardenWork(j.Tool))return FinishGardenWork(j);
        if(ShelfJob(j.Tool))return AtShelf(j);
        if(SupplyJob(j.Tool))return Handover(actor,j);
        if(WaterWork(j.Tool))return CompleteWater(j);
        if(j.Tool is "blend" or "sift")return WorkBin(j);
        if(Shipping(j.Tool))return FreightStep(actor,j);
        if(j.Tool is "meal" or "drink" or "snack")return CompleteBreak(j);
        if(j.Tool=="sit")return FinishPause(j);
        if(j.Tool=="earth")return FinishEarth(j);
        if(j.Tool.StartsWith("fish_",StringComparison.Ordinal))return FinishFishing(j);
        if(j.Tool is "cook" or "jar")return DoKitchen(j);
        if(j.Tool.StartsWith("hen_",StringComparison.Ordinal))return DoPoultry(actor,j);
        if(j.Tool=="plant")return Plant(j.Goal,j.K);
        if(j.Tool=="roots")return GiveWater(j.Id);
        if(j.Tool=="pick")return Pick(j.Id);
        if(j.Tool=="deliver"){
            if(S.Payload==null||j!=ReturnToStore())return No("Lieferung stimmt nicht mit dem Korb überein.");
            S.Payload=null;
            return Yes($"{j.Units} Stück am Haus eingelagert.");
        }
        if(j.Tool=="return"){
            actor.Dispatch=null;
            return Yes($"{j.Units} Stück zurück am Haus.");
        }
        if(j.Tool=="load")return Yes($"{j.Units} × {Valley.Content.Goods[j.K].Name} abgeholt.");
        if(j.Tool=="sell")return Close(actor,j);
        if(j.Tool=="walk")return Yes("");
        if(j.Tool=="hoe"){
            var site=j.BedSite(F.Next);
            var ok=CheckSite(site);if(!ok.Ok)return ok;
            S.Sites.Add(site);F.Next++;F.Tiles.Add(new(){Id=site.Id,SquareMetres=site.Area,Pos=new(j.Goal.X,j.Goal.Z),Soil=new(){Moisture=S.Water.OpenGround}});
            // The bed is no longer open meadow: the grid of the ground reads it anew.
            climate=null;
            F.Stats["dug"]++;
            if(site.Form!=null)return Yes($"{site.Area:0.##} m² {(j.Raised?"Hochbeet":"Beet")} vorbereitet");
            return Yes(j.Raised?"4 m² Hochbeet vorbereitet":"4 m² vorbereitet");
        }
        if(j.Tool=="fill"){
            decimal amount=S.Water.Fill();return amount==0?No("Kanne voll oder Brunnen leer."):Yes($"+{Measures.Show(amount,Unit.Litre)} in der Kanne");
        }
        if(j.Tool=="store"){
            decimal amount=S.Water.Store();return amount==0?No("Kanne leer oder Tonne voll."):Yes($"+{Measures.Show(amount,Unit.Litre)} in der Regenstation");
        }
        if(F.Find(j.Id) is not {} b)return No("Beet fehlt.");
        if(j.Tool=="save_seed")return TakeSeed(b);
        if(j.Tool=="cross")return Pollinate(b,j.Mate);
        if(j.Tool=="water"){
            decimal demand=WaterRequired(j);
            // Round moisture once for the complete dose, not once per can.
            decimal goal=j.PourLeft>0?j.PourGoal:Irrigation.After(b,demand);
            decimal litres=j.PourLeft>0?S.Water.ContinuePour(b,j.PourLeft,Diary.Trials):S.Water.Give(b,j.WaterTarget,j.DoseLitres,Diary.Trials);
            if(actor==Player&&litres>0&&litres<demand&&S.Water.Well>0&&b.Soil.Moisture<100)
                actor.Jobs.Insert(1,j with{PourLeft=demand-litres,PourGoal=goal,DoseLitres=null});
            else if(j.PourLeft>0&&litres==demand&&goal>b.Soil.ExactMoisture)b.Soil.SetMoisture(goal);
            if(litres>0)PlantState(b).Record(new(F.Day,"water",litres){Minute=Math.Min(1439,(int)F.Minutes)});
            return litres>0?Yes($"{Measures.Show(litres,Unit.Litre)} gegossen"+(Game.Wet(b)?"":$" · noch {Measures.Show(Irrigation.Missing(b),Unit.Litre)} bis zum Bedarf")):No("Kein Wasser verfügbar oder Boden feucht.");
        }
        if(j.Tool=="weed"&&!b.Weed)return No("Kein Unkraut mehr vorhanden.");
        if(j.Tool=="harvest"&&!b.Ready)return No("Ernte nicht mehr verfügbar.");
        if(j.Tool=="sow"&&!SeedAtHand(j))return No("Dieser Saatposten ist nicht mehr vorrätig.");
        var crop=b.Crop;
        int exposure=b.Exposure;bool fed=b.Feed;
        int harvested=j.Tool=="harvest"?Picking(b):0;
        int previousPicks=b.PickedCrop;
        int parched=j.Tool=="harvest"?DryLoss(b):0;
        // Fäulnis zählt nur, soweit sie über den Trockenstress derselben Ernte hinausgeht.
        int rotted=j.Tool=="harvest"?WetLoss(b):0;
        int frozen=j.Tool=="harvest"?FrostLoss(b):0;
        int quality=j.Tool=="harvest"&&crop!=""?Game.Grade(b):0;
        var claim=j.Tool=="harvest"?ClaimFor(b):null;
        // The stand keeps its line while it regrows. The cleared bed forgets it.
        var strain=j.Tool=="harvest"?Bred(b):null;
        bool pollinated=j.Tool=="harvest"&&PollenOf(b)!=null;
        var action=j.Tool switch{"harvest"=>"basket","sow"=>"seed","weed"=>"hand","feed"=>"compost",_=>""};
        if(j.CutBack){
            if(j.Tool!="harvest"||b.Crop!=j.K)return No("Die Kultur hat sich geändert.");
            action="cutback";
        }
        var result=Game.Apply(new(action,b.Pos,b.Id,j.K){Density=j.Density,Carry=harvested});
        if(!result.Ok)return result;
        if(j.Tool=="sow")StartCrop(b,j.Line);
        if(b.Crop!=""&&j.Tool is "sow" or "weed" or "feed")PlantState(b).Record(new(F.Day,j.Tool));
        if(j.Tool=="sow"&&By(j.Id)!.Kind=="glass")b.Age=1;
        if(j.Tool=="sow")Quicken(b,false);
        if(j.Tool=="harvest"){
            int days=ShelfLife(crop);
            S.Lots.Add(new(F.Next++,crop,quality,harvested,F.Day,F.Day+days-1){Source=j.Id,Line=strain?.Id??0});
            if(strain!=null)strain.Picked+=harvested;
            RecordHarvest(crop,quality,harvested,previousPicks==0);
            if(b.RemainingCrop>0)return result;
            if(parched>0&&S.Dry is {} dry)dry.Lost=Math.Min(DryLedger.Counter,dry.Lost+parched);
            if(rotted>0&&S.Wet is {} wet)wet.Lost=Math.Min(DryLedger.Counter,wet.Lost+rotted);
            if(frozen>0&&S.Frost is {} frost)frost.Lost=Math.Min(DryLedger.Counter,frost.Lost+frozen);
            Quicken(b,true);
            Stubble(b);
            TrialPicking(S.Lots[^1] with{N=previousPicks+harvested},exposure,fed);
            string refund=claim!=null?SettleClaim(claim):"";
            if(refund!="")result=Yes(result.Message+"  ·  "+refund);
            if(j.CutBack)return Yes(result.Message+$" · treibt in {b.Definition.Regrow} Wachstumsnächten nach");
            if(pollinated)return Yes(result.Message+"  ·  Kreuzung mit der Frischernte verworfen");
        }
        return result;
    }
    // Game minutes per simulated second at 1x speed. One minute per second gives an awake day from
    // 07:00 to midnight about 17 real minutes (BP-004, longer days). Walking and work keep their
    // real-time pace, so more fits into one day. Sleep and rest are accelerated in the client.
    public const double ClockRate=1;
    const double AwakeStep=.05;
    // An action can complete just after a tick boundary. Allow for one
    // pickup plus a wait for the customer and one handover at each door.
    internal static double Turnaround(int stops)=>(1+2*stops)*AwakeStep*ClockRate;
    public void Advance(double seconds){
        if(!double.IsFinite(seconds)||seconds<0||seconds>3600)throw new ArgumentOutOfRangeException(nameof(seconds));
        if(FarmClosed)return;
        ReviewChanges();
        while(seconds>1e-8){
            bool asleep=Sleeping;
            double remaining=Resting?Remaining:double.PositiveInfinity;
            double dt=Math.Min(Math.Min(asleep?.25:AwakeStep,seconds),Math.Min(1440-F.Minutes,remaining)/ClockRate);
            seconds-=dt;
            foreach(var person in S.People){
                if(person==Helper&&!HelperPresent||person==Player&&asleep)continue;
                Step(person,dt);
            }
            StepCrew(dt);
            double clock=F.Minutes;
            F.Minutes+=dt*ClockRate;F.Played+=dt;
            VillageShoppingBetween(clock,F.Minutes);
            RulesBetween(clock,F.Minutes);
            HallTick(dt);
            S.Body=S.Body.After(dt*ClockRate,asleep);
            if(F.Minutes>=1440-1e-8){
                var result=CloseDate(true);
                Say(result.Message,true);
            }
            if(Resting&&Remaining<=1e-8){
                F.Minutes=Player.Jobs[0].Units;
                Say(Wake().Message,true);
                return;
            }
        }
    }
    static readonly Lazy<Dictionary<string,ContentCard>> ToolsByWork=new(IndexTools);
    static Dictionary<string,ContentCard> IndexTools()=>Library.Cards.Values
        .Where(c=>c.Implement!=null).ToDictionary(c=>c.Implement!.Action);
    public ContentCard? WorkTool(TaskOrder job)=>S.Retail!=null&&ToolsByWork.Value.TryGetValue(job.Tool,out var tool)&&
        InStore(tool.Id)>0?tool:null;
    internal double PersonalRate(TaskOrder job,Condition body)=>WorkSpeed(job,body)*(1+(WorkTool(job)?.Implement?.Percent??0)*.01);
    public double Rate(Agent actor,TaskOrder job)=>actor==Player?PersonalRate(job,S.Body):1;
    internal static double WorkSpeed(TaskOrder job,Condition body)=>job.Tool is
        "hoe" or "sow" or "weed" or "feed" or "water" or "save_seed" or "cross" or "harvest" or "pick" or "fish_catch" or "fish_clean"?body.WorkRate:1;
    public decimal WaterRequired(TaskOrder job)=>job.Tool switch{
        "water" when F.Find(job.Id) is {} bed=>job.PourLeft>0?job.PourLeft:S.Water.Required(bed,job.WaterTarget,job.DoseLitres),
        "roots" when Fruit(job.Id) is {} tree=>Math.Max(0,4-tree.Moisture),
        _=>0
    };
    void Step(Agent a,double dt){
        if(a.Next is Cell next){
            double t=Map.Cost(a.At,next),used=Math.Min(dt,(1-a.Alpha)*t);
            a.Alpha+=used/t;double distance=used/t*Map.Distance(a.At,next);
            a.Metres+=distance;if(a==Player)S.Distance+=distance;
            if(a.Alpha<1-1e-8)return;
            a.At=next;a.Next=null;a.Alpha=0;
            Traffic(a,next);
            if(a.Jobs.FirstOrDefault() is {Tool:"sell"} selling&&selling.Goal==a.At)Revision++;
            dt-=used;
        }
        if(a.Jobs.Count==0){
            if(a.Id<2)return;
            // Rest uses its share of the frame, only the remainder goes to the next visit (BP-024.06).
            if(a.Rest>dt){a.Rest-=dt;return;}
            dt-=a.Rest;a.Rest=0;
            PlanVisit(a);
            if(a.Jobs.Count==0)return;
        }
        var j=a.Jobs[0];
        // Check before starting the walk. Previous harvests, spoilage or a sale
        // may have changed the effective space since this order was placed.
        if(a==Player&&(j.Tool is "harvest" or "pick")&&a.Work==0&&a.Road.Count==0){
            int units=ReadyLoad(j).units;
            if(units>Capacity-Stock||units>LoadLimit){
                a.Jobs.RemoveAt(0);Revision++;
                SecureLoad();
                Say(units>LoadLimit?"Die Ernte passt nicht in den Korb.":
                    $"Ernte bleibt stehen   ·   {units} Plätze nötig, {Capacity-Stock} frei.",true);
                return;
            }
        }
        if(S.Water.Well>0&&S.Water.Can<Math.Min(S.Water.LitresPerCan,WaterRequired(j))){
            a.Jobs.Insert(0,new("fill",Well.Door,Well.Id));a.Road.Clear();a.Work=0;return;
        }
        // At a busy till the walk ends at the free place of the line.
        bool lining=a==Player&&TillWalk(j);
        Cell goal=lining?TillGoal(j):j.Goal;
        if(lining&&a.Road.Count>0&&a.Road.Last()!=goal)a.Road.Clear();
        if(a.At!=goal){
            if(a.Road.Count==0){
                var route=Map.Find(a.At,goal);
                if(route==null){
                    if(a.Id<2)Halt(a==Helper,false);else a.Jobs.Clear();
                    Say("Kein Zugang. Auftrag ohne Abbuchung beendet.");return;
                }
                a.Road=new(route);
            }
            a.Next=a.Road.Dequeue();
            if(dt>1e-8)Step(a,dt);
            return;
        }
        if(goal!=j.Goal)return;
        if(j.Tool is "meet" or "rest")return;
        if(j.Tool=="visit"){
            a.Rest=.5;a.Jobs.Clear();
            if(a.At==Residence(a.Id).Door)a.Shopping=null;
            return;
        }
        if(j.Tool is "sell" or "handout"&&S.People[j.Buyer] is var b&&(b.Next!=null||b.Jobs.Count==0||b.At!=b.Jobs[0].Goal))return;
        a.Work+=dt*Rate(a,j);
        if(a.Work+1e-8<Length(j))return;
        int previous=S.Lots.Count;
        var result=CostedStep(a,j);a.Jobs.RemoveAt(0);a.Work=0;a.Road.Clear();Revision++;
        if(result.Ok)ReviewHonours();
        if(result.Ok)a.Stain(j,F.Find(j.Id)?.Soil.Moisture??S.Water.OpenGround);
        if(j.Tool=="sell")ResolveTalk(a,j,result.Ok);
        if(result.Ok&&a==Player)RecordStep(j.Tool=="handout"?"sell":j.Tool);
        if(!result.Ok&&(WaterWork(j.Tool)||ShelfJob(j.Tool)))a.Jobs.Clear();
        if(j.Tool=="sell"&&!result.Ok&&a.Dispatch!=null)
            a.Jobs.Insert(0,new("return",Home.Door,Home.Id,j.K,j.Q,j.Units));
        if(j.Tool is "harvest" or "jar" or "pick" or "hen_collect" or "fish_catch")AfterHarvest(j,previous,result.Ok);
        if(result.Message!="")Say(result.Message,AssemblyJob(j.Tool)||SupplyJob(j.Tool)||WaterWork(j.Tool)||Shipping(j.Tool)||j.Tool is "sift" or "blend" or "sell" or "harvest" or "save_seed" or "cross" or "pick" or "plant" or "cook" or "jar"||j.Tool.StartsWith("fish_",StringComparison.Ordinal)||j.Tool.StartsWith("hen_",StringComparison.Ordinal));
    }
    public Result Finish(){
        if(FarmClosed)return No("Der Hof ist aufgegeben. Lade einen Spielstand oder beginne einen neuen Hof.");
        if(Busy||Player.Next!=null||Helper.Next!=null)return No("Erst Arbeiten abschließen oder abbrechen.");
        return CloseDate(false);
    }
    Result CloseDate(bool midnight){
        StaffNight();
        int season=F.Season;
        // Whatever the day has earned is entered under its own date before the books turn.
        ReviewHonours();
        var annals=Annals;
        var wasteAtHome=GatherWaste();
        CoolAtDusk();
        DealsAtDusk();
        if(midnight){FreightMidnight();PrepareMidnight();}
        decimal irrigation=0;
        if(Pump is {} pump)
            irrigation=WaterAtDusk(pump);
        PoolNight();
        FruitNight();
        UpdateGarden();
        string cover=CoverNight();
        VegetationNight();
        LandscapeNight();
        SettleSnow();
        string bank=CloseCredit();
        var report=Game.Finish(false,ActiveBatches());
        if(midnight)F.Minutes=0;
        FlockNight(report);
        F.Orders.Clear();
        int waste=FinishKitchen(report);
        foreach(var lot in S.Lots.Where(x=>x.Until<F.Day).ToArray()){
            int n=Math.Min(F.Bag[lot.K][lot.Q],lot.N);
            F.Bag[lot.K][lot.Q]-=n;F.House[lot.K][lot.Q]-=lot.N-n;waste+=lot.N;
            Receipt("Verlust",lot.Store,0,0,0,[(lot,lot.N)]);
            S.Lots.Remove(lot);
        }
        S.Spoiled+=waste;
        CloseBooks(report);
        Ripen(wasteAtHome,season);
        NewMorning();
        FundHouseholds(report);
        CloseHall();
        RestockRetail();
        S.Trips=0;
        if(!HelperPresent)Helper.At=Home.Door;
        int skipped=midnight?RecheckJobs():0;
        NewDayInMind();
        ChronicleNight(annals,report);
        NoteForecast();
        Revision++;
        string extra=(waste>0?$"   ·   {waste} verdorben":"")+(irrigation>0?$"   ·   {Measures.Show(irrigation,Unit.Litre)} automatisch":"");
        if(F.World.Open is {} o&&o.Until==F.Day+2)extra+=$"   ·   Neue Anfrage im Hofbuch ({Euro.Show(o.Reward,true)})";
        if(DueRoutes>0)extra+=$"   ·   Lieferpläne fällig: {DueRoutes}";
        if(cover!="")extra+="   ·   "+cover;
        if(bank!="")extra+="   ·   "+bank;
        else if(CreditWarning() is {} alert)extra+="   ·   "+alert;
        if(skipped>0)extra+=$"   ·   {skipped} Aufträge überholt";
        if(F.Weather=="rain")extra+="   ·   Regen bewässert das Freiland";
        return Yes($"Tag {report.Day}   ·   {report.Log.Grown} gewachsen   ·   {Euro.Show(report.Profit,true)}"+extra);
    }
}
