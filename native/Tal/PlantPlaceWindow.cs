using Godot;  // ↳ Bindet Godot; ein.
using Bloom;  // ↳ Bindet Bloom; ein.
using Point2=System.Numerics.Vector2;  // ↳ Bindet Point2=System.Numerics.Vector2; ein.
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu.

public partial class Hud  // ↳ Ergänzt die Bestandsansicht um eine eigene Beetkarte.
{  // ↳ Beginn von PlantPlaceWindow
    int editingPlant;  // ↳ Merkt die Nummer des Beets bis zum Schließen der Karte.
    PlantOffset proposedRoot;  // ↳ Hält das unbestätigte Ziel von der gespeicherten Wurzel getrennt.
    bool noRootSpace;  // ↳ Merkt, ob die letzte Suche in der Nähe keinen besseren Platz fand.
    void AimRoot(PlantOffset target){  // ↳ Gilt für Karte, Zahleneingabe, Suche und Zurücksetzen.
        proposedRoot=target;  // ↳ Verschiebt allein das Zielkreuz.
        noRootSpace=false;  // ↳ Ein neues Ziel verwirft den alten Suchhinweis.
    }  // ↳ Ende der Zielwahl.
    void RootRing(Vector2 centre,float radius,Rect2 panel,Color ink,bool dashed){  // ↳ Zeichnet die heutigen Wurzelzonen auch an den Rändern der Karte.
        var clip=panel.Grow(-2);  // ↳ Hält den Strich innerhalb der Karte.
        var start=centre+Vector2.Right*radius;  // ↳ Beginnt rechts vom Mittelpunkt.
        for(int i=1;i<=64;i++){  // ↳ Unterteilt den Umfang für einen erkennbar gestrichelten Nachbarring.
            var end=centre+Vector2.FromAngle(Mathf.Tau*i/64)*radius;  // ↳ Bestimmt das nächste kurze Stück des Kreisbogens.
            if((!dashed||i%2==0)&&clip.HasPoint(start)&&clip.HasPoint(end))DrawLine(start,end,ink,2.4f,true);  // ↳ Die beiden Linienarten unterscheiden die Pflanzen auch ohne Farbe.
            start=end;  // ↳ Schließt den folgenden Abschnitt am alten Endpunkt an.
        }  // ↳ Ende des Kreisbogens.
    }  // ↳ Ende der Wurzelanzeige.
    internal PlantOffset ProposedRoot=>proposedRoot;  // ↳ Gibt für die Eingabeprobe die aktuelle Vorschau frei.
    void OpenPlantPlace(Tile tile){  // ↳ Öffnet die Karte für die gewählte Nummer.
        editingPlant=tile.Id;  // ↳ Bindet die Karte an den gewählten Anbau.
        AimRoot(PlantOffset.At(V.PlantPlaces(tile)[selectedShoot]));  // ↳ Beginnt am bisherigen Platz ohne Suchhinweis.
    }  // ↳ Ende von OpenPlantPlace
    internal static PlantOffset PickRoot(Vector2 point,Rect2 map,float scale)=>  // ↳ Bestimmt den Abstand des Klicks von der Mitte des Beets.
        PlantOffset.At(new Point2((point.X-map.GetCenter().X)/scale,(point.Y-map.GetCenter().Y)/scale));  // ↳ Dieselbe Umrechnung gilt bei jeder Fenstergröße für beide Achsen.
    void PlantPlaceWindow(Site site,Tile tile){  // ↳ Zeigt Umriss und Nachbarn neben zwei präzisen Eingabefeldern.
        var points=V.PlantPlaces(tile);  // ↳ Liest alle aktuellen Wurzeln für den Plan.
        var before=PlantOffset.At(points[selectedShoot]);  // ↳ Merkt den Ausgangspunkt zum Zurücksetzen der Vorschau.
        var check=V.ReviewPlace(site.Id,selectedShoot,proposedRoot);  // ↳ Prüft die Wurzel auf Hindernisse vor der Übernahme.
        var roots=V.RootOverlap(tile,selectedShoot,points,proposedRoot);  // ↳ Vergleicht am selben Bestand das bisherige und das gewählte Ziel.
        Modal(139,65,1322,745,$"Vegetation   /   Bestand   /   {Valley.Content.Goods[tile.Crop].Name}",$"Pflanze {selectedShoot+1} versetzen");  // ↳ Nennt die gewählte Pflanze und ihre Kultur in der Überschrift.
        LinkButton(1085,102,270,45,"Zurück zum Bestand",()=>editingPlant=0);  // ↳ Verwirft den Entwurf beim Rückweg zum Bestand.
        var panel=new Rect2(179,193,617,541);  // ↳ Reserviert eine eigene Trefferfläche für die Beetkarte.
        Box(169,182,637,582,new("edf0e7"),16);  // ↳ Hinterlegt den Kartenausschnitt mit der hellen Beetfarbe.
        Vector2[] outline=site.Form is {} shape?shape.Rim.Select(p=>new Vector2(p.X-shape.Centre.X,p.Y-shape.Centre.Y)).ToArray():  // ↳ Verschiebt die tatsächliche Beetkontur in die Mitte der Karte.
            [new(-1,-1),new(1,-1),new(1,1),new(-1,1)];  // ↳ Verwendet beim normalen Beet seine vier Ecken im Abstand von zwei Metern.
        float zoom=Math.Min(285/outline.Max(p=>Math.Abs(p.X)),244/outline.Max(p=>Math.Abs(p.Y)));  // ↳ Bewahrt den Maßstab beider Achsen auch bei einem schmalen gemalten Beet.
        Vector2 Project(Point2 p)=>panel.GetCenter()+new Vector2(p.X,p.Y)*zoom;  // ↳ Bildet alle Pflanzplätze im gleichen Maßstab ab.
        var rim=outline.Select(p=>panel.GetCenter()+p*zoom).ToArray();  // ↳ Wandelt die Randpunkte in Kartenpositionen um.
        if(Geometry2D.TriangulatePolygon(rim).Length>0)DrawColoredPolygon(rim,new Color("aa8061"));  // ↳ Füllt nur eine gültige Kontur mit der Farbe der Erde.
        DrawPolyline([..rim,rim[0]],Pine,3,true);  // ↳ Schließt den gezeichneten Rand.
        var a=Project(points[selectedShoot]);  // ↳ Markiert den bisherigen Platz auch während der Suche.
        var b=before==proposedRoot?a:Project(proposedRoot.Metres);  // ↳ Erst ein neuer Entwurf verwendet die eingegebenen Zentimeter.
        if(!V.Specimen(tile,selectedShoot).Dead){  // ↳ Abgestorbene Pflanzen haben keine aktive Wurzelzone.
            float radius=roots.Diameter*zoom/200;  // ↳ Rechnet den Durchmesser in den Kartenradius um.
            if(roots.Nearest>=0)RootRing(Project(points[roots.Nearest]),radius,panel,Milk,true);  // ↳ Zeigt den nächsten lebenden Nachbarn gestrichelt.
            RootRing(b,radius,panel,roots.Shortage&&roots.Proposed>0?Ochre:Mint,false);  // ↳ Zeichnet die gewählte Pflanze durchgehend und hebt Mangel hervor.
        }  // ↳ Ende der Wurzelvorschau.
        for(int i=0;i<points.Length;i++)if(i!=selectedShoot){  // ↳ Zeigt alle Nachbarn getrennt von der ausgewählten Pflanze.
            var centre=Project(points[i]);  // ↳ Bestimmt den Mittelpunkt des jeweiligen Nachbarn.
            DrawCircle(centre,Math.Clamp(zoom*.045f,2,8),Pine);  // ↳ Hält die Nachbarpflanzen auch auf großen Flächen sichtbar.
            if(i==check.Nearest)DrawCircle(centre,10,Milk,false,2);  // ↳ Markiert den für den Abstand maßgebenden Nachbarn.
        }  // ↳ Ende von Project
        DrawCircle(a,10,Milk,false,3);  // ↳ Umrandet den alten Standort.
        if(panel.HasPoint(b)){  // ↳ Beschränkt das Zielkreuz auf die Karte.
            if(a.DistanceTo(b)>2)DrawLine(a,b,Milk,2,true);  // ↳ Verbindet Ausgangspunkt und Ziel bei einer Verschiebung.
            DrawCircle(b,11,check.OK?Mint:Rust);  // ↳ Unterscheidet mögliche und gesperrte Positionen durch die Füllung.
            DrawCircle(b,12,Pine,false,2);  // ↳ Hebt den Zielpunkt auch auf heller Erde ab.
            DrawLine(b-Vector2.Right*17,b+Vector2.Right*17,Pine,2);  // ↳ Zeichnet den waagerechten Strich des Zielkreuzes.
            DrawLine(b-Vector2.Down*17,b+Vector2.Down*17,Pine,2);  // ↳ Zeichnet den senkrechten Strich des Zielkreuzes.
        }  // ↳ Ende von Project
        var bounds=ScreenRect(panel);  // ↳ Behält die Zeichenfläche in der aktuellen Fenstergröße für den Klick.
        hits.Add((panel,()=>{  // ↳ Übergibt Treffer auf dieser Karte an die Ortswahl.
            var local=panel.Position+(hitPoint-bounds.Position)/bounds.Size*panel.Size;  // ↳ Rechnet den tatsächlichen Treffpunkt für jede Achse auf die gezeichnete Beetkarte zurück.
            AimRoot(PickRoot(local,panel,zoom));  // ↳ Der Klick legt einen neuen Suchmittelpunkt fest.
        },"Pflanzkarte"));  // ↳ Benennt das Ziel für Eingabe und Prüfung.
        T("Norden oben   ·   Kreuz am Ziel   ·   Gestrichelter Ring am Nachbarn",187,741,602,16,Ink,true);  // ↳ Erklärt die Orientierung und die beiden Wurzelbereiche.
        Box(828,182,603,582,Pine,16);  // ↳ Trennt Eingabe und Erklärung vom Kartenbereich.
        T("Klicke im Beet auf den neuen Platz.",853,224,551,23,Milk,false,true);  // ↳ Nennt die erste mögliche Handlung.
        Hint("Die Ringe zeigen den Wurzelraum. Ziehe die Regler oder gib Zentimeter ab Beetmitte ein. Negative Werte führen nach Westen oder Norden.",853,251,549,Sub,17,23);  // ↳ Erklärt die Grafik und die Richtung der Zahlenfelder.
        int limitX=(int)Math.Ceiling(panel.Size.X*50/zoom),limitY=(int)Math.Ceiling(panel.Size.Y*50/zoom);  // ↳ Begrenzt die Regler auf die sichtbaren Kartenränder.
        RangeField("plant.east","Ost",853,340,548,proposedRoot.East,-limitX,limitX,x=>AimRoot(proposedRoot with{East=x}),"cm",dark:true);  // ↳ Verschiebt das Ziel nur in Ost-West-Richtung.
        RangeField("plant.south","Süd",853,398,548,proposedRoot.South,-limitY,limitY,z=>AimRoot(proposedRoot with{South=z}),"cm",dark:true);  // ↳ Verschiebt das Ziel nur in Nord-Süd-Richtung.
        string near=check.Nearest<0?"":$"Nr. {check.Nearest+1} ist {check.Distance} cm entfernt   ·   Minimum {check.Minimum} cm";  // ↳ Unterscheidet den Pflichtabstand vom Platzbedarf der Wurzeln.
        T(near,853,470,548,18,Milk,false,true);  // ↳ Hält die Zeile bei einer Einzelpflanze frei.
        string overlap=roots.Nearest<0?"Kein lebender Nachbar":$"Geteilter Wurzelraum heute   ·   {roots.Previous} % → {roots.Proposed} %";  // ↳ Vergleicht die Überschneidung vor und nach dem Versetzen.
        T(overlap,853,500,548,18,Milk);  // ↳ Der Pfeil führt vom bisherigen Platz zum Kreuz.
        string supply=!V.F.Options.Nutrients?"Nährstoffregel aus.":roots.Shortage&&roots.Proposed>0?"Bei Mangel wächst die Pflanze langsamer. Kompost hilft.":roots.Shortage?"Nährstoffe fehlen. Prüfe den Boden.":"Nährstoffe reichen aus.";  // ↳ Erklärt die gegenwärtige Wirkung und eine mögliche Abhilfe.
        string note=!check.OK?check.Reason:noRootSpace?"In der Nähe ist kein besserer Platz frei. Setze das Kreuz weiter weg.":  // ↳ Gibt unzulässigen Positionen und erfolgloser Suche Vorrang.
            roots.Nearest<0?"Die Pflanze hat den Wurzelraum für sich. Alter und Güte bleiben erhalten.":  // ↳ Eine einzelne Pflanze braucht keinen Abstandsvorschlag.
            $"Bei Reife am Ziel {roots.AtMaturity} % geteilt. Ab {roots.Mature} cm Abstand bleiben die Wurzeln frei. {supply}";  // ↳ Nennt unabhängig von der Farbe den Platzbedarf bei der Ernte.
        Hint(note,853,530,548,!check.OK||roots.Shortage&&roots.Proposed>0?Ochre:Ice,17,22);  // ↳ Lässt bis zur Schaltfläche drei Zeilen Platz.
        Button(853,611,267,43,"Zum bisherigen Platz",()=>AimRoot(before),dark:true);  // ↳ Verwirft Ziel und Suchhinweis.
        Button(1134,611,267,43,"Mehr Platz",()=>{  // ↳ Sucht vom Kreuz aus, ohne den Bestand zu verändern.
            if(V.MoreRoom(tile,selectedShoot,proposedRoot) is {} next)AimRoot(next);  // ↳ Zeigt das Ergebnis als bearbeitbaren Entwurf.
            else noRootSpace=true;  // ↳ Meldet die erfolglose Suche in der Nähe.
        },roots.Nearest<0?"Keine lebenden Nachbarn.":tile.Ready?"Die Pflanze ist erntereif.":null,dark:true,advice:"Suche in der Nähe nach mehr Platz bis zur Ernte. Erst Platz übernehmen versetzt die Pflanze.");  // ↳ Erklärt die Suche und die getrennte Bestätigung.
        ConfirmButton(853,675,548,53,"Platz übernehmen",()=>{  // ↳ Bietet die geprüfte Übernahme als Hauptaktion an.
            if(App.Act(V.SetPlace(site.Id,selectedShoot,proposedRoot),true))editingPlant=0;  // ↳ Erst die bestätigte und erneut geprüfte Lage verändert das Beet.
        },!check.OK?check.Reason:before==proposedRoot?"Wähle zuerst einen anderen Platz.":null,true,true);  // ↳ Sperrt die Bestätigung bei ungültigem oder unverändertem Ziel.
    }  // ↳ Ende von Project
}  // ↳ Ende von Project
