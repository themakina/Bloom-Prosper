using Bloom;  // ↳ Nutzt Euro, Ergebnisse und Begriffe des Kerns.
namespace Tal;  // ↳ Ordnet die Probe dem Tal zu.

// BP-093.01 · Streifzug ins Umland. Geprüft werden der Katalog der sechs Waren mit Käufern, Frist und Jahreszeiten, der
// Wanderweg am Südrand, ein Gang in den Talwald mit Speichern mitten im Streifzug und festen Funden, der zweite Gang am
// selben Tag, der Talbach mit Angel und Tageskarte über das Haushaltsbuch, die Waren aller vier Jahreszeiten samt
// Schonzeit der Forelle, Vorrat je Jahreszeit, volles Lager, Dämmerung, laufende Arbeit, abgewiesene Aufträge während des
// Streifzugs, ältere Spielstände ohne Umland und falsche Speicherteile. Alle Höfe entstehen aus Seed 263.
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
        return (v,sum,quote.Cost);  // ↳ Hof nach dem Gang, Menge und Preis.
    }  // ↳ Ende von Go

    public static void Run()  // ↳ Führt alle Proben aus und meldet das Ergebnis.
    {  // ↳ Beginn von Run
        refused=0;  // ↳ Zähler für die Ergebniszeile.
        // Katalog: sechs Waren mit Wochennachfrage, Käufern, Frist und Jahreszeiten. Keine braucht Beet oder Saat.
        foreach(var g in Outskirts.Goods){  // ↳ Jede Ware des Umlands.
            var good=Valley.Content.Goods[g.Key];  // ↳ Katalogeintrag.
            Check(good.Name==g.Name&&good.Base==g.Price&&good.WeeklyDemand&&good.Season.SequenceEqual(g.Seasons)&&Valley.Produce(g.Key)&&!Valley.Content.Crop(g.Key)&&  // ↳ Hofware ohne Beet.
                Valley.ShelfLife(g.Key)==g.Keep&&g.Buyers.All(b=>Valley.Content.Buyers[b].Wants.Contains(g.Key))&&g.Most>=g.Least&&good.Yield>g.Most,$"Katalog {g.Name}");  // ↳ Frist, Käufer und Chargengröße.
        }  // ↳ Ende von Schleife über Goods
        for(int s=0;s<4;s++)  // ↳ Jede Jahreszeit.
            Check(Outskirts.At(Outskirts.Forest,s).Count()==1&&Outskirts.At(Outskirts.Brook,s).Any(g=>g.Key=="barsch")&&  // ↳ Im Wald eine Ware, der Barsch immer.
                Outskirts.At(Outskirts.Brook,s).Any(g=>g.Key=="forelle")==(s<2),$"Jahreszeit {s}");  // ↳ Schonzeit der Forelle im Herbst und Winter.

        // Neuer Hof: Waren mit Preis und Lager, aber noch kein Abschnitt im Spielstand. Der Wanderweg liegt am Südrand.
        var v=Valley.Create(263);v.F.Money=200;  // ↳ Geld für Angel und Tageskarte.
        Check(v.S.Outskirts==null&&Outskirts.Goods.All(g=>v.F.Market.ContainsKey(g.Key)&&v.F.Bag.ContainsKey(g.Key)&&v.F.House.ContainsKey(g.Key)),"Neuer Hof ohne Umland im Spielstand");  // ↳ Leere Plätze.
        var trail=v.Trailhead();  // ↳ Wanderweg.
        Check(trail is {Z:-Cell.Half} t&&v.Map.Free(t)&&v.Map.Find(v.Home.Door,t)!=null,$"Wanderweg am Südrand · {trail}");  // ↳ Frei und erreichbar.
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
        Check(v.PreviewForay(Outskirts.Forest).Problem.StartsWith("Heute warst du schon",StringComparison.Ordinal),"Ein Gang je Ort und Tag");  // ↳ Morgen wieder.

        // Talbach: Angel kaufen, Tageskarte am Wasser bezahlen, höchstens drei Fische.
        Check(v.BuyRod().Ok,"Angel");  // ↳ Dieselbe Angel wie am Teich.
        var brook=v.PreviewForay(Outskirts.Brook);  // ↳ Angebot am Bach.
        Check(brook.Ok&&brook.Cost==Outskirts.Ticket&&brook.Finds=="Bachforelle, Flussbarsch"&&brook.Most<=Outskirts.DailyFish,$"Talbach im Frühling · {brook.Problem}");  // ↳ Beide Arten.
        decimal ticket=v.F.Log.Expense.GetValueOrDefault(Outskirts.Account);  // ↳ Konto vorher.
        (v,int fish,decimal paid)=Go(v,Outskirts.Brook,alone:true);  // ↳ Fang mit Tageskarte, auch am Bach kein zweiter Auftrag.
        Check(paid==Outskirts.Ticket&&fish<=Outskirts.DailyFish,"Tageskarte und Fanggrenze");  // ↳ Drei Fische höchstens.
        v=Reload(v);  // ↳ Spielstand nach zwei Gängen.
        Check(v.F.Log.Expense[Outskirts.Account]==ticket+Outskirts.Ticket&&v.S.Outskirts!.Trips==2,"Tageskarte im Haushaltsbuch");  // ↳ Laufender Aufwand.
        Check(fish>0&&v.HonourTracks().Single(t=>t.Track.Key=="fisch").Value==fish,$"Bachfische in der Wertung Fischerei · {fish}");  // ↳ Forelle und Barsch zählen wie Karpfen und Schleie.

        // Verkauf auf einer Kopie: Bärlauch und Fang gehen über den gewohnten Weg zum Dorfmarkt, die Kasse wächst um den
        // Handelspreis, die Chargen nehmen genau um die verkaufte Menge ab.
        var market=FarmFixtures.Reload(v);decimal earned=0;int sold=0;  // ↳ Kopie, damit die Gegenproben den Hof nach zwei Gängen sehen.
        foreach(var key in new[]{"baerlauch","forelle","barsch"}){  // ↳ Kräuter vom Wald, Fische vom Bach.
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
        var empty=FarmFixtures.Reload(full);empty.S.Outskirts!.Taken["baerlauch"]=Outskirts.Find("baerlauch")!.Stock;  // ↳ Vorrat der Jahreszeit erschöpft.
        Check(empty.PreviewForay(Outskirts.Forest).Problem.Contains("nichts mehr zu finden")&&empty.ForayFinds(Outskirts.Forest).Count==0,"Erschöpfter Vorrat");  // ↳ Erst die nächste Jahreszeit.

        // Jahreszeiten: Sommer, Herbst und Winter mit je einem Gang in den Wald. Im Herbst beißt keine Forelle mehr.
        var names=new List<string>{"Bärlauch"};int found=herbs;  // ↳ Waren und Mengen aller Gänge.
        foreach(int s in new[]{1,2,3}){  // ↳ Sommer, Herbst, Winter.
            Season(full,s);  // ↳ Echte Tageswechsel.
            var wild=Outskirts.At(Outskirts.Forest,s).Single();  // ↳ Ware der Jahreszeit.
            Check(full.WildLeft(wild)==wild.Stock&&full.PreviewForay(Outskirts.Forest).Finds==wild.Name,$"Talwald in Jahreszeit {s}");  // ↳ Neuer Vorrat, neue Ware.
            Check(full.PreviewForay(Outskirts.Brook).Finds==(s==1?"Bachforelle, Flussbarsch":"Flussbarsch"),$"Talbach in Jahreszeit {s}");  // ↳ Schonzeit der Forelle.
            (full,int units,_)=Go(full,Outskirts.Forest);found+=units;names.Add(wild.Name);full=Reload(full);  // ↳ Gang und Speicherstand.
        }  // ↳ Ende von Schleife über Jahreszeiten
        Check(full.S.Outskirts!.Found.Values.Sum()==found+fish&&full.S.Outskirts.Taken.Keys.All(k=>k=="schlehe"),"Vorrat beginnt je Jahreszeit neu");  // ↳ Nur der Winter zählt noch.

        // Ältere Spielstände: ein echter Hof aus 0.2.0.14 lädt ohne Abschnitt und erhält leere Preise und Lagerplätze.
        Check(FarmFixtures.Reload(Valley.Create(9)).S.Outskirts==null,"Hof ohne Umland lädt ohne Speicherteil");  // ↳ Feld entfällt.
        var old=ValleyStore.Decode(File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory,"Fixtures","Hof0214.bloomtal")));  // ↳ Echter Spielstand aus 0.2.0.14.
        Check(old.S.Outskirts==null&&Outskirts.Goods.All(g=>old.F.Market.ContainsKey(g.Key)&&old.F.Bag[g.Key].Sum()==0&&old.F.House[g.Key].Sum()==0)&&  // ↳ Leere Plätze ohne Bestand.
            FarmFixtures.Reload(old).F.Money==old.F.Money,"Älterer Spielstand erhält leere Plätze");  // ↳ Der Hof bleibt speicherbar.
        var register=ResourceRegister.Entries(Valley.Library,Valley.Content);  // ↳ Ressourcenregister des Spiels.
        Check(Outskirts.Goods.All(g=>register.Single(e=>e.Id=="ware."+g.Key) is var e&&e.Origins.Contains("Umland")&&e.Sinks.Contains("Abnehmer")&&e.Sinks.Contains("Markt"))&&  // ↳ Herkunft Umland, Absatz an Markt und Abnehmer.
            register.Single(e=>e.Id=="tier.forelle").Level>=5&&register.Single(e=>e.Id=="tier.barsch").Level>=5,"Ressourcenregister");  // ↳ Beide Wildfische haben eine spielbare Karte.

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

        Console.WriteLine($"OK UMLAND · 6 Waren mit Wochennachfrage, Käufern und eigener Frist · Wanderweg am Südrand {rim.X}/{rim.Z} · Talwald {herbs} × Bärlauch mit Speichern unterwegs, ein Gang je Ort und Tag · "+  // ↳ Meldet das Ergebnis.
            $"Talbach {fish} Fische mit Angel und Tageskarte {Euro.Show(Outskirts.Ticket)} im Haushaltsbuch und in der Wertung Fischerei · {sold} Stück für {Euro.Show(earned)} am Dorfmarkt · {string.Join(", ",names)} in vier Jahreszeiten, Forelle nur Frühling und Sommer · "+  // ↳ Verkauf und Jahreszeiten.
            $"volles Lager, Dämmerung, laufende Arbeit und erschöpfter Vorrat gesperrt · {refused} Aufträge während der Streifzüge abgewiesen, Spielstand speicherbar · "+  // ↳ Einzelbesuch wie am Teich.
            $"älterer Spielstand lädt · {spoiled} falsche Speicherteile abgelehnt");  // ↳ Grenzen und Speicherstand.
    }  // ↳ Ende von Run
}  // ↳ Ende von OutskirtsTests
