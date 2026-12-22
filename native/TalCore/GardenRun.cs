using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public sealed record GardenStop(TaskOrder Job,IReadOnlyList<Cell> Steps,int Detour,  // ↳ Definiert den Datensatz GardenStop
    double Metres,double Minutes,decimal Draw,decimal Applied,decimal Missing)  // ↳ Übernimmt Metres vom Typ double
{  // ↳ Beginn von GardenStop
    public string? WaterBlock {get;init;}  // ↳ Die gesperrte Gabe bleibt im Entwurf erreichbar.
    public string Goods {get;init;}="";  // ↳ Definiert die Eigenschaft Goods vom Typ string
    public int Refills {get;init;}  // ↳ Definiert die Eigenschaft Refills vom Typ int
    public int Hosed {get;init;}  // ↳ Davon am Beet aus dem Schlauch gefüllt, ohne Gang zum Brunnen (BP-042.09).
    public int Drops {get;init;}  // ↳ Definiert die Eigenschaft Drops vom Typ int
    public int Picked {get;init;}  // ↳ Definiert die Eigenschaft Picked vom Typ int
    public int LeftStanding {get;init;}  // ↳ Definiert die Eigenschaft LeftStanding vom Typ int
    public int Carrying {get;init;}  // ↳ Definiert die Eigenschaft Carrying vom Typ int
    public int Tour {get;init;}  // ↳ Definiert die Eigenschaft Tour vom Typ int
    public int Unloaded {get;init;}  // ↳ Definiert die Eigenschaft Unloaded vom Typ int
    public IReadOnlyList<Cell> Homeward {get;init;}=Array.Empty<Cell>();  // ↳ Definiert die Eigenschaft Homeward vom Typ IReadOnlyList<Cell>
}  // ↳ Ende von GardenStop

public sealed record HarvestEstimate(int Limit,decimal Price,int Storage,IReadOnlyList<GardenStop> Stops)  // ↳ Definiert den Datensatz HarvestEstimate
{  // ↳ Beginn von HarvestEstimate
    public int Trips {get;}=Stops.Sum(x=>x.Drops);  // ↳ Definiert die Eigenschaft Trips vom Typ int
    public int Quantity {get;}=Stops.Sum(x=>x.Unloaded);  // ↳ Definiert die Eigenschaft Quantity vom Typ int
    public int Standing {get;}=Stops.Sum(x=>x.LeftStanding);  // ↳ Definiert die Eigenschaft Standing vom Typ int
    public double Metres {get;}=Stops.Sum(x=>x.Metres);  // ↳ Definiert die Eigenschaft Metres vom Typ double
    public double Minutes {get;}=Stops.Sum(x=>x.Minutes);  // ↳ Definiert die Eigenschaft Minutes vom Typ double
}  // ↳ Ende von HarvestEstimate

/// A draft can adjust the dose of an issued watering order. It cannot create an order,
/// duplicate seeds or rewrite a destination. Walking to a well is a projection until Step runs.
public sealed class GardenRun  // ↳ Definiert die Klasse GardenRun
{  // ↳ Beginn von GardenRun
    readonly Valley farm;  // ↳ Legt farm vom Typ Valley an
    readonly WayMap map;  // ↳ Legt map vom Typ WayMap an
    readonly TaskOrder[] original;  // ↳ Legt original vom Typ TaskOrder[] an
    readonly int locked;  // ↳ Legt locked vom Typ int an
    readonly (int day,double minute,Cell at,Cell? next,double alpha,double work,decimal can,decimal well,int revision) stamp;  // ↳ Legt stamp vom Typ (int day,double minute,Cell at,Cell? next… an
    readonly List<TaskOrder> plan;  // ↳ Legt plan vom Typ List<TaskOrder> an
    public IReadOnlyList<GardenStop> Stops {get;private set;}  // ↳ Definiert die Eigenschaft Stops vom Typ IReadOnlyList<GardenStop>
    public IReadOnlyList<HarvestEstimate> Options {get;private set;}=Array.Empty<HarvestEstimate>();  // ↳ Definiert die Eigenschaft Options vom Typ IReadOnlyList<HarvestEstimate>
    public bool CanTrim=>Stops.Where((s,i)=>s.LeftStanding>0&&CanChange(i)).Any();  // ↳ CanTrim liefert ob es einen Treffer in Stops.Where((s,i)=>s… gibt
    public double Metres=>Stops.Sum(x=>x.Metres);  // ↳ Metres liefert die Summe für Stops
    public double Minutes=>Stops.Sum(x=>x.Minutes);  // ↳ Minutes liefert die Summe für Stops
    public double InitialMinutes {get;}  // ↳ Definiert die Eigenschaft InitialMinutes vom Typ double
    public string? WaterBlock=>Stops.FirstOrDefault(s=>s.WaterBlock!=null)?.WaterBlock;  // ↳ In beiden Ansichten dieselbe erste Grenze zeigen.
    public decimal Missing=>Stops.Sum(x=>x.Missing);  // ↳ Missing liefert die Summe für Stops
    public bool Changed=>!plan.SequenceEqual(original);  // ↳ Changed liefert !plan.SequenceEqual(original)
    public bool CrossesNight=>stamp.minute+Minutes>=1440;  // ↳ CrossesNight liefert stamp.minute+Minutes>=1440
    public bool CanChange(int i)=>i>=locked&&i<plan.Count&&plan[i].Tool is not ("fill" or "deliver");  // ↳ CanChange liefert i>=locked&&i<plan.Count&&plan[i].Tool is…
    public bool CanSwap(int i,int j)=>CanChange(i)&&CanChange(j)&&Math.Abs(i-j)==1&&plan[i].Tool==plan[j].Tool;  // ↳ CanSwap liefert CanChange(i)&&CanChange(j)&&Math.Abs(i-j)=…
    public bool CanSuggest=>Enumerable.Range(0,plan.Count).Any(i=>CanSwap(i,i+1))&&Missing==0&&!CrossesNight&&!Stops.Any(s=>s.LeftStanding>0);  // ↳ CanSuggest liefert Enumerable.Range(0,plan.Count).Any(i…
    static (int,double,Cell,Cell?,double,double,decimal,decimal,int) Stamp(Valley v)=>  // ↳ Stamp liefert (v.F.Day,v.F.Minutes,v.Player.At,v.Player…
        (v.F.Day,v.F.Minutes,v.Player.At,v.Player.Next,v.Player.Alpha,v.Player.Work,v.S.Water.Can,v.S.Water.Well,v.Revision);  // ↳ Ergänzt die Deklaration von Stamp
    public bool Current(Valley v)=>v==farm&&map==v.Map&&Stamp(v)==stamp&&v.Player.Jobs.SequenceEqual(original);  // ↳ Current liefert v==farm&&map==v.Map&&Stamp(v)==stamp&&v…
    public static bool Suitable(Valley v)=>v.Player.Jobs.Count>0&&v.Player.Jobs.All(j=>  // ↳ Suitable liefert v.Player.Jobs.Count>0&&v.Player.Jobs.All(j…
        j.Tool is "hoe" or "sow" or "feed" or "weed" or "water" or "roots" or "fill" or "harvest" or "pick" or "deliver");  // ↳ Ergänzt die Argumente von v.Player.Jobs.All
    public static GardenRun? Begin(Valley v){  // ↳ Definiert Begin mit Rückgabetyp GardenRun?
        if(!Suitable(v))return null;  // ↳ Liefert null, falls !Suitable(v)
        var run=new GardenRun(v);  // ↳ Initialisiert run mit ein neues Objekt vom Typ GardenRun
        return run.Stops.Count==run.plan.Count?run:null;  // ↳ Liefert je nach run.Stops.Count==run.plan… entweder run oder null
    }  // ↳ Ende von Begin
    internal static IReadOnlyList<GardenStop>? Preview(Valley v,List<TaskOrder> draft,bool finishStep=false){  // ↳ Nur der direkte Gießweg berücksichtigt einen beim Abbruch angefangenen Schritt.
        if(v.Player.Jobs.Count!=0||v.Player.Next!=null&&!finishStep)return null;  // ↳ Keine belegte Liste ersetzen. Project plant den verbleibenden Weg bis zur nächsten Zelle ein.
        return new GardenRun(v,draft).Stops is {} stops&&stops.Count==draft.Count?stops:null;  // ↳ Liefert je nach new GardenRun(v,draft)… entweder stops oder null
    }  // ↳ Ende von Preview
    GardenRun(Valley v,List<TaskOrder>? draft=null){  // ↳ Initialisiert eine Instanz von GardenRun
        farm=v;map=v.Map;stamp=Stamp(v);  // ↳ Setzt farm auf v
        locked=stamp.next!=null||stamp.work>0||v.Player.Road.Count>0?1:0;  // ↳ Setzt locked auf je nach stamp.next!=null||stamp… entweder 1 oder 0
        original=v.Player.Jobs.ToArray();plan=draft??[..original];  // ↳ Setzt original auf ein Array aus v.Player.Jobs
        Stops=Trace(plan,false)??[];InitialMinutes=Minutes;  // ↳ Setzt Stops auf Trace(plan,false) oder ersatzweise []
        if(draft==null)CompareLoads();  // ↳ Ruft CompareLoads auf, falls draft==null
    }  // ↳ Ende von GardenRun

    void CompareLoads(){  // ↳ Definiert die Aktion CompareLoads
        Options=Array.Empty<HarvestEstimate>();  // ↳ Setzt Options auf Array.Empty<HarvestEstimate>()
        if(!plan.Any(j=>j.Tool is "harvest" or "pick" or "deliver")||Stops.Count!=plan.Count)return;  // ↳ Beendet den Aufruf, falls !plan.Any(j=>j.Tool is "harvest" or…
        List<HarvestEstimate> estimates=[new(farm.LoadLimit,0,farm.Capacity,Stops)];  // ↳ Initialisiert estimates mit [new(farm.LoadLimit,0,farm.Capacity,Stops)…
        // Same order, same starting point, no hypothetical purchases in the save.
        void Compare(int limit,decimal price,int storage){  // ↳ Definiert die lokale Funktion Compare
            if(Project(plan,false,limit,storage) is {} legs)  // ↳ Ergänzt new(limit,price,storage,legs… in estimates, falls Project(plan,false,limit,storage) is {}…
                estimates.Add(new(limit,price,storage,legs.AsReadOnly()));  // ↳ Ergänzt new(limit,price,storage,legs… in estimates
        }  // ↳ Ende von Compare
        if(farm.LoadLimit==Valley.HandLimit)  // ↳ Ruft Compare auf, falls farm.LoadLimit==Valley.HandLimit
            Compare(Valley.BasketLimit,Valley.BasketCost,farm.Capacity+Farm.ExtraBasketSpace);  // ↳ Ruft Compare auf
        if(!farm.HasBarrow)Compare(Valley.BarrowLimit,Valley.BarrowPrice,farm.Capacity);  // ↳ Ruft Compare auf, falls !farm.HasBarrow
        Options=estimates.AsReadOnly();  // ↳ Setzt Options auf estimates.AsReadOnly()
    }  // ↳ Ende von CompareLoads

    // One trace for both preview and suggestion. A started step includes only the residual edge.
    List<GardenStop>? Trace(List<TaskOrder> draft,bool choose)=>  // ↳ Trace liefert Project(draft,choose,farm.LoadLimit,farm…
        Project(draft,choose,farm.LoadLimit,farm.Capacity);  // ↳ Ruft Project auf

    List<GardenStop>? Project(List<TaskOrder> draft,bool choose,int limit,int storage){  // ↳ Definiert Project mit Rückgabetyp List<GardenStop>?
        List<GardenStop> legs=[];  // ↳ Initialisiert legs mit []
        var here=stamp.at;  // ↳ Initialisiert here mit stamp.at
        decimal planned=0;  // ↳ Nur tatsächlich mögliche Gaben auf den heutigen Verbrauch anrechnen.
        decimal can=stamp.can,well=stamp.well;  // ↳ Legt can, well vom Typ decimal an
        int load=farm.InHand,free=storage-farm.Stock,tour=1;  // ↳ Legt load, free, tour vom Typ int an
        double minutes=0;  // ↳ Initialisiert minutes mit 0
        // A projected return belongs to the last job in that load. An existing
        // delivery instead has its own job, with a possibly partial path or work.
        bool Drop(){  // ↳ Definiert die lokale Funktion Drop
            if(legs.Count==0||map.Find(here,farm.Home.Door) is not {} back)return false;  // ↳ Liefert false, falls legs.Count==0||map.Find(here,farm.Home…
            var leg=legs[^1];  // ↳ Initialisiert leg mit legs[^1]
            double t=Valley.Duration("deliver"),m=0;  // ↳ Legt t, m vom Typ double an
            foreach(var cell in back){  // ↳ Verarbeitet jedes cell aus back
                m+=map.Distance(here,cell);t+=map.Cost(here,cell);here=cell;  // ↳ Ergänzt m um map.Distance(here,cell)
            }  // ↳ Ende von Schleife über back
            legs[^1]=leg with {Homeward=back.AsReadOnly(),Unloaded=leg.Unloaded+load,Drops=leg.Drops+1,  // ↳ Setzt legs[^1] auf eine Kopie von leg mit angepassten Werten
                Metres=leg.Metres+m,Minutes=leg.Minutes+t*Valley.ClockRate};  // ↳ Setzt Metres auf leg.Metres+m
            minutes+=t*Valley.ClockRate;load=0;tour++;  // ↳ Ergänzt minutes um t*Valley.ClockRate
            return true;  // ↳ Liefert true
        }  // ↳ Ende von Drop
        Dictionary<string,int>? uses=farm.UpkeepRule?[]:null;  // ↳ Nur für die freiwillige Wartung die Einsätze der geplanten Arbeitsfolge mitzählen.
        for(int i=0;i<draft.Count;i++){  // ↳ Wiederholt den Schritt, solange i<draft.Count
            List<Cell> path=[];  // ↳ Initialisiert path mit []
            double elapsed=0,metres=0;  // ↳ Legt elapsed, metres vom Typ double an
            void Append(Cell next,double part){  // ↳ Definiert die lokale Funktion Append
                metres+=map.Distance(here,next)*part;  // ↳ Ergänzt metres um map.Distance(here,next)*part
                elapsed+=map.Cost(here,next)*part;  // ↳ Ergänzt elapsed um map.Cost(here,next)*part
                path.Add(next);here=next;  // ↳ Ergänzt next in path
            }  // ↳ Ende von Append
            bool Visit(Cell goal){  // ↳ Definiert die lokale Funktion Visit
                var route=map.Find(here,goal);  // ↳ Initialisiert route mit map.Find(here,goal)
                if(route==null)return false;  // ↳ Liefert false, falls route==null
                foreach(var cell in route)Append(cell,1);  // ↳ Verarbeitet jedes cell aus route
                return true;  // ↳ Liefert true
            }  // ↳ Ende von Visit
            if(i==0&&stamp.next is {} next)Append(next,1-stamp.alpha);  // ↳ Ruft Append auf, falls i==0&&stamp.next is {} next
            if(choose&&i>=locked&&draft[i].Tool is not ("fill" or "deliver")){  // ↳ Führt den Zweig aus, wenn choose&&i>=locked&&draft[i].Tool is not…
                int end=i+1;  // ↳ Initialisiert end mit i+1
                while(end<draft.Count&&draft[end].Tool==draft[i].Tool)end++;  // ↳ Wiederholt den Block, solange end<draft.Count&&draft[end].Tool==draft[i]…
                if(end>i+1){  // ↳ Führt den Zweig aus, wenn end>i+1
                    var goals=new HashSet<Cell>();  // ↳ Initialisiert goals mit ein neues Objekt vom Typ HashSet<Cell>
                    bool packing=load>0&&draft[i].Tool=="harvest";  // ↳ Initialisiert packing mit load>0&&draft[i].Tool=="harvest"
                    for(int k=i;k<end;k++)  // ↳ Wiederholt den Schritt, solange k<end
                        if(packing?farm.FitsNext(draft[k],load,limit,free):farm.WaterRequired(draft[k])<=can)  // ↳ Ergänzt draft[k].Goal in goals, falls packing?farm.FitsNext(draft[k],load…
                            goals.Add(draft[k].Goal);  // ↳ Ergänzt draft[k].Goal in goals
                    var start=here;  // ↳ Initialisiert start mit here
                    if(goals.Count==0){  // ↳ Führt den Zweig aus, wenn goals.Count==0
                        start=packing?farm.Home.Door:farm.Well.Door;  // ↳ Setzt start auf je nach packing entweder farm.Home.Door oder farm.Well.Door
                        for(int k=i;k<end;k++)goals.Add(draft[k].Goal);  // ↳ Wiederholt den Schritt, solange k<end
                    }  // ↳ Ende von Bedingung goals.Count==0
                    if(map.Nearest(start,goals) is not {} close)return null;  // ↳ Liefert null, falls map.Nearest(start,goals) is not {} close
                    int best=draft.FindIndex(i,end-i,j=>j.Goal==close);  // ↳ Initialisiert best mit draft.FindIndex(i,end-i,j=>j.Goal==close)
                    (draft[i],draft[best])=(draft[best],draft[i]);  // ↳ Setzt (draft[i],draft[best]) auf (draft[best],draft[i])
                }  // ↳ Ende von Bedingung end>i+1
            }  // ↳ Ende von Bedingung choose&&i>=locked&&draft[i].Tool…
            var job=draft[i];  // ↳ Initialisiert job mit draft[i]
            bool delivery=job.Tool=="deliver";  // ↳ Initialisiert delivery mit job.Tool=="deliver"
            if(load>0&&!delivery&&!farm.FitsNext(job,load,limit,free)&&!Drop())return null;  // ↳ Liefert null, falls load>0&&!delivery&&!farm.FitsNext(job…
            var (key,units)=farm.ReadyLoad(job);  // ↳ Setzt var (key,units) auf farm.ReadyLoad(job)
            if(units>free||units>limit){  // ↳ Führt den Zweig aus, wenn units>free||units>limit
                legs.Add(new(job,path.AsReadOnly(),0,metres,elapsed*Valley.ClockRate,0,0,0)  // ↳ Ergänzt new(job,path.AsReadOnly(),0… in legs
                    {Goods=key,LeftStanding=units});  // ↳ Beginn von Anfangswerte
                continue;  // ↳ Wechselt zum nächsten Durchlauf
            }  // ↳ Ende von Bedingung units>free||units>limit
            decimal need=farm.WaterRequired(job),draw=0;  // ↳ Legt need, draw vom Typ decimal an
            int detour=0,refills=0,hosed=0;  // ↳ Legt detour, refills und die Füllungen am Schlauch an
            bool hose=farm.HoseServes(farm.Player,job);  // ↳ Erreicht der Schlauchwagen dieses Beet, füllt die Figur die Kanne am Beet (BP-042.09).
            if(job.Tool=="fill"||well>0&&can<need){  // ↳ Führt den Zweig aus, wenn job.Tool=="fill"||well>0&&can<need
                draw=Math.Min(well,farm.S.Water.LitresPerCan-can);well-=draw;can+=draw;  // ↳ Setzt draw auf den kleineren Wert aus (well,farm.S.Water.LitresPerCan-can)
                if(draw>0)refills++;  // ↳ Erhöht refills um eins, falls draw>0
                if(draw>0&&(hose||job.Tool=="fill"&&job.Goal!=farm.Well.Door))hosed++;  // ↳ Zählt Füllungen am Schlauch, auch einen schon eingereihten Füllauftrag am Beet.
                if(job.Tool!="fill"){  // ↳ Führt den Zweig aus, wenn job.Tool!="fill"
                    if(!hose){  // ↳ Ohne Schlauch geht der Weg über den Brunnen.
                        if(!Visit(farm.Well.Door))return null;  // ↳ Liefert null, falls !Visit(farm.Well.Door)
                        detour=path.Count;  // ↳ Setzt detour auf path.Count
                    }  // ↳ Mit Schlauch bleibt der Weg direkt zum Beet.
                    elapsed+=Valley.Duration("fill");  // ↳ Das Füllen dauert am Schlauch so lange wie am Brunnen.
                }  // ↳ Ende von Bedingung job.Tool!="fill"
            }  // ↳ Ende von Bedingung job.Tool=="fill"||well>0&&can<ne…
            // Resume the exact already selected path. Re-running A* from the next
            // cell could choose another equal-time path after a save or a turn.
            if(i==0&&farm.Player.Road.Count>0){  // ↳ Führt den Zweig aus, wenn i==0&&farm.Player.Road.Count>0
                foreach(var tile in farm.Player.Road){  // ↳ Verarbeitet jedes tile aus farm.Player.Road
                    if(!map.Edge(here,tile))return null;  // ↳ Liefert null, falls !map.Edge(here,tile)
                    Append(tile,1);  // ↳ Ruft Append auf
                }  // ↳ Ende von Schleife über farm.Player.Road
                if(here!=job.Goal)return null;  // ↳ Liefert null, falls here!=job.Goal
            }else if(!Visit(job.Goal))return null;  // ↳ Ende von Bedingung i==0&&farm.Player.Road.Count>0
            // The work rate changes as the day progresses. Use the same need
            // curves as Advance evaluated halfway through the remaining work.
            double work=Valley.Length(job)-(i==0?stamp.work:0);  // ↳ Initialisiert work mit Valley.Length(job)-(i==0?stamp.work:0)
            var body=farm.S.Body.After(minutes+elapsed*Valley.ClockRate,false);  // ↳ Initialisiert body mit farm.S.Body.After(minutes+elapsed*Valley…
            int prior=uses?.GetValueOrDefault(job.Tool)??0;  // ↳ Geplante frühere Aufträge berücksichtigen, ohne ein Gerät zu verändern.
            double half=work*.5*Valley.ClockRate/farm.PersonalRate(job,body,prior);  // ↳ Bei der letzten Nutzung gilt der Bonus noch.
            elapsed+=work/farm.PersonalRate(job,body.After(half,false),prior);  // ↳ Ergänzt elapsed um work/farm.PersonalRate(job…
            string? block=job.WaterCap is int cap&&stamp.minute+(minutes+elapsed*Valley.ClockRate)<1440?  // ↳ Nach Mitternacht prüft der Hof den dann gültigen Tagesbedarf erneut.
                farm.RuleWaterBlock(cap,need,planned):null;  // ↳ Eine volle Kanne allein ist noch keine Freigabe.
            decimal give=block==null?Math.Min(need,can):0;  // ↳ Eine gesperrte Regel gießt auch in der Vorschau keinen Teil.
            if(job.Tool=="roots")give=decimal.Floor(give);  // ↳ Setzt give auf den abgerundeten Wert aus (give), falls job.Tool=="roots"
            can-=give;  // ↳ Zieht give von can ab
            // Extra journeys stay attached to the same editable order.
            while(block==null&&job.Tool=="water"&&need>give&&well>0){  // ↳ Kein Nachfüllen für eine bereits abgelehnte Anschlussgabe.
                if(!hose&&(!Visit(farm.Well.Door)||!Visit(job.Goal)))return null;  // ↳ Ohne Schlauch zum Brunnen und zurück, mit Schlauch bleibt die Figur am Beet.
                decimal refill=Math.Min(well,farm.S.Water.LitresPerCan);  // ↳ Initialisiert refill mit den kleineren Wert aus (well,farm.S.Water.LitresPerCan)
                refills++;draw+=refill;well-=refill;if(hose)hosed++;  // ↳ Zählt die Füllung, am Schlauch auch gesondert.
                decimal more=Math.Min(refill,need-give);  // ↳ Initialisiert more mit den kleineren Wert aus (refill,need-give)
                can=refill-more;give+=more;  // ↳ Setzt can auf refill-more
                elapsed+=Valley.Duration("fill")+Valley.Length(job)/farm.PersonalRate(job,body,++prior);  // ↳ Ergänzt elapsed um Valley.Duration("fill")+Valley…
            }  // ↳ Ende von while-Schleife
            if(uses!=null)uses[job.Tool]=prior+1;  // ↳ Für jede tatsächlich geplante Gabe einen weiteren Einsatz zählen.
            planned+=give;  // ↳ Jede Gabe nur einmal einschließlich aller Nachfüllwege zählen.
            int unloaded=delivery?load:0,drops=delivery?1:0,carrying=load+units;  // ↳ Legt unloaded, drops, carrying vom Typ int an
            free-=units;  // ↳ Zieht units von free ab
            int remaining=job.Tool=="harvest"&&farm.F.Find(job.Id) is {SquareMetres:>4,Ready:true} t?  // ↳ Initialisiert remaining mit je nach job.Tool=="harvest"&&farm… entweder farm.Game… oder 0
                farm.Game.HarvestUnits(t)-units:0;  // ↳ Verknüpft die Teilausdrücke mit -
            int grip=units;  // ↳ Initialisiert grip mit units
            while(remaining>0&&grip>0){  // ↳ Wiederholt den Block, solange remaining>0&&grip>0
                int more=Math.Min(remaining,grip);  // ↳ Initialisiert more mit den kleineren Wert aus (remaining,grip)
                if(more>free)break;  // ↳ Verlässt den aktuellen Fall oder die Schleife, falls more>free
                if(carrying+more>limit){  // ↳ Führt den Zweig aus, wenn carrying+more>limit
                    if(!Visit(farm.Home.Door)||!Visit(job.Goal))return null;  // ↳ Liefert null, falls !Visit(farm.Home.Door)||!Visit(job.Goal)
                    unloaded+=carrying;carrying=0;tour++;drops++;elapsed+=Valley.Duration("deliver");  // ↳ Ergänzt unloaded um carrying
                }  // ↳ Ende von Bedingung carrying+more>limit
                carrying+=more;units+=more;free-=more;remaining-=more;  // ↳ Ergänzt carrying um more
                elapsed+=Valley.Length(job)/farm.PersonalRate(job,body,++prior);  // ↳ Ergänzt elapsed um Valley.Length(job)/farm…
                if(uses!=null)uses[job.Tool]=prior+1;  // ↳ Eine zweite Ernte nach dem Abladen beansprucht das Werkzeug erneut.
            }  // ↳ Ende von while-Schleife
            minutes+=elapsed*Valley.ClockRate;  // ↳ Ergänzt minutes um elapsed*Valley.ClockRate
            legs.Add(new(job,path.AsReadOnly(),detour,metres,elapsed*Valley.ClockRate,draw,give,need-give){  // ↳ Ergänzt new(job,path.AsReadOnly(),detour… in legs
                WaterBlock=block,  // ↳ Für diesen Stopp kann die angeforderte Menge von Hand angepasst werden.
                Goods=delivery?job.K:key,Picked=units,Carrying=carrying,Tour=delivery||units>0?tour:0,  // ↳ Setzt Goods auf je nach delivery entweder job.K oder key
                Unloaded=unloaded,Refills=refills,Hosed=hosed,Drops=drops,LeftStanding=remaining  // ↳ Hält auch die Füllungen am Schlauch fest.
            });  // ↳ Ende von Anfangswerte
            load=carrying;  // ↳ Setzt load auf carrying
            if(delivery){load=0;tour++;}  // ↳ Führt den Zweig aus, wenn delivery
        }  // ↳ Ende von Zählschleife
        if(load>0&&!Drop())return null;  // ↳ Liefert null, falls load>0&&!Drop()
        return legs;  // ↳ Liefert legs
    }  // ↳ Ende von Project

    bool Replace(List<TaskOrder> trial,bool faster=false){  // ↳ Definiert Replace mit Rückgabetyp bool
        if(!Current(farm))return false;  // ↳ Liefert false, falls !Current(farm)
        // Editing can leave a partly filled basket without another compatible
        // harvest. Preserve the mandatory return even when every bed was omitted.
        if(farm.InHand>0&&trial.FirstOrDefault()?.Tool!="deliver"&&  // ↳ Ruft trial.Insert auf, falls farm.InHand>0&&trial.FirstOrDefault()?…
            !farm.FitsNext(trial.FirstOrDefault(),farm.InHand,farm.LoadLimit,farm.Capacity-farm.Stock))  // ↳ Ergänzt die Bedingung farm.InHand>0&&trial.FirstOrDefault()?…
            trial.Insert(0,farm.ReturnToStore());  // ↳ Ruft trial.Insert auf
        if(Trace(trial,faster) is not {} preview)return false;  // ↳ Liefert false, falls Trace(trial,faster) is not {} preview
        if(faster&&(preview.Any(x=>x.Missing!=0||x.LeftStanding>0)||preview.Sum(x=>x.Picked)!=Stops.Sum(x=>x.Picked)||preview.Sum(x=>x.Minutes)>=Minutes-.005))return false;  // ↳ Liefert false, falls faster&&(preview.Any(x=>x.Missing!=0||x…
        plan.Clear();plan.AddRange(trial);Stops=preview.AsReadOnly();CompareLoads();return true;  // ↳ Leert plan
    }  // ↳ Ende von Replace
    public bool CanDose(int index)=>CanChange(index)&&plan[index].Tool=="water"&&plan[index].PourLeft==0;  // ↳ CanDose liefert CanChange(index)&&plan[index].Tool=…
    public bool HasWatering=>Enumerable.Range(0,plan.Count).Any(CanDose);  // ↳ HasWatering liefert ob es einen Treffer in Enumerable.Range(0,plan.Count… gibt
    public bool SetWaterTarget(int target,int? index=null){  // ↳ Definiert SetWaterTarget mit Rückgabetyp bool
        if(target is <0 or >100||!HasWatering||index is int at&&!CanDose(at))return false;  // ↳ Liefert false, falls target is <0 or >100||!HasWatering||inde…
        int? desired=target==100?null:target;  // ↳ Initialisiert desired mit je nach target==100 entweder null oder target
        var next=plan.Select((j,i)=>CanDose(i)&&(index==null||index==i)?j with{WaterTarget=desired,DoseLitres=null,NeedCap=null}:j).ToList();  // ↳ Eine ausdrücklich neu gewählte Zielmenge ersetzt die alte Pflegevorgabe.
        return Replace(next);  // ↳ Liefert Replace(next)
    }  // ↳ Ende von SetWaterTarget
    public bool SetLitres(decimal dose,int? index=null){  // ↳ Definiert SetLitres mit Rückgabetyp bool
        if(!Irrigation.ValidDose(dose)||!HasWatering||index is int at&&!CanDose(at))return false;  // ↳ Liefert false, falls !Irrigation.ValidDose(dose…
        return Replace(plan.Select((j,i)=>CanDose(i)&&(index==null||index==i)?  // ↳ Liefert Replace(plan.Select((j,i)=>CanDose(i)&&…
            j with{WaterTarget=null,DoseLitres=dose,NeedCap=null}:j).ToList());  // ↳ Nur bewusst manuell geänderte Einzelgaben von der früheren Freigabe lösen.
    }  // ↳ Ende von SetLitres
    static TaskOrder Minimum(TaskOrder j)=>j.DoseLitres==null?j with{WaterTarget=0}:j with{DoseLitres=0};  // ↳ Minimum liefert je nach j.DoseLitres==null entweder j with{WaterTarge… oder j with{DoseLitres…
    public decimal MinimumLitres(int i)=>plan[i].NeedCap!=null&&farm.F.Find(plan[i].Id) is {} bed?Irrigation.Missing(bed):  // ↳ Bei knapper Freigabe die volle Bedarfsmenge zeigen.
        farm.WaterRequired(plan[i].Tool=="water"?Minimum(plan[i]):plan[i]);  // ↳ Die genehmigte Teilgabe allein ist noch keine vollständige Versorgung.
    public int Supplied=>Stops.Where((s,i)=>s.Job.Tool=="water"&&s.Applied>=MinimumLitres(i)).Count();  // ↳ Supplied liefert Stops.Where((s,i)=>s.Job.Tool=="water"&&s…
    // In a pure, same-day watering round all beds are equally valuable by default.
    // Pick a maximum count of complete doses. Keep the player's order on ties AND on the walk.
    // The projected visit to the well still uses the normal route and can capacity.
    public bool CanRation=>locked==0&&plan.Count>1&&!CrossesNight&&Missing>0&&plan.All(j=>j.Tool=="water");  // ↳ CanRation liefert locked==0&&plan.Count>1&&!CrossesNight&&Mi…
    public bool Ration(){  // ↳ Definiert Ration mit Rückgabetyp bool
        if(!CanRation||!Current(farm))return false;  // ↳ Liefert false, falls !CanRation||!Current(farm)
        decimal left=stamp.can+stamp.well;  // ↳ Initialisiert left mit stamp.can+stamp.well
        var selected=new bool[plan.Count];  // ↳ Initialisiert selected mit new bool[plan.Count]
        foreach(int i in Enumerable.Range(0,plan.Count).OrderBy(MinimumLitres)){  // ↳ Verarbeitet jedes i aus Enumerable.Range(0,plan.Count).OrderBy…
            decimal dose=MinimumLitres(i);  // ↳ Initialisiert dose mit MinimumLitres(i)
            if(dose==0)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls dose==0
            if(dose>left)break;  // ↳ Verlässt den aktuellen Fall oder die Schleife, falls dose>left
            left-=dose;selected[i]=true;  // ↳ Zieht dose von left ab
        }  // ↳ Ende von Schleife über Enumerable.Range(0,plan…
        var trial=plan.Where((_,i)=>selected[i]).Select(Minimum).ToList();  // ↳ Initialisiert trial mit eine Liste aus plan.Where((_,i)=>selected[i]).Select…
        if(trial.Count==0||Trace(trial,false) is not {} preview||  // ↳ Liefert false, falls trial.Count==0||Trace(trial,false) is…
            preview.Any(s=>s.Missing>0)||stamp.minute+preview.Sum(s=>s.Minutes)>=1440)return false;  // ↳ Ruft preview.Any mit s=>s.Missing>0 auf
        return Replace(trial);  // ↳ Liefert Replace(trial)
    }  // ↳ Ende von Ration
    public bool TrimToStorage()=>CanTrim&&Replace(plan.Where((j,i)=>Stops[i].LeftStanding==0||!CanChange(i)).ToList());  // ↳ TrimToStorage liefert CanTrim&&Replace(plan.Where((j,i)=>Stops[i…
    public bool Suggest()=>CanSuggest&&Replace([..plan],true);  // ↳ Suggest liefert CanSuggest&&Replace([..plan],true)
    public bool Swap(int at,int other){  // ↳ Definiert Swap mit Rückgabetyp bool
        if(!CanSwap(at,other))return false;  // ↳ Liefert false, falls !CanSwap(at,other)
        List<TaskOrder> next=[..plan];  // ↳ Initialisiert next mit [..plan]
        (next[at],next[other])=(next[other],next[at]);  // ↳ Setzt (next[at],next[other]) auf (next[other],next[at])
        return Replace(next);  // ↳ Liefert Replace(next)
    }  // ↳ Ende von Swap
    public bool Omit(int at){  // ↳ Definiert Omit mit Rückgabetyp bool
        if(!CanChange(at))return false;  // ↳ Liefert false, falls !CanChange(at)
        List<TaskOrder> next=[..plan];next.RemoveAt(at);  // ↳ Initialisiert next mit [..plan]
        return Replace(next);  // ↳ Liefert Replace(next)
    }  // ↳ Ende von Omit
    public Result Apply(Valley target){  // ↳ Definiert Apply mit Rückgabetyp Result
        if(!Changed)return Result.No("Die Reihenfolge ist unverändert.");  // ↳ Liefert Result.No("Die Reihenfolge ist unverändert…, falls !Changed
        if(!Current(target)||Trace(plan,false) is not {} preview)return Result.No("Die Planung ist überholt. Bitte den Arbeitsplan neu öffnen.");  // ↳ Vor Übernahme gegen den aktuellen Hof prüfen.
        if(preview.FirstOrDefault(s=>s.WaterBlock!=null)?.WaterBlock is {} block)return Result.No(block+". Menge oder Reihenfolge ändern.");  // ↳ Eine unmögliche Gabe darf keinen wirksamen Auftrag ersetzen.
        // No assignment to Work, Next, Alpha or Road. An active head cannot have moved.
        target.SetGardenRoute(plan);  // ↳ Ruft target.SetGardenRoute mit plan auf
        return Result.Yes(plan.Count==0?"Offene Gartenarbeiten verworfen.":$"Gartenarbeit geplant   ·   {(plan.Count==1?"1 Auftrag":$"{plan.Count} Aufträge")}");  // ↳ Liefert Result.Yes(plan.Count==0?"Offene…
    }  // ↳ Ende von Apply
}  // ↳ Ende von GardenRun

public sealed partial class Valley  // ↳ Definiert die Klasse Valley
{  // ↳ Beginn von Valley
    internal void SetGardenRoute(List<TaskOrder> jobs){  // ↳ Definiert die Aktion SetGardenRoute
        Player.Jobs.Clear();Player.Jobs.AddRange(jobs);SecureLoad();Revision++;  // ↳ Leert Player.Jobs
    }  // ↳ Ende von SetGardenRoute
}  // ↳ Ende von Valley
