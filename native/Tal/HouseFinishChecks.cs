using Godot;  // ↳ Prüft die tatsächlich gezeichneten Flächen und Bedienelemente.
namespace Tal;  // ↳ Erweitert die Weltprobe um die Holzschalung des Starthofs.

public partial class Main  // ↳ BP-018.07 verwendet dasselbe Haus im Inspektor, in der Szene und im Spielstand.
{  // ↳ Beginn der Renderprobe.
    void CheckWallMesh(Mesh original,Mesh painted,HouseSide side){  // ↳ Vergleicht sämtliche Farbwerte mit einem unveränderten zweiten Modell.
        Must(original!=painted&&original.GetSurfaceCount()==painted.GetSurfaceCount(),"Eigene Instanz mit gleichem Aufbau");  // ↳ Kein Überschreiben des Grundmodells.
        int changes=0,layers=0;float highest=0;  // ↳ Zählt Änderungen und kontrolliert auch die Spitze des Giebels.
        for(int i=0;i<original.GetSurfaceCount();i++){  // ↳ Bezieht Fenster, Beschläge und Dach ausdrücklich ein.
            Must(original.SurfaceGetMaterial(i)==painted.SurfaceGetMaterial(i),"Gemeinsames Material bleibt erhalten");  // ↳ Die Lasur nutzt die vorhandene Maserung.
            using var a=original.SurfaceGetArrays(i);using var b=painted.SurfaceGetArrays(i);  // ↳ Liest beide Netze ohne nachträgliche Änderung.
            var points=a[(int)Mesh.ArrayType.Vertex].AsVector3Array();  // ↳ Die Koordinaten sind lokal zur Hausmitte.
            Must(points.SequenceEqual(b[(int)Mesh.ArrayType.Vertex].AsVector3Array())&&a[(int)Mesh.ArrayType.TexUV].AsVector2Array().SequenceEqual(b[(int)Mesh.ArrayType.TexUV].AsVector2Array()),"Geometrie und Texturlage");  // ↳ Die Maserung darf bei einem Wechsel nicht springen.
            var before=a[(int)Mesh.ArrayType.Color].AsColorArray();var after=b[(int)Mesh.ArrayType.Color].AsColorArray();  // ↳ Messung vor Sonne, Schatten und Wetter.
            if(before.SequenceEqual(after))continue;  // ↳ Unberührte Materialien sind bereits geprüft.
            layers++;  // ↳ Nur die Schalung darf Farbänderungen enthalten.
            for(int j=0;j<before.Length;j++){  // ↳ Prüft jede veränderte Ecke gegen die gewählte Wand.
                if(before[j]==after[j])continue;  // ↳ Die übrigen Wände behalten den vorherigen Ton.
                var p=points[j];float depth=side switch{HouseSide.Eingang=>p.Z-1.755f,HouseSide.Rechts=>p.X-2.515f,HouseSide.Rückseite=>-p.Z-1.755f,_=>-p.X-2.515f};  // ↳ Prüft die vier äußeren Ebenen des 5,03 mal 3,51 Meter großen Landhauses.
                Must(depth is >=-.001f and <=.028f,"Farbwechsel außerhalb der gewählten Schalung");  // ↳ Die geneigten Bretter stehen höchstens 27 Millimeter vor.
                highest=Math.Max(highest,p.Y);changes++;  // ↳ Giebel und Bretter gehören zur gleichen Hausseite.
            }  // ↳ Ende des Farbvergleichs.
        }  // ↳ Ende der Materialprüfung.
        Must(layers==1&&changes>100&&highest>(side is HouseSide.Links or HouseSide.Rechts?4.5f:3.1f),"Nur die vollständige Wand einschließlich Giebel");  // ↳ Verhindert eine bloße Änderung des Farbfelds oder nur eines einzelnen Brettes.
    }  // ↳ Ende der Netzprüfung.

    IEnumerable<int> StainChecks(){  // ↳ Prüft den Bedienweg vom eigenen Haus bis zum geladenen Anstrich.
        var saved=Desk;Desk=new(){HudSize=100,Size=113,Text=120,Still=true,Contrast=true,CompactNav=true,ColourAssist=true};  // ↳ Belastet den Inspektor mit großen Beschriftungen.
        LoadWorld(Valley.Create(263));Open("");Paused=true;yield return 0;yield return 0;  // ↳ Beginnt an einem unveränderten Starthof.
        var issues=Ui.FaceIssues.ToHashSet();int targets=0,id=V.Home.Id;decimal cash=V.F.Money;  // ↳ Stellt die Ausgangslage für die Kostenprüfung fest.
        var copy=(MeshInstance3D)Architecture.Model("hut",V.AddressOf(V.Home).ModelKey);  // ↳ Die zweite Instanz teilt das bisherige Grundmodell.
        try{  // ↳ Die getrennte Vergleichsinstanz wird auch nach einem fehlgeschlagenen Test freigegeben.
            Must(copy.Mesh==World.HouseMesh,"Grundmodell am Anfang");  // ↳ Gleiche Modelle dürfen die Ausgangsgeometrie teilen.
            var other=V.S.Sites.First(b=>b.Kind=="house");Inspect(other.Id,false);yield return 0;  // ↳ Beginnt an einem Wohnhaus im Dorf.
            Must(!Ui.Shows("Haus gestalten")&&Target?.Id==other.Id,"Keine Lasur am Nachbarhaus");  // ↳ Die Auswahl eines fremden Hauses bleibt eine reine Auskunft.
            Inspect(id,false);yield return 0;targets+=Ui.AuditFaces();var yaw=World.Yaw;  // ↳ Der Inspektor soll den bisherigen Blick nach dem Abbruch wiederherstellen.
            Hit("Haus gestalten");yield return 0;targets+=Ui.AuditFaces();  // ↳ Der vorhandene Farbton darf nicht kostenpflichtig neu aufgetragen werden.
            Must(Ui.TipFor("Lasur beauftragen").Contains("bereits"),"Hinweis zum Originalton");  // ↳ Sperre auch für die Tastatur verständlich machen.
            foreach(var side in Enum.GetValues<HouseSide>()){  // ↳ Jede Seite muss einzeln erreichbar und im Modell eindeutig sein.
                Hit("Hausseite "+side);yield return 0;Hit("Lasur Fjord");yield return 0;  // ↳ Der Entwurf gilt ausschließlich für die sichtbare Seite.
                World.Camera(V,0,true);  // ↳ Prüft die endgültige Blicklage unabhängig vom Tempo der Kamerafahrt.
                var centre=World.OnGround(WorldView.Locate(V.Home));bool broad=side is HouseSide.Eingang or HouseSide.Rückseite;  // ↳ Vorderseite und Rückseite sind jeweils 5,03 Meter breit.
                foreach(int edge in new[]{-1,1}){  // ↳ Beide Enden der gewählten Wand müssen neben dem Inspektor sichtbar bleiben.
                    var point=new Vector3(edge*(broad?2.515f:1.755f),2.1f,broad?1.755f:2.515f).Rotated(Vector3.Up,(int)side*Mathf.Pi*.5f);  // ↳ Misst auf halber Wandhöhe.
                    var pixel=World.Eye.UnprojectPosition(centre+point);  // ↳ Projiziert die reale Hauskante ins aktuelle Fenster.
                    Must(GetViewport().GetVisibleRect().HasPoint(pixel)&&!Ui.Covered(pixel),"Wand verdeckt · "+side+" · "+pixel);  // ↳ Erkennt Überdeckung auch bei schmalem Seitenverhältnis.
                }  // ↳ Ende der Sichtlinienprüfung.
                CheckWallMesh(copy.Mesh,World.HouseMesh,side);  // ↳ Giebel, Rahmen und unveränderte Nachbarseiten prüfen.
                Must(V.F.Money==cash&&V.S.Finish==null,"Keine Buchung während der Vorschau");  // ↳ Der Speicherstand darf keinen Versuch enthalten.
                if(side==HouseSide.Rechts){yield return 0;yield return 0;Shot("haus-lasur");}  // ↳ Zeigt den sichtbaren Giebel beim regulären Fensterlauf.
            }  // ↳ Ende der vier kostenlosen Vorschauen.
            float distance=World.Distance;  // ↳ Der Blick auf den Giebel liegt bereits an der gewählten Seite.
            using(var wheel=new InputEventMouseButton{Position=GetViewport().GetVisibleRect().Size*.5f,ButtonIndex=MouseButton.WheelUp,Factor=.5f,Pressed=true}){  // ↳ Der Mauszeiger liegt über der echten Szene.
                QaInput=true;try{_Input(wheel);}finally{QaInput=false;}  // ↳ Verwendet dieselbe Eingabeverarbeitung wie das Mausrad.
            }  // ↳ Ende der Vergrößerung.
            Must(World.Distance<distance&&V.S.Finish==null,"Vergrößerung ohne Auftrag");  // ↳ Der Zoom darf den Entwurf weder abschließen noch verwerfen.
            Hit("Hausseite Links");yield return 0;Must(Mathf.IsEqualApprox(World.Distance,distance),"Erneut auf die gewählte Seite ausrichten");  // ↳ Der Handgriff stellt den Wandblick nach dem Zoom wieder her.
            KeyPress(Key.F1);yield return 0;Must(Ui.Explaining&&Ui.GuideTopic=="lasur","Kontexthilfe zur Holzlasur");  // ↳ Die Hausgestaltung erklärt Lasur und Kosten.
            KeyPress(Key.Escape);yield return 0;CheckWallMesh(copy.Mesh,World.HouseMesh,HouseSide.Links);  // ↳ Nach der Hilfe ist die gleiche Hausseite noch sichtbar.
            targets+=Ui.AuditFaces();var without=ValleyStore.Decode(ValleyStore.Encode(V));  // ↳ Speichert mitten im Versuch.
            Must(without.S.Finish==null&&without.F.Money==cash,"Unbestätigte Farbe nicht gespeichert");  // ↳ Erst eine Auftragsbestätigung ändert den Hof.
            KeyPress(Key.Escape);yield return 0;  // ↳ Verwirft die Auswahl über die Tastatur.
            Must(Panel=="info"&&Target?.Id==id&&World.HouseMesh==copy.Mesh&&Mathf.IsEqualApprox(World.Yaw,yaw),"Abbruch und Hausauswahl");  // ↳ Zurück zum Ausgangsblick ohne Buchung.
            Hit("Haus gestalten");yield return 0;Hit("Lasur Honig");yield return 0;  // ↳ Auswahl vor einem ungeplanten Objektwechsel.
            Inspect(V.Well.Id,false);yield return 0;Must(World.HouseMesh==copy.Mesh&&V.F.Money==cash,"Objektwechsel verwirft die Vorschau");  // ↳ Das zweite Objekt übernimmt weder Entwurf noch Kosten.
            Inspect(id,false);yield return 0;Hit("Haus gestalten");yield return 0;Hit("Lasur Salbei");yield return 0;  // ↳ Vergibt die Eingangsseite erst nach erneuter Auswahl.
            KeyPress(Key.F6);  // ↳ Erreicht den Auftrag auch ohne Maus.
            for(int i=0;i<Ui.Faces.Count&&Ui.FocusName!="Lasur beauftragen";i++)KeyPress(Key.Tab);  // ↳ Folgt der echten Fokusreihenfolge.
            Must(Ui.FocusName=="Lasur beauftragen","Auftrag über Tab erreichbar");  // ↳ Die Bestätigung muss eine eigene Schaltfläche bleiben.
            V.F.Money=1;yield return 0;yield return 0;  // ↳ Das Geld wird zwischen Auswahl und Auftrag anderweitig gebraucht.
            Must(Ui.BlockName=="Lasur beauftragen"&&Ui.TipFor("Lasur beauftragen").Contains("11,54"),"Fehlbetrag am gesperrten Auftrag");  // ↳ Der Fokus bleibt am Sperrgrund.
            KeyPress(Key.Enter);yield return 0;Must(Ui.Explaining&&Ui.GuideTopic=="lasur"&&V.S.Finish==null&&V.F.Money==1,"Kein Auftrag bei Geldmangel");  // ↳ Eingabe erklärt nur, wie man weitermacht.
            KeyPress(Key.Escape);V.F.Money=cash;yield return 0;yield return 0;Shot("haus-eingang");  // ↳ Rückkehr zur weiterhin sichtbaren Vorschau.
            Hit("Lasur beauftragen");yield return 0;yield return 0;  // ↳ Die Kasse bucht genau einmal über den normalen Bedienweg.
            Must(V.F.Money==cash-12.54m&&V.S.Finish==new HouseFinish(id,WoodTone.Salbei),"Eingang einmal bezahlt");  // ↳ An der Rückseite und den Giebeln ändert sich nichts.
            CheckWallMesh(copy.Mesh,World.HouseMesh,HouseSide.Eingang);  // ↳ Die bestätigte Fassung erscheint ohne erneutes Öffnen.
            Hit("Haus gestalten");yield return 0;Hit("Lasur Kreide");yield return 0;  // ↳ Ein Versuch über dem bereits gekauften Ton bleibt unverbindlich.
            LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));Paused=true;yield return 0;yield return 0;  // ↳ Verwirft die zweite Auswahl durch erneutes Laden.
            Must(V.F.Money==cash-12.54m&&V.S.Finish==new HouseFinish(id,WoodTone.Salbei),"Bezahlte Farbe nach Laden");  // ↳ Nur die letzte bezahlte Lasur ist dauerhaft.
            CheckWallMesh(copy.Mesh,World.HouseMesh,HouseSide.Eingang);  // ↳ Derselbe Ton muss auch nach dem Laden am tatsächlichen Haus erscheinen.
            var found=Ui.FaceIssues.Except(issues).ToArray();Must(found.Length==0,string.Join(" / ",found));  // ↳ Beschriftungen und Trefferflächen prüfen.
            GD.Print($"OK HAUSLASUR 3D · {GetWindow().Size} · {targets} Ziele · vier einzelne Wände, Giebel, Modelltrennung, Nachbar, Zoom, F1, Tab, Esc, Wechsel, Kasse und Laden");  // ↳ Marker für den technischen Nachweis.
        }finally{copy.Free();Desk=saved;Paused=false;}  // ↳ Entfernt nur die Vergleichsinstanz und stellt das Bedienprofil wieder her.
    }  // ↳ Ende des Bedienwegs.
}  // ↳ Ende der Renderprobe.
