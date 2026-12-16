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
    internal void VillageShopping(int slot){
        if(S.Retail is not {} shop)return;
        var (who,wanted)=VillageVisit(slot);
        if(who<0)return;
        List<string> bought=[],missed=[];
        foreach(var key in wanted){
            if(!InSeason(key)||OnShelf(key)<1){missed.Add(key);continue;}
            decimal price=ShelfPrice(key,1);
            if(price<=0||!Euro.Valid(shop.Capital+price))continue;
            if(!shop.Shelves.TryGetValue(key,out var stock))shop.Shelves[key]=stock=new();
            stock.Village++;stock.VillageIncome+=price;shop.Capital+=price;
            bought.Add(key);
        }
        if(bought.Count==0)return;
        Revision++;
        var listed=ShoppingTarget(0).Select(l=>l.Key).ToHashSet();
        if(bought.FirstOrDefault(k=>listed.Contains(k)&&OnShelf(k)<ShoppingTarget(0).First(l=>l.Key==k).Units-InCart(k)) is {} taken)
            Say($"{S.People[who].Name} hat im Fachmarkt {RangeGoods[taken].Name} gekauft · noch {OnShelf(taken)} im Regal.");
    }
    void VillageShoppingBetween(double before,double after){
        for(int slot=0;slot<VillageShoppingTimes.Length;slot++)
            if(before<VillageShoppingTimes[slot]&&after>=VillageShoppingTimes[slot])VillageShopping(slot);
    }
}
