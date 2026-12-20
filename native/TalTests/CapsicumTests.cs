using Bloom;  // ↳ Nutzt Ergebnisse, Katalog und Spielstände des Kerns.
namespace Tal;  // ↳ Ordnet die Probe dem Tal zu.

// BP-035.03 · Paprika und Chili als Kulturformen einer Art. Paprika (FL-143) ist die Art Capsicum annuum. Blockpaprika,
// Spitzpaprika und Cayenne-Chili (FL-341) sind Kulturformen derselben Art. Chili (FL-029) bleibt der Sammelname der
// Gattung, weil die scharfen Sorten im Katalog auch zu anderen Capsicum-Arten gehören. Die Probe spielt Namen, Suche,
// Saatgut, Wärme und Frost, Fruchtfolge, Hofküche, Rohkost, Fragen am Beet, ältere Spielstände und die Regale über die
// gewöhnlichen Wege des Kerns. Anbau, Ernte, Verarbeitung und Verkauf jeder Beetkultur spielt BotanyTests.
public static class CapsicumTests  // ↳ Bündelt die Proben für Paprika und Chili.
{  // ↳ Beginn von CapsicumTests
    static readonly string[] Crops=["paprika","chili"];  // ↳ Die beiden neuen Beetkulturen.
    static readonly string[] Keys=["paprika","chili","paprikaspice","chiliflakes"];  // ↳ Beetkulturen und ihre Gläser.
    static void Check(bool ok,string detail){if(!ok)throw new InvalidOperationException("Paprika und Chili · "+detail);}  // ↳ Bricht mit der Kennung dieser Probe ab.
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

    // Eine Art mit Kulturformen, die Gattung ohne Anbau, Suche im Pflanzenbuch und Saatgut im Fachmarkt.
    static string Names()  // ↳ Prüft Botanik, Suche und Saatgut.
    {  // ↳ Beginn von Names
        var a=Valley.Atlas;  // ↳ Das Pflanzenbuch des Spiels.
        var annuum=a.Names.Values.Where(e=>e.Taxon.Latin=="Capsicum annuum").ToArray();  // ↳ Alle Namen der Art Capsicum annuum.
        Check(annuum.Count(e=>e.Rank=="Art")==1&&annuum.Single(e=>e.Rank=="Art").Id=="FL-143"&&a.Names["FL-143"].Name=="Paprika","Genau eine Art Capsicum annuum");  // ↳ Paprika ist die Art, ohne zweiten Arteintrag.
        string[] forms=annuum.Where(e=>e.Rank=="Kulturform").Select(e=>e.Name).Order(StringComparer.Ordinal).ToArray();  // ↳ Die Kulturformen der Art.
        Check(forms.SequenceEqual(["Blockpaprika","Cayenne-Chili","Spitzpaprika"]),"Kulturformen "+string.Join(", ",forms));  // ↳ Das Cayenne-Chili ist eine Kulturform der Paprika, keine eigene Art.
        var genus=a.Names["FL-029"];  // ↳ Der Sammelname Chili.
        Check(genus.Name=="Chili"&&genus.Rank=="Gattung / Gruppe"&&genus.Taxon.Species==""&&genus.Taxon.Genus=="Capsicum"&&!a.ByName.ContainsKey("FL-029"),"Chili als Gattung ohne Anbau");  // ↳ Die Gattung trägt kein Anbauprofil.
        Check(a.ByName["FL-143"].Key=="paprika"&&a.ByName["FL-341"].Key=="chili"&&Crops.All(k=>a.Profiles[k].Climate=="warm"&&a.Profiles[k].Use=="Frucht"),"Beetkulturen");  // ↳ Beide Kulturen hängen an ihrem eigenen Pflanzennamen.
        Check(Crops.All(k=>a.Names[a.Profiles[k].Ref].Evidence!="auftrag"),"Eigene Belege");  // ↳ Ein Anbauprofil braucht einen Beleg außerhalb des Auftrags.
        Check(!ResourceRegister.SharedGenera(a).Any(g=>g.Contains("Chili")||g.Contains("Paprika")),"Keine Gattungsdublette");  // ↳ Chili und Paprika zählen nicht mehr doppelt als Capsicum.
        bool Hit(string term,string id)=>Valley.Library.Search(term,"flora").Any(x=>x.Id==id);  // ↳ Die Suche im Pflanzenbuch.
        Check(Hit("Gemüsepaprika","FL-143")&&Hit("Peperoni","FL-341")&&Hit("Cayenne","FL-341")&&Hit("Chili","FL-029")&&Hit("Chili","FL-341"),"Suche nach Handelsnamen");  // ↳ Peperoni und Cayenne führen zur Kulturform.
        Check(new[]{"FL-143","FL-265","FL-295","FL-341"}.All(id=>Hit("Capsicum annuum",id))&&!Hit("Capsicum annuum","FL-029"),"Suche nach der Art");  // ↳ Die Art findet alle vier Namen, die Gattung nicht.
        string? Seed(string id)=>Valley.Library.Cards[id].Links.Where(a.ByName.ContainsKey).Select(l=>a.ByName[l].Key).SingleOrDefault();  // ↳ Grundkultur, zu der eine Sorte führt.
        string[] sweet=["sort.californiawonder","sort.pusztagold","sort.yolowonderb"];  // ↳ Sorten unter dem Artnamen Paprika.
        Check(sweet.All(id=>Seed(id)=="paprika"),"Paprikasorten zur Grundsaat");  // ↳ Diese Sorten führen zum Paprikasaatgut.
        Check(new[]{"sort.bhutjolokiared","sort.lemondrop","sort.trinidadmorugascorpion","sort.bendigof1","sort.thorf1"}.All(id=>Seed(id)==null),"Kein Ersatz über Gattung oder Kulturform");  // ↳ Scharfe Sorten anderer Arten und eigene Kulturformen bekommen keine fremde Saat.
        foreach(string k in Crops)  // ↳ Saatgut und Großpackung je Kultur.
            Check(Valley.RangeGoods[k].Kind==SupplyKind.Saatgut&&Valley.RangeGoods["bulk."+k].Kind==SupplyKind.Großpackungen&&Valley.Content.Goods[k].Seed<=16,"Saatgut im Fachmarkt "+k);  // ↳ Einzelportion und Sechserpackung stehen im Sortiment.
        return $"Paprika als Art Capsicum annuum mit {forms.Length} Kulturformen, Chili als Gattung ohne Anbau, Suche nach Peperoni und Cayenne, {sweet.Length} Sorten mit Grundsaat";  // ↳ Teilergebnis für die Meldung.
    }  // ↳ Ende von Names

    // Wärmebedarf und Frostgrenze wie die Tomate, Aussaat im Sommer, Kälte im Winter außer unter Glas.
    static string Climate()  // ↳ Prüft Wärme, Frost, Jahreszeit und Schutz.
    {  // ↳ Beginn von Climate
        var a=Valley.Atlas;var tomato=PlantRange.For(a.Profiles["tomato"]);  // ↳ Die Tomate ist das Vorbild unter den Nachtschattengewächsen.
        foreach(string k in Crops){  // ↳ Beide Kulturen.
            var p=a.Profiles[k];var range=PlantRange.For(p);  // ↳ Temperaturbereich der Kultur.
            Check(range.Low==8&&range.High==34&&range.Hours==7&&range.Flowers&&(range.Low,range.High,range.Hours)==(tomato.Low,tomato.High,tomato.Hours),"Wärmebedarf "+k);  // ↳ Wärmeliebende Fruchtkultur.
            Check(Valley.FrostLimit(k)==FrostLedger.Tender&&Valley.FrostLimit(k)==Valley.FrostLimit("tomato")&&Valley.FrostLimit(k)>Valley.FrostLimit("carrot"),"Frostgrenze "+k);  // ↳ Erfriert wie die Tomate schon bei leichtem Frost.
            Check(p.Best(1)&&!p.Best(0)&&!p.Best(2)&&!p.Best(3)&&Valley.Content.Goods[k].Season.SequenceEqual([1]),"Sommerkultur "+k);  // ↳ Empfohlen nur im Sommer.
        }  // ↳ Ende der Schleife über die Kulturen
        var v=Valley.Create(61);v.F.Money=300;  // ↳ Genug Geld für Gewächshaus und Saat.
        Work(v,v.Build("glass",new(4,4)));  // ↳ Ein Gewächshaus für den Vergleich.
        var sheltered=Plant(v,new(4,4),"paprika");  // ↳ Paprika unter Glas.
        var sweet=Plant(v,new(0,0),"paprika");var hot=Plant(v,new(0,3),"chili");var leaf=Plant(v,new(-3,0),"spinach");  // ↳ Drei Freilandbeete.
        Check(!v.Outlook(sweet,"paprika",0).Cold&&!v.Outlook(hot,"chili",0).Cold,"Keine Kälte im Frühling");  // ↳ Der Startmonat ist kein Winter.
        v.F.Calendar=3*v.F.Options.Length;  // ↳ Springt in den Winter.
        Check(v.F.Season==3&&v.Outlook(sweet,"paprika",0).Cold&&v.Outlook(hot,"chili",0).Cold,"Kälte im Winter");  // ↳ Im Freiland friert die Kultur.
        Check(!v.Outlook(sheltered,"paprika",0).Cold&&!v.Outlook(leaf,"spinach",0).Cold,"Glas und Wintergemüse");  // ↳ Unter Glas und für Spinat keine Kältewarnung.
        return $"Wärme {tomato.Low} bis {tomato.High} °C und Frostgrenze {FrostLedger.Tender} °C wie die Tomate, Sommerkultur, Kälte im Winter außer unter Glas";  // ↳ Teilergebnis für die Meldung.
    }  // ↳ Ende von Climate

    // Paprika, Chili, Tomate und Kartoffel sind Nachtschattengewächse und lösen sich nicht als Fruchtwechsel ab.
    static string Rotation()  // ↳ Prüft die Fruchtfolge.
    {  // ↳ Beginn von Rotation
        var g=Valley.Create(61).Game;  // ↳ Die Anbauregeln des Kerns.
        bool After(string last,string crop)=>g.Rotation(new Tile{Last=last},crop);  // ↳ Fruchtwechsel nach einer Vorkultur.
        Check(new[]{"tomato","potato","paprika","chili"}.All(f=>Valley.Content.Goods[f].Family=="Nachtschattengewächse"),"Familie");  // ↳ Alle vier gehören zur selben Familie.
        Check(!After("tomato","paprika")&&!After("potato","chili")&&!After("paprika","chili")&&!After("chili","tomato"),"Kein Fruchtwechsel unter Nachtschattengewächsen");  // ↳ Dieselbe Familie bringt keinen Bonus.
        Check(After("carrot","paprika")&&After("bean","chili")&&After("paprika","lettuce"),"Fruchtwechsel mit anderen Familien");  // ↳ Andere Familien wechseln sich ab.
        return "kein Fruchtwechsel nach Tomate, Kartoffel oder untereinander";  // ↳ Teilergebnis für die Meldung.
    }  // ↳ Ende von Rotation

    // Gläser der Hofküche, Abnehmer, Dorfschau, Haltbarkeit, Karten und Rohkost.
    static string Kitchen()  // ↳ Prüft Hofküche und Vorrat.
    {  // ↳ Beginn von Kitchen
        var book=Valley.Content;  // ↳ Der Katalog des Spiels.
        foreach(var (crop,jar,name,buyer,fresh,keep) in new[]{("paprika","paprikaspice","Paprikagewürz","inn",8,75),("chili","chiliflakes","Chiliflocken","market",10,90)}){  // ↳ Beide Gläser.
            var g=book.Goods[crop];var j=book.Goods[jar];  // ↳ Kultur und Glas.
            Check(book.Recipe(jar)&&j.Name==name&&j.Input==crop&&j.Ingredient==g.Name&&j.Count==g.Yield&&j.Yield==1,"Rezept "+name);  // ↳ Eine Ernte füllt ein Glas.
            Check(j.Base>j.Count*g.Base+j.Cost&&j.Nights>0&&Valley.ShelfLife(crop)==fresh&&Valley.ShelfLife(jar)==keep,"Preis und Haltbarkeit "+name);  // ↳ Das Glas lohnt sich und hält länger.
            Check(book.Buyers[buyer].Wants.Contains(jar)&&book.Buyers.Values.Count(b=>b.Wants.Contains(crop))==1,"Abnehmer "+name);  // ↳ Je ein Abnehmer für Frischware und Glas.
            Check(ShowBook.ClassOf(crop)?.Key=="frucht"&&ShowBook.ClassOf(jar)?.Key=="glas","Dorfschau "+crop);  // ↳ Frucht und Glas haben ihre Schauklasse.
            Check(new[]{"saat."+crop,"ware."+crop,"rezept."+jar,"ware."+jar}.All(Valley.Library.Cards.ContainsKey),"Karten "+crop);  // ↳ Saat, Ware und Rezept stehen im Hofatlas.
        }  // ↳ Ende der Schleife über die Gläser
        var v=Valley.Create(61);  // ↳ Ein Hof ohne Vorrat.
        FarmFixtures.Stock(v,"chili",2);  // ↳ Zwei scharfe Schoten im Vorrat.
        Check(v.Snack()==null,"Chili ist keine Rohkost");  // ↳ Scharfe Schoten isst niemand als Pause.
        FarmFixtures.Stock(v,"paprika",1);  // ↳ Eine Paprika dazu.
        Check(v.Snack()?.K=="paprika","Paprika als Rohkost");  // ↳ Gemüsepaprika schmeckt roh.
        return "Paprikagewürz und Chiliflocken mit Abnehmer, Dorfschau und Haltbarkeit, Paprika roh, Chili nicht";  // ↳ Teilergebnis für die Meldung.
    }  // ↳ Ende von Kitchen

    // Freie Fragen am Beet unterscheiden Paprika und Chili.
    static string Consult()  // ↳ Prüft die Beetberatung.
    {  // ↳ Beginn von Consult
        var v=Valley.Create(61);v.F.Money=100;  // ↳ Ein Hof mit Geld für zwei Beete.
        var sweet=v.ConsultBed(Plant(v,new(0,0),"paprika").Id)!;  // ↳ Beratung am Paprikabeet.
        Check(sweet.Interpret("Braucht die Chili Wasser?")==BedTopic.OtherCrop&&sweet.Interpret("Hängen die Peperoni?")==BedTopic.OtherCrop&&  // ↳ Chili gehört in ein anderes Beet.
            sweet.Interpret("Braucht die Spitzpaprika Wasser?")==BedTopic.Water&&sweet.Interpret("Ist die Paprika reif?")==BedTopic.Harvest,"Fragen am Paprikabeet");  // ↳ Kulturformen der Paprika gelten als dasselbe Beet.
        var hot=v.ConsultBed(Plant(v,new(0,3),"chili").Id)!;  // ↳ Beratung am Chilibeet.
        Check(hot.Interpret("Braucht die Paprika Wasser?")==BedTopic.OtherCrop&&hot.Interpret("Hängen die Cayenne-Schoten?")==BedTopic.Symptoms&&  // ↳ Paprika gehört in ein anderes Beet.
            hot.Interpret("Braucht die Peperoni Wasser?")==BedTopic.Water,"Fragen am Chilibeet");  // ↳ Peperoni und Cayenne meinen das Chilibeet.
        return "Fragen am Beet nach Peperoni, Cayenne und Spitzpaprika";  // ↳ Teilergebnis für die Meldung.
    }  // ↳ Ende von Consult

    // Ältere Spielstände erhalten leere Einträge und ab dem nächsten Tag Preise.
    static string Saves()  // ↳ Prüft Spielstände aus 0.2.0.15 und 1.0.0.0.
    {  // ↳ Beginn von Saves
        string[] files=["Hof0215.bloomtal","Weitental-1-Markt.bloomtal"];  // ↳ Ein früher Hof und ein Hof aus dem ersten Release.
        foreach(string file in files){  // ↳ Beide Spielstände.
            var old=ValleyStore.Decode(File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory,"Fixtures",file)));  // ↳ Lädt den gespeicherten Hof.
            Check(Crops.All(k=>old.F.Seeds[k]==0)&&!old.F.Seeds.ContainsKey("paprikaspice")&&!old.F.Seeds.ContainsKey("chiliflakes"),"Saatvorrat in "+file);  // ↳ Saat nur für die Beetkulturen.
            Check(Keys.All(k=>old.F.Market[k].History.Count==0&&old.F.Bag[k].Sum()==0&&old.F.House[k].Sum()==0)&&!old.S.Lots.Any(l=>Keys.Contains(l.K)),"Leere Einträge in "+file);  // ↳ Nichts erscheint aus dem Nichts.
            old=Reload(old);Done(old);  // ↳ Speichert den angehobenen Hof und wartet auf laufende Arbeit.
            Check(old.Finish().Ok,"Tagesabschluss in "+file);  // ↳ Schließt den Tag ab.
            old=Reload(old);  // ↳ Lädt den Hof erneut.
            Check(Keys.All(k=>old.F.Market[k].History.Count==1),"Erster Preis in "+file);  // ↳ Ab dem ersten Abend gibt es einen Preis.
        }  // ↳ Ende der Schleife über die Spielstände
        return $"{files.Length} ältere Spielstände";  // ↳ Teilergebnis für die Meldung.
    }  // ↳ Ende von Saves

    // Die vier Packungen stehen in jeder Drehung des Dorfs hinter der alten Halle.
    static string Shelves()  // ↳ Prüft die Regalplätze im Fachmarkt.
    {  // ↳ Beginn von Shelves
        string[] packs=["paprika","chili","bulk.paprika","bulk.chili"];  // ↳ Einzelportionen und Sechserpackungen.
        for(int turn=0;turn<4;turn++){  // ↳ Alle vier Drehungen des Dorfs.
            var hall=new MarketHall(turn);  // ↳ Die Halle in dieser Drehung.
            var bays=packs.Select(hall.Bay).ToArray();  // ↳ Die festen Regalplätze.
            Check(bays.Select(b=>b.Shelf).Distinct().Count()==packs.Length&&bays.All(b=>hall.Indoors(b.Shelf)&&hall.Local(b.Shelf).Z< -56),"Regalplätze in Drehung "+turn);  // ↳ Eigene Plätze im neuen Hallenteil.
        }  // ↳ Ende der Schleife über die Drehungen
        return $"{packs.Length} Regalplätze in 4 Drehungen";  // ↳ Teilergebnis für die Meldung.
    }  // ↳ Ende von Shelves

    public static void Run()  // ↳ Führt alle Proben aus und meldet das Ergebnis.
    {  // ↳ Beginn von Run
        string[] parts=[Names(),Climate(),Rotation(),Kitchen(),Consult(),Saves(),Shelves()];  // ↳ Alle Teilproben nacheinander.
        Console.WriteLine("OK PAPRIKA UND CHILI · "+string.Join(" · ",parts));  // ↳ Meldet das Ergebnis.
    }  // ↳ Ende von Run
}  // ↳ Ende von CapsicumTests
