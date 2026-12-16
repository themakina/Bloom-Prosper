using Bloom;
namespace Tal;

// Wirkungskette Trockenheit. Der erste Teil erzwingt eine Wetterfolge und prüft jedes Glied gegen
// einen Vergleichshof mit abgeschalteter Regel. Der zweite Teil lässt Höfe über mehrere Spieljahre
// mit dem echten Wetter laufen und prüft täglich Grenzen, Kasse, Zählung und Speicherstand.
public static class ChainTests
{
    static void Check(bool ok,string detail){if(!ok)throw new InvalidOperationException("Wirkungskette · "+detail);}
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
    static Cell[] Beds(Valley v,int count)
    {
        List<Cell> cells=[];
        for(int z=0;z<=10&&cells.Count<count;z+=2)for(int x=-2;x<=10&&cells.Count<count;x+=2){
            var c=new Cell(x,z);
            var r=v.Order("hoe",c);
            if(!r.Ok)continue;
            Work(v,r);cells.Add(c);
        }
        Check(cells.Count==count,"Beete fehlen");
        return cells.ToArray();
    }
    static Tile Bed(Valley v,Cell c)=>v.F.Find(v.At(c)!.Id)!;
    static int Root(string crop)=>Valley.Atlas.Profiles[crop].Root;
    static int Sensitivity(string good)=>Valley.Atlas.Profiles.TryGetValue(good,out var p)?(p.Root<=1?150:p.Root==2?100:50):
        Valley.Content.Recipe(good)?Sensitivity(Valley.Content.Goods[good].Input)/2:0;

    public static void Run()
    {
        Untouched();
        Links();
        Years(2,[263,9331],false);
    }

    // Lesen, Vorschau und Beschreibung dürfen weder ein Hauptbuch anlegen noch den Spielstand ändern.
    static void Untouched()
    {
        var v=Valley.Create(263);
        var saved=ValleyStore.Encode(v);
        Check(v.S.Dry==null&&v.DryRule==1&&v.DryStage==0&&v.WellAtDawn==72&&v.RegionalShortage==0,"Ausgangslage");
        var chain=v.DroughtChain();
        Check(v.Chains().Count==2&&v.Chains()[0].Key=="drought"&&chain.Links.Count==12&&chain.Stage==0&&chain.Links.All(l=>l.Level==0&&l.Title!=""&&l.Value!=""&&l.Figure!=""&&l.Cause!=""&&l.Advice!=""&&l.Action!=""),"Ruhige Kette");
        Check(string.Join(",",chain.Links.Select(l=>l.Key))=="weather,store,evaporation,cost,stress,grade,yield,supply,price,mood,profit,relations","Reihenfolge der Glieder");
        Check(!v.WaterOffer(5).Ok&&!v.OrderWater(5).Ok&&v.DryHeadline()==""&&v.Scarcity("lettuce")==0&&v.Trust(2)==0&&v.Mood(3)=="ausgeglichen","Vorschau ohne Trockenheit");
        // Talbote, Möglichkeiten und Wasserbilanz lesen dieselbe Kette und legen ebenfalls nichts an.
        var entry=v.Possibilities().Single(o=>o.Key=="chain");
        Check(entry is {Ready:true,Go:Destination.Chain}&&entry.Detail.Contains("Zurzeit wirkt keine Trockenheit",StringComparison.Ordinal)&&
            Explanation.All.ContainsKey("chain")&&Glossary.Terms.Count(t=>t.Topic=="chain")==4&&v.Edition().Count()==2&&v.WaterBalance==(0,v.S.Water.Well+v.S.Water.Can),"Einstieg ohne Trockenheit");
        Check(v.S.Dry==null&&saved.SequenceEqual(ValleyStore.Encode(v)),"Nur lesen verändert den Hof");
        Check(v.SetDryRule(1).Ok&&v.S.Dry==null&&!v.SetDryRule(4).Ok&&!v.SetDryRule(-1).Ok,"Regelgrenzen");
        Check(v.SetDryRule(3).Ok&&v.DryRule==3&&Reload(v).DryRule==3&&v.SetDryRule(0).Ok&&Reload(v).DryRule==0,"Regel bleibt gespeichert");
        void Broken(Action<DryLedger> edit,string what){
            var copy=ValleyStore.Decode(ValleyStore.Encode(v));
            edit(copy.S.Dry!);
            try{ValleyStore.Encode(copy);Check(false,"Beschädigtes Hauptbuch gespeichert · "+what);}
            catch(InvalidDataException){}
        }
        Broken(d=>d.Table=19,"Grundwasser");Broken(d=>d.Shortage=46,"Angebot");Broken(d=>d.Trust[1]=11,"Vertrauen");
        Broken(d=>d.Rule=4,"Regel");Broken(d=>d.Days=2,"Tage");Broken(d=>d.Bought=1,"Lieferung");
        Broken(d=>d.Graded[0]=1,"Güte");Broken(d=>d.Past.Add(new(1,3,2,80,0,0,0,0,0)),"Verlauf");
        Broken(d=>d.Paid=.001m,"Kosten");Broken(d=>d.Trust=[0,0,0],"Haushalte");
    }

    // Erzwungene Wetterfolge: zwölf trockene Tage, danach Regen bis zur vollständigen Erholung.
    static void Links()
    {
        const int rule=2;
        var a=Valley.Create(263);var b=Valley.Create(263);
        a.F.Money=b.F.Money=400;
        // Die Regel Dauerregen ist auf beiden Höfen aus: Der Regen am Ende soll hier nur die Trockenheit beenden.
        Check(a.SetDryRule(rule).Ok&&b.SetDryRule(0).Ok&&a.SetWetRule(0).Ok&&b.SetWetRule(0).Ok,"Regel");
        var cells=Beds(a,5);
        Check(Beds(b,5).SequenceEqual(cells),"Vergleichshof");
        Cell watered=cells[0],thirsty=cells[1],deep=cells[2],quick=cells[3],spare=cells[4];
        void Both(Func<Valley,Result> action){Work(a,action(a));Work(b,action(b));}
        void Sow(Cell c,string crop){Both(v=>v.Buy(crop));Both(v=>v.Order("sow",c,crop));}
        Sow(watered,"lettuce");Sow(thirsty,"tomato");Sow(deep,"carrot");
        Both(v=>v.Order("water",watered));Both(v=>v.Order("water",thirsty));Both(v=>v.Order("water",deep));
        Check(Root("lettuce")==1&&Root("carrot")==3&&Root("tomato")==3&&Planting.For(Bed(a,thirsty)).Yield==2,"Wurzeltiefe und Ertrag laut Katalog");

        int table=100,gap=0,dry=0,thirst=0,served=-1,nights=0,notes=0;
        a.BeginObserving();b.BeginObserving();
        decimal paid=0;
        int[] trust=[0,0,0,0];
        bool delivered=false,sold=false,bid=false,demand=false;
        int[] evaporated=[0,0];
        // Tag 1 bis 13 ohne Niederschlag, ab Tag 14 Regen.
        for(int day=1;day<=24;day++){
            bool wet=day>=13;   // Vorhersage für den Folgetag
            Check(a.F.Day==day&&b.F.Day==day,"Kalender");
            int stage=DryLedger.StageOf(dry);
            // Morgenarbeit auf beiden Höfen gleich. Das zweite Salatbeet bleibt ab Tag 2 trocken.
            foreach(var c in new[]{watered,deep,quick,spare}){
                if(Bed(a,c).Ready){
                    string crop=Bed(a,c).Crop;
                    Check(Bed(b,c).Ready&&a.Game.HarvestUnits(Bed(a,c))==b.Game.HarvestUnits(Bed(b,c))&&
                        a.Game.Grade(Bed(a,c))==b.Game.Grade(Bed(b,c)),$"Tag {day} · versorgtes Beet ohne Einbuße");
                    Both(v=>v.Order("harvest",c));
                    if(day<12)Sow(c,crop);
                }
                if(Bed(a,c).Crop!=""&&a.S.Water.Need(Bed(a,c))>0)Work(a,a.Order("water",c));
                if(Bed(b,c).Crop!=""&&b.S.Water.Need(Bed(b,c))>0)Work(b,b.Order("water",c));
            }
            if(day==8){Sow(quick,"radish");Sow(spare,"radish");Both(v=>v.Order("water",quick));Both(v=>v.Order("water",spare));}

            // Sichtbarkeit: Hofpost am ersten Morgen jeder Stufe, Schlagzeile im Talboten, Einstieg unter Möglichkeiten.
            a.Observe();b.Observe();
            if(dry is DryLedger.Spell or DryLedger.Drought or DryLedger.Severe){
                notes++;
                Check(a.Notices.First(n=>n.Path=="chain") is {Kind:BulletinKind.Supply} note&&note.Day==day&&
                    note.Text.StartsWith(dry==DryLedger.Spell?"Trockene Tage":dry==DryLedger.Drought?"Trockenperiode":"Dürre",StringComparison.Ordinal),$"Tag {day} · Hofpost zur neuen Stufe");
            }
            Check(a.Notices.Count(n=>n.Path=="chain")==notes&&b.Notices.All(n=>n.Path!="chain"),$"Tag {day} · {a.Notices.Count(n=>n.Path=="chain")} statt {notes} Meldungen");
            string head=a.DryHeadline();
            var paper=a.Edition().ToList();
            Check((stage>0)==head.StartsWith(Valley.DryStageName(stage),StringComparison.Ordinal)&&paper.Count<=4&&(head==""||paper[0]==head)&&
                (day==1||paper[^1].StartsWith("Wetter",StringComparison.Ordinal))&&a.Possibilities().Single(o=>o.Key=="chain") is {Ready:true} way&&
                (head==""||way.Detail.StartsWith(head,StringComparison.Ordinal)),$"Tag {day} · Talbote und Einstieg · {head}");
            Check(b.DryHeadline()==(stage>0?$"{Valley.DryStageName(stage)} · Tag {dry} ohne Niederschlag":"")&&b.Edition().Count()<=4,$"Tag {day} · Talbote ohne Regel");

            // Glied 1 und 2: Zählung, Stufe, Grundwasser und Brunnen.
            Check(a.DryDays==dry&&a.DryStage==stage&&b.DryDays==dry&&a.Groundwater==table&&b.Groundwater==table,$"Tag {day} · Zählung {a.DryDays}/{dry} Grundwasser {a.Groundwater}/{table}");
            int yield=Math.Max(30,100-(100-table)*3/4);
            Check(a.WellYield==yield&&a.WellAtDawn==72*yield/100&&b.WellYield==100&&b.WellAtDawn==72,$"Tag {day} · Ergiebigkeit");
            Check(a.S.Water.Well+a.S.Water.Daily<=a.WellAtDawn+a.S.Water.LitresPerCan&&b.RegionalShortage==0,$"Tag {day} · Brunnenmenge");

            // Glied 4: Wasserlieferung, Vorschau gleich Buchung, höchstens die heutige Fehlmenge.
            if(stage==2&&!delivered){
                int room=72-a.WellAtDawn,part=room/2;
                var offer=a.WaterOffer(part);
                decimal price=Euro.Round(part*.45m);
                Check(room>=4&&offer is {Ok:true,Rate:.45m}&&offer.Cost==price&&offer.Room==room&&!b.WaterOffer(part).Ok&&!b.OrderWater(part).Ok,$"Tag {day} · Lieferangebot {offer}");
                decimal money=a.F.Money,well=a.S.Water.Well;
                Check(!a.OrderWater(room+1).Ok&&!a.OrderWater(0).Ok&&a.F.Money==money&&a.S.Water.Well==well,"Übergroße Lieferung");
                Check(a.OrderWater(part).Ok&&a.F.Money==money-price&&a.S.Water.Well==well+part&&a.F.Log.Expense["Wasserlieferung"]==price&&a.WaterPaid==price,"Lieferung gebucht");
                Check(!a.OrderWater(room-part+1).Ok&&a.OrderWater(room-part).Ok&&!a.WaterOffer(1).Ok&&a.S.Water.Well==well+room,"Restmenge und Tagesgrenze");
                paid=price+Euro.Round((room-part)*.45m);
                Check(a.WaterPaid==paid&&a.F.Money==money-paid&&Reload(a).WaterOffer(1).Reason==a.WaterOffer(1).Reason&&a.WaterOffer(1).Room==0,"Lieferstand gespeichert");
                delivered=true;
            }
            // Glied 8 und 9: Angebot, Bedarf und Preise gegen den Vergleichshof.
            Check(a.RegionalShortage==gap,$"Tag {day} · Angebot {a.RegionalShortage}/{gap}");
            foreach(var k in Valley.Content.Goods.Keys){
                int extra=gap*Sensitivity(k)/100;
                Check(a.Scarcity(k)==extra&&b.Scarcity(k)==0,$"Tag {day} · Aufschlag {k}");
                decimal low=b.Game.Price(k),high=a.Game.Price(k);
                Check(Math.Abs(high-low*(100+extra)/100)<=.011m&&(extra>0?high>low:high==low),$"Tag {day} · Preis {k} {low} → {high} bei +{extra} %");
            }
            if(gap>=DryLedger.Scarce&&!sold){
                Check(Enumerable.Range(2,4).All(id=>a.Demand(id)==b.Demand(id)+1),$"Tag {day} · Mehrbedarf");
                demand=true;
            }
            // Glied 10 und 12: Belieferung in der Knappheit, Güte, Vertrauen und Zahlungsbereitschaft.
            Check(Enumerable.Range(2,4).All(id=>a.Trust(id)==trust[id-2]&&b.Trust(id)==0&&b.TrustBonus(id)==0),$"Tag {day} · Vertrauen {string.Join(",",Enumerable.Range(2,4).Select(a.Trust))} statt {string.Join(",",trust)}");
            foreach(int id in Enumerable.Range(2,4))foreach(var k in new[]{"radish","carrot","egg"}){
                int usual=a.Favorite(id,k)?18:4;
                Check(b.DoorPremium(id,k)==usual&&a.DoorPremium(id,k)==Math.Max(0,usual+trust[id-2]),$"Tag {day} · Haustür {id} {k}");
            }
            served=-1;
            if(gap>=DryLedger.Tight&&!sold&&a.S.Lots.FirstOrDefault(l=>l.K=="radish") is {} lot){
                if(!bid&&a.Build("stand",new(-4,4)).Ok&&b.Build("stand",new(-4,4)).Ok){
                    var stand=a.S.Sites.Single(s=>s.Kind=="stand");
                    var bids=a.Bids(stand.Id,lot.K,lot.Q,1,0);
                    var usual=b.Bids(stand.Id,lot.K,lot.Q,1,0);
                    Check(bids.Count==4&&bids.All(x=>x.Trust==trust[x.Person-2])&&usual.All(x=>x.Trust==0)&&trust.Any(t=>t<0),$"Tag {day} · Gebot am Hofstand");
                    bid=true;
                }
                var offer=a.Offer(a.Market.Id,lot.K,lot.Q,lot.N);
                Check(offer!=null&&b.Offer(b.Market.Id,lot.K,lot.Q,lot.N) is {} other&&offer!.Price>other.Price,$"Tag {day} · Markterlös in der Knappheit");
                served=offer!.Buyer;
                Check(!a.Mood(served).Contains("deine",StringComparison.Ordinal)||a.Mood(served).Contains("wartet",StringComparison.Ordinal),"Stimmung vor der Lieferung");
                Work(a,a.Ship(offer));
                Work(b,b.Ship(b.Offer(b.Market.Id,lot.K,lot.Q,lot.N)!));
                Check(a.Mood(served).StartsWith(lot.Q==0?"versorgt":lot.Q==2?"begeistert":"dankbar",StringComparison.Ordinal)&&b.Mood(served)=="ausgeglichen",$"Tag {day} · Stimmung {a.Mood(served)}");
                trust[served-2]+=1+Math.Sign(lot.Q-1);
                sold=true;
            }
            // Glied 3: Verdunstung nach Wurzeltiefe.
            var lettuce=Bed(a,watered);var carrot=Bed(a,deep);
            int e1=a.DryEvaporation(lettuce),e3=a.DryEvaporation(carrot);
            if(lettuce.Crop=="lettuce"&&!lettuce.Ready)Check(e1==stage*3&&b.DryEvaporation(Bed(b,watered))==0,$"Tag {day} · Verdunstung Salat {e1}");
            if(carrot.Crop=="carrot"&&!carrot.Ready)Check(e3==(stage*3+1)/2,$"Tag {day} · Verdunstung Karotte {e3}");
            Check(a.DryEvaporation(Bed(a,thirsty))==(stage*3+1)/2,"Verdunstung am trockenen Beet");
            int m1=a.Game.Moisture(lettuce),m3=a.Game.Moisture(carrot),n1=b.Game.Moisture(Bed(b,watered)),n3=b.Game.Moisture(Bed(b,deep));
            int age1=lettuce.Age,age3=carrot.Age;bool grow1=lettuce.Crop!=""&&!lettuce.Ready,grow3=carrot.Crop!=""&&!carrot.Ready;
            // Glied 5: Das trockene Beet zählt nur in einer trockenen Phase Stresstage.
            var victim=Bed(a,thirsty);
            bool short1=!a.Game.Wet(victim);
            if(short1&&stage>0){thirst++;nights++;}
            if(a.History(victim)!.Thirst>=1)Check(a.DroughtChain().Links.Single(l=>l.Key=="stress").Level>0,"Stress in der Kette sichtbar");

            if(day==13){
                // Regelwechsel am selben Tag: Aus nimmt die Folgen zurück, Ein stellt sie wieder her, Leicht begrenzt sofort.
                var c=Reload(a);
                int well=c.WellYield;
                Check(gap>18&&c.SetDryRule(0).Ok&&c.RegionalShortage==0&&c.WellYield==100&&c.Scarcity("lettuce")==0&&!c.WaterOffer(1).Ok&&
                    c.DroughtChain() is {Stage:0} quiet&&quiet.Links.All(l=>l.Level==0||l.Key is "weather" or "profit"),"Regel Aus nimmt alle Folgen zurück");
                Check(c.SetDryRule(rule).Ok&&c.RegionalShortage==gap&&c.WellYield==well&&c.Scarcity("lettuce")==a.Scarcity("lettuce"),"Regel wieder Ein ohne Verlust");
                Check(c.SetDryRule(1).Ok&&c.RegionalShortage==18&&Reload(c).RegionalShortage==18,"Leicht begrenzt die Lücke sofort");
            }
            if(day is 5 or 9 or 13 or 16){a=Reload(a);b=Reload(b);a.BeginObserving();b.BeginObserving();}
            a.F.Forecast=b.F.Forecast=wet?"rain":"sun";
            Check(a.Finish().Ok&&b.Finish().Ok,"Tagesabschluss");

            // Erwartung für den neuen Morgen nach derselben Regel wie im Spiel, hier unabhängig nachgerechnet.
            bool rain=a.F.Weather=="rain";
            Check(rain==wet&&b.F.Weather==a.F.Weather,"Wetterfolge");
            if(rain){dry=0;table=Math.Min(100,table+12);}
            else{
                dry++;
                int s=DryLedger.StageOf(dry);
                if(s>0)table=Math.Max(20,table-2*s-(a.F.Season==1?1:a.F.Season==3?-1:0));
            }
            int now=DryLedger.StageOf(dry);
            gap=now>=2?Math.Min(30,gap+rule*now):Math.Max(0,gap-3);
            for(int i=0;i<4;i++){
                if(gap>=DryLedger.Tight){
                    if(i+2!=served&&a.Pantry(i+2)==0&&trust[i]>-5)trust[i]--;
                }else if(trust[i]!=0&&a.F.Day%5==0)trust[i]-=Math.Sign(trust[i]);
                trust[i]=Math.Clamp(trust[i],-10,10);
            }
            // Verdunstung der Nacht: Verbrauch der Kultur plus Zuschlag, auf dem Vergleichshof ohne Zuschlag.
            lettuce=Bed(a,watered);carrot=Bed(a,deep);
            if(grow1&&!rain&&lettuce.Age==age1+1){
                Check(m1-a.Game.Moisture(lettuce)==Planting.For(lettuce).Water+e1&&n1-b.Game.Moisture(Bed(b,watered))==Planting.For(lettuce).Water,$"Tag {day} · Wasserverbrauch Salat");
                evaporated[0]+=e1;
            }
            if(grow3&&!rain&&carrot.Age==age3+1){
                Check(m3-a.Game.Moisture(carrot)==Planting.For(carrot).Water+e3&&n3-b.Game.Moisture(Bed(b,deep))==Planting.For(carrot).Water,$"Tag {day} · Wasserverbrauch Karotte");
                evaporated[1]+=e3;
            }
            // Glied 5 bis 7: Stresstage, Güte und Menge am trockenen Beet gegen denselben Bestand ohne Regel.
            victim=Bed(a,thirsty);var control=Bed(b,thirsty);
            Check(a.History(victim)!.Thirst==thirst&&(b.History(control)?.Thirst??0)==0&&victim.Age==control.Age,$"Tag {day} · Stresstage {a.History(victim)!.Thirst}/{thirst}");
            var toll=(Missing:thirst>=6?2:thirst>=3?1:0,Grade:thirst>=2?-1:0);
            Check(a.DryToll(victim)==toll&&a.DryLoss(victim)==Math.Min(1,toll.Missing)&&b.DryToll(control)==(0,0)&&b.DryLoss(control)==0,$"Tag {day} · Folge am Beet");
            Check(a.Game.Grade(victim)==Math.Max(0,b.Game.Grade(control)+toll.Grade)&&
                a.Game.HarvestUnits(victim)==Math.Max(1,b.Game.HarvestUnits(control)-toll.Missing),$"Tag {day} · Güte und Menge");
            if(rain&&dry==0&&day==13){
                var past=a.DryHistory.Single();
                Check(past is {Start:2,Days:12,Peak:3}&&past.Low==a.Groundwater-12&&past.Shortage==26&&past.Water==paid&&past.Thirst==nights&&b.DryHistory.Count==1&&b.DryHistory[0].Water==0,$"Verlauf {past}");
                Check(a.DryAftermath&&a.DryHeadline().StartsWith("Nach der Trockenheit",StringComparison.Ordinal)&&b.DryHeadline()=="","Erholung beginnt");
            }
        }
        Check(delivered&&sold&&bid&&demand&&evaporated[0]>evaporated[1]&&evaporated[1]>0&&thirst>=7,$"Alle Glieder berührt · {delivered} {sold} {bid} {demand} {evaporated[0]} {evaporated[1]} {thirst}");
        Check(a.Groundwater==100&&a.RegionalShortage==0&&a.WellAtDawn==72&&!a.DryAftermath&&a.DryHeadline()==""&&
            Valley.Content.Goods.Keys.All(k=>a.Scarcity(k)==0),"Vollständige Erholung");
        var end=a.DroughtChain();
        Check(end.Stage==0&&end.Links.Single(l=>l.Key=="profit").Value.StartsWith("Letzte Trockenzeit",StringComparison.Ordinal)&&
            end.Links.Where(l=>l.Key is "weather" or "store" or "evaporation" or "supply" or "price").All(l=>l.Level==0),"Kette nach der Erholung");
        // Ernte des gestressten Beets nach dem Regen: geringere Güte und Menge werden wirklich gebucht.
        for(int i=0;i<12&&!Bed(a,thirsty).Ready;i++){
            if(a.S.Water.Need(Bed(a,thirsty))>0)Both(v=>v.Order("water",thirsty));
            a.F.Forecast=b.F.Forecast="cloud";
            Check(a.Finish().Ok&&b.Finish().Ok,"Nachreife");
        }
        Check(Bed(a,thirsty).Ready&&Bed(b,thirsty).Ready,"Nachreife");
        int lost=a.S.Dry!.Lost;
        Both(v=>v.Order("harvest",thirsty));
        var weak=a.S.Lots.Last();var full=b.S.Lots.Last();
        Check(weak.K=="tomato"&&full.K=="tomato"&&full.N==2&&weak.N==1&&weak.Q==Math.Max(0,full.Q-1)&&
            a.S.Dry.Lost==lost+1&&a.History(Bed(a,thirsty))?.Thirst is null or 0,$"Ernte nach Trockenstress {weak.N}/{full.N} Stück, Güte {weak.Q}/{full.Q}");
        Reload(a);
        // Das letzte Glied nennt neben dem Vertrauen die Stufe aus dem Kundenbuch der Hofchronik.
        string ties=a.DroughtChain().Links[^1].Value,loose=b.DroughtChain().Links[^1].Value;
        foreach(int id in new[]{2,3,4,5}){
            int tier=a.PatronOf(id)?.Tier(a.F.Day)??0,other=b.PatronOf(id)?.Tier(b.F.Day)??0;
            string name=a.Buyers.First(x=>x.Id==id).Name;
            Check(ties.Contains(name+" "+Valley.TrustName(a.Trust(id)),StringComparison.Ordinal)&&
                (tier==0||ties.Contains($"{Patron.Names[tier]} +{a.Loyalty(id)} %",StringComparison.Ordinal))&&
                (other==0||loose.Contains($"{name} {Patron.Names[other]} +{b.Loyalty(id)} %",StringComparison.Ordinal)),$"Beziehung {name} · {ties} · {loose}");
        }
        Check(loose.StartsWith("Vertrauen ohne Wirkung",StringComparison.Ordinal),"Vergleichshof ohne Vertrauen");
        Console.WriteLine($"OK WIRKUNGSKETTE · 12 Glieder in Reihenfolge · 12 trockene Tage, Dürre und Erholung · Brunnen bis {72*Math.Max(30,100-(100-a.DryHistory[0].Low)*3/4)/100} l · "+
            $"{paid.ToString("0.00",System.Globalization.CultureInfo.InvariantCulture)} € Wasserlieferung · Angebot bis −{a.DryHistory[0].Shortage} % · Tomate {weak.N} statt {full.N} Stück, Güte {Valley.Content.Quality[weak.Q]} statt {Valley.Content.Quality[full.Q]} · Vertrauen {string.Join("/",trust)} · Vergleichshof ohne Regel unverändert");
    }

    sealed record YearStats(int Rule,uint Seed,int Days,int Spells,int Droughts,int Severe,int LowWell,int MaxGap,int Thirst,int Lost,
        int Units,decimal Revenue,decimal Water,decimal Money,int Loads,int Recovery,int Trusted,int Upset);

    // Echte Wetterfolge über mehrere Spieljahre, je Startwert mit allen vier Regelstufen.
    public static void Years(int years,uint[] seeds,bool detail)
    {
        if(years is <1 or >200||seeds.Length==0)throw new ArgumentOutOfRangeException(nameof(years));
        List<YearStats> all=[];
        foreach(uint seed in seeds)for(int rule=0;rule<=3;rule++)all.Add(Season(seed,rule,years,detail));
        var on=all.Where(s=>s.Rule>0).ToList();
        Check(all.Where(s=>s.Rule==0).All(s=>s.LowWell==72&&s.MaxGap==0&&s.Thirst==0&&s.Lost==0&&s.Water==0&&s.Trusted==0&&s.Upset==0),"Regel aus verändert den Hof");
        Check(all.Where(s=>s.Rule==1).All(s=>s.Upset==0)&&all.Where(s=>s.Rule==2).All(s=>s.Upset<=5),"Verstimmung außerhalb der Regelstufe");
        Check(all.Sum(s=>s.Droughts)>0&&on.Any(s=>s.LowWell<72)&&on.Any(s=>s.MaxGap>0),"Keine Trockenperiode im Prüfzeitraum");
        Check(all.All(s=>s.Droughts*5<=s.Days&&s.Units>0&&s.Money>=0),"Häufigkeit oder Ertrag unplausibel");
        string Line(int rule){
            var rows=all.Where(s=>s.Rule==rule).ToList();
            return $"{Valley.DryRuleNames[rule]} {rows.Sum(s=>s.Droughts)} Trockenperioden, {rows.Sum(s=>s.Severe)} Dürren, Brunnen ab {rows.Min(s=>s.LowWell)} l, Angebot bis −{rows.Max(s=>s.MaxGap)} %, "+
                $"{rows.Sum(s=>s.Thirst)} Stressnächte, {rows.Sum(s=>s.Lost)} Stück Einbuße, {rows.Sum(s=>s.Units)} Stück verkauft, {rows.Sum(s=>s.Revenue).ToString("0.00",System.Globalization.CultureInfo.InvariantCulture)} € Erlös, "+
                $"{rows.Sum(s=>s.Water).ToString("0.00",System.Globalization.CultureInfo.InvariantCulture)} € Wasserlieferung, Vertrauen {-rows.Max(s=>s.Upset)} bis +{rows.Max(s=>s.Trusted)}";
        }
        Console.WriteLine($"OK WIRKUNGSKETTE JAHRE · {seeds.Length} Startwerte × 4 Regelstufen × {years} Spieljahre · {all.Sum(s=>s.Days)} Tage · {all.Sum(s=>s.Loads)} Speicherproben · "+
            $"Erholung nach höchstens {all.Max(s=>s.Recovery)} Tagen · "+string.Join(" · ",Enumerable.Range(0,4).Select(Line)));
    }

    static YearStats Season(uint seed,int rule,int years,bool detail)
    {
        var v=Valley.Create(seed);
        Check(v.SetDryRule(rule).Ok&&v.SetWetRule(0).Ok,"Regel");
        var cells=Beds(v,14);
        string[] plan=["radish","lettuce","carrot","tomato","berry","lettuce","radish","carrot"];
        int[] cap=[0,18,30,45];
        decimal spent=0;
        int days=56*years,thirst=0,dry=0,spells=0,droughts=0,severe=0,lowWell=72,maxGap=0,loads=0,sown=0,recovery=0,open=0,trusted=0,upset=0,closed=0;
        void Assert(bool ok,string what){Check(ok,$"Seed {seed} · Regel {rule} · Tag {v.F.Day} · {what}");}
        List<(int Start,int Days)> record=[];
        while(v.F.Day<=days){
            int day=v.F.Day;
            foreach(var c in cells){
                var bed=Bed(v,c);
                if(bed.Ready&&v.Capacity-v.Stock>=12)Work(v,v.Order("harvest",c));
                if(bed.Crop==""){
                    string key=plan[sown%plan.Length];
                    if(v.F.Money>=v.Game.Cost(key)){spent+=v.Game.Cost(key);Work(v,v.Buy(key));Work(v,v.Order("sow",c,key));sown++;}
                }
            }
            // Gießen nach Erlös: Was der Brunnen heute nicht hergibt, wird geliefert, solange die Tagesgrenze reicht.
            foreach(var c in cells.OrderByDescending(c=>Bed(v,c).Crop==""?0:v.Game.Price(Bed(v,c).Crop))){
                var bed=Bed(v,c);
                if(bed.Crop==""||bed.Ready||v.S.Water.Need(bed)==0)continue;
                if(v.S.Water.Can+v.S.Water.Well<v.S.Water.Need(bed)&&v.WaterOffer(1).Room>0){
                    int litres=Math.Min(v.WaterOffer(1).Room,12);
                    var offer=v.WaterOffer(litres);
                    if(offer.Ok){Assert(v.OrderWater(litres).Ok,"Wasserlieferung");spent+=offer.Cost;}
                }
                if(v.S.Water.Can+v.S.Water.Well>0)Work(v,v.Order("water",c));
            }
            int trips=0;
            // Gleiche Ware gemeinsam zum Markt: älteste Charge zuerst, höchstens drei Wege am Tag.
            foreach(var group in v.S.Lots.GroupBy(l=>(l.K,l.Q)).OrderBy(g=>g.Min(l=>l.Until)).ThenBy(g=>g.Min(l=>l.Id)).ToArray()){
                if(trips==3||v.F.Minutes>1000)break;
                if(v.Offer(v.Market.Id,group.Key.K,group.Key.Q,group.Sum(l=>l.N)) is not {} trade)continue;
                Work(v,v.Ship(trade));trips++;
            }
            Assert(v.F.Day==day,"Mitternacht während der Arbeit");
            int stage=v.DryStage;
            var before=v.F.Tiles.ToDictionary(t=>t.Id,t=>v.History(t)?.Thirst??0);
            Assert(v.Finish().Ok&&v.F.Day==day+1,"Tagesabschluss");
            int stressed=v.F.Tiles.Count(t=>(v.History(t)?.Thirst??0)>before[t.Id]);
            Assert(stressed==0||stage>0&&rule>0,"Stresstag außerhalb einer trockenen Phase");
            thirst+=stressed;
            // Zählung gegen das tatsächliche Wetter.
            bool wet=v.F.Weather is "rain" or "snow";
            if(wet){
                if(dry>=DryLedger.Drought){record.Insert(0,(v.F.Day-dry,dry));closed++;}
                dry=0;
            }else dry++;
            int now=DryLedger.StageOf(dry);
            if(now>stage){if(now==1)spells++;else if(now==2)droughts++;else severe++;}
            var d=v.S.Dry!;
            Assert(v.DryDays==dry&&v.DryStage==now&&d.Valid(v.F.Day),"Zählung oder Hauptbuch");
            Assert(v.Groundwater is >=20 and <=100&&v.RegionalShortage>=0&&v.RegionalShortage<=cap[rule]&&v.WellAtDawn is >=21 and <=72&&
                v.S.Water.Well==v.WellAtDawn&&(rule>0||v.WellAtDawn==72&&v.RegionalShortage==0),"Grenzen von Grundwasser, Brunnen und Angebot");
            Assert(Enumerable.Range(2,4).All(id=>Math.Abs(v.Trust(id))<=10&&(rule>0||v.Trust(id)==0)),"Vertrauen");
            Assert(Valley.Content.Goods.Keys.All(k=>v.Scarcity(k)<=67&&v.Game.Price(k) is >0 and <=500&&(rule>0||v.Scarcity(k)==0)),"Preisgrenzen");
            Assert(v.F.Tiles.All(t=>(v.History(t)?.Thirst??0)<=99&&(rule>0||(v.History(t)?.Thirst??0)==0)),"Stresstage");
            Assert(v.F.Money>=0&&v.F.Money==32+v.F.Stats["revenue"]-spent,$"Kasse {v.F.Money} statt {32+v.F.Stats["revenue"]-spent}");
            Assert(v.DryHistory.Select(e=>(e.Start,e.Days)).SequenceEqual(record.Take(DryLedger.Records)),"Aufgezeichnete Trockenperioden");
            lowWell=Math.Min(lowWell,v.WellAtDawn);maxGap=Math.Max(maxGap,v.RegionalShortage);
            trusted=Math.Max(trusted,Enumerable.Range(2,4).Max(v.Trust));upset=Math.Max(upset,-Enumerable.Range(2,4).Min(v.Trust));
            // Nach dem Regen muss die Kette von selbst vollständig zurückgehen.
            if(now==0&&v.DryAftermath){open++;recovery=Math.Max(recovery,open);}else if(now==0)open=0;else open=0;
            Assert(open<=40,"Erholung bleibt aus");
            if(day%28==0||now>stage){v=Reload(v);loads++;}
        }
        var s=v.S.Dry!;
        Assert(v.F.Year==years+1&&closed>=v.DryHistory.Count,"Fortschritt");
        var stats=new YearStats(rule,seed,days,spells,droughts,severe,lowWell,maxGap,thirst,s.Lost,(int)v.F.Stats["sold"],v.F.Stats["revenue"],
            v.F.Reports.Count>=0?spent-SeedCost(v,sown,plan):0,v.F.Money,loads,recovery,trusted,upset);
        if(detail)Console.WriteLine(System.Text.Json.JsonSerializer.Serialize(stats));
        return stats;
    }
    // Die Saat hat feste Preise. Der Rest der Ausgaben sind Wasserlieferungen.
    static decimal SeedCost(Valley v,int sown,string[] plan)=>Enumerable.Range(0,sown).Sum(i=>v.Game.Cost(plan[i%plan.Length]));
}
