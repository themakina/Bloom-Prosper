using Bloom;  // ↳ Importiert Bloom

namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Ressourcenregister (BP-115.05). Jede Ressource ist eine Karte in Valley.Library. Das Register leitet aus den Ständen
// in BloomContent.Stages die acht Zustände des Ressourcen-Auftrags ab, zählt die Integrationsquote je Gruppe und prüft
// Waren auf Herkunft und Absatz sowie den Katalog auf doppelte Ressourcen. Es legt kein zweites Register an.
public sealed record ResourceEntry(string Id,string Name,string Group,int Level,string[] Origins,string[] Sinks,string[] Gaps)  // ↳ Definiert den Datensatz ResourceEntry
{  // ↳ Beginn von ResourceEntry
    public string Access {get;init;}="";  // ↳ Benennt das geprüfte Ziel auf der gewählten Karte, wenn ein eigener Bedienweg vorliegt.
    public string State=>ResourceRegister.States[Level-1];  // ↳ State liefert ResourceRegister.States[Level-1]
}  // ↳ Ende von ResourceEntry
public sealed record ResourceQuota(string Group,string Name,int Cards,int Playable,int Complete)  // ↳ Hält die drei absoluten Werte der Gruppe für Spiel und Tabelle zusammen.
{  // ↳ Berechnet beide Anteile mit demselben Nenner.
    public string Share(int count)=>FormattableString.Invariant($"{100m*count/Cards:0.0} %").Replace('.',',');  // ↳ Eine Dezimalstelle und deutsches Komma gelten auch im automatischen Lauf.
}  // ↳ Definiert den Datensatz ResourceQuota

public static class ResourceRegister  // ↳ Definiert die Klasse ResourceRegister
{  // ↳ Beginn von ResourceRegister
    public static readonly string[] States=["Katalogisiert","Fachliches Profil erstellt","Datenstruktur vollständig",  // ↳ Initialisiert States mit ["Katalogisiert","Fachliches Profil…
        "Simulationslogik integriert","Grafisch umgesetzt","Spielerisch nutzbar","Funktional geprüft","Vollständig integriert"];  // ↳ Ergänzt das Feld States

    // Zustand 1 bis 7 aus den Ständen der Karte. Grafik zählt als erfüllt, wo die Spiellogik bewusst ohne Bild auskommt.
    static bool Reached(ContentCard c,int state)=>state switch{  // ↳ Reached liefert den passenden Fall für state
        0=>c.Status.Contains("Katalogisiert"),  // ↳ Für 0 gilt c.Status.Contains("Katalogisiert")
        1=>c.Status.Contains("Fachlich überprüft")||c.Status.Contains("Datenstruktur vollständig"),  // ↳ Für 1 gilt c.Status.Contains("Fachlich überprüft")||c…
        2=>c.Status.Contains("Datenstruktur vollständig"),  // ↳ Für 2 gilt c.Status.Contains("Datenstruktur…
        3=>c.Status.Contains("Simulationslogik integriert"),  // ↳ Für 3 gilt c.Status.Contains("Simulationslogik…
        4=>c.Status.Contains("Grafisch umgesetzt")||c.Status.Contains("Simulationslogik integriert")&&c.Visual=="",  // ↳ Für 4 gilt c.Status.Contains("Grafisch umgesetzt")||c…
        5=>c.Playable,  // ↳ Für 5 gilt c.Playable
        6=>c.Status.Contains("Getestet"),  // ↳ Für 6 gilt c.Status.Contains("Getestet")
        _=>false};  // ↳ Für _ gilt false

    // Wer eine Ware erzeugt: eine spielbare verknüpfte Pflanzenart, ein Rezept oder ein Tier. Die Wiesenblumen
    // stammen als einzige Ware von der eigenen Wiese (siehe Entries).
    static string? Producer(ContentCard c)=>c.Category switch{  // ↳ Producer liefert den passenden Fall für c.Category
        "flora"=>"Anbau",  // ↳ Für "flora" gilt "Anbau"
        "rezept"=>c.Id=="rezept.kerze"?"Imkerei":"Hofküche",  // ↳ Kerzen zieht die Imkerei aus eigenem Wachs (BP-052.01), alle übrigen Rezepte gehören zur Hofküche.
        "tier"=>c.Section switch{"Fisch"=>"Teich","Wildfisch"=>"Umland","Bestäuber"=>"Imkerei",_=>"Tierhaltung"},  // ↳ Fische stammen aus dem Teich oder als Wildfang aus dem Umland (BP-093.01), Honig und Wachs aus der Imkerei, übrige Tierwaren aus der Tierhaltung.
        _=>null};  // ↳ Für _ gilt null

    static string Access(ContentCard card)=>card switch{  // ↳ Für Stufe acht muss die Karte eine erreichbare Aktion und einen eigenen Funktionsbeleg haben.
        {Orchard:not null}=>"Sorte planen",  // ↳ Öffnet den Entwurf für genau diese Obstsorte.
        {Container:not null}=>"Gebinde kaufen",  // ↳ Der Kauf setzt eine Küche und Platz im Regal voraus.
        {Cooking:not null}=>"An der Küche ansehen",  // ↳ Ohne Küche führt dieselbe Stelle zur Bauplanung.
        {Id:"netz.akku" or "netz.pv" or "modul.kalt"}=>"Zur Kühltechnik",  // ↳ Alle drei Ausbauten benutzen den vorhandenen Reiter.
        {Id:"dienst.runde"}=>"Dorfrunde planen",  // ↳ Den Transport stellt der Hof selbst zusammen.
        {Id:"mittel.kompost"}=>"Zum Komposter",  // ↳ Öffnet die Verwertung.
        {Id:"schaden.frost"}=>"Blüten prüfen",  // ↳ Zeigt die Wirkung der Frostnächte.
        {Breed:not null}=>"Rasse im Stall ansehen",  // ↳ Öffnet die Seite „Rassen“ im Stall oder plant ihn (BP-051.03).
        _=>""};  // ↳ Weder ein Bild noch ein allgemeiner Rückverweis genügt als Beleg.
    public static ResourceEntry[] Entries(BloomContent lib,Catalog book){  // ↳ Definiert Entries mit Rückgabetyp ResourceEntry[]
        var result=new List<ResourceEntry>();  // ↳ Initialisiert result mit ein neues Objekt vom Typ List<ResourceEntry>
        foreach(var c in lib.Cards.Values.OrderBy(c=>c.Category,StringComparer.Ordinal).ThenBy(c=>c.Id,StringComparer.Ordinal)){  // ↳ Verarbeitet jedes c aus lib.Cards.Values.OrderBy(c=>c.Category…
            int level=1;  // ↳ Initialisiert level mit 1
            while(level<7&&Reached(c,level))level++;  // ↳ Wiederholt den Block, solange level<7&&Reached(c,level)
            if(!Reached(c,0))level=0;  // ↳ Setzt level auf 0, falls !Reached(c,0)
            string[] origins=[],sinks=[];  // ↳ Legt origins, sinks vom Typ string[] an
            var gaps=new List<string>();  // ↳ Initialisiert gaps mit ein neues Objekt vom Typ List<string>
            string access=Access(c);  // ↳ Der Bedienweg gehört zur Karte und hängt nicht vom aktuell geladenen Hof ab.
            if(!c.Playable)gaps.Add("ohne Spielfunktion");  // ↳ Eine Katalogkarte verspricht noch keinen Kauf oder Anbau.
            if(level<7||string.IsNullOrWhiteSpace(c.Evidence))gaps.Add("Funktionsbeleg fehlt");  // ↳ Auch spielbare Karten können noch ohne eigenen Nachweis sein.
            if(level==7&&access=="")gaps.Add("Bedienweg offen");  // ↳ Ein isolierter Kerntest genügt nicht zur vollständigen Integration.
            if(c.Category=="ware"&&book.Goods.TryGetValue(c.Key,out var good)){  // ↳ Führt den Zweig aus, wenn c.Category=="ware"&&book.Goods…
                origins=c.Links.Select(l=>lib.Cards.GetValueOrDefault(l)).Where(x=>x is {Playable:true})  // ↳ Setzt origins auf ein Array aus c.Links.Select(l=>lib.Cards…
                    .Select(x=>Producer(x!)).OfType<string>().Distinct().ToArray();  // ↳ Ergänzt die Argumente von c.Links.Select(l=>lib.Cards…
                if(c.Key==Valley.Wildflower)origins=[..origins,"Wiese"];  // ↳ Wiesenblumen wachsen ohne Beet und Saat auf der eigenen Wiese (Wildflowers.cs).
                if(Outskirts.IsGood(c.Key)&&!origins.Contains("Umland"))origins=[..origins,"Umland"];  // ↳ Wildkräuter, Beeren, Pilze und Wildfisch bringt der Streifzug aus dem Umland (Outskirts.cs).
                if(Smokery.IsGood(c.Key))origins=["Räucherkammer"];  // ↳ Räucherfisch entsteht in der Räucherkammer (BP-047.13), der verknüpfte frische Fisch ist nur seine Zutat.
                sinks=new[]{  // ↳ Setzt sinks auf ein Array aus new[]{ good.Base>0?"Markt":null, book…
                    good.Base>0?"Markt":null,  // ↳ Verknüpft die Teilausdrücke mit >
                    book.Buyers.Values.Any(b=>b.Wants.Contains(c.Key))?"Abnehmer":null,  // ↳ Ruft Any auf
                    book.Goods.Values.Any(g=>g.Count>0&&g.Input==c.Key)?"Verarbeitung":null  // ↳ Ruft book.Goods.Values.Any auf
                }.OfType<string>().ToArray();  // ↳ Ende von Anfangswerte
                if(origins.Length==0)gaps.Add("ohne Herkunft");  // ↳ Ergänzt "ohne Herkunft" in gaps, falls origins.Length==0
                if(sinks.Length==0)gaps.Add("ohne Absatz");  // ↳ Ergänzt "ohne Absatz" in gaps, falls sinks.Length==0
            }  // ↳ Ende von Bedingung c.Category=="ware"&&book.Goods…
            if(level==7&&gaps.Count==0)level=8;  // ↳ Setzt level auf 8, falls level==7&&gaps.Count==0
            result.Add(new(c.Id,c.Name,c.Category,Math.Max(level,1),origins,sinks,gaps.ToArray()){Access=access});  // ↳ Ergänzt new(c.Id,c.Name,c.Category,Math… in result
        }  // ↳ Ende von Schleife über lib.Cards.Values.OrderBy(c…
        return result.ToArray();  // ↳ Liefert ein Array aus result
    }  // ↳ Ende von Entries

    public static ResourceQuota[] Quota(IEnumerable<ResourceEntry> entries,BloomContent lib)=>  // ↳ Quota liefert ein Array aus entries.GroupBy(e=>e.Group).OrderBy(g=>g…
        entries.GroupBy(e=>e.Group).OrderBy(g=>g.Key,StringComparer.Ordinal)  // ↳ Ruft ToArray auf
            .Select(g=>new ResourceQuota(g.Key,lib.Groups[g.Key].Name,g.Count(),g.Count(e=>e.Level>=6),g.Count(e=>e.Level==8))).ToArray();  // ↳ Ergänzt die Argumente von entries.GroupBy(e=>e.Group)…

    public static string Table(ResourceEntry[] entries,BloomContent lib){  // ↳ Gibt für jede Atlas-ID genau eine Zeile einschließlich der Quote ihrer Gruppe aus.
        var groups=Quota(entries,lib).ToDictionary(g=>g.Group);  // ↳ Alle Karten der Gruppe zählen auch bei einer eingeschränkten Suche.
        var text=new System.Text.StringBuilder("Gruppe\tKarten\tSpielbar\tSpielbar in %\tVollständig\tIntegriert in %\tID\tKarte\tStufe\tZustand\tOffen\tHerkunft\tAbsatz\tBedienweg\tBeleg\n");  // ↳ Für den Vergleich bleiben Reihenfolge und Zeilenenden fest.
        foreach(var e in entries){  // ↳ Entries liefert Gruppen und IDs in sprachunabhängiger Reihenfolge.
            var g=groups[e.Group];  // ↳ Zähler und Quoten beziehen sich auf denselben Kartenbestand.
            string[] cells=[g.Name,g.Cards.ToString(),g.Playable.ToString(),g.Share(g.Playable),g.Complete.ToString(),g.Share(g.Complete),e.Id,e.Name,e.Level.ToString(),e.State,  // ↳ Zeigt die absoluten Mengen neben den Anteilen.
                string.Join(", ",e.Gaps),string.Join(", ",e.Origins),string.Join(", ",e.Sinks),e.Access,lib.Cards[e.Id].Evidence is {Length:>0} proof?proof:"–"];  // ↳ Lücken und Verwendungswege bleiben auch ohne Spiel einsehbar.
            if(cells.Any(c=>c.IndexOfAny(['\t','\r','\n'])>=0))throw new InvalidDataException("Ungültige Tabellenspalte bei "+e.Id);  // ↳ Keine Karte darf die Spalten oder nachfolgende Zeilen verschieben.
            text.AppendJoin('\t',cells).Append('\n');  // ↳ Hält die Ausgabe unter Windows und Linux vergleichbar.
        }  // ↳ Ende der Kartenliste.
        return text.ToString();  // ↳ Erst nach vollständiger Prüfung darf die Ausgabe geschrieben werden.
    }  // ↳ Ende des Tabellenexports.

    // Gattungen, die mehrere Namen ohne eigene Art tragen. Kulturformen einer Art
    // sind gewollt und zählen nicht.
    public static string[][] SharedGenera(PlantAtlas plants)=>  // ↳ SharedGenera liefert ein Array aus plants.Names.Values.Where(n=>n.Rank=…
        plants.Names.Values.Where(n=>n.Rank=="Gattung / Gruppe").GroupBy(n=>n.Taxon.Latin)  // ↳ Ruft ToArray auf
            .Where(g=>g.Count()>1).Select(g=>g.Select(n=>n.Name).Order(StringComparer.Ordinal).ToArray())  // ↳ Ergänzt die Argumente von plants.Names.Values.Where(n…
            .OrderBy(a=>a[0],StringComparer.Ordinal).ToArray();  // ↳ Ergänzt die Argumente von plants.Names.Values.Where(n…

    // Harte Prüfungen. Jede Ware des Spiels hat eine Karte, jede spielbare Ware hat Herkunft und Absatz, kein Name steht
    // in einer Gruppe doppelt und keine Art ist zweimal als Art eingetragen.
    public static void Validate(ResourceEntry[] entries,BloomContent lib,Catalog book,PlantAtlas plants){  // ↳ Definiert die Aktion Validate
        static void Check(bool ok,string what){if(!ok)throw new InvalidDataException("Ressourcenregister · "+what);}  // ↳ Definiert die lokale Funktion Check
        foreach(var k in book.Goods.Keys)Check(lib.Cards.ContainsKey("ware."+k),"Ware ohne Karte "+k);  // ↳ Verarbeitet jedes k aus book.Goods.Keys
        foreach(var e in entries.Where(e=>e.Group=="ware"&&book.Goods.ContainsKey(e.Id[5..])))  // ↳ Verarbeitet jedes e aus entries.Where(e=>e.Group=="ware"&&book…
            Check(e.Origins.Length>0&&e.Sinks.Length>0,e.Name+" "+string.Join(", ",e.Gaps));  // ↳ Prüft e.Origins.Length>0&&e.Sinks…
        foreach(var g in entries.GroupBy(e=>(e.Group,Name:e.Name.Trim().ToLowerInvariant())))  // ↳ Verarbeitet jedes g aus entries.GroupBy(e=>(e.Group,Name:e.Name…
            Check(g.Count()==1,"doppelte Ressource "+g.Key.Name+" in "+g.Key.Group);  // ↳ Prüft g.Count()==1
        foreach(var g in plants.Names.Values.Where(n=>n.Rank=="Art").GroupBy(n=>n.Taxon.Latin))  // ↳ Verarbeitet jedes g aus plants.Names.Values.Where(n=>n.Rank=="Art"…
            Check(g.Count()==1,"doppelte Art "+g.Key);  // ↳ Prüft g.Count()==1
        Check(entries.Length==lib.Cards.Count&&entries.All(e=>e.Level is >=1 and <=8),"Zustände");  // ↳ Prüft „Zustände“
    }  // ↳ Ende von Validate
}  // ↳ Ende von ResourceRegister
