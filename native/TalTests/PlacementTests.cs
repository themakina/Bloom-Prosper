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
    public static void Run(){  // ↳ Baut zwei benachbarte Stände auf einem echten Hof.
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
        Console.WriteLine("OK BAUKANTEN · −1 cm gesperrt, 0 bis 50 cm frei, gedrehte Wände, Türen, Ladeprüfung und Kurvenenden");  // ↳ Kennzeichnet ausschließlich die bestandenen Kernprüfungen.
    }  // ↳ Ende des gesamten Bauversuchs.
}  // ↳ Ende der Prüfklasse.
