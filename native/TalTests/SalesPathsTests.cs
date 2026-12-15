using Tal;
using System.Diagnostics;
using System.Text.Json;

public static partial class LogisticsTests
{
    static void SalesPaths(){
        var v=Valley.Create(263);v.F.Money=520;
        Yes(v.Build("stand",new(0,5)));
        var stall=v.At(new(0,5))!;
        int cold=Build(v,new(4,3));
        var manual=new Shipment(0,Valley.Village,6);
        Check(v.CompareSales(manual).Options.Count==0&&v.CompareSales(manual with{Limit=7}).Options.Count==0,
            "Leerer oder zu großer Vergleich");
        int first=Supply(v,"apple",6),second=Supply(v,"apple",2);
        var saved=ValleyStore.Encode(v);
        var proposal=manual with{Lot=first};
        var list=v.CompareSales(proposal);
        bool Door(SalePath o)=>o.Delivery!=null;
        Check(list.Options.Any(Door)&&list.Options.Count(t=>!Door(t))==2,"Markt und eigener Stand im Vergleich");
        Check(list.Options.All(t=>t.Stock.All(i=>i==first)&&t.Count<=6&&t.Value>0),"Falsche Ware in Vergleich");
        Check(v.CompareSales(manual with{Lot=second}).Options.All(Door),"Verkauf einer älteren statt gewählter Charge");
        Check(v.CompareSales(proposal with{Mask=0}).Options.Count==0&&v.CompareSales(proposal with{Target=cold}).Options.Count==0,"Verbotene Auswahl");
        var small=v.CompareSales(proposal with{Mask=3});
        Check(small.Options.Count>0&&small.Options.All(o=>Door(o)&&o.Buyers.All(id=>id is 2 or 3)),"Zielwahl");
        var cash=list.Select(PathPriority.Revenue,1440,1);
        var shortWay=list.Select(PathPriority.Distance,1440,1);
        var fast=list.Select(PathPriority.Deadline,1440,1);
        Check(fast.First().Budget==list.Options.Min(o=>o.Budget)&&shortWay.First().Metres==list.Options.Min(o=>o.Metres)&&
            cash.First().Value==list.Options.Max(o=>o.Value),"Vergleichssortierung");
        int window=fast.First().Required;
        Check(fast.Length>1&&list.Select(PathPriority.Expiry,window-1,1).Length==0&&
            list.Select(PathPriority.Revenue,window,1).Length>0&&
            list.Select(PathPriority.Revenue,1440,6).All(o=>o.Count==6),"Zeit- oder Mengenbudget");
        var relax=list.Adapt(window-1,1);
        var max=list.Options.Max(x=>x.Count);
        Check(relax is {FewerUnits:null}&&relax.MoreTime==window&&list.Adapt(window,1)==null&&
            list.Adapt(1440,max+1)?.FewerUnits==max,"Vorgeschlagene Grenzen");
        var exactly=list.Select(PathPriority.Revenue,1440,1,cash[0]);
        Check(exactly.All(o=>o.Stock.Order().SequenceEqual(cash[0].Stock.Order()))&&exactly.Contains(cash[0])&&
            list.Select(PathPriority.Expiry,1440,1,cash[0] with{Stock=[second]}).Length==0,"Identische Ladung");
        Check(saved.SequenceEqual(ValleyStore.Encode(v)),"Vergleich hat gebucht");
        foreach(var option in list.Options){
            var w=ValleyStore.Decode(saved);
            decimal start=w.F.Money;
            Check(!w.TakeSale(option with{Stock=[second]}).Ok,"Falsche Charge angenommen");
            Yes(w.TakeSale(option));
            Check(!w.TakeSale(option).Ok&&w.F.Money==start,"Doppelstart oder vorzeitige Zahlung");
            w=Reload(w);Until(w,()=>!w.Busy);
            Check(w.F.Money==start+option.Value&&w.Stock==8-option.Count&&w.FindLot(second)?.N==2,"Angebot und Übergabe");
            if(option.CounterSale is {} counter)Check(counter.Stall==w.Market.Id||counter.Stall==stall.Id,"Standortbezug");
        }
        var stale=Reload(v);stale.Advance(.1);
        Check(list.Options.All(o=>!stale.TakeSale(o).Ok),"Alte Zusage");
        var tight=v.PlanFreight(proposal);
        v.F.Minutes=1440-tight.Minutes-.11;
        Check(!v.PlanFreight(proposal).CanStart,"Zu knapp vor der letzten Übergabe");
        v.F.Minutes=1440-tight.Budget-.01;
        var safe=v.PlanFreight(proposal);
        int lastDay=v.F.Day;
        Work(v,v.Send(safe));
        Check(v.F.Day==lastDay&&v.S.Flow!.Turnover==tight.Value,"Mit Reserve vor Tagesende");
        v=ValleyStore.Decode(saved);
        v.F.Minutes=1439.95;
        Check(v.CompareSales(proposal).Options.Count==0,"Zu späte Runde");
        v=ValleyStore.Decode(saved);Send(v,new(0,cold,3,Lot:first));
        var relocated=v.CompareSales(new(cold,Valley.Village,3,Lot:first));
        Check(relocated.Options.Count==0,"Unbekannte Charge nach Teilung");
        var refrigerated=v.CompareSales(new(cold,Valley.Village,3));
        Check(refrigerated.Options.Count>0&&refrigerated.Options.All(Door),"Marktverkauf direkt aus Kühlraum");
        Yes(v.Hire());Yes(v.Finish());for(int c=0;c<3;c++)Supply(v,"carp");Yes(v.Finish());Yes(v.Hire());
        var help=manual with{Staff=true};
        var urgent=v.CompareSales(help).Select(PathPriority.Expiry,1440,1);
        Check(urgent[0].Due==3&&urgent.All(t=>t.Staff&&Door(t)),"Fälligkeit und Personal");
        Yes(v.SaveRoute(urgent[0].Delivery!.Options,3));
        Work(v,v.TakeSale(urgent[0]));
        Check(v.S.Trips==1&&v.RouteBook.Single().Completed==1&&v.RouteBook.Single().Revenue==urgent[0].Value,"Eingetragene Runde");
        Console.WriteLine($"OK Absatzwege · {cash.Length} Angebote einzeln nachgeladen und ausgeführt · {cash.First().Value:F2} EUR Höchsterlös · {window} Min. kürzeste Zeit · Mengen, Markt, Stand, Charge, erteilte Ziele und bezahlte Hilfe");
    }

    // Matched initial stock, location and wallets. Follow each objective on
    // a separate copy, measuring projected times against the actual handover.
    public static void PathWindow(int start,int worlds,int years){
        if(start<0||worlds<1||years is <1 or >100)throw new ArgumentOutOfRangeException();
        for(int index=start;index<start+worlds;index++){
            uint seed=unchecked(263u+2654435761u*(uint)index);
            var farm=Valley.Create(seed);farm.F.Money=300;
            var rand=new Random(1923+index);
            for(int i=0;i<400;i++){
                if(farm.Build("stand",new(rand.Next(-10,9),rand.Next(-10,9)),rand.Next(4)).Ok)break;
            }
            Check(farm.S.Sites.Any(x=>x.Owner==0&&x.Kind=="stand"),"Hofstand fehlt");
            var baseline=ValleyStore.Encode(farm);
            foreach(var order in Enum.GetValues<PathPriority>()){
                var v=ValleyStore.Decode(baseline);
                int received=0,cases=0,loads=0,urgent=0,none=0,market=0,stand=0,doors=0,miss=0,peak=0,cap=0;
                double error=0,worstLength=0,moving=0;
                decimal opening=v.F.Money;
                var measurements=new List<double>();
                for(int day=1;day<=56*years;day++){
                    string[] sequence=["carp","egg","apple","radish","carp","tomato","berry"];
                    int n=Math.Min(2+(day*7+index)%5,v.F.Free(true));
                    if(n>0){var kind=sequence[(day-1)%7];if(kind=="apple")Supply(v,kind,n);else for(int i=0;i<n;i++)Supply(v,kind);received+=n;}
                    var oldest=v.S.Lots.OrderBy(l=>l.Until).ThenBy(l=>l.Id).FirstOrDefault();
                    var query=new Shipment(0,-1,6,Lot:day%2!=0?oldest?.Id??0:0);
                    int budget=(day%5) switch{1=>30,2=>45,3=>60,4=>90,_=>120};
                    var snap=ValleyStore.Encode(v);
                    long begin=Stopwatch.GetTimestamp();
                    var study=v.CompareSales(query);
                    var options=study.Select(order,budget,1);
                    measurements.Add(Stopwatch.GetElapsedTime(begin).TotalMilliseconds);
                    cases+=study.Options.Count;peak=Math.Max(peak,study.Options.Count);
                    if(options.Length<study.Options.Count)cap++;
                    Check(snap.SequenceEqual(ValleyStore.Encode(v)),"Veränderte Vorschau");
                    if(options.Length!=0){
                        var sale=options[0];
                        if(sale.Delivery!=null)doors++;
                        else if(sale.CounterSale!.Stall==v.Market.Id)market++;else stand++;
                        int held=v.Stock;
                        double metres=v.Player.Metres;
                        decimal cash=v.F.Money;
                        Yes(v.TakeSale(sale));
                        if(day%3==0){v=Reload(v);loads++;}
                        Until(v,()=>!v.Busy);
                        Check(v.F.Day==day&&v.F.Money==cash+sale.Value&&held==v.Stock+sale.Count,"Übergabe weicht ab");
                        double duration=v.F.Minutes-sale.Start;
                        error=Math.Max(error,Math.Abs(duration-sale.Minutes));
                        worstLength=Math.Max(worstLength,Math.Abs(v.Player.Metres-metres-sale.Metres));
                        if(duration>budget+.000001)miss++;
                        Check(duration<=sale.Budget+.00001,"Zeitreserve unterschritten");
                        moving+=duration;urgent+=sale.Due;
                    }else none++;
                    Yes(v.Finish());
                    var flow=v.S.Flow;
                    Check(received==v.Stock+v.S.Spoiled+(flow?.Sales??0)&&v.F.Money==opening+(flow?.Turnover??0),"Umläufe");
                }
                measurements.Sort();
                double Percentile(double p)=>Math.Round(measurements[(int)Math.Ceiling(p*measurements.Count)-1],3);
                var log=v.S.Flow!;
                Console.WriteLine(JsonSerializer.Serialize(new{
                    index,seed,years,order=order.ToString(),received,log.Sales,log.Lost,stock=v.Stock,
                    log.Turnover,opening,end=v.F.Money,loads,urgent,market,stand,doors,none,miss,cap,cases,peak,
                    minutes=Math.Round(moving,2),metres=Math.Round(v.Player.Metres,2),error=Math.Round(error,4),
                    worstLength=Math.Round(worstLength,6),p50ms=Percentile(.50),p95ms=Percentile(.95),p99ms=Percentile(.99)
                }));
            }
        }
    }
}
