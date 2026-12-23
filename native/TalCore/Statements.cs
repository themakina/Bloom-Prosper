using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Read-only statements of the Betriebsrechnung. Every figure is derived from the daybook
// and the cost books. Nothing here is saved or booked.
public sealed record AmountLine(string Name,decimal Amount);  // ↳ Definiert den Datensatz AmountLine
public readonly record struct StandParcel(Lot Lot,int Units);  // ↳ Verknüpft die vorhandene Charge mit der tatsächlich für diese Vorschau benötigten Teilmenge.
public sealed record StandEstimate(int Units,decimal Cost,IReadOnlyList<SaleNote> Sales,IReadOnlyList<Exchange>? Declined){  // ↳ Aktuelle Kosten und gespeicherter Absatz derselben Ware an allen Hofständen.
    public IReadOnlyList<StandParcel> Cargo {get;init;}=[];  // ↳ Die Ladung gehört nur zur Kostenansicht und ist keine weitere Vormerkung.
    public decimal LossAt(decimal unit)=>unit>0&&Euro.Valid(unit)?Math.Max(0,Cost-unit*Units):0;  // ↳ Nur ein ausdrücklich gesetzter Stückpreis kann die Kostenwarnung auslösen.
}  // ↳ Ende der unverbindlichen Standrechnung.
public sealed record ProductResult(string K,string Name,int Sold,decimal Revenue,AmountLine[] Costs,decimal Wage,  // ↳ Definiert den Datensatz ProductResult
    int Lost,decimal Loss,int Own,decimal OwnCost,int Stored,decimal StoredCost)  // ↳ Übernimmt Lost vom Typ int
{  // ↳ Beginn von ProductResult
    public decimal StoredLabour {get;init;}  // ↳ Bereits in den Herstellkosten der vorhandenen Ware enthaltener Arbeitslohn.
    public decimal Cost=>Costs.Sum(c=>c.Amount);  // ↳ Cost liefert die Summe für Costs
    public decimal Margin=>Revenue-Cost-Wage;  // ↳ Margin liefert Revenue-Cost-Wage
    public decimal UnitRevenue=>Sold==0?0:Euro.Round(Revenue/Sold);  // ↳ UnitRevenue liefert je nach Sold==0 entweder 0 oder Euro.Round…
    public decimal UnitCost=>Sold==0?0:Euro.Round((Cost+Wage)/Sold);  // ↳ UnitCost liefert je nach Sold==0 entweder 0 oder Euro.Round((Cost…
    public decimal UnitMargin=>Sold==0?0:Euro.Round(Margin/Sold);  // ↳ UnitMargin liefert je nach Sold==0 entweder 0 oder Euro.Round…
    public int Percent=>Revenue<=0?0:(int)Math.Round(Margin*100/Revenue);  // ↳ Percent liefert je nach Revenue<=0 entweder 0 oder (int)Math.Round…
    public long SoldOrSpoiled=>(long)Sold+Lost;  // ↳ Nur Verkäufe und abgelaufene Chargen im Buchungszeitraum bilden die Bezugsmenge.
    public decimal? SpoilagePercent=>SoldOrSpoiled==0?null:decimal.Round(100m*Lost/SoldOrSpoiled,1,MidpointRounding.AwayFromZero);  // ↳ Ohne passende Buchung ist die Quote nicht berechenbar.
    public bool Active=>Sold>0||Lost>0||Own>0||Revenue>0||Loss>0;  // ↳ Active liefert Sold>0||Lost>0||Own>0||Revenue>0||Loss>0
}  // ↳ Ende von ProductResult
public sealed record ProductPeriod(int From,int To,long Produced,long Sold,decimal Revenue,decimal Cost,decimal Wage,long Lost,decimal Loss)  // ↳ Zwei gleich lange Abschnitte aus dem Hofbuch brauchen keinen gespeicherten Zusatzbestand.
{  // ↳ Auswertung einer einzigen Ware, ohne Zurechnung anderer Kulturen oder verarbeiteter Folgeprodukte.
    public decimal Margin=>Revenue-Cost-Wage;  // ↳ Der Verkaufslohn umfasst am offenen Tag auch den schon zugeordneten Schichtanteil.
    public decimal? UnitMargin=>Sold>0?Euro.Round(Margin/Sold):null;  // ↳ Ohne Verkauf existiert kein Stückwert, auch wenn die Ernte bereits Geld gekostet hat.
    public decimal AfterLoss=>Margin-Loss;  // ↳ Vom Deckungsbeitrag nur die ausgebuchten Herstellkosten verdorbener Stücke abziehen.
}  // ↳ Eigenverbrauch, Lagerbestand und allgemeine Betriebskosten bleiben gesonderte Größen.
public sealed record ProductComparison(string Key,int Days,ProductPeriod? Current,ProductPeriod? Previous)  // ↳ Fehlende Buchungstage sind von vollständig belegten Tagen ohne Umsätze zu unterscheiden.
{  // ↳ Die Differenz bezieht sich auf den ganzen Zeitraum und verwendet ungerundete Gesamtbeträge.
    public decimal? Change=>Current?.AfterLoss-Previous?.AfterLoss;  // ↳ Bereits eine fehlende Seite sperrt die Differenz.
}  // ↳ Keine Schätzung späterer Käufe, Preise oder Restbestände.
public sealed record EarningsReport(int From,int To,decimal Revenue,decimal Other,AmountLine[] CostOfSales,decimal Wage,  // ↳ Definiert den Datensatz EarningsReport
    decimal Losses,decimal IdleLabour,AmountLine[] Running,decimal Depreciation,decimal Disposal,decimal Interest,  // ↳ Übernimmt Losses vom Typ decimal
    decimal Invested,decimal StockChange,decimal Funding,decimal CashChange,decimal Cash)  // ↳ Übernimmt Invested vom Typ decimal
{  // ↳ Beginn von EarningsReport
    public int? FarmSquareMetres{get;init;}  // ↳ Eigene Grundstücke einschließlich Gebäuden und Wegen bei gleichbleibender Hoffläche.
    public decimal Taxes{get;init;}  // ↳ Einkommensteuer und Steuerzuschläge abzüglich Erstattungen (BP-071.10), vorher Teil der laufenden Kosten.
    public decimal? ResultPerSquareMetre=>FarmSquareMetres is >0?Result/FarmSquareMetres:null;  // ↳ Teilt das Periodenergebnis vor jeder Anzeigerundung und lässt eine fehlende Fläche offen.
    public decimal Goods=>CostOfSales.Sum(x=>x.Amount);  // ↳ Goods liefert die Summe für CostOfSales
    public decimal Contribution=>Revenue-Goods-Wage;  // ↳ Contribution liefert Revenue-Goods-Wage
    public decimal Overheads=>Running.Sum(x=>x.Amount);  // ↳ Overheads liefert die Summe für Running
    public decimal Result=>Contribution-Losses-IdleLabour-Overheads-Depreciation-Disposal+Other-Interest-Taxes;  // ↳ Ergebnis nach Steuern, in der Summe gleich wie vor der eigenen Steuerzeile.
}  // ↳ Ende von EarningsReport
public sealed record BalanceSheet(decimal Cash,decimal Supplies,decimal Growing,decimal Goods,AmountLine[] Fixed,decimal Debt,  // ↳ Definiert den Datensatz BalanceSheet
    decimal Opening,decimal Earned,decimal Unexplained,int Since)  // ↳ Übernimmt Opening vom Typ decimal
{  // ↳ Beginn von BalanceSheet
    public decimal Assets=>Fixed.Sum(x=>x.Amount);  // ↳ Assets liefert die Summe für Fixed
    public decimal Total=>Cash+Supplies+Growing+Goods+Assets;  // ↳ Total liefert Cash+Supplies+Growing+Goods+Assets
    public decimal Equity=>Total-Debt;  // ↳ Equity liefert Total-Debt
    public decimal? EquityPercent=>Total>0?100m*Equity/Total:null;  // ↳ Bezieht das Eigenkapital auf die Bilanzsumme und erhält auch negative Anteile.
}  // ↳ Ende von BalanceSheet
public sealed record AssetLine(string Kind,string Name,int Day,decimal Cost,decimal Worn,int Life,int Left,int Site)  // ↳ Definiert den Datensatz AssetLine
{  // ↳ Beginn von AssetLine
    public decimal Worth=>Cost-Worn;  // ↳ Worth liefert Cost-Worn
    // Small items bought within one week share an entry. Its day is the last day of that week.
    public bool Collective=>Site==0&&Valley.CollectiveAsset(Kind);  // ↳ Collective liefert Site==0&&Valley.CollectiveAsset(Kind)
}  // ↳ Ende von AssetLine

public sealed partial class Valley  // ↳ Definiert die Klasse Valley
{  // ↳ Beginn von Valley
    static readonly string[] SalesAccounts=["Markt","Direktverkauf","Lieferungen"];  // ↳ Initialisiert SalesAccounts mit ["Markt","Direktverkauf","Lieferungen"]
    static readonly string[] AssetOrder=["land","bau","technik","wege","ausstattung","geraet","material","baum","pflanze","tier"];  // ↳ Initialisiert AssetOrder mit ["land","bau","technik","wege"…
    public const int BookWindow=BookDays;  // ↳ Initialisiert BookWindow mit BookDays
    public int BooksSince=>Books.Since;  // ↳ BooksSince liefert Books.Since
    public static string ProductName(string k)=>Content.Goods.TryGetValue(k,out var good)?good.Name:k;  // ↳ ProductName liefert je nach Content.Goods.TryGetValue… entweder good.Name oder k

    int FirstBookDay(int days)=>Math.Max(Books.Since,days<=0?Books.Since:F.Day-days+1);  // ↳ FirstBookDay liefert den größeren Wert aus (Books.Since,days<=0?Books.Since:F…

    // days: 1 is today, n is today and the n-1 days before, 0 is everything since the books were opened.
    public IReadOnlyList<ProductResult> ProductResults(int days=0){  // ↳ Definiert ProductResults mit Rückgabetyp IReadOnlyList<ProductResult>
        var book=Books;  // ↳ Initialisiert book mit Books
        Dictionary<string,ProductLine> sums=[];  // ↳ Initialisiert sums mit []
        void Merge(string k,ProductLine line,decimal wage){  // ↳ Definiert die lokale Funktion Merge
            var sum=LineOf(sums,k);  // ↳ Initialisiert sum mit LineOf(sums,k)
            sum.Sold+=line.Sold;sum.Lost+=line.Lost;sum.Own+=line.Own;  // ↳ Ergänzt sum.Sold um line.Sold
            sum.Revenue+=line.Revenue;sum.Wage+=wage;sum.Loss+=line.Loss;sum.OwnCost+=line.OwnCost;  // ↳ Ergänzt sum.Revenue um line.Revenue
            foreach(var (part,amount) in line.Parts)Tally(sum.Parts,part,amount);  // ↳ Setzt Merge fort
        }  // ↳ Ende von Merge
        var open=CostRow(F.Day,false);  // ↳ Initialisiert open mit CostRow(F.Day,false)
        var pending=WageShares(open,F.Log);  // ↳ Initialisiert pending mit WageShares(open,F.Log)
        if(days<=0){  // ↳ Führt den Zweig aus, wenn days<=0
            foreach(var (k,line) in book.Totals)Merge(k,line,line.Wage+pending.GetValueOrDefault(k));  // ↳ Setzt ProductResults fort
        }else{  // ↳ Ende von Bedingung days<=0
            int first=FirstBookDay(days);  // ↳ Initialisiert first mit FirstBookDay(days)
            foreach(var row in book.Days.Where(x=>x.Day>=first))  // ↳ Verarbeitet jedes row aus book.Days.Where(x=>x.Day>=first)
                foreach(var (k,line) in row.Products)  // ↳ Setzt ProductResults fort
                    Merge(k,line,line.Wage+(row==open?pending.GetValueOrDefault(k):0));  // ↳ Ruft Merge auf
        }  // ↳ Ende von Alternativzweig
        Dictionary<string,(int Units,decimal Cost,decimal Labour)> stock=new(sums.Count,StringComparer.Ordinal);  // ↳ Den Lohnanteil mit der vorhandenen Ware zusammenfassen.
        foreach(var pool in book.Lots.Values){  // ↳ Erfasst jeden Kostenträger einmal, auch wenn seine Charge auf mehrere Lager verteilt ist.
            if(!Produce(pool.K))continue;  // ↳ Behält die bisherige Auswahl an Erzeugnissen bei.
            LineOf(sums,pool.K);  // ↳ Zeigt eingelagerte Produkte auch ohne Umsatz im Zeitraum.
            var held=stock.GetValueOrDefault(pool.K);  // ↳ Jede vorhandene Charge einmal zur passenden Kultur zählen.
            stock[pool.K]=(0,held.Cost+pool.Value,held.Labour+pool.Parts.GetValueOrDefault(LabourPart));  // ↳ Materialkosten und Verkaufslohn bleiben vom Herstelllohn getrennt.
        }  // ↳ Ende der Lagerwerte.
        foreach(var lot in S.Lots){  // ↳ Zählt jede physische Teilmenge einmal statt das Lager für jedes Produkt erneut zu durchsuchen.
            if(!sums.ContainsKey(lot.K))continue;  // ↳ Alte Bestände ohne Kosten- oder Produktzeile erzeugen weiterhin keine neue Zeile.
            var held=stock.GetValueOrDefault(lot.K);  // ↳ Behält vorhandene Kosten auch bei weiteren Teilchargen bei.
            stock[lot.K]=(checked(held.Units+lot.N),held.Cost,held.Labour);  // ↳ Beim Zählen der Stücke keine Kosten erneut buchen.
        }  // ↳ Ende der Bestandszählung.
        return sums.Select(p=>{  // ↳ Verbindet die unveränderten Erlöse und Kostenanteile mit den gesammelten Lagerwerten.
            var held=stock.GetValueOrDefault(p.Key);  // ↳ Verwendet für vollständig verkaufte Ware null Stück und null Lagerkosten.
            return new ProductResult(p.Key,ProductName(p.Key),p.Value.Sold,p.Value.Revenue,  // ↳ Behält Produktkennung und Umsatz des Zeitraums bei.
                p.Value.Parts.Select(x=>new AmountLine(x.Key,x.Value)).OrderByDescending(x=>x.Amount).ThenBy(x=>x.Name,StringComparer.Ordinal).ToArray(),  // ↳ Sortiert die Kostenposten weiterhin nach Betrag und Name.
                p.Value.Wage,p.Value.Lost,p.Value.Loss,p.Value.Own,p.Value.OwnCost,held.Units,held.Cost){StoredLabour=held.Labour};  // ↳ Der aktive Berichtszeitraum ändert den aktuellen Bestand nicht.
        })  // ↳ Die Reihenfolge der ausgewiesenen Produkte bleibt unverändert.
            .OrderByDescending(r=>r.Revenue).ThenByDescending(r=>r.StoredCost).ThenBy(r=>r.Name,StringComparer.Ordinal).ToList();  // ↳ Ergänzt die Argumente von sums.Select(p=>new…
    }  // ↳ Ende von ProductResults
    public ProductResult? ProductResultOf(string k,int days=0)=>ProductResults(days).FirstOrDefault(r=>r.K==k);  // ↳ ProductResultOf liefert den ersten Treffer oder den Standardwert aus ProductResults(days)

    public EarningsReport Earnings(int days){  // ↳ Definiert Earnings mit Rückgabetyp EarningsReport
        if(days<1||days>BookDays+1)throw new ArgumentOutOfRangeException(nameof(days));  // ↳ Lehnt die Eingabe mit ArgumentOutOfRangeException ab, falls days<1||days>BookDays+1
        int first=FirstBookDay(days);  // ↳ Initialisiert first mit FirstBookDay(days)
        decimal revenue=0,other=0,labour=0,assigned=0,wage=0,losses=0,wear=0,disposal=0,interest=0,invested=0,stocked=0,gone=0,funding=0,cash=0;  // ↳ Legt revenue, other, labour, assigned, wage, losses, wear, disposal, interest, invested, stocked, gone, funding, cash vom Typ decimal an
        decimal taxes=0;  // ↳ Steuern vom Einkommen stehen nach dem Betriebsergebnis in einer eigenen Zeile.
        Dictionary<string,decimal> goods=[],running=[];  // ↳ Legt goods, running vom Typ Dictionary<string,decimal> an
        bool stableArea=true;  // ↳ Ein Kauf ohne genaue Uhrzeit verhindert die zeitanteilige Zuordnung im ganzen gewählten Zeitraum.
        for(int day=first;day<=F.Day;day++){  // ↳ Wiederholt den Schritt, solange day<=F.Day
            var log=LogOf(day);  // ↳ Initialisiert log mit LogOf(day)
            var row=CostRow(day,false);  // ↳ Initialisiert row mit CostRow(day,false)
            if(log==null||log.Expense.ContainsKey("Grundstücke")||row?.Invested.ContainsKey("Grundstücke")==true)stableArea=false;  // ↳ Fehlende Tagesbücher und Grundstückskäufe getrennt vom Ergebnis prüfen.
            if(log!=null){  // ↳ Führt den Zweig aus, wenn log!=null
                foreach(var (name,value) in log.Income)  // ↳ Setzt Earnings fort
                    if(name==TaxBook.Refund)taxes-=value;  // ↳ Eine Steuererstattung mindert die Steuerzeile statt die sonstigen Erträge zu erhöhen.
                    else if(SalesAccounts.Contains(name))revenue+=value;else other+=value;  // ↳ Ergänzt revenue um value, falls SalesAccounts.Contains(name)
                foreach(var (name,value) in log.Expense){  // ↳ Setzt Earnings fort
                    if(name is TaxBook.Tax or TaxBook.Charges)taxes+=value;  // ↳ Einkommensteuer und Zuschläge gehören nicht zu den laufenden Kosten.
                    else if(name is "Aushilfe" or "Löhne")labour+=value;  // ↳ Ergänzt labour um value, falls name is "Aushilfe" or "Löhne"
                    else if(name=="Kreditzinsen")interest+=value;  // ↳ Sonst gilt die Bedingung name=="Kreditzinsen"
                    else{  // ↳ Führt den Alternativzweig aus
                        decimal rest=value-(row?.Stocked.GetValueOrDefault(name)??0)-(row?.Invested.GetValueOrDefault(name)??0);  // ↳ Initialisiert rest mit value-(row?.Stocked.GetValueOrDefault(name…
                        if(rest!=0)Tally(running,name,rest);  // ↳ Ruft Tally auf, falls rest!=0
                    }  // ↳ Ende von Alternativzweig
                }  // ↳ Ende von Bedingung log!=null
                funding+=log.Funding;cash+=log.Gain-log.Cost+log.Funding;  // ↳ Ergänzt funding um log.Funding
            }  // ↳ Ende von Bedingung log!=null
            if(row==null)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls row==null
            var pending=day==F.Day&&log!=null?WageShares(row,log):null;  // ↳ Initialisiert pending mit je nach day==F.Day&&log!=null entweder WageShares(row… oder null
            foreach(var (k,line) in row.Products){  // ↳ Setzt Earnings fort
                foreach(var (part,amount) in line.Parts)Tally(goods,part,amount);  // ↳ Setzt Earnings fort
                wage+=line.Wage+(pending?.GetValueOrDefault(k)??0);  // ↳ Ergänzt wage um line.Wage+(pending?…
                losses+=line.Loss+line.OwnCost;  // ↳ Ergänzt losses um line.Loss+line.OwnCost
            }  // ↳ Ende von Zählschleife
            losses+=row.Written;assigned+=row.Labour;wear+=row.Depreciation;disposal+=row.Disposal;  // ↳ Ergänzt losses um row.Written
            // BP-065.23 · Für das Ergebnis zählt nur die Differenz zwischen Erstattung und abgegangenem Buchwert.
            other-=row.Returned;  // ↳ Zieht row.Returned von other ab
            invested+=row.Invested.Values.Sum();stocked+=row.Labour+row.Stocked.Values.Sum();gone+=row.Out;  // ↳ Ergänzt invested um row.Invested.Values.Sum()
        }  // ↳ Ende von Zählschleife
        AmountLine[] Rows(Dictionary<string,decimal> values)=>values.Where(p=>p.Value!=0).Select(p=>new AmountLine(p.Key,p.Value))  // ↳ Definiert die lokale Funktion Rows
            .OrderByDescending(x=>x.Amount).ThenBy(x=>x.Name,StringComparer.Ordinal).ToArray();  // ↳ Ergänzt die Argumente von values.Where(p=>p.Value!=0)…
        int parcels=S.Land.Count(p=>p.Owner==0);  // ↳ Mehrere Käufe eines Tages können in einer einzigen Anlagenzeile stehen.
        bool earlierLand=false;  // ↳ Die kostenlose Startparzelle braucht keinen Kaufbeleg.
        foreach(var asset in Books.Assets)if(asset.Kind=="land"&&asset.Name!=Outfields.Asset){  // ↳ Nur Grundstücke am Hof verändern die Hoffläche, nicht Beete und nicht die Außenflächen weit draußen (BP-012.05).
            if(asset.Day>=first)stableArea=false;else earlierLand=true;  // ↳ Auch bei einer übernommenen Eröffnungsbilanz ist die frühere Nutzungsdauer unbekannt.
        }  // ↳ Ende der Prüfung der Grundstückszugänge.
        int? area=stableArea&&parcels>0&&earlierLand==(parcels>1)?parcels*ParcelArea:null;  // ↳ Erweiterte Höfe brauchen einen früheren Grundstücksnachweis.
        return new(first,F.Day,revenue,other,Rows(goods),wage,losses,labour-assigned-wage,Rows(running),wear,disposal,interest,  // ↳ Liefert eine neue Instanz mit (first,F.Day,revenue,other,Rows(goods)…
            invested,stocked-gone,funding,cash,F.Money){FarmSquareMetres=area,Taxes=taxes};  // ↳ Verknüpft das Ergebnis, die belegbare Hoffläche und die Steuern derselben Periode.
    }  // ↳ Ende von Earnings

    public BalanceSheet Balance(){  // ↳ Definiert Balance mit Rückgabetyp BalanceSheet
        var book=Books;  // ↳ Initialisiert book mit Books
        var groups=book.Assets.GroupBy(a=>a.Kind).ToDictionary(g=>g.Key,g=>g.Sum(a=>a.Worth(book.Closed)));  // ↳ Initialisiert groups mit book.Assets.GroupBy(a=>a.Kind)…
        var lines=AssetOrder.Where(groups.ContainsKey).Select(kind=>new AmountLine(AssetClass(kind),groups[kind])).ToArray();  // ↳ Initialisiert lines mit ein Array aus AssetOrder.Where(groups.ContainsKey)…
        decimal earned=book.Earned;  // ↳ Initialisiert earned mit book.Earned
        for(int day=book.Closed+1;day<=F.Day;day++)earned+=DayResult(day);  // ↳ Wiederholt den Schritt, solange day<=F.Day
        decimal cash=F.Money,supplies=book.Inputs.Values.Sum(),growing=book.Centres.Values.Sum(p=>p.Value),  // ↳ Legt cash, supplies, growing, goods, debt vom Typ decimal an
            goods=book.Lots.Values.Sum(p=>p.Value),debt=Bank.Loan?.Principal??0;  // ↳ Ergänzt den Wert für cash
        decimal equity=cash+supplies+growing+goods+lines.Sum(x=>x.Amount)-debt;  // ↳ Initialisiert equity mit cash+supplies+growing+goods+lines.Sum(x=>x…
        return new(cash,supplies,growing,goods,lines,debt,book.Opening,earned,equity-book.Opening-earned,book.Since);  // ↳ Liefert eine neue Instanz mit (cash,supplies,growing,goods,lines,debt…
    }  // ↳ Ende von Balance

    public IReadOnlyList<AssetLine> AssetRegister(){  // ↳ Definiert AssetRegister mit Rückgabetyp IReadOnlyList<AssetLine>
        var book=Books;  // ↳ Initialisiert book mit Books
        return book.Assets.Select(a=>new AssetLine(a.Kind,a.Name,a.Day,a.Cost,a.Worn(book.Closed),a.Life,  // ↳ Liefert eine Liste aus book.Assets.Select(a=>new AssetLine(a.Kind…
                a.Life<=0?0:a.Life-Math.Clamp(book.Closed-a.Day,0,a.Life),a.Site))  // ↳ Übergibt a.Life<=0?0:a.Life-Math.Clamp(book…
            .OrderBy(a=>Array.IndexOf(AssetOrder,a.Kind)).ThenBy(a=>a.Day).ThenBy(a=>a.Name,StringComparer.Ordinal).ToList();  // ↳ Ergänzt die Argumente von book.Assets.Select(a=>new…
    }  // ↳ Ende von AssetRegister
    public IReadOnlyList<SaleNote> SaleNotes(string? k=null)=>Books.Notes.Where(n=>k==null||n.K==k).ToList();  // ↳ SaleNotes liefert eine Liste aus Books.Notes.Where(n=>k==null||n.K==k)
    public StandEstimate? StandCosts(string k,int grade,int units){  // ↳ Rechnet mit der derzeit freien Auswahl und den gebuchten Herstellkosten vor Verkaufslohn.
        if(k==null||!Produce(k)||grade is <0 or >2||units is <1 or >BarrowLimit||IngredientHeld(k,grade)||S.Books is not {} book)return null;  // ↳ Ohne zulässige Auswahl oder Rechnungsgrundlage keinen Betrag behaupten.
        var load=Allocate(k,grade,units);  // ↳ Dieselben freien Einheiten in derselben Reihenfolge wie beim Versand.
        if(load.Count!=units)return null;  // ↳ Keine Teilmenge stillschweigend mit dem ganzen Angebot vergleichen.
        Dictionary<int,(CostPool Copy,int Left)> pools=[];  // ↳ Eine geteilte Herkunft muss auch bei mehreren Chargen gemeinsam abgerechnet werden.
        var drawn=new CostPool();  // ↳ Nur diese Kopien dürfen durch den Probelauf verändert werden.
        var cargo=new List<StandParcel>(units);  // ↳ Die erste Nennung in der geprüften Entnahmereihenfolge bestimmt den Platz jeder Charge.
        foreach(var group in load.GroupBy(id=>id)){  // ↳ Die Übergabe verarbeitet die Einheiten chargenweise in genau dieser Reihenfolge.
            var lot=FindLot(group.Key)!;int origin=lot.Origin,count=group.Count();  // ↳ Mehrere Stücke derselben Charge erscheinen als ein Posten.
            cargo.Add(new(lot,count));  // ↳ Auch Ware ohne zugeordneten Kostenposten bleibt in der sichtbaren Ladung.
            if(!book.Lots.TryGetValue(origin,out var source))continue;  // ↳ Für Ware ohne gebuchte Kosten keine Ersatzpreise erfinden.
            if(!pools.TryGetValue(origin,out var state))state=(new CostPool{Parts=new(source.Parts)},S.Lots.Where(l=>l.Origin==origin).Sum(l=>l.N));  // ↳ Auch gesperrte Reststücke tragen ihren Anteil.
            MoveCost(state.Copy,count,state.Left,()=>drawn);  // ↳ Menge im Kostenauszug und in der Herkunftsanzeige ist dieselbe.
            pools[origin]=(state.Copy,state.Left-count);  // ↳ Ein weiterer Teil derselben Herkunft greift nur auf die Restkosten zu.
        }  // ↳ Ende der Probeentnahme.
        var sales=SaleNotes(k).Where(s=>s.Via=="Hofstand"&&s.Units>0).ToArray();  // ↳ Die Verkaufsbelege unterscheiden weder einzelne Stände noch Güten.
        Exchange[]? declined=Policy("memory").CanRead?Buyers.SelectMany(a=>Experience(a.Id)?.Recent??[])  // ↳ Ohne Leserecht auch keine Auswertung gemerkter Gespräche.
            .Where(e=>e.Item==k&&e.Outcome==ConversationEnd.Declined).OrderByDescending(e=>e.Id).ToArray():null;  // ↳ Nur ausdrücklich vom Hof abgelehnte Gebote zählen, keine Abbrüche oder Vorschauen.
        return new(units,drawn.Value,sales,declined){Cargo=cargo.AsReadOnly()};  // ↳ Gibt die bereits geprüfte Zusammenstellung ohne zweiten Lagerdurchlauf weiter.
    }  // ↳ Ende der Standkosten.
    // What the pieces of this lot have cost so far.
    public decimal CostOf(Lot lot){  // ↳ Definiert CostOf mit Rückgabetyp decimal
        if(!Books.Lots.TryGetValue(lot.Origin,out var pool))return 0;  // ↳ Liefert 0, falls !Books.Lots.TryGetValue(lot.Origin,out…
        int of=S.Lots.Where(l=>l.Origin==lot.Origin).Sum(l=>l.N);  // ↳ Initialisiert of mit die Summe für S.Lots.Where(l=>l.Origin==lot.Origin)
        return of<=0||lot.N>=of?pool.Value:Euro.Round(pool.Value*lot.N/of);  // ↳ Liefert je nach of<=0||lot.N>=of entweder pool.Value oder Euro.Round(pool…
    }  // ↳ Ende von CostOf
    public IReadOnlyList<AmountLine> GrowingCosts()=>Books.Centres.Where(p=>p.Value.Value>0)  // ↳ GrowingCosts liefert eine Liste aus Books.Centres.Where(p=>p.Value.Value>0)…
        .GroupBy(p=>p.Value.K).Select(g=>new AmountLine(g.Key==""?"Ohne Kultur":ProductName(g.Key),g.Sum(p=>p.Value.Value)))  // ↳ Ergänzt die Argumente von Books.Centres.Where(p=>p…
        .OrderByDescending(x=>x.Amount).ThenBy(x=>x.Name,StringComparer.Ordinal).ToList();  // ↳ Ergänzt die Argumente von Books.Centres.Where(p=>p…
    public IReadOnlyList<AmountLine> SupplyCosts()=>Books.Inputs.Where(p=>p.Value>0)  // ↳ SupplyCosts liefert eine Liste aus Books.Inputs.Where(p=>p.Value>0) .Select(p…
        .Select(p=>new AmountLine(RangeGoods.TryGetValue(p.Key,out var article)?article.Name+(article.Kind==SupplyKind.Saatgut?" (Saat)":""):p.Key==Pasture.HayKey?"Heu":p.Key,p.Value))  // ↳ Name aus dem Sortiment des Fachmarkts, das Heu vom Offenstall heißt Heu (BP-052.02).
        .OrderByDescending(x=>x.Amount).ThenBy(x=>x.Name,StringComparer.Ordinal).ToList();  // ↳ Ergänzt die Argumente von Books.Inputs.Where(p=>p…

    // Plain sentences from the booked figures. The same text serves the Hofbuch and the tests.
    public IReadOnlyList<string> ExplainProduct(string k,int days=0)=>ExplainResult(ProductResultOf(k,days));  // ↳ Ermittelt ohne vorliegende Produktzeile weiterhin den aktuellen Zeitraum.
    public ProductComparison CompareProduct(string key,int days){  // ↳ Bezugsgröße ist die einzelne Ware aus der Produktansicht.
        if(days<1||days>BookWindow/2)throw new ArgumentOutOfRangeException(nameof(days));  // ↳ Vorperiode und Auswahl müssen gemeinsam ins Tagesarchiv passen.
        if(!Produce(key))throw new ArgumentException("Unbekanntes Erzeugnis.",nameof(key));  // ↳ Für fachfremde Schlüssel keine scheinbar leere Buchführung ausgeben.
        ProductPeriod? Read(int last){  // ↳ Liest zwei disjunkte Zeitfenster einschließlich des jeweils letzten Tages.
            int first=last-days+1;  // ↳ Der heutige, noch offene Tag zählt zur laufenden Periode.
            if(first<Books.Since)return null;  // ↳ Keine Nullen für Tage vor Beginn der Betriebsrechnung ergänzen.
            long produced=0,sold=0,lost=0;decimal sales=0,cost=0,wage=0,loss=0;  // ↳ Mengen nach Erzeugnis sammeln, nicht nach Käufer oder heutigem Lagerort.
            for(int index=0;index<days;index++){  // ↳ Auch bei leerer Produktzeile muss das Tagesbuch erhalten sein.
                int day=first+index;var log=LogOf(day);  // ↳ Heute direkt aus dem offenen Buch, davor aus dem jeweiligen Tagesabschluss lesen.
                if(log==null)return null;  // ↳ Keine Durchschnittswerte oder Veränderungen über eine Archivlücke hinweg ausweisen.
                produced+=Content.Recipe(key)?log.Made.GetValueOrDefault(key):log.Harvest.GetValueOrDefault(key);  // ↳ Fertige Gläser und geerntete Rohware nie vermischen.
                var row=CostRow(day,false);var line=row?.Products.GetValueOrDefault(key);  // ↳ Ein Tag ohne Kosten darf keine neue Buchzeile erzeugen.
                if(log.Sales.GetValueOrDefault(key)!=(line?.Sold??0))return null;  // ↳ Bei unterschiedlichen Verkaufsstückzahlen ist der Kostenbezug nicht belegt.
                if(line==null)continue;  // ↳ Rein geerntete Ware steht schon im Tagesbuch und hat noch keinen Verkaufspreis.
                sold+=line.Sold;sales+=line.Revenue;cost+=line.Cost;wage+=line.Wage;  // ↳ Zuschläge im Direktverkauf stecken bereits im Erlös.
                if(day==F.Day)wage+=WageShares(row,log).GetValueOrDefault(key);  // ↳ Nur heute ist der Verkaufslohn noch nicht auf die einzelnen Produkte verteilt.
                lost+=line.Lost;loss+=line.Loss;  // ↳ Verdorbene Ware kann vor dem Zeitraum geerntet worden sein.
            }  // ↳ Der Betrag bleibt bis zum Ende des Vergleichs centgenau.
            return new(first,last,produced,sold,sales,cost,wage,lost,loss);  // ↳ Die Herkunft jeder Summe bleibt über den angezeigten Tagesbereich nachprüfbar.
        }  // ↳ Es werden weder Tagesberichte noch Verkaufsbelege verändert.
        return new(key,days,Read(F.Day),Read(F.Day-days));  // ↳ Vorperiode unmittelbar vor der Auswahl, ohne doppelten Grenztag.
    }  // ↳ Ende des Zeitvergleichs für ein Produkt.
    public static IReadOnlyList<string> ExplainResult(ProductResult? r){  // ↳ Erklärt eine bereits ermittelte Zeile ohne die gesamte Betriebsrechnung zu wiederholen.
        List<string> text=[];  // ↳ Sammelt die Erklärungen für genau dieses Ergebnis.
        if(r==null||!r.Active&&r.Stored==0){  // ↳ Meldet fehlende oder leere Produktzeilen wie bisher.
            text.Add("Für dieses Produkt gibt es im Zeitraum noch keine Buchung.");  // ↳ Ergänzt "Für dieses Produkt gibt es im… in text
            return text;  // ↳ Liefert text
        }  // ↳ Ende von Bedingung ProductResultOf(k,days) is not…
        string name=r.Name;  // ↳ Initialisiert name mit r.Name
        if(r.Sold>0){  // ↳ Führt den Zweig aus, wenn r.Sold>0
            // The answer to "Warum?" comes first, the figures behind it follow.
            decimal largest=r.Costs.Length==0?0:r.Costs[0].Amount;  // ↳ Initialisiert largest mit je nach r.Costs.Length==0 entweder 0 oder r.Costs[0].Amount
            string block=r.Wage>largest?"der Verkaufslohn":r.Costs.Length==0?"":r.Costs[0].Name;  // ↳ Initialisiert block mit je nach r.Wage>largest entweder "der Verkaufslohn… oder r.Costs.Length=…
            if(r.Margin<0)text.Add($"{name} bringt Verlust, weil ein Stück {Euro.Show(r.UnitCost)} kostet und nur {Euro.Show(r.UnitRevenue)} einbringt."+  // ↳ Ergänzt $"{name} bringt Verlust, weil… in text, falls r.Margin<0
                (block==""?"":$" Größter Posten ist {block}."));  // ↳ Ergänzt die Argumente von text.Add
            else if(r.Margin>0)text.Add($"{name} bringt Gewinn, weil ein Stück {Euro.Show(r.UnitRevenue)} einbringt und {Euro.Show(r.UnitCost)} kostet."+  // ↳ Sonst gilt die Bedingung r.Margin>0
                (block==""?"":$" Größter Posten ist {block}."));  // ↳ Ergänzt die Argumente von text.Add
            else text.Add($"{name} trägt gerade die eigenen Kosten.");  // ↳ Führt den Alternativzweig aus
            text.Add($"Erlös {Euro.Show(r.Revenue)} für {r.Sold} Stück, das sind {Euro.Show(r.UnitRevenue)} je Stück.");  // ↳ Ergänzt $"Erlös {Euro.Show(r.Revenue)}… in text
            text.Add(r.Costs.Length==0?"Herstellkosten 0,00 €: Für diese Ware wurde nichts Zugekauftes verbraucht.":  // ↳ Ergänzt r.Costs.Length==0?"Herstellkoste… in text
                $"Herstellkosten {Euro.Show(r.Cost)}: "+string.Join(", ",r.Costs.Select(c=>$"{c.Name} {Euro.Show(c.Amount)}"))+".");  // ↳ Verknüpft die Teilausdrücke mit +
            if(r.Wage>0)text.Add($"Verkaufslohn {Euro.Show(r.Wage)}: Miras Schicht, verteilt auf die von ihr verkauften Stücke.");  // ↳ Ergänzt $"Verkaufslohn {Euro.Show(r.Wage… in text, falls r.Wage>0
            text.Add($"Deckungsbeitrag {Euro.Show(r.Margin,true)}, das sind {Euro.Show(r.UnitMargin,true)} je Stück oder {r.Percent} % vom Erlös.");  // ↳ Ergänzt $"Deckungsbeitrag {Euro.Show(r… in text
        }else text.Add("Im Zeitraum wurde nichts verkauft.");  // ↳ Ende von Bedingung r.Sold>0
        if(r.Lost>0||r.Loss>0)text.Add($"Verdorben oder ausgefallen: {r.Lost} Stück mit {Euro.Show(r.Loss)} Herstellkosten."+  // ↳ Ergänzt $"Verdorben oder ausgefallen: {r… in text, falls r.Lost>0||r.Loss>0
            (r.Loss>0&&r.Margin>0&&r.Loss>=r.Margin?" Der Verderb zehrt den Deckungsbeitrag auf.":""));  // ↳ Ergänzt die Argumente von text.Add
        if(r.Own>0)text.Add($"Selbst verbraucht, verschenkt oder zur Dorfschau gegeben: {r.Own} Stück mit {Euro.Show(r.OwnCost)} Herstellkosten.");  // ↳ Eigenverbrauch umfasst auch Geschenke an das Dorf (BP-058.16)
        if(r.Stored>0)text.Add($"Im Lager: {r.Stored} Stück mit {Euro.Show(r.StoredCost)} Herstellkosten.");  // ↳ Ergänzt $"Im Lager: {r.Stored} Stück mit… in text, falls r.Stored>0
        return text;  // ↳ Liefert text
    }  // ↳ Ende der Erklärung zur Produktzeile.

    static bool SoundAmount(decimal value)=>value>=0&&value<=1_000_000_000_000m&&value==Euro.Round(value);  // ↳ SoundAmount liefert value>=0&&value<=1_000_000_000_000m&&value…
    static bool SoundTotal(decimal value)=>Math.Abs(value)<=1_000_000_000_000m&&value==Euro.Round(value);  // ↳ SoundTotal liefert Math.Abs(value)<=1_000_000_000_000m&&value…
    static bool SoundParts(Dictionary<string,decimal>? parts,int limit=24)=>parts!=null&&parts.Count<=limit&&  // ↳ SoundParts liefert parts!=null&&parts.Count<=limit&& parts…
        parts.All(p=>p.Key is {Length:>0 and <=40}&&SoundAmount(p.Value));  // ↳ Ruft parts.All auf
    static bool SoundLines(Dictionary<string,ProductLine>? lines)=>lines!=null&&lines.All(p=>Produce(p.Key)&&p.Value is {} l&&  // ↳ SoundLines liefert lines!=null&&lines.All(p=>Produce(p.Key…
        l.Sold>=0&&l.Lost>=0&&l.Own>=0&&l.Helper>=0&&SoundAmount(l.Revenue)&&SoundAmount(l.Wage)&&SoundAmount(l.Loss)&&  // ↳ Verknüpft die Teilausdrücke mit >=
        SoundAmount(l.OwnCost)&&SoundParts(l.Parts));  // ↳ Ruft SoundAmount mit l.OwnCost auf
    static bool SoundPools(Dictionary<int,CostPool>? pools,int next)=>pools!=null&&pools.Count<=8192&&pools.All(p=>p.Key>0&&p.Key<next&&  // ↳ SoundPools liefert pools!=null&&pools.Count<=8192&&pools.All…
        p.Value is {K:not null} pool&&(pool.K==""||Produce(pool.K))&&SoundParts(pool.Parts));  // ↳ Ergänzt die Argumente von pools.All
    // ↳ Neben den Wertgrenzen gilt für Batteriespeicher die eindeutige Zuordnung zum Schuppen.
    internal static bool ValidCostBook(State s){  // ↳ Definiert ValidCostBook mit Rückgabetyp bool
        if(s.Books is not {} b)return true;  // ↳ Liefert true, falls s.Books is not {} b
        var f=s.Farm;  // ↳ Initialisiert f mit s.Farm
        if(b.Since<1||b.Since>f.Day||b.Closed<b.Since-1||b.Closed>=f.Day||!SoundTotal(b.Opening)||!SoundTotal(b.Earned)||  // ↳ Liefert false, falls b.Since<1||b.Since>f.Day||b.Closed<b…
           b.Inputs==null||b.Inputs.Count>256||b.Assets==null||b.Assets.Count>8192||b.Days==null||b.Days.Count>BookDays+2||  // ↳ Verknüpft die Teilausdrücke mit ==
           b.Notes==null||b.Notes.Count>NoteLimit||!SoundLines(b.Totals)||!SoundPools(b.Centres,f.Next)||!SoundPools(b.Lots,f.Next)||!SoundForecasts(b,f.Day))return false;  // ↳ Verknüpft die Teilausdrücke mit ==
        foreach(var (key,value) in b.Inputs)  // ↳ Setzt ValidCostBook fort
            if(!(Content.Crop(key)||f.Items.ContainsKey(key)||Library.Packaging.ContainsKey(key)||key==Pasture.HayKey)||!SoundAmount(value))return false;  // ↳ Vorrat ist Saat, Hofbedarf, Gebinde oder das Heu des Heubodens, jeweils mit gültigem Betrag.
        HashSet<int>? unmatched=null;  // ↳ Auf Höfen ohne Speicher wird keine weitere Menge angelegt.
        if(s.Flow is {} flow)foreach(var (id,room) in flow.Rooms)  // ↳ Die eingebauten Speicher unabhängig vom Buchwert zählen.
            if(room.Battery!=null)(unmatched??=[]).Add(id);  // ↳ Auch ein vollständig abgeschriebener Speicher gehört noch zum Schuppen.
        foreach(var a in b.Assets){  // ↳ Zu jeder Anlage erst die gemeinsamen Wertgrenzen prüfen.
            if(a==null||a.Kind==null||AssetClass(a.Kind)=="Sonstiges"||a.Name is not {Length:<=60}||a.Day<1||a.Day>f.Day+6||  // ↳ Liefert false, falls a==null||a.Kind==null||AssetClass(a.Kind…
               a.Cost<=0||!SoundAmount(a.Cost)||a.Life<0||a.Life>2000||(a.Life>0)!=(AssetYears(a.Kind)>0)||a.Site<0||a.Site>=f.Next)return false;  // ↳ Verknüpft die Teilausdrücke mit <=
            if(a.Name!=BatteryAssetName)continue;  // ↳ Für frühere Einbauten ohne Speicher gelten die bisherigen Regeln.
            int seasons=4*AssetYears("technik");  // ↳ Die Saisonlänge beim Kauf kann von der heutigen abweichen.
            if(a.Kind!="technik"||a.Day<b.Since||a.Day>f.Day||unmatched?.Remove(a.Site)!=true||  // ↳ Die Karte muss genau einmal zu einem tatsächlich eingebauten Speicher passen.
               a.Life!=7*seasons&&a.Life!=14*seasons&&a.Life!=28*seasons)return false;  // ↳ Den gebuchten Kaufwert beibehalten und nur zulässige Nutzungsdauern annehmen.
        }  // ↳ Fehlende oder doppelte Zuordnungen dürfen nicht durch andere Standorte ausgeglichen werden.
        if(unmatched is {Count:>0})return false;  // ↳ Für jeden eingebauten Speicher wird eine eigene Anlagenkarte benötigt.
        int previous=b.Since-1;  // ↳ Initialisiert previous mit b.Since-1
        foreach(var row in b.Days){  // ↳ Verarbeitet jedes row aus b.Days
            if(row==null||row.Day<=previous||row.Day>f.Day||!SoundAmount(row.Labour)||!SoundAmount(row.Written)||!SoundAmount(row.Returned)||  // ↳ Liefert false, falls row==null||row.Day<=previous||row.Day>f…
               !SoundAmount(row.Depreciation)||!SoundAmount(row.Disposal)||!SoundParts(row.Stocked,64)||!SoundParts(row.Invested,64)||  // ↳ Ergänzt die Bedingung row==null||row.Day<=previous||row.Day>f…
               !SoundLines(row.Products))return false;  // ↳ Ergänzt die Bedingung row==null||row.Day<=previous||row.Day>f…
            previous=row.Day;  // ↳ Setzt previous auf row.Day
        }  // ↳ Ende von Schleife über b.Days
        previous=f.Day;  // ↳ Setzt previous auf f.Day
        foreach(var note in b.Notes){  // ↳ Verarbeitet jedes note aus b.Notes
            if(note==null||note.Day>previous||note.Day<b.Since||note.K==null||!Produce(note.K)||note.Units<0||!SoundAmount(note.Value)||  // ↳ Liefert false, falls note==null||note.Day>previous||note…
               !SoundAmount(note.Cost)||note.Via is not {Length:<=24}||note.Buyer<0)return false;  // ↳ Ergänzt die Bedingung note==null||note.Day>previous||note.Day<b…
            previous=note.Day;  // ↳ Setzt previous auf note.Day
        }  // ↳ Ende von Schleife über b.Notes
        return true;  // ↳ Liefert true
    }  // ↳ Ende von ValidCostBook
}  // ↳ Ende von Valley
