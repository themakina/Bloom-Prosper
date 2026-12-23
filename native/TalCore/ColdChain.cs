using Bloom;  // ↳ Importiert Bloom
using static Bloom.Result;  // ↳ Importiert Bloom.Result
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Lot is the only inventory. These snapshots are for provenance and never grant stock.
public sealed record Ingredient(int Lot,int Source,string K,int Q,int N,int Day,string? Cultivar);  // ↳ Definiert den Datensatz Ingredient
public sealed record DeliveryEntry(int Day,int Place,int Buyer,int Staff,string Purpose,decimal Value,  // ↳ Definiert den Datensatz DeliveryEntry
    Ingredient[] Goods,Ingredient[] Inputs);  // ↳ Übernimmt Goods vom Typ Ingredient[]
public sealed class Logistics  // ↳ Definiert die Klasse Logistics
{  // ↳ Beginn von Logistics
    public Dictionary<int,ColdRoom> Rooms=[];  // ↳ Initialisiert Rooms mit []
    public Dictionary<int,List<Ingredient>> Inputs=[];  // ↳ Initialisiert Inputs mit []
    public List<DeliveryEntry> Receipts=[];  // ↳ Initialisiert Receipts mit []
    public List<EnergyDay> Meter=[];  // ↳ Initialisiert Meter mit []
    [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]  // ↳ Legt Bin vom Typ CompostBin? an
    public CompostBin? Bin;  // ↳ Ergänzt das Feld Bin
    [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]  // ↳ Legt Book vom Typ List<RouteSheet>? an
    public List<RouteSheet>? Book;  // ↳ Ergänzt das Feld Book
    public Freight? Trip;  // ↳ Legt Trip vom Typ Freight? an
    public List<Grocery> Food=[];  // ↳ Initialisiert Food mit []
    public int Purchases,Used,Discarded,Forwarded;  // ↳ Legt Purchases, Used, Discarded, Forwarded vom Typ int an
    // BP-086.03: Stück, die die Haushalte seit Beginn am Hoftor der Nachbarhöfe kauften. Fehlt bis zum ersten Kauf dort.
    [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)] public int Neighbour;  // ↳ Zugang neben Purchases, gegessen und verdorben wie Ware deines Hofs.
    public int[] Bought=new int[4];  // ↳ Initialisiert Bought mit new int[4]
    public decimal Paid,Energy,SelfUsed,Turnover;  // ↳ Legt Paid, Energy, SelfUsed, Turnover vom Typ decimal an
    public int Sales,Transfers,Lost;  // ↳ Legt Sales, Transfers, Lost vom Typ int an
}  // ↳ Ende von Logistics
public sealed class SolarBuffer  // ↳ Jeder Speicher gehört genau einem Schuppen und startet leer.
{  // ↳ Die Ladung bezeichnet bereits nutzbare Energie nach dem Ladeverlust.
    public decimal Charge;  // ↳ Verfügbare Kilowattstunden in Hundertsteln.
    public bool Hold;  // ↳ Halten erlaubt das Laden, sperrt aber jede Entnahme.
}  // ↳ Ende des gespeicherten Zustands.
public sealed class ColdRoom  // ↳ Definiert die Klasse ColdRoom
{  // ↳ Beginn von ColdRoom
    public int Racks,Mode=1,Ceiling=200;  // ↳ Legt Racks, Mode, Ceiling vom Typ int an
    public bool Solar;  // ↳ Legt Solar vom Typ bool an
    [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]  // ↳ Der Grundzustand behält das Format der bisherigen Kühltechnik.
    public SolarBuffer? Battery;  // ↳ Ohne ausdrücklichen Kauf bleibt das Dach ein reiner Direktversorger.
    public decimal Paid;  // ↳ Legt Paid vom Typ decimal an
    public int ExtraDays;  // ↳ Legt ExtraDays vom Typ int an
}  // ↳ Ende von ColdRoom
public sealed record EnergyDay(int Day,decimal Usage,decimal Solar,decimal Cost,int Extra,int Stopped)  // ↳ Verbrauch und Eigenstrom zählen die Kühlung einschließlich ihres Speicheranteils.
{  // ↳ Die Zählung erfolgt ausschließlich bei Verbrauch.
    [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)]  // ↳ In bisherigen Tageswerten gab es keine Entladung.
    public decimal FromBattery {get;init;}  // ↳ Dieser Anteil ist in Solar schon enthalten.
    [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)]  // ↳ Ohne Pumpenlauf bleibt das bisherige Speicherformat erhalten.
    public decimal Pump {get;init;}  // ↳ Der Zusatzverbrauch der Regenstation gehört weder zum Kühlstrom noch zur Stromrechnung.
}  // ↳ Ende des Tageszählers.
public readonly record struct SolarIntake(decimal Stored,decimal Loss,decimal Unused)  // ↳ Die drei Anteile ergeben gemeinsam den verfügbaren Überschuss.
{  // ↳ Die Vorschau dient dem Vergleich mit dem Kaufpreis und bucht nichts.
    public decimal GridValue=>Euro.Round(Stored*Valley.Cooler.Tariff);  // ↳ Vergleichswert eines gleich großen Netzbezugs beim aktuellen Tarif, kein Verkaufserlös.
}  // ↳ Ende der Ladebilanz.
public sealed record NightQuote(int Site,int Eligible,decimal Load,decimal Sun,decimal Cost,int Extra,bool Enabled,string Reason)  // ↳ Definiert den Datensatz NightQuote
{  // ↳ Beginn von NightQuote
    public decimal Production {get;init;}  // ↳ Nutzbarer Ertrag des Solardachs über den ganzen Tag.
    public decimal Discharge {get;init;}  // ↳ Nötige Entnahme bei laufender Zelle, wie beim Netz unter Vorbehalt der Kostendeckung.
    public decimal Pump {get;init;}  // ↳ Energie für die größere Reichweite nach der Kühlung und vor der nächsten Ladung.
    public decimal Grid=>Load-Sun-Discharge;  // ↳ Nur die verbleibende Lücke nach Direktverbrauch und Speicher ist Netzbedarf.
    public SolarIntake Intake {get;init;}  // ↳ Nur der wirklich eingebaute Speicher kann Energie für später aufnehmen.
    public decimal Recharge=>Intake.Stored;  // ↳ Nutzbare Ladung nach Verlust und Kapazitätsgrenze.
    public decimal Surplus=>Production-(Enabled?Sun:0);  // ↳ Bei stehender Kühlung ist der ganze Tagesertrag frei.
    public decimal After {get;init;}  // ↳ Voraussichtliche Restladung auch bei einer abgeschalteten Zelle.
    public int Saved {get;init;}  // ↳ Definiert die Eigenschaft Saved vom Typ int
    public decimal Available {get;init;}  // ↳ Definiert die Eigenschaft Available vom Typ decimal
}  // ↳ Ende von NightQuote

public sealed record CoolingChoice(NightQuote Room,decimal Total,int OtherStops);  // ↳ Definiert den Datensatz CoolingChoice

public sealed partial class Valley  // ↳ Definiert die Klasse Valley
{  // ↳ Beginn von Valley
    internal Logistics Ledger=>S.Flow??=new();  // ↳ Ledger liefert S.Flow??=new()
    public static CoolingSpec Cooler=>Library.Cards["modul.kalt"].Cooling!;  // ↳ Cooler liefert Library.Cards["modul.kalt"].Cooling!
    public ColdRoom? Cold(int id)=>S.Flow?.Rooms.GetValueOrDefault(id);  // ↳ Cold liefert S.Flow?.Rooms.GetValueOrDefault(id)
    public int RackCapacity(int id)=>(Cold(id)?.Racks??0)*Cooler.Slots;  // ↳ RackCapacity liefert (Cold(id)?.Racks??0)*Cooler.Slots
    public int Stored(int id)=>S.Lots.Where(l=>l.Store==id).Sum(l=>l.N);  // ↳ Stored liefert die Summe für S.Lots.Where(l=>l.Store==id)
    public string DepotName(int id)=>id==0?"Hoflager":"Schuppen "+id;  // ↳ DepotName liefert je nach id==0 entweder "Hoflager" oder "Schuppen "+id
    public Site? Depot(int id)=>id==0?Home:By(id) is {Kind:"shed",Owner:0} b?b:null;  // ↳ Depot liefert je nach id==0 entweder Home oder By(id) is…
    public Result Install(int id,bool solar=false){  // ↳ Definiert Install mit Rückgabetyp Result
        if(Busy)return No("Schließe zuerst laufende Arbeiten ab.");  // ↳ Meldet die Ablehnung „Schließe zuerst laufende Arbeiten ab.“, falls Busy
        if(id<=0||Depot(id) is not {} site)return No("Wähle einen eigenen Schuppen.");  // ↳ Meldet die Ablehnung „Wähle einen eigenen Schuppen.“, falls id<=0||Depot(id) is not {} site
        var cold=Cold(id);  // ↳ Initialisiert cold mit Cold(id)
        if(solar&&(cold==null||cold.Solar))return No("Erst die Kühlzelle einbauen. Pro Dach ist eine Solaranlage möglich.");  // ↳ Ruft No auf, falls solar&&(cold==null||cold.Solar)
        if(!solar&&cold?.Racks>=site.Modules)return No("Erweitere zuerst den Schuppen.");  // ↳ Meldet die Ablehnung „Erweitere zuerst den Schuppen.“, falls !solar&&cold?.Racks>=site.Modules
        decimal cost=solar?Cooler.Solar:Cooler.Price;  // ↳ Initialisiert cost mit je nach solar entweder Cooler.Solar oder Cooler.Price
        if(F.Money<cost||!Euro.Valid(F.Log.Cost+cost))return No($"Für den Einbau brauchst du {Euro.Show(cost)}.");  // ↳ Ruft No auf, falls F.Money<cost||!Euro.Valid(F.Log.Cost…
        if(cold==null)DisposeCooling(id);  // ↳ Nach früherem Rückbau vor dem Tagesabschluss noch offene Restwerte erst bei einem gültigen Neueinbau ausbuchen.
        Pay(ConstructionAccount,cost,solar?"solar":"cold",site:id);  // ↳ Ruft Pay auf
        cold??=Ledger.Rooms[id]=new();  // ↳ Setzt cold nur dann auf Ledger.Rooms[id]=new(), wenn der Wert fehlt
        if(solar)cold.Solar=true;else cold.Racks++;  // ↳ Setzt cold.Solar auf true, falls solar
        Revision++;  // ↳ Erhöht Revision um eins
        return Yes((solar?"Solardach montiert":"Kühlzelle eingebaut")+$"   ·   −{Euro.Show(cost)}");  // ↳ Ruft Yes mit (solar?"Solardach… auf
    }  // ↳ Ende von Install
    public static SolarIntake SolarCharge(decimal surplus,decimal charge){  // ↳ Vor dem Kauf und beim Betrieb gilt dieselbe Ladebilanz je Schuppen.
        decimal room=Cooler.Capacity-charge;  // ↳ Der Speicherinhalt ist bereits nutzbare Energie.
        decimal input=Math.Min(surplus,decimal.Ceiling(room*100/.90m)/100);  // ↳ Nur die nötigen Hundertstel aus dem Überschuss zum Laden einsetzen.
        decimal stored=Math.Min(room,decimal.Floor(input*90)/100);  // ↳ 90 % Wirkungsgrad, nutzbare Energie in Hundertsteln kWh abrunden.
        return new(stored,input-stored,surplus-input);  // ↳ Ladeverlust mit Rundung getrennt vom ungenutzten Überschuss ausweisen.
    }  // ↳ Ende der Ladebilanz.
    public Result InstallBattery(int id){  // ↳ Der Kauf folgt den Einbauregeln der zugehörigen Kühltechnik.
        if(Busy)return No("Beende zuerst die laufenden Arbeiten.");  // ↳ Kein paralleler Umbau.
        if(id<=0||Depot(id)==null||Cold(id) is not {Solar:true} room)return No("Wähle einen eigenen Schuppen mit Solardach.");  // ↳ Das Dach ist die einzige Ladequelle.
        if(room.Battery!=null)return No("An diesem Solardach ist schon ein Speicher angeschlossen.");  // ↳ Ein zweiter Klick kann weder nochmals bezahlen noch die Ladung löschen.
        decimal price=Cooler.Battery;  // ↳ Kauf und Anlagenbuch nutzen dieselbe Preisquelle.
        if(F.Money<price||!Euro.Valid(F.Log.Cost+price))return No($"Prüfe die Hofkasse. Der Speicher kostet {Euro.Show(price)}.");  // ↳ Keine Teilzahlung oder Überziehung.
        Pay(ConstructionAccount,price,"battery",site:id);  // ↳ Den Anschaffungswert dem richtigen Schuppen zuordnen.
        room.Battery=new();Revision++;  // ↳ Erst nach der Zahlung die leere Reserve einbauen und die Vorschau erneuern.
        return Yes($"Batteriespeicher eingebaut   ·   −{Euro.Show(price)}");  // ↳ Einbau ohne geschenkte Energie.
    }  // ↳ Ende des Speicherkaufs.
    public Result SetBatteryHold(int id,bool hold){  // ↳ Die Betriebswahl verändert nur das Verhalten bei der nächsten Abrechnung.
        if(Cold(id) is not {Solar:true,Battery:{} battery})return No("Baue zuerst einen Speicher am Solardach ein.");  // ↳ Kein Zugriff auf fremde oder entfernte Speicher.
        if(battery.Hold!=hold){battery.Hold=hold;Revision++;}  // ↳ Wiederholte Freigaben ändern weder Vorschau noch Ladung.
        return Yes(hold?"Reserve bleibt im Speicher. Bei Bedarf beziehst du Netzstrom.":"Die Kühlung nutzt die Reserve vor dem Netzstrom.");  // ↳ Den Vorrang der Energiequellen bestätigen.
    }  // ↳ Ende der Speicherwahl.
    public Result ConfigureCold(int id,int mode,int ceiling){  // ↳ Definiert ConfigureCold mit Rückgabetyp Result
        if(Cold(id) is not {} c||mode is <0 or >2||ceiling is <0 or >2000)  // ↳ Meldet die Ablehnung „Wähle einen Kühlbetrieb und ein Tageslimit von 0 bis 20 €.“, falls Cold(id) is not {} c||mode is <0 or…
            return No("Wähle einen Kühlbetrieb und ein Tageslimit von 0 bis 20 €.");  // ↳ Meldet die Ablehnung „Wähle einen Kühlbetrieb und ein Tageslimit von 0 bis 20 €.“
        c.Mode=mode;c.Ceiling=ceiling;Revision++;  // ↳ Setzt c.Mode auf mode
        return Yes(mode==0?"Kühlung aus. Die Ware altert normal.":$"Stromlimit je Tag   ·   {Euro.Show(ceiling/100m)}");  // ↳ Ruft Yes auf
    }  // ↳ Ende von ConfigureCold
    public Result StripCold(int id){  // ↳ Definiert StripCold mit Rückgabetyp Result
        if(Busy||Cold(id)==null||Stored(id)!=0)return No("Erst alle Aufträge beenden und die Zelle leeren.");  // ↳ Meldet die Ablehnung „Erst alle Aufträge beenden und die Zelle leeren.“, falls Busy||Cold(id)==null||Stored(id)!=0
        DisposeCooling(id);  // ↳ Vor dem Abbau die bisherigen Anlagen dieses Schuppens mit ihrem Restwert ausbuchen.
        DisconnectStation(id);  // ↳ Nur die Verbindung zum abgebauten Speicher lösen.
        Ledger.Rooms.Remove(id);S.Upkeep?.Wear.Remove(id);Revision++;  // ↳ Entfernt id aus Ledger.Rooms
        return Yes("Kühleinrichtung und Solartechnik abgebaut. Kein Verkaufserlös.");  // ↳ Ruft Yes mit "Kühleinrichtung und… auf
    }  // ↳ Ende von StripCold
    static int FreshDays(Lot l)=>TreeFruitKey(l.K)&&l.Cultivar!=null?Library.Varieties[l.Cultivar].Orchard!.Keep:ShelfLife(l.K);  // ↳ FreshDays liefert je nach TreeFruitKey(l.K)&&l… entweder Library.Varieties… oder ShelfLife(l.K)
    public static int ExtraLimit(Lot l)=>!Produce(l.K)||Content.Recipe(l.K)||Apiary.IsGood(l.K)||Pasture.Durable(l.K)?0:Math.Min(10,FreshDays(l));  // ↳ Gläser, Honig, Wachs und haltbare Ware der Weidetiere gewinnen in der Kühlzelle keine Tage. ExtraLimit liefert je nach !Produce(l.K)||Content… entweder 0 oder Math.Min(10…
    public static int DayGain(Lot l)=>l.Cooling/3;  // ↳ DayGain liefert l.Cooling/3
    public static bool Chillable(Lot l)=>l.Cooling<ExtraLimit(l)*3;  // ↳ Chillable liefert l.Cooling<ExtraLimit(l)*3
    static int AdvanceCredit(Lot l,int mode)=>Math.Min(l.Cooling+mode,ExtraLimit(l)*3);  // ↳ AdvanceCredit liefert den kleineren Wert aus (l.Cooling+mode,ExtraLimit(l)*3)
    int InRoom(Lot l)=>l.N-(Trip is {Loaded:true} t?t.Lines.Where(x=>x.Lot==l.Id).Sum(x=>x.N):0);  // ↳ InRoom liefert l.N-(Trip is {Loaded:true} t?t.Lines.Where…

    // Ein Tagesabschluss je Schuppen. Das Dach deckt zuerst die Kühlung, danach lädt es den eigenen Speicher.
    public IReadOnlyList<NightQuote> CoolingPlan()=>ProjectCooling(0,0,0);  // ↳ CoolingPlan liefert ProjectCooling(0,0,0)
    public (NightQuote Night,SolarIntake Purchase,int Stops) CoolingDetails(int id){  // ↳ Das aktuelle Angebot und die Auswirkung eines Speicherkaufs getrennt berechnen.
        var plan=CoolingPlan();var now=plan.Single(q=>q.Site==id);  // ↳ Die Kühlkarte öffnet nur für eine vorhandene Zelle.
        if(Cold(id) is not {Solar:true,Battery:null})return (now,default,0);  // ↳ Keine Kaufempfehlung ohne Dach oder bei vorhandenem Speicher.
        decimal price=Cooler.Battery,bill=plan.Where(q=>q.Enabled).Sum(q=>q.Cost);  // ↳ Der Kauf kann auch einen später abgerechneten Schuppen treffen.
        decimal cash=F.Money-price,spent=F.Log.Cost+price;  // ↳ Nur die Vorschau zieht die einmaligen Kosten ab.
        if(cash<0||!Euro.Valid(spent))return (now,default,0);  // ↳ Für einen gesperrten Kauf gilt keine Ladungszusage.
        if(cash>=bill&&Euro.Valid(spent+bill))return (now,SolarCharge(now.Surplus,0),0);  // ↳ Bei voller Deckung ändern sich die bisherigen Verbraucher nicht.
        var next=ProjectCooling(0,0,0,budget:new(cash,spent)).ToDictionary(q=>q.Site);  // ↳ Mit dem kleineren Budget erneut in Abrechnungsreihenfolge prüfen.
        int stops=plan.Count(q=>q.Enabled&&!next[q.Site].Enabled);  // ↳ Nur durch die Anschaffung verlorene Kühlung melden.
        return (now,SolarCharge(next[id].Surplus,0),stops);  // ↳ Der neue Speicher beginnt leer und lädt erst aus dem verbleibenden Tagesertrag.
    }  // ↳ Ende der Kaufvorschau.
    public CoolingChoice[] CompareCooling(int site,int ceiling){  // ↳ Definiert CompareCooling mit Rückgabetyp CoolingChoice[]
        if(Cold(site)==null||ceiling is <0 or >2000)return [];  // ↳ Liefert [], falls Cold(site)==null||ceiling is <0 or >2000
        var choices=new CoolingChoice[3];  // ↳ Initialisiert choices mit new CoolingChoice[3]
        for(int mode=0;mode<choices.Length;mode++){  // ↳ Wiederholt den Schritt, solange mode<choices.Length
            var night=ProjectCooling(site,mode,ceiling);  // ↳ Initialisiert night mit ProjectCooling(site,mode,ceiling)
            choices[mode]=new(night.Single(x=>x.Site==site),night.Where(x=>x.Enabled).Sum(x=>x.Cost),  // ↳ Setzt choices[mode] auf eine neue Instanz mit (night.Single(x=>x.Site==site),night.Where…
                night.Count(x=>x.Site!=site&&!x.Enabled&&x.Eligible>0&&Cold(x.Site)!.Mode!=0));  // ↳ Übergibt night.Count(x=>x.Site!=site&&!x.Enabled&&x…
        }  // ↳ Ende von Zählschleife
        return choices;  // ↳ Liefert choices
    }  // ↳ Ende von CompareCooling
    // Only the chosen site's settings differ. Earlier rooms still draw from the
    // same cash and later rooms see the remaining balance, just as at midnight.
    readonly record struct CoolingBudget(decimal Cash,decimal Spent);  // ↳ Guthaben und bereits bezahlte Tageskosten gemeinsam für eine abweichende Vorschau übergeben.
    public NightQuote? AfterBlend(BlendPlan proposal){  // ↳ Vergleich der heutigen Nacht bei sofortiger Aufbereitung mit Hofstrom.
        if(!proposal.Ok||proposal.Supply is not {} power||PlanBlend(proposal.Recipe,power.Site,power.KeepWh)!=proposal)return null;  // ↳ Keine veraltete Zusage hochrechnen.
        return ProjectCooling(0,0,0,budget:new(F.Money-proposal.Price,F.Log.Cost+proposal.Price),treatment:power).Single(q=>q.Site==power.Site);  // ↳ Kasse und Speicher in der normalen Reihenfolge aller Kühlräume fortschreiben.
    }  // ↳ Die Messung ändert keine Bestände.
    IReadOnlyList<NightQuote> ProjectCooling(int site,int proposal,int ceiling,Lot? incoming=null,IReadOnlyDictionary<int,NightQuote>? previous=null,CoolingBudget? budget=null,bool release=false,FilterPower? treatment=null,IEnumerable<Lot>? stock=null){  // ↳ Ein vorgesehener Tagesverbrauch geht vor der Nacht ab. Für spätere Nächte der Prognose kommt der vorausgerechnete Bestand als stock.
        if(S.Flow==null||S.Flow.Rooms.Count==0)return [];  // ↳ Liefert [], falls S.Flow==null||S.Flow.Rooms.Count==0
        IEnumerable<Lot> inventory=incoming==null?stock??S.Lots:(stock??S.Lots).Append(incoming);  // ↳ Der geplante Teil bleibt im Haus und wird nur im Zielraum mitgerechnet. Ohne stock zählt der heutige Bestand.
        var result=new List<NightQuote>();  // ↳ Initialisiert result mit ein neues Objekt vom Typ List<NightQuote>
        decimal cash=budget?.Cash??F.Money,spent=budget?.Spent??F.Log.Cost,heat=1+HeatCoolingShare/100m;  // ↳ Die tatsächliche Abrechnung verwendet stets die heutigen Konten.
        foreach(var (id,c) in S.Flow.Rooms.OrderBy(x=>x.Key)){  // ↳ Setzt ProjectCooling fort
            int n=0,extra=0,saved=0;  // ↳ Legt n, extra, saved vom Typ int an
            int mode=id==site?proposal:c.Mode;  // ↳ Initialisiert mode mit je nach id==site entweder proposal oder c.Mode
            int limit=id==site?ceiling:c.Ceiling;  // ↳ Initialisiert limit mit je nach id==site entweder ceiling oder c.Ceiling
            decimal available=cash;  // ↳ Initialisiert available mit cash
            foreach(var l in inventory){  // ↳ Nur der zugehörige Raum sieht den voraussichtlichen Zugang.
                if(l.Store!=id||!Chillable(l))continue;  // ↳ Wechselt zum nächsten Durchlauf, falls l.Store!=id||!Chillable(l)
                int units=InRoom(l);  // ↳ Initialisiert units mit InRoom(l)
                n+=units;  // ↳ Ergänzt n um units
                if(AdvanceCredit(l,mode)/3>DayGain(l)){  // ↳ Führt den Zweig aus, wenn AdvanceCredit(l,mode)/3>DayGain(l)
                    extra+=units;  // ↳ Ergänzt extra um units
                    if(l.Until==F.Day)saved+=units;  // ↳ Ergänzt saved um units, falls l.Until==F.Day
                }  // ↳ Ende von Bedingung AdvanceCredit(l,mode)/3>DayGain…
            }  // ↳ Ende von Schleife über S.Lots
            decimal weather=F.Weather switch{"sun"=>1,"cloud"=>.62m,"rain"=>.28m,"snow"=>.12m,_=>.45m};  // ↳ Initialisiert weather mit den passenden Fall für F.Weather
            decimal demand=Euro.Round((Cooler.Idle*((n+Cooler.Slots-1)/Cooler.Slots)+Cooler.Load*n)*  // ↳ Initialisiert demand mit den gerundeten Wert aus ((Cooler.Idle*((n+Cooler.Slots-1)/Cooler…
                (mode==2?1.65m:1)*(F.Season==1?1.3m:F.Season==3?.7m:1)*heat);  // ↳ Ergänzt die Argumente von Euro.Round
            if(mode==0)demand=0;  // ↳ Auch abgeschaltet kann das Dach für spätere Ernten laden.
            decimal production=c.Solar?Euro.Round(Cooler.Peak*weather*(F.Season==3?.45m:1m)):0;  // ↳ Ohne angeschlossenes Dach entsteht kein Strom.
            decimal own=Math.Min(demand,production);  // ↳ Der unmittelbare Verbrauch hat immer Vorrang vor dem Laden.
            decimal charge=previous?[id].After??c.Battery?.Charge??0;  // ↳ Nur die bereits gespeicherte Energie steht als Reserve bereit.
            if(treatment?.Site==id)charge-=treatment.Battery;  // ↳ Nur im Vergleich vor Beauftragung, danach enthält der echte Speicher schon den Abzug.
            decimal draw=c.Battery!=null&&(!c.Battery.Hold||id==site&&release)?Math.Min(demand-own,charge):0;  // ↳ Der Rat testet nur die Freigabe am betroffenen Ort und übergeht keine zweite Sperre.
            decimal cost=Euro.Round((demand-own-draw)*Cooler.Tariff);  // ↳ Netzbezug nach Anrechnung beider Eigenstromanteile einmal auf Cent runden.
            string reason=mode==0?"Aus":Broken(id)?"Ausgefallen":n==0?"Kein Kühlbedarf":cost>limit/100m?"Limit überschritten":  // ↳ Initialisiert reason mit je nach mode==0 entweder "Aus" oder Broken(id…
                cost>cash?"Kasse reicht nicht":!Euro.Valid(spent+cost)?"Buchungsgrenze":"Aktiv";  // ↳ Verknüpft die Teilausdrücke mit >
            bool run=reason=="Aktiv";  // ↳ Initialisiert run mit reason=="Aktiv"
            if(run){cash-=cost;spent+=cost;}  // ↳ Führt den Zweig aus, wenn run
            decimal left=charge-(run?draw:0);  // ↳ Nur die tatsächlich laufende Kühlung erhält den Vorrang am Speicher.
            decimal pumpEnergy=0;  // ↳ Für spätere Tage ist der Bewässerungsbedarf noch unbekannt.
            if(previous==null&&c.Battery!=null&&S.Water.Program is {Radius:>BaseReach} program&&program.BatterySite==id&&CurrentStation() is {} plan){  // ↳ Nur den heute angeschlossenen Speicher für die Zusatzreichweite prüfen.
                pumpEnergy=EvaluateStation(plan,left).PumpEnergy;  // ↳ Die Wasserverteilung prüft Bedarf, Sperre und gewünschte Restladung ohne Buchung.
                left-=pumpEnergy;  // ↳ Erst danach darf der Tagesüberschuss den frei gewordenen Platz nutzen.
            }  // ↳ Die übrigen Schuppen behalten ihre gesamte Restladung.
            decimal surplus=production-(run?own:0);  // ↳ Ohne Kühlung steht der ganze Tagesertrag zum Laden bereit.
            var intake=c.Battery==null?new SolarIntake(0,0,surplus):SolarCharge(surplus,left);  // ↳ Ohne Speicher bleibt der gesamte Überschuss ungenutzt.
            result.Add(new(id,n,demand,own,cost,run?extra:0,run,reason){Saved=run?saved:0,Available=available,  // ↳ Alle Ansichten greifen auf dieselbe Betriebsentscheidung zu.
                Production=production,Discharge=draw,Pump=pumpEnergy,Intake=intake,After=left+intake.Stored});  // ↳ Den endgültigen Ladestand samt getrennter Pumpenentnahme für die nächste Nacht übernehmen.
        }  // ↳ Ende von ProjectCooling
        return result;  // ↳ Liefert result
    }  // ↳ Ende von ProjectCooling
    bool CoolAtDusk(){  // ↳ Einmal abrechnen und die aus dem Speicher gedeckte Zusatzreichweite an die Bewässerung weitergeben.
        if(S.Flow==null)return false;  // ↳ Ohne Kühltechnik bleibt die normale Reichweite erhalten.
        Meals();  // ↳ Ruft Meals auf
        Array.Clear(Ledger.Bought);  // ↳ Leert Array
        if(Ledger.Rooms.Count==0)return false;  // ↳ Ohne angeschlossenen Speicher gibt es keine Zusatzenergie.
        decimal pumpEnergy=0;  // ↳ Der Pumpenlauf steht getrennt neben dem Verbrauch der Kühlzellen.
        decimal energy=0,sun=0,drawn=0,paid=0;int extra=0,stopped=0;  // ↳ Verbrauch, Eigenanteil, Entladung und Kosten des Hofs getrennt sammeln.
        var ran=new HashSet<int>();  // ↳ Initialisiert ran mit ein neues Objekt vom Typ HashSet<int>
        foreach(var line in CoolingPlan()){  // ↳ Verarbeitet jedes line aus CoolingPlan()
            var room=Cold(line.Site)!;  // ↳ Initialisiert room mit Cold(line.Site)!
            if(room.Battery is {} battery)battery.Charge=line.After;  // ↳ Einmal bei Tagesabschluss laden oder entladen, auch bei abgeschalteter Kühlung.
            pumpEnergy+=line.Pump;  // ↳ Auch bei stillstehender Kühlzelle kann ihr Speicher die Regenstation versorgen.
            if(!line.Enabled){  // ↳ Führt den Zweig aus, wenn !line.Enabled
                if(line.Eligible>0&&room.Mode!=0){  // ↳ Führt den Zweig aus, wenn line.Eligible>0&&room.Mode!=0
                    stopped++;F.Log.Events.Add($"{DepotName(line.Site)} · {line.Reason}, keine Kühlung.");  // ↳ Erhöht stopped um eins
                }  // ↳ Ende von Bedingung line.Eligible>0&&room.Mode!=0
                continue;  // ↳ Wechselt zum nächsten Durchlauf
            }  // ↳ Ende von Bedingung !line.Enabled
            Pay("Kühlstrom",line.Cost,site:line.Site);ran.Add(line.Site);  // ↳ Ruft Pay auf
            room.Paid+=line.Cost;room.ExtraDays+=line.Extra;  // ↳ Ergänzt room.Paid um line.Cost
            energy+=line.Load;sun+=line.Sun+line.Discharge;drawn+=line.Discharge;paid+=line.Cost;extra+=line.Extra;  // ↳ Nur tatsächlich verbrauchte Energie zählt, bloßes Einlagern erzeugt keinen Eigenverbrauch.
            for(int i=S.Lots.Count-1;i>=0;i--){  // ↳ Wiederholt den Schritt, solange i>=0
                var l=S.Lots[i];  // ↳ Initialisiert l mit S.Lots[i]
                if(l.Store!=line.Site||!Chillable(l))continue;  // ↳ Wechselt zum nächsten Durchlauf, falls l.Store!=line.Site||!Chillable(l)
                int count=InRoom(l);  // ↳ Initialisiert count mit InRoom(l)
                if(count<=0)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls count<=0
                // A part already carried away keeps its previous remaining life.
                int target=i;  // ↳ Initialisiert target mit i
                if(count<l.N){  // ↳ Führt den Zweig aus, wenn count<l.N
                    S.Lots[i]=l with{N=l.N-count};  // ↳ Setzt S.Lots[i] auf eine Kopie von l mit angepassten Werten
                    l=l with{Id=F.Next++,Parent=l.Origin,N=count};  // ↳ Setzt l auf eine Kopie von l mit angepassten Werten
                    target=S.Lots.Count;S.Lots.Add(l);  // ↳ Setzt target auf S.Lots.Count
                }  // ↳ Ende von Bedingung count<l.N
                int credits=AdvanceCredit(l,room.Mode);  // ↳ Initialisiert credits mit AdvanceCredit(l,room.Mode)
                S.Lots[target]=l with{Cooling=credits,Until=l.Until+credits/3-DayGain(l)};  // ↳ Setzt S.Lots[target] auf eine Kopie von l mit angepassten Werten
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Schleife über CoolingPlan()
        Ledger.Paid+=paid;Ledger.SelfUsed+=sun;Ledger.Energy+=energy;  // ↳ Ergänzt Ledger.Paid um paid
        Ledger.Meter.Insert(0,new(F.Day,energy,sun,paid,extra,stopped){FromBattery=drawn,Pump=pumpEnergy});  // ↳ Nur die Entladung für die Kühlung ist bereits im Eigenstrom der Kühlung enthalten.
        if(Ledger.Meter.Count>28)Ledger.Meter.RemoveAt(28);  // ↳ Ruft Ledger.Meter.RemoveAt mit 28 auf, falls Ledger.Meter.Count>28
        if(energy>0)F.Log.Events.Add($"Kühlung · {energy:0.00} kWh · {sun:0.00} Eigenstrom · {extra} Portionstage gewonnen.");  // ↳ Direktverbrauch und Entladung zusammen ausweisen.
        WearAtDusk(ran);  // ↳ Ruft WearAtDusk mit ran auf
        return pumpEnergy>0;  // ↳ Die Station darf die heutige Nachladung nicht erneut zur Freigabe prüfen.
    }  // ↳ Ende von CoolAtDusk
    static Ingredient OriginOf(Lot l,int count)=>new(l.Origin,l.Source,l.K,l.Q,count,l.Day,l.Cultivar);  // ↳ OriginOf liefert eine neue Instanz mit (l.Origin,l.Source,l.K,l.Q,count,l.Day,l…
    List<Ingredient> Ingredients(string key,int q,int n)=>Allocate(key,q,n).GroupBy(x=>x)  // ↳ Ingredients liefert eine Liste aus Allocate(key,q,n).GroupBy(x=>x) .Select(g…
        .Select(g=>OriginOf(S.Lots.First(l=>l.Id==g.Key),g.Count())).ToList();  // ↳ Ergänzt die Argumente von Allocate(key,q,n).GroupBy(x…
    void Receipt(string purpose,int site,int buyer,int staff,decimal total,IEnumerable<(Lot lot,int n)> stock){  // ↳ Definiert die Aktion Receipt
        var annals=Annals;  // ↳ Initialisiert annals mit Annals
        var items=stock.ToArray();  // ↳ Initialisiert items mit ein Array aus stock
        GoodsOut(purpose,buyer,staff,items);  // ↳ Ruft GoodsOut auf
        var e=new DeliveryEntry(F.Day,site,buyer,staff,purpose,total,  // ↳ Initialisiert e mit ein neues Objekt vom Typ DeliveryEntry
            items.Select(x=>OriginOf(x.lot,x.n)).ToArray(),items.SelectMany(x=>x.lot.Inputs??[]).ToArray());  // ↳ Übergibt items.Select(x=>OriginOf(x.lot,x.n))…
        var ledger=Ledger;  // ↳ Initialisiert ledger mit Ledger
        ledger.Receipts.Insert(0,e);  // ↳ Ruft ledger.Receipts.Insert auf
        if(ledger.Receipts.Count>64)ledger.Receipts.RemoveAt(64);  // ↳ Ruft ledger.Receipts.RemoveAt mit 64 auf, falls ledger.Receipts.Count>64
        int units=items.Sum(i=>i.n);  // ↳ Initialisiert units mit die Summe für items
        if(purpose=="Verlust")ledger.Lost+=units;  // ↳ Ergänzt ledger.Lost um units, falls purpose=="Verlust"
        else if(purpose=="Umlagerung")ledger.Transfers+=units;  // ↳ Sonst gilt die Bedingung purpose=="Umlagerung"
        else{  // ↳ Führt den Alternativzweig aus
            ledger.Sales+=units;ledger.Turnover+=total;  // ↳ Ergänzt ledger.Sales um units
            annals.Handover(F.Day,total);  // ↳ Ruft annals.Handover auf
            if(purpose is not ("Anfrage" or "Nachbardorf" or "Kleinstadt"))annals.Serve(buyer,F.Day,units,items.Where(i=>i.lot.Q==2).Sum(i=>i.n),total);  // ↳ Nur Haushalte im Tal zählen als Kundschaft, Anfragen und Nachbarorte nicht (BP-012.03).
            MemorizeQuality(purpose,buyer,items);  // ↳ Premiumgüte an Hofstand, Markt und Dorfrunde bleibt dem Haushalt in Erinnerung (BP-083.05).
        }  // ↳ Ende von Alternativzweig
    }  // ↳ Ende von Receipt
    void SaleReceipt(Agent seller,TaskOrder job,decimal price){  // ↳ Definiert die Aktion SaleReceipt
        if(seller==Player&&S.Bouquet is {Phase:BouquetPhase.Transit}){
            // Der Haushalt stellt Schnittblumen auf. Sie füllen keinen Speisevorrat.
            S.Bouquet=null;
        }else if(job.Request==0){
            ReceiveFood(job.Buyer,seller.Dispatch!.GroupBy(x=>x).Select(g=>(FindLot(g.Key)!,g.Count())),!job.Direct);  // ↳ Ruft ReceiveFood auf
        }  // ↳ Ende von Bedingung job.Request==0
        Receipt(job.Request>0?"Anfrage":By(job.Id)!.Kind=="stand"?"Hofstand":"Markt",job.Id,job.Buyer,seller.Id,price,  // ↳ Ruft Receipt auf
            seller.Dispatch!.GroupBy(x=>x).Select(g=>(S.Lots.First(l=>l.Id==g.Key),g.Count())));  // ↳ Übergibt seller.Dispatch!.GroupBy(x=>x).Select(g=>…
    }  // ↳ Ende von SaleReceipt
}  // ↳ Ende von Valley

public sealed partial class Valley  // ↳ Definiert die Klasse Valley
{  // ↳ Beginn von Valley
    static bool ValidIngredient(Farm f,Ingredient item)=>item.Lot>0&&item.Lot<f.Next&&item.Source>=0&&item.Source<item.Lot&&  // ↳ ValidIngredient liefert item.Lot>0&&item.Lot<f.Next&&item.Source>…
        item.Q is >=0 and <=2&&item.Day>0&&item.Day<=f.Day&&item.N is >=1 and <=24&&Produce(item.K)&&  // ↳ Ergänzt die Deklaration von ValidIngredient
        (item.Cultivar==null||Library.Varieties.ContainsKey(item.Cultivar)&&(TreeFruitKey(item.K)||Library.Recipes.ContainsKey(item.K)));  // ↳ Ergänzt die Deklaration von ValidIngredient
    static bool ValidInputs(Farm f,string k,int day,List<Ingredient> parts)=>Content.Recipe(k)&&parts.Count is >0 and <=24&&  // ↳ ValidInputs liefert Content.Recipe(k)&&parts.Count is >0 and <…
        parts.All(x=>ValidIngredient(f,x)&&x.Day<=day&&x.K==Content.Goods[k].Input&&x.Q==parts[0].Q)&&  // ↳ Ruft parts.All auf
        parts.Sum(x=>x.N)==Content.Goods[k].Count;  // ↳ Verknüpft die Teilausdrücke mit ==
    internal static bool ValidLot(State s,Lot l){  // ↳ Definiert ValidLot mit Rückgabetyp bool
        if(l.HeldSince!=0&&(s.Inspections==null||l.HeldSince<l.Day||l.HeldSince>s.Farm.Day))return false;  // ↳ Liefert false, falls l.HeldSince!=0&&(s.Inspections==null||l…
        if(l.Cultivar!=null&&(l.Day<s.Packs!.Since||!Library.Varieties.ContainsKey(l.Cultivar)||  // ↳ Liefert false, falls l.Cultivar!=null&&(l.Day<s.Packs!…
            !TreeFruitKey(l.K)&&!Library.Recipes.ContainsKey(l.K)))return false;  // ↳ Verknüpft die Teilausdrücke mit &&
        if(l.Store!=0&&(s.Flow==null||!s.Flow.Rooms.ContainsKey(l.Store)||Content.Recipe(l.K)))return false;  // ↳ Liefert false, falls l.Store!=0&&(s.Flow==null||!s.Flow.Rooms…
        return l.Source>=0&&l.Source<l.Origin&&l.Parent>=0&&l.Parent<l.Id&&  // ↳ Liefert l.Source>=0&&l.Source<l.Origin&&l.Parent>…
            l.Cooling>=0&&l.Cooling<=ExtraLimit(l)*3&&l.Cooling<=2*(s.Farm.Day-l.Day)&&  // ↳ Verknüpft die Teilausdrücke mit >=
            l.Until==l.Day+FreshDays(l)-1+DayGain(l)&&  // ↳ Verknüpft die Teilausdrücke mit ==
            (l.Inputs==null||ValidInputs(s.Farm,l.K,l.Day,l.Inputs)&&l.Inputs.All(x=>x.Lot<l.Id)&&  // ↳ Vervollständigt den Rückgabewert von ValidLot
                (l.Cultivar==null||l.Inputs.All(x=>x.Cultivar==l.Cultivar)));  // ↳ Vervollständigt den Rückgabewert von ValidLot
    }  // ↳ Ende von ValidLot
    internal static bool ValidLedger(State s){  // ↳ Definiert ValidLedger mit Rückgabetyp bool
        if(s.Flow is not {} p)return true;  // ↳ Liefert true, falls s.Flow is not {} p
        var f=s.Farm;  // ↳ Initialisiert f mit s.Farm
        if(!ValidMeals(s,p)||p.Bought.Length!=4||p.Receipts.Count>64||p.Meter.Count>28||  // ↳ Liefert false, falls !ValidMeals(s,p)||p.Bought.Length!=4||p…
           !Euro.Valid(p.Paid)||!Euro.Valid(p.Turnover)||p.Sales<0||p.Transfers<0||p.Lost<0||p.Lost>s.Spoiled||  // ↳ Ergänzt die Bedingung !ValidMeals(s,p)||p.Bought.Length!=4||p…
           p.Energy<0||p.SelfUsed<0||p.SelfUsed>p.Energy||p.Rooms.Count>s.Sites.Count)return false;  // ↳ Verknüpft die Teilausdrücke mit <
        for(int i=0;i<p.Bought.Length;i++){  // ↳ Der Tageszähler gehört jeweils zu genau einem Haushalt.
            if(p.Bought[i] is <0 or >CupboardSize)return false;  // ↳ Bei regionalem Engpass kann die Nachfrage die volle Vorratsgröße erreichen.
            if(p.Bought[i]>p.Food.Where(g=>g.Household==i+2&&g.Bought==f.Day).Sum(g=>g.N))return false;  // ↳ Nur heute zugegangene Ware belegt heutige Dorfrunden, auch nach Regelwechsel.
        }  // ↳ Ältere Vorräte bleiben für die Kapazität in ValidMeals berücksichtigt.
        foreach(var (id,r) in p.Rooms){  // ↳ Setzt ValidLedger fort
            if(s.Sites.Find(x=>x.Id==id) is not {Kind:"shed",Owner:0} shed||r.Mode is <0 or >2||r.Ceiling is <0 or >2000||  // ↳ Liefert false, falls s.Sites.Find(x=>x.Id==id) is not…
               r.Battery is {} b&&(!r.Solar||b.Charge<0||b.Charge>Cooler.Capacity||b.Charge!=decimal.Round(b.Charge,2))||  // ↳ Ladung ohne Dach, Überfüllung und Bruchteile unter der Messgrenze ablehnen.
               r.Racks<1||r.Racks>shed.Modules||!Euro.Valid(r.Paid)||r.Paid>p.Paid||r.ExtraDays<0||  // ↳ Verknüpft die Teilausdrücke mit <
               s.Lots.Where(x=>x.Store==id).Sum(x=>x.N)>r.Racks*Cooler.Slots)return false;  // ↳ Verknüpft die Teilausdrücke mit >
        }  // ↳ Ende von ValidLedger
        foreach(var (id,parts) in p.Inputs)  // ↳ Setzt ValidLedger fort
            if(!f.Kitchen.Any(b=>b.Id==id&&ValidInputs(f,b.K,f.Day,parts)&&parts.All(x=>x.Lot<id)))return false;  // ↳ Liefert false, falls !f.Kitchen.Any(b=>b.Id==id&&ValidInputs…
        int previous=f.Day;  // ↳ Initialisiert previous mit f.Day
        foreach(var m in p.Meter){  // ↳ Verarbeitet jedes m aus p.Meter
            if(m.Pump!=0&&m.Pump!=PumpKwh)return false;  // ↳ Je Abend ist höchstens ein vollständiger Pumpenlauf für die Zusatzreichweite möglich.
            if(m.FromBattery<0||m.FromBattery>m.Solar||m.FromBattery!=decimal.Round(m.FromBattery,2))return false;  // ↳ Die Entladung kann nie größer als der gesamte Eigenstrom sein.
            if(m.Day>=previous||m.Day<1||m.Usage<0||m.Solar<0||m.Solar>m.Usage||!Euro.Valid(m.Cost)||m.Extra<0||m.Stopped<0)return false;  // ↳ Liefert false, falls m.Day>=previous||m.Day<1||m.Usage<0||m…
            previous=m.Day;  // ↳ Setzt previous auf m.Day
        }  // ↳ Ende von Schleife über p.Meter
        previous=f.Day;  // ↳ Setzt previous auf f.Day
        foreach(var e in p.Receipts){  // ↳ Verarbeitet jedes e aus p.Receipts
            int most=e.Purpose is "Nachbardorf" or "Kleinstadt"?CarterLimit:24;  // ↳ Ein Beleg aus einem Nachbarort fasst eine volle Fuhre des Fuhrmanns (BP-012.07), sonst eine Schubkarre.
            if(e.Day>previous||e.Day<1||e.Place<0||e.Place>=f.Next||e.Staff is <0 or >1||  // ↳ Liefert false, falls e.Day>previous||e.Day<1||e.Place<0||e…
               e.Goods.Length<1||e.Goods.Length>most||e.Goods.Sum(x=>x.N)>most||e.Inputs.Length>most*6||  // ↳ Höchstens so viele Posten und Stück wie die Ladung, je Posten bis zu sechs Zutaten.
               !e.Goods.Concat(e.Inputs).All(x=>ValidIngredient(f,x)&&x.Day<=e.Day)||!Euro.Valid(e.Value))return false;  // ↳ Ergänzt die Bedingung e.Day>previous||e.Day<1||e.Place<0||e…
            if(e.Purpose is "Verlust" or "Umlagerung"?e.Value!=0||e.Buyer!=0:  // ↳ Liefert false, falls e.Purpose is "Verlust" or "Umlagerung"?e…
                e.Purpose is "Nachbardorf" or "Kleinstadt"?s.Towns==null||e.Buyer!=0||e.Staff!=0||e.Value<=0:  // ↳ Verkauf in einem Nachbarort nur mit Buch der Handelsgänge, ohne Haushalt und ohne Personal (BP-012.03).
                e.Purpose is not ("Dorfrunde" or "Hofstand" or "Markt" or "Anfrage")||e.Buyer is <2 or >5||e.Value<=0)return false;  // ↳ Verknüpft die Teilausdrücke mit ||
            previous=e.Day;  // ↳ Setzt previous auf e.Day
        }  // ↳ Ende von Schleife über p.Receipts
        return true;  // ↳ Liefert true
    }  // ↳ Ende von ValidLedger
    internal bool ValidTrip(){  // ↳ Definiert ValidTrip mit Rückgabetyp bool
        var waiting=Buyers.Where(a=>a.Jobs.Any(j=>j.Tool=="meet")).ToArray();  // ↳ Initialisiert waiting mit ein Array aus Buyers.Where(a=>a.Jobs.Any(j=>j.Tool=…
        if(Trip is not {} f)return true;  // ↳ Liefert true, falls Trip is not {} f
        if(f.Actor is <0 or >1||f.Source==f.Target||Depot(f.Source)==null||f.Lines.Count is <1 or >24||  // ↳ Liefert false, falls f.Actor is <0 or >1||f.Source==f…
            f.Returning&&!f.Loaded||f.Lines.Any(x=>x.N is <1 or >24)||f.Units>TransportLimit(f.Actor==1)||  // ↳ Verknüpft die Teilausdrücke mit &&
            f.Actor==1&&Shift&&S.Trips==0||S.People.Take(2).Any(a=>a.Dispatch!=null))return false;  // ↳ Verknüpft die Teilausdrücke mit &&
        if(!MatchesSeedLines(f.Lines))return false;  // ↳ Prüft die Sortenbindung direkt im geladenen Ladeschein, auch während der Rückfahrt.
        foreach(var part in f.Lines.GroupBy(x=>x.Lot))  // ↳ Verarbeitet jedes part aus f.Lines.GroupBy(x=>x.Lot)
            if(FindLot(part.Key) is not {} l||l.Store!=f.Source||l.HeldSince>0||Carried(l.Id)||part.Sum(x=>x.N)>l.N)return false;  // ↳ Liefert false, falls FindLot(part.Key) is not {} l||l.Store!…
        var actor=S.People[f.Actor];  // ↳ Initialisiert actor mit S.People[f.Actor]
        if(f.Target==Village){  // ↳ Führt den Zweig aus, wenn f.Target==Village
            if(f.Lines.Any(x=>x.Person is <2 or >5||!Euro.Valid(x.Value)||x.Value==0))return false;  // ↳ Liefert false, falls f.Lines.Any(x=>x.Person is <2 or…
            var ids=f.Lines.Select(x=>x.Person).Distinct().ToArray();  // ↳ Initialisiert ids mit ein Array aus f.Lines.Select(x=>x.Person).Distinct()
            if(f.Returning){  // ↳ Führt den Zweig aus, wenn f.Returning
                if(waiting.Length!=0)return false;  // ↳ Liefert false, falls waiting.Length!=0
            }else{  // ↳ Ende von Bedingung f.Returning
                if(waiting.Length!=ids.Length||!Reprice(f.Lines,ids).SequenceEqual(f.Lines))return false;  // ↳ Liefert false, falls waiting.Length!=ids.Length||!Reprice(f…
                foreach(int id in ids){  // ↳ Verarbeitet jedes id aus ids
                    var a=S.People[id];var home=Residence(id);  // ↳ Initialisiert a mit S.People[id]
                    var items=f.Lines.Where(x=>x.Person==id);  // ↳ Initialisiert items mit die Auswahl nach (x=>x.Person==id)
                    if(items.Sum(x=>x.Value)>a.Wallet||items.Sum(x=>x.N)>Demand(id)||  // ↳ Liefert false, falls items.Sum(x=>x.Value)>a.Wallet||items…
                        a.Jobs.FirstOrDefault()!=new TaskOrder("meet",Counter(home),home.Id))return false;  // ↳ Verknüpft die Teilausdrücke mit !=
                    if(f.Loaded&&id==f.NextBuyer&&actor.Work>0&&(a.Next!=null||a.At!=Counter(home)))return false;  // ↳ Liefert false, falls f.Loaded&&id==f.NextBuyer&&actor…
                }  // ↳ Ende von Schleife über ids
            }  // ↳ Ende von Alternativzweig
        }else if(waiting.Length!=0||Depot(f.Target)==null||f.Lines.Any(x=>x.Person!=0||x.Value!=0)||  // ↳ Ende von Bedingung f.Target==Village
            f.Lines.DistinctBy(x=>x.Lot).Count()!=f.Lines.Count||f.Target>0&&  // ↳ Verknüpft die Teilausdrücke mit !=
            (f.Units+Stored(f.Target)>RackCapacity(f.Target)||f.Lines.Any(x=>ExtraLimit(FindLot(x.Lot)!)==0)))return false;  // ↳ Ergänzt die Bedingung waiting.Length!=0||Depot(f.Target)=…
        return actor.Jobs.Count==1&&actor.Jobs[0]==FreightJob(f);  // ↳ Liefert actor.Jobs.Count==1&&actor.Jobs[0]=…
    }  // ↳ Ende von ValidTrip
}  // ↳ Ende von Valley
