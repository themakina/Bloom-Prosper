using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Wirkungskette Starkregen und Hagel. Jeder Tag wird aus Wetter, Vorhersage und Hitze des Vortags nachgerechnet. Jeder
// Guss und jeder Hagel muss am Vortag angekündigt sein. Das Lesen der Kette verändert den Spielstand nicht. Hagel
// trifft nur bepflanzte Freilandbeete und mindert ihre Ernte; mit Trockenheit zählt nur der stärkere Verlust.
public static class DownpourTests  // ↳ Definiert die Klasse DownpourTests
{  // ↳ Beginn von DownpourTests
    static void Check(bool ok,string detail){if(!ok)throw new InvalidOperationException("Starkregen · "+detail);}  // ↳ Definiert die Aktion Check
    static void Work(Valley v,Result r)  // ↳ Definiert die Aktion Work
    {  // ↳ Beginn von Work
        Check(r.Ok,r.Message);  // ↳ Prüft r.Ok
        for(int i=0;v.Busy;i++){Check(i<4000,"Auftrag endet nicht");v.Advance(.4);}  // ↳ Wiederholt den Schritt, solange v.Busy
    }  // ↳ Ende von Work
    static Valley Reload(Valley v)  // ↳ Definiert Reload mit Rückgabetyp Valley
    {  // ↳ Beginn von Reload
        var data=ValleyStore.Encode(v);  // ↳ Initialisiert data mit ValleyStore.Encode(v)
        var copy=ValleyStore.Decode(data);  // ↳ Initialisiert copy mit ValleyStore.Decode(data)
        Check(data.SequenceEqual(ValleyStore.Encode(copy)),$"Tag {v.F.Day} · Spielstand nach dem Laden verändert");  // ↳ Prüft data.SequenceEqual(ValleyStore…
        return copy;  // ↳ Liefert copy
    }  // ↳ Ende von Reload

    public static void Run()  // ↳ Definiert die Aktion Run
    {  // ↳ Beginn von Run
        Check(DownpourLedger.Toll(0,1,true)==(0,0)&&DownpourLedger.Toll(1,1,true)==(0,-1)&&DownpourLedger.Toll(2,1,true)==(1,-1)&&  // ↳ Prüft „Einbuße je Regelstufe“
            DownpourLedger.Toll(3,1,true)==(2,-1)&&DownpourLedger.Toll(1,1,false)==(0,0)&&DownpourLedger.Toll(2,1,false)==(0,-1)&&  // ↳ Verknüpft die Teilausdrücke mit ==
            DownpourLedger.Toll(3,1,false)==(1,-1)&&DownpourLedger.Toll(1,2,true)==(1,-1)&&DownpourLedger.Toll(1,0,true)==(0,0),"Einbuße je Regelstufe");  // ↳ Verknüpft die Teilausdrücke mit ==
        int storms=0,warned=0,hails=0,hailWarned=0,hottest=0,longest=0,posted=0,led=0;  // ↳ Legt storms, warned, hails, hailWarned, hottest, longest, posted, led vom Typ int an
        foreach(uint seed in new uint[]{1,263,9331,182971}){  // ↳ Verarbeitet jedes seed aus new uint[]{1,263,9331,182971}
            var v=Valley.Create(seed);  // ↳ Initialisiert v mit Valley.Create(seed)
            v.BeginObserving();  // ↳ Ruft v.BeginObserving auf
            bool hotYesterday=false,warnedYesterday=false,hailYesterday=false;  // ↳ Legt hotYesterday, warnedYesterday, hailYesterday vom Typ bool an
            int count=0,hailCount=0,warmYesterday=0;  // ↳ Legt count, hailCount, warmYesterday vom Typ int an
            for(int day=1;day<=168;day++){  // ↳ Wiederholt den Schritt, solange day<=168
                bool storm=v.F.Weather=="rain"&&hotYesterday,ahead=v.F.Forecast=="rain"&&v.HotToday;  // ↳ Legt storm, ahead vom Typ bool an
                bool hail=storm&&warmYesterday>=DownpourLedger.Hail;  // ↳ Initialisiert hail mit storm&&warmYesterday>=DownpourLedger.Hail
                Check(v.DownpourToday==storm&&v.DownpourAhead==ahead&&v.HailToday==hail,  // ↳ Prüft v.DownpourToday==storm&&v…
                    $"Seed {seed} Tag {day} · Guss {v.DownpourToday} statt {storm}, Warnung {v.DownpourAhead} statt {ahead}, Hagel {v.HailToday} statt {hail}");  // ↳ Übergibt $"Seed {seed} Tag {day} · Guss {v…
                Check(storm==warnedYesterday&&hail==hailYesterday,$"Seed {seed} Tag {day} · Vorwarnung {warnedYesterday}/{hailYesterday}, Guss {storm}, Hagel {hail}");  // ↳ Prüft storm==warnedYesterday&&hail=…
                bool logged=v.F.Tiles.Any(t=>v.Waterlogged(t)),hailAhead=v.HailAhead;  // ↳ Legt logged, hailAhead vom Typ bool an
                Check(v.DownpourStage==(storm?(hail||logged?3:2):ahead?(hailAhead?2:1):0)&&(!hailAhead||ahead),$"Tag {day} · Stufe {v.DownpourStage}");  // ↳ Prüft v.DownpourStage==(storm?…
                // Die Hofpost des Morgens warnt genau einmal vor Guss oder Hagel. Ohne andere Lage führt der Guss im Talboten.
                var notes=v.Notices.Where(n=>n.Path=="chain_downpour"&&n.Day==v.F.Day&&(n.Text.StartsWith("Gewitter angesagt · ",StringComparison.Ordinal)||  // ↳ Initialisiert notes mit eine Liste aus v.Notices.Where(n=>n.Path=…
                    n.Text.StartsWith("Hagel angesagt · ",StringComparison.Ordinal))).ToList();  // ↳ Ruft n.Text.StartsWith auf
                Check(day==1||notes.Count==(ahead&&v.WetRule>0?1:0)&&notes.All(n=>n.Kind==(hailAhead?BulletinKind.Warning:BulletinKind.Supply)&&Valley.NoticeChain(n.Path)=="downpour"&&  // ↳ Prüft day==1||notes.Count==(ahead&&v…
                    n.Text.StartsWith(v.DownpourStageName+" · Heute "+v.HeatToday+" °C am Hof, morgen ",StringComparison.Ordinal)),  // ↳ Ruft n.Text.StartsWith auf
                    $"Tag {day} · Hofpost {string.Join(" / ",notes.Select(n=>n.Text))}");  // ↳ Übergibt $"Tag {day} · Hofpost {string.Join(" / "…
                posted+=notes.Count;  // ↳ Ergänzt posted um notes.Count
                string storming=v.StormHeadline();  // ↳ Initialisiert storming mit v.StormHeadline()
                if(storming!="")led++;  // ↳ Erhöht led um eins, falls storming!=""
                Check(storming==(v.ChainHeadline()==""&&v.WetRule>0?v.DownpourHeadline():"")&&  // ↳ Prüft storming==(v.ChainHeadline()=…
                    (storming==""?v.LeadingChain!="downpour":v.LeadingChain=="downpour"&&v.Edition().First()==storming&&  // ↳ Ergänzt die Argumente von Check
                    v.Possibilities().Single(o=>o.Key=="chain").Detail.StartsWith(storming,StringComparison.Ordinal)),$"Tag {day} · Talbote {storming}");  // ↳ Ruft StartsWith auf
                var before=ValleyStore.Encode(v);  // ↳ Initialisiert before mit ValleyStore.Encode(v)
                var chain=v.DownpourChain();  // ↳ Initialisiert chain mit v.DownpourChain()
                Check(ValleyStore.Encode(v).SequenceEqual(before),$"Tag {day} · Kette verändert den Spielstand");  // ↳ Prüft ValleyStore.Encode(v)…
                Check(chain.Key=="downpour"&&chain.Links.Count==8&&chain.Stage==v.DownpourStage&&chain.State!=""&&chain.Summary!=""&&  // ↳ Prüft chain.Key=="downpour"&&chain…
                    chain.Links.All(l=>l.Title!=""&&l.Value!=""&&l.Cause!=""&&l.Advice!=""&&l.Action!=""&&l.Figure!=""&&l.Level is >=0 and <=3)&&  // ↳ Ruft chain.Links.All auf
                    chain.Links[0].Level==v.DownpourStage&&(v.DownpourStage==0)==(v.DownpourHeadline()=="")&&  // ↳ Verknüpft die Teilausdrücke mit ==
                    chain.Links.Single(l=>l.Key=="hail").Level==(hail?3:hailAhead?2:0),$"Tag {day} · Glieder");  // ↳ Verknüpft die Teilausdrücke mit ==
                int run=v.S.Heat?.Days??0,warm=v.S.Heat?.Warmest??0;  // ↳ Legt run, warm vom Typ int an
                bool hot=v.HotToday;  // ↳ Initialisiert hot mit v.HotToday
                Check(v.Finish().Ok,$"Tag {day} · Tagesabschluss");  // ↳ Prüft v.Finish().Ok
                v.Observe();  // ↳ Ruft v.Observe auf
                var events=v.F.Reports[^1].Log.Events;  // ↳ Initialisiert events mit v.F.Reports[^1].Log.Events
                Check(events.Count(e=>e.StartsWith("Gewitterguss · ",StringComparison.Ordinal))==(storm?1:0)&&  // ↳ Prüft events.Count(e=>e.StartsWith…
                    events.Count(e=>e.StartsWith("Hagelschlag · ",StringComparison.Ordinal))==(hail?1:0),$"Tag {day} · Meldung des Gusses");  // ↳ Verknüpft die Teilausdrücke mit ==
                if(storm){  // ↳ Führt den Zweig aus, wenn storm
                    count++;storms++;  // ↳ Erhöht count um eins
                    if(hail){hailCount++;hails++;}  // ↳ Führt den Zweig aus, wenn hail
                    Check(v.S.Downpour is {} d&&d.Days==count&&d.Last==day&&d.Run==run&&d.Heat==warm&&d.Hails==hailCount&&(!hail||d.HailDay==day),  // ↳ Prüft v.S.Downpour is {} d&&d.Days=…
                        $"Tag {day} · Hauptbuch {v.S.Downpour?.Days}/{v.S.Downpour?.Last}/{v.S.Downpour?.Run}/{v.S.Downpour?.Heat}/{v.S.Downpour?.Hails}");  // ↳ Übergibt $"Tag {day} · Hauptbuch {v.S.Downpour?…
                    hottest=Math.Max(hottest,warm);longest=Math.Max(longest,run);  // ↳ Setzt hottest auf den größeren Wert aus (hottest,warm)
                }  // ↳ Ende von Bedingung storm
                Check((v.S.Downpour?.Days??0)==count&&v.Hails==hailCount,$"Tag {day} · Zahl der Güsse");  // ↳ Prüft (v.S.Downpour?.Days??0)=…
                // Die Warnung von heute zählt den heutigen heißen Tag mit: Am Abend steht er in der Hitzefolge.
                Check(!ahead||hailAhead==(v.S.Heat!.Warmest>=DownpourLedger.Hail),$"Tag {day} · Hagelwarnung");  // ↳ Prüft !ahead||hailAhead==(v.S.Heat!…
                if(ahead&&day<168){warned++;if(hailAhead)hailWarned++;}  // ↳ Führt den Zweig aus, wenn ahead&&day<168
                hotYesterday=hot;warnedYesterday=ahead;hailYesterday=hailAhead;warmYesterday=hot?v.S.Heat!.Warmest:0;  // ↳ Setzt hotYesterday auf hot
                if(day%28==0){v=Reload(v);v.BeginObserving();}  // ↳ Führt den Zweig aus, wenn day%28==0
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Schleife über new uint[]{1,263,9331…
        Check(posted==warned,$"Hofpost an {posted} von {warned} Vortagen");  // ↳ Prüft posted==warned
        Check(storms>=2&&warned==storms&&hailWarned==hails,$"Gewittergüsse in drei Jahren · {storms}, Warnungen {warned}, Hagel {hails}/{hailWarned}");  // ↳ Prüft storms>=2&&warned=…
        string damage=Damage(),sink=Sink(),net=Net();  // ↳ Legt damage, sink, net vom Typ string an
        Console.WriteLine($"OK STARKREGEN · {storms} Gewittergüsse nach heißen Tagen, davon {hails} mit Hagel, jeder am Vortag angekündigt, bis {hottest} °C davor, "+  // ↳ Gibt $"OK STARKREGEN · {storms}… aus
            $"längste Hitzefolge davor {longest} Tage, Hofpost an jedem Vortag, Talbote an {led} Tagen vorn · {damage} · {sink} · {net}; Nässe und Fäulnis liest die Kette nur");  // ↳ Ergänzt die Argumente von Console.WriteLine
    }  // ↳ Ende von Run

    // Ein Hof mit zwei Freilandbeeten Kopfsalat: Eines wird täglich gegossen, eines nie. Sonne bis zum ersten
    // Sommertag mit Hagelwarnung, dann Regen. Verglichen wird mit derselben Ernte bei der Regel „Dauerregen“ Aus.
    static string Damage()  // ↳ Definiert Damage mit Rückgabetyp string
    {  // ↳ Beginn von Damage
        foreach(uint seed in new uint[]{1,263,9331,182971,7,42,1001,77}){  // ↳ Verarbeitet jedes seed aus new uint[]{1,263,9331,182971,7,42,1001,77}
            var v=Valley.Create(seed);  // ↳ Initialisiert v mit Valley.Create(seed)
            v.F.Money=400;  // ↳ Setzt v.F.Money auf 400
            while(v.F.Day<12){v.F.Forecast="cloud";Check(v.Finish().Ok,"Frühling");}  // ↳ Wiederholt den Block, solange v.F.Day<12
            List<Cell> cells=[];  // ↳ Initialisiert cells mit []
            for(int z=-12;z<=12&&cells.Count<2;z+=2)for(int x=-12;x<=12&&cells.Count<2;x+=2){  // ↳ Wiederholt den Schritt, solange z<=12&&cells.Count<2
                var c=new Cell(x,z);  // ↳ Initialisiert c mit ein neues Objekt vom Typ Cell
                if(c.Inside&&v.Order("hoe",c) is {Ok:true} r){Work(v,r);cells.Add(c);}  // ↳ Führt den Zweig aus, wenn c.Inside&&v.Order("hoe",c) is {Ok:true}…
            }  // ↳ Ende von Zählschleife
            Check(cells.Count==2,"Beete");  // ↳ Prüft „Beete“
            foreach(var c in cells){Work(v,v.Buy("lettuce"));Work(v,v.Order("sow",c,"lettuce"));}  // ↳ Verarbeitet jedes c aus cells
            Tile Bed(int i)=>v.F.Find(v.At(cells[i])!.Id)!;  // ↳ Definiert die lokale Funktion Bed
            bool found=false;  // ↳ Initialisiert found mit false
            for(int day=v.F.Day;day<=40&&!found;day++){  // ↳ Wiederholt den Schritt, solange day<=40&&!found
                if(Bed(0).Crop!=""&&v.S.Water.Need(Bed(0))>0&&v.Order("water",cells[0]) is {Ok:true} w)Work(v,w);  // ↳ Ruft Work auf, falls Bed(0).Crop!=""&&v.S.Water.Need(Bed(0)…
                v.F.Forecast="rain";  // ↳ Setzt v.F.Forecast auf "rain"
                found=v.HailAhead&&Bed(0).Crop!=""&&Bed(1).Crop!="";  // ↳ Setzt found auf v.HailAhead&&Bed(0).Crop!=""&&Bed(1).Crop!…
                if(!found)v.F.Forecast="sun";  // ↳ Setzt v.F.Forecast auf "sun", falls !found
                Check(v.Finish().Ok,"Sommertag");  // ↳ Prüft „Sommertag“
            }  // ↳ Ende von Zählschleife
            if(!found)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls !found
            Check(v.HailToday&&v.DownpourStageName=="Hagelschlag"&&v.Chain("downpour").Links.Single(l=>l.Key=="hail").Level==3,"Hagel am Tag nach der Warnung");  // ↳ Prüft „Hagel am Tag nach der Warnung“
            Check(v.Finish().Ok,"Hageltag");  // ↳ Prüft „Hageltag“
            var events=v.F.Reports[^1].Log.Events;  // ↳ Initialisiert events mit v.F.Reports[^1].Log.Events
            var a=Bed(0);var b=Bed(1);  // ↳ Initialisiert a mit Bed(0)
            Check(v.History(a)!.Hail==1&&v.History(b)!.Hail==1&&v.S.Downpour is {Hails:1,Struck:2}&&  // ↳ Prüft „Hagel trifft beide Freilandbeete“
                events.Contains("Hagelschlag · 2 bepflanzte Freilandbeete getroffen."),"Hagel trifft beide Freilandbeete");  // ↳ Sucht "Hagelschlag · 2 bepflanzte… in events
            var hailA=v.HailToll(a);var hailB=v.HailToll(b);var dryB=v.DryToll(b);  // ↳ Initialisiert hailA mit v.HailToll(a)
            Check(hailA==DownpourLedger.Toll(v.WetRule,1,true)&&hailA.Grade==-1&&hailB==hailA,"Einbuße weicher Kultur");  // ↳ Prüft „Einbuße weicher Kultur“
            int gradeA=v.Game.Grade(a),gradeB=v.Game.Grade(b),unitsA=v.Game.HarvestUnits(a),unitsB=v.Game.HarvestUnits(b);  // ↳ Legt gradeA, gradeB, unitsA, unitsB vom Typ int an
            v=Reload(v);  // ↳ Setzt v auf Reload(v)
            a=Bed(0);b=Bed(1);  // ↳ Setzt a auf Bed(0)
            Check(v.History(a)!.Hail==1&&v.Game.Grade(a)==gradeA&&v.Game.Grade(b)==gradeB&&v.Game.HarvestUnits(a)==unitsA,"Hagel nach dem Laden");  // ↳ Prüft „Hagel nach dem Laden“
            Check(v.SetWetRule(0).Ok&&v.HailToll(a)==(0,0),"Regel Aus");  // ↳ Prüft „Regel Aus“
            int calmA=v.Game.Grade(a),calmB=v.Game.Grade(b);  // ↳ Legt calmA, calmB vom Typ int an
            Check(v.Game.HarvestUnits(a)==unitsA&&v.Game.HarvestUnits(b)==unitsB,"Leicht kostet bei Salat keine Stück");  // ↳ Prüft „Leicht kostet bei Salat keine Stück“
            Check(gradeA==Math.Max(0,calmA-1),$"Gegossenes Beet verliert eine Güteklasse · {gradeA} statt {calmA}");  // ↳ Prüft gradeA==Math.Max(0,calmA-1)
            // Trockenheit und Hagel treffen dieselbe Ernte nur einmal.
            Check(dryB.Grade<0?gradeB==calmB:gradeB==Math.Max(0,calmB-1),$"Durstiges Beet · {gradeB} statt {calmB}, Trockenheit {dryB.Grade}");  // ↳ Prüft dryB.Grade<0?gradeB=…
            Check(v.SetWetRule(1).Ok&&v.Game.Grade(a)==gradeA,"Regel zurück");  // ↳ Prüft „Regel zurück“
            return $"Hagel am Tag {v.S.Downpour!.HailDay} (Startwert {seed}): Salat eine Güteklasse tiefer, "+  // ↳ Liefert $"Hagel am Tag {v.S.Downpour!.HailDay}…
                (dryB.Grade<0?"bei Durst nur einmal gezählt":"ohne Durst wie gegossen")+", unter Regel Aus ohne Einbuße";  // ↳ Vervollständigt den Rückgabewert von Damage
        }  // ↳ Ende von Schleife über new uint[]{1,263,9331,182971…
        Check(false,"Kein Startwert mit Hagelwarnung im ersten Sommer");  // ↳ Prüft „Kein Startwert mit Hagelwarnung im ersten Sommer“
        return "";  // ↳ Liefert ""
    }  // ↳ Ende von Damage

    // Ein Beet in einer ausgehobenen Mulde von 30 cm sammelt das Wasser der Umgebung und staut es eine Stufe früher als
    // dasselbe Beet ohne Erdarbeiten. Verglichen wird im selben Hof, nur das Gelände wird zum Vergleich weggenommen.
    // Die Senke liest der Kern aus dem Gelände: Sie steht nicht im Spielstand und gilt nach dem Laden unverändert.
    // Zwei Freilandbeete Kopfsalat wie bei Damage. Am Warntag spannt die Spielerin über eines ein Hagelnetz. Der Hagel
    // trifft nur das offene Beet, das Netz bleibt über Laden und Hageltag, Hofpost, Kette und Tagesbuch nennen es.
    static string Net()  // ↳ Definiert Net mit Rückgabetyp string
    {  // ↳ Beginn von Net
        foreach(uint seed in new uint[]{1,263,9331,182971,7,42,1001,77}){  // ↳ Verarbeitet jedes seed aus new uint[]{1,263,9331,182971,7,42,1001,77}
            var v=Valley.Create(seed);  // ↳ Initialisiert v mit Valley.Create(seed)
            v.F.Money=400;  // ↳ Setzt v.F.Money auf 400
            Check(v.HailNetOffer(1) is {Ok:false,Room:0}&&v.S.Downpour==null,"Ohne Freilandbeet kein Netz");  // ↳ Prüft „Ohne Freilandbeet kein Netz“
            while(v.F.Day<12){v.F.Forecast="cloud";Check(v.Finish().Ok,"Frühling");}  // ↳ Wiederholt den Block, solange v.F.Day<12
            List<Cell> cells=[];  // ↳ Initialisiert cells mit []
            for(int z=-12;z<=12&&cells.Count<2;z+=2)for(int x=-12;x<=12&&cells.Count<2;x+=2){  // ↳ Wiederholt den Schritt, solange z<=12&&cells.Count<2
                var c=new Cell(x,z);  // ↳ Initialisiert c mit ein neues Objekt vom Typ Cell
                if(c.Inside&&v.Order("hoe",c) is {Ok:true} r){Work(v,r);cells.Add(c);}  // ↳ Führt den Zweig aus, wenn c.Inside&&v.Order("hoe",c) is {Ok:true}…
            }  // ↳ Ende von Zählschleife
            Check(cells.Count==2,"Beete");  // ↳ Prüft „Beete“
            foreach(var c in cells){Work(v,v.Buy("lettuce"));Work(v,v.Order("sow",c,"lettuce"));}  // ↳ Verarbeitet jedes c aus cells
            Tile Bed(int i)=>v.F.Find(v.At(cells[i])!.Id)!;  // ↳ Definiert die lokale Funktion Bed
            bool found=false;  // ↳ Initialisiert found mit false
            for(int day=v.F.Day;day<=40&&!found;day++){  // ↳ Wiederholt den Schritt, solange day<=40&&!found
                v.F.Forecast="rain";  // ↳ Setzt v.F.Forecast auf "rain"
                found=v.HailAhead&&Bed(0).Crop!=""&&Bed(1).Crop!="";  // ↳ Setzt found auf v.HailAhead&&Bed(0).Crop!=""&&Bed(1).Crop!…
                if(!found)v.F.Forecast="sun";  // ↳ Setzt v.F.Forecast auf "sun", falls !found
                else break;  // ↳ Führt den Alternativzweig aus
                Check(v.Finish().Ok,"Sommertag");  // ↳ Prüft „Sommertag“
            }  // ↳ Ende von Zählschleife
            if(!found)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls !found
            Check(v.DownpourNotice() is {Text:var warn}&&warn.Contains("2 bepflanzte Freilandbeete stehen ohne Dach oder Netz",StringComparison.Ordinal),"Hofpost vor dem Netz");  // ↳ Prüft „Hofpost vor dem Netz“
            var offer=v.HailNetOffer(1);  // ↳ Initialisiert offer mit v.HailNetOffer(1)
            decimal money=v.F.Money;  // ↳ Initialisiert money mit v.F.Money
            Check(offer.Ok&&offer.Room==2&&offer.Cost==DownpourLedger.Fee&&offer.Sites.Count==1&&!v.HailNetOffer(3).Ok,"Angebot für ein Netz");  // ↳ Prüft „Angebot für ein Netz“
            Check(v.ConfirmHailNet(offer).Ok&&!v.ConfirmHailNet(offer).Ok,"Netz nur einmal gebucht");  // ↳ Prüft „Netz nur einmal gebucht“
            int covered=offer.Sites[0];  // ↳ Initialisiert covered mit offer.Sites[0]
            var bare=Bed(0).Id==covered?Bed(1):Bed(0);  // ↳ Initialisiert bare mit je nach Bed(0).Id==covered entweder Bed(1) oder Bed(0)
            Check(v.F.Money==money-DownpourLedger.Fee&&v.F.Log.Expense["Hagelnetz"]==DownpourLedger.Fee&&v.HailNetPaid==DownpourLedger.Fee&&  // ↳ Prüft „Netz gebucht“
                v.HailNetted(covered)&&!v.HailNetted(bare.Id)&&v.HailNetOffer(1).Room==1&&v.S.Downpour is {Days:0,Hails:0},"Netz gebucht");  // ↳ Ruft v.HailNetted mit covered auf
            Check(v.DownpourNotice() is {Text:var after}&&after.Contains("1 bepflanztes Freilandbeet steht ohne Dach oder Netz",StringComparison.Ordinal)&&  // ↳ Prüft „Hofpost und Kette nach dem Netz“
                v.Chain("downpour").Links.Single(l=>l.Key=="hail").Value.EndsWith("1 bepflanztes Freilandbeet ohne Dach oder Netz",StringComparison.Ordinal),"Hofpost und Kette nach dem Netz");  // ↳ Ruft EndsWith auf
            v=Reload(v);  // ↳ Setzt v auf Reload(v)
            Check(v.HailNetted(covered)&&v.HailNetPaid==DownpourLedger.Fee,"Netz nach dem Laden");  // ↳ Prüft „Netz nach dem Laden“
            Check(v.Finish().Ok&&v.HailToday,"Hageltag");  // ↳ Prüft „Hageltag“
            Check(v.Finish().Ok,"Nach dem Hagel");  // ↳ Prüft „Nach dem Hagel“
            var events=v.F.Reports[^1].Log.Events;  // ↳ Initialisiert events mit v.F.Reports[^1].Log.Events
            var netted=v.F.Find(covered)!;bare=v.F.Find(bare.Id)!;  // ↳ Initialisiert netted mit v.F.Find(covered)!
            Check(v.History(netted)!.Hail==0&&v.History(bare)!.Hail==1&&v.HailToll(netted)==(0,0)&&v.HailToll(bare).Grade==-1&&v.S.Downpour is {Hails:1,Struck:1}&&  // ↳ Prüft v.History(netted)!.Hail==0&&v…
                events.Contains("Hagelschlag · 1 bepflanztes Freilandbeet getroffen, 1 Beet unter Hagelnetz blieb heil."),  // ↳ Sucht "Hagelschlag · 1 bepflanztes… in events
                "Hagel trifft nur das offene Beet · "+string.Join(" / ",events.Where(e=>e.StartsWith("Hagel",StringComparison.Ordinal))));  // ↳ Übergibt "Hagel trifft nur das offene Beet · "…
            v=Reload(v);  // ↳ Setzt v auf Reload(v)
            Check(v.HailNetted(covered)&&v.SetWetRule(0).Ok&&v.HailNetOffer(1).Reason.StartsWith("Die Regel „Dauerregen“ ist aus",StringComparison.Ordinal),"Regel Aus");  // ↳ Prüft „Regel Aus“
            return $"Hagelnetz über 1 von 2 Salatbeeten für {Euro.Show(DownpourLedger.Fee)} (Startwert {seed}): Hagel trifft nur das offene Beet";  // ↳ Liefert $"Hagelnetz über 1 von 2 Salatbeeten für…
        }  // ↳ Ende von Schleife über new uint[]{1,263,9331,182971…
        Check(false,"Kein Startwert mit Hagelwarnung für das Netz");  // ↳ Prüft „Kein Startwert mit Hagelwarnung für das Netz“
        return "";  // ↳ Liefert ""
    }  // ↳ Ende von Net

    static string Sink()  // ↳ Definiert Sink mit Rückgabetyp string
    {  // ↳ Beginn von Sink
        Check(Valley.ShelfLife("radish")>WetLedger.Perishable,"Radieschen gelten als haltbar");  // ↳ Prüft „Radieschen gelten als haltbar“
        foreach(uint seed in new uint[]{1,263,9331,182971}){  // ↳ Verarbeitet jedes seed aus new uint[]{1,263,9331,182971}
            var v=Valley.Create(seed);  // ↳ Initialisiert v mit Valley.Create(seed)
            v.F.Money=400;  // ↳ Setzt v.F.Money auf 400
            while(v.F.Day<12){v.F.Forecast="cloud";Check(v.Finish().Ok,"Frühling");}  // ↳ Wiederholt den Block, solange v.F.Day<12
            Cell? pit=null;  // ↳ Initialisiert pit mit null
            for(int z=-12;z<=12&&pit==null;z+=2)for(int x=-12;x<=12&&pit==null;x+=2){  // ↳ Wiederholt den Schritt, solange z<=12&&pit==null
                var c=new Cell(x,z);var mid=c.Offset(1,1);  // ↳ Initialisiert c mit ein neues Objekt vom Typ Cell
                if(c.Inside&&ClimateGrid.GroundAt(v.S.Seed,mid)!=SoilKind.Ton&&v.FloraAt(mid).Compaction<=74&&  // ↳ Setzt pit auf c, falls c.Inside&&ClimateGrid.GroundAt(v.S.Seed…
                   v.Survey(new("lower",c,mid,Relief.Grade)).Ok)pit=c;  // ↳ Ruft v.Survey auf
            }  // ↳ Ende von Zählschleife
            if(pit is not {} at)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls pit is not {} at
            Work(v,v.OrderEarth(new("lower",at,at.Offset(1,1),Relief.Grade)));  // ↳ Ruft Work auf
            Work(v,v.Order("hoe",at));  // ↳ Ruft Work auf
            Work(v,v.Buy("radish"));Work(v,v.Order("sow",at,"radish"));  // ↳ Ruft Work auf
            var bed=v.F.Find(v.At(at)!.Id)!;  // ↳ Initialisiert bed mit v.F.Find(v.At(at)!.Id)!
            Check(bed.Crop=="radish"&&v.Climate.DryingReasons(at.Offset(1,1)).Contains("Senke"),"Beet in der Mulde, Feuchtekarte nennt die Senke");  // ↳ Prüft „Beet in der Mulde, Feuchtekarte nennt die Senke“
            int Flat(Func<bool> read,out bool seen)  // ↳ Definiert die lokale Funktion Flat
            {  // ↳ Beginn von Flat
                var relief=v.S.Terrain;v.S.Terrain=null;  // ↳ Initialisiert relief mit v.S.Terrain
                int hold=v.DrainageOf(bed);seen=read();  // ↳ Initialisiert hold mit v.DrainageOf(bed)
                v.S.Terrain=relief;  // ↳ Setzt v.S.Terrain auf relief
                return hold;  // ↳ Liefert hold
            }  // ↳ Ende von Flat
            int sunk=v.DrainageOf(bed),flat=Flat(()=>v.Sunken(bed),out bool flatSunk);  // ↳ Legt sunk, flat vom Typ int an
            Check(v.Sunken(bed)&&!flatSunk&&sunk==Math.Max(0,flat-1),$"Senke {sunk} statt {flat} Stufen");  // ↳ Prüft v.Sunken(bed)&&!flatSunk&&sunk=…
            // Ein Beet, das schon auf ebenem Boden bei nassen Tagen staut, zeigt keinen Unterschied.
            if(flat<1)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls flat<1
            // Regen bis zu der Stufe, die das Beet auf ebenem Boden gerade noch verträgt.
            for(int day=0;v.WetStage<flat;day++){  // ↳ Wiederholt den Schritt, solange v.WetStage<flat
                Check(day<6,"Nässe steigt");  // ↳ Prüft „Nässe steigt“
                v.F.Forecast="rain";Check(v.Finish().Ok,"Regentag");  // ↳ Setzt v.F.Forecast auf "rain"
            }  // ↳ Ende von Zählschleife
            Check(v.WetStage==flat&&v.Waterlogged(bed),"Mulde staut Wasser");  // ↳ Prüft „Mulde staut Wasser“
            Check(Flat(()=>v.Waterlogged(bed),out bool plainLogged)==flat&&!plainLogged,"Ebenes Beet staut bei dieser Stufe nicht");  // ↳ Prüft „Ebenes Beet staut bei dieser Stufe nicht“
            var flood=v.Chain("downpour").Links.Single(l=>l.Key=="flood");  // ↳ Initialisiert flood mit den eindeutigen Treffer aus v.Chain("downpour").Links
            Check(flood.Advice.Contains("Senke")&&v.Chain("wet").Links.Single(l=>l.Key=="roots").Cause.Contains("Senke"),"Ketten nennen die Senke");  // ↳ Prüft „Ketten nennen die Senke“
            int rot=v.History(bed)?.Rot??0;  // ↳ Initialisiert rot mit v.History(bed)?.Rot oder ersatzweise 0
            v.F.Forecast="rain";Check(v.Finish().Ok,"Nacht im Wasser");  // ↳ Setzt v.F.Forecast auf "rain"
            bed=v.F.Find(bed.Id)!;  // ↳ Setzt bed auf v.F.Find(bed.Id)!
            Check(v.History(bed)!.Rot==rot+1,$"Fäulnisnacht in der Mulde · {v.History(bed)!.Rot}");  // ↳ Prüft v.History(bed)!.Rot==rot+1
            v=Reload(v);  // ↳ Setzt v auf Reload(v)
            bed=v.F.Find(bed.Id)!;  // ↳ Setzt bed auf v.F.Find(bed.Id)!
            Check(v.Sunken(bed)&&v.DrainageOf(bed)==sunk&&v.Waterlogged(bed),"Senke nach dem Laden");  // ↳ Prüft „Senke nach dem Laden“
            Check(v.LayDrainage(1).Ok&&v.DrainageOf(bed)==Math.Min(3,sunk+2)&&!v.Waterlogged(bed),"Drainage gleicht die Senke aus");  // ↳ Prüft „Drainage gleicht die Senke aus“
            return $"Beet in einer Mulde von 30 cm auf {v.BedSoil(bed)} staut Wasser {Valley.ToleranceName(sunk)} statt {Valley.ToleranceName(flat)}, "+  // ↳ Liefert $"Beet in einer Mulde von 30 cm auf {v…
                $"mit Drainage {Valley.ToleranceName(Math.Min(3,sunk+2))} (Startwert {seed})";  // ↳ Vervollständigt den Rückgabewert von Sink
        }  // ↳ Ende von Schleife über new uint[]{1,263,9331…
        Check(false,"Kein Startwert mit freiem Platz für eine Mulde");  // ↳ Prüft „Kein Startwert mit freiem Platz für eine Mulde“
        return "";  // ↳ Liefert ""
    }  // ↳ Ende von Sink
}  // ↳ Ende von DownpourTests
