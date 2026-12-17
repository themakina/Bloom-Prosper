using Bloom;
namespace Tal;

// BP-065.10 · Households also shop at the garden centre. A visit starts at a fixed time of day and takes
// only free packs from the rack, never a pack in the player's cart or a paid order. The household pays at
// the till from its own wallet (TillQueue.cs) and keeps a reserve for food. The suppliers refill after their
// lead times (SupplyChain.cs). On offer days every second visit goes for an article on offer (Bargains.cs).
public sealed partial class Valley
{
    public static readonly int[] VillageShoppingTimes=[630,960];
    public const int VillageBasketLimit=2;
    // Food comes first. A household spends at the garden centre only what its wallet holds above this reserve,
    // so that the garden centre never empties the budget for fresh produce from the farm.
    public const decimal VillageReserve=80;
    bool Affords(Agent a,decimal price)=>a.Wallet-price>=VillageReserve;
    static bool VillageGoods(SupplyKind kind)=>kind is SupplyKind.Saatgut or SupplyKind.Garten or SupplyKind.Tierbedarf or
        SupplyKind.Großpackungen or SupplyKind.Kräuter or SupplyKind.Blütenstauden;
    // A visit is a pure function of world seed, calendar and slot. Stock only decides whether the pack is still there.
    public (int Household,string[] Wanted) VillageVisit(int slot){
        var people=Buyers.ToArray();
        if(people.Length==0||slot<0||slot>=VillageShoppingTimes.Length)return (-1,[]);
        uint draw=Mix(S.Seed,F.Day*977+slot*131+71);
        var household=people[(int)(draw%(uint)people.Length)];
        var range=RangeGoods.Values.Where(p=>VillageGoods(p.Kind)).OrderBy(p=>p.Key,StringComparer.Ordinal).ToArray();
        int n=1+(int)(draw>>8)%VillageBasketLimit;
        var wanted=Enumerable.Range(0,n).Select(i=>range[(int)(Mix(S.Seed,F.Day*389+slot*53+i)%(uint)range.Length)].Key).ToArray();
        // Offer days draw the village in: every second visit asks for a reduced article first.
        var reduced=range.Where(p=>Off(p.Key)>0).ToArray();
        if(reduced.Length>0&&(draw>>16)%2==0)wanted[0]=reduced[(int)(Mix(S.Seed,F.Day*613+slot*37+5)%(uint)reduced.Length)].Key;
        return (household.Id,wanted.Distinct().ToArray());
    }
    public decimal VillageTakings=>S.Retail?.Shelves.Values.Sum(s=>s.VillageIncome)??0;
    public int VillageBought(string key)=>S.Retail?.Shelves.GetValueOrDefault(key)?.Village??0;
    // Without a ledger the farm has not used the market yet and the range stays as delivered.
    internal void VillageShopping(int slot){
        if(S.Retail is not {} shop)return;
        var (who,wanted)=VillageVisit(slot);
        if(who<0||GuestOf(who)!=null)return;
        var a=S.People[who];
        // Nobody sets out for goods that are out of season or beyond the budget. A sale at the farm comes first.
        wanted=wanted.Where(InSeason).ToArray();
        if(wanted.Length==0||!Affords(a,wanted.Min(key=>ShelfPrice(key,1)))||a.Shopping!=null||a.Jobs.Any(j=>j.Tool!="visit"))return;
        (shop.Guests??=[]).Add(new(){Who=who,Slot=slot,Wanted=wanted});
        a.Jobs.Clear();a.Road.Clear();a.Rest=0;Revision++;
    }
    // A queued pick reserves nothing: packs are reserved at the rack. When a household gets there first,
    // drop the pick at once. The check on arrival would refuse it, and a stored queue has to match the rack.
    bool ReleasePicks(string buyer){
        var jobs=Player.Jobs;
        var gone=jobs.Where(j=>j.Tool=="take_pack"&&OnShelf(j.K)<j.Units).ToList();
        if(gone.Count==0)return false;
        bool current=gone.Contains(jobs[0]);
        jobs.RemoveAll(gone.Contains);
        // Nothing left to fetch and nothing in the cart ends the round. The walk to the till belonged to those picks.
        bool ended=!jobs.Any(j=>j.Tool=="take_pack")&&Cart is not {Lines.Count:>0};
        if(ended)jobs.Clear();
        if(current||ended){Player.Road.Clear();Player.Work=0;}
        var item=RangeGoods[gone[0].K];
        Say($"{buyer} war zuerst am Regal · {item.Name} · noch {OnShelf(item.Key)} im Regal. "+
            (ended?"Der Regalweg endet hier.":jobs.Count>0?"Der Rundgang geht ohne diesen Artikel weiter.":"Deine übrige Ware bleibt im Wagen."));
        return true;
    }
    void VillageShoppingBetween(double before,double after){
        for(int slot=0;slot<VillageShoppingTimes.Length;slot++)
            if(before<VillageShoppingTimes[slot]&&after>=VillageShoppingTimes[slot])VillageShopping(slot);
    }
}
