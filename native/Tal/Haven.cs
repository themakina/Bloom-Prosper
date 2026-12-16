using Godot;
using System.IO;
namespace Tal;

// The same table drives the game, source audit and Windows asset check.
// A specialised context overrides the ordinary finish without changing
// mesh identity. Weather shaders blend the two cached sets continuously.
internal static partial class Haven
{
    internal sealed record Entry(string Type,string Medium,string Use,string Setting,string Id,string[] Maps)
    {
        public string Channel(string role,bool high=false){
            var choices=Maps.Where(m=>m.StartsWith(role+"_",StringComparison.Ordinal)).ToArray();
            if(choices.Length==0)throw new InvalidDataException($"Karte fehlt {Id}/{role}");
            return $"res://Surfaces/{Id}_{(high?choices[^1]:choices[0])}.jpg";
        }
        public string Panorama=>$"res://Haven/Sky/{Id}_{Maps.Single()}.hdr";
    }
    static readonly Dictionary<(string,string,string,string),Entry> rules=[];
    static readonly Dictionary<string,Entry> entries=[];
    static Haven(){
        using var stream=typeof(Haven).Assembly.GetManifestResourceStream("Tal.Haven")
            ??throw new InvalidDataException("Materialkatalog fehlt");
        using var reader=new StreamReader(stream);
        reader.ReadLine();
        while(reader.ReadLine() is {} line){
            var c=line.Split('|');
            if(c.Length!=9||c[7]!="CC0-1.0"||c[8]!="https://polyhaven.com/a/"+c[4])
                throw new InvalidDataException("Ungültiger Materialeintrag "+line);
            var e=new Entry(c[0],c[1],c[2],c[3],c[4],c[5].Split(' '));
            rules.Add((e.Type,e.Medium,e.Use,e.Setting),e);
            entries.Add(e.Id,e);
        }
    }
    internal static IEnumerable<Entry> Library=>entries.Values;
    internal static Entry ById(string id)=>entries[id];
    internal static Entry Select(string type,string medium,string use="*",string setting="*"){
        if(rules.TryGetValue((type,medium,use,setting),out var found)
            ||rules.TryGetValue((type,medium,use,"*"),out found)
            ||rules.TryGetValue((type,medium,"*",setting),out found)
            ||rules.TryGetValue((type,medium,"*","*"),out found))return found;
        throw new InvalidDataException($"Kein Material für {type} / {medium} / {use} / {setting}");
    }
    internal static string Id(string medium,string use="*",string setting="*")=>Select("Textur",medium,use,setting).Id;
    internal static SurfaceSet Get(string medium,string use="*",string setting="*")=>SurfaceSet.Load(Id(medium,use,setting));

    // Base materials always exist before a world is drawn. Higher resolutions
    // are attached in pairs only after both requests are complete.
    sealed class DetailPair(Entry entry)
    {
        readonly MapFamily maps=new(entry.Channel("diff",true),entry.Channel("nor_gl",true));
        readonly List<(WeakReference<ShaderMaterial> Target,string Slot)> bindings=[];
        void Apply(ShaderMaterial target,string slot){
            var basic=SurfaceSet.Load(entry.Id);
            target.SetShaderParameter(slot+"_colour",maps.Ready?maps[0]:basic.Colour);
            target.SetShaderParameter(slot+"_normal",maps.Ready?maps[1]:basic.Normal);
        }
        public void Bind(ShaderMaterial target,string slot){
            SurfaceSet.Load(entry.Id).Bind(target,slot);
            bindings.RemoveAll(b=>!b.Target.TryGetTarget(out var old)||!GodotObject.IsInstanceValid(old)||old==target&&b.Slot==slot);
            bindings.Add((new(target),slot));
            if(maps.Ready)Apply(target,slot);
        }
        public void Quality(bool enabled){
            maps.Request(enabled);
            if(!enabled||maps.Ready)Refresh();
        }
        void Refresh(){
            for(int i=bindings.Count-1;i>=0;i--){
                var item=bindings[i];
                if(item.Target.TryGetTarget(out var target)&&GodotObject.IsInstanceValid(target))Apply(target,item.Slot);
                else bindings.RemoveAt(i);
            }
        }
        public void Update(){if(maps.Poll()&&maps.Ready)Refresh();}
        public bool Ready=>maps.Ready;
    }
    // Each material which has both a low and high pair in the catalogue
    // shares one streaming request, including bindings added after a profile change.
    static readonly Dictionary<string,DetailPair> pairs=[];
    static bool fineMaps;
    static DetailPair? ResolvePair(string id){
        if(pairs.TryGetValue(id,out var pair))return pair;
        var entry=ById(id);
        if(!entry.Maps.Contains("diff_1k")||!entry.Maps.Contains("nor_gl_1k")||
           !entry.Maps.Contains("diff_2k")||!entry.Maps.Contains("nor_gl_2k"))return null;
        pair=new DetailPair(entry);
        pair.Quality(fineMaps);
        pairs.Add(id,pair);
        return pair;
    }
    internal static void Bind(string id,ShaderMaterial target,string slot){
        if(ResolvePair(id) is {} pair)pair.Bind(target,slot);
        else SurfaceSet.Load(id).Bind(target,slot);
    }
    internal static void Road(ShaderMaterial target)=>Bind(Id("Stein","Kies"),target,"road");
    internal static void Ground(ShaderMaterial target)=>Bind(Id("Gras"),target,"sod");
    internal static void Bark(ShaderMaterial target)=>Bind(Id("Holz","Rinde"),target,"bark");
    internal static bool Fine=>fineMaps&&pairs.Count>0&&pairs.Values.All(p=>p.Ready);
    internal static void Quality(int texture,int detail){
        var adapter=RenderingServer.GetVideoAdapterType();
        bool shared=adapter==RenderingDevice.DeviceType.IntegratedGpu||adapter==RenderingDevice.DeviceType.Cpu;
        fineMaps=texture>=(shared?3:2)&&detail>0;
        foreach(var pair in pairs.Values)pair.Quality(fineMaps);
    }
    internal static void Poll(){foreach(var pair in pairs.Values)pair.Update();}
}
