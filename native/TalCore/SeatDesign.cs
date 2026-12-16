using Bloom;
namespace Tal;

public enum SeatWish { Easy, ShortWalk, Evening }

public sealed class SeatDesign
{
    internal SeatDesign(string key,string name,string seal,Site[] parts,List<Cell> walk,decimal price,
        int lamps,string block){
        Key=key;Name=name;Seal=seal;Parts=Array.AsReadOnly(parts);Walk=walk.AsReadOnly();
        Price=price;Lamps=lamps;Block=block;
    }
    internal string Seal {get;}
    public string Key {get;}
    public string Name {get;}
    public IReadOnlyList<Site> Parts {get;}
    public IReadOnlyList<Cell> Walk {get;}
    public decimal Price {get;}
    public int Lamps {get;}
    public string Block {get;}
    public string Material=>Key switch{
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
        if(text.Contains("abend")||text.Contains("licht")||text.Contains("beleucht"))return SeatWish.Evening;
        if(text.Contains("nah")||text.Contains("kurz")||text.Contains("haus")||text.Contains("weg"))return SeatWish.ShortWalk;
        return SeatWish.Easy;
    }

    // Only the engine supplies coordinates. Search outwards from the house, skipping
    // occupied cells before calculating a route on the complete proposed map.
    public IReadOnlyList<SeatDesign> SeatChoices(SeatWish wish){
        if(!Enum.IsDefined(wish))return [];
        var centre=Home.Door;
        var occupied=S.Sites.SelectMany(b=>b.Cells()).ToHashSet();
        var entrances=S.Sites.Where(b=>b.Entrance).Select(b=>b.Door).ToHashSet();
        var seeds=new List<(Site seat,int distance)>();
        for(int z=-16;z<=16;z++)for(int x=-16;x<=16;x++){
            var at=centre.Offset(x,z);
            if(!at.Inside||Land(at)?.Owner!=0||occupied.Contains(at))continue;
            for(int i=0;i<4;i++){
                var seat=new Site(F.Next,"terrace",at,i,0);
                if(Land(seat.Door)?.Owner!=0||occupied.Contains(seat.Door)||
                    seat.Cells().Any(p=>occupied.Contains(p)||entrances.Contains(p)||Land(p)?.Owner!=0))continue;
                int distance=Math.Abs(seat.Door.X-centre.X)+Math.Abs(seat.Door.Z-centre.Z);
                if(distance>0)seeds.Add((seat,distance));
            }
        }
        List<SeatDesign> choices=[];
        foreach(string key in new[]{"paved","plain","light"}){
            int ideal=key=="paved"?1:key=="light"?6:9;
            foreach(var (seat,_) in seeds.OrderBy(row=>Math.Abs(row.distance-ideal))){
                if(choices.Any(c=>c.Parts[0].At==seat.At&&c.Parts[0].Dir==seat.Dir))continue;
                if(QuoteSeat(key,seat,out _) is not {} plan)continue;
                choices.Add(plan);break;
            }
        }
        string preferred=wish switch{SeatWish.Evening=>"light",SeatWish.ShortWalk=>"paved",_=>"plain"};
        return choices.OrderByDescending(c=>c.Key==preferred).ThenBy(c=>c.Price).ToArray();
    }

    SeatDesign? QuoteSeat(string key,Site seat,out WayMap? roads){
        roads=null;
        if(seat.Kind!="terrace"||seat.Owner!=0||seat.Id!=F.Next||!seat.ValidBays||seat.Angled)return null;
        Cell door=seat.Door;
        (int dx,int dz)=seat.Dir switch{0=>(0,1),1=>(-1,0),2=>(0,-1),_=>(1,0)};
        List<Site> parts=[seat];
        string name;
        switch(key){
            case "paved":
                name="Am Haus · Pflasterzugang";
                parts.Add(new(F.Next+1,"path",door,0,0){Pavers=true});
                parts.Add(new(F.Next+2,"path",door.Offset(dx,dz),0,0){Pavers=true});
                break;
            case "light":
                name="Abendplatz · Hofleuchte";
                parts.Add(new(F.Next+1,"lamp",door.Offset(-dz,dx),0,0));
                break;
            case "plain":name="Pflegeleicht · Sonnenschirm";break;
            default:return null;
        }
        if(F.Next<1||(long)F.Next+parts.Count>=1_000_000_000)return null;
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
        bool collecting=key=="light"&&lamps==0&&PendingPurchase is {} order&&
            order.Slice(order.Delivered,order.Total()).Any(x=>x.Line.Key=="lamp");
        string block=Busy?"Erst laufende Arbeiten abschließen.":collecting?"Bezahlte Leuchte zuerst abholen.":
            !Euro.Valid(F.Log.Cost+price)?"Buchungsrahmen ausgeschöpft.":
            price>F.Money?$"Es fehlen {Euro.Show(price-F.Money)}.":"";
        string seal=FormattableString.Invariant($"{Brain.Session}/{Revision}/{F.Day}/{F.Minutes:R}/{F.Next}/{F.Money}/{key}/{seat.At}/{seat.Dir}/{price}/{lamps}/{block}");
        return new(key,name,seal,parts.ToArray(),walk,price,lamps,block);
    }

    public Result BuildSeat(SeatDesign plan){
        if(plan.Block!=""||QuoteSeat(plan.Key,plan.Parts[0],out var roads) is not {} checkedPlan||
            checkedPlan.Block!=""||checkedPlan.Seal!=plan.Seal||!checkedPlan.Parts.SequenceEqual(plan.Parts)||
            !checkedPlan.Walk.SequenceEqual(plan.Walk))
            return Result.No("Die Planung ist nicht mehr verfügbar. Erneut prüfen.");
        // As with BuildLine, pay once and install the checked group with one navigation update.
        Pay(ConstructionAccount,checkedPlan.Price);
        if(checkedPlan.Key=="light"&&checkedPlan.Lamps>0)S.Retail!.Installed++;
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
        var wish=(SeatWish)i.Grade;
        if(i.Actor!=0||!Enum.IsDefined(wish))return Snapshot.Refuse("Unbekannter Gartenwunsch.","Manuell auswählen.");
        var plans=v.SeatChoices(wish);
        if(plans.Count==0)return Snapshot.Refuse("Kein freier Platz in Hausnähe.","Bauplanung verwenden.");
        var options=plans.Select(p=>new OptionNote(p.Key,p.Name+" · "+p.Material+" · "+p.Walk.Count+" Wegfelder",
            Total:p.Price)).ToArray();
        string goal=wish switch{SeatWish.Evening=>"Abendlicht",SeatWish.ShortWalk=>"Kurzer Hausweg",_=>"Pflegeleichter Sitzplatz"};
        return new(goal+" · freie Zugänge · Kasse "+Euro.Show(v.F.Money),"",goal+string.Join(';',plans.Select(p=>p.Seal)),
            options,options[0].Id,goal,"Vorschau ansehen, Kosten prüfen und selbst entscheiden.");
    }
    public Result Check(Valley v,Intention i,OptionNote choice)=>Result.Yes(choice.Label);
    public Result Execute(Valley v,Intention i,OptionNote choice)=>Result.No("Nur Vorschau. Bau persönlich bestätigen.");
}
