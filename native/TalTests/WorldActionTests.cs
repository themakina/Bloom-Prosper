using static Tal.FarmFixtures;  // ↳ Verwendet die gemeinsamen Hofproben für Spielstände und Lagerchargen.
using Tal;  // ↳ Importiert Tal
using Bloom;  // ↳ Importiert Bloom

// Direct manipulation at objects. The catalogue may only read the simulation, a refusal
// must be the refusal of the command, and an announced effect must be the booked one.
public static class WorldActionTests  // ↳ Definiert die Klasse WorldActionTests
{  // ↳ Beginn von WorldActionTests
    static void Check(bool ok,string detail){  // ↳ Definiert die Aktion Check
        if(!ok)throw new InvalidOperationException("Handgriffe · "+detail);  // ↳ Lehnt die Eingabe mit InvalidOperationException ab, falls !ok
    }  // ↳ Ende von Check
    static void Do(Result r)=>Check(r.Ok,r.Message);  // ↳ Do liefert Check(r.Ok,r.Message)
    static void Wait(Valley v){  // ↳ Definiert die Aktion Wait
        for(int i=0;i<4000&&(v.Busy||v.Player.Next!=null);i++)v.Advance(.1);  // ↳ Wiederholt den Schritt, solange i<4000&&(v.Busy||v.Player.Next!=null)
        Check(!v.Busy&&v.Player.Next==null,"Arbeit hängt");  // ↳ Prüft „Arbeit hängt“
    }  // ↳ Ende von Wait
    static Valley Garden()=>ValleyStore.Decode(File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory,"Fixtures","Schaugarten029.bloomtal")));  // ↳ Garden liefert ValleyStore.Decode(File.ReadAllBytes(Path…
    static int Site(Valley v,string kind)=>v.S.Sites.First(s=>s.Kind==kind&&s.Owner==0).Id;  // ↳ Site liefert v.S.Sites.First(s=>s.Kind==kind&&s.Owner=…
    static WorldAction Row(Valley v,int site,string key,string seed="")=>v.ActionsAt(site,seed).Single(a=>a.Key==key);  // ↳ Row liefert den eindeutigen Treffer aus v.ActionsAt(site,seed)
    static double Clock(Valley v)=>v.F.Day*1440d+v.F.Minutes;  // ↳ Clock liefert v.F.Day*1440d+v.F.Minutes
    static decimal Water(Valley v)=>v.S.Water.Can+v.S.Water.Well+v.S.Water.Reserve;  // ↳ Water liefert v.S.Water.Can+v.S.Water.Well+v.S.Water…

    // A counted yard for the objects the show garden lacks. Cash and berries are injected,
    // every building, animal, feed and jar goes through the commands of the game.
    static Valley Works(){  // ↳ Definiert Works mit Rückgabetyp Valley
        var v=Valley.Create(263);v.F.Money=900;  // ↳ Initialisiert v mit Valley.Create(263)
        Do(v.Build("coop",new(4,1)));Do(v.Build("kitchen",new(-7,6)));Do(v.Build("terrace",new(3,-4)));  // ↳ Ruft Do auf
        Do(v.Build("lamp",new(-2,-2)));Do(v.Build("pump",new(-4,2)));  // ↳ Ruft Do auf
        Do(v.Area("hoe",new(-8,1),new(-6,1)));Wait(v);  // ↳ Ruft Do auf
        int coop=Site(v,"coop"),kitchen=Site(v,"kitchen");  // ↳ Legt coop, kitchen vom Typ int an
        Do(v.Poultry(coop,"hen"));Wait(v);Do(v.Poultry(coop,"hen"));Wait(v);  // ↳ Ruft Do mit v.Poultry(coop,"hen") auf
        Do(v.Game.Buy("wheat",2));  // ↳ Ruft Do mit v.Game.Buy("wheat",2) auf
        Do(v.Poultry(coop,"feed"));Wait(v);Do(v.Poultry(coop,"water"));Wait(v);  // ↳ Ruft Do mit v.Poultry(coop,"feed") auf
        Stock(v,"berry",2);  // ↳ Ruft Stock auf
        Do(v.Prepare(kitchen,"jam",1));Wait(v);  // ↳ Ruft Do auf
        var bed=v.S.Sites.First(s=>s.Kind=="bed");  // ↳ Initialisiert bed mit v.S.Sites.First(s=>s.Kind=="bed")
        Do(v.Order("sow",bed.At,"radish"));Wait(v);  // ↳ Ruft Do auf
        Do(v.Finish());Do(v.Finish());  // ↳ Ruft Do mit v.Finish() auf
        v.S.Body=new(50,70,60);  // ↳ Setzt v.S.Body auf eine neue Instanz mit (50,70,60)
        return v;  // ↳ Liefert v
    }  // ↳ Ende von Works

    public static void Run(){  // ↳ Definiert die Aktion Run
        var garden=Garden();  // ↳ Initialisiert garden mit Garden()
        var yard=Works();  // ↳ Initialisiert yard mit Works()
        var tally=Audit(garden,"Schaugarten","radish");  // ↳ Initialisiert tally mit Audit(garden,"Schaugarten","radish")
        var second=Audit(yard,"Werkhof","radish");  // ↳ Initialisiert second mit Audit(yard,"Werkhof","radish")
        Console.WriteLine($"OK HANDGRIFFBILANZ · {tally.Sites+second.Sites} Objekte, {tally.Actions+second.Actions} Handgriffe, {tally.Ready+second.Ready} ausgeführt · Vorschau ändert keinen Spielstand, Sperrgrund gleich Befehl, Dauer ±0,5 min, Weg ±0,5 m, Geld und Wasser exakt");  // ↳ Gibt $"OK HANDGRIFFBILANZ · {tally… aus
        Leads(garden,yard);  // ↳ Ruft Leads auf
        Stroll(yard);  // ↳ Ruft Stroll mit yard auf
        Console.WriteLine("OK HANDGRIFFVORRANG · naheliegender Schritt je Objekt, ein Handgriff ersetzt den reinen Laufweg");  // ↳ Gibt "OK HANDGRIFFVORRANG ·… aus
        Pause(yard);  // ↳ Ruft Pause mit yard auf
        Console.WriteLine("OK PAUSENKERN · Pause am Sitzplatz mit Wetter, Abbruch, Neustart und abgelehnter Fälschung");  // ↳ Gibt "OK PAUSENKERN · Pause am… aus
        Ego(yard);  // ↳ Prüft die Schritte der Ego-Ansicht (BP-100.03) auf dem gezählten Werkhof.
        Console.WriteLine("OK EGOSCHRITT · Schritt ersetzt nur den Laufweg, gleiches Ziel ohne Revision, Ablehnung behält den Weg, Arbeit bleibt, Ziel nach Laden");  // ↳ Belegzeile der Kernprobe zur Ego-Ansicht.
    }  // ↳ Ende von Run

    // Ego-Ansicht (BP-100.03): Schritte in Blickrichtung laufen über den Gehbefehl und ersetzen nie Arbeit.
    static void Ego(Valley yard){  // ↳ Definiert die Kernprobe der Ego-Schritte
        var v=Reload(yard);  // ↳ Beginnt auf dem gespeicherten und wieder geladenen Werkhof.
        Check(v.Player.Jobs.Count==0,"Ego-Probe ohne offene Aufträge");  // ↳ Die Probe startet mit einer freien Hofperson.
        var at=v.Player.At;  // ↳ Ausgangsfeld der Hofperson.
        Cell Free(int min)=>Enumerable.Range(-6,13).SelectMany(dx=>Enumerable.Range(-6,13).Select(dz=>new Cell(at.X+dx,at.Z+dz)))  // ↳ Sucht ein freies Feld im Umkreis.
            .Where(c=>c.Inside&&v.Map.Free(c)&&Math.Max(Math.Abs(c.X-at.X),Math.Abs(c.Z-at.Z))>=min&&v.Map.Find(at,c)!=null)  // ↳ Nur erreichbare, freie Felder in der Region.
            .OrderBy(c=>Math.Abs(c.X-at.X)+Math.Abs(c.Z-at.Z)).ThenBy(c=>c.X).ThenBy(c=>c.Z).First();  // ↳ Wählt das nächste Feld in fester Reihenfolge.
        var first=Free(3);  // ↳ Erstes Ziel drei Felder entfernt.
        int before=v.Revision;  // ↳ Revision vor dem ersten Schritt.
        Do(v.EgoStep(first));  // ↳ Setzt den ersten Schritt in Blickrichtung.
        Check(v.Player.Jobs.Single() is {Tool:"walk"} walk&&walk.Goal==first&&v.Revision==before,"Ego-Schritt als Gehbefehl");  // ↳ Der Schritt ist ein gewöhnlicher Gehauftrag und zählt wie „Hingehen“ keine Revision.
        int same=v.Revision;  // ↳ Revision nach dem ersten Schritt.
        Do(v.EgoStep(first));  // ↳ Dasselbe Ziel ein zweites Mal.
        Check(v.Revision==same&&v.Player.Jobs.Count==1,"Gleiches Ziel ohne neue Revision");  // ↳ Wiederholtes Halten der Taste plant nichts neu.
        v.Advance(.3);  // ↳ Die Hofperson ist unterwegs.
        Check(v.Player.Next!=null,"Ego-Schritt unterwegs");  // ↳ Ein Fußschritt hat begonnen.
        var second=new Cell(2*at.X-first.X,2*at.Z-first.Z);  // ↳ Zweites Ziel auf der Gegenseite.
        if(!second.Inside||!v.Map.Free(second)||v.Map.Find(at,second)==null)second=Free(2);  // ↳ Weicht auf ein anderes freies Feld aus.
        if(second==first)second=Free(4);  // ↳ Das zweite Ziel muss sich vom ersten unterscheiden.
        var step=v.Player.Next;  // ↳ Begonnener Fußschritt.
        Do(v.EgoStep(second));  // ↳ Richtungswechsel während des Gehens.
        Check(v.Player.Jobs.Single().Goal==second&&v.Player.Next==step&&v.Player.Road.Count==0&&v.Revision>same,"Richtungswechsel behält den Fußschritt");  // ↳ Nur der Rest des alten Wegs entfällt, die Revision meldet den neuen Weg.
        var refused=v.EgoStep(new Cell(9999,9999));  // ↳ Ein Ziel außerhalb der Region.
        Check(!refused.Ok&&v.Player.Jobs.Single().Goal==second&&v.Player.Next==step,"Ablehnung behält den Weg");  // ↳ Der laufende Weg bleibt unverändert.
        v=Reload(v);  // ↳ Speichern und Laden mitten im Gehen.
        Check(v.Player.Jobs.Single() is {Tool:"walk"} kept&&kept.Goal==second,"Ego-Ziel nach Laden");  // ↳ Der Gehauftrag übersteht das Laden unverändert.
        Wait(v);  // ↳ Läuft bis zum Ziel.
        Check(v.Player.At==second&&v.Player.Jobs.Count==0,"Ego-Ziel erreicht");  // ↳ Die Hofperson steht am gewählten Feld.
        Do(v.Order("store",v.Pump!.At));  // ↳ Echte Arbeit an der Regenstation.
        var busy=v.EgoStep(first);  // ↳ Versucht, die Arbeit mit einem Schritt zu überschreiben.
        Check(!busy.Ok&&busy.Message=="Erst den laufenden Auftrag abschließen."&&v.Player.Jobs.Single().Tool=="store","Arbeit bleibt bei Ego-Schritt");  // ↳ Arbeit wird nie ersetzt.
        ValleyStore.Encode(v);  // ↳ Der Spielstand bleibt speicherbar.
    }  // ↳ Ende von Ego

    static (int Sites,int Actions,int Ready) Audit(Valley v,string name,string seed){  // ↳ Definiert Audit mit Rückgabetyp (int Sites,int Actions,int Ready)
        int sites=0,actions=0,ready=0;  // ↳ Legt sites, actions, ready vom Typ int an
        var keys=new HashSet<string>();  // ↳ Initialisiert keys mit ein neues Objekt vom Typ HashSet<string>
        foreach(var group in v.S.Sites.GroupBy(s=>(s.Kind,Own:s.Owner==0))){  // ↳ Verarbeitet jedes group aus v.S.Sites.GroupBy(s=>(s.Kind,Own:s.Owner=…
            foreach(var site in group.Take(group.Key.Own&&group.Key.Kind is not ("path" or "fence")?8:2)){  // ↳ Verarbeitet jedes site aus group.Take(group.Key.Own&&group.Key.Kind…
                var before=ValleyStore.Encode(v);  // ↳ Initialisiert before mit ValleyStore.Encode(v)
                int revision=v.Revision,signals=v.Signals;  // ↳ Legt revision, signals vom Typ int an
                var jobs=v.Player.Jobs.ToArray();  // ↳ Initialisiert jobs mit ein Array aus v.Player.Jobs
                var list=v.ActionsAt(site.Id,seed);  // ↳ Initialisiert list mit v.ActionsAt(site.Id,seed)
                Check(v.Revision==revision&&v.Signals==signals&&v.Player.Jobs.SequenceEqual(jobs)&&  // ↳ Prüft v.Revision==revision&&v.Signals=…
                    before.AsSpan().SequenceEqual(ValleyStore.Encode(v)),$"{name}: Vorschau verändert den Stand an {site.Kind} {site.Id}");  // ↳ Ruft before.AsSpan().SequenceEqual mit ValleyStore.Encode(v) auf
                Check(list.Count>0&&list[^1].Key=="walk"&&list.Count(a=>a.Primary)<=1&&list.Select(a=>a.Key).Distinct().Count()==list.Count,  // ↳ Prüft list.Count>0&&list[^1].Key=…
                    $"{name}: Liste an {site.Kind} {site.Id}");  // ↳ Übergibt $"{name}: Liste an {site.Kind} {site.Id}"
                if(site.Owner!=0)Check(list.Count==1,$"{name}: fremdes Eigentum bedienbar an {site.Kind} {site.Id}");  // ↳ Prüft list.Count==1, falls site.Owner!=0
                sites++;  // ↳ Erhöht sites um eins
                foreach(var a in list){  // ↳ Verarbeitet jedes a aus list
                    actions++;keys.Add(a.Key);  // ↳ Erhöht actions um eins
                    Check(a.Ready?a.Reason==""&&a.Effect!="":a.Reason!=""&&a.Minutes==0,$"{name}: Zeile {a.Key} an {site.Id}");  // ↳ Prüft a.Ready?a.Reason==""&&a.Effect!…
                    if(!a.Ready){  // ↳ Führt den Zweig aus, wenn !a.Ready
                        var refused=v.Perform(site.Id,a.Key,seed);  // ↳ Initialisiert refused mit v.Perform(site.Id,a.Key,seed)
                        Check(!refused.Ok&&refused.Message==a.Reason,$"{name}: Sperrgrund {a.Key} an {site.Id} · {a.Reason} / {refused.Message}");  // ↳ Prüft !refused.Ok&&refused.Message==a…
                        continue;  // ↳ Wechselt zum nächsten Durchlauf
                    }  // ↳ Ende von Bedingung !a.Ready
                    ready++;  // ↳ Erhöht ready um eins
                    Outcome(Reload(v),site.Id,a,seed,name);  // ↳ Ruft Outcome auf
                }  // ↳ Ende von Schleife über list
                Check(before.AsSpan().SequenceEqual(ValleyStore.Encode(v)),$"{name}: Ablehnung verändert den Stand an {site.Kind} {site.Id}");  // ↳ Prüft before.AsSpan().SequenceEqual…
            }  // ↳ Ende von Schleife über group.Take(group.Key…
        }  // ↳ Ende von Schleife über v.S.Sites.GroupBy(s=>(s.Kind…
        Check(!v.Perform(-5,"walk").Ok&&!v.Perform(v.Home.Id,"harvest").Ok&&!v.Perform(v.Market.Id,"fill").Ok,$"{name}: unbekanntes Ziel oder fremder Handgriff");  // ↳ Prüft !v.Perform(-5,"walk").Ok&&!v…
        Console.WriteLine($"OK HANDGRIFFE {name} · {sites} Objekte · {string.Join(", ",keys.Order())}");  // ↳ Gibt $"OK HANDGRIFFE {name} · {sites}… aus
        return (sites,actions,ready);  // ↳ Liefert (sites,actions,ready)
    }  // ↳ Ende von Audit

    // Run one announced action in a copy of the save and compare the booking with the forecast.
    static void Outcome(Valley v,int site,WorldAction told,string seed,string name){  // ↳ Definiert die Aktion Outcome
        string at=$"{name}: {told.Key} an {v.By(site)!.Kind} {site}";  // ↳ Initialisiert at mit $"{name}: {told.Key} an {v.By(site)!.Kind}…
        Check(Row(v,site,told.Key,seed)==told,at+" · Vorschau nach Neustart anders");  // ↳ Prüft Row(v,site,told.Key,seed)==told
        var bed=v.F.Find(site);var tree=v.Fruit(site);  // ↳ Initialisiert bed mit v.F.Find(site)
        var flock=v.S.Flocks.Find(f=>f.Id==site);var stove=v.Stove(site);  // ↳ Initialisiert flock mit v.S.Flocks.Find(f=>f.Id==site)
        int units=told.Key=="harvest"?v.Game.HarvestUnits(bed!):told.Key=="pick"?tree!.Fruit:  // ↳ Initialisiert units mit je nach told.Key=="harvest" entweder v.Game.HarvestUni… oder told.Key=…
            told.Key=="hen_collect"?flock!.Eggs.Count:told.Key=="jar"&&stove!.Ready.Count>0?1:0;  // ↳ Verknüpft die Teilausdrücke mit ==
        int stock=v.Stock,seeds=seed==""?0:v.F.Seeds[seed],joy=flock?.Joy??0;  // ↳ Legt stock, seeds, joy vom Typ int an
        bool linked=v.Connected(site);  // ↳ Initialisiert linked mit v.Connected(site)
        var body=v.S.Body;  // ↳ Initialisiert body mit v.S.Body
        double start=Clock(v),walked=v.S.Distance;  // ↳ Legt start, walked vom Typ double an
        decimal money=v.F.Money,water=Water(v),can=v.S.Water.Can,tank=v.S.Water.Reserve;  // ↳ Legt money, water, can, tank vom Typ decimal an
        Do(v.Perform(site,told.Key,seed));  // ↳ Ruft Do auf
        Check(v.Player.Jobs.Count is 1 or 2,at+" · Auftragsliste");  // ↳ Prüft v.Player.Jobs.Count is 1 or 2
        ValleyStore.Encode(v);  // ↳ Kodiert v
        var job=v.Player.Jobs[^1];  // ↳ Initialisiert job mit v.Player.Jobs[^1]
        for(int i=0;i<40000&&v.Player.Jobs.Any(j=>ReferenceEquals(j,job));i++)v.Advance(.05);  // ↳ Wiederholt den Schritt, solange i<40000&&v.Player.Jobs.Any(j…
        Check(!v.Player.Jobs.Any(j=>ReferenceEquals(j,job)),at+" · hängt");  // ↳ Prüft !v.Player.Jobs.Any(j…
        double took=Clock(v)-start;  // ↳ Initialisiert took mit Clock(v)-start
        Check(Math.Abs(took-told.Minutes)<=.5,at+$" · Dauer {took:0.00} statt {told.Minutes:0.00} min");  // ↳ Prüft Math.Abs(took-told.Minutes)<=.5
        Check(Math.Abs(v.S.Distance-walked-told.Metres)<=.5,at+$" · Weg {v.S.Distance-walked:0.00} statt {told.Metres:0.00} m");  // ↳ Prüft Math.Abs(v.S.Distance-walked-tol…
        Check(money-v.F.Money==told.Money,at+$" · Geld {money-v.F.Money} statt {told.Money}");  // ↳ Prüft money-v.F.Money==told.Money
        Check(water-Water(v)==told.Water,at+$" · Wasser {water-Water(v)} statt {told.Water}");  // ↳ Prüft water-Water(v)==told.Water
        bool right=told.Key switch{  // ↳ Initialisiert right mit den passenden Fall für told.Key
            "harvest" or "pick" or "hen_collect" or "jar"=>units>0&&v.Stock==stock+units,  // ↳ Für "harvest" or "pick" or… gilt units>0&&v.Stock==stock+units
            "sow"=>bed!.Crop==seed&&v.F.Seeds[seed]<seeds,  // ↳ Für "sow" gilt bed!.Crop==seed&&v.F.Seeds[seed]<seeds
            "water"=>v.Game.Wet(bed!),  // ↳ Für "water" gilt v.Game.Wet(bed!)
            "weed"=>!bed!.Weed,  // ↳ Für "weed" gilt !bed!.Weed
            "feed"=>bed!.Feed,  // ↳ Für "feed" gilt bed!.Feed
            "roots"=>tree!.Moisture==4||v.S.Water.Can+v.S.Water.Well==0,  // ↳ Für "roots" gilt tree!.Moisture==4||v.S.Water.Can+v.S.Water…
            "fill"=>v.S.Water.Can>can,  // ↳ Für "fill" gilt v.S.Water.Can>can
            "store"=>v.S.Water.Reserve>tank&&v.S.Water.Can<can,  // ↳ Für "store" gilt v.S.Water.Reserve>tank&&v.S.Water.Can<can
            "drink"=>v.S.Body.Thirst<=Math.Max(0,body.Thirst-60)+took/60*4+.01,  // ↳ Für "drink" gilt v.S.Body.Thirst<=Math.Max(0,body.Thirst-60…
            "meal"=>v.S.Body.Hunger<=Math.Max(0,body.Hunger-65)+took/60*2.6+.01,  // ↳ Für "meal" gilt v.S.Body.Hunger<=Math.Max(0,body.Hunger-65…
            "sit"=>Math.Abs(v.S.Body.Fatigue-(Math.Min(100,body.Fatigue+took/60*5)-Valley.PauseRelief))<.6,  // ↳ Für "sit" gilt Math.Abs(v.S.Body.Fatigue-(Math.Min(100…
            "switch" or "valve"=>v.Connected(site)!=linked,  // ↳ Für "switch" or "valve" gilt v.Connected(site)!=linked
            "hen_feed"=>flock!.Feed==flock.Need,  // ↳ Für "hen_feed" gilt flock!.Feed==flock.Need
            "hen_water"=>flock!.Water==flock.Need,  // ↳ Für "hen_water" gilt flock!.Water==flock.Need
            "hen_care"=>flock!.Joy==Math.Min(100,joy+8),  // ↳ Für "hen_care" gilt flock!.Joy==Math.Min(100,joy+8)
            "walk"=>v.Player.At==(v.By(site)!.Solid&&v.By(site)!.Entrance?v.By(site)!.Door:v.Player.At),  // ↳ Für "walk" gilt v.Player.At==(v.By(site)!.Solid&&v.By(site…
            _=>true  // ↳ Für _ gilt true
        };  // ↳ Ende von Outcome
        Check(right,at+" · Wirkung weicht von der Vorschau ab");  // ↳ Prüft right
        Wait(v);  // ↳ Ruft Wait mit v auf
        ValleyStore.Encode(v);  // ↳ Kodiert v
    }  // ↳ Ende von Outcome

    static void Leads(Valley garden,Valley yard){  // ↳ Definiert die Aktion Leads
        string? Lead(Valley v,int site,string seed="")=>v.ActionsAt(site,seed).FirstOrDefault(a=>a.Primary)?.Key;  // ↳ Definiert die lokale Funktion Lead
        var ripe=garden.S.Sites.First(s=>s.Grows&&garden.F.Find(s.Id)!.Ready);  // ↳ Initialisiert ripe mit garden.S.Sites.First(s=>s.Grows&&garden.F…
        var dry=garden.S.Sites.First(s=>s.Grows&&garden.F.Find(s.Id) is {Ready:false,Crop.Length:>0} t&&!garden.Game.Wet(t));  // ↳ Initialisiert dry mit garden.S.Sites.First(s=>s.Grows&&garden.F…
        var fruit=garden.S.Sites.First(s=>s.Kind=="apple"&&garden.Fruit(s.Id)!.Fruit>0);  // ↳ Initialisiert fruit mit garden.S.Sites.First(s=>s.Kind=…
        Check(Lead(garden,ripe.Id)=="harvest"&&Lead(garden,dry.Id)=="water"&&Lead(garden,fruit.Id)=="pick"&&  // ↳ Prüft „Vorrang im Schaugarten“
            Lead(garden,garden.Well.Id)=="fill"&&Lead(garden,Site(garden,"terrace"))=="sit","Vorrang im Schaugarten");  // ↳ Verknüpft die Teilausdrücke mit ==
        var full=Reload(garden);  // ↳ Initialisiert full mit Reload(garden)
        Do(full.Perform(full.Well.Id,"fill"));Wait(full);  // ↳ Ruft Do auf
        Check(full.S.Water.Can==full.S.Water.LitresPerCan&&Row(full,full.Well.Id,"fill") is {Ready:false,Reason:"Die Kanne ist voll."}&&  // ↳ Prüft „volle Kanne am Brunnen“
            Lead(full,full.Well.Id)=="drink","volle Kanne am Brunnen");  // ↳ Verknüpft die Teilausdrücke mit ==
        var empty=yard.S.Sites.First(s=>s.Kind=="bed"&&yard.F.Find(s.Id)!.Crop=="");  // ↳ Initialisiert empty mit yard.S.Sites.First(s=>s.Kind=="bed"&&yard…
        Check(yard.ActionsAt(empty.Id).Count==1&&Lead(yard,empty.Id,"radish")=="sow"&&  // ↳ Prüft „leeres Beet mit und ohne Saatwahl“
            Row(yard,empty.Id,"sow","radish").Needs=="1 × Saat","leeres Beet mit und ohne Saatwahl");  // ↳ Verknüpft die Teilausdrücke mit ==
        Check(Lead(yard,Site(yard,"coop"))=="hen_collect"&&Lead(yard,Site(yard,"kitchen"))=="jar"&&  // ↳ Prüft „Vorrang im Werkhof“
            Lead(yard,Site(yard,"lamp"))=="switch"&&Row(yard,yard.Home.Id,"meal") is {Money:Valley.MealPrice,Needs:"3,00 €"},"Vorrang im Werkhof");  // ↳ Verknüpft die Teilausdrücke mit ==
        // A post has no door. The walk ends on a free neighbouring square.
        var lamp=yard.By(Site(yard,"lamp"))!;  // ↳ Initialisiert lamp mit yard.By(Site(yard,"lamp"))!
        var walker=Reload(yard);  // ↳ Initialisiert walker mit Reload(yard)
        Do(walker.Perform(lamp.Id,"walk"));Wait(walker);  // ↳ Ruft Do auf
        Check(Math.Abs(walker.Player.At.X-lamp.At.X)+Math.Abs(walker.Player.At.Z-lamp.At.Z)==1&&  // ↳ Prüft „Weg zur Leuchte“
            Row(walker,lamp.Id,"walk") is {Ready:false,Reason:"Du stehst schon hier."},"Weg zur Leuchte");  // ↳ Ruft Row auf
        // A harvest that the store cannot take is refused before the walk, never dropped on arrival.
        var crowded=Reload(garden);  // ↳ Initialisiert crowded mit Reload(garden)
        Stock(crowded,"apple",crowded.Capacity-crowded.Stock);  // ↳ Ruft Stock auf
        var blocked=Row(crowded,ripe.Id,"harvest");  // ↳ Initialisiert blocked mit Row(crowded,ripe.Id,"harvest")
        Check(!blocked.Ready&&blocked.Reason.StartsWith("Im Lager sind nur 0 von",StringComparison.Ordinal)&&  // ↳ Prüft „volles Lager“
            !crowded.Perform(ripe.Id,"harvest").Ok&&crowded.Player.Jobs.Count==0,"volles Lager");  // ↳ Ergänzt die Argumente von Check
    }  // ↳ Ende von Leads

    static void Stroll(Valley yard){  // ↳ Definiert die Aktion Stroll
        var v=Reload(yard);  // ↳ Initialisiert v mit Reload(yard)
        int well=v.Well.Id;  // ↳ Initialisiert well mit v.Well.Id
        Do(v.Order("walk",new(9,9)));v.Advance(.3);  // ↳ Ruft Do auf
        Check(v.Player.Next!=null&&v.Player.Jobs.Single().Tool=="walk"&&v.Player.Road.Count>0,"unterwegs");  // ↳ Prüft „unterwegs“
        var drink=Row(v,well,"drink");  // ↳ Initialisiert drink mit Row(v,well,"drink")
        Check(drink.Ready&&drink.Water==1&&v.Player.Jobs.Single().Tool=="walk","Handgriff im Gehen");  // ↳ Prüft „Handgriff im Gehen“
        // A refused action keeps the walk and its route.
        var closed=v.S.Sites.Where(s=>s.Owner==0).SelectMany(s=>v.ActionsAt(s.Id).Where(a=>!a.Ready&&a.Key!="walk").Select(a=>(s.Id,a))).First();  // ↳ Initialisiert closed mit v.S.Sites.Where(s=>s.Owner==0).SelectMany…
        var road=v.Player.Road.ToArray();  // ↳ Initialisiert road mit ein Array aus v.Player.Road
        var refused=v.Perform(closed.Id,closed.a.Key);  // ↳ Initialisiert refused mit v.Perform(closed.Id,closed.a.Key)
        Check(!refused.Ok&&refused.Message==closed.a.Reason&&v.Player.Jobs.Single().Tool=="walk"&&  // ↳ Prüft „Ablehnung behält den Bummelweg“
            v.Player.Road.SequenceEqual(road),"Ablehnung behält den Bummelweg");  // ↳ Ruft v.Player.Road.SequenceEqual mit road auf
        double thirst=v.S.Body.Thirst;decimal level=v.S.Water.Well;  // ↳ Initialisiert thirst mit v.S.Body.Thirst
        double start=Clock(v);  // ↳ Initialisiert start mit Clock(v)
        Do(v.Perform(well,"drink"));  // ↳ Ruft Do auf
        Check(v.Player.Jobs.Single().Tool=="drink"&&v.Player.Road.Count==0&&v.Player.Next!=null,"Bummelweg ersetzt");  // ↳ Prüft „Bummelweg ersetzt“
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        while(v.Busy)v.Advance(.05);  // ↳ Wiederholt den Block, solange v.Busy
        Check(Math.Abs(Clock(v)-start-drink.Minutes)<=.5&&v.S.Water.Well==level-1&&v.S.Body.Thirst<thirst-50,"Trinken aus dem Gehen");  // ↳ Prüft „Trinken aus dem Gehen“
        // Real work is never replaced. The command names the reason and the list stays.
        var other=v.S.Sites.First(s=>s.Kind=="bed"&&v.F.Find(s.Id)!.Crop=="");  // ↳ Initialisiert other mit v.S.Sites.First(s=>s.Kind=="bed"&&v.F.Find…
        var direct=Row(v,other.Id,"sow","radish");  // ↳ Initialisiert direct mit Row(v,other.Id,"sow","radish")
        Do(v.Order("store",v.Pump!.At));  // ↳ Ruft Do auf
        var busy=Row(v,well,"drink");  // ↳ Initialisiert busy mit Row(v,well,"drink")
        Check(!busy.Ready&&busy.Reason=="Erst die aktuelle Arbeit beenden."&&!v.Perform(well,"drink").Ok&&  // ↳ Prüft „Arbeit bleibt stehen“
            v.Player.Jobs.Single().Tool=="store","Arbeit bleibt stehen");  // ↳ Verknüpft die Teilausdrücke mit ==
        // Garden work queues behind other work and is forecast from the end of the list.
        var next=Row(v,other.Id,"sow","radish");  // ↳ Initialisiert next mit Row(v,other.Id,"sow","radish")
        Check(direct.Ready&&next.Ready&&next.Minutes<direct.Minutes&&next.Metres<direct.Metres,"Folgeauftrag ab dem letzten Ziel");  // ↳ Prüft „Folgeauftrag ab dem letzten Ziel“
        Do(v.Perform(other.Id,"sow","radish"));  // ↳ Ruft Do auf
        Check(v.Player.Jobs.Count==2&&v.Player.Jobs[0].Tool=="store"&&v.Player.Jobs[1] is {Tool:"sow",K:"radish"},"Folgeauftrag angehängt");  // ↳ Prüft „Folgeauftrag angehängt“
        Wait(v);  // ↳ Ruft Wait mit v auf
        Check(v.F.Find(other.Id)!.Crop=="radish","Folgeauftrag ausgeführt");  // ↳ Prüft „Folgeauftrag ausgeführt“
        ValleyStore.Encode(v);  // ↳ Kodiert v
    }  // ↳ Ende von Stroll

    static void Pause(Valley yard){  // ↳ Definiert die Aktion Pause
        int seat=Site(yard,"terrace");  // ↳ Initialisiert seat mit Site(yard,"terrace")
        var rested=Reload(yard);rested.S.Body=rested.S.Body with{Fatigue=0};  // ↳ Initialisiert rested mit Reload(yard)
        Check(Row(rested,seat,"sit") is {Ready:false,Reason:"Du bist ausgeruht."}&&!rested.Pause(seat).Ok,"ausgeruht");  // ↳ Prüft „ausgeruht“
        var wet=Reload(yard);wet.F.Weather="rain";  // ↳ Initialisiert wet mit Reload(yard)
        Check(Row(wet,seat,"sit") is {Ready:false,Reason:"Bei Regen bleibt der Sitzplatz nass."}&&!wet.Perform(seat,"sit").Ok&&  // ↳ Prüft „Regen oder falsches Ziel“
            !wet.Pause(wet.Home.Id).Ok&&!wet.Pause(wet.Market.Id).Ok,"Regen oder falsches Ziel");  // ↳ Ergänzt die Argumente von Check
        var v=Reload(yard);  // ↳ Initialisiert v mit Reload(yard)
        var told=Row(v,seat,"sit");  // ↳ Initialisiert told mit Row(v,seat,"sit")
        Check(told.Ready&&told.Primary&&told.Effect=="Müdigkeit −10 % nach 30 Minuten","Ansage");  // ↳ Prüft „Ansage“
        double tired=v.S.Body.Fatigue,start=Clock(v);  // ↳ Legt tired, start vom Typ double an
        Do(v.Perform(seat,"sit"));  // ↳ Ruft Do mit v.Perform(seat,"sit") auf
        Check(!v.Order("hoe",new(0,3)).Ok&&!v.Pause(seat).Ok&&!v.Finish().Ok&&!v.Dismantle(seat).Ok,"keine Arbeit neben der Pause");  // ↳ Prüft „keine Arbeit neben der Pause“
        while(v.Player.Work<3)v.Advance(.05);  // ↳ Wiederholt den Block, solange v.Player.Work<3
        // Getting up early costs the time and gives no relief.
        var early=Reload(v);early.Cancel();Wait(early);  // ↳ Initialisiert early mit Reload(v)
        Check(early.S.Body.Fatigue>=tired&&early.Player.Jobs.Count==0,"Abbruch ohne Erholung");  // ↳ Prüft „Abbruch ohne Erholung“
        // A reloaded save resumes on the chair, a forged target is rejected.
        var forged=Reload(v);  // ↳ Initialisiert forged mit Reload(v)
        forged.Player.Jobs[0]=forged.Player.Jobs[0] with{Id=forged.Home.Id};  // ↳ Setzt forged.Player.Jobs[0] auf eine Kopie von forged.Player.Jobs[0] mit angepassten Werten
        bool rejected=false;  // ↳ Initialisiert rejected mit false
        try{ValleyStore.Encode(forged);}catch(InvalidDataException){rejected=true;}  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
        Check(rejected,"gefälschter Sitzplatz");  // ↳ Prüft „gefälschter Sitzplatz“
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        Check(v.Player.Work>=3&&v.Player.Jobs.Single().Tool=="sit","Neustart im Sitzen");  // ↳ Prüft „Neustart im Sitzen“
        while(v.Busy)v.Advance(.05);  // ↳ Wiederholt den Block, solange v.Busy
        double took=Clock(v)-start;  // ↳ Initialisiert took mit Clock(v)-start
        Check(Math.Abs(took-told.Minutes)<=.5&&took>=Valley.PauseMinutes&&  // ↳ Prüft Math.Abs(took-told.Minutes)<=…
            Math.Abs(v.S.Body.Fatigue-(tired+took/60*5-Valley.PauseRelief))<.2&&v.Message.StartsWith("Pause beendet",StringComparison.Ordinal),  // ↳ Verknüpft die Teilausdrücke mit <
            $"Erholung {tired:0.0} → {v.S.Body.Fatigue:0.0} in {took:0.0} min");  // ↳ Übergibt $"Erholung {tired:0.0} → {v.S.Body…
        // Below the relief the pause clears what is there and never goes negative.
        var light=Reload(yard);light.S.Body=light.S.Body with{Fatigue=4};  // ↳ Initialisiert light mit Reload(yard)
        Check(Row(light,seat,"sit").Effect.StartsWith("Müdigkeit −4 %",StringComparison.Ordinal),"kleine Müdigkeit");  // ↳ Prüft „kleine Müdigkeit“
        Do(light.Pause(seat));Wait(light);  // ↳ Ruft Do mit light.Pause(seat) auf
        Check(light.S.Body.Fatigue is >=0 and <4,"Untergrenze");  // ↳ Prüft „Untergrenze“
    }  // ↳ Ende von Pause
}  // ↳ Ende von WorldActionTests
