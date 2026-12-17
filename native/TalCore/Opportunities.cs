using Bloom;
namespace Tal;

// Each entry describes an entrance into a live workflow. Navigation never grants or reserves anything.
public enum GuideArea { Garten, Handel, Ausbau, Betrieb }
public enum Destination { Bed, Seeds, Water, Harvest, Build, Inspect, Sleep, Jobs, Market, Quality, WaterBook, Study,
    Goods, Shipment, Station, Farm, Kitchen, Fish, Flock, Cold, Recycling, Village, Finance, Atlas, Map, Library, Store, Hall, Till, Dock, BuildList, Compost, Weed, Camera, Overview, Land, Settings, Mail, Save, Ground, SeedPlan, ShoppingTour, Receipt, ShowPots, ShowGraphics, ShowPaper, ShowSearch, ShowBalance, ShowSoil, ShowProbe, ShowZones, ShowSlips, ShowDispatch, ShowBuyers, ShowPlans, ShowInventory, ShowHistory, ShowNight, Morning, Nature, ShowChronicle, Chain, ShowSeedBank, Staff, ShowEnterprise }
public sealed record Opportunity(string Key,GuideArea Area,string Title,string Reason,string Detail,
    string Block,string Link,Destination Go,int Site=0,string Plan="",bool Discover=false,bool Planned=false)
{
    public bool Ready=>!Planned&&Block.Length==0;
}
public sealed partial class Valley
{
    public IEnumerable<Opportunity> Possibilities()=>GuideCatalog.Entries(this);
}

// Descriptions are derived on request. Only the original command can reserve or book resources.
internal static class GuideCatalog
{
    const GuideArea garden=GuideArea.Garten, trade=GuideArea.Handel, projects=GuideArea.Ausbau, business=GuideArea.Betrieb;

    // Keep the established display order, also used by keyboard navigation.
    internal static IEnumerable<Opportunity> Entries(Valley v){
        var empty=v.F.Tiles.FirstOrDefault(t=>t.Crop==""&&!v.Player.Jobs.Any(j=>j.Id==t.Id&&j.Tool=="sow"));
        bool hasSeed=v.F.Seeds.Keys.Any(k=>Valley.Content.Crop(k)&&v.FreeSeed(k)>0);
        yield return new("shopping_walk",trade,"Gartencenter besuchen","Baumarkt, Baumschule und Verkaufsregale",
            "Korb am Eingang leihen, Regal anklicken, einpacken und bezahlen. An der Ausgabe die Fahrt nach Hause starten.",
            "","Halle ansehen",Destination.Hall,v.Market.Id);
        yield return new("supplies",trade,"Fachmarkt", "Pflanzen, Saatgut, Kompost, Baumaterial, Gläser und Futter",
            v.PendingPurchase is {Leg:CargoLeg.Back} back?$"{back.Total()-back.Delivered} Stück gehen zurück an den Fachmarkt. Das Geld kommt bei der Abgabe.":
            v.PendingPurchase is {} order?$"{order.Total()-order.Delivered} Stück im Transportplan. Erst am Ziel nutzbar.":
            "Einkaufsliste prüfen, bezahlen, selbst abholen oder Mira beauftragen. Im Handel kannst du den Transport vergleichen.",
            "",v.Returning?"Rückgabe ansehen":v.PendingPurchase!=null?"Abholung ansehen":"Zum Sortiment",Destination.Store,v.Market.Id);
        yield return new("garden",garden,"Beet anlegen","Hacke und Handarbeit","Auf freiem eigenem Boden ziehen. Ein Beet hat 4 m². Vor dem Bestätigen kannst du die Fläche ändern.",
            "","Beete planen",Destination.Bed);
        yield return Sowing(v,empty,hasSeed);
        yield return Watering(v);
        yield return new("trial",garden,"Beetvergleich","Zwei wachsende Beete derselben Kultur","Beobachte Wasser, Standort, Abstand oder Sorte bis zur Ernte. Berichte bleiben im Hofbuch. Die Beobachtung kostet nichts und führt keine Arbeit aus.",
            v.CanStudy()?"":"Säe dieselbe Kultur auf zwei freien Beeten aus.","Versuche öffnen",Destination.Study,Discover:true);
        yield return new("rest",garden,"Ausruhen","Aufstehzeit frei wählen","Während du ruhst, wächst die Saat weiter. Prüfe vorher Wasser, Haltbarkeit und heute fällige Zahlungen.",
            v.Busy?"Prüfe zuerst die laufenden Arbeiten.":"",v.Busy?"Aufträge prüfen":"Aufstehzeit wählen",v.Busy?Destination.Jobs:Destination.Sleep);
        yield return Harvest(v);
        yield return SeedCollection(v);
        yield return Breeding(v);

        bool sale=v.S.Lots.Any(l=>v.Uncommitted(l)>0&&!v.IngredientHeld(l.K,l.Q));
        string gap=v.Stock==0?"Noch keine Ernte im Lager.":sale?"":"Alle Chargen sind gesperrt, unterwegs oder verplant.";
        yield return new("stock",trade,"Chargen prüfen","Erzeugnisse im Bestand","Lege Mindestgüte und Resthaltbarkeit fest. Sperren schützen einzelne Mengen vor Verkauf und Verbrauch. Die Haltbarkeit läuft weiter.",
            v.Stock==0?gap:"","Prüfplan öffnen",Destination.Quality,Discover:true);
        yield return new("sale",trade,"Ernte verkaufen","Freie Ware","Das Dorf zahlt bei Übergabe. Vergleiche Preise, Käuferbudgets und die Kapazität des Transportmittels.",
            gap,v.Stock>0&&!sale?"Reservierungen prüfen":"Handel öffnen",v.Stock>0&&!sale?Destination.Goods:Destination.Market);
        yield return new("routes",trade,"Lieferungen planen","Freie Ware","Wähle Mengen aus mehreren Chargen. Erst die bestätigte Tour bindet Vorräte. Du kannst häufige Wege speichern.",
            gap,"Tour planen",Destination.Shipment);
        yield return new("basket",trade,"Mehr tragen","Größerer Korb oder Schubkarre",
            $"Derzeit {v.LoadLimit} Stück pro eigener Tour. Im Handel kosten der Korb {Euro.Show(Valley.BasketCost)} und die Schubkarre {Euro.Show(Valley.BarrowPrice)}.",
            v.F.Up["bag"]>0||v.HasBarrow?"":"Du trägst noch von Hand.","Ausrüstung ansehen",Destination.Market,Discover:true);
        yield return new("village",trade,"Dorfanfragen","Offene Anfrage",
            "Prüfe gewünschte Ware, Frist, Güte und Erlös vor deiner Zusage. Auch ohne Anfrage kannst du frei handeln.",
            v.F.World.Open==null?"Zurzeit liegt keine Anfrage vor.":"","Dorfhandel",Destination.Village);
        yield return Assistant(v);
        yield return Employees(v);

        yield return Facility(v,"stand","Abholung am Hof",Destination.Market,"Handel öffnen");
        yield return Facility(v,"pump","Regen nutzen",Destination.Station,"Regenstation");
        yield return Facility(v,"glass","Anbau unter Glas",Destination.Inspect,"Gewächshaus");
        yield return Facility(v,"apple","Streuobst anbauen",Destination.Inspect,"Baum untersuchen");
        yield return Facility(v,"kitchen","Vorräte einkochen",Destination.Kitchen,"Küche öffnen");
        yield return Facility(v,"coop","Hühner versorgen",Destination.Flock,"Stall öffnen");
        yield return Facility(v,"pond","Teich bewirtschaften",Destination.Fish,"Teich öffnen");
        yield return Cooling(v);
        yield return Fishing(v);
        yield return new("recycle",business,"Kompost gewinnen","Sammelbox am Haus",
            "Geeignete pflanzliche Reste sammeln, Reife prüfen und zurück ins Beet bringen. Auch ohne Box ist Kompost im Handel erhältlich.",
            v.S.Flow?.Bin==null?"Richte eine Sammelbox ein.":"","Kompost ansehen",Destination.Recycling,Discover:true);
        yield return new("mixture",business,"Wasser mischen","Aktives Wasserbuch","Lege die Herkunft neuer Füllungen offen. Vergleiche Wasserproben, Mischungen, Aufwand und die geschätzte Salzbelastung am Beet.",
            v.S.Water.Quality==null?"Die optionale Wasserbilanz ist noch aus.":"","Wasserbuch",Destination.WaterBook,Discover:true);
        yield return new("bank",business,"Hofkasse","Auch ohne Kredit spielbar",
            "Vergleiche Kontostand, Fälligkeiten und Rückzahlung. Kredit und Sanierungsregeln kannst du freiwillig einstellen.",
            "","Hofkasse öffnen",Destination.Finance);
        yield return Morning(v,empty,hasSeed);
        yield return new("nature",garden,"Vegetation und Standort","Auch auf unbestelltem Land",
            "Vergleiche Licht, Wärme und Wind vor der Aussaat. Beobachte Belastung und Erholung deiner Kulturen und entscheide über die Pflege.",
            "","Vegetation öffnen",Destination.Nature);
        yield return new("work",business,"Arbeit organisieren","Gemeinsame Auftragsliste",
            "Prüfe Wege und geplante Arbeiten. Ändere Mengen und Reihenfolge im Entwurf. Gestartete Teilschritte bleiben erhalten.",
            "","Arbeitsplan",Destination.Jobs);
        yield return new("tractor",business,"Traktoren","Modellstudien","Technische Katalogdaten sind bereits einsehbar. Kauf und Feldarbeit sind in diesem Spielstand nicht integriert.",
            "Noch in Entwicklung. Keine Freischaltung durch Geld oder Spielfortschritt.","Hofatlas ansehen",Destination.Atlas,Planned:true);
        yield return new("basics",business,"Erste Schritte","Frei starten und den Hof erkunden","Rechtsklick für Aktionen, Doppelklick zum Zentrieren. Unter Hilfe kannst du freiwillig einen Ablauf begleiten lassen.","","Steuerung ansehen",Destination.Overview);
        yield return new("camera",business,"Kamera und Blickwinkel","Strategische Ansicht und Touchpad","Zoome zum Ziel, drehe die Ansicht oder folge einer arbeitenden Person.","","Kamera öffnen",Destination.Camera);
        yield return Checkout(v);
        yield return Pickup(v);
        yield return new("construction",projects,"Bauen mit Materialliste","Grundriss und Zugang",
            $"Ein Schuppen im Direktbau kostet ab {Euro.Show(Spec.All["shed"].Price)}. Im Eigenbau kannst du zuerst kostenlos abstecken und die Teile selbst anliefern.","","Bauplan öffnen",Destination.BuildList);
        yield return new("feed",garden,"Mit Kompost düngen","Kompost am Hof",$"Vorrat am Hof · {v.F.Items.GetValueOrDefault("compost")} Portionen.",
            v.F.Items.GetValueOrDefault("compost")==0?"Besorge Kompost oder nutze eine Sammelbox.":v.F.Tiles.Count==0?"Lege zuerst ein Beet an.":"","Düngen auswählen",Destination.Compost);
        yield return new("weed",garden,"Jäten","Bewachsene Beete","Pflege markierte Beete mit Handarbeit.",v.F.Tiles.Any(t=>t.Crop!="")?"":"Es wächst noch keine Kultur.","Werkzeug wählen",Destination.Weed);
        yield return new("book",garden,"Pflanzenbuch","Arten und Anbau","Suche Pflanzen und vergleiche ihre Ansprüche.","","Pflanzenbuch öffnen",Destination.Library);
        yield return new("atlas",business,"Hofatlas","Produkte und Technik","Vergleiche aktuelle Inhalte und geplante Modelle.","","Hofatlas öffnen",Destination.Atlas);
        yield return new("land",projects,"Grundstücke","Platz für weitere Projekte","Prüfe angrenzendes Land. Der Kauf ist freiwillig.","","Landkarte öffnen",Destination.Land);
        yield return new("earth",projects,"Gelände verändern","Höhen und Pinsel","Wähle die Bearbeitung und prüfe den Vorschlag.","","Gelände öffnen",Destination.Ground);
        yield return new("settings",business,"Bedienung anpassen","Darstellung und Tasten","Ändere deine persönliche Ansicht unabhängig von den Spielregeln.","","Bedienoptionen",Destination.Settings);
        yield return new("seed_plan",garden,"Saatbedarf berechnen","Art, Pflanzmuster und Anzahl der Beete",
            "Vergleiche Einzelportionen und Großpackungen. Der Bedarf berücksichtigt bereits geplante Saat, den Wagen und offene Lieferungen.",
            "","Bedarf prüfen",Destination.SeedPlan);
        yield return ShoppingRoute(v);
        yield return Receipt(v);
        yield return new("post",business,"Hofpost","Entdeckungen und Warnungen",$"{v.Notices.Count(n=>!n.Read)} ungelesene Hinweise.","","Zur Hofpost",Destination.Mail);
        yield return new("saving",business,"Spielstände","Fortsetzen und sichern","Prüfe den aktiven Platz vor einem Wechsel.","","Spielstände öffnen",Destination.Save);
        yield return new("night",business,"Heute Nacht","Vor dem Ausruhen",
            "Prüfe, welche Ware ausläuft und wie viel Strom die Kühlung kostet.","","Nacht prüfen",Destination.ShowNight);
        yield return Chain(v);
        yield return new("history",business,"Einnahmen und Ausgaben","Abgerechnete Tage",
            "Beurteile die Entwicklung deines Betriebs über mehrere Tage.","","Zeitraum wählen",Destination.ShowHistory);
        var fame=v.Standing();
        yield return new("chronicle",business,"Hofchronik und Ansehen","Auszeichnungen, Jahresseiten und Stammkunden",
            $"Ansehen {fame.Points} · {fame.Title}. {fame.Honours} von {fame.Total} Auszeichnungen eingetragen. Jede Auszeichnung steht einmal mit Tag und Beleg in der Chronik. Es gibt keine Pflichtaufgaben. {v.ShowDate()}",
            "","Hofchronik öffnen",Destination.ShowChronicle);
        var week=v.Earnings(7);
        var outlook=v.Forecast();
        yield return new("enterprise",business,"Betriebsrechnung","Deckungsbeitrag, Ergebnis, Bilanz und Prognose",
            $"Ergebnis der letzten 7 Tage {Euro.Show(week.Result,true)} bei {Euro.Show(week.Revenue)} Erlös. "+
            (outlook.Short is {} tight?$"Ohne Verkauf fehlen am Abend von Tag {tight.Day} {Euro.Show(-tight.Low)} für feste Zahlungen. ":
                $"Ohne Verkauf blieben bis Tag {outlook.Last} {Euro.Show(outlook.Low)} in der Kasse. ")+
            "Je Produkt siehst du den Grund für Gewinn oder Verlust. Die Rechnung liest nur deine Buchungen.",
            "","Betrieb öffnen",Destination.ShowEnterprise);
        yield return new("inventory",trade,"Vorräte finden","Lagerorte und Reservierungen",
            "Suche eine Ware und prüfe, welche Menge noch frei ist.","","Vorräte öffnen",Destination.ShowInventory);
        yield return new("plans",trade,"Touren wiederholen","Liefervorlagen",
            "Bewahre eine geeignete Zusammenstellung auf und prüfe sie vor einer neuen Fahrt.","","Pläne öffnen",Destination.ShowPlans);
        yield return new("buyers",trade,"Haushalte beliefern","Kunden im Dorf",
            "Vergleiche den Bedarf der Abnehmer vor der Auswahl der Ware.","","Haushalte öffnen",Destination.ShowBuyers);
        yield return new("dispatch",trade,"Verkaufswege prüfen","Chargen und Absatz",
            "Ermittle, wie du vorhandene Produkte absetzen kannst.",gap,"Wege prüfen",Destination.ShowDispatch,Discover:true);
        yield return new("slips",trade,"Lieferbelege","Abgeschlossene Transporte",
            "Verfolge, was verkauft oder umgelagert wurde.","","Belege öffnen",Destination.ShowSlips);
        yield return new("zones",garden,"Beete gruppieren","Beete auf dem Hof",
            "Speichere zusammengehörige Beete, um mehrere auf einmal zu bearbeiten.",v.F.Tiles.Count==0?"Lege zuerst ein Beet an.":"","Zone auswählen",Destination.ShowZones,Discover:true);
        string waterLock=v.S.Water.Quality==null?"Beginne zuerst die Wasserbilanz.":"";
        yield return new("probe",business,"Wasser messen","Wasserbilanz und Quelle",
            "Vergleiche einfache Proben mit der Labormessung und prüfe die Salzlast.",waterLock,"Proben öffnen",Destination.ShowProbe,Discover:true);
        yield return new("soil",garden,"Salz am Beet","Bodenwerte aus dem Wasserbuch",
            "Vergleiche die Leitfähigkeit mit dem Grenzwert der jeweiligen Kultur.",waterLock,"Boden prüfen",Destination.ShowSoil,Discover:true);
        yield return new("balance",business,"Wasserbilanz","Herkunft und Kosten",
            "Untersuche, wie viel Wasser eingesetzt wurde und was darin steckt.",waterLock,"Bilanz ansehen",Destination.ShowBalance);
        yield return new("search",business,"Direkt zum Ziel","Hofsuche und Wissenssuche",
            "Finde Orte, Personen, Tätigkeiten und Begriffe über ihren Namen.","","Hofsuche öffnen",Destination.ShowSearch);
        yield return new("paper",business,"Talbote lesen","Wetter und Marktbericht",
            "Beziehe Wetter und Handel in die Tagesplanung ein.","","Talboten lesen",Destination.ShowPaper);
        yield return new("graphics",business,"Bild und Leistung","Persönliche Darstellung",
            "Stimme die Darstellung auf dein Gerät ab.","","Darstellung öffnen",Destination.ShowGraphics);
        yield return new("shed",projects,"Lager erweitern","Eigener Bauplatz",
            "Ein Schuppen schafft mehr Plätze und kann für die Kühlung ausgebaut werden.","","Schuppen planen",Destination.Build,Plan:"shed");
        yield return new("paths",projects,"Wege und Zäune","Freie Strecke",
            "Verbinde wichtige Orte und lasse Zugänge für deine Leute frei.","","Weg planen",Destination.Build,Plan:"path");
        yield return new("lighting",projects,"Hof beleuchten","Freier Standort",
            "Hofleuchten helfen bei der Orientierung in der Dämmerung.","","Leuchte planen",Destination.Build,Plan:"lamp");
        yield return new("pots",projects,"Pflanzkübel aufstellen","Kübel aus dem Fachmarkt",
            "Gestalte deinen Hof mit beweglichen Pflanzen.","","Fachmarkt öffnen",Destination.ShowPots);
    }

    // Nur lesen: Die Beschreibung legt kein Hauptbuch an und ändert keinen Spielstand.
    static Opportunity Chain(Valley v){
        string headline=v.ChainHeadline();
        return new("chain",business,"Wirkungsketten","Wetter, Wasser, Ernte, Markt und Kundschaft",
            v.DryRule==0&&v.WetRule==0?"Die Regeln „Trockenperioden“ und „Dauerregen“ sind aus. Das Hofbuch zeigt den Verlauf, er hat aber keine Folgen.":
            headline!=""?headline+". Das Hofbuch zeigt alle zwölf Glieder mit ihren heutigen Werten.":
            "Je zwölf Glieder vom Wetter bis zu den Geschäftsbeziehungen. Zurzeit wirkt keine Trockenheit und keine Nässe.",
            "","Wirkungskette öffnen",Destination.Chain);
    }

    static Opportunity Sowing(Valley v,Tile? empty,bool hasSeed){
        return new("sow",garden,"Aussäen","Freies Beet und Saatgut","Pflanzenart und Abstand wählen. Der Saatbedarf hängt vom Abstand ab. Erst der Arbeitsgang verbraucht die Saat.",
            empty==null?"Lege ein Beet an oder schließe die laufende Ernte ab.":!hasSeed?"Kaufe zuerst eine Saatportion im Handel.":"",
            empty==null?"Beet planen":hasSeed?"Saatgut wählen":"Saatgut einkaufen",
            empty==null?Destination.Bed:hasSeed?Destination.Seeds:Destination.Market,empty?.Id??0,Discover:true);
    }

    static Opportunity Watering(Valley v){
        var dry=v.F.Tiles.FirstOrDefault(t=>v.S.Water.Need(t)>0&&!v.Game.Wet(t)&&!v.Player.Jobs.Any(j=>j.Id==t.Id&&j.Tool=="water"));
        bool water=v.S.Water.Can+v.S.Water.Well>0;
        return new("water",garden,"Gezielt gießen","Kanne und Brunnen",
            dry==null?"Unter freiem Himmel wirkt auch Regen. Unter Glas bleibt die Kultur auf deine Wassergabe angewiesen.":
            $"{Valley.Content.Goods[dry.Crop].Name} braucht noch {Measures.Show(Irrigation.Missing(dry),Unit.Litre)}. Wähle die genaue Menge oder lass die Kanne nur den Bedarf decken.",
            dry==null?"Kein unversorgtes Beet ohne Auftrag.":!water?"Brunnen und Kanne sind leer. Nachts fließt Wasser nach.":"",
            dry==null?"Feuchtekarte":water?"Gießen einstellen":"Ausruhen planen",
            dry==null?Destination.Map:water?Destination.Water:Destination.Sleep,dry?.Id??0);
    }

    static Opportunity Harvest(Valley v){
        var ripe=v.F.Tiles.FirstOrDefault(t=>t.Ready&&!v.Player.Jobs.Any(j=>j.Id==t.Id&&j.Tool is "harvest" or "save_seed"));
        return new("harvest",garden,"Ernten","Reife Kultur und Platz im Lager",
            $"Freier Platz · {v.Capacity-v.Stock} Stück. Wähle eine reife Kultur und prüfe Menge und Qualität im Lager.",
            ripe==null?"Kein erntereifes Beet ohne Auftrag.":v.Stock>=v.Capacity?"Das Lager ist voll.":"",
            ripe==null?"Wachstumskarte":v.Stock>=v.Capacity?"Lager prüfen":"Erntewerkzeug",
            ripe==null?Destination.Map:v.Stock>=v.Capacity?Destination.Goods:Destination.Harvest,ripe?.Id??0);
    }

    static Opportunity SeedCollection(Valley v){
        var pod=v.F.Tiles.FirstOrDefault(v.SeedReady);
        return new("seed",garden,"Eigenes Saatgut","Samenreife Hülsen","Reife Erbsen oder Bohnen zwei Nächte stehen lassen. Entscheide zwischen Frischverkauf und eigener Saat.",
            pod==null?"Noch keine samenreifen Hülsen.":"",pod==null?"Anbau nachlesen":"Zum Beet",pod==null?Destination.Library:Destination.Inspect,pod?.Id??0,Discover:true);
    }

    // Opens with the first own seed. The window itself stays readable before that.
    static Opportunity Breeding(Valley v){
        var book=v.BreedingRecord();
        var flower=v.F.Tiles.FirstOrDefault(t=>Valley.SeedCrop(t.Crop)&&v.InBloom(t)&&v.PollenDonors(t).Any(d=>d.Check.Ok));
        int lots=v.SeedLines().Count(l=>l.Seeds>0);
        return new("breeding",garden,"Züchten und Saatgutbank","Eigene Saat von Erbse oder Buschbohne",
            book.Lines==0?"Handelssaat ist Hybridsaat: Ihre Nachkommen fallen verschieden aus. Lies die besten Linien aus, bis eine Sorte stabil ist und einen Namen tragen darf.":
            $"{book.Lines} Linien im Zuchtbuch, {lots} Saatposten mit Vorrat, {book.Named} Hofsorten."+
            (flower!=null?$" Beet {flower.Id} blüht heute und lässt sich kreuzen.":
            v.VarietyPair() is {} pair?$" Beet {pair.A.Id} und Beet {pair.B.Id} tragen verschiedene Saat. Der Beetvergleich mit der Frage Sorte misst den Unterschied.":
            " Wähle den Saatposten für die nächste Aussaat, verfolge Merkmale und Stammbaum."),
            book.Lines==0?"Gewinne zuerst eigenes Saatgut: reife Erbsen oder Buschbohnen zwei Nächte stehen lassen und am Beet die Saat nehmen.":"",
            "Saatgutbank öffnen",Destination.ShowSeedBank,flower?.Id??0,Discover:true);
    }

    static Opportunity Assistant(Valley v){
        return new("staff",trade,"Mira einsetzen","Tagesschicht gebucht",
            $"Eine Schicht kostet {Euro.Show(Valley.ShiftCost)}. Mira kann heute noch {(v.Shift?Math.Max(0,4-v.S.Trips):4)} Marktwege übernehmen.",
            !v.Shift?"Buche bei Bedarf eine Schicht im Handel.":v.S.Trips>=4?"Heute sind alle vier Wege belegt.":"","Handel öffnen",Destination.Market,Discover:true);
    }

    static Opportunity Employees(Valley v){
        int n=v.Crew.Count();
        return new("crew",business,"Personal einstellen","Angestellte für Pflege und Ernte",
            n==0?$"{Applicant.All.Count} Bewerbungen liegen vor. Aushilfen buchst du schichtweise, feste Verträge laufen nach Wochenplan. Der Lohn wird beim Schichtbeginn gebucht.":
            $"{n} von {Valley.CrewLimit} Stellen besetzt. Heute {Euro.Show(v.WagesToday)} Lohn gebucht. {v.OpenStaffTasks().Count(t=>t.Holder=="")} Hofarbeiten sind offen.",
            "","Personal öffnen",Destination.Staff);
    }

    static Site? Owned(Valley v,string plan)=>v.S.Sites.Find(x=>x.Kind==plan&&x.Owner==0);

    static Opportunity Facility(Valley v,string plan,string label,Destination go,string action){
        var site=Owned(v,plan);
        var spec=Spec.All[plan];
        var missing=spec.Price-v.F.Money;
        return new(plan,projects,label,spec.Name+" auf deinem Hof",spec.Benefit+" Grundpreis · "+Euro.Show(spec.Price)+".",
            site!=null?"":spec.Name+" fehlt."+(missing>0?" Für den Grundpreis fehlen "+Euro.Show(missing)+".":""),
            site==null?"Standort planen":action,site==null?Destination.Build:go,site?.Id??0,plan,true);
    }

    static Opportunity Cooling(Valley v){
        var shed=Owned(v,"shed");
        var chilled=v.S.Sites.Find(b=>b.Owner==0&&b.Kind=="shed"&&v.Cold(b.Id)!=null);
        return new("cool",projects,"Kühlkette","Kühlzelle eingerichtet",
            "Ein Geräteschuppen schafft Lagerplatz. Eine zusätzliche Kühlzelle verlängert die Haltbarkeit geeigneter Chargen und braucht Strom.",
            shed==null?$"Geräteschuppen fehlt · ab {Euro.Show(Spec.All["shed"].Price)}.":chilled==null?"Im Schuppen fehlt die Kühlzelle.":"",
            shed==null?"Schuppen planen":"Kühltechnik",shed==null?Destination.Build:Destination.Cold,(chilled??shed)?.Id??0,"shed",true);
    }

    static Opportunity Fishing(Valley v){
        var lake=v.S.Sites.Find(b=>b.Kind=="lake");
        return new("lake",business,"Angeln am Dorfsee","Eigene Angel",
            $"Angel {Euro.Show(Fishery.RodPrice)}, Erlaubnis {Euro.Show(Fishery.Permit)}, Köder {Euro.Show(Fishery.Bait)}. Tageslimit und Fischbestand prüfst du am Steg.",
            lake==null?"Der Dorfsee wurde in diesem Spielstand noch nicht angelegt.":v.S.Fishery?.Rod!=true?"Kaufe eine Angel direkt am See.":"",
            lake==null?"Zum Betrieb":"Zum See",lake==null?Destination.Farm:Destination.Fish,lake?.Id??0,Discover:true);
    }

    static Opportunity Morning(Valley v,Tile? empty,bool hasSeed){
        bool planted=v.F.Tiles.Any(t=>t.Crop!="");
        bool active=v.Player.Jobs.Count>0||v.Player.Next!=null;
        return new("morning",garden,"Morgenrunde","Pflege und Ernte in einem Weg",
            "Beete prüfen, Wasserrücklage einstellen und die Route vor dem Start ansehen. Du entscheidest, ob du erntest oder eigene Saat gewinnst.",
            active?"Erst laufende Arbeiten beenden.":!planted?"Säe zuerst auf einem freien Beet aus.":"",
            active?"Arbeitsplan":!planted?"Aussaat prüfen":"Morgenrunde planen",
            active?Destination.Jobs:!planted&&empty==null?Destination.Bed:!planted&&hasSeed?Destination.Seeds:!planted?Destination.Market:Destination.Morning,
            Discover:true);
    }

    static Opportunity Checkout(Valley v){
        var bill=v.TillQuote();
        return new("checkout",trade,"An der Kasse bezahlen","Mit einem gefüllten Wagen an die Kasse",
            $"Wagenwert {Euro.Show(bill.Cost)} · verfügbar {Euro.Show(v.F.Money)}. Die Kasse prüft deinen Einkauf vor der Bezahlung.",
            v.Cart==null||v.Cart.Lines.Count==0?"Nimm zuerst Ware in einen Wagen.":bill.Block,"Kasse ansehen",Destination.Till);
    }

    static Opportunity Pickup(Valley v){
        return new("pickup",trade,"Ausgabe und Heimtransport","Bezahlte Bestellung",
            v.PendingPurchase is {} p?$"{p.Delivered} von {p.Total()} Stück angekommen. {p.OnBoard} Stück geladen.":"Nach dem Bezahlen holst du die Ware ab oder beauftragst Mira.",
            v.PendingPurchase==null?"Zurzeit wartet keine bezahlte Bestellung.":"",v.PendingPurchase==null?"Sortiment ansehen":"Zum Transport",v.PendingPurchase is {InHall:true}?Destination.Dock:Destination.Store);
    }

    static Opportunity ShoppingRoute(Valley v){
        var basket=v.S.Retail?.List;
        return new("shopping_route",trade,"Einkaufsroute planen","Einkaufsliste und ein passender Marktwagen",
            $"Deine Liste enthält {basket?.Count??0} Posten. Der Weg führt über die Regale bis zur Kasse. Den Kauf bestätigst du selbst.",
            v.Returning?"Schließe zuerst die Rückgabe ab oder beende sie.":v.PendingPurchase!=null?"Hole zuerst die bezahlte Ware ab.":basket is not {Count:>0}?"Speichere zuerst eine Liste im Katalog.":"",
            v.Returning?"Zur Rückgabe":v.PendingPurchase!=null?"Zur Abholung":basket is not {Count:>0}?"Liste anlegen":"Route ansehen",
            v.PendingPurchase!=null?Destination.Dock:basket is not {Count:>0}?Destination.ShoppingTour:Destination.Store);
    }

    static Opportunity Receipt(Valley v){
        var slip=v.S.Retail?.LastSlip;
        return new("receipt",trade,"Gekaufte Ware verwenden","Beleg und entladene Ware",
            slip==null?"Nach dem Einkauf führt der Beleg zum passenden Werkzeug.":$"Letzter Einkauf an Tag {slip.Day} für {Euro.Show(slip.Lines.Sum(l=>l.Price))}. Wähle eine Zeile für den nächsten Schritt.",
            slip==null?"Noch kein Einkauf.":v.Returning?"Erst die Rückgabe abschließen oder beenden.":v.PendingPurchase!=null?"Erst die offene Lieferung abschließen.":"",
            slip==null?"Markt öffnen":v.PendingPurchase!=null?"Ausgabe ansehen":"Zum Beleg",slip==null?Destination.Store:Destination.Receipt);
    }
}
