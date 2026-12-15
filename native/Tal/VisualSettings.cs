using Godot;
namespace Tal;

// This is a device preference, independent of world state and save schema.
internal sealed class VisualSettings
{
    internal enum Key { Grass, Water, Shadows, Distance, Weather, Geometry, Samples, Scale, Fog, Clouds, Limit, Sync,
        View, Plants, Terrain, Textures, Reflections, Lighting, Particles, Occlusion, Grade, Glow, Focus, Motion }
    internal static readonly string[] Names = ["Niedrig","Mittel","Hoch","Ultra"];
    internal static readonly (string Caption, string[] Labels)[] Choices = [
        ("Wiesendichte", ["Licht","Natürlich","Dicht","Üppig"]),
        ("Wasser", ["Ruhig","Wellen","Regenringe","Feinwellen"]),
        ("Schattenkarte", ["1.024","2.048","4.096","8.192"]),
        ("Schattenweite", ["38 m","72 m","105 m","145 m"]),
        ("Niederschlag", ["Sparsam","Normal","Dicht","Sehr dicht"]),
        ("Modelldetails", ["Gering","Mittel","Hoch","Sehr hoch"]),
        ("Kantenglättung", ["Aus","2× MSAA","4× MSAA","8× MSAA"]),
        ("3D-Auflösung", ["70 %","85 %","100 %"]),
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
        ("Kameraschwenk", ["Scharf","Leicht verwischt"])
    ];
    static readonly int[][] Defaults = [
        [0,0,0,0,0,0,0,1,1,0,0,1, 0,0,0,0,0,0,0,0,0,0,0,0],
        [1,1,1,1,1,1,1,2,1,1,0,1, 1,1,1,1,1,1,1,1,1,0,0,0],
        [2,2,2,2,2,2,1,2,1,1,0,1, 2,2,2,2,2,2,2,2,1,1,0,0],
        [3,3,3,3,3,3,2,2,1,1,0,1, 3,3,3,3,3,3,3,3,1,1,0,0]
    ];
    internal static string Hint(Key key)=>key switch{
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
        viewport.Scaling3DScale=this[Key.Scale] switch {0=>.7f,1=>.85f,_=>1};
        viewport.MeshLodThreshold=this[Key.Geometry] switch {0=>2.4f,1=>1.35f,2=>.85f,_=>.5f};
        RenderingServer.DirectionalShadowAtlasSetSize(1024 << this[Key.Shadows], false);
        if(benchmark||DisplayServer.GetName()=="headless")return;
        Engine.MaxFps=this[Key.Limit] switch {1=>30,2=>60,3=>90,4=>120,5=>144,_=>0};
        DisplayServer.WindowSetVsyncMode(this[Key.Sync]==0?DisplayServer.VSyncMode.Disabled:DisplayServer.VSyncMode.Enabled);
    }
}
