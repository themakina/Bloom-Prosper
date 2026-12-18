using Bloom;  // ↳ Importiert Bloom
using Tal;  // ↳ Importiert Tal
using System.Diagnostics;  // ↳ Importiert System.Diagnostics
using System.Text.Json;  // ↳ Importiert System.Text.Json

public static partial class LogisticsTests  // ↳ Definiert die Klasse LogisticsTests
{  // ↳ Beginn von LogisticsTests
    // One row per independent economy. Quantities are counted test arrivals,
    // never credited as farm income. Stable order and seeds make faults repeatable.
    public static void Matrix(int offset,int count,int years,bool plans=false){  // ↳ Definiert die Aktion Matrix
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
                decimal balance=v.F.Money,labour=0;  // ↳ Legt balance, labour vom Typ decimal an
                int arrivals=0,stops=0,loads=0,starts=0,late=0,peak=0,sealedBids=0;  // ↳ Legt arrivals, stops, loads, starts, late, peak, sealedBids vom Typ int an
                int predictions=0,reviewed=0,templates=0,afterMidnight=0;  // ↳ Legt predictions, reviewed, templates, afterMidnight vom Typ int an
                long maxBytes=0;  // ↳ Initialisiert maxBytes mit 0
                void Save(){  // ↳ Definiert die lokale Funktion Save
                    var bytes=ValleyStore.Encode(v);  // ↳ Initialisiert bytes mit ValleyStore.Encode(v)
                    peak=Math.Max(peak,bytes.Length);  // ↳ Setzt peak auf den größeren Wert aus (peak,bytes.Length)
                    var other=ValleyStore.Decode(bytes);  // ↳ Initialisiert other mit ValleyStore.Decode(bytes)
                    Check(bytes.SequenceEqual(ValleyStore.Encode(other)),"Routen oder Daten beim Laden verändert");  // ↳ Prüft „Routen oder Daten beim Laden verändert“
                    v=other;loads++;  // ↳ Setzt v auf other
                }  // ↳ Ende von Save
                string[] goods=["carp","egg","radish","tench","tomato","apple","berry","lavender"];  // ↳ Initialisiert goods mit ["carp","egg","radish","tench","tomato"…
                for(;day<56*years;day++){  // ↳ Wiederholt den Schritt, solange day<56*years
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
                            v.Advance(.09);  // ↳ Rückt die Simulation um .09 vor
                        }  // ↳ Ende von Zählschleife
                        if(v.F.Day!=date)break;  // ↳ Verlässt den aktuellen Fall oder die Schleife, falls v.F.Day!=date
                    }  // ↳ Ende von Zählschleife
                    if(v.F.Day==date){  // ↳ Führt den Zweig aus, wenn v.F.Day==date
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
                }  // ↳ Ende von Zählschleife
                var e=v.Ledger;  // ↳ Initialisiert e mit v.Ledger
                if(plans)Console.Error.WriteLine(JsonSerializer.Serialize(new{index=i,predictions,reviewed,templates,maxBytes,afterMidnight}));  // ↳ Gibt JsonSerializer.Serialize… aus, falls plans
                Console.WriteLine(JsonSerializer.Serialize(new{index=i,seed,years,arrivals,starts,sealedBids,late,loads,stops,e.Sales,e.Lost,stock=v.Stock,  // ↳ Gibt JsonSerializer.Serialize… aus
                    e.Used,e.Forwarded,e.Discarded,pantry=e.Food.Sum(g=>g.N),e.Energy,e.SelfUsed,e.Paid,e.Turnover,labour,balance,end=v.F.Money,peak,  // ↳ Ergänzt die Argumente von JsonSerializer.Serialize
                    digest=Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(ValleyStore.Encode(v))),ms=timer.ElapsedMilliseconds}));  // ↳ Ergänzt die Argumente von JsonSerializer.Serialize
            }catch(Exception ex){throw new InvalidOperationException($"--{(plans?"plan":"network")}-years {i} 1 {years} · Saat {seed} · Index {day}",ex);}  // ↳ Ende von geschützter Abschnitt
        }  // ↳ Ende von Zählschleife
    }  // ↳ Ende von Matrix
}  // ↳ Ende von LogisticsTests
