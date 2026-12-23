using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Wirkungskette Spätfrost. Jede Frühlingsnacht wird unabhängig aus dem Tagesklima nachgerechnet, jedes Glied
// gegen einen Vergleichshof mit abgeschalteter Regel geprüft. Die Mehrjahresprüfung aller Wetterketten steht
// in ChainTests.
public static class FrostTests  // ↳ Definiert die Klasse FrostTests
{  // ↳ Beginn von FrostTests
    static void Check(bool ok,string detail){if(!ok)throw new InvalidOperationException("Spätfrost · "+detail);}  // ↳ Definiert die Aktion Check
    static void Work(Valley v,Result r)  // ↳ Definiert die Aktion Work
    {  // ↳ Beginn von Work
        Check(r.Ok,r.Message);  // ↳ Prüft r.Ok
        for(int i=0;v.Busy;i++){Check(i<4000,"Auftrag endet nicht");v.Advance(.4);}  // ↳ Wiederholt den Schritt, solange v.Busy
    }  // ↳ Ende von Work
    static Valley Reload(Valley v)=>FarmFixtures.CheckedReload(v,Check);  // ↳ Vergleicht die Speicherbytes mit der Fehlermeldung dieser Wetterprobe.
    // Unabhängig nachgerechnet: Nacht nach dem Tag, Stufe nach der tiefsten Temperatur, Folge je Regel.
    static int Night(float day,string weather)=>(int)Math.Floor(day-(weather=="sun"?9f:weather=="cloud"?5f:3f));  // ↳ Night liefert (int)Math.Floor(day-(weather=…
    static int Stage(int low)=>low>=0?0:low<=-5?3:low<=-2?2:1;  // ↳ Stage liefert je nach low>=0 entweder 0 oder low<=-5?3:low<…
    static (int Missing,int Grade) Toll(int rule,int frost)=>rule switch{  // ↳ Toll liefert den passenden Fall für rule
        1=>(frost>=2?1:0,frost>=1?-1:0),  // ↳ Für 1 gilt (frost>=2?1:0,frost>=1?-1:0)
        2=>(frost>=3?2:frost>=2?1:0,frost>=1?-1:0),  // ↳ Für 2 gilt (frost>=3?2:frost>=2?1:0,frost>=1?-1:0)
        3=>(frost>=3?3:frost>=2?2:frost>=1?1:0,frost>=1?-1:0),  // ↳ Für 3 gilt (frost>=3?3:frost>=2?2:frost>=1?1:0,frost>…
        _=>(0,0)};  // ↳ Für _ gilt (0,0)
    static int Limit(string crop)=>Valley.Atlas.Profiles[crop].Climate switch{"warm"=>0,"kühl"=>-4,_=>-1};  // ↳ Limit liefert den passenden Fall für Valley.Atlas.Profiles[crop].Climate
    // Die Nacht am Beet: Nacht am Hof, um ein Drittel des Unterschieds im Tagesklima verschoben, höchstens
    // zwei Grad kälter und eines wärmer.
    static int Site(Valley v,float site){float home=v.ClimateAt(v.Home).Temperature;return Night(home,v.F.Weather)+Math.Clamp((int)((site-home)/3f),-2,1);}  // ↳ Definiert Site mit Rückgabetyp int
    static int Sensitivity(string good)=>Valley.Atlas.Profiles.TryGetValue(good,out var p)?(p.Climate=="warm"?150:p.Climate=="kühl"?50:100):  // ↳ Sensitivity liefert je nach Valley.Atlas.Profiles… entweder (p.Climate=… oder Valley.Content…
        Valley.Content.Recipe(good)?Sensitivity(Valley.Content.Goods[good].Input)/2:0;  // ↳ Ruft Valley.Content.Recipe mit good auf
    // Ein Jahr mit Regen und Wolken im Wechsel: keine Trockenperiode, keine nasse Phase, keine Frostnacht unter Sonne.
    static void Year(params Valley[] farms)  // ↳ Definiert die Aktion Year
    {  // ↳ Beginn von Year
        for(int day=farms[0].F.Day;day<=56;day++){  // ↳ Wiederholt den Schritt, solange day<=56
            foreach(var v in farms){  // ↳ Verarbeitet jedes v aus farms
                v.F.Forecast=day%3==0?"rain":"cloud";  // ↳ Setzt v.F.Forecast auf je nach day%3==0 entweder "rain" oder "cloud"
                Check(v.Finish().Ok,"Erstes Jahr");  // ↳ Prüft „Erstes Jahr“
            }  // ↳ Ende von Schleife über farms
        }  // ↳ Ende von Zählschleife
        Check(farms.All(v=>v.F.Day==57&&v.F.Season==0&&v.F.Year==2&&!v.FrostGrace),"Zweiter Frühling");  // ↳ Prüft „Zweiter Frühling“
    }  // ↳ Ende von Year

    public static void Run()  // ↳ Definiert die Aktion Run
    {  // ↳ Beginn von Run
        Nights([1,263,9331,182971],3);  // ↳ Ruft Nights auf
        Beds();  // ↳ Ruft Beds auf
        Blossoms();  // ↳ Ruft Blossoms auf
        Market();  // ↳ Ruft Market auf
    }  // ↳ Ende von Run

    // Drei Spieljahre mit dem Wetter des Spiels: Jede Frostnacht im Frühling wird gebucht, sonst keine.
    // Der Frühling beginnt am ersten Frühlingsmorgen und endet am ersten Sommermorgen.
    static void Nights(uint[] seeds,int years)  // ↳ Definiert die Aktion Nights
    {  // ↳ Beginn von Nights
        int springs=0,nights=0,late=0,hard=0,lowest=0,latest=0;  // ↳ Legt springs, nights, late, hard, lowest, latest vom Typ int an
        List<string> rows=[];  // ↳ Initialisiert rows mit []
        foreach(uint seed in seeds){  // ↳ Verarbeitet jedes seed aus seeds
            var v=Valley.Create(seed);  // ↳ Initialisiert v mit Valley.Create(seed)
            Check(v.F.Season==0&&v.F.Day==1,"Das Spiel beginnt im Frühling");  // ↳ Prüft „Das Spiel beginnt im Frühling“
            int count=0,peak=0,low=0,last=0,level=0,cold=0,begin=1,yearNights=0,yearLate=0;  // ↳ Legt count, peak, low, last, level, cold, begin, yearNights, yearLate vom Typ int an
            springs++;  // ↳ Erhöht springs um eins
            for(int day=1;day<=56*years;day++){  // ↳ Wiederholt den Schritt, solange day<=56*years
                Check(v.F.Day==day,"Kalender");  // ↳ Prüft „Kalender“
                int now=v.F.Season,date=v.F.Date;  // ↳ Legt now, date vom Typ int an
                string weather=v.F.Weather;  // ↳ Initialisiert weather mit v.F.Weather
                float temperature=v.ClimateAt(v.Home).Temperature;  // ↳ Initialisiert temperature mit v.ClimateAt(v.Home).Temperature
                int expect=Math.Max(-30,Night(temperature,weather));  // ↳ Initialisiert expect mit den größeren Wert aus (-30,Night(temperature,weather))
                Check(v.FrostTonight==(now==0?(expect,Stage(expect)):(0,0)),"Warnung am Tag");  // ↳ Prüft „Warnung am Tag“
                Check(v.Finish().Ok,"Tagesabschluss");  // ↳ Prüft „Tagesabschluss“
                var f=v.S.Frost;  // ↳ Initialisiert f mit v.S.Frost
                Check(f!=null&&f.Valid(v.F.Day,v.F.Next),"Hauptbuch");  // ↳ Prüft „Hauptbuch“
                if(now==0){  // ↳ Führt den Zweig aus, wenn now==0
                    int stage=Stage(expect);  // ↳ Initialisiert stage mit Stage(expect)
                    if(stage>0){  // ↳ Führt den Zweig aus, wenn stage>0
                        count++;last=day;level=stage;cold=expect;low=Math.Min(low,expect);peak=Math.Max(peak,stage);  // ↳ Erhöht count um eins
                        nights++;yearNights++;latest=Math.Max(latest,date);  // ↳ Erhöht nights um eins
                        if(stage>=2){late++;yearLate++;}  // ↳ Führt den Zweig aus, wenn stage>=2
                        if(stage==3)hard++;  // ↳ Erhöht hard um eins, falls stage==3
                        lowest=Math.Min(lowest,expect);  // ↳ Setzt lowest auf den kleineren Wert aus (lowest,expect)
                    }  // ↳ Ende von Bedingung stage>0
                }  // ↳ Ende von Bedingung now==0
                if(v.F.Season==0&&now!=0){  // ↳ Führt den Zweig aus, wenn v.F.Season==0&&now!=0
                    rows.Add($"{seed}/{(day-1)/56+1}:{yearNights}/{yearLate}");  // ↳ Ergänzt $"{seed}/{(day-1)/56… in rows
                    begin=v.F.Day;count=peak=low=yearNights=yearLate=0;  // ↳ Setzt begin auf v.F.Day
                    if(day<56*years)springs++;  // ↳ Erhöht springs um eins, falls day<56*years
                }  // ↳ Ende von Bedingung v.F.Season==0&&now!=0
                Check(f!.Begin==(v.F.Season==0?begin:0)&&f.Nights==count&&f.Low==low&&f.Peak==peak,  // ↳ Prüft f!.Begin==(v.F.Season==0?begin:0…
                    $"Startwert {seed} Tag {day} · Frühling {f.Begin}/{begin}, Nächte {f.Nights}/{count}, tiefste {f.Low}/{low}");  // ↳ Übergibt $"Startwert {seed} Tag {day} · Frühling {f…
                Check(f.Last==last&&f.Level==level&&f.Cold==cold&&v.FrostStage==(last>0&&v.F.Day-last<3?level:0),  // ↳ Prüft f.Last==last&&f.Level==level&&f…
                    $"Startwert {seed} Tag {day} · letzte Frostnacht {f.Last}/{last}, Stufe {f.Level}/{level}");  // ↳ Übergibt $"Startwert {seed} Tag {day} · letzte…
                Check(v.F.Year>1||f.Shortage==0,"Schonzeit im Tal");  // ↳ Prüft „Schonzeit im Tal“
                if(day%9==0)v=Reload(v);  // ↳ Setzt v auf Reload(v), falls day%9==0
            }  // ↳ Ende von Zählschleife
            Check(v.FrostHistory.All(e=>e.Peak>=2)&&v.FrostHistory.Count<=years,"Verlauf");  // ↳ Prüft „Verlauf“
        }  // ↳ Ende von Schleife über seeds
        Check(nights>0&&late>0,"In drei Jahren kein Spätfrost");  // ↳ Prüft „In drei Jahren kein Spätfrost“
        Console.WriteLine($"OK SPÄTFROST NÄCHTE · {seeds.Length} Startwerte, {years} Jahre, {springs} Frühlinge · {nights} Frostnächte, davon {late} Spätfrost und {hard} streng · tiefste {lowest} °C · späteste am Frühlingstag {latest} · je Frühling Nächte/Spätfrost {string.Join(" ",rows)}");  // ↳ Gibt $"OK SPÄTFROST NÄCHTE · {seeds… aus
    }  // ↳ Ende von Nights

    // Eine Woche klarer Himmel zu Beginn des zweiten Frühlings auf zwei gleichen Höfen, einmal mit Regel Leicht,
    // einmal ohne. Jedes Freilandbeet zählt genau die Frostnächte, deren eigene Nacht unter die Grenze seiner
    // Kultur fällt, Vlies hält sie um FrostLedger.Cover Grad wärmer. Vorschau, Zähler und Vergleichshof stimmen überein.
    // Im ersten Frühling des Hofes zählt kein Beet und es gibt kein Vlies.
    static void Beds()  // ↳ Definiert die Aktion Beds
    {  // ↳ Beginn von Beds
        string[] crops=["tomato","zucchini","carrot","lettuce"];  // ↳ Initialisiert crops mit ["tomato","zucchini","carrot","lettuce"]
        Check(crops.All(c=>Valley.FrostLimit(PlantRange.For(Valley.Atlas.Profiles[c]))==Limit(c)),"Frostgrenzen laut Katalog");  // ↳ Prüft „Frostgrenzen laut Katalog“
        var a=Valley.Create(263);var b=Valley.Create(263);  // ↳ Initialisiert a mit Valley.Create(263)
        Check(a.SetChainRules(0,0,1).Ok&&b.SetChainRules(0,0,0).Ok&&a.FrostRule==1&&b.FrostRule==0,"Regel");  // ↳ Prüft „Regel“
        void Both(Func<Valley,Result> action){Work(a,action(a));Work(b,action(b));}  // ↳ Definiert die lokale Funktion Both
        // Schonzeit: Die erste Woche des Hofes unter klarem Himmel bringt Frostnächte, aber kein Beet zählt.
        {  // ↳ Beginn von Beds
            var first=Valley.Create(263);first.F.Money=400;  // ↳ Initialisiert first mit Valley.Create(263)
            var c=new Cell(0,0);  // ↳ Initialisiert c mit ein neues Objekt vom Typ Cell
            Work(first,first.Order("hoe",c));Work(first,first.Buy("tomato"));Work(first,first.Order("sow",c,"tomato"));  // ↳ Ruft Work auf
            Check(!first.FleeceOffer(1).Ok&&first.FleeceOffer(1).Reason.Contains("ersten Frühling"),"Kein Vlies in der Schonzeit");  // ↳ Prüft „Kein Vlies in der Schonzeit“
            for(int day=first.F.Day;day<=5;day++){first.F.Forecast="sun";Check(first.Finish().Ok,"Tagesabschluss");}  // ↳ Wiederholt den Schritt, solange day<=5
            var bed=first.F.Find(first.At(c)!.Id)!;  // ↳ Initialisiert bed mit first.F.Find(first.At(c)!.Id)!
            Check(first.FrostGrace&&first.FrostNights>0&&(first.History(bed)?.Frost??0)==0&&first.S.Frost!.Bitten==0&&  // ↳ Prüft „Schonzeit im ersten Frühling“
                first.FrostHeadline()==""&&first.Chain("frost").Stage==0,"Schonzeit im ersten Frühling");  // ↳ Verknüpft die Teilausdrücke mit ==
        }  // ↳ Ende von Beds
        Year(a,b);  // ↳ Ruft Year auf
        a.F.Money=b.F.Money=400;  // ↳ Setzt a.F.Money auf b.F.Money=400
        // Ein laufender Hof: „Heute am Hof“ nennt die Frostnacht vor jeder anderen Arbeit.
        a.F.Stats["sold"]=b.F.Stats["sold"]=Valley.SeasonedSales;  // ↳ Setzt a.F.Stats["sold"] auf b.F.Stats["sold"]=Valley.SeasonedSales
        Check(a.Established&&b.Established,"Laufender Hof");  // ↳ Prüft „Laufender Hof“
        List<Cell> cells=[];  // ↳ Initialisiert cells mit []
        for(int z=-12;z<=12&&cells.Count<crops.Length;z+=2)for(int x=-12;x<=12&&cells.Count<crops.Length;x+=2){  // ↳ Wiederholt den Schritt, solange z<=12&&cells.Count<crops.Length
            var c=new Cell(x,z);  // ↳ Initialisiert c mit ein neues Objekt vom Typ Cell
            if(c.Inside&&a.Order("hoe",c) is {Ok:true} r){Work(a,r);Work(b,b.Order("hoe",c));cells.Add(c);}  // ↳ Führt den Zweig aus, wenn c.Inside&&a.Order("hoe",c) is {Ok:true}…
        }  // ↳ Ende von Zählschleife
        Check(cells.Count==crops.Length,"Beete");  // ↳ Prüft „Beete“
        for(int i=0;i<cells.Count;i++){  // ↳ Wiederholt den Schritt, solange i<cells.Count
            var c=cells[i];string crop=crops[i];  // ↳ Initialisiert c mit cells[i]
            Both(v=>v.Buy(crop));Both(v=>v.Order("sow",c,crop));  // ↳ Ruft Both mit v=>v.Buy(crop) auf
            if(a.S.Water.Need(a.F.Find(a.At(c)!.Id)!)>0)Both(v=>v.Order("water",c));  // ↳ Ruft Both mit v=>v.Order("water",c) auf, falls a.S.Water.Need(a.F.Find(a.At(c)!.Id)!)>0
        }  // ↳ Ende von Zählschleife
        Tile[] Beds(Valley v)=>cells.Select(c=>v.F.Find(v.At(c)!.Id)!).ToArray();  // ↳ Definiert die lokale Funktion Beds
        // Vlies über das gefährdetste Beet: Zuerst kommen die wärmeliebenden Kulturen.
        Check(b.FleeceOffer(1) is {Ok:false} none&&none.Reason.Contains("ist aus"),"Vlies ohne Regel");  // ↳ Prüft „Vlies ohne Regel“
        var offer=a.FleeceOffer(1);  // ↳ Initialisiert offer mit a.FleeceOffer(1)
        decimal money=a.F.Money;  // ↳ Initialisiert money mit a.F.Money
        Check(offer.Ok&&offer.Cost==FrostLedger.Fee&&offer.Sites.Count==1&&Limit(a.F.Find(offer.Sites[0])!.Crop)==FrostLedger.Tender&&offer.Room==crops.Length,"Angebot");  // ↳ Prüft „Angebot“
        Check(a.ConfirmFleece(offer).Ok&&!a.ConfirmFleece(offer).Ok&&a.F.Money==money-FrostLedger.Fee&&a.F.Log.Expense["Vlies"]==FrostLedger.Fee&&  // ↳ Prüft „Vlies gebucht“
            a.FleecePaid==FrostLedger.Fee&&a.Fleeced(offer.Sites[0])&&a.FleeceOffer(1).Room==crops.Length-1,"Vlies gebucht");  // ↳ Verknüpft die Teilausdrücke mit ==
        int[] expected=new int[cells.Count];  // ↳ Initialisiert expected mit new int[cells.Count]
        int counted=0,warned=0,stepped=0;  // ↳ Legt counted, warned, stepped vom Typ int an
        for(int day=a.F.Day;day<=63;day++){  // ↳ Wiederholt den Schritt, solange day<=63
            a.F.Forecast=b.F.Forecast="sun";  // ↳ Setzt a.F.Forecast auf b.F.Forecast="sun"
            var beds=Beds(a);  // ↳ Initialisiert beds mit Beds(a)
            var nights=beds.Select(t=>Site(a,a.InspectPlant(t).Site.Temperature)+(a.Fleeced(t.Id)?FrostLedger.Cover:0)).ToArray();  // ↳ Initialisiert nights mit ein Array aus beds.Select(t=>Site(a,a.InspectPlant(t)…
            Check(beds.Select(a.BedNight).SequenceEqual(nights),$"Tag {day} · Nacht am Beet");  // ↳ Prüft beds.Select(a.BedNight)…
            var open=beds.Select(t=>!t.Ready).ToArray();  // ↳ Initialisiert open mit ein Array aus beds.Select(t=>!t.Ready)
            bool frost=Night(a.ClimateAt(a.Home).Temperature,a.F.Weather)<0;  // ↳ Initialisiert frost mit Night(a.ClimateAt(a.Home).Temperature,a.F…
            int threat=beds.Count(a.FrostThreat);  // ↳ Initialisiert threat mit beds.Count(a.FrostThreat)
            Check(threat==Enumerable.Range(0,beds.Length).Count(i=>frost&&open[i]&&nights[i]<Limit(crops[i])),$"Tag {day} · Warnung je Beet");  // ↳ Prüft threat==Enumerable.Range(0,beds…
            if(threat>0)warned++;  // ↳ Erhöht warned um eins, falls threat>0
            // „Heute am Hof“ führt genau dann zum Vlies, wenn ein Beet ohne Vlies heute Nacht erfriert und Vlies es davor
            // bewahrt. Das Angebot über so viele Beete deckt genau diese ab.
            var bare=Enumerable.Range(0,beds.Length).Where(i=>frost&&open[i]&&!a.Fleeced(beds[i].Id)&&nights[i]<Limit(crops[i])&&  // ↳ Initialisiert bare mit eine Liste aus Enumerable.Range(0,beds.Length).Where(i…
                nights[i]+FrostLedger.Cover>=Limit(crops[i])).Select(i=>beds[i]).ToList();  // ↳ Verknüpft die Teilausdrücke mit >=
            var step=a.FrostStep();  // ↳ Initialisiert step mit a.FrostStep()
            Check(b.FrostStep()==null&&b.NextStep().Stage!=StartStage.Frost&&(bare.Count==0||!a.FleeceOffer(bare.Count).Ok?step==null&&a.NextStep().Stage!=StartStage.Frost:  // ↳ Prüft b.FrostStep()==null&&b.NextStep(…
                step is {Stage:StartStage.Frost,Tool:"chain"} s&&s.Units==bare.Count&&s.Site==bare.OrderByDescending(t=>Limit(t.Crop)).ThenBy(t=>t.Id).First().Id&&  // ↳ Verknüpft die Teilausdrücke mit &&
                a.NextStep()==s&&s.Title.Contains("heute Nacht")&&s.Detail.Contains("Vlies")&&a.FleeceOffer(s.Units) is {Ok:true} cover&&  // ↳ Verknüpft die Teilausdrücke mit ==
                cover.Sites.Order().SequenceEqual(bare.Select(t=>t.Id).Order())),$"Tag {day} · Heute am Hof");  // ↳ Ruft SequenceEqual auf
            if(step!=null){  // ↳ Führt den Zweig aus, wenn step!=null
                // Reicht die Kasse nicht, nennt die Zeile die nächste Arbeit. Die Warnung bleibt in Hofpost und Talbote.
                decimal kept=a.F.Money;a.F.Money=0;  // ↳ Initialisiert kept mit a.F.Money
                Check(a.FrostStep()==null&&a.NextStep().Stage!=StartStage.Frost,$"Tag {day} · ohne Geld kein Vlies in Heute am Hof");  // ↳ Prüft a.FrostStep()==null&&a.NextStep(…
                a.F.Money=kept;stepped++;  // ↳ Setzt a.F.Money auf kept
            }  // ↳ Ende von Bedingung step!=null
            Check(a.Finish().Ok&&b.Finish().Ok,"Tagesabschluss");  // ↳ Prüft „Tagesabschluss“
            beds=Beds(a);  // ↳ Setzt beds auf Beds(a)
            var twins=Beds(b);  // ↳ Initialisiert twins mit Beds(b)
            for(int i=0;i<beds.Length;i++){  // ↳ Wiederholt den Schritt, solange i<beds.Length
                if(frost&&open[i]&&nights[i]<Limit(crops[i])){expected[i]++;counted++;}  // ↳ Führt den Zweig aus, wenn frost&&open[i]&&nights[i]<Limit(crops[i]…
                int got=a.History(beds[i])?.Frost??0;  // ↳ Initialisiert got mit a.History(beds[i])?… oder ersatzweise 0
                Check(got==expected[i]&&(b.History(twins[i])?.Frost??0)==0,  // ↳ Prüft got==expected[i]&&(b.History…
                    $"Tag {day} · {crops[i]} Frostnächte {got}/{expected[i]}, Nacht {nights[i]}, Grenze {Limit(crops[i])}");  // ↳ Übergibt $"Tag {day} · {crops[i]} Frostnächte…
                Check(a.FrostToll(beds[i])==Toll(1,expected[i])&&b.FrostToll(twins[i])==(0,0),$"Tag {day} · {crops[i]} Folge");  // ↳ Prüft a.FrostToll(beds[i])==Toll(1…
                Check(a.Game.HarvestUnits(beds[i])+a.FrostLoss(beds[i])==b.Game.HarvestUnits(twins[i]),  // ↳ Prüft a.Game.HarvestUnits(beds[i])+a…
                    $"Tag {day} · {crops[i]} Vorschau {a.Game.HarvestUnits(beds[i])}+{a.FrostLoss(beds[i])}/{b.Game.HarvestUnits(twins[i])}");  // ↳ Übergibt $"Tag {day} · {crops[i]} Vorschau {a.Game…
            }  // ↳ Ende von Zählschleife
            a=Reload(a);b=Reload(b);  // ↳ Setzt a auf Reload(a)
        }  // ↳ Ende von Zählschleife
        int under=Array.FindIndex(Beds(a),t=>a.Fleeced(t.Id));  // ↳ Initialisiert under mit Array.FindIndex(Beds(a),t=>a.Fleeced(t.Id)…
        Check(a.S.Frost!.Bitten==expected.Sum()&&b.S.Frost!.Bitten==0,"Beetnächte im Hauptbuch");  // ↳ Prüft „Beetnächte im Hauptbuch“
        int fewer=Beds(a).Sum(a.FrostLoss);  // ↳ Initialisiert fewer mit die Summe für Beds(a)
        // Am ersten Sommermorgen ist das Vlies abgenommen, und es gibt keines mehr bis zum nächsten Frühling.
        while(a.F.Season==0){a.F.Forecast="cloud";Check(a.Finish().Ok,"Frühlingsende");}  // ↳ Wiederholt den Block, solange a.F.Season==0
        Check(a.S.Frost.Covered.Count==0&&!a.FleeceOffer(1).Ok&&a.FleeceOffer(1).Reason.Contains("nur im Frühling"),"Vlies nach dem Frühling");  // ↳ Prüft „Vlies nach dem Frühling“
        // Ein Stand ohne Hauptbuch lädt und legt es am nächsten Morgen wieder an.
        b.S.Frost=null;  // ↳ Setzt b.S.Frost auf null
        var old=Reload(b);  // ↳ Initialisiert old mit Reload(b)
        Check(old.S.Frost==null&&old.FrostRule==FrostLedger.DefaultRule,"Alter Stand");  // ↳ Prüft „Alter Stand“
        Check(old.Finish().Ok&&old.S.Frost!=null&&old.S.Frost.Valid(old.F.Day,old.F.Next),"Alter Stand nach dem Abend");  // ↳ Prüft „Alter Stand nach dem Abend“
        Check(counted>0&&warned>0&&stepped>0&&expected.Any(n=>n>=2)&&under>=0,$"Frost, Warnung und Vlies wirken nicht wie erwartet ({string.Join("/",expected)}, Vlies auf {under})");  // ↳ Prüft counted>0&&warned>0&&stepped>0&&…
        Console.WriteLine($"OK SPÄTFROST BEETE · erster Frühling ohne Folgen und ohne Vlies · zweiter Frühling {crops.Length} Kulturen mit Grenzen {string.Join("/",crops.Select(Limit))} °C · "+  // ↳ Gibt $"OK SPÄTFROST BEETE · erster… aus
            $"{counted} Beetnächte mit Frost ({string.Join("/",expected)}), {warned} Tage mit Warnung je Beet, an {stepped} davon nennt „Heute am Hof“ die Frostnacht · Vlies für {Euro.Show(FrostLedger.Fee)} auf {crops[under]} hält {FrostLedger.Cover} Grad · Güte eine Stufe tiefer, ein Stück weniger ab zwei Nächten, {fewer} davon über Dauerschaden und Mindesternte hinaus · Vorschau gleich Vergleichshof abzüglich Frostverlust · Vlies am Frühlingsende abgenommen · alter Stand lädt");  // ↳ Ergänzt die Argumente von Console.WriteLine
    }  // ↳ Ende von Beds

    // Ein Apfelbaum blüht im zweiten Frühling, Spätfrost trifft die Blüten. Der erste Fruchtansatz im Sommer trägt
    // dann weniger Äpfel, mindestens einen. Der Baum ohne Regel trägt voll. Blüten erfrieren erst nach dem
    // Austrieb (BP-103.04): Derselbe Hof mit einem Baum, der noch in Winterruhe steht, behält frostharte Knospen.
    static void Blossoms()  // ↳ Definiert die Aktion Blossoms
    {  // ↳ Beginn von Blossoms
        var a=Valley.Create(151,"Oskar",true);var b=Valley.Create(151,"Oskar",true);  // ↳ Initialisiert a mit Valley.Create(151,"Oskar",true)
        // Derselbe Hof mit einem Aprikosenbaum: Wärmeliebende Bäume zählen schon einfache Frostnächte.
        var c=Valley.Create(151,"Oskar",true);c.F.Money=500;  // ↳ Initialisiert c mit Valley.Create(151,"Oskar",true)
        var d=Valley.Create(151,"Oskar",true);  // ↳ Vergleichshof mit Regel, dessen Apfelbaum noch ruht.
        Check(a.SetChainRules(0,0,1).Ok&&b.SetChainRules(0,0,0).Ok&&c.SetChainRules(0,0,1).Ok&&d.SetChainRules(0,0,1).Ok,"Regel");  // ↳ Prüft „Regel“
        Cell spot=new(-4,1);  // ↳ Initialisiert spot mit eine neue Instanz mit (-4,1)
        foreach(var v in new[]{a,b,d}){Work(v,v.Build("apple",spot));v.Advance(100);}  // ↳ Pflanzt den Apfelbaum auf drei Höfen.
        Work(c,c.BuildSite(new Site(0,"apple",spot,0,0){Cultivar="sort.ungarischebeste"}));c.Advance(100);  // ↳ Ruft Work auf
        FruitTree Tree(Valley v)=>v.Fruit(v.At(spot)!.Id)!;  // ↳ Definiert die lokale Funktion Tree
        Check(a.S.Trees.Count==1&&b.S.Trees.Count==1&&d.S.Trees.Count==1,"Pflanzung");  // ↳ Prüft „Pflanzung“
        for(int day=a.F.Day;day<=56;day++){  // ↳ Wiederholt den Schritt, solange day<=56
            foreach(var v in new[]{a,b,c,d}){  // ↳ Alle vier Höfe erleben dasselbe Jahr.
                Tree(v).Moisture=4;  // ↳ Setzt Tree(v).Moisture auf 4
                v.F.Forecast=day%3==0?"rain":"cloud";  // ↳ Setzt v.F.Forecast auf je nach day%3==0 entweder "rain" oder "cloud"
                Check(v.Finish().Ok,"Erstes Jahr");  // ↳ Prüft „Erstes Jahr“
            }  // ↳ Ende von Schleife über new[]{a,b,c,d}
        }  // ↳ Ende von Zählschleife
        Check(Tree(a).Days>=FrostLedger.Bloom&&Tree(a).Frost==0&&a.F.Season==0&&a.F.Year==2,"Blühfähig im zweiten Frühling");  // ↳ Prüft „Blühfähig im zweiten Frühling“
        Check(new[]{a,b,c,d}.All(v=>Tree(v).Rest is {Since:>0})&&!d.Sprouted(Tree(d)),"Winterruhe am ersten Frühlingsmorgen");  // ↳ Jeder Baum hat seinen ersten Winter beobachtet, der Apfelbaum ruht noch.
        // Die Bäume auf a, b und c treiben spätestens am ersten Frühlingsmorgen aus, der Baum auf d ruht weiter.
        foreach(var v in new[]{a,b,c}){var rest=Tree(v).Rest!;if(rest.Ended==0)rest.Ended=v.F.Day;if(rest.Bud==0)rest.Bud=v.F.Day;Check(v.Sprouted(Tree(v)),"Austrieb");}  // ↳ Setzt den Austrieb auf heute früh.
        int frosts=0,tender=0,dormant=0,late=0;  // ↳ Zählt Frostnächte und Nächte, in denen der Baum auf d noch ruht.
        for(int day=57;day<=59;day++){  // ↳ Wiederholt den Schritt, solange day<=59
            foreach(var v in new[]{a,b,c,d})Tree(v).Moisture=4;  // ↳ Hält alle Bäume feucht.
            int stage=Stage(Night(a.ClimateAt(a.Home).Temperature,a.F.Weather));  // ↳ Initialisiert stage mit Stage(Night(a.ClimateAt(a.Home)…
            bool open=d.Sprouted(Tree(d));  // ↳ Hat der ruhende Baum inzwischen nach eigener Wärme ausgetrieben?
            if(stage>=2)frosts++;  // ↳ Erhöht frosts um eins, falls stage>=2
            if(stage>=1)tender++;  // ↳ Erhöht tender um eins, falls stage>=1
            if(stage>=2&&!open)dormant++;  // ↳ Spätfrost auf ruhende Knospen.
            if(stage>=2&&open)late++;  // ↳ Spätfrost nach einem Austrieb aus eigener Wärme.
            a.F.Forecast=b.F.Forecast=c.F.Forecast=d.F.Forecast="sun";  // ↳ Klare Nächte für alle vier Höfe.
            Check(a.Finish().Ok&&b.Finish().Ok&&c.Finish().Ok&&d.Finish().Ok,"Frühlingstag");  // ↳ Prüft „Frühlingstag“
            Check(Tree(a).Frost==frosts&&Tree(b).Frost==0,$"Tag {day} · Blütenfrost {Tree(a).Frost}/{frosts}");  // ↳ Prüft Tree(a).Frost==frosts&&Tree(b)…
            Check(Tree(c).Frost==Math.Min(FrostLedger.Blossom,tender),$"Tag {day} · Aprikose {Tree(c).Frost}/{tender}");  // ↳ Prüft Tree(c).Frost==Math.Min…
            Check(Tree(d).Frost==late,$"Tag {day} · ruhende Knospen {Tree(d).Frost}/{late}");  // ↳ Ruhende Knospen erfrieren nicht.
        }  // ↳ Ende von Zählschleife
        Check(dormant>0&&dormant+late==frosts,"Spätfrost auf ruhende Knospen");  // ↳ Mindestens eine Frostnacht traf den ruhenden Baum ohne Folgen.
        Check(tender>=frosts&&Valley.FruitOf(c.At(spot)!.Cultivar).Key=="apricot","Aprikose empfindlicher als Apfel");  // ↳ Prüft „Aprikose empfindlicher als Apfel“
        Check(frosts>0&&a.BlossomLoss(Tree(a))==1&&b.BlossomLoss(Tree(b))==0,"Spätfrost auf den Blüten");  // ↳ Prüft „Spätfrost auf den Blüten“
        a=Reload(a);b=Reload(b);  // ↳ Setzt a auf Reload(a)
        var link=a.FrostChain().Links.Single(l=>l.Key=="blossom");  // ↳ Initialisiert link mit den eindeutigen Treffer aus a.FrostChain().Links
        Check(link.Level>0&&link.Title=="Erfrorene Obstblüten"&&link.Value=="1 von 1 Apfelbäumen mit Blütenfrost · bis 1 Apfel weniger je Ansatz","Glied Blütenfrost · "+link.Value);  // ↳ Zahl und Fruchtwort passen zusammen, bis zum 23.12. „bis 1 Äpfel weniger“.
        // Am Aprikosenbaum spricht das Glied von Aprikosen, die Erklärung nennt die frühere Schwelle wärmeliebender Obstarten und der Rat
        // den Mehrertrag der Sorten. Bis zum 23.12. sprachen Titel, Erklärung und Rat auch hier von Äpfeln und zwei Äpfeln mehr je Ansatz.
        var apricot=c.FrostChain().Links.Single(l=>l.Key=="blossom");  // ↳ Hof mit Ungarischer Beste und derselben Regel wie a.
        string told=$"{apricot.Title} {apricot.Value} {apricot.Cause} {apricot.Advice}";  // ↳ Alles, was das Glied anzeigt.
        Check(apricot.Value=="1 von 1 Aprikosenbäumen mit Blütenfrost · bis 1 Aprikose weniger je Ansatz"&&apricot.Cause.Contains("bei Aprikose, Pfirsich und Granatapfel schon in einer einfachen Frostnacht")&&  // ↳ Wie BlossomStage nach dem Klima im Pflanzenatlas.
            apricot.Cause.Contains("Mindestens eine Frucht bleibt.")&&apricot.Advice.Contains("Pollenspender derselben Frucht in der Nähe bringt je nach Sorte 1 bis 3 Früchte mehr je Ansatz")&&  // ↳ Bonus 1 bis 3 aus Inhalte/sort.json.
            !told.Contains("Apfel")&&!told.Contains("Äpfel"),"Glied Blütenfrost an der Aprikose · "+apricot.Value);  // ↳ Granatapfel zählt nicht, Contains unterscheidet Groß- und Kleinschreibung.
        for(int i=0;i<40&&(Tree(a).Fruit==0||Tree(b).Fruit==0);i++){  // ↳ Wiederholt den Schritt, solange i<40&&(Tree(a).Fruit==0||Tree(b).Fruit==0)
            foreach(var v in new[]{a,b}){Tree(v).Moisture=4;v.F.Forecast="cloud";Check(v.Finish().Ok,"Sommer");}  // ↳ Verarbeitet jedes v aus new[]{a,b}
        }  // ↳ Ende von Zählschleife
        Check(Tree(b).Fruit==4&&Tree(a).Fruit==3&&a.S.Frost!.Apples==1&&b.S.Frost!.Apples==0,$"Fruchtansatz {Tree(a).Fruit}/{Tree(b).Fruit}");  // ↳ Prüft Tree(b).Fruit==4&&Tree(a).Fruit=…
        Check(a.FrostChain().Links.Single(l=>l.Key=="blossom").Value.EndsWith("mit Blütenfrost · bis 1 Apfel weniger je Ansatz · bisher 1 Apfel weniger"),"Blütenfrost nach dem Ansatz");  // ↳ Der gezählte Verlust steht in der Einzahl, bis zum 23.12. „bisher 1 Äpfel weniger“.
        a=Reload(a);  // ↳ Setzt a auf Reload(a)
        Proven.Mark(ContentProof.Frost,"schaden.frost");  // ↳ BP-115.07 · Blütenfrost nur im Blühfenster, gekürzter Fruchtansatz, Glied der Kette, Laden.
        Console.WriteLine($"OK SPÄTFROST BLÜTEN · {frosts} {(frosts==1?"Nacht":"Nächte")} mit Spätfrost auf einem ausgetriebenen Apfelbaum im zweiten Frühling, {dormant} davon ohne Folgen für einen Baum in Winterruhe · erster Sommeransatz 3 statt 4 Äpfel, ohne Regel voll · Stand mit gemindertem Ansatz lädt · Glied „Erfrorene Obstblüten“ mit „1 Apfel“, am Aprikosenbaum mit „1 Aprikose“ und Rat nach Sorte");  // ↳ Gibt $"OK SPÄTFROST BLÜTEN · {frosts}… aus
        Console.WriteLine($"OK TESTNACHWEIS FROST · {Proven.Settle(ContentProof.Frost)} Katalogkarte mit Blühfenster, Fruchtansatz, Wirkungskette und Laden");  // ↳ Vergleicht Nachweis und Durchlauf der Spätfrostprobe.
    }  // ↳ Ende von Blossoms

    // Spätfrost lässt frostempfindliche Ware im Tal knapp werden. Die Lücke teilt sich Angebot, Preise und
    // Vertrauen mit Trockenheit und Dauerregen. Warnung am Morgen, Talbote und Kette nennen dieselbe Lage.
    static void Market()  // ↳ Definiert die Aktion Market
    {  // ↳ Beginn von Market
        var v=Valley.Create(263);  // ↳ Initialisiert v mit Valley.Create(263)
        Check(v.SetChainRules(0,0,2).Ok,"Regel Mittel");  // ↳ Prüft „Regel Mittel“
        v.BeginObserving();  // ↳ Ruft v.BeginObserving auf
        Year(v);  // ↳ Ruft Year mit v auf
        v.Observe();  // ↳ Ruft v.Observe auf
        int gap=0,frosts=0,noted=0;  // ↳ Legt gap, frosts, noted vom Typ int an
        string[] goods=["tomato","carrot","lettuce"];  // ↳ Initialisiert goods mit ["tomato","carrot","lettuce"]
        for(int day=57;day<=66;day++){  // ↳ Wiederholt den Schritt, solange day<=66
            v.F.Forecast=day<=60?"sun":"cloud";  // ↳ Setzt v.F.Forecast auf je nach day<=60 entweder "sun" oder "cloud"
            var (low,stage)=v.FrostTonight;  // ↳ Setzt var (low,stage) auf v.FrostTonight
            if(stage>0){  // ↳ Führt den Zweig aus, wenn stage>0
                Check(v.FrostHeadline().StartsWith(Valley.FrostStageName(stage)+" erwartet · heute Nacht bis "+low+" °C")&&v.LeadingChain=="frost"&&  // ↳ Prüft v.FrostHeadline().StartsWith…
                    v.ChainHeadline()==v.FrostHeadline()&&v.Chain("frost").Stage==stage,$"Tag {day} · Talbote");  // ↳ Verknüpft die Teilausdrücke mit ==
                Check(v.Notices.Any(n=>n.Path=="chain"&&n.Day==day&&n.Text.StartsWith(Valley.FrostStageName(stage)+" erwartet")&&n.Kind==BulletinKind.Warning),$"Tag {day} · Hofpost");  // ↳ Prüft v.Notices.Any(n=>n.Path=…
                noted++;  // ↳ Erhöht noted um eins
            }  // ↳ Ende von Bedingung stage>0
            Check(v.Finish().Ok,"Tagesabschluss");  // ↳ Prüft „Tagesabschluss“
            v.Observe();  // ↳ Ruft v.Observe auf
            if(stage>=2){gap=Math.Min(Math.Max(30,gap),gap+3*2*stage);frosts++;}  // ↳ Führt den Zweig aus, wenn stage>=2
            else gap=Math.Max(0,gap-2);  // ↳ Führt den Alternativzweig aus
            Check(v.S.Frost!.Shortage==gap&&v.RegionalShortage==gap&&goods.All(g=>v.Scarcity(g)==gap*Sensitivity(g)/100),  // ↳ Prüft v.S.Frost!.Shortage==gap&&v…
                $"Tag {day} · Lücke {v.S.Frost.Shortage}/{gap}, Tomate +{v.Scarcity("tomato")} %");  // ↳ Übergibt $"Tag {day} · Lücke {v.S.Frost…
            if(day==60){v=Reload(v);v.BeginObserving();}  // ↳ Führt den Zweig aus, wenn day==60
        }  // ↳ Ende von Zählschleife
        var frost=v.S.Frost??throw new InvalidOperationException("Frostdaten nach dem Laden nicht vorhanden");  // ↳ Die Erholungsdauer braucht den gespeicherten Frostverlauf.
        Check(frosts>0&&noted>0&&gap<frost.Most,$"Spätfrost, Warnung und Erholung ({frosts}, {noted}, {gap}/{frost.Most})");  // ↳ Prüft die Erholung gegen den stärksten beobachteten Frost.
        var chain=v.FrostChain();  // ↳ Initialisiert chain mit v.FrostChain()
        Check(chain.Links.Select(l=>l.Key).SequenceEqual(["weather","risk","fleece","bitten","grade","yield","blossom","supply","price","mood","profit","relations"])&&  // ↳ Prüft „Zwölf Glieder“
            v.Chains().Select(c=>c.Key).SequenceEqual(["drought","wet","frost","heat","downpour"])&&chain.Links.Single(l=>l.Key=="supply").Value.Contains($"{100-gap} %"),"Zwölf Glieder");  // ↳ Ruft SequenceEqual auf
        // Aus zählt nur mit: keine Lücke, kein Aufschlag, Glieder nennen die Regel.
        Check(v.SetFrostRule(0).Ok&&v.RegionalShortage==0&&v.Scarcity("tomato")==0&&  // ↳ Prüft „Regel aus“
            v.FrostChain().Links.Where(l=>l.Key is "risk" or "fleece" or "bitten" or "grade" or "yield" or "blossom" or "supply" or "price").All(l=>l.Cause.StartsWith("Regel „Spätfrost“ ist aus")),"Regel aus");  // ↳ Ruft All auf
        Check(v.SetChainRules(1,1,2).Ok&&v.FrostRule==2&&v.S.Frost.Shortage==gap&&!v.SetChainRules(1,1,4).Ok&&v.DryRule==1,"Vorgabe für alle Wetterregeln");  // ↳ Prüft „Vorgabe für alle Wetterregeln“
        Console.WriteLine($"OK SPÄTFROST MARKT · Regel Mittel im zweiten Frühling · {frosts} {(frosts==1?"Nacht":"Nächte")} mit Spätfrost, Lücke bis {v.S.Frost.Most} %, danach täglich 2 Punkte weniger · Aufschlag Tomate, Möhre, Salat im Verhältnis 3:2:1 · Warnung am Morgen in der Hofpost und im Talboten · zwölf Glieder · Aus zählt nur mit");  // ↳ Gibt $"OK SPÄTFROST MARKT · Regel… aus
    }  // ↳ Ende von Market
}  // ↳ Ende von FrostTests
