using Bloom;  // ↳ Importiert Bloom
using static Bloom.Result;  // ↳ Importiert Bloom.Result
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Bloom Botany. A consultation across the whole farm: the beds with a finding, ranked by
// the kernel's own stress, infestation and harvest forecast. The chosen bed is treated with
// the same quoted job as in the plant advice, or only watched when no job applies.
// Tool names the treatment the bed needs. Block says why it cannot start at this moment.
public sealed record BedCase(int Id,string Crop,int Score,Injury Causes,int Stress,int Missing,string Tool,string Finding,string Block="")  // ↳ Bündelt den Befund und die passende Arbeit für ein Beet
{  // ↳ Beginn des Sprechstundenbefunds
    public bool StressKnown {get;init;}=true;  // ↳ Trennt fehlende Pflanzendaten von einem belegten Stresswert null
}  // ↳ Ende des Sprechstundenbefunds

public sealed partial class Valley  // ↳ Definiert die Klasse Valley
{  // ↳ Beginn von Valley
    public IReadOnlyList<BedCase> PlantCases(int limit=4){  // ↳ Definiert PlantCases mit Rückgabetyp IReadOnlyList<BedCase>
        var found=new List<(Tile bed,int score,Injury causes,PlantHistory? record)>();  // ↳ Initialisiert found mit ein neues Objekt vom Typ List<(Tile bed,int score,Injury causes…
        foreach(var t in F.Tiles){  // ↳ Verarbeitet jedes t aus F.Tiles
            if(t.Crop==""||By(t.Id) is not {Owner:0,Grows:true})continue;  // ↳ Wechselt zum nächsten Durchlauf, falls t.Crop==""||By(t.Id) is not {Owner:0…
            var record=History(t);  // ↳ Initialisiert record mit History(t)
            var sample=BedFindings(t);  // ↳ Liest dieselben Ursachen wie der Pflanzenrat
            int pests=Nature.Infestation>0?Math.Max(record?.Insects??0,record?.Infection??0):0;  // ↳ Initialisiert pests mit je nach Nature.Infestation>0 entweder Math.Max(record?… oder 0
            int score=(record?.Stress??0)+pests+(record?.Delayed==true?12:0)+sample.Burden+(Nature.Damage>0?record?.Missing??0:0);  // ↳ Initialisiert score mit (record?.Stress??0)+pests+(record?.Delayed…
            var current=sample.Causes;  // ↳ Bezieht die Staunässe des heutigen Tages unabhängig von der Länge der Pflanzenhistorie ein
            if(current!=Injury.None||score>=25)found.Add((t,score,current,record));  // ↳ Führt jedes Beet einmal und behält die berechnete Belastung für die Reihenfolge bei
        }  // ↳ Ende von Schleife über F.Tiles
        var list=new List<BedCase>();  // ↳ Initialisiert list mit ein neues Objekt vom Typ List<BedCase>
        foreach(var (bed,score,causes,record) in found.OrderByDescending(x=>x.score).ThenBy(x=>x.bed.Id).Take(Math.Clamp(limit,1,6))){  // ↳ Setzt PlantCases fort
            var advice=ConsultBed(bed.Id);  // ↳ Initialisiert advice mit ConsultBed(bed.Id)
            var job=advice?.FollowUp;  // ↳ Initialisiert job mit advice?.FollowUp
            bool thirsty=advice is {Missing:>0};  // ↳ Initialisiert thirsty mit advice is {Missing:>0}
            string tool=thirsty?"water":job?.Tool??"watch";  // ↳ Initialisiert tool mit je nach thirsty entweder "water" oder job?.Tool??"watch…
            string block=thirsty?(advice!.CanPour?"":advice.Block==""?"Derzeit nicht möglich.":advice.Block):job?.Block??"";  // ↳ Initialisiert block mit je nach thirsty entweder (advice!… oder job?.Block??""
            list.Add(new(bed.Id,bed.Crop,score,causes,record?.Stress??0,Nature.Damage>0?record?.Missing??0:0,tool,  // ↳ Ergänzt new(bed.Id,bed.Crop,score,causes… in list
                thirsty||job!=null?advice!.Next:PlantGuidance.Diagnosis(causes,record),block){StressKnown=record!=null});  // ↳ Übernimmt auch beim Gießen die geprüfte Empfehlung des Pflanzenrats. Ohne Behandlung bleibt die Diagnose.
        }  // ↳ Ende von PlantCases
        return list;  // ↳ Liefert list
    }  // ↳ Ende von PlantCases
}  // ↳ Ende von Valley

public sealed class PlantTriage:IBloomAdapter  // ↳ Definiert die Klasse PlantTriage mit IBloomAdapter
{  // ↳ Beginn von PlantTriage
    public const string Key="botany.triage";  // ↳ Initialisiert Key mit "botany.triage"
    public static string Name(string kind)=>kind switch{  // ↳ Name liefert den passenden Fall für kind
        "water"=>"Gießen","harvest"=>"Ernten","nurse"=>"Befall behandeln","weed"=>"Jäten","feed"=>"1 Portion Kompost",_=>"Beobachten"};  // ↳ Benennt den Materialbedarf der einzelnen Düngung
    public ActionSpec Spec {get;}=new(Key,"botany",Pulse.Condition,Authority.Dispatch,  // ↳ Definiert die Eigenschaft Spec vom Typ ActionSpec
        "Eigene Beete mit Befund, freie Hände","Weg, Arbeitszeit und je nach Pflege Wasser oder Kompost","Das Beet mit dem dringendsten Befund zuerst behandeln",  // ↳ Unterscheidet den Aufwand der Pflegearbeiten
        "Mehrere Ursachen können sich überlagern, Narben bleiben","InspectPlant, ConsultBed und der dort angebotene Auftrag",  // ↳ Übergibt "Mehrere Ursachen können sich überlagern,…
        ["health","climate","resources","memory"],Priority:7){Own=true,  // ↳ Übergibt ["health","climate","resources","memory"]
        Brief="Du bist die Pflanzensprechstunde des Hofes. Wähle das Beet, das zuerst behandelt wird. Wäge Stress, Befall, drohenden Ernteverlust und die mögliche Behandlung ab. Ein Beet ohne Behandlung wird nur beobachtet."};  // ↳ Setzt Brief auf "Du bist die Pflanzensprechstunde des…
    static OptionNote Note(BedCase c)=>new("b"+c.Id,  // ↳ Note liefert eine neue Instanz mit ("b"+c.Id, $"{Valley.Content.Goods[c.Crop]…
        $"{Valley.Content.Goods[c.Crop].Name} Beet {c.Id} · {PlantGuidance.DamageNames(c.Causes)} · Stress "+  // ↳ Benennt die tatsächlich beobachteten Belastungen
        (c.StressKnown?c.Stress.ToString():"unbekannt")+  // ↳ Gibt bei fehlender Akte keine erfundene Null an Oberfläche oder Modell weiter
        (c.Missing>0?$" · Ernte −{c.Missing}":"")+" · "+Name(c.Tool)+(c.Block==""?"":" · derzeit nicht möglich")){  // ↳ Markiert nicht ausführbare Arbeiten in der Liste
            Kind=c.Tool,Reason=c.Finding,Block=c.Block==""?null:c.Block};  // ↳ Bewahrt Begründung und Sperre jedes einzelnen Beets beim Wechsel der Auswahl
    public Snapshot Read(Valley v,Intention i){  // ↳ Definiert Read mit Rückgabetyp Snapshot
        if(i.Actor!=0)return Snapshot.Refuse("Kein Zugriff auf die Pflanzensprechstunde.","Hofleitung erforderlich.");  // ↳ Liefert Snapshot.Refuse("Kein Zugriff auf die…, falls i.Actor!=0
        if(!v.Policy("health").CanRead)return Snapshot.Refuse("Pflanzengesundheit ist ausgeschaltet.","Unter Bloom Intelligence einschalten.");  // ↳ Liefert Snapshot.Refuse("Pflanzengesundheit ist…, falls !v.Policy("health").CanRead
        var cases=v.PlantCases();  // ↳ Initialisiert cases mit v.PlantCases()
        if(cases.Count==0)return Snapshot.Refuse("Kein Beet zeigt derzeit einen Befund.","Bei Stress oder Befall erneut fragen.");  // ↳ Liefert Snapshot.Refuse("Kein Beet zeigt derzeit…, falls cases.Count==0
        var options=cases.Select(Note).ToList();  // ↳ Initialisiert options mit eine Liste aus cases.Select(Note)
        var w=v.S.Water;  // ↳ Initialisiert w mit v.S.Water
        string habit=v.HabitNote(Key,Name);  // ↳ Initialisiert habit mit v.HabitNote(Key,Name)
        string facts=$"{Measures.Count(cases.Count,"Beet","Beete")} mit Befund · {v.PublicWeather} · Wasser {Measures.Show(w.Can+w.Well,Unit.Litre)}"+  // ↳ Zählt die Beete mit Befund, eines in der Einzahl, und zeigt den gemeinsamen Wasservorrat.
            (cases.Any(c=>c.Tool=="feed")?$" · Kompost {v.F.Items["compost"]}":"")+$" · {1440-v.F.Minutes:0} Min. bis Mitternacht"+  // ↳ Bindet jedes Kompostangebot an denselben aktuellen Bestand
            (habit==""?"":" · "+habit);  // ↳ Ergänzt den Wert für facts
        string seal=facts+"/"+string.Join("|",cases);  // ↳ Initialisiert seal mit facts+"/"+string.Join("|",cases)
        // The most urgent bed that can be treated right now comes first.
        var first=cases.FirstOrDefault(c=>c.Block==""&&c.Tool!="watch")??cases.FirstOrDefault(c=>c.Block=="")??cases[0];  // ↳ Zieht eine ausführbare Behandlung dem reinen Beobachten vor
        return new(facts,"",seal,options,"b"+first.Id,first.Finding,"Beet prüfen und Behandlung bestätigen."){GardenFacts=facts};  // ↳ Liefert eine neue Instanz mit (facts,"",seal,options,"b"+first.Id,first…
    }  // ↳ Ende von Read
    public Result Check(Valley v,Intention i,OptionNote o)=>i.Actor==0?Yes("Behandlung geprüft."):No("Hofleitung erforderlich.");  // ↳ Check liefert je nach i.Actor==0 entweder Yes("Behandlung… oder No("Hofleitung…
    public Result Execute(Valley v,Intention i,OptionNote o){  // ↳ Definiert Execute mit Rückgabetyp Result
        var found=v.PlantCases().FirstOrDefault(c=>Note(c)==o);  // ↳ Initialisiert found mit den ersten Treffer oder den Standardwert aus v.PlantCases()
        if(found==null)return No("Der Befund hat sich geändert. Bitte neu fragen.");  // ↳ Meldet die Ablehnung „Der Befund hat sich geändert. Bitte neu fragen.“, falls found==null
        if(found.Tool=="watch")return Yes($"Beet {found.Id} beobachten. {found.Finding}");  // ↳ Ruft Yes auf, falls found.Tool=="watch"
        if(found.Block!="")return No(found.Block);  // ↳ Ruft No mit found.Block auf, falls found.Block!=""
        if(!v.Policy("logistics").CanOrder)return No("Bloom Logistics erlaubt keine Aufträge.");  // ↳ Meldet die Ablehnung „Bloom Logistics erlaubt keine Aufträge.“, falls !v.Policy("logistics").CanOrder
        var advice=v.ConsultBed(found.Id)!;  // ↳ Initialisiert advice mit v.ConsultBed(found.Id)!
        return found.Tool=="water"?v.ConfirmPour(advice):v.ConfirmBedWork(advice);  // ↳ Liefert je nach found.Tool=="water" entweder v.ConfirmPour… oder v.ConfirmBedWork…
    }  // ↳ Ende von Execute
}  // ↳ Ende von PlantTriage
