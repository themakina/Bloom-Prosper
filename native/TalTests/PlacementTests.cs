using Tal;  // ↳ Prüft die frei gesetzten Grundrisse mit der normalen Spielsimulation.

static class PlacementTests  // ↳ Hält die Grenzfälle von Kollision, Zugang und Laden zusammen.
{  // ↳ Beginn der unabhängigen Bauproben.
    static void Check(bool ok,string detail){  // ↳ Meldet die genaue Ursache eines fehlgeschlagenen Schritts.
        if(!ok)throw new InvalidOperationException("Freies Bauen · "+detail);  // ↳ Die erste Abweichung bricht den Prüflauf ab.
    }  // ↳ Ende der Ergebnisprüfung.
    static Site Stand(int x,int z){  // ↳ Erstellt einen 3 × 2 m großen Hofstand mit Zentimeterkoordinaten.
        var (at,pivot)=FinePoint.Split(x,z);  // ↳ Verwendet dieselbe Aufteilung wie der Mausklick.
        return new Site(0,"stand",at,0,0){Pivot=pivot};  // ↳ Lässt die laufende Nummer vom Hof vergeben.
    }  // ↳ Ende der Testvorbereitung.
    static void QuadraticPath(){  // ↳ Prüft die freie Kurve vom Zentimeterpunkt bis zur einmaligen Erstattung.
        Cell start=new(-2,1),end=new(4,1),control=new(1,-2);  // ↳ Beide Enden liegen auf gleicher Höhe, der Bogen weist nach Norden.
        var ends=new PathEnds(new(25,75),new(25,75));  // ↳ Lässt die Endpunkte bewusst außerhalb der Zellmitten liegen.
        var bend=new PathBend(control,new(25,25));  // ↳ Der Kontrollpunkt liegt 3,50 m nördlich der direkten Verbindung.
        var path=new CircularWalk(start,end,0,1,false){Ends=ends,Bend=bend};  // ↳ Zeichnet einen Meter breit ohne festen Kreisradius.
        var layout=path.Layout();  // ↳ Prüft die tatsächlich verwendete Mittellinie und die geschnittenen Teilflächen.
        Check(layout.Inside&&layout.Spine[0]==new System.Numerics.Vector2(-1.75f,1.75f)&&  // ↳ Der Anfang liegt genau bei −1,75 m und 1,75 m.
            layout.Spine[^1]==new System.Numerics.Vector2(4.25f,1.75f),"freie Kurve mit exakten Endpunkten");  // ↳ Das Ende liegt genau sechs Meter östlich.
        foreach(var point in layout.Spine){  // ↳ Prüft alle Stützpunkte unabhängig von ihrer Anzahl und Verteilung.
            double t=(point.X+1.75)/6;  // ↳ Auf dieser symmetrischen Kurve wächst die Ostkoordinate gleichmäßig.
            Check(t is >=0 and <=1&&Math.Abs(point.Y-(1.75-7*t*(1-t)))<.0001,"quadratischer Verlauf");  // ↳ Der Scheitel liegt bei 0 m, nicht auf der Geraden oder am Kontrollpunkt.
        }  // ↳ Ende des geometrischen Vergleichs.
        Check(layout.Tiles.ContainsKey(new(1,-1))&&!layout.Tiles.ContainsKey(new(1,1))&&  // ↳ Der gebaute Belag trifft das Feld am Scheitel und lässt die Sehne frei.
            layout.Centre==new System.Numerics.Vector2(1.25f,0)&&Math.Abs(layout.Length-7.1669486413207)<1e-10,"Bogenlänge und tatsächliche Wegfläche");  // ↳ Integriert man die Geschwindigkeit √(36+49·(2t−1)²), ergeben sich gut 7,1669 m.
        Check(layout.Tiles.Keys.Sum(c=>layout.Price(c,false))==7.17m&&layout.Tiles.Keys.Sum(c=>layout.Price(c,true))==21.50m,  // ↳ Nur die jeweilige Gesamtsumme wird auf Cent gerundet.
            "Kies und Pflaster nach Kurvenlänge");  // ↳ Drei gerundete Kiespreise würden einen Cent zu viel ergeben.
        var plan=new Blueprint("path",[start,end],1){Ends=ends,Bend=bend,Paved=true};  // ↳ Speichert nur die drei Positionen und die Bauart.
        var moved=plan.MoveTo(new(3,3),-1);  // ↳ Dreht um den genauen Anfangspunkt und verschiebt die Vorlage nach Osten.
        Check(moved!=null&&moved.Points.SequenceEqual([new Cell(3,3),new Cell(3,-3)])&&moved.Ends==ends&&  // ↳ Beide Endpunkte behalten die Zentimeteranteile.
            moved.Bend==new PathBend(new(-1,0),new(75,75)),"Übertrag des Steuerpunkts über die Nullachse");  // ↳ Bei −0,25 m liegt der Kontrollpunkt im Feld −1.
        var restored=moved!.MoveTo(start,1);  // ↳ Dreht die verschobene Vorlage an ihren Ausgangsort zurück.
        Check(restored!=null&&restored.Bend==bend&&restored.Ends==ends&&restored.Points.SequenceEqual(plan.Points)&&restored.Paved,"Drehung ohne Rundungsverlust");  // ↳ Prüft Hin- und Rückweg samt Belag.
        var old=new Blueprint("path",Shapes.Bend(start,control,end).ToArray(),1);  // ↳ Vorhandene Rasterkurven verwenden dieselbe Stilnummer ohne Kontrollpunkt.
        var v=Valley.Create(263);  // ↳ Der Testhof besitzt 32 Euro und eine freie Mitte.
        Check(v.SavePhase(plan).Ok&&v.SavePhase(old).Ok&&v.F.Money==32m,"beide Kurven kostenlos vormerken");  // ↳ Die Speicherung kauft noch keinen Weg.
        v=FarmFixtures.CheckedReload(v,Check);  // ↳ Liest beide Vorlagen aus dem regulären Spielstand zurück.
        Check(v.Phase(0) is {} saved&&saved.Bend==bend&&saved.Ends==ends&&saved.Points.SequenceEqual(plan.Points)&&  // ↳ Die präzise Vorlage behält Positionen und Steuerpunkt.
            v.Phase(1) is {Bend:null,Ends:null,Style:1} raster&&raster.Points.SequenceEqual(old.Points)&&  // ↳ Bei der alten Form entsteht kein zusätzlicher Bogen.
            v.CheckLine("path",Shapes.Trail(raster.Points)).Ok,"frühere Rasterkurve weiterhin baubar");  // ↳ Verwendet die ursprünglichen Stützpunkte für die alte Bauprüfung.
        var before=ValleyStore.Encode(v);  // ↳ Vergleicht Kasse, Welt und Bauphasen bei jeder abgewiesenen Eingabe.
        var quote=v.CheckLine("path",[],pavers:true,arc:path);  // ↳ Holt den verbindlichen Preis aus der vorhandenen Bauvorschau.
        Check(quote.Ok&&quote.Message.Contains("21,50 €"),"Preisvorschau für Pflaster");  // ↳ Die Anzeige muss den Centbetrag der späteren Buchung nennen.
        var outside=path with{Start=new(9,0),End=new(9,6),Bend=new PathBend(new(17,3),new(25,75))};  // ↳ Beide Enden liegen auf eigenem Land, die Bogenmitte ragt hinaus.
        Check(outside.Layout().Inside&&outside.Layout().Tiles.Keys.Any(c=>v.Land(c)?.Owner!=0),"Kurve über fremdem Land");  // ↳ Sichert die Ursache der Ablehnung unabhängig vom Bauauftrag.
        var tight=path with{End=start.Offset(1,0),Bend=new PathBend(new(-2,0),new(75,75))};  // ↳ Bei nur einem Meter Spannweite unterschreitet der Scheitelradius die halbe Wegbreite.
        foreach(var bad in new[]{outside,tight,path with{Ends=null},path with{Bend=new PathBend(start,ends.Start)},  // ↳ Prüft fremdes Land, eine zu enge Kurve, fehlende Endpunkte und eine verschwindende Tangente.
            path with{Radius=5},path with{Reverse=true},path with{Bend=new PathBend(control,new(100,25))}})  // ↳ Mischt keine Kreisparameter und verwirft ungültige Zentimeter.
            Check(!v.CheckLine("path",[],arc:bad).Ok&&!v.BuildLine("path",[],arc:bad).Ok,"unzulässige Kurve abgewiesen");  // ↳ Vorschau und Bestätigung schützen dieselbe Grenze.
        Check(!v.SavePhase(plan with{Style=0}).Ok&&!v.SavePhase(plan with{Radius=5}).Ok,"Kurve ohne fremde Bauart");  // ↳ Ein Steuerpunkt passt weder zur Geraden noch zum Kreisradius.
        Check(!v.CheckLine("fence",[],pavers:true,arc:path).Ok&&!v.BuildLine("fence",[],pavers:true,arc:path).Ok,  // ↳ Derselbe Pflasterauftrag ist als Zaun unzulässig.
            "kein Wegbelag am Zaun");  // ↳ Verhindert eine Verwechslung der beiden Preisregeln.
        Check(!v.CheckLine("fence",[],arc:tight).Ok&&!v.BuildLine("fence",[],arc:tight).Ok,"zu enger Zaunbogen abgewiesen");  // ↳ Die Krümmungsgrenze gilt auch ohne Pflaster.
        var fenceQuote=v.CheckLine("fence",[],arc:path);  // ↳ Die freie Kurve darf ohne Belag auch einen Zaun bilden.
        Check(fenceQuote.Ok&&fenceQuote.Message.Contains("16,00 €")&&before.SequenceEqual(ValleyStore.Encode(v)),  // ↳ Acht angefangene Meter kosten jeweils zwei Euro, die Vorschau bleibt kostenlos.
            "keine Buchung durch Vorschau oder Ablehnung");  // ↳ Vergleicht weiterhin den vollständigen Spielstand vor und nach allen Prüfungen.
        var fence=FarmFixtures.Reload(v);  // ↳ Trennt die erfolgreiche Zaunbestellung vom anschließenden Pflasterbau.
        Check(fence.BuildLine("fence",[],arc:path).Ok&&fence.F.Money==16m&&fence.F.Log.Expense["Hofausbau"]==16m,  // ↳ Prüft die echte Zahlung zum zuvor angezeigten Zaunpreis.
            "Zaunbogen zum Segmentpreis gebucht");  // ↳ Die Kosten richten sich nach Segmenten statt Wegfläche.
        var rails=FarmFixtures.CheckedReload(fence,Check).S.Sites.Where(s=>s.Fence==path).ToArray();  // ↳ Liest die gebauten Abschnitte erneut aus dem Spielstand.
        Check(rails.Length>0&&rails.All(s=>s.Kind=="fence"&&s.Arc==null&&!s.Pavers)&&rails.Sum(s=>s.Price)==16m,  // ↳ Der gespeicherte Zaun hat weder Wegstatus noch Pflasteranteile.
            "Zaunbogen ohne Wegbelag geladen");  // ↳ Alle Abschnitte zusammen behalten die bestätigten Baukosten.
        Check(fence.UndoLine().Ok&&!fence.UndoLine().Ok&&fence.F.Money==32m&&fence.S.Sites.All(s=>s.Fence!=path),  // ↳ Prüft die einmalige Rückerstattung und den vollständigen Abbau.
            "Zaunbogen einmalig zurückgenommen");  // ↳ Verhindert eine zweite Erstattung.
        var poor=FarmFixtures.Reload(v);poor.F.Money=21.49m;  // ↳ Dem Vergleichshof fehlt ein Cent für das Pflaster.
        Check(!poor.BuildLine("path",[],pavers:true,arc:path).Ok&&poor.F.Money==21.49m&&poor.S.Sites.All(s=>s.Arc==null),  // ↳ Ein zu kleiner Etat darf auch keinen Teilweg kaufen.
            "Pflaster bei einem Cent Fehlbetrag gesperrt");  // ↳ Vergleicht gegen den genauen Betrag der Bauvorschau.
        var blocked=FarmFixtures.Reload(v);  // ↳ Ändert nur den Gegenhof nach der erfolgreichen Vorschau.
        Check(blocked.BuildLine("fence",[new(1,-1)]).Ok,"Zaun im Bogen errichtet");  // ↳ Der Zaun trifft die Kurve abseits ihrer direkten Verbindung.
        var occupied=ValleyStore.Encode(blocked);  // ↳ Die Ausgabe für den Zaun zählt bereits zum Ausgangsstand.
        Check(!blocked.BuildLine("path",[],pavers:true,arc:path).Ok&&occupied.SequenceEqual(ValleyStore.Encode(blocked)),"belegte Kurve bleibt vollständig frei");  // ↳ Eine alte Zusage darf den neuen Zaun nicht überbauen.
        Check(v.BuildLine("path",[],pavers:true,arc:path).Ok&&v.F.Money==10.50m&&v.F.Log.Expense["Hofausbau"]==21.50m,  // ↳ Zieht den angezeigten Betrag genau einmal ab.
            "Kurvenpreis bei Bau gebucht");  // ↳ Die Kosten erscheinen zugleich im Hofbuch.
        var loaded=FarmFixtures.CheckedReload(v,Check);  // ↳ Prüft den gebauten Weg unabhängig von der laufenden Rücknahme.
        var pieces=loaded.S.Sites.Where(s=>s.Arc==path).ToArray();  // ↳ Sammelt nur die Stücke dieser einen Kurve.
        Check(pieces.Select(s=>s.At).ToHashSet().SetEquals(layout.Tiles.Keys)&&pieces.All(s=>s.Pavers)&&  // ↳ Der geladene Belag bedeckt genau die angezeigten Felder.
            pieces.Sum(s=>s.Price)==21.50m&&!loaded.UndoLine().Ok&&loaded.F.Money==10.50m,"Kurve geladen ohne übertragbare Erstattung");  // ↳ Eine Rücknahmequittung gilt nur in derselben Spielsitzung.
        Check(v.UndoLine().Ok&&!v.UndoLine().Ok&&v.F.Money==32m&&v.F.Log.Expense.GetValueOrDefault("Hofausbau")==0&&  // ↳ Erstattet exakt den bezahlten Preis und nur einmal.
            v.S.Sites.All(s=>s.Arc!=path)&&v.PhaseCount==2,"Rücknahme erhält beide Vorlagen");  // ↳ Die Wegteile verschwinden, gespeicherte Entwürfe bleiben.
        Console.WriteLine("OK WEGEBOGEN · Quadratik, Zentimeter, Drehung, Kies 7,17 €, Pflaster 21,50 €, Sperren, Laden und Rücknahme");  // ↳ Meldet die vollständig geprüfte Baufolge.
    }  // ↳ Ende der Probe zur freien Kurve.
    public static void Run(){  // ↳ Baut zwei benachbarte Stände auf einem echten Hof.
        QuadraticPath();  // ↳ Prüft frei geführte Wege im Einzeltest und im vollständigen Kernlauf.
        var v=Valley.Create(263);v.F.Money=500;  // ↳ Finanziert beide Stände ohne weitere Spieltage.
        var a=Stand(20,335);var b=Stand(320,335);  // ↳ Die gemeinsame Wand liegt im Inneren eines Meterfelds.
        Check(v.BuildSite(a).Ok&&a.Cells().Intersect(b.Cells()).Count()==3,"Erster Stand und drei Randfelder");  // ↳ Sichert die ursprüngliche Fehlersituation.
        var before=ValleyStore.Encode(v);  // ↳ Hält den Zustand vor der ersten Vorschau fest.
        foreach(int gap in new[]{-1,0,1,9,49,50}){  // ↳ Vergleicht dieselben Abstände wie am Ausgangsstand.
            var neighbour=Stand(320+gap,335);  // ↳ Verschiebt allein die gemeinsame Kante.
            var test=v.Survey(neighbour,0,true,true,out var route);  // ↳ Fordert die tatsächlich vom Spieler genutzte Wegvorschau an.
            Check(test.Ok==(gap>=0)&&(!test.Ok||route?.LastOrDefault()==neighbour.Door),$"{gap} cm · {test.Message}");  // ↳ Kantenkontakt ist erlaubt, jeder gültige Zugang erreichbar.
        }  // ↳ Ende der sechs Abstandsprüfungen.
        Check(!v.BuildSite(Stand(319,335)).Ok&&before.SequenceEqual(ValleyStore.Encode(v)),"Abweisung ohne Kosten oder Nebenwirkung");  // ↳ Auch direktes Bauen muss die Kollision ablehnen.
        Check(!v.CheckSite(new(0,"lamp",a.Door,0,0)).Ok,"Leuchte vor der Tür");  // ↳ Hält den Eingang frei.
        Check(v.BuildSite(b).Ok&&v.F.Money==364,"Zwei getrennte Zahlungen");  // ↳ Jeder Stand kostet genau einmal 68 Euro.
        var saved=ValleyStore.Decode(ValleyStore.Encode(v));  // ↳ Schließt den vollständigen Ladeweg ein.
        Check(saved.At(a.At)?.Pivot==a.Pivot&&saved.At(b.At)?.Pivot==b.Pivot&&saved.At(a.At)?.Id!=saved.At(b.At)?.Id,"Einzelne Auswahl");  // ↳ Beide Anker gehören weiterhin verschiedenen Objekten.
        Check(saved.Map.Find(saved.Home.Door,a.Door)!=null&&saved.Map.Find(saved.Home.Door,b.Door)!=null,"Beide Türen erreichbar");  // ↳ Verifiziert die tatsächliche Wegsuche.
        var built=saved.At(b.At)!;  // ↳ Verändert für die Negativprobe allein den zweiten Stand.
        saved.S.Sites[saved.S.Sites.IndexOf(built)]=built with{Pivot=new(19,35)};  // ↳ Schiebt die Wand um einen Zentimeter in das Nachbargebäude.
        bool rejected=false;  // ↳ Erfasst nur die erwartete Ablehnung eines ungültigen Stands.
        try{ValleyStore.Decode(ValleyStore.Encode(saved));}catch(InvalidDataException){rejected=true;}  // ↳ Auch mit korrekter Dateihülle muss die Überschneidung scheitern.
        Check(rejected,"Überlappenden Spielstand verweigern");  // ↳ Sichert die Ladeprüfung unabhängig von der Bauvorschau.
        var left=Stand(-75,-55) with{Skew=45};  // ↳ Dreht die Wand auch auf der negativen Kartenhälfte.
        foreach(int shift in new[]{212,213}){  // ↳ Die Schranke von drei Metern liegt zwischen diesen beiden Diagonalabständen.
            var right=Stand(-75+shift,-55+shift) with{Skew=45};  // ↳ Verschiebt parallel zur gedrehten Querachse.
            Check(left.Intersects(right)==(shift==212)&&right.Intersects(left)==(shift==212),"Schräge Wände in beiden Reihenfolgen");  // ↳ Die Reihenfolge darf keinen Einfluss haben.
        }  // ↳ Ende der Winkelproben.
        var ends=new PathEnds(new(17,89),new(92,11));  // ↳ Die Enden liegen auf verschiedenen Seiten der Feldmitte.
        var plan=new Blueprint("path",[new(-4,1),new(4,1)],Blueprint.CircleStyle){Radius=6,Ends=ends};  // ↳ Erzeugt eine frei gezeichnete Kurve über die Nullachse.
        var rotated=plan.MoveTo(new(-4,1),1);  // ↳ Dreht um den Anfang des Wegs.
        Check(rotated?.Points[1]==new Cell(-4,10)&&rotated.Ends==new PathEnds(new(17,89),new(95,64)),"Zentimeterübertrag beim Drehen");  // ↳ Die Sehne dreht sich von (875,-78) nach (78,875).
        Check(!(plan with{Ends=new(new(100,0),new(0,0))}).Valid&&!(plan with{Style=1,Radius=0}).Valid,"Ungültige Wegenden");  // ↳ Verhindert fehlerhafte Versätze und Fremdtypen.
        var line=new CircularWalk(new(0,0),new(3,4),0,1,false){Ends=new(new(18,33),new(18,33))};  // ↳ Ein rechtwinkliges Dreieck mit den Seiten drei und vier ergibt fünf Meter.
        Check(line.Layout().Inside&&line.Layout().Length==5&&line.Layout().Tiles.Keys.Sum(p=>line.Layout().Price(p,true))==15,"Schräge Gerade mit Pflaster");  // ↳ Berechnet fünf Quadratmeter unabhängig von den berührten Feldern.
        var strip=line with{Start=new(-3,1),End=new(3,1),Ends=new(new(2,80),new(98,80))};  // ↳ Zeichnet neben einer waagerechten Hauskante.
        foreach(int gap in new[]{-1,0,1}){  // ↳ Der sichtbare Belag endet 2,2 cm vor dem Rand des Wegprofils.
            var neighbour=Stand(20,328+gap);  // ↳ Vergleicht eine echte Überschneidung mit einem sehr kleinen Abstand.
            var tiles=strip.Layout().Tiles.Keys.Select(p=>new Site(0,"path",p,0,0){Arc=strip}).ToArray();  // ↳ Die Randstücke teilen Felder mit dem Haus.
            Check(tiles.Any(t=>t.Intersects(neighbour))==(gap<0)&&tiles.Any(neighbour.Intersects)==(gap<0),"Gerader Weg neben der Wand");  // ↳ Prüft beide Baureihenfolgen mit den sichtbaren Kanten.
        }  // ↳ Ende der Wegkantenprobe.
        var arc=new CircularWalk(new(-4,1),new(4,1),4,1,false){Ends=new(new(17,89),new(17,89))};  // ↳ Prüft einen exakt acht Meter langen Durchmesser.
        Check(arc.Minimum==4&&(arc with{Ends=new(new(17,89),new(18,89))}).Minimum==5,"Grenze des Mindestradius");  // ↳ Schon ein Zentimeter mehr verlangt einen größeren Radius.
        foreach(bool houseFirst in new[]{true,false})  // ↳ Baut zunächst den Stand oder zunächst den Weg.
        foreach(int z in new[]{85,90}){  // ↳ Verschiebt die freie Gerade von der gemeinsamen Kante in das Haus.
            var farm=Valley.Create(263);farm.F.Money=500;  // ↳ Startet für jede Baureihenfolge mit identischer Wiese und Kasse.
            var lane=new CircularWalk(new(-3,1),new(2,1),0,1,false){Ends=new(new(22,z),new(22,z))};  // ↳ Der Weg berührt Feldmitten, die durch das Haus gesperrt sind.
            var start=houseFirst?farm.BuildSite(a):farm.BuildLine("path",[],arc:lane);  // ↳ Bezahlt nur das erste Bauwerk.
            Check(start.Ok,start.Message);  // ↳ Erkennt schon eine Verschiebung der Ausgangslage.
            var state=ValleyStore.Encode(farm);  // ↳ Merkt sich die Kasse und den vollständigen Hof.
            var finish=houseFirst?farm.BuildLine("path",[],arc:lane):farm.BuildSite(a);  // ↳ Bestätigt den zweiten Auftrag an der gemeinsamen Kante.
            Check(finish.Ok==(z==85),finish.Message);  // ↳ Eine echte Überschneidung scheitert unabhängig von der Reihenfolge.
            if(!finish.Ok)Check(state.SequenceEqual(ValleyStore.Encode(farm)),"Abgelehnter Weg ohne Buchung");  // ↳ Kein Teilauftrag bleibt zurück.
            else Check(ValleyStore.Decode(ValleyStore.Encode(farm)).F.Money==427,"Weg neben dem Stand");  // ↳ Die gespeicherte Kasse enthält 500 abzüglich 68 und 5 Euro.
        }  // ↳ Beide Reihenfolgen sind vollständig geprüft.
        var corner=Valley.Create(263);corner.F.Money=500;  // ↳ Legt einen eigenen Garten für den Eckdurchgang an.
        Cell west=new(-2,1),east=new(-1,1);  // ↳ Beide Ziele sind frei, der direkte Schritt streift die Wandecke.
        Check(corner.BuildSite(a with{Skew=29}).Ok&&corner.Map.Free(west)&&corner.Map.Free(east),"Freie Enden des Schritts");  // ↳ Trennt den Kantentest von gesperrten Positionen.
        Check(!corner.Map.Edge(west,east)&&!corner.Map.Edge(east,west)&&corner.Map.Find(west,east) is {Count:>1},"Umweg an der Ecke");  // ↳ Beide Richtungen müssen der schrägen Ecke ausweichen.
        Console.WriteLine("OK BAUKANTEN · −1 cm gesperrt, 0 bis 50 cm frei, Türen, Umweg, Laden und Weg in beiden Baureihenfolgen");  // ↳ Kennzeichnet ausschließlich die bestandenen Kernprüfungen.
    }  // ↳ Ende des gesamten Bauversuchs.
}  // ↳ Ende der Prüfklasse.
