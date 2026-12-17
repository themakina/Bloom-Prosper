using Bloom;
namespace Tal;

// Wirkungskette Spätfrost, erster Teil: Frostnächte am Hof und je Freilandbeet. Jede Frühlingsnacht wird
// unabhängig aus dem Tagesklima nachgerechnet. Ernte, Knappheit, Vlies und Fenster folgen im nächsten Teil.
public static class FrostTests
{
    static void Check(bool ok,string detail){if(!ok)throw new InvalidOperationException("Spätfrost · "+detail);}
    static void Work(Valley v,Result r)
    {
        Check(r.Ok,r.Message);
        for(int i=0;v.Busy;i++){Check(i<4000,"Auftrag endet nicht");v.Advance(.4);}
    }
    static Valley Reload(Valley v)
    {
        var data=ValleyStore.Encode(v);
        var copy=ValleyStore.Decode(data);
        Check(data.SequenceEqual(ValleyStore.Encode(copy)),$"Tag {v.F.Day} · Spielstand nach dem Laden verändert");
        return copy;
    }
    // Unabhängig nachgerechnet: Nacht nach dem Tag und Stufe nach der tiefsten Temperatur.
    static int Night(float day,string weather)=>(int)Math.Floor(day-(weather=="sun"?9f:weather=="cloud"?5f:3f));
    static int Stage(int low)=>low>=0?0:low<=-5?3:low<=-2?2:1;

    public static void Run()
    {
        Nights([1,263,9331,182971],3);
        Beds();
    }

    // Drei Spieljahre mit dem Wetter des Spiels: Jede Frostnacht im Frühling wird gebucht, sonst keine.
    static void Nights(uint[] seeds,int years)
    {
        int springs=0,nights=0,late=0,hard=0,lowest=0,quiet=0;
        List<string> rows=[];
        foreach(uint seed in seeds){
            var v=Valley.Create(seed);
            int count=0,peak=0,low=0,last=0,level=0,begin=0,season=-1,yearNights=0,yearLate=0;
            for(int day=1;day<=56*years;day++){
                Check(v.F.Day==day,"Kalender");
                int now=v.F.Season;
                string weather=v.F.Weather;
                float temperature=v.ClimateAt(v.Home).Temperature;
                if(now==0&&season!=0){
                    begin=day;count=peak=low=0;
                    if(day>1){rows.Add($"{seed}/{(day-1)/56}:{yearNights}/{yearLate}");}
                    yearNights=yearLate=0;springs++;
                }
                season=now;
                Check(v.Finish().Ok,"Tagesabschluss");
                var f=v.S.Frost;
                Check(f!=null&&f.Valid(v.F.Day),"Hauptbuch");
                if(now==0){
                    int night=Math.Max(-30,Night(temperature,weather)),stage=Stage(night);
                    if(stage>0){
                        count++;last=day;level=stage;low=Math.Min(low,night);peak=Math.Max(peak,stage);
                        nights++;yearNights++;
                        if(stage>=2){late++;yearLate++;}
                        if(stage==3)hard++;
                        lowest=Math.Min(lowest,night);
                    }
                    Check(f!.Begin==begin&&f.Nights==count&&f.Low==low&&f.Peak==peak,
                        $"Startwert {seed} Tag {day} · Frühling {f.Begin}/{begin}, Nächte {f.Nights}/{count}, tiefste {f.Low}/{low}");
                }else{
                    Check(f!.Begin==0,$"Startwert {seed} Tag {day} · Frühling nicht abgeschlossen");
                    if(count==0)quiet++;
                }
                Check(f!.Last==last&&f.Level==level&&v.FrostStage==(last>0&&v.F.Day-last<3?level:0),
                    $"Startwert {seed} Tag {day} · letzte Frostnacht {f.Last}/{last}, Stufe {f.Level}/{level}");
                if(day%9==0)v=Reload(v);
            }
            rows.Add($"{seed}/{years}:{yearNights}/{yearLate}");
            Check(v.FrostHistory.All(e=>e.Peak>=2)&&v.FrostHistory.Count<=8,"Verlauf");
        }
        Check(nights>0&&late>0,"In drei Jahren kein Spätfrost");
        Console.WriteLine($"OK SPÄTFROST NÄCHTE · {seeds.Length} Startwerte, {years} Jahre, {springs} Frühlinge · {nights} Frostnächte, davon {late} Spätfrost und {hard} streng · tiefste {lowest} °C · je Frühling Nächte/Spätfrost {string.Join(" ",rows)}");
    }

    // Eine Woche klarer Himmel zu Frühlingsbeginn. Jedes Freilandbeet zählt genau die Frostnächte, deren eigene
    // Nacht unter die Grenze seiner Kultur fällt. Bei abgeschalteter Regel zählt kein Beet, alte Stände laden.
    static void Beds()
    {
        string[] crops=["tomato","carrot","lettuce"];
        var limits=crops.Select(c=>Valley.FrostLimit(PlantRange.For(Valley.Atlas.Profiles[c]))).ToArray();
        int counted=0;
        foreach(int rule in new[]{1,0}){
            var v=Valley.Create(263);
            v.F.Money=400;
            Check(v.SetFrostRule(rule).Ok&&v.FrostRule==rule,"Regel");
            List<Cell> cells=[];
            for(int z=-12;z<=12&&cells.Count<crops.Length;z+=2)for(int x=-12;x<=12&&cells.Count<crops.Length;x+=2){
                var c=new Cell(x,z);
                if(c.Inside&&v.Order("hoe",c) is {Ok:true} r){Work(v,r);cells.Add(c);}
            }
            Check(cells.Count==crops.Length,"Beete");
            for(int i=0;i<cells.Count;i++){
                Work(v,v.Buy(crops[i]));Work(v,v.Order("sow",cells[i],crops[i]));Work(v,v.Order("water",cells[i]));
            }
            var beds=cells.Select(c=>v.F.Find(v.At(c)!.Id)!).ToArray();
            int[] expected=new int[beds.Length];
            for(int day=v.F.Day;day<=7;day++){
                v.F.Forecast="sun";
                var nights=beds.Select(t=>Night(v.InspectPlant(t).Site.Temperature,v.F.Weather)).ToArray();
                var open=beds.Select(t=>!t.Ready).ToArray();
                float home=v.ClimateAt(v.Home).Temperature;
                bool frost=v.F.Season==0&&Night(home,v.F.Weather)<0;
                Check(v.Finish().Ok,"Tagesabschluss");
                for(int i=0;i<beds.Length;i++){
                    if(rule>0&&frost&&open[i]&&nights[i]<limits[i]){expected[i]++;counted++;}
                    int got=v.History(beds[i])?.Frost??0;
                    Check(got==expected[i],$"Regel {rule} Tag {day} · {crops[i]} Frostnächte {got}/{expected[i]}, Nacht {nights[i]}, Grenze {limits[i]}");
                }
                v=Reload(v);
                beds=cells.Select(c=>v.F.Find(v.At(c)!.Id)!).ToArray();
            }
            Check(v.S.Frost!.Bitten==expected.Sum(),"Beetnächte im Hauptbuch");
            if(rule==0){
                // Ein Stand ohne Hauptbuch lädt und legt es beim nächsten Abend wieder an.
                v.S.Frost=null;
                var old=Reload(v);
                Check(old.S.Frost==null&&old.FrostRule==FrostLedger.DefaultRule,"Alter Stand");
                Check(old.Finish().Ok&&old.S.Frost!=null&&old.S.Frost.Valid(old.F.Day),"Alter Stand nach dem Abend");
            }
        }
        Check(counted>0,"Kein Beet erreichte seine Frostgrenze");
        Console.WriteLine($"OK SPÄTFROST BEETE · {crops.Length} Kulturen mit Grenzen {string.Join("/",limits)} °C · {counted} Beetnächte mit Frost, bei abgeschalteter Regel keine · alter Stand lädt");
    }
}
