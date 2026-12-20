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
