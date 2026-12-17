using Godot;
using System.Text.Json;
namespace Tal;

public partial class Main
{
    IEnumerable<int> GraphicsChecks()
    {
        SolarChecks();
        SurfaceChecks();CropVariantChecks();SpecimenChecks();
        Open("");yield return 0;
        byte[] before=ValleyStore.Encode(V);
        Hit("Menü");yield return 0;
        Hit("Grafik");yield return 0;
        Must(Panel=="graphics","Grafikfenster");
        Shot("grafikmenu");
        var previous=Crops.Topcoat(0);
        for(int n=1;n<=10;n++){
            var wetter=Crops.Topcoat(n);
            Must(wetter.AlbedoColor.R<previous.AlbedoColor.R&&wetter.Roughness<previous.Roughness&&
                wetter==Crops.Topcoat(n)&&wetter.AlbedoTexture==previous.AlbedoTexture,"Bodenfeuchte");
            previous=wetter;
        }
        int grass=0;
        foreach(int level in VisualSettings.DisplayOrder)
        {
            Hit("Grafik "+level);yield return 0;
            var loadedSettings=new VisualSettings();
            loadedSettings.Load(GraphicsPath);
            Must(loadedSettings.Profile==level && loadedSettings.Copy().SequenceEqual(Graphics.Copy()),"Profil nach Neustart");
            if(level<=3){
                Must(World.DrawnGrass>grass,"Wiesendichte");
                grass=World.DrawnGrass;
            }else Must(World.DrawnGrass==grass,"Gleiche Wiesen bei gleicher Dichte");
            Must(GetViewport().AnisotropicFilteringLevel==(Viewport.AnisotropicFiltering)Graphics[VisualSettings.Key.Anisotropy],
                "Texturfilter");
            Must(World.LocalLight==(VisualSettings.Forward&&Graphics[VisualSettings.Key.Indirect]>0),"Raumlicht und Renderpfad");
            Must(GetViewport().Msaa3D==(Viewport.Msaa)Graphics[VisualSettings.Key.Samples],"Kantenglättung");
            if(level==5)Must(World.DepthPass,"Ultra+ ohne Tiefenauswertung");
            Must(World.DepthPass==(level!=0&&!Graphics.ScaledGl),"Profil und Tiefenkopie "+level);
            Must(ValleyStore.Encode(V).SequenceEqual(before),"Grafik änderte den Hof");
        }
        for(int i=0;i<60&&Crops.Loam.Height?.GetWidth()!=4096;i++)yield return 0;
        Must(Crops.Loam.Colour.GetWidth()==2048&&Crops.Loam.Normal.GetWidth()==2048&&
            Crops.FieldSkin(76).GetShaderParameter("soil_relief").As<Texture2D>().GetWidth()==4096,"Ultra+ Bodenauflösung");
        for(int i=0;i<144&&!Haven.Fine;i++)yield return 0;
        Must(Haven.Fine&&Lanes.GravelDetail(2048),"2K-Wiese, Laub, Rinde, Holz, Auslauf und Schotter");
        Crops.SoilQuality(2,2);
        Must(Crops.Loam.Colour.GetWidth()==2048&&Crops.Loam.Height?.GetWidth()==1024,
            "Ausschließlich die 4K-Karte freigeben");
        Crops.SoilQuality(3,3); // Return to medium before the request can complete.
        Hit("Grafik 1");yield return 0;
        Must(!Haven.Fine&&Lanes.GravelDetail(1024),"Nahkarten freigegeben");
        Must(Crops.Loam==SurfaceSet.Load("farm_soil")&&
            Crops.FieldSkin(76).GetShaderParameter("soil_relief").As<Texture2D>().GetWidth()==1024,
            "Standardkarten nach Profilwechsel");
        if(WorldView.PanoramaSupport){
            for(int i=0;i<90&&!World.PanoramaActive;i++)yield return 0;
            Must(World.PanoramaActive,"Drei Tageslichter im Himmelsmaterial");
            GD.Print("OK HIMMELSKARTEN · BPTC, drei HDR-Karten, gemeinsames Licht und Spiegelungen");
        }
        GD.Print("OK BODENKARTEN · 2K Farbe und Normalen, 4K Höhenprofil, zurück zu 1K");
        var defaults=Graphics.Copy();
        for(int i=0;i<defaults.Length;i++)
        {
            if(i%12==0){Hit("Bildseiten "+i/12);yield return 0;}
            int next=(defaults[i]+1)%VisualSettings.Choices[i].Labels.Length;
            Ui.Widget<OptionButton>("bild."+i).EmitSignal(OptionButton.SignalName.ItemSelected,next);
            yield return 0;
            var reload=new VisualSettings();
            reload.Load(GraphicsPath);
            Must(reload.Copy()[i]==next&&reload.Title.EndsWith("angepasst",StringComparison.Ordinal),"Einzelwert "+i);
            if(i==(int)VisualSettings.Key.Scale)
                Must(World.DepthPass!=Graphics.ScaledGl,"Tiefenpfad nach Änderung");
            Hit("Standard "+i);yield return 0;
            if(i==(int)VisualSettings.Key.Scale){
                Must(World.DepthPass,"Tiefenpfad nach Rücknahme");
                GD.Print("OK TIEFENPUFFER · aktive Bildgröße, Glättung und Rückkehr zur nativen Auflösung");
            }
            Must(Graphics.Copy().SequenceEqual(defaults),"Einzelrücknahme "+i);
        }
        string broken=Path.Combine(QaDir,"Grenzen.cfg");
        File.WriteAllText(broken,"[Anzeige]\nProfil=-5\nGrass=10000\nScale=\"nein\"\n");
        var fallback=new VisualSettings();fallback.Load(broken);
        Must(fallback.Copy().SequenceEqual(defaults),"Ungültige Grafikoption");
        Hit("Leistungsmonitor");yield return 0;
        Must(Meter.Visible&&Meter.Count==0,"Neues Messfenster");
        Meter.Sample(-1); Meter.Sample(double.NaN);
        for(int i=0;i<99;i++)Meter.Sample(10);
        Meter.Sample(50);Meter.Measure();
        Must(Math.Abs(Meter.Average-10.4)<1e-6&&Meter.Low==20,"Bildzeit / langsamstes Prozent");
        for(int i=0;i<601;i++) Meter.Sample(8+i);
        yield return 0;
        Hit("Messung");yield return 0;
        string latest=Directory.EnumerateFiles(MeasurementPath,"Hof-*.json").MaxBy(File.GetLastWriteTimeUtc)!;
        using(var json=JsonDocument.Parse(File.ReadAllBytes(latest)))
        {
            var history=json.RootElement.GetProperty("frameTimesMs");
            Must(history.GetArrayLength()==600&&history[0].GetInt32()==9&&history[599].GetInt32()==608,"Reihenfolge der Bildzeiten");
            Must(json.RootElement.GetProperty("vramBytes").ValueKind==JsonValueKind.Null,"Unbekannter VRAM");
        }
        File.Delete(latest);
        Hit("Leistungsmonitor");yield return 0;
        Open("");yield return 0;
        Must(!Meter.Visible && ValleyStore.Encode(V).SequenceEqual(before),"Unabhängige Anzeige");
        Open("profiles");yield return 0;
        Hit("Schaugarten");yield return 0;
        Hit("Szenario abbrechen");yield return 0;
        Must(!GardenPreview&&ValleyStore.Encode(V).SequenceEqual(before),"Szenario abbrechen");
        Open("");yield return 0;
        var copy=Example();
        GardenChecks(copy);
        Must(copy.F.Tiles.Count>=6&&copy.S.Sites.Any(x=>x.Kind=="pond")&&copy.S.Sites.Any(x=>x.Kind=="glass")&&
            copy.S.Sites.Any(x=>x.Kind=="shed")&&copy.S.Sites.Any(x=>x.Kind=="apple"),"Echter Garten");
        if(OS.GetCmdlineUserArgs().Contains("--tal-grafik")){
            Must(Save(false),"Ausgangsplatz vor Szenario");
            int original=Slot;
            Open("profiles");yield return 0;
            Hit("Schaugarten");yield return 0;
            int free=Enumerable.Range(1,3).First(i=>!UsedSlots[i]);
            Hit("Schaugarten "+free);yield return 0;
            Must(Slot==free&&V.F.Day==copy.F.Day&&Store.Load(original).F.Tiles.Count==0,"Unabhängiger Platz");
            BedPlacementChecks(Store.Load(free));
            FixtureMotion();
            Must(V.Finish().Ok&&Save(false)&&Store.Load(Slot).F.Day==copy.F.Day+1,"Schaugarten weiterspielen");
            Open("");yield return 0;
            Hit("Karte");yield return 0;Hit("Vegetation");yield return 0;
            Must(Panel=="nature"&&Frozen,"Feldbeobachtung");
            KeyPress(Key.F1);yield return 0;
            Must(Ui.GuideTopic=="nature","Anleitung zur Feldbeobachtung");
            KeyPress(Key.Escape);yield return 0;
            foreach(string layer in new[]{"Wind","Wärme","Bewuchs","Boden","Feuchte","Sonne"}){Hit("Klima "+layer);yield return 0;}
            Ui.OpenNature(V.By(V.F.Tiles.First(t=>t.Crop!="").Id));yield return 0;
            Hit("Natur Pflanzenverlauf");yield return 0;
            Hit("Natur Bestand");yield return 0;
            int read=0;
            foreach(var t in V.F.Tiles.Where(t=>V.History(t)?.Shoots!=null)){
                var site=V.By(t.Id)!;
                for(int i=0;i<Bloom.Planting.For(t).Plants;i++){
                    Must(World.SignalAt(site,i)==V.Specimen(t,i),"Pflanzplatz im Grafikfeld");
                    read++;
                }
            }
            Must(read>0,"Einzelpflanzen im Schaugarten");
            GD.Print($"OK GEWEBE · {read} Pflanzplätze im Grafikfeld gegen Wachstumsdaten geprüft");
            Hit("Pflanzplatz 1");yield return 0;
            Hit("Natur Spielregeln");yield return 0;
            Hit("Mit Folgen   ·   alles mittel");yield return 0;
            Must(V.Nature==HabitatSettings.Active&&ValleyStore.Decode(ValleyStore.Encode(V)).Nature==V.Nature,"Hofregeln speichern");
            Hit("Entspannt   ·   alles aus");yield return 0;
            Must(V.Nature==HabitatSettings.Relaxed,"Entspannter Garten");
            Hit("Zur Karte");yield return 0;
            KeyPress(Key.Escape);yield return 0;
            Must(Panel=="","Karte schließen");
            GD.Print("OK VEGETATION · F1, sechs Karten, Beetverlauf, Einzelpflanze, Regeln pro Hof, zurück");
            GD.Print("OK SCHAUGARTEN · über Menü gestartet, erster Tageswechsel, gespeichert, ursprünglicher Hof intakt");
            foreach(var step in WeatherChecks())yield return step;
            foreach(var step in GoldenLightChecks())yield return step;
        }
        GD.Print($"OK GRAFIK · {VisualSettings.Names.Length} Profile · {VisualSettings.Choices.Length} Einzelwerte · Datei und Rücknahme · Hof unverändert · 600er Fenster · JSON");
    }
}
