using Bloom;
namespace Tal;

// Wirkungskette Starkregen und Hagel. Jeder Tag wird aus Wetter, Vorhersage und Hitze des Vortags nachgerechnet. Jeder
// Guss und jeder Hagel muss am Vortag angekündigt sein. Das Lesen der Kette verändert den Spielstand nicht. Hagel
// trifft nur bepflanzte Freilandbeete und mindert ihre Ernte; mit Trockenheit zählt nur der stärkere Verlust.
public static class DownpourTests
{
    static void Check(bool ok,string detail){if(!ok)throw new InvalidOperationException("Starkregen · "+detail);}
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

    public static void Run()
    {
        Check(DownpourLedger.Toll(0,1,true)==(0,0)&&DownpourLedger.Toll(1,1,true)==(0,-1)&&DownpourLedger.Toll(2,1,true)==(1,-1)&&
            DownpourLedger.Toll(3,1,true)==(2,-1)&&DownpourLedger.Toll(1,1,false)==(0,0)&&DownpourLedger.Toll(2,1,false)==(0,-1)&&
            DownpourLedger.Toll(3,1,false)==(1,-1)&&DownpourLedger.Toll(1,2,true)==(1,-1)&&DownpourLedger.Toll(1,0,true)==(0,0),"Einbuße je Regelstufe");
        int storms=0,warned=0,hails=0,hailWarned=0,hottest=0,longest=0,posted=0,led=0;
        foreach(uint seed in new uint[]{1,263,9331,182971}){
            var v=Valley.Create(seed);
            v.BeginObserving();
            bool hotYesterday=false,warnedYesterday=false,hailYesterday=false;
            int count=0,hailCount=0,warmYesterday=0;
            for(int day=1;day<=168;day++){
                bool storm=v.F.Weather=="rain"&&hotYesterday,ahead=v.F.Forecast=="rain"&&v.HotToday;
                bool hail=storm&&warmYesterday>=DownpourLedger.Hail;
                Check(v.DownpourToday==storm&&v.DownpourAhead==ahead&&v.HailToday==hail,
                    $"Seed {seed} Tag {day} · Guss {v.DownpourToday} statt {storm}, Warnung {v.DownpourAhead} statt {ahead}, Hagel {v.HailToday} statt {hail}");
                Check(storm==warnedYesterday&&hail==hailYesterday,$"Seed {seed} Tag {day} · Vorwarnung {warnedYesterday}/{hailYesterday}, Guss {storm}, Hagel {hail}");
                bool logged=v.F.Tiles.Any(t=>v.Waterlogged(t)),hailAhead=v.HailAhead;
                Check(v.DownpourStage==(storm?(hail||logged?3:2):ahead?(hailAhead?2:1):0)&&(!hailAhead||ahead),$"Tag {day} · Stufe {v.DownpourStage}");
                // Die Hofpost des Morgens warnt genau einmal vor Guss oder Hagel. Ohne andere Lage führt der Guss im Talboten.
                var notes=v.Notices.Where(n=>n.Path=="chain_downpour"&&n.Day==v.F.Day&&(n.Text.StartsWith("Gewitter angesagt · ",StringComparison.Ordinal)||
                    n.Text.StartsWith("Hagel angesagt · ",StringComparison.Ordinal))).ToList();
                Check(day==1||notes.Count==(ahead&&v.WetRule>0?1:0)&&notes.All(n=>n.Kind==(hailAhead?BulletinKind.Warning:BulletinKind.Supply)&&Valley.NoticeChain(n.Path)=="downpour"&&
                    n.Text.StartsWith(v.DownpourStageName+" · Heute "+v.HeatToday+" °C am Hof, morgen ",StringComparison.Ordinal)),
                    $"Tag {day} · Hofpost {string.Join(" / ",notes.Select(n=>n.Text))}");
                posted+=notes.Count;
                string storming=v.StormHeadline();
                if(storming!="")led++;
                Check(storming==(v.ChainHeadline()==""&&v.WetRule>0?v.DownpourHeadline():"")&&
                    (storming==""?v.LeadingChain!="downpour":v.LeadingChain=="downpour"&&v.Edition().First()==storming&&
                    v.Possibilities().Single(o=>o.Key=="chain").Detail.StartsWith(storming,StringComparison.Ordinal)),$"Tag {day} · Talbote {storming}");
                var before=ValleyStore.Encode(v);
                var chain=v.DownpourChain();
                Check(ValleyStore.Encode(v).SequenceEqual(before),$"Tag {day} · Kette verändert den Spielstand");
                Check(chain.Key=="downpour"&&chain.Links.Count==8&&chain.Stage==v.DownpourStage&&chain.State!=""&&chain.Summary!=""&&
                    chain.Links.All(l=>l.Title!=""&&l.Value!=""&&l.Cause!=""&&l.Advice!=""&&l.Action!=""&&l.Figure!=""&&l.Level is >=0 and <=3)&&
                    chain.Links[0].Level==v.DownpourStage&&(v.DownpourStage==0)==(v.DownpourHeadline()=="")&&
                    chain.Links.Single(l=>l.Key=="hail").Level==(hail?3:hailAhead?2:0),$"Tag {day} · Glieder");
                int run=v.S.Heat?.Days??0,warm=v.S.Heat?.Warmest??0;
                bool hot=v.HotToday;
                Check(v.Finish().Ok,$"Tag {day} · Tagesabschluss");
                v.Observe();
                var events=v.F.Reports[^1].Log.Events;
                Check(events.Count(e=>e.StartsWith("Gewitterguss · ",StringComparison.Ordinal))==(storm?1:0)&&
                    events.Count(e=>e.StartsWith("Hagelschlag · ",StringComparison.Ordinal))==(hail?1:0),$"Tag {day} · Meldung des Gusses");
                if(storm){
                    count++;storms++;
                    if(hail){hailCount++;hails++;}
                    Check(v.S.Downpour is {} d&&d.Days==count&&d.Last==day&&d.Run==run&&d.Heat==warm&&d.Hails==hailCount&&(!hail||d.HailDay==day),
                        $"Tag {day} · Hauptbuch {v.S.Downpour?.Days}/{v.S.Downpour?.Last}/{v.S.Downpour?.Run}/{v.S.Downpour?.Heat}/{v.S.Downpour?.Hails}");
                    hottest=Math.Max(hottest,warm);longest=Math.Max(longest,run);
                }
                Check((v.S.Downpour?.Days??0)==count&&v.Hails==hailCount,$"Tag {day} · Zahl der Güsse");
                // Die Warnung von heute zählt den heutigen heißen Tag mit: Am Abend steht er in der Hitzefolge.
                Check(!ahead||hailAhead==(v.S.Heat!.Warmest>=DownpourLedger.Hail),$"Tag {day} · Hagelwarnung");
                if(ahead&&day<168){warned++;if(hailAhead)hailWarned++;}
                hotYesterday=hot;warnedYesterday=ahead;hailYesterday=hailAhead;warmYesterday=hot?v.S.Heat!.Warmest:0;
                if(day%28==0){v=Reload(v);v.BeginObserving();}
            }
        }
        Check(posted==warned,$"Hofpost an {posted} von {warned} Vortagen");
        Check(storms>=2&&warned==storms&&hailWarned==hails,$"Gewittergüsse in drei Jahren · {storms}, Warnungen {warned}, Hagel {hails}/{hailWarned}");
        string damage=Damage(),sink=Sink(),net=Net();
        Console.WriteLine($"OK STARKREGEN · {storms} Gewittergüsse nach heißen Tagen, davon {hails} mit Hagel, jeder am Vortag angekündigt, bis {hottest} °C davor, "+
            $"längste Hitzefolge davor {longest} Tage, Hofpost an jedem Vortag, Talbote an {led} Tagen vorn · {damage} · {sink} · {net}; Nässe und Fäulnis liest die Kette nur");
    }

    // Ein Hof mit zwei Freilandbeeten Kopfsalat: Eines wird täglich gegossen, eines nie. Sonne bis zum ersten
    // Sommertag mit Hagelwarnung, dann Regen. Verglichen wird mit derselben Ernte bei der Regel „Dauerregen“ Aus.
    static string Damage()
    {
        foreach(uint seed in new uint[]{1,263,9331,182971,7,42,1001,77}){
            var v=Valley.Create(seed);
            v.F.Money=400;
            while(v.F.Day<12){v.F.Forecast="cloud";Check(v.Finish().Ok,"Frühling");}
            List<Cell> cells=[];
            for(int z=-12;z<=12&&cells.Count<2;z+=2)for(int x=-12;x<=12&&cells.Count<2;x+=2){
                var c=new Cell(x,z);
                if(c.Inside&&v.Order("hoe",c) is {Ok:true} r){Work(v,r);cells.Add(c);}
            }
            Check(cells.Count==2,"Beete");
            foreach(var c in cells){Work(v,v.Buy("lettuce"));Work(v,v.Order("sow",c,"lettuce"));}
            Tile Bed(int i)=>v.F.Find(v.At(cells[i])!.Id)!;
            bool found=false;
            for(int day=v.F.Day;day<=40&&!found;day++){
                if(Bed(0).Crop!=""&&v.S.Water.Need(Bed(0))>0&&v.Order("water",cells[0]) is {Ok:true} w)Work(v,w);
                v.F.Forecast="rain";
                found=v.HailAhead&&Bed(0).Crop!=""&&Bed(1).Crop!="";
                if(!found)v.F.Forecast="sun";
                Check(v.Finish().Ok,"Sommertag");
            }
            if(!found)continue;
            Check(v.HailToday&&v.DownpourStageName=="Hagelschlag"&&v.Chain("downpour").Links.Single(l=>l.Key=="hail").Level==3,"Hagel am Tag nach der Warnung");
            Check(v.Finish().Ok,"Hageltag");
            var events=v.F.Reports[^1].Log.Events;
            var a=Bed(0);var b=Bed(1);
            Check(v.History(a)!.Hail==1&&v.History(b)!.Hail==1&&v.S.Downpour is {Hails:1,Struck:2}&&
                events.Contains("Hagelschlag · 2 bepflanzte Freilandbeete getroffen."),"Hagel trifft beide Freilandbeete");
            var hailA=v.HailToll(a);var hailB=v.HailToll(b);var dryB=v.DryToll(b);
            Check(hailA==DownpourLedger.Toll(v.WetRule,1,true)&&hailA.Grade==-1&&hailB==hailA,"Einbuße weicher Kultur");
            int gradeA=v.Game.Grade(a),gradeB=v.Game.Grade(b),unitsA=v.Game.HarvestUnits(a),unitsB=v.Game.HarvestUnits(b);
            v=Reload(v);
            a=Bed(0);b=Bed(1);
            Check(v.History(a)!.Hail==1&&v.Game.Grade(a)==gradeA&&v.Game.Grade(b)==gradeB&&v.Game.HarvestUnits(a)==unitsA,"Hagel nach dem Laden");
            Check(v.SetWetRule(0).Ok&&v.HailToll(a)==(0,0),"Regel Aus");
            int calmA=v.Game.Grade(a),calmB=v.Game.Grade(b);
            Check(v.Game.HarvestUnits(a)==unitsA&&v.Game.HarvestUnits(b)==unitsB,"Leicht kostet bei Salat keine Stück");
            Check(gradeA==Math.Max(0,calmA-1),$"Gegossenes Beet verliert eine Güteklasse · {gradeA} statt {calmA}");
            // Trockenheit und Hagel treffen dieselbe Ernte nur einmal.
            Check(dryB.Grade<0?gradeB==calmB:gradeB==Math.Max(0,calmB-1),$"Durstiges Beet · {gradeB} statt {calmB}, Trockenheit {dryB.Grade}");
            Check(v.SetWetRule(1).Ok&&v.Game.Grade(a)==gradeA,"Regel zurück");
            return $"Hagel am Tag {v.S.Downpour!.HailDay} (Startwert {seed}): Salat eine Güteklasse tiefer, "+
                (dryB.Grade<0?"bei Durst nur einmal gezählt":"ohne Durst wie gegossen")+", unter Regel Aus ohne Einbuße";
        }
        Check(false,"Kein Startwert mit Hagelwarnung im ersten Sommer");
        return "";
    }

    // Ein Beet in einer ausgehobenen Mulde von 30 cm sammelt das Wasser der Umgebung und staut es eine Stufe früher als
    // dasselbe Beet ohne Erdarbeiten. Verglichen wird im selben Hof, nur das Gelände wird zum Vergleich weggenommen.
    // Die Senke liest der Kern aus dem Gelände: Sie steht nicht im Spielstand und gilt nach dem Laden unverändert.
    // Zwei Freilandbeete Kopfsalat wie bei Damage. Am Warntag spannt die Spielerin über eines ein Hagelnetz. Der Hagel
    // trifft nur das offene Beet, das Netz bleibt über Laden und Hageltag, Hofpost, Kette und Tagesbuch nennen es.
    static string Net()
    {
        foreach(uint seed in new uint[]{1,263,9331,182971,7,42,1001,77}){
            var v=Valley.Create(seed);
            v.F.Money=400;
            Check(v.HailNetOffer(1) is {Ok:false,Room:0}&&v.S.Downpour==null,"Ohne Freilandbeet kein Netz");
            while(v.F.Day<12){v.F.Forecast="cloud";Check(v.Finish().Ok,"Frühling");}
            List<Cell> cells=[];
            for(int z=-12;z<=12&&cells.Count<2;z+=2)for(int x=-12;x<=12&&cells.Count<2;x+=2){
                var c=new Cell(x,z);
                if(c.Inside&&v.Order("hoe",c) is {Ok:true} r){Work(v,r);cells.Add(c);}
            }
            Check(cells.Count==2,"Beete");
            foreach(var c in cells){Work(v,v.Buy("lettuce"));Work(v,v.Order("sow",c,"lettuce"));}
            Tile Bed(int i)=>v.F.Find(v.At(cells[i])!.Id)!;
            bool found=false;
            for(int day=v.F.Day;day<=40&&!found;day++){
                v.F.Forecast="rain";
                found=v.HailAhead&&Bed(0).Crop!=""&&Bed(1).Crop!="";
                if(!found)v.F.Forecast="sun";
                else break;
                Check(v.Finish().Ok,"Sommertag");
            }
            if(!found)continue;
            Check(v.DownpourNotice() is {Text:var warn}&&warn.Contains("2 bepflanzte Freilandbeete stehen ohne Dach oder Netz",StringComparison.Ordinal),"Hofpost vor dem Netz");
            var offer=v.HailNetOffer(1);
            decimal money=v.F.Money;
            Check(offer.Ok&&offer.Room==2&&offer.Cost==DownpourLedger.Fee&&offer.Sites.Count==1&&!v.HailNetOffer(3).Ok,"Angebot für ein Netz");
            Check(v.ConfirmHailNet(offer).Ok&&!v.ConfirmHailNet(offer).Ok,"Netz nur einmal gebucht");
            int covered=offer.Sites[0];
            var bare=Bed(0).Id==covered?Bed(1):Bed(0);
            Check(v.F.Money==money-DownpourLedger.Fee&&v.F.Log.Expense["Hagelnetz"]==DownpourLedger.Fee&&v.HailNetPaid==DownpourLedger.Fee&&
                v.HailNetted(covered)&&!v.HailNetted(bare.Id)&&v.HailNetOffer(1).Room==1&&v.S.Downpour is {Days:0,Hails:0},"Netz gebucht");
            Check(v.DownpourNotice() is {Text:var after}&&after.Contains("1 bepflanztes Freilandbeet steht ohne Dach oder Netz",StringComparison.Ordinal)&&
                v.Chain("downpour").Links.Single(l=>l.Key=="hail").Value.EndsWith("1 bepflanztes Freilandbeet ohne Dach oder Netz",StringComparison.Ordinal),"Hofpost und Kette nach dem Netz");
            v=Reload(v);
            Check(v.HailNetted(covered)&&v.HailNetPaid==DownpourLedger.Fee,"Netz nach dem Laden");
            Check(v.Finish().Ok&&v.HailToday,"Hageltag");
            Check(v.Finish().Ok,"Nach dem Hagel");
            var events=v.F.Reports[^1].Log.Events;
            var netted=v.F.Find(covered)!;bare=v.F.Find(bare.Id)!;
            Check(v.History(netted)!.Hail==0&&v.History(bare)!.Hail==1&&v.HailToll(netted)==(0,0)&&v.HailToll(bare).Grade==-1&&v.S.Downpour is {Hails:1,Struck:1}&&
                events.Contains("Hagelschlag · 1 bepflanztes Freilandbeet getroffen, 1 Beet unter Hagelnetz blieb heil."),
                "Hagel trifft nur das offene Beet · "+string.Join(" / ",events.Where(e=>e.StartsWith("Hagel",StringComparison.Ordinal))));
            v=Reload(v);
            Check(v.HailNetted(covered)&&v.SetWetRule(0).Ok&&v.HailNetOffer(1).Reason.StartsWith("Die Regel „Dauerregen“ ist aus",StringComparison.Ordinal),"Regel Aus");
            return $"Hagelnetz über 1 von 2 Salatbeeten für {Euro.Show(DownpourLedger.Fee)} (Startwert {seed}): Hagel trifft nur das offene Beet";
        }
        Check(false,"Kein Startwert mit Hagelwarnung für das Netz");
        return "";
    }

    static string Sink()
    {
        Check(Valley.ShelfLife("radish")>WetLedger.Perishable,"Radieschen gelten als haltbar");
        foreach(uint seed in new uint[]{1,263,9331,182971}){
            var v=Valley.Create(seed);
            v.F.Money=400;
            while(v.F.Day<12){v.F.Forecast="cloud";Check(v.Finish().Ok,"Frühling");}
            Cell? pit=null;
            for(int z=-12;z<=12&&pit==null;z+=2)for(int x=-12;x<=12&&pit==null;x+=2){
                var c=new Cell(x,z);var mid=c.Offset(1,1);
                if(c.Inside&&ClimateGrid.GroundAt(v.S.Seed,mid)!=SoilKind.Ton&&v.FloraAt(mid).Compaction<=74&&
                   v.Survey(new("lower",c,mid,Relief.Grade)).Ok)pit=c;
            }
            if(pit is not {} at)continue;
            Work(v,v.OrderEarth(new("lower",at,at.Offset(1,1),Relief.Grade)));
            Work(v,v.Order("hoe",at));
            Work(v,v.Buy("radish"));Work(v,v.Order("sow",at,"radish"));
            var bed=v.F.Find(v.At(at)!.Id)!;
            Check(bed.Crop=="radish"&&v.Climate.DryingReasons(at.Offset(1,1)).Contains("Senke"),"Beet in der Mulde, Feuchtekarte nennt die Senke");
            int Flat(Func<bool> read,out bool seen)
            {
                var relief=v.S.Terrain;v.S.Terrain=null;
                int hold=v.DrainageOf(bed);seen=read();
                v.S.Terrain=relief;
                return hold;
            }
            int sunk=v.DrainageOf(bed),flat=Flat(()=>v.Sunken(bed),out bool flatSunk);
            Check(v.Sunken(bed)&&!flatSunk&&sunk==Math.Max(0,flat-1),$"Senke {sunk} statt {flat} Stufen");
            // Ein Beet, das schon auf ebenem Boden bei nassen Tagen staut, zeigt keinen Unterschied.
            if(flat<1)continue;
            // Regen bis zu der Stufe, die das Beet auf ebenem Boden gerade noch verträgt.
            for(int day=0;v.WetStage<flat;day++){
                Check(day<6,"Nässe steigt");
                v.F.Forecast="rain";Check(v.Finish().Ok,"Regentag");
            }
            Check(v.WetStage==flat&&v.Waterlogged(bed),"Mulde staut Wasser");
            Check(Flat(()=>v.Waterlogged(bed),out bool plainLogged)==flat&&!plainLogged,"Ebenes Beet staut bei dieser Stufe nicht");
            var flood=v.Chain("downpour").Links.Single(l=>l.Key=="flood");
            Check(flood.Advice.Contains("Senke")&&v.Chain("wet").Links.Single(l=>l.Key=="roots").Cause.Contains("Senke"),"Ketten nennen die Senke");
            int rot=v.History(bed)?.Rot??0;
            v.F.Forecast="rain";Check(v.Finish().Ok,"Nacht im Wasser");
            bed=v.F.Find(bed.Id)!;
            Check(v.History(bed)!.Rot==rot+1,$"Fäulnisnacht in der Mulde · {v.History(bed)!.Rot}");
            v=Reload(v);
            bed=v.F.Find(bed.Id)!;
            Check(v.Sunken(bed)&&v.DrainageOf(bed)==sunk&&v.Waterlogged(bed),"Senke nach dem Laden");
            Check(v.LayDrainage(1).Ok&&v.DrainageOf(bed)==Math.Min(3,sunk+2)&&!v.Waterlogged(bed),"Drainage gleicht die Senke aus");
            return $"Beet in einer Mulde von 30 cm auf {v.BedSoil(bed)} staut Wasser {Valley.ToleranceName(sunk)} statt {Valley.ToleranceName(flat)}, "+
                $"mit Drainage {Valley.ToleranceName(Math.Min(3,sunk+2))} (Startwert {seed})";
        }
        Check(false,"Kein Startwert mit freiem Platz für eine Mulde");
        return "";
    }
}
