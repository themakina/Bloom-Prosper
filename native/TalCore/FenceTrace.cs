using Bloom;  // ↳ Rechnet nur den Gesamtpreis der gezeichneten Länge in Cent ab.
using System.Numerics;  // ↳ Die Mittellinie liegt in Weltmetern vor.
using System.Text.Json.Serialization;  // ↳ Alte Zäune behalten ihre Felder.
namespace Tal;  // ↳ Geometrie, Bau und Bewegung verwenden denselben Verlauf.

public sealed class FenceTrace  // ↳ Teilt die gezeichnete Mittellinie nur für Abrechnung und abschnittsweisen Rückbau.
{
    public sealed class Piece  // ↳ Ein Teilobjekt je durchlaufener Zelle, auch bei einer Rückkehr in dieselbe Zelle.
    {
        internal readonly List<(Vector2 A,Vector2 B)> Rails=[];  // ↳ Die Streben enden ohne Lücke am nächsten Teilstück.
        internal readonly List<Vector2> Stakes=[];  // ↳ Jeder Pfosten hat genau einen Eigentümer.
        internal readonly List<Footprint> Bounds=[];  // ↳ Die Kollision folgt der tatsächlichen Holzbreite.
        public decimal Price {get;internal set;}  // ↳ Der anteilige Wert dieses abbaubaren Teils, kein zusätzlicher Kaufpreis.
        internal int Order;  // ↳ Die Reihenfolge bei Baubeginn bindet die fortlaufenden IDs auch nach Teilabbau an den Auftrag.
        internal Cell[] Touched=[];  // ↳ Dazu zählen auch überstehende Pfosten an Grundstücksgrenzen.
        public IReadOnlyList<(Vector2 A,Vector2 B)> Spans=>Rails;  // ↳ Das 3D-Modell verwendet die ungerundeten Endpunkte.
        public IReadOnlyList<Vector2> Posts=>Stakes;  // ↳ Die Stützen folgen der Bogenlänge statt dem Raster.
    }
    readonly Dictionary<Cell,Piece> parts=[];  // ↳ Die erste Berührung bestimmt die Reihenfolge der Segmente.
    public int Segments {get;}  // ↳ Die Zahl der benötigten Zaunelemente hängt allein von der gezeichneten Länge ab.
    public decimal Price {get;}  // ↳ Ein freier Strich hat unabhängig von seiner Lage einen einzigen Preis.
    public IReadOnlyList<Cell> Cells {get;}  // ↳ Standorte für Kollision und Rückbau sind unabhängig von der Anzahl gekaufter Elemente.
    public Piece this[Cell cell]=>parts[cell];  // ↳ Ein abgebautes Stück wird von keinem Nachbarn nachgezeichnet.
    internal bool Contains(Cell cell)=>parts.ContainsKey(cell);  // ↳ Prüft die Zuordnung im Spielstand.
    static readonly System.Runtime.CompilerServices.ConditionalWeakTable<CircularWalk,FenceTrace> layouts=new();  // ↳ Behält die Geometrie mehrerer lebender Zäune, ohne verworfene Entwürfe zu sammeln.
    [ThreadStatic] static CircularWalk? last;  // ↳ Aufeinanderfolgende Teile desselben Zauns teilen die Auswertung.
    [ThreadStatic] static FenceTrace? cached;  // ↳ Hält nur die zuletzt benötigte Linie fest.
    public static FenceTrace For(CircularWalk arc){  // ↳ Keine Abhängigkeit von der Kamera oder der Zahl der Mausereignisse.
        if(ReferenceEquals(last,arc)&&cached!=null)return cached;  // ↳ Nutzt die bereits geschnittenen Streben erneut.
        var trace=layouts.GetValue(arc,static line=>last==line&&cached!=null?cached:new FenceTrace(line));  // ↳ Nach dem Laden können mehrere gleichwertige Datensätze denselben Verlauf nutzen.
        last=arc;cached=trace;return trace;  // ↳ Veröffentlicht nur vollständig berechnete Abschnitte.
    }

    internal static bool ConsistentMoves(List<Site> sites){  // ↳ Der Spielstand darf keine einzelne freie Strebe aus einer verschobenen Linie lösen.
        if(!sites.Any(s=>s.Fence?.FenceDelta!=null))return true;  // ↳ Bei alten Höfen ohne Umzug gilt die bisherige Prüfung.
        Dictionary<(CircularWalk Shape,int First),Cell?> shifts=[];  // ↳ Ein späterer Neubau auf derselben Ursprungslinie hat eine andere Startkennung.
        Dictionary<CircularWalk,int> origins=[];  // ↳ Getrennte Aufträge können nicht dieselbe vollständige Ziellinie beanspruchen.
        foreach(var site in sites){  // ↳ Nur nach der Einzelprüfung aller Teilstücke aufrufen.
            if(site.Fence is not {} line)continue;  // ↳ Rasterzäune besitzen keinen gemeinsamen Verlauf.
            int first=site.Id-For(line)[site.At].Order;  // ↳ Beim Neubau werden alle Abschnitte fortlaufend nummeriert.
            var key=(line with{FenceDelta=null},first);  // ↳ Ursprüngliche Koordinaten und Startkennung bilden zusammen den Auftrag.
            if(first<1||shifts.TryGetValue(key,out var delta)&&delta!=line.FenceDelta)return false;  // ↳ Alle verbliebenen Teile müssen denselben Versatz aufweisen.
            if(origins.TryGetValue(line,out int prior)&&prior!=first)return false;  // ↳ Auch nach Abbau darf keine andere Linie die Lücken übernehmen.
            shifts[key]=line.FenceDelta;origins[line]=first;  // ↳ Ein ausgelassenes Stück muss nicht mehr vorhanden sein.
        }  // ↳ Ende des Vergleichs.
        return true;  // ↳ Alle vorhandenen Stücke sind eindeutig zugeordnet.
    }  // ↳ Ende von ConsistentMoves.

    internal static Cell Anchor(Cell at,Cell delta)=>at.Offset((int)Math.Round(delta.X/100d),(int)Math.Round(delta.Z/100d));  // ↳ Anker auf den nächsten Meter runden, das Modell behält seine Zentimeter.
    FenceTrace(CircularWalk arc){
        Cells=Array.Empty<Cell>();  // ↳ Ein ungültiger Entwurf liefert weder Geometrie noch Kaufpositionen.
        Cell delta=arc.FenceDelta??default;  // ↳ Originale haben keinen Versatz.
        if(arc.FenceDelta!=null){  // ↳ Verschobene Linien behalten ihren Zuschnitt einschließlich abgebauter Stücke.
            const int limit=Cell.Side*100;  // ↳ Eine Verschiebung passt höchstens über die ganze Karte.
            if(delta==default||delta.X is <=-limit or >=limit||delta.Z is <=-limit or >=limit)return;  // ↳ Ungültige Speicherwerte ergeben keine kaufbaren oder ladbaren Streben.
            arc=arc with{FenceDelta=null};  // ↳ Kurve und Pfosten immer auf der ursprünglichen Linie berechnen.
        }  // ↳ Ende der Auswertung des Versatzes.
        if(arc.Width!=1||arc.Problem!="")return;  // ↳ Ein Zaun ist eine einzelne Reihe.
        var spine=arc.Layout().Spine;  // ↳ Dieselbe Linie wie in der Vorschau, ohne den breiten Wegbelag.
        if(spine.Count<2)return;  // ↳ Kein unsichtbarer Kauf.
        double length=0;  // ↳ Misst auf den tatsächlich gezeichneten Geraden.
        for(int i=1;i<spine.Count;i++)length+=Vector2.Distance(spine[i-1],spine[i]);
        if(!double.IsFinite(length)||length<.001)return;  // ↳ Vermeidet entartete Streben.
        Segments=Math.Max(1,(int)Math.Ceiling(arc.Layout().Length-1e-9));  // ↳ Exakte Metergrenzen bleiben auch bei Rundungsresten mehrerer Teilstrecken stabil.
        Price=Segments*Spec.All["fence"].Price;  // ↳ Auch ein genau ein Meter langes Stück über einer Zellgrenze zählt einmal.
        int intervals=Segments;  // ↳ Pfostenabstand höchstens ein Meter, gleichmäßig über Zellgrenzen hinweg.
        double travelled=0;int next=0;  // ↳ Berücksichtigt den Start- und den Endpfosten genau einmal.
        Dictionary<Cell,List<Vector2>> posts=[];  // ↳ Gemeinsam berührte Punkte und geschlossene Linien erhalten keinen zweiten Pfosten.
        bool NewPost(Vector2 point){  // ↳ Suche bei langen Strichen nur in der direkten Nachbarschaft.
            Cell bin=new((int)Math.Floor(point.X),(int)Math.Floor(point.Y));
            for(int x=-1;x<=1;x++)for(int z=-1;z<=1;z++)
                if(posts.TryGetValue(bin.Offset(x,z),out var nearby)&&nearby.Any(p=>Vector2.DistanceSquared(p,point)<.15f*.15f))return false;
            if(!posts.TryGetValue(bin,out var group))posts.Add(bin,group=[]);
            group.Add(point);return true;
        }
        for(int i=1;i<spine.Count;i++){
            Vector2 a=spine[i-1],b=spine[i];  // ↳ Schneidet auch kurze diagonale Übergänge zwischen Nachbarpunkten.
            var cuts=new List<float>{0,1};  // ↳ Die Enden bleiben unverändert.
            void Split(float x,float y){  // ↳ Berührungen genau auf einer Ecke erzeugen kein zusätzliches Segment.
                for(int line=(int)Math.Floor(Math.Min(x,y))+1;line<Math.Max(x,y);line++)cuts.Add((line-x)/(y-x));
            }
            Split(a.X,b.X);Split(a.Y,b.Y);cuts.Sort();  // ↳ Sortiert Längs- und Querschnitte in Zeichenrichtung.
            for(int j=1;j<cuts.Count;j++){
                Vector2 u=Vector2.Lerp(a,b,cuts[j-1]),v=Vector2.Lerp(a,b,cuts[j]);  // ↳ Ein Teilstück liegt nun in genau einer Meterzelle.
                double size=Vector2.Distance(u,v);  // ↳ Der Preis hängt nicht von der Zahl dieser Unterteilungen ab.
                if(size<=.000001){travelled+=size;continue;}  // ↳ Rundungsreste an gemeinsamen Grenzen nicht als Holz zählen.
                var mid=(u+v)*.5f;Cell key=new((int)Math.Floor(mid.X),(int)Math.Floor(mid.Y));  // ↳ Negative Koordinaten nach unten auflösen.
                if(!parts.TryGetValue(key,out var piece))parts.Add(key,piece=new());  // ↳ Bei mehrfacher Durchquerung denselben Abschnitt weiterführen.
                piece.Rails.Add((u,v));piece.Bounds.Add(new Footprint(u,v));  // ↳ Unveränderte Linie für Modell und Kollision.
                while(next<=intervals&&length*next/intervals<=travelled+size+.00001){
                    var point=Vector2.Lerp(u,v,(float)Math.Clamp((length*next/intervals-travelled)/size,0,1));next++;  // ↳ Gemeinsame Stützen dem vorherigen Abschnitt zuweisen.
                    if(!NewPost(point))continue;  // ↳ Auch bei einer Schleife kein doppelter Pfosten.
                    piece.Stakes.Add(point);piece.Bounds.Add(new Footprint(point,point));  // ↳ Stütze und Kappe belegen gemeinsam einen Standort.
                }
                travelled+=size;  // ↳ Führt den Abstand über alle Abschnitte fort.
            }
        }
        decimal remaining=Price;int left=parts.Count;  // ↳ Teilt den Kaufwert centgenau für den abschnittsweisen Rückbau auf.
        foreach(var piece in parts.Values){
            piece.Touched=piece.Bounds.SelectMany(box=>box.Touched()).Distinct().ToArray();  // ↳ Der Holzüberstand kostet kein zusätzliches Segment.
            piece.Order=parts.Count-left;  // ↳ Früher abgebaute Teile behalten ihren Platz im ursprünglichen Zuschnitt.
            double share=piece.Rails.Sum(pair=>(double)Vector2.Distance(pair.A,pair.B))/length;  // ↳ Ein kurzer Überstand trägt nur seinen eigenen Längenanteil.
            left--;piece.Price=left==0?remaining:Math.Clamp(Euro.Round(Price*Decimals.From(share)),.01m,remaining-left*.01m);  // ↳ Der letzte Teil übernimmt den Rundungsrest.
            remaining-=piece.Price;
        }
        if(delta!=default){  // ↳ Erst nach der Preisaufteilung verschieben, damit auch beim Wechsel der Meterzelle jeder Anteil erhalten bleibt.
            var shift=new Vector2(delta.X/100f,delta.Z/100f);  // ↳ Die Geometrie liegt in Metern.
            var origin=parts.ToArray();parts.Clear();  // ↳ Nur die neue, noch unveröffentlichte Spur wird verändert.
            foreach(var (cell,piece) in origin){  // ↳ Derselbe Versatz für sämtliche Stücke verhindert doppelte Pfosten und Zwischenräume.
                piece.Bounds.Clear();  // ↳ Auch die Kollision folgt den neuen Endpunkten.
                for(int i=0;i<piece.Rails.Count;i++){  // ↳ Bestehende Teilung und Reihenfolge erhalten.
                    var (a,b)=piece.Rails[i];piece.Rails[i]=(a+shift,b+shift);  // ↳ Beide Enden aus derselben Originalspur ableiten.
                    piece.Bounds.Add(new Footprint(a+shift,b+shift));  // ↳ Die neue Strebe blockiert Gehwege und Bauplätze.
                }  // ↳ Ende der Streben.
                for(int i=0;i<piece.Stakes.Count;i++){  // ↳ Auch ein gemeinsam genutzter Pfosten gehört nur zu einem Abschnitt.
                    var point=piece.Stakes[i]+=shift;piece.Bounds.Add(new Footprint(point,point));  // ↳ Die Pfostenbreite zählt mit.
                }  // ↳ Ende der Pfosten.
                piece.Touched=piece.Bounds.SelectMany(box=>box.Touched()).Distinct().ToArray();  // ↳ Die wirklich berührten Meterzellen dürfen sich ändern.
                parts.Add(Anchor(cell,delta),piece);  // ↳ Gleicher Ankerabstand auch für zwei Abschnitte in derselben neuen Meterzelle.
            }  // ↳ Ende der Verschiebung.
        }  // ↳ Ende der abweichenden Lage.
        Cells=Array.AsReadOnly(parts.Keys.ToArray());  // ↳ Die Bauprüfung verwendet genau diese Reihenfolge.
    }
}

public sealed partial record Site  // ↳ Neue Zäune bewahren die gezeichnete Linie, ältere behalten ihre Nachbarmaske.
{
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public CircularWalk? Fence {get;init;}  // ↳ Die Form gehört ausschließlich zu einem freien Zaun.
    internal bool ValidFence=>Fence==null||Kind=="fence"&&Owner==0&&Arc==null&&!Angled&&FenceTrace.For(Fence).Contains(At);  // ↳ Keine fremden oder frei erfundenen Teilstücke.
    internal FenceTrace.Piece FencePart=>FenceTrace.For(Fence!)[At];  // ↳ Nur dieses Stück ist gegenwärtig verbaut.
    internal bool FenceCloses(Cell cell)=>Math.Abs(At.X-cell.X)<=1&&Math.Abs(At.Z-cell.Z)<=1&&FencePart.Bounds.Any(b=>b.Contains(cell.X+.5,cell.Z+.5,Passage));  // ↳ Neben der Strebe bleibt genügend Bewegungsraum.
    internal bool FenceCrosses(double x,double z,double endX,double endZ){  // ↳ Eine freie Zielzelle allein erlaubt keinen Durchgang.
        foreach(var box in FencePart.Bounds)if(box.Crosses(x,z,endX,endZ,Passage))return true;  // ↳ Bei der Prüfung der Laufkanten keine Hilfslisten erzeugen.
        return false;
    }
    bool FenceAcrossDoor(Site building){  // ↳ Schützt die kurze Verbindung von der Tür bis zum ersten Wegpunkt.
        if(!building.Solid)return false;  // ↳ Freilandbeete haben keinen Türflügel.
        var entry=building.Shape.World(building.Outline=="pond"?0:-building.Extension*building.Spec.Width*.5,building.Depth*.5);  // ↳ Berücksichtigt die Orientierung des Hauses.
        return FenceCrosses(entry.X,entry.Z,building.Door.X+.5,building.Door.Z+.5);
    }
    bool FenceHitsPath(CircularWalk arc,Cell cell){  // ↳ Auch bei einem gebogenen Weg entscheidet nur das tatsächlich gebaute Band.
        if(!Has(cell))return false;
        foreach(var strip in arc.Layout().Tiles[cell]){
            var polygon=strip.Select(p=>p.At).ToArray();  // ↳ Prüft den Weg bis an beide Außenkanten.
            if(FencePart.Bounds.Any(b=>b.Intersects(polygon)))return true;
        }
        return false;
    }
    bool FenceIntersects(Site other){  // ↳ Vorschau und Laden verwenden dieselbe schmale Kollision.
        if(other.Fence!=null){  // ↳ Zwei bezahlte Segmente derselben Zelle bleiben ausgeschlossen.
            if(At==other.At)return true;
            if(Fence==other.Fence)return false;  // ↳ Zusammengehörige Streben dürfen sich an ihren Pfosten treffen.
            return FencePart.Bounds.Any(box=>other.FencePart.Bounds.Any(box.Intersects));
        }
        if(other.Arc is {} arc)return FenceHitsPath(arc,other.At);  // ↳ Nur der belassene Wegabschnitt zählt.
        if(other.Form is {} bed)return FencePart.Bounds.Any(box=>box.Intersects(bed.Rim));  // ↳ Freie Beetkonturen nicht auf eine Box aufweiten.
        var shape=other.Shape;  // ↳ Altzäune belegen weiterhin ihre vollständige Zelle.
        return FencePart.Bounds.Any(box=>box.Intersects(shape));
    }
}
