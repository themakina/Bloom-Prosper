using Tal;
using Bloom;

static class FishingTests
{
    static void Check(bool ok,string detail){
        if(!ok)throw new InvalidOperationException("Teichprobe · "+detail);
    }
    static void Do(Result r)=>Check(r.Ok,r.Message);
    static Valley Reload(Valley v)=>ValleyStore.Decode(ValleyStore.Encode(v));
    static void Done(Valley v){
        int steps=0;
        while(v.Busy||v.Player.Next!=null||v.Helper.Next!=null){
            Check(steps++<600,"Arbeit hängt");
            v.Advance(.5);
        }
    }
    static void Reject(Valley v){
        try{ValleyStore.Encode(v);}
        catch(InvalidDataException){return;}
        throw new Exception("Ungültiger Besatz gespeichert");
    }
    static void Work(Valley v,int id,string action,string key,int n=1){
        Do(v.Fish(v.PreviewFishing(id,"fish_"+action,key,n)));Done(v);
    }

    static void Village(){
        var v=Valley.Create(61);
        var site=v.S.Sites.Single(b=>b.Kind=="lake");
        var p=v.PoolAt(site.Id)!;
        Check(!v.Waters.Rod&&v.F.Money==32&&v.S.Sites.Count(b=>b.Owner==0)==2&&site.Owner==1,"Start");
        Check(!v.Dismantle(site.Id).Ok&&!v.PreviewFishing(site.Id,"fish_stock","carp").Ok,"Eigentum");
        var plot=v.PreviewFishing(site.Id,"fish_catch","carp");
        Check(!v.Fish(plot).Ok,"keine Gratisangel");
        Do(v.BuyRod());Check(!v.BuyRod().Ok&&v.F.Money==15.50m,"Einmalkauf");
        byte[] before=ValleyStore.Encode(v);
        var plan=v.PreviewFishing(site.Id,"fish_catch","carp");
        Check(!v.Fish(plan with{Cost=0}).Ok&&ValleyStore.Encode(v).SequenceEqual(before),"Vorschau verändert Welt");
        Do(v.Fish(plan));v.Advance(.8);v.Cancel();Done(v);
        Check(p.Taken==0&&v.F.Money==15.50m&&!v.Busy,"Abbruch");
        Do(v.Fish(plan));
        for(int i=0;i<500&&v.Player.Work==0;i++)v.Advance(.2);
        Check(v.Player.Work>0,"Am Wasser");
        var other=Reload(v);int adult=p.Carp.Adults;
        for(int i=0;i<100&&v.InHand==0;i++){v.Advance(.2);other.Advance(.2);}
        Check(v.InHand==1&&v.AvailableStock("carp",1)==0&&p.Carp.Adults==adult-1&&p.Taken==1&&
            v.F.Money==12.35m&&v.Player.Jobs.Single().Tool=="deliver","nur am Ufer gebucht");
        v.Cancel();v=Reload(v);Done(v);Done(other);
        Check(ValleyStore.Encode(v).SequenceEqual(ValleyStore.Encode(other)),"Gleicher Heimweg");
        Work(v,site.Id,"catch","tench");
        Check(v.F.Money==11.70m&&v.Stock==2&&!v.PreviewFishing(site.Id,"fish_catch","carp").Ok,"Tageskarte und zweiter Köder");
        decimal revenue=0;
        foreach(var lot in v.S.Lots.ToArray()){
            var offer=v.Offer(v.Market.Id,lot.K,lot.Q,lot.N)!;
            var customer=v.S.People[offer.Buyer];var beforeCash=customer.Wallet;
            Do(v.Ship(offer));Done(v);revenue+=offer.Price;
            Check(customer.Wallet==beforeCash-offer.Price&&v.F.Money==11.7m+revenue,"Gegenkonto");
        }
        Check(v.Stock==0&&v.S.Lots.Count==0&&v.F.Stats["sold"]==2,"Verkauf");
        Do(v.Finish());
        EnterpriseTests.Audit(v);
        Check(v.PoolAt(site.Id)!.Taken==0&&v.F.Reports.Single().Profit==revenue-20.30m,"Tagesabschluss");
        var s=Reload(v);Work(s,site.Id,"catch","carp");
        Do(s.Finish());Check(s.Stock==1,"zweiter Tag frisch");Do(s.Finish());
        Check(s.Stock==0&&s.S.Spoiled==1,"einmaliger Verderb");
        s.F.Minutes=1437;
        Check(!s.PreviewFishing(site.Id,"fish_catch","tench").Ok,"keine falsche Tageskarte");
        Console.WriteLine($"OK Angeln · Start 32 EUR, Angel, Abbruch, Speicherstand beim Angeln und Tragen, 2 Arten, einmalige Gebühr, Umsatz {revenue} EUR, Verderb");
    }
    static void Growth(){
        var v=Valley.Create(53);v.F.Money=500;
        var shape=new Site(0,"pond",new(1,2),0,0){Skew=37};
        Do(v.BuildSite(shape));var b=v.At(shape.At)!;int id=b.Id;
        Check(b.Degrees==37&&v.F.Money==417.50m&&v.Map.Free(b.Door)&&!v.Map.Free(b.At),"Drehung und Steg");
        Check(!v.Build("path",b.At).Ok&&!v.Build("fence",b.Door).Ok,"Kollision");
        Work(v,id,"stock","carp",2);Work(v,id,"stock","tench",2);
        Check(!v.PreviewFishing(id,"fish_stock","carp",5).Ok&&!v.Dismantle(id).Ok&&!v.BuildSite(shape,id).Ok,"Überbesatz und Bestandsschutz");
        var p=v.PoolAt(id)!;
        p.Carp.Adults++;
        Reject(v);p.Carp.Adults--;
        p.Tench.Young[0]=10;Reject(v);p.Tench.Young[0]=0;
        Work(v,id,"filter","carp");
        Check(p.Reeds&&p.Capacity(b)==6&&!v.PreviewFishing(id,"fish_filter","carp").Ok,"Pflanzzone");
        for(int i=0;i<3;i++){
            Work(v,id,"feed","carp");
            Check(!v.PreviewFishing(id,"fish_feed","carp").Ok,"Doppelfütterung");
            Do(v.Finish());
        }
        Check(p.Carp.Adults==2&&p.Tench.Adults==0,"unterschiedliche Entwicklung");
        for(int i=0;i<10;i++)Do(v.Finish());
        Check(p.Carp.Born==2&&p.Tench.Born==0&&p.Total==6,"Nachwuchs und Tragfähigkeit");
        Do(v.BuyRod());
        Work(v,id,"catch","carp");
        Check(v.Stock==1&&p.Total==5&&p.Carp.Caught==1,"Entnahme");
        v=Reload(v);
        Do(v.Build("kitchen",new(-10,5)));
        int kitchen=v.At(new(-10,5))!.Id;
        int q=v.S.Lots.Single().Q;var water=v.S.Water.Total;decimal cash=v.F.Money;
        Do(v.Prepare(kitchen,"broth",q));
        Check(v.Offer(v.Market.Id,"carp",q,1)==null,"Zutat reserviert");
        v=Reload(v);Done(v);
        Check(v.Stock==0&&v.F.Money==cash-1.85m&&v.S.Water.Total==water+2,"Küche");
        Do(v.Finish());v=Reload(v);
        Do(v.FetchJar(kitchen,v.Stove(kitchen)!.Batches.Single()));Done(v);
        Do(v.Build("stand",new(7,7)));Do(v.Hire());
        var trade=v.StandOffer(v.At(new(7,7))!.Id,"broth",q,1,true,9.95m)!;
        Do(v.Ship(trade));v=Reload(v);Done(v);
        Check(v.Stock==0&&v.F.Money==cash-1.85m-68-18+9.95m&&v.S.Trips==1,"Hofstand und Mira");
        Work(v,id,"give","carp",5);Do(v.Dismantle(id));Check(Reload(v).PoolAt(id)==null,"Rückbau");
        Console.WriteLine("OK Fischteich · 37 Grad, 2 Arten, Besatzgrenze, Futter, Filter, Fortpflanzung, Karpfenfond, 2 l, Miras Verkauf zu 9,95 EUR und Rückbau");
    }
    static void LongRun(bool filter){
        var v=Valley.Create(77);v.F.Money=400;
        Do(v.Build("pond",new(1,2)));var id=v.At(new(1,2))!.Id;
        Do(v.BuyRod());if(filter)Work(v,id,"filter","carp");
        Work(v,id,"stock","carp",2);Work(v,id,"stock","tench",2);
        int clean=0,sold=0;decimal receipts=0,cost=0;
        for(int day=1;day<=112;day++){
            var p=v.PoolAt(id)!;
            if(p.Quality<70){Work(v,id,"clean","tench");clean++;}
            foreach(var spec in Fishery.Species){
                if(p.Group(spec.Key).Adults<3)continue;
                Work(v,id,"catch",spec.Key);
                var lot=v.S.Lots.Single();var t=v.Offer(v.Market.Id,spec.Key,lot.Q,1)!;
                Do(v.Ship(t));Done(v);
                receipts+=t.Price;sold++;
            }
            cost+=v.F.Log.Cost;
            Do(v.Finish());Check(v.F.Money==400+receipts-cost&&v.Stock==0,"Tagesbilanz");
            if(day%7==0)v=Reload(v);
        }
        var result=v.PoolAt(id)!;
        Check(sold>10&&result.Total==4+result.Carp.Born+result.Tench.Born-sold&&
            (filter?clean==0:clean>0),"Mehrjahresbilanz");
        Console.WriteLine(FormattableString.Invariant($"OK Teichvergleich · 112 Tage · Filter {filter} · {clean} Pflegegänge · {sold} verkauft · {receipts:F2} EUR Erlös · {cost:F2} EUR Kosten · {v.F.Money:F2} EUR Kasse"));
    }
    static void Limits(){
        var v=Valley.Create(61);
        int id=v.S.Sites.Single(b=>b.Kind=="lake").Id;
        v.F.Money=0;
        Check(!v.BuyRod().Ok&&!v.Waters.Rod,"Kauf ohne Guthaben");
        v.F.Money=Fishery.RodPrice+3.15m;
        Do(v.BuyRod());
        var plan=v.PreviewFishing(id,"fish_catch","carp");
        int count=v.PoolAt(id)!.Total;
        v.F.House["carrot"][0]=v.F.Capacity(false);
        v.F.Bag["carrot"][0]=v.F.Capacity(true);
        Check(!v.Fish(plan).Ok&&v.F.Money==3.15m&&v.Player.Jobs.Count==0,"volles Lager");
        v.F.House["carrot"][0]=v.F.Bag["carrot"][0]=0;
        Do(v.Fish(plan));
        v.F.Money=3.14m;
        Done(v);
        Check(v.F.Money==3.14m&&v.Stock==0&&v.PoolAt(id)!.Total==count&&v.PoolAt(id)!.Taken==0,"zu wenig am Ufer");
        v.F.Money=3.15m;
        Work(v,id,"catch","carp");
        Check(v.F.Money==0&&v.Stock==1&&v.PoolAt(id)!.Taken==1,"genaue Zahlung");
        var p=v.PoolAt(id)!;
        p.Taken=2;Reject(v);p.Taken=1;
        Check(Reload(v).F.Money==0,"leere Kasse gespeichert");
        Console.WriteLine("OK Fanggrenzen · kein Geld, volles Lager, fehlender Cent am Ufer, exakter Restbetrag, falsche Tagesmenge");
    }
    static void Landing(){
        for(int width=1;width<=3;width++)for(int angle=0;angle<360;angle++){
            var b=new Site(1,"pond",default,angle/90,0){Skew=angle%90,Extension=width-1};
            var p=b.Door;var local=b.Shape.Local(p.X+.5,p.Z+.5);
            Check(!b.Has(p)&&Math.Abs(local.Across)<.72&&local.Forward>=b.Depth*.5,"Steg "+angle);
        }
        Console.WriteLine("OK Steg · 1.080 Kombinationen aus Drehwinkel und Breite, Zugang vor der Stegmitte");
    }
    static void FromScratch(){
        var v=Valley.Create(61);
        var lake=v.S.Sites.Single(b=>b.Kind=="lake");
        int sales=0;decimal income=0,expense=0;
        Do(v.BuyRod());
        // Only income from real market trades. Two protected adults stay per species.
        while(v.F.Money<92m&&v.F.Day<=80){
            foreach(var key in new[]{"tench","carp"}){
                int n=v.PoolAt(lake.Id)!.Catchable(key,true);
                if(n==0)continue;
                Work(v,lake.Id,"catch",key,n);
                var lot=v.S.Lots.Single();
                var offer=v.Offer(v.Market.Id,key,lot.Q,lot.N)!;
                Do(v.Ship(offer));Done(v);income+=offer.Price;sales+=n;
            }
            expense+=v.F.Log.Cost;
            Do(v.Finish());
            Check(v.F.Money==32+income-expense&&v.Stock==0,"Kassensturz ohne Zuschüsse");
            v=Reload(v);
        }
        Check(v.F.Money>=92,"Dorfsee als Einstieg");
        Do(v.Build("pond",new(1,2)));int id=v.At(new(1,2))!.Id;
        Work(v,id,"stock","tench",2);
        Check(v.F.Money==32+income-expense-82.50m-8.90m,"Eigene Investition");
        int day=v.F.Day;
        for(int i=0;i<60&&v.PoolAt(id)!.Tench.Adults<3;i++)Do(v.Finish());
        v=Reload(v);Check(v.PoolAt(id)!.Tench.Adults>=3,"Erster eigener Nachwuchs");
        Work(v,id,"catch","tench");
        Check(v.Stock==1&&v.F.Money==32+income-expense-82.50m-8.90m-.65m,"Eigener Fang");
        Console.WriteLine(FormattableString.Invariant($"OK Teichstart · 32 EUR, {sales} verkauft · {income:F2} EUR Erlös · {expense:F2} EUR Angel, Karten und Köder · Teich mit zwei Schleien an Tag {day} · eigener Fang an Tag {v.F.Day} · {v.F.Money:F2} EUR übrig"));
    }
    static void Retrofit(Valley old){
        static bool Try(Valley v){
            var original=v.S.Sites.ToArray();
            int id=v.F.Next;
            var money=v.F.Money;
            var result=v.AddVillageLake();
            if(!result.Ok){Check(!v.Waters.Lake&&v.F.Next==id&&original.SequenceEqual(v.S.Sites),"Teilumbau");return false;}
            Check(!v.AddVillageLake().Ok&&v.Waters.LaterLake==id&&v.F.Next==id+1&&v.F.Money==money&&
                v.S.Sites.Take(original.Length).SequenceEqual(original),"Umbau einmalig");
            v=Reload(v);var lake=v.By(id)!;
            Check(v.Waters.Lake&&lake.Kind=="lake"&&v.PoolAt(id)!.Total>0&&v.Map.Find(v.Home.Door,lake.Door)!=null,"Altsee");
            v.S.Sites[v.S.Sites.IndexOf(lake)]=lake with{At=new(0,0)};
            Reject(v);
            return true;
        }
        Done(old);bool ok=Try(old);
        int n=0;
        for(uint i=1;i<=80;i++){
            var v=Valley.Populate(i,"Mila",false,(int)(i%2));
            if(Try(v))n++;
        }
        Console.WriteLine($"OK Ortsausbau · echte 0.2.0.14 {ok} · {n}/80 Bestandsorte · zwei Ortsgenerationen, unveränderte Objekt-IDs, doppelter Antrag und falsches Ufer");
        Check(ok&&n==80,"Kein Platz");
    }
    internal static void Run(){
        string file=Path.Combine(AppContext.BaseDirectory,"Fixtures","Hof0214.bloomtal");
        var old=ValleyStore.Decode(File.ReadAllBytes(file));
        Check(!old.Waters.Lake&&!old.Waters.Rod&&old.F.Market["carp"].History.Count==0&&Reload(old).F.Money==old.F.Money,"Altbestand");
        foreach(uint seed in Enumerable.Range(1,80).Select(x=>(uint)x)){
            var v=Valley.Create(seed);var lake=v.S.Sites.Single(b=>b.Kind=="lake");
            Check(lake.Cells().All(c=>v.At(c)==lake&&v.Land(c)?.Owner==1)&&v.Map.Find(v.Home.Door,lake.Door)!=null,"Uferzugang");
            if(seed%8==0)Reload(v);
        }
        Console.WriteLine("OK Gewässer · echter Hof 0.2.0.14, 80 neue Ortsgrundrisse, Zugang, Besitzgrenze");
        Retrofit(old);Limits();Landing();Village();Growth();FromScratch();LongRun(false);LongRun(true);
    }
}
