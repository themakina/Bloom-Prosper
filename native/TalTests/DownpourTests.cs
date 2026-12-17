using Bloom;
namespace Tal;

// Wirkungskette Starkregen. Jeder Tag wird aus Wetter, Vorhersage und Hitze des Vortags nachgerechnet. Jeder Guss muss
// am Vortag angekündigt sein. Die Kette liest nur vorhandene Werte: Sie darf den Spielstand nicht verändern und
// keinen eigenen Schaden buchen.
public static class DownpourTests
{
    static void Check(bool ok,string detail){if(!ok)throw new InvalidOperationException("Starkregen · "+detail);}
    static Valley Reload(Valley v)
    {
        var data=ValleyStore.Encode(v);
        var copy=ValleyStore.Decode(data);
        Check(data.SequenceEqual(ValleyStore.Encode(copy)),$"Tag {v.F.Day} · Spielstand nach dem Laden verändert");
        return copy;
    }

    public static void Run()
    {
        int storms=0,warned=0,hottest=0,longest=0;
        foreach(uint seed in new uint[]{1,263,9331,182971}){
            var v=Valley.Create(seed);
            bool hotYesterday=false,warnedYesterday=false;
            int count=0;
            for(int day=1;day<=168;day++){
                bool storm=v.F.Weather=="rain"&&hotYesterday,ahead=v.F.Forecast=="rain"&&v.HotToday;
                Check(v.DownpourToday==storm&&v.DownpourAhead==ahead,
                    $"Seed {seed} Tag {day} · Guss {v.DownpourToday} statt {storm}, Warnung {v.DownpourAhead} statt {ahead}");
                Check(storm==warnedYesterday,$"Seed {seed} Tag {day} · Vorwarnung {warnedYesterday}, Guss {storm}");
                Check(v.DownpourStage==(storm?(v.F.Tiles.Any(t=>v.Waterlogged(t))?3:2):ahead?1:0),$"Tag {day} · Stufe {v.DownpourStage}");
                var before=ValleyStore.Encode(v);
                var chain=v.DownpourChain();
                Check(ValleyStore.Encode(v).SequenceEqual(before),$"Tag {day} · Kette verändert den Spielstand");
                Check(chain.Key=="downpour"&&chain.Links.Count==6&&chain.Stage==v.DownpourStage&&chain.State!=""&&chain.Summary!=""&&
                    chain.Links.All(l=>l.Title!=""&&l.Value!=""&&l.Cause!=""&&l.Advice!=""&&l.Action!=""&&l.Figure!=""&&l.Level is >=0 and <=3)&&
                    chain.Links[0].Level==v.DownpourStage&&(v.DownpourStage==0)==(v.DownpourHeadline()==""),$"Tag {day} · Glieder");
                int run=v.S.Heat?.Days??0,warm=v.S.Heat?.Warmest??0;
                bool hot=v.HotToday;
                Check(v.Finish().Ok,$"Tag {day} · Tagesabschluss");
                var events=v.F.Reports[^1].Log.Events;
                Check(events.Count(e=>e.StartsWith("Gewitterguss · ",StringComparison.Ordinal))==(storm?1:0),$"Tag {day} · Meldung des Gusses");
                if(storm){
                    count++;storms++;
                    Check(v.S.Downpour is {} d&&d.Days==count&&d.Last==day&&d.Run==run&&d.Heat==warm,
                        $"Tag {day} · Hauptbuch {v.S.Downpour?.Days}/{v.S.Downpour?.Last}/{v.S.Downpour?.Run}/{v.S.Downpour?.Heat}");
                    hottest=Math.Max(hottest,warm);longest=Math.Max(longest,run);
                }
                Check((v.S.Downpour?.Days??0)==count,$"Tag {day} · Zahl der Güsse");
                if(ahead&&day<168)warned++;
                hotYesterday=hot;warnedYesterday=ahead;
                if(day%28==0)v=Reload(v);
            }
        }
        Check(storms>=2&&warned==storms,$"Gewittergüsse in drei Jahren · {storms}, Warnungen {warned}");
        Console.WriteLine($"OK STARKREGEN · {storms} Gewittergüsse nach heißen Tagen, jeder am Vortag angekündigt, bis {hottest} °C davor, längste Hitzefolge davor {longest} Tage; Kette liest nur vorhandene Werte");
    }
}
