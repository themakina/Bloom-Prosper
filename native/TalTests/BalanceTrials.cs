using Bloom;
using Tal;
using System.Text.Json;

// Pacing probe for the balance pass (GAME_BALANCE.md). A plain player without staff:
// digs beds as long as money and time allow, sows the best affordable crop of the
// season, waters, weeds, feeds and sells everything at the market every day.
// No free money, no test deliveries. The run reports the pacing values that the
// balance pass compares with other farming games: first sale, cash after the first
// week and season, the day the first upgrade is affordable, and the deepest dip.
internal static class BalanceTrials
{
    public sealed record Pace(uint Seed,int FirstSale,decimal Week1,decimal Week2,decimal Season1,decimal Season2,
        int Upgrade,int Beds,int Harvests,int Sold,int Lost,int Stalled,decimal Minimum,decimal End,int WorkMinutes,int LatestEnd,int WeatherLost,int Parcels=0,decimal LandSpent=0,int AllLand=0,int Units=0,long Neighbours=0,int Revised=0);

    // World decisions in the mode "Täglich automatisch" (Bloom Economy, World, Dynamics). world 1: the core decides
    // every morning, as without a model. world 2: a stand-in for a local model that picks against the player wherever
    // it may: the neighbour grows the crop on most of the player's beds, the village asks for nothing in particular.
    // A model can only choose among the alternatives the core offers; world 2 plays the most hostile of them.
    sealed class Spite(Valley v):ILocalInference
    {
        public Task<string> Complete(ModelQuery q,CancellationToken token){
            string pick=q.Action==NeighbourSeason.Key?q.Ids.OrderByDescending(id=>v.F.Tiles.Count(t=>t.Crop==id)).First():
                q.Ids.Contains(DemandFocus.None)?DemandFocus.None:q.Ids[0];
            return Task.FromResult(JsonSerializer.Serialize(new{choice=pick,tone="direct"}));
        }
    }
    static readonly string[] WorldModules=["economy","world","dynamics"];

    // expand: the player also buys the cheapest adjacent parcel whenever 40 € stay in the till afterwards.
    // careless: the player waters only every second day and never weeds or feeds the beds.
    public static Pace Play(uint seed,int days=56,int maxBeds=8,Action<Valley>? setup=null,bool expand=false,bool careless=false,int world=0){
        var v=Valley.Create(seed);
        setup?.Invoke(v);
        if(world>0)foreach(var module in WorldModules)Require(v.ConfigureMind(module,new(Assistance.Autonomous)).Ok,"KI-Einstellung "+module);
        var service=world==2?new MindService(new Spite(v)):null;
        var device=new ModelEndpoint(true);var load=new MachineLoad(.11,4096,512,.1);
        int revised=0;
        var beds=new List<Cell>();var ids=new List<int>();
        int work=0;
        void Require(bool ok,string what){if(!ok)throw new InvalidOperationException($"Balance · Start {seed} · Tag {v.F.Day} · {what}");}
        bool Try(Result r){
            if(!r.Ok)return false;
            work++;int guard=0;
            while(v.Busy){Require(++guard<2400,"Weg");v.Advance(.25);}
            return true;
        }
        bool Dig(){
            for(int i=0;i<400;i++){
                var c=new Cell(i%20-10,i/20-10);
                if(beds.Contains(c)||!v.CheckSite(new Site(0,"bed",c,0,0)).Ok)continue;
                var known=v.F.Tiles.Select(t=>t.Id).ToHashSet();
                if(Try(v.Order("hoe",c))&&v.F.Tiles.FirstOrDefault(t=>!known.Contains(t.Id)) is {} made){beds.Add(c);ids.Add(made.Id);return true;}
            }
            return false;
        }
        double PerDay(string k){
            var g=Valley.Content.Goods[k];
            int span=g.Days+Math.Max(0,g.Cycles-1)*g.Regrow;
            return (double)(g.Base*g.Yield*g.Cycles-g.Seed)/Math.Max(1,span);
        }
        Dig();Dig();
        int firstSale=0,upgrade=0,harvests=0,sold=0,stalled=0;
        decimal w1=0,w2=0,s1=0,s2=0,minimum=v.F.Money,landSpent=0;
        int parcels=0,allLand=0;
        var used=new List<int>();
        // Units lost to drought, wet spells and late frost. The ledgers count per episode, so a drop starts a new one.
        int weather=0,lastLoss=0;
        int LossNow()=>(v.S.Dry?.Lost??0)+(v.S.Wet?.Lost??0)+(v.S.Frost?.Lost??0);
        for(int day=1;day<=days;day++){
            if(v.F.Day!=day)break;
            // Upgrade threshold: the cheapest permanent upgrade in the catalog.
            decimal cheapest=Valley.Content.Upgrades.Values.Min(u=>u.Levels.Length>0?u.Levels[0]:decimal.MaxValue);
            if(upgrade==0&&v.F.Money>=cheapest)upgrade=day;
            if(beds.Count<maxBeds&&v.F.Money>=25+12*beds.Count)Dig();
            int season=v.F.Season;
            var ranked=v.F.Tiles.Count==0?[]:Valley.Content.Goods.Keys.Where(k=>Valley.Content.Crop(k)&&Valley.Content.Goods[k].Season.Contains(season))
                .OrderByDescending(PerDay).ToList();
            for(int i=0;i<beds.Count;i++){
                var pos=beds[i];
                var bed=v.F.Tiles.FirstOrDefault(t=>t.Id==ids[i]);
                if(bed==null)continue;
                if(bed.Ready&&Try(v.Order("harvest",pos)))harvests++;
                if(bed.Crop==""&&ranked.Count>0){
                    bool sown=false;
                    // Spread beds over the three best crops like a player who avoids flooding one market.
                    foreach(var k in ranked.Skip(i%Math.Min(3,ranked.Count)).Concat(ranked)){
                        if(v.F.Seeds[k]==0&&v.F.Money>=v.Game.Cost(k))Try(v.Buy(k));
                        if(v.F.Seeds[k]>0&&Try(v.Order("sow",pos,k))){sown=true;break;}
                    }
                    if(!sown)stalled++;
                }
                if(bed.Crop!=""&&careless){
                    if(day%2==0&&!v.Game.Wet(bed))Try(v.Order("water",pos));
                }else if(bed.Crop!=""){
                    if(bed.Weed)Try(v.Order("weed",pos));
                    if(!bed.Feed&&Math.Min(bed.Soil.N,Math.Min(bed.Soil.P,bed.Soil.K))<14){
                        if(v.F.Items["compost"]==0&&v.F.Money>=v.Game.Cost("compost")+10)Try(v.Buy("compost"));
                        if(v.F.Items["compost"]>0)Try(v.Order("feed",pos));
                    }
                    if(!v.Game.Wet(bed))Try(v.Order("water",pos));
                }
            }
            foreach(var lot in v.S.Lots.ToArray()){
                var offer=v.Offer(v.Market.Id,lot.K,lot.Q,lot.N);
                if(offer!=null&&Try(v.Ship(offer)))sold+=lot.N;
            }
            if(firstSale==0&&v.F.Log.Gain>0)firstSale=day;
            if(expand&&v.F.Day==day&&v.S.Land.Where(p=>p.Owner==-1&&v.Adjacent(p)).OrderBy(v.LandPrice).FirstOrDefault() is {} plot&&
                v.F.Money>=v.LandPrice(plot)+40){
                decimal before=v.F.Money;
                Require(v.BuyLand(plot.Key).Ok,"Landkauf");
                landSpent+=before-v.F.Money;parcels++;
                if(!v.S.Land.Any(p=>p.Owner==-1))allLand=day;
            }
            if(v.F.Day!=day)continue;
            // Clock time the plain player is done with the day (7:00 = 420 minutes).
            used.Add((int)Math.Round(v.F.Minutes));
            Require(v.Finish().Ok,"Tagesabschluss");
            // The core has booked its morning decisions. A model may revise each of them once.
            while(service!=null&&v.Brain.NextDaily() is {} ticket){
                string native=ticket.Selected;
                var answer=v.Brain.AskLocal(ticket,device,load,service:service).GetAwaiter().GetResult();
                Require(answer.FromModel&&v.Brain.Revise(ticket,answer).Ok,"Rückfrage "+ticket.Spec.Id);
                if(ticket.Selected!=native)revised++;
            }
            int loss=LossNow();weather+=loss>=lastLoss?loss-lastLoss:loss;lastLoss=loss;
            minimum=Math.Min(minimum,v.F.Money);
            if(day==7)w1=v.F.Money;
            if(day==14)w2=v.F.Money;
            if(day==14)s1=v.F.Money;
            if(day==28)s2=v.F.Money;
        }
        var order=used.OrderBy(x=>x).ToArray();
        return new(seed,firstSale,w1,w2,s1,s2,upgrade,beds.Count,harvests,sold,v.S.Flow?.Lost??0,stalled,minimum,v.F.Money,
            order.Length==0?0:order[order.Length/2]-420,order.Length==0?0:order[^1],weather,parcels,landSpent,allLand,
            v.Diary.Picks.Values.Sum(x=>x.Units),v.Neighbours.Sum(f=>f.Units),revised);
    }

    // Variants change only the starting state of the probe, never the game rules.
    static readonly (string Name,Action<Valley>? Setup,bool Expand,bool Careless,int World)[] Variants=[
        ("Stand",null,false,false,0),
        ("Saatpaket",v=>{v.F.Seeds["radish"]=6;v.F.Seeds["lettuce"]=2;},false,false,0),
        ("Startgeld 45",v=>v.F.Money=45,false,false,0),
        ("Landkauf",null,true,false,0),
        ("Nachlässig",null,false,true,0),
        ("Talgeschehen",null,false,false,1),
        ("Talgeschehen mit Gegenmodell",null,false,false,2),
    ];
    public static void Run(int worlds,int days){
        foreach(var (name,setup,expand,careless,world) in Variants)Run(worlds,days,name,setup,expand,careless,world);
    }
    static void Run(int worlds,int days,string variant,Action<Valley>? setup,bool expand,bool careless,int world){
        var all=new List<Pace>();
        for(int s=0;s<worlds;s++){
            uint seed=unchecked(263u+2654435761u*(uint)s);
            var p=Play(seed,days,8,setup,expand,careless,world);all.Add(p);
        }
        static string Clock(int m)=>$"{m/60}:{m%60:00}";
        static decimal Median(IEnumerable<decimal> xs){var a=xs.OrderBy(x=>x).ToArray();return a.Length==0?0:a[a.Length/2];}
        Console.WriteLine($"BALANCE {variant} · {worlds} Welten · {days} Tage · erster Verkauf Tag {Median(all.Select(p=>(decimal)p.FirstSale))} · Woche 1 {Median(all.Select(p=>p.Week1))} € · Tag 28 {Median(all.Select(p=>p.Season2))} € · Ende {Median(all.Select(p=>p.End))} € · erster Ausbau bezahlbar Tag {Median(all.Select(p=>(decimal)p.Upgrade))} · tiefster Stand {Median(all.Select(p=>p.Minimum))} € · Ernten {Median(all.Select(p=>(decimal)p.Harvests))} mit {Median(all.Select(p=>(decimal)p.Units))} Stück · Tag 14 {Median(all.Select(p=>p.Week2))} € · Arbeitszeit je Tag {Median(all.Select(p=>(decimal)p.WorkMinutes))} min · spätester Feierabend {Clock((int)Median(all.Select(p=>(decimal)p.LatestEnd)))} Uhr · Wetterverlust {Median(all.Select(p=>(decimal)p.WeatherLost))} Stück (höchstens {all.Max(p=>p.WeatherLost)}) · Beete {Median(all.Select(p=>(decimal)p.Beds))} · Leerlauf {Median(all.Select(p=>(decimal)p.Stalled))}"+
            (world>0?$" · Nachbarlieferungen {Median(all.Select(p=>(decimal)p.Neighbours))} Stück · Modell änderte {Median(all.Select(p=>(decimal)p.Revised))} Entscheidungen":"")+
            (expand?$" · Parzellen {Median(all.Select(p=>(decimal)p.Parcels))} für {Median(all.Select(p=>p.LandSpent))} € · alle gekauft Tag {Median(all.Select(p=>(decimal)(p.AllLand==0?days+1:p.AllLand)))}":""));
    }
}
