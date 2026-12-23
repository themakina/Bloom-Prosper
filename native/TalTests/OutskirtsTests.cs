using Bloom;  // ↳ Nutzt Euro, Ergebnisse und Begriffe des Kerns.
namespace Tal;  // ↳ Ordnet die Probe dem Tal zu.

// BP-093.01 · Streifzug ins Umland. Geprüft werden der Katalog der sechs Waren mit Käufern, Frist und Jahreszeiten, der
// Wanderweg am Nordrand, ein Gang in den Talwald mit Speichern mitten im Streifzug und festen Funden, der zweite Gang am
// selben Tag, der Talbach mit Angel und Tageskarte über das Haushaltsbuch und als Kosten auf dem Fang, die Waren aller vier Jahreszeiten samt
// Schonzeit der Forelle, Vorrat je Jahreszeit, volles Lager, Dämmerung, laufende Arbeit, abgewiesene Aufträge während des
// Streifzugs, ältere Spielstände ohne Umland und falsche Speicherteile. Alle Höfe entstehen aus Seed 263.
// BP-093.02 · Wildküche: Aus dem Fund jeder Jahreszeit entsteht in der eigenen Hofküche ein Glas. Geprüft werden Katalog,
// Ansatz mit Kosten und Zutat, Nächte am Herd, Abholung mit Frist, Verkauf mit Gegenkonto, Laden zwischen allen Schritten
// und ältere Spielstände, die nach einem Tag mit den neuen Gläsern speicherbar bleiben.
// BP-047.14 · Fischarten nach Jahreszeit, Tageszeit und Wetter: Katalog, Beißregeln, Tageszeit im Auftrag, Vorrang vor
// Forelle und Barsch, ein echter Fang jeder neuen Art, Wertung Fischarten und falsche Aufträge, siehe Fishes.
public static class OutskirtsTests  // ↳ Kurzlauf Tal.Tests --umland
{  // ↳ Beginn von OutskirtsTests
    static void Check(bool ok,string detail){if(!ok)throw new InvalidOperationException("Umland · "+detail);}  // ↳ Bricht mit der Kennung dieser Probe ab.
    static Valley Reload(Valley v)=>FarmFixtures.CheckedReload(v,Check);  // ↳ Vergleicht die Speicherbytes nach dem Laden.
    static void Drain(Valley v){  // ↳ Wartet, bis Gang und Heimweg erledigt sind.
        for(int i=0;v.Busy||v.Player.Next!=null;i++){Check(i<80000,"Gang endet nicht · "+v.Message);v.Advance(.05/Valley.ClockRate);}  // ↳ Jede Spielminute in zwanzig Schritten.
    }  // ↳ Ende von Drain
    static int Lots(Valley v,string k)=>v.S.Lots.Where(l=>l.K==k).Sum(l=>l.N);  // ↳ Menge einer Ware in den Chargen.
    // Spielt die Tage bis zur gewünschten Jahreszeit über echte Tageswechsel.
    static void Season(Valley v,int season){  // ↳ Höchstens ein Spieljahr.
        for(int i=0;i<200&&v.F.Season!=season;i++)Check(v.Finish().Ok,"Tagesabschluss");  // ↳ Schlafen bis zum nächsten Morgen.
        Check(v.F.Season==season,$"Jahreszeit {season} erreicht");  // ↳ Die Probe braucht die Jahreszeit.
    }  // ↳ Ende von Season
    static int refused;  // ↳ Abgewiesene Aufträge während der Streifzüge dieser Probe.
    // Namen der Arten im Angebot am Talbach. Jede muss in dieser Jahreszeit dort leben und zur Tageszeit des Auftrags beißen (BP-047.14).
    static string[] Kinds(ForayQuote quote,int season){  // ↳ quote ist das Angebot am Bach.
        var names=quote.Finds.Split(", ",StringSplitOptions.RemoveEmptyEntries);  // ↳ Namen in der Folge des Katalogs.
        Check(names.All(n=>Outskirts.At(Outskirts.Brook,season).Any(g=>g.Name==n)),"Arten am Talbach · "+quote.Finds);  // ↳ Nur Arten dieser Jahreszeit.
        return names;  // ↳ Für die Prüfung der einzelnen Arten.
    }  // ↳ Ende von Kinds
    // Während des Streifzugs nimmt die Hofperson keinen weiteren Auftrag an, wie beim Angeln am Teich. Jeder Versuch läuft
    // auf einer eigenen Kopie: Gehen, Ego-Schritt, Hacken, Brunnen, Gießfläche und jeder Handgriff des Weltmenüs an je
    // einem Ort jeder Art. Danach ist der Streifzug weiter der einzige Auftrag und der Stand bleibt speicherbar.
    static void Alone(Valley v,string when){  // ↳ when nennt den Abschnitt des Gangs in der Fehlermeldung.
        var bytes=ValleyStore.Encode(v);var door=v.Home.Door;  // ↳ Ein gemeinsamer Ausgangsstand für alle Kopien.
        var tries=new List<(string Name,Func<Valley,Result> Act)>{  // ↳ Befehle des Spiels wie bei Klick, Ego-Ansicht und Flächenwerkzeug.
            ("Gehen zur Haustür",c=>c.Order("walk",door)),("Ego-Schritt",c=>c.EgoStep(door.Offset(0,-2))),("Hacken",c=>c.Order("hoe",door.Offset(3,-5))),  // ↳ Laufweg und Beetarbeit.
            ("Wasser holen",c=>c.Order("fill",c.Well.Door)),("Gießfläche",c=>c.Area("water",door.Offset(0,-4),door.Offset(1,-4)))};  // ↳ Brunnen und Flächenauftrag.
        foreach(var site in v.S.Sites.GroupBy(x=>x.Kind).Select(g=>g.First()))  // ↳ Je Art ein Ort genügt, die Handgriffe hängen an der Art.
            foreach(var a in v.ActionsAt(site.Id))tries.Add(($"Handgriff {site.Kind}/{a.Key}",c=>c.Perform(site.Id,a.Key)));  // ↳ Alles, was das Weltmenü anbietet.
        foreach(var (name,act) in tries){  // ↳ Jeder Versuch für sich.
            var c=ValleyStore.Decode(bytes);var r=act(c);  // ↳ Frische Kopie, dann der Befehl.
            Check(!r.Ok&&c.Player.Jobs.Count==1&&c.Player.Jobs[0].Tool==Outskirts.Tool,$"{when} · {name} angenommen · {r.Message}");  // ↳ Abgewiesen, der Streifzug bleibt allein.
            try{ValleyStore.Decode(ValleyStore.Encode(c));}catch(InvalidDataException e){Check(false,$"{when} · {name} · {e.Message}");}  // ↳ Der Stand bleibt speicherbar.
            refused++;  // ↳ Ein abgewiesener Versuch mehr.
        }  // ↳ Ende der Versuche
    }  // ↳ Ende von Alone
    // Ein ganzer Gang: Vorschau, Start, Ankunft, Abrechnung, Heimweg. Prüft feste Funde, Geld, Chargen und Zähler.
    static (Valley V,int Units,decimal Paid) Go(Valley v,string place,bool alone=false){  // ↳ Liefert den geladenen Hof, die gefundene Menge und die gezahlte Tageskarte. alone prüft abgewiesene Aufträge.
        var quote=v.PreviewForay(place);Check(quote.Ok,$"{place} · {quote.Problem}");  // ↳ Der Gang ist möglich.
        var expected=v.ForayFinds(place);decimal money=v.F.Money;int trips=v.S.Outskirts?.Trips??0;  // ↳ Feste Funde vor dem Start.
        var before=expected.ToDictionary(f=>f.Good.Key,f=>Lots(v,f.Good.Key));  // ↳ Chargen vorher.
        int sum=expected.Sum(f=>f.N);  // ↳ Erwartete Menge.
        Check(sum>=quote.Least&&sum<=quote.Most,$"{place} · Fund {sum} in der Spanne {quote.Least} bis {quote.Most}");  // ↳ Die Vorschau verrät den Wurf nicht und liegt richtig.
        var started=v.Foray(quote);Check(started.Ok,started.Message);  // ↳ Start zum gezeigten Angebot.
        if(alone){v.Advance(1/Valley.ClockRate);Alone(v,"Auf dem Weg zum Wanderweg");}  // ↳ Schon auf dem Hinweg kein zweiter Auftrag.
        for(int i=0;!v.Roaming;i++){Check(i<40000,"Wanderweg nicht erreicht");v.Advance(.05/Valley.ClockRate);}  // ↳ Weg bis zum Wanderweg.
        v.Advance(5/Valley.ClockRate);Check(v.Roaming&&v.Player.Work>0,"Unterwegs im Umland");  // ↳ Fünf Spielminuten draußen.
        if(alone)Alone(v,"Unterwegs "+Outskirts.Place(place)!.There);  // ↳ Auch draußen bleibt der Streifzug der einzige Auftrag.
        v=Reload(v);Check(v.Roaming,"Nach dem Laden weiter unterwegs");  // ↳ Speichern mitten im Streifzug.
        Drain(v);  // ↳ Rückkehr und Heimweg.
        foreach(var (g,n,q) in expected)  // ↳ Jede erwartete Ware.
            Check(Lots(v,g.Key)==before[g.Key]+n&&v.S.Lots.Any(l=>l.K==g.Key&&l.N==n&&l.Q==q&&l.Until==l.Day+g.Keep-1),$"{g.Name} · {n} in Güte {q}");  // ↳ Genau die festen Funde mit eigener Frist.
        Check(v.F.Money==money-quote.Cost&&v.S.Outskirts is {} b&&b.Trips==trips+1&&b.Visited[place]==v.F.Day,$"{place} · Kasse und Zähler · {v.Message}");  // ↳ Nur die Tageskarte kostet.
        Check(v.F.Amount(expected.FirstOrDefault().Good?.Key??"baerlauch")>=0&&v.InHand==0&&v.S.Payload==null,"Heimweg mit Einlagerung");  // ↳ Die Ware liegt im Haus.
        foreach(var (g,_,_) in expected)Proven.Mark(ContentProof.Wild,g.Ref.StartsWith("tier.",StringComparison.Ordinal)?new[]{"ware."+g.Key,g.Ref}:new[]{"ware."+g.Key});  // ↳ Fund oder Fang samt Einlagern und Laden durchgespielt (BP-115.07).
        return (v,sum,quote.Cost);  // ↳ Hof nach dem Gang, Menge und Preis.
    }  // ↳ Ende von Go
    // Wildküche (BP-093.02): ein Glas aus dem Fund in der eigenen Küche, mit Ansatz, Nächten am Herd, Abholung, Frist und
    // Verkauf an einen Haushalt am Dorfmarkt. Reicht der Fund nicht für einen Ansatz derselben Güte, geht die Hofperson am
    // nächsten Tag noch einmal in den Wald. Liefert den Hof danach, den Namen des Glases und die zusätzlich gefundene Menge.
    static (Valley V,string Jar,int Extra) Cook(Valley v,int kitchen,string input){  // ↳ input ist der Fund aus Talwald, Talhang oder Talbach in dieser Jahreszeit.
        var dish=Outskirts.DishOf(input)!;int extra=0;  // ↳ Rezept zum Fund.
        int Best(Valley x)=>new[]{2,1,0}.OrderByDescending(q=>x.FreeIngredient(input,q)).First();  // ↳ Güte mit der größten freien Menge, bei Gleichstand die bessere.
        for(int day=0;v.FreeIngredient(input,Best(v))<dish.Count;day++){  // ↳ Zu wenig für einen Ansatz derselben Güte.
            Check(day<4,$"{dish.Name} · nach vier weiteren Gängen zu wenig {Outskirts.Find(input)!.Name}");  // ↳ Der Vorrat der Jahreszeit reicht für mehrere Gänge.
            Check(v.Finish().Ok,"Tagesabschluss vor dem nächsten Gang");  // ↳ Ein Gang je Ort und Tag.
            (v,int more,_)=Go(v,Outskirts.Find(input)!.Place);extra+=more;  // ↳ Noch ein Gang an denselben Ort.
        }  // ↳ Ende der weiteren Gänge
        int q=Best(v);var check=v.CheckCooking(kitchen,dish.Key,q);  // ↳ Dieselbe Prüfung wie im Küchenfenster.
        Check(check.Block==""&&check.Free>=dish.Count&&v.RecipeOpen(dish.Key),$"{dish.Name} · {check.Block}");  // ↳ Offenes Rezept ohne Küchenstufe.
        decimal cash=v.F.Money;int raw=Lots(v,input);var water=v.S.Water.Total;  // ↳ Kasse, Zutat und Wasser vor dem Ansatz.
        var cooking=v.Prepare(kitchen,dish.Key,q);Check(cooking.Ok,$"{dish.Name} ansetzen · {cooking.Message}");v=Reload(v);Drain(v);  // ↳ Auftrag, Laden unterwegs, Arbeit am Herd.
        Check(Lots(v,input)==raw-dish.Count&&v.F.Money==cash-dish.Cost&&v.S.Water.Total==water+Valley.PotWater,$"{dish.Name} · Zutat, Kosten und Wasser einmal gebucht");  // ↳ Wie Fond und Aspik.
        for(int i=0;i<dish.Nights;i++)Check(v.Finish().Ok,"Nacht am Herd");  // ↳ Die Nächte des Rezepts.
        v=Reload(v);var stove=v.Stove(kitchen)!;  // ↳ Laden vor der Abholung.
        int batch=stove.Batches.Single(id=>v.Pot(id)!.K==dish.Key);Check(v.Pot(batch)!.Left==0,$"{dish.Name} · fertig nach {dish.Nights} Nächten");  // ↳ Genau dieser Ansatz ist fertig.
        var fetched=v.FetchJar(kitchen,batch);Check(fetched.Ok,$"{dish.Name} abholen · {fetched.Message}");Drain(v);  // ↳ Abholung über den normalen Auftrag.
        var jar=v.S.Lots.Single(l=>l.K==dish.Key);  // ↳ Das fertige Glas im Lager.
        Check(jar.Q==q&&jar.N==1&&jar.Until+1-v.F.Day==dish.Keep&&Valley.ShelfLife(dish.Key)==dish.Keep,$"{dish.Name} · Güte {jar.Q} und Frist bis Tag {jar.Until}");  // ↳ Güte der Zutat, eigene Frist ab Fertigstellung.
        var offer=v.Offer(v.Market.Id,dish.Key,q,1);Check(offer!=null,$"{dish.Name} · kein Käufer am Dorfmarkt");  // ↳ Ein Haushalt kauft das Glas.
        decimal before=v.F.Money,wallet=v.S.People[offer!.Buyer].Wallet;  // ↳ Kasse und Gegenkonto vorher.
        var shipped=v.Ship(offer);Check(shipped.Ok,$"{dish.Name} verkaufen · {shipped.Message}");v=Reload(v);Drain(v);  // ↳ Übergabe nach dem Laden.
        Check(Lots(v,dish.Key)==0&&v.F.Money==before+offer.Price&&v.S.People[offer.Buyer].Wallet==wallet-offer.Price,$"{dish.Name} · {Euro.Show(offer.Price)} mit Gegenkonto");  // ↳ Geld genau einmal.
        Proven.Mark(ContentProof.Wild,"rezept."+dish.Key,"ware."+dish.Key);  // ↳ Rezept und Glas sind durchgespielt (BP-115.07).
        return (v,dish.Name,extra);  // ↳ Hof, Glas und zusätzlicher Fund.
    }  // ↳ Ende von Cook

    // BP-047.14 · Fünf neue Fischarten an Talbach und Auensee. Geprüft werden der Katalog mit Schonzeit, Preis, Käufer,
    // Tierkarte, Räucherware, Dorfschau und Weltmarkt, die Beißregeln für drei Tageszeiten und fünf Wetterlagen, die
    // Tageszeit am Wasser im Auftrag samt Speichern unterwegs, der Vorrang der Arten mit Beißzeit an jedem Tag eines Jahres,
    // je ein echter Fang jeder neuen Art über echte Tageswechsel, die Wertung Fischarten, die Abneigung des Marktstands und
    // falsche Aufträge im Spielstand. Einzeln mit `Tal.Tests --fischarten`.
    internal static void Fishes(){  // ↳ Auch Teil von Run, damit die Tierkarten der neuen Arten ihren Testnachweis erhalten.
        string[] fresh=["saibling","aesche","hecht","zander","wels"];  // ↳ Die neuen Arten in der Folge des Katalogs.
        foreach(var key in fresh){  // ↳ Katalog je Art.
            var g=Outskirts.Find(key)!;var good=Valley.Content.Goods[key];  // ↳ Angaben des Umlands und Katalogeintrag.
            Check(g.Place==Outskirts.Brook&&g.Bite!=""&&g.Least==0&&g.Most==1&&g.Stock>=1&&g.Seasons.Length is >=1 and <=3&&good.Base==g.Price&&  // ↳ Höchstens einer je Gang, mindestens eine Jahreszeit Schonzeit.
                good.Season.SequenceEqual(g.Seasons)&&g.Buyers.All(b=>Valley.Content.Buyers[b].Wants.Contains(key))&&Valley.Library.Cards.TryGetValue(g.Ref,out var card)&&card.Playable&&  // ↳ Käufer und spielbare Tierkarte.
                Smokery.Of(key) is {} smoked&&Valley.Content.Goods.ContainsKey(smoked.Key)&&ShowBook.ClassOf(key)?.Key=="tier"&&Outskirts.WorldGroup(key)=="fisch",$"Katalog {g.Name}");  // ↳ Räucherware, Dorfschau und Weltmarkt.
        }  // ↳ Ende der Arten.
        Check(Outskirts.Goods.Count(g=>g.Place==Outskirts.Brook)==7&&Fishery.Species.Length==2&&Outskirts.Goods.Where(g=>g.Place!=Outskirts.Brook).All(g=>g.Bite==""&&g.Odds==1),"Neun Fischarten, Wald und Hang ohne Beißzeit");  // ↳ Zwei im Teich, sieben am Bach.
        // Beißregeln: dieselbe Tabelle wie im Hinweis jeder Ware, für jede Tageszeit und jedes Wetter.
        int rules=0;  // ↳ Geprüfte Fälle.
        foreach(var key in fresh)foreach(int time in new[]{0,1,2})foreach(var sky in new[]{"sun","cloud","rain","mist","snow"}){  // ↳ 5 Arten × 3 Tageszeiten × 5 Wetterlagen.
            bool want=key switch{"saibling"=>time==1,"aesche"=>sky is "sun" or "cloud","hecht"=>time==0,"zander"=>time!=0||sky is "rain" or "mist",_=>time==2&&sky is "sun" or "cloud"};  // ↳ Erwartung aus der Beschreibung.
            Check(Outskirts.Bites(Outskirts.Find(key)!,time,sky)==want,$"Beißzeit {key} · {Outskirts.TimeName(time)} · {sky}");rules++;  // ↳ Regel und Beschreibung stimmen überein.
        }  // ↳ Ende der Regeln.
        Check(Outskirts.WaterTime(8*60+59)==1&&Outskirts.WaterTime(9*60)==0&&Outskirts.WaterTime(17*60+59)==0&&Outskirts.WaterTime(18*60)==2&&  // ↳ Grenzen um 9 und 18 Uhr.
            Outskirts.Goods.Where(g=>g.Bite=="").All(g=>Enumerable.Range(0,3).All(t=>Outskirts.Bites(g,t,"rain"))),"Grenzen der Tageszeit, Forelle und Barsch immer");  // ↳ Ältere Waren beißen wie bisher.

        // Tageszeit im Auftrag: morgens um 7 Uhr, mittags und kurz vor 18 Uhr. Der Auftrag trägt sie in Q, auch nach dem Laden.
        var v=Valley.Create(263);v.F.Money=600;Check(v.BuyRod().Ok,"Angel");  // ↳ Frühling, Tagesbeginn um 7 Uhr.
        var morning=v.PreviewForay(Outskirts.Brook);  // ↳ Ankunft am Wasser vor 9 Uhr.
        Check(morning.Ok&&morning.Order.Q==1&&v.ForayTime(Outskirts.Brook)==1&&Kinds(morning,0).Contains("Bachsaibling"),$"Morgens am Talbach · {morning.Finds} · {morning.Problem}");  // ↳ Der Saibling beißt morgens.
        var noon=FarmFixtures.Reload(v);noon.F.Minutes=12*60;var midday=noon.PreviewForay(Outskirts.Brook);  // ↳ Mittags.
        Check(midday.Ok&&midday.Order.Q==0&&!Kinds(midday,0).Contains("Bachsaibling"),$"Mittags am Talbach · {midday.Finds}");  // ↳ Kein Saibling am Tag.
        var eve=FarmFixtures.Reload(v);eve.F.Minutes=17*60+55;var evening=eve.PreviewForay(Outskirts.Brook);  // ↳ Ankunft nach 18 Uhr.
        Check(evening.Ok&&evening.Order.Q==2&&eve.ForayFinds(Outskirts.Brook).SequenceEqual(eve.ForayFinds(Outskirts.Brook,2)),$"Abends am Talbach · {evening.Finds} · {evening.Problem}");  // ↳ Vorschau und Auftrag rechnen gleich.
        var cast=eve.Foray(evening);Check(cast.Ok&&cast.Message.Contains("Abendfang"),"Abendfang · "+cast.Message);  // ↳ Die Meldung nennt die Tageszeit.
        for(int i=0;!eve.Roaming;i++){Check(i<40000,"Wanderweg nicht erreicht");eve.Advance(.05/Valley.ClockRate);}  // ↳ Weg zum Wanderweg.
        eve=Reload(eve);Check(eve.Roaming&&eve.Player.Jobs[0].Q==2,"Tageszeit nach dem Laden");  // ↳ Q reist mit dem Spielstand.
        int bad=0;var rim=v.Trailhead()!.Value;  // ↳ Falsche Aufträge im Spielstand.
        foreach(var (name,order) in new (string,TaskOrder)[]{("Tageszeit 3 am Talbach",new(Outskirts.Tool,rim,0,Outskirts.Brook,Q:3)),("Tageszeit im Talwald",new(Outskirts.Tool,rim,0,Outskirts.Forest,Q:1)),  // ↳ Außerhalb von 0 bis 2 und an einem Ort ohne Beißzeit.
            ("negative Tageszeit",new(Outskirts.Tool,rim,0,Outskirts.Brook,Q:-1))}){  // ↳ Unter null.
            var copy=FarmFixtures.Reload(v);copy.Player.Jobs.Add(order);bool refusedLoad=false;  // ↳ Frische Kopie mit falschem Auftrag.
            try{ValleyStore.Decode(ValleyStore.Encode(copy));}catch(InvalidDataException){refusedLoad=true;}  // ↳ Speichern oder Laden muss ablehnen.
            Check(refusedLoad,"Gegenprobe "+name);bad++;  // ↳ Die Prüfung erkennt den Fehler.
        }  // ↳ Ende der falschen Aufträge.
        var kept=FarmFixtures.Reload(v);kept.Player.Jobs.Add(new(Outskirts.Tool,rim,0,Outskirts.Brook,Q:2));  // ↳ Gültiger Abendauftrag zum Vergleich.
        Check(ValleyStore.Decode(ValleyStore.Encode(kept)).Player.Jobs.Single().Q==2,"Gültiger Abendauftrag lädt");  // ↳ Die Gegenproben prüfen nur die Fehler.

        // Ein Jahr am Bach: An jedem Tag zeigt jede Tageszeit erst die Arten mit Beißzeit und nie mehr als die Tageskarte.
        // Fehlt noch eine neue Art und beißt sie heute zu einer Tageszeit, geht die Hofperson dann angeln.
        var y=Valley.Create(263);y.F.Money=3000;Check(y.BuyRod().Ok,"Angel für das Jahr");  // ↳ Genug Geld für alle Tageskarten.
        var caught=new HashSet<string>();int trips=0,days=0,ordered=0,dryEvenings=0,welsDays=0;  // ↳ Zähler für die Ergebniszeile.
        for(;days<300&&caught.Count<fresh.Length;days++){  // ↳ Höchstens gut zwei Spieljahre.
            for(int t=0;t<3;t++){  // ↳ Alle drei Tageszeiten.
                var list=y.ForayFinds(Outskirts.Brook,t);  // ↳ Feste Funde zu dieser Tageszeit.
                Check(list.Sum(f=>f.N)<=y.FishLimit&&list.SkipWhile(f=>f.Good.Bite!="").All(f=>f.Good.Bite==""),$"Vorrang am Tag {y.F.Day} · {Outskirts.TimeName(t)}");ordered++;  // ↳ Erst die Arten mit Beißzeit, dann Forelle und Barsch.
            }  // ↳ Ende der Tageszeiten.
            if(y.F.Season==1&&y.F.Weather is "sun" or "cloud"){dryEvenings++;if(y.ForayFinds(Outskirts.Brook,2).Any(f=>f.Good.Key=="wels"))welsDays++;}  // ↳ Wie selten der Wels beißt.
            int pick=Array.FindIndex(new[]{1,0,2},t=>y.ForayFinds(Outskirts.Brook,t).Any(f=>fresh.Contains(f.Good.Key)&&!caught.Contains(f.Good.Key)));  // ↳ Erste Tageszeit mit einer fehlenden Art.
            if(pick>=0){  // ↳ Heute lohnt sich der Gang.
                int time=new[]{1,0,2}[pick];y.F.Minutes=time switch{1=>y.F.Minutes,0=>12*60,_=>17*60+55};  // ↳ Morgens gleich nach dem Aufstehen, mittags oder kurz vor 18 Uhr.
                Check(y.ForayTime(Outskirts.Brook)==time,$"Tageszeit des Gangs am Tag {y.F.Day}");  // ↳ Die Uhrzeit trifft die gewünschte Tageszeit.
                var expected=y.ForayFinds(Outskirts.Brook);  // ↳ Feste Funde des Gangs.
                (y,_,_)=Go(y,Outskirts.Brook);trips++;  // ↳ Echter Gang mit Speichern unterwegs, Einlagern und Testnachweis.
                foreach(var (g,_,_) in expected)if(fresh.Contains(g.Key))caught.Add(g.Key);  // ↳ Gefangene neue Arten, Forelle und Barsch zählen hier nicht.
            }  // ↳ Ende des Gangs.
            Check(y.Finish().Ok,"Tagesabschluss im Jahr am Bach");  // ↳ Echter Tageswechsel.
        }  // ↳ Ende des Jahres.
        Check(fresh.All(caught.Contains),$"Jede neue Art gefangen · fehlt {string.Join(", ",fresh.Where(k=>!caught.Contains(k)))} nach {days} Tagen und {trips} Gängen bis Tag {y.F.Day}");  // ↳ Kein Fisch bleibt nur Katalog.
        Check(welsDays>0&&welsDays<dryEvenings,$"Der Wels bleibt selten · {welsDays} von {dryEvenings} trockenen Sommerabenden");  // ↳ Er beißt, aber nicht an jedem passenden Abend.
        y=Reload(y);int kinds=Chronicle.FishKinds(y.F);  // ↳ Gefangene Arten in der Hofchronik.
        Check(kinds==Fishery.Species.Count(x=>y.F.Collection.GetValueOrDefault(x.Key)>0)+Outskirts.Goods.Count(g=>g.Place==Outskirts.Brook&&y.F.Collection.GetValueOrDefault(g.Key)>0)&&kinds>=fresh.Length&&  // ↳ Mindestens die fünf neuen Arten.
            y.HonourTracks().Single(t=>t.Track.Key=="fischarten").Value==kinds&&  // ↳ Die Wertung zählt dieselben Arten.
            HonourBook.ByTrack["fischarten"].All(d=>y.S.Chronicle!.Honours.Any(h=>h.Id==d.Id)==(kinds>=d.Need)),$"Wertung Fischarten · {kinds}");  // ↳ Genau die erreichten Stufen.
        Check(fresh.All(k=>y.Taste(5,k)==GiftTaste.Disliked),"Der Marktstand lehnt alle Fische als Geschenk ab");  // ↳ Wie Forelle und Barsch.
        Console.WriteLine($"OK FISCHARTEN · Bachsaibling, Äsche, Hecht, Zander und Wels an Talbach und Auensee mit Schonzeit, Preis, Käufer, Tierkarte, Räucherware, Dorfschau und Weltmarkt · "+  // ↳ Katalog.
            $"{rules} Beißregeln für drei Tageszeiten und fünf Wetterlagen · Tageszeit morgens, mittags und abends im Auftrag, nach dem Laden gleich, {bad} falsche Aufträge abgelehnt · "+  // ↳ Regeln und Spielstand.
            $"Arten mit Beißzeit vor Forelle und Barsch in {ordered} Fällen · jede neue Art in {trips} Gängen über {days} Tage gefangen, Wels an {welsDays} von {dryEvenings} trockenen Sommerabenden · "+  // ↳ Echte Fänge.
            $"Wertung Fischarten mit {kinds} Arten · Marktstand lehnt sie als Geschenk ab");  // ↳ Hofchronik und Freundschaft.
    }  // ↳ Ende von Fishes

    public static void Run()  // ↳ Führt alle Proben aus und meldet das Ergebnis.
    {  // ↳ Beginn von Run
        refused=0;  // ↳ Zähler für die Ergebniszeile.
        // Katalog: zehn Waren mit Wochennachfrage, Käufern, Frist und Jahreszeiten. Keine braucht Beet oder Saat.
        foreach(var g in Outskirts.Goods){  // ↳ Jede Ware des Umlands.
            var good=Valley.Content.Goods[g.Key];  // ↳ Katalogeintrag.
            Check(good.Name==g.Name&&good.Base==g.Price&&good.WeeklyDemand&&good.Season.SequenceEqual(g.Seasons)&&Valley.Produce(g.Key)&&!Valley.Content.Crop(g.Key)&&  // ↳ Hofware ohne Beet.
                Valley.ShelfLife(g.Key)==g.Keep&&g.Buyers.All(b=>Valley.Content.Buyers[b].Wants.Contains(g.Key))&&g.Most>=g.Least&&good.Yield>g.Most,$"Katalog {g.Name}");  // ↳ Frist, Käufer und Chargengröße.
        }  // ↳ Ende von Schleife über Goods
        foreach(var d in Outskirts.Dishes){  // ↳ Jedes Glas der Wildküche (BP-093.02).
            var good=Valley.Content.Goods[d.Key];var input=Outskirts.Find(d.Input)!;  // ↳ Katalogeintrag und Zutat.
            Check(Valley.Content.Recipe(d.Key)&&good.Name==d.Name&&good.Input==d.Input&&good.Ingredient==input.Name&&good.Count==d.Count&&good.Cost==d.Cost&&  // ↳ Ein Rezept wie Fond und Aspik.
                good.Nights==d.Nights&&good.Base==d.Price&&good.Yield==1&&good.Season.Length==0&&Valley.Produce(d.Key)&&Valley.ShelfLife(d.Key)==d.Keep&&  // ↳ Ein Glas je Ansatz, Frist ab Fertigstellung.
                Valley.Content.Buyers[d.Buyer].Wants.Contains(d.Key)&&d.Price>d.Count*input.Price+d.Cost&&input.Place is Outskirts.Forest or Outskirts.Hill or Outskirts.Brook&&  // ↳ Abnehmer im Dorf, das Glas lohnt sich, Zutat aus Wald, Hang oder Bach.
                Outskirts.DishOf(d.Input)==d&&!Outskirts.IsGood(d.Key)&&SkillBook.RecipeLock(d.Key)==null,$"Katalog {d.Name}");  // ↳ Genau ein Glas je Fund, ohne Küchenstufe.
        }  // ↳ Ende von Schleife über Dishes
        Check(Outskirts.Goods.Where(g=>g.Place==Outskirts.Forest).All(g=>Outskirts.DishOf(g.Key) is {} d&&Outskirts.At(Outskirts.Forest,g.Seasons[0]).Single()==g)&&  // ↳ Jede Jahreszeit hat ihr Glas.
            Outskirts.DishOf("forelle") is {Count:1,Buyer:"inn"}&&Outskirts.DishOf("barsch") is {Count:2,Buyer:"market"},"Ein Glas je Jahreszeit, je Fischart eines vom Bach");  // ↳ Forellencreme aus einer Forelle, saurer Barsch aus zwei Barschen.
        Check(Outskirts.Goods.Where(g=>g.Place==Outskirts.Hill).All(g=>Outskirts.DishOf(g.Key)!=null&&Outskirts.At(Outskirts.Hill,g.Seasons[0]).Single()==g)&&  // ↳ Hang: ein Glas je Jahreszeit.
            Outskirts.Places.Length==3&&Outskirts.Place(Outskirts.Hill) is {Minutes:60}&&Outskirts.WorldGroup("hagebutte")=="obst"&&Outskirts.WorldGroup("holunderbluete")=="gemuese","Talhang im Katalog");  // ↳ Dritter Ort und Gruppen im Weltmarkt (BP-093.04).
        for(int s=0;s<4;s++)  // ↳ Jede Jahreszeit.
            Check(Outskirts.At(Outskirts.Forest,s).Count()==1&&Outskirts.At(Outskirts.Hill,s).Count()==1&&Outskirts.At(Outskirts.Brook,s).Any(g=>g.Key=="barsch")&&  // ↳ Im Wald und am Hang je eine Ware, der Barsch immer.
                Outskirts.At(Outskirts.Brook,s).Any(g=>g.Key=="forelle")==(s<2),$"Jahreszeit {s}");  // ↳ Schonzeit der Forelle im Herbst und Winter.

        // Neuer Hof: Waren mit Preis und Lager, aber noch kein Abschnitt im Spielstand. Der Wanderweg liegt am Nordrand, Norden ist −Z.
        var v=Valley.Create(263);v.F.Money=400;  // ↳ Geld für Angel, Tageskarte und die Hofküche der Wildküche.
        Check(v.S.Outskirts==null&&Outskirts.Goods.Select(g=>g.Key).Concat(Outskirts.Dishes.Select(d=>d.Key)).All(k=>v.F.Market.ContainsKey(k)&&v.F.Bag.ContainsKey(k)&&v.F.House.ContainsKey(k)),"Neuer Hof ohne Umland im Spielstand");  // ↳ Leere Plätze für Funde und Gläser.
        var trail=v.Trailhead();  // ↳ Wanderweg.
        Check(trail is {Z:-Cell.Half} t&&v.Map.Free(t)&&v.Map.Find(v.Home.Door,t)!=null,$"Wanderweg am Nordrand · {trail}");  // ↳ Frei und erreichbar.
        Check(v.F.Season==0,"Der Hof beginnt im Frühling");  // ↳ Die folgenden Erwartungen setzen den Frühling voraus.
        var forest=v.PreviewForay(Outskirts.Forest);  // ↳ Angebot im Wald.
        Check(forest.Ok&&forest.Cost==0&&forest.Finds=="Bärlauch"&&forest.Least==3&&forest.Most==6&&forest.Order.Goal==trail,$"Talwald im Frühling · {forest.Problem}");  // ↳ Bärlauch, drei bis sechs Bund.
        Check(v.PreviewForay(Outskirts.Brook).Problem.Contains("Angel")&&v.PreviewForay("mond").Problem.StartsWith("Wähle",StringComparison.Ordinal),"Ohne Angel und unbekannter Ort");  // ↳ Sperrgründe.
        Check(v.PreviewForay(Outskirts.Forest)==forest&&v.S.Outskirts==null,"Vorschau ohne Wirkung");  // ↳ Gleiches Angebot, nichts gebucht.

        // Talwald: Gang mit Speichern mitten im Streifzug, danach ist der Wald für heute besucht.
        (v,int herbs,_)=Go(v,Outskirts.Forest,alone:true);  // ↳ Bärlauch im Frühling, dabei abgewiesene Aufträge auf dem Weg und im Wald.
        v=Reload(v);  // ↳ Spielstand mit Umland.
        Check(v.S.Outskirts is {Trips:1} book&&book.Taken["baerlauch"]==herbs&&book.Found["baerlauch"]==herbs&&v.F.Collection["baerlauch"]==herbs&&  // ↳ Zähler und Hofchronik.
            v.F.Log.Harvest["baerlauch"]==herbs,"Zähler nach dem Talwald");  // ↳ Tagesbericht.
        Check(AlbumTests.Recorded(v,"baerlauch",v.S.Lots.Where(l=>l.K=="baerlauch").Max(l=>l.Q),true),"Bärlauch im Sammelbuch");  // ↳ Der erste Fund zählt mit Tag und bester Güte (BP-090.05).
        Check(v.PreviewForay(Outskirts.Forest).Problem.StartsWith("Heute warst du schon",StringComparison.Ordinal),"Ein Gang je Ort und Tag");  // ↳ Morgen wieder.

        // Talbach: Angel kaufen, Tageskarte am Wasser bezahlen, höchstens drei Fische.
        Check(v.BuyRod().Ok,"Angel");  // ↳ Dieselbe Angel wie am Teich.
        var brook=v.PreviewForay(Outskirts.Brook);  // ↳ Angebot am Bach.
        Check(brook.Ok&&brook.Cost==Outskirts.Ticket&&Kinds(brook,0) is var spring&&spring.Contains("Bachforelle")&&spring.Contains("Flussbarsch")&&brook.Most<=Outskirts.DailyFish,$"Talbach im Frühling · {brook.Problem} · {brook.Finds}");  // ↳ Beide Arten, morgens dazu der Bachsaibling (BP-047.14).
        decimal ticket=v.F.Log.Expense.GetValueOrDefault(Outskirts.Account);  // ↳ Konto vorher.
        var stream=Outskirts.Goods.Where(g=>g.Place==Outskirts.Brook).Select(g=>g.Key).ToHashSet();int lotsBefore=v.S.Lots.Select(l=>l.Id).DefaultIfEmpty(0).Max();  // ↳ Fischarten des Bachs und letzte Charge vor dem Gang.
        (v,int fish,decimal paid)=Go(v,Outskirts.Brook,alone:true);  // ↳ Fang mit Tageskarte, auch am Bach kein zweiter Auftrag.
        Check(paid==Outskirts.Ticket&&fish<=Outskirts.DailyFish,"Tageskarte und Fanggrenze");  // ↳ Drei Fische höchstens.
        var brookLots=v.S.Lots.Where(l=>l.Id>lotsBefore&&stream.Contains(l.K)).ToArray();  // ↳ Die Chargen dieses Fangs.
        Check(brookLots.Sum(l=>l.N)==fish&&brookLots.Sum(v.CostOf)==Outskirts.Ticket&&v.Earnings(1).Running.All(x=>x.Name!=Outskirts.Account),  // ↳ Wie am Dorfsee trägt der Fang die Karte (BP-093.01, BP-071.01).
            $"Tageskarte liegt auf dem Fang · {string.Join(", ",brookLots.Select(l=>$"{l.N} × {l.K} {Euro.Show(v.CostOf(l))}"))}");  // ↳ Bis zum 23.12. lief sie als Aufwand des Tages, die Fische kosteten nichts.
        v=Reload(v);  // ↳ Spielstand nach zwei Gängen.
        Check(v.F.Log.Expense[Outskirts.Account]==ticket+Outskirts.Ticket&&v.S.Outskirts!.Trips==2,"Tageskarte im Haushaltsbuch");  // ↳ Laufender Aufwand.
        Check(fish>0&&v.HonourTracks().Single(t=>t.Track.Key=="fisch").Value==fish,$"Bachfische in der Wertung Fischerei · {fish}");  // ↳ Forelle und Barsch zählen wie Karpfen und Schleie.

        // Talhang (BP-093.04): Löwenzahn im Frühling, ohne Kosten, am selben Tag nach Wald und Bach.
        var hill=v.PreviewForay(Outskirts.Hill);  // ↳ Angebot am Hang.
        Check(hill.Ok&&hill.Cost==0&&hill.Finds=="Löwenzahn"&&hill.Least==3&&hill.Most==5,$"Talhang im Frühling · {hill.Problem}");  // ↳ Drei bis fünf Bund.
        (v,int leaves,_)=Go(v,Outskirts.Hill,alone:true);  // ↳ Auch am Hang kein zweiter Auftrag.
        v=Reload(v);  // ↳ Spielstand nach drei Gängen.
        Check(v.S.Outskirts!.Trips==3&&v.S.Outskirts.Visited.Count==3&&v.PreviewForay(Outskirts.Hill).Problem.StartsWith("Heute warst du schon am Talhang",StringComparison.Ordinal),"Drei Orte an einem Tag");  // ↳ Je Ort ein Gang.

        // Verkauf auf einer Kopie: Bärlauch und Fang gehen über den gewohnten Weg zum Dorfmarkt, die Kasse wächst um den
        // Handelspreis, die Chargen nehmen genau um die verkaufte Menge ab.
        var market=FarmFixtures.Reload(v);decimal earned=0;int sold=0;  // ↳ Kopie, damit die Gegenproben den Hof nach zwei Gängen sehen.
        foreach(var key in new[]{"baerlauch","forelle","barsch","loewenzahn"}){  // ↳ Kräuter vom Wald, Fische vom Bach, Löwenzahn vom Hang.
            if(market.S.Lots.Find(l=>l.K==key) is not {} lot)continue;  // ↳ Heute nicht gefangen.
            int units=Lots(market,key);decimal cash=market.F.Money;Trade? deal=null;  // ↳ Bestand und Kasse vorher.
            for(int n=Math.Min(lot.N,6);n>0&&deal==null;n--)deal=market.Offer(market.Market.Id,key,lot.Q,n);  // ↳ Größte Portion, die ein Haushalt bezahlt.
            if(deal==null)continue;  // ↳ Heute kein Käufer für diese Ware.
            var shipped=market.Ship(deal);Check(shipped.Ok,$"Verkauf {key} · {shipped.Message}");Drain(market);  // ↳ Weg zum Markt und zurück.
            Check(Lots(market,key)==units-deal.Units&&market.F.Money==cash+deal.Price,$"Verkauf {key} · {deal.Units} für {Euro.Show(deal.Price)}");  // ↳ Ware und Geld genau einmal.
            earned+=deal.Price;sold+=deal.Units;  // ↳ Summe für die Meldung.
        }  // ↳ Ende von Schleife
        Check(sold>0&&earned>0,"Ware aus dem Umland am Dorfmarkt verkauft");  // ↳ Mindestens eine Ware findet einen Käufer.

        // Sperrgründe auf Kopien: volles Lager, Dämmerung, laufende Arbeit, erschöpfter Vorrat.
        var full=FarmFixtures.Reload(v);full.Finish();  // ↳ Nächster Morgen, beide Orte wieder offen.
        var fresh=full.PreviewForay(Outskirts.Forest);Check(fresh.Ok,"Nächster Morgen · "+fresh.Problem);  // ↳ Wieder möglich.
        var crowded=FarmFixtures.Reload(full);FarmFixtures.Stock(crowded,"apple",crowded.Capacity-crowded.Stock-2);  // ↳ Nur noch zwei Plätze.
        Check(crowded.PreviewForay(Outskirts.Forest).Problem.Contains("Plätze für die Funde"),"Volles Lager");  // ↳ Platz für den größten Fund nötig.
        var late=FarmFixtures.Reload(full);late.F.Minutes=20*60;  // ↳ 20 Uhr.
        Check(late.PreviewForay(Outskirts.Forest).Problem.Contains("Dämmerung"),"Dämmerung");  // ↳ Zurück bis 21 Uhr.
        var busy=FarmFixtures.Reload(full);Check(busy.Order("walk",busy.Home.Door.Offset(0,-2)).Ok,"Laufweg");  // ↳ Ein Gang ist schon vorgemerkt.
        Check(busy.PreviewForay(Outskirts.Forest).Problem.StartsWith("Beende",StringComparison.Ordinal),"Laufende Arbeit");  // ↳ Der Streifzug ist ein eigener Gang.
        var empty=FarmFixtures.Reload(full);empty.S.Outskirts!.Taken["baerlauch"]=Outskirts.Find("baerlauch")!.Stock;empty.S.Outskirts.Taken["loewenzahn"]=Outskirts.Find("loewenzahn")!.Stock;  // ↳ Vorrat der Jahreszeit erschöpft.
        Check(empty.PreviewForay(Outskirts.Forest).Problem.StartsWith("Im Talwald ist in dieser Jahreszeit nichts mehr zu finden",StringComparison.Ordinal)&&empty.ForayFinds(Outskirts.Forest).Count==0&&  // ↳ Erst die nächste Jahreszeit.
            empty.PreviewForay(Outskirts.Hill).Problem.StartsWith("Am Talhang ist in dieser Jahreszeit nichts mehr zu finden",StringComparison.Ordinal),"Erschöpfter Vorrat");  // ↳ Satzanfang je Ort.

        // Wildküche: eigene Einkochküche am Hof, dann Bärlauchpesto aus dem gestrigen Bärlauch (drei Tage frisch).
        var site=new Cell(4,1);var built=full.Build("kitchen",site);Check(built.Ok,"Einkochküche · "+built.Message);int kitchen=full.At(site)!.Id;  // ↳ Dieselbe Stelle wie in den Küchenproben.
        var jars=new List<string>();  // ↳ Gläser in der Reihenfolge der Jahreszeiten.
        (full,string pesto,int more)=Cook(full,kitchen,"baerlauch");jars.Add(pesto);  // ↳ Frühling.
        (full,string honey,int moreLeaves)=Cook(full,kitchen,"loewenzahn");jars.Add(honey);  // ↳ Frühling am Hang, nach Bedarf mit einem weiteren Gang (BP-093.04).

        // Jahreszeiten: Sommer, Herbst und Winter mit je einem Gang in den Wald und an den Hang und den Gläsern daraus. Im Herbst beißt keine Forelle mehr.
        // Vom Bach kommt im Sommer Forellencreme und im Herbst saurer Barsch. Fehlt der Fang, geht Cook am nächsten Morgen angeln.
        var names=new List<string>{"Bärlauch","Löwenzahn"};int found=herbs+more+leaves+moreLeaves;  // ↳ Waren und Mengen aller Gänge.
        foreach(int s in new[]{1,2,3}){  // ↳ Sommer, Herbst, Winter.
            Season(full,s);  // ↳ Echte Tageswechsel.
            var wild=Outskirts.At(Outskirts.Forest,s).Single();  // ↳ Ware der Jahreszeit.
            Check(full.WildLeft(wild)==wild.Stock&&full.PreviewForay(Outskirts.Forest).Finds==wild.Name,$"Talwald in Jahreszeit {s}");  // ↳ Neuer Vorrat, neue Ware.
            var kinds=Kinds(full.PreviewForay(Outskirts.Brook),s);  // ↳ Arten am Bach zu dieser Tageszeit.
            Check(kinds.Contains("Flussbarsch")&&kinds.Contains("Bachforelle")==(s==1),$"Talbach in Jahreszeit {s} · {string.Join(", ",kinds)}");  // ↳ Schonzeit der Forelle, der Barsch immer.
            if(s==3){  // ↳ Im Winter beißt der Barsch an manchen Tagen gar nicht.
                var cold=FarmFixtures.Reload(full);  // ↳ Kopie für die Suche nach einem Tag ohne Fang.
                for(int d=0;d<13&&cold.ForayFinds(Outskirts.Brook).Count>0;d++)Check(cold.Finish().Ok,"Wintertag");  // ↳ Feste Würfe aus Startwert und Tag.
                Check(cold.F.Season==3&&cold.ForayFinds(Outskirts.Brook).Count==0,"Wintertag ohne Fang am Talbach");  // ↳ Ein Drittel der Wintertage bleibt ohne Barsch.
                (cold,int none,decimal fee)=Go(cold,Outskirts.Brook);  // ↳ Gang mit Tageskarte, aber ohne Fisch.
                Check(none==0&&fee==Outskirts.Ticket&&cold.Earnings(1).Running.Contains(new AmountLine(Outskirts.Account,Outskirts.Ticket)),"Ohne Fang bleibt die Tageskarte Aufwand des Tages");  // ↳ Keine Charge trägt sie (BP-093.01).
            }  // ↳ Ende des Wintertags ohne Fang
            (full,int units,_)=Go(full,Outskirts.Forest);found+=units;names.Add(wild.Name);full=Reload(full);  // ↳ Gang und Speicherstand.
            (full,string jar,int extra)=Cook(full,kitchen,wild.Key);found+=extra;jars.Add(jar);  // ↳ Das Glas dieser Jahreszeit.
            var slope=Outskirts.At(Outskirts.Hill,s).Single();  // ↳ Ware des Hangs in dieser Jahreszeit (BP-093.04).
            Check(full.PreviewForay(Outskirts.Hill).Finds==slope.Name,$"Talhang in Jahreszeit {s}");  // ↳ Neue Ware am Hang.
            (full,int picked,_)=Go(full,Outskirts.Hill);found+=picked;names.Add(slope.Name);full=Reload(full);  // ↳ Gang an den Hang.
            (full,string hillJar,int hillExtra)=Cook(full,kitchen,slope.Key);found+=hillExtra;jars.Add(hillJar);  // ↳ Sirup, Gelee oder Mark vom Hang.
            if(s is 1 or 2){(full,string fishJar,int caught)=Cook(full,kitchen,s==1?"forelle":"barsch");found+=caught;jars.Add(fishJar);}  // ↳ Glas vom Bach mit Angel und Tageskarte je Gang.
        }  // ↳ Ende von Schleife über Jahreszeiten
        Check(full.S.Outskirts!.Found.Values.Sum()==found+fish&&full.S.Outskirts.Taken.Keys.All(k=>k is "schlehe" or "hagebutte"),"Vorrat beginnt je Jahreszeit neu");  // ↳ Nur der Winter zählt noch.

        // Ältere Spielstände: ein echter Hof aus 0.2.0.14 lädt ohne Abschnitt und erhält leere Preise und Lagerplätze.
        Check(FarmFixtures.Reload(Valley.Create(9)).S.Outskirts==null,"Hof ohne Umland lädt ohne Speicherteil");  // ↳ Feld entfällt.
        var old=ValleyStore.Decode(File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory,"Fixtures","Hof0214.bloomtal")));  // ↳ Echter Spielstand aus 0.2.0.14.
        Check(old.S.Outskirts==null&&Outskirts.Goods.All(g=>old.F.Market.ContainsKey(g.Key)&&old.F.Bag[g.Key].Sum()==0&&old.F.House[g.Key].Sum()==0)&&  // ↳ Leere Plätze ohne Bestand.
            FarmFixtures.Reload(old).F.Money==old.F.Money,"Älterer Spielstand erhält leere Plätze");  // ↳ Der Hof bleibt speicherbar.
        var aged=FarmFixtures.Reload(old);Drain(aged);  // ↳ Derselbe alte Hof einen Tag weiter, nach dem angefangenen Schritt der Figur.
        Check(Outskirts.Dishes.All(d=>aged.F.Market.ContainsKey(d.Key)&&aged.F.House[d.Key].Sum()==0)&&aged.Finish().Ok&&  // ↳ Leere Plätze für die Gläser, ein Tagesabschluss.
            FarmFixtures.Reload(aged).F.Reports[^1].Delta.Keys.Count(Outskirts.IsDish)==Outskirts.Dishes.Length,"Älterer Spielstand mit Tagespreisen der Gläser");  // ↳ Frühere Tage ohne Preis bleiben gültig.
        var register=ResourceRegister.Entries(Valley.Library,Valley.Content);  // ↳ Ressourcenregister des Spiels.
        Check(Outskirts.Goods.All(g=>register.Single(e=>e.Id=="ware."+g.Key) is var e&&e.Origins.Contains("Umland")&&e.Sinks.Contains("Abnehmer")&&e.Sinks.Contains("Markt"))&&  // ↳ Herkunft Umland, Absatz an Markt und Abnehmer.
            register.Single(e=>e.Id=="tier.forelle").Level>=5&&register.Single(e=>e.Id=="tier.barsch").Level>=5,"Ressourcenregister");  // ↳ Beide Wildfische haben eine spielbare Karte.
        Check(Outskirts.Dishes.All(d=>register.Single(e=>e.Id=="ware."+d.Key) is var e&&e.Origins.Contains("Hofküche")&&e.Sinks.Contains("Abnehmer")&&e.Sinks.Contains("Markt")&&  // ↳ Glas aus der Hofküche mit Absatz.
            register.Single(x=>x.Id=="ware."+d.Input).Sinks.Contains("Verarbeitung")),"Ressourcenregister der Wildküche");  // ↳ Der Fund hat jetzt eine Verarbeitung.

        // Gegenproben: falsche Speicherteile werden beim Laden abgelehnt.
        int spoiled=0;var rim=trail!.Value;  // ↳ Zählt abgelehnte Fälle.
        foreach(var (name,spoil) in new (string,Action<Valley>)[]{  // ↳ Je ein falscher Wert.
            ("Vorrat über der Grenze",x=>{x.S.Outskirts!.Taken["schlehe"]=99;x.S.Outskirts.Found["schlehe"]=99;}),("Fund ohne Hofchronik",x=>x.S.Outskirts!.Found["schlehe"]=x.F.Collection["schlehe"]+1),  // ↳ Zähler.
            ("Besuch in der Zukunft",x=>x.S.Outskirts!.Visited[Outskirts.Forest]=x.F.Day+1),("unbekannter Ort",x=>x.S.Outskirts!.Visited["mond"]=x.F.Day),  // ↳ Besuchstage.
            ("unbekannte Ware",x=>x.S.Outskirts!.Found["gold"]=1),("zu viele Gänge",x=>x.S.Outskirts!.Trips=9999),("erster Gang in der Zukunft",x=>x.S.Outskirts!.Since=x.F.Day+1),  // ↳ Grenzen.
            ("Streifzug ohne Randfeld",x=>x.Player.Jobs.Add(new(Outskirts.Tool,new(0,0),0,Outskirts.Forest))),  // ↳ Nur am Rand.
            ("Streifzug an unbekannten Ort",x=>x.Player.Jobs.Add(new(Outskirts.Tool,rim,0,"mond"))),("Streifzug mit Menge",x=>x.Player.Jobs.Add(new(Outskirts.Tool,rim,0,Outskirts.Forest,Units:3))),  // ↳ Form des Auftrags.
            ("Streifzug neben anderer Arbeit",x=>{x.Player.Jobs.Add(new(Outskirts.Tool,rim,0,Outskirts.Forest));x.Player.Jobs.Add(new("walk",x.Home.Door));})}){  // ↳ Nur allein.
            var copy=FarmFixtures.Reload(full);  // ↳ Eine unabhängige Kopie.
            spoil(copy);  // ↳ Verdirbt den Speicherteil.
            bool refused=false;  // ↳ Ob das Laden scheitert.
            try{ValleyStore.Decode(ValleyStore.Encode(copy));}catch(InvalidDataException){refused=true;}  // ↳ Speichern oder Laden muss ablehnen.
            Check(refused,"Gegenprobe "+name);  // ↳ Die Prüfung erkennt den Fehler.
            spoiled++;  // ↳ Ein Fall mehr.
        }  // ↳ Ende der Gegenproben
        var valid=FarmFixtures.Reload(full);valid.Player.Jobs.Add(new(Outskirts.Tool,rim,0,Outskirts.Forest));  // ↳ Gültiger Auftrag zum Vergleich.
        Check(ValleyStore.Decode(ValleyStore.Encode(valid)).Player.Jobs.Count==1,"Gültiger Streifzug lädt");  // ↳ Die Gegenprobe prüft nur die Fehler.

        Console.WriteLine($"OK UMLAND · {Outskirts.Goods.Length} Waren mit Wochennachfrage, Käufern und eigener Frist · Wanderweg am Nordrand {rim.X}/{rim.Z} · Talwald {herbs} × Bärlauch mit Speichern unterwegs, ein Gang je Ort und Tag · "+  // ↳ Meldet das Ergebnis.
            $"Talbach {fish} Fische mit Angel und Tageskarte {Euro.Show(Outskirts.Ticket)} im Haushaltsbuch, die Karte als Kosten auf dem Fang, an einem Wintertag ohne Fang als Aufwand des Tages, in der Wertung Fischerei · Talhang {leaves} × Löwenzahn · {sold} Stück für {Euro.Show(earned)} am Dorfmarkt · {string.Join(", ",names)} in vier Jahreszeiten, Forelle nur Frühling und Sommer · "+  // ↳ Verkauf und Jahreszeiten.
            $"volles Lager, Dämmerung, laufende Arbeit und erschöpfter Vorrat gesperrt · {refused} Aufträge während der Streifzüge abgewiesen, Spielstand speicherbar · "+  // ↳ Einzelbesuch wie am Teich.
            $"älterer Spielstand lädt · {spoiled} falsche Speicherteile abgelehnt");  // ↳ Grenzen und Speicherstand.
        Console.WriteLine($"OK WILDKÜCHE · {string.Join(", ",jars)} aus den Funden der vier Jahreszeiten in der eigenen Hofküche angesetzt, abgeholt und am Dorfmarkt verkauft · "+  // ↳ Meldet die Wildküche (BP-093.02).
            "Zutat, Kosten, Wasser und Frist je Glas, Laden zwischen allen Schritten · älterer Spielstand bleibt mit den Tagespreisen der Gläser speicherbar");  // ↳ Buchung und Speicherstand.
        Fishes();  // ↳ Neue Fischarten (BP-047.14), auch für die Testnachweise ihrer Tierkarten.
        Console.WriteLine($"OK TESTNACHWEIS UMLAND · {Proven.Settle(ContentProof.Wild)} Katalogkarten mit Fund, Fang, Küche und Verkauf");  // ↳ Vergleicht Nachweis und Durchlauf (BP-115.07).
    }  // ↳ Ende von Run
}  // ↳ Ende von OutskirtsTests
