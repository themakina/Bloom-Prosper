using Bloom;  // ↳ Nutzt Euro, Ergebnisse und das Hauptbuch des Kerns.
using static Bloom.Result;  // ↳ Kurzformen Yes und No für Rückmeldungen.
namespace Tal;  // ↳ Ordnet den Schlauchwagen dem Tal zu.

// BP-042.09 · Schlauchwagen am Brunnen. Ein Wagen mit zehn Metern Schlauch steht am Brunnen. Der Schlauch folgt denselben
// freien Feldern wie die Figur und muss um Gebäude, Zäune und Beete herumgeführt werden. Liegt der Eingang eines eigenen
// Beets auf diesem Weg höchstens zehn Meter vom Brunnen entfernt, füllt die Figur ihre Kanne am Beet aus dem Schlauch.
// Der Gang zum Brunnen und zurück entfällt, Wasser, Füllmenge und Fülldauer bleiben gleich: Der Schlauch zapft denselben
// Brunnen an und bucht dieselbe Entnahme wie die Kanne am Brunnen. An einem Tag mit Dauerfrost ist der Schlauch
// eingefroren. Nur die eigene Figur nutzt den Schlauch, Mira und Angestellte gehen weiter zum Brunnen.

// Zustand des Wagens im Spielstand: Kauftag, Kannenfüllungen am Schlauch und die dabei gesparten Gehmeter.
public sealed class HoseCart  // ↳ Fehlt bei Höfen ohne Schlauchwagen.
{  // ↳ Beginn von HoseCart
    public const decimal Price=39m;  // ↳ Wagen mit Schlauch, Kupplung und Spritze.
    public const int Length=10;  // ↳ Meter Schlauch auf dem Wagen.
    public int Since;  // ↳ Tag des Kaufs.
    public int Taps;  // ↳ Kannenfüllungen am Schlauch seit dem Kauf.
    public double Saved;  // ↳ Gesparte Gehmeter: Weg zum Brunnen und zurück abzüglich des direkten Wegs.
    // Reicht der Schlauch über diese Weglänge? Zehn Meter sind erreichbar, mehr nicht, ohne freien Weg nie.
    public static bool Within(double? metres)=>metres is {} m&&m<=Length+1e-9;  // ↳ Dieselbe Grenze für Gießen, Vorschau und Fenster.
    // Stimmiger Speicherteil: gekauft bis heute, Zähler nicht negativ und endlich.
    internal bool Valid(int day)=>Since>=1&&Since<=day&&Taps>=0&&double.IsFinite(Saved)&&Saved>=0&&Saved<=1e7;  // ↳ Weist verfälschte Werte ab.
}  // ↳ Ende von HoseCart

// Kaufangebot für den Schlauchwagen. Vorschau und Buchung rechnen mit derselben Funktion.
public sealed record HoseOffer(decimal Cost,string Reason)  // ↳ Preis und Sperrgrund.
{  // ↳ Beginn von HoseOffer
    public bool Ok=>Reason=="";  // ↳ Ohne Sperrgrund ist das Angebot ausführbar.
    internal int Day {get;init;}  // ↳ Tag des Angebots.
    internal int Revision {get;init;}  // ↳ Stand des Hofs beim Angebot.
    internal decimal Cash {get;init;}  // ↳ Kassenstand beim Angebot.
}  // ↳ Ende von HoseOffer

// Ein eigenes Beet im Fenster: Name, Schlauchweg in Metern (null ohne freien Weg) und ob der Schlauch es erreicht.
public sealed record HoseBed(int Id,string Name,double? Metres,bool Reached);  // ↳ Zeile der Reichweitenliste.

public sealed partial class Valley  // ↳ Ergänzt das Tal um den Schlauchwagen.
{  // ↳ Beginn von Valley
    public HoseCart? Hose=>S.Hose;  // ↳ Für Fenster und Proben.
    (WayMap Map,Cell Start,double[] Field)? hoseField;  // ↳ Letzte Schlauchkarte. Ein Umbau ersetzt die Wegekarte und damit auch diese.

    // Kürzeste Schlauchlänge vom Startfeld zu jedem Feld des Hofs in Metern. Der Schlauch nimmt dieselben freien Schritte
    // wie die Figur (WayMap.Edge, schräg nur mit freien Schultern und ohne Hauskante) und misst jeden Schritt wie der Weg
    // (WayMap.Distance, am Hang etwas länger). Anders als die Wegsuche zählt nur die Länge, nicht der schnellere Belag.
    internal static double[] HoseField(WayMap map,Cell start)  // ↳ Dijkstra über die Meter.
    {  // ↳ Beginn von HoseField
        var field=new double[Cell.Count];  // ↳ Ein Wert je Feld des Hofs.
        Array.Fill(field,double.PositiveInfinity);  // ↳ Zunächst ist kein Feld erreicht.
        if(!start.Inside||!map.Free(start))return field;  // ↳ Ohne freien Anschluss reicht der Schlauch nirgends hin.
        field[start.Index]=0;  // ↳ Am Brunnen beginnt der Schlauch.
        var open=new PriorityQueue<Cell,(double Metres,int Index)>();  // ↳ Gleich lange Wege in fester Feldreihenfolge.
        open.Enqueue(start,(0,start.Index));  // ↳ Beginnt am Anschluss.
        while(open.TryDequeue(out var p,out var key)){  // ↳ Nimmt immer das nächstgelegene offene Feld.
            if(key.Metres>field[p.Index])continue;  // ↳ Ein längst kürzer erreichtes Feld ist erledigt.
            for(int dx=-1;dx<=1;dx++)for(int dz=-1;dz<=1;dz++){  // ↳ Die acht Nachbarn wie beim Gehen.
                if(dx==0&&dz==0)continue;  // ↳ Kein Schritt auf der Stelle.
                var q=p.Offset(dx,dz);  // ↳ Nachbarfeld.
                if(!q.Inside||!map.Edge(p,q))continue;  // ↳ Nur freie Schritte innerhalb des Hofs.
                double metres=key.Metres+map.Distance(p,q);  // ↳ Länge bis zum Nachbarn.
                if(metres>=field[q.Index])continue;  // ↳ Nur kürzere Wege ersetzen den bisherigen.
                field[q.Index]=metres;open.Enqueue(q,(metres,q.Index));  // ↳ Merkt den kürzeren Weg vor.
            }  // ↳ Ende der Nachbarn.
        }  // ↳ Ende der Suche.
        return field;  // ↳ Meter je Feld, unendlich ohne freien Weg.
    }  // ↳ Ende von HoseField

    // Schlauchlänge vom Brunnen zum Feld in Metern, null ohne freien Weg. Die Karte gilt bis zum nächsten Umbau.
    public double? HoseMetres(Cell goal)  // ↳ Länge des Schlauchwegs.
    {  // ↳ Beginn von HoseMetres
        var start=Well.Door;  // ↳ Der Wagen steht am Brunnen, der Schlauch beginnt am Zapfplatz.
        if(hoseField is not {} known||!ReferenceEquals(known.Map,Map)||known.Start!=start)  // ↳ Neu rechnen nach Umbau oder anderem Brunnen.
            hoseField=known=(Map,start,HoseField(Map,start));  // ↳ Einmal je Wegekarte.
        if(!goal.Inside)return null;  // ↳ Außerhalb des Hofs liegt kein Schlauch.
        double metres=known.Field[goal.Index];  // ↳ Gemessene Länge.
        return double.IsInfinity(metres)?null:metres;  // ↳ Ohne freien Weg keine Länge.
    }  // ↳ Ende von HoseMetres

    // Dauerfrost: Bleibt der Tag am Landhaus bei höchstens 0 °C, ist das Wasser im Schlauch gefroren.
    public bool HoseFrozen=>HeatToday<=0;  // ↳ Dieselbe Tagestemperatur wie Talbote und Wetterstation.

    // Erreicht der Schlauch heute dieses Feld? Wagen vorhanden, kein Dauerfrost und freier Weg von höchstens zehn Metern.
    public bool HoseReaches(Cell goal)=>S.Hose!=null&&!HoseFrozen&&HoseCart.Within(HoseMetres(goal));  // ↳ Zehn Meter sind erreichbar, mehr nicht.

    // Füllt die eigene Figur die Kanne für dieses eigene Beet heute am Schlauch? Für Vorschauen im Fenster.
    public bool HosedBed(int site)=>By(site) is {Grows:true,Owner:0} bed&&HoseReaches(bed.Door);  // ↳ Dieselbe Regel wie beim Gießen.

    // Gießt die eigene Figur dieses Beet mit Schlauch? Nur Gießaufträge an eigenen Beeten, gemessen am Beeteingang.
    internal bool HoseServes(Agent a,TaskOrder j)=>a==Player&&j.Tool=="water"&&By(j.Id) is {Grows:true,Owner:0} bed&&  // ↳ Nur die Hofperson und nur Beete.
        bed.Door==j.Goal&&HoseReaches(j.Goal);  // ↳ Am Eingang des Beets, wo auch gegossen wird.

    // Haken im Arbeitsschritt (Activity.Step): Fehlt Wasser in der Kanne, liefert der Schlauch das Ziel der Füllung. Statt am
    // Brunnen füllt die Figur die Kanne am Beet. Zählt die Füllung und den gesparten Weg. Ohne Schlauch bleibt es beim Brunnen.
    internal Cell? HoseDoor(Agent a,TaskOrder j)  // ↳ Ziel des Füllauftrags oder null.
    {  // ↳ Beginn von HoseDoor
        if(!HoseServes(a,j))return null;  // ↳ Weiter mit dem Gang zum Brunnen.
        var hose=S.Hose!;  // ↳ Der vorhandene Wagen.
        hose.Taps++;  // ↳ Eine Kannenfüllung mehr am Schlauch.
        hose.Saved+=Detour(a.At,j.Goal);  // ↳ Weg über den Brunnen abzüglich des direkten Wegs.
        return j.Goal;  // ↳ Gefüllt wird am Beeteingang.
    }  // ↳ Ende von HoseDoor

    // Speicherprüfung eines Füllauftrags am Beet: Es gibt einen Schlauchwagen, der Auftrag gehört der Hofperson und steht
    // direkt vor dem Gießen desselben eigenen Beets an dessen Eingang. Die Reichweite prüft der Haken beim Einreihen. Ein
    // schon eingereihter Auftrag bleibt gültig, auch wenn über Nacht Frost kommt oder ein Umbau den Weg verlängert.
    internal bool ValidHoseFill(Agent a,TaskOrder fill)  // ↳ Für SnapshotRules.
    {  // ↳ Beginn von ValidHoseFill
        int k=a.Jobs.IndexOf(fill);  // ↳ Stelle des Füllauftrags.
        return S.Hose!=null&&a==Player&&fill.Tool=="fill"&&fill.Id==Well.Id&&k>=0&&k+1<a.Jobs.Count&&  // ↳ Wagen, Hofperson, Folgeauftrag.
            a.Jobs[k+1] is {Tool:"water"} next&&next.Goal==fill.Goal&&  // ↳ Gießen am selben Eingang.
            By(next.Id) is {Grows:true,Owner:0} bed&&bed.Door==fill.Goal;  // ↳ Eingang eines eigenen Beets.
    }  // ↳ Ende von ValidHoseFill

    // Gehmeter eines Wegs, wie die Figur ihn läuft, null ohne Zugang.
    double? Walked(Cell from,Cell to)  // ↳ Summe der Schritte.
    {  // ↳ Beginn von Walked
        if(Map.Find(from,to) is not {} road)return null;  // ↳ Ohne Weg keine Länge.
        double metres=0;var at=from;  // ↳ Beginnt am Startfeld.
        foreach(var cell in road){metres+=Map.Distance(at,cell);at=cell;}  // ↳ Addiert jeden Schritt.
        return metres;  // ↳ Gelaufene Meter.
    }  // ↳ Ende von Walked

    // Gesparter Weg einer Füllung am Schlauch: vom Standort zum Brunnen und weiter zum Beet statt direkt zum Beet.
    double Detour(Cell at,Cell bed)=>Walked(at,Well.Door) is {} there&&Walked(Well.Door,bed) is {} back&&Walked(at,bed) is {} direct?  // ↳ Alle drei Wege bestehen.
        Math.Max(0,there+back-direct):0;  // ↳ Nie negativ.

    // Vorschau des Kaufs. Ein Hof kauft den Wagen nur einmal.
    public HoseOffer HoseOffer()  // ↳ Liefert Preis und Sperrgrund ohne Buchung.
    {  // ↳ Beginn von HoseOffer
        decimal cost=HoseCart.Price;  // ↳ Wagen mit zehn Metern Schlauch.
        string reason=S.Hose!=null?"Der Schlauchwagen steht schon am Brunnen.":  // ↳ Nur ein Wagen je Hof.
            F.Money<cost?$"Für den Schlauchwagen fehlen {Euro.Show(cost-F.Money)}.":  // ↳ Nennt den fehlenden Betrag.
            !WaterBudget(cost)?"Der heutige Buchungsrahmen ist ausgeschöpft.":"";  // ↳ Hält den Tagesrahmen des Hauptbuchs ein.
        return new(cost,reason){Day=F.Day,Revision=Revision,Cash=F.Money};  // ↳ Hält Tag, Hofstand und Kasse für die Bestätigung fest.
    }  // ↳ Ende von HoseOffer

    // Kauf: Der Wagen steht ab sofort am Brunnen. Gebucht wird nur das Angebot, das die Spielerin gesehen hat.
    public Result BuyHose(HoseOffer quote)  // ↳ Kauft den Wagen.
    {  // ↳ Beginn von BuyHose
        if(quote==null)return No("Prüfe den Kauf erneut.");  // ↳ Ohne Angebot keine Buchung.
        var offer=HoseOffer();  // ↳ Rechnet das Angebot am heutigen Stand neu.
        if(offer!=quote)return No("Der Hof oder die Kasse haben sich geändert. Prüfe den Kauf erneut.");  // ↳ Verhindert Doppelkauf und veraltete Preise.
        if(!offer.Ok)return No(offer.Reason);  // ↳ Nennt den Sperrgrund.
        Pay("Ausrüstung",offer.Cost,"hose");  // ↳ Bucht den Kauf als Gerät über den gemeinsamen Buchungsweg.
        S.Hose=new(){Since=F.Day};  // ↳ Wagen am Brunnen, Zähler leer.
        Revision++;  // ↳ Neuer Hofstand für Angebote, Gartenrunde und Vorschau.
        int reached=HoseBeds().Count(b=>b.Reached);  // ↳ Beete, die der Schlauch heute erreicht.
        return Yes($"Schlauchwagen am Brunnen   ·   {HoseCart.Length} m Schlauch   ·   {reached} {(reached==1?"Beet":"Beete")} in Reichweite   ·   −{Euro.Show(offer.Cost)}");  // ↳ Meldet Reichweite und Preis.
    }  // ↳ Ende von BuyHose

    // Alle eigenen Beete mit Schlauchweg, die erreichbaren zuerst nach Länge, dann die übrigen nach Nummer.
    public IReadOnlyList<HoseBed> HoseBeds()  // ↳ Liste für das Fenster.
    {  // ↳ Beginn von HoseBeds
        var list=new List<HoseBed>();  // ↳ Sammelt die Zeilen.
        foreach(var site in S.Sites.Where(x=>x.Grows&&x.Owner==0)){  // ↳ Eigene Beete und Pflanzplätze.
            if(F.Find(site.Id) is not {} tile)continue;  // ↳ Nur angelegte Beete.
            double? metres=HoseMetres(site.Door);  // ↳ Länge des Schlauchwegs zum Eingang.
            string name=(tile.Crop!=""&&Content.Goods.TryGetValue(tile.Crop,out var crop)?crop.Name:"Leer")+(site.Kind=="glass"?" · Gewächshaus ":" · Beet ")+site.Id;  // ↳ Kultur, Art des Platzes und Nummer.
            list.Add(new(site.Id,name,metres,S.Hose!=null&&!HoseFrozen&&HoseCart.Within(metres)));  // ↳ Dieselbe Regel wie beim Gießen.
        }  // ↳ Ende der Beete.
        return list.OrderBy(b=>HoseCart.Within(b.Metres)?0:1).ThenBy(b=>b.Metres??double.MaxValue).ThenBy(b=>b.Id).ToList();  // ↳ In Reichweite zuerst, dann nach Länge.
    }  // ↳ Ende von HoseBeds
}  // ↳ Ende von Valley
