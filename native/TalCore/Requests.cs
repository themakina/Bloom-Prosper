using Bloom;  // ↳ Importiert Bloom
using static Bloom.Result;  // ↳ Importiert Bloom.Result
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public sealed partial class Valley : IBuyerDelivery  // ↳ Definiert die Klasse Valley mit IBuyerDelivery
{  // ↳ Beginn von Valley
    // Step runs before the valley removes yesterday's spoiled lots. Never offer them.
    public (int Units,int Grade) SelectBatch(string key,int limit) =>  // ↳ SelectBatch liefert den ersten Treffer oder den Standardwert aus S.Lots.Where(l=>l.K=…
        S.Lots.Where(l=>l.K==key&&l.Until>=F.Day&&!IngredientHeld(key,l.Q)&&Free(l)>0)  // ↳ Ruft FirstOrDefault auf
            .GroupBy(l=>l.Q)  // ↳ Ergänzt die Argumente von S.Lots.Where(l=>l.K==key&&l…
            .Select(g=>(Units:Math.Min(limit,g.Sum(Free)),Grade:g.Key,Due:g.Min(l=>l.Until)))  // ↳ Ergänzt die Argumente von S.Lots.Where(l=>l.K==key&&l…
            .OrderByDescending(x=>x.Units).ThenBy(x=>x.Due).ThenBy(x=>x.Grade)  // ↳ Ergänzt die Argumente von S.Lots.Where(l=>l.K==key&&l…
            .Select(x=>(x.Units,x.Grade)).FirstOrDefault();  // ↳ Ergänzt die Argumente von S.Lots.Where(l=>l.K==key&&l…

    // Local residents collect for the businesses. Their private accounts stay separate.
    public Agent Courier(Offer offer)=>S.People[offer.Buyer switch{  // ↳ Courier liefert S.People[offer.Buyer switch{ "inn"=>2…
        "inn"=>2,"mill"=>3,"cafe"=>4,"market"=>5,_=>throw new InvalidDataException("Unbekannter Betrieb")  // ↳ Für "inn" gilt 2
    }];  // ↳ Ende von Courier
    public Result ToggleRequests(){  // ↳ Definiert ToggleRequests mit Rückgabetyp Result
        F.Options.Opportunities=!F.Options.Opportunities;  // ↳ Setzt F.Options.Opportunities auf !F.Options.Opportunities
        Revision++;  // ↳ Erhöht Revision um eins
        return Yes(F.Options.Opportunities?"Ab morgen sind neue Anfragen möglich.":  // ↳ Ruft Yes auf
            "Neue Anfragen pausiert. Laufende Angebote bleiben gültig.");  // ↳ Ergänzt die Argumente von Yes
    }  // ↳ Ende von ToggleRequests
    // Eine laufende Sitzung kennt die ursprüngliche Zusage auch dann, wenn sich Kurs und Betrag
    // gemeinsam ändern. Beim Laden sind nur die unabhängig geprüften Daten des Spielstands verfügbar.
    readonly record struct RequestTerms(int Id,string Buyer,string Item,int Grade,int Units,int Until,bool Cents,decimal Reward,decimal? Basis);  // ↳ Hält die Bedingungen nach Erteilung oder Laden als unveränderliche Kopie.
    RequestTerms? issuedRequest;  // ↳ Gehört nur zu diesem Hof und wird nicht in den Spielstand geschrieben.
    RequestTerms? CurrentTerms(){  // ↳ Liest die aktuelle Anfrage und die Preisgrundlage ihres Ausgabetags.
        if(F.World.Open is not {} o)return null;  // ↳ Für einen Hof ohne Anfrage ist keine Preisbindung nötig.
        int age=F.Day-(o.Until-2);  // ↳ Die Anfrage gilt ab Erteilung für drei Kalendertage.
        decimal? basis=age is >=0 and <=2&&F.Reports.Count>age?F.Reports[^(age+1)].RequestBasis:null;  // ↳ Bei älteren Abschlüssen bleibt die ungerundete Grundlage leer.
        return new(o.Id,o.Buyer,o.K,o.Grade,o.N,o.Until,o.Cents,o.Reward,basis);  // ↳ Vergleicht Werte unabhängig von den veränderlichen Daten der Anfrage.
    }  // ↳ Ende der Erfassung der Vertragsbedingungen.
    internal bool RequestIntact=>issuedRequest==CurrentTerms();  // ↳ Vergleicht die aktiven Bedingungen auch nach dem Tageswechsel und erkennt eine erneut eingesetzte alte Anfrage.
    public Trade? RequestQuote(bool staff=false)=>F.World.Open is {} o&&RequestIntact?  // ↳ Verhindert eine neue Reservierung zu nachträglich veränderten Bedingungen.
        Quote(Market.Id,o.K,o.Grade,o.N,staff,o):null;  // ↳ Ruft Quote auf

    internal bool MatchesRequest(TaskOrder job)=>F.World.Open is {} o&&job.Request==o.Id&&  // ↳ MatchesRequest liefert F.World.Open is {} o&&job.Request==o.Id&&…
        job.Id==Market.Id&&job.Goal==Market.Door&&job.K==o.K&&job.Q==o.Grade&&job.Units==o.N&&  // ↳ Verknüpft die Teilausdrücke mit ==
        job.Buyer==Courier(o).Id;  // ↳ Verknüpft die Teilausdrücke mit ==

    public bool AtCounter(Offer offer){  // ↳ Definiert AtCounter mit Rückgabetyp bool
        if(!RequestIntact)return false;  // ↳ Stoppt eine nach dem Versand geänderte Zusage vor dem Waren- und Geldtransfer.
        var courier=Courier(offer);  // ↳ Initialisiert courier mit Courier(offer)
        var seller=Helper.Jobs.FirstOrDefault()?.Request==offer.Id?Helper:Player;  // ↳ Initialisiert seller mit je nach Helper.Jobs.FirstOrDefaul… entweder Helper oder Player
        return seller.Jobs.FirstOrDefault() is {Tool:"sell"} job&&MatchesRequest(job)&&  // ↳ Liefert seller.Jobs.FirstOrDefault() is…
            seller.At==job.Goal&&seller.Next==null&&seller.Work+1e-8>=Length(job)&&  // ↳ Verknüpft die Teilausdrücke mit ==
            courier.Next==null&&courier.At==Counter(Market)&&  // ↳ Verknüpft die Teilausdrücke mit ==
            courier.Jobs.FirstOrDefault()==new TaskOrder("meet",courier.At,Market.Id){Request=offer.Id}&&  // ↳ Verknüpft die Teilausdrücke mit ==
            SaleIntact&&ValidDispatch();  // ↳ Auch die direkte Annahme einer Dorfanfrage erfordert die zugesagten Stücke.
    }  // ↳ Ende von AtCounter

    // Verify the independent business RNG in O(log days), also for very old farms.
    static uint RegionSeed(uint seed,int draws){  // ↳ Definiert RegionSeed mit Rückgabetyp uint
        uint mul=1664525,inc=1013904223;  // ↳ Legt mul, inc vom Typ uint an
        unchecked{  // ↳ Setzt RegionSeed fort
            for(;draws>0;draws>>=1){  // ↳ Wiederholt den Schritt, solange draws>0
                if((draws&1)!=0)seed=seed*mul+inc;  // ↳ Setzt seed auf seed*mul+inc, falls (draws&1)!=0
                inc*=(mul+1);mul*=mul;  // ↳ Multipliziert inc mit (mul+1)
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von RegionSeed
        return seed;  // ↳ Liefert seed
    }  // ↳ Ende von RegionSeed
    static bool PossibleOpening(Farm f,string key,int age,decimal basis,bool? market=null,int shortage=0){  // ↳ Prüft die ungerundete Grundlage unabhängig von der zugesagten Summe.
        var good=Content.Goods[key];var quote=f.Market[key];  // ↳ Liest Grundpreis und den noch erhaltenen Marktstand der Ware.
        if(market==false)return shortage==0&&basis==good.Base;  // ↳ Bei abgeschaltetem Markt gilt immer der reine Grundpreis.
        int maxGap=DryLedger.MaxShortage*3/2;  // ↳ Die gemeinsame Obergrenze für überlagerte Lieferengpässe beachten.
        if(shortage<0||shortage>maxGap||market==null&&shortage!=0)return false;  // ↳ Ein Knappheitsbeleg gehört nur zur neuen Marktangabe.
        if(market==null&&basis==good.Base)return true;  // ↳ Frühere Belege und Anfragen kennen den damaligen Schalter nicht.
        if(market==true)maxGap=shortage;  // ↳ Einen Neuvertrag ausschließlich mit der bei Abschluss wirksamen Lücke prüfen.
        if(f.Options.Length<=0||quote.Interest is not (>0 and <=2))return false;  // ↳ Vor der vollständigen Hofprüfung müssen Saison und Nachfrage berechenbar sein.
        int season=age==0?f.Season:f.Reports[^age].Season;  // ↳ Am Folgetag enthält der Abschluss des Ausgabetags die richtige Saison.
        decimal seasonal=good.Base*(good.Season.Contains(season)?1.12m:1);  // ↳ Der Saisonaufschlag gehört zum Ausgabetag.
        bool oldRain=market==null&&key is ("lettuce" or "berry")&&(age>0||f.Weather=="rain");  // ↳ Nur historische Zusagen können noch einen unmittelbaren Regenaufschlag enthalten.
        decimal today=Decimals.From(quote.Interest);  // ↳ Diese Nachfrage bleibt bis zum nächsten Tageswechsel unverändert.
        for(int units=0;age>0||units<=quote.Supply;units++){  // ↳ Lieferungen seit Eröffnung können die Menge im laufenden Tag nur erhöhen.
            for(int gap=shortage;gap<=maxGap;gap++){  // ↳ Regelwechsel können eine frühere Lücke verdecken.
                decimal factor=seasonal*Game.SupplyFactor(units,gap);  // ↳ Verwendet dieselbe Angebotsrechnung wie der Markt.
                if(Matches(factor)||oldRain&&Matches(factor*1.12m))return true;  // ↳ Anfragen vor der Umstellung dürfen die damalige Regenprämie enthalten.
            }  // ↳ Ende der möglichen Lücken.
            if(Game.SupplyFactor(units,0)==Game.SupplyFactor(units+1,0))break;  // ↳ Ab der Mengenuntergrenze sind alle weiteren Faktoren gleich.
        }  // ↳ Ende der Eröffnungsmengen.
        return false;  // ↳ Keine mögliche Eröffnung ergab die gespeicherte Grundlage.
        bool Matches(decimal factor){  // ↳ Für ältere Anfragen ist nur eine Plausibilitätsprüfung möglich.
            if(age==0)return today*factor==basis;  // ↳ Am Ausgabetag muss die gespeicherte Nachfrage exakt passen.
            decimal previous=Math.Round(basis/factor,15);  // ↳ Die frühere Nachfrage hatte im Bereich 0,82 bis 1,18 höchstens 15 Nachkommastellen.
            return previous is >=.82m and <=1.18m&&previous*factor==basis;  // ↳ Verlangt den exakten ungerundeten Kurs ohne Centtoleranz.
        }  // ↳ Ende des Nachfragevergleichs.
    }  // ↳ Ende der Eröffnungsprüfung.
    internal static bool ValidRequests(Farm f,uint initial){  // ↳ Definiert ValidRequests mit Rückgabetyp bool
        var w=f.World;  // ↳ Initialisiert w mit f.World
        var buyers=Content.Buyers;  // ↳ Initialisiert buyers mit Content.Buyers
        if(w.Draws<0||w.Draws>=f.Day||w.Seed!=RegionSeed(initial,w.Draws)||  // ↳ Liefert false, falls w.Draws<0||w.Draws>=f.Day||w.Seed!…
            w.Deliveries<0||w.Deliveries>w.Draws||w.Deliveries!=f.Stats["orders"]||  // ↳ Verknüpft die Teilausdrücke mit <
            w.Relations.Any(e=>!buyers.ContainsKey(e.Key)||e.Value<1||!w.Last.ContainsKey(e.Key))||  // ↳ Ruft w.Relations.Any auf
            w.Relations.Values.Sum(n=>(long)n)!=w.Deliveries||  // ↳ Verknüpft die Teilausdrücke mit !=
            w.Last.Any(e=>!buyers.ContainsKey(e.Key)||e.Value<2||e.Value>f.Day)||  // ↳ Ruft w.Last.Any auf
            w.Last.Count>w.Draws||f.Day>1&&w.Wallet.Count!=buyers.Count||  // ↳ Verknüpft die Teilausdrücke mit >
            w.Memory.Concat(w.News).Concat(w.Trace).Any(line=>line.Length>512))return false;  // ↳ Ruft Any mit line=>line.Length>512 auf
        if(w.Open is not {} o)return true;  // ↳ Liefert true, falls w.Open is not {} o
        int age=f.Day-(o.Until-2);  // ↳ Initialisiert age mit f.Day-(o.Until-2)
        if(age is <0 or >2||f.Reports.Count<=age||w.Draws<=w.Deliveries||  // ↳ Liefert false, falls age is <0 or >2||f.Reports.Count<=age||w…
            !buyers.TryGetValue(o.Buyer,out var b)||!b.Wants.Contains(o.K)||o.Grade is <0 or >2||  // ↳ Ergänzt die Bedingung age is <0 or >2||f.Reports.Count<=age||w…
            o.N<1||o.N>b.Limit||w.Last.GetValueOrDefault(o.Buyer)!=f.Day-age||  // ↳ Verknüpft die Teilausdrücke mit <
            o.Reward<1||w.Wallet.GetValueOrDefault(o.Buyer)<o.Reward)return false;  // ↳ Verknüpft die Teilausdrücke mit <
        // Recreate the opening price on the actual issue date, even after other sales.
        var history=f.Market[o.K].History;  // ↳ Initialisiert history mit f.Market[o.K].History
        if(history.Count<=age)return false;  // ↳ Liefert false, falls history.Count<=age
        var report=f.Reports[^(age+1)];  // ↳ Initialisiert report mit f.Reports[^(age+1)]
        decimal opening=history[^(age+1)]+report.Delta[o.K];  // ↳ Initialisiert opening mit history[^(age+1)]+report.Delta[o.K]
        if(report.Day!=f.Day-age-1||opening is <=0 or >500||!Euro.Valid(o.Reward))return false;  // ↳ Ordnet die Anfrage dem richtigen Abschluss und einem gültigen Geldbetrag zu.
        if(report.RequestBasis is {} basis){  // ↳ Bindet neue Anfragen an den ungerundeten Kurs ihres Ausgabetags.
            return o.Cents&&basis is >0 and <501&&Game.GradedPrice(basis,1)==opening&&  // ↳ Gleicht den Normalpreis unabhängig mit Historie und Tagesänderung ab.
                PossibleOpening(f,o.K,age,basis)&&  // ↳ Weist gemeinsam geänderte Beträge mit unmöglicher Preisgrundlage ab.
                o.Reward==ValleyDirector.RewardFor(Game.GradedPrice(basis,o.Grade),o.N,b,w.Relations.GetValueOrDefault(o.Buyer));  // ↳ Prüft den Gesamtpreis mit der damals geforderten Güte und Stückzahl.
        }  // ↳ Ältere Abschlüsse ohne Marktbasis behalten ausschließlich die bisherige Rechnung.
        return o.Cents?  // ↳ Unterscheidet frühere Centpreise von ganzzahligen Altständen.
            o.Reward==ValleyDirector.RewardFor(opening,o.N,o.Grade,b,w.Relations.GetValueOrDefault(o.Buyer)):  // ↳ Verknüpft die Teilausdrücke mit ==
            opening==decimal.Truncate(opening)&&o.Reward==ValleyDirector.RewardFor((int)opening,o.N,o.Grade,b,w.Relations.GetValueOrDefault(o.Buyer));  // ↳ Erlaubt alte Ganzzahlangebote nur bei einem vollständigen Münzbetrag.
    }  // ↳ Ende von ValidRequests
}  // ↳ Ende von Valley
