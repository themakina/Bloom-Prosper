using static Tal.FarmFixtures;  // ↳ Verwendet die gemeinsamen Hofproben für Spielstände.
using Tal;  // ↳ Importiert Tal
using Bloom;  // ↳ Importiert Bloom

static class FishingTests  // ↳ Definiert die Klasse FishingTests
{  // ↳ Beginn von FishingTests
    static void Check(bool ok,string detail){  // ↳ Definiert die Aktion Check
        if(!ok)throw new InvalidOperationException("Teichprobe · "+detail);  // ↳ Lehnt die Eingabe mit InvalidOperationException ab, falls !ok
    }  // ↳ Ende von Check
    static void Do(Result r)=>Check(r.Ok,r.Message);  // ↳ Do liefert Check(r.Ok,r.Message)
    static void Done(Valley v){  // ↳ Definiert die Aktion Done
        int steps=0;  // ↳ Initialisiert steps mit 0
        while(v.Busy||v.Player.Next!=null||v.Helper.Next!=null){  // ↳ Wiederholt den Block, solange v.Busy||v.Player.Next!=null||v.Helper…
            Check(steps++<600,"Arbeit hängt");  // ↳ Prüft „Arbeit hängt“
            v.Advance(.5);  // ↳ Rückt die Simulation um .5 vor
        }  // ↳ Ende von while-Schleife
    }  // ↳ Ende von Done
    static void Reject(Valley v){  // ↳ Definiert die Aktion Reject
        try{ValleyStore.Encode(v);}  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
        catch(InvalidDataException){return;}  // ↳ Behandelt InvalidDataException
        throw new Exception("Ungültiger Besatz gespeichert");  // ↳ Lehnt die Eingabe mit Exception ab
    }  // ↳ Ende von Reject
    static void Work(Valley v,int id,string action,string key,int n=1){  // ↳ Definiert die Aktion Work
        Do(v.Fish(v.PreviewFishing(id,"fish_"+action,key,n)));Done(v);  // ↳ Ruft Do auf
    }  // ↳ Ende von Work

    static void Village(){  // ↳ Definiert die Aktion Village
        var v=Valley.Create(61);  // ↳ Initialisiert v mit Valley.Create(61)
        var site=v.S.Sites.Single(b=>b.Kind=="lake");  // ↳ Initialisiert site mit den eindeutigen Treffer aus v.S.Sites
        var p=v.PoolAt(site.Id)!;  // ↳ Initialisiert p mit v.PoolAt(site.Id)!
        Check(!v.Waters.Rod&&v.F.Money==32&&v.S.Sites.Count(b=>b.Owner==0)==2&&site.Owner==1,"Start");  // ↳ Prüft „Start“
        Check(!v.Dismantle(site.Id).Ok&&!v.PreviewFishing(site.Id,"fish_stock","carp").Ok,"Eigentum");  // ↳ Prüft „Eigentum“
        var plot=v.PreviewFishing(site.Id,"fish_catch","carp");  // ↳ Initialisiert plot mit v.PreviewFishing(site.Id,"fish_catch"…
        Check(!v.Fish(plot).Ok,"keine Gratisangel");  // ↳ Prüft „keine Gratisangel“
        Do(v.BuyRod());Check(!v.BuyRod().Ok&&v.F.Money==15.50m,"Einmalkauf");  // ↳ Ruft Do mit v.BuyRod() auf
        byte[] before=ValleyStore.Encode(v);  // ↳ Initialisiert before mit ValleyStore.Encode(v)
        var plan=v.PreviewFishing(site.Id,"fish_catch","carp");  // ↳ Initialisiert plan mit v.PreviewFishing(site.Id,"fish_catch"…
        Check(!v.Fish(plan with{Cost=0}).Ok&&ValleyStore.Encode(v).SequenceEqual(before),"Vorschau verändert Welt");  // ↳ Prüft „Vorschau verändert Welt“
        Do(v.Fish(plan));v.Advance(.8);v.Cancel();Done(v);  // ↳ Ruft Do mit v.Fish(plan) auf
        Check(p.Taken==0&&v.F.Money==15.50m&&!v.Busy,"Abbruch");  // ↳ Prüft „Abbruch“
        Do(v.Fish(plan));  // ↳ Ruft Do mit v.Fish(plan) auf
        for(int i=0;i<500&&v.Player.Work==0;i++)v.Advance(.2);  // ↳ Wiederholt den Schritt, solange i<500&&v.Player.Work==0
        Check(v.Player.Work>0,"Am Wasser");  // ↳ Prüft „Am Wasser“
        var other=Reload(v);int adult=p.Carp.Adults;  // ↳ Initialisiert other mit Reload(v)
        for(int i=0;i<100&&v.InHand==0;i++){v.Advance(.2);other.Advance(.2);}  // ↳ Wiederholt den Schritt, solange i<100&&v.InHand==0
        Check(v.InHand==1&&v.AvailableStock("carp",1)==0&&p.Carp.Adults==adult-1&&p.Taken==1&&  // ↳ Prüft „nur am Ufer gebucht“
            v.F.Money==12.35m&&v.Player.Jobs.Single().Tool=="deliver","nur am Ufer gebucht");  // ↳ Verknüpft die Teilausdrücke mit ==
        Check(AlbumTests.Recorded(v,"carp",v.S.Lots.Single(l=>l.K=="carp").Q,true),"Karpfen im Sammelbuch");  // ↳ Der erste Fang zählt schon am Ufer mit Tag und Güte (BP-090.05).
        v.Cancel();v=Reload(v);Done(v);Done(other);  // ↳ Ruft v.Cancel auf
        Check(ValleyStore.Encode(v).SequenceEqual(ValleyStore.Encode(other)),"Gleicher Heimweg");  // ↳ Prüft „Gleicher Heimweg“
        Work(v,site.Id,"catch","tench");  // ↳ Ruft Work auf
        Check(v.F.Money==11.70m&&v.Stock==2&&!v.PreviewFishing(site.Id,"fish_catch","carp").Ok,"Tageskarte und zweiter Köder");  // ↳ Prüft „Tageskarte und zweiter Köder“
        Check(AlbumTests.Recorded(v,"tench",v.S.Lots.Single(l=>l.K=="tench").Q,true),"Schleie im Sammelbuch");  // ↳ Die erste Schleie zählt mit Tag und Güte (BP-090.05).
        decimal revenue=0;  // ↳ Initialisiert revenue mit 0
        foreach(var lot in v.S.Lots.ToArray()){  // ↳ Verarbeitet jedes lot aus v.S.Lots.ToArray()
            var offer=v.Offer(v.Market.Id,lot.K,lot.Q,lot.N)!;  // ↳ Initialisiert offer mit v.Offer(v.Market.Id,lot.K,lot.Q,lot.N)!
            var customer=v.S.People[offer.Buyer];var beforeCash=customer.Wallet;  // ↳ Initialisiert customer mit v.S.People[offer.Buyer]
            Do(v.Ship(offer));Done(v);revenue+=offer.Price;  // ↳ Ruft Do mit v.Ship(offer) auf
            Check(customer.Wallet==beforeCash-offer.Price&&v.F.Money==11.7m+revenue,"Gegenkonto");  // ↳ Prüft „Gegenkonto“
        }  // ↳ Ende von Schleife über v.S.Lots.ToArray()
        Check(v.Stock==0&&v.S.Lots.Count==0&&v.F.Stats["sold"]==2,"Verkauf");  // ↳ Prüft „Verkauf“
        Proven.Mark(ContentProof.Pond,"bau.lake","ware.carp","ware.tench","werk.angel");  // ↳ Angel gekauft, am Dorfsee geangelt, Fang und Verkauf beider Arten (BP-115.07).
        Do(v.Finish());  // ↳ Ruft Do mit v.Finish() auf
        EnterpriseTests.Audit(v);  // ↳ Ruft EnterpriseTests.Audit mit v auf
        Check(v.PoolAt(site.Id)!.Taken==0&&v.F.Reports.Single().Profit==revenue-20.30m,"Tagesabschluss");  // ↳ Prüft „Tagesabschluss“
        var s=Reload(v);Work(s,site.Id,"catch","carp");  // ↳ Initialisiert s mit Reload(v)
        Do(s.Finish());Check(s.Stock==1,"zweiter Tag frisch");Do(s.Finish());  // ↳ Ruft Do mit s.Finish() auf
        Check(s.Stock==0&&s.S.Spoiled==1,"einmaliger Verderb");  // ↳ Prüft „einmaliger Verderb“
        s.F.Minutes=1437;  // ↳ Setzt s.F.Minutes auf 1437
        Check(!s.PreviewFishing(site.Id,"fish_catch","tench").Ok,"keine falsche Tageskarte");  // ↳ Prüft „keine falsche Tageskarte“
        Console.WriteLine($"OK Angeln · Start 32 EUR, Angel, Abbruch, Speicherstand beim Angeln und Tragen, 2 Arten, einmalige Gebühr, Umsatz {revenue} EUR, Verderb");  // ↳ Gibt $"OK Angeln · Start 32 EUR,… aus
    }  // ↳ Ende von Village
    static void Growth(){  // ↳ Definiert die Aktion Growth
        var v=Valley.Create(53);v.F.Money=500;  // ↳ Initialisiert v mit Valley.Create(53)
        var shape=new Site(0,"pond",new(1,2),0,0){Skew=37};  // ↳ Initialisiert shape mit ein neues Objekt vom Typ Site
        Do(v.BuildSite(shape));var b=v.At(shape.At)!;int id=b.Id;  // ↳ Ruft Do mit v.BuildSite(shape) auf
        Check(b.Degrees==37&&v.F.Money==417.50m&&v.Map.Free(b.Door)&&!v.Map.Free(b.At),"Drehung und Steg");  // ↳ Prüft „Drehung und Steg“
        Check(!v.Build("path",b.At).Ok&&!v.Build("fence",b.Door).Ok,"Kollision");  // ↳ Prüft „Kollision“
        Work(v,id,"stock","carp",2);Work(v,id,"stock","tench",2);  // ↳ Ruft Work auf
        Check(!v.PreviewFishing(id,"fish_stock","carp",5).Ok&&!v.Dismantle(id).Ok&&!v.BuildSite(shape,id).Ok,"Überbesatz und Bestandsschutz");  // ↳ Prüft „Überbesatz und Bestandsschutz“
        var p=v.PoolAt(id)!;  // ↳ Initialisiert p mit v.PoolAt(id)!
        p.Carp.Adults++;  // ↳ Erhöht p.Carp.Adults um eins
        Reject(v);p.Carp.Adults--;  // ↳ Ruft Reject mit v auf
        p.Tench.Young[0]=10;Reject(v);p.Tench.Young[0]=0;  // ↳ Setzt p.Tench.Young[0] auf 10
        Work(v,id,"filter","carp");  // ↳ Ruft Work auf
        Check(p.Reeds&&p.Capacity(b)==6&&!v.PreviewFishing(id,"fish_filter","carp").Ok,"Pflanzzone");  // ↳ Prüft „Pflanzzone“
        for(int i=0;i<3;i++){  // ↳ Wiederholt den Schritt, solange i<3
            Work(v,id,"feed","carp");  // ↳ Ruft Work auf
            Check(!v.PreviewFishing(id,"fish_feed","carp").Ok,"Doppelfütterung");  // ↳ Prüft „Doppelfütterung“
            Do(v.Finish());  // ↳ Ruft Do mit v.Finish() auf
        }  // ↳ Ende von Zählschleife
        Check(p.Carp.Adults==2&&p.Tench.Adults==0,"unterschiedliche Entwicklung");  // ↳ Prüft „unterschiedliche Entwicklung“
        for(int i=0;i<10;i++)Do(v.Finish());  // ↳ Wiederholt den Schritt, solange i<10
        Check(p.Carp.Born==2&&p.Tench.Born==0&&p.Total==6,"Nachwuchs und Tragfähigkeit");  // ↳ Prüft „Nachwuchs und Tragfähigkeit“
        Do(v.BuyRod());  // ↳ Ruft Do mit v.BuyRod() auf
        Work(v,id,"catch","carp");  // ↳ Ruft Work auf
        Check(v.Stock==1&&p.Total==5&&p.Carp.Caught==1,"Entnahme");  // ↳ Prüft „Entnahme“
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        Do(v.Build("kitchen",new(-10,5)));  // ↳ Ruft Do auf
        int kitchen=v.At(new(-10,5))!.Id;  // ↳ Initialisiert kitchen mit v.At(new(-10,5))!.Id
        int q=v.S.Lots.Single().Q;var water=v.S.Water.Total;decimal cash=v.F.Money;  // ↳ Initialisiert q mit v.S.Lots.Single().Q
        Do(v.Prepare(kitchen,"broth",q));  // ↳ Ruft Do auf
        Check(v.Offer(v.Market.Id,"carp",q,1)==null,"Zutat reserviert");  // ↳ Prüft „Zutat reserviert“
        v=Reload(v);Done(v);  // ↳ Setzt v auf Reload(v)
        Check(v.Stock==0&&v.F.Money==cash-1.85m&&v.S.Water.Total==water+2,"Küche");  // ↳ Prüft „Küche“
        Do(v.Finish());v=Reload(v);  // ↳ Ruft Do mit v.Finish() auf
        Do(v.FetchJar(kitchen,v.Stove(kitchen)!.Batches.Single()));Done(v);  // ↳ Ruft Do auf
        Do(v.Build("stand",new(7,7)));Do(v.Hire());  // ↳ Ruft Do auf
        var trade=v.StandOffer(v.At(new(7,7))!.Id,"broth",q,1,true,9.95m)!;  // ↳ Initialisiert trade mit v.StandOffer(v.At(new(7,7))!.Id,"broth",q…
        Do(v.Ship(trade));v=Reload(v);Done(v);  // ↳ Ruft Do mit v.Ship(trade) auf
        Check(v.Stock==0&&v.F.Money==cash-1.85m-68-18+9.95m&&v.S.Trips==1,"Hofstand und Mira");  // ↳ Prüft „Hofstand und Mira“
        Proven.Mark(ContentProof.Pond,"tier.carp","tier.tench","rezept.broth","ware.broth");  // ↳ Besatz, Entwicklung, Fang, Fond und Verkauf.
        Work(v,id,"give","carp",5);Do(v.Dismantle(id));Check(Reload(v).PoolAt(id)==null,"Rückbau");  // ↳ Ruft Work auf
        Console.WriteLine("OK Fischteich · 37 Grad, 2 Arten, Besatzgrenze, Futter, Filter, Fortpflanzung, Karpfenfond, 2 l, Miras Verkauf zu 9,95 EUR und Rückbau");  // ↳ Gibt "OK Fischteich · 37 Grad, 2… aus
    }  // ↳ Ende von Growth
    static void LongRun(bool filter){  // ↳ Definiert die Aktion LongRun
        var v=Valley.Create(77);v.F.Money=400;  // ↳ Initialisiert v mit Valley.Create(77)
        Do(v.Build("pond",new(1,2)));var id=v.At(new(1,2))!.Id;  // ↳ Ruft Do auf
        Do(v.BuyRod());if(filter)Work(v,id,"filter","carp");  // ↳ Ruft Do mit v.BuyRod() auf
        Work(v,id,"stock","carp",2);Work(v,id,"stock","tench",2);  // ↳ Ruft Work auf
        int clean=0,sold=0;decimal receipts=0,cost=0;  // ↳ Legt clean, sold vom Typ int an
        for(int day=1;day<=112;day++){  // ↳ Wiederholt den Schritt, solange day<=112
            var p=v.PoolAt(id)!;  // ↳ Initialisiert p mit v.PoolAt(id)!
            if(p.Quality<70){Work(v,id,"clean","tench");clean++;}  // ↳ Führt den Zweig aus, wenn p.Quality<70
            foreach(var spec in Fishery.Species){  // ↳ Verarbeitet jedes spec aus Fishery.Species
                if(p.Group(spec.Key).Adults<3)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls p.Group(spec.Key).Adults<3
                Work(v,id,"catch",spec.Key);  // ↳ Ruft Work auf
                var lot=v.S.Lots.Single();var t=v.Offer(v.Market.Id,spec.Key,lot.Q,1)!;  // ↳ Initialisiert lot mit den eindeutigen Treffer aus v.S.Lots
                Do(v.Ship(t));Done(v);  // ↳ Ruft Do mit v.Ship(t) auf
                receipts+=t.Price;sold++;  // ↳ Ergänzt receipts um t.Price
            }  // ↳ Ende von Schleife über Fishery.Species
            cost+=v.F.Log.Cost;  // ↳ Ergänzt cost um v.F.Log.Cost
            Do(v.Finish());Check(v.F.Money==400+receipts-cost&&v.Stock==0,"Tagesbilanz");  // ↳ Ruft Do mit v.Finish() auf
            if(day%7==0)v=Reload(v);  // ↳ Setzt v auf Reload(v), falls day%7==0
        }  // ↳ Ende von Zählschleife
        var result=v.PoolAt(id)!;  // ↳ Initialisiert result mit v.PoolAt(id)!
        int died=result.Carp.Died+result.Tench.Died;  // ↳ Verendete Fische zählen in der Bilanz mit (BP-047.09, 047.10).
        Check(sold>10&&died==0&&result.Total==4+result.Carp.Born+result.Tench.Born-sold-died&&  // ↳ Ein gepflegter Teich verliert auch im Eiswinter keinen Fisch.
            (filter?clean==0:clean>0),"Mehrjahresbilanz");  // ↳ Ergänzt die Argumente von Check
        Console.WriteLine(FormattableString.Invariant($"OK Teichvergleich · 112 Tage · Filter {filter} · {clean} Pflegegänge · {sold} verkauft · {receipts:F2} EUR Erlös · {cost:F2} EUR Kosten · {v.F.Money:F2} EUR Kasse"));  // ↳ Gibt FormattableString.Invariant($"OK… aus
    }  // ↳ Ende von LongRun
    static void Limits(){  // ↳ Definiert die Aktion Limits
        var v=Valley.Create(61);  // ↳ Initialisiert v mit Valley.Create(61)
        int id=v.S.Sites.Single(b=>b.Kind=="lake").Id;  // ↳ Initialisiert id mit v.S.Sites.Single(b=>b.Kind=="lake").Id
        v.F.Money=0;  // ↳ Setzt v.F.Money auf 0
        Check(!v.BuyRod().Ok&&!v.Waters.Rod,"Kauf ohne Guthaben");  // ↳ Prüft „Kauf ohne Guthaben“
        v.F.Money=Fishery.RodPrice+3.15m;  // ↳ Setzt v.F.Money auf Fishery.RodPrice+3.15m
        Do(v.BuyRod());  // ↳ Ruft Do mit v.BuyRod() auf
        var plan=v.PreviewFishing(id,"fish_catch","carp");  // ↳ Initialisiert plan mit v.PreviewFishing(id,"fish_catch","carp")
        int count=v.PoolAt(id)!.Total;  // ↳ Initialisiert count mit v.PoolAt(id)!.Total
        v.F.House["carrot"][0]=v.F.Capacity(false);  // ↳ Setzt v.F.House["carrot"][0] auf v.F.Capacity(false)
        v.F.Bag["carrot"][0]=v.F.Capacity(true);  // ↳ Setzt v.F.Bag["carrot"][0] auf v.F.Capacity(true)
        Check(!v.Fish(plan).Ok&&v.F.Money==3.15m&&v.Player.Jobs.Count==0,"volles Lager");  // ↳ Prüft „volles Lager“
        v.F.House["carrot"][0]=v.F.Bag["carrot"][0]=0;  // ↳ Setzt v.F.House["carrot"][0] auf v.F.Bag["carrot"][0]=0
        Do(v.Fish(plan));  // ↳ Ruft Do mit v.Fish(plan) auf
        v.F.Money=3.14m;  // ↳ Setzt v.F.Money auf 3.14m
        Done(v);  // ↳ Ruft Done mit v auf
        Check(v.F.Money==3.14m&&v.Stock==0&&v.PoolAt(id)!.Total==count&&v.PoolAt(id)!.Taken==0,"zu wenig am Ufer");  // ↳ Prüft „zu wenig am Ufer“
        v.F.Money=3.15m;  // ↳ Setzt v.F.Money auf 3.15m
        Work(v,id,"catch","carp");  // ↳ Ruft Work auf
        Check(v.F.Money==0&&v.Stock==1&&v.PoolAt(id)!.Taken==1,"genaue Zahlung");  // ↳ Prüft „genaue Zahlung“
        var p=v.PoolAt(id)!;  // ↳ Initialisiert p mit v.PoolAt(id)!
        p.Taken=2;Reject(v);p.Taken=1;  // ↳ Setzt p.Taken auf 2
        Check(Reload(v).F.Money==0,"leere Kasse gespeichert");  // ↳ Prüft „leere Kasse gespeichert“
        Console.WriteLine("OK Fanggrenzen · kein Geld, volles Lager, fehlender Cent am Ufer, exakter Restbetrag, falsche Tagesmenge");  // ↳ Gibt "OK Fanggrenzen · kein Geld,… aus
    }  // ↳ Ende von Limits
    static void Landing(){  // ↳ Definiert die Aktion Landing
        for(int width=1;width<=3;width++)for(int angle=0;angle<360;angle++){  // ↳ Wiederholt den Schritt, solange width<=3
            var b=new Site(1,"pond",default,angle/90,0){Skew=angle%90,Extension=width-1};  // ↳ Initialisiert b mit ein neues Objekt vom Typ Site
            var p=b.Door;var local=b.Shape.Local(p.X+.5,p.Z+.5);  // ↳ Initialisiert p mit b.Door
            Check(!b.Has(p)&&Math.Abs(local.Across)<.72&&local.Forward>=b.Depth*.5,"Steg "+angle);  // ↳ Prüft !b.Has(p)&&Math.Abs(local.Across…
        }  // ↳ Ende von Zählschleife
        Console.WriteLine("OK Steg · 1.080 Kombinationen aus Drehwinkel und Breite, Zugang vor der Stegmitte");  // ↳ Gibt "OK Steg · 1.080 Kombinationen… aus
    }  // ↳ Ende von Landing
    static void FromScratch(){  // ↳ Definiert die Aktion FromScratch
        var v=Valley.Create(61);  // ↳ Initialisiert v mit Valley.Create(61)
        var lake=v.S.Sites.Single(b=>b.Kind=="lake");  // ↳ Initialisiert lake mit den eindeutigen Treffer aus v.S.Sites
        int sales=0;decimal income=0,expense=0;  // ↳ Initialisiert sales mit 0
        Do(v.BuyRod());  // ↳ Ruft Do mit v.BuyRod() auf
        // Only income from real market trades. Two protected adults stay per species.
        while(v.F.Money<92m&&v.F.Day<=80){  // ↳ Wiederholt den Block, solange v.F.Money<92m&&v.F.Day<=80
            foreach(var key in new[]{"tench","carp"}){  // ↳ Verarbeitet jedes key aus new[]{"tench","carp"}
                int n=v.PoolAt(lake.Id)!.Catchable(key,true);  // ↳ Initialisiert n mit v.PoolAt(lake.Id)!.Catchable(key,true)
                if(n==0)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls n==0
                Work(v,lake.Id,"catch",key,n);  // ↳ Ruft Work auf
                var lot=v.S.Lots.Single();  // ↳ Initialisiert lot mit den eindeutigen Treffer aus v.S.Lots
                var offer=v.Offer(v.Market.Id,key,lot.Q,lot.N)!;  // ↳ Initialisiert offer mit v.Offer(v.Market.Id,key,lot.Q,lot.N)!
                Do(v.Ship(offer));Done(v);income+=offer.Price;sales+=n;  // ↳ Ruft Do mit v.Ship(offer) auf
            }  // ↳ Ende von Schleife über new[]{"tench","carp"}
            expense+=v.F.Log.Cost;  // ↳ Ergänzt expense um v.F.Log.Cost
            Do(v.Finish());  // ↳ Ruft Do mit v.Finish() auf
            Check(v.F.Money==32+income-expense&&v.Stock==0,"Kassensturz ohne Zuschüsse");  // ↳ Prüft „Kassensturz ohne Zuschüsse“
            v=Reload(v);  // ↳ Setzt v auf Reload(v)
        }  // ↳ Ende von while-Schleife
        Check(v.F.Money>=92,"Dorfsee als Einstieg");  // ↳ Prüft „Dorfsee als Einstieg“
        Do(v.Build("pond",new(1,2)));int id=v.At(new(1,2))!.Id;  // ↳ Ruft Do auf
        Work(v,id,"stock","tench",2);  // ↳ Ruft Work auf
        Check(v.F.Money==32+income-expense-82.50m-8.90m,"Eigene Investition");  // ↳ Prüft „Eigene Investition“
        int day=v.F.Day;  // ↳ Initialisiert day mit v.F.Day
        for(int i=0;i<60&&v.PoolAt(id)!.Tench.Adults<3;i++)Do(v.Finish());  // ↳ Wiederholt den Schritt, solange i<60&&v.PoolAt(id)!.Tench.Adults<3
        v=Reload(v);Check(v.PoolAt(id)!.Tench.Adults>=3,"Erster eigener Nachwuchs");  // ↳ Setzt v auf Reload(v)
        Work(v,id,"catch","tench");  // ↳ Ruft Work auf
        Check(v.Stock==1&&v.F.Money==32+income-expense-82.50m-8.90m-.65m,"Eigener Fang");  // ↳ Prüft „Eigener Fang“
        Console.WriteLine(FormattableString.Invariant($"OK Teichstart · 32 EUR, {sales} verkauft · {income:F2} EUR Erlös · {expense:F2} EUR Angel, Karten und Köder · Teich mit zwei Schleien an Tag {day} · eigener Fang an Tag {v.F.Day} · {v.F.Money:F2} EUR übrig"));  // ↳ Gibt FormattableString.Invariant($"OK… aus
    }  // ↳ Ende von FromScratch
    static void Retrofit(Valley old){  // ↳ Definiert die Aktion Retrofit
        static bool Try(Valley v){  // ↳ Definiert die lokale Funktion Try
            var original=v.S.Sites.ToArray();  // ↳ Initialisiert original mit ein Array aus v.S.Sites
            int id=v.F.Next;  // ↳ Initialisiert id mit v.F.Next
            var money=v.F.Money;  // ↳ Initialisiert money mit v.F.Money
            var result=v.AddVillageLake();  // ↳ Initialisiert result mit v.AddVillageLake()
            if(!result.Ok){Check(!v.Waters.Lake&&v.F.Next==id&&original.SequenceEqual(v.S.Sites),"Teilumbau");return false;}  // ↳ Führt den Zweig aus, wenn !result.Ok
            Check(!v.AddVillageLake().Ok&&v.Waters.LaterLake==id&&v.F.Next==id+1&&v.F.Money==money&&  // ↳ Prüft „Umbau einmalig“
                v.S.Sites.Take(original.Length).SequenceEqual(original),"Umbau einmalig");  // ↳ Ruft SequenceEqual mit original auf
            v=Reload(v);var lake=v.By(id)!;  // ↳ Setzt v auf Reload(v)
            Check(v.Waters.Lake&&lake.Kind=="lake"&&v.PoolAt(id)!.Total>0&&v.Map.Find(v.Home.Door,lake.Door)!=null,"Altsee");  // ↳ Prüft „Altsee“
            v.S.Sites[v.S.Sites.IndexOf(lake)]=lake with{At=new(0,0)};  // ↳ Setzt v.S.Sites[v.S.Sites.IndexOf… auf eine Kopie von lake mit angepassten Werten
            Reject(v);  // ↳ Ruft Reject mit v auf
            return true;  // ↳ Liefert true
        }  // ↳ Ende von Try
        Done(old);bool ok=Try(old);  // ↳ Ruft Done mit old auf
        int n=0;  // ↳ Initialisiert n mit 0
        for(uint i=1;i<=80;i++){  // ↳ Wiederholt den Schritt, solange i<=80
            var v=Valley.Populate(i,"Mila",false,(int)(i%2));  // ↳ Initialisiert v mit Valley.Populate(i,"Mila",false,(int)(i%2))
            if(Try(v))n++;  // ↳ Erhöht n um eins, falls Try(v)
        }  // ↳ Ende von Zählschleife
        Console.WriteLine($"OK Ortsausbau · echte 0.2.0.14 {ok} · {n}/80 Bestandsorte · zwei Ortsgenerationen, unveränderte Objekt-IDs, doppelter Antrag und falsches Ufer");  // ↳ Gibt $"OK Ortsausbau · echte 0.2.0.14… aus
        Check(ok&&n==80,"Kein Platz");  // ↳ Prüft „Kein Platz“
    }  // ↳ Ende von Retrofit
    static void Feed(Valley v,int id,int dose){  // ↳ Füttert mit einer Gabe in Zehnteln der Ration, 0 ist die volle Ration.
        Do(v.Fish(v.PreviewFishing(id,"fish_feed","carp",1,dose)));Done(v);  // ↳ Über denselben Auftrag wie im Teichfenster.
    }  // ↳ Ende von Feed
    static Daybook Night(Valley v){Do(v.Finish());return v.F.Reports.Last().Log;}  // ↳ Schließt den Tag und liefert sein Tagesbuch.
    // BP-047.11 · Derselbe Teich mit Jungfischen bei 10 °C und bei 22 °C Wassertemperatur. Die volle Ration hinterlässt nur im
    // kühlen Wasser Futterreste. Die gemessene Empfehlung senkt dort Reste, Belastung und Kosten. Die Messung kostet Arbeitszeit.
    static void Dosing(){  // ↳ Futter nach Wassertemperatur dosieren.
        var v=Valley.Create(53);v.F.Money=500;  // ↳ Gleicher Hof wie in der Fischteichprobe.
        Do(v.Build("pond",new(1,2)));int id=v.At(new(1,2))!.Id;  // ↳ Eigener Teich mit einem Teichteil.
        Work(v,id,"stock","carp",2);Work(v,id,"stock","tench",2);  // ↳ Zwei Paare für Nachwuchs.
        for(int i=0;i<40&&v.PoolAt(id)!.Total==v.PoolAt(id)!.Adults;i++)Do(v.Finish());  // ↳ Wartet auf den ersten Jungfisch.
        var p=v.PoolAt(id)!;  // ↳ Der Teich mit Jungfischen.
        Check(p.Total>p.Adults&&p.Ration==1&&!v.PreviewFishing(id,"fish_feed","carp",1,10).Ok&&!v.PreviewFishing(id,"fish_feed","carp",1,-1).Ok,"Gabe nur zwischen 10 und 100 %");  // ↳ Grenze der Gabe.
        p.Quality=80;p.Warmth=100;  // ↳ Gleicher Ausgangspunkt: 80 % Wasserqualität und 10,0 °C.
        var warm=Reload(v);warm.PoolAt(id)!.Warmth=220;  // ↳ Vergleichsteich mit 22,0 °C.
        var low=Reload(v);  // ↳ Kühler Teich, der nach Messung füttert.
        double start=low.F.Minutes;  // ↳ Uhrzeit vor der Messung.
        Work(low,id,"probe","carp");  // ↳ Wasser messen am Steg.
        var lp=low.PoolAt(id)!;  // ↳ Teich nach der Messung.
        Check(lp.Probed==low.F.Day&&lp.Probe==100&&low.F.Minutes-start>=1.8*Valley.ClockRate&&!low.PreviewFishing(id,"fish_probe","carp").Ok,"Messung kostet Zeit und gilt für den Tag");  // ↳ 1,8 Spielminuten am Steg.
        int advice=PondCare.Advice(lp.Probe/10.0);  // ↳ Fresslust bei 10 °C: (10 − 6) / 14 = 29 %.
        Check(advice==3,"Empfehlung 30 % bei 10 °C");  // ↳ Aufgerundet auf volle Zehntel.
        Check(low.FeedForecast(id,advice)==(true,0,1)&&low.FeedForecast(id,0)==(true,7,4)&&v.FeedForecast(id,0)==null,"Vorschau nur nach Messung");  // ↳ Das Fenster rechnet wie das Ufer, ohne Messung bleibt die Fresslust offen.
        var offer=low.PreviewFishing(id,"fish_feed","carp",1,advice);  // ↳ Angebot für die kleinere Gabe.
        Check(offer.Ok&&offer.Cost==.24m&&!low.Fish(offer with{Order=offer.Order with{Q=0}}).Ok&&!low.Fish(offer with{Cost=.10m}).Ok,"Gabe und Preis gehören zusammen");  // ↳ Ein verändertes Angebot wird abgelehnt.
        decimal cash=v.F.Money,cashLow=low.F.Money;  // ↳ Kasse vor der Fütterung.
        Feed(v,id,0);Feed(warm,id,0);Feed(low,id,advice);  // ↳ Volle Ration kühl und warm, gemessene Gabe kühl.
        var (cool,hot,small)=(v.PoolAt(id)!,warm.PoolAt(id)!,low.PoolAt(id)!);  // ↳ Die drei Teiche nach der Gabe.
        // Volle Ration 1 Portion. Kühl gefressen 0,29, übrig 0,71 und Belastung 3 × 0,29 + 4 × 0,71 = 3,7. Warm alles gefressen, 3 Punkte.
        // Gemessen 0,3 Portionen, gefressen 0,29, übrig 0,01 und Belastung 0,9. Alle drei sind satt.
        Check(cool.Rest==7&&cool.FeedLoad==4&&hot.Rest==0&&hot.FeedLoad==3&&small.Rest==0&&small.FeedLoad==1&&cool.Fed&&hot.Fed&&small.Fed,"Reste und Belastung");  // ↳ Unabhängig nachgerechnet.
        Check(v.F.Money==cash-.80m&&low.F.Money==cashLow-.24m,"Kosten der Gabe");  // ↳ 0,80 € je Portion.
        Check(!v.PreviewFishing(id,"fish_feed","carp").Ok,"Einmal täglich füttern");  // ↳ Doppelfütterung bleibt gesperrt.
        low=Reload(low);  // ↳ Gabe, Reste und Messung überstehen Speichern und Laden.
        Check(low.PoolAt(id)!.Dose==3&&low.PoolAt(id)!.Probe==100,"Laden");  // ↳ Werte nach dem Laden.
        Check(v.F.Weather==low.F.Weather&&v.F.Weather==warm.F.Weather,"gleiches Wetter");  // ↳ Nur die Fütterung unterscheidet die Nacht.
        int q=v.PoolAt(id)!.Quality;  // ↳ Wasserqualität vor der Nacht, in allen drei Teichen gleich.
        Night(v);Night(warm);Night(low);  // ↳ Die Belastung wirkt in der Nacht.
        int full=v.PoolAt(id)!.Quality,hotQ=warm.PoolAt(id)!.Quality,lowQ=low.PoolAt(id)!.Quality;  // ↳ Qualität am Morgen.
        Check(lowQ-full==3&&hotQ-full==1&&full<q,"kleinere Gabe senkt die Belastung");  // ↳ 4 gegen 1 und 3 Punkte Abzug.
        Check(v.PoolAt(id)!.Dose==0&&v.PoolAt(id)!.Rest==0&&v.PoolAt(id)!.FeedLoad==0&&low.FeedForecast(id,advice)==null,"neuer Tag");  // ↳ Gabe und Messung gelten nur einen Tag.
        Console.WriteLine($"OK TEICHFUTTER · 10 °C und 22 °C · volle Ration mit 0,7 Portionen Resten, Wasserqualität {(full-q).ToString("+0;−0;±0")} · gemessen 30 % für 0,24 € statt 0,80 €, Wasserqualität {(lowQ-q).ToString("+0;−0;±0")} · Messung, Sperren, Angebot und Laden");  // ↳ Meldet die Probe.
    }  // ↳ Ende von Dosing
    // BP-047.09 · Zwei gleiche, voll besetzte Teiche in zwei warmen Sommernächten. Nur einer hat einen eingeschalteten Belüfter.
    static void Aeration(){  // ↳ Warme Nächte mit Belüftung überbrücken.
        var v=Valley.Create(53);v.F.Money=600;  // ↳ Gleicher Hof wie oben.
        Do(v.Build("pond",new(1,2)));int id=v.At(new(1,2))!.Id;var b=v.By(id)!;  // ↳ Eigener Teich mit einem Teichteil.
        Work(v,id,"stock","carp",4);Work(v,id,"stock","tench",4);  // ↳ Voller Besatz mit acht Fischen.
        Check(v.PoolAt(id)!.Total==Pool.Limit(b)&&!v.SetPondDevice(id,"aerator",3).Ok,"voller Besatz, Schalten ohne Gerät");  // ↳ Erst kaufen, dann schalten.
        while(v.F.Season!=1)Do(v.Finish());  // ↳ Bis in den Sommer.
        decimal cash=v.F.Money;  // ↳ Kasse vor dem Kauf.
        Do(v.BuyPondDevice(id,"aerator"));  // ↳ Belüfter am Teich anschließen.
        Check(v.F.Money==cash-PondCare.AeratorPrice&&v.PoolAt(id)!.Aerator==2&&!v.BuyPondDevice(id,"aerator").Ok&&  // ↳ Einmal kaufen, läuft bei Bedarf.
            v.Books.Assets.Count(a=>a.Name=="Teichbelüfter"&&a.Site==id)==1,"Belüfter als Gerät des Teichs");  // ↳ Als Anlage am Teich gebucht.
        var off=Reload(v);Do(off.SetPondDevice(id,"aerator",1));  // ↳ Vergleichsteich mit ausgeschaltetem Belüfter.
        int lowOn=0,lowOff=0,wh=0;decimal paid=0;  // ↳ Summen über beide Nächte.
        for(int night=0;night<2;night++){  // ↳ Zwei warme Vergleichsnächte.
            foreach(var w in new[]{v,off}){var x=w.PoolAt(id)!;x.Warmth=250;x.Quality=70;}  // ↳ 25 °C Wasser und 70 % Qualität in beiden Teichen.
            var plan=v.PondPlan(v.PoolAt(id)!,v.By(id)!);var other=off.PondPlan(off.PoolAt(id)!,off.By(id)!);  // ↳ Vorschau der Nacht.
            int expect=(int)Math.Round(PondCare.AirWatt*plan.Hours);  // ↳ 30 W für einen Teichteil über die Nachtstunden.
            Check(plan.Air&&!other.Air&&plan.Without==other.Without&&plan.AirWh==expect&&plan.AirCost==Euro.Round(expect*Valley.Cooler.Tariff/1000m),"Vorschau");  // ↳ Gleicher Tiefstwert ohne Belüfter, Strom nach Tarif.
            var log=Night(v);var log2=Night(off);  // ↳ Beide Nächte.
            var (a,c)=(v.PoolAt(id)!,off.PoolAt(id)!);  // ↳ Teiche am Morgen.
            // Sättigung bei 25 °C 8,18 mg/l, abends 95 % = 7,77 mg/l. Bedarf (2,5 + 4 × 0,3) × 1,09⁵ = 5,69 mg/l.
            // Ohne Belüftung bleiben 2,07 mg/l, mit 3 mg/l Eintrag 5,07 mg/l.
            Check(a.Oxygen==51&&c.Oxygen==21&&a.AirWh==expect&&c.AirWh==0&&a.Power==plan.AirCost,"höherer Tiefstwert und Mehrverbrauch");  // ↳ Unabhängig nachgerechnet.
            Check(log.Expense.GetValueOrDefault(PondCare.Account)==plan.AirCost&&!log2.Expense.ContainsKey(PondCare.Account)&&  // ↳ Nur der belüftete Teich bezahlt Strom.
                v.Books.Centres[id].Parts.GetValueOrDefault(PondCare.Account)==paid+plan.AirCost,"Teichstrom in der Kostenstelle");  // ↳ Der Fischbestand trägt den Strom.
            Check(log2.Events.Any(e=>e.Contains("Sauerstoffmangel"))&&!log.Events.Any(e=>e.Contains("Sauerstoffmangel"))&&a.Total==8&&c.Total==8,"Mangel nur ohne Belüftung");  // ↳ Unter 3 mg/l Meldung, kein Verlust über 1 mg/l.
            lowOn+=a.Oxygen!.Value;lowOff+=c.Oxygen!.Value;wh+=a.AirWh;paid+=plan.AirCost;  // ↳ Summiert die beiden Nächte.
        }  // ↳ Ende von Zählschleife
        off=Reload(off);var p=off.PoolAt(id)!;p.Warmth=300;p.Quality=0;  // ↳ Vergleichsteich ohne Belüftung in einer Hitzenacht mit kippendem Wasser.
        decimal centre=off.Books.Centres[id].Value;  // ↳ Kosten des Fischbestands vor der Nacht.
        var lost=Night(off);p=off.PoolAt(id)!;  // ↳ Die Hitzenacht.
        Check(p.Oxygen==0&&p.Total==7&&p.Carp.Died==1&&p.Tench.Died==0&&lost.Events.Any(e=>e.Contains("ein Fisch verendet")),"ein Fisch verendet");  // ↳ Unter 1 mg/l ein Fisch je Nacht.
        Check(Math.Abs(off.Books.Centres[id].Value-centre*7/8)<=.02m,"Kostenanteil ausgebucht");  // ↳ Ein Achtel der Kosten geht mit dem Fisch.
        off=Reload(off);  // ↳ Bilanz mit verendetem Fisch bleibt gültig.
        v.F.Money=0;var x2=v.PoolAt(id)!;x2.Warmth=250;x2.Quality=70;  // ↳ Leere Kasse in der nächsten warmen Nacht.
        var dark=Night(v);x2=v.PoolAt(id)!;  // ↳ Belüfter ohne Strom.
        Check(x2.Unpowered&&x2.AirWh==0&&x2.Oxygen==21&&!dark.Expense.ContainsKey(PondCare.Account)&&dark.Events.Any(e=>e.Contains("Teichtechnik ohne Strom")),"Belüfter ohne Strom");  // ↳ Ohne Geld kein Betrieb und keine Buchung.
        Console.WriteLine($"OK TEICHLUFT · zwei Nächte bei 25 °C mit 8 Fischen · Tiefstwert {PondCare.Tenths(lowOn/2)} statt {PondCare.Tenths(lowOff/2)} mg/l · {wh} Wh für {Euro.Show(paid)} · Verlust bei 30 °C ohne Belüfter, leere Kasse, Laden");  // ↳ Meldet die Probe.
    }  // ↳ Ende von Aeration
    // BP-047.10 · Zwei gleiche Teiche mit Eisfreihalter im Winter, nur einer eingeschaltet. Nach der ersten Frostnacht bleibt der
    // übrige Teich vereist, nur am Gerät bleibt eine Stelle offen. Ohne Strom friert sie in einigen Nächten wieder zu.
    static void IceHole(){  // ↳ Gasaustausch unter der Eisdecke erhalten.
        var v=Valley.Create(53);v.F.Money=800;  // ↳ Gleicher Hof wie oben.
        Do(v.Build("pond",new(1,2)));int id=v.At(new(1,2))!.Id;  // ↳ Eigener Teich mit einem Teichteil.
        Work(v,id,"stock","carp",2);Work(v,id,"stock","tench",2);  // ↳ Zwei Paare.
        Do(v.BuyPondDevice(id,"deicer"));  // ↳ Eisfreihalter einsetzen.
        var off=Reload(v);Do(off.SetPondDevice(id,"deicer",1));  // ↳ Vergleichsteich mit ausgeschaltetem Gerät.
        var (a,c)=(v.PoolAt(id)!,off.PoolAt(id)!);  // ↳ Beide Teiche.
        Daybook log=new(),log2=new();  // ↳ Tagesbücher der ersten Eisnacht.
        while(!(a.Ice>0&&v.F.Season>=2)&&v.F.Day<60){log=Night(v);log2=Night(off);(a,c)=(v.PoolAt(id)!,off.PoolAt(id)!);}  // ↳ Bis zur ersten Eisnacht ab Herbst.
        int frost=v.F.Day-1;  // ↳ Tag der ersten Eisnacht.
        var first=v.F.Reports.Last();  // ↳ Abschluss der Eisnacht.
        Check(a.Ice>0&&a.Ice==c.Ice&&a.Opening==100&&c.Opening==0&&a.IceWh>0&&c.IceWh==0&&log.Expense.GetValueOrDefault(PondCare.Account)==a.Power&&a.Power>0,"offene Stelle im vereisten Teich");  // ↳ Der übrige Teich bleibt vereist.
        Check(log.Events.Any(e=>e.Contains("offene Stelle am Eisfreihalter"))&&log2.Events.Any(e=>e.Contains("kein Gasaustausch")),"Meldung der Eisdecke");  // ↳ Beide Teiche melden die erste Eisnacht.
        int iceNights=1;  // ↳ Zählt die Nächte unter Eis.
        while(a.Ice>0&&c.Ice>0&&iceNights<4){Night(v);Night(off);(a,c)=(v.PoolAt(id)!,off.PoolAt(id)!);iceNights++;}  // ↳ Weitere Eisnächte.
        Check(a.Ice>0&&a.Oxygen>c.Oxygen&&a.Opening==100,"Gasaustausch hält den Sauerstoff");  // ↳ Über die offene Stelle kommt Sauerstoff nach.
        v.F.Money=0;int before=a.Opening,closing=0;  // ↳ Stromausfall: die Kasse reicht nicht mehr.
        while(a.Ice>0&&a.Opening>0&&closing<10){  // ↳ Bis die Öffnung zugefroren ist.
            var dark=Night(v);a=v.PoolAt(id)!;closing++;  // ↳ Nacht ohne Strom.
            Check(a.Unpowered&&a.IceWh==0&&!dark.Expense.ContainsKey(PondCare.Account)&&a.Opening<before,"Öffnung friert zu");  // ↳ Jede Nacht ein Stück.
            before=a.Opening;  // ↳ Für die nächste Nacht.
        }  // ↳ Ende von while-Schleife
        Check(closing>=2&&a.Opening==0,"allmählich zugefroren");  // ↳ Nicht in einer einzigen Nacht.
        v=Reload(v);  // ↳ Eis, Öffnung und Gerät überstehen Speichern und Laden.
        Console.WriteLine($"OK TEICHEIS · erstes Eis in der Nacht von Tag {frost} · {Euro.Show(first.Log.Expense.GetValueOrDefault(PondCare.Account))} Winterstrom für {PondCare.IceWatt} W · {iceNights} Eisnächte mit offener Stelle · ohne Strom nach {closing} Nächten zu · Laden");  // ↳ Meldet die Probe.
    }  // ↳ Ende von IceHole
    // BP-047.06 · Ein Windstoß trägt Falllaub vom Hang in den Teich. Es treibt zum Ufer unter dem Wind. Was in Reichweite des Stegs
    // schwimmt, schöpft der Kescher ab und legt es am Ufer ab. Im Vergleichsteich sinkt alles Laub zu Schlamm ab.
    static void Leaves(){  // ↳ Laub vor dem Absinken abschöpfen.
        var v=Valley.Create(53);v.F.Money=500;  // ↳ Gleicher Hof wie oben.
        Do(v.Build("pond",new(1,2)));int id=v.At(new(1,2))!.Id;var b=v.By(id)!;  // ↳ Teich von x 1 bis 5 und z 2 bis 5, Steg bei (3,6).
        Work(v,id,"stock","carp",2);Work(v,id,"stock","tench",2);  // ↳ Zwei Paare.
        Check(!v.PreviewFishing(id,"fish_skim","carp").Ok,"ohne Laub keine Arbeit");  // ↳ Sperre vor dem ersten Laub.
        Do(v.Finish());  // ↳ Die erste Nacht legt die Bodenkarte an.
        var land=v.Diary.Nature!.Land!;  // ↳ Falllaub je Quadratmeter.
        for(int x=1;x<=5;x++)for(int z=-2;z<=0;z++)land.Litter[new Cell(x,z).Index]=100;  // ↳ 1 kg Laub je m² am Hang nördlich des Teichs.
        int ground=land.Litter.Sum(n=>n);  // ↳ Laub auf dem Boden vor dem Windstoß.
        v.LeafDrift(new Wind(0,1,6,12),1,false);  // ↳ Böe aus Norden trägt Laub nach Süden.
        var p=v.PoolAt(id)!;  // ↳ Teich nach dem Windstoß.
        int landed=p.LeafIn;  // ↳ Im Teich gelandetes Laub.
        Check(landed>0&&ground-land.Litter.Sum(n=>n)==landed&&p.Leaves!.All(l=>Cell.At(l.Cell).Z==5)&&v.ReachableLeaves(id)==landed,"Laub treibt zum Ufer unter dem Wind");  // ↳ Was am Hang fehlt, schwimmt am Südufer.
        Check(v.LeafOnPond(new Cell(2,4).Index,80,new Wind(0,-1,1,1))&&Cell.At(p.Leaves!.Last().Cell).Z==2&&v.ReachableLeaves(id)==landed,"Laub am Nordufer außer Reichweite");  // ↳ Wind aus Süden treibt es ans andere Ufer.
        var keep=Reload(v);  // ↳ Vergleichsteich ohne Abschöpfen.
        double start=v.F.Minutes;int shore=land.Litter.Sum(n=>n);  // ↳ Uhrzeit und Laub an Land vor dem Abschöpfen.
        Work(v,id,"skim","carp");p=v.PoolAt(id)!;  // ↳ Laub abschöpfen.
        Check(p.LeafOut==landed&&p.Floating==80&&land.Litter.Sum(n=>n)-shore==landed&&v.F.Minutes-start>=3.4*Valley.ClockRate,"Abschöpfen kostet Zeit und legt das Laub ans Ufer");  // ↳ Nur Laub in Reichweite.
        Check(v.PreviewFishing(id,"fish_skim","carp").Problem.Contains("außerhalb der Reichweite"),"Rest außer Reichweite");  // ↳ Sperre mit Grund.
        for(int i=0;i<3;i++){Night(v);Night(keep);}  // ↳ Laub sinkt nach zwei weiteren Tagen auf dem Wasser.
        var (a,c)=(v.PoolAt(id)!,keep.PoolAt(id)!);  // ↳ Beide Teiche nach dem Absinken.
        Check(a.LeafIn==c.LeafIn&&a.Floating==c.Floating&&a.LeafSunk==80&&c.LeafSunk==landed+80&&c.Sludge-a.Sludge==landed,"entnommene Masse fehlt im Schlamm");  // ↳ Späteres Laub aus der Nacht landet in beiden Teichen gleich.
        var dv=v.PondPlan(a,v.By(id)!);var dk=keep.PondPlan(c,keep.By(id)!);  // ↳ Vorschau der nächsten Nacht.
        Check(dk.Demand>dv.Demand,"Schlamm zehrt Sauerstoff");  // ↳ Mehr Schlamm, höherer Bedarf.
        a.LeafIn++;Reject(v);a.LeafIn--;  // ↳ Gegenprobe: Laubbilanz ohne Herkunft.
        a.Opening=50;a.Ice=10;Reject(v);a.Opening=0;a.Ice=0;  // ↳ Gegenprobe: offene Stelle ohne Eisfreihalter.
        v=Reload(v);  // ↳ Schlamm und Laubbilanz überstehen Speichern und Laden.
        Check(PondCare.Kilos(0)=="0 kg"&&PondCare.Kilos(35)=="350 g"&&PondCare.Kilos(80)=="800 g"&&PondCare.Kilos(123)=="1,2 kg","Laubgewicht ruhig wie in den Ställen");  // ↳ Zehn Gramm je Einheit, ab einem Kilogramm auf hundert Gramm abgerundet (BP-105.06).
        Console.WriteLine($"OK TEICHLAUB · {PondCare.Kilos(landed)} Laub mit einer Böe aus Norden am Südufer · abgeschöpft und am Ufer abgelegt · {PondCare.Kilos(80)} am Nordufer außer Reichweite · Schlamm {PondCare.Kilos(80)} statt {PondCare.Kilos(landed+80)} · Gegenproben und Laden · Gewichte auf 10 g und 100 g abgerundet");  // ↳ Meldet die Probe.
    }  // ↳ Ende von Leaves
    // Schleie vom Dorfsee als Aspik (BP-115.07): Fang am Steg, Ansatz in der Hofküche, eine Nacht am Herd, Abholung,
    // Verkauf am Dorfmarkt mit Gegenkonto und Laden zwischen den Schritten. Bisher prüfte keine Probe dieses Glas.
    static void Aspic(){  // ↳ Belegt Rezept und Glas der Schleie.
        var v=Valley.Create(61);v.F.Money=200;  // ↳ Dasselbe Tal wie beim Angeln, mit Geld für Angel und Küche.
        var lake=v.S.Sites.Single(b=>b.Kind=="lake");  // ↳ Der Dorfsee gehört der Gemeinde.
        Do(v.BuyRod());Work(v,lake.Id,"catch","tench");  // ↳ Angel kaufen und eine Schleie am Steg fangen.
        var fish=v.S.Lots.Single();  // ↳ Die Schleie liegt als eine Charge im Lager.
        Check(fish.K=="tench"&&fish.N==1&&v.Stock==1,"Fang für den Aspik");  // ↳ Genau eine Schleie.
        Do(v.Build("kitchen",new(-10,5)));int kitchen=v.At(new(-10,5))!.Id;  // ↳ Einkochküche am Hof.
        var spec=Fishery.SpeciesOf("tench");var jar=Valley.Content.Goods[spec.Jar];  // ↳ Rezept aus dem Teichkatalog.
        decimal cash=v.F.Money;var water=v.S.Water.Total;  // ↳ Kasse und Wasser vor dem Ansatz.
        Do(v.Prepare(kitchen,spec.Jar,fish.Q));v=Reload(v);Done(v);  // ↳ Ansatz über den normalen Auftrag, dazwischen Laden.
        Check(v.Stock==0&&v.F.Money==cash-jar.Cost&&v.S.Water.Total==water+Valley.PotWater,"Aspik angesetzt");  // ↳ Zutat, Kosten und Wasser einmal gebucht.
        for(int i=0;i<jar.Nights;i++)Do(v.Finish());  // ↳ Die Nächte am Herd.
        v=Reload(v);Do(v.FetchJar(kitchen,v.Stove(kitchen)!.Batches.Single()));Done(v);  // ↳ Abholung nach dem Laden.
        var glass=v.S.Lots.Single();  // ↳ Das fertige Glas im Lager.
        Check(glass.K==spec.Jar&&glass.Q==fish.Q&&glass.N==1&&glass.Until+1-v.F.Day==Valley.ShelfLife(spec.Jar),"Glas Aspik");  // ↳ Güte und Haltbarkeit.
        var offer=v.Offer(v.Market.Id,spec.Jar,glass.Q,1)!;decimal wallet=v.S.People[offer.Buyer].Wallet;  // ↳ Angebot am Dorfmarkt.
        Do(v.Ship(offer));v=Reload(v);Done(v);  // ↳ Übergabe nach dem Laden.
        Check(v.Stock==0&&v.F.Money==cash-jar.Cost+offer.Price&&v.S.People[offer.Buyer].Wallet==wallet-offer.Price,"Aspik verkauft");  // ↳ Kasse und Gegenkonto.
        Proven.Mark(ContentProof.Pond,"rezept."+spec.Jar,"ware."+spec.Jar);  // ↳ Rezept und Glas sind durchgespielt.
    }  // ↳ Ende von Aspic
    internal static void Run(){  // ↳ Definiert die Aktion Run
        string file=Path.Combine(AppContext.BaseDirectory,"Fixtures","Hof0214.bloomtal");  // ↳ Initialisiert file mit Path.Combine(AppContext.BaseDirectory…
        var old=ValleyStore.Decode(File.ReadAllBytes(file));  // ↳ Initialisiert old mit ValleyStore.Decode(File.ReadAllBytes(file)…
        Check(!old.Waters.Lake&&!old.Waters.Rod&&old.F.Market["carp"].History.Count==0&&Reload(old).F.Money==old.F.Money,"Altbestand");  // ↳ Prüft „Altbestand“
        foreach(uint seed in Enumerable.Range(1,80).Select(x=>(uint)x)){  // ↳ Verarbeitet jedes seed aus Enumerable.Range(1,80).Select(x=>(uint)x)
            var v=Valley.Create(seed);var lake=v.S.Sites.Single(b=>b.Kind=="lake");  // ↳ Initialisiert v mit Valley.Create(seed)
            Check(lake.Cells().All(c=>v.At(c)==lake&&v.Land(c)?.Owner==1)&&v.Map.Find(v.Home.Door,lake.Door)!=null,"Uferzugang");  // ↳ Prüft „Uferzugang“
            if(seed%8==0)Reload(v);  // ↳ Lädt v neu, falls seed%8==0
        }  // ↳ Ende von Schleife über Enumerable.Range(1,80)…
        Console.WriteLine("OK Gewässer · echter Hof 0.2.0.14, 80 neue Ortsgrundrisse, Zugang, Besitzgrenze");  // ↳ Gibt "OK Gewässer · echter Hof 0.2.0… aus
        Retrofit(old);Limits();Landing();Village();Growth();FromScratch();LongRun(false);LongRun(true);  // ↳ Ruft Retrofit mit old auf
        Dosing();Aeration();IceHole();Leaves();  // ↳ Teichpflege an eigenen Teichen (BP-047.06, 047.09, 047.10, 047.11).
        Aspic();  // ↳ Schleie vom Dorfsee bis zum verkauften Glas.
        Console.WriteLine($"OK TESTNACHWEIS TEICH · {Proven.Settle(ContentProof.Pond)} Katalogkarten mit Besatz, Fang, Küche und Verkauf");  // ↳ Vergleicht Nachweis und Durchlauf.
    }  // ↳ Ende von Run
}  // ↳ Ende von FishingTests
