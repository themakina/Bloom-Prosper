using Bloom;  // ↳ Nutzt Euro, Ergebnisse und Speicherformat des Kerns.
using System.Text.Json;  // ↳ Liest und schreibt Grundrisse wie im Spielstand.
namespace Tal;  // ↳ Ordnet die Probe dem Tal zu.

// BP-021.25 bis 021.27 und BP-014.03 · Eigenheim nach eigenem Grundriss, Stufe 1 des Hausbaus (ROADMAP „Zuhause ausbauen“).
// Ohne Hof: Räume aus geschlossenen Umrissen, gemeinsame Wände nur einmal, Türen und Erreichbarkeit, Zusammenlegen, Winkelraum,
// offene Umrisse, freistehende Wand, Größengrenze, getrennte Räume, Beläge je Wandseite, Fassade, Böden je Raum, Dach, Kosten
// nur für Geändertes, unveränderliche Entwürfe für Rücknahme und Wiederholung, Speicherform und ungültige Grundrisse.
// Auf dem Hof aus Seed 263: Kostenvoranschlag und Bau mit Buchung im Hofausbau und Anlagenbuch, veralteter Voranschlag ohne
// Buchung, Wände, Türen, Fenster und Ecken im Wegnetz, Weg durch Haus- und Innentür, Sperre bei laufender Arbeit, Umbau nur
// für die Küchenwände, gleicher Entwurf, Laden, ungültige Spielstände, Abriss einer Trennwand ohne Kosten, Zugänge anderer
// Bauten in beide Richtungen und Abbau ohne Erlös.
public static class HouseTests  // ↳ Bündelt die Proben des Hausbaus.
{  // ↳ Beginn von HouseTests
    static void Check(bool ok,string detail){if(!ok)throw new InvalidOperationException("Hausbau · "+detail);}  // ↳ Bricht mit der Kennung dieser Probe ab.
    static Valley Reload(Valley v)=>FarmFixtures.CheckedReload(v,Check);  // ↳ Vergleicht die Speicherbytes nach dem Laden.
    static void Work(Valley v,Result r)  // ↳ Wartet, bis ein Auftrag erledigt ist.
    {  // ↳ Beginn von Work
        Check(r.Ok,r.Message);  // ↳ Der Auftrag muss angenommen sein.
        for(int i=0;v.Busy;i++){Check(i<40000,"Auftrag endet nicht · "+v.Message);v.Advance(.05/Valley.ClockRate);}  // ↳ Jede Spielminute in zwanzig Schritten.
    }  // ↳ Ende von Work

    // Zwei Räume nebeneinander: Wohnraum 4 × 3 m mit Haustür im Süden, Küche 3 × 3 m mit Innentür und Fenster im Norden.
    internal static HousePlan TwoRooms(Cell a)=>HousePlan.Empty  // ↳ Gemeinsamer Entwurf für diese Probe und den Preisschutz.
        .WithRoom(a,a.Offset(3,2))  // ↳ Wohnraum.
        .WithRoom(a.Offset(4,0),a.Offset(6,2))  // ↳ Küche an der Ostwand des Wohnraums.
        .WithOpening(new(a.X+1,a.Z+3,true),HouseOpening.Door)  // ↳ Haustür in der Südwand.
        .WithOpening(new(a.X+4,a.Z+1,false),HouseOpening.Door)  // ↳ Innentür zur Küche.
        .WithOpening(new(a.X+5,a.Z,true),HouseOpening.Window);  // ↳ Küchenfenster nach Norden.
    internal const decimal TwoRoomPrice=585m;  // ↳ 23 m Wand je 12 €, zwei Türen je 28 €, ein Fenster 22 €, 21 m² Dielen je 5 € und Ziegeldach je 6 €.

    // Nächster baufähiger Platz für das Haus mit zwei Räumen, vom Eingang des Landhauses aus gesucht.
    internal static Cell? Lot(Valley v)  // ↳ Probiert die Lagen über den regulären Kostenvoranschlag.
    {  // ↳ Beginn von Lot
        var door=v.Home.Door;  // ↳ Mittelpunkt der Suche.
        var spots=from x in Enumerable.Range(-Cell.Half,2*Cell.Half) from z in Enumerable.Range(-Cell.Half,2*Cell.Half)  // ↳ Jede Lage auf dem Hofraster.
            orderby Math.Abs(x-door.X)+Math.Abs(z-door.Z),z,x select new Cell(x,z);  // ↳ Die nächste Lage zuerst, bei Gleichstand von Nordwest.
        foreach(var a in spots)if(v.QuoteHome(TwoRooms(a)).Ok)return a;  // ↳ Erste Lage mit baubereitem Voranschlag.
        return null;  // ↳ Kein Platz auf dem eigenen Land.
    }  // ↳ Ende von Lot

    public static void Run()  // ↳ Führt alle Proben aus und meldet das Ergebnis.
    {  // ↳ Beginn von Run
        string plans=Plans();  // ↳ Grundrisse ohne Hof.
        string farm=Farm();  // ↳ Bau, Umbau und Abbau auf dem Hof.
        Console.WriteLine($"OK HAUSBAU · {plans} · {farm}");  // ↳ Meldet die geprüften Fälle.
    }  // ↳ Ende von Run

    static string Plans()  // ↳ Grundriss, Räume, Beläge und Kosten ohne Hof.
    {  // ↳ Beginn von Plans
        var empty=HousePlan.Empty;var o=new Cell(0,0);  // ↳ Leerer Entwurf und Ursprung.
        Check(empty.Problem=="Ziehe zuerst einen Raum auf."&&empty.RoomCount==0&&empty.Cells.Count==0,"Leerer Entwurf · "+empty.Problem);  // ↳ Ohne Wände kein Haus.
        var one=empty.WithRoom(o,new(3,2));  // ↳ Raumwerkzeug von Ecke zu Ecke.
        Check(one.WallKeys.Count==14&&one.RoomCount==1&&one.Cells.Count==12&&one.Width==4&&one.Depth==3&&one.Anchor==o,"Raum 4 × 3 m");  // ↳ Vier Wände, zwölf Felder.
        Check(one.Problem=="Setze eine Haustür in eine Außenwand."&&empty.WallKeys.Count==0,"Raum ohne Haustür · "+one.Problem);  // ↳ Der leere Entwurf bleibt leer.
        var two=one.WithRoom(new(4,0),new(6,2));  // ↳ Zweiter Raum an der Ostwand.
        Check(two.WallKeys.Count==23&&two.RoomCount==2&&two.Cells.Count==21&&two.Size(0)=="4 × 3 m"&&two.Size(1)=="3 × 3 m",$"Gemeinsame Wand einmal · {two.WallKeys.Count} Stück");  // ↳ Die gemeinsame Wand zählt einmal.
        var front=two.WithOpening(new(1,3,true),HouseOpening.Door);  // ↳ Nur die Haustür.
        Check(front.Problem=="Raum ohne Tür (3 × 3 m). Setze eine Tür in eine seiner Wände.","Küche ohne Tür · "+front.Problem);  // ↳ Benennt den unerreichbaren Raum.
        var house=TwoRooms(o);  // ↳ Vollständiges Haus.
        Check(house.Problem==""&&house.FrontDoor==new WallKey(1,3,true)&&house.Door==new Cell(1,3)&&house.Openings.Count==3,"Haustür und Laufpunkt · "+house.Problem);  // ↳ Laufpunkt draußen vor der Tür.
        Check(house.Outward(new(1,3,true))==new Cell(1,3)&&house.Outward(new(4,1,false))==null,"Außen- und Innenwand");  // ↳ Die Innentür führt nicht nach draußen.
        var bill=house.Bill(null);  // ↳ Neubau auf leerem Grund.
        Check(bill.Walls==23&&bill.Doors==2&&bill.Windows==1&&bill.FloorArea==21&&bill.FloorCost==105m&&bill.CoverArea==0&&bill.RoofArea==21&&bill.RoofCost==126m&&bill.Total==TwoRoomPrice,$"Neubau · {bill}");  // ↳ Alle Posten einzeln.
        var wing=house.WithRoom(new(7,0),new(8,2)).WithOpening(new(7,1,false),HouseOpening.Door);var wb=wing.Bill(house);  // ↳ Anbau im Osten mit Tür.
        Check(wing.Problem==""&&wing.RoomCount==3&&wb.Walls==7&&wb.Doors==1&&wb.Windows==0&&wb.FloorArea==6&&wb.RoofArea==6&&wb.Total==178m&&  // ↳ Nur neue Wände, Boden und Dach.
            wing.SideAt(new(new(7,1,false),true))==HouseCatalog.Inner,$"Anbau · {wb}");  // ↳ Die frühere Fassade ist jetzt Innenseite.
        var merged=house.WithoutLine((4,0),(4,3));var mb=merged.Bill(house);  // ↳ Trennwand samt Innentür abreißen.
        Check(merged.RoomCount==1&&merged.Cells.Count==21&&merged.Size(0)=="7 × 3 m"&&merged.Openings.Count==2&&merged.Problem==""&&mb.Removed==3&&mb.Total==0&&mb.Changes,$"Trennwand abgerissen · {mb}");  // ↳ Ein Raum, Abriss kostet nichts.
        var ell=empty.WithRoom(o,new(3,2)).WithRoom(new(4,0),new(6,1)).WithoutLine((4,0),(4,2)).WithOpening(new(1,3,true),HouseOpening.Door);  // ↳ Winkelraum aus zwei Rechtecken.
        Check(ell.RoomCount==1&&ell.Cells.Count==18&&ell.Size(0)=="18 m²"&&ell.Problem==""&&ell.HasWall(new(4,2,false))&&ell.Anchor==o,"Winkelraum · "+ell.Problem);  // ↳ Nicht rechteckige Räume nennen ihre Fläche.
        var open=one.Without([new WallKey(0,0,true)]);  // ↳ Ein Stück der Nordwand fehlt.
        Check(open.RoomCount==0&&open.Problem=="Offener Umriss. Schließe die Wände zu einem Raum.","Offener Umriss · "+open.Problem);  // ↳ Bleibt Entwurf.
        var stray=house.WithWall((7,1),(9,1));  // ↳ Zwei Meter Wand ohne Raum.
        Check(stray.Problem=="Offener Umriss. Eine Wand steht allein. Schließe sie an einen Raum an oder reiße sie ab."&&stray.WithoutLine((7,1),(9,1)).Same(house),"Freistehende Wand · "+stray.Problem);  // ↳ Abriss stellt das Haus wieder her.
        var wide=empty.WithRoom(o,new(24,0));var large=empty.WithRoom(o,new(20,19));  // ↳ 25 m lang und 420 m² groß.
        Check(wide.Problem=="Höchstens 24 × 24 m und 400 m² Wohnfläche."&&large.Problem==wide.Problem&&empty.WithRoom(o,new(23,0)).Problem!=wide.Problem,"Größengrenze · "+wide.Problem);  // ↳ 24 m sind noch erlaubt.
        var apart=empty.WithRoom(o,new(1,1)).WithRoom(new(5,0),new(6,1));  // ↳ Zwei Räume mit Abstand.
        Check(apart.RoomCount==2&&apart.Problem=="Alle Räume müssen aneinandergrenzen. Baue ein zusammenhängendes Haus.","Getrennte Räume · "+apart.Problem);  // ↳ Ein Eigenheim ist ein Gebäude.

        // Beläge je Wandseite: Die Küche bekommt Tapete, der Wohnraum auf der anderen Seite derselben Wand und die Fassade bleiben.
        var kitchen=house.WithCovering(house.RoomSides(1),"tapete.salbei");var plain=new WallKey(4,0,false);  // ↳ Alle Innenseiten der Küche.
        Check(kitchen.SideAt(new(plain,true))=="tapete.salbei"&&kitchen.SideAt(new(plain,false))==HouseCatalog.Inner&&  // ↳ Küchenseite und Wohnraumseite der Trennwand.
            kitchen.SideAt(new(new(7,1,false),true))==HouseCatalog.Outer&&kitchen.SideAt(new(new(7,1,false),false))=="tapete.salbei","Küche getrennt von Wohnraum und Fassade");  // ↳ Außen bleibt Putz.
        var kb=kitchen.Bill(house);  // ↳ 11 volle Seiten, eine mit Tür, eine mit Fenster.
        Check(kb.CoverArea==28.4m&&kb.CoverCost==56.8m&&kb.Total==56.8m&&kb.Walls+kb.Doors+kb.Windows+kb.FloorArea+kb.RoofArea==0,$"Küchenwände · {kb}");  // ↳ Fläche ohne Öffnungen.
        var again=kitchen.WithCovering(kitchen.RoomSides(1),"tapete.salbei");  // ↳ Dieselbe Auswahl noch einmal.
        Check(again.Same(kitchen)&&again.Bill(kitchen).Total==0&&!again.Bill(kitchen).Changes,"Gleiche Auswahl kostet nichts");  // ↳ Keine doppelte Abrechnung.
        Check(house.Sides==null&&house.SideAt(new(plain,true))==HouseCatalog.Inner,"Entwurf vor dem Anstrich unverändert");  // ↳ Rücknahme kann zum alten Entwurf zurück.
        var bluer=kitchen.WithCovering(kitchen.RoomSides(1),"tapete.taubenblau");  // ↳ Gleiche Art, anderer Farbton.
        Check(bluer.Bill(kitchen).CoverCost==56.8m&&bluer.Bill(house).CoverCost==56.8m&&bluer.SideAt(new(plain,true))=="tapete.taubenblau","Neuer Farbton wie neuer Belag");  // ↳ Jeder Farbton ist ein eigener Belag.

        // Katalog: jede Art mit einem Preis für alle Farbtöne, eindeutige Kennungen und Namen, Vorgaben aus dem Katalog.
        HouseRange Wall(string id)=>Array.Find(HouseCatalog.CoveringRanges,r=>r.Id==id)!;  // ↳ Wandart nach Kennung.
        int ranges=HouseCatalog.FloorRanges.Length+HouseCatalog.CoveringRanges.Length+HouseCatalog.RoofRanges.Length;  // ↳ Zahl der Arten.
        Check(HouseCatalog.Floors.Length==29&&HouseCatalog.Coverings.Length==49&&HouseCatalog.Roofs.Length==7&&ranges==16,  // ↳ Große Auswahl in Art und Farbton.
            $"Katalog · {HouseCatalog.Floors.Length} Böden, {HouseCatalog.Coverings.Length} Wandbeläge, {HouseCatalog.Roofs.Length} Dächer in {ranges} Arten");  // ↳ Nennt die tatsächlichen Zahlen.
        foreach(var list in new[]{HouseCatalog.Floors,HouseCatalog.Coverings,HouseCatalog.Roofs})  // ↳ Je Liste.
            Check(list.Select(m=>m.Id).Distinct().Count()==list.Length&&list.Select(m=>m.Name).Distinct().Count()==list.Length&&list.All(m=>m.Rgb is >0 and <=0xffffff&&m.Id==m.Range+"."+m.Shade),"Eindeutige Beläge");  // ↳ Kennung, Name und Farbwert je Belag.
        Check(HouseCatalog.Find(HouseCatalog.Floors,HouseCatalog.Floor)!=null&&HouseCatalog.Find(HouseCatalog.Coverings,HouseCatalog.Inner)!.Price==0&&  // ↳ Vorgaben stehen im Katalog.
            HouseCatalog.Find(HouseCatalog.Coverings,HouseCatalog.Outer)!.Price==0&&HouseCatalog.Find(HouseCatalog.Roofs,HouseCatalog.Roof)!=null,"Vorgaben im Katalog");  // ↳ Grundputz im Wandpreis.
        var paper=HouseCatalog.CoveringRanges[HouseCatalog.RangeIndex(HouseCatalog.CoveringRanges,"tapete.salbei")];  // ↳ Art zur Kennung.
        Check(paper.Id=="tapete"&&paper.Shades[HouseCatalog.ShadeIndex(paper,"tapete.salbei")].Name=="Salbei"&&HouseCatalog.Switch(Wall("farbputz"),"tapete.salbei")=="farbputz.salbei"&&  // ↳ Salbei bleibt Salbei.
            HouseCatalog.Switch(Wall("klinker"),HouseCatalog.Outer)=="klinker.rot","Wechsel der Art behält den Farbton");  // ↳ Sand gibt es als Klinker nicht, es gilt der erste Ton.
        var facade=house.WithCovering(house.FacadeSides(),"klinker.rot");var fb=facade.Bill(house);  // ↳ Ganze Fassade in Klinker.
        Check(fb.CoverArea==49.2m&&fb.CoverCost==221.4m&&facade.SideAt(new(plain,true))==HouseCatalog.Inner,$"Klinkerfassade · {fb}");  // ↳ 20 Außenseiten abzüglich Tür und Fenster.
        var tiled=house.WithFloor(house.RoomCells(1),"fliesen.sandstein");var tb=tiled.Bill(house);  // ↳ Fliesen in der Küche.
        Check(tb.FloorArea==9&&tb.FloorCost==63m&&tb.Total==63m&&tiled.FloorAt(new(5,1))=="fliesen.sandstein"&&tiled.FloorAt(new(1,1))==HouseCatalog.Floor,$"Küchenboden · {tb}");  // ↳ Nur die Küche.
        Check(tiled.WithFloor([new Cell(20,20)],"fliesen.sandstein").Same(tiled)&&tiled.WithFloor(house.RoomCells(1),HouseCatalog.Floor).Same(house),"Böden nur in Räumen, Vorgabe ohne Eintrag");  // ↳ Zurück zu Dielen ist wieder das alte Haus.
        Check(ReferenceEquals(house.WithOpening(new(20,20,true),HouseOpening.Door),house)&&ReferenceEquals(house.WithFloor(house.Cells,"gold"),house),"Ungültige Eingaben ändern nichts");  // ↳ Kein neuer Rücknahmeschritt.
        var swapped=house.WithOpening(new(5,0,true),HouseOpening.Door);var sb=swapped.Bill(house);  // ↳ Fenster gegen Tür tauschen.
        Check(sb.Doors==1&&sb.Windows==0&&sb.Total==HouseCatalog.DoorPrice&&swapped.FrontDoor==house.FrontDoor,$"Fenster gegen Tür · {sb}");  // ↳ Die südliche Tür bleibt Haustür.
        Check(house.WithOpening(new(1,3,true),HouseOpening.None).Problem=="Setze eine Haustür in eine Außenwand.","Ohne Haustür");  // ↳ Nur noch die Innentür.
        var slate=house.WithRoof("schiefer.grau");var rb=slate.Bill(house);  // ↳ Neue Deckung für das ganze Dach.
        Check(rb.RoofArea==21&&rb.RoofCost==168m&&rb.Total==168m&&slate.Roof=="schiefer.grau"&&house.WithRoof(HouseCatalog.Roof).Same(house),$"Schieferdach · {rb}");  // ↳ Die Vorgabe wird nicht gespeichert.

        // Speicherform: nur die Eingaben, Räume und Kosten folgen beim Laden daraus.
        var fancy=kitchen.WithFloor(kitchen.RoomCells(1),"fliesen.sandstein").WithRoof("schiefer.grau");  // ↳ Mit Tapete, Fliesen und Schiefer.
        string json=JsonSerializer.Serialize(fancy,Data.Json);var back=JsonSerializer.Deserialize<HousePlan>(json,Data.Json)!;  // ↳ Schreibweise des Spielstands.
        Check(back.Same(fancy)&&back.Problem==""&&back.RoomCount==2&&back.FloorAt(new(5,1))=="fliesen.sandstein"&&back.SideAt(new(plain,true))=="tapete.salbei"&&  // ↳ Gleiches Haus nach dem Lesen.
            json.StartsWith("{\"walls\":[",StringComparison.Ordinal)&&!json.Contains("problem",StringComparison.Ordinal)&&!json.Contains("cells",StringComparison.Ordinal),"Speicherform · "+json);  // ↳ Ohne abgeleitete Werte.
        string[] walls=house.Walls;  // ↳ Gültige Wandliste als Grundlage der Gegenproben.
        var spoiled=new (string Name,HousePlan Plan)[]{  // ↳ Je ein Fehler in sonst gültigen Angaben.
            ("ungeordnete Wände",new HousePlan([..walls.OrderDescending(StringComparer.Ordinal)],house.Doors)),("doppelte Wand",new HousePlan([walls[0],..walls],house.Doors)),  // ↳ Reihenfolge und Eindeutigkeit.
            ("fremde Schreibweise",new HousePlan(["01,0,x"])),("Wand außerhalb des Hofs",new HousePlan(["36,0,x"])),  // ↳ Kurzform und Hofgrenze.
            ("Tür ohne Wand",new HousePlan(walls,["1,3,x","4,1,z","9,9,x"])),("Tür und Fenster im selben Stück",new HousePlan(walls,house.Doors,["1,3,x","5,0,x"])),  // ↳ Öffnungen nur in freien Wänden.
            ("Vorgabeboden gespeichert",new HousePlan(walls,house.Doors,house.Windows,new(){["1,1"]=HouseCatalog.Floor})),  // ↳ Vorgaben stehen nicht im Spielstand.
            ("unbekannter Belag",new HousePlan(walls,house.Doors,house.Windows,null,new(){["4,0,z+"]="gold"})),("Vorgabedach gespeichert",new HousePlan(walls,house.Doors,house.Windows,roof:HouseCatalog.Roof))};  // ↳ Nur bekannte Beläge und Deckungen.
        foreach(var (name,plan) in spoiled)Check(plan.Problem=="Ungültiger Grundriss.",$"Gegenprobe {name} · {plan.Problem}");  // ↳ Jeder Fehler wird erkannt.
        Check(new HousePlan(walls,house.Doors,house.Windows).Same(house)&&new HousePlan(walls,house.Doors,house.Windows).Problem=="","Gültiges Gegenstück");  // ↳ Die Gegenproben prüfen nur die Fehler.
        return $"Räume aus geschlossenen Umrissen, gemeinsame Wand einmal, Raum ohne Tür benannt, Trennwand ohne Kosten abgerissen, Winkelraum mit 18 m², offener Umriss, freistehende Wand, " +  // ↳ Grundrisse.
            $"25 m und 420 m² sowie getrennte Räume abgelehnt · Neubau {Euro.Show(bill.Total)}, Anbau {Euro.Show(wb.Total)}, Küchenwände {Euro.Show(kb.Total)} nur auf der Küchenseite, " +  // ↳ Kosten.
            $"Klinkerfassade {Euro.Show(fb.Total)}, Küchenfliesen {Euro.Show(tb.Total)}, Schieferdach {Euro.Show(rb.Total)}, gleiche Auswahl 0 € · " +  // ↳ Beläge.
            $"Katalog mit {HouseCatalog.Floors.Length} Böden, {HouseCatalog.Coverings.Length} Wandbelägen und {HouseCatalog.Roofs.Length} Dachdeckungen in {ranges} Arten, Farbton bleibt beim Wechsel der Art · {spoiled.Length} ungültige Grundrisse abgelehnt";  // ↳ Katalog und Gegenproben.
    }  // ↳ Ende von Plans

    static string Farm()  // ↳ Bau, Umbau und Abbau auf dem Hof.
    {  // ↳ Beginn von Farm
        var v=Valley.Create(263);v.F.Money=5000;  // ↳ Starthof mit Geld für Bau und Umbau.
        Check(v.OwnHouse==null&&v.QuoteHome(HousePlan.Empty).Reason=="Ziehe zuerst einen Raum auf.","Hof ohne Eigenheim");  // ↳ Neuer Hof ohne Eigenheim.
        var lot=Lot(v);Check(lot!=null,"Kein Bauplatz für zwei Räume");  // ↳ Freie, ebene Lage auf eigenem Land.
        var a=lot!.Value;var plan=TwoRooms(a);var quote=v.QuoteHome(plan);  // ↳ Kostenvoranschlag für das Haus.
        Check(quote.Ok&&quote.Cost==TwoRoomPrice&&quote.Site==v.F.Next,$"Kostenvoranschlag · {quote.Reason} · {quote.Cost}");  // ↳ Betrag wie ohne Hof.
        decimal money=v.F.Money,spent=v.F.Log.Expense.GetValueOrDefault("Hofausbau");int assets=v.Books.Assets.Count,id=v.F.Next;  // ↳ Stand vor dem Bau.
        v.F.Money-=1;var stale=v.BuildHome(plan,quote);  // ↳ Die Kasse ändert sich nach dem Voranschlag.
        Check(!stale.Ok&&stale.Message=="Der Kostenvoranschlag ist nicht mehr aktuell. Prüfe den Entwurf erneut."&&v.OwnHouse==null&&v.F.Money==money-1,"Veralteter Voranschlag · "+stale.Message);  // ↳ Keine Buchung.
        v.F.Money+=1;var built=v.BuildHome(plan,v.QuoteHome(plan));var home=v.OwnHouse;  // ↳ Bau mit frischem Voranschlag.
        Check(built.Ok&&built.Message.StartsWith("Eigenheim gebaut   ·   2 Räume",StringComparison.Ordinal)&&home is {House:{} h}&&h.Same(plan)&&home.Id==id&&v.F.Next==id+1&&  // ↳ Neues Haus mit eigener Nummer.
            v.F.Money==money-TwoRoomPrice&&v.F.Log.Expense.GetValueOrDefault("Hofausbau")==spent+TwoRoomPrice,"Bau · "+built.Message);  // ↳ Genau der Voranschlag im Hofausbau.
        Check(v.Books.Assets.Count==assets+1&&v.Books.Assets[^1] is {Kind:"bau",Name:"Eigenheim",Site:var site,Cost:var cost}&&site==id&&cost==TwoRoomPrice,"Anlagenbuch");  // ↳ Das Haus wird abgeschrieben wie andere Bauten.

        // Wegnetz: Die Räume sind begehbar, Wände und Fenster sperren Kanten, Türen lassen nur gerade Schritte zu.
        var m=v.Map;  // ↳ Wegnetz nach dem Bau.
        Check(m.Free(a.Offset(1,1))&&m.Edge(a,a.Offset(1,1))&&m.Edge(a.Offset(1,3),a.Offset(1,2))&&!m.Edge(a.Offset(2,3),a.Offset(2,2))&&  // ↳ Innen frei, Haustür offen, Wand daneben zu.
            !m.Edge(a.Offset(2,3),a.Offset(1,2))&&!m.Edge(a.Offset(0,3),a.Offset(1,2))&&m.Edge(a.Offset(3,1),a.Offset(4,1))&&!m.Edge(a.Offset(3,0),a.Offset(4,0))&&  // ↳ Schräg nie durch die Türecken.
            !m.Edge(a.Offset(5,-1),a.Offset(5,0))&&!m.Edge(a.Offset(3,2),a.Offset(4,1)),"Wände, Türen und Fenster im Wegnetz");  // ↳ Das Fenster ist kein Durchgang.
        var road=m.Find(v.Home.Door,a.Offset(5,1));  // ↳ Weg vom Landhaus in die Küche.
        Check(road!=null&&road.Contains(a.Offset(1,2))&&road.Contains(a.Offset(3,1))&&road.Contains(a.Offset(4,1)),"Weg durch Haustür und Innentür");  // ↳ Nur durch die Türen.
        var walk=v.Order("walk",a.Offset(5,1));var kitchen=plan.WithCovering(plan.RoomSides(1),"tapete.salbei");  // ↳ Die Figur geht in die Küche.
        Check(v.QuoteHome(kitchen).Reason=="Schließe zuerst die laufenden Arbeiten ab.","Umbau während eines Auftrags");  // ↳ Wie bei jedem Bauauftrag.
        Work(v,walk);Check(v.Player.At==a.Offset(5,1),$"Gang in die Küche · {v.Player.At}");  // ↳ Ankunft im gewählten Raum, nicht vor der Tür.

        // Umbau: Nur die Küchenwände kosten, derselbe Entwurf bucht kein zweites Mal.
        money=v.F.Money;var paint=v.QuoteHome(kitchen);  // ↳ Voranschlag für die Tapete.
        Check(paint.Ok&&paint.Cost==56.8m&&paint.Site==id,$"Umbau · {paint.Reason} · {paint.Cost}");  // ↳ Nur die Küchenseiten.
        var painted=v.BuildHome(kitchen,paint);  // ↳ Bestätigt den Umbau.
        Check(painted.Ok&&painted.Message.StartsWith("Umbau fertig   ·   2 Räume",StringComparison.Ordinal)&&v.F.Money==money-56.8m&&v.OwnHouse is {Id:var same,House:{} k}&&same==id&&k.Same(kitchen),"Umbau · "+painted.Message);  // ↳ Gleiche Nummer.
        Check(v.QuoteHome(kitchen).Reason=="Der Entwurf entspricht dem gebauten Haus."&&!v.BuildHome(kitchen,v.QuoteHome(kitchen)).Ok&&v.F.Money==money-56.8m,"Gleicher Entwurf bucht nichts");  // ↳ Keine doppelte Abrechnung.
        Check(v.QuoteHome(HousePlan.Empty).Reason=="Zum Abreißen das Haus anklicken und Abbauen wählen.","Leerer Entwurf beim Umbau");  // ↳ Abriss nur über das Hausfenster.
        v=Reload(v);  // ↳ Speichert und lädt den Hof mit Eigenheim.
        Check(v.OwnHouse is {House:{} loaded}&&loaded.Same(kitchen)&&!v.Map.Edge(a.Offset(2,3),a.Offset(2,2))&&v.Map.Edge(a.Offset(1,3),a.Offset(1,2))&&v.Player.At==a.Offset(5,1),"Nach dem Laden");  // ↳ Wände wirken auch nach dem Laden.
        Check(JsonSerializer.Serialize(v.OwnHouse,Data.Json).Contains("\"house\":{\"walls\":[",StringComparison.Ordinal),"Grundriss im Spielstand");  // ↳ Nur das Eigenheim trägt einen Grundriss.

        // Ungültige Spielstände: zweites Eigenheim, Grundriss ohne Haustür, verschobener Anker, Drehung, fehlender oder fremder Grundriss.
        Cell? second=null;  // ↳ Eine zweite baufähige Lage ohne Überschneidung mit dem ersten Haus.
        foreach(var b in from x in Enumerable.Range(-Cell.Half,2*Cell.Half) from z in Enumerable.Range(-Cell.Half,2*Cell.Half) select new Cell(x,z))  // ↳ Durchsucht das Hofraster.
            if((Math.Abs(b.X-a.X)>8||Math.Abs(b.Z-a.Z)>4)&&v.QuoteHome(TwoRooms(b)).Ok){second=b;break;}  // ↳ Baufähig und vom ersten Haus getrennt.
        Check(second!=null,"Zweite Lage für die Gegenprobe");var other=second!.Value;  // ↳ Die Gegenprobe soll nur an der Zahl der Eigenheime scheitern.
        int refused=0;  // ↳ Zählt abgelehnte Spielstände.
        foreach(var (name,rule,spoil) in new (string,string,Action<Valley>)[]{  // ↳ Je ein falscher Spielstand mit der erwarteten Regel.
            ("zweites Eigenheim","Eigenheim",x=>x.S.Sites.Add(x.OwnHouse! with{Id=x.F.Next++,At=TwoRooms(other).Anchor,House=TwoRooms(other)})),  // ↳ Höchstens ein Eigenheim.
            ("Grundriss ohne Haustür","Bauobjekt",x=>Swap(x,s=>s with{House=kitchen.WithOpening(new(a.X+1,a.Z+3,true),HouseOpening.None)})),  // ↳ Nur bewohnbare Grundrisse.
            ("verschobener Anker","Bauobjekt",x=>Swap(x,s=>s with{At=s.At.Offset(1,0)})),("gedrehtes Eigenheim","Bauobjekt",x=>Swap(x,s=>s with{Dir=1})),  // ↳ Anker und Ausrichtung.
            ("Eigenheim ohne Grundriss","Bauobjekt",x=>Swap(x,s=>s with{House=null})),  // ↳ Die Bauart verlangt den Grundriss.
            ("Grundriss am Landhaus","Ortskern oder Starthof",x=>{int i=x.S.Sites.FindIndex(s=>s.Kind=="hut");x.S.Sites[i]=x.S.Sites[i] with{House=kitchen};})}){  // ↳ Das Landhaus bleibt wie beim Start, auch ohne fremden Grundriss.
            var copy=FarmFixtures.Reload(v);spoil(copy);string message="";  // ↳ Eine unabhängige, verdorbene Kopie.
            try{ValleyStore.Decode(ValleyStore.Encode(copy));}catch(InvalidDataException e){message=e.Message;}  // ↳ Speichern oder Laden muss ablehnen.
            Check(message.Contains($"({rule})",StringComparison.Ordinal),$"Gegenprobe {name} · {message}");refused++;  // ↳ Mit der erwarteten Regel.
        }  // ↳ Ende der Gegenproben

        // Trennwand abreißen: Die Räume verbinden sich ohne Kosten, die Kante ist wieder frei.
        money=v.F.Money;var hall=kitchen.WithoutLine((a.X+4,a.Z),(a.X+4,a.Z+3));var open=v.QuoteHome(hall);  // ↳ Voranschlag für den Abriss.
        Check(open.Ok&&open.Cost==0&&open.Bill.Removed==3,$"Trennwand abreißen · {open.Reason}");  // ↳ Abriss kostet nichts.
        var merged=v.BuildHome(hall,open);  // ↳ Führt den Abriss aus.
        Check(merged.Ok&&merged.Message=="Umbau fertig   ·   1 Raum"&&v.F.Money==money&&v.Map.Edge(a.Offset(3,0),a.Offset(4,0))&&v.OwnHouse!.House!.RoomCount==1,"Zusammengelegt · "+merged.Message);  // ↳ Ein großer Raum.

        // Zugänge in beide Richtungen: Vor der Haustür und im Haus steht nichts, das Haus steht vor keinem Zugang.
        var atDoor=v.Build("stand",v.OwnHouse!.Door);var inside=v.Build("stand",a.Offset(1,1));  // ↳ Hofstand vor der Tür und im Wohnraum.
        Check(!atDoor.Ok&&!inside.Ok&&inside.Message.Contains("Eigenheim",StringComparison.Ordinal)&&v.F.Money==money,$"Bauten am Eigenheim · {atDoor.Message} · {inside.Message}");  // ↳ Keine Buchung.
        var gone=v.Dismantle(id);  // ↳ Abbau über das Hausfenster.
        Check(gone.Ok&&v.OwnHouse==null&&v.F.Money==money&&v.Map.Edge(a.Offset(2,3),a.Offset(2,2)),"Abbau · "+gone.Message);  // ↳ Kein Erlös, die Kanten sind wieder frei.
        Check(v.Build("stand",a).Ok,"Hofstand auf dem früheren Bauplatz");  // ↳ Der Hofstand hat seinen Zugang im Süden.
        var stand=v.S.Sites[^1];var porch=HousePlan.Empty.WithRoom(stand.Door,stand.Door).WithOpening(new(stand.Door.X,stand.Door.Z+1,true),HouseOpening.Door);  // ↳ Ein Raum auf dem Zugang.
        Check(v.QuoteHome(porch).Reason=="Eingang freihalten. Das Haus steht vor einem Zugang.","Haus vor fremdem Zugang · "+v.QuoteHome(porch).Reason);  // ↳ Zugänge anderer Bauten bleiben frei.
        return $"Bau für {Euro.Show(TwoRoomPrice)} im Hofausbau und Anlagenbuch, veralteter Voranschlag ohne Buchung, Wände und Fenster sperren Kanten, Türen nur gerade, " +  // ↳ Bau und Wegnetz.
            $"Gang durch Haus- und Innentür in die Küche, Umbau der Küchenwände {Euro.Show(paint.Cost)}, gleicher Entwurf ohne Buchung, Laden, {refused} ungültige Spielstände abgelehnt, " +  // ↳ Umbau und Spielstand.
            "Trennwand ohne Kosten abgerissen, Zugänge in beide Richtungen frei, Abbau ohne Erlös";  // ↳ Abriss und Zugänge.
    }  // ↳ Ende von Farm
    static void Swap(Valley x,Func<Site,Site> change)  // ↳ Ersetzt das Eigenheim im Spielstand einer Kopie.
    {  // ↳ Beginn von Swap
        int i=x.S.Sites.FindIndex(s=>s.Kind==Valley.HouseKind);x.S.Sites[i]=change(x.S.Sites[i]);  // ↳ Gleiche Stelle in der Liste.
    }  // ↳ Ende von Swap
}  // ↳ Ende von HouseTests
