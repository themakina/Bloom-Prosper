using Bloom;
namespace Tal;

// Wirkungskette Hitze. Jeder Tag wird unabhängig aus dem Tagesklima am Hof nachgerechnet. Die Kette liest nur
// vorhandene Werte: Sie darf den Spielstand nicht verändern und keinen eigenen Schaden buchen.
public static class HeatTests
{
    static void Check(bool ok,string detail){if(!ok)throw new InvalidOperationException("Hitze · "+detail);}
    static Valley Reload(Valley v)
    {
        var data=ValleyStore.Encode(v);
        var copy=ValleyStore.Decode(data);
        Check(data.SequenceEqual(ValleyStore.Encode(copy)),$"Tag {v.F.Day} · Spielstand nach dem Laden verändert");
        return copy;
    }
    static int Stage(int run,int warmest)=>run==0?0:run<3?1:run>=5||warmest>=30?3:2;

    public static void Run()
    {
        int hot=0,waves=0,strong=0,longest=0,warmest=0,posted=0,led=0,paper=0;
        string cooling="";
        foreach(uint seed in new uint[]{1,263,9331,182971}){
            var v=Valley.Create(seed);
            v.BeginObserving();
            int run=0,peak=0,count=0;
            for(int day=1;day<=168;day++){
                int today=(int)Math.Floor(v.ClimateAt(v.Home).Temperature);
                bool heat=v.F.Weather is not ("rain" or "snow")&&today>=27;
                int expected=heat?run+1:0,top=heat?Math.Max(run>0?peak:0,today):0;
                Check(v.HotToday==heat&&v.HeatToday==today&&v.HeatRun==expected&&v.HeatStage==Stage(expected,top),
                    $"Seed {seed} Tag {day} · {today} °C {v.F.Weather}, Folge {v.HeatRun} statt {expected}, Stufe {v.HeatStage}");
                Check(v.HeatCoolingShare==(heat?5*(today-25):0),$"Seed {seed} Tag {day} · Kühlzuschlag {v.HeatCoolingShare} %");
                if(heat&&seed==263&&cooling=="")cooling=Chill(v,today);
                // Die Hofpost meldet am Morgen genau einmal, wenn eine Hitzewelle beginnt oder stark wird. Ohne andere
                // Lage führt die Hitzewelle, damit die Meldung die Kette Hitze öffnet.
                int stage=Stage(expected,top),previous=Stage(run,peak);
                var notes=v.Notices.Where(n=>n.Path=="chain_heat"&&n.Day==v.F.Day&&n.Text.Contains(" heiße Tage in Folge. ",StringComparison.Ordinal)).ToList();
                Check(day==1||notes.Count==(stage>=2&&stage>previous?1:0)&&notes.All(n=>n.Kind==BulletinKind.Warning&&Valley.NoticeChain(n.Path)=="heat"&&
                    n.Text.StartsWith($"{Valley.HeatStageName(stage)} · Heute {today} °C am Hof, {expected} heiße Tage in Folge. ",StringComparison.Ordinal)),
                    $"Seed {seed} Tag {day} · Hofpost {string.Join(" / ",notes.Select(n=>n.Text))}");
                posted+=notes.Count;
                if(v.ChainHeadline()==""&&v.StormHeadline()==""){
                    Check(v.LeadingChain==(stage>=2?"heat":"drought")&&v.HeatWaveHeadline()==(stage>=2?v.HeatHeadline():""),$"Tag {day} · führende Kette {v.LeadingChain}");
                    if(stage>=2)led++;
                }else Check(v.HeatWaveHeadline()=="",$"Tag {day} · Hitzewelle hinter einer anderen Schlagzeile");
                // Ohne Trockenheit, Dauerregen und Spätfrost führt die Hitzewelle Talbote und Einstieg an, solange kein Guss
                // droht. Geprüft an einer Kopie ohne diese drei Hauptbücher, der Spielstand selbst bleibt unberührt.
                if(stage>=2){
                    var calm=ValleyStore.Decode(ValleyStore.Encode(v));
                    calm.S.Dry=null;calm.S.Wet=null;calm.S.Frost=null;
                    if(calm.ChainHeadline()==""&&calm.StormHeadline()==""){
                        string lead=calm.HeatHeadline();
                        Check(calm.HeatWaveHeadline()==lead&&calm.LeadingChain=="heat"&&calm.Edition().First()==lead&&
                            calm.Possibilities().Single(o=>o.Key=="chain").Detail.StartsWith(lead,StringComparison.Ordinal),$"Tag {day} · Talbote zur Hitzewelle");
                        paper++;
                    }
                }
                var before=ValleyStore.Encode(v);
                var chain=v.HeatChain();
                Check(ValleyStore.Encode(v).SequenceEqual(before),$"Tag {day} · Kette verändert den Spielstand");
                Check(chain.Key=="heat"&&chain.Links.Count==7&&chain.Stage==v.HeatStage&&chain.State!=""&&chain.Summary!=""&&
                    chain.Links[6].Key=="cooling"&&chain.Links[6].Value=="Keine Kühlzelle am Hof"&&chain.Links[6].Level==0&&
                    chain.Links[6].Figure==(heat?$"+{5*(today-25)} %":"–")&&
                    chain.Links.All(l=>l.Title!=""&&l.Value!=""&&l.Cause!=""&&l.Advice!=""&&l.Action!=""&&l.Figure!=""&&l.Level is >=0 and <=3)&&
                    chain.Links[0].Level==v.HeatStage&&chain.Links[0].Value.StartsWith($"Heute {today} °C am Hof",StringComparison.Ordinal),
                    $"Tag {day} · Glieder");
                Check(v.Finish().Ok,$"Tag {day} · Tagesabschluss");
                v.Observe();
                var events=v.F.Reports[^1].Log.Events;
                if(heat){
                    run=expected;peak=top;hot++;
                    Check(v.S.Heat is {} h&&h.Days==run&&h.Last==day&&h.Warmest==peak,$"Tag {day} · Hauptbuch {v.S.Heat?.Days}/{v.S.Heat?.Last}/{v.S.Heat?.Warmest}");
                    if(run==3){count++;waves++;}
                    if(run==5)strong++;
                    longest=Math.Max(longest,run);warmest=Math.Max(warmest,peak);
                }else run=0;
                Check(events.Count(e=>e.Contains("heiße Tage in Folge"))==(run is 3 or 5?1:0),$"Tag {day} · Meldung der Hitzewelle");
                Check((v.S.Heat?.Waves??0)==count,$"Tag {day} · Zahl der Hitzewellen");
                if(day%28==0){v=Reload(v);v.BeginObserving();}
            }
        }
        Check(waves>=2&&strong>=1&&hot>=20,$"Zu wenig Hitze in drei Jahren · {hot} heiße Tage, {waves} Hitzewellen, {strong} starke");
        Check(posted>=waves-strong&&paper>0,$"Hofpost zu Hitzewellen · {posted} Meldungen, Talbote an {paper} Tagen");
        Console.WriteLine($"OK HITZE · {hot} heiße Tage, {waves} Hitzewellen, davon {strong} starke, längste Folge {longest} Tage, bis {warmest} °C am Hof, "+
            $"Hofpost am ersten Tag jeder Stufe ({posted} Meldungen), ohne andere Lage vorn im Talboten (an {paper} Tagen); {cooling}; Kette liest nur vorhandene Werte");
    }

    // Eine Kühlzelle mit vier Eiern am ersten heißen Tag: Die Vorschau trägt den Hitzezuschlag, an einem Regentag fehlt er,
    // und die Abrechnung um Mitternacht bucht genau die Vorschau. Geprüft an einer Kopie, die Messung bleibt unberührt.
    static string Chill(Valley v,int today){
        var w=ValleyStore.Decode(ValleyStore.Encode(v));
        w.F.Money=2000;
        Check(w.Build("shed",new(4,3)).Ok,"Schuppen für die Kühlprobe");
        int id=w.At(new(4,3))!.Id;
        Check(w.Install(id).Ok&&w.ConfigureCold(id,1,2000).Ok,"Kühlzelle für die Kühlprobe");
        w.F.Bag["egg"][1]+=4;
        w.S.Lots.Add(new(w.F.Next++,"egg",1,4,w.F.Day,w.F.Day+Valley.ShelfLife("egg")-1){Store=id});
        int share=w.HeatCoolingShare;
        var hot=w.CoolingPlan().Single();
        var link=w.HeatChain().Links.Single(l=>l.Key=="cooling");
        string weather=w.F.Weather;
        w.F.Weather="rain";var wet=w.CoolingPlan().Single();w.F.Weather=weather;
        Check(share==5*(today-25)&&hot.Enabled&&hot.Eligible==4&&wet.Load>0&&Math.Abs(hot.Load-wet.Load*(1+share/100m))<=.01m&&
            link.Figure==$"+{share} %"&&link.Level is >=1 and <=2&&link.Value.StartsWith($"Kühlung heute +{share} % Strom",StringComparison.Ordinal),
            $"Kühlzuschlag {share} %: {hot.Load} statt {wet.Load} kWh · {link.Value} · Stufe {link.Level}");
        decimal paid=w.Ledger.Paid;
        Check(w.Finish().Ok&&w.Ledger.Paid-paid==hot.Cost&&w.Ledger.Meter[^1].Usage==hot.Load,
            $"Abrechnung {w.Ledger.Paid-paid} statt {hot.Cost}, {w.Ledger.Meter[^1].Usage} statt {hot.Load} kWh");
        return $"Kühlzelle bei {today} °C mit {share} % mehr Strom ({Measures.Show(hot.Load,Unit.KilowattHour)} statt {Measures.Show(wet.Load,Unit.KilowattHour)}), so gebucht";
    }
}
