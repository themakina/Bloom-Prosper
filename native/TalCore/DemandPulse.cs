using Bloom;
using static Bloom.Result;
namespace Tal;

// Bloom Economy. One product is in particular demand for a day. The candidates come from
// public facts of the village that stay fixed until midnight, never from the farm's stock.
// The effect is one bounded summand in the households' own bids at the farm stand.
public sealed record DemandFocus(int Day,string Item,string Cause,bool Final=false)
{
    public const string None="none";
    internal bool Valid(int today)=>Day==today&&Item!=null&&(Item==None||Valley.Content.Crop(Item))&&
        Cause is {Length:<=96}&&!Cause.Any(char.IsControl);
}
public sealed record DemandOption(string Key,int Score,string Cause,decimal Previous);

public sealed partial class Valley
{
    public const int DemandPoints=8;
    public DemandFocus? DemandToday=>S.Intelligence?.Demand is {} d&&d.Day==F.Day&&d.Item!=DemandFocus.None&&
        Policy("economy").CanOrder?d:null;
    // Never lifts a bid above the stand's own ceiling, so an agreed price stays valid. What a buyer
    // has earned, the loyalty of a regular customer and trust from dry weeks, is part of the
    // factors and of that ceiling alike.
    internal int DemandPull(string key,bool liked,int factors,int earned=0)=>DemandToday?.Item==key?
        Math.Clamp((liked?145:124)+earned-factors,0,DemandPoints):0;
    static int NameHash(string key){
        int h=17;
        unchecked{foreach(char c in key)h=h*31+c;}
        return h&0xffff;
    }
    public string SeasonName=>Content.Seasons[F.Season];
    // Season, weather, yesterday's closing prices, household tastes and announced arrivals.
    public IReadOnlyList<DemandOption> DemandCandidates(){
        var arrivals=NeighbourArrivals(F.Day);
        var list=new List<DemandOption>();
        foreach(var (key,good) in Content.Goods){
            if(!Content.Crop(key)||!good.Season.Contains(F.Season)||!F.Market.TryGetValue(key,out var quote))continue;
            int fans=Buyers.Count(a=>Favorite(a.Id,key));
            bool rain=F.Weather=="rain"&&key is "lettuce" or "berry";
            var prices=quote.History;
            decimal last=prices.Count>0?prices[^1]:good.Base;
            int trend=prices.Count>1?Math.Sign(prices[^1]-prices[^2]):0;
            bool arrives=arrivals.Contains(key);
            int score=fans*3+(rain?2:0)+(trend>0?2:trend<0?-1:0)-(arrives?6:0)+(int)(Mix(S.Seed,F.Day*31+NameHash(key))%4);
            string cause=arrives?"Nachbarhof liefert heute":rain?"Bei Regen gefragt":trend>0?"Preis zieht an":
                fans>=2?$"Lieblingsware von {fans} Haushalten":"In Saison";
            list.Add(new(key,score,cause,last));
        }
        return list.OrderByDescending(x=>x.Score).ThenBy(x=>x.Key,StringComparer.Ordinal).Take(3).ToArray();
    }
    internal Result SetDemand(string item,string cause){
        var book=S.Intelligence??=new();
        bool again=book.Demand is {} old&&old.Day==F.Day;
        if(again&&book.Demand!.Final)return No("Die Tagesnachfrage steht für heute fest.");
        bool same=again&&book.Demand!.Item==item;
        book.Demand=new(F.Day,item,cause,again);
        Revision++;
        if(item==DemandFocus.None)return Yes("Heute ohne besondere Nachfrage.");
        string name=Content.Goods[item].Name;
        if(!same)AddNotice($"Heute gefragt · {name}. {cause}. Haushalte bieten am Hofstand heute mehr dafür.",BulletinKind.Market);
        return Yes($"Heute gefragt · {name}. {cause}.");
    }
}

public sealed class DemandPulse:IBloomAdapter
{
    public const string Key="economy.demand";
    public ActionSpec Spec {get;}=new(Key,"economy",Pulse.NewDay,Authority.Dispatch,
        "Modus Autonom, Saisonware mit Marktpreis","Keine Hofkosten","Tagesnachfrage aus Saison, Wetter und Vortagespreisen wählen",
        "Gilt bis Mitternacht, höchstens eine Änderung","Kandidaten aus Dorfdaten, Aufschlag innerhalb der Standgrenze",
        ["market","households","climate","world"],Priority:5){Daily=true,
        Brief="Du bestimmst, welche Ware das Dorf heute besonders nachfragt. Beachte Jahreszeit, Wetter, Preisverlauf und Lieferungen der Nachbarhöfe. Ohne klaren Grund wähle none."};
    public Snapshot Read(Valley v,Intention i){
        if(i.Actor!=0)return Snapshot.Refuse("Kein Zugriff.","Hofleitung erforderlich.");
        var now=v.S.Intelligence?.Demand is {} d&&d.Day==v.F.Day?d:null;
        if(now is {Final:true})return Snapshot.Refuse("Die Tagesnachfrage steht für heute fest.","Morgen entscheidet das Dorf neu.");
        var list=v.DemandCandidates();
        var options=list.Select(c=>new OptionNote(c.Key,$"{Valley.Content.Goods[c.Key].Name} · {c.Cause} · Vortag {Euro.Show(c.Previous)}")).ToList();
        options.Add(new(DemandFocus.None,"Keine besondere Nachfrage"));
        string native=now!=null&&options.Any(o=>o.Id==now.Item)?now.Item:options[0].Id;
        string facts=$"{v.SeasonName} · Tag {v.F.Day} · {v.PublicWeather}";
        string seal=facts+"/"+now?.Item+"/"+string.Join("|",options.Select(o=>o.Label));
        return new(facts,"",seal,options,native,"Haushalte bieten am Hofstand für diese Ware etwas mehr.","Gilt bis Mitternacht."){
            GardenFacts=facts,Settled=now!=null};
    }
    public Result Check(Valley v,Intention i,OptionNote o)=>i.Actor!=0?No("Hofleitung erforderlich."):
        v.Policy("economy").Mode!=Assistance.Autonomous?No("Die Tagesnachfrage entsteht nur im Modus Autonom."):
        o.Id==DemandFocus.None||Valley.Content.Crop(o.Id)?Yes("Tagesnachfrage geprüft."):No("Unbekannte Ware.");
    public Result Execute(Valley v,Intention i,OptionNote o)=>
        v.SetDemand(o.Id,v.DemandCandidates().FirstOrDefault(c=>c.Key==o.Id)?.Cause??"");
}
