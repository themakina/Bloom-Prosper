using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Übernahme älterer Spielstände, die eine heutige Regel verletzen, ohne dass etwas gebucht wurde (BP-111.01).
public sealed partial class Valley  // ↳ Ergänzt die Klasse Valley
{  // ↳ Beginn von Valley
    // Bis 1.3.0.0 prüften Herd, Komposter und Wasserbuch die Kanne einer Hilfskraft nicht. Ein so gespeicherter
    // Gang der Hofperson wartet heute auf die Kanne (BP-025.02). Beim Laden wird er wie ein Abbruch vor dem ersten
    // Handgriff zurückgenommen. Zutaten, Reste, Wasser und Geld werden erst vor Ort gebucht und bleiben unberührt.
    // Ebenso der Gang zur Weidetränke (BP-052.02): Bis zum 22.12.2026 belegte er die Kanne nicht, eine Hilfskraft
    // konnte sie danach zum Gießen nehmen. Das Wasser fließt erst an der Tränke, gebucht ist also noch nichts.
    internal void ReleaseCanVisit()  // ↳ Übernimmt Stände, in denen Hofperson und Hilfskraft dieselbe Kanne vorgemerkt haben.
    {  // ↳ Beginn von ReleaseCanVisit
        if (CanHolder is not { } holder || !PlayerUsesCan) return;  // ↳ Nur die doppelte Vormerkung der einen Kanne wird übernommen.
        var jobs = Player.Jobs;  // ↳ Die Auftragsliste der Hofperson.
        var fill = new TaskOrder("fill", Well.Door, Well.Id);  // ↳ Das Füllen am Brunnen, das Herd und Komposter voranstellen.
        bool visit = jobs is [{ Tool: "cook" or "blend" or "pas_water" }] || jobs is [var first, { Tool: "cook" or "blend" or "pas_water" }] && first == fill ||  // ↳ Küchen-, Kompost- und Tränkengang, je mit oder ohne Füllen vorab.
            jobs.Count > 0 && jobs.All(j => WaterWork(j.Tool));  // ↳ Oder ein Gang des Wasserbuchs, der nur aus Wasserarbeit besteht.
        if (!visit) return;  // ↳ Andere Listen ließ schon 1.3.0.0 nicht zu, sie bleiben bei der Ablehnung.
        string task = Label(jobs.First(j => j != fill).Tool);  // ↳ Benennt den Gang mit dem Wort aus der Auftragsliste.
        Player.Work = 0; jobs.Clear(); Player.Road.Clear(); Revision++;  // ↳ Wie beim Abbruch: Arbeit, Liste und Restweg leeren, der begonnene Schritt bleibt.
        AddNotice($"Beim Laden zurückgenommen · {task}. {holder.Name.Split(' ')[0]} hat die Gießkanne. Zutaten, Wasser und Geld sind unverändert. Gib den Auftrag neu auf, sobald die Kanne frei ist.", BulletinKind.Warning, 0, "crew");  // ↳ Erklärt in der Hofpost, warum der Auftrag fehlt und was zu tun ist.
    }  // ↳ Ende von ReleaseCanVisit
}  // ↳ Ende von Valley
