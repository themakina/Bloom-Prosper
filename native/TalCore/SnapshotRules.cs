using Bloom;
namespace Tal;

/// <summary>Domain checks shared by the writer and reader. The reader can reuse the validated world.</summary>
internal static class SnapshotRules
{
    internal static void Require(bool ok, string detail)
    {
        if (!ok) throw new InvalidDataException($"Ungültiger Tal-Spielstand ({detail}).");
    }

    internal static Valley Validate(State s, bool loading = false)
    {
        Require(s.Version == 2 && s.Body.Valid && s.Name == Valley.Clean(s.Name) && s.People.Count == 6 &&
                s.Land.Count == 9 && s.Sites.Count is > 0 and <= 5184 && s.Journal.Count <= 60 &&
                s.Journal.All(line => line.Length <= 512), "Welt");
        var f = s.Farm;
        Require(s.People.All(p => p.Road.Count <= Cell.Count), "Weglänge");
        Require(f.Day is >= 1 and < 10_000_000, "Spieltag");
        Require(s.VillageEdition is 0 or 1,"Unbekannter Ortsgrundriss");
        var original = Valley.Populate(s.Seed, s.Name, s.Male, s.VillageEdition,s.Fishery!.Lake&&s.Fishery.LaterLake==0);
        Site? extra=null;
        if(s.Fishery.LaterLake!=0){
            Require(s.Fishery.Lake&&s.Fishery.LaterLake>=original.F.Next,"Dorfsee-ID");
            extra=original.VillageInfill(s.Fishery.LaterLake);
            Require(extra!=null&&s.Sites.Contains(extra),"Dorfsee im Bestand");
        }
        Require(s.Village == original.S.Village && Valley.ValidRequests(f,original.F.World.Seed), "Region");
        Require(s.Shifts >= 0 && s.Shifts <= f.Day && s.Trips is >= 0 and <= 4 &&
                (s.Shifts == f.Day || s.Trips == 0) && s.Spoiled >= 0, "Schicht");
        s.Water.Validate();
        if(s.Water.Quality is {} q){
            var beds=f.Tiles.Select(t=>t.Id).ToHashSet();
            Require(q.LastDose==null||q.LastDose.All(p=>beds.Contains(p.Key)&&p.Value.Valid&&p.Value.Litres is >0 and <=60),
                "Letzte Wassergabe");
            Require(q.Valid(s.Water,f.Day,s.Seed)&&q.Root.Keys.All(beds.Contains),"Wasserherkunft, Salzfracht oder Messwerte");
            decimal charged=f.Reports.Sum(row=>row.Log.Expense.GetValueOrDefault("Wasseraufbereitung"))
                +f.Log.Expense.GetValueOrDefault("Wasseraufbereitung");
            Require(f.Day-f.Reports.Count<=q.Since?charged==q.TreatmentPaid:charged<=q.TreatmentPaid,
                "Aufbereitung und Ausgaben stimmen nicht überein");
        }
        Require(s.Water.Total <= 144L * f.Day, "Wasserbilanz");
        Require(s.Land.Select(p => p.Key).Distinct().Count() == 9, "Flurstücke");
        foreach (var p in original.S.Land)
            Require(s.Land.Contains(p) || p.Owner == -1 && s.Land.Contains(p with { Owner = 0, Price = 0 }),
                "Grundstück oder Preis");
        var joined = new HashSet<Cell> { default };
        for (int i = 0; i < 8; i++)
            foreach (var parcel in s.Land.Where(p => p.Owner == 0))
                if (joined.Any(c => Math.Abs(c.X - parcel.Key.X) + Math.Abs(c.Z - parcel.Key.Z) == 1))
                    joined.Add(parcel.Key);
        Require(joined.Count == s.Land.Count(p => p.Owner == 0), "Verbindung zum Hof");

        var sites = s.Sites.ToDictionary(b => b.Id);
        foreach (var native in original.S.Sites)
        {
            if(native.Kind=="wood"&&native.Owner==-1&&joined.Contains(Valley.Plot(native.At))){
                Require(!sites.TryGetValue(native.Id,out var tree)||tree==native with{Owner=0},"Übernommener Baumbestand");
            }else Require(sites.GetValueOrDefault(native.Id) == native, "Ortskern oder Starthof");
        }
        Require(s.Fallen>=0 && s.Trees.Count==s.Sites.Count(x=>x.Kind=="apple")&&s.Trees.DistinctBy(x=>x.Id).Count()==s.Trees.Count,"Streuobst");
        foreach(var t in s.Trees)
            Require(sites[t.Id].Kind=="apple"&&t.Days>=0&&t.Days<f.Day&&t.LastPick>=0&&t.LastPick<=t.Days&&t.Frost is >=0 and <=FrostLedger.Blossom&&
                t.Moisture is >=0 and <=4&&(t.Fruit==0?t.RipeDay==0:Valley.ValidFruit(t,sites[t.Id])&&
                t.RipeDay>0&&t.RipeDay<=f.Day&&t.RipeDay>f.Day-7),"Baumzustand");
        var occupied = new HashSet<Cell>();
        foreach (var site in s.Sites)
        {
            Require(site.BuiltDay>=0&&site.BuiltDay<=f.Day&&(site.BuiltDay==0||site.Owner==0)&&
                site.At.Inside && site.ValidBays && site.Id > 0 && site.Id < f.Next && site.Dir is >= 0 and <= 3 &&
                    (site.Id < original.F.Next || site==extra || site.Owner == 0 &&
                    (site.Kind is "bed" or "yard" or "pot" || Spec.Buildable.Contains(site.Kind))), "Bauobjekt");
            if(site.Angled||site.Rows>1||site.Kind=="yard")
                Require(site.Door.Inside&&joined.Contains(Valley.Plot(site.Door)), "Eingang außerhalb des Hofs");
            foreach (var c in site.Cells())
                Require(c.Inside && occupied.Add(c) &&
                        (site.Owner != 0 || joined.Contains(Valley.Plot(c))), "Baufläche");
        }
        Require(s.Sites.Count(x => x.Outline == "pump") <= 1 &&
                (s.Water.Reserve == 0 && s.Water.Program==null || s.Sites.Any(x => x.Kind == "pump")), "Regenstation");
        Require(s.Plans==null||s.Plans.Count is >0 and <=Blueprint.Limit&&s.Plans.All(item=>item is {Valid:true}),"Bauphasen");
        Require(Valley.ValidSections(s),"Vollständige Mischbeete");
        foreach(var t in f.Tiles)t.SquareMetres=sites[t.Id].Form?.Area??4;
        ValidateFarm(f, s, sites);

        var valley = new Valley(s, applyWeather: loading);
        Require(valley.ValidEarth(original.F.Next), "Gelände oder laufende Erdarbeiten");
        var doors = s.Sites.Where(x => x.Entrance).Select(x => x.Door);
        Require(valley.Map.Connected(valley.Home.Door, doors.Concat(s.People.Select(p => p.At))
            .Concat(s.People.SelectMany(p => p.Jobs.Select(j => j.Goal)))), "Erreichbarkeit");
        // Old snapshots had a single sale already in transit, without a picking step.
        // Lock the corresponding stock once, after validating lots and before resuming.
        if(loading)foreach(var a in s.People.Take(2))
            if(a.Dispatch==null&&a.Jobs.FirstOrDefault() is {Tool:"sell",Request:0,Units:>=1 and <=24} sale)
                a.Dispatch=valley.Allocate(sale.K,sale.Q,sale.Units);
        Require(s.Disconnected==null||s.Disconnected.All(i=>valley.By(i) is {} site&&Valley.ControlFor(site)!=null),"Schaltzustände");
        Require(valley.ValidRetail(),"Fachmarkt, Ladung oder Einkaufsbeleg");
        Require(valley.ValidStaff(),"Personal, Schicht oder Lohnzettel");
        Require(s.Intelligence==null||s.Intelligence.Valid(s),"Bloom Intelligence, Rechte oder Verhandlungsverlauf");
        Require(s.Dry==null||s.Dry.Valid(s.Farm.Day),"Trockenperiode, Grundwasser oder Kundenvertrauen");
        Require(s.Wet==null||s.Wet.Valid(s.Farm.Day,s.Farm.Next),"Dauerregen, Staunässe oder Drainage");
        Require(s.Frost==null||s.Frost.Valid(s.Farm.Day,s.Farm.Next),"Spätfrost, Vlies oder Blütenfrost");
        Require(s.Heat==null||s.Heat.Valid(s.Farm.Day),"Hitzetage am Hof");
        Require(s.Downpour==null||s.Downpour.Valid(s.Farm.Day,s.Farm.Next),"Gewittergüsse oder Hagelnetze am Hof");
        ValidatePeople(valley, original, sites);
        return valley;
    }

    static void ValidateFarm(Farm f, State s, Dictionary<int, Site> sites)
    {
        var book = Valley.Content;
        Require(f.Schema == 4 && f.Next is > 0 and < 1_000_000_000 &&
                f.Calendar == f.Day - 1 && Euro.Valid(f.Money) && f.Health is >= 0 and <= 100 &&
                f.Minutes is >= 0 and < 1440 && f.Played >= 0 && double.IsFinite(f.Played) &&
                f.Options.Length is 7 or 14 or 28 && f.Options.Pace is 1 or 2 or 4 && f.Options.Reserve &&
                book.Weather.ContainsKey(f.Weather) && book.Weather.ContainsKey(f.Forecast), "Hof und Zeit");
        Require(f.Up["house"] == s.Sites.Where(x => x.Kind == "shed").Sum(x=>x.Modules) && f.Up["bag"] is 0 or 1 &&
                f.Up["water"] == 0 && f.Up["kitchen"] == s.Workshops.Count && f.Orders.Count == 0 && f.Kitchen.Count <= 3*s.Workshops.Count, "Hofausstattung");
        Valley.CheckDiary(s);
        Valley.CheckPacks(s);
        Require(Valley.ValidLedger(s),"Warenbelege, Kühlzellen oder Verbrauch");
        Require(Valley.ValidUpkeep(s),"Verschleiß und Wartung");
        Require(Valley.ValidDeal(s,f.Day),"Liefervertrag");
        Require(f.Seeds.Count == book.Start.Seeds.Count && book.Start.Seeds.Keys.All(k => f.Seeds[k] is >= 0 and <= 100_000_000)
                && book.Supplies.Keys.All(k => f.Items[k] is >= 0 and <= 100_000_000) &&
                book.Start.Stats.Keys.All(k => Euro.Valid(f.Stats[k]) && (k=="revenue"||f.Stats[k]%1==0)) && book.Start.Record.Keys.All(k => Euro.Valid(f.Record[k])),
                "Saatgut und Vorräte");
        Require(f.Market.Count == book.Goods.Count && book.Goods.Keys.All(k => f.Market[k] is var quote &&
                quote.Supply is >= 0 and < 1_000_000_000 && quote.Interest is > 0 and <= 2 &&
                quote.History.Count <= 28 && quote.History.All(p => Euro.Valid(p) && p <= 500)), "Preise");
        foreach (var storage in new[] { f.Bag, f.House })
            Require(storage.Count == book.Goods.Count && book.Goods.Keys.All(k =>
                storage[k].Length == 3 && storage[k].All(n => n >= 0 && n <= 300_000)), "Lagerbestand");
        Require(f.Free(false) >= 0 && f.Free(true) >= 0 && f.Collection.All(e => Valley.Produce(e.Key) && e.Value >= 0) &&
                f.Undo.Count == 0 && f.Claimed.Count == 0 && f.Chickens.Eggs == 0 && !f.Chickens.Fed &&
                double.IsFinite(f.Player.X) && double.IsFinite(f.Player.Y), "Kapazität oder Inventar");
        Require(f.World.News.Count <= 10 && f.World.Trace.Count <= 64 && f.World.Memory.Count <= 32 &&
                f.World.Wallet.All(e => book.Buyers.TryGetValue(e.Key, out var buyer) &&
                    Euro.Valid(e.Value) && e.Value <= buyer.Budget), "Marktregion");
        ValidateBooks(f, s);
        Require(Financing.Valid(s),"Hofkasse, Ratenplan oder Gegenbuchung");
        Require(CropCover.Valid(s),"Ernteversicherung, Beitrag oder Erstattung");
        Require(HouseholdBook.Valid(s),"Haushaltsbuch");
        Require(Chronicle.Valid(s),"Hofchronik, Auszeichnungen oder Stammkunden");
        Require(RuleBook.Valid(s),"Betriebsregeln oder ihr Verlauf");
        Require(Valley.ValidCostBook(s),"Betriebsrechnung");
        var beds = f.Tiles.ToDictionary(b => b.Id);
        Require(beds.Count == s.Sites.Count(x => x.Grows), "Beetanzahl");
        foreach (var t in f.Tiles)
        {
            Site site = sites[t.Id];
            Require(site.Grows && t.Bed && !t.Water && t.X == site.At.X && t.Y == site.At.Z &&
                    (t.Last == "" || book.Crop(t.Last)) && t.Care >= 0 && t.Soil.N is >= 0 and <= 100 &&
                    t.Soil.P is >= 0 and <= 100 && t.Soil.K is >= 0 and <= 100 &&
                    t.Soil.ValidMoisture, "Beet und Boden");
            Require(t.RemainingCrop==0&&t.PickedCrop==0||t.SquareMetres>4&&book.Crop(t.Crop)&&t.Age>=book.Goods[t.Crop].Days&&
                t.RemainingCrop>0&&t.PickedCrop>0&&(long)t.RemainingCrop+t.PickedCrop<=Planting.For(book.Goods[t.Crop],1).On(t.SquareMetres).Yield+Valley.YieldRoom(t.Crop),"Teilernten");
            Require(t.Exposure is >=0 and <=2&&(t.Crop!=""||t.Exposure==0),"Standortbelastung");
            Require(Planting.Valid(t.Density) && (t.Crop!=""||t.Density==0),"Pflanzabstand");
            Require(t.Crop == "" ? t.Age == 0 && t.Round == 0 : book.Crop(t.Crop) &&
                    t.Age >= 0 && t.Age <= book.Goods[t.Crop].Days && t.Round >= 0 &&
                    t.Round < book.Goods[t.Crop].Cycles, "Kultur");
        }
        var ids = sites.Keys.ToHashSet();
        Require(Valley.ValidRoutes(s,ids),"Lieferpläne");
        Require(Valley.ValidBin(s,ids),"Reststoffe und Kompost");
        if(f.World.Open is {} request)
            Require(request.Id>0&&request.Id<f.Next&&ids.Add(request.Id),"Anfrage-ID");
        foreach(var group in s.Zones)
            Require(group.Id>0&&group.Id<f.Next&&ids.Add(group.Id)&&book.Crop(group.Crop)&&group.Beds.Count>0&&
                group.Beds.SequenceEqual(group.Beds.Distinct().Order())&&group.Beds.All(beds.ContainsKey),
                "Beetgruppe");
        var counts = new Dictionary<(string,int),int>();
        Require(s.Lots.Count <= f.Used(true) + f.Used(false), "Chargenanzahl");
        foreach (var lot in s.Lots)
        {
            Require(lot.Id > 0 && lot.Id < f.Next && ids.Add(lot.Id) && Valley.Produce(lot.K) &&
                    lot.Q is >= 0 and <= 2 && lot.N > 0 && lot.N <= (book.Crop(lot.K)?Planting.For(book.Goods[lot.K],1).Yield+Valley.YieldRoom(lot.K):Math.Max(1,book.Goods[lot.K].Yield)) &&
                    lot.Day > 0 && lot.Day <= f.Day && lot.Until >= f.Day &&
                    Valley.ValidLot(s,lot), "Charge");
            var key = (lot.K, lot.Q);
            counts[key] = checked(counts.GetValueOrDefault(key) + lot.N);
        }
        Require(InspectionBook.Valid(s),"Prüfplan oder Chargenprotokoll");
        Valley.ValidateWorkshops(s,ids);
        Valley.ValidateFlocks(s,ids);
        Valley.ValidatePools(s);
        foreach (var k in book.Goods.Keys)
            for (int q = 0; q < 3; q++)
                Require(f.Stock(k, q) == counts.GetValueOrDefault((k, q)), "Chargensumme");
    }

    static void ValidateBooks(Farm f, State s)
    {
        var book = Valley.Content;
        Require(s.Guide==null||s.Guide.Valid(f.Day),"Meldungen oder Entdeckungen ungültig");
        bool ValidLog(Daybook l) => l.Grades.Length == 3 && l.Grades.All(n => n >= 0) &&
            l.Events.Count <= 512 && l.Events.All(e => e.Length <= 512) &&
            l.Harvest.Concat(l.Sales).All(e => Valley.Produce(e.Key) && e.Value >= 0) && l.Eggs >= 0 &&
            l.Made.All(e => book.Recipe(e.Key) && e.Value > 0) &&
            l.Expense.Values.Concat(l.Income.Values).All(Euro.Valid) && l.Gain >= 0 && l.Cost >= 0;
        Require(ValidLog(f.Log) && f.Reports.Count == Math.Min(112, f.Day - 1), "Tageskasse");
        int day = f.Day - f.Reports.Count;
        // Garden goods, tree fruits and jars that a later catalogue brought into an existing save are priced from their first day on.
        var priced = new HashSet<string>();
        foreach (var r in f.Reports)
        {
            Require(r.Day == day++, "Reihenfolge der Tagesabschlüsse");
            Require(ValidLog(r.Log) && Euro.Valid(r.Money) && r.Season is >= 0 and <= 3 &&
                    r.Plus == r.Log.Gain && r.Minus == r.Log.Cost && r.Profit == r.Plus - r.Minus, "Tagesbilanz");
            Require(r.Delta.Values.All(x => x is >= -500 and <= 500 && Euro.Round(x) == x), "Preisdifferenz");
            foreach (var key in book.Goods.Keys)
            {
                if (r.Delta.ContainsKey(key)) { priced.Add(key); continue; }
                // Products added after the recorded day had no price on that day.
                Require((r.Day < s.Packs!.Since || !priced.Contains(key)) && Valley.Library.Recipes.ContainsKey(key) ||
                        r.Day < s.Fishery!.Since && Fishery.IsProduct(key) ||
                        (r.Day < s.Diary!.Since || !priced.Contains(key)) && (Valley.Atlas.Freshness.ContainsKey(key) || Valley.TreeFruitKey(key)), "Fehlender Tagespreis");
            }
        }
    }

    static void ValidatePeople(Valley v, Valley original, Dictionary<int, Site> sites)
    {
        Require(v.S.Distance == v.Player.Metres && double.IsFinite(v.S.Distance), "Fußweg");
        Require(v.ValidTrip(),"Unplausible Lieferroute, Kundenzusage oder Ladung");
        Require(v.ValidDispatch(),"Falsche oder mehrfach belegte Liefercharge");
        Require(v.ValidPayload(),"Waren auf dem Weg zum Haus");
        TaskOrder? sale = null;
        HashSet<Cell> prepared = [];
        for (int i = 0; i < v.S.People.Count; i++)
        {
            Agent a = v.S.People[i];
            Require(a.Id == i && a.Name == original.S.People[i].Name && Euro.Valid(a.Wallet) && a.Wallet <= 200 &&
                    (a.LastPay==null||i>=2&&a.LastPay.Valid(v.F.Day,a.Wallet)&&
                        a.LastPay==Valley.Income(i,v.F.Day-1,a.LastPay.Before,v.F.Reports[^1].Log.Expense.GetValueOrDefault("Hofausbau"))) &&
                    (i >= 2 || a.Wallet == 0 && a.Visits == 0) &&
                    a.SoilMarks is >=0 and <=100 && a.Visits >= 0 && a.Rest is >= 0 and <= 8 && a.Metres >= 0 && double.IsFinite(a.Metres) &&
                    a.Work >= 0 && double.IsFinite(a.Work) && a.Alpha is >= 0 and < 1, "Person");
            if(a.Shopping is {} purchase)
                Require(i>=2&&a.Visits>0&&purchase.Units is >=1 and <=24&&purchase.K!=null&&
                        Valley.Content.Goods.ContainsKey(purchase.K)&&Valley.Produce(purchase.K),"Einkaufsbeleg");
            Require(a.Next is Cell p ? v.Map.Edge(a.At, p) : a.Alpha == 0, "Laufschritt");
            Require(a.Work == 0 || a.Next == null && a.Jobs.Count > 0 && a.Jobs[0].Goal == a.At &&
                    a.Work < Valley.Length(a.Jobs[0]), "Arbeitszeit");
            Require(a.Jobs.Count <= (i == 0 ? 129 : i == 1 ? 2 : 1) &&
                    (i != 1 || v.Shift || !v.HelperPresent || v.PendingPurchase is {Courier:true,Carrier:1} || v.S.Shifts>0&&v.S.Shifts==v.F.Day-1), "Arbeitsliste");
            Require(a.Jobs.All(j=>j.PourLeft==0&&j.PourGoal==0||i==0&&j.Tool=="water"&&j.PourGoal is >0 and <=100&&j.PourGoal%.1m==0&&j.DoseLitres==null&&j.PourLeft>0&&j.PourLeft%.01m==0&&
                v.F.Find(j.Id) is {SquareMetres:>4,Crop.Length:>0,Ready:false} t&&j.PourLeft<=decimal.Ceiling(Decimals.From(t.SquareMetres)*250m)/100m&&
                j.PourGoal<=Irrigation.After(t,j.PourLeft)+.7m),"Gießrest");
            Require(a.Jobs.All(j=>j.SeedUnits==0||j.Tool=="sow"&&j.SeedUnits>0),"Saatmenge");
            Require(a.Jobs.All(j=>!j.CutBack||i==0&&j.Tool=="harvest"&&Bloom.Game.PerennialHerb(j.K)&&v.F.Find(j.Id)?.Crop==j.K),"Rückschnitt");
            Require(a.Jobs.All(j=>j.Form==null||i==0&&j.Tool=="hoe"&&j.Form.Slice==null&&BedOutline.Individual(j.Form.Style)&&j.BedSite(0).ValidBays),"Beetkontur");
            Require(a.Jobs.All(j=>j.Cut==0||i==0&&j.Tool=="mow"),"Mähbereich");
            Require(a.Jobs.All(j=>j.DoseLitres==null||i==0&&j.Tool=="water"&&j.WaterTarget==null&&Irrigation.ValidPour(j.DoseLitres,v.F.Find(j.Id))),"Wassermenge");
            Require(a.Jobs.All(j=>j.WaterTarget==null||i==0&&j.Tool=="water"&&j.WaterTarget is >=0 and <100),"Gießziel");
            Require(a.Jobs.All(j=>(j.Line==0||i==0&&j.Tool=="sow"&&j.Line>0)&&(j.Mate==0||i==0&&j.Tool=="cross"&&j.Mate>0)),"Zuchtauftrag");
            Cell at = a.Next ?? a.At;
            if (a.Road.Count > 0)
            {
                HashSet<Cell> seen = [at];
                foreach (var next in a.Road)
                {
                    Require(seen.Add(next) && v.Map.Edge(at, next), "Wegabschnitt");
                    at = next;
                }
                Require(a.Jobs.Count > 0 && (at == a.Jobs[0].Goal || i == 0 && v.TillWaiting(a.Jobs[0], at)), "Wegziel");
            }
            if (i >= 2)
            {
                Require(a.Work == 0, "Dorfbewohner");
                foreach (var j in a.Jobs){
                    Require(j.Density==0,"Besucherauftrag");
                    Require(j.Tool == "meet" || j == new TaskOrder("visit", j.Goal) &&
                        (v.GuestGoal(i, j.Goal) || v.S.Sites.Any(x => x.Owner == i && x.Door == j.Goal ||
                            x.Owner == 1 && x.Kind == "path" && x.At == j.Goal)), "Besuchsziel");}
                continue;
            }

            if(a.Jobs.Any(j=>Valley.GardenWork(j.Tool))){
                Require(i==0&&(a.Jobs[0].Cut>0?v.ValidMowing(a.Jobs):a.Jobs.Count==1&&v.ValidGardenWork(a.Jobs[0])),"Ungültige Vegetationspflege");
                continue;
            }
            if(a.Jobs.Any(j=>Valley.AssemblyJob(j.Tool))){
                Require(i==0&&v.ValidAssembly(a.Jobs),"Baufortschritt oder reserviertes Material");continue;
            }
            if(a.Jobs.Any(j=>j.Tool=="switch_site")){
                Require(i==0&&a.Jobs.Count==1&&v.ValidSwitch(a.Jobs[0]),"Schaltauftrag");continue;
            }
            if(a.Jobs.Any(j=>Valley.ShelfJob(j.Tool))){
                Require(i==0&&v.ValidShelfQueue(a.Jobs),"Einkauf am Regal");continue;
            }
            if(a.Jobs.Any(j=>Valley.SupplyJob(j.Tool)))continue; // Exact sequence checked in ValidRetail.
            if(a.Jobs.Any(j=>Valley.WaterWork(j.Tool))){
                Require(i==0&&v.ValidWaterJobs(a.Jobs),"Wasserauftrag");
                continue;
            }
            HashSet<(string tool, Cell cell)> distinct = [];
            foreach (var job in a.Jobs)
            {
                Require(job.Request==0||job.Tool is "load" or "sell","Anfrage am falschen Auftrag");
                Require(job.WakeDay==0||job.Tool=="rest","Unpassende Weckzeit");
                Require(!job.Cents||job.Tool=="sell"&&job.Request==0,"Preisart");
                Require(!job.Direct||job.Tool=="sell"&&job.UnitPrice>0,"Direktzusage");
                Require(job.BidPoints==0||job.Direct&&job.BidPoints>0,"Gebotsfaktor ohne Direktzusage");
                Require(job.UnitPrice==0||job.Cents&&Euro.Valid(job.UnitPrice)&&job.UnitPrice<=StandPricing.MaxUnit,"Stückpreis");
                Require(job.Agreed==0||Euro.Valid(job.Agreed)&&job.Tool=="sell"&&job.Request==0&&job.Agreed>0&&(job.Direct||job.Agreed<=200)&&v.F.Day>=2,"Festpreis");
                Require(job.Tool=="sow"?Planting.Valid(job.Density):job.Density==0,"Abstand im Auftrag");
                Require(!job.Raised||job.Tool=="hoe","Hochbeet ohne Beetauftrag");
                if(Valley.Shipping(job.Tool)){
                    Require(v.Trip?.Actor==i,"Fremde Lieferung");
                    continue;
                }
                Require(job.K.Length <= 40 && (i == 0 || job.Tool is "load" or "sell" or "return"), "Auftrag");
                if(job.Tool is "rest" or "meal" or "snack" or "drink"){
                    Require(i==0&&v.ValidBreak(job),"Ruhezeit oder Verpflegung");
                    continue;
                }
                if(job.Tool=="sit"){
                    Require(i==0&&v.ValidPause(job),"Pause am Sitzplatz");
                    continue;
                }
                if(job.Tool.StartsWith("fish_",StringComparison.Ordinal)){
                    Require(i==0&&a.Jobs.Count==1&&v.ValidFishing(job),"Fischerei");
                    continue;
                }
                if(job.Tool=="earth")continue; // Exact plan and time validated by ValidEarth.
                if(job.Tool=="deliver")continue; // Exact order and quantities validated by ValidPayload.
                if(job.Tool=="return"){
                    Require(ReferenceEquals(job,a.Jobs[0])&&job==new TaskOrder("return",v.Home.Door,v.Home.Id,job.K,job.Q,job.Units),"Warenrückgabe");
                    continue;
                }
                if(job.Tool=="load"){
                    Require(ReferenceEquals(job,a.Jobs[0])&&a.Jobs.Count(j=>j.Tool=="load")==1&&a.Jobs.Count>=2&&a.Jobs[1] is {Tool:"sell"} dispatch&&
                        job==new TaskOrder("load",v.Home.Door,v.Home.Id,dispatch.K,dispatch.Q,dispatch.Units,dispatch.Buyer){Request=dispatch.Request},"Abholung am Lager");
                    continue;
                }
                if (job.Tool == "sell")
                {
                    Require(sale == null && (job == a.Jobs[0] || a.Jobs[0].Tool=="load" && job==a.Jobs[1]) && (i == 0 || v.S.Trips > 0 || !v.Shift&&v.HelperPresent), "Doppelverkauf");
                    sale = job;
                    continue;
                }
                if(job.Tool is "sift" or "blend"){
                    Require(i==0&&a.Jobs[^1]==job&&v.ValidBinWork(job)&&(a.Jobs.Count==1||
                        a.Jobs.Count==2&&job.Tool=="blend"&&a.Jobs[0]==new TaskOrder("fill",v.Well.Door,v.Well.Id)),"Kompostauftrag");
                    continue;
                }
                if(job.Tool is "cook" or "jar"||job.Tool.StartsWith("hen_",StringComparison.Ordinal)){
                    Require(a.Jobs[^1]==job&&(a.Jobs.Count==1||a.Jobs.Count==2&&
                        (a.Jobs[0]==new TaskOrder("fill",v.Well.Door,v.Well.Id)&&job.Tool is "cook" or "hen_water"||a.Jobs[0].Tool=="deliver"&&job.Tool=="hen_collect")),
                        "Besuchsfolge");
                    Require(job.Tool is "cook" or "jar"?v.ValidKitchen(job):v.ValidPoultry(job),"Besuchsauftrag");
                    continue;
                }
                Require(job.Buyer == 0 && job.Units == 0 && job.Q == 0 &&
                        (job.Tool == "fill" || distinct.Add((job.Tool, job.Goal))), "Reservierung");
                switch (job.Tool)
                {
                    case "plant":
                        Require(job.Id==0&&v.CheckSite(new Site(0,"apple",job.Goal.Offset(0,-1),0,0){Cultivar=job.K==""?null:job.K},occupied:false).Ok,"Baumstandort");
                        break;
                    case "roots":case "pick":
                        Require(sites[job.Id].Kind=="apple"&&sites[job.Id].Door==job.Goal&&
                            (job.Tool=="roots"?v.Fruit(job.Id)!.Moisture<4:v.Fruit(job.Id)!.Fruit>0),"Obstpflege");
                        break;
                    case "walk":
                        Require(job.Id == 0, "Ziel");
                        break;
                    case "hoe":
                        var bed = job.BedSite(0);
                        Require(job.Id == 0 && bed.Cells().All(prepared.Add) && v.CheckSite(bed).Ok, "Beetplan");
                        break;
                    case "fill":
                    case "store":
                        var supply = sites[job.Id];
                        Require(supply.Kind == (job.Tool == "fill" ? "well" : "pump") &&
                                job.Goal == supply.Door, "Wasserziel");
                        break;
                    case "save_seed":
                        Require(sites[job.Id] is {Grows:true,Owner:0} target&&job.Goal==target.Door&&
                            v.F.Find(job.Id) is {} source&&source.Crop==job.K&&v.SeedReady(source)&&
                            a.Jobs.Count(j=>j.Id==job.Id)==1,"Saatgewinnung");
                        break;
                    case "cross":
                        Require(i==0&&sites[job.Id] is {Grows:true,Owner:0} mother&&job.Goal==mother.Door&&
                            v.F.Find(job.Id) is {} flower&&flower.Crop==job.K&&v.CanCross(flower,job.Mate).Ok,"Kreuzung");
                        break;
                    case "sow": case "harvest": case "water": case "feed": case "weed":
                        var site = sites[job.Id];
                        Require(site.Grows && job.Goal == site.Door, "Pflanzziel");
                        var tile = v.F.Find(site.Id)!;
                        Require(job.Tool switch
                        {
                            "sow" => Valley.Content.Crop(job.K) && tile.Crop == "",
                            "harvest" => tile.Ready,
                            "water" => job.PourLeft>0||!v.Game.Wet(tile) && v.S.Water.Need(tile) > 0,
                            "feed" => !tile.Feed && !tile.Ready,
                            "weed" => tile.Weed,
                            _ => false
                        }, "Pflegeauftrag");
                        break;
                    default: throw new InvalidDataException("Unbekannter Arbeitsauftrag.");
                }
            }
        }
        foreach (var seeds in v.Player.Jobs.Where(j => j.Tool == "sow").GroupBy(j => j.K))
            Require(v.F.Seeds[seeds.Key] >= seeds.Sum(j=>j.SeedCost), "Saatvormerkung");
        Require(v.ValidSeedOrders(),"Saatposten");
        Require(v.Player.Jobs.Count(j => j.Tool == "feed") <= v.F.Items["compost"], "Kompostvormerkung");
        var waiting = v.Buyers.Where(b => b.Jobs.FirstOrDefault()?.Tool == "meet").ToArray();
        if(v.Trip!=null){Require(sale==null,"Verkauf und Dorfrunde gleichzeitig");return;}
        if (sale == null)
        {
            Require(waiting.Length == 0, "Verwaiste Abholung");
            return;
        }
        var stall = sites[sale.Id];
        Require(stall.Kind is "stand" or "market" && sale.Goal == stall.Door &&
                Valley.Produce(sale.K) && sale.Q is >= 0 and <= 2 && sale.Units >= 1 &&
                sale.Units <= v.TransportLimit(v.Helper.Jobs.Contains(sale)), "Marktbestand");
        decimal price=v.BasePrice(sale);
        if(stall.Kind=="stand")price+=Valley.Bonus(sale,price);
        if(sale.UnitPrice!=0){
            Require(v.AgreedAtStand(sale,stall,v.BasePrice(sale)),"Preis am Hofstand");
            price=sale.UnitPrice*sale.Units;
        }
        var seller = v.Player.Jobs.Contains(sale) ? v.Player : v.Helper;
        Require(waiting.Length == 1 && waiting[0].Id == sale.Buyer && (sale.Request==0 ? waiting[0].Wallet >= price : v.MatchesRequest(sale)) &&
                waiting[0].Jobs[0] == new TaskOrder("meet", v.Counter(stall), stall.Id){Request=sale.Request,Agreed=sale.Agreed,UnitPrice=sale.UnitPrice,BidPoints=sale.BidPoints} &&
                (seller.Jobs[0].Tool=="load" || seller.Work == 0 || waiting[0].Next == null && waiting[0].At == waiting[0].Jobs[0].Goal), "Kaufzusage");
    }
}
