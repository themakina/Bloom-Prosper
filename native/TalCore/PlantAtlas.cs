using Bloom;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Tal;

// A German label is neither a species nor an item for sale. Multiple forms
// resolve to the SAME taxon. A collective name can deliberately remain unresolved.
public sealed record Taxon(string Id,string Group,string Family,string Latin)
{
    public string Genus=>Latin.Split(' ')[0];
    public string Species=>Latin.Contains(' ')?Latin:"";
}
public sealed record FloraEntry(string Id,string Name,Taxon Taxon,string Rank,string Aliases,
    string Hint,string Warning,string Evidence)
{
    public string Terms {get;}=string.Join(' ',Name,Taxon.Latin,Taxon.Family,Rank,Aliases.Replace(',',' '),Id,Taxon.Group);
}
public sealed record JarProfile(string Key,string Name,int Count,decimal Cost,int Nights,decimal Base,int Keep,string Buyer);
public sealed class PlantProfile
{
    public string Ref="",Key="",Use="",Climate="",Guidance="",Model="",Buyer="";
    public bool Shade;
    // Simulation height in cm and relative root zone, not cultivar measurements.
    public int Height,Root,Keep,Emergence,Peak;
    public Good? Good;
    public JarProfile? Process;
    public bool Added=>Good!=null;
    public string Stage(Tile t)=>t.Ready?"Erntereif":
        t.Round==0&&t.Age==0?"Keimung":t.Round>0?"Neuaustrieb":
        Use is "Hülse" or "Frucht"&&t.Age==t.Definition.Days-1?"Blüte und Ansatz":
        t.Age<=1?"Jungpflanze":Use is "Spross" or "Rübe" or "Wurzel" or "Knolle" or "Zwiebel"?"Verdickung":"Blattwachstum";
    public bool Best(int season)=>Climate switch{"warm"=>season==1,"kühl"=>season is 0 or 2,_=>season!=3};
}

public sealed class PlantAtlas
{
    public readonly Dictionary<string,Taxon> Taxa=[];
    public readonly Dictionary<string,FloraEntry> Names=[];
    public readonly Dictionary<string,PlantProfile> Profiles=[],ByName=[];
    public readonly Dictionary<string,int> Freshness=[];
    public readonly Dictionary<string,string> Sources=[];
    internal static readonly string[] Shapes=["chard","beet","spinach","kale","kohlrabi","pea","bean","zucchini","basil","chive"];
    internal sealed record Specimen(int Schema,int Edition,PlantProfile[] Crops);

    static void Check(bool ok,string key){
        if(!ok)throw new InvalidDataException("Fehler im Pflanzenkatalog · "+key);
    }
    static string Read(string name){
        using var f=typeof(PlantAtlas).Assembly.GetManifestResourceStream("Flora."+name)!;
        using var reader=new StreamReader(f);
        return reader.ReadToEnd();
    }
    static IEnumerable<string[]> Rows(string file,int n){
        foreach(var row in Read(file).Split('\n',StringSplitOptions.RemoveEmptyEntries).Skip(1)){
            var values=row.TrimEnd('\r').Split('|');
            Check(values.Length==n&&values[0].Length>0,file+" / "+row);
            yield return values;
        }
    }
    internal static PlantAtlas Install(Catalog catalog)=>new(catalog,Read("Kulturen.json"));
    internal PlantAtlas(Catalog catalog,string json){
        foreach(var r in Rows("Belege.psv",2))
            Check((r[0]=="auftrag"||r[1].StartsWith("https://",StringComparison.Ordinal))&&Sources.TryAdd(r[0],r[1]),r[0]);
        HashSet<string> unique=[];
        foreach(var r in Rows("Taxa.psv",4)){
            Check(r[1] is "Pflanze" or "Pilz" or "Flechte"&&(r[3]==""||unique.Add(r[3]))&&
                Taxa.TryAdd(r[0],new(r[0],r[1],r[2],r[3])),r[0]);
        }
        unique.Clear();
        foreach(var r in Rows("Namen.psv",8)){
            Check(r[1].Length>0&&unique.Add(r[1])&&Taxa.ContainsKey(r[2])&&r[7].Split(',').All(Sources.ContainsKey)
                &&Names.TryAdd(r[0],new(r[0],r[1],Taxa[r[2]],r[3],r[4],r[5],r[6],r[7])),r[0]);
        }
        Check(Names.Values.Select(n=>n.Taxon.Id).Distinct().Count()==Taxa.Count,"Verwaiste Taxa");
        var data=JsonSerializer.Deserialize<Specimen>(json,new JsonSerializerOptions(Data.Json){
            UnmappedMemberHandling=JsonUnmappedMemberHandling.Disallow})!;
        Check(data is {Schema:1,Edition:1},"Version");
        foreach(var p in data.Crops){
            Check(Names.ContainsKey(p.Ref)&&Profiles.TryAdd(p.Key,p)&&ByName.TryAdd(p.Ref,p)&&
                p.Climate is "warm" or "mild" or "kühl"&&p.Height is >=5 and <=1000&&p.Root is >=1 and <=3&&
                p.Guidance.Length>0&&p.Use.Length>0,p.Ref);
            var e=Names[p.Ref];
            Check(e.Taxon.Group=="Pflanze"&&e.Taxon.Species!=""&&e.Evidence!="auftrag"&&
                (e.Warning==""||p.Key=="bean"&&e.Id=="FL-025"&&e.Warning=="Roh giftig"||p.Key=="potato"&&e.Id=="FL-096"&&e.Warning=="Vorsicht"),p.Ref);
            if(p.Good is not {} g){
                Check((catalog.Crop(p.Key)||Valley.TreeFruitKey(p.Key))&&catalog.Goods[p.Key].Latin==e.Taxon.Latin&&p.Process==null,p.Key);
                continue;
            }
            Check(Shapes.Contains(p.Model)&&p.Keep is >=1 and <=90&&g.Days is >=2 and <=40&&
                g.Cycles is >=1 and <=20&&(g.Cycles==1?g.Regrow==0:g.Regrow>=1&&g.Regrow<g.Days)&&
                g.Across is >=2 and <=6&&g.Rows is >=2 and <=6&&g.Yield is >=1 and <=4&&
                g.Seed>0&&Euro.Valid(g.Seed)&&g.Season.Length>0&&g.Season.All(s=>s is >=0 and <=3)&&
                g.Family!=""&&g.Count==0&&g.Input==""&&g.N is >0 and <=60&&g.P is >0 and <=60&&g.K is >0 and <=60&&
                p.Emergence>0&&p.Emergence<=g.Water&&g.Water<=p.Peak&&p.Peak<=80,p.Ref);
            g.Name=e.Name;g.Latin=e.Taxon.Latin;g.Note=p.Guidance;g.WeeklyDemand=true;
            g.Emergence=p.Emergence;g.Peak=p.Peak;
            Add(p.Key,g,p.Buyer,p.Keep);
            catalog.Start.Seeds.Add(p.Key,0);
            if(p.Process is {} j){
                Check(j.Count is >=1 and <=6&&j.Nights is >=1 and <=14&&j.Cost>0&&Euro.Valid(j.Cost)&&j.Keep is >=1 and <=90,j.Key);
                Add(j.Key,new(){Name=j.Name,Input=p.Key,Ingredient=e.Name,Count=j.Count,Cost=j.Cost,Base=j.Base,
                    Nights=j.Nights,Yield=1},j.Buyer,j.Keep);
            }
        }
        Check(catalog.Goods.Keys.Where(catalog.Crop).All(Profiles.ContainsKey),"Anbauprofil fehlt");
        void Add(string key,Good good,string buyer,int keep){
            Check(key.Length>0&&key.All(c=>c is >= 'a' and <= 'z')&&good.Name.Length>0&&
                good.Base is >0 and <=200&&Euro.Valid(good.Base)&&catalog.Buyers.ContainsKey(buyer)&&
                catalog.Goods.TryAdd(key,good),key);
            var customer=catalog.Buyers[buyer];
            customer.Wants=[..customer.Wants,key];
            Freshness.Add(key,keep);
        }
    }
}
