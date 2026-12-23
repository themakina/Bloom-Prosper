using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Each entry describes an entrance into a live workflow. Navigation never grants or reserves anything.
public enum GuideArea { Garten, Handel, Ausbau, Betrieb }  // ↳ Definiert die Aufzählung GuideArea
public enum Destination { Bed, Seeds, Water, Harvest, Build, Inspect, Sleep, Jobs, Market, Quality, WaterBook, Study,  // ↳ Definiert die Aufzählung Destination
    Goods, Shipment, Station, Farm, Kitchen, Fish, Flock, Cold, Recycling, Village, Finance, Atlas, Map, Library, Store, Hall, Till, Dock, BuildList, Compost, Weed, Camera, Overview, Land, Settings, Mail, Save, Ground, SeedPlan, ShoppingTour, Receipt, ShowPots, ShowGraphics, ShowPaper, ShowSearch, ShowBalance, ShowSoil, ShowProbe, ShowZones, ShowSlips, ShowDispatch, ShowBuyers, ShowPlans, ShowInventory, ShowHistory, ShowNight, Morning, Nature, ShowChronicle, Chain, ShowSeedBank, Staff, ShowEnterprise,  // ↳ Ziele der Möglichkeiten und der Hilfe, jeweils ein Fenster oder Werkzeug.
    ShowStory, ShowCalendar, ShowFriends, ShowExchange, ShowRivals, ShowOutskirts,  // ↳ Talgeschichte, Dorfkalender, Freunde im Dorf, Börse, Nachbarhöfe und Umland (BP-136.01).
    ShowMixed, ShowSeats,  // ↳ Mischkultur an einem leeren Beet und Sitzplatzberatung der Gartenterrasse (BP-136.01).
    ShowSky, ShowRainGauges, ShowSoilTypes, ShowSettlement,  // ↳ Wetterstation, Regenmesser, Bodenarten und Ortsentwicklung (BP-136.01). ShowSoil bleibt die Salzbelastung im Wasserbuch.
    ShowLandMap,  // ↳ Danach die Landkarte (BP-012.01).
    Ego,  // ↳ Wechsel in die Ego-Ansicht (BP-100.03), steht hinten, damit die Nummern der älteren Ziele bleiben.
    ShowHouseBuild,  // ↳ Danach der Hausbau für das Eigenheim (BP-021.25), aus demselben Grund hinter der Ego-Ansicht.
    ShowTaxes,  // ↳ Danach die Seite Steuern der Hofkasse (BP-071.10), hinter dem Hausbau, damit dessen Nummer bleibt.
    ShowProject,  // ↳ Danach das Fenster „Dorfprojekt“ (BP-088.05), hinter der zuerst gelandeten Seite Steuern.
    ShowCover, ShowTakeover,  // ↳ Danach Versicherung und Hofübergabe der Hofkasse (BP-136.01), die zuerst in die Sammlung kamen.
    ShowFest,  // ↳ Danach das Fenster „Beim Fest mitmachen“ (BP-088.06), das mit der Sammellandung 35 kam.
    ShowFarmOverview, ShowRules, ShowCauses,  // ↳ Danach Betriebsübersicht, Betriebsregeln und Ursachen im Hofbuch (BP-136.01). „Overview“ bleibt die Hilfeübersicht.
    ShowLedger }  // ↳ Zuletzt das Tagesbuch, die Startseite des Hofbuchs (BP-136.01). Hinten angefügt, so bleiben die Nummern der älteren Ziele.
public sealed record Opportunity(string Key,GuideArea Area,string Title,string Reason,string Detail,  // ↳ Definiert den Datensatz Opportunity
    string Block,string Link,Destination Go,int Site=0,string Plan="",bool Discover=false,bool Planned=false)  // ↳ Übernimmt Block vom Typ string
{  // ↳ Beginn von Opportunity
    public bool Ready=>!Planned&&Block.Length==0;  // ↳ Ready liefert !Planned&&Block.Length==0
}  // ↳ Ende von Opportunity
public sealed partial class Valley  // ↳ Definiert die Klasse Valley
{  // ↳ Beginn von Valley
    public IEnumerable<Opportunity> Possibilities()=>GuideCatalog.Entries(this);  // ↳ Possibilities liefert GuideCatalog.Entries(this)
}  // ↳ Ende von Valley

// Descriptions are derived on request. Only the original command can reserve or book resources.
internal static class GuideCatalog  // ↳ Definiert die Klasse GuideCatalog
{  // ↳ Beginn von GuideCatalog
    const GuideArea garden=GuideArea.Garten, trade=GuideArea.Handel, projects=GuideArea.Ausbau, business=GuideArea.Betrieb;  // ↳ Legt garden, trade, projects, business vom Typ GuideArea an

    // Keep the established display order, also used by keyboard navigation.
    internal static IEnumerable<Opportunity> Entries(Valley v){  // ↳ Definiert Entries mit Rückgabetyp IEnumerable<Opportunity>
        var empty=v.F.Tiles.FirstOrDefault(t=>t.Crop==""&&!v.Player.Jobs.Any(j=>j.Id==t.Id&&j.Tool=="sow"));  // ↳ Initialisiert empty mit den ersten Treffer oder den Standardwert aus v.F.Tiles
        bool hasSeed=v.F.Seeds.Keys.Any(k=>Valley.Content.Crop(k)&&v.FreeSeed(k)>0);  // ↳ Initialisiert hasSeed mit ob es einen Treffer in v.F.Seeds.Keys gibt
        yield return new("shopping_walk",trade,"Gartencenter besuchen","Baumarkt, Baumschule und Verkaufsregale",  // ↳ Gibt new("shopping_walk",trade,"Gartencenter… als nächsten Wert aus
            "Korb am Eingang leihen, Regal anklicken, einpacken und bezahlen. An der Ausgabe die Fahrt nach Hause starten.",  // ↳ Übergibt "Korb am Eingang leihen, Regal anklicken,…
            "","Halle ansehen",Destination.Hall,v.Market.Id);  // ↳ Übergibt ""
        yield return new("supplies",trade,"Fachmarkt", "Pflanzen, Saatgut, Kompost, Baumaterial, Gläser und Futter",  // ↳ Gibt new("supplies",trade,"Fachmarkt",… als nächsten Wert aus
            v.PendingPurchase is {Leg:CargoLeg.Back} back?$"{back.Total()-back.Delivered} Stück gehen zurück an den Fachmarkt. Das Geld kommt bei der Abgabe.":  // ↳ Übergibt v.PendingPurchase is {Leg:CargoLeg.Back}…
            v.PendingPurchase is {} order?$"{order.Total()-order.Delivered} Stück im Transportplan. Erst am Ziel nutzbar.":  // ↳ Übergibt v.PendingPurchase is {} order?$"{order…
            "Einkaufsliste prüfen, bezahlen, selbst abholen oder Mira beauftragen. Im Handel kannst du den Transport vergleichen.",  // ↳ Setzt Entries fort
            "",v.Returning?"Rückgabe ansehen":v.PendingPurchase!=null?"Abholung ansehen":"Zum Sortiment",Destination.Store,v.Market.Id);  // ↳ Übergibt ""
        yield return new("garden",garden,"Beet anlegen","Hacke und Handarbeit","Auf freiem eigenem Boden ziehen. Ein Beet hat 4 m². Vor dem Bestätigen kannst du die Fläche ändern.",  // ↳ Gibt new("garden",garden,"Beet anlegen","Hacke… als nächsten Wert aus
            "","Beete planen",Destination.Bed);  // ↳ Übergibt ""
        yield return Sowing(v,empty,hasSeed);  // ↳ Gibt Sowing(v,empty,hasSeed) als nächsten Wert aus
        yield return Watering(v);  // ↳ Gibt Watering(v) als nächsten Wert aus
        yield return new("trial",garden,"Beetvergleich","Zwei wachsende Beete derselben Kultur","Beobachte Wasser, Standort, Abstand oder Sorte bis zur Ernte. Berichte bleiben im Hofbuch. Die Beobachtung kostet nichts und führt keine Arbeit aus.",  // ↳ Gibt new("trial",garden,"Beetvergleich","Zwei… als nächsten Wert aus
            v.CanStudy()?"":"Säe dieselbe Kultur auf zwei freien Beeten aus.","Versuche öffnen",Destination.Study,Discover:true);  // ↳ Übergibt v.CanStudy()?"":"Säe dieselbe Kultur auf…
        yield return new("rest",garden,"Ausruhen","Aufstehzeit frei wählen","Während du ruhst, wächst die Saat weiter. Prüfe vorher Wasser, Haltbarkeit und heute fällige Zahlungen.",  // ↳ Gibt new("rest",garden,"Ausruhen","Aufstehzeit… als nächsten Wert aus
            v.Busy?"Prüfe zuerst die laufenden Arbeiten.":"",v.Busy?"Aufträge prüfen":"Aufstehzeit wählen",v.Busy?Destination.Jobs:Destination.Sleep);  // ↳ Übergibt v.Busy?"Prüfe zuerst die laufenden…
        yield return Harvest(v);  // ↳ Gibt Harvest(v) als nächsten Wert aus
        yield return SeedCollection(v);  // ↳ Gibt SeedCollection(v) als nächsten Wert aus
        yield return Breeding(v);  // ↳ Gibt Breeding(v) als nächsten Wert aus

        bool sale=v.S.Lots.Any(l=>v.Uncommitted(l)>0&&!v.IngredientHeld(l.K,l.Q));  // ↳ Initialisiert sale mit ob es einen Treffer in v.S.Lots gibt
        string gap=v.Stock==0?"Noch keine Ernte im Lager.":sale?"":"Alle Chargen sind gesperrt, unterwegs oder verplant.";  // ↳ Initialisiert gap mit je nach v.Stock==0 entweder "Noch keine Ernte… oder sale?"":"Alle…
        yield return new("stock",trade,"Chargen prüfen","Erzeugnisse im Bestand","Lege Mindestgüte und Resthaltbarkeit fest. Sperren schützen einzelne Mengen vor Verkauf und Verbrauch. Die Haltbarkeit läuft weiter.",  // ↳ Gibt new("stock",trade,"Chargen prüfen"… als nächsten Wert aus
            v.Stock==0?gap:"","Prüfplan öffnen",Destination.Quality,Discover:true);  // ↳ Übergibt v.Stock==0?gap:""
        yield return new("sale",trade,"Ernte verkaufen","Freie Ware","Das Dorf zahlt bei Übergabe. Vergleiche Preise, Käuferbudgets und die Kapazität des Transportmittels.",  // ↳ Gibt new("sale",trade,"Ernte verkaufen","Freie… als nächsten Wert aus
            gap,v.Stock>0&&!sale?"Reservierungen prüfen":"Handel öffnen",v.Stock>0&&!sale?Destination.Goods:Destination.Market);  // ↳ Übergibt gap
        yield return new("routes",trade,"Lieferungen planen","Freie Ware","Wähle Mengen aus mehreren Chargen. Erst die bestätigte Tour bindet Vorräte. Du kannst häufige Wege speichern.",  // ↳ Gibt new("routes",trade,"Lieferungen planen"… als nächsten Wert aus
            gap,"Tour planen",Destination.Shipment);  // ↳ Übergibt gap
        yield return new("basket",trade,"Mehr tragen","Größerer Korb oder Schubkarre",  // ↳ Gibt new("basket",trade,"Mehr tragen","Größerer… als nächsten Wert aus
            $"Derzeit {v.LoadLimit} Stück pro eigener Tour. Im Handel kosten der Korb {Euro.Show(Valley.BasketCost)} und die Schubkarre {Euro.Show(Valley.BarrowPrice)}.",  // ↳ Übergibt $"Derzeit {v.LoadLimit} Stück pro eigener…
            v.F.Up["bag"]>0||v.HasBarrow?"":"Du trägst noch von Hand.","Ausrüstung ansehen",Destination.Market,Discover:true);  // ↳ Übergibt v.F.Up["bag"]>0||v.HasBarrow?"":"Du trägst…
        yield return new("village",trade,"Dorfanfragen","Offene Anfrage",  // ↳ Gibt new("village",trade,"Dorfanfragen","Offene… als nächsten Wert aus
            "Prüfe gewünschte Ware, Frist, Güte und Erlös vor deiner Zusage. Auch ohne Anfrage kannst du frei handeln.",  // ↳ Übergibt "Prüfe gewünschte Ware, Frist, Güte und…
            v.F.World.Open==null?"Zurzeit liegt keine Anfrage vor.":"","Dorfhandel",Destination.Village);  // ↳ Übergibt v.F.World.Open==null?"Zurzeit liegt keine…
        yield return Assistant(v);  // ↳ Gibt Assistant(v) als nächsten Wert aus
        yield return Employees(v);  // ↳ Gibt Employees(v) als nächsten Wert aus

        yield return Facility(v,"stand","Abholung am Hof",Destination.Market,"Handel öffnen");  // ↳ Gibt Facility(v,"stand","Abholung am Hof"… als nächsten Wert aus
        yield return Facility(v,"pump","Regen nutzen",Destination.Station,"Regenstation");  // ↳ Gibt Facility(v,"pump","Regen nutzen"… als nächsten Wert aus
        yield return Facility(v,"glass","Anbau unter Glas",Destination.Inspect,"Gewächshaus");  // ↳ Gibt Facility(v,"glass","Anbau unter Glas"… als nächsten Wert aus
        yield return Facility(v,"apple","Streuobst anbauen",Destination.Inspect,"Baum untersuchen");  // ↳ Gibt Facility(v,"apple","Streuobst anbauen"… als nächsten Wert aus
        yield return Facility(v,"kitchen","Vorräte einkochen",Destination.Kitchen,"Küche öffnen");  // ↳ Gibt Facility(v,"kitchen","Vorräte einkochen"… als nächsten Wert aus
        yield return Facility(v,"coop","Hühner versorgen",Destination.Flock,"Stall öffnen");  // ↳ Gibt Facility(v,"coop","Hühner versorgen"… als nächsten Wert aus
        yield return Facility(v,Pasture.Kind,"Schafe und Ziegen halten",Destination.Flock,"Offenstall öffnen");  // ↳ Weidetiere (BP-052.02): ohne Offenstall führt der Weg zum Bau, sonst in die Tierhaltung.
        yield return Facility(v,"pond","Teich bewirtschaften",Destination.Fish,"Teich öffnen");  // ↳ Gibt Facility(v,"pond","Teich bewirtschaften"… als nächsten Wert aus
        yield return Facility(v,"hive","Bienen halten",Destination.Flock,"Bienenstand öffnen");  // ↳ Imkerei (BP-052.01): ohne Stand führt der Weg zum Bau, sonst ins Fenster am Bienenstand.
        yield return Facility(v,Smokery.Kind,"Fisch räuchern",Destination.Fish,"Räucherkammer öffnen");  // ↳ Räucherkammer (BP-047.13): ohne Bau führt der Weg zur Planung, sonst ins Fenster der Räucherkammer.
        yield return Cooling(v);  // ↳ Gibt Cooling(v) als nächsten Wert aus
        yield return Fishing(v);  // ↳ Gibt Fishing(v) als nächsten Wert aus
        yield return new("recycle",business,"Kompost gewinnen","Sammelbox am Haus",  // ↳ Gibt new("recycle",business,"Kompost gewinnen"… als nächsten Wert aus
            "Geeignete pflanzliche Reste sammeln, Reife prüfen und zurück ins Beet bringen. Auch ohne Box ist Kompost im Handel erhältlich.",  // ↳ Übergibt "Geeignete pflanzliche Reste sammeln,…
            v.S.Flow?.Bin==null?"Richte eine Sammelbox ein.":"","Kompost ansehen",Destination.Recycling,Discover:true);  // ↳ Übergibt v.S.Flow?.Bin==null?"Richte eine Sammelbox…
        yield return new("mixture",business,"Wasser mischen","Aktives Wasserbuch","Lege die Herkunft neuer Füllungen offen. Vergleiche Wasserproben, Mischungen, Aufwand und die geschätzte Salzbelastung am Beet.",  // ↳ Gibt new("mixture",business,"Wasser mischen"… als nächsten Wert aus
            v.S.Water.Quality==null?"Die optionale Wasserbilanz ist noch aus.":"","Wasserbuch",Destination.WaterBook,Discover:true);  // ↳ Übergibt v.S.Water.Quality==null?"Die optionale…
        yield return new("bank",business,"Hofkasse","Auch ohne Kredit spielbar",  // ↳ Gibt new("bank",business,"Hofkasse","Auch ohne… als nächsten Wert aus
            "Vergleiche Kontostand, Fälligkeiten und Rückzahlung. Kredit und Sanierungsregeln kannst du freiwillig einstellen.",  // ↳ Übergibt "Vergleiche Kontostand, Fälligkeiten und…
            "","Hofkasse öffnen",Destination.Finance);  // ↳ Übergibt ""
        // Die Steuerseite der Hofkasse hat ein eigenes Thema. Bis zum 23.12. erklärte F1 dort den Kredit (BP-071.10).
        yield return new("tax",business,"Steuern auf den Hofgewinn","Freiwillige Regel in der Hofkasse",  // ↳ Anders benannt als der Treffer „Steuern“ der Hofsuche.
            "Mit Steuerpflicht zählt jeder Tag zum Steuerjahr. Nach dem Jahresende gibst du die Erklärung ab, der Bescheid nennt Steuer, Nachzahlung oder Erstattung.",  // ↳ Was die Regel verlangt und bringt.
            "","Steuern öffnen",Destination.ShowTaxes);  // ↳ Ohne Regel zeigt die Seite den Schalter, sie steht jedem Hof offen.
        // Versicherung und Hofübergabe der Hofkasse haben eigene Themen. Bisher erklärten F1 und Kurzhilfe dort die Hofkasse mit dem Kredit (BP-136.01).
        yield return new("cover",business,"Ernte gegen Wetter versichern","Ernteversicherung in der Hofkasse",  // ↳ Anders benannt als der Treffer „Versicherungspolice“ der Hofsuche.
            $"Die Police ersetzt {CropCover.Share*100:0} % des Wertverlusts, den Trockenheit, Staunässe und auf Wunsch Spätfrost an neu gesäten Freilandbeeten anrichten. Der Beitrag geht jede Nacht von der Kasse ab.",  // ↳ Deckung und Beitrag, der Anteil aus CropCover.
            "","Versicherung öffnen",Destination.ShowCover);  // ↳ Ohne Police zeigt die Seite die Wahl der Deckung, sie steht jedem Hof offen.
        yield return new("takeover",business,"Hof an eine andere Person übergeben","Hofübergabe in der Hofkasse",  // ↳ Anders benannt als der Treffer „Hofübergabe“ der Hofsuche.
            "Eine neue Hofleitung übernimmt Flächen, Tiere, Personal, Kasse und Verträge. Die Gegenüberstellung ändert nichts, erst die Bestätigung übergibt.",  // ↳ Was übergeht und dass die Vorschau nichts bucht.
            "","Hofübergabe öffnen",Destination.ShowTakeover);  // ↳ Die Seite steht jedem Hof offen, Sperrgründe nennt ihre Vorschau.
        yield return Morning(v,empty,hasSeed);  // ↳ Gibt Morning(v,empty,hasSeed) als nächsten Wert aus
        yield return new("nature",garden,"Vegetation und Standort","Auch auf unbestelltem Land",  // ↳ Gibt new("nature",garden,"Vegetation und… als nächsten Wert aus
            "Vergleiche Licht, Wärme und Wind vor der Aussaat. Beobachte Belastung und Erholung deiner Kulturen und entscheide über die Pflege.",  // ↳ Übergibt "Vergleiche Licht, Wärme und Wind vor der…
            "","Vegetation öffnen",Destination.Nature);  // ↳ Übergibt ""
        yield return new("work",business,"Arbeit organisieren","Gemeinsame Auftragsliste",  // ↳ Gibt new("work",business,"Arbeit organisieren"… als nächsten Wert aus
            "Prüfe Wege und geplante Arbeiten. Ändere Mengen und Reihenfolge im Entwurf. Gestartete Teilschritte bleiben erhalten.",  // ↳ Übergibt "Prüfe Wege und geplante Arbeiten. Ändere…
            "","Arbeitsplan",Destination.Jobs);  // ↳ Übergibt ""
        yield return new("tractor",business,"Traktoren","Modellstudien","Technische Katalogdaten sind bereits einsehbar. Kauf und Feldarbeit sind in diesem Spielstand nicht integriert.",  // ↳ Gibt new("tractor",business,"Traktoren"… als nächsten Wert aus
            "Noch in Entwicklung. Keine Freischaltung durch Geld oder Spielfortschritt.","Hofatlas ansehen",Destination.Atlas,Planned:true);  // ↳ Übergibt "Noch in Entwicklung. Keine Freischaltung…
        yield return new("basics",business,"Erste Schritte","Frei starten und den Hof erkunden","Rechtsklick für Aktionen, Doppelklick zum Zentrieren. Unter Hilfe kannst du freiwillig einen Ablauf begleiten lassen.","","Steuerung ansehen",Destination.Overview);  // ↳ Gibt new("basics",business,"Erste Schritte"… als nächsten Wert aus
        yield return new("camera",business,"Kamera und Blickwinkel","Strategische Ansicht und Touchpad","Zoome zum Ziel, drehe die Ansicht oder folge einer arbeitenden Person.","","Kamera öffnen",Destination.Camera);  // ↳ Gibt new("camera",business,"Kamera und… als nächsten Wert aus
        yield return Checkout(v);  // ↳ Gibt Checkout(v) als nächsten Wert aus
        yield return Pickup(v);  // ↳ Gibt Pickup(v) als nächsten Wert aus
        yield return new("construction",projects,"Bauen mit Materialliste","Grundriss und Zugang",  // ↳ Gibt new("construction",projects,"Bauen mit… als nächsten Wert aus
            $"Ein Schuppen im Direktbau kostet ab {Euro.Show(Spec.All["shed"].Price)}. Im Eigenbau kannst du zuerst kostenlos abstecken und die Teile selbst anliefern.","","Bauplan öffnen",Destination.BuildList);  // ↳ Übergibt $"Ein Schuppen im Direktbau kostet ab…
        yield return new("feed",garden,"Mit Kompost düngen","Kompost am Hof",$"Vorrat am Hof · {v.F.Items.GetValueOrDefault("compost")} Portionen.",  // ↳ Gibt new("feed",garden,"Mit Kompost düngen"… als nächsten Wert aus
            v.F.Items.GetValueOrDefault("compost")==0?"Besorge Kompost oder nutze eine Sammelbox.":v.F.Tiles.Count==0?"Lege zuerst ein Beet an.":"","Düngen auswählen",Destination.Compost);  // ↳ Übergibt v.F.Items.GetValueOrDefault("compost")=…
        yield return new("weed",garden,"Jäten","Bewachsene Beete","Pflege markierte Beete mit Handarbeit.",v.F.Tiles.Any(t=>t.Crop!="")?"":"Es wächst noch keine Kultur.","Werkzeug wählen",Destination.Weed);  // ↳ Gibt new("weed",garden,"Jäten","Bewachsene… als nächsten Wert aus
        yield return new("book",garden,"Pflanzenbuch","Arten und Anbau","Suche Pflanzen und vergleiche ihre Ansprüche.","","Pflanzenbuch öffnen",Destination.Library);  // ↳ Gibt new("book",garden,"Pflanzenbuch","Arten… als nächsten Wert aus
        yield return new("atlas",business,"Hofatlas","Produkte und Technik","Vergleiche aktuelle Inhalte und geplante Modelle.","","Hofatlas öffnen",Destination.Atlas);  // ↳ Gibt new("atlas",business,"Hofatlas","Produkte… als nächsten Wert aus
        yield return new("land",projects,"Grundstücke","Platz für weitere Projekte","Prüfe angrenzendes Land. Der Kauf ist freiwillig.","","Landkarte öffnen",Destination.Land);  // ↳ Gibt new("land",projects,"Grundstücke","Platz… als nächsten Wert aus
        yield return new("earth",projects,"Gelände verändern","Höhen und Pinsel","Wähle die Bearbeitung und prüfe den Vorschlag.","","Gelände öffnen",Destination.Ground);  // ↳ Gibt new("earth",projects,"Gelände verändern"… als nächsten Wert aus
        yield return new("settings",business,"Bedienung anpassen","Darstellung und Tasten","Ändere deine persönliche Ansicht unabhängig von den Spielregeln.","","Bedienoptionen",Destination.Settings);  // ↳ Gibt new("settings",business,"Bedienung… als nächsten Wert aus
        yield return new("seed_plan",garden,"Saatbedarf berechnen","Art, Pflanzmuster und Anzahl der Beete",  // ↳ Gibt new("seed_plan",garden,"Saatbedarf… als nächsten Wert aus
            "Vergleiche Einzelportionen und Großpackungen. Der Bedarf berücksichtigt bereits geplante Saat, den Wagen und offene Lieferungen.",  // ↳ Übergibt "Vergleiche Einzelportionen und…
            "","Bedarf prüfen",Destination.SeedPlan);  // ↳ Übergibt ""
        yield return ShoppingRoute(v);  // ↳ Gibt ShoppingRoute(v) als nächsten Wert aus
        yield return Receipt(v);  // ↳ Gibt Receipt(v) als nächsten Wert aus
        yield return new("post",business,"Hofpost","Entdeckungen und Warnungen",$"{v.Notices.Count(n=>!n.Read)} ungelesene Hinweise.","","Zur Hofpost",Destination.Mail);  // ↳ Gibt new("post",business,"Hofpost"… als nächsten Wert aus
        yield return new("saving",business,"Spielstände","Fortsetzen und sichern","Prüfe den aktiven Platz vor einem Wechsel.","","Spielstände öffnen",Destination.Save);  // ↳ Gibt new("saving",business,"Spielstände"… als nächsten Wert aus
        // Tagesbuch, Betriebsübersicht, Betriebsregeln und Ursachen haben eigene Themen. Bis zum 23.12. erklärten F1 und Kurzhilfe dort den Zeitvergleich (BP-136.01).
        yield return new("hofbuch",business,"Die letzten Tage im Hofbuch","Tagesbuch mit allen Seiten",  // ↳ Die Startseite des Hofbuchs mit der Liste seiner Seiten.
            "Links stehen die Seiten des Hofbuchs, rechts Einnahmen, Ausgaben, Ergebnis und Kasse von heute und den Tagen davor, darunter die letzten Ereignisse. Das Tagesbuch liest nur.",  // ↳ Nennt, was die Seite zeigt, ohne Buchung.
            "","Hofbuch öffnen",Destination.ShowLedger);  // ↳ Das Hofbuch steht jedem Hof offen.
        yield return new("uebersicht",business,"Lage des Hofs auf einen Blick","Betriebsübersicht im Hofbuch",  // ↳ Anders benannt als der Treffer „Betriebsübersicht“ der Hofsuche.
            "Neun Bereiche von der Zahlungsfähigkeit bis zum Wetterrisiko mit Stufe, Ursache und Weg dorthin. Die Übersicht liest nur und ändert nichts am Hof.",  // ↳ Was die Seite zeigt und dass sie nichts bucht.
            "","Übersicht öffnen",Destination.ShowFarmOverview);  // ↳ Die Seite steht jedem Hof offen.
        yield return new("regeln",business,"Betrieb mit Regeln entlasten","Betriebsregeln im Hofbuch",  // ↳ Anders benannt als der Treffer „Betriebsregeln“ der Hofsuche.
            "Eine Regel prüft zu jeder vollen Stunde ihren Auslöser und meldet sich in der Hofpost. Auf Wunsch schlägt sie ihre Handlung vor oder erledigt sie bis zum Kostenlimit selbst.",  // ↳ Die drei Arbeitsweisen wie in RulesWindow.
            "","Regeln öffnen",Destination.ShowRules);  // ↳ Auch mit zwölf Regeln offen, gesperrt ist dann nur „Regel anlegen“.
        yield return new("ursachen",business,"Gründe für Güte und Ertrag","Ursachen im Hofbuch",  // ↳ Anders benannt als der Treffer „Ursachen“ der Hofsuche.
            "Je Beet jeder Einfluss auf Güte und erwartete Ernte, aus derselben Rechnung wie Wachstum und Ernte. Dazu Warum-Fragen zum ganzen Betrieb. Die Seite ändert nichts.",  // ↳ Beide Reiter der Seite.
            "","Ursachen öffnen",Destination.ShowCauses);  // ↳ Ohne Beet bleiben die Warum-Fragen, daher ohne Sperre.
        yield return new("night",business,"Heute Nacht","Vor dem Ausruhen",  // ↳ Gibt new("night",business,"Heute Nacht","Vor… als nächsten Wert aus
            "Prüfe, welche Ware ausläuft und wie viel Strom die Kühlung kostet.","","Nacht prüfen",Destination.ShowNight);  // ↳ Übergibt "Prüfe, welche Ware ausläuft und wie viel…
        yield return Chain(v);  // ↳ Gibt Chain(v) als nächsten Wert aus
        yield return new("history",business,"Einnahmen und Ausgaben","Abgerechnete Tage",  // ↳ Gibt new("history",business,"Einnahmen und… als nächsten Wert aus
            "Beurteile die Entwicklung deines Betriebs über mehrere Tage.","","Zeitraum wählen",Destination.ShowHistory);  // ↳ Übergibt "Beurteile die Entwicklung deines Betriebs…
        var fame=v.Standing();  // ↳ Initialisiert fame mit v.Standing()
        yield return new("chronicle",business,"Hofchronik und Ansehen","Auszeichnungen, Jahresseiten und Stammkunden",  // ↳ Gibt new("chronicle",business,"Hofchronik und… als nächsten Wert aus
            $"Ansehen {fame.Points} · {fame.Title}. {fame.Honours} von {fame.Total} Auszeichnungen eingetragen. Jede Auszeichnung steht einmal mit Tag und Beleg in der Chronik. Es gibt keine Pflichtaufgaben. {v.ShowDate()}",  // ↳ Übergibt $"Ansehen {fame.Points} · {fame.Title}.…
            "","Hofchronik öffnen",Destination.ShowChronicle);  // ↳ Übergibt ""
        var week=v.Earnings(7);  // ↳ Initialisiert week mit v.Earnings(7)
        var outlook=v.Forecast();  // ↳ Initialisiert outlook mit v.Forecast()
        yield return new("enterprise",business,"Betriebsrechnung","Deckungsbeitrag, Ergebnis, Bilanz und Prognose",  // ↳ Gibt new("enterprise",business… als nächsten Wert aus
            $"Ergebnis der letzten 7 Tage {Euro.Show(week.Result,true)} bei {Euro.Show(week.Revenue)} Erlös. "+  // ↳ Übergibt $"Ergebnis der letzten 7 Tage {Euro.Show…
            (outlook.Closing>0?$"Ohne Verkauf endet der Hof am Abend von Tag {outlook.Closing}. ":  // ↳ In der Sanierung mit Betriebsaufgabe zuerst das Ende des Hofs (BP-072.06).
            outlook.Short is {} tight?$"Ohne Verkauf fehlen am Abend von Tag {tight.Day} {Euro.Show(-tight.Low)} für feste Zahlungen. ":  // ↳ Sonst der erste Engpass.
                $"Ohne Verkauf blieben bis Tag {outlook.Last} {Euro.Show(outlook.Low)} in der Kasse. ")+  // ↳ Setzt Entries fort
            "Je Produkt siehst du den Grund für Gewinn oder Verlust. Die Rechnung liest nur deine Buchungen.",  // ↳ Setzt Entries fort
            "","Betrieb öffnen",Destination.ShowEnterprise);  // ↳ Übergibt ""
        yield return new("inventory",trade,"Vorräte finden","Lagerorte und Reservierungen",  // ↳ Gibt new("inventory",trade,"Vorräte finden"… als nächsten Wert aus
            "Suche eine Ware und prüfe, welche Menge noch frei ist.","","Vorräte öffnen",Destination.ShowInventory);  // ↳ Übergibt "Suche eine Ware und prüfe, welche Menge…
        yield return new("plans",trade,"Touren wiederholen","Liefervorlagen",  // ↳ Gibt new("plans",trade,"Touren wiederholen"… als nächsten Wert aus
            "Bewahre eine geeignete Zusammenstellung auf und prüfe sie vor einer neuen Fahrt.","","Pläne öffnen",Destination.ShowPlans);  // ↳ Übergibt "Bewahre eine geeignete Zusammenstellung…
        yield return new("buyers",trade,"Haushalte beliefern","Kunden im Dorf",  // ↳ Gibt new("buyers",trade,"Haushalte beliefern"… als nächsten Wert aus
            "Vergleiche den Bedarf der Abnehmer vor der Auswahl der Ware.","","Haushalte öffnen",Destination.ShowBuyers);  // ↳ Übergibt "Vergleiche den Bedarf der Abnehmer vor…
        yield return new("dispatch",trade,"Verkaufswege prüfen","Chargen und Absatz",  // ↳ Gibt new("dispatch",trade,"Verkaufswege prüfen"… als nächsten Wert aus
            "Ermittle, wie du vorhandene Produkte absetzen kannst.",gap,"Wege prüfen",Destination.ShowDispatch,Discover:true);  // ↳ Übergibt "Ermittle, wie du vorhandene Produkte…
        yield return new("slips",trade,"Lieferbelege","Abgeschlossene Transporte",  // ↳ Gibt new("slips",trade,"Lieferbelege"… als nächsten Wert aus
            "Verfolge, was verkauft oder umgelagert wurde.","","Belege öffnen",Destination.ShowSlips);  // ↳ Übergibt "Verfolge, was verkauft oder umgelagert…
        yield return new("zones",garden,"Beete gruppieren","Beete auf dem Hof",  // ↳ Gibt new("zones",garden,"Beete gruppieren"… als nächsten Wert aus
            "Speichere zusammengehörige Beete, um mehrere auf einmal zu bearbeiten.",v.F.Tiles.Count==0?"Lege zuerst ein Beet an.":"","Zone auswählen",Destination.ShowZones,Discover:true);  // ↳ Übergibt "Speichere zusammengehörige Beete, um…
        string waterLock=v.S.Water.Quality==null?"Beginne zuerst die Wasserbilanz.":"";  // ↳ Initialisiert waterLock mit je nach v.S.Water.Quality==null entweder "Beginne zuerst… oder ""
        yield return new("probe",business,"Wasser messen","Wasserbilanz und Quelle",  // ↳ Gibt new("probe",business,"Wasser messen"… als nächsten Wert aus
            "Vergleiche einfache Proben mit der Labormessung und prüfe die Salzlast.",waterLock,"Proben öffnen",Destination.ShowProbe,Discover:true);  // ↳ Übergibt "Vergleiche einfache Proben mit der…
        yield return new("soil",garden,"Salz am Beet","Bodenwerte aus dem Wasserbuch",  // ↳ Gibt new("soil",garden,"Salz am Beet"… als nächsten Wert aus
            "Vergleiche die Leitfähigkeit mit dem Grenzwert der jeweiligen Kultur.",waterLock,"Boden prüfen",Destination.ShowSoil,Discover:true);  // ↳ Übergibt "Vergleiche die Leitfähigkeit mit dem…
        yield return new("balance",business,"Wasserbilanz","Herkunft und Kosten",  // ↳ Gibt new("balance",business,"Wasserbilanz"… als nächsten Wert aus
            "Untersuche, wie viel Wasser eingesetzt wurde und was darin steckt.",waterLock,"Bilanz ansehen",Destination.ShowBalance);  // ↳ Übergibt "Untersuche, wie viel Wasser eingesetzt…
        yield return new("search",business,"Direkt zum Ziel","Hofsuche und Wissenssuche",  // ↳ Gibt new("search",business,"Direkt zum Ziel"… als nächsten Wert aus
            "Finde Orte, Personen, Tätigkeiten und Begriffe über ihren Namen.","","Hofsuche öffnen",Destination.ShowSearch);  // ↳ Übergibt "Finde Orte, Personen, Tätigkeiten und…
        yield return new("paper",business,"Talbote lesen","Wetter und Marktbericht",  // ↳ Gibt new("paper",business,"Talbote lesen"… als nächsten Wert aus
            "Beziehe Wetter und Handel in die Tagesplanung ein.","","Talboten lesen",Destination.ShowPaper);  // ↳ Übergibt "Beziehe Wetter und Handel in die…
        yield return new("graphics",business,"Bild und Leistung","Persönliche Darstellung",  // ↳ Gibt new("graphics",business,"Bild und… als nächsten Wert aus
            "Stimme die Darstellung auf dein Gerät ab.","","Darstellung öffnen",Destination.ShowGraphics);  // ↳ Übergibt "Stimme die Darstellung auf dein Gerät ab…
        yield return new("shed",projects,"Lager erweitern","Eigener Bauplatz",  // ↳ Gibt new("shed",projects,"Lager erweitern"… als nächsten Wert aus
            "Ein Schuppen schafft mehr Plätze und kann für die Kühlung ausgebaut werden.","","Schuppen planen",Destination.Build,Plan:"shed");  // ↳ Übergibt "Ein Schuppen schafft mehr Plätze und kann…
        yield return new("paths",projects,"Wege und Zäune","Freie Strecke",  // ↳ Gibt new("paths",projects,"Wege und Zäune"… als nächsten Wert aus
            "Verbinde wichtige Orte und lasse Zugänge für deine Leute frei.","","Weg planen",Destination.Build,Plan:"path");  // ↳ Übergibt "Verbinde wichtige Orte und lasse Zugänge…
        yield return new("lighting",projects,"Hof beleuchten","Freier Standort",  // ↳ Gibt new("lighting",projects,"Hof beleuchten"… als nächsten Wert aus
            "Hofleuchten helfen bei der Orientierung in der Dämmerung.","","Leuchte planen",Destination.Build,Plan:"lamp");  // ↳ Übergibt "Hofleuchten helfen bei der Orientierung…
        yield return new("pots",projects,"Pflanzkübel aufstellen","Kübel aus dem Fachmarkt",  // ↳ Gibt new("pots",projects,"Pflanzkübel… als nächsten Wert aus
            "Gestalte deinen Hof mit beweglichen Pflanzen.","","Fachmarkt öffnen",Destination.ShowPots);  // ↳ Übergibt "Gestalte deinen Hof mit beweglichen…
        yield return new("lasur",projects,"Haus gestalten","Eigenes Landhaus",  // ↳ Führt zur vorhandenen Hausinstanz des aktuellen Hofs.
            "Drehe die Ansicht zur gewählten Hausseite und vergleiche die Holzfarben. Ein Seitenwechsel verwirft den Entwurf.",  // ↳ Die Anleitung trennt Vorschau und Kauf.
            "","Landhaus ansehen",Destination.Inspect,v.Home.Id);  // ↳ Öffnet das eigene Haus.
        yield return new("hausbau",projects,"Eigenheim bauen","Haus nach eigenem Grundriss",  // ↳ Eintrag zum Hausbau (BP-021.25), anders benannt als der Treffer „Hausbau“ der Hofsuche.
            v.OwnHouse is {House:{} home}?$"Dein Eigenheim hat {(home.RoomCount==1?"1 Raum":$"{home.RoomCount} Räume")} auf {home.Cells.Count} m². Beim Umbau kostet nur Neues.":  // ↳ Stand des gebauten Hauses.
                $"Wände kosten {Euro.Show(HouseCatalog.WallPrice)} je Meter mit Grundputz, Türen {Euro.Show(HouseCatalog.DoorPrice)}, Fenster {Euro.Show(HouseCatalog.WindowPrice)}. Dazu {HouseCatalog.Floors.Length} Böden, {HouseCatalog.Coverings.Length} Wandbeläge und {HouseCatalog.Roofs.Length} Dächer je m².",  // ↳ Preise und Auswahl vor dem ersten Bau.
            "",v.OwnHouse==null?"Hausbau öffnen":"Eigenheim umbauen",Destination.ShowHouseBuild);  // ↳ Planen ist immer möglich, Sperrgründe nennt der Voranschlag.
        var terrace=v.S.Sites.FirstOrDefault(b=>b.Kind=="terrace"&&b.Owner==0);  // ↳ Bietet auch vor dem ersten Bau einen echten Einstieg.
        yield return new("stuhl",projects,"Stühle und Schirm gestalten","Gartenterrasse",  // ↳ Ein gemeinsamer Einstieg führt zu den Teilen der eigenen Terrasse.
            "Wähle Sitzfläche oder Gestell am Stuhl, Stoff oder Mast am Schirm. Probiere Farben vor dem Bezahlen aus.","",  // ↳ Es erfolgt keine automatische Übernahme.
            terrace==null?"Terrasse planen":"Terrasse ansehen",terrace==null?Destination.Build:Destination.Inspect,terrace?.Id??0,Plan:terrace==null?"terrace":"");  // ↳ Verweist auf das Bauwerk oder die zugehörige Planung.
        // Fenster seit 1.6 mit eigenem Hilfethema. F1 und Hilfeband erklären dort das Fenster statt der allgemeinen Hilfe (BP-136.01).
        // Die Titel weichen von den Treffern der Hofsuche ab, damit dort Fenster und Möglichkeit unterscheidbar bleiben.
        yield return new("story",business,"Talgeschichte und Meisterbrief","Briefe und Anliegen aus dem Dorf",  // ↳ Eintrag zur Talgeschichte (BP-094.14) mit dem Meisterbrief (BP-094.15).
            "Zwanzig Kapitel erzählen die ersten fünf Jahre. Jeder Brief nennt drei Anliegen. Lesen, Zeigen und Überspringen kosten nichts.",  // ↳ Was das Fenster bietet und dass es nichts bucht, seit BP-094.18 mit dem fünften Jahr.
            v.StoryOpened==0?v.StoryWaiting():"","Talgeschichte öffnen",Destination.ShowStory);  // ↳ Vor dem ersten Kapitel nennt der Kern, wann es beginnt oder dass die Geschichte aus ist.
        yield return new("events",trade,"Feste und Markttage","Dorfkalender mit Gästen von auswärts",  // ↳ Eintrag zum Dorfkalender (BP-088.01).
            "An Festen, Markttagen und beim Wanderhändler verdienen die Haushalte mehr. Unter „Gefragt“ stehen die Waren, die dann stärker gefragt sind.",  // ↳ Nutzen eines Termins für den Verkauf.
            v.VillageLife?"":"Feste, Markttage und Besuche gibt es auf Höfen mit dem neuen Dorfplatz.","Dorfkalender öffnen",Destination.ShowCalendar);  // ↳ Ältere Ortsanlagen ohne Dorfplatz haben keine Termine.
        yield return new("friends",business,"Freundschaft pflegen","Plaudern und Geschenke",  // ↳ Eintrag zu den Freunden im Dorf (BP-058.01).
            "Mit jeder Person aus dem Dorf plauderst du einmal am Tag und schenkst ihr Erzeugnisse aus dem Hoflager. Jede neue Stufe kommt mit einem Brief.",  // ↳ Was Plaudern und Schenken bringen.
            "","Freunde im Dorf öffnen",Destination.ShowFriends);  // ↳ Das Fenster steht jedem Hof offen.
        yield return new("boerse",trade,"Kurse und Marktmeldungen","Börse im Tal",  // ↳ Eintrag zur Börse im Tal (BP-066.11).
            "Jede Ware hat einen Kurs, der sich jede Nacht bewegt. Er bestimmt die Nachfrage am Markt und damit Marktpreis, Gebote am Hofstand und Anfragen.",  // ↳ Wirkung des Kurses auf die Verkaufswege.
            "","Börse öffnen",Destination.ShowExchange);  // ↳ Auf älteren Höfen schaltet das Fenster die Börse erst ein.
        yield return new("rivals",trade,"Konkurrenz am Regionalmarkt","Nachbarhöfe am Markt",  // ↳ Eintrag zu den Nachbarhöfen (BP-086.02).
            "Drei Nachbarbetriebe reagieren auf deine Verkäufe. Sie verkaufen am Hoftor an Haushalte und am Regionalmarkt, wo jede Lieferung den Preis senkt.",  // ↳ Reaktion, Verkauf an Haushalte und Wirkung auf den Marktpreis (BP-086.03).
            "","Nachbarhöfe öffnen",Destination.ShowRivals);  // ↳ Ohne Börse erklärt das Fenster, wie die Betriebe an den Markt kommen.
        yield return new("umland",business,"Streifzug ins Umland","Wanderweg am Grundstücksrand",  // ↳ Eintrag zum Umland (BP-093.01).
            "Je nach Ort und Jahreszeit sammelst oder angelst du. Jeden Ort besuchst du einmal am Tag, die Funde kommen mit Güte und Frist ins Lager.",  // ↳ Was ein Streifzug bringt.
            "","Umland öffnen",Destination.ShowOutskirts);  // ↳ Sperrgründe nennt das Fenster je Ort.
        // Mischkultur und Sitzplatzberatung haben ebenfalls ein gleichnamiges Hilfethema (BP-136.01).
        var mixable=v.F.Tiles.Where(t=>t.Crop==""&&!v.Player.Jobs.Any(j=>j.Id==t.Id&&j.Tool=="sow"))  // ↳ Leere Beete ohne geplante Aussaat wie beim Aussäen.
            .Select(t=>v.By(t.Id)).FirstOrDefault(b=>b is {Kind:"bed",Owner:0});  // ↳ Nur eigene Freilandbeete bieten im Beetfenster „Mischkultur“ an.
        bool beds=v.S.Sites.Any(b=>b is {Kind:"bed",Owner:0});  // ↳ Unterscheidet einen Hof ohne Beet von einem mit lauter bepflanzten Beeten.
        yield return new("mixed",garden,"Beet in Bereiche teilen","Mischkultur auf einem leeren Beet",  // ↳ Eintrag zur Mischkultur (BP-031.04).
            "Eine gerade Linie teilt das Beet. Jeder Bereich bekommt eigene Saat, eigenes Wasser und eine eigene Ernte, der Rand bleibt gemeinsam.",  // ↳ Was die Teilung bewirkt.
            mixable!=null?"":beds?"Alle eigenen Beete sind bepflanzt. Teile ein Beet nach der Ernte oder lege ein neues an.":"Lege zuerst ein Beet an.",  // ↳ Ohne leeres Beet nennt der Eintrag den Weg dorthin.
            mixable!=null?"Mischkultur öffnen":"Beete planen",Destination.ShowMixed,mixable?.Id??0);  // ↳ Ohne leeres Beet führt das Ziel zur Beetplanung.
        yield return new("retreat",projects,"Sitzplatz vorschlagen lassen","Kostenlose Vorschau mit Weg und Schatten",  // ↳ Eintrag zur Sitzplatzberatung (BP-021.08).
            "Beschreibe einen Wunsch wie „schattig bis 55 €“. Die Beratung zeigt bis zu drei Lagen mit Weg vom Haus, Schatten und Preis. Erst der Bau kostet Geld.",  // ↳ Vorschau und Bau sind getrennt.
            "","Sitzplatz gestalten",Destination.ShowSeats);  // ↳ Ohne freie Fläche nennt das Fenster selbst den Grund.
        // Wetterstation, Regenmesser, Bodenarten und Ortsentwicklung erklärten mit F1 bisher Talbote, Gießen oder Dorfanfragen (BP-136.01).
        yield return new("sky",garden,"Wetter am Hof messen","Eigene Station neben der Talprognose",  // ↳ Eintrag zur Wetterstation (BP-103.17).
            $"Der Talbote sagt das Wetter für das ganze Tal an. Eine Station für {Euro.Show(WeatherStation.Price)} misst jeden Abend am gewählten Standort und zeigt, wie stark die Ansage dort abweicht.",  // ↳ Was die eigene Messung bringt, Preis aus dem Kern.
            "","Wetterstation öffnen",Destination.ShowSky);  // ↳ Die Talprognose steht jedem Hof offen, Kauf und Umstellen nennen ihre Sperrgründe im Fenster.
        yield return new("rain",garden,"Regenschatten messen","Zwei Becher für Freiland und Traufe",  // ↳ Eintrag zu den Regenmessern (BP-103.14).
            $"Unter Dachüberständen und hinter Häusern kommt bei Wind nur ein Teil des Regens an. Zwei Regenmesser für {Euro.Show(RainGauges.Price)} zeigen den Unterschied, auch an einem Beet.",  // ↳ Was der Vergleich zeigt, Preis aus dem Kern.
            "","Regenmesser öffnen",Destination.ShowRainGauges);  // ↳ Kauf, Umstellen und Ablesen nennen ihre Sperrgründe im Fenster.
        bool ground=v.SoilPlotsExist;  // ↳ Eigene Freilandbeete wie in der Liste der Bodenarten, ohne Hochbeete.
        yield return new("bodenart",garden,"Boden der Beete vergleichen","Sandflächen mit Bentonit verbessern",  // ↳ Eintrag zu den Bodenarten (BP-040.07). Das Thema „soil“ erklärt die Salzbelastung.
            $"Sand trocknet schneller als Lehm. Bentonit für {Euro.Show(BentoniteSoil.CellPrice)} je m² wirkt nur auf die Sandfelder der gewählten Fläche und bleibt im Boden.",  // ↳ Wirkung, Preis und Grenze der Gabe.
            ground?"":"Lege zuerst ein Beet im Freiland an.",ground?"Bodenarten öffnen":"Beete planen",Destination.ShowSoilTypes);  // ↳ Ohne Freilandbeet führt das Ziel wie bei der Mischkultur zur Beetplanung.
        yield return new("settlement",business,"Zuzug ins Marktviertel","Wohnplätze, Nachfrage und Bewohner",  // ↳ Eintrag zur Ortsentwicklung (BP-058.13).
            "Drei Tagesabschlüsse in Folge mit mindestens 50 Punkten bringen ein Haus. Kulturen, Obstbäume, Teich, Terrasse und Hofkäufe zählen, die Ausweisung begrenzt den Zuzug.",  // ↳ Wie das Viertel wächst und was es begrenzt.
            "","Ortsentwicklung öffnen",Destination.ShowSettlement);  // ↳ Das Marktviertel gibt es auf jedem Hof.
        // Die Betriebsübersicht erklärte mit F1 bisher den Arbeitsplan (BP-136.01).
        yield return new("farm",business,"Betrieb im Überblick","Bereiche, Tagesstand und Ausbau",  // ↳ Eintrag zur Betriebsübersicht „Dein Betrieb“, Taste K.
            "Die Übersicht zeigt Ställe, Küchen, Teiche, Bienenstände und Offenställe mit ihrem wichtigsten Hinweis, dazu was heute ansteht und den Saldo des Tages.",  // ↳ Was das Fenster zeigt.
            "","Betrieb öffnen",Destination.Farm);  // ↳ Dasselbe Ziel wie „Zum Betrieb“ beim Dorfsee, das Fenster steht jedem Hof offen.
        yield return new("karte",business,"Gegend erkunden","Gebiete hinter dem Hofrand",  // ↳ Eintrag zur Landkarte (BP-012.01), anders benannt als der Treffer „Landkarte“ der Hofsuche.
            "Rings um den Hof liegt die Gegend im Nebel. Jeder Gang deckt ein Gebiet am Rand des Bekannten auf, mit Landschaft, Flurnamen, Funden und manchmal einem Ort.",  // ↳ Was das Erkunden bringt.
            "","Landkarte öffnen",Destination.ShowLandMap);  // ↳ Sperrgründe nennt das Fenster je Gebiet.
        // Die Ego-Ansicht hatte kein Hilfethema, F1 zeigte dort die ersten Schritte der Hofansicht (BP-136.01).
        yield return new("ego",business,"Ego-Ansicht","Aus den Augen der Hofperson gehen und arbeiten",  // ↳ Eintrag zur Ego-Ansicht (BP-100.03), Name wie im Kameramenü.
            Explanation.Keyed("Gehe mit {up}, {left}, {down} und {right} selbst über den Hof und klicke am Fadenkreuz. Fenster, Handgriffe und Aufträge sind dieselben wie in der Hofansicht."),  // ↳ Was sich ändert und was gleich bleibt, mit den belegten Tasten (BP-105.07).
            "","Zur Ego-Ansicht",Destination.Ego);  // ↳ Die Ansicht steht auf jedem Hof offen und gehört nicht zum Spielstand.
        yield return new("projekt",business,"Dorfprojekte unterstützen","Vorhaben des Dorfrats mit Gaben vom Hof",  // ↳ Eintrag zum Fenster „Dorfprojekt“ (BP-088.05), hinten angefügt, damit die Folge der übrigen Einträge bleibt.
            "Der Dorfrat ruft über drei Jahre sieben Vorhaben aus. Mit Geld aus der Hofkasse und Ware aus dem Hoflager baut das Dorf sie, jedes wirkt danach dauerhaft.",  // ↳ Was Gaben bringen.
            v.VillageLife?"":"Dorfprojekte gibt es auf Höfen mit dem neuen Dorfplatz.","Dorfprojekt öffnen",Destination.ShowProject);  // ↳ Ältere Ortsanlagen ohne Dorfplatz haben keine Dorfprojekte.
        yield return new(FestTasks.Tool,business,"Beim Fest mitmachen","Aufgabe am Jahreszeitenfest mit Ware vom Hof",  // ↳ Eintrag zum Fenster „Beim Fest mitmachen“ (BP-088.06), hinten angefügt wie das Dorfprojekt.
            "An jedem Jahreszeitenfest ruft ein Haushalt eine kleine Aufgabe aus, etwa das Kürbiswiegen im Herbst. Mitmachen kostet Zeit und Ware aus dem Hoflager und bringt Freundschaft, aber kein Geld.",  // ↳ Was das Mitmachen kostet und bringt.
            v.VillageLife?"":"Jahreszeitenfeste gibt es auf Höfen mit dem neuen Dorfplatz.","Fest öffnen",Destination.ShowFest);  // ↳ Das Fenster steht auch ohne Fest offen und zeigt dann das nächste.
    }  // ↳ Ende von Entries

    // Nur lesen: Die Beschreibung legt kein Hauptbuch an und ändert keinen Spielstand.
    static Opportunity Chain(Valley v){  // ↳ Definiert Chain mit Rückgabetyp Opportunity
        string headline=v.ChainHeadline(),storm=v.StormHeadline(),heat=v.HeatWaveHeadline();  // ↳ Legt headline, storm, heat vom Typ string an
        return new("chain",business,"Wirkungsketten","Wetter, Wasser, Ernte, Markt und Kundschaft",  // ↳ Liefert eine neue Instanz mit ("chain",business,"Wirkungsketten","Wetter…
            v.DryRule==0&&v.WetRule==0&&v.FrostRule==0?"Die Regeln „Trockenperioden“, „Dauerregen“ und „Spätfrost“ sind aus. Das Hofbuch zeigt den Verlauf, er hat aber keine Folgen.":  // ↳ Übergibt v.DryRule==0&&v.WetRule==0&&v.FrostRule=…
            headline!=""?headline+". Das Hofbuch zeigt alle zwölf Glieder mit ihren heutigen Werten.":  // ↳ Verknüpft die Teilausdrücke mit !=
            storm!=""?storm+". Das Hofbuch zeigt die Kette Starkregen und Hagel mit ihren heutigen Werten.":  // ↳ Verknüpft die Teilausdrücke mit !=
            heat!=""?heat+". Das Hofbuch zeigt die Kette Hitze mit Verdunstung, Bodenfeuchte und Wasserbedarf.":  // ↳ Verknüpft die Teilausdrücke mit !=
            "Je zwölf Glieder vom Wetter bis zu den Geschäftsbeziehungen. Zurzeit wirkt keine Trockenheit, keine Nässe und kein Spätfrost.",  // ↳ Vervollständigt den Rückgabewert von Chain
            "","Wirkungskette öffnen",Destination.Chain);  // ↳ Übergibt ""
    }  // ↳ Ende von Chain

    static Opportunity Sowing(Valley v,Tile? empty,bool hasSeed){  // ↳ Definiert Sowing mit Rückgabetyp Opportunity
        return new("sow",garden,"Aussäen","Freies Beet und Saatgut","Pflanzenart und Abstand wählen. Der Saatbedarf hängt vom Abstand ab. Erst der Arbeitsgang verbraucht die Saat.",  // ↳ Liefert eine neue Instanz mit ("sow",garden,"Aussäen","Freies Beet und…
            empty==null?"Lege ein Beet an oder schließe die laufende Ernte ab.":!hasSeed?"Kaufe zuerst eine Saatportion im Handel.":"",  // ↳ Übergibt empty==null?"Lege ein Beet an oder…
            empty==null?"Beet planen":hasSeed?"Saatgut wählen":"Saatgut einkaufen",  // ↳ Übergibt empty==null?"Beet planen":hasSeed?"Saatgut…
            empty==null?Destination.Bed:hasSeed?Destination.Seeds:Destination.Market,empty?.Id??0,Discover:true);  // ↳ Übergibt empty==null?Destination…
    }  // ↳ Ende von Sowing

    static Opportunity Watering(Valley v){  // ↳ Definiert Watering mit Rückgabetyp Opportunity
        var dry=v.F.Tiles.FirstOrDefault(t=>v.S.Water.Need(t)>0&&!v.Game.Wet(t)&&!v.Player.Jobs.Any(j=>j.Id==t.Id&&j.Tool=="water"));  // ↳ Initialisiert dry mit den ersten Treffer oder den Standardwert aus v.F.Tiles
        bool water=v.S.Water.Can+v.S.Water.Well>0;  // ↳ Initialisiert water mit v.S.Water.Can+v.S.Water.Well>0
        return new("water",garden,"Gezielt gießen","Kanne und Brunnen",  // ↳ Liefert eine neue Instanz mit ("water",garden,"Gezielt gießen","Kanne…
            dry==null?"Unter freiem Himmel wirkt auch Regen. Unter Glas bleibt die Kultur auf deine Wassergabe angewiesen.":  // ↳ Übergibt dry==null?"Unter freiem Himmel wirkt auch…
            $"{Valley.Content.Goods[dry.Crop].Name} braucht noch {Measures.Show(Irrigation.Missing(dry),Unit.Litre)}. Wähle die genaue Menge oder lass die Kanne nur den Bedarf decken.",  // ↳ Vervollständigt den Rückgabewert von Watering
            dry==null?"Kein unversorgtes Beet ohne Auftrag.":!water?"Brunnen und Kanne sind leer. Nachts fließt Wasser nach.":"",  // ↳ Übergibt dry==null?"Kein unversorgtes Beet ohne…
            dry==null?"Feuchtekarte":water?"Gießen einstellen":"Ausruhen planen",  // ↳ Übergibt dry==null?"Feuchtekarte":water?"Gießen…
            dry==null?Destination.Map:water?Destination.Water:Destination.Sleep,dry?.Id??0);  // ↳ Übergibt dry==null?Destination…
    }  // ↳ Ende von Watering

    static Opportunity Harvest(Valley v){  // ↳ Definiert Harvest mit Rückgabetyp Opportunity
        var ripe=v.F.Tiles.FirstOrDefault(t=>t.Ready&&!v.CrossProtected(t)&&!v.Player.Jobs.Any(j=>j.Id==t.Id&&j.Tool is "harvest" or "save_seed"));  // ↳ Die Erntehilfe darf keine bestäubte Mutterpflanze ansteuern.
        return new("harvest",garden,"Ernten","Reife Kultur und Platz im Lager",  // ↳ Liefert eine neue Instanz mit ("harvest",garden,"Ernten","Reife Kultur…
            $"Freier Platz · {v.Capacity-v.Stock} Stück. Wähle eine reife Kultur und prüfe Menge und Qualität im Lager.",  // ↳ Übergibt $"Freier Platz · {v.Capacity-v.Stock}…
            ripe==null?"Kein erntereifes Beet ohne Auftrag.":v.Stock>=v.Capacity?"Das Lager ist voll.":"",  // ↳ Übergibt ripe==null?"Kein erntereifes Beet ohne…
            ripe==null?"Wachstumskarte":v.Stock>=v.Capacity?"Lager prüfen":"Erntewerkzeug",  // ↳ Übergibt ripe==null?"Wachstumskarte":v.Stock>=v…
            ripe==null?Destination.Map:v.Stock>=v.Capacity?Destination.Goods:Destination.Harvest,ripe?.Id??0);  // ↳ Übergibt ripe==null?Destination.Map:v.Stock>=v…
    }  // ↳ Ende von Harvest

    static Opportunity SeedCollection(Valley v){  // ↳ Definiert SeedCollection mit Rückgabetyp Opportunity
        var pod=v.F.Tiles.FirstOrDefault(v.SeedReady);  // ↳ Initialisiert pod mit den ersten Treffer oder den Standardwert aus v.F.Tiles
        return new("seed",garden,"Eigenes Saatgut","Samenreife Hülsen","Reife Erbsen oder Bohnen zwei Nächte stehen lassen. Entscheide zwischen Frischverkauf und eigener Saat.",  // ↳ Liefert eine neue Instanz mit ("seed",garden,"Eigenes Saatgut"…
            pod==null?"Noch keine samenreifen Hülsen.":"",pod==null?"Anbau nachlesen":"Zum Beet",pod==null?Destination.Library:Destination.Inspect,pod?.Id??0,Discover:true);  // ↳ Übergibt pod==null?"Noch keine samenreifen Hülsen…
    }  // ↳ Ende von SeedCollection

    // Opens with the first own seed. The window itself stays readable before that.
    static Opportunity Breeding(Valley v){  // ↳ Definiert Breeding mit Rückgabetyp Opportunity
        var book=v.BreedingRecord();  // ↳ Initialisiert book mit v.BreedingRecord()
        var flower=v.F.Tiles.FirstOrDefault(t=>Valley.SeedCrop(t.Crop)&&v.InBloom(t)&&v.PollenDonors(t).Any(d=>d.Check.Ok));  // ↳ Initialisiert flower mit den ersten Treffer oder den Standardwert aus v.F.Tiles
        int lots=v.SeedLines().Count(l=>l.Seeds>0);  // ↳ Initialisiert lots mit v.SeedLines().Count(l=>l.Seeds>0)
        return new("breeding",garden,"Züchten und Saatgutbank","Eigene Saat von Erbse oder Buschbohne",  // ↳ Liefert eine neue Instanz mit ("breeding",garden,"Züchten und…
            book.Lines==0?"Handelssaat ist Hybridsaat: Ihre Nachkommen fallen verschieden aus. Lies die besten Linien aus, bis eine Sorte stabil ist und einen Namen tragen darf.":  // ↳ Übergibt book.Lines==0?"Handelssaat ist Hybridsaat:…
            $"{book.Lines} Linien im Zuchtbuch, {lots} Saatposten mit Vorrat, {book.Named} Hofsorten."+  // ↳ Verknüpft die Teilausdrücke mit +
            (flower!=null?$" Beet {flower.Id} blüht heute und lässt sich kreuzen.":  // ↳ Vervollständigt den Rückgabewert von Breeding
            v.VarietyPair() is {} pair?$" Beet {pair.A.Id} und Beet {pair.B.Id} tragen verschiedene Saat. Der Beetvergleich mit der Frage Sorte misst den Unterschied.":  // ↳ Ruft v.VarietyPair auf
            " Wähle den Saatposten für die nächste Aussaat, verfolge Merkmale und Stammbaum."),  // ↳ Vervollständigt den Rückgabewert von Breeding
            book.Lines==0?"Gewinne zuerst eigenes Saatgut: reife Erbsen oder Buschbohnen zwei Nächte stehen lassen und am Beet die Saat nehmen.":"",  // ↳ Übergibt book.Lines==0?"Gewinne zuerst eigenes…
            "Saatgutbank öffnen",Destination.ShowSeedBank,flower?.Id??0,Discover:true);  // ↳ Übergibt "Saatgutbank öffnen"
    }  // ↳ Ende von Breeding

    static Opportunity Assistant(Valley v){  // ↳ Definiert Assistant mit Rückgabetyp Opportunity
        return new("staff",trade,"Mira einsetzen","Tagesschicht gebucht",  // ↳ Liefert eine neue Instanz mit ("staff",trade,"Mira einsetzen"…
            $"Eine Schicht kostet {Euro.Show(Valley.ShiftCost)}. Mira kann heute noch {(v.Shift?Math.Max(0,4-v.S.Trips):4)} Marktwege übernehmen.",  // ↳ Übergibt $"Eine Schicht kostet {Euro.Show(Valley…
            !v.Shift?"Buche bei Bedarf eine Schicht im Handel.":v.S.Trips>=4?"Heute sind alle vier Wege belegt.":"","Handel öffnen",Destination.Market,Discover:true);  // ↳ Übergibt !v.Shift?"Buche bei Bedarf eine Schicht im…
    }  // ↳ Ende von Assistant

    static Opportunity Employees(Valley v){  // ↳ Definiert Employees mit Rückgabetyp Opportunity
        int n=v.Crew.Count();  // ↳ Initialisiert n mit v.Crew.Count()
        return new("crew",business,"Personal einstellen","Angestellte für Pflege und Ernte",  // ↳ Liefert eine neue Instanz mit ("crew",business,"Personal einstellen"…
            n==0?$"{v.Applicants.Count} Bewerbungen liegen vor. Aushilfen buchst du schichtweise, feste Verträge laufen nach Wochenplan. Der Lohn wird beim Schichtbeginn gebucht.":  // ↳ Ohne Beschäftigte zählt jede Person, die gerade im Tal ist (BP-025.18).
            $"{n} von {Valley.CrewLimit} Stellen besetzt. Heute {Euro.Show(v.WagesToday)} Lohn gebucht. {v.OpenStaffTasks().Count(t=>t.Holder=="")} Hofarbeiten sind offen.",  // ↳ Vervollständigt den Rückgabewert von Employees
            "","Personal öffnen",Destination.Staff);  // ↳ Übergibt ""
    }  // ↳ Ende von Employees

    static Site? Owned(Valley v,string plan)=>v.S.Sites.Find(x=>x.Kind==plan&&x.Owner==0);  // ↳ Owned liefert v.S.Sites.Find(x=>x.Kind==plan&&x.Owner==0…

    static Opportunity Facility(Valley v,string plan,string label,Destination go,string action){  // ↳ Definiert Facility mit Rückgabetyp Opportunity
        var site=Owned(v,plan);  // ↳ Initialisiert site mit Owned(v,plan)
        var spec=Spec.All[plan];  // ↳ Initialisiert spec mit Spec.All[plan]
        var missing=spec.Price-v.F.Money;  // ↳ Initialisiert missing mit spec.Price-v.F.Money
        return new(plan,projects,label,spec.Name+" auf deinem Hof",spec.Benefit+" Grundpreis · "+Euro.Show(spec.Price)+".",  // ↳ Liefert eine neue Instanz mit (plan,projects,label,spec.Name+" auf…
            site!=null?"":spec.Name+" fehlt."+(missing>0?" Für den Grundpreis fehlen "+Euro.Show(missing)+".":""),  // ↳ Übergibt site!=null?"":spec.Name+" fehlt."+…
            site==null?"Standort planen":action,site==null?Destination.Build:go,site?.Id??0,plan,true);  // ↳ Übergibt site==null?"Standort planen":action
    }  // ↳ Ende von Facility

    static Opportunity Cooling(Valley v){  // ↳ Definiert Cooling mit Rückgabetyp Opportunity
        var shed=Owned(v,"shed");  // ↳ Initialisiert shed mit Owned(v,"shed")
        var chilled=v.S.Sites.Find(b=>b.Owner==0&&b.Kind=="shed"&&v.Cold(b.Id)!=null);  // ↳ Initialisiert chilled mit v.S.Sites.Find(b=>b.Owner==0&&b.Kind=…
        return new("cool",projects,"Kühlkette","Kühlzelle eingerichtet",  // ↳ Liefert eine neue Instanz mit ("cool",projects,"Kühlkette","Kühlzelle…
            "Ein Geräteschuppen schafft Lagerplatz. Eine zusätzliche Kühlzelle verlängert die Haltbarkeit geeigneter Chargen und braucht Strom.",  // ↳ Übergibt "Ein Geräteschuppen schafft Lagerplatz.…
            shed==null?$"Geräteschuppen fehlt · ab {Euro.Show(Spec.All["shed"].Price)}.":chilled==null?"Im Schuppen fehlt die Kühlzelle.":"",  // ↳ Übergibt shed==null?$"Geräteschuppen fehlt · ab…
            shed==null?"Schuppen planen":"Kühltechnik",shed==null?Destination.Build:Destination.Cold,(chilled??shed)?.Id??0,"shed",true);  // ↳ Übergibt shed==null?"Schuppen planen":"Kühltechnik"
    }  // ↳ Ende von Cooling

    static Opportunity Fishing(Valley v){  // ↳ Definiert Fishing mit Rückgabetyp Opportunity
        var lake=v.S.Sites.Find(b=>b.Kind=="lake");  // ↳ Initialisiert lake mit v.S.Sites.Find(b=>b.Kind=="lake")
        return new("lake",business,"Angeln am Dorfsee","Eigene Angel",  // ↳ Liefert eine neue Instanz mit ("lake",business,"Angeln am Dorfsee"…
            $"Angel {Euro.Show(Fishery.RodPrice)}, Erlaubnis {Euro.Show(Fishery.Permit)}, Köder {Euro.Show(Fishery.Bait)}. Tageslimit und Fischbestand prüfst du am Steg.",  // ↳ Übergibt $"Angel {Euro.Show(Fishery.RodPrice)},…
            lake==null?"Der Dorfsee wurde in diesem Spielstand noch nicht angelegt.":v.S.Fishery?.Rod!=true?"Kaufe eine Angel direkt am See.":"",  // ↳ Übergibt lake==null?"Der Dorfsee wurde in diesem…
            lake==null?"Zum Betrieb":"Zum See",lake==null?Destination.Farm:Destination.Fish,lake?.Id??0,Discover:true);  // ↳ Übergibt lake==null?"Zum Betrieb":"Zum See"
    }  // ↳ Ende von Fishing

    static Opportunity Morning(Valley v,Tile? empty,bool hasSeed){  // ↳ Definiert Morning mit Rückgabetyp Opportunity
        bool planted=v.F.Tiles.Any(t=>t.Crop!="");  // ↳ Initialisiert planted mit ob es einen Treffer in v.F.Tiles gibt
        bool active=v.Player.Jobs.Count>0||v.Player.Next!=null;  // ↳ Initialisiert active mit v.Player.Jobs.Count>0||v.Player.Next!=null
        return new("morning",garden,"Morgenrunde","Pflege und Ernte in einem Weg",  // ↳ Liefert eine neue Instanz mit ("morning",garden,"Morgenrunde","Pflege…
            "Beete prüfen, Wasserrücklage einstellen und die Route vor dem Start ansehen. Du entscheidest, ob du erntest oder eigene Saat gewinnst.",  // ↳ Übergibt "Beete prüfen, Wasserrücklage einstellen…
            active?"Erst laufende Arbeiten beenden.":!planted?"Säe zuerst auf einem freien Beet aus.":"",  // ↳ Übergibt active?"Erst laufende Arbeiten beenden…
            active?"Arbeitsplan":!planted?"Aussaat prüfen":"Morgenrunde planen",  // ↳ Übergibt active?"Arbeitsplan":!planted?"Aussaat…
            active?Destination.Jobs:!planted&&empty==null?Destination.Bed:!planted&&hasSeed?Destination.Seeds:!planted?Destination.Market:Destination.Morning,  // ↳ Übergibt active?Destination.Jobs:!planted&&empty=…
            Discover:true);  // ↳ Übergibt true
    }  // ↳ Ende von Morning

    static Opportunity Checkout(Valley v){  // ↳ Definiert Checkout mit Rückgabetyp Opportunity
        var bill=v.TillQuote();  // ↳ Initialisiert bill mit v.TillQuote()
        return new("checkout",trade,"An der Kasse bezahlen","Mit einem gefüllten Wagen an die Kasse",  // ↳ Liefert eine neue Instanz mit ("checkout",trade,"An der Kasse bezahlen"…
            $"Wagenwert {Euro.Show(bill.Cost)} · verfügbar {Euro.Show(v.F.Money)}. Die Kasse prüft deinen Einkauf vor der Bezahlung.",  // ↳ Übergibt $"Wagenwert {Euro.Show(bill.Cost)} ·…
            v.Cart==null||v.Cart.Lines.Count==0?"Nimm zuerst Ware in einen Wagen.":bill.Block,"Kasse ansehen",Destination.Till);  // ↳ Übergibt v.Cart==null||v.Cart.Lines.Count==0?"Nimm…
    }  // ↳ Ende von Checkout

    static Opportunity Pickup(Valley v){  // ↳ Definiert Pickup mit Rückgabetyp Opportunity
        return new("pickup",trade,"Ausgabe und Heimtransport","Bezahlte Bestellung",  // ↳ Liefert eine neue Instanz mit ("pickup",trade,"Ausgabe und…
            v.PendingPurchase is {} p?$"{p.Delivered} von {p.Total()} Stück angekommen. {p.OnBoard} Stück geladen.":"Nach dem Bezahlen holst du die Ware ab oder beauftragst Mira.",  // ↳ Übergibt v.PendingPurchase is {} p?$"{p.Delivered}…
            v.PendingPurchase==null?"Zurzeit wartet keine bezahlte Bestellung.":"",v.PendingPurchase==null?"Sortiment ansehen":"Zum Transport",v.PendingPurchase is {InHall:true}?Destination.Dock:Destination.Store);  // ↳ Übergibt v.PendingPurchase==null?"Zurzeit wartet…
    }  // ↳ Ende von Pickup

    static Opportunity ShoppingRoute(Valley v){  // ↳ Definiert ShoppingRoute mit Rückgabetyp Opportunity
        var basket=v.S.Retail?.List;  // ↳ Initialisiert basket mit v.S.Retail?.List
        return new("shopping_route",trade,"Einkaufsroute planen","Einkaufsliste und ein passender Marktwagen",  // ↳ Liefert eine neue Instanz mit ("shopping_route",trade,"Einkaufsroute…
            $"Deine Liste enthält {basket?.Count??0} Posten. Der Weg führt über die Regale bis zur Kasse. Den Kauf bestätigst du selbst.",  // ↳ Übergibt $"Deine Liste enthält {basket?.Count??0}…
            v.Returning?"Schließe zuerst die Rückgabe ab oder beende sie.":v.PendingPurchase!=null?"Hole zuerst die bezahlte Ware ab.":basket is not {Count:>0}?"Speichere zuerst eine Liste im Katalog.":"",  // ↳ Übergibt v.Returning?"Schließe zuerst die Rückgabe…
            v.Returning?"Zur Rückgabe":v.PendingPurchase!=null?"Zur Abholung":basket is not {Count:>0}?"Liste anlegen":"Route ansehen",  // ↳ Übergibt v.Returning?"Zur Rückgabe":v…
            v.PendingPurchase!=null?Destination.Dock:basket is not {Count:>0}?Destination.ShoppingTour:Destination.Store);  // ↳ Übergibt v.PendingPurchase!=null?Destination…
    }  // ↳ Ende von ShoppingRoute

    static Opportunity Receipt(Valley v){  // ↳ Definiert Receipt mit Rückgabetyp Opportunity
        var slip=v.S.Retail?.LastSlip;  // ↳ Initialisiert slip mit v.S.Retail?.LastSlip
        return new("receipt",trade,"Gekaufte Ware verwenden","Beleg und entladene Ware",  // ↳ Liefert eine neue Instanz mit ("receipt",trade,"Gekaufte Ware verwenden"…
            slip==null?"Nach dem Einkauf führt der Beleg zum passenden Werkzeug.":$"Letzter Einkauf an Tag {slip.Day} für {Euro.Show(slip.Lines.Sum(l=>l.Price))}. Wähle eine Zeile für den nächsten Schritt.",  // ↳ Übergibt slip==null?"Nach dem Einkauf führt der…
            slip==null?"Noch kein Einkauf.":v.Returning?"Erst die Rückgabe abschließen oder beenden.":v.PendingPurchase!=null?"Erst die offene Lieferung abschließen.":"",  // ↳ Übergibt slip==null?"Noch kein Einkauf.":v…
            slip==null?"Markt öffnen":v.PendingPurchase!=null?"Ausgabe ansehen":"Zum Beleg",slip==null?Destination.Store:Destination.Receipt);  // ↳ Übergibt slip==null?"Markt öffnen":v…
    }  // ↳ Ende von Receipt
}  // ↳ Ende von GuideCatalog
