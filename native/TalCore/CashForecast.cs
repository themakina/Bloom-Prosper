using Bloom;
namespace Tal;

// Prognose der Betriebsrechnung. A forecast reads the farm and never books, plans or reserves.
// Fixed payments are what the farm has already decided: planned shifts, loan instalments, the
// cooling of the store and the nightly premium of a crop insurance. The harvest is what each bed may bring at the earliest, valued at
// today's market price. Low assumes that nothing is sold, High that store and harvest are.
public sealed record ForecastDay(int Day,decimal Wages,decimal Instalment,decimal Interest,decimal Cooling,decimal Cover,
    int Beds,int Units,decimal Harvest,decimal HarvestCost,int Expiring,decimal Depreciation,decimal Low,decimal High)
{
    public decimal Fixed=>Wages+Instalment+Interest+Cooling+Cover;
}
public sealed record MoneyForecast(int Day,decimal Cash,int StockUnits,decimal Stock,decimal StockCost,bool Recovery,
    IReadOnlyList<ForecastDay> Days)
{
    public int Last=>Days[^1].Day;
    public decimal Wages=>Days.Sum(d=>d.Wages);
    public decimal Instalments=>Days.Sum(d=>d.Instalment);
    public decimal Interest=>Days.Sum(d=>d.Interest);
    public decimal Cooling=>Days.Sum(d=>d.Cooling);
    public decimal Cover=>Days.Sum(d=>d.Cover);
    public decimal Fixed=>Days.Sum(d=>d.Fixed);
    public int Beds=>Days.Sum(d=>d.Beds);
    public int Units=>Days.Sum(d=>d.Units);
    public decimal Harvest=>Days.Sum(d=>d.Harvest);
    public decimal HarvestCost=>Days.Sum(d=>d.HarvestCost);
    public int Expiring=>Days.Sum(d=>d.Expiring);
    public decimal Depreciation=>Days.Sum(d=>d.Depreciation);
    public decimal Low=>Days[^1].Low;
    public decimal High=>Days[^1].High;
    // The first evening on which the planned payments exceed the cash if nothing is sold until then.
    public ForecastDay? Short=>Days.FirstOrDefault(d=>d.Low<0);
    // Result of the period if store and harvest sell at today's market price.
    public decimal Result=>Stock-StockCost+Harvest-HarvestCost-Wages-Cooling-Cover-Interest-Depreciation;
}
// What a night expected of the evening of the day it opened, and of the evening six days later.
public sealed record ForecastNote(int Day,decimal Low,decimal High,decimal Fixed,decimal WeekLow,decimal WeekHigh);
// A closed day against its note. Paid are the fixed payments that were really booked.
public sealed record ForecastCheck(int Day,decimal Low,decimal High,decimal Planned,decimal Actual,decimal Income,decimal Paid,
    decimal Other,decimal Borrowed,AmountLine[] Extras)
{
    public int Verdict=>Actual<Low?-1:Actual>High?1:0;
}
public sealed record WeekCheck(int From,int Day,decimal Low,decimal High,decimal Actual)
{
    public int Verdict=>Actual<Low?-1:Actual>High?1:0;
}

public sealed partial class Valley
{
    public const int ForecastDays=7,ForecastNotes=14;
    // Mira on her standing days is a fixed payment as well. A day booked by hand counts here too.
    static readonly string[] FixedAccounts=["Löhne","Aushilfe","Kühlstrom","Kreditzinsen",CropCover.Premium];

    // The earliest day a bed can be harvested: every missing night of growth still has to come.
    public int RipeDay(Tile bed)=>F.Day+Math.Max(0,bed.Definition.Days-bed.Age);
    // The wage that the roster books when the shift begins, decided exactly as BeginShift decides it.
    decimal WageDue(Worker w,int day){
        if(PlannedShift(w,day) is not {} plan)return 0;
        if(day>F.Day)return ShiftWage(w.Rate,plan.Minutes);
        if(w.Seen==day||w.Paid==day)return 0;
        int late=(int)Math.Ceiling(F.Minutes)-plan.Start;
        int minutes=plan.Kind=="Schicht"&&late>1?plan.Minutes-late:plan.Minutes;
        return minutes<30?0:ShiftWage(w.Rate,minutes);
    }
    // Goods valued as if they went to the market today, one after the other. Every further piece
    // of a product meets a fuller market, so a large store is never valued at the first price.
    decimal MarketWorth(Dictionary<string,int> valued,string k,int q,int n){
        if(n<=0||q is <0 or >2||!F.Market.ContainsKey(k)||!Content.Goods.ContainsKey(k))return 0;
        int from=valued.GetValueOrDefault(k);
        valued[k]=from+n;
        decimal sum=0;
        for(int i=0;i<n;i++)sum+=Game.Price(k,q,from+i);
        return sum;
    }
    // A recovery plan takes half of the cash above the protected amount, as CloseCredit does.
    static (decimal Principal,decimal Interest) Recover(decimal cash,ref decimal carry,ref decimal debt){
        decimal payment=Math.Min(carry+debt,Euro.Round(Math.Max(0,cash-Financing.ProtectedCash)/2));
        decimal charge=Math.Min(carry,payment),principal=payment-charge;
        carry-=charge;debt-=principal;
        return (principal,charge);
    }

    public MoneyForecast Forecast(int days=ForecastDays){
        if(days is <1 or >28)throw new ArgumentOutOfRangeException(nameof(days));
        var book=Books;
        int today=F.Day,last=today+days-1;
        var loan=S.Finance?.Loan;
        bool recovery=loan is {Crisis:not 0};
        var dues=loan==null||recovery?[]:loan.Schedule(today).Select(d=>d with{Day=Math.Max(d.Day,today)}).Where(d=>d.Day<=last).ToArray();
        decimal lowCarry=loan?.Carry??0,lowDebt=loan?.Principal??0,highCarry=lowCarry,highDebt=lowDebt;
        var cooled=CoolingPlan().Where(q=>q.Enabled).ToDictionary(q=>q.Site);
        decimal night=cooled.Values.Sum(q=>q.Cost);
        Dictionary<string,int> valued=new(StringComparer.Ordinal);
        decimal worth=0;int stored=0;
        foreach(var g in S.Lots.GroupBy(l=>(l.K,l.Q)).OrderBy(g=>g.Key.K,StringComparer.Ordinal).ThenBy(g=>g.Key.Q)){
            int n=g.Sum(l=>l.N);
            decimal value=MarketWorth(valued,g.Key.K,g.Key.Q,n);
            if(value>0){worth+=value;stored+=n;}
        }
        decimal held=S.Lots.Select(l=>l.Origin).Distinct().Sum(id=>book.Lots.GetValueOrDefault(id)?.Value??0);
        var ripe=F.Tiles.Where(t=>t.Bed&&t.Crop!="").Select(t=>(Bed:t,Day:RipeDay(t))).Where(x=>x.Day<=last)
            .Select(x=>(x.Bed,x.Day,Units:Game.HarvestUnits(x.Bed),Grade:Game.Grade(x.Bed))).ToArray();
        // The policy charges every insured bed for each night it still grows, as CoverNight does.
        var insured=F.Tiles.Select(t=>(Bed:t,Premium:CoverPremium(t))).Where(x=>x.Premium>0).Select(x=>(Until:RipeDay(x.Bed),x.Premium)).ToArray();
        // Shelf life as the labels and the running cooling leave it while the store stays as it is.
        // A cooled lot gains its extra days night by night, exactly as CoolAtDusk grants them.
        int[] expiring=new int[days];
        foreach(var l in S.Lots){
            int inside=cooled.ContainsKey(l.Store)?InRoom(l):0;
            if(l.N>inside&&l.Until<=last)expiring[Math.Max(l.Until,today)-today]+=l.N-inside;
            if(inside<=0)continue;
            int until=l.Until,credit=l.Cooling,cap=ExtraLimit(l)*3,mode=Cold(l.Store)!.Mode;
            for(int day=today;day<=last;day++){
                int next=Math.Max(credit,Math.Min(credit+mode,cap));
                until+=next/3-credit/3;credit=next;
                if(until<=day){expiring[day-today]+=inside;break;}
            }
        }
        var list=new List<ForecastDay>(days);
        decimal low=F.Money,high=F.Money+worth;
        for(int day=today;day<=last;day++){
            decimal wages=Crew.Sum(w=>WageDue(w,day))+MiraDue(day);
            var beds=ripe.Where(x=>x.Day==day).ToArray();
            decimal harvest=beds.GroupBy(x=>(x.Bed.Crop,x.Grade)).OrderBy(g=>g.Key.Crop,StringComparer.Ordinal).ThenBy(g=>g.Key.Grade)
                .Sum(g=>MarketWorth(valued,g.Key.Crop,g.Key.Grade,g.Sum(x=>x.Units)));
            decimal cost=beds.Sum(x=>book.Centres.GetValueOrDefault(x.Bed.Id)?.Value??0);
            decimal wear=book.Assets.Sum(a=>a.Worn(day)-a.Worn(day-1));
            decimal cover=insured.Where(x=>day<x.Until).Sum(x=>x.Premium);
            low-=wages+night+cover;high+=harvest-wages-night-cover;
            var due=recovery?Recover(low,ref lowCarry,ref lowDebt):
                (Principal:dues.Where(d=>d.Day==day).Sum(d=>d.Principal),Interest:dues.Where(d=>d.Day==day).Sum(d=>d.Interest));
            var top=recovery?Recover(high,ref highCarry,ref highDebt):due;
            low-=due.Principal+due.Interest;high-=top.Principal+top.Interest;
            list.Add(new(day,wages,due.Principal,due.Interest,night,cover,beds.Length,beds.Sum(x=>x.Units),harvest,cost,expiring[day-today],wear,low,high));
        }
        return new(today,F.Money,stored,worth,held,recovery,list);
    }

    static string Pieces(int n)=>$"{n} Stück";
    static string BedCount(int n)=>n==1?"1 Beet":$"{n} Beete";
    // The forecast in sentences. Every figure is one of the forecast itself.
    public IReadOnlyList<string> ExplainForecast(MoneyForecast f){
        List<string> text=[];
        string until=$"Tag {f.Last}",span=f.Days.Count==1?"des Tages":$"der {f.Days.Count} Tage";
        if(f.Recovery)text.Add($"Der Hof ist in der Sanierung. Die Bank nimmt jeden Abend die Hälfte der Kasse über {Euro.Show(Financing.ProtectedCash)}, bis der Kredit getilgt ist.");
        if(f.Fixed==0)text.Add($"Bis {until} stehen keine festen Zahlungen an.");
        else{
            List<string> parts=[];
            decimal mira=f.Days.Sum(d=>MiraDue(d.Day));
            if(f.Wages>0)parts.Add($"Löhne {Euro.Show(f.Wages)}"+(mira>0?$", davon Mira an festen Tagen {Euro.Show(mira)}":""));
            if(f.Instalments+f.Interest>0)parts.Add($"Kredit {Euro.Show(f.Instalments+f.Interest)}"+(f.Interest>0?$", davon {Euro.Show(f.Interest)} Zinsen":""));
            if(f.Cooling>0)parts.Add($"Kühlstrom {Euro.Show(f.Cooling)}");
            if(f.Cover>0)parts.Add($"Ernteversicherung {Euro.Show(f.Cover)}");
            text.Add($"Bis {until} stehen feste Zahlungen von {Euro.Show(f.Fixed)} an: {string.Join(" · ",parts)}.");
        }
        text.Add(f.Short is {} gap?$"Ohne Verkäufe reicht die Kasse nicht. Am Abend von Tag {gap.Day} fehlen {Euro.Show(-gap.Low)}. Dann fällt eine Schicht aus"+(f.Cover>0?", eine Rate bleibt offen oder die Ernteversicherung endet.":" oder eine Rate bleibt offen."):
            $"Ohne Verkäufe bleiben am Abend von {until} {Euro.Show(f.Low)} in der Kasse.");
        if(f.StockUnits>0)text.Add($"Im Lager liegen {Pieces(f.StockUnits)}. Zum heutigen Marktpreis sind das {Euro.Show(f.Stock)} bei {Euro.Show(f.StockCost)} Herstellkosten.");
        text.Add(f.Units>0?$"Bis {until} {(f.Beds==1?"kann":"können")} frühestens {BedCount(f.Beds)} reif werden: {Pieces(f.Units)}, zum heutigen Marktpreis {Euro.Show(f.Harvest)} bei bisher {Euro.Show(f.HarvestCost)} Herstellkosten.":
            $"Bis {until} wird kein Beet reif.");
        if(f.Stock+f.Harvest>0)text.Add($"Verkaufst du Lager und Ernte zum heutigen Marktpreis, stehen am Abend von {until} {Euro.Show(f.High)} in der Kasse. Das Ergebnis {span} läge dann bei {Euro.Show(f.Result,true)}"+
            (f.Depreciation>0?$", {Euro.Show(f.Depreciation)} Abschreibung eingerechnet.":"."));
        if(f.Expiring>0)text.Add($"Bis {until} läuft bei {Pieces(f.Expiring)} im Lager die Haltbarkeit ab, die laufende Kühlung schon eingerechnet.");
        text.Add("Die Prognose bucht und reserviert nichts. Sie rechnet mit dem Dienstplan, Miras festen Tagen, dem Kühlstrom und dem Marktpreis von heute und mit Beeten, die jede Nacht genug Wasser haben.");
        return text;
    }

    // Each night notes what the new day and the new week should leave in the till.
    void NoteForecast(){
        var notes=Books.Outlooks??=[];
        var f=Forecast();
        var first=f.Days[0];
        notes.RemoveAll(n=>n.Day>=F.Day);
        notes.Add(new(F.Day,first.Low,first.High,first.Fixed,f.Low,f.High));
        if(notes.Count>ForecastNotes)notes.RemoveRange(0,notes.Count-ForecastNotes);
    }
    public IReadOnlyList<ForecastNote> ForecastHistory=>S.Books?.Outlooks is {} notes?notes:[];
    // The evening of a noted day is read from its report. Nothing is kept twice.
    public IReadOnlyList<ForecastCheck> ForecastChecks(){
        List<ForecastCheck> list=[];
        foreach(var note in ForecastHistory){
            if(F.Reports.Find(r=>r.Day==note.Day) is not {} report)continue;
            var log=report.Log;
            decimal paid=FixedAccounts.Sum(a=>log.Expense.GetValueOrDefault(a));
            var extras=log.Expense.Where(e=>e.Value>0&&!FixedAccounts.Contains(e.Key)).OrderByDescending(e=>e.Value)
                .ThenBy(e=>e.Key,StringComparer.Ordinal).Take(3).Select(e=>new AmountLine(e.Key,e.Value)).ToArray();
            list.Add(new(note.Day,note.Low,note.High,note.Fixed,report.Money,log.Gain,paid+log.Repaid,log.Cost-paid,log.Borrowed,extras));
        }
        return list;
    }
    public IReadOnlyList<WeekCheck> WeekChecks(){
        List<WeekCheck> list=[];
        foreach(var note in ForecastHistory)
            if(F.Reports.Find(r=>r.Day==note.Day+ForecastDays-1) is {} report)
                list.Add(new(note.Day,report.Day,note.WeekLow,note.WeekHigh,report.Money));
        return list;
    }
    public string ExplainCheck(ForecastCheck c){
        string text=c.Verdict switch{
            0=>$"Tag {c.Day} schloss mit {Euro.Show(c.Actual)} in der erwarteten Spanne von {Euro.Show(c.Low)} bis {Euro.Show(c.High)}.",
            <0=>$"Tag {c.Day} schloss mit {Euro.Show(c.Actual)} unter der erwarteten Spanne ab {Euro.Show(c.Low)}.",
            _=>$"Tag {c.Day} schloss mit {Euro.Show(c.Actual)} über der erwarteten Spanne bis {Euro.Show(c.High)}."};
        if(c.Income>0)text+=$" Einnahmen {Euro.Show(c.Income)}.";
        if(c.Paid==c.Planned){if(c.Paid>0)text+=$" Feste Zahlungen wie geplant {Euro.Show(c.Paid)}.";}
        else text+=$" Feste Zahlungen {Euro.Show(c.Paid)} statt geplanter {Euro.Show(c.Planned)}.";
        if(c.Other>0)text+=$" Weitere Ausgaben {Euro.Show(c.Other)}"+
            (c.Extras.Length>0?$" ({string.Join(", ",c.Extras.Select(x=>$"{x.Name} {Euro.Show(x.Amount)}"))})":"")+".";
        if(c.Borrowed>0)text+=$" Neuer Kredit {Euro.Show(c.Borrowed)}.";
        return text;
    }
    static bool SoundForecasts(CostBook b,int day){
        if(b.Outlooks is not {} notes)return true;
        if(notes.Count is 0 or >ForecastNotes)return false;
        int previous=b.Since;
        foreach(var note in notes){
            if(note==null||note.Day<=previous||note.Day>day||!SoundTotal(note.Low)||!SoundTotal(note.High)||!SoundAmount(note.Fixed)||
               !SoundTotal(note.WeekLow)||!SoundTotal(note.WeekHigh))return false;
            previous=note.Day;
        }
        return true;
    }
}
