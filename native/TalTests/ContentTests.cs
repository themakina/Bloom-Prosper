using System.Diagnostics;  // ↳ Importiert System.Diagnostics
using System.Text.Json;  // ↳ Importiert System.Text.Json
using Bloom;  // ↳ Importiert Bloom
using Tal;  // ↳ Importiert Tal

static class ContentTests  // ↳ Definiert die Klasse ContentTests
{  // ↳ Beginn von ContentTests
    static void Check(bool yes,string msg){if(!yes)throw new InvalidOperationException("Bloom Content · "+msg);}  // ↳ Definiert die Aktion Check
    static void Ok(Result r)=>Check(r.Ok,r.Message);  // ↳ Ok liefert Check(r.Ok,r.Message)
    static void Work(Valley v,Result r){Ok(r);v.Advance(100);Check(!v.Busy,"Auftrag hängt");}  // ↳ Definiert die Aktion Work
    static Valley Reload(Valley v){  // ↳ Definiert Reload mit Rückgabetyp Valley
        var bytes=ValleyStore.Encode(v);  // ↳ Initialisiert bytes mit ValleyStore.Encode(v)
        var after=ValleyStore.Decode(bytes);  // ↳ Initialisiert after mit ValleyStore.Decode(bytes)
        Check(bytes.SequenceEqual(ValleyStore.Encode(after)),"Rundlauf");  // ↳ Prüft „Rundlauf“
        return after;  // ↳ Liefert after
    }  // ↳ Ende von Reload
    static void Corrupt(Valley v,Action<Valley> edit){  // ↳ Definiert die Aktion Corrupt
        var copy=Reload(v);edit(copy);  // ↳ Initialisiert copy mit Reload(v)
        try{ValleyStore.Encode(copy);}catch(InvalidDataException){return;}  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
        throw new Exception("Beschädigung angenommen");  // ↳ Lehnt die Eingabe mit Exception ab
    }  // ↳ Ende von Corrupt
    static Site Design(Cell site,string? id)=>new(0,"apple",site,0,0){Cultivar=id};  // ↳ Design liefert eine neue Instanz mit (0,"apple",site,0,0)
    static void Plant(Valley v,Cell site,string id)=>Work(v,v.BuildSite(Design(site,id)));  // ↳ Plant liefert Work(v,v.BuildSite(Design(site,id)))
    static void Next(Valley v){  // ↳ Definiert die Aktion Next
        foreach(var b in v.S.Sites.Where(b=>b.Kind=="apple"))  // ↳ Verarbeitet jedes b aus v.S.Sites.Where(b=>b.Kind=="apple")
            if(v.F.Weather!="rain"&&v.Fruit(b.Id)!.Moisture<4)Work(v,v.Order("water",b.At));  // ↳ Ruft Work auf, falls v.F.Weather!="rain"&&v.Fruit(b.Id)!…
        Ok(v.Finish());  // ↳ Ruft Ok mit v.Finish() auf
    }  // ↳ Ende von Next
    static Valley Kitchen(){  // ↳ Definiert Kitchen mit Rückgabetyp Valley
        var v=Valley.Create(263);v.F.Money=500;  // ↳ Initialisiert v mit Valley.Create(263)
        Ok(v.Build("kitchen",new(4,3)));return v;  // ↳ Ruft Ok auf
    }  // ↳ Ende von Kitchen
    internal static void Trial(){  // ↳ Definiert die Aktion Trial
        var db=Valley.Library;  // ↳ Initialisiert db mit Valley.Library
        foreach(var item in db.Varieties.Values){  // ↳ Verarbeitet jedes item aus db.Varieties.Values
            var v=Valley.Create(263);v.F.Money=500;  // ↳ Initialisiert v mit Valley.Create(263)
            Plant(v,new(-4,1),item.Id);  // ↳ Ruft Plant auf
            Check(Reload(v).F.Money==500-item.Orchard!.Price,item.Id);  // ↳ Prüft Reload(v).F.Money==500-item…
        }  // ↳ Ende von Schleife über db.Varieties.Values
        foreach(var e in db.Recipes.Values){  // ↳ Verarbeitet jedes e aus db.Recipes.Values
            var v=Kitchen();int stove=v.S.Workshops.Single().Id;SkillTests.Learn(v,e.Key);  // ↳ Hof mit Küche, bei einem Hausrezept mit dessen Küchenstufe (BP-070.08) wie im vollständigen Kernlauf.
            var c=e.Cooking!;string fruit=Valley.Content.Goods[e.Key].Input;  // ↳ Initialisiert c mit e.Cooking!
            v.F.Bag[fruit][1]=c.Count;  // ↳ Setzt v.F.Bag[fruit][1] auf c.Count
            v.S.Lots.Add(fruit=="apple"?new(v.F.Next++,"apple",1,c.Count,v.F.Day,v.F.Day+Valley.ShelfLife("apple")-1):  // ↳ Ergänzt fruit=="apple"?new(v.F.Next++… in v.S.Lots
                new(v.F.Next++,fruit,1,c.Count,v.F.Day,v.F.Day+db.Varieties[c.Preferred].Orchard!.Keep-1){Cultivar=c.Preferred});  // ↳ Ergänzt die Argumente von v.S.Lots.Add
            Ok(v.BuyPacks(e.Pack,1));Work(v,v.Prepare(stove,e.Key,1));  // ↳ Ruft Ok mit v.BuyPacks(e.Pack,1) auf
            for(int i=0;i<c.Nights;i++)Ok(v.Finish());  // ↳ Wiederholt den Schritt, solange i<c.Nights
            Work(v,v.FetchJar(stove,v.F.Kitchen.Single().Id));  // ↳ Ruft Work auf
            Check(Reload(v).F.Amount(e.Key)==1,e.Id);  // ↳ Prüft Reload(v).F.Amount(e.Key)==1
        }  // ↳ Ende von Schleife über db.Recipes.Values
        Console.WriteLine($"OK Studio · {db.Varieties.Count} Pflanzungen und {db.Recipes.Count} Rezepte im isolierten Kern");  // ↳ Gibt $"OK Studio · {db.Varieties… aus
    }  // ↳ Ende von Trial
    // Ressourcenregister (BP-115.05): acht Zustände je Karte, Integrationsquote, Herkunft und Absatz jeder Ware,
    // Dubletten. Gegenproben mit einer Ware ohne Karte und einer Ware ohne Absatz.
    public static void ExportResources(bool verify){  // ↳ Erzeugt oder prüft die Tabelle nur bei ausdrücklichem Aufruf aus dem Projektstamm.
        const string path="docs/Hofgarten/Ressourcen.tsv";  // ↳ Hält den Ausgabepfad fest, ohne ein beliebiges Ziel zu überschreiben.
        var db=Valley.Library;var entries=ResourceRegister.Entries(db,Valley.Content);  // ↳ Nimmt dieselben Daten wie der Hofatlas.
        ResourceRegister.Validate(entries,db,Valley.Content,Valley.Atlas);  // ↳ Verwirft ungültige Waren und doppelte Arten vor dem Schreiben.
        var bytes=System.Text.Encoding.UTF8.GetBytes(ResourceRegister.Table(entries,db));  // ↳ Schreibt UTF-8 ohne plattformabhängige Vorzeichen.
        if(!verify)File.WriteAllBytes(path,bytes);  // ↳ Im Prüfmodus bleibt die Datei unverändert.
        if(!File.Exists(path)||!File.ReadAllBytes(path).SequenceEqual(bytes))throw new InvalidDataException(path+" mit --ressourcen neu erzeugen");  // ↳ Erkennt auch fehlende oder veraltete Zeilen.
        Console.WriteLine($"OK {path} · {entries.Length} Karten");  // ↳ Nennt den überprüften Umfang.
    }  // ↳ Ende der Tabellenausgabe.
    static void Register(BloomContent db){  // ↳ Definiert die Aktion Register
        var book=Valley.Content;  // ↳ Initialisiert book mit Valley.Content
        var register=ResourceRegister.Entries(db,book);  // ↳ Initialisiert register mit ResourceRegister.Entries(db,book)
        ResourceRegister.Validate(register,db,book,Valley.Atlas);  // ↳ Ruft ResourceRegister.Validate auf
        var quota=ResourceRegister.Quota(register,db);  // ↳ Initialisiert quota mit ResourceRegister.Quota(register,db)
        int playable=register.Count(e=>e.Level>=6),complete=register.Count(e=>e.Level==8);  // ↳ Legt playable, complete vom Typ int an
        Check(playable==db.Cards.Values.Count(c=>c.Playable)&&quota.Sum(q=>q.Cards)==db.Cards.Count&&quota.Length==db.Groups.Count&&  // ↳ Prüft „Quote“
            quota.Sum(q=>q.Playable)==playable&&quota.Sum(q=>q.Complete)==complete&&complete>0&&complete<playable,"Quote");  // ↳ Verknüpft die Teilausdrücke mit ==
        var wares=register.Where(e=>e.Group=="ware"&&book.Goods.ContainsKey(e.Id[5..])).ToArray();  // ↳ Initialisiert wares mit ein Array aus register.Where(e=>e.Group=="ware"&&book…
        ResourceEntry Ware(string k)=>wares.Single(e=>e.Id=="ware."+k);  // ↳ Definiert die lokale Funktion Ware
        Check(wares.Length==book.Goods.Count&&Ware("plum").Origins.SequenceEqual(["Anbau"])&&Ware("egg").Origins.SequenceEqual(["Tierhaltung"])&&  // ↳ Prüft „Herkunft und Absatz“
            Ware("carp").Origins.SequenceEqual(["Teich"])&&Ware("apfelmus").Origins.SequenceEqual(["Hofküche"])&&  // ↳ Ruft SequenceEqual mit ["Teich"] auf
            Ware("apple").Sinks.Contains("Verarbeitung")&&Ware("apple").Sinks.Contains("Markt")&&Ware("pflaumenmus").Origins.SequenceEqual(["Hofküche"])&&  // ↳ Sucht "Verarbeitung" in Ware("apple").Sinks
            Ware("plum").Sinks.Contains("Verarbeitung")&&Ware("quince").Sinks.Contains("Verarbeitung")&&  // ↳ Sucht "Verarbeitung" in Ware("plum").Sinks
            Ware(Valley.Wildflower).Origins.SequenceEqual(["Wiese"])&&Ware(Valley.Wildflower).Sinks.SequenceEqual(["Markt","Abnehmer"]),"Herkunft und Absatz");  // ↳ Die Wiesenblumen kommen von der eigenen Wiese und gehen an den Wochenmarkt.
        var only=register.Where(e=>e.Group=="ware"&&e.Level<6).Select(e=>e.Name).ToArray();  // ↳ Initialisiert only mit ein Array aus register.Where(e=>e.Group=="ware"&&e…
        Check(only.Contains("Weidenkorb")&&!only.Contains("Stabkerze")&&!only.Contains("Ziegenmilch")&&!only.Contains("Kuhmilch")&&register.Single(e=>e.Id=="ware.korb").Gaps.Contains("ohne Spielfunktion")&&  // ↳ Der Korb ist nur katalogisiert, die Stabkerze seit der Imkerei (BP-052.01), die Ziegenmilch seit den Weidetieren (BP-052.02) spielbar.
            !register.Single(e=>e.Id=="tier.rind").Gaps.Contains("ohne Spielfunktion"),"nur katalogisiert");  // ↳ Das Rind und seine Kuhmilch sind seit BP-051.03 spielbar. Wie in main zählt die Lücke, nicht die ganze Liste, weil spielfreie Karten auch „Funktionsbeleg fehlt“ tragen.
        Check(register.Single(e=>e.Id=="tier.huhn").Level>=6&&register.All(e=>e.Level<8||e.Gaps.Length==0),"Zustände");  // ↳ Prüft „Zustände“
        var genera=ResourceRegister.SharedGenera(Valley.Atlas);  // ↳ Initialisiert genera mit ResourceRegister.SharedGenera(Valley.Atlas…
        string[] references=["FL-010","FL-160","FL-343","FL-143","FL-153","FL-194"];  // ↳ Habanero steht für Capsicum chinense, der Sammelname Chili bleibt bei seiner bisherigen Kennung.
        Check(genera.Length==0&&references.Select(id=>Valley.Atlas.Names[id].Taxon.Species).SequenceEqual(  // ↳ Jede Bezugsart muss beim richtigen Pflanzennamen stehen.
            ["Rhododendron periclymenoides","Rhododendron catawbiense","Capsicum chinense","Capsicum annuum","Thymus serpyllum","Thymus vulgaris"]),"sechs Bezugsarten");  // ↳ Auch Quendel und Thymian sind getrennt belegt.
        Check(!Valley.Atlas.ByName.ContainsKey("FL-343")&&Valley.Atlas.ByName.TryGetValue("FL-342",out var oil)&&oil.Key=="oilradish","Habanero ohne Beetkultur, Ölrettich als Gründüngung");  // ↳ Habanero bleibt ein reiner Bezugsname und erhält kein Saatgut. Ölrettich ist seit der Kohlpause (BP-040.04) die Beetkultur „oilradish“.
        var trialBook=Data.Copy(Data.Book);  // ↳ Die frühere Gattungsüberschneidung ohne Eingriff in den Spielkatalog nachstellen.
        foreach(var tree in Valley.TreeFruits)trialBook.Goods.Add(tree.Key,book.Goods[tree.Key]);  // ↳ Der Pflanzenatlas erwartet auch die Baumfrüchte des Tals.
        var trialAtlas=PlantAtlas.Install(trialBook);  // ↳ Nur die unabhängige Kopie erhält die frühere Zuordnung.
        var thyme=new Taxon("thymus","Pflanze","Lamiaceae","Thymus");  // ↳ Beide Kräuternamen bezogen sich ursprünglich nur auf die Gattung.
        foreach(string id in new[]{"FL-153","FL-194"})trialAtlas.Names[id]=trialAtlas.Names[id] with{Taxon=thyme,Rank="Gattung / Gruppe"};  // ↳ Die beiden ehemaligen Sammelkarten gezielt wiederherstellen.
        Check(ResourceRegister.SharedGenera(trialAtlas).Single().SequenceEqual(["Quendel","Thymian"]),"Gattung mit mehreren Namen ohne Paprika");  // ↳ Die Dublettenprüfung muss eine vorhandene Überschneidung weiterhin finden.
        var lines=ResourceRegister.Table(register,db).Split('\n',StringSplitOptions.RemoveEmptyEntries);  // ↳ Prüft die echte Tabellenansicht und ihre Zuordnung zu den Karten.
        Check(lines.Length==register.Length+1&&lines.Skip(1).Select(l=>l.Split('\t')).Zip(register).All(p=>p.First.Length==15&&p.First[14].Length>0&&p.First[6]==p.Second.Id&&p.First[9]==p.Second.State&&p.First[10]==string.Join(", ",p.Second.Gaps)),"Ressourcentabelle");  // ↳ Jede Zeile zeigt Zustand und offene Punkte der richtigen Karte.
        Check(register.All(e=>e.Level==8?e.Access!=""&&db.Cards[e.Id].Evidence!="":e.Gaps.Length>0)&&register.Single(e=>e.Id=="schaden.frost").Level==8,"Einzelbelege");  // ↳ Die grüne Stufe braucht einen eigenen Zugang und eine echte Prüfung.
        Check(new ResourceQuota("","",3,2,1).Share(1)=="33,3 %"&&lines.SequenceEqual(ResourceRegister.Table(ResourceRegister.Entries(db,book),db).Split('\n',StringSplitOptions.RemoveEmptyEntries)),"stabile Quote");  // ↳ Prüft den Rundungsfall und eine unabhängige Neuerzeugung.
        Console.WriteLine($"OK RESSOURCENTABELLE · {register.Length} Karten · {complete} mit Zugang und Beleg · sechs Bezugsarten");  // ↳ Der Bedienweg wird im Client getrennt geprüft.
        void Rejects(Catalog trial,string what){  // ↳ Definiert die lokale Funktion Rejects
            try{ResourceRegister.Validate(ResourceRegister.Entries(db,trial),db,trial,Valley.Atlas);}  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
            catch(InvalidDataException){return;}  // ↳ Behandelt InvalidDataException
            throw new Exception("Ressourcenregister nimmt "+what+" an");  // ↳ Lehnt die Eingabe mit Exception ab
        }  // ↳ Ende von Rejects
        Rejects(new Catalog{Goods=new(book.Goods){["probe"]=new(){Name="Probe",Base=1}},Buyers=book.Buyers},"eine Ware ohne Karte");  // ↳ Ruft Rejects auf
        Rejects(new Catalog{Goods=new(book.Goods){["radish"]=new(){Name="Radieschen",Days=1}},Buyers=[]},"eine Ware ohne Absatz");  // ↳ Ruft Rejects auf
        Console.WriteLine($"OK RESSOURCENREGISTER · {register.Length} Karten in {quota.Length} Gruppen · {playable} spielbar ({100*playable/register.Length} %) · "+  // ↳ Gibt $"OK RESSOURCENREGISTER ·… aus
            $"{complete} vollständig integriert · {wares.Length} Waren mit Herkunft und Absatz · {only.Length} Waren nur katalogisiert · "+  // ↳ Ergänzt die Argumente von Console.WriteLine
            $"{genera.Length} Gattungen mit mehreren Namen · Gegenproben Ware ohne Karte und ohne Absatz");  // ↳ Ergänzt die Argumente von Console.WriteLine
    }  // ↳ Ende von Register
    static void BaseSeeds(ContentCard[] cards){  // ↳ Zählt die exakten Verknüpfungen zu spielbaren Grundkulturen unabhängig von den Sortennamen.
        Dictionary<string,string> keys=[];  // ↳ Ordnet jeder geeigneten Sorte genau einen Saatartikel zu.
        foreach(var card in cards){  // ↳ Untersucht nur die bereits auf einen eindeutigen Pflanzenverweis geprüften Saatgutkarten.
            string plant=card.Links.Single(Valley.Atlas.Names.ContainsKey);  // ↳ Verwendet die Pflanzenkennung direkt.
            if(!Valley.Atlas.ByName.TryGetValue(plant,out var profile)||!Valley.Content.Crop(profile.Key))continue;  // ↳ Schließt reine Lexikoneinträge und Obstbäume aus.
            Check(Valley.RangeGoods[profile.Key].Kind==SupplyKind.Saatgut&&profile.Ref==plant,"Grundkultur "+card.Id);  // ↳ Prüft die Rückverknüpfung zum Saatgut der Grundkultur.
            Check(card.Playable&&card.Seed!=null&&Valley.TradeVarietyOf(card.Id)?.Crop==profile.Key&&Valley.SeedOf(card.Id)==profile.Key&&  // ↳ Jede exakte Sorte ist als Handelssorte dieser Kultur kaufbar (BP-036.04).
                Valley.RangeGoods[card.Id] is {Kind:SupplyKind.Saatgut} item&&item.Name.EndsWith($"„{card.Name}“",StringComparison.Ordinal),"Handelssorte "+card.Id);  // ↳ Der Artikel trägt den Sortennamen der Karte.
            keys.Add(card.Id,profile.Key);  // ↳ Erfasst das Ziel der Sorte.
        }  // ↳ Ende der Zählung.
        int count=keys.Values.Distinct().Count();  // ↳ Zählt jede Grundkultur unabhängig von der Anzahl ihrer Sorten einmal.
        Check(keys.Count>=58&&count>=20&&keys["sort.harzfeuerf1"]=="tomato","Tomatensaat für Harzfeuer F1");  // ↳ Sichert die nachgewiesenen Verknüpfungen auch bei späteren Ergänzungen.
        Check(Valley.Library.TradeVarieties.Count==keys.Count&&keys.Keys.All(Valley.Library.TradeVarieties.ContainsKey),"Handelssorten genau aus den exakten Verknüpfungen");  // ↳ Keine Sorte ohne eigene Beetkultur.
        Check(cards.Single(c=>c.Id=="sort.delikett").Links.Contains("FL-303")&&!keys.ContainsKey("sort.delikett"),"Keine Erbsensaat für die Zuckererbse Delikett");  // ↳ Verhindert einen Ersatz über die gemeinsame Art Pisum sativum.
        Console.WriteLine($"OK GRUNDKULTUREN · {keys.Count} von {cards.Length} Saatgutkarten führen zu {count} Grundkulturen und sind als Handelssorte im Fachmarkt · Harzfeuer F1 zu Tomate, Delikett ohne Erbsenersatz");  // ↳ Meldet die tatsächlich ermittelten Anzahlen.
    }  // ↳ Ende der Prüfung der Saatartikel.
    static void BatteryCard(BloomContent db){  // ↳ Verfolgt den kaufbaren Ausbau von der Stromkarte bis zum Kühlprofil.
        var storage=db.Cards["netz.akku"];var cooler=Valley.Cooler;  // ↳ Das im Spiel geladene Profil ist auch die Quelle des Hofatlas.
        Check(db.Search("Batteriespeicher","netz",true).Contains(storage)&&storage.Dependencies.SequenceEqual(["modul.kalt","netz.pv"])&&  // ↳ Die Speicherkarte ist unter spielbaren Einträgen auffindbar.
            storage.Dependencies.All(id=>db.Cards[id].Playable&&db.Related(id).Contains(storage.Id)),"Speicher an Kühlzelle und Solardach");  // ↳ Beide benötigten Ausbauten verweisen auf denselben Speicher.
        Check(cooler is {Battery:39.50m,Capacity:2.40m}&&BloomContent.ValidCooling(cooler),"Preis und Kapazität des Speichers");  // ↳ Prüft die vereinbarten Werte in Euro und kWh getrennt.
        foreach(decimal value in new[]{0m,-1m,1.001m,decimal.MaxValue})  // ↳ Fehlende, negative, zu feine und übergroße Werte dürfen das Profil nicht passieren.
            Check(!BloomContent.ValidCooling(cooler with{Battery=value})&&!BloomContent.ValidCooling(cooler with{Capacity=value}),"Ungültiges Speicherprofil");  // ↳ Beide Felder einzeln ändern, das eingebettete Original bleibt erhalten.
        Console.WriteLine("OK AKKUKARTE · Preis, Kapazität, Kühlzelle, Solardach und ungültige Profile");  // ↳ Belegt die Inhaltsprüfung getrennt von Kauf und Energiebilanz.
    }  // ↳ Ende der Prüfung des Speichereintrags.
    public static void Run(){  // ↳ Definiert die Aktion Run
        var db=Valley.Library;  // ↳ Initialisiert db mit Valley.Library
        BatteryCard(db);  // ↳ Die Karte gehört zum normalen Inhaltslauf und zur vollständigen Kernprobe.
        Check(db.Groups.Count==32&&db.Cards.Count==db.Groups.Values.Sum(g=>g.Entries.Count)&&db.Cards.Values.All(e=>e.Status.Contains("Katalogisiert")&&!e.Status.Contains("Freigegeben")),"Register");  // ↳ Prüft „Register“
        Check(db.Search("MALUS domestica","flora",true).Any(e=>e.Id=="FL-004")&&  // ↳ Prüft „Filter“
            db.Search("kuehl",playable:false).Any(e=>e.Id=="innen.kuehlung")&&!db.Search("Weidenkorb",playable:true).Any()&&db.Search("Rotes Höhenvieh",playable:true).Any(),"Filter");  // ↳ Der Filter trennt den katalogisierten Korb vom spielbaren Höhenvieh (BP-051.03).
        var seedCards=db.Search("","sort").Where(c=>c.Orchard==null).ToArray();  // ↳ Trennt Saatgutnamen von Bäumen mit Anbauprofil.
        Check(seedCards.Length>=148&&seedCards.All(c=>c.Playable==(c.Seed!=null)&&c.Links.Count(Valley.Atlas.Names.ContainsKey)==1),"Sorten mit genau einem Pflanzeneintrag");  // ↳ Nur Karten mit belegten Sortenmerkmalen werden spielbar.
        BaseSeeds(seedCards);  // ↳ Prüft die Saatartikel der Grundkulturen.
        Check(db.Search("Vertus 2","sort").Single().Links.Contains("FL-300")&&!db.Search("Vertus 2","sort",true).Any(),"Wirsing ohne Kauf");  // ↳ Prüft die Suche vor und nach dem Filter für spielbare Inhalte.
        Check(db.Search("Stegplatte","stoff").Any(c=>c.Links.Contains("bau.glass"))&&db.Search("Pikierstab","werk").Any(c=>c.Links.Contains("werk.anzuchtschale")),"Baustoffe und Anzucht");  // ↳ Prüft die fachlichen Verweise über Kataloggrenzen hinweg.
        Console.WriteLine($"OK SORTIMENT · {seedCards.Length} Saatgutnamen, {seedCards.Count(c=>c.Playable)} davon als Handelssorte kaufbar, {seedCards.Count(c=>!c.Playable)} ohne Anbaufreigabe · Wirsing, Gewächshaus und Anzucht verknüpft");  // ↳ Meldet die geprüfte Auswahl getrennt vom Gesamtbestand.
        foreach(var e in db.Cards.Values){  // ↳ Verarbeitet jedes e aus db.Cards.Values
            foreach(string k in e.Links)Check(db.Related(k).Contains(e.Id),"Gegenverweis "+e.Id);  // ↳ Verarbeitet jedes k aus e.Links
            Check(e.Licence!=""&&e.Source.Split(',').All(db.Sources.ContainsKey),"Quellen");  // ↳ Prüft „Quellen“
        }  // ↳ Ende von Schleife über db.Cards.Values
        Check(!db.Estimate("motor.a24",1.75m).Implements.Contains("geraet.mulch")&&db.Estimate("motor.a42",1.75m).Implements.Contains("geraet.mulch")&&  // ↳ Prüft „Gerät“
            db.Estimate("motor.e32",.35m).Hourly==4.20m&&db.Estimate("motor.b115",1.80m).Implements.Contains("geraet.grubber")&&  // ↳ Verknüpft die Teilausdrücke mit ==
            db.Estimate("motor.t50",.25m).Implements.SequenceEqual(new[]{"geraet.kuehl"}),"Gerät");  // ↳ Ruft SequenceEqual mit new[]{"geraet.kuehl"} auf
        Console.WriteLine($"OK Katalog · {db.Groups.Count} Gruppen · {db.Cards.Count} Karten · {db.Cards.Values.Count(c=>c.Playable)} mit Spielbezug · Quellen, Rückverweise, Suche, 3 Anschlüsse, Leistung und Stromkosten");  // ↳ Gibt $"OK Katalog · {db.Groups.Count}… aus
        Register(db);  // ↳ Ruft Register mit db auf
        var v=Valley.Create(263);  // ↳ Initialisiert v mit Valley.Create(263)
        var loc=new Cell(-4,1);var second=new Cell(1,1);  // ↳ Initialisiert loc mit ein neues Objekt vom Typ Cell
        Check(!v.BuyPacks("pack.klein",1).Ok&&v.Packs.Stored==0&&v.S.Trees.Count==0&&v.F.Money==32&&v.S.Workshops.Count==0,"Handstart");  // ↳ Prüft „Handstart“
        Check(!v.BuildSite(Design(loc,"sort.fehlt")).Ok&&!(new Blueprint("coop",[loc]){Cultivar="sort.cox"}).Valid,"Sortenschutz");  // ↳ Prüft „Sortenschutz“
        Ok(v.SavePhase(new Blueprint("apple",[loc]){Cultivar="sort.cox"}));  // ↳ Ruft Ok auf
        Ok(v.BuildSite(Design(loc,"sort.discovery")));v.Advance(.4);  // ↳ Ruft Ok auf
        v=Reload(v);Check(v.Phase(0)!.MoveTo(second,1)!.Cultivar=="sort.cox","Bauplan");  // ↳ Setzt v auf Reload(v)
        v.Cancel();v.Advance(100);Check(v.F.Money==32&&v.S.Trees.Count==0,"Abbruch Baum");  // ↳ Ruft v.Cancel auf
        Ok(v.BuildSite(Design(loc,"sort.discovery")));v.Advance(.2);v=Reload(v);v.Advance(100);  // ↳ Ruft Ok auf
        Check(v.F.Money==12.05m&&v.At(loc)?.Cultivar=="sort.discovery","Pflanzpreis");  // ↳ Prüft „Pflanzpreis“
        Check(!v.BuildSite(Design(second,"sort.cox")).Ok&&v.S.Trees.Count==1,"Guthaben");  // ↳ Prüft „Guthaben“
        for(int i=0;i<16&&v.S.Trees[0].Fruit==0;i++)Next(v);  // ↳ Wiederholt den Schritt, solange i<16&&v.S.Trees[0].Fruit==0
        Check(v.S.Trees[0].Fruit==3,"Einzelbaum");  // ↳ Prüft „Einzelbaum“
        Work(v,v.Order("pick",loc));v=Reload(v);  // ↳ Ruft Work auf
        Check(v.S.Lots.Single().Until==v.F.Day+2&&v.S.Lots[0].Cultivar=="sort.discovery","Sommerlos");  // ↳ Prüft „Sommerlos“
        Corrupt(v,w=>w.S.Lots[0]=w.S.Lots[0] with{Cultivar="sort.cox"});  // ↳ Ruft Corrupt auf
        var expired=Reload(v);for(int i=0;i<3;i++)Ok(expired.Finish());Check(expired.Stock==0,"Los abgelaufen");  // ↳ Initialisiert expired mit Reload(v)
        var sale=v.Offer(v.Market.Id,"apple",1,3)!;Work(v,v.Ship(sale));Check(v.F.Money==12.05m+sale.Price&&v.Stock==0,"Einlösen");  // ↳ Initialisiert sale mit v.Offer(v.Market.Id,"apple",1,3)!
        Console.WriteLine($"OK Handstart · 32,00 EUR · Discovery · 3 Früchte · {Euro.Show(sale.Price)} direkt · {Euro.Show(v.F.Money)} Kasse · alternativ nach 3 Tagen verdorben");  // ↳ Gibt $"OK Handstart · 32,00 EUR ·… aus
        Proven.Mark(ContentProof.Orchard,"sort.discovery",Valley.Atlas.Profiles["apple"].Ref,"ware.apple","saat.jungapfel");  // ↳ Jungbaum, Apfelbaum, Sorte und Apfel sind bis zum Verkauf durchgespielt.
        foreach(var (a,b,ab,ba) in new[]{("cox","bramley",false,true),("grieve","discovery",true,true),("cox","cox",false,false)}){  // ↳ Setzt Run fort
            v=Kitchen();Plant(v,loc,"sort."+a);Plant(v,second,"sort."+b);  // ↳ Setzt v auf Kitchen()
            v=Reload(v);Check(v.At(loc)?.Cultivar=="sort."+a&&v.At(second)?.Cultivar=="sort."+b,"Sorten nach Laden");  // ↳ Erfasst beide Standorte und jede der vier belegten Apfelsorten nach dem Speicherwechsel.
            for(int i=0;i<7;i++)Next(v);  // ↳ Wiederholt den Schritt, solange i<7
            Check(v.Pair(v.At(loc)!)==ab&&v.Pair(v.At(second)!)==ba,"Pollen "+a+b);  // ↳ Prüft v.Pair(v.At(loc)!)==ab&&v.Pair(v…
            Check(!v.Pair(Design(new(11,10),"sort.grieve")),"Grenze");  // ↳ Prüft „Grenze“
            Proven.Mark(ContentProof.Orchard,"sort."+a,"sort."+b);  // ↳ Beide Sorten sind gepflanzt und auf Bestäubung geprüft.
        }  // ↳ Ende von Run
        // Weitere Obstbäume: Jede Sorte trägt ihre eigene Frucht, lagert sie als eigene Ware und verkauft sie am Markt.
        // Bestäuben kann nur ein Baum derselben Frucht.
        var fruits=new List<string>();  // ↳ Initialisiert fruits mit ein neues Objekt vom Typ List<string>
        foreach(var card in db.Varieties.Values.Where(c=>c.Orchard!.Fruit!="apple")){  // ↳ Verarbeitet jedes card aus db.Varieties.Values.Where(c=>c.Orchard!…
            var fruit=Valley.FruitOf(card.Id);  // ↳ Initialisiert fruit mit Valley.FruitOf(card.Id)
            v=Kitchen();decimal funds=v.F.Money;Plant(v,loc,card.Id);  // ↳ Setzt v auf Kitchen()
            Check(funds-v.F.Money==card.Orchard!.Price&&v.At(loc)!.Cultivar==card.Id,"Kauf und Pflanzung "+card.Id);  // ↳ Prüft funds-v.F.Money==card.Orchard!…
            for(int i=0;i<160&&v.S.Trees[0].Fruit==0;i++)Next(v);  // ↳ Wiederholt den Schritt, solange i<160&&v.S.Trees[0].Fruit==0
            int n=v.S.Trees[0].Fruit;  // ↳ Initialisiert n mit v.S.Trees[0].Fruit
            Check(n==card.Orchard!.Alone&&Valley.Content.Goods[fruit.Key].Name==fruit.Name,"Ertrag "+card.Id);  // ↳ Prüft n==card.Orchard!.Alone&&Valley…
            // Heute am Hof nennt Baum und Frucht beim Namen. Die Zeile gilt dem laufenden Hof nach den ersten Verkäufen.
            var running=Reload(v);running.F.Stats["sold"]=Valley.SeasonedSales;  // ↳ Initialisiert running mit Reload(v)
            var hint=running.NextStep();  // ↳ Initialisiert hint mit running.NextStep()
            Check(hint.Title==$"Der {fruit.Tree} trägt {n} reife {fruit.Plural}"&&hint.Site==v.At(loc)!.Id,"Heute am Hof "+card.Id+" · "+hint.Title);  // ↳ Prüft hint.Title==$"Der {fruit.Tree}…
            Work(v,v.Order("pick",loc));v=Reload(v);  // ↳ Ruft Work auf
            var lot=v.S.Lots.Single();  // ↳ Initialisiert lot mit den eindeutigen Treffer aus v.S.Lots
            Check(lot.K==fruit.Key&&lot.N==n&&lot.Cultivar==card.Id&&lot.Until==v.F.Day+card.Orchard.Keep-1&&  // ↳ Prüft lot.K==fruit.Key&&lot.N==n&&lot…
                v.F.Collection[fruit.Key]==n&&v.F.Collection.GetValueOrDefault("apple")==0,"Ernte "+card.Id);  // ↳ Verknüpft die Teilausdrücke mit ==
            var sold=v.Offer(v.Market.Id,fruit.Key,1,n)!;decimal cash=v.F.Money;  // ↳ Initialisiert sold mit v.Offer(v.Market.Id,fruit.Key,1,n)!
            Work(v,v.Ship(sold));Check(v.F.Money==cash+sold.Price&&v.Stock==0,"Verkauf "+card.Id);  // ↳ Ruft Work auf
            fruits.Add($"{fruit.Name} {n}");  // ↳ Ergänzt $"{fruit.Name} {n}" in fruits
            Proven.Mark(ContentProof.Orchard,card.Id,"ware."+fruit.Key,Valley.Atlas.Profiles[fruit.Key].Ref);  // ↳ Sorte, Frucht und Baumart sind bis zum Verkauf durchgespielt.
        }  // ↳ Ende von Schleife über db.Varieties.Values.Where(c…
        v=Kitchen();Plant(v,loc,"sort.apfelquitte");Plant(v,second,"sort.discovery");  // ↳ Setzt v auf Kitchen()
        for(int i=0;i<7;i++)Next(v);  // ↳ Wiederholt den Schritt, solange i<7
        Check(!v.Pair(v.At(loc)!)&&!v.Pair(v.At(second)!),"Pollen nur innerhalb einer Frucht");  // ↳ Prüft „Pollen nur innerhalb einer Frucht“
        Check(Valley.FruitOf(null).Key=="apple"&&Valley.FruitOf("sort.cox").Key=="apple","Apfel ohne Angabe");  // ↳ Prüft „Apfel ohne Angabe“
        Console.WriteLine($"OK Obstbäume · {string.Join(", ",fruits)} · Kauf, Heute am Hof, eigene Ware mit Sorte, Lagerfrist der Sorte, Laden, Verkauf, Pollen nur je Frucht");  // ↳ Gibt $"OK Obstbäume · {string.Join(",… aus
        foreach(var (key,r) in db.Recipes){  // ↳ Setzt Run fort
            var sample=Kitchen();SkillTests.Learn(sample,key);  // ↳ Hof mit Küche, bei einem Hausrezept mit dessen Küchenstufe (BP-070.08).
            var c=r.Cooking!;string id=c.Preferred;string fruit=Valley.FruitOf(id).Key;  // ↳ Initialisiert c mit r.Cooking!
            sample.F.Bag[fruit][1]=c.Count;  // ↳ Setzt sample.F.Bag[fruit][1] auf c.Count
            sample.S.Lots.Add(new(sample.F.Next++,fruit,1,c.Count,sample.F.Day,sample.F.Day+db.Varieties[id].Orchard!.Keep-1){Cultivar=id});  // ↳ Ergänzt new(sample.F.Next++,fruit,1,c… in sample.S.Lots
            Ok(sample.BuyPacks(r.Pack,1));  // ↳ Legt genau ein passendes Gefäß ins Regal.
            sample=Reload(sample);Check(sample.Packs.Left(r.Pack)==1,"Gebinde nach Laden "+r.Pack);  // ↳ Jedes der verwendeten Gefäße muss vor seinem Verbrauch erhalten bleiben.
            var plan=sample.ForecastBatch(key,1);  // ↳ Initialisiert plan mit sample.ForecastBatch(key,1)
            Check(plan.OutputGrade==2&&plan.Origin==id,"passende Ernte");  // ↳ Prüft „passende Ernte“
            Work(sample,sample.Prepare(sample.S.Workshops.Single().Id,key,1));  // ↳ Ruft Work auf
            sample=Reload(sample);  // ↳ Setzt sample auf Reload(sample)
            Check(sample.F.Kitchen.Single().Q==2&&sample.Packs.Origins.Single().Value==id,"Sortenbonus");  // ↳ Prüft „Sortenbonus“
            for(int i=0;i<c.Nights+c.Keep;i++)Ok(sample.Finish());  // ↳ Wiederholt den Schritt, solange i<c.Nights+c.Keep
            Check(Reload(sample).Packs.Origins.Count==0&&sample.F.Kitchen.Count==0,"Verderb am Herd");  // ↳ Prüft „Verderb am Herd“
        }  // ↳ Ende von Run
        Console.WriteLine($"OK Sortenrein · alle {db.Recipes.Count} Paarungen bis Güte 2, Herkunft, Lagerfrist und Verderb am Herd");  // ↳ Gibt $"OK Sortenrein · alle {db… aus
        Console.WriteLine("OK Obstwiese · gleiche Sorte, Fremdsorte, einseitiger Pollen, Reichweite, Entwurf, Abbruch, verdorbenes und falsches Los");  // ↳ Gibt "OK Obstwiese · gleiche Sorte,… aus
        // Der volle Weg mit zwei Apfelsorten gilt den Apfelrezepten. Die übrigen Baumfrüchte folgen unten aus eigener Ernte.
        foreach(var (key,e) in db.Recipes.Where(x=>Valley.Content.Goods[x.Key].Input=="apple")){  // ↳ Setzt Run fort
            v=Kitchen();var g=e.Cooking!;int stove=v.S.Workshops.Single().Id;  // ↳ Setzt v auf Kitchen()
            Plant(v,loc,"sort.grieve");Plant(v,second,"sort.discovery");  // ↳ Ruft Plant auf
            for(int i=0;i<18&&v.S.Trees[0].Fruit==0;i++)Next(v);  // ↳ Wiederholt den Schritt, solange i<18&&v.S.Trees[0].Fruit==0
            Work(v,v.Order("pick",loc));Work(v,v.Order("pick",second));  // ↳ Ruft Work auf
            Check(v.Allocate("apple",1,1).Single()==v.S.Lots[1].Id,"früheste Fälligkeit");  // ↳ Prüft „früheste Fälligkeit“
            decimal start=v.F.Money;int stock=v.Stock;  // ↳ Initialisiert start mit v.F.Money
            var quote=v.ForecastBatch(key,1);  // ↳ Initialisiert quote mit v.ForecastBatch(key,1)
            Check(!v.Prepare(stove,key,1).Ok&&!v.Game.Cook(key,1).Ok&&v.Stock==stock&&v.F.Money==start&&quote.NeedPurchase,"fehlende Hülle");  // ↳ Prüft „fehlende Hülle“
            Check(!v.BuyPacks("pack.kiste",1).Ok&&!v.BuyPacks(e.Pack,-1).Ok&&!v.BuyPacks(e.Pack,25).Ok,"Mengen");  // ↳ Prüft „Mengen“
            Ok(v.BuyPacks(e.Pack,6));  // ↳ Ruft Ok mit v.BuyPacks(e.Pack,6) auf
            decimal due=Euro.Round(db.Packaging[e.Pack].Container!.Price*5.4m);  // ↳ Initialisiert due mit den gerundeten Wert aus (db.Packaging[e.Pack].Container!.Price*5…
            Check(v.Packs.Stored==6&&v.F.Money==start-due&&!v.BuyPacks(e.Pack,19).Ok&&v.Packs.Paid==due,"Gebindekosten");  // ↳ Prüft „Gebindekosten“
            Corrupt(v,w=>w.Packs.Used[e.Pack]=7);  // ↳ Ruft Corrupt auf
            Ok(v.Prepare(stove,key,1));v.Cancel();v.Advance(100);Check(v.Stock==stock&&v.Packs.Stored==6&&v.F.Money==start-due,"Abbruch");  // ↳ Ruft Ok mit v.Prepare(stove,key,1) auf
            decimal water=v.S.Water.Total;Ok(v.Prepare(stove,key,1));v.Advance(.2);v=Reload(v);v.Advance(100);  // ↳ Initialisiert water mit v.S.Water.Total
            Check(v.S.Water.Total==water+2&&v.F.Money==start-due-g.Cost&&v.Stock==stock-g.Count&&v.Packs.Stored==5,"Ansatz");  // ↳ Prüft „Ansatz“
            Corrupt(v,w=>w.Packs.Used.Clear());  // ↳ Ruft Corrupt auf
            v=Reload(v);  // ↳ Setzt v auf Reload(v)
            for(int i=0;i<g.Nights;i++)Ok(v.Finish());  // ↳ Wiederholt den Schritt, solange i<g.Nights
            int batch=v.F.Kitchen.Single().Id;Work(v,v.FetchJar(stove,batch));  // ↳ Initialisiert batch mit v.F.Kitchen.Single().Id
            Check(!v.FetchJar(stove,batch).Ok&&v.S.Lots.Single(l=>l.K==key).Until==v.F.Day+g.Keep-1,"Doppelabholung");  // ↳ Prüft „Doppelabholung“
            var finished=v.S.Lots.Single(l=>l.K==key);  // ↳ Initialisiert finished mit den eindeutigen Treffer aus v.S.Lots
            Check(finished.Q==quote.OutputGrade&&finished.Cultivar==quote.Origin&&(key!="apfelmus"||finished.Q==2),"Güte und Herkunft");  // ↳ Prüft „Güte und Herkunft“
            sale=v.Offer(v.Market.Id,key,finished.Q,1)!;  // ↳ Setzt sale auf v.Offer(v.Market.Id,key,finished.Q,1)!
            Ok(v.Ship(sale));v.Advance(.2);v=Reload(v);v.Advance(100);v=Reload(v);  // ↳ Ruft Ok mit v.Ship(sale) auf
            Check(v.F.Money==start-due-g.Cost+sale.Price&&v.F.Amount(key)==0&&!v.Ship(sale).Ok,"Verkauf");  // ↳ Prüft „Verkauf“
            Ok(v.Dismantle(stove));v=Reload(v);  // ↳ Ruft Ok mit v.Dismantle(stove) auf
            Check(v.Packs.Stored==5&&!v.BuyPacks(e.Pack,1).Ok,"Rückbau");  // ↳ Prüft „Rückbau“
            Ok(v.Build("kitchen",new(4,3)));Ok(v.BuyPacks(e.Pack,1));  // ↳ Ruft Ok auf
            Check(Reload(v).Packs.Stored==6,"Wiederaufbau");  // ↳ Prüft „Wiederaufbau“
            Proven.Mark(ContentProof.Orchard,e.Id,"ware."+key,e.Pack);  // ↳ Rezept, Glas und Gebinde sind vom Kauf bis zum Verkauf durchgespielt.
            Console.WriteLine($"OK {e.Name} · {g.Count} Früchte + 2 l + 1 × {e.Pack} · {g.Nights} Nacht/Nächte · {g.Keep} Tage · Handel {Euro.Show(sale.Price)} · Prüfung mit Abbruch und vier Ladepunkten");  // ↳ Gibt $"OK {e.Name} · {g.Count}… aus
        }  // ↳ Ende von Run
        // Baumobst in der Hofküche (BP-034.04): Jede Baumfrucht mit eigenem Rezept wird am Herd verarbeitet. Die geerntete
        // Sorte hebt die Güte, das Glas trägt sie bis zum Verkauf. Äpfel ersetzen eine andere Frucht nicht.
        var cooked=new List<string>();  // ↳ Initialisiert cooked mit ein neues Objekt vom Typ List<string>
        foreach(var (key,e) in db.Recipes.Where(x=>Valley.Content.Goods[x.Key].Input!="apple")){  // ↳ Setzt Run fort
            var g=e.Cooking!;var card=db.Varieties[g.Preferred];var fruit=Valley.FruitOf(card.Id);var good=Valley.Content.Goods[key];  // ↳ Initialisiert g mit e.Cooking!
            Check(good.Input==fruit.Key&&good.Ingredient==fruit.Name&&e.Links.Contains("ware."+fruit.Key)&&good.WeeklyDemand,"Zutat "+key);  // ↳ Prüft good.Input==fruit.Key&&good…
            v=Kitchen();int stove=v.S.Workshops.Single().Id;Plant(v,loc,card.Id);SkillTests.Learn(v,key);  // ↳ Hof mit Küche und Baum, bei einem Hausrezept mit dessen Küchenstufe (BP-070.08).
            for(int i=0;i<160&&v.S.Trees[0].Fruit==0;i++)Next(v);  // ↳ Wiederholt den Schritt, solange i<160&&v.S.Trees[0].Fruit==0
            Check(v.S.Trees[0].Fruit>=g.Count,"Ertrag für "+key);  // ↳ Prüft v.S.Trees[0].Fruit>=g.Count
            Work(v,v.Order("pick",loc));v=Reload(v);  // ↳ Ruft Work auf
            var lot=v.S.Lots.Single();  // ↳ Initialisiert lot mit den eindeutigen Treffer aus v.S.Lots
            Check(lot.K==fruit.Key&&lot.Cultivar==card.Id,"Ernte "+key);  // ↳ Prüft lot.K==fruit.Key&&lot.Cultivar=…
            Ok(v.BuyPacks(e.Pack,1));  // ↳ Ruft Ok mit v.BuyPacks(e.Pack,1) auf
            var apples=Kitchen();Ok(apples.BuyPacks(e.Pack,1));SkillTests.Learn(apples,key);  // ↳ Vergleichshof mit Äpfeln, bei einem Hausrezept mit dessen Küchenstufe.
            apples.F.Bag["apple"][lot.Q]=g.Count;  // ↳ Setzt apples.F.Bag["apple"][lot.Q] auf g.Count
            apples.S.Lots.Add(new(apples.F.Next++,"apple",lot.Q,g.Count,apples.F.Day,apples.F.Day+Valley.ShelfLife("apple")-1));  // ↳ Ergänzt new(apples.F.Next++,"apple",lot… in apples.S.Lots
            Check(apples.CheckCooking(apples.S.Workshops.Single().Id,key,lot.Q).Block==$"Es fehlen {g.Count} × {fruit.Name} in dieser Güte am Haus.","Fremde Frucht "+key);  // ↳ Prüft apples.CheckCooking(apples.S…
            var scant=Kitchen();Ok(scant.BuyPacks(e.Pack,1));SkillTests.Learn(scant,key);  // ↳ Dritter Hof, dem genau eine Frucht der eigenen Art fehlt (BP-105.06).
            scant.F.Bag[fruit.Key][lot.Q]=g.Count-1;scant.S.Lots.Add(new(scant.F.Next++,fruit.Key,lot.Q,g.Count-1,scant.F.Day,scant.F.Day+Valley.ShelfLife(fruit.Key)-1));  // ↳ Eine Frucht weniger, als das Rezept braucht.
            Check(scant.CheckCooking(scant.S.Workshops.Single().Id,key,lot.Q).Block==$"Es fehlt 1 × {fruit.Name} in dieser Güte am Haus.","Eine Frucht zu wenig "+key);  // ↳ Vorher „Es fehlen 1 × …“.
            var quote=v.ForecastBatch(key,lot.Q);  // ↳ Initialisiert quote mit v.ForecastBatch(key,lot.Q)
            Check(quote.Origin==card.Id&&quote.OutputGrade==Math.Min(2,lot.Q+1)&&quote.Available==lot.N,"Vorschau "+key);  // ↳ Prüft quote.Origin==card.Id&&quote…
            decimal start=v.F.Money;  // ↳ Initialisiert start mit v.F.Money
            Work(v,v.Prepare(stove,key,lot.Q));v=Reload(v);  // ↳ Ruft Work auf
            Check(v.F.Money==start-g.Cost&&v.S.Lots.Where(l=>l.K==fruit.Key).Sum(l=>l.N)==lot.N-g.Count&&v.Packs.Origins.Single().Value==card.Id,"Ansatz "+key);  // ↳ Prüft v.F.Money==start-g.Cost&&v.S…
            for(int i=0;i<g.Nights;i++)Ok(v.Finish());  // ↳ Wiederholt den Schritt, solange i<g.Nights
            var fetch=v.FetchJar(stove,v.F.Kitchen.Single().Id);  // ↳ Das fertige Glas abholen.
            Check(fetch.Message==$"Ein Glas {good.Name} wird abgeholt.","Abholung · "+fetch.Message);  // ↳ Das Glas trägt das Verb, auch bei Trockenpflaumen (bis zum 23.12. „Trockenpflaumen wird abgeholt.“).
            Work(v,fetch);v=Reload(v);  // ↳ Abholen bis zum Lager, dann laden.
            var jar=v.S.Lots.Single(l=>l.K==key);  // ↳ Initialisiert jar mit den eindeutigen Treffer aus v.S.Lots
            Check(jar.Cultivar==card.Id&&jar.Q==quote.OutputGrade&&jar.Until==v.F.Day+g.Keep-1,"Glas "+key);  // ↳ Prüft jar.Cultivar==card.Id&&jar.Q=…
            sale=v.Offer(v.Market.Id,key,jar.Q,1)!;decimal cash=v.F.Money;  // ↳ Setzt sale auf v.Offer(v.Market.Id,key,jar.Q,1)!
            Work(v,v.Ship(sale));v=Reload(v);  // ↳ Ruft Work auf
            Check(v.F.Money==cash+sale.Price&&v.F.Amount(key)==0,"Verkauf "+key);  // ↳ Prüft v.F.Money==cash+sale.Price&&v.F…
            cooked.Add($"{e.Name} aus {card.Name} {Euro.Show(sale.Price)}");  // ↳ Ergänzt $"{e.Name} aus {card.Name} {Euro… in cooked
            Proven.Mark(ContentProof.Orchard,e.Id,"ware."+key,e.Pack);  // ↳ Rezept, Glas und Gebinde sind von der eigenen Ernte bis zum Verkauf durchgespielt.
        }  // ↳ Ende von Run
        FruitYear();  // ↳ Stellt den echten Verkäufen das unbeeinflusste Marktjahr gegenüber.
        Console.WriteLine($"OK Baumobst in der Hofküche · {string.Join(", ",cooked)} · Ernte mit Sorte, Ansatz, Nächte am Herd, Glas mit Sorte und Güte, „Ein Glas … wird abgeholt.“, Laden, Verkauf, Äpfel als Ersatz abgelehnt");  // ↳ Nennt jedes Rezept aus eigener Baumfrucht samt Abholung und Verkauf.
        int proofs=Proven.Settle(ContentProof.Orchard);  // ↳ Vergleicht die Testnachweise im Katalog mit den durchgespielten Karten.
        Console.WriteLine($"OK TESTNACHWEIS OBST · {proofs} Katalogkarten aus Handstart, Bestäubung, Obstbäumen und Hofküche, jede einzeln durchgespielt");  // ↳ Meldet die Zahl der belegten Karten.
    }  // ↳ Ende von Run
    static void FruitYear(){  // ↳ Vergleicht die echten Tagespreise über vier vollständige Jahreszeiten ohne Eingriff in den Handel.
        var v=Kitchen();int days=v.F.Options.Length*4;  // ↳ Der Kontrollhof hat weder Ernte noch Verkauf, die Marktregeln bleiben aktiv.
        string[] products=["pflaumenkonfituere","trockenpflaumen","aprikosenmus","pfirsichkompott","granatapfelgelee"];  // ↳ Alle fünf zusätzlichen Absatzwege müssen verfügbar sein.
        var spans=products.ToDictionary(k=>k,k=>new List<decimal>());  // ↳ Die Spanne bezieht sich nur auf dieses Jahr und Güte A.
        for(int day=1;day<=days;day++){  // ↳ Vergleicht jeden Tag vor der nächsten Marktabrechnung.
            if(day==days/2)v=Reload(v);  // ↳ Auch nach dem Laden müssen Rezept und Gebindepreise zusammenpassen.
            var state=ValleyStore.Encode(v);  // ↳ Eine reine Vorschau darf weder Gebinde noch Wasser noch Geld beanspruchen.
            foreach(string key in products){  // ↳ Ein Rohstoff kann mehrere Rezepte mit unterschiedlichen Kosten haben.
                var card=Valley.Library.Recipes[key];var spec=card.Cooking!;  // ↳ Liest die im Spiel hinterlegten Verbrauchsmengen.
                string raw=Valley.FruitOf(spec.Preferred).Key;  // ↳ Die Baumart bestimmt die einzig zulässige Zutat.
                decimal fresh=Enumerable.Range(0,spec.Count).Sum(n=>v.Game.Price(raw,1,n));  // ↳ Jedes Stück berücksichtigt den tatsächlichen Mengenabschlag.
                decimal vessel=Valley.Library.Packaging[card.Pack].Container!.Price;  // ↳ Ein leeres Glas zum Einzelpreis, ohne Gebinderabatt.
                decimal jar=v.Game.Price(key,1);var plan=v.ForecastBatch(key,1);  // ↳ Beide Seiten vergleichen Güte A ohne Bonus für eine gelagerte Sorte.
                Check(plan.OutputGrade==1&&plan.RawValue==fresh&&plan.ProductValue==jar&&plan.Margin==jar-fresh-vessel-spec.Cost,  // ↳ Der Vergleich zählt nur Herdkosten und Gebinde zur Verarbeitung.
                    $"Tagesvergleich {key} an Tag {day}");  // ↳ Die Meldung grenzt bei Abweichung den betroffenen Artikel ein.
                spans[key].Add(jar);  // ↳ Tatsächlicher Marktpreis eines fertigen Glases, keine Umsatzprognose.
            }  // ↳ Ende der fünf Berechnungen auf demselben Hof.
            Check(state.SequenceEqual(ValleyStore.Encode(v)),"Jahresvergleich ohne Buchung");  // ↳ Die Anschauung muss den Spielstand unverändert lassen.
            Ok(v.Finish());  // ↳ Erst der Tageswechsel bewegt die Preise.
        }  // ↳ Am Ende ist der erste Tag des Folgejahres erreicht.
        Check(v.F.Year==2&&spans.Values.All(p=>p.Count==days&&p.Min()<p.Max()),"Vollständiges Marktjahr mit wechselnden Tagespreisen");  // ↳ Ein konstanter Ersatzwert genügt nicht.
        Console.WriteLine($"OK OBSTJAHR · {days} Tage, Handel ohne Sortenbonus, je Glas · "+string.Join(" · ",spans.Select(p=>$"{Valley.Content.Goods[p.Key].Name} {Euro.Show(p.Value.Min())} bis {Euro.Show(p.Value.Max())}")));  // ↳ Dokumentiert die tatsächlich beobachteten Jahresgrenzen.
    }  // ↳ Die vorhandene Langzeitprobe für Apfelsorten bleibt getrennt.
    public static void Years(int years){  // ↳ Definiert die Aktion Years
        if(years is <1 or >100)throw new ArgumentOutOfRangeException(nameof(years));  // ↳ Lehnt die Eingabe mit ArgumentOutOfRangeException ab, falls years is <1 or >100
        foreach(string variant in new[]{"discovery","cox","grieve","bramley"}){  // ↳ Verarbeitet jedes variant aus new[]{"discovery","cox","grieve"…
            var v=Kitchen();int stove=v.S.Workshops.Single().Id;  // ↳ Initialisiert v mit Kitchen()
            Cell a=new(-4,1),b=new(1,1);  // ↳ Legt a, b vom Typ Cell an
            string partner="grieve";  // ↳ Initialisiert partner mit "grieve"
            Plant(v,a,"sort."+variant);Plant(v,b,"sort."+partner);  // ↳ Ruft Plant auf
            var baseline=ValleyStore.Encode(v);  // ↳ Initialisiert baseline mit ValleyStore.Encode(v)
            foreach(string market in new[]{"frisch","küche"}){  // ↳ Verarbeitet jedes market aus new[]{"frisch","küche"}
                v=ValleyStore.Decode(baseline);  // ↳ Setzt v auf ValleyStore.Decode(baseline)
                decimal balance=v.F.Money,revenue=0,cost=0;int fruit=0,jars=0,raw=0,used=0;  // ↳ Legt balance, revenue, cost vom Typ decimal an
                var clock=Stopwatch.StartNew();  // ↳ Initialisiert clock mit Stopwatch.StartNew()
                void Sell(string k){  // ↳ Definiert die lokale Funktion Sell
                    while(v.F.Amount(k)>0){  // ↳ Wiederholt den Block, solange v.F.Amount(k)>0
                        var t=v.Offer(v.Market.Id,k,v.S.Lots.First(l=>l.K==k).Q,6);  // ↳ Initialisiert t mit v.Offer(v.Market.Id,k,v.S.Lots.First(l=>l…
                        if(t==null)break;  // ↳ Verlässt den aktuellen Fall oder die Schleife, falls t==null
                        Work(v,v.Ship(t));revenue+=t.Price;  // ↳ Ruft Work auf
                    }  // ↳ Ende von while-Schleife
                }  // ↳ Ende von Sell
                for(int d=0;d<56*years;d++){  // ↳ Wiederholt den Schritt, solange d<56*years
                    foreach(var id in v.Stove(stove)!.Ready.Keys.ToList()){  // ↳ Verarbeitet jedes id aus v.Stove(stove)!.Ready.Keys.ToList()
                        string k=v.Pot(id)!.K;Work(v,v.FetchJar(stove,id));Sell(k);  // ↳ Initialisiert k mit v.Pot(id)!.K
                    }  // ↳ Ende von Schleife über v.Stove(stove)!.Ready.Keys…
                    foreach(var at in new[]{a,b}){  // ↳ Verarbeitet jedes at aus new[]{a,b}
                        var tree=v.Fruit(v.At(at)!.Id)!;if(tree.Fruit==0)continue;  // ↳ Initialisiert tree mit v.Fruit(v.At(at)!.Id)!
                        fruit+=tree.Fruit;Work(v,v.Order("pick",at));  // ↳ Ergänzt fruit um tree.Fruit
                    }  // ↳ Ende von Schleife über new[]{a,b}
                    if(market!="frisch"&&v.F.Amount("apple")>1&&v.Stove(stove)!.Batches.Count<3){  // ↳ Führt den Zweig aus, wenn market!="frisch"&&v.F.Amount("apple"…
                        var batch=Valley.Library.Recipes.Keys.Select(k=>v.ForecastBatch(k,1)).Where(p=>p.Available>=p.Recipe.Cooking!.Count&&p.Margin>0)  // ↳ Initialisiert batch mit den ersten Treffer oder den Standardwert aus Valley.Library.Recipes…
                            .OrderByDescending(p=>p.PerNight).FirstOrDefault();  // ↳ Ergänzt die Argumente von Valley.Library.Recipes.Keys…
                        if(batch!=null){  // ↳ Führt den Zweig aus, wenn batch!=null
                            if(batch.NeedPurchase)Ok(v.BuyPacks(batch.Vessel.Id,6));  // ↳ Ruft Ok auf, falls batch.NeedPurchase
                            var g=batch.Recipe.Cooking!;  // ↳ Initialisiert g mit batch.Recipe.Cooking!
                            Work(v,v.Prepare(stove,batch.Recipe.Key,1));cost+=g.Cost;used+=g.Count;jars++;  // ↳ Ruft Work auf
                        }  // ↳ Ende von Bedingung batch!=null
                    }  // ↳ Ende von Bedingung market!="frisch"&&v.F.Amount…
                    raw+=v.F.Amount("apple");Sell("apple");  // ↳ Ergänzt raw um v.F.Amount("apple")
                    Next(v);  // ↳ Ruft Next mit v auf
                    Check(v.F.Money==balance+revenue-cost-v.Packs.Paid&&v.Packs.Used.Values.Sum()==jars&&fruit==raw+used,"Bilanz "+d);  // ↳ Prüft v.F.Money==balance…
                    if(d%56==55)v=Reload(v);  // ↳ Setzt v auf Reload(v), falls d%56==55
                }  // ↳ Ende von Zählschleife
                int bytes=ValleyStore.Encode(v).Length;  // ↳ Initialisiert bytes mit ValleyStore.Encode(v).Length
                Console.WriteLine(JsonSerializer.Serialize(new{variant,partner,market,years,fruit,raw,used,jars,revenue,cost,packaging=v.Packs.Paid,opening=balance,closing=v.F.Money,bytes,elapsedMs=clock.ElapsedMilliseconds}));  // ↳ Gibt JsonSerializer.Serialize… aus
            }  // ↳ Ende von Schleife über new[]{"frisch","küche"}
        }  // ↳ Ende von Schleife über new[]{"discovery","cox"…
        var db=Valley.Library;  // ↳ Initialisiert db mit Valley.Library
        var watch=Stopwatch.StartNew();int hits=0;  // ↳ Initialisiert watch mit Stopwatch.StartNew()
        long allocated=GC.GetAllocatedBytesForCurrentThread();  // ↳ Initialisiert allocated mit GC.GetAllocatedBytesForCurrentThread()
        for(int i=0;i<10000;i++)hits+=db.Search(i%2==0?"Apfel":"Beet",playable:i%3==0).Count();  // ↳ Wiederholt den Schritt, solange i<10000
        Console.WriteLine(JsonSerializer.Serialize(new{queries=10000,entries=db.Cards.Count,hits,elapsedMs=watch.ElapsedMilliseconds,allocatedBytes=GC.GetAllocatedBytesForCurrentThread()-allocated}));  // ↳ Gibt JsonSerializer.Serialize… aus
    }  // ↳ Ende von Years
}  // ↳ Ende von ContentTests
