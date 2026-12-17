using Bloom;
namespace Tal;

// Zweiter Abschnitt des Einstiegs: vom ersten Verkauf zum laufenden Hof.
// Die drei Ziele sind reine Ableitungen aus Beeten, Wareneingang und Verkaufszähler. Es gibt dafür kein Feld im Spielstand.
public sealed record GrowthGoal(string Key,string Title,string Short,int Have,int Need)
{
    public bool Met=>Have>=Need;
}

public sealed partial class Valley
{
    public const int StarterBeds=3,StarterSales=4,SeasonedSales=12;
    int SoldUnits=>(int)Math.Min(int.MaxValue,F.Stats.GetValueOrDefault("sold"));
    // Ein Einkauf zählt erst, wenn Ware aus dem Fachmarkt am Hof abgeladen wurde.
    // BP-065.23 · A purchase that went back to the store still counts: the farm has bought and collected once.
    public bool HasBought=>S.Retail is {} shop&&(shop.Shelves.Values.Any(s=>s.Received>0)||shop.LastSlip is {Returned:true});
    public IReadOnlyList<GrowthGoal> GrowthGoals()=>[
        new("beds","Drei Beete bewirtschaften","Beete",Math.Min(F.Tiles.Count,StarterBeds),StarterBeds),
        new("supply","Im Fachmarkt einkaufen und abholen","Einkauf",HasBought?1:0,1),
        new("sales","Vier Stück Ernte verkaufen","Verkauft",Math.Min(SoldUnits,StarterSales),StarterSales)];
    // Wer schon lange verkauft, braucht den Abschnitt nicht mehr, auch ohne Einkauf oder mit weniger Beeten.
    public bool Established=>HasSold&&(SoldUnits>=SeasonedSales||F.Tiles.Count>=StarterBeds&&SoldUnits>=StarterSales&&HasBought);
    // Alle Beete des Abschnitts sind bestellt und versorgt.
    bool Tended=>F.Tiles.Count>=StarterBeds&&F.Tiles.All(t=>t.Crop!=""&&!Thirsty(t));
}
