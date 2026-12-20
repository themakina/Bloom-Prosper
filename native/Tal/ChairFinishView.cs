using Bloom;  // ↳ Zeigt die vorhandene Kasse in Euro an.
using Godot;  // ↳ Nutzt das reale Terrassenmodell für die Vorschau.
using System.Globalization;  // ↳ Zeigt die Fläche mit deutschem Dezimalkomma.
namespace Tal;  // ↳ Erweitert das vorhandene Gestaltungswerkzeug.

public static partial class Architecture{  // ↳ Erstellt nur für eine individuell gestaltete Terrasse ein separates Modell.
    internal static ArrayMesh PaintedChair(ChairFinish finish,int number){  // ↳ Baut nur das einzeln aufgestellte Möbel mit seinen bezahlten oder probeweisen Farben.
        var builder=new Builder();builder.GardenSeat(finish,number);return builder.Finish();  // ↳ Speichert keine frei gemischten Töne dauerhaft im Modellkatalog.
    }  // ↳ Die vier Aufstandspunkte bleiben unabhängig von der Lasur gleich.
    internal static ArrayMesh PaintedPiece(ChairFinish finish,int number,int table,int season=0){  // ↳ Erst die Herkunft bestimmt die ursprüngliche Stofffarbe.
        if(number is 1 or 2)return PaintedChair(finish,number);  // ↳ Die freistehenden Stühle behalten ihre jeweiligen Holz- und Metallfarben.
        var builder=new Builder();  // ↳ Jedes bewegte Teil erhält nur sein eigenes Modell.
        if(number==ChairFinish.Table)builder.GardenTable(finish);  // ↳ Der Tisch nimmt seine Farbe mit.
        else if(number==ChairFinish.Parasol)builder.GardenParasol(finish,table);  // ↳ Unabhängiger Schirm mit Fuß.
        else builder.GardenPot(finish,number,table,season);  // ↳ Bepflanzung nach Jahreszeit.
        return builder.Finish();  // ↳ Mast, Stoff und Ständer bilden zusammen genau ein drehbares Objekt.
    }  // ↳ Die angepassten Modelle bleiben am jeweiligen Standort.
    internal static ArrayMesh PaintedTerrace(int variant,ChairFinish colours){  // ↳ Die zwölf saisonalen Ausgangsmodelle bleiben unberührt.
        if(colours==ChairFinish.Original)return cache[("terrace",variant)];  // ↳ Nach Abbruch kann die gemeinsame Geometrie wiederverwendet werden.
        var builder=new Builder();builder.Terrace(variant,colours);return builder.Finish();  // ↳ Färbt ausschließlich die vorgesehenen Bauteile im bestehenden Modell.
    }  // ↳ Kein Farbentwurf verbleibt im gemeinsamen Modellspeicher.
}  // ↳ Schließt den Modellbau ab.

public partial class WorldView{  // ↳ Richtet die Ansicht auf den ausgewählten Stuhl.
    (Site Before,ChairFinish Preview)? chairPreview;  // ↳ Position und Farbe nutzen dieselbe vorübergehende Darstellung am eigenen Tisch.
    internal Mesh ChairMesh(int id)=>((MeshInstance3D)view[id].model).Mesh;  // ↳ Erlaubt den Vergleich mit dem tatsächlich sichtbaren Tisch.
    internal Transform3D ChairFloor(Site site){  // ↳ Ausgangspunkt ist die Tischmitte auf dem Pflaster der tatsächlich gezeichneten Terrasse.
        var deck=view[site.Id].model.GlobalTransform;  // ↳ Höhe, Drehung und freie Lage kommen direkt vom sichtbaren Modell.
        return new(deck.Basis,deck*Architecture.TerraceTable);  // ↳ Dieselben örtlichen Achsen wie beim Aufbau beider Stühle verwenden.
    }  // ↳ Ende der Bezugsfläche.
    MeshInstance3D? VaseNode(Site table){  // ↳ Den Knoten auf der Terrasse oder am frei gedrehten Tisch suchen.
        var place=valley.FurnitureLocation(table,ChairFinish.Table);  // ↳ Erst die aktuelle Verbindung auflösen.
        return view.TryGetValue(place.Id,out var drawn)?drawn.model.GetNodeOrNull<MeshInstance3D>("Vase"):null;  // ↳ Während des Modellwechsels keine fremde Vase verwenden.
    }  // ↳ Ende der Knotensuche.
    TriangleMesh? cupPick;  // ↳ Nur das zuletzt angeklickte Tischmodell behält einen Suchbaum.
    ulong cupSource;  // ↳ Das Modellnetz wechselt beim Umstellen einer Tasse, beim Falten und nach jeder neuen Vorschau.
    void ReleaseCupPick(){  // ↳ Das Treffernetz gehört wie die übrigen Auswahlflächen zur Hofansicht.
        cupPick?.Dispose();cupPick=null;cupSource=0;  // ↳ Beim Modellwechsel keine alten Dreiecke weiterverwenden.
        TreeExiting-=ReleaseCupPick;  // ↳ Auch nach mehreren Wechseln nur einmal beim Verlassen aufräumen.
    }  // ↳ Ende der Freigabe.
    bool CupSurface(Mesh mesh,Vector3 pivot,bool open){  // ↳ Becher, Henkel und Untertassen genau aus dem angezeigten Modell übernehmen.
        if(cupPick!=null&&cupSource==mesh.GetInstanceId())return true;  // ↳ Neue Kamerawinkel und Ortswechsel ändern die örtlichen Dreiecke nicht.
        if(cupPick!=null)ReleaseCupPick();  // ↳ Der vorherige Tisch wird nicht mehr für die Auswahl benötigt.
        var faces=mesh.GetFaces();int count=0;  // ↳ Nur beim ersten passenden Klick, niemals beim Zeichnen, auf die Geometrie zugreifen.
        float top=pivot.Y+Architecture.TableTop,roof=pivot.Y+Site.CanopyHem(.5f)-.10f;  // ↳ Die Tischfläche liegt auf der Terrasse um die Pflasterhöhe höher.
        for(int i=0;i<faces.Length;i+=3){  // ↳ Immer ganze Dreiecke behalten, damit der Henkel seine Öffnung behält.
            var a=faces[i];var b=faces[i+1];var c=faces[i+2];  // ↳ Die Flächen der Untertassen sind auch am schmalen Außenrand wählbar.
            if(pivot!=Vector3.Zero&&a.Y<top&&b.Y<top&&c.Y<top)continue;  // ↳ Am freien Gartentisch gehört auch der Fuß zur Auswahl, auf der Terrasse entfällt das Pflaster.
            if(open&&a.Y>roof&&b.Y>roof&&c.Y>roof)continue;  // ↳ Wie bei der Sitzwahl darf das aufgespannte Dach den Zugriff von oben nicht abfangen.
            faces[count++]=a-pivot;faces[count++]=b-pivot;faces[count++]=c-pivot;  // ↳ Mast, Platte und gefalteter Schirm bleiben als tatsächliche Hindernisse im Netz.
        }  // ↳ Die freien und die gebundenen Tische verwenden ab hier denselben Bezugspunkt.
        if(count==0)return false;  // ↳ Ohne sichtbare Oberfläche gibt es kein auswählbares Gedeck.
        Array.Resize(ref faces,count);var tree=new TriangleMesh();  // ↳ Nur die relevanten Flächen in den Suchbaum übernehmen.
        if(!tree.CreateFromFaces(faces)){tree.Dispose();return false;}  // ↳ Ein fehlgeschlagener Aufbau erzeugt keinen Ersatztreffer.
        cupSource=mesh.GetInstanceId();cupPick=tree;TreeExiting+=ReleaseCupPick;return true;  // ↳ Die Hofansicht gibt den Suchbaum spätestens beim Verlassen frei.
    }  // ↳ Ende des einmaligen Aufbaus.
    internal bool? CupAt(Site table,Vector2 cursor)=>CupAt(table,cursor,out _);  // ↳ Die Karte braucht nur die getroffene Tasse.
    internal bool? CupAt(Site table,Vector2 cursor,out Vector3 contact){  // ↳ Der örtliche Berührpunkt unterscheidet einen Henkel von der Untertasse dahinter.
        contact=default;  // ↳ Bei einem Fehlklick kein altes Ziel ausgeben.
        if(!cursor.IsFinite()||table is not {Kind:"terrace",Owner:0}||!ReferenceEquals(valley.By(table.Id),table))return null;  // ↳ Keine fremde oder veraltete Gruppe öffnen.
        var place=valley.FurnitureLocation(table,ChairFinish.Table);  // ↳ Dem Gartentisch auch nach dem Versetzen folgen.
        if(table.ChairColours.InStore(ChairFinish.Table)||!view.TryGetValue(place.Id,out var item)||item.model is not MeshInstance3D model||!model.IsVisibleInTree())return null;  // ↳ Nur tatsächlich aufgestellte Tische zulassen.
        var pivot=place==table?Architecture.TerraceTable:Vector3.Zero;  // ↳ Die freie Tischplatte ist bereits um den Modellursprung zentriert.
        var local=model.GlobalTransform.AffineInverse();var origin=local*Eye.ProjectRayOrigin(cursor)-pivot;var ray=local.Basis*Eye.ProjectRayNormal(cursor);  // ↳ Neigung der Kamera und freie Tischdrehung aus der Szene verwenden.
        float distance=float.PositiveInfinity;  // ↳ Ein schneller Vorentscheid spart die Netzabfrage bei Klicks auf entfernte Teile.
        if(origin.Y<=Architecture.TableTop||!HitVolume(new Aabb(new(-.46f,Architecture.TableTop,-.46f),new(.92f,.09f,.92f)),origin,ray,ref distance))return null;  // ↳ 375 mm bis zur Tassenmitte und höchstens 83 mm bis zum Tellerrand.
        var layout=chairPreview is {} preview&&ReferenceEquals(preview.Before,table)?preview.Preview:table.ChairColours;  // ↳ Das gezeichnete Gedeck bestimmt die Auswahl.
        if(!CupSurface(model.Mesh,pivot,place==table&&layout.OnDeck(ChairFinish.Parasol)&&!layout.Folded))return null;  // ↳ Auch das zusammengeklappte Dach verdeckt dahinter liegendes Geschirr.
        distance=float.PositiveInfinity;  // ↳ Die Umgrenzung ist noch kein Treffer auf der Oberfläche.
        if(!FirstFace(cupPick!,origin,ray,ref distance,out var p))return null;  // ↳ Aus der ersten sichtbaren Fläche ergibt sich das Gedeck.
        float height=p.Y-Architecture.TableTop;  // ↳ Beide Tassen stehen genau auf der Tischplatte.
        if(height<=.00001f||height>.0841f)return null;  // ↳ Weder die Platte noch ein Möbelstück vor der Tasse öffnen die Karte.
        float Range(CupSpot cup)=>new Vector2(p.X-cup.Xmm*.001f,p.Z-cup.Zmm*.001f).LengthSquared();  // ↳ Die Untertassen überlappen sich auch nach einem Seitenwechsel nicht.
        float cream=Range(layout.Cup(false)),teal=Range(layout.Cup(true));  // ↳ Der Abstand am echten Treffer unterscheidet die Tassen unabhängig vom Blickwinkel.
        if(Math.Min(cream,teal)>.08301f*.08301f)return null;  // ↳ Der Mastring und das übrige Tischholz liegen außerhalb der Untertassen.
        contact=p;return teal<cream;  // ↳ Der vorhandene Bedienweg öffnet die richtige Einzelkarte.
    }  // ↳ Ende der direkten Gedeckwahl.
    static bool FirstFace(TriangleMesh mesh,Vector3 origin,Vector3 ray,ref float nearest,out Vector3 point){  // ↳ Tasse, Tisch und Vase verwenden denselben Abstand entlang des Blickstrahls.
        using var hit=mesh.IntersectRay(origin,ray);point=default;  // ↳ Ein Loch zwischen zwei Flächen ist kein Griff.
        if(hit.Count==0)return false;  // ↳ Der Blick fällt durch das Modell hindurch.
        point=hit["position"].AsVector3();float distance=origin.DistanceTo(point);  // ↳ Die Möbel sind in Metern modelliert und werden nur gedreht und verschoben.
        if(distance>=nearest)return false;  // ↳ Ein näherer Gegenstand behält den Vorrang.
        nearest=distance;return true;  // ↳ Nur ein echter Oberflächentreffer verkürzt den verbleibenden Suchweg.
    }  // ↳ Ende des gemeinsamen Entfernungsvergleichs.
    TriangleMesh? vasePick;  // ↳ Ein Strauß am Hof benötigt höchstens ein zusätzliches Treffernetz.
    ulong vaseSource;  // ↳ Das Vasenmodell wechselt mit der Blumenart oder der Anzahl der Stiele.
    void ReleaseVasePick(){  // ↳ Die Lebensdauer endet beim Wechsel der Vase oder der Hofansicht.
        vasePick?.Dispose();vasePick=null;vaseSource=0;TreeExiting-=ReleaseVasePick;  // ↳ Den Suchbaum einschließlich seiner Abmeldung nur einmal freigeben.
    }  // ↳ Ende der Freigabe.
    bool VaseHit(MeshInstance3D node,Vector3 origin,Vector3 ray,ref float nearest){  // ↳ Die Vase ist ein eigenes Kind und kann über den Umriss des Tisches hinausragen.
        if(!node.IsVisibleInTree())return false;  // ↳ Nur gezeichnete Vasen sind erreichbar.
        var local=node.GlobalTransform.AffineInverse();var start=local*origin;var direction=local.Basis*ray;  // ↳ Die Drehung des Tisches und der Vase gelten gemeinsam.
        float limit=nearest;  // ↳ Die schnelle Vorprüfung darf keine Lücke neben dem Hals verdecken.
        if(!HitVolume(node.GetAabb(),start,direction,ref limit))return false;  // ↳ Ohne Nähe zum Strauß bleibt das Netz unberührt.
        if(vasePick==null||vaseSource!=node.Mesh.GetInstanceId()){  // ↳ Wiederholte Klicks benötigen keine neuen Dreiecke.
            if(vasePick!=null)ReleaseVasePick();  // ↳ Alte Formen nicht auf den nächsten Strauß übertragen.
            var faces=node.Mesh.GetFaces();int count=0;  // ↳ Die wirkliche Verjüngung am Hals und die Öffnung bleiben erhalten.
            for(int i=0;i<faces.Length;i+=3){  // ↳ Wie bisher dient nur die Keramik bis zum Rand als Griff.
                if(Math.Max(faces[i].Y,Math.Max(faces[i+1].Y,faces[i+2].Y))>.1781f)continue;  // ↳ Blätter, Stiele und Blüten ragen über die Vase hinaus.
                faces[count++]=faces[i];faces[count++]=faces[i+1];faces[count++]=faces[i+2];  // ↳ Ganze Dreiecke ohne zusätzliche Deckflächen übernehmen.
            }  // ↳ Ende der Keramikauswahl.
            if(count==0)return false;  // ↳ Ohne Keramik keine künstliche Ersatzfläche erzeugen.
            Array.Resize(ref faces,count);var tree=new TriangleMesh();  // ↳ Die sichtbaren Dreiecke beschleunigen weitere Auswahlen.
            if(!tree.CreateFromFaces(faces)){tree.Dispose();return false;}  // ↳ Ein fehlerhaftes Netz löst keine Bedienung aus.
            vasePick=tree;vaseSource=node.Mesh.GetInstanceId();TreeExiting+=ReleaseVasePick;  // ↳ Nur den aktuellen Strauß aufbewahren.
        }  // ↳ Ende des einmaligen Netzaufbaus.
        return FirstFace(vasePick,start,direction,ref nearest,out _);  // ↳ Ein Blick neben dem Hals geht zum nächsten Ziel weiter.
    }  // ↳ Ende des Vasentreffers.
    internal bool HitVase(Site table,Vector2 cursor){  // ↳ Nur die erste tatsächlich sichtbare Keramikfläche öffnet die Vasenkarte.
        if(!cursor.IsFinite()||VaseNode(table) is not {} node||node.GetParent() is not MeshInstance3D model)return false;  // ↳ Ohne aufgestellten Tisch keine Vasenwahl.
        var origin=Eye.ProjectRayOrigin(cursor);var ray=Eye.ProjectRayNormal(cursor);float nearest=float.PositiveInfinity;  // ↳ Genau denselben Strahl wie bei der Weltwahl verwenden.
        if(!VaseHit(node,origin,ray,ref nearest))return false;  // ↳ Der Hintergrund bleibt durch freie Zwischenräume erreichbar.
        var layout=chairPreview is {} preview&&ReferenceEquals(preview.Before,table)?preview.Preview:table.ChairColours;  // ↳ Auch ein verschobenes Gedeck kann die Vase verdecken.
        bool deck=layout.OnDeck(ChairFinish.Table);var pivot=deck?Architecture.TerraceTable:Vector3.Zero;  // ↳ Der freie Tisch hat seinen eigenen lokalen Ursprung.
        var local=model.GlobalTransform.AffineInverse();  // ↳ Die Sichtlinie im Bezugssystem der Tischplatte prüfen.
        return CupSurface(model.Mesh,pivot,deck&&layout.OnDeck(ChairFinish.Parasol)&&!layout.Folded)&&  // ↳ Eine davorstehende Tasse oder der Mast bleibt bedienbar.
            !FirstFace(cupPick!,local*origin-pivot,local.Basis*ray,ref nearest,out _);  // ↳ Nur bei freier Sicht trifft der Klick die Vase.
    }  // ↳ Ende der Weltwahl.
    internal void ShowVase(Site table,VaseSpot spot){  // ↳ Das bestehende Netz im Entwurf nur bewegen.
        if(VaseNode(table) is {} node)Architecture.SetVase(node,table.ChairColours.OnDeck(ChairFinish.Table),spot);  // ↳ Kein zweiter Strauß in der Szene.
    }  // ↳ Ende der direkten Vorschau.
    internal Vector2? VasePoint(Site table,Vector2 cursor){  // ↳ Den Mausstrahl auf der wirklichen Tischhöhe auswerten.
        var place=valley.FurnitureLocation(table,ChairFinish.Table);  // ↳ Nicht die Terrasse anstelle des ausgelagerten Tisches verwenden.
        if(!cursor.IsFinite()||!view.TryGetValue(place.Id,out var drawn))return null;  // ↳ Veraltete Ansichten nicht verwenden.
        var frame=place==table?ChairFloor(table):drawn.model.GlobalTransform;  // ↳ Der Gartenstandort hat seinen eigenen Drehwinkel.
        var local=frame.AffineInverse();var origin=local*Eye.ProjectRayOrigin(cursor);var ray=local.Basis*Eye.ProjectRayNormal(cursor);  // ↳ Kamerarichtung und Abstand herausrechnen.
        if(ray.Y>=-.0001f||origin.Y<=Architecture.TableTop)return null;  // ↳ Keine Projektion von unten.
        var p=origin+ray*((Architecture.TableTop-origin.Y)/ray.Y);  // ↳ Der Vasenfuß steht auf der Oberseite der Leisten.
        return Math.Abs(p.X)<=.4105f&&Math.Abs(p.Z)<=.4105f?new Vector2(p.X,p.Z):null;  // ↳ Keine Umleitung auf einen zufälligen Randpunkt.
    }  // ↳ Ende der Projektion auf den Tisch.
    internal Vector2? ChairPoint(Site site,Vector2 cursor){  // ↳ Der Bildschirmstrahl trifft die waagerechte Pflasterebene, unabhängig von der Höhe der Stuhllehne.
        if(!cursor.IsFinite()||!view.ContainsKey(site.Id)||!ReferenceEquals(valley.By(site.Id),site))return null;  // ↳ Kein Zugriff auf einen entfernten oder bereits versetzten Tisch.
        var local=ChairFloor(site).AffineInverse();  // ↳ Von Weltmetern in die gedrehten Tischkoordinaten wechseln.
        var start=local*Eye.ProjectRayOrigin(cursor);var ray=local.Basis*Eye.ProjectRayNormal(cursor);  // ↳ Punkte enthalten die Verschiebung, Richtungen nur die Drehung.
        if(!start.IsFinite()||!ray.IsFinite()||ray.Y>=-.0001f||start.Y<=0)return null;  // ↳ Bei einem Blick entlang oder unter der Ebene entsteht kein gültiger Bodenpunkt.
        var point=start-ray*(start.Y/ray.Y);  // ↳ Die Höhe null liegt hier auf den Pflastersteinen, nicht auf dem Gelände darunter.
        var offset=new Vector2(point.X,point.Z);var deck=offset+new Vector2(Architecture.TerraceTable.X,Architecture.TerraceTable.Z);  // ↳ Der Rand bezieht sich auf die Terrassenmitte, die Stuhlwerte auf den Tisch.
        var half=Architecture.TerraceSpan*.5f;  // ↳ Dieselben Außenmaße auch für frei gedrehte Standorte nutzen.
        return Math.Abs(deck.X)<=half.X&&Math.Abs(deck.Y)<=half.Y?offset:null;  // ↳ Außerhalb der Fläche nie an einen vermeintlich passenden Rand springen.
    }  // ↳ Ende der Punktbestimmung.
    internal static Vector3 PieceCentre(Site site,int number){  // ↳ Berechnet den Mittelpunkt aus den echten Modellmaßen.
        if(ChairFinish.Linked(site.Kind))return Locate(site);  // ↳ Freistehende Möbel stehen unmittelbar über ihrem eigenen Bodenpunkt.
        if(number is not (1 or 2))return Locate(site)+Architecture.PieceOrigin(number).Rotated(Vector3.Up,-Mathf.DegToRad(site.Degrees));  // ↳ Am Tisch liegt der Mast in der versetzten Öffnung des Pflasters.
        var chair=Architecture.ChairOffset(site.ChairColours,number);  // ↳ Der Mittelpunkt folgt auch nach einer Drehung dem tatsächlich gestellten Stuhl.
        var offset=Architecture.TerraceTable+new Vector3(chair.X,0,chair.Y);  // ↳ Die Drehung betrifft auch die versetzte Tischmitte.
        return Locate(site)+offset.Rotated(Vector3.Up,-Mathf.DegToRad(site.Degrees));  // ↳ Auch freie Drehwinkel behalten die Platznummer.
    }  // ↳ Liefert eine Position in der Spielwelt.
    internal void FaceChair(Site site,int number,ChairPart part,bool panelRight,bool placing=false){  // ↳ Die Lagewahl behält einen stabilen Blick auf die jeweilige Tischseite.
        beforeStain??=(Target,Distance,Pitch,Yaw,tracked,facadeHeight,closeBed,beforeWork);  // ↳ Alle Teilwechsel kehren zur selben Ausgangskamera zurück.
        if(number==ChairFinish.Parasol){  // ↳ Der Schirm steht mittig auf dem gedrehten Tisch.
            bool cloth=part==ChairPart.Stoff;  // ↳ Die Stoffbahnen sind über dem Tisch sichtbar, der Holzschaft darunter.
            var canopy=valley.FurnitureLocation(site,number);  // ↳ Für Mast und Stoff gilt derselbe aktuell bestätigte Schirmstandort.
            Yaw=-Mathf.DegToRad(canopy.Degrees);  // ↳ Folgt der eigenen Drehung des Stoffmusters auf der Wiese.
            var centre=PieceCentre(canopy,number);  // ↳ Belässt die frühere Nahansicht am Tisch, solange dort noch ein Schirm steht.
            if(site.ChairColours.Folded){  // ↳ Der schmale Stoff und der kurze sichtbare Mastabschnitt benötigen einen Blick von der Seite.
                var side=Vector3.Right.Rotated(Vector3.Up,Yaw)*(panelRight?1:-1)*(cloth?.34f:.16f);  // ↳ Hält die Falten neben dem geöffneten Farbfenster sichtbar.
                Focus(centre+side,cloth?2.72f:1.23f);  // ↳ Zeigt die ganze Stoffbahn oder holt den Schaft zwischen Tisch und Saum heran.
                facadeHeight=(canopy.Kind=="terrace"?Site.ParasolDeck:0)+(cloth?1.68f:.86f);  // ↳ Die Stoffmitte und die frei sichtbare Lasur folgen dem tatsächlichen Aufbauort.
                Pitch=cloth?.27f:.19f;return;  // ↳ Ein steiler Blick würde den Schaft hinter dem herabhängenden Volant verbergen.
            }  // ↳ Die offene Dachansicht behält ihren bisherigen Abstand.
            var shift=Vector3.Right.Rotated(Vector3.Up,Yaw)*(panelRight?1:-1)*(cloth?.63f:.18f);  // ↳ Hält das Ziel neben der Farbwahl frei.
            Focus(centre+shift,cloth?4.6f:1.26f);facadeHeight=cloth?2.16f:1.38f;Pitch=cloth?.85f:.22f;  // ↳ Zeigt oben das Stoffmuster und unten den Schaft ohne das Dach dazwischen.
            return;  // ↳ Vermeidet die Ausrichtung auf einen Stuhl.
        }  // ↳ Ende der Schirmansicht.
        if(number>=ChairFinish.Table){  // ↳ Nahansicht mit freier Sicht auf Platte, Fuß oder Keramik.
            var piece=valley.FurnitureLocation(site,number);Yaw=-Mathf.DegToRad(piece.Degrees);  // ↳ Kamera nach der Ausrichtung des gewählten Stücks.
            var shift=Vector3.Right.Rotated(Vector3.Up,Yaw)*(panelRight?.25f:-.25f);  // ↳ Die Seitenkarte verdeckt das Werkstück nicht.
            Focus(PieceCentre(piece,number)+shift,number==ChairFinish.Table?2.12f:1.55f);  // ↳ Für die Platte ist mehr Abstand nötig.
            facadeHeight=part==ChairPart.Platte?.72f:.29f;Pitch=part==ChairPart.Platte?.62f:.18f;return;  // ↳ Blick unter die Platte beim Lackieren.
        }  // ↳ Der Sitzplatz wird nur für die Stühle verwendet.
        if(!placing&&valley.FurnitureLocation(site,number) is {Kind:"chair"} seat){  // ↳ Öffnet die Gestaltungsansicht am tatsächlich aufgestellten Möbel.
            Yaw=-Mathf.DegToRad(seat.Degrees)+(panelRight?.26f:-.26f);  // ↳ Der Blick kommt von der offenen Seite des gedrehten Stuhls.
            var shift=Vector3.Right.Rotated(Vector3.Up,Yaw)*(panelRight?.25f:-.25f);  // ↳ Lässt am Rand Platz für die Farbauswahl.
            Focus(Locate(seat)+shift,1.72f);facadeHeight=.43f;Pitch=.68f;return;  // ↳ Die Sitzhöhe beginnt auf der Wiese am Boden.
        }  // ↳ Eine Stellprobe auf dem Pflaster bleibt dagegen auf den Tisch gerichtet.
        Yaw=(number==1?.3f:-.3f)-Mathf.DegToRad(site.Degrees);  // ↳ Zeigt die Sitzfläche vom Terrassenzugang aus.
        var offset=Vector3.Right.Rotated(Vector3.Up,Yaw)*(panelRight?.25f:-.25f);  // ↳ Hält das bearbeitete Stück neben dem Inspektor sichtbar.
        if(placing){  // ↳ Beim Ziehen der Regler verschiebt sich der Stuhl im Bild und nicht die ganze Kamera.
            var x=(ChairPose.MinX(number)+ChairPose.MaxX(number))/2000f;  // ↳ Die Mitte des erlaubten Bereichs lässt zu beiden Seiten Platz.
            var local=Architecture.TerraceTable+new Vector3(x,0,.075f);  // ↳ Die Sichtlinie bleibt auch am rechten Platz unter dem Schirm.
            Focus(Locate(site)+local.Rotated(Vector3.Up,-Mathf.DegToRad(site.Degrees))+offset,1.72f);  // ↳ Die Kamera nimmt die Drehung der ganzen Terrasse mit.
            facadeHeight=.48f;Pitch=.8f;return;  // ↳ Der etwas steilere Blick lässt das Pflaster neben dem Sitz erkennen.
        }  // ↳ Ende der Lageansicht.
        var point=PieceCentre(site,number);  // ↳ Beim Anstreichen bleibt der bestätigte Platz im Mittelpunkt.
        if((number==1?site.ChairColours.PlaceOne:site.ChairColours.PlaceTwo)!=null){  // ↳ Für einen vorgeschobenen Stuhl die Kamera innerhalb des Terrassenrands halten.
            var forward=Vector3.Back.Rotated(Vector3.Up,-Mathf.DegToRad(site.Degrees));  // ↳ Die Zugangsseite dreht sich mit dem ganzen Boden.
            point-=forward*Math.Max(0,Architecture.ChairOffset(site.ChairColours,number).Y-.13f);  // ↳ Begrenzt nur den Blickpunkt, nicht die tatsächliche Stuhlposition.
            Focus(point+offset,1.67f);facadeHeight=.48f;Pitch=.8f;return;  // ↳ Eine Außenkamera über dem Schirm würde den Stoff statt der Sitzfläche zeigen.
        }  // ↳ Die alten Plätze behalten ihren ursprünglichen Bildausschnitt.
        Focus(point+offset,1.72f);facadeHeight=.48f;Pitch=.72f;  // ↳ Zeigt wie bisher die Sitzlatten und das tragende Gestell.
    }  // ↳ Die Auswahl ändert nicht die Ausrichtung der Terrasse.
    int paintSource;  // ↳ Merkt für die freiwillige Zielansicht nur die gerade geöffnete Ausgangskarte.
    internal void FrameChairPair(Site site,bool panelRight){  // ↳ Die Pipette bietet auf Wunsch beide echten Klickziele an.
        if(paintSource is 1 or 2&&(!site.ChairColours.OnDeck(1)||!site.ChairColours.OnDeck(2))){  // ↳ Getrennte Sitze können viele Meter auseinander stehen.
            FaceChair(site,3-paintSource,ChairPart.Sitzfläche,panelRight);return;  // ↳ Zeigt das Ziel erst auf Wunsch, ohne die Auswahl oder den Entwurf zu wechseln.
        }  // ↳ Bei gemeinsamem Standort bleibt die gewohnte Übersicht erhalten.
        Yaw=-Mathf.DegToRad(site.Degrees);  // ↳ Blickt vom Zugang unter den Schirm, auch nach einer Drehung der Terrasse.
        var centre=(PieceCentre(site,1)+PieceCentre(site,2))*.5f;  // ↳ Bezieht die tatsächlichen Positionen beider Stühle ein.
        var shift=Vector3.Right.Rotated(Vector3.Up,Yaw)*(panelRight?.86f:-.86f);  // ↳ Hält beide Sitzflächen neben dem angedockten Fenster frei.
        Focus(centre+shift,4.5f);facadeHeight=.54f;Pitch=.45f;  // ↳ Behält die gespeicherte Kamera für Abbruch oder Auftrag bei.
    }  // ↳ Der Zielwechsel bleibt dem nächsten Weltklick vorbehalten.
    bool UnderParasol(Vector3 eye){  // ↳ Prüft weiterhin die Nahansicht unter dem Schirm.
        if(chairPreview is not {} c||radius>1.8f||Follow||eye.Y-Look.Y>=1.8f)return false;  // ↳ Bei freiem Blick aus der Ferne bleibt die übliche Dachhöhe wirksam.
        var shape=c.Before.Shape;  // ↳ Die lokalen Koordinaten berücksichtigen auch die freie Drehung der Terrasse.
        bool OnDeck(Vector3 p){  // ↳ Ein Sicherheitsabstand hält die Kamera innerhalb der Terrassenfläche.
            var (x,z)=shape.Local(p.X,p.Z);return Math.Abs(x)<c.Before.Width*.5-.05&&Math.Abs(z)<c.Before.Depth*.5-.05;  // ↳ Auch an einem Nachbarhaus liegt das Auge noch auf dem eigenen Platz.
        }  // ↳ Schließt die Prüfung in Tischkoordinaten ab.
        return OnDeck(eye)&&OnDeck(Look);  // ↳ Die ganze Sichtlinie liegt innerhalb desselben rechteckigen Grundrisses.
    }  // ↳ Außerhalb gelten weiterhin alle übrigen Dachabstände.
    internal void ShowChair(ChairOffer? draft){  // ↳ Hält den Ursprung der Pipette unabhängig vom Standort fest.
        paintSource=draft?.Number??0;ShowChair(draft?.Before,draft?.Preview);  // ↳ Vergisst die Nummer beim Schließen der Gestaltungsansicht.
    }  // ↳ Die Farbauswahl bleibt ausschließlich ein Entwurf.
    internal void ShowChair(Site? site,ChairFinish? draft){  // ↳ Ein Modellwechsel gilt nur am aktuellen Tisch und niemals für die Vorlage im Katalog.
        var target=site??chairPreview?.Before;var previous=chairPreview?.Preview;  // ↳ Bei Abbruch auch ohne Entwurf die richtige Instanz wiederherstellen.
        chairPreview=site!=null&&draft!=null?(site,draft):null;  // ↳ Die Nahkamera kann während beider Gestaltungswege unter den Schirm blicken.
        if(target!=null&&valley.By(target.Id) is {} current&&view.TryGetValue(target.Id,out var entry)){  // ↳ Eine abgeräumte Terrasse bleibt verschwunden.
            var next=draft??current.ChairColours;  // ↳ Nach dem Schließen gilt der inzwischen bestätigte Zustand.
            var prior=previous??current.ChairColours;  // ↳ Berücksichtigt beim Abbruch die zuletzt gezeigte Probe.
            if(ChairSurface.For(current,next)!=ChairSurface.For(current,prior))  // ↳ Die Lasur eines freistehenden Sitzes lässt das Terrassenmodell unberührt.
                ((MeshInstance3D)entry.model).Mesh=Architecture.PaintedTerrace(valley.F.Season*3+target.Id%3,next);  // ↳ Behält die Vase am Tisch.
            for(int n=ChairFinish.Parasol;n<=ChairFinish.Last;n++){  // ↳ Prüft den separaten Schirm und beide Stühle unabhängig voneinander.
                if(current.ChairColours.Garden(n) is not int id||ChairSurface.Outside(next,n,current.Id)==ChairSurface.Outside(prior,n,current.Id))continue;  // ↳ Ein am Tisch gebliebenes oder unverändertes Möbel braucht kein neues Netz.
                if(view.TryGetValue(id,out var sitting)&&sitting.model is MeshInstance3D outside)  // ↳ Ein abgeräumter Sitz erhält kein neues Modell.
                    outside.Mesh=Architecture.PaintedPiece(next,n,current.Id,valley.F.Season);  // ↳ Überträgt den Entwurf oder die bisherige Lasur nur auf das betroffene Einzelstück.
            }  // ↳ Ein Abbruch setzt die Farben am gleichen Ort wieder zurück.
        }  // ↳ Beendet die Vorschau für die noch vorhandene Einrichtung.
        if(draft==null)ReturnFromStain();  // ↳ Kehrt nach Abbruch und Zahlung zum Ausgangsblick zurück.
    }  // ↳ Beendet die Vorschau.
}  // ↳ Die Ansicht hält keine dauerhaften Farben.

public partial class Hud{  // ↳ Teilt den Farbmischer mit der bestehenden Hausansicht.
    ChairOffer? chairPaint;  // ↳ Hält genau einen unbezahlten Oberflächenentwurf.
    internal ChairMove? ChairDraft {get;private set;}  // ↳ Stellung und Freigabe gehören immer zu genau einem Stuhl.
    internal string ChairMoveHint {get;private set;}="";  // ↳ Beschreibt auf der sichtbaren Karte die Wirkung oder den Sperrgrund.
    int chairRevision;  // ↳ Nach einer neuen Arbeit oder dem Ende der Pause die Freigabe erneut prüfen.
    bool missedChairPoint;  // ↳ Nach einem Fehlklick bleibt die alte Vorlage bis zur nächsten bewussten Eingabe gesperrt.
    internal void PlaceChairAt(Vector2 cursor){  // ↳ Ein Linksklick ändert nur den aktuellen Entwurf, niemals den Hof oder die Kamera.
        if(ChairDraft is not {} shown||App.Panel!="info"||!ReferenceEquals(App.Target,shown.Before))return;  // ↳ Die Auswahl muss noch dieselbe Terrasse betreffen.
        var site=shown.Before;int n=shown.Number;  // ↳ Ein Klick auf der anderen Seite wählt nicht eigenständig den Nachbarstuhl.
        void Miss(string reason){  // ↳ Verhindert die irrtümliche Freigabe des letzten gültigen Entwurfs nach einem unzulässigen Ziel.
            ChairDraft=shown with{Reason=reason};missedChairPoint=true;  // ↳ Regler und Modell bleiben an der bisherigen Stelle, die Sperre übersteht eine neue Hofrevision.
        }  // ↳ Ende der Zielablehnung.
        if(n==V.OccupiedChair(site))ProposeChair(site,n,shown.Pose);  // ↳ Ein Klick auf das Pflaster darf die Belegung nicht durch eine andere Meldung verdecken.
        else if(View.ChairPoint(site,cursor) is not {} p)Miss("Klicke auf das Pflaster dieser Terrasse.");  // ↳ Ein entfernter Weltpunkt öffnet weder einen anderen Inspektor noch ein Bauwerkzeug.
        else{  // ↳ Nur einmal auf Millimeter runden und die im Regler angezeigte Blickrichtung übernehmen.
            int x=(int)Math.Round(p.X*1000d,MidpointRounding.AwayFromZero),z=(int)Math.Round(p.Y*1000d,MidpointRounding.AwayFromZero);  // ↳ Die Feinposition wird weder auf Meter noch auf einen Regleranschlag gezogen.
            if(x<ChairPose.MinX(n)||x>ChairPose.MaxX(n))Miss(n==1?"Klicke links vom Tisch in den Querbereich.":"Klicke rechts vom Tisch in den Querbereich.");  // ↳ Die Zahlenfelder zeigen weiterhin die letzte darstellbare Position.
            else if(z is <ChairPose.MinZ or >ChairPose.MaxZ)Miss($"Tiefe ab Tischmitte nur {ChairPose.MinZ} bis {ChairPose.MaxZ} mm.");  // ↳ Auch in der Tiefe keine heimliche Positionsänderung.
            else ProposeChair(site,n,ChairValues(shown) with{Xmm=x,Zmm=z});  // ↳ Erreichbarkeit, Tisch, Kübel und Pausenplatz werden wie beim Schieberegler geprüft.
        }  // ↳ Ende der Punktwahl.
        QueueRedraw();  // ↳ Den Entwurf, die Zahlenfelder und den Sperrgrund gemeinsam neu anzeigen.
    }  // ↳ Erst die bestehende Schaltfläche übernimmt die Lage.
    void ProposeChair(Site site,int number,ChairPose? pose){  // ↳ Öffnen, Regler, Weltklick und Rückstellung verwenden dieselbe Prüfung.
        missedChairPoint=false;  // ↳ Die neue Eingabe ersetzt den vorherigen Fehlklick.
        var next=V.QuoteChairMove(site,number,pose);  // ↳ Auch gesperrte Eingaben behalten ihren fachlichen Grund.
        if(ChairDraft?.Preview!=next.Preview)stainDirty=true;  // ↳ Mehrere Zahlenänderungen desselben Bildes ergeben nur einen Modellwechsel.
        ChairDraft=next;chairRevision=V.Revision;  // ↳ Der Hof selbst bleibt bis zum Übernehmen unangetastet.
    }  // ↳ Ende der Stellprüfung.
    void SelectChairMove(Site site,int number){  // ↳ Wählt die sichtbare Stuhlnummer ohne den Pausenplatz zu ändern.
        if(number is not (1 or 2)||App.TerracePart!=number)return;  // ↳ Nur der angeklickte Stuhl darf bewegt werden.
        if(App.Panel!="info"||!ReferenceEquals(App.Target,site)||site is not {Kind:"terrace",Owner:0}||chairPaint!=null)return;  // ↳ Ein überholter Aufruf wechselt weder Kamera noch Auswahl.
        DismissEdit();ClearCursor();  // ↳ Eine offene Zahleneingabe gehört noch zum bisherigen Platz.
        View.FaceChair(site,number,ChairPart.Sitzfläche,panelOrigin.X+194*panelScale>=ScreenSize.X*.5f,true);  // ↳ Blick unter dem Schirm zur gewählten Tischseite.
        if(ChairDraft is {} shown&&shown.Before==site&&shown.Number==number)return;  // ↳ Erneute Wahl desselben Stuhls zentriert nur die Kamera.
        ProposeChair(site,number,number==1?site.ChairColours.PlaceOne:site.ChairColours.PlaceTwo);  // ↳ Beim Wechsel kehrt der alte Stuhl an seinen bestätigten Platz zurück.
    }  // ↳ Ende der Stuhlwahl.
    static ChairPose ChairValues(ChairMove move){  // ↳ Der Originalwinkel wird nur für die ganzzahligen Regler gerundet.
        if(move.Pose is {} pose)return pose;  // ↳ Auch ungültige Stellversuche bleiben direkt korrigierbar.
        var p=ChairFinish.Original.Position(move.Number);  // ↳ Das Zurücksetzen verwendet unabhängig vom Anstrich immer die ursprüngliche Lage.
        return new((int)Math.Round(p.X*1000),(int)Math.Round(p.Z*1000),(int)Math.Round(p.Yaw*180/Math.PI));  // ↳ Die Eingabe erfolgt in Millimetern und ganzen Grad.
    }  // ↳ Ende der Anzeigeumrechnung.
    void ChairPlacement(ChairMove shown){  // ↳ Bedienung, Plan und Weltmodell vergleichen immer dieselbe Fassung.
        var site=shown.Before;int number=shown.Number;  // ↳ Der Entwurf darf sich nicht auf eine weitere Terrasse ausweiten.
        bool occupied=V.OccupiedChair(site)==number;  // ↳ Der Auftrag kann vom bevorzugten Platz abweichen.
        if(chairRevision!=V.Revision&&(!missedChairPoint||occupied)){  // ↳ Eine neue Belegung hat Vorrang vor einem zuvor verfehlten Mausklick.
            ProposeChair(site,number,shown.Pose);shown=ChairDraft!;  // ↳ Neue Prüfung ohne eine weitere Eingabe.
        }  // ↳ Ende der Aktualisierung.
        if(stainDirty){View.ShowChair(site,shown.Preview);stainDirty=false;}  // ↳ Unveränderte Bilder erzeugen kein weiteres Terrassenmodell.
        Side("Vorschau","Stuhl stellen",630);  // ↳ Die Objektkarte hat den Stuhl bereits bestimmt.
        T(PartLabel(site,number),Left,234,Span,18,Ink,false,true);  // ↳ Behält die Bezeichnung der angeklickten Karte.
        bool pause=(site.ChairColours.SecondChair==true?2:1)==number;  // ↳ Die Pausenwahl bleibt beim Stellen erhalten.
        T(occupied?"Belegt · nur Vorschau":pause?"Dein Pausenplatz":"Platz am Tisch",Left,275,Span,17,occupied?Rust:Green);  // ↳ Die Vorschau erklärt, warum ein Stuhl noch nicht verschoben werden kann.
        void Edit(Func<ChairPose,ChairPose> change){  // ↳ Unmittelbar aufeinanderfolgende Änderungen verwenden den letzten statt des zuerst angezeigten Werts.
            if(ChairDraft is {} current&&current.Before==site&&current.Number==number)ProposeChair(site,number,change(ChairValues(current)));  // ↳ Eine verspätete Reglereingabe erreicht keinen anderen Stuhl.
        }  // ↳ Ende der Feldübernahme.
        var values=ChairValues(shown);  // ↳ Die Maßgrenzen richten sich nach der jeweiligen Seite des Tisches.
        RangeField("chair.x","Quer",Left,305,Span,values.Xmm,ChairPose.MinX(number),ChairPose.MaxX(number),x=>Edit(p=>p with{Xmm=x}),"mm",  // ↳ Links der Tischmitte gelten negative Werte.
            hint:"Ab der Tischmitte. Negative Werte liegen links, positive rechts.");  // ↳ Der Bezug dreht sich mit der Terrasse.
        RangeField("chair.z","Tiefe",Left,352,Span,values.Zmm,ChairPose.MinZ,ChairPose.MaxZ,z=>Edit(p=>p with{Zmm=z}),"mm",  // ↳ Der Zugang liegt auf der positiven Tiefenachse.
            hint:"Ab der Tischmitte. Positive Werte rücken den Stuhl zum Zugang.");  // ↳ Der Weg zur Sitzfläche muss frei bleiben.
        RangeField("chair.turn","Blickwinkel",Left,399,Span,values.Turn,ChairPose.MinTurn(number),ChairPose.MaxTurn(number),a=>Edit(p=>p with{Turn=a}),"°",  // ↳ Der Winkel bestimmt auch den Blick während der Pause.
            hint:"Vom Zugang aus nach rechts positiv, nach links negativ. Am Originalplatz siehst du gerundete Grad.");  // ↳ Die unveränderte Vorlage bleibt genau erhalten.
        ChairMap(shown);  // ↳ Der Plan ergänzt die echte Nahansicht auch bei verdeckten Tischbeinen.
        Button(Left,566,Span,39,"Originalplatz zeigen",()=>{if(ChairDraft==shown)ProposeChair(site,number,null);},  // ↳ Erst die Bestätigung übernimmt den exakten Anfangswinkel.
            size:16,control:"Stuhl zurücksetzen",advice:"Nur die ursprüngliche Stellung vorschlagen. Farben, Name und Pausenwahl bleiben erhalten.");  // ↳ Keine sofortige Rücknahme.
        ChairMoveHint=shown.Ready?"Kostenlos. Der Pausenplatz bleibt gleich.":shown.Reason;  // ↳ Eine Sperre beschreibt die Prüfung der tatsächlichen Stellung.
        Hint(ChairMoveHint,Left,627,Span,shown.Ready?Green:Rust,16,20);  // ↳ Die Begründung steht auch ohne Mauszeiger am Auftrag.
        Button(Left,688,138,41,"Abbrechen",()=>CloseStain(),size:16,control:"Stuhlposition abbrechen",advice:"Zurück zum Stuhl ohne Änderung.");  // ↳ Verwirft die Vorschau und stellt die vorherige Kamera wieder her.
        Button(Left+146,688,201,41,"Übernehmen",()=>{  // ↳ Verbindlich wird nur der ausdrücklich bestätigte Platz.
            if(ChairDraft!=shown||App.TerracePart!=number||!ReferenceEquals(App.Target,site)){App.Tell("Position geändert. Prüfe die Vorschau erneut.");return;}  // ↳ Nur die noch ausgewählte Terrasse darf den gezeigten Entwurf übernehmen.
            if(App.Act(V.ApplyChairMove(shown)))CloseStain();  // ↳ Der Kern prüft die Lage und den laufenden Pausenauftrag noch einmal.
        },blocked:shown.Ready?null:shown.Reason,primary:true,size:16,control:"Stuhlposition übernehmen",advice:"Stellt nur diesen Stuhl kostenlos um.");  // ↳ Nur ein freier und erreichbarer Platz ist zulässig.
    }  // ↳ Ende der Stellansicht.
    void ChairMap(ChairMove move){  // ↳ Kleine Draufsicht mit der Zugangsseite unten, unabhängig vom Blickwinkel der Spielkamera.
        const float scale=34;var centre=new Vector2(Left+69,500);  // ↳ Die vier mal drei Meter große Terrasse passt zwischen Regler und Rückstellung.
        var offset=Architecture.TerraceTable;var table=centre+new Vector2(offset.X,offset.Z)*scale;  // ↳ Derselbe Versatz wie beim Fuß des Sonnenschirms.
        var size=Architecture.TerraceSpan*scale;Box(centre.X-size.X/2,centre.Y-size.Y/2,size.X,size.Y,Pine,7);  // ↳ Der Rand folgt der tatsächlichen Pflasterfläche.
        if(move.Preview.OnDeck(ChairFinish.Table))DrawCircle(table,scale*.50f,Sub,true,-1,true);  // ↳ Ein fortgestellter Tisch fehlt auch in der Draufsicht.
        if(move.Preview.OnDeck(ChairFinish.Parasol))DrawCircle(table,2,Ink);  // ↳ Nur den vorhandenen Mast markieren.
        for(int part=ChairFinish.Grass;part<=ChairFinish.White;part++){  // ↳ Die drei Kübel wie im Modell einzeln prüfen.
            if(!move.Preview.OnDeck(part))continue;  // ↳ Im Lager und im Garten bleibt der Platz auf der Terrasse leer.
            var at=Architecture.PieceOrigin(part);  // ↳ Die echte örtliche Mitte der Keramik übernehmen.
            DrawCircle(centre+new Vector2(at.X,at.Z)*scale,8,Ochre,true,-1,true);  // ↳ Belegte Stellen neben den Stühlen zeigen.
        }  // ↳ Ende der Kübelansicht.
        for(int n=1;n<=2;n++){  // ↳ Zeigt auch die unveränderte Lage des Nachbarstuhls.
            if(!move.Preview.OnDeck(n))continue;  // ↳ Die Pflasterskizze zeigt nur Stühle, die tatsächlich am Tisch stehen.
            var p=table+Architecture.ChairOffset(move.Preview,n)*scale;  // ↳ Ein besetzter Stuhl bleibt wie im Modell am ursprünglichen Ort.
            var forward=Architecture.ChairFrame(move.Preview,n).Z;var dir=new Vector2(forward.X,forward.Z);  // ↳ Die Markierung zeigt die tatsächliche Blickrichtung.
            bool chosen=n==move.Number;var ink=chosen?Milk:Sub;  // ↳ Die zusätzliche Linie kennzeichnet die aktive Wahl auch ohne Farbe.
            DrawCircle(p,8,ink,true,-1,true);  // ↳ Die Sitzfläche bleibt bei jeder Drehung sichtbar.
            if(chosen)DrawLine(p,p+dir*15,Milk,3,true);  // ↳ Die Richtung ist an die ausgewählte Stuhlnummer gebunden.
        }  // ↳ Ende der Stuhlzeichnung.
        DrawLine(centre+new Vector2(-9,50),centre+new Vector2(9,50),Ochre,3);  // ↳ Kennzeichnet den Zugang am unteren Rand.
        T("Klick aufs Pflaster",Left+153,465,Span-153,16,Ink,false,true);  // ↳ Neben den Reglern auch die direkte Auswahl in der Welt erklären.
        T("Quer · rechts positiv",Left+153,500,Span-153,15,Fade);  // ↳ Die Blickrichtung der Kamera ändert die Vorzeichen nicht.
        T("Tiefe · zum Zugang",Left+153,529,Span-153,15,Fade);  // ↳ Die Terrasse kann mitsamt dem Grundriss gedreht werden.
    }  // ↳ Ende der Draufsicht.
    enum FabricTab { Stoff, Kontrast, Muster }  // ↳ Die Stoffansichten teilen einen einzigen Auftrag, der Mast bleibt eigenständig.
    FabricTab fabricTab;  // ↳ Kennzeichnet das Ziel von Pipette, Farbfeldern und Mischung.
    internal ChairOffer? ParasolDraft=>chairPaint is {Part:ChairPart.Stoff} cloth?cloth:null;  // ↳ Nur die Stoffansicht zeigt eine gemeinsame Vorschau für alle Bahnen.
    void ChooseFabric(ChairOffer plan,ParasolStyle style){  // ↳ Musterwechsel und beide Farbwege ändern denselben Entwurf.
        if(chairPaint!=plan||plan.Style==style)return;  // ↳ Veraltete Eingaben und unveränderte Auswahlen erfordern keinen Modellwechsel.
        chairPaint=V.QuoteParasol(plan.Before,style);stainDirty=true;  // ↳ Ermittelt die betroffenen Bahnen vor der unbezahlten Weltvorschau.
    }  // ↳ Ende des Stoffwechsels.
    void FabricPattern(ChairOffer plan,ParasolStyle style){  // ↳ Vergleicht den Entwurf mit der einzigen Vorlage des geöffneten Hofs.
        void Pattern(int column,string label,ParasolPattern pattern){  // ↳ Jede Taste verändert nur die Anordnung der beiden Stofffarben.
            ChoiceButton(Left+118*column,303,110,36,label,()=>ChooseFabric(plan,style with{Pattern=pattern}),style.Pattern==pattern,  // ↳ Behält beide Farbcodes beim Probieren bei.
                size:15,control:"Muster "+label,advice:"Zeigt die Verteilung auf dem Schirm. Erst Jetzt färben kostet Geld.");  // ↳ Die Bestätigung bleibt unterhalb der Musterwahl.
        }  // ↳ Ende der Mustertaste.
        Pattern(0,"Wechsel",ParasolPattern.Wechsel);Pattern(1,"Paare",ParasolPattern.Paare);Pattern(2,"Hälften",ParasolPattern.Haelften);  // ↳ Nutzt in der Anzeige die deutsche Schreibweise.
        void Colours(float y,string label,ParasolStyle sample){  // ↳ Zeigt zehn Bahnen ohne Verfälschung durch das Tageslicht.
            string name=sample.Pattern==ParasolPattern.Haelften?"Hälften":sample.Pattern.ToString();  // ↳ Schreibt das Muster auch bei identischen Farbtönen aus.
            T($"{label} · {name} · {(sample.Wide?2:1)}× · {sample.Rotation*36}°",Left,y,Span,15,Ink,false,true);  // ↳ Die Beschriftung unterscheidet die gespeicherte Wahl vom Entwurf.
            for(int i=0;i<10;i++)WoodSample(Left+15+35*i,y+22,sample.Colour(i));  // ↳ Die Reihenfolge entspricht den tatsächlichen Bahnen am Schirm.
        }  // ↳ Ende der Farbfolge.
        Button(Left,346,169,35,style.Wide?"Maßstab 2×":"Maßstab 1×",()=>ChooseFabric(plan,style with{Wide=!style.Wide}),  // ↳ Ohne Mehrverbrauch zwischen zwei Breiten wechseln.
            size:15,control:"Mustermaßstab",advice:"1× zeigt das ganze Muster. 2× verdoppelt die Breite der fünf inneren Bahnen.");  // ↳ Andersfarbige Bahnen kosten erst nach der Freigabe.
        Button(Left+177,346,169,35,$"Drehen · {style.Rotation*36}°",()=>ChooseFabric(plan,style with{Rotation=(style.Rotation+1)%10}),  // ↳ Um genau eine Bahn zur nächsten Lage wechseln.
            size:15,control:"Musterdrehung",advice:"Dreht das Stoffmuster um 36°. Der Schirm selbst bleibt stehen.");  // ↳ Keine Verschiebung des Fußes.
        Colours(398,"Entwurf",style);  // ↳ Die obere Reihe folgt jeder Änderung am Stoff.
        var saved=S.ParasolTemplate;  // ↳ Die Vorlage ist an diesen Hof und nicht an einen bestimmten Tisch gebunden.
        if(saved!=null)Colours(450,"Hofvorlage",saved);  // ↳ Beim Laden übernimmt der Spieler immer beide Farben und das Muster.
        else T("Noch keine Hofvorlage",Left,463,Span,16,Fade);  // ↳ Ohne gespeicherte Wahl bleibt das Laden gesperrt.
        Button(Left,495,169,38,saved==null?"Speichern":"Ersetzen",()=>{  // ↳ Kennzeichnet das Überschreiben der einen Vorlage ausdrücklich.
            if(ParasolDraft==plan&&S.ParasolTemplate==saved)App.Act(V.SaveParasolTemplate(plan));  // ↳ Speichert ohne Zahlung und ohne den Entwurf zu schließen.
        },size:16,control:"Schirmvorlage speichern",advice:"Speichert Farben und Muster kostenlos für diesen Hof. Die Vorlage bleibt auch nach Abbrechen erhalten.");  // ↳ Trennt die Vorlage von der kostenpflichtigen Ausführung.
        Button(Left+177,495,169,38,"Vorlage laden",()=>{  // ↳ Öffnet den gespeicherten Stil als unverbindliche Vorschau.
            if(saved!=null&&S.ParasolTemplate==saved)ChooseFabric(plan,saved);  // ↳ Ersetzt nur den aktuellen Stoffentwurf und lässt den Mast unberührt.
        },blocked:saved==null?"Speichere zuerst einen Entwurf.":null,size:16,control:"Schirmvorlage laden",advice:"Übernimmt beide Farben und das Muster zur Ansicht.");  // ↳ Verlangt vor jeder Zahlung die normale Bestätigung.
        // Die Hinweise der Vorlagenknöpfe erklären die kostenlose Übernahme.  // ↳ Der Preis darunter gilt nur für die tatsächliche Färbung.
    }  // ↳ Ende der Musteransicht.
    void SelectChair(Site site,int number,ChairPart part){  // ↳ Ein Wechsel wählt die bezahlte Farbe des neuen Ziels.
        if(App.Panel!="info"||!ReferenceEquals(App.Target,site)||site is not {Kind:"terrace",Owner:0}||App.TerracePart!=number||ChairDraft!=null)return;  // ↳ Die Teilwahl gehört zur aktuellen Objektkarte.
        if(chairPaint==null)ReceiveChairSample(site,number);  // ↳ Übernimmt eine Farbprobe ausschließlich am gewählten Gegenstück.
        View.FaceChair(site,number,part,panelOrigin.X+194*panelScale>=ScreenSize.X*.5f);  // ↳ Zentriert das gewählte Teil neben dem offenen Fenster.
        if(chairPaint is {} previous&&previous.Before==site&&previous.Number==number&&previous.Part==part)return;  // ↳ Ein erneuter Klick richtet nur die Kamera aus.
        fabricTab=FabricTab.Stoff;  // ↳ Beginnt nach dem Wechsel von einem anderen Teil bei der Hauptfarbe.
        chairPaint=part==ChairPart.Stoff?V.QuoteParasol(site,site.ChairColours.Style(site.Id)):  // ↳ Übernimmt die tatsächlich bezahlte Bahnenfolge einschließlich der zweiten Farbe.
            V.QuoteChair(site,number,part,site.ChairColours.Sample(number,part,site.Id));stainDirty=true;  // ↳ Beim Wechsel zu Holz oder Metall bleibt die Pipette erhalten.
    }  // ↳ Beendet die Auswahl.
    void ChairPanel(Site site){  // ↳ Zeigt beide festen Plätze und die jeweils zwei bearbeitbaren Teile.
        var plan=chairPaint!;  // ↳ Der Inspektor ruft das Fenster nur mit gewähltem Platz auf.
        if(stainDirty){View.ShowChair(plan);stainDirty=false;}  // ↳ Fasst mehrere Reglerbewegungen eines Bildes zusammen.
        bool shade=plan.Number==ChairFinish.Parasol;  // ↳ Im selben Fenster gibt es zwei Plätze und einen Schirm.
        Side("Vorschau",plan.Target+" gestalten",630);  // ↳ Material und Farbe beziehen sich auf das direkt angeklickte Möbel.
        bool hasSample=sampledWood!=null;  // ↳ Auch Platte, Fuß, Stoff und Keramik lassen sich gezielt übertragen.  // ↳ Bietet die Zielansicht nur bei einer vorliegenden Stuhlprobe an.
        T(PartLabel(site,plan.Number),Left,233,hasSample?195:Span,18,Ink,false,true);  // ↳ Lässt den Namen des Ausgangsstuhls neben der Ansichtstaste stehen.
        if(hasSample)Button(Left+202,216,145,36,"Ziel wählen",()=>{  // ↳ Nur die ausdrückliche Wahl ändert den Bildausschnitt.
            if(chairPaint!=plan||App.TerracePart!=plan.Number||!ReferenceEquals(App.Target,plan.Before)||sampledWood==null)return;  // ↳ Ein veralteter Entwurf bewegt die Kamera nicht.
            if(plan.Number is 1 or 2)View.FrameChairPair(site,panelOrigin.X+194*panelScale>=ScreenSize.X*.5f);  // ↳ Beide Sitzplätze im bisherigen Blick zeigen.
            else View.Focus(WorldView.Locate(site),11);  // ↳ Die Gruppe mit den weiteren Kübeln überblicken.  // ↳ Lässt beide Stühle ohne Materialwechsel auswählen.
        },size:15,control:"Pipettenziel",advice:"Klicke auf ein gleiches Stück im Hof. Wähle unter Gestalten dieselbe Fläche und dann Übertragen.");  // ↳ Beschreibt die Rückkehr zum Detail.
        void Surface(float x,ChairPart part,string advice){  // ↳ Die zweite Reihe zeigt genau die beiden möglichen Oberflächen.
            ChoiceButton(x,259,169,35,part.ToString(),()=>SelectChair(site,plan.Number,part),plan.Part==part,size:16,control:plan.Target+" "+part,advice:advice);  // ↳ Ein Teilwechsel wählt den tatsächlich bezahlten Farbton.
        }  // ↳ Ende der Teilauswahl.
        if(shade){  // ↳ Stoff und Mast brauchen unterschiedliche Materialien.
            void Cloth(float x,float width,FabricTab tab,string hint){  // ↳ Hält Hauptfarbe, Kontrast und Muster direkt erreichbar.
                TabButton(x,259,width,35,tab.ToString(),()=>{SelectChair(site,plan.Number,ChairPart.Stoff);fabricTab=tab;},  // ↳ Ein Wechsel zwischen den Stoffreitern behält den Entwurf.
                    plan.Part==ChairPart.Stoff&&fabricTab==tab,size:15,control:"Schirm "+tab,advice:hint);  // ↳ Die bisherige Kennung für die Hauptfarbe bleibt erhalten.
            }  // ↳ Ende der Stoffreiter.
            Cloth(Left,73,FabricTab.Stoff,"Färbt die erste Gruppe von Bahnen und ihren Volant.");  // ↳ Die erste Farbe bleibt für bisherige Schirme maßgeblich.
            Cloth(Left+79,98,FabricTab.Kontrast,"Wählt die zweite Stofffarbe. Die Pipette kann beide Farben übertragen.");  // ↳ Der zweite Ton verwendet dieselben Farbfelder wie der erste.
            Cloth(Left+183,88,FabricTab.Muster,"Verteilt die beiden Farben und verwaltet eine Vorlage für diesen Hof.");  // ↳ Zeigt die gespeicherte und die geplante Anordnung.
            TabButton(Left+277,259,69,35,"Mast",()=>SelectChair(site,plan.Number,ChairPart.Mast),plan.Part==ChairPart.Mast,  // ↳ Der Holzmast ist weiterhin ein eigener Auftrag.
                size:15,control:"Schirm Mast",advice:"Wechselt zur Holzlasur und verwirft den Stoffentwurf. Streben und Tisch bleiben unverändert.");  // ↳ Kein Stoffentwurf wird beim Wechsel bezahlt.
        }else if(plan.Number==ChairFinish.Table){  // ↳ Holz und Metall einzeln beauftragen.
            Surface(Left,ChairPart.Platte,"Lasur für die Tischplatte. Tassen und Beschläge bleiben gleich.");  // ↳ Die Maserung bleibt erhalten.
            Surface(Left+177,ChairPart.Fuß,"Nur den Metallfuß und die tragenden Streben lackieren.");  // ↳ Eigene Lackmenge.
        }else if(plan.Number>=ChairFinish.Grass){  // ↳ Die Pflanze im Kübel bleibt unverändert.
            T("Keramik · nur dieser Kübel",Left,275,Span,16,Green);  // ↳ Der Wirkungsbereich ist vor dem Bezahlen sichtbar.
        }else{
            Surface(Left,ChairPart.Sitzfläche,"Lasiert nur die sieben Sitzlatten. Die Lehne bleibt im Original.");  // ↳ Bezieht sich auf den gewählten Sitz.
            Surface(Left+177,ChairPart.Gestell,"Lackiert nur das Metallgestell. Beschläge und Füße behalten ihre Farben.");  // ↳ Bezieht sich auf das gewählte Gestell.
        }  // ↳ Ende der zweiten Reihe.
        if(plan.Style is {} fabric&&fabricTab==FabricTab.Muster)FabricPattern(plan,fabric);  // ↳ Die Musterauswahl nutzt die Fläche des Farbmischers.
        else if(plan.Style is {} pair&&fabricTab==FabricTab.Kontrast)  // ↳ Die zweite Farbe vergleicht sich mit der bisher bezahlten zweiten Farbe.
            StainColours(ParasolStyle.DefaultContrast,plan.Before.ChairColours.Style(site.Id).Contrast,pair.Contrast);  // ↳ Original stellt nur den Kontrastton zurück.
        else StainColours(ChairFinish.Original.Sample(plan.Number,plan.Part,site.Id),plan.Before.ChairColours.Sample(plan.Number,plan.Part,site.Id),plan.Rgb);  // ↳ Der erste Stoffton bleibt wie bisher über die ursprüngliche Terrassenfarbe erreichbar.
        var q=plan.Style is {} style?V.QuoteParasol(plan.Before,style):V.QuoteChair(plan.Before,plan.Number,plan.Part,plan.Rgb);  // ↳ Prüft Kasse und gesamte Stoffverteilung vor der Freigabe neu.
        T($"{q.Area.ToString("0.00",CultureInfo.GetCultureInfo("de-DE"))} m² · {q.Ml} ml {q.Material} · {Euro.Show(q.Price)}",Left,565,Span,17,Ink);  // ↳ Der Endpreis gilt für genau eine Oberfläche.
        string changes=q.Style!=null?$"{q.ChangedPanels} von 10 Bahnen · ":"";  // ↳ Verwendet die Zahl der tatsächlich umgefärbten Stoffbahnen aus dem Angebot.
        T($"{changes}Kasse   {Euro.Show(F.Money)}",Left,594,Span,17,Green);  // ↳ Zeigt den Restbestand vor der Zahlung.
        string? blocked=q.Ready?null:q.Reason;  // ↳ Sperrt unbezahlbare oder unveränderte Töne.
        Hint(blocked??(q.Style!=null?"Preis für geänderte Bahnen mit Volant. Der Mast bleibt unverändert.":$"{q.Target} · {q.Part}. Der Preis enthält Arbeit und {q.Material}."),Left,619,Span,blocked==null?Fade:Rust,16,20);  // ↳ Bei einer Sperre hat der konkrete Grund Vorrang.
        Button(Left,688,138,41,"Abbrechen",()=>CloseStain(),size:16,control:"Lasur abbrechen",advice:"Verwirft den Entwurf und leert die Pipette.");  // ↳ Stellt die bezahlten Farben wieder her.
        Button(Left+146,688,201,41,q.Part==ChairPart.Stoff?"Jetzt färben":"Jetzt streichen",()=>{  // ↳ Nur hier kann der Auftrag Geld kosten.
            if(App.TerracePart==plan.Number&&chairPaint==plan&&App.Act(V.ApplyChair(q),true))FinishPaint(q.Rgb);  // ↳ Merkt die bezahlte Farbe nur für diese Art von Stuhlteil und schließt die Vorschau.
        },blocked,primary:true,size:16,control:plan.Target+" beauftragen",advice:"Bezahlt nur das gewählte Teil. Der Lagerbestand bleibt unverändert.");  // ↳ Bindet die Freigabe an genau den angezeigten Stuhl oder Schirm.
    }  // ↳ Schließt die Terrassenansicht ab.
}  // ↳ Die Bedienung verändert weder Pausenzeit noch Sitzposition.
