using Bloom;
using static Bloom.Result;
namespace Tal;

// Back carries unused supplies from the house store to the garden centre (Returns.cs).
public enum CargoLeg { Shopping, Direct, FromHome, ToHome, Back }

public sealed partial class Valley
{
    internal int PartInventory(string key){
        if(S.Retail is not {} shop)return 0;
        int n=shop.Shelves.GetValueOrDefault(key)?.Received??0;
        if(shop.Built!=null)
            foreach(var (kind,count) in shop.Built)n-=Buildings[kind].Counts.GetValueOrDefault(key)*count;
        if(shop.Works!=null)
            foreach(var site in shop.Works.Values)n-=site.Delivered.GetValueOrDefault(key);
        if(shop.Order is {OnBoard:>0,FromShop:false} move)n-=InShipment(move,key,move.Delivered,move.OnBoard);
        return n;
    }

    Site Pickup(CollectOrder o)=>o.Leg switch{
        CargoLeg.FromHome or CargoLeg.Back=>Home,CargoLeg.ToHome=>By(o.Yard)!,_=>Market
    };
    Site DestinationOf(CollectOrder o)=>o.Leg is CargoLeg.Direct or CargoLeg.FromHome?By(o.Yard)!:o.Leg==CargoLeg.Back?Market:Home;
    public string JourneyName(CargoLeg leg,int yard){
        if(leg==CargoLeg.Back)return "Hauslager → Fachmarkt";
        string name=By(yard)?.BuildAs is {} kind?Spec.All[kind].Name+" № "+yard:"Baustelle";
        return leg switch{
            CargoLeg.Direct=>"Fachmarkt → "+name,
            CargoLeg.FromHome=>"Hauslager → "+name,
            CargoLeg.ToHome=>name+" → Hauslager",
            _=>"Fachmarkt → Hauslager"
        };
    }

    string FitsProject(CollectOrder o){
        if(!Enum.IsDefined(o.Leg))return "Transportart prüfen.";
        if(o.Leg==CargoLeg.Shopping)return o.Yard==0?"":"Ziel der Bestellung prüfen.";
        if(o.Leg==CargoLeg.Back)return FitsReturn(o);
        if(By(o.Yard) is not {Kind:"yard"} yard||WorkAt(o.Yard) is not {} state)return "Baustelle nicht verfügbar.";
        if(Player.Jobs.Any(j=>j.Id==yard.Id&&AssemblyJob(j.Tool)))return "Die Montage läuft noch.";
        var recipe=Buildings[yard.BuildAs!];
        foreach(var (line,_,n) in o.Slice(o.Delivered,o.Total())){
            string k=line.Key;
            if(!recipe.Counts.TryGetValue(k,out int needed))return "Nur passende Baustoffe direkt zur Baustelle liefern.";
            int at=state.Delivered.GetValueOrDefault(k);
            int moving=InShipment(o,k,o.Delivered,o.OnBoard);
            if(o.Leg==CargoLeg.ToHome){
                if(n-moving>at-Fitted(yard,k,state.Steps))return "Nur loses Material kann zurück ins Lager.";
            }else{
                if(n>needed*yard.Modules-at)return "Die Menge überschreitet den restlichen Baubedarf.";
                if(o.Leg==CargoLeg.FromHome&&n-moving>PartInventory(k))return "Baumaterial fehlt im Hauslager.";
            }
        }
        return "";
    }

    static int NeededPacks(PartCount p,bool nextOnly)=>
        Math.Max(0,nextOnly?p.Next-p.Staged-p.Held-p.OnRoute-p.Home-p.Purchased:p.Buy);
    // Only the missing packs go on a purchase list. A saved shopping list is never overwritten.
    public BasketLine[] ShoppingFor(int id,bool nextOnly=false){
        if(By(id) is not {Kind:"yard"} b)return [];
        var parts=ConstructionPlan(b).Parts;
        return parts.Select(p=>{
            int units=NeededPacks(p,nextOnly);
            return new BasketLine(p.Key,Math.Min(units,OnShelf(p.Key)));
        }).Where(x=>x.Units>0).ToArray();
    }
    public SupplyOffer QuoteForSite(int id,IEnumerable<BasketLine> lines)=>QuoteForSite(id,lines,0);
    public SupplyOffer QuoteForSite(int id,IEnumerable<BasketLine> lines,decimal reserve){
        var offer=QuoteBasket(lines) with{Yard=id,Leg=CargoLeg.Direct,Reserve=reserve};
        if(offer.Block!="")return offer;
        if(!Euro.Valid(reserve))return offer with{Block="Rücklage prüfen."};
        if(reserve+offer.Cost>F.Money)
            return offer with{Block=$"Für die Rücklage fehlen {Euro.Show(offer.Cost+reserve-F.Money)}. Menge verringern."};
        return offer with{Block=FitsProject(Manifest(offer))};
    }
    static CollectOrder Manifest(SupplyOffer draft)=>new(){Lines=[..draft.Lines],Leg=draft.Leg,Yard=draft.Yard,InHall=draft.InHall};
    public SupplyOffer QuoteTransfer(int id,bool back=false,bool nextOnly=false){
        var leg=back?CargoLeg.ToHome:CargoLeg.FromHome;
        SupplyOffer Block(string why)=>new SupplyOffer([],0,0,0,why){Yard=id,Leg=leg};
        if(PendingPurchase!=null)return Block("Erst die offene Lieferung abschließen.");
        if(By(id) is not {Kind:"yard"} b)return Block("Baustelle fehlt.");
        var parts=ConstructionPlan(b).Parts;
        var rows=parts.Select(p=>new ReceiptLine(p.Key,back?p.Staged:
                Math.Min(p.Home,nextOnly?p.Next-p.Staged:p.Missing),0)).Where(x=>x.Units>0).ToArray();
        if(rows.Length==0)return Block(back?"Kein loses Material vor Ort.":"Kein benötigtes Material im Hauslager.");
        var proposal=new SupplyOffer(rows,0,rows.Sum(l=>RangeGoods[l.Key].Grams*l.Units),
            rows.Sum(l=>RangeGoods[l.Key].Millilitres*l.Units),""){Yard=id,Leg=leg};
        return proposal with{Block=FitsProject(Manifest(proposal))};
    }

    static bool SameManifest(SupplyOffer a,SupplyOffer b)=>a.Block==""&&b.Block==""&&a.Yard==b.Yard&&
        a.Leg==b.Leg&&a.InHall==b.InHall&&a.Reserve==b.Reserve&&a.Cost==b.Cost&&a.Grams==b.Grams&&a.Millilitres==b.Millilitres&&
        a.Lines!=null&&a.Lines.SequenceEqual(b.Lines);
    public Result MoveParts(SupplyOffer proposal,bool staff=false,bool repeat=true,bool nextOnly=false){
        if(proposal==null||proposal.Leg is not (CargoLeg.FromHome or CargoLeg.ToHome))return No("Lieferschein prüfen.");
        var preview=QuoteTransfer(proposal.Yard,proposal.Leg==CargoLeg.ToHome,nextOnly);
        if(preview.Block!="")return No(preview.Block);
        if(!SameManifest(proposal,preview))return No("Bestand oder Ziel hat sich geändert. Transport neu prüfen.");
        var journey=EstimateHaul(preview,staff);
        if(journey.Block!="")return No(journey.Block);
        var order=Manifest(preview);
        order.Day=F.Day;order.Repeat=repeat;
        S.Retail!.Order=order;
        StartLoad(staff?Helper:Player,order);
        Revision++;
        return Yes(JourneyName(order.Leg,order.Yard)+" · Transport begonnen.");
    }

    public Result EndTransfer(){
        if(PendingPurchase is not {Carrier:-1,FromShop:false})return No("Nur pausierte Hoftransporte können beendet werden.");
        bool back=Returning;
        S.Retail!.Order=null;Revision++;
        return Yes(back?"Rückgabe beendet. Was noch im Hauslager liegt, bleibt dort.":"Restliche Wege entfallen. Bereits entladene Ware bleibt vor Ort.");
    }

    // All uninstalled material belongs to exactly one of three places: depot, site or carrier.
    void PickUpParts(CollectOrder o){
        if(o.Leg!=CargoLeg.ToHome)return;
        var stock=WorkAt(o.Yard)!.Delivered;
        foreach(var (l,_,count) in o.Slice(o.Delivered,o.OnBoard)){
            stock[l.Key]-=count;
            if(stock[l.Key]==0)stock.Remove(l.Key);
        }
    }
    void PutDownParts(CollectOrder o,string key,int count){
        if(o.Leg is not (CargoLeg.Direct or CargoLeg.FromHome))return;
        var stock=WorkAt(o.Yard)!.Delivered;
        stock[key]=stock.GetValueOrDefault(key)+count;
    }

    bool ValidWorks(){
        var shop=S.Retail;
        if((shop?.Works?.Count??0)!=S.Sites.Count(b=>b.Kind=="yard"))return false;
        if(shop?.Built!=null)foreach(var (kind,n) in shop.Built)
            if(!Buildings.ContainsKey(kind)||n is <=0 or >100_000_000)return false;
        if(shop?.Works!=null)foreach(var (id,state) in shop.Works){
            if(state==null||By(id) is not {Kind:"yard",Owner:0,BuildAs:{} kind} b||
                state.Steps<0||state.Steps>=3*b.Modules||state.Delivered==null)return false;
            var parts=Buildings[kind].Counts;
            if(state.Delivered.Keys.Any(k=>!parts.ContainsKey(k)))return false;
            foreach(var (k,n) in parts){
                int stock=state.Delivered.GetValueOrDefault(k);
                if(stock<Fitted(b,k,state.Steps)||stock>n*b.Modules||stock==0&&state.Delivered.ContainsKey(k))return false;
            }
        }
        return true;
    }
}
