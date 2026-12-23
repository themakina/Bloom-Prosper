using System.Security.Cryptography;  // ↳ Importiert System.Security.Cryptography
using System.Text;  // ↳ Importiert System.Text
using Bloom;  // ↳ Importiert Bloom
using Tal;  // ↳ Importiert Tal

static class BotanyTests  // ↳ Definiert die Klasse BotanyTests
{  // ↳ Beginn von BotanyTests
    static void Check(bool ok,string label){  // ↳ Definiert die Aktion Check
        if(!ok)throw new InvalidOperationException("Gartenbuch · "+label);  // ↳ Lehnt die Eingabe mit InvalidOperationException ab, falls !ok
    }  // ↳ Ende von Check
    static void Ok(Result r)=>Check(r.Ok,r.Message);  // ↳ Ok liefert Check(r.Ok,r.Message)
    static void Done(Valley v){  // ↳ Definiert die Aktion Done
        int steps=0;  // ↳ Initialisiert steps mit 0
        while(v.Busy||v.Player.Next!=null||v.Helper.Next!=null){  // ↳ Wiederholt den Block, solange v.Busy||v.Player.Next!=null||v.Helper…
            Check(steps++<600,"Arbeit hängt");  // ↳ Prüft „Arbeit hängt“
            v.Advance(.25);  // ↳ Rückt die Simulation um .25 vor
        }  // ↳ Ende von while-Schleife
    }  // ↳ Ende von Done
    static void Work(Valley v,Result r){Ok(r);Done(v);}  // ↳ Definiert die Aktion Work
    static Valley Reload(Valley v){  // ↳ Definiert Reload mit Rückgabetyp Valley
        byte[] file=ValleyStore.Encode(v);  // ↳ Initialisiert file mit ValleyStore.Encode(v)
        var other=ValleyStore.Decode(file);  // ↳ Initialisiert other mit ValleyStore.Decode(file)
        Check(file.SequenceEqual(ValleyStore.Encode(other)),"Wiedereinlesen nicht identisch");  // ↳ Prüft „Wiedereinlesen nicht identisch“
        return other;  // ↳ Liefert other
    }  // ↳ Ende von Reload
    static void Index(){  // ↳ Definiert die Aktion Index
        var flat=new Game();  // ↳ Initialisiert flat mit ein neues Objekt vom Typ Game
        flat.S.Tiles.Clear();  // ↳ Leert flat.S.Tiles
        var bed=new Tile();  // ↳ Initialisiert bed mit ein neues Objekt vom Typ Tile
        flat.S.Weather="sun";  // ↳ Setzt flat.S.Weather auf "sun"
        flat.S.Tiles.Add(new(){Kind="sprinkler"});  // ↳ Ergänzt new(){Kind="sprinkler"} in flat.S.Tiles
        Check(flat.Moisture(bed)==100,"Sprinkler im Ursprungskern");  // ↳ Prüft „Sprinkler im Ursprungskern“
        var field=new Game(flat.S){RainStoredInSoil=true};  // ↳ Initialisiert field mit ein neues Objekt vom Typ Game
        bed.Soil.Moisture=24;  // ↳ Setzt bed.Soil.Moisture auf 24
        field.S.Options.Reserve=true;  // ↳ Setzt field.S.Options.Reserve auf true
        Check(field.Moisture(bed)==24,"Räumlicher Hof bucht Wassermengen nur einmal");  // ↳ Prüft „Räumlicher Hof bucht Wassermengen nur einmal“
        var a=Valley.Atlas;  // ↳ Initialisiert a mit Valley.Atlas
        // Die 231 Namen des Pflanzenauftrags bleiben unverändert und in ihrer Reihenfolge. Spätere Namen (ab FL-232) hängen
        // nur an, tragen eine Art und einen eigenen Beleg statt des Auftrags.
        string digest=Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(string.Concat(a.Names.Values.Take(231).Select(e=>e.Name+"\n")))));  // ↳ Initialisiert digest mit Convert.ToHexString(SHA256.HashData…
        Check(digest.ToLowerInvariant()=="99a29eed5cdd0435b28a911960704586cb93b2e14eda61cb9534ade7d3263f8a","Namen aus dem Auftrag");  // ↳ Prüft „Namen aus dem Auftrag“
        var all=a.Names.Values;  // ↳ Initialisiert all mit a.Names.Values
        Check(a.Names.Count>=340&&all.Select(x=>x.Id).SequenceEqual(Enumerable.Range(1,a.Names.Count).Select(n=>$"FL-{n:000}")),"Lückenlose Pflanzenkennungen");  // ↳ Schützt die Reihenfolge der Kennungen auch bei späteren Ergänzungen.
        Check(a.Names["FL-232"].Name=="Granatapfel"&&all.Skip(231).All(x=>x.Taxon.Species!=""&&x.Evidence!="auftrag"),"Spätere Namen");  // ↳ Verlangt eigene Belege und eine eindeutige Art oder Hybride.
        int plants=all.Count(x=>x.Taxon.Group=="Pflanze");  // ↳ Zählt Pflanzenbegriffe einschließlich der Kulturformen.
        Check(plants==a.Names.Count-9&&all.Count(x=>x.Taxon.Group=="Pilz")==8&&all.Single(x=>x.Taxon.Group=="Flechte").Name=="Isländisch Moos","Gruppen");  // ↳ Schützt die bisherigen Pilze und die Flechte.
        foreach(var entry in all.Skip(232).Take(108)){  // ↳ Prüft die erste Ergänzung aus dem Saatgutangebot.
            var links=entry.Evidence.Split(',').Select(key=>a.Sources[key]).ToArray();  // ↳ Löst die Belegkennungen zu den Quellen auf.
            Check(links.Any(url=>url.StartsWith("https://www.gbif.org/species/",StringComparison.Ordinal))&&  // ↳ Belegt das Taxon mit einem konkreten Datensatz.
                links.Any(url=>url.StartsWith("https://www.obi.de/p/",StringComparison.Ordinal)),"Taxon und Handelsname "+entry.Id);  // ↳ Prüft zusätzlich den Beleg für den Handelsnamen.
        }  // ↳ Ende der Belegprüfung.
        Taxon Find(string name)=>all.Single(x=>x.Name==name).Taxon;  // ↳ Definiert die lokale Funktion Find
        Check(Find("Mangold")==Find("Rote Bete")&&Find("Grünkohl")==Find("Kohlrabi")&&Find("Kürbis")==Find("Zucchini"),"Kulturform");  // ↳ Prüft „Kulturform“
        Check(Find("Minze").Species==""&&Find("Wasserminze")!=Find("Pfefferminze")&&Find("Nussbaum").Genus==Find("Walnuss").Genus,"Gattung");  // ↳ Prüft „Gattung“
        Check(Find("Stangenbohne")==Find("Buschbohne")&&Find("Stangenbohne")!=Find("Feuerbohne")&&  // ↳ Unterscheidet die Wuchsform von einer zweiten Bohnenart.
            a.Names["FL-242"].Warning=="Roh giftig"&&a.Names["FL-297"].Warning=="Roh giftig","Bohnen und Warnungen");  // ↳ Bewahrt die Warnung vor rohen Bohnen.
        Check(Find("Butternut-Kürbis")==Find("Muskatkürbis")&&Find("Hokkaido-Kürbis")!=Find("Muskatkürbis")&&  // ↳ Prüft die Zuordnung unterschiedlicher Kürbisformen.
            Find("Kleine Kapuzinerkresse")!=Find("Große Kapuzinerkresse")&&a.Names["FL-326"].Rank=="Hybride","Arten und Hybriden");  // ↳ Verhindert die Zusammenlegung verwandter Zierpflanzen.
        bool Hit(string term,string id)=>Valley.Library.Search(term,"flora").Any(x=>x.Id==id);  // ↳ Prüft die tatsächliche Suche im Pflanzenbuch.
        Check(Hit("Lauchzwiebel","FL-213")&&Hit("Lauchzwiebel","FL-222")&&Hit("Rucola","FL-255")&&Hit("Rucola","FL-260"),"Mehrdeutige Handelsnamen");  // ↳ Hält beide möglichen Arten unter jedem Handelsnamen auffindbar.
        Check(Hit("Waldknoblauch","FL-012")&&Hit("Inkapflaume","FL-233")&&Hit("Gypsophila elegans","FL-337")&&Hit("Chenopodium foliosum","FL-338"),"Weitere Suchnamen");  // ↳ Prüft die Suche über alte und neue Einträge hinweg.
        var v=Valley.Create(61);  // ↳ Initialisiert v mit Valley.Create(61)
        Check(v.F.Seeds.Count==44&&v.F.Seeds.Values.Sum()==6&&v.F.Money==32&&v.Stock==0&&v.F.Tiles.Count==0&&  // ↳ Prüft „Handstart“
            v.Diary.Picks.Count==0&&!Data.Book.Crop("pea")&&v.S.Sites.Count(s=>s.Owner==0)==2,"Handstart");  // ↳ Verknüpft die Teilausdrücke mit ==
        foreach(var e in all.Where(x=>!a.ByName.ContainsKey(x.Id)))  // ↳ Verarbeitet jedes e aus all.Where(x=>!a.ByName.ContainsKey(x.Id))
            Check(!v.Buy(e.Id).Ok&&!v.Buy(e.Name).Ok&&!v.Order("sow",new(0,0),e.Id).Ok,"keine Lizenz durch Lexikon");  // ↳ Prüft „keine Lizenz durch Lexikon“
        Check(!v.Star("FL-000")&&v.Star("FL-004")&&v.Star("FL-004")&&v.Star("FL-047"),"Merkliste");  // ↳ Prüft „Merkliste“
        v.Observe("FL-047","Korb fürs Dorf\n");v=Reload(v);  // ↳ Ruft v.Observe auf
        Check(v.Diary.Notes["FL-047"]=="Korb fürs Dorf"&&v.Diary.Stars.SequenceEqual(["FL-047"]),"Notiz");  // ↳ Prüft „Notiz“
        using var s=new StreamReader(typeof(Valley).Assembly.GetManifestResourceStream("Flora.Kulturen.json")!);  // ↳ Initialisiert s mit ein neues Objekt vom Typ StreamReader
        string data=s.ReadToEnd();  // ↳ Initialisiert data mit s.ReadToEnd()
        foreach(var bad in new[]{data.Replace("FL-013","FL-047"),data.Replace("FL-013","FL-123"),data.Replace("\"peak\": 72","\"peak\": 99"),  // ↳ Verarbeitet jedes bad aus new[]{data.Replace("FL-013","FL-047"),data…
            data.Replace("\"across\": 4","\"across\": 0"),data.Replace("\"seed\": 8.35","\"seed\": 8.359"),data.Replace("\"model\": \"pea\"","\"model\": \"none\"")}){  // ↳ Ruft data.Replace auf
            try{  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
                var copy=Data.Copy(Data.Book);copy.Goods.Add("apple",Valley.Content.Goods["apple"]);  // ↳ Initialisiert copy mit Data.Copy(Data.Book)
                _=new PlantAtlas(copy,bad);throw new Exception("Fehlerhafte Stammdaten akzeptiert");  // ↳ Setzt _ auf ein neues Objekt vom Typ PlantAtlas
            }catch(InvalidDataException){}  // ↳ Ende von geschützter Abschnitt
        }  // ↳ Ende von Schleife über new[]{data.Replace("FL-013"…
        var old=ValleyStore.Decode(File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory,"Fixtures","Hof0215.bloomtal")));  // ↳ Initialisiert old mit ValleyStore.Decode(File.ReadAllBytes(Path…
        Check(old.F.Seeds["pea"]==0&&old.F.Market["pea"].History.Count==0&&old.Diary.Since==old.F.Day,"alte Preise");  // ↳ Prüft „alte Preise“
        old=Reload(old);Done(old);Ok(old.Finish());Check(Reload(old).F.Market["pea"].History.Count==1,"erster neuer Preis");  // ↳ Setzt old auf Reload(old)
        Console.WriteLine($"OK Pflanzenbuch · 231 Originalnamen, {plants} Pflanzenbegriffe, 8 Pilze, 1 Flechte, Kulturformen, sechs Fehleingaben, eigene Notiz, Altspielstand 0.2.0.15");  // ↳ Gibt "OK Pflanzenbuch · 231… aus
    }  // ↳ Ende von Index
    static Tile Plant(Valley v,Cell where,string key,int density=0){  // ↳ Definiert Plant mit Rückgabetyp Tile
        if(v.At(where)==null)Work(v,v.Order("hoe",where));  // ↳ Ruft Work auf, falls v.At(where)==null
        int n=Planting.For(Valley.Content.Goods[key],density).Portions;  // ↳ Initialisiert n mit Planting.For(Valley.Content.Goods[key]…
        Ok(v.Buy(key,n));  // ↳ Ruft Ok mit v.Buy(key,n) auf
        Work(v,v.Order("sow",where,key,density));  // ↳ Ruft Work auf
        return v.F.Find(v.At(where)!.Id)!;  // ↳ Liefert v.F.Find(v.At(where)!.Id)!
    }  // ↳ Ende von Plant
    static void Grow(Valley v,Tile bed){  // ↳ Definiert die Aktion Grow
        var at=v.By(bed.Id)!.At;  // ↳ Initialisiert at mit v.By(bed.Id)!.At
        while(!bed.Ready){  // ↳ Wiederholt den Block, solange !bed.Ready
            if(bed.Weed)Work(v,v.Order("weed",at));  // ↳ Ruft Work auf, falls bed.Weed
            if(v.S.Water.Need(bed)>0)Work(v,v.Order("water",at));  // ↳ Ruft Work auf, falls v.S.Water.Need(bed)>0
            int age=bed.Age;  // ↳ Initialisiert age mit bed.Age
            Ok(v.Finish());Check(bed.Age==age+1,"Anbau");  // ↳ Ruft Ok mit v.Finish() auf
        }  // ↳ Ende von while-Schleife
    }  // ↳ Ende von Grow
    static void Round(PlantProfile p,int d){  // ↳ Definiert die Aktion Round
        var v=Valley.Create(61);  // ↳ Initialisiert v mit Valley.Create(61)
        var g=p.Good!;  // ↳ Initialisiert g mit p.Good!
        var pos=new Cell(0,0);  // ↳ Initialisiert pos mit ein neues Objekt vom Typ Cell
        var raw=ValleyStore.Encode(v);  // ↳ Initialisiert raw mit ValleyStore.Encode(v)
        var plan=v.PlanHarvest(p.Key,d);  // ↳ Initialisiert plan mit v.PlanHarvest(p.Key,d)
        Check(raw.SequenceEqual(ValleyStore.Encode(v)),"Kostenvorschau bucht");  // ↳ Prüft „Kostenvorschau bucht“
        var plant=Plant(v,pos,p.Key,d);  // ↳ Initialisiert plant mit Plant(v,pos,p.Key,d)
        var site=v.Outlook(plant,p.Key,d);  // ↳ Initialisiert site mit v.Outlook(plant,p.Key,d)
        Check(!string.IsNullOrWhiteSpace(site.Message)&&(!site.Stress||!site.Message.Contains("ohne Belastung")),"Standorthinweis");  // ↳ Prüft „Standorthinweis“
        Check(p.Stage(plant)=="Keimung"&&!p.Best(3)&&Enumerable.Range(0,3).Any(p.Best),"Keimung und Saisonempfehlung");  // ↳ Prüft „Keimung und Saisonempfehlung“
        decimal paid=32-v.F.Money;  // ↳ Initialisiert paid mit 32-v.F.Money
        Check(plan.Seeds==paid&&plan.Days==g.Days&&plan.Units==Planting.For(plant).Yield&&  // ↳ Prüft „Vorschau der ersten Ernte“
            plan.Grade==(d==1?0:1)&&plan.AfterSeed==Enumerable.Range(0,plan.Units).Sum(i=>v.Game.Price(p.Key,plan.Grade,i))-paid,"Vorschau der ersten Ernte");  // ↳ Verknüpft die Teilausdrücke mit ==
        Check(paid==g.Seed*(d>0?2:1)&&plant.Definition==g,"Kauf");  // ↳ Prüft „Kauf“
        Check(Planting.For(plant).Water<Planting.For(g,d).Water&&v.F.Seeds[p.Key]==0,"Keimphase");  // ↳ Prüft „Keimphase“
        if(d==-2)Check(Planting.For(plant).Plants==1&&v.Game.WeedChance(plant)>.11,"Einzelexemplar");  // ↳ Prüft „Einzelexemplar“, falls d==-2
        int units=0;decimal sales=0;  // ↳ Initialisiert units mit 0
        for(int i=0;i<g.Cycles;i++){  // ↳ Wiederholt den Schritt, solange i<g.Cycles
            int predicted=v.Game.HarvestUnits(plant);  // ↳ Initialisiert predicted mit v.Game.HarvestUnits(plant)
            Grow(v,plant);  // ↳ Ruft Grow auf
            Check(v.Game.HarvestUnits(plant)==predicted,"Prognose");  // ↳ Prüft „Prognose“
            var ripe=Reload(v);plant=ripe.F.Tiles.Single();v=ripe;  // ↳ Initialisiert ripe mit Reload(v)
            Check(plant.Ready&&p.Stage(plant)=="Erntereif"&&Planting.For(plant).Water>=Planting.For(g,d).Water,"Spitzenbedarf");  // ↳ Prüft „Spitzenbedarf“
            Work(v,v.Order("harvest",pos));  // ↳ Ruft Work auf
            var lot=v.S.Lots.Single();  // ↳ Initialisiert lot mit den eindeutigen Treffer aus v.S.Lots
            Check(lot.N==predicted&&lot.Until==v.F.Day+p.Keep-1&&v.Stock==lot.N&&lot.K==p.Key,"Charge");  // ↳ Prüft „Charge“
            Check(AlbumTests.Recorded(v,p.Key,lot.Q,i==0),"Sammelbuch "+p.Key);  // ↳ Die erste Ernte zählt mit Tag und Güte, spätere heben höchstens die Güte (BP-090.05).
            if(p.Key=="bean")Check(v.Snack()==null,"Bohnen nicht roh");  // ↳ Prüft „Bohnen nicht roh“, falls p.Key=="bean"
            var offer=v.Offer(v.Market.Id,p.Key,lot.Q,lot.N)!;  // ↳ Initialisiert offer mit v.Offer(v.Market.Id,p.Key,lot.Q,lot.N)!
            var buyer=v.S.People[offer.Buyer];var before=buyer.Wallet;  // ↳ Initialisiert buyer mit v.S.People[offer.Buyer]
            Work(v,v.Ship(offer));units+=lot.N;sales+=offer.Price;  // ↳ Ruft Work auf
            Check(buyer.Wallet==before-offer.Price&&v.Stock==0&&v.F.Money==32-paid+sales&&v.Diary.Picks[p.Key].Units==units,"Buchung");  // ↳ Prüft „Buchung“
        }  // ↳ Ende von Zählschleife
        Check(plant.Crop==""&&Reload(v).Diary.Picks[p.Key].Rounds==g.Cycles,"Erntefolge");  // ↳ Prüft „Erntefolge“
    }  // ↳ Ende von Round
    // Grundkulturen (BP-115.07): Jede Kultur des Ursprungsspiels einzeln vom Saatkauf über Hacken, Aussaat, Pflege und Ernte
    // bis zum Dorfverkauf. Jede Ernterunde folgt auf einen geladenen Spielstand und wird gegen Kasse und Gegenkonto geprüft.
    static void Basic(PlantProfile p){  // ↳ Definiert die Aktion Basic
        var v=Valley.Create(61);  // ↳ Handstart mit 32 € wie im Spiel.
        var g=Valley.Content.Goods[p.Key];  // ↳ Grundware aus dem Ursprungskatalog.
        var pos=new Cell(0,0);  // ↳ Ein Beet am Hof.
        int portions=Planting.For(g,0).Portions;  // ↳ Saatbedarf bei normaler Pflanzweite.
        var bed=Plant(v,pos,p.Key);  // ↳ Hacken, Saat kaufen und säen über die normalen Aufträge.
        decimal paid=32-v.F.Money;  // ↳ Tatsächlich bezahlte Saat.
        Check(paid==g.Seed*portions&&bed.Crop==p.Key&&p.Stage(bed)=="Keimung","Saatkauf "+p.Key);  // ↳ Preis je Portion, Kultur im Beet und Keimung.
        int units=0;decimal sales=0;  // ↳ Summen über alle Ernterunden.
        for(int i=0;i<g.Cycles;i++){  // ↳ Mehrjährige Kulturen tragen mehrmals.
            int predicted=v.Game.HarvestUnits(bed);  // ↳ Prognose vor dem Wachstum.
            Grow(v,bed);  // ↳ Jätet, gießt und schließt Tage bis zur Reife ab.
            Check(v.Game.HarvestUnits(bed)==predicted,"Prognose "+p.Key);  // ↳ Die Prognose gilt bis zur Ernte.
            v=Reload(v);bed=v.F.Tiles.Single();  // ↳ Die Ernte folgt auf einen geladenen Spielstand.
            Check(bed.Ready&&p.Stage(bed)=="Erntereif","Reife "+p.Key);  // ↳ Das Beet bleibt nach dem Laden erntereif.
            Work(v,v.Order("harvest",pos));  // ↳ Ernte über den normalen Auftrag.
            var lot=v.S.Lots.Single();  // ↳ Die Ernte liegt als eine Charge vor.
            Check(lot.K==p.Key&&lot.N==predicted&&lot.Until==v.F.Day+Valley.ShelfLife(p.Key)-1&&v.Stock==lot.N,"Charge "+p.Key);  // ↳ Menge und Haltbarkeit der Ware.
            Check(AlbumTests.Recorded(v,p.Key,lot.Q,i==0),"Sammelbuch "+p.Key);  // ↳ Jede Grundkultur zählt mit ihrer ersten Ernte (BP-090.05).
            var offer=v.Offer(v.Market.Id,p.Key,lot.Q,lot.N)!;  // ↳ Angebot am Dorfmarkt.
            var buyer=v.S.People[offer.Buyer];var before=buyer.Wallet;  // ↳ Gegenkonto der Kundschaft.
            Work(v,v.Ship(offer));units+=lot.N;sales+=offer.Price;  // ↳ Verkauf und Summen.
            Check(buyer.Wallet==before-offer.Price&&v.Stock==0&&v.F.Money==32-paid+sales&&v.Diary.Picks[p.Key].Units==units,"Buchung "+p.Key);  // ↳ Kasse, Gegenkonto und Ernteliste.
        }  // ↳ Ende der Ernterunden.
        Check(bed.Crop==""&&Reload(v).Diary.Picks[p.Key].Rounds==g.Cycles,"Erntefolge "+p.Key);  // ↳ Nach der letzten Runde ist das Beet frei.
    }  // ↳ Ende von Basic
    static void Kitchen(PlantProfile p){  // ↳ Definiert die Aktion Kitchen
        var v=Valley.Create(263);v.F.Money=250;  // ↳ Initialisiert v mit Valley.Create(263)
        Ok(v.Build("kitchen",new(4,3)));  // ↳ Ruft Ok auf
        var k=v.S.Workshops.Single().Id;  // ↳ Initialisiert k mit v.S.Workshops.Single().Id
        var t=Plant(v,new(0,0),p.Key);  // ↳ Initialisiert t mit Plant(v,new(0,0),p.Key)
        Grow(v,t);Work(v,v.Order("harvest",new(0,0)));  // ↳ Ruft Grow auf
        var jar=p.Process!;  // ↳ Initialisiert jar mit p.Process!
        var lot=v.S.Lots.Single();var money=v.F.Money;var water=v.S.Water.Total;  // ↳ Initialisiert lot mit den eindeutigen Treffer aus v.S.Lots
        Ok(v.Prepare(k,jar.Key,lot.Q));v=Reload(v);Done(v);  // ↳ Ruft Ok auf
        Check(v.Stock==0&&v.F.Money==money-jar.Cost&&v.S.Water.Total==water+Valley.PotWater&&v.F.Kitchen.Single().K==jar.Key,"Verarbeitung");  // ↳ Prüft „Verarbeitung“
        Check(!v.Prepare(k,jar.Key,lot.Q).Ok,"Zutaten doppelt");  // ↳ Prüft „Zutaten doppelt“
        for(int i=0;i<jar.Nights;i++)Ok(v.Finish());  // ↳ Wiederholt den Schritt, solange i<jar.Nights
        v=Reload(v);Work(v,v.FetchJar(k,v.F.Kitchen.Single().Id));  // ↳ Setzt v auf Reload(v)
        var product=v.S.Lots.Single();  // ↳ Initialisiert product mit den eindeutigen Treffer aus v.S.Lots
        Check(product.K==jar.Key&&product.Q==lot.Q&&product.Until+1-v.F.Day==jar.Keep&&product.N==1,"Produkt");  // ↳ Prüft „Produkt“
        Check(AlbumTests.Recorded(v,jar.Key,product.Q,true)&&AlbumTests.Recorded(v,p.Key,lot.Q),"Sammelbuch "+jar.Key);  // ↳ Das Glas zählt am Tag der Abholung, die Zutat seit ihrer Ernte (BP-090.05).
        var deal=v.Offer(v.Market.Id,jar.Key,product.Q,1)!;  // ↳ Initialisiert deal mit v.Offer(v.Market.Id,jar.Key,product.Q,1)!
        Work(v,v.Ship(deal));Check(Reload(v).F.Money==money-jar.Cost+deal.Price,"Verkauf");  // ↳ Ruft Work auf
    }  // ↳ Ende von Kitchen
    static void Replant(string key){  // ↳ Definiert die Aktion Replant
        var v=Valley.Create(61);  // ↳ Initialisiert v mit Valley.Create(61)
        var at=new Cell(0,0);var t=Plant(v,at,key);  // ↳ Initialisiert at mit ein neues Objekt vom Typ Cell
        Grow(v,t);Ok(v.Finish());  // ↳ Ruft Grow auf
        Check(!v.Order("save_seed",at).Ok,"zu früh");  // ↳ Prüft „zu früh“
        Ok(v.Finish());Ok(v.Order("save_seed",at));Check(!v.Order("harvest",at).Ok,"Doppelverwendung");  // ↳ Ruft Ok mit v.Finish() auf
        v.Cancel();Done(v);Check(v.Stock==0&&t.Ready&&v.F.Seeds[key]==0,"Storno");  // ↳ Ruft v.Cancel auf
        // The seed carrier gives as many portions as it would have borne units.
        int units=v.Game.HarvestUnits(t);  // ↳ Initialisiert units mit v.Game.HarvestUnits(t)
        Ok(v.Order("save_seed",at));v.Advance(.4);v=Reload(v);Done(v);  // ↳ Ruft Ok auf
        Check(units==2&&v.F.Seeds[key]==units&&v.Stock==0&&v.Diary.OwnSeeds[key]==units&&v.F.Tiles.Single().Crop==""&&!v.Order("harvest",at).Ok,"Saatbilanz");  // ↳ Prüft „Saatbilanz“
        var line=v.SeedLines(key).Single();  // ↳ Initialisiert line mit den eindeutigen Treffer aus v.SeedLines(key)
        Check(line.Seeds==units&&v.TradeStock(key)==0&&line.Generation==1,"Saatposten");  // ↳ Prüft „Saatposten“
        Work(v,v.Order("sow",at,key));v=Reload(v);  // ↳ Ruft Work auf
        Check(v.F.Seeds[key]==units-1&&v.SeedLines(key).Single().Seeds==units-1&&v.StrainOf(v.F.Tiles.Single()).Id==line.Id,"Wiederaussaat");  // ↳ Prüft „Wiederaussaat“
    }  // ↳ Ende von Replant
    static void Exposure(){  // ↳ Definiert die Aktion Exposure
        var v=Valley.Create(61);v.F.Money=300;  // ↳ Initialisiert v mit Valley.Create(61)
        // Die Probe sättigt die Beete von Hand. Ohne die Regel Dauerregen zählt das nicht als Staunässe.
        Ok(v.SetWetRule(0));  // ↳ Ruft Ok mit v.SetWetRule(0) auf
        var n=Plant(v,new(0,0),"spinach");  // ↳ Initialisiert n mit Plant(v,new(0,0),"spinach")
        var s=Plant(v,new(0,2),"sunflower");  // ↳ Initialisiert s mit Plant(v,new(0,2),"sunflower")
        var c=Plant(v,new(3,0),"spinach");  // ↳ Initialisiert c mit Plant(v,new(3,0),"spinach")
        s.Age=s.Definition.Days;  // ↳ Setzt s.Age auf s.Definition.Days
        v.F.Options.Length=7;  // ↳ Setzt v.F.Options.Length auf 7
        for(int i=0;i<7;i++)Ok(v.Finish());  // ↳ Wiederholt den Schritt, solange i<7
        n.Age=c.Age=0;n.Care=c.Care=0;n.Weed=c.Weed=false;  // ↳ Setzt n.Age auf c.Age=0
        for(int i=0;i<2;i++){  // ↳ Wiederholt den Schritt, solange i<2
            v.F.Weather="sun";c.Soil.Moisture=n.Soil.Moisture=100;  // ↳ Setzt v.F.Weather auf "sun"
            Check(!v.Outlook(n,n.Crop,0).Stress&&v.Outlook(c,c.Crop,0).Heat,"Sommerschatten");  // ↳ Prüft „Sommerschatten“
            Check(v.Locations().Any(item=>item.Bed==c&&item.Site.Heat)&&!v.Locations().Any(item=>item.Bed==n&&item.Site.Stress),"Risikovergleich");  // ↳ Prüft „Risikovergleich“
            Ok(v.Finish());  // ↳ Ruft Ok mit v.Finish() auf
        }  // ↳ Ende von Zählschleife
        Check(n.Exposure==0&&c.Exposure==2&&v.Game.Grade(c)==v.Game.Grade(n)-1,"Sonnenwirkung");  // ↳ Prüft „Sonnenwirkung“
        v=Reload(v);Check(v.F.Find(c.Id)!.Exposure==2,"gespeicherte Güte");  // ↳ Setzt v auf Reload(v)
        var a=Plant(v,new(-4,1),"chard",1);  // ↳ Initialisiert a mit Plant(v,new(-4,1),"chard",1)
        var b=Plant(v,new(-2,1),"kohlrabi",1);  // ↳ Initialisiert b mit Plant(v,new(-2,1),"kohlrabi",1)
        a.Age=b.Age=1;  // ↳ Setzt a.Age auf b.Age=1
        Check(v.Outlook(a,a.Crop,1).Crowded,"Wurzelraum");  // ↳ Prüft „Wurzelraum“
        b.Density=0;Check(!v.Outlook(a,a.Crop,1).Crowded,"Lockerung");  // ↳ Setzt b.Density auf 0
        v.SetSiteEffects(false);Check(!v.Outlook(a,a.Crop,1).Stress,"optional");  // ↳ Ruft v.SetSiteEffects mit false auf
        v.SetSiteEffects(true);  // ↳ Ruft v.SetSiteEffects mit true auf
        Ok(v.Build("glass",new(4,4)));  // ↳ Ruft Ok auf
        var glass=Plant(v,new(4,4),"basil");  // ↳ Initialisiert glass mit Plant(v,new(4,4),"basil")
        var outside=Plant(v,new(1,5),"basil");  // ↳ Initialisiert outside mit Plant(v,new(1,5),"basil")
        v.F.Calendar=21;  // ↳ Setzt v.F.Calendar auf 21
        Check(v.Outlook(outside,"basil",0).Cold&&!v.Outlook(glass,"basil",0).Cold,"Schutz");  // ↳ Prüft „Schutz“
        Console.WriteLine("OK Standort · Sommerschutz, Qualität, Wurzelkonkurrenz, Abstand, Option und Winter unter Glas");  // ↳ Gibt "OK Standort · Sommerschutz,… aus
    }  // ↳ Ende von Exposure
    static void GlassVisit(){  // ↳ Leeres Haus und bepflanzter Gang müssen dieselbe sichere Strecke erlauben.
        foreach(int turn in new[]{0,1}){  // ↳ Süd- und Westzugang im selben Gelände.
            var v=Valley.Create(263);v.F.Money=500;  // ↳ Kein Zufall in der Ausgangslage.
            Ok(v.Build("glass",new(4,4),turn));int id=v.S.Sites.Single(b=>b.Kind=="glass").Id;  // ↳ Das echte Gebäude liefert die Zugangszelle.
            Site House()=>v.By(id)!;  // ↳ Auch nach dem Laden immer das aktuelle Haus abfragen.
            decimal money=v.F.Money,water=v.S.Water.Total;  // ↳ Der reine Besuch hat keinen Warenwert.
            Check(!v.VisitGlass(House(),0).Ok&&!v.VisitGlass(House(),321).Ok&&!v.Busy,"Rückwand und Ausgang ohne Besuch");  // ↳ Keine falsche Belegung.
            Ok(v.VisitGlass(House(),314));  // ↳ Zentimetergenaues Ziel hinter der Tür.
            Check(!v.VisitGlass(House(),314).Ok&&!v.Order("walk",v.Home.Door).Ok,"Keine doppelten Wege");  // ↳ Solange die Figur innen ist, muss der Ausgang zuerst frei sein.
            for(int i=0;i<700&&v.Player.Work==0;i++)v.Advance(.05);  // ↳ Bis zum Anfang des Antritts laufen.
            Check(v.Player.Work>0&&v.Player.At==House().Door,"Der Weg führt durch die Tür");  // ↳ Kein Sprung aus dem Hof.
            v=Reload(v);double first=v.S.Distance-v.Player.Work;  // ↳ Auf der Schwelle speichern und den Innenweg getrennt bilanzieren.
            double far=Valley.AisleDistance(House(),314),near=Valley.AisleDistance(House(),61);  // ↳ Außenweg und gemeinsames gerades Gangstück.
            for(int i=0;i<60;i++)v.Advance(.1);  // ↳ Am Ziel bleibt die Figur auch ohne neue Eingabe stehen.
            Check(v.Player.Work==far&&v.AisleTarget(id)==314&&!v.Dismantle(id).Ok,"Aufenthalt sperrt den Abbau");  // ↳ Auch im leeren Haus.
            v=Reload(v);double atRest=v.S.Distance;v.Advance(.2);  // ↳ Am Ziel darf die Wegsumme nicht weiterlaufen.
            Check(v.S.Distance==atRest,"Stillstand zählt keine Schritte");  // ↳ Eine Pause beeinflusst weder Preis noch Standort.
            var bad=Reload(v);bad.Player.Jobs[0]=bad.Player.Jobs[0] with{Units=321};  // ↳ Gefälschtes Ziel hinter den Tischen.
            bool blocked=false;try{SnapshotRules.Validate(bad.S,loading:true);}catch(InvalidDataException){blocked=true;}  // ↳ Gegenprobe muss am Zustand scheitern.
            Check(blocked,"Unzulässiges Ziel geladen");  // ↳ Den gültigen Hof weiterverwenden.
            Ok(v.VisitGlass(House(),61));for(int i=0;i<40;i++)v.Advance(.1);  // ↳ Innerhalb des Gangs zurück zum vorderen Arbeitstisch.
            Check(v.Player.Work==near&&v.Player.Jobs.Count==1,"Ein gemeinsamer Weg bei Zielwechsel");  // ↳ Kein Neustart vor der Tür.
            v.Cancel();v.Advance(.1);v=Reload(v);  // ↳ Auch ein Abbruch verlässt den Gang über den Eingang.
            Check(v.AisleTarget(id)==0&&v.Player.Work>0,"Rückweg nach Laden");Done(v);  // ↳ Gehen bis zur ursprünglichen Zugangszelle.
            Check(v.Player.At==House().Door&&Math.Abs(v.S.Distance-first-2*far)<1e-6&&v.F.Money==money&&v.S.Water.Total==water,"Strecke und Bilanz");  // ↳ Kein kostenloser Sprung und keine Pflege.
            Ok(v.VisitGlass(House(),100));Ok(v.VisitGlass(House(),0));Check(!v.Busy,"Abbruch vor dem Eintritt");  // ↳ Keine Reservierung am Ziel.
        }  // ↳ Erst nach beiden Drehrichtungen bestätigen.
        Console.WriteLine("OK MITTELGANG · zwei Hausrichtungen, 314 und 61 cm, Stillstand, Rückweg und Abbruch, falsches Ziel, Laufmeter und drei Ladephasen");  // ↳ Eigene Kernprobe für BP-021.07.
    }
    public static void Run(){
        GlassVisit();  // ↳ Zugang ohne Gießauftrag prüfen.
        Index();  // ↳ Ruft Index auf
        var basic=Valley.Atlas.Profiles.Values.Where(p=>!p.Added&&Valley.Content.Crop(p.Key)).ToArray();  // ↳ Beetkulturen des Ursprungsspiels ohne Baumfrüchte.
        foreach(var p in basic){  // ↳ Jede Grundkultur in einem eigenen Hof.
            Basic(p);  // ↳ Saatkauf bis Dorfverkauf.
            Proven.Mark(ContentProof.Botany,p.Ref,"saat."+p.Key,"ware."+p.Key,"bau.bed","bau.market");  // ↳ Art, Saatgut, Ware, Beet und Dorfmarkt sind durchgespielt.
        }  // ↳ Ende der Grundkulturen.
        Console.WriteLine($"OK GRUNDKULTUREN IM BEET · {basic.Length} Kulturen ({string.Join(", ",basic.Select(p=>Valley.Content.Goods[p.Key].Name))}) · Saatkauf, Pflege, Ernte nach dem Laden, Dorfverkauf, Kasse und Gegenkonto");  // ↳ Meldet die geprüften Grundkulturen.
        foreach(var p in Valley.Atlas.Profiles.Values.Where(p=>p.Added)){  // ↳ Verarbeitet jedes p aus Valley.Atlas.Profiles.Values.Where(p=>p…
            foreach(int d in new[]{-2,-1,0,1})Round(p,d);  // ↳ Verarbeitet jedes d aus new[]{-2,-1,0,1}
            Proven.Mark(ContentProof.Botany,p.Ref,"saat."+p.Key,"ware."+p.Key);  // ↳ Art, Saatgut und Ware aller vier Pflanzmuster sind durchgespielt.
            if(p.Process!=null){  // ↳ Verarbeitung der eigenen Ernte am Herd.
                Kitchen(p);  // ↳ Ruft Kitchen mit p auf
                Proven.Mark(ContentProof.Botany,"rezept."+p.Process.Key,"ware."+p.Process.Key);  // ↳ Rezept und Glas sind bis zum Verkauf durchgespielt.
            }  // ↳ Ende der Hofküche.
        }  // ↳ Ende von Schleife über Valley.Atlas.Profiles.Values…
        var added=Valley.Atlas.Profiles.Values.Where(p=>p.Added).ToArray();  // ↳ Initialisiert added mit ein Array aus Valley.Atlas.Profiles.Values.Where(p=>p…
        Console.WriteLine($"OK Kulturfolge · {added.Length} Kulturen × 4 Pflanzmuster mit Kostenvorschau bis zum Dorfverkauf, Wasserstufen, Nachschnitt, Haltbarkeit, {added.Count(p=>p.Process!=null)} Rezepte, 2 l am Herd, Kasse und Gegenkonto");  // ↳ Gibt $"OK Kulturfolge · {added… aus
        Replant("pea");Replant("bean");  // ↳ Ruft Replant mit "pea" auf
        Console.WriteLine("OK Saatgewinn · Erbse und Buschbohne, Reife, Storno, Exklusivität, laufender Auftrag und Wiederaussaat");  // ↳ Gibt "OK Saatgewinn · Erbse und… aus
        Exposure();  // ↳ Ruft Exposure auf
        int proofs=Proven.Settle(ContentProof.Botany);  // ↳ Vergleicht die Testnachweise im Katalog mit den durchgespielten Karten.
        Console.WriteLine($"OK TESTNACHWEIS BEET · {proofs} Katalogkarten aus Grundkulturen, Kulturfolge und Hofküche, jede einzeln durchgespielt");  // ↳ Meldet die Zahl der belegten Karten.
    }  // ↳ Ende von Run
}  // ↳ Ende von BotanyTests
