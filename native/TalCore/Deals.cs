using Bloom;
using static Bloom.Result;
namespace Tal;

// BP-066.06 · Liefervertrag, erste Stufe. Ein Betrieb aus dem Dorf, der eine Ware sucht, schließt auf Wunsch einen
// Vertrag über vier wöchentliche Lieferungen: doppelte Anfragemenge, Güte normal oder besser, fester Preis nach dem
// Anfragepreis des Tages. Am Abend des Liefertags holt der Abnehmer die Ware am Hof ab. Fehlt sie, zahlt der Hof die
// Vertragsstrafe, ein Viertel des Lieferpreises, soweit die Kasse reicht. Wer alle vier Lieferungen schafft, erhält
// mit der letzten einen Bonus von 10 % des Vertragswerts. Anfragen, ihre Zählung und das Verhältnis zum Abnehmer
// bleiben davon getrennt. Menge, Laufzeit, Vorlauf, Strafe und Bonus sind Spielannahmen.
public sealed class SupplyDeal
{
    public string Buyer="",K="";
    public int Units,Grade=1,Signed,Next,Done,Missed;
    public decimal Price,Penalty,Bonus;
}

// What a buyer offers for a good today. Stock and Growing feed the outlook; Block names why signing is refused.
public sealed record DealTerms(string Buyer,string K,int Units,int Grade,decimal Price,decimal Penalty,decimal Bonus,int First,
    int Need,int Stock,int Growing,string Outlook,string Block)
{
    public bool Ok=>Block=="";
    public int Last=>First+(Valley.DealWeeks-1)*Valley.DealEvery;
}

public sealed partial class Valley
{
    public const int DealWeeks=4,DealEvery=7,DealLead=3;
    public const decimal DealPenaltyShare=.25m,DealBonusShare=.1m;
    public SupplyDeal? Deal=>S.Deal;

    // The buyer who asks for the good, the first by key as the catalogue lists them.
    public static string? DealBuyer(string k)=>Content.Buyers.Where(e=>e.Value.Wants.Contains(k)).Select(e=>e.Key)
        .OrderBy(x=>x,StringComparer.Ordinal).FirstOrDefault();
    // Free stock in the house in the grade or better.
    public int DealStock(string k,int grade){
        int n=0;
        for(int q=grade;q<=2;q++)n+=AvailableStock(k,q);
        return n;
    }
    // What the beds with this crop yield by the given day in the grade or better.
    public int DealGrowing(string k,int grade,int until)=>
        F.Tiles.Where(t=>t.Bed&&t.Crop==k&&RipeDay(t)<=until&&Game.Grade(t)>=grade).Sum(t=>Game.HarvestUnits(t));

    public DealTerms DealQuote(string k){
        DealTerms Refuse(string why)=>new("",k??"",0,1,0,0,0,0,0,0,0,"",why);
        if(k==null||!Content.Goods.ContainsKey(k)||!Produce(k))return Refuse("Unbekannte Ware.");
        if(DealBuyer(k) is not {} id)return Refuse("Für diese Ware schließt im Dorf niemand einen Vertrag.");
        var b=Content.Buyers[id];
        int units=b.Limit*2,grade=1,first=F.Day+DealLead,last=first+(DealWeeks-1)*DealEvery;
        decimal price=ValleyDirector.RewardFor(Game.Price(k),units,grade,b,F.World.Relations.GetValueOrDefault(id));
        decimal penalty=Euro.Round(price*DealPenaltyShare),bonus=Euro.Round(price*DealWeeks*DealBonusShare);
        int need=units*DealWeeks,stock=DealStock(k,grade),growing=DealGrowing(k,grade,last),early=stock+DealGrowing(k,grade,first);
        string outlook=early<units?"Unrealistisch":stock+growing>=need?"Realistisch":stock+growing>=need/2?"Knapp":"Unrealistisch";
        string block=S.Deal!=null?"Es läuft bereits ein Liefervertrag.":FarmClosed?"Der Hof ist aufgegeben.":
            price<=0||!Euro.Valid(price*DealWeeks+bonus)?"Buchungsgrenze erreicht.":"";
        return new(id,k,units,grade,price,penalty,bonus,first,need,stock,growing,outlook,block);
    }

    public Result SignDeal(DealTerms terms){
        if(terms==null)return No("Vertrag prüfen.");
        var now=DealQuote(terms.K);
        if(!now.Ok)return No(now.Block);
        if((now.Buyer,now.Units,now.Grade,now.Price,now.Penalty,now.Bonus,now.First)!=(terms.Buyer,terms.Units,terms.Grade,terms.Price,terms.Penalty,terms.Bonus,terms.First))
            return No("Die Bedingungen haben sich geändert. Vertrag erneut prüfen.");
        S.Deal=new(){Buyer=now.Buyer,K=now.K,Units=now.Units,Grade=now.Grade,Signed=F.Day,Next=now.First,
            Price=now.Price,Penalty=now.Penalty,Bonus=now.Bonus};
        string name=Content.Buyers[now.Buyer].Name;
        ValleyDirector.Note(F.World,$"Tag {F.Day}: Liefervertrag mit {name} über {DealWeeks} × {now.Units} {Content.Goods[now.K].Name}.");
        Revision++;
        return Yes($"Liefervertrag mit {name}   ·   erste Lieferung an Tag {now.First}");
    }

    // At dusk of the delivery day the buyer collects at the farm: the lowest eligible grade first, the oldest lots first.
    // Payment books like a fulfilled request; a missing delivery costs the penalty as far as the cash reaches.
    internal void DealsAtDusk(){
        if(S.Deal is not {} d||d.Next!=F.Day)return;
        var w=F.World;
        string name=Content.Buyers[d.Buyer].Name,good=Content.Goods[d.K].Name;
        List<int> ids=[];
        for(int q=d.Grade;q<=2&&ids.Count<d.Units;q++)ids.AddRange(Allocate(d.K,q,d.Units-ids.Count));
        var items=ids.GroupBy(id=>id).Select(g=>(lot:S.Lots.First(l=>l.Id==g.Key),n:g.Count())).ToArray();
        var parts=items.GroupBy(x=>x.lot.Q).Select(g=>(g.Key,g.Sum(x=>x.n))).ToArray();
        if(ids.Count==d.Units&&Game.BookDelivery(d.K,parts,d.Price).Ok){
            Receipt("Anfrage",Home.Id,Courier(new(){Buyer=d.Buyer}).Id,0,d.Price,items);
            Consume(ids);
            d.Done++;
            ValleyDirector.Note(w,$"Tag {F.Day}: {name} holt {d.Units} × {good} ab ({Euro.Show(d.Price)}).");
            F.Log.Events.Add($"Liefervertrag · {name} holt {d.Units} × {good} ab   ·   +{Euro.Show(d.Price)}");
        }else{
            decimal fee=Math.Min(d.Penalty,F.Money);
            if(fee>0)Pay("Vertragsstrafe",fee,d.K);
            d.Missed++;
            ValleyDirector.Note(w,$"Tag {F.Day}: Lieferung an {name} fehlt, Vertragsstrafe {Euro.Show(fee)}.");
            F.Log.Events.Add($"Liefervertrag · Es fehlen {d.Units-ids.Count} × {good} für {name}   ·   Strafe −{Euro.Show(fee)}");
        }
        d.Next+=DealEvery;
        if(d.Done+d.Missed>=DealWeeks){
            bool kept=d.Missed==0&&Euro.Valid(F.Money+d.Bonus);
            if(kept&&d.Bonus>0)Game.BookMoney("Vertragsbonus",d.Bonus,d.K);
            ValleyDirector.Note(w,kept?$"Tag {F.Day}: Liefervertrag mit {name} erfüllt, Bonus {Euro.Show(d.Bonus)}.":
                $"Tag {F.Day}: Liefervertrag mit {name} beendet, {d.Missed} von {DealWeeks} Lieferungen fehlten.");
            S.Deal=null;
        }
        Revision++;
    }

    internal static bool ValidDeal(State s,int day){
        if(s.Deal is not {} d)return true;
        if(!Content.Buyers.TryGetValue(d.Buyer,out var b)||!b.Wants.Contains(d.K)||!Content.Goods.ContainsKey(d.K))return false;
        return d.Units==b.Limit*2&&d.Grade is >=0 and <=2&&d.Done>=0&&d.Missed>=0&&d.Done+d.Missed<DealWeeks&&
            d.Signed>=1&&d.Next==d.Signed+DealLead+(d.Done+d.Missed)*DealEvery&&d.Next>=day&&
            d.Price>0&&Euro.Valid(d.Price*DealWeeks)&&d.Penalty==Euro.Round(d.Price*DealPenaltyShare)&&
            d.Bonus==Euro.Round(d.Price*DealWeeks*DealBonusShare);
    }
}
