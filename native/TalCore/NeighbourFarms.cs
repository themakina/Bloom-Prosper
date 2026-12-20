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
    [JsonIgnore] public bool OwnPrice=>Opening>0;  // ↳ Ohne Startkurs gilt die frühere feste Lieferung.
    internal bool Valid(int day)=>Crop!=null&&Valley.Content.Crop(Crop)&&Sown>=1&&Sown<=day&&Due>Sown&&Due-Sown<=40&&  // ↳ Frühere Anbaugrenzen gelten weiter.
        Units is >=1 and <=NeighbourFarm.MaxUnits&&Euro.Valid(Opening)&&Opening<=500;  // ↳ Keine fremden Beträge oder unzulässigen Einheiten.
}  // ↳ Ende von FarmPlan
public sealed record FarmOffer(string Crop,int Harvest,int Day,int Units,decimal Before,decimal Ask,decimal Offered,int Attempts){  // ↳ Pro Betrieb nur die letzte Partie und genau eine morgendliche Entscheidung.
    [JsonIgnore] public long Deadline=>(long)Harvest+Math.Min(2,Valley.ShelfLife(Crop)-1);  // ↳ Vor Verderb höchstens zwei weitere Morgen warten.
    [JsonIgnore] public bool Lost=>Day-Harvest>=Valley.ShelfLife(Crop);  // ↳ Kalendergrenzen ohne Überlauf prüfen.
    [JsonIgnore] public bool Clearance=>Day>=Deadline&&!Lost;  // ↳ Die letzte mögliche Runde erlaubt einen Abverkauf.
    [JsonIgnore] public bool Sold=>!Lost&&Offered>=Units*Ask;  // ↳ Nur die ganze Partie gemeinsam liefern.
    [JsonIgnore] public int Left=>Sold||Lost?0:Units;  // ↳ Kein erfundener Bestand nach Lieferung oder Verderb.
    [JsonIgnore] public int Rejected=>Attempts-(Sold?1:0);  // ↳ Vergebliche Anfragen getrennt vom tatsächlichen Absatz.
    [JsonIgnore] public decimal Proceeds=>Sold?Offered:0;  // ↳ Der Regionalmarkt zahlt seine gebundene Staffelung.
    [JsonIgnore] public decimal Seeds=>Euro.Round(Valley.Content.Goods[Crop].Seed*Units/Math.Max(1,Valley.Content.Goods[Crop].Yield));  // ↳ Vergleichbare Saatkosten zum Katalogpreis anteilig nach Erntemenge.
    internal bool Valid(int today,NeighbourFarm farm)=>Crop!=null&&Valley.Content.Crop(Crop)&&Harvest>=2&&Harvest<=Day&&Day<=today&&  // ↳ Keine künftigen Verkäufe.
        Units is >=1 and <=NeighbourFarm.MaxUnits&&Attempts is >=1 and <=3&&Attempts<=Day-Harvest+1&&  // ↳ Maximal ein Versuch täglich, kein erneutes Anbieten nach Ablauf.
        Euro.Valid(Before)&&Before is >0 and <=500&&Euro.Valid(Ask)&&Ask is >0 and <=500&&Euro.Valid(Offered)&&Offered<=Units*500&&  // ↳ Sichere Preisgrenzen und Centbeträge.
        (Lost?Offered==0:Offered>0)&&(!Clearance||Sold)&&  // ↳ Am letzten Tag wird ein vorhandenes Gebot angenommen.
        (Left==0||farm.Plan==null&&farm.LastDay<Harvest)&&  // ↳ Ein gelagerter Posten belegt die Anbauentscheidung bis zur Abgabe.
        (!Sold||farm.LastDay==Day&&farm.Last==Crop&&farm.Earned>=Offered&&farm.Units>=Units);  // ↳ Der jüngste bezahlte Verkauf muss im Betriebsstand vorhanden sein.
}  // ↳ Keine zusätzlichen Konten oder Preisänderungen im Spielerhof.
public sealed class NeighbourFarm  // ↳ Definiert die Klasse NeighbourFarm
{  // ↳ Beginn von NeighbourFarm
    public const int Count=3,MaxUnits=5;  // ↳ Legt Count, MaxUnits vom Typ int an
    public int Id,Deliveries,LastDay;  // ↳ Legt Id, Deliveries, LastDay vom Typ int an
    // Day of the last rest. Between two deliveries a farm rests one day at most, whoever decides.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Rest;  // ↳ Legt Rest vom Typ int an
    public long Units;  // ↳ Legt Units vom Typ long an
    public decimal Earned;  // ↳ Legt Earned vom Typ decimal an
    public string Last="";  // ↳ Initialisiert Last mit ""
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public FarmPlan? Plan;  // ↳ Legt Plan vom Typ FarmPlan? an
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public FarmOffer? Answer;  // ↳ Keine neuen Pflichtfelder für bisherige Höfe.
    [JsonIgnore] public string Strategy=>Id switch{0=>"Menge",1=>"Premium",_=>"Wettbewerb"};  // ↳ Feste Ausrichtung je realem Nachbarbetrieb.
    internal static bool Valid(List<NeighbourFarm> farms,int day)=>farms is {Count:Count}&&  // ↳ Valid liefert farms is {Count:Count}&& farms.Select((f,i…
        farms.Select((f,i)=>f!=null&&f.Id==i&&f.Check(day)).All(ok=>ok);  // ↳ Ruft All mit ok=>ok auf
    // A delivery is booked at dawn before any decision, so a rest on that day came after it.
    [JsonIgnore] public bool Rested=>Rest>0&&Rest>=LastDay;  // ↳ Rested liefert Rest>0&&Rest>=LastDay
    bool Check(int day)=>(Answer==null||Answer.Valid(day,this))&&(Plan==null||Plan.Valid(day)&&Plan.Sown>Rest)&&Rest>=0&&Rest<=day&&Deliveries is >=0 and <=1_000_000&&Units>=Deliveries&&Units<=(long)Deliveries*MaxUnits&&  // ↳ Dieselbe Ladeprüfung für Plan und letzte Preisantwort.
        Euro.Valid(Earned)&&Earned>=0&&Earned<=Units*500&&Last!=null&&(Deliveries==0?Last==""&&LastDay==0:Valley.Content.Crop(Last)&&LastDay>=2&&LastDay<=day);  // ↳ Ruft Euro.Valid mit Earned auf
}  // ↳ Ende von NeighbourFarm

public sealed partial class Valley  // ↳ Definiert die Klasse Valley
{  // ↳ Beginn von Valley
    static readonly (string Name,string[] Crops)[] Estates=[  // ↳ Initialisiert Estates mit [ ("Hof Lindenau",["carrot","beet"…
        ("Hof Lindenau",["carrot","beet","radish","kohlrabi","kale","pumpkin","potato","onion","celery","broccoli"]),  // ↳ Ergänzt das Feld Estates
        ("Gärtnerei Sonnenhang",["tomato","zucchini","bean","pea","basil","chive","sunflower","lavender","cucumber","watermelon","parsley","mint"]),  // ↳ Ergänzt das Feld Estates
        ("Bachwiesenhof",["lettuce","spinach","chard","berry","lambslettuce","fennel","garlic","broadbean"])];  // ↳ Ergänzt das Feld Estates
    public static string EstateName(int id)=>Estates[id].Name;  // ↳ EstateName liefert Estates[id].Name
    public IReadOnlyList<NeighbourFarm> Neighbours=>S.Intelligence?.Farms??(IReadOnlyList<NeighbourFarm>)Array.Empty<NeighbourFarm>();  // ↳ Neighbours liefert S.Intelligence?… oder ersatzweise (IReadOnlyList<Neigh…
    internal HashSet<string> NeighbourArrivals(int day)=>Neighbours.Where(f=>f.LastDay==day).Select(f=>f.Last).ToHashSet();  // ↳ NeighbourArrivals liefert Neighbours.Where(f=>f.LastDay==day).Select…
    // The farm that decides today: an idle one, or the one whose decision of this morning may still be revised.
    internal NeighbourFarm? Planner=>S.Intelligence?.Farms is {} farms?  // ↳ Planner liefert je nach S.Intelligence?.Farms is… entweder farms.FirstOrDefa… oder null
        farms.FirstOrDefault(f=>f.Plan is {Final:false} p&&p.Sown==F.Day)??farms.FirstOrDefault(f=>f.Plan==null&&f.Answer is not {Left:>0}&&f.Rest!=F.Day):null;  // ↳ Keine neue Aussaat, bevor der Lagerrest geklärt ist.
    internal IReadOnlyList<(string Key,decimal Price,int Days)> SeasonChoices(NeighbourFarm farm){  // ↳ Definiert SeasonChoices mit Rückgabetyp IReadOnlyList<(string Key,decimal Price…
        var taken=Neighbours.Where(f=>f!=farm&&f.Plan!=null).Select(f=>f.Plan!.Crop).ToHashSet();  // ↳ Initialisiert taken mit Neighbours.Where(f=>f!=farm&&f.Plan!=null)…
        decimal outlook=!Policy("world").PricePlans||farm.Answer is not {} prior ? .85m : prior.Lost||prior.Proceeds<prior.Seeds ? .60m :  // ↳ Verlust verringert im Preismodus den Anreiz zum erneuten Anbau.
            Math.Max(.60m,.85m-prior.Rejected*.08m);  // ↳ Eigene erfolglose Versuche schwächen dieselbe Kultur zusätzlich.
        return Estates[farm.Id].Crops.Where(k=>Content.Crop(k)&&F.Market.ContainsKey(k)&&!taken.Contains(k)&&  // ↳ Liefert ein Array aus Estates[farm.Id].Crops.Where(k=>Content…
                Content.Goods[k].Season.Contains(F.Season))  // ↳ Sucht F.Season in Content.Goods[k].Season
            .Select(k=>(Key:k,Price:(F.Market[k].History.Count>0?F.Market[k].History[^1]:Content.Goods[k].Base)*(k==(farm.Answer?.Crop??farm.Last)?outlook:1),  // ↳ Nur das eigene Ergebnis auf den öffentlichen Kurs anwenden.
                Days:Content.Goods[k].Days+2))  // ↳ Übergibt Content.Goods[k].Days+2
            .OrderByDescending(x=>x.Price/x.Days).ThenBy(x=>x.Key,StringComparer.Ordinal).Take(3).ToArray();  // ↳ Ergänzt die Argumente von Estates[farm.Id].Crops.Where…
    }  // ↳ Ende von SeasonChoices
    int HarvestUnits(NeighbourFarm farm)=>3+(int)(Mix(S.Seed,F.Day*17+farm.Id*5+911)%3);  // ↳ HarvestUnits liefert 3+(int)(Mix(S.Seed,F.Day*17+farm.Id*5+911…
    internal Result PlanNeighbour(NeighbourFarm farm,string crop){  // ↳ Definiert PlanNeighbour mit Rückgabetyp Result
        if(farm.Answer is {Left:>0})return No("Erst die gelagerte Partie anbieten.");  // ↳ Auch ein direkter Aufruf darf den Restbestand nicht verdrängen.
        bool again=farm.Plan is {} old&&old.Sown==F.Day;  // ↳ Initialisiert again mit farm.Plan is {} old&&old.Sown==F.Day
        if(farm.Plan!=null&&(!again||farm.Plan.Final))return No("Dieser Betrieb hat bereits entschieden.");  // ↳ Meldet die Ablehnung „Dieser Betrieb hat bereits entschieden.“, falls farm.Plan!=null&&(!again||farm.Plan…
        if(farm.Rest==F.Day)return No("Dieser Betrieb ruht heute.");  // ↳ Meldet die Ablehnung „Dieser Betrieb ruht heute.“, falls farm.Rest==F.Day
        if(crop==NeighbourSeason.Fallow){  // ↳ Führt den Zweig aus, wenn crop==NeighbourSeason.Fallow
            if(farm.Rested)return No("Nach einem Ruhetag wird bis zur nächsten Lieferung angebaut.");  // ↳ Ruft No auf, falls farm.Rested
            Revision++;  // ↳ Erhöht Revision um eins
            farm.Plan=null;farm.Rest=F.Day;  // ↳ Setzt farm.Plan auf null
            return Yes($"{EstateName(farm.Id)} lässt die Fläche heute ruhen.");  // ↳ Ruft Yes auf
        }  // ↳ Ende von Bedingung crop==NeighbourSeason.Fallow
        Revision++;  // ↳ Erhöht Revision um eins
        var pick=SeasonChoices(farm).FirstOrDefault(x=>x.Key==crop);  // ↳ Initialisiert pick mit den ersten Treffer oder den Standardwert aus SeasonChoices(farm)
        if(pick.Key==null)return No("Diese Kultur passt nicht mehr zur Saison.");  // ↳ Meldet die Ablehnung „Diese Kultur passt nicht mehr zur Saison.“, falls pick.Key==null
        bool prices=farm.Plan?.OwnPrice??Policy("world").PricePlans;  // ↳ Die vereinbarte Betriebsweise bei einer Tageskorrektur erhalten.
        farm.Plan=new(crop,F.Day,F.Day+pick.Days,HarvestUnits(farm),again){Opening=prices?Math.Min(500m,Game.Price(crop)):0};  // ↳ Keine nachträgliche Änderung bereits zugesagter Lieferungen.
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
        decimal factor=farm.Id switch{0=>.92m,1=>1.06m,_=>.98m};  // ↳ Mengenbetrieb, Premiumanspruch oder knapp unter dem Vergleichskurs.
        decimal prior=rest?.Ask??Math.Clamp(Euro.Round(close*factor),.01m,500m);  // ↳ Ziel aus eigenem Verlauf, beim ersten Versuch aus dem Anbaukurs.
        decimal target=Math.Min(500m,average*factor);  // ↳ Ein sinkender Marktwert bremst den Preiswunsch.
        if(rest!=null)target=Math.Min(target,average*.90m);  // ↳ Eine abgelehnte Partie hat Vorrang vor einem neuen Premiumpreis.
        decimal change=Euro.Round((target-prior)/2);  // ↳ Nur die Hälfte der Abweichung übernehmen.
        decimal ask=Math.Abs(change)<.02m?prior:Math.Clamp(prior+change,.01m,500m);  // ↳ Veränderungen von weniger als zwei Cent auslassen.
        if(!F.Options.Market||F.Day-harvest>=Math.Min(2,ShelfLife(crop)-1))ask=Math.Min(ask,average);  // ↳ Letzter Termin oder fester Kurs zum Abverkauf.
        return new(crop,harvest,F.Day,units,prior,ask,total,(rest?.Attempts??0)+1);  // ↳ Die eigentliche Zahlung bleibt an die Lieferung gebunden.
    }  // ↳ Das veröffentlichte Gebot entscheidet über die tatsächliche Lieferung.
    void NeighbourDawn(){  // ↳ Definiert die Aktion NeighbourDawn
        if(S.Intelligence?.Farms is not {} farms||Policy("world") is not {Mode:Assistance.Autonomous,CanOrder:true})return;  // ↳ Beendet den Aufruf, falls S.Intelligence?.Farms is not {}…
        foreach(var farm in farms){  // ↳ Verarbeitet jedes farm aus farms
            var rest=farm.Answer is {Left:>0} previous?previous:null;  // ↳ Bei Ablehnung nur die bestehende Partie erneut anbieten.
            if(rest?.Day==F.Day)continue;  // ↳ Keine doppelte Preisprüfung nach dem Laden.
            if(farm.Plan==null&&rest==null)continue;  // ↳ Weder Anbau noch Lagerrest.
            var plan=farm.Plan is {} field?(field.Crop,field.Units,field.Due,field.OwnPrice):(Crop:rest!.Crop,Units:rest.Units,Due:rest.Harvest,OwnPrice:true);  // ↳ Den selben Abnahmeweg für die gelagerte Menge nutzen.
            string good=Content.Goods[plan.Crop].Name;  // ↳ Die Meldung nennt stets die tatsächlich angebotene Ware.
            if(plan.Due==F.Day+1)AddNotice(plan.OwnPrice?$"Morgen bietet {EstateName(farm.Id)} {plan.Units} × {good} am Regionalmarkt an.":  // ↳ Keine Lieferung versprechen, bevor der Preis feststeht.
                $"Morgen liefert {EstateName(farm.Id)} {plan.Units} × {good} an den Regionalmarkt.",BulletinKind.Market);  // ↳ Bereits vereinbarte Lieferungen bleiben unverändert.
            if(plan.Due>F.Day)continue;  // ↳ Noch kein Marktangebot.
            decimal before=Game.Price(plan.Crop);  // ↳ Unveränderter öffentlicher Kurs vor der Lieferung.
            farm.Answer=plan.OwnPrice?NeighbourPrice(farm,plan.Crop,plan.Units,rest):null;  // ↳ Nur die letzte Partie speichern.
            if(farm.Answer is {Sold:false} rejected){  // ↳ Kein zusätzliches Angebot und kein Erlös vor Abnahme.
                farm.Plan=null;  // ↳ Bis zur Klärung sperrt der Restbestand den nächsten Anbau.
                AddNotice(rejected.Lost?$"{EstateName(farm.Id)} · {plan.Units} × {good} nach der Pause verdorben.":  // ↳ Überlagerte Ernte ohne Lieferung abschließen.
                    $"{EstateName(farm.Id)} lagert {plan.Units} × {good}. Marktgebot unter {Euro.Show(rejected.Ask)} je Stück.",BulletinKind.Market);  // ↳ Sichtbare Begründung für fehlenden Zufluss.
                continue;  // ↳ Keine Preiswirkung auf den Regionalmarkt.
            }  // ↳ Ein angenommenes Gebot nutzt den normalen Buchungsweg.
            decimal value=farm.Answer?.Offered??Math.Min(plan.Units*500m,Game.Value(plan.Crop,1,plan.Units));  // ↳ Genau der überprüfte Gesamtbetrag.
            if(F.Options.Market&&F.Market.TryGetValue(plan.Crop,out var quote))quote.Supply=Math.Min(1_000_000,quote.Supply+plan.Units);  // ↳ Setzt quote.Supply auf den kleineren Wert aus (1_000_000,quote.Supply+plan.Units), falls F.Options.Market&&F.Market.TryGetValue…
            farm.Plan=null;farm.Deliveries++;farm.Units+=plan.Units;farm.Last=plan.Crop;farm.LastDay=F.Day;  // ↳ Setzt farm.Plan auf null
            if(Euro.Valid(farm.Earned+value))farm.Earned+=value;  // ↳ Ergänzt farm.Earned um value, falls Euro.Valid(farm.Earned+value)
            decimal after=Game.Price(plan.Crop);  // ↳ Die tatsächliche Änderung auf den Cent prüfen, auch an der Preisuntergrenze.
            string effect=before==after?$"unverändert {Euro.Show(after)}":$"von {Euro.Show(before)} auf {Euro.Show(after)}";  // ↳ Nur die Wirkung dieser Lieferung nennen, nicht die Änderung zum Vortag.
            AddNotice($"{EstateName(farm.Id)} liefert {plan.Units} × {good} an den Regionalmarkt. Stückpreis für Güte {Content.Quality[1]} {effect}.",BulletinKind.Market);  // ↳ Bei festen Preisen keinen Preisrückgang melden.
        }  // ↳ Ende von Schleife über farms
    }  // ↳ Ende von NeighbourDawn
}  // ↳ Ende von Valley

public sealed class NeighbourSeason:IBloomAdapter  // ↳ Definiert die Klasse NeighbourSeason mit IBloomAdapter
{  // ↳ Beginn von NeighbourSeason
    public const string Key="world.season",Fallow="fallow";  // ↳ Legt Key, Fallow vom Typ string an
    public ActionSpec Spec {get;}=new(Key,"world",Pulse.NewDay,Authority.Dispatch,  // ↳ Definiert die Eigenschaft Spec vom Typ ActionSpec
        "Modus Autonom, ein Nachbarbetrieb ohne Kultur","Keine Hofkosten","Nachbarbetriebe wählen ihre nächste Kultur selbst",  // ↳ Übergibt "Modus Autonom, ein Nachbarbetrieb ohne…
        "Ihre Lieferung senkt den Regionalpreis dieser Ware für kurze Zeit","Eigene Saisonkulturen, feste Reifezeit, höchstens fünf Stück je Lieferung",  // ↳ Übergibt "Ihre Lieferung senkt den Regionalpreis…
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
        var options=list.Select(c=>new OptionNote(c.Key,  // ↳ Initialisiert options mit eine Liste aus list.Select(c=>new OptionNote(c.Key,…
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
