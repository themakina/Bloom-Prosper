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

    // Eine Woche klarer Himmel zu Beginn des zweiten Frühlings auf zwei gleichen Höfen, einmal mit Regel Leicht,
    // einmal ohne. Jedes Freilandbeet zählt genau die Frostnächte, deren eigene Nacht unter die Grenze seiner
    // Kultur fällt, und verliert dafür Güte und Stück. Vorschau, Zähler und Vergleichshof stimmen überein, alte
    // Stände laden. Im ersten Frühling des Hofes zählt kein Beet.
    static (int Missing,int Grade) Toll(int frost)=>(frost>=2?1:0,frost>=1?-1:0);
    static void Beds()
    {
        string[] crops=["tomato","carrot","lettuce"];
        var limits=crops.Select(c=>Valley.FrostLimit(PlantRange.For(Valley.Atlas.Profiles[c]))).ToArray();
        var a=Valley.Create(263);var b=Valley.Create(263);
        Check(a.SetFrostRule(1).Ok&&b.SetFrostRule(0).Ok&&a.FrostRule==1&&b.FrostRule==0,"Regel");
        void Both(Func<Valley,Result> action){Work(a,action(a));Work(b,action(b));}
        // Schonzeit: Die erste Woche des Hofes unter klarem Himmel bringt Frostnächte, aber kein Beet zählt.
        {
            var first=Valley.Create(263);first.F.Money=400;
            var c=new Cell(0,0);
            Work(first,first.Order("hoe",c));Work(first,first.Buy("tomato"));Work(first,first.Order("sow",c,"tomato"));
            for(int day=first.F.Day;day<=5;day++){first.F.Forecast="sun";Check(first.Finish().Ok,"Tagesabschluss");}
            var bed=first.F.Find(first.At(c)!.Id)!;
            Check(first.FrostGrace&&first.FrostNights>0&&(first.History(bed)?.Frost??0)==0&&first.S.Frost!.Bitten==0,"Schonzeit im ersten Frühling");
        }
        for(int day=a.F.Day;day<=56;day++){
            a.F.Forecast=b.F.Forecast="cloud";
            Check(a.Finish().Ok&&b.Finish().Ok,"Erstes Jahr");
        }
        Check(a.F.Season==0&&a.F.Year==2&&!a.FrostGrace&&b.F.Day==a.F.Day,"Zweiter Frühling");
        a.F.Money=b.F.Money=400;
        List<Cell> cells=[];
        for(int z=-12;z<=12&&cells.Count<crops.Length;z+=2)for(int x=-12;x<=12&&cells.Count<crops.Length;x+=2){
            var c=new Cell(x,z);
            if(c.Inside&&a.Order("hoe",c) is {Ok:true} r){Work(a,r);Work(b,b.Order("hoe",c));cells.Add(c);}
        }
        Check(cells.Count==crops.Length,"Beete");
        for(int i=0;i<cells.Count;i++){
            var c=cells[i];string crop=crops[i];
            Both(v=>v.Buy(crop));Both(v=>v.Order("sow",c,crop));Both(v=>v.Order("water",c));
        }
        Tile[] Beds(Valley v)=>cells.Select(c=>v.F.Find(v.At(c)!.Id)!).ToArray();
        int[] expected=new int[cells.Count];
        int counted=0;
        for(int day=a.F.Day;day<=63;day++){
            a.F.Forecast=b.F.Forecast="sun";
            var beds=Beds(a);
            var nights=beds.Select(t=>Night(a.InspectPlant(t).Site.Temperature,a.F.Weather)).ToArray();
            var open=beds.Select(t=>!t.Ready).ToArray();
            bool frost=a.F.Season==0&&Night(a.ClimateAt(a.Home).Temperature,a.F.Weather)<0;
            Check(a.Finish().Ok&&b.Finish().Ok,"Tagesabschluss");
            beds=Beds(a);
            var twins=Beds(b);
            for(int i=0;i<beds.Length;i++){
                if(frost&&open[i]&&nights[i]<limits[i]){expected[i]++;counted++;}
                int got=a.History(beds[i])?.Frost??0;
                Check(got==expected[i]&&(b.History(twins[i])?.Frost??0)==0,
                    $"Tag {day} · {crops[i]} Frostnächte {got}/{expected[i]}, Nacht {nights[i]}, Grenze {limits[i]}");
                Check(a.FrostToll(beds[i])==Toll(expected[i])&&b.FrostToll(twins[i])==(0,0),$"Tag {day} · {crops[i]} Folge");
                Check(a.Game.HarvestUnits(beds[i])+a.FrostLoss(beds[i])==b.Game.HarvestUnits(twins[i]),
                    $"Tag {day} · {crops[i]} Vorschau {a.Game.HarvestUnits(beds[i])}+{a.FrostLoss(beds[i])}/{b.Game.HarvestUnits(twins[i])}");
            }
            a=Reload(a);b=Reload(b);
        }
        Check(a.S.Frost!.Bitten==expected.Sum()&&b.S.Frost!.Bitten==0,"Beetnächte im Hauptbuch");
        // Ein Stand ohne Hauptbuch lädt und legt es beim nächsten Abend wieder an.
        b.S.Frost=null;
        var old=Reload(b);
        Check(old.S.Frost==null&&old.FrostRule==FrostLedger.DefaultRule,"Alter Stand");
        Check(old.Finish().Ok&&old.S.Frost!=null&&old.S.Frost.Valid(old.F.Day),"Alter Stand nach dem Abend");
        int fewer=Beds(a).Sum(a.FrostLoss);
        Check(counted>0&&expected.Any(n=>n>=2)&&fewer>=0,$"Kein Beet erfror zweimal ({string.Join("/",expected)}, {fewer})");
        Console.WriteLine($"OK SPÄTFROST BEETE · erster Frühling ohne Folgen · zweiter Frühling {crops.Length} Kulturen mit Grenzen {string.Join("/",limits)} °C · {counted} Beetnächte mit Frost ({string.Join("/",expected)}), Güte eine Stufe tiefer, ein Stück weniger ab zwei Nächten, {fewer} davon über Dauerschaden und Mindesternte hinaus · Vorschau gleich Vergleichshof abzüglich Frostverlust · bei abgeschalteter Regel keine Folge · alter Stand lädt");
    }
}
