using Bloom;  // ↳ Importiert Bloom

namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Testnachweise je Karte (BP-115.07, BP-115.05). Eine Karte zählt als „Getestet“, wenn eine Einzelprobe des Kernlaufs genau
// diesen Inhalt einzeln durchspielt: Kauf, Anbau oder Aufstellen, Ernte oder Verarbeitung, Verkauf oder Einlagern, Laden.
// Die Regeln folgen den Daten. Neue Kulturen, Obstsorten, Rezepte und Kübelpflanzen erhalten den Nachweis, sobald die
// zuständige Probe sie durchläuft. Jede Probe meldet ihre Karten zurück (TalTests/Proven.cs) und vergleicht beide Mengen.
// So bleibt kein Nachweis ohne Durchlauf und kein Durchlauf ohne Nachweis. Vorhandene Belege bleiben unverändert.
public static class ContentProof  // ↳ Definiert die Klasse ContentProof
{  // ↳ Beginn von ContentProof
    public const string Botany="native/TalTests/BotanyTests.cs";  // ↳ Grundkulturen, Kulturfolge und Hofküche der Beetkulturen.
    public const string Orchard="native/TalTests/ContentTests.cs";  // ↳ Apfel, weitere Obstsorten, Obstrezepte und ihre Gebinde.
    public const string Centre="native/TalTests/HallTests.cs";  // ↳ Kübelpflanzen aus dem Gartencenter.
    public const string Build="native/TalTests/LinearBuildTests.cs";  // ↳ Planbare Bauten, Wege, Zäune und der Kübel mit Preis, Lage und Laden.
    public const string Pond="native/TalTests/FishingTests.cs";  // ↳ Fischteich, Dorfsee, beide Fischarten, Fond und Aspik.
    public const string Coop="native/TalTests/FlockTests.cs";  // ↳ Huhn und Ei vom ersten Stall bis zum Verkauf.
    public const string Cook="native/TalTests/WorkshopTests.cs";  // ↳ Tomatensoße und Erdbeerkonfitüre der Ursprungsküche.
    public const string Requests="native/TalTests/RequestTests.cs";  // ↳ Dorfanfragen der vier Betriebe im Tal.
    public const string Farm="native/TalTests/ExpansionTests.cs";  // ↳ Landhaus als Ausgangspunkt der Hoferweiterung und Laubbäume auf zugekauftem Grund.
    public const string Village="native/TalTests/VillageTests.cs";  // ↳ Wohnhäuser und Gasthaus im Dorf.
    public const string Well="native/TalTests/GardenRunTests.cs";  // ↳ Brunnen als Wasserquelle der Gießrunde.
    public const string Frost="native/TalTests/FrostTests.cs";  // ↳ Blütenfrost auf blühfähigen Obstbäumen.
    public const string Wild="native/TalTests/OutskirtsTests.cs";  // ↳ Funde aus Talwald, Talbach und Talhang, Wildfische und die Gläser der Wildküche (BP-093).
    public const string Apiary="native/TalTests/ApiaryTests.cs";  // ↳ Bienenstand mit Volk, Honig, Wachs und Kerzen der Imkerei (BP-052.01).
    public const string Flowers="native/TalTests/CutFlowerTests.cs";  // ↳ Wiesenblumen und Wiesenstrauß von der eigenen Wiese (BP-035.04).
    public const string Smoke="native/TalTests/SmokeryTests.cs";  // ↳ Räucherkammer mit den vier Räucherfischen aus Teich, Dorfsee und Talbach (BP-047.13).
    public const string Breeds="native/TalTests/BreedTests.cs";  // ↳ Tierrassen aus rasse.json im Hühnerstall und im Offenstall (BP-051.03).
    // Zuordnung in fester Reihenfolge. Die erste passende Probe gibt den Nachweis, spätere Treffer derselben Karte entfallen.
    internal static IEnumerable<(string Card,string Probe,string Case)> Claims(BloomContent db,Catalog book,PlantAtlas plants){  // ↳ Liefert Karte, Probedatei und Prüffall.
        foreach(var p in plants.Profiles.Values){  // ↳ Alle Anbauprofile in der Reihenfolge von Kulturen.json.
            if(!book.Crop(p.Key))continue;  // ↳ Baumfrüchte haben kein Beet. Sie folgen unten bei den Obstsorten.
            string name=plants.Names[p.Ref].Name;  // ↳ Name der Art wie im Pflanzenbuch.
            string run=p.Added?"Kulturfolge "+name:"Grundkultur "+name;  // ↳ Neue Kulturen laufen in vier Pflanzmustern, Grundkulturen in einem Beet.
            foreach(var id in new[]{p.Ref,"saat."+p.Key,"ware."+p.Key})yield return (id,Botany,run);  // ↳ Art, Saatgut und Ware prüft derselbe Durchlauf.
            if(p.Process is {} jar)  // ↳ Die Hofküche verarbeitet die eigene Ernte derselben Kultur.
                foreach(var id in new[]{"rezept."+jar.Key,"ware."+jar.Key})yield return (id,Botany,"Hofküche "+jar.Name);  // ↳ Rezept und Glas bis zum Verkauf.
        }  // ↳ Ende der Beetkulturen.
        foreach(var id in new[]{"bau.bed","bau.market"})  // ↳ Jede Grundkultur wächst im Gartenbeet und geht über den Dorfmarkt.
            yield return (id,Botany,"Grundkulturen "+db.Cards[id].Name);  // ↳ Hacken, Aussaat und Ernte im Beet, Übergabe mit Gegenkonto am Markt.
        foreach(var id in new[]{plants.Profiles["apple"].Ref,"ware.apple","saat.jungapfel"})  // ↳ Der Handstart pflanzt Discovery, erntet und verkauft die Äpfel.
            yield return (id,Orchard,"Handstart Discovery");  // ↳ Apfelbaum, Apfel und Jungbaum stammen aus derselben Probe.
        foreach(var card in db.Varieties.Values){  // ↳ Jede Obstsorte mit eigenem Anbauprofil.
            string fruit=card.Orchard!.Fruit;  // ↳ Frucht der Sorte, beim Apfel ohne Angabe „apple“.
            if(fruit=="apple")continue;  // ↳ Apfelsorten tragen ihren Beleg aus der Bestäubungsprobe.
            foreach(var id in new[]{card.Id,"ware."+fruit,plants.Profiles[fruit].Ref})  // ↳ Sorte, Frucht als Ware und Baumart.
                yield return (id,Orchard,"Obstbäume "+card.Name);  // ↳ Kauf, Pflanzung, Ernte, Laden und Verkauf je Sorte.
        }  // ↳ Ende der Obstsorten.
        foreach(var e in db.Recipes.Values){  // ↳ Jedes Rezept der Hofküche aus rezept.json.
            foreach(var id in new[]{e.Id,"ware."+e.Key})yield return (id,Orchard,"Ansatz bis Markt "+e.Name);  // ↳ Ansatz, Nächte am Herd, Abholung und Verkauf.
            yield return (e.Pack,Orchard,"Kauf und Verbrauch "+db.Cards[e.Pack].Key);  // ↳ Das Gebinde wird für den Ansatz gekauft und verbraucht.
        }  // ↳ Ende der Rezepte.
        foreach(var key in Valley.Pots.Keys){  // ↳ Jede Kübelpflanze aus dem Gartencenter.
            string name=plants.Names[key].Name;  // ↳ Name der Pflanze wie im Fachmarkt.
            foreach(var id in new[]{"dekor."+key,key})yield return (id,Centre,"Gartencenter "+name);  // ↳ Kübel und Art: Kauf, Lieferung, Aufstellen, Einlagern.
        }  // ↳ Ende der Kübelpflanzen.
        foreach(var kind in Spec.Buildable.Append("pot"))  // ↳ Jeder planbare Bautyp und der gekaufte Kübel.
            yield return (BloomContent.SpecCard(kind),Build,"Stellplatz "+Spec.All[kind].Name);  // ↳ Vorschau, Bau, Preis, Lage und Laden je Typ.
        foreach(var fish in Fishery.Species)  // ↳ Karpfen und Schleie mit ihrem Glas aus der Hofküche.
            foreach(var id in new[]{"tier."+fish.Key,"ware."+fish.Key,"rezept."+fish.Jar,"ware."+fish.Jar})  // ↳ Besatz, Fang, Rezept und Glas.
                yield return (id,Pond,"Fischteich "+db.Cards[id].Name);  // ↳ Besatz und Entwicklung im Teich, Fang, Küche und Verkauf.
        yield return ("bau.lake",Pond,"Angeln am Dorfsee");  // ↳ Angel, Tageskarte, Fang am Steg und Verkauf am Markt.
        yield return ("werk.angel",Pond,"Angel kaufen und am Dorfsee angeln");  // ↳ Einmalkauf ohne Gratisangel, danach Fang mit Laden unterwegs.
        foreach(var id in new[]{"tier.huhn","ware.egg"})yield return (id,Coop,"Hühnerstall "+db.Cards[id].Name);  // ↳ Huhn, Versorgung, Ei und Verkauf.
        foreach(var id in new[]{"rezept.sauce","ware.sauce","rezept.jam","ware.jam"})  // ↳ Die beiden Rezepte der Ursprungsküche.
            yield return (id,Cook,"Einkochküche "+db.Cards[id].Name);  // ↳ Ansatz, Nächte am Herd, Abholung, Lager, Verkauf oder Verderb.
        foreach(var id in new[]{"firma.inn","firma.cafe","firma.market","firma.mill"})  // ↳ Die vier Betriebe der Dorfanfragen, weitere Abnehmer erst mit eigener Probe.
            yield return (id,Requests,"Dorfanfrage "+db.Cards[id].Name);  // ↳ Anfrage nach der Ernte, Preisbindung, Lieferung beider Güten und Laden.
        yield return ("bau.hut",Farm,"Hoferweiterung vom Landhaus");  // ↳ Zukauf angrenzender Flächen, Landhaus, Kasse und Lager nach Laden unverändert.
        yield return ("dekor.wood",Farm,"Laubbaum auf eigenem Grund");  // ↳ Nach dem Zukauf gehört der Baum zum Hof und lässt sich entfernen, vorher nicht.
        yield return ("bau.house",Village,"Einkauf aus dem Wohnhaus");  // ↳ Haustür mit Weg zum Markt, Einkauf mit genau einer Zahlung und Heimkehr.
        yield return ("bau.inn",Village,"Treffpunkt am Gasthof");  // ↳ Die vier Stammgäste treffen sich mittags am Gasthof, in 128 Orten.
        yield return ("netz.well",Well,"Gießkanne am Brunnen");  // ↳ Umweg zum Brunnen, Wasserbilanz und kein Wasser über den Vorrat hinaus.
        yield return ("schaden.frost",Frost,"Blütenfrost am Apfelbaum");  // ↳ Frost nur im Blühfenster, kleinerer Fruchtansatz, Glied der Kette und Laden.
        foreach(var w in Outskirts.Goods)  // ↳ Jeder Fund aus dem Umland (BP-093.01). Die Arten im Pflanzenbuch haben kein Anbauprofil und bleiben Katalog.
            foreach(var id in w.Ref.StartsWith("tier.",StringComparison.Ordinal)?new[]{"ware."+w.Key,w.Ref}:new[]{"ware."+w.Key})  // ↳ Ware und bei Fischen die Tierkarte.
                yield return (id,Wild,"Streifzug "+w.Name);  // ↳ Gang zum Wanderweg, Fund oder Fang, Einlagern und Laden.
        foreach(var d in Outskirts.Dishes)  // ↳ Jedes Glas der Wildküche (BP-093.02).
            foreach(var id in new[]{"rezept."+d.Key,"ware."+d.Key})yield return (id,Wild,"Wildküche "+d.Name);  // ↳ Ansatz aus dem Fund, Nächte am Herd, Abholung und Verkauf.
        yield return ("bau.hive",Apiary,"Bienenstand mit Volk");  // ↳ Bau, Kauf des Volks und Laden. Honig, Wachs, Kerze und Biene tragen ihren Beleg schon aus BloomContent.
        foreach(var id in new[]{"ware.meadow","ware.bund"})yield return (id,Flowers,"Wiesenstrauß von der eigenen Wiese");  // ↳ Schnitt, Binden, Verkauf am Hofstand und Laden.
        yield return ("bau."+Smokery.Kind,Smoke,"Räucherkammer bauen und räuchern");  // ↳ Planung, Bau, erster Gang und Laden (BP-047.13).
        foreach(var g in Smokery.Goods)yield return ("ware."+g.Key,Smoke,"Räuchern "+g.Name);  // ↳ Fisch einlagern, räuchern, Frist, Verkauf und Laden je Räucherware.
        foreach(var b in db.Breeds.Values)yield return (b.Card,Breeds,"Rasse "+b.Name);  // ↳ Kauf, Versorgung, Erzeugnis, Wesen, Nachzucht oder Wintermilch und Laden je Rasse.
        foreach(var id in new[]{"tier.rind","netz.trog","ware."+Pasture.CowMilk})yield return (id,Breeds,"Hausrind an der Weidetränke");  // ↳ Weidetränke bauen, Kuh kaufen, tränken, melken, Kuhmilch einlagern und Laden (BP-051.03).
    }  // ↳ Ende von Claims
    internal static void Apply(BloomContent db,Catalog book,PlantAtlas plants){  // ↳ Trägt die Nachweise beim Laden des Katalogs ein.
        foreach(var (id,probe,run) in Claims(db,book,plants)){  // ↳ Geht die Zuordnung in ihrer festen Reihenfolge durch.
            if(!db.Cards.TryGetValue(id,out var e)||!e.Playable)  // ↳ Ein Nachweis setzt eine vorhandene, spielbare Karte voraus.
                throw new InvalidDataException("Bloom Content · Testnachweis ohne spielbare Karte "+id);  // ↳ Verhindert einen Beleg für einen bloßen Katalogeintrag.
            if(e.Evidence!="")continue;  // ↳ Ein vorhandener Beleg, auch aus einer anderen Probe, bleibt unverändert.
            e.Evidence=probe+" · "+run;  // ↳ Probedatei und Prüffall wie bei den übrigen Belegen.
            e.Status=[..e.Status,BloomContent.Stages[7]];  // ↳ Ergänzt nur die Stufe „Getestet“. Ausbalanciert und Freigegeben bleiben redaktionell.
        }  // ↳ Ende der Zuordnung.
    }  // ↳ Ende von Apply
}  // ↳ Ende von ContentProof
