using Godot;  // ↳ Sendet die Eingaben über das normale Spielfenster.
namespace Tal;  // ↳ Prüft die Bedienung gemeinsam mit den übrigen Spielproben.

public partial class Hud  // ↳ Liest für die Bedienprobe nur die gewählten Beetnummern.
{
    internal string FreightTip=>ShortContext(ContextTopic());  // ↳ Liest den tatsächlichen kurzen Hinweis der offenen Seite für die Spielprobe.
    internal int ComparedDensitySite=>densitySite;  // ↳ Der Dichtevergleich ändert noch keinen Auftrag.
    internal int SoleCarePoint=>carePoints.Count==1?carePoints[0]:0;  // ↳ Genau ein markierter Pflegebereich muss zum Treffer passen.
}

public partial class WorldView  // ↳ Beobachtet die sichtbare Bauvorschau direkt am Modell.
{  // ↳ Nur für die Bedienprobe der freien Verschiebung.
    internal float? DraftHeight=>ghost is {Visible:true} model&&model.IsVisibleInTree()?model.Position.Y:null;  // ↳ Nur ein sichtbarer Bauentwurf hat eine prüfbare Höhe.
    internal bool StandPreviewAt(int x,int z,bool valid)=>ghost is {Visible:true} model&&model.IsVisibleInTree()&&  // ↳ Ein alter ausgeblendeter Entwurf genügt nicht.
        Math.Abs(model.Position.X-x/100f)<.001f&&Math.Abs(model.Position.Z-z/100f)<.001f&&  // ↳ Die tatsächliche Lage auf einen Millimeter genau mit dem Sollpunkt vergleichen.
        (valid?shine.AlbedoColor.G>shine.AlbedoColor.R:shine.AlbedoColor.R>shine.AlbedoColor.G);  // ↳ Die Freigabe muss an der Vorschaufarbe erkennbar sein.
}  // ↳ Ende der Modellprüfung.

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
    IEnumerable<int> RaisedDragChecks(){  // ↳ Kleines Objekt auf echtem Gelände und zwei verschiedene Blickrichtungen.
        phase="Leuchte auf erhöhtem Gelände";LoadWorld(Valley.Create(263));V.F.Money=100;  // ↳ Die Mittel decken Erdauftrag und Leuchtenpreis.
        Must(V.OrderEarth(new("raise",new(0,0),new(1,1),4)).Ok,"Plateau anlegen");Drain();yield return 0;  // ↳ Die reguläre Erdarbeit hebt zwei mal zwei Meter um vier Dezimeter.
        Must(Math.Abs(V.Elevation(1.3,1.3)-.4)<.001,"Höhe der Baufläche");  // ↳ Eine reine Projektion auf Nullhöhe würde hier das Ziel verfehlen.
        var saved=ValleyStore.Encode(V);  // ↳ Nur die Erdarbeit darf im Hofzustand stehen.
        void Viewpoint(float distance,float yaw,float pitch){  // ↳ Die Probe verwendet Weltpunkte unabhängig von der Bildauflösung.
            World.Focus(new(1.3f,0,1.3f),distance);World.Yaw=yaw;World.Pitch=pitch;World.Camera(V,0,true);  // ↳ Den Kamerastand vor der Eingabe vollständig übernehmen.
        }  // ↳ Ende der Blickwahl.
        Vector2 Point(float x,float z){  // ↳ Die Sollhöhe unabhängig von der Bodenabfrage unter dem Cursor vorgeben.
            var p=World.Eye.UnprojectPosition(new(x,.4f,z));  // ↳ Jeder Punkt liegt auf demselben erhöhten Teil der Wiese.
            Must(GetViewport().GetVisibleRect().HasPoint(p)&&!Ui.Covered(p),"Leuchtengriff frei sichtbar");return p;  // ↳ Der Zeiger darf keine Schaltfläche treffen.
        }  // ↳ Ende der Bildschirmprojektion.
        void Position(int x,int z){  // ↳ Zellanteil, Höhenlage und Freigabe am wirklichen Modell vergleichen.
            Must(Anchor==new Cell(1,1)&&Pivot==new FinePoint(x-100,z-100)&&Plan=="lamp"&&World.StandPreviewAt(x,z,true)&&  // ↳ Der gleiche Vorschaufarbtest gilt auch für die Hofleuchte.
                World.DraftHeight is float y&&Math.Abs(y-.4f)<.001f,"Leuchte auf dem Plateau bei "+x+" / "+z);  // ↳ Am Sockel darf kein Sprung zur Nullhöhe entstehen.
        }  // ↳ Ende der Lageprüfung.
        Viewpoint(12,.64f,.97f);Hit("Bauen");yield return 0;Hit("Hofleuchte");yield return 0;  // ↳ Normaler Einstieg über die Bauauswahl.
        var first=Point(1.38f,1.39f);BrushEvent(first,true);BrushEvent(first,false);yield return 0;Position(138,139);  // ↳ Der erste Entwurf wird noch nicht gebaut.
        Hit("Vorlage versetzen");yield return 0;var inside=Point(1.31f,1.31f);  // ↳ Das neue Ziel liegt innerhalb der bisherigen Grundfläche.
        BrushEvent(inside,true);BrushEvent(inside,false);yield return 0;Position(131,131);  // ↳ Die ausdrückliche Versetzfunktion setzt die Mitte direkt und behält keinen Griffversatz.
        Must(!ShiftPhase&&!pressWorld,"Vorlage ohne offenen Griff");  // ↳ Der nächste Zug beginnt regulär.
        var grip=Point(1.16f,1.35f);var goal=Point(1.32f,1.30f);  // ↳ Der Griff liegt links neben der Mitte.
        BrushEvent(grip,true);BrushEvent(goal);yield return 0;Position(147,126);  // ↳ Die Verschiebung beträgt sechzehn und minus fünf Zentimeter.
        using(var right=new InputEventMouseButton{ButtonIndex=MouseButton.Right,Pressed=true,Position=goal,GlobalPosition=goal}){  // ↳ Die rechte Maustaste verwirft nur den laufenden Zug.
            QaInput=true;try{GetViewport().PushInput(right,true);right.Pressed=false;GetViewport().PushInput(right,true);}finally{QaInput=false;}  // ↳ Beide Tastenereignisse durch die echte Eingabe leiten.
        }  // ↳ Ende des Rechtsklicks.
        BrushEvent(goal,false);yield return 0;Position(131,131);  // ↳ Späteres Loslassen verschiebt die Leuchte nicht erneut.
        Viewpoint(36,-1.31f,1.22f);yield return 0;  // ↳ Die Entfernung verdreifachen und die Sicht über die andere Seite drehen.
        grip=Point(1.16f,1.35f);goal=Point(1.32f,1.30f);  // ↳ Dieselben Weltpunkte haben nun andere Bildkoordinaten.
        BrushEvent(grip,true);BrushEvent(goal);yield return 0;Position(147,126);  // ↳ Die Bewegung bleibt in Weltzentimetern identisch.
        Must(pressWorld&&saved.SequenceEqual(ValleyStore.Encode(V)),"Aktiver Zug bleibt außerhalb des Spielstands");  // ↳ Der Entwurf gehört nur zur Bedienung.
        LoadWorld(ValleyStore.Decode(saved));yield return 0;  // ↳ Der Hofwechsel unterbricht den noch gehaltenen Griff.
        BrushEvent(goal,false);yield return 0;  // ↳ Das alte Loslassen darf den geladenen Hof nicht betreffen.
        Must(Panel==""&&Tool=="look"&&!pressWorld&&Anchor==null&&Pivot==null&&World.DraftHeight==null&&!V.Busy&&saved.SequenceEqual(ValleyStore.Encode(V)),"Keine Leuchte oder Folgeaktion nach Laden im Zug");  // ↳ Weder neuer Auftrag noch Zahlungs- oder Vorschauübertrag.
        GD.Print("OK ZUGRAND 3D · Hofleuchte auf 40 cm Plateau, Vorlagenziel, zwei Kamerawinkel und Entfernungen, Rechtsklick und Laden im Zug");  // ↳ Erst nach dem vollständigen Eingabeweg melden.
    }  // ↳ Ende der ergänzenden Freizugprobe.
    IEnumerable<int> StandDragChecks(bool moving){  // ↳ Den gesetzten Entwurf vor dem ersten Bau und später beim Versetzen mit der Maus greifen.
        int id=0;  // ↳ Beim Neubau hat der Entwurf noch keine eigene Gebäudenummer.
        if(moving){  // ↳ Die beiden zuvor gebauten Stände berühren sich genau an der Seitenwand.
            id=V.At(new(0,3))!.Id;Inspect(id,false);yield return 0;  // ↳ Den linken Stand über seine echte Objektkarte öffnen.
            foreach(int f in BrushClick("Versetzen"))yield return f;  // ↳ Der Stand behält bis zur Bestätigung seine bisherige Lage.
        }  // ↳ Beide Entwürfe starten bei derselben freien Mitte.
        var before=ValleyStore.Encode(V);  // ↳ Eine Vorschau darf weder den Kassenstand noch ein vorhandenes Gebäude ändern.
        Vector2 AtCm(int x,int z){  // ↳ Bekannte Zentimeter durch die aktive Spielkamera auf den Bildschirm abbilden.
            var p=World.Eye.UnprojectPosition(World.OnGround(new(x/100f,0,z/100f)));  // ↳ Der Griff liegt auf dem Boden des Grundrisses.
            Must(GetViewport().GetVisibleRect().HasPoint(p)&&!Ui.Covered(p),"Baupunkt verdeckt · "+p);  // ↳ Verdeckt der Bildschirmrand das Ziel, ist der Weg nicht belegt.
            return p;  // ↳ Die Eingabe bleibt eine echte Mausposition im Fenster.
        }  // ↳ Ende der Bildschirmprojektion.
        void Preview(int x,int z,bool valid=true){  // ↳ Vor dem Loslassen sowohl Logik als auch Modell unabhängig prüfen.
            Must(Panel=="build"&&FreeLocation&&Plan=="stand"&&Moving==id&&Bearing==0,"Freier Stand und Ausrichtung erhalten");  // ↳ Kein versehentliches Drehen, Rastern oder Wechseln des Objekts.
            Must(Anchor is Cell a&&Pivot is FinePoint p&&a.X*100+p.X==x&&a.Z*100+p.Z==z,"Griffversatz bei "+x+" / "+z+" cm · "+Anchor+" / "+Pivot);  // ↳ Insbesondere westlich der Nullgrenze muss der Rest positiv bleiben.
            Must(World.StandPreviewAt(x,z,valid)&&SiteCheck(Proposed(Anchor!.Value)).Ok==valid,"Modellposition und Kollisionsfarbe bei "+x+" / "+z+" cm");  // ↳ Die Modellmitte muss der errechneten Entwurfsmitte folgen.
            Must(!V.Busy&&before.SequenceEqual(ValleyStore.Encode(V)),"Vorschau verändert den Hof");  // ↳ Auch ein gesperrter Zug darf keine Kosten auslösen.
        }  // ↳ Ende des Positionsvergleichs.
        Preview(20,335);var grip=AtCm(48,349);  // ↳ Den Entwurf 28 cm rechts und 14 cm vor seiner Mitte greifen.
        var west=AtCm(4,302);var next=AtCm(3,303);  // ↳ Die Zielmitte wandert über die Nullgrenze und dann um je einen Zentimeter weiter.
        string[] stale=moving?["Platzieren","Enter"]:["Eigenbau","Platzieren","Enter"];  // ↳ Auch die kostenfreie Baustelle und die direkte Taste brauchen eine aktuelle Vorschau.
        foreach(string command in stale){  // ↳ Wiederholt den Zug für jede Bestätigungsart mit demselben Ausgangshof.
            BrushEvent(grip,true);BrushEvent(west);yield return 0;Preview(-24,288);  // ↳ Der gezeichnete Zwischenschritt ist gültig und hat aktive Schaltflächen.
            var point=Ui.ButtonCentre(command=="Enter"?"Platzieren":command);  // ↳ Trifft den tatsächlich noch sichtbaren Befehl.
            BrushEvent(point);BrushEvent(point,false);  // ↳ Der Wechsel über die Leiste verwirft die Lage vor dem Loslassen.
            if(command=="Enter")KeyPress(Key.Enter);  // ↳ Die direkte Taste überspringt die Trefferliste.
            else{BrushEvent(point,true);BrushEvent(point,false);}  // ↳ Der schnelle Klick folgt vor dem nächsten Bild auf dieselbe Fläche.
            Must(before.SequenceEqual(ValleyStore.Encode(V))&&Panel=="build"&&!pressWorld,"Veralteter Baubefehl nach Abbruch · "+command+" · Objekt "+id);  // ↳ Keine Baustelle, Zahlung oder Versetzung aus der alten Vorschau.
            yield return 0;Preview(20,335);  // ↳ Das nächste Bild muss den ursprünglichen Entwurf einschließlich Griffversatz freigeben.
        }  // ↳ Ende der Gegenproben ohne Zwischenbild.
        if(moving)GD.Print("OK ABBRUCHGRIFF 3D · Eigenbau, Auftrag, Versetzen und Enter erst nach neuer Vorschau");  // ↳ Kennzeichnet erst den zweiten Durchgang mit bestehendem Stand.
        if(!moving){  // ↳ Beim Neubau müssen Abbrüche den noch unbezahlten Ausgangspunkt erhalten.
            var meadow=AtCm(-224,277);BrushEvent(meadow,true);BrushEvent(meadow,false);yield return 0;Preview(-224,277);  // ↳ Ein Klick außerhalb des Modellumrisses setzt weiter die freie Mitte.
            var original=AtCm(20,335);BrushEvent(original,true);BrushEvent(original,false);yield return 0;Preview(20,335);  // ↳ Zurück an den Start, ohne das Modell beim zweiten Klick zu greifen.
            BrushEvent(grip,true);yield return 0;Preview(20,335);  // ↳ Beim Drücken darf die Mitte nicht zum Griff springen.
            BrushEvent(west);yield return 0;Preview(-24,288);  // ↳ Die linke Taste ist noch gehalten.
            KeyPress(Key.Escape);yield return 0;Preview(20,335);  // ↳ Escape beendet nur den laufenden Zug.
            BrushEvent(next,false);yield return 0;Preview(20,335);  // ↳ Das verspätete Loslassen setzt keine neue Mitte.
            var hud=Ui.ButtonCentre("Platzieren");BrushEvent(grip,true);BrushEvent(west);yield return 0;Preview(-24,288);  // ↳ Den nächsten Zug absichtlich zur Kaufbestätigung führen.
            BrushEvent(hud);yield return 0;Preview(20,335);  // ↳ Schon beim Überqueren der Leiste den Entwurf zurückstellen.
            BrushEvent(hud,false);yield return 0;Preview(20,335);  // ↳ Ein außerhalb begonnener Zug darf die Schaltfläche nie auslösen.
            Must(!pressWorld&&Ui.HasAction("Platzieren"),"Nach Abbruch ist nur der alte Standort freigegeben");yield break;  // ↳ Der bestehende Bauablauf bezahlt erst im nächsten Schritt.
        }  // ↳ Jetzt die Kollisionsgrenze des bereits gebauten Nachbarn prüfen.
        BrushEvent(grip,true);BrushEvent(west);yield return 0;Preview(-24,288);  // ↳ Auch ein umzusetzendes Gebäude folgt dem Griff.
        BrushEvent(AtCm(49,349));yield return 0;Preview(21,335,false);  // ↳ Einen Zentimeter in die Wand des Nachbarn ziehen.
        Must(!Ui.HasAction("Platzieren"),"Gesperrtes Ziel darf nicht bestätigt werden");  // ↳ Kein Auftrag im roten Zustand.
        BrushEvent(AtCm(49,349),false);yield return 0;Preview(20,335);  // ↳ Nach gesperrtem Loslassen bleibt die berührende Ausgangslage erhalten.
        BrushEvent(grip,true);BrushEvent(west);yield return 0;Preview(-24,288);  // ↳ Der Griff bleibt nach einem ungültigen Ziel nutzbar.
        BrushEvent(next);yield return 0;Preview(-25,289);  // ↳ Einen Zentimeter live verschieben, bevor die Taste freigegeben wird.
        BrushEvent(next,false);yield return 0;Preview(-25,289);  // ↳ Loslassen ändert nur den Entwurf.
        Must(!pressWorld&&Ui.HasAction("Platzieren"),"Freier Standort bereit zur Bestätigung");  // ↳ Die bewusste Freigabe bleibt erreichbar.
        foreach(int f in BrushClick("Platzieren"))yield return f;  // ↳ Erst diese Eingabe versetzt das bestehende Gebäude.
        var loaded=ValleyStore.Decode(ValleyStore.Encode(V));  // ↳ Die bestätigte Lage muss das Speichern überstehen.
        Must(loaded.By(id) is {At:{X:-1,Z:2},Pivot:{X:75,Z:89}}&&loaded.At(new(3,3))?.Kind=="stand"&&  // ↳ Freie Mitte und unbewegter Nachbar bleiben getrennt.
            loaded.S.Sites.Count(b=>b.Owner==0&&b.Kind=="stand")==2&&loaded.F.Money==364,"Zwei Stände nach Laden ohne zweiten Kauf");  // ↳ Das Versetzen darf kein drittes Gebäude erzeugen.
        GD.Print("OK FREIZIEHEN 3D · Griffversatz, Zentimeterschritt, Escape, Leiste und Wandkontakt, freie Wiese, Versetzen und Laden");  // ↳ Nur nach allen Bedien- und Modellvergleichen melden.
    }  // ↳ Ende der freien Ziehprobe.
    IEnumerable<int> DirectSiteChecks(){  // ↳ Einen neuen Plan beginnen und eine absichtlich unterbrochene Auswahl getrennt fortsetzen.
        phase="Baugröße und Sortenwechsel";LoadWorld(Valley.Create(263));yield return 0;  // ↳ Die leere Kühltechnik bietet genau ein Modul an.
        World.Focus(new(1,0,6),28);World.Pitch=1.22f;World.Yaw=0;World.Camera(V,0,true);yield return 0;  // ↳ Den Standort von oben anvisieren.
        Hit("Bauen");yield return 0;Hit("Geräteschuppen");yield return 0;  // ↳ Der Listenweg eröffnet einen leeren Einzelplan.
        Cell anchor=new(1,7);var basic=Proposed(anchor);  // ↳ Die Ausgangsmaße für den Direktvergleich bewahren.
        Plot(1,7);yield return 0;Ui.Widget<HSlider>("bays").Value=2;Ui.Widget<HSlider>("rows.shed").Value=2;yield return 0;  // ↳ Vier Module vorwählen, ohne zu bauen.
        Ui.Widget<HSlider>("bearing").Value=19;yield return 0;  // ↳ Der alte Plan bleibt auch am Winkel erkennbar.
        var large=Proposed(Anchor!.Value);var balance=V.F.Money;  // ↳ Bei knappem Geld darf die Planung frei bleiben.
        Must(large.Modules==4&&large.Degrees==19&&V.BuildCost(large,0)==340,"Vier Module in der Bauliste");  // ↳ Die erste Wahl muss tatsächlich von der zweiten abweichen.
        Open("");yield return 0;Hit("Handel");yield return 0;Hit("Lieferungen");yield return 0;Hit("Kühltechnik");yield return 0;  // ↳ Den bestehenden Entwurf über einen anderen Bereich verlassen.
        Hit("Schuppen planen   ·   "+Bloom.Euro.Show(85));yield return 0;  // ↳ Die ausdrücklich angebotene Einheit aufrufen.
        var offered=Proposed(anchor);  // ↳ Die Vorschau hat noch keine Position und muss mit der neuen Bauliste übereinstimmen.
        Must(Anchor==null&&FreeLocation&&offered==basic&&V.BuildCost(offered,0)==85,"Schuppenpreis aus der Kühltechnik · tatsächlich "+V.BuildCost(offered,0));  // ↳ Keine still übernommene Breite oder Tiefe.
        KeyPress(Key.Y,true);yield return 0;  // ↳ Jetzt ausdrücklich zum vorherigen Plan zurückkehren.
        Must(Anchor is Cell site&&Proposed(site)==large&&V.F.Money==balance&&V.S.Sites.All(s=>s.Kind!="shed"||s.Owner!=0),"Großer Schuppen bleibt bei Strg und Y unverändert");  // ↳ Das kleine Angebot überschreibt den großen Plan nicht.
        LoadWorld(Valley.Create(263));V.F.Money=100;yield return 0;  // ↳ Eine vorher bezahlte Sorte darf nicht durch einen anderen Baum ersetzt werden.
        const string key="sort.cox";  // ↳ Dieser Baum ist im Fachmarkt und im Bauplan einzeln wählbar.
        Must(V.Order("walk",V.Market.Door).Ok,"Weg zum Fachmarkt");Drain();  // ↳ Die Ausgabe am Markt erreichen.
        Must(V.Checkout(V.QuoteBasket([new(key,1)])).Ok&&V.CollectGoods().Ok,"Sortenbaum kaufen und abholen");Drain();  // ↳ Der Baum liegt erst am Ende der echten Transportkette vor.
        var paid=V.F.Money;Must(V.InStore(key)==1&&paid==71.25m,"Ein bezahlter Baum");  // ↳ 28,75 € einmalig für Cox.
        Hit("Bauen");yield return 0;Hit("Kiesweg");yield return 0;Hit("Raster");yield return 0;Open("");yield return 0;  // ↳ Die vorherige Wahl darf die Pflanzstelle nicht einrasten lassen.
        Hit("Handel");yield return 0;Hit("Fachmarkt");yield return 0;  // ↳ Zum passenden Artikel zurückgehen.
        var search=Ui.Widget<LineEdit>("retail.search");search.Text="Cox";search.EmitSignal(LineEdit.SignalName.TextChanged,"Cox");yield return 0;yield return 0;  // ↳ Einen gekauften Sortenbaum suchen.
        Hit("Artikel "+key);yield return 0;Hit("Gartenplatz");yield return 0;  // ↳ Vom Regal direkt zum freien Pflanzen wechseln.
        World.Focus(new(-3,0,2),23);World.Pitch=1.15f;World.Yaw=0;World.Camera(V,0,true);yield return 0;  // ↳ Dasselbe freie Ziel wie in der Baumprobe verwenden.
        var p=World.Eye.UnprojectPosition(World.OnGround(new(-3.97f,0,1.65f)));  // ↳ Über eine Zellgrenze hinweg sind drei und 65 Zentimeter eindeutig.
        BrushEvent(p,true);BrushEvent(p,false);yield return 0;  // ↳ Den Lagerbaum noch nicht pflanzen.
        var tree=Proposed(Anchor!.Value);Must(tree is {Kind:"apple",Cultivar:key}&&tree.Pivot==new FinePoint(3,65)&&V.BuildCost(tree,0)==0,"Sortenbaum vom Regal am freien Punkt");  // ↳ Das bereits bezahlte Exemplar im Plan erkennen.
        Ui.OpenPlant(Valley.Atlas.Profiles["apple"].Ref);yield return 0;Hit("Apfelbaum platzieren");yield return 0;  // ↳ Im Pflanzenbuch einen neuen allgemeinen Baum wählen.
        Must(FreeLocation&&Anchor==null&&Proposed(tree.At).Cultivar==null&&V.BuildCost(Proposed(tree.At),0)==24,"Neuer Baum im Buch zum regulären Preis");  // ↳ Der Standardbaum darf die Sorte nicht übernehmen.
        KeyPress(Key.Y,true);yield return 0;  // ↳ Den alten Marktplan mit seinem ursprünglichen Baum wieder aufnehmen.
        Must(Anchor is Cell plot&&Proposed(plot)==tree&&V.BuildCost(Proposed(plot),0)==0&&V.F.Money==paid,"Zurück zum bereits bezahlten Baum am selben Punkt");  // ↳ Ein Sortentausch würde hier den falschen Preis und eine zweite Zahlung auslösen.
        Hit("Platzieren");yield return 0;LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;Drain();  // ↳ Den begonnenen Pflanzauftrag laden und fertigstellen.
        var loaded=ValleyStore.Decode(ValleyStore.Encode(V));  // ↳ Auch im fertigen Zustand müssen Sorte und Lager stimmen.
        var planted=loaded.By(loaded.S.Trees.Single().Id)!;  // ↳ Die einzige eigene Pflanzung prüfen.
        Must(planted.Cultivar==key&&planted.At==tree.At&&planted.Pivot==tree.Pivot&&loaded.InStore(key)==0&&loaded.F.Money==paid,"Ein Sortenbaum, nur die ursprüngliche Zahlung");  // ↳ Aus dem Kauf entsteht genau der gewählte Baum.
        LoadWorld(Valley.Create(263));yield return 0;  // ↳ Für beide Kübel einen getrennten Hof mit echtem Warenbestand nutzen.
        Must(V.Order("walk",V.Market.Door).Ok,"Mit zwei Kübeln zur Ausgabe");Drain();  // ↳ Die Hauslieferung beginnt beim Markt.
        const string lavender="FL-114",curry="FL-032";  // ↳ Zwei unterschiedliche Kräuter aus demselben Regal.
        Must(V.Checkout(V.QuoteBasket([new(lavender,1),new(curry,1)])).Ok&&V.CollectGoods().Ok,"Lavendel und Currykraut kaufen");Drain();  // ↳ Beide Pflanzen müssen wirklich vorrätig sein.
        var afterPots=V.F.Money;  // ↳ Das Aufstellen verbraucht ausschließlich den gewählten Topf.
        IEnumerable<int> FromShelf(string term,string item){  // ↳ Je Pflanze denselben sichtbaren Regalweg benutzen.
            Hit("Handel");yield return 0;Hit("Fachmarkt");yield return 0;  // ↳ Zuerst die Artikelliste des Markts öffnen.
            var box=Ui.Widget<LineEdit>("retail.search");box.Text=term;box.EmitSignal(LineEdit.SignalName.TextChanged,term);yield return 0;yield return 0;  // ↳ Die Treffer nach dem echten Pflanzennamen filtern.
            Hit("Artikel "+item);yield return 0;Hit("Gartenplatz");yield return 0;  // ↳ Den Entwurf noch ohne Kauf beginnen.
            Must(FreeLocation&&Plan=="pot"&&PotKey==item&&Anchor==null,"Kübelwahl "+term);  // ↳ Die neue Wahl muss zunächst unabhängig vom alten Standort sein.
        }  // ↳ Ende der Artikelauswahl.
        foreach(var f in FromShelf("Lavendel",lavender))yield return f;  // ↳ Ein frei platziertes Exemplar zunächst nur planen.
        World.Focus(new(0,0,2),23);World.Pitch=1.15f;World.Yaw=0;World.Camera(V,0,true);yield return 0;  // ↳ Einen erreichbaren Punkt in der freien Wiese anpeilen.
        var spot=World.Eye.UnprojectPosition(World.OnGround(new(.46f,0,1.65f)));BrushEvent(spot,true);BrushEvent(spot,false);yield return 0;  // ↳ Beide Zentimeterwerte für den Vergleich merken.
        var pot=Proposed(Anchor!.Value);Open("");yield return 0;  // ↳ Den Lavendelplatz beim Wechsel zum Fachmarkt speichern.
        foreach(var f in FromShelf("Currykraut",curry))yield return f;  // ↳ Ein anderes gekauftes Kraut öffnen.
        KeyPress(Key.Y,true);yield return 0;Must(Anchor is Cell pos&&Proposed(pos)==pot&&pot.Display==lavender,"Lavendel samt freiem Standort fortgesetzt");  // ↳ Nur den ersten Entwurf wieder aufnehmen.
        Hit("Platzieren");yield return 0;var garden=ValleyStore.Decode(ValleyStore.Encode(V));  // ↳ Die Zuordnung aus dem Spielstand lesen.
        Must(garden.InStore(lavender)==0&&garden.InStore(curry)==1&&garden.F.Money==afterPots&&garden.S.Sites.Single(s=>s.Display==lavender).Pivot==pot.Pivot,"Nur Lavendel am gewählten Punkt, Currykraut bleibt im Lager");  // ↳ Ein Topf, eine Lagerentnahme und keine Zusatzkosten.
        GD.Print("OK BAURÜCKKEHR 3D · Schuppen für 85 statt 340 €, alter Entwurf mit 19 Grad, Markt und Pflanzenbuch, ein Sortenbaum und richtiger Kübel nach Laden");  // ↳ Erst nach allen Eingabewegen melden.
    }  // ↳ Ende der direkten Planungsprobe.
    IEnumerable<int> ShedGripChecks(){  // ↳ Direkte Bauplanung aus der Kühltechnik ohne vorhandenes Lagergebäude.
        phase="Schuppen aus der Kühltechnik";LoadWorld(Valley.Create(263));V.F.Money=200;yield return 0;  // ↳ Ein einzelner Bauauftrag ist bezahlbar.
        var before=ValleyStore.Encode(V);int space=V.Capacity,id=V.F.Next;  // ↳ Die Vorschau darf weder Geld noch Lagerplätze oder Kennungen verändern.
        Must(!V.S.Sites.Any(b=>b.Owner==0&&b.Kind=="shed"),"Hof ohne Schuppen");  // ↳ Der Einstieg ist nur vor dem ersten Schuppen sichtbar.
        Hit("Handel");yield return 0;Hit("Lieferungen");yield return 0;Hit("Kühltechnik");yield return 0;  // ↳ Den echten Hinweis für fehlende Kühlräume öffnen.
        Must(Ui.FreightTip.Contains("Schuppen planen"),"Kühlhinweis ohne Gebäude");  // ↳ Einbau ist vor dem ersten Schuppen unmöglich.
        Hit("Schuppen planen   ·   "+Bloom.Euro.Show(Spec.All["shed"].Price));yield return 0;  // ↳ Der angezeigte Baupreis gehört zur Schaltfläche.
        Must(Panel=="build"&&Plan=="shed"&&FreeLocation&&Anchor==null&&Moving==0,"Freie Erstplatzierung aus der Kühltechnik");  // ↳ Keine zusätzliche Wahl in der Bauliste voraussetzen.
        World.Focus(new(2,0,3),20);World.Pitch=1.12f;World.Yaw=0;World.Camera(V,0,true);yield return 0;  // ↳ Auch der nördliche Teil des gedrehten Entwurfs bleibt frei sichtbar.
        Vector2 GroundPoint(int x,int z){  // ↳ Die Mauspositionen aus den vorgegebenen Weltzentimetern gewinnen.
            var p=World.Eye.UnprojectPosition(World.OnGround(new(x/100f,0,z/100f)));  // ↳ Die Geländeprojektion entspricht der normalen Eingabe.
            Must(GetViewport().GetVisibleRect().HasPoint(p)&&!Ui.Covered(p),"Schuppengriff frei sichtbar");return p;  // ↳ Die Leisten dürfen keinen Punkt verdecken.
        }  // ↳ Ende der Zielwahl.
        void Check(int x,int z){  // ↳ Ort und Drehung vor der Zahlung am sichtbaren Entwurf abgleichen.
            Must(Anchor is Cell a&&Pivot is FinePoint q&&a.X*100+q.X==x&&a.Z*100+q.Z==z&&Bearing==12&&World.StandPreviewAt(x,z,true),"Drehung und Griffversatz am Schuppen");  // ↳ Die Modellmitte bleibt vom Zeiger entfernt.
            Must(before.SequenceEqual(ValleyStore.Encode(V)),"Kein Kauf während der Lageprüfung");  // ↳ Auch der Abbruch lässt den Hof unverändert.
        }  // ↳ Ende der Entwurfskontrolle.
        var place=GroundPoint(179,347);BrushEvent(place,true);BrushEvent(place,false);yield return 0;  // ↳ Zunächst den freien Mittelpunkt setzen.
        Ui.Widget<HSlider>("bearing").Value=12;yield return 0;yield return 0;Check(179,347);  // ↳ Der Schuppen ist nun leicht gedreht.
        var grip=GroundPoint(59,187);var target=GroundPoint(94,171);  // ↳ 1,60 m nördlich liegt der Griff außerhalb der ungedrehten Tiefe, aber auf dem gedrehten Grundriss.
        BrushEvent(grip,true);BrushEvent(target);yield return 0;Check(214,331);  // ↳ Bereits vor der Freigabe wandert die Mitte um 35 und minus 16 Zentimeter.
        KeyPress(Key.Escape);BrushEvent(target,false);yield return 0;Check(179,347);  // ↳ Die Rücknahme bewahrt den Winkel und den Ausgangsort.
        BrushEvent(grip,true);BrushEvent(target);BrushEvent(target,false);yield return 0;yield return 0;Check(214,331);  // ↳ Beim zweiten Zug bleibt das bestätigbare Ziel stehen.
        void LoseFocus(){  // ↳ Die echte Fensterbenachrichtigung gezielt ohne Wechsel des Betriebssystemfensters prüfen.
            bool testing=Testing;Paused=false;  // ↳ Jeder Durchgang muss die Pause neu auslösen.
            try{Testing=false;_Notification((int)NotificationWMWindowFocusOut);}  // ↳ Nur für diesen synchronen Aufruf den normalen Spielzweig verwenden.
            finally{Testing=testing;}  // ↳ Vor jedem weiteren Ereignis und jedem Bild gilt wieder der Prüfmodus.
            Must(Paused&&!pressWorld&&Drag==null&&siteDrag==null,"Fokusverlust pausiert und löst die Maustaste");  // ↳ Kein Ziehen darf nach der Rückkehr weiterlaufen.
            Must(Panel=="build"&&FreeLocation&&Anchor==new Cell(2,3)&&Pivot==new FinePoint(14,31),"Fokusverlust hat den freien Schuppenentwurf verworfen");  // ↳ Der zuvor gesetzte Mittelpunkt ist weiterhin ausgewählt.
        }  // ↳ Ende des simulierten Fensterwechsels.
        LoseFocus();yield return 0;Check(214,331);  // ↳ Ein fertig gezogener, noch nicht gekaufter Entwurf bleibt stehen.
        BrushEvent(target,true);BrushEvent(grip);yield return 0;Check(179,347);  // ↳ Den gedrehten Entwurf am selben Griff wieder zurückziehen.
        LoseFocus();BrushEvent(grip,false);yield return 0;Check(214,331);  // ↳ Nur den laufenden Zug verwerfen und das verspätete Loslassen ignorieren.
        Must(Ui.HasAction("Platzieren")&&Paused,"Nach Fokusverlust auf bewusste Freigabe warten");  // ↳ Die Vorschau hat bis hierhin keinen Bau ausgelöst.
        foreach(var frame in BrushClick("Platzieren"))yield return frame;  // ↳ Erst der sichtbare Bauauftrag darf Geld kosten.
        var loaded=ValleyStore.Decode(ValleyStore.Encode(V));var shed=loaded.By(id);  // ↳ Die tatsächliche Gebäudekennung nach dem Laden verfolgen.
        Must(shed is {Kind:"shed",Owner:0,Degrees:12,At:{X:2,Z:3},Pivot:{X:14,Z:31}}&&loaded.F.Money==115&&loaded.Capacity==space+40&&loaded.Cold(id)==null,"Ein Schuppen für 85 Euro, noch ohne Kühltechnik");  // ↳ Der Direkteinstieg kauft keine Kühlanlage mit.
        GD.Print("OK FOKUSGRIFF 3D · Fensterbenachrichtigung nach und während des Ziehens, Pause, Rückkehr zur freien Lage, ein Kauf nach Freigabe");  // ↳ Geprüft ist die Reaktion auf das Signal und kein echter Wechsel des Systemfensters.
        GD.Print("OK SCHUPPENGRIFF 3D · Kühltechnik ohne Schuppen, gedrehte Grundfläche, Abbruch, Zentimeterlage, Baupreis und Lager nach Laden");  // ↳ Erst nach Prüfung des bezahlten Gebäudes melden.
    }  // ↳ Ende der Bauprobe aus den Lieferungen.
    IEnumerable<int> TerraceReturnChecks(){  // ↳ Vom eigenen freien Terrassenentwurf in die Sitzplatzvorschau und wieder zurück.
        phase="Terrasse nach Abbruch";LoadWorld(Valley.Create(263));V.F.Money=200;Paused=true;yield return 0;  // ↳ Der Hof kann sowohl die eigene Terrasse als auch den Vorschlag bezahlen.
        World.Focus(new(2,0,3),20);World.Pitch=1.12f;World.Yaw=.2f;World.Camera(V,0,true);yield return 0;  // ↳ Der Ausgangsblick unterscheidet sich von der Sitzplatzkamera.
        Hit("Bauen");yield return 0;Hit("Gartenterrasse");yield return 0;  // ↳ Noch keine gespeicherte Vorlage und keine bestehende Terrasse.
        var at=World.Eye.UnprojectPosition(World.OnGround(new(2.14f,0,3.31f)));  // ↳ Ein echter Weltklick abseits der Zellmitte.
        Must(!Ui.Covered(at),"Baupunkt der Terrasse sichtbar");BrushEvent(at,true);BrushEvent(at,false);yield return 0;  // ↳ Lage zuerst frei abstecken.
        Ui.Widget<HSlider>("bearing").Value=17;yield return 0;yield return 0;  // ↳ Ein Vierteldrehungsraster genügt nicht als Rückkehrnachweis.
        var saved=ValleyStore.Encode(V);var target=World.Target;var distance=World.Distance;var pitch=World.Pitch;var yaw=World.Yaw;  // ↳ Hof und Kamerawunsch getrennt von der Vorschau festhalten.
        var resume=ResumeDraft;  // ↳ Die letzte bewusst verlassene Planung darf durch das Nachschlagen nicht ersetzt werden.
        void DraftBack(string exit){  // ↳ Die sichtbare Vorschau muss unverändert baubar sein.
            Must(Panel=="build"&&Tool=="build"&&Plan=="terrace"&&Moving==0&&FreeLocation&&Anchor==new Cell(2,3)&&Pivot==new FinePoint(14,31)&&Bearing==17,"Freie Terrasse fehlt · "+exit);  // ↳ Ein neuer Bauplan ohne Mittelpunkt ist kein Rückweg.
            Must(World.SeatModels==0&&World.StandPreviewAt(214,331,true)&&Ui.HasAction("Platzieren")&&Ui.Widget<HSlider>("bearing").Value==17,"Baubare Terrasse und Winkel · "+exit);  // ↳ Die vorgeschlagenen Gegenstände verschwinden, das eigene Modell bleibt.
            Must(World.Target.IsEqualApprox(target)&&World.Distance==distance&&World.Pitch==pitch&&World.Yaw==yaw&&ResumeDraft==resume,"Blick und Fortsetzung · "+exit);  // ↳ Der Vorschlag darf den Kamerastand nicht übernehmen.
            Must(saved.SequenceEqual(ValleyStore.Encode(V)),"Keine Zahlung, Bestellung oder Bauphase · "+exit);  // ↳ Die Vorschau wird nie beauftragt.
        }  // ↳ Ende der gemeinsamen Rückkehrprüfung.
        DraftBack("vor dem Öffnen");  // ↳ Bereits die Ausgangslage muss gültig sein.
        foreach(string exit in new[]{"Abbrechen","ohne Vorschlag","Escape"}){  // ↳ Beide Schaltflächen und den Tastaturweg getrennt bedienen.
            Hit("Sitzplatz gestalten");yield return 0;yield return 0;  // ↳ Den bisherigen Standort vorübergehend verlassen.
            Must(Panel=="retreat"&&World.SeatModels>0&&World.Distance!=distance,"Sitzplatzvorschau aktiv");  // ↳ Ein wirkungsloser Knopf würde die Probe sonst bestehen.
            if(exit=="Abbrechen"){  // ↳ Einmal F1 in der Beratung (BP-136.01).
                KeyPress(Key.F1);yield return 0;Must(Ui.Explaining&&Ui.GuideTopic=="retreat","Hilfe zur Sitzplatzberatung · "+Ui.GuideTopic);  // ↳ F1 erklärt Wunsch, Lagen und Bau statt der allgemeinen Hilfe.
                KeyPress(Key.Escape);yield return 0;Must(!Ui.Explaining&&Panel=="retreat"&&World.SeatModels>0,"Beratung nach der Hilfe");  // ↳ Escape schließt nur die Hilfe, die Vorschau bleibt.
            }  // ↳ Danach verlässt jeder Weg die Beratung wie bisher.
            if(exit=="ohne Vorschlag"){  // ↳ Im bearbeiteten Wunsch ist noch keine neue Variante ausgewählt.
                var wish=Ui.Widget<LineEdit>("seat.wish");wish.Text="Schattiger Sitzplatz";wish.EmitSignal(LineEdit.SignalName.TextChanged,wish.Text);yield return 0;  // ↳ Dieselbe Texteingabe wie bei der Sitzplatzberatung.
                Must(World.SeatModels==0,"Leere Vorschau nach Wunschänderung");  // ↳ Die alternative Schaltfläche ist jetzt erreichbar.
            }  // ↳ Ende des Falls ohne Vorschlag.
            if(exit=="Escape")KeyPress(Key.Escape);else Hit("Entwurf verwerfen");  // ↳ Keine Zahlung und kein Ersetzen der eigenen Lage bestätigen.
            yield return 0;yield return 0;DraftBack(exit);  // ↳ Erst nach dem Neuaufbau von Bauleiste und Modell prüfen.
        }  // ↳ Ende der drei Abbrüche.
        GD.Print("OK TERRASSENRÜCKWEG 3D · 17 Grad, freie Zentimeterlage, Abbruch mit und ohne Vorschlag, Escape, Kamerarückkehr und unveränderter Hof");  // ↳ Die Übernahme eines Vorschlags bleibt Gegenstand der vorhandenen Sitzplatzprobe.
    }  // ↳ Ende der Bedienprobe für den eigenen Terrassenentwurf.
    IEnumerable<int> FreeBuildChecks(){  // ↳ Prüft Weltklick, Kollision, Rasterwahl und Kurvenenden.
        foreach(var frame in TerraceReturnChecks())yield return frame;  // ↳ Eine abgelehnte Sitzplatzidee gibt den eigenen Entwurf wieder frei.
        foreach(var frame in DirectSiteChecks())yield return frame;  // ↳ Vor der eigentlichen Platzierung die Herkunft des Entwurfs prüfen.
        foreach(var frame in ShedGripChecks())yield return frame;  // ↳ Freie Planung aus der Kühltechnik zusätzlich zur Bauliste prüfen.
        foreach(var frame in RaisedDragChecks())yield return frame;  // ↳ Die Leuchte prüft den Zug bei geänderter Höhe und nach Kamerawechsel.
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
        foreach(int frame in StandDragChecks(false))yield return frame;  // ↳ Den neuen Stand vor der Bezahlung ziehen und die Abbrüche prüfen.
        Hit("Platzieren");yield return 0;  // ↳ Baut den ersten Stand über die sichtbare Schaltfläche.
        MouseAt(3.19f,3.35f,true);MouseAt(3.19f,3.35f,false);yield return 0;  // ↳ Führt den zweiten Stand einen Zentimeter in die Wand.
        Must(Anchor!=null&&!SiteCheck(Proposed(Anchor.Value)).Ok&&V.F.Money==432,"Überschneidung ohne zweite Zahlung");  // ↳ Der Entwurf bleibt korrigierbar.
        KeyPress(Key.Right,true);yield return 0;  // ↳ Schiebt den Stand genau bis an die gemeinsame Kante.
        Must(Pivot==new FinePoint(20,35)&&SiteCheck(Proposed(Anchor!.Value)).Ok,"Ein Zentimeter schafft Platz");  // ↳ Verlangt eine neu bewertete Vorschau.
        Hit("Platzieren");yield return 0;  // ↳ Bestätigt den korrigierten Standort.
        Must(V.F.Money==364&&V.At(new(0,3))?.Kind=="stand"&&V.At(new(3,3))?.Kind=="stand","Zwei angrenzende Stände");  // ↳ Prüft die getrennte Buchung.
        Hit("Raster");yield return 0;Must(!FreeLocation,"Raster auf Wunsch");  // ↳ Die optionale Ausrichtung bleibt verfügbar.
        foreach(int frame in StandDragChecks(true))yield return frame;  // ↳ Den gebauten Stand bei freier Standortwahl an seiner Wandgrenze bewegen.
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
        foreach(var frame in FreePathStart("Gerade"))yield return frame;  // ↳ Für den neuen Anschluss einen eigenen unveränderten Hof öffnen.
        var cash=V.F.Money;Cell corner=new(-2,0);  // ↳ Die Feldmitte liegt im negativen Kartenbereich.
        MouseAt(-3.5f,.5f,true);MouseAt(-1.5f,.5f,false);yield return 0;  // ↳ Zwei Meter bis zur Mitte des Anschlussfelds zeichnen.
        Hit("Strecke bauen");yield return 0;  // ↳ Nur den ersten Schenkel freigeben.
        var original=V.At(corner)!;  // ↳ Die bekannte Kennung bleibt beim Anschluss erhalten.
        Hit("Punkte");yield return 0;  // ↳ Im selben Bauwerkzeug zur freien Punktfolge wechseln.
        void Turn(){  // ↳ Denselben Eckpunkt für Vorschau und Freigabe wählen.
            foreach(float z in new[]{.5f,2.5f}){MouseAt(-1.5f,z,true);MouseAt(-1.5f,z,false);}  // ↳ Die geplante Strecke führt nach Süden.
        }  // ↳ Ende der beiden Klicks.
        Turn();yield return 0;Ui.AuditPremium();  // ↳ Nur den Angebotszustand anzeigen.
        Must(RoadOK&&RoadHint.Contains("Anschluss")&&RoadHint.Contains(Bloom.Euro.Show(2))&&V.F.Money==cash-2,"Anschluss vor dem Kauf · "+RoadHint);  // ↳ Den Mehrpreis und die erste Zahlung prüfen.
        Hit("Kurve abbrechen");yield return 0;  // ↳ Den Anschluss ohne Kauf verwerfen.
        Must(V.At(corner)==original&&V.F.Money==cash-2&&Draft==null,"Erster Weg nach Verwerfen der Ecke");  // ↳ Ein Abbruch darf den Bestand nicht zurücknehmen.
        Turn();yield return 0;Hit("Strecke bauen");yield return 0;  // ↳ Dieselben Punkte jetzt bestätigen.
        var restored=ValleyStore.Decode(ValleyStore.Encode(V));  // ↳ Die Ecke aus dem echten Spielstand lesen.
        Must(restored.At(corner) is {Arc.Ink:not null} joint&&joint.Id==original.Id&&Math.Abs(joint.Area-1)<.0001&&restored.F.Money==cash-4,"Gemeinsame Ecke mit vier Metern nach Laden");  // ↳ Einmalige Zahlung und geschlossene Ecke.
        Hit("Bau zurücknehmen");yield return 0;  // ↳ Die letzte Verbindung wieder lösen.
        Must(V.At(corner)==original&&V.F.Money==cash-2,"Gerade nach Anschlussrücknahme");  // ↳ Erstattung auf den zweiten Kauf begrenzen.
        GD.Print("OK WEGECKE 3D · Gerade und Punktlinie, Vorschau, Verwerfen, Anschluss für zwei Euro, Laden und Rücknahme");  // ↳ Beide bestätigten Schenkel durch die Bauleiste prüfen.
        foreach(var frame in FreePathStart("Gerade"))yield return frame;  // ↳ Für den Abzweig einen eigenen unveränderten Hof öffnen (BP-015.01).
        var funds=V.F.Money;Cell meet=new(0,0);  // ↳ Das gemeinsame Feld liegt am Nullpunkt.
        MouseAt(-3f,.3f,true);MouseAt(3f,.3f,false);yield return 0;  // ↳ Sechs Meter quer durch zwei Feldreihen, beide nur teilweise belegt.
        Hit("Strecke bauen");yield return 0;  // ↳ Kauft den vorhandenen Weg.
        var piece=V.At(meet)!;  // ↳ Das Teilstück im späteren gemeinsamen Feld.
        Must(piece.Arc!=null&&piece.Area<1&&V.F.Money==funds-6,"Freie Gerade für den Abzweig");  // ↳ Sechs Quadratmeter Kies.
        MouseAt(.5f,3.5f,true);MouseAt(.5f,.6f,false);yield return 0;Ui.AuditPremium();  // ↳ Von Süden bis in die Mitte des Wegs, die Bauleiste im Angebotszustand prüfen.
        Must(MergeOffer&&RoadOK&&RoadHint.Contains("Einmündung · 1 gemeinsames Feld ganz belegt")&&MergeFields.SequenceEqual([meet])&&Ui.HasAction("Einmünden")&&!Ui.HasAction("Strecke bauen")&&V.F.Money==funds-6,"Einmünden vor dem Kauf · "+RoadHint);  // ↳ Die Vorschau nennt Anschlussstelle und Mehrkosten, gebucht ist nichts.
        PreviewStroke(null);  // ↳ So rechnet jedes Bild, solange der Zeiger auf der Bauleiste ruht, die fertige Strecke zählt mit ihrem letzten Punkt.
        Must(MergeOffer&&RoadOK&&Draft!=null&&MergeFields.SequenceEqual([meet]),"Einmünden bleibt beim Griff zur Bauleiste gewählt");  // ↳ Der Klick auf „Einmünden“ baute sonst ohne Einmündung und scheiterte.
        Hit("Einmünden");yield return 0;  // ↳ Die ausdrückliche Wahl baut die Einmündung.
        var merged=ValleyStore.Decode(ValleyStore.Encode(V));  // ↳ Die Einmündung aus dem echten Spielstand lesen.
        decimal paid=funds-merged.F.Money;  // ↳ Beide Käufe zusammen.
        Must(merged.At(meet) is {Arc:null} whole&&whole.Id==piece.Id&&merged.At(new(0,1))?.Arc!=null&&paid>6&&paid<10&&!MergeOffer&&MergeFields.Length==0&&
            merged.S.Sites.Where(s=>s.Owner==0&&s.Kind=="path").Sum(s=>s.Price)==paid,"Gemeinsames Feld nach Laden ganz belegt und einmal bezahlt");  // ↳ Bestandswert und Zahlungen stimmen überein.
        Hit("Bau zurücknehmen");yield return 0;  // ↳ Nur die Einmündung zurücknehmen.
        Must(V.At(meet)==piece&&V.At(new(0,1))==null&&V.F.Money==funds-6,"Rücknahme stellt das Teilstück wieder her");  // ↳ Der erste Weg bleibt unverändert.
        GD.Print($"OK WEGEINMÜNDUNG 3D · Abzweig an einer freien Geraden nur über Einmünden, Vorschau mit markiertem gemeinsamem Feld und Mehrkosten, {Bloom.Euro.Show(paid-6)} für Abzweig und Rest des gemeinsamen Felds, Laden und Rücknahme");  // ↳ Nachweis der Einmündung im Bauen-Fenster.
        foreach(var frame in FreeCurveChecks())yield return frame;  // ↳ Prüft die selbst geformte Kurve unabhängig vom festen Radius.
        foreach(var f in FreeInkChecks("Freihand"))yield return f;  // ↳ Folgt der gezogenen Linie über mehrere Mausbewegungen.
        foreach(var f in FreeInkChecks("Punkte"))yield return f;  // ↳ Vergleicht dieselbe Lage mit einzeln gesetzten Punkten.
        foreach(var frame in FencePanelChecks())yield return frame;  // ↳ Kurve, Punkte und Lücke vor der unveränderten Einzelprüfung bewegen.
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

    IEnumerable<int> FencePanelChecks(){  // ↳ Beide Formen im geladenen Spiel von beiden Seiten anlaufen und über die Karte verschieben.
        var bend=new CircularWalk(new(0,1),new(2,1),0,1,false){Ends=new(new(25,25),new(75,25)),Bend=new(new(1,3),new(50,25))};  // ↳ Gezeichneter Bogen um das mittlere Feld.
        var ink=bend with{Bend=null,Ink=new FreeTrace([new(25,125),new(150,270),new(275,125)])};  // ↳ Gleiche Enden mit eigenem Knick.
        foreach(var line in new[]{bend,ink}){  // ↳ Auch frei gewählte Punkte bleiben eine einzelne Linie.
            var farm=Valley.Create(17);Must(farm.BuildLine("fence",[],arc:line).Ok,"Freier Zaun vor dem Laden");  // ↳ Nur die ursprüngliche Linie kostet Geld.
            LoadWorld(ValleyStore.Decode(ValleyStore.Encode(farm)));yield return 0;  // ↳ Der Neubau ist jetzt ohne lokalen Beleg vorhanden.
            Cell west=new(1,1),mid=new(1,2),east=new(1,3);  // ↳ Drei benachbarte Zellen quer durch den Bogen.
            bool Passage()=>V.Map.Edge(west,mid)&&V.Map.Edge(mid,east)&&V.Map.Edge(east,mid)&&V.Map.Edge(mid,west);  // ↳ Alle vier Richtungen desselben kurzen Durchgangs prüfen.
            void Walk(Cell at){  // ↳ Wirklich gehen, statt nur die Entfernung abzufragen.
                Must(V.Order("walk",at).Ok,"Zugang "+at);Drain();Must(V.Player.At==at,"Ankunft "+at);  // ↳ Beide Seiten über den Umweg erreichen.
            }  // ↳ Ende von Walk.
            Must(!Passage(),"Mitte vor Teilabbau geschlossen");Walk(west);Walk(east);Walk(west);  // ↳ Der Zaun trennt die beiden begehbaren Seiten.
            var middle=V.S.Sites.Single(s=>s.Fence==line&&s.At==mid);  // ↳ Nur die mittlere Strebe entfernen.
            Inspect(middle.Id,false);yield return 0;Hit("Abbauen");yield return 0;Hit("Bestätigen");yield return 0;  // ↳ Tatsächlicher zweistufiger Abbauweg.
            Must(Passage(),"Durchgang nach Abbau");Walk(east);Walk(west);  // ↳ Der kurze Durchgang ist jetzt frei.
            var side=V.S.Sites.First(s=>s.Fence==line);int count=V.S.Sites.Count(s=>s.Fence==line);  // ↳ Die erhaltenen Teile bilden weiterhin eine Gruppe.
            World.Focus(new(0,0,2),20);World.Pitch=1.15f;World.Yaw=0;World.Camera(V,0,true);  // ↳ Der Griff und sein neues Ziel sind auf der Wiese sichtbar.
            Inspect(side.Id,false);yield return 0;Hit("Zaunlinie versetzen");yield return 0;  // ↳ Eigenen Inspektor öffnen.
            var before=ValleyStore.Encode(V);var balance=V.F.Money;  // ↳ Die Vorschau verändert weder Arbeit noch Kasse.
            var spans=FenceTrace.For(line)[side.At].Spans;var r=spans[spans.Count/2];var grip=(r.A+r.B)*.5f;  // ↳ Gleiche Griffmitte auch auf einer kurzen Teilstrebe.
            Vector2 Point(float x,float z)=>World.Eye.UnprojectPosition(World.OnGround(new(grip.X+x,0,grip.Y+z)));  // ↳ Projektion für eine echte Mausbewegung.
            var start=Point(0,0);var end=Point(.08f,1);Must(!Ui.Covered(start)&&!Ui.Covered(end),"Freier Zaungriff");  // ↳ Acht Zentimeter quer und ein Meter nach hinten.
            BrushEvent(start,true);BrushEvent(end);yield return 0;BrushEvent(end,false);yield return 0;  // ↳ Vorschau erst am Ziel prüfen.
            Must(Ui.HasAction("Zaun hierher")&&before.SequenceEqual(ValleyStore.Encode(V)),"Vorschau ohne Gehen oder Buchen · "+Ui.BlockReason("Zaun hierher"));  // ↳ Ein Zug allein verschiebt noch nichts.
            KeyPress(Key.Escape);yield return 0;Must(Selected==side.Id&&Ui.FenceDraft==null&&Ui.HasAction("Zaunlinie versetzen"),"Esc zum gewählten Zaun");  // ↳ Abbruch bleibt am ausgewählten Teil.
            Hit("Zaunlinie versetzen");yield return 0;BrushEvent(end,true);BrushEvent(end,false);yield return 0;  // ↳ Auch ein einzelner Klick reicht zur Freigabe.
            Shot("zaunumzug");Hit("Zaun hierher");yield return 0;  // ↳ Alle restlichen Teile genau einmal bewegen.
            LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;  // ↳ Erneutes Laden ohne Zugriff auf die Vorschau.
            Must(V.By(side.Id)?.Fence?.FenceDelta==new Cell(8,100)&&V.S.Sites.Count(s=>s.Fence!=null)==count&&V.By(middle.Id)==null,"Restlinie und Lücke nach Laden · "+V.By(side.Id)?.Fence?.FenceDelta);  // ↳ Keine Strebe ersetzen oder wieder erzeugen.
            Must(V.F.Money==balance&&V.Map.Edge(mid,east)&&V.Map.Edge(east,mid),"Freie Lücke ohne neue Kosten");  // ↳ Der versetzte Durchgang bleibt in beiden Richtungen offen.
        }  // ↳ Ende der beiden Linien.
        GD.Print("OK ZAUNGRIFF · Kurve und Punkte nach Laden beidseitig angelaufen, Teilabbau, Zug, Esc und Klick mit Lücke");  // ↳ Die Probe umfasst tatsächliche Bedienung und Laufwege.
    }  // ↳ Ende der Spielprobe.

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
        LoadWorld(loaded);yield return 0;  // ↳ Die geladene Zaunlinie besitzt keinen nachträglichen Rücknahmebeleg.
        var piece=V.S.Sites.First(s=>s.Fence==upright);  // ↳ Das echte Teilstück im geladenen Hof auswählen.
        Inspect(piece.Id,false);yield return 0;  // ↳ Den Inspektor wie bei der Auswahl im Hof öffnen.
        Must(!Ui.HasAction("Versetzen")&&Ui.BlockReason("Versetzen").Contains("Zaunform")&&Ui.BlockReason("Versetzen").Contains("kostenpflichtig")&&Ui.BlockReason("Versetzen")==V.LineMoveBlock(piece)&&!V.CanUndoLine&&V.F.Money==balance-2,"Zauninspektor erklärt den Schutz der Linie nach Laden");  // ↳ Die Auswahl darf keine zweite Buchung auslösen.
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
