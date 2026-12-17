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
        int hot=0,waves=0,strong=0,longest=0,warmest=0;
        foreach(uint seed in new uint[]{1,263,9331,182971}){
            var v=Valley.Create(seed);
            int run=0,peak=0,count=0;
            for(int day=1;day<=168;day++){
                int today=(int)Math.Floor(v.ClimateAt(v.Home).Temperature);
                bool heat=v.F.Weather is not ("rain" or "snow")&&today>=27;
                int expected=heat?run+1:0,top=heat?Math.Max(run>0?peak:0,today):0;
                Check(v.HotToday==heat&&v.HeatToday==today&&v.HeatRun==expected&&v.HeatStage==Stage(expected,top),
                    $"Seed {seed} Tag {day} · {today} °C {v.F.Weather}, Folge {v.HeatRun} statt {expected}, Stufe {v.HeatStage}");
                var before=ValleyStore.Encode(v);
                var chain=v.HeatChain();
                Check(ValleyStore.Encode(v).SequenceEqual(before),$"Tag {day} · Kette verändert den Spielstand");
                Check(chain.Key=="heat"&&chain.Links.Count==6&&chain.Stage==v.HeatStage&&chain.State!=""&&chain.Summary!=""&&
                    chain.Links.All(l=>l.Title!=""&&l.Value!=""&&l.Cause!=""&&l.Advice!=""&&l.Action!=""&&l.Figure!=""&&l.Level is >=0 and <=3)&&
                    chain.Links[0].Level==v.HeatStage&&chain.Links[0].Value.StartsWith($"Heute {today} °C am Hof",StringComparison.Ordinal),
                    $"Tag {day} · Glieder");
                Check(v.Finish().Ok,$"Tag {day} · Tagesabschluss");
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
                if(day%28==0)v=Reload(v);
            }
        }
        Check(waves>=2&&strong>=1&&hot>=20,$"Zu wenig Hitze in drei Jahren · {hot} heiße Tage, {waves} Hitzewellen, {strong} starke");
        Console.WriteLine($"OK HITZE · {hot} heiße Tage, {waves} Hitzewellen, davon {strong} starke, längste Folge {longest} Tage, bis {warmest} °C am Hof; Kette liest nur vorhandene Werte");
    }
}
