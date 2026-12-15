using Bloom;
namespace Tal;

// Projections are derived from authoritative reports and current stock.
// No projections are saved, no new accounting entries are created.
public sealed record ClosingItem(int Lot,int Site,string Kind,int Units,int Saved)
{
    public int Loss=>Units-Saved;
}
public sealed record NightReview(ClosingItem[] Items,int Recovered,decimal Cost,decimal Demand,decimal Sun,int Denied)
{
    public int Saved=>Items.Sum(x=>x.Saved);
    public int Loss=>Items.Sum(x=>x.Loss);
}
public sealed record CashDay(int Day,decimal Gain,decimal Cost,decimal Closing)
{
    public decimal Funding{get;init;}
    public decimal Change=>Gain-Cost+Funding;
}
public sealed record CashLine(string Name,decimal Gain,decimal Cost,decimal FormerGain,decimal FormerCost)
{
    public decimal Change=>Gain-Cost;
    public decimal Delta=>Change-FormerGain+FormerCost;
}
public sealed record CashReview(CashDay[] Days,CashLine[] Lines,bool Comparable)
{
    public decimal Gain=>Days.Sum(x=>x.Gain);
    public decimal Cost=>Days.Sum(x=>x.Cost);
    public decimal Funding=>Days.Sum(d=>d.Funding);
    public decimal Change=>Gain-Cost+Funding;
    public decimal Opening=>Days.Length==0?0:Days[0].Closing-Days[0].Change;
    public decimal Closing=>Days.Length==0?0:Days[^1].Closing;
    public decimal? Delta=>Comparable?Lines.Sum(x=>x.Delta):null;
}
public sealed partial class Valley
{
    // One night, as if nothing else moves before midnight. The running
    // compressor prioritises rooms by id, exactly as in CoolAtDusk.
    public NightReview ForecastNight(){
        var plan=CoolingPlan();
        var enabled=plan.Where(x=>x.Enabled).ToDictionary(x=>x.Site);
        List<ClosingItem> items=[];
        foreach(var l in S.Lots.Where(x=>x.Until<=F.Day)){
            int saved=enabled.ContainsKey(l.Store)&&Chillable(l)&&AdvanceCredit(l,Cold(l.Store)!.Mode)/3>DayGain(l)?InRoom(l):0;
            items.Add(new(l.Id,l.Store,l.K,l.N,saved));
        }
        foreach(var flock in S.Flocks){
            int n=flock.Eggs.Count(e=>e.Day+ShelfLife("egg")<=F.Day+1);
            if(n>0)items.Add(new(0,flock.Id,"egg",n,0));
        }
        foreach(var w in S.Workshops){
            foreach(var group in w.Ready.Select(pair=>(key:Pot(pair.Key)!.K,day:pair.Value))
                .Where(p=>p.day+ShelfLife(p.key)<=F.Day+1).GroupBy(p=>p.key))
                items.Add(new(0,w.Id,group.Key,group.Count(),0));
        }
        return new(items.OrderByDescending(i=>i.Loss).ThenBy(i=>i.Site).ThenBy(i=>i.Lot).ToArray(),
            GatherWaste()?.Sum(x=>x.N)??0,enabled.Values.Sum(p=>p.Cost),enabled.Values.Sum(p=>p.Load),
            enabled.Values.Sum(p=>p.Sun),plan.Count(p=>!p.Enabled&&p.Eligible>0&&Cold(p.Site)!.Mode>0));
    }

    // The partial current day is never compared with a full day.
    public CashReview Review(int length,int offset=0){
        if(length<1||length>56||offset<0||offset>112)throw new ArgumentOutOfRangeException();
        var logs=F.Reports;
        int end=Math.Max(0,logs.Count-offset),first=Math.Max(0,end-length);
        bool compare=end>=2*length;
        var data=new Dictionary<string,decimal[]>(StringComparer.Ordinal);
        var days=new CashDay[end-first];
        for(int i=compare?first-length:first;i<end;i++){
            var report=logs[i];
            bool previous=i<first;
            var log=report.Log;
            if(!previous)days[i-first]=new(report.Day,log.Gain,log.Cost,report.Money){Funding=log.Funding};
            void Add(Dictionary<string,decimal> entries,int field){
                foreach(var (name,value) in entries){
                    if(value==0)continue;
                    if(!data.TryGetValue(name,out var row))data[name]=row=new decimal[4];
                    row[field]+=value;
                }
            }
            Add(log.Income,previous?2:0);Add(log.Expense,previous?3:1);
        }
        var lines=data.Select(p=>new CashLine(p.Key,p.Value[0],p.Value[1],p.Value[2],p.Value[3]))
            .OrderByDescending(r=>r.Gain+r.Cost).ThenBy(r=>r.Name,StringComparer.Ordinal).ToArray();
        return new(days,lines,compare);
    }
}
