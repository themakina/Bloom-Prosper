using Godot;  // ↳ Verwendet die echte Kamera, Eingabe und Pflanzengrafik.
namespace Tal;  // ↳ Prüft den Spielweg im nativen Client.

public partial class Hud  // ↳ Beobachtet nur in der Probe die tatsächlich gezeichneten Zahlen und Zeichen.
{  // ↳ Die Probe nimmt keine Bildschirmbilder auf.
    internal List<(int Number,Rect2 Area)>? SeedSight;  // ↳ Positive Werte bezeichnen Saatnummern, null den Messwert und minus eins ein Beetzeichen.
    internal List<string>? SeedLabels;  // ↳ Hält nur während der Bedienprobe die tatsächlich gezeichneten Punktnamen fest.
    internal float HeaderEdge=>100*HudZoom;  // ↳ Misst gegen die Kopfzeile in der gewählten Oberflächengröße.
    void SeedSightTrace(int number,float x,float y,float w,float h)=>SeedSight?.Add((number,new(x,y,w,h)));  // ↳ Zeichnet die Reihenfolge nur für die Dauer einer Spielprobe auf.
}  // ↳ Ende der Messhilfe.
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
        Hit("Saatbedarf");yield return 0;Ui.AuditPremium();  // ↳ Den einzelnen Punkt mit freier Saat in der Vorratsansicht prüfen.
        Must(!Ui.HasAction("Punkte säen")&&Ui.HasAction("Zum Entwurf"),"Vorratsansicht erteilt keine Aufträge");  // ↳ Die Ansicht bleibt eine reine Auskunft.
        KeyPress(Key.Escape);yield return 0;  // ↳ Nur die Auskunft schließen und den gesetzten Punkt behalten.
        Must(PointSeedBed==bed.Id&&SeedPoints.SequenceEqual(expected.Take(1))&&Ui.HasAction("Punkte säen"),"Einzelpunkt ohne Raster");  // ↳ Verlangt keine volle Reihe.
        foreach(var f in Tap(targets[0].X,targets[0].Y))yield return f;  // ↳ Versucht eine Doppelbelegung.
        Must(SeedPoints.Count==1&&!V.Busy&&SeedSpacingA is {Count:1,ClosestCm:null,MinimumCm:14,SharedPercent:0}&&SeedSpacingB==null,"Einzelpflanze ohne erfundenen Abstand");  // ↳ Der abgewiesene doppelte Klick belässt die vorige Lage.
        foreach(var f in Tap(targets[0].X+.16f,targets[0].Y))yield return f;  // ↳ Ein zulässiges enges Paar im frei gezeichneten Beet.
        Must(SeedSpacingA is {Count:2,ClosestCm:16,SharedPercent:43}&&Ui.HasAction("Punkte säen"),"Wurzelraum vor der Saat · "+SeedSpacingA);  // ↳ Trotz geteilter Wurzeln ist die Position erlaubt.
        Ui.AuditPremium();Hit("Punkt zurück");yield return 0;yield return 0;  // ↳ Die Vorschau darf keine Arbeit und keine Gebühr auslösen.
        Must(SeedSpacingA is {Count:1,ClosestCm:null}&&V.FreeSeed("radish")==seeds&&!V.Busy,"Abstand nach Rücknahme");  // ↳ Keine Anzeige des verworfenen Paars.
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
        V.F.Seeds["radish"]=0;var scarce=ValleyStore.Encode(V);  // ↳ Die gewünschte Anzahl vor dem Einkauf verteilen.
        Hit("Verteilen");yield return 0;  // ↳ Auch ohne freie Portionen die Positionen vorschlagen.
        Must(SeedPoints.Count==3&&!Ui.HasAction("Punkte säen")&&Ui.HasAction("Saatbedarf"),"Anzahlentwurf vor dem Einkauf");  // ↳ Das Saatgut sperrt erst die Freigabe.
        Hit("Saatbedarf");yield return 0;Ui.AuditPremium();  // ↳ Den Vorrat in der Ansicht für automatische Verteilung prüfen.
        Hit("Zum Entwurf");yield return 0;  // ↳ Eingabe und Punkte beibehalten.
        Must(SeedPoints.Count==3&&SeedCountText=="3"&&ValleyStore.Encode(V).SequenceEqual(scarce),"Bedarf ohne Buchung");  // ↳ Der Entwurf belegt weder Fläche noch Ware.
        V.F.Seeds["radish"]=seeds;yield return 0;  // ↳ Die Lieferung im laufenden Entwurf nachstellen.
        Must(Ui.HasAction("Punkte säen"),"Vorrat gibt die bestehende Verteilung frei");  // ↳ Keine erneute Platzierung verlangen.
        Ui.Widget<HSlider>("seedcount").Value=2;yield return 0;  // ↳ Verwirft die veraltete Dreierauswahl.
        Must(SeedPoints.Count==0&&!Ui.HasAction("Punkte säen")&&V.FreeSeed("radish")==seeds,"Anzahlwechsel ohne alte Freigabe und Reservierung");  // ↳ Keine Buchung oder veraltete Vorschau.
        Ui.Widget<HSlider>("seedcount").Value=3;yield return 0;Hit("Verteilen");yield return 0;  // ↳ Wiederholt die ursprüngliche Verteilung.
        Hit("Einzeln");yield return 0;  // ↳ Übernimmt die Verteilung als bearbeitbaren Entwurf.
        Must(SeedPoints.SequenceEqual(layout)&&V.FreeSeed("radish")==seeds,"Erneute Verteilung und Einzelwahl erhalten die Vorschau");  // ↳ Kein neues Losen beim Werkzeugwechsel.
        Hit("Punkte säen");Drain();yield return 0;  // ↳ Führt erst nach Bestätigung die gezeigte Auswahl aus.
        Must(V.PlantPlaces(V.F.Find(bed.Id)!).SequenceEqual(layout.Select(p=>p.Metres))&&V.F.Seeds["radish"]==seeds-1,"Gezeigte Verteilung entspricht der Aussaat");  // ↳ Verhindert einen Rückfall auf die Standardreihe.
        GD.Print("OK SAATVERTEILUNG · Anzahl im freien S, neue Vorschau nach Änderung, Einzelwahl und bestätigte Pflanzenorte");  // ↳ Meldet den zweiten Weg zur freien Aussaat.
        foreach(var f in SeedSightChecks())yield return f;  // ↳ Prüft die Korrektur trotz gewählter Kartenebene und Kamerafahrt.
        foreach(var f in MixedSeedChecks())yield return f;  // ↳ Prüft die automatische Zuordnung zweier Arten auf einem eigenen Hof.
        foreach(bool reload in new[]{false,true}){  // ↳ Zwei Änderungen während eines Einkaufs getrennt nachstellen.
            LoadWorld(ValleyStore.Decode(empty));yield return 0;  // ↳ Dasselbe leere S in beiden Gegenproben verwenden.
            SwitchTool("sow");Crop="radish";BeginPointSeeds(bed.Id,true);SetSeedCount("3");yield return 0;  // ↳ Die automatische Verteilung auf das gezeichnete Beet beziehen.
            Hit("Verteilen");yield return 0;Hit("Saatbedarf");yield return 0;Hit("Zum Fachmarkt");yield return 0;  // ↳ Die Verteilung ohne Bestellung merken.
            Must(HasWaitingPoints&&!V.Busy,"Entwurf vor Änderung gesichert");  // ↳ Noch keine Fläche beanspruchen.
            if(reload){  // ↳ Auch ein Neuladen desselben Hofs beendet die Sitzung.
                LoadWorld(ValleyStore.Decode(empty));yield return 0;  // ↳ Zielnummer und Geometrie allein rechtfertigen keine Übernahme.
                SwitchTool("sow");yield return 0;  // ↳ Die Saatwahl darf keinen alten Verweis anbieten.
                Must(!HasWaitingPoints&&!Ui.HasAction("Punktentwurf öffnen")&&!V.Busy,"Kein alter Entwurf nach Laden");  // ↳ Die neue Welt bleibt ohne Auftrag.
            }else{  // ↳ Jemand hat das Beet zwischenzeitlich bestellt.
                Open("");Must(V.SowPoints(bed.Id,"radish",layout.Take(1).ToArray()).Ok,"Beet vor der Rückkehr anderweitig säen");Drain();yield return 0;  // ↳ Die Belegung durch eine echte Einzelpflanze herstellen.
                var used=ValleyStore.Encode(V);SwitchTool("sow");yield return 0;Hit("Punktentwurf öffnen");yield return 0;  // ↳ Ein veralteter Entwurf darf die neue Bepflanzung nicht ersetzen.
                Must(!HasWaitingPoints&&!PointSeedsActive&&Note.Contains("belegt")&&ValleyStore.Encode(V).SequenceEqual(used),"Belegte Fläche mit Hinweis freigeben");  // ↳ Die fehlgeschlagene Wiederaufnahme bleibt ohne Buchung.
            }  // ↳ Ende der Gegenprobe.
        }  // ↳ Ende der Prüfung für ungültige Entwürfe.
        GD.Print("OK PUNKTWECHSEL · gemerkte Verteilung nach Belegung mit Hinweis aufgehoben, nach Neuladen ohne Verweis");  // ↳ Den Geltungsbereich der Sitzung sichtbar festhalten.
        LoadWorld(ValleyStore.Decode(empty));yield return 0;  // ↳ Überlässt der bisherigen Reihenprobe dasselbe leere Beet.
    }  // ↳ Ende von PointSeedChecks

    IEnumerable<int> SeedSightChecks(){  // ↳ Schaltet die Reifekarte ein und setzt einen Saatpunkt genau im Bereich der bisherigen Prozentanzeige.
        LoadWorld(Valley.Create(263));yield return 0;  // ↳ Trennt die Prüfung von der laufenden Aussaat des anderen Beispiels.
        Must(V.PrepareBeds([new(0,0),new(400,0),new(400,400),new(0,400)],PlotStyle.InkBed).Ok,"Beet für Saatnummern");Drain();  // ↳ Verwendet eine einzige zusammenhängende Fläche ohne Nachbarbeete.
        var bed=V.S.Sites.Single(b=>b.Kind=="bed");var centre=WorldView.Locate(bed);  // ↳ Führt auch die Kamera auf den echten Beetmittelpunkt.
        int font=Desk.Text;bool still=Desk.Still,contrast=Desk.Contrast;  // ↳ Bewahrt die Einstellungen für die übrigen Prüfungen.
        Desk.Text=120;Desk.Still=true;Desk.Contrast=true;  // ↳ Prüft die ruhige kontrastreiche Darstellung mit größerer Schrift.
        var marks=Ui.SeedSight=new();  // ↳ Erfasst die tatsächliche Zeichenfolge für genau ein Beet.
        try{  // ↳ Gibt die Messhilfe auch nach einem fehlerhaften Klick wieder frei.
            World.Focus(centre,12);World.Pitch=1.23f;World.Yaw=0;World.Camera(V,0,true);yield return 0;  // ↳ Stellt eine steile, auf das Beet gerichtete Ausgangsansicht her.
            Hit("Karte");yield return 0;Hit("Reife");yield return 0;yield return 0;  // ↳ Die Ebene soll den gesamten Entwurf über erhalten bleiben.
            Must(Overlay=="ready"&&marks.Any(m=>m.Number==0),"Prozentanzeige auf leerem Beet");  // ↳ Belegt die ursprüngliche Beschriftung vor dem Werkzeugwechsel.
            var aim=marks.Single(m=>m.Number==0).Area.GetCenter();  // ↳ Verwendet das gezeichnete Feld statt eines angenommenen Bildschirmpunkts.
            Hit("Saatgut");yield return 0;Hit("Radieschen");yield return 0;Hit("Punktsaat");yield return 0;  // ↳ Öffnet den regulären Punktentwurf.
            var before=ValleyStore.Encode(V);  // ↳ Ein bloßer Kameraschwenk darf weder Saat noch Zeit kosten.
            IEnumerable<int> Click(Vector2 p,bool remove=false){  // ↳ Löst einen richtigen Druck und das Loslassen über Godot aus.
                Must(GetViewport().GetVisibleRect().HasPoint(p)&&!Ui.Covered(p),"Freie Position für Saatnummer "+p);  // ↳ Schließt Klicks auf Bedienelemente aus.
                BrushEvent(p,true,remove);yield return 0;BrushEvent(p,false,remove);yield return 0;yield return 0;  // ↳ Nur der korrigierende Klick hält die Umschalttaste.
            }  // ↳ Ende der einzelnen Zeigereingabe.
            foreach(var f in Click(aim))yield return f;  // ↳ Legt die erste Nummer in die Mitte der früheren Beschriftung.
            Must(SeedPoints.Count==1&&marks.Any(m=>m.Number==1&&m.Area.HasPoint(aim)),"Erste Saatnummer am Klick");  // ↳ Der angezeigte Standort muss tatsächlich getroffen sein.
            var first=SeedPoints[0];var old=SeedScreen(bed,first)!.Value;  // ↳ Sichert Weltlage und alte Projektion getrennt.
            bool covered=marks.SkipWhile(m=>m.Number!=1).Any(m=>m.Number==0&&m.Area.HasPoint(old));  // ↳ Prüft, ob die später gezeichnete Prozentfläche die sichtbare Nummer verdeckt.
            void Wheel(bool turn){  // ↳ Leitet die reale Zoom- und Drehgeste an die Kamerasteuerung weiter.
                using var wheel=new InputEventMouseButton{Position=GetViewport().GetVisibleRect().GetCenter(),ButtonIndex=MouseButton.WheelUp,Factor=1,Pressed=true,ShiftPressed=turn};  // ↳ Dreht nur mit Umschalttaste.
                QaInput=true;try{_Input(wheel);}finally{QaInput=false;}  // ↳ Öffnet den Eingabeweg ausschließlich für dieses Ereignis.
            }  // ↳ Ende der Kamerageste.
            Wheel(false);yield return 0;Wheel(true);yield return 0;yield return 0;  // ↳ Ändert Zoom und Blickrichtung erst nach der ersten Wahl.
            Must(World.Distance<12&&World.Yaw!=0&&SeedScreen(bed,first)!.Value.DistanceTo(old)>1,"Saatpunkt nach Kameradrehung und Zoom");  // ↳ Verhindert eine rein rechnerische Prüfung ohne sichtbaren Ortswechsel.
            foreach(var p in new[]{new Vector3(1,0,2.8f),new Vector3(3,0,2.8f)}){  // ↳ Setzt zwei weitere Punkte im neuen Blickwinkel.
                foreach(var f in Click(World.Eye.UnprojectPosition(World.OnGround(p))))yield return f;  // ↳ Die Eingabe trifft die tatsächliche Erdoberfläche.
            }  // ↳ Ende der weiteren Punkte.
            Must(SeedPoints.Count==3&&SeedPoints[0]==first&&marks.Count(m=>m.Number>0)==3,"Drei Nummern nach Kamerafahrt");  // ↳ Auch die ursprüngliche Position ist noch vorhanden.
            var keep=SeedPoints.Skip(1).ToArray();var now=SeedScreen(bed,first)!.Value;  // ↳ Nimmt die neue Projektion als tatsächliches Korrekturziel.
            Must(marks.Single(m=>m.Number==1).Area.HasPoint(now),"Erste Nummer am neuen Bildschirmort");  // ↳ Weder Klick noch Zeichnung dürfen die alte Kamera verwenden.
            foreach(var f in Click(now,true))yield return f;  // ↳ Entfernt den ersten statt des zuletzt gesetzten Punkts.
            Must(SeedPoints.SequenceEqual(keep)&&Overlay=="ready"&&!V.Busy&&before.SequenceEqual(ValleyStore.Encode(V)),"Umschalt-Klick ohne Buchung");  // ↳ Beide übrigen Pflanzen behalten ihre Weltorte.
            Must(!covered&&!marks.Any(m=>m.Number==0),"Prozentanzeige überdeckt den aktiven Saatentwurf");  // ↳ Die Gegenprobe scheitert erst nach dem vollständigen Bedienweg.
            Hit("Punkte säen");Drain();yield return 0;Open("");yield return 0;  // ↳ Erst die bewusste Freigabe legt die Kultur für die Randprobe an.
            var tile=V.F.Find(bed.Id)!;tile.Age=tile.Definition.Days;  // ↳ Bereitet in der isolierten Probe einen eindeutig erntereifen Zustand vor.
            var anchor=World.OnGround(LivingAir.BloomCentre(bed)+Vector3.Up*.75f);  // ↳ Nimmt denselben Bezugspunkt wie die Reifekarte.
            float low=0,high=12,target=Ui.HeaderEdge+45;  // ↳ Hier passt eine Zahl nach oben, der Korb würde jedoch die Kopfzeile schneiden.
            for(int i=0;i<16;i++){  // ↳ Sucht die Kameralage unabhängig vom Seitenverhältnis.
                float step=(low+high)*.5f;World.Focus(centre+Vector3.Back*step,12);World.Yaw=0;World.Pitch=1.23f;World.Camera(V,0,true);  // ↳ Schiebt den Beetanker unter den oberen Rand.
                if(World.Eye.UnprojectPosition(anchor).Y>target)low=step;else high=step;  // ↳ Nähert sich dem gewünschten freien Abstand an.
            }  // ↳ Ende der Kamerasuche.
            yield return 0;yield return 0;  // ↳ Erlaubt das reguläre Neuzeichnen am Rand.
            Must(Math.Abs(World.Eye.UnprojectPosition(anchor).Y-target)<2&&marks.Any(m=>m.Number<0)&&marks.Any(m=>m.Number==0)&&  // ↳ Korb und Reifetext müssen wirklich gezeichnet worden sein.
                marks.All(m=>m.Area.Position.Y>=Ui.HeaderEdge),"Reifezeichen und Messwert unter der Kopfzeile");  // ↳ Kein Element darf die obere Bedienleiste verdecken.
            GD.Print("OK PUNKTSICHT · Reifekarte, drei Saatnummern, Kameradrehung und Zoom, Umschalt-Klick und Reifezeichen am oberen Rand · 120 % Schrift, Kontrast und ruhige Ansicht");  // ↳ Belegt die Einzelschritte und das Anzeigen des Korbs.
        }finally{Ui.SeedSight=null;Desk.Still=still;Desk.Text=font;Desk.Contrast=contrast;}  // ↳ Stellt die ursprünglichen Bedienwerte vollständig wieder her.
    }  // ↳ Ende der Kameraprobe.
    IEnumerable<int> MixedSeedChecks(){  // ↳ Prüft die automatische Teilung nach freier Wahl zweier Pflanzenarten.
        LoadWorld(Valley.Create(263));yield return 0;  // ↳ Startet ohne frühere Pflanzen oder Aufträge.
        Must(V.PrepareBeds([new(0,0),new(400,0),new(400,400),new(0,400)],PlotStyle.InkBed).Ok,"Freies Beet zur Mischsaat");Drain();  // ↳ Die Außenfläche hat noch keine Teilung.
        var parent=V.S.Sites.Single(s=>s.Kind=="bed");  // ↳ Merkt die gemeinsame Beetnummer für beide späteren Bereiche.
        if(V.F.Seeds.GetValueOrDefault("carrot")==0)Must(V.Buy("carrot").Ok,"Möhrensaat beschaffen");  // ↳ Verwendet die reguläre Saatgutversorgung.
        int radish=V.F.Seeds["radish"],carrot=V.F.Seeds["carrot"];  // ↳ Prüft die Reservierung für jede Kultur einzeln.
        World.Focus(new(2.2f,0,3.05f),15);World.Pitch=1.23f;World.Yaw=0;World.Camera(V,0,true);yield return 0;  // ↳ Hält die Eingabepunkte außerhalb der Seitenleiste.
        Hit("Saatgut");yield return 0;Hit("Radieschen");yield return 0;Hit("Punktsaat");yield return 0;  // ↳ Beginnt die freie Einzelwahl.
        IEnumerable<int> Place(int x,int z){  // ↳ Verwendet ungerasterte Weltorte in Zentimetern.
            var p=World.Eye.UnprojectPosition(World.OnGround(new(x/100f,0,z/100f)));  // ↳ Rechnet den tatsächlichen Bodenpunkt in die Zeigerposition um.
            Must(!Ui.Covered(p)&&GetViewport().GetVisibleRect().HasPoint(p),"Mischpunkt auf freier Weltfläche");  // ↳ Prüft den Bedienweg vor dem Klick.
            BrushEvent(p,true);yield return 0;BrushEvent(p,false);yield return 0;  // ↳ Die Welt erhält einen vollständigen Mausklick.
        }  // ↳ Ende von Place
        foreach(var f in Place(113,127))yield return f;  // ↳ Beginnt links oben mit dem ersten Radieschen.
        foreach(var f in Place(163,271))yield return f;  // ↳ Das zweite Radieschen liegt im unteren Bereich.
        Choose("pointcrop",Array.IndexOf(CropsList,"carrot"));yield return 0;  // ↳ Wechselt die Art im laufenden Entwurf.
        foreach(var f in Place(132,212))yield return f;  // ↳ Zwischen beiden Radieschen lässt sich keine gerade Trennlinie finden.
        Must(SeedPoints.Count==2&&SeedCultures.All(c=>c=="radish")&&MixedPreview==null&&!V.Busy,"Untrennbare Möhre verändert die Radieschen nicht");  // ↳ Eine Ablehnung darf nichts vormerken.
        V.F.Seeds["carrot"]=0;var scarce=ValleyStore.Encode(V);  // ↳ Nur die zweite Kultur ist vergriffen.
        foreach(var f in Place(283,317))yield return f;  // ↳ Der erste Möhrenpunkt bleibt trotz leerem Saatlager bearbeitbar.
        var labels=Ui.SeedLabels=new();  // ↳ Beobachtet die Nummern ab dem zweiten Punkt der zweiten Art.
        foreach(var f in Place(271,187))yield return f;  // ↳ Der zweite Ort schließt eine waagerechte Teilung aus.
        PlantOffset[] expected=[new(-87,-73),new(-37,71),new(83,117),new(71,-13)];  // ↳ Die vier Orte beziehen sich zunächst auf die gemeinsame Mitte.
        Must(SeedPoints.SequenceEqual(expected)&&SeedCultures.SequenceEqual(new[]{"radish","radish","carrot","carrot"})&&  // ↳ Verlangt die richtige Art pro Klick.
            MixedPreview is {Horizontal:false,Offset:2,FirstCrop:"radish",SecondCrop:"carrot"}&&!Ui.HasAction("Anzahl")&&V.F.Tiles.Count==1,  // ↳ Noch ist nur die vorgeschlagene Teilung sichtbar.
            "Zwei Arten mit senkrechter Vorschau ohne vorzeitige Teilung");  // ↳ Meldet eine Abweichung im Vorschauweg.
        Must(!Ui.HasAction("Punkte säen")&&Ui.HasAction("Saatbedarf"),"Mit fehlender Möhrensaat nur planen");  // ↳ Die erste Kultur kann nicht allein gebucht werden.
        Hit("Saatbedarf");yield return 0;Ui.AuditPremium();  // ↳ Beide Kulturen gemeinsam überblicken.
        foreach(var f in Place(305,290))yield return f;  // ↳ Ein Klick neben der Auskunft darf keinen weiteren Punkt setzen.
        KeyPress(Key.Z,true);yield return 0;  // ↳ Auch die Rücknahme bleibt auf den eigentlichen Entwurf beschränkt.
        Must(SeedPoints.SequenceEqual(expected)&&!Ui.HasAction("Punkte säen"),"Bedarf schützt die vier Punkte");  // ↳ Weder hinzufügen noch entfernen.
        Hit("Zum Entwurf");yield return 0;  // ↳ Zur gleichen Einteilung zurückkehren.
        Must(!V.SowMixedPoints(parent.Id,SeedCultures,SeedPoints).Ok&&ValleyStore.Encode(V).SequenceEqual(scarce),"Fehlende Saat bleibt ohne Teilung und Auftrag");  // ↳ Der Kern verweigert auch eine direkte Bestätigung.
        Hit("Saatbedarf");yield return 0;Hit("Zum Fachmarkt");yield return 0;yield return 0;  // ↳ Den tatsächlichen Wechsel zum Einkauf vornehmen.
        Must(HasWaitingPoints&&Ui.HasAction("Artikel carrot")&&V.PendingPurchase==null&&V.FreeSeed("carrot")==0,"Suche zeigt Möhrensaat ohne Kauf");  // ↳ Die fehlende Ware muss selbst ausgewählt werden.
        Hit("Artikel carrot");yield return 0;Hit("Auf die Liste");yield return 0;Hit("Marktkorb");yield return 0;  // ↳ Den Spieler eine einzelne Portion wählen lassen.
        decimal funds=V.F.Money;Hit("Fachmarkt bezahlen");yield return 0;  // ↳ Die Ware gehört bis zur Abholung nicht zum freien Saatlager.
        Must(V.F.Money<funds&&V.OrderedSeed("carrot")==1&&V.FreeSeed("carrot")==0,"Bezahlt und noch nicht frei");  // ↳ Einkaufsmenge und Zahlung abgleichen.
        decimal paid=V.F.Money;Hit("Abholung starten");Drain();yield return 0;  // ↳ Die Ware tatsächlich zum Hof transportieren.
        Open("");yield return 0;Hit("Saatgut");yield return 0;Ui.AuditPremium();  // ↳ Über die Saatwahl wieder einsteigen.
        Hit("Punktentwurf öffnen");yield return 0;yield return 0;  // ↳ Das Ziel mit dem aktuellen Bestand neu prüfen.
        carrot=V.FreeSeed("carrot");  // ↳ Nur die gekaufte und entladene Portion darf verfügbar sein.
        Must(carrot==1&&V.F.Money==paid&&!HasWaitingPoints&&Selected==parent.Id&&V.F.Tiles.Count==1&&!V.Busy,"Rückkehr zur Punktsaat ohne Doppelbuchung");  // ↳ Kein automatischer Auftrag bei der Rückkehr.
        GD.Print("OK PUNKTEINKAUF · Möhrensaat suchen, bezahlen und abholen, beide Arten am selben Beet, vier Punkte ohne zweite Buchung");  // ↳ Den Einkaufsweg von der bloßen Auskunft unterscheiden.
        World.Focus(new(2.2f,0,3.05f),15);World.Pitch=1.23f;World.Yaw=0;World.Camera(V,0,true);yield return 0;  // ↳ Für den folgenden Abstandsvergleich denselben Blickwinkel herstellen.
        Must(Ui.HasAction("Punkte säen")&&SeedPoints.SequenceEqual(expected),"Gleicher Entwurf nach Auffüllung");  // ↳ Beide Kulturen müssen gemeinsam ausführbar sein.
        GD.Print("OK PUNKTVORRAT · Einzelpunkt, Verteilung und Mischsaat vor Einkauf, Rückkehr mit Esc und Knopf, Freigabe nach Auffüllen");  // ↳ Den vollständigen Bedienweg im Prüfbericht ausweisen.
        yield return 0;var before=ValleyStore.Encode(V);  // ↳ Den Zustand nach der Abholung für die weiteren Gegenproben sichern.
        void Labels(params string[] names)=>Must(labels.SequenceEqual(names),"Gezeichnete Saatnummern · "+string.Join(", ",labels));  // ↳ Prüft auch die Reihenfolge bei wechselnden Kulturen.
        Labels("A1","A2","B1","B2");  // ↳ Sichtbare und fachliche Nummern bleiben je Kultur getrennt.
        Must(SeedSpacingA is {Crop:"radish",Count:2,ClosestCm:>0}&&SeedSpacingB is {Crop:"carrot",Count:2,ClosestCm:>0},"Zwei eigene Mindestabstände");  // ↳ Ausschließlich die jeweils eigenen Wurzeln beeinflussen die Vorausschau.
        Ui.AuditPremium();  // ↳ Auch mit zwei Abstandszeilen bleiben die Bedienelemente erreichbar.
        foreach(var f in Place(271,187))yield return f;  // ↳ Versucht am Ort von B2 eine dritte Möhre.
        Must(PointSeedIssue.Contains("B2 und B3")&&PointSeedIssue.Contains("cm")&&SeedPoints.SequenceEqual(expected)&&  // ↳ Nennt die sichtbare Nummer und den abgelehnten neuen Punkt.
            Ui.HasAction("Punkte säen"),"Möhrenabstand und gültiger Entwurf · "+PointSeedIssue);  // ↳ Der letzte gültige Entwurf bleibt verfügbar.
        Hit("Punkt zurück");yield return 0;yield return 0;Labels("A1","A2","B1");  // ↳ Entfernt den letzten angenommenen Punkt von B.
        Hit("Punkt zurück");yield return 0;yield return 0;Labels("1","2");  // ↳ Bei nur einer Kultur entfallen beide Buchstaben.
        Hit("Punkt zurück");yield return 0;yield return 0;Labels("1");  // ↳ Nimmt auch das zweite Radieschen zurück.
        foreach(var f in Place(283,317))yield return f;  // ↳ Beginnt den zweiten Bereich erneut vor dem zweiten Radieschen.
        Choose("pointcrop",Array.IndexOf(CropsList,"radish"));yield return 0;  // ↳ Wechselt für den dritten Klick zurück zur ersten Art.
        foreach(var f in Place(163,271))yield return f;  // ↳ Fügt das Radieschen wieder am ursprünglichen Ort ein.
        yield return 0;Labels("A1","B1","A2");  // ↳ Zählt nach Bereich und belässt die Klickreihenfolge.
        foreach(var f in Place(163,271))yield return f;  // ↳ Prüft den entsprechenden Fehler auch für Bereich A.
        Must(PointSeedIssue.Contains("A2 und A3")&&SeedPoints.Count==3,"Radieschenabstand · "+PointSeedIssue);  // ↳ Der dritte Klick von A steht nicht für den dritten Punkt der Gesamtfolge.
        Hit("Punkt zurück");yield return 0;yield return 0;Labels("A1","B1");  // ↳ Entfernt A2 und lässt die Möhre B1 stehen.
        Hit("Punkt zurück");yield return 0;yield return 0;Labels("1");  // ↳ Entfernt jetzt B1 und behält das erste Radieschen.
        foreach(var f in Place(163,271))yield return f;  // ↳ Stellt die bisherige Reihenfolge für die anschließende Ernteprobe wieder her.
        Choose("pointcrop",Array.IndexOf(CropsList,"carrot"));yield return 0;  // ↳ Wählt wieder die zweite Kultur.
        foreach(var f in Place(283,317))yield return f;  // ↳ Setzt die erste Möhre zurück.
        foreach(var f in Place(271,187))yield return f;  // ↳ Setzt die zweite Möhre zurück.
        yield return 0;Labels("A1","A2","B1","B2");Ui.SeedLabels=null;  // ↳ Beendet die Aufzeichnung nach Wiederherstellung.
        Must(expected.SequenceEqual(SeedPoints)&&before.SequenceEqual(ValleyStore.Encode(V)),"Nummernwechsel ohne Buchung oder Teilung");  // ↳ Prüft alle Positionen und den gesamten Hofzustand.
        GD.Print("OK WURZELVORSCHAU · 16 cm bei 14 cm Mindestabstand, 43 % bei Reife, Rücknahme, zwei Arten getrennt ohne Buchung");  // ↳ Messwert, Risiko und Buchung getrennt belegen.
        GD.Print("OK MISCHNUMMERN · A1 A2 B1 B2, beide Abstandsmeldungen, wechselnde Reihenfolge und Rücknahme ohne Buchung");  // ↳ Meldet nur die abgeschlossene Vorschauprobe.
        Choose("pointcrop",Array.IndexOf(CropsList,"chive"));yield return 0;  // ↳ Versucht eine dritte Art im selben Durchgang.
        foreach(var f in Place(327,89))yield return f;  // ↳ Ein freier Ort allein ist keine Erlaubnis für eine weitere Art.
        Must(SeedPoints.SequenceEqual(expected)&&MixedPreview!=null&&Ui.HasAction("Punkte säen")&&  // ↳ Die letzte erlaubte Mischung bleibt erhalten.
            V.FreeSeed("radish")==radish&&V.FreeSeed("carrot")==carrot&&!V.Busy,"Dritte Art ohne Verlust oder Teilbuchung abgelehnt");  // ↳ Noch wurde keine Portion reserviert.
        Hit("Punkte säen");yield return 0;  // ↳ Bestätigt die beiden tatsächlich gezeigten Kulturen.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;  // ↳ Unterbricht die Arbeitsfolge vor der ersten fertigen Aussaat.
        Must(V.Player.Jobs.Count==2&&V.FreeSeed("radish")==radish-1&&V.FreeSeed("carrot")==carrot-1,"Beide Punktaufträge nach Laden");Drain();  // ↳ Ein Auftrag je Teilfläche mit eigener Reservierung.
        var left=V.At(new(1,1))!;var right=V.At(new(2,1))!;  // ↳ Ermittelt die beiden Teilflächen über die Spielkarte.
        Must(left.Id!=right.Id&&left.BedNumber==parent.Id&&right.BedNumber==parent.Id&&V.F.Tiles.Count==2,"Ein Außenbeet mit zwei selbständigen Kulturen");  // ↳ Prüft die gemeinsame Herkunft.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;  // ↳ Prüft die getrennte Pflege am geladenen, noch wachsenden Bestand.
        Must(V.S.Water.Need(V.F.Find(left.Id)!)>0,"Radieschen benötigen vor der Reife Wasser");  // ↳ Reife Pflanzen haben keinen Gießbedarf mehr.
        int dry=V.Game.Moisture(V.F.Find(right.Id)!);  // ↳ Erfasst den Zustand der nicht gewählten Fläche.
        Hit("Gießen");yield return 0;Plot(1,1);Drain();yield return 0;  // ↳ Pflegt nur den linken Bereich über das normale Werkzeug.
        Must(V.Game.Wet(V.F.Find(left.Id)!)&&V.Game.Moisture(V.F.Find(right.Id)!)==dry,"Getrennte Bewässerung der Mischpunkte");  // ↳ Die rechte Hälfte bleibt unberührt.
        foreach(var t in V.F.Tiles)t.Age=t.Definition.Days;  // ↳ Zeigt die reifen Modelle, das reguläre Wachstum läuft in der Kernprobe.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;  // ↳ Erzeugt die Pflanzengrafik aus beiden gespeicherten Kulturen.
        void Roots(int id,string crop,int start){  // ↳ Prüft die Weltorte unabhängig vom geänderten Mittelpunkt jeder Teilfläche.
            var part=V.By(id)!;var tile=V.F.Find(id)!;  // ↳ Holt die geladenen Daten der betreffenden Kultur.
            Must(tile.Crop==crop&&tile.SpotCount==2,"Zwei Pflanzen der gewählten Kultur "+crop);  // ↳ Prüft die Zuordnung vor dem Zugriff auf die Grafik.
            using var batch=World.CropLayer(id).SurfaceGetArrays(0);  // ↳ Liest die Wurzelorte aus dem sichtbaren Modell.
            var pivots=System.Runtime.InteropServices.MemoryMarshal.Cast<byte,Half>(batch[(int)Mesh.ArrayType.Custom0].AsByteArray().AsSpan()).ToArray();  // ↳ Liest pro Scheitelpunkt die zwei lokalen Koordinaten.
            var roots=new HashSet<PlantOffset>();  // ↳ Fasst die vielen Scheitelpunkte derselben Wurzel zusammen.
            for(int i=0;i<pivots.Length;i+=2)roots.Add(PlantOffset.At(new System.Numerics.Vector2((float)pivots[i],(float)pivots[i+1])+part.Form!.Centre-parent.Form!.Centre));  // ↳ Rechnet auf den ursprünglichen Bezugspunkt zurück.
            Must(roots.SetEquals(expected.Skip(start).Take(2)),"Weltorte der Mischkultur erhalten · "+crop);  // ↳ Der neue Beetmittelpunkt darf keine Wurzel versetzen.
        }  // ↳ Ende von Roots
        Roots(left.Id,"radish",0);Roots(right.Id,"carrot",2);  // ↳ Beide Kulturen müssen nach dem Laden am geklickten Ort stehen.
        Open("");yield return 0;Hit("Ernten");yield return 0;Plot(1,1);Drain();yield return 0;  // ↳ Erntet ausschließlich die Radieschen.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;  // ↳ Baut das nun halb leere Beet erneut auf.
        Must(V.F.Find(left.Id)!.Crop==""&&V.S.Lots.Any(l=>l.K=="radish")&&!V.S.Lots.Any(l=>l.K=="carrot"),"Nur die Radieschen wurden eingelagert");  // ↳ Keine verfrühte zweite Ernte.
        Roots(right.Id,"carrot",2);  // ↳ Die Modellwurzeln der Möhren bleiben erhalten.
        Hit("Ernten");yield return 0;Plot(2,1);Drain();yield return 0;  // ↳ Erntet die verbliebene Kultur getrennt.
        Must(V.F.Find(right.Id)!.Crop==""&&V.S.Lots.Any(l=>l.K=="carrot")&&V.F.Seeds["radish"]==radish-1&&V.F.Seeds["carrot"]==carrot-1,"Möhren geerntet und beide Saatmengen einmal verbraucht");  // ↳ Prüft die abschließende Buchung.
        GD.Print("OK MISCHPUNKTE · automatische Teilung, abgelehnte Klicks, beide Modelle am Weltort, Einzelpflege und zwei Ernten nach Laden");  // ↳ Bestätigt die vollständige Bedienfolge.
    }  // ↳ Ende von MixedSeedChecks
}  // ↳ Ende des Prüfbereichs
