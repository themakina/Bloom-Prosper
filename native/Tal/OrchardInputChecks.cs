using Godot;  // ↳ Projiziert feste Weltpunkte auf den tatsächlichen Bildschirm.
namespace Tal;  // ↳ Prüft die Eingabe direkt im Spiel.

public partial class Main  // ↳ Benutzt die Zeigerereignisse der Gestaltungsprobe.
{
    IEnumerable<int> OrchardInput(){  // ↳ Zieht einen Baum über eine Feldgrenze und prüft den Pflanzort nach zwei Ladevorgängen.
        LoadWorld(Valley.Create(151,"Oskar",true));  // ↳ Gleicher Hof wie bei der Gegenprobe im Spielkern.
        World.Focus(new(-3,0,2),23);World.Pitch=1.15f;World.Yaw=0;World.Camera(V,0,true);yield return 0;  // ↳ Hält den Zielpunkt in der offenen Wiese.
        foreach(var frame in BrushClick("Bauen"))yield return frame;  // ↳ Öffnet die Bauauswahl mit dem Zeiger.
        foreach(var frame in BrushClick("Apfelbaum"))yield return frame;  // ↳ Beginnt ohne manuelles Umschalten ins freie Setzen.
        Must(Plan=="apple"&&FreeLocation&&Anchor==null,"Apfelbaum startet ohne Rasterbindung");  // ↳ Prüft den tatsächlichen Einstieg.
        Vector2 Point(float x,float z){  // ↳ Nutzt die Kamera des laufenden Hofes statt einer künstlichen Rasterposition.
            var p=World.Eye.UnprojectPosition(World.OnGround(new(x,0,z)));  // ↳ Bezieht die Bodenhöhe am Ziel ein.
            Must(GetViewport().GetVisibleRect().HasPoint(p)&&!Ui.Covered(p),"Freier Pflanzpunkt verdeckt "+p);  // ↳ Meldet eine überlagernde Bedienfläche.
            return p;  // ↳ Liefert die Zeigerposition für das Spielfenster.
        }
        BrushEvent(Point(-2.25f,2.52f),true);yield return 0;  // ↳ Drückt links an einem anderen Ort als dem Pflanzziel.
        BrushEvent(Point(-3.31f,2.12f));yield return 0;  // ↳ Zieht mit gehaltener Taste über die erste Zellgrenze.
        BrushEvent(Point(-3.97f,1.65f));yield return 0;  // ↳ Auch die zweite Koordinate wechselt das Bodenfeld.
        BrushEvent(Point(-3.97f,1.65f),false);yield return 0;  // ↳ Die Freigabe setzt nur den Entwurf.
        var cell=new Cell(-4,1);var pivot=new FinePoint(3,65);  // ↳ Die negative Weltkoordinate liegt drei Zentimeter rechts von −4 m.
        Must(!pressWorld&&Anchor==cell&&Pivot==pivot,"Loslasspunkt statt Start oder Feldmitte");  // ↳ Der Zeiger muss die genaue Lage bestimmen.
        var plan=Proposed(cell);  // ↳ Prüft die echte Vorschau mit ihrem eigenen Zugang.
        Must(plan.Pivot==pivot&&plan.Door==new Cell(-4,3)&&SiteCheck(plan).Ok&&V.BuildCost(plan,0)==24&&Ui.HasAction("Platzieren"),"Freie Baumvorschau für 24 €");  // ↳ Ziel, Preis und Bestätigung gehören zusammen.
        Must(V.F.Money==32&&!V.Busy&&V.S.Trees.Count==0,"Keine Buchung beim Ziehen");  // ↳ Vor der Bestätigung ist der Hof unverändert.
        foreach(var frame in BrushClick("Platzieren"))yield return frame;  // ↳ Bestätigt den Auftrag mit einem echten Zeigerklick.
        Must(V.Busy&&V.F.Money==32&&V.S.Trees.Count==0,"Pflanzen erst nach Ankunft");  // ↳ Das Vormerken darf kein Geld kosten.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;  // ↳ Unterbricht den Weg zum Pflanzloch durch Speichern und Laden.
        var job=V.Player.Jobs.Single();  // ↳ Genau ein Pflanzauftrag darf bestehen.
        Must(job.Tool=="plant"&&job.Goal==plan.Door&&job.TreeSpot==new SaplingSpot(cell,pivot),"Stamm und Zugang im geladenen Auftrag");  // ↳ Sichert die Trennung von Ziel und Standort.
        Drain();yield return 0;  // ↳ Lässt die Figur den Weg und die Arbeit selbst abschließen.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;  // ↳ Prüft auch den fertigen Baum im neu aufgebauten Hof.
        var tree=V.By(V.S.Trees.Single().Id)!;  // ↳ Erwartet genau einen gepflanzten Baum.
        Must(tree.At==cell&&tree.Pivot==pivot&&tree.Door==plan.Door&&V.F.Money==8&&!V.Busy,"Nur ein Baum und einmal 24 € am gewählten Punkt");  // ↳ Weder Rasterversatz noch Doppelbuchung sind zulässig.
        GD.Print("OK BAUMZEIGER · frei gezogen · 3 und 65 cm · 24 € einmalig · Auftrag und Baum geladen");  // ↳ Belegt den Bedienweg unabhängig von der Kernprobe.
    }
}
