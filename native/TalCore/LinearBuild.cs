using Bloom;  // ↳ Importiert Bloom
using static Bloom.Result;  // ↳ Importiert Bloom.Result

namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public sealed partial class Valley  // ↳ Definiert die Klasse Valley
{  // ↳ Beginn von Valley
    // A receipt belongs to one running world. It cannot be replayed after loading a save.
    const string ConstructionAccount = "Hofausbau";  // ↳ Initialisiert ConstructionAccount mit "Hofausbau"
    sealed record LineReceipt(Site[] Added, WayMap BuiltMap, Daybook Book, int Day, int NextId,  // ↳ Definiert den Datensatz LineReceipt
        decimal Money, decimal TotalCost, decimal Income, decimal PreviousExpense, decimal Price);  // ↳ Übernimmt Money vom Typ decimal
    LineReceipt? lastLine;  // ↳ Legt lastLine vom Typ LineReceipt? an

    // ↳ Jedes einzeln abbaubare Freihandstück enthält seine Mittellinie. 100.000 Punkte brauchen höchstens gut 2 MiB des 8-MiB-Speicherrahmens.
    const string TraceFull="Zu viele gespeicherte Linienpunkte. Teile die Strecke in kürzere Züge oder nutze weniger Punkte.";  // ↳ Keine Spur still kürzen.
    bool TraceFits(FreeTrace ink,int additional){  // ↳ Reserviert Platz für bestehende und neu hinzukommende Freihandlinien in beiden Bauarten.
        long used=(long)ink.Count*additional;  // ↳ Zählt wiederholte Einträge so oft, wie sie im Spielstand vorkommen.
        foreach(var site in S.Sites)used+=site.Arc?.Ink?.Count??site.Fence?.Ink?.Count??0;
        return used<=100_000;  // ↳ Andere Daten des Spielstands behalten einen eigenen Spielraum.
    }

    static string LineSize(string kind, int count,decimal? area=null) =>  // ↳ Definiert die Aktion LineSize.
        area.HasValue?$"{area:0.##} m²":  // ↳ Ergänzt LinearBuild um area.HasValue?$"{area:0.##} m²":
        kind == "path" ? $"{count} m²" : count == 1 ? "1 Segment" : $"{count} Segmente";  // ↳ Verknüpft die Teilausdrücke mit ==

    public Result CheckLine(string kind, IEnumerable<Cell> cells, int dir = 0,bool pavers=false,CircularWalk? arc=null)  // ↳ Definiert die Aktion CheckLine.
        => PlanLine(kind, cells, dir, pavers, out _, out _, out _,arc);  // ↳ Ergänzt CheckLine um => PlanLine(kind, cells, dir…

    public Result BuildLine(string kind, IEnumerable<Cell> cells, int dir = 0,bool pavers=false,CircularWalk? arc=null)  // ↳ Definiert die Aktion BuildLine.
    {  // ↳ Beginn von BuildLine
        // Recompute the entire proposal on release. The preview may have been drawn
        // before a purchase, movement, or a change to the surrounding buildings.
        var result = PlanLine(kind, cells, dir, pavers, out var added, out decimal price, out var checkedMap,arc);  // ↳ Ermittelt result für BuildLine.
        if (!result.Ok) return result;  // ↳ Liefert result, falls !result.Ok
        decimal previous = F.Log.Expense.GetValueOrDefault(ConstructionAccount);  // ↳ Initialisiert previous mit F.Log.Expense.GetValueOrDefault…
        int count=kind=="fence"&&arc!=null?FenceTrace.For(arc).Segments:added.Length;  // ↳ Die Anzahl gekaufter Zaunteile folgt der Länge.
        Pay(ConstructionAccount, price, kind, count);  // ↳ Ruft Pay auf
        S.Sites.AddRange(added);  // ↳ Ruft S.Sites.AddRange mit added auf
        F.Next += added.Length;  // ↳ Ergänzt F.Next um added.Length
        Rebuild(checkedMap);  // ↳ Ruft Rebuild mit checkedMap auf
        lastLine = new(added, Map, F.Log, F.Day, F.Next, F.Money, F.Log.Cost, F.Log.Gain, previous, price);  // ↳ Setzt lastLine auf eine neue Instanz mit (added, Map, F.Log, F.Day, F.Next, F.Money…
        return Yes($"{(pavers?"Pflasterweg":added[0].Spec.Name)}   ·   {LineSize(kind, count,arc==null||kind=="fence"?null:added.Sum(p=>arc.Layout().Area(p.At)))} neu   ·   −{Euro.Show(price)}");  // ↳ Liefert Yes($"{(pavers?"Pflasterweg":added[0].Spec.Name)…
    }  // ↳ Ende von BuildLine

    Result PlanLine(string kind, IEnumerable<Cell> cells, int dir,bool pavers,  // ↳ Definiert PlanLine mit Rückgabetyp Result
        out Site[] added, out decimal price, out WayMap? checkedMap,CircularWalk? arc)  // ↳ Ergänzt PlanLine um out Site[] added, out decimal…
    {  // ↳ Beginn von PlanLine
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
        foreach (var b in S.Sites)  // ↳ Verarbeitet jedes b aus S.Sites
        {  // ↳ Beginn von Schleife über S.Sites
            if (b.Kind == kind && b.Owner == 0 && b.Fence==null) { fresh.Remove(b.At); continue; }  // ↳ Führt den Zweig aus, wenn b.Kind == kind && b.Owner == 0
            if (b.Cells().Any(p=>fresh.Contains(p)&&(arc==null||b.CutsArc(arc,p)))) return No($"Im Weg steht ein Objekt   ·   {b.Spec.Name}");  // ↳ Ein Kurvenrand neben einer Hauswand darf in derselben Zelle liegen.
            if (fence && b.Entrance && fresh.Contains(b.Door)) return No($"Zugang freihalten   ·   {b.Spec.Name}");  // ↳ Ruft No auf, falls fence && b.Entrance && fresh.Contains(b…
        }  // ↳ Ende von Schleife über S.Sites
        if (fresh.Count == 0) return No("Diese Strecke ist bereits vorhanden.");  // ↳ Meldet die Ablehnung „Diese Strecke ist bereits vorhanden.“, falls fresh.Count == 0
        if (!JoinedStroke(stroke,fence||arc!=null)) return No("Zeichne eine zusammenhängende Strecke ohne Lücken.");  // ↳ Schmale Randstücke bilden eine zusammenhängende Fläche auch neben einer gesperrten Feldmitte.
        if (F.Next < 1 || (long)F.Next + fresh.Count >= 1_000_000_000) return No("Keine weiteren Objekt-IDs verfügbar.");  // ↳ Meldet die Ablehnung „Keine weiteren Objekt-IDs verfügbar.“, falls F.Next < 1 || (long)F.Next + fresh.Count…
        decimal? area=arc==null?null:fresh.Sum(p=>arc.Layout().Area(p));  // ↳ Ergänzt PlanLine um decimal?…
        price = arc==null?fresh.Count*(pavers?3:Spec.All[kind].Price):fresh.Sum(p=>arc.Layout().Price(p,pavers));  // ↳ Setzt price auf arc==null?fresh.Count*(pavers?3:Sp…

        if (!Euro.Valid(F.Log.Cost + price)) return No("Der heutige Buchungsrahmen ist ausgeschöpft.");  // ↳ Meldet die Ablehnung „Der heutige Buchungsrahmen ist ausgeschöpft.“, falls !Euro.Valid(F.Log.Cost + price)

        added = stroke.Where(fresh.Contains)  // ↳ Setzt added auf ein Array aus stroke.Where(fresh.Contains) .Select((c, i…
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
        var occupied=S.Sites.SelectMany(site=>site.Cells().Select(cell=>(cell,site))).ToLookup(pair=>pair.cell,pair=>pair.site);  // ↳ Die tatsächlichen Umrisse nur bei gemeinsamen Zellen vergleichen.
        var doors=S.Sites.Where(s=>s.Entrance).ToArray();  // ↳ Der Zugang kann auch vor dem belegten Gebäudegrundriss liegen.
        var planned=new List<Site>(cells.Count);  // ↳ Auch die Kosten einer Kurve werden erst nach allen Konfliktprüfungen fällig.
        foreach(var cell in cells){
            var site=new Site(F.Next+planned.Count,"fence",cell,dir,0){Fence=arc,BuiltDay=ConstructionDay};  // ↳ Behält für jedes Teilstück die gemeinsamen Enden und die exakte Linie.
            if(!cell.Inside||site.Cells().Any(p=>Land(p)?.Owner!=0))return No("Der ganze Zaun muss auf deinem Hof liegen.");
            if(!Level(site)||site.Cells().Any(p=>!Level(site with{At=p,Fence=null})))return No("Für den Zaun zuerst die Fläche einebnen.");
            foreach(var door in doors)if(site.BlocksEntrance(door))return No($"Zugang freihalten   ·   {door.Spec.Name}");  // ↳ Schützt auch den Abschnitt zwischen Gebäude und Wegpunkt.
            foreach(var part in site.Cells())foreach(var other in occupied[part])
                if(site.Intersects(other))return No($"Im Weg steht ein Objekt   ·   {other.Spec.Name}");  // ↳ Bestehende Zäune lassen sich nicht überbauen.
            planned.Add(site);
        }
        added=planned.ToArray();price=trace.Price;  // ↳ Kein Aufpreis, wenn der Strich eine weitere Zellgrenze schneidet.
        if(!Euro.Valid(F.Log.Cost+price))return No("Der heutige Buchungsrahmen ist ausgeschöpft.");
        var all=S.Sites.Concat(added).ToArray();checkedMap=MapFor(all);  // ↳ Prüft auch eine geschlossene Einzäunung im Ganzen.
        if(!Accessible(checkedMap,all))return No("Der Zaun blockiert einen Zugang, eine Person oder einen laufenden Weg.");
        string size=LineSize("fence",trace.Segments)+" bis 1 m";  // ↳ Zeigt angebrochene Meter als ganze Zaunsegmente an.
        if(F.Money<price)return No($"{size}   ·   {Euro.Show(price)}   ·   fehlen {Euro.Show(price-F.Money)}");
        return Yes($"{size} neu   ·   {Euro.Show(price)}");
    }  // ↳ Ende der Zaunprüfung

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
            if (first < 0) return false;  // ↳ Liefert false, falls first < 0
            for (int i = 0; i < r.Added.Length; i++)  // ↳ Wiederholt den Schritt, solange i < r.Added.Length
                if (S.Sites[first + i] != r.Added[i]) return false;  // ↳ Liefert false, falls S.Sites[first + i] != r.Added[i]
            return true;  // ↳ Liefert true
        }  // ↳ Ende von get
    }  // ↳ Ende von CanUndoLine

    public Result UndoLine()  // ↳ Definiert UndoLine mit Rückgabetyp Result
    {  // ↳ Beginn von UndoLine
        if (!CanUndoLine || lastLine is not {} r) return No("Keine unveränderte Strecke zum Zurücknehmen.");  // ↳ Meldet die Ablehnung „Keine unveränderte Strecke zum Zurücknehmen.“, falls !CanUndoLine || lastLine is not {} r
        lastLine = null;  // ↳ Setzt lastLine auf null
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
