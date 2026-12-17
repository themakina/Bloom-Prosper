using Bloom;
using static Bloom.Result;
namespace Tal;

// Installed on the home site, with the site's ownership and access point.
// Waste is already written off as food. The bin never holds tradeable goods.
public sealed record CompostSpec(decimal Price,int Portions,int Capacity,int Water,int Maturity);
public sealed record GreenWaste(int Origin,string K,int Day,int N);
public sealed class CompostBin
{
    public int Id,Day,Recovered,Made,Start;
    public List<int> Nights=[];
    public int Progress=>Math.Min(Valley.Composting.Maturity,Nights.Sum());
    public List<GreenWaste> Queue=[],Batch=[];
    public int Waiting=>Queue.Sum(g=>g.N);
    public bool Running=>Batch.Count!=0;
    public bool Ready=>Running&&Progress>=Valley.Composting.Maturity;
}

public sealed partial class Valley
{
    public static CompostSpec Composting=>Library.Cards["mittel.kompost"].Recycling!;
    public CompostBin? Bin=>S.Flow?.Bin;
    public static bool Vegetable(string key)=>TreeFruitKey(key)||Content.Crop(key);
    public Result InstallBin(){
        if(Bin!=null)return No("Am Haus steht bereits ein Komposter.");
        if(Busy)return No("Erst die laufende Arbeit abschließen.");
        if(F.Money<Composting.Price||!Euro.Valid(F.Log.Cost+Composting.Price))
            return No($"Ein Komposter kostet {Euro.Show(Composting.Price)}.");
        Pay(ConstructionAccount,Composting.Price,"bin");
        Ledger.Bin=new(){Id=F.Next++,Day=F.Day};Revision++;
        return Yes("Komposter am Haus aufgestellt   ·   −"+Euro.Show(Composting.Price));
    }
    public Result RemoveBin(){
        if(Bin==null||Busy)return No("Rückbau nur im Leerlauf.");
        if(Bin.Running)return No("Vor dem Rückbau die Mischung ausreifen lassen und sieben.");
        Ledger.Bin=null;Revision++;
        return Yes("Komposter entfernt und übrige Reste entsorgt. Kein Verkaufserlös.");
    }
    // Capture the eligible fraction before expiring reservations are cleared.
    // Carried harvests and cold storage are not physically at the house.
    List<GreenWaste>? GatherWaste(){
        if(Bin is not {} bin)return null;
        int space=Composting.Capacity-bin.Waiting;
        List<GreenWaste> incoming=[];
        foreach(var l in S.Lots.Where(x=>x.Store==0&&x.Until<=F.Day&&Vegetable(x.K)).OrderBy(x=>x.Id)){
            if(space==0)break;
            int n=Math.Min(space,Uncommitted(l));
            if(n>0){incoming.Add(new(l.Origin,l.K,F.Day,n));space-=n;}
        }
        return incoming;
    }
    void Ripen(List<GreenWaste>? incoming,int season){
        if(Bin is not {} bin||incoming==null)return;
        bin.Queue.AddRange(incoming);
        bin.Recovered+=incoming.Sum(g=>g.N);
        if(!bin.Running||bin.Ready)return;
        bin.Nights.Add(CompostRate(season));
        if(bin.Ready)Say("Der Kompost ist reif und kann am Haus gesiebt werden.",true);
    }
    public static int CompostRate(int season)=>season switch{1=>3,3=>1,_=>2};
    // Work beside the actual box when the apron is open. The integrated
    // service hatch at the entrance stays reachable if the apron is blocked.
    internal Cell BinGoal(){
        var apron=Home.At.Offset(0,Home.D);
        return Map.Free(apron)&&Map.Find(Home.Door,apron)!=null?apron:Home.Door;
    }
    public Result BinWork(){
        if(Bin is not {} bin)return No("Am Haus fehlt ein Komposter.");
        if(Player.Jobs.Count>0||Player.Next!=null||Resting)return No("Beende zuerst deine Arbeit.");
        if(bin.Running&&!bin.Ready)return No("Der Ansatz reift noch.");
        if(!bin.Ready){
            if(bin.Waiting<Composting.Portions)return No("Noch zu wenige Pflanzenreste.");
            if(S.Water.Well+S.Water.Can<Composting.Water)return No("Wasser fehlt. Warte auf den Brunnen.");
            if(S.Water.Can<Composting.Water)Player.Jobs.Add(new("fill",Well.Door,Well.Id));
        }
        Player.Jobs.Add(new(bin.Ready?"sift":"blend",BinGoal(),bin.Id));Revision++;
        return Yes(bin.Ready?"Kompost am Haus sieben.":"Pflanzenreste am Haus mischen.");
    }
    internal bool ValidBinWork(TaskOrder j)=>Bin is {} b&&j==new TaskOrder(j.Tool,BinGoal(),b.Id)&&
        (j.Tool=="sift"?b.Ready:j.Tool=="blend"&&!b.Running&&b.Waiting>=Composting.Portions);
    Result WorkBin(TaskOrder job){
        if(Bin is not {} b||!ValidBinWork(job))return No("Dieser Ansatz steht nicht zur Verfügung.");
        if(job.Tool=="sift"){
            if(F.Items["compost"]>=100_000_000)return No("Kompostlager voll.");
            F.Items["compost"]++;b.Made++;b.Batch.Clear();b.Start=0;b.Nights.Clear();
            return Yes("Eine Portion Reifkompost liegt für die Beete bereit.");
        }
        if(S.Water.Can<Composting.Water)return No("Kein Wasser verbraucht. Bitte die Kanne füllen.");
        int need=Composting.Portions;
        while(need>0){
            var first=b.Queue[0];
            int take=Math.Min(need,first.N);
            b.Batch.Add(first with{N=take});
            if(take==first.N)b.Queue.RemoveAt(0);else b.Queue[0]=first with{N=first.N-take};
            need-=take;
        }
        S.Water.Consume(Composting.Water);
        b.Start=F.Day;
        return Yes($"Kompost angesetzt   ·   {Composting.Water} l verbraucht.");
    }
    internal static bool ValidBin(State s,HashSet<int> ids){
        if(s.Flow?.Bin is not {} b)return true;
        var spec=Composting;
        int day=s.Farm.Day;
        if(b.Id<=0||b.Id>=s.Farm.Next||!ids.Add(b.Id)||b.Day<1||b.Day>day||
            b.Queue.Count>spec.Capacity||b.Batch.Count>spec.Portions||b.Made<0||
            b.Queue.Concat(b.Batch).Any(x=>x.Origin<=0||x.Origin>=s.Farm.Next||x.Origin==b.Id||!Vegetable(x.K)||
                x.N<1||x.N>spec.Capacity||x.Day<b.Day||x.Day>=day))return false;
        if(b.Waiting>spec.Capacity||b.Recovered>s.Flow.Lost||
            b.Recovered!=b.Waiting+((long)b.Made+(b.Running?1L:0L))*spec.Portions)return false;
        if(b.Nights.Count>spec.Maturity||b.Nights.Any(x=>x is <1 or >3))return false;
        if(!b.Running)return b.Start==0&&b.Nights.Count==0;
        if(b.Start<b.Day||b.Start>day||b.Batch.Sum(x=>x.N)!=spec.Portions||b.Batch.Any(x=>x.Day>=b.Start))return false;
        return b.Nights.Count<=day-b.Start&&(b.Ready||b.Nights.Count==day-b.Start)&&
            b.Nights.SkipLast(1).Sum()<spec.Maturity;
    }
}
