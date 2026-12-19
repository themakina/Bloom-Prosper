using Bloom;  // ↳ Importiert Bloom
using System.Text.RegularExpressions;  // ↳ Importiert System.Text.RegularExpressions
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public enum SeatWish { Easy, ShortWalk, Evening, Sunny, Shady }  // ↳ Definiert die Aufzählung SeatWish

[Flags] public enum SeatOmit { None=0, Lamp=1, Paving=2 }  // ↳ Definiert die Aufzählung SeatOmit

public readonly record struct SeatRequest(SeatWish Wish,decimal? Limit=null,int Variant=0,SeatOmit Omit=SeatOmit.None,string Wanted="")  // ↳ Definiert den Datensatz SeatRequest
{  // ↳ Beginn von SeatRequest
    internal bool Valid=>Enum.IsDefined(Wish)&&(Omit&~(SeatOmit.Lamp|SeatOmit.Paving))==0&&Variant is >=0 and <3&&  // ↳ Valid liefert Enum.IsDefined(Wish)&&(Omit&~(SeatOmit…
        (Limit==null||Limit>0&&Euro.Valid(Limit.Value))&&  // ↳ Ergänzt die Deklaration von Valid
        (Wanted==""||Wanted is "light" or "paved" or "litpath"&&Includes(Wanted));  // ↳ Ergänzt die Deklaration von Valid
    public string Goal=>Wish switch{SeatWish.Evening=>"Abendlicht",SeatWish.ShortWalk=>"Kurzer Hausweg",  // ↳ Goal liefert den passenden Fall für Wish
        SeatWish.Sunny=>"Sonnige Lage",SeatWish.Shady=>"Schattige Lage",_=>"Pflegeleichter Sitzplatz"};  // ↳ Für SeatWish.Sunny gilt "Sonnige Lage"
    public string Budget=>Limit is {} max?"bis "+Euro.Show(max):"ohne Preisgrenze";  // ↳ Budget liefert je nach Limit is {} max entweder "bis "+Euro.Show… oder "ohne Preisgrenze…

    public bool Includes(string key)=>key switch{  // ↳ Includes liefert den passenden Fall für key
        "litpath"=>Wanted=="litpath"&&Omit==SeatOmit.None,  // ↳ Für "litpath" gilt Wanted=="litpath"&&Omit==SeatOmit.None
        "light"=>(Omit&SeatOmit.Lamp)==0,"paved"=>(Omit&SeatOmit.Paving)==0,"plain"=>Wanted!="litpath",_=>false  // ↳ Für "light" gilt (Omit&SeatOmit.Lamp)==0
    };  // ↳ Ende von Includes
    public bool Matches(string key)=>Wanted==""||Wanted==key;  // ↳ Matches liefert Wanted==""||Wanted==key
    public string Extras=>Wanted switch{  // ↳ Extras liefert den passenden Fall für Wanted
        "litpath"=>"Leuchte und Pflaster","light"=>"Leuchte","paved"=>"Pflaster",_=>""  // ↳ Für "litpath" gilt "Leuchte und Pflaster"
    };  // ↳ Ende von Extras
    public string Restrictions=>Omit switch{  // ↳ Restrictions liefert den passenden Fall für Omit
        SeatOmit.Lamp=>"Ohne Leuchte",SeatOmit.Paving=>"Ohne Pflaster",  // ↳ Für SeatOmit.Lamp gilt "Ohne Leuchte"
        SeatOmit.None=>"",_=>"Ohne Leuchte und Pflaster"  // ↳ Für SeatOmit.None gilt ""
    };  // ↳ Ende von Restrictions

    // Interpret only supported extras. An excluded item must never be shown
    // to the local model as a possible option, even if it is already in stock.
    static readonly Regex excluded=new(@"\b(?:ohne|kein(?:e|en|er|es)?)\s+(?<item>beleuchtung|abendlicht|licht|hofleuchte|leuchte|lampe|pflaster(?:ung|weg|zugang)?)(?:\s+(?:und|oder)\s+(?<item>beleuchtung|abendlicht|licht|hofleuchte|leuchte|lampe|pflaster(?:ung|weg|zugang)?))?\b",  // ↳ Initialisiert excluded mit eine neue Instanz mit (@"\b(?:ohne|kein(?:e|en|er|es)?)\s+…
        RegexOptions.CultureInvariant);  // ↳ Übergibt RegexOptions.CultureInvariant
    static readonly Regex forTwo=new(@"\b(?:für\s+)?2\s*(?:personen|leute|sitzplätze|plätze)\b",RegexOptions.CultureInvariant);  // ↳ Initialisiert forTwo mit eine neue Instanz mit (@"\b(?:für\s+)?2\s*(?:personen|leute|sitz…

    // Every available design seats two. Other quantities need clarification,
    // never an automatic conversion from people, metres or percentages to euros.
    public static bool TryRead(string request,out SeatRequest result){  // ↳ Definiert TryRead mit Rückgabetyp bool
        result=default;  // ↳ Setzt result auf default
        if(string.IsNullOrWhiteSpace(request)||request.Length>96)return false;  // ↳ Liefert false, falls string.IsNullOrWhiteSpace(request…
        string text=forTwo.Replace(request.Trim().ToLowerInvariant()," ",1).Trim().TrimEnd('.','!','?');  // ↳ Initialisiert text mit forTwo.Replace(request.Trim()…
        bool Has(params string[] parts)=>parts.Any(text.Contains);  // ↳ Definiert die lokale Funktion Has
        if(!Has("sitz","terrasse","stuhl","bank","garten","schatten","schattig","sonne","sonnig","platz","pflegeleicht",  // ↳ Liefert false, falls !Has("sitz","terrasse","stuhl","bank"…
            "beleucht","abend","licht","pflaster","haus","kurz","nah","schirm","leuchte","lampe"))return false;  // ↳ Übergibt "beleucht"
        decimal? limit=null;  // ↳ Initialisiert limit mit null
        int start=text.IndexOfAny("0123456789".ToCharArray());  // ↳ Initialisiert start mit text.IndexOfAny("0123456789".ToCharArray()…
        if(start>=0){  // ↳ Führt den Zweig aus, wenn start>=0
            int end=start+1;  // ↳ Initialisiert end mit start+1
            while(end<text.Length&&(char.IsAsciiDigit(text[end])||text[end] is '.' or ','))end++;  // ↳ Wiederholt den Block, solange end<text.Length&&(char.IsAsciiDigit(text…
            string pre=text[..start].TrimEnd(),post=text[end..].TrimStart();  // ↳ Legt pre, post vom Typ string an
            bool currency=post.StartsWith('€')||post=="euro"||post.StartsWith("euro ",StringComparison.Ordinal);  // ↳ Initialisiert currency mit post.StartsWith('€')||post=="euro"||post…
            if(!currency&&(post!=""||!Has("bis ","max.","maximal ","budget","höchstens "))||  // ↳ Liefert false, falls !currency&&(post!=""||!Has("bis ","max."…
                pre.EndsWith('-')||pre.EndsWith('+')||pre.EndsWith('−')||pre.EndsWith("ab",StringComparison.Ordinal)||  // ↳ Ruft pre.EndsWith mit '-' auf
                Has("mindestens","mind. ")||Has("mehr als")&&!Has("nicht mehr als")||text[end..].Any(char.IsDigit)||  // ↳ Ruft Has auf
                !Euro.TryUnit(text[start..end],out decimal cap))return false;  // ↳ Ergänzt die Bedingung !currency&&(post!=""||!Has("bis ","max."…
            limit=cap;  // ↳ Setzt limit auf cap
        }else if(Has("€","euro","bis ","max.","maximal","budget","höchstens")||text.Any(char.IsDigit))return false;  // ↳ Ende von Bedingung start>=0
        SeatOmit omit=SeatOmit.None;  // ↳ Initialisiert omit mit SeatOmit.None
        text=excluded.Replace(text,m=>{  // ↳ Setzt text auf excluded.Replace(text,m=>{ foreach(Capture…
            foreach(Capture item in m.Groups["item"].Captures)  // ↳ Verarbeitet jedes item aus m.Groups["item"].Captures
                omit|=item.Value.StartsWith("pflaster",StringComparison.Ordinal)?SeatOmit.Paving:SeatOmit.Lamp;  // ↳ Aktualisiert omit über |= mit item.Value.StartsWith…
            return " ";  // ↳ Liefert " "
        });  // ↳ Ende von anonyme Funktion
        bool lamp=Regex.IsMatch(text,@"\b(?:licht|abendlicht|hofleuchte|leuchte|lampe|beleucht\w*)\b");  // ↳ Initialisiert lamp mit Regex.IsMatch(text,@"\b…
        bool paving=Has("pflaster");  // ↳ Initialisiert paving mit Has("pflaster")
        if(Has("schattig","schatten")&&Has("sonnig","sonne ")||Has("ohne schirm","ohne sonnenschirm"))return false;  // ↳ Liefert false, falls Has("schattig","schatten")&&Has("sonnig"…
        string extra=lamp&&paving?"litpath":lamp?"light":paving?"paved":"";  // ↳ Initialisiert extra mit je nach lamp&&paving entweder "litpath" oder lamp?"light":pavi…
        var wish=Valley.SeatingWish(text);  // ↳ Initialisiert wish mit Valley.SeatingWish(text)
        if(wish==SeatWish.Evening&&Has("kurz","nah","haus"))wish=SeatWish.ShortWalk;  // ↳ Setzt wish auf SeatWish.ShortWalk, falls wish==SeatWish.Evening&&Has("kurz","nah"…
        result=new(wish,limit,Omit:omit,Wanted:extra);  // ↳ Setzt result auf eine neue Instanz mit (wish,limit,Omit:omit,Wanted:extra)
        return result.Valid;  // ↳ Liefert result.Valid
    }  // ↳ Ende von TryRead
}  // ↳ Ende von SeatRequest

public sealed class SeatDesign  // ↳ Definiert die Klasse SeatDesign
{  // ↳ Beginn von SeatDesign
    internal SeatDesign(string key,string name,string seal,Site[] parts,List<Cell> walk,decimal price,  // ↳ Initialisiert eine Instanz von SeatDesign
        int lamps,string block,SeatRequest request,int shade,double metres){  // ↳ Übernimmt lamps vom Typ int
        Request=request;Shade=shade;Metres=metres;  // ↳ Setzt Request auf request
        Key=key;Name=name;Seal=seal;Parts=Array.AsReadOnly(parts);Walk=walk.AsReadOnly();  // ↳ Setzt Key auf key
        Price=price;Lamps=lamps;Block=block;  // ↳ Setzt Price auf price
    }  // ↳ Ende von SeatDesign
    internal string Seal {get;}  // ↳ Definiert die Eigenschaft Seal vom Typ string
    public SeatRequest Request {get;}  // ↳ Definiert die Eigenschaft Request vom Typ SeatRequest
    public int Shade {get;}  // ↳ Definiert die Eigenschaft Shade vom Typ int
    public double Metres {get;}  // ↳ Definiert die Eigenschaft Metres vom Typ double
    public string Key {get;}  // ↳ Definiert die Eigenschaft Key vom Typ string
    public string Name {get;}  // ↳ Definiert die Eigenschaft Name vom Typ string
    public IReadOnlyList<Site> Parts {get;}  // ↳ Definiert die Eigenschaft Parts vom Typ IReadOnlyList<Site>
    public IReadOnlyList<Cell> Walk {get;}  // ↳ Definiert die Eigenschaft Walk vom Typ IReadOnlyList<Cell>
    public decimal Price {get;}  // ↳ Definiert die Eigenschaft Price vom Typ decimal
    public int Lamps {get;}  // ↳ Definiert die Eigenschaft Lamps vom Typ int
    public string Block {get;}  // ↳ Definiert die Eigenschaft Block vom Typ string
    public string Material=>Key switch{  // ↳ Material liefert den passenden Fall für Key
        "litpath" when Lamps>0=>$"2 m² Pflaster · Leuchte 1 von {Lamps} aus Lager",  // ↳ Für "litpath" gilt $"2 m² Pflaster · Leuchte 1 von {Lamps}…
        "litpath"=>"2 m² Pflaster und Leuchte im Preis",  // ↳ Für "litpath" gilt "2 m² Pflaster und Leuchte im Preis"
        "light" when Lamps>0=>$"Leuchte aus dem Lager · 1 von {Lamps}",  // ↳ Für "light" gilt $"Leuchte aus dem Lager · 1 von {Lamps}"
        "light"=>"Leuchte im Preis enthalten · Lager leer",  // ↳ Für "light" gilt "Leuchte im Preis enthalten · Lager leer"
        "paved"=>"2 m² Pflaster im Preis enthalten",  // ↳ Für "paved" gilt "2 m² Pflaster im Preis enthalten"
        _=>"Sitzgruppe und Schirm inklusive"  // ↳ Für _ gilt "Sitzgruppe und Schirm inklusive"
    };  // ↳ Ende von Material
}  // ↳ Ende von SeatDesign

public sealed partial class Valley  // ↳ Definiert die Klasse Valley
{  // ↳ Beginn von Valley
    public static SeatWish SeatingWish(string request){  // ↳ Definiert SeatingWish mit Rückgabetyp SeatWish
        string text=request.ToLowerInvariant();  // ↳ Initialisiert text mit request.ToLowerInvariant()
        if(text.Contains("schatten")||text.Contains("schattig"))return SeatWish.Shady;  // ↳ Liefert SeatWish.Shady, falls text.Contains("schatten")||text.Contains…
        if(text.Contains("sonnig")||text.Contains("sonne")&&!text.Contains("sonnenschirm"))return SeatWish.Sunny;  // ↳ Liefert SeatWish.Sunny, falls text.Contains("sonnig")||text.Contains…
        if(text.Contains("ohne licht")||text.Contains("ohne leuchte"))return SeatWish.Easy;  // ↳ Liefert SeatWish.Easy, falls text.Contains("ohne licht")||text…
        if(text.Contains("abend")||text.Contains("licht")||text.Contains("beleucht")||text.Contains("leuchte")||text.Contains("lampe"))return SeatWish.Evening;  // ↳ Liefert SeatWish.Evening, falls text.Contains("abend")||text.Contains…
        if(text.Contains("nah")||text.Contains("kurz")||text.Contains("haus")||text.Contains("weg")||text.Contains("pflaster"))return SeatWish.ShortWalk;  // ↳ Liefert SeatWish.ShortWalk, falls text.Contains("nah")||text.Contains…
        return SeatWish.Easy;  // ↳ Liefert SeatWish.Easy
    }  // ↳ Ende von SeatingWish

    // The existing yard gives a lower bound for each route. A future seat
    // can block a shortcut. Paving changes travel time, never its length.
    static double ApproachBound(Cell door,Dictionary<Cell,double> local,Cell home){  // ↳ Definiert ApproachBound mit Rückgabetyp double
        if(local.TryGetValue(door,out double d))return d;  // ↳ Liefert d, falls local.TryGetValue(door,out double d)
        int dx=Math.Abs(door.X-home.X),dz=Math.Abs(door.Z-home.Z);  // ↳ Legt dx, dz vom Typ int an
        return Math.Max(12,Math.Max(dx,dz)+Math.Sqrt(2)*Math.Min(dx,dz));  // ↳ Liefert den größeren Wert aus (12,Math.Max(dx,dz)+Math.Sqrt(2)*Math.Min…
    }  // ↳ Ende von ApproachBound
    Dictionary<Cell,double> HousePaths(Cell home){  // ↳ Definiert HousePaths mit Rückgabetyp Dictionary<Cell,double>
        var distance=new Dictionary<Cell,double>{{home,0}};  // ↳ Initialisiert distance mit ein neues Objekt vom Typ Dictionary<Cell,double>
        var open=new PriorityQueue<Cell,double>();  // ↳ Initialisiert open mit ein neues Objekt vom Typ PriorityQueue<Cell,double>
        open.Enqueue(home,0);  // ↳ Ruft open.Enqueue auf
        while(open.TryDequeue(out var here,out double walked)){  // ↳ Wiederholt den Block, solange open.TryDequeue(out var here,out double…
            if(distance[here]<walked)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls distance[here]<walked
            for(int x=-1;x<=1;x++)for(int z=-1;z<=1;z++){  // ↳ Wiederholt den Schritt, solange x<=1
                var next=here.Offset(x,z);  // ↳ Initialisiert next mit here.Offset(x,z)
                if(!Map.Edge(here,next))continue;  // ↳ Wechselt zum nächsten Durchlauf, falls !Map.Edge(here,next)
                double length=walked+Map.Distance(here,next);  // ↳ Initialisiert length mit walked+Map.Distance(here,next)
                if(length>12||distance.TryGetValue(next,out var old)&&old<=length)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls length>12||distance.TryGetValue(next,out…
                distance[next]=length;  // ↳ Setzt distance[next] auf length
                open.Enqueue(next,length);  // ↳ Ruft open.Enqueue auf
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von while-Schleife
        return distance;  // ↳ Liefert distance
    }  // ↳ Ende von HousePaths

    // The farm evaluates geometry, sunlight, route and payment. The model only
    // receives the approved variant names, never the freedom to place geometry.
    public IReadOnlyList<SeatDesign> SeatChoices(SeatWish wish)=>SeatOptions(new(wish));  // ↳ SeatChoices liefert SeatOptions(new(wish))
    public IReadOnlyList<SeatDesign> SeatOptions(SeatRequest request){  // ↳ Definiert SeatOptions mit Rückgabetyp IReadOnlyList<SeatDesign>
        if(!request.Valid)return [];  // ↳ Liefert [], falls !request.Valid
        var centre=Home.Door;  // ↳ Initialisiert centre mit Home.Door
        var occupied=S.Sites.SelectMany(b=>b.Cells()).ToHashSet();  // ↳ Initialisiert occupied mit S.Sites.SelectMany(b=>b.Cells()).ToHashSet…
        var entrances=S.Sites.Where(b=>b.Entrance).Select(b=>b.Door).ToHashSet();  // ↳ Initialisiert entrances mit S.Sites.Where(b=>b.Entrance).Select(b=>b…
        var people=S.People.Select(a=>a.At).ToHashSet();  // ↳ Initialisiert people mit S.People.Select(a=>a.At).ToHashSet()
        foreach(var a in S.People)if(a.Next is {} next)people.Add(next);  // ↳ Verarbeitet jedes a aus S.People
        var seeds=new List<(Site seat,int distance,int light,double bound)>();  // ↳ Initialisiert seeds mit ein neues Objekt vom Typ List<(Site seat,int distance,int light…
        var sun=new Dictionary<Cell,int>();  // ↳ Initialisiert sun mit ein neues Objekt vom Typ Dictionary<Cell,int>
        var wish=request.Wish;  // ↳ Initialisiert wish mit request.Wish
        var local=wish==SeatWish.ShortWalk?HousePaths(centre):null;  // ↳ Initialisiert local mit je nach wish==SeatWish.ShortWalk entweder HousePaths(centre… oder null
        bool Free(Cell at)=>!occupied.Contains(at)&&Land(at)?.Owner==0;  // ↳ Definiert die lokale Funktion Free
        bool Fits(Site seat){  // ↳ Definiert die lokale Funktion Fits
            for(int z=0;z<seat.D;z++)for(int x=0;x<seat.W;x++){  // ↳ Wiederholt den Schritt, solange z<seat.D
                var at=seat.At.Offset(x,z);  // ↳ Initialisiert at mit seat.At.Offset(x,z)
                if(!Free(at)||entrances.Contains(at)||people.Contains(at))return false;  // ↳ Liefert false, falls !Free(at)||entrances.Contains(at…
            }  // ↳ Ende von Zählschleife
            return Level(seat);  // ↳ Liefert Level(seat)
        }  // ↳ Ende von Fits
        // Opposite orientations share a footprint. Check it once for each pair.
        for(int z=-16;z<=16;z++)for(int x=-16;x<=16;x++){  // ↳ Wiederholt den Schritt, solange z<=16
            var at=centre.Offset(x,z);  // ↳ Initialisiert at mit centre.Offset(x,z)
            if(!Free(at))continue;  // ↳ Wechselt zum nächsten Durchlauf, falls !Free(at)
            for(int turn=0;turn<2;turn++){  // ↳ Wiederholt den Schritt, solange turn<2
                var shape=new Site(F.Next,"terrace",at,turn,0);  // ↳ Initialisiert shape mit ein neues Objekt vom Typ Site
                if(!Fits(shape))continue;  // ↳ Wechselt zum nächsten Durchlauf, falls !Fits(shape)
                int light=0;  // ↳ Initialisiert light mit 0
                if(wish is SeatWish.Sunny or SeatWish.Shady){  // ↳ Führt den Zweig aus, wenn wish is SeatWish.Sunny or SeatWish.Shady
                    var point=CentreOf(shape);  // ↳ Initialisiert point mit CentreOf(shape)
                    if(!sun.TryGetValue(point,out light)){  // ↳ Führt den Zweig aus, wenn !sun.TryGetValue(point,out light)
                        var climate=ClimateAt(shape);  // ↳ Initialisiert climate mit ClimateAt(shape)
                        light=(int)Math.Round(climate.Shade*100);  // ↳ Setzt light auf (int)Math.Round(climate.Shade*100)
                        sun.Add(point,light);  // ↳ Ergänzt point in sun
                    }  // ↳ Ende von Bedingung !sun.TryGetValue(point,out light…
                    if(wish==SeatWish.Shady)light=100-light;  // ↳ Setzt light auf 100-light, falls wish==SeatWish.Shady
                }  // ↳ Ende von Bedingung wish is SeatWish.Sunny or…
                for(int i=turn;i<4;i+=2){  // ↳ Wiederholt den Schritt, solange i<4
                    var seat=i==turn?shape:shape with{Dir=i};  // ↳ Initialisiert seat mit je nach i==turn entweder shape oder shape with{Dir=i}
                    if(!Free(seat.Door))continue;  // ↳ Wechselt zum nächsten Durchlauf, falls !Free(seat.Door)
                    int dx=Math.Abs(seat.Door.X-centre.X),dz=Math.Abs(seat.Door.Z-centre.Z);  // ↳ Legt dx, dz vom Typ int an
                    double bound=local==null?0:ApproachBound(seat.Door,local,centre);  // ↳ Initialisiert bound mit je nach local==null entweder 0 oder ApproachBound…
                    if(dx+dz>0)seeds.Add((seat,dx+dz,light,bound));  // ↳ Ergänzt (seat,dx+dz,light,bound) in seeds, falls dx+dz>0
                }  // ↳ Ende von Zählschleife
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Zählschleife
        List<SeatDesign> choices=[];  // ↳ Initialisiert choices mit []
        HashSet<(int Page,Cell At,int Dir)> chosen=[];  // ↳ Initialisiert chosen mit []
        foreach(string key in new[]{"paved","plain","light","litpath"}){  // ↳ Verarbeitet jedes key aus new[]{"paved","plain","light","litpath"}
            if(!request.Includes(key))continue;  // ↳ Wechselt zum nächsten Durchlauf, falls !request.Includes(key)
            bool near=wish==SeatWish.ShortWalk;  // ↳ Initialisiert near mit wish==SeatWish.ShortWalk
            int ideal=key=="paved"?1:key=="light"?6:9;  // ↳ Initialisiert ideal mit je nach key=="paved" entweder 1 oder key=="light"?6:9
            var order=near?seeds.OrderBy(row=>row.bound):  // ↳ Initialisiert order mit je nach near entweder seeds.OrderBy(row… oder seeds.OrderBy(row…
                seeds.OrderBy(row=>row.light).ThenBy(row=>Math.Abs(row.distance-ideal));  // ↳ Ruft ThenBy auf
            List<Site> shown=[];  // ↳ Initialisiert shown mit []
            for(int page=0;page<=request.Variant;page++){  // ↳ Wiederholt den Schritt, solange page<=request.Variant
                SeatDesign? best=null;  // ↳ Initialisiert best mit null
                foreach(var (seat,_,_,bound) in order){  // ↳ Setzt SeatOptions fort
                    // Stop once even the existing yard offers no shorter route.
                    if(best!=null&&bound>=best.Metres-1e-8)break;  // ↳ Verlässt den aktuellen Fall oder die Schleife, falls best!=null&&bound>=best.Metres-1e-8
                    if(chosen.Contains((page,seat.At,seat.Dir))||  // ↳ Wechselt zum nächsten Durchlauf, falls chosen.Contains((page,seat.At,seat.Dir)…
                       shown.Any(prev=>Math.Abs(prev.X-seat.X)+Math.Abs(prev.Z-seat.Z)<4))continue;  // ↳ Ruft shown.Any auf
                    if(QuoteSeat(key,seat,request,out _) is not {} plan)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls QuoteSeat(key,seat,request,out _) is not…
                    if(best==null||plan.Metres<best.Metres-1e-8)best=plan;  // ↳ Setzt best auf plan, falls best==null||plan.Metres<best.Metres-1e-8
                    if(!near)break;  // ↳ Verlässt den aktuellen Fall oder die Schleife, falls !near
                }  // ↳ Ende von Zählschleife
                if(best==null)break;  // ↳ Verlässt den aktuellen Fall oder die Schleife, falls best==null
                var position=best.Parts[0];  // ↳ Initialisiert position mit best.Parts[0]
                chosen.Add((page,position.At,position.Dir));  // ↳ Ergänzt (page,position.At,position.Dir) in chosen
                shown.Add(position);  // ↳ Ergänzt position in shown
                if(page==request.Variant)choices.Add(best);  // ↳ Ergänzt best in choices, falls page==request.Variant
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Schleife über new[]{"paved","plain"…
        string preferred=request.Wanted!=""?request.Wanted:  // ↳ Initialisiert preferred mit je nach request.Wanted!="" entweder request.Wanted oder wish switch{SeatW…
            wish switch{SeatWish.Evening=>"light",SeatWish.ShortWalk=>"paved",_=>"plain"};  // ↳ Ergänzt den Wert für preferred
        return choices.OrderBy(c=>c.Block!="").ThenByDescending(c=>c.Key==preferred).ThenBy(c=>c.Price).ToArray();  // ↳ Liefert ein Array aus choices.OrderBy(c=>c.Block!="")…
    }  // ↳ Ende von SeatOptions

    SeatDesign? QuoteSeat(string key,Site seat,SeatRequest request,out WayMap? roads){  // ↳ Definiert QuoteSeat mit Rückgabetyp SeatDesign?
        roads=null;  // ↳ Setzt roads auf null
        if(!request.Valid||!request.Includes(key)||seat.Kind!="terrace"||seat.Owner!=0||seat.Chairs!=null||seat.Id!=F.Next||!seat.ValidBays||seat.Angled)return null;  // ↳ Liefert null, falls !request.Valid||!request.Includes(key…
        Cell door=seat.Door;  // ↳ Initialisiert door mit seat.Door
        (int dx,int dz)=seat.Dir switch{0=>(0,1),1=>(-1,0),2=>(0,-1),_=>(1,0)};  // ↳ Setzt (int dx,int dz) auf den passenden Fall für seat.Dir
        List<Site> parts=[seat];  // ↳ Initialisiert parts mit [seat]
        string name;  // ↳ Legt name vom Typ string an
        switch(key){  // ↳ Wählt den Fall für key
            case "litpath":  // ↳ Behandelt den Wert "litpath"
            case "paved":  // ↳ Behandelt den Wert "paved"
                name=key=="litpath"?"Leuchte und Pflaster":"Sitzgruppe · Pflasterzugang";  // ↳ Setzt name auf je nach key=="litpath" entweder "Leuchte und… oder "Sitzgruppe ·…
                parts.Add(new(F.Next+1,"path",door,0,0){Pavers=true});  // ↳ Ergänzt new(F.Next+1,"path",door,0,0… in parts
                parts.Add(new(F.Next+2,"path",door.Offset(dx,dz),0,0){Pavers=true});  // ↳ Ergänzt new(F.Next+2,"path",door.Offset… in parts
                if(key=="litpath")parts.Add(new(F.Next+3,"lamp",door.Offset(-dz,dx),0,0));  // ↳ Ergänzt new(F.Next+3,"lamp",door.Offset… in parts, falls key=="litpath"
                break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
            case "light":  // ↳ Behandelt den Wert "light"
                name="Abendplatz · Hofleuchte";  // ↳ Setzt name auf "Abendplatz · Hofleuchte"
                parts.Add(new(F.Next+1,"lamp",door.Offset(-dz,dx),0,0));  // ↳ Ergänzt new(F.Next+1,"lamp",door.Offset… in parts
                break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
            case "plain":name="Pflegeleicht · Sonnenschirm";break;  // ↳ Behandelt den Wert "plain"
            default:return null;  // ↳ Behandelt alle übrigen Werte
        }  // ↳ Ende von Fallunterscheidung für key
        if(F.Next<1||(long)F.Next+parts.Count>=1_000_000_000)return null;  // ↳ Liefert null, falls F.Next<1||(long)F.Next+parts.Count>…
        for(int i=0;i<parts.Count;i++)parts[i]=parts[i] with{BuiltDay=ConstructionDay};  // ↳ Wiederholt den Schritt, solange i<parts.Count
        var footprint=new HashSet<Cell>();  // ↳ Initialisiert footprint mit ein neues Objekt vom Typ HashSet<Cell>
        foreach(var part in parts){  // ↳ Verarbeitet jedes part aus parts
            if(part.Cells().Any(p=>!footprint.Add(p))||!CheckSite(part).Ok)return null;  // ↳ Liefert null, falls part.Cells().Any(p=>!footprint.Add(p)…
        }  // ↳ Ende von Schleife über parts
        var all=S.Sites.Concat(parts).ToList();  // ↳ Initialisiert all mit eine Liste aus S.Sites.Concat(parts)
        roads=MapFor(all);  // ↳ Setzt roads auf MapFor(all)
        if(!Accessible(roads,all)||roads.Find(Home.Door,door) is not {} walk||  // ↳ Liefert null, falls !Accessible(roads,all)||roads.Find(Home…
            !roads.Connected(Home.Door,parts.Where(x=>!x.Solid).Select(x=>x.At)))return null;  // ↳ Ergänzt die Bedingung !Accessible(roads,all)||roads.Find(Home…
        int lamps=InStore("lamp");  // ↳ Initialisiert lamps mit InStore("lamp")
        decimal price=parts.Sum(p=>BuildCost(p,0));  // ↳ Initialisiert price mit die Summe für parts
        bool collecting=(key is "light" or "litpath")&&lamps==0&&PendingPurchase is {} order&&  // ↳ Initialisiert collecting mit (key is "light" or "litpath")&&lamps=…
            order.Slice(order.Delivered,order.Total()).Any(x=>x.Line.Key=="lamp");  // ↳ Ruft Any mit x=>x.Line.Key=="lamp" auf
        string block=request.Limit is {} cap&&price>cap?$"Preisgrenze um {Euro.Show(price-cap)} überschritten.":  // ↳ Initialisiert block mit je nach request.Limit is {}… entweder $"Preisgrenze um… oder Busy?"Erst…
            Busy?"Erst laufende Arbeiten abschließen.":collecting?"Bezahlte Leuchte zuerst abholen.":  // ↳ Ergänzt den Wert für block
            !Euro.Valid(F.Log.Cost+price)?"Buchungsrahmen ausgeschöpft.":  // ↳ Ergänzt den Wert für block
            price>F.Money?$"Es fehlen {Euro.Show(price-F.Money)}.":"";  // ↳ Verknüpft die Teilausdrücke mit >
        int shade=(int)Math.Round(ClimateAt(seat).Shade*100);  // ↳ Initialisiert shade mit (int)Math.Round(ClimateAt(seat).Shade*100)
        double metres=0;var from=Home.Door;  // ↳ Initialisiert metres mit 0
        foreach(var next in walk){metres+=roads.Distance(from,next);from=next;}  // ↳ Verarbeitet jedes next aus walk
        string seal=FormattableString.Invariant($"{Brain.Session}/{Revision}/{F.Day}/{F.Minutes:R}/{F.Next}/{F.Money}/{key}/{seat.At}/{seat.Dir}/{price}/{lamps}/{block}/{request.Wish}/{request.Limit}/{request.Variant}/{request.Omit}/{request.Wanted}/{shade}/{metres:R}");  // ↳ Initialisiert seal mit FormattableString.Invariant($"{Brain…
        return new(key,name,seal,parts.ToArray(),walk,price,lamps,block,request,shade,metres);  // ↳ Liefert eine neue Instanz mit (key,name,seal,parts.ToArray(),walk,price…
    }  // ↳ Ende von QuoteSeat

    public Result BuildSeat(SeatDesign plan){  // ↳ Definiert BuildSeat mit Rückgabetyp Result
        if(plan.Block!=""||QuoteSeat(plan.Key,plan.Parts[0],plan.Request,out var roads) is not {} checkedPlan||  // ↳ Liefert Result.No("Die Planung ist nicht mehr…, falls plan.Block!=""||QuoteSeat(plan.Key,plan…
            checkedPlan.Block!=""||checkedPlan.Seal!=plan.Seal||!checkedPlan.Parts.SequenceEqual(plan.Parts)||  // ↳ Verknüpft die Teilausdrücke mit !=
            !checkedPlan.Walk.SequenceEqual(plan.Walk))  // ↳ Ergänzt die Bedingung plan.Block!=""||QuoteSeat(plan.Key,plan…
            return Result.No("Die Planung ist nicht mehr verfügbar. Erneut prüfen.");  // ↳ Liefert Result.No("Die Planung ist nicht mehr…
        // As with BuildLine, pay once and install the checked group with one navigation update.
        Pay(ConstructionAccount,checkedPlan.Price,"seat");  // ↳ Ruft Pay auf
        if((checkedPlan.Key is "light" or "litpath")&&checkedPlan.Lamps>0)S.Retail!.Installed++;  // ↳ Erhöht S.Retail!.Installed um eins, falls (checkedPlan.Key is "light" or "litpath"…
        S.Sites.AddRange(checkedPlan.Parts);F.Next+=checkedPlan.Parts.Count;  // ↳ Ruft S.Sites.AddRange mit checkedPlan.Parts auf
        Rebuild(roads);  // ↳ Ruft Rebuild mit roads auf
        return Result.Yes($"{checkedPlan.Name} gebaut · −{Euro.Show(checkedPlan.Price)}");  // ↳ Liefert Result.Yes($"{checkedPlan.Name} gebaut ·…
    }  // ↳ Ende von BuildSeat
}  // ↳ Ende von Valley

internal sealed class CreativeSeat:IBloomAdapter  // ↳ Definiert die Klasse CreativeSeat mit IBloomAdapter
{  // ↳ Beginn von CreativeSeat
    public ActionSpec Spec {get;}=new("creative.seat","creative",Pulse.Open,Authority.Propose,  // ↳ Definiert die Eigenschaft Spec vom Typ ActionSpec
        "Eigener Hof mit freier Fläche","Vorschau kostenlos","Sitzplatz passend zum Wunsch auswählen",  // ↳ Übergibt "Eigener Hof mit freier Fläche"
        "Kosten und Material vor dem Bau prüfen","Kein Bau durch das Modell",["space"],Priority:4);  // ↳ Übergibt "Kosten und Material vor dem Bau prüfen"
    public Snapshot Read(Valley v,Intention i){  // ↳ Definiert Read mit Rückgabetyp Snapshot
        var request=new SeatRequest((SeatWish)i.Grade,i.Ask==0?null:i.Ask,i.Round,(SeatOmit)i.Count,i.Item);  // ↳ Initialisiert request mit ein neues Objekt vom Typ SeatRequest
        if(i.Actor!=0||!request.Valid)return Snapshot.Refuse("Unbekannter Gartenwunsch.","Manuell auswählen.");  // ↳ Liefert Snapshot.Refuse("Unbekannter Gartenwunsch…, falls i.Actor!=0||!request.Valid
        var plans=v.SeatOptions(request).Where(p=>p.Block==""&&request.Matches(p.Key)).ToArray();  // ↳ Initialisiert plans mit ein Array aus v.SeatOptions(request).Where(p=>p.Block=…
        if(plans.Length==0)return Snapshot.Refuse("Keine freie und bezahlbare Auswahl.","Kostenlose Vorschau oder Bauplanung verwenden.");  // ↳ Liefert Snapshot.Refuse("Keine freie und…, falls plans.Length==0
        var options=plans.Select(p=>new OptionNote(p.Key,p.Name+" · "+p.Material+" · Schatten "+p.Shade+" %",  // ↳ Initialisiert options mit ein Array aus plans.Select(p=>new OptionNote(p.Key,p…
            Total:p.Price,Metres:p.Metres)).ToArray();  // ↳ Übergibt p.Price
        string goal=request.Goal+(request.Extras==""?"":" · "+request.Extras)+" · "+request.Budget+(request.Omit==0?"":" · "+request.Restrictions);  // ↳ Initialisiert goal mit request.Goal+(request.Extras==""?"":" · "…
        return new(goal+" · freie Zugänge · Kasse "+Euro.Show(v.F.Money),"",goal+string.Join(';',plans.Select(p=>p.Seal)),  // ↳ Liefert eine neue Instanz mit (goal+" · freie Zugänge · Kasse "+Euro…
            options,options[0].Id,goal,"Vorschau ansehen, Kosten prüfen und selbst entscheiden.");  // ↳ Übergibt options
    }  // ↳ Ende von Read
    public Result Check(Valley v,Intention i,OptionNote choice)=>Result.Yes(choice.Label);  // ↳ Check liefert Result.Yes(choice.Label)
    public Result Execute(Valley v,Intention i,OptionNote choice)=>Result.No("Nur Vorschau. Bau persönlich bestätigen.");  // ↳ Execute liefert Result.No("Nur Vorschau. Bau persönlich…
}  // ↳ Ende von CreativeSeat
