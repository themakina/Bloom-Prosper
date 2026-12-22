using Godot;  // ↳ Prüft Geometrie, Farben und die tatsächlichen Schaltflächen.
namespace Tal;  // ↳ Nutzt den bestehenden Weltprüflauf.

public partial class WorldView{  // ↳ Prüft das aktive Modell im Szenenbaum und nicht den Bauentwurf.
    internal bool GardenShade(Site pole){  // ↳ Die Sonnenbeleuchtung und das frei gedrehte Dach müssen beide den Schattenwurf erlauben.
        if(!sun.ShadowEnabled||!sun.IsVisibleInTree()||sun.LightEnergy<=0||!view.TryGetValue(pole.Id,out var entry))return false;  // ↳ Ohne Licht oder Standort ist kein Nachweis möglich.
        if(entry.model is not MeshInstance3D {CastShadow:GeometryInstance3D.ShadowCastingSetting.DoubleSided} model||!model.IsVisibleInTree())return false;  // ↳ Ein unsichtbarer Platzhalter reicht nicht.
        if(model.GlobalPosition.DistanceTo(OnGround(Locate(pole)))>.001f||model.GlobalTransform.Basis.Z.Dot(new Basis(Vector3.Up,-Mathf.DegToRad(pole.Degrees)).Z)<.9999f)return false;  // ↳ Sockel und Ausrichtung müssen mit der gespeicherten Lage übereinstimmen.
        for(int i=0;i<model.Mesh.GetSurfaceCount();i++){  // ↳ Geht bis zum tatsächlichen Stoffrand über den Sockel hinaus.
            using var data=model.Mesh.SurfaceGetArrays(i);var points=data[(int)Mesh.ArrayType.Vertex].AsVector3Array();  // ↳ Nur die gerenderten Eckpunkte zählen.
            if(points.Count(p=>Math.Abs(p.Y-2.056f)<.001f&&Math.Abs(new Vector2(p.X,p.Z).Length()-Site.ParasolRadius)<.001f)>=10)return true;  // ↳ Die zehn Enden der Stoffbahnen erreichen den vorgesehenen Dachradius.
        }  // ↳ Ende der Prüfung am sichtbaren Dach.
        return false;  // ↳ Ein Mast ohne Dach erfüllt die Abnahme nicht.
    }  // ↳ Ende der Standortprüfung.
}  // ↳ Ende der zusätzlichen Sichtprüfung.
public static partial class Architecture  // ↳ Die Prüfung liest die tatsächlich für die Terrassenstauden erzeugten Flächen vor dem Hochladen.
{  // ↳ Der Geometrievergleich arbeitet nur mit dem Beet, getrennt von Stühlen und Schirm.
    internal static (int Petals,float Tip,int Near,int Middle,int Far,float MiddleArea,float FarArea) BorderLevels(int season)=>new Builder().BorderAreas(season);  // ↳ Jede Jahreszeit beginnt mit demselben Startwert.
    sealed partial class Builder  // ↳ Die bestehenden Indexlisten des Beets direkt messen.
    {  // ↳ Für die Prüfung werden weder zusätzliche Materialien noch ein weiterer Zeichendurchgang benötigt.
        public (int,float,int,int,int,float,float) BorderAreas(int season){  // ↳ Form, Dreiecke und belegte Fläche ergeben getrennte Prüfkriterien.
            TerraceFlowers(season);var batch=surfaces[Coat.Herb];  // ↳ Ohne Pfosten und Holzleisten, aber einschließlich aller Blätter.
            float Area(List<int> indices){  // ↳ Summe der räumlichen Dreiecksflächen, keine Schätzung der sichtbaren Bildpunkte.
                float sum=0;var p=batch.position;  // ↳ Alle drei Stufen verwenden genau denselben Punktvorrat.
                for(int i=0;i<indices.Count;i+=3){  // ↳ Die Zugriffe erkennen auch fehlerhafte Verweise außerhalb des Modells.
                    var a=p[indices[i]];var b=p[indices[i+1]];var c=p[indices[i+2]];  // ↳ Originalpunkte statt angenäherter Blattausdehnung einsetzen.
                    sum+=(b-a).Cross(c-a).Length()*.5f;  // ↳ Das halbe Kreuzprodukt liefert den Flächeninhalt.
                }  // ↳ Ende der Summierung einer Stufe.
                return sum;  // ↳ Beide vereinfachten Stufen sind unabhängig von der Kamera messbar.
            }  // ↳ Ende der Flächenrechnung.
            return(batch.uv.Count(v=>v.Y>=2)/15,batch.position.Max(p=>p.Y),batch.indices.Count/3,batch.far.Count/3,batch.silhouette.Count/3,  // ↳ Jedes Kronblatt besteht aus fünf Reihen mit je drei Punkten.
                Area(batch.far),Area(batch.silhouette));  // ↳ Die mittlere Darstellung muss mehr von den breiten Blättern erhalten als die weiteste.
        }  // ↳ Ende der Geometrieprobe.
    }  // ↳ Ende des Prüfzugriffs auf den Modellbau.
}  // ↳ Ende der Auswertung der Stauden.
public static partial class Architecture{  // ↳ Bestimmt die Holzflächen anhand des tatsächlich verwendeten Lacks.
    internal static Material BoardFinish=>Material(Coat.Joinery);  // ↳ Gemeinsam genutztes Material einschließlich Normalen und Rauheit.
}  // ↳ Belässt die Zuordnung der Materialgruppen am Modell.
public partial class Main{  // ↳ Prüft das Gestaltungswerkzeug direkt am gedrehten Tisch.
    static (Vector2 Uv,Color Tone)[] BoardSurface(Mesh mesh,Vector3 centre,bool top=false){  // ↳ Verfolgt die Brettflächen unabhängig von der Reihenfolge der übrigen Möbel.
        var sample=new List<(Vector2,Color)>();  // ↳ Enthält auch die Stirnseiten und Fasen der Bretter.
        for(int i=0;i<mesh.GetSurfaceCount();i++){  // ↳ Holt nur die tatsächlich gerenderte Materialgruppe.
            if(mesh.SurfaceGetMaterial(i)!=Architecture.BoardFinish)continue;  // ↳ Lässt Metall, Teller und Stoff aus.
            using var a=mesh.SurfaceGetArrays(i);var points=a[(int)Mesh.ArrayType.Vertex].AsVector3Array();  // ↳ Vermisst den Abstand zur Möbelmitte.
            var uv=a[(int)Mesh.ArrayType.TexUV].AsVector2Array();var tint=a[(int)Mesh.ArrayType.Color].AsColorArray();  // ↳ Lasur und Holzbild bilden gemeinsam die sichtbare Oberfläche.
            for(int k=0;k<points.Length;k++){  // ↳ Unterscheidet Tisch und Stühle auf derselben Terrasse.
                var p=points[k]-centre;float r=new Vector2(p.X,p.Z).Length();  // ↳ Die Drehung ändert den Abstand zur eigenen Mitte nicht.
                if(!top&&centre!=Vector3.Zero&&points[k].DistanceTo(Architecture.TerraceTable+Vector3.Up*.726f)<.55f)continue;  // ↳ Trennt benachbarte Tischränder von der Lehne.
                if(top?r<.55f&&p.Y is >.70f and <.75f:r<.39f&&p.Y is >.42f and <.88f)sample.Add((uv[k],tint[k]));  // ↳ Erfasst Platte oder Sitz einschließlich Lehne.
            }  // ↳ Verwendet durchgehend dieselbe Reihenfolge innerhalb jedes Möbelstücks.
        }  // ↳ Keine angenommene Nummer für die Holzgruppe.
        return sample.ToArray();  // ↳ Vergleicht später auch die Anzahl der Ecken.
    }  // ↳ Ende der Messung am Modell.
    void BoardJoints(Mesh chair){  // ↳ Vermisst die Berührungen im tatsächlich gebauten Einzelstuhl.
        var ends=new List<Vector3>();  // ↳ Sammelt die Endkappen der Metallteile.
        for(int i=0;i<chair.GetSurfaceCount();i++){  // ↳ Am frei stehenden Stück fehlen die Beschläge anderer Stühle.
            if(chair.SurfaceGetMaterial(i)==Architecture.BoardFinish)continue;  // ↳ Das Brett darf seinen eigenen Kontakt nicht bestätigen.
            using var data=chair.SurfaceGetArrays(i);ends.AddRange(data[(int)Mesh.ArrayType.Vertex].AsVector3Array());  // ↳ Liest die sichtbaren Punkte statt einer zweiten Sollzeichnung.
        }  // ↳ Beide Gestellseiten liegen im lokalen Raum des Stuhls vor.
        bool Cap(Vector3 at)=>ends.Any(p=>p.DistanceSquaredTo(at)<.00000025f);  // ↳ Halber Millimeter Toleranz um die jeweilige Anschlussmitte.
        foreach(int side in new[]{-1,1}){  // ↳ Erfasst die erhöhte Vorderkante ebenso wie die hintere Sitzkante.
            foreach(float z in new[]{-.17f,.18f})Must(Cap(new(.211f*side,.429f,z))&&Cap(new(.211f*side,.446f,z)),"Sitzbeschlag verbindet Rohr und äußeres Holz");  // ↳ Das Rohr endet oben bei etwa 435 mm, die Latte beginnt bei 445 mm.
            for(int i=0;i<4;i++){  // ↳ Prüft die vier zurückgeneigten Bretter der Lehne.
                var pin=new Vector3(.211f*side,.607f+i*.075f,-.181f-i*.0165f);  // ↳ Nimmt die Brettmitte am jeweiligen Seitenholm.
                Must(Cap(pin-Vector3.Back*.026f)&&Cap(pin+Vector3.Back*.014f),"Lehnenstift vom Rohr bis zum Kopf");  // ↳ Ein lose vor dem Brett gezeichneter Kopf reicht nicht.
            }  // ↳ Alle acht Stifte müssen auf beiden Seiten anschließen.
        }  // ↳ Ende der Prüfung der Beschläge.
    }  // ↳ Der Prüfaufbau fügt keine zusätzlichen Modelle ein.
    IEnumerable<int> GrainChecks(){  // ↳ Vergleicht beide Sitzplätze und die Platte zwischen Sonne, Terrasse und Wiese.
        phase="Holzbild";var farm=Valley.Create(263);farm.F.Money=500;int id=farm.F.Next;  // ↳ Erzeugt einen unabhängigen Hof für den Ortswechsel.
        farm.F.Weather="sun";farm.F.Minutes=720;  // ↳ Gleiche Mittagssonne für die Bildpaare.
        Must(farm.Build("terrace",new(3,-4),1).Ok&&farm.Build("path",new(0,0)).Ok&&farm.Build("path",new(1,0)).Ok&&farm.Build("terrace",new(-7,6)).Ok,"Zwei gleiche Gruppen für die Holzprobe");  // ↳ Die zweite Gruppe behält das Katalogmodell.
        LoadWorld(farm);Paused=true;Open("");yield return 0;yield return 0;  // ↳ Wartet auf das tatsächlich angezeigte Modell.
        Site Table()=>V.By(id)!;var original=World.ChairMesh(id+3);  // ↳ Folgt nach dem Laden wieder dem richtigen Tisch.
        var deck=Architecture.TerraceTable;var right=deck+new Vector3(Architecture.OtherChair.X,0,Architecture.OtherChair.Y);  // ↳ Der Nachbarstuhl bleibt bei beiden Umzügen stehen.
        var left=deck+new Vector3(Architecture.TerraceChair.X,0,Architecture.TerraceChair.Y);  // ↳ Verfolgt die zuerst lasierte Sitzfläche.
        var neighbour=BoardSurface(original,right);var plate=BoardSurface(original,deck,true);  // ↳ Behält die Oberfläche der Ausgangsgruppe.
        InspectPiece(id,1,false);yield return 0;Hit("Stuhl gestalten");yield return 0;Hit("Lasur Fjord");yield return 0;yield return 0;  // ↳ Färbt nur den ersten Sitz über die Einzelkarte.
        var preview=World.ChairMesh(id);CheckChairMesh(original,preview,1,true);  // ↳ Die neue Lasur muss die bisherigen Texturkoordinaten nutzen.
        var varnish=(ShaderMaterial)Architecture.BoardFinish;  // ↳ Prüft dieselben Werkstoffkarten für unberührtes und neu lasiertes Holz.
        Must(varnish.GetShaderParameter("joinery").AsBool(),"Faser längs zum Brett und ortsfeste Patina am Holz");  // ↳ Die fein gemaserte Holzaufnahme benötigt die umgekehrte Achsenfolge.
        foreach(string map in new[]{"layer_colour","layer_normal","layer_rough","patina_colour","patina_normal","patina_rough"})Must(varnish.GetShaderParameter(map).AsGodotObject() is Texture2D,"Holzkarte fehlt · "+map);  // ↳ Farbe allein darf Maserung und Glanz nicht ersetzen.
        var colour=BoardSurface(preview,left);  // ↳ Vergleicht die Vorschau nach dem tatsächlichen Bezahlen.
        Hit("Stuhl beauftragen");yield return 0;Open("");yield return 0;  // ↳ Schließt das Farbfenster und prüft das gebaute Stück.
        Must(colour.Length>700&&plate.Length>700&&neighbour.Length==colour.Length&&BoardSurface(World.ChairMesh(id),left).SequenceEqual(colour),$"Vollständiges Holzbild nach Auftrag · {colour.Length}, {plate.Length}, {neighbour.Length}");  // ↳ Schützt vor leeren oder falsch ausgewählten Flächen.
        foreach(int part in new[]{1,ChairFinish.Table}){  // ↳ Beide Stücke an genau derselben Stelle und unter derselben Drehung prüfen.
            bool top=part==ChairFinish.Table;var kind=ChairFinish.Kind(part);  // ↳ Wählt das passende freistehende Modell.
            var target=new Site(0,kind,new(0,3),0,0){Pivot=new(27,53),Skew=23};  // ↳ Wählt eine schräge Lage abseits des Meterrasters.
            Must(V.PlaceGardenFurniture(Table(),part,target).Ok,"Frei stellen für die Holzprobe");  // ↳ Verwendet die reguläre Platzprüfung.
            LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));Paused=true;Open("");yield return 0;yield return 0;  // ↳ Lädt mit dem noch freien Möbelstück.
            var piece=V.FurnitureLocation(Table(),part);var free=World.ChairMesh(piece.Id);  // ↳ Misst die nach dem Laden sichtbare Fläche.
            if(!top)BoardJoints(free);  // ↳ Prüft die Anschlüsse nach Drehung und Laden.
            if(pictures){  // ↳ Nahansicht ohne Menü nur im Bildlauf.
                SwitchPhoto();World.FaceChair(Table(),part,top?ChairPart.Platte:ChairPart.Sitzfläche,true);World.Camera(V,0,true);  // ↳ Benutzt die echte Gestaltungskamera für das gewählte Teil.
                yield return 0;yield return 0;Shot(top?"holz-tisch":"holz-stuhl");SwitchPhoto();  // ↳ Zeigt Maserung und Beschläge unter direktem Licht.
            }  // ↳ Die reine Spielprobe benötigt keine Bilddatei.
            Must(BoardSurface(World.ChairMesh(id),right).SequenceEqual(neighbour),"Gleiches Holz am Nachbarstuhl nach Wegstellen von "+kind);  // ↳ Andere Brettzahlen dürfen das Muster nicht verschieben.
            Must(piece.Degrees==23&&BoardSurface(free,Vector3.Zero,top).SequenceEqual(top?plate:colour),"Gleiche Lasur und Maserung auf der Wiese für "+kind);  // ↳ Prüft jeden Holzpunkt des versetzten Stücks.
            World.Focus(WorldView.Locate(piece),18);World.Camera(V,0,true);yield return 0;  // ↳ Wechselt aus der Nähe in die Übersicht.
            World.FaceChair(Table(),part,top?ChairPart.Platte:ChairPart.Sitzfläche,true);World.Camera(V,0,true);yield return 0;  // ↳ Erneute Nahsicht mit der tatsächlichen Gestaltungskamera.
            Must(World.ChairMesh(piece.Id)==free&&BoardSurface(free,Vector3.Zero,top).SequenceEqual(top?plate:colour),"Unverändertes Holz nach Entfernungswechsel");  // ↳ Der Abstand allein darf das Modell nicht ersetzen.
            InspectPiece(id,part,false);yield return 0;Hit(top?"Zurückstellen":"Zum Tisch");yield return 0;yield return 0;  // ↳ Der echte Rückweg unterscheidet Tisch und Stuhl.
            Must(V.FurnitureLocation(Table(),part)==Table()&&BoardSurface(World.ChairMesh(id),left).SequenceEqual(colour)&&BoardSurface(World.ChairMesh(id),deck,true).SequenceEqual(plate),"Brettflächen nach Rückkehr");  // ↳ Nach dem Zurückstellen bleiben beide Holzstrukturen erhalten.
            Must(BoardSurface(World.ChairMesh(id+3),right).SequenceEqual(neighbour)&&World.ChairMesh(id+3)==original,"Vergleichsterrasse mit ursprünglichem Material");  // ↳ Verhindert Einfärben des Katalogmodells.
        }  // ↳ Beide Umzüge geprüft.
        GD.Print("OK MÖBELMASERUNG · Stuhllasur, Beschläge, Nachbarstuhl, Tischplatte, Wiese bei 23°, Laden, Nahsicht und Rückkehr");  // ↳ Belegt die am Spielmodell verglichenen Flächen.
    }  // ↳ Ende der Holzprobe.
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
    void CheckParasolMesh(Mesh original,Mesh painted,bool cloth,string mask="1010101010",Vector3? origin=null){  // ↳ Misst die geänderten Dreiecke am echten Modell unabhängig von der Preisberechnung.
        var centre=origin??Architecture.TerraceTable;  // ↳ Auf der Wiese liegt der Mast im Modellursprung, am Tisch auf der Pflasterplatte.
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
                var mid=(points[u]+points[v]+points[w])/3-centre;  // ↳ Bestimmt die Lage zum Mittelpunkt des Schirms.
                int strip=(int)Mathf.Floor(Mathf.PosMod(Mathf.Atan2(mid.Z,mid.X),Mathf.Tau)*10/Mathf.Tau);  // ↳ Jede zweite Stoffbahn hat den hellen Kontrastton.
                Must(cloth?mid.Y>1.86f&&mask[strip]=='1':mid.Y>=.089f&&mid.Y<=2.421f&&new Vector2(mid.X,mid.Z).Length()<.025f,"Farbe außerhalb des gewählten Schirmteils");  // ↳ Erkennt auch Änderungen an Sitzlatten oder Streben.
                if(cloth){  // ↳ Unterscheidet Stoffdach und Volant unabhängig von der Auswahl im Fenster.
                    var p=points[u]-centre;var q=points[v]-centre;var r=points[w]-centre;  // ↳ Rechnet relativ zur jeweiligen Mastmitte.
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
        var chair=(WorldView.PieceCentre(Table(),2) with{Y=0})-facing.Z*.04f;  // ↳ Der Sitz liegt leicht hinter der Brettmitte.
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
        Must(WorldView.PieceCentre(Table(),2).DistanceTo(centre)<.001f&&(frame*Architecture.ChairFrame(pair,2)).Z.Dot(facing.Z)>.9999f,"Sitzmitte und Drehung in Weltkoordinaten");  // ↳ Keine Vertauschung von Achsen oder Vorzeichen.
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
    static Color[] Tones(Mesh mesh,Vector3 centre){  // ↳ Erfasst die tatsächlichen Farben der Sitzlatten über dem Metallrahmen.
        var colours=new List<Color>();  // ↳ Beide Modelle verwenden dieselbe Reihenfolge der Latten.
        for(int i=0;i<mesh.GetSurfaceCount();i++){  // ↳ Ein einzelner Sitz und die ganze Terrasse haben verschieden viele Materialgruppen.
            using var arrays=mesh.SurfaceGetArrays(i);var points=arrays[(int)Mesh.ArrayType.Vertex].AsVector3Array();  // ↳ Liest dieselben sichtbaren Netze wie die übrige Farbprüfung.
            var tones=arrays[(int)Mesh.ArrayType.Color].AsColorArray();  // ↳ Die Lasur ist an den Eckpunkten der Bretter gespeichert.
            for(int j=0;j<points.Length;j++){  // ↳ Der eng begrenzte Höhenbereich schließt Beine, Lehne und Tisch aus.
                var p=points[j]-centre;if(p.Y is >.444f and <.48f&&new Vector2(p.X,p.Z).Length()<.36f)colours.Add(tones[j]);  // ↳ Der Sitz bleibt auch nach seiner Drehung innerhalb dieses Kreises.
            }  // ↳ Ende der Punktprüfung.
        }  // ↳ Ende des Materialvergleichs.
        return colours.ToArray();  // ↳ Die vollständige Farbfolge deckt auch einzelne veränderte Latten auf.
    }  // ↳ Ende der sichtbaren Farbprüfung.
    IEnumerable<int> GardenChairChecks(int id){  // ↳ Derselbe benannte Stuhl wandert vom gedrehten Tisch auf die Wiese und zurück.
        phase="Gartenstuhl";Paused=true;V.S.Body=V.S.Body with{Fatigue=40};  // ↳ Die nachfolgende Erholung wird wirklich benötigt.
        Site Table()=>V.By(id)!;Site Seat()=>V.FurnitureLocation(Table(),1);  // ↳ Nach jeder Bestätigung und jedem Laden den aktuellen Stand abfragen.
        var table=Table();var neighbour=V.By(id+3)!;var mark=V.MarkOf(id,1)??throw new InvalidOperationException("Sitz ohne Kennzeichen");  // ↳ Nutzt die beiden vorhandenen Terrassen und die rote Raute der Namensprobe.
        int count=V.S.Sites.Count;decimal cash=V.F.Money,cost=V.F.Log.Cost;var initial=ValleyStore.Encode(V);  // ↳ Der Stuhl ist bereits bezahlt.
        Must(mark.Name=="Bienenruh"&&table.ChairColours.SeatOne==0x684736&&Seat()==table&&Desk.Text==120,"Benannter brauner Stuhl am Tisch");  // ↳ Die Probe setzt den vollständigen vorherigen Farb- und Namensweg voraus.
        Vector3 Local(int number){var p=Architecture.ChairOffset(table.ChairColours,number);return Architecture.TerraceTable+new Vector3(p.X,0,p.Y);}  // ↳ Verwendet die beiden ursprünglichen Mittelpunkte am Tisch.
        var left=Local(1);var right=Local(2);var paint=Tones(World.ChairMesh(id),left);var otherPaint=Tones(World.ChairMesh(id),right);  // ↳ Vergleicht vor und nach dem Herausnehmen dieselben Flächen.
        Must(paint.Length>90&&otherPaint.Length==paint.Length&&!paint.SequenceEqual(otherPaint),"Zwei unterscheidbare Sitzflächen");  // ↳ Leere oder identische Referenzen dürfen den Vergleich nicht bestehen.
        void CheckOrigin(int? garden){  // ↳ Eine einzige Ortsverknüpfung darf sich ändern.
            Must(Table()==(table with{Chairs=table.ChairColours.WithGarden(1,garden)})&&V.By(id+3)==neighbour&&V.FurnitureLocation(Table(),2)==Table(),"Andere Stühle, Schirm und Farben unverändert");  // ↳ Auch der zweite Tisch muss unverändert bleiben.
            Must(V.MarkOf(id,1)==mark&&V.S.Sites.Count==count+(garden.HasValue?1:0)&&V.F.Money==cash&&V.F.Log.Cost==cost,"Kennzeichen, Anzahl und Kasse");  // ↳ Kein Kauf und kein zusätzliches Möbel beim Umstellen.
            if(garden is int key)Must(Seat().Id==key&&V.FurnitureOwner(key) is {} owner&&owner.Table==Table()&&owner.Number==1,"Eindeutige Verbindung in beiden Richtungen");  // ↳ Die Weltkennung darf nie zum Nachbarstuhl wechseln.
        }  // ↳ Ende der gemeinsamen Bestandsprüfung.
        void Aim(Vector3 centre,float distance,float angle=0){  // ↳ Ruft eine reproduzierbare freie Kamera ohne Änderung der Entscheidung auf.
            World.Focus(centre,distance);World.Pitch=.85f;World.Yaw=angle;World.Camera(V,0,true);  // ↳ Dieselbe Projektion gilt für Modell und Mauspunkt.
        }  // ↳ Ein Bild später sind auch die Trefferflächen erneuert.
        IEnumerable<int> PickSeat(){  // ↳ Wählt den Sitz genau an seinem jeweiligen Modell aus.
            Open("");Aim(WorldView.Locate(Seat()),9,-Mathf.DegToRad(Seat().Degrees));yield return 0;yield return 0;  // ↳ Der zweite Aufruf zielt bereits auf die Wiese.
            var p=World.PiecePoint(Table(),1);Must(GetViewport().GetVisibleRect().HasPoint(p)&&!Ui.Covered(p),"Erreichbare Sitzfläche");  // ↳ Kein Klick durch ein Fenster.
            BrushEvent(p,true);yield return 0;BrushEvent(p,false);yield return 0;yield return 0;  // ↳ Spielwelt und Einzelkarte bestimmen die Auswahl.
            Must(Panel=="info"&&Selected==id&&TerracePart==1&&Ui.HasAction("Frei stellen")&&Ui.HasAction("Zum Tisch")==(Seat()!=Table()),"Richtige Einzelkarte am jeweiligen Ort");Ui.AuditFaces();  // ↳ Nur der ausgelagerte Sitz kann zurückgestellt werden.
        }  // ↳ Ende der direkten Mauswahl.
        IEnumerable<int> Begin(){  // ↳ Die echte Schaltfläche eröffnet den Bauentwurf ohne neuen Kauf.
            foreach(int f in BrushClick("Frei stellen"))yield return f;  // ↳ Benutzt die aktive Stuhlkarte.
            Must(Tool=="build"&&Panel=="build"&&FreeLocation&&Plan=="chair","Freie Platzierung des vorhandenen Stuhls");  // ↳ Der Bauplan gehört nur diesem Stuhl.
            Aim(new(.75f,0,2.2f),12);yield return 0;yield return 0;  // ↳ Bezieht Weg und freie Wiese in denselben Bildausschnitt ein.
        }  // ↳ Ende des Werkzeugeinstiegs.
        Vector2 Ground(int x,int z){  // ↳ Ermittelt den Zeigerort für eine Position in Zentimetern.
            var p=World.Eye.UnprojectPosition(World.OnGround(new(x/100f,0,z/100f)));  // ↳ Bezieht die tatsächliche Höhe ein.
            Must(GetViewport().GetVisibleRect().HasPoint(p)&&!Ui.Covered(p),"Sichtbares Ziel auf der Wiese · "+p);return p;  // ↳ Keine Bedienfläche darf den Boden verdecken.
        }  // ↳ Ende der Projektion.
        void Preview(int x,int z,int angle,bool valid){  // ↳ Vorschaufarbe, Entwurfsdaten und Fachprüfung müssen übereinstimmen.
            var q=FinePoint.Split(x,z);Must(Anchor==q.Cell&&Pivot==q.Point&&Bearing==angle,"Zentimetermitte und Ausrichtung");  // ↳ Kein Zurückspringen zum Raster.
            var check=V.SurveyGardenFurniture(Table(),1,Proposed(q.Cell));  // ↳ Liest den unverbindlichen Entwurf aus dem tatsächlich aktiven Werkzeug.
            Must(check.Ok==valid&&Ui.HasAction("Platzieren")==valid&&World.StandPreviewAt(x,z,valid),"Vorschau des Gartenstuhls · "+check.Message);  // ↳ Rot bei Überdeckung und grün nur bei freiem Platz.
            if(!valid)Must(Ui.Locked("Platzieren")&&Ui.BlockReason("Platzieren").Contains(check.Message)&&check.Message.Contains("Überschneidung"),"Weg als belegte Fläche erklärt");  // ↳ Eine allgemeine Sperre ohne die konkrete Kollision reicht nicht.
        }  // ↳ Ende des Angebotsvergleichs.
        foreach(int f in PickSeat())yield return f;  // ↳ Der erste Griff erfolgt an der Terrasse.
        foreach(int f in Begin())yield return f;  // ↳ Die unerlaubte Wegfläche zuerst prüfen.
        var path=Ground(50,50);BrushEvent(path,true);BrushEvent(path,false);yield return 0;yield return 0;  // ↳ Beide Wegstücke liegen schon seit dem Aufbau auf dem Hof.
        Ui.Widget<HSlider>("bearing").Value=14;yield return 0;yield return 0;Preview(50,50,14,false);  // ↳ Auch ein gedrehter Stuhl bleibt auf dem Weg gesperrt.
        var meadow=Ground(27,353);BrushEvent(meadow,true);BrushEvent(meadow,false);yield return 0;yield return 0;Preview(27,353,14,true);  // ↳ Ein gültiger Folgeklick ersetzt den gesperrten Vorschlag.
        foreach(int f in BrushClick("Stuhlplatz abbrechen"))yield return f;  // ↳ Die Rückkehr darf weder Kennung noch Baustelle hinterlassen.
        Must(Panel=="info"&&TerracePart==1&&Selected==id&&initial.SequenceEqual(ValleyStore.Encode(V)),"Abbruch zurück zum unveränderten Sitz");  // ↳ Auch die nächste freie Nummer bleibt unverbraucht.
        foreach(int f in Begin())yield return f;  // ↳ Jetzt wird der gleiche Platz tatsächlich bestätigt.
        meadow=Ground(27,353);BrushEvent(meadow,true);BrushEvent(meadow,false);yield return 0;  // ↳ Wählt die freie Position erneut.
        Ui.Widget<HSlider>("bearing").Value=14;yield return 0;yield return 0;Preview(27,353,14,true);  // ↳ Zeigt den erneuten Winkel vor der Freigabe.
        foreach(int f in BrushClick("Platzieren"))yield return f;  // ↳ Erst hier erhält der Standort eine eigene Kennung.
        int key=Seat().Id;CheckOrigin(key);Must(Seat() is {Kind:"chair",At:{X:0,Z:3},Pivot:{X:27,Z:53},Degrees:14}&&Ui.HasAction("Zum Tisch"),"Stuhl in der Wiese");  // ↳ Der tatsächliche Ort enthält die freien Zentimeter und den Winkel.
        foreach(int f in Begin())yield return f;  // ↳ Die zweite freie Lage muss dieselbe Kennung behalten.
        Must(Anchor==Seat().At&&Pivot==Seat().Pivot&&Bearing==14,"Vorhandene Ausrichtung beim Versetzen");  // ↳ Der Griff beginnt am aktuellen Ort.
        var grip=Ground(39,358);var end=Ground(143,353);BrushEvent(grip,true);BrushEvent(end);yield return 0;  // ↳ Zwölf Zentimeter rechts und fünf Zentimeter vor der Mitte greifen.
        Preview(131,348,14,true);BrushEvent(end,false);yield return 0;yield return 0;  // ↳ Die neue Mitte folgt dem Zeiger mit unverändertem Versatz.
        Ui.Widget<HSlider>("bearing").Value=23;yield return 0;yield return 0;Preview(131,348,23,true);  // ↳ Die nachträgliche Drehung behält den benannten Standort.
        foreach(int f in BrushClick("Platzieren"))yield return f;  // ↳ Bestätigt das Umstellen ohne einen zweiten Stuhl zu erzeugen.
        var moved=Seat();CheckOrigin(key);Must(moved is {At:{X:1,Z:3},Pivot:{X:31,Z:48},Degrees:23}&&moved.Door==new Cell(0,4),"Gedrehter Standort mit eigenem Zugang");  // ↳ Der Eingang liegt vor der neuen Sitzfläche.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));Paused=true;yield return 0;yield return 0;  // ↳ Baut Tisch und Sitz aus dem echten Spielstand neu auf.
        CheckOrigin(key);Must(Seat()==moved&&V.Map.Find(V.Player.At,moved.Door) is {Count:>0},"Freier Weg nach Laden");  // ↳ Der Sitz ist vom aktuellen Standort der Figur aus erreichbar.
        Aim(WorldView.Locate(Table()),9,-Mathf.DegToRad(Table().Degrees));yield return 0;yield return 0;  // ↳ Untersucht zuerst die zurückgelassene Terrasse.
        var oldPoint=World.Eye.UnprojectPosition(World.OnGround(WorldView.PieceCentre(table,1))+Vector3.Up*Architecture.TerraceSeatTop);  // ↳ Derselbe Weltpunkt wie beim ersten Griff.
        Must(World.PieceAt(Table(),oldPoint)!=1&&World.PieceAt(Table(),World.PiecePoint(Table(),2))==2,"Nur der andere Stuhl ist am Tisch anklickbar");  // ↳ Weder ein unsichtbarer Rest noch der Verlust beider Plätze ist zulässig.
        foreach(int f in PickSeat())yield return f;  // ↳ Trifft jetzt das einzeln gerenderte Modell mit der linken Maustaste.
        Must(World.PiecePoint(Table(),1).DistanceTo(World.PiecePoint(moved,1))<.1f&&Ui.ReadingMark==mark&&Ui.ReadingSite==key,"Kennzeichen am tatsächlichen Sitzplatz");  // ↳ Verbindet die Karte mit dem Standort und den Namen mit der Terrasse.
        var remaining=World.ChairMesh(id);  // ↳ Bei einem Farbversuch am freien Sitz bleibt die restliche Terrasse unverändert.
        Must(Tones(remaining,left).Length==0&&Tones(remaining,right).SequenceEqual(otherPaint)&&Tones(World.ChairMesh(key),Vector3.Zero).SequenceEqual(paint),"Nur die bemalten Sitzlatten des ersten Stuhls sind umgezogen");  // ↳ Unterscheidet eine richtige Zuordnung von einem ungefärbten Ersatzmodell.
        foreach(int f in BrushClick("Stuhl gestalten"))yield return f;  // ↳ Die Farbvorschau folgt dem tatsächlich angeklickten Modell.
        Hit("Lasur Fjord");yield return 0;yield return 0;  // ↳ Prüft die alternative Farbe ohne sie zu kaufen.
        Must(World.ChairMesh(id)==remaining&&!Tones(World.ChairMesh(key),Vector3.Zero).SequenceEqual(paint),"Nur der freie Sitz zeigt die Probe");  // ↳ Kein Anstrich am Tisch oder an der Nachbarposition.
        Hit("Lasur abbrechen");yield return 0;yield return 0;CheckOrigin(key);  // ↳ Die bezahlte Farbe muss wieder sichtbar werden.
        Must(Tones(World.ChairMesh(key),Vector3.Zero).SequenceEqual(paint),"Ursprünglicher Sitzton nach Abbruch");  // ↳ Vergleicht das sichtbare Material statt allein die gespeicherte Farbnummer.
        var prior=ValleyStore.Encode(V);  // ↳ Der gesamte Farbversuch muss ohne Buchung bleiben.
        IEnumerable<int> PickPaintTarget(int number){  // ↳ Benutzt auch nach dem automatischen Kameraschwenk die tatsächliche Sitzfläche.
            World.Camera(V,0,true);yield return 0;yield return 0;var pixel=World.PiecePoint(Table(),number);  // ↳ Nur die Blickbewegung abschließen, kein eigenes Ziel einstellen.
            Must(GetViewport().GetVisibleRect().HasPoint(pixel)&&!Ui.Covered(pixel),"Freies Pipettenziel · "+number+" · "+pixel);  // ↳ Ein verdecktes oder außerhalb des Bilds liegendes Ziel gilt nicht als erreichbar.
            BrushEvent(pixel,true);yield return 0;BrushEvent(pixel,false);yield return 0;yield return 0;  // ↳ Wählt den jeweiligen Stuhl über den realen Weltklick.
            Must(Panel=="info"&&Selected==id&&TerracePart==number&&Ui.HasAction("Stuhl gestalten"),"Einzelkarte nach Pipettenwahl · "+number);  // ↳ Beide Standorte gehören zur richtigen Terrasse.
        }  // ↳ Ende der Auswahl über den Bildschirm.
        void FocusOnGardenSeat(){  // ↳ Nach Zielklick und Abbruch muss der Gartenstuhl im Mittelpunkt bleiben.
            var centre=WorldView.Locate(moved);  // ↳ Verwendet den gespeicherten Stellplatz statt eines aus der Kamera abgeleiteten Sollwerts.
            Must(Selected==id&&TerracePart==1&&Panel=="info"&&World.Distance==5&&Math.Abs(World.Target.X-centre.X)<.01f&&Math.Abs(World.Target.Z-centre.Z)<.01f,"Kamera am freien Pipettenziel · "+World.Target+" · "+World.Distance);  // ↳ Der Blick darf nicht zum Tisch zurückspringen.
        }  // ↳ Ende des Standortvergleichs.
        Open("");Aim(WorldView.Locate(Table()),9,-Mathf.DegToRad(Table().Degrees));  // ↳ Beginnt die Probe bewusst beim anderen Stuhl am Tisch.
        foreach(int f in PickPaintTarget(2))yield return f;  // ↳ Die bezahlte Honiglasur bleibt zunächst erhalten.
        foreach(int f in BrushClick("Stuhl gestalten"))yield return f;  // ↳ Erst die Einzelkarte öffnet die Farbpalette.
        foreach(int f in BrushClick("Lasur Kreide"))yield return f;  // ↳ Verwendet eine deutlich andere, noch nicht bezahlte Mischung.
        foreach(int f in BrushClick("Lasur aufnehmen"))yield return f;  // ↳ Die Pipette merkt den Entwurf statt der ursprünglichen Lasur.
        foreach(int f in BrushClick("Pipettenziel"))yield return f;  // ↳ Die Spielkamera muss den getrennten Standort selbst finden.
        Must(TerracePart==2&&!Tones(World.ChairMesh(id),right).SequenceEqual(otherPaint)&&Tones(World.ChairMesh(key),Vector3.Zero).SequenceEqual(paint),"Zielansicht ohne Übertragung");  // ↳ Die Vorschau betrifft bis zum Zielklick nur die Quelle.
        foreach(int f in PickPaintTarget(1))yield return f;  // ↳ Wählt den frei aufgestellten Sitz aus der Zielansicht.
        FocusOnGardenSeat();CheckOrigin(key);  // ↳ Nach dem Schließen der ersten Vorschau gilt die neue Einzelkarte.
        foreach(int f in BrushClick("Stuhl gestalten"))yield return f;  // ↳ Die mitgenommene Probe wartet auf Freigabe.
        Must(Ui.HasAction("Lasur übertragen")&&Tones(World.ChairMesh(id),right).SequenceEqual(otherPaint)&&Tones(World.ChairMesh(key),Vector3.Zero).SequenceEqual(paint),"Beide Sitzfarben vor Übertragung unverändert");  // ↳ Beim Wechsel bleibt nur die Pipette erhalten.
        foreach(int f in BrushClick("Lasur übertragen"))yield return f;yield return 0;  // ↳ Zeigt die Vorschau ausschließlich am freistehenden Sitz.
        using(var sample=Architecture.PaintedChair(Table().ChairColours with{SeatOne=0xe6dac4},1)){  // ↳ Das Vergleichsmodell verwendet die Kreidelasur und die Maserung des ersten Stuhls.
            Must(Ui.HasAction("Stuhl beauftragen")&&Tones(World.ChairMesh(key),Vector3.Zero).SequenceEqual(Tones(sample,Vector3.Zero))&&Tones(World.ChairMesh(id),right).SequenceEqual(otherPaint),"Nur der freie Sitz zeigt die übertragene Kreidelasur");  // ↳ Eine beliebige Farbänderung genügt nicht.
        }  // ↳ Das Vergleichsmodell wurde nie Teil der Spielwelt.
        foreach(int f in BrushClick("Lasur abbrechen"))yield return f;yield return 0;  // ↳ Verwirft nur den Entwurf am Ziel.
        FocusOnGardenSeat();CheckOrigin(key);  // ↳ Der Rückweg endet bei der aktuellen Einzelkarte auf der Wiese.
        Must(prior.SequenceEqual(ValleyStore.Encode(V))&&Tones(World.ChairMesh(key),Vector3.Zero).SequenceEqual(paint)&&Tones(World.ChairMesh(id),right).SequenceEqual(otherPaint),"Abbruch erhält beide Farben und den gesamten Hof");  // ↳ Keine Farbkosten oder verdeckten Änderungen.
        GD.Print("OK GARTENPIPETTE 3D · Tischstuhl zur Wiese, Zielkamera, Kreidelasur, ausdrückliche Übertragung und Abbruch ohne Zahlung");  // ↳ Erst nach der Rückkehr zum Ziel und dem Vergleich aller Daten melden.
        string Label(Site place)=>place.Kind=="terrace"?$"Treffer {mark.Name} · links · {place.At.X}, {place.At.Z} m":$"Treffer {mark.Name} · links · {place.X:0.00} / {place.Z:0.00} m";  // ↳ Im Garten gehört die Zentimeterposition zum Sitz.
        IEnumerable<int> Search(Site place,Site previous){  // ↳ Die zweite Suche erfasst auch eine veraltete Zuordnung nach dem Zurückstellen.
            Open("find");yield return 0;var edit=Ui.Widget<LineEdit>("global");  // ↳ Verwendet die sichtbare Hofsuche.
            edit.GrabFocus();edit.Text=mark.Name;edit.EmitSignal(LineEdit.SignalName.TextChanged,mark.Name);yield return 0;  // ↳ Sucht nach der schon zuvor bezahlten und benannten Sitzfläche.
            Must(Ui.HasAction(Label(place))&&!Ui.HasAction(Label(previous)),"Ein aktueller Treffer für "+mark.Name);  // ↳ Der frühere Standort darf nicht als zweiter Treffer übrig bleiben.
            Hit(Label(place));yield return 0;yield return 0;  // ↳ Ruft die gefundene Einzelkarte auf.
            Must(Panel=="info"&&Selected==id&&TerracePart==1&&Ui.ReadingMark==mark&&Ui.ReadingSite==place.Id,"Hofsuche führt zur richtigen Einzelkarte");  // ↳ Die Markierung sitzt am richtigen Möbel statt am früheren Grundriss.
        }  // ↳ Ende der Suche.
        foreach(int f in Search(moved,table))yield return f;  // ↳ Auch ohne direkten Blick auf den Stuhl lässt sich die Pause dort starten.
        foreach(int f in BrushClick("Hier sitzen"))yield return f;  // ↳ Der Auftrag muss zum Eingang des Stuhls und nicht zur Terrasse führen.
        var job=V.Player.Jobs.Single();Must(job.Tool=="sit"&&job.Id==id&&job.Chair==1&&job.Goal==moved.Door&&job.Goal!=Table().Door&&V.OccupiedChair(Table())==1,"Richtiger Zugang auf der Wiese");  // ↳ Die Sitzwahl gehört weiterhin zum ursprünglichen Tisch.
        Must(!Ui.HasAction("Zum Tisch")&&!Ui.HasAction("Frei stellen")&&!V.SurveyGardenFurniture(Table(),1,null).Ok,"Stuhl auf dem Hinweg reserviert");  // ↳ Eine offene Pause darf ihren Zielort nicht verlieren.
        Open("");double half=Valley.Length(job)*.5;  // ↳ Die Hälfte der ursprünglichen Sitzdauer ist ein stabiler Messzeitpunkt.
        for(int i=0;i<8000&&V.Player.Work<half;i++)V.Advance(.02);  // ↳ Figur und Zeit folgen dem echten Auftrag ohne Sprung zum Stuhl.
        for(int i=0;i<12;i++)yield return 0;  // ↳ Lässt auch die sichtbare Sitzanimation zur Ruhe kommen.
        var actor=World.Actor(V.Player);var face=new Basis(Vector3.Up,-Mathf.DegToRad(23));  // ↳ Leitet die erwartete Blickrichtung vom zuletzt gewählten Winkel ab.
        var hip=WorldView.Locate(moved)-face.Z*.04f;float level=World.Rise((float)moved.X,(float)moved.Z);  // ↳ Der Rasen hat keine zusätzliche Terrassenplatte.
        Must(V.Player.At==moved.Door&&actor.Seated&&(actor.Position with{Y=0}).DistanceTo(hip)<.02f&&actor.Basis.Z.Dot(face.Z)>.99f,"Figur sitzt am gedrehten Gartenstuhl");  // ↳ Vergleicht Stellung und Blickrichtung der gezeichneten Figur.
        Must(Math.Abs(actor.Position.Y+actor.HipHeight-level-Architecture.TerraceSeatTop-.085f)<.02f&&Math.Abs(actor.BootSole(0).Y-level)<.025f&&Math.Abs(actor.BootSole(1).Y-level)<.025f,"Sitzhöhe und Schuhsohlen auf dem Rasen");  // ↳ Verhindert schwebende oder versunkene Figuren.
        Drain();yield return 0;CheckOrigin(key);Must(V.Player.At==moved.Door&&V.OccupiedChair(Table())==0&&V.S.Body.Fatigue<35,"Erholt am freien Eingang");  // ↳ Der Rückweg endet ebenfalls am Gartenstuhl.
        foreach(int f in PickSeat())yield return f;  // ↳ Erst der wieder freie Stuhl lässt sich zum Tisch tragen.
        foreach(int f in BrushClick("Zum Tisch"))yield return f;  // ↳ Der ursprüngliche Platz soll wieder sichtbar sein.
        CheckOrigin(null);Must(Seat()==table&&V.By(key)==null&&V.FurnitureOwner(key)==null&&!World.RefreshModels(V).ContainsKey(key),"Kein Restmodell nach der Rückkehr");  // ↳ Die Welt enthält wieder genau die anfänglichen Möbel.
        foreach(int f in Search(table,moved))yield return f;  // ↳ Verlangt den aktualisierten Namenstreffer noch vor einem erneuten Laden.
        Must(Tones(World.ChairMesh(id),left).SequenceEqual(paint)&&Tones(World.ChairMesh(id),right).SequenceEqual(otherPaint),"Beide Sitzfarben wieder am Tisch");  // ↳ Auch die Holzstruktur des anderen Stuhls ist erhalten.
        GD.Print("OK GARTENSTUHL 3D · Kollision, Abbruch, freier Griff, 23°, Laden, Kennzeichen, Suche, Sitzfarben, Zugang, echte Pause und Rückkehr bei 120 %");  // ↳ Meldet erst den vollständig abgeschlossenen Rundgang.
    }  // ↳ Ende der Bedienprobe auf der Wiese.
    IEnumerable<int> GardenParasolChecks(int id){  // ↳ Verfolgt denselben Schirm vom Tisch über die Wiese bis zurück auf die Terrasse.
        phase="Wiesenschirm";Paused=true;Open("");yield return 0;  // ↳ Der vorige Stuhl ist bereits zurückgestellt.
        Site Table()=>V.By(id)!;Site Shade()=>V.FurnitureLocation(Table(),0);  // ↳ Jede Prüfung folgt auch nach dem Laden den aktuellen Objekten.
        var table=Table();var neighbour=V.By(id+3)!;var mark=V.MarkOf(id,0)??throw new InvalidOperationException("Schirm ohne Kennzeichen");  // ↳ Behält die beiden bestehenden Tische und das eigene Schirmzeichen.
        var original=World.ChairMesh(id);var sample=V.S.ParasolTemplate;var previous=ValleyStore.Encode(V);  // ↳ Die bezahlte Gestaltung liefert den Ausgangsvergleich.
        int count=V.S.Sites.Count,stock=V.Stock;decimal cash=V.F.Money,cost=V.F.Log.Cost;  // ↳ Ein Ortswechsel benötigt weder Material noch Geld.
        var style=new ParasolStyle(ParasolPattern.Paare,0x3c7183,0xc48639);var sage=style with{Cloth=0x859b74};  // ↳ Nur die fünf Hauptbahnen werden später geändert.
        Must(Desk.Text==120&&mark.Name=="Sonnendach"&&table.ChairColours.Style(id)==style&&table.ChairColours.Pole==0xe6dac4,"Benannter zweifarbiger Schirm mit hellem Mast");  // ↳ Nutzt die echte Gestaltung des vorherigen Schritts.
        Color[] Seat(Mesh mesh,int number){  // ↳ Prüft beide sichtbaren Sitzflächen auch ohne das Dach über dem Tisch.
            var offset=Architecture.ChairOffset(table.ChairColours,number);return Tones(mesh,Architecture.TerraceTable+new Vector3(offset.X,0,offset.Y));  // ↳ Bezieht die ursprünglichen Tischkoordinaten ein.
        }  // ↳ Ende der Sitzfarbprüfung.
        var left=Seat(original,1);var right=Seat(original,2);  // ↳ Beide Stühle bleiben an ihrem Platz.
        void Balance(int? key,bool paid){  // ↳ Verlangt eine einzige Standortverknüpfung und die exakte bestätigte Ausgabe.
            var finish=table.ChairColours.WithGarden(0,key);if(paid)finish=finish with{Cloth=sage.Cloth};  // ↳ Die neue Farbe ist unabhängig von der Ortskennung gespeichert.
            decimal due=paid?3.78m:0m;Must(V.F.Money==cash-due&&V.F.Log.Cost==cost+due&&V.Stock==stock&&Paused,"Nur der bestätigte Stoffauftrag kostet Geld");  // ↳ Keine zweite Zahlung durch Aufstellen oder Rückkehr.
            Must(Table()==(table with{Chairs=finish})&&V.By(id+3)==neighbour&&V.S.ParasolTemplate==sample&&V.MarkOf(id,0)==mark,"Andere Möbel, Kennzeichen und Vorlage unverändert");  // ↳ Auch der zweite Tisch mit eigenem Stoff bleibt unberührt.
            Must(V.S.Sites.Count==count+(key.HasValue?1:0)&&Shade().Id==(key??id)&&V.FurnitureLocation(Table(),1)==Table()&&V.FurnitureLocation(Table(),2)==Table(),"Nur der Schirm wechselt den Standort");  // ↳ Die beiden Sitze sind keine neuen Objekte.
            var mesh=World.ChairMesh(id);Must(left.Length>90&&right.Length>90&&Seat(mesh,1).SequenceEqual(left)&&Seat(mesh,2).SequenceEqual(right),"Sitzlatten und Lasuren erhalten");  // ↳ Prüft auch das Modell am jetzt freien Tisch.
        }  // ↳ Ende des gemeinsamen Vergleichs.
        void Aim(Vector3 centre,float distance,float pitch,float yaw=0){  // ↳ Legt die Ansicht vor dem jeweiligen Weltklick fest.
            World.Focus(centre,distance);World.Pitch=pitch;World.Yaw=yaw;World.Camera(V,0,true);  // ↳ Projiziert erst mit der neuen Blickrichtung.
        }  // ↳ Ende der Kameraausrichtung.
        void Card(bool outside){  // ↳ Ein Schirm hat keinen Sitzplatz und keinen eigenen Pausenauftrag.
            Must(Panel=="info"&&Selected==id&&TerracePart==0&&Ui.HasAction("Schirm gestalten")&&Ui.HasAction("Frei stellen")&&Ui.HasAction("Zum Tisch")==outside,"Schirmkarte mit passendem Standort");  // ↳ Die Rückkehr ist nur auf der Wiese möglich.
            Must(!Ui.HasAction("Hier sitzen")&&!Ui.HasAction("Als Pausenplatz")&&!Ui.HasAction("Stuhl stellen")&&!Ui.HasAction("Stuhl gestalten")&&Ui.HasAction("Kennzeichen"),"Keine Sitzaktionen am Schirm");Ui.AuditFaces();  // ↳ Prüft die sichtbare Einzelkarte bei großer Schrift.
        }  // ↳ Ende des Kartenvergleichs.
        IEnumerable<int> Pick(bool rim){  // ↳ Wählt einmal den Mast und zusätzlich die auskragende Stoffbahn.
            var location=Shade();bool outside=location.Kind=="parasol";Open("");  // ↳ Verwendet für beide Klicks nur die Weltansicht.
            Aim(WorldView.PieceCentre(location,0),9,rim?1.46f:.75f,-Mathf.DegToRad(location.Degrees));yield return 0;yield return 0;  // ↳ Von oben ist der Rand deutlich außerhalb der Meterfläche.
            var pixel=rim?World.Eye.UnprojectPosition(World.OnGround(WorldView.Locate(location))+new Vector3(1.03f,2.1f,0)):World.PiecePoint(Table(),0);  // ↳ Der Randpunkt liegt weit außerhalb des Sockels und unterhalb des Dachfirsts.
            Must(GetViewport().GetVisibleRect().HasPoint(pixel)&&!Ui.Covered(pixel),"Erreichbares Schirmziel · "+pixel+" · "+Ui.Blocker(pixel));  // ↳ Kein Zugriff durch die Bedienoberfläche.
            if(outside)Must(World.PieceAt(location,pixel)==0&&World.PiecePoint(Table(),0).DistanceTo(World.PiecePoint(location,0))<.1f,"Stoff und Mast gehören zum richtigen Schirm");  // ↳ Die verknüpfte Kennung zeigt auf dasselbe Modell.
            BrushEvent(pixel,true);yield return 0;BrushEvent(pixel,false);yield return 0;yield return 0;Card(outside);  // ↳ Die Auswahl entsteht durch Drücken und Loslassen am Objekt.
        }  // ↳ Ende der Weltwahl.
        IEnumerable<int> Fold(bool outside){  // ↳ Bedient denselben gekennzeichneten Schirm an seinen beiden echten Standorten.
            var before=Table();var place=Shade();var openMesh=World.ChairMesh(place.Id);  // ↳ Hält Farben, Anschaffung und die tatsächlich gezeichneten Bahnen zum Vergleich fest.
            var money=V.F.Money;var spent=V.F.Log.Cost;int sites=V.S.Sites.Count;  // ↳ Die Handgriffe sind weder ein Einkauf noch ein Umbau.
            void Read(bool folded){  // ↳ Prüft die nach der Bedienung sichtbare Karte einschließlich der örtlichen Belastung.
                Card(outside);var mast=Shade();var wind=V.ParasolWind(Table());  // ↳ Liest auch nach dem Laden nur aktuelle Objekte.
                Must(Table()==(before with{Chairs=before.ChairColours with{Folded=folded}})&&(!outside||mast==place)&&V.MarkOf(id,0)==mark,"Nur die Schirmstellung ändert sich");  // ↳ Farbe, Standort, Kennzeichen und Kaufdatum bleiben erhalten.
                Must(V.F.Money==money&&V.F.Log.Cost==spent&&V.Stock==stock&&V.S.Sites.Count==sites&&Paused,"Kostenloses Falten ohne Zeitlauf oder Material");  // ↳ Auch das Öffnen darf keine zweite Anschaffung auslösen.
                Must(Ui.HasAction("Aufspannen")==folded&&Ui.HasAction("Zuklappen")!=folded&&Ui.ToolHelp("stuhl").Risk.Contains("reserviert"),"Passender Handgriff und Hinweis auf reservierten Platz");  // ↳ Der Dachraum bleibt auch bei geschlossenem Schirm frei.
                var (x,z)=mast.ParasolCentre;var cell=new Cell((int)Math.Floor(x),(int)Math.Floor(z));  // ↳ Der Mast kann auf der Wiese in einer anderen Windzelle als der Tisch stehen.
                var gust=V.Climate.WindAt(cell,V.Airflow,mast.Id,height:Site.CanopyHeight+(outside?0:Site.ParasolDeck)).Gust;  // ↳ Verwendet die reale Böe auf Höhe der Schirmspitze.
                string hint=folded?(wind.OpenMoment>=wind.Limit?"Gefaltet lassen":"Gefaltet"):(wind.Recommended?"Zuklappen empfohlen":"Offen");  // ↳ Beim Öffnen zählt der Vergleich mit dem ausgebreiteten Dach.
                Must(wind==ParasolLoad.At(gust,folded)&&Ui.WindLoad==wind&&Ui.WindHint.Contains(hint),"Angezeigte Böe, Kraft, Moment und Empfehlung am Mast · "+Ui.WindHint);  // ↳ Verlangt die sichtbaren Messwerte statt einer bloßen Zustandsänderung.
                Must(Ui.ValueTip("Böe 5 m/s · Kraft 13,43 N").Contains("Newton")&&Ui.ValueTip("Kippmoment ca. 27,93 Nm").Contains("Angriffshöhe")&&  // ↳ Zahlen am Mast führen zur passenden Einheit und zur Rechnung.
                    Ui.ValueTip("Modellvergleich 125,57 Nm").Contains("Sicherheitsgrenze")&&Ui.ValueTip(folded?"Offen ca. 27,93 Nm · F1":"Spielschätzung · Hilfe mit F1").Contains(folded?"Aufspannen":"Schaden"),"Hilfe für Böe, Kraft, Moment und Vergleich");  // ↳ Die Erklärung unterscheidet den geöffneten und den gefalteten Schirm.
                var mesh=World.ChairMesh(mast.Id);var centreLocal=outside?Vector3.Zero:Architecture.TerraceTable;  // ↳ Misst am Tisch ab dem Mastfuß auf der Pflasterplatte.
                int skirt=0;float radius=0;  // ↳ Prüft den oberen Dachraum und den tief hängenden Saum getrennt.
                for(int i=0;i<mesh.GetSurfaceCount();i++){  // ↳ Erfasst auch helle Bahnen, Volants und verbliebene Streben.
                    using var data=mesh.SurfaceGetArrays(i);var vertices=data[(int)Mesh.ArrayType.Vertex].AsVector3Array();  // ↳ Verwendet die sichtbaren Eckpunkte am aktuellen Standort.
                    foreach(var vertex in vertices){  // ↳ Ein alter Dachrest darf sich auch neben der schmalen Faltung nicht verstecken.
                        var p=vertex-centreLocal;float r=new Vector2(p.X,p.Z).Length();  // ↳ Misst den waagerechten Abstand zur Mastachse.
                        if(p.Y>1.8f)radius=Math.Max(radius,r);  // ↳ Stühle und Topfpflanzen liegen unterhalb der offenen Dachkante.
                        if(p.Y is >.97f and <1.13f&&r is >.18f and <.30f)skirt++;  // ↳ Die Faltung darf den Stoff nicht einfach unsichtbar machen.
                    }  // ↳ Ende der räumlichen Kontrolle.
                    if(folded)continue;  // ↳ Erst der wieder geöffnete Schirm muss seine ursprünglichen Bahnen zurückhaben.
                    using var source=openMesh.SurfaceGetArrays(i);  // ↳ Vergleicht mit dem jeweiligen Anstrich vor der Bedienung.
                    Must(vertices.SequenceEqual(source[(int)Mesh.ArrayType.Vertex].AsVector3Array())&&data[(int)Mesh.ArrayType.Color].AsColorArray().SequenceEqual(source[(int)Mesh.ArrayType.Color].AsColorArray()),"Ursprüngliche Dachform und Farben wiederhergestellt");  // ↳ Auch der kontrastierende Stoff und die Mastlasur zählen.
                }  // ↳ Ende des Modellvergleichs.
                Must(folded?radius<.30f&&skirt>=10:radius>=1.217f&&mesh.GetSurfaceCount()==openMesh.GetSurfaceCount(),"Dachradius und tiefer Saum · "+radius+" / "+skirt);  // ↳ Ein unsichtbarer Rest oder eine nicht zurückgekehrte Fläche fällt auf.
            }  // ↳ Ende der Kartenprüfung.
            Read(false);foreach(int frame in BrushClick("Zuklappen"))yield return frame;yield return 0;Read(true);  // ↳ Bedienung direkt auf der geöffneten Schirmkarte, ohne erneuten Aufruf.
            var save=ValleyStore.Encode(V);LoadWorld(ValleyStore.Decode(save));Paused=true;Open("");yield return 0;yield return 0;  // ↳ Lädt ausdrücklich den gefalteten Zustand.
            IEnumerable<int> Rim(bool expected){  // ↳ Benutzt für beide Stellungen denselben Blick und denselben Punkt der früheren Dachfläche.
                Open("");var current=Shade();Aim(WorldView.Locate(current),8,1.46f,-Mathf.DegToRad(current.Degrees));yield return 0;yield return 0;  // ↳ Blick von oben zwischen die beiden Stühle.
                var rim=new Vector3(0,2.056f,1.1f);  // ↳ Der frühere Rand liegt weit außerhalb des zusammengefalteten Stoffes.
                var point=outside?World.OnGround(WorldView.Locate(current))+rim.Rotated(Vector3.Up,-Mathf.DegToRad(current.Degrees)):World.ChairFloor(current)*rim;  // ↳ Berücksichtigt den Freiwinkel und den erhöhten Tischfuß.
                var pixel=World.Eye.UnprojectPosition(point);  // ↳ Prüft den tatsächlichen Bildschirmstrahl über diesem Punkt.
                Must(GetViewport().GetVisibleRect().HasPoint(pixel)&&!Ui.Covered(pixel)&&(World.PieceAt(current,pixel)==0)==expected,"Nur der aufgespannte Schirm trifft am Dachrand · "+Ui.Blocker(pixel));  // ↳ Ein stehen gebliebener unsichtbarer Dachtreffer darf die Bedienung nicht abfangen.
            }  // ↳ Ende der Trefferprüfung.
            foreach(int frame in Rim(false))yield return frame;foreach(int frame in Pick(false))yield return frame;Read(true);  // ↳ Nach dem Laden den Mast statt des freien Randes auswählen.
            if(outside)Shot("klappschirm");  // ↳ Zeigt den tatsächlich gefalteten Schirm mit seiner Karte bei vergrößerter Schrift.
            foreach(int frame in BrushClick("Aufspannen"))yield return frame;yield return 0;Read(false);  // ↳ Die Lastanzeige muss sofort zum wieder geöffneten Schirm passen.
            foreach(int frame in Rim(true))yield return frame;foreach(int frame in Pick(false))yield return frame;  // ↳ Kontrolliert die zurückgekehrte Dachfläche und lässt die richtige Einzelkarte offen.
        }  // ↳ Ende der Bedienprobe für beide Schirmstellungen.
        foreach(int f in Pick(false))yield return f;  // ↳ Beginnt auf der Einzelkarte des vorhandenen Tischschirms.
        foreach(bool cancel in new[]{true,false}){  // ↳ Derselbe Griff muss sowohl verworfen als auch bestätigt werden können.
            foreach(int f in BrushClick("Frei stellen"))yield return f;  // ↳ Verwendet die reguläre Schaltfläche am Schirm.
            Must(GardenMove is {Number:0}&&Tool=="build"&&Panel=="build"&&Plan=="parasol"&&FreeLocation,"Freier Schirmentwurf");  // ↳ Es darf kein neuer Terrassenbau entstehen.
            var help=Ui.ToolHelp("stuhl");Must(help.Steps.Contains("Schirm")&&help.Steps.Contains("Kreis"),"Hilfe erklärt den Dachrand");  // ↳ Der Umriss gehört zur Prüfung des Standorts.
            Aim(new(3,0,5.5f),11,.91f);yield return 0;yield return 0;  // ↳ Hält beide Ziele in der Mitte des Bilds.
            Vector2 At(float x,float z)=>World.Eye.UnprojectPosition(World.OnGround(new(x,0,z)));  // ↳ Rechnet Weltmeter in die aktuellen Bildschirmkoordinaten um.
            var start=At(2.21f,5.38f);var grip=At(2.35f,5.49f);var end=At(3.58f,5.82f);  // ↳ Der Griff liegt seitlich vom Mast.
            Must(!Ui.Covered(start)&&!Ui.Covered(grip)&&!Ui.Covered(end),"Freie Mausspur über der Wiese");  // ↳ Keine Leiste darf den Zug übernehmen.
            BrushEvent(start,true);BrushEvent(start,false);yield return 0;Ui.Widget<HSlider>("bearing").Value=37;yield return 0;yield return 0;  // ↳ Dreht das Stoffmuster vor dem Ziehen.
            BrushEvent(grip,true);BrushEvent(end);yield return 0;  // ↳ Die versetzte Mitte muss bereits während des Ziehens stimmen.
            Must(Anchor==new Cell(3,5)&&Pivot==new FinePoint(44,71)&&Bearing==37&&World.StandPreviewAt(344,571,true),"Freier Schirmgriff mit Winkel und Zentimeterversatz");  // ↳ Kein Einrasten an der Zelle oder am Mauspunkt.
            BrushEvent(end,false);yield return 0;yield return 0;  // ↳ Erst nach erneuter Prüfung ist die Schaltfläche aktiv.
            Must(Ui.HasAction("Platzieren")&&previous.SequenceEqual(ValleyStore.Encode(V)),"Keine Buchung im Schirmentwurf");  // ↳ Noch steht der echte Schirm auf dem Tisch.
            foreach(int f in BrushClick(cancel?"Schirmplatz abbrechen":"Platzieren"))yield return f;yield return 0;  // ↳ Verwirft den ersten Entwurf und übernimmt erst den zweiten.
            Card(!cancel);if(cancel)Must(previous.SequenceEqual(ValleyStore.Encode(V)),"Abbruch ohne Standort oder Gebühr");  // ↳ Auch beim Abbruch zur richtigen Einzelkarte zurückkehren.
        }  // ↳ Ende der beiden freien Entwürfe.
        var moved=Shade();int key=moved.Id;Balance(key,false);  // ↳ Die neue Kennung gehört zum Standort des vorhandenen Schirms.
        Must(moved is {Kind:"parasol",At:{X:3,Z:5},Pivot:{X:44,Z:71},Degrees:37,Entrance:false}&&V.FurnitureOwner(key) is {} owner&&owner.Table==Table()&&owner.Number==0,"Freier Mast ohne Eingang mit eindeutiger Rückverbindung");  // ↳ Nur die Terrasse bleibt Eigentümerin des Schirms.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));Paused=true;yield return 0;yield return 0;Balance(key,false);  // ↳ Erst der geladene Hof dient als Ausgangspunkt der Bild- und Gestaltungsprobe.
        Must(Shade()==moved&&World.GardenShade(moved),"Geladenes Schirmdach mit Sonnenlicht, Radius und beidseitigem Schattenwurf");  // ↳ Der Sockel allein oder eine transparente Bauvorschau reichen nicht.
        var centre=World.OnGround(WorldView.Locate(moved));  // ↳ Alle Kameraaussagen beziehen sich auf den tatsächlichen Mast auf der Wiese.
        Aim(WorldView.Locate(Table()),9,.75f,-Mathf.DegToRad(Table().Degrees));yield return 0;  // ↳ Schaut zuerst auf den frei gewordenen Tisch.
        var old=World.Eye.UnprojectPosition(World.ChairFloor(Table())*(Vector3.Up*1.52f));  // ↳ Verwendet die bisherige Mastmitte ohne Umleitung zum Garten.
        Must(World.PieceAt(Table(),old)!=0&&World.ChairMesh(id).GetAabb().End.Y<2,"Kein zweiter Schirm über dem Tisch");  // ↳ Am alten Platz dürfen weder Treffer noch Stoffdach zurückbleiben.
        Aim(WorldView.Locate(moved),7.4f,.72f,-.28f);NoteTime=0;yield return 0;yield return 0;Shot("wiesenschirm");  // ↳ Die Diagnose zeigt den realen Gartenstandort vor der nächsten Bearbeitung.
        foreach(int f in Pick(false))yield return f;  // ↳ Kontrolliert den Weltklick am frei stehenden Mast.
        foreach(int f in Pick(true))yield return f;  // ↳ Auch das über den Sockel hinausragende Dach öffnet die Einzelkarte.
        foreach(int f in Fold(true))yield return f;Balance(key,false);  // ↳ Die Wiesenprobe endet vor dem Auftrag für den neuen Stoff.
        void Visible(bool cloth){  // ↳ Prüft den Kameraschwenk beim Wechsel von Stoff zu Holz.
            World.Camera(V,0,true);var point=centre+Vector3.Up*(cloth?2.38f:1.38f);var p=World.Eye.UnprojectPosition(point);  // ↳ Hält die Kuppel beziehungsweise den Holzschaft im Bild.
            Must(GetViewport().GetVisibleRect().HasPoint(p)&&!Ui.Covered(p)&&!World.Eye.IsPositionBehind(point),"Erreichbare Schirmfläche im Garten · "+p);  // ↳ Der Inspektor darf das eigentliche Ziel nicht verdecken.
            Must(cloth?World.Eye.Position.Y>point.Y:World.Eye.Position.Y<centre.Y+1.9f,"Blick über oder unter das freie Schirmdach");  // ↳ Die Kamera folgt dem eigenen Schirm statt der Terrasse.
        }  // ↳ Ende der Sichtprüfung.
        var outdoor=World.ChairMesh(key);var uncovered=World.ChairMesh(id);  // ↳ Unterscheidet die getrennten Modelle vor jeder Änderung.
        foreach(int f in BrushClick("Schirm gestalten"))yield return f;  // ↳ Öffnet am äußeren Stofftreffer direkt das richtige Farbfenster.
        Hit("Schirm Mast");yield return 0;Hit("Lasur Nuss");yield return 0;yield return 0;Visible(false);  // ↳ Die dunklere Mastprobe bleibt unverbindlich.
        CheckParasolMesh(outdoor,World.ChairMesh(key),false,origin:Vector3.Zero);Balance(key,false);  // ↳ Derselbe Holzschaft beginnt hier am freistehenden Sockel.
        Hit("Lasur abbrechen");yield return 0;yield return 0;Card(true);  // ↳ Verwirft den braunen Mast ohne den Gartenstandort aufzugeben.
        Balance(key,false);Must(World.ChairMesh(id)==uncovered&&Shade()==moved,"Keine Verlagerung durch Farbprobe");  // ↳ Kein Tischumbau bei einer probeweisen Mastlasur.
        Hit("Schirm gestalten");yield return 0;Hit("Lasur Salbei");yield return 0;yield return 0;Visible(true);  // ↳ Die fünf Hauptbahnen erhalten eine neue Stofffarbe.
        Must(Ui.ParasolDraft is {ChangedPanels:5,Area:2.8m,Ml:350,Price:3.78m} quote&&quote.Style==sage&&Ui.HasAction("Schirm beauftragen"),"Preis und Farbbedarf für fünf freie Bahnen");  // ↳ Der versetzte Schirm verwendet weiterhin den Preis am Tisch.
        CheckParasolMesh(outdoor,World.ChairMesh(key),true,"1100110010",Vector3.Zero);Balance(key,false);Must(World.ChairMesh(id)==uncovered,"Nur der freie Stoff erhält eine Vorschau");  // ↳ Die Paarfolge betrifft nur die Bahnen null, eins, vier, fünf und acht.
        foreach(int f in BrushClick("Schirm beauftragen"))yield return f;yield return 0;Balance(key,true);  // ↳ Erst die ausdrückliche Bestätigung bucht die Textilfarbe.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));Paused=true;yield return 0;yield return 0;Balance(key,true);  // ↳ Muster, Name und Standort müssen auch nach der Zahlung zusammenbleiben.
        CheckParasolMesh(outdoor,World.ChairMesh(key),true,"1100110010",Vector3.Zero);  // ↳ Zeigt die tatsächlich geladene Farbwirkung einschließlich des unveränderten Masts.
        string Label(Site site)=>site.Kind=="terrace"?$"Treffer {mark.Name} · Mitte · {site.At.X}, {site.At.Z} m":$"Treffer {mark.Name} · Mitte · {site.X:0.00} / {site.Z:0.00} m";  // ↳ Der Mast folgt seiner genauen eigenen Lage.
        IEnumerable<int> Search(Site location,Site previousSite){  // ↳ Ein Wechsel muss auch einen bestehenden Suchindex erneuern.
            Open("find");yield return 0;var edit=Ui.Widget<LineEdit>("global");  // ↳ Öffnet das reguläre Suchfeld.
            edit.GrabFocus();edit.Text=mark.Name;edit.EmitSignal(LineEdit.SignalName.TextChanged,mark.Name);yield return 0;  // ↳ Ruft das bisherige Schirmkennzeichen auf.
            Must(Ui.HasAction(Label(location))&&!Ui.HasAction(Label(previousSite)),"Genau der aktuelle Schirmstandort ist auffindbar");  // ↳ Ein alter Treffer darf kein fremdes Möbel öffnen.
            Hit(Label(location));yield return 0;yield return 0;Card(location.Kind=="parasol");  // ↳ Der Suchtreffer öffnet die individuelle Schirmkarte.
            Must(Ui.ReadingMark==mark&&Ui.ReadingSite==location.Id,"Sonnendach am tatsächlichen Standort");  // ↳ Das sichtbare Kennzeichen bleibt mit der Terrasse verknüpft.
        }  // ↳ Ende der Namenssuche.
        foreach(int f in Search(moved,table))yield return f;  // ↳ Die Suche führt zuerst in den Garten.
        foreach(int f in BrushClick("Zum Tisch"))yield return f;yield return 0;Card(false);Balance(null,true);  // ↳ Die Rückkehr ist kostenlos und benötigt keine zweite Schirmbestellung.
        Must(Shade()==Table()&&V.By(key)==null&&V.FurnitureOwner(key)==null&&!World.RefreshModels(V).ContainsKey(key),"Freier Sockel vollständig entfernt");  // ↳ Prüft Welt, Zuordnung und sichtbare Objekte gemeinsam.
        foreach(int f in Search(table,moved))yield return f;  // ↳ Ohne erneutes Laden zeigt die Hofsuche wieder den Tisch an.
        CheckParasolMesh(original,World.ChairMesh(id),true,"1100110010");  // ↳ Außer dem bestellten Stoff einschließlich Volant blieb das gesamte Tischmodell erhalten.
        foreach(int f in Fold(false))yield return f;Balance(null,true);  // ↳ Am Tisch den bezahlten neuen Stoff falten und ohne weitere Kosten wieder öffnen.
        GD.Print("OK KLAPPSCHIRM 3D · Wiese und Tisch, Windlast, Faltung, Laden, freier Dachrand, Mastwahl und Wiederöffnen mit beiden Stofffarben");  // ↳ Erst beide vollständigen Folgen belegen die Bedienung.
        GD.Print("OK WIESENSCHIRM 3D · Mast und Dachrand, freier Griff, 37°, Schattenwurf, Abbruch, Laden, Kennzeichen, Kamera, fünf Bahnen für 3,78 € und Rückkehr");  // ↳ Meldet die vollständig abgeschlossene Bedienfolge.
    }  // ↳ Ende der Bedienprobe zum Sonnenschirm auf der Wiese.
    IEnumerable<int> TwinSeatChecks(){  // ↳ Wählt zwei gegenüberliegende Gartenstühle trotz desselben Namens und desselben Antritts einzeln aus.
        phase="Gemeinsamer Antritt";var previous=V;var settings=Desk;  // ↳ Der eigene Testhof darf keinen Auftrag in die nächsten Prüfungen mitnehmen.
        var farm=Valley.Create(263);farm.F.Money=500;int id=farm.F.Next;  // ↳ Gleicher Ausgangshof wie bei der fachlichen Zugangsprüfung.
        Must(farm.Build("terrace",new(3,-4),1).Ok&&farm.Build("terrace",new(-7,6)).Ok,"Zwei Terrassen für die Einzelwahl");  // ↳ Eine fremde Tischkennung darf nie das Ziel sein.
        var first=new Site(0,"chair",new(0,3),0,0){Pivot=new FinePoint(50,50)};  // ↳ Der nördliche Sitz blickt auf die gemeinsame Mitte.
        var second=first with{At=new(0,5),Dir=2};var door=new Cell(0,4);  // ↳ Gegenüber wird derselbe Antritt aus der anderen Richtung genutzt.
        var shade=new Site(0,"parasol",new(2,3),0,0){Pivot=new FinePoint(94,50)};  // ↳ Der zugehörige Schirm steht frei daneben.
        foreach(int n in new[]{1,2,0}){  // ↳ Alle drei Teile bleiben mit einer einzigen Terrasse verbunden.
            Must(farm.PlaceGardenFurniture(farm.By(id)!,n,n==0?shade:n==1?first:second).Ok,"Freier Standort für Teil "+n);  // ↳ Jede Belegung einschließlich Weg wird vor dem Laden geprüft.
            Must(farm.SetMark(farm.By(id)!,n,n==0?"Sommerdach":"Wiesenruh",n==2?0xb34738:0x256599,n==2?MarkShape.Raute:MarkShape.Kreis,null).Ok,"Kennzeichen für Teil "+n);  // ↳ Gleichnamige Sitze bekommen verschiedene Symbole.
        }  // ↳ Ende des Aufbaus.
        farm.S.Body=farm.S.Body with{Fatigue=40};var start=ValleyStore.Encode(farm);  // ↳ Beide Anzeigen beginnen mit derselben möglichen Pause.
        Site Table()=>V.By(id)!;Site Place(int n)=>V.FurnitureLocation(Table(),n);  // ↳ Auch nach dem Laden stets die aktuellen Verweise benutzen.
        void Mouse(Vector2 point,MouseButton button,bool down,bool twice=false){  // ↳ Die Eingabe läuft wie ein echter Mausklick durch das Ansichtsfenster.
            using var e=new InputEventMouseButton{Position=point,GlobalPosition=point,ButtonIndex=button,Pressed=down,DoubleClick=twice&&down};  // ↳ Nur das zweite Drücken trägt die Doppelklickkennung.
            if(down)e.ButtonMask=button==MouseButton.Left?MouseButtonMask.Left:MouseButtonMask.Right;  // ↳ Beim Loslassen ist keine Taste mehr gehalten.
            QaInput=true;try{GetViewport().PushInput(e,true);}finally{QaInput=false;}  // ↳ Die Erlaubnis gilt nur für das aktuelle Ereignis.
        }  // ↳ Ende der zusätzlichen Maustasten.
        IEnumerable<int> Select(int n,MouseButton button,bool twice=false){  // ↳ Zielt ohne vorherige Auswahl auf die tatsächliche Sitzfläche oder den Mast.
            Open("");var piece=Place(n);var centre=WorldView.Locate(piece);  // ↳ Jede Auswahl beginnt in der unbedeckten Welt.
            World.Focus(twice?centre+Vector3.Right:centre,9);World.Pitch=.95f;World.Yaw=-Mathf.DegToRad(piece.Degrees);World.Camera(V,0,true);yield return 0;yield return 0;  // ↳ Freie Sicht auf den jeweils gedrehten Sitz.
            var p=World.PiecePoint(piece,n);Must(!Ui.Covered(p)&&GetViewport().GetVisibleRect().HasPoint(p),"Anklickbares Gartenmöbel "+n+" · "+Ui.Blocker(p));  // ↳ Die Welt muss den Klick tatsächlich empfangen.
            if(twice){BrushEvent(p,true);BrushEvent(p,false);yield return 0;}  // ↳ Zuerst den einfachen Klick am selben Ort ausführen.
            Mouse(p,button,true,twice);yield return 0;Mouse(p,button,false);yield return 0;yield return 0;  // ↳ Loslassen darf weder einen Gehauftrag noch eine zweite Wahl auslösen.
            Must(Panel=="info"&&Selected==id&&TerracePart==n&&Ui.HasAction("Zum Tisch")&&Ui.HasAction("Hier sitzen")==(n!=0),"Einzelkarte für Teil "+n+" über "+button);  // ↳ Schirm und Stühle bieten nur passende Aktionen an.
            if(twice)Must(World.Distance==5&&Math.Abs(World.Target.X-centre.X)<.01f&&Math.Abs(World.Target.Z-centre.Z)<.01f,"Doppelklick holt das Möbel statt des Tisches heran");  // ↳ Der gemeinsame Eingang ist ebenfalls kein Kameraziel.
            else Must(Ui.ReadingSite==piece.Id&&Ui.ReadingMark==V.MarkOf(id,n),"Eigenes Kennzeichen am gewählten Gartenmöbel "+n);  // ↳ Der Name allein reicht zur Unterscheidung nicht aus.
            Ui.AuditFaces();  // ↳ Jede Einzelkarte in beiden Schriftgrößen prüfen.
        }  // ↳ Ende der Auswahl aus der Welt.
        try{  // ↳ Abweichende Anzeigeeinstellungen bleiben auf diese Gegenprobe beschränkt.
            foreach(var display in new[]{new Desk{Still=true},settings}){  // ↳ Normale Schrift und die vergrößerte kontrastreiche Konfiguration der Stuhlprobe.
                Desk=display;LoadWorld(ValleyStore.Decode(start));Paused=true;yield return 0;yield return 0;  // ↳ Die zweite Runde übernimmt keine Aufträge aus der ersten.
                var a=Place(1);var b=Place(2);var pole=Place(0);var before=ValleyStore.Encode(V);  // ↳ Vergleicht den echten Spielstand vor und nach dem Abbruch.
                Must(a.Id!=b.Id&&a.Door==door&&b.Door==door&&pole.Kind=="parasol","Zwei getrennte Plätze am selben Zugang neben dem Schirm");  // ↳ Ohne gemeinsame Tür wäre ein Vertauschen weniger leicht zu übersehen.
                foreach(int f in Select(1,MouseButton.Left))yield return f;  // ↳ Die linke Taste trifft den ersten Stuhl.
                foreach(int f in Select(0,MouseButton.Right))yield return f;  // ↳ Der freie Schirm führt direkt auf seine eigene Karte.
                foreach(int f in Select(2,MouseButton.Right))yield return f;  // ↳ Auch der zweite Stuhl erhält seine Karte ohne Umweg über den Tisch.
                foreach(int f in BrushClick("Frei stellen"))yield return f;yield return 0;  // ↳ Beginnt einen echten Entwurf vom zweiten Sitz aus.
                Must(GardenMove?.Number==2&&Anchor==b.At&&Plan=="chair","Nur der zweite Standort wird bearbeitet");  // ↳ Eine falsche Vorwahl könnte unbemerkt das andere Möbel umstellen.
                var cancel=World.Eye.UnprojectPosition(World.OnGround(WorldView.Locate(b)));  // ↳ Der Rechtsklick zum Abbrechen liegt in der Welt.
                Must(!Ui.Covered(cancel)&&GetViewport().GetVisibleRect().HasPoint(cancel),"Freier Abbruchpunkt am Stuhl");  // ↳ Keine verdeckte Betätigung durch das Bauformular.
                Mouse(cancel,MouseButton.Right,true);Mouse(cancel,MouseButton.Right,false);yield return 0;yield return 0;  // ↳ Auch das Loslassen muss auf der Einzelkarte bleiben.
                Must(GardenMove==null&&Panel=="info"&&Selected==id&&TerracePart==2&&before.SequenceEqual(ValleyStore.Encode(V)),"Rechtsabbruch ohne Änderung am Hof");  // ↳ Der andere Sitz und der Schirm bleiben erhalten.
                foreach(int f in Select(2,MouseButton.Left,true))yield return f;  // ↳ Die Doppelklickkennung wählt den eigenen Nahblick des südlichen Stuhls.
                foreach(int f in BrushClick("Hier sitzen"))yield return f;yield return 0;  // ↳ Die einmalige Pause muss sich genau auf den herangeholten Platz beziehen.
                Must(V.Player.Jobs.Count==1&&V.OccupiedChair(Table())==2&&!Ui.HasAction("Zum Tisch"),"Nur der gewählte Sitz ist auf dem Hinweg gesperrt");  // ↳ Eine doppelte Auslösung oder eine fehlende Reservierung fällt auf.
                LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));Paused=true;yield return 0;yield return 0;  // ↳ Wiederholt die Kontrolle mit deserialisierten Standortkennungen.
                var job=V.Player.Jobs.Single();  // ↳ Auch nach dem Laden gibt es genau einen Auftrag.
                Must(job.Tool=="sit"&&job.Id==id&&job.Goal==door&&job.Chair==2&&job.GardenSeat==b.Id&&V.OccupiedChair(Table())==2,"Gemeinsame Tür und eindeutiger Sitz nach Laden");  // ↳ Das Ziel allein könnte zu beiden Stühlen gehören.
                Must(Place(1)==a&&Place(2)==b&&Place(0)==pole&&V.F.Money==farm.F.Money,"Drei unveränderte Möbel ohne weitere Anschaffung");  // ↳ Die Pause verschiebt weder Nachbarstuhl noch Schirm.
            }  // ↳ Ende beider Anzeigen.
        }finally{Desk=settings;LoadWorld(previous);Paused=true;}  // ↳ Gibt der nächsten Prüfung den unveränderten Hof ohne die neue Pause zurück.
        yield return 0;yield return 0;  // ↳ Wartet auf die ursprünglichen Modelle und Bedienelemente.
        GD.Print($"OK ZWEISITZE 3D · {GetWindow().Size} · 100 und 120 %, Linksklick, Rechtsklick, Doppelklick, Schirm, zwei Sitze mit gemeinsamer Tür, Abbruch und Laden");  // ↳ Meldet nur die vollständig ausgeführten Durchläufe.
    }  // ↳ Ende der zusätzlichen Einzelwahl.
    IEnumerable<int> SampleAndPatternChecks(){  // ↳ Zwei getrennte Gruppen mit je zwei baugleichen Stühlen.
        var farm=Valley.Create(263);farm.F.Money=500;int id=farm.F.Next;  // ↳ Haupt- und Vergleichstisch auf demselben Hof.
        Must(farm.Build("terrace",new(3,-4),1).Ok&&farm.Build("terrace",new(-7,6)).Ok,"Zwei gleiche Gruppen für Übertragungen");  // ↳ Keine Vorlage im Ausgangshof.
        LoadWorld(farm);Open("");Paused=true;yield return 0;yield return 0;var cash=V.F.Money;  // ↳ Kosten und Vorschau getrennt nachhalten.
        Site First()=>V.By(id)!;Site Other()=>V.By(id+1)!;  // ↳ Immer die aktuelle Terrassenversion prüfen.
        foreach(bool accept in new[]{false,true}){  // ↳ Den ersten Versuch abbrechen, erst den zweiten bezahlen.
            InspectPiece(id,1,false);yield return 0;Hit("Stuhl gestalten");yield return 0;Hit("Lasur Honig");yield return 0;Hit("Lasur aufnehmen");yield return 0;  // ↳ Der Ausgangsstuhl bleibt unberührt.
            InspectPiece(id+1,1,true);yield return 0;Hit("Stuhl gestalten");yield return 0;  // ↳ Anderer Tisch, gleiche Teilnummer.
            Hit("Stuhl Gestell");yield return 0;Must(Ui.Locked("Lasur übertragen"),"Metall verweigert die Sitzlasur");  // ↳ Keine stille Übernahme zwischen Materialien.
            Hit("Stuhl Sitzfläche");yield return 0;Hit("Lasur übertragen");yield return 0;yield return 0;  // ↳ Nur die Vorschau des angewählten Stuhls.
            Must(First().Chairs==null&&Other().Chairs==null&&V.F.Money==cash,"Unbezahlte Farbprobe");  // ↳ Drei weitere Stücke bleiben unberührt.
            Hit(accept?"Stuhl beauftragen":"Lasur abbrechen");yield return 0;yield return 0;  // ↳ Eine Freigabe färbt nur die Sitzfläche.
            Must(First().Chairs==null&&Other().Chairs==(accept?new ChairFinish(SeatOne:0xc48639):null)&&V.F.Money==cash-(accept?.73m:0),"Alle Gestelle sowie drei weitere Sitzflächen unverändert");  // ↳ Der Abbruch kostet nichts.
        }  // ↳ Dieselbe Farbe ist nur einmal bezahlt.
        var original=First();var marked=Other();cash=V.F.Money;  // ↳ Der gespeicherte Anstrich gehört zum Vergleichshof.
        InspectPiece(id,0,false);yield return 0;Hit("Schirm gestalten");yield return 0;Hit("Lasur Honig");yield return 0;Hit("Schirm Muster");yield return 0;  // ↳ Eigenes Muster auf den Stoffbahnen.
        Hit("Mustermaßstab");yield return 0;Hit("Musterdrehung");yield return 0;Hit("Schirmvorlage speichern");yield return 0;Ui.AuditFaces();  // ↳ Auf 2× und 36 Grad wechseln.
        Hit("Lasur abbrechen");yield return 0;LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));Paused=true;Open("");yield return 0;yield return 0;  // ↳ Die Vorlage bleibt ohne bezahlten Anstrich.
        var style=V.S.ParasolTemplate!;  // ↳ Die zehn Bahnen gegen eine unabhängig ausgerechnete Folge halten.
        Must(style is {Wide:true,Rotation:1}&&Enumerable.Range(0,10).All(i=>style.Primary(i)==("1110011001"[i]=='1'))&&V.F.Money==cash&&First()==original&&Other()==marked,"Mustermaßstab und Drehwinkel getrennt vom Kauf");  // ↳ Sechs geänderte Bahnen.
        InspectPiece(id+1,0,false);yield return 0;Hit("Schirm gestalten");yield return 0;Hit("Schirm Muster");yield return 0;Hit("Schirmvorlage laden");yield return 0;yield return 0;  // ↳ Ein anderer Schirm bekommt die Vorschau.
        Must(Ui.ParasolDraft is {ChangedPanels:8,Ml:560,Price:6.05m}&&Other()==marked&&V.F.Money==cash,"Acht geänderte Bahnen vor Auftrag");  // ↳ Honig auf sechs Bahnen, zwei weitere wechseln vom ursprünglichen Stoff zur Kontrastfarbe.
        Hit("Schirm beauftragen");yield return 0;yield return 0;LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));Paused=true;Open("");yield return 0;yield return 0;  // ↳ Nach dem Auftrag nochmals neu laden.
        Must(Other().ChairColours.Style(id+1)==style&&Other().ChairColours.SeatOne==0xc48639&&First()==original&&V.F.Money==cash-6.05m,"Ziel, Farben und Kosten nach Laden");  // ↳ Keine versehentliche Änderung am Ausgangsschirm.
        GD.Print("OK MUSTERTRANSFER 3D · vier Sitze, Metall gesperrt, Abbruch, Einzelwahl, Muster 2× um 36° gedreht, acht geänderte Bahnen für 6,05 € nach Laden");  // ↳ Anzeige, Wirkung und Abrechnung gemeinsam.
    }  // ↳ Die ursprüngliche Terrassenauswahl bleibt unabhängig.
    IEnumerable<int> CupPlaceChecks(){  // ↳ Beide vorhandenen Gedecke mit der Tischkarte und einem direkten Klick prüfen.
        var farm=Valley.Create(263);farm.F.Money=500;int id=farm.F.Next;  // ↳ Dieselbe gedrehte Terrasse wie bei der Vase.
        Must(farm.Build("terrace",new(3,-4),1).Ok,"Tisch mit zwei Tassen");LoadWorld(farm);Open("");Paused=true;yield return 0;yield return 0;  // ↳ Die Zeit bei der Auswahl anhalten.
        Site Table()=>V.By(id)!;var first=Table();var cash=V.F.Money;  // ↳ Am Ende darf kein neues Geschirr übrig sein.
        InspectPiece(id,ChairFinish.Table,true);yield return 0;World.Focus(WorldView.Locate(Table()),6);World.Pitch=1.13f;World.Yaw=-Mathf.DegToRad(Table().Degrees);World.Camera(V,0,true);yield return 0;yield return 0;  // ↳ Auf die tatsächliche Tischplatte blicken.
        var before=ValleyStore.Encode(V);var frame=World.ChairFloor(Table());  // ↳ Die lokale Richtung stammt von der gedrehten Terrasse.
        void ClickAt(float x,float z){  // ↳ Mausposition vom Tisch in das Fenster übertragen.
            var pixel=World.Eye.UnprojectPosition(frame*new Vector3(x,Architecture.TableTop,z));  // ↳ Die Oberkante der Leisten ist die tragende Fläche.
            Must(!Ui.Covered(pixel)&&Ui.ReadingSite==null,"Freie Tischposition · "+pixel);BrushEvent(pixel,true);BrushEvent(pixel,false);  // ↳ Beim Stellen darf die Objektkarte keinen Zielpunkt verdecken.
        }  // ↳ Ende der Projektion.
        Vector2 Probe(Transform3D tray,float x,float y,float z,bool? teal,string label){  // ↳ Ein Messpunkt im Tischsystem wird über die aktuelle Kamera in einen echten Klickpunkt umgerechnet.
            var pixel=World.Eye.UnprojectPosition(tray*new Vector3(x,Architecture.TableTop+y,z));  // ↳ Der Höhenwert bezieht sich auf die Oberseite der Platte.
            var found=World.CupAt(Table(),pixel,out var contact);  // ↳ Dieselbe Abfrage wie beim Weltklick, zusätzlich mit dem getroffenen Punkt.
            Must(found==teal,label+" · falsches Gedeck · "+found+" bei "+pixel);  // ↳ Auch freie Flächen dürfen keine der beiden Karten öffnen.
            float height=contact.Y-Architecture.TableTop;  // ↳ Hinter einem verfehlten Henkel könnte noch die richtige Untertasse liegen.
            if(teal!=null)Must(y>.02f?height is >.025f and <.075f:height is >0 and <.015f,label+" · falsche Höhe "+height);  // ↳ Nur ein echter Treffer an der jeweils sichtbaren Keramik zählt.
            return pixel;  // ↳ Für die Maustaste exakt denselben Bildpunkt verwenden.
        }  // ↳ Ende des Projektionsvergleichs.
        Probe(frame,-.287f,.050f,-.138f,false,"Henkel Creme");  // ↳ Der ungeänderte helle Henkel steht nach links über.
        Probe(frame,.287f,.050f,.138f,true,"Henkel Petrol");  // ↳ Das dunkle Gegenstück zeigt in die andere Richtung.
        Probe(frame,0,.45f,0,null,"Schirmmast");  // ↳ Das mittige Gestänge ist kein Geschirr.
        Probe(frame,-.286f,0,-.203f,null,"Holz neben Creme");  // ↳ Beide Achsen liegen im umschreibenden Rechteck, aber der Punkt liegt außerhalb des runden Tellers.
        var rim=Probe(frame,.296f,.012f,.138f,true,"Untertasse Petrol");  // ↳ Zwischen Henkel und äußerem Rand liegen sichtbare sieben Millimeter.
        Must(!Ui.Covered(rim),"Erreichbare Untertasse");BrushEvent(rim,true);BrushEvent(rim,false);yield return 0;yield return 0;  // ↳ Die offene Tischkarte lässt den Klick aufs einzelne Gedeck durch.
        Must(Ui.CupDraft==CupSpot.Teal&&Selected==id&&TerracePart==ChairFinish.Table,"Untertasse öffnet Petrol");  // ↳ Keine Auswahl der benachbarten Tasse oder des Schirms.
        KeyPress(Key.Escape);yield return 0;Must(Ui.CupDraft==null&&Ui.HasAction("Tasse Creme")&&before.SequenceEqual(ValleyStore.Encode(V)),"Abbruch am Tellerrand ohne Wirkung");  // ↳ Die Tischkarte und der komplette Spielstand bleiben erhalten.
        Hit("Tasse Petrol");yield return 0;Ui.AuditFaces();Must(Ui.CupDraft==CupSpot.Teal,"Dunkle Tasse öffnen");  // ↳ Auch die zweite Tasse ist ohne Weltklick erreichbar.
        ClickAt(-.221f,-.138f);yield return 0;Must(Ui.Locked("Tasse übernehmen"),"Andere Untertasse sperrt diesen Ort");  // ↳ Kein stiller Tausch.
        ClickAt(0,.310f);yield return 0;Must(Ui.HasAction("Tasse übernehmen"),"Freie Tischfläche");KeyPress(Key.Escape);yield return 0;  // ↳ Die erste Lage bleibt nur ein Entwurf.
        Must(Ui.CupDraft==null&&Ui.HasAction("Tasse Creme")&&before.SequenceEqual(ValleyStore.Encode(V)),"Abbruch ohne Änderung");  // ↳ Auch die Tischkarte wird wiederhergestellt.
        Hit("Tasse Creme");yield return 0;ClickAt(0,.310f);yield return 0;Ui.Widget<HSlider>("cup.turn").Value=90;yield return 0;yield return 0;  // ↳ Die helle Tasse in die Mitte der vorderen Hälfte rücken.
        var spot=new CupSpot(0,310,90);var centre=Architecture.TerraceTable+new Vector3(0,Architecture.TableTop,.310f);  // ↳ Der Henkel zeigt nach der Vierteldrehung örtlich nach hinten.
        var points=World.ChairMesh(id).GetFaces();  // ↳ Die tatsächlich erzeugte Keramik und den Henkel prüfen.
        Must(Ui.CupDraft==spot&&points.Any(p=>p.DistanceTo(centre+new Vector3(.044f,.084f,0))<.001f)&&points.Any(p=>p.DistanceTo(centre+new Vector3(0,.05f,-.066f))<.006f),"Becherrand und Henkel in der Tischvorschau · "+Ui.CupDraft);  // ↳ Die Vorschau muss zur gewählten Lage passen.
        Hit("Tasse übernehmen");yield return 0;yield return 0;Must(Table().ChairColours.CreamCup==spot&&Table().ChairColours.TealCup==null,"Genau eine geänderte Tasse");  // ↳ Die dunkle Tasse bleibt am Originalplatz.
        Probe(frame,-.287f,.050f,-.138f,null,"Ehemaliger Henkelplatz");  // ↳ Das alte Treffernetz darf die gerade versetzte Tasse nicht mehr melden.
        Probe(frame,-.075f,.012f,.310f,false,"Versetzte Untertasse Creme");  // ↳ Der neue Tellerrand gehört nur zur hellen Tasse.
        Probe(frame,.296f,.012f,.138f,true,"Unveränderte Untertasse Petrol");  // ↳ Die zweite Tasse bleibt am alten Ort einzeln erreichbar.
        var outside=new Site(0,"bistro",new(2,2),1,0){Pivot=new(43,51),Skew=13};  // ↳ Beim Tischwechsel die zweite Drehung berücksichtigen.
        Must(V.PlaceGardenFurniture(Table(),ChairFinish.Table,outside).Ok,"Gedeckter Gartentisch");LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));Open("");Paused=true;yield return 0;yield return 0;  // ↳ Beide Stücke nach Laden auf dem Gartentisch prüfen.
        var place=V.FurnitureLocation(Table(),ChairFinish.Table);World.Focus(WorldView.Locate(place),5);World.Pitch=1.22f;World.Yaw=-Mathf.DegToRad(place.Degrees);World.Camera(V,0,true);yield return 0;yield return 0;  // ↳ Von oben gezielt auf den bewegten Becher blicken.
        var tray=new Transform3D(new Basis(Vector3.Up,-Mathf.DegToRad(place.Degrees)),World.OnGround(WorldView.Locate(place)));  // ↳ Die freie Drehung des geladenen Tisches aus der gespeicherten Lage rekonstruieren.
        var loaded=ValleyStore.Encode(V);  // ↳ Die Einzelwahl nach dem Laden darf weder Kosten noch Änderungen auslösen.
        var handle=Probe(tray,0,.050f,.244f,false,"Henkel Creme nach Vierteldrehung");  // ↳ Der frühere Seitenhenkel sitzt jetzt in Richtung Tischmitte.
        Probe(tray,-.066f,.012f,.310f,false,"Untertasse statt altem Henkel");  // ↳ Wo der Henkel zuvor hinzeigte, ist jetzt nur noch die flache Untertasse zu sehen.
        Probe(tray,.296f,.012f,.138f,true,"Zweite Untertasse nach Laden");  // ↳ Die Tischdrehung nimmt auch das andere Gedeck mit.
        Probe(tray,0,0,.405f,null,"Freie Tischkante");  // ↳ Zwölf Millimeter neben dem Tellerrand bleibt der Tisch anwählbar.
        Must(!Ui.Covered(handle),"Erreichbarer Henkel");BrushEvent(handle,true);BrushEvent(handle,false);yield return 0;yield return 0;  // ↳ Auf der Wiese muss auch die schmale Henkelfläche die Karte öffnen.
        Must(Ui.CupDraft==spot&&Selected==id&&TerracePart==ChairFinish.Table&&loaded.SequenceEqual(ValleyStore.Encode(V)),"Gedrehter Henkel öffnet nur Creme");  // ↳ Eindeutige Auswahl und unveränderte Buchungen.
        Hit("Tasse abbrechen");yield return 0;Must(Ui.CupDraft==null&&loaded.SequenceEqual(ValleyStore.Encode(V)),"Vom Henkel zurück zum Tisch");  // ↳ Auch über die Schaltfläche ohne Änderung zurückkehren.
        var cup=World.OnGround(WorldView.Locate(place))+new Basis(Vector3.Up,-Mathf.DegToRad(place.Degrees))*new Vector3(0,Architecture.TableTop+.042f,.310f);  // ↳ Die echte Position einschließlich der Höhe des Bechers.
        var target=World.Eye.UnprojectPosition(cup);BrushEvent(target,true);yield return 0;BrushEvent(target,false);yield return 0;yield return 0;  // ↳ Die helle Tasse am neuen Platz mit der Maus öffnen.
        Must(Ui.CupDraft==spot&&Selected==id&&TerracePart==ChairFinish.Table,"Tassenkarte nach Laden am freien Tisch · "+Panel+" · "+Note);Ui.AuditFaces();  // ↳ Die Farbe bleibt die Kennung des Stücks.
        Hit("Tasse zurücksetzen");yield return 0;Hit("Tasse übernehmen");yield return 0;Hit("Zurückstellen");yield return 0;yield return 0;  // ↳ Tasse und Tisch nur durch getrennte Bestätigungen zurückbringen.
        Must(Table()==first&&V.F.Money==cash&&Ui.HasAction("Tasse Petrol"),"Tisch mit beiden ursprünglichen Tassen ohne Zahlung");  // ↳ Die Rückkehr zur Karte ist vollständig.
        GD.Print("OK TASSENGRIFF 3D · beide Henkel und Untertassen, Holz und Mast getrennt, 90° am gedrehten Gartentisch, Weltklick, Abbruch und Laden ohne Zahlung");  // ↳ Die genaue Trefferwahl getrennt von der bisherigen Platzierungsprobe belegen.
        GD.Print("OK TASSENPLATZ 3D · beide Einzelkarten, Sperre, Abbruch, Becher und Henkel, Gartentisch und Weltklick nach Laden");  // ↳ Erst nach dem vollständigen Rückweg melden.
    }  // ↳ Ende der Gedeckprobe.
    IEnumerable<int> VasePlaceChecks(){  // ↳ Auf der Terrasse und auf dem gedrehten Gartentisch denselben Strauß bewegen.
        var farm=Valley.Create(263);farm.F.Money=500;int id=farm.F.Next;const string key="lavender";  // ↳ Ein eigener Tisch und frische Stiele.
        Must(farm.Build("terrace",new(3,-4),1).Ok,"Terrasse für die Tischvase");  // ↳ Die erste Drehung stammt vom Bau.
        farm.F.House[key][1]=Bouquet.Size;  // ↳ Die drei Stiele liegen vor dem Binden im Haus.
        for(int i=0;i<Bouquet.Size;i++)farm.S.Lots.Add(new(farm.F.Next++,key,1,1,farm.F.Day,farm.F.Day+Valley.ShelfLife(key)-1));  // ↳ Je Erntestiel eine gültige eigene Charge anlegen.
        LoadWorld(farm);Open("");Paused=true;yield return 0;  // ↳ Die Uhr bleibt bei der Platzwahl angehalten.
        Must(V.TieBouquet(V.PlanBouquet(key,1,out _)!).Ok,"Drei Stiele binden");Drain();yield return 0;  // ↳ Keine Vase ohne gebundenen Strauß.
        InspectPiece(id,ChairFinish.Table,true);yield return 0;Hit("Tischvase");yield return 0;Drain();yield return 0;yield return 0;  // ↳ Die Figur trägt die Blumen vom Haus bis zum Tisch.
        Site Table()=>V.By(id)!;var old=V.S.Bouquet!;var cash=V.F.Money;var supply=V.S.Lots.ToArray();  // ↳ Geld und Stiele müssen über den ganzen Vorgang gleich bleiben.
        var anchor=World.ChairFloor(Table());var node=World.VaseAt(id)!;var start=node.Position;  // ↳ Den bisherigen Platz auf der gedrehten Platte erfassen.
        World.Focus(WorldView.Locate(Table()),6);World.Pitch=.95f;World.Yaw=-Mathf.DegToRad(Table().Degrees);World.Camera(V,0,true);yield return 0;yield return 0;  // ↳ Maus und Tisch in denselben Kameraraum bringen.
        Hit("Vase stellen");yield return 0;Ui.AuditFaces();var saved=ValleyStore.Encode(V);  // ↳ Der Tastenweg muss auch unter dem Schirm funktionieren.
        void Aim(float x,float z){  // ↳ Den echten linken Mausklick bis zur Freigabe ausführen.
            var pixel=World.Eye.UnprojectPosition(anchor*new Vector3(x,Architecture.TableTop,z));  // ↳ Den Zielpunkt auf der tatsächlichen Tischhöhe anvisieren.
            Must(!Ui.Covered(pixel),"Tischpunkt erreichbar · "+pixel);BrushEvent(pixel,true);BrushEvent(pixel,false);  // ↳ Ein Klick darf keinen Gehauftrag auslösen.
        }  // ↳ Ende der Zielwahl.
        Aim(.221f,.138f);yield return 0;Must(Ui.Locked("Vase übernehmen")&&node.Position==start,"Untertasse freihalten");  // ↳ Eine Kollision darf das Modell nicht versetzen.
        Aim(0,.330f);yield return 0;Ui.Widget<HSlider>("vase.turn").Value=71;yield return 0;yield return 0;  // ↳ Am anderen Rand der Platte drehen.
        var wanted=new VaseSpot(0,330,71);  // ↳ Der Eingangswinkel der Terrasse verändert keine Millimeter.
        Must(Ui.VaseDraft==wanted&&node.GlobalPosition.DistanceTo(anchor*new Vector3(0,Architecture.TableTop,.330f))<.001f&&saved.SequenceEqual(ValleyStore.Encode(V)),"Vorschau am Klick ohne Umbuchung · "+Ui.VaseDraft);  // ↳ Echtes Netz statt einer zweiten Vase verwenden.
        KeyPress(Key.Escape);yield return 0;Must(Ui.VaseDraft==null&&Ui.HasAction("Vase stellen")&&node.Position==start&&saved.SequenceEqual(ValleyStore.Encode(V)),"Zurück zum Tisch mit ursprünglicher Lage");  // ↳ Die Vorschau darf nach dem Abbruch nicht zurückbleiben.
        Hit("Vase stellen");yield return 0;Aim(0,.330f);yield return 0;Ui.Widget<HSlider>("vase.turn").Value=71;yield return 0;Hit("Vase übernehmen");yield return 0;yield return 0;  // ↳ Erst jetzt die Lage festhalten.
        Must(V.S.Bouquet==(old with{Spot=wanted})&&!V.Busy&&Ui.HasAction("Tischvase"),"Ein Strauß am bestätigten Platz");  // ↳ Freie Auswahl kehrt zur Tischkarte zurück.
        InspectPiece(id,0,true);yield return 0;Must(Ui.Locked("Zuklappen")&&!Ui.HasAction("Zuklappen"),"Schirm über der umgestellten Vase gesperrt");  // ↳ Die Faltung darf keine verdeckte Rückstellung auslösen.
        var target=new Site(0,"bistro",new(2,2),1,0){Pivot=new(43,51),Skew=13};  // ↳ Eine zweite Tischlage frei auf der Wiese prüfen.
        Must(V.PlaceGardenFurniture(Table(),ChairFinish.Table,target).Ok,"Vase mit dem Tisch umstellen");  // ↳ Die Lage bleibt am tragenden Tisch gebunden.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));Open("");Paused=true;yield return 0;yield return 0;  // ↳ Nach dem Laden dürfen die Blumen nur am freien Tisch stehen.
        var place=V.FurnitureLocation(Table(),ChairFinish.Table);var moved=World.VaseAt(place.Id)!;  // ↳ Die Verbindung zum richtigen Gartentisch prüfen.
        Must(World.VaseAt(id)==null&&moved.Position.DistanceTo(new(0,Architecture.TableTop,.330f))<.001f&&Math.Abs(moved.RotationDegrees.Y+71)<.01f,"Drehung und genaue Lage nach Laden");  // ↳ Die eigene Drehung ergänzt die 103 Grad des Tisches.
        var loaded=ValleyStore.Encode(V);var freeTable=(MeshInstance3D)moved.GetParent();var turn=Mathf.DegToRad(place.Degrees);  // ↳ Der Tisch ist um 103 Grad gedreht, die Vase zusätzlich um 71 Grad.
        World.Focus(moved.GlobalPosition,9);World.Pitch=.19f;World.Yaw=Mathf.Atan2(.221f,-.192f)-turn;World.Camera(V,0,true);yield return 0;yield return 0;  // ↳ Von der petrolfarbenen Tasse zum dahinterliegenden Vasenfuß schauen.
        var covered=World.Eye.UnprojectPosition(moved.GlobalPosition+Vector3.Up*.026f);  // ↳ Der Strahl trifft erst den Becher und danach die Keramik der Vase.
        Must(World.CupAt(Table(),covered)==true&&!World.HitVase(Table(),covered),"Vordere Tasse vor dem Vasenfuß · "+covered);  // ↳ Kein Durchgriff durch den sichtbaren Becher.
        World.Focus(WorldView.Locate(place),7);World.Pitch=.29f;World.Yaw=Mathf.Pi-turn;World.Camera(V,0,true);yield return 0;yield return 0;  // ↳ Flach von der gegenüberliegenden Tischkante auf den Hals schauen.
        var neck=moved.GlobalPosition+Vector3.Up*.154f;var pixel=World.Eye.UnprojectPosition(neck);  // ↳ Der helle Ring sitzt über dem höchsten Punkt des freien Tischmodells.
        var air=World.Eye.UnprojectPosition(neck+freeTable.GlobalBasis.X*.054f);  // ↳ Innerhalb der früheren Umgrenzung, aber deutlich neben dem schmalen Hals.
        var local=freeTable.GlobalTransform.AffineInverse();float limit=float.PositiveInfinity;  // ↳ Die Probe muss die frühere Obergrenze wirklich verfehlen.
        Must(!WorldView.HitVolume(freeTable.GetAabb(),local*World.Eye.ProjectRayOrigin(pixel),local.Basis*World.Eye.ProjectRayNormal(pixel),ref limit),"Vasenhals über dem Tischumriss · "+pixel);  // ↳ Kein zufälliger Treffer auf der Tischplatte.
        World.Pick(V,air,out _,out var beyond);  // ↳ Neben dem Hals darf das Blickziel hinter dem Tisch erreichbar bleiben.
        Must(!World.HitVase(Table(),air)&&beyond!=place,"Freiraum neben dem Hals · "+air);  // ↳ Das leere Stück der Umgrenzung öffnet weder Tisch noch Vase.
        World.Pick(V,pixel,out _,out var picked);  // ↳ Erst die normale Weltwahl entscheidet über den Weg in die Einzelkarte.
        Must(picked==place&&World.HitVase(Table(),pixel)&&!Ui.Covered(pixel),"Vasenhals als eigenes Klickziel · "+pixel+" · "+picked?.Kind);  // ↳ Auch nach Laden zuerst den richtigen freien Tisch finden.
        BrushEvent(pixel,true);BrushEvent(pixel,false);yield return 0;yield return 0;  // ↳ Ein echter Weltklick muss anstelle des Gehauftrags die Vasenvorschau öffnen.
        Must(Ui.VaseDraft==wanted&&Selected==id&&TerracePart==ChairFinish.Table&&loaded.SequenceEqual(ValleyStore.Encode(V)),"Vase vom Rand ohne Auftrag oder Zahlung");  // ↳ Der Klick ändert keine Lage, Kasse oder Stielzahl.
        Hit("Vase abbrechen");yield return 0;Must(Ui.VaseDraft==null&&loaded.SequenceEqual(ValleyStore.Encode(V)),"Abbruch am freien Vasenhals");  // ↳ Der nächste Zugriff aus der steilen Ansicht bleibt möglich.
        Open("");yield return 0;  // ↳ Erneut aus dem normalen Spiel auf das Gefäß klicken.
        World.Focus(WorldView.Locate(place),5);World.Pitch=1.22f;World.Yaw=-Mathf.DegToRad(place.Degrees);World.Camera(V,0,true);yield return 0;yield return 0;  // ↳ Von oben die Keramik frei anvisieren.
        var hit=World.Eye.UnprojectPosition(moved.GlobalPosition+Vector3.Up*.064f);BrushEvent(hit,true);yield return 0;BrushEvent(hit,false);yield return 0;yield return 0;  // ↳ Einmal direkt auf die Vase klicken.
        Must(Ui.VaseDraft==wanted&&TerracePart==ChairFinish.Table&&Selected==id,"Direkte Vasenkarte am freien Tisch · "+Panel+" · "+Note);Ui.AuditFaces();  // ↳ Keine Nachbargruppe und kein neuer Strauß.
        Hit("Vase zurücksetzen");yield return 0;Hit("Vase übernehmen");yield return 0;yield return 0;  // ↳ Das Zurücksetzen braucht dieselbe Freigabe.
        Must(V.S.Bouquet==old&&V.F.Money==cash&&supply.SequenceEqual(V.S.Lots)&&Ui.HasAction("Tischvase"),"Lage zurückgesetzt, Kosten und Stiele unverändert");  // ↳ Der Weg zum Zurückholen bleibt offen.
        GD.Print("OK VASENGRIFF 3D · Vasenhals über dem Tischumriss, freier Zwischenraum, vordere Tasse, Weltklick nach Laden und Abbruch ohne Zahlung");  // ↳ Eigenständiger Nachweis für die flache Blickrichtung am frei gestellten Tisch.
        GD.Print("OK VASENPLATZ 3D · Weltklick, Untertasse, Abbruch, Winkel, Schirmsperre, Gartentisch, Laden und Rückstellung");  // ↳ Erst am Ende des vollständigen Bedienwegs melden.
    }  // ↳ Ende der Platzwahl am Tisch.
    IEnumerable<int> PatioClearanceChecks(){  // ↳ Gleichnamige Kübel gezielt auseinanderhalten und einen Antritt nutzen.
        var farm=Valley.Create(263);farm.F.Money=500;int id=farm.F.Next;const int pot=ChairFinish.Lilac;  // ↳ Die zwei Terrassen besitzen jeweils dieselbe Hortensie.
        Must(farm.Build("terrace",new(3,-4),1).Ok&&farm.Build("terrace",new(-7,6)).Ok,"Zwei Gruppen für den Antritt");  // ↳ Nur die erste Terrasse ist gedreht.
        LoadWorld(farm);Open("");Paused=true;yield return 0;yield return 0;  // ↳ Die Pausenzeit während der Vergleiche anhalten.
        Site Table()=>V.By(id)!;  // ↳ Nach einem Handgriff immer die aktuelle Terrassenkarte verwenden.
        var start=Table();decimal cash=V.F.Money;  // ↳ Kosten und Sitzlage später vollständig vergleichen.
        foreach(int key in new[]{id,id+1}){  // ↳ Beide Kübel erhalten absichtlich dasselbe Zeichen.
            Must(V.SetMark(V.By(key)!,pot,"Veilchen",0x26724a,MarkShape.Kreis,null).Ok,"Gleichnamige Einträge");  // ↳ Auch die Farbe unterscheidet die beiden nicht.
            InspectPiece(key,pot,true);yield return 0;yield return 0;Hit("Einlagern");yield return 0;  // ↳ Über die Karte einzeln ins Lager bringen.
        }  // ↳ Ende der Vorbereitung.
        var other=V.By(id+1);  // ↳ Der zweite Eintrag darf sich nicht mitändern.
        InspectPiece(id,2,true);yield return 0;Hit("Stuhl stellen");yield return 0;yield return 0;  // ↳ Genau den rechten Stuhl der ersten Terrasse auswählen.
        Ui.Widget<HSlider>("chair.x").Value=1190;Ui.Widget<HSlider>("chair.z").Value=380;Ui.Widget<HSlider>("chair.turn").Value=-90;yield return 0;yield return 0;  // ↳ Die frühere Stellfläche ist jetzt frei.
        Must(Ui.ChairDraft is {Ready:true,Number:2}&&Ui.HasAction("Stuhlposition übernehmen"),"Kein unsichtbarer Kübel im Weg");Ui.AuditFaces();  // ↳ Die Vorschau lässt die Bewegung zu.
        Hit("Stuhlposition übernehmen");yield return 0;LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));Open("");Paused=true;yield return 0;yield return 0;  // ↳ Die geänderte Lage mit beiden Lagerstücken übernehmen.
        IEnumerable<int> Search(){  // ↳ Die beiden gleichnamigen Karten über die Hofsuche aufrufen.
            Open("find");yield return 0;var field=Ui.Widget<LineEdit>("global");field.Text="Veilchen";field.EmitSignal(LineEdit.SignalName.TextChanged,field.Text);yield return 0;yield return 0;  // ↳ Die Namen allein ergeben zwei Treffer.
            Must(Ui.HasAction($"Treffer Veilchen · Lager · Terrasse #{id+1} · Violett"),"Nachbargruppe im Lager");  // ↳ Die zweite Zuordnung bleibt erhalten.
            Hit($"Treffer Veilchen · Lager · Terrasse #{id} · Violett");yield return 0;yield return 0;  // ↳ Über die dauerhafte Kennung die erste Terrasse wählen.
            Must(Selected==id&&TerracePart==pot&&Ui.ReadingSite!=id,"Genau die eingelagerte Hortensie");  // ↳ Keine schwebende Weltkarte für Lagerware.
        }  // ↳ Ende der gezielten Suche.
        foreach(int frame in Search())yield return frame;  // ↳ Der Platz ist noch belegt.
        Must(Ui.Locked("Zurückstellen")&&!Ui.HasAction("Zurückstellen")&&Table().ChairColours.PlaceTwo==new ChairPose(1190,380,-90),"Kein Kübel vor dem Stuhl");  // ↳ Auch nach dem Laden gilt die umgekehrte Sperre.
        InspectPiece(id,2,true);yield return 0;Hit("Stuhl stellen");yield return 0;Hit("Stuhl zurücksetzen");yield return 0;Hit("Stuhlposition übernehmen");yield return 0;  // ↳ Den Antritt wieder verlegen.
        foreach(int frame in Search())yield return frame;  // ↳ Dieselbe Lagerkarte erneut aufrufen.
        Hit("Zurückstellen");yield return 0;yield return 0;  // ↳ Nur die erste Hortensie zurückholen.
        Must(Table()==start&&V.By(id+1)==other&&V.MarkOf(id,pot)?.Name=="Veilchen"&&V.F.Money==cash,"Sitz, Kübel und Kasse wieder wie vorher");  // ↳ Keine neue Buchung oder Verwechslung.
        GD.Print("OK KÜBELABSTAND 3D · zwei gleichnamige Lagerkarten, freier Stuhlplatz, gesperrte und erlaubte Rückkehr nach Laden");  // ↳ Nur nach dem vollständigen Rückweg melden.
    }  // ↳ Ende der gemeinsamen Objektprobe.
    IEnumerable<int> FurnitureStorageChecks(){  // ↳ Rückweg aus dem Lager auch ohne Weltposition und ohne Auswahlreiter.
        var farm=Valley.Create(263);farm.F.Money=500;int id=farm.F.Next;  // ↳ Zwei benachbarte Gruppen mit getrennten Namen und Bauteilen.
        Must(farm.Build("terrace",new(3,-4),1).Ok&&farm.Build("terrace",new(-7,6)).Ok,"Terrassen für das Lager");  // ↳ Die zweite Terrasse dient als Vergleich.
        Must(farm.SetMark(farm.By(id)!,1,"Gartenruhe",0x552c41,MarkShape.Kreis,null).Ok,"Benannter Stuhl für die Suche");  // ↳ Das Kennzeichen bleibt nach der Einlagerung lesbar.
        LoadWorld(farm);Open("");Paused=true;yield return 0;yield return 0;  // ↳ Die laufende Pause bleibt erhalten.
        Site Table()=>V.By(id)!;  // ↳ Änderungen an der ausgewählten Instanz nach Laden erneut lesen.
        var before=ValleyStore.Encode(V);var other=V.By(id+1);var cash=V.F.Money;  // ↳ Vergleich über sieben vollständige Wege.
        for(int part=0;part<=ChairFinish.Last;part++){  // ↳ Schirm, beide Stühle, Tisch und drei Kübel.
            InspectPiece(id,part,false);yield return 0;yield return 0;  // ↳ Die Karte des Teils öffnen.
            var old=World.ChairMesh(id);var near=World.ChairMesh(id+1);  // ↳ Geteilte Modelle dürfen sich nicht gemeinsam ändern.
            Hit("Einlagern");yield return 0;yield return 0;Ui.AuditFaces();  // ↳ Auch mit großer Schrift auf Überlauf prüfen.
            Must(TerracePart==part&&Table().ChairColours.InStore(part)&&!Ui.HasAction("Einlagern")&&Ui.HasAction("Zurückstellen")&&!Ui.HasAction("Hier sitzen"),"Im Lager ohne Weltaktionen · "+part);  // ↳ Kein unsichtbarer Sitzplatz.
            Must(World.ChairMesh(id)!=old&&World.ChairMesh(id+1)==near&&V.By(id+1)==other,"Nur das eine Teil verschwindet · "+part);  // ↳ Die Nachbargruppe bleibt vollständig.
            if(part==1){  // ↳ Ohne Weltklick im neuen Hof zur gleichen Karte zurückkehren.
                LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));Open("");Paused=true;yield return 0;yield return 0;  // ↳ Eine eigene Zielsuche nach Laden.
                Open("find");yield return 0;var query=Ui.Widget<LineEdit>("global");  // ↳ Über das normale Suchfeld zum Lager.
                query.GrabFocus();query.Text="Eingelagert";query.EmitSignal(LineEdit.SignalName.TextChanged,query.Text);yield return 0;yield return 0;  // ↳ Der Suchbegriff funktioniert ohne den eigenen Namen.
                Hit($"Treffer Gartenruhe · Lager · Terrasse #{id} · links");yield return 0;yield return 0;  // ↳ Im Lager gilt die Kennung der Terrasse ohne vorgetäuschten Standort.
                Must(Panel=="info"&&TerracePart==1&&Selected==id&&Ui.ReadingSite!=id,"Kein schwebendes Schild im Hof");  // ↳ Keine falsche Position auf der Terrasse.
                KeyPress(Key.F1);yield return 0;Must(Ui.Explaining&&Ui.GuideTopic=="stuhl","Hilfe für das Möbellager");KeyPress(Key.Escape);yield return 0;  // ↳ Nur die Hilfe schließen.
                var held=ValleyStore.Encode(V);Hit("Frei stellen");yield return 0;KeyPress(Key.Escape);yield return 0;yield return 0;  // ↳ Kein Auslagern beim Werkzeugwechsel.
                Must(Panel=="info"&&TerracePart==1&&held.SequenceEqual(ValleyStore.Encode(V)),"Abbruch lässt den Stuhl eingelagert");  // ↳ Die Auswahl bleibt dieselbe.
            }
            Hit("Zurückstellen");yield return 0;yield return 0;  // ↳ Die Lage wird erst nach der Bestätigung wieder wirksam.
            Must(Table().ChairColours.OnDeck(part)&&V.F.Money==cash&&Paused&&Ui.HasAction("Einlagern"),"Rückkehr ohne Zweitkauf · "+part);  // ↳ Die Pause bleibt bestehen.
        }
        var expected=ValleyStore.Decode(before);  // ↳ Vierzehn bestätigte Aktionen schreiben je eine Meldung ins Hofbuch.
        Must(V.S.Journal.Count==expected.S.Journal.Count+14&&V.S.Journal.Take(14).Count(line=>line.Contains("Eingelagert."))==7&&V.S.Journal.Skip(14).SequenceEqual(expected.S.Journal),"Alle Lagerwege genau einmal vermerkt");  // ↳ Vorige Meldungen bleiben vollständig erhalten.
        foreach(var entry in V.S.Journal.Take(14).Reverse()){  // ↳ Den Hof unverändert lassen und nur die zugehörigen Meldungen nachbilden.
            string message=entry[(entry.IndexOf("  ·  ",StringComparison.Ordinal)+5)..];  // ↳ Entfernt ausschließlich die Tageskennung.
            expected.Say(message,true);expected.AddNotice(message,BulletinKind.Farm,id,read:true);  // ↳ Jede Bestätigung erscheint auch unter den gelesenen Hofmeldungen.
            expected.FlushNotes();expected.Observe();  // ↳ Bereits sichtbare Hinweise bleiben im selben Zustand wie im Spiel.
        }  // ↳ Nur die nachgeprüften Einträge auf den Vergleichshof übertragen.
        Must(ValleyStore.Encode(expected).SequenceEqual(ValleyStore.Encode(V)),"Sieben Lagerwege ändern nur die Meldungen");  // ↳ Keine unsichtbaren Änderungen an Eigentum oder der Kasse.
        GD.Print("OK MÖBELLAGER 3D · sieben Einzelkarten, Nachbargruppe, Lagersuche, F1, Abbruch, Rückkehr und Pause nach Laden");  // ↳ Beleg für den tatsächlich bedienten Rückweg.
    }
    IEnumerable<int> PatioPieceChecks(){  // ↳ Mit Weltklick durch die Preisanzeige und wieder zurück zur Terrasse.
        var farm=Valley.Create(263);farm.F.Money=500;int id=farm.F.Next;  // ↳ Spielbarer Hof mit benachbarter Vergleichsgruppe.
        Must(farm.Build("terrace",new(3,-4),1).Ok&&farm.Build("terrace",new(-7,6)).Ok,"Zwei gleiche Gruppen für Tisch und Kübel");  // ↳ Ausgangspreis 96 Euro.
        LoadWorld(farm);Open("");Paused=true;yield return 0;yield return 0;  // ↳ Abbruch und Freigabe müssen die Pause erhalten.
        Site Table()=>V.By(id)!;  // ↳ Nach jeder Änderung das aktuelle Modell prüfen.
        var neighbour=V.By(id+1);int count=V.S.Sites.Count;  // ↳ Der zweite Tisch wird nie ausgewählt.
        for(int piece=ChairFinish.Table;piece<=ChairFinish.Last;piece++){  // ↳ Auch die beiden ähnlichen Hortensien einzeln treffen.
            bool table=piece==ChairFinish.Table;string kind=table?"Tisch":"Kübel";  // ↳ Keine Auswahl über nummerierte Reiter.
            var slot=table?ChairPart.Platte:ChairPart.Keramik;var price=V.QuoteChair(Table(),piece,slot,0xc48639);  // ↳ Geld erst nach dem tatsächlichen Auftrag.
            var before=ValleyStore.Encode(V);decimal cash=V.F.Money;  // ↳ Mit der ganzen Sicherung statt der Anzeige vergleichen.
            Open("");World.Focus(WorldView.Locate(Table()),9);World.Yaw=-Mathf.DegToRad(Table().Degrees);World.Pitch=.85f;  // ↳ Gedrehte Gruppe mit aufgespanntem Schirm.
            World.Camera(V,0,true);yield return 0;yield return 0;var pixel=World.PiecePoint(Table(),piece);  // ↳ Am Möbel und am oberen Gefäßrand greifen.
            Must(!Ui.Covered(pixel)&&World.PieceAt(Table(),pixel)==piece,"Stück am eigenen Ort erreichbar · "+piece);  // ↳ Tisch und Mast sind verschiedene Ziele.
            BrushEvent(pixel,true);yield return 0;BrushEvent(pixel,false);yield return 0;yield return 0;  // ↳ Echte Eingabefolge.
            Must(TerracePart==piece&&Panel=="info"&&Ui.HasAction(kind+" gestalten")&&!Ui.HasAction("Hier sitzen"),"Passende Einzelkarte · "+piece);  // ↳ Keine Sitzwahl an der Pflanze.
            Ui.AuditFaces();Hit(kind+" gestalten");yield return 0;Hit("Lasur Farbfelder");yield return 0;Hit("Lasur Honig");yield return 0;yield return 0;  // ↳ Preis und Probe im selben Fenster.
            Ui.AuditFaces();Hit("Lasur abbrechen");yield return 0;Must(before.SequenceEqual(ValleyStore.Encode(V)),"Abgebrochene Vorschau kostet nichts");  // ↳ Die Ersteinrichtung bleibt erhalten.
            Hit(kind+" gestalten");yield return 0;Hit("Lasur Honig");yield return 0;Hit(kind+" beauftragen");yield return 0;yield return 0;  // ↳ Ein einziger Anstrich.
            Must(V.F.Money==cash-price.Price&&Table().ChairColours.Sample(piece,slot,id)==0xc48639&&V.By(id+1)==neighbour,"Genau ein neuer Ton und Preis · "+piece);  // ↳ Nachbar und Sitzmöbel bleiben gleich.
            Hit("Frei stellen");yield return 0;World.Focus(new(.75f,0,2.2f),12);World.Pitch=.85f;World.Yaw=0;World.Camera(V,0,true);yield return 0;yield return 0;  // ↳ Umzug auf eine freie Rasenstelle.
            var point=World.Eye.UnprojectPosition(World.OnGround(new(.27f,0,3.53f)));  // ↳ Absichtlich kein Feldmittelpunkt.
            BrushEvent(point,true);BrushEvent(point,false);yield return 0;yield return 0;Ui.Widget<HSlider>("bearing").Value=23;yield return 0;yield return 0;  // ↳ Präzise drehen.
            Must(Ui.HasAction("Platzieren")&&Plan==ChairFinish.Kind(piece),"Freie Vorschau für "+kind+" · "+Note);  // ↳ Material bleibt vorhanden.
            Hit("Platzieren");yield return 0;yield return 0;  // ↳ Einzelkarte bleibt aktiv.
            var place=V.FurnitureLocation(Table(),piece);  // ↳ Der alte Platz verliert genau dieses Modell.
            Must(Math.Abs(place.X-.27)<.001&&Math.Abs(place.Z-3.53)<.001&&place.Degrees==23&&TerracePart==piece&&V.S.Sites.Count==count+1,"Freie Lage bei 23 Grad");  // ↳ Falsches Einrasten würde hier scheitern.
            LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));Open("");Paused=true;yield return 0;yield return 0;  // ↳ Der freie Stellplatz ist gespeichert.
            World.Focus(WorldView.Locate(place),6);World.Camera(V,0,true);yield return 0;yield return 0;  // ↳ Durch die Welt am neuen Ort auswählen.
            pixel=World.PiecePoint(Table(),piece);BrushEvent(pixel,true);yield return 0;BrushEvent(pixel,false);yield return 0;yield return 0;  // ↳ Zuordnung vom Standort zum ursprünglichen Stück.
            Must(TerracePart==piece&&Ui.HasAction("Zurückstellen")&&V.FurnitureLocation(Table(),piece)==place,"Greifen nach Laden · "+piece);Ui.AuditFaces();  // ↳ Erneut auf Lesbarkeit prüfen.
            Hit("Zurückstellen");yield return 0;yield return 0;  // ↳ Keinen zweiten Kauf auslösen.
            Must(V.By(place.Id)==null&&V.S.Sites.Count==count&&Table().ChairColours.Sample(piece,slot,id)==0xc48639&&V.F.Money==cash-price.Price&&Paused,"Farbe und Pause bei Rückkehr");  // ↳ Keine Restbelegung auf dem Rasen.
        }  // ↳ Alle vier unabhängigen Wege sind vollständig durchlaufen.
        GD.Print("OK TISCHTEILE 3D · Tisch und drei Kübel, Weltklick, Vorschau, Preis, Abbruch, freie 23°, erneute Auswahl nach Laden und Rückkehr");  // ↳ Protokollmeldung nach der letzten Bestätigung.
    }  // ↳ Eigene Testwelt für freie Tischteile.
    IEnumerable<int> BorderChecks(Site terrace){  // ↳ Die echte Terrasse aus der geladenen Spielwelt bietet denselben Blickpunkt bei jeder Kameradistanz.
        var before=ValleyStore.Encode(V);var original=World.ChairMesh(terrace.Id);  // ↳ Keine Neubuchung oder Neuberechnung eines anderen Standorts beim Zoomen zulassen.
        var summer=Architecture.BorderLevels(1);  // ↳ Die Vergleichszahlen im Prüfbericht kommen vom tatsächlich aufgebauten Sommerbeet.
        for(int season=0;season<4;season++){  // ↳ Saisonale Blüte und Winterstand getrennt prüfen.
            var row=season==1?summer:Architecture.BorderLevels(season);  // ↳ Der Winter besitzt statt Kronblättern ausschließlich trockene Saatstände und Laub.
            Must(row.Petals==(season<2?280:season==2?140:0)&&row.Tip is >.5f and <1.25f,"Jahreszeit im Terrassenbeet "+season);  // ↳ Volle Blüte, halbe Blüte und ruhendes Beet.
            Must(row.Near>=3*row.Middle&&row.Middle==2*row.Far&&row.Far>0&&row.MiddleArea>row.FarArea*1.1f,"Breite der Zwischenstufe "+season);  // ↳ Die größere Kontur kostet höchstens ein Drittel der Dreiecke des Nahmodells.
        }  // ↳ Ende der vier Saisonprüfungen.
        Must(summer.Tip>.98f&&Architecture.BorderLevels(3).Tip<.85f,"Hohe Sommerähren und niedrige Winterblätter");  // ↳ Ein bloßer Farbwechsel reicht als Wuchsform nicht aus.
        var bed=WorldView.Locate(terrace)+new Vector3(-1.644f,0,0).Rotated(Vector3.Up,-Mathf.DegToRad(terrace.Degrees));  // ↳ Die feste Rabatte liegt am äußeren Rand der Terrassengruppe.
        KeyPress(Key.F10);yield return 0;Must(Photo&&!Ui.Visible,"Freier Blick auf die Pflanzen");  // ↳ Die Willkommenskarte darf weder Blütenspitzen noch Baumkronen verdecken.
        foreach(var (name,distance) in new[]{("stauden-nah",3.6f),("stauden-mitte",13f),("stauden-weit",32f),("waldrand-nah",19f),("waldrand-weit",51f),("stauden-zurueck",3.6f)}){  // ↳ Erst hinauszoomen, dann den Talrand und erneut dieselben Blüten betrachten.
            bool edge=name.StartsWith("waldrand",StringComparison.Ordinal);var centre=edge?new Vector3(-31,0,0):bed;  // ↳ Die westliche Baumkulisse bleibt vom Rand der begehbaren Welt aus erreichbar.
            World.Focus(centre,distance);World.Pitch=edge?.21f:.76f;World.Yaw=edge?Mathf.Pi*.5f:-Mathf.Pi*.5f;  // ↳ Freie Spieleransicht ohne versetzte Modelle oder Kamera außerhalb der Spielregeln.
            World.Camera(V,0,true);yield return 0;yield return 0;  // ↳ Das Bild nach der Kamerabewegung abwarten.
            Must(World.ChairMesh(terrace.Id)==original&&GetViewport().GetVisibleRect().HasPoint(World.Eye.UnprojectPosition(centre)),"Ziel und Modell beim Zoom "+name);  // ↳ Ein Blickwechsel darf weder das Beet ersetzen noch den Blickpunkt verlieren.
            Shot(name);  // ↳ Nur im ausdrücklich gewählten Bildlauf die angeforderten Ansichten für die Sichtprüfung sichern.
        }  // ↳ Ende der freien Kamerafahrt.
        KeyPress(Key.F10);yield return 0;Must(!Photo&&Ui.Visible,"Rückweg zur Sitzgruppe");  // ↳ Nach der Sichtprüfung sind wieder alle Bedienelemente verfügbar.
        Must(before.SequenceEqual(ValleyStore.Encode(V)),"Kamerafahrt ohne Hofänderung");  // ↳ Das Beet bleibt reine Zierpflanzung ohne eigene Waren oder Kosten.
        GD.Print($"OK STAUDENSTUFEN · Sommer {summer.Near} / {summer.Middle} / {summer.Far} Dreiecke, vier Jahreszeiten, Terrasse und Talrand, Rückkehr ohne Buchung");  // ↳ Getrennter Marker für Modellprüfung und Kamerafahrt.
    }  // ↳ Ende des Tests der Terrassenstauden.
    IEnumerable<int> ChairChecks(){  // ↳ Verbindet Farbauswahl, Übertragung, Abbruch und Laden.
        if(OS.GetCmdlineUserArgs().Contains("--tal-maserung")){  // ↳ Mit der Stuhlprobe lässt sich die Bildprüfung auch einzeln aufrufen.
            foreach(int moment in GrainChecks())yield return moment;  // ↳ Verwendet denselben Ablauf wie die vollständige Probe.
            yield break;  // ↳ Zusätzliche Weltwechsel sind für diese Nahaufnahmen entbehrlich.
        }  // ↳ Die regulären Stuhlproben bleiben vollständig.
        phase="Stühle";var saved=Desk;Desk=new(){HudSize=100,Size=113,Text=120,Still=true,Contrast=true,CompactNav=true,ColourAssist=true};  // ↳ Nutzt die Vergrößerung der Hausprobe.
        try{  // ↳ Stellt die persönlichen Anzeigeeinstellungen auch nach einem Fehler wieder her.
            var v=Valley.Create(263);v.F.Money=500;int id=v.F.Next;  // ↳ Beginnt mit einem Hof ohne individuelle Möbel.
            Must(v.Build("terrace",new(3,-4),1).Ok&&v.Build("path",new(0,0)).Ok&&v.Build("path",new(1,0)).Ok&&v.Build("terrace",new(-7,6)).Ok,"Zwei gleiche Sitzgruppen");  // ↳ Der Abstand von drei Kennungen nutzt dasselbe Ausgangsmodell.
            LoadWorld(ValleyStore.Decode(ValleyStore.Encode(v)));Open("");Paused=true;yield return 0;yield return 0;  // ↳ Lädt einen bisherigen Hof ohne Stuhlfarben.
            Site Seat()=>V.By(id)!;var cash=V.F.Money;var original=World.ChairMesh(id);var issues=Ui.FaceIssues.ToHashSet();int targets=0;  // ↳ Sichert Kasse, Geometrie und bestehende Hinweise.
            var nodes=World.RefreshModels(V);Must(World.ChairMesh(id+3)==original,"Gemeinsames Ausgangsmodell");  // ↳ Macht fehlerhafte Farbänderungen am dritten und vierten Stuhl sichtbar.
            foreach(var frame in BorderChecks(V.By(id+3)!))yield return frame;  // ↳ Die zweite geladene Terrasse bleibt während des Blickwechsels unverändert stehen.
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
                World.Camera(V,0,true);var p=World.OnGround(WorldView.PieceCentre(Seat(),n))+Vector3.Up*.52f;  // ↳ Bezieht Gelände und Terrassendrehung ein.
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
            foreach(int frame in GardenChairChecks(id))yield return frame;  // ↳ Prüft den bereits gekennzeichneten Stuhl am eigenen Standort außerhalb der Terrasse.
            foreach(int frame in GardenParasolChecks(id))yield return frame;  // ↳ Der Schirm desselben Tisches folgt nach der Rückkehr beider Sitze.
            foreach(int frame in TwinSeatChecks())yield return frame;
            foreach(int frame in SampleAndPatternChecks())yield return frame;  // ↳ Unterschiedliche Gruppen und Materialien trennen.
            foreach(int frame in CupPlaceChecks())yield return frame;  // ↳ Die beiden Tassen vor der Vasenprobe prüfen.
            foreach(int frame in VasePlaceChecks())yield return frame;  // ↳ Die Vase über die Tischkarte und direkt aus der Welt öffnen.
            foreach(int frame in PatioClearanceChecks())yield return frame;  // ↳ Stuhl und Kübel über dieselbe Terrassenkennung führen.
            foreach(int frame in FurnitureStorageChecks())yield return frame;  // ↳ Einlagerung vor der freien Aufstellung prüfen.
            foreach(int frame in GrainChecks())yield return frame;  // ↳ Prüft nach der Einlagerung den unabhängigen Umzug der Holzoberflächen.
            foreach(int frame in PatioPieceChecks())yield return frame;  // ↳ Bestehende Stuhlprobe um Tisch und drei Kübel ergänzen.  // ↳ Ergänzt die Einzelproben um zwei Sitze am selben Zugang mit freiem Schirm.
            var found=Ui.FaceIssues.Except(issues).ToArray();Must(found.Length==0,string.Join(" / ",found));  // ↳ Untersucht Beschriftungen und Bedienflächen.
            GD.Print($"OK STUHLFARBEN 3D · {GetWindow().Size} · {targets} Ziele · zwei Tische, getrennte Teile, Pipette, Abbruch, 2,17 €, Modellwechsel und 22° nach Laden");  // ↳ Kennzeichnet den erfolgreich geprüften Ablauf.
        }finally{Desk=saved;Paused=false;}  // ↳ Gibt die Anzeige und die Simulation an den nächsten Lauf zurück.
    }  // ↳ Schließt die Stuhlprobe ab.
}  // ↳ Beendet die Erweiterung des Weltprüflaufs.
