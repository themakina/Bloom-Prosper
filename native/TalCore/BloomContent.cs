using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using Bloom;

namespace Tal;

public sealed record ImplementSpec(string Action,int Percent,decimal Price,int Grams,int Millilitres);
public sealed record OrchardSpec(decimal Price,int First,int Interval,int Season,int Alone,int Bonus,int Keep,
    bool Donor,int Group,string Color,double Crown,string Fruit="apple");
public sealed record CoolingSpec(decimal Price,int Slots,decimal Solar,decimal Tariff,decimal Idle,decimal Load,decimal Peak);
public sealed record ContainerSpec(int Ml,decimal Price,bool Bottle);
public sealed record CookingSpec(int Count,int Nights,decimal Cost,decimal Price,int Keep,string Color,string Preferred);
public sealed record MachineSpec(int Year,int Kw,string Drive,int Capacity,double Rate,int Interval,decimal Price,string Hitch,double Width);
public sealed record AttachmentSpec(string Hitch,double Width,int Kw,decimal Price);
public sealed record ContentCard(string Id,string Name,string Section,string[] Links,string Source,string Description,
    OrchardSpec? Orchard=null,ContainerSpec? Container=null,CookingSpec? Cooking=null,
    MachineSpec? Machine=null,AttachmentSpec? Attachment=null,CoolingSpec? Cooling=null,CompostSpec? Recycling=null)
{
    public ImplementSpec? Implement {get;init;}
    public BuildingPack? Component {get;init;}
    public string Category {get;internal set;}="";
    public string Visual {get;internal set;}="";
    public string[] Dependencies {get;internal set;}=[];
    public string[] Status {get;internal set;}=[];
    public string Licence {get;internal set;}="Bloom & Prosper · eigene Spieltexte und Parameter. Quellen als Nachweis, keine fremden Medien.";
    public string Evidence {get;internal set;}="";
    public bool Playable=>Status.Contains("Spielerisch nutzbar");
    internal string Search="";
    [JsonIgnore] public string Pack=>Links.Single(x=>x.StartsWith("pack.",StringComparison.Ordinal));
    public string Key=>Id[(Id.IndexOf('.')+1)..];
}
public sealed record ContentGroup(int Schema,string Id,string Name,int Minimum,int Maximum,string Topic,List<ContentCard> Entries);
public sealed record MotorEstimate(string[] Implements,double Runtime,decimal Hourly);
public sealed class BloomContent
{
    // Test hosts can open a complete candidate separately. The client always reads embedded data.
    static readonly JsonSerializerOptions Input=new(Data.Json){UnmappedMemberHandling=JsonUnmappedMemberHandling.Disallow,PropertyNameCaseInsensitive=false};
    public static readonly string[] Stages=["Vorgesehen","Katalogisiert","Fachlich überprüft","Datenstruktur vollständig",
        "Simulationslogik integriert","Grafisch umgesetzt","Spielerisch nutzbar","Getestet","Ausbalanciert","Freigegeben"];
    public readonly Dictionary<string,ContentGroup> Groups=[];
    public readonly Dictionary<string,ContentCard> Cards=[],Varieties=[],Packaging=[],Recipes=[];
    public readonly Dictionary<string,string> Sources=[];
    internal BuildBook Construction {get;private set;}=null!;
    readonly Dictionary<string,List<string>> related=[];
    ContentCard[] index=[];
    internal static string? Candidate;
    static void Check(bool success,string what){
        if(!success)throw new InvalidDataException("Bloom Content · "+what);
    }
    static string Normal(string text)=>text.ToLowerInvariant().Replace("ß","ss").Replace("ä","ae").Replace("ü","ue").Replace("ö","oe");
    static readonly Regex Forbidden=ContentRules();
    static Regex ContentRules(){
        using var rules=new StreamReader(typeof(BloomContent).Assembly.GetManifestResourceStream("Policy.Blocked")!);
        return new Regex(rules.ReadToEnd().Trim(),RegexOptions.CultureInvariant|RegexOptions.IgnoreCase);
    }
    static T Read<T>(string file){
        using Stream stream=Candidate==null?typeof(BloomContent).Assembly.GetManifestResourceStream("Content."+file)!:
            File.OpenRead(Path.Combine(Candidate,file));
        Check(stream.Length is >0 and <32_000_000,file);
        using var doc=JsonDocument.Parse(stream);
        void Walk(JsonElement el){
            if(el.ValueKind==JsonValueKind.Object){
                HashSet<string> seen=new();
                foreach(var field in el.EnumerateObject()){
                    Check(seen.Add(field.Name),file+" · Feld doppelt: "+field.Name);Walk(field.Value);
                }
            }else if(el.ValueKind==JsonValueKind.Array){foreach(var item in el.EnumerateArray())Walk(item);}
            else if(el.ValueKind==JsonValueKind.String){
                string s=el.GetString()!;
                Check(s.Length<=1200&&!Forbidden.IsMatch(s.Normalize(NormalizationForm.FormKC))&&!s.Any(char.IsControl),file+" · Text prüfen");
            }
        }
        Walk(doc.RootElement);
        return doc.RootElement.Deserialize<T>(Input)??throw new InvalidDataException(file);
    }
    internal static BloomContent Load(Catalog book,PlantAtlas plants){
        var db=new BloomContent();
        var files=typeof(BloomContent).Assembly.GetManifestResourceNames().Where(n=>n.StartsWith("Content.",StringComparison.Ordinal)).Select(n=>n[8..]).Order(StringComparer.Ordinal).ToArray();
        if(Candidate!=null)Check(Directory.GetFiles(Candidate,"*.json").Select(Path.GetFileName).Order(StringComparer.Ordinal).SequenceEqual(files),"Dateiliste");
        foreach(var (id,url) in Read<Dictionary<string,string>>("Quellen.json")){
            Check(id=="spiel"||Uri.TryCreate(url,UriKind.Absolute,out var uri)&&uri.Scheme=="https",id);
            db.Sources.Add(id,url);
        }
        foreach(var (id,url) in plants.Sources)db.Sources.Add("flora:"+id,url);
        foreach(string file in files.Where(n=>n!="Quellen.json")){
            var g=Read<ContentGroup>(file);
            Check(g.Schema==1&&file==g.Id+".json"&&Regex.IsMatch(g.Id,"^[a-z]+$")&&g.Name.Length>0&&g.Minimum>=0&&g.Maximum>=g.Minimum&&
                Regex.IsMatch(g.Topic,"^BP-[0-9]{3}$")&&db.Groups.TryAdd(g.Id,g),file);
            foreach(var e in g.Entries){
                Check(e.Id.StartsWith(g.Id+".",StringComparison.Ordinal)&&Regex.IsMatch(e.Key,"^[a-z][a-z0-9]{1,23}$")&&
                    e.Section.Length is >0 and <=80&&e.Name.Trim()==e.Name&&e.Name.Trim().Length is >1 and <=64&&e.Description.Length is >=12 and <=360&&e.Links.Length>0&&
                    db.Sources.ContainsKey(e.Source)&&e.Category==""&&e.Visual==""&&e.Dependencies.Length==0&&e.Status.Length==0&&e.Evidence=="",e.Id);
                db.Configure(g,e);
            }
        }
        Check(db.Groups["mittel"].Entries.Any(c=>c.Id=="mittel.kompost"&&c.Recycling!=null),"Kompostprofil fehlt");
        Check(db.Groups["modul"].Entries.Any(c=>c.Id=="modul.kalt"&&c.Cooling!=null),"Kühlprofil fehlt");
        db.Project(book,plants);
        foreach(var g in db.Groups.Values){
            Check(g.Entries.Count>0,g.Name);
            HashSet<string> names=new();
            foreach(var e in g.Entries){
                Check(db.Cards.TryAdd(e.Id,e)&&names.Add(Normal(e.Name.Trim())),e.Id+" · ID oder Name doppelt");
                e.Category=g.Id;
                e.Search=Normal(string.Join(' ',e.Id,g.Name,e.Section,e.Name,e.Description));
                db.related.Add(e.Id,[]);
                if(Candidate==null&&e.Id is "dienst.runde" or "netz.pv" or "modul.kalt" or "mittel.kompost"){
                    e.Evidence="native/TalTests/LogisticsTests.cs · "+e.Name;
                    e.Status=[..e.Status,Stages[7]];
                }
                if(e.Id is "bau.border" or "netz.lantern"){e.Visual="WorldView · "+e.Key;e.Status=[Stages[1],Stages[5]];}
                if(e.Visual==""&&e.Status.Length==0)e.Status=[Stages[1]];
                if(e.Playable&&Candidate==null&&e.Id is "sort.discovery" or "sort.grieve" or "sort.cox" or "sort.bramley"
                    or "pack.klein" or "pack.weit" or "pack.saft" or "rezept.apfelmus" or "rezept.apfelsaft" or "rezept.apfelgelee" or "rezept.apfelkraut"
                    or "rezept.pflaumenmus" or "rezept.quittengelee"){
                    e.Evidence="native/TalTests/ContentTests.cs · "+(e.Orchard!=null?"Wachstum und Bestäubung "+e.Key:
                        e.Container!=null?"Kauf, Verbrauch und Rückbau "+e.Key:"Ansatz bis Markt "+e.Name);
                    e.Status=[..e.Status,Stages[7]];
                }
            }
        }
        foreach(var e in db.Cards.Values){
            Check(e.Links.Distinct().Count()==e.Links.Length,e.Id);
            foreach(var link in e.Links){
                Check(link!=e.Id&&db.Cards.ContainsKey(link),e.Id+" → "+link);
                db.related[e.Id].Add(link);db.related[link].Add(e.Id);
            }
        }
        foreach(var e in db.Recipes.Values){
            var v=e.Cooking!;
            string customer=e.Links.Single(x=>x.StartsWith("firma.",StringComparison.Ordinal))[6..];
            Check(db.Varieties.ContainsKey(v.Preferred)&&e.Links.Contains(v.Preferred)&&db.Packaging.ContainsKey(e.Pack)&&book.Buyers.ContainsKey(customer)&&!book.Goods.ContainsKey(e.Key),e.Id);
            // Die Zutat ist die Frucht der bevorzugten Sorte (sort.json, orchard.fruit). Die Karte verweist auf genau diese Ware.
            string fruit=db.Varieties[v.Preferred].Orchard!.Fruit;
            Check(e.Links.Contains("ware."+fruit)&&book.Goods.ContainsKey(fruit),e.Id+" · Zutat "+fruit);
            // Neue Gläser folgen der Wochennachfrage ohne Zufallszug, damit Wetter und Würfe bestehender Höfe gleich bleiben.
            book.Goods.Add(e.Key,new(){Name=e.Name,Input=fruit,Ingredient=book.Goods[fruit].Name,Count=v.Count,Cost=v.Cost,
                Nights=v.Nights,Base=v.Price,Yield=1,RequiresContainer=true,WeeklyDemand=fruit!="apple"});
            var buyer=book.Buyers[customer];buyer.Wants=[..buyer.Wants,e.Key];
        }
        db.Construction=BuildBook.Read(db.Cards);
        db.index=db.Cards.Values.OrderBy(e=>e.Name,StringComparer.Create(CultureInfo.GetCultureInfo("de-DE"),true)).ToArray();
        return db;
    }
    static void Live(ContentCard e,string graphic,string evidence=""){
        e.Visual=graphic;e.Evidence=evidence;
        e.Status=[Stages[1],Stages[3],Stages[4],..graphic==""?Array.Empty<string>():new[]{Stages[5]},Stages[6],
            ..evidence==""?Array.Empty<string>():new[]{Stages[7]}];
    }
    void Configure(ContentGroup g,ContentCard e){
        bool Hue(string s)=>Regex.IsMatch(s,"^[a-f0-9]{6}$");
        bool Price(decimal p)=>Euro.Valid(p)&&p is >0 and <=200;
        bool Port(string t)=>t is "Kat1" or "Kat2" or "Pritsche";
        Check(new object?[]{e.Orchard,e.Container,e.Cooking,e.Machine,e.Attachment,e.Cooling,e.Recycling,e.Component,e.Implement}.Count(p=>p!=null)<=1,e.Id);
        if(e.Implement is {} tool){
            Check(g.Id=="werk"&&Price(tool.Price)&&tool.Grams is >0 and <7000&&tool.Millilitres is >0 and <10000&&
                tool.Percent is >0 and <=75&&tool.Action is "hoe" or "pick" or "sow" or "weed" or "harvest" or "feed" or "plant" or "mount",e.Id);
            Live(e,"Werkzeugregal · "+Valley.Label(tool.Action));
        }
        if(e.Component is {} part){
            Check(g.Id is "stoff" or "netz" or "modul"&&part.Valid,"Fachmarktgebinde "+e.Id);
            Live(e,"Baustelle · "+part.Label);
        }
        if(e.Recycling is {} bin){
            Check(e.Id=="mittel.kompost"&&Price(bin.Price)&&bin.Portions is >=2 and <=8&&bin.Capacity>=bin.Portions&&
                bin.Capacity<=32&&bin.Water is >=1 and <=8&&bin.Maturity is >=2 and <=28&&
                e.Links.Contains("bau.hut")&&e.Links.Contains("netz.well"),e.Id);
            e.Dependencies=["bau.hut","netz.well"];
            Live(e,"Recycling · Komposter");
        }else if(e.Cooling is {} unit){
            Check(e.Id=="modul.kalt"&&Price(unit.Price)&&Price(unit.Solar)&&unit.Slots is >=4 and <=40&&
                Price(unit.Tariff)&&unit.Tariff<=2&&Price(unit.Idle)&&unit.Idle<=4&&Price(unit.Load)&&unit.Load<=1&&
                Price(unit.Peak)&&unit.Peak<=10&&e.Links.Contains("bau.shed")&&e.Links.Contains("netz.pv"),e.Id);
            e.Dependencies=["bau.shed"];
            Live(e,"Refrigeration · Verdichter");
        }else if(e.Orchard is {} a){
            // Jede Sorte verweist auf das Anbauprofil ihrer Frucht (FL-004 beim Apfel) und auf den veredelten Jungbaum.
            string plant=Valley.TreeFruitKey(a.Fruit)&&Valley.Atlas.Profiles.TryGetValue(a.Fruit,out var tree)?tree.Ref:"";
            Check(g.Id=="sort"&&plant!=""&&e.Links.Contains(plant)&&e.Links.Contains("saat.jungapfel")&&Price(a.Price)&&a.First is >=6 and <=60&&
                a.Interval is >=3 and <=30&&a.Alone>0&&a.Alone<=6&&a.Bonus is >=1 and <=5&&a.Alone+a.Bonus<=6&&a.Keep is >=1 and <=90&&
                a.Season is >=0 and <=2&&a.Group is >=1 and <=7&&a.Crown is >=0.6 and <=1.3&&Hue(a.Color)&&Varieties.TryAdd(e.Id,e),e.Id);
            e.Dependencies=[plant,"saat.jungapfel"];Live(e,"OrchardTree · "+a.Color);
        }else if(e.Container is {} p){
            Check(g.Id=="pack"&&e.Links.Contains("stoff.glas")&&p.Ml is >=50 and <=5000&&Price(p.Price)&&Packaging.TryAdd(e.Id,e),e.Id);
            e.Dependencies=["stoff.glas"];Live(e,"JarIcon · "+p.Ml+" ml");
        }else if(e.Cooking is {} c){
            Check(g.Id=="rezept"&&e.Links.Count(k=>k.StartsWith("ware.",StringComparison.Ordinal))==1&&e.Links.Contains("bau.kitchen")&&e.Links.Count(k=>k.StartsWith("pack."))==1&&
                e.Links.Count(k=>k.StartsWith("firma."))==1&&c.Count is >=1 and <=6&&c.Nights is >=1 and <=14&&c.Keep is >=1 and <=90&&
                Price(c.Cost)&&Price(c.Price)&&Hue(c.Color)&&Recipes.TryAdd(e.Key,e),e.Id);
            e.Dependencies=e.Links;Live(e,"JarIcon · "+c.Color);
        }else if(e.Machine is {} m){
            Check(g.Id=="motor"&&m.Year is >=1900 and <=2100&&m.Kw is >0 and <=1000&&m.Drive is "Diesel" or "Strom"&&
                m.Capacity is >0 and <=5000&&m.Rate is >=0.01 and <=1000&&m.Interval is >=1 and <=10000&&m.Price>0&&Euro.Valid(m.Price)&&
                m.Width is >=0.3 and <=10&&Port(m.Hitch),e.Id);
            e.Status=[Stages[1],Stages[3]];
        }else if(e.Attachment is {} t){
            Check(g.Id=="geraet"&&t.Width is >=0.2 and <=30&&Port(t.Hitch)&&t.Kw is >0 and <=1000&&t.Price>0&&Euro.Valid(t.Price),e.Id);
            e.Status=[Stages[1],Stages[3]];
        }
    }
    void Project(Catalog book,PlantAtlas plants){
        void Add(string group,string id,string name,string section,string description,string[] links,string visual="",string source="spiel",bool play=true){
            var e=new ContentCard(id,name,section,links,source,description);
            if(play)Live(e,visual);
            Groups[group].Entries.Add(e);
        }
        foreach(var f in plants.Names.Values){
            var g=f.Taxon.Group switch{"Flechte"=>"flechte","Pilz"=>"pilz",_=>"flora"};
            var p=plants.ByName.GetValueOrDefault(f.Id);
            Add(g,f.Id,f.Name,f.Rank,string.Join(" · ",new[]{f.Taxon.Latin,f.Taxon.Family,f.Aliases,f.Hint,f.Warning,p?.Guidance}.Where(s=>!string.IsNullOrEmpty(s))),
                p==null?[]:["ware."+p.Key],p==null?"":"PlantBook · "+p.Key,string.Join(',',f.Evidence.Split(',').Select(k=>"flora:"+k)),p!=null);
        }
        foreach(var (k,v) in book.Goods){
            string[] links=plants.Profiles.TryGetValue(k,out var p)?[p.Ref]:book.Recipe(k)?["rezept."+k]:k=="egg"?["tier.huhn"]:["tier."+k];
            Add("ware","ware."+k,v.Name,book.Recipe(k)?"Küchenware":"Frischware",Euro.Show(v.Base)+" Grundpreis. "+v.Note,links,"Waren · "+k);
            if(book.Crop(k))Add("saat","saat."+k,v.Name+" · Saatgut","Saatportion",Euro.Show(v.Seed)+" je Portion. "+p!.Guidance,[p.Ref,"ware."+k],"PlantBook · "+k);
            if(book.Recipe(k))Add("rezept","rezept."+k,v.Name,"Grundrezept",$"{v.Count} × {v.Ingredient} + 2 l Wasser. {v.Nights} Nächte. {Euro.Show(v.Cost)}.",["bau.kitchen","ware."+v.Input],"JarIcon · "+k);
        }
        foreach(var r in Recipes.Values)
            Add("ware","ware."+r.Key,r.Name,"Küchenware",Euro.Show(r.Cooking!.Price)+" Grundpreis. "+r.Cooking.Keep+" Tage ab Fertigstellung.",[r.Id],r.Visual);
        foreach(var (k,v) in Spec.All){
            string g=k switch{"pump" or "well" or "path" or "lantern"=>"netz","terrace" or "border" or "wood" or "lamp" or "fence"=>"dekor",_=>"bau"};
            Add(g,g+"."+k,v.Name,Spec.Buildable.Contains(k)?"Planbar":"Weltobjekt",v.Benefit+(v.Price>0?" Grundpreis "+Euro.Show(v.Price):""),
                k=="apple"?["FL-004"]:[], "WorldView · "+k,play:k is not ("border" or "lantern"));
        }
        foreach(var p in Fishery.Species)Add("tier","tier."+p.Key,p.Name,"Fisch",p.Latin+" · Besatz "+Euro.Show(p.StockPrice),["bau.pond","ware."+p.Key],"Fishery · "+p.Key);
        foreach(var (k,v) in book.Buyers)Add("firma","firma."+k,v.Name,"Abnehmer",v.Story,v.Wants.Select(s=>"ware."+s).ToArray());
        foreach(var (group,id,view) in new[]{("netz","netz.pv","Refrigeration · Solardach"),("dienst","dienst.runde","Route · Transport")}){
            Live(Groups[group].Entries.Single(x=>x.Id==id),view);
        }
        Live(Groups["tier"].Entries.Single(e=>e.Id=="tier.huhn"),"Flock · coop");
        Live(Groups["werk"].Entries.Single(e=>e.Id=="werk.angel"),"Fishery · rod");
        Live(Groups["saat"].Entries.Single(e=>e.Id=="saat.jungapfel"),"OrchardTree");
    }
    public IEnumerable<string> Related(string id)=>related[id].Distinct();
    public IEnumerable<ContentCard> Search(string query,string group="",bool playable=false){
        var words=Normal(query.Trim()).Split(' ',StringSplitOptions.RemoveEmptyEntries);
        foreach(var e in index){
            if(group!=""&&e.Category!=group||playable&&!e.Playable)continue;
            bool hit=true;
            foreach(string word in words)if(!e.Search.Contains(word,StringComparison.Ordinal)){hit=false;break;}
            if(hit)yield return e;
        }
    }
    public MotorEstimate Estimate(string id,decimal rate){
        if(rate is <0 or >1000||!Euro.Valid(rate)||Cards[id].Machine is not {} m)throw new ArgumentException(id);
        return new(Groups["geraet"].Entries.Where(t=>t.Attachment is {} a&&a.Hitch==m.Hitch&&a.Kw<=m.Kw).Select(e=>e.Id).ToArray(),
            m.Capacity/m.Rate,Euro.Round(Decimals.From(m.Rate)*rate));
    }
}
