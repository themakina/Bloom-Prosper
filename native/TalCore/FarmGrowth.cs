using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Zweiter Abschnitt des Einstiegs: vom ersten Verkauf zum laufenden Hof.
// Die drei Ziele sind reine Ableitungen aus Beeten, Wareneingang und Verkaufszähler. Es gibt dafür kein Feld im Spielstand.
// Nur der Tag `Settled` hält fest, dass der Hof schon lief, bevor ein Beet wegfiel, ein neuer Einkaufszettel kam oder Ware zurückging (BP-136.09).
public sealed record GrowthGoal(string Key,string Title,string Short,int Have,int Need)  // ↳ Definiert den Datensatz GrowthGoal
{  // ↳ Beginn von GrowthGoal
    public bool Met=>Have>=Need;  // ↳ Met liefert Have>=Need
}  // ↳ Ende von GrowthGoal

public sealed partial class Valley  // ↳ Definiert die Klasse Valley
{  // ↳ Beginn von Valley
    public const int StarterBeds=3,StarterSales=4,SeasonedSales=12;  // ↳ Legt StarterBeds, StarterSales, SeasonedSales vom Typ int an
    int SoldUnits=>(int)Math.Min(int.MaxValue,F.Stats.GetValueOrDefault("sold"));  // ↳ SoldUnits liefert (int)Math.Min(int.MaxValue,F.Stats…
    // Ein Einkauf zählt erst, wenn Ware aus dem Fachmarkt am Hof abgeladen wurde.
    // BP-065.23 · Für die Einführung zählt auch ein Kauf, der nach dem Abholen zurückging.
    public bool HasBought=>S.Retail is {} shop&&(shop.Shelves.Values.Any(s=>s.Received>0)||shop.LastSlip is {Returned:true});  // ↳ HasBought liefert S.Retail is {} shop&&(shop.Shelves.Values…
    public IReadOnlyList<GrowthGoal> GrowthGoals()=>[  // ↳ GrowthGoals liefert [ new("beds","Drei Beete bewirtschaften"…
        new("beds","Drei Beete bewirtschaften","Beete",Math.Min(F.Tiles.Count,StarterBeds),StarterBeds),  // ↳ Ergänzt die Deklaration von GrowthGoals
        new("supply","Im Fachmarkt einkaufen und abholen","Einkauf",HasBought?1:0,1),  // ↳ Ergänzt die Deklaration von GrowthGoals
        new("sales","Vier Stück Ernte verkaufen","Verkauft",Math.Min(SoldUnits,StarterSales),StarterSales)];  // ↳ Ergänzt die Deklaration von GrowthGoals
    // Wer schon lange verkauft, braucht den Abschnitt nicht mehr, auch ohne Einkauf oder mit weniger Beeten.
    public bool Established=>F.Settled>0||HasSold&&(SoldUnits>=SeasonedSales||F.Tiles.Count>=StarterBeds&&SoldUnits>=StarterSales&&HasBought);  // ↳ Ein festgehaltener Tag hält den Hof laufend, sonst gelten Verkäufe, Beete und Einkauf.
    // Verkäufe zählen nur aufwärts. Zurückfallen kann der laufende Hof nur durch weniger Beete, durch einen neuen Einkaufszettel nach einer vollständigen Rückgabe
    // oder durch die Rückgabe der übrigen abgeholten Ware, solange der letzte Zettel noch nicht abgeholt ist.
    // Diese Wege rufen KeepEstablished vor ihrer Änderung, damit Zeile, Lernweg und Talgeschichte nicht wieder in den Einstieg wechseln (BP-136.09).
    internal void KeepEstablished(){if(F.Settled==0&&Established)F.Settled=F.Day;}  // ↳ Schreibt den Tag nur einmal und nur für einen schon laufenden Hof.
    // Alle Beete des Abschnitts sind bestellt und versorgt.
    bool Tended=>F.Tiles.Count>=StarterBeds&&F.Tiles.All(t=>t.Crop!=""&&!Thirsty(t));  // ↳ Tended liefert F.Tiles.Count>=StarterBeds&&F.Tiles.All(t…
    // Ein bestelltes Beet zählt wie ein angelegtes. So verlangen Zeile und Lernweg es nicht erneut (BP-136.09).
    internal int BedsLaid=>F.Tiles.Count+Player.Jobs.Concat(Helper.Jobs).Count(j=>j.Tool=="hoe");  // ↳ Zählt fertige Beete und offene Beetaufträge der Figur und von Mira, je Auftrag ein Beet.
}  // ↳ Ende von Valley
