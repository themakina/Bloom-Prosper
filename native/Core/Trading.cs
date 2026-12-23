using static Bloom.Result;  // ↳ Importiert Bloom.Result
[assembly: System.Runtime.CompilerServices.InternalsVisibleTo("Tal.Core")]  // ↳ Kennzeichnet die Deklaration mit System.Runtime.CompilerServices…
namespace Bloom;  // ↳ Ordnet die Typen dem Namensraum Bloom zu

public sealed partial class Game  // ↳ Definiert die Klasse Game
{  // ↳ Beginn von Game
    readonly Catalog content;  // ↳ Legt content vom Typ Catalog an
    public Catalog Book=>content;  // ↳ Book liefert content
    public Farm S {get;}  // ↳ Definiert die Eigenschaft S vom Typ Farm
    public Game(Farm? farm=null,uint seed=3741):this(farm,seed,Data.Book){}  // ↳ Initialisiert eine Instanz von Game
    public Game(Farm? farm,uint seed,Catalog catalog)  // ↳ Initialisiert eine Instanz von Game
    {  // ↳ Beginn von Game
        content=catalog;  // ↳ Setzt content auf catalog
        S=farm??Data.Copy(Book.Start);  // ↳ Setzt S auf farm oder ersatzweise Data.Copy(Book.Start…
        foreach(var t in S.Tiles)t.LocalBook=Book;  // ↳ Verarbeitet jedes t aus S.Tiles
        if(farm==null){  // ↳ Führt den Zweig aus, wenn farm==null
            S.Schema=4;  // ↳ Setzt S.Schema auf 4
            S.World.Seed=seed^0x18b06a15u;  // ↳ Setzt S.World.Seed auf seed^0x18b06a15u
            S.Rng=seed;  // ↳ Setzt S.Rng auf seed
            foreach(var o in S.Orders)o.Customer=(int)(Rand()*Book.Customers.Length);  // ↳ Verarbeitet jedes o aus S.Orders
        }  // ↳ Ende von Bedingung farm==null
    }  // ↳ Ende von Game
    double Rand(){  // ↳ Definiert Rand mit Rückgabetyp double
        S.Rng=unchecked(S.Rng*1664525u+1013904223u);  // ↳ Setzt S.Rng auf unchecked(S.Rng*1664525u+1013904223u)
        return S.Rng/4294967296d;  // ↳ Liefert S.Rng/4294967296d
    }  // ↳ Ende von Rand
    static void Add(Dictionary<string,int> values,string key,int n)=>values[key]=values.GetValueOrDefault(key)+n;  // ↳ Add liefert values[key]=values.GetValueOrDefault(key)…
    static void Add(Dictionary<string,decimal> values,string key,decimal n)=>values[key]=values.GetValueOrDefault(key)+n;  // ↳ Add liefert values[key]=values.GetValueOrDefault(key)…
    // The only place that moves farm money. A cost object (article or product and its quantity)
    // may accompany the entry. Observers read the finished entry and never book themselves.
    internal Action<string,decimal,string,int>? Posted;  // ↳ Legt Posted vom Typ Action<string,decimal,string,int>? an
    internal void BookMoney(string name,decimal value,string item="",int units=0)  // ↳ Definiert die Aktion BookMoney
    {  // ↳ Beginn von BookMoney
        if (value is < -1_000_000_000m or > 1_000_000_000m || !Euro.Valid(Math.Abs(value)) ||  // ↳ Lehnt die Eingabe mit ArgumentOutOfRangeException ab, falls value is < -1_000_000_000m or >…
            !Euro.Valid(S.Money + value)) throw new ArgumentOutOfRangeException(nameof(value));  // ↳ Ergänzt die Bedingung value is < -1_000_000_000m or >…
        S.Money+=value;  // ↳ Ergänzt S.Money um value
        Add(value<0?S.Log.Expense:S.Log.Income,name,Math.Abs(value));  // ↳ Ruft Add auf
        Posted?.Invoke(name,value,item,units);  // ↳ Setzt BookMoney fort
    }  // ↳ Ende von BookMoney
    // A transfer of principal affects liquidity, never sales or operating profit.
    // Validate the entire transfer before the first write.
    internal bool TransferCredit(decimal principal,decimal charge){  // ↳ Definiert TransferCredit mit Rückgabetyp bool
        var log=S.Log;  // ↳ Initialisiert log mit S.Log
        if(principal is < -200 or >200||charge is <0 or >8||  // ↳ Liefert false, falls principal is < -200 or >200||charge is…
           !Euro.Valid(Math.Abs(principal))||!Euro.Valid(charge)||  // ↳ Ergänzt die Bedingung principal is < -200 or >200||charge is <0…
           !Euro.Valid(S.Money+principal-charge)||!Euro.Valid(log.Cost+charge)||  // ↳ Ergänzt die Bedingung principal is < -200 or >200||charge is <0…
           !Euro.Valid(log.Borrowed+Math.Max(0,principal))||  // ↳ Ergänzt die Bedingung principal is < -200 or >200||charge is <0…
           !Euro.Valid(log.Repaid+Math.Max(0,-principal)))return false;  // ↳ Ergänzt die Bedingung principal is < -200 or >200||charge is <0…
        S.Money+=principal;  // ↳ Ergänzt S.Money um principal
        if(principal>0)log.Borrowed+=principal;  // ↳ Ergänzt log.Borrowed um principal, falls principal>0
        else log.Repaid-=principal;  // ↳ Führt den Alternativzweig aus
        if(charge>0)BookMoney("Kreditzinsen",-charge);  // ↳ Ruft BookMoney auf, falls charge>0
        return true;  // ↳ Liefert true
    }  // ↳ Ende von TransferCredit
    bool Put(string k,int q,int n)  // ↳ Definiert Put mit Rückgabetyp bool
    {  // ↳ Beginn von Put
        if(n>S.Free(true)+S.Free(false))return false;  // ↳ Liefert false, falls n>S.Free(true)+S.Free(false)
        int a=Math.Min(n,S.Free(true));  // ↳ Initialisiert a mit den kleineren Wert aus (n,S.Free(true))
        S.Bag[k][q]+=a; S.House[k][q]+=n-a;  // ↳ Ergänzt S.Bag[k][q] um a
        return true;  // ↳ Liefert true
    }  // ↳ Ende von Put
    void Take(string k,int q,int n)  // ↳ Definiert die Aktion Take
    {  // ↳ Beginn von Take
        int a=Math.Min(n,S.Bag[k][q]);  // ↳ Initialisiert a mit den kleineren Wert aus (n,S.Bag[k][q])
        S.Bag[k][q]-=a;S.House[k][q]-=n-a;  // ↳ Zieht a von S.Bag[k][q] ab
    }  // ↳ Ende von Take
    public Result Eat(string k,int q){  // ↳ Definiert Eat mit Rückgabetyp Result
        if(!Book.Goods.ContainsKey(k)||q is <0 or >2||S.Stock(k,q)<1)return No("Keine Portion verfügbar.");  // ↳ Meldet die Ablehnung „Keine Portion verfügbar.“, falls !Book.Goods.ContainsKey(k)||q is <0 or…
        Take(k,q,1);  // ↳ Ruft Take auf
        return Yes("Eine Portion verbraucht.");  // ↳ Meldet den Erfolg „Eine Portion verbraucht.“
    }  // ↳ Ende von Eat
    public Result Transfer(string k,int q,int n,bool fromBag)  // ↳ Definiert Transfer mit Rückgabetyp Result
    {  // ↳ Beginn von Transfer
        if(!Book.Goods.ContainsKey(k)||q is <0 or >2||n<1||S.Free(!fromBag)<n)return No("Zu wenig Platz.");  // ↳ Meldet die Ablehnung „Zu wenig Platz.“, falls !Book.Goods.ContainsKey(k)||q is <0 or…
        var src=fromBag?S.Bag:S.House;  // ↳ Initialisiert src mit je nach fromBag entweder S.Bag oder S.House
        var dst=fromBag?S.House:S.Bag;  // ↳ Initialisiert dst mit je nach fromBag entweder S.House oder S.Bag
        if(src[k][q]<n)return No("Nicht genug Vorrat.");  // ↳ Meldet die Ablehnung „Nicht genug Vorrat.“, falls src[k][q]<n
        src[k][q]-=n;dst[k][q]+=n;return Yes($"{n} umgelagert");  // ↳ Zieht n von src[k][q] ab
    }  // ↳ Ende von Transfer
    public decimal Cost(string k)=>Book.Crop(k)?Book.Goods[k].Seed:  // ↳ Cost liefert je nach Book.Crop(k) entweder Book.Goods[k]… oder Book.Upgrades…
        Book.Upgrades.TryGetValue(k,out var u)?u.Levels.ElementAtOrDefault(S.Up[k]):Book.Supplies.GetValueOrDefault(k)?.Cost??0;  // ↳ Ruft Book.Upgrades.TryGetValue auf
    // The local wholesaler discounts seeds by 5% for 5–9 packs and 10% from 10.
    // Pricing and checkout both round once per line, never once per seed.
    public decimal PurchasePrice(string key,int units){  // ↳ Definiert PurchasePrice mit Rückgabetyp decimal
        if(units is <1 or >99)return 0;  // ↳ Liefert 0, falls units is <1 or >99
        decimal total=Cost(key)*units;  // ↳ Initialisiert total mit Cost(key)*units
        if(Deliveries==null||!Book.Crop(key))return total;  // ↳ Liefert total, falls Deliveries==null||!Book.Crop(key)
        return Euro.Round(total*(units>=10?.90m:units>=5?.95m:1m));  // ↳ Liefert den gerundeten Wert aus (total*(units>=10?.90m:units>=5?.95m:1m))
    }  // ↳ Ende von PurchasePrice
    public Result Buy(string k,int n=1)  // ↳ Definiert Buy mit Rückgabetyp Result
    {  // ↳ Beginn von Buy
        decimal cost=Cost(k);  // ↳ Initialisiert cost mit Cost(k)
        bool seed=Book.Crop(k),up=Book.Upgrades.ContainsKey(k);  // ↳ Legt seed, up vom Typ bool an
        if(!Euro.Valid(cost)||cost==0||n is <1 or >99||up&&n!=1)return No("Kauf nicht möglich.");  // ↳ Meldet die Ablehnung „Kauf nicht möglich.“, falls !Euro.Valid(cost)||cost==0||n is <1 or…
        decimal total=PurchasePrice(k,n);  // ↳ Initialisiert total mit PurchasePrice(k,n)
        if(!Euro.Valid(total)||total<=0||S.Money<total)return No("Zu wenig Geld.");  // ↳ Meldet die Ablehnung „Zu wenig Geld.“, falls !Euro.Valid(total)||total<=0||S…
        (seed?S.Seeds:up?S.Up:S.Items)[k]+=n;  // ↳ Ergänzt (seed?S.Seeds:up?S.Up:S.Items)… um n
        BookMoney(seed?"Saatgut":up?"Ausbau":"Hofbedarf",-total,k,n);  // ↳ Ruft BookMoney auf
        return Yes($"{(up?"Ausgebaut":"Eingekauft")}  ·  −{Euro.Show(total)}");  // ↳ Ruft Yes auf
    }  // ↳ Ende von Buy
    public decimal Price(string k,int q=1,int extra=0)=>Unit(k,q,extra,Deliveries!=null);  // ↳ Price liefert Unit(k,q,extra,Deliveries!=null)
    // Preisaufschlüsselung (BP-066.05): dieselben Faktoren wie Unit, Schritt für Schritt aufmultipliziert.
    // Jeder Eintrag nennt den Einfluss mit seinem Prozentsatz und den Preis nach diesem Schritt.
    // Der letzte Preis ist genau Price(k,q,extra), damit die Zeilen auf den Cent aufgehen.
    public IReadOnlyList<(string Label,decimal Price)> PriceSteps(string k,int q=1,int extra=0){  // ↳ Definiert PriceSteps mit Rückgabetyp IReadOnlyList<(string Label,decimal Price…
        var g=Book.Goods[k];var m=S.Market[k];  // ↳ Initialisiert g mit Book.Goods[k]
        var steps=new List<(string Label,decimal Price)>{("Grundpreis",g.Base)};  // ↳ Initialisiert steps mit ein neues Objekt vom Typ List<(string Label,decimal Price)>
        decimal p=g.Base;  // ↳ Initialisiert p mit g.Base
        void Step(string label,decimal factor){  // ↳ Definiert die lokale Funktion Step
            if(factor==1)return;  // ↳ Beendet den Aufruf, falls factor==1
            p*=factor;  // ↳ Multipliziert p mit factor
            decimal percent=Math.Abs((factor-1)*100);  // ↳ Ganze Prozente würden aus 3,2 % Mengenabschlag nur 3 % machen.
            string change=percent<.01m?(factor>1?"Anstieg unter 0,01":"Rückgang unter 0,01"):(factor>1?"+":"−")+Euro.Round(percent).ToString("0.##",System.Globalization.CultureInfo.GetCultureInfo("de-DE"));  // ↳ Auch kleine Preisänderungen nicht als null Prozent ausweisen.
            steps.Add(($"{label} {change} %",p));  // ↳ Die Rechnung selbst verwendet unverändert den vollständigen Faktor.
        }  // ↳ Ende von Step
        if(S.Options.Market){  // ↳ Führt den Zweig aus, wenn S.Options.Market
            Step("Nachfrage am Markt",Decimals.From(m.Interest));  // ↳ Ruft Step auf
            if(g.Season.Contains(S.Season))Step("Jahreszeit",1.12m);  // ↳ Ruft Step auf, falls g.Season.Contains(S.Season)
            int gap=SupplyGap(k);  // ↳ Liest die tatsächliche Lücke der Ware nur einmal für den Vergleich.
            decimal market=SupplyFactor(m.Supply,gap),all=SupplyFactor(m.Supply+extra,gap);  // ↳ Nachbarlieferungen und Verkäufe sind bereits im Marktbestand enthalten.
            Step("Regionales Angebot",market);  // ↳ Zeigt den gemeinsamen Einfluss von Liefermenge und regionaler Lücke.
            if(all!=market)Step("Menge dieser Fahrt",all/market);  // ↳ Ruft Step auf, falls all!=market
        }  // ↳ Ende von Bedingung S.Options.Market
        Step("Güte "+(q<Book.Quality.Length?Book.Quality[q]:q.ToString()),GradeFactor(q));  // ↳ Ruft Step auf
        steps[^1]=(steps[^1].Label,Price(k,q,extra));  // ↳ Setzt steps[^1] auf (steps[^1].Label,Price(k,q,extra))
        return steps;  // ↳ Liefert steps
    }  // ↳ Ende von PriceSteps
    int SupplyGap(string k)=>Math.Clamp(Scarcity?.Invoke(k)??0,0,100);  // ↳ Verwendet die nach Ware gewichtete Versorgungslücke aus dem Tal.
    internal static decimal SupplyFactor(int units,int gap)=>Math.Max(.55m,1-units*.032m)*(100+gap)/100;  // ↳ Begrenzt den Mengenabschlag wie bisher und berücksichtigt die Lücke genau einmal.
    decimal Unit(string k,int q,int extra,bool cents)=>cents?GradedPrice(MarketBasis(k,extra),q):WholePrice(k,q,extra,false);  // ↳ Neue Angebote erhalten keinen pauschalen Regenaufschlag.
    decimal WholePrice(string k,int q,int extra,bool oldRain){  // ↳ Bewahrt die Ganzzahlrundung älterer Höfe und ihrer laufenden Transporte.
        var g=Book.Goods[k];var m=S.Market[k];  // ↳ Liest den ursprünglichen Marktstand.
        int gap=S.Options.Market?SupplyGap(k):0;  // ↳ Ohne Markt entfällt die Versorgungslücke.
        double d=!S.Options.Market?1:m.Interest*(g.Season.Contains(S.Season)?1.12:1)*(oldRain?1.12:1);  // ↳ Nur eine bereits laufende Altzusage kann den alten Regenzuschlag mitbringen.
        if(gap>0)d*=1+gap*.01;  // ↳ Behält die historische Reihenfolge der Gleitkommarechnung bei.
        double factor=!S.Options.Market?1:Math.Max(.55,1-(m.Supply+extra)*.032);  // ↳ Begrenzt den Abschlag je zusätzlichem Stück.
        return Math.Max(1,(int)Math.Floor(.5+(double)g.Base*d*factor*(q==0?.8:q==1?1:1.35)));  // ↳ Rundet weiterhin auf volle Münzen.
    }  // ↳ Ende der Ganzzahlrechnung.
    static decimal GradeFactor(int q)=>q==0?.8m:q==1?1:1.35m;  // ↳ Wendet den Gütefaktor erst nach der Marktlage an.
    internal static decimal GradedPrice(decimal basis,int q)=>Math.Max(.01m,Euro.Round(basis*GradeFactor(q)));  // ↳ Rundet den Stückpreis auf mindestens einen Cent.
    internal decimal MarketBasis(string k,int extra=0){  // ↳ Liefert den ungerundeten Preis vor Güte und Aufschlägen des Absatzwegs.
        var g=Book.Goods[k];  // ↳ Beginnt mit dem Grundpreis der Ware.
        if(!S.Options.Market)return g.Base;  // ↳ Bei abgeschaltetem Markt entfallen alle Marktfaktoren.
        var m=S.Market[k];  // ↳ Nutzt den Bestand zum Zeitpunkt der Vorschau oder Zusage.
        decimal demand=Decimals.From(m.Interest)*(g.Season.Contains(S.Season)?1.12m:1);  // ↳ Hält Nachfrage und Saison unabhängig von Wetter und Angebot.
        return g.Base*demand*SupplyFactor(m.Supply+extra,SupplyGap(k));  // ↳ Beim nächsten Stück wirkt nur die zusätzliche Menge.
    }  // ↳ Ende der Preisgrundlage.
    internal decimal LegacyValue(string k,int q,int n,bool cents){  // ↳ Rekonstruiert ausschließlich bereits zugesagte Verkäufe aus älteren Spielständen.
        var g=Book.Goods[k];var m=S.Market[k];  // ↳ Verwendet die zum alten Auftrag gespeicherte Marktlage.
        bool season=g.Season.Contains(S.Season),rain=S.Weather=="rain"&&k is "lettuce" or "berry";  // ↳ Die frühere Regenprämie bleibt auf Altzusagen begrenzt.
        if(!cents)return Enumerable.Range(0,n).Sum(i=>WholePrice(k,q,i,rain));  // ↳ Löst Zusagen vor der Centumstellung in ganzen Münzen ein.
        int gap=S.Options.Market?SupplyGap(k):0;  // ↳ Übernimmt die damals wirksame Knappheit der Ware.
        decimal demand=S.Options.Market?Decimals.From(m.Interest)*(season?1.12m:1)*(rain?1.12m:1):1;  // ↳ Rekonstruiert den damaligen Nachfragefaktor.
        if(gap>0)demand=demand*(100+gap)/100;  // ↳ Bewahrt die frühere Reihenfolge der Dezimalrechnung.
        return Enumerable.Range(0,n).Sum(i=>GradedPrice(g.Base*demand*(S.Options.Market?Math.Max(.55m,1-(m.Supply+i)*.032m):1),q));  // ↳ Erhält jeden zugesagten Cent je Stück.
    }  // ↳ Ende der Altpreisrechnung.
    public decimal Value(string k,int q,int n)=>Enumerable.Range(0,n).Sum(i=>Price(k,q,i));  // ↳ Value liefert die Summe für Enumerable.Range(0,n)
    public Result Sell(string k,int q,int n)  // ↳ Definiert Sell mit Rückgabetyp Result
    {  // ↳ Beginn von Sell
        if(!Book.Goods.ContainsKey(k)||q is <0 or >2||n<1||S.Stock(k,q)<n)return No("Nicht genügend Waren.");  // ↳ Meldet die Ablehnung „Nicht genügend Waren.“, falls !Book.Goods.ContainsKey(k)||q is <0 or…
        return BookSale(k,q,n,Value(k,q,n));  // ↳ Liefert BookSale(k,q,n,Value(k,q,n))
    }  // ↳ Ende von Sell
    // Check the entire handover before splitting it across stock rows or bonus accounts.
    internal bool CanCreditSale(decimal value,int units)=>CanCreditSale(value,units,S.Money);  // ↳ Im echten Verkauf zählt die aktuelle Kasse.
    internal bool CanCreditSale(decimal value,int units,decimal cash)=>  // ↳ Die Abendvorschau berücksichtigt den vorher bezahlten Kühlstrom ohne Buchung.
        units>0&&value>0&&Euro.Valid(value)&&Euro.Valid(cash+value)&&  // ↳ Vorschau und Buchung haben dieselbe Centgrenze.
        Euro.Valid(S.Stats["revenue"] + value) && Euro.Valid(S.Stats["sold"] + units) &&  // ↳ Ruft Euro.Valid auf
        Euro.Valid(S.Log.Gain + value);  // ↳ Ruft Euro.Valid mit S.Log.Gain + value auf

    // regional=false bucht einen Verkauf außerhalb des Tals, etwa in einem Nachbardorf (BP-012.03). Er erhöht das Angebot
    // am Talmarkt nicht, alles andere läuft wie bei jedem Verkauf über denselben Weg.
    internal Result BookSale(string k,int q,int n,decimal value,bool regional=true){  // ↳ Einziger Buchungsweg für verkaufte Ware.
        if(!Book.Goods.ContainsKey(k)||q is <0 or >2||  // ↳ Meldet die Ablehnung „Ungültige Abrechnung.“, falls !Book.Goods.ContainsKey(k)||q is <0 or…
            !CanCreditSale(value,n)||  // ↳ Ergänzt die Bedingung !Book.Goods.ContainsKey(k)||q is <0 or…
            S.Stock(k,q)<n)return No("Ungültige Abrechnung.");  // ↳ Verknüpft die Teilausdrücke mit <
        Take(k,q,n);  // ↳ Ruft Take auf
        if(regional&&S.Options.Market)S.Market[k].Supply+=n;  // ↳ Nur Verkäufe im Tal füllen den Talmarkt, ein Nachbardorf hat eigene Nachfrage.
        S.Stats["sold"]+=n;S.Stats["revenue"]+=value;  // ↳ Ergänzt S.Stats["sold"] um n
        Add(S.Log.Sales,k,n);BookMoney("Markt",value,k,n);  // ↳ Ruft Add auf
        return Yes($"+{value} Münzen");  // ↳ Ruft Yes mit $"+{value} Münzen" auf
    }  // ↳ Ende von BookSale
    public Result Cook(string k,int q)=>CookWithStock(k,q,null);  // ↳ Cook liefert CookWithStock(k,q,null)
    internal Result CookWithStock(string k,int q,Func<bool>? takeContainer)=>Simmer(k,q,takeContainer,0,true);  // ↳ Der bisherige Weg setzt frische Ware ohne Abkühlfläche an.
    // cooling zählt fertige Gläser auf Abkühlflächen, die keinen Herdplatz belegen (BP-070.06).
    // fresh=false setzt einen Topfrest ohne neue Rohware und ohne Kochkosten an (BP-070.05).
    internal Result Simmer(string k,int q,Func<bool>? takeContainer,int cooling,bool fresh)  // ↳ Gemeinsame Buchungsstelle für jeden Ansatz am Herd.
    {  // ↳ Beginn von Simmer
        if(!Book.Recipe(k)||!Euro.Valid(Book.Goods[k].Cost)||q is <0 or >2||S.Up["kitchen"]==0||cooling<0)return No("Wähle ein Rezept in der Küche.");  // ↳ Meldet die Ablehnung „Wähle ein Rezept in der Küche.“ auch bei ungültiger Zahl abgestellter Gläser.
        var g=Book.Goods[k];  // ↳ Initialisiert g mit Book.Goods[k]
        if(S.Kitchen.Count>=3*S.Up["kitchen"]+cooling)return No("Alle Küchenplätze sind belegt.");  // ↳ Drei Herdplätze je Küche. Gläser auf der Abkühlfläche belegen keinen davon.
        if(fresh&&(S.Money<g.Cost||S.Stock(g.Input,q)<g.Count))return No("Zutaten gleicher Qualität oder Münzen fehlen.");  // ↳ Nur ein frischer Ansatz braucht Rohware und Kochgeld.
        if(g.RequiresContainer&&takeContainer?.Invoke()!=true)return No("Das passende Gebinde fehlt.");  // ↳ Meldet die Ablehnung „Das passende Gebinde fehlt.“, falls g.RequiresContainer&&takeContainer?…
        if(fresh){Take(g.Input,q,g.Count); BookMoney("Verarbeitung",-g.Cost,k,1);}  // ↳ Ein Topfrest verbraucht weder Rohware noch Kochkosten.
        S.Kitchen.Add(new(){Id=S.Next++,K=k,Q=q,Left=g.Nights});  // ↳ Ergänzt new(){Id=S.Next++,K=k,Q=q,Left=g… in S.Kitchen
        return Yes(g.Name+" angesetzt.");  // ↳ Ruft Yes mit g.Name+" angesetzt." auf
    }  // ↳ Ende von Simmer
    public Result Collect(int id)  // ↳ Definiert Collect mit Rückgabetyp Result
    {  // ↳ Beginn von Collect
        var j=S.Kitchen.Find(b=>b.Id==id);  // ↳ Initialisiert j mit S.Kitchen.Find(b=>b.Id==id)
        if(j==null||j.Left!=0)return No("Kein fertiges Glas.");  // ↳ Meldet die Ablehnung „Kein fertiges Glas.“, falls j==null||j.Left!=0
        if(!Put(j.K,j.Q,1))return No("Das Glas wartet, bis Platz ist.");  // ↳ Meldet die Ablehnung „Das Glas wartet, bis Platz ist.“, falls !Put(j.K,j.Q,1)
        S.Kitchen.Remove(j);return Yes("+1 "+Book.Goods[j.K].Name);  // ↳ Entfernt j aus S.Kitchen
    }  // ↳ Ende von Collect
    public Result Hens(string action)  // ↳ Definiert Hens mit Rückgabetyp Result
    {  // ↳ Beginn von Hens
        var c=S.Chickens;  // ↳ Initialisiert c mit S.Chickens
        if(action=="pet"){  // ↳ Führt den Zweig aus, wenn action=="pet"
            if(c.Pet)return No("Schon gestreichelt.");  // ↳ Meldet die Ablehnung „Schon gestreichelt.“, falls c.Pet
            c.Pet=true;c.Joy=Math.Min(100,c.Joy+8);return Yes("Zutrauen gewonnen");  // ↳ Setzt c.Pet auf true
        }  // ↳ Ende von Bedingung action=="pet"
        if(action=="feed"){  // ↳ Führt den Zweig aus, wenn action=="feed"
            if(c.Fed||S.Items["wheat"]<1)return No(c.Fed?"Schon gefüttert.":"Futter gibt es am Markt.");  // ↳ Ruft No auf, falls c.Fed||S.Items["wheat"]<1
            c.Fed=true;S.Items["wheat"]--;return Yes("Greta und Rosi haben gefressen.");  // ↳ Setzt c.Fed auf true
        }  // ↳ Ende von Bedingung action=="feed"
        if(action!="collect"||c.Eggs==0)return No("Das Nest ist leer.");  // ↳ Meldet die Ablehnung „Das Nest ist leer.“, falls action!="collect"||c.Eggs==0
        if(!Put("egg",1,c.Eggs))return No("Zu wenig Platz im Lager.");  // ↳ Meldet die Ablehnung „Zu wenig Platz im Lager.“, falls !Put("egg",1,c.Eggs)
        int n=c.Eggs;c.Eggs=0;S.Stats["eggs"]+=n;Add(S.Log.Harvest,"egg",n);S.Log.Grades[1]+=n;  // ↳ Initialisiert n mit c.Eggs
        return Yes($"+{n} Eier");  // ↳ Ruft Yes mit $"+{n} Eier" auf
    }  // ↳ Ende von Hens
    public Result Gift(){  // ↳ Definiert Gift mit Rückgabetyp Result
        if(S.DailySeed)return No("Morgen gibt es wieder Saatgut.");  // ↳ Meldet die Ablehnung „Morgen gibt es wieder Saatgut.“, falls S.DailySeed
        S.DailySeed=true;S.Seeds["radish"]+=2;return Yes("+2 Radieschensamen");  // ↳ Setzt S.DailySeed auf true
    }  // ↳ Ende von Gift
    public Result Claim(string id)  // ↳ Definiert Claim mit Rückgabetyp Result
    {  // ↳ Beginn von Claim
        var g=Book.Goals.FirstOrDefault(e=>e.Id==id);  // ↳ Initialisiert g mit den ersten Treffer oder den Standardwert aus Book.Goals
        if(g==null||S.Claimed.Contains(id)||S.Stats[g.Stat]<g.Need||!Euro.Valid(g.Reward)||!Euro.Valid(S.Money+g.Reward))return No("Diese Prämie ist noch nicht verfügbar.");  // ↳ Meldet die Ablehnung „Diese Prämie ist noch nicht verfügbar.“, falls g==null||S.Claimed.Contains(id)||S.Stats…
        S.Claimed.Add(id);S.Fame+=2;BookMoney("Meilensteine",g.Reward);return Yes($"+{g.Reward} Münzen");  // ↳ Ergänzt id in S.Claimed
    }  // ↳ Ende von Claim
    public Result Deliver(int id)  // ↳ Definiert Deliver mit Rückgabetyp Result
    {  // ↳ Beginn von Deliver
        var o=S.Orders.Find(e=>e.Id==id);  // ↳ Initialisiert o mit S.Orders.Find(e=>e.Id==id)
        if(o==null||S.Amount(o.K)<o.N||!Euro.Valid(o.Reward)||!Euro.Valid(S.Money+o.Reward))return No("Die Lieferung ist noch unvollständig.");  // ↳ Meldet die Ablehnung „Die Lieferung ist noch unvollständig.“, falls o==null||S.Amount(o.K)<o.N||!Euro.Valid…
        Fulfil(o.K,o.N,o.Reward);S.Orders.Remove(o);return Yes($"+{o.Reward} Münzen");  // ↳ Ruft Fulfil auf
    }  // ↳ Ende von Deliver
    void Fulfil(string k,int n,decimal value){  // ↳ Definiert die Aktion Fulfil
        int left=n;  // ↳ Initialisiert left mit n
        for(int q=0;q<3;q++){  // ↳ Wiederholt den Schritt, solange q<3
            int qty=Math.Min(left,S.Stock(k,q));Take(k,q,qty);left-=qty;  // ↳ Initialisiert qty mit den kleineren Wert aus (left,S.Stock(k,q))
        }  // ↳ Ende von Zählschleife
        CreditOrder(k,n,value);  // ↳ Ruft CreditOrder auf
    }  // ↳ Ende von Fulfil
    void CreditOrder(string k,int n,decimal value){  // ↳ Definiert die Aktion CreditOrder
        S.Fame+=2;Add(S.Log.Sales,k,n);S.Stats["orders"]++;BookMoney("Lieferungen",value,k,n);  // ↳ Ergänzt S.Fame um 2
    }  // ↳ Ende von CreditOrder
    // BP-066.06 · A contract delivery is a sale on the deliveries account, possibly across several grades.
    // It is no request: the request count, its fame and the buyer relations stay with the requests.
    internal Result BookDelivery(string k,(int Q,int N)[] parts,decimal value){  // ↳ Definiert BookDelivery mit Rückgabetyp Result
        int n=parts.Sum(p=>p.N);  // ↳ Initialisiert n mit die Summe für parts
        if(!Book.Goods.ContainsKey(k)||parts.Length==0||parts.Select(p=>p.Q).Distinct().Count()!=parts.Length||  // ↳ Meldet die Ablehnung „Ungültige Abrechnung.“, falls !Book.Goods.ContainsKey(k)||parts.Length…
            parts.Any(p=>p.Q is <0 or >2||p.N<1||S.Stock(k,p.Q)<p.N)||!CanCreditSale(value,n))return No("Ungültige Abrechnung.");  // ↳ Ruft parts.Any auf
        foreach(var (q,m) in parts)Take(k,q,m);  // ↳ Setzt BookDelivery fort
        if(S.Options.Market)S.Market[k].Supply+=n;  // ↳ Ergänzt S.Market[k].Supply um n, falls S.Options.Market
        S.Stats["sold"]+=n;S.Stats["revenue"]+=value;  // ↳ Ergänzt S.Stats["sold"] um n
        Add(S.Log.Sales,k,n);BookMoney("Lieferungen",value,k,n);  // ↳ Ruft Add auf
        return Yes(Euro.Show(value,true)+" für die Vertragslieferung");  // ↳ Ruft Yes auf
    }  // ↳ Ende von BookDelivery
    void TopUpOrders()  // ↳ Definiert die Aktion TopUpOrders
    {  // ↳ Beginn von TopUpOrders
        var goods=Book.Goods.Keys.Where(k=>S.Up["kitchen"]!=0||!Book.Recipe(k)).ToArray();  // ↳ Initialisiert goods mit ein Array aus Book.Goods.Keys.Where(k=>S.Up["kitchen"]!…
        while(S.Orders.Count<3){  // ↳ Wiederholt den Block, solange S.Orders.Count<3
            var k=goods[(int)(Rand()*goods.Length)];  // ↳ Initialisiert k mit goods[(int)(Rand()*goods.Length)]
            int n=2+(int)(Rand()*4);  // ↳ Initialisiert n mit 2+(int)(Rand()*4)
            S.Orders.Add(new(){Id=S.Next++,N=n,K=k,Customer=(int)(Rand()*Book.Customers.Length),Reward=Deliveries==null?Math.Ceiling(Book.Goods[k].Base*n*1.52m):Euro.Round(Book.Goods[k].Base*n*1.52m)});  // ↳ Ergänzt new(){Id=S.Next++,N=n,K=k… in S.Orders
        }  // ↳ Ende von while-Schleife
    }  // ↳ Ende von TopUpOrders
}  // ↳ Ende von Game
