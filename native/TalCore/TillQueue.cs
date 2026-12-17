using System.Text.Json.Serialization;
using Bloom;
namespace Tal;

// BP-065.10 and BP-065.11 · A household walks to the rack, takes its packs and joins the line at the till.
// Packs in a basket are off the rack but stay unsold until the till. Leaving without paying returns them.
public sealed class HallGuest
{
    public int Who,Slot;
    public string[] Wanted=[];
    // Index of the next rack. Wanted.Length is the till, one more the way home.
    public int Stop;
    public List<string> Basket=[];
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public double Served,Waited;
    [JsonIgnore] public bool Paying=>Stop==Wanted.Length;
    [JsonIgnore] public bool Leaving=>Stop>Wanted.Length;
}

public sealed partial class Valley
{
    // Seconds of play. The till takes a moment for the customer and for every pack.
    public const double RackSeconds=.8,TillSeconds=3,TillSecondsPerPack=1.5,TillPatience=30;
    static readonly IReadOnlyList<int> NoLine=[];
    static readonly IReadOnlyList<HallGuest> NoGuests=[];
    // The customer at the till comes first. The farm is 0, households keep their own number.
    public IReadOnlyList<int> TillLine=>S.Retail?.Line??NoLine;
    public IReadOnlyList<HallGuest> HallGuests=>S.Retail?.Guests??NoGuests;
    public HallGuest? GuestOf(int id)=>S.Retail?.Guests?.Find(g=>g.Who==id);
    public int TillPlace(int id)=>S.Retail?.Line?.IndexOf(id)??-1;
    public double TillTime(HallGuest g)=>TillSeconds+TillSecondsPerPack*g.Basket.Count;
    // The household that is on its way to this rack right now.
    public Agent? ShopperFor(string key)=>S.Retail?.Guests?.Find(g=>!g.Paying&&!g.Leaving&&g.Wanted[g.Stop]==key) is {} g?S.People[g.Who]:null;
    // Packs in household baskets on the way to the till.
    public int VillageHeld(string key)=>InBaskets(key);
    int InBaskets(string key){
        if(S.Retail?.Guests is not {} guests)return 0;
        int n=0;
        foreach(var g in guests)if(!g.Leaving)foreach(var held in g.Basket)if(held==key)n++;
        return n;
    }
    bool TillWalk(TaskOrder job)=>job.Tool=="walk"&&job.Goal==Hall.Checkout;
    bool AtTill(Agent a)=>a.Next==null&&a.Jobs.Count==0&&a.At==Hall.Checkout;
    // On the way to the till the farm lines up like everyone else. At the terminal it is a customer only with goods to pay for.
    bool PlayerQueues=>Player.Jobs.Count>0?TillWalk(Player.Jobs[0]):Cart is {Lines.Count:>0}&&AtTill(Player);
    // Someone who lingers at the terminal without goods keeps the households one place back, at the belt.
    int TillShift=>TillPlace(0)<0&&AtTill(Player)?1:0;
    Cell LineCell(int place)=>Hall.Queue(place+TillShift);
    // Where the customer at this place of the line stands.
    public Cell TillSpot(int place)=>LineCell(place);
    internal bool TillCell(Cell cell)=>Enumerable.Range(0,MarketHall.TillPlaces+1).Any(place=>Hall.Queue(place)==cell);
    internal bool TillWaiting(TaskOrder job,Cell end)=>TillWalk(job)&&TillCell(end);
    internal bool GuestGoal(int id,Cell goal)=>GuestOf(id) is {} g&&(TillCell(goal)||g.Wanted.Any(key=>Hall.Bay(key).Access==goal));

    // The walk to the till ends at the first free place of the line and completes at the till itself.
    Cell TillGoal(TaskOrder walk){
        if(S.Retail?.Line is not {Count:>0} line||!PlayerQueues)return walk.Goal;
        int place=line.IndexOf(0);
        return Hall.Queue(place<0?line.Count:place);
    }
    Stop GuestStop(Agent a,HallGuest g){
        if(g.Leaving)return new(Residence(a.Id).Door,g.Basket.Count>0?"Mit Einkauf heim":"Auf dem Heimweg");
        if(!g.Paying)return new(Hall.Bay(g.Wanted[g.Stop]).Access,"Am Regal im Fachmarkt");
        int place=TillPlace(a.Id);
        return new(LineCell(place<0?TillLine.Count:place),place==0?"An der Kasse":"In der Kassenschlange");
    }
    void LeaveLine(int id){
        if(S.Retail?.Line is not {} line||!line.Remove(id))return;
        if(line.Count==0)S.Retail.Line=null;
        Revision++;
    }
    void TakeFromRack(Agent a,HallGuest g,string key){
        if(!InSeason(key)||OnShelf(key)<1||!Affords(a,g.Basket.Sum(held=>ShelfPrice(held,1))+ShelfPrice(key,1)))return;
        g.Basket.Add(key);
        if(ReleasePicks(a.Name))return;
        if(ShoppingTarget(0).Any(l=>l.Key==key&&OnShelf(key)<l.Units-InCart(key)))
            Say($"{a.Name} hat im Fachmarkt {RangeGoods[key].Name} genommen · noch {OnShelf(key)} im Regal.");
    }
    // Unpaid packs go straight back to the rack.
    void ReturnBasket(HallGuest g){
        g.Basket.Clear();g.Stop=g.Wanted.Length+1;g.Served=g.Waited=0;
        S.People[g.Who].Rest=0;LeaveLine(g.Who);Revision++;
    }
    void PayGuest(RetailLedger shop,Agent a,HallGuest g){
        decimal due=g.Basket.Sum(key=>ShelfPrice(key,1));
        if(a.Wallet<due||!Euro.Valid(shop.Capital+due)){ReturnBasket(g);return;}
        foreach(var key in g.Basket){
            if(!shop.Shelves.TryGetValue(key,out var stock))shop.Shelves[key]=stock=new();
            stock.Village++;stock.VillageIncome+=ShelfPrice(key,1);
        }
        shop.Capital+=due;Spend(a,due,shop:true);
        g.Stop++;g.Served=g.Waited=0;a.Rest=0;LeaveLine(a.Id);Revision++;
    }
    // Erst nach der letzten Angebotsprüfung aufrufen. Ein Spielstand darf
    // zwischen Zusage und nächstem Zeitschritt keinen zweiten Platz belegen.
    void ArrangeHandover(Agent a,TaskOrder meeting){
        if(GuestOf(a.Id) is {} guest)EndGuestVisit(guest);
        a.Rest=0;a.Jobs.Clear();a.Road.Clear();
        a.Jobs.Add(meeting);
    }
    void EndGuestVisit(HallGuest guest){
        var shop=S.Retail!;
        var guests=shop.Guests!;
        guests.Remove(guest);
        if(guests.Count==0)shop.Guests=null;
        LeaveLine(guest.Who);
        Revision++;
    }
    void HallTick(double dt){
        if(S.Retail is not {} shop||shop.Guests==null&&shop.Line==null&&!PlayerQueues)return;
        if(shop.Guests is {} guests){
            for(int i=guests.Count-1;i>=0;i--){
                var g=guests[i];var a=S.People[g.Who];
                // A handover at the farm or at the door comes first. The basket stays in the hall.
                bool called=a.Jobs.Count>0&&a.Jobs[0].Tool!="visit";
                if(called||g.Leaving&&a.Next==null&&a.Jobs.Count==0&&a.At==Residence(a.Id).Door){
                    EndGuestVisit(g);continue;
                }
                if(g.Paying||g.Leaving||a.Next!=null||a.Jobs.Count>0||a.At!=Hall.Bay(g.Wanted[g.Stop]).Access)continue;
                TakeFromRack(a,g,g.Wanted[g.Stop]);
                if(++g.Stop==g.Wanted.Length&&g.Basket.Count==0)g.Stop++;
                a.Rest=RackSeconds;Revision++;
            }
        }
        // Whoever walks off, pays or is called away gives up the place. The next customer moves up.
        if(shop.Line is {} leaving)
            foreach(int id in leaving.Where(id=>id==0?!PlayerQueues:GuestOf(id) is not {Paying:true}).ToArray())LeaveLine(id);
        // Whoever stands at the terminal with goods is served first. Everyone else joins at the end.
        if(PlayerQueues&&TillPlace(0)<0){
            int ahead=TillLine.Count;
            if(AtTill(Player)){(shop.Line??=[]).Insert(0,0);Revision++;}
            else if(Player.Next==null&&Player.At==Hall.Queue(ahead)){
                (shop.Line??=[]).Add(0);Revision++;
                if(ahead>0)Say($"Kasse besetzt · {(ahead==1?S.People[shop.Line[0]].Name+" ist":ahead+" Kunden sind")} vor dir. Du rückst automatisch auf.");
            }
        }
        if(shop.Guests!=null)
            foreach(var g in shop.Guests){
                var a=S.People[g.Who];
                if(!g.Paying||a.Next!=null||a.Jobs.Count>0||TillPlace(g.Who)>=0||a.At!=LineCell(TillLine.Count))continue;
                (shop.Line??=[]).Add(g.Who);Revision++;
            }
        if(shop.Line is not {Count:>0} line)return;
        if(line[0]!=0){
            var a=S.People[line[0]];var g=GuestOf(a.Id)!;
            if(a.Next!=null||a.Jobs.Count>0||a.At!=LineCell(0))return;
            g.Served+=dt;
            if(g.Served>=TillTime(g))PayGuest(shop,a,g);
        }else if(AtTill(Player)&&line.Count>1&&GuestOf(line[1]) is {} next){
            // A household behind an undecided customer waits for a while and then leaves without the goods.
            next.Waited+=dt;
            if(next.Waited<TillPatience)return;
            ReturnBasket(next);
            Say($"{S.People[next.Who].Name} wartet nicht länger und geht ohne Einkauf.");
        }
    }
    // The hall closes with the day. Baskets that were not paid return to the rack.
    void CloseHall(){
        if(S.Retail is not {} shop)return;
        if(shop.Guests is {} guests)
            foreach(var g in guests){
                var a=S.People[g.Who];
                if(a.Jobs.Count>0&&a.Jobs[0].Tool=="visit"){a.Jobs.Clear();a.Road.Clear();}
            }
        shop.Guests=null;shop.Line=null;
    }
    bool ValidHall(RetailLedger shop){
        var guests=shop.Guests;var line=shop.Line;
        // Empty lists are stored as null, so that a quiet hall leaves no trace in the save.
        if(guests is {Count:0}||line is {Count:0})return false;
        if(guests!=null){
            if(guests.Count>4||guests.Any(g=>g==null)||guests.Select(g=>g.Who).Distinct().Count()!=guests.Count)return false;
            foreach(var g in guests){
                if(g.Who is <2 or >5||g.Slot<0||g.Slot>=VillageShoppingTimes.Length||
                   g.Wanted is not {Length:>=1 and <=VillageBasketLimit}||g.Wanted.Distinct().Count()!=g.Wanted.Length||
                   g.Wanted.Any(key=>key==null||!RangeGoods.TryGetValue(key,out var item)||!VillageGoods(item.Kind))||
                   g.Stop<0||g.Stop>g.Wanted.Length+1||g.Basket==null||g.Basket.Distinct().Count()!=g.Basket.Count||
                   g.Basket.Any(key=>Array.IndexOf(g.Wanted,key) is var at&&(at<0||at>=g.Stop))||g.Paying&&g.Basket.Count==0||
                   !(g.Served>=0&&g.Served<=TillTime(g)+1)||!(g.Waited>=0&&g.Waited<=TillPatience+1)||
                   !g.Paying&&(g.Served!=0||g.Waited!=0))return false;
            }
            if(guests.Where(g=>!g.Leaving).SelectMany(g=>g.Basket).Distinct().Any(key=>OnShelf(key)<0))return false;
        }
        if(line==null)return true;
        if(line.Count>MarketHall.TillPlaces||line.Distinct().Count()!=line.Count)return false;
        return line.All(id=>id==0||guests?.Find(g=>g.Who==id) is {Paying:true});
    }
}
