using Godot;  // ↳ Importiert Godot
using System.Diagnostics;  // ↳ Importiert System.Diagnostics
using System.Security.Cryptography;  // ↳ Importiert System.Security.Cryptography
using System.Text.Json;  // ↳ Importiert System.Text.Json
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Main  // ↳ Definiert die Klasse Main
{  // ↳ Beginn von Main
    // Keep this probe independent of the plant generator. The same code can
    // measure the preceding meshes in a second, isolated checkout.
    IEnumerable<int> PlantProfiles()  // ↳ Definiert PlantProfiles mit Rückgabetyp IEnumerable<int>
    {  // ↳ Beginn von PlantProfiles
        var land=World.GetChildren().OfType<Landscape>().Single();  // ↳ Initialisiert land mit den eindeutigen Treffer aus World.GetChildren()…
        foreach(int profile in VisualSettings.DisplayOrder){  // ↳ Verarbeitet jedes profile aus VisualSettings.DisplayOrder
            Graphics.Preset(profile);Graphics.Apply(GetViewport(),true);World.ApplyVisuals(Graphics);  // ↳ Ruft Graphics.Preset mit profile auf
            for(int i=0;i<3;i++)yield return 0;  // ↳ Wiederholt den Schritt, solange i<3
            var elapsed=new double[3];  // ↳ Initialisiert elapsed mit new double[3]
            for(int i=0;i<elapsed.Length;i++){  // ↳ Wiederholt den Schritt, solange i<elapsed.Length
                long begin=Stopwatch.GetTimestamp();  // ↳ Initialisiert begin mit Stopwatch.GetTimestamp()
                yield return 0;  // ↳ Gibt 0 als nächsten Wert aus
                elapsed[i]=Stopwatch.GetElapsedTime(begin).TotalMilliseconds;  // ↳ Setzt elapsed[i] auf Stopwatch.GetElapsedTime(begin)…
            }  // ↳ Ende von Zählschleife
            Array.Sort(elapsed);  // ↳ Ruft Array.Sort mit elapsed auf
            var draws=RenderingServer.GetRenderingInfo(RenderingServer.RenderingInfo.TotalDrawCallsInFrame);  // ↳ Initialisiert draws mit RenderingServer.GetRenderingInfo…
            var triangles=RenderingServer.GetRenderingInfo(RenderingServer.RenderingInfo.TotalPrimitivesInFrame);  // ↳ Initialisiert triangles mit RenderingServer.GetRenderingInfo…
            int total=0,framed=0;  // ↳ Legt total, framed vom Typ int an
            foreach(var node in land.GetChildren().OfType<MultiMeshInstance3D>()){  // ↳ Verarbeitet jedes node aus land.GetChildren().OfType<MultiMeshInstanc…
                if(!node.Name.ToString().StartsWith("Wegsaum",StringComparison.Ordinal)||!node.IsVisibleInTree())continue;  // ↳ Wechselt zum nächsten Durchlauf, falls !node.Name.ToString().StartsWith…
                var batch=node.Multimesh;  // ↳ Initialisiert batch mit node.Multimesh
                total+=batch.VisibleInstanceCount;  // ↳ Ergänzt total um batch.VisibleInstanceCount
                for(int n=0;n<batch.VisibleInstanceCount;n++){  // ↳ Wiederholt den Schritt, solange n<batch.VisibleInstanceCount
                    var root=node.ToGlobal(batch.GetInstanceTransform(n).Origin);  // ↳ Initialisiert root mit node.ToGlobal(batch.GetInstanceTransform(n…
                    if(World.Eye.IsPositionInFrustum(root))framed++;  // ↳ Erhöht framed um eins, falls World.Eye.IsPositionInFrustum(root)
                }  // ↳ Ende von Zählschleife
            }  // ↳ Ende von Schleife über land.GetChildren()…
            Must(draws>0&&triangles>0&&(profile==0?total==0:framed>0&&framed<total),"Blüten im Kamerabereich");  // ↳ Prüft „Blüten im Kamerabereich“
            GD.Print($"OK BLÜTENPROFIL · {Graphics.Title} · {framed}/{total} Wurzeln im Kamerabereich · {draws} Zeichenaufrufe · {triangles} Primitive · Median {elapsed[1]:F1} ms");  // ↳ Gibt $"OK BLÜTENPROFIL · {Graphics… aus
        }  // ↳ Ende von Schleife über VisualSettings.DisplayOrder
    }  // ↳ Ende von PlantProfiles

    // Measure the real viewport in memory. Keep only numbers, never a recording
    // or a player save. The reference composition precedes the close-up.
    IEnumerable<int> SoilRide(){  // ↳ Dieselbe kurze Kamerabewegung über die echten Beete auf allen Grafikstufen.
        Must(DisplayServer.GetName()!="headless","Bodenfahrt benötigt Bildausgabe");  // ↳ Keine Aussage aus einem reinen Logiklauf ableiten.
        bool brief=OS.GetCmdlineUserArgs().Contains("--short");  // ↳ Unter Softwaregrafik genügt eine kleine Funktionsstichprobe.
        LoadWorld(Example());World.MorningView(V);  // ↳ Den Schaugarten stets im gleichen Zustand öffnen.
        SwitchPhoto();  // ↳ Den Hof während der Messung unverändert halten.
        var bed=V.S.Sites.First(s=>s.Kind=="bed"&&s.Owner==0);  // ↳ Echte Erdfläche im Schaugarten.
        var centre=WorldView.Locate(bed);var before=ValleyStore.Encode(V);  // ↳ Vergleichbare Blickmitte und unveränderliche Ausgangslage.
        foreach(int profile in VisualSettings.DisplayOrder){  // ↳ Keine Stufe wegen schwächerer Hardware auslassen.
            Graphics.Preset(profile);Graphics.Apply(GetViewport(),true);World.ApplyVisuals(Graphics);  // ↳ Auch Texturwechsel über den regulären Grafikweg anstoßen.
            void Pose(float t){  // ↳ Gleicher Zoom, gleicher Winkel und gleiche seitliche Bewegung.
                World.Focus(centre+Vector3.Right*(t-.5f),6.5f-2*t);World.Pitch=.97f+.15f*t;World.Yaw=.28f+.47f*t;  // ↳ Zwischen Beet und Furchen wechseln.
                World.Camera(V,0,true);marketView=World.Eye.GlobalTransform;  // ↳ Sofort auf die beabsichtigte Position setzen.
            }  // ↳ Ende eines Kameraschritts.
            for(int i=0;i<(brief?2:4)||Crops.SoilPending&&i<120;i++){Pose(0);yield return 0;}  // ↳ Hintergrundladen außerhalb der Zeitmessung beenden.
            Must(!Crops.SoilPending,"Bodenkarten laden nicht rechtzeitig");  // ↳ Unvollständig gewechselte Profile nicht messen.
            var start=World.Eye.GlobalPosition;var ms=new double[brief?3:7];long draws=0,triangles=0;  // ↳ Ein kurzer Funktionstest ohne feste Leistungsgrenze.
            for(int i=0;i<ms.Length;i++){  // ↳ Drei oder sieben gleichmäßig verteilte Ansichten.
                long begin=Stopwatch.GetTimestamp();Pose((i+1f)/ms.Length);yield return 0;  // ↳ Den Bildwechsel bis zur nächsten Aktualisierung messen.
                ms[i]=Stopwatch.GetElapsedTime(begin).TotalMilliseconds;  // ↳ Nur die Bewegung und Ausgabe in die Stichprobe aufnehmen.
                draws+=(long)RenderingServer.GetRenderingInfo(RenderingServer.RenderingInfo.TotalDrawCallsInFrame);  // ↳ Zeichenaufwand unabhängig von der Zeit zählen.
                triangles+=(long)RenderingServer.GetRenderingInfo(RenderingServer.RenderingInfo.TotalPrimitivesInFrame);  // ↳ Dieselbe Geometrie vor und nach Materialwechsel erkennen.
            }  // ↳ Ende der Kamerastichprobe.
            Array.Sort(ms);  // ↳ Ein einzelner langsamer Bildwechsel bestimmt nicht die Mitte.
            Must(draws>0&&triangles>0&&start.DistanceTo(World.Eye.GlobalPosition)>1&&before.SequenceEqual(ValleyStore.Encode(V)),"Bodenfahrt ohne Bild, Bewegung oder unveränderten Hof");  // ↳ Keine simulierte Bewegung oder Umbuchung.
            GD.Print($"OK BODENFAHRT · {Graphics.Title} · {ms.Length} Bilder · Median {ms[ms.Length/2]:F1} ms · {draws} Zeichenaufrufe · {triangles} Primitive");  // ↳ Summen beziehen sich auf die gemessenen Bilder.
        }  // ↳ Ende der Grafikstufen.
    }  // ↳ Ende der kurzen Bodenfahrt.
    Color[] SampleRoad(Vector3 centre){  // ↳ Dieselben 451 Messpunkte für die Bodenfeuchte und die sichtbare Wegschicht verwenden.
        using var image=GetViewport().GetTexture().GetImage();  // ↳ Initialisiert image mit GetViewport().GetTexture().GetImage()
        var scale=new Vector2(image.GetWidth(),image.GetHeight())/GetViewport().GetVisibleRect().Size;  // ↳ Initialisiert scale mit new Vector2(image.GetWidth(),image…
        var points=new List<Color>();  // ↳ Initialisiert points mit ein neues Objekt vom Typ List<Color>
        for(int z=-20;z<=20;z++)for(int x=-5;x<=5;x++){  // ↳ Wiederholt den Schritt, solange z<=20
            var at=World.OnGround(centre+new Vector3(x*.05f,0,z*.05f))+Vector3.Up*.08f;  // ↳ Initialisiert at mit World.OnGround(centre+new Vector3(x*.05f,0…
            var p=World.Eye.UnprojectPosition(at)*scale;  // ↳ Initialisiert p mit World.Eye.UnprojectPosition(at)*scale
            Must(p.X>=0&&p.X<image.GetWidth()&&p.Y>=0&&p.Y<image.GetHeight(),"Pflaster im Bild");  // ↳ Prüft „Pflaster im Bild“
            points.Add(image.GetPixel((int)p.X,(int)p.Y));  // ↳ Ergänzt image.GetPixel((int)p.X,(int)p.Y… in points
        }  // ↳ Ende von Zählschleife
        return points.ToArray();  // ↳ Liefert ein Array aus points
    }  // ↳ Ende der Bildmessung.
    static int PixelChanges(Color[] a,Color[] b)=>a.Zip(b,(x,y)=>Math.Max(Math.Abs(x.R-y.R),Math.Max(Math.Abs(x.G-y.G),Math.Abs(x.B-y.B))))  // ↳ Stärkste Farbänderung pro Messpunkt.
        .Count(d=>d>8f/255);  // ↳ Dieselbe Schwelle wie beim bisherigen Vergleich der Freilandfeuchte.

    IEnumerable<int> RoadImageChecks(){  // ↳ Kontrollierter Bildvergleich am festen Pflaster unter demselben Himmel.
        Must(DisplayServer.GetName()!="headless","Wegfilm braucht echte Bildausgabe");  // ↳ Ohne Bild keine Aussage über sichtbare Reflexe.
        var farm=Valley.Create(263);var spot=new Cell(0,0);  // ↳ Isolierter Hof ohne vorherige Niederschläge.
        Must(farm.BuildLine("path",[spot.Offset(0,-1),spot,spot.Offset(0,1)],pavers:true).Ok,"Pflaster für die Bildprobe");  // ↳ Drei verbundene Meter für die Messstrecke.
        farm.F.Minutes=450;farm.F.Weather="sun";  // ↳ Frühe Sonne bei unveränderter Beleuchtung.
        LoadWorld(farm);SwitchPhoto();  // ↳ Keine Menüs oder Werkzeuge über dem Weg.
        Graphics.Select((int)VisualSettings.Key.Reflections,1);Graphics.Apply(GetViewport(),true);World.ApplyVisuals(Graphics);  // ↳ Auch im kleinen Profil die Himmelsspiegelung zuschalten.
        var centre=WorldView.Locate(V.At(spot)!);  // ↳ Die Mitte der Platte im Spiel bestimmen.
        World.Focus(centre,4.6f);World.Yaw=.34f;World.Pitch=1.03f;World.Camera(V,0,true);  // ↳ Die Blickrichtung entspricht der Freilandprobe.
        var pose=World.Eye.GlobalTransform;marketView=pose;  // ↳ Zwischen den Zuständen die Kamera festhalten.
        for(int i=0;i<4;i++)yield return 0;  // ↳ Material und Beleuchtung vor der ersten Messung laden.
        var shots=new List<Color[]>();  // ↳ Als Kontrolle zum trockenen Ausgangszustand zurückkehren.
        foreach(var layer in new RoadFilm?[]{null,new(80,0),new(0,80),null}){  // ↳ Nur den flüssigen bzw. gefrorenen Morgenfilm der Probe ändern.
            V.S.Water.RoadAtDawn=layer;World.Display(V,.12f,false);  // ↳ Reguläre Aktualisierung der gemeinsamen Wegkarte auslösen.
            yield return 0;yield return 0;  // ↳ Das neue Bild vollständig ausgeben.
            var film=SurfaceHistory.VisibleFilm(spot);  // ↳ Einen falschen Film nicht mit einer Lichtänderung verwechseln.
            Must(film==V.FilmAt(spot)&&pose.IsEqualApprox(World.Eye.GlobalTransform)&&  // ↳ Die Referenzposition darf sich nicht verschieben.
                (layer==null?film==default:layer.Value.Ice>0?film.Ice>film.Liquid:film.Liquid>film.Ice),"Kamera oder Wegfilm weicht ab");  // ↳ Dominierende Phase auch während der ersten Tagesstunden verlangen.
            shots.Add(SampleRoad(centre));  // ↳ Nur tatsächlich gerenderte Farben auswerten.
        }  // ↳ Kein Versuchsstand wird gespeichert.
        int wet=PixelChanges(shots[0],shots[1]),ice=PixelChanges(shots[1],shots[2]),drift=PixelChanges(shots[0],shots[3]);  // ↳ Bewegungen außerhalb des Films durch eine trockene Gegenmessung abschätzen.
        Must(wet>drift&&ice>drift,$"Kein eindeutiger Wegfilm · Wasser {wet}, Eis {ice}, Kontrolle {drift}");  // ↳ Bei unklarer Bildänderung die Prüfung stoppen.
        GD.Print($"OK WEGBILD · {shots[0].Length} Punkte, trocken zu Wasser {wet}, Wasser zu Eis {ice}, trocken zu trocken {drift} über 8/255, feste Kamera und Himmelsspiegelung");  // ↳ Echte Messwerte für den eingesetzten Renderpfad melden.
    }  // ↳ Ende der kontrollierten Bildprobe.

    IEnumerable<int> SkyFogChecks(){  // ↳ Den sichtbaren Himmelsnebel und die Beleuchtung aus der Himmelskarte getrennt abnehmen.
        Must(DisplayServer.GetName()!="headless"&&RenderingServer.GetCurrentRenderingMethod()=="gl_compatibility","Himmelsnebel braucht Compatibility mit Bildausgabe");  // ↳ Forward+ benutzt einen anderen Nebelpfad.
        var farm=Valley.Create(263);farm.F.Minutes=720;farm.F.Weather="sun";  // ↳ Gleiches Licht für alle drei Messungen am Mittag.
        LoadWorld(farm);SwitchPhoto();  // ↳ Nur die isolierte Bildprobe erhält die Messgeometrie.
        Graphics.Preset(0);Graphics.Select((int)VisualSettings.Key.Lighting,1);Graphics.Select((int)VisualSettings.Key.Reflections,1);  // ↳ Himmel und Spiegelungen ohne bewegtes Wolkenband oder Weichzeichner.
        Graphics.Apply(GetViewport(),true);World.ApplyVisuals(Graphics);  // ↳ Den regulären Spielshader für das Himmelslicht benutzen.
        var env=World.GetChildren().OfType<WorldEnvironment>().Single().Environment;  // ↳ Die tatsächliche Umgebung der Spielwelt prüfen.
        var original=env.Sky;float fog=env.FogSkyAffect;  // ↳ Für die Gegenprobe nur die Anwendung des Nebels am Himmel ändern.
        Must(env.FogEnabled&&Mathf.IsEqualApprox(fog,.38f)&&World.ReflectedSky,"Nebel oder Himmelskarte nicht aktiv");  // ↳ Der Messwert muss zur echten Einstellung des Spiels gehören.
        const uint layer=1u<<19;var eye=World.Eye;var view=eye.CullMask;  // ↳ Eigene Prüfebene außerhalb der regulären Hofobjekte.
        var sun=World.GetChildren().OfType<DirectionalLight3D>().Single();var lit=sun.LightCullMask;  // ↳ Die Kugel soll das reflektierte Himmelslicht zeigen.
        var pose=new Transform3D(Basis.Identity,new Vector3(0,25,0));  // ↳ Ruhender Blick über dem Hof zum gleichen Horizont.
        var sphere=new MeshInstance3D{Layers=layer,Mesh=new SphereMesh{Radius=.55f,Height=1.1f},  // ↳ Eine spiegelnde Kugel in der Mitte der Kamera empfängt das indirekte Licht.
            MaterialOverride=new StandardMaterial3D{Metallic=1,Roughness=.12f,AlbedoColor=Colors.White},  // ↳ Kein Eigenleuchten und keine vorgegebene Spiegeltextur.
            CastShadow=GeometryInstance3D.ShadowCastingSetting.Off};  // ↳ Die Messkugel wirft keine Schatten auf den Hof.
        var before=ValleyStore.Encode(V);var sky=new List<Color[]>();var metal=new List<Color[]>();  // ↳ Bildausschnitte und unveränderten Hof kontrollieren.
        try{  // ↳ Den Aufbau auch bei einem fehlgeschlagenen Bildvergleich entfernen.
            marketView=pose;eye.CullMask=layer;sun.LightCullMask=lit&~layer;  // ↳ Das direkte Sonnenlicht darf die Spiegelmessung nicht überlagern.
            World.AddChild(sphere);sphere.GlobalPosition=pose.Origin+Vector3.Forward*3;  // ↳ Drei Meter vor der Kamera bleibt ein zusammenhängender Himmelsstreifen darüber.
            foreach(var (minute,amount) in new[]{(720,0f),(720,fog),(720,0f),(60,0f)}){  // ↳ Klar, mit Himmelsnebel, wieder klar und als Lichtkontrolle die Nacht.
                V.F.Minutes=minute;env.FogSkyAffect=amount;  // ↳ Der Bodennebel und alle anderen Einstellungen bleiben gleich.
                using var fresh=new Sky{SkyMaterial=original.SkyMaterial,RadianceSize=original.RadianceSize,ProcessMode=Sky.ProcessModeEnum.Quality};  // ↳ Für jeden Durchgang eine vollständige neue Lichtkarte statt der zuletzt berechneten verwenden.
                env.Sky=fresh;  // ↳ Auch bei unveränderter Sonne eine neue Spiegelung erzwingen.
                for(int i=0;i<4;i++)yield return 0;  // ↳ Den Durchgang für die Lichtkarte und danach das sichtbare Bild abschließen.
                Must(pose.IsEqualApprox(eye.GlobalTransform)&&env.FogSkyAffect==amount&&eye.IsPositionInFrustum(sphere.GlobalPosition),"Messaufbau des Himmels verändert");  // ↳ Die beiden Stichproben brauchen eine feste Projektion.
                using var image=GetViewport().GetTexture().GetImage();  // ↳ Nur echte Bildpunkte des laufenden Renderers lesen.
                int w=image.GetWidth(),h=image.GetHeight();  // ↳ Auflösung und Skalierung dürfen die Messorte nicht verschieben.
                var scale=new Vector2(w,h)/GetViewport().GetVisibleRect().Size;  // ↳ Die Kugel in die sichtbare Bildauflösung projizieren.
                var centre=eye.UnprojectPosition(sphere.GlobalPosition)*scale;  // ↳ Bildschirmposition des Kugelmittelpunkts.
                float radius=centre.DistanceTo(eye.UnprojectPosition(sphere.GlobalPosition+Vector3.Right*.55f)*scale);  // ↳ Den abgetasteten Kreis sicher innerhalb der Silhouette halten.
                Must(radius>=12&&centre.Y-radius>h*.18f,"Kugel oder Himmelsstreifen zu klein");  // ↳ Fehlende Auflösung darf die Gegenprobe nicht verdecken.
                Color[] Band(Vector2 at,float half)=>Enumerable.Range(-10,21).SelectMany(y=>Enumerable.Range(-10,21)  // ↳ Zwei feste Raster mit jeweils 441 Messpunkten.
                    .Select(x=>image.GetPixel((int)(at.X+x*half*.1f),(int)(at.Y+y*half*.1f)))).ToArray();  // ↳ Nur innerhalb der gewählten Fläche messen.
                sky.Add(Band(new(w*.5f,h*.1f),h*.06f));metal.Add(Band(centre,radius*.62f));  // ↳ Das innere Quadrat der Kugel enthält keine Hintergrundpixel.
                env.Sky=original;  // ↳ Die temporäre Strahlungskarte vor dem Freigeben aus der Szene nehmen.
            }  // ↳ Beide Bildbereiche unter vier kontrollierten Bedingungen erfasst.
        }finally{  // ↳ Die Messung muss ohne dauerhafte Änderungen enden.
            V.F.Minutes=720;env.Sky=original;env.FogSkyAffect=fog;eye.CullMask=view;sun.LightCullMask=lit;marketView=null;sphere.Free();  // ↳ Einstellungen, Tageszeit und Szene zurücksetzen.
        }  // ↳ Der Hof bleibt auch bei fehlender Bildausgabe geschützt.
        int visible=PixelChanges(sky[0],sky[1]),drift=PixelChanges(sky[0],sky[2]);  // ↳ Die Gegenmessung ohne Nebel begrenzt falsche Farbänderungen.
        int leak=PixelChanges(metal[0],metal[1]),night=PixelChanges(metal[0],metal[3]);  // ↳ Bei anderem Sonnenstand muss die Spiegelung tatsächlich reagieren.
        Must(visible>sky[0].Length/4&&drift==0&&leak==0&&night>metal[0].Length/4&&before.SequenceEqual(ValleyStore.Encode(V)),  // ↳ Sichtbarer Nebel, unverändertes Spiegellicht und eine funktionierende Messfläche.
            $"Himmelsnebel · sichtbar {visible}, Kontrolle {drift}, Spiegel {leak}, Nacht {night}");  // ↳ Die Einzelwerte auch bei einer Abweichung nennen.
        GD.Print($"OK HIMMELSNEBEL · Compatibility, je {sky[0].Length} Punkte über 8/255, 0 auf 38 % am Himmel {visible}, Kontrolle {drift}, Spiegel {leak}, Tag zu Nacht im Spiegel {night}");  // ↳ Das Ergebnis betrifft nur den geprüften Renderer.
    }  // ↳ Keine Aussage zur Leistung einer Grafikkarte.

    IEnumerable<int> GardenLightChecks()  // ↳ Definiert GardenLightChecks mit Rückgabetyp IEnumerable<int>
    {  // ↳ Beginn von GardenLightChecks
        Must(DisplayServer.GetName()!="headless"&&Graphics.Profile==5,"Bildausgabe mit Ultra+ erforderlich");  // ↳ Prüft „Bildausgabe mit Ultra+ erforderlich“
        LoadWorld(Example());  // ↳ Ruft LoadWorld mit Example() auf
        World.MorningView(V);  // ↳ Ruft World.MorningView mit V auf
        Must(V.F.Day==74&&(int)V.F.Minutes==458&&V.S.Water.OpenGround==75,"Sommermorgen");  // ↳ Prüft „Sommermorgen“
        for(int i=0;i<16;i++)yield return 0;  // ↳ Wiederholt den Schritt, solange i<16
        using(var view=GetViewport().GetTexture().GetImage()){  // ↳ Begrenzt die Lebensdauer von var view=GetViewport().GetTexture()…
            int w=view.GetWidth(),h=view.GetHeight();  // ↳ Legt w, h vom Typ int an
            Must(w==836&&h==470,"Messfenster 836 × 470 erforderlich");  // ↳ Prüft „Messfenster 836 × 470 erforderlich“
            var middle=new List<Color>(w*h/4);  // ↳ Initialisiert middle mit ein neues Objekt vom Typ List<Color>
            double light=0;  // ↳ Initialisiert light mit 0
            for(int y=0;y<h;y++)for(int x=0;x<w;x++){  // ↳ Wiederholt den Schritt, solange y<h
                var colour=view.GetPixel(x,y);  // ↳ Initialisiert colour mit view.GetPixel(x,y)
                light+=colour.Luminance;  // ↳ Ergänzt light um colour.Luminance
                if(x>=w/4&&x<w/4+w/2&&y>=h/4&&y<h/4+h/2)middle.Add(colour);  // ↳ Ergänzt colour in middle, falls x>=w/4&&x<w/4+w/2&&y>=h/4&&y<h/4+h/2
            }  // ↳ Ende von Zählschleife
            middle.Sort((a,b)=>a.Luminance.CompareTo(b.Luminance));  // ↳ Ruft middle.Sort auf
            int quarter=middle.Count/4;  // ↳ Initialisiert quarter mit middle.Count/4
            string Band(int start,int count){  // ↳ Definiert die lokale Funktion Band
                var sum=Vector3.Zero;  // ↳ Initialisiert sum mit Vector3.Zero
                for(int n=start;n<start+count;n++)sum+=new Vector3(middle[n].R,middle[n].G,middle[n].B);  // ↳ Wiederholt den Schritt, solange n<start+count
                sum/=count;  // ↳ Teilt sum durch count
                return $"{sum.X:F3}/{sum.Y:F3}/{sum.Z:F3}";  // ↳ Liefert $"{sum.X:F3}/{sum.Y:F3}/{sum.Z:F3}"
            }  // ↳ Ende von Band
            Must(middle[^quarter].Luminance>middle[quarter].Luminance,"Leeres oder einfarbiges Bild");  // ↳ Prüft „Leeres oder einfarbiges Bild“
            GD.Print($"OK GARTENLICHT · {RenderingServer.GetCurrentRenderingMethod()} · {w} × {h} · Luminanz {light*255/(w*h):F2} · RGB {Band(0,quarter)} · {Band(quarter,middle.Count-2*quarter)} · {Band(middle.Count-quarter,quarter)}");  // ↳ Gibt $"OK GARTENLICHT ·… aus
        }  // ↳ Ende von Ressourcenblock

        foreach(var frame in PlantProfiles())yield return frame;  // ↳ Verarbeitet jedes frame aus PlantProfiles()
        if(OS.GetCmdlineUserArgs().Contains("--tal-blueten"))yield break;  // ↳ Beendet die Folge, falls OS.GetCmdlineUserArgs().Contains…
        var lane=V.At(new(-5,-3))!;  // ↳ Initialisiert lane mit V.At(new(-5,-3))!
        Must(lane is {Kind:"path",Owner:0,Pavers:true},"Pflaster zwischen Terrasse und Gemüse");  // ↳ Prüft „Pflaster zwischen Terrasse und Gemüse“
        var centre=WorldView.Locate(lane);  // ↳ Initialisiert centre mit WorldView.Locate(lane)
        World.Focus(centre,4.6f);World.Yaw=.34f;World.Pitch=1.03f;World.Camera(V,0,true);  // ↳ Ruft World.Focus auf
        for(int i=0;i<5;i++)yield return 0;  // ↳ Wiederholt den Schritt, solange i<5
        var wet=SampleRoad(centre);  // ↳ Die feste Messstrecke bei feuchtem Boden erfassen.
        V.S.Water.OpenGround=0;  // ↳ Setzt V.S.Water.OpenGround auf 0
        for(int i=0;i<5;i++)yield return 0;  // ↳ Wiederholt den Schritt, solange i<5
        var dry=SampleRoad(centre);  // ↳ Bei trockenem Boden dieselbe Messstrecke verwenden.
        int changed=PixelChanges(wet,dry);  // ↳ Unveränderte Schwelle auf den gemeinsamen Messpunkten anwenden.
        Must(changed>0,"Kein Unterschied zwischen feuchtem und trockenem Weg");  // ↳ Prüft „Kein Unterschied zwischen feuchtem und trockenem Weg“
        GD.Print($"OK WEGLICHT · {changed}/{wet.Length} Messpunkte über 8/255 · 75 und 0 % Freilandfeuchte");  // ↳ Gibt $"OK WEGLICHT · {changed}/{wet… aus
        V.S.Water.OpenGround=75;  // ↳ Setzt V.S.Water.OpenGround auf 75
        foreach(int profile in VisualSettings.DisplayOrder){  // ↳ Verarbeitet jedes profile aus VisualSettings.DisplayOrder
            Graphics.Preset(profile);Graphics.Apply(GetViewport(),true);World.ApplyVisuals(Graphics);  // ↳ Ruft Graphics.Preset mit profile auf
            for(int i=0;i<4;i++)yield return 0;  // ↳ Wiederholt den Schritt, solange i<4
            var draws=RenderingServer.GetRenderingInfo(RenderingServer.RenderingInfo.TotalDrawCallsInFrame);  // ↳ Initialisiert draws mit RenderingServer.GetRenderingInfo…
            var triangles=RenderingServer.GetRenderingInfo(RenderingServer.RenderingInfo.TotalPrimitivesInFrame);  // ↳ Initialisiert triangles mit RenderingServer.GetRenderingInfo…
            GD.Print($"OK WEGPROFIL · {Graphics.Title} · {draws} Zeichenaufrufe · {triangles} Primitive im Bild");  // ↳ Gibt $"OK WEGPROFIL · {Graphics… aus
        }  // ↳ Ende von Schleife über VisualSettings.DisplayOrder
    }  // ↳ Ende von GardenLightChecks

    // One reproducible garden purchased in the normal rules. No change to the player's slots.
    byte[] ReferenceGarden()  // ↳ Definiert ReferenceGarden mit Rückgabetyp byte[]
    {  // ↳ Beginn von ReferenceGarden
        LoadWorld(Valley.Create(263));  // ↳ Ruft LoadWorld mit Valley.Create(263) auf
        EarnGarden();  // ↳ Ruft EarnGarden auf
        void Work(Bloom.Result r) { Must(r.Ok, r.Message); Drain(); }  // ↳ Definiert die lokale Funktion Work
        Work(V.Build("shed", new(4,3)));  // ↳ Ruft Work auf
        Work(V.Build("glass", new(-10,6)));  // ↳ Ruft Work auf
        Work(V.Build("pond", new(5,-8)));  // ↳ Ruft Work auf
        Work(V.Build("lamp", new(-1,4)));  // ↳ Ruft Work auf
        Work(V.BuildLine("path", Enumerable.Range(-6,6).Select(x=>new Cell(x,5))));  // ↳ Ruft Work auf
        Work(V.BuildLine("path", Enumerable.Range(0,4).Select(x=>new Cell(x,5)), pavers:true));  // ↳ Ruft Work auf
        Work(V.Build("apple", new(6,0)));  // ↳ Ruft Work auf
        string[] crops=["carrot","radish","lettuce"];  // ↳ Initialisiert crops mit ["carrot","radish","lettuce"]
        int index=0;  // ↳ Initialisiert index mit 0
        foreach(var bed in V.F.Tiles.Where(t=>V.By(t.Id)!.Kind=="bed"))  // ↳ Verarbeitet jedes bed aus V.F.Tiles.Where(t=>V.By(t.Id)!.Kind=="bed"…
        {  // ↳ Beginn von Schleife über V.F.Tiles.Where(t=>V.By(t.Id…
            var at=V.By(bed.Id)!.At;  // ↳ Initialisiert at mit V.By(bed.Id)!.At
            var k=crops[index++%crops.Length];  // ↳ Initialisiert k mit crops[index++%crops.Length]
            if(bed.Weed) Work(V.Order("weed",at));  // ↳ Ruft Work mit V.Order("weed",at) auf, falls bed.Weed
            if(V.F.Seeds[k]==0) Work(V.Buy(k));  // ↳ Ruft Work mit V.Buy(k) auf, falls V.F.Seeds[k]==0
            Work(V.Order("sow",at,k));  // ↳ Ruft Work mit V.Order("sow",at,k) auf
            if(!V.Game.Wet(bed))Work(V.Order("water",at));  // ↳ Ruft Work mit V.Order("water",at) auf, falls !V.Game.Wet(bed)
        }  // ↳ Ende von Schleife über V.F.Tiles.Where(t=>V.By(t.Id…
        Work(V.Finish());  // ↳ Ruft Work mit V.Finish() auf
        return ValleyStore.Encode(V);  // ↳ Liefert ValleyStore.Encode(V)
    }  // ↳ Ende von ReferenceGarden

    IEnumerable<int> CameraRides((string place,float hour,string sky,Vector3 centre,float zoom,float tilt,float angle)[] scenes,byte[] small,byte[] grown,bool brief){  // ↳ Bewegt die echte Kamera auf beiden Prüfhöfen über sechs festgelegte Wege.
        const int version=1;int frames=brief?4:600;  // ↳ Vier Schritte prüfen nur den Ablauf, sechshundert liefern sechs langsame Bilder.
        string label=brief?"Kurzlauf ohne Leistungsnachweis":"Fahrmessung";  // ↳ Trennt einen Funktionstest von einer vollständigen Zeitreihe.
        string folder=System.IO.Path.Combine(QaDir,brief?"Kurzfahrten":"Fahrten");  // ↳ Bewahrt die normalen Messdateien und andere Läufe.
        Must(!System.IO.Directory.Exists(folder),"Für die Fahrten einen neuen Messordner wählen");  // ↳ Verhindert eine Mischung mit älteren Messungen.
        System.IO.Directory.CreateDirectory(folder);  // ↳ Speichert nur Prüfhöfe und Zahlen in der isolierten Umgebung.
        string? source=System.Environment.GetEnvironmentVariable("BLOOM_TAL_REFERENCE");  // ↳ Übernimmt auf Wunsch exakt das Referenzpaar des ersten Durchgangs.
        string? machine=System.Environment.GetEnvironmentVariable("BLOOM_TAL_HARDWARE");  // ↳ Freiwillige Gerätebezeichnung ohne Benutzer- oder Rechnernamen.
        string? driver=System.Environment.GetEnvironmentVariable("BLOOM_TAL_DRIVER");  // ↳ Die Treiberversion ist eine getrennte Angabe der prüfenden Person.
        string? revision=System.Environment.GetEnvironmentVariable("BLOOM_TAL_REVISION");  // ↳ Der dokumentierte Stand gehört zur Messreihe.
        string Hash(byte[] bytes)=>Convert.ToHexString(SHA256.HashData(bytes));  // ↳ Vergleicht Prüfhöfe und den gesamten Kameraverlauf.
        float[] Pose(Transform3D eye)=>[eye.Origin.X,eye.Origin.Y,eye.Origin.Z,eye.Basis.Z.X,eye.Basis.Z.Y,eye.Basis.Z.Z];  // ↳ Beschreibt tatsächliche Position und Blickachse ohne Bilddaten.
        var options=VisualSettings.Choices.Select((c,i)=>(c.Caption,value:c.Labels[Graphics[(VisualSettings.Key)i]])).ToDictionary(x=>x.Caption,x=>x.value);  // ↳ Hält auch Einzeloptionen neben dem Profil fest.
        using var process=Process.GetCurrentProcess();  // ↳ Erfasst den belegten Prozessspeicher außerhalb des Zeitfensters.
        string? first=null;  // ↳ Schließt zwei identische Referenzhöfe aus.
        foreach(var (farm,generated) in new[]{("Klein",small),("Last",grown)}){  // ↳ Nutzt standardmäßig den Starthof und den im Spiel aufgebauten Vergleichsgarten.
            string file=farm+".bloomtal";  // ↳ Ein Ausgangsstand pro Hof gilt für alle sechs Orte.
            var original=string.IsNullOrEmpty(source)?generated:System.IO.File.ReadAllBytes(System.IO.Path.Combine(source,file));  // ↳ Fehlende Vergleichshöfe dürfen nicht still ersetzt werden.
            var reference=Hash(original);Must(first!=reference,"Zwei verschiedene Prüfhöfe erforderlich");first=reference;  // ↳ Prüft die Ausgangsdaten vor dem Umstellen von Uhrzeit und Wetter.
            System.IO.File.WriteAllBytes(System.IO.Path.Combine(folder,file),original);  // ↳ Hält das unveränderte Paar für spätere Vergleiche bereit.
            foreach(var (name,time,weather,centre,distance,pitch,angle) in scenes){  // ↳ Benutzt die unveränderten Startwerte der festen Ansichten.
                string? baseline=null;  // ↳ Vergleicht jede Wiederholung mit der vollständig gefahrenen Aufwärmrunde.
                for(int round=0;round<=3;round++){  // ↳ Fahrt null wärmt auf und bleibt aus der Auswertung heraus.
                    var state=ValleyStore.Decode(original);state.F.Minutes=time*60;state.F.Weather=weather;  // ↳ Setzt je Ort die gleiche Tageszeit und Wetterlage.
                    LoadWorld(ValleyStore.Decode(ValleyStore.Encode(state)));SwitchPhoto();  // ↳ Startet jede Runde mit neu geladenem Hof ohne Bedienelemente.
                    var start=Hash(ValleyStore.Encode(V));  // ↳ Hält den echten Beginn nach den Szenenvorgaben fest.
                    float yaw=name=="Dorf"?-Mathf.Pi*.5f*V.Market.Dir:angle;  // ↳ Richtet die Dorffahrt an der Marktfront aus.
                    var origin=name=="Dorf"?WorldView.Locate(V.Market):centre;  // ↳ Verankert alle Fahrten im jeweiligen Hof.
                    var side=new Vector3(MathF.Cos(yaw),0,-MathF.Sin(yaw))*Math.Min(distance*.24f,9f);  // ↳ Bewegt den Blickpunkt quer zum Startblick.
                    void Move(float t){  // ↳ Eine gleich lange Hin- und Rückfahrt verändert Ort, Zoom, Neigung und Richtung.
                        World.Focus(origin+side*t,distance*(1-.22f*t));World.Pitch=pitch+.08f*t;World.Yaw=yaw+.62f*t;  // ↳ Auch der Nahblick bleibt innerhalb des regulären Kamerabereichs.
                        World.Camera(V,0,true);marketView=World.Eye.GlobalTransform;  // ↳ Übergibt die tatsächlich freie Augenposition an die reguläre Bildschleife.
                    }  // ↳ Ende eines Kameraschritts.
                    Move(0);yield return 0;Move(0);yield return 0;  // ↳ Trennt den Aufbau des geladenen Hofs von der Fahrt.
                    var poses=new Transform3D[frames+1];poses[0]=World.Eye.GlobalTransform;  // ↳ Schreibt Kamerawerte ohne Bildrücklesung in einen festen Puffer.
                    var durations=new double[frames];long calls=0,prims=0,visible=0;  // ↳ Bereitet alle Zähler vor der Zeitmessung vor.
                    var size=DisplayServer.WindowGetSize();long last=Stopwatch.GetTimestamp();  // ↳ Misst reale Zeit unabhängig von der Simulationsuhr.
                    for(int i=1;i<=frames;i++){  // ↳ Führt unabhängig von der Geräteleistung dieselben Schritte aus.
                        V.Advance(.05);Move(1-Math.Abs(2f*i/frames-1));yield return 0;  // ↳ Die halbe Reihe endet am Wendepunkt und das letzte Bild am Anfang.
                        long now=Stopwatch.GetTimestamp();durations[i-1]=Stopwatch.GetElapsedTime(last,now).TotalMilliseconds;last=now;  // ↳ Schließt jedes tatsächlich gezeichnete Bild mit dem gleichen Zeitgeber ab.
                        poses[i]=World.Eye.GlobalTransform;  // ↳ Liest die Kamerapose nach dem normalen Zeichendurchlauf zurück.
                        calls+=(long)RenderingServer.GetRenderingInfo(RenderingServer.RenderingInfo.TotalDrawCallsInFrame);  // ↳ Addiert die Aufrufe aller Bilder.
                        prims+=(long)RenderingServer.GetRenderingInfo(RenderingServer.RenderingInfo.TotalPrimitivesInFrame);  // ↳ Erfasst die tatsächlich gerenderte Geometrie.
                        visible+=(long)RenderingServer.GetRenderingInfo(RenderingServer.RenderingInfo.TotalObjectsInFrame);  // ↳ Zählt die dargestellten Objekte.
                    }  // ↳ Ende der gemessenen Strecke.
                    process.Refresh();long rss=process.WorkingSet64;  // ↳ Misst den aktuellen Arbeitsspeicher vor der Auswertung.
                    var end=Hash(ValleyStore.Encode(V));var trace=Hash(JsonSerializer.SerializeToUtf8Bytes(poses.Select(Pose)));  // ↳ Prüft den Endstand und jede einzelne Kamerapose.
                    var pos=Pose(poses[0]);var turn=Pose(poses[frames/2]);var finish=Pose(poses[frames]);  // ↳ Zeigt Start, Wende und Rückkehr im Zahlenprotokoll.
                    Must(!pos.SequenceEqual(turn)&&poses[0].IsEqualApprox(poses[frames])&&size==DisplayServer.WindowGetSize(),"Fahrt oder Auflösung verändert");  // ↳ Schließt eine starre Kamera und fehlende Rückkehr aus.
                    string signature=start+end+trace;baseline??=signature;Must(signature==baseline,"Abweichende Wiederholung in "+farm+" · "+name);  // ↳ Erkennt Unterschiede zu Fahrt null sofort.
                    double frameMs=durations.Average();double? low=brief?null:1000/durations.OrderDescending().Take((frames+99)/100).Average();  // ↳ Berechnet das langsamste Prozent nur für die vollständige Fahrt.
                    var row=new {version,brief,farm,name,round,reference,start,end,trace,pos,turn,finish,time,weather,distance,pitch,yaw,  // ↳ Verknüpft Prüfhof, Runde und unverwechselbare Fahrstrecke.
                        profile=Graphics.Title,options,width=size.X,height=size.Y,method=RenderingServer.GetCurrentRenderingMethod(),renderer=RenderingServer.GetVideoAdapterName(),  // ↳ Erfasst aktive Einstellungen und gemeldeten Adapter automatisch.
                        platform=OS.GetName(),sync=DisplayServer.WindowGetVsyncMode().ToString(),limit=Engine.MaxFps,declared=new{machine,driver,revision},  // ↳ Trennt selbst gemeldete Geräte- und Standangaben von den Laufzeitwerten.
                        frames,durations,frameMs,fps=1000/frameMs,low,worstMs=durations.Max(),rss,gpu=(double?)null,vram=(long?)null,  // ↳ Unbekannte GPU-Auslastung und Speicherbelegung bleiben offen.
                        draws=(double)calls/frames,primitives=(double)prims/frames,objects=(double)visible/frames};  // ↳ Ordnet den Zeitwerten die durchschnittliche sichtbare Last zu.
                    System.IO.File.WriteAllText(System.IO.Path.Combine(folder,$"{farm}-{name}-{round}.json"),JsonSerializer.Serialize(row));  // ↳ Speichert jede Runde separat und erst nach der Zeitmessung.
                    marketView=null;SwitchPhoto();  // ↳ Gibt die Kamera vor dem nächsten Hofwechsel frei.
                }  // ↳ Ende aller vier Fahrten eines Ortes.
                GD.Print($"{label} · {farm} · {name} · einmal aufgewärmt und dreimal gefahren");  // ↳ Nur die erfolgreiche vollständige Folge wird gemeldet.
            }  // ↳ Ende der sechs Orte.
        }  // ↳ Ende beider Prüfhöfe.
        GD.Print($"OK KAMERAFAHRTEN · {label} · 2 Höfe · 6 Orte · je 3 Wiederholungen mit {frames} Bildern nach Aufwärmfahrt");  // ↳ Der technische Ablauf ersetzt keine Freigabe auf Zielhardware.
    }  // ↳ Ende des freiwilligen Fahrvergleichs.
    IEnumerable<int> VisualBenchmark()  // ↳ Definiert VisualBenchmark mit Rückgabetyp IEnumerable<int>
    {  // ↳ Beginn von VisualBenchmark
        Must(Testing && profiling, "Isolierter Vergleich");  // ↳ Prüft „Isolierter Vergleich“
        if(OS.GetCmdlineUserArgs().Contains("--himmelsnebel")){  // ↳ Eigener Bildvergleich für den in Compatibility verwendeten Himmelsnebel.
            Must(!OS.GetCmdlineUserArgs().Any(a=>a is "--wegfilm" or "--bodenfahrt" or "--tal-fahrten" or "--tal-wechsel" or "--tal-geometrie"),"Himmelsnebel einzeln anfordern");  // ↳ Andere Messaufträge nicht still überspringen.
            foreach(var frame in SkyFogChecks())yield return frame;  // ↳ Himmelsfarbe und indirekte Beleuchtung getrennt abtasten.
            yield break;  // ↳ Der Vergleich ersetzt keine Bildzeitmessung.
        }  // ↳ Vorhandene Aufrufe bleiben unverändert.
        if(OS.GetCmdlineUserArgs().Contains("--wegfilm")){  // ↳ Eigener kurzer Einzelaufruf ohne den normalen Leistungsbericht.
            Must(!OS.GetCmdlineUserArgs().Any(a=>a is "--bodenfahrt" or "--tal-fahrten" or "--tal-wechsel" or "--tal-geometrie"),"Wegfilm einzeln anfordern");  // ↳ Keine andere angeforderte Untersuchung verdrängen.
            foreach(var frame in RoadImageChecks())yield return frame;  // ↳ Das echte Bild am ruhenden Weg untersuchen.
            yield break;  // ↳ Diesen Vergleich getrennt von Bildzeiten ausgeben.
        }  // ↳ Alle bisherigen Aufrufe bleiben unverändert.
        if(OS.GetCmdlineUserArgs().Contains("--bodenfahrt")){  // ↳ Die Nahfahrt ist vom vollständigen Bildzeitvergleich getrennt.
            Must(!OS.GetCmdlineUserArgs().Any(a=>a is "--tal-fahrten" or "--tal-wechsel" or "--tal-geometrie"),"Bodenfahrt einzeln anfordern");  // ↳ Keinen angeforderten Vergleich still auslassen.
            foreach(var frame in SoilRide())yield return frame;  // ↳ Über dieselben Beete mit allen verfügbaren Grafikprofilen fahren.
            yield break;  // ↳ Keine weiteren Höfe für die Einzelprobe laden.
        }  // ↳ Ende der optionalen Bodenfahrt.
        bool rides=OS.GetCmdlineUserArgs().Contains("--tal-fahrten");  // ↳ Startet die Fahrten nur im ausdrücklich gewählten Lichtvergleich.
        if(rides)Must(!Filming&&DisplayServer.GetName()!="headless","Kamerafahrten brauchen Bildausgabe ohne Aufnahme");  // ↳ Schließt Bilddateien und den Blindtreiber vor dem ersten Bild aus.
        // Windows can reduce the requested client area to leave room for the title bar.
        if(OS.GetCmdlineUserArgs().Contains("--tal-1080p")){  // ↳ Führt den Zweig aus, wenn OS.GetCmdlineUserArgs().Contains…
            var size=new Vector2I(1920,1080);  // ↳ Initialisiert size mit ein neues Objekt vom Typ Vector2I
            DisplayServer.WindowSetFlag(DisplayServer.WindowFlags.Borderless,true);  // ↳ Ruft DisplayServer.WindowSetFlag auf
            DisplayServer.WindowSetSize(size);  // ↳ Ruft DisplayServer.WindowSetSize mit size auf
            yield return 0;  // ↳ Gibt 0 als nächsten Wert aus
            Must(DisplayServer.WindowGetSize()==size,"Messfenster benötigt 1920 × 1080 Pixel");  // ↳ Prüft „Messfenster benötigt 1920 × 1080 Pixel“
        }  // ↳ Ende von Bedingung OS.GetCmdlineUserArgs().Contains…
        var initial=ValleyStore.Encode(Valley.Create(263));  // ↳ Initialisiert initial mit ValleyStore.Encode(Valley.Create(263))
        var grown=ReferenceGarden();  // ↳ Initialisiert grown mit ReferenceGarden()
        string directory=QaDir;  // ↳ Initialisiert directory mit QaDir
        var args=OS.GetCmdlineUserArgs();  // ↳ Initialisiert args mit OS.GetCmdlineUserArgs()
        // Isolate load-cycle measurements from throughput tests and viewport readbacks.
        bool cycles=args.Contains("--tal-wechsel");  // ↳ Initialisiert cycles mit args.Contains("--tal-wechsel")
        int frames=cycles?3:args.Contains("--short")?12:100;  // ↳ Initialisiert frames mit je nach cycles entweder 3 oder args.Contains…
        int rounds=cycles?4:1;  // ↳ Initialisiert rounds mit je nach cycles entweder 4 oder 1
        var watch=Stopwatch.StartNew();  // ↳ Initialisiert watch mit Stopwatch.StartNew()
        using var proc=Process.GetCurrentProcess();  // ↳ Initialisiert proc mit Process.GetCurrentProcess()
        var scenes=new[] {  // ↳ Initialisiert scenes mit new[] { ("Start",7f,"sun",new Vector3(-3,0…
            ("Start",7f,"sun",new Vector3(-3,0,-3),24f,.58f,.36f),  // ↳ Ergänzt den Wert für scenes
            ("Garten",15f,"sun",new Vector3(-2,.2f,1),12f,.45f,-.3f),  // ↳ Ergänzt den Wert für scenes
            ("Ufer",12f,"rain",new Vector3(7,0,-6),9f,.54f,-.5f),  // ↳ Ergänzt den Wert für scenes
            ("Abend",18.6f,"cloud",new Vector3(0,0,0),29f,.47f,.55f),  // ↳ Ergänzt den Wert für scenes
            ("Dorf",22f,"sun",Vector3.Zero,24f,.45f,0f),  // ↳ Ergänzt den Wert für scenes
            ("Region",11f,"sun",Vector3.Zero,79f,1.22f,0f)  // ↳ Ergänzt den Wert für scenes
        };  // ↳ Ende von Anfangswerte
        if(rides){  // ↳ Verwendet die sechs bekannten Orte ohne die üblichen Einzelmessungen zu ersetzen.
            Must(!cycles&&!args.Contains("--tal-geometrie"),"Fahrten getrennt von Ladewechsel und Geometrie messen");  // ↳ Trennt die Messzwecke.
            foreach(var step in CameraRides(scenes,initial,grown,args.Contains("--short")))yield return step;  // ↳ Fährt beide Höfe nach demselben Plan ab.
            yield break;  // ↳ Erzeugt keine verwechselbaren Standbildergebnisse.
        }  // ↳ Der übrige Lichtvergleich bleibt unverändert.
        for(int round=1;round<=rounds;round++)  // ↳ Wiederholt den Schritt, solange round<=rounds
        foreach(var (name,time,weather,centre,distance,pitch,yaw) in round%2==0?scenes.Reverse():scenes)  // ↳ Setzt VisualBenchmark fort
        {  // ↳ Beginn von Zählschleife
            watch.Restart();  // ↳ Ruft watch.Restart auf
            var farm=ValleyStore.Decode(name=="Start"?initial:grown);  // ↳ Initialisiert farm mit ValleyStore.Decode(name=…
            if(System.Environment.GetEnvironmentVariable("BLOOM_TAL_REFERENCE") is {Length:>0} source)  // ↳ Setzt farm auf ValleyStore.Decode(System.IO.File…, falls System.Environment.GetEnvironmentVariabl…
                farm=ValleyStore.Decode(System.IO.File.ReadAllBytes(System.IO.Path.Combine(source,name+".bloomtal")));  // ↳ Setzt farm auf ValleyStore.Decode(System.IO.File…
            // Controlled weather/time inputs are restricted to this separate QA replay.
            farm.F.Minutes=time*60;  // ↳ Setzt farm.F.Minutes auf time*60
            farm.F.Weather=weather;  // ↳ Setzt farm.F.Weather auf weather
            LoadWorld(ValleyStore.Decode(ValleyStore.Encode(farm)));  // ↳ Ruft LoadWorld auf
            SwitchPhoto();  // ↳ Ruft SwitchPhoto auf
            World.Focus(name=="Dorf"?WorldView.Locate(V.Market):centre,distance);  // ↳ Ruft World.Focus auf
            World.Pitch=pitch;  // ↳ Setzt World.Pitch auf pitch
            World.Yaw=name=="Dorf"?-Mathf.Pi*.5f*V.Market.Dir:yaw;  // ↳ Setzt World.Yaw auf je nach name=="Dorf" entweder -Mathf.Pi*.5f*V… oder yaw
            World.Camera(V,0,true);  // ↳ Ruft World.Camera auf
            marketView=World.Eye.GlobalTransform;  // ↳ Setzt marketView auf World.Eye.GlobalTransform
            var save=ValleyStore.Encode(V);  // ↳ Initialisiert save mit ValleyStore.Encode(V)
            double buildMs=watch.Elapsed.TotalMilliseconds;  // ↳ Initialisiert buildMs mit watch.Elapsed.TotalMilliseconds
            for(int i=0;i<6;i++)yield return 0;  // ↳ Wiederholt den Schritt, solange i<6
            if(args.Contains("--tal-geometrie"))World.GeometryBudget(name);  // ↳ Ruft World.GeometryBudget mit name auf, falls args.Contains("--tal-geometrie")
            var durations=new double[frames];  // ↳ Initialisiert durations mit new double[frames]
            var draws=new long[frames];var primitives=new long[frames];var objects=new long[frames];  // ↳ Initialisiert draws mit new long[frames]
            var cpu=proc.TotalProcessorTime;  // ↳ Initialisiert cpu mit proc.TotalProcessorTime
            watch.Restart();  // ↳ Ruft watch.Restart auf
            for(int i=0;i<frames;i++)  // ↳ Wiederholt den Schritt, solange i<frames
            {  // ↳ Beginn von Zählschleife
                long begin=Stopwatch.GetTimestamp();  // ↳ Initialisiert begin mit Stopwatch.GetTimestamp()
                V.Advance(.05);  // ↳ Rückt die Simulation um .05 vor
                yield return 0;  // ↳ Gibt 0 als nächsten Wert aus
                durations[i]=Stopwatch.GetElapsedTime(begin).TotalMilliseconds;  // ↳ Setzt durations[i] auf Stopwatch.GetElapsedTime(begin)…
                draws[i]=(long)RenderingServer.GetRenderingInfo(RenderingServer.RenderingInfo.TotalDrawCallsInFrame);  // ↳ Setzt draws[i] auf (long)RenderingServer.GetRenderingInfo…
                primitives[i]=(long)RenderingServer.GetRenderingInfo(RenderingServer.RenderingInfo.TotalPrimitivesInFrame);  // ↳ Setzt primitives[i] auf (long)RenderingServer.GetRenderingInfo…
                objects[i]=(long)RenderingServer.GetRenderingInfo(RenderingServer.RenderingInfo.TotalObjectsInFrame);  // ↳ Setzt objects[i] auf (long)RenderingServer.GetRenderingInfo…
            }  // ↳ Ende von Zählschleife
            var cpuCores=(proc.TotalProcessorTime-cpu).TotalMilliseconds/watch.Elapsed.TotalMilliseconds;  // ↳ Initialisiert cpuCores mit (proc.TotalProcessorTime-cpu)…
            proc.Refresh();  // ↳ Ruft proc.Refresh auf
            var eye=World.Eye.GlobalTransform;  // ↳ Initialisiert eye mit World.Eye.GlobalTransform
            double average=durations.Average();  // ↳ Initialisiert average mit durations.Average()
            var row=new {name,round,nodes=Performance.GetMonitor(Performance.Monitor.ObjectNodeCount),  // ↳ Initialisiert row mit new {name,round,nodes=Performance…
                orphans=Performance.GetMonitor(Performance.Monitor.ObjectOrphanNodeCount),  // ↳ Ergänzt den Wert für row
                managed=GC.GetTotalMemory(false),profile=Graphics.Title,weather,time,distance,pitch,yaw,buildMs,frames,  // ↳ Ergänzt den Wert für row
                renderer=RenderingServer.GetVideoAdapterName(),method=RenderingServer.GetCurrentRenderingMethod(),  // ↳ Ergänzt den Wert für row
                width=DisplayServer.WindowGetSize().X,height=DisplayServer.WindowGetSize().Y,  // ↳ Ergänzt den Wert für row
                pos=new[]{eye.Origin.X,eye.Origin.Y,eye.Origin.Z,eye.Basis.Z.X,eye.Basis.Z.Y,eye.Basis.Z.Z},  // ↳ Ergänzt den Wert für row
                start=Convert.ToHexString(SHA256.HashData(save)),end=Convert.ToHexString(SHA256.HashData(ValleyStore.Encode(V))),  // ↳ Ergänzt den Wert für row
                draws=draws.Average(),primitives=primitives.Average(),objects=objects.Average(),  // ↳ Ergänzt den Wert für row
                frameMs=average,fps=1000/average,low=frames<100?(double?)null:1000/durations.OrderDescending().Take((frames+99)/100).Average(),  // ↳ Ergänzt den Wert für row
                rss=proc.WorkingSet64,cpuCores,resources=Performance.GetMonitor(Performance.Monitor.ObjectResourceCount),  // ↳ Ergänzt den Wert für row
                gpu=(double?)null,vram=(long?)null,durations};  // ↳ Ergänzt den Wert für row
            var path=System.IO.Path.Combine(directory,cycles?$"{round}-{name}":name);  // ↳ Initialisiert path mit System.IO.Path.Combine(directory…
            System.IO.File.WriteAllText(path+".json",JsonSerializer.Serialize(row));  // ↳ Ruft System.IO.File.WriteAllText auf
            System.IO.File.WriteAllBytes(path+".bloomtal",save);  // ↳ Ruft System.IO.File.WriteAllBytes auf
            // No GPU readback in measurement runs, even with display enabled.
            GD.Print($"OK Ansicht {name} · {row.fps:F2} FPS · {row.draws:F0} Aufrufe · {row.method}");  // ↳ Gibt $"OK Ansicht {name} · {row… aus
            SwitchPhoto();  // ↳ Ruft SwitchPhoto auf
            marketView=null;  // ↳ Setzt marketView auf null
        }  // ↳ Ende von Zählschleife
    }  // ↳ Ende von VisualBenchmark
}  // ↳ Ende von Main
