using Bloom;  // ↳ Importiert Bloom
using Tal;  // ↳ Importiert Tal
using System.Diagnostics;  // ↳ Importiert System.Diagnostics
using System.Text.Json;  // ↳ Importiert System.Text.Json

public static partial class LogisticsTests  // ↳ Definiert die Klasse LogisticsTests
{  // ↳ Beginn von LogisticsTests
    internal static void WorldYears(int offset,int count,int years){  // ↳ Nur die bereits simulierten Wirtschaftskreisläufe des Dorfes gemeinsam prüfen.
        if(offset<0||count<1||offset>int.MaxValue-count||years is <1 or >100)throw new ArgumentOutOfRangeException();  // ↳ Den kurzen Probelauf ebenso zulassen wie 50 bis 100 Jahre.
        for(int index=offset;index<offset+count;index++){  // ↳ Höfe und Vergleichszweige stets nacheinander ausführen.
            var states=new Queue<string>();  // ↳ Je Speicherpunkt nur den Vergleichswert behalten, keine wachsende Sammlung ganzer Höfe.
            Matrix(index,1,years,true,new WorldSeries(states,false));  // ↳ Zuerst alle Aufträge ohne Wiederherstellung abarbeiten.
            int points=states.Count;  // ↳ Anfangszustand und laufende Sicherungen zählen.
            Matrix(index,1,years,true,new WorldSeries(states,true));  // ↳ Den eigenen Zufallsgenerator mit demselben Startwert neu anlegen.
            Check(states.Count==0&&points>=1+8*years,"Weltvergleich unvollständig");  // ↳ Auch ein ausgefallener letzter Speicherpunkt muss auffallen.
            Console.WriteLine(JsonSerializer.Serialize(new{marker="OK WELTVERGLEICH · Hof, Fachmarkt, Haushalte und Nachbarlieferungen",index,years,days=56*years,loads=points-1}));  // ↳ Die Startkontrolle stellt noch keine Ladung dar.
        }  // ↳ Ende des unabhängigen Hofpaares.
    }  // ↳ Ende des Weltvergleichs.

    sealed class WorldSeries(Queue<string> states,bool replay){  // ↳ Kontrollsummen nur im Versuch führen, ohne den Spielstand zu erweitern.
        public bool Replay=>replay;  // ↳ Nur der zweite Zweig darf aus einem gespeicherten Stand fortfahren.
        readonly decimal[] opening=new decimal[4],local=new decimal[4],outside=new decimal[4],farm=new decimal[4],market=new decimal[4];  // ↳ Vier unabhängige Haushaltskonten über die 14 aufbewahrten Tage hinaus fortschreiben.
        readonly FarmPlan?[] pending=new FarmPlan?[NeighbourFarm.Count];  // ↳ Jeden Auftrag vom Morgen vor der Fälligkeit aufbewahren.
        readonly long[] units=new long[NeighbourFarm.Count];  // ↳ Nur tatsächlich fällige Erträge zum regionalen Zufluss zählen.
        readonly int[] loads=new int[NeighbourFarm.Count];  // ↳ Nachbarlieferungen sind keine Einkäufe der Haushalte.
        readonly decimal[] proceeds=new decimal[NeighbourFarm.Count];  // ↳ Nominelle Liefererlöse sind kein Kapital und kein Gewinn.
        readonly Dictionary<string,(decimal Income,int Sold,int Received)> racks=[];  // ↳ Eigene Fortschreibung aus bestätigten Zahlungen und angekündigten Lieferungen.
        readonly Dictionary<string,int> expected=[];  // ↳ Die am Vorabend für morgen angezeigten Liefermengen je Artikel festhalten.
        int playerPaths,helperPaths,deliveryDay;  // ↳ Zwischenstände auf aktiven Wegen getrennt von freien Wochenenden messen.
        int shoppingDays;  // ↳ Nur die bewusst durchgespielten Einkaufsfenster nennen.
        public void Start(Valley v){  // ↳ Das Testkapital und die vorbereiteten Bauten stammen aus der Logistikprobe.
            Yes(v.ConfigureMind("world",new(Assistance.Autonomous)));  // ↳ Die drei Nachbarbetriebe über ihre reguläre Saisonauswahl entscheiden lassen.
            Yes(v.ConfigureMind("economy",new(Assistance.Autonomous)));  // ↳ Tagesnachfrage ausschließlich vom Kern bestimmen lassen.
            Yes(v.SaveBasket([new("radish",1)]));  // ↳ Eine unbezahlte Einkaufsliste aktiviert die Fachmarktverwaltung.
            Check(v.Stock==0&&v.S.Retail is {Capital:RetailLedger.InitialCash,Shelves.Count:0}&&v.Neighbours.Count==0,"Anfangsbestände");  // ↳ Vor dem ersten Morgen weder Kundenumsatz noch Nachbarlieferung voraussetzen.
            foreach(var buyer in v.Buyers)opening[buyer.Id-2]=buyer.Wallet;  // ↳ Die tatsächlichen Startbeträge dieser Welt übernehmen.
            Match(v,ValleyStore.Encode(v));  // ↳ Bereits nach dem Aufbau dieselben Kassen, Anlagen und Freigaben verlangen.
        }  // ↳ Ende der Startkontrolle.
        public void Morning(Valley v,int day){  // ↳ Einmal pro Woche das erste Einkaufsfenster wirklich durchspielen.
            Check(v.F.Day==day+1&&v.F.Calendar==day&&v.F.Options.Length==14&&v.F.Year==1+day/56,"Kalender vor Tagesbeginn "+day);  // ↳ Ein früherer Zeitsprung darf nicht zum neuen Solltag werden.
            if(day%7!=2||day%17==0)return;  // ↳ Die in der Matrix vorgegebenen Fahrten bei Mitternacht unberührt lassen.
            Check(v.F.Minutes<Valley.VillageShoppingTimes[0],"Einkaufsfenster schon vorbei");  // ↳ Ein bloßer Zeitsprung wäre kein Ladenbesuch.
            v.Advance((720-v.F.Minutes)/Valley.ClockRate);shoppingDays++;  // ↳ Bis zwölf Uhr laufen, damit Wege, Regalwahl und Bezahlung stattfinden können.
            Check(v.F.Day==day+1&&v.F.Calendar==day&&Math.Abs(v.F.Minutes-720)<1e-6,"Einkaufsfenster bis zwölf Uhr");  // ↳ Die regulären Zeitschritte müssen mittags am selben Tag enden.
        }  // ↳ Ein Besuch kann aus Gründen von Saison oder Kaufkraft ausbleiben.
        public void Match(Valley v,byte[] bytes){  // ↳ Auch bei Fahrten mitten im Auftrag Weglisten und den gesamten Stand vergleichen.
            static bool Walking(Agent person)=>person.Next!=null&&person.Alpha is >0 and <1&&person.Road.Count>0&&person.Jobs.Count>0;  // ↳ Eine begonnene Kante mit Folgeweg und Auftrag verlangen.
            if(Walking(v.Player))playerPaths++;  // ↳ Nur Sicherungspunkte während eines eigenen Weges zählen.
            if(Walking(v.Helper))helperPaths++;  // ↳ Die Tagesaushilfe getrennt vom eigenen Lauf beobachten.
            var digest=Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(bytes));  // ↳ Beide Zweige laufen unter derselben Laufzeit mit identischer Kodierung.
            if(!replay)states.Enqueue(digest);  // ↳ Der durchgehende Betrieb bleibt jederzeit im Speicher.
            else Check(states.TryDequeue(out var expected)&&digest==expected,$"Weltverlauf weicht an Tag {v.F.Day} um Minute {v.F.Minutes:F2} ab");  // ↳ Erst die Fortsetzung kontrollieren, anschließend neu laden.
        }  // ↳ Die bytegenaue Rückspeicherung prüft zusätzlich die bisherige Matrix.
        void NeighbourAccounts(Valley v){  // ↳ Lieferungen gegen die vor dem Wechsel bekannten Anbaupläne prüfen.
            Check(v.Neighbours.Count==NeighbourFarm.Count,"Nachbarbetriebe fehlen");  // ↳ Ein leerer Vergleich wäre kein Liefernachweis.
            foreach(var f in v.Neighbours){  // ↳ Jede Gärtnerei und jeden Hof getrennt führen.
                int k=f.Id;  // ↳ Die feste Betriebskennung überlebt das Laden.
                if(pending[k] is {} plan&&plan.Due==v.F.Day){  // ↳ Die Ware trifft am Morgen nach der Preisfestsetzung ein.
                    Check(f.LastDay==v.F.Day&&f.Last==plan.Crop&&f.Earned>proceeds[k]&&f.Earned-proceeds[k]<=500m*plan.Units,"Nachbarlieferung "+k);  // ↳ Nur den tatsächlich erfassten Erlös innerhalb der fachlichen Grenze akzeptieren.
                    units[k]+=plan.Units;loads[k]++;proceeds[k]=f.Earned;  // ↳ Menge und Zahl der Lieferungen unabhängig vom Betriebszähler aufsummieren.
                }else if(pending[k]!=null)Check(f.Plan==pending[k],"Anbauplan vor Fälligkeit geändert");  // ↳ Ohne Modellrevision darf der Plan nicht vorzeitig verschwinden.
                Check(f.Units==units[k]&&f.Deliveries==loads[k]&&f.Earned==proceeds[k],"Nachbarsaldo "+k);  // ↳ Keine Gutschrift ohne fälligen Plan.
                pending[k]=f.Plan;  // ↳ Auch eine sofortige Folgeaussaat nach der Lieferung berücksichtigen.
            }  // ↳ Ende der Nachbarkontrolle.
        }  // ↳ Kapital, Kosten und Lager der Nachbarbetriebe sind keine simulierten Konten.
        void HouseholdAccounts(Valley v,int date){  // ↳ Abgerechnete Tage genau einmal buchen, den offenen Morgen nur hinzurechnen.
            decimal paidFarm=0,paidShop=0;  // ↳ Gegenbuchungen aller vier Käufer für die beiden Anbieter sammeln.
            foreach(var buyer in v.Buyers){  // ↳ Die tatsächliche Börse jedes Haushalts separat prüfen.
                int id=buyer.Id,k=id-2;  // ↳ Die beiden Personen des Hofs sind keine Käufer.
                var rows=v.BudgetOf(id);  // ↳ Bereits am ersten Abend kann ein Haushalt ohne Umsatz noch keine Zeile haben.
                Check(date==1||rows.Any(e=>e.Day==date),"Abgeschlossener Haushaltstag fehlt");  // ↳ Nur am ersten Tag darf die Zeile ohne Einkauf noch fehlen.
                var closed=rows.SingleOrDefault(e=>e.Day==date)??new BudgetDay(date,id,opening[k]);  // ↳ Am ersten Tag ohne Einkauf bleibt die Startbörse unverändert.
                var current=rows.Single(e=>e.Day==date+1);  // ↳ Der Morgen enthält den Lohn und eventuell schon den Abschluss der späten Tour.
                var pay=Valley.Income(id,date,closed.Closing,v.F.Reports[^1].Log.Expense.GetValueOrDefault("Hofausbau"));  // ↳ Lohnanspruch mit dem Bauaufwand des abgeschlossenen Tages prüfen.
                Check(buyer.LastPay==pay&&current.Opening==pay.Before&&current.Local==pay.Local&&current.External==pay.External,"Lohn Haushalt "+id);  // ↳ Auswärtiges Einkommen getrennt vom lokalen Anteil betrachten.
                local[k]+=closed.Local;outside[k]+=closed.External;farm[k]+=closed.Farm;market[k]+=closed.Shop;  // ↳ Nur abgeschlossene Buchungen in die Langzeitkonten übernehmen.
                decimal start=opening[k]+local[k]+outside[k]-farm[k]-market[k];  // ↳ Den neuen Morgen aus allen zurückliegenden Geschäften herleiten.
                Check(start==current.Opening&&start+pay.Paid-current.Spent==buyer.Wallet,"Börse Haushalt "+id);  // ↳ Keine späte Zahlung verschlucken oder doppelt buchen.
                paidFarm+=farm[k]+current.Farm;paidShop+=market[k]+current.Shop;  // ↳ Für die Gegenkontrolle zählen auch die heutigen Käufe.
            }  // ↳ Ende der vier Konten.
            var p=v.Ledger;  // ↳ Diese Matrix handelt ausschließlich mit den vier Haushalten.
            Check(paidFarm==p.Turnover&&paidShop==v.VillageTakings,"Gegenbuchungen der Käufer");  // ↳ Hofumsatz und Fachmarktumsatz niemals miteinander verrechnen.
            Check(p.Purchases==(long)p.Used+p.Forwarded+p.Discarded+p.Food.Sum(g=>g.N),"Dorfvorräte");  // ↳ Verbrauch, Weitergabe, Verderb und verbleibende Vorräte zusammenführen.
        }  // ↳ Ende der Tagesbilanz der Haushalte.
        public void Evening(Valley v){  // ↳ Noch vor dem Tageswechsel gelten der Preis des Verkaufstags und die Ankunftsvorschau.
            Check(deliveryDay==v.F.Day-1,"Doppelter oder fehlender Vorabend");  // ↳ Auch lange Fahrten dürfen den Kontrollpunkt nur einmal durchlaufen.
            deliveryDay=v.F.Day;expected.Clear();  // ↳ Bestellungen späterer Tage bleiben auf der Straße.
            var shop=v.S.Retail!;  // ↳ Der Hof hat nur eine Einkaufsliste, daher zahlen ausschließlich die Haushalte.
            decimal due=0;  // ↳ Eine prognostizierte Menge gilt nur bei ausreichendem Händlerkapital als Soll.
            foreach(var (key,line) in shop.Shelves){  // ↳ Verkäufe je Artikel aus dem Geldbetrag statt aus dem Mengenzähler ableiten.
                var (income,sold,received)=racks.GetValueOrDefault(key);  // ↳ Am ersten Verkaufstag beginnen alle drei Summen bei null.
                decimal change=line.VillageIncome-income;  // ↳ Die Summe aller Zahlungen wird beim Tagesabschluss gegen die Käuferkonten geprüft.
                if(change!=0){  // ↳ Der Fachmarkt rechnet Dorfkäufe einzelner Packungen zum aktuellen Regalpreis ab.
                    decimal price=v.ShelfPrice(key,1);  // ↳ Das Angebot des heutigen Tages gilt auch unmittelbar vor Mitternacht.
                    Check(change>0&&price>0&&change%price==0,"Keine ganzen bezahlten Packungen "+key);  // ↳ Keine gerundete oder unbezahlte Teilmenge zulassen.
                    sold+=checked((int)(change/price));  // ↳ Aus dem Mehrerlös die tatsächlich bezahlte Stückzahl fortschreiben.
                }  // ↳ Unbezahlte Körbe reduzieren die verfügbare Menge nur vorübergehend.
                int free=Valley.RangeGoods[key].Shelf+received-sold;  // ↳ Vom vollen Anfangsregal und dem eigenen Zählstand ausgehen.
                Check(line.Village==sold&&line.Restocked==received&&free>=0&&v.OnShelf(key)+v.VillageHeld(key)==free,"Regal vor Lieferung "+key);  // ↳ An diesem Hof gibt es keinen eigenen Einkaufswagen.
                racks[key]=(line.VillageIncome,sold,received);  // ↳ Der neue Saldo enthält noch keine erwarteten Anlieferungen.
                if(sold==received)continue;  // ↳ Bei vollem Regal ist kein Nachschub im nächsten Morgenbestand vorgesehen.
                var arrival=v.Outlook(key);  // ↳ Die Spielerprognose berücksichtigt Schnee, Lieferzeit und Lieferengpässe.
                if(arrival.Next!=deliveryDay+1)continue;  // ↳ Spätere Auftragseingänge dürfen das Regal nicht heute füllen.
                expected.Add(key,arrival.Units);due+=arrival.Units*v.SupplierUnitCost(key);  // ↳ Den erwarteten Wareneingang vor der tatsächlichen Abrechnung sichern.
            }  // ↳ Ende der Vorabendmessung.
            Check(due<=shop.Capital,"Vergleich erfordert gedeckte Fachmarktbestellungen");  // ↳ Bei fehlendem Kapital wäre nur eine Teillieferung zu erwarten.
        }  // ↳ Die Überprüfung selbst löst keine Bestellung aus.
        void RetailAccounts(Valley v){  // ↳ Am Morgen nur zuvor angekündigte Ankünfte in der Kontrollrechnung zulassen.
            var shop=v.S.Retail!;  // ↳ Tageswechsel und Ladung können das tatsächliche Marktbuch ersetzt haben.
            Check(v.F.Day==deliveryDay+1&&shop.Shelves.Count==racks.Count,"Regalbestand ohne Vorabend");  // ↳ Kein stiller Verlust eines Artikels oder Auslassen einer Nacht.
            decimal cash=RetailLedger.InitialCash;  // ↳ Der Fachmarkt beginnt mit seiner eigenen Kasse.
            foreach(var (key,s) in shop.Shelves){  // ↳ Jede gehandelte Ware einzeln abstimmen.
                var (income,sold,received)=racks[key];  // ↳ Die gemessenen Verkäufe bleiben beim Nachfüllen unverändert.
                received+=expected.GetValueOrDefault(key);  // ↳ Nur die am Vorabend für genau diesen Morgen zugesagte Menge buchen.
                int missing=sold-received;  // ↳ Lieferungen auf der Straße ändern die verfügbare Menge noch nicht.
                Check(s.Restocked==received&&s.Village==sold&&s.VillageIncome==income&&s.Sold==0&&s.Income==0,"Anlieferung oder Verkauf "+key);  // ↳ Die Bestandszähler müssen zur unabhängigen Fortschreibung passen.
                Check(v.OnShelf(key)==Valley.RangeGoods[key].Shelf-missing&&v.OnOrder(key)<=missing,"Regal nach Lieferung "+key);  // ↳ Über Nacht sind alle offenen Körbe zurückgegeben worden.
                decimal cost=received*Euro.Round(v.ListPrice(key,1)*.65m);  // ↳ Den Einkaufssatz auf den ungekürzten Einzelpreis anwenden.
                Check(cost==s.Cost,"Bezahlter Nachschub "+key);  // ↳ Auch an Angebotstagen nur gelieferte Packungen belasten.
                cash+=income-cost;racks[key]=(income,sold,received);  // ↳ Diese Summen bilden den nächsten Vorabendvergleich.
            }  // ↳ Ende der Artikelbilanz.
            Check(cash==shop.Capital,"Fachmarktkasse");  // ↳ Einen Geldzufluss ohne Gegenbuchung erkennen.
        }  // ↳ Ende des Fachmarktvergleichs.
        public void Close(Valley v,int date,int years,int peak,int saves,long ms){  // ↳ Tagesgrenzen einschließlich der Mitternachtsfahrten kontrollieren.
            Check(v.F.Calendar==date&&v.F.Year==date/56+1&&v.F.Reports[^1].Day==date,"Kalender nach Tagesabschluss");  // ↳ Der vollständig gebuchte Tag muss dem unabhängigen Zähltag entsprechen.
            NeighbourAccounts(v);HouseholdAccounts(v,date);RetailAccounts(v);  // ↳ Dieselben Regeln gelten mit und ohne erneutes Laden.
            if(date%56!=0)return;  // ↳ Jedes vollständige Jahr als Messzeitpunkt verwenden.
            var shop=v.S.Retail!;  // ↳ Nur tatsächlich verkaufte und wiederbeschaffte Packungen melden.
            var land=v.Diary.Nature!.Land!;  // ↳ Die natürliche Entwicklung ohne Eingriff aus dem separaten Mahdversuch beobachten.
            int restocked=shop.Shelves.Values.Sum(s=>s.Restocked);  // ↳ Eingetroffene Packungen getrennt von offenen Bestellungen ausweisen.
            if(date==56*years)Check(loads.All(n=>n>0)&&v.VillageTakings>0&&restocked>0&&v.Ledger.Sales>0,"Fehlende Geschäftsaktivität");  // ↳ Ein Lauf ohne tatsächliche Geschäfte genügt nicht.
            var today=v.Buyers.Select(b=>v.BudgetOf(b.Id).Single(e=>e.Day==v.F.Day)).ToArray();  // ↳ Lohn und Zahlungen nach Mitternacht gehören bereits zur gemessenen Kasse.
            decimal residentLocal=local.Sum()+today.Sum(e=>e.Local),residentExternal=outside.Sum()+today.Sum(e=>e.External);  // ↳ Lokalen und auswärtigen Zufluss aller vier Haushalte getrennt erfassen.
            decimal residentFarm=farm.Sum()+today.Sum(e=>e.Farm),residentShop=market.Sum()+today.Sum(e=>e.Shop);  // ↳ Die Ausgabensummen ausschließlich aus den Käuferbüchern herleiten.
            Check(opening.Sum()+residentLocal+residentExternal-residentFarm-residentShop==v.Buyers.Sum(b=>b.Wallet),"Jahresbilanz der Haushalte");  // ↳ Die ausgegebenen Werte gegen die aktuellen vier Börsen prüfen.
            Console.Error.WriteLine(JsonSerializer.Serialize(new{mode="welt",replay,seed=v.S.Seed,day=date,year=date/56,shoppingDays,playerPaths,helperPaths,saves,peak,ms,  // ↳ Zeitpunkt, Laufzeit und bisherige Messgrößen je Zweig.
                bytes=ValleyStore.Encode(v).Length,managed=GC.GetTotalMemory(false),metres=v.S.People.Select(a=>a.Metres),  // ↳ Kodierte Größe, verwalteter Prozessspeicher und sechs Wegstrecken.
                cash=v.F.Money,v.Stock,v.Ledger.Turnover,wallets=v.Buyers.Select(b=>b.Wallet),opening,  // ↳ Kassenstand am ersten Morgen nach dem abgeschlossenen Jahr.
                residentLocal,residentExternal,residentFarm,residentShop,packs=shop.Shelves.Values.Sum(s=>s.Village),  // ↳ Für den Nachweis genügen gemeinsame Beträge und bezahlte Packungen.
                shop.Capital,v.VillageTakings,restocked,supplierCosts=shop.Shelves.Values.Sum(s=>s.Cost),incoming=v.OnTheRoad.Sum(s=>s.Units),  // ↳ Der Fachmarkt erhält keine Erlöse aus den fiktiven Testlieferungen des Hofs.
                neighbours=v.Neighbours.Select(f=>new{f.Id,f.Deliveries,f.Units,f.Earned}),  // ↳ Erlöse beschreiben die Lieferung und keine bilanzierte Konkurrenzwirtschaft.
                shrubs=land.Wood.Count(x=>x>18),humus=land.Humus.Sum(x=>(int)x),digest=ValleyStore.StateDigest(v)}));  // ↳ Der Vergleich des gesamten Zustands umfasst alle acht Bodenschichten.
        }  // ↳ Ende des Messpunkts.
    }  // ↳ Ende der zusätzlichen Weltkontrollen.

    // One row per independent economy. Quantities are counted test arrivals,
    // never credited as farm income. Stable order and seeds make faults repeatable.
    public static void Matrix(int offset,int count,int years,bool plans=false)=>Matrix(offset,count,years,plans,null);  // ↳ Bisherige Logistikläufe unverändert ohne Weltkontrolle ausführen.
    static void Matrix(int offset,int count,int years,bool plans,WorldSeries? world){  // ↳ Dieselbe Folge von Touren auch für den vertieften Versuch nutzen.
        if(offset<0||count<1||years is <1 or >100)throw new ArgumentOutOfRangeException();  // ↳ Lehnt die Eingabe mit ArgumentOutOfRangeException ab, falls offset<0||count<1||years is <1 or >100
        for(int i=offset;i<offset+count;i++){  // ↳ Wiederholt den Schritt, solange i<offset+count
            int day=0;  // ↳ Initialisiert day mit 0
            uint seed=unchecked(263u+2654435761u*(uint)i);  // ↳ Initialisiert seed mit unchecked(263u+2654435761u*(uint)i)
            try{  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
                Random rng=new(i+104729);  // ↳ Initialisiert rng mit eine neue Instanz mit (i+104729)
                var timer=Stopwatch.StartNew();  // ↳ Initialisiert timer mit Stopwatch.StartNew()
                var v=Valley.Create(seed);v.F.Money=20000;  // ↳ Initialisiert v mit Valley.Create(seed)
                int Place(string kind){  // ↳ Definiert die lokale Funktion Place
                    for(int t=0;t<500;t++){  // ↳ Wiederholt den Schritt, solange t<500
                        var c=new Cell(rng.Next(-10,8),rng.Next(-10,8));  // ↳ Initialisiert c mit ein neues Objekt vom Typ Cell
                        if(v.Build(kind,c,rng.Next(4)).Ok)return v.At(c)!.Id;  // ↳ Liefert v.At(c)!.Id, falls v.Build(kind,c,rng.Next(4)).Ok
                    }  // ↳ Ende von Zählschleife
                    throw new Exception("Kein Bauplatz");  // ↳ Lehnt die Eingabe mit Exception ab
                }  // ↳ Ende von Place
                int shed=Place("shed"),stall=Place("stand");  // ↳ Legt shed, stall vom Typ int an
                Yes(v.Install(shed));if(i%2==0)Yes(v.Install(shed,true));  // ↳ Ruft Yes mit v.Install(shed) auf
                if(i%3!=0)Yes(v.Upgrade());  // ↳ Ruft Yes mit v.Upgrade() auf, falls i%3!=0
                world?.Start(v);  // ↳ Nur beim Weltvergleich Haushalt, Laden und Nachbarhöfe gemeinsam prüfen.
                decimal balance=v.F.Money,labour=0;  // ↳ Legt balance, labour vom Typ decimal an
                int arrivals=0,stops=0,loads=0,starts=0,late=0,peak=0,sealedBids=0;  // ↳ Legt arrivals, stops, loads, starts, late, peak, sealedBids vom Typ int an
                int predictions=0,reviewed=0,templates=0,afterMidnight=0;  // ↳ Legt predictions, reviewed, templates, afterMidnight vom Typ int an
                long maxBytes=0;  // ↳ Initialisiert maxBytes mit 0
                void Save(){  // ↳ Definiert die lokale Funktion Save
                    if(world!=null)v.FlushNotes();  // ↳ Beide Vergleichszweige übernehmen dieselben Hinweise vor der Aufnahme.
                    var bytes=ValleyStore.Encode(v);  // ↳ Initialisiert bytes mit ValleyStore.Encode(v)
                    peak=Math.Max(peak,bytes.Length);  // ↳ Setzt peak auf den größeren Wert aus (peak,bytes.Length)
                    world?.Match(v,bytes);  // ↳ Mit dem entsprechenden Zeitpunkt des ununterbrochenen Vergleichslaufs abgleichen.
                    if(world is {Replay:false})return;  // ↳ Den Referenzhof nie durch eine geladene Kopie ersetzen.
                    var other=ValleyStore.Decode(bytes);  // ↳ Initialisiert other mit ValleyStore.Decode(bytes)
                    Check(bytes.SequenceEqual(ValleyStore.Encode(other)),"Routen oder Daten beim Laden verändert");  // ↳ Prüft „Routen oder Daten beim Laden verändert“
                    v=other;loads++;  // ↳ Setzt v auf other
                }  // ↳ Ende von Save
                string[] goods=["carp","egg","radish","tench","tomato","apple","berry","lavender"];  // ↳ Initialisiert goods mit ["carp","egg","radish","tench","tomato"…
                for(;day<56*years;day++){  // ↳ Wiederholt den Schritt, solange day<56*years
                    world?.Morning(v,day);  // ↳ Im Weltversuch die Wege zum Fachmarkt vor den Transporten zulassen.
                    bool staff=day%6==0;  // ↳ Initialisiert staff mit day%6==0
                    if(staff){Yes(v.Hire());labour+=Valley.ShiftCost;}  // ↳ Führt den Zweig aus, wenn staff
                    Yes(v.ConfigureCold(shed,rng.Next(3),rng.Next(101)));  // ↳ Ruft Yes auf
                    int n=Math.Min(v.F.Free(true),rng.Next(1,11));  // ↳ Initialisiert n mit den kleineren Wert aus (v.F.Free(true),rng.Next(1,11))
                    for(int j=0;j<n;j++){Supply(v,goods[rng.Next(goods.Length)]);arrivals++;}  // ↳ Wiederholt den Schritt, solange j<n
                    int date=v.F.Day;  // ↳ Initialisiert date mit v.F.Day
                    if(plans&&day%7==0)maxBytes=Math.Max(maxBytes,GC.GetTotalMemory(false));  // ↳ Setzt maxBytes auf den größeren Wert aus (maxBytes,GC.GetTotalMemory(false)), falls plans&&day%7==0
                    if(day%17==0){v.F.Minutes=1439.8;late++;}  // ↳ Führt den Zweig aus, wenn day%17==0
                    for(int t=0;t<4;t++){  // ↳ Wiederholt den Schritt, solange t<4
                        int source=t==0||rng.Next(2)==0?0:shed;  // ↳ Initialisiert source mit je nach t==0||rng.Next(2)==0 entweder 0 oder shed
                        int target=t==0?shed:t==1&&source==shed&&rng.Next(3)==0?0:Valley.Village;  // ↳ Initialisiert target mit je nach t==0 entweder shed oder t==1&&source=…
                        var m=new Shipment(source,target,rng.Next(1,v.TransportLimit(staff)+1),staff,Mask:rng.Next(1,16),Revenue:rng.Next(2)==1,Fastest:rng.Next(2)==1);  // ↳ Initialisiert m mit ein neues Objekt vom Typ Shipment
                        var plan=v.PlanFreight(m);  // ↳ Initialisiert plan mit v.PlanFreight(m)
                        if(t==3&&v.S.Lots.FirstOrDefault(l=>l.Store==0) is {} food){  // ↳ Führt den Zweig aus, wenn t==3&&v.S.Lots.FirstOrDefault(l=>l.Store…
                            var sale=v.StandOffer(stall,food.K,food.Q,1,staff,Euro.Round(v.Game.Value(food.K,food.Q,1)*rng.Next(50,151)/100));  // ↳ Initialisiert sale mit v.StandOffer(stall,food.K,food.Q,1,staff…
                            if(sale==null)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls sale==null
                            Yes(v.Ship(sale));sealedBids++;  // ↳ Ruft Yes mit v.Ship(sale) auf
                        }else if(plan.CanStart){  // ↳ Ende von Bedingung t==3&&v.S.Lots.FirstOrDefault(l…
                            if(plans){  // ↳ Führt den Zweig aus, wenn plans
                                // Same decisions, same RNG. Keeping or deleting a reusable
                                // template must not change prices, stocks or a buyer's budget.
                                var template=v.FindRoute(m);  // ↳ Initialisiert template mit v.FindRoute(m)
                                if(template==null){  // ↳ Führt den Zweig aus, wenn template==null
                                    if(v.RouteBook.Count>=12)Yes(v.ForgetRoute(v.RouteBook.First().Id));  // ↳ Ruft Yes auf, falls v.RouteBook.Count>=12
                                    Yes(v.SaveRoute(m,day%15));templates++;  // ↳ Ruft Yes mit v.SaveRoute(m,day%15) auf
                                    template=v.FindRoute(m)!;  // ↳ Setzt template auf v.FindRoute(m)!
                                }  // ↳ Ende von Bedingung template==null
                                Yes(v.SendPlan(template.Id,plan));  // ↳ Ruft Yes auf
                            }else Yes(v.Send(plan));  // ↳ Ende von Bedingung plans
                            starts++;  // ↳ Erhöht starts um eins
                        }  // ↳ Ende von Bedingung plan.CanStart
                        else continue;  // ↳ Führt den Alternativzweig aus
                        int cancel=rng.Next(5)==0?rng.Next(0,125):-1;  // ↳ Initialisiert cancel mit je nach rng.Next(5)==0 entweder rng.Next(0,125) oder -1
                        int load=rng.Next(0,100);  // ↳ Initialisiert load mit rng.Next(0,100)
                        for(int tick=0;v.Busy||v.Player.Next!=null||v.Helper.Next!=null;tick++){  // ↳ Wiederholt den Schritt, solange v.Busy||v.Player.Next!=null||v.Helper…
                            Check(tick<3000,"Weg oder Übergabe hängt");  // ↳ Prüft „Weg oder Übergabe hängt“
                            if(tick==cancel){v.Cancel(staff);stops++;}  // ↳ Führt den Zweig aus, wenn tick==cancel
                            if(tick==load)Save();  // ↳ Speichert über Save, falls tick==load
                            if(world!=null&&v.F.Day==date&&1440-v.F.Minutes<=.09*Valley.ClockRate+1e-8)world.Evening(v);  // ↳ Auch bei laufender Fahrt vor der automatischen Abrechnung messen.
                            v.Advance(.09);  // ↳ Rückt die Simulation um .09 vor
                        }  // ↳ Ende von Zählschleife
                        if(v.F.Day!=date)break;  // ↳ Verlässt den aktuellen Fall oder die Schleife, falls v.F.Day!=date
                    }  // ↳ Ende von Zählschleife
                    if(v.F.Day==date){  // ↳ Führt den Zweig aus, wenn v.F.Day==date
                        world?.Evening(v);  // ↳ Vor dem regulären Tagesabschluss den tatsächlichen Regalpreis und das Lieferversprechen erfassen.
                        NightReview? before=plans?v.ForecastNight():null;  // ↳ Initialisiert before mit je nach plans entweder v.ForecastNight() oder null
                        int spoiled=v.S.Spoiled;  // ↳ Initialisiert spoiled mit v.S.Spoiled
                        decimal energy=v.Ledger.Paid;  // ↳ Initialisiert energy mit v.Ledger.Paid
                        Yes(v.Finish());  // ↳ Ruft Yes mit v.Finish() auf
                        if(before!=null){  // ↳ Führt den Zweig aus, wenn before!=null
                            Check(v.S.Spoiled==spoiled+before.Loss&&v.Ledger.Paid==energy+before.Cost,"Nachtvorschau");  // ↳ Prüft „Nachtvorschau“
                            predictions++;  // ↳ Erhöht predictions um eins
                        }  // ↳ Ende von Bedingung before!=null
                    }  // ↳ Ende von Bedingung v.F.Day==date
                    if(plans&&day%7==6){  // ↳ Führt den Zweig aus, wenn plans&&day%7==6
                        int window=(day%4) switch {0=>7,1=>14,2=>28,_=>56};  // ↳ Initialisiert window mit den passenden Fall für (day%4)
                        var a=v.Review(window);  // ↳ Initialisiert a mit v.Review(window)
                        var b=v.Review(window,window);  // ↳ Initialisiert b mit v.Review(window,window)
                        // At 23:59 an accepted transaction may finish on the
                        // next date. The chart only includes *closed* periods.
                        if(v.F.Log.Gain!=0||v.F.Log.Cost!=0)afterMidnight++;  // ↳ Erhöht afterMidnight um eins, falls v.F.Log.Gain!=0||v.F.Log.Cost!=0
                        Check(a.Opening+a.Change==a.Closing&&a.Lines.Sum(q=>q.Change)==a.Change&&  // ↳ Prüft „Hofbuch“
                            a.Days.Length==Math.Min(window,date)&&a.Days[^1].Day==date,"Hofbuch");  // ↳ Verknüpft die Teilausdrücke mit ==
                        Check(a.Closing+v.F.Log.Gain-v.F.Log.Cost==v.F.Money,"Kassenübertrag");  // ↳ Prüft „Kassenübertrag“
                        Check(a.Closing==v.F.Reports[^1].Money&&a.Change==v.F.Reports.TakeLast(window).Sum(x=>x.Profit),  // ↳ Prüft „Tagesergebnisse seit Periodenbeginn“
                            "Tagesergebnisse seit Periodenbeginn");  // ↳ Übergibt "Tagesergebnisse seit Periodenbeginn"
                        if(a.Comparable)Check(b.Closing==a.Opening&&a.Delta==a.Change-b.Change,"Vorvergleich");  // ↳ Prüft „Vorvergleich“, falls a.Comparable
                        reviewed++;  // ↳ Erhöht reviewed um eins
                    }  // ↳ Ende von Bedingung plans&&day%7==6
                    var p=v.Ledger;  // ↳ Initialisiert p mit v.Ledger
                    Check(v.F.Day==date+1&&v.Stock+p.Lost+p.Sales==arrivals&&p.Purchases==p.Sales&&  // ↳ Prüft „Tagesabschluss“
                          v.F.Money==balance-labour+p.Turnover-p.Paid&&v.S.Spoiled==p.Lost,"Tagesabschluss");  // ↳ Verknüpft die Teilausdrücke mit ==
                    if(day%7==6)Save();  // ↳ Speichert über Save, falls day%7==6
                    world?.Close(v,date,years,peak,loads,timer.ElapsedMilliseconds);  // ↳ Nach einer Wochensicherung die wiederhergestellten Konten prüfen.
                }  // ↳ Ende von Zählschleife
                if(world is {Replay:false})continue;  // ↳ Die abschließende Transportzeile nur einmal je Hofpaar ausgeben.
                var e=v.Ledger;  // ↳ Initialisiert e mit v.Ledger
                if(plans)Console.Error.WriteLine(JsonSerializer.Serialize(new{index=i,predictions,reviewed,templates,maxBytes,afterMidnight}));  // ↳ Gibt JsonSerializer.Serialize… aus, falls plans
                Console.WriteLine(JsonSerializer.Serialize(new{index=i,seed,years,arrivals,starts,sealedBids,late,loads,stops,e.Sales,e.Lost,stock=v.Stock,  // ↳ Gibt JsonSerializer.Serialize… aus
                    e.Used,e.Forwarded,e.Discarded,pantry=e.Food.Sum(g=>g.N),e.Energy,e.SelfUsed,e.Paid,e.Turnover,labour,balance,end=v.F.Money,peak,  // ↳ Ergänzt die Argumente von JsonSerializer.Serialize
                    digest=Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(ValleyStore.Encode(v))),ms=timer.ElapsedMilliseconds}));  // ↳ Ergänzt die Argumente von JsonSerializer.Serialize
            }catch(Exception ex){throw new InvalidOperationException($"--{(plans?"plan":"network")}-years {i} 1 {years}{(world==null?"":" --welt")} · Saat {seed} · Index {day}",ex);}  // ↳ Ende von geschützter Abschnitt
        }  // ↳ Ende von Zählschleife
    }  // ↳ Ende von Matrix
}  // ↳ Ende von LogisticsTests
