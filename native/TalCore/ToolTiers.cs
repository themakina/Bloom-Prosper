namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Mehrere Werkzeuge je Handgriff (BP-023.10). Zu einer Arbeit kann es mehrere Werkzeugkarten geben, etwa den
// Grabespaten und den schnelleren Edelstahl-Spaten. Am Hof arbeitet immer das schnellste abgeholte Werkzeug.
// Ein zweites Werkzeug für denselben Handgriff addiert keinen Bonus, es bleibt als Ersatz im Schuppen.
// Das Grundwerkzeug je Handgriff (ToolsByWork in Activity.cs) ist die langsamste Stufe dieser Liste.
public sealed partial class Valley  // ↳ Definiert die Klasse Valley
{  // ↳ Beginn von Valley
    static readonly Lazy<Dictionary<string,ContentCard[]>> ToolSets=new(IndexToolSets);  // ↳ Baut die Werkzeuglisten einmal aus dem eingebetteten Katalog.
    static Dictionary<string,ContentCard[]> IndexToolSets()=>Library.Cards.Values.Where(c=>c.Implement!=null)  // ↳ Nur Karten mit Werkzeugprofil wirken auf eine Arbeit.
        .GroupBy(c=>c.Implement!.Action).ToDictionary(g=>g.Key,g=>g.OrderByDescending(c=>c.Implement!.Percent)  // ↳ Je Handgriff steht das schnellste Werkzeug vorn.
            .ThenBy(c=>c.Implement!.Price).ThenBy(c=>c.Id,StringComparer.Ordinal).ToArray());  // ↳ Bei gleichem Tempo entscheiden Preis und Kennung, die Reihenfolge bleibt fest.
    public static IReadOnlyList<ContentCard> ToolsFor(string action)=>ToolSets.Value.TryGetValue(action,out var tools)?tools:[];  // ↳ Handgriffe ohne Werkzeug liefern eine leere Liste.
}  // ↳ Ende von Valley
