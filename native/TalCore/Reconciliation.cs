using Bloom;
using static Bloom.Result;
namespace Tal;

// Bloom Social. After cancelled handovers or repeated refusals the farm may ask a household
// for a conversation. The household answers from its own memory. The outcome is a bounded
// trace in that memory. No goods and no money move here.
public sealed record Bond(int Confidence,string Mood,bool Strained,bool Promise,int Talked);

public sealed partial class Valley
{
    public Bond? BondWith(int actor)=>Experience(actor) is {} m?new(m.Confidence,m.Confidence switch{
        >=3=>"Vertraut",>=1=>"Freundlich",0=>"Neutral",>=-2=>"Angespannt",_=>"Verärgert"},
        m.Confidence<=0&&(m.Interrupted>0||m.Refusals>0),m.Promise,m.Talked):null;
    internal Result SettleTalk(int actor,string outcome){
        if(!Policy("memory").CanRead||S.Intelligence?.Actors.GetValueOrDefault(actor) is not {} m||m.Talked==F.Day||m.Promise)
            return No("Heute ist kein weiteres Gespräch möglich.");
        string name=S.People[actor].Name;
        string text;
        switch(outcome){
            case "forgive":
                if(m.Sales<1||m.Goodwill>=3)return No("Dafür fehlt eine verlässliche Lieferung.");
                m.Goodwill=Math.Min(3,m.Goodwill+2);
                text=$"{name} nimmt die Aussprache an. Das Vertrauen steigt.";break;
            case "prove":
                m.Promise=true;
                text=$"{name} möchte erst eine verlässliche Lieferung sehen. Die nächste Übergabe zählt doppelt.";break;
            case "later":
                text=$"{name} braucht noch Zeit. Morgen ist ein neues Gespräch möglich.";break;
            default:return No("Unbekannter Ausgang.");
        }
        m.Talked=F.Day;Revision++;
        return Yes(text);
    }
}

internal sealed class Reconciliation:IBloomAdapter
{
    public const string Key="relations.talk";
    public ActionSpec Spec {get;}=new(Key,"relations",Pulse.Cancelled,Authority.Dispatch,
        "Haushalt mit belasteter Vorgeschichte, ein Gespräch je Tag","Keine Kosten","Vertrauen nach Abbruch oder Absagen wiederherstellen",
        "Der Haushalt kann Zeit oder einen Beweis verlangen","Erinnerung dieses Haushalts, Wohlwollen von −3 bis +3",
        ["memory","households","market"],Priority:4){
        Brief="Du sprichst für einen Haushalt, den der Hof nach Ärger um eine Aussprache bittet. Bei überwiegend verlässlichen Lieferungen kannst du verzeihen (forgive). Nach Abbrüchen darfst du erst eine pünktliche Lieferung verlangen (prove). Bei tiefem Ärger vertage (later)."};
    public Snapshot Read(Valley v,Intention i){
        if(i.Actor is <2 or >5)return Snapshot.Refuse("Anfrage ungültig.","Einen Haushalt wählen.");
        if(!v.Policy("households").CanRead)return Snapshot.Refuse("Haushaltsgespräche sind ausgeschaltet.","Unter Bloom Intelligence → Haushalte einschalten.");
        if(v.Experience(i.Actor) is not {} m)return Snapshot.Refuse("Mit diesem Haushalt gibt es keine Vorgeschichte.","Erst handeln.");
        var bond=v.BondWith(i.Actor)!;
        if(m.Promise)return Snapshot.Refuse("Der Haushalt wartet auf die zugesagte verlässliche Lieferung.","Die nächste Übergabe ohne Abbruch stellt Vertrauen her.");
        if(m.Talked==v.F.Day)return Snapshot.Refuse("Heute habt ihr bereits gesprochen.","Morgen ist ein neues Gespräch möglich.");
        if(!bond.Strained)return Snapshot.Refuse("Das Verhältnis ist nicht belastet.","Eine Aussprache ist nicht nötig.");
        List<OptionNote> options=[];
        if(m.Sales>=1&&m.Goodwill<3)options.Add(new("forgive","Aussprache annehmen · Vertrauen steigt sofort"));
        options.Add(new("prove","Erst eine verlässliche Lieferung · die nächste Übergabe zählt doppelt"));
        options.Add(new("later","Heute nicht · morgen erneut fragen"));
        string native=m.Confidence<=-4?"later":m.Sales>=1&&m.Sales>=m.Interrupted&&m.Goodwill<3?"forgive":"prove";
        string facts=$"{Valley.Occupation(i.Actor)} · {m.Sales} Übergaben · {m.Interrupted} abgebrochen · {m.Refusals} Absagen · "+
            $"Vertrauen {m.Confidence} von −6 bis 6 · letzter Kontakt vor {v.F.Day-m.Last} Tagen";
        return new(facts,"",FormattableString.Invariant($"{facts}/{m.Goodwill}/{m.Talked}/{v.S.Intelligence!.Serial}"),options,native,
            bond.Mood,"Der Ausgang wird in der Erinnerung dieses Haushalts vermerkt."){GardenFacts=facts};
    }
    public Result Check(Valley v,Intention i,OptionNote o)=>v.Experience(i.Actor)!=null?Yes("Gespräch möglich."):No("Keine Vorgeschichte.");
    public Result Execute(Valley v,Intention i,OptionNote o)=>v.SettleTalk(i.Actor,o.Id);
}
