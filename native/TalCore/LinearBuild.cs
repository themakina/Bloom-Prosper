using Bloom;  // ↳ Importiert Bloom
using static Bloom.Result;  // ↳ Importiert Bloom.Result

namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public sealed partial class Valley  // ↳ Definiert die Klasse Valley
{  // ↳ Beginn von Valley
    // A receipt belongs to one running world. It cannot be replayed after loading a save.
    const string ConstructionAccount = "Hofausbau";  // ↳ Initialisiert ConstructionAccount mit "Hofausbau"
    sealed record PathJoin(int Index,Site Before,Site After);  // ↳ Beim Verlängern bleiben Standort, Baujahr und Kennung des Anschlussstücks erhalten.
    sealed record LineReceipt(Site[] Added, List<PathJoin> Joins, WayMap BuiltMap, Daybook Book, int Day, int NextId,  // ↳ Definiert den Datensatz LineReceipt
        decimal Money, decimal TotalCost, decimal Income, decimal PreviousExpense, decimal Price);  // ↳ Übernimmt Money vom Typ decimal
    LineReceipt? lastLine;  // ↳ Legt lastLine vom Typ LineReceipt? an

    // ↳ Jedes einzeln abbaubare Freihandstück enthält seine Mittellinie. 100.000 Punkte brauchen höchstens gut 2 MiB des 8-MiB-Speicherrahmens.
    const string TraceFull="Zu viele gespeicherte Linienpunkte. Teile die Strecke in kürzere Züge oder nutze weniger Punkte.";  // ↳ Keine Spur still kürzen.
    bool TraceFits(FreeTrace ink,int additional)=>TraceFits((long)ink.Count*additional);  // ↳ Zäune und neue Punktlinien speichern ihre Spur pro Stück.
    bool TraceFits(long used){  // ↳ Beim Erweitern auch die zusätzliche Punktzahl vorhandener Standorte berücksichtigen.
        foreach(var site in S.Sites)used+=site.Arc?.Ink?.Count??site.Fence?.Ink?.Count??0;
        return used<=100_000;  // ↳ Andere Daten des Spielstands behalten einen eigenen Spielraum.
    }

    static string LineSize(string kind, int count,decimal? area=null) =>  // ↳ Definiert die Aktion LineSize.
        area.HasValue?$"{area:0.##} m²":  // ↳ Ergänzt LinearBuild um area.HasValue?$"{area:0.##} m²":
        kind == "path" ? $"{count} m²" : count == 1 ? "1 Segment" : $"{count} Segmente";  // ↳ Verknüpft die Teilausdrücke mit ==

    public Result CheckLine(string kind, IEnumerable<Cell> cells, int dir = 0,bool pavers=false,CircularWalk? arc=null,bool merge=false)  // ↳ Mit merge prüft die Vorschau eine ausdrücklich gewählte Einmündung in einen gezeichneten Weg (BP-015.01).
        => PlanLine(kind, cells, dir, pavers, out _, out _, out _,out _,arc,merge);  // ↳ Vorschau und Bau rechnen mit derselben Prüfung.

    public Result CheckMerge(string kind,IEnumerable<Cell> cells,int dir,bool pavers,CircularWalk? arc,out Cell[] whole){  // ↳ Vorschau einer Einmündung samt der gemeinsamen Felder, die ganz belegt werden (BP-015.01).
        var result=PlanLine(kind,cells,dir,pavers,out _,out _,out _,out var joins,arc,true);  // ↳ Dieselbe Prüfung wie beim Bau mit Einmünden.
        whole=result.Ok?[..joins.Where(j=>j.After.Arc==null).Select(j=>j.Before.At)]:[];  // ↳ Nur eine gültige Einmündung nennt Felder für die Markierung.
        return result;  // ↳ Dieselbe Meldung wie CheckLine mit merge.
    }  // ↳ Ende der Einmündungsvorschau.

    public Result BuildLine(string kind, IEnumerable<Cell> cells, int dir = 0,bool pavers=false,CircularWalk? arc=null,bool merge=false)  // ↳ Ohne merge bleibt ein teilweise belegtes Wegfeld wie bisher gesperrt.
    {  // ↳ Beginn von BuildLine
        // Recompute the entire proposal on release. The preview may have been drawn
        // before a purchase, movement, or a change to the surrounding buildings.
        var result = PlanLine(kind, cells, dir, pavers, out var added, out decimal price, out var checkedMap,out var joins,arc,merge);  // ↳ Prüft Strecke und gewählte Einmündung beim Loslassen erneut.
        if (!result.Ok) return result;  // ↳ Liefert result, falls !result.Ok
        decimal previous = F.Log.Expense.GetValueOrDefault(ConstructionAccount);  // ↳ Initialisiert previous mit F.Log.Expense.GetValueOrDefault…
        int count=kind=="fence"&&arc!=null?FenceTrace.For(arc).Segments:added.Length+joins.Count;  // ↳ Die Anzahl gekaufter Zaunteile folgt der Länge.
        Pay(ConstructionAccount, price, kind, count);  // ↳ Ruft Pay auf
        foreach(var join in joins)S.Sites[join.Index]=join.After;  // ↳ Erst nach der letzten Prüfung und Zahlung das vorhandene Wegstück verlängern.
        S.Sites.AddRange(added);  // ↳ Ruft S.Sites.AddRange mit added auf
        F.Next += added.Length;  // ↳ Ergänzt F.Next um added.Length
        Rebuild(checkedMap);  // ↳ Ruft Rebuild mit checkedMap auf
        lastLine = new(added, joins, Map, F.Log, F.Day, F.Next, F.Money, F.Log.Cost, F.Log.Gain, previous, price);  // ↳ Setzt lastLine auf eine neue Instanz mit (added, Map, F.Log, F.Day, F.Next, F.Money…
        bool merged=joins.Any(j=>j.After.Arc==null);  // ↳ Eine Einmündung belegt das gemeinsame Feld ganz.
        decimal? area=kind=="fence"||arc==null&&!merged?null:(arc==null?added.Length:added.Sum(p=>arc.Layout().Area(p.At)))+joins.Sum(j=>j.After.Arc==null?Topping(j.Before):arc!.Layout().Area(j.Before.At));  // ↳ Auch eine reine Verlängerung innerhalb derselben Zelle hat eine neue Fläche, eine Einmündung den Rest bis zum ganzen Feld.
        return Yes($"{(pavers?"Pflasterweg":Spec.All[kind].Name)}{(merged?"   ·   Einmündung":"")}   ·   {LineSize(kind,count,area)} neu   ·   −{Euro.Show(price)}");  // ↳ Meldet Belag, eine Einmündung, die neue Fläche und den gebuchten Betrag.
    }  // ↳ Ende von BuildLine

    static decimal Topping(Site piece)=>Math.Max(0,1-piece.Arc!.Layout().Area(piece.At));  // ↳ Fehlende Fläche eines gezeichneten Wegstücks bis zum ganzen Meterfeld.

    static CircularWalk? ExtendStraight(CircularWalk old,CircularWalk next){  // ↳ Zwei bündige Enden gleicher Breite ergeben in der gemeinsamen Zelle ein einziges Modell.
        if(old.Width!=next.Width||old.Radius!=0||next.Radius!=0||old.Bend!=null||next.Bend!=null||
            old.Ink!=null||next.Ink!=null||old.Ends is not {} first||next.Ends is not {} second)return null;  // ↳ Für andere Formen fehlt eine sichere gemeinsame Kontur.
        static Cell Centimetres(Cell cell,FinePoint offset)=>new(cell.X*100+offset.X,cell.Z*100+offset.Z);  // ↳ Der Vergleich erfolgt exakt, auch westlich und nördlich des Ursprungs.
        var a=Centimetres(old.Start,first.Start);var b=Centimetres(old.End,first.End);
        var c=Centimetres(next.Start,second.Start);var d=Centimetres(next.End,second.End);
        if(a==c||a==d)(a,b)=(b,a);  // ↳ Die vorhandene Gerade endet im Anschluss.
        if(b==d)(c,d)=(d,c);  // ↳ Die neue Gerade kann in beiden Richtungen gezeichnet sein.
        if(b!=c)return null;  // ↳ Zwischenräume niemals von selbst auffüllen.
        int x=b.X-a.X,z=b.Z-a.Z,dx=d.X-c.X,dz=d.Z-c.Z;
        if(x*dz!=z*dx||x*dx+z*dz<=0)return null;  // ↳ Weder Knicke noch rückwärts übermalte Stücke als Verlängerung buchen.
        var start=FinePoint.Split(a.X,a.Z);var end=FinePoint.Split(d.X,d.Z);
        return new(start.Cell,end.Cell,0,old.Width,false){Ends=new(start.Point,end.Point)};  // ↳ Außerhalb der gemeinsamen Zelle bleibt die bisherige Geometrie unverändert.
    }

    static CircularWalk? ExtendStroke(CircularWalk old,CircularWalk next,Cell tile){  // ↳ Nur am selben Endpunkt und ohne Umbau benachbarter Felder verbinden.
        if(old.Width!=next.Width||old.Radius!=0||next.Radius!=0||old.Bend!=null||next.Bend!=null||old.Ends==null||next.Ends==null)return null;  // ↳ Kreisbögen und freie Kurven behalten ihre eigene Geometrie.
        if(old.Ink==null&&next.Ink==null&&ExtendStraight(old,next) is {} simple)return simple;  // ↳ Für Geraden ohne Knick bleibt die bisherige kurze Speicherform erhalten.
        static Cell Cm(Cell at,FinePoint p)=>new(at.X*100+p.X,at.Z*100+p.Z);  // ↳ Zentimeter verhindern eine Annäherung über Lücken hinweg.
        static Cell[] Points(CircularWalk line)=>line.Ink?.Points??[Cm(line.Start,line.Ends!.Value.Start),Cm(line.End,line.Ends.Value.End)];  // ↳ Die Punktliste ist eine Kopie für die Ausrichtung.
        var a=Points(old);var b=Points(next);  // ↳ Den alten Weg in Richtung Anschluss und die Verlängerung vom Anschluss weg lesen.
        if(a[0]==b[0]||a[0]==b[^1])Array.Reverse(a);  // ↳ Auch am bisherigen Anfang darf angefügt werden.
        if(a[^1]==b[^1])Array.Reverse(b);  // ↳ Den neuen Abschnitt bei Bedarf in Gegenrichtung lesen.
        if(a[^1]!=b[0]||a.Length+b.Length-1>FreeTrace.Limit)return null;  // ↳ Der gemeinsame Punkt zählt genau einmal.
        int x=a[^1].X-a[^2].X,z=a[^1].Z-a[^2].Z,dx=b[1].X-b[0].X,dz=b[1].Z-b[0].Z;  // ↳ Nur die beiden Endsegmente bestimmen den Übergang.
        bool straight=x*dz==z*dx&&x*dx+z*dz>0;  // ↳ Die Anschlusskante bleibt auf beiden Seiten gleich.
        bool corner=old.Width==1&&a[^1]==Cm(tile,new(50,50))&&x*dx+z*dz==0&&(x==0||z==0);  // ↳ Bei einem Meter Breite liegt der rechtwinklige Gehrungsschnitt ganz im mittigen Anschlussfeld.
        if(!straight&&!corner)return null;  // ↳ Keine anderen Teilflächen ohne Prüfung verändern.
        var first=FinePoint.Split(a[0].X,a[0].Z);var last=FinePoint.Split(b[^1].X,b[^1].Z);  // ↳ Die ursprünglichen äußeren Enden erhalten.
        var line=new CircularWalk(first.Cell,last.Cell,0,old.Width,false){Ends=new(first.Point,last.Point),Ink=new([..a,..b[1..]])};  // ↳ Nur im gemeinsamen Standort die durchgehende Spur speichern.
        return line.Problem==""?line:null;  // ↳ Zu kurze Innenseiten und sich schneidende Ränder abweisen.
    }  // ↳ Ende der Prüfung des Anschlusses.
    Result PlanLine(string kind, IEnumerable<Cell> cells, int dir,bool pavers,  // ↳ Definiert PlanLine mit Rückgabetyp Result
        out Site[] added, out decimal price, out WayMap? checkedMap,out List<PathJoin> joins,CircularWalk? arc,bool merge=false)  // ↳ merge belegt teilweise belegte Felder eines gezeichneten Wegs ganz, nur auf ausdrückliche Wahl.
    {  // ↳ Beginn von PlanLine
        joins=[];  // ↳ Die Vorschau sammelt Änderungen, ohne den Hof zu verändern.
        added = [];  // ↳ Setzt added auf []
        price = 0;  // ↳ Setzt price auf 0
        checkedMap = null;  // ↳ Setzt checkedMap auf null
        if(arc!=null){  // ↳ Prüft die Bedingung (arc!=null)
            if(kind=="fence")return PlanFence(arc,dir,pavers,out added,out price,out checkedMap);  // ↳ Trennt die Mittellinie vom breiten Wegbelag.
            if(kind!="path")return No("Freie Wegflächen sind nur für Kies und Pflaster verfügbar.");  // ↳ Schließt andere Bauarten von der Flächenberechnung aus.
            if(arc.Problem!="")return No(arc.Problem);  // ↳ Prüft die Bedingung (arc.Problem!="")return No(arc.Problem);
            cells=arc.Layout().Tiles.Keys;  // ↳ Der Weg belegt das komplette Band.
            if(arc.Ink is {} ink&&!TraceFits(ink,cells.Except(S.Sites.Where(b=>b.Kind=="path"&&b.Owner==0).Select(b=>b.At)).Count()))return No(TraceFull);  // ↳ Kreuzungen mit vorhandenen Wegen erzeugen keine zweite Kopie.
        }  // ↳ Ende von PlanLine
        if(pavers&&kind!="path")return No("Pflaster nur auf Wegen.");  // ↳ Meldet die Ablehnung „Pflaster nur auf Wegen.“, falls pavers&&kind!="path"
        if (kind is not ("path" or "fence") || dir is < 0 or > 3) return No("Wähle einen Kiesweg oder Holzzaun.");  // ↳ Meldet die Ablehnung „Wähle einen Kiesweg oder Holzzaun.“, falls kind is not ("path" or "fence") || dir…
        if (Busy) return No("Schließe zuerst die laufenden Arbeiten ab.");  // ↳ Meldet die Ablehnung „Schließe zuerst die laufenden Arbeiten ab.“, falls Busy
        if (cells == null) return No("Wähle eine Strecke.");  // ↳ Meldet die Ablehnung „Wähle eine Strecke.“, falls cells == null

        // Preserve first-seen order for stable object IDs. Crossings and retraced
        // sections participate in connectivity but are charged only once.
        List<Cell> stroke = [];  // ↳ Initialisiert stroke mit []
        HashSet<Cell> fresh = [];  // ↳ Initialisiert fresh mit []
        foreach (var c in cells)  // ↳ Verarbeitet jedes c aus cells
        {  // ↳ Beginn von Schleife über cells
            if (!c.Inside) return No("Die Strecke verlässt die Karte.");  // ↳ Meldet die Ablehnung „Die Strecke verlässt die Karte.“, falls !c.Inside
            if (!fresh.Add(c)) continue;  // ↳ Wechselt zum nächsten Durchlauf, falls !fresh.Add(c)
            if (Land(c)?.Owner != 0) return No("Die ganze Strecke muss auf deinem Hof liegen.");  // ↳ Meldet die Ablehnung „Die ganze Strecke muss auf deinem Hof liegen.“, falls Land(c)?.Owner != 0
            if(kind=="fence"&&!Level(new(0,kind,c,dir,0)))return No("Für den Zaun zuerst die Fläche einebnen.");  // ↳ Meldet die Ablehnung „Für den Zaun zuerst die Fläche einebnen.“, falls kind=="fence"&&!Level(new(0,kind,c,dir,0…
            stroke.Add(c);  // ↳ Ergänzt c in stroke
        }  // ↳ Ende von Schleife über cells
        if (stroke.Count == 0) return No("Wähle eine Strecke.");  // ↳ Meldet die Ablehnung „Wähle eine Strecke.“, falls stroke.Count == 0
        bool fence = kind == "fence";  // ↳ Initialisiert fence mit kind == "fence"
        HashSet<Cell> shared=[];  // ↳ Diese Zellen enthalten neue Fläche, benötigen aber keine zweite Standortkennung.
        HashSet<Cell> merged=[];decimal topUp=0,topArea=0;int kept=0;  // ↳ Einmündungsfelder zahlen nur den Rest bis zum ganzen Feld im vorhandenen Belag (BP-015.01).
        for(int index=0;index<S.Sites.Count;index++){
            var b=S.Sites[index];
            if(b.Kind==kind&&b.Owner==0&&b.Fence==null){
                if(!fresh.Contains(b.At))continue;
                if(b.Arc==null||b.Arc==arc){fresh.Remove(b.At);continue;}  // ↳ Volle Rasterkreuzungen und identische Spuren bleiben kostenfrei.
                if(arc==null||b.Pavers!=pavers||ExtendStroke(b.Arc,arc,b.At) is not {} longer){  // ↳ Unvereinbare Teilflächen weder umdeuten noch verkaufen.
                    if(kind!="path")return No("Teilweise belegte Wegfläche. Gleicher Belag und Breite. Gerade weiter oder bei 1 m Breite in Feldmitte rechtwinklig abbiegen.");  // ↳ Keine Lücke durch Auslassen der gesamten Zelle.
                    if(!merge)return No(b.Pavers!=pavers?"Teilweise belegte Wegfläche mit anderem Belag. Einmünden belegt das gemeinsame Feld ganz im vorhandenen Belag.":  // ↳ Anderer Belag geht nur über Einmünden, eine gerade Fortsetzung bräuchte denselben Belag.
                        "Teilweise belegte Wegfläche. Gerade weiter, bei 1 m Breite in Feldmitte rechtwinklig abbiegen oder einmünden.");  // ↳ Ohne ausdrückliche Wahl kein stiller Wechsel auf das ganze Feld.
                    if(b.Pavers!=pavers)kept++;  // ↳ Das gemeinsame Feld behält den Belag des vorhandenen Wegs, gezählt für die Meldung.
                    var whole=b with{Arc=null};  // ↳ Das gemeinsame Feld wird ein ganzes Wegfeld mit Kennung, Baujahr und Belag des vorhandenen Stücks.
                    if(S.Sites.FirstOrDefault(other=>other.Id!=b.Id&&other.Has(b.At)) is {} wall)return No($"Im Weg steht ein Objekt   ·   {wall.Spec.Name}");  // ↳ Ein Kurvenrand neben Wand, Beet oder Zaun bleibt Teilfläche.
                    joins.Add(new(index,b,whole));shared.Add(b.At);merged.Add(b.At);  // ↳ Die Rücknahme stellt das alte Teilstück wieder her.
                    topUp+=Math.Max(0,whole.Price-b.Price);topArea+=Topping(b);  // ↳ Bezahlt wird nur der fehlende Rest bis zum ganzen Feld zum Satz des vorhandenen Belags, nie weniger als nichts.
                    continue;  // ↳ Für dieses Feld entsteht kein zweiter Standort.
                }
                var layout=longer.Layout();
                if(!layout.Inside||!layout.Tiles.ContainsKey(b.At)||layout.Price(b.At,pavers)!=b.Price+arc.Layout().Price(b.At,pavers))
                    return No("Der Anschluss lässt sich nicht centgenau aufteilen. Zeichne die Strecke in einem Zug.");  // ↳ Der Wert des gemeinsamen Stücks muss beiden Zahlungen entsprechen.
                if(longer.Ink!=null&&Math.Abs(layout.Area(b.At)-b.Arc.Layout().Area(b.At)-arc.Layout().Area(b.At))>.0001m)return No("Der Anschluss würde die belegte Fläche ändern.");  // ↳ Auch bei gleichem Centbetrag jede zusätzliche oder fehlende Fläche ausschließen.
                var joined=b with{Arc=longer};
                if(S.Sites.Any(other=>other.Id!=b.Id&&other.Has(b.At)&&joined.Intersects(other)))return No("Der verlängerte Weg trifft ein Hindernis.");
                joins.Add(new(index,b,joined));shared.Add(b.At);
                continue;  // ↳ Die Anschlussfläche bleibt für Preis und Sperrprüfung in der neuen Auswahl.
            }
            if (b.Cells().Any(p=>fresh.Contains(p)&&(arc==null||b.CutsArc(arc,p)))) return No($"Im Weg steht ein Objekt   ·   {b.Spec.Name}");  // ↳ Ein Kurvenrand neben einer Hauswand darf in derselben Zelle liegen.
            if (fence && b.Entrance && fresh.Contains(b.Door)) return No($"Zugang freihalten   ·   {b.Spec.Name}");  // ↳ Ruft No auf, falls fence && b.Entrance && fresh.Contains(b…
        }  // ↳ Ende von Schleife über S.Sites
        long growth=joins.Sum(j=>(long)(j.After.Arc?.Ink?.Count??0)-(j.Before.Arc?.Ink?.Count??0));  // ↳ Nur den Zuwachs durch den zusammengesetzten Verlauf erfassen.
        if(growth>0&&!TraceFits(growth+(long)(arc?.Ink?.Count??0)*(fresh.Count-shared.Count)))return No(TraceFull);  // ↳ Neue Standorte und geänderte Anschlüsse gemeinsam vor dem Kauf prüfen.
        if (fresh.Count == 0) return No("Diese Strecke ist bereits vorhanden.");  // ↳ Meldet die Ablehnung „Diese Strecke ist bereits vorhanden.“, falls fresh.Count == 0
        if (!JoinedStroke(stroke,fence||arc!=null)) return No("Zeichne eine zusammenhängende Strecke ohne Lücken.");  // ↳ Schmale Randstücke bilden eine zusammenhängende Fläche auch neben einer gesperrten Feldmitte.
        if (F.Next < 1 || (long)F.Next + fresh.Count - shared.Count >= 1_000_000_000) return No("Keine weiteren Objekt-IDs verfügbar.");  // ↳ Meldet die Ablehnung „Keine weiteren Objekt-IDs verfügbar.“, falls F.Next < 1 || (long)F.Next + fresh.Count…
        var own=fresh.Where(p=>!merged.Contains(p)).ToList();  // ↳ Einmündungsfelder sind mit ihrem Rest schon berechnet.
        decimal? area=arc==null&&merged.Count==0?null:(arc==null?own.Count:own.Sum(p=>arc.Layout().Area(p)))+topArea;  // ↳ Neue Fläche der Strecke samt Rest der Einmündungsfelder.
        price = (arc==null?own.Count*(pavers?3:Spec.All[kind].Price):own.Sum(p=>arc.Layout().Price(p,pavers)))+topUp;  // ↳ Freie Strecken nach Fläche, Rasterfelder je Meter, Einmündungen mit ihrem Rest.

        if (!Euro.Valid(F.Log.Cost + price)) return No("Der heutige Buchungsrahmen ist ausgeschöpft.");  // ↳ Meldet die Ablehnung „Der heutige Buchungsrahmen ist ausgeschöpft.“, falls !Euro.Valid(F.Log.Cost + price)

        added = stroke.Where(c=>fresh.Contains(c)&&!shared.Contains(c))  // ↳ Setzt added auf ein Array aus stroke.Where(fresh.Contains) .Select((c, i…
            .Select((c, i) => new Site(F.Next + i, kind, c, dir, 0){Pavers=pavers,Arc=arc,BuiltDay=ConstructionDay}).ToArray();  // ↳ Ruft .Select auf.
        if (fence)  // ↳ Führt den Zweig aus, wenn fence
        {  // ↳ Beginn von Bedingung fence
            // Validate a single prospective map. Several individually legal pieces
            // could jointly close the only exit from a garden or an orchard.
            var all = S.Sites.Concat(added);  // ↳ Initialisiert all mit S.Sites.Concat(added)
            checkedMap = MapFor(all);  // ↳ Setzt checkedMap auf MapFor(all)
            if (!Accessible(checkedMap, all))  // ↳ Ruft No auf, falls !Accessible(checkedMap, all)
                return No("Der Zaun blockiert einen Zugang, eine Person oder einen laufenden Weg.");  // ↳ Ruft No auf
        }  // ↳ Ende von Bedingung fence
        else{  // ↳ Verlangt Zugang zum ganzen begehbaren Teil der neuen Strecke.
            var walkable=arc==null?stroke:stroke.Where(Map.Free).ToList();  // ↳ Schließt bei gezeichneten Flächen reine Randstücke neben einer Wand aus.
            if(walkable.Count==0||!Map.Connected(Home.Door,walkable))return No("Ein Teil des Wegs ist nicht erreichbar.");  // ↳ Vollständig versperrte Wege bleiben unzulässig.
        }  // ↳ Ende der Wegprüfung vor der Buchung.
        if (F.Money < price) return No($"{LineSize(kind,fresh.Count,area)}   ·   {Euro.Show(price)}   ·   fehlen {Euro.Show(price-F.Money)}");  // ↳ Prüft die Bedingung (F.Money < price) return…
        if(merged.Count>0)return Yes($"Einmündung · {(merged.Count==1?"1 gemeinsames Feld":$"{merged.Count} gemeinsame Felder")} ganz belegt"+  // ↳ Nennt vor der Wahl Anschlussstelle, neue Fläche und Mehrkosten.
            (kept==0?"":merged.Count==1?$", im vorhandenen {(pavers?"Kies":"Pflaster")}":", im jeweils vorhandenen Belag")+$" · {LineSize(kind,fresh.Count,area)} neu · {Euro.Show(price)}");  // ↳ Bei anderem Belag nennt ein einzelnes Feld seinen Belag, mehrere Felder behalten jeweils ihren.
        if(joins.Count>0)return Yes($"Anschluss · {LineSize(kind,fresh.Count,area)} neu · {Euro.Show(price)}");  // ↳ Den Ankauf am alten Ende vor der Bestätigung kenntlich machen.
        return Yes($"{LineSize(kind, fresh.Count,area)} neu   ·   {Euro.Show(price)}");  // ↳ Liefert Yes($"{LineSize(kind, fresh.Count,area)} neu ·…
    }  // ↳ Ende von PlanLine

    Result PlanFence(CircularWalk arc,int dir,bool pavers,out Site[] added,out decimal price,out WayMap? checkedMap){  // ↳ Vorschau und Bestätigung prüfen denselben Verlauf vollständig vor der Zahlung.
        added=[];price=0;checkedMap=null;
        if(dir is <0 or >3||pavers||arc.Width!=1)return No("Wähle eine einzelne Zaunlinie ohne Wegbelag.");  // ↳ Ein freier Zaun hat keine zweite Reihe.
        if(Busy)return No("Schließe zuerst die laufenden Arbeiten ab.");
        if(arc.Problem!="")return No(arc.Problem);
        var trace=FenceTrace.For(arc);var cells=trace.Cells;  // ↳ Die Zahl der Teilstücke folgt der Mittellinie, nicht der Wegbreite.
        if(cells.Count==0)return No("Ziehe eine Zaunlinie.");
        if(arc.Ink is {} ink&&!TraceFits(ink,cells.Count))return No(TraceFull);  // ↳ Die Mittellinie zählt je Zaunsegment genau einmal.
        if(F.Next<1||(long)F.Next+cells.Count>=1_000_000_000)return No("Keine weiteren Objekt-IDs verfügbar.");
        added=cells.Select((cell,i)=>new Site(F.Next+i,"fence",cell,dir,0){Fence=arc,BuiltDay=ConstructionDay}).ToArray();  // ↳ Streben behalten die Reihenfolge ihrer ersten Berührung beim Zeichnen.
        var valid=FenceGround(added,S.Sites);if(!valid.Ok)return valid;  // ↳ Neubau und Umzug verwenden dieselben Schutzabstände.
        price=trace.Price;  // ↳ Keine weiteren Kosten beim Überschreiten einer Metergrenze.
        if(!Euro.Valid(F.Log.Cost+price))return No("Der heutige Buchungsrahmen ist ausgeschöpft.");
        var all=S.Sites.Concat(added).ToArray();checkedMap=MapFor(all);  // ↳ Prüft auch eine geschlossene Einzäunung im Ganzen.
        if(!Accessible(checkedMap,all))return No("Der Zaun blockiert einen Zugang, eine Person oder einen laufenden Weg.");
        string size=LineSize("fence",trace.Segments)+" bis 1 m";  // ↳ Zeigt angebrochene Meter als ganze Zaunsegmente an.
        if(F.Money<price)return No($"{size}   ·   {Euro.Show(price)}   ·   fehlen {Euro.Show(price-F.Money)}");
        return Yes($"{size} neu   ·   {Euro.Show(price)}");
    }  // ↳ Ende der Zaunprüfung

    Result FenceGround(IEnumerable<Site> pieces,IEnumerable<Site> rest){  // ↳ Sperren am wirklichen Fußabdruck prüfen, auch bei über mehrere Felder verteilten Streben.
        var occupied=rest.SelectMany(site=>site.Cells().Select(cell=>(cell,site))).ToLookup(pair=>pair.cell,pair=>pair.site);  // ↳ Am neuen Ort stehen nur die unbeteiligten Objekte im Weg.
        var doors=rest.Where(s=>s.Entrance).ToArray();  // ↳ Zugänge können außerhalb belegter Felder liegen.
        foreach(var site in pieces){  // ↳ Jeder übrig gebliebene Abschnitt muss zulässig sein.
            if(!site.At.Inside||site.Cells().Any(p=>Land(p)?.Owner!=0))return No("Der ganze Zaun muss auf deinem Hof liegen.");  // ↳ Schützt fremde Flächen und den Kartenrand.
            if(!Level(site)||site.Cells().Any(p=>!Level(site with{At=p,Fence=null})))return No("Für den Zaun zuerst die Fläche einebnen.");  // ↳ Auch feine Überstände brauchen ebenen Grund.
            foreach(var door in doors)if(site.BlocksEntrance(door))return No($"Zugang freihalten   ·   {door.Spec.Name}");  // ↳ Der Weg von der Tür zur freien Zelle zählt mit.
            foreach(var part in site.Cells())foreach(var other in occupied[part])  // ↳ Beschränke die Feinkollision auf gemeinsame Felder.
                if(site.Intersects(other))return No($"Im Weg steht ein Objekt   ·   {other.Spec.Name}");  // ↳ Benenne das erste konkrete Hindernis.
        }  // ↳ Ende der Bodenprüfung.
        return Yes("Freier Standort");  // ↳ Zusammenhängende Wege werden anschließend für die gesamte Karte geprüft.
    }  // ↳ Ende von FenceGround.

    public Result CheckFenceShift(Site selected,Cell cm,out Site[] target)=>PlanFenceShift(selected,cm,out target,out _);  // ↳ Die Vorschau liefert auch bei örtlichen Konflikten die tatsächlich bewegten Stücke.
    Result PlanFenceShift(Site selected,Cell cm,out Site[] target,out WayMap? map){  // ↳ Ein neuer Zielpunkt bewegt alle verbliebenen Teile derselben Freihandlinie.
        target=[];map=null;  // ↳ Ohne bestätigte Strecke keine Anwendung zulassen.
        if(selected.Fence is not {} line||selected.Owner!=0||!ReferenceEquals(By(selected.Id),selected))return No("Wähle die freie Zaunlinie erneut.");  // ↳ Veraltete Vorschau und fremde Objekte abweisen.
        if(cm==default)return No("Wähle einen neuen Platz für den markierten Abschnitt.");  // ↳ Eine unveränderte Linie behält die Rücknahme.
        const int limit=Cell.Side*100;  // ↳ Der mögliche Weg wird von der Kartengröße begrenzt.
        if(cm.X is <=-limit or >=limit||cm.Z is <=-limit or >=limit)return No("Wähle einen Platz auf deinem Hof.");  // ↳ Überlauf beim Addieren ausschließen.
        var old=line.FenceDelta??default;var delta=old.Offset(cm.X,cm.Z);  // ↳ Pro Linie nur den Gesamtabstand zur ersten Lage speichern.
        var moved=line with{FenceDelta=delta==default?null:delta};  // ↳ Bei Rückkehr entsteht wieder exakt die alte Spur.
        var layout=FenceTrace.For(moved);if(layout.Cells.Count==0)return No("Wähle einen Platz auf deinem Hof.");  // ↳ Keine leere Ziellinie zulassen.
        var before=FenceTrace.Anchor(default,old);  // ↳ Ganze Meter des vorherigen Ankers erst entfernen, dann die endgültige Lage runden.
        target=S.Sites.Where(s=>s.Fence==line).Select(s=>s with{Fence=moved,At=FenceTrace.Anchor(s.At.Offset(-before.X,-before.Z),delta)}).ToArray();  // ↳ Bestehende IDs, Zustände und Lücken bleiben erhalten.
        if(Busy)return No("Schließe zuerst die laufenden Arbeiten ab.");  // ↳ Keine laufende Bewegung unterbrechen.
        foreach(var s in target)if(StaffSiteBlock(s.Id) is {} reason)return No(reason);  // ↳ Auch gebundene Teilstücke schützen.
        var rest=S.Sites.Where(s=>s.Fence!=line).ToArray();  // ↳ Teilweises Überdecken der Ausgangslage ist erlaubt.
        if(rest.Any(s=>s.Fence==moved))return No("Hier liegt bereits eine andere Zaunlinie.");  // ↳ Getrennte Käufe auch bei komplementären Lücken getrennt halten.
        var ground=FenceGround(target,rest);if(!ground.Ok)return ground;  // ↳ Vor der aufwendigeren Wegeprobe hindernisfreie Lage verlangen.
        var all=rest.Concat(target).ToArray();map=MapFor(all);  // ↳ Die Ausgangslage blockiert die neue Wegekarte nicht mehr.
        if(!Accessible(map,all))return No("Der Zaun blockiert einen Zugang, eine Person oder einen laufenden Weg.");  // ↳ Auch Umwege und bereits begonnene Schritte prüfen.
        return Yes($"Zaun versetzen   ·   {target.Length} Teile   ·   kostenlos");  // ↳ Das Versetzen ist weder Kauf noch Verkauf.
    }  // ↳ Ende von PlanFenceShift.

    public Result MoveFence(Site selected,Cell cm,IReadOnlyList<Site> shown){  // ↳ Erst die bestätigte vollständige Vorschau anwenden.
        var valid=PlanFenceShift(selected,cm,out var target,out var map);if(!valid.Ok)return valid;  // ↳ Wege, Gelände und laufende Aufträge nochmals prüfen.
        if(!target.SequenceEqual(shown))return No("Die Zaunlinie hat sich geändert. Prüfe sie erneut.");  // ↳ Zwischenzeitlich abgebautes Stück niemals wiederherstellen.
        var entries=target.ToDictionary(s=>s.Id);  // ↳ Die Identität jeder Strebe bleibt unabhängig von der Zahl berührter Felder.
        for(int i=0;i<S.Sites.Count;i++)if(entries.TryGetValue(S.Sites[i].Id,out var b))S.Sites[i]=b;  // ↳ Bestehende Plätze ersetzen, weder Kennungen noch Buchungen erzeugen.
        lastLine=null;Rebuild(map);  // ↳ Nur der unveränderte Neubau lässt sich erstatten.
        return Yes("Zaun versetzt   ·   kostenlos");  // ↳ Nur die Lage hat sich geändert.
    }  // ↳ Ende von MoveFence.

    bool JoinedStroke(List<Cell> stroke,bool byOutline)  // ↳ Prüft bei Zaun und freiem Belag den Zusammenhang der Kontur, beim Rasterweg den der Schritte.
    {  // ↳ Beginn von JoinedStroke
        if (stroke.Count == 1) return true;  // ↳ Liefert true, falls stroke.Count == 1
        var pending = stroke.ToHashSet();  // ↳ Initialisiert pending mit stroke.ToHashSet()
        Queue<Cell> queue = new();  // ↳ Initialisiert queue mit eine neue Instanz mit ()
        queue.Enqueue(stroke[0]);  // ↳ Ruft queue.Enqueue mit stroke[0] auf
        pending.Remove(stroke[0]);  // ↳ Entfernt stroke[0] aus pending
        while (pending.Count != 0 && queue.TryDequeue(out var a))  // ↳ Wiederholt den Block, solange pending.Count != 0 && queue.TryDequeue(out…
        {  // ↳ Beginn von while-Schleife
            for (int x = -1; x <= 1; x++)  // ↳ Wiederholt den Schritt, solange x <= 1
                for (int z = -1; z <= 1; z++)  // ↳ Wiederholt den Schritt, solange z <= 1
                {  // ↳ Beginn von Zählschleife
                    var b = a.Offset(x, z);  // ↳ Initialisiert b mit a.Offset(x, z)
                    if (pending.Contains(b) && (byOutline || Map.Edge(a,b)) && pending.Remove(b)) queue.Enqueue(b);  // ↳ Die Erreichbarkeit aller begehbaren Mittelpunkte wird beim Bau separat geprüft.
                }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von while-Schleife
        return pending.Count == 0;  // ↳ Liefert pending.Count == 0
    }  // ↳ Ende von JoinedStroke

    public string? LineMoveBlock(Site site){  // ↳ Dieselbe Begründung gilt im Inspektor und beim Freigeben eines Einzelbaus.
        if(site.Arc!=null)return "Entferne das Wegstück und zeichne den Verlauf neu.";  // ↳ Ein Abschnitt gehört zum gezeichneten Weg.
        if(site.Fence==null)return null;  // ↳ Ein Rasterzaun behält seine Form bei einem Ortswechsel.
        if(lastLine is {} receipt&&receipt.Added.Contains(site)&&CanUndoLine)  // ↳ Die Rücknahme muss genau diesen Zaun betreffen und noch verfügbar sein.
            return "Die Zaunform bleibt beim Versetzen der ganzen Linie erhalten. Unter Bauen → Holzzaun kannst du den Bau zurücknehmen.";  // ↳ Bei unverändertem Auftrag wird die ganze Linie erstattet.
        return "Wähle „Zaunlinie versetzen“, um die Zaunform zu erhalten. Einzelne Stücke kannst du abbauen und kostenpflichtig neu zeichnen.";  // ↳ Nach dem Laden gibt es keine Rückerstattung.
    }  // ↳ Bei einer freien Strebe hängen Pfosten und anteiliger Preis vom ganzen Linienzug ab.

    public bool CanUndoLine  // ↳ Definiert die Eigenschaft CanUndoLine vom Typ bool
    {  // ↳ Beginn von CanUndoLine
        get  // ↳ Ergänzt die Deklaration von CanUndoLine
        {  // ↳ Beginn von get
            if (lastLine is not {} r || Busy || r.Day != F.Day || r.NextId != F.Next ||  // ↳ Liefert false, falls lastLine is not {} r || Busy || r.Day !=…
                r.BuiltMap != Map || r.Book != F.Log || F.Money != r.Money ||  // ↳ Verknüpft die Teilausdrücke mit !=
                F.Log.Cost != r.TotalCost || F.Log.Gain != r.Income ||  // ↳ Verknüpft die Teilausdrücke mit !=
                F.Log.Expense.GetValueOrDefault(ConstructionAccount) != r.PreviousExpense + r.Price)  // ↳ Verknüpft die Teilausdrücke mit !=
                return false;  // ↳ Liefert false
            int first = S.Sites.Count - r.Added.Length;  // ↳ Initialisiert first mit S.Sites.Count - r.Added.Length
            if (first < 0||r.Joins.Any(j=>j.Index>=first||S.Sites[j.Index]!=j.After))return false;  // ↳ Liefert false, falls first < 0
            for (int i = 0; i < r.Added.Length; i++)  // ↳ Wiederholt den Schritt, solange i < r.Added.Length
                if (S.Sites[first + i] != r.Added[i]) return false;  // ↳ Liefert false, falls S.Sites[first + i] != r.Added[i]
            return true;  // ↳ Liefert true
        }  // ↳ Ende von get
    }  // ↳ Ende von CanUndoLine

    public Result UndoLine()  // ↳ Definiert UndoLine mit Rückgabetyp Result
    {  // ↳ Beginn von UndoLine
        if (!CanUndoLine || lastLine is not {} r) return No("Keine unveränderte Strecke zum Zurücknehmen.");  // ↳ Meldet die Ablehnung „Keine unveränderte Strecke zum Zurücknehmen.“, falls !CanUndoLine || lastLine is not {} r
        lastLine = null;  // ↳ Setzt lastLine auf null
        foreach(var join in r.Joins)S.Sites[join.Index]=join.Before;  // ↳ Die bereits bezahlte ursprüngliche Teilfläche bleibt nach der Rücknahme erhalten.
        if(S.Marks!=null){  // ↳ Die Rücknahme betrifft nur neu hinzugefügte Stücke, nicht die Anschlüsse.
            var removed=r.Added.Select(site=>site.Id).ToHashSet();  // ↳ Erfasst die tatsächlich entfernten Kennungen auch bei längeren Strecken einmal.
            ClearMarks(m=>removed.Contains(m.Site));  // ↳ Erhält die Namen wiederhergestellter Bestandsstücke.
        }  // ↳ Ende der Rücknahme eigener Kennzeichen.
        S.Sites.RemoveRange(S.Sites.Count - r.Added.Length, r.Added.Length);  // ↳ Ruft S.Sites.RemoveRange auf
        // Reverse the exact expense. Reused crossings remain, IDs are never recycled.
        if (r.PreviousExpense == 0) F.Log.Expense.Remove(ConstructionAccount);  // ↳ Entfernt ConstructionAccount aus F.Log.Expense, falls r.PreviousExpense == 0
        else F.Log.Expense[ConstructionAccount] = r.PreviousExpense;  // ↳ Führt den Alternativzweig aus
        F.Money += r.Price;  // ↳ Ergänzt F.Money um r.Price
        UnbuildLine(r.Price);  // ↳ Ruft UnbuildLine mit r.Price auf
        Rebuild();  // ↳ Ruft Rebuild auf
        return Yes($"Strecke zurückgenommen   ·   {Euro.Show(r.Price)} erstattet");  // ↳ Ruft Yes auf
    }  // ↳ Ende von UndoLine
}  // ↳ Ende von Valley
