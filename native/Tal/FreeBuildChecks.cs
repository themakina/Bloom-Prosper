using Godot;  // ↳ Sendet die Eingaben über das normale Spielfenster.
namespace Tal;  // ↳ Prüft die Bedienung gemeinsam mit den übrigen Spielproben.

public partial class Hud  // ↳ Liest für die Bedienprobe nur die gewählten Beetnummern.
{
    internal int ComparedDensitySite=>densitySite;  // ↳ Der Dichtevergleich ändert noch keinen Auftrag.
    internal int SoleCarePoint=>carePoints.Count==1?carePoints[0]:0;  // ↳ Genau ein markierter Pflegebereich muss zum Treffer passen.
}

public partial class Main  // ↳ Verwendet die echte Kamera, Bauleiste und Welt.
{  // ↳ Beginn der freien Bauprobe.
    IEnumerable<int> FineHitChecks(){  // ↳ Zwei disjunkte Grundflächen teilen dieselbe Meterzelle in beiden Baureihenfolgen.
        foreach(bool lampFirst in new[]{false,true}){  // ↳ Die Reihenfolge in der Objektliste darf keinen Treffer entscheiden.
            var farm=Valley.Create(263);var shared=new Cell(0,3);  // ↳ Der Mittelpunkt der Leuchte liegt am linken Rand dieser Zelle.
            Site Light(int x)=>new(0,"lamp",shared,0,0){Pivot=new FinePoint(x,50)};  // ↳ Eine Leuchte beansprucht einen Meter um ihre wirkliche Mitte.
            if(lampFirst)Must(farm.BuildSite(Light(10)).Ok,"Leuchte vor dem Beet");  // ↳ Ihr rechter Rand liegt bei 60 Zentimetern.
            Must(farm.PrepareBeds([new(80,300),new(280,300),new(280,400),new(80,400)],PlotStyle.InkBed).Ok,"Freies Beet ab 80 Zentimetern");  // ↳ Lässt zwanzig Zentimeter freien Boden zwischen Leuchte und Erde.
            farm.Advance(100);  // ↳ Führt den echten Auftrag zum Anlegen des Beetes aus.
            Must(!farm.Busy&&farm.F.Tiles.Count==1&&farm.Order("walk",farm.Home.Door).Ok,"Beet vor der Auswahl fertigstellen");  // ↳ Die Spielfigur verlässt den Prüfausschnitt.
            farm.Advance(100);  // ↳ Die Auswahl gilt jetzt den Objekten und keinem Gespräch.
            if(!lampFirst)Must(farm.BuildSite(Light(10)).Ok,"Leuchte nach dem Beet");  // ↳ Prüft den umgekehrten Ablauf mit demselben Abstand.
            var lamp=farm.S.Sites.Single(b=>b.Kind=="lamp"&&b.Owner==0);  // ↳ Prüft die echte versetzbare Leuchte.
            Must(farm.CheckSite(Light(30),lamp.Id).Ok&&!farm.CheckSite(Light(31),lamp.Id).Ok,"Randkontakt und ein Zentimeter Überschneidung");  // ↳ Eine genaue Kante ist zulässig, ein Zentimeter im Beet nicht.
            LoadWorld(ValleyStore.Decode(ValleyStore.Encode(farm)));Open("");  // ↳ Benutzt die unveränderte gespeicherte Geometrie.
            var bed=V.S.Sites.Single(b=>b.Kind=="bed"&&b.Owner==0);  // ↳ Unterscheidet den Beetanker vom getroffenen Randstreifen.
            Must(bed.Has(shared)&&bed.At!=shared&&V.At(shared)?.Id==lamp.Id,"Leuchte und Beet teilen einen Meter");  // ↳ Eine reine Zellabfrage würde hier die Leuchte liefern.
            World.Focus(new(.5f,0,3.5f),9);World.Pitch=1.28f;World.Yaw=0;World.Camera(V,0,true);World.Display(V,0,true);yield return 0;  // ↳ Richtet die echte Kamera auf beide Seiten des schmalen Zwischenraums.
            Vector2 Point(float x)=>World.Eye.UnprojectPosition(World.OnGround(new(x,0,3.5f)));  // ↳ Misst den Bildschirmort von der tatsächlichen Bodenhöhe aus.
            var land=World.GetChildren().OfType<Landscape>().Single();  // ↳ Liest die aktive Wiese nach dem Laden für beide Baufolgen.
            Must(land.SharedGrassCheck(),"Runder Lampenfuß, freie Graslücke und Beet im selben Meter");  // ↳ Prüft die sichtbare Bodenbelegung zusätzlich zu den Treffern.
            var earth=Point(.92f);var bulb=Point(.1f);var gap=Point(.7f);  // ↳ Alle drei Ziele liegen in derselben Zelle.
            Must(ToCell(gap,out var miss)==shared&&miss==null,"Freier Boden neben der Leuchte");  // ↳ Keine Auswahl nur aufgrund eines gemeinsam berührten Meters.
            Must(ToCell(earth,out var plant)==shared&&plant?.Id==bed.Id&&ToCell(bulb,out var light)==shared&&light?.Id==lamp.Id,"Getrennte Sichttreffer");  // ↳ Prüft Objekt und unveränderte Bodenkoordinate gemeinsam.
            void ClickObject(Vector2 point,MouseButton button,bool twice=false){  // ↳ Sendet die normalen Druck- und Loslassereignisse des Spielfensters.
                Must(!Ui.Covered(point),"Objekt unter einer Bedienfläche");QaInput=true;  // ↳ Kein Zugriff durch geöffnete Leisten.
                try{  // ↳ Der Test darf den Eingabeschutz nicht dauerhaft aufheben.
                    foreach(bool down in new[]{true,false})_Input(new InputEventMouseButton{Position=point,ButtonIndex=button,Pressed=down,DoubleClick=down&&twice});  // ↳ Nur der Druck trägt das Doppelklickmerkmal.
                }finally{QaInput=false;}  // ↳ Beendet die künstliche Eingabe.
            }
            ClickObject(bulb,MouseButton.Left);Must(Panel=="info"&&Selected==lamp.Id,"Leuchte anklicken");Open("");yield return 0;  // ↳ Die Leuchte bleibt trotz benachbarter Erde zugänglich.
            ClickObject(earth,MouseButton.Left);Must(Panel=="info"&&Selected==bed.Id,"Beet am freien Rand anklicken");Open("");yield return 0;  // ↳ Prüft den Inspektor ohne Kamerasprung.
            ClickObject(earth,MouseButton.Right);Must(Panel=="context"&&Selected==bed.Id,"Beetmenü am freien Rand");Open("");yield return 0;  // ↳ Der Rechtsklick öffnet das passende Objektmenü.
            Hit("Saatgut");yield return 0;Hit("Radieschen");yield return 0;  // ↳ Beginnt mit der normalen Reihensaat ohne vorgewähltes Beet.
            int stock=V.FreeSeed("radish");  // ↳ Der tatsächliche Bestand muss einen gültigen Klick erlauben.
            string order=lampFirst?"Leuchte zuerst":"Beet zuerst";  // ↳ Unterscheidet die beiden geladenen Baufolgen im Fehlerbericht.
            Must(stock>0&&!V.Busy&&Tool=="sow"&&!PointSeedsActive,"Reihensaat verfügbar · "+order);  // ↳ Ein gesperrtes Werkzeug wäre keine belastbare Gegenprobe.
            ClickObject(gap,MouseButton.Left);  // ↳ Klickt zehn Zentimeter neben der Erde in den freien Zwischenraum.
            Must(!V.Busy&&V.FreeSeed("radish")==stock,"Freie Lücke löst Reihensaat aus · "+order);  // ↳ Ein berührter Bodenmeter ist noch kein Beettreffer.
            ClickObject(bulb,MouseButton.Left);  // ↳ Die Leuchte steht im selben Meter wie der Beetstreifen.
            Must(!V.Busy&&V.FreeSeed("radish")==stock,"Leuchte löst Reihensaat aus · "+order);  // ↳ Die sichtbare Leuchte ist keine Saatfläche.
            MouseAt(gap);MouseAt(earth,false);MouseAt(earth);MouseAt(gap,false);  // ↳ Prüft beide Richtungen des Abrutschens im selben Meter.
            Must(!V.Busy&&V.FreeSeed("radish")==stock&&Drag==null,"Wechsel im Randmeter löst Saat aus · "+order);  // ↳ Weder Druck noch Loslassen allein gelten als sicherer Klick.
            ClickObject(earth,MouseButton.Left);  // ↳ Auf der Erde selbst muss der gleiche Auftrag funktionieren.
            Must(V.Player.Jobs.Count==1&&V.Player.Jobs[0].Tool=="sow"&&V.Player.Jobs[0].Id==bed.Id&&V.FreeSeed("radish")==stock-1,"Reihensaat am echten Rand · "+order);  // ↳ Nur dieses Beet erhält eine Vormerkung.
            V.Cancel();  // ↳ Beendet die einzelne Vormerkung vor der Kontrolle der Flächenauswahl.
            var inside=Point(1.35f);  // ↳ Die Erde führt im nächsten Bodenmeter weiter.
            Must(!Ui.Covered(inside)&&ToCell(inside) is {} next&&next!=shared&&bed.Has(next),"Zweiter Bodenmeter · "+order);  // ↳ Beide Enden der Geste sind erreichbar.
            MouseAt(earth);MouseAt(inside,false);  // ↳ Eine echte Fläche darf durch den Einzelklickschutz nicht verloren gehen.
            Must(V.Player.Jobs.Count==1&&V.Player.Jobs[0].Id==bed.Id&&V.FreeSeed("radish")==stock-1,"Flächensaat über den Rand · "+order);  // ↳ Auch mehrere berührte Meter ergeben nur einen Auftrag je Beet.
            V.Cancel();Must(!V.Busy&&V.FreeSeed("radish")==stock,"Vorrat nach Abbruch · "+order);  // ↳ Stellt den Ausgangsbestand für den bisherigen Punktversuch wieder her.
            Hit("Dichtewirkung");yield return 0;  // ↳ Prüft danach unverändert die Vergleichsansicht.
            ClickObject(bulb,MouseButton.Left);yield return 0;Must(Ui.ComparedDensitySite==0,"Leuchte ist kein Dichtevergleich");  // ↳ Der Nachbar in derselben Zelle darf nicht mitgewählt werden.
            ClickObject(earth,MouseButton.Left);yield return 0;Must(Ui.ComparedDensitySite==bed.Id,"Dichtevergleich am Beetrand");  // ↳ Der Vergleich nutzt die tatsächliche Beetfläche.
            Hit("Zur Saatwahl");yield return 0;Hit("Punktsaat");yield return 0;  // ↳ Wechselt aus der reinen Vergleichsansicht zum einzelnen Saatpunkt.
            int available=V.FreeSeed("radish");  // ↳ Die Vorschau darf noch keine Portion reservieren.
            ClickObject(gap,MouseButton.Left);yield return 0;Must(PointSeedBed==0&&SeedPoints.Count==0,"Keine Saat im Zwischenraum");  // ↳ Eine leere Stelle bleibt trotz gemeinsamer Zelle frei.
            var seed=World.Eye.UnprojectPosition(World.OnGround(new(.92f,0,3.5f))+Vector3.Up*Architecture.BedLift(bed));  // ↳ Projiziert wie bei der freien Punktsaat auf die Beetoberfläche.
            ClickObject(seed,MouseButton.Left);yield return 0;  // ↳ Setzt einen Punkt zwölf Zentimeter vom freien Rand.
            var offset=PlantOffset.At(new System.Numerics.Vector2(.92f,3.5f)-bed.Form!.Centre);  // ↳ Die Position bleibt relativ zum echten Beetmittelpunkt erhalten.
            Must(PointSeedBed==bed.Id&&SeedPoints.Count==1&&SeedPoints[0]==offset&&!V.Busy&&V.FreeSeed("radish")==available,"Punktsaat ohne Raster oder Vorabbuchung");  // ↳ Prüft Beet, Zentimeter und Vorrat gemeinsam.
            Hit("Punkte säen");yield return 0;Drain();  // ↳ Erst die Freigabe verbraucht eine Portion.
            Must(V.F.Find(bed.Id) is {Crop:"radish",SpotCount:1}&&V.FreeSeed("radish")==available-1,"Eine Pflanze im gewählten Beet");  // ↳ Das falsche Objekt in derselben Zelle bleibt unberührt.
            V.F.Find(bed.Id)!.Weed=true;SwitchTool("weed");yield return 0;  // ↳ Das bewachsene Beet ist für einen unmittelbaren Jätauftrag bereit.
            World.Focus(new(.5f,0,3.5f),9);World.Pitch=1.28f;World.Yaw=0;World.Camera(V,0,true);World.Display(V,0,true);yield return 0;  // ↳ Stellt die exakt gleiche Kameralage nach der Aussaat wieder her.
            ClickObject(Point(.7f),MouseButton.Left);ClickObject(Point(.1f),MouseButton.Left);  // ↳ Weder die Lücke noch das Nachbarobjekt sind eine Pflegefläche.
            Must(!V.Busy&&V.F.Find(bed.Id)!.Weed,"Jäten außerhalb der Erde · "+order);  // ↳ Ein unerwünschter Auftrag fällt vor seiner Ausführung auf.
            ClickObject(Point(.92f),MouseButton.Left);  // ↳ Das Jäten bleibt auf der schmalen Beetkante möglich.
            Must(V.Player.Jobs.Count==1&&V.Player.Jobs[0].Tool=="weed"&&V.Player.Jobs[0].Id==bed.Id,"Jäten am freien Beetrand · "+order);  // ↳ Der direkte Griff und der Pflegepunkt müssen dieselbe Kennung liefern.
            V.Cancel();Hit("Pflegepunkte");yield return 0;  // ↳ Überlässt die unveränderte Pflanze der bisherigen Punktauswahl.
            World.Focus(new(.5f,0,3.5f),9);World.Pitch=1.28f;World.Yaw=0;World.Camera(V,0,true);World.Display(V,0,true);yield return 0;  // ↳ Stellt nach dem Auftrag den vorherigen Bildausschnitt wieder her.
            ClickObject(bulb,MouseButton.Left);yield return 0;Must(!Ui.HasAction("Auswahl prüfen"),"Keine Pflege an der Leuchte");  // ↳ Ein Klick auf das Modell darf das Beet nicht markieren.
            ClickObject(earth,MouseButton.Left);yield return 0;  // ↳ Markiert den schmalen Beetstreifen neben der Leuchte.
            Must(Ui.SoleCarePoint==bed.Id&&Ui.HasAction("Auswahl prüfen")&&!V.Busy&&V.F.Find(bed.Id)!.Weed,"Nur das getroffene Beet zur Pflege vorgemerkt");  // ↳ Keine Arbeit vor der Freigabe.
            Hit("Punkte verwerfen");yield return 0;  // ↳ Ohne Übergabe an die Morgenrunde bleibt das Beet unangetastet.
            Must(!Ui.PickingCare&&Tool=="look"&&Panel=="","Zurück in der Objektauswahl");  // ↳ Ein Folgegriff darf keinen weiteren Pflegepunkt setzen.
            earth=Point(.92f);  // ↳ Nach möglicher Kamerafahrt dieselbe Bodenstelle neu projizieren.
            Must(PointTarget(earth)?.Id==bed.Id,"Nach der Pflege denselben Beetrand treffen");  // ↳ Die eigene Aussaat verdeckt das Beet nicht.
            ClickObject(earth,MouseButton.Left);yield return 0;  // ↳ Erst der zweite Weltklick trägt das Doppelklickmerkmal, der vorangehende Abbruch gehört zum Fenster.
            ClickObject(earth,MouseButton.Left,true);Must(Panel=="info"&&Selected==bed.Id&&World.Pitch<.8f,"Doppelklick auf den Beetrand");  // ↳ Der Doppelklick zentriert ebenfalls das richtige Objekt.
        }
        GD.Print("OK SOCKELGRAS · Lampenfuß, freie Graslücke und Beet in beiden Baufolgen nach Laden");  // ↳ Belegt die Maskenwerte unabhängig von der Eingabe.
        GD.Print("OK FEINTREFFER · Leuchte, freier Boden und Beetrand in einem Meter, beide Baufolgen, Randkontakt, Laden, drei Klickarten, Dichtevergleich, Punktsaat und Pflegepunkte");  // ↳ Meldet erst nach beiden gespeicherten Höfen Erfolg.
        GD.Print("OK BEETTREFFER · Lücke und Leuchte ohne Auftrag, Reihensaat und Jäten am Rand, Ziehen über zwei Meter, beide Baufolgen nach Laden");  // ↳ Meldet erst nach dem Durchlauf mit beiden Objektfolgen Erfolg.
    }
    IEnumerable<int> FreeBuildChecks(){  // ↳ Prüft Weltklick, Kollision, Rasterwahl und Kurvenenden.
        foreach(var frame in FineHitChecks())yield return frame;  // ↳ Prüft die feine Objektauswahl vor dem bisherigen Baustand.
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
        foreach(var frame in FreeCurveChecks())yield return frame;  // ↳ Prüft die selbst geformte Kurve unabhängig vom festen Radius.
        foreach(var f in FreeInkChecks("Freihand"))yield return f;  // ↳ Folgt der gezogenen Linie über mehrere Mausbewegungen.
        foreach(var f in FreeInkChecks("Punkte"))yield return f;  // ↳ Vergleicht dieselbe Lage mit einzeln gesetzten Punkten.
        foreach(var frame in ClickFenceCheck())yield return frame;  // ↳ Prüft die genaue Platzierung eines einzelnen Zaunstücks.
        foreach(var frame in ShiftLaneCheck())yield return frame;  // ↳ Belegt das Verschieben negativer Weltkoordinaten ohne Rasterversatz.
        Hit("Hofstand");yield return 0;  // ↳ Prüft die gleiche Geste an einem Einzelobjekt.
        MouseAt(.2f,3.35f,true);MouseAt(.2f,3.35f,false);yield return 0;  // ↳ Fixiert zuerst die freie Objektmitte.
        Hit("Vorlage versetzen");yield return 0;  // ↳ Wechselt vom Objektentwurf zur Zielwahl.
        MouseAt(-.24f,2.77f,true);MouseAt(-.24f,2.77f,false);yield return 0;  // ↳ Klickt westlich des Ursprungs innerhalb eines anderen Meters.
        Must(Anchor==new Cell(-1,2)&&Pivot==new FinePoint(76,77)&&!ShiftPhase,"Objektmitte direkt am gewählten Punkt");  // ↳ Verlangt den tatsächlichen Mauspunkt auch nach dem Versetzen.
        GD.Print("OK VORLAGENZIEL · negative Zentimeter, Weganfang und Objektmitte am Klick, gespeicherte Spur erhalten");  // ↳ Meldet beide erfolgreichen Zeigerproben.
    }  // ↳ Ende der freien Bauprobe.

    IEnumerable<int> ShiftLaneCheck(){  // ↳ Verbindet drei genaue Punkte und versetzt die Vorlage über die Nullachse.
        foreach(var frame in FreePathStart("Punkte"))yield return frame;  // ↳ Eine Kante ohne ganzzahligen inneren Gitterpunkt ziehen.
        foreach(var p in new[]{BrushPoint(-139,65,50),BrushPoint(1,1)}){
            BrushEvent(p,true);yield return 0;BrushEvent(p,false);yield return 0;  // ↳ Beide Enden über die tatsächliche Karte wählen.
        }
        var plus=Handles(true).Single();  // ↳ Die Eingabehilfe gehört auf die Mitte der freien Strecke.
        Must(plus.Index==1&&plus.At==new Cell(-64,140),"Einfügemarke auf freier Kante");  // ↳ Die Weltkoordinaten runden nur den neuen Zwischenpunkt.
        BrushEvent(plus.Screen,true);yield return 0;BrushEvent(plus.Screen,false);yield return 0;  // ↳ Den Zwischenpunkt an der Marke einsetzen.
        Must(Draft!.SequenceEqual(new Cell[]{new(-277,131),new(-64,140),new(150,150)})&&RoadOK,"Mitte zwischen freien Wegpunkten eingefügt");  // ↳ Die vorigen Enden bleiben erhalten.
        foreach(var frame in FreePathStart("Punkte"))yield return frame;  // ↳ Startet ohne frühere Phasen oder Käufe.
        decimal balance=V.F.Money;  // ↳ Erwartet bis zur ausdrücklichen Bestätigung dieselbe Kasse.
        foreach(var point in new[]{BrushPoint(-139,-24,50),BrushPoint(-30,-24,50),BrushPoint(71,47,50)}){  // ↳ Setzt die ersten Punkte westlich und nördlich des Kartenursprungs.
            BrushEvent(point,true);yield return 0;BrushEvent(point,false);yield return 0;  // ↳ Verwendet den tatsächlichen Punkteditor.
        }  // ↳ Ende der offenen Punktlinie.
        Cell[] original=[new(-277,-47),new(-59,-47),new(143,95)];  // ↳ Erwartet die ungerundeten Weltzentimeter vor dem Versetzen.
        Must(ArcPreview?.Ink?.Points.SequenceEqual(original)==true&&ArcPreview.Start==new Cell(-3,-1),"Negative Punktkoordinaten vor dem Versetzen");  // ↳ Prüft das Abrunden auf die negative Ankerzelle.
        Hit("Vormerken");yield return 0;Hit("Vorlage versetzen");yield return 0;  // ↳ Verschiebt ausschließlich die bearbeitbare Kopie.
        var target=BrushPoint(-118,65,50);  // ↳ Wählt einen neuen Ausgangspunkt bei −2,35 m und 1,31 m.
        BrushEvent(target,true);yield return 0;BrushEvent(target,false);yield return 0;  // ↳ Versetzt mit einem einzelnen Weltklick.
        Must(!ShiftPhase&&ArcPreview?.Ends==new PathEnds(new(65,31),new(85,73))&&  // ↳ Der erste Punkt sitzt exakt unter der Maus.
            ArcPreview.Ink?.Points.SequenceEqual(original.Select(p=>p.Offset(42,178)))==true&&  // ↳ Alle Zwischenpunkte erhalten denselben Versatz.
            V.Phase(0)?.Ink?.Points.SequenceEqual(original)==true&&V.F.Money==balance,"Versetzte Kopie und erhaltene Originalspur");  // ↳ Verhindert stillen Kauf und Änderungen an der gespeicherten Vorlage.
    }  // ↳ Ende der Versetzprobe.

    IEnumerable<int> ClickFenceCheck(){  // ↳ Setzt einen Zaun ohne Ziehen und dreht ihn vor dem Bau.
        LoadWorld(Valley.Create(263));  // ↳ Verwendet dieselbe ebene und freie Wiese.
        World.Focus(new(0,0,2),26);World.Pitch=1.15f;World.Yaw=0;World.Camera(V,0,true);yield return 0;  // ↳ Zentriert die Testfläche.
        Hit("Bauen");yield return 0;Hit("Holzzaun");yield return 0;Hit("Gerade");yield return 0;  // ↳ Startet den tatsächlichen Zaunmodus.
        decimal balance=V.F.Money;  // ↳ Prüft den Preis erst nach der ausdrücklichen Bestätigung.
        var location=BrushPoint(80,75,50);  // ↳ Trifft die Position 1,61 m und 1,51 m außerhalb der Meterachsen.
        BrushEvent(location,true);yield return 0;BrushEvent(location,false);yield return 0;  // ↳ Drückt und löst die linke Maustaste am selben Ort.
        Must(PrecisePath&&RoadOK&&ArcPreview?.Ends==new PathEnds(new(11,51),new(11,51))&&ArcPreview.Layout().Length==1,"Ein Meter Zaun um den Klick · "+RoadHint);  // ↳ Prüft die beiden Enden des ersten Entwurfs.
        KeyPress(Key.R);yield return 0;  // ↳ Dreht das Einzelstück um die gewählte Stelle.
        var upright=ArcPreview;  // ↳ Hält die tatsächlich angezeigte Lage für die Ladeprobe fest.
        Must(RoadOK&&upright?.Start==new Cell(1,1)&&upright.End==new Cell(1,2)&&upright.Ends==new PathEnds(new(61,1),new(61,1))&&V.F.Money==balance,"Zaun dreht am Klick ohne Kauf · "+RoadHint);  // ↳ Auch beim Drehen bleibt die ursprüngliche Klickmitte erhalten.
        Hit("Vormerken");yield return 0;  // ↳ Auch die gerade Einzelstrecke muss eine gültige Vorlage ergeben.
        Must(V.Phase(0) is {Valid:true}&&V.F.Money==balance,"Zaun ohne Buchung vormerken");  // ↳ Start und Ende sind keine Rasterfelder.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;  // ↳ Nun stammt die Geometrie ausschließlich aus dem Speicherstand.
        Hit("Bauen");yield return 0;Hit("Phase öffnen");yield return 0;  // ↳ Vorlage über den Bauplan aufrufen.
        Must(Plan=="fence"&&ArcPreview==upright&&RoadOK&&V.F.Money==balance,"Gedrehte Zaunvorlage erhält beide Endpunkte");  // ↳ Erst die separate Bestätigung bucht Holz.
        Hit("Strecke bauen");yield return 0;  // ↳ Bestätigt genau einen Auftrag.
        var loaded=ValleyStore.Decode(ValleyStore.Encode(V));  // ↳ Rekonstruiert den gebauten Zaun aus dem Spielstand.
        Must(loaded.F.Money==balance-2&&loaded.S.Sites.Any(s=>s.Fence==upright),"Zaunelement nach Laden einmal bezahlt");  // ↳ Mehrere berührte Meter ergeben zusammen nur einen Preis.
        Hit("Bau zurücknehmen");yield return 0;  // ↳ Nimmt die gesamte Linie zurück.
        Must(V.F.Money==balance&&!V.S.Sites.Any(s=>s.Fence==upright),"Zaun vollständig zurückgenommen");  // ↳ Verhindert zurückbleibende Teillängen.
        GD.Print("OK ZAUNKLICK · freie Mitte, Drehung, ein Meter, Zahlung, Laden und Rücknahme");  // ↳ Meldet ausschließlich den vollständig durchlaufenen Bedienweg.
    }  // ↳ Ende der Klickprobe.

    IEnumerable<int> FreePathStart(string style){  // ↳ Beginnt jeden Eingabeweg auf demselben freien Gelände.
        LoadWorld(Valley.Create(263));  // ↳ Vermeidet eine übernommene Rasterwahl oder bereits gekaufte Wegteile.
        World.Focus(new(0,0,2),26);World.Pitch=1.15f;World.Yaw=0;World.Camera(V,0,true);yield return 0;  // ↳ Macht beide Enden und die Kurvenmitte neben dem Bedienfeld sichtbar.
        Hit("Bauen");yield return 0;Hit("Kiesweg");yield return 0;Hit(style);yield return 0;  // ↳ Benutzt die sichtbare Wegauswahl.
        Must(Plan=="path"&&PrecisePath&&!Pavers,style+" startet als freier Kiesweg");  // ↳ Ohne ausdrückliche Rasterwahl darf die Geste nicht einrasten.
    }  // ↳ Ende von FreePathStart

    IEnumerable<int> FreeCurveChecks(){  // ↳ Zeichnet mit drei vom Meterraster unabhängigen Punkten.
        foreach(var f in FreePathStart("Kurve"))yield return f;  // ↳ Öffnet die Kurvenwahl auf dem Testhof.
        Hit("Raster");yield return 0;Must(!PrecisePath,"Kurve im freiwilligen Meterraster");  // ↳ Prüft die bisherige Auswahl vor dem ersten Entwurf.
        Hit("Frei");yield return 0;Must(PrecisePath,"Zurück zur freien Kurve");  // ↳ Kehrt vor dem Zeichnen zu freien Koordinaten zurück.
        decimal balance=V.F.Money;  // ↳ Misst die eine zulässige Abbuchung nach Bestätigung.
        var start=BrushPoint(-139,65,50);var end=BrushPoint(111,65,50);  // ↳ Zentren von Zwei-Zentimeter-Feldern treffen −2,77 und 2,23 m bei 1,31 m.
        var control=BrushPoint(-9,203,50);  // ↳ Legt den Kontrollpunkt bei −0,17 m und 4,07 m fest.
        BrushEvent(start,true);yield return 0;  // ↳ Beginnt links der Nullachse.
        BrushEvent(BrushPoint(103,64,50));yield return 0;  // ↳ Bewegt sich bereits in die spätere Endzelle.
        BrushEvent(end,false);yield return 0;  // ↳ Verschiebt das Ende beim Loslassen innerhalb desselben Meters.
        Must(Chord!=null&&V.F.Money==balance&&!Ui.HasAction("Strecke bauen"),"Enden warten auf die Biegung");  // ↳ Die erste Geste darf keinen Kauf auslösen.
        BrushEvent(control,true);yield return 0;BrushEvent(control,false);yield return 0;  // ↳ Fixiert die Krümmung mit dem zweiten Klick.
        var curve=ArcPreview;  // ↳ Vergleicht dieselbe Geometrie vor und nach dem Laden.
        Must(RoadOK&&Chord==null&&curve is {Radius:0,Bend:{} bend}&&curve.Start==new Cell(-3,1)&&curve.End==new Cell(2,1)&&  // ↳ Prüft die Meterzuordnung auch links der Kartenmitte.
            curve.Ends==new PathEnds(new(23,31),new(23,31))&&bend.Cell==new Cell(-1,4)&&bend.Point==new FinePoint(83,7),  // ↳ Kein Punkt darf auf die Zellmitte springen.
            "Genaue Enden und Biegung der Kieskurve · "+RoadHint);  // ↳ Meldet den konkreten Sperrgrund bei abweichender Vorschau.
        var shape=curve!.Layout();  // ↳ Nutzt die vom Spiel gezeichnete Mittellinie und die tatsächlich belegte Fläche.
        Must(Math.Abs(shape.Length-5.88246136)<.00001&&shape.Spine.Any(p=>p.Y>2)&&RoadPreview.ToHashSet().SetEquals(shape.Tiles.Keys)&&V.F.Money==balance,  // ↳ Eine Verbindung der beiden Enden allein wäre fünf Meter lang und flach.
            "Gebogene Vorschau vor der ersten Zahlung");  // ↳ Schließt eine gerade Ersatzstrecke aus.
        var price=shape.Tiles.Keys.Sum(c=>shape.Price(c,false));  // ↳ Addiert den Kiespreis je sichtbarem Teilstück.
        Hit("Vormerken");yield return 0;  // ↳ Legt eine noch unbezahlte Bauphase an.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;  // ↳ Lädt den Entwurf über den normalen Spielstand.
        Hit("Bauen");yield return 0;Hit("Phase öffnen");yield return 0;  // ↳ Öffnet die gespeicherte Strecke erneut.
        Must(ArcPreview==curve&&RoadOK&&V.F.Money==balance,"Freie Kurve nach Öffnen der Vorlage");  // ↳ Schützt alle drei Zentimeterlagen vor einer Rasterumwandlung.
        Hit("Strecke bauen");yield return 0;  // ↳ Erst die Bestätigung darf den Kiesweg bezahlen.
        var loaded=ValleyStore.Decode(ValleyStore.Encode(V));  // ↳ Prüft auch den fertigen Weg nach einem Neustart.
        Must(price==5.88m&&loaded.F.Money==balance-price&&shape.Tiles.Keys.All(c=>loaded.At(c)?.Arc==curve),"Preis und Kurve nach dem Laden");  // ↳ Vergleicht die vollständige Fläche und die einmalige Buchung.
        Hit("Bau zurücknehmen");yield return 0;  // ↳ Gibt auch eine frei gezeichnete Kurve wieder frei.
        Must(V.F.Money==balance&&shape.Tiles.Keys.All(c=>V.At(c)==null),"Freie Kurve rückstandslos zurückgenommen");  // ↳ Schließt zurückbleibende Wegstücke und verlorenes Geld aus.
        GD.Print("OK FREIE KURVE · Enden und Kontrollpunkt in Zentimetern, Vorschau, Vorlage, Laden, Baupreis und Rücknahme");  // ↳ Meldet die vollständig geprüfte Kurvengeste.
    }  // ↳ Ende von FreeCurveChecks

    IEnumerable<int> FreeInkChecks(string style){  // ↳ Vergleicht die frei gezogene Linie mit einer Reihe einzeln gesetzter Punkte.
        foreach(var frame in FreePathStart(style))yield return frame;  // ↳ Startet ohne frühere Wege oder Entwürfe.
        decimal balance=V.F.Money;  // ↳ Bis zur ausdrücklichen Bestätigung wird nichts bezahlt.
        Vector2[] points=[BrushPoint(-139,65,50),BrushPoint(-77,96,50),BrushPoint(-9,118,50),  // ↳ Beginnt bei −2,77 und 1,31 m und steigt zur Kurvenmitte an.
            BrushPoint(54,99,50),BrushPoint(118,71,50)];  // ↳ Endet rechts der Mitte bei 2,37 und 1,43 m.
        if(style=="Freihand"){  // ↳ Eine einzige Geste muss auch ihre Zwischenwerte transportieren.
            BrushEvent(points[0],true);yield return 0;  // ↳ Setzt die Spur am linken Ende an.
            foreach(var p in points[1..^1]){BrushEvent(p);yield return 0;}  // ↳ Lässt die Anzeige auf jeden gezogenen Abschnitt reagieren.
            BrushEvent(points[^1],false);yield return 0;  // ↳ Ergänzt die letzte Bewegung unmittelbar beim Loslassen.
        }else{  // ↳ Jede Markierung ist bei der Punktfolge ein eigener Klick.
            foreach(var p in points){  // ↳ Verwendet dieselben Weltorte für beide Bedienarten.
                BrushEvent(p,true);yield return 0;BrushEvent(p,false);yield return 0;  // ↳ Setzt und bestätigt einen einzelnen Wegpunkt.
            }  // ↳ Ende der Punktfolge.
        }  // ↳ Ende der Eingabe.
        var line=ArcPreview;  // ↳ Merkt sich die vor dem Kauf sichtbare Spur.
        Must(RoadOK&&line is {Ink:not null,Radius:0,Bend:null}&&line.Start==new Cell(-3,1)&&line.End==new Cell(2,1)&&  // ↳ Verlangt einen eigenen Verlauf und keine Ersatzgerade.
            line.Ends==new PathEnds(new(23,31),new(37,43))&&V.F.Money==balance,style+" mit freien Wegenden · "+RoadHint);  // ↳ Prüft die Zentimeterlage beider Enden.
        var shape=line!.Layout();var spine=shape.Spine;  // ↳ Vergleicht den gezeichneten Belag mit den exakten Eingaben.
        Must(spine.Count>=3&&Math.Abs(spine[0].X+2.77)<.001&&Math.Abs(spine[0].Y-1.31)<.001&&  // ↳ Der Start darf durch eine Glättung nicht verrutschen.
            Math.Abs(spine[^1].X-2.37)<.001&&Math.Abs(spine[^1].Y-1.43)<.001&&spine.Any(p=>p.Y>2)&&  // ↳ Erlaubt eine geglättete Mitte und verlangt ein unverändertes Ende.
            RoadPreview.ToHashSet().SetEquals(shape.Tiles.Keys),style+" folgt der Maus bis zur letzten Bewegung");  // ↳ Alle betroffenen Flächen müssen in der Vorschau erscheinen.
        decimal price=shape.Tiles.Keys.Sum(c=>shape.Price(c,false));  // ↳ Hält den Kiespreis vor dem Bestätigen fest.
        Hit("Strecke bauen");yield return 0;  // ↳ Baut über den regulären Wegauftrag.
        var loaded=ValleyStore.Decode(ValleyStore.Encode(V));  // ↳ Lädt den gebauten Weg einschließlich aller Zwischenpunkte.
        Must(price>0&&loaded.F.Money==balance-price&&shape.Tiles.Keys.All(c=>loaded.At(c)?.Arc?.Layout().Spine.SequenceEqual(spine)==true),  // ↳ Vergleicht auch nach der Speicherung die vollständige Mittellinie.
            style+" erhält Verlauf und Preis im Spielstand");  // ↳ Schließt eine unbemerkte Rückkehr zum Raster aus.
        Hit("Bau zurücknehmen");yield return 0;  // ↳ Macht die Wiese für den Vergleich wieder frei.
        Hit(style);yield return 0;Hit("Raster");yield return 0;  // ↳ Wechselt erst nach dem abgeschlossenen freien Entwurf auf ganze Felder.
        BrushEvent(points[0],true);yield return 0;  // ↳ Wählt dieselbe freie Startposition im Rastermodus.
        if(style=="Punkte"){  // ↳ Setzt das Ende mit einem gesonderten Mausklick.
            BrushEvent(points[0],false);yield return 0;BrushEvent(points[^1],true);yield return 0;  // ↳ Bestätigt den ersten und beginnt den zweiten Punkt.
        }else{BrushEvent(points[^1]);yield return 0;}  // ↳ Zieht die freie Hand direkt bis zum letzten Feld.
        BrushEvent(points[^1],false);yield return 0;  // ↳ Beendet die Geste ohne eine neue Bestellung.
        Must(!PrecisePath&&ArcPreview==null&&RoadOK&&V.F.Money==balance&&  // ↳ Die frühere freie Geometrie darf nicht in der Rastervorschau verbleiben.
            RoadPreview.ToHashSet().SetEquals(Enumerable.Range(-3,6).Select(x=>new Cell(x,1))),style+" belegt auf Wunsch sechs ganze Meterfelder");  // ↳ Beide Endfelder zählen bei der alten Bauweise vollständig.
        GD.Print("OK FREIE WEGSPUR · "+style+" · Zentimeterenden, Zwischenpunkte, Bau, Laden und Rasterwahl");  // ↳ Meldet beide Eingabewege getrennt.
    }  // ↳ Ende von FreeInkChecks
}  // ↳ Ende des Testteils.

public partial class Landscape  // ↳ Prüft den konkreten gemeinsamen Meter der geladenen Feinwahl.
{  // ↳ Verwendet die Masken der laufenden Szene.
    internal bool SharedGrassCheck(){  // ↳ Vergleicht beide vom Pfosten berührten Meter mit der Schnitttextur.
        if(grassCut==null||!GrassSpace(mask,Index(-1,3))||!GrassSpace(mask,Index(0,3))||!ContinuousSod())return false;  // ↳ Kein ganzer Meter darf braun oder ohne Grasnarbe bleiben.
        var pixels=CutPixels(cuts,out int w,out int h,out var rect);  // ↳ Nutzt wie die Kantenprobe den Datenweg vor der Übergabe an die Grafikkarte.
        if(rect!=cutRect||w!=grassCut.GetWidth()||h!=grassCut.GetHeight())return false;  // ↳ Erwartet genau die geladene Ausdehnung.
        bool Cut(float x,float z){  // ↳ Wählt den Bildpunkt des tatsächlichen Weltorts.
            int i=Mathf.FloorToInt((x-rect.X)*rect.Z*w),j=Mathf.FloorToInt((z-rect.Y)*rect.W*h);  // ↳ Entspricht der Abtastung ohne Filterung im Grasmaterial.
            return i>=0&&i<w&&j>=0&&j<h&&pixels[j*w+i]==255;  // ↳ Außerhalb der Maske bleibt die Wiese unangetastet.
        }  // ↳ Ende der örtlichen Probe.
        return Cut(-.17f,3.5f)&&Cut(.1f,3.5f)&&!Cut(.1f,3.65f)&&!Cut(.7f,3.5f)&&Cut(.92f,3.5f);  // ↳ Belegt beide Seiten des Standrings, die freie Rundung, die Lücke und die Erde.
    }  // ↳ Ende der gemeinsamen Bodenprobe.
}  // ↳ Ende der Landschaftsprüfung.
