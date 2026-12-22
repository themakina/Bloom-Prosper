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
        PathCorner();  // ↳ Den Richtungswechsel nach dem bisherigen geraden Anschluss prüfen.
        PathMerge();  // ↳ Abzweig und Kreuzung an einem gezeichneten Weg nur auf ausdrückliche Wahl (BP-015.01).
        Console.WriteLine("OK WEGKENNZEICHEN · gleicher Name auf zwei Wegen, Rücknahme auf Erde und Pflaster erhält nur den bestehenden Anschluss nach Laden");  // ↳ Meldet die geprüften Beläge erst nach beiden Durchläufen.
        FreeFence();  // ↳ Prüft die freie Linie und ihre tatsächliche Sperrwirkung.
        ExactPlacementChecks();  // ↳ Erfasst neu hinzukommende Katalogtypen und unterschrittene Abstände.
        FenceMoveChecks();  // ↳ Der Einzelbau darf eine frei gezeichnete Strebe weder ersetzen noch einzeln erzeugen.
        FenceShiftChecks();  // ↳ Prüft Gesamtumzug und Pfosten nach einem Teilabbau.
        Crossings();  // ↳ Ruft Crossings auf
        Boundaries();  // ↳ Ruft Boundaries auf
        Access();  // ↳ Ruft Access auf
        Receipts();  // ↳ Ruft Receipts auf
        LargeStroke();  // ↳ Ruft LargeStroke auf
        Console.WriteLine("OK Streckenbau · 276 Zellen, Kreuzungen, Budget, Flächenrecht, Zugänge, Schrittprüfung und einmalige Rücknahme");  // ↳ Gibt "OK Streckenbau · 276 Zellen,… aus
    }  // ↳ Ende von Run

    internal static void PathMerge(){  // ↳ Einmündung und Kreuzung an einer freien Geraden, auch im Kurzlauf --preisschutz.
        static CircularWalk Line(int ax,int az,int bx,int bz){  // ↳ Zentimeter wie beim Zeichnen, 1 m breit.
            var a=FinePoint.Split(ax,az);var b=FinePoint.Split(bx,bz);  // ↳ Feld und Lage im Feld getrennt halten.
            return new(a.Cell,b.Cell,0,1,false){Ends=new(a.Point,b.Point)};  // ↳ Eine Gerade ohne Punktfolge.
        }  // ↳ Ende der Testzeichnung.
        static decimal Paths(Valley farm)=>farm.S.Sites.Where(s=>s.Owner==0&&s.Kind=="path").Sum(s=>s.Price);  // ↳ Bestandswert aller eigenen Wegstücke.
        static (decimal cost,decimal area,decimal kept) Quote(CircularWalk line,Valley farm,bool paved,decimal rate,params Cell[] joints){  // ↳ Erwarteter Preis aus Wegfläche und Rest der gemeinsamen Felder.
            var shape=line.Layout();var own=shape.Tiles.Keys.Where(c=>!joints.Contains(c)).ToArray();  // ↳ Nur Felder ohne vorhandenes Wegstück bekommen einen neuen Standort.
            return (own.Sum(c=>shape.Price(c,paved))+joints.Sum(c=>Math.Max(0,rate-farm.At(c)!.Price)),  // ↳ Neue Strecke plus Rest bis zum ganzen Feld.
                own.Sum(c=>shape.Area(c))+joints.Sum(c=>Math.Max(0,1-farm.At(c)!.Arc!.Layout().Area(c))),  // ↳ Dieselbe Fläche wie in der Vorschau.
                joints.Sum(c=>Math.Max(0,farm.At(c)!.Price-rate)));  // ↳ Ein Rundungscent über dem ganzen Feld wird nicht zurückgezahlt und fehlt danach im Bestandswert.
        }  // ↳ Ende der Erwartung.
        decimal gravel=0,stone=0,blend=0;string size="";  // ↳ Werte für die Abschlusszeile.
        foreach(bool paved in new[]{false,true}){  // ↳ Kies und Pflaster mit ihrem eigenen Preis je Quadratmeter.
            var v=Valley.Create(17);decimal rate=paved?3:1;Cell joint=new(0,0);  // ↳ Das gemeinsame Feld liegt am Nullpunkt.
            var main=Line(-300,30,300,30);  // ↳ Sechs Meter quer durch zwei Feldreihen, beide nur teilweise belegt.
            Ok(v.BuildLine("path",[],pavers:paved,arc:main));v=Reload(v);  // ↳ Der vorhandene Weg kommt aus einem gespeicherten Hof.
            var old=v.At(joint)!;var before=ValleyStore.Encode(v);  // ↳ Das Teilstück im gemeinsamen Feld.
            Check(old.Arc==main&&old.Area<1&&v.F.Money==32-6*rate&&Paths(v)==6*rate,"Freie Gerade mit Teilfeld");  // ↳ Ausgangslage für den Abzweig.
            var branch=Line(50,350,50,60);  // ↳ Von Süden bis in die Mitte des vorhandenen Wegs.
            var plain=v.CheckLine("path",[],pavers:paved,arc:branch);  // ↳ Ohne ausdrückliche Wahl.
            Check(!plain.Ok&&plain.Message.Contains("Teilweise belegte Wegfläche")&&plain.Message.Contains("einmünden")&&!v.BuildLine("path",[],pavers:paved,arc:branch).Ok&&
                before.SequenceEqual(ValleyStore.Encode(v)),"Ohne Einmünden kein stiller Wechsel auf das ganze Feld · "+plain.Message);  // ↳ Der Bestand bleibt unverändert.
            var (cost,area,kept)=Quote(branch,v,paved,rate,joint);  // ↳ Erwartung aus den Flächen beider Wege.
            var quote=v.CheckLine("path",[],pavers:paved,arc:branch,merge:true);  // ↳ Die Vorschau der Einmündung.
            Check(quote.Ok&&quote.Message.Contains("Einmündung · 1 gemeinsames Feld ganz belegt")&&quote.Message.Contains($"{area:0.##} m² neu")&&quote.Message.Contains(Euro.Show(cost))&&
                cost>0&&cost<(decimal)branch.Layout().Length*rate+rate&&before.SequenceEqual(ValleyStore.Encode(v)),"Vorschau mit Anschlussstelle, Fläche und Mehrkosten · "+quote.Message);  // ↳ Reine Vorschau ohne Buchung.
            Check(v.CheckMerge("path",[],0,paved,branch,out var marked).Message==quote.Message&&marked.SequenceEqual([joint]),"Vorschau markiert genau das gemeinsame Feld");  // ↳ Dieselbe Meldung, dazu das Feld für die Markierung.
            var (mixed,_,spared)=Quote(branch,v,!paved,rate,joint);var other=v.CheckMerge("path",[],0,!paved,branch,out var keptFields);  // ↳ Anderer Belag: neue Strecke zu ihrem Satz, Rest des Felds zum Satz des vorhandenen Wegs.
            Check(v.CheckLine("path",[],pavers:!paved,arc:branch) is {Ok:false} refused&&refused.Message.Contains("anderem Belag")&&other.Ok&&other.Message.Contains(paved?"im vorhandenen Pflaster":"im vorhandenen Kies")&&other.Message.Contains(Euro.Show(mixed))&&
                keptFields.SequenceEqual([joint])&&before.SequenceEqual(ValleyStore.Encode(v)),"Einmündung mit anderem Belag · "+other.Message);  // ↳ Auch hier erst nach ausdrücklicher Wahl, die Vorschau bucht nichts.
            var mix=Reload(v);Ok(mix.BuildLine("path",[],pavers:!paved,arc:branch,merge:true));mix=Reload(mix);  // ↳ Auf einer Kopie des Hofs bauen und laden.
            Check(mix.At(joint) is {Arc:null} field&&field.Pavers==paved&&field.Id==old.Id&&mix.At(new(0,1))?.Pavers==!paved&&mix.F.Money==32-6*rate-mixed&&
                Paths(mix)==6*rate+mixed-spared,"Gemeinsames Feld behält den vorhandenen Belag");  // ↳ Ein Feld trägt genau einen Belag, Zahlung und Bestandswert stimmen.
            Ok(v.BuildLine("path",[],pavers:paved,arc:branch,merge:true));  // ↳ Die ausdrückliche Wahl baut und bezahlt.
            foreach(var farm in new[]{v,Reload(v)}){  // ↳ Im laufenden Spiel und nach dem Laden.
                var whole=farm.At(joint)!;  // ↳ Das gemeinsame Feld behält seine Kennung.
                Check(whole.Id==old.Id&&whole.Arc==null&&whole.Pavers==paved&&Math.Abs(whole.Area-1)<.0001&&whole.Price==rate&&farm.At(new(0,1))?.Arc==branch&&farm.At(new(1,0))?.Arc==main&&
                    farm.F.Money==32-6*rate-cost&&farm.F.Log.Expense["Hofausbau"]==6*rate+cost&&Paths(farm)==6*rate+cost-kept,"Gemeinsames Feld ganz belegt und einmal bezahlt");  // ↳ Bestandswert und Zahlungen stimmen überein.
            }  // ↳ Beide Stände geprüft.
            Ok(v.UndoLine());  // ↳ Die Rücknahme am selben Tag.
            Check(v.At(joint)==old&&v.At(new(0,1))==null&&v.F.Money==32-6*rate&&Paths(v)==6*rate,"Rücknahme stellt das Teilstück wieder her");  // ↳ Erstattet nur die Einmündung.
            var cross=Line(250,150,250,-150);  // ↳ Quer durch den Weg, zwei gemeinsame Felder.
            var (over,_,spare)=Quote(cross,v,paved,rate,new(2,0),new(2,-1));  // ↳ Beide gemeinsamen Felder werden ganz belegt.
            var through=v.CheckLine("path",[],pavers:paved,arc:cross,merge:true);  // ↳ Eine Kreuzung braucht dieselbe Wahl.
            Check(through.Ok&&through.Message.Contains("2 gemeinsame Felder")&&through.Message.Contains(Euro.Show(over))&&
                v.CheckMerge("path",[],0,paved,cross,out var both).Ok&&both.ToHashSet().SetEquals([new(2,0),new(2,-1)])&&
                v.CheckMerge("path",[],0,!paved,cross,out _).Message.Contains("2 gemeinsame Felder ganz belegt, im jeweils vorhandenen Belag"),"Kreuzung mit zwei gemeinsamen Feldern · "+through.Message);  // ↳ Strecke und Rest beider Felder, beide markiert, bei anderem Belag jeweils im vorhandenen.
            Ok(v.BuildLine("path",[],pavers:paved,arc:cross,merge:true));var crossed=Reload(v);  // ↳ Die Kreuzung nach dem Laden lesen.
            Check(crossed.At(new(2,0))?.Arc==null&&crossed.At(new(2,-1))?.Arc==null&&crossed.F.Money==32-6*rate-over&&Paths(crossed)==6*rate+over-spare,"Kreuzung nach Laden");  // ↳ Beide Felder ganz belegt.
            if(paved){stone=cost;blend=mixed;}else{gravel=cost;size=$"{area:0.##} m²";}  // ↳ Merkt sich die Preise der Einmündung, dazu den Kiesabzweig am Pflasterweg.
        }  // ↳ Kies und Pflaster geprüft.
        var farm2=Valley.Create(17);var (from,to)=(FinePoint.Split(-300,30),FinePoint.Split(300,30));  // ↳ Ein Kreisbogen mit denselben Enden wie die Gerade.
        var bow=new CircularWalk(from.Cell,to.Cell,6,1,false){Ends=new(from.Point,to.Point)};  // ↳ 6 m Radius, 1 m breit.
        Ok(farm2.BuildLine("path",[],arc:bow));farm2=Reload(farm2);  // ↳ Der Bogen kommt aus einem gespeicherten Hof.
        var cut=Line(50,350,50,-250);  // ↳ Eine Gerade quer durch den Bogen.
        var crossing=cut.Layout().Tiles.Keys.Where(c=>farm2.At(c)?.Arc==bow).ToArray();  // ↳ Felder, in denen beide Wege liegen.
        Check(crossing.Length>0&&!farm2.CheckLine("path",[],arc:cut).Ok&&farm2.CheckMerge("path",[],0,false,cut,out var bowFields).Ok&&bowFields.ToHashSet().SetEquals(crossing),"Kreisbogen ohne Einmünden gesperrt");  // ↳ Auch am Bogen keine stille Kreuzung, die Vorschau markiert jedes gemeinsame Feld.
        var (bend,_,rest)=Quote(cut,farm2,false,1,crossing);decimal ahead=farm2.F.Money;  // ↳ Erwartung aus beiden Wegflächen.
        var arcQuote=farm2.CheckLine("path",[],arc:cut,merge:true);  // ↳ Vorschau der Kreuzung am Bogen.
        Check(arcQuote.Ok&&arcQuote.Message.Contains(Euro.Show(bend)),"Kreuzung mit einem Kreisbogen · "+arcQuote.Message);  // ↳ Preis wie berechnet.
        Ok(farm2.BuildLine("path",[],arc:cut,merge:true));var bent=Reload(farm2);  // ↳ Die Kreuzung nach dem Laden lesen.
        Check(crossing.All(c=>bent.At(c)?.Arc==null)&&bent.At(cut.Layout().Tiles.Keys.First(c=>!crossing.Contains(c)))?.Arc==cut&&bent.F.Money==ahead-bend&&
            bent.S.Sites.Where(s=>s.Owner==0&&s.Kind=="path").Sum(s=>s.Price)==32-bent.F.Money-rest,"Kreisbogen nach Laden mit ganz belegten Kreuzungsfeldern");  // ↳ Bestandswert und Zahlungen stimmen bis auf nicht erstattete Rundungscents überein.
        Console.WriteLine($"OK WEGEINMÜNDUNG · Abzweig und Kreuzung an einer freien Geraden nur mit Einmünden · {size} für Kies {Euro.Show(gravel)}, Pflaster {Euro.Show(stone)}, gemeinsames Feld ganz belegt und in der Vorschau markiert · Kreisbogen mit {(crossing.Length==1?"1 gemeinsamen Feld":$"{crossing.Length} gemeinsamen Feldern")} für {Euro.Show(bend)} gekreuzt, {Euro.Show(rest)} Rundungsrest ohne Rückzahlung · Kiesabzweig am Pflasterweg {Euro.Show(blend)} im vorhandenen Pflaster · Laden und Rücknahme");  // ↳ Nachweis der Einmündung.
    }  // ↳ Ende der Einmündungsprobe.

    internal static void PathCorner(){  // ↳ Dieselbe Preiskontrolle im Kurzlauf und einmal im gesamten Streckentest verwenden.
        static CircularWalk Path(params Cell[] cm){  // ↳ Wie beim Zeichnen alle Koordinaten in Zentimetern übergeben.
            var a=FinePoint.Split(cm[0].X,cm[0].Z);var b=FinePoint.Split(cm[^1].X,cm[^1].Z);  // ↳ Negative Meter und Lage im Feld getrennt halten.
            return new(a.Cell,b.Cell,0,1,false){Ends=new(a.Point,b.Point),Ink=cm.Length>2?new(cm):null};  // ↳ Zwei Punkte bilden hier eine Gerade.
        }  // ↳ Ende der Testzeichnung.
        foreach(bool paved in new[]{false,true}){  // ↳ Auch bei umgekehrter Zeichenrichtung und Pflaster dieselbe Ecke erhalten.
            var v=Valley.Create(17);decimal rate=paved?3:1;Cell c=new(-2,0);  // ↳ Anschluss in der Mitte des negativen Meterfelds.
            var first=Path(new(-350,50),new(-150,50));  // ↳ Die erste Gerade kostet zwei Quadratmeter.
            var next=paved?Path(new(-150,250),new(-150,50)):Path(new(-150,50),new(-150,250));  // ↳ Vom alten Ende aus oder darauf zu zeichnen.
            Ok(v.BuildLine("path",[],pavers:paved,arc:first));v=Reload(v);  // ↳ Den ersten Kauf wie einen alten Bestand behandeln.
            var old=v.At(c)!;int nextId=v.F.Next;var before=ValleyStore.Encode(v);  // ↳ Die Ecke gehört genau einem Wegstück.
            var proposal=v.CheckLine("path",[],pavers:paved,arc:next);Ok(proposal);  // ↳ Den neuen Abschnitt vor der Zahlung prüfen.
            Check(proposal.Message.Contains("Anschluss")&&proposal.Message.Contains(Euro.Show(rate*2))&&before.SequenceEqual(ValleyStore.Encode(v)),"Verbindliche Fläche erst nach Kauf");  // ↳ Reine Vorschau und Preis.
            Ok(v.BuildLine("path",[],pavers:paved,arc:next));  // ↳ Beide Halbfelder am Eck zusammenführen.
            var saved=Reload(v);var joined=saved.At(c)!;  // ↳ Die neu geschnittene Geometrie muss speicherbar sein.
            Check(joined.Id==old.Id&&joined.Arc?.Ink?.Points.Length==3&&Math.Abs(joined.Area-1)<.0001&&saved.F.Next==nextId+2,"Eine volle Anschlussfläche und zwei neue Standorte");  // ↳ Kein Loch und keine doppelte Ecke.
            Check(saved.F.Money==32-4*rate&&saved.S.Sites.Where(s=>s.Owner==0&&s.Kind=="path").Sum(s=>s.Price)==4*rate,"Bestand und Zahlung für vier Meter");  // ↳ Rückbauwert und tatsächlich abgezogene Beträge müssen zusammenpassen.
            var built=ValleyStore.Encode(saved);  // ↳ Denselben zweiten Schenkel erneut zeichnen.
            Check(!saved.BuildLine("path",[],pavers:paved,arc:next).Ok&&built.SequenceEqual(ValleyStore.Encode(saved)),"Kein Doppelkauf nach Laden");  // ↳ Die Wiederholung verändert auch die Kennungen nicht.
            var more=Path(new(-150,250),new(-150,350),new(50,350));  // ↳ Ein Folgestück beginnt in gleicher Richtung und biegt danach ab.
            Ok(saved.BuildLine("path",[],pavers:paved,arc:more));saved=Reload(saved);  // ↳ Eine Punktlinie führt die freie Gerade weiter.
            Check(saved.F.Money==32-7*rate&&saved.At(new(-2,2))?.Arc?.Ink!=null,"Punktlinie ohne verlorenen Anschluss");  // ↳ Drei neue Quadratmeter gehören zum weiteren Ausbau.
            Ok(v.UndoLine());Check(v.At(c)==old&&v.F.Money==32-2*rate&&v.F.Next==nextId+2,"Rücknahme stellt die Gerade wieder her, Kennungen bleiben verbraucht");  // ↳ Nur die letzte Erweiterung zurücknehmen.
            var skew=Path(new(-150,50),new(-149,250));  // ↳ Die diagonale Abweichung würde auch außerhalb der Mitte neu schneiden.
            Check(!v.BuildLine("path",[],pavers:paved,arc:skew).Ok&&v.F.Money==32-2*rate,"Keine ungeprüfte Gehrung");  // ↳ Kein heimlicher Wechsel auf ein gröberes Raster.
        }  // ↳ Beide Beläge sind geprüft.
        Console.WriteLine("OK WEGECKE · Kies und Pflaster, beide Zugrichtungen, vier bezahlte Meter, Punktlinie, Laden und Rücknahme");  // ↳ Nachweis zur gemeinsamen Ecke.
    }  // ↳ Ende der Anschlussprobe.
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

    static void ExactPlacementChecks(){  // ↳ Prüft die freien Bauarten an beiden Zentimetergrenzen sowie am Rand einer Leuchte.
        static void Accept(Result r,string where)=>Check(r.Ok,where+" · "+r.Message);  // ↳ Gibt bei einem Sperrgrund den echten Text aus.
        static Valley Load(Valley v)=>ValleyStore.Decode(ValleyStore.Encode(v));  // ↳ Lädt über denselben Speicherweg wie im Spiel.
        static void Finish(Valley v){  // ↳ Wartet auf echte Wege und Arbeit.
            for(int i=0;i<3000&&v.Busy;i++)v.Advance(1d/Valley.ClockRate);  // ↳ Verhindert Endlosschleifen bei fehlendem Zugang.
            Check(!v.Busy,"Auftrag nicht abgeschlossen");  // ↳ Die Prüfung verlangt ein abgeschlossenes Ergebnis.
        }  // ↳ Ende des Wartens.
        static (Cell cell,FinePoint point) Split(int x,int z){  // ↳ Prüft die Anker auch westlich und nördlich der Null.
            var (a,b)=FinePoint.Split(x,z);  // ↳ Nutzt dieselbe Umwandlung wie die Bauvorschau.
            Check(b.X is >=0 and <100&&b.Z is >=0 and <100&&a.X*100+b.X==x&&a.Z*100+b.Z==z,$"Anker {x}/{z}");  // ↳ Ganzzahlige Rückrechnung ohne Rundung.
            return (a,b);  // ↳ Nur die eindeutig bestimmte Darstellung weiterverwenden.
        }  // ↳ Ende der Rasterprüfung.
        static Site Draft(string kind,int x,int z,int angle,string pot){  // ↳ Entwirft das Objekt mit Mittelpunkt in Zentimetern.
            var (a,b)=Split(x,z);  // ↳ Trennt Lage und Zellversatz.
            return new Site(0,kind,a,angle/90,0){Pivot=b,Skew=angle%90,Display=kind=="pot"?pot:null};  // ↳ Bereitet den tatsächlichen Bauauftrag vor.
        }  // ↳ Ende des Entwurfs.
        static void Refuse(Valley v,Site site,string where){  // ↳ Prüft die Sperre einschließlich Eigentum, Geld und Bestand.
            var before=ValleyStore.Encode(v);var revision=v.Revision;  // ↳ Sichert alle gespeicherten Werte.
            var q=v.Survey(site,0,true,true,out _);  // ↳ Prüft mitsamt Zugang.
            Check(!q.Ok&&q.Message.Contains("Überschneidung")&&before.SequenceEqual(ValleyStore.Encode(v)),where+" Vorschau · "+q.Message);  // ↳ Verlangt die tatsächliche Kollision.
            var r=v.BuildSite(site);  // ↳ Versucht den gleichen Auftrag.
            Check(!r.Ok&&r.Message==q.Message&&revision==v.Revision&&before.SequenceEqual(ValleyStore.Encode(v)),where+" Ablehnung · "+r.Message);  // ↳ Keine versteckte Buchung.
        }  // ↳ Ende der Fehlprobe.
        static void Place(Valley v,Site design,int x,int z,int angle,decimal cost){  // ↳ Vergleicht Kosten, Lage und Drehung mit dem vorgegebenen Ziel.
            var where=$"{design.Kind} {x}/{z} cm {angle}°";  // ↳ Eindeutiger Fehlerort.
            int id=v.F.Next,revision=v.Revision;decimal cash=v.F.Money,spent=v.F.Log.Cost;  // ↳ Merkt den Zustand vor jeder Vorschau.
            var before=ValleyStore.Encode(v);  // ↳ Auch Aufträge und Vorräte gehören zur Gegenprobe.
            Accept(v.Survey(design,0,true,true,out _),where+" Vorschau");  // ↳ Derselbe Platz muss im Bauwerkzeug zulässig sein.
            Check(v.BuildCost(design,0)==cost&&v.Revision==revision&&before.SequenceEqual(ValleyStore.Encode(v)),where+" Vorschauwert oder Änderung");  // ↳ Die Vorschau zahlt nichts.
            Accept(v.BuildSite(design),where+" Bau");  // ↳ Bestätigt einmal.
            if(design.Kind=="apple"){  // ↳ Der Baum wird erst beim Pflanzen abgerechnet.
                Check(v.Busy&&v.By(id)==null&&v.F.Money==cash&&v.F.Log.Cost==spent,where+" Vormerkung");  // ↳ Der Auftrag allein darf noch nicht zahlen.
                v=Load(v);Finish(v);  // ↳ Prüft auch die Koordinaten im gespeicherten Auftrag.
            }  // ↳ Ende des Pflanzauftrags.
            void Verify(Valley farm){  // ↳ Dieselben Sollwerte unmittelbar und nach Laden.
                var s=farm.By(id);  // ↳ Prüft das neu entstandene Objekt über die Standortkennung.
                Check(s!=null&&s.Kind==design.Kind&&s.At==design.At&&s.Pivot==design.Pivot&&s.Degrees==angle&&s.Display==design.Display&&  // ↳ Prüft die gespeicherte Ankerlage.
                    Math.Abs(s.X*100-x)<1e-8&&Math.Abs(s.Z*100-z)<1e-8&&s.Price==cost,where+" Lage oder Preis");  // ↳ Die physischen Koordinaten müssen exakt passen.
                Check(farm.F.Money==cash-cost&&farm.F.Log.Cost==spent+cost&&farm.F.Next==id+1,where+" Kasse oder Standortzahl");  // ↳ Genau eine Buchung und ein Standort.
                if(design.Display is {} key)Check(farm.InStore(key)==0,where+" Kübel nicht entnommen");  // ↳ Ein bezahlter Kübel ist nur einmal verfügbar.
                if(design.Kind=="apple")Check(farm.Fruit(id)!=null,where+" Baum fehlt");  // ↳ Auch der fachliche Obstbaum muss vorhanden sein.
            }  // ↳ Ende des Sollvergleichs.
            Verify(v);Verify(Load(v));  // ↳ Prüft beide Zeitpunkte.
        }  // ↳ Ende der Bauprobe.

        var kinds=new (string kind,int width,decimal price)[]{  // ↳ Unabhängige Breiten in Metern und feste Baupreise in Euro.
            ("stand",3,68m),("shed",4,85m),("pump",2,110m),("glass",5,138m),  // ↳ Versorgung und Anbau.
            ("coop",6,96m),("kitchen",5,124m),("pond",5,82.50m),("terrace",4,48m),  // ↳ Weitere frei drehbare Bauten.
            ("lamp",1,14m),("apple",1,24m),("pot",1,0m)  // ↳ Der Kübel wurde vor dem Aufstellen bereits bezahlt.
        };  // ↳ Ende der Sollwerte.
        Check(Spec.Buildable.Order().SequenceEqual(kinds.Select(k=>k.kind).Where(k=>k!="pot").Concat(new[]{"path","fence"}).Order()),"Baukatalog geändert");  // ↳ Keine unbemerkte Lücke im Katalog.
        var world=Valley.Create(263);world.F.Money=500;  // ↳ Ein festes Baubudget für die isolierten Versuche.
        var start=ValleyStore.Encode(world);  // ↳ Jeder Durchgang startet unabhängig.
        var pot=Valley.Pots.Keys.Order(StringComparer.Ordinal).First();  // ↳ Wählt eine tatsächlich angebotene Pflanze.
        Accept(world.Checkout(world.QuoteBasket(new[]{new BasketLine(pot,1)})),"Kübel kaufen");  // ↳ Ein echter Einkauf vor der Aufstellprobe.
        Accept(world.CollectGoods(),"Kübel holen");Finish(world);  // ↳ Verlangt die Abholung am Haus.
        Check(world.InStore(pot)==1,"Kübel fehlt im Lager");var stocked=ValleyStore.Encode(world);  // ↳ Hält den bereits bezahlten Ausgangsbestand fest.
        var places=new[]{(-1,399,1),(0,400,37),(1,401,89),(399,-1,137),(400,0,224),(401,1,359)};  // ↳ Beide Achsen beidseits der Null und der Viermetergrenze.
        foreach(var (kind,width,price) in kinds){  // ↳ Für jeden Typ die gleichen sechs Zielpunkte.
            Valley Fresh()=>ValleyStore.Decode(kind=="pot"?stocked:start);  // ↳ So können sich Versuche nicht gegenseitig sperren.
            bool free=kind is not ("apple" or "pot" or "lamp");  // ↳ Nur für die acht frei drehbaren Typen beliebige Winkel verlangen.
            Check(Site.FreePosition(kind)&&Site.Rotatable(kind)==free,kind+" Drehbarkeit");  // ↳ Kontrolliert die Freigabe getrennt vom Bau.
            foreach(var (x,z,a) in places){  // ↳ Keine Suche nach einem zufällig zulässigen Ersatzplatz.
                int angle=free?a:kind=="apple"?0:a/90*90;  // ↳ Kleine Ausstattung bleibt bei Vierteldrehungen.
                Place(Fresh(),Draft(kind,x,z,angle,pot),x,z,angle,price);  // ↳ Vorschau, Bau und Laden.
            }  // ↳ Ende der Koordinatenproben.
            var v=Fresh();  // ↳ Eigene Gegenprobe auf dem Landhaus.
            Refuse(v,Draft(kind,(int)(100*v.Home.X),(int)(100*v.Home.Z),free?37:0,pot),kind+" am Haus");  // ↳ Der Mittelpunkt liegt mitten im bestehenden Gebäude.
            Accept(v.BuildSite(Draft("lamp",637,433,0,pot)),kind+" Hindernis");  // ↳ Die Westkante der Leuchte liegt bei 587 cm.
            int edge=587-width*50;  // ↳ Die Ostkante des Bauvorhabens soll genau dort enden.
            Refuse(v,Draft(kind,edge+1,433,0,pot),kind+" 1 cm Überlappung");  // ↳ Ein Zentimeter genügt für die Sperre.
            Place(v,Draft(kind,edge,433,0,pot),edge,433,0,price);  // ↳ Gemeinsame Kante in derselben Meterzelle bleibt nutzbar.
            Proven.Mark(ContentProof.Build,BloomContent.SpecCard(kind));  // ↳ Bau, Preis, Lage und Laden dieses Typs sind durchgespielt.
        }  // ↳ Ende der Einzelobjekte.

        static CircularWalk Line(int x,int z,int dx,int dz){  // ↳ Für Weg und Zaun zählen die beiden freien Endpunkte.
            var a=Split(x,z);var b=Split(x+dx,z+dz);  // ↳ Beide Punkte dürfen Rastergrenzen überschreiten.
            return new CircularWalk(a.cell,b.cell,0,1,false){Ends=new PathEnds(a.point,b.point)};  // ↳ Gerade von einem Meter Breite.
        }  // ↳ Ende des Linienentwurfs.
        foreach(var (kind,paved,rate) in new[]{("path",false,1m),("path",true,3m),("fence",false,2m)}){  // ↳ Zwei Beläge und der eigenständige Streckenpreis des Zauns.
            var home=world.Home;var conflict=Line((int)(home.X*100)-100,(int)(home.Z*100),200,0);  // ↳ Beide Enden im Landhaus.
            var blocked=ValleyStore.Decode(start);var saved=ValleyStore.Encode(blocked);var reason=blocked.CheckLine(kind,Array.Empty<Cell>(),0,paved,conflict);  // ↳ Prüft die ganze Linie.
            Check(!reason.Ok&&reason.Message.Contains(home.Spec.Name)&&saved.SequenceEqual(ValleyStore.Encode(blocked)),kind+" Haus · "+reason.Message);  // ↳ Der konkrete Baukörper muss sperren.
            var reject=blocked.BuildLine(kind,Array.Empty<Cell>(),0,paved,conflict);  // ↳ Auch die Bestätigung muss den Konflikt erkennen.
            Check(!reject.Ok&&reason.Message==reject.Message&&saved.SequenceEqual(ValleyStore.Encode(blocked)),kind+" Teilbuchung am Haus");  // ↳ Ohne Belastung oder Teilstrecken.
            foreach(var (x,z,dx,dz,m) in new[]{(-101,399,200,0,2),(401,-100,0,200,2),(-137,-119,300,400,5)}){  // ↳ Zwei Achsen und ein rechtwinkliges 3-4-5-Dreieck.
                var v=ValleyStore.Decode(start);var bytes=ValleyStore.Encode(v);int id=v.F.Next;decimal cash=v.F.Money,spent=v.F.Log.Cost;  // ↳ Eine neue Ausgangslage je Verlauf.
                var line=Line(x,z,dx,dz);string where=$"{kind} Pflaster={paved} ab {x}/{z}";  // ↳ Unveränderte Sollgeometrie.
                Accept(v.CheckLine(kind,Array.Empty<Cell>(),0,paved,line),where+" Vorschau");  // ↳ Prüft vor dem Bau.
                Check(bytes.SequenceEqual(ValleyStore.Encode(v)),where+" Vorschau verändert Hof");  // ↳ Keine vorzeitige Buchung.
                Accept(v.BuildLine(kind,Array.Empty<Cell>(),0,paved,line),where+" Bau");  // ↳ Bucht genau einmal.
                foreach(var farm in new[]{v,Load(v)}){  // ↳ Vergleicht die Teilstücke auch nach Laden.
                    var parts=farm.S.Sites.Where(s=>s.Id>=id).ToArray();  // ↳ Keine fremden Straßen oder Zäune mitzählen.
                    Check(parts.Length>0&&parts.All(s=>s.Kind==kind&&s.Pavers==paved&&(kind=="path"?s.Arc:s.Fence)==line),where+" Verlauf");  // ↳ Alle Teile bewahren die exakten Endpunkte.
                    Check(parts.Sum(s=>s.Price)==rate*m&&farm.F.Money==cash-rate*m&&farm.F.Log.Cost==spent+rate*m,where+" Abrechnung");  // ↳ Abrechnung anhand der Länge statt der Rasterzellen.
                }  // ↳ Ende der Belegprüfung.
            }  // ↳ Ende der drei Verläufe.
            Proven.Mark(ContentProof.Build,BloomContent.SpecCard(kind));  // ↳ Weg oder Zaun mit Streckenpreis und Laden durchgespielt.
        }  // ↳ Ende der Linienbauprobe.
        Console.WriteLine($"OK STELLPLÄTZE · {kinds.Length} Objekttypen mit je {places.Length} Lagen, Haus, 1 cm Überschneidung, Kantenkontakt und neun Strecken mit Preis und Laden");  // ↳ Erst nach den echten Buchungen melden.
        Console.WriteLine($"OK TESTNACHWEIS BAUTEN · {Proven.Settle(ContentProof.Build)} Katalogkarten mit Bau, Preis, Lage und Laden");  // ↳ Vergleicht Nachweis und Durchlauf je Bautyp.
    }  // ↳ Ende der gemeinsamen Probe.

    static void FenceMoveChecks(){  // ↳ Ein bezahltes Teilstück mit Bruchteilpreis würde beim Versetzen zum ganzen Rasterfeld.
        var v=Valley.Create(17);  // ↳ Dieselbe ebene Testwiese wie bei der freien Zaunlinie.
        var line=new CircularWalk(new(0,1),new(2,1),0,1,false){Ends=new(new(20,0),new(80,0))};  // ↳ Der Zaun sperrt nur die Kante zwischen zwei Zellreihen.
        Ok(v.BuildLine("fence",[],arc:line));  // ↳ Drei Meterstücke zusammen für sechs Euro.
        var piece=v.S.Sites.Single(s=>s.Fence==line&&s.At==line.Start);  // ↳ Dem ersten Abschnitt gehören nur achtzig Zentimeter.
        Check(piece.Price<2m&&v.F.Money==26&&v.CanUndoLine,"Zaun mit anteiligem Wert und Rücknahme");  // ↳ Die Umwandlung würde den Preis ändern.
        var target=new Site(0,"fence",new(3,1),0,0);  // ↳ Der Einzelentwurf enthält keine freie Spur.
        Ok(v.CheckSite(target));  // ↳ Das Rasterfeld selbst muss frei sein.
        void RejectMove(Valley farm,bool undo){  // ↳ Dieselben Versuche vor und nach dem Speichern durchführen.
            var bytes=ValleyStore.Encode(farm);var map=farm.Map;int revision=farm.Revision;  // ↳ Einschließlich aller Preise, Kennungen und Aufträge vergleichen.
            var preview=farm.CheckSite(target,piece.Id);var apply=farm.BuildSite(target,piece.Id);  // ↳ Vorschau und Bestätigung getrennt aufrufen.
            Check(!preview.Ok&&!apply.Ok&&preview.Message==apply.Message&&preview.Message.Contains(undo?"zurücknehmen":"kostenpflichtig"),"Ausweg für genau diese Zaunlinie");  // ↳ Nur ein noch gültiger Beleg darf die Rücknahme anbieten.
            Check(!farm.Build("fence",target.At,moving:piece.Id).Ok&&farm.By(piece.Id)==piece,"Einzelauftrag behält freie Zaunform");  // ↳ Auch den direkten Bauweg mit alter Kennung prüfen.
            Check(farm.CanUndoLine==undo&&farm.Revision==revision&&farm.Map==map&&!farm.Map.Edge(new(1,0),new(1,1))&&bytes.SequenceEqual(ValleyStore.Encode(farm)),"Sperre erhält Zaunkante, Buchungen und Beleg");  // ↳ Die Gehkarte darf sich durch den Versuch nicht ändern.
        }  // ↳ Auch ein fehlender Rücknahmebeleg darf die Umwandlung nicht erlauben.
        RejectMove(v,true);RejectMove(Reload(v),false);  // ↳ Der geladene Hof hat seine Geometrie und keine flüchtige Rücknahme.
        Ok(v.UndoLine());Check(v.F.Money==32&&!v.UndoLine().Ok,"Freien Zaun einmal zurücknehmen");  // ↳ Der abgewiesene Umbau lässt die korrekte Erstattung zu.
        var draft=piece with{Id=0};  // ↳ Ein Teil der alten Linie darf nicht isoliert wieder eingebaut werden.
        Check(!v.CheckSite(draft).Ok&&!v.BuildSite(draft).Ok&&v.F.Money==32,"Kein Einzelkauf zum anteiligen Preis");  // ↳ Preisermittlung und Prüfung bleiben beim Linienbau.
        int id=v.F.Next;Ok(v.Build("fence",new(1,1)));  // ↳ Ein reguläres Rasterstück bleibt beweglich.
        Check(!v.BuildSite(draft,id).Ok,"Keine freie Teilstrebe im Rasterumbau");  // ↳ Auch die umgekehrte Umwandlung abweisen.
        Ok(v.BuildSite(target,id));  // ↳ Ein echter Rasterzaun darf weiterhin auf dasselbe Zielfeld ziehen.
        Check(Reload(v).By(id) is {Fence:null} placed&&placed.At==target.At&&v.F.Money==30,"Rasterzaun ohne Aufpreis versetzt");  // ↳ Identität und ursprünglicher Preis bleiben erhalten.
        Console.WriteLine("OK ZAUNFORM · freie Strebe, Gehweg und anteiliger Preis geschützt, Rücknahme, Laden und Rasterumzug");  // ↳ Meldet nur die tatsächlich durchlaufenen Fälle.
    }  // ↳ Ende der Gegenprobe zum Einzelbau.

    static void FenceShiftChecks(){  // ↳ Zwei Varianten teilen sich den gleichen Zuschnitt und die gleiche Feldgrenze.
        var line=new CircularWalk(new(0,1),new(2,1),0,1,false){Ends=new(new(20,0),new(80,0))};  // ↳ Drei Teilstücke, vier Pfosten.
        foreach(bool gap in new[]{false,true}){  // ↳ Auch ein fehlendes Mittelstück verändert den Restwert beim Umzug nicht.
            var v=Valley.Create(17);Ok(v.BuildLine("fence",[],arc:line));  // ↳ Der einzige Kauf in dieser Probe.
            var first=v.S.Sites.First(s=>s.Fence==line);var middle=v.S.Sites.Single(s=>s.Fence==line&&s.At.X==1);  // ↳ Eine äußere Strebe als Griff wählen.
            Cell shift=new(-20,100);var bytes=ValleyStore.Encode(v);  // ↳ Ein Endpfosten ragt nachher ins Nachbarfeld.
            Ok(v.CheckFenceShift(first,shift,out var shown));  // ↳ Vor dem Teilabbau sind alle Streben sichtbar.
            Check(v.CanUndoLine&&ValleyStore.Encode(v).SequenceEqual(bytes),"Keine Änderung in der Vorschau");  // ↳ Der ursprüngliche Auftrag bleibt erstattbar.
            if(gap){  // ↳ Zwischen Vorschau und Bestätigung nur das mittlere Stück entfernen.
                Ok(v.Dismantle(middle.Id));Check(!v.MoveFence(first,shift,shown).Ok,"Alte Vorschau nach Teilabbau");  // ↳ Die alte Linie darf nicht wiederhergestellt werden.
            }  // ↳ Ende der Variante mit Lücke.
            v=Reload(v);first=v.By(first.Id)!;  // ↳ Laufzeitbeleg und Objektreferenzen müssen entbehrlich sein.
            var from=v.S.Sites.Where(s=>s.Fence==line).ToArray();var money=v.F.Money;int next=v.F.Next;  // ↳ Vergleich bezieht sich nur auf vorhandene Stücke.
            bytes=ValleyStore.Encode(v);var oldMap=v.Map;  // ↳ Ein ungültiges Ziel darf keine Wegesperre ändern.
            var door=v.Home.Door;Cell across=new(door.X*100-100,door.Z*100-50);  // ↳ Lege die erste Strebe auf den Hauseingang.
            foreach(var target in new[]{across,new Cell(int.MaxValue,10),new Cell(3300,2000),default}){  // ↳ Tür, ungültige Koordinate, fremde Fläche und Nullbewegung.
                Check(!v.CheckFenceShift(first,target,out var blocked).Ok&&!v.MoveFence(first,target,blocked).Ok,"Ungültiger Umzug "+target);  // ↳ Prüfe Vorschau und Wirkweg.
            }  // ↳ Ende der ungültigen Ziele.
            Check(v.Map==oldMap&&bytes.SequenceEqual(ValleyStore.Encode(v)),"Keine Teiländerung am schlechten Ziel");  // ↳ Sperren lassen den Hof unangetastet.
            Ok(v.CheckFenceShift(first,shift,out var moved));Ok(v.MoveFence(first,shift,moved));  // ↳ Freigabe an der neuen Kante.
            Check(!v.MoveFence(first,shift,moved).Ok&&!v.UndoLine().Ok,"Weder doppelte Verschiebung noch Erstattung");  // ↳ Der alte Griff ist erledigt.
            v=Reload(v);var now=v.S.Sites.Where(s=>s.Fence!=null).ToArray();  // ↳ Der neue Zuschnitt muss nach dem Laden vollständig sein.
            Check(now.SequenceEqual(moved)&&v.F.Next==next&&v.F.Money==money&&v.F.Log.Cost==6,"Umzug ohne Buchung");  // ↳ Weder Neukauf noch neue Nummern.
            Check(from.SelectMany(s=>s.Cells()).Distinct().Count()!=now.SelectMany(s=>s.Cells()).Distinct().Count(),"Veränderte Feldzahl");  // ↳ Tatsächlich über eine Zellgrenze versetzt.
            foreach(var piece in from){  // ↳ Preise und alle Teilgeometrien vergleichen.
                var old=FenceTrace.For(line)[piece.At];var current=v.By(piece.Id)!;var part=FenceTrace.For(current.Fence!)[current.At];  // ↳ Dieselbe ID bezeichnet dieselbe Strebe.
                var d=new System.Numerics.Vector2(-.2f,1);  // ↳ Entspricht dem angeforderten Versatz in Metern.
                Check(current.Price==piece.Price&&old.Spans.Select(r=>(r.A+d,r.B+d)).SequenceEqual(part.Spans)&&old.Posts.Select(p=>p+d).SequenceEqual(part.Posts),"Gleiche Streben und Pfosten");  // ↳ Keine Neuberechnung von Länge, Pfostenposition oder Anteilen.
            }  // ↳ Ende des Geometrievergleichs.
            foreach(int x in new[]{0,1,2}){  // ↳ Alte Kante frei, neue Streben nur an den erhaltenen Stellen.
                Cell a=new(x,0),b=new(x,1),c=new(x,2);bool open=gap&&x==1;  // ↳ Ein fehlendes Stück ist von beiden Seiten nutzbar.
                Check(v.Map.Edge(a,b)&&v.Map.Edge(b,a)&&v.Map.Edge(b,c)==open&&v.Map.Edge(c,b)==open,"Durchgang "+x+" mit Lücke "+gap);  // ↳ Keine einseitigen Sperren.
            }  // ↳ Ende der Wegeprobe.
            Check(!v.CheckLine("path",[],arc:now[0].Fence).Ok&&!v.CheckLine("fence",[],arc:now[0].Fence).Ok,"Keine verschobene Kaufvorlage");  // ↳ Die Verschiebung ist nur für bestehende Linien zulässig.
            var altered=Reload(v);int slot=altered.S.Sites.FindIndex(s=>s.Id==first.Id);  // ↳ Eine abweichende Lage der ersten Strebe isoliert prüfen.
            altered.S.Sites[slot]=from[0];  // ↳ Das Stück ist einzeln zulässig, aber von den übrigen Teilen getrennt.
            bool rejected=false;try{ValleyStore.Encode(altered);}catch(InvalidDataException){rejected=true;}  // ↳ Dieselben Bestandsregeln gelten beim Speichern und Laden.
            Check(rejected,"Einzelne zurückversetzte Strebe im gemeinsamen Auftrag abgewiesen");  // ↳ Das Entfernen eines Stücks bleibt erlaubt.
            Ok(v.CheckFenceShift(now[0],new(20,-100),out var back));Ok(v.MoveFence(now[0],new(20,-100),back));  // ↳ Rückweg ohne Rundungsfehler.
            Check(Reload(v).S.Sites.Where(s=>s.Fence!=null).SequenceEqual(from),"Ursprüngliche Form und Werte");  // ↳ Auch die alte Speicherform ist wiederhergestellt.
        }  // ↳ Ende der parallelen Varianten.
        Console.WriteLine("OK ZAUNUMZUG · andere Feldzahl, Pfosten und Anteile erhalten, Lücke beidseitig, Eingang, Rückweg und Laden ohne Kauf");  // ↳ Erst nach beiden Durchläufen ausgeben.
    }  // ↳ Ende von FenceShiftChecks.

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
