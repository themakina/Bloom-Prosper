using Bloom;
using System.Text.RegularExpressions;
namespace Tal;

public enum SeatWish { Easy, ShortWalk, Evening, Sunny, Shady }

[Flags] public enum SeatOmit { None=0, Lamp=1, Paving=2 }

public readonly record struct SeatRequest(SeatWish Wish,decimal? Limit=null,int Variant=0,SeatOmit Omit=SeatOmit.None,string Wanted="")
{
    internal bool Valid=>Enum.IsDefined(Wish)&&(Omit&~(SeatOmit.Lamp|SeatOmit.Paving))==0&&Variant is >=0 and <3&&
        (Limit==null||Limit>0&&Euro.Valid(Limit.Value))&&
        (Wanted==""||Wanted is "light" or "paved" or "litpath"&&Includes(Wanted));
    public string Goal=>Wish switch{SeatWish.Evening=>"Abendlicht",SeatWish.ShortWalk=>"Kurzer Hausweg",
        SeatWish.Sunny=>"Sonnige Lage",SeatWish.Shady=>"Schattige Lage",_=>"Pflegeleichter Sitzplatz"};
    public string Budget=>Limit is {} max?"bis "+Euro.Show(max):"ohne Preisgrenze";

    public bool Includes(string key)=>key switch{
        "litpath"=>Wanted=="litpath"&&Omit==SeatOmit.None,
        "light"=>(Omit&SeatOmit.Lamp)==0,"paved"=>(Omit&SeatOmit.Paving)==0,"plain"=>Wanted!="litpath",_=>false
    };
    public bool Matches(string key)=>Wanted==""||Wanted==key;
    public string Extras=>Wanted switch{
        "litpath"=>"Leuchte und Pflaster","light"=>"Leuchte","paved"=>"Pflaster",_=>""
    };
    public string Restrictions=>Omit switch{
        SeatOmit.Lamp=>"Ohne Leuchte",SeatOmit.Paving=>"Ohne Pflaster",
        SeatOmit.None=>"",_=>"Ohne Leuchte und Pflaster"
    };

    // Interpret only supported extras. An excluded item must never be shown
    // to the local model as a possible option, even if it is already in stock.
    static readonly Regex excluded=new(@"\b(?:ohne|kein(?:e|en|er|es)?)\s+(?<item>beleuchtung|abendlicht|licht|hofleuchte|leuchte|lampe|pflaster(?:ung|weg|zugang)?)(?:\s+(?:und|oder)\s+(?<item>beleuchtung|abendlicht|licht|hofleuchte|leuchte|lampe|pflaster(?:ung|weg|zugang)?))?\b",
        RegexOptions.CultureInvariant);
    static readonly Regex forTwo=new(@"\b(?:für\s+)?2\s*(?:personen|leute|sitzplätze|plätze)\b",RegexOptions.CultureInvariant);

    // Every available design seats two. Other quantities need clarification,
    // never an automatic conversion from people, metres or percentages to euros.
    public static bool TryRead(string request,out SeatRequest result){
        result=default;
        if(string.IsNullOrWhiteSpace(request)||request.Length>96)return false;
        string text=forTwo.Replace(request.Trim().ToLowerInvariant()," ",1).Trim().TrimEnd('.','!','?');
        bool Has(params string[] parts)=>parts.Any(text.Contains);
        if(!Has("sitz","terrasse","stuhl","bank","garten","schatten","schattig","sonne","sonnig","platz","pflegeleicht",
            "beleucht","abend","licht","pflaster","haus","kurz","nah","schirm","leuchte","lampe"))return false;
        decimal? limit=null;
        int start=text.IndexOfAny("0123456789".ToCharArray());
        if(start>=0){
            int end=start+1;
            while(end<text.Length&&(char.IsAsciiDigit(text[end])||text[end] is '.' or ','))end++;
            string pre=text[..start].TrimEnd(),post=text[end..].TrimStart();
            bool currency=post.StartsWith('€')||post=="euro"||post.StartsWith("euro ",StringComparison.Ordinal);
            if(!currency&&(post!=""||!Has("bis ","max.","maximal ","budget","höchstens "))||
                pre.EndsWith('-')||pre.EndsWith('+')||pre.EndsWith('−')||pre.EndsWith("ab",StringComparison.Ordinal)||
                Has("mindestens","mind. ")||Has("mehr als")&&!Has("nicht mehr als")||text[end..].Any(char.IsDigit)||
                !Euro.TryUnit(text[start..end],out decimal cap))return false;
            limit=cap;
        }else if(Has("€","euro","bis ","max.","maximal","budget","höchstens")||text.Any(char.IsDigit))return false;
        SeatOmit omit=SeatOmit.None;
        text=excluded.Replace(text,m=>{
            foreach(Capture item in m.Groups["item"].Captures)
                omit|=item.Value.StartsWith("pflaster",StringComparison.Ordinal)?SeatOmit.Paving:SeatOmit.Lamp;
            return " ";
        });
        bool lamp=Regex.IsMatch(text,@"\b(?:licht|abendlicht|hofleuchte|leuchte|lampe|beleucht\w*)\b");
        bool paving=Has("pflaster");
        if(Has("schattig","schatten")&&Has("sonnig","sonne ")||Has("ohne schirm","ohne sonnenschirm"))return false;
        string extra=lamp&&paving?"litpath":lamp?"light":paving?"paved":"";
        var wish=Valley.SeatingWish(text);
        if(wish==SeatWish.Evening&&Has("kurz","nah","haus"))wish=SeatWish.ShortWalk;
        result=new(wish,limit,Omit:omit,Wanted:extra);
        return result.Valid;
    }
}

public sealed class SeatDesign
{
    internal SeatDesign(string key,string name,string seal,Site[] parts,List<Cell> walk,decimal price,
        int lamps,string block,SeatRequest request,int shade,double metres){
        Request=request;Shade=shade;Metres=metres;
        Key=key;Name=name;Seal=seal;Parts=Array.AsReadOnly(parts);Walk=walk.AsReadOnly();
        Price=price;Lamps=lamps;Block=block;
    }
    internal string Seal {get;}
    public SeatRequest Request {get;}
    public int Shade {get;}
    public double Metres {get;}
    public string Key {get;}
    public string Name {get;}
    public IReadOnlyList<Site> Parts {get;}
    public IReadOnlyList<Cell> Walk {get;}
    public decimal Price {get;}
    public int Lamps {get;}
    public string Block {get;}
    public string Material=>Key switch{
        "litpath" when Lamps>0=>$"2 m² Pflaster · Leuchte 1 von {Lamps} aus Lager",
        "litpath"=>"2 m² Pflaster und Leuchte im Preis",
        "light" when Lamps>0=>$"Leuchte aus dem Lager · 1 von {Lamps}",
        "light"=>"Leuchte im Preis enthalten · Lager leer",
        "paved"=>"2 m² Pflaster im Preis enthalten",
        _=>"Sitzgruppe und Schirm inklusive"
    };
}

public sealed partial class Valley
{
    public static SeatWish SeatingWish(string request){
        string text=request.ToLowerInvariant();
        if(text.Contains("schatten")||text.Contains("schattig"))return SeatWish.Shady;
        if(text.Contains("sonnig")||text.Contains("sonne")&&!text.Contains("sonnenschirm"))return SeatWish.Sunny;
        if(text.Contains("ohne licht")||text.Contains("ohne leuchte"))return SeatWish.Easy;
        if(text.Contains("abend")||text.Contains("licht")||text.Contains("beleucht")||text.Contains("leuchte")||text.Contains("lampe"))return SeatWish.Evening;
        if(text.Contains("nah")||text.Contains("kurz")||text.Contains("haus")||text.Contains("weg")||text.Contains("pflaster"))return SeatWish.ShortWalk;
        return SeatWish.Easy;
    }

    // The existing yard gives a lower bound for each route. A future seat
    // can block a shortcut. Paving changes travel time, never its length.
    static double ApproachBound(Cell door,Dictionary<Cell,double> local,Cell home){
        if(local.TryGetValue(door,out double d))return d;
        int dx=Math.Abs(door.X-home.X),dz=Math.Abs(door.Z-home.Z);
        return Math.Max(12,Math.Max(dx,dz)+Math.Sqrt(2)*Math.Min(dx,dz));
    }
    Dictionary<Cell,double> HousePaths(Cell home){
        var distance=new Dictionary<Cell,double>{{home,0}};
        var open=new PriorityQueue<Cell,double>();
        open.Enqueue(home,0);
        while(open.TryDequeue(out var here,out double walked)){
            if(distance[here]<walked)continue;
            for(int x=-1;x<=1;x++)for(int z=-1;z<=1;z++){
                var next=here.Offset(x,z);
                if(!Map.Edge(here,next))continue;
                double length=walked+Map.Distance(here,next);
                if(length>12||distance.TryGetValue(next,out var old)&&old<=length)continue;
                distance[next]=length;
                open.Enqueue(next,length);
            }
        }
        return distance;
    }

    // The farm evaluates geometry, sunlight, route and payment. The model only
    // receives the approved variant names, never the freedom to place geometry.
    public IReadOnlyList<SeatDesign> SeatChoices(SeatWish wish)=>SeatOptions(new(wish));
    public IReadOnlyList<SeatDesign> SeatOptions(SeatRequest request){
        if(!request.Valid)return [];
        var centre=Home.Door;
        var occupied=S.Sites.SelectMany(b=>b.Cells()).ToHashSet();
        var entrances=S.Sites.Where(b=>b.Entrance).Select(b=>b.Door).ToHashSet();
        var people=S.People.Select(a=>a.At).ToHashSet();
        foreach(var a in S.People)if(a.Next is {} next)people.Add(next);
        var seeds=new List<(Site seat,int distance,int light,double bound)>();
        var sun=new Dictionary<Cell,int>();
        var wish=request.Wish;
        var local=wish==SeatWish.ShortWalk?HousePaths(centre):null;
        bool Free(Cell at)=>!occupied.Contains(at)&&Land(at)?.Owner==0;
        bool Fits(Site seat){
            for(int z=0;z<seat.D;z++)for(int x=0;x<seat.W;x++){
                var at=seat.At.Offset(x,z);
                if(!Free(at)||entrances.Contains(at)||people.Contains(at))return false;
            }
            return Level(seat);
        }
        // Opposite orientations share a footprint. Check it once for each pair.
        for(int z=-16;z<=16;z++)for(int x=-16;x<=16;x++){
            var at=centre.Offset(x,z);
            if(!Free(at))continue;
            for(int turn=0;turn<2;turn++){
                var shape=new Site(F.Next,"terrace",at,turn,0);
                if(!Fits(shape))continue;
                int light=0;
                if(wish is SeatWish.Sunny or SeatWish.Shady){
                    var point=CentreOf(shape);
                    if(!sun.TryGetValue(point,out light)){
                        var climate=ClimateAt(shape);
                        light=(int)Math.Round(climate.Shade*100);
                        sun.Add(point,light);
                    }
                    if(wish==SeatWish.Shady)light=100-light;
                }
                for(int i=turn;i<4;i+=2){
                    var seat=i==turn?shape:shape with{Dir=i};
                    if(!Free(seat.Door))continue;
                    int dx=Math.Abs(seat.Door.X-centre.X),dz=Math.Abs(seat.Door.Z-centre.Z);
                    double bound=local==null?0:ApproachBound(seat.Door,local,centre);
                    if(dx+dz>0)seeds.Add((seat,dx+dz,light,bound));
                }
            }
        }
        List<SeatDesign> choices=[];
        HashSet<(int Page,Cell At,int Dir)> chosen=[];
        foreach(string key in new[]{"paved","plain","light","litpath"}){
            if(!request.Includes(key))continue;
            bool near=wish==SeatWish.ShortWalk;
            int ideal=key=="paved"?1:key=="light"?6:9;
            var order=near?seeds.OrderBy(row=>row.bound):
                seeds.OrderBy(row=>row.light).ThenBy(row=>Math.Abs(row.distance-ideal));
            List<Site> shown=[];
            for(int page=0;page<=request.Variant;page++){
                SeatDesign? best=null;
                foreach(var (seat,_,_,bound) in order){
                    // Stop once even the existing yard offers no shorter route.
                    if(best!=null&&bound>=best.Metres-1e-8)break;
                    if(chosen.Contains((page,seat.At,seat.Dir))||
                       shown.Any(prev=>Math.Abs(prev.X-seat.X)+Math.Abs(prev.Z-seat.Z)<4))continue;
                    if(QuoteSeat(key,seat,request,out _) is not {} plan)continue;
                    if(best==null||plan.Metres<best.Metres-1e-8)best=plan;
                    if(!near)break;
                }
                if(best==null)break;
                var position=best.Parts[0];
                chosen.Add((page,position.At,position.Dir));
                shown.Add(position);
                if(page==request.Variant)choices.Add(best);
            }
        }
        string preferred=request.Wanted!=""?request.Wanted:
            wish switch{SeatWish.Evening=>"light",SeatWish.ShortWalk=>"paved",_=>"plain"};
        return choices.OrderBy(c=>c.Block!="").ThenByDescending(c=>c.Key==preferred).ThenBy(c=>c.Price).ToArray();
    }

    SeatDesign? QuoteSeat(string key,Site seat,SeatRequest request,out WayMap? roads){
        roads=null;
        if(!request.Valid||!request.Includes(key)||seat.Kind!="terrace"||seat.Owner!=0||seat.Id!=F.Next||!seat.ValidBays||seat.Angled)return null;
        Cell door=seat.Door;
        (int dx,int dz)=seat.Dir switch{0=>(0,1),1=>(-1,0),2=>(0,-1),_=>(1,0)};
        List<Site> parts=[seat];
        string name;
        switch(key){
            case "litpath":
            case "paved":
                name=key=="litpath"?"Leuchte und Pflaster":"Sitzgruppe · Pflasterzugang";
                parts.Add(new(F.Next+1,"path",door,0,0){Pavers=true});
                parts.Add(new(F.Next+2,"path",door.Offset(dx,dz),0,0){Pavers=true});
                if(key=="litpath")parts.Add(new(F.Next+3,"lamp",door.Offset(-dz,dx),0,0));
                break;
            case "light":
                name="Abendplatz · Hofleuchte";
                parts.Add(new(F.Next+1,"lamp",door.Offset(-dz,dx),0,0));
                break;
            case "plain":name="Pflegeleicht · Sonnenschirm";break;
            default:return null;
        }
        if(F.Next<1||(long)F.Next+parts.Count>=1_000_000_000)return null;
        for(int i=0;i<parts.Count;i++)parts[i]=parts[i] with{BuiltDay=ConstructionDay};
        var footprint=new HashSet<Cell>();
        foreach(var part in parts){
            if(part.Cells().Any(p=>!footprint.Add(p))||!CheckSite(part).Ok)return null;
        }
        var all=S.Sites.Concat(parts).ToList();
        roads=MapFor(all);
        if(!Accessible(roads,all)||roads.Find(Home.Door,door) is not {} walk||
            !roads.Connected(Home.Door,parts.Where(x=>!x.Solid).Select(x=>x.At)))return null;
        int lamps=InStore("lamp");
        decimal price=parts.Sum(p=>BuildCost(p,0));
        bool collecting=(key is "light" or "litpath")&&lamps==0&&PendingPurchase is {} order&&
            order.Slice(order.Delivered,order.Total()).Any(x=>x.Line.Key=="lamp");
        string block=request.Limit is {} cap&&price>cap?$"Preisgrenze um {Euro.Show(price-cap)} überschritten.":
            Busy?"Erst laufende Arbeiten abschließen.":collecting?"Bezahlte Leuchte zuerst abholen.":
            !Euro.Valid(F.Log.Cost+price)?"Buchungsrahmen ausgeschöpft.":
            price>F.Money?$"Es fehlen {Euro.Show(price-F.Money)}.":"";
        int shade=(int)Math.Round(ClimateAt(seat).Shade*100);
        double metres=0;var from=Home.Door;
        foreach(var next in walk){metres+=roads.Distance(from,next);from=next;}
        string seal=FormattableString.Invariant($"{Brain.Session}/{Revision}/{F.Day}/{F.Minutes:R}/{F.Next}/{F.Money}/{key}/{seat.At}/{seat.Dir}/{price}/{lamps}/{block}/{request.Wish}/{request.Limit}/{request.Variant}/{request.Omit}/{request.Wanted}/{shade}/{metres:R}");
        return new(key,name,seal,parts.ToArray(),walk,price,lamps,block,request,shade,metres);
    }

    public Result BuildSeat(SeatDesign plan){
        if(plan.Block!=""||QuoteSeat(plan.Key,plan.Parts[0],plan.Request,out var roads) is not {} checkedPlan||
            checkedPlan.Block!=""||checkedPlan.Seal!=plan.Seal||!checkedPlan.Parts.SequenceEqual(plan.Parts)||
            !checkedPlan.Walk.SequenceEqual(plan.Walk))
            return Result.No("Die Planung ist nicht mehr verfügbar. Erneut prüfen.");
        // As with BuildLine, pay once and install the checked group with one navigation update.
        Pay(ConstructionAccount,checkedPlan.Price,"seat");
        if((checkedPlan.Key is "light" or "litpath")&&checkedPlan.Lamps>0)S.Retail!.Installed++;
        S.Sites.AddRange(checkedPlan.Parts);F.Next+=checkedPlan.Parts.Count;
        Rebuild(roads);
        return Result.Yes($"{checkedPlan.Name} gebaut · −{Euro.Show(checkedPlan.Price)}");
    }
}

internal sealed class CreativeSeat:IBloomAdapter
{
    public ActionSpec Spec {get;}=new("creative.seat","creative",Pulse.Open,Authority.Propose,
        "Eigener Hof mit freier Fläche","Vorschau kostenlos","Sitzplatz passend zum Wunsch auswählen",
        "Kosten und Material vor dem Bau prüfen","Kein Bau durch das Modell",["space"],Priority:4);
    public Snapshot Read(Valley v,Intention i){
        var request=new SeatRequest((SeatWish)i.Grade,i.Ask==0?null:i.Ask,i.Round,(SeatOmit)i.Count,i.Item);
        if(i.Actor!=0||!request.Valid)return Snapshot.Refuse("Unbekannter Gartenwunsch.","Manuell auswählen.");
        var plans=v.SeatOptions(request).Where(p=>p.Block==""&&request.Matches(p.Key)).ToArray();
        if(plans.Length==0)return Snapshot.Refuse("Keine freie und bezahlbare Auswahl.","Kostenlose Vorschau oder Bauplanung verwenden.");
        var options=plans.Select(p=>new OptionNote(p.Key,p.Name+" · "+p.Material+" · Schatten "+p.Shade+" %",
            Total:p.Price,Metres:p.Metres)).ToArray();
        string goal=request.Goal+(request.Extras==""?"":" · "+request.Extras)+" · "+request.Budget+(request.Omit==0?"":" · "+request.Restrictions);
        return new(goal+" · freie Zugänge · Kasse "+Euro.Show(v.F.Money),"",goal+string.Join(';',plans.Select(p=>p.Seal)),
            options,options[0].Id,goal,"Vorschau ansehen, Kosten prüfen und selbst entscheiden.");
    }
    public Result Check(Valley v,Intention i,OptionNote choice)=>Result.Yes(choice.Label);
    public Result Execute(Valley v,Intention i,OptionNote choice)=>Result.No("Nur Vorschau. Bau persönlich bestätigen.");
}
