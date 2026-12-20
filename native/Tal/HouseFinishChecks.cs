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

    IEnumerable<int> PipetteChecks(){  // ↳ BP-018.08 prüft freie Mischung, Farbaufnahme und das ausdrückliche zweite Ziel.
        LoadWorld(Valley.Create(263));Open("");Paused=true;yield return 0;yield return 0;  // ↳ Ein eigener Hof hält den Ausgangspreis nachvollziehbar.
        int id=V.Home.Id,variant=V.AddressOf(V.Home).Finish,targets=0;var cash=V.F.Money;  // ↳ Die erste Wand und das verfügbare Geld sind bekannt.
        var issues=Ui.FaceIssues.ToHashSet();var original=World.HouseMesh;  // ↳ Die unabhängige Probe kontrolliert auch die Reglerflächen.
        void Mix(){  // ↳ Kombiniert Ziehen und direkte Werteingabe innerhalb eines Bildes.
            Ui.Widget<HSlider>("lasur.rot").Value=52;  // ↳ Rotanteil über den Schieber.
            Ui.Widget<SpinBox>("lasur.gruen.number").Value=109;  // ↳ Grünanteil über das Zahlenfeld.
            Ui.Widget<HSlider>("lasur.blau").Value=170;  // ↳ Der letzte Kanal darf die beiden ersten nicht zurücksetzen.
        }  // ↳ Ende der Mischung.
        bool Blue()=>Ui.Widget<SpinBox>("lasur.rot.number").Value==52&&Ui.Widget<HSlider>("lasur.gruen").Value==109&&Ui.Widget<SpinBox>("lasur.blau.number").Value==170;  // ↳ Gegenprobe jeweils mit der anderen Eingabeart.
        Inspect(id,false);yield return 0;Hit("Haus gestalten");yield return 0;Hit("Lasur mischen");yield return 0;  // ↳ Beginnt an der Eingangsseite.
        Must(!Ui.HasAction("Lasur übertragen"),"Ohne Aufnahme keine Übertragung");  // ↳ Das Ziel braucht eine ausdrückliche Farbquelle.
        Mix();yield return 0;yield return 0;targets+=Ui.AuditFaces();  // ↳ Prüft die realen Zahlenfelder und Schieber bei großer Schrift.
        Must(Blue()&&V.S.Finish==null,"Gemischte Vorschau ohne Auftrag");CheckWallMesh(original,World.HouseMesh,HouseSide.Eingang);  // ↳ Die gewählte Wand ändert sich nur im Bild.
        Hit("Lasur aufnehmen");yield return 0;Hit("Hausseite Rechts");yield return 0;yield return 0;  // ↳ Die Farbprobe bleibt in der Pipette.
        Must(World.HouseMesh==original&&!Blue()&&!Ui.HasAction("Lasur beauftragen"),"Kein automatisches Übertragen beim Wandwechsel");  // ↳ Alle Wände behalten zunächst den alten Ton.
        Hit("Lasur übertragen");yield return 0;yield return 0;Must(Blue(),"Exakte Mischung aus der Vorschau");  // ↳ Das zweite Ziel erhält erst jetzt den Entwurf.
        CheckWallMesh(original,World.HouseMesh,HouseSide.Rechts);Hit("Lasur abbrechen");yield return 0;  // ↳ Verwirft die Übertragung vollständig.
        Must(V.S.Finish==null&&V.F.Money==cash&&World.HouseMesh==original,"Abbruch ohne Farb- oder Kostenreste");  // ↳ Kein kostenloser Anstrich.
        Hit("Haus gestalten");yield return 0;Must(!Ui.HasAction("Lasur übertragen"),"Leere Pipette nach Abbruch");  // ↳ Eine alte Probe darf nicht unerwartet wieder erscheinen.
        Hit("Lasur mischen");yield return 0;Mix();yield return 0;yield return 0;Hit("Lasur beauftragen");yield return 0;  // ↳ Bestätigt genau die erste Wand.
        yield return 0;Hit("Haus gestalten");yield return 0;Hit("Hausseite Rechts");yield return 0;Hit("Lasur zuletzt");yield return 0;  // ↳ Die bezahlte Mischung ist auf einer zweiten Wand verfügbar.
        targets+=Ui.AuditFaces();Hit("Farbton #346DAA");yield return 0;Hit("Lasur mischen");yield return 0;yield return 0;  // ↳ Zeigt alle drei Farbanteile der übernommenen Probe.
        V.F.Money=13.92m;yield return 0;yield return 0;  // ↳ Nach der Wahl fehlt ein Cent für den neuen Giebel.
        Must(!Ui.HasAction("Lasur beauftragen")&&Ui.TipFor("Lasur beauftragen").Contains("0,01"),"Erneute Preisprüfung nach Wahl aus Zuletzt");  // ↳ Auch ein bezahlter Farbton erfordert den vollen Preis der neuen Fläche.
        V.F.Money=cash-12.54m;yield return 0;yield return 0;  // ↳ Stellt den Kassenstand der Eingangsseite wieder her.
        Must(Blue()&&V.HomeFinish.Right==WoodTone.Original&&V.F.Money==cash-12.54m&&Paused,"Freie Mischung aus Zuletzt nur als Vorschau");  // ↳ Der laufende Entwurf darf den Spielstand nicht verändern.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));Paused=true;yield return 0;yield return 0;  // ↳ Ermittelt die Farbe nach einem echten Speicherlauf erneut.
        var first=World.HouseMesh;Must(V.HomeFinish.Sample(HouseSide.Eingang,variant)==0x346daa&&V.F.Money==cash-12.54m,"Eingangsfarbe nach dem Laden");  // ↳ Prüft die vollständige Kanalauflösung.
        Inspect(id,false);yield return 0;Hit("Haus gestalten");yield return 0;Hit("Lasur zuletzt");yield return 0;  // ↳ Nach dem Laden beginnt die Liste unabhängig vom bezahlten Eingang leer.
        Must(!Ui.HasAction("Farbton #346DAA")&&V.HomeFinish.Right==WoodTone.Original,"Verlauf und Entwurf beim Laden verworfen");  // ↳ Die rechte Wand bleibt im Original.
        Hit("Lasur abbrechen");yield return 0;  // ↳ Der nächste Versuch nutzt die gespeicherte Wand über die Pipette.
        GD.Print("OK FARBVERLAUF WAND · freie Mischung, unverbindliche Vorschau, Pause und Laden");  // ↳ Meldet die getrennt geprüfte Farbauswahl.
        Inspect(id,false);yield return 0;Hit("Haus gestalten");yield return 0;Hit("Lasur aufnehmen");yield return 0;  // ↳ Entnimmt der bezahlten Wand ihre Farbe unabhängig von Licht und Schatten.
        Hit("Lasur übertragen");yield return 0;Must(!Ui.HasAction("Lasur beauftragen"),"Kein doppelter Anstrich an der Quelle");  // ↳ Die identische Farbe benötigt keine erneute Vergabe.
        Hit("Hausseite Rechts");yield return 0;Hit("Lasur übertragen");yield return 0;Hit("Lasur mischen");yield return 0;yield return 0;  // ↳ Öffnet die Regler zum Vergleich der übernommenen Mischung.
        World.Camera(V,0,true);yield return 0;yield return 0;targets+=Ui.AuditFaces();Shot("haus-pipette");  // ↳ Vergleichsbild am rechten Giebel.
        Must(Blue()&&V.HomeFinish.Right==WoodTone.Original&&Ui.HasAction("Lasur beauftragen"),"Aufnahme ohne Lichtanteil und mit eigener Freigabe");  // ↳ Die Nachbarwand ist noch unbezahlt.
        CheckWallMesh(first,World.HouseMesh,HouseSide.Rechts);  // ↳ Fenster und Eingangsseite behalten ihre bisherigen Farben.
        V.F.Money=13.92m;yield return 0;yield return 0;  // ↳ Ein Cent fehlt nach der Übertragung.
        Must(!Ui.HasAction("Lasur beauftragen")&&Ui.TipFor("Lasur beauftragen").Contains("0,01"),"Aktueller Fehlbetrag für den Giebel");  // ↳ Prüft den Preis am tatsächlich gewählten Ziel.
        V.F.Money=cash-12.54m;yield return 0;yield return 0;Hit("Lasur beauftragen");yield return 0;  // ↳ Bestätigt erst nach erneuter Deckung.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));Paused=true;yield return 0;yield return 0;  // ↳ Beide bezahlten Flächen müssen wieder erscheinen.
        Must(V.HomeFinish is {FrontRgb:0x346daa,RightRgb:0x346daa,Back:WoodTone.Original,Left:WoodTone.Original}&&V.F.Money==cash-26.47m,"Zwei gleiche Farbtöne, zwei unveränderte Seiten und zwei Preise");  // ↳ Die Rechte und der Lagerbestand der anderen Objekte bleiben unberührt.
        CheckWallMesh(first,World.HouseMesh,HouseSide.Rechts);  // ↳ Der zweite Giebel bleibt der einzige Unterschied zum ersten Kauf.
        var found=Ui.FaceIssues.Except(issues).ToArray();Must(found.Length==0,string.Join(" / ",found));  // ↳ Keine überlappenden Eingabefelder oder gekürzten Beschriftungen.
        GD.Print($"OK LASURPIPETTE 3D · {GetWindow().Size} · {targets} Ziele · RGB, zweite Wand, Übernahme, Abbruch, Fehlbetrag und 26,47 € nach Laden");  // ↳ Separater Nachweis der freien Farbwahl.
    }  // ↳ Ende der Übertragungsprobe.

    IEnumerable<int> HouseSurfaceChecks(){  // ↳ Rahmen und Wandseite mit dem tatsächlichen Hausmodell vergleichen.
        var farm=Valley.Create(263);farm.F.Money=500;LoadWorld(farm);Open("");Paused=true;yield return 0;yield return 0;  // ↳ An der eigenen Hauskarte beginnen.
        int id=V.Home.Id;const HouseSide front=HouseSide.Eingang;  // ↳ Die beiden vorderen Fenster besitzen denselben Lack.
        Inspect(id,false);yield return 0;Hit("Haus gestalten");yield return 0;  // ↳ Derselbe Zugang wie bei einer herkömmlichen Lasur.
        Mesh start=World.HouseMesh;Hit("Fassade Rahmen");yield return 0;Hit("Lasur Fjord");yield return 0;yield return 0;  // ↳ Erst den Fensterrahmen bemustern.
        Mesh frame=World.HouseMesh;int changed=0;  // ↳ Jede veränderte Ecke getrennt aus dem neuen Modell lesen.
        Must(start.GetSurfaceCount()==frame.GetSurfaceCount(),"Rahmenanstrich erhält Aufbau");  // ↳ Eine Farbe ersetzt keine Fenstergeometrie.
        for(int i=0;i<frame.GetSurfaceCount();i++){  // ↳ Seiten, Rückwand und Tür ausschließen.
            using var a=start.SurfaceGetArrays(i);using var b=frame.SurfaceGetArrays(i);  // ↳ Beide unabhängig erstellten Instanzen prüfen.
            var points=a[(int)Mesh.ArrayType.Vertex].AsVector3Array();var after=b[(int)Mesh.ArrayType.Color].AsColorArray();  // ↳ Position und Grundanstrich im Hausraum.
            var before=a[(int)Mesh.ArrayType.Color].AsColorArray();  // ↳ Beleuchtung darf keine scheinbare Farbänderung erzeugen.
            Must(before.Length==after.Length&&points.SequenceEqual(b[(int)Mesh.ArrayType.Vertex].AsVector3Array()),"Metall bleibt am Fenster");  // ↳ Vor und nach der Farbwahl dieselben Ecken.
            for(int j=0;j<before.Length;j++)if(before[j]!=after[j]){  // ↳ Die geänderten Eckpunkte gehören nur zu den beiden Fensterrahmen.
                var p=points[j];Must(p.Z>1.75f&&Math.Abs(p.X)>.8f&&p.Y>.8f&&p.Y<2.3f,"Nur die vorderen Fenster · "+p);changed++;  // ↳ Ausschluss von Dach, Tür und Sockel.
            }  // ↳ Der nächste Durchlauf kontrolliert auch die unveränderten Schichten.
        }  // ↳ Reine Materialänderung ohne neuen Freiraum.
        Must(changed>0&&V.F.Money==500&&V.S.Finish==null,"Sichtbare Rahmenvorschau ohne Abbuchung");  // ↳ Ein verdecktes oder leeres Fenster genügt nicht.
        Hit("Lasur aufnehmen");yield return 0;Hit("Fassade Putz");yield return 0;yield return 0;  // ↳ Die Pipette enthält eine Rahmenfarbe.
        Must(!Ui.HasAction("Lasur übertragen")&&World.HouseMesh.GetAabb().Size.IsEqualApprox(start.GetAabb().Size),"Keine stillschweigende Übertragung vom Rahmen oder geänderte Hausgröße");  // ↳ Materialwechsel ohne Änderung der Grundfläche.
        Hit("Lasur abbrechen");yield return 0;Must(V.S.Finish==null&&V.F.Money==500,"Anstrich kostenlos verworfen");  // ↳ Kein Lack und kein Belag bezahlt.
        Hit("Haus gestalten");yield return 0;Hit("Fassade Putz");yield return 0;Hit("Lasur Salbei");yield return 0;  // ↳ Auf dieselbe Eingangsseite zurückkehren.
        var plaster=V.QuoteStain(id,front,WoodTone.Salbei,surface:FacadePart.Putz);  // ↳ Die tatsächliche Rechnung aus dem Spielkern abfragen.
        Hit("Lasur beauftragen");yield return 0;yield return 0;  // ↳ Erst dieser Schritt bezahlt das Verputzen.
        Hit("Haus gestalten");yield return 0;Hit("Fassade Rahmen");yield return 0;Hit("Lasur Fjord");yield return 0;  // ↳ Rahmen separat darüber lackieren.
        int targets=Ui.AuditFaces();Hit("Lasur beauftragen");yield return 0;yield return 0;  // ↳ Mit vergrößerter Schrift bestätigen.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));Paused=true;yield return 0;yield return 0;  // ↳ Aus dem bezahlten Stand beide Flächen wiederherstellen.
        Must(V.HomeFinish.Wall(front)==FacadePart.Putz&&V.HomeFinish.Front==WoodTone.Salbei&&V.HomeFinish.Frame(front)==HouseFinish.Pigment(0,WoodTone.Fjord)&&  // ↳ Vorderseite trägt beide getrennten Farben.
            V.HomeFinish.Wall(HouseSide.Links)==FacadePart.Holz&&V.F.Money==499-plaster.Price,"Nur zwei Abbuchungen und eine umgebaute Wand");  // ↳ Der Fensterlack kostet genau einen Euro.
        GD.Print($"OK HAUSTEILE 3D · {targets} Ziele, {changed} geänderte Eckpunkte der Fensterrahmen, gesperrte Pipette, Abbruch, Salbeiputz und Fjordlack nach Laden");  // ↳ Nachweis der beiden sichtbaren Materialwege.
    }
    IEnumerable<int> EntranceChecks(){  // ↳ Prüft den fertigen Eingang am tatsächlich dargestellten Landhaus.
        LoadWorld(Valley.Create(263));Open("");Paused=true;yield return 0;yield return 0;  // ↳ Ein eigener Hof hält die Tageszeiten vom anschließenden Farbtest getrennt.
        var mesh=World.HouseMesh;var front=new List<Vector3>();  // ↳ Die Beschläge gehören zum gemeinsamen Modell und haben keine eigenen Spielobjekte.
        for(int i=0;i<mesh.GetSurfaceCount();i++){  // ↳ Auch bei anderer Materialreihenfolge alle Vorderflächen berücksichtigen.
            using var arrays=mesh.SurfaceGetArrays(i);  // ↳ Nur die Eckpunkte werden für den räumlichen Abgleich gebraucht.
            foreach(var p in arrays[(int)Mesh.ArrayType.Vertex].AsVector3Array())if(p.Z>1.85f)front.Add(p);  // ↳ Hausmitte bis Fassadenebene sind 1,755 Meter.
        }  // ↳ Ende der Erfassung am Modell.
        bool Point(float x,float y,float z)=>front.Any(p=>p.DistanceSquaredTo(new(x,y,1.755f+z))<.000004f);  // ↳ Zwei Millimeter Toleranz lassen die einzelnen Beschläge unterscheidbar.
        foreach(float h in new[]{.58f,1.87f}){  // ↳ Beide Scharnierstifte müssen auf derselben Seite liegen.
            Must(Point(-.503f,h+.081f,.215f)&&!Point(.503f,h+.081f,.215f)&&!Point(.5115f,h+.0615f,.192f),"Nur links ein Türband bei "+h);  // ↳ Auch die frühere gespiegelte Platte darf rechts nicht auf dem Rahmen verbleiben.
        }  // ↳ Ende der beiden Türbänder.
        Must(Point(.561f,.906f,.1695f),"Schließblech gegenüber den Bändern");  // ↳ Das Schloss am rechten Türprofil trifft die Zarge.
        foreach(int window in new[]{-1,1})foreach(int side in new[]{-1,1})foreach(float y in new[]{1.106f,2.019f})  // ↳ Zwei Bänder je Laden an beiden Eingangsfenstern.
            Must(Point(window*1.52409f+side*.631f+.016f,y+.061f,.165f),"Ladenstift am Rahmen");  // ↳ Prüft die äußere Kante der Drehachse, nicht nur das flache Band.
        var number=World.FindChildren("*","Label3D",true,false).OfType<Label3D>().Single(n=>n.GetParent() is MeshInstance3D m&&m.Mesh==mesh);  // ↳ Tatsächliche Beschriftung am Wohnhaus finden.
        Must(number.Text==Math.Max(1,V.AddressOf(V.Home).Number).ToString()&&number.Position.Z>2.48f&&Point(.192f,2.54f,.725f),"Hausnummer vor dem Vordachschild");  // ↳ Schrift und Träger müssen vor den Lamellen liegen.
        var light=number.GetParent().GetNode<Light3D>("Fensterschein");  // ↳ Die eigene Haustür prüfen, unabhängig von der Anzahl der Nachbarn.
        Must(light.Position.DistanceTo(new(-.775f,2.01f,2.187f))<.002f&&Point(-.697f,2.027f,.432f),"Lichtaustritt unter dem Laternenrand");  // ↳ Die untere Kappe und die Lichtquelle müssen auf derselben Achse sitzen.
        V.F.Weather="sun";KeyPress(Key.F10);yield return 0;Must(Photo&&!Ui.Visible,"Freie Sicht auf die Haustür");  // ↳ Die Bildprüfung verwendet die normale Kamera ohne Bedienflächen.
        World.FaceHouse(HouseSide.Eingang,true);float yaw=-Mathf.DegToRad(V.Home.Degrees);  // ↳ Eingang und Augenhöhe aus der Fassadenansicht übernehmen.
        foreach(var (name,hour,angle,range) in new[]{("tag",12,0f,7.3f),("links",12,-.52f,5.8f),("abend",22,.37f,6.9f),("rueckseite",22,Mathf.Pi,8f),("morgen",10,.58f,7.5f)}){  // ↳ Direkte Sicht, flacher Winkel, Lichtwechsel und die abgewandte Wand.
            V.F.Minutes=hour*60;World.Yaw=yaw+angle;World.Distance=range;World.Pitch=.19f;  // ↳ Die Hausausrichtung bleibt auch bei gedrehtem Hof maßgeblich.
            World.Target=WorldView.Locate(V.Home);World.Camera(V,0,true);World.Display(V,0,true);yield return 0;yield return 0;  // ↳ Vor dem Ablesen die gerenderte Ansicht und das Hauslicht nachführen.
            bool evening=hour==22;Must((evening?World.Lamplight(0)>.8f:World.Lamplight(0)==0)&&World.ThresholdLit(0)==(evening&&Graphics[VisualSettings.Key.Lighting]>0),"Hauslicht · "+name);  // ↳ Leuchtflächen und qualitätsabhängigen Lichtaustritt getrennt prüfen.
            if(angle!=Mathf.Pi)Must(World.Eye.IsPositionInFrustum(number.GlobalPosition),"Nummer im Bild · "+name);  // ↳ Das Schild muss bei beiden schrägen Blickrichtungen im Bild bleiben.
            Shot("haustuer-"+name);  // ↳ Nur im ausdrücklich gewählten Bildlauf wird eine Ansicht gespeichert.
        }  // ↳ Ende der fünf Ansichten.
        World.ShowStain(null);KeyPress(Key.F10);yield return 0;Must(!Photo&&Ui.Visible,"Zurück aus der Eingangsansicht");  // ↳ Den eigenen Kamerazustand vor den weiteren Proben zurückgeben.
        if(pictures&&diagnosticViews.Contains("haustuer-glas")){  // ↳ Bei der zusätzlichen Sichtkontrolle auch die Verglasung des Schaugartens heranholen.
            LoadWorld(Example());Open("");Paused=true;yield return 0;yield return 0;  // ↳ Der Schaugarten enthält ein bewirtschaftetes Gewächshaus.
            var glass=V.S.Sites.Single(s=>s.Kind=="glass");World.FrameBed(glass);World.Camera(V,0,true);  // ↳ Mit derselben Nahansicht wie bei der Beetwahl prüfen.
            KeyPress(Key.F10);yield return 0;yield return 0;Shot("haustuer-glas");KeyPress(Key.F10);yield return 0;  // ↳ Beschriftungen für den Blick durch die Scheiben ausblenden.
        }  // ↳ Ende des optionalen Nahblicks.
        GD.Print("OK HAUSANSCHLAG · Türbänder links, Schließblech rechts, acht Ladenstifte, Nummer am Vordach, Tag und Abend");  // ↳ Sichtbefunde zu Lichtlecks erfordern zusätzlich eine echte Bildkontrolle.
    }  // ↳ Ende der Eingangsprobe.
    IEnumerable<int> StainChecks(){  // ↳ Prüft den Bedienweg vom eigenen Haus bis zum geladenen Anstrich.
        var saved=Desk;Desk=new(){HudSize=100,Size=113,Text=120,Still=true,Contrast=true,CompactNav=true,ColourAssist=true};  // ↳ Belastet den Inspektor mit großen Beschriftungen.
        foreach(int moment in EntranceChecks())yield return moment;  // ↳ Das Ausgangsmodell und beide Lichtzustände vor dem ersten Anstrich kontrollieren.
        foreach(int moment in HouseSurfaceChecks())yield return moment;  // ↳ Oberflächen und Rahmen vor der Übernahme einer Farbe prüfen.
        foreach(int moment in PipetteChecks())yield return moment;  // ↳ Prüft die Erweiterung mit denselben Darstellungswerten wie die Farbfelder.
        if(OS.GetCmdlineUserArgs().Contains("--tal-pipette")){Desk=saved;Paused=false;yield break;}  // ↳ Erlaubt einen kurzen Einzellauf auf dem Zielformat.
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
