using Bloom;  // ↳ Nutzt Ergebnisse und Begriffe des Kerns.
namespace Tal;  // ↳ Ordnet die Probe dem Tal zu.

// BP-012.03 · Nachbardörfer und Kleinstadt. Geprüft werden der Katalog der Dorfarten und Läden, die feste Erzeugung je
// Startwert mit Abständen, nur in leeren Gebieten und genau einer Kleinstadt, dann ein ganzer Handelsgang: Sperrgründe,
// gebundene Ware unterwegs, Speichern mitten im Gang, die Buchung über den gemeinsamen Verkaufsweg ohne Talmarkt, Beleg,
// Buch, ein Gang je Ort und Tag, die Nachwirkung am nächsten Tag, Abbruch, Markttag, die Stadt und falsche Speicherteile.
// Die Höfe entstehen aus Seed 263 wie in den Proben der Landkarte.
public static class TownTests  // ↳ Kurzlauf Tal.Tests --doerfer
{  // ↳ Beginn von TownTests
    static void Check(bool ok,string detail){if(!ok)throw new InvalidOperationException("Nachbardörfer · "+detail);}  // ↳ Bricht mit der Kennung dieser Probe ab.
    static Valley Reload(Valley v)=>FarmFixtures.CheckedReload(v,Check);  // ↳ Vergleicht die Speicherbytes nach dem Laden.
    static void Drain(Valley v){  // ↳ Wartet, bis Gang und Heimweg erledigt sind.
        for(int i=0;v.Busy||v.Player.Next!=null;i++){Check(i<400000,"Gang endet nicht · "+v.Message);v.Advance((v.Roaming?1:.05)/Valley.ClockRate);}  // ↳ Unterwegs ganze Spielminuten, am Hof feine Schritte.
    }  // ↳ Ende von Drain
    static int Units(Valley v,string k)=>v.S.Lots.Where(l=>l.K==k).Sum(l=>l.N);  // ↳ Menge einer Ware in den Chargen.
    // Gültige Vorratschargen der mittleren Güte im Haus, wie in der Probe gegen Preismanipulation.
    internal static void Stock(Valley v,string k,int n){  // ↳ Eigene Kennungen und Fristen.
        var good=Valley.Content.Goods[k];int most=Valley.Content.Crop(k)?Planting.For(good,1).Yield+Valley.YieldRoom(k):Math.Max(1,good.Yield);  // ↳ Größte zulässige Charge.
        v.F.House[k][1]+=Math.Max(0,n);  // ↳ Hausbestand.
        for(;n>0;n-=most)v.S.Lots.Add(new(v.F.Next++,k,1,Math.Min(most,n),v.F.Day,v.F.Day+Valley.ShelfLife(k)-1));  // ↳ Teilchargen.
    }  // ↳ Ende von Stock
    // Erkundet den Weg bis zum Ort und das Gebiet des Orts selbst, heute.
    internal static void Explore(Valley v,Tract t){  // ↳ Buch wie nach echten Gängen.
        if(!v.Reachable(t))TractTests.Chain(v,t);  // ↳ Weg bis davor.
        var book=v.S.Survey??=new(){Since=v.F.Day,Term=v.F.Calendar/Math.Max(1,v.F.Options.Length)};  // ↳ Buch anlegen, falls der Ort schon am Rand liegt.
        if(book.Explored.TryAdd(t.Id,v.F.Day)){book.Visited[t.Id]=v.F.Day;book.Trips++;}  // ↳ Der Ort selbst.
    }  // ↳ Ende von Explore
    // Während des Handelsgangs nimmt die Hofperson keinen weiteren Auftrag an.
    static int refused;  // ↳ Abgewiesene Aufträge.
    static void Alone(Valley v,string when){  // ↳ Jeder Versuch auf einer eigenen Kopie.
        var bytes=ValleyStore.Encode(v);var door=v.Home.Door;  // ↳ Gemeinsamer Ausgangsstand.
        foreach(var (name,act) in new (string,Func<Valley,Result>)[]{("Gehen zur Haustür",c=>c.Order("walk",door)),("Hacken",c=>c.Order("hoe",door.Offset(3,-5))),  // ↳ Laufweg und Beetarbeit.
            ("Talwald",c=>c.Foray(c.PreviewForay(Outskirts.Forest)))}){  // ↳ Auch kein Streifzug.
            var c=ValleyStore.Decode(bytes);var r=act(c);  // ↳ Frische Kopie, dann der Befehl.
            Check(!r.Ok&&c.Player.Jobs.Count==1&&c.Player.Jobs[0].Tool==Outskirts.Tool,$"{when} · {name} angenommen · {r.Message}");  // ↳ Abgewiesen, der Gang bleibt allein.
            refused++;  // ↳ Ein Versuch mehr.
        }  // ↳ Ende der Versuche
    }  // ↳ Ende von Alone

    public static void Run(){  // ↳ Führt die Probe aus.
        refused=0;  // ↳ Zähler für die Ergebniszeile.
        // Katalog: zwölf Arten mit je drei Geschichten, Läden mit Berufen, jede Gruppe hat Abnehmer, jede Hofware eine Gruppe.
        var groups=Townships.Groups.Select(g=>g.Key).ToHashSet();var shops=Townships.Shops.Select(s=>s.Key).ToHashSet();  // ↳ Schlüssel.
        Check(Townships.Kinds.Length==12&&Townships.Kinds.Select(k=>k.Key).Distinct().Count()==12&&shops.Count==Townships.Shops.Length&&groups.Count==10,"Katalog");  // ↳ Eindeutige Schlüssel.
        foreach(var k in Townships.Kinds.Append(Townships.City))  // ↳ Jede Art und die Stadt.
            Check(k.Forms.All(f=>Countryside.Form(f)!=null)&&k.Wants.Length>0&&k.Wants.All(groups.Contains)&&k.Shops.All(shops.Contains)&&k.Shops.Length>=3&&  // ↳ Landschaften, Gruppen und Läden.
                k.Stories.Length==3&&k.Stories.All(s=>s.Length>=80)&&k.Stories.Distinct().Count()==3,$"Art {k.Name}");  // ↳ Drei Fassungen der Geschichte.
        Check(Townships.Shops.All(s=>s.Wants.All(groups.Contains)&&s.Man.Length>2&&s.Woman.Length>2&&s.Line.Length>=20),"Läden mit Berufen und Satz");  // ↳ Jeder Laden.
        Check(groups.All(g=>Townships.Kinds.Any(k=>k.Wants.Contains(g))||Townships.Shops.Any(s=>s.Wants.Contains(g))),"Jede Gruppe hat Abnehmer");  // ↳ Nichts ist unverkäuflich.
        var loose=Valley.Content.Goods.Keys.Where(k=>Valley.Produce(k)&&Townships.Group(k)==null).ToArray();  // ↳ Hofware ohne Gruppe.
        Check(loose.Length==0,"Hofware ohne Gruppe · "+string.Join(", ",loose));  // ↳ Jede Hofware findet einen Ort.
        Check(Townships.FromKey("handel:4,-2")==new Tract(4,-2)&&Townships.FromKey("4,-2")==null&&Townships.FromKey("handel:+4,-2")==null&&Townships.FromKey("handel:gebiet:4,-2")==null,"Schreibweise");  // ↳ Genau eine Schreibweise.

        // Erzeugung: fest je Startwert, nur in leeren Gebieten, mit Abstand, genau eine Stadt sieben bis neun Gebiete weit.
        int villages=0,near=0,mid=0;var kinds=new HashSet<string>();var names=new List<string>();  // ↳ Zählung über fünf Startwerte.
        foreach(uint seed in new uint[]{263,11,4711,1,7}){  // ↳ Fünf Gegenden.
            var all=Townships.All(seed);  // ↳ Alle Orte bis zur Reichweite.
            var city=all.Values.Single(t=>t.Town);  // ↳ Genau eine Stadt.
            Check(city.At.Ring is >=Townships.TownRing and <=Townships.TownRingEnd+3&&city.Kind==Townships.City&&city.MarketDay==5&&city.Folk>=3000&&Townships.CityAt(seed)==city.At,$"Stadt {city.Name} bei {city.At.Id}");  // ↳ Lage und Größe.
            Check(Townships.City.Forms.Contains(Countryside.FormAt(seed,city.At).Key),"Stadt in offener Lage");  // ↳ Wiese oder Feld.
            foreach(var t in all.Values){  // ↳ Jeder Ort.
                Check(Countryside.SightAt(seed,t.At)==null&&Relics.SiteAt(seed,t.At)==null&&t.At.Ring>=Townships.First&&t.At.Ring<=Townships.Reach,$"{t.Name} bei {t.At.Id} nur im leeren Gebiet");  // ↳ Nichts Bekanntes wandert.
                Check(t.Kind.Forms.Contains(Countryside.FormAt(seed,t.At).Key)&&t.Kind.Stories.Contains(t.Story)&&t.Shops.Length>=3&&t.People.Length>t.Shops.Length&&  // ↳ Art, Geschichte, Läden und Leute.
                    t.People.Take(t.Shops.Length).Select(p=>p.Shop).SequenceEqual(t.Shops.Select(s=>s.Key))&&t.Groups.Any()&&t.MarketDay is >=0 and <=5,$"{t.Name} vollständig");  // ↳ Je Laden eine Person.
                Check(Townships.At(seed,t.At)==t&&t.Key==Townships.TradePrefix+t.At.Id,$"{t.Name} wiederfindbar");  // ↳ Zugriff je Gebiet.
                if(t.Town)continue;  // ↳ Abstände gelten für Dörfer.
                villages++;if(t.At.Ring<=6)near++;else if(t.At.Ring<=10)mid++;kinds.Add(t.Kind.Key);  // ↳ Zählung.
                Check(Math.Max(Math.Abs(t.At.X-city.At.X),Math.Abs(t.At.Z-city.At.Z))>Townships.TownSpace,$"{t.Name} nicht dicht an der Stadt");  // ↳ Um die Stadt bleibt Platz.
                Check(!all.Values.Any(o=>!o.Town&&o!=t&&Math.Max(Math.Abs(t.At.X-o.At.X),Math.Abs(t.At.Z-o.At.Z))<=Townships.Spacing),$"{t.Name} mit Abstand");  // ↳ Mindestens drei Gebiete.
            }  // ↳ Ende der Orte
            Check(all.Values.Select(t=>t.Name).Distinct().Count()==all.Count,$"Namen eindeutig bei Startwert {seed}");  // ↳ Kein Name doppelt.
            Check(all.Values.Count(t=>!t.Town&&t.At.Ring<=6)>=3,$"Dörfer in der Nähe bei Startwert {seed}");  // ↳ Genug Ziele für die ersten Wochen.
            if(seed==263)names.AddRange(all.Values.OrderBy(t=>t.At.Ring).Select(t=>t.Name));  // ↳ Für den Vergleich.
        }  // ↳ Ende der Startwerte
        Check(Townships.All(263).Values.OrderBy(t=>t.At.Ring).Select(t=>t.Name).SequenceEqual(names),"Fest je Startwert");  // ↳ Nach anderen Gegenden wieder gleich.
        Check(!Townships.All(11).Values.Select(t=>t.At).ToHashSet().SetEquals(Townships.All(263).Values.Select(t=>t.At)),"Andere Startwerte, andere Gegend");  // ↳ Jedes Spiel hat eigene Dörfer.
        Check(kinds.Count>=10,$"Vielfalt der Arten · {kinds.Count}");  // ↳ Fast alle Arten kommen vor.
        var sample=Townships.All(263).Values.First(t=>!t.Town);  // ↳ Ein Dorf für die Rechenregeln.
        string want=sample.Kind.Wants[0];var plain=sample.Groups.FirstOrDefault(g=>!sample.Kind.Wants.Contains(g));  // ↳ Besonders gefragte und gewöhnliche Gruppe.
        Check(sample.Factor(want,false)==1.30m&&sample.Factor(want,true)==1.40m&&(plain==null||sample.Factor(plain,false)==1.15m)&&sample.Factor("zzz",false)==0&&  // ↳ Faktoren.
            sample.Appetite(want,true)>sample.Appetite(want,false)&&sample.Appetite(want,false)>(plain==null?0:sample.Appetite(plain,false)-1),"Preisfaktoren und Bedarf");  // ↳ Markttag und Lieblingsware.
        var town=Townships.All(263).Values.Single(t=>t.Town);  // ↳ Die Stadt der Probe.
        Check(Townships.Groups.All(g=>town.Factor(g.Key,false)>=1.20m)&&town.Appetite("obst",false)>=3*sample.Appetite("obst",false),"Stadt kauft alles und viel");  // ↳ Großer Absatzmarkt.

        // Handel: ein neuer Hof mit Schubkarre und Vorrat, das nächste Dorf mit Gasthaus.
        var v=Valley.Create(263);v.S.Barrow=true;  // ↳ Bis zu 24 Stück je Gang.
        var target=Townships.All(263).Values.Where(t=>!t.Town&&t.Groups.Contains("eier")&&t.Groups.Contains("gemuese")).OrderBy(t=>t.At.Ring).ThenBy(t=>t.At.X).ThenBy(t=>t.At.Z).First();  // ↳ Das nächste passende Dorf.
        Check(v.S.Towns==null&&v.PreviewTown(target.At,[new("egg",1,1)]).Problem.StartsWith("Erkunde zuerst",StringComparison.Ordinal),"Vor dem Erkunden kein Handel");  // ↳ Erst hingehen.
        Check(v.PreviewTown(new Tract(1,0),[new("egg",1,1)]).Problem=="Hier liegt kein Dorf."&&v.TownIn(new Tract(0,0))==null,"Kein Dorf am Hof");  // ↳ Nur echte Orte.
        Explore(v,target.At);Stock(v,"egg",30);Stock(v,"carrot",30);v=Reload(v);  // ↳ Weg erkundet, Eier und Möhren im Haus.
        Check(v.TownKnown(target)&&v.TownWares(target).Any(w=>w.K=="egg"&&w.Free==30&&w.Price>0)&&v.TownWares(target).Any(w=>w.K=="carrot"),"Waren im Dorffenster");  // ↳ Was das Dorf kauft.
        int eggs=Math.Min(12,v.TownRoom(target,"eier",v.F.Day)),carrots=Math.Min(8,v.TownRoom(target,"gemuese",v.F.Day));  // ↳ Mengen im Bedarf des Tages.
        foreach(var (pick,expect) in new (TownPick[],string)[]{  // ↳ Sperrgründe der Auswahl.
            ([],"Wähle mindestens"),([new("egg",1,1),new("carrot",1,1),new("egg",2,1),new("apple",1,1)],"Höchstens 3 Waren"),  // ↳ Leer und zu viele.
            ([new("egg",1,31)],"sind nur 30 Stück frei"),([new("egg",1,v.TownRoom(target,"eier",v.F.Day)+1)],"fragt"),([new("egg",1,1),new("egg",1,1)],"schon gewählt"),  // ↳ Bestand, Bedarf und Doppelung.
            ([new("wolle",1,1)],target.Groups.Contains("wolle")?"nichts frei":"niemand"),([new("egg",1,20),new("carrot",1,10)],v.TownRoom(target,"eier",v.F.Day)>=20&&v.TownRoom(target,"gemuese",v.F.Day)>=10?"passen nicht":"fragt")}){  // ↳ Abnehmer und Traglast.
            var q=v.PreviewTown(target.At,pick);Check(!q.Ok&&q.Problem.Contains(expect),$"Sperrgrund „{expect}“ · {q.Problem}");  // ↳ Genau dieser Grund.
        }  // ↳ Ende der Sperrgründe
        var late=FarmFixtures.Reload(v);late.F.Minutes=19*60;Check(late.PreviewTown(target.At,[new("egg",1,1)]).Problem.Contains("Dämmerung"),"Dämmerung");  // ↳ Zurück bis 21 Uhr.
        var busy=FarmFixtures.Reload(v);Check(busy.Order("walk",busy.Home.Door.Offset(0,-2)).Ok&&busy.PreviewTown(target.At,[new("egg",1,1)]).Problem.StartsWith("Beende",StringComparison.Ordinal),"Laufende Arbeit");  // ↳ Eigener Gang.

        // Ein ganzer Gang: Vorschau, Start, gebundene Ware, Speichern unterwegs, Abrechnung.
        var quote=v.PreviewTown(target.At,[new("egg",1,eggs),new("carrot",1,carrots)]);  // ↳ Angebot.
        Check(quote.Ok&&quote.Units==eggs+carrots&&quote.Total>0&&quote.Lines.All(l=>l.Value>0&&l.Home>0)&&quote.Order.K==target.Key&&quote.Order.Goal==v.Gate(target.At)&&  // ↳ Gültig und am Ausgang.
            quote.Minutes==Townships.Minutes(target,quote.Order.Goal)&&quote.Order.Units==quote.Minutes&&v.PreviewTown(target.At,[new("egg",1,eggs),new("carrot",1,carrots)]).Same(quote),$"Angebot · {quote.Problem}");  // ↳ Dauer im Auftrag, Vorschau stabil.
        var first=v.TownWares(target).First(w=>w.K=="egg");decimal top=quote.Lines[0].Value;  // ↳ Preis des ersten Eis und Erlös der Eier.
        decimal lift=quote.Lines[0].Wish>0?TownWishes.Bonus:1;  // ↳ Erfüllen die Eier zufällig den Wunsch der Woche, zahlt das Dorf ein Viertel mehr (BP-012.04).
        Check(top<=first.Price*eggs*lift+.01m*eggs&&top>=first.Price*eggs*.6m,$"Preis fällt mit der Menge · {first.Price} × {eggs} gegen {top}");  // ↳ Höchstens 35 % Abschlag am Ende, Centrundung je Stück.
        decimal money=v.F.Money;int supplyEgg=v.F.Market["egg"].Supply,supplyCarrot=v.F.Market["carrot"].Supply,receipts=v.Ledger.Receipts.Count;decimal turnover=v.Ledger.Turnover;  // ↳ Stand vorher.
        var started=v.GoToTown(quote);Check(started.Ok&&v.S.Towns is {Trip:{} run}&&run.At==target.Id&&run.Lines.Sum(l=>l.Lots.Count)==eggs+carrots,$"Aufbruch · {started.Message}");  // ↳ Ware gebunden.
        Check(v.FreeForSale("egg",1)==30-eggs&&v.FreeForSale("carrot",1)==30-carrots&&Units(v,"egg")==30,"Ware bleibt bis zur Rückkehr im Lager, aber gebunden");  // ↳ Niemand sonst verkauft sie.
        Check(!v.GoToTown(quote).Ok,"Kein zweiter Aufbruch");  // ↳ Die Hofperson ist schon unterwegs.
        v.Advance(1/Valley.ClockRate);Alone(v,"Auf dem Weg zum Hofrand");  // ↳ Schon auf dem Hinweg kein zweiter Auftrag.
        for(int i=0;!v.Roaming;i++){Check(i<40000,"Hofrand nicht erreicht");v.Advance(.05/Valley.ClockRate);}  // ↳ Weg bis zum Ausgang.
        Check(v.ForayBack is int back&&back>=v.F.Minutes+quote.Minutes-1&&v.ForayName(quote.Order.K)==target.Name,$"Rückkehr nach {quote.Minutes} Minuten");  // ↳ Dauer und Name.
        v.Advance(5/Valley.ClockRate);Alone(v,"Unterwegs");v=Reload(v);  // ↳ Speichern mitten im Gang.
        Check(v.Roaming&&v.TownRun!=null&&v.FreeForSale("egg",1)==30-eggs,"Nach dem Laden weiter unterwegs und gebunden");  // ↳ Gang und Bindung bleiben.
        Drain(v);v=Reload(v);  // ↳ Rückkehr und Heimweg.
        string said=string.Join(" | ",v.S.Journal.TakeWhile(e=>e.StartsWith($"Tag {v.F.Day}  ·  ",StringComparison.Ordinal)));  // ↳ Tagebuch von heute.
        Check(v.F.Money==money+quote.Total&&Units(v,"egg")==30-eggs&&Units(v,"carrot")==30-carrots&&v.FreeForSale("egg",1)==30-eggs,$"Erlös und Ware · {money}+{quote.Total} gegen {v.F.Money}");  // ↳ Genau das Angebot.
        Check(v.F.Market["egg"].Supply==supplyEgg&&v.F.Market["carrot"].Supply==supplyCarrot,"Talmarkt bleibt unberührt");  // ↳ Eigene Nachfrage im Dorf.
        var receipt=v.Ledger.Receipts[0];  // ↳ Neuester Beleg.
        Check(v.Ledger.Receipts.Count==receipts+1&&receipt.Purpose=="Nachbardorf"&&receipt.Buyer==0&&receipt.Value==quote.Total&&receipt.Goods.Sum(g=>g.N)==eggs+carrots&&v.Ledger.Turnover==turnover+quote.Total,"Beleg im Warenbuch");  // ↳ Gemeinsamer Beleg.
        Check(v.SaleNotes().Take(2).All(n=>n.Via=="Nachbardorf")&&v.SaleNotes().Take(2).Sum(n=>n.Value)==quote.Total,"Verkaufsbeleg der Betriebsrechnung");  // ↳ Erlös je Ware im Betrieb.
        Check(v.S.Towns is {Trip:null,Trips:1} b&&b.Revenue==quote.Total&&b.Visits[target.Id] is {Trips:1} visit&&visit.Last==v.F.Day&&visit.Sold["eier"]==eggs&&said.Contains(target.Name)&&said.Contains(first.Name),$"Buch und Tagebuch · {said}");  // ↳ Besuch gezählt.
        Check(v.PreviewTown(target.At,[new("egg",1,1)]).Problem.StartsWith("Heute warst du schon in "+target.Name,StringComparison.Ordinal),"Ein Gang je Ort und Tag");  // ↳ Morgen wieder.
        Check(v.SkillPoints("handel")>0,"Erfahrung im Handel");  // ↳ Der Gang zählt im Fach Handel.

        // Nachwirkung: am nächsten Tag ist ein Teil des Bedarfs noch gedeckt, nach ein paar Tagen wieder alles gefragt.
        Check(v.Finish().Ok,"Tagesabschluss");v=Reload(v);  // ↳ Nächster Morgen.
        int left=v.TownSold(target,"eier",v.F.Day),full=target.Appetite("eier",Valley.TownMarket(target,v.F.Day));  // ↳ Nachwirkung und Bedarf.
        Check(left==Math.Max(0,eggs-(target.Appetite("eier",false)+1)/2)&&v.TownRoom(target,"eier",v.F.Day)==Math.Max(0,full-left),$"Nachwirkung am nächsten Tag · {left}");  // ↳ Halber Tagesbedarf fällt weg.
        for(int i=0;i<3;i++)Check(v.Finish().Ok,"Tagesabschluss");  // ↳ Drei weitere Tage.
        Check(v.TownSold(target,"eier",v.F.Day)==0,"Nach ein paar Tagen ist alles wieder gefragt");  // ↳ Voller Bedarf.

        // Abbruch: die Ware ist wieder frei, nichts gebucht, das Buch zählt keinen Gang.
        decimal cash=v.F.Money;var again=v.PreviewTown(target.At,[new("egg",1,3)]);Check(again.Ok&&v.GoToTown(again).Ok&&v.FreeForSale("egg",1)==30-eggs-3,"Zweiter Gang an einem späteren Tag");  // ↳ Neuer Gang.
        v.Advance(1/Valley.ClockRate);v.Cancel();  // ↳ Abgebrochen.
        Check(v.S.Towns!.Trip==null&&v.TownRun==null&&v.FreeForSale("egg",1)==30-eggs&&v.F.Money==cash&&v.S.Towns.Trips==1,"Abbruch gibt die Ware frei");  // ↳ Nichts gebucht.
        v=Reload(v);  // ↳ Gültiger Stand.

        // Die Stadt: weiter weg, länger dort, aber sie nimmt alles.
        var w=Valley.Create(263);w.S.Barrow=true;Explore(w,town.At);Stock(w,"egg",24);w=Reload(w);  // ↳ Weg zur Stadt erkundet.
        var trip=w.PreviewTown(town.At,[new("egg",1,6)]);  // ↳ Angebot in der Stadt.
        Check(trip.Minutes>quote.Minutes+120&&trip.Order.Units==trip.Minutes&&trip.Lines.Single().Value>0&&(trip.Ok||trip.Problem.Contains("Dämmerung")),$"Stadt mit langem Weg · {trip.Minutes} Minuten · {trip.Problem}");  // ↳ Ein Tagesausflug.
        if(trip.Ok){Check(w.GoToTown(trip).Ok,"Aufbruch in die Stadt");Drain(w);w=Reload(w);Check(w.Ledger.Receipts[0].Purpose=="Kleinstadt"&&w.S.Towns!.Revenue==trip.Total,"Verkauf in der Stadt");}  // ↳ Beleg der Stadt.
        var hint=v.CityHint();Check(hint is {} h&&h.Name==town.Name&&h.Ring==town.At.Ring&&h.Way.EndsWith("lich",StringComparison.Ordinal),"Hinweis auf die Stadt");  // ↳ Richtung und Entfernung.

        // Ältere Spielstände laden ohne Speicherteil, falsche Speicherteile werden abgelehnt.
        Check(FarmFixtures.Reload(Valley.Create(9)).S.Towns==null,"Hof ohne Handelsgang lädt ohne Speicherteil");  // ↳ Feld entfällt.
        int spoiled=0;var gate=v.Gate(target.At)!.Value;  // ↳ Zählt abgelehnte Fälle.
        var unknown=Townships.All(263).Values.First(t=>!t.Town&&t!=target&&!v.TownKnown(t));  // ↳ Ein Dorf im Nebel.
        foreach(var (name,spoil) in new (string,Action<Valley>)[]{  // ↳ Je ein falscher Wert.
            ("Besuch im Nebel",x=>{x.S.Towns!.Visits[unknown.Id]=new(){First=x.F.Day,Last=x.F.Day,Trips=1,Revenue=1};x.S.Towns.Trips++;x.S.Towns.Revenue+=1;}),  // ↳ Nur erkundete Orte.
            ("Erlös stimmt nicht",x=>x.S.Towns!.Revenue+=1),("Gänge stimmen nicht",x=>x.S.Towns!.Trips++),("Besuch in der Zukunft",x=>x.S.Towns!.Visits[target.Id].Last=x.F.Day+1),  // ↳ Summen und Tage.
            ("Nachwirkung über dem Bedarf",x=>x.S.Towns!.Visits[target.Id].Sold["eier"]=999),("Gruppe ohne Abnehmer",x=>x.S.Towns!.Visits[target.Id].Sold["zzz"]=1),  // ↳ Grenzen.
            ("Gang ohne Buch",x=>{x.S.Towns=null;x.Player.Jobs.Add(new(Outskirts.Tool,gate,0,target.Key,Units:Townships.Minutes(target,gate)));}),  // ↳ Auftrag ohne Gang.
            ("Gang mit falscher Dauer",x=>{x.S.Towns!.Trip=new(){At=target.Id,Day=x.F.Day,Lines=[new("egg",1,[x.S.Lots.First(l=>l.K=="egg").Id])]};x.Player.Jobs.Add(new(Outskirts.Tool,gate,0,target.Key,Units:5));}),  // ↳ Dauer im Auftrag.
            ("Gang mit fremder Charge",x=>{x.S.Towns!.Trip=new(){At=target.Id,Day=x.F.Day,Lines=[new("egg",1,[x.S.Lots.First(l=>l.K=="carrot").Id])]};x.Player.Jobs.Add(new(Outskirts.Tool,gate,0,target.Key,Units:Townships.Minutes(target,gate)));}),  // ↳ Ware passt nicht.
            ("Gang mit zu vielen Stück",x=>{var l=x.S.Lots.First(l=>l.K=="egg");x.S.Towns!.Trip=new(){At=target.Id,Day=x.F.Day,Lines=[new("egg",1,[..Enumerable.Repeat(l.Id,l.N+1)])]};x.Player.Jobs.Add(new(Outskirts.Tool,gate,0,target.Key,Units:Townships.Minutes(target,gate)));}),  // ↳ Mehr als die Charge.
            ("Gang in ein Dorf im Nebel",x=>{var g=x.Gate(unknown.At)!.Value;x.S.Towns!.Trip=new(){At=unknown.Id,Day=x.F.Day,Lines=[new("egg",1,[x.S.Lots.First(l=>l.K=="egg").Id])]};x.Player.Jobs.Add(new(Outskirts.Tool,g,0,unknown.Key,Units:Townships.Minutes(unknown,g)));})}){  // ↳ Nur bekannte Orte.
            var copy=FarmFixtures.Reload(v);spoil(copy);  // ↳ Eine verdorbene Kopie.
            bool refusedLoad=false;try{ValleyStore.Decode(ValleyStore.Encode(copy));}catch(InvalidDataException){refusedLoad=true;}  // ↳ Speichern oder Laden muss ablehnen.
            Check(refusedLoad,"Gegenprobe "+name);spoiled++;  // ↳ Die Prüfung erkennt den Fehler.
        }  // ↳ Ende der Gegenproben
        var valid=FarmFixtures.Reload(v);var ok=valid.PreviewTown(target.At,[new("egg",1,2)]);  // ↳ Gültiger Gang zum Vergleich.
        if(ok.Ok){Check(valid.GoToTown(ok).Ok&&ValleyStore.Decode(ValleyStore.Encode(valid)).TownRun!=null,"Gültiger Gang lädt");}  // ↳ Die Gegenproben prüfen nur Fehler.

        Console.WriteLine($"OK NACHBARDÖRFER · {Townships.Kinds.Length} Dorfarten mit je 3 Geschichten, {Townships.Shops.Length} Läden, {Townships.Groups.Length} Warengruppen ohne Hofware ohne Abnehmer · "+  // ↳ Meldet die Probe.
            $"5 Gegenden mit {villages} Dörfern, davon {near} bis 6 und {mid} bis 10 Gebiete weit, {kinds.Count} Arten, je eine Kleinstadt, nur in leeren Gebieten mit Abstand · "+  // ↳ Erzeugung.
            $"Gang nach {target.Name} ({target.Title}, {target.At.Id}) mit {eggs} Eiern und {carrots} Möhren für {Euro.Show(quote.Total)} statt {Euro.Show(quote.Home)} am Talmarkt, {quote.Minutes} Minuten, Ware unterwegs gebunden, Speichern unterwegs, Beleg und Buch, Talmarkt unberührt · "+  // ↳ Handel.
            $"Nachwirkung {left} Eier am nächsten Tag, nach vier Tagen 0 · Abbruch gibt frei · Stadt {town.Name} {town.At.Ring} Gebiete {hint!.Value.Way}, {trip.Minutes} Minuten · {refused} Aufträge unterwegs abgewiesen · {spoiled} falsche Speicherteile abgelehnt");  // ↳ Grenzen und Speicherstand.
    }  // ↳ Ende von Run

    // BP-012.04 · Wunsch der Woche. Geprüft werden die Anlässe, die feste Erzeugung über ein Jahr in drei Gegenden mit dem
    // Anteil der Wochen mit Wunsch, Menge, Person und Anlass, dann ein Gang, der den Wunsch erfüllt: Eine Stück zu wenig bringt
    // keinen Aufschlag, die volle Menge ein Viertel mehr auf genau diese Stück, das Geld kommt wie angekündigt, das Buch merkt
    // die Woche, ein zweiter Gang in derselben Woche bringt nichts mehr, und falsche Wochen im Spielstand werden abgelehnt.
    public static void Wishes(){  // ↳ Teil des Kurzlaufs Tal.Tests --doerfer und eigener Kurzlauf --wuensche.
        var groups=Townships.Groups.Select(g=>g.Key).ToHashSet();  // ↳ Zehn Warengruppen.
        Check(TownWishes.Reasons.Keys.ToHashSet().SetEquals(groups)&&TownWishes.Reasons.Values.All(r=>r.Length==4&&r.Distinct().Count()==4&&r.All(x=>x.Length>=20&&x.EndsWith('.'))),"Vier Anlässe je Gruppe");  // ↳ Vollständiger Katalog.
        Check(TownWishes.Week(1)==0&&TownWishes.Week(7)==0&&TownWishes.Week(8)==1&&new TownWish(2,"eier",4,new("A B","C","D",null),"E.") is {First:15,Due:21},"Woche von Montag bis Sonntag");  // ↳ Tag 1 ist ein Montag.

        // Erzeugung: fest je Startwert, Ort und Woche, gut die Hälfte der Dorfwochen und die meisten Stadtwochen mit Wunsch.
        int weeks=0,wishes=0,cityWeeks=0,cityWishes=0,atShop=0;var seen=new HashSet<string>();var said=new HashSet<string>();  // ↳ Zählung über ein Jahr.
        foreach(uint seed in new uint[]{263,11,4711}){  // ↳ Drei Gegenden.
            foreach(var t in Townships.All(seed).Values){  // ↳ Jeder Ort.
                for(int week=0;week<52;week++){  // ↳ Ein Jahr.
                    var a=TownWishes.For(seed,t,week);if(t.Town)cityWeeks++;else weeks++;  // ↳ Wunsch oder null.
                    Check(a==TownWishes.For(seed,t,week),$"{t.Name} Woche {week} fest");if(a==null)continue;  // ↳ Gleicher Wurf bei gleicher Woche.
                    if(t.Town)cityWishes++;else wishes++;seen.Add(a.Group);said.Add(a.Reason);  // ↳ Zählung.
                    Check(a.Week==week&&t.Groups.Contains(a.Group)&&a.Units>=(t.Town?8:4)&&a.Units<=(t.Town?14:8)&&a.Units<=t.Appetite(a.Group,false)&&  // ↳ Gruppe und Menge.
                        t.People.Contains(a.Person)&&TownWishes.Reasons[a.Group].Contains(a.Reason),$"{t.Name} Woche {week} · {a.Units} {a.Group} {a.Person.Name}");  // ↳ Person und Anlass aus dem Ort.
                    bool buyer=t.People.Any(p=>p.Shop!=null&&Townships.Shop(p.Shop).Wants.Contains(a.Group));  // ↳ Führt jemand einen Laden für diese Gruppe?
                    Check(!buyer||a.Person.Shop is {} shop&&Townships.Shop(shop).Wants.Contains(a.Group),$"{t.Name} Wunsch beim passenden Laden");if(buyer)atShop++;  // ↳ Dann wünscht sich diese Person etwas.
                }  // ↳ Ende der Wochen
            }  // ↳ Ende der Orte
        }  // ↳ Ende der Gegenden
        double share=(double)wishes/weeks,cityShare=(double)cityWishes/cityWeeks;  // ↳ Anteile.
        Check(share is >.45 and <.65&&cityShare is >.65 and <.95,$"Anteil der Wochen mit Wunsch · Dorf {share:P0}, Stadt {cityShare:P0}");  // ↳ Nicht jede Woche, in der Stadt fast immer.
        Check(seen.SetEquals(groups)&&said.Count>=36,$"Vielfalt · {seen.Count} Gruppen, {said.Count} Anlässe");  // ↳ Jede Gruppe und fast jeder Anlass kommt vor.

        // Ein Dorf in der Nähe, das sich in dieser oder einer der nächsten Wochen Eier oder Gemüse wünscht.
        var v=Valley.Create(263);v.S.Barrow=true;  // ↳ Bis zu 24 Stück je Gang.
        var near=Townships.All(263).Values.Where(t=>!t.Town&&t.At.Ring<=6).OrderBy(t=>t.At.Ring).ThenBy(t=>t.At.X).ThenBy(t=>t.At.Z).ToArray();  // ↳ Feste Reihenfolge.
        (Township Town,TownWish Wish)? found=null;  // ↳ Ort und Wunsch.
        for(int week=TownWishes.Week(v.F.Day);found==null&&week<TownWishes.Week(v.F.Day)+8;week++)  // ↳ Höchstens acht Wochen voraus.
            foreach(var t in near)if(TownWishes.For(263,t,week) is {Group:"eier" or "gemuese"} a){found=(t,a);break;}  // ↳ Erster passender Wunsch.
        Check(found!=null,"Wunsch nach Eiern oder Gemüse in acht Wochen");var (town,wish)=found!.Value;  // ↳ Probe braucht einen Wunsch.
        for(int i=0;v.F.Day<wish.First;i++){Check(i<60&&v.Finish().Ok,"Tagesabschluss bis zur Woche des Wunschs");}  // ↳ Bis zum Montag der Woche.
        string k=wish.Group=="eier"?"egg":"carrot",name=wish.Person.Name.Split(' ')[0];  // ↳ Ware und Vorname.
        Explore(v,town.At);Stock(v,k,30);v=Reload(v);  // ↳ Weg erkundet, Ware im Haus.
        Check(v.OpenWish(town,v.F.Day)==wish&&v.TownWishOn(town,v.F.Day)==wish&&!v.WishGranted(town,wish)&&v.WishesGranted==0,"Wunsch offen");  // ↳ Noch nicht erfüllt.
        var shortQ=v.PreviewTown(town.At,[new(k,1,wish.Units-1)]);var fullQ=v.PreviewTown(town.At,[new(k,1,wish.Units)]);  // ↳ Ein Stück zu wenig und genau genug.
        int extra=Math.Min(wish.Units+2,v.TownRoom(town,wish.Group,v.F.Day));var moreQ=v.PreviewTown(town.At,[new(k,1,extra)]);  // ↳ Mehr als gewünscht.
        Check(shortQ.Ok&&shortQ.Wished==0&&fullQ.Ok&&fullQ.Wished==wish.Units&&fullQ.Lines[0].Wish==wish.Units&&moreQ.Ok&&moreQ.Wished==wish.Units,  // ↳ Nur die volle Menge, nie mehr Stück mit Aufschlag.
            $"Wunsch nur mit voller Menge · {shortQ.Wished} / {fullQ.Wished} / {moreQ.Wished} · {shortQ.Problem}{fullQ.Problem}{moreQ.Problem}");  // ↳ Zahlen im Fehlerfall.
        var plain=FarmFixtures.Reload(v);plain.S.Towns=new(){Since=plain.F.Day};plain.S.Towns.Visits[town.Id]=new(){First=plain.F.Day,Last=plain.F.Day-1,Granted=[wish.Week]};  // ↳ Vergleichskopie, in der der Wunsch schon erfüllt ist. Sie wird nie gespeichert.
        var plainQ=plain.PreviewTown(town.At,[new(k,1,wish.Units)]);  // ↳ Dieselbe Menge ohne Aufschlag.
        Check(plainQ.Ok&&plainQ.Wished==0&&Math.Abs(fullQ.Total-plainQ.Total*TownWishes.Bonus)<=.01m*wish.Units&&fullQ.Total>plainQ.Total,$"Ein Viertel mehr · {fullQ.Total} gegen {plainQ.Total}");  // ↳ Aufschlag je Stück vor der Centrundung.
        Check(v.PreviewTown(town.At,[new(k,1,wish.Units)]).Same(fullQ)&&v.OpenWish(town,v.F.Day)==wish,"Vorschau ändert nichts");  // ↳ Ansehen erfüllt nichts.
        decimal cash=v.F.Money;var go=v.GoToTown(fullQ);Check(go.Ok&&v.S.Towns?.Visits.ContainsKey(town.Id)!=true,$"Aufbruch · {go.Message}");  // ↳ Erst die Rückkehr zählt.
        v.Advance(5/Valley.ClockRate);v=Reload(v);Check(v.TownRun!=null&&v.OpenWish(town,v.F.Day)==wish,"Unterwegs gespeichert, Wunsch noch offen");  // ↳ Speichern im Gang.
        Drain(v);v=Reload(v);  // ↳ Rückkehr.
        string today=string.Join(" | ",v.S.Journal.TakeWhile(e=>e.StartsWith($"Tag {v.F.Day}  ·  ",StringComparison.Ordinal)));  // ↳ Tagebuch von heute.
        Check(v.F.Money==cash+fullQ.Total&&v.WishGranted(town,wish)&&v.OpenWish(town,v.F.Day)==null&&v.WishesGranted==1&&v.S.Towns!.Visits[town.Id].Granted.SequenceEqual([wish.Week])&&  // ↳ Geld und Buch.
            today.Contains($"Wunsch von {name} erfüllt"),$"Wunsch erfüllt · {cash}+{fullQ.Total} gegen {v.F.Money} · {today}");  // ↳ Dank im Tagebuch.
        int sameWeek=0;  // ↳ Zählt Proben in derselben Woche.
        for(int i=0;i<3&&TownWishes.Week(v.F.Day+1)==wish.Week;i++){  // ↳ Weitere Tage derselben Woche.
            Check(v.Finish().Ok,"Tagesabschluss");v=Reload(v);var again=v.PreviewTown(town.At,[new(k,1,Math.Min(wish.Units,v.TownRoom(town,wish.Group,v.F.Day)))]);  // ↳ Wieder dieselbe Menge, soweit der Ort sie nimmt.
            Check(again.Wished==0&&v.OpenWish(town,v.F.Day)==null,$"Ein Wunsch je Woche · Tag {v.F.Day}");sameWeek++;  // ↳ Kein zweiter Aufschlag.
        }  // ↳ Ende derselben Woche

        // Falsche Wochen im Spielstand: außerhalb der Besuche, doppelt, mehr als Gänge oder ohne Liste.
        int spoiled=0;var later=TownWishes.Week(v.F.Day)+3;  // ↳ Eine Woche ohne Besuch.
        foreach(var (label,spoil) in new (string,Action<Valley>)[]{  // ↳ Je ein falscher Wert.
            ("Woche ohne Besuch",x=>x.S.Towns!.Visits[town.Id].Granted.Add(later)),("Woche doppelt",x=>x.S.Towns!.Visits[town.Id].Granted.Add(wish.Week)),  // ↳ Zeitraum und Doppelung.
            ("Woche vor dem ersten Besuch",x=>x.S.Towns!.Visits[town.Id].Granted[0]=-1),("Liste fehlt",x=>x.S.Towns!.Visits[town.Id].Granted=null!)}){  // ↳ Grenzen.
            var copy=FarmFixtures.Reload(v);spoil(copy);  // ↳ Eine verdorbene Kopie.
            bool refusedLoad=false;try{ValleyStore.Decode(ValleyStore.Encode(copy));}catch(InvalidDataException){refusedLoad=true;}  // ↳ Speichern oder Laden muss ablehnen.
            Check(refusedLoad,"Gegenprobe "+label);spoiled++;  // ↳ Die Prüfung erkennt den Fehler.
        }  // ↳ Ende der Gegenproben
        Console.WriteLine($"OK DORFWÜNSCHE · 10 Warengruppen mit je 4 Anlässen, ein Jahr in 3 Gegenden: {share:P0} der Dorfwochen und {cityShare:P0} der Stadtwochen mit Wunsch, {said.Count} Anlässe, {atShop} beim passenden Laden · "+  // ↳ Meldet die Probe.
            $"{name} in {town.Name} wünscht {TownWishLabel(wish)} bis Tag {wish.Due}: {wish.Units-1} Stück ohne Aufschlag, {wish.Units} Stück für {Euro.Show(fullQ.Total)} statt {Euro.Show(plainQ.Total)}, mehr Stück nur mit {wish.Units} im Wunsch · "+  // ↳ Erfüllung.
            $"Speichern unterwegs, Geld wie angekündigt, Woche im Buch, Dank im Tagebuch, {sameWeek} weitere Tage ohne zweiten Aufschlag · {spoiled} falsche Wochen abgelehnt");  // ↳ Grenzen.
    }  // ↳ Ende von Wishes
    static string TownWishLabel(TownWish w)=>$"{w.Units} Stück {Townships.GroupName(w.Group)}";  // ↳ Etwa „8 Stück Eier“.
}  // ↳ Ende von TownTests
