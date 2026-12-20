using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// BP-065.21 und BP-065.24  // ↳ Lieferantenangebote folgen dem Kalender, der Fachmarkt bestimmt seinen Restposten nach dem Regalbestand.
// Preisstufen und Dauer  // ↳ Feste Nachlässe halten die Belege auch nach dem Aktionsende prüfbar. Beide Werte sind Spielannahmen.
public sealed record ShelfSale(int Day,string Key);  // ↳ Hält den Artikel des Aktionstages fest, ohne einen frei veränderlichen Rabatt zu speichern.
public sealed record Bargain(Supplier Supplier,int Mask,int From,int Until,int Percent,bool Clearance)  // ↳ Definiert den Datensatz Bargain
{  // ↳ Beginn von Bargain
    public string? ShelfKey {get;init;}  // ↳ Eine Regalaktion gilt nur für diesen Artikel, nie für die ganze Abteilung.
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
    bool ShelfDay(RetailLedger shop)=>F.Date==F.Options.Length-ClearanceDays&&shop.Since<=F.Day-F.Date+1;  // ↳ Nur nach beobachtetem Saisonbeginn und unmittelbar vor dem allgemeinen Schlussverkauf.
    bool LeavesRange(SupplyItem item)=>Pots.ContainsKey(item.Key)&&InSeason(item.Key)&&  // ↳ Nur Saisonpflanzen mit begrenzter Verkaufszeit kommen in Frage.
        !OfferSeasons(item.Kind).Contains((F.Season+1)%4)&&ScheduledOffer(item.Key)==null;  // ↳ Ein bestehendes Lieferantenangebot hat stets Vorrang.
    void ChooseShelfSale(RetailLedger shop){  // ↳ Der Markt wählt morgens einen vollen, bisher unverkauften Pflanzenposten aus.
        shop.Surplus=null;  // ↳ Am Folgetag erhält der normale Saisonschluss den Vorrang.
        if(!ShelfDay(shop))return;  // ↳ Keine laufende Suche während des Einkaufs.
        var choice=RangeGoods.Values.Where(p=>LeavesRange(p)&&!shop.Shelves.ContainsKey(p.Key)&&  // ↳ Ein früherer Verkauf mit anschließender Auffüllung ist kein Ladenhüter.
            OnShelf(p.Key)==p.Shelf&&PreorderOf(p.Key)==null)  // ↳ Bereits eingelegte und vorbestellte Ware zählt nicht als ausbleibende Nachfrage.
            .OrderByDescending(p=>ListPrice(p.Key,p.Shelf)).ThenBy(p=>p.Key,StringComparer.Ordinal).FirstOrDefault();  // ↳ Bei gleichem Gesamtlistenwert entscheidet der Artikelschlüssel über die Auswahl.
        if(choice!=null)shop.Surplus=new(F.Day,choice.Key);  // ↳ Die Wahl gilt für den ganzen Tag und wechselt nach einem Verkauf nicht den Artikel.
    }  // ↳ Ende der einmaligen Disposition.
    bool ValidShelfSale(RetailLedger shop){  // ↳ Frühere Spielstände enthalten keinen Tagesposten und behalten die damaligen Preise.
        if(shop.Surplus is not {} sale)return true;  // ↳ Ein Markt muss keinen Restposten anbieten.
        if(sale.Day!=F.Day||sale.Key==null||!ShelfDay(shop)||!RangeGoods.TryGetValue(sale.Key,out var item)||!LeavesRange(item))return false;  // ↳ Termin, Artikel und Vorrang des Lieferanten sind jederzeit überprüfbar.
        if(!shop.Shelves.TryGetValue(sale.Key,out var row))return true;  // ↳ Vor dem ersten Verkauf gibt es noch keine Umsatzzeile.
        if(row is not {Restocked:0,Sold:>=0 and <=2,Village:>=0 and <=2}||row.Sold+row.Village>item.Shelf)return false;  // ↳ Die beiden Töpfe können erst nach dem Aktionstag ersetzt werden.
        decimal single=ShelfPrice(item.Key,1);  // ↳ Dorfhaushalte zahlen je Topf, der Hof kann auch beide zusammen nehmen.
        return row.VillageIncome==row.Village*single&&(row.Income==row.Sold*single||row.Sold==2&&row.Income==ShelfPrice(item.Key,2));  // ↳ Erlaubt nur die Centbeträge dieser beiden Belegformen.
    }  // ↳ Ende der zeitlich begrenzten Regalprüfung.
    public bool ShelfSaleFor(string key)=>S.Retail?.Surplus is {} sale&&sale.Day==F.Day&&sale.Key==key;  // ↳ Die einmalige Auswahl bleibt am Tag auch nach der ersten Entnahme stabil.
    public Bargain? BargainFor(string key){  // ↳ Kombiniert die getrennten Angebotswege ohne Rabatt auf Rabatt.
        if(ScheduledOffer(key) is {} offer)return offer;  // ↳ Der Kalenderpreis hat Vorrang vor einer Regalaktion.
        if(!ShelfSaleFor(key))return null;  // ↳ Benachbarte Artikel derselben Gruppe bleiben beim Listenpreis.
        return new(SupplierOf(key),1<<(int)RangeGoods[key].Kind,F.Day,F.Day,OfferSteps[0],false){ShelfKey=key};  // ↳ Verwendet nur den kleinsten bereits beleggültigen Nachlass.
    }  // ↳ Ende der Preiswahl.
    Bargain? ScheduledOffer(string key){  // ↳ Ermittelt das stärkste reguläre Angebot für den Artikel.
        var item=RangeGoods[key];var from=SupplierOf(key);  // ↳ Initialisiert item mit RangeGoods[key]
        Bargain? best=null;  // ↳ Initialisiert best mit null
        foreach(var b in Bargains)  // ↳ Verarbeitet jedes b aus Bargains
            if(b.Supplier==from&&b.Covers(item.Kind)&&(best==null||b.Percent>best.Percent))best=b;  // ↳ Setzt best auf b, falls b.Supplier==from&&b.Covers(item.Kind)&&…
        return best;  // ↳ Liefert best
    }  // ↳ Ende von BargainFor
    // Short labels for the catalogue, the rack and the product sheet.
    public string OfferTag(string key)=>Off(key) is >0 and var percent?$"−{percent} %":"";  // ↳ OfferTag liefert je nach Off(key) is >0 and var… entweder $"−{percent} %" oder ""
    public string OfferNote(string key)=>ShelfSaleFor(key)?"Restposten heute":BargainFor(key) is {} b?$"{(b.Clearance?"Saisonschluss":"Angebot")} bis Tag {b.Until}":"";  // ↳ Weist auf den auf den heutigen Bestand beschränkten Preis hin.
    // Today's reduction in percent. Offers never add up, the larger one counts.
    public int Off(string key)=>BargainFor(key)?.Percent??0;  // ↳ Off liefert BargainFor(key)?… oder ersatzweise 0
    // Words the catalogue search finds while the reduction runs, with a leading blank.
    public string OfferTerms(string key)=>ShelfSaleFor(key)?" Angebot Rabatt reduziert Restposten Überbestand":  // ↳ Macht die einzelne Regalaktion über die bisherige Angebotssuche erreichbar.
        BargainFor(key) is {} b?b.Clearance?" Angebot Rabatt reduziert Saisonschluss":" Angebot Rabatt reduziert Angebotstage":"";  // ↳ Erhält die Suchwörter für reguläre Aktionen.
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
        if(S.Retail?.Surplus is {} sale&&ShelfSaleFor(sale.Key))yield return $"Restposten · {RangeGoods[sale.Key].Name} · {OnDisplay(sale.Key)} da · −{OfferSteps[0]} %";  // ↳ Das Angebot gilt für den genannten Artikel im Regal.
        foreach(var b in Bargains.Where(b=>LeadingKinds(b).Any()).OrderByDescending(b=>b.Percent))  // ↳ Verarbeitet jedes b aus Bargains.Where(b=>LeadingKinds(b).Any())…
            yield return $"{b.Supplier.Name} · {b.Percent} % auf {LeadingRange(b)} · {(b.Clearance?"Saisonschluss ":"")}bis Tag {b.Until}";  // ↳ Gibt $"{b.Supplier.Name} · {b.Percent} % auf… als nächsten Wert aus
        foreach(var b in BargainsAhead)  // ↳ Verarbeitet jedes b aus BargainsAhead
            yield return $"Ab morgen · {b.Supplier.Name} · {b.Percent} % auf {b.Range}";  // ↳ Gibt $"Ab morgen · {b.Supplier.Name} · {b… als nächsten Wert aus
    }  // ↳ Ende von BargainBoard
    // Lines for the market mailbox on the morning an offer begins. Without a ledger the farm has not used the market yet.
    public IEnumerable<string> OfferNews(){  // ↳ Definiert OfferNews mit Rückgabetyp IEnumerable<string>
        if(S.Retail?.Surplus is {} sale&&ShelfSaleFor(sale.Key))yield return $"Restposten · {RangeGoods[sale.Key].Name} blieb bisher unverkauft. Heute {OfferSteps[0]} % auf den Regalbestand, ohne Vorbestellungen.";  // ↳ Nennt Anlass, Ware und Preisgrenze im Marktpostfach.
        if(S.Retail==null)yield break;  // ↳ Beendet die Folge, falls S.Retail==null
        foreach(var b in Bargains.Where(b=>b.From==F.Day&&LeadingKinds(b).Any()))  // ↳ Verarbeitet jedes b aus Bargains.Where(b=>b.From==F…
            yield return b.Clearance?  // ↳ Gibt b.Clearance? BargainLine(b)+$" Im {Data… als nächsten Wert aus
                BargainLine(b)+$" Im {Data.Book.Seasons[SeasonOn(b.Until+1)]} sind sie nicht im Sortiment.":BargainLine(b);  // ↳ Verknüpft die Teilausdrücke mit +
    }  // ↳ Ende von OfferNews
}  // ↳ Ende von Valley
