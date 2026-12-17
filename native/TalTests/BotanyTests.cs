using System.Security.Cryptography;
using System.Text;
using Bloom;
using Tal;

static class BotanyTests
{
    static void Check(bool ok,string label){
        if(!ok)throw new InvalidOperationException("Gartenbuch · "+label);
    }
    static void Ok(Result r)=>Check(r.Ok,r.Message);
    static void Done(Valley v){
        int steps=0;
        while(v.Busy||v.Player.Next!=null||v.Helper.Next!=null){
            Check(steps++<600,"Arbeit hängt");
            v.Advance(.25);
        }
    }
    static void Work(Valley v,Result r){Ok(r);Done(v);}
    static Valley Reload(Valley v){
        byte[] file=ValleyStore.Encode(v);
        var other=ValleyStore.Decode(file);
        Check(file.SequenceEqual(ValleyStore.Encode(other)),"Wiedereinlesen nicht identisch");
        return other;
    }
    static void Index(){
        var flat=new Game();
        flat.S.Tiles.Clear();
        var bed=new Tile();
        flat.S.Weather="sun";
        flat.S.Tiles.Add(new(){Kind="sprinkler"});
        Check(flat.Moisture(bed)==100,"Sprinkler im Ursprungskern");
        var field=new Game(flat.S){RainStoredInSoil=true};
        bed.Soil.Moisture=24;
        field.S.Options.Reserve=true;
        Check(field.Moisture(bed)==24,"Räumlicher Hof bucht Wassermengen nur einmal");
        var a=Valley.Atlas;
        // Die 231 Namen des Pflanzenauftrags bleiben unverändert und in ihrer Reihenfolge. Spätere Namen (ab FL-232) hängen
        // nur an, tragen eine Art und einen eigenen Beleg statt des Auftrags.
        string digest=Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(string.Concat(a.Names.Values.Take(231).Select(e=>e.Name+"\n")))));
        Check(digest.ToLowerInvariant()=="99a29eed5cdd0435b28a911960704586cb93b2e14eda61cb9534ade7d3263f8a","Namen aus dem Auftrag");
        var all=a.Names.Values;
        Check(all.Skip(231).Select(x=>x.Name).SequenceEqual(["Granatapfel"])&&all.Skip(231).All(x=>x.Taxon.Species!=""&&x.Evidence!="auftrag"),"Spätere Namen");
        Check(all.Count(x=>x.Taxon.Group=="Pflanze")==223&&all.Count(x=>x.Taxon.Group=="Pilz")==8&&all.Single(x=>x.Taxon.Group=="Flechte").Name=="Isländisch Moos","Gruppen");
        Taxon Find(string name)=>all.Single(x=>x.Name==name).Taxon;
        Check(Find("Mangold")==Find("Rote Bete")&&Find("Grünkohl")==Find("Kohlrabi")&&Find("Kürbis")==Find("Zucchini"),"Kulturform");
        Check(Find("Minze").Species==""&&Find("Wasserminze")!=Find("Pfefferminze")&&Find("Nussbaum").Genus==Find("Walnuss").Genus,"Gattung");
        var v=Valley.Create(61);
        Check(v.F.Seeds.Count==30&&v.F.Seeds.Values.Sum()==6&&v.F.Money==32&&v.Stock==0&&v.F.Tiles.Count==0&&
            v.Diary.Picks.Count==0&&!Data.Book.Crop("pea")&&v.S.Sites.Count(s=>s.Owner==0)==2,"Handstart");
        foreach(var e in all.Where(x=>!a.ByName.ContainsKey(x.Id)))
            Check(!v.Buy(e.Id).Ok&&!v.Buy(e.Name).Ok&&!v.Order("sow",new(0,0),e.Id).Ok,"keine Lizenz durch Lexikon");
        Check(!v.Star("FL-000")&&v.Star("FL-004")&&v.Star("FL-004")&&v.Star("FL-047"),"Merkliste");
        v.Observe("FL-047","Korb fürs Dorf\n");v=Reload(v);
        Check(v.Diary.Notes["FL-047"]=="Korb fürs Dorf"&&v.Diary.Stars.SequenceEqual(["FL-047"]),"Notiz");
        using var s=new StreamReader(typeof(Valley).Assembly.GetManifestResourceStream("Flora.Kulturen.json")!);
        string data=s.ReadToEnd();
        foreach(var bad in new[]{data.Replace("FL-013","FL-047"),data.Replace("FL-013","FL-123"),data.Replace("\"peak\": 72","\"peak\": 99"),
            data.Replace("\"across\": 4","\"across\": 0"),data.Replace("\"seed\": 8.35","\"seed\": 8.359"),data.Replace("\"model\": \"pea\"","\"model\": \"none\"")}){
            try{
                var copy=Data.Copy(Data.Book);copy.Goods.Add("apple",Valley.Content.Goods["apple"]);
                _=new PlantAtlas(copy,bad);throw new Exception("Fehlerhafte Stammdaten akzeptiert");
            }catch(InvalidDataException){}
        }
        var old=ValleyStore.Decode(File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory,"Fixtures","Hof0215.bloomtal")));
        Check(old.F.Seeds["pea"]==0&&old.F.Market["pea"].History.Count==0&&old.Diary.Since==old.F.Day,"alte Preise");
        old=Reload(old);Done(old);Ok(old.Finish());Check(Reload(old).F.Market["pea"].History.Count==1,"erster neuer Preis");
        Console.WriteLine("OK Pflanzenbuch · 231 Originalnamen, 222 Pflanzenbegriffe, 8 Pilze, 1 Flechte, Kulturformen, sechs Fehleingaben, eigene Notiz, Altspielstand 0.2.0.15");
    }
    static Tile Plant(Valley v,Cell where,string key,int density=0){
        if(v.At(where)==null)Work(v,v.Order("hoe",where));
        int n=Planting.For(Valley.Content.Goods[key],density).Portions;
        Ok(v.Buy(key,n));
        Work(v,v.Order("sow",where,key,density));
        return v.F.Find(v.At(where)!.Id)!;
    }
    static void Grow(Valley v,Tile bed){
        var at=v.By(bed.Id)!.At;
        while(!bed.Ready){
            if(bed.Weed)Work(v,v.Order("weed",at));
            if(v.S.Water.Need(bed)>0)Work(v,v.Order("water",at));
            int age=bed.Age;
            Ok(v.Finish());Check(bed.Age==age+1,"Anbau");
        }
    }
    static void Round(PlantProfile p,int d){
        var v=Valley.Create(61);
        var g=p.Good!;
        var pos=new Cell(0,0);
        var raw=ValleyStore.Encode(v);
        var plan=v.PlanHarvest(p.Key,d);
        Check(raw.SequenceEqual(ValleyStore.Encode(v)),"Kostenvorschau bucht");
        var plant=Plant(v,pos,p.Key,d);
        var site=v.Outlook(plant,p.Key,d);
        Check(!string.IsNullOrWhiteSpace(site.Message)&&(!site.Stress||!site.Message.Contains("ohne Belastung")),"Standorthinweis");
        Check(p.Stage(plant)=="Keimung"&&!p.Best(3)&&Enumerable.Range(0,3).Any(p.Best),"Keimung und Saisonempfehlung");
        decimal paid=32-v.F.Money;
        Check(plan.Seeds==paid&&plan.Days==g.Days&&plan.Units==Planting.For(plant).Yield&&
            plan.Grade==(d==1?0:1)&&plan.AfterSeed==Enumerable.Range(0,plan.Units).Sum(i=>v.Game.Price(p.Key,plan.Grade,i))-paid,"Vorschau der ersten Ernte");
        Check(paid==g.Seed*(d>0?2:1)&&plant.Definition==g,"Kauf");
        Check(Planting.For(plant).Water<Planting.For(g,d).Water&&v.F.Seeds[p.Key]==0,"Keimphase");
        if(d==-2)Check(Planting.For(plant).Plants==1&&v.Game.WeedChance(plant)>.11,"Einzelexemplar");
        int units=0;decimal sales=0;
        for(int i=0;i<g.Cycles;i++){
            int predicted=v.Game.HarvestUnits(plant);
            Grow(v,plant);
            Check(v.Game.HarvestUnits(plant)==predicted,"Prognose");
            var ripe=Reload(v);plant=ripe.F.Tiles.Single();v=ripe;
            Check(plant.Ready&&p.Stage(plant)=="Erntereif"&&Planting.For(plant).Water>=Planting.For(g,d).Water,"Spitzenbedarf");
            Work(v,v.Order("harvest",pos));
            var lot=v.S.Lots.Single();
            Check(lot.N==predicted&&lot.Until==v.F.Day+p.Keep-1&&v.Stock==lot.N&&lot.K==p.Key,"Charge");
            if(p.Key=="bean")Check(v.Snack()==null,"Bohnen nicht roh");
            var offer=v.Offer(v.Market.Id,p.Key,lot.Q,lot.N)!;
            var buyer=v.S.People[offer.Buyer];var before=buyer.Wallet;
            Work(v,v.Ship(offer));units+=lot.N;sales+=offer.Price;
            Check(buyer.Wallet==before-offer.Price&&v.Stock==0&&v.F.Money==32-paid+sales&&v.Diary.Picks[p.Key].Units==units,"Buchung");
        }
        Check(plant.Crop==""&&Reload(v).Diary.Picks[p.Key].Rounds==g.Cycles,"Erntefolge");
    }
    static void Kitchen(PlantProfile p){
        var v=Valley.Create(263);v.F.Money=250;
        Ok(v.Build("kitchen",new(4,3)));
        var k=v.S.Workshops.Single().Id;
        var t=Plant(v,new(0,0),p.Key);
        Grow(v,t);Work(v,v.Order("harvest",new(0,0)));
        var jar=p.Process!;
        var lot=v.S.Lots.Single();var money=v.F.Money;var water=v.S.Water.Total;
        Ok(v.Prepare(k,jar.Key,lot.Q));v=Reload(v);Done(v);
        Check(v.Stock==0&&v.F.Money==money-jar.Cost&&v.S.Water.Total==water+Valley.PotWater&&v.F.Kitchen.Single().K==jar.Key,"Verarbeitung");
        Check(!v.Prepare(k,jar.Key,lot.Q).Ok,"Zutaten doppelt");
        for(int i=0;i<jar.Nights;i++)Ok(v.Finish());
        v=Reload(v);Work(v,v.FetchJar(k,v.F.Kitchen.Single().Id));
        var product=v.S.Lots.Single();
        Check(product.K==jar.Key&&product.Q==lot.Q&&product.Until+1-v.F.Day==jar.Keep&&product.N==1,"Produkt");
        var deal=v.Offer(v.Market.Id,jar.Key,product.Q,1)!;
        Work(v,v.Ship(deal));Check(Reload(v).F.Money==money-jar.Cost+deal.Price,"Verkauf");
    }
    static void Replant(string key){
        var v=Valley.Create(61);
        var at=new Cell(0,0);var t=Plant(v,at,key);
        Grow(v,t);Ok(v.Finish());
        Check(!v.Order("save_seed",at).Ok,"zu früh");
        Ok(v.Finish());Ok(v.Order("save_seed",at));Check(!v.Order("harvest",at).Ok,"Doppelverwendung");
        v.Cancel();Done(v);Check(v.Stock==0&&t.Ready&&v.F.Seeds[key]==0,"Storno");
        // The seed carrier gives as many portions as it would have borne units.
        int units=v.Game.HarvestUnits(t);
        Ok(v.Order("save_seed",at));v.Advance(.4);v=Reload(v);Done(v);
        Check(units==2&&v.F.Seeds[key]==units&&v.Stock==0&&v.Diary.OwnSeeds[key]==units&&v.F.Tiles.Single().Crop==""&&!v.Order("harvest",at).Ok,"Saatbilanz");
        var line=v.SeedLines(key).Single();
        Check(line.Seeds==units&&v.TradeStock(key)==0&&line.Generation==1,"Saatposten");
        Work(v,v.Order("sow",at,key));v=Reload(v);
        Check(v.F.Seeds[key]==units-1&&v.SeedLines(key).Single().Seeds==units-1&&v.StrainOf(v.F.Tiles.Single()).Id==line.Id,"Wiederaussaat");
    }
    static void Exposure(){
        var v=Valley.Create(61);v.F.Money=300;
        // Die Probe sättigt die Beete von Hand. Ohne die Regel Dauerregen zählt das nicht als Staunässe.
        Ok(v.SetWetRule(0));
        var n=Plant(v,new(0,0),"spinach");
        var s=Plant(v,new(0,2),"sunflower");
        var c=Plant(v,new(3,0),"spinach");
        s.Age=s.Definition.Days;
        v.F.Options.Length=7;
        for(int i=0;i<7;i++)Ok(v.Finish());
        n.Age=c.Age=0;n.Care=c.Care=0;n.Weed=c.Weed=false;
        for(int i=0;i<2;i++){
            v.F.Weather="sun";c.Soil.Moisture=n.Soil.Moisture=100;
            Check(!v.Outlook(n,n.Crop,0).Stress&&v.Outlook(c,c.Crop,0).Heat,"Sommerschatten");
            Check(v.Locations().Any(item=>item.Bed==c&&item.Site.Heat)&&!v.Locations().Any(item=>item.Bed==n&&item.Site.Stress),"Risikovergleich");
            Ok(v.Finish());
        }
        Check(n.Exposure==0&&c.Exposure==2&&v.Game.Grade(c)==v.Game.Grade(n)-1,"Sonnenwirkung");
        v=Reload(v);Check(v.F.Find(c.Id)!.Exposure==2,"gespeicherte Güte");
        var a=Plant(v,new(-4,1),"chard",1);
        var b=Plant(v,new(-2,1),"kohlrabi",1);
        a.Age=b.Age=1;
        Check(v.Outlook(a,a.Crop,1).Crowded,"Wurzelraum");
        b.Density=0;Check(!v.Outlook(a,a.Crop,1).Crowded,"Lockerung");
        v.SetSiteEffects(false);Check(!v.Outlook(a,a.Crop,1).Stress,"optional");
        v.SetSiteEffects(true);
        Ok(v.Build("glass",new(4,4)));
        var glass=Plant(v,new(4,4),"basil");
        var outside=Plant(v,new(1,5),"basil");
        v.F.Calendar=21;
        Check(v.Outlook(outside,"basil",0).Cold&&!v.Outlook(glass,"basil",0).Cold,"Schutz");
        Console.WriteLine("OK Standort · Sommerschutz, Qualität, Wurzelkonkurrenz, Abstand, Option und Winter unter Glas");
    }
    public static void Run(){
        Index();
        foreach(var p in Valley.Atlas.Profiles.Values.Where(p=>p.Added)){
            foreach(int d in new[]{-2,-1,0,1})Round(p,d);
            if(p.Process!=null)Kitchen(p);
        }
        var added=Valley.Atlas.Profiles.Values.Where(p=>p.Added).ToArray();
        Console.WriteLine($"OK Kulturfolge · {added.Length} Kulturen × 4 Pflanzmuster mit Kostenvorschau bis zum Dorfverkauf, Wasserstufen, Nachschnitt, Haltbarkeit, {added.Count(p=>p.Process!=null)} Rezepte, 2 l am Herd, Kasse und Gegenkonto");
        Replant("pea");Replant("bean");
        Console.WriteLine("OK Saatgewinn · Erbse und Buschbohne, Reife, Storno, Exklusivität, laufender Auftrag und Wiederaussaat");
        Exposure();
    }
}
