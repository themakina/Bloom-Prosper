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
        v.Cancel();v=Reload(v);Done(v);Done(other);  // ↳ Ruft v.Cancel auf
        Check(ValleyStore.Encode(v).SequenceEqual(ValleyStore.Encode(other)),"Gleicher Heimweg");  // ↳ Prüft „Gleicher Heimweg“
        Work(v,site.Id,"catch","tench");  // ↳ Ruft Work auf
        Check(v.F.Money==11.70m&&v.Stock==2&&!v.PreviewFishing(site.Id,"fish_catch","carp").Ok,"Tageskarte und zweiter Köder");  // ↳ Prüft „Tageskarte und zweiter Köder“
        decimal revenue=0;  // ↳ Initialisiert revenue mit 0
        foreach(var lot in v.S.Lots.ToArray()){  // ↳ Verarbeitet jedes lot aus v.S.Lots.ToArray()
            var offer=v.Offer(v.Market.Id,lot.K,lot.Q,lot.N)!;  // ↳ Initialisiert offer mit v.Offer(v.Market.Id,lot.K,lot.Q,lot.N)!
            var customer=v.S.People[offer.Buyer];var beforeCash=customer.Wallet;  // ↳ Initialisiert customer mit v.S.People[offer.Buyer]
            Do(v.Ship(offer));Done(v);revenue+=offer.Price;  // ↳ Ruft Do mit v.Ship(offer) auf
            Check(customer.Wallet==beforeCash-offer.Price&&v.F.Money==11.7m+revenue,"Gegenkonto");  // ↳ Prüft „Gegenkonto“
        }  // ↳ Ende von Schleife über v.S.Lots.ToArray()
        Check(v.Stock==0&&v.S.Lots.Count==0&&v.F.Stats["sold"]==2,"Verkauf");  // ↳ Prüft „Verkauf“
        Proven.Mark(ContentProof.Pond,"bau.lake","ware.carp","ware.tench");  // ↳ Angeln am Dorfsee, Fang und Verkauf beider Arten.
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
        Check(sold>10&&result.Total==4+result.Carp.Born+result.Tench.Born-sold&&  // ↳ Prüft „Mehrjahresbilanz“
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
        Aspic();  // ↳ Schleie vom Dorfsee bis zum verkauften Glas.
        Console.WriteLine($"OK TESTNACHWEIS TEICH · {Proven.Settle(ContentProof.Pond)} Katalogkarten mit Besatz, Fang, Küche und Verkauf");  // ↳ Vergleicht Nachweis und Durchlauf.
    }  // ↳ Ende von Run
}  // ↳ Ende von FishingTests
