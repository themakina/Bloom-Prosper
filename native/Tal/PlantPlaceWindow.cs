using Godot;  // ↳ Bindet Godot; ein.
using Bloom;  // ↳ Bindet Bloom; ein.
using Point2=System.Numerics.Vector2;  // ↳ Bindet Point2=System.Numerics.Vector2; ein.
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu.

public partial class Hud  // ↳ Ergänzt die Bestandsansicht um eine eigene Beetkarte.
{  // ↳ Beginn von PlantPlaceWindow
    int editingPlant;  // ↳ Merkt die Nummer des Beets bis zum Schließen der Karte.
    PlantOffset proposedRoot;  // ↳ Hält das unbestätigte Ziel von der gespeicherten Wurzel getrennt.
    internal PlantOffset ProposedRoot=>proposedRoot;  // ↳ Gibt für die Eingabeprobe die aktuelle Vorschau frei.
    void OpenPlantPlace(Tile tile){  // ↳ Öffnet die Karte für die gewählte Nummer.
        editingPlant=tile.Id;  // ↳ Bindet die Karte an den gewählten Anbau.
        proposedRoot=PlantOffset.At(V.PlantPlaces(tile)[selectedShoot]);  // ↳ Beginnt an der aktuellen Wurzelposition der ausgewählten Pflanze.
    }  // ↳ Ende von OpenPlantPlace
    internal static PlantOffset PickRoot(Vector2 point,Rect2 map,float scale)=>  // ↳ Bestimmt den Abstand des Klicks von der Mitte des Beets.
        PlantOffset.At(new Point2((point.X-map.GetCenter().X)/scale,(point.Y-map.GetCenter().Y)/scale));  // ↳ Dieselbe Umrechnung gilt bei jeder Fenstergröße für beide Achsen.
    void PlantPlaceWindow(Site site,Tile tile){  // ↳ Zeigt Umriss und Nachbarn neben zwei präzisen Eingabefeldern.
        var points=V.PlantPlaces(tile);  // ↳ Liest alle aktuellen Wurzeln für den Plan.
        var before=PlantOffset.At(points[selectedShoot]);  // ↳ Merkt den Ausgangspunkt zum Zurücksetzen der Vorschau.
        var check=V.ReviewPlace(site.Id,selectedShoot,proposedRoot);  // ↳ Prüft die Wurzel auf Hindernisse vor der Übernahme.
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
        for(int i=0;i<points.Length;i++)if(i!=selectedShoot){  // ↳ Zeigt alle Nachbarn getrennt von der ausgewählten Pflanze.
            var centre=Project(points[i]);  // ↳ Bestimmt den Mittelpunkt des jeweiligen Nachbarn.
            DrawCircle(centre,Math.Clamp(zoom*.045f,2,8),Pine);  // ↳ Hält die Nachbarpflanzen auch auf großen Flächen sichtbar.
            if(i==check.Nearest)DrawCircle(centre,10,Milk,false,2);  // ↳ Markiert den für den Abstand maßgebenden Nachbarn.
        }  // ↳ Ende von Project
        var a=Project(points[selectedShoot]);  // ↳ Zeigt den bisherigen Standort als Bezugspunkt.
        var b=Project(proposedRoot.Metres);  // ↳ Bestimmt die Vorschau aus beiden Zentimeterwerten.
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
            proposedRoot=PickRoot(local,panel,zoom);  // ↳ Verwendet den Maßstab des gerade sichtbaren Beets.
        },"Pflanzkarte"));  // ↳ Benennt das Ziel für Eingabe und Prüfung.
        T("Norden oben   ·   Kreis am bisherigen Platz   ·   Kreuz am Ziel",187,741,602,16,Ink,true);  // ↳ Erklärt die beiden Markierungen und die Orientierung.
        Box(828,182,603,582,Pine,16);  // ↳ Trennt Eingabe und Erklärung vom Kartenbereich.
        T("Klicke im Beet auf den neuen Platz.",853,224,551,23,Milk,false,true);  // ↳ Nennt die erste mögliche Handlung.
        Hint("Verschiebe das Kreuz mit den Reglern oder gib Zentimeter ab Beetmitte ein. Negative Werte führen nach Westen oder Norden.",853,251,549,Sub,17,23);  // ↳ Erklärt Bezugspunkt und Vorzeichen der Zahlenfelder.
        int limitX=(int)Math.Ceiling(panel.Size.X*50/zoom),limitY=(int)Math.Ceiling(panel.Size.Y*50/zoom);  // ↳ Begrenzt die Regler auf die sichtbaren Kartenränder.
        RangeField("plant.east","Ost",853,340,548,proposedRoot.East,-limitX,limitX,x=>proposedRoot=proposedRoot with{East=x},"cm",dark:true);  // ↳ Verschiebt das Ziel nur in Ost-West-Richtung.
        RangeField("plant.south","Süd",853,398,548,proposedRoot.South,-limitY,limitY,z=>proposedRoot=proposedRoot with{South=z},"cm",dark:true);  // ↳ Verschiebt das Ziel nur in Nord-Süd-Richtung.
        string near=check.Nearest<0?"":$"Abstand zu Nr. {check.Nearest+1}   ·   {check.Distance} cm";  // ↳ Nennt die nächstgelegene Pflanze nur bei einem vorhandenen Nachbarn.
        T(near,853,478,548,19,Milk,false,true);  // ↳ Zeigt den Abstand in ganzen Zentimetern.
        string note=check.OK?$"Mindestens {check.Minimum} cm Abstand. Die Pflanze behält ihr Alter und ihre Güte. Am neuen Platz wirken Licht, Wind und Boden des jeweiligen Feldes.":check.Reason;  // ↳ Erklärt die Wirkung eines erlaubten Ziels oder die konkrete Sperre.
        Hint(note,853,506,550,check.OK?Ice:Ochre,18,24);  // ↳ Gibt den Hinweis direkt über den beiden Aktionen aus.
        Button(853,611,548,43,"Zum bisherigen Platz",()=>proposedRoot=before,dark:true);  // ↳ Setzt beide Achsen auf die bisherige Position zurück.
        ConfirmButton(853,675,548,53,"Platz übernehmen",()=>{  // ↳ Bietet die geprüfte Übernahme als Hauptaktion an.
            if(App.Act(V.SetPlace(site.Id,selectedShoot,proposedRoot),true))editingPlant=0;  // ↳ Erst die bestätigte und erneut geprüfte Lage verändert das Beet.
        },!check.OK?check.Reason:before==proposedRoot?"Wähle zuerst einen anderen Platz.":null,true,true);  // ↳ Sperrt die Bestätigung bei ungültigem oder unverändertem Ziel.
    }  // ↳ Ende von Project
}  // ↳ Ende von Project
