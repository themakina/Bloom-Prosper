using Tal;
using Bloom;

// Betriebsregeln (BP-079.01): Auslöser, Grenzen, Tageslimit, volle Stunde, Verlauf, Abschalten, Entfernen, Speichern
// und Laden, Ablehnung ungültiger Spielstände, Vorschläge, Kostenlimit, Vertretung bei Ausfall, fehlende Vertragsware,
// das volle Lager mit Einkochen oder Verkauf und angesagter Frost mit Vlies.
static class RuleTests
{
    static void Check(bool ok,string detail){if(!ok)throw new Exception("Betriebsregeln · "+detail);}
    static void Work(Valley v,Result r)
    {
        Check(r.Ok,r.Message);
        for(int i=0;v.Busy;i++){Check(i<4000,"Auftrag endet nicht");v.Advance(.4);}
    }

    public static void Run()
    {
        var v=Valley.Create(263);v.F.Money=400;
        Check(v.CheckRules()==0&&v.S.Rules==null,"Ohne Regel keine Meldung und kein Eintrag im Spielstand");
        Check(!v.AddRule("rain",5).Ok&&!v.AddRule("dry",3).Ok&&!v.AddRule("dry",96).Ok&&!v.AddRule("dry",40,4).Ok&&!v.AddRule("seeds",0).Ok&&v.S.Rules==null,
            "Ungültige Regeln abgelehnt");

        // Ein bepflanztes Beet aus dem Startsaatgut.
        Cell? at=null;
        for(int z=0;z<=10&&at==null;z+=2)for(int x=-2;x<=10&&at==null;x+=2){
            var c=new Cell(x,z);var r=v.Order("hoe",c);
            if(!r.Ok)continue;
            Work(v,r);at=c;
        }
        Check(at!=null,"Kein Beet");
        Work(v,v.Order("sow",at!.Value,"radish"));
        var bed=v.F.Find(v.At(at.Value)!.Id)!;
        Check(bed.Crop=="radish","Saat auf dem Beet");

        Check(v.AddRule("dry",95).Ok&&v.AddRule("seeds",10).Ok&&v.AddRule("ripe",1,2).Ok,"Drei Regeln");
        Check(!v.AddRule("dry",95).Ok&&v.FarmRules.Count==3,"Doppelte Regel abgelehnt");
        Check(v.FarmRules.Select(r=>r.Id).SequenceEqual(new[]{"r1","r2","r3"})&&v.FarmRules.All(r=>r.On),"Kennungen in Reihenfolge");

        // Erste Prüfung: Die Erwartung kommt aus denselben Werten, die das Spiel zeigt.
        bool dry=v.Game.Moisture(bed)<95,few=v.F.Seeds.Values.Sum()<10,ripe=v.F.Tiles.Any(t=>t.Ready);
        int notes=v.Notices.Count;
        int fired=v.CheckRules();
        Check(fired==(dry?1:0)+(few?1:0)+(ripe?1:0)&&fired>0,$"Erste Prüfung meldet {fired}");
        Check(v.RuleLog.Count==fired&&v.RuleLog.All(e=>e.Day==v.F.Day&&e.Text.StartsWith("Regel: ",StringComparison.Ordinal)),"Verlauf der ersten Prüfung");
        Check(!dry||v.RuleLog.Any(e=>e.Rule=="r1"&&e.Site==bed.Id),"Trockenes Beet mit Ort");
        v.FlushNotes();
        Check(v.Notices.Count>notes,"Meldungen in der Hofpost");

        // Gleicher Befund am selben Tag: keine zweite Meldung, kein Schleifenlauf.
        Check(v.CheckRules()==0&&v.RuleLog.Count==fired,"Tageslimit und gleicher Befund");

        // Neue Regel meldet sich zur nächsten vollen Stunde, nicht sofort.
        Check(v.AddRule("seeds",20).Ok,"Vierte Regel");
        int log=v.RuleLog.Count;
        for(int i=0;i<31;i++)v.Advance(2/Valley.ClockRate);
        Check(v.RuleLog.Count==log+1&&v.RuleLog[^1].Rule=="r4"&&v.RuleLog[^1].Minute%60==0,"Volle Stunde");

        // Abschalten und Entfernen. Der Verlauf bleibt.
        Check(v.SwitchRule("r2",false).Ok&&!v.SwitchRule("r2",false).Ok&&v.RemoveRule("r4").Ok&&!v.RemoveRule("r4").Ok&&
            v.FarmRules.Count==3&&v.RuleLog.Any(e=>e.Rule=="r4"),"Abschalten und Entfernen");

        // Speichern und Laden ergeben dieselben Regeln, denselben Verlauf und dieselben Daten.
        var data=ValleyStore.Encode(v);
        var copy=ValleyStore.Decode(data);
        Check(ValleyStore.Encode(copy).SequenceEqual(data)&&copy.FarmRules.Count==3&&copy.RuleLog.Count==v.RuleLog.Count&&
            copy.FarmRules.Zip(v.FarmRules).All(p=>p.First.Id==p.Second.Id&&p.First.Trigger==p.Second.Trigger&&p.First.Limit==p.Second.Limit&&
                p.First.Daily==p.Second.Daily&&p.First.On==p.Second.On),"Speichern und Laden");

        // Nächster Tag: Die ruhende Regel bleibt still, die anderen dürfen sich wieder melden.
        var close=v.Finish();Check(close.Ok,close.Message);
        v.CheckRules();
        Check(v.RuleLog.All(e=>e.Rule!="r2"||e.Day<v.F.Day),"Ruhende Regel meldet sich nicht");
        Check(v.AddRule("seeds",15).Ok&&v.FarmRules[^1].Id=="r5","Kennung wird nicht wiederverwendet");

        // Brunnen, Lager und Kasse: Erwartung aus denselben Werten, die das Spiel zeigt.
        Check(!v.AddRule("well",71).Ok&&!v.AddRule("store",45).Ok&&!v.AddRule("cash",1001).Ok,"Grenzen für Brunnen, Lager und Kasse");
        Check(v.AddRule("well",70).Ok&&v.AddRule("store",50).Ok&&v.AddRule("cash",1000).Ok,"Regeln für Brunnen, Lager und Kasse");
        v.S.Water.Well=12m;
        bool lowWell=v.S.Water.Well<70,full=(v.Capacity>0?v.Stock*100/v.Capacity:100)>=50,poor=v.F.Money<1000;
        int before=v.RuleLog.Count(e=>e.Rule is "r6" or "r7" or "r8");
        v.CheckRules();
        var late=v.RuleLog.Where(e=>e.Rule is "r6" or "r7" or "r8").ToList();
        Check(late.Count-before==(lowWell?1:0)+(full?1:0)+(poor?1:0)&&poor&&late.Any(e=>e.Rule=="r8"&&e.Text.Contains(Euro.Show(v.F.Money)))&&
            late.Any(e=>e.Rule=="r6"&&e.Text.Contains(Measures.Show(12m,Unit.Litre))),
            $"Brunnen {lowWell}, Lager {full}, Kasse {poor}");
        Check(Valley.RuleTitle(v.FarmRules[^1])=="Kasse unter 1000 €"&&Valley.RuleTitle(v.FarmRules[^2])=="Lager ab 50 % belegt"&&
            Valley.RuleTitle(v.FarmRules[^3])=="Brunnen unter 70 l","Titel der neuen Regeln");

        // Ein ungültiger Spielstand wird beim Laden abgelehnt.
        v.FarmRules[0].Limit=500;
        bool refused=false;
        try{ValleyStore.Decode(ValleyStore.Encode(v));}catch(InvalidDataException){refused=true;}
        Check(refused,"Ungültige Grenze beim Laden");
        v.FarmRules[0].Limit=95;

        string acts=Actions();
        string cover=Cover();
        string deal=Deal();
        string day=FullDay();
        string list=SeedList();
        string stale=Stale();
        string room=Room();
        string frost=Frost();
        Console.WriteLine($"OK BETRIEBSREGELN · {v.FarmRules.Count} Regeln · {v.RuleLog.Count} Einträge im Verlauf · Auslöser Feuchte, Saatvorrat, Ernte, Brunnen, Lager, Kasse, Ausfall, Vertrag und Frost · Tageslimit und volle Stunde · ruhend und entfernt · nach dem Laden gleich · ungültiger Spielstand abgelehnt · {acts} · {cover} · {deal} · {day} · {list} · {stale} · {room} · {frost}");
    }

    // Angesagter Frost (Abschnitt 6: „Wenn Frost angekündigt ist, priorisiere empfindliche Pflanzen.“): Im zweiten Frühling
    // unter klarem Himmel meldet die Regel die gefährdeten Beete und schlägt Vlies vor, dieselben Beete zum selben Preis wie
    // das Angebot der Wirkungskette Spätfrost. Selbst legt sie nur so viel, wie das Kostenlimit bezahlt, der Rest wird ein
    // Vorschlag. Liegt inzwischen Vlies von Hand, entfällt der Vorschlag, statt mehr Vlies als nötig zu legen.
    static string Frost(){
        var v=Valley.Create(263);v.F.Money=400;
        Check(!v.AddRule("frost",0).Ok&&!v.AddRule("frost",51).Ok&&v.S.Rules==null,"Grenzen für Frost");
        // Vier Freilandbeete wie in der Frostprobe im Hofbuch, ein Jahr mit Regen an jedem dritten Tag, sonst Wolken.
        Work(v,v.Area("hoe",new(-8,0),new(-2,0)));
        var beds=v.F.Tiles.Where(t=>v.By(t.Id)?.Kind=="bed").Take(4).Select(t=>t.Id).ToArray();
        Check(beds.Length==4,"Vier Beete für die Frostregel");
        while(v.F.Day<56){v.F.Forecast=v.F.Day%3==0?"rain":"cloud";var night=v.Finish();Check(night.Ok,night.Message);}
        v.F.Forecast="sun";Check(v.Finish().Ok,"Klarer Himmel");
        Check(v.F.Year==2&&v.F.Season==0&&v.F.Weather=="sun"&&!v.FrostGrace,"Zweiter Frühling");
        string[] crops=["tomato","zucchini","carrot","lettuce"];
        for(int i=0;i<4;i++){
            var at=v.By(beds[i])!.At;
            if(v.F.Find(beds[i])!.Weed)Work(v,v.Order("weed",at));
            Work(v,v.Buy(crops[i]));Work(v,v.Order("sow",at,crops[i]));
            if(!v.Game.Wet(v.F.Find(beds[i])!))Work(v,v.Order("water",at));
        }
        var (low,stage)=v.FrostTonight;
        int threat=v.F.Tiles.Count(v.FrostThreat);
        Check(stage>=2&&threat>=2&&v.FrostThreat(v.F.Find(beds[0])!),$"Frost angesagt · {low} °C, Stufe {stage}, {threat} Beete gefährdet");
        // Erwartung aus dem Angebot der Wirkungskette: so viele Beete in seiner Reihenfolge, dass jedes gefährdete darunter liegt.
        int Need(Valley f){
            var order=f.FleeceOffer(f.FleeceOffer(1).Room).Sites;int n=0;
            for(int i=0;i<order.Count;i++)if(f.FrostThreat(f.F.Find(order[i])!))n=i+1;
            return n;
        }
        int need=Need(v);
        var hand=v.FleeceOffer(need);
        int first=hand.Sites.First(id=>v.FrostThreat(v.F.Find(id)!));
        Check(need>=threat&&hand.Ok&&hand.Cost==need*FrostLedger.Fee,"Vlies von Hand möglich");
        var before=Reload(v);
        Check(v.AddRule("frost",threat+1,1,"ask").Ok&&v.CheckRules()==0&&v.RemoveRule(v.FarmRules[^1].Id).Ok,"Weniger gefährdete Beete als die Grenze");
        Check(v.AddRule("frost",1,1,"ask").Ok&&Valley.RuleTitle(v.FarmRules[^1])=="Frost bedroht ein Beet","Frostregel mit Vorschlag");
        string id=v.FarmRules[^1].Id;
        decimal money=v.F.Money;
        Check(v.CheckRules()==1&&v.RuleLog[^1] is {Act:"ask"} ask&&ask.Rule==id&&ask.Site==first&&
            ask.Text==$"Regel: {Valley.FrostStageName(stage)} erwartet, heute Nacht bis {low} °C. {threat} Beete fallen unter die Frostgrenze, zuerst {Valley.Content.Goods[v.F.Find(first)!.Crop].Name} auf Beet {first}."&&
            v.RuleOffers.SingleOrDefault() is {Action:"fleece",Site:0,Item:null} offer&&offer.Units==need&&offer.Cost==hand.Cost&&
            offer.Text==$"Vlies über {need} Beete legen für {Euro.Show(hand.Cost)}"&&v.F.Money==money&&v.FleecePaid==0,"Vlies vorgeschlagen wie in der Wirkungskette");
        var fleece=v.RuleOffers.Single();
        var data=ValleyStore.Encode(v);
        Check(ValleyStore.Encode(ValleyStore.Decode(data)).SequenceEqual(data)&&ValleyStore.Decode(data).RuleOffers.Single()==fleece,"Vliesvorschlag nach dem Laden");
        var book=v.S.Rules!;
        foreach(var bad in new[]{fleece with{Units=0},fleece with{Units=RuleBook.MaxFleece+1,Cost=Euro.Round((RuleBook.MaxFleece+1)*FrostLedger.Fee)},
            fleece with{Cost=fleece.Cost+1},fleece with{Site=first},fleece with{Item="tomato"},fleece with{Price=1},fleece with{Action="water"}}){
            book.Offers![0]=bad;
            Check(Refused(v),"Beschädigter Vliesvorschlag beim Laden: "+bad);
        }
        book.Offers![0]=fleece;
        Check(!Refused(v),"Gültiger Stand nach den Gegenproben");

        // Liegt inzwischen Vlies von Hand, reicht weniger: Der Vorschlag wird nicht ausgeführt und entfällt zur vollen Stunde.
        var handy=Reload(v);
        Check(handy.LayFleece(1).Ok,"Vlies von Hand über das gefährdetste Beet");
        int rest=Need(handy);
        decimal paid=handy.F.Money;
        Check(rest<need&&handy.ConfirmRuleOffer("fleece",0) is {Ok:false} less&&
            less.Message==(rest==0?"Heute Nacht fällt kein Beet ohne Vlies mehr unter seine Frostgrenze. Der Vorschlag entfällt.":
                $"Inzwischen reicht Vlies über {(rest==1?"1 Beet":$"{rest} Beete")}. Der Vorschlag entfällt.")&&handy.F.Money==paid,
            "Überholter Vliesvorschlag nicht ausgeführt");
        handy.CheckRules();
        Check(handy.RuleOffers.Count==0&&handy.RuleLog[^1] is {Act:"no"} gone&&gone.Text.StartsWith("Vorschlag entfällt: ",StringComparison.Ordinal),"Überholter Vliesvorschlag entfallen");

        // Bestätigt: dasselbe Vlies wie von Hand, alle gefährdeten Beete darunter, nicht doppelt.
        var yes=v.ConfirmRuleOffer("fleece",0);
        Check(yes.Ok&&v.F.Money==money-hand.Cost&&v.FleecePaid==hand.Cost&&v.F.Log.Expense["Vlies"]==hand.Cost&&
            hand.Sites.All(v.Fleeced)&&v.F.Tiles.All(t=>!v.FrostThreat(t)||v.Fleeced(t.Id))&&v.RuleOffers.Count==0&&
            v.RuleLog[^1] is {Act:"yes"} done&&done.Spent==hand.Cost&&!v.ConfirmRuleOffer("fleece",0).Ok,"Vlies gelegt");

        // Selbst mit 3 € am Tag: Vlies über das gefährdetste Beet, der Rest wird ein Vorschlag.
        var self=before;
        Check(self.AddRule("frost",1,2,"auto",3).Ok&&self.FarmRules[^1].Budget==3,"Frostregel selbst bis 3 €");
        decimal cash=self.F.Money;
        Check(self.CheckRules()==1&&self.RuleLog[^1] is {Act:"auto"} auto&&auto.Spent==FrostLedger.Fee&&self.F.Money==cash-FrostLedger.Fee&&
            self.Fleeced(hand.Sites[0])&&self.FleecePaid==FrostLedger.Fee&&self.RuleOffers.Count==0,"Selbst gelegt bis zum Kostenlimit");
        int left=Need(self);
        Check(left>=1&&self.CheckRules()==1&&self.RuleLog[^1] is {Act:"ask"} next&&self.RuleOffers.SingleOrDefault() is {Action:"fleece"} more&&more.Units==left&&
            self.F.Money==cash-FrostLedger.Fee,"Rest als Vorschlag, Kostenlimit gehalten");
        Check(!Refused(self)&&Reload(self).RuleOffers.Single()==self.RuleOffers.Single(),"Selbst und Vorschlag nach dem Laden");
        return "Frost meldet gefährdete Beete und schlägt Vlies wie die Wirkungskette vor, selbst bis zum Kostenlimit, Rest als Vorschlag, überholt entfallen";
    }

    static Valley Reload(Valley v)=>ValleyStore.Decode(ValleyStore.Encode(v));
    static bool Refused(Valley v){
        try{ValleyStore.Decode(ValleyStore.Encode(v));return false;}
        catch(InvalidDataException){return true;}
    }
    // Füllt das Lager am Haus und im Korb mit Chargen einer Ware, bis es mindestens zu share Prozent belegt ist.
    // Eine Charge fasst höchstens die Ernte eines Beets.
    static void Fill(Valley v,string k,int q,int share){
        int most=Planting.For(Valley.Content.Goods[k],1).Yield+Valley.YieldRoom(k);
        while(v.Stock*100<share*v.Capacity){
            bool bag=v.F.Free(false)==0;
            int n=Math.Min(most,v.F.Free(bag));
            Check(n>0,"Lager voll, bevor die Grenze erreicht ist");
            (bag?v.F.Bag:v.F.House)[k][q]+=n;
            v.S.Lots.Add(new(v.F.Next++,k,q,n,v.F.Day,v.F.Day+Valley.ShelfLife(k)-1));
        }
    }

    // Volles Lager (Abschnitt 6 des Entwicklungsauftrags): Ab der Grenze schlägt die Regel vor, die Ware mit dem meisten
    // freien Vorrat in der eigenen Küche einzukochen, sonst sie auf dem Markt zu verkaufen, so viel wie ein Gang trägt
    // und zum Preis wie von Hand. Selbst handelt sie dabei nie. Ware für einen laufenden Liefervertrag bleibt liegen.
    static string Room(){
        const string k="cucumber";const int q=1;
        var name=Valley.Content.Goods[k].Name;
        var v=Valley.Create(263);v.F.Money=300;
        Fill(v,k,q,92);
        Check(v.AddRule("store",90,2,"auto") is {Ok:false} self&&self.Message.Contains("nur vor",StringComparison.Ordinal)&&v.S.Rules==null,
            "Selbst gibt es beim Lager nicht");
        Check(v.AddRule("store",90,2,"ask").Ok&&!v.SetRuleMode(v.FarmRules[^1].Id,"auto").Ok,"Lagerregel mit Vorschlag");
        string id=v.FarmRules[^1].Id;
        int n=Math.Min(v.AvailableStock(k,q),v.TransportLimit(false));
        var hand=v.Offer(v.Market.Id,k,q,n);
        Check(hand!=null&&hand.Units==n&&n>1,"Verkauf von Hand möglich");
        Check(v.CheckRules()==1&&v.RuleOffers.SingleOrDefault() is {Action:"sell",Item:k,Grade:q,Cost:0} sale&&sale.Site==v.Market.Id&&
            sale.Units==n&&sale.Price==hand!.Price&&sale.Text==$"{n} × {name} in Güte A auf dem Markt verkaufen für {Euro.Show(hand.Price)}"&&
            v.RuleLog[^1] is {Act:"ask"} ask&&ask.Rule==id&&v.Player.Jobs.Count==0,"Verkauf vorgeschlagen wie von Hand");
        var offer=v.RuleOffers.Single();
        var data=ValleyStore.Encode(v);
        Check(ValleyStore.Encode(ValleyStore.Decode(data)).SequenceEqual(data)&&ValleyStore.Decode(data).RuleOffers.Single()==offer,"Verkaufsvorschlag nach dem Laden");
        var book=v.S.Rules!;
        foreach(var bad in new[]{offer with{Price=0},offer with{Grade=3},offer with{Units=0},offer with{Cost=1},offer with{Action="cook"},offer with{Item="rain"}}){
            book.Offers![0]=bad;
            Check(Refused(v),"Beschädigter Verkaufsvorschlag beim Laden: "+bad);
        }
        book.Offers![0]=offer;
        v.FarmRules[^1].Mode="auto";
        Check(Refused(v),"Lagerregel mit Selbst beim Laden");
        v.FarmRules[^1].Mode="ask";
        Check(!Refused(v),"Gültiger Stand nach den Gegenproben");

        // Beschäftigt: Nichts wird verkauft, der Vorschlag bleibt.
        decimal money=v.F.Money;int stock=v.Stock;
        Cell? at=null;
        for(int z=0;z<=10&&at==null;z+=2)for(int x=-2;x<=10&&at==null;x+=2)if(v.Order("hoe",new(x,z)).Ok)at=new(x,z);
        Check(at!=null&&v.ConfirmRuleOffer("sell",v.Market.Id) is {Ok:false} busy&&busy.Message=="Schließe zuerst deine Arbeit ab."&&
            v.RuleOffers.Single()==offer&&v.F.Money==money&&v.Stock==stock,"Beschäftigt nicht verkauft");
        v.Cancel();
        for(int i=0;v.Busy;i++){Check(i<4000,"Abbruch endet nicht");v.Advance(.4);}
        Check(v.Player.Jobs.Count==0&&v.RuleOffers.Single()==offer,"Arbeit abgebrochen, Vorschlag offen");

        var yes=v.ConfirmRuleOffer("sell",v.Market.Id);
        Check(yes.Ok&&v.RuleOffers.Count==0&&v.RuleLog[^1] is {Act:"yes",Spent:0} done&&done.Deed==offer.Text&&v.Player.Jobs.Any(j=>j.Tool=="sell")&&
            !v.ConfirmRuleOffer("sell",v.Market.Id).Ok,"Bestätigt über den Verkauf von Hand: "+yes.Message);
        for(int i=0;v.Busy;i++){Check(i<4000,"Verkauf endet nicht");v.Advance(.4);}
        Check(v.F.Money==money+offer.Price&&v.Stock==stock-n,$"Verkauft zum genannten Preis ({v.F.Money} statt {money+offer.Price})");

        // Abbruch am nächsten Tag: Fällt das Lager unter die Grenze, wird nichts ausgeführt, und zur vollen Stunde entfällt der Vorschlag.
        var close=v.Finish();Check(close.Ok,close.Message);v=Reload(v);
        Fill(v,k,q,92);
        Check(v.CheckRules()==1&&v.RuleOffers.SingleOrDefault() is {Action:"sell"},"Neuer Verkaufsvorschlag");
        offer=v.RuleOffers.Single();
        while(v.Stock*100>=90*v.Capacity){
            var trade=v.Offer(v.Market.Id,k,q,v.TransportLimit(false));
            Check(trade!=null,"Von Hand verkaufen");
            Work(v,v.Ship(trade!));
        }
        money=v.F.Money;stock=v.Stock;
        Check(v.ConfirmRuleOffer("sell",v.Market.Id) is {Ok:false} low&&low.Message.StartsWith("Das Lager ist inzwischen zu ",StringComparison.Ordinal)&&
            low.Message.EndsWith("die Grenze ist 90 %. Der Vorschlag entfällt.",StringComparison.Ordinal)&&v.F.Money==money&&v.Stock==stock&&v.Player.Jobs.Count==0,
            "Überholter Verkauf nicht ausgeführt");
        v.CheckRules();
        Check(v.RuleOffers.Count==0&&v.RuleLog[^1] is {Act:"no",Spent:0} gone&&gone.Deed==offer.Text&&
            gone.Text.StartsWith("Vorschlag entfällt: Das Lager ist inzwischen zu ",StringComparison.Ordinal),"Überholter Verkauf entfällt");

        // Eigene Küche: Die Regel schlägt vor, Gurken einzukochen, über denselben Befehl wie das Fenster Einkochküche.
        var c=Valley.Create(263);c.F.Money=300;
        Check(c.Build("kitchen",new(4,3)).Ok,"Küche gebaut");
        int kitchen=c.S.Workshops.Single().Id;
        var jar=Valley.Atlas.Profiles[k].Process!;
        var g=Valley.Content.Goods[jar.Key];
        Fill(c,k,q,92);
        Check(c.AddRule("store",90,1,"ask").Ok&&c.CheckRules()==1&&c.RuleOffers.SingleOrDefault() is {Action:"cook",Grade:q,Price:0} cook&&
            cook.Site==kitchen&&cook.Item==jar.Key&&cook.Units==g.Count&&cook.Cost==g.Cost&&
            cook.Text==$"{g.Count} × {name} in Güte A zu {g.Name} einkochen für {Euro.Show(g.Cost)}","Einkochen vorgeschlagen");
        offer=c.RuleOffers.Single();
        c=Reload(c);
        decimal till=c.F.Money;int free=c.AvailableStock(k,q);
        var ok=c.ConfirmRuleOffer("cook",kitchen);
        Check(ok.Ok&&c.RuleOffers.Count==0&&c.Player.Jobs.Any(j=>j.Tool=="cook")&&c.RuleLog[^1] is {Act:"yes"} cooked&&cooked.Spent==g.Cost,
            "Bestätigt über das Einkochen: "+ok.Message);
        for(int i=0;c.Busy;i++){Check(i<4000,"Einkochen endet nicht");c.Advance(.4);}
        Check(c.F.Kitchen.Count==1&&c.F.Kitchen[0].K==jar.Key&&c.F.Money==till-g.Cost&&c.AvailableStock(k,q)==free-g.Count,"Glas am Herd");

        // Liefervertrag über dieselbe Ware in dieser Güte: Die Regel meldet sich, schlägt aber nichts dafür vor.
        var d=Valley.Create(263);d.F.Money=300;
        var terms=d.DealQuote(k);
        Check(terms.Grade<=q&&d.SignDeal(terms).Ok,"Liefervertrag über "+name);
        Fill(d,k,q,92);
        Check(d.AddRule("store",90,1,"ask").Ok&&d.CheckRules()==1&&d.RuleOffers.Count==0&&d.RuleLog[^1].Act==null,"Vertragsware bleibt liegen");
        return "volles Lager schlägt Verkauf zum Preis von Hand oder Einkochen vor, nie selbst, überholt entfallen, Vertragsware bleibt";
    }

    // Saatvorrat mit Handlung: Die Regel setzt die Saat der Kultur auf den meisten Beeten bis zu ihrer Grenze auf die
    // Einkaufsliste des Fachmarkts, als Vorschlag oder selbst. Gekauft wird dabei nichts. Steht die Menge schon auf der
    // Liste oder wächst nichts, bleibt es bei der Meldung.
    // Abbruch: Ein Vorschlag, dessen Auslöser nicht mehr zutrifft, wird nicht ausgeführt und entfällt zur nächsten vollen Stunde.
    static string Stale()
    {
        var v=Valley.Create(264);v.F.Money=400;
        Cell? at=null;
        for(int z=0;z<=10&&at==null;z+=2)for(int x=-2;x<=10&&at==null;x+=2){
            var c=new Cell(x,z);var r=v.Order("hoe",c);
            if(!r.Ok)continue;
            Work(v,r);at=c;
        }
        Check(at!=null,"Kein Beet für den Abbruch");
        Work(v,v.Order("sow",at!.Value,"radish"));
        var bed=v.F.Find(v.At(at.Value)!.Id)!;
        int wet=v.Game.Moisture(bed),limit=Math.Clamp(wet+5,5,95);
        Check(wet<limit,$"Beet zu feucht für die Probe ({wet} %)");
        Check(v.AddRule("dry",limit,1,"ask").Ok&&v.CheckRules()==1,"Gießregel meldet sich");
        var offer=v.RuleOffers.SingleOrDefault();
        Check(offer is {Action:"water"}&&offer.Site==bed.Id,"Gießvorschlag");
        // Von Hand gießen, bis das Beet über der Grenze liegt. Die Bestätigung führt dann nichts mehr aus.
        for(int n=0;v.Game.Moisture(bed)<limit;n++){Check(n<6,"Gießen von Hand hebt die Feuchte nicht");Work(v,v.Order("water",at.Value));}
        int moist=v.Game.Moisture(bed),jobs=v.Player.Jobs.Count,log=v.RuleLog.Count;decimal money=v.F.Money;
        var no=v.ConfirmRuleOffer("water",bed.Id);
        Check(!no.Ok&&no.Message==$"Beet {bed.Id} hat inzwischen {moist} % Feuchte, die Grenze ist {limit} %. Der Vorschlag entfällt."&&
            v.RuleOffers.Count==1&&v.Player.Jobs.Count==jobs&&v.RuleLog.Count==log&&v.F.Money==money,$"Überholter Gießvorschlag nicht ausgeführt: {no.Message}");
        Check(Reload(v).ConfirmRuleOffer("water",bed.Id) is {Ok:false},"Auch nach dem Laden nicht ausgeführt");
        v.CheckRules();
        Check(v.RuleOffers.Count==0&&v.RuleLog[^1] is {Act:"no",Spent:0} gone&&gone.Deed==offer!.Text&&gone.Site==bed.Id&&
            gone.Text==$"Vorschlag entfällt: Beet {bed.Id} hat inzwischen {moist} % Feuchte, die Grenze ist {limit} %.","Entfällt zur vollen Stunde");
        v=Reload(v);
        Check(v.RuleOffers.Count==0&&v.RuleLog[^1].Act=="no","Nach dem Laden entfallen");
        // Saatvorrat: Der Vorschlag für die Einkaufsliste entfällt, wenn inzwischen genug Saat gekauft ist.
        int seeds=v.F.Seeds.Values.Sum(),want=seeds+3;
        Check(v.AddRule("seeds",want,1,"ask").Ok&&v.CheckRules()==1&&v.RuleOffers.SingleOrDefault() is {Action:"list",Item:"radish"},"Saatvorschlag");
        // Gegenprobe: Solange der Auslöser zutrifft, bleibt der Vorschlag über die volle Stunde offen.
        v.CheckRules();
        Check(v.RuleOffers.Count==1&&v.RuleLog[^1].Act=="ask","Gültiger Vorschlag bleibt offen");
        while(v.F.Seeds.Values.Sum()<want)Work(v,v.Buy("radish",1));
        var listed=v.S.Retail?.List.ToList()??[];
        var late=v.ConfirmRuleOffer("list",0);
        Check(!late.Ok&&late.Message.StartsWith($"Im Vorrat liegen inzwischen {v.F.Seeds.Values.Sum()} Samen, die Grenze ist {want}.",StringComparison.Ordinal)&&
            (v.S.Retail?.List??[]).SequenceEqual(listed)&&v.RuleOffers.Count==1,$"Überholter Saatvorschlag nicht ausgeführt: {late.Message}");
        v.CheckRules();
        Check(v.RuleOffers.Count==0&&v.RuleLog[^1] is {Act:"no"} seedGone&&seedGone.Text.StartsWith("Vorschlag entfällt: Im Vorrat liegen inzwischen",StringComparison.Ordinal),
            "Saatvorschlag entfällt");
        return "überholte Gieß- und Saatvorschläge nicht ausgeführt und zur vollen Stunde mit Eintrag entfallen, gültige bleiben";
    }

    static string SeedList(){
        var v=Valley.Create(263);v.F.Money=400;
        Check(v.AddRule("seeds",10,1,"ask").Ok&&v.FarmRules[0].Mode=="ask","Saatregel mit Vorschlag");
        foreach(var k in v.F.Seeds.Keys.ToList())v.F.Seeds[k]=0;
        v.CheckRules();
        Check(v.RuleLog.Count==1&&v.RuleLog[0].Act==null&&v.RuleOffers.Count==0,"Ohne Beet nur die Meldung");
        // Zwei Beete Radieschen, eines Möhren: Die Liste bekommt Radieschen.
        var sown=new List<string>();
        for(int z=0;z<=12&&sown.Count<3;z+=2)for(int x=-2;x<=12&&sown.Count<3;x+=2){
            var c=new Cell(x,z);var r=v.Order("hoe",c);
            if(!r.Ok)continue;
            Work(v,r);
            string k=sown.Count<2?"radish":"carrot";
            if(v.F.Seeds.GetValueOrDefault(k)<1)Work(v,v.Buy(k,1));
            Work(v,v.Order("sow",c,k));
            sown.Add(k);
        }
        Check(sown.Count==3,"Drei Beete gesät");
        var close=v.Finish();Check(close.Ok,close.Message);v=Reload(v);
        decimal money=v.F.Money;int seeds=v.F.Seeds.Values.Sum(),want=10-seeds;
        var listBefore=v.S.Retail?.List.ToList()??[];
        v.CheckRules();
        var offer=v.RuleOffers.SingleOrDefault();
        Check(seeds<10&&offer is {Action:"list",Item:"radish",Site:0,Cost:0}&&offer.Units==Math.Clamp(want,1,Valley.RangeGoods["radish"].Shelf)&&
            v.RuleLog[^1].Act=="ask"&&v.RuleLog[^1].Deed==offer.Text&&
            (v.S.Retail?.List??[]).SequenceEqual(listBefore),$"Vorschlag für Radieschen: {offer?.Text}");
        v=Reload(v);
        Check(v.RuleOffers.SingleOrDefault() is {Item:"radish"} again&&again.Units==offer!.Units,"Vorschlag übersteht das Laden");
        var yes=v.ConfirmRuleOffer("list",0);
        Check(yes.Ok&&v.S.Retail!.List.Single(l=>l.Key=="radish").Units==offer.Units&&v.F.Money==money&&v.F.Seeds.Values.Sum()==seeds&&
            v.RuleOffers.Count==0&&v.RuleLog[^1].Act=="yes","Bestätigt: auf der Liste, nichts gekauft");
        Check(!v.ConfirmRuleOffer("list",0).Ok,"Kein zweites Bestätigen");
        v=Reload(v);
        close=v.Finish();Check(close.Ok,close.Message);v=Reload(v);
        v.CheckRules();
        Check(v.RuleOffers.Count==0&&v.RuleLog[^1] is {Act:null,Day:var d}&&d==v.F.Day,"Steht schon auf der Liste: nur die Meldung");
        // Selbst: Ist die Liste wieder leer, schreibt die Regel sie ohne Rückfrage und ohne Kosten.
        Check(v.SaveBasket(Array.Empty<BasketLine>()).Ok&&v.SetRuleMode(v.FarmRules[0].Id,"auto").Ok,"Liste geleert, Regel handelt selbst");
        close=v.Finish();Check(close.Ok,close.Message);v=Reload(v);
        money=v.F.Money;
        v.CheckRules();
        Check(v.RuleOffers.Count==0&&v.RuleLog[^1] is {Act:"auto",Spent:0}&&v.S.Retail!.List.Single(l=>l.Key=="radish").Units>=1&&v.F.Money==money,
            "Selbst auf die Liste, ohne Kosten");
        v=Reload(v);
        Check(v.S.Retail!.List.Any(l=>l.Key=="radish"),"Liste nach dem Laden");
        return $"Saat für {offer.Units} Samen auf die Einkaufsliste vorgeschlagen, bestätigt und selbst gesetzt, ohne Kauf, mit Liste nur gemeldet";
    }

    // Ein voller Tag im Verlauf: Gekürzt werden nur frühere Tage. Ein Eintrag von heute, der beim Kürzen herausfiele,
    // ließe eine Regel über ihr Tageslimit melden oder über ihr Kostenlimit zahlen (Hinweis aus der Logikprüfung).
    static string FullDay(){
        var v=Valley.Create(263);v.F.Money=400;
        Check(RuleBook.MaxLog>=RuleBook.MaxRules*3*2,"Der Verlauf fasst einen vollen Tag");
        var close=v.Finish();Check(close.Ok,close.Message);
        Check(v.AddRule("cash",1000).Ok&&v.AddRule("cash",900).Ok,"Zwei Kassenregeln");
        var book=v.S.Rules!;int day=v.F.Day;
        for(int i=0;i<5;i++)book.Log.Add(new(day-1,600+i,"r1","Gestern",0));
        // Heute: die gezählte Meldung von r1 zuerst, danach Verwerfungen, zusammen ein Eintrag weniger als ein voller Tag.
        book.Log.Add(new(day,1,"r1","Regel: früh am Tag",0));
        for(int i=0;i<RuleBook.MaxRules*3*2-2;i++)book.Log.Add(new(day,2+i,"r2","Vorschlag verworfen: Beet 1 gießen.",0){Act="no",Deed="Beet 1 gießen"});
        int fired=v.CheckRules();
        Check(fired==1&&book.Log.Count==RuleBook.MaxRules*3*2&&book.Log.All(e=>e.Day==day)&&book.Log[0].Text=="Regel: früh am Tag"&&
            book.Log[^1].Rule=="r2"&&book.Log[^1].Act==null,$"Nur frühere Tage gekürzt: {fired} gemeldet, {book.Log.Count} Einträge");
        for(int h=0;h<3;h++){v.F.Money-=10;Check(v.CheckRules()==0,"Tageslimit bleibt nach dem Kürzen");}
        v=Reload(v);
        Check(v.RuleLog.Count==RuleBook.MaxRules*3*2&&v.CheckRules()==0,"Voller Tag nach dem Laden");
        return "voller Tag im Verlauf ohne Verlust heutiger Einträge";
    }

    // Liefervertrag (BP-066.06): Die Regel meldet die nächste Lieferung, sobald sie in höchstens so vielen Tagen fällig ist
    // und der freie Vorrat in der Vertragsgüte nicht reicht. Ohne Vertrag, zu früh und mit genug Ware bleibt sie still.
    // Sie meldet nur und bucht nichts: Kasse, Vorrat und Vertrag bleiben unberührt.
    static string Deal(){
        const string k="tomato";
        var v=Valley.Create(263);v.F.Money=200;
        Check(!v.AddRule("deal",-1).Ok&&!v.AddRule("deal",7).Ok&&!v.AddRule("deal",2,1,"ask").Ok&&!v.AddRule("deal",2,1,"auto",10).Ok,
            "Ungültige Vertragsregeln");
        Check(v.AddRule("deal",2).Ok&&Valley.RuleTitle(v.FarmRules[^1])=="Vertragsware fehlt 2 Tage vorher"&&
            Valley.RuleTitle(new FarmRule{Trigger="deal",Limit=0})=="Vertragsware fehlt am Liefertag"&&
            Valley.RuleTitle(new FarmRule{Trigger="deal",Limit=1})=="Vertragsware fehlt 1 Tag vorher","Vertragsregel");
        string id=v.FarmRules[^1].Id;
        Check(v.CheckRules()==0,"Ohne Vertrag still");
        var q=v.DealQuote(k);
        Check(v.SignDeal(q).Ok&&v.Deal!.Next-v.F.Day==Valley.DealLead&&v.CheckRules()==0,"Drei Tage vor der Lieferung still");
        int Today(Valley x)=>x.RuleLog.Count(e=>e.Rule==id&&e.Day==x.F.Day);
        var close=v.Finish();Check(close.Ok,close.Message);v=Reload(v);
        decimal money=v.F.Money;int stock=v.DealStock(k,q.Grade),next=v.Deal!.Next;
        v.CheckRules();
        var hit=v.RuleLog.LastOrDefault(e=>e.Rule==id);
        Check(v.Deal.Next-v.F.Day==2&&Today(v)==1&&hit!=null&&hit.Day==v.F.Day&&hit.Act==null&&
            hit.Text.Contains($"{q.Units} {Valley.Content.Goods[k].Name}",StringComparison.Ordinal)&&hit.Text.Contains("in 2 Tagen fällig, im Vorrat liegen nur 0.",StringComparison.Ordinal),
            "Meldung zwei Tage vorher: "+hit?.Text);
        v.CheckRules();
        Check(Today(v)==1&&v.F.Money==money&&v.DealStock(k,q.Grade)==stock&&v.Deal.Next==next&&v.Deal.Done==0,"Ein Befund je Tag, nichts gebucht");
        v=Reload(v);
        Check(v.FarmRules.Single(r=>r.Id==id) is {Trigger:"deal",Limit:2}&&Today(v)==1,"Nach dem Laden gleich");
        // Genug Ware in der Vertragsgüte: Die Regel schweigt am Tag vor der Lieferung.
        var lots=Valley.Content.Goods[k];
        int most=Planting.For(lots,1).Yield+Valley.YieldRoom(k);
        for(int n=q.Units;n>0;n-=most){
            v.F.Bag[k][q.Grade]+=Math.Min(most,n);
            v.S.Lots.Add(new(v.F.Next++,k,q.Grade,Math.Min(most,n),v.F.Day,v.F.Day+Valley.ShelfLife(k)-1));
        }
        close=v.Finish();Check(close.Ok,close.Message);v=Reload(v);
        v.CheckRules();
        Check(v.Deal!.Next-v.F.Day==1&&v.DealStock(k,q.Grade)>=q.Units&&Today(v)==0,"Mit genug Ware still");
        return "fehlende Vertragsware zwei Tage vor der Lieferung gemeldet, ohne Buchung, mit genug Ware still";
    }
    static Valley Night(Valley v){Check(v.Finish().Ok,"Nacht");v.FlushNotes();return Reload(v);}
    // Bis zur nächsten vollen Stunde. Danach hat jede Regel genau einmal geprüft.
    static void NextHour(Valley v){int hour=(int)(v.F.Minutes/60);for(int i=0;(int)(v.F.Minutes/60)==hour&&i<400;i++)v.Advance(1);}

    // Ausfall im Team: Tomke (Teilzeit) ist morgen krank. Die Regel schlägt die Aushilfe vor, die das Fenster Personal
    // vorschlägt, bucht sie bis zum Kostenlimit selbst und bucht nichts doppelt.
    static string Cover()
    {
        var v=Valley.Create(263);v.F.Money=500;
        Check(v.Engage("tomke",Contract.Teilzeit).Ok,"Tomke eingestellt");
        Check(!v.AddRule("absent",1).Ok&&!v.AddRule("absent",37).Ok&&!v.AddRule("absent",24,1,"auto",201).Ok,"Ungültige Ausfallregeln");
        v=Night(v);
        var tomke=v.Employee("tomke")!;tomke.Sick=3;
        Check(v.Engage("enno",Contract.Aushilfe).Ok,"Enno auf Abruf");
        var start=ValleyStore.Encode(v);
        var plan=v.CoverFor(tomke)!;
        Check(plan is {Day:3,Start:480,Why:"Krank"}&&plan.Key=="enno","Vorschlag des Fensters Personal");

        // Melden: die Meldung nennt den Vorschlag wie das Fenster Personal.
        Check(v.AddRule("absent",36).Ok,"Ausfallregel");
        NextHour(v);
        var told=v.Notices.FirstOrDefault(n=>n.Text.StartsWith("Regel: Tomke Harms fehlt morgen ab 08:00 Uhr (Krank)",StringComparison.Ordinal));
        Check(told!=null&&told.Text.EndsWith(v.CoverNote(tomke),StringComparison.Ordinal)&&v.RuleOffers.Count==0,"Meldung mit Vorschlag · "+(told?.Text??"keine"));

        // Vorschlagen: ein Vorschlag je Person, auch mit zwei Regeln, über Speichern und Laden.
        v=ValleyStore.Decode(start);tomke=v.Employee("tomke")!;
        Check(v.AddRule("absent",36,1,"ask").Ok&&v.AddRule("absent",30,1,"ask").Ok,"Zwei Vorschlagsregeln");
        NextHour(v);
        var offer=v.RuleOffers.SingleOrDefault();
        Check(offer is {Action:"cover",Site:0,Person:"tomke"}&&offer.Cost==plan.Cost&&
            offer.Text==$"Enno vertritt Tomke am Mi von 08:00 bis 12:00 Uhr für {Euro.Show(plan.Cost)}","Ein Vorschlag · "+(offer?.Text??"keiner"));
        v=Reload(v);tomke=v.Employee("tomke")!;
        Check(v.RuleOffers.Single().Person=="tomke"&&!v.ConfirmRuleOffer("cover",0).Ok,"Vorschlag nach dem Laden, nur mit Person");
        decimal cash=v.F.Money;
        var yes=v.ConfirmRuleOffer("cover",0,"tomke");
        Check(yes.Ok&&v.StandInBy(tomke)?.Key=="enno"&&v.Employee("enno")!.Booked==new Booking(3,480,plan.Minutes)&&v.F.Money==cash&&
            v.RuleOffers.Count==0&&v.RuleLog[^1] is {Act:"yes"} done&&done.Spent==plan.Cost,"Bestätigt und gebucht · "+yes.Message);
        int before=v.RuleLog.Count;
        NextHour(v);
        Check(v.RuleLog.Count==before&&v.RuleOffers.Count==0,"Nach der Buchung meldet sich keine Regel mehr");

        // Selbst: unter dem Kostenlimit wird es ein Vorschlag mit Grund, darüber bucht die Regel selbst, genau einmal.
        v=ValleyStore.Decode(start);
        Check(v.AddRule("absent",36,1,"auto",10).Ok,"Selbst bis 10 €");
        NextHour(v);
        Check(v.RuleOffers.Count==1&&v.Notices.Any(n=>n.Text.Contains("Selbst ging es nicht: Das Kostenlimit von 10 € für heute reicht nicht.",StringComparison.Ordinal)),
            "Zu teuer wird ein Vorschlag");
        v=ValleyStore.Decode(start);tomke=v.Employee("tomke")!;
        Check(v.AddRule("absent",36,1,"auto",100).Ok&&v.AddRule("absent",30,1,"ask").Ok,"Selbst bis 100 € und eine zweite Regel");
        NextHour(v);
        Check(v.StandInBy(tomke)?.Key=="enno"&&v.RuleOffers.Count==0&&v.RuleLog.Count(e=>e.Act=="auto"&&e.Spent==plan.Cost)==1&&
            v.Crew.Count(c=>c.Booked!=null)==1,"Selbst gebucht, nichts doppelt");
        v=Reload(v);
        Check(v.StandInBy(v.Employee("tomke")!)?.Key=="enno","Nach dem Laden gebucht");

        // Ein Vertretungsvorschlag ohne Person ist ungültig.
        var damaged=ValleyStore.Decode(start);
        Check(damaged.AddRule("absent",36,1,"ask").Ok,"Regel für die Probe");
        NextHour(damaged);
        damaged.S.Rules!.Offers![0]=damaged.S.Rules.Offers[0] with{Person=null};
        bool refused=false;
        try{ValleyStore.Encode(damaged);}catch(InvalidDataException){refused=true;}
        Check(refused,"Vertretung ohne Person beim Speichern abgelehnt");
        return "Ausfall gemeldet, als Vertretung vorgeschlagen und bestätigt, selbst gebucht bis zum Kostenlimit, nichts doppelt";
    }

    // Zweite Stufe: Vorschlag mit Bestätigung, selbst ausgeführt bis zum Kostenlimit, nichts doppelt.
    static string Actions()
    {
        var v=Valley.Create(264);v.F.Money=400;
        Cell? at=null;
        for(int z=0;z<=10&&at==null;z+=2)for(int x=-2;x<=10&&at==null;x+=2){
            var c=new Cell(x,z);var r=v.Order("hoe",c);
            if(!r.Ok)continue;
            Work(v,r);at=c;
        }
        Check(at!=null,"Kein Beet für die Handlung");
        Work(v,v.Order("sow",at!.Value,"radish"));
        var bed=v.F.Find(v.At(at.Value)!.Id)!;
        int wet=v.Game.Moisture(bed);
        Check(wet<90,$"Beet zu feucht für die Probe ({wet} %)");

        Check(!v.AddRule("cash",90,1,"ask").Ok&&!v.AddRule("store",90,1,"auto").Ok&&!v.AddRule("dry",90,1,"later").Ok&&!v.AddRule("dry",90,1,"ask",5).Ok&&
            !v.AddRule("well",20,1,"auto",201).Ok&&v.S.Rules==null,"Ungültige Arbeitsweisen abgelehnt");
        Check(v.AddRule("dry",95,1,"ask").Ok&&v.AddRule("dry",90,1,"ask").Ok,"Zwei Vorschlagsregeln für dasselbe Beet");
        Check(v.CheckRules()==2&&v.RuleOffers.Count==1&&v.RuleOffers[0] is {Rule:"r1",Action:"water"} offer&&offer.Site==bed.Id&&
            v.RuleLog[0].Act=="ask"&&v.RuleLog[1].Act==null&&v.Player.Jobs.Count==0,"Ein Vorschlag, kein doppelter, noch kein Auftrag");

        var data=ValleyStore.Encode(v);
        Check(ValleyStore.Encode(ValleyStore.Decode(data)).SequenceEqual(data)&&ValleyStore.Decode(data).RuleOffers.Count==1,"Vorschlag nach dem Laden");

        Check(v.ConfirmRuleOffer("water",bed.Id).Ok&&v.RuleOffers.Count==0&&v.Player.Jobs.Count>0&&v.RuleLog[^1].Act=="yes"&&
            !v.ConfirmRuleOffer("water",bed.Id).Ok,"Bestätigt über den Gießbefehl");
        for(int i=0;v.Busy;i++){Check(i<4000,"Gießen endet nicht");v.Advance(.4);}
        Check(v.Game.Moisture(bed)>wet,"Beet gegossen");

        // Brunnen in einer Trockenzeit: 15 l fehlen, die Lieferung kostet 4,50 €.
        var d=v.S.Dry??=new DryLedger();
        d.Rule=1;d.Table=60;v.S.Water.Well=12m;
        var quote=v.WaterOffer(v.WaterOffer(1).Room);
        Check(quote is {Ok:true,Litres:15}&&quote.Cost==4.50m,$"Wasserangebot {quote.Litres} l {quote.Cost} {quote.Reason}");
        Check(v.AddRule("well",20,2,"auto",4).Ok&&v.CheckRules()==1&&v.RuleOffers.Count==1&&v.RuleOffers[0] is {Action:"delivery",Litres:15,Cost:4.50m}&&
            v.RuleLog[^1].Act=="ask"&&v.S.Water.Well==12m,"Über dem Kostenlimit nur ein Vorschlag");
        Check(v.DropRuleOffer("delivery",0).Ok&&v.RuleOffers.Count==0&&v.RuleLog[^1].Act=="no","Vorschlag verworfen");
        Check(v.SetRuleMode("r3","auto",10).Ok&&!v.SetRuleMode("r3","auto",10).Ok&&!v.SetRuleMode("r3","ask",10).Ok,"Kostenlimit angehoben");
        decimal money=v.F.Money;v.S.Water.Well=10m;
        Check(v.CheckRules()==1&&v.RuleLog[^1] is {Act:"auto",Spent:4.50m}&&v.S.Water.Well==25m&&v.F.Money==money-4.50m&&d.Bought==15,
            "Selbst geliefert bis zum Kostenlimit");
        Check(v.AddRule("well",30,1,"auto",50).Ok&&v.CheckRules()==1&&v.RuleLog[^1].Act==null&&v.F.Money==money-4.50m&&d.Bought==15,
            "Zweite Regel liefert nicht doppelt");
        Check(v.CheckRules()==0&&v.RuleLog.Count(e=>e.Act=="auto")==1,"Keine Schleife");
        Check(v.SetRuleMode("r1",null).Ok&&v.FarmRules[0].Mode==null,"Zurück auf Melden");

        data=ValleyStore.Encode(v);
        Check(ValleyStore.Encode(ValleyStore.Decode(data)).SequenceEqual(data),"Arbeitsweisen nach dem Laden");
        v.FarmRules[0].Budget=5;
        bool refused=false;
        try{ValleyStore.Decode(ValleyStore.Encode(v));}catch(InvalidDataException){refused=true;}
        Check(refused,"Kostenlimit ohne eigene Handlung beim Laden");
        v.FarmRules[0].Budget=0;
        return "Vorschlag bestätigt und verworfen · selbst geliefert bis zum Kostenlimit · nichts doppelt";
    }
}
