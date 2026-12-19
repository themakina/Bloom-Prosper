using Godot;  // ↳ Verwendet die echte Kamera, Eingabe und Pflanzengrafik.
namespace Tal;  // ↳ Prüft den Spielweg im nativen Client.

public partial class Main  // ↳ Nutzt die vorhandene Prüffolge für gezeichnete Beete.
{  // ↳ Beginn des Prüfbereichs
    IEnumerable<int> PointSeedChecks(byte[] empty){  // ↳ Wählt drei freie Wurzelorte auf dem soeben gezeichneten S.
        var bed=V.S.Sites.Single(b=>b.Kind=="bed");  // ↳ Beide Teilflächen gehören zu demselben freien Beet.
        int seeds=V.F.Seeds["radish"];  // ↳ Trennt die Reservierung vom späteren Verbrauch.
        Open("");yield return 0;  // ↳ Schließt das Bauwerkzeug vor der Saatgutwahl.
        Hit("Saatgut");yield return 0;Hit("Radieschen");yield return 0;  // ↳ Wählt die Kultur wie im normalen Spiel.
        Hit("Punktsaat");yield return 0;  // ↳ Aktiviert die freie Einzelwahl.
        Must(PointSeedsActive&&SeedPoints.Count==0&&!Ui.HasAction("Punkte säen"),"Keine leere Punktsaat");  // ↳ Vor dem ersten Klick fehlt der Auftrag.
        IEnumerable<int> Tap(float x,float z){  // ↳ Verwendet einen ungerasterten Weltpunkt auf der Beetoberfläche.
            var p=World.Eye.UnprojectPosition(World.OnGround(new(x,0,z))+Vector3.Up*Architecture.BedLift(bed));  // ↳ Berücksichtigt die Geländehöhe unter dem Zeiger.
            Must(GetViewport().GetVisibleRect().HasPoint(p)&&!Ui.Covered(p),"Freier Saatpunkt "+p);  // ↳ Stellt sicher, dass der Zeiger im Spielfeld liegt.
            BrushEvent(p,true);yield return 0;BrushEvent(p,false);yield return 0;  // ↳ Setzt einen Punkt per linker Maustaste.
        }  // ↳ Ende von Tap
        System.Numerics.Vector2[] targets=[new(1.13f,1.27f),new(1.63f,1.69f),new(2.83f,3.17f)];  // ↳ Wählt zwei Orte oben und einen im unteren Bogen.
        var expected=targets.Select(p=>PlantOffset.At(p-bed.Form!.Centre)).ToArray();  // ↳ Rechnet die unabhängigen Sollorte relativ zur Beetmitte.
        foreach(var f in Tap(targets[0].X,targets[0].Y))yield return f;  // ↳ Schon ein einzelner Punkt muss eine gültige Auswahl sein.
        Must(PointSeedBed==bed.Id&&SeedPoints.SequenceEqual(expected.Take(1))&&Ui.HasAction("Punkte säen"),"Einzelpunkt ohne Raster");  // ↳ Verlangt keine volle Reihe.
        foreach(var f in Tap(targets[0].X,targets[0].Y))yield return f;  // ↳ Versucht eine Doppelbelegung.
        Must(SeedPoints.Count==1&&!V.Busy,"Kein doppelter Saatpunkt");  // ↳ Verhindert zwei Pflanzen an demselben Ort.
        foreach(var f in Tap(targets[1].X,targets[1].Y))yield return f;  // ↳ Ergänzt einen zweiten Punkt im oberen Bogen.
        Hit("Punkt zurück");yield return 0;  // ↳ Korrigiert ausschließlich die letzte Auswahl.
        Must(SeedPoints.SequenceEqual(expected.Take(1)),"Erster Punkt bleibt bei Korrektur erhalten");  // ↳ Prüft auch die Reihenfolge.
        foreach(var target in targets.Skip(1))foreach(var f in Tap(target.X,target.Y))yield return f;  // ↳ Belegt beide Bögen.
        Must(SeedPoints.SequenceEqual(expected)&&!V.Busy&&V.FreeSeed("radish")==seeds,"Drei Punkte vor Bestätigung ohne Reservierung");  // ↳ Die Vorschau verändert weder Vorrat noch Auftrag.
        var middle=SeedScreen(bed,expected[1])!.Value;  // ↳ Verwendet die sichtbare Nummer zwei zwischen den beiden anderen Saatorten.
        BrushEvent(middle,true,true);yield return 0;BrushEvent(middle,false,true);yield return 0;  // ↳ Entfernt den mittleren Punkt mit Umschalt und linkem Klick.
        Must(SeedPoints.SequenceEqual(new[]{expected[0],expected[2]})&&!V.Busy&&V.FreeSeed("radish")==seeds,"Nur der gewählte mittlere Punkt entfällt");  // ↳ Schließt eine bloße Rücknahme des letzten Punkts aus.
        Hit("Punkt zurück");yield return 0;  // ↳ Beginnt die Korrektur wieder am ersten Punkt.
        foreach(var target in targets.Skip(1))foreach(var f in Tap(target.X,target.Y))yield return f;  // ↳ Stellt die ursprüngliche Reihenfolge durch freie Klicks her.
        Must(SeedPoints.SequenceEqual(expected),"Korrigierte Punktsaat vor dem Auftrag");  // ↳ Bestätigt die drei Orte erst nach der Korrektur.
        Hit("Punkte säen");yield return 0;  // ↳ Erst die ausdrückliche Bestätigung beauftragt die Aussaat.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;  // ↳ Lädt den offenen Auftrag vor der Ausführung.
        Must(V.Player.Jobs.Single().SeedPoints!.SequenceEqual(expected)&&V.F.Seeds["radish"]==seeds&&V.FreeSeed("radish")==seeds-1,"Eine Portion im geladenen Punktauftrag reserviert");  // ↳ Prüft die unveränderte Auswahl und den verfügbaren Bestand.
        Drain();  // ↳ Lässt die Figur alle drei Pflanzen gemeinsam säen.
        var tile=V.F.Find(bed.Id)!;  // ↳ Verwendet den tatsächlich besäten Bestand.
        Must(tile.SpotCount==3&&tile.Crop=="radish"&&V.F.Seeds["radish"]==seeds-1,"Drei Radieschen mit einer Portion");  // ↳ Schließt eine Abbuchung je Klick aus.
        tile.Age=tile.Definition.Days;  // ↳ Zeigt wie die Reihenprobe die ausgewachsene Grafik ohne Jahreszeitenwechsel.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;  // ↳ Prüft den Modellaufbau aus dem fertigen Spielstand.
        Must(V.PlantPlaces(V.F.Find(bed.Id)!).SequenceEqual(expected.Select(p=>p.Metres))&&V.F.Seeds["radish"]==seeds-1,"Geladene Punktlage und Verbrauch");  // ↳ Verhindert den Rückfall auf Reihenplätze.
        using var batch=World.CropLayer(bed.Id).SurfaceGetArrays(0);  // ↳ Untersucht die im Pflanzenmodell verankerten Wurzeln.
        var pivots=System.Runtime.InteropServices.MemoryMarshal.Cast<byte,Half>(batch[(int)Mesh.ArrayType.Custom0].AsByteArray().AsSpan()).ToArray();  // ↳ Liest jeweils zwei lokale Koordinaten pro Scheitelpunkt.
        var roots=new HashSet<Vector2>();  // ↳ Zählt wiederholte Scheitelpunkte derselben Pflanze nur einmal.
        for(int i=0;i<pivots.Length;i+=2)roots.Add(new((float)pivots[i],(float)pivots[i+1]));  // ↳ Behält die Lage relativ zur Beetmitte bei.
        Must(roots.Count==3&&expected.All(p=>roots.Any(r=>r.DistanceTo(new(p.East/100f,p.South/100f))<.002f)),"Drei Modellwurzeln an genau den angeklickten Stellen");  // ↳ Gestattet nur die Rundung des Grafikformats.
        GD.Print("OK PUNKTAUSSAAT · drei Radieschen im freien S, Korrektur, Bestätigung, Auftrag und Kultur geladen, Wurzelorte im Modell");  // ↳ Meldet den vollständigen Bedienweg.
        LoadWorld(ValleyStore.Decode(empty));yield return 0;  // ↳ Beginnt die Anzahlwahl auf dem gleichen noch leeren S.
        World.Focus(new(2.2f,0,3.05f),15);World.Pitch=1.23f;World.Yaw=0;World.Camera(V,0,true);yield return 0;  // ↳ Stellt den Ausschnitt der Pinselprobe wieder her.
        Hit("Saatgut");yield return 0;Hit("Radieschen");yield return 0;  // ↳ Öffnet die reguläre Dichtewahl.
        Choose("density",4);yield return 0;  // ↳ Wechselt direkt zur freien Anzahl.
        foreach(var f in Tap(targets[0].X,targets[0].Y))yield return f;  // ↳ Legt nur das Zielbeet fest.
        Must(PointSeedsActive&&PointSeedBed==bed.Id&&SeedPoints.Count==0&&!Ui.HasAction("Punkte säen"),"Zielwahl ohne stillen Aussaatvorschlag");  // ↳ Erst die Verteilung darf Punkte setzen.
        Ui.Widget<HSlider>("seedcount").Value=3;yield return 0;Hit("Verteilen");yield return 0;  // ↳ Verteilt drei Pflanzen ohne weitere Ortsklicks.
        var layout=SeedPoints.ToArray();  // ↳ Hält die zuerst gezeigte Verteilung fest.
        Must(layout.Length==3&&layout.Distinct().Count()==3&&V.CheckSowPoints(bed.Id,"radish",layout).Ok&&!V.Busy,"Drei erlaubte Vorschauorte auf dem S");  // ↳ Prüft die freien Einbuchtungen über die gültige Beetgeometrie.
        var amount=Ui.Widget<LineEdit>("seedcount.number");  // ↳ Prüft die echte Texteingabe neben dem Schieber.
        foreach(var invalid in new[]{"1,5","","0","999999999999"}){  // ↳ Erfasst Bruchteile, leere Werte, Null und einen Überlauf.
            amount.Text=invalid;amount.EmitSignal(LineEdit.SignalName.TextChanged,invalid);yield return 0;  // ↳ Übergibt den Inhalt wie bei einer Tastatureingabe.
            Must(SeedPoints.Count==0&&!Ui.HasAction("Verteilen")&&!Ui.HasAction("Punkte säen")&&!V.Busy&&V.FreeSeed("radish")==seeds,"Ungültige Menge verwirft die alte Saatfreigabe");  // ↳ Keine automatische Rundung und kein Rückgriff auf die vorherige Zahl.
        }  // ↳ Ende der ungültigen Mengen.
        amount.Text="3";amount.EmitSignal(LineEdit.SignalName.TextChanged,amount.Text);yield return 0;  // ↳ Korrigiert den Wert ohne Wechsel des Beets.
        Must(Ui.HasAction("Verteilen")&&!Ui.HasAction("Punkte säen"),"Zahl allein erteilt keinen Auftrag");  // ↳ Die Freigabe erfordert eine neue Vorschau.
        Hit("Verteilen");yield return 0;  // ↳ Setzt erneut drei Punkte vor der Änderung über den Regler.
        Ui.Widget<HSlider>("seedcount").Value=2;yield return 0;  // ↳ Verwirft die veraltete Dreierauswahl.
        Must(SeedPoints.Count==0&&!Ui.HasAction("Punkte säen")&&V.FreeSeed("radish")==seeds,"Anzahlwechsel ohne alte Freigabe und Reservierung");  // ↳ Keine Buchung oder veraltete Vorschau.
        Ui.Widget<HSlider>("seedcount").Value=3;yield return 0;Hit("Verteilen");yield return 0;  // ↳ Wiederholt die ursprüngliche Verteilung.
        Hit("Einzeln");yield return 0;  // ↳ Übernimmt die Verteilung als bearbeitbaren Entwurf.
        Must(SeedPoints.SequenceEqual(layout)&&V.FreeSeed("radish")==seeds,"Erneute Verteilung und Einzelwahl erhalten die Vorschau");  // ↳ Kein neues Losen beim Werkzeugwechsel.
        Hit("Punkte säen");Drain();yield return 0;  // ↳ Führt erst nach Bestätigung die gezeigte Auswahl aus.
        Must(V.PlantPlaces(V.F.Find(bed.Id)!).SequenceEqual(layout.Select(p=>p.Metres))&&V.F.Seeds["radish"]==seeds-1,"Gezeigte Verteilung entspricht der Aussaat");  // ↳ Verhindert einen Rückfall auf die Standardreihe.
        GD.Print("OK SAATVERTEILUNG · Anzahl im freien S, neue Vorschau nach Änderung, Einzelwahl und bestätigte Pflanzenorte");  // ↳ Meldet den zweiten Weg zur freien Aussaat.
        LoadWorld(ValleyStore.Decode(empty));yield return 0;  // ↳ Überlässt der bisherigen Reihenprobe dasselbe leere Beet.
    }  // ↳ Ende von PointSeedChecks
}  // ↳ Ende des Prüfbereichs
