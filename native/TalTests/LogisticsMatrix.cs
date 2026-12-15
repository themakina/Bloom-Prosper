using Bloom;
using Tal;
using System.Diagnostics;
using System.Text.Json;

public static partial class LogisticsTests
{
    // One row per independent economy. Quantities are counted test arrivals,
    // never credited as farm income. Stable order and seeds make faults repeatable.
    public static void Matrix(int offset,int count,int years,bool plans=false){
        if(offset<0||count<1||years is <1 or >100)throw new ArgumentOutOfRangeException();
        for(int i=offset;i<offset+count;i++){
            int day=0;
            uint seed=unchecked(263u+2654435761u*(uint)i);
            try{
                Random rng=new(i+104729);
                var timer=Stopwatch.StartNew();
                var v=Valley.Create(seed);v.F.Money=20000;
                int Place(string kind){
                    for(int t=0;t<500;t++){
                        var c=new Cell(rng.Next(-10,8),rng.Next(-10,8));
                        if(v.Build(kind,c,rng.Next(4)).Ok)return v.At(c)!.Id;
                    }
                    throw new Exception("Kein Bauplatz");
                }
                int shed=Place("shed"),stall=Place("stand");
                Yes(v.Install(shed));if(i%2==0)Yes(v.Install(shed,true));
                if(i%3!=0)Yes(v.Upgrade());
                decimal balance=v.F.Money,labour=0;
                int arrivals=0,stops=0,loads=0,starts=0,late=0,peak=0,sealedBids=0;
                int predictions=0,reviewed=0,templates=0,afterMidnight=0;
                long maxBytes=0;
                void Save(){
                    var bytes=ValleyStore.Encode(v);
                    peak=Math.Max(peak,bytes.Length);
                    var other=ValleyStore.Decode(bytes);
                    Check(bytes.SequenceEqual(ValleyStore.Encode(other)),"Routen oder Daten beim Laden verändert");
                    v=other;loads++;
                }
                string[] goods=["carp","egg","radish","tench","tomato","apple","berry","lavender"];
                for(;day<56*years;day++){
                    bool staff=day%6==0;
                    if(staff){Yes(v.Hire());labour+=Valley.ShiftCost;}
                    Yes(v.ConfigureCold(shed,rng.Next(3),rng.Next(101)));
                    int n=Math.Min(v.F.Free(true),rng.Next(1,11));
                    for(int j=0;j<n;j++){Supply(v,goods[rng.Next(goods.Length)]);arrivals++;}
                    int date=v.F.Day;
                    if(plans&&day%7==0)maxBytes=Math.Max(maxBytes,GC.GetTotalMemory(false));
                    if(day%17==0){v.F.Minutes=1439.8;late++;}
                    for(int t=0;t<4;t++){
                        int source=t==0||rng.Next(2)==0?0:shed;
                        int target=t==0?shed:t==1&&source==shed&&rng.Next(3)==0?0:Valley.Village;
                        var m=new Shipment(source,target,rng.Next(1,v.TransportLimit(staff)+1),staff,Mask:rng.Next(1,16),Revenue:rng.Next(2)==1,Fastest:rng.Next(2)==1);
                        var plan=v.PlanFreight(m);
                        if(t==3&&v.S.Lots.FirstOrDefault(l=>l.Store==0) is {} food){
                            var sale=v.StandOffer(stall,food.K,food.Q,1,staff,Euro.Round(v.Game.Value(food.K,food.Q,1)*rng.Next(50,151)/100));
                            if(sale==null)continue;
                            Yes(v.Ship(sale));sealedBids++;
                        }else if(plan.CanStart){
                            if(plans){
                                // Same decisions, same RNG. Keeping or deleting a reusable
                                // template must not change prices, stocks or a buyer's budget.
                                var template=v.FindRoute(m);
                                if(template==null){
                                    if(v.RouteBook.Count>=12)Yes(v.ForgetRoute(v.RouteBook.First().Id));
                                    Yes(v.SaveRoute(m,day%15));templates++;
                                    template=v.FindRoute(m)!;
                                }
                                Yes(v.SendPlan(template.Id,plan));
                            }else Yes(v.Send(plan));
                            starts++;
                        }
                        else continue;
                        int cancel=rng.Next(5)==0?rng.Next(0,125):-1;
                        int load=rng.Next(0,100);
                        for(int tick=0;v.Busy||v.Player.Next!=null||v.Helper.Next!=null;tick++){
                            Check(tick<3000,"Weg oder Übergabe hängt");
                            if(tick==cancel){v.Cancel(staff);stops++;}
                            if(tick==load)Save();
                            v.Advance(.09);
                        }
                        if(v.F.Day!=date)break;
                    }
                    if(v.F.Day==date){
                        NightReview? before=plans?v.ForecastNight():null;
                        int spoiled=v.S.Spoiled;
                        decimal energy=v.Ledger.Paid;
                        Yes(v.Finish());
                        if(before!=null){
                            Check(v.S.Spoiled==spoiled+before.Loss&&v.Ledger.Paid==energy+before.Cost,"Nachtvorschau");
                            predictions++;
                        }
                    }
                    if(plans&&day%7==6){
                        int window=(day%4) switch {0=>7,1=>14,2=>28,_=>56};
                        var a=v.Review(window);
                        var b=v.Review(window,window);
                        // At 23:59 an accepted transaction may finish on the
                        // next date. The chart only includes *closed* periods.
                        if(v.F.Log.Gain!=0||v.F.Log.Cost!=0)afterMidnight++;
                        Check(a.Opening+a.Change==a.Closing&&a.Lines.Sum(q=>q.Change)==a.Change&&
                            a.Days.Length==Math.Min(window,date)&&a.Days[^1].Day==date,"Hofbuch");
                        Check(a.Closing+v.F.Log.Gain-v.F.Log.Cost==v.F.Money,"Kassenübertrag");
                        Check(a.Closing==v.F.Reports[^1].Money&&a.Change==v.F.Reports.TakeLast(window).Sum(x=>x.Profit),
                            "Tagesergebnisse seit Periodenbeginn");
                        if(a.Comparable)Check(b.Closing==a.Opening&&a.Delta==a.Change-b.Change,"Vorvergleich");
                        reviewed++;
                    }
                    var p=v.Ledger;
                    Check(v.F.Day==date+1&&v.Stock+p.Lost+p.Sales==arrivals&&p.Purchases==p.Sales&&
                          v.F.Money==balance-labour+p.Turnover-p.Paid&&v.S.Spoiled==p.Lost,"Tagesabschluss");
                    if(day%7==6)Save();
                }
                var e=v.Ledger;
                if(plans)Console.Error.WriteLine(JsonSerializer.Serialize(new{index=i,predictions,reviewed,templates,maxBytes,afterMidnight}));
                Console.WriteLine(JsonSerializer.Serialize(new{index=i,seed,years,arrivals,starts,sealedBids,late,loads,stops,e.Sales,e.Lost,stock=v.Stock,
                    e.Used,e.Forwarded,e.Discarded,pantry=e.Food.Sum(g=>g.N),e.Energy,e.SelfUsed,e.Paid,e.Turnover,labour,balance,end=v.F.Money,peak,
                    digest=Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(ValleyStore.Encode(v))),ms=timer.ElapsedMilliseconds}));
            }catch(Exception ex){throw new InvalidOperationException($"--{(plans?"plan":"network")}-years {i} 1 {years} · Saat {seed} · Index {day}",ex);}
        }
    }
}
