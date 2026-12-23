using Bloom;  // ↳ Nutzt Euro, Ergebnisse und Speicherformat des Kerns.
using System.Text.Json;  // ↳ Liest und schreibt die Einrichtung wie im Spielstand.
namespace Tal;  // ↳ Ordnet die Probe dem Tal zu.

// BP-021.36 und BP-021.28 · Einrichtung des Eigenheims, Stufe 2 des Hausbaus (ROADMAP „Zuhause ausbauen“).
// Katalog: mindestens 120 Stücke in zehn Gruppen, jedes mit mindestens drei Varianten, Preis, Zweck und Räumen. Suche auch ohne
// Umlaute, Filter nach Raum und Zweck, Sortierung nach Preis. Regeln im Haus aus HouseTests.TwoRooms: Wasser braucht eine Wand
// und der Abzug eine Außenwand im Rücken, Plätze an Türen bleiben frei, kein Möbel über einer Wand, je Lage ein Stück, Stühle
// belegen ihre Zelle ohne den Weg zu sperren, Teppich unter dem Tisch, Lampe nur auf einer Ablage und mit ihrem Möbel verschoben,
// gedreht und entfernt, Bilder nur an geschlossenen Wänden, Vorhang nur am Fenster, an der Decke je Zelle ein Stück.
// Bedienseite: Eine zur Wand gedrehte Werkbank ist nicht erreichbar, nach dem Drehen schon, und sie zählt einmal. Von zwei
// gleichen Werkbänken wird nur eine umbenannt und gedreht, die andere bleibt erreichbar. Kosten nur für neue oder umgefärbte
// Stücke, Umstellen und Entfernen kostenlos. Speicherform, ungültige Einträge und ein Umbau, der einem Stück die Wand nimmt.
// Auf dem Hof aus Seed 263: Suche „Spüle“ in der Küche, Variante, Voranschlag und Kasse, Wegnetz unter Möbeln, Teppich und
// Stuhl, Laden mit derselben Variante, „Hingehen“ zur richtigen Werkbank, niemand wird zugestellt oder eingeschlossen.
public static class FurnishTests  // ↳ Bündelt die Proben des Einrichtens.
{  // ↳ Beginn von FurnishTests
    static void Check(bool ok,string detail){if(!ok)throw new InvalidOperationException("Einrichten · "+detail);}  // ↳ Bricht mit der Kennung dieser Probe ab.
    static Valley Reload(Valley v)=>FarmFixtures.CheckedReload(v,Check);  // ↳ Vergleicht die Speicherbytes nach dem Laden.
    static void Work(Valley v,Result r)  // ↳ Wartet, bis ein Gang erledigt ist.
    {  // ↳ Beginn von Work
        Check(r.Ok,r.Message);  // ↳ Der Gang muss angenommen sein.
        for(int i=0;v.Busy;i++){Check(i<40000,"Gang endet nicht · "+v.Message);v.Advance(.05/Valley.ClockRate);}  // ↳ Jede Spielminute in zwanzig Schritten.
    }  // ↳ Ende von Work
    static HousePlan Put(HousePlan p,string code,Cell at,int facing)  // ↳ Stellt ein Stück auf, das passen muss.
    {  // ↳ Beginn von Put
        var next=p.WithItem(code,at,facing,out string why);  // ↳ Derselbe Weg wie im Fenster.
        Check(why==""&&!ReferenceEquals(next,p)&&next.Problem==p.Problem,$"{code} bei {at.X},{at.Z} · {why} · {next.Problem}");  // ↳ Passt und ändert sonst nichts am Haus.
        return next;  // ↳ Neuer Entwurf.
    }  // ↳ Ende von Put
    static string Refused(HousePlan p,string code,Cell at,int facing)  // ↳ Grund, warum ein Stück nicht passt.
    {  // ↳ Beginn von Refused
        var next=p.WithItem(code,at,facing,out string why);  // ↳ Versuch über denselben Weg.
        Check(ReferenceEquals(next,p)&&why!="",$"{code} bei {at.X},{at.Z} angenommen");  // ↳ Der Entwurf bleibt unverändert.
        return why;  // ↳ Grund für die Meldung.
    }  // ↳ Ende von Refused

    // Einrichtung für diese Probe und den Preisschutz im Haus aus HouseTests.TwoRooms, Lagen relativ zur Nordwestecke.
    internal static readonly (string Code,int X,int Z,int Facing)[] Set=[  // ↳ Elf Stücke, die Kennungen 1 bis 11 erhalten.
        ("spuele.salbei",6,0,0),("holzherd.weiss",6,2,3),("werkbank.eiche",4,0,0),("vorhang.leinen",5,0,0),  // ↳ Küche: Spüle an der Nordwand, Holzherd an der Außenwand, Werkbank unter dem Fenster.
        ("esstisch.eiche",0,0,0),("wohnteppich.beige",0,0,0),("tischlampe.opal",1,0,0),("kuechenstuhl.eiche",0,1,2),  // ↳ Wohnraum: Esstisch auf dem Teppich mit Lampe und Stuhl.
        ("landschaftsbild.gold",0,1,1),("haengelampe.opal",1,1,0),("werkbank.eiche",2,0,2)];  // ↳ Bild an der Westwand, Leuchte an der Decke, zweite Werkbank zur Wand gedreht.
    internal const decimal SetPrice=260m;  // ↳ 27 + 64 + 38 + 8 + 24 + 19 + 8 + 6 + 14 + 14 + 38 €.
    internal static HousePlan Furnish(HousePlan house,Cell a,int skip=0)=>  // ↳ Stellt die Stücke der Reihe nach auf, auf Wunsch ohne die ersten.
        Set.Skip(skip).Aggregate(house,(p,s)=>Put(p,s.Code,a.Offset(s.X,s.Z),s.Facing));  // ↳ Jedes Stück muss passen.

    public static void Run()  // ↳ Führt alle Proben aus und meldet das Ergebnis.
    {  // ↳ Beginn von Run
        string catalog=Catalog();  // ↳ Umfang, Suche, Filter und Sortierung.
        string rules=Rules();  // ↳ Regeln im Haus ohne Hof.
        string farm=Farm();  // ↳ Einrichten auf dem Hof.
        Console.WriteLine($"OK EINRICHTEN · {catalog} · {rules} · {farm}");  // ↳ Meldet die geprüften Fälle.
    }  // ↳ Ende von Run

    static string Catalog()  // ↳ Umfang, Varianten, Suche, Filter und Sortierung (BP-021.36).
    {  // ↳ Beginn von Catalog
        var all=FurnitureCatalog.Pieces;int variants=all.Sum(p=>p.Shades.Length),forms=all.Select(p=>p.Form).Distinct().Count();  // ↳ Zahlen für die Meldung.
        Check(all.Length>=120&&FurnitureCatalog.Groups.Length==10&&FurnitureCatalog.Groups.All(g=>all.Count(p=>p.Group==g.Id)>=10),$"Umfang · {all.Length} Stücke");  // ↳ Mindestens 120 Stücke, jede Gruppe mit zehn.
        Check(all.All(p=>p.Shades.Length>=3&&p.Price>0&&p.Rooms.Length>0)&&all.Select(p=>p.Id).Distinct().Count()==all.Length&&all.Select(p=>p.Name).Distinct().Count()==all.Length,"Varianten, Preis und eindeutige Namen");  // ↳ Jedes Stück ist wählbar.
        Check(FurnitureCatalog.Uses.All(u=>all.Any(p=>p.Use==u.Id))&&FurnitureCatalog.Rooms.All(r=>all.Any(p=>p.Rooms.Contains(r.Id))),"Jeder Zweck und jeder Raum hat Stücke");  // ↳ Kein Filter bleibt leer.
        int kitchen=Array.FindIndex(FurnitureCatalog.Groups,g=>g.Id=="kueche")+1;  // ↳ Gruppe Küche als Stelle im Filter.
        var hits=FurnitureCatalog.Search("Spüle",kitchen,0,0,0);  // ↳ Suche wie im Fenster.
        Check(hits.Length>=2&&hits[0].Id=="spuele"&&hits.Any(p=>p.Id=="doppelspuele")&&hits.All(p=>p.Group=="kueche"),"Suche Spüle · "+string.Join(", ",hits.Select(p=>p.Id)));  // ↳ Spüle zuerst in Katalogreihenfolge.
        Check(FurnitureCatalog.Search("spuele",kitchen,0,0,0).SequenceEqual(hits)&&FurnitureCatalog.Search("  SPÜLE ",kitchen,0,0,0).SequenceEqual(hits),"Suche ohne Umlaut und in Großbuchstaben");  // ↳ Gleiches Ergebnis.
        Check(FurnitureCatalog.Search("Spüle",0,0,0,0).Length>=hits.Length&&FurnitureCatalog.Search("gibtsnicht",0,0,0,0).Length==0,"Suche in allen Gruppen und ohne Treffer");  // ↳ Ohne Gruppe weiter, Unbekanntes leer.
        int bath=Array.FindIndex(FurnitureCatalog.Rooms,r=>r.Id=="bad")+1,light=Array.FindIndex(FurnitureCatalog.Uses,u=>u.Id=="licht")+1;  // ↳ Raum Bad und Zweck Licht.
        var baths=FurnitureCatalog.Search("",0,bath,0,0);var lights=FurnitureCatalog.Search("",0,0,light,0);  // ↳ Nur Filter, ohne Suchwort.
        Check(baths.Length>=10&&baths.All(p=>p.Rooms.Contains("bad"))&&lights.Length>=10&&lights.All(p=>p.Use=="licht"),$"Filter Bad {baths.Length}, Licht {lights.Length}");  // ↳ Beide Filter greifen.
        var cheap=FurnitureCatalog.Search("",0,0,0,1);var dear=FurnitureCatalog.Search("",0,0,0,2);  // ↳ Preis auf- und absteigend.
        Check(cheap.Length==all.Length&&cheap.Zip(cheap.Skip(1)).All(x=>x.First.Price<=x.Second.Price)&&dear.Zip(dear.Skip(1)).All(x=>x.First.Price>=x.Second.Price)&&  // ↳ Richtige Reihenfolge.
            dear[0].Price==all.Max(p=>p.Price)&&cheap[0].Price==all.Min(p=>p.Price),"Sortierung nach Preis");  // ↳ Teuerstes und günstigstes Stück vorn.
        var red=FurnitureCatalog.Search("Ochsenblut",0,0,0,0);  // ↳ Suche nach einer Variante.
        Check(red.Length>0&&red.All(p=>p.Shades.Any(s=>s.Name=="Ochsenblut")),"Suche nach Farbe");  // ↳ Auch Varianten sind auffindbar.
        Check(FurnitureCatalog.TryParse("spuele.salbei",out var sink,out var sage)&&FurnitureCatalog.Label("spuele.salbei")=="Spüle · Salbei"&&FurnitureCatalog.Code(sink,sage)=="spuele.salbei"&&  // ↳ Kurzform und Anzeige.
            !FurnitureCatalog.TryParse("spuele.gold",out _,out _)&&!FurnitureCatalog.TryParse("spuele",out _,out _)&&!FurnitureCatalog.TryParse(null,out _,out _)&&!FurnitureCatalog.TryParse("thron.gold",out _,out _),"Kurzform stück.farbe");  // ↳ Unbekanntes wird abgelehnt.
        return $"Katalog mit {all.Length} Stücken in {FurnitureCatalog.Groups.Length} Gruppen, {variants} Varianten und {forms} Formen, Preise {Euro.Show(cheap[0].Price)} bis {Euro.Show(dear[0].Price)}, " +  // ↳ Umfang.
            $"Suche „Spüle“ in der Küche mit {hits.Length} Treffern auch ohne Umlaut, Filter Bad {baths.Length} und Licht {lights.Length}, Sortierung nach Preis";  // ↳ Suche und Filter.
    }  // ↳ Ende von Catalog

    static string Rules()  // ↳ Aufstellen, Drehen, Umsetzen, Umbenennen und Kosten im Haus mit zwei Räumen (BP-021.28).
    {  // ↳ Beginn von Rules
        var o=new Cell(0,0);var house=HouseTests.TwoRooms(o);  // ↳ Wohnraum 4 × 3 m, Küche 3 × 3 m, Haustür bei (1,3), Innentür bei (4,1), Fenster bei (5,0).
        Check(house.Swing.Count==3&&house.Swing.Contains(new(1,2))&&house.Swing.Contains(new(3,1))&&house.Swing.Contains(new(4,1)),"Plätze an den Türen");  // ↳ Innen hinter der Haustür und beiderseits der Innentür.

        // Anschlüsse, Türplätze, Wände und Überschneidungen.
        var sink=Put(house,"spuele.weiss",new(6,0),0);var s=sink.Furniture[0];  // ↳ Spüle an der Nordwand der Küche.
        Check(s.Id==1&&sink.Blocked.Contains(new(6,0))&&sink.Reachable(s)&&sink.UseSpot(s)==new Cell(6,1)&&house.Blocked.Count==0,"Spüle mit Wand im Rücken");  // ↳ Von vorn erreichbar.
        Check(Refused(house,"spuele.weiss",new(5,1),0)=="Spüle: Der Wasseranschluss braucht eine Wand im Rücken.","Spüle mitten in der Küche");  // ↳ Keine Wand dahinter.
        Check(Refused(sink,"spuele.weiss",new(6,0),0)=="Spüle: Hier steht schon Spüle.","Zweite Spüle auf derselben Zelle");  // ↳ Je Lage ein Stück.
        Check(Put(house,"holzherd.weiss",new(6,2),3).Problem==""&&Refused(house,"holzherd.weiss",new(4,0),1)=="Holzherd: Der Abzug braucht eine Außenwand im Rücken.","Holzherd an Außen- und Innenwand");  // ↳ Die Trennwand führt nicht nach draußen.
        Check(Refused(house,"kleiderschrank.eiche",new(1,2),0)=="Kleiderschrank: Halte den Platz an der Tür frei."&&  // ↳ Hinter der Haustür.
            Refused(house,"kleiderschrank.eiche",new(3,0),1)=="Kleiderschrank: Halte den Platz an der Tür frei.","Plätze an Haus- und Innentür");  // ↳ Quer gestellt vor der Innentür.
        Check(Refused(house,"dreisitzer.leinen",new(2,0),0)=="Dreisitzer: Steht über einer Wand."&&Refused(house,"dreisitzer.leinen",new(5,2),0)=="Dreisitzer: Steht nicht ganz in einem Raum."&&  // ↳ Trennwand und Außenwand.
            Refused(house,"laeufer.beige",new(3,0),1)=="Läufer: Liegt über einer Wand.","Sofa und Läufer über einer Wand");  // ↳ Auch Teppiche queren keine Wand.

        // Stühle belegen ihre Zelle, sperren aber keinen Weg. Ein Schreibtisch mit Stuhl davor bleibt erreichbar.
        var chair=Put(house,"kuechenstuhl.eiche",new(2,1),0);var c=chair.Furniture[0];  // ↳ Ein Stuhl im Wohnraum.
        Check(Refused(chair,"kuechenstuhl.eiche",new(2,1),2)=="Küchenstuhl: Hier steht schon Küchenstuhl."&&Refused(chair,"sessel.leinen",new(2,1),0)=="Sessel: Hier steht schon Küchenstuhl."&&  // ↳ Stuhl und Sessel teilen keine Zelle.
            chair.Blocked.Count==0&&chair.Reachable(c)&&chair.UseSpot(c)==new Cell(2,1),"Stuhl sperrt keinen Weg");  // ↳ Hingehen heißt Platz nehmen.
        Check(Refused(house,"kuechenstuhl.eiche",new(1,2),0)=="Küchenstuhl: Halte den Platz an der Tür frei.","Stuhl hinter der Haustür");  // ↳ Türplätze gelten auch für Stühle.
        var desk=Put(chair,"schreibtisch.eiche",new(2,0),0);var d=desk.Furniture[^1];  // ↳ Schreibtisch mit dem Stuhl davor.
        Check(desk.Reachable(d)&&desk.UseSpot(d)==new Cell(2,1),"Schreibtisch mit Stuhl davor");  // ↳ Der Stuhl ist der Arbeitsplatz.

        // Teppich, Tisch und Lampe: Ablagestücke wandern mit ihrem Möbel und verschwinden mit ihm.
        var table=Put(Put(house,"wohnteppich.beige",new(0,0),0),"esstisch.eiche",new(0,0),0);int tid=table.Furniture[^1].Id;  // ↳ Esstisch auf dem Teppich.
        Check(table.Problem==""&&table.Blocked.Contains(new(0,0))&&table.Blocked.Contains(new(1,0))&&!table.Blocked.Contains(new(0,1)),"Teppich unter dem Tisch");  // ↳ Nur der Tisch sperrt.
        Check(Refused(table,"tischlampe.opal",new(2,1),0)=="Tischlampe: Braucht eine Ablage wie Tisch, Kommode oder Arbeitsplatte."&&  // ↳ Auf dem Boden.
            Refused(chair,"tischlampe.opal",new(2,1),0)=="Tischlampe: Braucht eine Ablage wie Tisch, Kommode oder Arbeitsplatte.","Lampe ohne Ablage");  // ↳ Ein Stuhl ist keine Ablage.
        var lit=Put(table,"tischlampe.opal",new(1,0),0);int lid=lit.Furniture[^1].Id;  // ↳ Lampe auf dem Tisch.
        Check(Refused(lit,"kaffeemaschine.chrom",new(1,0),0)=="Kaffeemaschine: Hier steht schon Tischlampe.","Ein Stück je Ablagezelle");  // ↳ Ablagen in eigener Lage.
        var moved=lit.Moved(tid,new(2,0),0,out string why);  // ↳ Tisch einen Meter nach Osten, neben den Teppich.
        Check(why==""&&moved.Item(tid)!.At==new Cell(2,0)&&moved.Item(lid)!.At==new Cell(3,0)&&moved.Item(lid)!.Facing==0,"Lampe wandert mit dem Tisch");  // ↳ Gleiche Stelle auf der Platte.
        var turned=moved.Turned(tid,out why);  // ↳ Vierteldrehung gegen den Uhrzeigersinn.
        Check(why==""&&turned.Item(tid) is {Facing:1,Wide:1,Deep:2}&&turned.Item(lid)!.At==new Cell(2,0)&&turned.Item(lid)!.Facing==1&&turned.Problem=="","Lampe dreht sich mit");  // ↳ Das östliche Ende liegt jetzt im Norden.
        var cleared=turned.WithoutItem(tid);  // ↳ Tisch entfernen.
        Check(cleared.Furniture.Count==1&&cleared.Furniture[0].Piece=="wohnteppich.beige","Lampe geht mit dem Tisch");  // ↳ Nur der Teppich bleibt.

        // Wand, Fenster und Decke.
        var picture=Put(house,"landschaftsbild.gold",new(0,0),0);int pid=picture.Furniture[0].Id;var north=new WallSide(new(0,0,true),true);  // ↳ Bild an der Nordwand.
        Check(picture.Furniture[0].Hook==north&&HousePlan.OnWall(north)==(new Cell(0,0),0)&&picture.ItemOn(north)?.Id==pid&&picture.Blocked.Count==0,"Bild an der Nordwand");  // ↳ Hängt an der richtigen Seite.
        Check(Refused(picture,"stillleben.gold",new(0,0),0)=="Stillleben: Hier hängt schon Landschaftsbild.","Ein Stück je Wandseite");  // ↳ Kein zweites Bild.
        Check(Refused(house,"landschaftsbild.gold",new(1,2),2)=="Landschaftsbild: Hier ist eine Tür."&&Refused(house,"landschaftsbild.gold",new(5,0),0)=="Landschaftsbild: Hier ist ein Fenster."&&  // ↳ Tür und Fenster.
            Refused(house,"landschaftsbild.gold",new(1,1),0)=="Landschaftsbild: Hier ist keine Wand."&&Refused(house,"landschaftsbild.gold",new(1,3),2)=="Landschaftsbild: Hängt nur innen an einer Wand.","Bilder an Tür, Fenster, ohne Wand und außen");  // ↳ Mitten im Raum und an der Fassade.
        Check(Refused(house,"vorhang.leinen",new(6,0),0)=="Vorhang: Gehört an ein Fenster.","Vorhang an der Wand");  // ↳ Nur am Fenster.
        var curtain=Put(house,"vorhang.leinen",new(5,0),0);  // ↳ Vorhang am Küchenfenster.
        Check(Refused(curtain,"blumenkasten.terrakotta",new(5,0),0)=="Blumenkasten: Hier hängt schon Vorhang.","Ein Stück je Fenster");  // ↳ Fenster wie Wandseite.
        var stuck=picture.Turned(pid,out why);  // ↳ Hängendes dreht sich nicht an Ort und Stelle.
        Check(ReferenceEquals(stuck,picture)&&why=="Landschaftsbild: Dreht sich mit der Wand. Setze das Stück an eine andere Wand.","Bild drehen");  // ↳ Nennt den Weg.
        var west=picture.Moved(pid,new(0,1),1,out why);  // ↳ Umsetzen an die Westwand.
        Check(why==""&&west.Item(pid)!.Hook==new WallSide(new(0,1,false),true),"Bild an die Westwand");  // ↳ Neue Wandseite.
        var ceiling=Put(house,"haengelampe.opal",new(2,1),0);  // ↳ Leuchte an der Decke.
        Check(Refused(ceiling,"kronleuchter.messing",new(2,1),0)=="Kronleuchter: Hier hängt schon Hängelampe."&&Put(ceiling,"kuechenstuhl.eiche",new(2,1),0).Problem==""&&ceiling.Blocked.Count==0,"Decke je Zelle einmal, darunter ein Stuhl");  // ↳ Eigene Lage.

        // Bedienseite: Eine zur Wand gedrehte Werkbank ist nicht erreichbar, nach dem Drehen schon, und sie zählt einmal.
        var bench=Put(house,"werkbank.eiche",new(0,0),2);var b=bench.Furniture[0];  // ↳ Mit der Bedienseite zur Nordwand.
        Check(bench.Problem==""&&!bench.Reachable(b)&&!bench.UseCells(b).Any()&&bench.UseSpot(b)==null,"Werkbank zur Wand gedreht");  // ↳ Gekennzeichnet, aber erlaubt.
        var once=bench.Turned(b.Id,out why);var twice=once.Turned(b.Id,out string why2);var w=twice.Item(b.Id)!;  // ↳ Zwei Vierteldrehungen.
        Check(why==""&&why2==""&&once.Item(b.Id) is {Facing:3,Wide:1,Deep:2}&&w.Facing==0&&w.At==b.At&&twice.Furniture.Count==1&&twice.Reachable(w)&&twice.UseSpot(w)==new Cell(0,1),"Werkbank zum Raum gedreht");  // ↳ Bedienseite nach Süden.
        var tb=twice.Bill(bench);var nb=twice.Bill(house);  // ↳ Gegen die gebaute Werkbank und gegen das leere Haus.
        Check(tb.Pieces==0&&tb.Moved==1&&tb.Total==0&&tb.Changes&&!tb.Shell&&nb.Pieces==1&&nb.PieceCost==38m,$"Gedrehte Werkbank zählt einmal · {tb}");  // ↳ Drehen ist kostenlos.

        // Zwei gleiche Werkbänke: Nur die zweite wird umbenannt und zur Wand gedreht, die erste bleibt unverändert erreichbar.
        var pair=Put(Put(house,"werkbank.eiche",new(0,0),0),"werkbank.eiche",new(2,0),0);var (a1,b1)=(pair.Furniture[0],pair.Furniture[1]);  // ↳ Nebeneinander an der Nordwand.
        var named=pair.Renamed(b1.Id,"Hobelplatz",out why);  // ↳ Eigener Name für die zweite.
        Check(why==""&&named.Item(b1.Id)!.Label=="Hobelplatz"&&named.Item(a1.Id)!.Label=="Werkbank"&&named.Item(a1.Id)!.Name==null&&named.Bill(pair) is {Moved:1,Total:0},"Nur die zweite Werkbank umbenannt");  // ↳ Umbenennen kostet nichts.
        Check(ReferenceEquals(pair.Renamed(b1.Id,"Hobel|platz",out why),pair)&&why=="Wähle einen einzeiligen Namen mit 1 bis 24 Zeichen ohne Steuerzeichen oder senkrechten Strich."&&  // ↳ Gleiche Regeln wie bei Kennzeichen.
            named.Renamed(b1.Id,"Werkbank",out _).Item(b1.Id)!.Name==null&&named.Renamed(b1.Id,"  ",out _).Same(pair),"Namen prüfen und zurücknehmen");  // ↳ Katalogname und leere Eingabe heißen kein eigener Name.
        var faced=named.Turned(b1.Id,out why).Turned(b1.Id,out why2);var A=faced.Item(a1.Id)!;var B=faced.Item(b1.Id)!;  // ↳ Zweite Werkbank zur Wand.
        Check(why==""&&why2==""&&B.Facing==2&&B.Name=="Hobelplatz"&&A==a1&&!faced.Reachable(B)&&faced.Reachable(A)&&faced.UseSpot(A)==new Cell(0,1),"Gedrehte zweite Werkbank");  // ↳ Die erste bleibt nutzbar.
        var back=faced.Moved(b1.Id,B.At,0,out why);  // ↳ Wieder zum Raum gedreht.
        Check(why==""&&back.UseSpot(back.Item(b1.Id)!)==new Cell(2,1)&&back.UseSpot(back.Item(a1.Id)!)==new Cell(0,1),"Jede Werkbank hat ihren Platz");  // ↳ Getrennte Bedienplätze.

        // Kosten: Neue und umgefärbte Stücke kosten den Katalogpreis, Umstellen und Entfernen nichts.
        var built=Furnish(house,o);var bb=built.Bill(house);  // ↳ Elf Stücke im leeren Haus.
        Check(built.Problem==""&&built.Furniture.Count==11&&built.Furniture[^1].Id==11&&bb.Pieces==11&&bb.PieceCost==SetPrice&&bb.Total==SetPrice&&!bb.Shell,$"Einrichtung · {bb}");  // ↳ Genau der Katalogpreis.
        Check(!built.Reachable(built.Item(11)!)&&built.Furniture.Where(i=>i.Id!=11).All(built.Reachable),"Nur die zur Wand gedrehte Werkbank ist unerreichbar");  // ↳ Alle anderen Bedienseiten sind frei.
        var change=built.Moved(8,new(1,1),2,out why);  // ↳ Stuhl unter die Hängelampe.
        change=change.Recoloured(5,"nuss",out why2);  // ↳ Esstisch in Nussbaum, die Lampe bleibt darauf.
        change=change.WithoutItem(1).WithItem("kronleuchter.messing",new(3,2),0,out string why3);  // ↳ Spüle weg, Kronleuchter neu.
        var cb=change.Bill(built);  // ↳ Gegen den eingerichteten Stand.
        Check(why==""&&why2==""&&why3==""&&change.Item(7)==built.Item(7)&&change.Item(12)?.Piece=="kronleuchter.messing"&&  // ↳ Lampe unverändert, neue Kennung hinter der höchsten.
            cb.Pieces==2&&cb.PieceCost==88m&&cb.Moved==1&&cb.Dropped==1&&cb.Total==88m&&!cb.Shell,$"Umstellen, Umfärben, Entfernen, Neukauf · {cb}");  // ↳ 24 € Tisch und 64 € Kronleuchter.
        Check(built.Recoloured(5,"gold",out why) is var same&&ReferenceEquals(same,built)&&why=="Diese Variante gibt es nicht."&&  // ↳ Nur Varianten der eigenen Farbreihe.
            ReferenceEquals(built.Moved(99,o,0,out why2),built)&&why2=="Dieses Stück steht nicht mehr im Entwurf.","Unbekannte Variante und Kennung");  // ↳ Nichts ändert sich.

        // Speicherform und ungültige Einträge.
        var saved=built.Renamed(11,"Hobelplatz",out _);  // ↳ Mit einem eigenen Namen.
        string json=JsonSerializer.Serialize(saved,Data.Json);var loaded=JsonSerializer.Deserialize<HousePlan>(json,Data.Json)!;  // ↳ Schreibweise des Spielstands.
        Check(loaded.Same(saved)&&loaded.Problem==""&&loaded.Item(1)!.Piece=="spuele.salbei"&&loaded.Item(11)!.Name=="Hobelplatz"&&  // ↳ Gleiches Haus nach dem Lesen.
            json.Contains("\"items\":[{\"id\":1,\"piece\":\"spuele.salbei\",\"x\":6,\"z\":0,\"facing\":0},",StringComparison.Ordinal)&&json.Split("\"name\"").Length==2,"Speicherform · "+json);  // ↳ Kurz, Namen nur wo vergeben.
        HousePlan With(HouseItem[] items)=>new(house.Walls,house.Doors,house.Windows,items:items);  // ↳ Gleiches Haus mit fremder Einrichtung.
        var spoiled=new (string Name,HousePlan Plan)[]{  // ↳ Je ein Fehler in sonst gültigen Angaben.
            ("unbekannte Variante",With([new(1,"spuele.gold",6,0,0)])),("unbekanntes Stück",With([new(1,"thron.gold",6,0,0)])),("ohne Stück",With([new(1,null!,6,0,0)])),  // ↳ Nur Katalogstücke.
            ("doppelte Kennung",With([new(1,"spuele.weiss",6,0,0),new(1,"hocker.eiche",2,1,0)])),("fallende Kennung",With([new(2,"spuele.weiss",6,0,0),new(1,"hocker.eiche",2,1,0)])),  // ↳ Streng steigende Kennungen.
            ("Kennung null",With([new(0,"spuele.weiss",6,0,0)])),("Richtung vier",With([new(1,"spuele.weiss",6,0,4)])),("leerer Eintrag",With([null!])),  // ↳ Kennung, Richtung und Eintrag.
            ("Name mit Strich",With([new(1,"spuele.weiss",6,0,0,"Spü|le")])),("Name mit Rand",With([new(1,"spuele.weiss",6,0,0," Spüle")])),("außerhalb des Hofs",With([new(1,"spuele.weiss",99,0,0)]))};  // ↳ Name und Lage.
        foreach(var (name,plan) in spoiled)Check(plan.Problem=="Ungültiger Grundriss.",$"Gegenprobe {name} · {plan.Problem}");  // ↳ Jeder Fehler wird erkannt.
        Check(With([new(1,"spuele.weiss",5,1,0)]).Problem=="Spüle: Der Wasseranschluss braucht eine Wand im Rücken. Stelle das Stück im Einrichten um.","Stück ohne Anschluss im Spielstand");  // ↳ Lesbar, aber nicht baubar.
        var wet=Put(house,"spuele.weiss",new(4,2),1);  // ↳ Spüle an der Trennwand, Rücken nach Westen.
        Check(wet.WithoutLine((4,0),(4,3)).Problem=="Spüle: Der Wasseranschluss braucht eine Wand im Rücken. Stelle das Stück im Einrichten um.","Trennwand unter der Spüle abreißen");  // ↳ Der Umbau nennt das Stück.
        return $"Spüle und Holzherd an ihren Wänden, Türplätze, Wände und Überschneidungen, Stuhl ohne Wegsperre, Lampe mit dem Tisch verschoben, gedreht und entfernt, Bilder, Vorhang und Decke · " +  // ↳ Regeln.
            $"zur Wand gedrehte Werkbank unerreichbar und nach dem Drehen erreichbar, von zwei gleichen nur eine umbenannt und gedreht · Einrichtung {Euro.Show(bb.Total)}, Umfärben und Neukauf {Euro.Show(cb.Total)}, " +  // ↳ Bedienseite und Kosten.
            $"Umstellen und Entfernen 0 € · {spoiled.Length} ungültige Einträge abgelehnt, Abriss unter der Spüle gemeldet";  // ↳ Speicherform.
    }  // ↳ Ende von Rules

    static string Farm()  // ↳ Einrichten auf dem Hof aus Seed 263.
    {  // ↳ Beginn von Farm
        var v=Valley.Create(263);v.F.Money=5000;  // ↳ Starthof mit Geld für Haus und Möbel.
        var lot=HouseTests.Lot(v);Check(lot!=null,"Kein Bauplatz für zwei Räume");var a=lot!.Value;var house=HouseTests.TwoRooms(a);  // ↳ Dieselbe Lage wie in der Hausbauprobe.
        Check(v.BuildHome(house,v.QuoteHome(house)).Ok,"Haus bauen");  // ↳ Zuerst das leere Haus.
        Check(v.VisitPiece(1).Message=="Dieses Stück steht noch nicht im Haus. Übernimm zuerst die Einrichtung.","Hingehen ohne Einrichtung");  // ↳ Nur gebaute Stücke.

        // Prüffall BP-021.36: in der Küche nach „Spüle“ suchen, eine Variante wählen und aufstellen.
        int kitchen=Array.FindIndex(FurnitureCatalog.Groups,g=>g.Id=="kueche")+1;var sink=FurnitureCatalog.Search("Spüle",kitchen,0,0,0)[0];  // ↳ Erster Treffer.
        string code=FurnitureCatalog.Code(sink,Array.Find(sink.Shades,s=>s.Name=="Salbei")!);  // ↳ Variante Salbei.
        var draft=v.OwnHouse!.House!.WithItem(code,a.Offset(6,0),0,out string why);var quote=v.QuoteHome(draft);  // ↳ Voranschlag wie im Fenster.
        Check(code==Set[0].Code&&why==""&&quote.Ok&&quote.Cost==sink.Price&&quote.Bill.Pieces==1&&!quote.Bill.Shell,$"Voranschlag Spüle · {quote.Reason} · {quote.Cost}");  // ↳ Genau der Katalogpreis.
        decimal money=v.F.Money,spent=v.F.Log.Expense.GetValueOrDefault("Hofausbau");int id=v.OwnHouse.Id;  // ↳ Stand vor dem Kauf.
        v.F.Money-=1;var stale=v.BuildHome(draft,quote);v.F.Money+=1;  // ↳ Die Kasse ändert sich nach dem Voranschlag.
        Check(!stale.Ok&&v.OwnHouse.House!.Furniture.Count==0&&v.F.Money==money,"Veralteter Voranschlag · "+stale.Message);  // ↳ Keine Buchung.
        var placed=v.BuildHome(draft,v.QuoteHome(draft));  // ↳ Kauf mit frischem Voranschlag.
        Check(placed.Ok&&placed.Message==$"Eingerichtet   ·   1 Stück im Haus   ·   −{Euro.Show(sink.Price)}"&&v.F.Money==money-sink.Price&&  // ↳ Kasse genau um den Preis kleiner.
            v.F.Log.Expense.GetValueOrDefault("Hofausbau")==spent+sink.Price&&v.OwnHouse!.Id==id,"Spüle aufgestellt · "+placed.Message);  // ↳ Im Hofausbau gebucht, gleiches Haus.
        Check(!v.Map.Free(a.Offset(6,0))&&v.QuoteHome(draft).Reason=="Der Entwurf entspricht dem gebauten Haus.","Spüle im Wegnetz und kein zweites Mal");  // ↳ Keine doppelte Buchung.
        var cards=v.Books.Assets.Where(x=>x.Site==id).ToArray();decimal shell=house.Bill(null).Total;  // ↳ Anlagenkarten des Hauses nach dem Kauf.
        Check(cards.Where(x=>x.Kind=="bau").Sum(x=>x.Cost)==shell&&cards.Single(x=>x.Kind=="ausstattung") is {Name:Valley.FurnitureAsset} chair&&chair.Cost==sink.Price&&chair.Life==Valley.AssetYears("ausstattung")*4*v.F.Options.Length,  // ↳ Hülle und Möbel getrennt.
            $"Anlagenbuch · Haus {cards.Where(x=>x.Kind=="bau").Sum(x=>x.Cost)} statt {shell}, Einrichtung {cards.Where(x=>x.Kind=="ausstattung").Sum(x=>x.Cost)}");  // ↳ Die Spüle zählt als Hofausstattung des Hauses.
        v=Reload(v);  // ↳ Speichert und lädt den Hof.
        Check(v.OwnHouse!.House!.Item(1) is {Piece:"spuele.salbei"} again&&again.At==a.Offset(6,0)&&!v.Map.Free(a.Offset(6,0)),"Spüle nach dem Laden");  // ↳ Dieselbe Variante an derselben Stelle.

        // Übrige Einrichtung: Möbel sperren das Wegnetz, Teppich, Stuhl und Leuchte nicht.
        money=v.F.Money;var full=Furnish(v.OwnHouse.House,a,1);var rest=v.QuoteHome(full);  // ↳ Zehn weitere Stücke.
        Check(rest.Ok&&rest.Cost==SetPrice-sink.Price&&rest.Bill.Pieces==10,$"Voranschlag für zehn Stücke · {rest.Reason} · {rest.Cost}");  // ↳ Die Spüle kostet nicht noch einmal.
        var done=v.BuildHome(full,rest);  // ↳ Bestätigt die Einrichtung.
        Check(done.Ok&&done.Message==$"Eingerichtet   ·   11 Stücke im Haus   ·   −{Euro.Show(SetPrice-sink.Price)}"&&v.F.Money==money-(SetPrice-sink.Price),"Einrichtung · "+done.Message);  // ↳ Genau der Voranschlag.
        var m=v.Map;  // ↳ Wegnetz nach dem Einrichten.
        Check(!m.Free(a.Offset(0,0))&&!m.Free(a.Offset(4,0))&&!m.Free(a.Offset(6,2))&&m.Free(a.Offset(1,1))&&m.Free(a.Offset(0,1))&&m.Free(a.Offset(5,1)),"Möbel sperren, Teppich, Stuhl und Leuchte nicht");  // ↳ Tisch, Werkbank und Herd sperren.

        // Prüffall BP-021.28: zwei gleiche Werkbänke, nur die zur Wand gedrehte wird umbenannt und gedreht.
        var named=v.OwnHouse!.House!.Renamed(11,"Hobelplatz",out why);var rename=v.QuoteHome(named);  // ↳ Eigener Name für die zweite Werkbank.
        Check(why==""&&rename.Ok&&rename.Cost==0&&rename.Bill.Moved==1&&v.BuildHome(named,rename).Ok,"Umbenennen kostenlos · "+rename.Reason);  // ↳ Ohne Buchung.
        var refused=v.VisitPiece(11);  // ↳ Zur Wand gedreht.
        Check(!refused.Ok&&refused.Message=="Hobelplatz ist nicht erreichbar. Drehe das Stück oder stelle den Platz davor frei."&&!v.Busy,"Hingehen zur Wand gedreht · "+refused.Message);  // ↳ Kein Gang.
        Work(v,v.VisitPiece(3));Check(v.Player.At==a.Offset(4,1),$"Hingehen zur ersten Werkbank · {v.Player.At}");  // ↳ Die erste bleibt nutzbar.
        var turned=v.OwnHouse!.House!.Turned(11,out why).Turned(11,out string why2);var turn=v.QuoteHome(turned);  // ↳ Zwei Vierteldrehungen zum Raum.
        Check(why==""&&why2==""&&turn.Ok&&turn.Cost==0&&turn.Bill.Moved==1&&turn.Bill.Pieces==0,"Drehen kostenlos · "+turn.Reason);  // ↳ Zählt einmal und kostet nichts.
        var turnDone=v.BuildHome(turned,turn);  // ↳ Bestätigt das Drehen.
        Check(turnDone.Ok&&turnDone.Message=="Eingerichtet   ·   11 Stücke im Haus"&&v.OwnHouse!.House!.Furniture.Count(i=>i.Kind.Id=="werkbank")==2,"Gedreht · "+turnDone.Message);  // ↳ Weiterhin zwei Werkbänke.
        Work(v,v.VisitPiece(11));Check(v.Player.At==a.Offset(2,1),$"Hingehen zum Hobelplatz · {v.Player.At}");  // ↳ Der Gang führt zur richtigen Werkbank.
        Check(v.OwnHouse!.House!.Item(3) is {Name:null,Facing:0} first&&v.OwnHouse.House.UseSpot(first)==a.Offset(4,1),"Erste Werkbank unverändert");  // ↳ Name und Platz bleiben.

        // Niemand wird zugestellt oder eingeschlossen.
        var armchair=v.OwnHouse.House.WithItem("sessel.leinen",a.Offset(2,1),0,out why);  // ↳ Sessel genau dort, wo die Figur steht.
        Check(why==""&&v.QuoteHome(armchair).Reason=="Dort steht gerade jemand. Warte, bis der Platz frei ist.","Niemand wird zugestellt · "+v.QuoteHome(armchair).Reason);  // ↳ Sperrt den Kauf.
        var stool=v.OwnHouse.House.WithItem("hocker.eiche",a.Offset(2,1),0,out why);  // ↳ Ein Hocker lässt sich beiseiteschieben.
        Check(why==""&&v.QuoteHome(stool).Ok,"Hocker unter der Figur · "+v.QuoteHome(stool).Reason);  // ↳ Erlaubt.
        Work(v,v.VisitPiece(3));  // ↳ Die Figur geht zurück in die Küche.
        var bed=v.OwnHouse.House.WithItem("einzelbett.eiche",a.Offset(2,1),0,out why);  // ↳ Ein Bett trennt den Wohnraum zwischen Haustür und Küche.
        Check(why==""&&v.QuoteHome(bed).Reason=="Der Bau versperrt einen Zugang oder laufenden Weg oder schließt jemanden ein.","Niemand wird eingeschlossen · "+v.QuoteHome(bed).Reason);  // ↳ Die Figur käme nicht mehr hinaus.

        // Ungültige Spielstände: Stück ohne Anschluss und unbekannte Variante im gebauten Haus.
        int rejected=0;var walls=v.OwnHouse.House.Walls;  // ↳ Zählt abgelehnte Spielstände.
        foreach(var (name,item) in new (string,HouseItem)[]{("Spüle ohne Wand",new(12,"spuele.weiss",a.X+5,a.Z+1,0)),("unbekannte Variante",new(12,"spuele.gold",a.X+5,a.Z+1,0))}){  // ↳ Je ein verdorbener Eintrag.
            var copy=FarmFixtures.Reload(v);int i=copy.S.Sites.FindIndex(s=>s.Kind==Valley.HouseKind);var h=copy.S.Sites[i].House!;  // ↳ Unabhängige Kopie.
            copy.S.Sites[i]=copy.S.Sites[i] with{House=new HousePlan(h.Walls,h.Doors,h.Windows,h.Floors,h.Sides,h.Roof,[..h.Furniture,item])};string message="";  // ↳ Hängt den Eintrag an.
            try{ValleyStore.Decode(ValleyStore.Encode(copy));}catch(InvalidDataException e){message=e.Message;}  // ↳ Speichern oder Laden muss ablehnen.
            Check(message.Contains("(Bauobjekt)",StringComparison.Ordinal),$"Gegenprobe {name} · {message}");rejected++;  // ↳ Mit der Regel für Bauobjekte.
        }  // ↳ Ende der Gegenproben.

        // Abbau: Die Einrichtung geht mit dem Haus, ohne Erlös.
        money=v.F.Money;var gone=v.Dismantle(v.OwnHouse.Id);  // ↳ Abbau über das Hausfenster.
        Check(gone.Ok&&v.OwnHouse==null&&v.F.Money==money&&v.Map.Free(a.Offset(0,0)),"Abbau · "+gone.Message);  // ↳ Kein Erlös, Zellen wieder frei.
        Check(v.Finish().Ok&&!v.Books.Assets.Any(x=>x.Site==id),"Haus und Einrichtung nach dem Abbau aus dem Anlagenbuch");  // ↳ Beide Karten gehen am Abend als Abgang.
        return $"Suche „Spüle“ in der Küche, Variante Salbei für {Euro.Show(sink.Price)}, veralteter Voranschlag ohne Buchung, Möbel als eigene Anlage am Haus, nach dem Laden dieselbe Variante, " +  // ↳ BP-021.36.
            $"zehn weitere Stücke für {Euro.Show(SetPrice-sink.Price)}, Möbel sperren Zellen, Teppich, Stuhl und Leuchte nicht, Hingehen zur Werkbank mit der Bedienseite an der Wand abgelehnt, " +  // ↳ Einrichtung und Wegnetz.
            $"nach dem Drehen ohne Kosten zur richtigen Werkbank, niemand zugestellt oder eingeschlossen, {rejected} ungültige Spielstände abgelehnt, Abbau ohne Erlös mit Abgang beider Anlagen";  // ↳ BP-021.28.
    }  // ↳ Ende von Farm
}  // ↳ Ende von FurnishTests
