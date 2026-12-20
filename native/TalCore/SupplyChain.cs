using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// BP-065.03 · The garden centre buys from seven suppliers, and each one needs its own time for a delivery.
// Ordered packs are on the road until the morning they are due. Snow holds every delivery back for a day.
// From the second season on, one supplier runs short for a few days in its busy season. Lead times, the
// snow rule and the shortages are game assumptions, not a model of real trade.
public sealed record Supplier(string Key,string Article,string Name,int Days,int Rush,SupplyKind[] Kinds)  // ↳ Definiert den Datensatz Supplier
{  // ↳ Beginn von Supplier
    public string The=>Article+" "+Name;  // ↳ The liefert Article+" "+Name
    public string Range=>string.Join(", ",Kinds);  // ↳ Range liefert string.Join(", ",Kinds)
}  // ↳ Ende von Supplier
// Packs of one article on the road and the morning they are due.
public sealed record Inbound(string Key,int Units,int Due);  // ↳ Definiert den Datensatz Inbound
// The supplier delivers nothing from the morning of From up to and including the morning of Until.
public sealed record Shortage(Supplier Supplier,int From,int Until);  // ↳ Definiert den Datensatz Shortage
// What a rack can expect. Next is the morning of the earliest delivery, 0 when nothing is missing.
public sealed record SupplyOutlook(Supplier Supplier,int OnOrder,int Next,int Units,Shortage? Gap,bool Snow)  // ↳ Fasst den ersten Zugang getrennt vom gesamten Nachbestellbedarf zusammen.
{  // ↳ Beginn des Lieferausblicks.
    public int Tonight {get;init;}  // ↳ Diese Menge würde der Händler heute Nacht zusätzlich bestellen.
    public int Later {get;init;}  // ↳ Der Rest umfasst auch vorläufig ausgesetzte Bestellungen.
    public int Resume {get;init;}  // ↳ Nennt den Abend der nächsten möglichen Bestellung nach einer Saisonpause, sonst null Tage Wartezeit.
    public int Missing=>OnOrder+Tonight+Later;  // ↳ Die erste Ankunft ist in diesen Mengen bereits enthalten.
}  // ↳ Ende des Lieferausblicks.
public sealed record ShelfPlan(string Key,int Wanted,int Free,int Cart,int Baskets,bool InSeason,bool NextInSeason,int OfferUntil,SupplyOutlook Delivery)  // ↳ Vergleicht eine Wunschmenge mit dem Regalbestand und dem ersten erwarteten Nachschub.
{  // ↳ Beginn der unverbindlichen Regalplanung.
    public int Available=>InSeason?Free:0;  // ↳ Außerhalb der Saison ist auch vorhandene Ware nicht im Verkauf.
    public int? Shortfall=>Delivery.Next==0?null:Math.Max(0,Wanted-(NextInSeason?Free+Delivery.Units:0));  // ↳ Zählt nur den ersten Zugang zu den heute freien Packungen hinzu.
    public bool OfferEnds=>OfferUntil>0&&OfferUntil<Delivery.Next;  // ↳ Warnt nur bei Ablauf vor dem erwarteten Liefertag.
}  // ↳ Ende der Regalplanung.
public sealed record SupplyRow(Supplier Supplier,int OnOrder,int Next,Shortage? Gap,bool Snow,string Status)  // ↳ Definiert den Datensatz SupplyRow
{  // ↳ Beginn von SupplyRow
    // Offer days or a clearance of this supplier, running today or starting tomorrow (Bargains.cs).
    public Bargain? Deal {get;init;}  // ↳ Definiert die Eigenschaft Deal vom Typ Bargain?
    public bool Held {get;init;}  // ↳ Unbezahlte Packungen sind gebunden, lösen aber noch keine Nachbestellung aus.
}  // ↳ Ende von SupplyRow

public sealed partial class Valley  // ↳ Definiert die Klasse Valley
{  // ↳ Beginn von Valley
    public static readonly Supplier[] Suppliers=[  // ↳ Initialisiert Suppliers mit [ new("saat","Das","Saatguthaus",1,0,…
        new("saat","Das","Saatguthaus",1,0,[SupplyKind.Saatgut,SupplyKind.Großpackungen]),  // ↳ Ergänzt das Feld Suppliers
        new("land","Der","Landhandel",1,3,[SupplyKind.Garten,SupplyKind.Tierbedarf]),  // ↳ Ergänzt das Feld Suppliers
        new("glas","Die","Glashütte",2,2,[SupplyKind.Küche]),  // ↳ Ergänzt das Feld Suppliers
        new("bau","Der","Baustoffhandel",2,1,[SupplyKind.Bauteile]),  // ↳ Ergänzt das Feld Suppliers
        new("stauden","Die","Staudengärtnerei",2,0,[SupplyKind.Kräuter,SupplyKind.Blütenstauden,SupplyKind.Kübelpflanzen]),  // ↳ Ergänzt das Feld Suppliers
        new("baumschule","Die","Baumschule",3,2,[SupplyKind.Obstbäume,SupplyKind.Gehölze,SupplyKind.Sträucher]),  // ↳ Ergänzt das Feld Suppliers
        new("werkzeug","Die","Werkzeugschmiede",3,-1,[SupplyKind.Werkzeuge])  // ↳ Ergänzt das Feld Suppliers
    ];  // ↳ Ergänzt das Feld Suppliers
    static readonly Dictionary<SupplyKind,Supplier> Sources=  // ↳ Initialisiert Sources mit Suppliers.SelectMany(s=>s.Kinds.Select…
        Suppliers.SelectMany(s=>s.Kinds.Select(kind=>(kind,s))).ToDictionary(p=>p.kind,p=>p.s);  // ↳ Ruft ToDictionary auf
    public static Supplier SupplierOf(string key)=>Sources[RangeGoods[key].Kind];  // ↳ SupplierOf liefert Sources[RangeGoods[key].Kind]
    // A postponed delivery is due at most this many mornings ahead: the longest shortage plus the morning after.
    public const int MaxSupplyDelay=4;  // ↳ Initialisiert MaxSupplyDelay mit 4
    public static int ShortageDays(int seasonLength)=>2+seasonLength/14;  // ↳ ShortageDays liefert 2+seasonLength/14

    // One shortage in every season but the very first. It hits a supplier in its busy season: seed and
    // perennials in spring, building material in summer, jars and trees in autumn, feed and compost in
    // winter. It starts on the third day of the season at the earliest, so that the notice two days
    // ahead falls into the same season.
    public Shortage? ShortageOfSeason(int quarter){  // ↳ Definiert ShortageOfSeason mit Rückgabetyp Shortage?
        if(quarter<1)return null;  // ↳ Liefert null, falls quarter<1
        var busy=Suppliers.Where(s=>s.Rush==quarter%4).ToArray();  // ↳ Initialisiert busy mit ein Array aus Suppliers.Where(s=>s.Rush==quarter%4)
        if(busy.Length==0)return null;  // ↳ Liefert null, falls busy.Length==0
        int length=F.Options.Length,days=ShortageDays(length);  // ↳ Legt length, days vom Typ int an
        uint draw=Mix(S.Seed,quarter*613+29);  // ↳ Initialisiert draw mit Mix(S.Seed,quarter*613+29)
        int from=F.Day-F.Calendar+quarter*length+2+(int)(draw%(uint)(length-days-2));  // ↳ Initialisiert from mit F.Day-F.Calendar+quarter*length+2+(int)…
        return new(busy[(int)((draw>>8)%(uint)busy.Length)],from,from+days-1);  // ↳ Liefert eine neue Instanz mit (busy[(int)((draw>>8)%(uint)busy.Length)]…
    }  // ↳ Ende von ShortageOfSeason
    public Shortage? ShortageOn(int day){  // ↳ Definiert ShortageOn mit Rückgabetyp Shortage?
        int calendar=F.Calendar+day-F.Day;  // ↳ Initialisiert calendar mit F.Calendar+day-F.Day
        return calendar>=0&&ShortageOfSeason(calendar/F.Options.Length) is {} gap&&day>=gap.From&&day<=gap.Until?gap:null;  // ↳ Liefert je nach calendar>=0&&ShortageOfSe… entweder gap oder null
    }  // ↳ Ende von ShortageOn
    // The shortage of this season while it is still ahead or running.
    public Shortage? ShortageAhead=>ShortageOfSeason(F.Calendar/F.Options.Length) is {} gap&&gap.Until>=F.Day?gap:null;  // ↳ ShortageAhead liefert je nach ShortageOfSeason(F… entweder gap oder null

    // The morning on which a delivery due on that day really arrives. Tomorrow's weather is the forecast.
    int Expected(Supplier from,int due){  // ↳ Definiert Expected mit Rückgabetyp int
        int day=Math.Max(due,F.Day+1);  // ↳ Initialisiert day mit den größeren Wert aus (due,F.Day+1)
        if(day==F.Day+1&&F.Forecast=="snow")day++;  // ↳ Erhöht day um eins, falls day==F.Day+1&&F.Forecast=="snow"
        if(ShortageOn(day) is {} gap&&gap.Supplier==from)day=gap.Until+1;  // ↳ Setzt day auf gap.Until+1, falls ShortageOn(day) is {} gap&&gap.Supplier=…
        return day;  // ↳ Liefert day
    }  // ↳ Ende von Expected
    public IReadOnlyList<Inbound> OnTheRoad=>S.Retail?.Incoming??(IReadOnlyList<Inbound>)[];  // ↳ OnTheRoad liefert S.Retail?.Incoming oder ersatzweise (IReadOnlyList<Inbou…
    public int OnOrder(string key)=>OnTheRoad.Where(s=>s.Key==key).Sum(s=>s.Units);  // ↳ OnOrder liefert die Summe für OnTheRoad.Where(s=>s.Key==key)
    int OpenNeed(string key)=>S.Retail?.Shelves.GetValueOrDefault(key) is {} stock?OpenNeedOf(stock):0;  // ↳ Liest den bezahlten Regalabgang auch bei alten Höfen ohne Händlerbuch.
    static int NightOrder(string key,int open)=>Math.Min(open,RangeGoods[key].Refill);  // ↳ Wendet dieselbe Mengengrenze bei Planung und Bestellung an.
    int FirstShelfDate(string key,int due){  // ↳ Die Disposition vermeidet neue Lieferungen in eine absehbare Verkaufspause.
        var seasons=OfferSeasons(RangeGoods[key].Kind);  // ↳ Dieselben Jahreszeiten steuern das sichtbare Regal.
        if(seasons.Count==4)return due;  // ↳ Ganzjährige Ware wird wie bisher sofort bestellt.
        int expected=ShortageOn(due) is {} gap&&gap.Supplier==SupplierOf(key)?gap.Until+1:due;  // ↳ Eine feststehende Liefersperre kann die Ankunft hinter das Saisonende schieben.
        if(seasons.Contains(SeasonOn(expected)))return due;  // ↳ Noch rechtzeitig nutzbare Ware fährt unverändert los.
        int start=expected-CalendarOf(expected)%F.Options.Length;  // ↳ Berechnet den Beginn der geschlossenen Saison unabhängig vom Startmonat.
        do start+=F.Options.Length;while(!seasons.Contains(SeasonOn(start)));  // ↳ Bestellt mit dem regulären Vorlauf zum ersten offenen Morgen.
        return start;  // ↳ Spätere Schneeverschiebungen ändern bereits aufgegebene Bestellungen nicht.
    }  // ↳ Ende der Saisonprüfung für neue Regallieferungen.
    public ShelfPlan PlanShelf(string key,int wanted){  // ↳ Prüft die aktuelle Artikelauswahl ohne Änderung des Händlerbuchs.
        var delivery=Outlook(key);  // ↳ Verwendet dieselben erwarteten Ankünfte wie der Lieferplan.
        bool listed=delivery.Next!=0&&OfferSeasons(RangeGoods[key].Kind).Contains(SeasonOn(delivery.Next));  // ↳ Berücksichtigt den Sortimentswechsel bis zur ersten Lieferung.
        return new(key,wanted,OnShelf(key),InCart(key),VillageHeld(key),InSeason(key),listed,BargainFor(key)?.Until??0,delivery);  // ↳ Trennt die vorübergehend gebundenen Packungen vom freien Bestand und den Verkäufen.
    }  // ↳ Ende der Artikelprüfung.
    public SupplyOutlook Outlook(string key){  // ↳ Definiert Outlook mit Rückgabetyp SupplyOutlook
        var from=SupplierOf(key);  // ↳ Initialisiert from mit SupplierOf(key)
        int next=0,units=0,ordered=0;  // ↳ Legt next, units, ordered vom Typ int an
        bool snow=false;  // ↳ Initialisiert snow mit false
        void Add(int due,int n){  // ↳ Definiert die lokale Funktion Add
            int day=Expected(from,due);  // ↳ Initialisiert day mit Expected(from,due)
            if(next!=0&&day>next)return;  // ↳ Beendet den Aufruf, falls next!=0&&day>next
            snow=day==next&&snow||due<=F.Day+1&&F.Forecast=="snow";  // ↳ Behält den Schneehinweis, wenn sich zwei Ankünfte am selben Morgen treffen.
            units=day==next?units+n:n;next=day;  // ↳ Addiert nur Lieferungen zum frühesten erwarteten Termin.
        }  // ↳ Ende von Add
        foreach(var load in OnTheRoad.Where(s=>s.Key==key)){ordered+=load.Units;Add(load.Due,load.Units);}  // ↳ Verarbeitet jedes load aus OnTheRoad.Where(s=>s.Key==key)
        // Whatever is still missing goes out with tonight's order.
        int open=OpenNeed(key)-ordered,portion=NightOrder(key,open);  // ↳ Bereits bestellte Ware bleibt unabhängig von der Saison unterwegs.
        int due=F.Day+from.Days,first=portion>0?FirstShelfDate(key,due):due;  // ↳ Erst den freien Fehlbestand zum nächsten nutzbaren Termin disponieren.
        if(portion>0)Add(first,portion);  // ↳ Die Vorschau nennt auch während einer Pause die erste erwartete Teilmenge.
        int tonight=first==due?portion:0;  // ↳ In der Pause fährt kein zusätzlicher Wagen los.
        var gap=ShortageAhead is {} ahead&&ahead.Supplier==from&&ahead.From<=F.Day+2?ahead:null;  // ↳ Initialisiert gap mit je nach ShortageAhead is {}… entweder ahead oder null
        return new(from,ordered,next,units,gap,next!=0&&snow){Tonight=tonight,Later=open-tonight,Resume=first==due?0:first-from.Days};  // ↳ Zieht die Lieferdauer vom nächsten geeigneten Morgen ab.
    }  // ↳ Ende von Outlook
    public string DayName(int day)=>(day-F.Day) switch{<=0=>"heute",1=>"morgen früh",2=>"übermorgen",var n=>$"in {n} Tagen"};  // ↳ DayName liefert den passenden Fall für (day-F.Day)
    // One sentence for every place that used to promise goods for the next morning.
    public string RestockNote(string key){  // ↳ Definiert RestockNote mit Rückgabetyp string
        var o=Outlook(key);  // ↳ Initialisiert o mit Outlook(key)
        if(o.Next==0)return "";  // ↳ Für ein volles Regal ist kein Lieferhinweis nötig.
        if(o.Resume>0&&o.OnOrder==0)return $"Saisonpause · Bestellung an Tag {o.Resume}, Nachschub ab Tag {o.Next}.";  // ↳ Unterscheidet spätere Bestellung und Ankunft.
        if(o.Gap is {} gap&&o.Next>gap.Until)  // ↳ Liefert $"Lieferengpass bis Tag {gap.Until} ·…, falls o.Gap is {} gap&&o.Next>gap.Until
            return $"Lieferengpass bis Tag {gap.Until} · Nachschub {DayName(o.Next)}.";  // ↳ Liefert $"Lieferengpass bis Tag {gap.Until} ·…
        if(o.Snow)return $"Schnee hält die Lieferung auf. Nachschub {DayName(o.Next)}.";  // ↳ Liefert $"Schnee hält die Lieferung auf. Nachschub…, falls o.Snow
        return $"Nachschub {DayName(o.Next)} · {o.Units} Stück.";  // ↳ Liefert $"Nachschub {DayName(o.Next)} · {o.Units}…
    }  // ↳ Ende von RestockNote
    // The short form for the catalogue: who delivers the article and when the rack is filled again.
    public string SupplyLine(string key)=>SupplyText(Outlook(key));  // ↳ Holt den Lieferstand nur bei direkter Abfrage über die Artikelkennung.
    public string SupplyText(SupplyOutlook o){  // ↳ Formatiert den bereits ermittelten Lieferstand für den Katalog.
        if(o.Next==0)return o.Supplier.Name+" · "+(o.Gap is {} ahead?ahead.From<=F.Day?$"Engpass bis Tag {ahead.Until}":$"Engpass ab Tag {ahead.From}":  // ↳ Liefert o.Supplier.Name+" · "+(o.Gap is {}…, falls o.Next==0
            o.Supplier.Days==1?"liefert über Nacht":$"liefert in {o.Supplier.Days} Tagen");  // ↳ Verknüpft die Teilausdrücke mit ==
        if(o.Resume>0&&o.OnOrder==0)return $"Saisonpause · ab Tag {o.Next}";  // ↳ Zeigt auch am Artikel den frühesten Nachschub.
        if(o.Gap is {} gap&&o.Next>gap.Until)return $"Engpass · Nachschub {DayName(o.Next)}";  // ↳ Bei sonstigem Lieferstau bleibt die Engpassanzeige erhalten.
        return o.Snow?$"Schnee · Nachschub {DayName(o.Next)}":$"Nachschub {DayName(o.Next)} · {o.Units} Stück";  // ↳ Liefert je nach o.Snow entweder $"Schnee ·… oder $"Nachschub…
    }  // ↳ Ende des Lieferhinweises.
    // The delivery board of the garden centre, one row per supplier. Next includes tonight's order.
    public IEnumerable<SupplyRow> SupplyBoard(){  // ↳ Definiert SupplyBoard mit Rückgabetyp IEnumerable<SupplyRow>
        var ahead=ShortageAhead;  // ↳ Initialisiert ahead mit ShortageAhead
        var racks=S.Retail?.Shelves.Keys.Select(Outlook).Where(o=>o.Next!=0).ToArray()??[];  // ↳ Initialisiert racks mit S.Retail?.Shelves… oder ersatzweise []
        foreach(var from in Suppliers){  // ↳ Verarbeitet jedes from aus Suppliers
            var own=racks.Where(o=>o.Supplier==from).ToArray();  // ↳ Initialisiert own mit ein Array aus racks.Where(o=>o.Supplier==from)
            var gap=ahead!=null&&ahead.Supplier==from&&ahead.From<=F.Day+2?ahead:null;  // ↳ Initialisiert gap mit je nach ahead!=null&&ahead… entweder ahead oder null
            bool snow=own.Any(o=>o.Snow);  // ↳ Initialisiert snow mit ob es einen Treffer in own gibt
            var deal=Bargains.Where(b=>b.Supplier==from).MaxBy(b=>b.Percent)??BargainsAhead.FirstOrDefault(b=>b.Supplier==from);  // ↳ Initialisiert deal mit Bargains.Where(b=>b… oder ersatzweise BargainsAhead…
            string status=gap!=null&&gap.From<=F.Day?$"Engpass bis Tag {gap.Until}":gap!=null?$"Engpass ab Tag {gap.From}":  // ↳ Initialisiert status mit je nach gap!=null&&gap.From<=F… entweder $"Engpass bis Tag… oder gap!=null?$"Engpa…
                snow?"Schnee · einen Tag später":deal!=null&&deal.From>F.Day?deal.Clearance?"Saisonschluss ab morgen":"Angebot ab morgen":  // ↳ Ergänzt den Wert für status
                deal!=null?$"{(deal.Clearance?"Saisonschluss":"Angebot")} {deal.Percent} %":  // ↳ Verknüpft die Teilausdrücke mit !=
                from.Days==1?"liefert über Nacht":$"liefert in {from.Days} Tagen";  // ↳ Verknüpft die Teilausdrücke mit ==
            bool held=Cart?.Lines.Any(l=>SupplierOf(l.Key)==from)==true||HallGuests.Any(g=>!g.Leaving&&g.Basket.Any(k=>SupplierOf(k)==from));  // ↳ Beachtet auch Körbe, bevor für den Artikel ein erster Verkauf vorliegt.
            yield return new(from,own.Sum(o=>o.OnOrder),own.Length==0?0:own.Min(o=>o.Next),gap,snow,status){Deal=deal,Held=held};  // ↳ Verhindert eine Vollmeldung bei vorübergehend fehlenden Packungen.
        }  // ↳ Ende von Schleife über Suppliers
    }  // ↳ Ende von SupplyBoard
    // The loads on the road with the morning they are expected, earliest first.
    public IEnumerable<(Inbound Load,int Day)> Arrivals()=>OnTheRoad  // ↳ Arrivals liefert OnTheRoad .Select(s=>(s,Expected…
        .Select(s=>(s,Expected(SupplierOf(s.Key),s.Due))).OrderBy(p=>p.Item2).ThenBy(p=>p.s.Key,StringComparer.Ordinal);  // ↳ Ergänzt die Argumente von OnTheRoad .Select
    // One line for the market mailbox on the morning it matters. Without a ledger the farm has not used the market yet.
    public string? SupplyNews(){  // ↳ Definiert SupplyNews mit Rückgabetyp string?
        if(S.Retail==null)return null;  // ↳ Liefert null, falls S.Retail==null
        if(ShortageAhead is {} gap){  // ↳ Führt den Zweig aus, wenn ShortageAhead is {} gap
            string range=string.Join(", ",gap.Supplier.Kinds);  // ↳ Initialisiert range mit string.Join(", ",gap.Supplier.Kinds)
            // When, who and which departments come first: the mailbox card shows only the first two lines.
            if(gap.From==F.Day+2)return $"Lieferengpass von Tag {gap.From} bis Tag {gap.Until} · {gap.Supplier.The} ({range}) liefert dann nicht. Was im Regal steht, bleibt zu kaufen.";  // ↳ Liefert $"Lieferengpass von Tag {gap.From} bis Tag…, falls gap.From==F.Day+2
            if(gap.From==F.Day)return $"Lieferengpass bis Tag {gap.Until} · {gap.Supplier.The} ({range}) liefert nicht. Was im Regal steht, bleibt zu kaufen.";  // ↳ Liefert $"Lieferengpass bis Tag {gap.Until} · {gap…, falls gap.From==F.Day
        }  // ↳ Ende von Bedingung ShortageAhead is {} gap
        if(F.Weather=="snow"&&OnTheRoad.Count>0)return "Schnee · Die Lieferwagen kommen heute nicht ins Tal. Nachschub für den Fachmarkt frühestens morgen früh.";  // ↳ Liefert "Schnee · Die Lieferwagen kommen heute…, falls F.Weather=="snow"&&OnTheRoad.Count>0
        return null;  // ↳ Liefert null
    }  // ↳ Ende von SupplyNews

    internal decimal SupplierUnitCost(string key)=>Euro.Round(ListPrice(key,1)*.65m);  // ↳ Der Lieferant berechnet 65 % je Artikel. Erst den Stückpreis runden, danach die Menge anwenden.
    void RestockRetail(){  // ↳ Definiert die Aktion RestockRetail
        if(S.Retail is not {} shop)return;  // ↳ Beendet den Aufruf, falls S.Retail is not {} shop
        ExpireReceipts(shop);  // ↳ Ruft ExpireReceipts mit shop auf
        var road=shop.Incoming??[];  // ↳ Initialisiert road mit shop.Incoming oder ersatzweise []
        // Every night the retailer orders what the racks lack and what is not on the road yet.
        foreach(var (key,stock) in shop.Shelves.OrderBy(p=>p.Key,StringComparer.Ordinal)){  // ↳ Setzt RestockRetail fort
            int open=OpenNeedOf(stock)-road.Where(s=>s.Key==key).Sum(s=>s.Units);  // ↳ Bestellt nur noch nicht gedeckte Verkäufe.
            int units=NightOrder(key,open);  // ↳ Die nächtliche Obergrenze gilt auch bei aufgelaufenem Bedarf.
            if(units<=0)continue;  // ↳ Ohne ungebundenen Bedarf erfolgt keine zweite Bestellung.
            int due=F.Day+SupplierOf(key).Days-1;  // ↳ Der Tageswechsel liegt bereits hinter dem Bestellabend.
            if(FirstShelfDate(key,due)==due)road.Add(new(key,units,due));  // ↳ Nur den zusätzlichen Nachschub vor der Saisonpause aussetzen.
        }  // ↳ Ende von RestockRetail
        bool snow=F.Weather=="snow";  // ↳ Initialisiert snow mit F.Weather=="snow"
        var gap=ShortageOn(F.Day);  // ↳ Initialisiert gap mit ShortageOn(F.Day)
        List<Inbound> waiting=[];  // ↳ Initialisiert waiting mit []
        // The suppliers whose vans reach the dispatch gate this morning (Preorders.cs).
        HashSet<string> vans=[];  // ↳ Initialisiert vans mit []
        foreach(var load in road.OrderBy(s=>s.Due).ThenBy(s=>s.Key,StringComparer.Ordinal)){  // ↳ Verarbeitet jedes load aus road.OrderBy(s=>s.Due).ThenBy(s=>s.Key…
            if(load.Due>F.Day){waiting.Add(load);continue;}  // ↳ Führt den Zweig aus, wenn load.Due>F.Day
            if(snow){waiting.Add(load with{Due=F.Day+1});continue;}  // ↳ Führt den Zweig aus, wenn snow
            if(gap!=null&&gap.Supplier==SupplierOf(load.Key)){waiting.Add(load with{Due=gap.Until+1});continue;}  // ↳ Führt den Zweig aus, wenn gap!=null&&gap.Supplier==SupplierOf(load…
            decimal wholesale=SupplierUnitCost(load.Key);  // ↳ Verwendet den gerundeten Stückpreis des Lieferanten.
            if(wholesale<=0)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls wholesale<=0
            // The retailer pays on delivery. What the till cannot cover goes back and is ordered again.
            int units=(int)Math.Min(load.Units,decimal.Floor(shop.Capital/wholesale));  // ↳ Initialisiert units mit (int)Math.Min(load.Units,decimal.Floor…
            var stock=shop.Shelves[load.Key];  // ↳ Initialisiert stock mit shop.Shelves[load.Key]
            stock.Restocked+=units;  // ↳ Ergänzt stock.Restocked um units
            stock.Cost+=wholesale*units;shop.Capital-=wholesale*units;  // ↳ Ergänzt stock.Cost um wholesale*units
            if(units>0)vans.Add(SupplierOf(load.Key).Key);  // ↳ Ergänzt SupplierOf(load.Key).Key in vans, falls units>0
        }  // ↳ Ende von Schleife über road.OrderBy(s=>s.Due)…
        ChooseShelfSale(shop);  // ↳ Berücksichtigt die tatsächlichen Regalmengen nach der Ankunft und noch vorhandene Bestellungen.
        SettlePreorders(shop,vans);  // ↳ Ruft SettlePreorders auf
        shop.Docked=vans.Count==0?null:[..Suppliers.Select(s=>s.Key).Where(vans.Contains)];  // ↳ Setzt shop.Docked auf je nach vans.Count==0 entweder null oder [..Suppliers…
        // One entry per article and morning, in a fixed order. An empty road is not stored.
        shop.Incoming=waiting.Count==0?null:[..waiting.GroupBy(s=>(s.Due,s.Key))  // ↳ Setzt shop.Incoming auf je nach waiting.Count==0 entweder null oder [..waiting…
            .Select(g=>new Inbound(g.Key.Key,g.Sum(s=>s.Units),g.Key.Due))  // ↳ Ergänzt die Argumente von waiting.GroupBy(s=>(s.Due,s…
            .OrderBy(s=>s.Due).ThenBy(s=>s.Key,StringComparer.Ordinal)];  // ↳ Ergänzt die Argumente von waiting.GroupBy(s=>(s.Due,s…
    }  // ↳ Ende von RestockRetail
    bool ValidSupply(RetailLedger shop){  // ↳ Definiert ValidSupply mit Rückgabetyp bool
        if(shop.Incoming is not {} road)return true;  // ↳ Liefert true, falls shop.Incoming is not {} road
        if(road.Count==0)return false;  // ↳ Liefert false, falls road.Count==0
        for(int i=0;i<road.Count;i++){  // ↳ Wiederholt den Schritt, solange i<road.Count
            var load=road[i];  // ↳ Initialisiert load mit road[i]
            if(load is not {Key:not null,Units:>0}||!shop.Shelves.ContainsKey(load.Key)||  // ↳ Liefert false, falls load is not {Key:not null…
               load.Due<=F.Day||load.Due>F.Day+MaxSupplyDelay)return false;  // ↳ Verknüpft die Teilausdrücke mit <=
            if(i>0&&(road[i-1].Due>load.Due||road[i-1].Due==load.Due&&string.CompareOrdinal(road[i-1].Key,load.Key)>=0))return false;  // ↳ Liefert false, falls i>0&&(road[i-1].Due>load.Due||road[i-1]…
        }  // ↳ Ende von Zählschleife
        return road.GroupBy(s=>s.Key).All(g=>g.Sum(s=>(long)s.Units)<=OpenNeedOf(shop.Shelves[g.Key]));  // ↳ Liefert road.GroupBy(s=>s.Key).All(g=>g.Sum(s=>…
    }  // ↳ Ende von ValidSupply
    static int OpenNeedOf(RetailStock stock)=>stock.Sold+stock.Village-stock.Restocked;  // ↳ OpenNeedOf liefert stock.Sold+stock.Village-stock.Restocked
}  // ↳ Ende von Valley
