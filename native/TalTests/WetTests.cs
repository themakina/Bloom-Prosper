using Bloom;
namespace Tal;

// Wirkungskette Dauerregen. Eine erzwungene Regenfolge prüft jedes Glied gegen einen Vergleichshof
// mit abgeschalteter Regel. Die Mehrjahresprüfung beider Wetterketten steht in ChainTests.
public static class WetTests
{
    static void Check(bool ok,string detail){if(!ok)throw new InvalidOperationException("Dauerregen · "+detail);}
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
    static Tile Bed(Valley v,Cell c)=>v.F.Find(v.At(c)!.Id)!;
    static bool Perishable(string crop)=>Valley.ShelfLife(crop)<=5;
    static int Sensitivity(string good)=>Valley.Atlas.Profiles.ContainsKey(good)?(Valley.ShelfLife(good)<=5?150:Valley.ShelfLife(good)<=9?100:50):
        Valley.Content.Recipe(good)?Sensitivity(Valley.Content.Goods[good].Input)/2:0;
    // Unabhängig nachgerechnet: Stufen, die ein Beet verträgt.
    static int Stages(SoilKind kind,bool compact,bool perishable,bool drained)=>
        Math.Min(3,Math.Max(0,(kind==SoilKind.Sand?2:kind==SoilKind.Ton?0:1)-(compact?1:0)-(perishable?1:0))+(drained?2:0));
    static (int Missing,int Grade) Toll(int rule,int rot)=>rule switch{
        1=>(rot>=4?1:0,rot>=2?-1:0),
        2=>(rot>=5?2:rot>=3?1:0,rot>=2?-1:0),
        3=>(rot>=6?3:rot>=4?2:rot>=2?1:0,rot>=1?-1:0),
        _=>(0,0)};

    public static void Run()
    {
        Untouched();
        Links();
        Binding();
        Combined();
    }

    static int DrySensitivity(string good)=>Valley.Atlas.Profiles.TryGetValue(good,out var p)?(p.Root<=1?150:p.Root==2?100:50):
        Valley.Content.Recipe(good)?DrySensitivity(Valley.Content.Goods[good].Input)/2:0;

    // Fünf Regentage, eine Dürre und wieder fünf Regentage: Beide Lücken stehen nebeneinander und jede wirkt auf
    // die Waren, die ihr zuerst fehlen.
    static void Combined()
    {
        var v=Valley.Create(263);
        Check(v.SetDryRule(3).Ok&&v.SetWetRule(3).Ok,"Regeln");
        int dry=0,wet=0,soak=0,days=0,top=0,both=0,most=0;
        string[] heads=new string[4];
        for(int day=1;day<=28;day++){
            bool wanted=day is <=5 or (>=19 and <=23);
            v.F.Forecast=wanted?"rain":day<19?"sun":"cloud";
            Check(v.Finish().Ok,"Tagesabschluss");
            bool rain=v.F.Weather=="rain";
            Check(rain==wanted,"Wetterfolge");
            days=rain?0:days+1;
            int stage=DryLedger.StageOf(days);
            dry=stage>=2?Math.Min(45,dry+3*stage):Math.Max(0,dry-3);
            soak=Math.Clamp(soak+(rain?3:-2),0,11);
            int level=soak<5?0:soak<8?1:soak<11?2:3;
            wet=level>=2?Math.Min(45,wet+3*level):Math.Max(0,wet-3);
            Check(v.DryStage==stage&&v.WetStage==level&&v.S.Dry!.Gap==dry&&v.S.Wet!.Gap==wet&&v.RegionalShortage==Math.Min(45,dry+wet)&&(stage==0||level==0),
                $"Tag {v.F.Day} · Trockenheit {v.DryStage}/{stage} mit {v.S.Dry!.Gap}/{dry} %, Nässe {v.WetStage}/{level} mit {v.S.Wet!.Gap}/{wet} %");
            foreach(var k in Valley.Content.Goods.Keys){
                int extra=Math.Min(67,dry*DrySensitivity(k)/100+wet*Sensitivity(k)/100);
                Check(v.Scarcity(k)==extra,$"Tag {v.F.Day} · Aufschlag {k} {v.Scarcity(k)}/{extra}");
                top=Math.Max(top,extra);
            }
            if(dry>0&&wet>0){both++;most=Math.Max(most,dry+wet);}
            // Talbote: Eine laufende Trockenperiode oder ein laufender Dauerregen steht vorn, sonst die größere Lücke.
            // Trockene oder nasse Tage wiegen wie eine Lücke von 10 %.
            string head=v.ChainHeadline(),first=v.Edition().First();
            bool dryLine=stage>0||dry>0||v.WellYield<100,wetLine=level>0||wet>0;
            int ds=stage>=2?100+stage:stage==1?Math.Max(dry,10):Math.Max(dry,1),ws=level>=2?100+level:level==1?Math.Max(wet,10):Math.Max(wet,1);
            string dryHead=stage>0?Valley.DryStageName(stage):"Nach der Trockenheit",wetHead=level>0?Valley.WetStageName(level):"Nach dem Dauerregen";
            string expected=!dryLine&&!wetLine?"":!wetLine?dryHead:!dryLine?wetHead:ws>ds||ws==ds&&level>0?wetHead:dryHead;
            Check((expected==""?head=="":head.StartsWith(expected,StringComparison.Ordinal))&&(head==""||first==head),$"Tag {v.F.Day} · Talbote {head} · erwartet {expected}");
            int kind=head==""?-1:head.StartsWith("Nach dem Dauerregen",StringComparison.Ordinal)?2:head.StartsWith("Nach der Trockenheit",StringComparison.Ordinal)?3:level>0?0:1;
            if(kind>=0)heads[kind]??=head;
            if(day%9==0)v=Reload(v);
        }
        Check(both>=8&&most>45&&top==67&&heads.All(h=>h!=null),$"Beide Lücken zugleich an {both} Tagen, zusammen bis {most} %, Aufschlag bis {top} % · {string.Join(" / ",heads)}");
        Console.WriteLine($"OK WETTERKETTEN ZUSAMMEN · 5 Regentage, Dürre und wieder 5 Regentage auf Stufe Stark · beide Lücken an {both} Tagen zugleich, im Tal zusammen höchstens −45 %, Aufschlag je Ware höchstens +{top} % · "+
            $"Talbote nennt je Tag die gewichtigere Lage: {string.Join(" / ",heads.Select(h=>h.Split(" · ")[0]))}");
    }

    // Eine zugesagte Übergabe behält ihren Preis: Während des Verkaufs lässt sich die Regel nicht umstellen.
    static void Binding()
    {
        var v=Valley.Create(263);
        v.F.Money=350;
        Check(v.Build("stand",new(0,5)).Ok&&v.SetDryRule(0).Ok&&v.SetWetRule(2).Ok,"Hofstand");
        int stand=v.S.Sites.Single(x=>x.Kind=="stand").Id;
        for(int i=0;i<4;i++){v.F.Forecast="rain";Check(v.Finish().Ok,"Regentag");}
        Check(v.WetStage==3&&v.RegionalShortage==10&&v.Scarcity("lettuce")==15,$"Lücke {v.RegionalShortage} bei Stufe {v.WetStage}");
        WorldDecisionTests.Stock(v,"lettuce",1);
        const int person=2;
        var bid=v.Bids(stand,"lettuce",1,1,0).Single(x=>x.Person==person);
        var deal=v.PersonalOffer(stand,"lettuce",1,1,false,bid.Limit,person);
        Check(deal!=null&&v.Ship(deal).Ok&&v.Selling,"Zusage am Hofstand");
        var held=ValleyStore.Encode(v);
        Check(!v.SetWetRule(0).Ok&&!v.SetWetRule(3).Ok&&held.SequenceEqual(ValleyStore.Encode(v))&&Reload(v).WetRule==2,"Preisbindung während der Zusage");
        // Eine Vorgabe für beide Wetterregeln gilt ganz oder gar nicht: Die freie Trockenregel bleibt stehen, solange der Dauerregen gebunden ist.
        Check(v.LeadingChain=="wet"&&v.SetDryRule(0).Ok&&!v.SetChainRules(2,0,1).Ok&&!v.SetChainRules(0,3,1).Ok&&!v.SetChainRules(2,4,1).Ok&&
            v.DryRule==0&&v.WetRule==2&&held.SequenceEqual(ValleyStore.Encode(v)),"Vorgabe während der Zusage");
        WorldDecisionTests.Drain(v);
        Check(!v.Selling&&v.SetWetRule(0).Ok&&v.RegionalShortage==0&&v.SetWetRule(2).Ok&&v.RegionalShortage==10,"Regelwechsel nach der Übergabe");
        var later=Reload(v);
        Check(later.SetChainRules(2,3,1).Ok&&later.DryRule==2&&later.WetRule==3&&Reload(later).WetRule==3&&later.SetChainRules(0,0,0).Ok&&later.RegionalShortage==0,"Vorgabe nach der Übergabe");
        Console.WriteLine($"OK DAUERREGEN ZUSAGE · Salat +{v.Scarcity("lettuce")} % am Hofstand zugesagt, Regel bis zur Übergabe gesperrt, danach frei");
    }

    // Lesen, Vorschau und Beschreibung dürfen weder ein Hauptbuch anlegen noch den Spielstand ändern.
    static void Untouched()
    {
        var v=Valley.Create(263);
        var saved=ValleyStore.Encode(v);
        Check(v.S.Wet==null&&v.WetRule==1&&v.WetStage==0&&v.Soak==0&&v.WetDays==0&&v.WetHistory.Count==0&&v.DrainagePaid==0&&!v.WetAftermath,"Ausgangslage");
        var chain=v.WetChain();
        Check(v.Chains().Count==5&&v.Chains()[0].Key=="drought"&&v.Chains()[1].Key=="wet"&&v.Chains()[2].Key=="frost"&&v.Chains()[3].Key=="heat"&&v.Chains()[4].Key=="downpour"&&chain.Links.Count==12&&chain.Stage==0&&
            chain.Links.All(l=>l.Level==0&&l.Title!=""&&l.Value!=""&&l.Figure!=""&&l.Cause!=""&&l.Advice!=""&&l.Action!=""),"Ruhige Kette");
        Check(string.Join(",",chain.Links.Select(l=>l.Key))=="weather,ground,roots,drain,rot,grade,yield,supply,price,mood,profit,relations","Reihenfolge der Glieder");
        Check(!v.DrainOffer(1).Ok&&!v.LayDrainage(1).Ok&&v.WetHeadline()==""&&v.ChainHeadline()==""&&v.Scarcity("lettuce")==0&&v.WetResult()==(0,0,0),"Vorschau ohne Beet und ohne Regen");
        Check(v.LeadingChain=="drought"&&v.Chain("wet").Key=="wet"&&v.Chain("drought").Key=="drought"&&v.Chain("frost").Key=="frost"&&v.Chain("").Key=="drought"&&
            v.SetChainRules(DryLedger.DefaultRule,WetLedger.DefaultRule,FrostLedger.DefaultRule).Ok&&!v.SetChainRules(4,0,0).Ok&&!v.SetChainRules(0,-1,0).Ok&&!v.SetChainRules(0,0,4).Ok,
            "Ketten nach Namen und Vorgabe ohne Änderung");
        Check(v.S.Wet==null&&v.S.Dry==null&&v.S.Frost==null&&saved.SequenceEqual(ValleyStore.Encode(v)),"Nur lesen verändert den Hof");
        Check(v.SetWetRule(1).Ok&&v.S.Wet==null&&!v.SetWetRule(4).Ok&&!v.SetWetRule(-1).Ok,"Regelgrenzen");
        Check(v.SetWetRule(3).Ok&&v.WetRule==3&&Reload(v).WetRule==3&&v.SetWetRule(0).Ok&&Reload(v).WetRule==0&&v.DryRule==1,"Regel bleibt gespeichert");
        void Broken(Action<WetLedger> edit,string what){
            var copy=ValleyStore.Decode(ValleyStore.Encode(v));
            edit(copy.S.Wet!);
            try{ValleyStore.Encode(copy);Check(false,"Beschädigtes Hauptbuch gespeichert · "+what);}
            catch(InvalidDataException){}
        }
        Broken(w=>w.Soak=12,"Nässe");Broken(w=>w.Days=1,"Tage ohne Stufe");Broken(w=>{w.Soak=5;},"Stufe ohne Tage");
        Broken(w=>w.Shortage=46,"Angebot");Broken(w=>w.Rule=4,"Regel");Broken(w=>w.Peak=4,"Höchststufe");
        Broken(w=>w.Drained.AddRange([1,1]),"doppelte Drainage");Broken(w=>w.Drained.Add(v.F.Next),"fremde Drainage");
        Broken(w=>w.Paid=.001m,"Kosten");Broken(w=>w.Risen=v.F.Day+1,"Stufentag");
        Broken(w=>w.Past.Add(new(1,3,1,0,0,0,0)),"Verlauf");Broken(w=>w.Rot=-1,"Fäulnisnächte");
    }

    // Erzwungene Wetterfolge: fünf Regentage bis „Land unter“, danach Wolken und Sonne bis zur Erholung.
    static void Links()
    {
        const int rule=2;
        Valley a=null!,b=null!;
        Cell clay=default,wall=default,loam=default,sand=default,leaf=default;
        // Der Hof braucht Ton, Lehm oder Humus und Sand auf eigenem Land. Nicht jeder Startwert hat alle drei.
        uint seed=0;
        foreach(uint candidate in new uint[]{263,9331,1,2,3,4,5,6,7,8,9,10,11,12}){
            var probe=Valley.Create(candidate);
            List<(Cell At,SoilKind Kind)> land=[];
            for(int z=-12;z<=12;z+=2)for(int x=-12;x<=12;x+=2){
                var c=new Cell(x,z);
                if(c.Inside&&probe.Order("hoe",c) is {Ok:true} r){Work(probe,r);land.Add((c,ClimateGrid.GroundAt(probe.S.Seed,c)));}
                if(land.Count>=40)break;
            }
            var heavy=land.Where(p=>p.Kind==SoilKind.Ton).Select(p=>p.At).Take(2).ToList();
            var medium=land.Where(p=>p.Kind is SoilKind.Lehm or SoilKind.Humus).Select(p=>p.At).Take(2).ToList();
            var light=land.Where(p=>p.Kind==SoilKind.Sand).Select(p=>p.At).Take(1).ToList();
            if(heavy.Count<2||medium.Count<2||light.Count<1)continue;
            seed=candidate;clay=heavy[0];wall=heavy[1];loam=medium[0];leaf=medium[1];sand=light[0];
            break;
        }
        Check(seed!=0,"Kein Hof mit Ton, Lehm und Sand gefunden");
        a=Valley.Create(seed);b=Valley.Create(seed);
        a.F.Money=b.F.Money=400;
        Check(a.SetDryRule(0).Ok&&b.SetDryRule(0).Ok&&a.SetWetRule(rule).Ok&&b.SetWetRule(0).Ok&&a.SetFrostRule(0).Ok&&b.SetFrostRule(0).Ok,"Regel");
        void Both(Func<Valley,Result> action){Work(a,action(a));Work(b,action(b));}
        var cells=new[]{clay,wall,loam,sand,leaf};
        string[] crops=["carrot","tomato","carrot","carrot","lettuce"];
        foreach(var c in cells)Both(v=>v.Order("hoe",c));
        for(int i=0;i<cells.Length;i++){
            var c=cells[i];string crop=crops[i];
            Both(v=>v.Buy(crop));Both(v=>v.Order("sow",c,crop));Both(v=>v.Order("water",c));
        }
        SoilKind Kind(Cell c)=>ClimateGrid.GroundAt(a.S.Seed,c);
        Check(Kind(clay)==SoilKind.Ton&&Kind(wall)==SoilKind.Ton&&Kind(sand)==SoilKind.Sand&&Kind(loam) is SoilKind.Lehm or SoilKind.Humus&&
            Kind(leaf) is SoilKind.Lehm or SoilKind.Humus&&!Perishable("carrot")&&Perishable("lettuce")&&Perishable("tomato")&&
            Planting.For(Bed(a,wall)).Yield>=2&&a.BedSoil(Bed(a,clay))=="Ton"&&a.BedSoil(Bed(a,sand))=="Sand"&&a.BedSoil(Bed(a,loam)) is "Lehm" or "Humus","Bodenarten, Haltbarkeit und Ertrag laut Katalog");
        HashSet<Cell> drained=[];
        int Expect(Cell c)=>Stages(Kind(c),a.FloraAt(c).Compaction>74,Perishable(Bed(a,c).Crop),drained.Contains(c));
        Check(cells.All(c=>a.DrainageOf(Bed(a,c))==Expect(c)&&b.DrainageOf(Bed(b,c))==Expect(c))&&Expect(clay)==0&&Expect(wall)==0&&Expect(loam)==1&&Expect(sand)==2&&Expect(leaf)==0,
            $"Verträglichkeit {string.Join(",",cells.Select(c=>a.DrainageOf(Bed(a,c))))}");

        // Tag 2 Sonne, Tag 3 bis 7 Regen, Tag 8 Wolken, danach Sonne.
        string Sky(int day)=>day is >=3 and <=7?"rain":day==8?"cloud":"sun";
        int soak=0,stage=0,spell=0,peak=0,gap=0,most=0,notes=0,nights=0,start=0;
        int[] trust=[0,0,0,0];
        Dictionary<Cell,int> rot=cells.ToDictionary(c=>c,_=>0);
        bool bought=false,demand=false,switched=false;
        decimal paid=0;
        a.BeginObserving();b.BeginObserving();
        for(int day=1;day<=16;day++){
            Check(a.F.Day==day&&b.F.Day==day,"Kalender");
            // Beide Höfe gießen gleich. An Regentagen versorgt der Regen das Freiland.
            foreach(var c in cells){
                if(Bed(a,c).Crop!=""&&!Bed(a,c).Ready&&a.S.Water.Need(Bed(a,c))>0&&a.F.Weather!="rain"){
                    Work(a,a.Order("water",c));Work(b,b.Order("water",c));
                }
            }

            // Glied 1: Zählung, Stufe und Sichtbarkeit in Hofpost und Talbote.
            a.Observe();b.Observe();
            Check(a.Soak==soak&&b.Soak==soak&&a.WetStage==stage&&b.WetStage==stage&&a.WetDays==spell&&b.WetDays==spell,
                $"Tag {day} · Nässe {a.Soak}/{soak} Stufe {a.WetStage}/{stage} Tage {a.WetDays}/{spell}");
            if(stage>0&&a.S.Wet!.Risen==day){
                notes++;
                Check(a.Notices.First(n=>n.Path=="chain") is {Kind:BulletinKind.Supply} note&&note.Day==day&&
                    note.Text.StartsWith(Valley.WetStageName(stage),StringComparison.Ordinal),$"Tag {day} · Hofpost zur neuen Stufe");
            }
            Check(a.Notices.Count(n=>n.Path=="chain")==notes&&b.Notices.All(n=>n.Path!="chain"),$"Tag {day} · {a.Notices.Count(n=>n.Path=="chain")} statt {notes} Meldungen");
            string head=a.WetHeadline();
            var paper=a.Edition().ToList();
            // Ohne Regel Trockenperioden bleibt deren Zeile bloße Zählung. Sie erscheint erst, wenn die Nässe nichts mehr zu melden hat.
            Check((stage>0)==head.StartsWith(Valley.WetStageName(stage),StringComparison.Ordinal)&&a.ChainHeadline()==(head!=""?head:a.DryHeadline())&&paper.Count<=4&&(head==""||paper[0]==head)&&
                a.Possibilities().Single(o=>o.Key=="chain") is {Ready:true} way&&(head==""||way.Detail.StartsWith(head,StringComparison.Ordinal)),$"Tag {day} · Talbote und Einstieg · {head}");
            Check(b.WetHeadline()==(stage>0?$"{Valley.WetStageName(stage)} · Tag {spell} der Nässe":"")&&b.Edition().Count()<=4,$"Tag {day} · Talbote ohne Regel");
            var chain=a.WetChain();
            Check(chain.Stage==stage&&chain.Links[0].Level==stage&&b.WetChain() is {Stage:0} calm&&calm.Links.All(l=>l.Level==0||l.Key is "weather" or "profit"),$"Tag {day} · Kette {chain.Stage}");

            // Glied 3 und 4: Staunässe nach Bodenart, Drainage mit gleicher Vorschau und Buchung.
            foreach(var c in cells){
                bool logged=stage>Expect(c)&&a.Game.Moisture(Bed(a,c))>=93;
                Check(a.Waterlogged(Bed(a,c))==logged&&!b.Waterlogged(Bed(b,c))&&a.DrainageOf(Bed(a,c))==Expect(c),$"Tag {day} · Staunässe {c}");
            }
            if(stage==2&&!bought){
                int room=cells.Length;
                var offer=a.DrainOffer(1);
                // Das gefährdetste Beet zuerst: geringste Verträglichkeit, dann die kleinste Nummer.
                int first=cells.OrderBy(Expect).ThenBy(c=>Bed(a,c).Id).Select(c=>Bed(a,c).Id).First();
                Check(offer is {Ok:true,Cost:8,Room:5}&&offer.Sites.Single()==first&&!b.DrainOffer(1).Ok&&!b.LayDrainage(1).Ok,$"Tag {day} · Angebot {offer.Reason} {offer.Room}");
                decimal money=a.F.Money;
                Check(!a.LayDrainage(room+1).Ok&&!a.LayDrainage(0).Ok&&a.F.Money==money&&a.DrainagePaid==0,"Übergroßer Auftrag");
                // Ein veraltetes Angebot wird nicht gebucht: Die Kasse hat sich seit der Prüfung geändert.
                var stale=Reload(a);
                var old=stale.DrainOffer(1);
                stale.F.Money-=1;
                Check(!stale.ConfirmDrainage(old).Ok&&stale.DrainagePaid==0&&!stale.Drained(first)&&!stale.ConfirmDrainage(null!).Ok,"Veraltetes Angebot");
                Check(a.ConfirmDrainage(offer).Ok&&a.F.Money==money-8&&a.F.Log.Expense["Drainage"]==8&&a.DrainagePaid==8&&a.Drained(first)&&a.DrainOffer(1).Room==room-1,"Drainage gebucht");
                var once=ValleyStore.Encode(a);
                Check(!a.ConfirmDrainage(offer).Ok&&once.SequenceEqual(ValleyStore.Encode(a)),"Zweiter Klick bucht nicht noch einmal");
                var target=cells.Single(c=>Bed(a,c).Id==first);
                drained.Add(target);
                Check(a.DrainageOf(Bed(a,target))==2&&!a.Waterlogged(Bed(a,target))&&Reload(a).Drained(first)&&!a.Drained(Bed(a,sand).Id),"Drainage wirkt und bleibt gespeichert");
                paid=8;bought=true;
            }

            // Glied 8 und 9: Angebot, Bedarf und Preise gegen den Vergleichshof.
            Check(a.RegionalShortage==gap&&b.RegionalShortage==0&&a.TightSupply==(gap>=DryLedger.Tight),$"Tag {day} · Angebot {a.RegionalShortage}/{gap}");
            foreach(var k in Valley.Content.Goods.Keys){
                int extra=gap*Sensitivity(k)/100;
                Check(a.Scarcity(k)==extra&&b.Scarcity(k)==0,$"Tag {day} · Aufschlag {k} {a.Scarcity(k)}/{extra}");
                decimal low=b.Game.Price(k),high=a.Game.Price(k);
                Check(Math.Abs(high-low*(100+extra)/100)<=.011m&&(extra>0?high>low:high==low),$"Tag {day} · Preis {k} {low} → {high} bei +{extra} %");
            }
            if(gap>=DryLedger.Scarce){
                Check(Enumerable.Range(2,4).All(id=>a.Demand(id)==b.Demand(id)+1),$"Tag {day} · Mehrbedarf");
                demand=true;
            }
            // Glied 10 und 12: Das Vertrauen folgt der Knappheit, auch wenn sie aus der Nässe kommt.
            Check(Enumerable.Range(2,4).All(id=>a.Trust(id)==trust[id-2]&&a.TrustBonus(id)==trust[id-2]&&b.Trust(id)==0&&b.TrustBonus(id)==0),
                $"Tag {day} · Vertrauen {string.Join(",",Enumerable.Range(2,4).Select(a.Trust))} statt {string.Join(",",trust)}");
            foreach(int id in Enumerable.Range(2,4)){
                int usual=a.Favorite(id,"radish")?18:4;
                Check(b.DoorPremium(id,"radish")==usual&&a.DoorPremium(id,"radish")==Math.Max(0,usual+trust[id-2]),$"Tag {day} · Haustür {id}");
                Check(b.Mood(id)=="ausgeglichen"&&(a.Mood(id)=="ausgeglichen")==(gap<DryLedger.Tight),$"Tag {day} · Stimmung {a.Mood(id)}");
            }

            if(stage==3&&!switched){
                // Regelwechsel am selben Tag: Aus nimmt die Folgen zurück, Ein stellt sie wieder her, Leicht begrenzt sofort.
                var c=Reload(a);
                var tolls=cells.Select(x=>c.WetToll(Bed(c,x))).ToList();
                Check(gap>0&&c.SetWetRule(0).Ok&&c.RegionalShortage==0&&c.Scarcity("lettuce")==0&&!c.DrainOffer(1).Ok&&cells.All(x=>c.WetToll(Bed(c,x))==(0,0)&&!c.Waterlogged(Bed(c,x)))&&
                    c.WetChain() is {Stage:0} quiet&&quiet.Links.All(l=>l.Level==0||l.Key is "weather" or "profit"),"Regel Aus nimmt alle Folgen zurück");
                Check(c.SetWetRule(rule).Ok&&c.RegionalShortage==gap&&cells.Select(x=>c.WetToll(Bed(c,x))).SequenceEqual(tolls),"Regel wieder Ein ohne Verlust");
                Check(c.SetWetRule(3).Ok&&c.SetWetRule(1).Ok&&c.RegionalShortage==Math.Min(18,gap)&&Reload(c).RegionalShortage==Math.Min(18,gap),"Leicht begrenzt die Lücke sofort");
                switched=true;
            }
            if(day is 4 or 6 or 9 or 12){a=Reload(a);b=Reload(b);a.BeginObserving();b.BeginObserving();}

            // Erwartung für die Nacht: Ein Beet im Wasser zählt eine Fäulnisnacht.
            foreach(var c in cells)if(stage>Expect(c)&&a.Game.Moisture(Bed(a,c))>=93){rot[c]++;nights++;}
            a.F.Forecast=b.F.Forecast=Sky(day+1);
            Check(a.Finish().Ok&&b.Finish().Ok,"Tagesabschluss");

            // Erwartung für den neuen Morgen nach derselben Regel wie im Spiel, hier unabhängig nachgerechnet.
            string sky=a.F.Weather;
            Check(sky==Sky(day+1)&&b.F.Weather==sky,"Wetterfolge");
            soak=Math.Clamp(soak+(sky=="rain"?3:sky=="snow"?-1:-2),0,11);
            int now=soak<5?0:soak<8?1:soak<11?2:3;
            if(now>0){
                if(spell==0){peak=0;most=gap;start=day+1;}
                spell++;peak=Math.Max(peak,now);
            }else if(spell>0){
                var past=a.WetHistory[0];
                Check(a.WetHistory.Count==1&&past.Start==start&&past.Days==spell&&past.Peak==peak&&past.Shortage==most&&past.Rot==nights&&
                    b.WetHistory.Single() is {Rot:0,Shortage:0} plain&&plain.Days==spell,$"Verlauf {past} · erwartet Start {start}, {spell} Tage, Stufe {peak}, Lücke {most}, {nights} Nächte");
                spell=0;
            }
            gap=now>=2?Math.Min(30,gap+rule*now):Math.Max(0,gap-3);
            if(spell>0)most=Math.Max(most,gap);
            stage=now;
            for(int i=0;i<4;i++){
                if(gap>=DryLedger.Tight){
                    if(a.Pantry(i+2)==0&&trust[i]>-5)trust[i]--;
                }else if(trust[i]!=0&&a.F.Day%5==0)trust[i]-=Math.Sign(trust[i]);
                trust[i]=Math.Clamp(trust[i],-10,10);
            }
            // Glied 5 bis 7: Fäulnisnächte, Güte und Menge gegen denselben Bestand ohne Regel.
            foreach(var c in cells){
                var victim=Bed(a,c);var control=Bed(b,c);
                var toll=Toll(rule,rot[c]);
                Check((a.History(victim)?.Rot??0)==rot[c]&&(b.History(control)?.Rot??0)==0&&victim.Age==control.Age,$"Tag {day} · Fäulnisnächte {c} {a.History(victim)?.Rot}/{rot[c]}");
                Check(a.WetToll(victim)==toll&&b.WetToll(control)==(0,0)&&b.WetLoss(control)==0&&a.DryLoss(victim)==0&&
                    a.WetLoss(victim)==b.Game.HarvestUnits(control)-a.Game.HarvestUnits(victim)&&
                    a.Game.Grade(victim)==Math.Max(0,b.Game.Grade(control)+toll.Grade)&&
                    a.Game.HarvestUnits(victim)==Math.Max(1,b.Game.HarvestUnits(control)-toll.Missing),$"Tag {day} · Folge am Beet {c}");
            }
        }
        Check(bought&&demand&&switched&&notes==3&&peak==3&&most>=18&&rot[sand]>0&&rot[loam]>rot[sand]&&rot[wall]>rot[loam]&&rot[clay]<rot[wall]&&trust.Any(t=>t<0),
            $"Alle Glieder berührt · {bought} {demand} {switched} {notes} {peak} {most} · {string.Join(",",cells.Select(c=>rot[c]))} · {string.Join(",",trust)}");
        Check(a.Soak==0&&a.RegionalShortage==0&&!a.WetAftermath&&a.WetHeadline()==""&&Valley.Content.Goods.Keys.All(k=>a.Scarcity(k)==0),"Vollständige Erholung");
        var end=a.WetChain();
        Check(end.Stage==0&&end.Links.Single(l=>l.Key=="profit").Value.StartsWith("Letzte nasse Phase",StringComparison.Ordinal)&&
            end.Links.Where(l=>l.Key is "weather" or "ground" or "roots" or "supply" or "price").All(l=>l.Level==0)&&
            end.Links.Single(l=>l.Key=="rot").Level>0&&end.Links.Single(l=>l.Key=="grade").Level>0,"Kette nach der Erholung");

        // Ernte nach der Nässe: geringere Güte und Menge werden wirklich gebucht, ein Stück bleibt immer.
        int lost=0;
        foreach(var c in cells){
            for(int i=0;i<24&&!Bed(a,c).Ready;i++){
                foreach(var x in cells)if(Bed(a,x).Crop!=""&&!Bed(a,x).Ready&&a.S.Water.Need(Bed(a,x))>0)Both(v=>v.Order("water",x));
                a.F.Forecast=b.F.Forecast="cloud";
                Check(a.Finish().Ok&&b.Finish().Ok,"Nachreife");
            }
            Check(Bed(a,c).Ready&&Bed(b,c).Ready,"Nachreife");
            var toll=Toll(rule,rot[c]);
            int counted=a.S.Wet!.Lost;
            Both(v=>v.Order("harvest",c));
            var weak=a.S.Lots.Last();var full=b.S.Lots.Last();
            int missing=Math.Min(toll.Missing,full.N-1);
            Check(weak.K==full.K&&weak.N==full.N-missing&&weak.N>=1&&weak.Q==Math.Max(0,full.Q+toll.Grade)&&a.S.Wet.Lost==counted+missing&&
                a.History(Bed(a,c))?.Rot is null or 0,$"Ernte {weak.K} nach {rot[c]} Fäulnisnächten · {weak.N}/{full.N} Stück, Güte {weak.Q}/{full.Q}");
            lost+=missing;
        }
        Check(lost>0&&a.S.Wet!.Lost==lost&&b.S.Wet!.Lost==0&&a.DrainagePaid==paid&&Reload(a).S.Wet!.Lost==lost,"Einbuße gezählt");
        Console.WriteLine($"OK DAUERREGEN · 12 Glieder in Reihenfolge · 5 Regentage, Land unter und Erholung · Fäulnisnächte Ton {rot[wall]}, Lehm {rot[loam]}, Sand {rot[sand]}, Ton mit Drainage {rot[clay]} · "+
            $"Drainage {paid.ToString("0.00",System.Globalization.CultureInfo.InvariantCulture)} € · Angebot bis −{most} % · {lost} Stück verfault, ein Stück bleibt · Vertrauen {string.Join("/",trust)} · Vergleichshof ohne Regel unverändert");
    }
}
