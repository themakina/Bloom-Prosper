using Bloom;
namespace Tal;

// Read-only statements of the Betriebsrechnung. Every figure is derived from the daybook
// and the cost books. Nothing here is saved or booked.
public sealed record AmountLine(string Name,decimal Amount);
public sealed record ProductResult(string K,string Name,int Sold,decimal Revenue,AmountLine[] Costs,decimal Wage,
    int Lost,decimal Loss,int Own,decimal OwnCost,int Stored,decimal StoredCost)
{
    public decimal Cost=>Costs.Sum(c=>c.Amount);
    public decimal Margin=>Revenue-Cost-Wage;
    public decimal UnitRevenue=>Sold==0?0:Euro.Round(Revenue/Sold);
    public decimal UnitCost=>Sold==0?0:Euro.Round((Cost+Wage)/Sold);
    public decimal UnitMargin=>Sold==0?0:Euro.Round(Margin/Sold);
    public int Percent=>Revenue<=0?0:(int)Math.Round(Margin*100/Revenue);
    public bool Active=>Sold>0||Lost>0||Own>0||Revenue>0||Loss>0;
}
public sealed record EarningsReport(int From,int To,decimal Revenue,decimal Other,AmountLine[] CostOfSales,decimal Wage,
    decimal Losses,decimal IdleLabour,AmountLine[] Running,decimal Depreciation,decimal Disposal,decimal Interest,
    decimal Invested,decimal StockChange,decimal Funding,decimal CashChange,decimal Cash)
{
    public decimal Goods=>CostOfSales.Sum(x=>x.Amount);
    public decimal Contribution=>Revenue-Goods-Wage;
    public decimal Overheads=>Running.Sum(x=>x.Amount);
    public decimal Result=>Contribution-Losses-IdleLabour-Overheads-Depreciation-Disposal+Other-Interest;
}
public sealed record BalanceSheet(decimal Cash,decimal Supplies,decimal Growing,decimal Goods,AmountLine[] Fixed,decimal Debt,
    decimal Opening,decimal Earned,decimal Unexplained,int Since)
{
    public decimal Assets=>Fixed.Sum(x=>x.Amount);
    public decimal Total=>Cash+Supplies+Growing+Goods+Assets;
    public decimal Equity=>Total-Debt;
}
public sealed record AssetLine(string Kind,string Name,int Day,decimal Cost,decimal Worn,int Life,int Left,int Site)
{
    public decimal Worth=>Cost-Worn;
    // Small items bought within one week share an entry. Its day is the last day of that week.
    public bool Collective=>Site==0&&Valley.CollectiveAsset(Kind);
}

public sealed partial class Valley
{
    static readonly string[] SalesAccounts=["Markt","Direktverkauf","Lieferungen"];
    static readonly string[] AssetOrder=["land","bau","technik","wege","ausstattung","geraet","material","baum","pflanze","tier"];
    public const int BookWindow=BookDays;
    public int BooksSince=>Books.Since;
    public static string ProductName(string k)=>Content.Goods.TryGetValue(k,out var good)?good.Name:k;

    int FirstBookDay(int days)=>Math.Max(Books.Since,days<=0?Books.Since:F.Day-days+1);

    // days: 1 is today, n is today and the n-1 days before, 0 is everything since the books were opened.
    public IReadOnlyList<ProductResult> ProductResults(int days=0){
        var book=Books;
        Dictionary<string,ProductLine> sums=[];
        void Merge(string k,ProductLine line,decimal wage){
            var sum=LineOf(sums,k);
            sum.Sold+=line.Sold;sum.Lost+=line.Lost;sum.Own+=line.Own;
            sum.Revenue+=line.Revenue;sum.Wage+=wage;sum.Loss+=line.Loss;sum.OwnCost+=line.OwnCost;
            foreach(var (part,amount) in line.Parts)Tally(sum.Parts,part,amount);
        }
        var open=CostRow(F.Day,false);
        var pending=WageShares(open,F.Log);
        if(days<=0){
            foreach(var (k,line) in book.Totals)Merge(k,line,line.Wage+pending.GetValueOrDefault(k));
        }else{
            int first=FirstBookDay(days);
            foreach(var row in book.Days.Where(x=>x.Day>=first))
                foreach(var (k,line) in row.Products)
                    Merge(k,line,line.Wage+(row==open?pending.GetValueOrDefault(k):0));
        }
        foreach(var pool in book.Lots.Values)if(Produce(pool.K))LineOf(sums,pool.K);
        return sums.Select(p=>new ProductResult(p.Key,ProductName(p.Key),p.Value.Sold,p.Value.Revenue,
                p.Value.Parts.Select(x=>new AmountLine(x.Key,x.Value)).OrderByDescending(x=>x.Amount).ThenBy(x=>x.Name,StringComparer.Ordinal).ToArray(),
                p.Value.Wage,p.Value.Lost,p.Value.Loss,p.Value.Own,p.Value.OwnCost,
                S.Lots.Where(l=>l.K==p.Key).Sum(l=>l.N),book.Lots.Values.Where(x=>x.K==p.Key).Sum(x=>x.Value)))
            .OrderByDescending(r=>r.Revenue).ThenByDescending(r=>r.StoredCost).ThenBy(r=>r.Name,StringComparer.Ordinal).ToList();
    }
    public ProductResult? ProductResultOf(string k,int days=0)=>ProductResults(days).FirstOrDefault(r=>r.K==k);

    public EarningsReport Earnings(int days){
        if(days<1||days>BookDays+1)throw new ArgumentOutOfRangeException(nameof(days));
        int first=FirstBookDay(days);
        decimal revenue=0,other=0,labour=0,assigned=0,wage=0,losses=0,wear=0,disposal=0,interest=0,invested=0,stocked=0,gone=0,funding=0,cash=0;
        Dictionary<string,decimal> goods=[],running=[];
        for(int day=first;day<=F.Day;day++){
            var log=LogOf(day);
            var row=CostRow(day,false);
            if(log!=null){
                foreach(var (name,value) in log.Income)
                    if(SalesAccounts.Contains(name))revenue+=value;else other+=value;
                foreach(var (name,value) in log.Expense){
                    if(name is "Aushilfe" or "Löhne")labour+=value;
                    else if(name=="Kreditzinsen")interest+=value;
                    else{
                        decimal rest=value-(row?.Stocked.GetValueOrDefault(name)??0)-(row?.Invested.GetValueOrDefault(name)??0);
                        if(rest!=0)Tally(running,name,rest);
                    }
                }
                funding+=log.Funding;cash+=log.Gain-log.Cost+log.Funding;
            }
            if(row==null)continue;
            var pending=day==F.Day&&log!=null?WageShares(row,log):null;
            foreach(var (k,line) in row.Products){
                foreach(var (part,amount) in line.Parts)Tally(goods,part,amount);
                wage+=line.Wage+(pending?.GetValueOrDefault(k)??0);
                losses+=line.Loss+line.OwnCost;
            }
            losses+=row.Written;assigned+=row.Labour;wear+=row.Depreciation;disposal+=row.Disposal;
            // BP-065.23 · A refund counts only with what it exceeds or misses the book value of the returned supplies.
            other-=row.Returned;
            invested+=row.Invested.Values.Sum();stocked+=row.Labour+row.Stocked.Values.Sum();gone+=row.Out;
        }
        AmountLine[] Rows(Dictionary<string,decimal> values)=>values.Where(p=>p.Value!=0).Select(p=>new AmountLine(p.Key,p.Value))
            .OrderByDescending(x=>x.Amount).ThenBy(x=>x.Name,StringComparer.Ordinal).ToArray();
        return new(first,F.Day,revenue,other,Rows(goods),wage,losses,labour-assigned-wage,Rows(running),wear,disposal,interest,
            invested,stocked-gone,funding,cash,F.Money);
    }

    public BalanceSheet Balance(){
        var book=Books;
        var groups=book.Assets.GroupBy(a=>a.Kind).ToDictionary(g=>g.Key,g=>g.Sum(a=>a.Worth(book.Closed)));
        var lines=AssetOrder.Where(groups.ContainsKey).Select(kind=>new AmountLine(AssetClass(kind),groups[kind])).ToArray();
        decimal earned=book.Earned;
        for(int day=book.Closed+1;day<=F.Day;day++)earned+=DayResult(day);
        decimal cash=F.Money,supplies=book.Inputs.Values.Sum(),growing=book.Centres.Values.Sum(p=>p.Value),
            goods=book.Lots.Values.Sum(p=>p.Value),debt=Bank.Loan?.Principal??0;
        decimal equity=cash+supplies+growing+goods+lines.Sum(x=>x.Amount)-debt;
        return new(cash,supplies,growing,goods,lines,debt,book.Opening,earned,equity-book.Opening-earned,book.Since);
    }

    public IReadOnlyList<AssetLine> AssetRegister(){
        var book=Books;
        return book.Assets.Select(a=>new AssetLine(a.Kind,a.Name,a.Day,a.Cost,a.Worn(book.Closed),a.Life,
                a.Life<=0?0:a.Life-Math.Clamp(book.Closed-a.Day,0,a.Life),a.Site))
            .OrderBy(a=>Array.IndexOf(AssetOrder,a.Kind)).ThenBy(a=>a.Day).ThenBy(a=>a.Name,StringComparer.Ordinal).ToList();
    }
    public IReadOnlyList<SaleNote> SaleNotes(string? k=null)=>Books.Notes.Where(n=>k==null||n.K==k).ToList();
    // What the pieces of this lot have cost so far.
    public decimal CostOf(Lot lot){
        if(!Books.Lots.TryGetValue(lot.Origin,out var pool))return 0;
        int of=S.Lots.Where(l=>l.Origin==lot.Origin).Sum(l=>l.N);
        return of<=0||lot.N>=of?pool.Value:Euro.Round(pool.Value*lot.N/of);
    }
    public IReadOnlyList<AmountLine> GrowingCosts()=>Books.Centres.Where(p=>p.Value.Value>0)
        .GroupBy(p=>p.Value.K).Select(g=>new AmountLine(g.Key==""?"Ohne Kultur":ProductName(g.Key),g.Sum(p=>p.Value.Value)))
        .OrderByDescending(x=>x.Amount).ThenBy(x=>x.Name,StringComparer.Ordinal).ToList();
    public IReadOnlyList<AmountLine> SupplyCosts()=>Books.Inputs.Where(p=>p.Value>0)
        .Select(p=>new AmountLine(RangeGoods.TryGetValue(p.Key,out var article)?article.Name+(article.Kind==SupplyKind.Saatgut?" (Saat)":""):p.Key,p.Value))
        .OrderByDescending(x=>x.Amount).ThenBy(x=>x.Name,StringComparer.Ordinal).ToList();

    // Plain sentences from the booked figures. The same text serves the Hofbuch and the tests.
    public IReadOnlyList<string> ExplainProduct(string k,int days=0){
        List<string> text=[];
        if(ProductResultOf(k,days) is not {} r||!r.Active&&r.Stored==0){
            text.Add("Für dieses Produkt gibt es im Zeitraum noch keine Buchung.");
            return text;
        }
        string name=r.Name;
        if(r.Sold>0){
            // The answer to "Warum?" comes first, the figures behind it follow.
            decimal largest=r.Costs.Length==0?0:r.Costs[0].Amount;
            string block=r.Wage>largest?"der Verkaufslohn":r.Costs.Length==0?"":r.Costs[0].Name;
            if(r.Margin<0)text.Add($"{name} bringt Verlust, weil ein Stück {Euro.Show(r.UnitCost)} kostet und nur {Euro.Show(r.UnitRevenue)} einbringt."+
                (block==""?"":$" Größter Posten ist {block}."));
            else if(r.Margin>0)text.Add($"{name} bringt Gewinn, weil ein Stück {Euro.Show(r.UnitRevenue)} einbringt und {Euro.Show(r.UnitCost)} kostet."+
                (block==""?"":$" Größter Posten ist {block}."));
            else text.Add($"{name} trägt gerade die eigenen Kosten.");
            text.Add($"Erlös {Euro.Show(r.Revenue)} für {r.Sold} Stück, das sind {Euro.Show(r.UnitRevenue)} je Stück.");
            text.Add(r.Costs.Length==0?"Herstellkosten 0,00 €: Für diese Ware wurde nichts Zugekauftes verbraucht.":
                $"Herstellkosten {Euro.Show(r.Cost)}: "+string.Join(", ",r.Costs.Select(c=>$"{c.Name} {Euro.Show(c.Amount)}"))+".");
            if(r.Wage>0)text.Add($"Verkaufslohn {Euro.Show(r.Wage)}: Miras Schicht, verteilt auf die von ihr verkauften Stücke.");
            text.Add($"Deckungsbeitrag {Euro.Show(r.Margin,true)}, das sind {Euro.Show(r.UnitMargin,true)} je Stück oder {r.Percent} % vom Erlös.");
        }else text.Add("Im Zeitraum wurde nichts verkauft.");
        if(r.Lost>0||r.Loss>0)text.Add($"Verdorben oder ausgefallen: {r.Lost} Stück mit {Euro.Show(r.Loss)} Herstellkosten."+
            (r.Loss>0&&r.Margin>0&&r.Loss>=r.Margin?" Der Verderb zehrt den Deckungsbeitrag auf.":""));
        if(r.Own>0)text.Add($"Selbst verbraucht oder zur Dorfschau gegeben: {r.Own} Stück mit {Euro.Show(r.OwnCost)} Herstellkosten.");
        if(r.Stored>0)text.Add($"Im Lager: {r.Stored} Stück mit {Euro.Show(r.StoredCost)} Herstellkosten.");
        return text;
    }

    static bool SoundAmount(decimal value)=>value>=0&&value<=1_000_000_000_000m&&value==Euro.Round(value);
    static bool SoundTotal(decimal value)=>Math.Abs(value)<=1_000_000_000_000m&&value==Euro.Round(value);
    static bool SoundParts(Dictionary<string,decimal>? parts,int limit=24)=>parts!=null&&parts.Count<=limit&&
        parts.All(p=>p.Key is {Length:>0 and <=40}&&SoundAmount(p.Value));
    static bool SoundLines(Dictionary<string,ProductLine>? lines)=>lines!=null&&lines.All(p=>Produce(p.Key)&&p.Value is {} l&&
        l.Sold>=0&&l.Lost>=0&&l.Own>=0&&l.Helper>=0&&SoundAmount(l.Revenue)&&SoundAmount(l.Wage)&&SoundAmount(l.Loss)&&
        SoundAmount(l.OwnCost)&&SoundParts(l.Parts));
    static bool SoundPools(Dictionary<int,CostPool>? pools,int next)=>pools!=null&&pools.Count<=8192&&pools.All(p=>p.Key>0&&p.Key<next&&
        p.Value is {K:not null} pool&&(pool.K==""||Produce(pool.K))&&SoundParts(pool.Parts));
    // Shape and bounds only. Honest play can never violate them, so saving never fails here.
    internal static bool ValidCostBook(State s){
        if(s.Books is not {} b)return true;
        var f=s.Farm;
        if(b.Since<1||b.Since>f.Day||b.Closed<b.Since-1||b.Closed>=f.Day||!SoundTotal(b.Opening)||!SoundTotal(b.Earned)||
           b.Inputs==null||b.Inputs.Count>256||b.Assets==null||b.Assets.Count>8192||b.Days==null||b.Days.Count>BookDays+2||
           b.Notes==null||b.Notes.Count>NoteLimit||!SoundLines(b.Totals)||!SoundPools(b.Centres,f.Next)||!SoundPools(b.Lots,f.Next)||!SoundForecasts(b,f.Day))return false;
        foreach(var (key,value) in b.Inputs)
            if(!(Content.Crop(key)||f.Items.ContainsKey(key)||Library.Packaging.ContainsKey(key))||!SoundAmount(value))return false;
        foreach(var a in b.Assets)
            if(a==null||a.Kind==null||AssetClass(a.Kind)=="Sonstiges"||a.Name is not {Length:<=60}||a.Day<1||a.Day>f.Day+6||
               a.Cost<=0||!SoundAmount(a.Cost)||a.Life<0||a.Life>2000||(a.Life>0)!=(AssetYears(a.Kind)>0)||a.Site<0||a.Site>=f.Next)return false;
        int previous=b.Since-1;
        foreach(var row in b.Days){
            if(row==null||row.Day<=previous||row.Day>f.Day||!SoundAmount(row.Labour)||!SoundAmount(row.Written)||!SoundAmount(row.Returned)||
               !SoundAmount(row.Depreciation)||!SoundAmount(row.Disposal)||!SoundParts(row.Stocked,64)||!SoundParts(row.Invested,64)||
               !SoundLines(row.Products))return false;
            previous=row.Day;
        }
        previous=f.Day;
        foreach(var note in b.Notes){
            if(note==null||note.Day>previous||note.Day<b.Since||note.K==null||!Produce(note.K)||note.Units<0||!SoundAmount(note.Value)||
               !SoundAmount(note.Cost)||note.Via is not {Length:<=24}||note.Buyer<0)return false;
            previous=note.Day;
        }
        return true;
    }
}
