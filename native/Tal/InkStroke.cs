using Godot;  // ↳ Verwendet die vorhandenen Polygonoperationen der Spielengine.
namespace Tal;  // ↳ Arbeitet ausschließlich am noch unbestätigten Entwurf.

public static class InkStroke  // ↳ Verbindet freie Zentimeterkonturen ohne Änderungen am Hof.
{  // ↳ Beginn der Pinselgeometrie.
    const string Hole="Ein Beet darf kein geschlossenes Loch enthalten. Radiere vom Außenrand aus.";  // ↳ Innenränder lassen sich nicht als eigenständige Beete speichern.
    const string Invalid="Der Rand berührt oder kreuzt sich. Zeichne die Stelle mit etwas mehr Abstand.";  // ↳ Erklärt eine ungültige Kontur nach der Zentimeterrundung.
    static bool OnMap(Cell p)=>p.X is >=-3600 and <=3600&&p.Z is >=-3600 and <=3600;  // ↳ Schließt auch die äußere Kante der Karte ein.
    static Vector2 Point(Cell p)=>new(p.X,p.Z);  // ↳ Rechnet alle Polygonoperationen unmittelbar in Zentimetern.

    static Vector2[] Stamp(Cell at,int width){  // ↳ Ein einzelner Klick erzeugt eine kreisrunde Spitze.
        float radius=width*.5f;  // ↳ Das Werkzeug gibt den Durchmesser an.
        int count=4*Math.Max(3,(int)Math.Ceiling(Math.PI/(4*Math.Acos(1-.25/radius))));  // ↳ Begrenzt die Abweichung der Kreissehne auf einen Viertelzentimeter.
        var ring=new Vector2[count];  // ↳ Ein Vielfaches von vier trifft die vier äußersten Kreispunkte.
        for(int i=0;i<count;i++)ring[i]=Point(at)+Vector2.FromAngle(Mathf.Tau*i/count)*radius;  // ↳ Beginnt an der östlichen Spitze und schließt ohne doppelten Endpunkt.
        return ring;  // ↳ Rundet erst nach dem Übermalen oder Radieren.
    }  // ↳ Ende des Einzelabdrucks.

    static Cell[] RoundRing(Vector2[] ring){  // ↳ Überführt den berechneten Rand in das dauerhafte Zentimeterformat.
        List<Cell> points=[];  // ↳ Bewahrt nur wirkliche Richtungswechsel.
        static bool Straight(Cell a,Cell b,Cell c)=>(b.X-a.X)*(c.Z-b.Z)==(b.Z-a.Z)*(c.X-b.X);  // ↳ Erkennt gerade Teilstücke und rückläufige Spitzen ohne Flächeninhalt.
        foreach(var p in ring){  // ↳ Behandelt den von Godot gelieferten Rand in Umlaufrichtung.
            Cell next=new(Mathf.FloorToInt(p.X+.5f),Mathf.FloorToInt(p.Y+.5f));  // ↳ Rundet auch halbe Zentimeter beidseits der Nullachse gleichgerichtet.
            while(points.Count>=2&&Straight(points[^2],points[^1],next))points.RemoveAt(points.Count-1);  // ↳ Vermeidet mehrere Punkte auf derselben Kante.
            if(points.Count==0||points[^1]!=next)points.Add(next);  // ↳ Übernimmt jeden aufeinanderfolgenden Punkt nur einmal.
        }  // ↳ Ende des Rundungsdurchlaufs.
        while(points.Count>=3){  // ↳ Prüft die Naht mit denselben Regeln wie den offenen Rand.
            if(Straight(points[^2],points[^1],points[0]))points.RemoveAt(points.Count-1);  // ↳ Entfernt auch eine wiederholte erste Ecke.
            else if(Straight(points[^1],points[0],points[1]))points.RemoveAt(0);  // ↳ Die erste Ecke liegt auf der schließenden Kante.
            else break;  // ↳ Die Naht enthält nur noch echte Ecken.
        }  // ↳ Ende der Nahtprüfung.
        return points.ToArray();  // ↳ Kleine und ungültige Umrisse werden anschließend getrennt behandelt.
    }  // ↳ Ende der Zentimeterrundung.

    static bool HasHole(Godot.Collections.Array<Vector2[]> rings){  // ↳ Godot kennzeichnet Löcher durch den entgegengesetzten Umlaufsinn.
        if(rings.Count<2)return false;  // ↳ Ein einzelner Rand kann kein zusätzliches Innenpolygon enthalten.
        bool first=Geometry2D.IsPolygonClockwise(rings[0]);  // ↳ Setzt keine bestimmte Zeichenrichtung für Außenränder voraus.
        return rings.Any(r=>Geometry2D.IsPolygonClockwise(r)!=first);  // ↳ Mehrere gleich gerichtete Inseln sind beim Radieren erlaubt.
    }  // ↳ Ende der Lochprüfung.

    static bool FillLoops(Godot.Collections.Array<Vector2[]> rings){  // ↳ Behält nur die Außenlinie einer durchgehenden, geschlossenen Pinselspur.
        if(!HasHole(rings))return false;  // ↳ Getrennte Beete dürfen sich durch das Füllen nicht verbinden.
        int outer=-1;  // ↳ Sucht unabhängig von der Reihenfolge nach dem Rand mit positivem Flächeninhalt.
        for(int i=0;i<rings.Count;i++){  // ↳ Die Polygonoperation kennzeichnet Aussparungen mit umgekehrtem Drehsinn.
            if(Geometry2D.IsPolygonClockwise(rings[i]))continue;  // ↳ Innenränder bilden künftig ebenfalls Beetfläche.
            if(outer>=0)return false;  // ↳ Verwirft bei mehreren Außenrändern keine Teilfläche.
            outer=i;  // ↳ Merkt sich die eindeutig zusammenhängende Fläche.
        }  // ↳ Ende der Richtungsprüfung.
        if(outer<0)return false;  // ↳ Ohne Außenrand gibt es keine geschlossene Fläche.
        var outline=rings[outer];rings.Clear();rings.Add(outline);  // ↳ Bewahrt offene Buchten, auch wenn der Strich sich mehrfach überkreuzt.
        return true;  // ↳ Die reguläre Randprüfung und Flächenberechnung folgen nach der Rundung.
    }  // ↳ Ende von FillLoops.

    public static List<Cell> Draw(IReadOnlyList<Cell> prior,IReadOnlyList<Cell> path,int width,bool erase,bool closed,out string issue){  // ↳ Erzeugt entweder den vollständigen Entwurf oder eine unveränderte Kopie des bisherigen.
        List<Cell> result=[];  // ↳ Hält Zwischenergebnisse vom ursprünglichen Entwurf getrennt.
        issue=Compose(prior,path,width,erase,closed,result);  // ↳ Ein Fehler an einer einzigen Insel verwirft den gesamten neuen Zug.
        return issue==""?result:prior.ToList();  // ↳ Der Aufrufer kann die zurückgegebenen Punkte unabhängig bearbeiten.
    }  // ↳ Ende der Eingabeschnittstelle.

    static string Compose(IReadOnlyList<Cell> prior,IReadOnlyList<Cell> path,int width,bool erase,bool closed,List<Cell> result){  // ↳ Verbindet einen einzelnen Strich mit allen berührten Beeten.
        if(path.Count==0||path.Count>FieldBrush.InkLimit||prior.Count>FieldBrush.InkLimit)return "Zeichne einen kürzeren Strich mit höchstens 4.096 Punkten.";  // ↳ Begrenzt die Eingabe vor den Polygonoperationen.
        if(!path.All(OnMap))return "Zeichne innerhalb der Karte.";  // ↳ Ein einzelner Strich darf auch keinen Inseltrenner enthalten.
        Vector2[] brush;  // ↳ Hält die neue Fläche bis zum letzten Schnitt in voller Rechengenauigkeit.
        if(closed){  // ↳ Übernimmt die eingegebene Randlinie ohne Formvorgabe.
            var shape=new BedOutline(PlotStyle.InkBed,path.ToArray());  // ↳ Die Kernprüfung verhindert eine ungewollte Reparatur von Selbstschnitten durch die Vereinigung.
            if(shape.Cells.Count==0)return shape.Problem;  // ↳ Eine zu kleine, aber einfache Fläche bleibt zum Weitermalen verfügbar.
            if(prior.Count==0&&!erase){result.AddRange(path);return "";}  // ↳ Bewahrt die ursprünglichen Stützpunkte einer ersten geschlossenen Kontur.
            brush=path.Select(Point).ToArray();  // ↳ Erst bei einer Kombination muss die Kontur an Godot übergeben werden.
        }else{  // ↳ Erzeugt die Fläche einer offenen Mausbewegung.
            if(width is <10 or >300)return "Wähle eine Pinselbreite von 10 bis 300 cm.";  // ↳ Verhindert ungültige Durchmesser.
            List<Vector2> line=[];  // ↳ Wiederholte Positionen entstehen bei ruhender Maus über mehrere Bilder.
            foreach(var p in path)if(line.Count==0||line[^1]!=Point(p))line.Add(Point(p));  // ↳ Entfernt ausschließlich direkt aufeinanderfolgende Duplikate.
            if(line.Count==1)brush=Stamp(path[0],width);  // ↳ Auch der erste Klick hinterlässt eine sichtbare Fläche.
            else{  // ↳ Die Engine rundet Richtungswechsel sowie Anfang und Ende ab.
                var expanded=Geometry2D.OffsetPolyline(line.ToArray(),width*.5f,Geometry2D.PolyJoinType.Round,Geometry2D.PolyEndType.Round);  // ↳ Folgt der gesamten Mausspur statt nur der Sehne.
                if(!erase&&expanded.Count>1)FillLoops(expanded);  // ↳ Füllt eine in einem Zug geschlossene Schleife beim Malen.
                if(expanded.Count!=1)return HasHole(expanded)?Hole:Invalid;  // ↳ Eine zusammenhängende Spur muss genau einen Außenrand liefern.
                brush=expanded[0];  // ↳ Verwendet den vollständigen Umriss der Spur.
            }  // ↳ Ende der offenen Spur.
        }  // ↳ Ende der Pinselauswahl.
        if(prior.Count>0)foreach(var old in FieldBrush.Contours(prior)){  // ↳ Trennt die alten Inseln vor jedem geometrischen Eingriff.
            if(old.Length<3||!old.All(OnMap))return Invalid;  // ↳ Leere Inseln oder ungültige Koordinaten erreichen die Engine nicht.
            var island=old.Select(Point).ToArray();  // ↳ Übergibt nur eine vollständige Insel zugleich.
            if(erase&&Geometry2D.IntersectPolygons(island,brush).Count==0){  // ↳ Ein Radierer neben einem Beet darf weder Ecken noch die Umlaufrichtung ändern.
                if(!Add(old))return Invalid;  // ↳ Behält die originale Punktfolge für Rücknahme und Vorlagen.
                continue;  // ↳ Überspringt den unnötigen Schnitt.
            }  // ↳ Ende der unveränderten Insel.
            if(erase){  // ↳ Ein Radierzug kann ein Beet teilen oder vollständig entfernen.
                var parts=Geometry2D.ClipPolygons(island,brush);  // ↳ Behält ausschließlich Flächen außerhalb des Radierers.
                if(HasHole(parts))return Hole;  // ↳ Ein Innenrand darf später nicht zu einem zusätzlichen Beet werden.
                foreach(var part in parts)if(!Add(RoundRing(part)))return Invalid;  // ↳ Übernimmt alle getrennten Restflächen gemeinsam.
            }else{  // ↳ Eine gemalte Brücke kann mehrere alte Inseln zu einem Beet verbinden.
                var merged=Geometry2D.MergePolygons(island,brush);  // ↳ Überlappungen zählen nur einmal zur bepflanzbaren Fläche.
                if(HasHole(merged)){  // ↳ Auch ein weiterer Strich kann zwei Enden verbinden.
                    if(!FillLoops(merged))return Invalid;  // ↳ Entfernt nur die dabei eingeschlossenen Innenränder.
                    if(result.Count>0){  // ↳ Eine schon geprüfte Insel kann nun vollständig im neu gefüllten Beet liegen.
                        var earlier=FieldBrush.Contours(result).ToArray();result.Clear();  // ↳ Behält die bisherige Reihenfolge eigenständiger Beete.
                        foreach(var saved in earlier)if(!Geometry2D.IsPointInPolygon(Point(saved[0]),merged[0])&&!Add(saved))return Invalid;  // ↳ Zählt eingeschlossene Erde nicht doppelt.
                    }  // ↳ Ende der erneuten Inselprüfung.
                }  // ↳ Auch Übermalen darf keinen abgeschlossenen Hohlraum bilden.
                if(merged.Count==1){  // ↳ Nur eine zusammenhängende Fläche wird mit den weiteren Inseln vereinigt.
                    if(Geometry2D.ClipPolygons(brush,island).Count==0){  // ↳ Vollständiges Übermalen innerhalb eines Beets ist keine neue Bearbeitung.
                        result.Clear();result.AddRange(prior);return "";  // ↳ Bewahrt Reihenfolge und Anfangspunkte aller bisherigen Inseln.
                    }  // ↳ Ende der unveränderten Fläche.
                    brush=merged[0];  // ↳ Führt die vereinigte Kontur zur nächsten Insel weiter.
                }  // ↳ Ende der Vereinigung.
                else if(merged.Count!=2||!Add(old))return Invalid;  // ↳ Erhält unberührte Inseln mit ihren ursprünglichen Punkten.
            }  // ↳ Ende der Inselverarbeitung.
        }  // ↳ Ende des bisherigen Entwurfs.
        if(!erase&&!Add(RoundRing(brush)))return Invalid;  // ↳ Ergänzt die neue oder mit vorhandenen Beeten vereinigte Fläche.
        return "";  // ↳ Auch das vollständige Entfernen eines Entwurfs ist zulässig.

        bool Add(Cell[] ring){  // ↳ Prüft vor jeder Übernahme den gerundeten Außenrand.
            if(ring.Length<3||result.Count+ring.Length+(result.Count>0?1:0)>FieldBrush.InkLimit)return false;  // ↳ Keine unvollständige Kontur und keine unlesbare Vorlage erzeugen.
            if(new BedOutline(PlotStyle.InkBed,ring).Cells.Count==0)return false;  // ↳ Verhindert neue Selbstschnitte nach der Rundung ohne kleine Flächen auszublenden.
            if(result.Count>0)result.Add(FieldBrush.Break);  // ↳ Verbindet Inseln nur in der Liste, nicht auf dem Boden.
            result.AddRange(ring);return true;  // ↳ Bewahrt alle Außenpunkte in ihrer Umlaufrichtung.
        }  // ↳ Ende der Ergebnisprüfung.
    }  // ↳ Ende der Flächenkombination.
}  // ↳ Ende der Pinselgeometrie.
