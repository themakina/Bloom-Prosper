using Bloom;
namespace Tal;

// BP-065.10 · Households also shop at the garden centre. They take only free packs from the rack,
// never a pack in the player's cart or a paid order. The supplier refills the next morning as usual.
// Their money comes from outside the farm ledger: household wallets fund produce purchases only.
public sealed partial class Valley
{
    public static readonly int[] VillageShoppingTimes=[630,960];
    public const int VillageBasketLimit=2;
    static bool VillageGoods(SupplyKind kind)=>kind is SupplyKind.Saatgut or SupplyKind.Garten or SupplyKind.Tierbedarf or
        SupplyKind.Großpackungen or SupplyKind.Kräuter or SupplyKind.Blütenstauden;
    // A visit is a pure function of world seed, day and slot. Stock only decides whether the pack is still there.
    public (int Household,string[] Wanted) VillageVisit(int slot){
        var people=Buyers.ToArray();
        if(people.Length==0||slot<0||slot>=VillageShoppingTimes.Length)return (-1,[]);
        uint draw=Mix(S.Seed,F.Day*977+slot*131+71);
        var household=people[(int)(draw%(uint)people.Length)];
        var range=RangeGoods.Values.Where(p=>VillageGoods(p.Kind)).OrderBy(p=>p.Key,StringComparer.Ordinal).ToArray();
        int n=1+(int)(draw>>8)%VillageBasketLimit;
        var wanted=Enumerable.Range(0,n).Select(i=>range[(int)(Mix(S.Seed,F.Day*389+slot*53+i)%(uint)range.Length)].Key).Distinct().ToArray();
        return (household.Id,wanted);
    }
    public decimal VillageTakings=>S.Retail?.Shelves.Values.Sum(s=>s.VillageIncome)??0;
    public int VillageBought(string key)=>S.Retail?.Shelves.GetValueOrDefault(key)?.Village??0;
    // Without a ledger the farm has not used the market yet and the range stays as delivered.
    internal void VillageShopping(int slot){
        if(S.Retail is not {} shop)return;
        var (who,wanted)=VillageVisit(slot);
        if(who<0)return;
        List<string> bought=[];
        foreach(var key in wanted){
            if(!InSeason(key)||OnShelf(key)<1)continue;
            decimal price=ShelfPrice(key,1);
            if(price<=0||!Euro.Valid(shop.Capital+price))continue;
            if(!shop.Shelves.TryGetValue(key,out var stock))shop.Shelves[key]=stock=new();
            stock.Village++;stock.VillageIncome+=price;shop.Capital+=price;
            bought.Add(key);
        }
        if(bought.Count==0)return;
        Revision++;
        string name=S.People[who].Name;
        if(ReleasePicks(name))return;
        if(ShoppingTarget(0).FirstOrDefault(l=>bought.Contains(l.Key)&&OnShelf(l.Key)<l.Units-InCart(l.Key)) is {} line)
            Say($"{name} hat im Fachmarkt {RangeGoods[line.Key].Name} gekauft · noch {OnShelf(line.Key)} im Regal.");
    }
    // A queued pick reserves nothing: packs are reserved at the rack. When a household gets there first,
    // drop the pick at once. The check on arrival would refuse it, and a stored queue has to match the rack.
    bool ReleasePicks(string buyer){
        var jobs=Player.Jobs;
        var gone=jobs.Where(j=>j.Tool=="take_pack"&&OnShelf(j.K)<j.Units).ToList();
        if(gone.Count==0)return false;
        bool current=gone.Contains(jobs[0]);
        jobs.RemoveAll(gone.Contains);
        // Nothing left to fetch ends the round. The walk to the till belonged to those picks.
        bool ended=!jobs.Any(j=>j.Tool=="take_pack");
        if(ended)jobs.Clear();
        if(current||ended){Player.Road.Clear();Player.Work=0;}
        var item=RangeGoods[gone[0].K];
        Say($"{buyer} war zuerst am Regal · {item.Name} · noch {OnShelf(item.Key)} im Regal. "+
            (ended?"Der Regalweg endet hier.":"Der Rundgang geht ohne diesen Artikel weiter."));
        return true;
    }
    void VillageShoppingBetween(double before,double after){
        for(int slot=0;slot<VillageShoppingTimes.Length;slot++)
            if(before<VillageShoppingTimes[slot]&&after>=VillageShoppingTimes[slot])VillageShopping(slot);
    }
}
