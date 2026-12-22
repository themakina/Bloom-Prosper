using Bloom;  // ↳ Nutzt Euro, Ergebnisse und das Hauptbuch des Kerns.
using static Bloom.Result;  // ↳ Kurzformen Yes und No für Rückmeldungen.
namespace Tal;  // ↳ Ordnet das Bentonit dem Tal zu.

// BP-040.07 · Bentonit auf sandigen Teilflächen. Der Gartenboden wechselt im Tal alle paar Meter zwischen Lehm, Sand,
// Humus und Ton (ClimateGrid.GroundAt). Sand verdunstet ein Drittel mehr als Lehm und trocknet deshalb schneller aus.
// Bentonit ist ein quellfähiges Tonmineral. Eingearbeitet in die oberen zehn Zentimeter hält es Wasser im Sand. Die
// Gabe gilt je Feld und nur für Sandfelder einer eigenen Freilandfläche: Lehm, Humus und Ton derselben Fläche bleiben
// unverändert. Behandelter Sand verdunstet 20 statt 33 Prozent mehr als Lehm. Das Mineral bleibt im Boden, auch wenn
// das Beet später umgebaut wird. Wirksam wird das nur, wenn die Naturregel „Mikroklima“ die Verdunstung im Beet zählt.

// Behandelte Felder im Spielstand: Feldnummern aufsteigend, bezahlter Betrag und Tag der ersten Gabe.
public sealed class BentoniteSoil  // ↳ Fehlt bei Höfen ohne Bentonit.
{  // ↳ Beginn von BentoniteSoil
    public const decimal KiloPrice=1.20m;  // ↳ Agrar-Bentonit im Baumarkt, 25 kg für 29,99 €.
    public const decimal Dose=.5m;  // ↳ Kilo je Quadratmeter für die erste Gabe in die oberen zehn Zentimeter.
    public const decimal CellPrice=Dose*KiloPrice;  // ↳ 0,60 € je Feld von einem Quadratmeter.
    public const float SandFactor=1.20f;  // ↳ Verdunstung von behandeltem Sand gegenüber Lehm, unbehandelt 1,33.
    public List<int> Cells {get;set;}=[];  // ↳ Behandelte Felder, aufsteigend und ohne Doppel.
    public decimal Paid;  // ↳ Bezahlt für alle Gaben zusammen.
    public int Since;  // ↳ Tag der ersten Gabe.
    internal bool Has(int index)=>Cells.BinarySearch(index)>=0;  // ↳ Schnelle Suche in der sortierten Liste.
    // Stimmiger Speicherteil: nur Sandfelder im Tal, aufsteigend, bezahlt nach Fläche, erste Gabe bis heute.
    internal bool Valid(uint seed,int day)  // ↳ Weist verfälschte Werte ab.
    {  // ↳ Beginn von Valid
        if(Cells.Count==0||Since<1||Since>day||Paid!=Cells.Count*CellPrice)return false;  // ↳ Ohne Feld keine Gabe, der Betrag folgt der Fläche.
        for(int i=0;i<Cells.Count;i++){  // ↳ Jedes Feld einzeln.
            int c=Cells[i];  // ↳ Feldnummer.
            if(c<0||c>=Cell.Count||i>0&&Cells[i-1]>=c)return false;  // ↳ Im Tal und streng aufsteigend.
            if(ClimateGrid.GroundAt(seed,Cell.At(c))!=SoilKind.Sand)return false;  // ↳ Bentonit liegt nur im Sand.
        }  // ↳ Ende der Felder
        return true;  // ↳ Alles stimmig.
    }  // ↳ Ende von Valid
}  // ↳ Ende von BentoniteSoil

// Angebot für eine Fläche: Sandfelder ohne Bentonit, Menge, Preis und Sperrgrund. Vorschau und Buchung rechnen gleich.
public sealed record BentoniteOffer(int Site,int Cells,decimal Kilos,decimal Cost,string Reason)  // ↳ Fläche, Felder, Kilo, Preis, Sperrgrund.
{  // ↳ Beginn von BentoniteOffer
    public bool Ok=>Reason=="";  // ↳ Ohne Sperrgrund ausführbar.
    internal int Day {get;init;}  // ↳ Tag des Angebots.
    internal int Revision {get;init;}  // ↳ Stand des Hofs beim Angebot.
    internal decimal Cash {get;init;}  // ↳ Kassenstand beim Angebot.
}  // ↳ Ende von BentoniteOffer

// Eine eigene Freilandfläche im Fenster „Bodenarten“: Boden in der Mitte, Felder, davon Sand und behandelter Sand, Feuchte.
public sealed record SoilPlot(int Id,string Name,SoilKind Centre,int Area,int Sand,int Treated,int Moisture)  // ↳ Zeile der Vergleichsliste.
{  // ↳ Beginn von SoilPlot
    // Boden der Fläche, wie er im Beet wirkt: Die Mitte bestimmt Verdunstung und Feuchte der ganzen Fläche.
    public string Soil=>Centre switch{SoilKind.Sand=>Treated==Sand&&Sand>0?"Sand mit Bentonit":"Sand",SoilKind.Humus=>"Humus",SoilKind.Ton=>"Ton",_=>"Lehm"};  // ↳ Name wie im Inspektor.
}  // ↳ Ende von SoilPlot

public sealed partial class ClimateGrid  // ↳ Ergänzt das Standortraster um das Bentonit.
{  // ↳ Beginn von ClimateGrid
    HashSet<int>? clay;  // ↳ Behandelte Felder dieses Tagesrasters, beim ersten Zugriff gelesen.
    // Liegt in diesem Feld Bentonit im Sand? Nach einer Gabe entsteht das Raster neu.
    internal bool Clay(int index)=>(clay??=farm.S.Bentonite?.Cells.ToHashSet()??[]).Contains(index);  // ↳ Liest den Spielstand einmal je Raster.
}  // ↳ Ende von ClimateGrid

public sealed partial class Valley  // ↳ Ergänzt das Tal um das Bentonit.
{  // ↳ Beginn von Valley
    public BentoniteSoil? Bentonite=>S.Bentonite;  // ↳ Für Fenster und Proben.
    // Bodenart an einem Feld, wie sie die Verdunstung bestimmt.
    public SoilKind SoilAt(Cell p)=>ClimateGrid.GroundAt(S.Seed,p);  // ↳ Dieselbe Karte wie Standortklima und Feuchte.
    // Liegt Bentonit in diesem Feld?
    public bool Clay(Cell p)=>p.Inside&&S.Bentonite?.Has(p.Index)==true;  // ↳ Nur behandelte Sandfelder.
    // Eigene Freilandfläche mit Gartenboden: Beet oder Teilfläche, kein Hochbeet, kein Gewächshaus.
    static bool GroundPlot(Site s)=>s is {Kind:"bed",Owner:0,Raised:false};  // ↳ Hochbeete haben eigene Erde.
    // Gibt es mindestens eine Fläche für die Liste? Der Eintrag unter „Möglichkeiten am Hof“ führt sonst zur Beetplanung (BP-136.01).
    public bool SoilPlotsExist=>S.Sites.Any(s=>GroundPlot(s)&&F.Find(s.Id)!=null);  // ↳ Dieselbe Auswahl wie SoilPlots, ohne Felder und Böden zu lesen.
    static string SoilWord(SoilKind k)=>k switch{SoilKind.Sand=>"Sand",SoilKind.Humus=>"Humus",SoilKind.Ton=>"Ton",_=>"Lehm"};  // ↳ Name der Bodenart.
    // Felder einer Fläche im Tal.
    static List<Cell> PlotCells(Site s)=>s.Cells().Where(c=>c.Inside).Distinct().ToList();  // ↳ Ohne Felder außerhalb der Karte.

    // Eigene Freilandfläche mit Sand in der Mitte. Das Weltmenü eines bepflanzten Beets führt dann zu den Bodenarten (BP-040.07).
    public bool SandyPlot(int site)=>By(site) is {} s&&GroundPlot(s)&&F.Find(site)!=null&&SoilAt(CentreOf(s))==SoilKind.Sand;  // ↳ Dieselbe Mitte wie in Liste und Angebot, Hochbeete und Gewächshäuser zählen nicht.
    // Vergleichsliste für das Fenster: Flächen mit Sand in der Mitte zuerst, unbehandelte davor, dann die übrigen.
    public IReadOnlyList<SoilPlot> SoilPlots()  // ↳ Liste ohne Buchung.
    {  // ↳ Beginn von SoilPlots
        var list=new List<SoilPlot>();  // ↳ Sammelt die Zeilen.
        foreach(var site in S.Sites.Where(GroundPlot)){  // ↳ Eigene Beete und Teilflächen im Freiland.
            if(F.Find(site.Id) is not {} tile)continue;  // ↳ Nur angelegte Flächen.
            var cells=PlotCells(site);  // ↳ Felder der Fläche.
            var sand=cells.Where(c=>SoilAt(c)==SoilKind.Sand).ToList();  // ↳ Sandfelder darunter.
            string crop=tile.Crop!=""&&Content.Goods.TryGetValue(tile.Crop,out var g)?g.Name:"Leer";  // ↳ Kultur oder leer.
            string name=crop+(site.Form?.Slice!=null?" · Teilfläche ":" · Beet ")+site.Id;  // ↳ Kultur, Art der Fläche und Nummer.
            list.Add(new(site.Id,name,SoilAt(CentreOf(site)),cells.Count,sand.Count,sand.Count(Clay),Game.Moisture(tile)));  // ↳ Mitte, Fläche, Sand, Bentonit, Feuchte.
        }  // ↳ Ende der Flächen
        return list.OrderBy(p=>p.Centre==SoilKind.Sand?p.Treated<p.Sand?0:1:p.Sand>0?2:3).ThenBy(p=>p.Id).ToList();  // ↳ Offener Sand zuerst.
    }  // ↳ Ende von SoilPlots

    // Vorschau der Gabe für eine Fläche. Nur ihre Sandfelder ohne Bentonit werden behandelt.
    public BentoniteOffer BentoniteOffer(int site)  // ↳ Liefert Menge, Preis und Sperrgrund ohne Buchung.
    {  // ↳ Beginn von BentoniteOffer
        BentoniteOffer Quote(int cells,string reason){decimal kilos=cells*BentoniteSoil.Dose,cost=cells*BentoniteSoil.CellPrice;  // ↳ Menge und Preis nach Fläche.
            return new(site,cells,kilos,cost,reason){Day=F.Day,Revision=Revision,Cash=F.Money};}  // ↳ Hält Tag, Hofstand und Kasse fest.
        if(By(site) is not {} plot||F.Find(site)==null||plot.Owner!=0||plot.Kind!="bed")return Quote(0,"Wähle ein eigenes Beet im Freiland.");  // ↳ Nur eigener Gartenboden.
        if(plot.Raised)return Quote(0,"Hochbeete haben eigene Erde. Bentonit gehört in sandigen Gartenboden.");  // ↳ Kein Sand unter der Füllung.
        var cells=PlotCells(plot);  // ↳ Felder der Fläche.
        var sand=cells.Where(c=>SoilAt(c)==SoilKind.Sand).ToList();  // ↳ Nur Sand.
        var open=sand.Where(c=>!Clay(c)).ToList();  // ↳ Sand ohne Bentonit.
        var centre=SoilAt(CentreOf(plot));  // ↳ Boden in der Mitte bestimmt das Beet.
        string reason=sand.Count==0?$"Diese Fläche liegt auf {SoilWord(centre)}. Bentonit gehört nur auf Sand.":  // ↳ Kein Sand, keine Gabe.
            centre!=SoilKind.Sand?$"Die Mitte dieser Fläche liegt auf {SoilWord(centre)}. Teile das Beet, damit der Sandstreifen eine eigene Teilfläche bekommt.":  // ↳ Sonst wirkte die Gabe nicht auf das Beet.
            open.Count==0?"Der Sand dieser Fläche hat schon Bentonit.":  // ↳ Keine zweite Gabe.
            Nature.Climate==0?"Die Naturregel „Mikroklima“ ist aus. Bentonit hätte im Beet keine Wirkung.":"";  // ↳ Ohne Verdunstung im Beet kein Nutzen.
        if(reason!="")return Quote(reason=="Der Sand dieser Fläche hat schon Bentonit."?0:open.Count,reason);  // ↳ Nennt die Menge, wenn nur die Regel fehlt.
        decimal cost=open.Count*BentoniteSoil.CellPrice;  // ↳ Preis der offenen Sandfelder.
        reason=F.Money<cost?$"Für das Bentonit fehlen {Euro.Show(cost-F.Money)}.":  // ↳ Nennt den fehlenden Betrag.
            !WaterBudget(cost)?"Der heutige Buchungsrahmen ist ausgeschöpft.":"";  // ↳ Hält den Tagesrahmen des Hauptbuchs ein.
        return Quote(open.Count,reason);  // ↳ Angebot für alle offenen Sandfelder.
    }  // ↳ Ende von BentoniteOffer

    // Gabe: Bentonit auf die Sandfelder der Fläche, Lehm und andere Böden bleiben unberührt. Gebucht wird nur das gezeigte Angebot.
    public Result SpreadBentonite(BentoniteOffer quote)  // ↳ Bucht und verteilt.
    {  // ↳ Beginn von SpreadBentonite
        if(quote==null)return No("Prüfe die Gabe erneut.");  // ↳ Ohne Angebot keine Buchung.
        var offer=BentoniteOffer(quote.Site);  // ↳ Rechnet das Angebot am heutigen Stand neu.
        if(offer!=quote)return No("Der Hof oder die Kasse haben sich geändert. Prüfe die Gabe erneut.");  // ↳ Verhindert Doppelgabe und veraltete Preise.
        if(!offer.Ok)return No(offer.Reason);  // ↳ Nennt den Sperrgrund.
        var plot=By(offer.Site)!;var cells=PlotCells(plot);  // ↳ Fläche und Felder.
        var added=cells.Where(c=>SoilAt(c)==SoilKind.Sand&&!Clay(c)).Select(c=>c.Index).ToList();  // ↳ Genau die angebotenen Sandfelder.
        Pay("Bentonit",offer.Cost,"bentonite",0,plot.Id);  // ↳ Bucht das Mineral über den gemeinsamen Buchungsweg.
        var soil=S.Bentonite??=new(){Since=F.Day};  // ↳ Erste Gabe legt den Speicherteil an.
        soil.Cells=soil.Cells.Concat(added).Distinct().Order().ToList();soil.Paid+=offer.Cost;  // ↳ Sortiert und bezahlt nach Fläche.
        climate=null;Revision++;  // ↳ Das Standortraster und alle Angebote rechnen neu.
        int other=cells.Count-cells.Count(c=>SoilAt(c)==SoilKind.Sand);  // ↳ Felder mit anderem Boden auf derselben Fläche.
        string kilos=Measures.Show(offer.Kilos,Unit.Kilogram);  // ↳ Menge mit Einheit.
        return Yes($"Bentonit auf {added.Count} m² Sand eingearbeitet   ·   {kilos}   ·   −{Euro.Show(offer.Cost)}"+  // ↳ Meldet Fläche, Menge und Preis.
            (other>0?$"   ·   {other} m² {(other==1?"bleibt":"bleiben")} unbehandelt":""));  // ↳ Nennt den unbehandelten Rest.
    }  // ↳ Ende von SpreadBentonite
}  // ↳ Ende von Valley
