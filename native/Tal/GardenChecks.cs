using Godot;  // ↳ Importiert Godot
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Landscape  // ↳ Definiert die Klasse Landscape
{  // ↳ Beginn von Landscape
    sealed partial class Geometry  // ↳ Definiert die Klasse Geometry
    {  // ↳ Beginn von Geometry
        internal bool FlowerLods(){  // ↳ Definiert FlowerLods mit Rückgabetyp bool
            bool Valid(List<int> indices)=>indices.Count>0&&indices.Count%3==0&&  // ↳ Definiert die lokale Funktion Valid
                indices.All(i=>i>=0&&i<Vertices.Count)&&indices.Any(i=>Colors[i].A>.5f)&&  // ↳ Ruft indices.All auf
                indices.Any(i=>Vertices[i].Y<=0);  // ↳ Ruft indices.Any mit i=>Vertices[i].Y<=0 auf
            return Vertices.All(p=>p.IsFinite())&&Normals.All(n=>n.IsFinite())&&  // ↳ Liefert Vertices.All(p=>p.IsFinite())&&Normals.All…
                Triangles.Count>distant.Count&&distant.Count>skyline.Count&&  // ↳ Verknüpft die Teilausdrücke mit >
                Valid(Triangles)&&Valid(distant)&&Valid(skyline);  // ↳ Ruft Valid mit Triangles auf
        }  // ↳ Ende von FlowerLods
    }  // ↳ Ende von Geometry

    internal void FlowerChecks(Valley garden,Camera3D eye)  // ↳ Definiert die Aktion FlowerChecks
    {  // ↳ Beginn von FlowerChecks
        int original=density;  // ↳ Initialisiert original mit density
        var saved=ValleyStore.Encode(garden);  // ↳ Initialisiert saved mit ValleyStore.Encode(garden)
        HashSet<(int Kind,Transform3D Pose)> Roots()=>wildflowers  // ↳ Definiert die lokale Funktion Roots
            .SelectMany((c,i)=>c.Poses.Select(p=>(i,p))).ToHashSet();  // ↳ Ergänzt die Argumente von wildflowers .SelectMany
        var initial=Roots();  // ↳ Initialisiert initial mit Roots()
        var previous=new HashSet<(int Kind,Transform3D Pose)>();  // ↳ Initialisiert previous mit ein neues Objekt vom Typ HashSet<(int Kind,Transform3D Pose)>
        for(int i=0;i<wildflowers.Length;i++){  // ↳ Wiederholt den Schritt, solange i<wildflowers.Length
            if(!GrassClump(new Random(unchecked((int)borderSeed+i*179)),true,i,true).FlowerLods())  // ↳ Bricht mit new InvalidOperationException… ab, falls !GrassClump(new Random(unchecked((int…
                throw new InvalidOperationException($"Entfernungsstufen am Blütensaum {i}");  // ↳ Bricht mit new InvalidOperationException… ab
        }  // ↳ Ende von Zählschleife
        for(int level=0;level<4;level++){  // ↳ Wiederholt den Schritt, solange level<4
            Density(level);  // ↳ Ruft Density mit level auf
            var roots=Roots();  // ↳ Initialisiert roots mit Roots()
            if(!RootedFringe||roots.Count!=WaysideBlooms||  // ↳ Lehnt die Eingabe mit InvalidOperationException ab, falls !RootedFringe||roots.Count!…
                (level==0?roots.Count!=0:!previous.IsProperSubsetOf(roots)||wildflowers.Any(c=>c.Count==0)))  // ↳ Ergänzt die Bedingung !RootedFringe||roots.Count!…
                throw new InvalidOperationException($"Versetzte oder fehlende Blütengruppen {level}");  // ↳ Lehnt die Eingabe mit InvalidOperationException ab
            int framed=roots.Count(r=>eye.IsPositionInFrustum(r.Pose.Origin));  // ↳ Initialisiert framed mit roots.Count(r=>eye.IsPositionInFrustum(r…
            GD.Print($"OK BLÜTENSAUM · Stufe {level} · {framed}/{roots.Count} Wurzeln im Kamerabereich · Mohn {wildflowers[0].Count} · Margeriten {wildflowers[1].Count} · Salbei {wildflowers[2].Count} · Kerbel {wildflowers[3].Count} · Lavendel {wildflowers[Lavender].Count}");  // ↳ Gibt $"OK BLÜTENSAUM · Stufe {level}… aus
            previous=roots;  // ↳ Setzt previous auf roots
        }  // ↳ Ende von Zählschleife
        // Horste und Flecken (BP-101.02): Auf Üppig steht die Mehrzahl der Gruppen nahe einer Gruppe derselben Art.
        // Eine zufällige Art je Meter ergäbe in denselben dichten Flecken nur etwa jede zweite solche Nachbarschaft.
        var spots=previous.Select(r=>(r.Kind,At:new Vector2(r.Pose.Origin.X,r.Pose.Origin.Z))).ToList();  // ↳ Wurzeln der höchsten Dichte mit ihrer Art.
        int kin=spots.Count(a=>spots.Any(b=>b.Kind==a.Kind&&b.At!=a.At&&a.At.DistanceTo(b.At)<2.2f));  // ↳ Zählt Gruppen mit einer gleichen Art im Umkreis von 2,2 m.
        float kinship=kin/(float)Math.Max(1,spots.Count);  // ↳ Anteil der Gruppen, die in einem Fleck ihrer Art stehen.
        var faces=Enumerable.Range(0,wildflowers.Length).Select(i=>GrassClump(new Random(unchecked((int)borderSeed+i*179)),true,i,true).Triangles.Count/3).ToArray();  // ↳ Dreiecke je Horst in der Nahansicht als Maß für die Bildlast.
        if(kinship<.65f)throw new InvalidOperationException($"Wiesenblumen ohne Flecken gleicher Art {kin}/{spots.Count}");  // ↳ Bunte Einzelpunkte statt Flecken gelten als Fehler, zufällige Arten liegen bei rund 49 %.
        GD.Print($"OK BLÜTENHORSTE · Üppig · {kin} von {spots.Count} Gruppen mit gleicher Art im Umkreis von 2,2 m ({kinship*100:F0} %) · Dreiecke je Horst Mohn {faces[0]}, Margeriten {faces[1]}, Salbei {faces[2]}, Kerbel {faces[3]}, Lavendel {faces[Lavender]}");  // ↳ Belegt Flecken und Bildlast je Art.
        // Buy a real path on a copy. Both the replacement and restoring
        // the example must rebuild the edge without touching the live farm.
        var trial=ValleyStore.Decode(saved);  // ↳ Initialisiert trial mit ValleyStore.Decode(saved)
        static Cell At(Transform3D pose)=>new(Mathf.FloorToInt(pose.Origin.X),Mathf.FloorToInt(pose.Origin.Z));  // ↳ Definiert die lokale Funktion At
        var cell=wildflowers[Lavender].Poses.Select(At).Distinct().First(c=>trial.BuildLine("path",[c]).Ok);  // ↳ Initialisiert cell mit wildflowers[Lavender].Poses.Select(At)…
        Sync(trial);  // ↳ Ruft Sync mit trial auf
        if(!RootedFringe||Roots().Any(r=>At(r.Pose)==cell))  // ↳ Lehnt die Eingabe mit InvalidOperationException ab, falls !RootedFringe||Roots().Any(r=>At(r.Pose)…
            throw new InvalidOperationException("Blüten auf dem neuen Weg");  // ↳ Lehnt die Eingabe mit InvalidOperationException ab
        Sync(garden);  // ↳ Ruft Sync mit garden auf
        if(!previous.SetEquals(Roots()))throw new InvalidOperationException("Veränderter Saum nach Laden");  // ↳ Lehnt die Eingabe mit InvalidOperationException ab, falls !previous.SetEquals(Roots())
        MowingChecks();  // ↳ Prüft die Einzelmahd unabhängig vom bereits bebauten Schaugarten.
        Sync(garden);  // ↳ Stellt vor dem abschließenden Vergleich wieder den Schaugarten dar.
        Density(original);  // ↳ Ruft Density mit original auf
        if(!initial.SetEquals(Roots())||!ValleyStore.Encode(garden).SequenceEqual(saved))  // ↳ Lehnt die Eingabe mit InvalidOperationException ab, falls !initial.SetEquals(Roots()…
            throw new InvalidOperationException("Blütensaum änderte den Garten");  // ↳ Lehnt die Eingabe mit InvalidOperationException ab
        GD.Print("OK BLÜTENWECHSEL · fünf Arten in drei Entfernungsstufen, vier Dichten, Wegbau und Rückkehr zum unveränderten Schaugarten");  // ↳ Gibt "OK BLÜTENWECHSEL · fünf Arten… aus
    }  // ↳ Ende von FlowerChecks

    void MowingChecks()  // ↳ Prüft große und kleine Blütengruppen auf derselben reproduzierbaren Startwiese.
    {  // ↳ Beginn von MowingChecks
        static Cell At(Vector3 p)=>new(Mathf.FloorToInt(p.X),Mathf.FloorToInt(p.Z));  // ↳ Ordnet auch westliche Wurzeln ihrer tatsächlichen Schnittzelle zu.
        HashSet<(int Kind,Vector3 Root)> Blooms(int level){  // ↳ Vergleicht Standorte samt Art unabhängig von der Reihenfolge im Grafikpuffer.
            Density(level);  // ↳ Verwendet dieselbe Umschaltung wie die Grafikeinstellung.
            var roots=wildflowers.SelectMany((c,i)=>c.Poses.Select(p=>(i,p.Origin))).ToHashSet();  // ↳ Erfasst alle fünf Arten.
            foreach(var sector in sectors.Where(s=>s.Petals)){  // ↳ Erfasst zusätzlich die kleinen Wiesenblüten ohne GPU-Rücklesen.
                var points=sector.FlowerRoots!;  // ↳ Nur Blütensektoren führen die sichtbaren Wurzeln.
                if(points.Count!=sector.Batch.VisibleInstanceCount)throw new InvalidOperationException("Blütenzahl und Grafikpuffer weichen ab");  // ↳ Ignoriert keine verwaiste Instanz.
                roots.UnionWith(points.Select(p=>(-1,p)));  // ↳ Unterscheidet kleine Gruppen von den fünf modellierten Arten.
            }  // ↳ Ende der Sektoren
            return roots;  // ↳ Gibt eine von der nächsten Umschaltung unabhängige Kopie zurück.
        }  // ↳ Ende von Blooms
        var lawn=Valley.Create(263);  // ↳ Beginnt ohne Aufträge oder angelegte Beete.
        Sync(lawn);  // ↳ Zeigt die Startwiese im echten Landschaftsknoten.
        var before=Enumerable.Range(0,4).Select(Blooms).ToArray();  // ↳ Sichert je Dichte alle unveränderten Standorte.
        foreach(bool small in new[]{false,true}){  // ↳ Schneidet in zwei unabhängigen Durchläufen je genau eine Zelle.
            var meadow=ValleyStore.Decode(ValleyStore.Encode(lawn));  // ↳ Verwendet für beide Aufträge denselben ungemähten Hof.
            var cell=before.Skip(1).SelectMany(b=>b.Where(r=>(r.Kind<0)==small).Select(r=>At(r.Root)).OrderBy(c=>c.Z).ThenBy(c=>c.X))  // ↳ Bevorzugt eine schon bei niedriger Dichte sichtbare Blüte.
                .First(c=>meadow.InspectMowing([c],false,out _,out _).Ok);  // ↳ Wählt nur erreichbare eigene Wiese ohne Blühsaumschutz.
            if(!meadow.MowBrush([cell],margin:false).Ok)throw new InvalidOperationException("Einzelmahd nicht angenommen");  // ↳ Beauftragt den Spieler über den Mähpinsel.
            meadow=ValleyStore.Decode(ValleyStore.Encode(meadow));  // ↳ Lädt den offenen Auftrag vor dem ersten Arbeitsschritt.
            Sync(meadow);  // ↳ Prüft beim Schnitt die Aktualisierung am selben Hofobjekt.
            if(!meadow.Player.Jobs.SelectMany(Valley.MowingSquares).SequenceEqual([cell])||!Blooms(3).SetEquals(before[3]))  // ↳ Der Auftrag darf noch nichts entfernen.
                throw new InvalidOperationException("Ziel oder Blüten vor der Mahd verändert");  // ↳ Trennt Auftragsfehler vom tatsächlichen Schnitt.
            for(int i=0;i<1000&&meadow.Busy;i++)meadow.Advance(.2);  // ↳ Lässt den Spieler hinlaufen und mähen.
            for(int pass=0;pass<2;pass++){  // ↳ Vergleicht sofort nach dem Schnitt und nach erneutem Laden.
                if(pass==1)meadow=ValleyStore.Decode(ValleyStore.Encode(meadow));  // ↳ Prüft die gespeicherte Vegetation ohne laufenden Auftrag.
                Sync(meadow);  // ↳ Aktualisiert die sichtbaren Wurzeln vor jeder Dichteänderung.
                if(meadow.Busy||meadow.FloraAt(cell) is not {Height:23,Flowers:9,Shrubs:0})throw new InvalidOperationException("Einzelmahd nicht abgeschlossen");  // ↳ Verlangt das tatsächliche Schnittergebnis.
                for(int level=3;level>=0;level--)  // ↳ Prüft zuerst ohne Dichtewechsel und danach alle niedrigeren Einstellungen.
                    if(!Blooms(level).SetEquals(before[level].Where(r=>At(r.Root)!=cell)))  // ↳ Kein Rest am Ziel und kein Verlust an anderer Stelle.
                        throw new InvalidOperationException($"Mahd an {cell} bei Dichte {level}, Ladeprobe {pass}");  // ↳ Meldet die betroffene Darstellung.
            }  // ↳ Ende der Ladeprobe
            for(int day=0;day<40&&meadow.FloraAt(cell).Flowers<=46;day++)  // ↳ Wartet begrenzt auf natürlichen Nachwuchs.
                if(!meadow.Finish().Ok)throw new InvalidOperationException("Tageswechsel nach Mahd blockiert");  // ↳ Verwendet den regulären Tagesabschluss.
            Sync(meadow);  // ↳ Holt den nachgewachsenen Bestand aus der Simulation.
            if(meadow.FloraAt(cell).Flowers<=46||!Blooms(3).Where(r=>At(r.Root)==cell).ToHashSet().SetEquals(before[3].Where(r=>At(r.Root)==cell)))  // ↳ Nachbarzellen dürfen sich während der vergangenen Tage entwickeln.
                throw new InvalidOperationException($"Blüten an {cell} nicht standorttreu nachgewachsen");  // ↳ Prüft genaue Lage und Art der zurückgekehrten Blüten.
        }  // ↳ Ende der beiden Einzelaufträge
        GD.Print("OK WIESENMAHD · Einzelauftrag ohne Blühsaum, vier Dichten, andere Blüten unverändert, Auftrag und Schnitt geladen, Nachwuchs am selben Ort");  // ↳ Bestätigt die vollständige Probe.
    }  // ↳ Ende von MowingChecks
}  // ↳ Ende von Landscape

public partial class Main  // ↳ Definiert die Klasse Main
{  // ↳ Beginn von Main
    void VolumeChecks()  // ↳ Definiert die Aktion VolumeChecks
    {  // ↳ Beginn von VolumeChecks
        float worst=0;  // ↳ Initialisiert worst mit 0
        foreach(float pitch in new[]{0,.07f,.34f,.51f,.72f})foreach(float roll in new[]{-.05f,.04f}){  // ↳ Verarbeitet jedes pitch aus new[]{0,.07f,.34f,.51f,.72f}
            var n=Vector3.Up.Rotated(Vector3.Right,pitch).Rotated(Vector3.Back,roll);  // ↳ Initialisiert n mit Vector3.Up.Rotated(Vector3.Right,pitch)…
            float last=-1;  // ↳ Initialisiert last mit -1
            foreach(float f in new[]{.01f,.06f,.19f,.32f,.5f,.77f,.94f,1f}){  // ↳ Verarbeitet jedes f aus new[]{.01f,.06f,.19f,.32f,.5f,.77f,.94f…
                float plane=Person.WaterPlane(n,f);  // ↳ Initialisiert plane mit Person.WaterPlane(n,f)
                Must(plane>last,"Pegel muss mit der Menge steigen");  // ↳ Prüft „Pegel muss mit der Menge steigen“
                last=plane;  // ↳ Setzt last auf plane
                // Independent sum of uniformly spaced vertical columns.
                int points=0;  // ↳ Initialisiert points mit 0
                double amount=0;  // ↳ Initialisiert amount mit 0
                for(int i=-60;i<=60;i++)for(int j=-60;j<=60;j++){  // ↳ Wiederholt den Schritt, solange i<=60
                    if(i*i+j*j>3600)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls i*i+j*j>3600
                    float h=(plane-n.X*i*(.119f/60)-n.Z*j*(.138f/60))/n.Y;  // ↳ Initialisiert h mit (plane-n.X*i*(.119f/60)-n.Z*j*(.138f/60)…
                    points++;amount+=Math.Clamp((h+.124f)/.235f,0,1);  // ↳ Erhöht points um eins
                }  // ↳ Ende von Zählschleife
                worst=Math.Max(worst,Math.Abs((float)(amount/points)/.85f-f));  // ↳ Setzt worst auf den größeren Wert aus (worst,Math.Abs((float)(amount/points)/…
            }  // ↳ Ende von Schleife über new[]{.01f,.06f,.19f,.32f,…
        }  // ↳ Ende von Schleife über new[]{-.05f,.04f}
        Must(worst<.001f,"Füllstand in der gekippten Kanne "+worst);  // ↳ Prüft worst<.001f
        var player=World.Actor(V.Player);  // ↳ Initialisiert player mit World.Actor(V.Player)
        var jug=player.GetNode<MeshInstance3D>("Gießkanne").Mesh;  // ↳ Initialisiert jug mit player.GetNode<MeshInstance3D>("Gießkanne"…
        using var data=jug.SurfaceGetArrays(0);  // ↳ Initialisiert data mit jug.SurfaceGetArrays(0)
        var pointsOnFace=data[(int)Mesh.ArrayType.Vertex].AsVector3Array()  // ↳ Initialisiert pointsOnFace mit ein Array aus data[(int)Mesh.ArrayType.Vertex]…
            .Where(p=>Math.Abs((p-Person.RoseTip).Dot(Person.RoseAxis))<.00005f).ToArray();  // ↳ Ergänzt die Argumente von data[(int)Mesh.ArrayType…
        var holes=new HashSet<Vector3>();  // ↳ Initialisiert holes mit ein neues Objekt vom Typ HashSet<Vector3>
        for(int i=0;i<17;i++){  // ↳ Wiederholt den Schritt, solange i<17
            var mouth=Person.Nozzle(i);  // ↳ Initialisiert mouth mit Person.Nozzle(i)
            Must(holes.Add(mouth)&&Math.Abs(pointsOnFace.Min(p=>p.DistanceTo(mouth))-.0037f)<.00001f&&  // ↳ Prüft holes.Add(mouth)&&Math.Abs…
                pointsOnFace.Count(p=>p.DistanceTo(mouth)<.00372f)>=12,"Messingbrause "+i);  // ↳ Verknüpft die Teilausdrücke mit >=
        }  // ↳ Ende von Zählschleife
        Must(data[(int)Mesh.ArrayType.Color].AsColorArray().Select(c=>c.A).Distinct().Count()>=3,  // ↳ Prüft „Emaille, Stahlreifen und Messing“
            "Emaille, Stahlreifen und Messing");  // ↳ Übergibt "Emaille, Stahlreifen und Messing"
        GD.Print("OK GIESSBRAUSE · 17 Bohrungen am bewegten Brausekopf, Emaille, Stahl und Messing");  // ↳ Gibt "OK GIESSBRAUSE · 17 Bohrungen… aus
        GD.Print("OK KANNENVOLUMEN · 80 Füllstände mit Neigung und Seitwärtsbewegung, Abweichung unter 0,1 Prozentpunkten");  // ↳ Gibt "OK KANNENVOLUMEN · 80… aus
    }  // ↳ Ende von VolumeChecks

    // Sample sight lines against physical bars, fittings and benches. This
    // measures the available opening through the glass, not perceived quality.
    void GlassSight(Site glass)  // ↳ Definiert die Aktion GlassSight
    {  // ↳ Beginn von GlassSight
        var door=World.GlassDoor(glass.Id);  // ↳ Initialisiert door mit World.GlassDoor(glass.Id)
        var house=door.GetParent<MeshInstance3D>();  // ↳ Initialisiert house mit door.GetParent<MeshInstance3D>()
        List<Vector3> faces=[];  // ↳ Initialisiert faces mit []
        foreach(var part in house.GetChildren().OfType<MeshInstance3D>().Where(p=>p.Visible).Prepend(house)){  // ↳ Nur sichtbare Bauteile verdecken, ein eingezogenes Gewebe nicht.
            for(int i=0;i<part.Mesh.GetSurfaceCount();i++){  // ↳ Wiederholt den Schritt, solange i<part.Mesh.GetSurfaceCount()
                if(part.Mesh.SurfaceGetMaterial(i)?.ResourceName=="Klarglas")continue;  // ↳ Wechselt zum nächsten Durchlauf, falls part.Mesh.SurfaceGetMaterial(i)?…
                using var arrays=part.Mesh.SurfaceGetArrays(i);  // ↳ Initialisiert arrays mit part.Mesh.SurfaceGetArrays(i)
                var p=arrays[(int)Mesh.ArrayType.Vertex].AsVector3Array();  // ↳ Initialisiert p mit arrays[(int)Mesh.ArrayType.Vertex]…
                var ix=arrays[(int)Mesh.ArrayType.Index].AsInt32Array();  // ↳ Initialisiert ix mit arrays[(int)Mesh.ArrayType.Index]…
                var pose=part.GlobalTransform;  // ↳ Initialisiert pose mit part.GlobalTransform
                foreach(int j in ix)faces.Add(pose*p[j]);  // ↳ Verarbeitet jedes j aus ix
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Schleife über house.GetChildren()…
        using var frame=new TriangleMesh();  // ↳ Initialisiert frame mit ein neues Objekt vom Typ TriangleMesh
        frame.CreateFromFaces(faces.ToArray());  // ↳ Ruft frame.CreateFromFaces mit faces.ToArray() auf
        var eye=World.Eye;  // ↳ Initialisiert eye mit World.Eye
        int Open(float height){  // ↳ Definiert die lokale Funktion Open
            int clear=0;  // ↳ Initialisiert clear mit 0
            for(int i=-4;i<=4;i++)for(int j=-4;j<=4;j++){  // ↳ Wiederholt den Schritt, solange i<=4
                var at=house.GlobalTransform*new Vector3(i*.21f,height,j*.21f);  // ↳ Initialisiert at mit house.GlobalTransform*new Vector3(i*.21f…
                using var hit=frame.IntersectSegment(eye.GlobalPosition,at);  // ↳ Initialisiert hit mit frame.IntersectSegment(eye.GlobalPosition…
                if(hit.Count==0&&eye.IsPositionInFrustum(at))clear++;  // ↳ Erhöht clear um eins, falls hit.Count==0&&eye.IsPositionInFrustum(at…
            }  // ↳ Ende von Zählschleife
            return clear;  // ↳ Liefert clear
        }  // ↳ Ende von Open
        float Span(Vector3 centre){  // ↳ Definiert die lokale Funktion Span
            var d=eye.GlobalBasis.X*.83f;  // ↳ Initialisiert d mit eye.GlobalBasis.X*.83f
            return (eye.UnprojectPosition(centre+d)-eye.UnprojectPosition(centre-d)).Length();  // ↳ Liefert (eye.UnprojectPosition(centre+d)-eye…
        }  // ↳ Ende von Span
        float width=Span(house.GlobalPosition+Vector3.Up*.41f);  // ↳ Initialisiert width mit Span(house.GlobalPosition+Vector3.Up*.41f)
        int soil=Open(.398f),leaves=Open(.83f);  // ↳ Legt soil, leaves vom Typ int an
        Must(width>=135&&soil>=50&&leaves>=57,$"Glasblick {width} · Erde {soil} · Blatt {leaves}");  // ↳ Prüft width>=135&&soil>=50&&leaves>=57
        GD.Print($"OK GLASBLICK · Beetbreite {width:F1} px, freie Strahlen zum Boden {soil}/81 und zum Laub {leaves}/81 durch den Baukörper");  // ↳ Gibt $"OK GLASBLICK · Beetbreite… aus
    }  // ↳ Ende von GlassSight

    void RoofChecks(Site glass)  // ↳ Definiert die Aktion RoofChecks
    {  // ↳ Beginn von RoofChecks
        const int half=WeatherView.MapSide/2;  // ↳ Initialisiert half mit WeatherView.MapSide/2
        using var img=Image.CreateEmpty(half*2,half*2,false,Image.Format.Rgbaf);  // ↳ Initialisiert img mit Image.CreateEmpty(half*2,half*2,false…
        for(int angle=0;angle<360;angle+=15){  // ↳ Wiederholt den Schritt, solange angle<360
            var house=glass with {At=new(-6,1),Skew=angle%90,Dir=angle/90};  // ↳ Initialisiert house mit eine Kopie von glass mit angepassten Werten
            img.Fill(new(0,0,0,0));  // ↳ Ruft img.Fill mit new(0,0,0,0) auf
            WeatherView.MarkRoof(img,house,.18f);  // ↳ Ruft WeatherView.MarkRoof auf
            var (a,u)=WeatherView.Mouth(house,.18f,1);  // ↳ Setzt var (a,u) auf WeatherView.Mouth(house,.18f,1)
            var (other,w)=WeatherView.Mouth(house,.18f,-1);  // ↳ Setzt var (other,w) auf WeatherView.Mouth(house,.18f,-1)
            var centre=new Vector3((float)house.X,.334f,(float)house.Z);  // ↳ Initialisiert centre mit ein neues Objekt vom Typ Vector3
            Must(((a+other)*.5f).IsEqualApprox(centre)&&u.IsEqualApprox(-w)&&Math.Abs(u.Length()-1)<.0001f&&  // ↳ Prüft ((a+other)*.5f).IsEqualApprox…
                (a-centre).Dot(new(u.X,0,u.Y))>Architecture.GlassWidth*.5f,"Fallrohre "+angle);  // ↳ Verknüpft die Teilausdrücke mit >
            var (dx,dz)=house.Shape.World(0,3.8);  // ↳ Setzt var (dx,dz) auf house.Shape.World(0,3.8)
            Must(img.GetPixel(Mathf.FloorToInt((float)dx)+half,Mathf.FloorToInt((float)dz)+half).A==0,"Regenschutz vor der Tür");  // ↳ Prüft „Regenschutz vor der Tür“
            foreach(double x in new[]{-2.37,0,2.37})foreach(double z in new[]{-1.86,0,1.86}){  // ↳ Verarbeitet jedes x aus new[]{-2.37,0,2.37}
                var (px,pz)=house.Shape.World(x,z);  // ↳ Setzt var (px,pz) auf house.Shape.World(x,z)
                var r=img.GetPixel((int)Math.Floor(px)+half,(int)Math.Floor(pz)+half);  // ↳ Initialisiert r mit img.GetPixel((int)Math.Floor(px)+half,(int…
                var p=new Vector2((float)px-r.R,(float)pz-r.G).Rotated(1-r.A);  // ↳ Initialisiert p mit new Vector2((float)px-r.R,(float)pz-r.G)…
                float y=r.B-Math.Abs(p.Y)*2*Architecture.GlassRise/Architecture.GlassDepth;  // ↳ Initialisiert y mit r.B-Math.Abs(p.Y)*2*Architecture…
                Must(Math.Abs(p.X-x)+Math.Abs(p.Y-z)<.001&&Math.Abs(y-(3.231-.939*Math.Abs(z)/1.88))<.001,  // ↳ Prüft Math.Abs(p.X-x)+Math.Abs(p.Y-z)<…
                    "Regenschutz am Glasdach "+angle);  // ↳ Übergibt "Regenschutz am Glasdach "+angle
            }  // ↳ Ende von Schleife über new[]{-1.86,0,1.86}
        }  // ↳ Ende von Zählschleife
        var rainfall=new WeatherView();  // ↳ Initialisiert rainfall mit ein neues Objekt vom Typ WeatherView
        try{  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
            World.AddChild(rainfall);  // ↳ Hängt rainfall in den Szenenbaum ein
            rainfall.Build(World.Eye);rainfall.Configure(1,false);  // ↳ Ruft rainfall.Build mit World.Eye auf
            rainfall.UpdateRoofs(V);  // ↳ Ruft rainfall.UpdateRoofs mit V auf
            rainfall.UpdateWeather(1,"rain",10,false,V.Airflow);  // ↳ Ruft rainfall.UpdateWeather auf
            float wet=rainfall.Runoff;  // ↳ Initialisiert wet mit rainfall.Runoff
            Must(rainfall.Outlets==2&&rainfall.Flowing&&wet>.25f,"Regenrinne");  // ↳ Prüft „Regenrinne“
            rainfall.UpdateWeather(18,"sun",10,true,V.Airflow);  // ↳ Ruft rainfall.UpdateWeather auf
            Must(rainfall.Runoff==wet,"Dachablauf in Pause");  // ↳ Prüft „Dachablauf in Pause“
            rainfall.UpdateWeather(1,"sun",10,false,V.Airflow);  // ↳ Ruft rainfall.UpdateWeather auf
            Must(rainfall.Runoff<wet&&rainfall.Runoff>0,"Ablauf nach Schauer");  // ↳ Prüft „Ablauf nach Schauer“
            rainfall.UpdateWeather(6,"sun",10,false,V.Airflow);  // ↳ Ruft rainfall.UpdateWeather auf
            Must(!rainfall.Flowing&&rainfall.Runoff==0,"Trockenes Fallrohr");  // ↳ Prüft „Trockenes Fallrohr“
        }finally{rainfall.Free();}  // ↳ Ende von geschützter Abschnitt
        GD.Print("OK REGENRINNE · zwei Ausläufe in 24 Drehungen, Pause, Nachlauf und Versiegen");  // ↳ Gibt "OK REGENRINNE · zwei Ausläufe… aus
        var vent=World.Vent(glass.Id);  // ↳ Initialisiert vent mit World.Vent(glass.Id)
        float actual=vent.Angle;  // ↳ Initialisiert actual mit vent.Angle
        // Der Flügel zeigt die Lüftung aus dem Spielstand (BP-045.06): ohne Eintrag geschlossen, von Hand ganz offen.
        Must(Mathf.IsEqualApprox(actual,Architecture.RoofVent.Opening(V.GlassOpening(glass.Id))),"Dachflügel nach der Lüftung im Spielstand");  // ↳ Bild und Kern stimmen überein.
        Must(Architecture.RoofVent.Opening(0)==0&&Architecture.RoofVent.Opening(-1)==0&&  // ↳ Zu und fremde Werte unter null bleiben zu.
            Architecture.RoofVent.Opening(2)==Architecture.RoofVent.Lift&&Architecture.RoofVent.Opening(1)==Architecture.RoofVent.Lift,  // ↳ Ganz offen ist der bisherige Hub.
            "Geschlossener und ganz offener Flügel");  // ↳ Grenzen der Stellung.
        float last=-1;  // ↳ Initialisiert last mit -1
        for(int i=0;i<12;i++){  // ↳ Wiederholt den Schritt, solange i<12
            vent.Pose(Architecture.RoofVent.Opening(i/11f));  // ↳ Zwölf Stellungen von zu bis ganz offen.
            Must(vent.End.DistanceTo(vent.Tip)<.0001f&&vent.Tip.Y>last&&  // ↳ Prüft vent.End.DistanceTo(vent.Tip)<…
                Math.Abs(vent.Elbow.DistanceTo(vent.Base)-.393f)<.0001f,"Gelenke der Dachlüftung "+i);  // ↳ Verknüpft die Teilausdrücke mit <
            last=vent.Tip.Y;  // ↳ Setzt last auf vent.Tip.Y
        }  // ↳ Ende von Zählschleife
        Must(vent.Tip.Y-vent.Base.Y>.55f,"Hub Dachflügel");  // ↳ Prüft „Hub Dachflügel“
        vent.Pose(actual);  // ↳ Ruft vent.Pose mit actual auf
        GD.Print("OK DACHFLÜGEL · Lüftung aus dem Spielstand, zu und ganz offen, zwölf Scherenstellungen");  // ↳ Meldet Bild und Stellung des Flügels.
        GD.Print("OK REGENDACH · 24 Drehungen, First und beide Traufen, freier Vorplatz");  // ↳ Gibt "OK REGENDACH · 24 Drehungen,… aus
    }  // ↳ Ende von RoofChecks

    void GroundChecks(Site glass)  // ↳ Definiert die Aktion GroundChecks
    {  // ↳ Beginn von GroundChecks
        var land=World.GetChildren().OfType<Landscape>().Single();  // ↳ Initialisiert land mit den eindeutigen Treffer aus World.GetChildren()…
        var scene=land.Contacts;  // ↳ Initialisiert scene mit land.Contacts
        var lane=V.S.Sites.First(b=>b.Kind=="path");  // ↳ Initialisiert lane mit V.S.Sites.First(b=>b.Kind=="path")
        var gravel=(MeshInstance3D)Lanes.Model(lane with{Pavers=false},5);  // ↳ Initialisiert gravel mit (MeshInstance3D)Lanes.Model(lane…
        var pavement=(MeshInstance3D)Lanes.Model(lane with{Pavers=true},15);  // ↳ Initialisiert pavement mit (MeshInstance3D)Lanes.Model(lane…
        try{  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
            using var chips=gravel.Mesh.SurfaceGetArrays(0);  // ↳ Initialisiert chips mit gravel.Mesh.SurfaceGetArrays(0)
            using var flags=pavement.Mesh.SurfaceGetArrays(0);  // ↳ Initialisiert flags mit pavement.Mesh.SurfaceGetArrays(0)
            var vertices=flags[(int)Mesh.ArrayType.Vertex].AsVector3Array();  // ↳ Initialisiert vertices mit flags[(int)Mesh.ArrayType.Vertex]…
            var marks=flags[(int)Mesh.ArrayType.TexUV].AsVector2Array();  // ↳ Initialisiert marks mit flags[(int)Mesh.ArrayType.TexUV]…
            var edge=vertices.Where((v,i)=>marks[i].Y>.9f&&Math.Abs(v.X+.5f)<.00001f).ToArray();  // ↳ Initialisiert edge mit ein Array aus vertices.Where((v,i)=>marks[i].Y>.9f&&Math…
            Must(edge.Length==6&&edge.All(v=>vertices.Any(p=>p.IsEqualApprox(v+Vector3.Right)))&&  // ↳ Prüft „Fugen und Kiesweg“
                chips[(int)Mesh.ArrayType.TexUV].AsVector2Array().Any(v=>v.Y<-.5f),"Fugen und Kiesweg");  // ↳ Ruft Any mit v=>v.Y<-.5f auf
        }finally{gravel.Free();pavement.Free();}  // ↳ Ende von geschützter Abschnitt
        GD.Print("OK PFLASTERRELIEF · versetzte Steinreihen, sechs bündige Randpunkte und Kies am Wegrand");  // ↳ Gibt "OK PFLASTERRELIEF · versetzte… aus
        int updates=land.FringeUpdates,flowers=land.WaysideBlooms;  // ↳ Legt updates, flowers vom Typ int an
        var soil=V.F.Find(glass.Id)!.Soil;  // ↳ Initialisiert soil mit V.F.Find(glass.Id)!.Soil
        int last=soil.Moisture;  // ↳ Initialisiert last mit soil.Moisture
        soil.Moisture=(last+1)%101;land.Sync(V);  // ↳ Setzt soil.Moisture auf (last+1)%101
        soil.Moisture=last;land.Sync(V);  // ↳ Setzt soil.Moisture auf last
        var forms=land.GetChildren().OfType<MultiMeshInstance3D>()  // ↳ Initialisiert forms mit land.GetChildren().OfType<MultiMeshInstanc…
            .Where(n=>n.Name.ToString().StartsWith("Wiese",StringComparison.Ordinal)&&n.Name!="Wiesenrand")  // ↳ Ergänzt die Argumente von land.GetChildren()…
            .Select(n=>n.Multimesh.Mesh).Distinct().Count();  // ↳ Ergänzt die Argumente von land.GetChildren()…
        Must(forms>=4&&land.VergeCount>100&&land.RootedFringe&&updates==land.FringeUpdates,  // ↳ Prüft forms>=4&&land.VergeCount>100&&l…
            $"Wiesensaum {forms} · {land.VergeCount} · {land.RootedFringe} · {updates}/{land.FringeUpdates}");  // ↳ Übergibt $"Wiesensaum {forms} · {land.VergeCount} ·…
        Must(flowers>0&&land.WaysideBlooms==flowers,"Blütensaum bleibt verwurzelt");  // ↳ Prüft „Blütensaum bleibt verwurzelt“
        GD.Print($"OK WIESENSAUM · {flowers} Gruppen aus Mohn, Margeriten, Salbei, Kerbel und Lavendel, {forms} Grasformen, {land.VergeCount} verwurzelte Büschel, stabil beim Gießen");  // ↳ Gibt $"OK WIESENSAUM · {flowers}… aus
        land.FlowerChecks(V,World.Eye);  // ↳ Ruft land.FlowerChecks auf
        var front=glass.Shape.World(0,Architecture.GlassDepth*.5+.32);  // ↳ Initialisiert front mit glass.Shape.World(0,Architecture…
        Must(scene.At(new((float)front.Item1,0,(float)front.Item2))>100,"Kontakt an der Eingangsstufe");  // ↳ Prüft „Kontakt an der Eingangsstufe“

        using var field=new GroundContact();  // ↳ Initialisiert field mit ein neues Objekt vom Typ GroundContact
        using var material=new ShaderMaterial();  // ↳ Initialisiert material mit ein neues Objekt vom Typ ShaderMaterial
        var model=Architecture.Model("glass");  // ↳ Initialisiert model mit Architecture.Model("glass")
        try{  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
            var dict=new Dictionary<int,(Node3D,string)>{{glass.Id,(model,"")}};  // ↳ Initialisiert dict mit ein neues Objekt vom Typ Dictionary<int,(Node3D,string)>
            model.Position=new(2,0,3);  // ↳ Setzt model.Position auf eine neue Instanz mit (2,0,3)
            model.RotationDegrees=new(0,-45,0);  // ↳ Setzt model.RotationDegrees auf eine neue Instanz mit (0,-45,0)
            field.Update(dict,material);  // ↳ Ruft field.Update auf
            Vector3 At(float x,float z)=>model.Transform*new Vector3(x,0,z);  // ↳ Definiert die lokale Funktion At
            int baseShadow=field.At(At(0,2.21f));  // ↳ Initialisiert baseShadow mit field.At(At(0,2.21f))
            int threshold=field.At(At(0,2.42f));  // ↳ Initialisiert threshold mit field.At(At(0,2.42f))
            Must(baseShadow>100&&threshold<baseShadow&&threshold>0&&field.At(At(0,2.92f))==0&&  // ↳ Prüft „Schräger Sockel und auslaufender Schatten“
                field.At(At(-2.39f,0))>100,"Schräger Sockel und auslaufender Schatten");  // ↳ Verknüpft die Teilausdrücke mit >
            field.Update(dict,material);  // ↳ Ruft field.Update auf
            Must(field.Revision==1,"Unveränderte Grundrisse erneut gezeichnet");  // ↳ Prüft „Unveränderte Grundrisse erneut gezeichnet“
            var old=At(-2.39f,0);  // ↳ Initialisiert old mit At(-2.39f,0)
            model.Position+=new Vector3(12,0,0);  // ↳ Ergänzt model.Position um new Vector3(12,0,0)
            field.Update(dict,material);  // ↳ Ruft field.Update auf
            Must(field.At(old)==0&&field.At(At(-2.39f,0))>100,"Schatten nach dem Versetzen");  // ↳ Prüft „Schatten nach dem Versetzen“
            dict.Clear();field.Update(dict,material);  // ↳ Leert dict
            Must(field.At(At(-2.39f,0))==0,"Schatten nach dem Entfernen");  // ↳ Prüft „Schatten nach dem Entfernen“
        }finally{model.Free();}  // ↳ Ende von geschützter Abschnitt
        GD.Print("OK SOCKEL · Stufe und Fundament am gedrehten Gewächshaus, Auslauf, Versetzen und Entfernen");  // ↳ Gibt "OK SOCKEL · Stufe und Fundament… aus
    }  // ↳ Ende von GroundChecks

    void MaterialAgeChecks(){  // ↳ Definiert die Aktion MaterialAgeChecks
        var copy=ValleyStore.Decode(ValleyStore.Encode(V));  // ↳ Initialisiert copy mit ValleyStore.Decode(ValleyStore.Encode(V))
        var added=copy.S.Sites.Where(t=>t.Kind=="terrace").MaxBy(t=>t.Id)!;  // ↳ Initialisiert added mit copy.S.Sites.Where(t=>t.Kind=="terrace")…
        Must(added.BuiltDay==copy.F.Day&&SurfaceHistory.Trace(copy,added).R==0&&  // ↳ Prüft „Baualter bei Bestand und neuem Sitzplatz“
            SurfaceHistory.Trace(copy,copy.Home).R>.11f,"Baualter bei Bestand und neuem Sitzplatz");  // ↳ Verknüpft die Teilausdrücke mit >
        Must(copy.Finish().Ok&&SurfaceHistory.Trace(copy,added).R>0,"Alter nach Tageswechsel");  // ↳ Prüft „Alter nach Tageswechsel“
        var lamp=copy.S.Sites.MaxBy(t=>t.Id)!;  // ↳ Initialisiert lamp mit copy.S.Sites.MaxBy(t=>t.Id)!
        Must(lamp.Kind=="lamp"&&copy.Build("lamp",lamp.At,lamp.Dir,lamp.Id).Ok&&  // ↳ Prüft „Standzeit beim Versetzen“
            copy.By(lamp.Id)!.StandingDays(copy.F.Day)==1,"Standzeit beim Versetzen");  // ↳ Verknüpft die Teilausdrücke mit ==
        int idx=copy.S.Sites.FindIndex(t=>t.Id==added.Id);  // ↳ Initialisiert idx mit copy.S.Sites.FindIndex(t=>t.Id==added.Id)
        copy.S.Sites[idx]=added with{BuiltDay=copy.F.Day+1};  // ↳ Setzt copy.S.Sites[idx] auf eine Kopie von added mit angepassten Werten
        bool rejected=false;  // ↳ Initialisiert rejected mit false
        try{ValleyStore.Encode(copy);}catch(InvalidDataException){rejected=true;}  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
        Must(rejected,"Baujahr in der Zukunft");  // ↳ Prüft „Baujahr in der Zukunft“
        GD.Print("OK BAUALTER · Bestand, Neubau, Tageswechsel, Versetzen und Prüfung des Bautages");  // ↳ Gibt "OK BAUALTER · Bestand, Neubau,… aus
    }  // ↳ Ende von MaterialAgeChecks

    // Identical farm, starting level and work phase. Only the player's
    // requested volume changes. Both previews must survive cancellation.
    void MeasuredFlowChecks(){  // ↳ Definiert die Aktion MeasuredFlowChecks
        (float radius,int drops) Sample(decimal litres){  // ↳ Definiert die lokale Funktion Sample
            LoadWorld(Example());  // ↳ Ruft LoadWorld mit Example() auf
            var glass=V.S.Sites.Single(site=>site.Kind=="glass");  // ↳ Initialisiert glass mit den eindeutigen Treffer aus V.S.Sites
            var water=V.S.Water;  // ↳ Initialisiert water mit V.S.Water
            water.Fill();  // ↳ Ruft water.Fill auf
            decimal total=water.Total,can=water.Can;  // ↳ Legt total, can vom Typ decimal an
            World.Focus(WorldView.Locate(glass),6);World.Camera(V,0,true);  // ↳ Ruft World.Focus auf
            Must(V.Irrigate(glass.At,glass.At,litres).Ok,"Dosierung "+litres);  // ↳ Prüft V.Irrigate(glass.At,glass.At…
            var worker=World.Actor(V.Player);  // ↳ Initialisiert worker mit World.Actor(V.Player)
            for(int i=0;i<3200;i++){  // ↳ Wiederholt den Schritt, solange i<3200
                V.Advance(.0125);  // ↳ Rückt die Simulation um .0125 vor
                if(V.Player.Action!="water")continue;  // ↳ Wechselt zum nächsten Durchlauf, falls V.Player.Action!="water"
                World.Display(V,.0125f,false);  // ↳ Ruft World.Display auf
                if(worker.Phase<.49f)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls worker.Phase<.49f
                var sample=(World.WetRadius,worker.Specks);  // ↳ Initialisiert sample mit (World.WetRadius,worker.Specks)
                Must(worker.Dose==litres&&sample.Specks>0&&sample.WetRadius>0&&worker.GripError("water")<.001f&&  // ↳ Prüft worker.Dose==litres&&sample…
                    Math.Abs(worker.AppliedLitres-(float)litres*.5f)<.09f*(float)litres&&water.Total==total,  // ↳ Verknüpft die Teilausdrücke mit <
                    $"Menge und Hand am Griff {litres} l bei {worker.Phase} · {worker.AppliedLitres} l");  // ↳ Übergibt $"Menge und Hand am Griff {litres} l bei…
                V.Cancel();World.Display(V,.01f,false);  // ↳ Ruft V.Cancel auf
                Must(water.Total==total&&water.Can==can&&World.WetBed==0,"Abbruch der Dosis "+litres);  // ↳ Prüft water.Total==total&&water.Can=…
                return sample;  // ↳ Liefert sample
            }  // ↳ Ende von Zählschleife
            throw new InvalidOperationException("Gießstelle nicht erreicht");  // ↳ Lehnt die Eingabe mit InvalidOperationException ab
        }  // ↳ Ende von Sample
        var few=Sample(.25m);var many=Sample(5.75m);  // ↳ Initialisiert few mit Sample(.25m)
        Must(many.radius>few.radius*2.7f&&many.drops>few.drops*2,"Unterschied der Wassergaben");  // ↳ Prüft „Unterschied der Wassergaben“
        GD.Print($"OK GIESSSTRAHL · 0,25 / 5,75 l · {few.drops} / {many.drops} Tropfen · Radius {few.radius:0.00} / {many.radius:0.00} m · beide abgebrochen");  // ↳ Gibt $"OK GIESSSTRAHL · 0,25 / 5,75 l… aus
    }  // ↳ Ende von MeasuredFlowChecks

    // Kleinstes Rechteck um Bildpunkte, etwa um den Rand eines Beets so, wie die Kamera ihn zeigt.
    static Rect2 Box(IEnumerable<Vector2> points){  // ↳ Umgibt jeden der Punkte.
        Rect2? box=null;foreach(var p in points)box=box?.Expand(p)??new(p,Vector2.Zero);  // ↳ Beginnt am ersten Punkt und wächst mit jedem weiteren.
        return box??default;  // ↳ Ohne Punkte ein leeres Rechteck.
    }  // ↳ Ende von Box
    IEnumerable<int> FormChecks()  // ↳ Definiert FormChecks mit Rückgabetyp IEnumerable<int>
    {  // ↳ Beginn von FormChecks
        foreach(var style in new[]{PlotStyle.Oval,PlotStyle.Triangle,PlotStyle.Polygon}){  // ↳ Verarbeitet jedes style aus new[]{PlotStyle.Oval,PlotStyle.Triangle…
            LoadWorld(Valley.Create(263));yield return 0;  // ↳ Ruft LoadWorld mit Valley.Create(263) auf
            Hit("Beete");yield return 0;  // ↳ Löst „Beete“ im Test aus
            Hit(style==PlotStyle.Oval?"Oval":style==PlotStyle.Triangle?"Dreieck":"Freiform");yield return 0;  // ↳ Ruft Hit auf
            Hit("Hochbeet");yield return 0;  // ↳ Löst „Hochbeet“ im Test aus
            Draft=style==PlotStyle.Polygon?[new(0,0),new(4,0),new(4,1),new(1,1),new(1,4),new(0,4)]:[new(0,0),new(3,3)];  // ↳ Setzt Draft auf je nach style==PlotStyle.Polygon entweder [new(0,0),new(4,0… oder [new(0,0),new(3,3…
            UpdateDraft();yield return 0;  // ↳ Ruft UpdateDraft auf
            Must(BedPreview?.Ready.Count==1&&BedPreview.Form?.Style==style,"Einzelbeet in der Vorschau");  // ↳ Prüft „Einzelbeet in der Vorschau“
            Hit("Vormerken");yield return 0;  // ↳ Löst „Vormerken“ im Test aus
            LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;  // ↳ Ruft LoadWorld auf
            Hit("Beete");yield return 0;Hit("Phase öffnen");yield return 0;  // ↳ Löst „Beete“ im Test aus
            Hit("Beete anlegen");Drain();yield return 0;  // ↳ Löst „Beete anlegen“ im Test aus
            var site=V.S.Sites.Single(b=>b.Kind=="bed");  // ↳ Initialisiert site mit den eindeutigen Treffer aus V.S.Sites
            var form=site.Form!;  // ↳ Initialisiert form mit site.Form!
            Must(site.Raised&&form.Style==style&&World.Contact(.12f,.12f)<  // ↳ Prüft „Beetform und Randkontakt“
                (style==PlotStyle.Polygon?.43f:.2f),"Beetform und Randkontakt");  // ↳ Ergänzt die Argumente von Must
            int id=site.Id;  // ↳ Initialisiert id mit site.Id
            V.F.Seeds["chive"]=(int)Math.Ceiling(form.Area/4);  // ↳ Setzt V.F.Seeds["chive"] auf (int)Math.Ceiling(form.Area/4)
            Must(V.Order("sow",site.At,"chive").Ok,"Schnittlauch säen");Drain();  // ↳ Prüft „Schnittlauch säen“
            Must(V.F.Seeds["chive"]==0,"Passende Saatmenge");  // ↳ Prüft „Passende Saatmenge“
            var plant=V.F.Find(id)!;  // ↳ Initialisiert plant mit V.F.Find(id)!
            plant.Age=plant.Definition.Days;plant.Round=plant.Definition.Cycles-1;  // ↳ Setzt plant.Age auf plant.Definition.Days
            LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;  // ↳ Ruft LoadWorld auf
            var mesh=World.CropLayer(id);  // ↳ Initialisiert mesh mit World.CropLayer(id)
            using var batch=mesh.SurfaceGetArrays(0);  // ↳ Initialisiert batch mit mesh.SurfaceGetArrays(0)
            var pivots=System.Runtime.InteropServices.MemoryMarshal.Cast<byte,Half>(  // ↳ Initialisiert pivots mit ein Array aus System.Runtime.InteropServices…
                batch[(int)Mesh.ArrayType.Custom0].AsByteArray().AsSpan()).ToArray();  // ↳ Übergibt batch[(int)Mesh.ArrayType.Custom0]…
            var roots=new HashSet<Vector2>();  // ↳ Initialisiert roots mit ein neues Objekt vom Typ HashSet<Vector2>
            for(int i=0;i<pivots.Length;i+=2)roots.Add(new((float)pivots[i]+form.Centre.X,(float)pivots[i+1]+form.Centre.Y));  // ↳ Wiederholt den Schritt, solange i<pivots.Length
            Must(roots.Count==Bloom.Planting.For(plant).Plants&&roots.All(p=>form.Contains(p.X,p.Y)&&World.Contact(p.X,p.Y)>.24f),  // ↳ Prüft „Wurzeln und Höhe im freien Hochbeet“
                "Wurzeln und Höhe im freien Hochbeet");  // ↳ Übergibt "Wurzeln und Höhe im freien Hochbeet"
            if(style==PlotStyle.Polygon){  // ↳ Das ungeteilte L lässt die Mitte seines umschließenden Rechtecks frei.
                Must(V.At(Valley.CentreOf(site))?.Id!=id,"Freie Mitte des L-Beets");  // ↳ Die Gegenprobe muss ohne Korrektur die falsche Messzelle treffen.
                Ui.ProbePlant(false);Inspect(id,false);yield return 0;Hit("Standort");yield return 0;  // ↳ Öffnet die Messung über die Beetkarte ohne Gerät oder Modell.
                Must(Ui.MeasuredSite==id&&Ui.HasAction("Verlauf & Pflege")&&!Ui.HasAction("Pflanzenrat"),"Standort des ganzen L-Beets ohne KI");  // ↳ Der Pflegeweg bleibt am richtigen Beet, die Beratung bleibt gesperrt.
                Ui.EndProbe();Open("");yield return 0;  // ↳ Kehrt vor dem Rückschnitt zur gewohnten Geräteauswahl zurück.
                GD.Print("OK BEETMESSPUNKT · L-Beet nach Laden, Standort und Pflege ohne Pflanzenrat");  // ↳ Belegt den Weg nach echter Aussaat und erneutem Laden.
            }  // ↳ Die Gegenprobe verändert weder die Pflanze noch ihren Wasserbedarf.
            Inspect(id,true);yield return 0;  // ↳ Ruft Inspect auf
            Hit("Zurückschneiden");Drain();yield return 0;  // ↳ Löst „Zurückschneiden“ im Test aus
            Must(V.F.Find(id) is {Crop:"chive",Ready:false},"Austrieb nach Klick");  // ↳ Prüft „Austrieb nach Klick“
            Inspect(id,true);yield return 0;Hit("Kultur entfernen");yield return 0;  // ↳ Ruft Inspect auf
            Must(!V.Busy,"Entfernung erst nach Bestätigung");  // ↳ Prüft „Entfernung erst nach Bestätigung“
            Hit("Entfernen bestätigen");Drain();yield return 0;  // ↳ Löst „Entfernen bestätigen“ im Test aus
            Must(V.F.Find(id) is {Crop:""}&&V.By(id)?.Form?.Style==style,"Form nach Entfernen");  // ↳ Prüft „Form nach Entfernen“
        }  // ↳ Ende von Schleife über new[]{PlotStyle.Oval…
        LoadWorld(Valley.Create(263));yield return 0;  // ↳ Ruft LoadWorld mit Valley.Create(263) auf
        Must(V.PrepareBeds([new(0,0),new(3,3)],PlotStyle.Oval,raised:true).Ok,"Rundes Mischbeet");Drain();yield return 0;  // ↳ Prüft „Rundes Mischbeet“
        var circle=V.S.Sites.Single(b=>b.Kind=="bed");  // ↳ Initialisiert circle mit den eindeutigen Treffer aus V.S.Sites
        Inspect(circle.Id,true);yield return 0;  // ↳ Ruft Inspect auf
        Hit("Mischkultur");yield return 0;  // ↳ Öffnet die Mischkultur über den Knopf im Beetfenster.
        KeyPress(Key.F1);yield return 0;Must(Ui.Explaining&&Ui.GuideTopic=="mixed","Hilfe zur Mischkultur · "+Ui.GuideTopic);  // ↳ F1 erklärt das Teilen statt der allgemeinen Hilfe (BP-136.01).
        KeyPress(Key.Escape);yield return 0;Must(!Ui.Explaining&&Panel=="mixed","Mischkultur nach der Hilfe");  // ↳ Escape schließt nur die Hilfe, die Teilung bleibt offen.
        // Die Mischkultur ist ein Seitenfenster: Kopf- und Werkzeugleiste bleiben, Lage und Größe folgen den Einstellungen, und die
        // Vorschau der Teilung deckt auch im vergrößerten oder links angedockten Fenster genau das Beet. Bisher fehlten die Leisten,
        // das Fenster stand fest rechts in Grundgröße.
        int deskSize=Desk.Size,deskDock=Desk.Dock;var seenIssues=Ui.FaceIssues.ToHashSet();  // ↳ Bedienvorgaben und Befunde der Regeln vor der Probe.
        try{  // ↳ Stellt die Vorgaben auch nach einem Fehlschlag wieder her.
            foreach(var (size,dock) in new[]{(100,1),(113,1),(100,-1)}){  // ↳ Grundgröße rechts, vergrößert rechts, links angedockt.
                Desk.Size=size;Desk.Dock=dock;Ui.DrawnForms=[];yield return 0;yield return 0;  // ↳ Zwei Bilder in der neuen Lage.
                var forms=Ui.DrawnForms.ToArray();  // ↳ Umrisse beider Bilder, zuletzt die beiden Teile der Vorschau aus dem Weltdurchgang.
                Rect2 bed=Box(circle.Form!.Rim.Select(v=>World.Eye.UnprojectPosition(World.OnGround(new(v.X,Architecture.FieldLift+.13f,v.Y))))),  // ↳ Rand des Hochbeets im Bild, in der Höhe der Vorschau.
                    drawn=forms.Length>=2?Box(forms[^2].Points.Concat(forms[^1].Points)):default;  // ↳ Beide Teile zusammen, so wie sie im Bild liegen.
                Ui.AuditFaces();var fresh=Ui.FaceIssues.Where(i=>!seenIssues.Contains(i)||i.StartsWith("Weltmarke im Fenster",StringComparison.Ordinal)).ToArray();  // ↳ Neue Befunde und jede Weltmarke im Fenster, links angedockt auch Band und Navigation ohne Überlagerung.
                Must(Ui.InPanel&&Ui.HasAction("Ausruhen")&&bed.Position.DistanceTo(drawn.Position)<2&&bed.End.DistanceTo(drawn.End)<2&&fresh.Length==0,  // ↳ Seitenfenster mit Leisten, Vorschau genau auf dem Beet, keine neue Regelmeldung.
                    $"Mischkultur als Seitenfenster · {size} % {(dock<0?"links":"rechts")} · Leisten {Ui.HasAction("Ausruhen")} · Vorschau {drawn} · Beet {bed} · "+string.Join(" / ",fresh));  // ↳ Nennt Lage, Leisten, beide Rechtecke und Befunde.
            }  // ↳ Ende der drei Lagen.
        }finally{Desk.Size=deskSize;Desk.Dock=deskDock;Ui.DrawnForms=null;}  // ↳ Keine bleibende Änderung der Bedienvorgaben.
        Hit("Bereich teilen");yield return 0;  // ↳ Teilt das runde Beet in zwei Halbkreise.
        var one=V.At(new(0,1))!;var two=V.At(new(3,1))!;  // ↳ Initialisiert one mit V.At(new(0,1))!
        Must(one.Id!=two.Id&&one.BedNumber==two.BedNumber&&Math.Abs(one.Area+two.Area-4*Math.PI)<1e-5,"Flächen der Halbkreise");  // ↳ Prüft „Flächen der Halbkreise“
        Must(V.Order("sow",one.At,"radish").Ok&&V.Buy("chive",2).Ok&&V.Order("sow",two.At,"chive").Ok,"Zwei Kulturen");Drain();  // ↳ Prüft „Zwei Kulturen“
        foreach(var tile in V.F.Tiles)tile.Age=tile.Definition.Days;  // ↳ Verarbeitet jedes tile aus V.F.Tiles
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;  // ↳ Ruft LoadWorld auf
        Must(World.CropLayer(one.Id).GetSurfaceCount()>0&&World.CropLayer(two.Id).GetSurfaceCount()>0,"Zwei Kulturen sichtbar");  // ↳ Prüft „Zwei Kulturen sichtbar“
        foreach(var part in new[]{one,two}){  // ↳ Verarbeitet jedes part aus new[]{one,two}
            Must(Enumerable.Range(0,part.Form!.Rim.Count).Count(i=>!part.Form.OutsideEdge(i))==1,"Keine Trennbretter");  // ↳ Prüft „Keine Trennbretter“
            Inspect(part.Id,true);yield return 0;  // ↳ Ruft Inspect auf
            Hit("Kultur entfernen");yield return 0;Hit("Entfernen bestätigen");Drain();yield return 0;  // ↳ Löst „Kultur entfernen“ im Test aus
        }  // ↳ Ende von Schleife über new[]{one,two}
        Inspect(two.Id,true);yield return 0;  // ↳ Ruft Inspect auf
        Hit("Mischkultur");yield return 0;Hit("Alle Bereiche vereinen");yield return 0;  // ↳ Löst „Mischkultur“ im Test aus
        Must(V.F.Tiles.Count==1&&V.By(circle.Id)?.Form?.Style==PlotStyle.Oval,"Kreis wiederhergestellt");  // ↳ Prüft „Kreis wiederhergestellt“
        LoadWorld(Valley.Create(263));yield return 0;  // ↳ Ruft LoadWorld mit Valley.Create(263) auf
        Must(V.PrepareBeds([new(0,0),new(4,0),new(4,4),new(0,4)],PlotStyle.Polygon).Ok,"Großes Beet");Drain();  // ↳ Prüft „Großes Beet“
        var wide=V.S.Sites.Single(b=>b.Kind=="bed");  // ↳ Initialisiert wide mit den eindeutigen Treffer aus V.S.Sites
        Must(V.Order("sow",wide.At,"radish").Ok,"Große Aussaat");Drain();  // ↳ Prüft „Große Aussaat“
        Must(V.Order("water",wide.At).Ok,"Großes Beet gießen");Drain();  // ↳ Prüft „Großes Beet gießen“
        Must(V.Finish().Ok,"Wachstumsnacht");LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;  // ↳ Prüft „Wachstumsnacht“
        var grown=V.F.Find(wide.Id)!;  // ↳ Initialisiert grown mit V.F.Find(wide.Id)!
        Must(Bloom.Planting.For(grown).Plants==64&&Enumerable.Range(0,64).All(i=>World.SignalAt(wide,i)==V.Specimen(grown,i)),  // ↳ Prüft „64 individuelle Wuchsorte auf 16 m²“
            "64 individuelle Wuchsorte auf 16 m²");  // ↳ Übergibt "64 individuelle Wuchsorte auf 16 m²"
        GD.Print("OK BEETFLÄCHE · 16 m², vier Saatportionen, 64 individuelle Pflanzen nach Gießen, Wachstum und Laden");  // ↳ Gibt "OK BEETFLÄCHE · 16 m², vier… aus
        GD.Print("OK MISCHBEET · Kreis in zwei Halbkreise teilen, Flächen, ein Außenrand, Radieschen und Schnittlauch, laden, getrennt räumen und vereinen");  // ↳ Gibt "OK MISCHBEET · Kreis in zwei… aus
        GD.Print("OK BEETKONTUR · Kreis, Dreieck und L als einzelne Hochbeete, Vorschau, Vorlage laden, Wurzeln, Höhenkontakt, Schnitt und bestätigtes Entfernen");  // ↳ Gibt "OK BEETKONTUR · Kreis, Dreieck… aus
        LoadWorld(Valley.Create(263));yield return 0;  // ↳ Ruft LoadWorld mit Valley.Create(263) auf
        World.Focus(new(2,0,1),20);World.Pitch=.87f;World.Yaw=0;World.Camera(V,0,true);yield return 0;  // ↳ Ruft World.Focus auf
        Hit("Beete");yield return 0;  // ↳ Öffnet wie beim ersten Einstieg die Einzelformen.
        Must(InkBed&&Ui.HasAction("Pinsel")&&Ui.HasAction("Freiform")&&!Ui.Shows("Gruppen"),"Einzelformen ohne Gruppenwerkzeuge");  // ↳ Zeigt nur die vier passenden Formen.
        foreach(var f in BrushClick("Fein 10 cm"))yield return f;  // ↳ Wählt die feine Rasterspitze am Bildschirm.
        Must(FineBed,"Feinraster über die Pinselzeile");  // ↳ Die kurze Beschriftung behält ihre Bedienkennung.
        foreach(var f in BrushClick("Frei"))yield return f;  // ↳ Kehrt ohne Umweg zur freien Spur zurück.
        Must(InkBed&&InkMode=="Malen","Freier Pinsel nach Rasterwechsel");  // ↳ Prüft die tatsächliche Ausrichtung statt nur die Anzeige.
        foreach(var f in BrushClick("Beetgruppe"))yield return f;  // ↳ Öffnet die Gruppe über einen sichtbaren Reiter.
        Must(Layout==PlotStyle.Rectangle&&Ui.HasAction("Umriss")&&Ui.HasAction("Punkte")&&!Ui.Shows("Pinsel"),"Beetgruppe mit vier eigenen Werkzeugen");  // ↳ Stellt die Oberfläche auf Gruppen um.
        foreach(var f in BrushClick("Gruppen"))yield return f;  // ↳ Wählt den Stempel über die bisherige Kennung.
        Plot(0,0,2,0);yield return 0;Plot(4,2);yield return 0;  // ↳ Ruft Plot auf
        Must(BedPreview?.Ready.Count==3,"Zwei getrennte Beetstriche");  // ↳ Prüft die unveränderte Stempelfunktion.
        Must(Ui.Locked("Einzelformen")&&Ui.TipFor("Einzelformen").Contains("löse")&&Draft!=null,"Stempelentwurf vor Reiterwechsel geschützt");  // ↳ Erklärt den sicheren Wechsel vor der nächsten Eingabe.
        Plot(4,2);yield return 0;  // ↳ Ruft Plot auf
        Must(BedPreview?.Ready.Count==2,"Stelle aus dem Beetpinsel nehmen");  // ↳ Prüft „Stelle aus dem Beetpinsel nehmen“
        StepPoint(false);yield return 0;  // ↳ Ruft StepPoint mit false auf
        Hit("Beete anlegen");Drain();yield return 0;  // ↳ Löst „Beete anlegen“ im Test aus
        Must(V.F.Tiles.Count==3&&V.At(new(2,2))==null,"Keine ungewollte Verbindung");  // ↳ Prüft „Keine ungewollte Verbindung“
        LoadWorld(Valley.Create(263));yield return 0;  // ↳ Ruft LoadWorld mit Valley.Create(263) auf
        World.Focus(new(2,0,1),20);World.Pitch=.87f;World.Yaw=0;World.Camera(V,0,true);yield return 0;  // ↳ Ruft World.Focus auf
        Hit("Mehr");yield return 0;Hit("Rasen mähen");yield return 0;Hit("Mähpinsel");yield return 0;  // ↳ Löst „Mehr“ im Test aus
        void LawnStroke(int ax,int az,int bx,int bz){  // ↳ Drückt und löst wie Plot, aber auf Zehntelmeter genau.
            var a=World.Eye.UnprojectPosition(World.OnGround(new((ax+.5f)/FieldBrush.FineScale,0,(az+.5f)/FieldBrush.FineScale)));  // ↳ Bildpunkt über der Pixelmitte am Anfang.
            var b=World.Eye.UnprojectPosition(World.OnGround(new((bx+.5f)/FieldBrush.FineScale,0,(bz+.5f)/FieldBrush.FineScale)));  // ↳ Bildpunkt über der Pixelmitte am Ende.
            Must(!Ui.Covered(a)&&!Ui.Covered(b),$"Mähspur verdeckt {a} oder {b}");  // ↳ Keine Klicks unter dem Bedienfeld.
            QaInput=true;  // ↳ Erlaubt nur die beiden folgenden Ereignisse.
            _Input(new InputEventMouseButton{Position=a,ButtonIndex=MouseButton.Left,Pressed=true});  // ↳ Setzt den Pinsel an.
            _Input(new InputEventMouseButton{Position=b,ButtonIndex=MouseButton.Left,Pressed=false});  // ↳ Hebt ihn am Ende des Strichs ab.
            QaInput=false;  // ↳ Sperrt weitere Eingaben.
        }  // ↳ Ende des Strichs.
        LawnStroke(5,5,25,5);yield return 0;LawnStroke(25,25,25,25);yield return 0;  // ↳ Runder Strich über die Meter (0,0) bis (2,0) und ein getrennter Tupfer im Meter (2,2).
        var lawn=Draft?.ToHashSet()??[];  // ↳ Die tatsächlich gemalte Spur in Zehntelmetern, unabhängig von der Bildschirmgröße der Probe.
        var mown=lawn.Select(FieldBrush.Metre).Where(c=>V.FloraAt(c).Cuttable).ToHashSet();int area=LawnPixels;  // ↳ Angeschnittene Meter und die tatsächlich überstrichene Fläche.
        Must(!V.Busy&&lawn.Count>0&&mown.IsSupersetOf([new(0,0),new(1,0),new(2,0),new(2,2)])&&!lawn.Any(p=>p.Z is >=12 and <=18),$"Mähvorschau · {lawn.Count} Pixel · {string.Join(" ",mown)}");  // ↳ Zwei runde Spuren, dazwischen bleibt ein freier Streifen.
        Hit("Jetzt mähen");yield return 0;  // ↳ Löst „Jetzt mähen“ im Test aus
        Must(V.Player.Jobs.SelectMany(Valley.MowingSquares).ToHashSet().SetEquals(mown)&&V.Player.Jobs.Sum(Valley.MowingPixels)==area,"Mähauftrag");  // ↳ Halte und Fläche wie in der Vorschau.
        Drain();  // ↳ Ruft Drain auf
        GD.Print($"OK PINSELWAHL · zwei getrennte Striche, Abwahl, Rücknahme, drei Beete und {Valley.MownArea(area)} runde Mähspur auf der Wiese");  // ↳ Nennt die tatsächlich gemähte Fläche.
    }  // ↳ Ende von FormChecks

    IEnumerable<int> BedStyleChecks()  // ↳ Definiert BedStyleChecks mit Rückgabetyp IEnumerable<int>
    {  // ↳ Beginn von BedStyleChecks
        foreach(bool paint in new[]{false,true}){  // ↳ Prüft die gleiche Höhenänderung beim Rechteck und beim runden Pinselabdruck.
            LoadWorld(Valley.Create(263));  // ↳ Ruft LoadWorld mit Valley.Create(263) auf
            yield return 0;  // ↳ Gibt 0 als nächsten Wert aus
            Hit("Beete");yield return 0;  // ↳ Löst „Beete“ im Test aus
            if(!paint){Hit("Beetgruppe");yield return 0;}  // ↳ Der Rechteckvergleich liegt im Reiter für Beetgruppen.
            Hit(paint?"Meterpinsel":"Rechteck");yield return 0;  // ↳ Die frühere 2 × 2 m große Vergleichsfläche bleibt ein eigener Prüffall.
            Must(!RaisedBeds,"Neue Beete zunächst ebenerdig");  // ↳ Prüft „Neue Beete zunächst ebenerdig“
            Hit("Hochbeet");Draft=[new(0,0)];UpdateDraft();yield return 0;  // ↳ Löst „Hochbeet“ im Test aus
            Hit("Vormerken");yield return 0;  // ↳ Löst „Vormerken“ im Test aus
            LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;  // ↳ Ruft LoadWorld auf
            Hit("Beete");yield return 0;Hit("Phase öffnen");yield return 0;  // ↳ Löst „Beete“ im Test aus
            Must(RaisedBeds&&V.Phase(0) is {Raised:true},"Hochbeet als Vorlage");  // ↳ Prüft „Hochbeet als Vorlage“
            Hit("Beete anlegen");yield return 0;  // ↳ Löst „Beete anlegen“ im Test aus
            Must(V.Player.Jobs.Single().Raised,"Bauart im Auftrag");  // ↳ Prüft „Bauart im Auftrag“
            Drain();yield return 0;  // ↳ Ruft Drain auf
            var bed=V.At(new(0,0))!;  // ↳ Initialisiert bed mit V.At(new(0,0))!
            Must(bed.Raised,"Hochbeet angelegt");  // ↳ Prüft „Hochbeet angelegt“
            Inspect(bed.Id,true);yield return 0;  // ↳ Ruft Inspect auf
            float centre=paint?.5f:1f;  // ↳ Misst bei beiden Formen im Mittelpunkt der tatsächlich bebauten Fläche.
            Must(paint==(bed.Form?.Style==PlotStyle.Paint),"Bauart nach dem Laden erhalten");  // ↳ Erkennt eine stillschweigende Rückkehr zum Rechteck.
            float high=World.Contact(centre,centre);  // ↳ Initialisiert high mit World.Contact(centre,centre)
            Hit("Beet umbauen");yield return 0;  // ↳ Löst „Beet umbauen“ im Test aus
            Must(V.By(bed.Id) is {Raised:false}&&Mathf.IsEqualApprox(high-World.Contact(centre,centre),.26f),"Zum ebenerdigen Beet");  // ↳ Prüft „Zum ebenerdigen Beet“
            Hit("Beet umbauen");yield return 0;  // ↳ Löst „Beet umbauen“ im Test aus
            Must(V.By(bed.Id) is {Raised:true}&&Mathf.IsEqualApprox(high,World.Contact(centre,centre)),"Zum Hochbeet");  // ↳ Prüft „Zum Hochbeet“
            Open("");  // ↳ Ruft Open mit "" auf
        }  // ↳ Beide Formen wurden in beide Richtungen umgebaut.
        GD.Print("OK BEETART · Auswahl, Bauphase, Laden, Anlegen und Umbau in beide Richtungen");  // ↳ Gibt "OK BEETART · Auswahl, Bauphase,… aus
    }  // ↳ Ende von BedStyleChecks

    IEnumerable<int> DandelionChecks()  // ↳ Prüft die nutzbare Wildpflanze über Karte, Spielerauftrag und sichtbare Wiese.
    {  // ↳ Beginn von DandelionChecks
        var lawn=Valley.Create(263);  // ↳ Verwendet eine unveränderte Startwiese mit reproduzierbaren Standorten.
        lawn.S.Body=lawn.S.Body with{Hunger=12};  // ↳ Ermöglicht einen messbaren Verzehr ohne Sättigungsgrenze.
        LoadWorld(lawn);yield return 0;  // ↳ Baut Karte und Landschaft aus demselben Spielstand.
        var plants=(from z in Enumerable.Range(-12,24) from x in Enumerable.Range(-12,24)  // ↳ Durchsucht den Kartenbereich in fester Reihenfolge.
                    let c=new Cell(x,z) where V.DandelionAt(c)&&V.CanTend("dandelion",c).Ok  // ↳ Verwendet nur erreichbare, tatsächlich nutzbare Pflanzen.
                    select c).Take(2).ToArray();  // ↳ Trennt die Pflückstelle von der späteren Mähstelle.
        Must(plants.Length==2,"Zwei erreichbare Löwenzahnpflanzen");  // ↳ Verhindert eine leere Vergleichsprobe.
        var pick=plants[0];var cut=plants[1];  // ↳ Behält die beiden Weltpositionen auch nach dem Laden.
        void CheckPlants(bool first,bool second){  // ↳ Vergleicht die Simulation mit den sichtbaren Pflanzen bei jeder Dichte.
            var land=World.GetChildren().OfType<Landscape>().Single();  // ↳ Ermittelt nach dem Laden erneut den aktiven Knoten.
            land.Sync(V);  // ↳ Zeigt den abgeschlossenen Auftrag noch vor einer Dichteänderung.
            Must(V.DandelionAt(pick)==first&&V.DandelionAt(cut)==second,"Löwenzahn am falschen Standort");  // ↳ Prüft die Entscheidung des Kerns.
            for(int level=0;level<4;level++){  // ↳ Nutzbare Wildpflanzen bleiben auch bei sparsamer Grafik erkennbar.
                land.Density(level);  // ↳ Schaltet die echte Wiesendarstellung um.
                Must(land.ShowsDandelion(pick)==first&&land.ShowsDandelion(cut)==second,$"Löwenzahn bei Dichte {level}");  // ↳ Prüft die beiden eingetragenen Pflanzenmittelpunkte.
            }  // ↳ Ende der vier Dichten
        }  // ↳ Ende von CheckPlants
        CheckPlants(true,true);  // ↳ Beide Pflanzen müssen vor dem ersten Eingriff erkennbar sein.
        Hit("Karte");yield return 0;Hit("Vegetation");yield return 0;  // ↳ Öffnet die echte Vegetationskarte.
        Ui.OpenNature(pick);yield return 0;  // ↳ Wählt die erste Pflanze für die Standortansicht.
        var body=V.S.Body;double start=V.F.Minutes;  // ↳ Berücksichtigt den normalen Hungeranstieg auf dem Hinweg.
        Hit("Löwenzahn pflücken");  // ↳ Nutzt den freigegebenen Knopf anstelle eines direkten Kernbefehls.
        Must(V.Busy&&!V.Order("dandelion",pick).Ok,"Löwenzahn nicht doppelt beauftragen");  // ↳ Ein zweiter Auftrag darf nicht vorgemerkt werden.
        Drain();yield return 0;  // ↳ Lässt die Spielfigur die Blätter holen und verzehren.
        Must(Math.Abs(V.S.Body.Hunger-(body.After(V.F.Minutes-start,false).Hunger-5))<.001,"Löwenzahn mindert Hunger um fünf Punkte");  // ↳ Verlangt die tatsächliche Wirkung genau einmal.
        CheckPlants(false,true);  // ↳ Die unberührte Vergleichspflanze bleibt nutzbar.
        Ui.OpenNature(pick);yield return 0;  // ↳ Öffnet denselben Standort nach dem Pflücken.
        Must(!Ui.HasAction("Löwenzahn pflücken")&&Ui.BlockReason("Löwenzahn pflücken")!=""&&!V.Order("dandelion",pick).Ok,"Keine zweite Ernte am selben Standort");  // ↳ Verlangt sowohl die Erklärung als auch die Sperre im Kern.
        Open("");  // ↳ Schließt die Karte vor dem Mähauftrag.
        Must(V.MowBrush([cut],margin:false).Ok,"Zweite Löwenzahnpflanze mähen");Drain();yield return 0;  // ↳ Schneidet die zweite Pflanze statt sie zu verzehren.
        CheckPlants(false,false);  // ↳ Auch der Schnitt entfernt die sichtbare Pflanze.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;  // ↳ Liest beide Veränderungen aus dem gespeicherten Hof.
        CheckPlants(false,false);  // ↳ Beim Neuaufbau darf keine der beiden Pflanzen wieder erscheinen.
        Must(!V.Order("dandelion",pick).Ok&&!V.Order("dandelion",cut).Ok&&!V.Busy,"Keine Nutzung nach Pflücken oder Mahd und Laden");  // ↳ Schließt eine erneute Wirkung nach dem Laden aus.
        GD.Print("OK LÖWENZAHN · Vegetationskarte, Hungerwirkung, Doppelsperre, Mahd, vier Dichten und Laden");  // ↳ Meldet die vollständig geprüfte Bedienfolge.
        LoadWorld(Valley.Create(263));yield return 0;  // ↳ Unberührte Blüte bei gleicher Weltzahl.
        Cell source=new(3,1);  // ↳ Freier natürlicher Standort.
        Ui.OpenNature(source);yield return 0;Hit("Natur Spielregeln");yield return 0;  // ↳ Ausbreitung nur über das reguläre Fenster einschalten.
        Hit("Ausbreitung Mittel");yield return 0;Open("");  // ↳ Den Samenstand bis zum nächsten Tag stehen lassen.
        Must(V.Nature.Spread==2&&V.Finish().Ok,"Erster Abend mit Samenflug");  // ↳ Die sichtbare Reife folgt dem Tagesabschluss.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;  // ↳ Vor dem Flug zwischenspeichern.
        var terrain=World.GetChildren().OfType<Landscape>().Single();terrain.Sync(V);  // ↳ Wirklich angezeigte Samenstände prüfen.
        Must(V.SeedHeadAt(source)&&terrain.ShowsHead(source),"Pusteblume fehlt nach Laden");  // ↳ Die Blütengeometrie muss gewechselt haben.
        Ui.OpenNature(source);yield return 0;Ui.AuditPremium();Open("");  // ↳ Reife Pflanze im Standortfenster.
        Must(V.MowBrush([source],margin:false).Ok,"Pusteblume mähen");Drain();yield return 0;  // ↳ Reife Köpfe vor dem Flug entfernen.
        terrain.Sync(V);Must(!terrain.ShowsDandelion(source)&&!V.DandelionAt(source),"Samenstand nach Mahd");  // ↳ Keine zurückgebliebene Instanz.
        GD.Print("OK PUSTEBLUME · Ausbreitung Mittel, sichtbarer Samenstand nach Laden, Standort und Mahd");  // ↳ Eigenständiger Bediennachweis.
        var fresh=Valley.Create(263);fresh.F.Money=500;  // ↳ Ein eigener Hof mit erreichbarer Küche.
        Must(fresh.Build("kitchen",new(4,3)).Ok,"Salatküche");LoadWorld(fresh);yield return 0;  // ↳ Den regulären Küchenstandort in die Karte übernehmen.
        Ui.OpenNature(source);yield return 0;Ui.AuditPremium();  // ↳ Auch satt gezielt für später pflücken.
        Must(!Ui.HasAction("Löwenzahn pflücken"),"Sofort essen trotz Sättigung");  // ↳ Der Sofortweg behält seine Hungergrenze.
        Hit("Für Küche pflücken");Drain();yield return 0;  // ↳ Einmal sammeln.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;  // ↳ Die Portion muss die Unterbrechung überstehen.
        V.S.Body=V.S.Body with{Hunger=12};Ui.OpenNature(source);yield return 0;Ui.AuditPremium();  // ↳ Zur gepflückten Wiese zurückkehren.
        Hit("Zur Küche");yield return 0;Ui.AuditPremium();  // ↳ Nur das Gebäude auswählen.
        Must(V.FreshLeaves&&!V.Busy,"Blätter vor Bestätigung");  // ↳ Ohne Auftrag bleibt die Tagesportion erhalten.
        Hit("Wildsalat zubereiten");Drain();yield return 0;  // ↳ Echter Weg bis zur Küchentür.
        Must(!V.FreshLeaves&&V.Player.At==V.LeafKitchen!.Door&&V.S.Body.Hunger<12,"Portion in der Küche");  // ↳ Das Essen hat am richtigen Ort stattgefunden.
        Ui.OpenNature(V.LeafKitchen!.At);yield return 0;  // ↳ Direkte Küchenwahl auf der Karte nach dem Verzehr.
        Must(!Ui.HasAction("Wildsalat zubereiten")&&Ui.BlockReason("Wildsalat zubereiten")!="","Zweite Küchenportion angeboten");  // ↳ Nur die Sperre bleibt sichtbar.
        Open("");yield return 0;  // ↳ Das nächste Szenario ohne geöffnetes Fenster beginnen.
        GD.Print("OK WILDKÜCHE · satt pflücken, laden, zur Küche wechseln, gesondert bestätigen und einmal essen");  // ↳ Bedienweg der Küchenblätter.
    }  // ↳ Ende von DandelionChecks

    IEnumerable<int> ModelSetupChecks(){  // ↳ Prüft die Bestätigungsseite unabhängig von Windows und ohne Netzabruf.
        ModelSetup.CheckCommands();  // ↳ Nur die ausgewählten CPU-Pakete und ausdrücklich freigegebene Abrufe akzeptieren.
        Must(BedService.CheckReplies(),"Modellliste, exakter Name, Kodierung und Größenlimit");  // ↳ Kein Erfolg allein durch eine offene Verbindung.
        var prior=Ui.Endpoint;var bytes=ValleyStore.Encode(V);  // ↳ Rücknahme darf weder Gerät noch Hof verändern.
        Hit("Einrichtung");yield return 0;Ui.AuditPremium();  // ↳ Alle Eingabeflächen mit dem tatsächlichen Layout prüfen.
        // Ohne Windows-Paket für x64 nennt der gesperrte Offline-Start denselben Grund wie die Statuszeile (BP-136.01).
        Must(Hud.SetupSupported||Ui.BlockReason("Offline starten")==Hud.SetupUnsupported,"Offline-Start nennt den Grund · "+Ui.BlockReason("Offline starten"));  // ↳ Im Windows-Paket ist er frei.
        Must(!Ui.HasAction("Herunterladen und starten")&&!Ui.HasAction("Geräteprofil speichern"),"Kein direkter Download");  // ↳ Keine implizite Einwilligung durch den Seitenwechsel.
        Hit("Einrichten und starten");yield return 0;Ui.AuditPremium();  // ↳ Zeigt den belegten Downloadweg, ohne ihn auszuführen.
        Must(Ui.HasAction("Herunterladen und starten"),"Zweite Entscheidung zum Download");  // ↳ Eine eigene Taste ist für den Abruf notwendig.
        Choose("model.setup",1);yield return 0;  // ↳ Das Paket nach der Vorschau ändern.
        Must(!Ui.HasAction("Herunterladen und starten"),"Freigabe an Paket binden");  // ↳ Ein größeres Modell verlangt eine neue Bestätigung.
        string[] limits=["Kleinstes Paket","12 GiB","44 GiB"];  // ↳ Die CPU-Prüfung bezieht sich auf gemeldeten Gesamtspeicher, nicht auf die Dateigröße.
        for(int i=0;i<limits.Length;i++){  // ↳ Alle drei Bestätigungen wieder verwerfen, ohne eine Installation aufzurufen.
            Choose("model.setup",i);yield return 0;Hit("Einrichten und starten");yield return 0;  // ↳ Der Hinweis muss vor der Entscheidung sichtbar sein.
            string tip=Ui.TipFor("Herunterladen und starten");  // ↳ Derselbe Hinweis steht auch direkt auf der Bestätigungsseite.
            Must(tip.Contains(limits[i])&&tip.Contains("Internet")&&(i==0||tip.Contains(i==1?"16 GB":"48 GB")),"Startgrenze im Downloadhinweis · "+limits[i]);  // ↳ Empfehlungen und Grenzen nicht vertauschen.
            Ui.AuditPremium();Hit("Download verwerfen");yield return 0;  // ↳ Prüft die freien Bedienflächen bei jeder Auswahl.
        }  // ↳ Ende der reinen Bestätigungsprobe.
        Hit("Einrichten und starten");yield return 0;Hit("Download verwerfen");yield return 0;  // ↳ Abbruch vor dem ersten Zugriff.
        Hit("Verbindung");yield return 0;  // ↳ Manuelle Verbindung weiterhin nutzbar.
        Must(Ui.Endpoint==prior&&Ui.HasAction("Geräteprofil speichern")&&ValleyStore.Encode(V).SequenceEqual(bytes),"Paketvorschau ohne Profil- oder Hofänderung");  // ↳ Rückkehr verändert keine Freigabe.
        GD.Print("OK MODELLSETUP · drei CPU-Profile, Paketwechsel und Abbruch ohne Abruf, lokale Modellkennung und Antwortgrenzen");  // ↳ Trennt den Bediennachweis von einer Windows-Installation.
        GD.Print("OK MODELLORDNER · Offline-Hinweis, gemeinsamer Zielordner und Startargumente aller drei Profile ohne Netzabruf");  // ↳ Die Argumentprüfung startet weder Windows-Prozesse noch ein Modell.
        GD.Print("OK MODELLHINWEISE · Windows x64, drei CPU-Hinweise, Teildatei und fertige Datei, Fortsetzung und Ablehnung fremder Namen ohne Download");  // ↳ Nur Prüfdaten und Bedienelemente, kein Dienststart.
    }  // ↳ Ende der Einrichtungsprobe.
    IEnumerable<int> CounselServiceChecks(){  // ↳ Trennt einen gemeldeten Dienstausfall von einer unzulässigen Auswahl.
        phase="Dienstfehler während der Beetfrage";  // ↳ Erst beim Fragen fällt der bereits bestätigte Dienst aus.
        LoadWorld(Example());var glass=V.S.Sites.Single(b=>b.Kind=="glass");  // ↳ Dasselbe trockene Beet wie in der Folgeprüfung.
        Must(V.ConfigureMind("botany",new(Assistance.Analysis,Permission:Authority.Propose)).Ok,"Vorschläge am Beet erlauben");  // ↳ Keine automatische Ausführung.
        decimal total=V.S.Water.Total;int finished=Ui.GardenFinished;  // ↳ Nur ausdrücklich gestellte Fragen dürfen gezählt werden.
        AnswerProbe Service(){  // ↳ Jeder Versuch nutzt dasselbe Profil und eine eigene Antwortquelle ohne Zwischenspeicher.
            var service=new AnswerProbe(System.Environment.CurrentManagedThreadId);  // ↳ Ausführung über die übliche Warteschlange.
            Ui.UseProbe(service,new MachineLoad(.1,4096,512,.1));return service;  // ↳ Ausreichende Rechenreserve vorgeben.
        }  // ↳ Es gibt keinen externen Modellaufruf.
        IEnumerable<int> Ask(){  // ↳ Auf die echte Abholung im Spielbild warten.
            Hit("Lokalen Rat fragen");yield return 0;  // ↳ Öffnet keinen zweiten Beratungsauftrag.
            for(int i=0;i<400&&Ui.WaitingForOpinion;i++){OS.DelayMsec(1);yield return 0;}  // ↳ Kein Vorziehen des zehnsekündigen Prüfzeitpunkts.
            yield return 0;  // ↳ Aktualisierte Bedienelemente prüfen.
        }  // ↳ Ende der Bedienfolge.
        Service().Choose("unbekannt");Inspect(glass.Id,false);yield return 0;yield return 0;  // ↳ Erster Dienst antwortet, aber außerhalb der erlaubten Vorschläge.
        Hit("Pflanzenrat");yield return 0;yield return 0;  // ↳ Zutritt nach bestätigter Modellkennung.
        foreach(var frame in Ask())yield return frame;  // ↳ Die Auswahlprüfung verwirft die Antwort.
        Must(Ui.GardenResult is {Kind:ReplyKind.Invalid,Pick:""}&&Ui.Response.Contains("unzulässig"),"Fremde Empfehlung gesperrt · "+Ui.GardenResult?.Kind);  // ↳ Tatsächlichen Ausgang vor einem erneuten Themenwechsel prüfen.
        Must(Ui.Widget<LineEdit>("bed.question").Visible&&Ui.HasAction("Gießen bestätigen"),"Fehlwahl lässt Frage und Dosierung offen");  // ↳ Der manuelle Weg ist auch im letzten Wartebild verfügbar.
        Hit("Blätter");yield return 0;  // ↳ Wie in der Eingabeprobe eine neue Frage im selben Fenster stellen.
        if(!Ui.HasAction("Lokalen Rat fragen"))yield return 0;  // ↳ Die Belegtanzeige des vorigen Bildes auslaufen lassen.
        Must(Ui.HasAction("Lokalen Rat fragen"),"Nach Fehlwahl erneut fragen");  // ↳ Derselbe Dienstzugang bleibt offen.
        Service().Answer.SetException(new System.Net.Http.HttpRequestException());  // ↳ Nach erfolgreichem Zugang schlägt der Versand fehl.
        foreach(var frame in Ask())yield return frame;  // ↳ Kein Auslösen der turnusmäßigen Folgeprüfung.
        Must(Ui.GardenFinished==finished+2&&Ui.GardenResult is {Action:"botany.bed",Kind:ReplyKind.Error,Times:{Sent:true},Pick:""},"Dienstfehler genau einmal erfasst");  // ↳ Kein zweiter Abschluss beim Schließen.
        Must(Panel=="nature"&&Ui.MeasuredSite==glass.Id&&!Ui.Widget<LineEdit>("bed.question").Visible&&!Ui.HasAction("Lokalen Rat fragen")&&  // ↳ Dieselbe Stelle ohne bedienbaren Modellrat.
            Ui.HasAction("Verlauf & Pflege")&&Ui.HasAction("Beet gießen")&&Ui.HasAction("Rat erneut prüfen"),"Manueller Ausweg unmittelbar nach Dienstfehler");  // ↳ Beide Hilfen bleiben erreichbar.
        Ui.ProbePlant(true);Ui.ProbeBedReady=_=>Task.FromResult(false);  // ↳ Lokale Freigabe allein genügt nicht zum Wiederöffnen.
        Hit("Rat erneut prüfen");yield return 0;yield return 0;  // ↳ Die erneute Prüfung findet weiterhin kein Modell.
        Must(!Ui.HasAction("Lokalen Rat fragen")&&Ui.HasAction("Beet gießen"),"Dienst weiter ausgefallen");  // ↳ Keine alte Freigabe verwenden.
        Ui.ProbeBedReady=null;Service().Choose("site");  // ↳ Der Prüfdienst bestätigt die zurückgekehrte Kennung.
        Hit("Rat erneut prüfen");yield return 0;yield return 0;  // ↳ Erst die erneute Bestätigung öffnet das Fenster.
        foreach(var frame in Ask())yield return frame;  // ↳ Frische Empfehlung statt Wiederverwendung eines Fehlers.
        Must(Ui.GardenFinished==finished+3&&Ui.GardenResult is {Kind:ReplyKind.Local,Pick:"site"}&&Ui.ProposedCare=="site"&&  // ↳ Eine gültige Auswahl lenkt nur die Aufmerksamkeit.
            Ui.HasAction("Gießen bestätigen")&&!V.Busy&&V.S.Water.Total==total,"Neuer Rat ohne Wasserbuchung");  // ↳ Auch nach dem Fehler bleibt die Bestätigung beim Spieler.
        Hit("Beetrat schließen");yield return 0;Ui.EndProbe();  // ↳ Die nächste Probe beginnt ohne offene Frage.
        GD.Print("OK RATDIENST · simulierte Fehlwahl, Dienstfehler, manuelle Pflege und neu bestätigter Zugang ohne Buchung");  // ↳ Kein Nachweis echter Inferenz.
    }  // ↳ Ende der Prüfung des Dienstfehlers.
    IEnumerable<int> CounselFailureChecks(){  // ↳ Prüft die von der Unkrautaktion verdrängte Gießmöglichkeit nach einem Dienstausfall.
        phase="Pflanzenrat nach Dienstausfall";  // ↳ Alle Prüfungen laufen auf einer eigenen Kopie der trockenen Tomaten.
        LoadWorld(Example());var glass=V.S.Sites.Single(b=>b.Kind=="glass");  // ↳ Das Gießziel ist ein bestehendes eigenes Gewächshaus.
        var bed=V.F.Find(glass.Id)!;bed.Weed=true;  // ↳ Bei zwei offenen Arbeiten steht das Jäten im Inspektor links.
        Must(V.ConfigureMind("botany",new(Assistance.Analysis,Permission:Authority.Propose)).Ok,"Vorschlag ohne Ausführungsrecht");  // ↳ Die Handarbeit bleibt eine persönliche Entscheidung.
        var water=V.S.Water;var preview=water.Preview(bed,null,null);decimal total=water.Total;  // ↳ Dieselbe Handgabe wie beim Bedienweg über das Beet.
        var reply=new AnswerProbe(System.Environment.CurrentManagedThreadId);  // ↳ Keine Netzwerkverbindung und keine echten Anfragen.
        Ui.UseProbe(reply,new MachineLoad(.1,4096,512,.1));  // ↳ Der erste Dienstnachweis gelingt im Testhof.
        Inspect(glass.Id,false);yield return 0;yield return 0;  // ↳ Den Inspektor mit beiden Pflegemöglichkeiten aufrufen.
        Must(preview.Given>0&&Ui.HasAction("Pflanzenrat")&&!Ui.HasAction("Beet gießen"),"Trockenes Beet mit Unkraut und Rat");  // ↳ Das Gießen ist im Inspektor zunächst mit dem Rat verknüpft.
        Hit("Pflanzenrat");yield return 0;yield return 0;  // ↳ Öffnet die bestätigte Beratung direkt am Beet.
        int finished=Ui.GardenFinished;Hit("Lokalen Rat fragen");  // ↳ Das Modell wird absichtlich noch nicht antworten.
        for(int i=0;i<150&&!reply.Started;i++)OS.DelayMsec(1);  // ↳ Lässt dem asynchronen Empfänger Zeit zum Start vor der Folgeprüfung.
        Must(reply.Started&&Ui.WaitingForOpinion,"Modellantwort steht noch aus");  // ↳ Ohne aktive Anfrage wäre der Abbruch nicht belegt.
        int checks=0;Ui.ProbeBedReady=_=>{checks++;return Task.FromResult(false);};  // ↳ Die nächste Prüfung derselben Kennung geht fehl.
        Ui.FailBedRenewal();yield return 0;yield return 0;  // ↳ Keine zehn realen Sekunden warten und keine Modellfrist ändern.
        Must(checks==1&&Panel=="nature"&&Ui.MeasuredSite==glass.Id&&!Ui.WaitingForOpinion&&!Ui.Widget<LineEdit>("bed.question").Visible,"Frage und laufende Empfehlung geschlossen");  // ↳ Der Standort bleibt sichtbar.
        reply.Choose("water");yield return 0;yield return 0;  // ↳ Eine nachträgliche Antwort darf die Handwahl nicht verändern.
        Must(Ui.GardenFinished==finished+1&&Ui.GardenResult is {Kind:ReplyKind.Cancelled,Pick:""}&&!V.Busy&&water.Total==total,"Ein Abbruch ohne späte Auswahl");  // ↳ Die Ausfallmeldung löst keine Pflege aus.
        Must(Ui.HasAction("Rat erneut prüfen")&&Ui.HasAction("Beet gießen")&&Ui.HasAction("Verlauf & Pflege")&&!Ui.HasAction("Lokalen Rat fragen"),"Nach Dienstausfall am selben Standort erneut prüfen oder direkt gießen");  // ↳ Eine Rückkehr über den Inspektor ist nicht nötig.
        int regions=Ui.AuditPremium();  // ↳ Vergleicht die sichtbaren Bedienflächen samt unteren Verweisen auf Überschneidungen.
        Ui.ProbePlant(true);Ui.ProbeBedReady=_=>{checks++;return Task.FromResult(true);};  // ↳ Die Bereitschaft ist wiederhergestellt, ohne eine neue Inferenz zu starten.
        Hit("Rat erneut prüfen");yield return 0;yield return 0;  // ↳ Der erneute Versuch muss die Gerätekennung nochmals prüfen.
        Must(checks==2&&Ui.HasAction("Lokalen Rat fragen")&&!V.Busy&&water.Total==total,"Erneuter Zugang ohne Wasserbuchung");  // ↳ Die frühere Auswahl bleibt verworfen.
        Ui.ProbeBedReady=_=>{checks++;return Task.FromResult(false);};Ui.FailBedRenewal();yield return 0;yield return 0;  // ↳ Nach erneutem Ausfall ausdrücklich klassisch fortfahren.
        Must(checks==3&&Ui.DeedReady("Beet gießen")==true&&Ui.BriefOf("Beet gießen") is {} brief&&brief.Effect==V.ActionsAt(glass.Id).Single(a=>a.Key=="water").Effect,"Gleiche Wirkung wie am Beet");  // ↳ Kein eigener oder ungenauer Gießweg.
        Hit("Beet gießen");yield return 0;  // ↳ Den regulären Auftrag einmal über die sichtbare Schaltfläche erteilen.
        Must(Panel==""&&!Frozen&&V.Player.Jobs.Count(j=>j.Tool=="water"&&j.Id==glass.Id)==1&&water.Total==total,"Ein Auftrag ohne vorzeitige Abbuchung");  // ↳ Die pausierende Standortansicht muss sich nach Erfolg schließen.
        Ui.OpenCounsel(glass);yield return 0;yield return 0;  // ↳ Erneutes Öffnen bei demselben fehlenden Dienst und bereits vergebenem Auftrag.
        var blocked=V.ActionsAt(glass.Id).Single(a=>a.Key=="water");  // ↳ Das Standardmenü ist die Quelle der Sperre.
        Must(!blocked.Ready&&Ui.DeedReady("Beet gießen")==false&&Ui.TipFor("Beet gießen")==blocked.Reason&&V.Player.Jobs.Count(j=>j.Tool=="water")==1,"Sperrgrund ohne Doppelauftrag");  // ↳ Gleiche Grenzen auf beiden Bedienwegen.
        Open("");Drain();yield return 0;  // ↳ Nur den bereits bestellten Handgriff ausführen.
        Must(water.Total==total+preview.Given&&bed.Soil.ExactMoisture==preview.After&&bed.Weed&&!V.Busy,"Einmal gegossen und nicht zusätzlich gejätet");  // ↳ Der Ausfall fügt keine weitere Pflege hinzu.
        Ui.ProbeBedReady=null;Ui.EndProbe();  // ↳ Die nächste Probe beginnt ohne vorbereitete Antworten.
        GD.Print("OK RATAUSFALL · Folgeprüfung, ein Abbruch, Wiederzugang, manuell einmal gegossen, Doppelauftrag gesperrt · ",regions," Bedienflächen ohne Überlagerung");  // ↳ Belegt die Bedienung mit simuliertem Dienstausfall.
    }  // ↳ Ende der Prüfung am Gewächshaus.
    IEnumerable<int> AdviceAccessChecks(){  // ↳ Sperrt den vollständigen Pflanzenrat bei fehlendem Dienst oder entzogenem Recht.
        LoadWorld(Example());World.MorningView(V);yield return 0;  // ↳ Vergleichbare trockene Tomaten unter Glas.
        var glass=V.S.Sites.Single(b=>b.Kind=="glass");decimal total=V.S.Water.Total;  // ↳ Die Vorschau darf keinen Vorrat verändern.
        Must(V.ConfigureMind("botany",new(Assistance.Analysis,Permission:Authority.Propose)).Ok,"Beratung freigeben");  // ↳ Das Modul alleine genügt noch nicht.
        Ui.ProbePlant(false);yield return 0;Hit("Feuchte am Beet");yield return 0;  // ↳ Ohne Gerätefreigabe zur normalen Detailansicht.
        Must(Panel=="info"&&Selected==glass.Id&&!Ui.HasAction("Pflanzenrat")&&Ui.HasAction("Beet gießen"),"Manuelle Pflege ohne Modell");  // ↳ Die gewöhnliche Pflege darf nicht vom Dienst abhängen.
        Hit("Standort");yield return 0;  // ↳ Auch der zweite Zugang bleibt ohne Modell geschlossen.
        Must(!Ui.HasAction("Pflanzenrat")&&Ui.HasAction("Verlauf & Pflege"),"Standort ohne Fragefeld");  // ↳ Der Pflegeverlauf bleibt verfügbar.
        var delayed=new TaskCompletionSource<bool>();CancellationToken pending=default;  // ↳ Eine verspätete Antwort nach dem Schließen absichtlich zustellen.
        Ui.ProbePlant(true);Ui.ProbeBedReady=token=>{pending=token;return delayed.Task;};  // ↳ Keine externe Verbindung im automatisierten Lauf.
        Ui.OpenCounsel(glass);yield return 0;yield return 0;  // ↳ Auf die Dienstprüfung warten, ohne den Pflanzenrat zu öffnen.
        Must(Ui.HasAction("Prüfung abbrechen")&&!Ui.HasAction("Lokalen Rat fragen"),"Kein Rat während der Dienstprüfung");  // ↳ Noch kein bedienbares Fragefeld.
        Hit("Prüfung abbrechen");yield return 0;delayed.SetResult(true);yield return 0;  // ↳ Die vorherige Prüfung darf keinen neuen Reiter öffnen.
        Must(pending.IsCancellationRequested&&!Ui.HasAction("Lokalen Rat fragen"),"Abbruch vor Rückmeldung");  // ↳ Nachweis der Abbruchweitergabe.
        Ui.ProbeBedReady=_=>Task.FromResult(false);Ui.OpenCounsel(glass);yield return 0;yield return 0;  // ↳ Ein freigegebenes Gerät ohne das gewählte Modell.
        Must(!Ui.HasAction("Lokalen Rat fragen")&&Ui.HasAction("Verlauf & Pflege"),"Fehlender Dienst am Standort");  // ↳ Rückweg und Werte bleiben sichtbar.
        Ui.ProbeBedReady=_=>Task.FromResult(true);Ui.OpenCounsel(glass);yield return 0;yield return 0;  // ↳ Nur eine positive Probe lässt den Zugriff zu.
        Must(Ui.HasAction("Lokalen Rat fragen")&&Ui.Widget<LineEdit>("bed.question").Visible,"Rat mit geprüftem Dienst");  // ↳ Echter Eingabeweg der Beratung.
        Ui.ProbePlant(false);yield return 0;yield return 0;  // ↳ Entzug während des offenen Fensters.
        Must(!Ui.HasAction("Lokalen Rat fragen")&&!Ui.Widget<LineEdit>("bed.question").Visible&&!V.Busy&&V.S.Water.Total==total,"Entzug ohne Wasserverbrauch");  // ↳ Kein Auftrag aus veralteter Berechtigung.
        Ui.ProbeBedReady=null;Ui.EndProbe();Open("");  // ↳ Prüftechnik und temporäres Geräteprofil vollständig verwerfen.
        GD.Print("OK RATZUGANG · manuelle Pflege ohne Modell, verspätete Antwort, Abbruch, fehlender Dienst, Zugang und Entzug ohne Auftrag");  // ↳ Kein echter Modellaufruf in dieser Probe.
    }  // ↳ Ende der Zugangsprüfung.

    IEnumerable<int> AisleChecks(){  // ↳ Ohne Pflegeauftrag von der Objektkarte durch die Schiebetür gehen.
        LoadWorld(Example());Paused=true;yield return 0;yield return 0;  // ↳ Mit einer bepflanzten Fläche beginnen.
        int id=V.S.Sites.Single(b=>b.Kind=="glass").Id;  // ↳ Die Kultur bleibt während des Besuchs am selben Ort.
        Inspect(id,true);yield return 0;yield return 0;  // ↳ Die echte Objektkarte statt einer Testabkürzung verwenden.
        var cash=V.F.Money;var water=V.S.Water.Total;  // ↳ Schon die Vorschau darf keinen Auftrag erteilen.
        Ui.Widget<SpinBox>("glass.aisle.number").Value=273;yield return 0;  // ↳ Freie Zwischenstelle über das Zahlenfeld wählen.
        Must(!V.Busy&&Ui.HasAction("Gang betreten"),"Freie Gangwahl ist nur Vorschau");  // ↳ Die Figur wartet weiterhin draußen.
        Hit("Gang betreten");yield return 0;yield return 0;  // ↳ Die Auswahl wird erst jetzt ein Auftrag.
        Must(Paused&&V.AisleTarget(id)==273&&V.Player.Work==0,"Besuch in Pause begonnen");  // ↳ Auch das Fokussieren darf die Pause nicht beenden.
        for(int i=0;i<600&&V.Player.Work<Valley.AisleDistance(V.By(id)!,273);i++)V.Advance(.05);  // ↳ Die Spieluhr kontrolliert bis zur gewählten Tiefe führen.
        yield return 0;yield return 0;  // ↳ Darstellung am erreichten Ziel aktualisieren.
        void At(int cm){  // ↳ Die Position der tatsächlichen Figur mit der vom Bauplan unabhängigen Entfernung abgleichen.
            var house=V.By(id)!;var point=house.Shape.World(0,1.88-cm*.01);  // ↳ Von der vorderen Glasfläche nach innen messen.
            var position=World.AisleVisitor;  // ↳ Weltposition nach Bodenanpassung und Animationswechsel.
            Must(Math.Abs(point.X-position.X)<.002&&Math.Abs(point.Z-position.Z)<.002&&World.Slide(id)>1,$"Freier Gang {cm} cm · {position}");  // ↳ Die Tür darf beim Laden nicht durch die Figur schneiden.
        }  // ↳ Der nächste Halt wird unabhängig berechnet.
        At(273);LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));Paused=true;yield return 0;yield return 0;  // ↳ Beim Laden in Pause den Wegwert erhalten.
        At(273);Inspect(id,true);yield return 0;yield return 0;  // ↳ Die Auswahl über die Gebäudekarte zurückholen.
        Must(Ui.Widget<SpinBox>("glass.aisle.number").Value==273&&Ui.HasAction("Gang verlassen"),"Ziel und Ausgang nach Laden");  // ↳ Das echte Ziel aus dem Auftrag zeigen.
        Ui.Widget<HSlider>("glass.aisle").Value=75;yield return 0;Hit("Gang betreten");yield return 0;  // ↳ Im Gang per Regler umkehren.
        for(int i=0;i<40;i++)V.Advance(.1);yield return 0;yield return 0;At(75);  // ↳ Der vordere Arbeitstisch ist ohne neuen Außenweg erreichbar.
        Hit("Gang verlassen");yield return 0;  // ↳ Auch in Pause einen Rückweg beauftragen.
        for(int i=0;i<60&&V.Busy;i++)V.Advance(.1);yield return 0;yield return 0;  // ↳ Bis vor das Haus gehen.
        Must(!V.Busy&&V.Player.At==V.By(id)!.Door&&V.F.Money==cash&&V.S.Water.Total==water,"Zur Tür ohne Pflege oder Buchung");  // ↳ Der nächste Auftrag ist wieder frei.
        GD.Print("OK MITTELGANG 3D · bepflanztes Gewächshaus, 273 cm in Pause geladen, Regler auf 75 cm, Ausgang, unveränderte Kasse und Wasser");  // ↳ Bediennachweis für den freien Gang.
    }
    IEnumerable<int> RainMorningChecks()  // ↳ Definiert RainMorningChecks mit Rückgabetyp IEnumerable<int>
    {  // ↳ Beginn von RainMorningChecks
        foreach(var frame in AdviceAccessChecks())yield return frame;  // ↳ Offline-Bedienung vor den positiven Beratungsschritten prüfen.
        foreach(var frame in CounselServiceChecks())yield return frame;  // ↳ Einen Fehler der eigentlichen Modellanfrage vor dem nächsten Prüfintervall erkennen.
        foreach(var frame in CounselFailureChecks())yield return frame;  // ↳ Dienstverlust nach dem Öffnen getrennt von der Erstprüfung untersuchen.
        foreach(var frame in DandelionChecks())yield return frame;  // ↳ Prüft die Wiesenpflanze auf einem eigenen Startstand.
        foreach(var frame in FormChecks())yield return frame;  // ↳ Verarbeitet jedes frame aus FormChecks()
        foreach(var frame in BedStyleChecks())yield return frame;  // ↳ Verarbeitet jedes frame aus BedStyleChecks()
        MeasuredFlowChecks();  // ↳ Ruft MeasuredFlowChecks auf
        LoadWorld(Example());  // ↳ Ruft LoadWorld mit Example() auf
        World.MorningView(V);  // ↳ Ruft World.MorningView mit V auf
        yield return 0;  // ↳ Gibt 0 als nächsten Wert aus
        var glass=V.S.Sites.Single(b=>b.Kind=="glass");  // ↳ Initialisiert glass mit den eindeutigen Treffer aus V.S.Sites
        VolumeChecks();  // ↳ Ruft VolumeChecks auf
        RoofChecks(glass);  // ↳ Ruft RoofChecks mit glass auf
        GlassSight(glass);  // ↳ Ruft GlassSight mit glass auf
        GroundChecks(glass);  // ↳ Ruft GroundChecks mit glass auf
        Must(V.ConfigureMind("botany",new(Assistance.Analysis,Permission:Authority.Propose)).Ok,"Pflanzenrat für die Gießprobe");  // ↳ Echte Freigabe des Fachbereichs.
        Ui.UseProbe(new ScriptedMind(_=>"water"),new MachineLoad(.1,4096,512,.1));yield return 0;  // ↳ Die folgende Bedienprobe nutzt eine vorgegebene lokale Antwort.
        var label=Ui.ActionArea("Feuchte am Beet");  // ↳ Initialisiert label mit Ui.ActionArea("Feuchte am Beet")
        Must(label.HasArea()&&!label.Intersects(Ui.ActionArea("Karte"))&&!label.Intersects(Ui.ActionArea("Mehr")),  // ↳ Prüft „Beetanzeige verdeckt Schnellzugriff oder Kartenebene“
            "Beetanzeige verdeckt Schnellzugriff oder Kartenebene");  // ↳ Übergibt "Beetanzeige verdeckt Schnellzugriff oder…
        Hit("Feuchte am Beet");yield return 0;  // ↳ Löst „Feuchte am Beet“ im Test aus
        Must(Frozen&&Panel=="nature"&&Ui.MeasuredSite==glass.Id&&Ui.HasAction("Gießen bestätigen")&&!V.Busy,  // ↳ Prüft „Aus der normalen Kamera direkt zum richtigen Beet“
            "Aus der normalen Kamera direkt zum richtigen Beet");  // ↳ Übergibt "Aus der normalen Kamera direkt zum…
        var door=World.GlassDoor(glass.Id);  // ↳ Initialisiert door mit World.GlassDoor(glass.Id)
        var doorSkin=door.GetSurfaceOverrideMaterial(0);  // ↳ Initialisiert doorSkin mit door.GetSurfaceOverrideMaterial(0)
        var foliage=World.CropLayer(glass.Id);  // ↳ Initialisiert foliage mit World.CropLayer(glass.Id)
        var skinBefore=foliage.SurfaceGetMaterial(0);  // ↳ Initialisiert skinBefore mit foliage.SurfaceGetMaterial(0)
        Hit("Pflanze ansehen");yield return 0;  // ↳ Löst „Pflanze ansehen“ im Test aus
        World.Camera(V,0,true);  // ↳ Ruft World.Camera auf
        Must(Selected==glass.Id&&Panel=="info"&&!V.Busy,"Beet ohne Gießauftrag ansehen");  // ↳ Prüft „Beet ohne Gießauftrag ansehen“
        Must(door.GetSurfaceOverrideMaterial(0) is StandardMaterial3D faded&&faded.AlbedoColor.A<.05f&&  // ↳ Prüft „Freie Sicht durch das Glas“
            foliage.SurfaceGetMaterial(0)==skinBefore,"Freie Sicht durch das Glas");  // ↳ Verknüpft die Teilausdrücke mit ==
        void Frame(Site bed){  // ↳ Definiert die lokale Funktion Frame
            var centre=World.OnGround(WorldView.Locate(bed))+Vector3.Up*(bed.Kind=="glass"?.58f:Architecture.BedLift(bed)+.32f);  // ↳ Initialisiert centre mit World.OnGround(WorldView.Locate(bed))…
            var side=World.Eye.GlobalBasis.X*.79f;  // ↳ Initialisiert side mit World.Eye.GlobalBasis.X*.79f
            var l=World.Eye.UnprojectPosition(centre-side);  // ↳ Initialisiert l mit World.Eye.UnprojectPosition(centre-side)
            var r=World.Eye.UnprojectPosition(centre+side);  // ↳ Initialisiert r mit World.Eye.UnprojectPosition(centre+side)
            Must(l.X>80&&r.X<1190&&l.Y is >140 and <740&&r.X-l.X>238,$"Beet im Blick {bed.Id} {l} {r}");  // ↳ Prüft l.X>80&&r.X<1190&&l.Y is >140…
        }  // ↳ Ende von Frame
        Frame(glass);  // ↳ Ruft Frame mit glass auf
        foreach(string plant in new[]{"lettuce","tomato","pumpkin"}){  // ↳ Verarbeitet jedes plant aus new[]{"lettuce","tomato","pumpkin"}
            var field=V.F.Tiles.First(t=>t.Ready&&t.Crop==plant&&V.By(t.Id)!.Kind=="bed");  // ↳ Initialisiert field mit V.F.Tiles.First(t=>t.Ready&&t.Crop=…
            var site=V.By(field.Id)!;  // ↳ Initialisiert site mit V.By(field.Id)!
            Inspect(site.Id,true);World.Camera(V,0,true);Frame(site);  // ↳ Ruft Inspect auf
            if(plant=="lettuce"){  // ↳ Führt den Zweig aus, wenn plant=="lettuce"
                World.Zoom(new(800,450),.22f);World.Camera(V,0,true);  // ↳ Ruft World.Zoom auf
                Must(World.Distance is >1 and <1.3f&&World.Eye.Position.Y>.27f,"Detailansicht Kopfsalat");  // ↳ Prüft „Detailansicht Kopfsalat“
            }  // ↳ Ende von Bedingung plant=="lettuce"
        }  // ↳ Ende von Schleife über new[]{"lettuce","tomato"…
        Open("");World.MorningView(V);yield return 0;  // ↳ Ruft Open mit "" auf
        Must(door.GetSurfaceOverrideMaterial(0)==doorSkin,"Tür nach der Untersuchung");  // ↳ Prüft „Tür nach der Untersuchung“
        GD.Print("OK NAHSICHT · Tomate unter Glas, drei Freilandkulturen, freie Sicht und wiederhergestellte Tür");  // ↳ Gibt "OK NAHSICHT · Tomate unter Glas… aus
        GD.Print("OK MESSPUNKT · Direkte Untersuchung aus der Startkamera ohne Auftrag");  // ↳ Gibt "OK MESSPUNKT · Direkte… aus
        var tile=V.F.Find(glass.Id)!;  // ↳ Initialisiert tile mit V.F.Find(glass.Id)!
        var station=World.Actor(V.Player);  // ↳ Initialisiert station mit World.Actor(V.Player)
        var required=V.S.Water.Required(tile,null,0);  // ↳ Initialisiert required mit V.S.Water.Required(tile,null,0)
        Must(V.S.Water.OpenGround==75&&tile.Soil.Moisture==25&&required==3.5m&&  // ↳ Prüft „Morgen nach Regen“
            V.F.Tiles.Count(t=>V.S.Water.Need(t)>0)==1,"Morgen nach Regen");  // ↳ Verknüpft die Teilausdrücke mit ==
        Must(World.Eye.IsPositionInFrustum(WorldView.Locate(glass))&&World.Eye.IsPositionInFrustum(  // ↳ Prüft „Glasdach und Freiland“
            WorldView.Locate(V.By(V.F.Tiles.First(t=>t.Crop=="pumpkin").Id)!)),"Glasdach und Freiland");  // ↳ Übergibt WorldView.Locate(V.By(V.F.Tiles.First(t=>t…
        foreach(string plant in new[]{"lettuce","tomato","pumpkin"}){  // ↳ Verarbeitet jedes plant aus new[]{"lettuce","tomato","pumpkin"}
            var field=V.F.Tiles.First(t=>t.Ready&&t.Crop==plant&&V.By(t.Id)!.Kind=="bed");  // ↳ Initialisiert field mit V.F.Tiles.First(t=>t.Ready&&t.Crop=…
            var site=V.By(field.Id)!;  // ↳ Initialisiert site mit V.By(field.Id)!
            var point=World.OnGround(WorldView.Locate(site))+Vector3.Up*(Architecture.BedLift(site)+.36f);  // ↳ Initialisiert point mit World.OnGround(WorldView.Locate(site))…
            var at=World.Eye.UnprojectPosition(point);  // ↳ Initialisiert at mit World.Eye.UnprojectPosition(point)
            Must(WorldView.PhaseOf(field)==4&&World.Eye.IsPositionInFrustum(point)&&  // ↳ Prüft WorldView.PhaseOf(field)=…
                at.X is >70 and <1500&&at.Y is >140 and <755,"Reife Kultur in Startkamera "+plant+" "+at);  // ↳ Ergänzt die Argumente von Must
        }  // ↳ Ende von Schleife über new[]{"lettuce","tomato"…
        GD.Print("OK REIFE · Kopfsalat, Tomaten und Kürbis erntereif im Sichtfeld der Startkamera");  // ↳ Gibt "OK REIFE · Kopfsalat, Tomaten… aus
        var skin=World.CropLayer(tile.Id);  // ↳ Initialisiert skin mit World.CropLayer(tile.Id)
        int band=World.SoilBand(tile.Id);  // ↳ Initialisiert band mit World.SoilBand(tile.Id)
        Must(World.Droop(glass)>0,"Trockenstress sichtbar");  // ↳ Prüft „Trockenstress sichtbar“
        var copy=ValleyStore.Decode(ValleyStore.Encode(V));  // ↳ Initialisiert copy mit ValleyStore.Decode(ValleyStore.Encode(V))
        GardenChecks(copy);  // ↳ Ruft GardenChecks mit copy auf
        BedPlacementChecks(copy);  // ↳ Ruft BedPlacementChecks mit copy auf
        var leaf=new PlantSignals();  // ↳ Initialisiert leaf mit ein neues Objekt vom Typ PlantSignals
        var sample=copy.F.Find(glass.Id)!;  // ↳ Initialisiert sample mit copy.F.Find(glass.Id)!
        var yieldTest=ValleyStore.Decode(ValleyStore.Encode(copy));  // ↳ Initialisiert yieldTest mit ValleyStore.Decode(ValleyStore.Encode(copy…
        yieldTest.SetNature(HabitatSettings.Active);  // ↳ Ruft yieldTest.SetNature mit HabitatSettings.Active auf
        var control=yieldTest.F.Find(glass.Id)!;  // ↳ Initialisiert control mit yieldTest.F.Find(glass.Id)!
        int full=yieldTest.Game.HarvestUnits(control);  // ↳ Initialisiert full mit yieldTest.Game.HarvestUnits(control)
        yieldTest.History(control)!.Missing=1;  // ↳ Setzt yieldTest.History(control)!… auf 1
        leaf.Start();leaf.Sample(yieldTest,control,glass);leaf.Finish();  // ↳ Ruft leaf.Start auf
        Must(yieldTest.Game.HarvestUnits(control)==full-1&&leaf.FruitLoss(glass)==255/full,  // ↳ Prüft „Fruchtfüllung bei vermindertem Ertrag“
            "Fruchtfüllung bei vermindertem Ertrag");  // ↳ Übergibt "Fruchtfüllung bei vermindertem Ertrag"
        GD.Print("OK FRUCHTLAST · Ansatz und tatsächliche Ertragsminderung am Tomatenbeet");  // ↳ Gibt "OK FRUCHTLAST · Ansatz und… aus
        leaf.Start();leaf.Sample(copy,sample,glass);leaf.Finish();  // ↳ Ruft leaf.Start auf
        int wilt=leaf.Wilt(glass);  // ↳ Initialisiert wilt mit leaf.Wilt(glass)
        Must(copy.ConfirmPour(copy.ConsultBed(sample.Id,1.1m)!).Ok,"Teilgabe");  // ↳ Prüft „Teilgabe“
        for(int i=0;i<6000&&copy.Busy;i++)copy.Advance(.05);  // ↳ Wiederholt den Schritt, solange i<6000&&copy.Busy
        leaf.Start();leaf.Sample(copy,sample,glass);leaf.Finish();  // ↳ Ruft leaf.Start auf
        Must(sample.Soil.Moisture==36&&leaf.Wilt(glass)==wilt&&  // ↳ Prüft „Boden bei Teilgabe“
            Crops.SoilMoisture(36).Roughness<Crops.SoilMoisture(35).Roughness,"Boden bei Teilgabe");  // ↳ Verknüpft die Teilausdrücke mit <
        for(int i=0;i<35;i++)leaf.Animate(.1f*i);  // ↳ Wiederholt den Schritt, solange i<35
        Must(leaf.Wilt(glass)>0&&leaf.Wilt(glass)<wilt,"Allmähliche Entlastung nach Teilgabe");  // ↳ Prüft „Allmähliche Entlastung nach Teilgabe“
        foreach(float distance in new[]{5f,31f,16f}){  // ↳ Verarbeitet jedes distance aus new[]{5f,31f,16f}
            World.Focus(WorldView.Locate(glass),distance);World.Camera(V,0,true);  // ↳ Ruft World.Focus auf
            Must(World.CropLayer(tile.Id)==skin,"Wuchsform nach Zoom");  // ↳ Prüft „Wuchsform nach Zoom“
        }  // ↳ Ende von Schleife über new[]{5f,31f,16f}
        FixtureMotion();  // ↳ Ruft FixtureMotion auf
        var w=V.S.Water;  // ↳ Initialisiert w mit V.S.Water
        decimal total=w.Total,can=w.Can;  // ↳ Legt total, can vom Typ decimal an
        Inspect(glass.Id,false);yield return 0;Hit("Standort");yield return 0;  // ↳ Ruft Inspect auf
        Hit("Pflanzenrat");yield return 0;  // ↳ Löst „Pflanzenrat“ im Test aus
        var question=Ui.Widget<LineEdit>("bed.question");  // ↳ Initialisiert question mit Ui.Widget<LineEdit>("bed.question")
        Must(question.Text=="Warum hängt meine Tomate?","Frage zur Kultur");  // ↳ Prüft „Frage zur Kultur“
        question.Text="Wann habe ich zuletzt gegossen?";  // ↳ Setzt question.Text auf "Wann habe ich zuletzt gegossen?"
        question.EmitSignal(LineEdit.SignalName.TextChanged,question.Text);yield return 0;  // ↳ Ruft question.EmitSignal auf
        Hit("Lokalen Rat fragen");yield return 0;  // ↳ Löst „Lokalen Rat fragen“ im Test aus
        Hit("Wasser");yield return 0;  // ↳ Löst „Wasser“ im Test aus
        Must(question.Text=="Muss ich heute gießen?","Wasserfrage");  // ↳ Prüft „Wasserfrage“
        var dose=Ui.Widget<LineEdit>("bed.dose.number");  // ↳ Initialisiert dose mit Ui.Widget<LineEdit>("bed.dose.number")
        void EnterQuestion(string value){  // ↳ Definiert die lokale Funktion EnterQuestion
            question.Text=value;  // ↳ Setzt question.Text auf value
            question.EmitSignal(LineEdit.SignalName.TextChanged,value);  // ↳ Ruft question.EmitSignal auf
        }  // ↳ Ende von EnterQuestion
        EnterQuestion("Reichen 700 ml?");yield return 0;  // ↳ Ruft EnterQuestion mit "Reichen 700 ml?" auf
        Must(dose.Text=="0,7"&&Ui.HasAction("Gießen bestätigen")&&w.Total==total&&!V.Busy,"Menge im Fragetext");  // ↳ Prüft „Menge im Fragetext“
        EnterQuestion("700 ml oder 1,2 l?");yield return 0;  // ↳ Ruft EnterQuestion mit "700 ml oder 1,2 l?" auf
        Must(!Ui.HasAction("Gießen bestätigen")&&!Ui.HasAction("Lokalen Rat fragen")&&!V.Busy,"Unklare Dosis sperrt Bestätigung");  // ↳ Prüft „Unklare Dosis sperrt Bestätigung“
        // Beide gesperrten Wege nennen denselben Grund. Bisher blieb der lokale Rat dabei ohne Hinweis matt (BP-136.01).
        string doubt=Ui.BlockReason("Lokalen Rat fragen");  // ↳ Sperrgrund des Rats bei zwei Mengen in der Frage.
        Must(doubt.EndsWith(Hud.DoseAgain,StringComparison.Ordinal)&&doubt==Ui.BlockReason("Gießen bestätigen"),"Unklare Dosis nennt an beiden Knöpfen den Grund · "+doubt);  // ↳ Gleiche Worte am Rat und am Gießen.
        dose.Text="1,2";dose.EmitSignal(LineEdit.SignalName.TextChanged,dose.Text);yield return 0;  // ↳ Setzt dose.Text auf "1,2"
        Must(Math.Abs(Ui.Widget<HSlider>("bed.dose").Value-120)<.001&&Ui.HasAction("Gießen bestätigen")&&  // ↳ Prüft „Manuelle Korrektur mit Dezimalkomma“
            question.Text=="Muss ich heute gießen?","Manuelle Korrektur mit Dezimalkomma");  // ↳ Verknüpft die Teilausdrücke mit ==
        GD.Print("OK MENGENVORSCHAU · 700 ml im Fragetext, Doppeldeutigkeit gesperrt, manuell auf 1,2 l geändert");  // ↳ Gibt "OK MENGENVORSCHAU · 700 ml im… aus
        EnterQuestion("Reichen 250 ml?");yield return 0;  // ↳ Ruft EnterQuestion mit "Reichen 250 ml?" auf
        Must(dose.Text=="0,25"&&Ui.HasAction("Gießen bestätigen")&&w.Total==total&&!V.Busy,"Viertelliter als Vorschau");  // ↳ Prüft „Viertelliter als Vorschau“
        dose.Text="1,234";dose.EmitSignal(LineEdit.SignalName.TextChanged,dose.Text);yield return 0;  // ↳ Setzt dose.Text auf "1,234"
        Must(Ui.InvalidAmount("bed.dose")&&!V.Busy,"Keine ungenaue Eingabe übernehmen");  // ↳ Prüft „Keine ungenaue Eingabe übernehmen“
        GD.Print("OK BEETGESPRÄCH · Texteingabe, Themenwechsel, Dezimalkomma und ungültige Dosis");  // ↳ Gibt "OK BEETGESPRÄCH · Texteingabe,… aus
        Hit("bed.dose.minus");yield return 0;Hit("Beetrat schließen");yield return 0;  // ↳ Löst „bed.dose.minus“ im Test aus
        Must(can>=required&&V.Player.Jobs.Count==0&&w.Total==total,"Folgenlose Vorschau");  // ↳ Prüft „Folgenlose Vorschau“
        Inspect(glass.Id,false);yield return 0;Hit("Pflanzenrat");yield return 0;  // ↳ Ruft Inspect auf
        Hit("bed.dose.minus");yield return 0;Hit("bed.dose.plus");yield return 0;  // ↳ Löst „bed.dose.minus“ im Test aus
        Hit("Gießen bestätigen");yield return 0;  // ↳ Löst „Gießen bestätigen“ im Test aus
        Must(V.Player.Jobs is [{DoseLitres:3.5m}]&&Panel=="","Dosierung");  // ↳ Prüft „Dosierung“
        void Midway(){  // ↳ Definiert die lokale Funktion Midway
            for(int i=0;i<2400;i++){  // ↳ Wiederholt den Schritt, solange i<2400
                V.Advance(.0125);World.Display(V,.0125f,false);  // ↳ Rückt die Simulation um .0125 vor
                if(V.Player.Action=="water"&&V.Player.Jobs[0].Id==glass.Id&&World.Actor(V.Player).Phase<.274f)  // ↳ Prüft „Erst nach dem Eintreten gießen“, falls V.Player.Action=="water"&&V.Player.Jobs…
                    Must(World.Actor(V.Player).Specks==0&&World.WetOpacity==0,"Erst nach dem Eintreten gießen");  // ↳ Prüft „Erst nach dem Eintreten gießen“
                if(V.Player.Action=="water"&&V.Player.Work>=.48*Valley.Length(V.Player.Jobs[0]))return;  // ↳ Beendet den Aufruf, falls V.Player.Action=="water"&&V.Player.Work>…
            }  // ↳ Ende von Zählschleife
            throw new InvalidOperationException("Gießphase nicht erreicht");  // ↳ Lehnt die Eingabe mit InvalidOperationException ab
        }  // ↳ Ende von Midway
        Midway();  // ↳ Ruft Midway auf
        Must(World.Slide(glass.Id)>.95f&&station.Specks>0&&station.RenderedLitres>0&&  // ↳ Prüft „Tür, Kanne und Strahl“
            station.RenderedLitres<(float)can&&w.Total==total,"Tür, Kanne und Strahl");  // ↳ Verknüpft die Teilausdrücke mit <
        Must(station.Splashes>4&&station.SplashHeight is >.018f and <.19f,  // ↳ Prüft station.Splashes>4&&station…
            "Tropfen an den Furchen "+station.SplashHeight);  // ↳ Übergibt "Tropfen an den Furchen "+station…
        var splash=station.Impact-WorldView.Locate(glass);  // ↳ Initialisiert splash mit station.Impact-WorldView.Locate(glass)
        Must(Math.Abs(splash.X)<.97f&&Math.Abs(splash.Z)<.97f&&splash.Y>.29f,"Strahl außerhalb der Erde "+splash);  // ↳ Prüft Math.Abs(splash.X)<.97f&&Math…
        Must(World.WetRadius is >.22f and <.64f&&World.WetOpacity>.8f&&  // ↳ Prüft „Sickerstelle unter Glas“
            Math.Abs(World.PourAt.X)<.98f&&Math.Abs(World.PourAt.Y)<.98f,"Sickerstelle unter Glas");  // ↳ Verknüpft die Teilausdrücke mit <
        float footprint=World.WetRadius;  // ↳ Initialisiert footprint mit World.WetRadius
        World.Focus(WorldView.Locate(glass),31);World.Camera(V,0,true);World.Display(V,0,false);  // ↳ Ruft World.Focus auf
        Must(World.WetBed==glass.Id&&!World.Applied&&World.WetStart==25&&station.Specks>0&&  // ↳ Prüft „Wasser beim Herauszoomen“
            Math.Abs(footprint-World.WetRadius)<.002f,"Wasser beim Herauszoomen");  // ↳ Verknüpft die Teilausdrücke mit <
        var paused=station.FirstDrop;  // ↳ Initialisiert paused mit station.FirstDrop
        int tracks=World.Impressions;  // ↳ Initialisiert tracks mit World.Impressions
        World.Display(V,.3f,true);  // ↳ Ruft World.Display auf
        Must(tracks>0&&World.Impressions==tracks,"Aufgesetzte Stiefel "+tracks);  // ↳ Prüft tracks>0&&World.Impressions=…
        GD.Print($"OK TRITTSPUREN · {tracks} Bodenkontakte auf dem Weg zum Gewächshaus, unverändert in Pause");  // ↳ Gibt $"OK TRITTSPUREN · {tracks}… aus
        Must(footprint==World.WetRadius&&paused.IsEqualApprox(station.FirstDrop),"Pausierter Strahl");  // ↳ Prüft „Pausierter Strahl“
        int clean=V.Player.SoilMarks;  // ↳ Initialisiert clean mit V.Player.SoilMarks
        V.Cancel();World.Display(V,.01f,false);  // ↳ Ruft V.Cancel auf
        Must(V.Player.SoilMarks==clean&&World.WaterMark(glass)==0,"Kein Arbeitsfleck beim Abbruch");  // ↳ Prüft „Kein Arbeitsfleck beim Abbruch“
        Must(w.Can==can&&w.Total==total&&station.Specks==0&&World.WetOpacity==0&&tile.Soil.Moisture==25,"Abbruch");  // ↳ Prüft „Abbruch“
        Must(V.Irrigate(glass.At,glass.At,required).Ok,"Zweiter Anlauf");  // ↳ Prüft „Zweiter Anlauf“
        Midway();  // ↳ Ruft Midway auf
        var mid=ValleyStore.Encode(V);  // ↳ Initialisiert mid mit ValleyStore.Encode(V)
        var previousField=World.GetChildren().OfType<Landscape>().Single().Field;  // ↳ Initialisiert previousField mit World.GetChildren().OfType<Landscape>()…
        LoadWorld(ValleyStore.Decode(mid));World.MorningView(V);World.Display(V,.01f,false);  // ↳ Ruft LoadWorld auf
        Must(World.Slide(glass.Id)>.95f&&World.Actor(V.Player).Specks>0&&Math.Abs(World.WetRadius-footprint)<.014f,"Tür und Strahl nach Laden");  // ↳ Prüft „Tür und Strahl nach Laden“
        for(int i=0;i<200&&World.Actor(V.Player).Phase<.82f;i++){  // ↳ Wiederholt den Schritt, solange i<200&&World.Actor(V.Player).Phase<.82f
            V.Advance(.0125);World.Display(V,.0125f,false);  // ↳ Rückt die Simulation um .0125 vor
        }  // ↳ Ende von Zählschleife
        Must(World.Actor(V.Player).Specks==0&&World.Actor(V.Player).Poured==1&&World.WetOpacity==1&&  // ↳ Prüft „Rückweg vor Buchung“
            V.S.Water.Can==can&&V.Busy,"Rückweg vor Buchung");  // ↳ Verknüpft die Teilausdrücke mit ==
        float finalRadius=World.WetRadius;  // ↳ Initialisiert finalRadius mit World.WetRadius
        var retreat=ValleyStore.Encode(V);  // ↳ Initialisiert retreat mit ValleyStore.Encode(V)
        LoadWorld(ValleyStore.Decode(retreat));  // ↳ Ruft LoadWorld auf
        World.Focus(WorldView.Locate(glass),59);World.Camera(V,0,true);World.Display(V,.01f,false);  // ↳ Ruft World.Focus auf
        Must(World.Actor(V.Player).Specks==0&&World.WetOpacity==1&&Math.Abs(finalRadius-World.WetRadius)<.001f&&  // ↳ Prüft „Nasse Erde beim Laden auf dem Rückweg“
            World.PourAt.Length()<.001f,"Nasse Erde beim Laden auf dem Rückweg");  // ↳ Verknüpft die Teilausdrücke mit <
        World.MorningView(V);  // ↳ Ruft World.MorningView mit V auf
        GD.Print("OK RÜCKWEG · Spritzhöhe, trockene Türschwelle und nasse Erde auch nach Laden ohne sichtbaren Strahl");  // ↳ Gibt "OK RÜCKWEG · Spritzhöhe,… aus
        Drain();World.Display(V,.02f,false);  // ↳ Ruft Drain auf
        w=V.S.Water;tile=V.F.Find(glass.Id)!;  // ↳ Setzt w auf V.S.Water
        Must(w.Total==total+required&&w.Can==can-required&&tile.Soil.Moisture==60&&  // ↳ Prüft „Einmalige Buchung und feuchte Erde“
             World.SoilBand(tile.Id)>band&&World.Droop(glass)>0,"Einmalige Buchung und feuchte Erde");  // ↳ Verknüpft die Teilausdrücke mit >
        Must(World.WetOpacity>.8f&&World.WetStart==25&&World.Applied,"Sickerstelle bei Buchung");  // ↳ Prüft „Sickerstelle bei Buchung“
        var uniform=ValleyStore.Decode(ValleyStore.Encode(V));  // ↳ Initialisiert uniform mit ValleyStore.Decode(ValleyStore.Encode(V))
        Must(uniform.Player.SoilMarks>clean&&World.Actor(V.Player).Marks==uniform.Player.SoilMarks&&  // ↳ Prüft „Arbeitskleidung nach Pflege, Laden und neuem Morgen“
            uniform.Finish().Ok&&uniform.Player.SoilMarks==0,"Arbeitskleidung nach Pflege, Laden und neuem Morgen");  // ↳ Ruft uniform.Finish auf
        GD.Print("OK ARBEITSSPUREN · Abbruch, Bodenkontakt, Laden und Kleiderwechsel am Morgen");  // ↳ Gibt "OK ARBEITSSPUREN · Abbruch,… aus
        for(int i=0;i<35;i++)World.Display(V,.1f,false);  // ↳ Wiederholt den Schritt, solange i<35
        Must(World.Droop(glass)==0&&World.WetOpacity==0&&World.Slide(glass.Id)==0&&World.Actor(V.Player).Specks==0&&  // ↳ Prüft „Erholung oder Doppelbuchung“
             !V.Irrigate(glass.At,glass.At,required).Ok&&w.Total==total+required,"Erholung oder Doppelbuchung");  // ↳ Ergänzt die Argumente von Must
        float blot=World.WaterMark(glass);  // ↳ Initialisiert blot mit World.WaterMark(glass)
        Must(blot>.88f,"Sickerstelle muss nach der Oberflächenwelle sichtbar bleiben");  // ↳ Prüft blot>.88f
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));World.MorningView(V);World.Display(V,0,false);  // ↳ Ruft LoadWorld auf
        tile=V.F.Find(glass.Id)!;  // ↳ Setzt tile auf V.F.Find(glass.Id)!
        Must(Mathf.IsEqualApprox(World.WaterMark(glass),blot)&&V.S.Water.Total==total+required,"Gießspur nach Laden");  // ↳ Prüft „Gießspur nach Laden“
        var now=V.F.Minutes;  // ↳ Initialisiert now mit V.F.Minutes
        V.F.Minutes+=114;World.Display(V,0,false);  // ↳ Ergänzt V.F.Minutes um 114
        Must(World.WaterMark(glass)==0&&tile.Soil.Moisture==60,"Nur Oberflächenspur abtrocknen");  // ↳ Prüft „Nur Oberflächenspur abtrocknen“
        V.F.Minutes=now;World.Display(V,0,false);  // ↳ Setzt V.F.Minutes auf now
        GD.Print("OK GIESSFLECK · unter Glas nach Laden, mit der Hofzeit abgetrocknet, Vorrat und Feuchte erhalten");  // ↳ Gibt "OK GIESSFLECK · unter Glas nach… aus
        Must(V.ConsultBed(tile.Id) is {CanPour:false} advice&&advice.Next.Contains("Nicht gießen")&&  // ↳ Prüft „Pflanzenrat nach dem Gießen“
            V.History(tile)?.Care is {Litres:3.5m},"Pflanzenrat nach dem Gießen");  // ↳ Ruft V.History mit tile auf
        GD.Print("OK VERSICKERN · Strahlkontakt, Teilmenge, Pause, Abbruch, Laden und Einziehen am selben Boden");  // ↳ Gibt "OK VERSICKERN · Strahlkontakt,… aus
        GD.Print("OK PFLANZENRAT · Standort, Prüfmodell, Menge, Abbruch, Bestätigung und Nässe");  // ↳ Gibt "OK PFLANZENRAT · Standort,… aus
        GD.Print("OK REGENMORGEN · Wiese 75 %, Glas 25 → 60 %, 3,5 l einmalig, Zoom, Tür, Auftreffpunkt, Abbruch, Laden und Aufrichtung");  // ↳ Gibt "OK REGENMORGEN · Wiese 75 %,… aus
        Inspect(glass.Id,false);yield return 0;Hit("Pflanzenrat");yield return 0;  // ↳ Ruft Inspect auf
        Must(!Ui.HasAction("Gießen bestätigen")&&Ui.HasAction("Beetarbeit bestätigen")&&V.Player.Jobs.Count==0,  // ↳ Prüft „Bei ausreichender Feuchte nur die andere Pflege anbieten“
            "Bei ausreichender Feuchte nur die andere Pflege anbieten");  // ↳ Übergibt "Bei ausreichender Feuchte nur die andere…
        Hit("Beetarbeit bestätigen");yield return 0;  // ↳ Löst „Beetarbeit bestätigen“ im Test aus
        Must(V.Player.Jobs is [{Tool:"weed"}]&&Panel==""&&w.Total==total+required,"Unkraut statt Wasser");  // ↳ Prüft „Unkraut statt Wasser“
        V.Cancel();  // ↳ Ruft V.Cancel auf
        Must(tile.Weed&&w.Total==total+required,"Pflege abbrechen");  // ↳ Prüft „Pflege abbrechen“
        GD.Print("OK PFLEGEWAHL · bei feuchter Tomate Jäten statt Gießen, einzeln bestätigt und abgebrochen");  // ↳ Gibt "OK PFLEGEWAHL · bei feuchter… aus
        Ui.EndProbe();  // ↳ Die folgende Bauprobe verwendet keinen Beratungsdienst.
        SurfaceChecks();CropVariantChecks();  // ↳ Ruft SurfaceChecks auf
        Paused=true;  // ↳ Setzt Paused auf true
        var original=ValleyStore.Encode(V);  // ↳ Initialisiert original mit ValleyStore.Encode(V)
        SwitchTool("build");yield return 0;Hit("Gartenterrasse");yield return 0;  // ↳ Ruft SwitchTool mit "build" auf
        Must(!IsInstanceValid(previousField)&&IsInstanceValid(World.GetChildren().OfType<Landscape>().Single().Field),  // ↳ Prüft „Bodenmaterial über den Hofwechsel hinaus behalten“
            "Bodenmaterial über den Hofwechsel hinaus behalten");  // ↳ Übergibt "Bodenmaterial über den Hofwechsel hinaus…
        GD.Print("OK HOFWECHSEL · altes Bodenmaterial freigegeben, neue Bodenmaske aktiv");  // ↳ Gibt "OK HOFWECHSEL · altes… aus
        Hit("Sitzplatz gestalten");yield return 0;  // ↳ Löst „Sitzplatz gestalten“ im Test aus
        Must(Frozen&&World.SeatModels==1,"3D-Sitzplatzvorschau");  // ↳ Prüft „3D-Sitzplatzvorschau“
        var wish=Ui.Widget<LineEdit>("seat.wish");  // ↳ Initialisiert wish mit Ui.Widget<LineEdit>("seat.wish")
        wish.Text="Schattiger Sitzplatz bis 53,99 €";  // ↳ Setzt wish.Text auf "Schattiger Sitzplatz bis 53,99 €"
        wish.EmitSignal(LineEdit.SignalName.TextChanged,wish.Text);yield return 0;  // ↳ Ruft wish.EmitSignal auf
        Must(World.SeatModels==0,"Alten Entwurf beim Bearbeiten verwerfen");  // ↳ Prüft „Alten Entwurf beim Bearbeiten verwerfen“
        Hit("Wunsch prüfen");yield return 0;  // ↳ Löst „Wunsch prüfen“ im Test aus
        var firstSeat=World.Target;  // ↳ Initialisiert firstSeat mit World.Target
        Hit("Weitere Lage");yield return 0;  // ↳ Löst „Weitere Lage“ im Test aus
        Must(World.SeatModels==1&&firstSeat.DistanceTo(World.Target)>2,"Andere Lage im Gelände");  // ↳ Prüft „Andere Lage im Gelände“
        Hit("Vorige Lage");yield return 0;  // ↳ Löst „Vorige Lage“ im Test aus
        Must(World.Target.IsEqualApprox(firstSeat),"Vorherige Lage wiederfinden");  // ↳ Prüft „Vorherige Lage wiederfinden“
        wish.Text="Für 2 Personen, Sitzplatz ohne Leuchte und Pflaster";  // ↳ Setzt wish.Text auf "Für 2 Personen, Sitzplatz ohne Leuchte…
        wish.EmitSignal(LineEdit.SignalName.TextChanged,wish.Text);yield return 0;Hit("Wunsch prüfen");yield return 0;  // ↳ Ruft wish.EmitSignal auf
        Must(World.SeatModels==1&&!Ui.HasAction("Sitzplatz light")&&!Ui.HasAction("Sitzplatz paved")&&  // ↳ Prüft „Ausgeschlossene Extras in der Vorschau“
            Ui.HasAction("Sitzplatz plain"),"Ausgeschlossene Extras in der Vorschau");  // ↳ Ruft Ui.HasAction mit "Sitzplatz plain" auf
        wish.Text="Schattiger Sitzplatz mit Leuchte und Pflaster bis 68 €";  // ↳ Setzt wish.Text auf "Schattiger Sitzplatz mit Leuchte und…
        wish.EmitSignal(LineEdit.SignalName.TextChanged,wish.Text);yield return 0;Hit("Wunsch prüfen");yield return 0;  // ↳ Ruft wish.EmitSignal auf
        Must(World.SeatModels==4&&Ui.HasAction("Sitzplatz litpath")&&Ui.HasAction("Sitzplatz bauen")&&  // ↳ Prüft „Schatten mit Leuchte und Pflaster“
            !Ui.HasAction("Sitzplatz plain"),"Schatten mit Leuchte und Pflaster");  // ↳ Ergänzt die Argumente von Must
        GD.Print("OK ABENDPLATZ · vier Vorschauobjekte unter gemeinsamer Preisgrenze mit freiem Zugang");  // ↳ Gibt "OK ABENDPLATZ · vier… aus
        wish.Text="Sitzplatz mit Abendlicht";  // ↳ Setzt wish.Text auf "Sitzplatz mit Abendlicht"
        wish.EmitSignal(LineEdit.SignalName.TextChanged,wish.Text);yield return 0;Hit("Wunsch prüfen");yield return 0;  // ↳ Ruft wish.EmitSignal auf
        Must(World.SeatModels==2,"Hofleuchte am Sitzplatz");  // ↳ Prüft „Hofleuchte am Sitzplatz“
        Hit("Sitzplatz paved");yield return 0;Must(World.SeatModels==3,"Pflasterzugang");  // ↳ Löst „Sitzplatz paved“ im Test aus
        Hit("Entwurf verwerfen");yield return 0;  // ↳ Löst „Entwurf verwerfen“ im Test aus
        Must(World.SeatModels==0&&original.SequenceEqual(ValleyStore.Encode(V)),"Abbruch ohne Kosten");  // ↳ Prüft „Abbruch ohne Kosten“
        decimal cash=V.F.Money;  // ↳ Initialisiert cash mit V.F.Money
        SwitchTool("build");yield return 0;Hit("Gartenterrasse");yield return 0;  // ↳ Ruft SwitchTool mit "build" auf
        Hit("Sitzplatz gestalten");yield return 0;Hit("Sitzplatz light");yield return 0;  // ↳ Löst „Sitzplatz gestalten“ im Test aus
        Hit("Sitzplatz bauen");yield return 0;  // ↳ Löst „Sitzplatz bauen“ im Test aus
        Must(Panel==""&&World.SeatModels==0&&V.F.Money==cash-62&&  // ↳ Prüft „Entwurf übernommen“
            ValleyStore.Decode(ValleyStore.Encode(V)).S.Sites.Count(x=>x.Kind=="terrace")==2,"Entwurf übernommen");  // ↳ Verknüpft die Teilausdrücke mit ==
        MaterialAgeChecks();  // ↳ Ruft MaterialAgeChecks auf
        GD.Print("OK SITZPLATZ · drei geprüfte 3D-Entwürfe, Preisgrenze, Lagewechsel, Abbruch, Bau und Laden");  // ↳ Gibt "OK SITZPLATZ · drei geprüfte… aus
        LoadWorld(Valley.Create(263));yield return 0;  // ↳ Ruft LoadWorld mit Valley.Create(263) auf
        Must(V.Area("hoe",new(0,0),new(4,0)).Ok,"Drei Beete");Drain();  // ↳ Prüft „Drei Beete“
        Must(V.Area("sow",new(0,0),new(4,0),"radish").Ok,"Drei Aussaaten");Drain();yield return 0;  // ↳ Prüft „Drei Aussaaten“
        Hit("Schnell jobs");yield return 0;Hit("Morgenrunde");yield return 0;  // ↳ Löst „Schnell jobs“ im Test aus
        Hit("Runde Heute");yield return 0;Hit("Priorität Kurzer Weg");yield return 0;  // ↳ Löst „Runde Heute“ im Test aus
        var ideas=V.MorningIdeas(V.PlanMorning(V.MorningSettings),MorningPriority.Near);  // ↳ Initialisiert ideas mit V.MorningIdeas(V.PlanMorning(V…
        Must(ideas.Count==3,"Drei Vorschläge");  // ↳ Prüft „Drei Vorschläge“
        Hit("Weg ansehen 2");yield return 0;  // ↳ Löst „Weg ansehen 2“ im Test aus
        Must(Ui.PreviewKey==ideas[2].Key&&!Ui.HasAction("Heute starten")&&Ui.HasAction("Als Erstes wählen")&&!V.Busy,  // ↳ Prüft „Anderen Weg ohne Ausführung ansehen“
            "Anderen Weg ohne Ausführung ansehen");  // ↳ Übergibt "Anderen Weg ohne Ausführung ansehen"
        Hit("Weg ansehen 0");yield return 0;  // ↳ Löst „Weg ansehen 0“ im Test aus
        Must(Ui.PreviewKey==ideas[0].Key&&Ui.HasAction("Heute starten"),"Reihenfolge beim Wegvergleich behalten");  // ↳ Prüft „Reihenfolge beim Wegvergleich behalten“
        // Am Anfang und am Ende der Runde bleiben die Pfeile matt und nennen am Zeiger den Grund (BP-136.01).
        Must(Ui.BlockReason("Vorziehen 0")==Hud.FirstStep&&Ui.BlockReason("Später 2")==Hud.LastStep&&Ui.HasAction("Später 0")&&Ui.HasAction("Vorziehen 2"),  // ↳ Innen frei, am Rand mit Grund.
            "Pfeile am Rand der Runde nennen den Grund · "+Ui.BlockReason("Vorziehen 0")+" · "+Ui.BlockReason("Später 2"));  // ↳ Nennt bei Abweichung beide Sperrgründe.
        Hit("Lokale Empfehlung für Schritt 1");yield return 0;Hit("Vorziehen 1");yield return 0;  // ↳ Löst „Lokale Empfehlung für Schritt 1“ im Test aus
        Hit("Heute starten");yield return 0;  // ↳ Löst „Heute starten“ im Test aus
        Must(V.Player.Jobs.Count==1&&"bed"+V.Player.Jobs[0].Id==ideas[1].Key,"Nur geänderter erster Schritt");  // ↳ Prüft „Nur geänderter erster Schritt“
        var outside=V.By(V.Player.Jobs[0].Id)!;  // ↳ Initialisiert outside mit V.By(V.Player.Jobs[0].Id)!
        World.Focus(WorldView.Locate(outside),10);World.Camera(V,0,true);  // ↳ Ruft World.Focus auf
        Midway();  // ↳ Ruft Midway auf
        var mouth=World.Actor(V.Player);  // ↳ Initialisiert mouth mit World.Actor(V.Player)
        var ground=mouth.Impact;  // ↳ Initialisiert ground mit mouth.Impact
        Must(World.WetRadius>.11f&&Math.Abs(ground.X-outside.X)<.98f&&Math.Abs(ground.Z-outside.Z)<.98f&&  // ↳ Prüft World.WetRadius>.11f&&Math.Abs…
            Math.Abs(ground.Y-World.Contact(ground.X,ground.Z))<.035f,"Strahlkontakt im Freiland "+ground);  // ↳ Verknüpft die Teilausdrücke mit <
        Drain();World.Display(V,.02f,false);  // ↳ Ruft Drain auf
        Must(V.History(V.F.Find(outside.Id)!)?.Care is {Tool:"water",Litres:>0}&&World.WetOpacity>0,"Wirkung auf dem eigenen Hof");  // ↳ Prüft „Wirkung auf dem eigenen Hof“
        GD.Print("OK FREILAND · Gießstrahl und nasse Erde auf dem eigenen Hof");  // ↳ Gibt "OK FREILAND · Gießstrahl und… aus
        yield return 0;  // ↳ Gibt 0 als nächsten Wert aus
        var snapshot=ValleyStore.Encode(V);  // ↳ Initialisiert snapshot mit ValleyStore.Encode(V)
        Hit("Heute fortsetzen");yield return 0;  // ↳ Löst „Heute fortsetzen“ im Test aus
        Must(Panel=="morning"&&Frozen&&!V.Busy,"Folgeweg nur ansehen");  // ↳ Prüft „Folgeweg nur ansehen“
        Hit("Vorziehen 1");yield return 0;  // ↳ Löst „Vorziehen 1“ im Test aus
        Hit("Heute starten");yield return 0;  // ↳ Löst „Heute starten“ im Test aus
        Must(V.Player.Jobs.Count==1&&"bed"+V.Player.Jobs[0].Id==ideas[2].Key,"Nächsten Schritt selbst wählen");  // ↳ Prüft „Nächsten Schritt selbst wählen“
        V.Cancel();yield return 0;  // ↳ Ruft V.Cancel auf
        Must(!V.Busy,"Morgenrunde nach Abbruch");  // ↳ Prüft „Morgenrunde nach Abbruch“
        Hit("Heute fortsetzen");yield return 0;Hit("Heute starten");yield return 0;  // ↳ Löst „Heute fortsetzen“ im Test aus
        Must(V.Player.Jobs.Count==1&&"bed"+V.Player.Jobs[0].Id==ideas[2].Key,"Abgebrochenen Schritt erneut prüfen");  // ↳ Prüft „Abgebrochenen Schritt erneut prüfen“
        LoadWorld(ValleyStore.Decode(snapshot));  // ↳ Ruft LoadWorld auf
        Must(!V.Busy&&V.MorningIdeas(V.PlanMorning(V.MorningSettings),MorningPriority.Near).Count==2,  // ↳ Prüft „Nur eine Ausführung nach Laden“
            "Nur eine Ausführung nach Laden");  // ↳ Übergibt "Nur eine Ausführung nach Laden"
        GD.Print("OK FOLGEWEG · nach jedem Schritt neu geprüft, selbst umsortiert, abgebrochen, fortgesetzt und geladen");  // ↳ Gibt "OK FOLGEWEG · nach jedem… aus
        TransferChecks();  // ↳ Ruft TransferChecks auf
        foreach(int tick in SwitchAtDock())yield return tick;  // ↳ Verarbeitet jedes tick aus SwitchAtDock()
        foreach(int tick in DeliveryMorning())yield return tick;  // ↳ Verarbeitet jedes tick aus DeliveryMorning()
        foreach(int tick in SharedMaterials())yield return tick;  // ↳ Verarbeitet jedes tick aus SharedMaterials()
        GD.Print("OK HEUTE · maximal drei Schritte, Wegpriorität, umsortiert und einzeln gestartet");  // ↳ Gibt "OK HEUTE · maximal drei… aus
        yield return 0;  // ↳ Gibt 0 als nächsten Wert aus
    }  // ↳ Ende von RainMorningChecks

    IEnumerable<int> SharedMaterials(){  // ↳ Definiert SharedMaterials mit Rückgabetyp IEnumerable<int>
        LoadWorld(Valley.Create(884));  // ↳ Ruft LoadWorld mit Valley.Create(884) auf
        V.F.Money+=Enumerable.Range(1,5).Sum(n=>Valley.Fee("shed",n));  // ↳ Deckt die Baugebühr der fünf weiteren Baustellen (BP-014.06), danach steht die Kasse wie vor der Gebühr.
        foreach(int z in new[]{3,8})foreach(int x in new[]{0,-6,6})  // ↳ Verarbeitet jedes z aus new[]{3,8}
            Must(V.Stake(new(0,"shed",new(x,z),0,0)).Ok,"Bauplatz");  // ↳ Prüft „Bauplatz“
        var yards=V.S.Sites.Where(s=>s.Kind=="yard").ToArray();  // ↳ Initialisiert yards mit ein Array aus V.S.Sites.Where(s=>s.Kind=="yard")
        var before=ValleyStore.Encode(V);  // ↳ Initialisiert before mit ValleyStore.Encode(V)
        Inspect(yards[0].Id,true);yield return 0;  // ↳ Ruft Inspect auf
        Hit("Material prüfen");yield return 0;  // ↳ Löst „Material prüfen“ im Test aus
        Hit("Schritt prüfen");yield return 0;  // ↳ Löst „Schritt prüfen“ im Test aus
        Hit("Baustellen vergleichen");yield return 0;  // ↳ Löst „Baustellen vergleichen“ im Test aus
        var cash=Ui.Widget<LineEdit>("build.reserve.number");  // ↳ Initialisiert cash mit Ui.Widget<LineEdit>("build.reserve.number"…
        cash.Text="26,01";cash.EmitSignal(LineEdit.SignalName.TextChanged,cash.Text);yield return 0;  // ↳ Setzt cash.Text auf "26,01"
        Hit("Weitere");yield return 0;  // ↳ Löst „Weitere“ im Test aus
        Hit("Vorrang "+yards[5].Id);yield return 0;  // ↳ Ruft Hit mit "Vorrang "+yards[5].Id auf
        Must(Ui.HasAction("Vorrang "+yards[0].Id)&&!Ui.HasAction("Vorrang "+yards[5].Id),"Vorrang von Seite zwei");  // ↳ Prüft „Vorrang von Seite zwei“
        Hit("Vorrang prüfen");yield return 0;  // ↳ Löst „Vorrang prüfen“ im Test aus
        Must(!Ui.HasAction("Materialentwurf")&&cash.Text=="26,01","Rücklage über Seiten hinweg");  // ↳ Prüft „Rücklage über Seiten hinweg“
        cash.Text="26,00";cash.EmitSignal(LineEdit.SignalName.TextChanged,cash.Text);yield return 0;  // ↳ Setzt cash.Text auf "26,00"
        Must(Ui.HasAction("Materialentwurf"),"Ein Paket ist bezahlbar");  // ↳ Prüft „Ein Paket ist bezahlbar“
        Hit("Materialentwurf");yield return 0;  // ↳ Löst „Materialentwurf“ im Test aus
        Open("");yield return 0;  // ↳ Ruft Open mit "" auf
        Must(before.SequenceEqual(ValleyStore.Encode(V)),"Kein Kauf durch Umverteilung");  // ↳ Prüft „Kein Kauf durch Umverteilung“
        GD.Print("OK BAUVERGLEICH · sechs Baustellen, Vorrang auf Seite zwei, gemeinsame Rücklage, Entwurf verworfen");  // ↳ Gibt "OK BAUVERGLEICH · sechs… aus
    }  // ↳ Ende von SharedMaterials

    IEnumerable<int> DeliveryMorning(){  // ↳ Definiert DeliveryMorning mit Rückgabetyp IEnumerable<int>
        LoadWorld(Valley.Create(263));  // ↳ Ruft LoadWorld mit Valley.Create(263) auf
        var at=new Cell(0,0);  // ↳ Initialisiert at mit ein neues Objekt vom Typ Cell
        void Do(Bloom.Result result){  // ↳ Definiert die lokale Funktion Do
            Must(result.Ok,result.Message);Drain();  // ↳ Prüft result.Ok
        }  // ↳ Ende von Do
        Do(V.Area("hoe",at,new(2,0)));Do(V.Area("sow",at,new(2,0),"radish"));  // ↳ Ruft Do auf
        for(int i=0;i<6&&!V.F.Tiles.First().Ready;i++){  // ↳ Wiederholt den Schritt, solange i<6&&!V.F.Tiles.First().Ready
            if(!V.Game.Wet(V.F.Tiles.First()))Do(V.Area("water",at,new(2,0)));  // ↳ Ruft Do auf, falls !V.Game.Wet(V.F.Tiles.First())
            Do(V.Finish());  // ↳ Ruft Do mit V.Finish() auf
        }  // ↳ Ende von Zählschleife
        Do(V.Order("harvest",at));Do(V.Finish());  // ↳ Ruft Do mit V.Order("harvest",at) auf
        Do(V.SaveMorningSettings(new(Harvest:CareHarvest.Alles)));  // ↳ Ruft Do auf
        var request=V.F.World.Open!;  // ↳ Initialisiert request mit V.F.World.Open!
        Must(V.RequestQuote()!=null&&request.K=="radish","Lieferbare Dorfanfrage");  // ↳ Prüft „Lieferbare Dorfanfrage“
        decimal cash=V.F.Money;  // ↳ Initialisiert cash mit V.F.Money
        yield return 0;  // ↳ Gibt 0 als nächsten Wert aus
        Hit("Schnell jobs");yield return 0;Hit("Morgenrunde");yield return 0;  // ↳ Löst „Schnell jobs“ im Test aus
        Hit("Runde Heute");yield return 0;  // ↳ Löst „Runde Heute“ im Test aus
        var ideas=V.MorningIdeas(V.PlanMorning(V.MorningSettings),MorningPriority.Urgent);  // ↳ Initialisiert ideas mit V.MorningIdeas(V.PlanMorning(V…
        int delivery=ideas.ToList().FindIndex(s=>s.Delivery);  // ↳ Initialisiert delivery mit ideas.ToList().FindIndex(s=>s.Delivery)
        Must(delivery>=0&&ideas.Count>1,"Anfrage und Pflege");  // ↳ Prüft „Anfrage und Pflege“
        Hit("Weg ansehen "+delivery);yield return 0;  // ↳ Ruft Hit auf
        Must(Ui.PreviewKey==ideas[delivery].Key&&V.F.Money==cash&&!V.Busy,"Lieferroute ansehen");  // ↳ Prüft „Lieferroute ansehen“
        if(delivery!=0){Hit("Als Erstes wählen");yield return 0;}  // ↳ Führt den Zweig aus, wenn delivery!=0
        Hit("Heute starten");yield return 0;  // ↳ Löst „Heute starten“ im Test aus
        Must(V.Busy,"Lieferung starten");  // ↳ Prüft „Lieferung starten“
        Open("");Drain();yield return 0;  // ↳ Ruft Open mit "" auf
        Must(V.F.Money==cash+request.Reward&&V.F.World.Open==null&&Ui.HasAction("Heute fortsetzen"),  // ↳ Prüft „Heute fortsetzen direkt am Hof nach dem Verkauf“
            "Heute fortsetzen direkt am Hof nach dem Verkauf");  // ↳ Übergibt "Heute fortsetzen direkt am Hof nach dem…
        Hit("Heute fortsetzen");yield return 0;  // ↳ Löst „Heute fortsetzen“ im Test aus
        Must(Panel=="morning"&&Frozen&&!V.Busy&&Ui.PreviewKey.StartsWith("bed")&&V.F.Money==cash+request.Reward,  // ↳ Prüft „Neue Pflegevorschau ohne zweite Lieferung“
            "Neue Pflegevorschau ohne zweite Lieferung");  // ↳ Übergibt "Neue Pflegevorschau ohne zweite…
        Open("");yield return 0;  // ↳ Ruft Open mit "" auf
        Hit("Runde ausblenden");yield return 0;  // ↳ Löst „Runde ausblenden“ im Test aus
        Must(!Ui.HasAction("Heute fortsetzen")&&!V.Busy,"Runde ausblenden");  // ↳ Prüft „Runde ausblenden“
        GD.Print("OK LIEFERMORGEN · Ernte und Dorfanfrage, Wegvergleich, Verkauf, vom Hof zur nächsten Pflege und Ausblenden");  // ↳ Gibt "OK LIEFERMORGEN · Ernte und… aus
    }  // ↳ Ende von DeliveryMorning

    void GardenChecks(Valley farm)  // ↳ Definiert die Aktion GardenChecks
    {  // ↳ Beginn von GardenChecks
        var terrace=farm.S.Sites.Single(t=>t.Kind=="terrace");  // ↳ Initialisiert terrace mit den eindeutigen Treffer aus farm.S.Sites
        Must(farm.S.Trees.Count>=2&&farm.S.Trees.All(t=>t.Stage==3)&&farm.Pump!=null  // ↳ Prüft „Ausbau und Besatz“
            &&farm.S.Flocks.Single().Birds.Count>0&&farm.F.Tiles.Count(t=>t.Crop!="")>=6,"Ausbau und Besatz");  // ↳ Ergänzt die Argumente von Must
        Must(farm.S.Sites.All(s=>s==terrace||!s.Cells().Any(terrace.Has))&&  // ↳ Prüft „Terrassenzugang“
            !terrace.Has(terrace.Door)&&farm.Map.Find(farm.Home.Door,terrace.Door) is {Count:>0},"Terrassenzugang");  // ↳ Ergänzt die Argumente von Must
        var before=ValleyStore.Encode(farm);  // ↳ Initialisiert before mit ValleyStore.Encode(farm)
        var row=new HashSet<Mesh>();  // ↳ Initialisiert row mit ein neues Objekt vom Typ HashSet<Mesh>
        for(int i=0;i<12;i++){  // ↳ Wiederholt den Schritt, solange i<12
            var seat=(MeshInstance3D)Architecture.Model("terrace",i);  // ↳ Initialisiert seat mit (MeshInstance3D)Architecture.Model…
            var second=(MeshInstance3D)Architecture.Model("terrace",i);  // ↳ Initialisiert second mit (MeshInstance3D)Architecture.Model…
            var bb=seat.GetAabb();  // ↳ Initialisiert bb mit seat.GetAabb()
            Must(bb.Position.X>=-2&&bb.End.X<=2&&bb.Position.Z>=-1.5f&&bb.End.Z<=1.5f  // ↳ Prüft bb.Position.X>=-2&&bb.End.X<…
                &&bb.End.Y is >2.46f and <2.58f&&bb.Position.Y is <0 and >-.1f,"Terrassengrenze "+bb);  // ↳ Ergänzt die Argumente von Must
            var m=seat.Mesh;  // ↳ Initialisiert m mit seat.Mesh
            Must(m==second.Mesh&&row.Add(m)&&m.GetSurfaceCount()>=7,"Terrassenvarianten und Materialgruppen");  // ↳ Prüft „Terrassenvarianten und Materialgruppen“
            for(int j=0;j<m.GetSurfaceCount();j++){  // ↳ Wiederholt den Schritt, solange j<m.GetSurfaceCount()
                using var a=m.SurfaceGetArrays(j);  // ↳ Initialisiert a mit m.SurfaceGetArrays(j)
                var vertices=a[(int)Mesh.ArrayType.Vertex].AsVector3Array();  // ↳ Initialisiert vertices mit a[(int)Mesh.ArrayType.Vertex]…
                var normals=a[(int)Mesh.ArrayType.Normal].AsVector3Array();  // ↳ Initialisiert normals mit a[(int)Mesh.ArrayType.Normal]…
                Must(vertices.All(p=>p.IsFinite())&&normals.All(n=>n.IsFinite()&&n.LengthSquared()>.95f),"Defekte Geometrie");  // ↳ Prüft „Defekte Geometrie“
            }  // ↳ Ende von Zählschleife
            seat.Free();second.Free();  // ↳ Ruft seat.Free auf
        }  // ↳ Ende von Zählschleife
        Must(before.SequenceEqual(ValleyStore.Encode(farm)),"Sichtprüfung verändert Spielstand");  // ↳ Prüft „Sichtprüfung verändert Spielstand“
        var copy=ValleyStore.Decode(before);  // ↳ Initialisiert copy mit ValleyStore.Decode(before)
        decimal cash=copy.F.Money;  // ↳ Initialisiert cash mit copy.F.Money
        Must(copy.Dismantle(terrace.Id).Ok,"Terrasse abbauen");  // ↳ Prüft „Terrasse abbauen“
        decimal built=copy.F.Money;  // ↳ Initialisiert built mit copy.F.Money
        Must(built>=cash&&copy.Build("terrace",terrace.At).Ok&&built-copy.F.Money==terrace.Price,"Kaufpreis");  // ↳ Prüft „Kaufpreis“
        var restored=ValleyStore.Decode(ValleyStore.Encode(copy));  // ↳ Initialisiert restored mit ValleyStore.Decode(ValleyStore.Encode(copy…
        Must(restored.At(terrace.At)?.Kind=="terrace"&&!restored.Build("lamp",terrace.At).Ok,"Belegter Sitzplatz nach Neustart");  // ↳ Prüft „Belegter Sitzplatz nach Neustart“
        GD.Print("OK GARTENTERRASSE · 12 Varianten, Fußabdruck, Zugang, Materialteilung, Abbau, Bauen, Preis und Ladeprobe");  // ↳ Gibt "OK GARTENTERRASSE · 12… aus
    }  // ↳ Ende von GardenChecks

    void BedPlacementChecks(Valley saved)  // ↳ Definiert die Aktion BedPlacementChecks
    {  // ↳ Beginn von BedPlacementChecks
        int count=0,picks=0,crossings=0;  // ↳ Legt count, picks, crossings vom Typ int an
        float maxStep=0;  // ↳ Initialisiert maxStep mit 0
        foreach(var t in saved.F.Tiles.Where(t=>WorldView.PhaseOf(t)>0)){  // ↳ Verarbeitet jedes t aus saved.F.Tiles.Where(t=>WorldView.PhaseOf(t…
            var b=saved.By(t.Id)!;  // ↳ Initialisiert b mit saved.By(t.Id)!
            int variant=Crops.Variant(saved.S.Seed,b.At);  // ↳ Initialisiert variant mit Crops.Variant(saved.S.Seed,b.At)
            var expected=Crops.Model(t.Crop,WorldView.PhaseOf(t),false,t.Weed,variant,t.Density,b.Kind=="glass");  // ↳ Initialisiert expected mit Crops.Model(t.Crop,WorldView.PhaseOf(t)…
            try{  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
                Must(World.CropLayer(t.Id)==expected.GetNode<MeshInstance3D>("Kultur").Mesh,  // ↳ Prüft World.CropLayer(t.Id)==expected…
                    "Andere Pflanze nach dem Laden "+t.Id);  // ↳ Übergibt "Andere Pflanze nach dem Laden "+t.Id
                float x=(float)b.X,z=(float)b.Z;  // ↳ Legt x, z vom Typ float an
                float baseY=World.Rise(x,z)+(b.Kind=="glass"?.28f:b.Raised?.26f:0);  // ↳ Initialisiert baseY mit World.Rise(x,z)+(b.Kind=="glass"?.28f:b…
                Must(World.BedLayersAt(t.Id,baseY),"Erde und Pflanzen auf derselben Höhe "+t.Id);  // ↳ Prüft World.BedLayersAt(t.Id,baseY)
                Must(Mathf.IsEqualApprox(World.Contact(x,z),baseY+Crops.Topsoil(0,0,variant)),"Standhöhe auf dem Beet "+t.Id);  // ↳ Prüft Mathf.IsEqualApprox(World…
                if(b.Raised){  // ↳ Führt den Zweig aus, wenn b.Raised
                    // A ray to the far edge must not fall through onto the next row.
                    var target=new Vector3(x-.5f,baseY+.118f,z-.97f);  // ↳ Initialisiert target mit ein neues Objekt vom Typ Vector3
                    var screen=World.Eye.UnprojectPosition(target);  // ↳ Initialisiert screen mit World.Eye.UnprojectPosition(target)
                    if(World.Eye.IsPositionInFrustum(target)){  // ↳ Führt den Zweig aus, wenn World.Eye.IsPositionInFrustum(target)
                        var cell=new Cell(b.At.X,b.At.Z);  // ↳ Initialisiert cell mit ein neues Objekt vom Typ Cell
                        Must(World.Pick(V,screen,out _,bedsOnly:true)==cell&&World.Pick(V,screen)==cell,  // ↳ Prüft World.Pick(V,screen,out _…
                            "Auswahl am hinteren Beetrand "+t.Id);  // ↳ Übergibt "Auswahl am hinteren Beetrand "+t.Id
                        picks++;  // ↳ Erhöht picks um eins
                    }  // ↳ Ende von Bedingung World.Eye.IsPositionInFrustum…
                    var outside=b.At.Offset(0,2);  // ↳ Initialisiert outside mit b.At.Offset(0,2)
                    if(saved.At(outside)==null){  // ↳ Führt den Zweig aus, wenn saved.At(outside)==null
                        float line=x-.5f;  // ↳ Initialisiert line mit x-.5f
                        float previous=World.WalkingHeight(line,z+.5f);  // ↳ Initialisiert previous mit World.WalkingHeight(line,z+.5f)
                        Must(previous>baseY&&World.Contact(line,z+.98f)>baseY+.11f,"Stand auf Erde und Brett");  // ↳ Prüft „Stand auf Erde und Brett“
                        for(int i=1;i<=100;i++){  // ↳ Wiederholt den Schritt, solange i<=100
                            float h=World.WalkingHeight(line,z+.5f+i*.01f);  // ↳ Initialisiert h mit World.WalkingHeight(line,z+.5f+i*.01f)
                            maxStep=Math.Max(maxStep,Math.Abs(previous-h));  // ↳ Setzt maxStep auf den größeren Wert aus (maxStep,Math.Abs(previous-h))
                            previous=h;  // ↳ Setzt previous auf h
                        }  // ↳ Ende von Zählschleife
                        Must(Mathf.IsEqualApprox(previous,World.Rise(line,z+1.5f)),"Stand auf der Wiese");  // ↳ Prüft „Stand auf der Wiese“
                        crossings++;  // ↳ Erhöht crossings um eins
                    }  // ↳ Ende von Bedingung saved.At(outside)==null
                }  // ↳ Ende von Bedingung b.Raised
                count++;  // ↳ Erhöht count um eins
            }finally{expected.Free();}  // ↳ Ende von geschützter Abschnitt
        }  // ↳ Ende von Schleife über saved.F.Tiles.Where(t…
        Must(count>=2&&picks>0&&crossings>0&&maxStep<.022f,"Hochbeete im Sommergarten "+picks+"/"+crossings+"/"+maxStep);  // ↳ Prüft count>=2&&picks>0&&crossings>0&&…
        GD.Print($"OK BEETSTAND · {count} geladene Kulturen, {picks} Treffer am hinteren Rand, {crossings} Übergänge zur Wiese, maximal {maxStep*1000:0.0} mm Höhenänderung je cm Weg");  // ↳ Gibt $"OK BEETSTAND · {count}… aus
    }  // ↳ Ende von BedPlacementChecks

    IEnumerable<int> SwitchAtDock()  // ↳ Definiert SwitchAtDock mit Rückgabetyp IEnumerable<int>
    {  // ↳ Beginn von SwitchAtDock
        LoadWorld(Valley.Create(263));  // ↳ Ruft LoadWorld mit Valley.Create(263) auf
        Must(V.Order("walk",V.Hall.Service).Ok,"Marktweg");Drain();  // ↳ Prüft „Marktweg“
        Must(V.TakeCart(CartSize.Handkorb).Ok&&V.FetchItem("pea",1).Ok,"Erbsensaat");Drain();  // ↳ Prüft „Erbsensaat“
        Must(V.Order("walk",V.Hall.Checkout).Ok,"Kassenweg");Drain();  // ↳ Prüft „Kassenweg“
        Must(V.PayAtTill(V.TillQuote()).Ok&&V.Hire().Ok,"Bezahlung und Schicht");  // ↳ Prüft „Bezahlung und Schicht“
        decimal cash=V.F.Money;  // ↳ Initialisiert cash mit V.F.Money
        Ui.MarketObject(V.Hall.Dock,true);yield return 0;  // ↳ Ruft Ui.MarketObject auf
        Hit("Ab Rampe");yield return 0;  // ↳ Löst „Ab Rampe“ im Test aus
        for(int i=0;i<1000&&V.Player.Work<.12;i++)V.Advance(.02);  // ↳ Wiederholt den Schritt, solange i<1000&&V.Player.Work<.12
        World.Display(V,.02f,false);yield return 0;  // ↳ Ruft World.Display auf
        Must(V.Player.At==V.Hall.Dock&&World.Centre.Packages==1,"Ware an der Rampe");  // ↳ Prüft „Ware an der Rampe“
        Hit("Fahrten pausieren");yield return 0;  // ↳ Löst „Fahrten pausieren“ im Test aus
        Hit("Mira ab Rampe");yield return 0;  // ↳ Löst „Mira ab Rampe“ im Test aus
        Must(V.PendingPurchase is {Carrier:1}&&V.Player.Jobs.Count==0&&V.InStore("pea")==0,"Eindeutiger Träger");  // ↳ Prüft „Eindeutiger Träger“
        for(int i=0;i<5000&&V.PendingPurchase is {OnBoard:0};i++)V.Advance(.02);  // ↳ Wiederholt den Schritt, solange i<5000&&V.PendingPurchase is {OnBoard:0}
        World.Display(V,0,true);  // ↳ Ruft World.Display auf
        Must(V.PendingPurchase is {Carrier:1,OnBoard:1}&&World.Centre.Packages==0,"Verladung mit Mira");  // ↳ Prüft „Verladung mit Mira“
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));Drain();yield return 0;  // ↳ Ruft LoadWorld auf
        Must(V.PendingPurchase==null&&V.InStore("pea")==1&&V.F.Money==cash&&V.S.Trips==1,"Entladung der Schicht");  // ↳ Prüft „Entladung der Schicht“
        GD.Print("OK ABHOLUNG · Schicht an der Rampe, Ware verschwindet beim Verladen, Spielstand und Hoflager");  // ↳ Gibt "OK ABHOLUNG · Schicht an der… aus
    }  // ↳ Ende von SwitchAtDock

    void TransferChecks()  // ↳ Definiert die Aktion TransferChecks
    {  // ↳ Beginn von TransferChecks
        LoadWorld(Example());  // ↳ Ruft LoadWorld mit Example() auf
        var w=V.S.Water;  // ↳ Initialisiert w mit V.S.Water
        var pump=V.Pump!;  // ↳ Initialisiert pump mit V.Pump!
        float offset=0;int carried=0;  // ↳ Initialisiert offset mit 0
        void Follow(string action,Site site){  // ↳ Definiert die lokale Funktion Follow
            World.Focus(WorldView.Locate(site),7);World.Camera(V,0,true);  // ↳ Ruft World.Focus auf
            for(int i=0;i<3200;i++){  // ↳ Wiederholt den Schritt, solange i<3200
                V.Advance(.0125);World.Display(V,.0125f,false);  // ↳ Rückt die Simulation um .0125 vor
                var worker=World.Actor(V.Player);  // ↳ Initialisiert worker mit World.Actor(V.Player)
                if(V.Player.Action=="walk"&&V.Player.Jobs.FirstOrDefault()?.Tool==action){  // ↳ Führt den Zweig aus, wenn V.Player.Action=="walk"&&V.Player.Jobs…
                    Must(worker.CarryingCan&&worker.GripError("carry_can")<.001f&&worker.Specks==0&&  // ↳ Prüft worker.CarryingCan&&worker…
                        Math.Abs(worker.RenderedLitres-(float)w.Can)<.001f,"Kanne auf dem Weg "+action);  // ↳ Verknüpft die Teilausdrücke mit <
                    carried++;  // ↳ Erhöht carried um eins
                }  // ↳ Ende von Bedingung V.Player.Action=="walk"&&V…
                if(V.Player.Action!=action||V.Player.Work<.31*Valley.Length(V.Player.Jobs[0]))continue;  // ↳ Wechselt zum nächsten Durchlauf, falls V.Player.Action!=action||V.Player.Work<…
                bool take=action!="store";  // ↳ Initialisiert take mit action!="store"
                var hand=take?"fill":action;  // ↳ Initialisiert hand mit je nach take entweder "fill" oder action
                Must(worker.GripError(hand)<.001f&&worker.Specks>0&&worker.Fixture.HasValue,"Griffe und Strahl "+action);  // ↳ Prüft worker.GripError(hand)<…
                Vector3 tap=worker.Fixture!.Value;  // ↳ Initialisiert tap mit worker.Fixture!.Value
                if(take){  // ↳ Führt den Zweig aus, wenn take
                    Must(worker.PlaneError<.0001f&&worker.Impact.DistanceTo(worker.Position+worker.Basis*worker.FillSurface)<.0001f,  // ↳ Prüft „Zulauf endet am steigenden Wasser“
                        "Zulauf endet am steigenden Wasser");  // ↳ Übergibt "Zulauf endet am steigenden Wasser"
                    var first=worker.Position+worker.Basis*worker.FirstDrop;  // ↳ Initialisiert first mit worker.Position+worker.Basis*worker…
                    var aim=worker.Inlet-tap;  // ↳ Initialisiert aim mit worker.Inlet-tap
                    offset=Math.Max(offset,new Vector2(aim.X,aim.Z).Length());  // ↳ Setzt offset auf den größeren Wert aus (offset,new Vector2(aim.X,aim.Z).Length())
                    Must(first.DistanceTo(tap)<.029f&&aim.Y<-.03f&&offset<.09f,"Auslauf über der Öffnung "+action+" "+aim);  // ↳ Prüft first.DistanceTo(tap)<.029f&&aim…
                }else Must(worker.Impact.DistanceTo(tap)<.04f,"Rücklauf in den Trichter");  // ↳ Ende von Bedingung take
                float change=worker.RenderedLitres-(float)w.Can;  // ↳ Initialisiert change mit worker.RenderedLitres-(float)w.Can
                Must((take?change>0:change<0)&&Math.Abs(World.WaterHeight*(float)w.TankCapacity-  // ↳ Prüft (take?change>0:change<0)&&Math…
                    ((float)w.Reserve-(site==pump?change:0)))<.001f,"Pegel während "+action);  // ↳ Ergänzt die Argumente von Math.Abs
                float fromWell=site==pump?0:change*(action=="purify"?2:1);  // ↳ Initialisiert fromWell mit je nach site==pump entweder 0 oder change*(action=…
                Must(Math.Abs(World.WellHeight*w.WellCapacity-((float)w.Well-fromWell))<.001f,  // ↳ Prüft Math.Abs(World.WellHeight*w…
                    "Tageskontingent einschließlich Filterverlust "+action);  // ↳ Übergibt "Tageskontingent einschließlich…
                if(V.Player.Work>=.53*Valley.Length(V.Player.Jobs[0]))return;  // ↳ Beendet den Aufruf, falls V.Player.Work>=.53*Valley.Length(V…
            }  // ↳ Ende von Zählschleife
            throw new InvalidOperationException("Kein Transfer "+action);  // ↳ Lehnt die Eingabe mit InvalidOperationException ab
        }  // ↳ Ende von Follow
        decimal tank=w.Reserve,can=w.Can,well=w.Well;  // ↳ Legt tank, can, well vom Typ decimal an
        Must(can>0&&tank<w.TankCapacity&&V.Order("store",pump.At).Ok,"Rücklauf starten");  // ↳ Prüft „Rücklauf starten“
        Follow("store",pump);  // ↳ Ruft Follow auf
        Must(w.Can==can&&w.Reserve==tank,"Zu früh umgefüllt");  // ↳ Prüft „Zu früh umgefüllt“
        V.Cancel();World.Display(V,.04f,false);  // ↳ Ruft V.Cancel auf
        Must(w.Can==can&&w.Reserve==tank&&World.Actor(V.Player).Specks==0&&  // ↳ Prüft „Rücklauf abbrechen“
            Math.Abs(World.WaterHeight*(float)w.TankCapacity-(float)tank)<.001f,"Rücklauf abbrechen");  // ↳ Verknüpft die Teilausdrücke mit <
        Must(V.Order("store",pump.At).Ok,"Tonne füllen");Drain();  // ↳ Prüft „Tonne füllen“
        Must(w.Can+w.Reserve==tank+can&&w.Reserve>tank,"Wasserbilanz beim Umfüllen");  // ↳ Prüft „Wasserbilanz beim Umfüllen“
        decimal stored=w.Reserve,left=w.Can;  // ↳ Legt stored, left vom Typ decimal an
        if(w.Quality==null)Must(V.StartWaterBook().Ok,"Wasserbuch");  // ↳ Prüft „Wasserbuch“, falls w.Quality==null
        Must(V.CommissionBlend(V.PlanBlend(new(.5m,.3m,true))).Ok,"Mischauftrag");  // ↳ Prüft „Mischauftrag“
        Follow("purify",V.Well);Follow("draw_tank",pump);  // ↳ Ruft Follow auf
        Must(w.Well==well-1&&w.Can==left+.5m&&w.Reserve==stored,"Erster Teil der Mischung");  // ↳ Prüft „Erster Teil der Mischung“
        var loaded=ValleyStore.Decode(ValleyStore.Encode(V));  // ↳ Initialisiert loaded mit ValleyStore.Decode(ValleyStore.Encode(V))
        LoadWorld(loaded);  // ↳ Ruft LoadWorld mit loaded auf
        World.Display(V,0,false);  // ↳ Ruft World.Display auf
        Must(World.Actor(V.Player).ReserveChange<0,"Mischauftrag nach Laden");  // ↳ Prüft „Mischauftrag nach Laden“
        Drain();  // ↳ Ruft Drain auf
        w=V.S.Water;  // ↳ Setzt w auf V.S.Water
        Must(w.Well==well-1&&w.Reserve==stored-.3m&&w.Can==left+.8m,"Menge nach Laden");  // ↳ Prüft „Menge nach Laden“
        Must(V.Order("fill",V.Well.At).Ok,"Brunnenauftrag");  // ↳ Prüft „Brunnenauftrag“
        Follow("fill",V.Well);V.Cancel();  // ↳ Ruft Follow auf
        Must(w.Can==left+.8m&&w.Well==well-1,"Abbruch am Brunnen");  // ↳ Prüft „Abbruch am Brunnen“
        Must(carried>30,"Weg von Brunnen zu Tonne");  // ↳ Prüft „Weg von Brunnen zu Tonne“
        GD.Print($"OK UMFÜLLEN · Tragen, Auslauf, beide Griffe, Rücklauf, Pegel, Abbruch, Aufbereitung und Laden · Versatz {offset*1000:F1} mm");  // ↳ Gibt $"OK UMFÜLLEN · Tragen, Auslauf,… aus
    }  // ↳ Ende von TransferChecks

    // Isolated inputs for a renderer check. No polling of personal profiles.
    void FixtureMotion()  // ↳ Definiert die Aktion FixtureMotion
    {  // ↳ Beginn von FixtureMotion
        var site=V.S.Sites.Single(s=>s.Kind=="glass");  // ↳ Initialisiert site mit den eindeutigen Treffer aus V.S.Sites
        var at=V.Player.At;  // ↳ Initialisiert at mit V.Player.At
        decimal old=V.S.Water.Reserve;  // ↳ Initialisiert old mit V.S.Water.Reserve
        V.S.Water.Reserve=V.S.Water.TankCapacity*.5m;  // ↳ Setzt V.S.Water.Reserve auf V.S.Water.TankCapacity*.5m
        V.Player.At=site.Door;  // ↳ Setzt V.Player.At auf site.Door
        V.Player.Jobs.Add(new("water",site.Door,site.Id));  // ↳ Ergänzt new("water",site.Door,site.Id) in V.Player.Jobs
        World.Display(V,.31f,false);  // ↳ Ruft World.Display auf
        float slide=World.Slide(site.Id);  // ↳ Initialisiert slide mit World.Slide(site.Id)
        Must(slide is >.3f and <.7f&&Mathf.IsEqualApprox(World.WaterHeight,.5f),"Tür auf Rollen und halber Tank");  // ↳ Prüft „Tür auf Rollen und halber Tank“
        World.Display(V,1,true);  // ↳ Ruft World.Display auf
        Must(World.Slide(site.Id)==slide,"Tür in Pause");  // ↳ Prüft „Tür in Pause“
        V.Player.Jobs.Clear();V.Player.At=at;  // ↳ Leert V.Player.Jobs
        V.S.Water.Reserve=0;  // ↳ Setzt V.S.Water.Reserve auf 0
        World.Display(V,.8f,false);  // ↳ Ruft World.Display auf
        Must(World.Slide(site.Id)==0&&World.WaterHeight==0,"Türschluss und leerer Pegel");  // ↳ Prüft „Türschluss und leerer Pegel“
        V.S.Water.Reserve=old;  // ↳ Setzt V.S.Water.Reserve auf old
        World.Display(V,0,false);  // ↳ Ruft World.Display auf
        GD.Print("OK GLASHAUS · Tür am Arbeitsziel, Pause und Rücklauf, halbvolle und leere Pegelsäule");  // ↳ Gibt "OK GLASHAUS · Tür am… aus
    }  // ↳ Ende von FixtureMotion

    IEnumerable<int> GardenViews()  // ↳ Definiert GardenViews mit Rückgabetyp IEnumerable<int>
    {  // ↳ Beginn von GardenViews
        LoadWorld(Example());  // ↳ Ruft LoadWorld mit Example() auf
        int scale=Graphics[VisualSettings.Key.Scale],fog=Graphics[VisualSettings.Key.Fog],light=Graphics[VisualSettings.Key.Lighting];  // ↳ Den gewählten Profilzustand am Ende vollständig wiederherstellen.
        bool inactive=Graphics.ScaledGl||fog==0||light==0;  // ↳ Die Tiefenpassage ist bei skaliertem OpenGL oder ohne Dunst bzw. Licht abgeschaltet.
        if(inactive){  // ↳ Prüft erst die tatsächliche Entscheidung des gewählten Profils.
            V.F.Weather="mist";V.F.Minutes=18*60;World.Camera(V,0,true);  // ↳ Trotz Nebel muss die zusätzliche Luftschicht aus bleiben.
            World.Display(V,.1f,false);yield return 0;  // ↳ Den gerenderten Zustand ohne Zusatzpass prüfen.
            Must(World.Haze==0,"Kein zusätzlicher Bodendunst bei ausgeschaltetem Tiefenpass");  // ↳ Eine aktive Schicht wäre eine Abweichung vom Profil.
            Graphics.Select((int)VisualSettings.Key.Scale,2);  // ↳ Für die Gegenprobe die native Auflösung wählen.
            Graphics.Select((int)VisualSettings.Key.Fog,1);  // ↳ Die Luftperspektive für alle drei Tageszeiten aktivieren.
            Graphics.Select((int)VisualSettings.Key.Lighting,Math.Max(light,1));  // ↳ Mindestens mittlere Beleuchtung für die messbare Luftschicht.
        }  // ↳ Die folgende Spiegelprobe überträgt alle Einstellungen zusammen.
        int reflections=Graphics[VisualSettings.Key.Reflections];  // ↳ Initialisiert reflections mit Graphics[VisualSettings.Key.Reflections]
        Must(World.Mirrors.Active==(reflections>=2)&&World.Mirrors.Changes==(reflections>=2?1:0),  // ↳ Prüft „Spiegelkarte nur für örtliche Spiegelungen aufbauen“
            "Spiegelkarte nur für örtliche Spiegelungen aufbauen");  // ↳ Übergibt "Spiegelkarte nur für örtliche…
        // Exercise the real graphics switch without changing saved preferences.
        Graphics.Select((int)VisualSettings.Key.Reflections,2);  // ↳ Ruft Graphics.Select auf
        World.ApplyVisuals(Graphics);  // ↳ Ruft World.ApplyVisuals mit Graphics auf
        int changes=World.SkyChanges;  // ↳ Initialisiert changes mit World.SkyChanges
        int stamps=World.Mirrors.Changes;  // ↳ Initialisiert stamps mit World.Mirrors.Changes
        float dawn=0,noon=0,dusk=0;  // ↳ Legt dawn, noon, dusk vom Typ float an
        var hut=V.S.Sites.First(site=>site.Kind=="hut");  // ↳ Initialisiert hut mit V.S.Sites.First(site=>site.Kind=="hut")
        float roof=World.Mirrors.TopAt(WorldView.Locate(hut));  // ↳ Initialisiert roof mit World.Mirrors.TopAt(WorldView.Locate(hut))
        Must(roof>2,$"Dach im Spiegelbild {roof}");  // ↳ Prüft roof>2
        foreach(var view in new[]{  // ↳ Verarbeitet jedes view aus new[]{ ("terrace",6.8f,"sun",4.45f,.3f,…
            ("terrace",6.8f,"sun",4.45f,.3f,.48f),  // ↳ Ergänzt die Deklaration von Schleife über new[]{ ("terrace",6.8f,"sun"…
            ("bed",12f,"sun",3.3f,.59f,-.18f),  // ↳ Ergänzt die Deklaration von Schleife über new[]{ ("terrace",6.8f,"sun"…
            ("glass",15.2f,"rain",8f,.41f,.31f),  // ↳ Ergänzt die Deklaration von Schleife über new[]{ ("terrace",6.8f,"sun"…
            ("apple",18.8f,"cloud",8.7f,.32f,.75f),  // ↳ Ergänzt die Deklaration von Schleife über new[]{ ("terrace",6.8f,"sun"…
            ("pond",20f,"mist",7.4f,.37f,-.46f),  // ↳ Ergänzt die Deklaration von Schleife über new[]{ ("terrace",6.8f,"sun"…
            ("hut",8.3f,"snow",22f,.51f,.39f)  // ↳ Ergänzt die Deklaration von Schleife über new[]{ ("terrace",6.8f,"sun"…
        }){  // ↳ Ende von Anfangswerte
            var obj=V.S.Sites.First(o=>o.Kind==view.Item1);  // ↳ Initialisiert obj mit V.S.Sites.First(o=>o.Kind==view.Item1)
            V.F.Minutes=60*view.Item2;  // ↳ Setzt V.F.Minutes auf 60*view.Item2
            V.F.Weather=view.Item3;  // ↳ Setzt V.F.Weather auf view.Item3
            var at=World.OnGround(WorldView.Locate(obj))+Vector3.Up*(obj.Kind=="bed"?.3f:.88f);  // ↳ Initialisiert at mit World.OnGround(WorldView.Locate(obj))…
            World.Focus(at,view.Item4);World.Pitch=view.Item5;World.Yaw=view.Item6;  // ↳ Ruft World.Focus auf
            World.Camera(V,0,true);  // ↳ Ruft World.Camera auf
            for(int i=0;i<3;i++){World.Display(V,.84f,false);yield return 0;}  // ↳ Wiederholt den Schritt, solange i<3
            if(view.Item1=="terrace")dawn=World.Haze;  // ↳ Setzt dawn auf World.Haze, falls view.Item1=="terrace"
            if(view.Item1=="bed")noon=World.Haze;  // ↳ Setzt noon auf World.Haze, falls view.Item1=="bed"
            if(view.Item1=="pond")dusk=World.Haze;  // ↳ Setzt dusk auf World.Haze, falls view.Item1=="pond"
            Must(World.Eye.IsPositionInFrustum(at)&&RenderingServer.GetRenderingInfo(  // ↳ Prüft World.Eye.IsPositionInFrustum(at…
                RenderingServer.RenderingInfo.TotalDrawCallsInFrame)>0,"Bildausschnitt "+view.Item1);  // ↳ Übergibt RenderingServer.RenderingInfo…
        }  // ↳ Ende von Schleife über new[]{ ("terrace",6.8f,"sun"…
        Must(World.SkyChanges>=changes+5&&World.ReflectedSky,"Umgebungslicht folgt dem Himmel");  // ↳ Prüft „Umgebungslicht folgt dem Himmel“
        int paused=World.SkyChanges;  // ↳ Initialisiert paused mit World.SkyChanges
        World.Display(V,0,true);  // ↳ Ruft World.Display auf
        Must(World.SkyChanges==paused,"Unveränderte Himmelsreflexion in Pause");  // ↳ Prüft „Unveränderte Himmelsreflexion in Pause“
        Must(dawn>.03f&&noon<.01f&&dusk>.89f,$"Dunst {dawn} {noon} {dusk}");  // ↳ Prüft dawn>.03f&&noon<.01f&&dusk>.89f
        GD.Print("OK BODENDUNST · feuchter Morgen, klarer Mittag und Nebel am Teich");  // ↳ Gibt "OK BODENDUNST · feuchter Morgen… aus
        Must(World.Mirrors.Changes==stamps,"Kamera darf die Spiegelkarte nicht neu aufbauen");  // ↳ Prüft „Kamera darf die Spiegelkarte nicht neu aufbauen“
        Graphics.Select((int)VisualSettings.Key.Reflections,1);  // ↳ Ruft Graphics.Select auf
        World.ApplyVisuals(Graphics);  // ↳ Ruft World.ApplyVisuals mit Graphics auf
        Must(!World.Mirrors.Active&&World.Mirrors.Leaves.Count==0,"Spiegelkarte und Kronen bei mittlerer Qualität freigeben");  // ↳ Prüft „Spiegelkarte und Kronen bei mittlerer Qualität freigeben“
        Graphics.Select((int)VisualSettings.Key.Reflections,2);  // ↳ Ruft Graphics.Select auf
        World.ApplyVisuals(Graphics);  // ↳ Ruft World.ApplyVisuals mit Graphics auf
        Must(World.Mirrors.Changes==stamps+1&&World.Mirrors.TopAt(WorldView.Locate(hut))==roof&&  // ↳ Prüft „Spiegelkarte nach Profilwechsel erneuern“
            World.Mirrors.Leaves.Count>0&&World.Mirrors.Leaves.All(t=>t.IsFinite()&&t.W>0),  // ↳ Verknüpft die Teilausdrücke mit >
            "Spiegelkarte nach Profilwechsel erneuern");  // ↳ Übergibt "Spiegelkarte nach Profilwechsel erneuern"
        Graphics.Select((int)VisualSettings.Key.Scale,scale);  // ↳ Keine dauerhafte Umstellung der Auflösung.
        Graphics.Select((int)VisualSettings.Key.Fog,fog);  // ↳ Auch bei ausgeschalteter Luftperspektive die persönliche Wahl bewahren.
        Graphics.Select((int)VisualSettings.Key.Lighting,light);  // ↳ Fenster und Lichtquellen wieder im ursprünglichen Profil prüfen.
        Graphics.Select((int)VisualSettings.Key.Reflections,reflections);  // ↳ Ruft Graphics.Select auf
        World.ApplyVisuals(Graphics);  // ↳ Ruft World.ApplyVisuals mit Graphics auf
        var windows=World.FindChildren("Fensterschein","Light3D",true,false);  // ↳ Initialisiert windows mit World.FindChildren("Fensterschein"…
        bool gl=RenderingServer.GetCurrentRenderingMethod()=="gl_compatibility";  // ↳ Initialisiert gl mit RenderingServer.GetCurrentRenderingMethod(…
        Must(windows.Count>0&&windows.All(node=>gl?node is OmniLight3D:node is SpotLight3D),"Lichttyp am Fenster");  // ↳ Prüft „Lichttyp am Fenster“
        World.Focus(WorldView.Locate(V.Market),24);  // ↳ Ruft World.Focus auf
        V.F.Minutes=22*60+6;V.F.Weather="sun";World.Camera(V,0,true);  // ↳ Setzt V.F.Minutes auf 22*60+6
        World.Display(V,.1f,false);yield return 0;  // ↳ Ruft World.Display auf
        Must(World.ThresholdLit(0)==(Graphics[VisualSettings.Key.Lighting]>0),"Fensterschein am Abend");  // ↳ Prüft „Fensterschein am Abend“
        V.F.Minutes=12*60;  // ↳ Setzt V.F.Minutes auf 12*60
        World.Display(V,.1f,false);yield return 0;  // ↳ Ruft World.Display auf
        Must(windows.All(node=>!((Light3D)node).Visible),"Fensterlicht am Mittag aus");  // ↳ Prüft „Fensterlicht am Mittag aus“
        GD.Print("OK FENSTERSCHEIN · Dorf bei Nacht, Lichttyp und Ausschalten am Tag");  // ↳ Gibt "OK FENSTERSCHEIN · Dorf bei… aus
        GD.Print("OK SPIEGELPROFIL · Mittel ohne Geländekopie, Hoch mit lokaler Karte, Rückkehr mit unveränderter Dachhöhe");  // ↳ Gibt "OK SPIEGELPROFIL · Mittel ohne… aus
        GD.Print($"OK SPIEGELBILD · Hütte bis {roof:F2} m in Glas und Wasser, dieselbe Karte in sechs Ansichten");  // ↳ Gibt $"OK SPIEGELBILD · Hütte bis… aus
        GD.Print("OK HIMMELSLICHT · Sonnenstand, Wetter, Spiegelung und pausierte Strahlungskarte");  // ↳ Gibt "OK HIMMELSLICHT · Sonnenstand,… aus
        GD.Print("OK SOMMERLICHT · Schaugarten, sechs Kameras, Morgen bis Abend, Sonne, Regen, Wolken, Dunst und Schnee");  // ↳ Gibt "OK SOMMERLICHT · Schaugarten,… aus
    }  // ↳ Ende von GardenViews
}  // ↳ Ende von Main

public partial class WorldView  // ↳ Definiert die Klasse WorldView
{  // ↳ Beginn von WorldView
    internal int Droop(Site bed)=>signals.Wilt(bed);  // ↳ Droop liefert signals.Wilt(bed)
    internal int SoilBand(int id)=>topsoils[id].level;  // ↳ SoilBand liefert topsoils[id].level
    internal Vector3 AisleVisitor=>people[0].Position;  // ↳ Die tatsächliche Figur beim Durchqueren des Mittelgangs messen.
    internal MeshInstance3D GlassDoor(int id)=>panes[id].Door;  // ↳ GlassDoor liefert panes[id].Door
    internal Mesh CropLayer(int id)=>specimens[id].Mesh.Mesh;  // ↳ CropLayer liefert specimens[id].Mesh.Mesh
    internal bool BedLayersAt(int id,float y)=>Mathf.IsEqualApprox(topsoils[id].node.GlobalPosition.Y,y)&&  // ↳ BedLayersAt liefert Mathf.IsEqualApprox(topsoils[id].node…
        Mathf.IsEqualApprox(specimens[id].Mesh.ToGlobal(Vector3.Up*.098f).Y,y+.098f);  // ↳ Ruft Mathf.IsEqualApprox auf
}  // ↳ Ende von WorldView

public partial class Hud  // ↳ Gerätewechsel auf den lokalen Prüfhof beschränken.
{  // ↳ Beginn des Zugangshelfers.
    internal void FailBedRenewal(){  // ↳ Zieht nur den nächsten Prüftermin des Testhofs vor.
        if(!App.Testing||!PlantActive||ProbeBedReady==null||bedCheck!=null)throw new InvalidOperationException("Keine laufende Beratung mit Prüfdienst.");  // ↳ Kein Aufruf eines echten Dienstes möglich.
        var service=probeService;  // ↳ Die laufende Modellantwort hat bereits ihren eigenen Auftrag.
        try{  // ↳ Nur die Freigabeabfrage soll dieses Mal die gesonderte Bereitschaftsprobe nutzen.
            probeService=null;bedRenew=0;PollCounsel();  // ↳ Den üblichen Neuabgleich mit dem vorbereiteten negativen Ergebnis durchführen.
        }finally{probeService=service;}  // ↳ Auch bei einem Fehler bleibt die künstliche Antwortquelle erhalten.
    }  // ↳ Ende des vorgezogenen Prüfzeitpunkts.
    internal void ProbePlant(bool allowed){  // ↳ Keine Einstellung auf das Gerät schreiben.
        if(!App.Testing)throw new InvalidOperationException();  // ↳ Nur für den internen Bedienlauf.
        probeService=null;device=new(allowed);QueueRedraw();  // ↳ Bereitschaft getrennt von der gespeicherten Zugriffserlaubnis prüfen.
    }  // ↳ Ende des temporären Gerätewechsels.
}  // ↳ Ende der Zugriffshilfe.
