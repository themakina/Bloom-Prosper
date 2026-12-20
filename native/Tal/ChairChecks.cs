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
    void CheckParasolMesh(Mesh original,Mesh painted,bool cloth,string mask="1010101010"){  // ↳ Misst die geänderten Dreiecke am echten Modell unabhängig von der Preisberechnung.
        Must(original!=painted&&original.GetSurfaceCount()==painted.GetSurfaceCount(),"Eigene Schirmvorschau");  // ↳ Die Materialgruppen selbst bleiben gleich.
        int[] canvas=new int[10],hem=new int[10];int count=mask.Count(c=>c=='1');  // ↳ Erwartet für den bisherigen Einzelfarbtest unverändert nur die geraden Bahnen.
        static bool Outer(Vector3 p)=>new Vector2(p.X,p.Z).Length()>=1.15f;  // ↳ Am herabhängenden Saum liegen alle Eckpunkte am Außenrand.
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
                Must(cloth?mid.Y>1.86f&&mask[strip]=='1':mid.Y>=.089f&&mid.Y<=2.421f&&new Vector2(mid.X,mid.Z).Length()<.025f,"Farbe außerhalb des gewählten Schirmteils");  // ↳ Erkennt auch Änderungen an Sitzlatten oder Streben.
                if(cloth){  // ↳ Unterscheidet Stoffdach und Volant unabhängig von der Auswahl im Fenster.
                    var p=points[u]-Architecture.TerraceTable;var q=points[v]-Architecture.TerraceTable;var r=points[w]-Architecture.TerraceTable;  // ↳ Rechnet in Tischkoordinaten.
                    if(Outer(p)&&Outer(q)&&Outer(r)&&Math.Min(p.Y,Math.Min(q.Y,r.Y))<1.99f)hem[strip]++;else canvas[strip]++;  // ↳ Nur der Volant reicht unter die unterste Stoffkante.
                }  // ↳ Die Mastprüfung behält ihre eigene Höhen- und Radiuskontrolle.
                area+=(points[v]-points[u]).Cross(points[w]-points[u]).Length()*.5;triangles++;  // ↳ Zählt die Stofffläche einseitig und den Mast rundum.
            }  // ↳ Ende der Dreiecksprobe.
        }  // ↳ Ende des Materialvergleichs.
        if(cloth)for(int i=0;i<10;i++)Must(canvas[i]==(mask[i]=='1'?28:0)&&hem[i]==(mask[i]=='1'?8:0),"Stoff und Volant der Bahn "+i);  // ↳ Keine fehlenden Saumdreiecke und kein Übergriff in Nachbarbahnen.
        Must(layers==1&&triangles==(cloth?36*count:64)&&Math.Round(cloth?area*5/count:area,2)==(cloth?2.80:.32),$"Schirmfläche · {layers} Gruppen, {triangles} Dreiecke, {area} m²");  // ↳ Vergleicht mit den angebotenen Teilflächen.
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
        InspectPiece(id,0,false);yield return 0;Hit("Schirm gestalten");yield return 0;  // ↳ Die Schirmkarte öffnet den eigenen Stoffentwurf.
        Must(!Ui.HasAction("Schirm beauftragen"),"Unveränderter Schirm kostenlos");  // ↳ Ohne Farbwechsel ist kein Auftrag möglich.
        Hit("Lasur mischen");yield return 0;  // ↳ Prüft die freie Mischung an den tatsächlichen Stoffbahnen.
        Ui.Widget<HSlider>("lasur.rot").Value=52;Ui.Widget<SpinBox>("lasur.gruen.number").Value=109;Ui.Widget<HSlider>("lasur.blau").Value=170;  // ↳ Mischt genau den in der Fachprobe verwendeten Ton.
        yield return 0;yield return 0;Visible(true);targets+=Ui.AuditFaces();CheckParasolMesh(original,World.ChairMesh(id),true);  // ↳ Kontrolliert alle gefärbten Bahnen und den Volant.
        KeyPress(Key.F1);yield return 0;Must(Ui.Explaining&&Ui.GuideTopic=="stuhl","Schirmhilfe");KeyPress(Key.Escape);yield return 0;  // ↳ Die gemeinsame Anleitung öffnet sich ohne Zahlung.
        Hit("Lasur aufnehmen");yield return 0;Hit("Schirm Mast");yield return 0;  // ↳ Die Pipette enthält eine Stofffarbe.
        Must(!Ui.HasAction("Lasur übertragen")&&!Ui.HasAction("Schirm beauftragen"),"Stofffarbe nicht auf Mast übertragen");  // ↳ Schützt unterschiedliche Teile vor Übertragung.
        Hit("Schirm Stoff");yield return 0;Hit("Lasur übertragen");yield return 0;  // ↳ Die Stoffprobe bleibt beim Materialwechsel desselben Stücks erhalten.
        InspectPiece(id,2,false);yield return 0;Hit("Stuhl gestalten");yield return 0;Must(!Ui.HasAction("Lasur übertragen"),"Stofffarbe nicht auf den Sitz übertragen");  // ↳ Auch nach dem Kartenwechsel bleibt die Materialgrenze wirksam.
        InspectPiece(id,0,false);yield return 0;Hit("Schirm gestalten");yield return 0;Must(!Ui.HasAction("Lasur übertragen"),"Keine Stoffprobe nach Verlassen des Schirms");Hit("Lasur abbrechen");yield return 0;  // ↳ Der Wechsel zwischen verschiedenen Möbelarten verwirft die Probe.
        Must(V.By(id)!.ChairColours==before&&V.F.Money==cash&&World.ChairMesh(id+3)==other&&Paused,"Abbruch ohne Schirmzahlung");  // ↳ Pause, Bestand und Nachbar bleiben unverändert.
        Hit("Schirm gestalten");yield return 0;Hit("Lasur zuletzt");yield return 0;  // ↳ Die Schirmkarte öffnet den eigenen Stoffentwurf.
        Must(!Ui.HasAction("Farbton #346DAA")&&!Ui.HasAction("Lasur übertragen"),"Leere Stoffliste und Pipette nach Abbruch");  // ↳ Der Entwurf zählt nicht als bezahlte Farbe.
        Hit("Lasur Farbfelder");yield return 0;Hit("Lasur Fjord");yield return 0;Hit("Schirm beauftragen");yield return 0;yield return 0;  // ↳ Bezahlt nur die Stoffbahnen.
        var fabric=World.ChairMesh(id);CheckParasolMesh(original,fabric,true);  // ↳ Vergleicht das bezahlte Modell mit demselben Tisch vor der Änderung.
        Must(V.By(id)!.ChairColours==(before with{Cloth=0x3c7183})&&V.F.Money==cash-3.78m,"Stoff am gewählten Tisch bezahlt");  // ↳ Prüft auch die bereits vorhandenen Sitzfarben.
        Hit("Schirm gestalten");yield return 0;Hit("Lasur zuletzt");yield return 0;  // ↳ Die Schirmkarte öffnet den eigenen Stoffentwurf.
        Must(Ui.HasAction("Farbton #3C7183"),"Stoff im Farbverlauf");Hit("Schirm Mast");yield return 0;  // ↳ Wechselt vom Tuch auf den Schaft.
        Must(!Ui.HasAction("Farbton #3C7183"),"Eigene Liste am Mast");Hit("Lasur Farbfelder");yield return 0;Hit("Lasur Kreide");yield return 0;yield return 0;  // ↳ Wählt eine andere Holzlasur.
        Visible(false);targets+=Ui.AuditFaces();CheckParasolMesh(fabric,World.ChairMesh(id),false);  // ↳ Zeigt den Mast unter den bezahlten Bahnen.
        Hit("Schirm beauftragen");yield return 0;yield return 0;  // ↳ Die Lasur wird getrennt bezahlt.
        var both=before with{Cloth=0x3c7183,Pole=0xe6dac4};  // ↳ Beide Stuhlfarben bleiben bestehen.
        Must(V.By(id)!.ChairColours==both&&V.F.Money==cash-4.21m&&V.Stock==stock&&World.ChairMesh(id+3)==other&&Paused,"Einzelauftrag ohne Neubuchung oder Lagerbewegung");  // ↳ Beide Käufe gehören nur zur gewählten Terrasse.
        var paid=World.ChairMesh(id);InspectPiece(id+3,0,false);yield return 0;Hit("Schirm gestalten");yield return 0;  // ↳ Die Schirmkarte öffnet den eigenen Stoffentwurf.
        Hit("Lasur zuletzt");yield return 0;Hit("Farbton #3C7183");yield return 0;yield return 0;  // ↳ Verwendet die zuletzt bezahlte Stofffarbe nur zur Ansicht.
        CheckParasolMesh(other,World.ChairMesh(id+3),true);Must(World.ChairMesh(id)==paid,"Keine Übertragung zum ersten Schirm");  // ↳ Die erste Instanz bleibt vollständig unverändert.
        KeyPress(Key.Escape);yield return 0;Must(World.ChairMesh(id+3)==other&&V.By(id+3)!.Chairs==null&&V.F.Money==cash-4.21m,"Zweite Vorschau kostenlos verworfen");  // ↳ Stellt den ursprünglichen Schirm am zweiten Tisch wieder her.
        InspectPiece(id,0,false);yield return 0;  // ↳ Ruft das betreffende Einzelstück am gedrehten Tisch auf.
        Hit("Schirm gestalten");yield return 0;Hit("Lasur Original");yield return 0;  // ↳ Die Schirmkarte öffnet den eigenen Stoffentwurf.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));Paused=true;yield return 0;yield return 0;  // ↳ Lädt während der Vorschau mit den beiden bezahlten Farben.
        Must(V.By(id)!.ChairColours==both&&V.By(id+3)!.Chairs==null&&V.F.Money==cash-4.21m,"Schirmfarben nach Laden");  // ↳ Die unbestätigte Rückkehr zur Ausgangsfarbe entfällt.
        CheckParasolMesh(fabric,World.ChairMesh(id),false);  // ↳ Die geladenen Farben stimmen auch am sichtbaren Modell.
        GD.Print($"OK SCHIRMFARBE 3D · {GetWindow().Size} · {targets} Ziele · Stoff, Volant, Holzschaft, Kamera, Pipette, Abbruch, Einzelzahlung und Laden");  // ↳ Separater Nachweis im gemeinsamen Terrassenlauf.
    }  // ↳ Ende der Bedienprobe.
    IEnumerable<int> ClothChecks(int id){  // ↳ Nutzt den bezahlten Fjordstoff, den hellen Mast und den zweiten naturbelassenen Tisch.
        var before=V.By(id)!.ChairColours;var original=World.ChairMesh(id);var other=World.ChairMesh(id+3);  // ↳ Merkt sich beide Modelle vor dem ersten Entwurf.
        var cash=V.F.Money;int stock=V.Stock;decimal Expense()=>V.F.Log.Expense.GetValueOrDefault("Instandhaltung");  // ↳ Prüft beide Seiten der Buchung unabhängig.
        decimal start=Expense();var stripes=new ParasolStyle(ParasolPattern.Wechsel,0x3c7183,0xc48639);  // ↳ Hauptfarbe bleibt Fjord und die zweiten Bahnen werden Honig.
        var pairs=stripes with{Pattern=ParasolPattern.Paare};  // ↳ Der zweite Auftrag ändert ausschließlich die Anordnung.
        void Balance(decimal cost){  // ↳ Vergleicht auch kostenlose Handlungen und abgebrochene Vorschauen.
            Must(V.F.Money==cash-cost&&Expense()==start+cost&&V.Stock==stock&&Paused,"Schirmkosten, Lager und Pause · "+cost);  // ↳ Die Dienstleistung verbraucht keinen eigenen Lagerbestand.
        }  // ↳ Ende der Buchungsprobe.
        void Offer(ParasolStyle style,int panels,decimal price){  // ↳ Nimmt ausschließlich das Angebot der geöffneten Bedienfläche.
            var q=Ui.ParasolDraft;Must(q!=null&&q.Style==style&&q.ChangedPanels==panels&&q.Area==panels*.56m&&q.Ml==70*panels&&q.Price==price,"Angebot für "+panels+" Bahnen");  // ↳ Erwartet die geänderte Fläche samt Volant.
            Must(Ui.HasAction("Schirm beauftragen")==(panels>0),"Nur Änderungen kostenpflichtig freigeben");Ui.AuditFaces();  // ↳ Prüft Klickziele bei großer Schrift auch vor der Freigabe.
        }  // ↳ Ende der Angebotsprüfung.
        Must(Desk.Text==120&&V.S.ParasolTemplate==null,"Große Schrift und Hof ohne Stoffvorlage");  // ↳ Der vorherige Einzelauftrag speichert keine Vorlage.
        InspectPiece(id,0,false);yield return 0;Hit("Schirm gestalten");yield return 0;Hit("Schirm Kontrast");yield return 0;  // ↳ Die Schirmkarte öffnet den eigenen Stoffentwurf.
        if(!Ui.HasAction("Lasur Honig")){Hit("Lasur Farbfelder");yield return 0;}  // ↳ Wechselt aus dem zuletzt verwendeten Farbmischer oder Verlauf.
        Hit("Lasur Honig");yield return 0;yield return 0;Offer(stripes,5,3.78m);  // ↳ Färbt die andere Hälfte des Stoffs zur Probe.
        var alternate=World.ChairMesh(id);CheckParasolMesh(original,alternate,true,"0101010101");  // ↳ Nur die fünf bisherigen Kontrastbahnen und deren Volants wechseln.
        Hit("Schirm Muster");yield return 0;Must(!Ui.HasAction("Schirmvorlage laden"),"Keine fremde Hofvorlage");  // ↳ Prüft die gesperrte Übernahme.
        Hit("Muster Hälften");yield return 0;yield return 0;Shot("schirm-muster");  // ↳ Verschiebt die Farbgrenze an den Durchmesser.
        Must(Ui.ParasolDraft?.Style==(stripes with{Pattern=ParasolPattern.Haelften}),"Hälften im Entwurf");CheckParasolMesh(alternate,World.ChairMesh(id),true,"0101001010");  // ↳ Vergleicht die Bahnen eins, drei, sechs und acht ab null.
        Hit("Muster Paare");yield return 0;yield return 0;CheckParasolMesh(alternate,World.ChairMesh(id),true,"0110011000");  // ↳ Die letzten beiden Bahnen bleiben beim Wechsel zu Paaren gleich.
        Hit("Muster Wechsel");yield return 0;Offer(stripes,5,3.78m);Hit("Schirmvorlage speichern");yield return 0;  // ↳ Speichert einen noch unbezahlten Entwurf.
        Hit("Lasur abbrechen");yield return 0;yield return 0;Balance(0);  // ↳ Verwirft nur die Vorschau und erhält die Vorlage.
        Must(V.By(id)!.ChairColours==before&&World.ChairMesh(id+3)==other&&V.S.ParasolTemplate==stripes,"Nur Hofvorlage gespeichert");  // ↳ Beide Terrassen bleiben bis zum Auftrag unverändert.
        CheckParasolMesh(World.ChairMesh(id),alternate,true,"0101010101");  // ↳ Nach Abbruch sind die ursprünglichen Kontrastbahnen wieder sichtbar.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));Paused=true;Open("");yield return 0;yield return 0;  // ↳ Verwirft sämtliche flüchtigen Vorschaufarben.
        Must(V.S.ParasolTemplate==stripes&&V.By(id)!.ChairColours==before,"Gespeicherter Entwurf getrennt vom Schirm");  // ↳ Ein Ladevorgang darf kein Auftrag sein.
        InspectPiece(id,0,false);yield return 0;Hit("Schirm gestalten");yield return 0;Hit("Schirm Muster");yield return 0;  // ↳ Die Schirmkarte öffnet den eigenen Stoffentwurf.
        Hit("Schirmvorlage laden");yield return 0;yield return 0;Offer(stripes,5,3.78m);Balance(0);  // ↳ Noch keine Zahlung beim Übertragen der Vorlage.
        Hit("Schirm beauftragen");yield return 0;yield return 0;Balance(3.78m);  // ↳ Bezahlt die fünf Kontrastbahnen genau einmal.
        var paid=World.ChairMesh(id);var nodes=World.RefreshModels(V);CheckParasolMesh(original,paid,true,"0101010101");  // ↳ Ermittelt die bezahlte Ausgangsform für den reinen Musterwechsel.
        Must(V.By(id)!.ChairColours==(before with{Contrast=stripes.Contrast}),"Nur Kontrast bezahlt");  // ↳ Stühle und Mast bleiben exakt erhalten.
        Hit("Schirm gestalten");yield return 0;Hit("Schirm Muster");yield return 0;  // ↳ Die Schirmkarte öffnet den eigenen Stoffentwurf.
        Hit("Muster Paare");yield return 0;yield return 0;Offer(pairs,4,3.02m);Balance(3.78m);  // ↳ Vier geänderte Bahnen statt eines vollständigen Neuanstrichs.
        Hit("Schirm beauftragen");yield return 0;yield return 0;Balance(6.80m);var changed=World.RefreshModels(V);  // ↳ Erzwingt den Vergleich beim geschlossenen Farbfenster.
        Must(nodes[id]!=changed[id]&&nodes[id+3]==changed[id+3],"Modellwechsel ausschließlich am ersten Tisch");  // ↳ Das Muster gehört zur Identität der Darstellung.
        CheckParasolMesh(paid,World.ChairMesh(id),true,"0110011000");  // ↳ Auch ohne Farbaustausch muss die Änderung sichtbar bleiben.
        Hit("Schirm gestalten");yield return 0;Hit("Schirm Muster");yield return 0;Offer(pairs,0,0);  // ↳ Die Schirmkarte öffnet den eigenen Stoffentwurf.
        Hit("Lasur abbrechen");yield return 0;Balance(6.80m);var second=World.ChairMesh(id+3);  // ↳ Der Nachbartisch trägt noch den ursprünglichen Stoff.
        InspectPiece(id+3,0,false);yield return 0;Hit("Schirm gestalten");yield return 0;Hit("Schirm Muster");yield return 0;  // ↳ Die Schirmkarte öffnet den eigenen Stoffentwurf.
        Hit("Muster Hälften");yield return 0;Hit("Schirmvorlage laden");yield return 0;yield return 0;Offer(stripes,10,7.56m);Balance(6.80m);  // ↳ Ersetzt beide Farben und das abweichende Muster durch die gespeicherte Wahl.
        Hit("Schirm beauftragen");yield return 0;yield return 0;Balance(14.36m);  // ↳ Bezahlt nur die neue Gesamtfläche der zweiten Terrasse.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));Paused=true;Open("");yield return 0;yield return 0;Balance(14.36m);  // ↳ Kontrolliert beide dauerhaften Ergebnisse nach der Abrechnung.
        Must(V.By(id)!.ChairColours==(before with{Pattern=pairs.Pattern,Contrast=pairs.Contrast})&&V.By(id+3)!.ChairColours==new ChairFinish{Cloth=stripes.Cloth,Contrast=stripes.Contrast}&&V.S.ParasolTemplate==stripes,"Zwei Schirme mit eigenen Mustern und unveränderten Stühlen und Masten");  // ↳ Nur die gewählten Stoffmerkmale dürfen gespeichert sein.
        CheckParasolMesh(paid,World.ChairMesh(id),true,"0110011000");CheckParasolMesh(second,World.ChairMesh(id+3),true,"1111111111");  // ↳ Prüft beide unabhängigen Modelle nach dem Laden.
        GD.Print("OK SCHIRMSTOFF 3D · 120 % · Kontrast, Wechsel, Paare, Hälften, Volant, Hofvorlage, Abbruch, zwei Tische, Zahlung und Laden");  // ↳ Kennzeichnet den abgeschlossenen Bedienweg.
    }  // ↳ Ende der Stoffprüfung.
    IEnumerable<int> PauseChairChecks(int id){  // ↳ Prüft die Sitzwahl nach dem echten Farbauftrag an der versetzten Terrasse.
        Site Table()=>V.By(id)!;var before=Table().ChairColours;var cash=V.F.Money;  // ↳ Behält die vorhandenen Stuhl- und Schirmfarben als Gegenprobe.
        InspectPiece(id,2,false);yield return 0;Ui.AuditFaces();  // ↳ Ruft das betreffende Einzelstück am gedrehten Tisch auf.
        var node=World.RefreshModels(V)[id];  // ↳ Merkt den Modellknoten vor dem Wechsel ohne Anstrich.
        var origin=ValleyStore.Encode(V);  // ↳ Vergleicht später die einmalige Wahl am selben Ausgangshof mit unveränderter Sitzvorliebe.
        Hit("Als Pausenplatz");yield return 0;  // ↳ Die Wahl gilt genau für den aufgerufenen Stuhl.
        Must(Table().ChairColours==(before with{SecondChair=true})&&V.By(id+3)!.Chairs==null&&V.F.Money==cash&&!V.Busy,"Nur der gewählte Platz wechselt");  // ↳ Die Auswahl beginnt keine Pause.
        Must(World.RefreshModels(V)[id]==node,"Platzwahl ohne Modellwechsel");  // ↳ Die Auswahl verändert kein Bauteil.
        Open("");V.S.Body=V.S.Body with{Fatigue=40};  // ↳ Nutzt eine regulär mögliche Pause.
        Must(V.Perform(id,"sit").Ok,"Sitzpause vormerken");InspectPiece(id,2,false);yield return 0;  // ↳ Ruft das betreffende Einzelstück am gedrehten Tisch auf.
        Must(!Ui.HasAction("Als Pausenplatz")&&Ui.Locked("Als Pausenplatz"),"Gewählter Stuhl während der Pause gesperrt");Ui.AuditFaces();  // ↳ Der vorgemerkte Sitz darf nicht gewechselt werden.
        InspectPiece(id,1,false);yield return 0;Must(!Ui.HasAction("Als Pausenplatz")&&Ui.Locked("Als Pausenplatz"),"Auch der andere Stuhl bleibt gesperrt");  // ↳ Prüft die zweite Sperre auf der anderen Karte.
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
        InspectPiece(id,1,false);yield return 0;Hit("Als Pausenplatz");yield return 0;  // ↳ Der erste Stuhl ist nach der Pause wieder frei.
        Must(Table().ChairColours==before&&V.F.Money==cash,"Ursprünglicher Platz mit allen Farben");  // ↳ Kein weiterer Farbauftrag wurde ausgelöst.
        GD.Print("OK PAUSENPLATZ 3D · Stuhl 2, zwei Terrassen, 22° Drehung, Antritt, Sperre, Sitzhöhe, Laden, Abkehr und Rückwahl ohne Modellwechsel");  // ↳ Trennt die Belegung von der Materialprüfung.
        phase="Hier sitzen";LoadWorld(ValleyStore.Decode(origin));Paused=true;Open("");yield return 0;yield return 0;  // ↳ Beginnt den zweiten Durchgang vor der dauerhaften Platzwahl.
        const string once="Hier sitzen";var weather=V.F.Weather;  // ↳ Beide Gegenfälle verwenden dieselbe Bedienfläche.
        Must(Table().ChairColours==before&&before.SecondChair!=true&&V.Player.At!=Table().Door,"Bevorzugter linker Stuhl mit echtem Hinweg");  // ↳ Die einmalige Pause soll abweichend davon rechts stattfinden.
        V.S.Body=V.S.Body with{Fatigue=0};InspectPiece(id,2,false);yield return 0;yield return 0;  // ↳ Weder ausgeruhte noch durchnässte Figuren beginnen eine Pause.
        void Blocked(string cause){  // ↳ Vergleicht die Sperre der Karte mit der aktuellen Spielregel.
            Must(V.PauseHereBlock(Table(),2) is {} why&&why.Contains(cause)&&Ui.BlockReason(once).Contains(why)&&Ui.Locked(once)&&!Ui.HasAction(once),"Pausengrund auf der Karte · "+cause);  // ↳ Eine deaktivierte Fläche muss den tatsächlichen Grund nennen.
            Must(!V.PauseHere(Table(),2).Ok&&!V.Busy&&V.OccupiedChair(Table())==0&&Table().ChairColours==before,"Kein Auftrag bei "+cause);  // ↳ Auch eine verspätete Bestätigung darf keinen Platz belegen.
        }  // ↳ Ende der beiden Sperrproben.
        Blocked("ausgeruht");V.S.Body=V.S.Body with{Fatigue=40};V.F.Weather="rain";InspectPiece(id,2,false);yield return 0;yield return 0;  // ↳ Müdigkeit allein genügt bei Regen nicht.
        Blocked("Regen");V.F.Weather=weather;Open("");World.Focus(WorldView.Locate(Table()),9);  // ↳ Zurück zur regulären Wetterlage und zur freien Weltansicht.
        World.Yaw=-Mathf.DegToRad(Table().Degrees);World.Pitch=.75f;World.Camera(V,0,true);yield return 0;yield return 0;  // ↳ Richtet den Blick auf die inzwischen um 22 Grad gedrehte Terrasse.
        var seatPoint=World.PiecePoint(Table(),2);Must(!Ui.Covered(seatPoint)&&GetViewport().GetVisibleRect().HasPoint(seatPoint),"Freier Blick auf den rechten Sitz");  // ↳ Verhindert eine versehentliche Auswahl über die Bedienleiste.
        BrushEvent(seatPoint,true);yield return 0;BrushEvent(seatPoint,false);yield return 0;yield return 0;  // ↳ Aus der freien Welt direkt die zweite Stuhlkarte öffnen.
        Must(Panel=="info"&&Selected==id&&TerracePart==2&&Ui.HasAction(once)&&Ui.HasAction("Als Pausenplatz"),"Einmalige und dauerhafte Wahl getrennt erreichbar");Ui.AuditFaces();  // ↳ Die Karte bietet beide Entscheidungen nebeneinander an.
        var click=Ui.Spot(once)??throw new InvalidOperationException("Bedienfläche für die einmalige Pause fehlt");  // ↳ Trifft die aktive Taste an ihrem tatsächlichen Bildschirmort.
        MouseAt(click);MouseAt(click,false);yield return 0;  // ↳ Die erste Betätigung erteilt den Auftrag über die Oberfläche.
        var order=V.Player.Jobs.Single();Must(order.Tool=="sit"&&order.Id==id&&order.Chair==2&&order.Goal==Table().Door&&V.OccupiedChair(Table())==2,"Rechter Sitz bereits beim Losgehen belegt");  // ↳ Der Auftrag muss vor der zweiten Betätigung feststehen.
        using(var twice=new InputEventMouseButton{Position=click,ButtonIndex=MouseButton.Left,Pressed=true,DoubleClick=true}){  // ↳ Die zweite Betätigung trägt dieselbe Doppelklickkennung wie eine echte Maus.
            QaInput=true;try{_Input(twice);}finally{QaInput=false;}  // ↳ Schickt das Ereignis durch die reguläre Behandlung und begrenzt die Prüffreigabe.
        }  // ↳ Die Taste wird am ursprünglichen Punkt losgelassen.
        MouseAt(click,false);yield return 0;yield return 0;  // ↳ Auch eine inzwischen deaktivierte Fläche darf keinen Weltauftrag durchlassen.
        Must(Selected==id&&TerracePart==2&&Panel=="info"&&Ui.Locked(once)&&!Ui.HasAction(once)&&Ui.Locked("Als Pausenplatz")&&!Ui.Explaining,"Belegte Karte nach Doppelklick");  // ↳ Die Karte bleibt sichtbar und erklärt die Sperre.
        Must(V.Player.Jobs.Single()==order&&Table().ChairColours==before&&V.OccupiedChair(V.By(id+3)!)==0,"Genau ein Auftrag ohne Änderung am zweiten Tisch");  // ↳ Keine zweite Buchung oder dauerhafte Umschaltung.
        InspectPiece(id,1,false);yield return 0;Must(Ui.Locked(once)&&!Ui.HasAction(once)&&!V.PauseHere(Table(),1).Ok,"Keine weitere Pause am anderen Stuhl");  // ↳ Die handelnde Figur kann nur einmal Platz nehmen.
        Open("");V.Advance(.02);Must(V.Player.Next!=null&&V.OccupiedChair(Table())==2&&!World.Actor(V.Player).Seated,"Auf dem Weg zur Terrasse");  // ↳ Der reservierte Stuhl gehört auch vor der Ankunft zum laufenden Auftrag.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));Paused=true;Open("");yield return 0;yield return 0;  // ↳ Prüft den Spielstand bereits auf dem Hinweg.
        Must(V.Player.Jobs.Single()==order&&V.OccupiedChair(Table())==2&&Table().ChairColours==before,"Einmaliges Ziel nach Laden des Hinwegs");  // ↳ Die Vorliebe bleibt am linken Stuhl.
        AdvanceTo(.0425);for(int i=0;i<12;i++)yield return 0;CheckWalk(false);  // ↳ Derselbe Antritt wie bei der dauerhaften Wahl des rechten Platzes.
        AdvanceTo(.5);for(int i=0;i<12;i++)yield return 0;CheckPose();  // ↳ Prüft Blick, Hüfte und Sohlen am tatsächlich gewählten Sitz.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));Paused=true;Open("");for(int i=0;i<12;i++)yield return 0;CheckPose();  // ↳ Die neue Figur sitzt weiterhin auf dem einmaligen Platz.
        Must(V.OccupiedChair(Table())==2&&Table().ChairColours==before,"Rechts sitzen ohne die linke Vorliebe zu überschreiben");  // ↳ Abweichende Sitzwahl bleibt im Auftrag.
        AdvanceTo(.9575);for(int i=0;i<12;i++)yield return 0;CheckWalk(true);  // ↳ Auch der Rückweg beginnt auf der richtigen Tischseite.
        Drain();yield return 0;Must(V.OccupiedChair(Table())==0&&V.Player.At==Table().Door&&!World.Actor(V.Player).Seated&&V.S.Body.Fatigue is >25 and <35,"Genau einmal erholt und Zugang erreicht");  // ↳ Zwei Erholungen würden die Müdigkeit zu stark senken.
        Must(V.Perform(id,"sit").Ok&&V.OccupiedChair(Table())==1,"Nächste gewöhnliche Pause wieder links");V.Cancel();  // ↳ Prüft die nächste tatsächliche Vormerkung und gibt sie vor dem Sitzen wieder frei.
        Must(!V.Busy&&V.OccupiedChair(Table())==0&&Table().ChairColours==before&&V.F.Money==cash,"Auswahl ohne Umbau oder Kosten");  // ↳ Die folgende Gestaltung beginnt ohne offenen Auftrag.
        GD.Print("OK HIER SITZEN 3D · Weltklick, Regen, Erholung, Doppelklick, Hinweg, Laden unterwegs und im Sitzen, Rückweg und ursprünglicher Pausenplatz");  // ↳ Erst die vollständige Gegenprobe bestätigt die einmalige Wahl.
    }  // ↳ Beendet die Bedienprobe der Platzwahl.
    IEnumerable<int> SiteMarkChecks(int id){  // ↳ Zwei gleich benannte Stühle bleiben über Terrassennummer und Teil getrennt erreichbar.
        phase="Hofkennzeichen";Open("");Paused=true;yield return 0;  // ↳ Der gestaltete Tisch aus der Stoffprobe bleibt stehen.
        var table=V.By(id)!;var other=V.By(id+3)!;var template=V.S.ParasolTemplate;  // ↳ Kennzeichen dürfen das bezahlte Erscheinungsbild nicht ersetzen.
        decimal cash=V.F.Money,cost=V.F.Log.Cost,gain=V.F.Log.Gain;int stock=V.Stock;  // ↳ Vor der ersten Eingabe Kasse, Tagesbuch und Bestand festhalten.
        const string same="Bienenruh",changed="Kleeblick";  // ↳ Der gleiche Name dient beiden Plätzen, die spätere Änderung nur einem.
        string First()=> $"Treffer {same} · links · {table.At.X}, {table.At.Z} m";  // ↳ Unterscheidet die gleichnamigen Karten anhand der Seite und des Standorts.
        string Second(string name)=> $"Treffer {name} · rechts · {table.At.X}, {table.At.Z} m";  // ↳ Unterscheidet die gleichnamigen Karten anhand der Seite und des Standorts.
        void TypeInto(string key,string text){  // ↳ Eingabe und Suche über die tatsächlich sichtbaren Textfelder auslösen.
            var edit=Ui.Widget<LineEdit>(key);Must(edit.Visible,"Sichtbares Eingabefeld "+key);  // ↳ Kein Schreiben in ein verdecktes Vorgängerfeld.
            edit.GrabFocus();edit.Text=text;edit.EmitSignal(LineEdit.SignalName.TextChanged,text);  // ↳ Die reguläre Änderung des Entwurfs oder Suchfilters melden.
        }  // ↳ Ende der Texteingabe.
        Must(Desk.Text==120&&V.S.Marks==null,"Große Schrift und Hof ohne Kennzeichen");  // ↳ Der ältere Aufbau benötigt keine leere Zusatzliste.
        Inspect(id,true);yield return 0;Hit("Kennzeichen");yield return 0;  // ↳ Vom Objektinspektor aus die gesamte Terrasse wählen.
        Must(Ui.MarkPart==-1&&!Ui.HasAction("Kennzeichen übernehmen"),"Leere Bezeichnung gesperrt");  // ↳ Das Öffnen allein darf kein Objekt benennen.
        var untouched=ValleyStore.Encode(V);TypeInto("mark.name","Probe");yield return 0;  // ↳ Die Eingabe bleibt bis zur Bestätigung ein Entwurf.
        KeyPress(Key.J);yield return 0;Must(Ui.Editing&&Ui.MarkPart==-1,"Keine Hofbuchtaste beim Schreiben");  // ↳ Ein Buchstabe darf die Bedienseite nicht wechseln.
        KeyPress(Key.Escape);yield return 0;Must(!Ui.Editing&&Ui.MarkPart==-1,"Erstes Escape beendet nur das Schreiben");  // ↳ Die allgemeine Fokusregel gilt auch beim Benennen.
        Hit("Kennzeichen zurück");yield return 0;  // ↳ Den Entwurf vor dem Speichern verwerfen.
        Must(Panel=="info"&&Ui.MarkPart==null&&untouched.SequenceEqual(ValleyStore.Encode(V)),"Abbruch ohne Eintrag");  // ↳ Inspektor und unveränderter Hof sind wieder erreichbar.
        var terrace=new SiteMark(id,-1,"Laubplatz",0xc98617,MarkShape.Quadrat);  // ↳ Das Gesamtobjekt hat sein eigenes Zeichen.
        var canopy=new SiteMark(id,0,"Sonnendach",0x26724a,MarkShape.Raute);  // ↳ Der Schirm teilt sich die Objektnummer mit den Stühlen.
        var one=new SiteMark(id,1,same,0xb34738,MarkShape.Raute);  // ↳ Rote Raute am ersten Platz.
        var two=new SiteMark(id,2,same,0xc98617,MarkShape.Quadrat);  // ↳ Goldenes Quadrat am zweiten Platz trotz gleichen Namens.
        foreach(var mark in new[]{terrace,canopy,one,two}){  // ↳ Jede Oberfläche benötigt eine eigene ausdrückliche Freigabe.
            if(mark.Part<0)Inspect(id,true);else InspectPiece(id,mark.Part,true);yield return 0;Hit("Kennzeichen");yield return 0;  // ↳ Beginnt die Namenswahl immer auf der zuständigen Karte.
            Must(Ui.MarkPart==mark.Part&&Selected==id,"Gewähltes Stück am eigenen Tisch");  // ↳ Vor der Eingabe prüfen, welches Teil gerade aktiv ist.
            TypeInto("mark.name",mark.Name);yield return 0;KeyPress(Key.Escape);yield return 0;  // ↳ Den Fokus für die anschließende Mauswahl freigeben.
            Hit("Zeichen "+mark.Shape);yield return 0;  // ↳ Das Symbol über die tatsächliche Schaltfläche setzen.
            Hit(mark.Colour==0xc98617?"Farbe Gold":mark.Colour==0xb34738?"Farbe Rot":"Farbe Grün");yield return 0;  // ↳ Gold, Rot und Grün im Menü auswählen.
            Shot("hof-zeichen");Ui.AuditFaces();Hit("Kennzeichen übernehmen");yield return 0;  // ↳ Die Bedienflächen auch mit vergrößerter Schrift prüfen.
            Must(Panel=="info"&&V.MarkOf(id,mark.Part)==mark,"Kennzeichen des einzelnen Teils "+mark.Part);  // ↳ Name, Symbol, Farbe und Kennung müssen gemeinsam ankommen.
        }  // ↳ Ende der vier Freigaben.
        var saved=ValleyStore.Encode(V);LoadWorld(ValleyStore.Decode(saved));Paused=true;yield return 0;  // ↳ Eine echte gespeicherte Welt ohne Auswahl aus der vorigen Ansicht laden.
        Inspect(id,true);World.Yaw=0;World.Pitch=.9f;World.Camera(V,0,true);yield return 0;yield return 0;  // ↳ Freien Blick auf die Objektkarte in der Nähe schaffen.
        Must(Ui.ReadingMark==terrace&&V.MarkOf(id,0)==canopy&&V.MarkOf(id,1)==one&&V.MarkOf(id,2)==two,"Objektkarte und vier Kennzeichen nach Laden");  // ↳ Die Karte beschreibt das Ganze und hält die Teile auseinander.
        InspectPiece(id,0,true);yield return 0;yield return 0;Must(Ui.ReadingMark==canopy,"Kennzeichen des Schirms");Hit("Karte Kennzeichen");yield return 0;  // ↳ Die Weltkarte zeigt nur den gewählten Schirm.
        Must(Ui.MarkPart==0&&Selected==id,"Schirm aus der Objektkarte");  // ↳ Der danebenliegende Sitzplatz bleibt unverändert.
        Hit("Kennzeichen zurück");yield return 0;  // ↳ Kehrt vor der Suche zur Terrasse zurück.
        Open("find");yield return 0;TypeInto("global",same);yield return 0;  // ↳ Über den gemeinsamen Namen beide Suchtreffer erreichen.
        Must(Ui.HasAction(First())&&Ui.HasAction(Second(same)),"Beide gleichnamigen Stühle in der Hofsuche");  // ↳ Kein Überschreiben nach Name oder Reihenfolge.
        Hit(Second(same));yield return 0;Must(Panel=="info"&&TerracePart==2,"Treffer öffnet den rechten Stuhl");Hit("Kennzeichen");yield return 0;Must(Selected==id&&Ui.MarkPart==2&&Ui.Widget<LineEdit>("mark.name").Text==same,"Zweiter Sitz im Entwurf");  // ↳ Aus dem eindeutigen Suchtreffer gezielt den Namen bearbeiten.
        Must(saved.SequenceEqual(ValleyStore.Encode(V)),"Lesen und Suchen ohne Umbuchung");  // ↳ Durch die Auswahl selbst darf kein Zeichen wechseln.
        TypeInto("mark.name",changed);yield return 0;KeyPress(Key.Escape);yield return 0;  // ↳ Nur den zweiten Namen ersetzen.
        Hit("Zeichen Kreis");yield return 0;Hit("Farbe Blau");yield return 0;Hit("Kennzeichen übernehmen");yield return 0;  // ↳ Symbol und Farbe des zweiten Stuhls gemeinsam ändern.
        Must(V.MarkOf(id,1)==one&&V.MarkOf(id,2)==new SiteMark(id,2,changed,0x256599,MarkShape.Kreis),"Erster Platz unverändert");  // ↳ Die beiden gleichnamigen Ziele müssen unabhängig bleiben.
        Open("find");yield return 0;TypeInto("global",same);yield return 0;  // ↳ Die alte Suche nach dem Umbenennen erneut aufrufen.
        Must(Ui.HasAction(First())&&!Ui.HasAction(Second(same)),"Suchindex nach Änderung erneuert");  // ↳ Der frühere zweite Treffer ist ungültig.
        TypeInto("global",changed);yield return 0;Hit(Second(changed));yield return 0;Must(Panel=="info"&&TerracePart==2,"Treffer öffnet den rechten Stuhl");Hit("Kennzeichen");yield return 0;  // ↳ Aus dem eindeutigen Suchtreffer gezielt den Namen bearbeiten.
        Must(Ui.MarkPart==2&&Selected==id,"Entfernen betrifft den umbenannten Platz");Hit("Kennzeichen entfernen");yield return 0;  // ↳ Nur das ausdrücklich angewählte Zeichen entfernen.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));Paused=true;yield return 0;  // ↳ Auch die Entfernung muss nach erneutem Laden wirksam bleiben.
        Must(V.MarkOf(id,2)==null&&V.MarkOf(id,1)==one&&V.MarkOf(id,0)==canopy&&V.MarkOf(id)==terrace&&V.S.Marks?.Count==3,"Genau ein Kennzeichen gelöscht");  // ↳ Weder Schirm noch andere Plätze verlieren ihre Verbindung.
        Must(V.By(id)==table&&V.By(other.Id)==other&&V.S.ParasolTemplate==template&&V.F.Money==cash&&V.F.Log.Cost==cost&&V.F.Log.Gain==gain&&V.Stock==stock,"Keine Änderung an Ausführung, Buchungen oder Bestand");  // ↳ Beide Terrassen und die gespeicherte Stoffvorlage vollständig erhalten.
        GD.Print("OK HOFKENNZEICHEN 3D · 120 % · Objektkarte, Schirm, zwei gleichnamige Stühle, Fokus, Abbruch, Suche, Ändern, Entfernen und Laden ohne Zahlung");  // ↳ Den vollständigen Bedienweg bestätigen.
    }  // ↳ Ende der Kennzeichenprobe.
    void CheckChairShift(Mesh before,Mesh after,int number){  // ↳ Die gebauten Punkte unabhängig von der berechneten Sitzposition prüfen.
        Must(before.GetSurfaceCount()==after.GetSurfaceCount(),"Materialgruppen der Terrasse");  // ↳ Das Umstellen erfordert keine neuen Bauteile.
        int moved=0;var old=number==1?Architecture.TerraceChair:Architecture.OtherChair;  // ↳ Die Probe beginnt bei den beiden ursprünglichen Stühlen.
        var origin=Architecture.TerraceTable+new Vector3(old.X,0,old.Y);  // ↳ Die Verschiebung ist tischlokal.
        var goal=Architecture.TerraceTable+new Vector3(number==1?-.9f:.82f,0,.1f);  // ↳ Die beiden Ziele in Metern statt Millimetern.
        var turn=new Basis(Vector3.Up,Mathf.DegToRad(number==1?90:-90))*(number==1?Architecture.TerraceChairBasis:Architecture.OtherChairBasis).Inverse();  // ↳ Von der jeweiligen Ursprungslage zur ausdrücklich gewählten Drehung.
        for(int i=0;i<before.GetSurfaceCount();i++){  // ↳ Auch Schirm, Tisch und der andere Stuhl liegen in diesen Flächen.
            using var a=before.SurfaceGetArrays(i);using var b=after.SurfaceGetArrays(i);  // ↳ Der Vergleich liest die echten Modelle.
            var oldPoints=a[(int)Mesh.ArrayType.Vertex].AsVector3Array();var points=b[(int)Mesh.ArrayType.Vertex].AsVector3Array();  // ↳ Nur die Positionen dürfen sich ändern.
            Must(oldPoints.Length==points.Length,"Bauteile beim Umstellen erhalten");  // ↳ Kein zusätzliches oder verschwundenes Möbel.
            for(int j=0;j<points.Length;j++){  // ↳ Jeder geänderte Punkt muss zur gleichen Bewegung gehören.
                if(points[j]==oldPoints[j])continue;  // ↳ Unbeteiligte Teile bleiben am alten Ort.
                var relative=oldPoints[j]-origin;  // ↳ Die Drehachse geht durch die ursprüngliche Stuhlmitte.
                Must(new Vector2(relative.X,relative.Z).Length()<.39f&&points[j].DistanceTo(goal+turn*relative)<.001f,"Bewegung außerhalb von Stuhl "+number);  // ↳ Ein Millimeter ist die kleinste Eingabe.
                moved++;  // ↳ Ein unverändertes Modell darf die Probe nicht bestehen.
            }  // ↳ Ende des Punktvergleichs.
        }  // ↳ Ende der Materialgruppen.
        Must(moved>180,"Sitz und Gestell wurden tatsächlich bewegt");  // ↳ Nicht nur den Mittelpunkt des Stuhls prüfen.
    }  // ↳ Ende der Modellprobe.
    IEnumerable<int> ChairMoveChecks(int id){  // ↳ Nach der Farb- und Kennzeichenprobe bleiben zwei vollständig ausgestattete Terrassen verfügbar.
        phase="Stühle stellen";Paused=true;InspectPiece(id,2,false);yield return 0;  // ↳ Ruft das betreffende Einzelstück am gedrehten Tisch auf.
        Site Table()=>V.By(id)!;  // ↳ Auch nach dem Laden immer die aktuelle Terrasse lesen.
        var original=Table();var other=V.By(id+3)!;var mark=V.MarkOf(id,1);var template=V.S.ParasolTemplate;  // ↳ Bei jedem Schritt die richtigen Teile wiederfinden.
        var start=World.ChairMesh(id);decimal cash=V.F.Money,cost=V.F.Log.Cost;int stock=V.Stock;  // ↳ Die Änderung betrifft nur die Möbelstellung.
        Hit("Als Pausenplatz");yield return 0;var before=ValleyStore.Encode(V);  // ↳ Die Wahl gilt genau für den aufgerufenen Stuhl.
        InspectPiece(id,1,false);yield return 0;  // ↳ Der Stellversuch beginnt unabhängig vom rechten Pausenplatz am linken Sitz.
        var first=new ChairPose(-900,100,90);var second=new ChairPose(820,100,-90);  // ↳ Zwei gültige, gegenüber der Ausgangslage verschobene und gedrehte Sitze.
        IEnumerable<int> FloorClick(int x,int z){  // ↳ Projiziert den gewünschten Bodenpunkt unabhängig von der neuen Eingaberoutine.
            var table=Table();var prior=V.Player.Jobs.ToArray();  // ↳ Auch bei einem gesperrten Versuch darf kein anderer Hofauftrag entstehen.
            var local=Architecture.TerraceTable+new Vector3(x/1000f,0,z/1000f);  // ↳ Das Pflaster liegt oberhalb der Wiese. Die Maße beginnen am Tisch.
            var point=World.OnGround(WorldView.Locate(table))+local.Rotated(Vector3.Up,-Mathf.DegToRad(table.Degrees));  // ↳ Bodenhöhe und Drehung entsprechen dem tatsächlich gebauten Modell.
            var screen=World.Eye.UnprojectPosition(point);  // ↳ Erst jetzt entstehen die Bildschirmkoordinaten für den Zeiger.
            Must(table.Degrees!=0&&!World.Eye.IsPositionBehind(point)&&GetViewport().GetVisibleRect().HasPoint(screen)&&!Ui.Covered(screen),"Freier Terrassenpunkt "+screen);  // ↳ Der Klick muss auf der gedrehten Terrasse außerhalb des Menüs liegen.
            BrushEvent(screen,true);yield return 0;BrushEvent(screen,false);yield return 0;yield return 0;  // ↳ Getrennte Bilder für Drücken und Loslassen über die echte Godot-Eingabe.
            Must(Panel=="info"&&Selected==id&&Ui.ChairDraft!=null&&Table()==table&&V.Player.Jobs.SequenceEqual(prior),"Bodenklick nur als Vorschau am selben Tisch");  // ↳ Weder Bauen noch Gehen oder eine fremde Objektauswahl auslösen.
        }  // ↳ Die nächsten Prüfungen lesen den sichtbaren Entwurf und die vorhandenen Regler.
        void Set(ChairPose pose){  // ↳ Regler und Zahlenfeld in derselben Vorschau bedienen.
            Ui.Widget<HSlider>("chair.x").Value=pose.Xmm;Ui.Widget<SpinBox>("chair.z.number").Value=pose.Zmm;  // ↳ Beide Tischachsen in Millimetern.
            Ui.Widget<HSlider>("chair.turn").Value=pose.Turn;  // ↳ Ganze Grad in der Anzeige.
        }  // ↳ Ende der Eingabe.
        void Offer(int number,ChairPose? pose){  // ↳ Der tatsächlich angezeigte Entwurf entscheidet.
            Must(Ui.ChairDraft is {Ready:true} draft&&draft.Number==number&&draft.Before==Table()&&draft.Pose==pose&&Ui.HasAction("Stuhlposition übernehmen"),"Freier Stellplatz "+number);  // ↳ Nur eine gültige Änderung kann übernommen werden.
            Ui.AuditFaces();  // ↳ Auch unter 120 Prozent Schrift müssen alle Ziele erreichbar sein.
        }  // ↳ Ende der Angebotsprüfung.
        Hit("Stuhl stellen");yield return 0;yield return 0;Set(first);yield return 0;yield return 0;Offer(1,first);Shot("stuhl-platz");  // ↳ Der Pausenplatz steht weiterhin auf zwei.
        CheckChairShift(start,World.ChairMesh(id),1);  // ↳ Bereits der Entwurf zeigt die echte Verschiebung.
        var field=Ui.Widget<SpinBox>("chair.x.number").GetLineEdit();field.GrabFocus();yield return 0;  // ↳ Zunächst bearbeitet die Person noch das Zahlenfeld.
        Must(Ui.Editing,"Zahleneingabe hat den Fokus");  // ↳ Der erste Klick muss tatsächlich aus dem Eingabefeld kommen.
        foreach(int tick in FloorClick(-907,103))yield return tick;  // ↳ Der erste Klick beendet nur die Feldbearbeitung.
        Must(!Ui.Editing&&Ui.ChairDraft?.Pose==first,"Fokuswechsel ohne Versetzen");  // ↳ Der vorige Entwurf bleibt vollständig stehen.
        foreach(int tick in FloorClick(-907,103))yield return tick;  // ↳ Zwei nicht auf Zentimeter gerundete Zielwerte prüfen die Rückprojektion.
        var exact=new ChairPose(-907,103,90);Offer(1,exact);  // ↳ Der Klick übernimmt die zuvor gewählte Blickrichtung.
        Must(Ui.Widget<HSlider>("chair.x").Value==exact.Xmm&&Ui.Widget<SpinBox>("chair.z.number").Value==exact.Zmm&&Ui.Widget<HSlider>("chair.turn").Value==exact.Turn,"Bodenpunkt und Regler stimmen überein");  // ↳ Beide Eingabewege zeigen denselben Entwurf.
        foreach(int tick in FloorClick(-700,100))yield return tick;  // ↳ Der Punkt liegt auf der Terrasse, aber außerhalb des erlaubten Bereichs.
        Must(Ui.ChairDraft is {Ready:false} edge&&edge.Pose==exact&&Ui.ChairMoveHint.Length>0&&!Ui.HasAction("Stuhlposition übernehmen"),"Kein stilles Einrasten auf den Rand");  // ↳ Auch der alte gültige Entwurf ist bis zur Korrektur gesperrt.
        Ui.Widget<HSlider>("chair.z").Value=100;yield return 0;yield return 0;Offer(1,exact with{Zmm=100});  // ↳ Ein Regler kann am letzten gewählten Punkt wieder ansetzen.
        Hit("Stuhlposition abbrechen");yield return 0;yield return 0;  // ↳ Die Vorschau verlassen.
        Must(Panel=="info"&&Selected==id&&before.SequenceEqual(ValleyStore.Encode(V)),"Abbruch ohne Wirkung");  // ↳ Der gespeicherte Hof bleibt vollständig gleich.
        Hit("Stuhl stellen");yield return 0;yield return 0;Set(first);yield return 0;yield return 0;Hit("Stuhlposition übernehmen");yield return 0;yield return 0;  // ↳ Erst hier ist Stuhl eins dauerhaft bewegt.
        var single=World.ChairMesh(id);CheckChairShift(start,single,1);  // ↳ Auch nach Verlassen des Fensters stimmt das Modell.
        InspectPiece(id,2,false);yield return 0;Hit("Stuhl stellen");yield return 0;yield return 0;  // ↳ Die zweite Karte öffnet den rechten Stellplatz.
        Set(new(900,100,-90));yield return 0;yield return 0;Shot("stuhl-eng");  // ↳ Neben der Hortensie fehlt der nötige Platz für den Körper.
        Must(Ui.ChairDraft is {Ready:false,Number:2,Reason.Length:>0}&&!Ui.HasAction("Stuhlposition übernehmen")&&Table().ChairColours.PlaceTwo==null,"Enger Zugang gesperrt");  // ↳ Die Vorschau allein darf keinen ungültigen Sitz setzen.
        Set(second);yield return 0;yield return 0;Offer(2,second);  // ↳ Der bisherige Nachweis über die Zahlenfelder bleibt bestehen.
        foreach(int tick in FloorClick(900,100))yield return tick;  // ↳ Der rechte Stuhl behindert an dieser Stelle den Weg am Kübel.
        Must(Ui.ChairDraft is {Number:2,Ready:false,Pose:{Xmm:900,Zmm:100,Turn:-90}} tight&&tight.Reason.Contains("Kübel")&&!Ui.HasAction("Stuhlposition übernehmen"),"Gleiche Wegsperre nach Bodenklick");  // ↳ Auch innerhalb der Reglergrenzen entscheidet die Geometrie.
        foreach(int tick in FloorClick(820,100))yield return tick;  // ↳ Die gültige Rückkehr erfolgt direkt auf dem Boden.
        Offer(2,second);Hit("Stuhlposition übernehmen");yield return 0;yield return 0;  // ↳ Erst jetzt darf die danach bereits geprüfte Änderung am Modell wirksam werden.
        CheckChairShift(single,World.ChairMesh(id),2);  // ↳ Der erste Sitz behält seine neue Position.
        var pair=original.ChairColours with{SecondChair=true,PlaceOne=first,PlaceTwo=second};  // ↳ Sämtliche zuvor geprüften Farben und Stoffmuster bleiben erhalten.
        Must(Table().ChairColours==pair&&V.F.Money==cash&&V.F.Log.Cost==cost&&V.Stock==stock&&Paused,"Beide Stühle ohne Kosten oder Zeitlauf");  // ↳ Keine Anschaffung und keine Neulackierung.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));Paused=true;Open("");yield return 0;yield return 0;  // ↳ Den gebauten Hof neu laden.
        Must(Table().ChairColours==pair&&V.MarkOf(id,1)==mark&&V.By(id+3)==other,"Stühle, Kennzeichen und zweite Terrasse nach Laden");  // ↳ Platzierung bleibt an der richtigen Terrasse.
        CheckChairShift(single,World.ChairMesh(id),2);  // ↳ Der Aufbau aus dem Speicherstand hat dieselbe Geometrie.
        var frame=new Basis(Vector3.Up,Mathf.DegToRad(-Table().Degrees));  // ↳ Die gedrehte Terrasse setzt den lokalen Bezug in die Welt um.
        var centre=WorldView.Locate(Table())+frame*(Architecture.TerraceTable+new Vector3(.82f,0,.1f));  // ↳ Der rechte Sitz liegt vom Tisch aus 820 Millimeter nach rechts und 100 nach vorn.
        var facing=frame*new Basis(Vector3.Up,Mathf.DegToRad(-90));  // ↳ Die Figur soll in die unabhängig vorgegebene Richtung sehen.
        Must(WorldView.ChairCentre(Table(),2).DistanceTo(centre)<.001f&&(frame*Architecture.ChairFrame(pair,2)).Z.Dot(facing.Z)>.9999f,"Sitzmitte und Drehung in Weltkoordinaten");  // ↳ Keine Vertauschung von Achsen oder Vorzeichen.
        V.S.Body=V.S.Body with{Fatigue=40};Must(V.Perform(id,"sit").Ok,"Pause am verschobenen Platz");  // ↳ Dieselbe reale Pausenhandlung wie bei der ursprünglichen Sitzordnung.
        InspectPiece(id,1,false);yield return 0;Hit("Stuhl stellen");yield return 0;yield return 0;  // ↳ Ruft das betreffende Einzelstück am gedrehten Tisch auf.
        Hit("Stuhl zurücksetzen");yield return 0;yield return 0;Offer(1,null);  // ↳ Die linke Seite ist weiterhin verfügbar.
        Hit("Stuhlposition abbrechen");yield return 0;InspectPiece(id,2,false);yield return 0;Hit("Stuhl stellen");yield return 0;yield return 0;Hit("Stuhl zurücksetzen");yield return 0;yield return 0;  // ↳ Verwirft den freien Entwurf und prüft den belegten Stuhl separat.
        Must(Ui.ChairDraft is {Number:2,Ready:false} blocked&&blocked.Reason.Contains("Pause")&&!Ui.HasAction("Stuhlposition übernehmen")&&Ui.ChairMoveHint.Contains("Pause"),"Belegten Pausenplatz erklären und sperren");  // ↳ Der Ablehnungsgrund ist im Menü verfügbar.
        foreach(int tick in FloorClick(840,0))yield return tick;  // ↳ Auch ein freier Bodenpunkt kann den laufenden Pausenauftrag nicht verdrängen.
        Must(Ui.ChairDraft is {Number:2,Ready:false}&&Ui.ChairMoveHint.Contains("Pause")&&!Ui.HasAction("Stuhlposition übernehmen")&&Table().ChairColours==pair&&V.Player.Jobs.Single().Tool=="sit","Belegter Stuhl bleibt nach Klick gesperrt");  // ↳ Der belegte Platz behält Stellung und Auftrag.
        GD.Print("OK STUHLPUNKT 3D · gedrehte Terrasse, Feldfokus, Millimeter, Regler, Rand, Kübel, Abbruch, Übernahme und Pausensperre");  // ↳ Eigener Nachweis für die räumliche Eingabe.
        Ui.AuditFaces();KeyPress(Key.Escape);yield return 0;yield return 0;  // ↳ Den Entwurf auf dem Tastaturweg verlassen.
        Must(Panel=="info"&&Table().ChairColours==pair&&V.Player.Jobs.Single().Tool=="sit","Plätze und Pause nach Abbruch");Open("");  // ↳ Auch der frühere Entwurf für Stuhl eins bleibt wirkungslos.
        double half=Valley.Length(V.Player.Jobs.Single())*.5;  // ↳ In der Mitte der tatsächlichen Pause ist die Figur sicher abgesenkt.
        for(int i=0;i<8000&&V.Player.Work<half;i++)V.Advance(.02);  // ↳ Ankunft und Arbeitsfortschritt niemals vorgeben.
        void Seated(){  // ↳ Die sichtbare Haltung sowohl vor als auch nach dem Laden prüfen.
            var actor=World.Actor(V.Player);var hip=(centre with{Y=0})-facing.Z*.04f;  // ↳ Am Sitz liegt die Figur vier Zentimeter hinter der geometrischen Mitte.
            Must(actor.Seated&&(actor.Position with{Y=0}).DistanceTo(hip)<.02f&&actor.Basis.Z.Dot(facing.Z)>.99f,"Tatsächliche Sitzposition und Blickrichtung");  // ↳ Das ursprüngliche Modell würde die Probe verfehlen.
        }  // ↳ Ende der Sitzprobe.
        for(int i=0;i<12;i++)yield return 0;Seated();  // ↳ Genügend Bilder zum Aufbau der Figur.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));Paused=true;Open("");  // ↳ Auch mitten in der Pause bleiben Platz und Auftrag erhalten.
        for(int i=0;i<12;i++)yield return 0;Seated();  // ↳ Die geladene Figur sitzt weiterhin am richtigen Ort.
        Drain();yield return 0;Must(!World.Actor(V.Player).Seated&&V.S.Body.Fatigue<35,"Pause wirksam beendet");  // ↳ Mit dem Aufstehen wird der rechte Sitz wieder frei.
        Inspect(id,false);yield return 0;  // ↳ Die beiden Stühle einzeln zurückstellen.
        foreach(int n in new[]{2,1}){  // ↳ Den eben freigegebenen Stuhl zuerst prüfen.
            InspectPiece(id,n,false);yield return 0;  // ↳ Beide Karten nach dem Ende der Pause einzeln öffnen.
            Hit("Stuhl stellen");yield return 0;yield return 0;  // ↳ Der Stellauftrag gilt für das ausgewählte Stück.
            var prior=Table();Hit("Stuhl zurücksetzen");yield return 0;yield return 0;Offer(n,null);  // ↳ Die Originalstellung ist zunächst eine Vorschau.
            Must(Table()==prior,"Rückstellung wartet auf Bestätigung");Hit("Stuhlposition übernehmen");yield return 0;yield return 0;  // ↳ Erst hier wird die Position entfernt.
            if(n==2)CheckChairShift(start,World.ChairMesh(id),1);  // ↳ Der linke Stuhl wurde durch die erste Rückstellung nicht verändert.
        }  // ↳ Ende der einzelnen Rückstellungen.
        Hit("Als Pausenplatz");yield return 0;  // ↳ Die Wahl gilt genau für den aufgerufenen Stuhl.
        Must(Table()==original&&V.By(id+3)==other&&V.MarkOf(id,1)==mark&&V.S.ParasolTemplate==template&&V.F.Money==cash&&V.F.Log.Cost==cost&&V.Stock==stock,"Ursprungslage mit Farben und Kennzeichen ohne Buchung");  // ↳ Beide Geländeobjekte und die Kasse bleiben unverändert.
        InspectPiece(other.Id,1,true);World.Distance=12.75f;yield return 0;yield return 0;  // ↳ Die zweite Terrasse erhält eine eigene Stuhlansicht.
        (float,float,float,float,float) Viewpoint()=>(World.Target.X,World.Target.Z,World.Distance,World.Yaw,World.Pitch);  // ↳ Prüft die Zielwerte der Kamera unabhängig von der Bewegungsdauer.
        var initialView=Viewpoint();Hit("Stuhl stellen");yield return 0;yield return 0;  // ↳ Die Hilfe soll später genau zu dieser Bearbeitung zurückführen.
        Set(first);yield return 0;yield return 0;  // ↳ Eine geänderte Lage bleibt bis zur ausdrücklichen Bestätigung ein Entwurf.
        var previewView=Viewpoint();var previewMesh=World.ChairMesh(other.Id);  // ↳ Auch das gezeichnete Modell muss beim Lesen erhalten bleiben.
        Must(Ui.ChairDraft is {Ready:true,Number:1} plan&&plan.Before==other&&plan.Pose==first&&initialView!=previewView,"Stellvorschau der zweiten Terrasse");  // ↳ Der Gegenversuch braucht eine echte Änderung am zweiten Tisch.
        foreach(bool costs in new[]{false,true}){  // ↳ Die Anleitung und die Kostenkarte haben getrennte Schaltflächen.
            Ui.ClearCursor();KeyPress(Key.F1);yield return 0;yield return 0;  // ↳ F1 ohne vorherige Tastenauswahl auf dem aktiven Entwurf öffnen.
            Must(Ui.GuideTopic=="stuhl","Stuhlhilfe auf der zweiten Terrasse");  // ↳ Ein anderer Hilfetext darf die Rückkehr nicht zufällig erfüllen.
            if(!Ui.HasAction("Werkzeug öffnen")){Hit("Anleitung");yield return 0;}  // ↳ Ein Hinweis am Mauszeiger kann direkt die Kostenkarte öffnen.
            if(costs){Hit("Folgen prüfen");yield return 0;}  // ↳ Die Entscheidungskarte vom selben Artikel aus anwählen.
            Hit(costs?"Entscheidung öffnen":"Werkzeug öffnen");yield return 0;yield return 0;  // ↳ Über die angebotene Aktion statt über die Schließtaste zurückkehren.
            Must(!Ui.Explaining&&Panel=="info"&&Selected==other.Id&&Ui.ChairDraft?.Pose==first&&Ui.HasAction("Stuhlposition übernehmen")&&  // ↳ Das Öffnen der Hilfe darf weder wechseln noch bestätigen.
                World.ChairMesh(other.Id)==previewMesh&&Viewpoint()==previewView&&V.By(other.Id)==other,"Hilfe bewahrt Terrasse, Vorschau und Kamera");  // ↳ Kein Rücksprung zum ersten Tisch oder zum alten Zoom.
        }  // ↳ Beide Rückwege führen zum selben unbearbeiteten Hof.
        Hit("Stuhlposition abbrechen");yield return 0;yield return 0;  // ↳ Erst der bewusste Abbruch verwirft die Lagewahl.
        Must(Selected==other.Id&&Ui.ChairDraft==null&&Viewpoint()==initialView&&V.By(other.Id)==other,"Abbruch nach F1 bewahrt die ursprüngliche Ansicht");  // ↳ Die vorherige Entfernung und Blickrichtung gelten wieder.
        GD.Print("OK STUHLLAGE 3D · zwei Stühle, Millimeter und Grad, Hortensie, Abbruch, Pausensperre, Sitzhaltung, Laden und Rückstellung bei 120 %");  // ↳ Nachweis erst nach beiden geprüften Rückstellungen.
    }  // ↳ Ende der Bedienprobe zur Stuhllage.
    IEnumerable<int> ChairChecks(){  // ↳ Verbindet Farbauswahl, Übertragung, Abbruch und Laden.
        phase="Stühle";var saved=Desk;Desk=new(){HudSize=100,Size=113,Text=120,Still=true,Contrast=true,CompactNav=true,ColourAssist=true};  // ↳ Nutzt die Vergrößerung der Hausprobe.
        try{  // ↳ Stellt die persönlichen Anzeigeeinstellungen auch nach einem Fehler wieder her.
            var v=Valley.Create(263);v.F.Money=500;int id=v.F.Next;  // ↳ Beginnt mit einem Hof ohne individuelle Möbel.
            Must(v.Build("terrace",new(3,-4),1).Ok&&v.Build("path",new(0,0)).Ok&&v.Build("path",new(1,0)).Ok&&v.Build("terrace",new(-7,6)).Ok,"Zwei gleiche Sitzgruppen");  // ↳ Der Abstand von drei Kennungen nutzt dasselbe Ausgangsmodell.
            LoadWorld(ValleyStore.Decode(ValleyStore.Encode(v)));Open("");Paused=true;yield return 0;yield return 0;  // ↳ Lädt einen bisherigen Hof ohne Stuhlfarben.
            Site Seat()=>V.By(id)!;var cash=V.F.Money;var original=World.ChairMesh(id);var issues=Ui.FaceIssues.ToHashSet();int targets=0;  // ↳ Sichert Kasse, Geometrie und bestehende Hinweise.
            var nodes=World.RefreshModels(V);Must(World.ChairMesh(id+3)==original,"Gemeinsames Ausgangsmodell");  // ↳ Macht fehlerhafte Farbänderungen am dritten und vierten Stuhl sichtbar.
            foreach(int piece in new[]{1,2,0}){  // ↳ Wählt beide Stühle und den Schirm ohne vorherige Teilvorgabe in der Spielwelt.
                Open("");World.Focus(WorldView.Locate(Seat()),9);World.Yaw=-Mathf.DegToRad(Seat().Degrees);World.Pitch=.75f;  // ↳ Hält die gedrehte Sitzgruppe mittig im freien Bild.
                World.Camera(V,0,true);yield return 0;yield return 0;var point=World.PiecePoint(Seat(),piece);  // ↳ Projiziert den tatsächlichen Sitz oder Mast in der fertigen Ansicht.
                Must(GetViewport().GetVisibleRect().HasPoint(point)&&!Ui.Covered(point),"Freier Zielpunkt am Terrassenstück "+piece);  // ↳ Kein Stellvertreter im Menü darf den Klick empfangen.
                BrushEvent(point,true);yield return 0;BrushEvent(point,false);yield return 0;yield return 0;  // ↳ Drückt die linke Maustaste und lässt sie auf dem jeweiligen Stück los.
                Must(Panel=="info"&&Selected==id&&TerracePart==piece&&Ui.HasAction("Kennzeichen"),"Einzelkarte am Weltpunkt "+piece);  // ↳ Der Zielort muss das konkrete Stück desselben Tischs bestimmen.
                if(piece==1){yield return 0;yield return 0;Shot("stuhlkarte");}  // ↳ Hält die erste Stuhlkarte nach zwei vollständig gezeichneten Bildern fest.
                Must(Ui.HasAction("Schirm gestalten")==(piece==0)&&Ui.HasAction("Stuhl gestalten")==(piece!=0)&&Ui.HasAction("Stuhl stellen")==(piece!=0),"Nur passende Aktionen am Stück");  // ↳ Auf dem Schirm gibt es keinen Stellauftrag für den Sitz.
                targets+=Ui.AuditFaces();Hit("Zur Terrasse");yield return 0;  // ↳ Wechselt über die sichtbare Taste zur gesamten Sitzgruppe.
                Must(Selected==id&&TerracePart==-1&&!Ui.HasAction("Stühle gestalten")&&!Ui.HasAction("Stuhl stellen")&&!Ui.HasAction("Stuhl gestalten")&&!Ui.HasAction("Schirm gestalten"),"Terrasse ohne Sammelschalter");  // ↳ Die Gesamtkarte erhält keinen heimlichen ersten Stuhl.
            }  // ↳ Alle drei Teile wurden über tatsächliche Mausereignisse ausgewählt.
            Must(V.F.Money==cash&&!V.Busy&&Seat().Chairs==null,"Auswahl ohne Auftrag");  // ↳ Reines Ansehen darf weder Geld verbrauchen noch die Figur fortschicken.
            GD.Print("OK EINZELSTÜCK 3D · beide Stühle und Schirm per Weltklick, eigene Karten und Rückweg zur Terrasse bei 120 %");  // ↳ Gibt den Beleg nach den drei Rückwegen aus.
            void Visible(int n){  // ↳ Prüft die tatsächlich von der Kamera wiedergegebene Sitzmitte.
                World.Camera(V,0,true);var p=World.OnGround(WorldView.ChairCentre(Seat(),n))+Vector3.Up*.52f;  // ↳ Bezieht Gelände und Terrassendrehung ein.
                Must(World.Eye.Position.Y-p.Y<1.28f,"Blick unter dem Schirm · Stuhl "+n);  // ↳ Eine Projektion auf freie Bildpunkte allein erkennt einen verdeckenden Schirm nicht.
                var pixel=World.Eye.UnprojectPosition(p);Must(GetViewport().GetVisibleRect().HasPoint(pixel)&&!Ui.Covered(pixel),"Stuhl verdeckt · "+n+" · "+pixel);  // ↳ Auch ein vergrößertes Fenster lässt die Fläche frei.
            }  // ↳ Beendet die Sichtprobe.
            InspectPiece(id,1,false);yield return 0;Hit("Stuhl gestalten");yield return 0;Hit("Lasur mischen");yield return 0;  // ↳ Öffnet die Farbwahl am zuvor bestimmten Stuhl.
            Ui.Widget<HSlider>("lasur.rot").Value=52;Ui.Widget<SpinBox>("lasur.gruen.number").Value=109;Ui.Widget<HSlider>("lasur.blau").Value=170;  // ↳ Nutzt dieselbe freie Mischung wie an der Hauswand.
            yield return 0;yield return 0;Visible(1);CheckChairMesh(original,World.ChairMesh(id),1,true);targets+=Ui.AuditFaces();  // ↳ Prüft die erste Sitzfläche und alle bedienbaren Ziele.
            yield return 0;yield return 0;Shot("stuhl-sitz");Hit("Lasur aufnehmen");yield return 0;Hit("Stuhl Gestell");yield return 0;  // ↳ Die Pipette enthält ausschließlich die Holzfarbe.
            Must(!Ui.HasAction("Lasur übertragen")&&World.ChairMesh(id)==original,"Keine Sitzlasur auf Metall");  // ↳ Der Teilwechsel verwirft den ersten Entwurf.
            InspectPiece(id,2,false);yield return 0;Hit("Stuhl gestalten");yield return 0;Hit("Stuhl Sitzfläche");yield return 0;Hit("Lasur übertragen");yield return 0;yield return 0;  // ↳ Die Pipette muss die passende Sitzfarbe auf die zweite Karte übertragen.
            Visible(2);CheckChairMesh(original,World.ChairMesh(id),2,true);  // ↳ Der erste Sitz und die Gestelle bleiben im Original.
            Must(Seat().Chairs==null&&V.F.Money==cash&&World.ChairMesh(id+3)==original&&World.RefreshModels(V)[id]==nodes[id],"Entwurf ohne Buchung und ohne Knotenwechsel");  // ↳ Auch die benachbarte Terrasse bleibt unverändert.
            KeyPress(Key.F1);yield return 0;Must(Ui.Explaining&&Ui.GuideTopic=="stuhl","Stuhlhilfe");KeyPress(Key.Escape);yield return 0;  // ↳ Die Hilfe bezieht sich auf das gewählte Teil.
            Hit("Lasur abbrechen");yield return 0;Must(Seat().Chairs==null&&V.F.Money==cash&&World.ChairMesh(id)==original,"Abbruch des übertragenen Entwurfs");  // ↳ Verwirft beide vorläufigen Sitzfarben.
            InspectPiece(id,1,false);yield return 0;Hit("Stuhl gestalten");yield return 0;Must(!Ui.HasAction("Lasur übertragen"),"Pipette nach Abbruch leer");  // ↳ Öffnet die Farbwahl am zuvor bestimmten Stuhl.
            Must(Ui.HasAction("Lasur zuletzt"),"Verlauf auch vor der ersten Zahlung erreichbar");  // ↳ Öffnet die Erklärung für eine noch leere Farbliste.
            Must(!Ui.HasAction("Schirm")&&!Ui.HasAction("Schirm gestalten")&&!Ui.HasAction("Stuhl 2"),"Keine fremden Stücke in der Sitzgestaltung");  // ↳ Der Schirm ist ausschließlich über seine eigene Karte erreichbar.
            Hit("Lasur zuletzt");yield return 0;targets+=Ui.AuditFaces();  // ↳ Prüft die noch leere Auswahl mit großer Schrift.
            Must(!Ui.HasAction("Farbton #346DAA"),"Abgebrochene Mischung fehlt im Verlauf");  // ↳ Das Übertragen allein zählt nicht als Zahlung.
            Hit("Lasur Farbfelder");yield return 0;  // ↳ Der normale Weg zu den festen Farben bleibt offen.
            Hit("Lasur Fjord");yield return 0;Hit("Stuhl beauftragen");yield return 0;yield return 0;  // ↳ Bezahlt nur die Sitzfläche von Stuhl eins.
            var paid=World.ChairMesh(id);CheckChairMesh(original,paid,1,true);var after=World.RefreshModels(V);  // ↳ Vergleicht die reale Instanz nach dem Auftrag.
            Must(after[id]!=nodes[id]&&after[id+3]==nodes[id+3]&&Seat().Chairs==new ChairFinish(SeatOne:0x3c7183)&&V.F.Money==cash-.73m,"Nur die ausgewählte Terrasse erneuert");  // ↳ Prüft den Modellwechsel mit dem neuen Zustandsvergleich.
            Hit("Stuhl gestalten");yield return 0;Hit("Lasur zuletzt");yield return 0;Hit("Farbton #3C7183");yield return 0;  // ↳ Öffnet die Farbwahl am zuvor bestimmten Stuhl.
            Must(!Ui.HasAction("Stuhl beauftragen")&&Paused,"Keine Doppelzahlung im Farbverlauf");  // ↳ Die Pause bleibt bestehen.
            Hit("Stuhl Gestell");yield return 0;Must(!Ui.HasAction("Farbton #3C7183"),"Keine Sitzfarben am Gestell");  // ↳ Metall hat eine getrennte Liste.
            InspectPiece(id,2,false);yield return 0;Hit("Stuhl gestalten");yield return 0;Hit("Stuhl Sitzfläche");yield return 0;Hit("Lasur zuletzt");yield return 0;Hit("Farbton #3C7183");yield return 0;yield return 0;  // ↳ Der bezahlte Sitzton steht auf der anderen Stuhlkarte bereit.
            CheckChairMesh(paid,World.ChairMesh(id),2,true);targets+=Ui.AuditFaces();  // ↳ Kontrolliert die geänderten Sitzlatten und die Trefferflächen.
            Hit("Lasur abbrechen");yield return 0;Must(V.F.Money==cash-.73m&&World.ChairMesh(id+3)==original&&Seat().Chairs==new ChairFinish(SeatOne:0x3c7183),"Sitzvorschau kostenlos verworfen");  // ↳ Der erste Sitz bleibt bezahlt, die zweite Terrasse unverändert.
            Open("");yield return 0;yield return 0;  // ↳ Startet in der vorherigen Übersicht ohne offene Möbelkarte.
            Vector2 SeatPixel(int n){  // ↳ Prüft den sichtbaren Punkt der Sitzlatten auch bei großer Schrift.
                var pixel=World.PiecePoint(Seat(),n);  // ↳ Projiziert die echte Lage am gedrehten Tisch.
                Must(GetViewport().GetVisibleRect().HasPoint(pixel)&&!Ui.Covered(pixel),"Sitzfläche für die Pipette nicht erreichbar · "+n+" · "+pixel);  // ↳ Kein verdeckter oder außerhalb liegender Testklick.
                return pixel;  // ↳ Gibt den Punkt an die normale Mausbedienung weiter.
            }  // ↳ Beendet die Sichtprüfung.
            IEnumerable<int> PickSeat(int n){  // ↳ Wählt das Möbel nur durch Drücken und Loslassen im Spielbild.
                var p=SeatPixel(n);BrushEvent(p,true);yield return 0;  // ↳ Beginnt die Auswahl im freien Bild.
                BrushEvent(p,false);yield return 0;yield return 0;  // ↳ Wartet auf die gezeichnete Einzelkarte.
                Must(Selected==id&&TerracePart==n&&Panel=="info"&&Ui.HasAction("Stuhl gestalten"),"Farbziel öffnet die eigene Karte");  // ↳ Eine allgemeine Terrassenkarte genügt nicht.
                foreach(var step in BrushClick("Stuhl gestalten"))yield return step;  // ↳ Öffnet das Farbfenster über seine sichtbare Taste.
            }  // ↳ Beendet den Einstieg in die Farbgestaltung.
            World.Camera(V,0,true);foreach(var step in PickSeat(1))yield return step;  // ↳ Klickt auf den bereits bezahlten Sitz.
            var restored=World.ChairMesh(id);CheckChairMesh(original,restored,1,true);  // ↳ Nach dem Abbruch zeigt das neu erzeugte Modell wieder nur die bereits bezahlte Sitzfarbe.
            Visible(1);var closeDistance=World.Distance;  // ↳ Hält die Nahansicht vor der Aufnahme fest.
            foreach(var step in BrushClick("Lasur aufnehmen"))yield return step;  // ↳ Nimmt die gespeicherte Sitzfarbe per Pipette auf.
            Must(World.Distance==closeDistance&&TerracePart==1,"Aufnahme allein behält Nähe und Auswahl");targets+=Ui.AuditFaces();  // ↳ Die Pipette erzwingt keinen Kamerasprung.
            foreach(var step in BrushClick("Pipettenziel"))yield return step;  // ↳ Öffnet die gemeinsame Ansicht ausdrücklich.
            World.Camera(V,0,true);yield return 0;SeatPixel(1);SeatPixel(2);  // ↳ Beide Sitze sind gleichzeitig anklickbar.
            Must(TerracePart==1&&World.Distance>closeDistance&&World.ChairMesh(id)==restored&&V.F.Money==cash-.73m,$"Zielansicht ohne Übertragung oder Kosten · Karte {TerracePart}, Abstand {World.Distance} ab {closeDistance}, Modell {World.ChairMesh(id)==restored}, Kasse {V.F.Money}");  // ↳ Erhält die Ausgangskarte bis zur Wahl.
            foreach(var step in BrushClick("Stuhl Sitzfläche"))yield return step;  // ↳ Kehrt auf Wunsch wieder zur Nahansicht zurück.
            Visible(1);Must(World.Distance==closeDistance,"Sitzfläche holt den Stuhl wieder heran");  // ↳ Beim erneuten Aufruf bleibt die Pipette gefüllt.
            foreach(var step in BrushClick("Pipettenziel"))yield return step;  // ↳ Holt den gegenüberliegenden Stuhl wieder ins Bild.
            World.Camera(V,0,true);yield return 0;foreach(var step in PickSeat(2))yield return step;  // ↳ Wählt den zweiten Sitz im Spielbild und öffnet die passende Gestaltung.
            Must(Ui.HasAction("Lasur übertragen")&&World.ChairMesh(id)==restored,"Farbe wartet auf ausdrückliche Übertragung");  // ↳ Der Klick übernimmt noch keine Farbe.
            foreach(var step in BrushClick("Lasur übertragen"))yield return step;yield return 0;  // ↳ Zeigt den übertragenen Ton vor der vorhandenen Zahlungsprüfung.
            CheckChairMesh(restored,World.ChairMesh(id),2,true);Hit("Stuhl beauftragen");yield return 0;yield return 0;  // ↳ Die zweite Freigabe betrifft nur Stuhl zwei.
            var pair=World.ChairMesh(id);Hit("Stuhl gestalten");yield return 0;Must(!Ui.HasAction("Stuhl beauftragen"),"Gleicher Ton bleibt gesperrt");  // ↳ Öffnet die Farbwahl am zuvor bestimmten Stuhl.
            Must(TerracePart==2,"Weiter am zweiten Stuhl");Hit("Stuhl Gestell");yield return 0;Hit("Lasur Kreide");yield return 0;yield return 0;  // ↳ Bleibt nach dem Auftrag beim selben Stuhl und wechselt nur das Material.
            Visible(2);targets+=Ui.AuditFaces();CheckChairMesh(pair,World.ChairMesh(id),2,false);yield return 0;yield return 0;Shot("stuhl-gestell");  // ↳ Prüft Sitz und Metall unabhängig.
            Hit("Stuhl beauftragen");yield return 0;yield return 0;Open("");  // ↳ Bezahlt den Lack getrennt von den beiden Lasuren.
            Must(V.BuildSite(Seat() with{At=new(5,-3),Dir=0,Skew=22},id).Ok,"Terrasse schräg versetzen");  // ↳ Beide Plätze folgen der Drehung.
            LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));Paused=true;yield return 0;yield return 0;  // ↳ Öffnet den tatsächlich bezahlten Stand erneut.
            Must(Seat().Degrees==22&&Seat().Chairs==new ChairFinish(SeatOne:0x3c7183,SeatTwo:0x3c7183,FrameTwo:0xe6dac4)&&V.F.Money==cash-2.17m&&World.ChairMesh(id+3)==original,"Drei Aufträge und unangetastete Nachbarn nach Laden");  // ↳ Der dritte und vierte Stuhl blieben unverändert.
            CheckChairMesh(pair,World.ChairMesh(id),2,false);InspectPiece(id,1,false);yield return 0;Hit("Stuhl gestalten");yield return 0;Visible(1);  // ↳ Öffnet die Farbwahl am zuvor bestimmten Stuhl.
            Hit("Lasur Honig");yield return 0;KeyPress(Key.Escape);yield return 0;CheckChairMesh(pair,World.ChairMesh(id),2,false);  // ↳ Esc verwirft auch nach Laden ausschließlich den Entwurf.
            foreach(string tone in new[]{"Honig","Salbei","Fjord","Kreide","Honig","Nuss"}){  // ↳ Vier Plätze mit Wiederholung und einer fünften Farbe belegen.
                Hit("Stuhl gestalten");yield return 0;Hit("Lasur "+tone);yield return 0;Hit("Stuhl beauftragen");yield return 0;yield return 0;  // ↳ Öffnet die Farbwahl am zuvor bestimmten Stuhl.
            }  // ↳ Salbei ist nun die älteste verdrängte Farbe.
            Hit("Stuhl gestalten");yield return 0;Hit("Lasur zuletzt");yield return 0;targets+=Ui.AuditFaces();  // ↳ Öffnet die Farbwahl am zuvor bestimmten Stuhl.
            var colours=Ui.Faces.Where(face=>face.Id.StartsWith("Farbton #")).Select(face=>face.Id);  // ↳ Liest die tatsächliche Reihenfolge der Schaltflächen.
            Must(colours.SequenceEqual(new[]{"Farbton #684736","Farbton #C48639","Farbton #E6DAC4","Farbton #3C7183"}),"Vier jüngste verschiedene Sitzfarben · "+string.Join(", ",colours));  // ↳ Die Wiederholung zählt einmal, der älteste Ton entfällt.
            InspectPiece(id,2,false);yield return 0;Hit("Stuhl gestalten");yield return 0;Hit("Lasur zuletzt");yield return 0;Hit("Farbton #C48639");yield return 0;Hit("Stuhl beauftragen");yield return 0;yield return 0;  // ↳ Geht über die zweite Karte zum gemeinsamen Sitzverlauf.
            Must(Seat().Chairs==new ChairFinish(SeatOne:0x684736,SeatTwo:0xc48639,FrameTwo:0xe6dac4)&&V.F.Money==cash-2.17m-7*.73m&&Paused,"Einzelpreis und Ziel beim Wiederverwenden");  // ↳ Gleicher Preis und unverändertes Gestell.
            Inspect(V.Home.Id,false);yield return 0;Hit("Haus gestalten");yield return 0;Hit("Lasur zuletzt");yield return 0;  // ↳ Wechselt vom Sitz zur eigenen Holzfassade.
            Must(!Ui.HasAction("Farbton #C48639")&&V.S.Finish==null,"Keine Sitzfarben im Wandverlauf");  // ↳ Auch Holz und Holz bleiben getrennt.
            Hit("Lasur abbrechen");yield return 0;  // ↳ Gibt die Ansicht an den Inspektor zurück.
            GD.Print("OK FARBVERLAUF STUHL · vier Töne, Reihenfolge, Wiederwahl, Materialgrenze, Pause und Einzelpreis");  // ↳ Meldet die abgeschlossene Bedienprobe.
            foreach(int frame in ParasolChecks(id))yield return frame;  // ↳ Prüft den Schirm auf dem bereits gedrehten und gestrichenen Terrassentisch.
            foreach(int frame in PauseChairChecks(id))yield return frame;  // ↳ Nutzt die fertig gestaltete und erneut geladene Terrasse.
            foreach(int frame in ClothChecks(id))yield return frame;  // ↳ Prüft beide Stofffarben auf der bereits bezahlten und neu geladenen Terrasse.
            foreach(int frame in SiteMarkChecks(id))yield return frame;  // ↳ Prüft die einzelnen Kennzeichen nach der Schirmgestaltung.
            foreach(int frame in ChairMoveChecks(id))yield return frame;  // ↳ Die Hofkennzeichen bleiben als Ausgangslage für die Stühle erhalten.
            var found=Ui.FaceIssues.Except(issues).ToArray();Must(found.Length==0,string.Join(" / ",found));  // ↳ Untersucht Beschriftungen und Bedienflächen.
            GD.Print($"OK STUHLFARBEN 3D · {GetWindow().Size} · {targets} Ziele · zwei Tische, getrennte Teile, Pipette, Abbruch, 2,17 €, Modellwechsel und 22° nach Laden");  // ↳ Kennzeichnet den erfolgreich geprüften Ablauf.
        }finally{Desk=saved;Paused=false;}  // ↳ Gibt die Anzeige und die Simulation an den nächsten Lauf zurück.
    }  // ↳ Schließt die Stuhlprobe ab.
}  // ↳ Beendet die Erweiterung des Weltprüflaufs.
