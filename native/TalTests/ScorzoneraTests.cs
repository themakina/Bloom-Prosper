using Bloom;  // ↳ Nutzt Ergebnisse, Katalog und Spielstände des Kerns.
namespace Tal;  // ↳ Ordnet die Probe dem Tal zu.

// BP-035.57 · Schwarzwurzel und Radicchio für Herbst und Winter. Die Schwarzwurzel (FL-178, Scorzonera hispanica) und
// der Radicchio (FL-282, Kulturform von Cichorium intybus) gehören wie Salat und Sonnenblume zu den Korbblütlern. Beide
// sind kühle Kulturen für Herbst und Winter. Die Probe spielt Namen, Suche, Saatgut, Frost und Jahreszeit, Fruchtfolge,
// Abnehmer, Fragen am Beet, ältere Spielstände und die Regale über die gewöhnlichen Wege des Kerns. Anbau, Ernte und
// Verkauf jeder Beetkultur spielt BotanyTests.
public static class ScorzoneraTests  // ↳ Bündelt die Proben für Schwarzwurzel und Radicchio.
{  // ↳ Beginn von ScorzoneraTests
    const string Root="scorzonera",Head="radicchio";  // ↳ Die beiden neuen Beetkulturen.
    static readonly string[] Keys=[Root,Head];  // ↳ Beide Frischwaren, keine hat ein Glas.
    static void Check(bool ok,string detail){if(!ok)throw new InvalidOperationException("Schwarzwurzel und Radicchio · "+detail);}  // ↳ Bricht mit der Kennung dieser Probe ab.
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

    // Die Pflanzennamen mit eigenem Beleg, die Suche und das Saatgut im Fachmarkt.
    static string Names()  // ↳ Prüft Botanik, Suche und Saatgut.
    {  // ↳ Beginn von Names
        var a=Valley.Atlas;var root=a.Names["FL-178"];var head=a.Names["FL-282"];  // ↳ Die Pflanzennamen der beiden Kulturen.
        Check(root.Name=="Schwarzwurzel"&&root.Rank=="Art"&&root.Taxon.Latin=="Scorzonera hispanica"&&root.Evidence!="auftrag","Art Scorzonera hispanica");  // ↳ Eine Art mit eigenem Beleg.
        Check(head.Name=="Radicchio"&&head.Rank=="Kulturform"&&head.Taxon.Latin=="Cichorium intybus"&&head.Evidence!="auftrag","Kulturform von Cichorium intybus");  // ↳ Radicchio ist eine Kulturform der Wegwarte.
        Check(a.ByName["FL-178"].Key==Root&&a.ByName["FL-282"].Key==Head&&Keys.All(k=>a.Profiles[k].Climate=="kühl"),"Beetkulturen");  // ↳ Beide Kulturen hängen an ihrem Pflanzennamen und sind kühl.
        Check(a.Profiles[Root].Use=="Wurzel"&&a.Profiles[Head].Use=="Blatt"&&a.Profiles[Root].Root==a.Profiles["carrot"].Root,"Nutzung und Wurzel");  // ↳ Die Schwarzwurzel wurzelt so tief wie die Möhre.
        bool Hit(string term,string id)=>Valley.Library.Search(term,"flora").Any(x=>x.Id==id);  // ↳ Die Suche im Pflanzenbuch.
        Check(Hit("Schwarzwurzel","FL-178")&&Hit("Scorzonera hispanica","FL-178")&&Hit("Radicchio","FL-282"),"Suche");  // ↳ Deutsche und lateinische Namen führen zur Kultur.
        string? Seed(string id)=>Valley.Library.Cards[id].Links.Where(a.ByName.ContainsKey).Select(l=>a.ByName[l].Key).SingleOrDefault();  // ↳ Grundkultur, zu der eine Sorte führt.
        Check(Seed("sort.einjaehrigeriesen")==Root&&Seed("sort.ditreviso")==Head,"Sorten zur Grundsaat");  // ↳ Einjährige Riesen und Di Treviso führen zum Saatgut.
        Check(Keys.All(k=>Valley.RangeGoods[k].Kind==SupplyKind.Saatgut&&Valley.RangeGoods["bulk."+k].Kind==SupplyKind.Großpackungen&&Valley.Content.Goods[k].Seed<=8),"Saatgut im Fachmarkt");  // ↳ Einzelportion und Sechserpackung stehen im Sortiment.
        return "Schwarzwurzel als Art und Radicchio als Kulturform mit eigener Saat, Einjährige Riesen und Di Treviso mit Grundsaat";  // ↳ Teilergebnis für die Meldung.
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
        var root=Plant(v,new(0,0),Root);var head=Plant(v,new(0,3),Head);var tender=Plant(v,new(3,0),"aubergine");  // ↳ Zwei Winterkulturen und zum Vergleich eine Aubergine im Freiland.
        v.F.Calendar=3*v.F.Options.Length;  // ↳ Springt in den Winter.
        Check(v.F.Season==3&&!v.Outlook(root,Root,0).Cold&&!v.Outlook(head,Head,0).Cold&&v.Outlook(tender,"aubergine",0).Cold,"Keine Kälte im Winter");  // ↳ Im Freiland friert nur die Aubergine.
        return $"Frostgrenze {Valley.FrostLimit(Root)} °C wie Grünkohl, Herbst- und Winterkultur, keine Kälte im Winter";  // ↳ Teilergebnis für die Meldung.
    }  // ↳ Ende von Climate

    // Korbblütler folgen nicht aufeinander, nach anderen Familien gibt es den Fruchtwechsel.
    static string Rotation()  // ↳ Prüft die Fruchtfolge.
    {  // ↳ Beginn von Rotation
        var g=Valley.Create(61).Game;  // ↳ Die Anbauregeln des Kerns.
        bool After(string last,string crop)=>g.Rotation(new Tile{Last=last},crop);  // ↳ Fruchtwechsel nach einer Vorkultur.
        Check(Keys.All(k=>Valley.Content.Goods[k].Family=="Korbblütler"&&Valley.Content.Goods[k].Family==Valley.Content.Goods["lettuce"].Family),"Familie");  // ↳ Dieselbe Familie wie Salat und Sonnenblume.
        Check(!After("lettuce",Root)&&!After("sunflower",Head)&&!After(Root,Head)&&!After(Head,"lettuce"),"Kein Fruchtwechsel unter Korbblütlern");  // ↳ Dieselbe Familie bringt keinen Bonus.
        Check(After("parsnip",Root)&&After("leek",Head)&&After(Root,"kale")&&After(Head,"pea"),"Fruchtwechsel mit anderen Familien");  // ↳ Andere Familien wechseln sich ab.
        return "kein Fruchtwechsel nach Salat, Sonnenblume oder untereinander";  // ↳ Teilergebnis für die Meldung.
    }  // ↳ Ende von Rotation

    // Abnehmer, Dorfschau, Haltbarkeit, Karten und Rohkost. Keine der beiden Kulturen hat ein Glas.
    static string Trade()  // ↳ Prüft Abnehmer und Vorrat.
    {  // ↳ Beginn von Trade
        var book=Valley.Content;  // ↳ Der Warenkatalog.
        Check(book.Buyers["inn"].Wants.Contains(Root)&&book.Buyers["cafe"].Wants.Contains(Head)&&Keys.All(k=>book.Buyers.Values.Count(b=>b.Wants.Contains(k))==1),"Abnehmer");  // ↳ Das Gasthaus nimmt die Schwarzwurzel, das Café den Radicchio.
        Check(Valley.ShelfLife(Root)==14&&Valley.ShelfLife(Head)==10&&Keys.All(k=>!book.Goods.Values.Any(g=>g.Input==k)),"Haltbarkeit ohne Glas");  // ↳ Die Wurzel hält länger als der Kopf.
        Check(ShowBook.ClassOf(Root)?.Key=="wurzel"&&ShowBook.ClassOf(Head)?.Key=="blatt","Dorfschau");  // ↳ Schwarzwurzel bei den Wurzeln, Radicchio beim Blattgemüse.
        Check(Keys.All(k=>Valley.Library.Cards.ContainsKey("saat."+k)&&Valley.Library.Cards.ContainsKey("ware."+k)),"Karten");  // ↳ Saat und Ware stehen im Hofatlas.
        var v=Valley.Create(61);  // ↳ Ein Hof ohne Vorrat.
        FarmFixtures.Stock(v,Root,2);FarmFixtures.Stock(v,Head,2);  // ↳ Je zwei Stück im Vorrat.
        Check(v.Snack()==null,"Keine Rohkost");  // ↳ Niemand isst rohe Schwarzwurzel oder bitteren Radicchio als Pause.
        return "Gasthaus und Café als Abnehmer, Dorfschau und Haltbarkeit, keine Rohkost";  // ↳ Teilergebnis für die Meldung.
    }  // ↳ Ende von Trade

    // Freie Fragen am Beet unterscheiden Schwarzwurzel, Radicchio, Salat und Pastinake.
    static string Consult()  // ↳ Prüft die Beetberatung.
    {  // ↳ Beginn von Consult
        var v=Valley.Create(61);v.F.Money=300;  // ↳ Ein Hof mit Geld für zwei Beete.
        var root=v.ConsultBed(Plant(v,new(0,0),Root).Id)!;  // ↳ Beratung am Schwarzwurzelbeet.
        Check(root.Interpret("Ist die Schwarzwurzel reif?")==BedTopic.Harvest&&root.Interpret("Braucht die Pastinake Wasser?")==BedTopic.OtherCrop,"Fragen am Schwarzwurzelbeet");  // ↳ Die Pastinake gehört in ein anderes Beet.
        var head=v.ConsultBed(Plant(v,new(0,3),Head).Id)!;  // ↳ Beratung am Radicchiobeet.
        Check(head.Interpret("Ist der Radicchio reif?")==BedTopic.Harvest&&head.Interpret("Braucht der Salat Wasser?")==BedTopic.OtherCrop&&head.Interpret("Ist die Schwarzwurzel reif?")==BedTopic.OtherCrop,"Fragen am Radicchiobeet");  // ↳ Salat und Schwarzwurzel gehören in andere Beete.
        return "Fragen am Beet nach Schwarzwurzel, Radicchio, Salat und Pastinake";  // ↳ Teilergebnis für die Meldung.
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
        string[] packs=[Root,"bulk."+Root,Head,"bulk."+Head,"leek","bulk.leek"];  // ↳ Die neuen Packungen und zum Vergleich die des Lauchs.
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
        Console.WriteLine("OK SCHWARZWURZEL UND RADICCHIO · "+string.Join(" · ",parts));  // ↳ Meldet das Ergebnis.
    }  // ↳ Ende von Run
}  // ↳ Ende von ScorzoneraTests
