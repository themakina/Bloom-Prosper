using Bloom;  // ↳ Importiert Bloom
using Tal;  // ↳ Importiert Tal

public static class LinearBuildTests  // ↳ Definiert die Klasse LinearBuildTests
{  // ↳ Beginn von LinearBuildTests
    static void Check(bool success, string detail)  // ↳ Definiert die Aktion Check
    {  // ↳ Beginn von Check
        if (!success) throw new InvalidOperationException("Streckenbau · " + detail);  // ↳ Lehnt die Eingabe mit InvalidOperationException ab, falls !success
    }  // ↳ Ende von Check
    static void Ok(Result result) => Check(result.Ok, result.Message);  // ↳ Ok liefert Check(result.Ok, result.Message)
    static Valley Reload(Valley v) => ValleyStore.Decode(ValleyStore.Encode(v));  // ↳ Reload liefert ValleyStore.Decode(ValleyStore.Encode(v))

    // A failure cannot leave even one segment, ID, debit, invalidated route or lost receipt.
    static void Reject(Valley v, string kind, Cell[] cells, int dir = 0)  // ↳ Definiert die Aktion Reject
    {  // ↳ Beginn von Reject
        var before = ValleyStore.Encode(v);  // ↳ Initialisiert before mit ValleyStore.Encode(v)
        var map = v.Map;  // ↳ Initialisiert map mit v.Map
        var revision = v.Revision;  // ↳ Initialisiert revision mit v.Revision
        bool undo = v.CanUndoLine;  // ↳ Initialisiert undo mit v.CanUndoLine
        var check = v.CheckLine(kind, cells, dir);  // ↳ Initialisiert check mit v.CheckLine(kind, cells, dir)
        var buy = v.BuildLine(kind, cells, dir);  // ↳ Initialisiert buy mit v.BuildLine(kind, cells, dir)
        Check(!check.Ok && !buy.Ok && check.Message == buy.Message, "Unzulässige Strecke " + kind);  // ↳ Prüft !check.Ok && !buy.Ok && check…
        Check(v.Map == map && v.Revision == revision && v.CanUndoLine == undo &&  // ↳ Prüft „Teilbuchung trotz Ablehnung“
              before.SequenceEqual(ValleyStore.Encode(v)), "Teilbuchung trotz Ablehnung");  // ↳ Ruft before.SequenceEqual mit ValleyStore.Encode(v) auf
    }  // ↳ Ende von Reject

    public static void Run()  // ↳ Definiert die Aktion Run
    {  // ↳ Beginn von Run
        ExtendPath();  // ↳ Kontrolliert die gemeinsame Anschlusszelle einschließlich der gezeichneten Geometrie.
        Console.WriteLine("OK WEGKENNZEICHEN · gleicher Name auf zwei Wegen, Rücknahme auf Erde und Pflaster erhält nur den bestehenden Anschluss nach Laden");  // ↳ Meldet die geprüften Beläge erst nach beiden Durchläufen.
        FreeFence();  // ↳ Prüft die freie Linie und ihre tatsächliche Sperrwirkung.
        Crossings();  // ↳ Ruft Crossings auf
        Boundaries();  // ↳ Ruft Boundaries auf
        Access();  // ↳ Ruft Access auf
        Receipts();  // ↳ Ruft Receipts auf
        LargeStroke();  // ↳ Ruft LargeStroke auf
        Console.WriteLine("OK Streckenbau · 276 Zellen, Kreuzungen, Budget, Flächenrecht, Zugänge, Schrittprüfung und einmalige Rücknahme");  // ↳ Gibt "OK Streckenbau · 276 Zellen,… aus
    }  // ↳ Ende von Run

    static void ExtendPath(){  // ↳ Das erste Ende belegt erst zehn Zentimeter der zweiten Zelle.
        static CircularWalk Straight(int a,int b){
            var start=FinePoint.Split(a,50);var end=FinePoint.Split(b,50);  // ↳ Beide Richtungen in Weltzentimetern.
            return new(start.Cell,end.Cell,0,1,false){Ends=new(start.Point,end.Point)};
        }
        Cell seam=new(1,0);
        static void Filled(Valley farm,Cell cell,double left,double right){
            var site=farm.S.Sites.Single(b=>b.Kind=="path"&&b.At==cell);
            var vertices=site.Arc!.Layout().Tiles[cell].SelectMany(strip=>strip).Select(v=>v.At.X).ToArray();  // ↳ Das 3D-Modell verwendet genau diese geschnittenen Streifen.
            Check(Math.Abs(vertices.Min()-left)<.00001&&Math.Abs(vertices.Max()-right)<.00001&&
                Math.Abs(site.Area-(right-left))<.0001,"Lückenlose Anschlussfläche im Modell und Flächenbuch");
        }
        foreach(bool paved in new[]{false,true}){
            var v=Valley.Create(17);decimal rate=paved?3:1;
            var first=Straight(10,110);var extension=paved?Straight(310,110):Straight(110,310);  // ↳ Die Ziehrichtung ändert weder Preis noch Anschluss.
            Ok(v.BuildLine("path",[],pavers:paved,arc:first));
            v=Reload(v);Filled(v,seam,1,1.10);
            Ok(v.SetMark(v.At(seam)!,-1,"Westweg",0x35736a,MarkShape.Raute,null));  // ↳ Gibt dem bestehenden Wegende einen eigenen Namen vor der Verlängerung.
            var old=v.At(seam)!;int next=v.F.Next;var before=ValleyStore.Encode(v);
            var quote=v.CheckLine("path",[],pavers:paved,arc:extension);Ok(quote);
            Check(quote.Message.Contains("2 m²")&&quote.Message.Contains(Euro.Show(2*rate))&&before.SequenceEqual(ValleyStore.Encode(v)),"Vorschau zählt auch die fehlenden 90 Zentimeter");
            Ok(v.BuildLine("path",[],pavers:paved,arc:extension));
            var loaded=Reload(v);
            foreach(var farm in new[]{v,loaded}){
                Filled(farm,seam,1,2);Filled(farm,new(2,0),2,3);Filled(farm,new(3,0),3,3.10);
                Check(farm.F.Next==next+2&&farm.At(seam)?.Id==old.Id&&farm.F.Money==32-3*rate&&farm.F.Log.Expense["Hofausbau"]==3*rate&&
                    farm.S.Sites.Where(s=>s.Arc!=null).Sum(s=>s.Price)==3*rate,"Nur die zwei neuen Meter einmal abgerechnet");
            }
            var extra=v.At(new(2,0))!;  // ↳ Merkt sich einen neu hinzugekommenen Wegmeter.
            Ok(v.SetMark(extra,-1,"Westweg",0x35736a,MarkShape.Raute,null));  // ↳ Beide Stücke tragen bewusst den gleichen Namen und dasselbe Symbol.
            Check(v.CanUndoLine&&Reload(v).MarkOf(extra.Id)?.Name=="Westweg","Kennzeichen bleibt unabhängig von der Rücknahme");  // ↳ Kennzeichnen verändert weder Preis noch Bauauftrag.
            var extended=ValleyStore.Encode(v);
            Check(!v.BuildLine("path",[],pavers:paved,arc:extension).Ok&&extended.SequenceEqual(ValleyStore.Encode(v)),"Keine zweite Buchung durch Überzeichnen");
            Ok(v.UndoLine());
            Check(v.At(seam)==old&&v.F.Money==32-rate&&!v.CanUndoLine,"Rücknahme stellt das alte Wegende wieder her");
            var restored=Reload(v);  // ↳ Prüft die Wiederherstellung vor einer möglichen erneuten Nutzung der Nummer.
            Check(restored.By(extra.Id)==null&&restored.MarkOf(extra.Id)==null&&restored.MarkOf(old.Id)?.Name=="Westweg"&&  // ↳ Nur der erhaltene Weg trägt noch das Kennzeichen.
                restored.S.Marks?.Count==1,"Kein verwaistes oder übernommenes Wegkennzeichen");  // ↳ Deckt auch gleichlautende Einträge auf beiden Seiten des Anschlusses ab.
            Filled(Reload(v),seam,1,1.10);
            var shortLine=Straight(110,170);int unchanged=v.F.Next;
            Ok(v.BuildLine("path",[],pavers:paved,arc:shortLine));
            Filled(Reload(v),seam,1,1.70);
            Check(v.F.Next==unchanged&&v.F.Money==32-1.6m*rate,"Verlängerung ohne neue Standortkennung");
            Ok(v.UndoLine());Check(v.At(seam)==old&&v.F.Money==32-rate,"Kurze Verlängerung vollständig rücknehmbar");
            var untouched=ValleyStore.Encode(v);
            var shifted=Straight(111,310);
            var gap=v.CheckLine("path",[],pavers:paved,arc:shifted);
            Check(!gap.Ok&&gap.Message.Contains("Teilweise belegte Wegfläche")&&!v.BuildLine("path",[],pavers:paved,arc:shifted).Ok&&
                !v.BuildLine("path",[],pavers:!paved,arc:extension).Ok&&untouched.SequenceEqual(ValleyStore.Encode(v)),"Lücke oder Belagwechsel vor jeder Zahlung abweisen");
        }
        Console.WriteLine("OK WEGANSCHLUSS · 10 cm Bestand und 90 cm Ergänzung · 2 m Kies für 2 €, Pflaster für 6 € · Laden, kurze Verlängerung und Rücknahme");
    }  // ↳ Ende der Anschlussprobe

    static void FreeFence(){  // ↳ Die Zaunbreite darf keine zusätzlichen Meterfelder in Rechnung stellen.
        var v=Valley.Create(17);
        var single=new CircularWalk(new(1,1),new(1,1),0,1,false){Ends=new(new(8,19),new(92,19))};  // ↳ Kein Sprung zur Mitte der Zelle.
        var part=FenceTrace.For(single)[single.Start];
        Check(part.Posts.Count==2&&Math.Abs(part.Posts[0].Y-1.19f)<.00001f&&Math.Abs(part.Posts[1].X-1.92f)<.00001f,"Freie Endpunkte des Einzelstücks");
        Ok(v.BuildLine("fence",[],arc:single));
        Check(v.F.Money==30&&v.At(single.Start)?.Fence==single,"Ein einzelnes Segment zum festen Preis");
        Ok(v.UndoLine());
        foreach(int metres in new[]{1,3})foreach(int cm in new[]{0,1,37,99}){  // ↳ Derselbe Kauf kostet auch bei einer Verschiebung über eine Zellgrenze gleich viel.
            var shifted=new CircularWalk(new(0,1),new(metres,1),0,1,false){Ends=new(new(cm,50),new(cm,50))};
            var layout=FenceTrace.For(shifted);
            Check(layout.Segments==metres&&layout.Price==2*metres&&layout.Cells.Count==metres+(cm==0?0:1),"Gleiche Länge trotz zusätzlicher Randzelle");
            Ok(v.BuildLine("fence",[],arc:shifted));
            var check=Reload(v);
            Check(check.F.Money==32-2*metres&&check.S.Sites.Where(s=>s.Fence!=null).Sum(s=>s.Price)==2*metres,"Kaufwert der Teilobjekte nach Verschiebung");
            Ok(v.UndoLine());
            Check(v.F.Money==32,"Unveränderte Rückzahlung der Gesamtlänge");
        }
        var line=new CircularWalk(new(0,1),new(2,1),0,1,false){Ends=new(new(20,0),new(80,0))};  // ↳ Die Mittellinie liegt auf der Grenze zweier Zellreihen.
        var trace=FenceTrace.For(line);
        Cell near=new(1,0),far=new(1,1);
        Check(trace.Cells.Count==3&&trace.Cells.SelectMany(c=>trace[c].Posts).Distinct().Count()==4,"Drei Abschnitte mit vier gemeinsamen Pfosten");
        var before=ValleyStore.Encode(v);
        var preview=v.CheckLine("fence",[],arc:line);Ok(preview);
        Check(preview.Message.Contains("3 Segmente")&&preview.Message.Contains("6,00 €")&&before.SequenceEqual(ValleyStore.Encode(v)),"Vorschau der schmalen Linie ohne Buchung");
        Ok(v.BuildLine("fence",[],arc:line));
        Check(v.F.Money==26&&v.Map.Free(near)&&v.Map.Free(far)&&!v.Map.Edge(near,far)&&!v.Map.Edge(far,near),"Beide Seiten frei, Durchgang in beide Richtungen gesperrt");
        var saved=Reload(v);
        Check(saved.S.Sites.Count(x=>x.Fence==line)==3&&!saved.Map.Edge(near,far),"Die Kante bleibt beim Laden gesperrt");
        Check(!saved.BuildLine("fence",[],arc:line).Ok&&saved.F.Money==26,"Doppelte Spur ohne weitere Buchung");
        int slot=saved.S.Sites.FindIndex(x=>x.Fence!=null);
        saved.S.Sites[slot]=saved.S.Sites[slot] with{At=new(5,5)};  // ↳ Die zugehörige Mittellinie geht nicht durch den verschobenen Abschnitt.
        bool invalid=false;try{ValleyStore.Encode(saved);}catch(InvalidDataException){invalid=true;}
        Check(invalid,"Zaun außerhalb der eigenen Spur abgelehnt");
        Ok(v.UndoLine());
        Check(v.Map.Edge(near,far)&&v.F.Money==32&&!v.UndoLine().Ok,"Einmalige Rückzahlung und Öffnung der Laufkante");
        Ok(v.BuildLine("fence",[far]));
        Check(!v.BuildLine("fence",[],arc:line).Ok&&v.F.Money==30,"Kein Überzeichnen eines alten Zauns");
        Ok(v.UndoLine());
        var door=v.Home.Door;
        var acrossDoor=single with{Start=door,End=door,Ends=new(new(10,50),new(90,50))};
        Check(!v.CheckLine("fence",[],arc:acrossDoor).Ok&&!v.BuildLine("fence",[],arc:acrossDoor).Ok&&v.F.Money==32,"Zugang zum Wohnhaus bleibt offen");
        var bend=new CircularWalk(new(0,1),new(2,1),0,1,false){Ends=new(new(25,25),new(75,25)),Bend=new(new(1,3),new(50,25))};  // ↳ Bogenmitte bei 1,50 m und 2,25 m.
        var ink=bend with{Bend=null,Ink=new FreeTrace([new(25,125),new(150,270),new(275,125)])};
        foreach(var path in new[]{bend,ink}){
            var curve=FenceTrace.For(path);int count=curve.Cells.Count;
            Check(count>0&&curve.Cells.Contains(new(1,2))&&!curve.Cells.Contains(new(1,1)),"Der Zaun folgt dem Verlauf statt der Sehne");
            var posts=curve.Cells.SelectMany(c=>curve[c].Posts).ToArray();
            Check(posts.Length>=3&&posts.Distinct().Count()==posts.Length,"Keine doppelten Kurvenpfosten");
            Ok(v.BuildLine("fence",[],arc:path));
            var copy=Reload(v);
            Check(copy.F.Money==32-curve.Price&&copy.S.Sites.Count(x=>x.Fence==path)==count&&copy.S.Sites.Where(x=>x.Fence!=null).Sum(x=>x.Price)==curve.Price,"Vorlage, Preis und gebaute Kurve nach Laden");
            Ok(v.UndoLine());
        }
        var points=new List<Cell>();  // ↳ Zwölf lange parallele Bahnen mit ausreichend breiten Kehren.
        for(int row=0;row<12;row++){
            int direction=row%2==0?1:-1,z=-1050+185*row;
            points.Add(new(-1050*direction,z));
            for(int x=-900;x<=900;x+=50)points.Add(new(x*direction,z));
            points.Add(new(1050*direction,z));
        }
        var a=FinePoint.Split(points[0].X,points[0].Z);var b=FinePoint.Split(points[^1].X,points[^1].Z);
        var large=new CircularWalk(a.Cell,b.Cell,0,1,false){Ends=new(a.Point,b.Point),Ink=new FreeTrace(points.ToArray())};
        Check(large.Problem==""&&large.Ink.Count==468&&FenceTrace.For(large).Cells.Count*large.Ink.Count>100_000,"Gültige, aber zu große Linienvorlage");
        var unchanged=ValleyStore.Encode(v);
        foreach(var kind in new[]{"fence","path"}){
            var denied=v.CheckLine(kind,[],arc:large);
            var order=v.BuildLine(kind,[],arc:large);
            Check(!denied.Ok&&!order.Ok&&denied.Message==order.Message&&denied.Message.Contains("Teile die Strecke")&&unchanged.SequenceEqual(ValleyStore.Encode(v)),"Speichergrenze vor der Buchung für "+kind);
        }
        Console.WriteLine("OK LINIENSPEICHER · 468 Punkte · zu große Weg- und Zaunaufträge vor jeder Buchung abgewiesen");
        Console.WriteLine("OK FREIER ZAUN · 1 m für 2 € und 3 m für 6 € an vier Positionen, Laufkante, Hauseingang, Altholz, Kurve und Freihand, Laden und Rücknahme");
    }  // ↳ Ende der Zaunprobe

    static void Crossings()  // ↳ Definiert die Aktion Crossings
    {  // ↳ Beginn von Crossings
        var v = Valley.Create(17);  // ↳ Initialisiert v mit Valley.Create(17)
        Cell center = new(0, 0);  // ↳ Initialisiert center mit eine neue Instanz mit (0, 0)
        Ok(v.Build("path", center));  // ↳ Ruft Ok auf
        var existing = v.At(center);  // ↳ Initialisiert existing mit v.At(center)
        int next = v.F.Next;  // ↳ Initialisiert next mit v.F.Next
        Cell[] line = [new(-1, 0), center, new(1, 0), center, new(0, 1), new(0, 1), center, new(1, -1)];  // ↳ Initialisiert line mit [new(-1, 0), center, new(1, 0), center,…
        var before = ValleyStore.Encode(v);  // ↳ Initialisiert before mit ValleyStore.Encode(v)
        var preview = v.CheckLine("path", line);  // ↳ Initialisiert preview mit v.CheckLine("path", line)
        Check(preview.Ok && preview.Message.Contains("4 m²"), "Fläche nach Abzug der Kreuzung");  // ↳ Prüft „Fläche nach Abzug der Kreuzung“
        Check(before.SequenceEqual(ValleyStore.Encode(v)), "Vorschau verändert Welt");  // ↳ Prüft „Vorschau verändert Welt“
        Ok(v.BuildLine("path", line));  // ↳ Ruft Ok auf
        Check(v.F.Next == next + 4 && v.F.Money == 27 && v.F.Log.Cost == 5 && v.At(center) == existing &&  // ↳ Prüft „Kreuzung und Doppelbelegung“
              line.All(p => v.Map.Speed(p) == 2.45) && v.CanUndoLine, "Kreuzung und Doppelbelegung");  // ↳ Ruft line.All auf
        Reject(v, "path", line);  // ↳ Ruft Reject auf
        Reject(v, "fence", [new(0, -1), center]);  // ↳ Ruft Reject auf
        var loaded = Reload(v);  // ↳ Initialisiert loaded mit Reload(v)
        Check(!loaded.CanUndoLine && !loaded.UndoLine().Ok && loaded.F.Money == 27 &&  // ↳ Prüft „Quittung wurde über einen Neustart wiederverwendet“
              loaded.At(center) == existing, "Quittung wurde über einen Neustart wiederverwendet");  // ↳ Verknüpft die Teilausdrücke mit ==
        Ok(v.UndoLine());  // ↳ Ruft Ok mit v.UndoLine() auf
        Check(!v.CanUndoLine && !v.UndoLine().Ok && v.F.Money == 31 && v.F.Log.Cost == 1 &&  // ↳ Prüft „Rücknahme einschließlich alter Strecke“
              v.F.Log.Gain == 0 && v.At(center) == existing && v.At(new(0, 1)) == null &&  // ↳ Verknüpft die Teilausdrücke mit ==
              v.Map.Speed(new(0, 1)) == 1.5 && v.F.Next == next + 4, "Rücknahme einschließlich alter Strecke");  // ↳ Verknüpft die Teilausdrücke mit ==
        Ok(v.BuildLine("fence", [new(0, 1)], 3));  // ↳ Ruft Ok auf
        Check(v.At(new(0, 1)) is { Dir: 3 } fence && fence.Id == next + 4 && !v.Map.Free(fence.At),  // ↳ Prüft „Drehung, Sperre oder wiederverwendete ID“
            "Drehung, Sperre oder wiederverwendete ID");  // ↳ Übergibt "Drehung, Sperre oder wiederverwendete ID"
        Ok(v.UndoLine());  // ↳ Ruft Ok mit v.UndoLine() auf
        Check(Reload(v).F.Money == 31 && v.Map.Free(new(0, 1)), "Weg nach Rücknahme");  // ↳ Prüft „Weg nach Rücknahme“
    }  // ↳ Ende von Crossings

    static void Boundaries()  // ↳ Definiert die Aktion Boundaries
    {  // ↳ Beginn von Boundaries
        var v = Valley.Create(341);  // ↳ Initialisiert v mit Valley.Create(341)
        Reject(v, "lamp", [new(0, 0)]);  // ↳ Ruft Reject auf
        Reject(v, "fence", []);  // ↳ Ruft Reject auf
        Reject(v, "fence", [new(1, 2)], 4);  // ↳ Ruft Reject auf
        Reject(v, "path", [new(0, 0), new(0, 2)]);  // ↳ Ruft Reject auf
        Reject(v, "path", [new(11, 0), new(12, 0)]);  // ↳ Ruft Reject auf
        Reject(v, "path", [new(int.MaxValue, int.MinValue)]);  // ↳ Ruft Reject auf
        Reject(v, "path", [v.Well.At.Offset(-1, 0), v.Well.At]);  // ↳ Ruft Reject auf
        Reject(v, "fence", [v.Well.Door]);  // ↳ Ruft Reject auf
        Ok(v.BuildLine("path", [v.Well.Door]));  // ↳ Ruft Ok auf
        Ok(v.UndoLine());  // ↳ Ruft Ok mit v.UndoLine() auf
        Ok(v.BuildLine("fence", [new(0, 1)]));  // ↳ Ruft Ok auf
        Reject(v, "path", [new(0, 0), new(1, 1)]); // diagonal would cut through the fence  // ↳ Ruft Reject auf
        Ok(v.UndoLine());  // ↳ Ruft Ok mit v.UndoLine() auf
        Cell[] stroke = [new(0, 0), new(1, 1), new(2, 1)];  // ↳ Initialisiert stroke mit [new(0, 0), new(1, 1), new(2, 1)]
        v.F.Money = 6;  // ↳ Setzt v.F.Money auf 6
        var preview = v.CheckLine("fence", stroke);  // ↳ Initialisiert preview mit v.CheckLine("fence", stroke)
        Check(preview.Ok && preview.Message.Contains("3 Segmente"), "Anzahl Zaunsegmente");  // ↳ Prüft „Anzahl Zaunsegmente“
        Ok(v.Buy("radish"));  // ↳ Ruft Ok mit v.Buy("radish") auf
        Reject(v, "fence", stroke); // the price changed relative to the remaining budget  // ↳ Ruft Reject auf
        v.F.Next = 999_999_999;  // ↳ Setzt v.F.Next auf 999_999_999
        Reject(v, "path", [new(0, 0)]);  // ↳ Ruft Reject auf
    }  // ↳ Ende von Boundaries

    static void Access()  // ↳ Definiert die Aktion Access
    {  // ↳ Beginn von Access
        var ring = (from x in Enumerable.Range(-2, 6)  // ↳ Initialisiert ring mit ein Array aus (from x in Enumerable.Range(-2, 6) from z…
                    from z in Enumerable.Range(-2, 6)  // ↳ Ergänzt die Argumente von (from x in Enumerable.Range…
                    where x is -2 or 3 || z is -2 or 3  // ↳ Ergänzt die Argumente von (from x in Enumerable.Range…
                    select new Cell(x, z)).ToArray();  // ↳ Ergänzt die Argumente von (from x in Enumerable.Range…
        Cell opening = new(1, 3);  // ↳ Initialisiert opening mit eine neue Instanz mit (1, 3)
        foreach (string kind in new[] { "shed", "apple", "bed" })  // ↳ Verarbeitet jedes kind aus new[] { "shed", "apple", "bed" }
        {  // ↳ Beginn von Schleife über new[] { "shed", "apple",…
            var v = Valley.Create(87);  // ↳ Initialisiert v mit Valley.Create(87)
            v.F.Money = 500;  // ↳ Setzt v.F.Money auf 500
            if (kind == "bed") Ok(v.Order("hoe", new(0, 0)));  // ↳ Ruft Ok auf, falls kind == "bed"
            else Ok(v.Build(kind, kind == "shed" ? new(-1, -1) : new(0, 0)));  // ↳ Führt den Alternativzweig aus
            v.Advance(100);  // ↳ Rückt die Simulation um 100 vor
            Ok(v.Order("walk", v.Home.At));  // ↳ Ruft Ok auf
            v.Advance(100);  // ↳ Rückt die Simulation um 100 vor
            Check(v.S.Sites.Any(s => s.Kind == kind), "Testobjekt fehlt");  // ↳ Prüft „Testobjekt fehlt“
            foreach (var c in ring) Ok(v.CheckLine("fence", [c]));  // ↳ Verarbeitet jedes c aus ring
            Reject(v, "fence", ring); // all cells separately legal, jointly destructive  // ↳ Ruft Reject auf
            Ok(v.BuildLine("fence", ring.Where(c => c != opening)));  // ↳ Ruft Ok auf
            Reject(v, "fence", [opening]);  // ↳ Ruft Reject auf
            Check(!v.Build("fence", opening).Ok, "Einzelbau umgeht Prüfung");  // ↳ Prüft „Einzelbau umgeht Prüfung“
            Ok(v.UndoLine());  // ↳ Ruft Ok mit v.UndoLine() auf
        }  // ↳ Ende von Schleife über new[] { "shed", "apple",…
        var a = Valley.Create(87);  // ↳ Initialisiert a mit Valley.Create(87)
        a.F.Money = 500;  // ↳ Setzt a.F.Money auf 500
        Ok(a.BuildLine("fence", ring));  // ↳ Ruft Ok auf
        Reject(a, "path", [new(1, 1)]); // unreachable, though empty and owned  // ↳ Ruft Reject auf
        Ok(a.UndoLine());  // ↳ Ruft Ok mit a.UndoLine() auf
        Ok(a.Order("walk", new(0, 0)));  // ↳ Ruft Ok auf
        Reject(a, "fence", [new(10, 4)]);  // ↳ Ruft Reject auf
        a.Advance(80);  // ↳ Rückt die Simulation um 80 vor
        Reject(a, "fence", ring); // player would be locked inside  // ↳ Ruft Reject auf
        Ok(a.Order("walk", new(1, 1)));  // ↳ Ruft Ok auf
        a.Advance(.1);  // ↳ Rückt die Simulation um .1 vor
        a.Cancel();  // ↳ Ruft a.Cancel auf
        Check(a.Player.Next == new Cell(1, 1), "Diagonalschritt fehlt");  // ↳ Prüft „Diagonalschritt fehlt“
        Reject(a, "fence", [new(0, 0)]);  // ↳ Ruft Reject auf
        Reject(a, "fence", [new(1, 1)]);  // ↳ Ruft Reject auf
        Reject(a, "fence", [new(0, 1)]); // shoulder of the current diagonal  // ↳ Ruft Reject auf
    }  // ↳ Ende von Access

    static void Receipts()  // ↳ Definiert die Aktion Receipts
    {  // ↳ Beginn von Receipts
        foreach (string change in new[] { "day", "purchase", "move", "remove", "modify" })  // ↳ Verarbeitet jedes change aus new[] { "day", "purchase", "move",…
        {  // ↳ Beginn von Schleife über new[] { "day", "purchase",…
            var v = Valley.Create(299);  // ↳ Initialisiert v mit Valley.Create(299)
            Ok(v.BuildLine("path", [new(1, 0)]));  // ↳ Ruft Ok auf
            int id = v.S.Sites[^1].Id;  // ↳ Initialisiert id mit v.S.Sites[^1].Id
            switch (change)  // ↳ Wählt den Fall für change
            {  // ↳ Beginn von Fallunterscheidung für change
                case "day": Ok(v.Finish()); break;  // ↳ Behandelt den Wert "day"
                case "purchase": Ok(v.Buy("radish")); break;  // ↳ Behandelt den Wert "purchase"
                case "move": Ok(v.Build("path", new(1, 1), 0, id)); break;  // ↳ Behandelt den Wert "move"
                case "remove": Ok(v.Dismantle(id)); break;  // ↳ Behandelt den Wert "remove"
                case "modify": v.S.Sites[^1] = v.S.Sites[^1] with { Dir = 2 }; break;  // ↳ Behandelt den Wert "modify"
            }  // ↳ Ende von Fallunterscheidung für change
            decimal balance = v.F.Money;  // ↳ Initialisiert balance mit v.F.Money
            Check(!v.CanUndoLine && !v.UndoLine().Ok && v.F.Money == balance, "Alte Rückzahlung · " + change);  // ↳ Prüft !v.CanUndoLine && !v.UndoLine()…
        }  // ↳ Ende von Schleife über new[] { "day", "purchase",…
        var both = Valley.Create(3);  // ↳ Initialisiert both mit Valley.Create(3)
        Ok(both.BuildLine("path", [new(1, 0)]));  // ↳ Ruft Ok auf
        Ok(both.BuildLine("path", [new(1, 0), new(2, 0)]));  // ↳ Ruft Ok auf
        Ok(both.UndoLine());  // ↳ Ruft Ok mit both.UndoLine() auf
        Check(!both.UndoLine().Ok && both.F.Money == 31 && both.F.Log.Cost == 1, "Ältere Quittung lebt wieder auf");  // ↳ Prüft „Ältere Quittung lebt wieder auf“
    }  // ↳ Ende von Receipts

    static void LargeStroke()  // ↳ Definiert die Aktion LargeStroke
    {  // ↳ Beginn von LargeStroke
        var v = Valley.Create(78);  // ↳ Initialisiert v mit Valley.Create(78)
        var area = Enumerable.Range(0, 12).SelectMany(z =>  // ↳ Initialisiert area mit ein Array aus Enumerable.Range(0, 12).SelectMany(z =>…
            Enumerable.Range(-11, 23).Select(x => new Cell(z % 2 == 0 ? x : -x, z))).ToArray();  // ↳ Ruft Select auf
        v.F.Money = area.Length;  // ↳ Setzt v.F.Money auf area.Length
        Ok(v.BuildLine("path", area.Concat(area.Reverse())));  // ↳ Ruft Ok auf
        Check(v.F.Money == 0 && Reload(v).F.Log.Cost == area.Length, "Große Schleife");  // ↳ Prüft „Große Schleife“
        Ok(v.UndoLine());  // ↳ Ruft Ok mit v.UndoLine() auf
        Ok(v.Finish());  // ↳ Ruft Ok mit v.Finish() auf
        Check(Reload(v).F.Reports[^1].Profit == 0 && v.F.Money == area.Length, "Tagesbilanz nach Storno");  // ↳ Prüft „Tagesbilanz nach Storno“
    }  // ↳ Ende von LargeStroke
}  // ↳ Ende von LinearBuildTests
