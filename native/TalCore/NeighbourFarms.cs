using System.Text.Json.Serialization;  // ↳ Importiert System.Text.Json.Serialization
using Bloom;  // ↳ Importiert Bloom
using static Bloom.Result;  // ↳ Importiert Bloom.Result
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Bloom World. Three farms beyond the map grow one crop at a time and deliver to the
// regional market. They choose among their own in-season crops, the kernel fixes growth
// time, quantity and the bounded supply. Nothing here touches the farm's stock or cash.
public sealed record FarmPlan(string Crop,int Sown,int Due,int Units,bool Final=false)  // ↳ Definiert den Datensatz FarmPlan
{  // ↳ Beginn von FarmPlan
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public decimal Opening {get;init;}  // ↳ Am Anbautag bekannter öffentlicher Kurs für diese Ware.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public bool SalesSignals {get;init;}  // ↳ Nur bei der Aussaat den gewählten Vergleich binden.
    [JsonIgnore] public bool OwnPrice=>Opening>0;  // ↳ Ohne Startkurs gilt die frühere feste Lieferung.
    internal bool Valid(int day,int lot)=>Crop!=null&&Valley.Content.Crop(Crop)&&Sown>=1&&Sown<=day&&Due>Sown&&Due-Sown<=40&&  // ↳ Frühere Anbaugrenzen gelten weiter.
        Units>=1&&Units<=lot&&Euro.Valid(Opening)&&Opening<=500&&(!SalesSignals||OwnPrice);  // ↳ Höchstens fünf Stück je Feld, das der Hof pachten kann (BP-086.03). Die Zusatzstrategie setzt eine eigene Preisgrenze voraus.
}  // ↳ Ende von FarmPlan
public sealed record FarmOffer(string Crop,int Harvest,int Day,int Units,decimal Before,decimal Ask,decimal Offered,int Attempts){  // ↳ Pro Betrieb nur die letzte Partie und genau eine morgendliche Entscheidung.
    [JsonIgnore] public long Deadline=>(long)Harvest+Math.Min(2,Valley.ShelfLife(Crop)-1);  // ↳ Vor Verderb höchstens zwei weitere Morgen warten.
    [JsonIgnore] public bool Lost=>Day-Harvest>=Valley.ShelfLife(Crop);  // ↳ Kalendergrenzen ohne Überlauf prüfen.
    [JsonIgnore] public bool Clearance=>Day>=Deadline&&!Lost;  // ↳ Die letzte mögliche Runde erlaubt einen Abverkauf.
    [JsonIgnore] public bool Sold=>!Lost&&Offered>=Units*Ask;  // ↳ Nur die ganze Partie gemeinsam liefern.
    [JsonIgnore] public int Left=>Sold||Lost?0:Units;  // ↳ Kein erfundener Bestand nach Lieferung oder Verderb.
    [JsonIgnore] public int Rejected=>Attempts-(Sold?1:0);  // ↳ Vergebliche Anfragen getrennt vom tatsächlichen Absatz.
    [JsonIgnore] public decimal Proceeds=>Sold?Offered:0;  // ↳ Der Regionalmarkt zahlt seine gebundene Staffelung.
    [JsonIgnore] public decimal Seeds=>Valley.SeedCost(Crop,Units);  // ↳ Vergleichbare Saatkosten zum Katalogpreis anteilig nach Erntemenge, dieselbe Rechnung wie die Kasse des Betriebs.
    internal bool Valid(int today,NeighbourFarm farm)=>Crop!=null&&Valley.Content.Crop(Crop)&&Harvest>=2&&Harvest<=Day&&Day<=today&&  // ↳ Keine künftigen Verkäufe.
        Units>=1&&Units<=farm.Lot&&Attempts is >=1 and <=3&&Attempts<=Day-Harvest+1&&  // ↳ Partiegrenze des Hofs, maximal ein Versuch täglich, kein erneutes Anbieten nach Ablauf.
        Euro.Valid(Before)&&Before is >0 and <=500&&Euro.Valid(Ask)&&Ask is >0 and <=500&&Euro.Valid(Offered)&&Offered<=Units*500&&  // ↳ Sichere Preisgrenzen und Centbeträge.
        (Lost?Offered==0:Offered>0)&&(!Clearance||Sold)&&  // ↳ Am letzten Tag wird ein vorhandenes Gebot angenommen.
        (Left==0||farm.Plan==null&&farm.LastDay<Harvest)&&  // ↳ Ein gelagerter Posten belegt die Anbauentscheidung bis zur Abgabe.
        (!Sold||farm.LastDay==Day&&farm.Last==Crop&&farm.Earned>=Offered&&farm.Units>=Units);  // ↳ Der jüngste bezahlte Verkauf muss im Betriebsstand vorhanden sein.
}  // ↳ Keine zusätzlichen Konten oder Preisänderungen im Spielerhof.
public sealed record RegionalSale(int Farm,string Crop,int Day,int Units,decimal Paid,bool Market,int Season,decimal Demand,int Supply,int Gap){  // ↳ Der Regionalmarkt rechnet die gesamte Partie vor ihrem eigenen Preisabschlag ab.
    internal bool Valid(int id,int lot){  // ↳ Dieselbe Preisrechnung ohne Zugriff auf die später veränderte Marktlage.
        if(Farm!=id||string.IsNullOrEmpty(Crop)||!Valley.Content.Crop(Crop)||Units<1||Units>lot||Season is <0 or >3||  // ↳ Keine fremden Belege, nicht handelbaren Kulturen oder zu großen Partien übernehmen.
           Demand is <0 or >2||Supply<0||Supply>int.MaxValue-lot||Gap is <0 or >100||!Euro.Valid(Paid)||Paid<=0)return false;  // ↳ Beträge, Angebotsmenge und Einflussfaktoren begrenzen.
        if(!Market&&(Demand!=1||Supply!=0||Gap!=0))return false;  // ↳ Festpreise enthalten keine Markteinflüsse.
        var good=Valley.Content.Goods[Crop];decimal basis=good.Base*(Demand*(Market&&good.Season.Contains(Season)?1.12m:1m));  // ↳ Die damalige Saison bleibt auch nach einer Kalenderänderung erhalten.
        decimal total=0;for(int i=0;i<Units;i++)total+=Game.GradedPrice(Market?basis*Game.SupplyFactor(Supply+i,Gap):basis,1);  // ↳ Festpreise sind wie im echten Absatz unabhängig von der Menge.
        return Paid==Math.Min(Units*500m,total);  // ↳ Den gleichen Höchstbetrag wie bei der Lieferung anwenden.
    }  // ↳ Ende der Belegprüfung.
}  // ↳ Ende der unveränderlichen Abnahme.
public sealed class RegionalBook{  // ↳ Der Anfangsbestand verhindert erfundene Einzelangaben bei älteren Spielständen.
    public const int Limit=6;  // ↳ Je Betrieb nur die jüngsten sechs bezahlten Partien aufbewahren.
    public int Earlier;public long Units;public decimal Paid;  // ↳ Frühere Verkäufe gehen nur in den Saldo ein.
    public List<RegionalSale> Sales=[];  // ↳ Neueste Zahlung zuerst.
    internal void Add(RegionalSale sale){  // ↳ Nur nach durchgeführter Lieferung aufrufen.
        Sales.Insert(0,sale);if(Sales.Count<=Limit)return;  // ↳ Ein Versuch ohne Zahlung verdrängt keinen Beleg.
        var last=Sales[^1];Sales.RemoveAt(Limit);Earlier++;Units+=last.Units;Paid+=last.Paid;  // ↳ Älteste Abnahme wertgleich vortragen.
    }  // ↳ Ende der Fortschreibung.
    internal bool Valid(NeighbourFarm farm){  // ↳ Keine Lücken, Doppelungen oder abweichenden Betriebssalden zulassen.
        if(Sales is not {Count:>=1 and <=Limit}||Earlier!=farm.Deliveries-Sales.Count||Earlier<0||Units<Earlier||Units>(long)Earlier*farm.Lot||  // ↳ Den früheren Bestand auch für importierte Höfe prüfen.
           !Euro.Valid(Paid)||Paid>Units*500||Earlier>0&&Paid<=0)return false;  // ↳ Ein Vortrag ohne Umsatz darf keine Lieferung vortäuschen.
        int last=int.MaxValue;long units=Units;decimal paid=Paid;  // ↳ Aus unveränderten Belegen den Endstand rekonstruieren.
        foreach(var sale in Sales){  // ↳ Pro Betrieb gibt es höchstens eine Abnahme am Tag.
            if(sale==null||sale.Day<2||sale.Day>=last||!sale.Valid(farm.Id,farm.Lot))return false;  // ↳ Auch doppelte und vertauschte Einträge abweisen.
            last=sale.Day;units+=sale.Units;paid+=sale.Paid;  // ↳ Nur geprüfte Werte addieren.
        }  // ↳ Ende des Einzelabgleichs.
        var newest=Sales[0];return last>Earlier+1&&newest.Day==farm.LastDay&&newest.Crop==farm.Last&&units==farm.Units&&paid==farm.Earned&&  // ↳ Die letzte Lieferung muss zum Gesamtstand passen.
            (farm.Answer is not {Sold:true} answer||answer.Proceeds==newest.Paid&&answer.Units==newest.Units);  // ↳ Einen bezahlten Preisversuch mit dem Abrechnungsbeleg verbinden.
    }  // ↳ Ende des Saldenvergleichs.
}  // ↳ Ende des regionalen Verkaufsbuchs.
public sealed record RegionalChoice(string Key,int Days,decimal Price,decimal Today=0,decimal Paid=0,int Sold=0,decimal Demand=1){  // ↳ Preis ist die Vergleichsgröße nach Berücksichtigung der Wiederholung.
    [JsonIgnore] public decimal Score=>Price/Days;  // ↳ Der gleiche Tageswert bestimmt die Rangfolge in Vorschau und Anbau.
}  // ↳ Ende der Kulturübersicht.
public sealed class NeighbourFarm  // ↳ Definiert die Klasse NeighbourFarm
{  // ↳ Beginn von NeighbourFarm
    public const int Count=3,MaxUnits=5;  // ↳ Legt Count, MaxUnits vom Typ int an
    public int Id,Deliveries,LastDay;  // ↳ Legt Id, Deliveries, LastDay vom Typ int an
    // Day of the last rest. Between two deliveries a farm rests one day at most, whoever decides.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Rest;  // ↳ Legt Rest vom Typ int an
    public long Units;  // ↳ Legt Units vom Typ long an
    public decimal Earned;  // ↳ Legt Earned vom Typ decimal an
    // BP-086.02: Saatgut, das der Betrieb bei jeder Aussaat aus seiner eigenen Kasse bezahlt. Fehlt bei älteren Höfen.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public decimal Spent;  // ↳ Kasse des Betriebs = Startkapital + Erlös − Saatgut, ohne Zugriff auf die Hofkasse.
    public string Last="";  // ↳ Initialisiert Last mit ""
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public FarmPlan? Plan;  // ↳ Legt Plan vom Typ FarmPlan? an
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public FarmOffer? Answer;  // ↳ Keine neuen Pflichtfelder für bisherige Höfe.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public RegionalBook? Book;  // ↳ Vor der ersten neu erfassten Abnahme gibt es keine nachgebildeten Altbelege.
    // BP-086.03: Betriebsbuch mit Feldern, Personal, Kosten, Kredit und Nachfolge. Fehlt ohne Börse mit Nachbarhöfen.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public RivalFirm? Firm;  // ↳ Ältere Höfe behalten ihre Bytes, bis die Nachbarhöfe am Markt der Börse wirtschaften.
    // Größte Partie: fünf Stück je Feld, das der Hof höchstens pachten kann. Ohne Betriebsbuch ein Feld wie bisher.
    [JsonIgnore] public int Lot=>MaxUnits*(Firm==null?1:RivalFirm.MaxFields(Id));  // ↳ Grenze für Anbau, Angebot und Belege, auch nach einem abgegebenen Feld.
    [JsonIgnore] public string Strategy=>Id switch{0=>"Menge",1=>"Premium",_=>"Wettbewerb"};  // ↳ Feste Ausrichtung je realem Nachbarbetrieb.
    internal static bool Valid(List<NeighbourFarm> farms,int day)=>farms is {Count:Count}&&  // ↳ Valid liefert farms is {Count:Count}&& farms.Select((f,i…
        farms.Select((f,i)=>f!=null&&f.Id==i&&f.Check(day)).All(ok=>ok)&&  // ↳ Jeder Hof für sich gültig.
        (farms.All(f=>f.Firm==null)||farms.All(f=>f.Firm!=null&&Same(f.Firm.Weeks,farms[0].Firm!.Weeks)&&Same(f.Firm.Years,farms[0].Firm!.Years)));  // ↳ Alle Betriebsbücher entstehen am selben Morgen und schreiben ihre Stände an denselben Tagen (BP-086.03).
    static bool Same(List<RivalMark> a,List<RivalMark> b)=>a.Select(m=>m?.Day).SequenceEqual(b.Select(m=>m?.Day));  // ↳ Gleiche Stichtage für die Marktanteile.
    // A delivery is booked at dawn before any decision, so a rest on that day came after it.
    [JsonIgnore] public bool Rested=>Rest>0&&Rest>=LastDay;  // ↳ Rested liefert Rest>0&&Rest>=LastDay
    bool Check(int day)=>(Book==null||Book.Valid(this))&&(Answer==null||Answer.Valid(day,this))&&(Plan==null||Plan.Valid(day,Lot)&&Plan.Sown>Rest)&&Rest>=0&&Rest<=day&&Deliveries is >=0 and <=1_000_000&&Units>=Deliveries&&Units<=(long)Deliveries*Lot&&  // ↳ Die Einzelbelege nur bei vorhandenem Verkaufsbuch verlangen.
        (Firm==null||Firm.Valid(this,day))&&  // ↳ Betriebsbuch mit Feldern, Kosten und Kredit (BP-086.03).
        Euro.Valid(Earned)&&Earned>=0&&Earned<=Units*500&&Euro.Valid(Spent)&&Spent>=0&&Valley.RivalCash(this)>=0&&Last!=null&&(Deliveries==0?Last==""&&LastDay==0:Valley.Content.Crop(Last)&&LastDay>=2&&LastDay<=day);  // ↳ Beträge in Cent, die Kasse aus Startkapital, Erlös, Saatgut und Betriebsbuch ist nie negativ.
}  // ↳ Ende von NeighbourFarm

public sealed partial class Valley  // ↳ Definiert die Klasse Valley
{  // ↳ Beginn von Valley
    static readonly (string Name,string[] Crops)[] Estates=[  // ↳ Initialisiert Estates mit [ ("Hof Lindenau",["carrot","beet"…
        ("Hof Lindenau",["carrot","beet","radish","kohlrabi","kale","pumpkin","potato","onion","celery","broccoli","leek","parsnip","scorzonera"]),  // ↳ Hof Lindenau baut auch die Wintergemüse Lauch, Pastinake und Schwarzwurzel an.
        ("Gärtnerei Sonnenhang",["tomato","zucchini","bean","pea","basil","chive","sunflower","lavender","cucumber","watermelon","parsley","mint","paprika","chili","aubergine"]),  // ↳ Ergänzt das Feld Estates
        ("Bachwiesenhof",["lettuce","spinach","chard","berry","lambslettuce","fennel","garlic","broadbean","radicchio"])];  // ↳ Der Bachwiesenhof baut auch Radicchio an.
    public static string EstateName(int id)=>Estates[id].Name;  // ↳ EstateName liefert Estates[id].Name
    public IReadOnlyList<NeighbourFarm> Neighbours=>S.Intelligence?.Farms??(IReadOnlyList<NeighbourFarm>)Array.Empty<NeighbourFarm>();  // ↳ Neighbours liefert S.Intelligence?… oder ersatzweise (IReadOnlyList<Neigh…
    internal HashSet<string> NeighbourArrivals(int day)=>Neighbours.Where(f=>f.LastDay==day).Select(f=>f.Last).ToHashSet();  // ↳ NeighbourArrivals liefert Neighbours.Where(f=>f.LastDay==day).Select…
    // The farm that decides today: an idle one, or the one whose decision of this morning may still be revised.
    internal NeighbourFarm? Planner=>S.Intelligence?.Farms is {} farms?  // ↳ Planner liefert je nach S.Intelligence?.Farms is… entweder farms.FirstOrDefa… oder null
        farms.FirstOrDefault(f=>f.Plan is {Final:false} p&&p.Sown==F.Day)??farms.FirstOrDefault(f=>f.Plan==null&&f.Answer is not {Left:>0}&&f.Rest!=F.Day&&f.Firm is not {Closed:>0}):null;  // ↳ Keine neue Aussaat, bevor der Lagerrest geklärt ist, und keine auf einem aufgegebenen Hof (BP-086.03).
    bool UsesSales(NeighbourFarm farm)=>farm.Plan?.SalesSignals??((RivalRule||Policy("world") is {PricePlans:true,SalesSignals:true})&&F.Options.Market);  // ↳ Keine bestehende Aussaat auf eine neue Strategie umstellen. Die Kernregel der Nachbarhöfe am Markt vergleicht immer mit dem heutigen Markt (BP-086.02).
    public IReadOnlyList<RegionalChoice> RegionalChoices(int id)=>id>=0&&id<Neighbours.Count?SeasonChoices(Neighbours[id],true):[];  // ↳ Heutiger Vergleich auf Wunsch, ohne Anbau oder Verkauf.
    internal IReadOnlyList<RegionalChoice> SeasonChoices(NeighbourFarm farm,bool compare=false)=>  // ↳ Nur die bekannten Saisonkulturen des eigenen Betriebs zulassen.
        SeasonRates(farm,compare).OrderByDescending(x=>x.Score).ThenBy(x=>x.Key,StringComparer.Ordinal).Take(3).ToArray();  // ↳ Höchstens drei gleichartig bewertete Kandidaten.
    // Alle heutigen Saisonkulturen des Betriebs mit Bewertung, ohne Reihenfolge. Die Kernregel der Nachbarhöfe gewichtet
    // sie zuerst nach ihrer Reaktion auf deine Verkäufe und die Lage (BP-086.03), danach gilt dieselbe Auswahl.
    internal IEnumerable<RegionalChoice> SeasonRates(NeighbourFarm farm,bool compare=false){  // ↳ Grundlage von SeasonChoices und Kernregel.
        var taken=Neighbours.Where(f=>f!=farm&&f.Plan!=null).Select(f=>f.Plan!.Crop).ToHashSet();  // ↳ Laufende Planungen der Nachbarbetriebe nicht verdoppeln.
        bool signals=F.Options.Market&&(compare||UsesSales(farm));  // ↳ Bei festen Preisen keine Marktnachfrage unterstellen.
        decimal outlook=!(compare||farm.Plan?.OwnPrice==true||farm.Plan==null&&(RivalRule||Policy("world").PricePlans))||farm.Answer is not {} prior ? .85m : prior.Lost||prior.Proceeds<prior.Seeds ? .60m :  // ↳ Bisherigen Abschlag für die Wiederholung beibehalten.
            Math.Max(.60m,.85m-prior.Rejected*.08m);  // ↳ Abgelehnte Versuche bleiben ein eigenes Risiko.
        int units=HarvestUnits(farm);  // ↳ Für alle Alternativen gilt dieselbe heutige Partiemenge.
        RegionalChoice Rate(string k){  // ↳ Bezahlte Abnahmen getrennt von der heutigen Prognose betrachten.
            var good=Content.Goods[k];var quote=F.Market[k];decimal rotation=k==(farm.Answer?.Crop??farm.Last)?outlook:1;  // ↳ Nur dieselbe Kultur erhält den bisherigen Wiederholungsabschlag.
            if(!signals)return new(k,good.Days+2,(quote.History.Count>0?quote.History[^1]:good.Base)*rotation);  // ↳ Ohne Freigabe wie bisher nach dem Vortag sortieren.
            decimal current=Math.Min(units*500m,Game.Value(k,1,units))/units,paid=0;int sold=0;  // ↳ Die tatsächliche Nachfrage und die Menge stecken im regionalen Gebot je Stück.
            if(farm.Book!=null)foreach(var sale in farm.Book.Sales)if(sale.Crop==k&&sale.Market){paid+=sale.Paid;sold+=sale.Units;}  // ↳ Nur eigene Verkäufe derselben Kultur zu beweglichen Preisen verwenden.
            decimal estimate=sold==0?current:(current*2+paid/sold)/3;  // ↳ Der aktuelle Markt wiegt doppelt so stark wie der eigene gewichtete Stückerlös.
            decimal seeds=Euro.Round(good.Seed*units/Math.Max(1,good.Yield))/units;  // ↳ Gleicher anteiliger Saatansatz wie bei der Preisprobe.
            return new(k,good.Days+2,estimate-seeds-Math.Abs(estimate-seeds)*(1-rotation),current,paid,sold,Decimals.From(quote.Interest));  // ↳ Ein Abschlag darf eine negative Marge nicht aufwerten.
        }  // ↳ Ende des Vergleichs einer Kultur.
        return Estates[farm.Id].Crops.Where(k=>Content.Crop(k)&&F.Market.ContainsKey(k)&&!taken.Contains(k)&&Content.Goods[k].Season.Contains(F.Season))  // ↳ Keine Änderung am regionalen Sortiment.
            .Select(Rate).ToArray();  // ↳ Sofort bewertet, damit spätere Änderungen am Markt die Liste nicht verschieben.
    }  // ↳ Ende der Kulturwahl.
    // Drei bis fünf Stück je gepachtetem Feld. Das erste Feld rechnet wie bisher, weitere Felder mit eigenem Zug (BP-086.03).
    int HarvestUnits(NeighbourFarm farm)=>Enumerable.Range(0,farm.Firm?.Fields??1).Sum(f=>3+(int)(Mix(S.Seed,F.Day*17+farm.Id*5+911+f*101)%3));  // ↳ Ohne Betriebsbuch ein Feld und dieselbe Zahl wie in BP-086.01.
    internal Result PlanNeighbour(NeighbourFarm farm,string crop){  // ↳ Definiert PlanNeighbour mit Rückgabetyp Result
        if(farm.Answer is {Left:>0})return No("Erst die gelagerte Partie anbieten.");  // ↳ Auch ein direkter Aufruf darf den Restbestand nicht verdrängen.
        bool again=farm.Plan is {} old&&old.Sown==F.Day;  // ↳ Initialisiert again mit farm.Plan is {} old&&old.Sown==F.Day
        if(farm.Plan!=null&&(!again||farm.Plan.Final))return No("Dieser Betrieb hat bereits entschieden.");  // ↳ Meldet die Ablehnung „Dieser Betrieb hat bereits entschieden.“, falls farm.Plan!=null&&(!again||farm.Plan…
        if(farm.Rest==F.Day)return No("Dieser Betrieb ruht heute.");  // ↳ Meldet die Ablehnung „Dieser Betrieb ruht heute.“, falls farm.Rest==F.Day
        if(farm.Firm is {Closed:>0} shut)return No($"{EstateName(farm.Id)} hat aufgegeben. Die Nachfolge übernimmt an Tag {shut.Closed+RivalFirm.Handover}.");  // ↳ Ein aufgegebener Hof sät nicht (BP-086.03).
        decimal refund=again?SeedCost(farm.Plan!.Crop,farm.Plan.Units):0;  // ↳ Eine Tageskorrektur gibt das Saatgut der ersetzten Wahl an die Kasse des Betriebs zurück (BP-086.02).
        if(crop==NeighbourSeason.Fallow){  // ↳ Führt den Zweig aus, wenn crop==NeighbourSeason.Fallow
            if(farm.Rested)return No("Nach einem Ruhetag wird bis zur nächsten Lieferung angebaut.");  // ↳ Ruft No auf, falls farm.Rested
            Revision++;  // ↳ Erhöht Revision um eins
            farm.Spent=Math.Max(0,farm.Spent-refund);  // ↳ Ohne Aussaat kein Saatgut, ältere Pläne ohne gebuchtes Saatgut machen die Kasse nicht größer.
            farm.Plan=null;farm.Rest=F.Day;  // ↳ Setzt farm.Plan auf null
            return Yes($"{EstateName(farm.Id)} lässt die Fläche heute ruhen.");  // ↳ Ruft Yes auf
        }  // ↳ Ende von Bedingung crop==NeighbourSeason.Fallow
        Revision++;  // ↳ Erhöht Revision um eins
        var pick=SeasonRates(farm).FirstOrDefault(x=>x.Key==crop);  // ↳ Jede heutige Saisonkultur des Betriebs, auch wenn die Reaktion der Kernregel sie vor die drei besten Werte gestellt hat (BP-086.03).
        if(pick==null)return No("Diese Kultur passt nicht mehr zur Saison.");  // ↳ Nur Kandidaten des aktuellen Betriebs übernehmen.
        int units=HarvestUnits(farm);decimal seeds=SeedCost(crop,units);  // ↳ Partiemenge und Saatgut der neuen Wahl.
        if(RivalCash(farm)+refund<seeds)return No($"{EstateName(farm.Id)} · kein Geld für das Saatgut.");  // ↳ Der Betrieb sät nur, was seine eigene Kasse bezahlen kann (BP-086.02). Ohne Fall nach dem Namen, so passt der Grund zu Hof, Gärtnerei und Bachwiesenhof (bis zum 23.12. „Gärtnerei Sonnenhang fehlt das Geld …“).
        bool prices=farm.Plan?.OwnPrice??(RivalRule||Policy("world").PricePlans);  // ↳ Die vereinbarte Betriebsweise bei einer Tageskorrektur erhalten. Am Markt der Börse bietet jeder Betrieb mit eigener Preisgrenze an (BP-086.02).
        farm.Spent=Math.Max(0,farm.Spent-refund)+seeds;  // ↳ Bucht das Saatgut einmal je gültiger Aussaat aus der Kasse des Betriebs, nie aus der Hofkasse.
        farm.Plan=new(crop,F.Day,F.Day+pick.Days,units,again){Opening=prices?Math.Min(500m,Game.Price(crop)):0,SalesSignals=UsesSales(farm)};  // ↳ Das gewählte Verfahren über den Modellabgleich und das Laden erhalten.
        return Yes($"{EstateName(farm.Id)} baut {Content.Goods[crop].Name} an. {(farm.Plan.OwnPrice?"Angebot":"Lieferung")} an Tag {farm.Plan.Due}.");  // ↳ Preisgebundene Ernte und sichere Lieferung unterscheiden.
    }  // ↳ Ende von PlanNeighbour
    // Arrivals only add regional supply after the day's opening prices and requests are fixed.
    FarmOffer NeighbourPrice(NeighbourFarm farm,string crop,int units,FarmOffer? rest){  // ↳ Je Betrieb höchstens eine öffentliche Preisentscheidung am Morgen.
        if(rest==null&&farm.Plan is not {OwnPrice:true})throw new InvalidOperationException("Preisplan fehlt.");  // ↳ Keine freie Preisannahme für eine Altlieferung.
        int harvest=rest?.Harvest??F.Day;  // ↳ Die erste Ernte folgt wie bisher der aktiven Weltplanung.
        if(rest!=null&&F.Day-harvest>=ShelfLife(crop))return rest with{Day=F.Day,Offered=0};  // ↳ Verdorbene Ware bei Wiederaufnahme nicht verkaufen.
        decimal total=Math.Min(units*500m,Game.Value(crop,1,units));  // ↳ Das echte regionale Mengenangebot in Standardgüte.
        decimal average=decimal.Floor(total*100/units)/100;  // ↳ Untergrenze in Cent, die die ganze Partie mindestens erzielen muss.
        decimal close=farm.Plan?.Opening??rest!.Before;  // ↳ Nur die zum Anbau bekannte öffentliche Notierung verwenden.
        decimal factor=RivalFactor(farm,crop);  // ↳ Derselbe Faktor wie am Hoftor: Mengenbetrieb, Premiumanspruch oder knapp unter dem Vergleichskurs, im Preiskampf gegen deine Ware 12 % darunter (BP-086.03).
        decimal prior=rest?.Ask??Math.Clamp(Euro.Round(close*factor),.01m,500m);  // ↳ Ziel aus eigenem Verlauf, beim ersten Versuch aus dem Anbaukurs.
        decimal target=Math.Min(500m,average*factor);  // ↳ Ein sinkender Marktwert bremst den Preiswunsch.
        if(rest!=null)target=Math.Min(target,average*.90m);  // ↳ Eine abgelehnte Partie hat Vorrang vor einem neuen Premiumpreis.
        decimal change=Euro.Round((target-prior)/2);  // ↳ Nur die Hälfte der Abweichung übernehmen.
        decimal ask=Math.Abs(change)<.02m?prior:Math.Clamp(prior+change,.01m,500m);  // ↳ Veränderungen von weniger als zwei Cent auslassen.
        if(!F.Options.Market||F.Day-harvest>=Math.Min(2,ShelfLife(crop)-1)||farm.Firm is {Loan:>0})ask=Math.Min(ask,average);  // ↳ Letzter Termin, fester Kurs oder offener Kredit: Abverkauf zum Marktwert (BP-086.03).
        return new(crop,harvest,F.Day,units,prior,ask,total,(rest?.Attempts??0)+1);  // ↳ Die eigentliche Zahlung bleibt an die Lieferung gebunden.
    }  // ↳ Das veröffentlichte Gebot entscheidet über die tatsächliche Lieferung.
    void NeighbourDawn(){  // ↳ Definiert die Aktion NeighbourDawn
        if(S.Intelligence?.Farms is not {} farms||!NeighboursAct)return;  // ↳ Liefern nur mit Bloom World im Modus Täglich automatisch oder mit den Nachbarhöfen am Markt der Börse (BP-086.02).
        foreach(var farm in farms){  // ↳ Verarbeitet jedes farm aus farms
            var rest=farm.Answer is {Left:>0} previous?previous:null;  // ↳ Bei Ablehnung nur die bestehende Partie erneut anbieten.
            if(rest?.Day==F.Day)continue;  // ↳ Keine doppelte Preisprüfung nach dem Laden.
            if(farm.Plan==null&&rest==null)continue;  // ↳ Weder Anbau noch Lagerrest.
            var plan=farm.Plan is {} field?(field.Crop,field.Units,field.Due,field.OwnPrice):(Crop:rest!.Crop,Units:rest.Units,Due:rest.Harvest,OwnPrice:true);  // ↳ Den selben Abnahmeweg für die gelagerte Menge nutzen.
            string good=Content.Goods[plan.Crop].Name;  // ↳ Die Meldung nennt stets die tatsächlich angebotene Ware.
            int lot=farm.Deliveries;string Batch(int units)=>$"{units} × {good}";  // ↳ Partie k des Betriebs nimmt Satz k seiner Folge (BP-086.05), Menge und Ware wie „4 × Möhre“.
            string door=rest==null&&farm.Firm is {Closed:0}&&RivalsOn?"am Hoftor und am Regionalmarkt":"am Regionalmarkt";  // ↳ Mit Betriebsbuch an der Börse geht ein Teil der Ernte ans Hoftor (BP-086.03).
            if(plan.Due==F.Day+1)MarketNotice(plan.OwnPrice?NeighbourNote(farm,lot,"angebot",("partie",Batch(plan.Units)),("ort",door)):  // ↳ Keine Lieferung versprechen, bevor der Preis feststeht, Wortlaut wechselt je Partie (BP-086.05).
                NeighbourNote(farm,lot,"zusage",("partie",Batch(plan.Units))),plan.Crop);  // ↳ Feste Lieferung ohne Preisgrenze, neu nur zu eigener Ware (BP-137.01).
            if(plan.Due>F.Day)continue;  // ↳ Noch kein Marktangebot.
            int lost=rest==null?RivalShortfall(farm,plan.Crop,plan.Units):0;  // ↳ Ernteausfall nach der heutigen Knappheit, nur bei der Ernte aus dem Feld (BP-086.03).
            plan.Units-=lost;string missing=lost switch{0=>"",1=>" Wegen der Witterung fehlt ein Stück der Ernte.",_=>$" Wegen der Witterung fehlen {lost} Stück der Ernte."};  // ↳ Nur die tatsächlich geerntete Menge kommt an den Markt.
            int gate=rest==null?RivalGate(farm,plan.Crop,plan.Units):0;plan.Units-=gate;  // ↳ Bis zur Hälfte der frischen Ernte geht vorher am Hoftor an Haushalte (BP-086.03).
            missing+=gate switch{0=>"",1=>" "+NeighbourNote(farm,lot,"hoftor1"),_=>" "+NeighbourNote(farm,lot,"hoftor",("stück",$"{gate} Stück"))};  // ↳ Die Meldung nennt auch den Hofverkauf, mit wechselndem Satz (BP-086.05).
            decimal before=Game.Price(plan.Crop);  // ↳ Unveränderter öffentlicher Kurs vor der Lieferung.
            var offer=plan.OwnPrice?NeighbourPrice(farm,plan.Crop,plan.Units,rest):null;  // ↳ Den bisherigen Zuschlag erst nach geprüfter Zahlung ersetzen.
            if(offer is {Sold:false} rejected){  // ↳ Ein zurückgewiesenes Angebot ist noch keine Abnahme.
                farm.Answer=offer;  // ↳ Nur die offene oder verdorbene Partie für den nächsten Morgen behalten.
                farm.Plan=null;  // ↳ Bis zur Klärung sperrt der Restbestand den nächsten Anbau.
                MarketNotice(rejected.Lost?$"{EstateName(farm.Id)} · {plan.Units} × {good} nach der Pause verdorben.":  // ↳ Überlagerte Ernte ohne Lieferung abschließen.
                    NeighbourNote(farm,lot,rest==null?"lager":"lagertag",("partie",Batch(plan.Units)),("gebot",Euro.Show(rejected.Ask)))+missing,plan.Crop);  // ↳ Sichtbare Begründung für fehlenden Zufluss, an einem weiteren Morgen mit eigenem Satz (BP-086.05), neu nur zu eigener Ware (BP-137.01), mit Ernteausfall.
                continue;  // ↳ Keine Preiswirkung auf den Regionalmarkt.
            }  // ↳ Ein angenommenes Gebot nutzt den normalen Buchungsweg.
            decimal value=offer?.Offered??Math.Min(plan.Units*500m,Game.Value(plan.Crop,1,plan.Units));  // ↳ Einmaliger tatsächlich abgenommener Gesamtbetrag.
            if(farm.Deliveries>=1_000_000||!Euro.Valid(farm.Earned+value))continue;  // ↳ Ohne buchbaren Betrag keine regionale Lieferung und kein Beleg.
            farm.Answer=offer;  // ↳ Ein erfolgreiches Angebot gehört genau zu dieser Zahlung.
            bool market=F.Options.Market;var regional=F.Market[plan.Crop];  // ↳ Den Kurs vor dem Angebot der eigenen Partie erfassen.
            var sale=new RegionalSale(farm.Id,plan.Crop,F.Day,plan.Units,value,market,F.Season,market?Decimals.From(regional.Interest):1m,market?regional.Supply:0,market?Scarcity(plan.Crop):0);  // ↳ Nur die gebuchte Abnahme erhält einen Beleg.
            (farm.Book??=new(){Earlier=farm.Deliveries,Units=farm.Units,Paid=farm.Earned}).Add(sale);  // ↳ Ältere Gesamtwerte unangetastet als Vortrag übernehmen.
            if(F.Options.Market&&F.Market.TryGetValue(plan.Crop,out var quote))quote.Supply=Math.Min(1_000_000,quote.Supply+plan.Units);  // ↳ Setzt quote.Supply auf den kleineren Wert aus (1_000_000,quote.Supply+plan.Units), falls F.Options.Market&&F.Market.TryGetValue…
            farm.Plan=null;farm.Deliveries++;farm.Units+=plan.Units;farm.Last=plan.Crop;farm.LastDay=F.Day;  // ↳ Setzt farm.Plan auf null
            farm.Earned+=value;  // ↳ Der geprüfte Eingang erhöht ausschließlich das Nachbarkonto.
            decimal after=Game.Price(plan.Crop);  // ↳ Die tatsächliche Änderung auf den Cent prüfen, auch an der Preisuntergrenze.
            string grade=Content.Quality[1];  // ↳ Nur die Wirkung dieser Lieferung nennen, nicht die Änderung zum Vortag, für die Güte des Regionalmarkts.
            MarketNotice((before==after?NeighbourNote(farm,lot,"gleich",("partie",Batch(plan.Units)),("güte",grade),("preis",Euro.Show(after))):  // ↳ Bei festen Preisen keinen Preisrückgang melden, jeder Satz sagt unverändert.
                NeighbourNote(farm,lot,"lieferung",("partie",Batch(plan.Units)),("güte",grade),("vorher",Euro.Show(before)),("nachher",Euro.Show(after))))+missing,plan.Crop);  // ↳ Beide Stückpreise mit wechselndem Satz (BP-086.05). Neu nur zu eigener Ware (BP-137.01), mit Ernteausfall (BP-086.03).
        }  // ↳ Ende von Schleife über farms
    }  // ↳ Ende von NeighbourDawn
}  // ↳ Ende von Valley

public sealed class NeighbourSeason:IBloomAdapter  // ↳ Definiert die Klasse NeighbourSeason mit IBloomAdapter
{  // ↳ Beginn von NeighbourSeason
    public const string Key="world.season",Fallow="fallow";  // ↳ Legt Key, Fallow vom Typ string an
    public ActionSpec Spec {get;}=new(Key,"world",Pulse.NewDay,Authority.Dispatch,  // ↳ Definiert die Eigenschaft Spec vom Typ ActionSpec
        "Modus Autonom, ein Nachbarbetrieb ohne Kultur","Keine Hofkosten","Nachbarbetriebe wählen ihre nächste Kultur selbst",  // ↳ Übergibt "Modus Autonom, ein Nachbarbetrieb ohne…
        "Ihre Lieferung senkt den Regionalpreis dieser Ware für kurze Zeit","Eigene Saisonkulturen, feste Reifezeit, höchstens fünf Stück je Feld und Lieferung",  // ↳ Mit Börse pachten die Höfe bis zu drei Felder (BP-086.03).
        ["market","climate","enterprise"],Priority:6){Daily=true,  // ↳ Übergibt ["market","climate","enterprise"]
        Brief="Du führst einen Nachbarhof und wählst seine nächste Kultur. Ziel: guter Erlös in kurzer Zeit. Vergleiche Preis und Reifezeit. Dieselbe Kultur zweimal nacheinander ist erlaubt, Abwechslung schont den Boden. Ruhen bringt keinen Erlös."};  // ↳ Setzt Brief auf "Du führst einen Nachbarhof und wählst…
    public Snapshot Read(Valley v,Intention i){  // ↳ Definiert Read mit Rückgabetyp Snapshot
        if(i.Actor!=0)return Snapshot.Refuse("Kein Zugriff.","Hofleitung erforderlich.");  // ↳ Liefert Snapshot.Refuse("Kein Zugriff."…, falls i.Actor!=0
        var farms=v.S.Intelligence?.Farms;  // ↳ Initialisiert farms mit v.S.Intelligence?.Farms
        // Before the first decision the three farms exist only as a rule, not yet in the save.
        var farm=farms==null?new NeighbourFarm():v.Planner;  // ↳ Initialisiert farm mit je nach farms==null entweder new NeighbourFarm… oder v.Planner
        if(farm==null)return Snapshot.Refuse("Alle Nachbarbetriebe sind belegt oder ruhen heute.","Im Talgeschehen siehst du Feldpläne und gelagerte Partien.");  // ↳ Lagerreste können die neue Aussaat aufschieben.
        string name=Valley.EstateName(farm.Id);  // ↳ Initialisiert name mit Valley.EstateName(farm.Id)
        var list=v.SeasonChoices(farm);  // ↳ Initialisiert list mit v.SeasonChoices(farm)
        if(list.Count==0)return Snapshot.Refuse($"{name} hat in dieser Jahreszeit keine Kultur.","Mit der nächsten Jahreszeit wählt der Betrieb wieder.");  // ↳ Liefert Snapshot.Refuse($"{name} hat in dieser…, falls list.Count==0
        var options=list.Select(c=>new OptionNote(c.Key,c.Today>0?$"{Valley.Content.Goods[c.Key].Name} · {c.Days} Tage · nach Saat und Risiko {Euro.Show(c.Score)} je Stück und Tag":  // ↳ Nur den Vergleichswert, keine einzelnen Abnahmen weitergeben.
            $"{Valley.Content.Goods[c.Key].Name} · {(farm.Plan?.OwnPrice??v.Policy("world").PricePlans?"Angebot":"Lieferung")} in {c.Days} Tagen · Vortag {Euro.Show(Close(v,c.Key))}")).ToList();  // ↳ Den Entscheidungszeitpunkt nicht mit einer garantierten Lieferung verwechseln.
        // One day of rest at most: after it the farm has to grow until its next delivery.
        if(!farm.Rested)options.Add(new(Fallow,"Keine Kultur · Fläche ruht einen Tag, kein Erlös"));  // ↳ Ergänzt new(Fallow,"Keine Kultur ·… in options, falls !farm.Rested
        string native=farm.Plan!=null&&options.Any(o=>o.Id==farm.Plan.Crop)?farm.Plan.Crop:options[0].Id;  // ↳ Initialisiert native mit je nach farm.Plan!=null&&options… entweder farm.Plan.Crop oder options[0].Id
        string facts=$"{name} · {v.SeasonName} · Tag {v.F.Day} · {v.PublicWeather} · zuletzt {(farm.Last==""?"keine Lieferung":Valley.Content.Goods[farm.Last].Name)}";  // ↳ Initialisiert facts mit $"{name} · {v.SeasonName} · Tag {v.F.Day}…
        string seal=facts+"/"+farm.Id+"/"+farm.Plan+"/"+string.Join("|",options.Select(o=>o.Label));  // ↳ Initialisiert seal mit facts+"/"+farm.Id+"/"+farm.Plan+"/"+string…
        return new(facts,"",seal,options,native,"Nur eine abgenommene Lieferung erhöht das regionale Angebot.","Der Talbote meldet die geplante Abgabe am Vortag."){  // ↳ Keine Lieferung allein durch die Entscheidung.
            GardenFacts=facts,Settled=farm.Plan!=null};  // ↳ Setzt GardenFacts auf facts
        static decimal Close(Valley v,string key)=>v.F.Market[key].History.Count>0?v.F.Market[key].History[^1]:Valley.Content.Goods[key].Base;  // ↳ Definiert die lokale Funktion Close
    }  // ↳ Ende von Read
    public Result Check(Valley v,Intention i,OptionNote o)=>i.Actor!=0?No("Hofleitung erforderlich."):  // ↳ Check liefert je nach i.Actor!=0 entweder No("Hofleitung… oder v.Policy("world")…
        v.Policy("world").Mode!=Assistance.Autonomous?No("Nachbarbetriebe wirtschaften nur im Modus Autonom."):  // ↳ Verknüpft die Teilausdrücke mit !=
        o.Id==Fallow||Valley.Content.Crop(o.Id)?Yes("Anbau geprüft."):No("Unbekannte Kultur.");  // ↳ Verknüpft die Teilausdrücke mit ||
    public Result Execute(Valley v,Intention i,OptionNote o){  // ↳ Definiert Execute mit Rückgabetyp Result
        var book=v.S.Intelligence??=new();  // ↳ Initialisiert book mit v.S.Intelligence??=new()
        book.Farms??=Enumerable.Range(0,NeighbourFarm.Count).Select(n=>new NeighbourFarm{Id=n}).ToList();  // ↳ Setzt book.Farms nur dann auf Enumerable.Range(0…, wenn der Wert fehlt
        return v.Planner is {} farm?v.PlanNeighbour(farm,o.Id):No("Alle Nachbarbetriebe haben eine Kultur im Feld.");  // ↳ Liefert je nach v.Planner is {} farm entweder v.PlanNeighbour… oder No("Alle…
    }  // ↳ Ende von Execute
}  // ↳ Ende von NeighbourSeason
