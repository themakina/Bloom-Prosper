using Bloom;  // ↳ Importiert Bloom
using Tal;  // ↳ Importiert Tal

// Farm chronicle, distinctions, reputation and regular customers (BP-090, BP-094, BP-066).
// Every scenario runs through the public commands of the simulation. Only stock for
// sales is placed directly, the same way the freshness tests supply their counters.
static class ChronicleTests  // ↳ Definiert die Klasse ChronicleTests
{  // ↳ Beginn von ChronicleTests
    static void Check(bool ok,string text){if(!ok)throw new InvalidOperationException("Hofchronik · "+text);}  // ↳ Definiert die Aktion Check
    static void Yes(Result r)=>Check(r.Ok,r.Message);  // ↳ Yes liefert Check(r.Ok,r.Message)
    static void Until(Valley v,Func<bool> ready){  // ↳ Definiert die Aktion Until
        for(int i=0;i<6000&&!ready();i++)v.Advance(.05);  // ↳ Wiederholt den Schritt, solange i<6000&&!ready()
        Check(ready(),"Zeitüberschreitung "+v.Message);  // ↳ Prüft ready()
    }  // ↳ Ende von Until
    static void Work(Valley v,Result r){  // ↳ Definiert die Aktion Work
        Yes(r);Until(v,()=>!v.Busy&&v.Player.Next==null&&v.Helper.Next==null);  // ↳ Ruft Yes mit r auf
    }  // ↳ Ende von Work
    static Valley Reload(Valley v){  // ↳ Definiert Reload mit Rückgabetyp Valley
        byte[] raw=ValleyStore.Encode(v);  // ↳ Initialisiert raw mit ValleyStore.Encode(v)
        var w=ValleyStore.Decode(raw);  // ↳ Initialisiert w mit ValleyStore.Decode(raw)
        Check(raw.SequenceEqual(ValleyStore.Encode(w)),"Speicherprobe");  // ↳ Prüft „Speicherprobe“
        return w;  // ↳ Liefert w
    }  // ↳ Ende von Reload
    static void Reject(Valley v,string what,Action<Valley> damage){  // ↳ Definiert die Aktion Reject
        var w=Reload(v);damage(w);  // ↳ Initialisiert w mit Reload(v)
        try{ValleyStore.Encode(w);}  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
        catch(InvalidDataException e){Check(e.Message.Contains("Hofchronik"),what+" · aus anderem Grund abgewiesen · "+e.Message);return;}  // ↳ Behandelt InvalidDataException
        throw new InvalidOperationException("Hofchronik · Manipulation angenommen · "+what);  // ↳ Lehnt die Eingabe mit InvalidOperationException ab
    }  // ↳ Ende von Reject
    static Valley Fixture(string name)=>ValleyStore.Decode(File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory,"Fixtures",name)));  // ↳ Fixture liefert ValleyStore.Decode(File.ReadAllBytes(Path…
    static int Supply(Valley v,string k,int n=1,int grade=1,int keep=0){  // ↳ Definiert Supply mit Rückgabetyp int
        int id=v.F.Next++;  // ↳ Initialisiert id mit v.F.Next++
        Check(v.F.Free(true)>=n,"Testlager");  // ↳ Prüft „Testlager“
        v.F.Bag[k][grade]+=n;  // ↳ Ergänzt v.F.Bag[k][grade] um n
        v.S.Lots.Add(new(id,k,grade,n,v.F.Day,v.F.Day+(keep>0?keep:Valley.ShelfLife(k))-1));return id;  // ↳ Ergänzt new(id,k,grade,n,v.F.Day,v.F.Day… in v.S.Lots
    }  // ↳ Ende von Supply
    static Bulletin[] Honoured(Valley v)=>v.Notices.Where(n=>n.Kind==BulletinKind.Honour).ToArray();  // ↳ Honoured liefert ein Array aus v.Notices.Where(n=>n.Kind==BulletinKind…
    static bool Entered(Valley v,string id)=>v.Annals.Honours.Any(h=>h.Id==id);  // ↳ Entered liefert ob es einen Treffer in v.Annals.Honours gibt

    // The books decide. Every lasting tier they reach is entered once, and none beyond it.
    static void Consistent(Valley v,string where){  // ↳ Definiert die Aktion Consistent
        var book=v.Annals;  // ↳ Initialisiert book mit v.Annals
        Check(book.Honours.Select(h=>h.Id).Distinct().Count()==book.Honours.Count,where+" · doppelte Auszeichnung");  // ↳ Prüft book.Honours.Select(h=>h.Id)…
        foreach(var t in v.HonourTracks()){  // ↳ Verarbeitet jedes t aus v.HonourTracks()
            int due=t.Tiers.Count(x=>x.Need<=t.Value);  // ↳ Initialisiert due mit t.Tiers.Count(x=>x.Need<=t.Value)
            Check(t.Track.Lasting?t.Earned==due:t.Earned>=due,where+" · Stufen "+t.Track.Key);  // ↳ Prüft t.Track.Lasting?t.Earned==due:t…
            Check(t.Points==t.Tiers.Take(t.Earned).Sum(x=>x.Points)&&t.Progress is >=0 and <=1&&(t.Next==null)==(t.Earned==t.Tiers.Length),where+" · Fortschritt");  // ↳ Prüft t.Points==t.Tiers.Take(t.Earned)…
        }  // ↳ Ende von Schleife über v.HonourTracks()
        var fame=v.Standing();  // ↳ Initialisiert fame mit v.Standing()
        int points=book.Honours.Sum(h=>HonourBook.ById[h.Id].Points);  // ↳ Initialisiert points mit die Summe für book.Honours
        Check(fame.Points==points&&fame.Honours==book.Honours.Count&&fame.Total==HonourBook.All.Count&&fame.Rank==HonourBook.Rank(points)&&  // ↳ Prüft fame.Points==points&&fame…
            fame.Title==HonourBook.Ranks[fame.Rank].Title&&fame.Floor<=points&&(fame.Ceiling==0?fame.Next=="":points<fame.Ceiling),where+" · Ansehen");  // ↳ Verknüpft die Teilausdrücke mit ==
    }  // ↳ Ende von Consistent
    // Independent sum of one farm year from the daily reports.
    static YearPage Count(Valley v,int year){  // ↳ Definiert Count mit Rückgabetyp YearPage
        var days=v.F.Reports.Where(r=>r.Year==year).ToArray();  // ↳ Initialisiert days mit ein Array aus v.F.Reports.Where(r=>r.Year==year)
        var crops=days.SelectMany(r=>r.Log.Harvest).GroupBy(e=>e.Key).Select(g=>(key:g.Key,n:g.Sum(e=>e.Value))).Where(x=>x.n>0)  // ↳ Initialisiert crops mit ein Array aus days.SelectMany(r=>r.Log.Harvest).GroupBy…
            .OrderByDescending(x=>x.n).ThenBy(x=>x.key,StringComparer.Ordinal).ToArray();  // ↳ Ergänzt die Argumente von days.SelectMany(r=>r.Log…
        return new(year,days.Sum(r=>r.Log.Harvest.Values.Sum()),days.Sum(r=>r.Log.Sales.Values.Sum()),days.Sum(r=>r.Plus),days.Sum(r=>r.Minus),  // ↳ Liefert eine neue Instanz mit (year,days.Sum(r=>r.Log.Harvest.Values.Sum…
            days.Sum(r=>r.Log.Grades[2]),crops.Length==0?"":crops[0].key,crops.Length==0?0:crops[0].n,days.Length==0?0:days.Max(r=>r.Profit));  // ↳ Übergibt days.Sum(r=>r.Log.Grades[2])
    }  // ↳ Ende von Count

    static void Catalogue(){  // ↳ Definiert die Aktion Catalogue
        var all=HonourBook.All;  // ↳ Initialisiert all mit HonourBook.All
        Check(all.Count==153&&HonourBook.Tracks.Count==43&&HonourBook.Total==496&&all.Sum(h=>h.Points)==496&&  // ↳ Prüft „Umfang“ mit Nachbarschaft, Heimatkunde (BP-093.03, vier Stufen seit BP-093.04) den vier Wertungen für Tiere und Umland (BP-094.16), Fundstücken und Sammlungen (BP-012.02).
            all.Select(h=>h.Id).Distinct().Count()==153&&all.Select(h=>h.Title).Distinct().Count()==153,"Umfang");  // ↳ Dazu die vier Stufen der Dorfprojekte (BP-088.05) und der Fischarten (BP-047.14).
        foreach(var (key,tiers) in HonourBook.ByTrack){  // ↳ Setzt Catalogue fort
            Check(tiers.Length is >=2 and <=5,"Stufenzahl "+key);  // ↳ Prüft tiers.Length is >=2 and <=5
            for(int i=0;i<tiers.Length;i++)  // ↳ Wiederholt den Schritt, solange i<tiers.Length
                Check(tiers[i].Tier==i&&tiers[i].Id==$"{key}_{i+1}"&&tiers[i].Track.Key==key&&tiers[i].Text.EndsWith('.')&&  // ↳ Prüft tiers[i].Tier==i&&tiers[i].Id=…
                    (i==0||tiers[i].Need>tiers[i-1].Need&&tiers[i].Points>=tiers[i-1].Points),"Stufenfolge "+key);  // ↳ Ergänzt die Argumente von Check
        }  // ↳ Ende von Catalogue
        // The highest tiers stay within what the valley really offers.
        var v=Valley.Create(263);  // ↳ Initialisiert v mit Valley.Create(263)
        int produce=Valley.Content.Goods.Keys.Count(k=>!Valley.Content.Recipe(k));  // ↳ Initialisiert produce mit Valley.Content.Goods.Keys.Count(k=>!Valley…
        Check(HonourBook.ByTrack["vielfalt"][^1].Need<=produce&&produce==89,"Vielfalt und Erzeugnisse");  // ↳ 56 Erzeugnisse aus Garten, Obst, Stall und Teich, dazu Honig, Wachs und Kerzen aus der Imkerei, Ziegenmilch, Käse, Joghurt, Wolle und Garn der Weidetiere, Kuhmilch der Rinder (BP-051.03) sowie fünfzehn Funde aus dem Umland (BP-093.01, vier vom Talhang seit BP-093.04, fünf Fischarten seit BP-047.14) und neun Räucherfische aus der Räucherkammer (BP-047.13).
        Check(HonourBook.ByTrack["land"][^1].Need==v.S.Land.Count(p=>p.Owner==0||p.Price>0),"Hofgröße und Flurkarte");  // ↳ Prüft „Hofgröße und Flurkarte“
        Check(HonourBook.ByTrack["stamm"][^1].Need==v.Buyers.Count()&&HonourBook.ByTrack["treue"][^1].Need==v.Buyers.Count(),"Haushalte");  // ↳ Prüft „Haushalte“
        var plants=Spec.All.Keys.Where(k=>Valley.Plannable(k)&&Chronicle.Facility(k)).ToArray();  // ↳ Planbare Anlagen der Wertung, auch Bienenstand, Offenstall und Räucherkammer außerhalb des Baumenüs.
        Check(plants.Length==12&&plants.Contains("hive")&&plants.Contains(Pasture.Kind)&&plants.Contains(Smokery.Kind)&&Spec.All.Keys.Where(Chronicle.Facility).All(Valley.Plannable)&&  // ↳ Jede Anlage der Wertung lässt sich bauen.
            Spec.All.Keys.Where(k=>Valley.Plannable(k)&&k is not ("path" or "fence" or "lamp")).All(Chronicle.Facility)&&  // ↳ Umgekehrt zählt jeder planbare Bau außer Weg, Zaun und Laterne, so fehlt ein neuer Bau nicht wieder in der Wertung.
            HonourBook.Tracks.Single(t=>t.Key=="ausbau").Limit==plants.Length&&HonourBook.ByTrack["ausbau"][^1].Need<=plants.Length,"Anlagen");  // ↳ Grenze der Wertung gleich der Zahl der Anlagen.
        Check(HonourBook.ByTrack["region"][^1].Need==RegionHistory.Finds.Length,"Heimatkunde und Orte der Region");  // ↳ Die höchste Stufe verlangt alle Orte der Geschichte der Region (BP-093.03).
        Check(HonourBook.ByTrack["fund"][^1].Need==Relics.Items.Length&&HonourBook.ByTrack["sammlung"][^1].Need==Relics.Collections,"Fundstücke und Sammlungen");  // ↳ Die höchsten Stufen verlangen alle Fundstücke und alle elf Sammlungen (BP-012.02).
        // Eine Stufe, die alles verspricht, verlangt auch alles. Bis zum 23.12. versprachen „Alles, was das Tal hergibt“ alle Erzeugnisse
        // bei 22 von 78 und „Vollständiger Betrieb“ alle Anlagen bei 8 von 12, weil Katalog und Bauplan seitdem gewachsen sind.
        var whole=new Dictionary<string,int>{["vielfalt"]=produce,["land"]=v.S.Land.Count(p=>p.Owner==0||p.Price>0),["stamm"]=v.Buyers.Count(),["treue"]=v.Buyers.Count(),  // ↳ Ganze Menge je Wertung, soweit es eine gibt.
            ["ausbau"]=plants.Length,["region"]=RegionHistory.Finds.Length,["klassen"]=ShowBook.Classes.Count,["anliegen"]=StoryCatalogue.Pleas,  // ↳ Anlagen, Orte, Schauklassen und Anliegen der Talgeschichte.
            ["fund"]=Relics.Items.Length,["sammlung"]=Relics.Collections,  // ↳ Alle Fundstücke und alle Sammlungen aus verlassenen Orten (BP-012.02).
            ["dorf"]=Valley.ProjectCatalog.Count,  // ↳ Alle sieben Vorhaben des Dorfrats (BP-088.05), „Seele des Dorfes“ verlangt jedes davon.
            ["fischarten"]=Fishery.Species.Length+Outskirts.Goods.Count(g=>g.Place==Outskirts.Brook)};  // ↳ Alle neun Fischarten aus Teich, Dorfsee, Talbach und Auensee (BP-047.14).
        string[] allWords=["Alle","alle","allen","Alles","alles","ganze","ganzen","jede","jeder","jedem","jeden"];  // ↳ Wörter, mit denen eine Stufe die ganze Menge verspricht.
        // In der Wertung Sammlungen zählt jede vollständige Sammlung einmal. „Eine ganze Sammlung, etwa alle Ansichtskarten“ und „Fünf Sammlungen
        // vollständig“ beschreiben die einzelne Sammlung. Dort verspricht nur eine Stufe, deren Text mit „Alle“ beginnt, die ganze Wertung.
        bool Promises(HonourDef h)=>h.Track.Key=="sammlung"?h.Text.StartsWith("Alle "):$"{h.Title} {h.Text}".Split([' ',',','.'],StringSplitOptions.RemoveEmptyEntries).Any(w=>allWords.Contains(w)||w.StartsWith("Vollständig",StringComparison.OrdinalIgnoreCase));  // ↳ Auch „Vollständiger“ zählt, bei den Sammlungen nur „Alle elf Sammlungen“.
        var promises=all.Where(Promises).ToArray();  // ↳ Heute neun Stufen, etwa „Alle vier Haushalte“, „In allen sieben Schauklassen“, „Alle 70 Fundstücke“, „Alle sieben Vorhaben des Dorfrats“ und „Alle neun Fischarten des Tals“.
        Check(promises.Length>=6&&promises.All(h=>whole.TryGetValue(h.Track.Key,out int most)&&h.Need==most),  // ↳ Jede dieser Stufen verlangt genau die ganze Menge ihrer Wertung.
            "Alles heißt alles · "+string.Join(", ",promises.Where(h=>!whole.TryGetValue(h.Track.Key,out int most)||h.Need!=most).Select(h=>h.Id)));  // ↳ Nennt die Stufe, die mehr verspricht, als sie verlangt.
        // Streuobst zählt die Früchte aller Obstbäume (BP-034.03). Einheit, Titel und Texte nennen darum keine einzelne Obstart. Bis zum 23.12.
        // hießen die Stufen „Erster Apfel“, „100 Äpfel gepflückt“ und „Apfelreich“, obwohl auch jede Kirsche zählte.
        string[] fruitWords=[..Valley.TreeFruits.SelectMany(t=>new[]{t.Name,t.Plural})];  // ↳ Namen aller Baumfrüchte in Einzahl und Mehrzahl.
        Check(HonourBook.Tracks.Single(t=>t.Key=="obst") is {Unit:"Früchte",One:"Frucht"}&&  // ↳ Fortschritt etwa „Streuobst · 37 / 100 Früchte“.
            HonourBook.ByTrack["obst"].All(h=>!fruitWords.Any(w=>$"{h.Title} {h.Text}".Contains(w))),"Streuobst für alle Obstarten");  // ↳ Keine Stufe nennt Apfel, Kirsche oder eine andere einzelne Frucht.
        var ranks=HonourBook.Ranks;  // ↳ Initialisiert ranks mit HonourBook.Ranks
        Check(ranks.Length==7&&ranks[0].Points==0&&ranks[^1].Points<HonourBook.Total&&ranks.Zip(ranks.Skip(1)).All(p=>p.First.Points<p.Second.Points),"Ränge");  // ↳ Prüft „Ränge“
        for(int points=0;points<=HonourBook.Total;points++){  // ↳ Wiederholt den Schritt, solange points<=HonourBook.Total
            int rank=HonourBook.Rank(points);  // ↳ Initialisiert rank mit HonourBook.Rank(points)
            Check(ranks[rank].Points<=points&&(rank==6||points<ranks[rank+1].Points),"Rangschwelle");  // ↳ Prüft „Rangschwelle“
        }  // ↳ Ende von Zählschleife
        Check(HonourBook.Rank(7)==0&&HonourBook.Rank(8)==1&&HonourBook.Rank(169)==4&&HonourBook.Rank(170)==5&&HonourBook.Rank(249)==5&&HonourBook.Rank(250)==6,"Rangwechsel");  // ↳ Prüft „Rangwechsel“
        // A new farm starts empty and the look into the book writes nothing.
        byte[] fresh=ValleyStore.Encode(v);  // ↳ Initialisiert fresh mit ValleyStore.Encode(v)
        var fame=v.Standing();  // ↳ Initialisiert fame mit v.Standing()
        Check(v.Annals is {Since:1,Honours.Count:0,Years.Count:0,Records.Count:0,Patrons.Count:0,Known:153}&&fame is {Points:0,Rank:0,Title:"Neuer Hof",Ceiling:8,Next:"Bekannter Garten"}&&  // ↳ Prüft „Leere Chronik“
            v.HonourTracks().All(t=>t.Earned==0&&t.Progress==0)&&v.ChronicleLines().Single() is {Kind:"Hof",Day:1,Title:"Hof gegründet"}&&  // ↳ Ruft v.HonourTracks().All auf
            v.RunningYear() is {Year:1,Harvest:0,Sold:0}&&fresh.SequenceEqual(ValleyStore.Encode(v)),"Leere Chronik");  // ↳ Ruft v.RunningYear auf
        var way=v.Possibilities().Single(o=>o.Key=="chronicle");  // ↳ Initialisiert way mit den eindeutigen Treffer aus v.Possibilities()
        Check(way.Go==Destination.ShowChronicle&&way.Ready&&way.Detail.StartsWith("Ansehen 0 · Neuer Hof. 0 von 153 Auszeichnungen")&&way.Detail.Contains("keine Pflichtaufgaben"),"Wegweiser");  // ↳ Prüft „Wegweiser“
        Console.WriteLine($"OK Auszeichnungskatalog · {all.Count} Auszeichnungen in {HonourBook.Tracks.Count} Wertungen · {HonourBook.Total} Punkte Ansehen · {ranks.Length} Ränge · Höchststufen gegen Erzeugnisse, Flurkarte, Haushalte, Baupläne, Orte der Region und Fundstücke geprüft · {promises.Length} Stufen, die alles versprechen, verlangen alles · Streuobst nennt keine einzelne Obstart");  // ↳ Gibt $"OK Auszeichnungskatalog · {all… aus
    }  // ↳ Ende von Catalogue

    // From the bare field to the first entries, with the notices a player would see.
    static Valley FirstSeason(){  // ↳ Definiert FirstSeason mit Rückgabetyp Valley
        var v=Valley.Create(263);  // ↳ Initialisiert v mit Valley.Create(263)
        v.BeginObserving();  // ↳ Ruft v.BeginObserving auf
        var at=new Cell(0,0);  // ↳ Initialisiert at mit ein neues Objekt vom Typ Cell
        Work(v,v.Order("hoe",at));Work(v,v.Order("sow",at,"radish"));  // ↳ Ruft Work auf
        Check(v.Observe()?.Kind!=BulletinKind.Honour&&v.Annals.Honours.Count==0,"Arbeit allein zeichnet nicht aus");  // ↳ Prüft „Arbeit allein zeichnet nicht aus“
        for(int i=0;i<6&&!v.F.Tiles.Single().Ready;i++){  // ↳ Wiederholt den Schritt, solange i<6&&!v.F.Tiles.Single().Ready
            if(!v.Game.Wet(v.F.Tiles.Single()))Work(v,v.Order("water",at));  // ↳ Ruft Work auf, falls !v.Game.Wet(v.F.Tiles.Single())
            Yes(v.Finish());v.Observe();  // ↳ Ruft Yes mit v.Finish() auf
        }  // ↳ Ende von Zählschleife
        decimal cash=v.F.Money;int day=v.F.Day;  // ↳ Initialisiert cash mit v.F.Money
        Work(v,v.Order("harvest",at));  // ↳ Ruft Work auf
        var note=v.Observe();  // ↳ Initialisiert note mit v.Observe()
        var first=v.Annals.Honours.First();  // ↳ Initialisiert first mit v.Annals.Honours.First()
        Check(first==new Honour("ernte_1",day,1)&&v.F.Money==cash&&v.Stock==1,"Erste Ernte mit Tag und Beleg, ohne Geld");  // ↳ Prüft „Erste Ernte mit Tag und Beleg, ohne Geld“
        Check(Honoured(v).Any(n=>n.Text.StartsWith("Auszeichnung · Erste Ernte · ")&&n.Text.EndsWith("Ansehen 1.")&&n is {Path:"chronicle",Day:var d,Read:false}&&d==day)&&note!=null,"Meldung zur ersten Ernte");  // ↳ Prüft „Meldung zur ersten Ernte“
        Consistent(v,"erste Ernte");  // ↳ Ruft Consistent auf
        int quality=Enumerable.Range(0,3).Single(q=>v.F.Stock("radish",q)==1);  // ↳ Initialisiert quality mit den eindeutigen Treffer aus Enumerable.Range(0,3)
        Check(Entered(v,"guete_1")==(quality==2),"Güte nur für Premium");  // ↳ Prüft „Güte nur für Premium“
        // The entry is permanent: the same deed never counts twice, also after loading.
        int notes=Honoured(v).Length,entries=v.Annals.Honours.Count;  // ↳ Legt notes, entries vom Typ int an
        v=Reload(v);v.BeginObserving();  // ↳ Setzt v auf Reload(v)
        Check(v.Observe()==null&&Honoured(v).Length==notes&&v.Annals.Honours.Count==entries,"Nach dem Laden einmal");  // ↳ Prüft „Nach dem Laden einmal“
        var offer=v.Offer(v.Market.Id,"radish",quality,1)!;  // ↳ Initialisiert offer mit v.Offer(v.Market.Id,"radish",quality,1)!
        int buyer=offer.Buyer;  // ↳ Initialisiert buyer mit offer.Buyer
        Work(v,v.Ship(offer));v.Observe();  // ↳ Ruft Work auf
        Check(Entered(v,"absatz_1")&&v.Annals.Honours.Single(h=>h.Id=="absatz_1") is {Proof:1} sold&&sold.Day==v.F.Day&&  // ↳ Prüft „Erster Verkauf und größte Übergabe“
            v.Annals.Records["verkauf"]==new Mark(offer.Price,v.F.Day)&&v.F.Money==cash+offer.Price,"Erster Verkauf und größte Übergabe");  // ↳ Verknüpft die Teilausdrücke mit ==
        Check(v.PatronOf(buyer) is {Days:1,Units:1,Letdowns:0,Earned:0} guest&&guest.Paid==offer.Price&&guest.Since==v.F.Day&&v.Loyalty(buyer)==0&&  // ↳ Prüft „Erster Einkauf im Kundenbuch“
            v.Buyers.Where(a=>a.Id!=buyer).All(a=>v.PatronOf(a.Id)==null),"Erster Einkauf im Kundenbuch");  // ↳ Ruft All auf
        Check(Honoured(v).Count(n=>n.Text.Contains("Erster Verkauf"))==1,"Meldung zum ersten Verkauf");  // ↳ Prüft „Meldung zum ersten Verkauf“
        Consistent(v,"erster Verkauf");  // ↳ Ruft Consistent auf
        Console.WriteLine($"OK Erste Einträge · Ernte an Tag {day} und Verkauf an Tag {v.F.Day} je einmal mit Tag und Beleg · {Honoured(v).Length} Meldungen · keine Gutschrift, keine Wiederholung nach dem Laden");  // ↳ Gibt $"OK Erste Einträge · Ernte an… aus
        return v;  // ↳ Liefert v
    }  // ↳ Ende von FirstSeason

    static void Silence(){  // ↳ Definiert die Aktion Silence
        // Muted notices leave the entries untouched.
        var v=Valley.Create(263);  // ↳ Initialisiert v mit Valley.Create(263)
        foreach(var kind in Enum.GetValues<BulletinKind>())v.SetBulletins(kind,false);  // ↳ Verarbeitet jedes kind aus Enum.GetValues<BulletinKind>()
        v.BeginObserving();  // ↳ Ruft v.BeginObserving auf
        var at=new Cell(0,0);  // ↳ Initialisiert at mit ein neues Objekt vom Typ Cell
        Work(v,v.Order("hoe",at));Work(v,v.Order("sow",at,"radish"));  // ↳ Ruft Work auf
        for(int i=0;i<6&&!v.F.Tiles.Single().Ready;i++){  // ↳ Wiederholt den Schritt, solange i<6&&!v.F.Tiles.Single().Ready
            if(!v.Game.Wet(v.F.Tiles.Single()))Work(v,v.Order("water",at));  // ↳ Ruft Work auf, falls !v.Game.Wet(v.F.Tiles.Single())
            Yes(v.Finish());v.Observe();  // ↳ Ruft Yes mit v.Finish() auf
        }  // ↳ Ende von Zählschleife
        Work(v,v.Order("harvest",at));v.Observe();  // ↳ Ruft Work auf
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        Check(Entered(v,"ernte_1")&&v.Notices.Count==0&&!v.BulletinEnabled(BulletinKind.Honour),"Stumm geschaltet");  // ↳ Prüft „Stumm geschaltet“
        v.SetBulletins(BulletinKind.Honour,true);  // ↳ Ruft v.SetBulletins auf
        Check(v.BulletinEnabled(BulletinKind.Honour)&&Reload(v).BulletinEnabled(BulletinKind.Honour),"Wieder eingeschaltet");  // ↳ Prüft „Wieder eingeschaltet“
        // Commands without a work step are entered with the next tick, under the same date.
        var w=Valley.Create(263);w.F.Money=900;w.BeginObserving();  // ↳ Initialisiert w mit Valley.Create(263)
        Yes(w.Build("stand",new(0,5)));  // ↳ Ruft Yes auf
        Check(!Entered(w,"ausbau_1"),"Eintrag erst durch die Simulation");  // ↳ Prüft „Eintrag erst durch die Simulation“
        var late=Reload(w);  // ↳ Initialisiert late mit Reload(w)
        w.Advance(0);Yes(late.Finish());  // ↳ Rückt die Simulation um 0 vor
        Check(w.Annals.Honours.Single()==new Honour("ausbau_1",1,1)&&late.Annals.Honours.Single()==new Honour("ausbau_1",1,1),"Gleicher Tag mit und ohne Zwischenschritt");  // ↳ Prüft „Gleicher Tag mit und ohne Zwischenschritt“
        var plot=w.S.Land.First(p=>p.Price>0&&w.Adjacent(p));  // ↳ Initialisiert plot mit w.S.Land.First(p=>p.Price>0&&w.Adjacent(p)…
        Yes(w.BuyLand(plot.Key));w.Advance(0);  // ↳ Ruft Yes mit w.BuyLand(plot.Key) auf
        Check(w.Annals.Honours.Last()==new Honour("land_1",1,2)&&w.Observe()!=null&&Honoured(w).Length==2,"Flurstück");  // ↳ Prüft „Flurstück“
        Yes(w.Dismantle(w.At(new(0,5))!.Id));w.Advance(0);w=Reload(w);  // ↳ Ruft Yes auf
        Check(Entered(w,"ausbau_1")&&w.HonourTracks().Single(t=>t.Track.Key=="ausbau") is {Value:0,Earned:1},"Rückbau nimmt keine Auszeichnung");  // ↳ Prüft „Rückbau nimmt keine Auszeichnung“
        // Bienenstand und Offenstall zählen wie Hofstand und Stall als eigene Anlagen, auch im Meisterbrief.
        Yes(w.Build("hive",new(0,5)));Yes(w.Build(Pasture.Kind,new(-8,6)));w.Advance(0);  // ↳ Zwei Anlagen außerhalb des Baumenüs.
        Check(w.HonourTracks().Single(t=>t.Track.Key=="ausbau").Value==2&&w.MasterStanding().Parts[4].Now=="2 verschiedene Anlagen"&&w.MasterWay("ausbau")=="apple",  // ↳ Beide zählen, der Weg nennt die nächste fehlende Anlage.
            "Bienenstand und Offenstall im Hofausbau");  // ↳ Wertung und Meisterbrief zählen gleich.
        w=Reload(w);  // ↳ Der Stand bleibt speicherbar.
        Console.WriteLine("OK Meldungen und Zeitpunkt · stumm geschaltete Auszeichnungen bleiben eingetragen · Bau und Flurkauf ohne Arbeitsschritt am selben Tag · Rückbau nimmt nichts zurück · Bienenstand und Offenstall zählen im Hofausbau");  // ↳ Gibt "OK Meldungen und Zeitpunkt ·… aus
    }  // ↳ Ende von Silence

    static void Years(){  // ↳ Definiert die Aktion Years
        var v=Fixture("Schaugarten029.bloomtal");  // ↳ Initialisiert v mit Fixture("Schaugarten029.bloomtal")
        // The show garden was saved before the chronicle existed. Its books still prove one full year.
        var book=v.Annals;  // ↳ Initialisiert book mit v.Annals
        int span=4*v.F.Options.Length;  // ↳ Initialisiert span mit 4*v.F.Options.Length
        Check(book.Since==v.F.Day&&v.F.Year==2&&book.Years.Single()==Count(v,1)&&book.Records["jahr"]==new Mark(Count(v,1).Result,span)&&  // ↳ Prüft „Nachtrag aus dem Hofbuch“
            book.Honours.All(h=>h.Day==v.F.Day)&&Entered(v,"jahre_1")&&!Entered(v,"jahre_2"),"Nachtrag aus dem Hofbuch");  // ↳ Ruft book.Honours.All mit h=>h.Day==v.F.Day auf
        Consistent(v,"Schaugarten");  // ↳ Ruft Consistent auf
        v.BeginObserving();  // ↳ Ruft v.BeginObserving auf
        Check(v.Observe()==null&&Honoured(v).Length==0,"Älterer Hof beginnt still");  // ↳ Prüft „Älterer Hof beginnt still“
        var frozen=book.Years[0];  // ↳ Initialisiert frozen mit book.Years[0]
        int pages=1,reloads=0;  // ↳ Legt pages, reloads vom Typ int an
        while(v.F.Year<5){  // ↳ Wiederholt den Block, solange v.F.Year<5
            int year=v.F.Year;  // ↳ Initialisiert year mit v.F.Year
            var running=v.RunningYear();  // ↳ Initialisiert running mit v.RunningYear()
            var today=v.F.Log;  // ↳ Initialisiert today mit v.F.Log
            Check(running.Year==year&&running.Harvest==Count(v,year).Harvest+today.Harvest.Values.Sum()&&running.Income==Count(v,year).Income+today.Gain,"Laufendes Jahr");  // ↳ Prüft „Laufendes Jahr“
            Yes(v.Finish());v.Observe();  // ↳ Ruft Yes mit v.Finish() auf
            if(v.F.Year==year)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls v.F.Year==year
            var page=v.Annals.Years[^1];  // ↳ Initialisiert page mit v.Annals.Years[^1]
            var tier=HonourBook.ByTrack["jahre"].SingleOrDefault(t=>t.Need==year);  // ↳ Initialisiert tier mit HonourBook.ByTrack["jahre"]…
            Check(v.Annals.Years.Count==++pages&&page==Count(v,year)&&page.Year==year&&  // ↳ Prüft v.Annals.Years.Count==+…
                (tier==null||v.Annals.Honours.Single(h=>h.Id==tier.Id)==new Honour(tier.Id,v.F.Day,year)),"Jahresseite "+year);  // ↳ Ergänzt die Argumente von Check
            Check(Honoured(v).Count(n=>n.Text.StartsWith($"Jahr {year} abgeschlossen · ")&&n.Day==v.F.Day)==1,"Meldung zur Jahresseite");  // ↳ Prüft „Meldung zur Jahresseite“
            Check(v.RunningYear() is {Harvest:0,Sold:0,Income:0,Cost:0} blank&&blank.Year==year+1,"Neues Jahr beginnt leer");  // ↳ Prüft „Neues Jahr beginnt leer“
            Consistent(v,"Jahreswechsel");  // ↳ Ruft Consistent auf
            v=Reload(v);v.BeginObserving();reloads++;  // ↳ Setzt v auf Reload(v)
            Check(v.Observe()==null,"Jahresseite nach dem Laden nicht erneut melden");  // ↳ Prüft „Jahresseite nach dem Laden nicht erneut melden“
        }  // ↳ Ende von while-Schleife
        // Year one has long left the rolling reports. Its page stays as bound.
        Check(v.F.Reports.All(r=>r.Year>=3)&&v.Annals.Years[0]==frozen&&v.Annals.Years.Select(y=>y.Year).SequenceEqual([1,2,3,4]),"Alte Seiten bleiben");  // ↳ Prüft „Alte Seiten bleiben“
        var best=v.Annals.Years.Where(y=>y.Result>0).MaxBy(y=>y.Result)!;  // ↳ Initialisiert best mit v.Annals.Years.Where(y=>y.Result>0).MaxBy…
        Check(v.Annals.Records["jahr"]==new Mark(best.Result,best.Year*span),"Bestes Hofjahr");  // ↳ Prüft „Bestes Hofjahr“
        // Search and filter reach every year, newest entry first.
        var lines=v.ChronicleLines();  // ↳ Initialisiert lines mit v.ChronicleLines()
        Check(lines.Count==1+v.Annals.Years.Count+v.Annals.Records.Count+v.Annals.Honours.Count&&  // ↳ Prüft „Zeitleiste“
            lines.Zip(lines.Skip(1)).All(p=>p.First.Day>=p.Second.Day),"Zeitleiste");  // ↳ Ruft All auf
        Check(v.ChronicleLines(year:1).All(l=>l.Year==1)&&v.ChronicleLines(year:1).Any(l=>l.Title=="Jahr 1 abgeschlossen")&&  // ↳ Prüft „Jahresfilter“
            v.ChronicleLines(year:4).Any(l=>l.Title=="Jahr 4 abgeschlossen")&&v.ChronicleLines(year:9).Count==0,"Jahresfilter");  // ↳ Ruft Any mit l=>l.Title=="Jahr 4… auf
        Check(v.ChronicleLines("Radieschen").Any(l=>l.Kind=="Jahresseite"&&l.Year==1)&&v.ChronicleLines("jahresseite").Count==4&&  // ↳ Prüft „Suche über alle Jahre“
            v.ChronicleLines("rekord kasse").Single().Title=="Höchster Kassenstand"&&v.ChronicleLines("Hofjahre").Count(l=>l.Kind=="Auszeichnung")==3&&  // ↳ Verknüpft die Teilausdrücke mit ==
            v.ChronicleLines("xyzzy").Count==0&&v.ChronicleLines("Hofchronik begonnen").Single().Day==book.Since,"Suche über alle Jahre");  // ↳ Verknüpft die Teilausdrücke mit ==
        Console.WriteLine($"OK Jahresseiten · Schaugarten von Tag {book.Since} bis Tag {v.F.Day} · {pages} Seiten gegen unabhängige Tagessummen · {reloads} Ladeproben ohne zweite Meldung · Suche und Jahresfilter über {lines.Count} Einträge");  // ↳ Gibt $"OK Jahresseiten · Schaugarten… aus
    }  // ↳ Ende von Years

    static void OlderSaves(){  // ↳ Definiert die Aktion OlderSaves
        int farms=0,honours=0;  // ↳ Legt farms, honours vom Typ int an
        foreach(string file in Directory.GetFiles(Path.Combine(AppContext.BaseDirectory,"Fixtures"),"*.bloomtal").Order(StringComparer.Ordinal)){  // ↳ Verarbeitet jedes file aus Directory.GetFiles(Path.Combine(AppContext…
            var v=Fixture(Path.GetFileName(file));  // ↳ Initialisiert v mit Fixture(Path.GetFileName(file))
            var book=v.Annals;  // ↳ Initialisiert book mit v.Annals
            Check(v.S.Chronicle!=null&&book.Since==v.F.Day&&book.Honours.All(h=>h.Day==v.F.Day)&&Chronicle.Valid(v.S),"Beginn "+file);  // ↳ Prüft v.S.Chronicle!=null&&book.Since=…
            Consistent(v,"Altstand");  // ↳ Ruft Consistent auf
            v.BeginObserving();  // ↳ Ruft v.BeginObserving auf
            Check(v.Observe()==null&&Honoured(v).Length==0,"Stiller Beginn "+file);  // ↳ Prüft v.Observe()==null&&Honoured(v)…
            var w=Reload(v);  // ↳ Initialisiert w mit Reload(v)
            Check(w.Annals.Honours.SequenceEqual(book.Honours)&&w.Annals.Since==book.Since,"Kein zweiter Beginn "+file);  // ↳ Prüft w.Annals.Honours.SequenceEqual…
            for(int i=0;i<3;i++){Until(w,()=>!w.Busy&&w.Player.Next==null&&w.Helper.Next==null);Yes(w.Finish());}  // ↳ Wiederholt den Schritt, solange i<3
            Consistent(Reload(w),"Altstand nach drei Nächten");  // ↳ Ruft Consistent auf
            farms++;honours+=book.Honours.Count;  // ↳ Erhöht farms um eins
        }  // ↳ Ende von Schleife über Directory.GetFiles(Path…
        // Books of very early versions need not reconcile. The chronicle then begins with
        // what does, and no later night may turn that beginning into an invalid save.
        var old=Fixture("Schaugarten029.bloomtal");  // ↳ Initialisiert old mit Fixture("Schaugarten029.bloomtal")
        int harvested=old.F.Collection.Values.Sum();  // ↳ Initialisiert harvested mit die Summe für old.F.Collection.Values
        old.S.Chronicle=null;old.F.Record["profit"]=0;old.F.Log.Grades[2]=harvested+5;  // ↳ Setzt old.S.Chronicle auf null
        var bare=Chronicle.Begin(old.S);  // ↳ Initialisiert bare mit Chronicle.Begin(old.S)
        Check(Chronicle.Valid(old.S)&&bare is {Records.Count:0,Years.Count:0,Patrons.Count:0,Jars:0}&&bare.Prime==-5&&  // ↳ Prüft „Beginn ohne abgleichbare Bücher“
            Chronicle.Measure(old.S,"guete")==harvested&&Entered(old,"guete_2")&&!Entered(old,"guete_3"),"Beginn ohne abgleichbare Bücher");  // ↳ Verknüpft die Teilausdrücke mit ==
        int nights=0;  // ↳ Initialisiert nights mit 0
        while(old.F.Year<4){Yes(old.Finish());old=Reload(old);nights++;}  // ↳ Wiederholt den Block, solange old.F.Year<4
        Check(old.Annals.Years.Select(y=>y.Year).SequenceEqual([2,3])&&old.Annals.Years[0].Prime>old.Annals.Years[0].Harvest&&  // ↳ Prüft „Folgejahre nach unvollständigem Beginn“
            old.Annals.Prime==harvested&&old.Annals.Records.ContainsKey("kasse"),"Folgejahre nach unvollständigem Beginn");  // ↳ Verknüpft die Teilausdrücke mit ==
        Console.WriteLine($"OK Ältere Spielstände · {farms} Stände ab 0.2.0.6 erhalten ihre Chronik aus Hofbuch und Belegen · {honours} Auszeichnungen nachgetragen · stiller Beginn, kein zweiter Nachtrag · {nights} Nächte nach einem Beginn mit unstimmigen Altbüchern speicherbar");  // ↳ Gibt $"OK Ältere Spielstände ·… aus
    }  // ↳ Ende von OlderSaves

    // Two households buy at the farm stand every day. One of them only ever receives Premium.
    static void Patrons(){  // ↳ Definiert die Aktion Patrons
        var v=Valley.Create(263);v.F.Money=350;  // ↳ Initialisiert v mit Valley.Create(263)
        Yes(v.Build("stand",new(0,5)));  // ↳ Ruft Yes auf
        int stand=v.At(new(0,5))!.Id;  // ↳ Initialisiert stand mit v.At(new(0,5))!.Id
        const int plain=2,choosy=3;  // ↳ Legt plain, choosy vom Typ int an
        v.BeginObserving();  // ↳ Ruft v.BeginObserving auf
        void Sell(int person,int grade){  // ↳ Definiert die lokale Funktion Sell
            Supply(v,"radish",1,grade);  // ↳ Ruft Supply auf
            var bid=v.Bids(stand,"radish",grade,1,0).Single(b=>b.Person==person);  // ↳ Initialisiert bid mit den eindeutigen Treffer aus v.Bids(stand,"radish",grade…
            Check(bid.Accepts&&bid.Loyal==v.Loyalty(person),"Gebot "+bid.Reason);  // ↳ Prüft bid.Accepts&&bid.Loyal==v…
            Work(v,v.Ship(v.PersonalOffer(stand,"radish",grade,1,false,bid.Limit,person)!));  // ↳ Ruft Work auf
        }  // ↳ Ende von Sell
        // The same bid without its history: only the loyalty share may differ.
        void Compare(int person){  // ↳ Definiert die lokale Funktion Compare
            Supply(v,"radish");  // ↳ Ruft Supply auf
            var with=v.Bids(stand,"radish",1,1,0).Single(b=>b.Person==person);  // ↳ Initialisiert with mit den eindeutigen Treffer aus v.Bids(stand,"radish",1,1,0)
            var bare=Reload(v);bare.Annals.Patrons.Remove(person);  // ↳ Initialisiert bare mit Reload(v)
            var without=bare.Bids(stand,"radish",1,1,0).Single(b=>b.Person==person);  // ↳ Initialisiert without mit den eindeutigen Treffer aus bare.Bids(stand,"radish",1,1…
            decimal market=v.Game.Value("radish",1,1);  // ↳ Initialisiert market mit v.Game.Value("radish",1,1)
            int[] factors=Enumerable.Range(1,300).Where(f=>Euro.Round(market*f/100)==without.Limit).ToArray();  // ↳ Initialisiert factors mit ein Array aus Enumerable.Range(1,300).Where(f=>Euro…
            Check(without.Loyal==0&&factors.Length==1&&with.Loyal==v.Loyalty(person)&&with.Limit==Euro.Round(market*(factors[0]+with.Loyal)/100)&&  // ↳ Prüft „Treueanteil im Gebot“
                with.Limit<v.S.People[person].Wallet,"Treueanteil im Gebot");  // ↳ Verknüpft die Teilausdrücke mit <
            v.F.Bag["radish"][1]--;v.S.Lots.RemoveAt(v.S.Lots.Count-1);v.F.Next--;  // ↳ Verringert v.F.Bag["radish"][1] um eins
        }  // ↳ Ende von Compare
        int known=0,regular=0,loyal=0,first=v.F.Day;  // ↳ Legt known, regular, loyal, first vom Typ int an
        for(int n=1;n<=32;n++){  // ↳ Wiederholt den Schritt, solange n<=32
            Sell(plain,1);Sell(choosy,2);v.Observe();  // ↳ Ruft Sell auf
            var a=v.PatronOf(plain)!;var b=v.PatronOf(choosy)!;  // ↳ Initialisiert a mit v.PatronOf(plain)!
            Check(a is {Prime:0,PrimeDays:0}&&a.Days==n&&a.Units==n&&a.Score==n&&a.Since==first&&a.Last==v.F.Day,"Kundenbuch Standardware");  // ↳ Prüft „Kundenbuch Standardware“
            Check(b.Days==n&&b.Prime==n&&b.PrimeDays==n&&b.Score==2*n&&b.PrimeLast==v.F.Day,"Kundenbuch Premium");  // ↳ Prüft „Kundenbuch Premium“
            Check(a.Earned==(n>=32?3:n>=14?2:n>=5?1:0)&&b.Earned==(n>=16?3:n>=7?2:n>=3?1:0)&&v.Loyalty(plain)==2*a.Earned&&v.Loyalty(choosy)==2*b.Earned,"Stufe an Tag "+n);  // ↳ Prüft a.Earned==(n>=32?3:n>=14?2:n>…
            if(n==5){known=v.F.Day;Compare(plain);}  // ↳ Führt den Zweig aus, wenn n==5
            if(n==14){regular=v.F.Day;Compare(plain);}  // ↳ Führt den Zweig aus, wenn n==14
            if(n==32){loyal=v.F.Day;Compare(plain);Compare(choosy);}  // ↳ Führt den Zweig aus, wenn n==32
            Consistent(v,"Stammkunden");  // ↳ Ruft Consistent auf
            if(n%8==0)v=Reload(v);  // ↳ Setzt v auf Reload(v), falls n%8==0
            if(n<32)Yes(v.Finish());  // ↳ Ruft Yes mit v.Finish() auf, falls n<32
        }  // ↳ Ende von Zählschleife
        var entries=v.Annals.Honours;  // ↳ Initialisiert entries mit v.Annals.Honours
        Check(entries.Single(h=>h.Id=="stamm_1")==new Honour("stamm_1",first+6,1)&&entries.Single(h=>h.Id=="stamm_2")==new Honour("stamm_2",regular,2)&&  // ↳ Prüft „Auszeichnungen für Stammkunden“
            entries.Single(h=>h.Id=="treue_1")==new Honour("treue_1",first+15,1)&&!Entered(v,"stamm_3")&&!Entered(v,"treue_2"),"Auszeichnungen für Stammkunden");  // ↳ Verknüpft die Teilausdrücke mit ==
        Check(Honoured(v).Count(n=>n.Text.Contains("Auszeichnung · "+HonourBook.ById["stamm_1"].Title))==1,"Meldung zum ersten Stammkunden");  // ↳ Prüft „Meldung zum ersten Stammkunden“
        // At the door the same households pay the same share on top of the usual premium.
        foreach(int person in new[]{plain,choosy}){  // ↳ Verarbeitet jedes person aus new[]{plain,choosy}
            int lot=Supply(v,"radish");  // ↳ Initialisiert lot mit Supply(v,"radish")
            var plan=v.PlanFreight(new(0,Valley.Village,1,Mask:1<<(person-2)));  // ↳ Initialisiert plan mit v.PlanFreight(new(0,Valley.Village,1…
            // Vertrauen aus einer knappen Zeit ist ein eigener Summand neben der Treue aus dem Kundenbuch.
            int premium=(v.Favorite(person,"radish")?18:4)+6+v.TrustBonus(person);  // ↳ Initialisiert premium mit (v.Favorite(person,"radish")?18:4)+6+v…
            Check(plan.CanStart&&v.DoorPremium(person,"radish")==premium&&plan.Lines.Single()==new ParcelLine(lot,1,person,Euro.Round(v.Game.Price("radish",1,0)*(100+premium)/100m)){SeedLine=0},"Aufschlag an der Haustür");  // ↳ Prüft „Aufschlag an der Haustür“
            v.F.Bag["radish"][1]--;v.S.Lots.RemoveAt(v.S.Lots.Count-1);v.F.Next--;  // ↳ Verringert v.F.Bag["radish"][1] um eins
        }  // ↳ Ende von Schleife über new[]{plain,choosy}
        // The agreed door price is paid in full, also when the game is loaded on the way.
        {  // ↳ Beginn von Patrons
            Supply(v,"radish",2);  // ↳ Ruft Supply auf
            var plan=v.PlanFreight(new(0,Valley.Village,2,Mask:1<<(plain-2)));  // ↳ Initialisiert plan mit v.PlanFreight(new(0,Valley.Village,2…
            var before=v.PatronOf(plain)!;  // ↳ Initialisiert before mit v.PatronOf(plain)!
            decimal cash=v.F.Money,due=Enumerable.Range(0,2).Sum(i=>Euro.Round(v.Game.Price("radish",1,i)*(100+v.DoorPremium(plain,"radish"))/100m));  // ↳ Legt cash, due vom Typ decimal an
            Check(plan.CanStart&&plan.Count==2&&plan.Value==due&&plan.Lines.All(l=>l.Person==plain),"Tourenplan mit Treueanteil");  // ↳ Prüft „Tourenplan mit Treueanteil“
            Yes(v.Send(plan));Until(v,()=>v.Trip!.Loaded&&v.Player.Next!=null);  // ↳ Ruft Yes mit v.Send(plan) auf
            v=Reload(v);Until(v,()=>!v.Busy&&v.Player.Next==null);  // ↳ Setzt v auf Reload(v)
            Check(v.F.Money==cash+due&&v.PatronOf(plain)==before with{Units=before.Units+2,Paid=before.Paid+due}&&v.Trip==null,"Dorfrunde zum Stammkunden");  // ↳ Prüft „Dorfrunde zum Stammkunden“
            v.BeginObserving();  // ↳ Ruft v.BeginObserving auf
        }  // ↳ Ende von Patrons
        // A long pause rests the status. The history stays and the next purchase restores it.
        var paused=Reload(v);  // ↳ Initialisiert paused mit Reload(v)
        for(int i=0;i<Patron.Pause;i++)Yes(paused.Finish());  // ↳ Wiederholt den Schritt, solange i<Patron.Pause
        Check(paused.PatronOf(plain)!.Tier(paused.F.Day)==3&&paused.Loyalty(plain)==6,"Zehn Tage ohne Folge");  // ↳ Prüft „Zehn Tage ohne Folge“
        Yes(paused.Finish());paused=Reload(paused);  // ↳ Ruft Yes mit paused.Finish() auf
        Check(paused.PatronOf(plain) is {Earned:3} rested&&rested.Tier(paused.F.Day)==2&&paused.Loyalty(plain)==4&&paused.LoyaltyBound(plain)==6&&  // ↳ Prüft „Pause ruht eine Stufe“
            paused.HonourTracks().Single(t=>t.Track.Key=="treue") is {Value:0,Earned:1},"Pause ruht eine Stufe");  // ↳ Ruft Single auf
        for(int i=0;i<Patron.Away-Patron.Pause;i++)Yes(paused.Finish());  // ↳ Wiederholt den Schritt, solange i<Patron.Away-Patron.Pause
        paused=Reload(paused);  // ↳ Setzt paused auf Reload(paused)
        Check(paused.PatronOf(plain)!.Tier(paused.F.Day)==1&&paused.PatronOf(choosy)!.Tier(paused.F.Day)==1&&  // ↳ Prüft „Lange Abwesenheit ruht zwei Stufen“
            paused.HonourTracks().Single(t=>t.Track.Key=="stamm") is {Value:0,Earned:2}&&Entered(paused,"treue_1"),"Lange Abwesenheit ruht zwei Stufen");  // ↳ Ruft Single auf
        v=paused;v.BeginObserving();  // ↳ Setzt v auf paused
        Sell(plain,1);  // ↳ Ruft Sell auf
        Check(v.PatronOf(plain)!.Tier(v.F.Day)==3&&v.Loyalty(plain)==6&&v.Loyalty(choosy)==2,"Nächster Einkauf stellt die Stufe wieder her");  // ↳ Prüft „Nächster Einkauf stellt die Stufe wieder her“
        Consistent(v,"nach der Pause");  // ↳ Ruft Consistent auf
        // A cancelled handover costs trust, but only when the player cancels it.
        Supply(v,"radish");  // ↳ Ruft Supply auf
        var bid=v.Bids(stand,"radish",1,1,0).Single(b=>b.Person==plain);  // ↳ Initialisiert bid mit den eindeutigen Treffer aus v.Bids(stand,"radish",1,1,0)
        var deal=v.PersonalOffer(stand,"radish",1,1,false,bid.Limit,plain)!;  // ↳ Initialisiert deal mit v.PersonalOffer(stand,"radish",1,1,false…
        int trust=v.PatronOf(plain)!.Score;  // ↳ Initialisiert trust mit v.PatronOf(plain)!.Score
        Yes(v.Ship(deal));v.Cancel();  // ↳ Ruft Yes mit v.Ship(deal) auf
        Check(v.PatronOf(plain) is {Letdowns:1} let&&let.Score==trust-2&&v.Message.Contains("merkt sich die Absage"),"Absage kostet Vertrauen");  // ↳ Prüft „Absage kostet Vertrauen“
        Until(v,()=>!v.Busy&&v.Player.Next==null);  // ↳ Ruft Until auf
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        var short_=Reload(v);  // ↳ Initialisiert short_ mit Reload(v)
        short_.S.Lots[^1]=short_.S.Lots[^1] with{Until=short_.F.Day};  // ↳ Setzt short_.S.Lots[^1] auf eine Kopie von short_.S.Lots[^1] mit angepassten Werten
        deal=short_.PersonalOffer(stand,"radish",1,1,false,short_.Bids(stand,"radish",1,1,0).Single(b=>b.Person==plain).Limit,plain)!;  // ↳ Setzt deal auf short_.PersonalOffer(stand,"radish",1,1…
        Yes(short_.Ship(deal));short_.F.Minutes=1439.95;short_.Advance(.1);  // ↳ Ruft Yes mit short_.Ship(deal) auf
        Check(short_.PatronOf(plain)!.Letdowns==1&&short_.F.Day==v.F.Day+1,"Verderb um Mitternacht ist keine Absage");  // ↳ Prüft „Verderb um Mitternacht ist keine Absage“
        Reload(short_);  // ↳ Lädt short_ neu
        // The price limit of an agreement follows the earned level and survives the pause.
        var limit=Reload(v);  // ↳ Initialisiert limit mit Reload(v)
        var site=limit.By(stand)!;  // ↳ Initialisiert site mit limit.By(stand)!
        decimal market=limit.Game.Value("radish",1,1);  // ↳ Initialisiert market mit limit.Game.Value("radish",1,1)
        // Altzusagen ohne Gebotsfaktor behalten die ursprüngliche Grenze.
        int cap=(limit.Favorite(plain,"radish")?145:124)+limit.LoyaltyBound(plain);  // ↳ Initialisiert cap mit (limit.Favorite(plain,"radish")?145:124)…
        TaskOrder Sale(decimal price)=>new("sell",site.Door,stand,"radish",1,1,plain){Cents=true,Direct=true,UnitPrice=price};  // ↳ Definiert die lokale Funktion Sale
        void CheckBoundOffer(){  // ↳ Definiert die lokale Funktion CheckBoundOffer
            // Genau ein zusätzlicher Bedarf (+3), Vertrauen (+10) und die verdiente Treue einmal.
            int ceiling=cap+3+10;  // ↳ Initialisiert ceiling mit cap+3+10
            decimal agreed=Euro.Round(market*ceiling/100);  // ↳ Initialisiert agreed mit den gerundeten Wert aus (market*ceiling/100)
            Check(limit.StandCeiling(plain,"radish")==ceiling&&  // ↳ Prüft limit.StandCeiling(plain…
                limit.AgreedAtStand(Sale(agreed) with{BidPoints=ceiling},site,market)&&  // ↳ Ruft limit.AgreedAtStand auf
                !limit.AgreedAtStand(Sale(agreed+.01m) with{BidPoints=ceiling},site,market)&&  // ↳ Ergänzt die Argumente von Check
                !limit.AgreedAtStand(Sale(agreed) with{BidPoints=ceiling+1},site,market),  // ↳ Ergänzt die Argumente von Check
                "Gebundener Preis mit einmaliger Treue, Bedarf und Vertrauen");  // ↳ Übergibt "Gebundener Preis mit einmaliger Treue,…
        }  // ↳ Ende von CheckBoundOffer
        CheckBoundOffer();  // ↳ Ruft CheckBoundOffer auf
        decimal top=Euro.Round(market*cap/100);  // ↳ Initialisiert top mit den gerundeten Wert aus (market*cap/100)
        Check(limit.LoyaltyBound(plain)==2*limit.PatronOf(plain)!.Earned&&limit.AgreedAtStand(Sale(top),site,market)&&!limit.AgreedAtStand(Sale(top+.01m),site,market),"Preisgrenze der Zusage");  // ↳ Prüft „Preisgrenze der Zusage“
        for(int i=0;i<=Patron.Pause;i++)Yes(limit.Finish());  // ↳ Wiederholt den Schritt, solange i<=Patron.Pause
        market=limit.Game.Value("radish",1,1);top=Euro.Round(market*cap/100);  // ↳ Setzt market auf limit.Game.Value("radish",1,1)
        CheckBoundOffer();  // ↳ Ruft CheckBoundOffer auf
        Check(limit.Loyalty(plain)<limit.LoyaltyBound(plain)&&limit.AgreedAtStand(Sale(top),site,market)&&!limit.AgreedAtStand(Sale(top+.01m),site,market),"Preisgrenze nach der Pause");  // ↳ Prüft „Preisgrenze nach der Pause“
        Console.WriteLine($"OK Stammkunden · 32 Verkaufstage am Hofstand · Bekannt ab Tag {known}, Stammkunde ab Tag {regular}, treu ab Tag {loyal} · Premium zählt doppelt · Treueanteil in Gebot und Haustürpreis nachgerechnet · Pause, Rückkehr und Absage");  // ↳ Gibt $"OK Stammkunden · 32… aus
    }  // ↳ Ende von Patrons

    static readonly string[] bred=["linie","kreuzung","sorte","samenfest","generation","selten","mutation"],crew=["team","schicht","arbeit","kurs"];  // ↳ Legt bred, crew vom Typ string[] an
    static int Told(Valley v,string title)=>Honoured(v).Count(n=>n.Text.StartsWith($"Auszeichnung · {title} · "));  // ↳ Told liefert Honoured(v).Count(n=>n.Text.StartsWith…
    static TrackState Track(Valley v,string key)=>v.HonourTracks().Single(t=>t.Track.Key==key);  // ↳ Track liefert den eindeutigen Treffer aus v.HonourTracks()
    static Honour Entry(Valley v,string id)=>v.Annals.Honours.Single(h=>h.Id==id);  // ↳ Entry liefert den eindeutigen Treffer aus v.Annals.Honours

    // Breeding enters the chronicle through the lifetime counters of the breeding book
    // (BP-038.10). Three rounds on four beds run through the commands of the game.
    static void Breeding(){  // ↳ Definiert die Aktion Breeding
        var v=Valley.Create(263);v.F.Money=2000;  // ↳ Initialisiert v mit Valley.Create(263)
        v.BeginObserving();  // ↳ Ruft v.BeginObserving auf
        Cell[] beds=[new(0,0),new(3,0),new(6,0),new(9,0)];  // ↳ Initialisiert beds mit [new(0,0),new(3,0),new(6,0),new(9,0)]
        Tile Bed(Cell at)=>v.F.Find(v.At(at)!.Id)!;  // ↳ Definiert die lokale Funktion Bed
        void Sow(Cell at,int line){  // ↳ Definiert die lokale Funktion Sow
            if(v.At(at)==null)Work(v,v.Order("hoe",at));  // ↳ Ruft Work auf, falls v.At(at)==null
            Yes(v.ChooseSeed("bean",line));  // ↳ Ruft Yes auf
            if(line==0&&v.TradeStock("bean")<1)Yes(v.Buy("bean",1));  // ↳ Ruft Yes mit v.Buy("bean",1) auf, falls line==0&&v.TradeStock("bean")<1
            Work(v,v.Order("sow",at,"bean"));  // ↳ Ruft Work auf
        }  // ↳ Ende von Sow
        void Night(){  // ↳ Definiert die lokale Funktion Night
            foreach(var t in v.F.Tiles){t.Weed=false;t.Care=0;if(t.Crop!="")t.Soil.Moisture=100;}  // ↳ Verarbeitet jedes t aus v.F.Tiles
            Yes(v.Finish());v.Observe();  // ↳ Ruft Yes mit v.Finish() auf
        }  // ↳ Ende von Night
        foreach(var at in beds)Sow(at,0);  // ↳ Verarbeitet jedes at aus beds
        Check(v.BreedingRecord().Lines==0&&bred.All(k=>Track(v,k) is {Value:0,Earned:0,Progress:0}),"Ohne Zuchtbuch keine Wertung");  // ↳ Prüft „Ohne Zuchtbuch keine Wertung“
        int crosses=0,firstLine=0,firstCross=0,fifth=0;  // ↳ Legt crosses, firstLine, firstCross, fifth vom Typ int an
        for(int round=1;round<=3;round++){  // ↳ Wiederholt den Schritt, solange round<=3
            bool crossed=false;  // ↳ Initialisiert crossed mit false
            for(int night=0;night<14&&!beds.All(at=>v.SeedReady(Bed(at)));night++){  // ↳ Wiederholt den Schritt, solange night<14&&!beds.All(at=>v.SeedReady(Bed(at…
                // The first bed is pollinated by the first neighbour that flowers on the same day.
                if(!crossed&&round>1&&v.PollenDonors(Bed(beds[0])).FirstOrDefault(x=>x.Check.Ok) is {Bed:not null} donor){  // ↳ Führt den Zweig aus, wenn !crossed&&round>1&&v.PollenDonors(Bed…
                    Work(v,v.Cross(beds[0],donor.Bed.Id));v.Observe();  // ↳ Ruft Work auf
                    crossed=true;  // ↳ Setzt crossed auf true
                    if(++crosses==1){  // ↳ Führt den Zweig aus, wenn ++crosses==1
                        firstCross=v.F.Day;  // ↳ Setzt firstCross auf v.F.Day
                        Check(Entry(v,"kreuzung_1")==new Honour("kreuzung_1",firstCross,1)&&Told(v,"Erste Kreuzung")==1,"Erste Kreuzung mit Tag und Beleg");  // ↳ Prüft „Erste Kreuzung mit Tag und Beleg“
                    }  // ↳ Ende von Bedingung ++crosses==1
                }  // ↳ Ende von Bedingung !crossed&&round>1&&v…
                Night();  // ↳ Ruft Night auf
            }  // ↳ Ende von Zählschleife
            Check(beds.All(at=>v.SeedReady(Bed(at))),"Samenreife in Runde "+round);  // ↳ Prüft beds.All(at=>v.SeedReady(Bed(at)…
            foreach(var at in beds){  // ↳ Verarbeitet jedes at aus beds
                Work(v,v.Order("save_seed",at));v.Observe();  // ↳ Ruft Work auf
                int lines=v.BreedingRecord().Lines;  // ↳ Initialisiert lines mit v.BreedingRecord().Lines
                if(firstLine==0){  // ↳ Führt den Zweig aus, wenn firstLine==0
                    firstLine=v.F.Day;  // ↳ Setzt firstLine auf v.F.Day
                    Check(lines==1&&Entry(v,"linie_1")==new Honour("linie_1",firstLine,1)&&Told(v,"Erste eigene Linie")==1&&Entered(v,"saat_1"),"Erste Linie mit Tag und Beleg");  // ↳ Prüft „Erste Linie mit Tag und Beleg“
                }  // ↳ Ende von Bedingung firstLine==0
                if(fifth==0&&lines>=5){  // ↳ Führt den Zweig aus, wenn fifth==0&&lines>=5
                    fifth=v.F.Day;  // ↳ Setzt fifth auf v.F.Day
                    Check(lines==5&&Entry(v,"linie_2")==new Honour("linie_2",fifth,5)&&Told(v,"Zuchtbuch geführt")==1,"Fünfte Linie");  // ↳ Prüft „Fünfte Linie“
                }  // ↳ Ende von Bedingung fifth==0&&lines>=5
                Check(Entered(v,"linie_2")==(lines>=5)&&Entered(v,"generation_1")==(v.BreedingRecord().TopGeneration>=3),"Stufen folgen dem Zuchtbuch");  // ↳ Prüft „Stufen folgen dem Zuchtbuch“
            }  // ↳ Ende von Schleife über beds
            v=Reload(v);v.BeginObserving();  // ↳ Setzt v auf Reload(v)
            Check(v.Observe()==null,"Nach dem Laden keine neue Meldung");  // ↳ Prüft „Nach dem Laden keine neue Meldung“
            // The next generation: every bed its own line, the youngest first.
            var lots=v.SeedLines("bean").Where(l=>l.Seeds>0).ToList();  // ↳ Initialisiert lots mit eine Liste aus v.SeedLines("bean").Where(l=>l.Seeds>0)
            for(int i=0;i<beds.Length;i++)Sow(beds[i],lots[Math.Min(i,lots.Count-1)] is {Seeds:>0} line?line.Id:0);  // ↳ Wiederholt den Schritt, solange i<beds.Length
        }  // ↳ Ende von Zählschleife
        var book=v.BreedingRecord();  // ↳ Initialisiert book mit v.BreedingRecord()
        Check(book.Lines>=9&&crosses==2&&book.Crosses==2&&book.TopGeneration>=3&&Entry(v,"generation_1") is {Proof:3}&&Told(v,"Dritte Generation")==1&&  // ↳ Prüft book.Lines>=9&&crosses==2&&book…
            Track(v,"linie") is {Earned:2} own&&own.Value==book.Lines&&Track(v,"kreuzung") is {Value:2,Earned:1}&&Track(v,"generation").Value==book.TopGeneration&&  // ↳ Ruft Track auf
            Track(v,"sorte").Value==book.Named&&Track(v,"samenfest").Value==book.Stable&&Track(v,"selten").Value==book.Rare&&Track(v,"mutation").Value==book.Mutations,  // ↳ Verknüpft die Teilausdrücke mit ==
            $"Wertungen lesen das Zuchtbuch · {book}");  // ↳ Übergibt $"Wertungen lesen das Zuchtbuch · {book}"
        Consistent(v,"drei Zuchtrunden");  // ↳ Ruft Consistent auf
        Reject(v,"Kreuzungen unter dem Beleg",w=>w.Diary.Bank!.Crossed=0);  // ↳ Ruft Reject auf
        Reject(v,"Linienstufe ohne Linien",w=>w.S.Chronicle!.Honours.Add(new("linie_3",w.F.Day,20)));  // ↳ Ruft Reject auf
        Reject(v,"Hofsorte ohne Namen",w=>w.S.Chronicle!.Honours.Add(new("sorte_1",w.F.Day,1)));  // ↳ Ruft Reject auf
        int played=v.Annals.Honours.Count(h=>bred.Contains(HonourBook.ById[h.Id].Track.Key));  // ↳ Initialisiert played mit v.Annals.Honours.Count(h=>bred.Contains…

        // The highest tiers, against the counters that years of breeding leave in the book.
        var bank=v.Diary.Bank!;  // ↳ Initialisiert bank mit v.Diary.Bank!
        bank.Bred=60;bank.Crossed=50;bank.Named=8;bank.Stable=10;bank.Top=10;bank.Rare=8;bank.Mutations=3;  // ↳ Setzt bank.Bred auf 60
        // The daily close reads the books before it turns the page.
        int day=v.F.Day,before=v.Annals.Honours.Count,notes=Honoured(v).Length;  // ↳ Legt day, before, notes vom Typ int an
        Night();  // ↳ Ruft Night auf
        var late=v.Annals.Honours.Skip(before).ToArray();  // ↳ Initialisiert late mit ein Array aus v.Annals.Honours.Skip(before)
        Check(late.Length==22-played&&late.All(h=>h.Day==day&&bred.Contains(HonourBook.ById[h.Id].Track.Key)&&h.Proof==Track(v,HonourBook.ById[h.Id].Track.Key).Value)&&  // ↳ Prüft „Alle Stufen der Züchtung“
            bred.All(k=>Track(v,k) is {Next:null,Progress:1})&&bred.Sum(k=>Track(v,k).Points)==67&&Honoured(v).Length>=notes+late.Length,"Alle Stufen der Züchtung");  // ↳ Ruft bred.All auf
        Consistent(v,"volles Zuchtbuch");  // ↳ Ruft Consistent auf
        v=Reload(v);  // ↳ Setzt v auf Reload(v)

        // A save of the version before these tracks carries the counters, but no entry for them.
        // What the books already prove is entered on loading, without a notice.
        var old=Reload(v);  // ↳ Initialisiert old mit Reload(v)
        old.S.Chronicle!.Honours.RemoveAll(h=>HonourBook.ById[h.Id].Row>=HonourBook.Early);old.S.Chronicle.Known=0;  // ↳ Ruft RemoveAll auf
        old=Reload(old);  // ↳ Setzt old auf Reload(old)
        int had=old.Annals.Honours.Count,rank=old.Standing().Rank;  // ↳ Legt had, rank vom Typ int an
        notes=old.Notices.Count;  // ↳ Setzt notes auf old.Notices.Count
        Check(v.Annals.Known==HonourBook.All.Count&&old.Annals is {Known:0,Seen:HonourBook.Early}&&HonourBook.All[HonourBook.Early].Id=="linie_1","Katalogstand im Spielstand");  // ↳ Prüft „Katalogstand im Spielstand“
        old.BeginObserving();  // ↳ Ruft old.BeginObserving auf
        Check(old.Annals.Honours.Count==had+22&&old.Annals.Honours.Skip(had).All(h=>h.Day==old.F.Day)&&old.Observe()==null&&old.Notices.Count==notes&&  // ↳ Prüft „Stiller Nachtrag beim Laden“
            old.Standing().Rank>=rank&&old.Annals.Known==HonourBook.All.Count,"Stiller Nachtrag beim Laden");  // ↳ Verknüpft die Teilausdrücke mit >=
        // Once adopted, the catalogue is never adopted again.
        old=Reload(old);old.BeginObserving();  // ↳ Setzt old auf Reload(old)
        Check(old.Annals.Honours.Count==had+22&&old.Observe()==null,"Kein zweiter Nachtrag");  // ↳ Prüft „Kein zweiter Nachtrag“
        Consistent(old,"Nachtrag");  // ↳ Ruft Consistent auf
        Reload(old);  // ↳ Lädt old neu
        Console.WriteLine($"OK Züchtung in der Hofchronik · 3 Runden auf 4 Beeten · erste Linie an Tag {firstLine}, erste Kreuzung an Tag {firstCross}, fünfte Linie an Tag {fifth}, dritte Generation · {book.Lines} Linien · 22 Stufen in 7 Wertungen aus den Zählern des Zuchtbuchs · stiller Nachtrag für ältere Stände · 3 veränderte Spielstände abgewiesen");  // ↳ Gibt $"OK Züchtung in der Hofchronik… aus
    }  // ↳ Ende von Breeding

    // Staff enters the chronicle through the lifetime totals of the staff book (BP-025):
    // contract, paid shift, completed work and a finished course, each once.
    static void Staff(){  // ↳ Definiert die Aktion Staff
        var v=Valley.Create(263);  // ↳ Initialisiert v mit Valley.Create(263)
        v.F.Seeds["radish"]=40;  // ↳ Setzt v.F.Seeds["radish"] auf 40
        for(int i=0;i<12;i++)Yes(v.Order("hoe",new(2*(i%6),4*(i/6))));  // ↳ Wiederholt den Schritt, solange i<12
        Until(v,()=>!v.Busy);  // ↳ Ruft Until auf
        foreach(var b in v.F.Tiles)Yes(v.Order("sow",v.By(b.Id)!.At,"radish"));  // ↳ Verarbeitet jedes b aus v.F.Tiles
        Until(v,()=>!v.Busy);  // ↳ Ruft Until auf
        v.F.Money=300;  // ↳ Setzt v.F.Money auf 300
        v.BeginObserving();  // ↳ Ruft v.BeginObserving auf
        void Wait(Func<bool> done,string what){  // ↳ Definiert die lokale Funktion Wait
            for(int i=0;i<60000&&!done();i++)v.Advance(.05);  // ↳ Wiederholt den Schritt, solange i<60000&&!done()
            Check(done(),what);  // ↳ Prüft done()
        }  // ↳ Ende von Wait
        Check(v.StaffTotals==default&&crew.All(k=>Track(v,k) is {Value:0,Earned:0}),"Ohne Personal keine Wertung");  // ↳ Prüft „Ohne Personal keine Wertung“
        Yes(v.Engage("tomke",Contract.Aushilfe));  // ↳ Ruft Yes auf
        // Saved before the clock moved on. Loading enters nothing that this catalogue already
        // knew: the entry comes with the next tick and with its notice.
        v=Reload(v);v.BeginObserving();  // ↳ Setzt v auf Reload(v)
        Check(!Entered(v,"team_1")&&v.Annals.Known==HonourBook.All.Count&&v.StaffTotals.Hires==1,"Laden trägt nur neue Katalogzeilen still nach");  // ↳ Prüft „Laden trägt nur neue Katalogzeilen still nach“
        v.Advance(.05);v.Observe();  // ↳ Rückt die Simulation um .05 vor
        int hired=v.F.Day;  // ↳ Initialisiert hired mit v.F.Day
        Check(Entry(v,"team_1")==new Honour("team_1",hired,1)&&Told(v,"Erste Einstellung")==1&&!Entered(v,"schicht_1"),"Erste Einstellung mit Tag und Beleg");  // ↳ Prüft „Erste Einstellung mit Tag und Beleg“
        int shifts=0,firstShift=0;  // ↳ Legt shifts, firstShift vom Typ int an
        while(v.StaffTotals.Tasks<10){  // ↳ Wiederholt den Block, solange v.StaffTotals.Tasks<10
            Check(shifts<5,"Zehn Arbeiten in fünf Schichten");  // ↳ Prüft „Zehn Arbeiten in fünf Schichten“
            foreach(var t in v.F.Tiles){t.Soil.Moisture=10;t.Weed=shifts%2==0;}  // ↳ Verarbeitet jedes t aus v.F.Tiles
            Yes(v.BookShift("tomke",v.F.Day,300,240));  // ↳ Ruft Yes auf
            Wait(()=>v.Employee("tomke")!.OnDuty,"Schichtbeginn");  // ↳ Ruft Wait auf
            // The chronicle reads the books with the next tick of the clock.
            v.Advance(.05);v.Observe();  // ↳ Rückt die Simulation um .05 vor
            if(++shifts==1){  // ↳ Führt den Zweig aus, wenn ++shifts==1
                firstShift=v.F.Day;  // ↳ Setzt firstShift auf v.F.Day
                Check(Entry(v,"schicht_1")==new Honour("schicht_1",firstShift,1)&&Told(v,"Erste Schicht")==1,"Erste Schicht mit Tag und Beleg");  // ↳ Prüft „Erste Schicht mit Tag und Beleg“
                v=Reload(v);v.BeginObserving();  // ↳ Setzt v auf Reload(v)
            }  // ↳ Ende von Bedingung ++shifts==1
            Wait(()=>!v.Employee("tomke")!.OnDuty,"Schichtende");  // ↳ Ruft Wait auf
            v.Observe();  // ↳ Ruft v.Observe auf
            if(v.StaffTotals.Tasks<10)Yes(v.Finish());  // ↳ Ruft Yes mit v.Finish() auf, falls v.StaffTotals.Tasks<10
        }  // ↳ Ende von while-Schleife
        int tenth=v.F.Day;  // ↳ Initialisiert tenth mit v.F.Day
        Check(v.StaffTotals.Shifts==shifts&&Entry(v,"arbeit_1") is {Proof:10} work&&work.Day==tenth&&Told(v,"Entlastung")==1&&Track(v,"arbeit").Value==v.StaffTotals.Tasks,"Zehn Arbeiten des Personals");  // ↳ Prüft „Zehn Arbeiten des Personals“
        var course=v.StartCourse("tomke","care");  // ↳ Initialisiert course mit v.StartCourse("tomke","care")
        Yes(course);  // ↳ Ruft Yes mit course auf
        Check(!Entered(v,"kurs_1"),"Eine gebuchte Fortbildung zählt noch nicht");  // ↳ Prüft „Eine gebuchte Fortbildung zählt noch nicht“
        for(int i=0;i<8&&v.StaffTotals.Courses==0;i++){Yes(v.Finish());v.Observe();}  // ↳ Wiederholt den Schritt, solange i<8&&v.StaffTotals.Courses==0
        // The course ends with the daily close and is entered under the date of that day.
        Check(v.StaffTotals.Courses==1&&Entry(v,"kurs_1")==new Honour("kurs_1",v.F.Day-1,1)&&Told(v,"Erste Fortbildung")==1,"Erste Fortbildung mit Tag und Beleg");  // ↳ Prüft „Erste Fortbildung mit Tag und Beleg“
        Check(Track(v,"team") is {Value:1,Earned:1}&&Track(v,"schicht") is {Earned:1} shift&&shift.Value==shifts&&Track(v,"kurs") is {Value:1,Earned:1},"Wertungen lesen das Personalbuch");  // ↳ Prüft „Wertungen lesen das Personalbuch“
        Consistent(v,"Personal");  // ↳ Ruft Consistent auf
        v=Reload(v);v.BeginObserving();  // ↳ Setzt v auf Reload(v)
        Check(v.Observe()==null&&crew.Sum(k=>Track(v,k).Earned)==4,"Nach dem Laden einmal");  // ↳ Prüft „Nach dem Laden einmal“
        Reject(v,"Schichten unter dem Beleg",w=>w.S.Staff!.Shifts=0);  // ↳ Ruft Reject auf
        Reject(v,"Fortbildungsstufe ohne Fortbildungen",w=>w.S.Chronicle!.Honours.Add(new("kurs_2",w.F.Day,4)));  // ↳ Ruft Reject auf
        // The highest tiers, against the totals that years with a crew leave in the book.
        var book=v.S.Staff!;  // ↳ Initialisiert book mit v.S.Staff!
        book.Hires=3;book.Shifts=400;book.Tasks=2000;book.Courses=10;  // ↳ Setzt book.Hires auf 3
        Yes(v.Finish());v.Observe();  // ↳ Ruft Yes mit v.Finish() auf
        Check(crew.All(k=>Track(v,k) is {Next:null})&&crew.Sum(k=>Track(v,k).Points)==35&&crew.Sum(k=>Track(v,k).Earned)==13,"Alle Stufen des Personals");  // ↳ Prüft „Alle Stufen des Personals“
        Consistent(v,"volles Personalbuch");  // ↳ Ruft Consistent auf
        Reload(v);  // ↳ Lädt v neu
        Console.WriteLine($"OK Personal in der Hofchronik · Einstellung an Tag {hired}, erste Schicht an Tag {firstShift}, zehnte Arbeit an Tag {tenth} in {(shifts==1?"der ersten Schicht":$"{shifts} Schichten")}, Fortbildung abgeschlossen · 13 Stufen in 4 Wertungen aus den Summen des Personalbuchs · 2 veränderte Spielstände abgewiesen");  // ↳ Gibt $"OK Personal in der Hofchronik… aus
    }  // ↳ Ende von Staff

    static void Tampering(){  // ↳ Definiert die Aktion Tampering
        var v=Fixture("Schaugarten029.bloomtal");  // ↳ Initialisiert v mit Fixture("Schaugarten029.bloomtal")
        while(v.F.Year<3)Yes(v.Finish());  // ↳ Wiederholt den Block, solange v.F.Year<3
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        var c=v.Annals;  // ↳ Initialisiert c mit v.Annals
        Check(c.Honours.Count>=12&&c.Years.Count==2&&c.Patrons.Count==4&&c.Records.Count==6,"Ausgangslage");  // ↳ Prüft „Ausgangslage“
        int n=0;  // ↳ Initialisiert n mit 0
        void No(string what,Action<Chronicle> damage){Reject(v,what,w=>damage(w.S.Chronicle!));n++;}  // ↳ Definiert die lokale Funktion No
        Honour last=c.Honours[^1];  // ↳ Initialisiert last mit c.Honours[^1]
        No("unbekannte Auszeichnung",b=>b.Honours.Add(new("ruhm_1",v.F.Day,1)));  // ↳ Meldet die Ablehnung „unbekannte Auszeichnung“
        No("doppelte Auszeichnung",b=>b.Honours.Add(b.Honours[0] with{Day=v.F.Day}));  // ↳ Meldet die Ablehnung „doppelte Auszeichnung“
        No("übersprungene Stufe",b=>b.Honours.Add(new("guete_2",v.F.Day,30)));  // ↳ Meldet die Ablehnung „übersprungene Stufe“
        No("unverdiente Stufe",b=>b.Honours.Add(new("ernte_4",v.F.Day,600)));  // ↳ Meldet die Ablehnung „unverdiente Stufe“
        No("Beleg unter der Schwelle",b=>b.Honours[^1]=last with{Proof=HonourBook.ById[last.Id].Need-1});  // ↳ Meldet die Ablehnung „Beleg unter der Schwelle“
        No("Beleg über dem Buch",b=>b.Honours[0]=b.Honours[0] with{Proof=v.F.Stats["harvests"]+1});  // ↳ Meldet die Ablehnung „Beleg über dem Buch“
        No("Beleg mit Bruchteil",b=>b.Honours[0]=b.Honours[0] with{Proof=1.001m});  // ↳ Meldet die Ablehnung „Beleg mit Bruchteil“
        No("Auszeichnung in der Zukunft",b=>b.Honours[^1]=last with{Day=v.F.Day+1});  // ↳ Meldet die Ablehnung „Auszeichnung in der Zukunft“
        No("Auszeichnung vor Beginn",b=>b.Honours[0]=b.Honours[0] with{Day=b.Since-1});  // ↳ Meldet die Ablehnung „Auszeichnung vor Beginn“
        No("Reihenfolge der Tage",b=>b.Honours[0]=b.Honours[0] with{Day=v.F.Day});  // ↳ Meldet die Ablehnung „Reihenfolge der Tage“
        No("Stammkunde ohne Kunden",b=>b.Honours.Add(new("stamm_1",v.F.Day,5)));  // ↳ Meldet die Ablehnung „Stammkunde ohne Kunden“
        No("Zuchtwertung ohne Zuchtbuch",b=>b.Honours.Add(new("linie_1",v.F.Day,1)));  // ↳ Meldet die Ablehnung „Zuchtwertung ohne Zuchtbuch“
        No("Personalwertung ohne Personalbuch",b=>b.Honours.Add(new("schicht_1",v.F.Day,1)));  // ↳ Meldet die Ablehnung „Personalwertung ohne Personalbuch“
        No("Beginn vor dem ersten Tag",b=>b.Since=0);  // ↳ Meldet die Ablehnung „Beginn vor dem ersten Tag“
        No("Beginn in der Zukunft",b=>b.Since=v.F.Day+1);  // ↳ Meldet die Ablehnung „Beginn in der Zukunft“
        No("Katalogstand vor dem ersten Katalog",b=>b.Known=HonourBook.Early-1);  // ↳ Meldet die Ablehnung „Katalogstand vor dem ersten Katalog“
        No("negativer Katalogstand",b=>b.Known=-1);  // ↳ Meldet die Ablehnung „negativer Katalogstand“
        No("Premium über der Ernte",b=>b.Prime=(int)v.F.Collection.Values.Sum()+1);  // ↳ Meldet die Ablehnung „Premium über der Ernte“
        No("negative Gläser",b=>b.Jars=-1);  // ↳ Meldet die Ablehnung „negative Gläser“
        No("Jahresseite verändert",b=>b.Years[^1]=b.Years[^1] with{Income=b.Years[^1].Income+1});  // ↳ Meldet die Ablehnung „Jahresseite verändert“
        No("Jahresseite fehlt",b=>b.Years.RemoveAt(b.Years.Count-1));  // ↳ Meldet die Ablehnung „Jahresseite fehlt“
        No("Jahresseite doppelt",b=>b.Years.Add(b.Years[^1]));  // ↳ Meldet die Ablehnung „Jahresseite doppelt“
        No("Jahresseite für das laufende Jahr",b=>b.Years.Add(b.Years[^1] with{Year=v.F.Year}));  // ↳ Meldet die Ablehnung „Jahresseite für das laufende Jahr“
        No("Kultur des Jahres erfunden",b=>b.Years[0]=b.Years[0] with{Crop="gold"});  // ↳ Meldet die Ablehnung „Kultur des Jahres erfunden“
        No("unbekannter Rekord",b=>b.Records["ruhm"]=new(1,1));  // ↳ Meldet die Ablehnung „unbekannter Rekord“
        No("Rekord über dem besten Tag",b=>b.Records["gewinn"]=new(v.F.Record["profit"]+1,3));  // ↳ Meldet die Ablehnung „Rekord über dem besten Tag“
        No("Rekord gegen den Tagesbericht",b=>b.Records["kasse"]=new(1,v.F.Day-1));  // ↳ Meldet die Ablehnung „Rekord gegen den Tagesbericht“
        No("Rekord in der Zukunft",b=>b.Records["ernte"]=b.Records["ernte"] with{Day=v.F.Day});  // ↳ Meldet die Ablehnung „Rekord in der Zukunft“
        No("Übergabe über dem Umsatz",b=>b.Records["verkauf"]=new(v.Ledger.Turnover+.01m,v.F.Day));  // ↳ Meldet die Ablehnung „Übergabe über dem Umsatz“
        No("bestes Jahr ohne Seite",b=>b.Records["jahr"]=b.Records["jahr"] with{Value=b.Records["jahr"].Value+1});  // ↳ Meldet die Ablehnung „bestes Jahr ohne Seite“
        No("Kunde außerhalb des Dorfs",b=>b.Patrons[6]=b.Patrons[2]);  // ↳ Meldet die Ablehnung „Kunde außerhalb des Dorfs“
        No("Kunde ist der Hof",b=>b.Patrons[1]=b.Patrons[2]);  // ↳ Meldet die Ablehnung „Kunde ist der Hof“
        Check(v.S.People[2].Visits+1<=c.Patrons[2].Units&&v.S.People[2].Visits<c.Patrons[2].Last-c.Patrons[2].Since,"Kauftage nur an Besuchen messbar");  // ↳ Prüft „Kauftage nur an Besuchen messbar“
        No("mehr Kauftage als Besuche",b=>b.Patrons[2]=b.Patrons[2] with{Days=v.S.People[2].Visits+1});  // ↳ Meldet die Ablehnung „mehr Kauftage als Besuche“
        No("mehr Kauftage als Tage",b=>b.Patrons[2]=b.Patrons[2] with{Since=b.Patrons[2].Last});  // ↳ Meldet die Ablehnung „mehr Kauftage als Tage“
        No("mehr Stück als verkauft",b=>b.Patrons[2]=b.Patrons[2] with{Units=v.Ledger.Sales+1});  // ↳ Meldet die Ablehnung „mehr Stück als verkauft“
        No("mehr bezahlt als Umsatz",b=>b.Patrons[2]=b.Patrons[2] with{Paid=v.Ledger.Turnover+1});  // ↳ Meldet die Ablehnung „mehr bezahlt als Umsatz“
        No("Premiumtage ohne Premium",b=>b.Patrons[2]=b.Patrons[2] with{PrimeDays=1});  // ↳ Meldet die Ablehnung „Premiumtage ohne Premium“
        No("Einkauf in der Zukunft",b=>b.Patrons[2]=b.Patrons[2] with{Last=v.F.Day+1});  // ↳ Meldet die Ablehnung „Einkauf in der Zukunft“
        No("negative Absagen",b=>b.Patrons[2]=b.Patrons[2] with{Letdowns=-1});  // ↳ Meldet die Ablehnung „negative Absagen“
        No("leeres Buch",b=>b.Honours=null!);  // ↳ Meldet die Ablehnung „leeres Buch“
        Reload(v);  // ↳ Lädt v neu
        Console.WriteLine($"OK Schutz der Chronik · {n} veränderte Spielstände abgewiesen · Auszeichnungen, Belege, Jahresseiten, Rekorde und Kundenbuch gegen Hofbuch und Belege");  // ↳ Gibt $"OK Schutz der Chronik · {n}… aus
    }  // ↳ Ende von Tampering

    // Vier Wertungen für Bienen, Schafe, Ziegen und Streifzüge (BP-094.16). Jede erste Stufe entsteht aus einer echten
    // Arbeit am Bienenstand, im Offenstall und im Talwald, mit Tag, Beleg und Hofpost. Ein Spielstand der Fassung davor
    // bekommt Stufen, die seine Zähler schon belegen, beim Laden still nachgetragen. Abgabe und Abbau nehmen nichts zurück.
    static void Husbandry(){  // ↳ Neue Wertungen am Ende des Katalogs.
        string[] keys=["honig","wolle","milch","streifzug"];  // ↳ Feste Folge wie in HonourBook.Tracks.
        int old=HonourBook.All.TakeWhile(h=>h.Track.Key!=keys[0]).Count();  // ↳ Umfang des Katalogs vor diesen Wertungen.
        var tracks=HonourBook.Tracks.SkipWhile(t=>t.Key!=keys[0]).Take(4).ToArray();  // ↳ Die vier Wertungen, seit den Fundstellen (BP-012.02) und den Dorfprojekten (BP-088.05) nicht mehr die letzten.
        Check(old==126&&tracks.Select(t=>t.Key).SequenceEqual(keys)&&tracks.All(t=>t.Lasting)&&  // ↳ Am Ende angefügt und ohne Grenze, so bleiben Seiten und Auswahl älterer Wertungen gleich.
            HonourBook.All.Skip(old).Take(12).All(h=>keys.Contains(h.Track.Key))&&HonourBook.All.Where((h,i)=>i<old||i>=old+12).All(h=>!keys.Contains(h.Track.Key))&&  // ↳ Ältere Zeilen behalten ihre Stelle, spätere Wertungen folgen dahinter.
            keys.All(k=>HonourBook.ByTrack[k].Select(h=>h.Points).SequenceEqual([1,2,3])),"Vier Wertungen am Ende des Katalogs");  // ↳ Je drei Stufen mit 1, 2 und 3 Punkten.
        Check(HonourBook.ByTrack["honig"].Select(h=>(int)h.Need).SequenceEqual([1,100,600])&&HonourBook.ByTrack["wolle"].Select(h=>(int)h.Need).SequenceEqual([1,25,100])&&  // ↳ Gläser und Portionen.
            HonourBook.ByTrack["milch"].Select(h=>(int)h.Need).SequenceEqual([1,150,1000])&&HonourBook.ByTrack["streifzug"].Select(h=>(int)h.Need).SequenceEqual([1,25,100]),"Schwellen");  // ↳ Liter und Streifzüge.
        var v=Valley.Create(9331);v.F.Money=3000;v.BeginObserving();  // ↳ Geld für Stand, Volk, Stall und Tiere, eingelegt ohne Buchung.
        Check(keys.All(k=>Chronicle.Measure(v.S,k)==0)&&v.HonourTracks().Where(t=>keys.Contains(t.Track.Key)).All(t=>t.Earned==0&&t.Progress==0),"Neuer Hof ohne Zähler");  // ↳ Ohne Bienen, Tiere und Streifzug.
        // Bienenstand über den regulären Bau, ein Volk aus dem Handel und eine Ernte aus vollem Honigraum wie in der Imkereiprobe.
        int hive=0;  // ↳ Nummer des Bienenstands.
        foreach(var c in from x in Enumerable.Range(-9,19) from z in Enumerable.Range(1,12) orderby Math.Abs(x)+z,x,z select new Cell(x,z))  // ↳ Feste Suchordnung nahe am Hof.
            if(v.Build("hive",c).Ok){hive=v.At(c)!.Id;break;}  // ↳ Der erste Platz, den der Bau annimmt.
        Check(hive>0,"Platz für den Bienenstand");  // ↳ Ohne Platz keine Probe.
        Work(v,v.Beekeeping(hive,"bee_buy"));v.Observe();  // ↳ Volk einsetzen.
        var colony=v.Colony(hive)!;colony.Bees=30000;colony.Stores=Apiary.StoreTarget;colony.Honey=Apiary.SuperLimit;  // ↳ Ein starkes Volk mit vollem Honigraum, ein gültiger Spielstand.
        int day=v.F.Day;Work(v,v.Beekeeping(hive,"bee_harvest"));v.Observe();  // ↳ Ernte mit Heimweg.
        long jars=v.S.Apiary!.Jars;  // ↳ Geerntete Gläser.
        Check(jars>0&&Chronicle.Measure(v.S,"honig")==jars&&v.Annals.Honours.SingleOrDefault(h=>h.Id=="honig_1") is {} honey&&honey.Day==day&&honey.Proof==jars&&  // ↳ Erste Stufe mit Tag und Beleg.
            !Entered(v,"honig_2")&&Told(v,"Erster Honig")==1,"Erster Honig");  // ↳ Eine Meldung in der Hofpost.
        // Offenstall mit Schaf und Ziege wie in der Weidetierprobe. Vlies und Euter stehen wie nach einigen Wochen auf der Weide.
        int fold=0;  // ↳ Nummer des Offenstalls.
        foreach(var c in new Cell[]{new(-8,6),new(-8,-7),new(6,7),new(7,-7),new(-6,8),new(5,8)})  // ↳ Feste Kandidaten am Rand der Hofparzelle.
            if(v.Build(Pasture.Kind,c).Ok){fold=v.S.Sites.Single(b=>b.Kind==Pasture.Kind).Id;break;}  // ↳ Der erste freie Platz.
        Check(fold>0,"Platz für den Offenstall");  // ↳ Ohne Platz keine Probe.
        Work(v,v.Herding(fold,"pas_buy","schaf"));Work(v,v.Herding(fold,"pas_buy","ziege"));v.Observe();  // ↳ Ein Schaf und eine Ziege.
        var herd=v.HerdAt(fold)!;herd.Animals.Single(a=>a.Kind=="schaf").Wool=Pasture.FleeceMax;  // ↳ Volles Vlies.
        var goat=herd.Animals.Single(a=>a.Kind=="ziege");goat.Udder=2*goat.Profile.Daily;  // ↳ Volles Euter nach zwei Tagen.
        Work(v,v.Herding(fold,"pas_shear"));v.Observe();  // ↳ Schur.
        long wool=v.S.Pasture!.Wool;  // ↳ Geschorene Portionen.
        Check(wool>0&&Chronicle.Measure(v.S,"wolle")==wool&&v.Annals.Honours.SingleOrDefault(h=>h.Id=="wolle_1") is {} shorn&&shorn.Proof==wool&&Told(v,"Erste Schur")==1,"Erste Schur");  // ↳ Beleg mit allen Portionen der Schur.
        Work(v,v.Herding(fold,"pas_milk"));v.Observe();  // ↳ Melkgang.
        long milk=v.S.Pasture!.Milk;  // ↳ Gemolkene Liter.
        Check(milk>0&&Chronicle.Measure(v.S,"milch")==milk&&v.Annals.Honours.SingleOrDefault(h=>h.Id=="milch_1") is {} milked&&milked.Proof==milk&&Told(v,"Erste Milch")==1,"Erste Milch");  // ↳ Beleg mit den Litern des Gangs.
        // Ein Streifzug in den Talwald braucht keine Angel.
        var quote=v.PreviewForay(Outskirts.Forest);Check(quote.Ok,"Streifzug möglich · "+quote.Problem);  // ↳ Vorschau des Kerns.
        Work(v,v.Foray(quote));v.Observe();  // ↳ Gang, Rückkehr und Heimweg.
        Check(v.S.Outskirts!.Trips==1&&Chronicle.Measure(v.S,"streifzug")==1&&v.Annals.Honours.SingleOrDefault(h=>h.Id=="streifzug_1") is {Proof:1}&&Told(v,"Aufbruch ins Umland")==1,"Erster Streifzug");  // ↳ Ein Gang, eine Stufe.
        var lines=v.ChronicleLines("Imkerei");  // ↳ Suche in der Hofchronik.
        Check(lines.Any(l=>l is {Kind:"Auszeichnung",Title:"Erster Honig"}&&l.Text==$"Das erste Glas Honig vom eigenen Bienenstand. Beleg · Imkerei {jars} Gläser Honig."),"Zeile in der Hofchronik");  // ↳ Text, Einheit und Beleg.
        // Abgabe und Abbau nehmen weder Zähler noch Stufen zurück.
        int entries=v.Annals.Honours.Count,points=v.Standing().Points;  // ↳ Stand vor der Abgabe.
        Work(v,v.Beekeeping(hive,"bee_give"));Yes(v.Dismantle(hive));v.Observe();  // ↳ Volk an den Imkerverein, leere Beute abbauen.
        Check(v.S.Apiary!.Hives.Count==0&&Chronicle.Measure(v.S,"honig")==jars&&v.Annals.Honours.Count==entries&&v.Standing().Points==points,"Abbau nimmt nichts zurück");  // ↳ Die Gläser bleiben gezählt.
        var copy=Reload(v);  // ↳ Speichern und Laden.
        Check(keys.All(k=>Chronicle.Measure(copy.S,k)==Chronicle.Measure(v.S,k))&&copy.Annals.Honours.SequenceEqual(v.Annals.Honours),"Nach dem Laden gleich");  // ↳ Zähler und Einträge bleiben.
        // Ein Spielstand der Fassung davor kennt 126 Auszeichnungen und keine dieser Stufen. Beim Laden kommen sie still dazu.
        var older=Reload(v);older.Annals.Honours.RemoveAll(h=>keys.Contains(HonourBook.ById[h.Id].Track.Key));older.Annals.Known=old;  // ↳ Wie vor dieser Ergänzung gespeichert.
        older=Reload(older);int notes=Honoured(older).Length;  // ↳ Der Stand ist gültig und lädt.
        older.BeginObserving();  // ↳ Nachtrag vor dem ersten Vergleich der Hofpost.
        Check(keys.All(k=>Entered(older,k+"_1"))&&older.Annals.Known==HonourBook.All.Count&&older.Annals.Honours.Count==entries&&  // ↳ Alle vier ersten Stufen.
            older.Annals.Honours.Where(h=>keys.Contains(HonourBook.ById[h.Id].Track.Key)).All(h=>h.Day==older.F.Day)&&older.Observe()==null&&Honoured(older).Length==notes,"Stiller Nachtrag beim Laden");  // ↳ Mit dem Tag des Ladens und ohne Meldung.
        Console.WriteLine($"OK WERTUNGEN FÜR TIERE UND UMLAND · Imkerei, Schäferei, Ziegenhaltung und Streifzüge mit je drei Stufen hinter den älteren Wertungen · erste Stufen aus {jars} Gläsern Honig, {wool} Portionen Wolle, {milk} Litern Milch und einem Streifzug mit Tag, Beleg und Hofpost · Abbau nimmt nichts zurück · Stand der Fassung davor bekommt vier Stufen still beim Laden");  // ↳ Nachweis im Kernlauf.
    }  // ↳ Ende von Husbandry

    public static void Run(){  // ↳ Definiert die Aktion Run
        Catalogue();  // ↳ Ruft Catalogue auf
        FirstSeason();  // ↳ Ruft FirstSeason auf
        Silence();  // ↳ Ruft Silence auf
        Years();  // ↳ Ruft Years auf
        OlderSaves();  // ↳ Ruft OlderSaves auf
        Patrons();  // ↳ Ruft Patrons auf
        Breeding();  // ↳ Ruft Breeding auf
        Staff();  // ↳ Ruft Staff auf
        Husbandry();  // ↳ Wertungen für Imkerei, Schafe, Ziegen und Streifzüge (BP-094.16).
        Tampering();  // ↳ Ruft Tampering auf
    }  // ↳ Ende von Run
}  // ↳ Ende von ChronicleTests
