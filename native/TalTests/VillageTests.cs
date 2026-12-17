using Tal;
static class VillageTests
{
    static void Check(bool ok,string detail){
        if(!ok)throw new InvalidOperationException("Ortsprobe · "+detail);
    }
    static Valley Reload(Valley v)=>ValleyStore.Decode(ValleyStore.Encode(v));
    public static void Run(){
        byte[] previous=File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory,"Fixtures","Markt0209.bloomtal"));
        var old=ValleyStore.Decode(previous);
        Check(old.S.VillageEdition==0&&old.Selling&&old.F.Money==32&&old.S.Sites.All(b=>b.Kind is not ("border" or "lantern")),"Ortsstand aus 0.2.0.9");
        int number=old.F.Next;
        var doors=old.S.Sites.Select(s=>(s.Id,s.Door)).ToArray();
        old.Advance(90);
        var again=Reload(old);
        Check(again.F.Money==43.26m&&again.Stock==0&&!again.Selling&&again.F.Next==number&&
              again.S.Sites.Select(s=>(s.Id,s.Door)).SequenceEqual(doors),"Alte Übergabe und Objektkennungen");
        Console.WriteLine("OK Dorfbestand · Markt0209.bloomtal aus 0.2.0.9, laufende Abholung, 32,00 auf 43,26 EUR, alter Grundriss und IDs");
        var models=new HashSet<int>();
        var plots=new HashSet<int>();
        var orientations=new HashSet<int>();
        for(uint seed=1;seed<=128;seed++){
            var v=Valley.Create(seed);
            var houses=v.S.Sites.Where(b=>b.Kind is "hut" or "house" or "inn").ToArray();
            var looks=houses.Select(v.AddressOf).ToArray();
            Check(looks.Length==5&&looks.DistinctBy(x=>x.Form).Count()==5&&looks.DistinctBy(x=>x.Street).Count()==5,"Hausmix");
            Check(looks.Single(x=>x.Form==HouseForm.New).Year>=2019&&v.AddressOf(v.Home).Year<1970,"Baujahre");
            Check(v.S.Sites.Count(x=>x.Owner==0)==2&&v.F.Money==32&&v.S.People.Count==6,"Handstart");
            foreach(var l in looks)models.Add(l.ModelKey);
            plots.Add(houses.Single(x=>v.AddressOf(x).Form==HouseForm.New).Owner);
            orientations.Add(v.Market.Dir);
            Check(v.S.Sites.Count(x=>x.Kind=="lantern"&&x.Owner==1)==3&&v.S.Sites.Where(x=>x.Kind=="border").All(x=>v.Land(x.At)?.Owner==1&&!v.Map.Free(x.At)),"Gemeindeland und Hindernisse");
            v.F.Minutes=704;
            v.Advance(58/Valley.ClockRate);
            Check(v.Buyers.Select(a=>a.At).Distinct().Count()==4,"Getrennte Treffpunkte");
            Check(v.Buyers.All(a=>v.Companion(a) is {} p&&v.Companion(p)==a),"Gegenseitige Begrüßung");
            Check(v.Buyers.All(a=>v.At(a.At) is {Kind:"path",Owner:1}&&v.Whereabouts(a)=="Am Gasthof"),"Vier Gäste "+seed+" "+string.Join(",",v.Buyers.Select(v.Whereabouts)));
            if(seed%8==0){
                var copy=Reload(v);
                Check(houses.Select(copy.AddressOf).SequenceEqual(looks),"Beständigkeit");
            }
        }
        var invalid=Valley.Create(88);
        invalid.S.VillageEdition=2;
        try{ValleyStore.Encode(invalid);Check(false,"Nicht unterstützte Ortsversion akzeptiert");}
        catch(InvalidDataException){}
        invalid.S.VillageEdition=1;
        invalid.S.Sites.RemoveAll(site=>site.Kind=="border");
        try{ValleyStore.Encode(invalid);Check(false,"Unvollständige Gemeinde akzeptiert");}
        catch(InvalidDataException){}
        Check(orientations.Count==4&&models.Count==25&&plots.Count==3,"Drehungen, Neubau und Farbstellungen");
        Console.WriteLine("OK Ortsbild · 128 Seeds, 25 Hausvarianten, fünf Adressen, vier Drehungen, unveränderter Handstart und Ladeprobe");
        var calm=Valley.Create(263);
        calm.F.Minutes=1035;
        var rain=Reload(calm);
        rain.F.Weather="rain";calm.F.Weather="sun";
        rain.Advance(22);calm.Advance(22);
        Check(rain.Buyers.All(rain.Indoors)&&calm.Buyers.Any(x=>x.Metres>0),"Regen verkürzt Wege");
        calm.F.Minutes=1207;
        calm.Advance(20);
        Check(calm.Buyers.All(calm.Indoors)&&calm.Buyers.All(calm.WindowsLit),"Heimkehr vor der Nacht");
        double walks=calm.Buyers.Sum(a=>a.Metres);
        // Past midnight to 00:07, the same game time for any day length.
        calm.Advance((1447-calm.F.Minutes)/Valley.ClockRate);
        Check(calm.F.Day==2&&calm.Buyers.All(calm.Indoors)&&!calm.Buyers.Any(calm.WindowsLit)&&
              walks==calm.Buyers.Sum(a=>a.Metres),"Schlaf über Mitternacht");
        var run=Valley.Create(263);
        run.F.Minutes=734;
        run.Advance(4.4);
        var guest=run.Buyers.First(x=>x.Next!=null);
        int buyer=guest.Id;
        var resume=Reload(run);
        run.Advance(13);resume.Advance(13);
        Check(ValleyStore.Encode(run).SequenceEqual(ValleyStore.Encode(resume)),"Laden im Gehen");
        var shop=Valley.Create(263);
        shop.F.Minutes=734;
        shop.F.House["radish"][0]++;
        shop.S.Lots.Add(new(shop.F.Next++,"radish",0,1,shop.F.Day,shop.F.Day+Valley.ShelfLife("radish")-1));
        foreach(var b in shop.Buyers)b.Wallet=b.Id==buyer?180m:100m;
        shop.Advance(4.4);
        var offer=shop.Offer(shop.Market.Id,"radish",0,1)!;
        Check(offer.Buyer==buyer&&shop.S.People[buyer].Next!=null&&shop.Ship(offer).Ok,"Verkauf unterbricht Besuch");
        shop=Reload(shop);
        Check(shop.Whereabouts(shop.S.People[buyer])=="Zur Abholung","Abholweg nach Laden");
        for(int i=0;i<1100&&shop.Busy;i++)shop.Advance(.05);
        var shopper=shop.S.People[buyer];
        Check(shopper.Shopping is {K:"radish",Units:1}&&shop.Whereabouts(shopper)=="Mit Einkauf heim","Sichtbare Übergabe");
        shop=Reload(shop);
        Check(shop.S.People[buyer].Shopping==shopper.Shopping,"Beleg beim Laden");
        var tampered=Reload(shop);
        tampered.S.People[buyer].Shopping=new("radish",-1);
        try{ValleyStore.Encode(tampered);Check(false,"Ungültiger Beleg");}catch(InvalidDataException){}
        shop.Advance(52);
        Check(!shop.Busy&&shop.Stock==0&&shop.S.People[buyer].Wallet==180m-offer.Price&&shop.F.Money==32m+offer.Price&&
            shop.S.People[buyer].Visits==1,"Genau eine Zahlung");
        shop.Advance(30);
        Check(shop.Indoors(shop.S.People[buyer])&&shop.S.People[buyer].Shopping==null,"Rückkehr in den Tagesablauf");
        Console.WriteLine("OK Tageswege · Regen, Heimkehr, Fenster, Nacht, Laden unterwegs, Marktübergabe und genau eine Zahlung");
    }
}
