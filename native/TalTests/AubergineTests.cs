using Bloom;  // ↳ Nutzt Ergebnisse, Katalog und Spielstände des Kerns.
namespace Tal;  // ↳ Ordnet die Probe dem Tal zu.

// BP-035.55 · Aubergine als Beetkultur. Die Aubergine (FL-008, Solanum melongena) ist ein Nachtschattengewächs wie
// Tomate, Kartoffel und Paprika. Die Probe spielt Namen, Suche, Saatgut, Wärme und Frost, Fruchtfolge, Hofküche mit
// eingelegten Auberginen, Rohkost, Fragen am Beet, ältere Spielstände und die Regale über die gewöhnlichen Wege des
// Kerns. Anbau, Ernte, Verarbeitung und Verkauf jeder Beetkultur spielt BotanyTests.
public static class AubergineTests  // ↳ Bündelt die Proben für die Aubergine.
{  // ↳ Beginn von AubergineTests
    const string Crop="aubergine",Jar="auberjar";  // ↳ Die neue Beetkultur und ihr Glas.
    static readonly string[] Keys=[Crop,Jar];  // ↳ Frischware und Glas.
    static void Check(bool ok,string detail){if(!ok)throw new InvalidOperationException("Aubergine · "+detail);}  // ↳ Bricht mit der Kennung dieser Probe ab.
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

    // Die Art im Pflanzenbuch, die Suche nach Handelsnamen und das Saatgut im Fachmarkt.
    static string Names()  // ↳ Prüft Botanik, Suche und Saatgut.
    {  // ↳ Beginn von Names
        var a=Valley.Atlas;var e=a.Names["FL-008"];  // ↳ Der Pflanzenname der Aubergine.
        Check(e.Name=="Aubergine"&&e.Rank=="Art"&&e.Taxon.Latin=="Solanum melongena"&&e.Evidence!="auftrag","Art Solanum melongena");  // ↳ Eine Art mit eigenem Beleg.
        Check(a.ByName["FL-008"].Key==Crop&&a.Profiles[Crop].Ref=="FL-008"&&a.Profiles[Crop].Climate=="warm"&&a.Profiles[Crop].Use=="Frucht","Beetkultur");  // ↳ Die Kultur hängt an ihrem Pflanzennamen.
        bool Hit(string term)=>Valley.Library.Search(term,"flora").Any(x=>x.Id=="FL-008");  // ↳ Die Suche im Pflanzenbuch.
        Check(Hit("Aubergine")&&Hit("Melanzani")&&Hit("Solanum melongena"),"Suche nach Handelsnamen");  // ↳ Auch der österreichische Name führt zur Art.
        string? Seed(string id)=>Valley.Library.Cards[id].Links.Where(a.ByName.ContainsKey).Select(l=>a.ByName[l].Key).SingleOrDefault();  // ↳ Grundkultur, zu der eine Sorte führt.
        Check(Seed("sort.blackbeauty")==Crop&&Seed("sort.pinstripef1")==Crop,"Auberginensorten zur Grundsaat");  // ↳ Beide Sorten im Hofatlas führen zum Auberginensaatgut.
        Check(Valley.RangeGoods[Crop].Kind==SupplyKind.Saatgut&&Valley.RangeGoods["bulk."+Crop].Kind==SupplyKind.Großpackungen&&Valley.Content.Goods[Crop].Seed<=16,"Saatgut im Fachmarkt");  // ↳ Einzelportion und Sechserpackung stehen im Sortiment.
        return "Aubergine als Art Solanum melongena mit eigener Saat, Suche nach Melanzani, Black Beauty und Pinstripe F1 mit Grundsaat";  // ↳ Teilergebnis für die Meldung.
    }  // ↳ Ende von Names

    // Wärmebedarf und Frostgrenze wie die Tomate, Aussaat im Sommer, Kälte im Winter außer unter Glas.
    static string Climate()  // ↳ Prüft Wärme, Frost, Jahreszeit und Schutz.
    {  // ↳ Beginn von Climate
        var a=Valley.Atlas;var p=a.Profiles[Crop];var range=PlantRange.For(p);var tomato=PlantRange.For(a.Profiles["tomato"]);  // ↳ Die Tomate ist das Vorbild unter den Nachtschattengewächsen.
        Check((range.Low,range.High,range.Hours,range.Flowers)==(tomato.Low,tomato.High,tomato.Hours,true),"Wärmebedarf");  // ↳ Wärmeliebende Fruchtkultur mit Blüte vor der Frucht.
        Check(Valley.FrostLimit(Crop)==FrostLedger.Tender&&Valley.FrostLimit(Crop)==Valley.FrostLimit("tomato"),"Frostgrenze");  // ↳ Erfriert wie die Tomate schon bei leichtem Frost.
        Check(p.Best(1)&&!p.Best(0)&&!p.Best(2)&&!p.Best(3)&&Valley.Content.Goods[Crop].Season.SequenceEqual([1]),"Sommerkultur");  // ↳ Empfohlen nur im Sommer.
        var v=Valley.Create(61);v.F.Money=300;  // ↳ Genug Geld für Gewächshaus und Saat.
        Work(v,v.Build("glass",new(4,4)));  // ↳ Ein Gewächshaus für den Vergleich.
        var sheltered=Plant(v,new(4,4),Crop);var open=Plant(v,new(0,0),Crop);  // ↳ Ein Beet unter Glas und eines im Freiland.
        Check(!v.Outlook(open,Crop,0).Cold,"Keine Kälte im Frühling");  // ↳ Der Startmonat ist kein Winter.
        v.F.Calendar=3*v.F.Options.Length;  // ↳ Springt in den Winter.
        Check(v.F.Season==3&&v.Outlook(open,Crop,0).Cold&&!v.Outlook(sheltered,Crop,0).Cold,"Kälte im Winter außer unter Glas");  // ↳ Im Freiland friert die Kultur, unter Glas nicht.
        return $"Wärme {range.Low} bis {range.High} °C und Frostgrenze {FrostLedger.Tender} °C wie die Tomate, Sommerkultur, Kälte im Winter außer unter Glas";  // ↳ Teilergebnis für die Meldung.
    }  // ↳ Ende von Climate

    // Aubergine, Tomate, Kartoffel und Paprika lösen sich nicht als Fruchtwechsel ab.
    static string Rotation()  // ↳ Prüft die Fruchtfolge.
    {  // ↳ Beginn von Rotation
        var g=Valley.Create(61).Game;  // ↳ Die Anbauregeln des Kerns.
        bool After(string last,string crop)=>g.Rotation(new Tile{Last=last},crop);  // ↳ Fruchtwechsel nach einer Vorkultur.
        Check(Valley.Content.Goods[Crop].Family=="Nachtschattengewächse","Familie");  // ↳ Dieselbe Familie wie Tomate und Paprika.
        Check(!After("tomato",Crop)&&!After("potato",Crop)&&!After("paprika",Crop)&&!After(Crop,"chili"),"Kein Fruchtwechsel unter Nachtschattengewächsen");  // ↳ Dieselbe Familie bringt keinen Bonus.
        Check(After("bean",Crop)&&After("carrot",Crop)&&After(Crop,"lettuce"),"Fruchtwechsel mit anderen Familien");  // ↳ Andere Familien wechseln sich ab.
        return "kein Fruchtwechsel nach Tomate, Kartoffel oder Paprika";  // ↳ Teilergebnis für die Meldung.
    }  // ↳ Ende von Rotation

    // Glas der Hofküche, Abnehmer, Dorfschau, Haltbarkeit, Karten und Rohkost.
    static string Kitchen()  // ↳ Prüft Hofküche und Vorrat.
    {  // ↳ Beginn von Kitchen
        var book=Valley.Content;var g=book.Goods[Crop];var j=book.Goods[Jar];  // ↳ Kultur und Glas.
        Check(book.Recipe(Jar)&&j.Name=="Eingelegte Auberginen"&&j.Input==Crop&&j.Ingredient==g.Name&&j.Count==g.Yield&&j.Yield==1,"Rezept");  // ↳ Eine Ernte füllt ein Glas.
        Check(j.Base>j.Count*g.Base+j.Cost&&j.Nights>0&&Valley.ShelfLife(Crop)==7&&Valley.ShelfLife(Jar)==60,"Preis und Haltbarkeit");  // ↳ Das Glas lohnt sich und hält länger als die frische Frucht.
        Check(book.Buyers["inn"].Wants.Contains(Crop)&&book.Buyers["market"].Wants.Contains(Jar)&&book.Buyers.Values.Count(b=>b.Wants.Contains(Crop))==1,"Abnehmer");  // ↳ Das Gasthaus nimmt die Frucht, der Markt das Glas.
        Check(ShowBook.ClassOf(Crop)?.Key=="frucht"&&ShowBook.ClassOf(Jar)?.Key=="glas","Dorfschau");  // ↳ Frucht und Glas haben ihre Schauklasse.
        Check(new[]{"saat."+Crop,"ware."+Crop,"rezept."+Jar,"ware."+Jar}.All(Valley.Library.Cards.ContainsKey),"Karten");  // ↳ Saat, Ware und Rezept stehen im Hofatlas.
        var v=Valley.Create(61);  // ↳ Ein Hof ohne Vorrat.
        FarmFixtures.Stock(v,Crop,2);  // ↳ Zwei Auberginen im Vorrat.
        Check(v.Snack()==null,"Aubergine ist keine Rohkost");  // ↳ Rohe Auberginen schmecken bitter, niemand isst sie als Pause.
        return "eingelegte Auberginen mit Abnehmer, Dorfschau und Haltbarkeit, Aubergine nicht roh";  // ↳ Teilergebnis für die Meldung.
    }  // ↳ Ende von Kitchen

    // Freie Fragen am Beet unterscheiden Aubergine und Paprika.
    static string Consult()  // ↳ Prüft die Beetberatung.
    {  // ↳ Beginn von Consult
        var v=Valley.Create(61);v.F.Money=100;  // ↳ Ein Hof mit Geld für zwei Beete.
        var bed=v.ConsultBed(Plant(v,new(0,0),Crop).Id)!;  // ↳ Beratung am Auberginenbeet.
        Check(bed.Interpret("Braucht die Paprika Wasser?")==BedTopic.OtherCrop&&bed.Interpret("Braucht die Melanzani Wasser?")==BedTopic.Water&&  // ↳ Paprika gehört in ein anderes Beet, Melanzani in dieses.
            bed.Interpret("Ist die Aubergine reif?")==BedTopic.Harvest,"Fragen am Auberginenbeet");  // ↳ Die Reifefrage gilt dem eigenen Beet.
        var sweet=v.ConsultBed(Plant(v,new(0,3),"paprika").Id)!;  // ↳ Beratung am Paprikabeet.
        Check(sweet.Interpret("Ist die Aubergine reif?")==BedTopic.OtherCrop&&sweet.Interpret("Braucht die Eierfrucht Wasser?")==BedTopic.OtherCrop,"Fragen am Paprikabeet");  // ↳ Die Aubergine gehört in ein anderes Beet.
        return "Fragen am Beet nach Melanzani, Eierfrucht und Paprika";  // ↳ Teilergebnis für die Meldung.
    }  // ↳ Ende von Consult

    // Ältere Spielstände erhalten leere Einträge und ab dem nächsten Tag Preise.
    static string Saves()  // ↳ Prüft Spielstände aus 0.2.0.15 und 1.0.0.0.
    {  // ↳ Beginn von Saves
        string[] files=["Hof0215.bloomtal","Weitental-1-Markt.bloomtal"];  // ↳ Ein früher Hof und ein Hof aus dem ersten Release.
        foreach(string file in files){  // ↳ Beide Spielstände.
            var old=ValleyStore.Decode(File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory,"Fixtures",file)));  // ↳ Lädt den gespeicherten Hof.
            Check(old.F.Seeds[Crop]==0&&!old.F.Seeds.ContainsKey(Jar),"Saatvorrat in "+file);  // ↳ Saat nur für die Beetkultur.
            Check(Keys.All(k=>old.F.Market[k].History.Count==0&&old.F.Bag[k].Sum()==0&&old.F.House[k].Sum()==0)&&!old.S.Lots.Any(l=>Keys.Contains(l.K)),"Leere Einträge in "+file);  // ↳ Nichts erscheint aus dem Nichts.
            old=Reload(old);Done(old);  // ↳ Speichert den angehobenen Hof und wartet auf laufende Arbeit.
            Check(old.Finish().Ok,"Tagesabschluss in "+file);  // ↳ Schließt den Tag ab.
            old=Reload(old);  // ↳ Lädt den Hof erneut.
            Check(Keys.All(k=>old.F.Market[k].History.Count==1),"Erster Preis in "+file);  // ↳ Ab dem ersten Abend gibt es einen Preis.
        }  // ↳ Ende der Schleife über die Spielstände
        return $"{files.Length} ältere Spielstände";  // ↳ Teilergebnis für die Meldung.
    }  // ↳ Ende von Saves

    // Saat und Sechserpackung stehen in jeder Drehung des Dorfs hinter der alten Halle.
    static string Shelves()  // ↳ Prüft die Regalplätze im Fachmarkt.
    {  // ↳ Beginn von Shelves
        string[] packs=[Crop,"bulk."+Crop,"paprika","bulk.paprika"];  // ↳ Die neuen Packungen und zum Vergleich die der Paprika.
        for(int turn=0;turn<4;turn++){  // ↳ Alle vier Drehungen des Dorfs.
            var hall=new MarketHall(turn);  // ↳ Die Halle in dieser Drehung.
            var bays=packs.Select(hall.Bay).ToArray();  // ↳ Die festen Regalplätze.
            Check(bays.Select(b=>b.Shelf).Distinct().Count()==packs.Length&&bays.All(b=>hall.Indoors(b.Shelf)&&hall.Local(b.Shelf).Z< -56),"Regalplätze in Drehung "+turn);  // ↳ Eigene Plätze im neuen Hallenteil.
        }  // ↳ Ende der Schleife über die Drehungen
        return "2 Regalplätze in 4 Drehungen";  // ↳ Teilergebnis für die Meldung.
    }  // ↳ Ende von Shelves

    public static void Run()  // ↳ Führt alle Proben aus und meldet das Ergebnis.
    {  // ↳ Beginn von Run
        string[] parts=[Names(),Climate(),Rotation(),Kitchen(),Consult(),Saves(),Shelves()];  // ↳ Alle Teilproben nacheinander.
        Console.WriteLine("OK AUBERGINE · "+string.Join(" · ",parts));  // ↳ Meldet das Ergebnis.
    }  // ↳ Ende von Run
}  // ↳ Ende von AubergineTests
