using Bloom;  // ↳ Importiert Bloom
using static Bloom.Result;  // ↳ Importiert Bloom.Result
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public sealed record SalvageOffer(int Site,int Day,int Buyer,decimal Price,decimal Wallet,decimal Cash,  // ↳ Definiert den Datensatz SalvageOffer
    Site? Asset,string Reason)  // ↳ Übernimmt Asset vom Typ Site?
{  // ↳ Beginn von SalvageOffer
    public PotLoss? Loss{get;init;}  // ↳ Zum angezeigten Erlös gehört auch der beim Abbau entstehende Verlust.
    public bool Ok=>Reason=="";  // ↳ Ok liefert Reason==""
}  // ↳ Ende von SalvageOffer

public sealed partial class Valley  // ↳ Definiert die Klasse Valley
{  // ↳ Beginn von Valley
    // Parts leave the farm for an existing village household. A sale uses the
    // normal dismantling rules and the same finite wallets as food purchases.
    public static bool Recoverable(Site site)=>site.Owner==0&&  // ↳ Recoverable liefert site.Owner==0&& site.Kind is "stand" or…
        site.Kind is "stand" or "shed" or "pump" or "coop" or "kitchen" or "glass" or "lamp";  // ↳ Ergänzt die Deklaration von Recoverable
    internal static decimal CheapestParts(decimal list,int pieces)=>list*(100-MaxReductionFor(SupplyKind.Bauteile))/100-pieces*.005m;  // ↳ Rechnet vorsichtig mit dem größten Bauteilnachlass und bis zu einem halben Cent Abrundung je Stück.
    internal static bool SalvageGain(string kind,decimal parts,int pieces)=>CheapestParts(parts,pieces)<=RecoveryPrice(kind,Spec.All[kind].Price);  // ↳ Prüft, ob der Rückkauf die günstigsten Materialkosten erreichen könnte.
    internal static decimal RecoveryPrice(string kind,decimal price)=>  // ↳ RecoveryPrice liefert den gerundeten Wert aus (price*(kind switch{"pump" or "lamp"=>.60m…
        Euro.Round(price*(kind switch{"pump" or "lamp"=>.60m,"glass" or "kitchen"=>.40m,_=>.50m}));  // ↳ Ruft Euro.Round auf
    public SalvageOffer Buyback(int id){  // ↳ Definiert Buyback mit Rückgabetyp SalvageOffer
        var b=By(id);  // ↳ Initialisiert b mit By(id)
        SalvageOffer Closed(string reason)=>new(id,F.Day,0,0,0,F.Money,b,reason);  // ↳ Definiert die lokale Funktion Closed
        if(b==null||!Recoverable(b))return Closed("Kein ankauffähiger eigener Aufbau.");  // ↳ Liefert Closed("Kein ankauffähiger eigener Aufbau…, falls b==null||!Recoverable(b)
        var check=CanRemoveSite(id);  // ↳ Initialisiert check mit CanRemoveSite(id)
        if(!check.Ok)return Closed(check.Message);  // ↳ Liefert Closed(check.Message), falls !check.Ok
        decimal price=RecoveryPrice(b.Kind,b.Price);  // ↳ Initialisiert price mit RecoveryPrice(b.Kind,b.Price)
        var buyer=Buyers.Where(a=>a.Wallet>=price).OrderByDescending(a=>a.Wallet).ThenBy(a=>a.Id).FirstOrDefault();  // ↳ Initialisiert buyer mit den ersten Treffer oder den Standardwert aus Buyers.Where(a=>a…
        if(buyer==null)return Closed("Im Dorf fehlt zurzeit das Geld für diese Bauteile.");  // ↳ Liefert Closed("Im Dorf fehlt zurzeit das Geld für…, falls buyer==null
        if(!Euro.Valid(F.Money+price)||!Euro.Valid(F.Log.Gain+price))return Closed("Die Kasse ist voll.");  // ↳ Liefert Closed("Die Kasse ist voll."), falls !Euro.Valid(F.Money+price)||!Euro.Valid…
        return new(id,F.Day,buyer.Id,price,buyer.Wallet,F.Money,b,""){Loss=b.Kind=="kitchen"?KitchenLoss(id):null};  // ↳ Ein geänderter Topf macht auch ein preisgleiches Angebot ungültig.
    }  // ↳ Ende von Buyback
    public Result SellParts(SalvageOffer offer){  // ↳ Definiert SellParts mit Rückgabetyp Result
        if(offer==null||!offer.Ok)return No(offer?.Reason??"Angebot fehlt.");  // ↳ Ruft No auf, falls offer==null||!offer.Ok
        var actual=Buyback(offer.Site);  // ↳ Initialisiert actual mit Buyback(offer.Site)
        if(!actual.Ok)return No(actual.Reason);  // ↳ Ruft No mit actual.Reason auf, falls !actual.Ok
        if(offer!=actual)return No("Das Angebot hat sich geändert. Erneut prüfen.");  // ↳ Meldet die Ablehnung „Das Angebot hat sich geändert. Erneut prüfen.“, falls offer!=actual
        var buyer=S.People[actual.Buyer];  // ↳ Initialisiert buyer mit S.People[actual.Buyer]
        var result=Dismantle(actual.Site,actual.Loss);  // ↳ Die bestätigten Reste nur zusammen mit dem geprüften Aufbau entfernen.
        if(!result.Ok)return result;  // ↳ Liefert result, falls !result.Ok
        Spend(buyer,actual.Price);  // ↳ Ruft Spend auf
        Game.BookMoney("Bauteilverkauf",actual.Price);  // ↳ Ruft Game.BookMoney auf
        return Yes($"{actual.Asset!.Spec.Name} abgebaut · {Euro.Show(actual.Price)} von {buyer.Name}.");  // ↳ Ruft Yes auf
    }  // ↳ Ende von SellParts
}  // ↳ Ende von Valley
