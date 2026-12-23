using Bloom;  // ↳ Waren, Käufer und Ergebnisse des Spielkerns.
using static Bloom.Result;  // ↳ Yes und No für Vorschau und Schnitt.

namespace Tal;  // ↳ Gehört zum Spielkern des Tals.

// BP-035.04: Wiesenblumen aus der eigenen Wiese. Ein Schnitt nimmt in Armreichweite die drei am üppigsten blühenden
// Quadratmeter und bündelt sie zu drei Stielen einer Güte. Dort bleibt ein Drittel der Blüten stehen, das Gras bleibt.
// Die Wiese blüht über Nacht nach. Bis dahin zählen die geschnittenen Felder für die Wildbienen nicht mehr als blühend,
// sobald ihre Blüte unter deren Schwelle fällt (WildBees). Aus drei Stielen bindet die Floristik einen Wiesenstrauß
// (Katalogkarte ware.bund), der wie jeder andere Strauß am Hofstand verkauft oder auf den Gartentisch gestellt wird.
public sealed partial class Valley  // ↳ Erweitert das Tal um den Blumenschnitt auf der Wiese.
{  // ↳ Beginn der Wiesenblumen.
    public const string Wildflower="meadow";  // ↳ Schlüssel der Ware „Wiesenblumen“.
    public const int WildflowerBloom=96,WildflowerStems=3;  // ↳ Blühschwelle je Quadratmeter und Stiele je Schnitt, genau ein Strauß.

    // Einmal beim Start: Ware, Käufer und Saison. Ohne Saatgut und ohne Beet, wie Eier und Fische.
    internal static void AddWildflowers(Catalog c){  // ↳ Wird im statischen Aufbau des Tals vor dem Pflanzenatlas aufgerufen.
        c.Buyers["market"].Wants=[..c.Buyers["market"].Wants,Wildflower];  // ↳ Lotte sucht am Markt Blumen für einen Strauß.
        c.Goods.Add(Wildflower,new Good{Name="Wiesenblumen",Family="Wiesenblumen",Base=6.40m,Yield=WildflowerStems,  // ↳ Eine Charge hält genau die Stiele eines Schnitts.
            Season=[0,1,2],WeeklyDemand=true,Note="Aus der eigenen blühenden Wiese geschnitten. Hält vier Tage, in der Kühlzelle länger."});  // ↳ Wochennachfrage ohne Zufallszug, damit Wetter und Saat alter Höfe gleich bleiben.
    }  // ↳ Ende von AddWildflowers

    // Ein Quadratmeter trägt einen Stiel, wenn er auf eigener freier Wiese üppig blüht und das Gras steht.
    bool WildflowerCell(Cell p)=>p.Inside&&MeadowAllowed(p)&&FloraAt(p) is {Flowers:>=WildflowerBloom,Height:>=40};  // ↳ Dieselbe Grashöhe wie bei den Wildbienen.

    // Die drei am üppigsten blühenden Quadratmeter in Armreichweite, bei Gleichstand nach fester Lage.
    public IReadOnlyList<Cell> WildflowerPatch(Cell c){  // ↳ Vorschau, Prüfung und Schnitt verwenden dieselbe Auswahl.
        var cells=new List<Cell>();  // ↳ Höchstens neun Kandidaten.
        for(int z=-1;z<=1;z++)for(int x=-1;x<=1;x++){  // ↳ Dieselbe Reichweite wie beim Mähen.
            var p=c.Offset(x,z);  // ↳ Nachbarfeld in Armreichweite.
            if(WildflowerCell(p))cells.Add(p);  // ↳ Nur blühende Felder zählen.
        }  // ↳ Ende der Reichweite.
        return cells.OrderByDescending(p=>FloraAt(p).Flowers).ThenBy(p=>p.Index).Take(WildflowerStems).ToArray();  // ↳ Die schönsten Blüten zuerst.
    }  // ↳ Ende von WildflowerPatch

    // Güte aus der mittleren Blüte: ab 160 Premium, ab 128 (eine unberührte Wiese) A, darunter B.
    public static int WildflowerGrade(int flowers)=>flowers>=160?2:flowers>=128?1:0;  // ↳ Eine lange nicht gemähte Wiese bringt Premium.
    int PatchGrade(IReadOnlyList<Cell> patch)=>WildflowerGrade(patch.Sum(p=>FloraAt(p).Flowers)/patch.Count);  // ↳ Ganzzahliger Mittelwert ohne Rundungsfrage.

    // Prüft den Schnitt ohne Änderung: eigene freie Wiese, Jahreszeit, drei blühende Felder und Platz im Lager.
    public Result Wildflowers(Cell c){  // ↳ Gilt vor dem Losgehen und noch einmal bei Ankunft.
        if(!c.Inside||!MeadowAllowed(c))return No("Wähle eine freie Stelle der eigenen Wiese.");  // ↳ Beete, Wege und fremder Grund tragen keine Wiesenblumen.
        if(F.Season==3||F.Weather=="snow")return No("Im Winter blüht die Wiese nicht.");  // ↳ Wie beim Löwenzahn.
        var patch=WildflowerPatch(c);  // ↳ Die drei Felder des Schnitts.
        if(patch.Count<WildflowerStems)return No("Hier blühen zu wenige Wiesenblumen. Nach dem Mähen oder Schneiden muss die Wiese erst nachblühen.");  // ↳ Kein halber Strauß.
        if(WildflowerStems>Capacity-Stock)return No("Für die Blumen ist zu wenig Platz im Lager.");  // ↳ Wie bei der Obsternte.
        return Yes($"Drei Stiele in Güte {Content.Quality[PatchGrade(patch)]} schneiden. Dort blüht die Wiese erst nach einigen Tagen wieder.");  // ↳ Nennt Güte und Folge vor dem Klick.
    }  // ↳ Ende von Wildflowers

    // Der Schnitt selbst, erst bei Ankunft der Figur. Die Stiele kommen in den Korb, bei vollem Korb ins Haus.
    Result CutWildflowers(Cell c){  // ↳ Aufgerufen aus FinishGardenWork.
        var ready=Wildflowers(c);if(!ready.Ok)return ready;  // ↳ Bewuchs, Wetter oder Lager können sich seit dem Auftrag geändert haben.
        var patch=WildflowerPatch(c);int q=PatchGrade(patch),n=WildflowerStems;  // ↳ Güte aus dem Zustand bei Ankunft.
        var m=LandMemory();  // ↳ Legt die Bewuchsdaten bei Bedarf mit den Startwerten an.
        foreach(var p in patch)m.Flowers[p.Index]=(byte)(m.Flowers[p.Index]/3);  // ↳ Ein Drittel der Blüten bleibt stehen, das Gras bleibt unverändert.
        int bag=Math.Min(n,F.Free(true));F.Bag[Wildflower][q]+=bag;F.House[Wildflower][q]+=n-bag;  // ↳ Wie Eier und Obst: erst der Korb, dann das Haus.
        F.Collection[Wildflower]=F.Collection.GetValueOrDefault(Wildflower)+n;  // ↳ Zählt für die Hofchronik.
        F.Log.Harvest[Wildflower]=F.Log.Harvest.GetValueOrDefault(Wildflower)+n;F.Log.Grades[q]+=n;  // ↳ Tagesbericht und Güteverteilung.
        Collect(Wildflower,q);  // ↳ Wiesenblumen kommen ins Sammelbuch (BP-090.05).
        S.Lots.Add(new(F.Next++,Wildflower,q,n,F.Day,F.Day+ShelfLife(Wildflower)-1));  // ↳ Eine Charge mit der Frist ab heute.
        GroundRevision++;CoverRevision++;  // ↳ Die Wiese zeigt die geschnittenen Blüten sofort.
        return Yes($"Drei Stiele Wiesenblumen in Güte {Content.Quality[q]} geschnitten. Die Floristik bindet daraus einen Wiesenstrauß.");  // ↳ Weist auf den nächsten Schritt hin.
    }  // ↳ Ende von CutWildflowers
}  // ↳ Ende der Wiesenblumen.
