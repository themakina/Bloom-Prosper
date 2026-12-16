using Bloom;
using static Bloom.Result;
namespace Tal;

// Bloom Botany. A consultation across the whole farm: the beds with a finding, ranked by
// the kernel's own stress, infestation and harvest forecast. The chosen bed is treated with
// the same quoted job as in the plant advice, or only watched when no job applies.
// Tool names the treatment the bed needs. Block says why it cannot start at this moment.
public sealed record BedCase(int Id,string Crop,int Score,Injury Causes,int Stress,int Missing,string Tool,string Finding,string Block="");

public sealed partial class Valley
{
    public IReadOnlyList<BedCase> PlantCases(int limit=4){
        var found=new List<(Tile bed,int score,Injury causes,PlantHistory? record)>();
        foreach(var t in F.Tiles){
            if(t.Crop==""||By(t.Id) is not {Owner:0,Grows:true})continue;
            var record=History(t);
            var sample=InspectPlant(t);
            int pests=Nature.Infestation>0?Math.Max(record?.Insects??0,record?.Infection??0):0;
            int score=(record?.Stress??0)+pests+(record?.Delayed==true?12:0)+sample.Burden+(Nature.Damage>0?record?.Missing??0:0);
            if(sample.Causes!=Injury.None||score>=25)found.Add((t,score,sample.Causes,record));
        }
        var list=new List<BedCase>();
        foreach(var (bed,score,causes,record) in found.OrderByDescending(x=>x.score).ThenBy(x=>x.bed.Id).Take(Math.Clamp(limit,1,6))){
            var advice=ConsultBed(bed.Id);
            var job=advice?.FollowUp;
            bool thirsty=advice is {Missing:>0};
            string tool=thirsty?"water":job?.Tool??"watch";
            string block=thirsty?(advice!.CanPour?"":advice.Block==""?"Derzeit nicht möglich.":advice.Block):job?.Block??"";
            list.Add(new(bed.Id,bed.Crop,score,causes,record?.Stress??0,Nature.Damage>0?record?.Missing??0:0,tool,
                PlantGuidance.Diagnosis(causes,record),block));
        }
        return list;
    }
}

public sealed class PlantTriage:IBloomAdapter
{
    public const string Key="botany.triage";
    public static string Name(string kind)=>kind switch{
        "water"=>"Gießen","harvest"=>"Ernten","nurse"=>"Befall behandeln","weed"=>"Jäten",_=>"Beobachten"};
    public ActionSpec Spec {get;}=new(Key,"botany",Pulse.Condition,Authority.Dispatch,
        "Eigene Beete mit Befund, freie Hände","Fußweg, Arbeitszeit und Wasser","Das Beet mit dem dringendsten Befund zuerst behandeln",
        "Mehrere Ursachen können sich überlagern, Narben bleiben","InspectPlant, ConsultBed und der dort angebotene Auftrag",
        ["health","climate","resources","memory"],Priority:7){Own=true,
        Brief="Du bist die Pflanzensprechstunde des Hofes. Wähle das Beet, das zuerst behandelt wird. Wäge Stress, Befall, drohenden Ernteverlust und die mögliche Behandlung ab. Ein Beet ohne Behandlung wird nur beobachtet."};
    static OptionNote Note(BedCase c)=>new("b"+c.Id,
        $"{Valley.Content.Goods[c.Crop].Name} Beet {c.Id} · {PlantGuidance.DamageNames(c.Causes)} · Stress {c.Stress}"+
        (c.Missing>0?$" · Ernte −{c.Missing}":"")+" · "+Name(c.Tool)+(c.Block==""?"":" · derzeit nicht möglich")){Kind=c.Tool};
    public Snapshot Read(Valley v,Intention i){
        if(i.Actor!=0)return Snapshot.Refuse("Kein Zugriff auf die Pflanzensprechstunde.","Hofleitung erforderlich.");
        if(!v.Policy("health").CanRead)return Snapshot.Refuse("Pflanzengesundheit ist ausgeschaltet.","Unter Bloom Intelligence einschalten.");
        var cases=v.PlantCases();
        if(cases.Count==0)return Snapshot.Refuse("Kein Beet zeigt derzeit einen Befund.","Bei Stress oder Befall erneut fragen.");
        var options=cases.Select(Note).ToList();
        var w=v.S.Water;
        string habit=v.HabitNote(Key,Name);
        string facts=$"{cases.Count} Beete mit Befund · {v.PublicWeather} · Wasser {Measures.Show(w.Can+w.Well,Unit.Litre)} · {1440-v.F.Minutes:0} Min. bis Mitternacht"+
            (habit==""?"":" · "+habit);
        string seal=facts+"/"+string.Join("|",cases);
        // The most urgent bed that can be treated right now comes first.
        var first=cases.FirstOrDefault(c=>c.Block=="")??cases[0];
        return new(facts,"",seal,options,"b"+first.Id,first.Finding,"Beet prüfen und Behandlung bestätigen."){GardenFacts=facts};
    }
    public Result Check(Valley v,Intention i,OptionNote o)=>i.Actor==0?Yes("Behandlung geprüft."):No("Hofleitung erforderlich.");
    public Result Execute(Valley v,Intention i,OptionNote o){
        var found=v.PlantCases().FirstOrDefault(c=>Note(c)==o);
        if(found==null)return No("Der Befund hat sich geändert. Bitte neu fragen.");
        if(found.Tool=="watch")return Yes($"Beet {found.Id} beobachten. {found.Finding}");
        if(found.Block!="")return No(found.Block);
        if(!v.Policy("logistics").CanOrder)return No("Bloom Logistics erlaubt keine Aufträge.");
        var advice=v.ConsultBed(found.Id)!;
        return found.Tool=="water"?v.ConfirmPour(advice):v.ConfirmBedWork(advice);
    }
}
