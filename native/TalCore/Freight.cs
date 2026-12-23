using Bloom;
using System.Text.Json.Serialization;  // ↳ Lässt die fehlende Sortenzuordnung älterer Fahrten im Spielstand offen.  // ↳ Importiert Bloom
using static Bloom.Result;  // ↳ Importiert Bloom.Result
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public sealed record TradeLoss(SupplyDeal Contract,int Day,int Before,int After,int Missing,int Additional,int PreviousPickup,int ExpectedPickup);  // ↳ Erster Abend, dessen freie Lagerdeckung durch genau diese Ladung sinkt.
public sealed record Shipment(int Source,int Target,int Limit,bool Staff=false,int Lot=0,int Mask=15,bool Revenue=false,bool Fastest=true);  // ↳ Definiert den Datensatz Shipment
public sealed record ParcelLine(int Lot,int N,int Person,decimal Value){  // ↳ Hält die bestätigte Menge und Sorte unabhängig von der späteren Charge fest.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public int? SeedLine {get;init;}  // ↳ Null ohne Beleg, 0 für Handelssaat, sonst die feste Liniennummer.
}  // ↳ Definiert den Datensatz ParcelLine
public sealed record FreightLeg(int Site,int Person,List<Cell> Path,double Metres,double Minutes);  // ↳ Definiert den Datensatz FreightLeg
public sealed record SaleRemainder(int Units,FreightBlock Cause);  // ↳ Beschreibt die freie Restmenge einer möglichen Dorfrunde ohne einzelne Geldbörsen.
public sealed record Manifest(Shipment Options,List<ParcelLine> Lines,List<FreightLeg> Legs,string Reason)  // ↳ Definiert den Datensatz Manifest
{  // ↳ Beginn von Manifest
    public FreightBlock Block {get;init;}  // ↳ Definiert die Eigenschaft Block vom Typ FreightBlock
    public SaleRemainder? Remainder {get;init;}  // ↳ Eine begrenzte Abnahme ist ein Hinweis und keine Sperre für den Auftrag.
    public bool CanStart=>Reason==""&&Lines.Count>0;  // ↳ CanStart liefert Reason==""&&Lines.Count>0
    public int Count=>Lines.Sum(x=>x.N);  // ↳ Count liefert die Summe für Lines
    public decimal Value=>Lines.Sum(x=>x.Value);  // ↳ Value liefert die Summe für Lines
    public double Minutes=>Legs.Sum(x=>x.Minutes);  // ↳ Minutes liefert die Summe für Legs
    public double Metres=>Legs.Sum(x=>x.Metres);  // ↳ Metres liefert die Summe für Legs
    public double Budget=>Minutes+(Legs.Count==0?0:Valley.Turnaround(Legs.Count-1));  // ↳ Budget liefert Minutes+(Legs.Count==0?0:Valley.Turnaround…
}  // ↳ Ende von Manifest
public sealed class Freight  // ↳ Definiert die Klasse Freight
{  // ↳ Beginn von Freight
    [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)]  // ↳ Legt Sheet vom Typ int an
    public int Sheet;  // ↳ Ergänzt das Feld Sheet
    public int Source,Target,Actor;  // ↳ Legt Source, Target, Actor vom Typ int an
    public List<ParcelLine> Lines=[];  // ↳ Initialisiert Lines mit []
    public bool Loaded,Returning;  // ↳ Legt Loaded, Returning vom Typ bool an
    public int Units=>Lines.Sum(l=>l.N);  // ↳ Units liefert die Summe für Lines
    public int NextBuyer=>Lines[0].Person;  // ↳ NextBuyer liefert Lines[0].Person
}  // ↳ Ende von Freight
public sealed partial class Valley  // ↳ Definiert die Klasse Valley
{  // ↳ Beginn von Valley
    public const int Village=-1;  // ↳ Initialisiert Village mit -1
    public Freight? Trip=>S.Flow?.Trip;  // ↳ Trip liefert S.Flow?.Trip
    Freight? confirmedFreight;  // ↳ Bewahrt den letzten gültigen Ladungsstand nur während der Sitzung auf.
    TaskOrder? freightOrder;  // ↳ Der einzelne, unveränderliche Auftrag verbindet die Ladung mit dem tatsächlichen Handgriff.
    void RememberFreight(){  // ↳ Nur nach Versand, Laden oder einem wirklichen Wechsel der Fahrt aktualisieren.
        confirmedFreight=Trip is {Lines.Count:>0 and <=BarrowLimit} f?new Freight{  // ↳ Auch Kühlfahrten und Rückwege tragen eine konkrete Restmenge.
            Source=f.Source,Target=f.Target,Actor=f.Actor,Sheet=f.Sheet,Loaded=f.Loaded,Returning=f.Returning,  // ↳ Das Abholen am Haus ist noch keine Übergabe beim Kunden.
            Lines=[..f.Lines]}:null;  // ↳ Die einzelnen Posten sind unveränderlich, die Liste bleibt getrennt.
        freightOrder=confirmedFreight is {Actor:0 or 1} cargo&&cargo.Actor<S.People.Count?S.People[cargo.Actor].Jobs.FirstOrDefault():null;  // ↳ Alte Höfe übernehmen den vom Ladeprüfer kontrollierten Auftrag.
    }  // ↳ Ende der Zusage für den laufenden Schritt.
    bool MatchesSeedLines(List<ParcelLine> lines){  // ↳ Gleiche Preise unterscheiden zwei Züchtungen mit gleichem Geschmack nicht.
        if(lines.Count==0)return false;  // ↳ Eine leere Ladung ist keine offene Fahrt.
        if(lines[0].SeedLine==null)return lines.All(p=>p.SeedLine==null);  // ↳ Ältere Fahrten haben durchgängig keinen Sortenbeleg.
        foreach(var part in lines){  // ↳ Prüft die Restladung auch nach einer Teilübergabe.
            if(part.SeedLine is not int line||FindLot(part.Lot) is not {} lot||lot.Line!=line)return false;  // ↳ Fehlende und vertauschte Linien sperren den gesamten nächsten Schritt.
        }
        return true;
    }
    internal bool FreightIntact=>confirmedFreight is {} saved?Trip is {} f&&  // ↳ Ohne Fahrt gibt es keinen zu vergleichenden Ladeschein.
        f.Source==saved.Source&&f.Target==saved.Target&&f.Actor==saved.Actor&&f.Sheet==saved.Sheet&&  // ↳ Niemand darf unterwegs die Strecke oder den zugehörigen Plan austauschen.
        saved.Actor is 0 or 1&&saved.Actor<S.People.Count&&S.People[saved.Actor].Jobs is [var job]&&job==freightOrder&&  // ↳ Auch Zustellort und Art der Übergabe müssen zum Versand passen.
        f.Loaded==saved.Loaded&&f.Returning==saved.Returning&&f.Lines!=null&&saved.Lines.SequenceEqual(f.Lines)&&MatchesSeedLines(saved.Lines):Trip==null;  // ↳ Prüft auch Empfänger, Chargen, Mengen und Einzelpreise.
    bool CheckFreightStep(){  // ↳ Bei einer Abweichung ausschließlich mit dem vorher bestätigten Auftrag aufräumen.
        if(FreightIntact)return true;  // ↳ Auf regulären Wegen bleiben Fortschritt und Ansprüche unverändert.
        var old=confirmedFreight;Ledger.Trip=old;  // ↳ Vor jedem Zugriff auf Empfänger oder Lager die ursprüngliche Restladung wieder einsetzen.
        if(old is {Returning:true}){  // ↳ Eine Heimfahrt kann niemals wieder zu einem Verkauf werden.
            var actor=S.People[old.Actor];  // ↳ Die ursprüngliche Person bleibt bis zur Einlagerung gebunden.
            if(actor.Jobs is [var step]&&step==freightOrder){RememberFreight();return true;}  // ↳ Unveränderte Rückarbeit läuft mit ihrem bisherigen Fortschritt weiter.
            actor.Jobs.Clear();actor.Jobs.Add(freightOrder!);actor.Road.Clear();actor.Work=0;  // ↳ Einen ausgetauschten Auftrag durch den gültigen Heimweg ersetzen.
            RememberFreight();Revision++;return false;  // ↳ Erst am richtigen Lagerort darf die Arbeit enden.
        }  // ↳ Ende der abgesicherten Heimfahrt.
        if(old!=null)StopFreight(old);  // ↳ Vor Beladung freigeben, danach nur die noch nicht übergebenen Stücke zurücktragen.
        Say("Ladeschein geändert. Die Fahrt wurde ohne weitere Zahlung gestoppt.",true);  // ↳ Keine stillschweigende Freigabe eines anderen Ziels.
        return false;  // ↳ Der schon entfernte Arbeitsschritt darf nicht ein zweites Mal abgeschlossen werden.
    }  // ↳ Ende der Prüfung vor dem Frachtwechsel.
    public static bool Shipping(string tool)=>tool is "packrun" or "unload" or "handout" or "recall";  // ↳ Shipping liefert tool is "packrun" or "unload" or "handout"…
    public Site AddressOf(int id)=>Residence(id);  // ↳ AddressOf liefert Residence(id)
    public int Demand(int id){  // ↳ Definiert Demand mit Rückgabetyp int
        if(id is <2 or >5)return 0;  // ↳ Liefert 0, falls id is <2 or >5
        int n=id-2;  // ↳ Initialisiert n mit id-2
        int target=3+(int)(Mix(S.Seed,F.Day*7+id)%3)+(ScarceDemand?1:0)-MemoryRestraint(id);  // ↳ Drei bis fünf Portionen am Tag, eine mehr bei Knappheit, eine weniger bei einem verärgerten Haushalt (BP-083.05).
        return Math.Max(0,Math.Min(CupboardSize-Pantry(id),target-(S.Flow?.Bought[n]??0)));  // ↳ Liefert den größeren Wert aus (0,Math.Min(CupboardSize-Pantry(id)…
    }  // ↳ Ende von Demand
    public bool Favorite(int id,string k)=>id switch{  // ↳ Favorite liefert den passenden Fall für id
        2=>Content.Buyers["inn"].Wants.Contains(k)||Fishery.IsFish(k)||k=="egg",  // ↳ Für 2 gilt Content.Buyers["inn"].Wants.Contains(k…
        3=>Content.Buyers["mill"].Wants.Contains(k)||k is "carrot" or "potato" or "chard",  // ↳ Für 3 gilt Content.Buyers["mill"].Wants.Contains(k…
        4=>Content.Buyers["cafe"].Wants.Contains(k)||k is "apple" or "berry" or "lavender",  // ↳ Für 4 gilt Content.Buyers["cafe"].Wants.Contains(k…
        5=>Content.Buyers["market"].Wants.Contains(k)||Content.Recipe(k),  // ↳ Für 5 gilt Content.Buyers["market"].Wants.Contains(k…
        _=>false  // ↳ Für _ gilt false
    };  // ↳ Ende von Favorite
    public const int DoorFavorite=18,DoorPlain=4;  // ↳ Grundaufschlag an der Haustür in Prozent für eine Lieblingsware und für jede andere Ware.
    public int DoorPremium(int id,string k)=>Math.Max(0,(Favorite(id,k)?DoorFavorite:DoorPlain)+TrustBonus(id)+Loyalty(id)+Seal(k)+Focus(k)+MemoryPoints(id,k));  // ↳ Aufschlag an der Haustür aus Vorliebe, Vertrauen, Kundenbuch, Schausiegel, Schwerpunkt und Erinnerungen (BP-083.05), nie unter dem Marktpreis.
    public int Uncommitted(Lot l){  // ↳ Definiert Uncommitted mit Rückgabetyp int
        if(l.HeldSince>0||Carried(l.Id)||CrewCarries(l.Id))return 0;  // ↳ Liefert 0, falls l.HeldSince>0||Carried(l.Id…
        int inUse=confirmedFreight?.Lines.Where(x=>x.Lot==l.Id).Sum(x=>x.N)??0;  // ↳ Eine beschädigte öffentliche Liste gibt reservierte Stücke nicht vorzeitig frei.
        return l.N-inUse-BoundStems(l.Id)-PromisedUnits(Player,l.Id)-PromisedUnits(Helper,l.Id)-TownUnits(l.Id);  // ↳ Verkauf und gleichzeitige Rückfahrt je Person genau einmal abziehen, dazu die Ware auf dem Weg ins Nachbardorf (BP-012.03).
    }  // ↳ Ende von Uncommitted
    public Lot? FindLot(int id)=>S.Lots.Find(l=>l.Id==id);  // ↳ FindLot liefert S.Lots.Find(l=>l.Id==id)
    decimal PriceAtDoor(Lot lot,int buyer,int extra,int n){  // ↳ Definiert PriceAtDoor mit Rückgabetyp decimal
        // Household premium and the taste of an own line form one factor, rounded once per piece.
        decimal total=0;int share=100+DoorPremium(buyer,lot.K)+TastePercent(lot);  // ↳ Initialisiert total mit 0
        for(int i=0;i<n;i++)  // ↳ Wiederholt den Schritt, solange i<n
            total+=Euro.Round(Game.Price(lot.K,lot.Q,extra+i)*share/100m);  // ↳ Ergänzt total um Euro.Round(Game.Price(lot.K…
        return total;  // ↳ Liefert total
    }  // ↳ Ende von PriceAtDoor
    // Declining marginal price uses the actual delivery order. Each stop
    // charges exactly one wallet and never runs a second stock allocation.
    List<ParcelLine> Reprice(List<ParcelLine> source,IEnumerable<int> order){  // ↳ Definiert Reprice mit Rückgabetyp List<ParcelLine>
        var result=new List<ParcelLine>();  // ↳ Initialisiert result mit ein neues Objekt vom Typ List<ParcelLine>
        Dictionary<string,int> sold=[];  // ↳ Initialisiert sold mit []
        foreach(int id in order){  // ↳ Verarbeitet jedes id aus order
            foreach(var x in source.Where(x=>x.Person==id)){  // ↳ Verarbeitet jedes x aus source.Where(x=>x.Person==id)
                var lot=FindLot(x.Lot)!;  // ↳ Initialisiert lot mit FindLot(x.Lot)!
                int offset=sold.GetValueOrDefault(lot.K);  // ↳ Initialisiert offset mit sold.GetValueOrDefault(lot.K)
                result.Add(x with{Value=PriceAtDoor(lot,id,offset,x.N)});  // ↳ Ergänzt x with{Value=PriceAtDoor(lot,id… in result
                sold[lot.K]=offset+x.N;  // ↳ Setzt sold[lot.K] auf offset+x.N
            }  // ↳ Ende von Schleife über source.Where(x=>x.Person==id…
        }  // ↳ Ende von Schleife über order
        return result;  // ↳ Liefert result
    }  // ↳ Ende von Reprice
    static IEnumerable<int[]> Permute(int[] source){  // ↳ Definiert Permute mit Rückgabetyp IEnumerable<int[]>
        if(source.Length<=1){yield return source;yield break;}  // ↳ Führt den Zweig aus, wenn source.Length<=1
        foreach(int id in source)  // ↳ Verarbeitet jedes id aus source
            foreach(var rest in Permute(source.Where(x=>x!=id).ToArray()))yield return [id,..rest];  // ↳ Verarbeitet jedes rest aus Permute(source.Where(x=>x!=id).ToArray())
    }  // ↳ Ende von Permute
    internal FreightLeg Drive(Cell from,Cell to,int site,int person,double handling){  // ↳ Definiert Drive mit Rückgabetyp FreightLeg
        var path=Map.Find(from,to)??throw new InvalidOperationException("Weg unterbrochen.");  // ↳ Initialisiert path mit Map.Find(from,to) oder ersatzweise throw new InvalidOpe…
        double metres=0,time=handling;  // ↳ Legt metres, time vom Typ double an
        foreach(var p in path){metres+=Map.Distance(from,p);time+=Map.Cost(from,p);from=p;}  // ↳ Verarbeitet jedes p aus path
        return new(site,person,path,metres,time*ClockRate);  // ↳ Liefert eine neue Instanz mit (site,person,path,metres,time*ClockRate)
    }  // ↳ Ende von Drive
    double MeetingTime(int id){  // ↳ Definiert MeetingTime mit Rückgabetyp double
        var a=S.People[id];var b=Residence(id);  // ↳ Initialisiert a mit S.People[id]
        var at=a.Next??a.At;  // ↳ Initialisiert at mit a.Next oder ersatzweise a.At
        return Drive(at,Counter(b),b.Id,id,a.Next.HasValue?(1-a.Alpha)*Map.Cost(a.At,at):0).Minutes;  // ↳ Liefert Drive(at,Counter(b),b.Id,id,a.Next…
    }  // ↳ Ende von MeetingTime
    // Reused only within one paused comparison of door subsets. Nothing
    // survives a quote, so changes to roads and people cannot become stale.
    sealed class QuoteRoutes {  // ↳ Definiert die Klasse QuoteRoutes
        public FreightLeg? Pickup;  // ↳ Legt Pickup vom Typ FreightLeg? an
        public readonly Dictionary<int,double> Meetings=[];  // ↳ Initialisiert Meetings mit []
        public readonly Dictionary<(Cell,int),FreightLeg> Paths=[];  // ↳ Initialisiert Paths mit []
    }  // ↳ Ende von QuoteRoutes
    public string FreightDealNote(Manifest plan)=>plan.CanStart&&plan.Options.Source==0?  // ↳ Nur ein möglicher Abgang aus dem Haus berührt die Abholung.
        StockDealNote(plan.Lines.SelectMany(l=>Enumerable.Repeat(l.Lot,l.N))):"";  // ↳ Für jede Einheit der Fahrt zählt die tatsächlich zugeordnete Charge.
    public string StockDealNote(IEnumerable<int> units)=>StockDealRisk(units,false,out _).Warning;  // ↳ Küche und Dorfrunde benötigen nur den ersten schlechter gedeckten Abend.
    public (int Stock,int After,string Warning,int Reduced) TradeDealRisk(Trade offer,bool shorten=true)=>  // ↳ Nur für die erste Anzeige wird zusätzlich die größte sichere Teilmenge gesucht.
        StockDealRisk(offer.Load?.Copy()??[],shorten,out _);  // ↳ Bei der Freigabe genügt die erneute Prüfung der tatsächlichen Ladung.
    public TradeLoss? SaleLoss(Trade offer)=>CargoLoss(offer.Load?.Copy()??[]);  // ↳ Der genaue Abholbedarf liegt vor der Freigabe unabhängig vom gewählten Käufer fest.
    public TradeLoss? CargoLoss(IEnumerable<int> units){  // ↳ Auch bei einer gemischten Ladung die schon vorhandene Berechnung nutzen.
        StockDealRisk(units,false,out var affected);return affected;  // ↳ Keine eigene Zweitrechnung und kein Textvergleich für die Zuordnung.
    }  // ↳ Ende der fachlichen Zuordnung.
    (int Stock,int After,string Warning,int Reduced) StockDealRisk(IEnumerable<int> units,bool shorten,out TradeLoss? affected){  // ↳ Nur auf ausdrücklichen Wunsch eine kleinere Ladung suchen.
        affected=null;  // ↳ Kein Nachteil, wenn die Lagerdeckung an allen Abenden gleich gut bleibt.
        if(Deal==null||!DealIntact)return (0,0,"",0);  // ↳ Verträge nur bei gültigen Zusagen gegen die Ladung prüfen.
        var cargo=units.ToArray();  // ↳ Reihenfolge der angebotenen Teilmengen erhalten.
        var keys=cargo.Select(id=>FindLot(id)?.K).ToHashSet();  // ↳ Auch gemischte Touren können mehr als einen Abnehmer betreffen.
        var contracts=Contracts.Where(d=>keys.Contains(d.K)).ToArray();  // ↳ Die früheste betroffene Abholung bestimmt die erste Lagerzeile.
        if(contracts.Length==0){int free=DealStock(Deal.K,Deal.Grade);return (free,free,"",0);}  // ↳ Andere Ware bleibt frei.
        var lots=S.Lots.Where(l=>keys.Contains(l.K)).OrderBy(l=>l.Id).Select(l=>(l.Id,l.K,l.Until,l.Q,Free:FreeForSale(l))).Where(l=>l.Free>0).ToArray();  // ↳ Jede freie Charge nur einmal auslesen.
        DealWeek[] Projection(int count){  // ↳ Vergleicht alle betroffenen Abende vor und nach dieser tatsächlichen Entnahme.
            var taken=cargo.Take(count).GroupBy(id=>id).ToDictionary(g=>g.Key,g=>g.Count());  // ↳ Zählt auch mehrere Stücke derselben Charge richtig.
            return contracts.SelectMany(d=>DealSchedule(d.Next,d.Units,d.Grade,lots.Where(l=>l.K==d.K).Select(l=>new DealSupply(F.Day,l.Until,l.Q,  // ↳ Nur bis zur Abholung haltbare Ware der passenden Kultur zählt.
                Math.Max(0,l.Free-taken.GetValueOrDefault(l.Id)))),d.OpenSchedule,d.Done+d.Missed,d.AllowPartial,contracts.Where(o=>o!=d&&o.K==d.K))).OrderBy(w=>w.Day).ToArray();  // ↳ Frühere Vertragsentnahmen stehen später nicht noch einmal zur Verfügung.
        }  // ↳ Ende der gemeinsamen Fristprüfung.
        var before=Projection(0);var after=Projection(cargo.Length);  // ↳ Der Vergleich verwendet keine ungesicherte Ernte.
        int stock=before[0].Evening.Stock,remaining=after[0].Evening.Stock;  // ↳ Die nächste Fälligkeit bleibt von der ersten zusätzlichen Lücke unterscheidbar.
        for(int i=0;i<before.Length;i++){  // ↳ Prüft alle noch offenen Abende in ihrer Reihenfolge.
            int lost=after[i].Evening.Missing-before[i].Evening.Missing;  // ↳ Nur die zusätzliche Fehlmenge gehört zum Verkauf.
            if(lost<=0)continue;  // ↳ Eine bestehende Lücke ist kein neuer Verlust.
            int day=before[i].Day;var order=contracts.Single(d=>PickupDays(d).Contains(day));  // ↳ Pro Hofabend ist genau eine unterschriebene Abholung zulässig.
            var prior=before[i].Evening;var next=after[i].Evening;  // ↳ Nur die Abendzahlen verwenden, keine kumulierte Lücke als Ausfall werten.
            affected=new(order,day,prior.Stock,next.Stock,next.Missing,lost,prior.ExpectedPickup,next.ExpectedPickup);  // ↳ Der spätere Vertrag und seine Teilgrenze können vom ersten abweichen.
            int safe=0;  // ↳ Ohne passende Teilmenge entfällt die Schaltfläche.
            if(shorten)for(int n=cargo.Length-1;n>0;n--){  // ↳ Sucht absteigend die größte kleinere Menge auf derselben Entnahmereihenfolge.
                var trial=Projection(n);  // ↳ Rechnet jeden Versuch aus dem unberührten Vorrat.
                if(trial.Where((w,j)=>w.Evening.Missing>before[j].Evening.Missing).Any())continue;  // ↳ Die Kürzung darf keinen anderen Abend verschlechtern.
                safe=n;break;  // ↳ Das Ergebnis ist nur ein Vorschlag.
            }  // ↳ Ende der Teilmengensuche.
            return (stock,remaining,$"Vertrag Tag {before[i].Day} · Lager −{lost}",safe);  // ↳ Nennt den ersten betroffenen Abend und den zusätzlichen Fehlbetrag in Stück.
        }  // ↳ Ende der Fristprüfung.
        return (stock,remaining,"",0);  // ↳ Kein Abend verliert Deckung durch die ausgewählten Stücke.
    }  // ↳ Ende der unverbindlichen Vorratsprüfung.
    public Manifest PlanFreight(Shipment options)=>QuoteFreight(options,null);  // ↳ PlanFreight liefert QuoteFreight(options,null)
    Manifest QuoteFreight(Shipment options,QuoteRoutes? shared){  // ↳ Definiert QuoteFreight mit Rückgabetyp Manifest
        Manifest Fail(string why)=>Blocked(why,FreightBlock.Selection);  // ↳ Definiert die lokale Funktion Fail
        Manifest Blocked(string why,FreightBlock block)=>new(options,[],[],why){Block=block};  // ↳ Definiert die lokale Funktion Blocked
        var (source,target,limit,staff,focus,mask,high,fast)=options;  // ↳ Setzt var (source,target,limit,staff… auf options
        var worker=staff?Helper:Player;  // ↳ Initialisiert worker mit je nach staff entweder Helper oder Player
        if(Trip!=null)return Blocked("Es ist bereits eine Lieferung unterwegs.",FreightBlock.Work);  // ↳ Liefert Blocked("Es ist bereits eine Lieferung…, falls Trip!=null
        if(Selling||Resting||S.Earth!=null||Player.Dispatch!=null||Helper.Dispatch!=null)return Blocked("Warte, bis Verkauf oder Arbeit beendet ist.",FreightBlock.Work);  // ↳ Liefert Blocked("Warte, bis Verkauf oder Arbeit…, falls Selling||Resting||S.Earth!=null||Player…
        if(worker.Next!=null||worker.Jobs.Count!=0)return Blocked($"{worker.Name} ist noch beschäftigt.",FreightBlock.Work);  // ↳ Liefert Blocked($"{worker.Name} ist noch…, falls worker.Next!=null||worker.Jobs.Count!=0
        if(staff&&(!Shift||S.Trips>=4))return Blocked("Mira braucht eine freie Fahrt in ihrer Schicht.",FreightBlock.Work);  // ↳ Liefert Blocked("Mira braucht eine freie Fahrt in…, falls staff&&(!Shift||S.Trips>=4)
        if(limit<1||limit>TransportLimit(staff)||mask is <0 or >15||focus<0)return Fail("Menge oder Auswahl prüfen.");  // ↳ Liefert Fail("Menge oder Auswahl prüfen."), falls limit<1||limit>TransportLimit(staff…
        if(Depot(source) is not {} start||source==target||target!=Village&&Depot(target)==null)  // ↳ Liefert Fail("Wähle zwei verschiedene Lager oder…, falls Depot(source) is not {} start||source=…
            return Fail("Wähle zwei verschiedene Lager oder die Dorfrunde.");  // ↳ Liefert Fail("Wähle zwei verschiedene Lager oder…
        bool sale=target==Village;  // ↳ Initialisiert sale mit target==Village
        if(sale&&mask==0)return Blocked("Wähle einen oder mehrere Haushalte.",FreightBlock.Households);  // ↳ Liefert Blocked("Wähle einen oder mehrere…, falls sale&&mask==0
        if(!sale&&target!=0){  // ↳ Führt den Zweig aus, wenn !sale&&target!=0
            if(Cold(target)==null)return Fail("Eine Kühlzelle im Schuppen wird benötigt.");  // ↳ Liefert Fail("Eine Kühlzelle im Schuppen wird…, falls Cold(target)==null
            limit=Math.Min(limit,RackCapacity(target)-Stored(target));  // ↳ Setzt limit auf den kleineren Wert aus (limit,RackCapacity(target)-Stored(target)…
            if(limit<=0)return Blocked("Kein Platz mehr in dieser Kühlzelle.",FreightBlock.Full);  // ↳ Liefert Blocked("Kein Platz mehr in dieser…, falls limit<=0
        }  // ↳ Ende von Bedingung !sale&&target!=0
        var available=S.Lots.Where(l=>l.Store==source&&l.Until>=F.Day&&(focus==0||focus==l.Id)&&Uncommitted(l)>0&&  // ↳ Prüft bei Vorschau und Bestätigung auch die aktuelle Haltbarkeit.
            !IngredientHeld(l.K,l.Q)&&(sale||target==0||Chillable(l)));  // ↳ Ergänzt die Argumente von S.Lots.Where
        var choices=(high?available.OrderByDescending(l=>Game.Price(l.K,l.Q)).ThenBy(l=>l.Until):  // ↳ Initialisiert choices mit (high?available.OrderByDescending(l=>Game…
            available.OrderBy(l=>l.Until).ThenByDescending(l=>Game.Price(l.K,l.Q))).ThenBy(l=>l.Id);  // ↳ Ruft ThenByDescending mit l=>Game.Price(l.K,l.Q) auf
        var selected=new List<ParcelLine>();  // ↳ Initialisiert selected mit ein neues Objekt vom Typ List<ParcelLine>
        var wallets=Buyers.ToDictionary(p=>p.Id,p=>p.Wallet);  // ↳ Initialisiert wallets mit Buyers.ToDictionary(p=>p.Id,p=>p.Wallet)
        var left=Buyers.ToDictionary(p=>p.Id,p=>(mask&(1<<(p.Id-2)))==0?0:Demand(p.Id));  // ↳ Initialisiert left mit Buyers.ToDictionary(p=>p.Id,p=>(mask&(1<<…
        int need=left.Values.Sum(),free=0;  // ↳ Nur die ausgewählten Haushalte zählen zum offenen Bedarf.
        Dictionary<string,int> counts=[];  // ↳ Initialisiert counts mit []
        foreach(var lot in choices){  // ↳ Verarbeitet jedes lot aus choices
            int ready=Uncommitted(lot);  // ↳ Zählt je Charge nur die ungebundene Menge der aktuellen Auswahl.
            free+=ready;  // ↳ Behält für eine nicht volle Dorfrunde den Bestand vor der geplanten Fahrt.
            if(sale&&need==0)continue;  // ↳ Nach gedecktem Bedarf nur noch die übrige freie Ware mitzählen.
            int remaining=Math.Min(limit,ready);  // ↳ Die Ladung bleibt durch die gewählte Menge begrenzt.
            if(!sale){  // ↳ Führt den Zweig aus, wenn !sale
                selected.Add(new(lot.Id,remaining,0,0){SeedLine=lot.Line});limit-=remaining;  // ↳ Bewahrt die Sorte auch auf dem Weg in die Kühlzelle.  // ↳ Ergänzt new(lot.Id,remaining,0,0) in selected
            }else{  // ↳ Ende von Bedingung !sale
                int offset=counts.GetValueOrDefault(lot.K);  // ↳ Initialisiert offset mit counts.GetValueOrDefault(lot.K)
                foreach(int id in left.Keys.OrderByDescending(i=>DoorPremium(i,lot.K)).ThenByDescending(i=>left[i]).ThenBy(i=>i).ToArray()){  // ↳ Verarbeitet jedes id aus left.Keys.OrderByDescending(i=>DoorPremium…
                    int amount=Math.Min(remaining,left[id]);  // ↳ Initialisiert amount mit den kleineren Wert aus (remaining,left[id])
                    while(amount>0&&PriceAtDoor(lot,id,offset,amount)>wallets[id])amount--;  // ↳ Wiederholt den Block, solange amount>0&&PriceAtDoor(lot,id,offset,amount…
                    if(amount<=0)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls amount<=0
                    decimal value=PriceAtDoor(lot,id,offset,amount);  // ↳ Initialisiert value mit PriceAtDoor(lot,id,offset,amount)
                    selected.Add(new(lot.Id,amount,id,value){SeedLine=lot.Line});  // ↳ Bindet jedes Angebot an die tatsächlich ausgewählte Ernte.  // ↳ Ergänzt new(lot.Id,amount,id,value) in selected
                    wallets[id]-=value;left[id]-=amount;need-=amount;offset+=amount;limit-=amount;remaining-=amount;  // ↳ Mindert Bedarf, Etat und freie Plätze mit derselben geplanten Menge.
                    if(remaining==0)break;  // ↳ Verlässt den aktuellen Fall oder die Schleife, falls remaining==0
                }  // ↳ Ende von Schleife über left.Keys.OrderByDescending…
                counts[lot.K]=offset;  // ↳ Setzt counts[lot.K] auf offset
            }  // ↳ Ende von Alternativzweig
            if(limit==0)break;  // ↳ Bei erreichter Wunschmenge ist keine Erklärung für eine Teilladung nötig.
        }  // ↳ Ende von Schleife über choices
        if(selected.Count==0){  // ↳ Führt den Zweig aus, wenn selected.Count==0
            var issue=LoadingIssue(options,need);  // ↳ Ermittelt die Ursache für eine vollständig leere Ladung.
            return Blocked(issue.Message,issue.Block);  // ↳ Liefert Blocked(issue.Message,issue.Block)
        }  // ↳ Ende von Bedingung selected.Count==0
        var pickup=shared?.Pickup??Drive(worker.At,start.Door,start.Id,0,Duration("packrun"));  // ↳ Initialisiert pickup mit shared?.Pickup oder ersatzweise Drive(worker.At…
        if(shared!=null)shared.Pickup=pickup;  // ↳ Setzt shared.Pickup auf pickup, falls shared!=null
        if(!sale){  // ↳ Führt den Zweig aus, wenn !sale
            var end=Depot(target)!;  // ↳ Initialisiert end mit Depot(target)!
            return new(options,selected,[pickup,Drive(start.Door,end.Door,end.Id,0,Duration("unload"))],"");  // ↳ Liefert eine neue Instanz mit (options,selected,[pickup,Drive(start.Door…
        }  // ↳ Ende von Bedingung !sale
        int[] people=selected.Select(q=>q.Person).Distinct().ToArray();  // ↳ Initialisiert people mit ein Array aus selected.Select(q=>q.Person).Distinct()
        var meetings=shared?.Meetings??new Dictionary<int,double>();  // ↳ Initialisiert meetings mit shared?.Meetings oder ersatzweise new Dictionary<int…
        foreach(int id in people)if(!meetings.ContainsKey(id))meetings.Add(id,MeetingTime(id));  // ↳ Verarbeitet jedes id aus people
        var paths=shared?.Paths??new Dictionary<(Cell,int),FreightLeg>();  // ↳ Initialisiert paths mit shared?.Paths oder ersatzweise new Dictionary<(Cell…
        Manifest? best=null;  // ↳ Initialisiert best mit null
        foreach(var order in Permute(people)){  // ↳ Verarbeitet jedes order aus Permute(people)
            var cargo=Reprice(selected,order);  // ↳ Initialisiert cargo mit Reprice(selected,order)
            if(order.Any(id=>cargo.Where(l=>l.Person==id).Sum(l=>l.Value)>S.People[id].Wallet))continue;  // ↳ Wechselt zum nächsten Durchlauf, falls order.Any(id=>cargo.Where(l=>l.Person=…
            List<FreightLeg> legs=[pickup];  // ↳ Initialisiert legs mit [pickup]
            var here=start.Door;  // ↳ Initialisiert here mit start.Door
            double minutes=pickup.Minutes;  // ↳ Initialisiert minutes mit pickup.Minutes
            foreach(int id in order){  // ↳ Verarbeitet jedes id aus order
                var site=Residence(id);  // ↳ Initialisiert site mit Residence(id)
                if(!paths.TryGetValue((here,id),out var leg))  // ↳ Setzt paths[(here,id)] auf leg=Drive(here,site.Door,site.Id,id,0), falls !paths.TryGetValue((here,id),out var leg…
                    paths[(here,id)]=leg=Drive(here,site.Door,site.Id,id,0);  // ↳ Setzt paths[(here,id)] auf leg=Drive(here,site.Door,site.Id,id,0)
                double elapsed=Math.Max(leg.Minutes,meetings[id]-minutes)+Duration("handout")*ClockRate;  // ↳ Initialisiert elapsed mit Math.Max(leg.Minutes,meetings[id]-minutes)…
                minutes+=elapsed;legs.Add(leg with{Minutes=elapsed});here=site.Door;  // ↳ Ergänzt minutes um elapsed
            }  // ↳ Ende von Schleife über order
            var plan=new Manifest(options,cargo,legs,"");  // ↳ Initialisiert plan mit ein neues Objekt vom Typ Manifest
            if(best==null||fast&&plan.Minutes<best.Minutes-1e-8||!fast&&plan.Value>best.Value)best=plan;  // ↳ Setzt best auf plan, falls best==null||fast&&plan.Minutes<best…
        }  // ↳ Ende von Schleife über Permute(people)
        if(best==null)return Blocked("Das Budget reicht für diese Zusammenstellung nicht.",FreightBlock.Budget);  // ↳ Liefert Blocked("Das Budget reicht für diese…, falls best==null
        if(F.Minutes+best.Budget>=1440-1e-8)return best with{Block=FreightBlock.Late,Reason="Die Zusagen gelten bis Mitternacht. Versuche eine kürzere Runde."};  // ↳ Liefert eine Kopie von best mit angepassten Werten, falls F.Minutes+best.Budget>=1440-1e-8
        if(limit>0&&free>best.Count){  // ↳ Weder geringe Verfügbarkeit noch eine kleine Wunschmenge sind fehlende Kaufkraft.
            var cause=need==0?FreightBlock.Demand:FreightBlock.Budget;  // ↳ Bei offenem Bedarf scheiterte die Zuteilung weiterer freier Ware am Preis.
            return best with{Remainder=new(free-best.Count,cause)};  // ↳ Der Hinweis ändert weder die Ladung noch die Freigabe.
        }  // ↳ Ende der Teilladungsprüfung.
        return best;  // ↳ Liefert best
    }  // ↳ Ende von QuoteFreight
    public Result Send(Manifest expected){  // ↳ Definiert Send mit Rückgabetyp Result
        if(confirmedFreight!=null)return No("Es ist bereits eine Lieferung unterwegs.");  // ↳ Eine zweite Eingabe darf auch eine beschädigte aktive Zusage nicht überschreiben.
        var plan=PlanFreight(expected.Options);  // ↳ Initialisiert plan mit PlanFreight(expected.Options)
        if(!plan.CanStart)return No(plan.Reason);  // ↳ Ruft No mit plan.Reason auf, falls !plan.CanStart
        if(!expected.CanStart||!expected.Lines.SequenceEqual(plan.Lines)||expected.Minutes!=plan.Minutes||  // ↳ Meldet die Ablehnung „Der Lieferplan hat sich geändert. Vorschau erneut prüfen.“, falls !expected.CanStart||!expected.Lines…
            expected.Metres!=plan.Metres||expected.Legs.Count!=plan.Legs.Count||!plan.Legs.Zip(expected.Legs).All(x=>  // ↳ Verknüpft die Teilausdrücke mit !=
                x.First.Site==x.Second.Site&&x.First.Path.SequenceEqual(x.Second.Path)))  // ↳ Verknüpft die Teilausdrücke mit &&
            return No("Der Lieferplan hat sich geändert. Vorschau erneut prüfen.");  // ↳ Meldet die Ablehnung „Der Lieferplan hat sich geändert. Vorschau erneut prüfen.“
        var c=plan.Options;  // ↳ Initialisiert c mit plan.Options
        var f=new Freight{Source=c.Source,Target=c.Target,Lines=plan.Lines,Actor=c.Staff?1:0};  // ↳ Initialisiert f mit ein neues Objekt vom Typ Freight
        Ledger.Trip=f;  // ↳ Setzt Ledger.Trip auf f
        var courier=S.People[f.Actor];  // ↳ Initialisiert courier mit S.People[f.Actor]
        foreach(int id in f.Lines.Select(x=>x.Person).Where(i=>i>0).Distinct()){  // ↳ Verarbeitet jedes id aus f.Lines.Select(x=>x.Person).Where(i=>i>0)…
            var a=S.People[id];var dest=Residence(id);  // ↳ Initialisiert a mit S.People[id]
            ArrangeHandover(a,new("meet",Counter(dest),dest.Id));  // ↳ Ruft ArrangeHandover auf
        }  // ↳ Ende von Schleife über f.Lines.Select(x=>x.Person)…
        if(c.Staff)S.Trips++;  // ↳ Erhöht S.Trips um eins, falls c.Staff
        courier.Jobs.Add(FreightJob(f));RememberFreight();Revision++;  // ↳ Erst zusammen mit dem Abholauftrag ist die Zusage vollständig.
        return Yes($"{courier.Name} holt {f.Units} Stück ab   ·   {plan.Metres:0.0} m");  // ↳ Ruft Yes auf
    }  // ↳ Ende von Send
    TaskOrder FreightJob(Freight f){  // ↳ Definiert FreightJob mit Rückgabetyp TaskOrder
        bool sale=f.Loaded&&!f.Returning&&f.Target==Village;  // ↳ Initialisiert sale mit f.Loaded&&!f.Returning&&f.Target==Village
        int buyer=sale?f.NextBuyer:0;  // ↳ Initialisiert buyer mit je nach sale entweder f.NextBuyer oder 0
        Site end=sale?Residence(buyer):Depot(!f.Loaded||f.Returning?f.Source:f.Target)!;  // ↳ Initialisiert end mit je nach sale entweder Residence(buyer) oder Depot(!f…
        string tool=!f.Loaded?"packrun":f.Returning?"recall":sale?"handout":"unload";  // ↳ Initialisiert tool mit je nach !f.Loaded entweder "packrun" oder f.Returning?"reca…
        string k=FindLot(f.Lines[0].Lot)!.K;  // ↳ Initialisiert k mit FindLot(f.Lines[0].Lot)!.K
        return new(tool,end.Door,end.Id,k,Units:f.Units,Buyer:buyer);  // ↳ Liefert eine neue Instanz mit (tool,end.Door,end.Id,k,Units:f.Units…
    }  // ↳ Ende von FreightJob
    void ReleaseVisit(int id){  // ↳ Definiert die Aktion ReleaseVisit
        var a=S.People[id];a.Jobs.Clear();a.Road.Clear();a.Rest=.5;  // ↳ Initialisiert a mit S.People[id]
    }  // ↳ Ende von ReleaseVisit
    void StopFreight(Freight f){  // ↳ Definiert die Aktion StopFreight
        if(f.Returning)return;  // ↳ Wiederholtes Stoppen lässt Weg und begonnene Einlagerung der Rückladung unverändert.
        var a=S.People[f.Actor];  // ↳ Initialisiert a mit S.People[f.Actor]
        if(f.Target==Village)  // ↳ Nur beim ersten Abbruch noch offene Dorfbesuche freigeben.
            foreach(int buyer in f.Lines.Select(x=>x.Person).Distinct())ReleaseVisit(buyer);  // ↳ Verarbeitet jedes buyer aus f.Lines.Select(x=>x.Person).Distinct()
        a.Work=0;a.Road.Clear();a.Jobs.Clear();  // ↳ Setzt a.Work auf 0
        if(!f.Loaded){  // ↳ Führt den Zweig aus, wenn !f.Loaded
            if(f.Actor==1&&Shift)S.Trips--;  // ↳ Verringert S.Trips um eins, falls f.Actor==1&&Shift
            Ledger.Trip=null;  // ↳ Setzt Ledger.Trip auf null
        }else{  // ↳ Ende von Bedingung !f.Loaded
            f.Returning=true;  // ↳ Setzt f.Returning auf true
            a.Jobs.Add(FreightJob(f));  // ↳ Ergänzt FreightJob(f) in a.Jobs
        }  // ↳ Ende von Alternativzweig
        Revision++;  // ↳ Erhöht Revision um eins
        RememberFreight();  // ↳ Entweder ist die Ware frei oder die bestätigte Heimfahrt hält sie weiter gebunden.
    }  // ↳ Ende von StopFreight
    void TransferCargo(Freight f){  // ↳ Definiert die Aktion TransferCargo
        foreach(var x in f.Lines){  // ↳ Verarbeitet jedes x aus f.Lines
            int index=S.Lots.FindIndex(l=>l.Id==x.Lot);  // ↳ Initialisiert index mit S.Lots.FindIndex(l=>l.Id==x.Lot)
            var lot=S.Lots[index];  // ↳ Initialisiert lot mit S.Lots[index]
            if(lot.N==x.N)S.Lots[index]=lot with{Store=f.Target};  // ↳ Setzt S.Lots[index] auf eine Kopie von lot mit angepassten Werten, falls lot.N==x.N
            else{  // ↳ Führt den Alternativzweig aus
                S.Lots[index]=lot with{N=lot.N-x.N};  // ↳ Setzt S.Lots[index] auf eine Kopie von lot mit angepassten Werten
                S.Lots.Add(lot with{Id=F.Next++,Parent=lot.Origin,N=x.N,Store=f.Target});  // ↳ Ergänzt lot with{Id=F.Next++,Parent=lot… in S.Lots
            }  // ↳ Ende von Alternativzweig
        }  // ↳ Ende von Schleife über f.Lines
    }  // ↳ Ende von TransferCargo
    Result FreightStep(Agent a,TaskOrder job){  // ↳ Definiert FreightStep mit Rückgabetyp Result
        var f=Trip!;  // ↳ Initialisiert f mit Trip!
        if(!f.Loaded)f.Loaded=true;  // ↳ Setzt f.Loaded auf true, falls !f.Loaded
        else if(f.Returning){  // ↳ Sonst gilt die Bedingung f.Returning
            Ledger.Trip=null;  // ↳ Setzt Ledger.Trip auf null
            return Yes($"{f.Units} Stück zurück im {DepotName(f.Source)}.");  // ↳ Ruft Yes auf
        }else if(f.Target!=Village){  // ↳ Ende von Bedingung f.Returning
            Receipt("Umlagerung",Depot(f.Target)!.Id,0,f.Actor,0,f.Lines.Select(l=>(FindLot(l.Lot)!,l.N)));  // ↳ Ruft Receipt auf
            PostRoute(f,f.Units,0,true);  // ↳ Ruft PostRoute auf
            TransferCargo(f);Ledger.Trip=null;  // ↳ Ruft TransferCargo mit f auf
            return Yes($"{f.Units} Stück eingelagert   ·   {DepotName(f.Target)}");  // ↳ Ruft Yes auf
        }else{  // ↳ Ende von Bedingung f.Target!=Village
            var b=S.People[f.NextBuyer];  // ↳ Initialisiert b mit S.People[f.NextBuyer]
            var products=f.Lines.Where(l=>l.Person==b.Id).ToArray();  // ↳ Initialisiert products mit ein Array aus f.Lines.Where(l=>l.Person==b.Id)
            decimal due=products.Sum(x=>x.Value);  // ↳ Initialisiert due mit die Summe für products
            var items=products.Select(l=>(lot:FindLot(l.Lot)!,n:l.N)).ToList();  // ↳ Initialisiert items mit eine Liste aus products.Select(l=>(lot:FindLot(l.Lot)!…
            int count=items.Sum(p=>p.n);  // ↳ Initialisiert count mit die Summe für items
            if(b.Wallet<due||Demand(b.Id)<count||!Game.CanCreditSale(due,count)||  // ↳ Nach der Ladungsprüfung auch Bedarf und beide Gegenkonten unmittelbar vor der Übergabe prüfen.
                !items.GroupBy(p=>(p.lot.K,p.lot.Q)).All(g=>F.Stock(g.Key.K,g.Key.Q)>=g.Sum(p=>p.n))){  // ↳ Ergänzt die Bedingung b.Wallet<due||Demand(b.Id)<count||!Game…
                foreach(int id in f.Lines.Select(x=>x.Person).Distinct())ReleaseVisit(id);  // ↳ Verarbeitet jedes id aus f.Lines.Select(x=>x.Person).Distinct()
                f.Returning=true;a.Jobs.Add(FreightJob(f));  // ↳ Setzt f.Returning auf true
                return No("Übergabe nicht mehr möglich. Restladung geht zurück.");  // ↳ Meldet die Ablehnung „Übergabe nicht mehr möglich. Restladung geht zurück.“
            }  // ↳ Ende von Bedingung b.Wallet<due||Demand(b.Id…
            var voice=HandoverVoices(b.Id,products);  // ↳ Vor der Buchung: Stimmen zum Aufschlag jeder übergebenen Ware (BP-066.13).
            ReceiveFood(b.Id,items,false);  // ↳ Ruft ReceiveFood auf
            Receipt("Dorfrunde",job.Id,b.Id,f.Actor,due,items);  // ↳ Ruft Receipt auf
            foreach(var line in products){  // ↳ Verarbeitet jedes line aus products
                var l=FindLot(line.Lot)!;  // ↳ Initialisiert l mit FindLot(line.Lot)!
                Game.BookSale(l.K,l.Q,line.N,line.Value);  // ↳ Ruft Game.BookSale auf
                Consume(Enumerable.Repeat(l.Id,line.N).ToList());  // ↳ Ruft Consume auf
            }  // ↳ Ende von Schleife über products
            Spend(b,due);b.Visits++;b.Shopping=new(job.K,count);  // ↳ Ruft Spend auf
            Ledger.Bought[b.Id-2]+=count;  // ↳ Ergänzt Ledger.Bought[b.Id-2] um count
            ReleaseVisit(b.Id);  // ↳ Ruft ReleaseVisit mit b.Id auf
            f.Lines.RemoveAll(l=>l.Person==b.Id);  // ↳ Ruft f.Lines.RemoveAll mit l=>l.Person==b.Id auf
            PostRoute(f,count,due,f.Lines.Count==0);  // ↳ Ruft PostRoute auf
            if(AddressOf(b.Id).Kind=="inn")CountInnDays(items);  // ↳ Erst nach Warenabgang, Kasse, Haushalt und Tourbuchung die unveränderten Chargendaten auswerten.
            if(f.Lines.Count==0)Ledger.Trip=null;  // ↳ Setzt Ledger.Trip auf null, falls f.Lines.Count==0
            else a.Jobs.Add(FreightJob(f));  // ↳ Führt den Alternativzweig aus
            return Yes($"{b.Name}   ·   {count} Stück übergeben   ·   {Euro.Show(due,true)}{Quoted(voice)}");  // ↳ Meldet die Übergabe mit dem Satz zur teuersten Ware.
        }  // ↳ Ende von Alternativzweig
        a.Jobs.Add(FreightJob(f));  // ↳ Ergänzt FreightJob(f) in a.Jobs
        return Yes($"{f.Units} Stück geladen   ·   {DepotName(f.Source)}");  // ↳ Ruft Yes auf
    }  // ↳ Ende von FreightStep
    void FreightMidnight(){  // ↳ Definiert die Aktion FreightMidnight
        if(Trip is not {} f)return;  // ↳ Beendet den Aufruf, falls Trip is not {} f
        if(!f.Returning&&(f.Target==Village||f.Lines.Any(x=>FindLot(x.Lot)!.Until<=F.Day)))StopFreight(f);  // ↳ Ruft StopFreight mit f auf, falls !f.Returning&&(f.Target==Village||f…
        if(!f.Loaded)return;  // ↳ Beendet den Aufruf, falls !f.Loaded
        f.Lines.RemoveAll(x=>FindLot(x.Lot)!.Until<=F.Day);  // ↳ Ruft f.Lines.RemoveAll auf
        var a=S.People[f.Actor];  // ↳ Initialisiert a mit S.People[f.Actor]
        if(f.Lines.Count==0){a.Jobs.Clear();a.Road.Clear();a.Work=0;Ledger.Trip=null;}  // ↳ Führt den Zweig aus, wenn f.Lines.Count==0
        else a.Jobs[0]=FreightJob(f);  // ↳ Führt den Alternativzweig aus
        RememberFreight();  // ↳ Nur nach dem Tageswechsel noch haltbare Posten bleiben auf dem Rückweg reserviert.
    }  // ↳ Ende von FreightMidnight
}  // ↳ Ende von Valley
