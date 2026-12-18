using Bloom;
namespace Tal;

// BP-065.21 · Suppliers hold offer days, and the nurseries clear seasonal plants before their range
// leaves the shelves. Offers follow from the world seed and the calendar alone, nothing is stored.
// A reduced price is the list price less one of a few fixed steps, so a receipt paid on an offer day
// stays valid after the offer has ended. Offer days begin in the second week of a farm, a clearance
// always falls on the last two days of a season. Window, steps and clearance are game assumptions.
public sealed record Bargain(Supplier Supplier,int Mask,int From,int Until,int Percent,bool Clearance)
{
    public IEnumerable<SupplyKind> Kinds=>Supplier.Kinds.Where(Covers);
    public string Range=>string.Join(", ",Kinds);
    public bool Covers(SupplyKind kind)=>(Mask>>(int)kind&1)!=0;
}

public sealed partial class Valley
{
    public const int OfferWindow=6,OfferDays=3,ClearanceDays=2,ClearancePercent=25;
    public static readonly int[] OfferSteps=[10,15,20];
    // Every reduction a receipt may carry, including none.
    static readonly int[] PriceSteps=[0,..OfferSteps,ClearancePercent];
    internal static IReadOnlyList<int> ReceiptSteps=>PriceSteps;
    public static int MaxReduction=>PriceSteps.Max();
    // BP-115.03 · The largest reduction a department can ever see. A clearance only reaches ranges that leave the
    // shelves for a season, so a department on sale all year has at most the largest offer day.
    public static int MaxReductionFor(SupplyKind kind)=>OfferSeasons(kind).Count==4?OfferSteps.Max():MaxReduction;

    int CalendarOf(int day)=>F.Calendar+day-F.Day;
    int SeasonOn(int day)=>Math.Max(0,CalendarOf(day))/F.Options.Length%4;
    static int MaskOf(IEnumerable<SupplyKind> kinds)=>kinds.Aggregate(0,(mask,kind)=>mask|1<<(int)kind);

    // Offer days: one window of six days after the other, the seven suppliers take turns in an order
    // that changes with every round. The offer starts on the second or third day of its window.
    // The first window stays empty, so that a new farm starts without price changes.
    public Bargain? OfferOfWindow(int window){
        if(window<1)return null;
        int round=window/Suppliers.Length;
        var from=Suppliers.OrderBy(s=>Mix(S.Seed,round*7919+Array.IndexOf(Suppliers,s)*193+17)).ElementAt(window%Suppliers.Length);
        uint draw=Mix(S.Seed,window*811+53);
        int start=window*OfferWindow+2+(int)(draw%2),until=start+OfferDays-1;
        // Only departments on sale on every offer day take part. A range about to leave has its clearance instead.
        int mask=MaskOf(from.Kinds.Where(kind=>OfferSeasons(kind).Contains(SeasonOn(start))&&OfferSeasons(kind).Contains(SeasonOn(until))));
        if(mask==0)return null;
        // No offer while the supplier runs short or is about to: there would be nothing more to sell.
        for(int day=start;day<=until+2;day++)
            if(ShortageOn(day) is {} gap&&gap.Supplier==from)return null;
        return new(from,mask,start,until,OfferSteps[(int)((draw>>8)%(uint)OfferSteps.Length)],false);
    }
    // The last days before a plant department leaves the range for a season.
    IEnumerable<Bargain> ClearancesOn(int day){
        int calendar=CalendarOf(day),length=F.Options.Length;
        if(calendar<0||calendar%length<length-ClearanceDays)yield break;
        int season=calendar/length%4,next=(season+1)%4,until=day+length-1-calendar%length;
        foreach(var from in Suppliers){
            int mask=MaskOf(from.Kinds.Where(kind=>OfferSeasons(kind).Contains(season)&&!OfferSeasons(kind).Contains(next)));
            if(mask!=0)yield return new(from,mask,until-ClearanceDays+1,until,ClearancePercent,true);
        }
    }
    public IReadOnlyList<Bargain> BargainsOn(int day){
        List<Bargain> list=[];
        if(day>=1&&OfferOfWindow((day-1)/OfferWindow) is {} offer&&day>=offer.From&&day<=offer.Until)list.Add(offer);
        list.AddRange(ClearancesOn(day));
        return list;
    }
    (int Day,int Calendar,int Length,uint Seed,IReadOnlyList<Bargain> List)? bargainsToday;
    // Today's offers. Prices ask for them often, so the list is kept for the day.
    public IReadOnlyList<Bargain> Bargains{get{
        if(bargainsToday is {} kept&&kept.Day==F.Day&&kept.Calendar==F.Calendar&&kept.Length==F.Options.Length&&kept.Seed==S.Seed)return kept.List;
        var list=BargainsOn(F.Day);
        bargainsToday=(F.Day,F.Calendar,F.Options.Length,S.Seed,list);
        return list;
    }}
    // What starts tomorrow. The delivery board shows it a day ahead, the mailbox on the first day.
    public IEnumerable<Bargain> BargainsAhead=>BargainsOn(F.Day+1).Where(b=>b.From==F.Day+1);
    // The larger reduction counts when offer days and a clearance meet.
    public Bargain? BargainFor(string key){
        var item=RangeGoods[key];var from=SupplierOf(key);
        Bargain? best=null;
        foreach(var b in Bargains)
            if(b.Supplier==from&&b.Covers(item.Kind)&&(best==null||b.Percent>best.Percent))best=b;
        return best;
    }
    // Short labels for the catalogue, the rack and the product sheet.
    public string OfferTag(string key)=>Off(key) is >0 and var percent?$"−{percent} %":"";
    public string OfferNote(string key)=>BargainFor(key) is {} b?$"{(b.Clearance?"Saisonschluss":"Angebot")} bis Tag {b.Until}":"";
    // Today's reduction in percent. Offers never add up, the larger one counts.
    public int Off(string key)=>BargainFor(key)?.Percent??0;
    // Words the catalogue search finds while the reduction runs, with a leading blank.
    public string OfferTerms(string key)=>BargainFor(key) is {} b?b.Clearance?" Angebot Rabatt reduziert Saisonschluss":" Angebot Rabatt reduziert Angebotstage":"";
    internal static decimal Reduced(decimal amount,int percent)=>percent==0?amount:Euro.Round(amount*(100-percent)/100);
    // What the till charges today. Quantity discounts are part of the list price, an offer comes on top.
    public decimal ShelfPrice(string key,int units)=>Reduced(ListPrice(key,units),Off(key));
    // A stored receipt line was paid at the list price or on an offer day.
    bool PriceAllowed(string key,int units,decimal price){
        decimal list=ListPrice(key,units);
        foreach(int step in PriceSteps)if(Reduced(list,step)==price)return true;
        return false;
    }
    // The departments for which this reduction is today's best one. Offer days and a clearance of the
    // same nursery can meet, then each department is named once with its larger reduction.
    public IEnumerable<SupplyKind> LeadingKinds(Bargain b)=>b.Kinds.Where(kind=>
        !Bargains.Any(other=>other!=b&&other.Supplier==b.Supplier&&other.Covers(kind)&&other.Percent>b.Percent));
    string LeadingRange(Bargain b)=>string.Join(", ",LeadingKinds(b));
    public string BargainLine(Bargain b)=>
        $"{(b.Clearance?"Saisonschluss":"Angebot")} bis Tag {b.Until} · {b.Supplier.The} gibt {b.Percent} % auf {LeadingRange(b)}.";
    // The lines of the delivery board: what runs today, then what starts tomorrow.
    public IEnumerable<string> BargainBoard(){
        foreach(var b in Bargains.Where(b=>LeadingKinds(b).Any()).OrderByDescending(b=>b.Percent))
            yield return $"{b.Supplier.Name} · {b.Percent} % auf {LeadingRange(b)} · {(b.Clearance?"Saisonschluss ":"")}bis Tag {b.Until}";
        foreach(var b in BargainsAhead)
            yield return $"Ab morgen · {b.Supplier.Name} · {b.Percent} % auf {b.Range}";
    }
    // Lines for the market mailbox on the morning an offer begins. Without a ledger the farm has not used the market yet.
    public IEnumerable<string> OfferNews(){
        if(S.Retail==null)yield break;
        foreach(var b in Bargains.Where(b=>b.From==F.Day&&LeadingKinds(b).Any()))
            yield return b.Clearance?
                BargainLine(b)+$" Im {Data.Book.Seasons[SeasonOn(b.Until+1)]} sind sie nicht im Sortiment.":BargainLine(b);
    }
}
