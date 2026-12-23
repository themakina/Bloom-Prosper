using Bloom;  // ↳ Importiert Bloom
using static Bloom.Result;  // ↳ Importiert Bloom.Result
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Bloom Social. After cancelled handovers or repeated refusals the farm may ask a household
// for a conversation. The household answers from its own memory. The outcome is a bounded
// trace in that memory. No goods and no money move here.
public sealed record Bond(int Confidence,string Mood,bool Strained,bool Promise,int Talked);  // ↳ Definiert den Datensatz Bond

public sealed partial class Valley  // ↳ Definiert die Klasse Valley
{  // ↳ Beginn von Valley
    public Bond? BondWith(int actor)=>Experience(actor) is {} m?new(m.Confidence,m.Confidence switch{  // ↳ BondWith liefert je nach Experience(actor) is {} m entweder new(m.Confidence… oder null
        >=3=>"Vertraut",>=1=>"Freundlich",0=>"Neutral",>=-2=>"Angespannt",_=>"Verärgert"},  // ↳ Für >=3 gilt "Vertraut"
        m.Confidence<=0&&(m.Interrupted>0||m.Refusals>0)||Attitude(actor)<=MemoryUpset,m.Promise,m.Talked):null;  // ↳ Belastet nach Abbruch oder Absage ohne Vertrauen, oder wenn der Haushalt dem Hof nach einer Erinnerung skeptisch oder schlechter gegenübersteht (BP-083.05).
    internal Result SettleTalk(int actor,string outcome){  // ↳ Definiert SettleTalk mit Rückgabetyp Result
        if(!Policy("memory").CanRead||S.Intelligence?.Actors.GetValueOrDefault(actor) is not {} m||m.Talked==F.Day||m.Promise)  // ↳ Meldet die Ablehnung „Heute ist kein weiteres Gespräch möglich.“, falls !Policy("memory").CanRead||S…
            return No("Heute ist kein weiteres Gespräch möglich.");  // ↳ Meldet die Ablehnung „Heute ist kein weiteres Gespräch möglich.“
        string name=S.People[actor].Name;  // ↳ Initialisiert name mit S.People[actor].Name
        string text;  // ↳ Legt text vom Typ string an
        switch(outcome){  // ↳ Wählt den Fall für outcome
            case "forgive":  // ↳ Behandelt den Wert "forgive"
                if(m.Sales<1||m.Goodwill>=3)return No("Dafür fehlt eine verlässliche Lieferung.");  // ↳ Meldet die Ablehnung „Dafür fehlt eine verlässliche Lieferung.“, falls m.Sales<1||m.Goodwill>=3
                m.Goodwill=Math.Min(3,m.Goodwill+2);  // ↳ Setzt m.Goodwill auf den kleineren Wert aus (3,m.Goodwill+2)
                MemorizeTalk(actor);  // ↳ Die Aussprache bleibt als gute Erinnerung und hebt die Hälfte der verbliebenen schlechten Haltung auf (BP-083.05).
                text=$"{name} nimmt die Aussprache an. Das Vertrauen steigt.";break;  // ↳ Setzt text auf $"{name} nimmt die Aussprache an. Das…
            case "prove":  // ↳ Behandelt den Wert "prove"
                m.Promise=true;  // ↳ Setzt m.Promise auf true
                text=$"{name} möchte erst eine verlässliche Lieferung sehen. Die nächste Übergabe zählt doppelt.";break;  // ↳ Setzt text auf $"{name} möchte erst eine verlässliche…
            case "later":  // ↳ Behandelt den Wert "later"
                text=$"{name} braucht noch Zeit. Morgen ist ein neues Gespräch möglich.";break;  // ↳ Setzt text auf $"{name} braucht noch Zeit. Morgen ist ein…
            default:return No("Unbekannter Ausgang.");  // ↳ Behandelt alle übrigen Werte
        }  // ↳ Ende von Fallunterscheidung für outcome
        m.Talked=F.Day;Revision++;  // ↳ Setzt m.Talked auf F.Day
        return Yes(text);  // ↳ Ruft Yes mit text auf
    }  // ↳ Ende von SettleTalk
}  // ↳ Ende von Valley

public sealed class Reconciliation:IBloomAdapter  // ↳ Definiert die Klasse Reconciliation mit IBloomAdapter
{  // ↳ Beginn von Reconciliation
    public const string Key="relations.talk";  // ↳ Initialisiert Key mit "relations.talk"
    public ActionSpec Spec {get;}=new(Key,"relations",Pulse.Cancelled,Authority.Dispatch,  // ↳ Definiert die Eigenschaft Spec vom Typ ActionSpec
        "Haushalt mit belasteter Vorgeschichte, ein Gespräch je Tag","Keine Kosten","Vertrauen nach Abbruch oder Absagen wiederherstellen",  // ↳ Übergibt "Haushalt mit belasteter Vorgeschichte,…
        "Der Haushalt kann Zeit oder einen Beweis verlangen","Erinnerung dieses Haushalts, Wohlwollen von −3 bis +3",  // ↳ Übergibt "Der Haushalt kann Zeit oder einen Beweis…
        ["memory","households","market"],Priority:4){  // ↳ Übergibt ["memory","households","market"]
        Brief="Du sprichst für einen Haushalt, den der Hof nach Ärger um eine Aussprache bittet. Bei überwiegend verlässlichen Lieferungen kannst du verzeihen (forgive). Nach Abbrüchen darfst du erst eine pünktliche Lieferung verlangen (prove). Bei tiefem Ärger vertage (later)."};  // ↳ Setzt Brief auf "Du sprichst für einen Haushalt, den der…
    public Snapshot Read(Valley v,Intention i){  // ↳ Definiert Read mit Rückgabetyp Snapshot
        if(i.Actor is <2 or >5)return Snapshot.Refuse("Anfrage ungültig.","Einen Haushalt wählen.");  // ↳ Liefert Snapshot.Refuse("Anfrage ungültig.","Einen…, falls i.Actor is <2 or >5
        if(!v.Policy("households").CanRead)return Snapshot.Refuse("Haushaltsgespräche sind ausgeschaltet.","Unter Bloom Intelligence → Haushalte einschalten.");  // ↳ Liefert Snapshot.Refuse("Haushaltsgespräche sind…, falls !v.Policy("households").CanRead
        if(v.Experience(i.Actor) is not {} m)return Snapshot.Refuse("Mit diesem Haushalt gibt es keine Vorgeschichte.","Erst handeln.");  // ↳ Liefert Snapshot.Refuse("Mit diesem Haushalt gibt…, falls v.Experience(i.Actor) is not {} m
        var bond=v.BondWith(i.Actor)!;  // ↳ Initialisiert bond mit v.BondWith(i.Actor)!
        if(m.Promise)return Snapshot.Refuse("Der Haushalt wartet auf die zugesagte verlässliche Lieferung.","Die nächste Übergabe ohne Abbruch stellt Vertrauen her.");  // ↳ Liefert Snapshot.Refuse("Der Haushalt wartet auf…, falls m.Promise
        if(m.Talked==v.F.Day)return Snapshot.Refuse("Heute habt ihr bereits gesprochen.","Morgen ist ein neues Gespräch möglich.");  // ↳ Liefert Snapshot.Refuse("Heute habt ihr bereits…, falls m.Talked==v.F.Day
        if(!bond.Strained)return Snapshot.Refuse("Das Verhältnis ist nicht belastet.","Eine Aussprache ist nicht nötig.");  // ↳ Liefert Snapshot.Refuse("Das Verhältnis ist nicht…, falls !bond.Strained
        List<OptionNote> options=[];  // ↳ Initialisiert options mit []
        if(m.Sales>=1&&m.Goodwill<3)options.Add(new("forgive","Aussprache annehmen · Vertrauen steigt sofort"));  // ↳ Ergänzt new("forgive","Aussprache… in options, falls m.Sales>=1&&m.Goodwill<3
        options.Add(new("prove","Erst eine verlässliche Lieferung · die nächste Übergabe zählt doppelt"));  // ↳ Ergänzt new("prove","Erst eine… in options
        options.Add(new("later","Heute nicht · morgen erneut fragen"));  // ↳ Ergänzt new("later","Heute nicht ·… in options
        string native=m.Confidence<=-4||v.Attitude(i.Actor)<=Valley.MemoryAngry?"later":m.Sales>=1&&m.Sales>=m.Interrupted&&m.Goodwill<3?"forgive":"prove";  // ↳ Kernregel: bei tiefem Misstrauen oder verärgerter Erinnerung vertagen, sonst nach Lieferbilanz verzeihen oder Beweis verlangen.
        string facts=$"{Valley.Occupation(i.Actor)} · {m.Sales} Übergaben · {m.Interrupted} abgebrochen · {m.Refusals} Absagen · "+  // ↳ Initialisiert facts mit $"{Valley.Occupation(i.Actor)} · {m.Sales}…
            $"Vertrauen {m.Confidence} von −6 bis 6 · letzter Kontakt vor {v.F.Day-m.Last} Tagen"+v.MemoryFacts(i.Actor);  // ↳ Dazu Haltung und stärkste wirksame Erinnerung nur dieses Haushalts, über den Tag gleich (BP-083.05).
        return new(facts,"",FormattableString.Invariant($"{facts}/{m.Goodwill}/{m.Talked}/{v.S.Intelligence!.Serial}"),options,native,  // ↳ Liefert eine neue Instanz mit (facts,"",FormattableString.Invariant…
            bond.Mood,"Der Ausgang wird in der Erinnerung dieses Haushalts vermerkt."){GardenFacts=facts};  // ↳ Übergibt bond.Mood
    }  // ↳ Ende von Read
    public Result Check(Valley v,Intention i,OptionNote o)=>v.Experience(i.Actor)!=null?Yes("Gespräch möglich."):No("Keine Vorgeschichte.");  // ↳ Check liefert je nach v.Experience(i.Actor)!… entweder Yes("Gespräch… oder No("Keine…
    public Result Execute(Valley v,Intention i,OptionNote o)=>v.SettleTalk(i.Actor,o.Id);  // ↳ Execute liefert v.SettleTalk(i.Actor,o.Id)
}  // ↳ Ende von Reconciliation
