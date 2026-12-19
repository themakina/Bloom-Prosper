using Godot;  // ↳ Prüft Geometrie, Farben und die tatsächlichen Schaltflächen.
namespace Tal;  // ↳ Nutzt den bestehenden Weltprüflauf.

public partial class Main{  // ↳ Prüft das Gestaltungswerkzeug direkt am gedrehten Tisch.
    void CheckChairMesh(Mesh original,Mesh painted,int number,bool seat){  // ↳ Vergleicht jede Fläche mit dem sichtbaren Ursprungsmodell.
        Must(original!=painted&&original.GetSurfaceCount()==painted.GetSurfaceCount(),"Eigene Stuhlgestaltung ohne zusätzliche Materialgruppen");  // ↳ Gemeinsame Vorlagen dürfen sich nicht ändern.
        int layers=0,changes=0;float low=10,high=0;  // ↳ Erfasst die Grenzen der tatsächlich geänderten Sitz- oder Gestellpunkte.
        for(int i=0;i<original.GetSurfaceCount();i++){  // ↳ Prüft auch Schirm, Tisch, Beschläge und Pflanzen.
            Must(original.SurfaceGetMaterial(i)==painted.SurfaceGetMaterial(i),"Material der Terrasse");  // ↳ Erhält Holz und Metall.
            using var a=original.SurfaceGetArrays(i);using var b=painted.SurfaceGetArrays(i);  // ↳ Vergleicht die echten Daten beider Geometrien.
            var points=a[(int)Mesh.ArrayType.Vertex].AsVector3Array();  // ↳ Die ursprünglichen Positionen bestimmen den gewählten Platz.
            Must(points.SequenceEqual(b[(int)Mesh.ArrayType.Vertex].AsVector3Array())&&a[(int)Mesh.ArrayType.TexUV].AsVector2Array().SequenceEqual(b[(int)Mesh.ArrayType.TexUV].AsVector2Array()),"Geometrie und Texturlage am Tisch");  // ↳ Auch die Holzmaserung bleibt erhalten.
            var before=a[(int)Mesh.ArrayType.Color].AsColorArray();var after=b[(int)Mesh.ArrayType.Color].AsColorArray();  // ↳ Nur Farbtöne dürfen abweichen.
            if(before.SequenceEqual(after))continue;  // ↳ Überspringt vollständig unveränderte Materialien.
            layers++;  // ↳ Nur ein Material darf sich ändern.
            for(int j=0;j<before.Length;j++){  // ↳ Prüft jeden veränderten Punkt einzeln.
                if(before[j]==after[j])continue;  // ↳ Die nicht gewählte Fläche ist kein Treffer.
                var p=points[j]-Architecture.TerraceTable;var at=number==1?Architecture.TerraceChair:Architecture.OtherChair;  // ↳ Bestimmt die Abweichung zur Stuhlmitte.
                Must(new Vector2(p.X-at.X,p.Z-at.Y).Length()<.39f,"Farbwechsel außerhalb von Stuhl "+number);  // ↳ Erkennt Übergriffe auf Tisch und Nachbarstuhl.
                low=Math.Min(low,p.Y);high=Math.Max(high,p.Y);changes++;  // ↳ Misst die Höhe unabhängig von der Tischdrehung.
            }  // ↳ Beendet die Punktprüfung.
        }  // ↳ Schließt den Modellvergleich ab.
        Must(layers==1&&changes>90&&(seat?low>.42f&&high<.48f:low<.03f&&high>.85f),"Nur gewählte Oberfläche · "+layers+" / "+changes+" / "+low+" / "+high);  // ↳ Die Sitzlatten reichen niemals bis zur Lehne.
    }  // ↳ Beendet die unabhängige Geometrieprobe.
    void CheckParasolMesh(Mesh original,Mesh painted,bool cloth){  // ↳ Misst die geänderten Dreiecke am echten Modell unabhängig von der Preisberechnung.
        Must(original!=painted&&original.GetSurfaceCount()==painted.GetSurfaceCount(),"Eigene Schirmvorschau");  // ↳ Die Materialgruppen selbst bleiben gleich.
        int layers=0,triangles=0;double area=0;  // ↳ Ermittelt die tatsächlich gefärbte Fläche beider Materialien getrennt.
        for(int i=0;i<original.GetSurfaceCount();i++){  // ↳ Kontrolliert auch Stühle, Tisch und Blumenkübel.
            Must(original.SurfaceGetMaterial(i)==painted.SurfaceGetMaterial(i),"Schirmmaterial erhalten");  // ↳ Andere Texturen würden das Muster verfälschen.
            using var a=original.SurfaceGetArrays(i);using var b=painted.SurfaceGetArrays(i);  // ↳ Vergleicht beide Zustände derselben Terrasse.
            var points=a[(int)Mesh.ArrayType.Vertex].AsVector3Array();var ids=a[(int)Mesh.ArrayType.Index].AsInt32Array();  // ↳ Benutzt die echten Modellkoordinaten.
            Must(points.SequenceEqual(b[(int)Mesh.ArrayType.Vertex].AsVector3Array())&&ids.SequenceEqual(b[(int)Mesh.ArrayType.Index].AsInt32Array()),"Schirmform erhalten");  // ↳ Nur die Farbe darf sich ändern.
            Must(a[(int)Mesh.ArrayType.TexUV].AsVector2Array().SequenceEqual(b[(int)Mesh.ArrayType.TexUV].AsVector2Array()),"Gewebe und Maserung erhalten");  // ↳ Die Lage der Materialstruktur bleibt gleich.
            var before=a[(int)Mesh.ArrayType.Color].AsColorArray();var after=b[(int)Mesh.ArrayType.Color].AsColorArray();  // ↳ Unterschiedliche Farbtöne betreffen nur einen Teil.
            if(before.SequenceEqual(after))continue;  // ↳ Zählt keine unveränderten Gruppen.
            layers++;  // ↳ Genau eine Materialgruppe erhält andere Grundtöne.
            for(int j=0;j<ids.Length;j+=3){  // ↳ Prüft die drei Ecken jedes betroffenen Dreiecks.
                int u=ids[j],v=ids[j+1],w=ids[j+2];  // ↳ Liest die tatsächliche Dreiecksfolge.
                if(before[u]==after[u]&&before[v]==after[v]&&before[w]==after[w])continue;  // ↳ Helle Kontrastbahnen und Beschläge bleiben unberührt.
                var mid=(points[u]+points[v]+points[w])/3-Architecture.TerraceTable;  // ↳ Bestimmt die Lage zum Mittelpunkt des Schirms.
                int strip=(int)Mathf.Floor(Mathf.PosMod(Mathf.Atan2(mid.Z,mid.X),Mathf.Tau)*10/Mathf.Tau);  // ↳ Jede zweite Stoffbahn hat den hellen Kontrastton.
                Must(cloth?mid.Y>1.86f&&strip%2==0:mid.Y>=.089f&&mid.Y<=2.421f&&new Vector2(mid.X,mid.Z).Length()<.025f,"Farbe außerhalb des gewählten Schirmteils");  // ↳ Erkennt auch Änderungen an Sitzlatten oder Streben.
                area+=(points[v]-points[u]).Cross(points[w]-points[u]).Length()*.5;triangles++;  // ↳ Zählt die Stofffläche einseitig und den Mast rundum.
            }  // ↳ Ende der Dreiecksprobe.
        }  // ↳ Ende des Materialvergleichs.
        Must(layers==1&&triangles==(cloth?180:64)&&Math.Round(area,2)==(cloth?2.80:.32),$"Schirmfläche · {layers} Gruppen, {triangles} Dreiecke, {area} m²");  // ↳ Vergleicht mit den angebotenen Teilflächen.
    }  // ↳ Ende der Modellprobe.
    IEnumerable<int> ParasolChecks(int id){  // ↳ Die vorhandene Terrasse ist bereits schräg versetzt und trägt bezahlte Stuhlfarben.
        var cash=V.F.Money;var before=V.By(id)!.ChairColours;int stock=V.Stock;  // ↳ Hält den Zustand vor dem ersten Schirmauftrag fest.
        var original=World.ChairMesh(id);var other=World.ChairMesh(id+3);int targets=0;  // ↳ Vergleicht den gleich gebauten Nachbartisch derselben Stoffvariante.
        void Visible(bool cloth){  // ↳ Prüft die Kamera an der gedrehten Terrasse und die freie Sicht neben der Farbwahl.
            World.Camera(V,0,true);var site=V.By(id)!;  // ↳ Stellt den aktuellen Blick ohne Übergangszeit her.
            var centre=World.OnGround(WorldView.Locate(site)+Architecture.TerraceTable.Rotated(Vector3.Up,-Mathf.DegToRad(site.Degrees)));  // ↳ Bezieht die Drehung des versetzten Tischs ein.
            var point=centre+Vector3.Up*(cloth?2.38f:1.38f);var pixel=World.Eye.UnprojectPosition(point);  // ↳ Zeigt oben die Stoffmitte und unten den Holzschaft.
            Must(GetViewport().GetVisibleRect().HasPoint(pixel)&&!Ui.Covered(pixel),"Schirmziel verdeckt · "+pixel);  // ↳ Kein Bedienelement darf auf dem Ziel liegen.
            Must(cloth?World.Eye.Position.Y>point.Y:World.Eye.Position.Y<centre.Y+1.9f,"Kamerahöhe am Schirm");  // ↳ Verhindert den Blick durch das Schirmdach auf den Mast.
        }  // ↳ Ende der Zielprüfung.
        Inspect(id,false);yield return 0;Hit("Stühle gestalten");yield return 0;Hit("Schirm");yield return 0;  // ↳ Öffnet die zusätzliche Wahl bei einem bereits eingerichteten Hof.
        Must(!Ui.HasAction("Schirm beauftragen"),"Unveränderter Schirm kostenlos");  // ↳ Ohne Farbwechsel ist kein Auftrag möglich.
        Hit("Lasur mischen");yield return 0;  // ↳ Prüft die freie Mischung an den tatsächlichen Stoffbahnen.
        Ui.Widget<HSlider>("lasur.rot").Value=52;Ui.Widget<SpinBox>("lasur.gruen.number").Value=109;Ui.Widget<HSlider>("lasur.blau").Value=170;  // ↳ Mischt genau den in der Fachprobe verwendeten Ton.
        yield return 0;yield return 0;Visible(true);targets+=Ui.AuditFaces();CheckParasolMesh(original,World.ChairMesh(id),true);  // ↳ Kontrolliert alle gefärbten Bahnen und den Volant.
        KeyPress(Key.F1);yield return 0;Must(Ui.Explaining&&Ui.GuideTopic=="stuhl","Schirmhilfe");KeyPress(Key.Escape);yield return 0;  // ↳ Die gemeinsame Anleitung öffnet sich ohne Zahlung.
        Hit("Lasur aufnehmen");yield return 0;Hit("Schirm Mast");yield return 0;  // ↳ Die Pipette enthält eine Stofffarbe.
        Must(!Ui.HasAction("Lasur übertragen")&&!Ui.HasAction("Schirm beauftragen"),"Stofffarbe nicht auf Mast übertragen");  // ↳ Schützt unterschiedliche Teile vor Übertragung.
        Hit("Stuhl 2");yield return 0;Must(!Ui.HasAction("Lasur übertragen"),"Stofffarbe nicht auf den Sitz übertragen");  // ↳ Auch die andere Art am selben Tisch bleibt unabhängig.
        Hit("Schirm");yield return 0;Hit("Lasur übertragen");yield return 0;Hit("Lasur abbrechen");yield return 0;  // ↳ Verwirft die übertragene Mischung erneut.
        Must(V.By(id)!.ChairColours==before&&V.F.Money==cash&&World.ChairMesh(id+3)==other&&Paused,"Abbruch ohne Schirmzahlung");  // ↳ Pause, Bestand und Nachbar bleiben unverändert.
        Hit("Stühle gestalten");yield return 0;Hit("Schirm");yield return 0;Hit("Lasur zuletzt");yield return 0;  // ↳ Kein Eintrag ohne Auftrag.
        Must(!Ui.HasAction("Farbton #346DAA")&&!Ui.HasAction("Lasur übertragen"),"Leere Stoffliste und Pipette nach Abbruch");  // ↳ Der Entwurf zählt nicht als bezahlte Farbe.
        Hit("Lasur Farbfelder");yield return 0;Hit("Lasur Fjord");yield return 0;Hit("Schirm beauftragen");yield return 0;yield return 0;  // ↳ Bezahlt nur die Stoffbahnen.
        var fabric=World.ChairMesh(id);CheckParasolMesh(original,fabric,true);  // ↳ Vergleicht das bezahlte Modell mit demselben Tisch vor der Änderung.
        Must(V.By(id)!.ChairColours==(before with{Cloth=0x3c7183})&&V.F.Money==cash-3.78m,"Stoff am gewählten Tisch bezahlt");  // ↳ Prüft auch die bereits vorhandenen Sitzfarben.
        Hit("Stühle gestalten");yield return 0;Hit("Schirm");yield return 0;Hit("Lasur zuletzt");yield return 0;  // ↳ Ruft die bezahlte Stofffarbe auf.
        Must(Ui.HasAction("Farbton #3C7183"),"Stoff im Farbverlauf");Hit("Schirm Mast");yield return 0;  // ↳ Wechselt vom Tuch auf den Schaft.
        Must(!Ui.HasAction("Farbton #3C7183"),"Eigene Liste am Mast");Hit("Lasur Farbfelder");yield return 0;Hit("Lasur Kreide");yield return 0;yield return 0;  // ↳ Wählt eine andere Holzlasur.
        Visible(false);targets+=Ui.AuditFaces();CheckParasolMesh(fabric,World.ChairMesh(id),false);  // ↳ Zeigt den Mast unter den bezahlten Bahnen.
        Hit("Schirm beauftragen");yield return 0;yield return 0;  // ↳ Die Lasur wird getrennt bezahlt.
        var both=before with{Cloth=0x3c7183,Pole=0xe6dac4};  // ↳ Beide Stuhlfarben bleiben bestehen.
        Must(V.By(id)!.ChairColours==both&&V.F.Money==cash-4.21m&&V.Stock==stock&&World.ChairMesh(id+3)==other&&Paused,"Einzelauftrag ohne Neubuchung oder Lagerbewegung");  // ↳ Beide Käufe gehören nur zur gewählten Terrasse.
        var paid=World.ChairMesh(id);Inspect(id+3,false);yield return 0;Hit("Stühle gestalten");yield return 0;Hit("Schirm");yield return 0;  // ↳ Wählt die andere Terrasse ausdrücklich aus.
        Hit("Lasur zuletzt");yield return 0;Hit("Farbton #3C7183");yield return 0;yield return 0;  // ↳ Verwendet die zuletzt bezahlte Stofffarbe nur zur Ansicht.
        CheckParasolMesh(other,World.ChairMesh(id+3),true);Must(World.ChairMesh(id)==paid,"Keine Übertragung zum ersten Schirm");  // ↳ Die erste Instanz bleibt vollständig unverändert.
        KeyPress(Key.Escape);yield return 0;Must(World.ChairMesh(id+3)==other&&V.By(id+3)!.Chairs==null&&V.F.Money==cash-4.21m,"Zweite Vorschau kostenlos verworfen");  // ↳ Stellt den ursprünglichen Schirm am zweiten Tisch wieder her.
        Inspect(id,false);yield return 0;  // ↳ Kehrt zum bereits bezahlten Schirm zurück.
        Hit("Stühle gestalten");yield return 0;Hit("Schirm");yield return 0;Hit("Lasur Original");yield return 0;  // ↳ Ein unbestätigter Rückauftrag bleibt Vorschau.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));Paused=true;yield return 0;yield return 0;  // ↳ Lädt während der Vorschau mit den beiden bezahlten Farben.
        Must(V.By(id)!.ChairColours==both&&V.By(id+3)!.Chairs==null&&V.F.Money==cash-4.21m,"Schirmfarben nach Laden");  // ↳ Die unbestätigte Rückkehr zur Ausgangsfarbe entfällt.
        CheckParasolMesh(fabric,World.ChairMesh(id),false);  // ↳ Die geladenen Farben stimmen auch am sichtbaren Modell.
        GD.Print($"OK SCHIRMFARBE 3D · {GetWindow().Size} · {targets} Ziele · Stoff, Volant, Holzschaft, Kamera, Pipette, Abbruch, Einzelzahlung und Laden");  // ↳ Separater Nachweis im gemeinsamen Terrassenlauf.
    }  // ↳ Ende der Bedienprobe.
    IEnumerable<int> PauseChairChecks(int id){  // ↳ Prüft die Sitzwahl nach dem echten Farbauftrag an der versetzten Terrasse.
        Site Table()=>V.By(id)!;var before=Table().ChairColours;var cash=V.F.Money;  // ↳ Behält die vorhandenen Stuhl- und Schirmfarben als Gegenprobe.
        Inspect(id,false);yield return 0;Ui.AuditFaces();  // ↳ Öffnet die Platzwahl mit großer Schrift.
        var node=World.RefreshModels(V)[id];  // ↳ Merkt den Modellknoten vor dem Wechsel ohne Anstrich.
        Hit("Pausenplatz 2");yield return 0;  // ↳ Bestätigt den gegenüberliegenden Stuhl im Objektfenster.
        Must(Table().ChairColours==(before with{SecondChair=true})&&V.By(id+3)!.Chairs==null&&V.F.Money==cash&&!V.Busy,"Nur der gewählte Platz wechselt");  // ↳ Die Auswahl beginnt keine Pause.
        Must(World.RefreshModels(V)[id]==node,"Platzwahl ohne Modellwechsel");  // ↳ Die Auswahl verändert kein Bauteil.
        Open("");V.S.Body=V.S.Body with{Fatigue=40};  // ↳ Nutzt eine regulär mögliche Pause.
        Must(V.Perform(id,"sit").Ok,"Sitzpause vormerken");Inspect(id,false);yield return 0;  // ↳ Öffnet dieselbe Ansicht während des Anmarschs.
        Must(!Ui.HasAction("Pausenplatz 1")&&!Ui.HasAction("Pausenplatz 2")&&Ui.Faces.Count(f=>f.Id.StartsWith("Pausenplatz ")&&(f.Mode&(FaceMode.Disabled|FaceMode.Locked))!=0)==2,"Beide Stühle sichtbar gesperrt");  // ↳ Keine Umschaltung auf dem Hinweg.
        Ui.AuditFaces();Open("");  // ↳ Setzt die Probe ohne modales Fenster fort.
        double length=Valley.Length(V.Player.Jobs.Single());  // ↳ Leitet alle Schritte aus der realen Auftragsdauer ab.
        void AdvanceTo(double part){  // ↳ Lässt die Figur selbst laufen und aufstehen.
            for(int i=0;i<8000&&V.Player.Work<length*part;i++)V.Advance(.02);  // ↳ Ändert weder Position noch Arbeitsfortschritt von Hand.
            Must(V.Player.At==Table().Door&&V.Player.Work>=length*part,"Pausenfortschritt "+part);  // ↳ Auch die logische Position muss stimmen.
        }  // ↳ Beendet die begrenzte Wartephase.
        var frame=new Basis(Vector3.Up,Mathf.DegToRad(-Table().Degrees));var facing=frame*Architecture.OtherChairBasis;  // ↳ Vergleicht mit der Ausrichtung des realen zweiten Stuhls.
        var chair=(WorldView.ChairCentre(Table(),2) with{Y=0})-facing.Z*.04f;  // ↳ Der Sitz liegt leicht hinter der Brettmitte.
        void CheckWalk(bool back){  // ↳ Prüft die gezeichnete Figur auf dem Weg zwischen Stuhl und Eingang.
            var actor=World.Actor(V.Player);var door=WorldView.Locate(V.Player);var point=actor.Position with{Y=0};  // ↳ Die Füße bewegen sich unabhängig von der Bodenhöhe.
            var side=chair+facing.X*.56f;var toward=(side-door).Normalized();  // ↳ Der zweite Platz hat die Tür auf der anderen Seite der Lehne.
            Must((side-chair).Dot(frame.Z)>.5f&&!actor.Seated&&point.DistanceTo(door.Lerp(side,.5f))<.09f&&actor.Basis.Z.Dot(back?-toward:toward)>.97f,"Schritt an der Türseite · Rückweg "+back);  // ↳ Die Figur darf den Tisch nicht kreuzen.
        }  // ↳ Antritt und Abkehr müssen spiegelbildlich ausfallen.
        void CheckPose(){  // ↳ Liest die tatsächlichen Gelenke und den gezeichneten Platz.
            var actor=World.Actor(V.Player);float deck=World.Rise((float)Table().X,(float)Table().Z)+Architecture.TerraceTable.Y;  // ↳ Verwendet die Höhe des Terrassenpflasters.
            Must(actor.Seated&&(actor.Position with{Y=0}).DistanceTo(chair)<.02f&&actor.Basis.Z.Dot(facing.Z)>.99f,"Auf Stuhl 2 mit Blick zum Tisch");  // ↳ Am ersten Stuhl wären Ort und Blickrichtung falsch.
            Must(Math.Abs(actor.Position.Y+actor.HipHeight-deck-Architecture.TerraceSeatTop-.085f)<.02f&&Math.Abs(actor.BootSole(0).Y-deck)<.025f&&Math.Abs(actor.BootSole(1).Y-deck)<.025f,"Sitzhöhe und Bodenkontakt");  // ↳ Stellt beide Schuhe auf das Pflaster.
        }  // ↳ Verwendet vor und nach dem Laden dieselben Maße.
        AdvanceTo(.0425);for(int i=0;i<12;i++)yield return 0;CheckWalk(false);  // ↳ Halber Weg zwischen Zugang und Stuhl.
        AdvanceTo(.5);for(int i=0;i<12;i++)yield return 0;CheckPose();  // ↳ Kontrolliert die Pose in der Mitte der Pause.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));Paused=true;Open("");  // ↳ Erzeugt Figur und Terrasse neu.
        for(int i=0;i<12;i++)yield return 0;CheckPose();  // ↳ Ein gespeicherter Platz darf nicht zum ersten Stuhl springen.
        AdvanceTo(.9575);for(int i=0;i<12;i++)yield return 0;CheckWalk(true);  // ↳ Der Blick führt zurück zur Tür.
        Drain();yield return 0;Must(!World.Actor(V.Player).Seated&&V.Player.At==Table().Door&&V.S.Body.Fatigue<35,"Erholt am Zugang");  // ↳ Der gewöhnliche Auftrag schließt einmal ab.
        Inspect(id,false);yield return 0;Hit("Pausenplatz 1");yield return 0;  // ↳ Der beendete Auftrag gibt die Auswahl wieder frei.
        Must(Table().ChairColours==before&&V.F.Money==cash,"Ursprünglicher Platz mit allen Farben");  // ↳ Kein weiterer Farbauftrag wurde ausgelöst.
        GD.Print("OK PAUSENPLATZ 3D · Stuhl 2, zwei Terrassen, 22° Drehung, Antritt, Sperre, Sitzhöhe, Laden, Abkehr und Rückwahl ohne Modellwechsel");  // ↳ Trennt die Belegung von der Materialprüfung.
    }  // ↳ Beendet die Bedienprobe der Platzwahl.
    IEnumerable<int> ChairChecks(){  // ↳ Verbindet Farbauswahl, Übertragung, Abbruch und Laden.
        phase="Stühle";var saved=Desk;Desk=new(){HudSize=100,Size=113,Text=120,Still=true,Contrast=true,CompactNav=true,ColourAssist=true};  // ↳ Nutzt die Vergrößerung der Hausprobe.
        try{  // ↳ Stellt die persönlichen Anzeigeeinstellungen auch nach einem Fehler wieder her.
            var v=Valley.Create(263);v.F.Money=500;int id=v.F.Next;  // ↳ Beginnt mit einem Hof ohne individuelle Möbel.
            Must(v.Build("terrace",new(3,-4),1).Ok&&v.Build("path",new(0,0)).Ok&&v.Build("path",new(1,0)).Ok&&v.Build("terrace",new(-7,6)).Ok,"Zwei gleiche Sitzgruppen");  // ↳ Der Abstand von drei Kennungen nutzt dasselbe Ausgangsmodell.
            LoadWorld(ValleyStore.Decode(ValleyStore.Encode(v)));Open("");Paused=true;yield return 0;yield return 0;  // ↳ Lädt einen bisherigen Hof ohne Stuhlfarben.
            Site Seat()=>V.By(id)!;var cash=V.F.Money;var original=World.ChairMesh(id);var issues=Ui.FaceIssues.ToHashSet();int targets=0;  // ↳ Sichert Kasse, Geometrie und bestehende Hinweise.
            var nodes=World.RefreshModels(V);Must(World.ChairMesh(id+3)==original,"Gemeinsames Ausgangsmodell");  // ↳ Macht fehlerhafte Farbänderungen am dritten und vierten Stuhl sichtbar.
            void Visible(int n){  // ↳ Prüft die tatsächlich von der Kamera wiedergegebene Sitzmitte.
                World.Camera(V,0,true);var p=World.OnGround(WorldView.ChairCentre(Seat(),n))+Vector3.Up*.52f;  // ↳ Bezieht Gelände und Terrassendrehung ein.
                Must(World.Eye.Position.Y-p.Y<1.28f,"Blick unter dem Schirm · Stuhl "+n);  // ↳ Eine Projektion auf freie Bildpunkte allein erkennt einen verdeckenden Schirm nicht.
                var pixel=World.Eye.UnprojectPosition(p);Must(GetViewport().GetVisibleRect().HasPoint(pixel)&&!Ui.Covered(pixel),"Stuhl verdeckt · "+n+" · "+pixel);  // ↳ Auch ein vergrößertes Fenster lässt die Fläche frei.
            }  // ↳ Beendet die Sichtprobe.
            Inspect(id,false);yield return 0;Hit("Stühle gestalten");yield return 0;Hit("Lasur mischen");yield return 0;  // ↳ Der Einstieg gilt dem ersten Sitz.
            Ui.Widget<HSlider>("lasur.rot").Value=52;Ui.Widget<SpinBox>("lasur.gruen.number").Value=109;Ui.Widget<HSlider>("lasur.blau").Value=170;  // ↳ Nutzt dieselbe freie Mischung wie an der Hauswand.
            yield return 0;yield return 0;Visible(1);CheckChairMesh(original,World.ChairMesh(id),1,true);targets+=Ui.AuditFaces();  // ↳ Prüft die erste Sitzfläche und alle bedienbaren Ziele.
            yield return 0;yield return 0;Shot("stuhl-sitz");Hit("Lasur aufnehmen");yield return 0;Hit("Stuhl Gestell");yield return 0;  // ↳ Die Pipette enthält ausschließlich die Holzfarbe.
            Must(!Ui.HasAction("Lasur übertragen")&&World.ChairMesh(id)==original,"Keine Sitzlasur auf Metall");  // ↳ Der Teilwechsel verwirft den ersten Entwurf.
            Hit("Stuhl 2");yield return 0;Hit("Stuhl Sitzfläche");yield return 0;Hit("Lasur übertragen");yield return 0;yield return 0;  // ↳ Erfordert die ausdrückliche Auswahl des zweiten Sitzes.
            Visible(2);CheckChairMesh(original,World.ChairMesh(id),2,true);  // ↳ Der erste Sitz und die Gestelle bleiben im Original.
            Must(Seat().Chairs==null&&V.F.Money==cash&&World.ChairMesh(id+3)==original&&World.RefreshModels(V)[id]==nodes[id],"Entwurf ohne Buchung und ohne Knotenwechsel");  // ↳ Auch die benachbarte Terrasse bleibt unverändert.
            KeyPress(Key.F1);yield return 0;Must(Ui.Explaining&&Ui.GuideTopic=="stuhl","Stuhlhilfe");KeyPress(Key.Escape);yield return 0;  // ↳ Die Hilfe bezieht sich auf das gewählte Teil.
            Hit("Lasur abbrechen");yield return 0;Must(Seat().Chairs==null&&V.F.Money==cash&&World.ChairMesh(id)==original,"Abbruch des übertragenen Entwurfs");  // ↳ Verwirft beide vorläufigen Sitzfarben.
            Hit("Stühle gestalten");yield return 0;Must(!Ui.HasAction("Lasur übertragen"),"Pipette nach Abbruch leer");  // ↳ Ein neuer Auftrag beginnt ohne frühere Übernahme.
            Must(Ui.HasAction("Lasur zuletzt"),"Verlauf auch vor der ersten Zahlung erreichbar");  // ↳ Öffnet die Erklärung für eine noch leere Farbliste.
            Must(Ui.HasAction("Schirm"),"Schirm im Gestaltungsfenster nicht erreichbar");  // ↳ Prüft die Auswahl am eigenen Terrassentisch.
            Hit("Lasur zuletzt");yield return 0;targets+=Ui.AuditFaces();  // ↳ Prüft die noch leere Auswahl mit großer Schrift.
            Must(!Ui.HasAction("Farbton #346DAA"),"Abgebrochene Mischung fehlt im Verlauf");  // ↳ Das Übertragen allein zählt nicht als Zahlung.
            Hit("Lasur Farbfelder");yield return 0;  // ↳ Der normale Weg zu den festen Farben bleibt offen.
            Hit("Lasur Fjord");yield return 0;Hit("Stuhl beauftragen");yield return 0;yield return 0;  // ↳ Bezahlt nur die Sitzfläche von Stuhl eins.
            var paid=World.ChairMesh(id);CheckChairMesh(original,paid,1,true);var after=World.RefreshModels(V);  // ↳ Vergleicht die reale Instanz nach dem Auftrag.
            Must(after[id]!=nodes[id]&&after[id+3]==nodes[id+3]&&Seat().Chairs==new ChairFinish(SeatOne:0x3c7183)&&V.F.Money==cash-.73m,"Nur die ausgewählte Terrasse erneuert");  // ↳ Prüft den Modellwechsel mit dem neuen Zustandsvergleich.
            Hit("Stühle gestalten");yield return 0;Hit("Lasur zuletzt");yield return 0;Hit("Farbton #3C7183");yield return 0;  // ↳ Am bereits gestrichenen Sitz gibt es keinen zweiten Auftrag.
            Must(!Ui.HasAction("Stuhl beauftragen")&&Paused,"Keine Doppelzahlung im Farbverlauf");  // ↳ Die Pause bleibt bestehen.
            Hit("Stuhl Gestell");yield return 0;Must(!Ui.HasAction("Farbton #3C7183"),"Keine Sitzfarben am Gestell");  // ↳ Metall hat eine getrennte Liste.
            Hit("Stuhl 2");yield return 0;Hit("Stuhl Sitzfläche");yield return 0;Hit("Farbton #3C7183");yield return 0;yield return 0;  // ↳ Nur der gewählte Nachbarsitz erhält eine neue Vorschau.
            CheckChairMesh(paid,World.ChairMesh(id),2,true);targets+=Ui.AuditFaces();  // ↳ Kontrolliert die geänderten Sitzlatten und die Trefferflächen.
            Hit("Lasur abbrechen");yield return 0;Must(V.F.Money==cash-.73m&&World.ChairMesh(id+3)==original&&Seat().Chairs==new ChairFinish(SeatOne:0x3c7183),"Sitzvorschau kostenlos verworfen");  // ↳ Der erste Sitz bleibt bezahlt, die zweite Terrasse unverändert.
            Hit("Stühle gestalten");yield return 0;Hit("Lasur aufnehmen");yield return 0;Hit("Stuhl 2");yield return 0;Hit("Lasur übertragen");yield return 0;  // ↳ Übernimmt die bezahlte Farbe ohne Beleuchtung.
            CheckChairMesh(paid,World.ChairMesh(id),2,true);Hit("Stuhl beauftragen");yield return 0;yield return 0;  // ↳ Die zweite Freigabe betrifft nur Stuhl zwei.
            var pair=World.ChairMesh(id);Hit("Stühle gestalten");yield return 0;Must(!Ui.HasAction("Stuhl beauftragen"),"Gleicher Ton bleibt gesperrt");  // ↳ Keine Doppelzahlung.
            Hit("Stuhl 2");yield return 0;Hit("Stuhl Gestell");yield return 0;Hit("Lasur Kreide");yield return 0;yield return 0;  // ↳ Nur der zweite Metallrahmen erhält den hellen Lack.
            Visible(2);targets+=Ui.AuditFaces();CheckChairMesh(pair,World.ChairMesh(id),2,false);yield return 0;yield return 0;Shot("stuhl-gestell");  // ↳ Prüft Sitz und Metall unabhängig.
            Hit("Stuhl beauftragen");yield return 0;yield return 0;Open("");  // ↳ Bezahlt den Lack getrennt von den beiden Lasuren.
            Must(V.BuildSite(Seat() with{At=new(5,-3),Dir=0,Skew=22},id).Ok,"Terrasse schräg versetzen");  // ↳ Beide Plätze folgen der Drehung.
            LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));Paused=true;yield return 0;yield return 0;  // ↳ Öffnet den tatsächlich bezahlten Stand erneut.
            Must(Seat().Degrees==22&&Seat().Chairs==new ChairFinish(SeatOne:0x3c7183,SeatTwo:0x3c7183,FrameTwo:0xe6dac4)&&V.F.Money==cash-2.17m&&World.ChairMesh(id+3)==original,"Drei Aufträge und unangetastete Nachbarn nach Laden");  // ↳ Der dritte und vierte Stuhl blieben unverändert.
            CheckChairMesh(pair,World.ChairMesh(id),2,false);Inspect(id,false);yield return 0;Hit("Stühle gestalten");yield return 0;Visible(1);  // ↳ Prüft die Instanz in der schrägen Aufstellung.
            Hit("Lasur Honig");yield return 0;KeyPress(Key.Escape);yield return 0;CheckChairMesh(pair,World.ChairMesh(id),2,false);  // ↳ Esc verwirft auch nach Laden ausschließlich den Entwurf.
            foreach(string tone in new[]{"Honig","Salbei","Fjord","Kreide","Honig","Nuss"}){  // ↳ Vier Plätze mit Wiederholung und einer fünften Farbe belegen.
                Hit("Stühle gestalten");yield return 0;Hit("Lasur "+tone);yield return 0;Hit("Stuhl beauftragen");yield return 0;yield return 0;  // ↳ Jeder Eintrag kommt aus einem ausdrücklich bezahlten Auftrag.
            }  // ↳ Salbei ist nun die älteste verdrängte Farbe.
            Hit("Stühle gestalten");yield return 0;Hit("Lasur zuletzt");yield return 0;targets+=Ui.AuditFaces();  // ↳ Die gefüllte Auswahl muss bei 120 Prozent Text erreichbar bleiben.
            var colours=Ui.Faces.Where(face=>face.Id.StartsWith("Farbton #")).Select(face=>face.Id);  // ↳ Liest die tatsächliche Reihenfolge der Schaltflächen.
            Must(colours.SequenceEqual(new[]{"Farbton #684736","Farbton #C48639","Farbton #E6DAC4","Farbton #3C7183"}),"Vier jüngste verschiedene Sitzfarben · "+string.Join(", ",colours));  // ↳ Die Wiederholung zählt einmal, der älteste Ton entfällt.
            Hit("Stuhl 2");yield return 0;Hit("Farbton #C48639");yield return 0;Hit("Stuhl beauftragen");yield return 0;yield return 0;  // ↳ Übernimmt Honig am zweiten Sitz mit eigener Zahlung.
            Must(Seat().Chairs==new ChairFinish(SeatOne:0x684736,SeatTwo:0xc48639,FrameTwo:0xe6dac4)&&V.F.Money==cash-2.17m-7*.73m&&Paused,"Einzelpreis und Ziel beim Wiederverwenden");  // ↳ Gleicher Preis und unverändertes Gestell.
            Inspect(V.Home.Id,false);yield return 0;Hit("Haus gestalten");yield return 0;Hit("Lasur zuletzt");yield return 0;  // ↳ Wechselt vom Sitz zur eigenen Holzfassade.
            Must(!Ui.HasAction("Farbton #C48639")&&V.S.Finish==null,"Keine Sitzfarben im Wandverlauf");  // ↳ Auch Holz und Holz bleiben getrennt.
            Hit("Lasur abbrechen");yield return 0;  // ↳ Gibt die Ansicht an den Inspektor zurück.
            GD.Print("OK FARBVERLAUF STUHL · vier Töne, Reihenfolge, Wiederwahl, Materialgrenze, Pause und Einzelpreis");  // ↳ Meldet die abgeschlossene Bedienprobe.
            foreach(int frame in ParasolChecks(id))yield return frame;  // ↳ Prüft den Schirm auf dem bereits gedrehten und gestrichenen Terrassentisch.
            foreach(int frame in PauseChairChecks(id))yield return frame;  // ↳ Nutzt die fertig gestaltete und erneut geladene Terrasse.
            var found=Ui.FaceIssues.Except(issues).ToArray();Must(found.Length==0,string.Join(" / ",found));  // ↳ Untersucht Beschriftungen und Bedienflächen.
            GD.Print($"OK STUHLFARBEN 3D · {GetWindow().Size} · {targets} Ziele · zwei Tische, getrennte Teile, Pipette, Abbruch, 2,17 €, Modellwechsel und 22° nach Laden");  // ↳ Kennzeichnet den erfolgreich geprüften Ablauf.
        }finally{Desk=saved;Paused=false;}  // ↳ Gibt die Anzeige und die Simulation an den nächsten Lauf zurück.
    }  // ↳ Schließt die Stuhlprobe ab.
}  // ↳ Beendet die Erweiterung des Weltprüflaufs.
