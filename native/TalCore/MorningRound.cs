using Bloom;  // ↳ Importiert Bloom
using System.Text.Json.Serialization;  // ↳ Importiert System.Text.Json.Serialization
using static Bloom.Result;  // ↳ Importiert Bloom.Result

namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public enum CareWater { Bedarf, Auffüllen, Aus }  // ↳ Definiert die Aufzählung CareWater
public enum CareCompost { Aus, Mangel, Alle }  // ↳ Definiert die Aufzählung CareCompost
public enum CareHarvest { Stehenlassen, HülsenSchonen, Alles }  // ↳ Definiert die Aufzählung CareHarvest

public sealed record CareSettings(CareWater Water=CareWater.Bedarf,bool Weed=true,  // ↳ Definiert den Datensatz CareSettings
    CareCompost Compost=CareCompost.Aus,CareHarvest Harvest=CareHarvest.Stehenlassen,  // ↳ Übernimmt Compost vom Typ CareCompost
    decimal Keep=0,bool IncludeTrials=false)  // ↳ Übernimmt Keep vom Typ decimal
{  // ↳ Beginn von CareSettings
    [JsonIgnore] public bool Valid=>Enum.IsDefined(Water)&&Enum.IsDefined(Compost)&&  // ↳ Valid liefert Enum.IsDefined(Water)&&Enum.IsDefined…
        Enum.IsDefined(Harvest)&&Measures.Fits(Keep,Unit.Litre,0,84);  // ↳ Ruft Enum.IsDefined mit Harvest auf
}  // ↳ Ende von CareSettings

public sealed record BedCare(int Id,string Crop,int Age,decimal Moisture,int Grade,bool Ready,  // ↳ Definiert den Datensatz BedCare
    decimal Need,decimal Litres,bool Weed,bool Feed,int Picked,string Note,bool Skipped,bool Trial)  // ↳ Übernimmt Need vom Typ decimal
{  // ↳ Beginn von BedCare
    public bool WaterPending {get;init;}  // ↳ Kennzeichnet offene Gießziele ausschließlich bei zu wenig frei verfügbarem Wasser.
    public bool Omitted=>Skipped||Trial;  // ↳ Omitted liefert Skipped||Trial
    public bool Active=>Litres>0||Weed||Feed||Picked>0;  // ↳ Active liefert Litres>0||Weed||Feed||Picked>0
}  // ↳ Ende von BedCare

// A quote belongs to one frozen view of one farm. Neither an unconfirmed plan
// nor a preview path is ever placed in the save. Only ordinary jobs are issued.
public sealed class WaterArea{  // ↳ Ein noch nicht erteilter Gießauftrag auf der direkt gezogenen Fläche.
    internal readonly Valley Owner;  // ↳ Ein Entwurf ist niemals auf einen anderen Spielstand übertragbar.
    internal readonly Cell Start,End;  // ↳ Die ursprüngliche Markierung vor dem Start erneut auflösen.
    internal readonly WayMap Roads;  // ↳ Nach einer Änderung des Geländes die Wege erneut prüfen lassen.
    internal readonly int Day;  // ↳ Eine neue Tagesfüllung benötigt eine neue Entscheidung.
    internal readonly double Time;  // ↳ Die Planung hält die Spielzeit an.
    public int Target {get;}  // ↳ Im Werkzeug gewählte Zielfeuchte.
    public decimal? Dose {get;}  // ↳ Liter je Beet, bei null gilt das gewählte Prozentziel.
    public decimal Supply {get;}  // ↳ Brunnen und Kanne vor der ersten Entnahme.
    public decimal Keep {get;}  // ↳ Gemerkte Rücklage des Hofes.
    public decimal Trough {get;}  // ↳ Wasser, das den Tränken der Offenställe für die Nacht fehlt (BP-052.02).
    public decimal Planned {get;}  // ↳ Bereits vorgemerkte Gaben gehören weiter zum bisherigen Auftrag.
    public decimal Available=>Math.Max(0,Supply-Keep-Trough-Planned);  // ↳ Erst Rücklage, Tränkenwasser und den offenen Bedarf der bisherigen Ziele abziehen.
    public IReadOnlyList<(TaskOrder Job,decimal Litres)> Goals {get;}  // ↳ Alle tatsächlich möglichen Ziele mit ihrer vollen gewählten Gabe.
    public IReadOnlyList<GardenStop> Stops {get;}  // ↳ Nur die vollständigen Gaben mit realem Weg zum Brunnen.
    public string Block {get;}  // ↳ Erklärt einen nicht ausführbaren Vorschlag.
    internal WaterArea(Valley v,Cell start,Cell end,int target,decimal? dose,List<(TaskOrder Job,decimal Litres)> goals,IReadOnlyList<GardenStop>? stops,decimal planned=0){  // ↳ Keine Reservierung vor dem Bestätigen.
        Owner=v;Start=start;End=end;Roads=v.Map;Day=v.F.Day;Time=v.F.Minutes;Target=target;Dose=dose;  // ↳ An Standort, Hof und Werkzeugwahl binden.
        Supply=v.S.Water.Can+v.S.Water.Well;Keep=v.MorningSettings.Keep;Trough=v.TroughNeed;Goals=goals.AsReadOnly();Stops=stops??[];  // ↳ Die Auswahl wird nicht im Hof gespeichert.
        Planned=planned;  // ↳ Nur der offene Anteil bereits erteilter Gaben wird bei der Auswahl berücksichtigt.
        if(v.Player.Jobs.Count!=0){Block="Erst Auftrag beenden oder abbrechen.";return;}  // ↳ Die bisherige Liste niemals durch eine neue Teilmenge ersetzen.
        bool trough=Trough>0&&goals.Count>0&&Supply-Keep-Planned>=goals.Min(g=>g.Litres);  // ↳ Ohne das Tränkenwasser passte wenigstens eine ganze Gabe.
        Block=stops==null?"Weg zum Beet oder Brunnen versperrt.":Stops.Count==0?(trough?Valley.TroughFirst+".":"Keine ganze Gabe möglich."):  // ↳ Die bisherige Rücklage nicht still reduzieren, die Tränke als Grund nennen.
            Stops.Any(s=>s.Missing>0)?"Wasser reicht nicht aus.":Time+Stops.Sum(s=>s.Minutes)>=1440?"Die Runde reicht bis morgen.":"";  // ↳ Keine Folge über den Wechsel der Tagesfüllung versprechen.
    }  // ↳ Ende des angezeigten Entwurfs.
}  // ↳ Die gesicherte Auftragsliste bleibt bis zur Freigabe leer.
public sealed class MorningRound  // ↳ Definiert die Klasse MorningRound
{  // ↳ Beginn von MorningRound
    internal Valley Owner {get;}  // ↳ Definiert die Eigenschaft Owner vom Typ Valley
    public bool BelongsTo(Valley v)=>Owner==v;  // ↳ BelongsTo liefert Owner==v
    internal WayMap Roads {get;}  // ↳ Definiert die Eigenschaft Roads vom Typ WayMap
    internal int Day {get;}  // ↳ Definiert die Eigenschaft Day vom Typ int
    internal double Start {get;}  // ↳ Definiert die Eigenschaft Start vom Typ double
    public CareSettings Settings {get;}  // ↳ Definiert die Eigenschaft Settings vom Typ CareSettings
    public IReadOnlyList<BedCare> Beds {get;}  // ↳ Definiert die Eigenschaft Beds vom Typ IReadOnlyList<BedCare>
    public IReadOnlyList<GardenStop> Stops {get;}  // ↳ Definiert die Eigenschaft Stops vom Typ IReadOnlyList<GardenStop>
    public string Block {get;}  // ↳ Definiert die Eigenschaft Block vom Typ string
    public decimal Supply {get;}  // ↳ Definiert die Eigenschaft Supply vom Typ decimal
    public decimal Trough {get;}  // ↳ Wasser, das die Runde für die Tränken der Offenställe im Brunnen lässt (BP-052.02).
    public int Bags {get;}  // ↳ Definiert die Eigenschaft Bags vom Typ int
    public int Space {get;}  // ↳ Definiert die Eigenschaft Space vom Typ int
    public decimal Water {get;}  // ↳ Definiert die Eigenschaft Water vom Typ decimal
    public int Compost {get;}  // ↳ Definiert die Eigenschaft Compost vom Typ int
    public int Harvest {get;}  // ↳ Definiert die Eigenschaft Harvest vom Typ int
    public int Trips {get;}  // ↳ Definiert die Eigenschaft Trips vom Typ int
    public int Refill {get;}  // ↳ Definiert die Eigenschaft Refill vom Typ int
    public int Hosed {get;}  // ↳ Davon am Beet aus dem Schlauch gefüllt (BP-042.09).
    public double Minutes {get;}  // ↳ Definiert die Eigenschaft Minutes vom Typ double
    public double Metres {get;}  // ↳ Definiert die Eigenschaft Metres vom Typ double
    public bool Overnight=>Start+Minutes>=1440;  // ↳ Overnight liefert Start+Minutes>=1440

    internal MorningRound(Valley v,CareSettings settings,List<BedCare> beds,  // ↳ Initialisiert eine Instanz von MorningRound
        IReadOnlyList<GardenStop> stops,string block){  // ↳ Übernimmt stops vom Typ IReadOnlyList<GardenStop>
        Owner=v;Roads=v.Map;Day=v.F.Day;Start=v.F.Minutes;Settings=settings;  // ↳ Setzt Owner auf v
        Beds=beds.AsReadOnly();Stops=stops;Block=block;  // ↳ Setzt Beds auf beds.AsReadOnly()
        Supply=v.S.Water.Can+v.S.Water.Well;Trough=v.TroughNeed;  // ↳ Vorrat in Kanne und Brunnen und das Wasser, das den Tränken für die Nacht fehlt.
        Bags=v.F.Items["compost"];Space=v.Capacity-v.Stock;  // ↳ Setzt Bags auf v.F.Items["compost"]
        Water=stops.Sum(s=>s.Applied);Compost=beds.Count(b=>b.Feed);  // ↳ Setzt Water auf die Summe für stops
        Harvest=stops.Sum(s=>s.Unloaded);Trips=stops.Sum(s=>s.Drops);  // ↳ Setzt Harvest auf die Summe für stops
        Refill=stops.Sum(s=>s.Refills);Hosed=stops.Sum(s=>s.Hosed);  // ↳ Zählt alle Füllungen und die am Schlauch.
        Minutes=stops.Sum(s=>s.Minutes);Metres=stops.Sum(s=>s.Metres);  // ↳ Setzt Minutes auf die Summe für stops
    }  // ↳ Ende von MorningRound
}  // ↳ Ende von MorningRound

public sealed partial class Valley  // ↳ Definiert die Klasse Valley
{  // ↳ Beginn von Valley
    // Mira can finish her own delivery while the player tends a bed.
    public bool CanPlanMorning=>Player.Jobs.Count==0&&Player.Next==null&&Trip?.Actor!=0;  // ↳ CanPlanMorning liefert Player.Jobs.Count==0&&Player.Next=…
    public CareSettings MorningSettings=>Diary.Morning??new();  // ↳ MorningSettings liefert Diary.Morning oder ersatzweise new()

    public Result SaveMorningSettings(CareSettings? settings){  // ↳ Definiert SaveMorningSettings mit Rückgabetyp Result
        if(settings is {Valid:false})return No("Bitte die Wasserrücklage und die Auswahl prüfen.");  // ↳ Meldet die Ablehnung „Bitte die Wasserrücklage und die Auswahl prüfen.“, falls settings is {Valid:false}
        Diary.Morning=settings;Revision++;  // ↳ Setzt Diary.Morning auf settings
        return Yes(settings==null?"Morgenrunde auf Standard gesetzt.":"Auswahl für diesen Hof gemerkt. Du startest jede Runde selbst.");  // ↳ Ruft Yes auf
    }  // ↳ Ende von SaveMorningSettings

    // Only the next growth step matters. Compost cannot reverse a harvest
    // that has already happened, and is never spent on a fallow plot here.
    bool ShortOfNutrients(Tile t){  // ↳ Definiert ShortOfNutrients mit Rückgabetyp bool
        if(!F.Options.Nutrients)return false;  // ↳ Liefert false, falls !F.Options.Nutrients
        var p=Planting.For(t);  // ↳ Initialisiert p mit Planting.For(t)
        return t.Soil.Deficit||t.Soil.N<p.N||t.Soil.P<p.P||t.Soil.K<p.K;  // ↳ Liefert t.Soil.Deficit||t.Soil.N<p.N||t.Soil.P<p…
    }  // ↳ Ende von ShortOfNutrients

    // Cover as many full minima as possible. Optional reserve watering only
    // shares what remains AFTER the minimum for all selected beds is set aside.
    Dictionary<int,decimal> Distribute(List<BedCare> beds,CareWater mode,decimal available,Dictionary<int,string> blocked){  // ↳ Berücksichtigt beim Verteilen die zuvor ermittelten Belegungen.
        Dictionary<int,decimal> doses=[];  // ↳ Initialisiert doses mit []
        if(mode==CareWater.Aus)return doses;  // ↳ Liefert doses, falls mode==CareWater.Aus
        foreach(var b in beds.Where(b=>b.Need>0&&!b.Omitted&&!blocked.ContainsKey(b.Id)).OrderBy(b=>b.Need)){  // ↳ Nur frei zugängliche Beete mit verfügbarer Kanne nehmen an der Verteilung teil.
            if(b.Need>available)break;  // ↳ Verlässt den aktuellen Fall oder die Schleife, falls b.Need>available
            doses.Add(b.Id,b.Need);available-=b.Need;  // ↳ Ergänzt b.Id in doses
        }  // ↳ Ende von Schleife über beds.Where(b=>b.Need>0&&!b…
        if(mode==CareWater.Auffüllen){  // ↳ Führt den Zweig aus, wenn mode==CareWater.Auffüllen
            foreach(var b in beds){  // ↳ Verarbeitet jedes b aus beds
                if(available==0)break;  // ↳ Verlässt den aktuellen Fall oder die Schleife, falls available==0
                if(!doses.TryGetValue(b.Id,out var planned))continue;  // ↳ Wechselt zum nächsten Durchlauf, falls !doses.TryGetValue(b.Id,out var planned)
                decimal extra=Math.Min(Math.Max(0,decimal.Ceiling((100-b.Moisture)*Decimals.From(F.Find(b.Id)!.SquareMetres)*2.5m)/100m-planned),available);  // ↳ Initialisiert extra mit den kleineren Wert aus (Math.Max(0,decimal.Ceiling((100-b…
                doses[b.Id]+=extra;available-=extra;  // ↳ Ergänzt doses[b.Id] um extra
            }  // ↳ Ende von Schleife über beds
        }  // ↳ Ende von Bedingung mode==CareWater.Auffüllen
        return doses;  // ↳ Liefert doses
    }  // ↳ Ende von Distribute

    public WaterArea? PlanWaterArea(Cell start,Cell end,int target,decimal? dose){  // ↳ Bei einer knappen Flächengabe zuerst die vollständigen Ziele zeigen.
        if(start==end||!start.Inside||!end.Inside||target is <0 or >100||!Irrigation.ValidDose(dose))return null;  // ↳ Ein laufender Schritt ist kein Beleg für ausreichend Wasser.
        var sites=AreaSites("water",Math.Min(start.X,end.X),Math.Max(start.X,end.X),Math.Min(start.Z,end.Z),Math.Max(start.Z,end.Z)).ToArray();  // ↳ Die Zugrichtung ist unerheblich.
        if(sites.Length<2)return null;  // ↳ Ein großes Beet allein ist kein Sammelauftrag.
        List<TaskOrder> draft=[];List<(TaskOrder Job,decimal Litres)> goals=[];  // ↳ Die regulären Auftragssperren prüfen, ohne Wasser oder Wege zu buchen.
        var pending=Player.Jobs.Where(j=>j.Tool is "water" or "roots").Select(j=>j.Id).ToHashSet();  // ↳ Bei erneutem Ziehen die bereits erteilten Ziele nur in der bisherigen Liste abrechnen.
        foreach(var site in sites){  // ↳ Nasse, leere oder belegte Ziele belasten den Vorrat nicht.
            if(pending.Contains(site.Id))continue;  // ↳ Die Geste ändert auch bei anderer Dosis keine bestehende Vormerkung.
            if(!StageTask(draft,"water",site.At,"",0,dose==null?target:100,dose).Ok)continue;  // ↳ Bäume behalten ihre eigene Wurzelgabe.
            var job=draft[^1];goals.Add((job,WaterRequired(job)));  // ↳ Bei gewählten Litern auch die Sättigung des Bodens beachten.
        }  // ↳ Jedes Ziel genau einmal behandeln.
        decimal planned=Player.Jobs.Sum(WaterRequired);  // ↳ Bereits erledigte Gaben sind im aktuellen Vorrat abgezogen, Teilgaben zählen nur mit ihrem Rest.
        decimal free=Math.Max(0,S.Water.Can+S.Water.Well-MorningSettings.Keep-TroughNeed-planned);  // ↳ Rücklage, Tränkenwasser und laufende Gießrunde teilen sich denselben Vorrat.
        if(goals.Sum(g=>g.Litres)<=free)return null;  // ↳ Bei genügend Wasser direkt weiterarbeiten.
        if(Player.Jobs.Count!=0)return new(this,start,end,target,dose,goals,null,planned);  // ↳ Eine knappe Anschlussauswahl anzeigen, ohne weitere Gaben automatisch anzuhängen.
        draft.Clear();  // ↳ Die vormerkbare Teilmenge neu aufbauen.
        foreach(var goal in goals.OrderBy(g=>g.Litres)){  // ↳ Kleinere vollständige Gaben zuerst, bei Gleichstand in Flächenreihenfolge.
            if(goal.Litres>free)break;  // ↳ Kein halb versorgtes letztes Ziel vormerken.
            draft.Add(goal.Job);free-=goal.Litres;  // ↳ Die Dosis des Gießwerkzeugs unverändert lassen.
        }  // ↳ Nur vollständig finanzierte Gaben zur Wegeprüfung geben.
        return new(this,start,end,target,dose,goals,GardenRun.Preview(this,draft,finishStep:true));  // ↳ Nach Abbruch den restlichen Schritt einmal vor dem neuen Weg einrechnen.
    }  // ↳ Ende der Flächenvorschau.
    public Result StartWaterArea(WaterArea offer){  // ↳ Erst diese Freigabe gibt die Aufträge an die Spielfigur.
        if(offer.Block!="")return No(offer.Block);  // ↳ Einen gesperrten Vorschlag auch bei direktem Aufruf ablehnen.
        if(offer.Owner!=this||offer.Roads!=Map||offer.Day!=F.Day||offer.Time!=F.Minutes||  // ↳ Hofwechsel, Zeitfortschritt und veränderte Wege abfangen.
           PlanWaterArea(offer.Start,offer.End,offer.Target,offer.Dose) is not {} live||live.Block!=""||  // ↳ Vor der Ausführung den realen Bedarf neu ermitteln.
           live.Supply!=offer.Supply||live.Keep!=offer.Keep||live.Trough!=offer.Trough||!live.Goals.SequenceEqual(offer.Goals)||  // ↳ Auch nachträglich entfallene oder belegte Ziele erfordern eine neue Auswahl.
           !live.Stops.Select(s=>(s.Job,s.Draw,s.Applied,s.Minutes)).SequenceEqual(offer.Stops.Select(s=>(s.Job,s.Draw,s.Applied,s.Minutes))))  // ↳ Brunnenstopps und Einzelgaben müssen weiterhin passen.
            return No("Auswahl geändert. Ziehe die Fläche erneut.");  // ↳ Bei einer Abweichung keine anderen Aufträge ersetzen.
        SetGardenRoute(live.Stops.Select(s=>s.Job).ToList());  // ↳ Bestehende Ausführung mit Abbruch, Wiederaufnahme und Mengenbuchung verwenden.
        return Yes($"Gießen · {live.Stops.Count} von {live.Goals.Count} Zielen vorgemerkt.");  // ↳ Die restlichen Ziele bleiben bewusst offen.
    }  // ↳ Ende der Bestätigung.
    public MorningRound PlanMorning(CareSettings settings,IEnumerable<int>? selection=null,  // ↳ Definiert PlanMorning mit Rückgabetyp MorningRound
        IEnumerable<int>? skip=null){  // ↳ Übernimmt skip vom Typ IEnumerable<int>?
        MorningRound Blocked(string why)=>new(this,settings,[],[],why);  // ↳ Definiert die lokale Funktion Blocked
        if(!settings.Valid)return Blocked("Einstellungen oder Wasserrücklage ungültig.");  // ↳ Liefert Blocked("Einstellungen oder Wasserrücklage…, falls !settings.Valid
        if(!CanPlanMorning)  // ↳ Liefert Blocked("Schließe deinen laufenden Auftrag…, falls !CanPlanMorning
            return Blocked("Schließe deinen laufenden Auftrag zuerst ab.");  // ↳ Liefert Blocked("Schließe deinen laufenden Auftrag…
        var ids=selection?.ToHashSet();  // ↳ Initialisiert ids mit selection?.ToHashSet()
        var omitted=skip?.ToHashSet()??[];  // ↳ Initialisiert omitted mit skip?.ToHashSet() oder ersatzweise []
        var plots=S.Sites.Where(s=>s.Grows&&s.Owner==0&&(ids==null||ids.Contains(s.Id)))  // ↳ Initialisiert plots mit S.Sites.Where(s=>s.Grows&&s.Owner==0&&(ids…
            .ToDictionary(s=>s.Id);  // ↳ Ergänzt die Argumente von S.Sites.Where(s=>s.Grows&&s…
        if(ids!=null&&plots.Count!=ids.Count||!omitted.IsSubsetOf(plots.Keys))  // ↳ Liefert Blocked("Die Beetauswahl hat sich geändert…, falls ids!=null&&plots.Count!=ids…
            return Blocked("Die Beetauswahl hat sich geändert. Wähle die Fläche erneut.");  // ↳ Liefert Blocked("Die Beetauswahl hat sich geändert…
        if(plots.Count==0)return Blocked("Wähle eigene Beete oder lege ein Beet an.");  // ↳ Liefert Blocked("Wähle eigene Beete oder lege ein…, falls plots.Count==0
        var tiles=F.Tiles.Where(t=>plots.ContainsKey(t.Id)).ToDictionary(t=>t.Id);  // ↳ Initialisiert tiles mit F.Tiles.Where(t=>plots.ContainsKey(t.Id))…
        var protectedIds=new HashSet<int>();  // ↳ Initialisiert protectedIds mit ein neues Objekt vom Typ HashSet<int>
        if(!settings.IncludeTrials&&Diary.Trials is {} book){  // ↳ Führt den Zweig aus, wenn !settings.IncludeTrials&&Diary.Trials is…
            foreach(var trial in book.Runs.Where(t=>t.Running)){  // ↳ Verarbeitet jedes trial aus book.Runs.Where(t=>t.Running)
                if(trial.A.Harvest==null)protectedIds.Add(trial.A.Id);  // ↳ Ergänzt trial.A.Id in protectedIds, falls trial.A.Harvest==null
                if(trial.B.Harvest==null)protectedIds.Add(trial.B.Id);  // ↳ Ergänzt trial.B.Id in protectedIds, falls trial.B.Harvest==null
            }  // ↳ Ende von Schleife über book.Runs.Where(t=>t.Running…
        }  // ↳ Ende von Bedingung !settings.IncludeTrials&&Diary…
        Dictionary<int,string> waterBlocks=[];  // ↳ Hält nur die Sperrgründe dieser Vorschau fest, ohne einen Auftrag zu reservieren.
        List<BedCare> beds=[];  // ↳ Initialisiert beds mit []
        var ordered=plots.Values.GroupBy(p=>p.At.Z).OrderBy(row=>row.Key)  // ↳ Initialisiert ordered mit plots.Values.GroupBy(p=>p.At.Z).OrderBy…
            .SelectMany((row,i)=>row.OrderBy(p=>i%2==0?p.At.X:-p.At.X));  // ↳ Ergänzt die Argumente von plots.Values.GroupBy(p=>p.At…
        foreach(var plot in ordered){  // ↳ Verarbeitet jedes plot aus ordered
            var t=tiles[plot.Id];  // ↳ Initialisiert t mit tiles[plot.Id]
            string note=omitted.Contains(t.Id)?"Manuell ausgelassen":  // ↳ Initialisiert note mit je nach omitted.Contains(t.Id) entweder "Manuell… oder protectedIds…
                protectedIds.Contains(t.Id)?"Laufender Beetvergleich":t.Crop==""?"Frei für die Aussaat":"";  // ↳ Sucht t.Id in protectedIds
            decimal need=S.Water.Required(t,null,0);  // ↳ Der Wasserbedarf bleibt auch bei belegtem Beet sichtbar.
            if(need>0&&note==""&&settings.Water!=CareWater.Aus&&StaffClaim("water",plot,Player.Jobs) is {} block)  // ↳ Prüft Beet und Kanne einmal je ausgewähltem Ziel mit der Regel für Einzelaufträge.
                waterBlocks.Add(t.Id,block);  // ↳ Verwendet dieselbe Begründung für Zuteilung und Beethinweis.
            beds.Add(new(t.Id,t.Crop,t.Age,Game.ExactMoisture(t),t.Crop==""?0:Game.Grade(t),t.Ready,  // ↳ Ergänzt new(t.Id,t.Crop,t.Age,Game… in beds
                need,0,false,false,0,note,omitted.Contains(t.Id),protectedIds.Contains(t.Id)));  // ↳ Nimmt zunächst den Bedarf ohne eine zugesagte Wassermenge auf.
        }  // ↳ Ende von Schleife über ordered
        // Wie Gießschichten und Feuchteregeln lässt die Runde das Wasser, das den Tränken der Offenställe für die Nacht
        // fehlt, zusätzlich zur Rücklage im Brunnen (BP-052.02). Bis zum 22.12. verteilte sie den ganzen Vorrat über der
        // Rücklage, ein Klick auf „Runde starten“ oder der Pflegeweg der Tagesplanung ließ die Tiere so ohne Wasser.
        decimal free=Math.Max(0,S.Water.Well+S.Water.Can-settings.Keep);int trough=TroughNeed;  // ↳ Wasser über der Rücklage und Bedarf der Tränken.
        var doses=Distribute(beds,settings.Water,Math.Max(0,free-trough),waterBlocks);  // ↳ Verteilt nur den freien Vorrat auf mögliche Gießziele.
        var spared=trough>0?Distribute(beds,settings.Water,free,waterBlocks):doses;  // ↳ Was ohne die Tränke gegossen würde, nur für den Grund am Beet.
        List<TaskOrder> jobs=[];  // ↳ Initialisiert jobs mit []
        int bags=F.Items["compost"],space=Capacity-Stock;  // ↳ Legt bags, space vom Typ int an
        // Visit each growing plant once. Harvest last so the basket can stay
        // loaded between consecutive harvests. Routes include actual returns.
        foreach(int i in Enumerable.Range(0,beds.Count).OrderBy(i=>beds[i].Ready)){  // ↳ Verarbeitet jedes i aus Enumerable.Range(0,beds.Count).OrderBy(i…
            var b=beds[i];var tile=tiles[b.Id];  // ↳ Initialisiert b mit beds[i]
            if(b.Omitted||b.Crop=="")continue;  // ↳ Wechselt zum nächsten Durchlauf, falls b.Omitted||b.Crop==""
            List<string> notes=[];  // ↳ Initialisiert notes mit []
            bool Add(string action,decimal? dose=null){  // ↳ Definiert die lokale Funktion Add
                var r=StageTask(jobs,action,plots[b.Id].At,"",0,100,dose);  // ↳ Initialisiert r mit StageTask(jobs,action,plots[b.Id].At,"",0…
                if(!r.Ok&&!notes.Contains(r.Message))notes.Add(r.Message);  // ↳ Ergänzt r.Message in notes, falls !r.Ok&&!notes.Contains(r.Message)
                return r.Ok;  // ↳ Liefert r.Ok
            }  // ↳ Ende von Add
            if(b.Ready){  // ↳ Führt den Zweig aus, wenn b.Ready
                var harvest=HarvestInfo(tile);  // ↳ Wertet jede Mutterpflanze auch beim erneuten Prüfen der Runde aus.
                int yield=harvest.Units;  // ↳ Der verfügbare Platz richtet sich nach der tatsächlichen Ernte.
                if(harvest.Crossed)notes.Add(harvest.Reason);  // ↳ Die Sammelrunde darf keine Kreuzung verwerfen.
                else if(settings.Harvest==CareHarvest.Stehenlassen)notes.Add("Ernte ausgeschaltet");  // ↳ Beachtet die Pflegeeinstellung für die übrigen Pflanzen.
                else if(settings.Harvest==CareHarvest.HülsenSchonen&&SeedCrop(b.Crop))  // ↳ Sonst gilt die Bedingung settings.Harvest==CareHarvest…
                    notes.Add(SeedReady(tile)?"Für eigene Saat bereit":"Bleibt für eigene Saat stehen");  // ↳ Ergänzt SeedReady(tile)?"Für eigene Saat… in notes
                else if(Picking(tile)>LoadLimit)notes.Add($"Korb zu klein für {yield} Stück");  // ↳ Sonst gilt die Bedingung Picking(tile)>LoadLimit
                else if(yield>space)notes.Add($"Lager braucht {yield} freie Plätze");  // ↳ Sonst gilt die Bedingung yield>space
                else if(Add("harvest")){space-=yield;b=b with{Picked=yield};}  // ↳ Sonst gilt die Bedingung Add("harvest")
            }else{  // ↳ Ende von Bedingung b.Ready
                if(b.Need>0){  // ↳ Führt den Zweig aus, wenn b.Need>0
                    decimal dose=doses.GetValueOrDefault(b.Id);  // ↳ Initialisiert dose mit doses.GetValueOrDefault(b.Id)
                    if(settings.Water==CareWater.Aus)notes.Add("Gießen ausgeschaltet");  // ↳ Ergänzt "Gießen ausgeschaltet" in notes, falls settings.Water==CareWater.Aus
                    else if(dose==0){  // ↳ Trennt gesperrte Ziele vom tatsächlich ungedeckten Bedarf.
                        if(waterBlocks.TryGetValue(b.Id,out var reason))notes.Add(reason);  // ↳ Übernimmt die Belegung aus der Vorprüfung.
                        else{  // ↳ Das Beet ist frei, aber die kleinste volle Gabe passt nicht mehr ins Budget.
                            b=b with{WaterPending=true};  // ↳ Behält das offene Ziel für die Teilmengenauswahl bei.
                            notes.Add(spared.ContainsKey(b.Id)?TroughFirst:"Wasser nach Rücklage zu knapp");  // ↳ Begründet die fehlende Gabe im Beetdetail, die Tränke, wenn nur sie das Beet aufhält.
                        }  // ↳ Ende der Mengenprüfung.
                    }  // ↳ Ende der Prüfung ohne Gießgabe.
                    else if(Add("water",settings.Water==CareWater.Bedarf?0:dose))b=b with{Litres=dose};  // ↳ Sonst gilt die Bedingung Add("water",settings.Water==CareWater…
                }  // ↳ Ende von Bedingung b.Need>0
                if(tile.Weed&&settings.Weed&&Add("weed"))b=b with{Weed=true};  // ↳ Setzt b auf eine Kopie von b mit angepassten Werten, falls tile.Weed&&settings.Weed&&Add("weed")
                bool shortfall=ShortOfNutrients(tile);  // ↳ Initialisiert shortfall mit ShortOfNutrients(tile)
                if(!tile.Feed&&(settings.Compost==CareCompost.Alle||settings.Compost==CareCompost.Mangel&&shortfall)){  // ↳ Führt den Zweig aus, wenn !tile.Feed&&(settings.Compost=…
                    if(bags==0)notes.Add("Kompost fehlt");  // ↳ Ergänzt "Kompost fehlt" in notes, falls bags==0
                    else if(Add("feed")){bags--;b=b with{Feed=true};}  // ↳ Sonst gilt die Bedingung Add("feed")
                }else if(shortfall&&!tile.Feed)notes.Add("Nährstoffmangel · Kompost prüfen");  // ↳ Ende von Bedingung !tile.Feed&&(settings.Compost=…
            }  // ↳ Ende von Alternativzweig
            beds[i]=b with{Note=string.Join(" · ",notes)};  // ↳ Setzt beds[i] auf eine Kopie von b mit angepassten Werten
        }  // ↳ Ende von Schleife über Enumerable.Range(0,beds…
        var stops=GardenRun.Preview(this,jobs);  // ↳ Initialisiert stops mit GardenRun.Preview(this,jobs)
        if(stops==null)return Blocked("Weg zum Beet, Brunnen oder Haus versperrt. Prüfe die Zugänge.");  // ↳ Liefert Blocked("Weg zum Beet, Brunnen oder Haus…, falls stops==null
        if(stops.Any(s=>s.Missing>0||s.LeftStanding>0)||stops.Sum(s=>s.Applied)!=beds.Sum(b=>b.Litres))  // ↳ Liefert Blocked("Aufteilung nicht ausführbar.…, falls stops.Any(s=>s.Missing>0||s…
            return Blocked("Aufteilung nicht ausführbar. Bitte die Vorräte prüfen.");  // ↳ Liefert Blocked("Aufteilung nicht ausführbar.…
        return new(this,settings,beds,stops,jobs.Count==0?"Keine passenden Arbeiten in dieser Auswahl.":"");  // ↳ Liefert eine neue Instanz mit (this,settings,beds,stops,jobs.Count=…
    }  // ↳ Ende von PlanMorning

    public Result StartMorning(MorningRound plan)=>StartCareRoute(plan,null);  // ↳ Handpflege und andere Einstiege behalten ihre bisherige Bedarfssteuerung.
    internal Result StartCareRoute(MorningRound plan,CareRouteLimits? limits){  // ↳ Nur der Pflegeweg der Tagesplanung besitzt eine eigene Grenze.
        const string changed="Die Runde hat sich geändert. Bitte neu prüfen.";  // ↳ Initialisiert changed mit "Die Runde hat sich geändert. Bitte neu…
        if(plan.Block!="")return No(plan.Block);  // ↳ Ruft No mit plan.Block auf, falls plan.Block!=""
        if(plan.Owner!=this||plan.Roads!=Map||plan.Day!=F.Day||plan.Start!=F.Minutes)return No(changed);  // ↳ Ruft No mit changed auf, falls plan.Owner!=this||plan.Roads!=Map||plan…
        var live=PlanMorning(plan.Settings,plan.Beds.Select(b=>b.Id),plan.Beds.Where(b=>b.Skipped).Select(b=>b.Id));  // ↳ Initialisiert live mit PlanMorning(plan.Settings,plan.Beds.Select…
        if(live.Block!=""||live.Supply!=plan.Supply||live.Trough!=plan.Trough||live.Bags!=plan.Bags||live.Space!=plan.Space||  // ↳ Ruft No mit changed auf, falls live.Block!=""||live.Supply!=plan…
           !live.Beds.SequenceEqual(plan.Beds)||live.Minutes!=plan.Minutes||  // ↳ Ergänzt die Bedingung live.Block!=""||live.Supply!=plan…
           !live.Stops.Select(s=>s.Job).SequenceEqual(plan.Stops.Select(s=>s.Job)))return No(changed);  // ↳ Ergänzt die Bedingung live.Block!=""||live.Supply!=plan…
        if(limits!=null&&!limits.Allows(live))return No("Pflegegrenzen überschritten. Bitte neu planen.");  // ↳ Die gesamte frische Vorschau vor der ersten Auftragserteilung prüfen.
        SetGardenRoute(live.Stops.Select(s=>limits?.Water!=null&&s.Job is {Tool:"water",DoseLitres:0}?s.Job with{NeedCap=s.Applied}:s.Job).ToList());  // ↳ Bedarf höchstens bis zur bestätigten Menge, Auffüllen behält seine schon feste Dosis.
        RecordStep("morning");  // ↳ Ruft RecordStep mit "morning" auf
        return Yes($"Morgenrunde · {(live.Stops.Count==1?"1 Arbeit":$"{live.Stops.Count} Arbeiten")} auf {(live.Beds.Count(b=>b.Active) is 1?"1 Beet":$"{live.Beds.Count(b=>b.Active)} Beeten")}.");  // ↳ Ruft Yes auf
    }  // ↳ Ende des gemeinsam geprüften Pflegeauftrags.
}  // ↳ Ende von Valley
