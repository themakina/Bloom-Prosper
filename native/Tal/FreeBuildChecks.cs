using Godot;  // ↳ Sendet die Eingaben über das normale Spielfenster.
namespace Tal;  // ↳ Prüft die Bedienung gemeinsam mit den übrigen Spielproben.

public partial class Main  // ↳ Verwendet die echte Kamera, Bauleiste und Welt.
{  // ↳ Beginn der freien Bauprobe.
    IEnumerable<int> FreeBuildChecks(){  // ↳ Prüft Weltklick, Kollision, Rasterwahl und Kurvenenden.
        LoadWorld(Valley.Create(263));V.F.Money=500;  // ↳ Verwendet denselben Garten wie die Abstandsprobe im Kern.
        World.Focus(new(1,0,3),23);World.Pitch=1.15f;World.Yaw=0;World.Camera(V,0,true);yield return 0;  // ↳ Richtet die Kamera auf beide Bauplätze aus.
        void MouseAt(float x,float z,bool down){  // ↳ Verwandelt eine bekannte Bodenposition in eine tatsächliche Mauseingabe.
            var p=World.Eye.UnprojectPosition(World.OnGround(new(x,0,z)));  // ↳ Folgt der Höhe des Geländes.
            Must(!Ui.Covered(p),"Freier Baupunkt außerhalb der Leiste");  // ↳ Verhindert einen versehentlichen Menüklick.
            QaInput=true;  // ↳ Schaltet die kontrollierte Eingabe ein.
            try{_Input(new InputEventMouseButton{Position=p,ButtonIndex=MouseButton.Left,Pressed=down});}  // ↳ Sendet Drücken oder Loslassen ohne Zusatztaste.
            finally{QaInput=false;}  // ↳ Gibt die Eingabe auch bei einer Abweichung zurück.
        }  // ↳ Ende der Bedienhilfe.
        Hit("Bauen");yield return 0;Hit("Hofstand");yield return 0;  // ↳ Öffnet den Katalog ohne ausdrückliche Wahl von Frei.
        Must(FreeLocation,"Freie Platzierung ab der ersten Auswahl");  // ↳ Die Standardeinstellung darf kein Raster erzwingen.
        MouseAt(.2f,3.35f,true);MouseAt(.2f,3.35f,false);yield return 0;  // ↳ Trifft eine Position abseits jeder Feldmitte.
        Must(Anchor==new Cell(0,3)&&Pivot==new FinePoint(20,35),"Erster Weltklick ohne Einrasten");  // ↳ Vergleicht beide Achsen mit der angeklickten Stelle.
        Hit("Platzieren");yield return 0;  // ↳ Baut den ersten Stand über die sichtbare Schaltfläche.
        MouseAt(3.19f,3.35f,true);MouseAt(3.19f,3.35f,false);yield return 0;  // ↳ Führt den zweiten Stand einen Zentimeter in die Wand.
        Must(Anchor!=null&&!SiteCheck(Proposed(Anchor.Value)).Ok&&V.F.Money==432,"Überschneidung ohne zweite Zahlung");  // ↳ Der Entwurf bleibt korrigierbar.
        KeyPress(Key.Right,true);yield return 0;  // ↳ Schiebt den Stand genau bis an die gemeinsame Kante.
        Must(Pivot==new FinePoint(20,35)&&SiteCheck(Proposed(Anchor!.Value)).Ok,"Ein Zentimeter schafft Platz");  // ↳ Verlangt eine neu bewertete Vorschau.
        Hit("Platzieren");yield return 0;  // ↳ Bestätigt den korrigierten Standort.
        Must(V.F.Money==364&&V.At(new(0,3))?.Kind=="stand"&&V.At(new(3,3))?.Kind=="stand","Zwei angrenzende Stände");  // ↳ Prüft die getrennte Buchung.
        Hit("Raster");yield return 0;Must(!FreeLocation,"Raster auf Wunsch");  // ↳ Die optionale Ausrichtung bleibt verfügbar.
        LoadWorld(Valley.Create(263));  // ↳ Zeichnet auf derselben Wiese ohne Bauhindernisse.
        World.Focus(new(0,0,2),26);World.Pitch=1.15f;World.Yaw=0;World.Camera(V,0,true);yield return 0;  // ↳ Richtet die Ansicht auf den Wegeverlauf.
        Hit("Bauen");yield return 0;Hit("Kiesweg");yield return 0;Hit("Gerade");yield return 0;  // ↳ Startet ohne Raster und vergleicht dieselbe Geste in beiden Modi.
        decimal balance=V.F.Money;  // ↳ Erfasst das Geld vor der ersten Vorschau.
        MouseAt(-2.78f,1.31f,true);MouseAt(2.22f,1.31f,false);yield return 0;  // ↳ Zeichnet fünf Meter mit einem Meter Breite.
        var direct=ArcPreview;  // ↳ Vergleicht die erste freie Vorschau mit der Rückkehr vom Raster.
        Must(PrecisePath&&RoadOK&&direct?.Layout().Length==5&&ActivePhase()?.Valid==true,"Fünf freie Meter · "+RoadHint);  // ↳ Der Entwurf lässt sich unabhängig von den Feldgrenzen vormerken.
        Hit("Raster");yield return 0;  // ↳ Schaltet auf die bisherige Abrechnung ganzer Meter um.
        Must(!PrecisePath&&ArcPreview==null&&RoadPreview.Count==6&&V.F.Money==balance,"Sechs Rasterfelder ohne Kauf");  // ↳ Behält beide Endfelder der Rasterstrecke.
        Hit("Frei");yield return 0;  // ↳ Kehrt zu den ursprünglichen Mauspunkten zurück.
        Must(ArcPreview==direct&&RoadOK,"Freie Enden nach Rasterwechsel");  // ↳ Die Enden bleiben erhalten.
        Hit("Strecke bauen");yield return 0;  // ↳ Kauft den freigegebenen geraden Weg.
        Must(V.F.Money==balance-5&&ValleyStore.Decode(ValleyStore.Encode(V)).At(new(0,1))?.Arc==direct,"Preis und Lage der freien Geraden");  // ↳ Bezahlt exakt fünf Quadratmeter.
        Hit("Bau zurücknehmen");yield return 0;  // ↳ Gibt Platz und Kaufpreis vor der Kurvenprobe zurück.
        Must(V.F.Money==balance,"Vollständige Rücknahme der Geraden");  // ↳ Kontrolliert die Kasse vor dem nächsten Bau.
        Hit("Radius");yield return 0;  // ↳ Aktiviert die Kreisbogenfunktion.
        MouseAt(-3.78f,1.31f,true);MouseAt(4.22f,1.31f,false);yield return 0;  // ↳ Zeichnet acht Meter mit zwei versetzten Wegenden.
        var planned=ArcPreview;  // ↳ Hält die im Spiel gezeigte Kurve fest.
        Must(RoadOK&&planned?.Ends==new PathEnds(new(22,31),new(22,31)),"Freie Wegenden · "+RoadHint);  // ↳ Prüft beide Mauspunkte auch westlich der Nullachse.
        Hit("Vormerken");yield return 0;  // ↳ Legt einen wiederverwendbaren Plan an.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;  // ↳ Prüft das Speicherformat außerhalb des laufenden Entwurfs.
        Hit("Bauen");yield return 0;Hit("Phase öffnen");yield return 0;  // ↳ Holt den Plan wieder in die Welt.
        Must(ArcPreview==planned&&RoadOK,"Bogen nach dem Laden");  // ↳ Verlangt identische Enden und einen gültigen Verlauf.
        Hit("Strecke bauen");yield return 0;  // ↳ Führt die normale Bestellung aus.
        var loaded=ValleyStore.Decode(ValleyStore.Encode(V));  // ↳ Lädt diesmal den fertig gebauten Weg.
        Must(planned!.Layout().Tiles.Keys.All(c=>loaded.At(c)?.Arc==planned),"Freier Weg nach Neustart");  // ↳ Vergleicht jedes belegte Teilstück mit der Vorschau.
        GD.Print("OK FREIBAU · freie Mausklicks, 1 cm bis zur Wand, Gerade, freiwilliges Raster, Bogenenden und Bauphase nach Laden");  // ↳ Markiert die abgeschlossene Spielprobe.
    }  // ↳ Ende der freien Bauprobe.
}  // ↳ Ende des Testteils.
