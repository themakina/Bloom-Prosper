using Godot;
namespace Tal;

// This is a device preference, independent of world state and save schema.
internal sealed class VisualSettings
{
    internal enum Key { Grass, Water, Shadows, Distance, Weather, Geometry, Samples, Scale, Fog, Clouds, Limit, Sync,
        View, Plants, Terrain, Textures, Reflections, Lighting, Particles, Occlusion, Grade, Glow, Focus, Motion,
        Anisotropy, Indirect, Atmosphere, ScreenAA, Upscale, Detail }
    // Profile numbers 0–3 are part of existing local configurations.
    internal static readonly string[] Names = ["Niedrig","Mittel","Hoch","Ultra","Sehr hoch","Ultra+"];
    internal static readonly int[] DisplayOrder = [0,1,2,4,3,5];
    internal bool ScaledGl=>this[Key.Scale]!=2&&RenderingServer.GetCurrentRenderingMethod()=="gl_compatibility";
    internal static bool Forward=>RenderingServer.GetCurrentRenderingMethod()=="forward_plus";
    internal static readonly (string Caption, string[] Labels)[] Choices = [
        ("Wiesendichte", ["Licht","Natürlich","Dicht","Üppig"]),
        ("Wasser", ["Ruhig","Wellen","Regenringe","Feinwellen"]),
        ("Schattenkarte", ["1.024","2.048","4.096","8.192"]),
        ("Schattenweite", ["38 m","72 m","105 m","145 m"]),
        ("Niederschlag", ["Sparsam","Normal","Dicht","Sehr dicht"]),
        ("Modelldetails", ["Gering","Mittel","Hoch","Sehr hoch"]),
        ("Kantenglättung", ["Aus","2× MSAA","4× MSAA","8× MSAA"]),
        ("3D-Auflösung", ["70 %","85 %","100 %","120 %"]),
        ("Luftperspektive", ["Aus","An"]),
        ("Wolkenband", ["Aus","An"]),
        ("Bildlimit", ["Offen","30 FPS","60 FPS","90 FPS","120 FPS","144 FPS"]),
        ("VSync", ["Aus","An"]),
        ("Sichtweite", ["210 m","360 m","465 m","550 m"]),
        ("Pflanzendetails", ["Sparsam","Normal","Fein","Sehr fein"]),
        ("Geländedetails", ["Einfach","Bodenrelief","Ufer & Boden","Feinrelief"]),
        ("Texturen", ["Sparsam","Normal","Scharf","Sehr scharf"]),
        ("Spiegelungen", ["Aus","Himmel","Himmel & Ufer","Fein"]),
        ("Lichtqualität", ["Niedrig","Mittel","Hoch","Ultra"]),
        ("Umgebung", ["Keine Partikel","Wenige","Natürlich","Dicht"]),
        ("Kontaktschatten", ["Aus","6 Proben","10 Proben","16 Proben"]),
        ("Farbkorrektur", ["Neutral","Natürlich","Kräftig"]),
        ("Leuchtschein", ["Aus","Dezent","Stärker"]),
        ("Tiefenschärfe", ["Aus","Nur mit F10"]),
        ("Kameraschwenk", ["Scharf","Leicht verwischt"]),
        ("Anisotropie", ["Aus","2×","4×","8×","16×"]),
        ("Indirektes Licht", ["Himmel","Raumlicht","Fein","Weiträumig"]),
        ("Licht im Nebel", ["Aus","Sanft","Dicht"]),
        ("Bildglättung", ["Aus","FXAA","SMAA","TAA"]),
        ("Hochskalierung", ["Bilinear","FSR","FSR 2"]),
        ("Oberflächendetail", ["Einfach","Normal","Fein","Sehr fein"])
    ];
    static readonly int[][] Defaults = [
        [0,0,0,0,0,0,0,1,1,0,0,1, 0,0,0,0,0,0,0,0,0,0,0,0, 1,0,0,0,0,0],
        [1,1,1,1,1,1,1,2,1,1,0,1, 1,1,1,1,1,1,1,1,1,0,0,0, 2,0,0,0,0,1],
        [2,2,2,2,2,2,1,2,1,1,0,1, 2,2,2,2,2,2,2,2,1,1,0,0, 3,1,0,1,1,2],
        [3,3,3,3,3,3,2,2,1,1,0,1, 3,3,3,3,3,3,3,3,1,1,0,0, 4,3,2,2,2,3],
        [2,3,2,2,3,3,2,2,1,1,0,1, 2,3,3,2,2,3,3,2,1,1,0,0, 4,2,1,2,2,3],
        // Native GL depth is required for contact shadows and canopy rays.
        [3,3,3,3,3,3,2,RenderingServer.GetCurrentRenderingMethod()=="gl_compatibility"?2:3,1,1,0,1, 3,3,3,3,3,3,3,3,1,1,0,0, 4,3,2,2,2,3]
    ];
    internal static string Hint(Key key)=>key switch{
        Key.Scale=>"In Compatibility benötigen Tiefenschärfe, zusätzliche Kontaktschatten und lokale Lichtstrahlen 100 %.",
        Key.View=>"Ab welcher Entfernung die Kamera nichts mehr zeichnet. Eine kurze Sichtweite spart Rechenzeit.",
        Key.Occlusion=>"Dunklere Übergänge an Kontaktstellen. Mehr Tiefenproben glätten den Schatten und kosten Bildzeit.",
        Key.Focus=>"Bei F10 bleibt der Zielpunkt scharf. Der Hintergrund wird mit dem Abstand weicher.",
        Key.Motion=>"Nur beim Drehen der Kamera. Bei stockender Darstellung oder Unwohlsein auf Scharf lassen.",
        Key.Textures=>"Feine Strukturen von Erde, Rinde und Gebäuden. Bei Flimmern eine weichere Stufe wählen.",
        Key.Reflections=>"Himmel und angenäherte Uferformen im Wasser. Der Fischbestand bleibt gleich.",
        Key.Plants=>"Wie nah du sein musst, um Einzelblätter und feine Verzweigungen zu sehen. Der Ertrag bleibt gleich.",
        Key.Lighting=>"Übergänge der Sonnenschatten und Nachtbeleuchtung. Die Farm verbraucht dadurch keinen zusätzlichen Strom.",
        Key.Glow=>"Sanftes Streulicht an sehr hellen Rändern. Bei schlechter Lesbarkeit ausschalten.",
        Key.Particles=>"Dekorative Blätter, Blütenstaub und Insekten. Ohne Einfluss auf Ernte und Bestäubung.",
        Key.Grade=>"Kontraste und Farbtöne der Spielwelt. Die Schrift und die Menüs behalten ihre Farben.",
        Key.Terrain=>"Relief von Wiesen und nassen Flächen. Ändert weder die Höhe noch die Bebaubarkeit.",
        Key.Anisotropy=>"Erhält die Schärfe schräg betrachteter Oberflächen auf Wegen, Dächern und Beeten.",
        Key.Indirect=>"Forward+ ergänzt das Himmelslicht durch Reflexe benachbarter Flächen im Bild.",
        Key.Atmosphere=>"Räumliches Streulicht im Nebel benötigt Forward+ und die eingeschaltete Luftperspektive.",
        Key.ScreenAA=>"Zusätzliche Glättung in Forward+. FSR 2 übernimmt bei reduzierter Auflösung die zeitliche Glättung.",
        Key.Upscale=>"FSR und FSR 2 greifen in Forward+ bei weniger als 100 % 3D-Auflösung.",
        Key.Detail=>"Feine Blattstrukturen, Feuchtigkeitsränder und Höhenversatz auf Beeten und Bauteilen.",
        _=>Choices[(int)key].Caption+" ändern. Die Auswahl wird sofort angewendet."
    };

    internal int Profile { get; private set; } = 1;
    readonly int[] values = (int[])Defaults[1].Clone();
    internal int this[Key key] => values[(int)key];
    internal int[] Copy() => (int[])values.Clone();
    internal string Title => Names[Profile]+(values.SequenceEqual(Defaults[Profile])?"":" · individuell angepasst");

    internal void Preset(int level)
    {
        if ((uint)level >= Names.Length) throw new ArgumentOutOfRangeException(nameof(level));
        Profile=level;
        Defaults[level].CopyTo(values,0);
    }
    internal void Select(int index,int choice)
    {
        if((uint)index>=values.Length || (uint)choice>=Choices[index].Labels.Length)
            throw new ArgumentOutOfRangeException(nameof(choice));
        values[index]=choice;
    }
    internal void Reset(int index) => Select(index,Defaults[Profile][index]);
    internal bool Changed(int index) => values[index]!=Defaults[Profile][index];
    internal void Load(string path)
    {
        using var config=new ConfigFile();
        if(config.Load(path)!=Error.Ok)return;
        int Read(string key,int fallback,int count)
        {
            var entry=config.GetValue("Anzeige",key,fallback);
            if(entry.VariantType!=Variant.Type.Int)return fallback;
            long number=entry.AsInt64();
            return number>=0 && number<count?(int)number:fallback;
        }
        Preset(Read("Profil",1,Names.Length));
        for(int i=0;i<values.Length;i++)
            values[i]=Read(((Key)i).ToString(),values[i],Choices[i].Labels.Length);
    }
    internal bool Save(string path)
    {
        using var config=new ConfigFile();
        config.SetValue("Anzeige","Profil",Profile);
        for(int i=0;i<values.Length;i++)config.SetValue("Anzeige",((Key)i).ToString(),values[i]);
        return config.Save(path)==Error.Ok;
    }

    internal void Apply(Viewport viewport,bool benchmark)
    {
        viewport.Msaa3D=(Viewport.Msaa)this[Key.Samples];
        viewport.AnisotropicFilteringLevel=(Viewport.AnisotropicFiltering)this[Key.Anisotropy];
        bool forward=Forward;
        int upscale=forward&&this[Key.Scale]<2?this[Key.Upscale]:0;
        int aa=forward&&upscale!=2?this[Key.ScreenAA]:0;
        viewport.UseTaa=aa==3;
        viewport.ScreenSpaceAA=aa is 1 or 2?(Viewport.ScreenSpaceAAEnum)aa:Viewport.ScreenSpaceAAEnum.Disabled;
        viewport.Scaling3DMode=upscale switch{
            2=>Viewport.Scaling3DModeEnum.Fsr2,1=>Viewport.Scaling3DModeEnum.Fsr,
            _=>Viewport.Scaling3DModeEnum.Bilinear};
        viewport.Scaling3DScale=this[Key.Scale] switch {0=>.7f,1=>.85f,3=>1.2f,_=>1};
        viewport.MeshLodThreshold=this[Key.Geometry] switch {0=>2.4f,1=>1.35f,2=>.85f,_=>.5f};
        RenderingServer.DirectionalShadowAtlasSetSize(1024 << this[Key.Shadows], false);
        if(benchmark||DisplayServer.GetName()=="headless")return;
        Engine.MaxFps=this[Key.Limit] switch {1=>30,2=>60,3=>90,4=>120,5=>144,_=>0};
        DisplayServer.WindowSetVsyncMode(this[Key.Sync]==0?DisplayServer.VSyncMode.Disabled:DisplayServer.VSyncMode.Enabled);
    }
}
