using Bloom;
namespace Tal;

// Wirkungskette Spätfrost. Jede Frühlingsnacht wird unabhängig aus dem Tagesklima nachgerechnet, jedes Glied
// gegen einen Vergleichshof mit abgeschalteter Regel geprüft. Die Mehrjahresprüfung aller Wetterketten steht
// in ChainTests.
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
    // Unabhängig nachgerechnet: Nacht nach dem Tag, Stufe nach der tiefsten Temperatur, Folge je Regel.
    static int Night(float day,string weather)=>(int)Math.Floor(day-(weather=="sun"?9f:weather=="cloud"?5f:3f));
    static int Stage(int low)=>low>=0?0:low<=-5?3:low<=-2?2:1;
    static (int Missing,int Grade) Toll(int rule,int frost)=>rule switch{
        1=>(frost>=2?1:0,frost>=1?-1:0),
        2=>(frost>=3?2:frost>=2?1:0,frost>=1?-1:0),
        3=>(frost>=3?3:frost>=2?2:frost>=1?1:0,frost>=1?-1:0),
        _=>(0,0)};
    static int Limit(string crop)=>Valley.Atlas.Profiles[crop].Climate switch{"warm"=>0,"kühl"=>-4,_=>-1};
    // Die Nacht am Beet: Nacht am Hof, um ein Drittel des Unterschieds im Tagesklima verschoben, höchstens
    // zwei Grad kälter und eines wärmer.
    static int Site(Valley v,float site){float home=v.ClimateAt(v.Home).Temperature;return Night(home,v.F.Weather)+Math.Clamp((int)((site-home)/3f),-2,1);}
    static int Sensitivity(string good)=>Valley.Atlas.Profiles.TryGetValue(good,out var p)?(p.Climate=="warm"?150:p.Climate=="kühl"?50:100):
        Valley.Content.Recipe(good)?Sensitivity(Valley.Content.Goods[good].Input)/2:0;
    // Ein Jahr mit Regen und Wolken im Wechsel: keine Trockenperiode, keine nasse Phase, keine Frostnacht unter Sonne.
    static void Year(params Valley[] farms)
    {
        for(int day=farms[0].F.Day;day<=56;day++){
            foreach(var v in farms){
                v.F.Forecast=day%3==0?"rain":"cloud";
                Check(v.Finish().Ok,"Erstes Jahr");
            }
        }
        Check(farms.All(v=>v.F.Day==57&&v.F.Season==0&&v.F.Year==2&&!v.FrostGrace),"Zweiter Frühling");
    }

    public static void Run()
    {
        Nights([1,263,9331,182971],3);
        Beds();
        Blossoms();
        Market();
    }

    // Drei Spieljahre mit dem Wetter des Spiels: Jede Frostnacht im Frühling wird gebucht, sonst keine.
    // Der Frühling beginnt am ersten Frühlingsmorgen und endet am ersten Sommermorgen.
    static void Nights(uint[] seeds,int years)
    {
        int springs=0,nights=0,late=0,hard=0,lowest=0,latest=0;
        List<string> rows=[];
        foreach(uint seed in seeds){
            var v=Valley.Create(seed);
            Check(v.F.Season==0&&v.F.Day==1,"Das Spiel beginnt im Frühling");
            int count=0,peak=0,low=0,last=0,level=0,cold=0,begin=1,yearNights=0,yearLate=0;
            springs++;
            for(int day=1;day<=56*years;day++){
                Check(v.F.Day==day,"Kalender");
                int now=v.F.Season,date=v.F.Date;
                string weather=v.F.Weather;
                float temperature=v.ClimateAt(v.Home).Temperature;
                int expect=Math.Max(-30,Night(temperature,weather));
                Check(v.FrostTonight==(now==0?(expect,Stage(expect)):(0,0)),"Warnung am Tag");
                Check(v.Finish().Ok,"Tagesabschluss");
                var f=v.S.Frost;
                Check(f!=null&&f.Valid(v.F.Day,v.F.Next),"Hauptbuch");
                if(now==0){
                    int stage=Stage(expect);
                    if(stage>0){
                        count++;last=day;level=stage;cold=expect;low=Math.Min(low,expect);peak=Math.Max(peak,stage);
                        nights++;yearNights++;latest=Math.Max(latest,date);
                        if(stage>=2){late++;yearLate++;}
                        if(stage==3)hard++;
                        lowest=Math.Min(lowest,expect);
                    }
                }
                if(v.F.Season==0&&now!=0){
                    rows.Add($"{seed}/{(day-1)/56+1}:{yearNights}/{yearLate}");
                    begin=v.F.Day;count=peak=low=yearNights=yearLate=0;
                    if(day<56*years)springs++;
                }
                Check(f!.Begin==(v.F.Season==0?begin:0)&&f.Nights==count&&f.Low==low&&f.Peak==peak,
                    $"Startwert {seed} Tag {day} · Frühling {f.Begin}/{begin}, Nächte {f.Nights}/{count}, tiefste {f.Low}/{low}");
                Check(f.Last==last&&f.Level==level&&f.Cold==cold&&v.FrostStage==(last>0&&v.F.Day-last<3?level:0),
                    $"Startwert {seed} Tag {day} · letzte Frostnacht {f.Last}/{last}, Stufe {f.Level}/{level}");
                Check(v.F.Year>1||f.Shortage==0,"Schonzeit im Tal");
                if(day%9==0)v=Reload(v);
            }
            Check(v.FrostHistory.All(e=>e.Peak>=2)&&v.FrostHistory.Count<=years,"Verlauf");
        }
        Check(nights>0&&late>0,"In drei Jahren kein Spätfrost");
        Console.WriteLine($"OK SPÄTFROST NÄCHTE · {seeds.Length} Startwerte, {years} Jahre, {springs} Frühlinge · {nights} Frostnächte, davon {late} Spätfrost und {hard} streng · tiefste {lowest} °C · späteste am Frühlingstag {latest} · je Frühling Nächte/Spätfrost {string.Join(" ",rows)}");
    }

    // Eine Woche klarer Himmel zu Beginn des zweiten Frühlings auf zwei gleichen Höfen, einmal mit Regel Leicht,
    // einmal ohne. Jedes Freilandbeet zählt genau die Frostnächte, deren eigene Nacht unter die Grenze seiner
    // Kultur fällt, Vlies hält sie um FrostLedger.Cover Grad wärmer. Vorschau, Zähler und Vergleichshof stimmen überein.
    // Im ersten Frühling des Hofes zählt kein Beet und es gibt kein Vlies.
    static void Beds()
    {
        string[] crops=["tomato","zucchini","carrot","lettuce"];
        Check(crops.All(c=>Valley.FrostLimit(PlantRange.For(Valley.Atlas.Profiles[c]))==Limit(c)),"Frostgrenzen laut Katalog");
        var a=Valley.Create(263);var b=Valley.Create(263);
        Check(a.SetChainRules(0,0,1).Ok&&b.SetChainRules(0,0,0).Ok&&a.FrostRule==1&&b.FrostRule==0,"Regel");
        void Both(Func<Valley,Result> action){Work(a,action(a));Work(b,action(b));}
        // Schonzeit: Die erste Woche des Hofes unter klarem Himmel bringt Frostnächte, aber kein Beet zählt.
        {
            var first=Valley.Create(263);first.F.Money=400;
            var c=new Cell(0,0);
            Work(first,first.Order("hoe",c));Work(first,first.Buy("tomato"));Work(first,first.Order("sow",c,"tomato"));
            Check(!first.FleeceOffer(1).Ok&&first.FleeceOffer(1).Reason.Contains("ersten Frühling"),"Kein Vlies in der Schonzeit");
            for(int day=first.F.Day;day<=5;day++){first.F.Forecast="sun";Check(first.Finish().Ok,"Tagesabschluss");}
            var bed=first.F.Find(first.At(c)!.Id)!;
            Check(first.FrostGrace&&first.FrostNights>0&&(first.History(bed)?.Frost??0)==0&&first.S.Frost!.Bitten==0&&
                first.FrostHeadline()==""&&first.Chain("frost").Stage==0,"Schonzeit im ersten Frühling");
        }
        Year(a,b);
        a.F.Money=b.F.Money=400;
        // Ein laufender Hof: „Heute am Hof“ nennt die Frostnacht vor jeder anderen Arbeit.
        a.F.Stats["sold"]=b.F.Stats["sold"]=Valley.SeasonedSales;
        Check(a.Established&&b.Established,"Laufender Hof");
        List<Cell> cells=[];
        for(int z=-12;z<=12&&cells.Count<crops.Length;z+=2)for(int x=-12;x<=12&&cells.Count<crops.Length;x+=2){
            var c=new Cell(x,z);
            if(c.Inside&&a.Order("hoe",c) is {Ok:true} r){Work(a,r);Work(b,b.Order("hoe",c));cells.Add(c);}
        }
        Check(cells.Count==crops.Length,"Beete");
        for(int i=0;i<cells.Count;i++){
            var c=cells[i];string crop=crops[i];
            Both(v=>v.Buy(crop));Both(v=>v.Order("sow",c,crop));
            if(a.S.Water.Need(a.F.Find(a.At(c)!.Id)!)>0)Both(v=>v.Order("water",c));
        }
        Tile[] Beds(Valley v)=>cells.Select(c=>v.F.Find(v.At(c)!.Id)!).ToArray();
        // Vlies über das gefährdetste Beet: Zuerst kommen die wärmeliebenden Kulturen.
        Check(b.FleeceOffer(1) is {Ok:false} none&&none.Reason.Contains("ist aus"),"Vlies ohne Regel");
        var offer=a.FleeceOffer(1);
        decimal money=a.F.Money;
        Check(offer.Ok&&offer.Cost==FrostLedger.Fee&&offer.Sites.Count==1&&Limit(a.F.Find(offer.Sites[0])!.Crop)==FrostLedger.Tender&&offer.Room==crops.Length,"Angebot");
        Check(a.ConfirmFleece(offer).Ok&&!a.ConfirmFleece(offer).Ok&&a.F.Money==money-FrostLedger.Fee&&a.F.Log.Expense["Vlies"]==FrostLedger.Fee&&
            a.FleecePaid==FrostLedger.Fee&&a.Fleeced(offer.Sites[0])&&a.FleeceOffer(1).Room==crops.Length-1,"Vlies gebucht");
        int[] expected=new int[cells.Count];
        int counted=0,warned=0,stepped=0;
        for(int day=a.F.Day;day<=63;day++){
            a.F.Forecast=b.F.Forecast="sun";
            var beds=Beds(a);
            var nights=beds.Select(t=>Site(a,a.InspectPlant(t).Site.Temperature)+(a.Fleeced(t.Id)?FrostLedger.Cover:0)).ToArray();
            Check(beds.Select(a.BedNight).SequenceEqual(nights),$"Tag {day} · Nacht am Beet");
            var open=beds.Select(t=>!t.Ready).ToArray();
            bool frost=Night(a.ClimateAt(a.Home).Temperature,a.F.Weather)<0;
            int threat=beds.Count(a.FrostThreat);
            Check(threat==Enumerable.Range(0,beds.Length).Count(i=>frost&&open[i]&&nights[i]<Limit(crops[i])),$"Tag {day} · Warnung je Beet");
            if(threat>0)warned++;
            // „Heute am Hof“ führt genau dann zum Vlies, wenn ein Beet ohne Vlies heute Nacht erfriert und Vlies es davor
            // bewahrt. Das Angebot über so viele Beete deckt genau diese ab.
            var bare=Enumerable.Range(0,beds.Length).Where(i=>frost&&open[i]&&!a.Fleeced(beds[i].Id)&&nights[i]<Limit(crops[i])&&
                nights[i]+FrostLedger.Cover>=Limit(crops[i])).Select(i=>beds[i]).ToList();
            var step=a.FrostStep();
            Check(b.FrostStep()==null&&b.NextStep().Stage!=StartStage.Frost&&(bare.Count==0||!a.FleeceOffer(bare.Count).Ok?step==null&&a.NextStep().Stage!=StartStage.Frost:
                step is {Stage:StartStage.Frost,Tool:"chain"} s&&s.Units==bare.Count&&s.Site==bare.OrderByDescending(t=>Limit(t.Crop)).ThenBy(t=>t.Id).First().Id&&
                a.NextStep()==s&&s.Title.Contains("heute Nacht")&&s.Detail.Contains("Vlies")&&a.FleeceOffer(s.Units) is {Ok:true} cover&&
                cover.Sites.Order().SequenceEqual(bare.Select(t=>t.Id).Order())),$"Tag {day} · Heute am Hof");
            if(step!=null){
                // Reicht die Kasse nicht, nennt die Zeile die nächste Arbeit. Die Warnung bleibt in Hofpost und Talbote.
                decimal kept=a.F.Money;a.F.Money=0;
                Check(a.FrostStep()==null&&a.NextStep().Stage!=StartStage.Frost,$"Tag {day} · ohne Geld kein Vlies in Heute am Hof");
                a.F.Money=kept;stepped++;
            }
            Check(a.Finish().Ok&&b.Finish().Ok,"Tagesabschluss");
            beds=Beds(a);
            var twins=Beds(b);
            for(int i=0;i<beds.Length;i++){
                if(frost&&open[i]&&nights[i]<Limit(crops[i])){expected[i]++;counted++;}
                int got=a.History(beds[i])?.Frost??0;
                Check(got==expected[i]&&(b.History(twins[i])?.Frost??0)==0,
                    $"Tag {day} · {crops[i]} Frostnächte {got}/{expected[i]}, Nacht {nights[i]}, Grenze {Limit(crops[i])}");
                Check(a.FrostToll(beds[i])==Toll(1,expected[i])&&b.FrostToll(twins[i])==(0,0),$"Tag {day} · {crops[i]} Folge");
                Check(a.Game.HarvestUnits(beds[i])+a.FrostLoss(beds[i])==b.Game.HarvestUnits(twins[i]),
                    $"Tag {day} · {crops[i]} Vorschau {a.Game.HarvestUnits(beds[i])}+{a.FrostLoss(beds[i])}/{b.Game.HarvestUnits(twins[i])}");
            }
            a=Reload(a);b=Reload(b);
        }
        int under=Array.FindIndex(Beds(a),t=>a.Fleeced(t.Id));
        Check(a.S.Frost!.Bitten==expected.Sum()&&b.S.Frost!.Bitten==0,"Beetnächte im Hauptbuch");
        int fewer=Beds(a).Sum(a.FrostLoss);
        // Am ersten Sommermorgen ist das Vlies abgenommen, und es gibt keines mehr bis zum nächsten Frühling.
        while(a.F.Season==0){a.F.Forecast="cloud";Check(a.Finish().Ok,"Frühlingsende");}
        Check(a.S.Frost.Covered.Count==0&&!a.FleeceOffer(1).Ok&&a.FleeceOffer(1).Reason.Contains("nur im Frühling"),"Vlies nach dem Frühling");
        // Ein Stand ohne Hauptbuch lädt und legt es am nächsten Morgen wieder an.
        b.S.Frost=null;
        var old=Reload(b);
        Check(old.S.Frost==null&&old.FrostRule==FrostLedger.DefaultRule,"Alter Stand");
        Check(old.Finish().Ok&&old.S.Frost!=null&&old.S.Frost.Valid(old.F.Day,old.F.Next),"Alter Stand nach dem Abend");
        Check(counted>0&&warned>0&&stepped>0&&expected.Any(n=>n>=2)&&under>=0,$"Frost, Warnung und Vlies wirken nicht wie erwartet ({string.Join("/",expected)}, Vlies auf {under})");
        Console.WriteLine($"OK SPÄTFROST BEETE · erster Frühling ohne Folgen und ohne Vlies · zweiter Frühling {crops.Length} Kulturen mit Grenzen {string.Join("/",crops.Select(Limit))} °C · "+
            $"{counted} Beetnächte mit Frost ({string.Join("/",expected)}), {warned} Tage mit Warnung je Beet, an {stepped} davon nennt „Heute am Hof“ die Frostnacht · Vlies für {Euro.Show(FrostLedger.Fee)} auf {crops[under]} hält {FrostLedger.Cover} Grad · Güte eine Stufe tiefer, ein Stück weniger ab zwei Nächten, {fewer} davon über Dauerschaden und Mindesternte hinaus · Vorschau gleich Vergleichshof abzüglich Frostverlust · Vlies am Frühlingsende abgenommen · alter Stand lädt");
    }

    // Ein Apfelbaum blüht im zweiten Frühling, Spätfrost trifft die Blüten. Der erste Fruchtansatz im Sommer trägt
    // dann weniger Äpfel, mindestens einen. Der Baum ohne Regel trägt voll.
    static void Blossoms()
    {
        var a=Valley.Create(151,"Oskar",true);var b=Valley.Create(151,"Oskar",true);
        Check(a.SetChainRules(0,0,1).Ok&&b.SetChainRules(0,0,0).Ok,"Regel");
        Cell spot=new(-4,1);
        foreach(var v in new[]{a,b}){Work(v,v.Build("apple",spot));v.Advance(100);}
        FruitTree Tree(Valley v)=>v.Fruit(v.At(spot)!.Id)!;
        Check(a.S.Trees.Count==1&&b.S.Trees.Count==1,"Pflanzung");
        for(int day=a.F.Day;day<=56;day++){
            foreach(var v in new[]{a,b}){
                Tree(v).Moisture=4;
                v.F.Forecast=day%3==0?"rain":"cloud";
                Check(v.Finish().Ok,"Erstes Jahr");
            }
        }
        Check(Tree(a).Days>=FrostLedger.Bloom&&Tree(a).Frost==0&&a.F.Season==0&&a.F.Year==2,"Blühfähig im zweiten Frühling");
        int frosts=0;
        for(int day=57;day<=59;day++){
            foreach(var v in new[]{a,b})Tree(v).Moisture=4;
            int stage=Stage(Night(a.ClimateAt(a.Home).Temperature,a.F.Weather));
            if(stage>=2)frosts++;
            a.F.Forecast=b.F.Forecast="sun";
            Check(a.Finish().Ok&&b.Finish().Ok,"Frühlingstag");
            Check(Tree(a).Frost==frosts&&Tree(b).Frost==0,$"Tag {day} · Blütenfrost {Tree(a).Frost}/{frosts}");
        }
        Check(frosts>0&&a.BlossomLoss(Tree(a))==1&&b.BlossomLoss(Tree(b))==0,"Spätfrost auf den Blüten");
        a=Reload(a);b=Reload(b);
        var link=a.FrostChain().Links.Single(l=>l.Key=="blossom");
        Check(link.Level>0&&link.Value.Contains("1 von 1 Apfelbäumen mit Blütenfrost"),"Glied Blütenfrost");
        for(int i=0;i<40&&(Tree(a).Fruit==0||Tree(b).Fruit==0);i++){
            foreach(var v in new[]{a,b}){Tree(v).Moisture=4;v.F.Forecast="cloud";Check(v.Finish().Ok,"Sommer");}
        }
        Check(Tree(b).Fruit==4&&Tree(a).Fruit==3&&a.S.Frost!.Apples==1&&b.S.Frost!.Apples==0,$"Fruchtansatz {Tree(a).Fruit}/{Tree(b).Fruit}");
        a=Reload(a);
        Console.WriteLine($"OK SPÄTFROST BLÜTEN · {frosts} {(frosts==1?"Nacht":"Nächte")} mit Spätfrost auf einem blühfähigen Apfelbaum im zweiten Frühling · erster Sommeransatz 3 statt 4 Äpfel, ohne Regel voll · Stand mit gemindertem Ansatz lädt");
    }

    // Spätfrost lässt frostempfindliche Ware im Tal knapp werden. Die Lücke teilt sich Angebot, Preise und
    // Vertrauen mit Trockenheit und Dauerregen. Warnung am Morgen, Talbote und Kette nennen dieselbe Lage.
    static void Market()
    {
        var v=Valley.Create(263);
        Check(v.SetChainRules(0,0,2).Ok,"Regel Mittel");
        v.BeginObserving();
        Year(v);
        v.Observe();
        int gap=0,frosts=0,noted=0;
        string[] goods=["tomato","carrot","lettuce"];
        for(int day=57;day<=66;day++){
            v.F.Forecast=day<=60?"sun":"cloud";
            var (low,stage)=v.FrostTonight;
            if(stage>0){
                Check(v.FrostHeadline().StartsWith(Valley.FrostStageName(stage)+" erwartet · heute Nacht bis "+low+" °C")&&v.LeadingChain=="frost"&&
                    v.ChainHeadline()==v.FrostHeadline()&&v.Chain("frost").Stage==stage,$"Tag {day} · Talbote");
                Check(v.Notices.Any(n=>n.Path=="chain"&&n.Day==day&&n.Text.StartsWith(Valley.FrostStageName(stage)+" erwartet")&&n.Kind==BulletinKind.Warning),$"Tag {day} · Hofpost");
                noted++;
            }
            Check(v.Finish().Ok,"Tagesabschluss");
            v.Observe();
            if(stage>=2){gap=Math.Min(Math.Max(30,gap),gap+3*2*stage);frosts++;}
            else gap=Math.Max(0,gap-2);
            Check(v.S.Frost!.Shortage==gap&&v.RegionalShortage==gap&&goods.All(g=>v.Scarcity(g)==gap*Sensitivity(g)/100),
                $"Tag {day} · Lücke {v.S.Frost.Shortage}/{gap}, Tomate +{v.Scarcity("tomato")} %");
            if(day==60){v=Reload(v);v.BeginObserving();}
        }
        Check(frosts>0&&noted>0&&gap<v.S.Frost!.Most,$"Spätfrost, Warnung und Erholung ({frosts}, {noted}, {gap}/{v.S.Frost.Most})");
        var chain=v.FrostChain();
        Check(chain.Links.Select(l=>l.Key).SequenceEqual(["weather","risk","fleece","bitten","grade","yield","blossom","supply","price","mood","profit","relations"])&&
            v.Chains().Select(c=>c.Key).SequenceEqual(["drought","wet","frost"])&&chain.Links.Single(l=>l.Key=="supply").Value.Contains($"{100-gap} %"),"Zwölf Glieder");
        // Aus zählt nur mit: keine Lücke, kein Aufschlag, Glieder nennen die Regel.
        Check(v.SetFrostRule(0).Ok&&v.RegionalShortage==0&&v.Scarcity("tomato")==0&&
            v.FrostChain().Links.Where(l=>l.Key is "risk" or "fleece" or "bitten" or "grade" or "yield" or "blossom" or "supply" or "price").All(l=>l.Cause.StartsWith("Regel „Spätfrost“ ist aus")),"Regel aus");
        Check(v.SetChainRules(1,1,2).Ok&&v.FrostRule==2&&v.S.Frost.Shortage==gap&&!v.SetChainRules(1,1,4).Ok&&v.DryRule==1,"Vorgabe für alle Wetterregeln");
        Console.WriteLine($"OK SPÄTFROST MARKT · Regel Mittel im zweiten Frühling · {frosts} {(frosts==1?"Nacht":"Nächte")} mit Spätfrost, Lücke bis {v.S.Frost.Most} %, danach täglich 2 Punkte weniger · Aufschlag Tomate, Möhre, Salat im Verhältnis 3:2:1 · Warnung am Morgen in der Hofpost und im Talboten · zwölf Glieder · Aus zählt nur mit");
    }
}
