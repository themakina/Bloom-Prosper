using Bloom;  // ↳ Importiert Bloom
using static Bloom.Result;  // ↳ Importiert Bloom.Result
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Bloom Atmosphere. A forecast per bed for the coming night and morning, from the very
// rules of the night's growth step and tomorrow's announced weather. The weather itself
// is drawn by the kernel alone. A precaution starts as an ordinary care round.
public sealed record BedOutlook(int Id,string Crop,decimal Now,decimal Dawn,int Goal,bool Glass,bool Ready,bool Stalls,bool Dry,bool Frost)  // ↳ Definiert den Datensatz BedOutlook
{  // ↳ Beginn von BedOutlook
    public string Risk=>Stalls?"Wächst heute Nacht nicht":Frost?"Frost möglich":Dry?"Morgen zu trocken":Ready?"Erntereif":"Versorgt";  // ↳ Risk liefert je nach Stalls entweder "Wächst heute… oder Frost?"Frost…
}  // ↳ Ende von BedOutlook

public sealed partial class Valley  // ↳ Definiert die Klasse Valley
{  // ↳ Beginn von Valley
    public IReadOnlyList<BedOutlook> Outlook(){  // ↳ Definiert Outlook mit Rückgabetyp IReadOnlyList<BedOutlook>
        var list=new List<BedOutlook>();  // ↳ Initialisiert list mit ein neues Objekt vom Typ List<BedOutlook>
        bool rain=F.Forecast=="rain",snow=F.Forecast=="snow";  // ↳ Legt rain, snow vom Typ bool an
        foreach(var t in F.Tiles){  // ↳ Verarbeitet jedes t aus F.Tiles
            if(t.Crop==""||By(t.Id) is not {Owner:0,Grows:true} site)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls t.Crop==""||By(t.Id) is not {Owner:0…
            var sample=InspectPlant(t);  // ↳ Initialisiert sample mit InspectPlant(t)
            int goal=Planting.For(t).Water,wet=Game.Moisture(t);  // ↳ Legt goal, wet vom Typ int an
            bool grows=!t.Ready&&wet>=goal;  // ↳ Initialisiert grows mit !t.Ready&&wet>=goal
            decimal now=Game.ExactMoisture(t);  // ↳ Initialisiert now mit Game.ExactMoisture(t)
            // Same order as the night: consumption of a growing bed, then local evaporation.
            decimal night=Game.NightMoisture(t,now,grows,Nature.Climate>0?EvaporationLoss(t,sample):0);  // ↳ Initialisiert night mit Game.NightMoisture(t,now,grows,Nature…
            bool glass=site.Kind=="glass";  // ↳ Initialisiert glass mit site.Kind=="glass"
            decimal dawn=rain&&!glass?100:night;  // ↳ Initialisiert dawn mit je nach rain&&!glass entweder 100 oder night
            list.Add(new(t.Id,t.Crop,now,dawn,goal,glass,t.Ready,!t.Ready&&!grows,!t.Ready&&dawn<goal,  // ↳ Ergänzt new(t.Id,t.Crop,now,dawn,goal… in list
                snow&&!glass&&sample.Range.Low>-1));  // ↳ Übergibt snow&&!glass&&sample.Range.Low>-1
        }  // ↳ Ende von Schleife über F.Tiles
        return list;  // ↳ Liefert list
    }  // ↳ Ende von Outlook
}  // ↳ Ende von Valley

public sealed class SiteOutlook:IBloomAdapter  // ↳ Definiert die Klasse SiteOutlook mit IBloomAdapter
{  // ↳ Beginn von SiteOutlook
    public const string Key="climate.outlook";  // ↳ Initialisiert Key mit "climate.outlook"
    public static string Name(string kind)=>kind switch{  // ↳ Name liefert den passenden Fall für kind
        "water"=>"Heute noch gießen","harvest"=>"Vor dem Wetterwechsel ernten","frost"=>"Kälte beachten",  // ↳ Für "water" gilt "Heute noch gießen"
        "save"=>"Wasser sparen","wait"=>"Gießen nötig",_=>"Keine Vorsorge"};  // ↳ Für "save" gilt "Wasser sparen"
    public ActionSpec Spec {get;}=new(Key,"climate",Pulse.NewDay,Authority.Dispatch,  // ↳ Definiert die Eigenschaft Spec vom Typ ActionSpec
        "Eigene bepflanzte Beete, freie Hände für eine Pflegerunde","Wasser, Wege und Arbeitszeit",  // ↳ Übergibt "Eigene bepflanzte Beete, freie Hände für…
        "Vorsorge für Nacht und Morgen aus der Beetprognose wählen","Die Prognose gilt, solange niemand gießt und das Wetter hält",  // ↳ Übergibt "Vorsorge für Nacht und Morgen aus der…
        "Nachtregel des Wachstums, PlanMorning und StartMorning",["botany","resources","logistics","memory"],Priority:6){Own=true,  // ↳ Übergibt "Nachtregel des Wachstums, PlanMorning und…
        Brief="Du bist Gärtner und entscheidest, was heute für die Beete getan wird. Ziel: Kein Beet soll eine Nacht ohne Wachstum verlieren. Gießen hilft Beeten unter Bedarf sofort. Regen hilft erst morgen und nur im Freiland. Vor Regen oder Schnee reife Beete ernten."};  // ↳ Setzt Brief auf "Du bist Gärtner und entscheidest, was…
    // A round that can start now, or the reason why the needed round cannot.
    static (MorningRound? Plan,string Block) Round(Valley v,string kind,IReadOnlyList<BedOutlook> beds){  // ↳ Definiert Round mit Rückgabetyp (MorningRound? Plan,string Block)
        var ids=kind=="water"?beds.Where(b=>b.Stalls).Select(b=>b.Id).ToArray():  // ↳ Initialisiert ids mit je nach kind=="water" entweder beds.Where(b=>b… oder kind=="harvest"?b…
            kind=="harvest"?beds.Where(b=>b.Ready).Select(b=>b.Id).ToArray():[];  // ↳ Verknüpft die Teilausdrücke mit ==
        if(ids.Length==0)return (null,"");  // ↳ Liefert (null,""), falls ids.Length==0
        // Trial beds keep their controlled care and stay out of a precaution.
        var settings=kind=="water"?new CareSettings(CareWater.Bedarf,false):  // ↳ Initialisiert settings mit je nach kind=="water" entweder new CareSettings… oder new CareSettings…
            new CareSettings(CareWater.Aus,false,CareCompost.Aus,CareHarvest.Alles);  // ↳ Ergänzt den Wert für settings
        var plan=v.PlanMorning(settings,ids);  // ↳ Initialisiert plan mit v.PlanMorning(settings,ids)
        if(plan.Block!="")return (null,plan.Block);  // ↳ Liefert (null,plan.Block), falls plan.Block!=""
        if(plan.Overnight)return (null,"Die Runde wäre erst nach Mitternacht fertig.");  // ↳ Liefert (null,"Die Runde wäre erst nach…, falls plan.Overnight
        return plan.Beds.Any(b=>b.Active)?(plan,""):(null,"");  // ↳ Liefert je nach plan.Beds.Any(b=>b.Active… entweder (plan,"") oder (null,"")
    }  // ↳ Ende von Round
    static List<OptionNote> Choices(Valley v,IReadOnlyList<BedOutlook> beds){  // ↳ Definiert Choices mit Rückgabetyp List<OptionNote>
        var list=new List<OptionNote>();  // ↳ Initialisiert list mit ein neues Objekt vom Typ List<OptionNote>
        bool change=v.F.Forecast is "rain" or "snow";  // ↳ Initialisiert change mit v.F.Forecast is "rain" or "snow"
        var (pour,held)=Round(v,"water",beds);  // ↳ Setzt var (pour,held) auf Round(v,"water",beds)
        if(pour!=null)  // ↳ Ergänzt new("water",$"Heute noch gießen… in list, falls pour!=null
            list.Add(new("water",$"Heute noch gießen · {pour.Beds.Count(b=>b.Active)} Beete unter Bedarf · {Measures.Show(pour.Water,Unit.Litre)} · {pour.Minutes:0} Min.",Minutes:pour.Minutes,Metres:pour.Metres));  // ↳ Ergänzt new("water",$"Heute noch gießen… in list
        else if(held!="")list.Add(new("wait",$"Gießen nötig · derzeit nicht möglich · {(held.Length>72?held[..71]+"…":held)}"));  // ↳ Sonst gilt die Bedingung held!=""
        if(change&&Round(v,"harvest",beds).Plan is {} pick)  // ↳ Ergänzt new("harvest",$"Vor dem… in list, falls change&&Round(v,"harvest",beds).Plan is…
            list.Add(new("harvest",$"Vor dem Wetterwechsel ernten · {pick.Harvest} Stück von {pick.Beds.Count(b=>b.Active)} Beeten · {pick.Minutes:0} Min.",Minutes:pick.Minutes,Metres:pick.Metres));  // ↳ Ergänzt new("harvest",$"Vor dem… in list
        int frost=beds.Count(b=>b.Frost);  // ↳ Initialisiert frost mit beds.Count(b=>b.Frost)
        if(frost>0)list.Add(new("frost",$"Kälte beachten · {frost} Kulturen sind bei Schnee gefährdet"));  // ↳ Ergänzt new("frost",$"Kälte beachten ·… in list, falls frost>0
        int filled=beds.Count(b=>!b.Glass&&!b.Ready&&b.Dawn>=100&&b.Now<b.Goal);  // ↳ Initialisiert filled mit beds.Count(b=>!b.Glass&&!b.Ready&&b.Dawn>…
        // Doing nothing names its price, for the player and for a model alike.
        int stalls=beds.Count(b=>b.Stalls),dry=beds.Count(b=>b.Dry&&!b.Stalls);  // ↳ Legt stalls, dry vom Typ int an
        string cost=stalls==1?" · 1 Beet wächst heute Nacht nicht":stalls>1?$" · {stalls} Beete wachsen heute Nacht nicht":"";  // ↳ Initialisiert cost mit je nach stalls==1 entweder " · 1 Beet wächst… oder stalls>1?$" ·…
        if(filled>0)list.Add(new("save",$"Wasser sparen · Regen füllt morgen {(filled==1?"1 Freilandbeet":filled+" Freilandbeete")}{cost}"));  // ↳ Ergänzt new("save",$"Wasser sparen ·… in list, falls filled>0
        list.Add(new("calm",stalls>0?"Heute nichts unternehmen"+cost:  // ↳ Ergänzt new("calm",stalls>0?"Heute… in list
            dry>0?$"Heute nichts unternehmen · {(dry==1?"1 Beet ist":dry+" Beete sind")} morgen zu trocken":"Keine Vorsorge nötig"));  // ↳ Verknüpft die Teilausdrücke mit >
        return list;  // ↳ Liefert list
    }  // ↳ Ende von Choices
    public Snapshot Read(Valley v,Intention i){  // ↳ Definiert Read mit Rückgabetyp Snapshot
        if(i.Actor!=0)return Snapshot.Refuse("Kein Zugriff auf die Beetprognose.","Hofleitung erforderlich.");  // ↳ Liefert Snapshot.Refuse("Kein Zugriff auf die…, falls i.Actor!=0
        if(!v.Policy("botany").CanRead)return Snapshot.Refuse("Bloom Botany ist ausgeschaltet.","Unter Bloom Intelligence einschalten.");  // ↳ Liefert Snapshot.Refuse("Bloom Botany ist…, falls !v.Policy("botany").CanRead
        var beds=v.Outlook();  // ↳ Initialisiert beds mit v.Outlook()
        if(beds.Count==0)return Snapshot.Refuse("Kein bepflanztes Beet auf dem Hof.","Erst säen.");  // ↳ Liefert Snapshot.Refuse("Kein bepflanztes Beet auf…, falls beds.Count==0
        var options=Choices(v,beds);  // ↳ Initialisiert options mit Choices(v,beds)
        var w=v.S.Water;  // ↳ Initialisiert w mit v.S.Water
        string facts=$"{v.PublicWeather} · {Measures.Count(beds.Count,"Beet","Beete")} · {beds.Count(b=>b.Stalls)} unter Bedarf · {beds.Count(b=>b.Dry&&!b.Stalls)} morgen zu trocken · "+  // ↳ Lage für die Beetprognose, ein einzelnes Beet in der Einzahl.
            $"{beds.Count(b=>b.Ready)} erntereif · {beds.Count(b=>b.Glass)} unter Glas · Wasser {Measures.Show(w.Can+w.Well,Unit.Litre)}";  // ↳ Ergänzt den Wert für facts
        string seal=facts+"/"+string.Join("|",beds)+"/"+string.Join("|",options);  // ↳ Initialisiert seal mit facts+"/"+string.Join("|",beds)+"/"+string…
        return new(facts,"",seal,options,options[0].Id,"Die Prognose folgt der Nachtregel des Wachstums.","Vorsorge prüfen und bestätigen."){GardenFacts=facts};  // ↳ Liefert eine neue Instanz mit (facts,"",seal,options,options[0].Id,"Die…
    }  // ↳ Ende von Read
    public Result Check(Valley v,Intention i,OptionNote o)=>i.Actor==0?Yes("Vorsorge geprüft."):No("Hofleitung erforderlich.");  // ↳ Check liefert je nach i.Actor==0 entweder Yes("Vorsorge… oder No("Hofleitung…
    public Result Execute(Valley v,Intention i,OptionNote o){  // ↳ Definiert Execute mit Rückgabetyp Result
        if(o.Id=="wait")return No(Round(v,"water",v.Outlook()).Block is {Length:>0} why?why:"Die Lage hat sich geändert. Bitte neu prüfen.");  // ↳ Ruft No auf, falls o.Id=="wait"
        if(o.Id is not ("water" or "harvest"))return Yes(o.Label+". Kein Auftrag nötig.");  // ↳ Ruft Yes auf, falls o.Id is not ("water" or "harvest")
        if(!v.Policy("logistics").CanOrder)return No("Bloom Logistics erlaubt keine Aufträge.");  // ↳ Meldet die Ablehnung „Bloom Logistics erlaubt keine Aufträge.“, falls !v.Policy("logistics").CanOrder
        return Round(v,o.Id,v.Outlook()).Plan is {} plan?v.StartMorning(plan):No("Die Runde hat sich geändert. Bitte neu prüfen.");  // ↳ Liefert je nach Round(v,o.Id,v.Outlook())… entweder v.StartMorning… oder No("Die Runde hat…
    }  // ↳ Ende von Execute
}  // ↳ Ende von SiteOutlook
