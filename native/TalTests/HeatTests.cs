using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Wirkungskette Hitze. Jeder Tag wird unabhängig aus dem Tagesklima am Hof nachgerechnet. Die Kette liest nur
// vorhandene Werte: Sie darf den Spielstand nicht verändern und keinen eigenen Schaden buchen.
public static class HeatTests  // ↳ Definiert die Klasse HeatTests
{  // ↳ Beginn von HeatTests
    static void Check(bool ok,string detail){if(!ok)throw new InvalidOperationException("Hitze · "+detail);}  // ↳ Definiert die Aktion Check
    static Valley Reload(Valley v)=>FarmFixtures.CheckedReload(v,Check);  // ↳ Vergleicht die Speicherbytes mit der Fehlermeldung dieser Wetterprobe.
    static int Stage(int run,int warmest)=>run==0?0:run<3?1:run>=5||warmest>=30?3:2;  // ↳ Stage liefert je nach run==0 entweder 0 oder run<3?1:run>…

    public static void Run()  // ↳ Definiert die Aktion Run
    {  // ↳ Beginn von Run
        int hot=0,waves=0,strong=0,longest=0,warmest=0,posted=0,led=0,paper=0;  // ↳ Legt hot, waves, strong, longest, warmest, posted, led, paper vom Typ int an
        string cooling="";  // ↳ Initialisiert cooling mit ""
        foreach(uint seed in new uint[]{1,263,9331,182971}){  // ↳ Verarbeitet jedes seed aus new uint[]{1,263,9331,182971}
            var v=Valley.Create(seed);  // ↳ Initialisiert v mit Valley.Create(seed)
            v.BeginObserving();  // ↳ Ruft v.BeginObserving auf
            int run=0,peak=0,count=0;  // ↳ Legt run, peak, count vom Typ int an
            for(int day=1;day<=168;day++){  // ↳ Wiederholt den Schritt, solange day<=168
                int today=(int)Math.Floor(v.ClimateAt(v.Home).Temperature);  // ↳ Initialisiert today mit (int)Math.Floor(v.ClimateAt(v.Home)…
                bool heat=v.F.Weather is not ("rain" or "snow")&&today>=27;  // ↳ Initialisiert heat mit v.F.Weather is not ("rain" or "snow"…
                int expected=heat?run+1:0,top=heat?Math.Max(run>0?peak:0,today):0;  // ↳ Legt expected, top vom Typ int an
                Check(v.HotToday==heat&&v.HeatToday==today&&v.HeatRun==expected&&v.HeatStage==Stage(expected,top),  // ↳ Prüft v.HotToday==heat&&v.HeatToday=…
                    $"Seed {seed} Tag {day} · {today} °C {v.F.Weather}, Folge {v.HeatRun} statt {expected}, Stufe {v.HeatStage}");  // ↳ Übergibt $"Seed {seed} Tag {day} · {today} °C {v.F…
                Check(v.HeatCoolingShare==(heat?5*(today-25):0),$"Seed {seed} Tag {day} · Kühlzuschlag {v.HeatCoolingShare} %");  // ↳ Prüft v.HeatCoolingShare==(heat?5*…
                if(heat&&seed==263&&cooling=="")cooling=Chill(v,today);  // ↳ Setzt cooling auf Chill(v,today), falls heat&&seed==263&&cooling==""
                // Die Hofpost meldet am Morgen genau einmal, wenn eine Hitzewelle beginnt oder stark wird. Ohne andere
                // Lage führt die Hitzewelle, damit die Meldung die Kette Hitze öffnet.
                int stage=Stage(expected,top),previous=Stage(run,peak);  // ↳ Legt stage, previous vom Typ int an
                var notes=v.Notices.Where(n=>n.Path=="chain_heat"&&n.Day==v.F.Day&&n.Text.Contains(" heiße Tage in Folge. ",StringComparison.Ordinal)).ToList();  // ↳ Initialisiert notes mit eine Liste aus v.Notices.Where(n=>n.Path=="chain_heat"&&n…
                Check(day==1||notes.Count==(stage>=2&&stage>previous?1:0)&&notes.All(n=>n.Kind==BulletinKind.Warning&&Valley.NoticeChain(n.Path)=="heat"&&  // ↳ Prüft day==1||notes.Count==(stage>…
                    n.Text.StartsWith($"{Valley.HeatStageName(stage)} · Heute {today} °C am Hof, {expected} heiße Tage in Folge. ",StringComparison.Ordinal)),  // ↳ Ruft n.Text.StartsWith auf
                    $"Seed {seed} Tag {day} · Hofpost {string.Join(" / ",notes.Select(n=>n.Text))}");  // ↳ Übergibt $"Seed {seed} Tag {day} · Hofpost {string…
                posted+=notes.Count;  // ↳ Ergänzt posted um notes.Count
                if(v.ChainHeadline()==""&&v.StormHeadline()==""){  // ↳ Führt den Zweig aus, wenn v.ChainHeadline()==""&&v.StormHeadline()…
                    Check(v.LeadingChain==(stage>=2?"heat":"drought")&&v.HeatWaveHeadline()==(stage>=2?v.HeatHeadline():""),$"Tag {day} · führende Kette {v.LeadingChain}");  // ↳ Prüft v.LeadingChain==(stage>…
                    if(stage>=2)led++;  // ↳ Erhöht led um eins, falls stage>=2
                }else Check(v.HeatWaveHeadline()=="",$"Tag {day} · Hitzewelle hinter einer anderen Schlagzeile");  // ↳ Ende von Bedingung v.ChainHeadline()==""&&v…
                // Ohne Trockenheit, Dauerregen und Spätfrost führt die Hitzewelle Talbote und Einstieg an, solange kein Guss
                // droht. Geprüft an einer Kopie ohne diese drei Hauptbücher, der Spielstand selbst bleibt unberührt.
                if(stage>=2){  // ↳ Führt den Zweig aus, wenn stage>=2
                    var calm=ValleyStore.Decode(ValleyStore.Encode(v));  // ↳ Initialisiert calm mit ValleyStore.Decode(ValleyStore.Encode(v))
                    calm.S.Dry=null;calm.S.Wet=null;calm.S.Frost=null;  // ↳ Setzt calm.S.Dry auf null
                    if(calm.ChainHeadline()==""&&calm.StormHeadline()==""){  // ↳ Führt den Zweig aus, wenn calm.ChainHeadline()==""&&calm…
                        string lead=calm.HeatHeadline();  // ↳ Initialisiert lead mit calm.HeatHeadline()
                        Check(calm.HeatWaveHeadline()==lead&&calm.LeadingChain=="heat"&&calm.Edition().First()==lead&&  // ↳ Prüft calm.HeatWaveHeadline()=…
                            calm.Possibilities().Single(o=>o.Key=="chain").Detail.StartsWith(lead,StringComparison.Ordinal),$"Tag {day} · Talbote zur Hitzewelle");  // ↳ Ruft StartsWith auf
                        paper++;  // ↳ Erhöht paper um eins
                    }  // ↳ Ende von Bedingung calm.ChainHeadline()==""&&calm…
                }  // ↳ Ende von Bedingung stage>=2
                var before=ValleyStore.Encode(v);  // ↳ Initialisiert before mit ValleyStore.Encode(v)
                var chain=v.HeatChain();  // ↳ Initialisiert chain mit v.HeatChain()
                Check(ValleyStore.Encode(v).SequenceEqual(before),$"Tag {day} · Kette verändert den Spielstand");  // ↳ Prüft ValleyStore.Encode(v)…
                Check(chain.Key=="heat"&&chain.Links.Count==7&&chain.Stage==v.HeatStage&&chain.State!=""&&chain.Summary!=""&&  // ↳ Prüft chain.Key=="heat"&&chain.Links…
                    chain.Links[6].Key=="cooling"&&chain.Links[6].Value=="Keine Kühlzelle am Hof"&&chain.Links[6].Level==0&&  // ↳ Verknüpft die Teilausdrücke mit ==
                    chain.Links[6].Figure==(heat?$"+{5*(today-25)} %":"–")&&  // ↳ Verknüpft die Teilausdrücke mit ==
                    chain.Links.All(l=>l.Title!=""&&l.Value!=""&&l.Cause!=""&&l.Advice!=""&&l.Action!=""&&l.Figure!=""&&l.Level is >=0 and <=3)&&  // ↳ Ruft chain.Links.All auf
                    chain.Links[0].Level==v.HeatStage&&chain.Links[0].Value.StartsWith($"Heute {today} °C am Hof",StringComparison.Ordinal),  // ↳ Verknüpft die Teilausdrücke mit ==
                    $"Tag {day} · Glieder");  // ↳ Übergibt $"Tag {day} · Glieder"
                Check(v.Finish().Ok,$"Tag {day} · Tagesabschluss");  // ↳ Prüft v.Finish().Ok
                v.Observe();  // ↳ Ruft v.Observe auf
                var events=v.F.Reports[^1].Log.Events;  // ↳ Initialisiert events mit v.F.Reports[^1].Log.Events
                if(heat){  // ↳ Führt den Zweig aus, wenn heat
                    run=expected;peak=top;hot++;  // ↳ Setzt run auf expected
                    Check(v.S.Heat is {} h&&h.Days==run&&h.Last==day&&h.Warmest==peak,$"Tag {day} · Hauptbuch {v.S.Heat?.Days}/{v.S.Heat?.Last}/{v.S.Heat?.Warmest}");  // ↳ Prüft v.S.Heat is {} h&&h.Days==run&&h…
                    if(run==3){count++;waves++;}  // ↳ Führt den Zweig aus, wenn run==3
                    if(run==5)strong++;  // ↳ Erhöht strong um eins, falls run==5
                    longest=Math.Max(longest,run);warmest=Math.Max(warmest,peak);  // ↳ Setzt longest auf den größeren Wert aus (longest,run)
                }else run=0;  // ↳ Ende von Bedingung heat
                Check(events.Count(e=>e.Contains("heiße Tage in Folge"))==(run is 3 or 5?1:0),$"Tag {day} · Meldung der Hitzewelle");  // ↳ Prüft events.Count(e=>e.Contains…
                Check((v.S.Heat?.Waves??0)==count,$"Tag {day} · Zahl der Hitzewellen");  // ↳ Prüft (v.S.Heat?.Waves??0)==count
                if(day%28==0){v=Reload(v);v.BeginObserving();}  // ↳ Führt den Zweig aus, wenn day%28==0
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Schleife über new uint[]{1,263,9331…
        Check(waves>=2&&strong>=1&&hot>=20,$"Zu wenig Hitze in drei Jahren · {hot} heiße Tage, {waves} Hitzewellen, {strong} starke");  // ↳ Prüft waves>=2&&strong>=1&&hot>=20
        Check(posted>=waves-strong&&paper>0,$"Hofpost zu Hitzewellen · {posted} Meldungen, Talbote an {paper} Tagen");  // ↳ Prüft posted>=waves-strong&&paper>0
        Console.WriteLine($"OK HITZE · {hot} heiße Tage, {waves} Hitzewellen, davon {strong} starke, längste Folge {longest} Tage, bis {warmest} °C am Hof, "+  // ↳ Gibt $"OK HITZE · {hot} heiße Tage,… aus
            $"Hofpost am ersten Tag jeder Stufe ({posted} Meldungen), ohne andere Lage vorn im Talboten (an {paper} Tagen); {cooling}; Kette liest nur vorhandene Werte");  // ↳ Ergänzt die Argumente von Console.WriteLine
    }  // ↳ Ende von Run

    // Eine Kühlzelle mit vier Eiern am ersten heißen Tag: Die Vorschau trägt den Hitzezuschlag, an einem Regentag fehlt er,
    // und die Abrechnung um Mitternacht bucht genau die Vorschau. Geprüft an einer Kopie, die Messung bleibt unberührt.
    static string Chill(Valley v,int today){  // ↳ Definiert Chill mit Rückgabetyp string
        var w=ValleyStore.Decode(ValleyStore.Encode(v));  // ↳ Initialisiert w mit ValleyStore.Decode(ValleyStore.Encode(v))
        w.F.Money=2000;  // ↳ Setzt w.F.Money auf 2000
        Check(w.Build("shed",new(4,3)).Ok,"Schuppen für die Kühlprobe");  // ↳ Prüft „Schuppen für die Kühlprobe“
        int id=w.At(new(4,3))!.Id;  // ↳ Initialisiert id mit w.At(new(4,3))!.Id
        Check(w.Install(id).Ok&&w.ConfigureCold(id,1,2000).Ok,"Kühlzelle für die Kühlprobe");  // ↳ Prüft „Kühlzelle für die Kühlprobe“
        var due=Reload(w);  // ↳ Für die Lieferprobe das leere Kühlhaus vor dem getrennten Stromversuch laden.
        w.F.Bag["egg"][1]+=4;  // ↳ Ergänzt w.F.Bag["egg"][1] um 4
        w.S.Lots.Add(new(w.F.Next++,"egg",1,4,w.F.Day,w.F.Day+Valley.ShelfLife("egg")-1){Store=id});  // ↳ Ergänzt new(w.F.Next++,"egg",1,4,w.F.Day… in w.S.Lots
        int share=w.HeatCoolingShare;  // ↳ Initialisiert share mit w.HeatCoolingShare
        var hot=w.CoolingPlan().Single();  // ↳ Initialisiert hot mit den eindeutigen Treffer aus w.CoolingPlan()
        var link=w.HeatChain().Links.Single(l=>l.Key=="cooling");  // ↳ Initialisiert link mit den eindeutigen Treffer aus w.HeatChain().Links
        string weather=w.F.Weather;  // ↳ Initialisiert weather mit w.F.Weather
        w.F.Weather="rain";var wet=w.CoolingPlan().Single();w.F.Weather=weather;  // ↳ Setzt w.F.Weather auf "rain"
        Check(share==5*(today-25)&&hot.Enabled&&hot.Eligible==4&&wet.Load>0&&Math.Abs(hot.Load-wet.Load*(1+share/100m))<=.01m&&  // ↳ Prüft share==5*(today-25)&&hot…
            link.Figure==$"+{share} %"&&link.Level is >=1 and <=2&&link.Value.StartsWith($"Kühlung heute +{share} % Strom",StringComparison.Ordinal),  // ↳ Verknüpft die Teilausdrücke mit ==
            $"Kühlzuschlag {share} %: {hot.Load} statt {wet.Load} kWh · {link.Value} · Stufe {link.Level}");  // ↳ Übergibt $"Kühlzuschlag {share} %: {hot.Load} statt…
        int charge=due.F.Next++;int expiry=due.F.Day+Valley.ShelfLife("radish")-1;  // ↳ Eine zusätzliche gekühlte Charge auf einer getrennten Kopie desselben heißen Tages.
        due.F.Bag["radish"][1]++;due.S.Lots.Add(new(charge,"radish",1,1,due.F.Day,expiry){Store=id});  // ↳ Nur das neue Stück ist für den Liefervertrag geeignet.
        int lead=expiry+1-due.F.Day;var draft=due.DealQuote("radish",new(1,7){Start=lead==Valley.DealLead?null:lead},quantity:1);  // ↳ Für den Termin fehlt ein Kühltag.
        var quote=due.CoolingPlan().Single();var saved=ValleyStore.Encode(due);var preview=due.ColdForPickup(charge,expiry+1,null,draft);  // ↳ Den normalen Raumpreis mit Hitze verwenden.
        Check(preview?.Wait is {Nights:3} wait&&wait.Heat==share&&share>0&&wait.RoomCost==3*quote.Cost&&saved.SequenceEqual(ValleyStore.Encode(due)),  // ↳ Die Hitze steckt schon im Strompreis und darf nur einmal wirken.
            "Drei Nächte zum heutigen Kühlbedarf ohne zweiten Hitzezuschlag");  // ↳ Künftige Temperaturen sind nicht bekannt.
        Check(due.Finish().Ok&&due.F.Reports[^1].Log.Expense.GetValueOrDefault("Kühlstrom")==quote.Cost,"Erste Nacht des heißen Liefervergleichs tatsächlich bezahlt");  // ↳ Den realen Strombeleg des Schuppens abgleichen.
        Console.WriteLine($"OK KÜHLHITZE · {today} °C · {share} % Mehrbedarf · erste Nacht {Euro.Show(quote.Cost)} bezahlt · Drei-Nächte-Vergleich ohne zweiten Zuschlag");  // ↳ Separater Beleg der hitzebedingten Lieferalternative.
        decimal paid=w.Ledger.Paid;  // ↳ Initialisiert paid mit w.Ledger.Paid
        Check(w.Finish().Ok&&w.Ledger.Paid-paid==hot.Cost&&w.Ledger.Meter[^1].Usage==hot.Load,  // ↳ Prüft w.Finish().Ok&&w.Ledger…
            $"Abrechnung {w.Ledger.Paid-paid} statt {hot.Cost}, {w.Ledger.Meter[^1].Usage} statt {hot.Load} kWh");  // ↳ Übergibt $"Abrechnung {w.Ledger.Paid-paid} statt…
        return $"Kühlzelle bei {today} °C mit {share} % mehr Strom ({Measures.Show(hot.Load,Unit.KilowattHour)} statt {Measures.Show(wet.Load,Unit.KilowattHour)}), so gebucht";  // ↳ Liefert $"Kühlzelle bei {today} °C mit {share} %…
    }  // ↳ Ende von Chill
}  // ↳ Ende von HeatTests
