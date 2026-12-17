using System.Diagnostics;
using System.Text.Json;
using Bloom;
using Tal;

static class ContentTests
{
    static void Check(bool yes,string msg){if(!yes)throw new InvalidOperationException("Bloom Content · "+msg);}
    static void Ok(Result r)=>Check(r.Ok,r.Message);
    static void Work(Valley v,Result r){Ok(r);v.Advance(100);Check(!v.Busy,"Auftrag hängt");}
    static Valley Reload(Valley v){
        var bytes=ValleyStore.Encode(v);
        var after=ValleyStore.Decode(bytes);
        Check(bytes.SequenceEqual(ValleyStore.Encode(after)),"Rundlauf");
        return after;
    }
    static void Corrupt(Valley v,Action<Valley> edit){
        var copy=Reload(v);edit(copy);
        try{ValleyStore.Encode(copy);}catch(InvalidDataException){return;}
        throw new Exception("Beschädigung angenommen");
    }
    static Site Design(Cell site,string? id)=>new(0,"apple",site,0,0){Cultivar=id};
    static void Plant(Valley v,Cell site,string id)=>Work(v,v.BuildSite(Design(site,id)));
    static void Next(Valley v){
        foreach(var b in v.S.Sites.Where(b=>b.Kind=="apple"))
            if(v.F.Weather!="rain"&&v.Fruit(b.Id)!.Moisture<4)Work(v,v.Order("water",b.At));
        Ok(v.Finish());
    }
    static Valley Kitchen(){
        var v=Valley.Create(263);v.F.Money=500;
        Ok(v.Build("kitchen",new(4,3)));return v;
    }
    internal static void Trial(){
        var db=Valley.Library;
        foreach(var item in db.Varieties.Values){
            var v=Valley.Create(263);v.F.Money=500;
            Plant(v,new(-4,1),item.Id);
            Check(Reload(v).F.Money==500-item.Orchard!.Price,item.Id);
        }
        foreach(var e in db.Recipes.Values){
            var v=Kitchen();int stove=v.S.Workshops.Single().Id;
            var c=e.Cooking!;string fruit=Valley.Content.Goods[e.Key].Input;
            v.F.Bag[fruit][1]=c.Count;
            v.S.Lots.Add(fruit=="apple"?new(v.F.Next++,"apple",1,c.Count,v.F.Day,v.F.Day+Valley.ShelfLife("apple")-1):
                new(v.F.Next++,fruit,1,c.Count,v.F.Day,v.F.Day+db.Varieties[c.Preferred].Orchard!.Keep-1){Cultivar=c.Preferred});
            Ok(v.BuyPacks(e.Pack,1));Work(v,v.Prepare(stove,e.Key,1));
            for(int i=0;i<c.Nights;i++)Ok(v.Finish());
            Work(v,v.FetchJar(stove,v.F.Kitchen.Single().Id));
            Check(Reload(v).F.Amount(e.Key)==1,e.Id);
        }
        Console.WriteLine($"OK Studio · {db.Varieties.Count} Pflanzungen und {db.Recipes.Count} Rezepte im isolierten Kern");
    }
    // Ressourcenregister (BP-115.05): acht Zustände je Karte, Integrationsquote, Herkunft und Absatz jeder Ware,
    // Dubletten. Gegenproben mit einer Ware ohne Karte und einer Ware ohne Absatz.
    static void Register(BloomContent db){
        var book=Valley.Content;
        var register=ResourceRegister.Entries(db,book);
        ResourceRegister.Validate(register,db,book,Valley.Atlas);
        var quota=ResourceRegister.Quota(register,db);
        int playable=register.Count(e=>e.Level>=6),complete=register.Count(e=>e.Level==8);
        Check(playable==db.Cards.Values.Count(c=>c.Playable)&&quota.Sum(q=>q.Cards)==db.Cards.Count&&quota.Length==db.Groups.Count&&
            quota.Sum(q=>q.Playable)==playable&&quota.Sum(q=>q.Complete)==complete&&complete>0&&complete<playable,"Quote");
        var wares=register.Where(e=>e.Group=="ware"&&book.Goods.ContainsKey(e.Id[5..])).ToArray();
        ResourceEntry Ware(string k)=>wares.Single(e=>e.Id=="ware."+k);
        Check(wares.Length==book.Goods.Count&&Ware("plum").Origins.SequenceEqual(["Anbau"])&&Ware("egg").Origins.SequenceEqual(["Tierhaltung"])&&
            Ware("carp").Origins.SequenceEqual(["Teich"])&&Ware("apfelmus").Origins.SequenceEqual(["Hofküche"])&&
            Ware("apple").Sinks.Contains("Verarbeitung")&&Ware("apple").Sinks.Contains("Markt")&&Ware("pflaumenmus").Origins.SequenceEqual(["Hofküche"])&&
            Ware("plum").Sinks.Contains("Verarbeitung")&&Ware("quince").Sinks.Contains("Verarbeitung"),"Herkunft und Absatz");
        var only=register.Where(e=>e.Group=="ware"&&e.Level<6).Select(e=>e.Name).ToArray();
        Check(only.Contains("Ziegenmilch")&&only.Contains("Blütenhonig")&&register.Single(e=>e.Id=="tier.ziege").Gaps.SequenceEqual(["ohne Spielfunktion"]),"nur katalogisiert");
        Check(register.Single(e=>e.Id=="tier.huhn").Level>=6&&register.All(e=>e.Level<8||e.Gaps.Length==0),"Zustände");
        var genera=ResourceRegister.SharedGenera(Valley.Atlas);
        Check(genera.Any(g=>g.SequenceEqual(["Chili","Paprika"])),"Gattung mit mehreren Namen");
        void Rejects(Catalog trial,string what){
            try{ResourceRegister.Validate(ResourceRegister.Entries(db,trial),db,trial,Valley.Atlas);}
            catch(InvalidDataException){return;}
            throw new Exception("Ressourcenregister nimmt "+what+" an");
        }
        Rejects(new Catalog{Goods=new(book.Goods){["probe"]=new(){Name="Probe",Base=1}},Buyers=book.Buyers},"eine Ware ohne Karte");
        Rejects(new Catalog{Goods=new(book.Goods){["radish"]=new(){Name="Radieschen",Days=1}},Buyers=[]},"eine Ware ohne Absatz");
        Console.WriteLine($"OK RESSOURCENREGISTER · {register.Length} Karten in {quota.Length} Gruppen · {playable} spielbar ({100*playable/register.Length} %) · "+
            $"{complete} vollständig integriert · {wares.Length} Waren mit Herkunft und Absatz · {only.Length} Waren nur katalogisiert · "+
            $"{genera.Length} Gattungen mit mehreren Namen ({string.Join(", ",genera.Select(g=>string.Join("/",g)))}) · Gegenproben Ware ohne Karte und ohne Absatz");
    }
    public static void Run(){
        var db=Valley.Library;
        Check(db.Groups.Count==32&&db.Cards.Count==db.Groups.Values.Sum(g=>g.Entries.Count)&&db.Cards.Values.All(e=>e.Status.Contains("Katalogisiert")&&!e.Status.Contains("Freigegeben")),"Register");
        Check(db.Search("MALUS domestica","flora",true).Any(e=>e.Id=="FL-004")&&
            db.Search("kuehl",playable:false).Any(e=>e.Id=="innen.kuehlung")&&!db.Search("Rotes Höhenvieh",playable:true).Any(),"Filter");
        foreach(var e in db.Cards.Values){
            foreach(string k in e.Links)Check(db.Related(k).Contains(e.Id),"Gegenverweis "+e.Id);
            Check(e.Licence!=""&&e.Source.Split(',').All(db.Sources.ContainsKey),"Quellen");
        }
        Check(!db.Estimate("motor.a24",1.75m).Implements.Contains("geraet.mulch")&&db.Estimate("motor.a42",1.75m).Implements.Contains("geraet.mulch")&&
            db.Estimate("motor.e32",.35m).Hourly==4.20m&&db.Estimate("motor.b115",1.80m).Implements.Contains("geraet.grubber")&&
            db.Estimate("motor.t50",.25m).Implements.SequenceEqual(new[]{"geraet.kuehl"}),"Gerät");
        Console.WriteLine($"OK Katalog · {db.Groups.Count} Gruppen · {db.Cards.Count} Karten · {db.Cards.Values.Count(c=>c.Playable)} mit Spielbezug · Quellen, Rückverweise, Suche, 3 Anschlüsse, Leistung und Stromkosten");
        Register(db);
        var v=Valley.Create(263);
        var loc=new Cell(-4,1);var second=new Cell(1,1);
        Check(!v.BuyPacks("pack.klein",1).Ok&&v.Packs.Stored==0&&v.S.Trees.Count==0&&v.F.Money==32&&v.S.Workshops.Count==0,"Handstart");
        Check(!v.BuildSite(Design(loc,"sort.fehlt")).Ok&&!(new Blueprint("coop",[loc]){Cultivar="sort.cox"}).Valid,"Sortenschutz");
        Ok(v.SavePhase(new Blueprint("apple",[loc]){Cultivar="sort.cox"}));
        Ok(v.BuildSite(Design(loc,"sort.discovery")));v.Advance(.4);
        v=Reload(v);Check(v.Phase(0)!.MoveTo(second,1)!.Cultivar=="sort.cox","Bauplan");
        v.Cancel();v.Advance(100);Check(v.F.Money==32&&v.S.Trees.Count==0,"Abbruch Baum");
        Ok(v.BuildSite(Design(loc,"sort.discovery")));v.Advance(.2);v=Reload(v);v.Advance(100);
        Check(v.F.Money==12.05m&&v.At(loc)?.Cultivar=="sort.discovery","Pflanzpreis");
        Check(!v.BuildSite(Design(second,"sort.cox")).Ok&&v.S.Trees.Count==1,"Guthaben");
        for(int i=0;i<16&&v.S.Trees[0].Fruit==0;i++)Next(v);
        Check(v.S.Trees[0].Fruit==3,"Einzelbaum");
        Work(v,v.Order("pick",loc));v=Reload(v);
        Check(v.S.Lots.Single().Until==v.F.Day+2&&v.S.Lots[0].Cultivar=="sort.discovery","Sommerlos");
        Corrupt(v,w=>w.S.Lots[0]=w.S.Lots[0] with{Cultivar="sort.cox"});
        var expired=Reload(v);for(int i=0;i<3;i++)Ok(expired.Finish());Check(expired.Stock==0,"Los abgelaufen");
        var sale=v.Offer(v.Market.Id,"apple",1,3)!;Work(v,v.Ship(sale));Check(v.F.Money==12.05m+sale.Price&&v.Stock==0,"Einlösen");
        Console.WriteLine($"OK Handstart · 32,00 EUR · Discovery · 3 Früchte · {Euro.Show(sale.Price)} direkt · {Euro.Show(v.F.Money)} Kasse · alternativ nach 3 Tagen verdorben");
        foreach(var (a,b,ab,ba) in new[]{("cox","bramley",false,true),("grieve","discovery",true,true),("cox","cox",false,false)}){
            v=Kitchen();Plant(v,loc,"sort."+a);Plant(v,second,"sort."+b);
            for(int i=0;i<7;i++)Next(v);
            Check(v.Pair(v.At(loc)!)==ab&&v.Pair(v.At(second)!)==ba,"Pollen "+a+b);
            Check(!v.Pair(Design(new(11,10),"sort.grieve")),"Grenze");
        }
        // Weitere Obstbäume: Jede Sorte trägt ihre eigene Frucht, lagert sie als eigene Ware und verkauft sie am Markt.
        // Bestäuben kann nur ein Baum derselben Frucht.
        var fruits=new List<string>();
        foreach(var card in db.Varieties.Values.Where(c=>c.Orchard!.Fruit!="apple")){
            var fruit=Valley.FruitOf(card.Id);
            v=Kitchen();decimal funds=v.F.Money;Plant(v,loc,card.Id);
            Check(funds-v.F.Money==card.Orchard!.Price&&v.At(loc)!.Cultivar==card.Id,"Kauf und Pflanzung "+card.Id);
            for(int i=0;i<160&&v.S.Trees[0].Fruit==0;i++)Next(v);
            int n=v.S.Trees[0].Fruit;
            Check(n==card.Orchard!.Alone&&Valley.Content.Goods[fruit.Key].Name==fruit.Name,"Ertrag "+card.Id);
            // Heute am Hof nennt Baum und Frucht beim Namen. Die Zeile gilt dem laufenden Hof nach den ersten Verkäufen.
            var running=Reload(v);running.F.Stats["sold"]=Valley.SeasonedSales;
            var hint=running.NextStep();
            Check(hint.Title==$"Der {fruit.Tree} trägt {n} reife {fruit.Plural}"&&hint.Site==v.At(loc)!.Id,"Heute am Hof "+card.Id+" · "+hint.Title);
            Work(v,v.Order("pick",loc));v=Reload(v);
            var lot=v.S.Lots.Single();
            Check(lot.K==fruit.Key&&lot.N==n&&lot.Cultivar==card.Id&&lot.Until==v.F.Day+card.Orchard.Keep-1&&
                v.F.Collection[fruit.Key]==n&&v.F.Collection.GetValueOrDefault("apple")==0,"Ernte "+card.Id);
            var sold=v.Offer(v.Market.Id,fruit.Key,1,n)!;decimal cash=v.F.Money;
            Work(v,v.Ship(sold));Check(v.F.Money==cash+sold.Price&&v.Stock==0,"Verkauf "+card.Id);
            fruits.Add($"{fruit.Name} {n}");
        }
        v=Kitchen();Plant(v,loc,"sort.apfelquitte");Plant(v,second,"sort.discovery");
        for(int i=0;i<7;i++)Next(v);
        Check(!v.Pair(v.At(loc)!)&&!v.Pair(v.At(second)!),"Pollen nur innerhalb einer Frucht");
        Check(Valley.FruitOf(null).Key=="apple"&&Valley.FruitOf("sort.cox").Key=="apple","Apfel ohne Angabe");
        Console.WriteLine($"OK Obstbäume · {string.Join(", ",fruits)} · Kauf, Heute am Hof, eigene Ware mit Sorte, Lagerfrist der Sorte, Laden, Verkauf, Pollen nur je Frucht");
        foreach(var (key,r) in db.Recipes){
            var sample=Kitchen();
            var c=r.Cooking!;string id=c.Preferred;string fruit=Valley.FruitOf(id).Key;
            sample.F.Bag[fruit][1]=c.Count;
            sample.S.Lots.Add(new(sample.F.Next++,fruit,1,c.Count,sample.F.Day,sample.F.Day+db.Varieties[id].Orchard!.Keep-1){Cultivar=id});
            Ok(sample.BuyPacks(r.Pack,1));
            var plan=sample.ForecastBatch(key,1);
            Check(plan.OutputGrade==2&&plan.Origin==id,"passende Ernte");
            Work(sample,sample.Prepare(sample.S.Workshops.Single().Id,key,1));
            sample=Reload(sample);
            Check(sample.F.Kitchen.Single().Q==2&&sample.Packs.Origins.Single().Value==id,"Sortenbonus");
            for(int i=0;i<c.Nights+c.Keep;i++)Ok(sample.Finish());
            Check(Reload(sample).Packs.Origins.Count==0&&sample.F.Kitchen.Count==0,"Verderb am Herd");
        }
        Console.WriteLine($"OK Sortenrein · alle {db.Recipes.Count} Paarungen bis Güte 2, Herkunft, Lagerfrist und Verderb am Herd");
        Console.WriteLine("OK Obstwiese · gleiche Sorte, Fremdsorte, einseitiger Pollen, Reichweite, Entwurf, Abbruch, verdorbenes und falsches Los");
        // Der volle Weg mit zwei Apfelsorten gilt den Apfelrezepten. Die übrigen Baumfrüchte folgen unten aus eigener Ernte.
        foreach(var (key,e) in db.Recipes.Where(x=>Valley.Content.Goods[x.Key].Input=="apple")){
            v=Kitchen();var g=e.Cooking!;int stove=v.S.Workshops.Single().Id;
            Plant(v,loc,"sort.grieve");Plant(v,second,"sort.discovery");
            for(int i=0;i<18&&v.S.Trees[0].Fruit==0;i++)Next(v);
            Work(v,v.Order("pick",loc));Work(v,v.Order("pick",second));
            Check(v.Allocate("apple",1,1).Single()==v.S.Lots[1].Id,"früheste Fälligkeit");
            decimal start=v.F.Money;int stock=v.Stock;
            var quote=v.ForecastBatch(key,1);
            Check(!v.Prepare(stove,key,1).Ok&&!v.Game.Cook(key,1).Ok&&v.Stock==stock&&v.F.Money==start&&quote.NeedPurchase,"fehlende Hülle");
            Check(!v.BuyPacks("pack.kiste",1).Ok&&!v.BuyPacks(e.Pack,-1).Ok&&!v.BuyPacks(e.Pack,25).Ok,"Mengen");
            Ok(v.BuyPacks(e.Pack,6));
            decimal due=Euro.Round(db.Packaging[e.Pack].Container!.Price*5.4m);
            Check(v.Packs.Stored==6&&v.F.Money==start-due&&!v.BuyPacks(e.Pack,19).Ok&&v.Packs.Paid==due,"Gebindekosten");
            Corrupt(v,w=>w.Packs.Used[e.Pack]=7);
            Ok(v.Prepare(stove,key,1));v.Cancel();v.Advance(100);Check(v.Stock==stock&&v.Packs.Stored==6&&v.F.Money==start-due,"Abbruch");
            decimal water=v.S.Water.Total;Ok(v.Prepare(stove,key,1));v.Advance(.2);v=Reload(v);v.Advance(100);
            Check(v.S.Water.Total==water+2&&v.F.Money==start-due-g.Cost&&v.Stock==stock-g.Count&&v.Packs.Stored==5,"Ansatz");
            Corrupt(v,w=>w.Packs.Used.Clear());
            v=Reload(v);
            for(int i=0;i<g.Nights;i++)Ok(v.Finish());
            int batch=v.F.Kitchen.Single().Id;Work(v,v.FetchJar(stove,batch));
            Check(!v.FetchJar(stove,batch).Ok&&v.S.Lots.Single(l=>l.K==key).Until==v.F.Day+g.Keep-1,"Doppelabholung");
            var finished=v.S.Lots.Single(l=>l.K==key);
            Check(finished.Q==quote.OutputGrade&&finished.Cultivar==quote.Origin&&(key!="apfelmus"||finished.Q==2),"Güte und Herkunft");
            sale=v.Offer(v.Market.Id,key,finished.Q,1)!;
            Ok(v.Ship(sale));v.Advance(.2);v=Reload(v);v.Advance(100);v=Reload(v);
            Check(v.F.Money==start-due-g.Cost+sale.Price&&v.F.Amount(key)==0&&!v.Ship(sale).Ok,"Verkauf");
            Ok(v.Dismantle(stove));v=Reload(v);
            Check(v.Packs.Stored==5&&!v.BuyPacks(e.Pack,1).Ok,"Rückbau");
            Ok(v.Build("kitchen",new(4,3)));Ok(v.BuyPacks(e.Pack,1));
            Check(Reload(v).Packs.Stored==6,"Wiederaufbau");
            Console.WriteLine($"OK {e.Name} · {g.Count} Früchte + 2 l + 1 × {e.Pack} · {g.Nights} Nacht/Nächte · {g.Keep} Tage · Handel {Euro.Show(sale.Price)} · Prüfung mit Abbruch und vier Ladepunkten");
        }
        // Baumobst in der Hofküche (BP-034.04): Jede Baumfrucht mit eigenem Rezept wird am Herd verarbeitet. Die geerntete
        // Sorte hebt die Güte, das Glas trägt sie bis zum Verkauf. Äpfel ersetzen eine andere Frucht nicht.
        var cooked=new List<string>();
        foreach(var (key,e) in db.Recipes.Where(x=>Valley.Content.Goods[x.Key].Input!="apple")){
            var g=e.Cooking!;var card=db.Varieties[g.Preferred];var fruit=Valley.FruitOf(card.Id);var good=Valley.Content.Goods[key];
            Check(good.Input==fruit.Key&&good.Ingredient==fruit.Name&&e.Links.Contains("ware."+fruit.Key)&&good.WeeklyDemand,"Zutat "+key);
            v=Kitchen();int stove=v.S.Workshops.Single().Id;Plant(v,loc,card.Id);
            for(int i=0;i<160&&v.S.Trees[0].Fruit==0;i++)Next(v);
            Check(v.S.Trees[0].Fruit>=g.Count,"Ertrag für "+key);
            Work(v,v.Order("pick",loc));v=Reload(v);
            var lot=v.S.Lots.Single();
            Check(lot.K==fruit.Key&&lot.Cultivar==card.Id,"Ernte "+key);
            Ok(v.BuyPacks(e.Pack,1));
            var apples=Kitchen();Ok(apples.BuyPacks(e.Pack,1));
            apples.F.Bag["apple"][lot.Q]=g.Count;
            apples.S.Lots.Add(new(apples.F.Next++,"apple",lot.Q,g.Count,apples.F.Day,apples.F.Day+Valley.ShelfLife("apple")-1));
            Check(apples.CheckCooking(apples.S.Workshops.Single().Id,key,lot.Q).Block==$"Es fehlen {g.Count} × {fruit.Name} in dieser Güte am Haus.","Fremde Frucht "+key);
            var quote=v.ForecastBatch(key,lot.Q);
            Check(quote.Origin==card.Id&&quote.OutputGrade==Math.Min(2,lot.Q+1)&&quote.Available==lot.N,"Vorschau "+key);
            decimal start=v.F.Money;
            Work(v,v.Prepare(stove,key,lot.Q));v=Reload(v);
            Check(v.F.Money==start-g.Cost&&v.S.Lots.Where(l=>l.K==fruit.Key).Sum(l=>l.N)==lot.N-g.Count&&v.Packs.Origins.Single().Value==card.Id,"Ansatz "+key);
            for(int i=0;i<g.Nights;i++)Ok(v.Finish());
            Work(v,v.FetchJar(stove,v.F.Kitchen.Single().Id));v=Reload(v);
            var jar=v.S.Lots.Single(l=>l.K==key);
            Check(jar.Cultivar==card.Id&&jar.Q==quote.OutputGrade&&jar.Until==v.F.Day+g.Keep-1,"Glas "+key);
            sale=v.Offer(v.Market.Id,key,jar.Q,1)!;decimal cash=v.F.Money;
            Work(v,v.Ship(sale));v=Reload(v);
            Check(v.F.Money==cash+sale.Price&&v.F.Amount(key)==0,"Verkauf "+key);
            cooked.Add($"{e.Name} aus {card.Name} {Euro.Show(sale.Price)}");
        }
        Console.WriteLine($"OK Baumobst in der Hofküche · {string.Join(", ",cooked)} · Ernte mit Sorte, Ansatz, Nächte am Herd, Glas mit Sorte und Güte, Laden, Verkauf, Äpfel als Ersatz abgelehnt");
    }
    public static void Years(int years){
        if(years is <1 or >100)throw new ArgumentOutOfRangeException(nameof(years));
        foreach(string variant in new[]{"discovery","cox","grieve","bramley"}){
            var v=Kitchen();int stove=v.S.Workshops.Single().Id;
            Cell a=new(-4,1),b=new(1,1);
            string partner="grieve";
            Plant(v,a,"sort."+variant);Plant(v,b,"sort."+partner);
            var baseline=ValleyStore.Encode(v);
            foreach(string market in new[]{"frisch","küche"}){
                v=ValleyStore.Decode(baseline);
                decimal balance=v.F.Money,revenue=0,cost=0;int fruit=0,jars=0,raw=0,used=0;
                var clock=Stopwatch.StartNew();
                void Sell(string k){
                    while(v.F.Amount(k)>0){
                        var t=v.Offer(v.Market.Id,k,v.S.Lots.First(l=>l.K==k).Q,6);
                        if(t==null)break;
                        Work(v,v.Ship(t));revenue+=t.Price;
                    }
                }
                for(int d=0;d<56*years;d++){
                    foreach(var id in v.Stove(stove)!.Ready.Keys.ToList()){
                        string k=v.Pot(id)!.K;Work(v,v.FetchJar(stove,id));Sell(k);
                    }
                    foreach(var at in new[]{a,b}){
                        var tree=v.Fruit(v.At(at)!.Id)!;if(tree.Fruit==0)continue;
                        fruit+=tree.Fruit;Work(v,v.Order("pick",at));
                    }
                    if(market!="frisch"&&v.F.Amount("apple")>1&&v.Stove(stove)!.Batches.Count<3){
                        var batch=Valley.Library.Recipes.Keys.Select(k=>v.ForecastBatch(k,1)).Where(p=>p.Available>=p.Recipe.Cooking!.Count&&p.Margin>0)
                            .OrderByDescending(p=>p.PerNight).FirstOrDefault();
                        if(batch!=null){
                            if(batch.NeedPurchase)Ok(v.BuyPacks(batch.Vessel.Id,6));
                            var g=batch.Recipe.Cooking!;
                            Work(v,v.Prepare(stove,batch.Recipe.Key,1));cost+=g.Cost;used+=g.Count;jars++;
                        }
                    }
                    raw+=v.F.Amount("apple");Sell("apple");
                    Next(v);
                    Check(v.F.Money==balance+revenue-cost-v.Packs.Paid&&v.Packs.Used.Values.Sum()==jars&&fruit==raw+used,"Bilanz "+d);
                    if(d%56==55)v=Reload(v);
                }
                int bytes=ValleyStore.Encode(v).Length;
                Console.WriteLine(JsonSerializer.Serialize(new{variant,partner,market,years,fruit,raw,used,jars,revenue,cost,packaging=v.Packs.Paid,opening=balance,closing=v.F.Money,bytes,elapsedMs=clock.ElapsedMilliseconds}));
            }
        }
        var db=Valley.Library;
        var watch=Stopwatch.StartNew();int hits=0;
        long allocated=GC.GetAllocatedBytesForCurrentThread();
        for(int i=0;i<10000;i++)hits+=db.Search(i%2==0?"Apfel":"Beet",playable:i%3==0).Count();
        Console.WriteLine(JsonSerializer.Serialize(new{queries=10000,entries=db.Cards.Count,hits,elapsedMs=watch.ElapsedMilliseconds,allocatedBytes=GC.GetAllocatedBytesForCurrentThread()-allocated}));
    }
}
