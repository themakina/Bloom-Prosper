using Bloom;

namespace Tal;

// Ressourcenregister (BP-115.05). Jede Ressource ist eine Karte in Valley.Library. Das Register leitet aus den Ständen
// in BloomContent.Stages die acht Zustände des Ressourcen-Auftrags ab, zählt die Integrationsquote je Gruppe und prüft
// Waren auf Herkunft und Absatz sowie den Katalog auf doppelte Ressourcen. Es legt kein zweites Register an.
public sealed record ResourceEntry(string Id,string Name,string Group,int Level,string[] Origins,string[] Sinks,string[] Gaps)
{
    public string State=>ResourceRegister.States[Level-1];
}
public sealed record ResourceQuota(string Group,string Name,int Cards,int Playable,int Complete);

public static class ResourceRegister
{
    public static readonly string[] States=["Katalogisiert","Fachliches Profil erstellt","Datenstruktur vollständig",
        "Simulationslogik integriert","Grafisch umgesetzt","Spielerisch nutzbar","Funktional geprüft","Vollständig integriert"];

    // Zustand 1 bis 7 aus den Ständen der Karte. Grafik zählt als erfüllt, wo die Spiellogik bewusst ohne Bild auskommt.
    static bool Reached(ContentCard c,int state)=>state switch{
        0=>c.Status.Contains("Katalogisiert"),
        1=>c.Status.Contains("Fachlich überprüft")||c.Status.Contains("Datenstruktur vollständig"),
        2=>c.Status.Contains("Datenstruktur vollständig"),
        3=>c.Status.Contains("Simulationslogik integriert"),
        4=>c.Status.Contains("Grafisch umgesetzt")||c.Status.Contains("Simulationslogik integriert")&&c.Visual=="",
        5=>c.Playable,
        6=>c.Status.Contains("Getestet"),
        _=>false};

    // Wer eine Ware erzeugt: eine spielbare verknüpfte Pflanzenart, ein Rezept oder ein Tier.
    static string? Producer(ContentCard c)=>c.Category switch{
        "flora"=>"Anbau",
        "rezept"=>"Hofküche",
        "tier"=>c.Section=="Fisch"?"Teich":"Tierhaltung",
        _=>null};

    public static ResourceEntry[] Entries(BloomContent lib,Catalog book){
        var result=new List<ResourceEntry>();
        foreach(var c in lib.Cards.Values.OrderBy(c=>c.Category,StringComparer.Ordinal).ThenBy(c=>c.Id,StringComparer.Ordinal)){
            int level=1;
            while(level<7&&Reached(c,level))level++;
            if(!Reached(c,0))level=0;
            string[] origins=[],sinks=[];
            var gaps=new List<string>();
            if(!c.Playable)gaps.Add("ohne Spielfunktion");
            if(c.Category=="ware"&&book.Goods.TryGetValue(c.Key,out var good)){
                origins=c.Links.Select(l=>lib.Cards.GetValueOrDefault(l)).Where(x=>x is {Playable:true})
                    .Select(x=>Producer(x!)).OfType<string>().Distinct().ToArray();
                sinks=new[]{
                    good.Base>0?"Markt":null,
                    book.Buyers.Values.Any(b=>b.Wants.Contains(c.Key))?"Abnehmer":null,
                    book.Goods.Values.Any(g=>g.Count>0&&g.Input==c.Key)?"Verarbeitung":null
                }.OfType<string>().ToArray();
                if(origins.Length==0)gaps.Add("ohne Herkunft");
                if(sinks.Length==0)gaps.Add("ohne Absatz");
            }
            if(level==7&&gaps.Count==0)level=8;
            result.Add(new(c.Id,c.Name,c.Category,Math.Max(level,1),origins,sinks,gaps.ToArray()));
        }
        return result.ToArray();
    }

    public static ResourceQuota[] Quota(IEnumerable<ResourceEntry> entries,BloomContent lib)=>
        entries.GroupBy(e=>e.Group).OrderBy(g=>g.Key,StringComparer.Ordinal)
            .Select(g=>new ResourceQuota(g.Key,lib.Groups[g.Key].Name,g.Count(),g.Count(e=>e.Level>=6),g.Count(e=>e.Level==8))).ToArray();

    // Gattungen, die mehrere Namen ohne eigene Art tragen (etwa Chili und Paprika als Capsicum). Kulturformen einer Art
    // sind gewollt und zählen nicht.
    public static string[][] SharedGenera(PlantAtlas plants)=>
        plants.Names.Values.Where(n=>n.Rank=="Gattung / Gruppe").GroupBy(n=>n.Taxon.Latin)
            .Where(g=>g.Count()>1).Select(g=>g.Select(n=>n.Name).Order(StringComparer.Ordinal).ToArray())
            .OrderBy(a=>a[0],StringComparer.Ordinal).ToArray();

    // Harte Prüfungen. Jede Ware des Spiels hat eine Karte, jede spielbare Ware hat Herkunft und Absatz, kein Name steht
    // in einer Gruppe doppelt und keine Art ist zweimal als Art eingetragen.
    public static void Validate(ResourceEntry[] entries,BloomContent lib,Catalog book,PlantAtlas plants){
        static void Check(bool ok,string what){if(!ok)throw new InvalidDataException("Ressourcenregister · "+what);}
        foreach(var k in book.Goods.Keys)Check(lib.Cards.ContainsKey("ware."+k),"Ware ohne Karte "+k);
        foreach(var e in entries.Where(e=>e.Group=="ware"&&book.Goods.ContainsKey(e.Id[5..])))
            Check(e.Origins.Length>0&&e.Sinks.Length>0,e.Name+" "+string.Join(", ",e.Gaps));
        foreach(var g in entries.GroupBy(e=>(e.Group,Name:e.Name.Trim().ToLowerInvariant())))
            Check(g.Count()==1,"doppelte Ressource "+g.Key.Name+" in "+g.Key.Group);
        foreach(var g in plants.Names.Values.Where(n=>n.Rank=="Art").GroupBy(n=>n.Taxon.Latin))
            Check(g.Count()==1,"doppelte Art "+g.Key);
        Check(entries.Length==lib.Cards.Count&&entries.All(e=>e.Level is >=1 and <=8),"Zustände");
    }
}
