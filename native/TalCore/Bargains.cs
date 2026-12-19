using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// BP-065.21 · Suppliers hold offer days, and the nurseries clear seasonal plants before their range
// leaves the shelves. Offers follow from the world seed and the calendar alone, nothing is stored.
// A reduced price is the list price less one of a few fixed steps, so a receipt paid on an offer day
// stays valid after the offer has ended. Offer days begin in the second week of a farm, a clearance
// always falls on the last two days of a season. Window, steps and clearance are game assumptions.
public sealed record Bargain(Supplier Supplier,int Mask,int From,int Until,int Percent,bool Clearance)  // ↳ Definiert den Datensatz Bargain
{  // ↳ Beginn von Bargain
    public IEnumerable<SupplyKind> Kinds=>Supplier.Kinds.Where(Covers);  // ↳ Kinds liefert die Auswahl nach (Covers)
    public string Range=>string.Join(", ",Kinds);  // ↳ Range liefert string.Join(", ",Kinds)
    public bool Covers(SupplyKind kind)=>(Mask>>(int)kind&1)!=0;  // ↳ Covers liefert (Mask>>(int)kind&1)!=0
}  // ↳ Ende von Bargain

public sealed partial class Valley  // ↳ Definiert die Klasse Valley
{  // ↳ Beginn von Valley
    public const int OfferWindow=6,OfferDays=3,ClearanceDays=2,ClearancePercent=25;  // ↳ Legt OfferWindow, OfferDays, ClearanceDays, ClearancePercent vom Typ int an
    public static readonly int[] OfferSteps=[10,15,20];  // ↳ Initialisiert OfferSteps mit [10,15,20]
    // Every reduction a receipt may carry, including none.
    static readonly int[] PriceSteps=[0,..OfferSteps,ClearancePercent];  // ↳ Initialisiert PriceSteps mit [0,..OfferSteps,ClearancePercent]
    internal static IReadOnlyList<int> ReceiptSteps=>Array.AsReadOnly(PriceSteps);  // ↳ Stellt den Preisproben alle zulässigen Belegnachlässe schreibgeschützt bereit.
    internal static int MaxReductionFor(SupplyKind kind)=>OfferSeasons(kind).Count==4?OfferSteps.Max():MaxReduction;  // ↳ Ganzjährig verfügbare Abteilungen erhalten keinen saisonalen Räumungsrabatt.
    public static int MaxReduction=>PriceSteps.Max();  // ↳ MaxReduction liefert PriceSteps.Max()

    int CalendarOf(int day)=>F.Calendar+day-F.Day;  // ↳ CalendarOf liefert F.Calendar+day-F.Day
    int SeasonOn(int day)=>Math.Max(0,CalendarOf(day))/F.Options.Length%4;  // ↳ SeasonOn liefert Math.Max(0,CalendarOf(day))/F.Options…
    static int MaskOf(IEnumerable<SupplyKind> kinds)=>kinds.Aggregate(0,(mask,kind)=>mask|1<<(int)kind);  // ↳ MaskOf liefert kinds.Aggregate(0,(mask,kind)=>mask|1<<…

    // Offer days: one window of six days after the other, the seven suppliers take turns in an order
    // that changes with every round. The offer starts on the second or third day of its window.
    // The first window stays empty, so that a new farm starts without price changes.
    public Bargain? OfferOfWindow(int window){  // ↳ Definiert OfferOfWindow mit Rückgabetyp Bargain?
        if(window<1)return null;  // ↳ Liefert null, falls window<1
        int round=window/Suppliers.Length;  // ↳ Initialisiert round mit window/Suppliers.Length
        var from=Suppliers.OrderBy(s=>Mix(S.Seed,round*7919+Array.IndexOf(Suppliers,s)*193+17)).ElementAt(window%Suppliers.Length);  // ↳ Initialisiert from mit Suppliers.OrderBy(s=>Mix(S.Seed,round*7919…
        uint draw=Mix(S.Seed,window*811+53);  // ↳ Initialisiert draw mit Mix(S.Seed,window*811+53)
        int start=window*OfferWindow+2+(int)(draw%2),until=start+OfferDays-1;  // ↳ Legt start, until vom Typ int an
        // Only departments on sale on every offer day take part. A range about to leave has its clearance instead.
        int mask=MaskOf(from.Kinds.Where(kind=>OfferSeasons(kind).Contains(SeasonOn(start))&&OfferSeasons(kind).Contains(SeasonOn(until))));  // ↳ Initialisiert mask mit MaskOf(from.Kinds.Where(kind=>OfferSeasons…
        if(mask==0)return null;  // ↳ Liefert null, falls mask==0
        // No offer while the supplier runs short or is about to: there would be nothing more to sell.
        for(int day=start;day<=until+2;day++)  // ↳ Wiederholt den Schritt, solange day<=until+2
            if(ShortageOn(day) is {} gap&&gap.Supplier==from)return null;  // ↳ Liefert null, falls ShortageOn(day) is {} gap&&gap.Supplier=…
        return new(from,mask,start,until,OfferSteps[(int)((draw>>8)%(uint)OfferSteps.Length)],false);  // ↳ Liefert eine neue Instanz mit (from,mask,start,until,OfferSteps[(int)(…
    }  // ↳ Ende von OfferOfWindow
    // The last days before a plant department leaves the range for a season.
    IEnumerable<Bargain> ClearancesOn(int day){  // ↳ Definiert ClearancesOn mit Rückgabetyp IEnumerable<Bargain>
        int calendar=CalendarOf(day),length=F.Options.Length;  // ↳ Legt calendar, length vom Typ int an
        if(calendar<0||calendar%length<length-ClearanceDays)yield break;  // ↳ Beendet die Folge, falls calendar<0||calendar%length<length-Clear…
        int season=calendar/length%4,next=(season+1)%4,until=day+length-1-calendar%length;  // ↳ Legt season, next, until vom Typ int an
        foreach(var from in Suppliers){  // ↳ Verarbeitet jedes from aus Suppliers
            int mask=MaskOf(from.Kinds.Where(kind=>OfferSeasons(kind).Contains(season)&&!OfferSeasons(kind).Contains(next)));  // ↳ Initialisiert mask mit MaskOf(from.Kinds.Where(kind=>OfferSeasons…
            if(mask!=0)yield return new(from,mask,until-ClearanceDays+1,until,ClearancePercent,true);  // ↳ Gibt new(from,mask,until-ClearanceDays+1,until… als nächsten Wert aus, falls mask!=0
        }  // ↳ Ende von Schleife über Suppliers
    }  // ↳ Ende von ClearancesOn
    public IReadOnlyList<Bargain> BargainsOn(int day){  // ↳ Definiert BargainsOn mit Rückgabetyp IReadOnlyList<Bargain>
        List<Bargain> list=[];  // ↳ Initialisiert list mit []
        if(day>=1&&OfferOfWindow((day-1)/OfferWindow) is {} offer&&day>=offer.From&&day<=offer.Until)list.Add(offer);  // ↳ Ergänzt offer in list, falls day>=1&&OfferOfWindow((day-1…
        list.AddRange(ClearancesOn(day));  // ↳ Ruft list.AddRange mit ClearancesOn(day) auf
        return list;  // ↳ Liefert list
    }  // ↳ Ende von BargainsOn
    (int Day,int Calendar,int Length,uint Seed,IReadOnlyList<Bargain> List)? bargainsToday;  // ↳ Legt bargainsToday vom Typ (int Day,int Calendar,int Length,uint Seed… an
    // Today's offers. Prices ask for them often, so the list is kept for the day.
    public IReadOnlyList<Bargain> Bargains{get{  // ↳ Definiert die Eigenschaft Bargains vom Typ IReadOnlyList<Bargain>
        if(bargainsToday is {} kept&&kept.Day==F.Day&&kept.Calendar==F.Calendar&&kept.Length==F.Options.Length&&kept.Seed==S.Seed)return kept.List;  // ↳ Liefert kept.List, falls bargainsToday is {} kept&&kept.Day==F…
        var list=BargainsOn(F.Day);  // ↳ Initialisiert list mit BargainsOn(F.Day)
        bargainsToday=(F.Day,F.Calendar,F.Options.Length,S.Seed,list);  // ↳ Setzt bargainsToday auf (F.Day,F.Calendar,F.Options.Length,S.Seed…
        return list;  // ↳ Liefert list
    }}  // ↳ Ende von get
    // What starts tomorrow. The delivery board shows it a day ahead, the mailbox on the first day.
    public IEnumerable<Bargain> BargainsAhead=>BargainsOn(F.Day+1).Where(b=>b.From==F.Day+1);  // ↳ BargainsAhead liefert die Auswahl nach (b=>b.From==F.Day+1)
    // The larger reduction counts when offer days and a clearance meet.
    public Bargain? BargainFor(string key){  // ↳ Definiert BargainFor mit Rückgabetyp Bargain?
        var item=RangeGoods[key];var from=SupplierOf(key);  // ↳ Initialisiert item mit RangeGoods[key]
        Bargain? best=null;  // ↳ Initialisiert best mit null
        foreach(var b in Bargains)  // ↳ Verarbeitet jedes b aus Bargains
            if(b.Supplier==from&&b.Covers(item.Kind)&&(best==null||b.Percent>best.Percent))best=b;  // ↳ Setzt best auf b, falls b.Supplier==from&&b.Covers(item.Kind)&&…
        return best;  // ↳ Liefert best
    }  // ↳ Ende von BargainFor
    // Short labels for the catalogue, the rack and the product sheet.
    public string OfferTag(string key)=>Off(key) is >0 and var percent?$"−{percent} %":"";  // ↳ OfferTag liefert je nach Off(key) is >0 and var… entweder $"−{percent} %" oder ""
    public string OfferNote(string key)=>BargainFor(key) is {} b?$"{(b.Clearance?"Saisonschluss":"Angebot")} bis Tag {b.Until}":"";  // ↳ OfferNote liefert je nach BargainFor(key) is {} b entweder $"{(b.Clearance?"… oder ""
    // Today's reduction in percent. Offers never add up, the larger one counts.
    public int Off(string key)=>BargainFor(key)?.Percent??0;  // ↳ Off liefert BargainFor(key)?… oder ersatzweise 0
    // Words the catalogue search finds while the reduction runs, with a leading blank.
    public string OfferTerms(string key)=>BargainFor(key) is {} b?b.Clearance?" Angebot Rabatt reduziert Saisonschluss":" Angebot Rabatt reduziert Angebotstage":"";  // ↳ OfferTerms liefert je nach BargainFor(key) is {} b entweder b.Clearance?"… oder ""
    internal static decimal Reduced(decimal amount,int percent)=>percent==0?amount:Euro.Round(amount*(100-percent)/100);  // ↳ Reduced liefert je nach percent==0 entweder amount oder Euro.Round…
    // What the till charges today. Quantity discounts are part of the list price, an offer comes on top.
    public decimal ShelfPrice(string key,int units)=>Reduced(ListPrice(key,units),Off(key));  // ↳ ShelfPrice liefert Reduced(ListPrice(key,units),Off(key))
    // A stored receipt line was paid at the list price or on an offer day.
    bool PriceAllowed(string key,int units,decimal price){  // ↳ Definiert PriceAllowed mit Rückgabetyp bool
        decimal list=ListPrice(key,units);  // ↳ Initialisiert list mit ListPrice(key,units)
        foreach(int step in PriceSteps)if(Reduced(list,step)==price)return true;  // ↳ Verarbeitet jedes step aus PriceSteps
        return false;  // ↳ Liefert false
    }  // ↳ Ende von PriceAllowed
    // The departments for which this reduction is today's best one. Offer days and a clearance of the
    // same nursery can meet, then each department is named once with its larger reduction.
    public IEnumerable<SupplyKind> LeadingKinds(Bargain b)=>b.Kinds.Where(kind=>  // ↳ LeadingKinds liefert die Auswahl nach (kind=> !Bargains.Any(other=>other!…
        !Bargains.Any(other=>other!=b&&other.Supplier==b.Supplier&&other.Covers(kind)&&other.Percent>b.Percent));  // ↳ Ergänzt die Argumente von b.Kinds.Where
    string LeadingRange(Bargain b)=>string.Join(", ",LeadingKinds(b));  // ↳ LeadingRange liefert string.Join(", ",LeadingKinds(b))
    public string BargainLine(Bargain b)=>  // ↳ BargainLine liefert $"{(b.Clearance?"Saisonschluss":"Angebot"…
        $"{(b.Clearance?"Saisonschluss":"Angebot")} bis Tag {b.Until} · {b.Supplier.The} gibt {b.Percent} % auf {LeadingRange(b)}.";  // ↳ Ergänzt die Deklaration von BargainLine
    // The lines of the delivery board: what runs today, then what starts tomorrow.
    public IEnumerable<string> BargainBoard(){  // ↳ Definiert BargainBoard mit Rückgabetyp IEnumerable<string>
        foreach(var b in Bargains.Where(b=>LeadingKinds(b).Any()).OrderByDescending(b=>b.Percent))  // ↳ Verarbeitet jedes b aus Bargains.Where(b=>LeadingKinds(b).Any())…
            yield return $"{b.Supplier.Name} · {b.Percent} % auf {LeadingRange(b)} · {(b.Clearance?"Saisonschluss ":"")}bis Tag {b.Until}";  // ↳ Gibt $"{b.Supplier.Name} · {b.Percent} % auf… als nächsten Wert aus
        foreach(var b in BargainsAhead)  // ↳ Verarbeitet jedes b aus BargainsAhead
            yield return $"Ab morgen · {b.Supplier.Name} · {b.Percent} % auf {b.Range}";  // ↳ Gibt $"Ab morgen · {b.Supplier.Name} · {b… als nächsten Wert aus
    }  // ↳ Ende von BargainBoard
    // Lines for the market mailbox on the morning an offer begins. Without a ledger the farm has not used the market yet.
    public IEnumerable<string> OfferNews(){  // ↳ Definiert OfferNews mit Rückgabetyp IEnumerable<string>
        if(S.Retail==null)yield break;  // ↳ Beendet die Folge, falls S.Retail==null
        foreach(var b in Bargains.Where(b=>b.From==F.Day&&LeadingKinds(b).Any()))  // ↳ Verarbeitet jedes b aus Bargains.Where(b=>b.From==F…
            yield return b.Clearance?  // ↳ Gibt b.Clearance? BargainLine(b)+$" Im {Data… als nächsten Wert aus
                BargainLine(b)+$" Im {Data.Book.Seasons[SeasonOn(b.Until+1)]} sind sie nicht im Sortiment.":BargainLine(b);  // ↳ Verknüpft die Teilausdrücke mit +
    }  // ↳ Ende von OfferNews
}  // ↳ Ende von Valley
