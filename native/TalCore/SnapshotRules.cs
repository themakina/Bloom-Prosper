using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

/// <summary>Domain checks shared by the writer and reader. The reader can reuse the validated world.</summary>
internal static class SnapshotRules  // ↳ Definiert die Klasse SnapshotRules
{  // ↳ Beginn von SnapshotRules
    internal static void Require(bool ok, string detail)  // ↳ Definiert die Aktion Require
    {  // ↳ Beginn von Require
        if (!ok) throw new InvalidDataException($"Ungültiger Tal-Spielstand ({detail}).");  // ↳ Lehnt die Eingabe mit InvalidDataException ab, falls !ok
    }  // ↳ Ende von Require

    internal static Valley Validate(State s, bool loading = false)  // ↳ Definiert Validate mit Rückgabetyp Valley
    {  // ↳ Beginn von Validate
        Require(s.Version == 2 && s.Body.Valid && s.Name == Valley.Clean(s.Name) && s.People.Count == 6 &&  // ↳ Prüft „Welt“
                s.Land.Count == 9 && s.Sites.Count is > 0 and <= 5184 && s.Journal.Count <= 60 &&  // ↳ Verknüpft die Teilausdrücke mit ==
                s.Journal.All(line => line.Length <= 512), "Welt");  // ↳ Ruft s.Journal.All auf
        var f = s.Farm;  // ↳ Initialisiert f mit s.Farm
        Require(s.People.All(p => p.Road.Count <= Cell.Count), "Weglänge");  // ↳ Prüft „Weglänge“
        Require(f.Day is >= 1 and < 10_000_000, "Spieltag");  // ↳ Prüft „Spieltag“
        Require(s.VillageEdition is 0 or 1 or 2,"Unbekannter Ortsgrundriss");  // ↳ Unterstützt die beiden bisherigen Dorfpläne und die variablen Marktstandorte.
        var original = Valley.Populate(s.Seed, s.Name, s.Male, s.VillageEdition,s.Fishery!.Lake&&s.Fishery.LaterLake==0);  // ↳ Initialisiert original mit Valley.Populate(s.Seed, s.Name, s.Male, s…
        Require(s.MarketShift==original.S.MarketShift,"Fachmarktstandort passt nicht zum Ortsgrundriss");  // ↳ Prüft die Lage anhand der Welt, auch bei fehlendem Versatz oder nachträglichen Angaben in älteren Höfen.
        Site? extra=null;  // ↳ Initialisiert extra mit null
        if(s.Fishery.LaterLake!=0){  // ↳ Führt den Zweig aus, wenn s.Fishery.LaterLake!=0
            Require(s.Fishery.Lake&&s.Fishery.LaterLake>=original.F.Next,"Dorfsee-ID");  // ↳ Prüft „Dorfsee-ID“
            extra=original.VillageInfill(s.Fishery.LaterLake);  // ↳ Setzt extra auf original.VillageInfill(s.Fishery.LaterLake…
            Require(extra!=null&&s.Sites.Contains(extra),"Dorfsee im Bestand");  // ↳ Prüft „Dorfsee im Bestand“
        }  // ↳ Ende von Bedingung s.Fishery.LaterLake!=0
        Require(Valley.ValidRequests(f,original.F.World.Seed), "Region");  // ↳ Prüft die ursprüngliche Handelsregion unabhängig von der aktuellen Bezeichnung.
        Require(s.Shifts >= 0 && s.Shifts <= f.Day && s.Trips is >= 0 and <= 4 &&  // ↳ Prüft „Schicht“
                (s.Shifts == f.Day || s.Trips == 0) && s.Spoiled >= 0, "Schicht");  // ↳ Ergänzt die Argumente von Require
        s.Water.Validate();  // ↳ Ruft s.Water.Validate auf
        if(s.Water.Quality is {} q){  // ↳ Führt den Zweig aus, wenn s.Water.Quality is {} q
            var beds=f.Tiles.Select(t=>t.Id).ToHashSet();  // ↳ Initialisiert beds mit f.Tiles.Select(t=>t.Id).ToHashSet()
            Require(q.LastDose==null||q.LastDose.All(p=>beds.Contains(p.Key)&&p.Value.Valid&&p.Value.Litres is >0 and <=60),  // ↳ Prüft „Letzte Wassergabe“
                "Letzte Wassergabe");  // ↳ Übergibt "Letzte Wassergabe"
            Require(q.Valid(s.Water,f.Day,s.Seed)&&q.Root.Keys.All(beds.Contains),"Wasserherkunft, Salzfracht oder Messwerte");  // ↳ Prüft „Wasserherkunft, Salzfracht oder Messwerte“
            decimal charged=f.Reports.Sum(row=>row.Log.Expense.GetValueOrDefault("Wasseraufbereitung"))  // ↳ Initialisiert charged mit f.Reports.Sum(row=>row.Log.Expense…
                +f.Log.Expense.GetValueOrDefault("Wasseraufbereitung");  // ↳ Ergänzt den Wert für charged
            Require(f.Day-f.Reports.Count<=q.Since?charged==q.TreatmentPaid:charged<=q.TreatmentPaid,  // ↳ Prüft „Aufbereitung und Ausgaben stimmen nicht überein“
                "Aufbereitung und Ausgaben stimmen nicht überein");  // ↳ Übergibt "Aufbereitung und Ausgaben stimmen nicht…
        }  // ↳ Ende von Bedingung s.Water.Quality is {} q
        Require(s.Water.Total <= 144L * f.Day, "Wasserbilanz");  // ↳ Prüft „Wasserbilanz“
        Require(s.Land.Select(p => p.Key).Distinct().Count() == 9, "Flurstücke");  // ↳ Prüft „Flurstücke“
        foreach (var p in original.S.Land)  // ↳ Verarbeitet jedes p aus original.S.Land
            Require(s.Land.Contains(p) || p.Owner == -1 && s.Land.Contains(p with { Owner = 0, Price = 0 }),  // ↳ Prüft „Grundstück oder Preis“
                "Grundstück oder Preis");  // ↳ Übergibt "Grundstück oder Preis"
        var joined = new HashSet<Cell> { default };  // ↳ Initialisiert joined mit ein neues Objekt vom Typ HashSet<Cell>
        for (int i = 0; i < 8; i++)  // ↳ Wiederholt den Schritt, solange i < 8
            foreach (var parcel in s.Land.Where(p => p.Owner == 0))  // ↳ Verarbeitet jedes parcel aus s.Land.Where(p => p.Owner == 0)
                if (joined.Any(c => Math.Abs(c.X - parcel.Key.X) + Math.Abs(c.Z - parcel.Key.Z) == 1))  // ↳ Ergänzt parcel.Key in joined, falls joined.Any(c => Math.Abs(c.X - parcel…
                    joined.Add(parcel.Key);  // ↳ Ergänzt parcel.Key in joined
        Require(joined.Count == s.Land.Count(p => p.Owner == 0), "Verbindung zum Hof");  // ↳ Prüft „Verbindung zum Hof“

        var sites = s.Sites.ToDictionary(b => b.Id);  // ↳ Initialisiert sites mit s.Sites.ToDictionary(b => b.Id)
        Require(Valley.ValidGardenFurniture(sites),"Zuordnung von Stühlen und Schirm zur Terrasse");  // ↳ Jeder Stellplatz gehört zu genau einem Teil der richtigen Art.
        Require(SiteMark.Valid(s.Marks,sites),"Kennzeichen eigener Objekte und Terrassenteile");  // ↳ Prüft denselben Bestand vor dem Speichern und beim Öffnen.
        Require(s.ParasolTemplate==null||s.ParasolTemplate.Valid,"Muster und Farbtöne der Schirmvorlage");  // ↳ Lässt ältere Höfe ohne Vorlage zu und prüft beide gespeicherten Stofffarben.
        Require(s.Finish==null||s.Finish.Site==original.Home.Id&&s.Finish.Valid(original.AddressOf(original.Home).Finish),"Lasur des eigenen Landhauses");  // ↳ Schützt fremde Fassaden und erhält den bisherigen Vergleich des Ortskerns.
        foreach (var native in original.S.Sites)  // ↳ Verarbeitet jedes native aus original.S.Sites
        {  // ↳ Beginn von Schleife über original.S.Sites
            if(native.Kind=="wood"&&native.Owner==-1&&joined.Contains(Valley.Plot(native.At))){  // ↳ Führt den Zweig aus, wenn native.Kind=="wood"&&native.Owner=…
                Require(!sites.TryGetValue(native.Id,out var tree)||tree==native with{Owner=0},"Übernommener Baumbestand");  // ↳ Prüft „Übernommener Baumbestand“
            }else Require(sites.GetValueOrDefault(native.Id) == native, "Ortskern oder Starthof");  // ↳ Ende von Bedingung native.Kind=="wood"&&native…
        }  // ↳ Ende von Schleife über original.S.Sites
        Require(s.Fallen>=0 && s.Trees.Count==s.Sites.Count(x=>x.Kind=="apple")&&s.Trees.DistinctBy(x=>x.Id).Count()==s.Trees.Count,"Streuobst");  // ↳ Prüft „Streuobst“
        Require(s.Trees.All(t=>(uint)t.BoughMemory<(1u<<(3*FruitTree.Spurs))),"Fruchtzweige");  // ↳ Keine unsichtbaren Bits außerhalb der sechs Zweigverläufe.
        foreach(var t in s.Trees)  // ↳ Verarbeitet jedes t aus s.Trees
            Require(sites[t.Id].Kind=="apple"&&t.Days>=0&&t.Days<f.Day&&t.LastPick>=0&&t.LastPick<=t.Days&&t.Frost is >=0 and <=FrostLedger.Blossom&&  // ↳ Prüft „Baumzustand“
                t.Moisture is >=0 and <=4&&(t.Fruit==0?t.RipeDay==0:Valley.ValidFruit(t,sites[t.Id])&&  // ↳ Ergänzt die Argumente von Require
                t.RipeDay>0&&t.RipeDay<=f.Day&&t.RipeDay>f.Day-7),"Baumzustand");  // ↳ Verknüpft die Teilausdrücke mit >
        Require(Valley.OrchardValid(s),"Winterruhe oder Fallobst");  // ↳ Ruhe in zulässiger Reihenfolge, Fallobst am Baum und in der Kiste.
        long ungraded=s.Trees.Sum(t=>(long)t.Ground);  // ↳ Auch große ungültige Mengen müssen ohne Überlauf vergleichbar bleiben.
        if(s.Windfall is {} boxes)foreach(var box in boxes){  // ↳ Aufgelesene Früchte liegen nicht mehr unter dem Baum.
            ungraded+=box.N;  // ↳ Bis zum Sichten zählen auch die faulen Früchte in der Kiste mit.
            Require(!sites.TryGetValue(box.Tree,out var sourceTree)||sourceTree.Kind=="apple"&&sourceTree.Cultivar==box.Cultivar,"Herkunft des Fallobsts");  // ↳ Nach einem Abbau bleibt die Nummer gültig, ein vorhandener Baum muss zur Sorte passen.
        }  // ↳ Ende der Kistenprüfung.
        Require(ungraded<=s.Fallen,"Mehr Fallobst als vom Baum gefallen");  // ↳ Gesichtete oder zerfallene Früchte fehlen zu Recht im gegenwärtigen Bestand.
        Dictionary<Cell,List<Site>> occupied=[];  // ↳ Indexiert auch mehrere getrennte Konturen in einer Randzelle.
        foreach (var site in s.Sites)  // ↳ Verarbeitet jedes site aus s.Sites
        {  // ↳ Beginn von Schleife über s.Sites
            Require(site.BuiltDay>=0&&site.BuiltDay<=f.Day&&(site.BuiltDay==0||site.Owner==0)&&  // ↳ Prüft „Bauobjekt“
                site.At.Inside && site.ValidBays && site.Id > 0 && site.Id < f.Next && site.Dir is >= 0 and <= 3 &&  // ↳ Ergänzt die Argumente von Require
                    (site.Id < original.F.Next || site==extra || site.Owner == 0 &&  // ↳ Ergänzt die Argumente von Require
                    (site.Kind is "bed" or "yard" or "pot" or Valley.HouseKind || ChairFinish.Linked(site.Kind) || Valley.Plannable(site.Kind))), "Bauobjekt");  // ↳ Neue Bauten nur aus Bauplänen samt Bienenstand und Offenstall. Die zusätzlichen Stellplätze benötigen eine gültige Zuordnung zur Terrasse.
            if(site.Chairs is {} chairs)Require(ChairDeck.Block(site,chairs)==null,"Sitzlage und Zugang an der Terrasse");  // ↳ Nach Prüfung von Drehung und Eigentum die beiden gespeicherten Plätze räumlich prüfen.
            if(site.Entrance&&(site.Angled||site.Rows>1||site.Kind=="yard"||site.House!=null))  // ↳ Lampen haben keine Tür. Die Haustür des Eigenheims führt ebenfalls auf eigenes Land.
                Require(site.Door.Inside&&joined.Contains(Valley.Plot(site.Door)), "Eingang außerhalb des Hofs");  // ↳ Prüft „Eingang außerhalb des Hofs“
            foreach (var c in site.Cells()){  // ↳ Hält Grundstücksgrenzen unabhängig von der freien Position ein.
                Require(c.Inside&&(site.Owner!=0||joined.Contains(Valley.Plot(c))),"Baufläche");  // ↳ Prüft jeden vom Umriss berührten Meter.
                if(!occupied.TryGetValue(c,out var neighbours))occupied[c]=neighbours=[];  // ↳ Beschränkt den Vergleich auf mögliche Nachbarn.
                foreach(var neighbour in neighbours)Require(!site.Intersects(neighbour),"Baufläche");  // ↳ Dieselbe Geometrie wie beim Platzieren verhindert Überlappungen in Spielständen.
                neighbours.Add(site);  // ↳ Merkt sich diesen Grundriss für alle folgenden Objekte.
            }  // ↳ Die vollständige Fläche ist geprüft.
        }  // ↳ Erst danach stehen alle Türen für die Prüfung bereit.
        foreach(var mast in s.Sites.Where(x=>x.Kind=="parasol"))  // ↳ Erst nach der Prüfung aller Maße und Winkel die überstehenden Dächer abgleichen.
            Require(!s.Sites.Any(x=>x.Id!=mast.Id&&mast.ParasolHits(x)),"Freier Platz für das Schirmdach");  // ↳ Dachkollisionen können auch über voneinander getrennten Bodenzellen auftreten.
        Require(FenceTrace.ConsistentMoves(s.Sites),"Einheitliche Lage der freien Zaunlinie");  // ↳ Ein Umzug betrifft alle verbliebenen Stücke desselben Auftrags.
        Require(s.Sites.Count(x=>x.Kind==Valley.HouseKind)<=1,"Eigenheim");  // ↳ Ein Hof hat höchstens ein Eigenheim (BP-021.25).
        foreach(var site in s.Sites.Where(s=>s.Pivot!=null||s.Fence!=null||s.House!=null))  // ↳ Bezieht frei gebaute Objekte und das Eigenheim in beide Prüfungsrichtungen ein.
            Require(!s.Sites.Any(b=>b.Id!=site.Id&&(b.BlocksEntrance(site)||site.BlocksEntrance(b))),"Freier Zugang");  // ↳ Keine Wand darf den Abschnitt zur Tür schneiden.
        Require(s.Sites.Count(x => x.Outline == "pump") <= 1 &&  // ↳ Prüft „Regenstation“
                (s.Water.Reserve == 0 && s.Water.Program==null || s.Sites.Any(x => x.Kind == "pump")), "Regenstation");  // ↳ Ergänzt die Argumente von Require
        Require(s.Plans==null||s.Plans.Count is >0 and <=Blueprint.Limit&&s.Plans.All(item=>item is {Valid:true}),"Bauphasen");  // ↳ Prüft „Bauphasen“
        Require(Valley.ValidSections(s),"Vollständige Mischbeete");  // ↳ Prüft „Vollständige Mischbeete“
        foreach(var t in f.Tiles){  // ↳ Prüft die Punktzahl vor allen Berechnungen mit dem geladenen Pflanzmuster.
            var site=sites[t.Id];t.SquareMetres=site.Form?.Area??4;  // ↳ Die Beetkontur gibt die tatsächliche Fläche vor.
            Require(t.SpotCount==0||t.SpotCount>0&&site is {Kind:"bed",Owner:0}&&t.Density==0&&Valley.Content.Crop(t.Crop)&&  // ↳ Leere Beete, fremde Flächen und Gewächshäuser tragen keine Punktsaat.
                t.SpotCount<=Planting.For(Valley.Content.Goods[t.Crop]).On(t.SquareMetres).Plants&&  // ↳ Ermittelt die Höchstzahl vor der Bindung des geladenen Hofkatalogs.
                s.Diary?.Nature?.Beds.GetValueOrDefault(t.Id)?.Positions?.Count==t.SpotCount,"Punktsaat im Beet");  // ↳ Jeder gesetzte Punkt braucht einen gespeicherten Wurzelort.
        }  // ↳ Anschließend können auch die Pflanzenchroniken sicher geprüft werden.
        Require(s.Projects==null||s.VillageEdition==2&&Valley.ValidProjects(s.Projects,s.Farm.Day),"Dorfprojekte");  // ↳ Gaben nur mit Dorfleben, in der Folge des Katalogs und in ihren Grenzen; vor Hofchronik und Lohnzetteln, die die Wirkungen lesen (BP-088.05).
        ValidateFarm(f, s, sites);  // ↳ Ruft ValidateFarm auf

        var valley = new Valley(s, applyWeather: loading);  // ↳ Initialisiert valley mit ein neues Objekt vom Typ Valley
        Require(valley.ValidDeal(),"Liefervertrag");  // ↳ Gleicht die Abholung im bereits geprüften Tal mit dem Warenbuch ab.
        Require(valley.ValidLocalNames(original.S.Village),"Ortsname oder Bewohner des Wohnviertels");  // ↳ Prüft die Namen nach den Wachstumsbelegen gegen die bereits rekonstruierte Gründung.
        Require(valley.ValidEarth(original.F.Next), "Gelände oder laufende Erdarbeiten");  // ↳ Prüft „Gelände oder laufende Erdarbeiten“
        if(s.Terrain!=null)foreach(var site in s.Sites.Where(b=>b.Fence!=null))  // ↳ Die Höhenkarte selbst wurde bereits auf gültige Ausmaße geprüft.
            foreach(var c in site.Cells())Require(s.Terrain.Flat(site with{At=c,Fence=null}),"Zaun auf unebenem Gelände");  // ↳ Auch überstehende Pfosten müssen eben stehen.
        var doors = s.Sites.Where(x => x.Entrance).Select(x => x.Door);  // ↳ Initialisiert doors mit s.Sites.Where(x => x.Entrance).Select(x =>…
        Require(valley.Map.Connected(valley.Home.Door, doors.Concat(s.People.Select(p => p.At))  // ↳ Prüft „Erreichbarkeit“
            .Concat(s.People.SelectMany(p => p.Jobs.Select(j => j.Goal)))), "Erreichbarkeit");  // ↳ Ergänzt die Argumente von doors.Concat(s.People.Select…
        Require(!s.MovedIn||valley.OwnHouse?.House?.Fixture(PieceRole.Bed)!=null,"Wohnort im Eigenheim");  // ↳ Wer im Eigenheim wohnt, hat dort ein erreichbares Bett (BP-021.41).
        // Old snapshots had a single sale already in transit, without a picking step.
        // Lock the corresponding stock once, after validating lots and before resuming.
        if(loading)foreach(var a in s.People.Take(2))  // ↳ Führt den Zweig aus, wenn loading
            if(a.Dispatch==null&&(a!=valley.Player||s.Bouquet?.Phase!=BouquetPhase.Transit)&&a.Jobs.FirstOrDefault() is {Tool:"sell",Request:0,Units:>=1 and <=24} sale)  // ↳ Setzt a.Dispatch auf valley.Allocate(sale.K,sale.Q,sale.Units), falls a.Dispatch==null&&a.Jobs.FirstOrDefault(…
            {  // ↳ Nur der ältere Verkauf ohne Kommissionierung benötigt eine nachträgliche Auswahl.
                a.Dispatch=valley.Allocate(sale.K,sale.Q,sale.Units);  // ↳ Die wie bisher zugeteilten Stücke vor dem Fortsetzen prüfen.
                valley.RememberSale();  // ↳ Erst die zugeteilte Liste kann beim nächsten Speichern verglichen werden.
            }  // ↳ Ende der Übernahme älterer Verkäufe.
        if(loading)valley.ReleaseCanVisit();  // ↳ Stände bis 1.3.0.0: Küchen-, Kompost- oder Wassergang neben der Kanne der Hilfskraft zurücknehmen, bevor die Kannenregel prüft.
        Require(s.Disconnected==null||s.Disconnected.All(i=>valley.By(i) is {} site&&Valley.ControlFor(site)!=null),"Schaltzustände");  // ↳ Prüft „Schaltzustände“
        Require(valley.ValidRetail(),"Fachmarkt, Ladung oder Einkaufsbeleg");  // ↳ Prüft „Fachmarkt, Ladung oder Einkaufsbeleg“
        Require(valley.ValidFittings(),"Einbauten, Regalplätze oder Bauteile");  // ↳ Einbauten nur an eigenen passenden Häusern mit gekauften Teilen (BP-021.32).
        Require(valley.ValidStaff(),"Personal, Schicht oder Lohnzettel");  // ↳ Prüft „Personal, Schicht oder Lohnzettel“
        Require(s.Intelligence==null||s.Intelligence.Valid(s),"Bloom Intelligence, Rechte oder Verhandlungsverlauf");  // ↳ Prüft „Bloom Intelligence, Rechte oder Verhandlungsverlauf“
        Require(s.Dry==null||s.Dry.Valid(s.Farm.Day),"Trockenperiode, Grundwasser oder Kundenvertrauen");  // ↳ Prüft „Trockenperiode, Grundwasser oder Kundenvertrauen“
        Require(s.Wet==null||s.Wet.Valid(s.Farm.Day,s.Farm.Next),"Dauerregen, Staunässe oder Drainage");  // ↳ Prüft „Dauerregen, Staunässe oder Drainage“
        Require(s.Frost==null||s.Frost.Valid(s.Farm.Day,s.Farm.Next),"Spätfrost, Vlies oder Blütenfrost");  // ↳ Prüft „Spätfrost, Vlies oder Blütenfrost“
        Require(s.Heat==null||s.Heat.Valid(s.Farm.Day),"Hitzetage am Hof");  // ↳ Prüft „Hitzetage am Hof“
        Require(s.Downpour==null||s.Downpour.Valid(s.Farm.Day,s.Farm.Next),"Gewittergüsse oder Hagelnetze am Hof");  // ↳ Prüft „Gewittergüsse oder Hagelnetze am Hof“
        Require(s.GuestDay==null||s.GuestDay.Valid(s.Farm.Day),"Gästetag");  // ↳ Ein Gästetag gilt nur am laufenden Tag und in seinen Grenzen (BP-094.13).
        Require(s.Events==null||s.VillageEdition==2&&s.Events.Valid(s.Farm.Day,s.Farm.Options.Length),"Dorfkalender");  // ↳ Termine nur auf Höfen mit Dorfleben, geordnet, mit freiem Tag dazwischen und im Planungsfenster, Festformen nur am Schautag und stimmig (BP-088).
        Require(s.Station==null||s.Station.Valid(s.Farm.Day,s.Farm.Next),"Wetterstation, Talprognose oder Rückschau");  // ↳ Prüft Standort, offene Ansage und Einträge der Wetterstation.
        Require(s.Soil==null||s.Soil.Valid(s.Farm.Day,s.Farm.Next),"Messungen in Saattiefe");  // ↳ Prüft Tag, Uhrzeit, Beet, Tiefe und Werte der Bodenmessungen (BP-103.15).
        Require(valley.ValidGlass(),"Lüftung, Fensteröffner oder Schattierung im Gewächshaus");  // ↳ Prüft Teile, Zustand und Tagesprotokoll je Gewächshaus (BP-045.06/07).
        Require(s.Tape==null||s.Tape.Valid(s.Farm),"Börse im Tal, Kurse, Marktmeldungen oder Weltmarkt");  // ↳ Prüft Schwung, laufende Meldungen, Auswahl für morgen und Talindex (BP-066.11) sowie die Lesung des Weltmarkts (BP-066.12).
        Require(s.Director==null||s.VillageEdition==2&&s.Director.Valid(s.Farm.Day),"Spielleitung, Vorschläge oder Verlauf");  // ↳ Nur mit Dorfleben, Vorschläge im Fenster des Dorfkalenders (BP-088.03).
        Require(s.Friends==null||s.Friends.Valid(s.Farm.Day),"Freundschaften im Dorf");  // ↳ Prüft Punkte, Stufen, Gespräche und Geschenke der Freundschaften.
        Require(valley.ValidMemory(),"Erinnerungen im Tal");  // ↳ Prüft Kreise, Personen, Arten, Gewichte, Tage und Obergrenzen der Erinnerungen (BP-083.05).
        Require(s.Gauges==null||s.Gauges.Valid(s.Farm.Day,s.Farm.Next),"Regenmesser, Plätze oder Ablesungen");  // ↳ Prüft Plätze, Inhalt und Rückschau der Regenmesser (BP-103.14).
        Require(s.Water.Soaked<=s.Farm.Day,"Regen im Boden");  // ↳ Die Teilgabe aus Regen liegt nicht in der Zukunft.
        Require(s.Hose==null||s.Hose.Valid(s.Farm.Day),"Schlauchwagen");  // ↳ Kauftag und Zähler des Schlauchwagens (BP-042.09).
        Require(s.Bentonite==null||s.Bentonite.Valid(s.Seed,s.Farm.Day),"Bentonit");  // ↳ Nur Sandfelder, bezahlt nach Fläche (BP-040.07).
        Require(s.Outskirts==null||s.Outskirts.Valid(s.Farm),"Streifzüge ins Umland");  // ↳ Orte, Waren, Vorräte und Besuchstage des Umlands (BP-093.01).
        Require(valley.ValidSurvey(),"Landkarte mit erkundeten Gebieten");  // ↳ Erkundung am Rand des Bekannten, Tage, Besuche, Vorräte und Funde (BP-012.01).
        Require(valley.ValidTowns(),"Handel mit Nachbarorten");  // ↳ Besuchte Orte, Erlöse, Nachwirkung und ein laufender Handelsgang mit gebundener Ware (BP-012.03).
        Require(valley.ValidOutfields(),"Außenflächen");  // ↳ Gekaufte Flächen, Preise der Kauffolge, Wege, Pacht, Vorräte und ein laufender Gang zur Fläche (BP-012.05).
        ValidatePeople(valley, original, sites);  // ↳ Ruft ValidatePeople auf
        return valley;  // ↳ Liefert valley
    }  // ↳ Ende von Validate

    static void ValidateFarm(Farm f, State s, Dictionary<int, Site> sites)  // ↳ Definiert die Aktion ValidateFarm
    {  // ↳ Beginn von ValidateFarm
        var book = Valley.Content;  // ↳ Initialisiert book mit Valley.Content
        Require(f.Schema == 4 && f.Next is > 0 and < 1_000_000_000 &&  // ↳ Prüft „Hof und Zeit“
                f.Calendar == f.Day - 1 && Euro.Valid(f.Money) && f.Health is >= 0 and <= 100 &&  // ↳ Verknüpft die Teilausdrücke mit ==
                f.Minutes is >= 0 and < 1440 && f.Played >= 0 && double.IsFinite(f.Played) &&  // ↳ Ergänzt die Argumente von Require
                f.Options.Length is 7 or 14 or 28 && f.Options.Pace is 1 or 2 or 4 && f.Options.Reserve &&  // ↳ Ergänzt die Argumente von Require
                book.Weather.ContainsKey(f.Weather) && book.Weather.ContainsKey(f.Forecast), "Hof und Zeit");  // ↳ Sucht f.Weather in book.Weather
        Require(f.Settled == 0 || f.Settled > 0 && f.Settled <= f.Day && f.Stats.GetValueOrDefault("sold") > 0, "Laufender Hof");  // ↳ Der Tag liegt nie nach heute und setzt einen Verkauf voraus (BP-136.09).
        Require(f.Up["house"] == s.Sites.Where(x => x.Kind == "shed").Sum(x=>x.Modules) && f.Up["bag"] is 0 or 1 &&  // ↳ Prüft „Hofausstattung“
                f.Up["water"] == 0 && f.Up["kitchen"] == s.Workshops.Count && f.Orders.Count == 0 && f.Kitchen.Count <= (Workshop.Slots+Workshop.Cooling)*s.Workshops.Count, "Hofausstattung");  // ↳ Verknüpft die Teilausdrücke mit ==
        Valley.CheckDiary(s);  // ↳ Ruft Valley.CheckDiary mit s auf
        Valley.CheckPacks(s);  // ↳ Ruft Valley.CheckPacks mit s auf
        Require(Valley.ValidLedger(s),"Warenbelege, Kühlzellen oder Verbrauch");  // ↳ Prüft „Warenbelege, Kühlzellen oder Verbrauch“
        if(s.Water.Program is {BatterySite:>0} program)  // ↳ Ursprüngliche Stationen benötigen keinen Schuppen.
            Require(s.Flow?.Rooms.GetValueOrDefault(program.BatterySite) is {Solar:true,Battery:not null}&&  // ↳ Jeder gespeicherte Anschluss muss einen installierten Speicher besitzen.
                s.Sites.Any(x=>x.Kind=="pump"&&x.Owner==0)&&s.Sites.Any(x=>x.Id==program.BatterySite&&x.Kind=="shed"&&x.Owner==0),"Stromanschluss der Regenstation");  // ↳ Beide Enden der Leitung gehören zum eigenen Hof.
        Require(Valley.ValidUpkeep(s),"Verschleiß und Wartung");  // ↳ Prüft „Verschleiß und Wartung“
        Require(f.Seeds.Count == book.Start.Seeds.Count && book.Start.Seeds.Keys.All(k => f.Seeds[k] is >= 0 and <= 100_000_000)  // ↳ Prüft „Saatgut und Vorräte“
                && book.Supplies.Keys.All(k => f.Items[k] is >= 0 and <= 100_000_000) &&  // ↳ Ergänzt die Argumente von Require
                book.Start.Stats.Keys.All(k => Euro.Valid(f.Stats[k]) && (k=="revenue"||f.Stats[k]%1==0)) && book.Start.Record.Keys.All(k => Euro.Valid(f.Record[k])),  // ↳ Ruft All auf
                "Saatgut und Vorräte");  // ↳ Übergibt "Saatgut und Vorräte"
        Require(f.Market.Count == book.Goods.Count && book.Goods.Keys.All(k => f.Market[k] is var quote &&  // ↳ Prüft „Preise“
                quote.Supply is >= 0 and < 1_000_000_000 && quote.Interest is > 0 and <= 2 &&  // ↳ Ergänzt die Argumente von book.Goods.Keys.All
                quote.History.Count <= 28 && quote.History.All(p => Euro.Valid(p) && p <= 500)), "Preise");  // ↳ Verknüpft die Teilausdrücke mit <=
        foreach (var storage in new[] { f.Bag, f.House })  // ↳ Verarbeitet jedes storage aus new[] { f.Bag, f.House }
            Require(storage.Count == book.Goods.Count && book.Goods.Keys.All(k =>  // ↳ Prüft „Lagerbestand“
                storage[k].Length == 3 && storage[k].All(n => n >= 0 && n <= 300_000)), "Lagerbestand");  // ↳ Verknüpft die Teilausdrücke mit &&
        Require(f.Free(false) >= 0 && f.Free(true) >= 0 && f.Collection.All(e => Valley.Produce(e.Key) && e.Value >= 0) &&  // ↳ Prüft „Kapazität oder Inventar“
                f.Undo.Count == 0 && f.Claimed.Count == 0 && f.Chickens.Eggs == 0 && !f.Chickens.Fed &&  // ↳ Verknüpft die Teilausdrücke mit ==
                double.IsFinite(f.Player.X) && double.IsFinite(f.Player.Y), "Kapazität oder Inventar");  // ↳ Ruft double.IsFinite mit f.Player.X auf
        Require(f.World.News.Count <= 10 && f.World.Trace.Count <= 64 && f.World.Memory.Count <= 32 &&  // ↳ Prüft „Marktregion“
                f.World.Wallet.All(e => book.Buyers.TryGetValue(e.Key, out var buyer) &&  // ↳ Ruft f.World.Wallet.All auf
                    Euro.Valid(e.Value) && e.Value <= buyer.Budget), "Marktregion");  // ↳ Ruft Euro.Valid mit e.Value auf
        ValidateBooks(f, s);  // ↳ Ruft ValidateBooks auf
        Require(Financing.Valid(s),"Hofkasse, Ratenplan oder Gegenbuchung");  // ↳ Prüft „Hofkasse, Ratenplan oder Gegenbuchung“
        Require(CropCover.Valid(s),"Ernteversicherung, Beitrag oder Erstattung");  // ↳ Prüft „Ernteversicherung, Beitrag oder Erstattung“
        Require(TaxBook.Valid(s),"Steuern, Vorauszahlung oder Erstattung");  // ↳ Zahlungen gleich Tagesbuch, jeder Bescheid folgt aus seinem Steuerjahr (BP-071.10).
        Require(HouseholdBook.Valid(s),"Haushaltsbuch");  // ↳ Prüft „Haushaltsbuch“
        Require(Valley.ValidGate(s),"Hoftor der Nachbarhöfe");  // ↳ Haushaltsbuch, Vorrat und Betriebsbücher nennen dieselben Käufe am Hoftor (BP-086.03).
        Require(Valley.ValidSettlement(s),"Wohnviertel, Baugrenze oder Tagesfolge");  // ↳ Prüft die Entwicklung erst nach den zugehörigen Haushaltszahlungen.
        Require(Chronicle.Valid(s),"Hofchronik, Auszeichnungen oder Stammkunden");  // ↳ Prüft „Hofchronik, Auszeichnungen oder Stammkunden“
        Require(SkillBook.Valid(s),"Fertigkeiten der Hofleitung");  // ↳ Erfahrung und Tage der Fertigkeitsstufen (BP-056.08). Freischaltungen folgen daraus und werden nicht gespeichert.
        Require(Valley.ValidTakeovers(s),"Hofübergabe");  // ↳ Prüft Tage, Namen und Übergabebilanz jeder bestätigten Hofübergabe.
        Require(RuleBook.Valid(s),"Betriebsregeln oder ihr Verlauf");  // ↳ Prüft „Betriebsregeln oder ihr Verlauf“
        Require(Valley.ValidCostBook(s),"Betriebsrechnung");  // ↳ Prüft „Betriebsrechnung“
        Require(s.Books==null||s.Books.Assets.All(a=>a.Site==0||sites.GetValueOrDefault(a.Site)?.Kind is not ("chair" or "parasol" or "bistro" or "planter")),  // ↳ Schirm und Stühle sind bereits im Kaufpreis der Terrasse enthalten.
            "Terrassenteil mit eigener Anlagenkarte");  // ↳ Auch die Kennung eines noch nicht ausgebuchten Bauwerks bleibt gesperrt.
        var beds = f.Tiles.ToDictionary(b => b.Id);  // ↳ Initialisiert beds mit f.Tiles.ToDictionary(b => b.Id)
        Require(beds.Count == s.Sites.Count(x => x.Grows), "Beetanzahl");  // ↳ Prüft „Beetanzahl“
        foreach (var t in f.Tiles)  // ↳ Verarbeitet jedes t aus f.Tiles
        {  // ↳ Beginn von Schleife über f.Tiles
            Site site = sites[t.Id];  // ↳ Initialisiert site mit sites[t.Id]
            Require(site.Grows && t.Bed && !t.Water && t.X == site.At.X && t.Y == site.At.Z &&  // ↳ Prüft „Beet und Boden“
                    (t.Last == "" || book.Crop(t.Last)) && t.Care >= 0 && t.Soil.N is >= 0 and <= 100 &&  // ↳ Ergänzt die Argumente von Require
                    t.Soil.P is >= 0 and <= 100 && t.Soil.K is >= 0 and <= 100 &&  // ↳ Ergänzt die Argumente von Require
                    t.Soil.ValidMoisture, "Beet und Boden");  // ↳ Ergänzt die Argumente von Require
            Require((t.Soil.Layers==null||t.Soil.Layers.Day<f.Day&&t.Soil.Layers.Rest<=t.Soil.ExactMoisture*10)&&(t.Soil.BufferPh==null||s.Water.Quality!=null),"Bodenbilanz ohne abgeschlossenen Tag oder Wasserbuch");  // ↳ Weder künftige Nächte noch unbelegte pH-Werte zulassen.
            Require(t.RemainingCrop==0&&t.PickedCrop==0||t.SquareMetres>4&&book.Crop(t.Crop)&&t.Age>=book.Goods[t.Crop].Days&&  // ↳ Prüft „Teilernten“
                t.RemainingCrop>0&&t.PickedCrop>0&&(long)t.RemainingCrop+t.PickedCrop<=  // ↳ Bereits geerntete und noch stehende Mengen teilen sich dieselbe Obergrenze.
                Planting.For(book.Goods[t.Crop],t.SpotCount>0?0:1).On(t.SquareMetres).WithSpots(t.SpotCount).Yield+Valley.YieldRoom(t.Crop),"Teilernten");  // ↳ Bei Punktsaat begrenzen die tatsächlich gesetzten Pflanzen die Teilernte.
            Require(t.Exposure is >=0 and <=2&&(t.Crop!=""||t.Exposure==0),"Standortbelastung");  // ↳ Prüft „Standortbelastung“
            Require(Game.ValidRotation(t,book,f.Day),"Kohlpause");  // ↳ Räumungstag und Kohlpause im gültigen Bereich (BP-040.04).
            Require(Planting.Valid(t.Density) && (t.Crop!=""||t.Density==0),"Pflanzabstand");  // ↳ Prüft „Pflanzabstand“
            Require(t.Crop == "" ? t.Age == 0 && t.Round == 0 : book.Crop(t.Crop) &&  // ↳ Prüft „Kultur“
                    t.Age >= 0 && t.Age <= book.Goods[t.Crop].Days && t.Round >= 0 &&  // ↳ Verknüpft die Teilausdrücke mit >=
                    t.Round < book.Goods[t.Crop].Cycles, "Kultur");  // ↳ Verknüpft die Teilausdrücke mit <
        }  // ↳ Ende von Schleife über f.Tiles
        var ids = sites.Keys.ToHashSet();  // ↳ Initialisiert ids mit sites.Keys.ToHashSet()
        Require(Valley.ValidRoutes(s,ids),"Lieferpläne");  // ↳ Prüft „Lieferpläne“
        Require(Valley.ValidBin(s,ids),"Reststoffe und Kompost");  // ↳ Prüft „Reststoffe und Kompost“
        if(f.World.Open is {} request)  // ↳ Prüft „Anfrage-ID“, falls f.World.Open is {} request
            Require(request.Id>0&&request.Id<f.Next&&ids.Add(request.Id),"Anfrage-ID");  // ↳ Prüft „Anfrage-ID“
        foreach(var group in s.Zones)  // ↳ Verarbeitet jedes group aus s.Zones
            Require(group.Id>0&&group.Id<f.Next&&ids.Add(group.Id)&&book.Crop(group.Crop)&&group.Beds.Count>0&&group.Rank is >=0 and <=6&&  // ↳ Nur die Hofvorgabe und die sechs gültigen Arbeitsstufen zulassen.
                group.Beds.SequenceEqual(group.Beds.Distinct().Order())&&group.Beds.All(beds.ContainsKey),  // ↳ Ruft group.Beds.SequenceEqual auf
                "Beetgruppe");  // ↳ Übergibt "Beetgruppe"
        var counts = new Dictionary<(string,int),int>();  // ↳ Initialisiert counts mit ein neues Objekt vom Typ Dictionary<(string,int),int>
        Require(s.Lots.Count <= f.Used(true) + f.Used(false), "Chargenanzahl");  // ↳ Prüft „Chargenanzahl“
        foreach (var lot in s.Lots)  // ↳ Verarbeitet jedes lot aus s.Lots
        {  // ↳ Beginn von Schleife über s.Lots
            Require(lot.Id > 0 && lot.Id < f.Next && ids.Add(lot.Id) && Valley.Produce(lot.K) &&  // ↳ Prüft „Charge“
                    lot.Q is >= 0 and <= 2 && lot.N > 0 && lot.N <= (book.Crop(lot.K)?Planting.For(book.Goods[lot.K],1).Yield+Valley.YieldRoom(lot.K):Math.Max(1,book.Goods[lot.K].Yield)) &&  // ↳ Ergänzt die Argumente von Require
                    lot.Day > 0 && lot.Day <= f.Day && lot.Until >= f.Day &&  // ↳ Verknüpft die Teilausdrücke mit >
                    Valley.ValidLot(s,lot), "Charge");  // ↳ Ruft Valley.ValidLot auf
            var key = (lot.K, lot.Q);  // ↳ Initialisiert key mit (lot.K, lot.Q)
            counts[key] = checked(counts.GetValueOrDefault(key) + lot.N);  // ↳ Setzt counts[key] auf checked(counts.GetValueOrDefault(key) +…
        }  // ↳ Ende von Schleife über s.Lots
        Valley.ValidatePasture(s,ids);  // ↳ Offenställe, Tiere, Heu- und Mistbilanz der Weidetiere (BP-052.02, 048.02).
        Require(InspectionBook.Valid(s),"Prüfplan oder Chargenprotokoll");  // ↳ Prüft „Prüfplan oder Chargenprotokoll“
        Valley.ValidateWorkshops(s,ids);  // ↳ Ruft Valley.ValidateWorkshops auf
        Valley.ValidateFlocks(s,ids);  // ↳ Ruft Valley.ValidateFlocks auf
        Valley.ValidatePools(s);  // ↳ Ruft Valley.ValidatePools mit s auf
        Valley.ValidateApiary(s);  // ↳ Bienenstände, Völker und Honigbilanz (BP-052.01).
        foreach (var k in book.Goods.Keys)  // ↳ Verarbeitet jedes k aus book.Goods.Keys
            for (int q = 0; q < 3; q++)  // ↳ Wiederholt den Schritt, solange q < 3
                Require(f.Stock(k, q) == counts.GetValueOrDefault((k, q)), "Chargensumme");  // ↳ Prüft „Chargensumme“
    }  // ↳ Ende von ValidateFarm

    static void ValidateBooks(Farm f, State s)  // ↳ Definiert die Aktion ValidateBooks
    {  // ↳ Beginn von ValidateBooks
        var book = Valley.Content;  // ↳ Initialisiert book mit Valley.Content
        Require(s.Guide==null||s.Guide.Valid(f.Day),"Meldungen oder Entdeckungen ungültig");  // ↳ Prüft „Meldungen oder Entdeckungen ungültig“
        bool ValidLog(Daybook l) => l.Grades.Length == 3 && l.Grades.All(n => n >= 0) &&  // ↳ Definiert die lokale Funktion ValidLog
            l.Events.Count <= 512 && l.Events.All(e => e.Length <= 512) &&  // ↳ Verknüpft die Teilausdrücke mit <=
            l.Harvest.Concat(l.Sales).All(e => Valley.Produce(e.Key) && e.Value >= 0) && l.Eggs >= 0 &&  // ↳ Ruft All auf
            l.Made.All(e => book.Recipe(e.Key) && e.Value > 0) &&  // ↳ Ruft l.Made.All auf
            l.Expense.Values.Concat(l.Income.Values).All(Euro.Valid) && l.Gain >= 0 && l.Cost >= 0;  // ↳ Ruft All mit Euro.Valid auf
        Require(ValidLog(f.Log) && f.Reports.Count == Math.Min(112, f.Day - 1), "Tageskasse");  // ↳ Prüft „Tageskasse“
        int day = f.Day - f.Reports.Count;  // ↳ Initialisiert day mit f.Day - f.Reports.Count
        // Garden goods, tree fruits and jars that a later catalogue brought into an existing save are priced from their first day on.
        var priced = new HashSet<string>();  // ↳ Initialisiert priced mit ein neues Objekt vom Typ HashSet<string>
        foreach (var r in f.Reports)  // ↳ Verarbeitet jedes r aus f.Reports
        {  // ↳ Beginn von Schleife über f.Reports
            Require(r.Day == day++, "Reihenfolge der Tagesabschlüsse");  // ↳ Prüft „Reihenfolge der Tagesabschlüsse“
            Require(ValidLog(r.Log) && Euro.Valid(r.Money) && r.Season is >= 0 and <= 3 &&  // ↳ Prüft „Tagesbilanz“
                    r.Plus == r.Log.Gain && r.Minus == r.Log.Cost && r.Profit == r.Plus - r.Minus, "Tagesbilanz");  // ↳ Verknüpft die Teilausdrücke mit ==
            Require(r.RequestBasis is null or (>0 and <501),"Eröffnungskurs der Anfrage");  // ↳ Verwirft ungültige Marktbeträge auch nach dem Ablauf einer Anfrage.
            Require(r.Delta.Values.All(x => x is >= -500 and <= 500 && Euro.Round(x) == x), "Preisdifferenz");  // ↳ Prüft „Preisdifferenz“
            foreach (var key in book.Goods.Keys)  // ↳ Verarbeitet jedes key aus book.Goods.Keys
            {  // ↳ Beginn von Schleife über book.Goods.Keys
                if (r.Delta.ContainsKey(key)) { priced.Add(key); continue; }  // ↳ Führt den Zweig aus, wenn r.Delta.ContainsKey(key)
                if (!priced.Contains(key) && (Pasture.IsGood(key) || Outskirts.IsGood(key) || Outskirts.IsDish(key) || Smokery.IsGood(key))) continue;  // ↳ Wolle, Garn, Milch, Käse, die Waren aus dem Umland (BP-093.01) und ihre Gläser (BP-093.02) haben erst ab ihrem ersten Tagespreis einen Verlauf.
                // Products added after the recorded day had no price on that day.
                Require((r.Day < s.Packs!.Since || !priced.Contains(key)) && Valley.Library.Recipes.ContainsKey(key) ||  // ↳ Prüft „Fehlender Tagespreis“
                        r.Day < s.Fishery!.Since && Fishery.IsProduct(key) || !priced.Contains(key) && Apiary.IsGood(key) ||  // ↳ Fische ab dem Teich, Honig und Wachs ab ihrem ersten Tagespreis im Spielstand.
                        (r.Day < s.Diary!.Since || !priced.Contains(key)) && (Valley.Atlas.Freshness.ContainsKey(key) || Valley.TreeFruitKey(key) || key == Valley.Wildflower), "Fehlender Tagespreis");  // ↳ Beetkulturen, Baumfrüchte und Wiesenblumen eines älteren Spielstands haben erst ab ihrem ersten Tagespreis eine Preisreihe.
            }  // ↳ Ende von Schleife über book.Goods.Keys
        }  // ↳ Ende von Schleife über f.Reports
    }  // ↳ Ende von ValidateBooks

    static void ValidatePeople(Valley v, Valley original, Dictionary<int, Site> sites)  // ↳ Definiert die Aktion ValidatePeople
    {  // ↳ Beginn von ValidatePeople
        Require(v.S.Distance == v.Player.Metres && double.IsFinite(v.S.Distance), "Fußweg");  // ↳ Prüft „Fußweg“
        Require(v.ValidTrip(),"Unplausible Lieferroute, Kundenzusage oder Ladung");  // ↳ Prüft „Unplausible Lieferroute, Kundenzusage oder Ladung“
        Require(v.ValidBouquet(),"Ungültiger Strauß oder mehrfach vergebene Stiele");
        Require(v.ValidDispatch(),"Falsche oder mehrfach belegte Liefercharge");  // ↳ Prüft „Falsche oder mehrfach belegte Liefercharge“
        Require(v.ValidPayload(),"Waren auf dem Weg zum Haus");  // ↳ Prüft „Waren auf dem Weg zum Haus“
        TaskOrder? sale = null;  // ↳ Initialisiert sale mit null
        HashSet<Cell> prepared = [];  // ↳ Initialisiert prepared mit []
        // Ansehen sinkt nie, deshalb begrenzt der belegte Rang den Gästeanteil jedes geladenen Lohnzettels (BP-094.13).
        int guestCeiling = Valley.GuestCeiling(Valley.ProvenRank(v.S)) + Valley.ProjectEffect(v.S, "gaeste");  // ↳ Die Hofchronik ist zu diesem Zeitpunkt schon geprüft, die Gästezimmer (BP-088.05) erlauben zehn Punkte mehr.
        for (int i = 0; i < v.S.People.Count; i++)  // ↳ Wiederholt den Schritt, solange i < v.S.People.Count
        {  // ↳ Beginn von Zählschleife
            Agent a = v.S.People[i];  // ↳ Initialisiert a mit v.S.People[i]
            Require(a.Id == i && a.Name == original.S.People[i].Name && Euro.Valid(a.Wallet) && a.Wallet <= 200 &&  // ↳ Prüft „Person“
                    (a.LastPay==null||i>=2&&a.LastPay.Valid(v.F.Day,a.Wallet)&&a.LastPay.Guests<=guestCeiling&&  // ↳ Mehr Gäste als der erreichte Rang erlaubt, sind ungültig.
                        a.LastPay==Valley.Income(i,v.F.Day-1,a.LastPay.Before,v.F.Reports[^1].Log.Expense.GetValueOrDefault("Hofausbau"),a.LastPay.Guests,  // ↳ Rechnet den Lohnzettel mit seinen Gästen nach.
                            a.LastPay.Boost??Valley.GuestDayBase)) &&  // ↳ Ein Gästetag des Vorabends gilt mit seinem festgehaltenen Prozentsatz.
                    (i >= 2 || a.Wallet == 0 && a.Visits == 0) &&  // ↳ Ergänzt die Argumente von Require
                    a.SoilMarks is >=0 and <=100 && a.Visits >= 0 && a.Rest is >= 0 and <= 8 && a.Metres >= 0 && double.IsFinite(a.Metres) &&  // ↳ Ergänzt die Argumente von Require
                    a.Work >= 0 && double.IsFinite(a.Work) && a.Alpha is >= 0 and < 1, "Person");  // ↳ Verknüpft die Teilausdrücke mit >=
            if(a.Shopping is {} purchase)  // ↳ Prüft „Einkaufsbeleg“, falls a.Shopping is {} purchase
                Require(i>=2&&a.Visits>0&&purchase.Units is >=1 and <=24&&purchase.K!=null&&  // ↳ Prüft „Einkaufsbeleg“
                        Valley.Content.Goods.ContainsKey(purchase.K)&&Valley.Produce(purchase.K),"Einkaufsbeleg");  // ↳ Sucht purchase.K in Valley.Content.Goods
            Require(a.ValidClothes,"Garderobe");  // ↳ Getrennte Arbeitskleidung nur an der Hoffigur laden
            Require(a.Next is Cell p ? v.Map.Edge(a.At, p) : a.Alpha == 0, "Laufschritt");  // ↳ Prüft „Laufschritt“
            Require(a.Work == 0 || a.Next == null && a.Jobs.Count > 0 && a.Jobs[0].Goal == a.At &&  // ↳ Prüft „Arbeitszeit“
                    (a.Jobs[0].Tool=="aisle"?i==0&&v.ValidAisle(a.Jobs[0]):a.Work < Valley.Length(a.Jobs[0])), "Arbeitszeit");  // ↳ Verknüpft die Teilausdrücke mit <
            Require(a.Jobs.Count <= (i == 0 ? 129 : i == 1 ? 2 : 1) &&  // ↳ Prüft „Arbeitsliste“
                    (i != 1 || v.Shift || !v.HelperPresent || v.PendingPurchase is {Courier:true,Carrier:1} || v.S.Shifts>0&&v.S.Shifts==v.F.Day-1), "Arbeitsliste");  // ↳ Ergänzt die Argumente von Require
            Require(a.Jobs.All(j=>j.PourLeft==0&&j.PourGoal==0||i==0&&j.Tool=="water"&&j.PourGoal is >=0 and <=100&&j.PourGoal%.1m==0&&j.DoseLitres==null&&j.PourLeft>0&&j.PourLeft%.01m==0&&  // ↳ Prüft „Gießrest“
                v.F.Find(j.Id) is {SquareMetres:>4,Crop.Length:>0,Ready:false} t&&j.PourLeft<=decimal.Ceiling(Decimals.From(t.SquareMetres)*250m)/100m&&  // ↳ Ruft v.F.Find mit j.Id auf
                (j.PourGoal==0?Irrigation.After(t,j.PourLeft)==0:j.PourGoal<=Irrigation.After(t,j.PourLeft)+.7m)),"Gießrest");  // ↳ Nur ein nach der Nacht nicht messbarer Rest darf das Ziel null haben.
            Require(a.Jobs.All(j=>!j.RegionalPrice||j.Request==0&&(i<2?j.Tool=="sell"&&j.Cents:j.Tool=="meet"&&v.Trip==null)),"Regionale Preiszusage");  // ↳ Lässt die neue Preisart nur für die beiden Seiten eines Centverkaufs zu.
            Require(a.Jobs.All(j=>j.TreeSpot==null||i==0&&j.Tool=="plant"),"Baumstandort ohne Pflanzauftrag");  // ↳ Nur die eigene Pflanzung darf einen Stammort tragen.
            Require(a.Jobs.All(j=>j.Tool=="sit"?i==0&&v.ValidPause(j):j.Chair==null&&j.GardenSeat==null),"Pause am Sitzplatz");  // ↳ Nur eine eigene Pause darf eine Sitznummer oder den Standort eines Gartenstuhls enthalten.
            Require(a.Jobs.All(j=>j.Piece==0||i==0&&(j.Tool is "rest" or "meal" or "drink"||HomeLife.Break(j.Tool))),"Stück im Eigenheim");  // ↳ Nur Schlaf, Mahlzeit, Trinken und Pausen der Hofleitung nennen ein Möbelstück (BP-021.41).
            Require(a.Jobs.All(j=>j.Climb==0||i==0&&j.Piece!=0&&j.Tool!="rest"&&j.Climb>0),"Treppenweg im Eigenheim");  // ↳ Laufmeter hinauf nur bei Tätigkeiten an einem Stück im Obergeschoss, die genaue Länge prüft ValidHomeOrder (BP-021.31).
            Require(a.Jobs.All(j=>j.SeedUnits==0||j.Tool=="sow"&&j.SeedUnits>0),"Saatmenge");  // ↳ Prüft „Saatmenge“
            Require(a.Jobs.All(j=>j.SeedPoints==null&&j.SpotCount==0||i==0&&v.ValidPointOrder(j)),"Punktsaat im Auftrag");  // ↳ Auch vor Sonderfällen wie Lieferung oder Besuch sind fremde Pflanzpunkte unzulässig.
            Require(a.Jobs.All(j=>!j.CutBack||i==0&&j.Tool=="harvest"&&Bloom.Game.PerennialHerb(j.K)&&v.F.Find(j.Id)?.Crop==j.K),"Rückschnitt");  // ↳ Prüft „Rückschnitt“
            Require(a.Jobs.All(j=>j.Form==null||i==0&&j.Tool=="hoe"&&j.Form.Slice==null&&BedOutline.Individual(j.Form.Style)&&j.BedSite(0).ValidBays),"Beetkontur");  // ↳ Prüft „Beetkontur“
            Require(a.Jobs.All(j=>j.Cut==0&&j.Share==0||i==0&&j.Tool=="mow"),"Mähbereich");  // ↳ Schnittmaske und Teilflächen gehören nur zum Mähauftrag der Hofleitung.
            Require(a.Jobs.All(j=>j.Supply==null||i==0&&j.Tool=="purify"),"Stromangebot der Aufbereitung");  // ↳ Keine Speicherentnahme durch andere Aufträge oder Personen.
            Require(a.Jobs.All(j=>j.WaterCap==null||i==0&&j.Tool=="water"&&RuleBook.ValidCap(j.WaterCap.Value)&&j.PourLeft<=j.WaterCap.Value),"Hoflimit der Gießarbeit");  // ↳ Nur für den Gießauftrag der Hofleitung sind bestätigte Grenzen zulässig.
            Require(a.Jobs.All(j=>j.NeedCap==null||i==0&&j.ValidNeedCap(v.F.Find(j.Id))),"Bedarfsgrenze des Pflegewegs");  // ↳ Nur echte eigene Bedarfsaufträge dürfen die gespeicherte Menge tragen.
            Require(a.Jobs.All(j=>j.DoseLitres==null||i==0&&j.Tool=="water"&&j.WaterTarget==null&&Irrigation.ValidPour(j.DoseLitres,v.F.Find(j.Id))),"Wassermenge");  // ↳ Prüft „Wassermenge“
            Require(a.Jobs.All(j=>j.WaterTarget==null||i==0&&j.Tool=="water"&&j.WaterTarget is >=0 and <100),"Gießziel");  // ↳ Prüft „Gießziel“
            Require(a.Jobs.All(j=>(j.Line==0||i==0&&j.Tool=="sow"&&j.Line>0)&&(j.Mate==0||i==0&&j.Tool=="cross"&&j.Mate>0)),"Zuchtauftrag");  // ↳ Prüft „Zuchtauftrag“
            Cell at = a.Next ?? a.At;  // ↳ Initialisiert at mit a.Next oder ersatzweise a.At
            if (a.Road.Count > 0)  // ↳ Führt den Zweig aus, wenn a.Road.Count > 0
            {  // ↳ Beginn von Bedingung a.Road.Count > 0
                HashSet<Cell> seen = [at];  // ↳ Initialisiert seen mit [at]
                foreach (var next in a.Road)  // ↳ Verarbeitet jedes next aus a.Road
                {  // ↳ Beginn von Schleife über a.Road
                    Require(seen.Add(next) && v.Map.Edge(at, next), "Wegabschnitt");  // ↳ Prüft „Wegabschnitt“
                    at = next;  // ↳ Setzt at auf next
                }  // ↳ Ende von Schleife über a.Road
                Require(a.Jobs.Count > 0 && (at == a.Jobs[0].Goal || i == 0 && v.TillWaiting(a.Jobs[0], at)), "Wegziel");  // ↳ Prüft „Wegziel“
            }  // ↳ Ende von Bedingung a.Road.Count > 0
            if (i >= 2)  // ↳ Führt den Zweig aus, wenn i >= 2
            {  // ↳ Beginn von Bedingung i >= 2
                Require(a.Work == 0, "Dorfbewohner");  // ↳ Prüft „Dorfbewohner“
                foreach (var j in a.Jobs){  // ↳ Verarbeitet jedes j aus a.Jobs
                    Require(j.Density==0,"Besucherauftrag");  // ↳ Prüft „Besucherauftrag“
                    Require(j.Tool == "meet" || j == new TaskOrder("visit", j.Goal) &&  // ↳ Prüft „Besuchsziel“
                        (v.GuestGoal(i, j.Goal) || v.FestiveGoal(i, j.Goal) || v.S.Sites.Any(x => x.Owner == i && x.Door == j.Goal ||  // ↳ Gast im Fachmarkt, Platz am Termin, eigene Tür oder Gemeindeweg.
                            x.Owner == 1 && x.Kind == "path" && x.At == j.Goal)), "Besuchsziel");}  // ↳ Verknüpft die Teilausdrücke mit &&
                continue;  // ↳ Wechselt zum nächsten Durchlauf
            }  // ↳ Ende von Bedingung i >= 2

            if(a.Jobs.Exists(j=>Valley.VaseJob(j.Tool))){
                Require(i==0,"Fremder Transport einer Vase");  // ↳ ValidBouquet prüft die genaue Folge und alle Chargen.
                continue;
            }
            if(a.Jobs.Any(j=>j.Tool=="tie")){
                Require(i==0&&v.S.Bouquet?.Phase==BouquetPhase.Binding,"Bindearbeit ohne Strauß");
                continue;
            }
            if(a.Jobs.Any(j=>Valley.GardenWork(j.Tool))){  // ↳ Führt den Zweig aus, wenn a.Jobs.Any(j=>Valley.GardenWork(j.Tool))
                Require(i==0&&(a.Jobs[0].Cut>0?v.ValidMowing(a.Jobs):a.Jobs.Count==1&&v.ValidGardenWork(a.Jobs[0])),"Ungültige Vegetationspflege");  // ↳ Prüft „Ungültige Vegetationspflege“
                continue;  // ↳ Wechselt zum nächsten Durchlauf
            }  // ↳ Ende von Bedingung a.Jobs.Any(j=>Valley.GardenWork…
            if(a.Jobs.Any(j=>Valley.AssemblyJob(j.Tool))){  // ↳ Führt den Zweig aus, wenn a.Jobs.Any(j=>Valley.AssemblyJob(j.Tool)…
                Require(i==0&&v.ValidAssembly(a.Jobs),"Baufortschritt oder reserviertes Material");continue;  // ↳ Prüft „Baufortschritt oder reserviertes Material“
            }  // ↳ Ende von Bedingung a.Jobs.Any(j=>Valley.AssemblyJob…
            if(a.Jobs.Any(j=>j.Tool=="switch_site")){  // ↳ Führt den Zweig aus, wenn a.Jobs.Any(j=>j.Tool=="switch_site")
                Require(i==0&&a.Jobs.Count==1&&v.ValidSwitch(a.Jobs[0]),"Schaltauftrag");continue;  // ↳ Prüft „Schaltauftrag“
            }  // ↳ Ende von Bedingung a.Jobs.Any(j=>j.Tool=…
            if(a.Jobs.Any(j=>Valley.ShelfJob(j.Tool))){  // ↳ Führt den Zweig aus, wenn a.Jobs.Any(j=>Valley.ShelfJob(j.Tool))
                Require(i==0&&v.ValidShelfQueue(a.Jobs),"Einkauf am Regal");continue;  // ↳ Prüft „Einkauf am Regal“
            }  // ↳ Ende von Bedingung a.Jobs.Any(j=>Valley.ShelfJob(j…
            if(a.Jobs.Any(j=>Valley.SupplyJob(j.Tool)))continue; // Exact sequence checked in ValidRetail.  // ↳ Wechselt zum nächsten Durchlauf, falls a.Jobs.Any(j=>Valley.SupplyJob(j.Tool))
            if(a.Jobs.Any(j=>Valley.WaterWork(j.Tool))){  // ↳ Führt den Zweig aus, wenn a.Jobs.Any(j=>Valley.WaterWork(j.Tool))
                Require(i==0&&v.ValidWaterJobs(a.Jobs),"Wasserauftrag");  // ↳ Prüft „Wasserauftrag“
                continue;  // ↳ Wechselt zum nächsten Durchlauf
            }  // ↳ Ende von Bedingung a.Jobs.Any(j=>Valley.WaterWork(j…
            HashSet<(string tool, Cell cell)> distinct = [];  // ↳ Initialisiert distinct mit []
            foreach (var job in a.Jobs)  // ↳ Verarbeitet jedes job aus a.Jobs
            {  // ↳ Beginn von Schleife über a.Jobs
                Require(job.Request==0||job.Tool is "load" or "sell","Anfrage am falschen Auftrag");  // ↳ Prüft „Anfrage am falschen Auftrag“
                Require(job.WakeDay==0||job.Tool=="rest","Unpassende Weckzeit");  // ↳ Prüft „Unpassende Weckzeit“
                Require(!job.Cents||job.Tool=="sell"&&job.Request==0,"Preisart");  // ↳ Prüft „Preisart“
                Require(!job.Direct||job.Tool=="sell"&&job.UnitPrice>0,"Direktzusage");  // ↳ Prüft „Direktzusage“
                Require(job.BidPoints==0||job.Direct&&job.BidPoints>0,"Gebotsfaktor ohne Direktzusage");  // ↳ Prüft „Gebotsfaktor ohne Direktzusage“
                Require(job.UnitPrice==0||job.Cents&&Euro.Valid(job.UnitPrice)&&job.UnitPrice<=StandPricing.MaxUnit,"Stückpreis");  // ↳ Prüft „Stückpreis“
                Require(job.Agreed==0||Euro.Valid(job.Agreed)&&job.Tool=="sell"&&job.Request==0&&job.Agreed>0&&(job.Direct||job.Agreed<=200)&&v.F.Day>=2,"Festpreis");  // ↳ Prüft „Festpreis“
                Require(job.Tool=="sow"?Planting.Valid(job.Density):job.Density==0,"Abstand im Auftrag");  // ↳ Prüft „Abstand im Auftrag“
                Require(!job.Raised||job.Tool=="hoe","Hochbeet ohne Beetauftrag");  // ↳ Prüft „Hochbeet ohne Beetauftrag“
                if(Valley.Shipping(job.Tool)){  // ↳ Führt den Zweig aus, wenn Valley.Shipping(job.Tool)
                    Require(v.Trip?.Actor==i,"Fremde Lieferung");  // ↳ Prüft „Fremde Lieferung“
                    continue;  // ↳ Wechselt zum nächsten Durchlauf
                }  // ↳ Ende von Bedingung Valley.Shipping(job.Tool)
                Require(job.K.Length <= 40 && (i == 0 || job.Tool is "load" or "sell" or "return"), "Auftrag");  // ↳ Prüft „Auftrag“
                if(job.Tool is "rest" or "meal" or "snack" or "drink"){  // ↳ Führt den Zweig aus, wenn job.Tool is "rest" or "meal" or "snack"…
                    Require(i==0&&v.ValidBreak(job),"Ruhezeit oder Verpflegung");  // ↳ Prüft „Ruhezeit oder Verpflegung“
                    continue;  // ↳ Wechselt zum nächsten Durchlauf
                }  // ↳ Ende von Bedingung job.Tool is "rest" or "meal" or…
                if(HomeLife.Break(job.Tool)){  // ↳ Essen am Tisch, Lesen, Duschen, Baden und Wäsche im Eigenheim.
                    Require(i==0&&v.ValidHomeBreak(job),"Pause im Eigenheim");continue;  // ↳ Passendes, erreichbares Stück und keine fremden Felder.
                }  // ↳ Ende der Pausen im Eigenheim.
                if(job.Tool=="aisle"){  // ↳ Das Besuchsziel gehört nur zum gerade betretenen eigenen Gewächshaus.
                    Require(i==0&&v.ValidAisle(job),"Ziel im Gewächshaus");continue;  // ↳ Rückwege und Haltepunkte prüfen.
                }  // ↳ Pflegeaufträge bleiben unverändert.
                if(job.Tool=="sit")continue;  // ↳ Die gesamte Pausenfolge wurde bereits vor den Sonderfällen geprüft.
                if(Pasture.Job(job.Tool)){  // ↳ Arbeiten bei den Weidetieren (BP-052.02): nur die Spielfigur, allein oder nach dem Gang zum Brunnen.
                    Require(i==0&&a.Jobs[^1]==job&&(a.Jobs.Count==1||a.Jobs.Count==2&&job.Tool=="pas_water"&&a.Jobs[0]==new TaskOrder("fill",v.Well.Door,v.Well.Id))&&  // ↳ Genau die vorgemerkte Reihenfolge.
                        v.ValidPastureWork(job),"Weidetiere");  // ↳ Form, Ziel und feste Bedingungen wie bei der Ankunft.
                    continue;  // ↳ Wechselt zum nächsten Durchlauf
                }  // ↳ Ende der Weidetiere.
                if(Smokery.Job(job.Tool)){  // ↳ Räuchern an der Räucherkammer (BP-047.13).
                    Require(i==0&&a.Jobs.Count==1&&v.ValidSmokeWork(job),"Räucherkammer");continue;  // ↳ Nur die Spielfigur, allein und genau in der vorgemerkten Form.
                }  // ↳ Ende der Räucherkammer.
                if(FestTasks.Job(job.Tool)){  // ↳ Mitmachen beim Jahreszeitenfest (BP-088.06).
                    Require(i==0&&a.Jobs.Count==1&&v.ValidFestWork(job),"Mitmachen beim Fest");continue;  // ↳ Nur die Spielfigur, allein, am Festtag und vor dem Eintrag im Festbuch.
                }  // ↳ Ende des Mitmachens.
                if(job.Tool==Outskirts.Tool){  // ↳ Streifzug ins Umland (BP-093.01) oder in ein Gebiet der Landkarte (BP-012.01).
                    Require(i==0&&a.Jobs.Count==1&&v.ValidForay(job),"Streifzug ins Umland");continue;  // ↳ Nur die Spielfigur, allein und in der vorgemerkten Form.
                }  // ↳ Ende des Streifzugs.
                if(job.Tool.StartsWith("fish_",StringComparison.Ordinal)){  // ↳ Führt den Zweig aus, wenn job.Tool.StartsWith("fish_"…
                    Require(i==0&&a.Jobs.Count==1&&v.ValidFishing(job),"Fischerei");  // ↳ Prüft „Fischerei“
                    continue;  // ↳ Wechselt zum nächsten Durchlauf
                }  // ↳ Ende von Bedingung job.Tool.StartsWith("fish_"…
                if(Apiary.Job(job.Tool)){  // ↳ Arbeiten am Bienenstand (BP-052.01).
                    Require(i==0&&a.Jobs.Count==1&&v.ValidBeeWork(job),"Imkerei");  // ↳ Nur die Spielfigur, allein und genau in der vorgemerkten Form.
                    continue;  // ↳ Wechselt zum nächsten Durchlauf
                }  // ↳ Ende der Arbeiten am Bienenstand.
                if(job.Tool=="earth")continue; // Exact plan and time validated by ValidEarth.  // ↳ Wechselt zum nächsten Durchlauf, falls job.Tool=="earth"
                if(job.Tool=="deliver")continue; // Exact order and quantities validated by ValidPayload.  // ↳ Wechselt zum nächsten Durchlauf, falls job.Tool=="deliver"
                if(job.Tool=="return"){  // ↳ Führt den Zweig aus, wenn job.Tool=="return"
                    Require(ReferenceEquals(job,a.Jobs[0])&&job==new TaskOrder("return",v.Home.Door,v.Home.Id,job.K,job.Q,job.Units),"Warenrückgabe");  // ↳ Prüft „Warenrückgabe“
                    continue;  // ↳ Wechselt zum nächsten Durchlauf
                }  // ↳ Ende von Bedingung job.Tool=="return"
                if(job.Tool=="load"){  // ↳ Führt den Zweig aus, wenn job.Tool=="load"
                    Require(ReferenceEquals(job,a.Jobs[0])&&a.Jobs.Count(j=>j.Tool=="load")==1&&a.Jobs.Count>=2&&a.Jobs[1] is {Tool:"sell"} dispatch&&  // ↳ Prüft „Abholung am Lager“
                        job==new TaskOrder("load",v.Home.Door,v.Home.Id,dispatch.K,dispatch.Q,dispatch.Units,dispatch.Buyer){Request=dispatch.Request},"Abholung am Lager");  // ↳ Verknüpft die Teilausdrücke mit ==
                    continue;  // ↳ Wechselt zum nächsten Durchlauf
                }  // ↳ Ende von Bedingung job.Tool=="load"
                if (job.Tool == "sell")  // ↳ Führt den Zweig aus, wenn job.Tool == "sell"
                {  // ↳ Beginn von Bedingung job.Tool == "sell"
                    Require(sale == null && (job == a.Jobs[0] || a.Jobs[0].Tool=="load" && job==a.Jobs[1]) && (i == 0 || v.S.Trips > 0 || !v.Shift&&v.HelperPresent), "Doppelverkauf");  // ↳ Prüft „Doppelverkauf“
                    sale = job;  // ↳ Setzt sale auf job
                    continue;  // ↳ Wechselt zum nächsten Durchlauf
                }  // ↳ Ende von Bedingung job.Tool == "sell"
                if(job.Tool is "sift" or "blend"){  // ↳ Führt den Zweig aus, wenn job.Tool is "sift" or "blend"
                    Require(i==0&&a.Jobs[^1]==job&&v.ValidBinWork(job)&&(a.Jobs.Count==1||  // ↳ Prüft „Kompostauftrag“
                        a.Jobs.Count==2&&job.Tool=="blend"&&a.Jobs[0]==new TaskOrder("fill",v.Well.Door,v.Well.Id)),"Kompostauftrag");  // ↳ Verknüpft die Teilausdrücke mit &&
                    continue;  // ↳ Wechselt zum nächsten Durchlauf
                }  // ↳ Ende von Bedingung job.Tool is "sift" or "blend"
                if(job.Tool is "cook" or "jar"||job.Tool.StartsWith("hen_",StringComparison.Ordinal)){  // ↳ Führt den Zweig aus, wenn job.Tool is "cook" or "jar"||job.Tool…
                    Require(a.Jobs[^1]==job&&(a.Jobs.Count==1||a.Jobs.Count==2&&  // ↳ Prüft „Besuchsfolge“
                        (a.Jobs[0]==new TaskOrder("fill",v.Well.Door,v.Well.Id)&&job.Tool is "cook" or "hen_water"||a.Jobs[0].Tool=="deliver"&&job.Tool=="hen_collect")),  // ↳ Ergänzt die Argumente von Require
                        "Besuchsfolge");  // ↳ Übergibt "Besuchsfolge"
                    Require(job.Tool is "cook" or "jar"?v.ValidKitchen(job):v.ValidPoultry(job),"Besuchsauftrag");  // ↳ Prüft „Besuchsauftrag“
                    continue;  // ↳ Wechselt zum nächsten Durchlauf
                }  // ↳ Ende von Bedingung job.Tool is "cook" or "jar"||job…
                Require(job.Buyer == 0 && job.Units == 0 && job.Q == 0 &&  // ↳ Prüft „Reservierung“
                        (job.Tool == "fill" || distinct.Add((job.Tool, job.Goal))), "Reservierung");  // ↳ Ergänzt die Argumente von Require
                switch (job.Tool)  // ↳ Wählt den Fall für job.Tool
                {  // ↳ Beginn von Fallunterscheidung für job.Tool
                    case "plant":  // ↳ Behandelt den Wert "plant"
                        var sapling=job.SaplingSite(0);  // ↳ Ermittelt den Stammort wie beim späteren Pflanzen.
                        Require(job.Id==0&&sapling.At.Inside&&sapling.ValidBays&&sapling.Door==job.Goal&&v.CheckSite(sapling,occupied:false).Ok,"Baumstandort");  // ↳ Prüft „Baumstandort“
                        break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
                    case "roots":case "pick":  // ↳ Behandelt den Wert "roots"
                        Require(sites[job.Id].Kind=="apple"&&sites[job.Id].Door==job.Goal&&  // ↳ Prüft „Obstpflege“
                            (job.Tool=="roots"?v.Fruit(job.Id)!.Moisture<4:v.Fruit(job.Id)!.Fruit>0),"Obstpflege");  // ↳ Ergänzt die Argumente von Require
                        break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
                    case "walk":  // ↳ Behandelt den Wert "walk"
                        Require(job.Id == 0, "Ziel");  // ↳ Prüft „Ziel“
                        break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
                    case "hoe":  // ↳ Behandelt den Wert "hoe"
                        var bed = job.BedSite(0);  // ↳ Initialisiert bed mit job.BedSite(0)
                        Require(job.Id == 0 && bed.Cells().All(prepared.Add) && v.CheckSite(bed).Ok, "Beetplan");  // ↳ Prüft „Beetplan“
                        break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
                    case "fill":  // ↳ Behandelt den Wert "fill"
                    case "store":  // ↳ Behandelt den Wert "store"
                        var supply = sites[job.Id];  // ↳ Initialisiert supply mit sites[job.Id]
                        Require(supply.Kind == (job.Tool == "fill" ? "well" : "pump") &&  // ↳ Prüft „Wasserziel“
                                (job.Goal == supply.Door || job.Tool == "fill" && v.ValidHoseFill(a, job)), "Wasserziel");  // ↳ Am Brunnen oder mit Schlauchwagen am Eingang des Beets, das gleich danach gegossen wird.
                        break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
                    case "save_seed":  // ↳ Behandelt den Wert "save_seed"
                        Require(sites[job.Id] is {Grows:true,Owner:0} target&&job.Goal==target.Door&&  // ↳ Prüft „Saatgewinnung“
                            v.F.Find(job.Id) is {} source&&source.Crop==job.K&&v.SeedReady(source)&&  // ↳ Ruft v.F.Find mit job.Id auf
                            a.Jobs.Count(j=>j.Id==job.Id)==1,"Saatgewinnung");  // ↳ Verknüpft die Teilausdrücke mit ==
                        break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
                    case "cross":  // ↳ Behandelt den Wert "cross"
                        Require(i==0&&sites[job.Id] is {Grows:true,Owner:0} mother&&job.Goal==mother.Door&&  // ↳ Prüft „Kreuzung“
                            v.F.Find(job.Id) is {} flower&&flower.Crop==job.K&&v.CanCross(flower,job.Mate).Ok,"Kreuzung");  // ↳ Ruft v.F.Find mit job.Id auf
                        break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
                    case "sow": case "harvest": case "water": case "feed": case "weed":  // ↳ Behandelt den Wert "sow"
                        var site = sites[job.Id];  // ↳ Initialisiert site mit sites[job.Id]
                        Require(site.Grows && job.Goal == site.Door, "Pflanzziel");  // ↳ Prüft „Pflanzziel“
                        var tile = v.F.Find(site.Id)!;  // ↳ Initialisiert tile mit v.F.Find(site.Id)!
                        Require(job.Tool switch  // ↳ Prüft „Pflegeauftrag“
                        {  // ↳ Beginn von Fallunterscheidung für job.Tool
                            "sow" => Valley.Content.Crop(job.K) && tile.Crop == "",  // ↳ Für "sow" gilt Valley.Content.Crop(job.K) && tile.Crop ==…
                            "harvest" => tile.Ready,  // ↳ Für "harvest" gilt tile.Ready
                            "water" => job.PourLeft>0||!v.Game.Wet(tile) && v.S.Water.Need(tile) > 0,  // ↳ Für "water" gilt job.PourLeft>0||!v.Game.Wet(tile) && v.S…
                            "feed" => !tile.Feed && !tile.Ready,  // ↳ Für "feed" gilt !tile.Feed && !tile.Ready
                            "weed" => tile.Weed,  // ↳ Für "weed" gilt tile.Weed
                            _ => false  // ↳ Für _ gilt false
                        }, "Pflegeauftrag");  // ↳ Ende von Fallunterscheidung für job.Tool
                        break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
                    default: throw new InvalidDataException("Unbekannter Arbeitsauftrag.");  // ↳ Behandelt alle übrigen Werte
                }  // ↳ Ende von Fallunterscheidung für job.Tool
            }  // ↳ Ende von Schleife über a.Jobs
        }  // ↳ Ende von Zählschleife
        foreach (var seeds in v.Player.Jobs.Where(j => j.Tool == "sow").GroupBy(j => j.K))  // ↳ Verarbeitet jedes seeds aus v.Player.Jobs.Where(j => j.Tool == "sow")…
            Require(v.F.Seeds[seeds.Key] >= seeds.Sum(j=>j.SeedCost), "Saatvormerkung");  // ↳ Prüft „Saatvormerkung“
        Require(v.ValidSeedOrders(),"Saatposten");  // ↳ Prüft „Saatposten“
        Require(!v.PlayerUsesCan || v.CanHolder == null, "Gießkanne gleichzeitig für dich und das Personal reserviert");  // ↳ Auch auf verschiedenen Beeten gibt es nur eine Kanne.
        int compost = v.Player.Jobs.Count(j => j.Tool == "feed") + v.Crew.Sum(w => w.Body.Jobs.Count(j => j.Tool == "feed"));  // ↳ Hof und eingeteilte Kräfte teilen denselben Vorrat.
        Require(compost <= v.F.Items["compost"], "Kompostvormerkung");  // ↳ Beim Speichern und Laden darf kein Sack doppelt verplant sein.
        var waiting = v.Buyers.Where(b => b.Jobs.FirstOrDefault()?.Tool == "meet").ToArray();  // ↳ Initialisiert waiting mit ein Array aus v.Buyers.Where(b => b.Jobs.FirstOrDefault(…
        if(v.Trip!=null){Require(sale==null,"Verkauf und Dorfrunde gleichzeitig");return;}  // ↳ Führt den Zweig aus, wenn v.Trip!=null
        if (sale == null)  // ↳ Führt den Zweig aus, wenn sale == null
        {  // ↳ Beginn von Bedingung sale == null
            Require(waiting.Length == 0, "Verwaiste Abholung");  // ↳ Prüft „Verwaiste Abholung“
            return;  // ↳ Beendet den Aufruf
        }  // ↳ Ende von Bedingung sale == null
        var stall = sites[sale.Id];  // ↳ Initialisiert stall mit sites[sale.Id]
        Require(stall.Kind is "stand" or "market" && sale.Goal == stall.Door &&  // ↳ Prüft „Marktbestand“
                Valley.Produce(sale.K) && sale.Q is >= 0 and <= 2 && sale.Units >= 1 &&  // ↳ Ruft Valley.Produce mit sale.K auf
                sale.Units <= v.TransportLimit(v.Helper.Jobs.Contains(sale)), "Marktbestand");  // ↳ Verknüpft die Teilausdrücke mit <=
        decimal price=v.BasePrice(sale);  // ↳ Initialisiert price mit v.BasePrice(sale)
        if(stall.Kind=="stand")price+=Valley.Bonus(sale,price);  // ↳ Ergänzt price um Valley.Bonus(sale,price), falls stall.Kind=="stand"
        if(sale.UnitPrice!=0){  // ↳ Führt den Zweig aus, wenn sale.UnitPrice!=0
            Require(v.AgreedAtStand(sale,stall,v.BasePrice(sale)),"Preis am Hofstand");  // ↳ Prüft „Preis am Hofstand“
            price=sale.UnitPrice*sale.Units;  // ↳ Setzt price auf sale.UnitPrice*sale.Units
        }  // ↳ Ende von Bedingung sale.UnitPrice!=0
        var seller = v.Player.Jobs.Contains(sale) ? v.Player : v.Helper;  // ↳ Initialisiert seller mit je nach v.Player.Jobs.Contains… entweder v.Player oder v.Helper
        Require(waiting.Length == 1 && waiting[0].Id == sale.Buyer && (sale.Request==0 ? waiting[0].Wallet >= price : v.MatchesRequest(sale)) &&  // ↳ Prüft „Kaufzusage“
                waiting[0].Jobs[0] == new TaskOrder("meet", v.Counter(stall), stall.Id){Request=sale.Request,Agreed=sale.Agreed,RegionalPrice=sale.RegionalPrice,UnitPrice=sale.UnitPrice,BidPoints=sale.BidPoints} &&  // ↳ Verknüpft die Teilausdrücke mit ==
                (seller.Jobs[0].Tool=="load" || seller.Work == 0 || waiting[0].Next == null && waiting[0].At == waiting[0].Jobs[0].Goal), "Kaufzusage");  // ↳ Ergänzt die Argumente von Require
    }  // ↳ Ende von ValidatePeople
}  // ↳ Ende von SnapshotRules
