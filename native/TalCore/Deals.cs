using Bloom;  // ↳ Importiert Bloom
using static Bloom.Result;  // ↳ Importiert Bloom.Result
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// BP-066.06 · Liefervertrag, erste Stufe. Ein Betrieb aus dem Dorf, der eine Ware sucht, schließt auf Wunsch einen
// Vertrag über vier wöchentliche Lieferungen: doppelte Anfragemenge, Güte normal oder besser, fester Preis nach dem
// Anfragepreis des Tages. Am Abend des Liefertags holt der Abnehmer die Ware am Hof ab. Fehlt sie, zahlt der Hof die
// Vertragsstrafe, ein Viertel des Lieferpreises, soweit die Kasse reicht. Wer alle vier Lieferungen schafft, erhält
// mit der letzten einen Bonus von 10 % des Vertragswerts. Anfragen, ihre Zählung und das Verhältnis zum Abnehmer
// bleiben davon getrennt. Menge, Laufzeit, Vorlauf, Strafe und Bonus sind Spielannahmen.
public sealed class SupplyDeal  // ↳ Definiert die Klasse SupplyDeal
{  // ↳ Beginn von SupplyDeal
    public string Buyer="",K="";  // ↳ Legt Buyer, K vom Typ string an
    public int Units,Grade=1,Signed,Next,Done,Missed;  // ↳ Legt Units, Grade, Signed, Next, Done, Missed vom Typ int an
    public decimal Price,Penalty,Bonus;  // ↳ Legt Price, Penalty, Bonus vom Typ decimal an
}  // ↳ Ende von SupplyDeal

// What a buyer offers for a good today. Stock and Growing feed the outlook; Block names why signing is refused.
public sealed record DealTerms(string Buyer,string K,int Units,int Grade,decimal Price,decimal Penalty,decimal Bonus,int First,  // ↳ Definiert den Datensatz DealTerms
    int Need,int Stock,int Growing,string Outlook,string Block)  // ↳ Übernimmt Need vom Typ int
{  // ↳ Beginn von DealTerms
    public bool Ok=>Block=="";  // ↳ Ok liefert Block==""
    public int Last=>First+(Valley.DealWeeks-1)*Valley.DealEvery;  // ↳ Last liefert First+(Valley.DealWeeks-1)*Valley…
}  // ↳ Ende von DealTerms

public sealed partial class Valley  // ↳ Definiert die Klasse Valley
{  // ↳ Beginn von Valley
    public const int DealWeeks=4,DealEvery=7,DealLead=3;  // ↳ Legt DealWeeks, DealEvery, DealLead vom Typ int an
    public const decimal DealPenaltyShare=.25m,DealBonusShare=.1m;  // ↳ Legt DealPenaltyShare, DealBonusShare vom Typ decimal an
    public SupplyDeal? Deal=>S.Deal;  // ↳ Deal liefert S.Deal

    // The buyer who asks for the good, the first by key as the catalogue lists them.
    public static string? DealBuyer(string k)=>Content.Buyers.Where(e=>e.Value.Wants.Contains(k)).Select(e=>e.Key)  // ↳ DealBuyer liefert den ersten Treffer oder den Standardwert aus Content.Buyers.Where(e…
        .OrderBy(x=>x,StringComparer.Ordinal).FirstOrDefault();  // ↳ Ergänzt die Argumente von Content.Buyers.Where(e=>e…
    // Free stock in the house in the grade or better.
    public int DealStock(string k,int grade){  // ↳ Definiert DealStock mit Rückgabetyp int
        int n=0;  // ↳ Initialisiert n mit 0
        for(int q=grade;q<=2;q++)n+=AvailableStock(k,q);  // ↳ Wiederholt den Schritt, solange q<=2
        return n;  // ↳ Liefert n
    }  // ↳ Ende von DealStock
    // What the beds with this crop yield by the given day in the grade or better.
    public int DealGrowing(string k,int grade,int until)=>  // ↳ DealGrowing liefert die Summe für F.Tiles.Where(t=>t.Bed&&t.Crop==k&&RipeDay…
        F.Tiles.Where(t=>t.Bed&&t.Crop==k&&RipeDay(t)<=until&&Game.Grade(t)>=grade).Sum(t=>Game.HarvestUnits(t));  // ↳ Ruft Sum auf

    public DealTerms DealQuote(string k){  // ↳ Definiert DealQuote mit Rückgabetyp DealTerms
        DealTerms Refuse(string why)=>new("",k??"",0,1,0,0,0,0,0,0,0,"",why);  // ↳ Definiert die lokale Funktion Refuse
        if(k==null||!Content.Goods.ContainsKey(k)||!Produce(k))return Refuse("Unbekannte Ware.");  // ↳ Liefert Refuse("Unbekannte Ware."), falls k==null||!Content.Goods.ContainsKey(k…
        if(DealBuyer(k) is not {} id)return Refuse("Für diese Ware schließt im Dorf niemand einen Vertrag.");  // ↳ Liefert Refuse("Für diese Ware schließt im Dorf…, falls DealBuyer(k) is not {} id
        var b=Content.Buyers[id];  // ↳ Initialisiert b mit Content.Buyers[id]
        int units=b.Limit*2,grade=1,first=F.Day+DealLead,last=first+(DealWeeks-1)*DealEvery;  // ↳ Legt units, grade, first, last vom Typ int an
        decimal price=ValleyDirector.RewardFor(Game.Price(k,grade),units,b,F.World.Relations.GetValueOrDefault(id));  // ↳ Setzt den gerundeten Stückpreis der Mindestgüte für jede Einheit der Lieferung an.
        decimal penalty=Euro.Round(price*DealPenaltyShare),bonus=Euro.Round(price*DealWeeks*DealBonusShare);  // ↳ Legt penalty, bonus vom Typ decimal an
        int need=units*DealWeeks,stock=DealStock(k,grade),growing=DealGrowing(k,grade,last),early=stock+DealGrowing(k,grade,first);  // ↳ Legt need, stock, growing, early vom Typ int an
        string outlook=early<units?"Unrealistisch":stock+growing>=need?"Realistisch":stock+growing>=need/2?"Knapp":"Unrealistisch";  // ↳ Initialisiert outlook mit je nach early<units entweder "Unrealistisch" oder stock+growing>…
        string block=S.Deal!=null?"Es läuft bereits ein Liefervertrag.":FarmClosed?"Der Hof ist aufgegeben.":  // ↳ Initialisiert block mit je nach S.Deal!=null entweder "Es läuft bereits… oder FarmClosed?"Der…
            price<=0||!Euro.Valid(price*DealWeeks+bonus)?"Buchungsgrenze erreicht.":"";  // ↳ Verknüpft die Teilausdrücke mit ||
        return new(id,k,units,grade,price,penalty,bonus,first,need,stock,growing,outlook,block);  // ↳ Liefert eine neue Instanz mit (id,k,units,grade,price,penalty,bonus…
    }  // ↳ Ende von DealQuote

    public Result SignDeal(DealTerms terms){  // ↳ Definiert SignDeal mit Rückgabetyp Result
        if(terms==null)return No("Vertrag prüfen.");  // ↳ Meldet die Ablehnung „Vertrag prüfen.“, falls terms==null
        var now=DealQuote(terms.K);  // ↳ Initialisiert now mit DealQuote(terms.K)
        if(!now.Ok)return No(now.Block);  // ↳ Ruft No mit now.Block auf, falls !now.Ok
        if((now.Buyer,now.Units,now.Grade,now.Price,now.Penalty,now.Bonus,now.First)!=(terms.Buyer,terms.Units,terms.Grade,terms.Price,terms.Penalty,terms.Bonus,terms.First))  // ↳ Ruft No auf, falls (now.Buyer,now.Units,now.Grade,now.Price…
            return No("Die Bedingungen haben sich geändert. Vertrag erneut prüfen.");  // ↳ Ruft No auf
        S.Deal=new(){Buyer=now.Buyer,K=now.K,Units=now.Units,Grade=now.Grade,Signed=F.Day,Next=now.First,  // ↳ Setzt S.Deal auf eine neue Instanz mit ()
            Price=now.Price,Penalty=now.Penalty,Bonus=now.Bonus};  // ↳ Setzt Price auf now.Price
        string name=Content.Buyers[now.Buyer].Name;  // ↳ Initialisiert name mit Content.Buyers[now.Buyer].Name
        ValleyDirector.Note(F.World,$"Tag {F.Day}: Liefervertrag mit {name} über {DealWeeks} × {now.Units} {Content.Goods[now.K].Name}.");  // ↳ Ruft ValleyDirector.Note auf
        Revision++;  // ↳ Erhöht Revision um eins
        return Yes($"Liefervertrag mit {name}   ·   erste Lieferung an Tag {now.First}");  // ↳ Ruft Yes auf
    }  // ↳ Ende von SignDeal

    // At dusk of the delivery day the buyer collects at the farm: the lowest eligible grade first, the oldest lots first.
    // Payment books like a fulfilled request; a missing delivery costs the penalty as far as the cash reaches.
    internal void DealsAtDusk(){  // ↳ Definiert die Aktion DealsAtDusk
        if(S.Deal is not {} d||d.Next!=F.Day)return;  // ↳ Beendet den Aufruf, falls S.Deal is not {} d||d.Next!=F.Day
        var w=F.World;  // ↳ Initialisiert w mit F.World
        string name=Content.Buyers[d.Buyer].Name,good=Content.Goods[d.K].Name;  // ↳ Legt name, good vom Typ string an
        List<int> ids=[];  // ↳ Initialisiert ids mit []
        for(int q=d.Grade;q<=2&&ids.Count<d.Units;q++)ids.AddRange(Allocate(d.K,q,d.Units-ids.Count));  // ↳ Wiederholt den Schritt, solange q<=2&&ids.Count<d.Units
        var items=ids.GroupBy(id=>id).Select(g=>(lot:S.Lots.First(l=>l.Id==g.Key),n:g.Count())).ToArray();  // ↳ Initialisiert items mit ein Array aus ids.GroupBy(id=>id).Select(g=>(lot:S.Lots…
        var parts=items.GroupBy(x=>x.lot.Q).Select(g=>(g.Key,g.Sum(x=>x.n))).ToArray();  // ↳ Initialisiert parts mit ein Array aus items.GroupBy(x=>x.lot.Q).Select(g=>(g.Key…
        if(ids.Count==d.Units&&Game.BookDelivery(d.K,parts,d.Price).Ok){  // ↳ Führt den Zweig aus, wenn ids.Count==d.Units&&Game.BookDelivery(d…
            Receipt("Anfrage",Home.Id,Courier(new(){Buyer=d.Buyer}).Id,0,d.Price,items);  // ↳ Ruft Receipt auf
            Consume(ids);  // ↳ Ruft Consume mit ids auf
            d.Done++;  // ↳ Erhöht d.Done um eins
            ValleyDirector.Note(w,$"Tag {F.Day}: {name} holt {d.Units} × {good} ab ({Euro.Show(d.Price)}).");  // ↳ Ruft ValleyDirector.Note auf
            F.Log.Events.Add($"Liefervertrag · {name} holt {d.Units} × {good} ab   ·   +{Euro.Show(d.Price)}");  // ↳ Ergänzt $"Liefervertrag · {name} holt {d… in F.Log.Events
        }else{  // ↳ Ende von Bedingung ids.Count==d.Units&&Game…
            decimal fee=Math.Min(d.Penalty,F.Money);  // ↳ Initialisiert fee mit den kleineren Wert aus (d.Penalty,F.Money)
            if(fee>0)Pay("Vertragsstrafe",fee,d.K);  // ↳ Ruft Pay auf, falls fee>0
            d.Missed++;  // ↳ Erhöht d.Missed um eins
            ValleyDirector.Note(w,$"Tag {F.Day}: Lieferung an {name} fehlt, Vertragsstrafe {Euro.Show(fee)}.");  // ↳ Ruft ValleyDirector.Note auf
            F.Log.Events.Add($"Liefervertrag · Es fehlen {d.Units-ids.Count} × {good} für {name}   ·   Strafe −{Euro.Show(fee)}");  // ↳ Ergänzt $"Liefervertrag · Es fehlen {d… in F.Log.Events
        }  // ↳ Ende von Alternativzweig
        d.Next+=DealEvery;  // ↳ Ergänzt d.Next um DealEvery
        if(d.Done+d.Missed>=DealWeeks){  // ↳ Führt den Zweig aus, wenn d.Done+d.Missed>=DealWeeks
            bool kept=d.Missed==0&&Euro.Valid(F.Money+d.Bonus);  // ↳ Initialisiert kept mit d.Missed==0&&Euro.Valid(F.Money+d.Bonus)
            if(kept&&d.Bonus>0)Game.BookMoney("Vertragsbonus",d.Bonus,d.K);  // ↳ Ruft Game.BookMoney auf, falls kept&&d.Bonus>0
            ValleyDirector.Note(w,kept?$"Tag {F.Day}: Liefervertrag mit {name} erfüllt, Bonus {Euro.Show(d.Bonus)}.":  // ↳ Ruft ValleyDirector.Note auf
                $"Tag {F.Day}: Liefervertrag mit {name} beendet, {d.Missed} von {DealWeeks} Lieferungen fehlten.");  // ↳ Ergänzt die Argumente von ValleyDirector.Note
            S.Deal=null;  // ↳ Setzt S.Deal auf null
        }  // ↳ Ende von Bedingung d.Done+d.Missed>=DealWeeks
        Revision++;  // ↳ Erhöht Revision um eins
    }  // ↳ Ende von DealsAtDusk

    internal static bool ValidDeal(State s,int day){  // ↳ Definiert ValidDeal mit Rückgabetyp bool
        if(s.Deal is not {} d)return true;  // ↳ Liefert true, falls s.Deal is not {} d
        if(!Content.Buyers.TryGetValue(d.Buyer,out var b)||!b.Wants.Contains(d.K)||!Content.Goods.ContainsKey(d.K))return false;  // ↳ Liefert false, falls !Content.Buyers.TryGetValue(d.Buyer,out…
        return d.Units==b.Limit*2&&d.Grade is >=0 and <=2&&d.Done>=0&&d.Missed>=0&&d.Done+d.Missed<DealWeeks&&  // ↳ Liefert d.Units==b.Limit*2&&d.Grade is >=0 and <…
            d.Signed>=1&&d.Next==d.Signed+DealLead+(d.Done+d.Missed)*DealEvery&&d.Next>=day&&  // ↳ Verknüpft die Teilausdrücke mit >=
            d.Price>0&&Euro.Valid(d.Price*DealWeeks)&&d.Penalty==Euro.Round(d.Price*DealPenaltyShare)&&  // ↳ Verknüpft die Teilausdrücke mit >
            d.Bonus==Euro.Round(d.Price*DealWeeks*DealBonusShare);  // ↳ Verknüpft die Teilausdrücke mit ==
    }  // ↳ Ende von ValidDeal
}  // ↳ Ende von Valley
