using Godot;  // ↳ Importiert Godot
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// This is a device preference, independent of world state and save schema.
internal sealed class VisualSettings  // ↳ Definiert die Klasse VisualSettings
{  // ↳ Beginn von VisualSettings
    internal enum Key { Grass, Water, Shadows, Distance, Weather, Geometry, Samples, Scale, Fog, Clouds, Limit, Sync,  // ↳ Definiert die Aufzählung Key
        View, Plants, Terrain, Textures, Reflections, Lighting, Particles, Occlusion, Grade, Glow, Focus, Motion,  // ↳ Definiert den Auswahlwert View
        Anisotropy, Indirect, Atmosphere, ScreenAA, Upscale, Detail, Frame }  // ↳ Definiert den Auswahlwert Anisotropy; Frame ist der Laubrahmen (BP-101.10)
    // Profile numbers 0–3 are part of existing local configurations.
    internal static readonly string[] Names = ["Niedrig","Mittel","Hoch","Ultra","Sehr hoch","Ultra+"];  // ↳ Initialisiert Names mit ["Niedrig","Mittel","Hoch","Ultra","Sehr…
    internal static readonly int[] DisplayOrder = [0,1,2,4,3,5];  // ↳ Initialisiert DisplayOrder mit [0,1,2,4,3,5]
    internal bool ScaledGl=>this[Key.Scale]!=2&&RenderingServer.GetCurrentRenderingMethod()=="gl_compatibility";  // ↳ ScaledGl liefert this[Key.Scale]!=2&&RenderingServer…
    internal static bool Forward=>RenderingServer.GetCurrentRenderingMethod()=="forward_plus";  // ↳ Forward liefert RenderingServer.GetCurrentRenderingMethod(…
    internal static readonly (string Caption, string[] Labels)[] Choices = [  // ↳ Initialisiert Choices mit [ ("Wiesendichte", ["Licht","Natürlich"…
        ("Wiesendichte", ["Licht","Natürlich","Dicht","Üppig"]),  // ↳ Ergänzt das Feld Choices
        ("Wasser", ["Ruhig","Wellen","Regenringe","Feinwellen"]),  // ↳ Ergänzt das Feld Choices
        ("Schattenkarte", ["1.024","2.048","4.096","8.192"]),  // ↳ Ergänzt das Feld Choices
        ("Schattenweite", ["38 m","72 m","105 m","145 m"]),  // ↳ Ergänzt das Feld Choices
        ("Niederschlag", ["Sparsam","Normal","Dicht","Sehr dicht"]),  // ↳ Ergänzt das Feld Choices
        ("Modelldetails", ["Gering","Mittel","Hoch","Sehr hoch"]),  // ↳ Ergänzt das Feld Choices
        ("Kantenglättung", ["Aus","2× MSAA","4× MSAA","8× MSAA"]),  // ↳ Ergänzt das Feld Choices
        ("3D-Auflösung", ["70 %","85 %","100 %","120 %"]),  // ↳ Ergänzt das Feld Choices
        ("Luftperspektive", ["Aus","An"]),  // ↳ Ergänzt das Feld Choices
        ("Wolkenband", ["Aus","An"]),  // ↳ Ergänzt das Feld Choices
        ("Bildlimit", ["Offen","30 FPS","60 FPS","90 FPS","120 FPS","144 FPS"]),  // ↳ Ergänzt das Feld Choices
        ("VSync", ["Aus","An"]),  // ↳ Ergänzt das Feld Choices
        ("Sichtweite", ["210 m","360 m","465 m","550 m"]),  // ↳ Ergänzt das Feld Choices
        ("Pflanzendetails", ["Sparsam","Normal","Fein","Sehr fein"]),  // ↳ Ergänzt das Feld Choices
        ("Geländedetails", ["Einfach","Bodenrelief","Ufer & Boden","Feinrelief"]),  // ↳ Ergänzt das Feld Choices
        ("Texturen", ["Sparsam","Normal","Scharf","Sehr scharf"]),  // ↳ Ergänzt das Feld Choices
        ("Spiegelungen", ["Aus","Himmel","Himmel & Ufer","Fein"]),  // ↳ Ergänzt das Feld Choices
        ("Lichtqualität", ["Niedrig","Mittel","Hoch","Ultra"]),  // ↳ Ergänzt das Feld Choices
        ("Umgebung", ["Keine Partikel","Wenige","Natürlich","Dicht"]),  // ↳ Ergänzt das Feld Choices
        ("Kontaktschatten", ["Aus","6 Proben","10 Proben","16 Proben"]),  // ↳ Ergänzt das Feld Choices
        ("Farbkorrektur", ["Neutral","Natürlich","Kräftig"]),  // ↳ Ergänzt das Feld Choices
        ("Leuchtschein", ["Aus","Dezent","Stärker"]),  // ↳ Ergänzt das Feld Choices
        ("Tiefenschärfe", ["Aus","Nur mit F10"]),  // ↳ Ergänzt das Feld Choices
        ("Kameraschwenk", ["Scharf","Leicht verwischt"]),  // ↳ Ergänzt das Feld Choices
        ("Anisotropie", ["Aus","2×","4×","8×","16×"]),  // ↳ Ergänzt das Feld Choices
        ("Indirektes Licht", ["Himmel","Raumlicht","Fein","Weiträumig"]),  // ↳ Ergänzt das Feld Choices
        ("Licht im Nebel", ["Aus","Sanft","Dicht"]),  // ↳ Ergänzt das Feld Choices
        ("Bildglättung", ["Aus","FXAA","SMAA","TAA"]),  // ↳ Ergänzt das Feld Choices
        ("Hochskalierung", ["Bilinear","FSR","FSR 2"]),  // ↳ Ergänzt das Feld Choices
        ("Oberflächendetail", ["Einfach","Normal","Fein","Sehr fein"]),  // ↳ Ergänzt das Feld Choices
        ("Laubrahmen", ["Aus","An"])  // ↳ Zweige eines Apfelbaums an den oberen Bildecken (BP-101.10)
    ];  // ↳ Ergänzt das Feld Choices
    static readonly int[][] Defaults = [  // ↳ Initialisiert Defaults mit [ [0,0,0,0,0,0,0,1,1,0,0,1, 0,0,0,0,0,0,0…
        [0,0,0,0,0,0,0,1,1,0,0,1, 0,0,0,0,0,0,0,0,0,0,0,0, 1,0,0,0,0,0,0],  // ↳ Niedrig ohne Laubrahmen
        [1,1,1,1,1,1,1,2,1,1,0,1, 1,1,1,1,1,1,1,1,1,0,0,0, 2,0,0,0,0,1,1],  // ↳ Mittel und alle höheren Profile mit Laubrahmen
        [2,2,2,2,2,2,1,2,1,1,0,1, 2,2,2,2,2,2,2,2,1,1,0,0, 3,1,0,1,1,2,1],  // ↳ Ergänzt das Feld Defaults
        [3,3,3,3,3,3,2,2,1,1,0,1, 3,3,3,3,3,3,3,3,1,1,0,0, 4,3,2,2,2,3,1],  // ↳ Ergänzt das Feld Defaults
        [2,3,2,2,3,3,2,2,1,1,0,1, 2,3,3,2,2,3,3,2,1,1,0,0, 4,2,1,2,2,3,1],  // ↳ Ergänzt das Feld Defaults
        // Native GL depth is required for contact shadows and canopy rays.
        [3,3,3,3,3,3,2,RenderingServer.GetCurrentRenderingMethod()=="gl_compatibility"?2:3,1,1,0,1, 3,3,3,3,3,3,3,3,1,1,0,0, 4,3,2,2,2,3,1]  // ↳ Ergänzt das Feld Defaults
    ];  // ↳ Ergänzt das Feld Defaults
    internal static string Hint(Key key)=>key switch{  // ↳ Hint liefert den passenden Fall für key
        Key.Scale=>"In Compatibility benötigen Tiefenschärfe, zusätzliche Kontaktschatten und lokale Lichtstrahlen 100 %.",  // ↳ Für Key.Scale gilt "In Compatibility benötigen Tiefenschärfe,…
        Key.View=>"Ab welcher Entfernung die Kamera nichts mehr zeichnet. Eine kurze Sichtweite spart Rechenzeit.",  // ↳ Für Key.View gilt "Ab welcher Entfernung die Kamera nichts…
        Key.Occlusion=>"Dunklere Übergänge an Kontaktstellen. Mehr Tiefenproben glätten den Schatten und kosten Bildzeit.",  // ↳ Für Key.Occlusion gilt "Dunklere Übergänge an Kontaktstellen.…
        Key.Focus=>"Bei F10 bleibt der Zielpunkt scharf. Der Hintergrund wird mit dem Abstand weicher.",  // ↳ Für Key.Focus gilt "Bei F10 bleibt der Zielpunkt scharf. Der…
        Key.Motion=>"Nur beim Drehen der Kamera. Bei stockender Darstellung oder Unwohlsein auf Scharf lassen.",  // ↳ Für Key.Motion gilt "Nur beim Drehen der Kamera. Bei…
        Key.Textures=>"Feine Strukturen von Erde, Rinde und Gebäuden. Bei Flimmern eine weichere Stufe wählen.",  // ↳ Für Key.Textures gilt "Feine Strukturen von Erde, Rinde und…
        Key.Reflections=>"Himmel und angenäherte Uferformen im Wasser. Der Fischbestand bleibt gleich.",  // ↳ Für Key.Reflections gilt "Himmel und angenäherte Uferformen im…
        Key.Plants=>"Wie nah du sein musst, um Einzelblätter und feine Verzweigungen zu sehen. Der Ertrag bleibt gleich.",  // ↳ Für Key.Plants gilt "Wie nah du sein musst, um Einzelblätter…
        Key.Lighting=>"Übergänge der Sonnenschatten und Nachtbeleuchtung. Die Farm verbraucht dadurch keinen zusätzlichen Strom.",  // ↳ Für Key.Lighting gilt "Übergänge der Sonnenschatten und…
        Key.Glow=>"Sanftes Streulicht an sehr hellen Rändern. Bei schlechter Lesbarkeit ausschalten.",  // ↳ Für Key.Glow gilt "Sanftes Streulicht an sehr hellen Rändern…
        Key.Particles=>"Dekorative Blätter, Staub und Insekten. Ohne Einfluss auf Ernte und Bestäubung.",  // ↳ Erklärt die sichtbaren Umgebungsdetails und die unabhängige Bestäubung.
        Key.Grade=>"Kontraste und Farbtöne der Spielwelt. Die Schrift und die Menüs behalten ihre Farben.",  // ↳ Für Key.Grade gilt "Kontraste und Farbtöne der Spielwelt. Die…
        Key.Terrain=>"Relief von Wiesen und nassen Flächen. Ändert weder die Höhe noch die Bebaubarkeit.",  // ↳ Für Key.Terrain gilt "Relief von Wiesen und nassen Flächen.…
        Key.Anisotropy=>"Erhält die Schärfe schräg betrachteter Oberflächen auf Wegen, Dächern und Beeten.",  // ↳ Für Key.Anisotropy gilt "Erhält die Schärfe schräg betrachteter…
        Key.Indirect=>"Forward+ ergänzt das Himmelslicht durch Reflexe benachbarter Flächen im Bild.",  // ↳ Für Key.Indirect gilt "Forward+ ergänzt das Himmelslicht durch…
        Key.Atmosphere=>"Räumliches Streulicht im Nebel benötigt Forward+ und die eingeschaltete Luftperspektive.",  // ↳ Für Key.Atmosphere gilt "Räumliches Streulicht im Nebel benötigt…
        Key.ScreenAA=>"Zusätzliche Glättung in Forward+. FSR 2 übernimmt bei reduzierter Auflösung die zeitliche Glättung.",  // ↳ Für Key.ScreenAA gilt "Zusätzliche Glättung in Forward+. FSR 2…
        Key.Upscale=>"FSR und FSR 2 greifen in Forward+ bei weniger als 100 % 3D-Auflösung.",  // ↳ Für Key.Upscale gilt "FSR und FSR 2 greifen in Forward+ bei…
        Key.Detail=>"Feine Blattstrukturen, Feuchtigkeitsränder und Höhenversatz auf Beeten und Bauteilen.",  // ↳ Für Key.Detail gilt "Feine Blattstrukturen,…
        Key.Frame=>"Zweige eines Apfelbaums rahmen die oberen Bildecken. Beim Heranzoomen, von oben und aus großer Höhe ziehen sie sich zurück.",  // ↳ Erklärt den Laubrahmen und wann er das Bild freigibt.
        _=>Choices[(int)key].Caption+" ändern. Die Auswahl wird sofort angewendet."  // ↳ Für _ gilt Choices[(int)key].Caption+" ändern. Die…
    };  // ↳ Ende von Hint

    internal int Profile { get; private set; } = 1;  // ↳ Definiert die Eigenschaft Profile vom Typ int
    readonly int[] values = (int[])Defaults[1].Clone();  // ↳ Initialisiert values mit (int[])Defaults[1].Clone()
    internal int this[Key key] => values[(int)key];  // ↳ Setzt VisualSettings fort
    internal int[] Copy() => (int[])values.Clone();  // ↳ Copy liefert (int[])values.Clone()
    internal string Title => Names[Profile]+(values.SequenceEqual(Defaults[Profile])?"":" · individuell angepasst");  // ↳ Title liefert Names[Profile]+(values.SequenceEqual…

    internal void Preset(int level)  // ↳ Definiert die Aktion Preset
    {  // ↳ Beginn von Preset
        if ((uint)level >= Names.Length) throw new ArgumentOutOfRangeException(nameof(level));  // ↳ Lehnt die Eingabe mit ArgumentOutOfRangeException ab, falls (uint)level >= Names.Length
        Profile=level;  // ↳ Setzt Profile auf level
        Defaults[level].CopyTo(values,0);  // ↳ Ruft Defaults[level].CopyTo auf
    }  // ↳ Ende von Preset
    internal void Select(int index,int choice)  // ↳ Definiert die Aktion Select
    {  // ↳ Beginn von Select
        if((uint)index>=values.Length || (uint)choice>=Choices[index].Labels.Length)  // ↳ Lehnt die Eingabe mit ArgumentOutOfRangeException ab, falls (uint)index>=values.Length || (uint…
            throw new ArgumentOutOfRangeException(nameof(choice));  // ↳ Lehnt die Eingabe mit ArgumentOutOfRangeException ab
        values[index]=choice;  // ↳ Setzt values[index] auf choice
    }  // ↳ Ende von Select
    internal void Reset(int index) => Select(index,Defaults[Profile][index]);  // ↳ Reset liefert Select(index,Defaults[Profile][index])
    internal bool Changed(int index) => values[index]!=Defaults[Profile][index];  // ↳ Changed liefert values[index]!=Defaults[Profile][index]
    internal void Load(string path)  // ↳ Definiert die Aktion Load
    {  // ↳ Beginn von Load
        using var config=new ConfigFile();  // ↳ Initialisiert config mit ein neues Objekt vom Typ ConfigFile
        if(config.Load(path)!=Error.Ok)return;  // ↳ Beendet den Aufruf, falls config.Load(path)!=Error.Ok
        int Read(string key,int fallback,int count)  // ↳ Definiert die lokale Funktion Read
        {  // ↳ Beginn von Read
            var entry=config.GetValue("Anzeige",key,fallback);  // ↳ Initialisiert entry mit config.GetValue("Anzeige",key,fallback)
            if(entry.VariantType!=Variant.Type.Int)return fallback;  // ↳ Liefert fallback, falls entry.VariantType!=Variant.Type.Int
            long number=entry.AsInt64();  // ↳ Initialisiert number mit entry.AsInt64()
            return number>=0 && number<count?(int)number:fallback;  // ↳ Liefert je nach number>=0 && number<count entweder (int)number oder fallback
        }  // ↳ Ende von Read
        Preset(Read("Profil",1,Names.Length));  // ↳ Ruft Preset auf
        for(int i=0;i<values.Length;i++)  // ↳ Wiederholt den Schritt, solange i<values.Length
            values[i]=Read(((Key)i).ToString(),values[i],Choices[i].Labels.Length);  // ↳ Setzt values[i] auf Read(((Key)i).ToString(),values[i],Choices…
    }  // ↳ Ende von Load
    internal bool Save(string path)  // ↳ Definiert Save mit Rückgabetyp bool
    {  // ↳ Beginn von Save
        using var config=new ConfigFile();  // ↳ Initialisiert config mit ein neues Objekt vom Typ ConfigFile
        config.SetValue("Anzeige","Profil",Profile);  // ↳ Ruft config.SetValue auf
        for(int i=0;i<values.Length;i++)config.SetValue("Anzeige",((Key)i).ToString(),values[i]);  // ↳ Wiederholt den Schritt, solange i<values.Length
        return config.Save(path)==Error.Ok;  // ↳ Liefert config.Save(path)==Error.Ok
    }  // ↳ Ende von Save

    internal void Apply(Viewport viewport,bool benchmark)  // ↳ Definiert die Aktion Apply
    {  // ↳ Beginn von Apply
        viewport.Msaa3D=(Viewport.Msaa)this[Key.Samples];  // ↳ Setzt viewport.Msaa3D auf (Viewport.Msaa)this[Key.Samples]
        viewport.AnisotropicFilteringLevel=(Viewport.AnisotropicFiltering)this[Key.Anisotropy];  // ↳ Setzt viewport.AnisotropicFilteringL… auf (Viewport.AnisotropicFiltering)this[Key…
        bool forward=Forward;  // ↳ Initialisiert forward mit Forward
        int upscale=forward&&this[Key.Scale]<2?this[Key.Upscale]:0;  // ↳ Initialisiert upscale mit je nach forward&&this[Key.Scale… entweder this[Key.Upscale] oder 0
        int aa=forward&&upscale!=2?this[Key.ScreenAA]:0;  // ↳ Initialisiert aa mit je nach forward&&upscale!=2 entweder this[Key.ScreenAA… oder 0
        viewport.UseTaa=aa==3;  // ↳ Setzt viewport.UseTaa auf aa==3
        viewport.ScreenSpaceAA=aa is 1 or 2?(Viewport.ScreenSpaceAAEnum)aa:Viewport.ScreenSpaceAAEnum.Disabled;  // ↳ Setzt viewport.ScreenSpaceAA auf je nach aa is 1 or 2 entweder (Viewport… oder Viewport…
        viewport.Scaling3DMode=upscale switch{  // ↳ Setzt viewport.Scaling3DMode auf den passenden Fall für upscale
            2=>Viewport.Scaling3DModeEnum.Fsr2,1=>Viewport.Scaling3DModeEnum.Fsr,  // ↳ Für 2 gilt Viewport.Scaling3DModeEnum.Fsr2
            _=>Viewport.Scaling3DModeEnum.Bilinear};  // ↳ Für _ gilt Viewport.Scaling3DModeEnum.Bilinear
        viewport.Scaling3DScale=this[Key.Scale] switch {0=>.7f,1=>.85f,3=>1.2f,_=>1};  // ↳ Setzt viewport.Scaling3DScale auf den passenden Fall für this[Key.Scale]
        viewport.MeshLodThreshold=this[Key.Geometry] switch {0=>2.4f,1=>1.35f,2=>.85f,_=>.5f};  // ↳ Setzt viewport.MeshLodThreshold auf den passenden Fall für this[Key.Geometry]
        RenderingServer.DirectionalShadowAtlasSetSize(1024 << this[Key.Shadows], false);  // ↳ Ruft RenderingServer.DirectionalShadowAtlasSetSize auf
        if(benchmark||DisplayServer.GetName()=="headless")return;  // ↳ Beendet den Aufruf, falls benchmark||DisplayServer.GetName()=…
        Engine.MaxFps=this[Key.Limit] switch {1=>30,2=>60,3=>90,4=>120,5=>144,_=>0};  // ↳ Setzt Engine.MaxFps auf den passenden Fall für this[Key.Limit]
        DisplayServer.WindowSetVsyncMode(this[Key.Sync]==0?DisplayServer.VSyncMode.Disabled:DisplayServer.VSyncMode.Enabled);  // ↳ Ruft DisplayServer.WindowSetVsyncMode auf
    }  // ↳ Ende von Apply
}  // ↳ Ende von VisualSettings
