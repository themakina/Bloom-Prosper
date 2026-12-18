using Godot;  // ↳ Importiert Godot
using System.IO;  // ↳ Importiert System.IO
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// The same table drives the game, source audit and Windows asset check.
// A specialised context overrides the ordinary finish without changing
// mesh identity. Weather shaders blend the two cached sets continuously.
internal static partial class Haven  // ↳ Definiert die Klasse Haven
{  // ↳ Beginn von Haven
    internal sealed record Entry(string Type,string Medium,string Use,string Setting,string Id,string[] Maps)  // ↳ Definiert den Datensatz Entry
    {  // ↳ Beginn von Entry
        public string Channel(string role,bool high=false){  // ↳ Definiert Channel mit Rückgabetyp string
            var choices=Maps.Where(m=>m.StartsWith(role+"_",StringComparison.Ordinal)).ToArray();  // ↳ Initialisiert choices mit ein Array aus Maps.Where(m=>m.StartsWith(role+"_"…
            if(choices.Length==0)throw new InvalidDataException($"Karte fehlt {Id}/{role}");  // ↳ Lehnt die Eingabe mit InvalidDataException ab, falls choices.Length==0
            return $"res://Surfaces/{Id}_{(high?choices[^1]:choices[0])}.jpg";  // ↳ Liefert $"res://Surfaces/{Id}_{(high?choices[^1…
        }  // ↳ Ende von Channel
        public string Panorama=>$"res://Haven/Sky/{Id}_{Maps.Single()}.hdr";  // ↳ Panorama liefert $"res://Haven/Sky/{Id}_{Maps.Single()}…
    }  // ↳ Ende von Entry
    static readonly Dictionary<(string,string,string,string),Entry> rules=[];  // ↳ Initialisiert rules mit []
    static readonly Dictionary<string,Entry> entries=[];  // ↳ Initialisiert entries mit []
    static Haven(){  // ↳ Initialisiert eine Instanz von Haven
        using var stream=typeof(Haven).Assembly.GetManifestResourceStream("Tal.Haven")  // ↳ Initialisiert stream mit typeof(Haven)… oder ersatzweise throw new InvalidDat…
            ??throw new InvalidDataException("Materialkatalog fehlt");  // ↳ Ergänzt den Wert für stream
        using var reader=new StreamReader(stream);  // ↳ Initialisiert reader mit ein neues Objekt vom Typ StreamReader
        reader.ReadLine();  // ↳ Ruft reader.ReadLine auf
        while(reader.ReadLine() is {} line){  // ↳ Wiederholt den Block, solange reader.ReadLine() is {} line
            var c=line.Split('|');  // ↳ Initialisiert c mit line.Split('|')
            if(c.Length!=9||c[7]!="CC0-1.0"||c[8]!="https://polyhaven.com/a/"+c[4])  // ↳ Lehnt die Eingabe mit InvalidDataException ab, falls c.Length!=9||c[7]!="CC0-1.0"||c[8]!…
                throw new InvalidDataException("Ungültiger Materialeintrag "+line);  // ↳ Lehnt die Eingabe mit InvalidDataException ab
            var e=new Entry(c[0],c[1],c[2],c[3],c[4],c[5].Split(' '));  // ↳ Initialisiert e mit ein neues Objekt vom Typ Entry
            rules.Add((e.Type,e.Medium,e.Use,e.Setting),e);  // ↳ Ergänzt (e.Type,e.Medium,e.Use,e.Setting… in rules
            entries.Add(e.Id,e);  // ↳ Ergänzt e.Id in entries
        }  // ↳ Ende von while-Schleife
    }  // ↳ Ende von Haven
    internal static IEnumerable<Entry> Library=>entries.Values;  // ↳ Library liefert entries.Values
    internal static Entry ById(string id)=>entries[id];  // ↳ ById liefert entries[id]
    internal static Entry Select(string type,string medium,string use="*",string setting="*"){  // ↳ Definiert Select mit Rückgabetyp Entry
        if(rules.TryGetValue((type,medium,use,setting),out var found)  // ↳ Liefert found, falls rules.TryGetValue((type,medium,use…
            ||rules.TryGetValue((type,medium,use,"*"),out found)  // ↳ Ergänzt die Bedingung rules.TryGetValue((type,medium,use,setting…
            ||rules.TryGetValue((type,medium,"*",setting),out found)  // ↳ Ergänzt die Bedingung rules.TryGetValue((type,medium,use,setting…
            ||rules.TryGetValue((type,medium,"*","*"),out found))return found;  // ↳ Ergänzt die Bedingung rules.TryGetValue((type,medium,use,setting…
        throw new InvalidDataException($"Kein Material für {type} / {medium} / {use} / {setting}");  // ↳ Lehnt die Eingabe mit InvalidDataException ab
    }  // ↳ Ende von Select
    internal static string Id(string medium,string use="*",string setting="*")=>Select("Textur",medium,use,setting).Id;  // ↳ Id liefert Select("Textur",medium,use,setting).Id
    internal static SurfaceSet Get(string medium,string use="*",string setting="*")=>SurfaceSet.Load(Id(medium,use,setting));  // ↳ Get liefert SurfaceSet.Load(Id(medium,use,setting))

    // Base materials always exist before a world is drawn. Higher resolutions
    // are attached in pairs only after both requests are complete.
    sealed class DetailPair(Entry entry)  // ↳ Definiert die Klasse DetailPair
    {  // ↳ Beginn von DetailPair
        readonly MapFamily maps=new(entry.Channel("diff",true),entry.Channel("nor_gl",true));  // ↳ Initialisiert maps mit eine neue Instanz mit (entry.Channel("diff",true),entry.Channel…
        readonly List<(WeakReference<ShaderMaterial> Target,string Slot)> bindings=[];  // ↳ Initialisiert bindings mit []
        void Apply(ShaderMaterial target,string slot){  // ↳ Definiert die Aktion Apply
            var basic=SurfaceSet.Load(entry.Id);  // ↳ Initialisiert basic mit SurfaceSet.Load(entry.Id)
            target.SetShaderParameter(slot+"_colour",maps.Ready?maps[0]:basic.Colour);  // ↳ Ruft target.SetShaderParameter auf
            target.SetShaderParameter(slot+"_normal",maps.Ready?maps[1]:basic.Normal);  // ↳ Ruft target.SetShaderParameter auf
        }  // ↳ Ende von Apply
        public void Bind(ShaderMaterial target,string slot){  // ↳ Definiert die Aktion Bind
            SurfaceSet.Load(entry.Id).Bind(target,slot);  // ↳ Ruft Bind auf
            bindings.RemoveAll(b=>!b.Target.TryGetTarget(out var old)||!GodotObject.IsInstanceValid(old)||old==target&&b.Slot==slot);  // ↳ Ruft bindings.RemoveAll auf
            bindings.Add((new(target),slot));  // ↳ Ergänzt (new(target),slot) in bindings
            if(maps.Ready)Apply(target,slot);  // ↳ Ruft Apply auf, falls maps.Ready
        }  // ↳ Ende von Bind
        public void Quality(bool enabled){  // ↳ Definiert die Aktion Quality
            maps.Request(enabled);  // ↳ Ruft maps.Request mit enabled auf
            if(!enabled||maps.Ready)Refresh();  // ↳ Ruft Refresh auf, falls !enabled||maps.Ready
        }  // ↳ Ende von Quality
        void Refresh(){  // ↳ Definiert die Aktion Refresh
            for(int i=bindings.Count-1;i>=0;i--){  // ↳ Wiederholt den Schritt, solange i>=0
                var item=bindings[i];  // ↳ Initialisiert item mit bindings[i]
                if(item.Target.TryGetTarget(out var target)&&GodotObject.IsInstanceValid(target))Apply(target,item.Slot);  // ↳ Ruft Apply auf, falls item.Target.TryGetTarget(out var target…
                else bindings.RemoveAt(i);  // ↳ Führt den Alternativzweig aus
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Refresh
        public void Update(){if(maps.Poll()&&maps.Ready)Refresh();}  // ↳ Definiert die Aktion Update
        public bool Ready=>maps.Ready;  // ↳ Ready liefert maps.Ready
    }  // ↳ Ende von DetailPair
    // Each material which has both a low and high pair in the catalogue
    // shares one streaming request, including bindings added after a profile change.
    static readonly Dictionary<string,DetailPair> pairs=[];  // ↳ Initialisiert pairs mit []
    static bool fineMaps;  // ↳ Legt fineMaps vom Typ bool an
    static DetailPair? ResolvePair(string id){  // ↳ Definiert ResolvePair mit Rückgabetyp DetailPair?
        if(pairs.TryGetValue(id,out var pair))return pair;  // ↳ Liefert pair, falls pairs.TryGetValue(id,out var pair)
        var entry=ById(id);  // ↳ Initialisiert entry mit ById(id)
        if(!entry.Maps.Contains("diff_1k")||!entry.Maps.Contains("nor_gl_1k")||  // ↳ Liefert null, falls !entry.Maps.Contains("diff_1k")||!entry…
           !entry.Maps.Contains("diff_2k")||!entry.Maps.Contains("nor_gl_2k"))return null;  // ↳ Ergänzt die Bedingung !entry.Maps.Contains("diff_1k")||!entry…
        pair=new DetailPair(entry);  // ↳ Setzt pair auf ein neues Objekt vom Typ DetailPair
        pair.Quality(fineMaps);  // ↳ Ruft pair.Quality mit fineMaps auf
        pairs.Add(id,pair);  // ↳ Ergänzt id in pairs
        return pair;  // ↳ Liefert pair
    }  // ↳ Ende von ResolvePair
    internal static void Bind(string id,ShaderMaterial target,string slot){  // ↳ Definiert die Aktion Bind
        if(ResolvePair(id) is {} pair)pair.Bind(target,slot);  // ↳ Ruft pair.Bind auf, falls ResolvePair(id) is {} pair
        else SurfaceSet.Load(id).Bind(target,slot);  // ↳ Führt den Alternativzweig aus
    }  // ↳ Ende von Bind
    internal static void Road(ShaderMaterial target)=>Bind(Id("Stein","Kies"),target,"road");  // ↳ Road liefert Bind(Id("Stein","Kies"),target,"road")
    internal static void Ground(ShaderMaterial target)=>Bind(Id("Gras"),target,"sod");  // ↳ Ground liefert Bind(Id("Gras"),target,"sod")
    internal static void Bark(ShaderMaterial target)=>Bind(Id("Holz","Rinde"),target,"bark");  // ↳ Bark liefert Bind(Id("Holz","Rinde"),target,"bark")
    internal static bool Fine=>fineMaps&&pairs.Count>0&&pairs.Values.All(p=>p.Ready);  // ↳ Fine liefert fineMaps&&pairs.Count>0&&pairs.Values.All…
    internal static void Quality(int texture,int detail){  // ↳ Definiert die Aktion Quality
        var adapter=RenderingServer.GetVideoAdapterType();  // ↳ Initialisiert adapter mit RenderingServer.GetVideoAdapterType()
        bool shared=adapter==RenderingDevice.DeviceType.IntegratedGpu||adapter==RenderingDevice.DeviceType.Cpu;  // ↳ Initialisiert shared mit adapter==RenderingDevice.DeviceType…
        fineMaps=texture>=(shared?3:2)&&detail>0;  // ↳ Setzt fineMaps auf texture>=(shared?3:2)&&detail>0
        foreach(var pair in pairs.Values)pair.Quality(fineMaps);  // ↳ Verarbeitet jedes pair aus pairs.Values
    }  // ↳ Ende von Quality
    internal static void Poll(){foreach(var pair in pairs.Values)pair.Update();}  // ↳ Definiert die Aktion Poll
}  // ↳ Ende von Haven
