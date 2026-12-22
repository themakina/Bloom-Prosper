using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public enum MorningPriority { Urgent, Garden, Near }  // ↳ Definiert die Aufzählung MorningPriority

public sealed class MorningStep  // ↳ Definiert die Klasse MorningStep
{  // ↳ Beginn von MorningStep
    internal MorningStep(Valley v,string title,string why,int rank,MorningRound? care,Trade? offer,  // ↳ Initialisiert eine Instanz von MorningStep
        IReadOnlyList<GardenStop>? path=null,int freshUntil=0){  // ↳ Übernimmt path vom Typ IReadOnlyList<GardenStop>?
        Title=title;Reason=why;Rank=rank;Care=care;Offer=offer;  // ↳ Setzt Title auf title
        Key=offer!=null?"send"+offer.Request:"bed"+care!.Beds[0].Id;  // ↳ Setzt Key auf je nach offer!=null entweder "send"+offer… oder "bed"+care!.Beds…
        Stops=care?.Stops??path??[];FreshUntil=freshUntil;  // ↳ Setzt Stops auf care?.Stops oder ersatzweise path??[]
        Stamp=State(v);  // ↳ Setzt Stamp auf State(v)
    }  // ↳ Ende von MorningStep
    internal static string State(Valley v)=>FormattableString.Invariant(  // ↳ State liefert FormattableString.Invariant( $"{v.Brain…
        $"{v.Brain.Session}/{v.Revision}/{v.F.Day}/{v.F.Minutes:R}/{v.F.Weather}/{v.F.Forecast}/{v.F.World.Open?.Id}/{v.F.World.Open?.Until}");  // ↳ Übergibt $"{v.Brain.Session}/{v.Revision}/{v.F…
    internal string Stamp {get;}  // ↳ Definiert die Eigenschaft Stamp vom Typ string
    internal int Rank {get;}  // ↳ Definiert die Eigenschaft Rank vom Typ int
    internal MorningRound? Care {get;}  // ↳ Definiert die Eigenschaft Care vom Typ MorningRound?
    internal Trade? Offer {get;}  // ↳ Definiert die Eigenschaft Offer vom Typ Trade?
    public string Key {get;}  // ↳ Definiert die Eigenschaft Key vom Typ string
    public string Title {get;}  // ↳ Definiert die Eigenschaft Title vom Typ string
    public string Reason {get;}  // ↳ Definiert die Eigenschaft Reason vom Typ string
    public bool Delivery=>Offer!=null;  // ↳ Delivery liefert Offer!=null
    public int FreshUntil {get;}  // ↳ Definiert die Eigenschaft FreshUntil vom Typ int
    public IReadOnlyList<GardenStop> Stops {get;}  // ↳ Definiert die Eigenschaft Stops vom Typ IReadOnlyList<GardenStop>
    public double Metres=>Offer?.Metres??Care!.Metres;  // ↳ Metres liefert Offer?.Metres oder ersatzweise Care!.Metres
    public double Minutes=>Offer?.Minutes??Care!.Minutes;  // ↳ Minutes liefert Offer?.Minutes oder ersatzweise Care!.Minutes
}  // ↳ Ende von MorningStep

public sealed partial class Valley  // ↳ Definiert die Klasse Valley
{  // ↳ Beginn von Valley
    // Use the very same batches that shipping would reserve, including prior commitments.
    public int LastFreshDay(Trade trade){  // ↳ Dorfhandel und Morgenrunde prüfen dieselben freien Stücke der Kaufanfrage.
        var ids=Allocate(trade.K,trade.Q,trade.Units);  // ↳ Initialisiert ids mit Allocate(trade.K,trade.Q,trade.Units)
        if(ids.Count!=trade.Units)return 0;  // ↳ Liefert 0, falls ids.Count!=trade.Units
        var chosen=ids.ToHashSet();  // ↳ Initialisiert chosen mit ids.ToHashSet()
        return S.Lots.Where(l=>chosen.Contains(l.Id)).Min(l=>l.Until);  // ↳ Liefert S.Lots.Where(l=>chosen.Contains(l.Id)).Min…
    }  // ↳ Ende von LastFreshDay

    // Quote each stop as the next commitment. Reconsider the remainder after a delivery
    // or care visit, as the route, remaining stock and even the day may have changed.
    public IReadOnlyList<MorningStep> MorningIdeas(MorningRound draft,MorningPriority priority,  // ↳ Definiert MorningIdeas mit Rückgabetyp IReadOnlyList<MorningStep>
        IReadOnlyList<string>? preferred=null){  // ↳ Übernimmt preferred vom Typ IReadOnlyList<string>?
        if(!Enum.IsDefined(priority)||!draft.BelongsTo(this)||draft.Roads!=Map||draft.Day!=F.Day||  // ↳ Liefert [], falls !Enum.IsDefined(priority)||!draft…
           draft.Start!=F.Minutes||!CanPlanMorning)return [];  // ↳ Verknüpft die Teilausdrücke mit !=
        int RankOf(string key){  // ↳ Definiert die lokale Funktion RankOf
            if(preferred!=null)for(int i=0;i<Math.Min(3,preferred.Count);i++)if(key==preferred[i])return i;  // ↳ Führt den Zweig aus, wenn preferred!=null
            return 3;  // ↳ Liefert 3
        }  // ↳ Ende von RankOf
        var candidates=new List<(BedCare bed,int rank,double cost)>();  // ↳ Initialisiert candidates mit ein neues Objekt vom Typ List<(BedCare bed,int rank,double cost)>
        foreach(var b in draft.Beds){  // ↳ Verarbeitet jedes b aus draft.Beds
            if(!b.Active||b.Omitted||By(b.Id) is not {Grows:true,Owner:0} plot||F.Find(b.Id) is not {} tile)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls !b.Active||b.Omitted||By(b.Id) is not…
            int heat=F.Weather=="sun"?10:0;  // ↳ Initialisiert heat mit je nach F.Weather=="sun" entweder 10 oder 0
            int weather=plot.Kind=="glass"?F.Weather=="rain"||F.Forecast=="rain"?22:8:F.Forecast=="rain"?-10:0;  // ↳ Initialisiert weather mit je nach plot.Kind=="glass" entweder F.Weather=… oder F.Forecast=…
            int stress=History(tile)?.Stress??0;  // ↳ Initialisiert stress mit History(tile)?… oder ersatzweise 0
            int rank=b.Litres>0?60+(int)(b.Need*10)+heat+weather+stress/4:  // ↳ Initialisiert rank mit je nach b.Litres>0 entweder 60+(int)(b… oder b.Picked>0?50+(F…
                b.Picked>0?50+(F.Forecast=="rain"?10:0):b.Weed?30:20;  // ↳ Verknüpft die Teilausdrücke mit >
            var at=Player.At;  // ↳ Initialisiert at mit Player.At
            double cost=0;  // ↳ Initialisiert cost mit 0
            bool AddWalk(Cell target){  // ↳ Definiert die lokale Funktion AddWalk
                if(Map.Find(at,target) is not {} road)return false;  // ↳ Liefert false, falls Map.Find(at,target) is not {} road
                foreach(var cell in road){cost+=Map.Distance(at,cell);at=cell;}  // ↳ Verarbeitet jedes cell aus road
                return true;  // ↳ Liefert true
            }  // ↳ Ende von AddWalk
            if(b.Litres>S.Water.Can&&!HoseReaches(plot.Door)&&!AddWalk(Well.Door))continue;  // ↳ Rechnet den Weg zum Brunnen nur ohne erreichbaren Schlauch ein (BP-042.09).
            if(!AddWalk(plot.Door))continue;  // ↳ Wechselt zum nächsten Durchlauf, falls !AddWalk(plot.Door)
            // Each offered harvest is a separate visit. Include unloading
            // before pruning to three candidates, as in GardenRun.Drop.
            if(b.Picked>0&&!AddWalk(Home.Door))continue;  // ↳ Wechselt zum nächsten Durchlauf, falls b.Picked>0&&!AddWalk(Home.Door)
            candidates.Add((b,rank,cost));  // ↳ Ergänzt (b,rank,cost) in candidates
        }  // ↳ Ende von Schleife über draft.Beds
        var sorted=priority==MorningPriority.Near?  // ↳ Initialisiert sorted mit je nach priority==MorningPriority… entweder candidates… oder candidates…
            candidates.OrderBy(x=>x.cost).ThenByDescending(x=>x.rank):  // ↳ Ruft ThenByDescending mit x=>x.rank auf
            candidates.OrderByDescending(x=>x.rank).ThenBy(x=>x.cost);  // ↳ Ruft ThenBy mit x=>x.cost auf
        List<MorningStep> result=[];  // ↳ Initialisiert result mit []
        foreach(var (b,rank,_) in sorted.OrderBy(x=>RankOf("bed"+x.bed.Id))){  // ↳ Setzt MorningIdeas fort
            // Do not consume water earmarked for the other beds just because this is
            // now a one-stop route. Likewise, only carry out work shown for this bed.
            var options=draft.Settings with{  // ↳ Initialisiert options mit eine Kopie von draft.Settings mit angepassten Werten
                Water=b.Litres>0?draft.Settings.Water:CareWater.Aus,  // ↳ Setzt Water auf je nach b.Litres>0 entweder draft.Settings… oder CareWater.Aus
                Keep=b.Litres>0?draft.Supply-b.Litres-draft.Trough:draft.Settings.Keep,  // ↳ Genau die Gabe dieses Beets bleibt frei, das Wasser für die Tränken bleibt wie in der ganzen Runde im Brunnen (BP-052.02).
                Compost=b.Feed?draft.Settings.Compost:CareCompost.Aus,Weed=b.Weed,  // ↳ Setzt Compost auf je nach b.Feed entweder draft.Settings… oder CareCompost.Aus
                Harvest=b.Picked>0?draft.Settings.Harvest:CareHarvest.Stehenlassen  // ↳ Setzt Harvest auf je nach b.Picked>0 entweder draft.Settings… oder CareHarvest…
            };  // ↳ Ende von Anfangswerte
            var visit=PlanMorning(options,[b.Id]);  // ↳ Initialisiert visit mit PlanMorning(options,[b.Id])
            if(visit.Block!=""||visit.Overnight)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls visit.Block!=""||visit.Overnight
            var bed=visit.Beds.Single();  // ↳ Initialisiert bed mit den eindeutigen Treffer aus visit.Beds
            if(!bed.Active||bed.Litres!=b.Litres||bed.Picked!=b.Picked||bed.Feed!=b.Feed||bed.Weed!=b.Weed)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls !bed.Active||bed.Litres!=b.Litres||bed…
            string title=Content.Goods[bed.Crop].Name+" · Beet "+bed.Id;  // ↳ Initialisiert title mit Content.Goods[bed.Crop].Name+" · Beet "…
            var tools=new List<string>();  // ↳ Initialisiert tools mit ein neues Objekt vom Typ List<string>
            if(bed.Litres>0)tools.Add(Measures.Show(bed.Litres,Unit.Litre)+" gießen");  // ↳ Ergänzt Measures.Show(bed.Litres,Unit… in tools, falls bed.Litres>0
            if(bed.Weed)tools.Add("jäten");  // ↳ Ergänzt "jäten" in tools, falls bed.Weed
            if(bed.Feed)tools.Add("düngen");  // ↳ Ergänzt "düngen" in tools, falls bed.Feed
            if(bed.Picked>0)tools.Add(bed.Picked+" ernten");  // ↳ Ergänzt bed.Picked+" ernten" in tools, falls bed.Picked>0
            string why=bed.Litres>0?$"{Measures.Show(bed.Moisture,Unit.Percent)}{(By(b.Id)!.Kind=="glass"?" unter Glas":"")} · ":"";  // ↳ Initialisiert why mit je nach bed.Litres>0 entweder $"{Measures.Show… oder ""
            result.Add(new(this,title,why+string.Join(", ",tools),rank,visit,null));  // ↳ Ergänzt new(this,title,why+string.Join("… in result
            if(result.Count==3)break;  // ↳ Verlässt den aktuellen Fall oder die Schleife, falls result.Count==3
        }  // ↳ Ende von MorningIdeas
        if(F.World.Open is {} order&&RequestQuote() is {} quote){  // ↳ Führt den Zweig aus, wenn F.World.Open is {} order&&RequestQuote()…
            int fresh=LastFreshDay(quote);  // ↳ Initialisiert fresh mit LastFreshDay(quote)
            int left=Math.Min(order.Until,fresh)-F.Day;  // ↳ Initialisiert left mit Math.Min(order.Until,fresh)-F.Day
            if(F.Minutes+quote.Minutes<(left+1)*1440d&&GardenRun.Preview(this,DeliveryJobs(quote)) is {} stops){  // ↳ Führt den Zweig aus, wenn F.Minutes+quote.Minutes<(left+1…
                string due=left==0?"heute":left==1?"morgen":$"Tag {F.Day+left}";  // ↳ Initialisiert due mit je nach left==0 entweder "heute" oder left==1?"morgen":…
                string limit=fresh<order.Until?"Ware bis ":"Frist ";  // ↳ Initialisiert limit mit je nach fresh<order.Until entweder "Ware bis " oder "Frist "
                string risk=TradeDealRisk(quote,false).Warning;  // ↳ Auch eine Fahrt aus der Morgenrunde entnimmt Ware vor der Hausabholung.
                string prefix=risk==""?"":risk+" · ";  // ↳ Die mögliche Vertragslücke bleibt selbst in der kurzen Zeile zuerst sichtbar.
                result.Add(new(this,$"Liefern · {quote.Units} × {Content.Goods[quote.K].Name}",  // ↳ Ergänzt new(this,$"Liefern · {quote… in result
                    $"{prefix}{limit}{due} · {Euro.Show(quote.Price,true)}",left==0?250:left==1?85:55,null,quote,stops,fresh));  // ↳ Frist und Vergütung bleiben im vollständigen Hinweis erhalten.
            }  // ↳ Ende von Bedingung F.Minutes+quote.Minutes<(left+1…
        }  // ↳ Ende von Bedingung F.World.Open is {}…
        return (priority switch{  // ↳ Liefert ein Array aus (priority switch{ MorningPriority.Garden…
            MorningPriority.Garden=>result.OrderBy(x=>x.Delivery).ThenByDescending(x=>x.Rank).ThenBy(x=>x.Metres),  // ↳ Für MorningPriority.Garden gilt result.OrderBy(x=>x.Delivery)…
            MorningPriority.Near=>result.OrderBy(x=>x.Metres).ThenByDescending(x=>x.Rank),  // ↳ Für MorningPriority.Near gilt result.OrderBy(x=>x.Metres)…
            _=>result.OrderByDescending(x=>x.Rank).ThenBy(x=>x.Metres)  // ↳ Für _ gilt result.OrderByDescending(x=>x.Rank).ThenBy…
        }).OrderBy(x=>RankOf(x.Key)).Take(3).ToArray();  // ↳ Ende von MorningIdeas
    }  // ↳ Ende von MorningIdeas

    public Result StartStep(MorningStep step){  // ↳ Definiert StartStep mit Rückgabetyp Result
        if(!CanPlanMorning||step.Stamp!=MorningStep.State(this))  // ↳ Liefert Result.No("Die Lage hat sich geändert.…, falls !CanPlanMorning||step.Stamp!=MorningStep…
            return Result.No("Die Lage hat sich geändert. Bitte neu planen.");  // ↳ Liefert Result.No("Die Lage hat sich geändert.…
        if(step.Care is {} visit)return StartMorning(visit);  // ↳ Liefert StartMorning(visit), falls step.Care is {} visit
        if(step.Offer is {} quote&&F.World.Open is {} request&&  // ↳ Liefert Ship(quote), falls step.Offer is {} quote&&F.World.Open is…
            step.FreshUntil==LastFreshDay(quote)&&  // ↳ Verknüpft die Teilausdrücke mit ==
            F.Minutes+quote.Minutes<(Math.Min(step.FreshUntil,request.Until)-F.Day+1)*1440d)return Ship(quote);  // ↳ Verknüpft die Teilausdrücke mit <
        return Result.No("Lieferung nicht mehr rechtzeitig möglich.");  // ↳ Liefert Result.No("Lieferung nicht mehr…
    }  // ↳ Ende von StartStep
}  // ↳ Ende von Valley

internal sealed class PriorityAdvice:IBloomAdapter  // ↳ Definiert die Klasse PriorityAdvice mit IBloomAdapter
{  // ↳ Beginn von PriorityAdvice
    public ActionSpec Spec {get;}=new("priority.morning","priority",Pulse.Open,Authority.Propose,  // ↳ Definiert die Eigenschaft Spec vom Typ ActionSpec
        "Freie Hände, eigene Beete und offene Anfrage","Keine Buchung","Ersten Schritt des Morgens empfehlen",  // ↳ Übergibt "Freie Hände, eigene Beete und offene…
        "Frist und Wetter können sich ändern","Vor jedem Schritt neu prüfen",["botany","climate","logistics","market"],Priority:5);  // ↳ Übergibt "Frist und Wetter können sich ändern"
    public Snapshot Read(Valley v,Intention i){  // ↳ Definiert Read mit Rückgabetyp Snapshot
        var order=(MorningPriority)i.Grade;  // ↳ Initialisiert order mit (MorningPriority)i.Grade
        if(i.Actor!=0||!Enum.IsDefined(order)||!v.Policy("botany").CanRead||!v.Policy("climate").CanRead||  // ↳ Liefert Snapshot.Refuse("Kein Zugriff auf die…, falls i.Actor!=0||!Enum.IsDefined(order)||!v…
            !v.Policy("logistics").CanRead||!v.Policy("market").CanRead)  // ↳ Ergänzt die Bedingung i.Actor!=0||!Enum.IsDefined(order)||!v…
            return Snapshot.Refuse("Kein Zugriff auf die Morgenplanung.","Manuell planen.");  // ↳ Liefert Snapshot.Refuse("Kein Zugriff auf die…
        if(i.Item.Length>60)return Snapshot.Refuse("Auswahl ungültig.","Runde neu öffnen.");  // ↳ Liefert Snapshot.Refuse("Auswahl ungültig.","Runde…, falls i.Item.Length>60
        var keys=i.Item==""?null:i.Item.Split(',');  // ↳ Initialisiert keys mit je nach i.Item=="" entweder null oder i.Item.Split(',')
        var ideas=v.MorningIdeas(v.PlanMorning(v.MorningSettings),order,keys);  // ↳ Initialisiert ideas mit v.MorningIdeas(v.PlanMorning(v…
        if(keys!=null&&!ideas.Select(step=>step.Key).SequenceEqual(keys))  // ↳ Liefert Snapshot.Refuse("Die Auswahl ist nicht…, falls keys!=null&&!ideas.Select(step=>step.Key…
            return Snapshot.Refuse("Die Auswahl ist nicht mehr aktuell.","Schritte neu prüfen.");  // ↳ Liefert Snapshot.Refuse("Die Auswahl ist nicht…
        if(ideas.Count==0)return Snapshot.Refuse("Keine passenden Schritte.","Profil oder Aufträge prüfen.");  // ↳ Liefert Snapshot.Refuse("Keine passenden Schritte…, falls ideas.Count==0
        var notes=ideas.Select(x=>new OptionNote(x.Key,$"{x.Title} · {x.Reason} · {x.Metres:0.#} m · {x.Minutes:0.#} min",  // ↳ Initialisiert notes mit ein Array aus ideas.Select(x=>new OptionNote(x.Key,$"{x…
            Minutes:x.Minutes,Metres:x.Metres)).ToArray();  // ↳ Übergibt x.Minutes
        string focus=order switch{MorningPriority.Near=>"Kurze Wege",MorningPriority.Garden=>"Pflege zuerst",_=>"Dringlichkeit"};  // ↳ Initialisiert focus mit den passenden Fall für order
        string context=$"{focus} · heute {Valley.Content.Weather[v.F.Weather]} · morgen {Valley.Content.Weather[v.F.Forecast]}";  // ↳ Initialisiert context mit $"{focus} · heute {Valley.Content.Weather…
        return new(context,"",ideas[0].Stamp+context+string.Join('/',notes.Select(x=>x.Label)),  // ↳ Liefert eine neue Instanz mit (context,"",ideas[0].Stamp+context+string…
            notes,notes[0].Id,focus,"Reihenfolge prüfen und ersten Schritt bestätigen.");  // ↳ Übergibt notes
    }  // ↳ Ende von Read
    public Result Check(Valley v,Intention i,OptionNote choice)=>Result.Yes(choice.Label);  // ↳ Check liefert Result.Yes(choice.Label)
    public Result Execute(Valley v,Intention i,OptionNote choice)=>Result.No("Den ersten Schritt bitte selbst bestätigen.");  // ↳ Execute liefert Result.No("Den ersten Schritt bitte selbst…
}  // ↳ Ende von PriorityAdvice
