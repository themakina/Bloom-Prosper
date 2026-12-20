using Bloom;  // ↳ Importiert Bloom
using System.Text.Json;  // ↳ Importiert System.Text.Json
using System.Text.Json.Serialization;  // ↳ Importiert System.Text.Json.Serialization

namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// A German label is neither a species nor an item for sale. Multiple forms
// resolve to the SAME taxon. A collective name can deliberately remain unresolved.
public sealed record Taxon(string Id,string Group,string Family,string Latin)  // ↳ Definiert den Datensatz Taxon
{  // ↳ Beginn von Taxon
    public string Genus=>Latin.Split(' ')[0];  // ↳ Genus liefert Latin.Split(' ')[0]
    public string Species=>Latin.Contains(' ')?Latin:"";  // ↳ Species liefert je nach Latin.Contains(' ') entweder Latin oder ""
}  // ↳ Ende von Taxon
public sealed record FloraEntry(string Id,string Name,Taxon Taxon,string Rank,string Aliases,  // ↳ Definiert den Datensatz FloraEntry
    string Hint,string Warning,string Evidence)  // ↳ Übernimmt Hint vom Typ string
{  // ↳ Beginn von FloraEntry
    public string Terms {get;}=string.Join(' ',Name,Taxon.Latin,Taxon.Family,Rank,Aliases.Replace(',',' '),Id,Taxon.Group);  // ↳ Definiert die Eigenschaft Terms vom Typ string
}  // ↳ Ende von FloraEntry
public sealed record JarProfile(string Key,string Name,int Count,decimal Cost,int Nights,decimal Base,int Keep,string Buyer);  // ↳ Definiert den Datensatz JarProfile
public sealed class PlantProfile  // ↳ Definiert die Klasse PlantProfile
{  // ↳ Beginn von PlantProfile
    public string Ref="",Key="",Use="",Climate="",Guidance="",Model="",Buyer="";  // ↳ Legt Ref, Key, Use, Climate, Guidance, Model, Buyer vom Typ string an
    public bool Shade;  // ↳ Legt Shade vom Typ bool an
    // Simulation height in cm and relative root zone, not cultivar measurements.
    public int Height,Root,Keep,Emergence,Peak;  // ↳ Legt Height, Root, Keep, Emergence, Peak vom Typ int an
    public Good? Good;  // ↳ Legt Good vom Typ Good? an
    public JarProfile? Process;  // ↳ Legt Process vom Typ JarProfile? an
    public bool Added=>Good!=null;  // ↳ Added liefert Good!=null
    public string Stage(Tile t)=>t.Ready?"Erntereif":  // ↳ Stage liefert je nach t.Ready entweder "Erntereif" oder t.Round==0&&t.Age…
        t.Round==0&&t.Age==0?"Keimung":t.Round>0?"Neuaustrieb":  // ↳ Verknüpft die Teilausdrücke mit &&
        Use is "Hülse" or "Frucht"&&t.Age==t.Definition.Days-1?"Blüte und Ansatz":  // ↳ Verknüpft die Teilausdrücke mit &&
        t.Age<=1?"Jungpflanze":Use is "Spross" or "Rübe" or "Wurzel" or "Knolle" or "Zwiebel"?"Verdickung":"Blattwachstum";  // ↳ Verknüpft die Teilausdrücke mit <=
    public bool Best(int season)=>Climate switch{"warm"=>season==1,"kühl"=>season is 0 or 2,_=>season!=3};  // ↳ Best liefert den passenden Fall für Climate
}  // ↳ Ende von PlantProfile

public sealed class PlantAtlas  // ↳ Definiert die Klasse PlantAtlas
{  // ↳ Beginn von PlantAtlas
    public readonly Dictionary<string,Taxon> Taxa=[];  // ↳ Initialisiert Taxa mit []
    public readonly Dictionary<string,FloraEntry> Names=[];  // ↳ Initialisiert Names mit []
    public readonly Dictionary<string,PlantProfile> Profiles=[],ByName=[];  // ↳ Legt Profiles, ByName vom Typ Dictionary<string,PlantProfile> an
    public readonly Dictionary<string,int> Freshness=[];  // ↳ Initialisiert Freshness mit []
    public readonly Dictionary<string,string> Sources=[];  // ↳ Initialisiert Sources mit []
    // Wuchsformen der Beetkulturen. Rose und Lilie haben im Client eigene Blütenformen (BloomForms.cs, BP-035.04)
    // und gehören nur zu ihrer eigenen Art. Alle übrigen Formen dürfen verwandte Kulturen ausleihen.
    internal static readonly string[] Shapes=["chard","beet","spinach","kale","kohlrabi","pea","bean","zucchini","basil","chive","rose","lily","zinnia","cosmos"];  // ↳ Zulässige Werte für model in Kulturen.json
    static readonly string[] OwnShapes=["rose","lily","zinnia","cosmos"];  // ↳ Formen der Schnittblumen, die keine andere Kultur ausleihen darf
    internal sealed record Specimen(int Schema,int Edition,PlantProfile[] Crops);  // ↳ Definiert den Datensatz Specimen

    static void Check(bool ok,string key){  // ↳ Definiert die Aktion Check
        if(!ok)throw new InvalidDataException("Fehler im Pflanzenkatalog · "+key);  // ↳ Lehnt die Eingabe mit InvalidDataException ab, falls !ok
    }  // ↳ Ende von Check
    static string Read(string name){  // ↳ Definiert Read mit Rückgabetyp string
        using var f=typeof(PlantAtlas).Assembly.GetManifestResourceStream("Flora."+name)!;  // ↳ Initialisiert f mit typeof(PlantAtlas).Assembly…
        using var reader=new StreamReader(f);  // ↳ Initialisiert reader mit ein neues Objekt vom Typ StreamReader
        return reader.ReadToEnd();  // ↳ Liefert reader.ReadToEnd()
    }  // ↳ Ende von Read
    static IEnumerable<string[]> Rows(string file,int n){  // ↳ Definiert Rows mit Rückgabetyp IEnumerable<string[]>
        foreach(var row in Read(file).Split('\n',StringSplitOptions.RemoveEmptyEntries).Skip(1)){  // ↳ Verarbeitet jedes row aus Read(file).Split('\n',StringSplitOptions…
            var values=row.TrimEnd('\r').Split('|');  // ↳ Initialisiert values mit row.TrimEnd('\r').Split('|')
            Check(values.Length==n&&values[0].Length>0,file+" / "+row);  // ↳ Prüft values.Length==n&&values[0]…
            yield return values;  // ↳ Gibt values als nächsten Wert aus
        }  // ↳ Ende von Schleife über Read(file).Split('\n'…
    }  // ↳ Ende von Rows
    internal static PlantAtlas Install(Catalog catalog)=>new(catalog,Read("Kulturen.json"));  // ↳ Install liefert eine neue Instanz mit (catalog,Read("Kulturen.json"))
    internal PlantAtlas(Catalog catalog,string json){  // ↳ Initialisiert eine Instanz von PlantAtlas
        foreach(var r in Rows("Belege.psv",2))  // ↳ Verarbeitet jedes r aus Rows("Belege.psv",2)
            Check((r[0]=="auftrag"||r[1].StartsWith("https://",StringComparison.Ordinal))&&Sources.TryAdd(r[0],r[1]),r[0]);  // ↳ Prüft (r[0]=="auftrag"||r[1]…
        HashSet<string> unique=[];  // ↳ Initialisiert unique mit []
        foreach(var r in Rows("Taxa.psv",4)){  // ↳ Verarbeitet jedes r aus Rows("Taxa.psv",4)
            Check(r[1] is "Pflanze" or "Pilz" or "Flechte"&&(r[3]==""||unique.Add(r[3]))&&  // ↳ Prüft r[1] is "Pflanze" or "Pilz" or…
                Taxa.TryAdd(r[0],new(r[0],r[1],r[2],r[3])),r[0]);  // ↳ Ruft Taxa.TryAdd auf
        }  // ↳ Ende von Schleife über Rows("Taxa.psv",4)
        unique.Clear();  // ↳ Leert unique
        foreach(var r in Rows("Namen.psv",8)){  // ↳ Verarbeitet jedes r aus Rows("Namen.psv",8)
            Check(r[1].Length>0&&unique.Add(r[1])&&Taxa.ContainsKey(r[2])&&r[7].Split(',').All(Sources.ContainsKey)  // ↳ Prüft r[1].Length>0&&unique.Add(r[1]…
                &&Names.TryAdd(r[0],new(r[0],r[1],Taxa[r[2]],r[3],r[4],r[5],r[6],r[7])),r[0]);  // ↳ Ergänzt die Argumente von Check
        }  // ↳ Ende von Schleife über Rows("Namen.psv",8)
        Check(Names.Values.Select(n=>n.Taxon.Id).Distinct().Count()==Taxa.Count,"Verwaiste Taxa");  // ↳ Prüft „Verwaiste Taxa“
        var data=JsonSerializer.Deserialize<Specimen>(json,new JsonSerializerOptions(Data.Json){  // ↳ Initialisiert data mit JsonSerializer.Deserialize<Specimen>(json…
            UnmappedMemberHandling=JsonUnmappedMemberHandling.Disallow})!;  // ↳ Setzt UnmappedMemberHandling auf JsonUnmappedMemberHandling.Disallow
        Check(data is {Schema:1,Edition:1},"Version");  // ↳ Prüft „Version“
        foreach(var p in data.Crops){  // ↳ Verarbeitet jedes p aus data.Crops
            Check(Names.ContainsKey(p.Ref)&&Profiles.TryAdd(p.Key,p)&&ByName.TryAdd(p.Ref,p)&&  // ↳ Prüft Names.ContainsKey(p.Ref…
                p.Climate is "warm" or "mild" or "kühl"&&p.Height is >=5 and <=1000&&p.Root is >=1 and <=3&&  // ↳ Ergänzt die Argumente von Check
                p.Guidance.Length>0&&p.Use.Length>0,p.Ref);  // ↳ Verknüpft die Teilausdrücke mit >
            var e=Names[p.Ref];  // ↳ Initialisiert e mit Names[p.Ref]
            Check(e.Taxon.Group=="Pflanze"&&e.Taxon.Species!=""&&e.Evidence!="auftrag"&&  // ↳ Prüft e.Taxon.Group=="Pflanze"&&e…
                (e.Warning==""||p.Key=="bean"&&e.Id=="FL-025"&&e.Warning=="Roh giftig"||p.Key=="potato"&&e.Id=="FL-096"&&e.Warning=="Vorsicht"),p.Ref);  // ↳ Ergänzt die Argumente von Check
            if(p.Good is not {} g){  // ↳ Führt den Zweig aus, wenn p.Good is not {} g
                Check((catalog.Crop(p.Key)||Valley.TreeFruitKey(p.Key))&&catalog.Goods[p.Key].Latin==e.Taxon.Latin&&p.Process==null,p.Key);  // ↳ Prüft (catalog.Crop(p.Key)||Valley…
                continue;  // ↳ Wechselt zum nächsten Durchlauf
            }  // ↳ Ende von Bedingung p.Good is not {} g
            Check(Shapes.Contains(p.Model)&&(!OwnShapes.Contains(p.Model)||p.Model==p.Key)&&p.Keep is >=1 and <=90&&g.Days is >=2 and <=40&&  // ↳ Bekannte Wuchsform, eigene Blütenformen nur für die eigene Art
                g.Cycles is >=1 and <=20&&(g.Cycles==1?g.Regrow==0:g.Regrow>=1&&g.Regrow<g.Days)&&  // ↳ Ergänzt die Argumente von Check
                g.Across is >=2 and <=6&&g.Rows is >=2 and <=6&&g.Yield is >=1 and <=4&&  // ↳ Ergänzt die Argumente von Check
                g.Seed>0&&Euro.Valid(g.Seed)&&g.Season.Length>0&&g.Season.All(s=>s is >=0 and <=3)&&  // ↳ Verknüpft die Teilausdrücke mit >
                g.Family!=""&&g.Count==0&&g.Input==""&&g.N is >0 and <=60&&g.P is >0 and <=60&&g.K is >0 and <=60&&  // ↳ Verknüpft die Teilausdrücke mit !=
                p.Emergence>0&&p.Emergence<=g.Water&&g.Water<=p.Peak&&p.Peak<=80,p.Ref);  // ↳ Verknüpft die Teilausdrücke mit >
            g.Name=e.Name;g.Latin=e.Taxon.Latin;g.Note=p.Guidance;g.WeeklyDemand=true;  // ↳ Setzt g.Name auf e.Name
            g.Emergence=p.Emergence;g.Peak=p.Peak;  // ↳ Setzt g.Emergence auf p.Emergence
            Add(p.Key,g,p.Buyer,p.Keep);  // ↳ Ruft Add auf
            catalog.Start.Seeds.Add(p.Key,0);  // ↳ Ergänzt p.Key in catalog.Start.Seeds
            if(p.Process is {} j){  // ↳ Führt den Zweig aus, wenn p.Process is {} j
                Check(j.Count is >=1 and <=6&&j.Nights is >=1 and <=14&&j.Cost>0&&Euro.Valid(j.Cost)&&j.Keep is >=1 and <=90,j.Key);  // ↳ Prüft j.Count is >=1 and <=6&&j.Nights…
                Add(j.Key,new(){Name=j.Name,Input=p.Key,Ingredient=e.Name,Count=j.Count,Cost=j.Cost,Base=j.Base,  // ↳ Ruft Add auf
                    Nights=j.Nights,Yield=1},j.Buyer,j.Keep);  // ↳ Setzt Nights auf j.Nights
            }  // ↳ Ende von Bedingung p.Process is {} j
        }  // ↳ Ende von Schleife über data.Crops
        Check(catalog.Goods.Keys.Where(catalog.Crop).All(Profiles.ContainsKey),"Anbauprofil fehlt");  // ↳ Prüft „Anbauprofil fehlt“
        void Add(string key,Good good,string buyer,int keep){  // ↳ Definiert die lokale Funktion Add
            Check(key.Length>0&&key.All(c=>c is >= 'a' and <= 'z')&&good.Name.Length>0&&  // ↳ Prüft key.Length>0&&key.All(c=>c is >=…
                good.Base is >0 and <=200&&Euro.Valid(good.Base)&&catalog.Buyers.ContainsKey(buyer)&&  // ↳ Ergänzt die Argumente von Check
                catalog.Goods.TryAdd(key,good),key);  // ↳ Ruft catalog.Goods.TryAdd auf
            var customer=catalog.Buyers[buyer];  // ↳ Initialisiert customer mit catalog.Buyers[buyer]
            customer.Wants=[..customer.Wants,key];  // ↳ Setzt customer.Wants auf [..customer.Wants,key]
            Freshness.Add(key,keep);  // ↳ Ergänzt key in Freshness
        }  // ↳ Ende von Add
    }  // ↳ Ende von PlantAtlas
}  // ↳ Ende von PlantAtlas
