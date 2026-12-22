using Bloom;  // ↳ Nutzt Ergebnisse, Katalog und Spielstände des Kerns.
namespace Tal;  // ↳ Ordnet die Probe dem Tal zu.

// BP-035.56 · Lauch und Pastinake als Wintergemüse. Lauch (FL-113, Allium ampeloprasum) gehört wie Zwiebel, Knoblauch
// und Schnittlauch zu den Amaryllisgewächsen, die Pastinake (FL-144, Pastinaca sativa) wie Möhre und Sellerie zu den
// Doldenblütlern. Beide sind kühle Kulturen für Herbst und Winter. Die Probe spielt Namen, Belege, Suche, Saatgut,
// Frost und Jahreszeit, Fruchtfolge, Abnehmer, Fragen am Beet, ältere Spielstände und die Regale über die gewöhnlichen
// Wege des Kerns. Anbau, Ernte und Verkauf jeder Beetkultur spielt BotanyTests.
public static class WinterVegTests  // ↳ Bündelt die Proben für Lauch und Pastinake.
{  // ↳ Beginn von WinterVegTests
    const string Leek="leek",Parsnip="parsnip";  // ↳ Die beiden neuen Beetkulturen.
    static readonly string[] Keys=[Leek,Parsnip];  // ↳ Beide Frischwaren, keine hat ein Glas.
    static void Check(bool ok,string detail){if(!ok)throw new InvalidOperationException("Wintergemüse · "+detail);}  // ↳ Bricht mit der Kennung dieser Probe ab.
    static void Done(Valley v)  // ↳ Wartet, bis niemand mehr arbeitet oder unterwegs ist.
    {  // ↳ Beginn von Done
        for(int i=0;v.Busy||v.Player.Next!=null||v.Helper.Next!=null;i++){Check(i<4000,"Arbeit endet nicht");v.Advance(.25);}  // ↳ Lässt die Zeit in kleinen Schritten laufen.
    }  // ↳ Ende von Done
    static void Work(Valley v,Result r){Check(r.Ok,r.Message);Done(v);}  // ↳ Verlangt einen angenommenen Auftrag und wartet auf sein Ende.
    static Valley Reload(Valley v)=>FarmFixtures.CheckedReload(v,Check);  // ↳ Vergleicht die Speicherbytes nach dem Laden.
    static Tile Plant(Valley v,Cell where,string key)  // ↳ Hackt, kauft Saat und sät über die Befehle des Spiels.
    {  // ↳ Beginn von Plant
        if(v.At(where)==null)Work(v,v.Order("hoe",where));  // ↳ Legt das Beet an, falls dort noch keins liegt.
        Work(v,v.Buy(key,Planting.For(Valley.Content.Goods[key],0).Portions));  // ↳ Kauft genau die Portionen für ein Beet.
        Work(v,v.Order("sow",where,key));  // ↳ Sät die Kultur.
        return v.F.Find(v.At(where)!.Id)!;  // ↳ Liefert das besäte Beet.
    }  // ↳ Ende von Plant

    // Die Arten im Pflanzenbuch mit eigenem Beleg, die Suche nach Handelsnamen und das Saatgut im Fachmarkt.
    static string Names()  // ↳ Prüft Botanik, Belege, Suche und Saatgut.
    {  // ↳ Beginn von Names
        var a=Valley.Atlas;var leek=a.Names["FL-113"];var parsnip=a.Names["FL-144"];  // ↳ Die Pflanzennamen der beiden Kulturen.
        Check(leek.Name=="Lauch"&&leek.Rank=="Art"&&leek.Taxon.Latin=="Allium ampeloprasum"&&leek.Evidence=="auftrag,obi2191116308901","Art Allium ampeloprasum");  // ↳ Der Auftrag bleibt, das Saatgut des Handels belegt die Art.
        Check(parsnip.Name=="Pastinake"&&parsnip.Rank=="Art"&&parsnip.Taxon.Latin=="Pastinaca sativa"&&parsnip.Evidence=="auftrag,obi2191116311109","Art Pastinaca sativa");  // ↳ Ebenso bei der Pastinake.
        Check(a.ByName["FL-113"].Key==Leek&&a.ByName["FL-144"].Key==Parsnip&&Keys.All(k=>a.Profiles[k].Climate=="kühl"),"Beetkulturen");  // ↳ Beide Kulturen hängen an ihrem Pflanzennamen und sind kühl.
        Check(a.Profiles[Leek].Use=="Stange"&&a.Profiles[Parsnip].Use=="Wurzel"&&a.Profiles[Parsnip].Root==a.Profiles["carrot"].Root,"Nutzung und Wurzel");  // ↳ Die Pastinake wurzelt so tief wie die Möhre.
        bool Hit(string term,string id)=>Valley.Library.Search(term,"flora").Any(x=>x.Id==id);  // ↳ Die Suche im Pflanzenbuch.
        Check(Hit("Lauch","FL-113")&&Hit("Porree","FL-113")&&Hit("Allium ampeloprasum","FL-113")&&Hit("Pastinake","FL-144")&&Hit("Pastinaca sativa","FL-144"),"Suche nach Handelsnamen");  // ↳ Auch Porree führt zum Lauch.
        string? Seed(string id)=>Valley.Library.Cards[id].Links.Where(a.ByName.ContainsKey).Select(l=>a.ByName[l].Key).SingleOrDefault();  // ↳ Grundkultur, zu der eine Sorte führt.
        Check(Seed("sort.blaugruenerwinter")==Leek&&Seed("sort.halblangeweisse")==Parsnip,"Sorten zur Grundsaat");  // ↳ Blaugrüner Winter und Halblange Weiße führen zum Saatgut.
        Check(Keys.All(k=>Valley.RangeGoods[k].Kind==SupplyKind.Saatgut&&Valley.RangeGoods["bulk."+k].Kind==SupplyKind.Großpackungen&&Valley.Content.Goods[k].Seed<=8),"Saatgut im Fachmarkt");  // ↳ Einzelportion und Sechserpackung stehen im Sortiment.
        return "Lauch und Pastinake als Arten mit Saatgutbeleg, Suche nach Porree, Blaugrüner Winter und Halblange Weiße mit Grundsaat";  // ↳ Teilergebnis für die Meldung.
    }  // ↳ Ende von Names

    // Kühle Kulturen: frostfest wie Grünkohl, Saison im Herbst und Winter, ohne Kälte im Freiland.
    static string Climate()  // ↳ Prüft Frost, Jahreszeit und Kälte.
    {  // ↳ Beginn von Climate
        var a=Valley.Atlas;  // ↳ Die Anbauprofile.
        foreach(string k in Keys){  // ↳ Beide Kulturen.
            var p=a.Profiles[k];var range=PlantRange.For(p);var kale=PlantRange.For(a.Profiles["kale"]);  // ↳ Grünkohl ist das Vorbild unter den Winterkulturen.
            Check((range.Low,range.High,range.Flowers)==(kale.Low,kale.High,false)&&range.Low<0,"Temperaturbereich "+k);  // ↳ Wächst schon bei leichtem Frost weiter und blüht nicht vor der Ernte.
            Check(Valley.FrostLimit(k)==Valley.FrostLimit("kale")&&Valley.FrostLimit(k)<Valley.FrostLimit("aubergine"),"Frostgrenze "+k);  // ↳ Verträgt mehr Frost als die Aubergine.
            Check(Enumerable.Range(0,4).All(s=>p.Best(s)==a.Profiles["kale"].Best(s))&&Valley.Content.Goods[k].Season.SequenceEqual(Valley.Content.Goods["kale"].Season),"Herbst und Winter "+k);  // ↳ Aussaat im Frühling oder Herbst, Saison im Herbst und Winter wie Grünkohl.
        }  // ↳ Ende der Schleife über die Kulturen
        var v=Valley.Create(61);v.F.Money=300;  // ↳ Genug Geld für drei Beete.
        var leek=Plant(v,new(0,0),Leek);var parsnip=Plant(v,new(0,3),Parsnip);var tender=Plant(v,new(3,0),"aubergine");  // ↳ Zwei Winterkulturen und zum Vergleich eine Aubergine im Freiland.
        v.F.Calendar=3*v.F.Options.Length;  // ↳ Springt in den Winter.
        Check(v.F.Season==3&&!v.Outlook(leek,Leek,0).Cold&&!v.Outlook(parsnip,Parsnip,0).Cold&&v.Outlook(tender,"aubergine",0).Cold,"Keine Kälte im Winter");  // ↳ Im Freiland friert nur die Aubergine.
        return $"Temperatur {PlantRange.For(a.Profiles[Leek]).Low} bis {PlantRange.For(a.Profiles[Leek]).High} °C und Frostgrenze {Valley.FrostLimit(Leek)} °C wie Grünkohl, Herbst- und Winterkultur, keine Kälte im Winter";  // ↳ Teilergebnis für die Meldung.
    }  // ↳ Ende von Climate

    // Lauch folgt nicht auf Zwiebelgewächse, die Pastinake nicht auf Doldenblütler, beide wechseln sich ab.
    static string Rotation()  // ↳ Prüft die Fruchtfolge.
    {  // ↳ Beginn von Rotation
        var g=Valley.Create(61).Game;  // ↳ Die Anbauregeln des Kerns.
        bool After(string last,string crop)=>g.Rotation(new Tile{Last=last},crop);  // ↳ Fruchtwechsel nach einer Vorkultur.
        Check(Valley.Content.Goods[Leek].Family=="Amaryllisgewächse"&&Valley.Content.Goods[Parsnip].Family=="Doldenblütler","Familien");  // ↳ Familien wie Zwiebel und Möhre.
        Check(!After("onion",Leek)&&!After("garlic",Leek)&&!After("chive",Leek)&&!After(Leek,"onion"),"Kein Fruchtwechsel unter Amaryllisgewächsen");  // ↳ Dieselbe Familie bringt keinen Bonus.
        Check(!After("carrot",Parsnip)&&!After("celery",Parsnip)&&!After("parsley",Parsnip)&&!After(Parsnip,"fennel"),"Kein Fruchtwechsel unter Doldenblütlern");  // ↳ Ebenso bei der Pastinake.
        Check(After(Leek,Parsnip)&&After(Parsnip,Leek)&&After("kale",Leek)&&After("pea",Parsnip),"Fruchtwechsel mit anderen Familien");  // ↳ Lauch und Pastinake wechseln sich ab.
        return "kein Fruchtwechsel nach Zwiebel, Knoblauch, Schnittlauch, Möhre, Sellerie oder Petersilie";  // ↳ Teilergebnis für die Meldung.
    }  // ↳ Ende von Rotation

    // Abnehmer, Dorfschau, Haltbarkeit, Karten und Rohkost. Keine der beiden Kulturen hat ein Glas.
    static string Trade()  // ↳ Prüft Abnehmer und Vorrat.
    {  // ↳ Beginn von Trade
        var book=Valley.Content;  // ↳ Der Warenkatalog.
        Check(Keys.All(k=>book.Buyers["inn"].Wants.Contains(k)&&book.Buyers.Values.Count(b=>b.Wants.Contains(k))==1),"Abnehmer");  // ↳ Das Gasthaus nimmt beide Wintergemüse.
        Check(Valley.ShelfLife(Leek)==14&&Valley.ShelfLife(Parsnip)==21&&Keys.All(k=>!book.Goods.Values.Any(g=>g.Input==k)),"Haltbarkeit ohne Glas");  // ↳ Die Pastinake lagert länger als der Lauch.
        Check(ShowBook.ClassOf(Leek)?.Key=="blatt"&&ShowBook.ClassOf(Parsnip)?.Key=="wurzel","Dorfschau");  // ↳ Lauch beim Blattgemüse, Pastinake bei den Wurzeln.
        Check(Keys.All(k=>Valley.Library.Cards.ContainsKey("saat."+k)&&Valley.Library.Cards.ContainsKey("ware."+k)),"Karten");  // ↳ Saat und Ware stehen im Hofatlas.
        var v=Valley.Create(61);  // ↳ Ein Hof ohne Vorrat.
        FarmFixtures.Stock(v,Leek,2);FarmFixtures.Stock(v,Parsnip,2);  // ↳ Je zwei Stück im Vorrat.
        Check(v.Snack()==null,"Keine Rohkost");  // ↳ Niemand isst rohen Lauch oder rohe Pastinake als Pause.
        return "Gasthaus als Abnehmer, Dorfschau und Haltbarkeit, keine Rohkost";  // ↳ Teilergebnis für die Meldung.
    }  // ↳ Ende von Trade

    // Freie Fragen am Beet unterscheiden Lauch, Schnittlauch, Knoblauch und Lauchzwiebel.
    static string Consult()  // ↳ Prüft die Beetberatung.
    {  // ↳ Beginn von Consult
        var v=Valley.Create(61);v.F.Money=300;  // ↳ Ein Hof mit Geld für vier Beete.
        var leek=v.ConsultBed(Plant(v,new(0,0),Leek).Id)!;  // ↳ Beratung am Lauchbeet.
        Check(leek.Interpret("Braucht der Porree Wasser?")==BedTopic.Water&&leek.Interpret("Ist der Lauch reif?")==BedTopic.Harvest&&  // ↳ Porree und Lauch meinen dieses Beet.
            leek.Interpret("Braucht der Schnittlauch Wasser?")==BedTopic.OtherCrop&&leek.Interpret("Ist der Knoblauch reif?")==BedTopic.OtherCrop,"Fragen am Lauchbeet");  // ↳ Schnittlauch und Knoblauch gehören in andere Beete.
        var chive=v.ConsultBed(Plant(v,new(0,3),"chive").Id)!;  // ↳ Beratung am Schnittlauchbeet.
        Check(chive.Interpret("Braucht der Schnittlauch Wasser?")==BedTopic.Water&&chive.Interpret("Ist der Lauch reif?")==BedTopic.OtherCrop,"Fragen am Schnittlauchbeet");  // ↳ Der längere Name geht vor.
        var onion=v.ConsultBed(Plant(v,new(3,0),"onion").Id)!;  // ↳ Beratung am Zwiebelbeet.
        Check(onion.Interpret("Braucht die Lauchzwiebel Wasser?")==BedTopic.Water&&onion.Interpret("Ist der Porree reif?")==BedTopic.OtherCrop,"Fragen am Zwiebelbeet");  // ↳ Lauchzwiebeln bleiben Zwiebeln.
        var parsnip=v.ConsultBed(Plant(v,new(3,3),Parsnip).Id)!;  // ↳ Beratung am Pastinakenbeet.
        Check(parsnip.Interpret("Ist die Pastinake reif?")==BedTopic.Harvest&&parsnip.Interpret("Braucht die Karotte Wasser?")==BedTopic.OtherCrop,"Fragen am Pastinakenbeet");  // ↳ Die Karotte gehört in ein anderes Beet.
        return "Fragen am Beet nach Porree, Lauch, Schnittlauch, Knoblauch, Lauchzwiebel und Pastinake";  // ↳ Teilergebnis für die Meldung.
    }  // ↳ Ende von Consult

    // Ältere Spielstände erhalten leere Einträge und ab dem nächsten Tag Preise.
    static string Saves()  // ↳ Prüft Spielstände aus 0.2.0.15 und 1.0.0.0.
    {  // ↳ Beginn von Saves
        string[] files=["Hof0215.bloomtal","Weitental-1-Markt.bloomtal"];  // ↳ Ein früher Hof und ein Hof aus dem ersten Release.
        foreach(string file in files){  // ↳ Beide Spielstände.
            var old=ValleyStore.Decode(File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory,"Fixtures",file)));  // ↳ Lädt den gespeicherten Hof.
            Check(Keys.All(k=>old.F.Seeds[k]==0),"Saatvorrat in "+file);  // ↳ Noch keine Saat im Vorrat.
            Check(Keys.All(k=>old.F.Market[k].History.Count==0&&old.F.Bag[k].Sum()==0&&old.F.House[k].Sum()==0)&&!old.S.Lots.Any(l=>Keys.Contains(l.K)),"Leere Einträge in "+file);  // ↳ Nichts erscheint aus dem Nichts.
            old=Reload(old);Done(old);  // ↳ Speichert den angehobenen Hof und wartet auf laufende Arbeit.
            Check(old.Finish().Ok,"Tagesabschluss in "+file);  // ↳ Schließt den Tag ab.
            old=Reload(old);  // ↳ Lädt den Hof erneut.
            Check(Keys.All(k=>old.F.Market[k].History.Count==1),"Erster Preis in "+file);  // ↳ Ab dem ersten Abend gibt es einen Preis.
        }  // ↳ Ende der Schleife über die Spielstände
        return $"{files.Length} ältere Spielstände";  // ↳ Teilergebnis für die Meldung.
    }  // ↳ Ende von Saves

    // Saat und Sechserpackungen stehen in jeder Drehung des Dorfs hinter der alten Halle.
    static string Shelves()  // ↳ Prüft die Regalplätze im Fachmarkt.
    {  // ↳ Beginn von Shelves
        string[] packs=[Leek,"bulk."+Leek,Parsnip,"bulk."+Parsnip,"aubergine","bulk.aubergine"];  // ↳ Die neuen Packungen und zum Vergleich die der Aubergine.
        for(int turn=0;turn<4;turn++){  // ↳ Alle vier Drehungen des Dorfs.
            var hall=new MarketHall(turn);  // ↳ Die Halle in dieser Drehung.
            var bays=packs.Select(hall.Bay).ToArray();  // ↳ Die festen Regalplätze.
            Check(bays.Select(b=>b.Shelf).Distinct().Count()==packs.Length&&bays.All(b=>hall.Indoors(b.Shelf)&&hall.Local(b.Shelf).Z< -56),"Regalplätze in Drehung "+turn);  // ↳ Eigene Plätze im neuen Hallenteil.
        }  // ↳ Ende der Schleife über die Drehungen
        return "4 Regalplätze in 4 Drehungen";  // ↳ Teilergebnis für die Meldung.
    }  // ↳ Ende von Shelves

    public static void Run()  // ↳ Führt alle Proben aus und meldet das Ergebnis.
    {  // ↳ Beginn von Run
        string[] parts=[Names(),Climate(),Rotation(),Trade(),Consult(),Saves(),Shelves()];  // ↳ Alle Teilproben nacheinander.
        Console.WriteLine("OK LAUCH UND PASTINAKE · "+string.Join(" · ",parts));  // ↳ Meldet das Ergebnis.
    }  // ↳ Ende von Run
}  // ↳ Ende von WinterVegTests
