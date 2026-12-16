using Bloom;
using static Bloom.Result;
namespace Tal;

// Bloom Atmosphere. A forecast per bed for the coming night and morning, from the very
// rules of the night's growth step and tomorrow's announced weather. The weather itself
// is drawn by the kernel alone. A precaution starts as an ordinary care round.
public sealed record BedOutlook(int Id,string Crop,decimal Now,decimal Dawn,int Goal,bool Glass,bool Ready,bool Stalls,bool Dry,bool Frost)
{
    public string Risk=>Stalls?"Wächst heute Nacht nicht":Frost?"Frost möglich":Dry?"Morgen zu trocken":Ready?"Erntereif":"Versorgt";
}

public sealed partial class Valley
{
    public IReadOnlyList<BedOutlook> Outlook(){
        var list=new List<BedOutlook>();
        bool rain=F.Forecast=="rain",snow=F.Forecast=="snow";
        foreach(var t in F.Tiles){
            if(t.Crop==""||By(t.Id) is not {Owner:0,Grows:true} site)continue;
            var sample=InspectPlant(t);
            int goal=Planting.For(t).Water,wet=Game.Moisture(t);
            bool grows=!t.Ready&&wet>=goal;
            decimal now=Game.ExactMoisture(t);
            // Same order as the night: consumption of a growing bed, then local evaporation.
            decimal night=!F.Options.Reserve?0:Math.Max(0,now-(grows?goal:15)-(Nature.Climate>0?EvaporationLoss(t,sample):0));
            bool glass=site.Kind=="glass";
            decimal dawn=rain&&!glass?100:night;
            list.Add(new(t.Id,t.Crop,now,dawn,goal,glass,t.Ready,!t.Ready&&!grows,!t.Ready&&dawn<goal,
                snow&&!glass&&sample.Range.Low>-1));
        }
        return list;
    }
}

public sealed class SiteOutlook:IBloomAdapter
{
    public const string Key="climate.outlook";
    public static string Name(string kind)=>kind switch{
        "water"=>"Heute noch gießen","harvest"=>"Vor dem Wetterwechsel ernten","frost"=>"Kälte beachten",
        "save"=>"Wasser sparen","wait"=>"Gießen nötig",_=>"Keine Vorsorge"};
    public ActionSpec Spec {get;}=new(Key,"climate",Pulse.NewDay,Authority.Dispatch,
        "Eigene bepflanzte Beete, freie Hände für eine Pflegerunde","Wasser, Wege und Arbeitszeit",
        "Vorsorge für Nacht und Morgen aus der Beetprognose wählen","Die Prognose gilt, solange niemand gießt und das Wetter hält",
        "Nachtregel des Wachstums, PlanMorning und StartMorning",["botany","resources","logistics","memory"],Priority:6){Own=true,
        Brief="Du bist Gärtner und entscheidest, was heute für die Beete getan wird. Ziel: Kein Beet soll eine Nacht ohne Wachstum verlieren. Gießen hilft Beeten unter Bedarf sofort. Regen hilft erst morgen und nur im Freiland. Vor Regen oder Schnee reife Beete ernten."};
    // A round that can start now, or the reason why the needed round cannot.
    static (MorningRound? Plan,string Block) Round(Valley v,string kind,IReadOnlyList<BedOutlook> beds){
        var ids=kind=="water"?beds.Where(b=>b.Stalls).Select(b=>b.Id).ToArray():
            kind=="harvest"?beds.Where(b=>b.Ready).Select(b=>b.Id).ToArray():[];
        if(ids.Length==0)return (null,"");
        // Trial beds keep their controlled care and stay out of a precaution.
        var settings=kind=="water"?new CareSettings(CareWater.Bedarf,false):
            new CareSettings(CareWater.Aus,false,CareCompost.Aus,CareHarvest.Alles);
        var plan=v.PlanMorning(settings,ids);
        if(plan.Block!="")return (null,plan.Block);
        if(plan.Overnight)return (null,"Die Runde wäre erst nach Mitternacht fertig.");
        return plan.Beds.Any(b=>b.Active)?(plan,""):(null,"");
    }
    static List<OptionNote> Choices(Valley v,IReadOnlyList<BedOutlook> beds){
        var list=new List<OptionNote>();
        bool change=v.F.Forecast is "rain" or "snow";
        var (pour,held)=Round(v,"water",beds);
        if(pour!=null)
            list.Add(new("water",$"Heute noch gießen · {pour.Beds.Count(b=>b.Active)} Beete unter Bedarf · {Measures.Show(pour.Water,Unit.Litre)} · {pour.Minutes:0} Min.",Minutes:pour.Minutes,Metres:pour.Metres));
        else if(held!="")list.Add(new("wait",$"Gießen nötig · derzeit nicht möglich · {(held.Length>72?held[..71]+"…":held)}"));
        if(change&&Round(v,"harvest",beds).Plan is {} pick)
            list.Add(new("harvest",$"Vor dem Wetterwechsel ernten · {pick.Harvest} Stück von {pick.Beds.Count(b=>b.Active)} Beeten · {pick.Minutes:0} Min.",Minutes:pick.Minutes,Metres:pick.Metres));
        int frost=beds.Count(b=>b.Frost);
        if(frost>0)list.Add(new("frost",$"Kälte beachten · {frost} Kulturen sind bei Schnee gefährdet"));
        int filled=beds.Count(b=>!b.Glass&&!b.Ready&&b.Dawn>=100&&b.Now<b.Goal);
        // Doing nothing names its price, for the player and for a model alike.
        int stalls=beds.Count(b=>b.Stalls),dry=beds.Count(b=>b.Dry&&!b.Stalls);
        string cost=stalls==1?" · 1 Beet wächst heute Nacht nicht":stalls>1?$" · {stalls} Beete wachsen heute Nacht nicht":"";
        if(filled>0)list.Add(new("save",$"Wasser sparen · Regen füllt morgen {(filled==1?"1 Freilandbeet":filled+" Freilandbeete")}{cost}"));
        list.Add(new("calm",stalls>0?"Heute nichts unternehmen"+cost:
            dry>0?$"Heute nichts unternehmen · {(dry==1?"1 Beet ist":dry+" Beete sind")} morgen zu trocken":"Keine Vorsorge nötig"));
        return list;
    }
    public Snapshot Read(Valley v,Intention i){
        if(i.Actor!=0)return Snapshot.Refuse("Kein Zugriff auf die Beetprognose.","Hofleitung erforderlich.");
        if(!v.Policy("botany").CanRead)return Snapshot.Refuse("Bloom Botany ist ausgeschaltet.","Unter Bloom Intelligence einschalten.");
        var beds=v.Outlook();
        if(beds.Count==0)return Snapshot.Refuse("Kein bepflanztes Beet auf dem Hof.","Erst säen.");
        var options=Choices(v,beds);
        var w=v.S.Water;
        string facts=$"{v.PublicWeather} · {beds.Count} Beete · {beds.Count(b=>b.Stalls)} unter Bedarf · {beds.Count(b=>b.Dry&&!b.Stalls)} morgen zu trocken · "+
            $"{beds.Count(b=>b.Ready)} erntereif · {beds.Count(b=>b.Glass)} unter Glas · Wasser {Measures.Show(w.Can+w.Well,Unit.Litre)}";
        string seal=facts+"/"+string.Join("|",beds)+"/"+string.Join("|",options);
        return new(facts,"",seal,options,options[0].Id,"Die Prognose folgt der Nachtregel des Wachstums.","Vorsorge prüfen und bestätigen."){GardenFacts=facts};
    }
    public Result Check(Valley v,Intention i,OptionNote o)=>i.Actor==0?Yes("Vorsorge geprüft."):No("Hofleitung erforderlich.");
    public Result Execute(Valley v,Intention i,OptionNote o){
        if(o.Id=="wait")return No(Round(v,"water",v.Outlook()).Block is {Length:>0} why?why:"Die Lage hat sich geändert. Bitte neu prüfen.");
        if(o.Id is not ("water" or "harvest"))return Yes(o.Label+". Kein Auftrag nötig.");
        if(!v.Policy("logistics").CanOrder)return No("Bloom Logistics erlaubt keine Aufträge.");
        return Round(v,o.Id,v.Outlook()).Plan is {} plan?v.StartMorning(plan):No("Die Runde hat sich geändert. Bitte neu prüfen.");
    }
}
