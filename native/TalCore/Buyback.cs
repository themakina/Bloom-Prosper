using Bloom;
using static Bloom.Result;
namespace Tal;

public sealed record SalvageOffer(int Site,int Day,int Buyer,decimal Price,decimal Wallet,decimal Cash,
    Site? Asset,string Reason)
{
    public bool Ok=>Reason=="";
}

public sealed partial class Valley
{
    // Parts leave the farm for an existing village household. A sale uses the
    // normal dismantling rules and the same finite wallets as food purchases.
    public static bool Recoverable(Site site)=>site.Owner==0&&
        site.Kind is "stand" or "shed" or "pump" or "coop" or "kitchen" or "glass" or "lamp";
    internal static decimal RecoveryPrice(string kind,decimal price)=>
        Euro.Round(price*(kind switch{"pump" or "lamp"=>.60m,"glass" or "kitchen"=>.40m,_=>.50m}));
    // BP-115.03 · The least the farm can pay for building parts: on an offer day with the largest reduction for them,
    // every piece on a receipt of its own and each line rounded down by almost half a cent.
    internal static decimal CheapestParts(decimal list,int pieces)=>list*(100-MaxReductionFor(SupplyKind.Bauteile))/100-pieces*.005m;
    // Buying the parts, even on the best offer day, and selling the finished structure to the village never pays.
    internal static bool SalvageGain(string kind,decimal parts,int pieces)=>CheapestParts(parts,pieces)<=RecoveryPrice(kind,Spec.All[kind].Price);
    public SalvageOffer Buyback(int id){
        var b=By(id);
        SalvageOffer Closed(string reason)=>new(id,F.Day,0,0,0,F.Money,b,reason);
        if(b==null||!Recoverable(b))return Closed("Kein ankauffähiger eigener Aufbau.");
        var check=CanRemoveSite(id);
        if(!check.Ok)return Closed(check.Message);
        decimal price=RecoveryPrice(b.Kind,b.Price);
        var buyer=Buyers.Where(a=>a.Wallet>=price).OrderByDescending(a=>a.Wallet).ThenBy(a=>a.Id).FirstOrDefault();
        if(buyer==null)return Closed("Im Dorf fehlt zurzeit das Geld für diese Bauteile.");
        if(!Euro.Valid(F.Money+price)||!Euro.Valid(F.Log.Gain+price))return Closed("Die Kasse ist voll.");
        return new(id,F.Day,buyer.Id,price,buyer.Wallet,F.Money,b,"");
    }
    public Result SellParts(SalvageOffer offer){
        if(offer==null||!offer.Ok)return No(offer?.Reason??"Angebot fehlt.");
        var actual=Buyback(offer.Site);
        if(!actual.Ok)return No(actual.Reason);
        if(offer!=actual)return No("Das Angebot hat sich geändert. Erneut prüfen.");
        var buyer=S.People[actual.Buyer];
        var result=Dismantle(actual.Site);
        if(!result.Ok)return result;
        Spend(buyer,actual.Price);
        Game.BookMoney("Bauteilverkauf",actual.Price);
        return Yes($"{actual.Asset!.Spec.Name} abgebaut · {Euro.Show(actual.Price)} von {buyer.Name}.");
    }
}
