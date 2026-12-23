using System.Globalization;  // ↳ Importiert System.Globalization
using System.Text;  // ↳ Importiert System.Text
using System.Text.Json;  // ↳ Importiert System.Text.Json
using System.Text.Json.Serialization;  // ↳ Importiert System.Text.Json.Serialization
using System.Text.RegularExpressions;  // ↳ Importiert System.Text.RegularExpressions
using Bloom;  // ↳ Importiert Bloom

namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public sealed record ImplementSpec(string Action,int Percent,decimal Price,int Grams,int Millilitres);  // ↳ Definiert den Datensatz ImplementSpec
public sealed record OrchardSpec(decimal Price,int First,int Interval,int Season,int Alone,int Bonus,int Keep,  // ↳ Definiert den Datensatz OrchardSpec
    bool Donor,int Group,string Color,double Crown,string Fruit="apple");  // ↳ Übernimmt Donor vom Typ bool
public sealed record CoolingSpec(decimal Price,int Slots,decimal Solar,decimal Tariff,decimal Idle,decimal Load,decimal Peak,decimal Battery,decimal Capacity);  // ↳ Battery ist der Kaufpreis des Speichers in Euro, Capacity sein nutzbarer Inhalt in kWh.
public sealed record ContainerSpec(int Ml,decimal Price,bool Bottle);  // ↳ Definiert den Datensatz ContainerSpec
public sealed record CookingSpec(int Count,int Nights,decimal Cost,decimal Price,int Keep,string Color,string Preferred);  // ↳ Definiert den Datensatz CookingSpec
public sealed record MachineSpec(int Year,int Kw,string Drive,int Capacity,double Rate,int Interval,decimal Price,string Hitch,double Width);  // ↳ Definiert den Datensatz MachineSpec
public sealed record AttachmentSpec(string Hitch,double Width,int Kw,decimal Price);  // ↳ Definiert den Datensatz AttachmentSpec
// Handelssorte mit festen Erbanlagen (BP-036.04): Stufen 1 bis 5 wie in der Saatgutbank, F1-Hybride oder samenfest.
// Basis nennt den Beleg einer abweichenden Stufe und bleibt leer, wenn alle Stufen in der Mitte liegen.
public sealed record SeedSpec(int Yield,int Taste,int Pace,int Hardiness,bool Hybrid,string Basis);  // ↳ Ertrag, Geschmack, Wuchstempo und Widerstandskraft in der Reihenfolge der Merkmale.
// Eine kaufbare Sorte mit der Beetkultur ihrer einzigen Pflanzenkennung.
public sealed record TradeVariety(string Id,string Name,string Crop,SeedSpec Spec)  // ↳ Verbindet Kartenkennung, Sortenname und Grundkultur.
{  // ↳ Beginn von TradeVariety
    public int[] Levels=>[Spec.Yield,Spec.Taste,Spec.Pace,Spec.Hardiness];  // ↳ Liefert die vier Stufen in der Reihenfolge von Trait.
}  // ↳ Ende von TradeVariety
// Rassenprofil einer Karte aus rasse.json (BP-051.03). Herkunft, Abstammung, Wesen, Klima und Leistungsspanne stehen als
// belegte Kurztexte getrennt nebeneinander, die Spielwerte als ganze Zahlen. Hühner nutzen Hahnpreis, Ration, Lege- und
// Pausennächte, Weidetiere Futter, Wasser, Mist, Tagesmenge und Winteranteil. Ruhe, Härte und Nässe gelten für beide Arten.
public sealed record BreedSpec(string Short,string Origin,string Lineage,string Temper,string Climate,string Range,  // ↳ Kurzname im Stall und die fünf Kurztexte des Porträts.
    decimal Price,decimal Male,int Ration,int Water,int Dung,int Daily,int Lay,int Rest,int Winter,int Calm,int Hardy,int Wet);  // ↳ Preise in Euro, Mengen in Gramm, Litern oder Millilitern, Nächte und Punkte.
// Eine spielbare Rasse mit Kartenkennung, Schlüssel im Spielstand, Namen und der Tierart ihres einzigen Tierverweises.
public sealed record AnimalBreed(string Card,string Key,string Name,string Species,BreedSpec Spec);  // ↳ Species ist huhn, schaf oder ziege.
public sealed record ContentCard(string Id,string Name,string Section,string[] Links,string Source,string Description,  // ↳ Definiert den Datensatz ContentCard
    OrchardSpec? Orchard=null,ContainerSpec? Container=null,CookingSpec? Cooking=null,  // ↳ Übernimmt Orchard vom Typ OrchardSpec?
    MachineSpec? Machine=null,AttachmentSpec? Attachment=null,CoolingSpec? Cooling=null,CompostSpec? Recycling=null)  // ↳ Übernimmt Machine vom Typ MachineSpec?
{  // ↳ Beginn von ContentCard
    public ImplementSpec? Implement {get;init;}  // ↳ Definiert die Eigenschaft Implement vom Typ ImplementSpec?
    public BuildingPack? Component {get;init;}  // ↳ Definiert die Eigenschaft Component vom Typ BuildingPack?
    public SeedSpec? Seed {get;init;}  // ↳ Feste Erbanlagen einer kaufbaren Handelssorte (BP-036.04).
    public SieveSpec? Sieve {get;init;}  // ↳ Durchwurfsieb über der Schubkarre, nur werk.sieb (BP-048.05)
    public WormSpec? Worms {get;init;}  // ↳ Wurmkiste am Komposter, nur modul.wurm (BP-048.03)
    public BreedSpec? Breed {get;init;}  // ↳ Rassenprofil einer Tierrasse, nur in rasse.json (BP-051.03).
    public string Category {get;internal set;}="";  // ↳ Definiert die Eigenschaft Category vom Typ string
    public string Visual {get;internal set;}="";  // ↳ Definiert die Eigenschaft Visual vom Typ string
    public string[] Dependencies {get;internal set;}=[];  // ↳ Definiert die Eigenschaft Dependencies vom Typ string[]
    public string[] Status {get;internal set;}=[];  // ↳ Definiert die Eigenschaft Status vom Typ string[]
    public string Licence {get;internal set;}="Bloom & Prosper · eigene Spieltexte und Parameter. Quellen als Nachweis, keine fremden Medien.";  // ↳ Definiert die Eigenschaft Licence vom Typ string
    public string Evidence {get;internal set;}="";  // ↳ Definiert die Eigenschaft Evidence vom Typ string
    public bool Playable=>Status.Contains("Spielerisch nutzbar");  // ↳ Playable liefert Status.Contains("Spielerisch nutzbar")
    internal string Search="";  // ↳ Initialisiert Search mit ""
    [JsonIgnore] public string Pack=>Links.Single(x=>x.StartsWith("pack.",StringComparison.Ordinal));  // ↳ Pack liefert den eindeutigen Treffer aus Links
    public string Key=>Id[(Id.IndexOf('.')+1)..];  // ↳ Key liefert Id[(Id.IndexOf('.')+1)..]
}  // ↳ Ende von ContentCard
public sealed record ContentGroup(int Schema,string Id,string Name,int Minimum,int Maximum,string Topic,List<ContentCard> Entries);  // ↳ Definiert den Datensatz ContentGroup
public sealed record MotorEstimate(string[] Implements,double Runtime,decimal Hourly);  // ↳ Definiert den Datensatz MotorEstimate
public sealed class BloomContent  // ↳ Definiert die Klasse BloomContent
{  // ↳ Beginn von BloomContent
    // Test hosts can open a complete candidate separately. The client always reads embedded data.
    static readonly JsonSerializerOptions Input=new(Data.Json){UnmappedMemberHandling=JsonUnmappedMemberHandling.Disallow,PropertyNameCaseInsensitive=false};  // ↳ Initialisiert Input mit eine neue Instanz mit (Data.Json)
    public static readonly string[] Stages=["Vorgesehen","Katalogisiert","Fachlich überprüft","Datenstruktur vollständig",  // ↳ Initialisiert Stages mit ["Vorgesehen","Katalogisiert","Fachlich…
        "Simulationslogik integriert","Grafisch umgesetzt","Spielerisch nutzbar","Getestet","Ausbalanciert","Freigegeben"];  // ↳ Ergänzt das Feld Stages
    public readonly Dictionary<string,ContentGroup> Groups=[];  // ↳ Initialisiert Groups mit []
    public readonly Dictionary<string,ContentCard> Cards=[],Varieties=[],Packaging=[],Recipes=[];  // ↳ Legt Cards, Varieties, Packaging, Recipes vom Typ Dictionary<string,ContentCard> an
    public readonly Dictionary<string,TradeVariety> TradeVarieties=[];  // ↳ Kaufbare Saatgutsorten nach Kartenkennung (BP-036.04).
    public readonly Dictionary<string,AnimalBreed> Breeds=[];  // ↳ Spielbare Tierrassen nach Schlüssel im Spielstand, etwa „vorwerk“, in der Reihenfolge von rasse.json (BP-051.03).
    public readonly Dictionary<string,string> Sources=[];  // ↳ Initialisiert Sources mit []
    internal BuildBook Construction {get;private set;}=null!;  // ↳ Definiert die Eigenschaft Construction vom Typ BuildBook
    readonly Dictionary<string,List<string>> related=[];  // ↳ Initialisiert related mit []
    ContentCard[] index=[];  // ↳ Initialisiert index mit []
    internal static string? Candidate;  // ↳ Legt Candidate vom Typ string? an
    static void Check(bool success,string what){  // ↳ Definiert die Aktion Check
        if(!success)throw new InvalidDataException("Bloom Content · "+what);  // ↳ Lehnt die Eingabe mit InvalidDataException ab, falls !success
    }  // ↳ Ende von Check
    static string Normal(string text)=>text.ToLowerInvariant().Replace("ß","ss").Replace("ä","ae").Replace("ü","ue").Replace("ö","oe");  // ↳ Normal liefert text.ToLowerInvariant().Replace("ß","ss")…
    static readonly Regex Forbidden=ContentRules();  // ↳ Initialisiert Forbidden mit ContentRules()
    static Regex ContentRules(){  // ↳ Definiert ContentRules mit Rückgabetyp Regex
        using var rules=new StreamReader(typeof(BloomContent).Assembly.GetManifestResourceStream("Policy.Blocked")!);  // ↳ Initialisiert rules mit ein neues Objekt vom Typ StreamReader
        return new Regex(rules.ReadToEnd().Trim(),RegexOptions.CultureInvariant|RegexOptions.IgnoreCase);  // ↳ Liefert ein neues Objekt vom Typ Regex
    }  // ↳ Ende von ContentRules
    static T Read<T>(string file){  // ↳ Definiert Read mit Rückgabetyp T
        using Stream stream=Candidate==null?typeof(BloomContent).Assembly.GetManifestResourceStream("Content."+file)!:  // ↳ Initialisiert stream mit je nach Candidate==null entweder typeof(BloomConte… oder File.OpenRead…
            File.OpenRead(Path.Combine(Candidate,file));  // ↳ Ruft File.OpenRead auf
        Check(stream.Length is >0 and <32_000_000,file);  // ↳ Prüft stream.Length is >0 and…
        using var doc=JsonDocument.Parse(stream);  // ↳ Initialisiert doc mit JsonDocument.Parse(stream)
        void Walk(JsonElement el){  // ↳ Definiert die lokale Funktion Walk
            if(el.ValueKind==JsonValueKind.Object){  // ↳ Führt den Zweig aus, wenn el.ValueKind==JsonValueKind.Object
                HashSet<string> seen=new();  // ↳ Initialisiert seen mit eine neue Instanz mit ()
                foreach(var field in el.EnumerateObject()){  // ↳ Verarbeitet jedes field aus el.EnumerateObject()
                    Check(seen.Add(field.Name),file+" · Feld doppelt: "+field.Name);Walk(field.Value);  // ↳ Prüft seen.Add(field.Name)
                }  // ↳ Ende von Schleife über el.EnumerateObject()
            }else if(el.ValueKind==JsonValueKind.Array){foreach(var item in el.EnumerateArray())Walk(item);}  // ↳ Ende von Bedingung el.ValueKind==JsonValueKind…
            else if(el.ValueKind==JsonValueKind.String){  // ↳ Sonst gilt die Bedingung el.ValueKind==JsonValueKind.String
                string s=el.GetString()!;  // ↳ Initialisiert s mit el.GetString()!
                Check(s.Length<=1200&&!Forbidden.IsMatch(s.Normalize(NormalizationForm.FormKC))&&!s.Any(char.IsControl),file+" · Text prüfen");  // ↳ Prüft s.Length<=1200&&!Forbidden…
            }  // ↳ Ende von Bedingung el.ValueKind==JsonValueKind…
        }  // ↳ Ende von Walk
        Walk(doc.RootElement);  // ↳ Ruft Walk mit doc.RootElement auf
        return doc.RootElement.Deserialize<T>(Input)??throw new InvalidDataException(file);  // ↳ Liefert doc.RootElement… oder ersatzweise throw new InvalidDat…
    }  // ↳ Ende von Read
    internal static BloomContent Load(Catalog book,PlantAtlas plants){  // ↳ Definiert Load mit Rückgabetyp BloomContent
        var db=new BloomContent();  // ↳ Initialisiert db mit ein neues Objekt vom Typ BloomContent
        var files=typeof(BloomContent).Assembly.GetManifestResourceNames().Where(n=>n.StartsWith("Content.",StringComparison.Ordinal)).Select(n=>n[8..]).Order(StringComparer.Ordinal).ToArray();  // ↳ Initialisiert files mit ein Array aus typeof(BloomContent).Assembly…
        if(Candidate!=null)Check(Directory.GetFiles(Candidate,"*.json").Select(Path.GetFileName).Order(StringComparer.Ordinal).SequenceEqual(files),"Dateiliste");  // ↳ Prüft „Dateiliste“, falls Candidate!=null
        foreach(var (id,url) in Read<Dictionary<string,string>>("Quellen.json")){  // ↳ Setzt Load fort
            Check(id=="spiel"||Uri.TryCreate(url,UriKind.Absolute,out var uri)&&uri.Scheme=="https",id);  // ↳ Prüft id=="spiel"||Uri.TryCreate(url…
            db.Sources.Add(id,url);  // ↳ Ergänzt id in db.Sources
        }  // ↳ Ende von Load
        foreach(var (id,url) in plants.Sources)db.Sources.Add("flora:"+id,url);  // ↳ Setzt Load fort
        foreach(string file in files.Where(n=>n!="Quellen.json")){  // ↳ Verarbeitet jedes file aus files.Where(n=>n!="Quellen.json")
            var g=Read<ContentGroup>(file);  // ↳ Initialisiert g mit Read<ContentGroup>(file)
            Check(g.Schema==1&&file==g.Id+".json"&&Regex.IsMatch(g.Id,"^[a-z]+$")&&g.Name.Length>0&&g.Minimum>=0&&g.Maximum>=g.Minimum&&  // ↳ Prüft g.Schema==1&&file==g.Id+"…
                Regex.IsMatch(g.Topic,"^BP-[0-9]{3}$")&&db.Groups.TryAdd(g.Id,g),file);  // ↳ Ruft Regex.IsMatch auf
            foreach(var e in g.Entries){  // ↳ Verarbeitet jedes e aus g.Entries
                Check(e.Id.StartsWith(g.Id+".",StringComparison.Ordinal)&&Regex.IsMatch(e.Key,"^[a-z][a-z0-9]{1,23}$")&&  // ↳ Prüft e.Id.StartsWith(g.Id+"."…
                    e.Section.Length is >0 and <=80&&e.Name.Trim()==e.Name&&e.Name.Trim().Length is >1 and <=64&&e.Description.Length is >=12 and <=360&&e.Links.Length>0&&  // ↳ Ergänzt die Argumente von Check
                    db.Sources.ContainsKey(e.Source)&&e.Category==""&&e.Visual==""&&e.Dependencies.Length==0&&e.Status.Length==0&&e.Evidence=="",e.Id);  // ↳ Sucht e.Source in db.Sources
                db.Configure(g,e);  // ↳ Ruft db.Configure auf
            }  // ↳ Ende von Schleife über g.Entries
        }  // ↳ Ende von Schleife über files.Where(n=>n!="Quellen…
        Check(db.Groups["mittel"].Entries.Any(c=>c.Id=="mittel.kompost"&&c.Recycling!=null),"Kompostprofil fehlt");  // ↳ Prüft „Kompostprofil fehlt“
        Check(db.Groups["modul"].Entries.Any(c=>c.Id=="modul.kalt"&&c.Cooling!=null),"Kühlprofil fehlt");  // ↳ Prüft „Kühlprofil fehlt“
        db.Project(book,plants);  // ↳ Ruft db.Project auf
        foreach(var g in db.Groups.Values){  // ↳ Verarbeitet jedes g aus db.Groups.Values
            Check(g.Entries.Count>0,g.Name);  // ↳ Prüft g.Entries.Count>0
            HashSet<string> names=new();  // ↳ Initialisiert names mit eine neue Instanz mit ()
            foreach(var e in g.Entries){  // ↳ Verarbeitet jedes e aus g.Entries
                Check(db.Cards.TryAdd(e.Id,e)&&names.Add(Normal(e.Name.Trim())),e.Id+" · ID oder Name doppelt");  // ↳ Prüft db.Cards.TryAdd(e.Id,e)&&names…
                e.Category=g.Id;  // ↳ Setzt e.Category auf g.Id
                e.Search=Normal(string.Join(' ',e.Id,g.Name,e.Section,e.Name,e.Description));  // ↳ Setzt e.Search auf Normal(string.Join(' ',e.Id,g.Name,e…
                db.related.Add(e.Id,[]);  // ↳ Ergänzt e.Id in db.related
                if(Candidate==null&&e.Id=="netz.akku"){  // ↳ Der Nachweis gilt nur für das eingebettete Kühlprofil, nicht für Entwürfe im Studio.
                    e.Evidence="native/TalTests/CoolingTrials.cs · "+e.Name;  // ↳ Die Speicherprobe prüft den Betrieb an der Kühlzelle.
                    e.Status=[..e.Status,Stages[7]];  // ↳ Die vorhandene Karte erhält den Testbeleg ohne weitere Freigabestufen.
                }  // ↳ Ende der Zuordnung zur Speicherprobe.
                if(Candidate==null&&e.Id is "dienst.runde" or "netz.pv" or "modul.kalt" or "mittel.kompost"){  // ↳ Führt den Zweig aus, wenn Candidate==null&&e.Id is "dienst.runde"…
                    e.Evidence="native/TalTests/LogisticsTests.cs · "+e.Name;  // ↳ Setzt e.Evidence auf "native/TalTests/LogisticsTests.cs · "+e…
                    e.Status=[..e.Status,Stages[7]];  // ↳ Setzt e.Status auf [..e.Status,Stages[7]]
                }  // ↳ Ende von Bedingung Candidate==null&&e.Id is "dienst…
                if(Candidate==null&&e.Id is "werk.sieb" or "modul.wurm"){  // ↳ Sieb und Wurmkiste haben eine eigene Kernprobe.
                    e.Evidence="native/TalTests/CompostKitTests.cs · "+e.Name;  // ↳ Kauf, Arbeiten, Nachtlauf und Speicherstand
                    e.Status=[..e.Status,Stages[7]];  // ↳ Testbeleg ohne weitere Freigabestufen
                }  // ↳ Ende der Zuordnung zur Kompostprobe
                if(e.Id is "bau.border" or "netz.lantern"){e.Visual="WorldView · "+e.Key;e.Status=[Stages[1],Stages[5]];}  // ↳ Führt den Zweig aus, wenn e.Id is "bau.border" or "netz.lantern"
                if(e.Visual==""&&e.Status.Length==0)e.Status=[Stages[1]];  // ↳ Setzt e.Status auf [Stages[1]], falls e.Visual==""&&e.Status.Length==0
                if(e.Playable&&Candidate==null&&e.Id is "sort.discovery" or "sort.grieve" or "sort.cox" or "sort.bramley"  // ↳ Führt den Zweig aus, wenn e.Playable&&Candidate==null&&e.Id is…
                    or "pack.klein" or "pack.weit" or "pack.saft" or "rezept.apfelmus" or "rezept.apfelsaft" or "rezept.apfelgelee" or "rezept.apfelkraut"  // ↳ Ergänzt die Bedingung e.Playable&&Candidate==null&&e.Id is "sort…
                    or "rezept.pflaumenmus" or "rezept.quittengelee"  // ↳ Auch die neuen Obstgläser durchlaufen den vollständigen Warenweg im Inhaltstest.
                    or "rezept.pflaumenkonfituere" or "rezept.trockenpflaumen" or "rezept.aprikosenmus" or "rezept.aprikosenkonfituere"  // ↳ Zwei Nutzungen der Zwetschgen und die kurze Aprikosenernte.
                    or "rezept.pfirsichkompott" or "rezept.granatapfelgelee"  // ↳ Kompott aus Pfirsichen und Gelee aus Granatäpfeln.
                    or "rezept.zwetschgenroester" or "rezept.quittenbrot"){  // ↳ Spielbare Rezepte, auch die Hausrezepte (BP-070.08), mit Probe bis zum Markt.
                    e.Evidence="native/TalTests/ContentTests.cs · "+(e.Orchard!=null?"Wachstum und Bestäubung "+e.Key:  // ↳ Setzt e.Evidence auf "native/TalTests/ContentTests.cs · "+(e…
                        e.Container!=null?"Kauf, Verbrauch und Rückbau "+e.Key:"Ansatz bis Markt "+e.Name);  // ↳ Verknüpft die Teilausdrücke mit !=
                    e.Status=[..e.Status,Stages[7]];  // ↳ Setzt e.Status auf [..e.Status,Stages[7]]
                }  // ↳ Ende von Bedingung e.Playable&&Candidate==null&&e…
            }  // ↳ Ende von Schleife über g.Entries
        }  // ↳ Ende von Schleife über db.Groups.Values
        foreach(var e in db.Cards.Values){  // ↳ Verarbeitet jedes e aus db.Cards.Values
            Check(e.Links.Distinct().Count()==e.Links.Length,e.Id);  // ↳ Prüft e.Links.Distinct().Count()==e…
            foreach(var link in e.Links){  // ↳ Verarbeitet jedes link aus e.Links
                Check(link!=e.Id&&db.Cards.ContainsKey(link),e.Id+" → "+link);  // ↳ Prüft link!=e.Id&&db.Cards.ContainsKey…
                db.related[e.Id].Add(link);db.related[link].Add(e.Id);  // ↳ Ergänzt link in db.related[e.Id]
            }  // ↳ Ende von Schleife über e.Links
        }  // ↳ Ende von Schleife über db.Cards.Values
        foreach(var e in db.Recipes.Values){  // ↳ Verarbeitet jedes e aus db.Recipes.Values
            var v=e.Cooking!;  // ↳ Initialisiert v mit e.Cooking!
            string customer=e.Links.Single(x=>x.StartsWith("firma.",StringComparison.Ordinal))[6..];  // ↳ Initialisiert customer mit e.Links.Single(x=>x.StartsWith("firma."…
            Check(db.Varieties.ContainsKey(v.Preferred)&&e.Links.Contains(v.Preferred)&&db.Packaging.ContainsKey(e.Pack)&&book.Buyers.ContainsKey(customer)&&!book.Goods.ContainsKey(e.Key),e.Id);  // ↳ Prüft db.Varieties.ContainsKey(v…
            // Die Zutat ist die Frucht der bevorzugten Sorte (sort.json, orchard.fruit). Die Karte verweist auf genau diese Ware.
            string fruit=db.Varieties[v.Preferred].Orchard!.Fruit;  // ↳ Initialisiert fruit mit db.Varieties[v.Preferred].Orchard!.Fruit
            Check(e.Links.Contains("ware."+fruit)&&book.Goods.ContainsKey(fruit),e.Id+" · Zutat "+fruit);  // ↳ Prüft e.Links.Contains("ware."+fruit…
            // Neue Gläser folgen der Wochennachfrage ohne Zufallszug, damit Wetter und Würfe bestehender Höfe gleich bleiben.
            book.Goods.Add(e.Key,new(){Name=e.Name,Input=fruit,Ingredient=book.Goods[fruit].Name,Count=v.Count,Cost=v.Cost,  // ↳ Ergänzt e.Key in book.Goods
                Nights=v.Nights,Base=v.Price,Yield=1,RequiresContainer=true,WeeklyDemand=fruit!="apple"});  // ↳ Setzt Nights auf v.Nights
            var buyer=book.Buyers[customer];buyer.Wants=[..buyer.Wants,e.Key];  // ↳ Initialisiert buyer mit book.Buyers[customer]
        }  // ↳ Ende von Schleife über db.Recipes.Values
        db.Construction=BuildBook.Read(db.Cards);  // ↳ Setzt db.Construction auf BuildBook.Read(db.Cards)
        foreach(var (id,fit) in db.Construction.Fittings){  // ↳ Einbauten aus dem Baubuch sind spielbar und haben eine eigene Probe (BP-021.32).
            var card=db.Cards[id];string hosts=string.Join(" oder ",fit.Hosts.Select(kind=>Valley.AtHouse(kind,Spec.All[kind].Name)));  // ↳ Karte und Hausarten mit Artikel, etwa „an der Regenstation“.
            string proof=Candidate==null?"native/TalTests/FittingTests.cs · ":"";  // ↳ Der Nachweis gilt nur für die eingebetteten Daten, nicht für Entwürfe im Studio.
            bool site=db.Construction.Plans.Values.Any(r=>r.Steps.Any(s=>s.Parts.ContainsKey(id)));  // ↳ Die Karte ist zugleich Baustoff einer Bauphase, etwa der Faltspeicher der Regenstation.
            Live(card,(site?"Baustelle · ":"")+"Einbau "+hosts+(card.Component is {} part?" · "+part.Label:""),proof==""?"":proof+card.Name+" ein- und ausbauen");  // ↳ Ersetzt die Baustellenangabe einer Teilkarte durch den Einbau, Baustoffe behalten sie.
            if(proof!="")foreach(var key in fit.Parts.Keys)  // ↳ Die verwendeten Bauteile sind in derselben Probe gekauft, gebunden und zurückgelegt.
                if(key!=id&&db.Cards[key] is {Evidence:""} used){used.Evidence=proof+card.Name+" ein- und ausbauen · Bauteil "+used.Name;used.Status=[..used.Status,Stages[7]];}  // ↳ Vorhandene Nachweise bleiben unverändert.
        }  // ↳ Ende der Einbauten.
        if(Candidate==null)foreach(var (kind,plan) in db.Construction.Plans)  // ↳ Der Eigenbau jedes Gebäudetyps kauft, liefert und verbaut alle Baustoffe seiner Bauphasen (BP-021.01, HallTests.Make).
            foreach(var key in plan.Counts.Keys)  // ↳ Baustoffe in der Reihenfolge der Bauphasen. Der erste Gebäudetyp mit dem Baustoff gibt den Beleg.
                if(db.Cards[key] is {Evidence:"",Playable:true} part){  // ↳ Belege aus den Einbauten und anderen Proben gehen vor.
                    part.Evidence="native/TalTests/HallTests.cs · Eigenbau "+Spec.All[kind].Name+" · Bauteil "+part.Name;  // ↳ Probedatei, Gebäudetyp und Baustoff wie bei den Einbauten.
                    part.Status=[..part.Status,Stages[7]];  // ↳ Ergänzt nur die Stufe „Getestet“.
                }  // ↳ Ende der Baustoffe eines Bauplans.
        if(Candidate==null)ContentProof.Apply(db,book,plants);  // ↳ Testnachweise aus den Einzelproben gelten nur für den eingebetteten Stand, nicht für Entwürfe im Studio.
        db.index=db.Cards.Values.OrderBy(e=>e.Name,StringComparer.Create(CultureInfo.GetCultureInfo("de-DE"),true)).ToArray();  // ↳ Setzt db.index auf ein Array aus db.Cards.Values.OrderBy(e=>e.Name…
        return db;  // ↳ Liefert db
    }  // ↳ Ende von Load
    static void Live(ContentCard e,string graphic,string evidence=""){  // ↳ Definiert die Aktion Live
        e.Visual=graphic;e.Evidence=evidence;  // ↳ Setzt e.Visual auf graphic
        e.Status=[Stages[1],Stages[3],Stages[4],..graphic==""?Array.Empty<string>():new[]{Stages[5]},Stages[6],  // ↳ Setzt e.Status auf [Stages[1],Stages[3],Stages[4],..graphic=…
            ..evidence==""?Array.Empty<string>():new[]{Stages[7]}];  // ↳ Vervollständigt die Zuweisung an e.Status
    }  // ↳ Ende von Live
    static bool Price(decimal p)=>Euro.Valid(p)&&p is >0 and <=200;  // ↳ Die Preisgrenze für Katalogteile gilt auch für den Speicher.
    internal static bool ValidCooling(CoolingSpec unit)=>  // ↳ Prüft die Betriebsdaten beim Laden und bei der Gegenprobe mit veränderten Werten.
        Price(unit.Price)&&Price(unit.Solar)&&Price(unit.Battery)&&unit.Slots is >=4 and <=40&&  // ↳ Jeder Ausbau benötigt einen eigenen positiven Preis in ganzen Cent.
        Price(unit.Tariff)&&unit.Tariff<=2&&Price(unit.Idle)&&unit.Idle<=4&&Price(unit.Load)&&unit.Load<=1&&  // ↳ Die bisherigen Grenzen für Tarif und Verbrauch bleiben erhalten.
        Price(unit.Peak)&&unit.Peak<=10&&unit.Capacity is >0 and <=10&&unit.Capacity==decimal.Round(unit.Capacity,2);  // ↳ Wie beim Tagesertrag sind bis zu zehn kWh in Hundertsteln zulässig.
    // Prüft ein Rassenprofil beim Laden und bei der Gegenprobe mit veränderten Werten (BP-051.03). Die Kurztexte bleiben einzeln
    // abnehmbar, darum hat jeder eine Mindestlänge. Werte, die eine Art nicht nutzt, sind null.
    internal static bool ValidBreed(string species,BreedSpec breed){  // ↳ species ist huhn, schaf, ziege oder rind.
        bool texts=new[]{breed.Origin,breed.Lineage,breed.Temper,breed.Climate,breed.Range}.All(t=>t.Trim()==t&&t.Length is >=12 and <=90)&&  // ↳ Fünf getrennte Kurztexte des Porträts.
            Regex.IsMatch(breed.Short,"^[A-ZÄÖÜ][a-zäöüß]{3,15}$");  // ↳ Ein Wort als Kurzname im Stall, etwa „Waldziege“.
        bool hen=species=="huhn"&&Price(breed.Male)&&breed.Ration is >=100 and <=750&&breed.Ration%25==0&&breed.Lay is >=1 and <=6&&  // ↳ Henne mit Hahnpreis, Ration im 25-g-Raster und Legetakt.
            breed.Rest is >=1 and <=4&&breed.Water==0&&breed.Dung==0&&breed.Daily==0&&breed.Winter==0;  // ↳ Wasser folgt beim Huhn den Portionen, Mist und Wintermilch gibt es nicht.
        bool grazer=species is "schaf" or "ziege"&&breed.Male==0&&breed.Ration is >=500 and <=6000&&breed.Water is >=1 and <=12&&  // ↳ Weidetier mit Futter und Wasser je Tag.
            breed.Dung is >=100 and <=5000&&breed.Daily is >=10 and <=4000&&breed.Lay==0&&breed.Rest==0&&breed.Winter is >=1 and <=100;  // ↳ Mist, Tagesmenge und Winteranteil in Prozent.
        bool cattle=species=="rind"&&breed.Male==0&&breed.Ration is >=6000 and <=16000&&breed.Water is >=20 and <=48&&  // ↳ Rind an der Weidetränke: zwei Kühe mit Hitzezuschlag passen in 120 l (BP-051.03).
            breed.Dung is >=4000 and <=20000&&breed.Daily is >=1000 and <=20000&&breed.Lay==0&&breed.Rest==0&&breed.Winter is >=1 and <=100;  // ↳ Mist, Milch je Tag und Winteranteil in Prozent.
        bool price=cattle?Euro.Valid(breed.Price)&&breed.Price is >0 and <=2000:Price(breed.Price);  // ↳ Eine Kuh darf bis 2000 € kosten, alle übrigen Tiere bis 200 €.
        return texts&&(hen||grazer||cattle)&&price&&breed.Calm is >=0 and <=10&&breed.Hardy is >=0 and <=10&&breed.Wet is >=0 and <=10;  // ↳ Preis im Rahmen und Wesenswerte bis zehn Punkte.
    }  // ↳ Ende von ValidBreed
    void Configure(ContentGroup g,ContentCard e){  // ↳ Definiert die Aktion Configure
        bool Hue(string s)=>Regex.IsMatch(s,"^[a-f0-9]{6}$");  // ↳ Definiert die lokale Funktion Hue
        bool Port(string t)=>t is "Kat1" or "Kat2" or "Pritsche";  // ↳ Definiert die lokale Funktion Port
        Check(new object?[]{e.Orchard,e.Container,e.Cooking,e.Machine,e.Attachment,e.Cooling,e.Recycling,e.Component,e.Implement,e.Sieve,e.Worms,e.Seed,e.Breed}.Count(p=>p!=null)<=1,e.Id);  // ↳ Höchstens ein Spielprofil je Karte, auch für Sieb, Wurmkiste, Handelssorte und Tierrasse.
        if(e.Implement is {} tool){  // ↳ Führt den Zweig aus, wenn e.Implement is {} tool
            Check(g.Id=="werk"&&Price(tool.Price)&&tool.Grams is >0 and <7000&&tool.Millilitres is >0 and <10000&&  // ↳ Prüft g.Id=="werk"&&Price(tool.Price…
                tool.Percent is >0 and <=75&&tool.Action is "hoe" or "pick" or "sow" or "weed" or "harvest" or "feed" or "plant" or "mount" or "water" or "prune"  // ↳ Bisherige Handgriffe.
                    or "uproot" or "mow" or "cross" or "save_seed" or "nurse" or Valley.GatherWork,e.Id);  // ↳ Nimmt Beetpflege, Mahd, Saatgutgewinnung und Fallobst hinzu.
            Live(e,"Werkzeugregal · "+Valley.Label(tool.Action),  // ↳ Jedes Werkzeug steht im Fachmarktregal und wirkt auf seinen Handgriff.
                Candidate==null?"native/TalTests/ToolTierTests.cs · Kauf, Abholung und Tempo "+e.Name:"");  // ↳ Die Stufenprobe kauft jede eingebettete Karte, Entwürfe im Studio erben den Beleg nicht.
        }  // ↳ Ende von Bedingung e.Implement is {} tool
        if(e.Component is {} part){  // ↳ Führt den Zweig aus, wenn e.Component is {} part
            Check(g.Id is "stoff" or "netz" or "modul"&&part.Valid,"Fachmarktgebinde "+e.Id);  // ↳ Prüft g.Id is "stoff" or "netz" or…
            Live(e,"Baustelle · "+part.Label);  // ↳ Ruft Live auf
        }  // ↳ Ende von Bedingung e.Component is {} part
        if(e.Seed is {} seed){  // ↳ Handelssorte mit festen Erbanlagen (BP-036.04).
            // Nur eine Sorte mit genau einem Verweis auf die Pflanze einer Beetkultur wird kaufbar. Ersatzsaat über
            // eine verwandte Art gibt es nicht (BP-036.02). Samenfeste Sorten sind reinerbig und kennen nur die Stufen 1, 3 und 5.
            string plant=e.Links.Length==1?e.Links[0]:"";  // ↳ Die Sorte verweist ausschließlich auf ihre Pflanze.
            string crop=Valley.Atlas.ByName.TryGetValue(plant,out var profile)&&profile.Ref==plant&&Valley.Content.Crop(profile.Key)?profile.Key:"";  // ↳ Nur Pflanzen mit eigenem Saatprofil im Fachmarkt.
            int[] levels=[seed.Yield,seed.Taste,seed.Pace,seed.Hardiness];  // ↳ Stufen in der Reihenfolge der Merkmale.
            Check(g.Id=="sort"&&crop!=""&&levels.All(x=>x is >=1 and <=5)&&seed.Hybrid==e.Name.EndsWith(" F1",StringComparison.Ordinal)&&  // ↳ F1 im Namen kennzeichnet genau die Hybriden.
                (seed.Hybrid||levels.All(x=>x%2==1))&&(seed.Basis!="")==levels.Any(x=>x!=3)&&seed.Basis.Length<=120&&  // ↳ Jede Abweichung von der Mitte braucht einen Beleg.
                TradeVarieties.TryAdd(e.Id,new(e.Id,e.Name,crop,seed)),e.Id);  // ↳ Jede Sorte erscheint genau einmal.
            e.Dependencies=[plant];  // ↳ Die Saat gehört zur Grundkultur der verknüpften Pflanze.
            Live(e,"PlantBook · "+crop,Candidate==null?"native/TalTests/TradeSeedTests.cs · Kauf, Lieferung und Aussaat "+e.Name:"");  // ↳ Spielbar mit dem Bild der Grundkultur. Nur eingebettete Daten tragen den Testbeleg.
        }  // ↳ Ende der Handelssorte.
        if(e.Breed is {} breed){  // ↳ Tierrasse mit eigenem Profil (BP-051.03).
            // Eine Rasse verweist auf genau eine Tierart mit Spielprofil: das Huhn im Hühnerstall, Schaf, Ziege oder Rind im Offenstall.
            string[] kinds=e.Links.Where(l=>l.StartsWith("tier.",StringComparison.Ordinal)).ToArray();  // ↳ Verweise auf Tierkarten.
            string species=kinds.Length==1?kinds[0][5..]:"";  // ↳ Art der Rasse aus ihrem einzigen Tierverweis.
            Check(g.Id=="rasse"&&ValidBreed(species,breed)&&!Pasture.Breed(e.Key)&&  // ↳ Profil im Rahmen, Schlüssel nie gleich einer Tierart.
                Breeds.TryAdd(e.Key,new(e.Id,e.Key,e.Name,species,breed)),e.Id);  // ↳ Jede Rasse erscheint genau einmal.
            e.Dependencies=[kinds[0],"bau."+(species=="huhn"?"coop":Pasture.Kind),..species=="rind"?new[]{"netz.trog"}:[]];  // ↳ Hühner leben im Hühnerstall, Schafe und Ziegen im Offenstall, Rinder dort an der Weidetränke.
            Live(e,(species=="huhn"?"Flock · ":"Pasture · ")+e.Key);  // ↳ Spielbar im Stall. Den Testbeleg vergibt ContentProof nach der Rassenprobe.
        }  // ↳ Ende der Tierrasse.
        if(e.Recycling is {} bin){  // ↳ Führt den Zweig aus, wenn e.Recycling is {} bin
            Check(e.Id=="mittel.kompost"&&Price(bin.Price)&&bin.Portions is >=2 and <=8&&bin.Capacity>=bin.Portions&&  // ↳ Prüft e.Id=="mittel.kompost"&&Price…
                bin.Capacity<=32&&bin.Water is >=1 and <=8&&bin.Maturity is >=2 and <=28&&  // ↳ Verknüpft die Teilausdrücke mit <=
                bin.Fines is >=1000 and <=20000&&bin.Wood>=100&&bin.Wood*2<=bin.Fines&&bin.Fines<=Valley.CartLimit&&  // ↳ Ein reifer Ansatz passt in eine leere Karre, Holz höchstens halb so viel wie Feinanteil.
                e.Links.Contains("bau.hut")&&e.Links.Contains("netz.well"),e.Id);  // ↳ Sucht "bau.hut" in e.Links
            e.Dependencies=["bau.hut","netz.well"];  // ↳ Setzt e.Dependencies auf ["bau.hut","netz.well"]
            Live(e,"Recycling · Komposter");  // ↳ Ruft Live auf
        }else if(e.Sieve is {} sieve){  // ↳ Durchwurfsieb für die Kompostecke
            Check(e.Id=="werk.sieb"&&Price(sieve.Price)&&sieve.Mesh is >=5 and <=30&&e.Links.Contains("mittel.kompost"),e.Id);  // ↳ Preis, Maschenweite und Bezug zum Kompost
            e.Dependencies=["mittel.kompost"];  // ↳ Das Sieb wird am Komposter gekauft.
            Live(e,"Recycling · Durchwurfsieb über der Schubkarre");  // ↳ Im Spiel als Zubehör des Komposters
        }else if(e.Worms is {} worms){  // ↳ Wurmkiste für die Kompostecke
            Check(e.Id=="modul.wurm"&&Price(worms.Price)&&worms.Worms is >=250 and <=4000&&worms.Appetite is >=50 and <=1000&&  // ↳ Preis, Besatz und Tagesration
                worms.Residue is >=100 and <=2000&&worms.Humus is >=10 and <=60&&worms.Portion is >=250 and <=4000&&  // ↳ Gramm je Rest, Humusanteil und Gramm je Gabe
                e.Links.Contains("mittel.kompost")&&e.Links.Contains("wild.wurm"),e.Id);  // ↳ Bezug zu Kompost und Regenwurm
            e.Dependencies=["mittel.kompost"];  // ↳ Die Würmer fressen aus der Sammelbox des Komposters.
            Live(e,"Recycling · Wurmkiste am Komposter");  // ↳ Im Spiel neben dem Komposter
        }else if(e.Cooling is {} unit){  // ↳ Ende von Bedingung e.Recycling is {} bin
            Check(e.Id=="modul.kalt"&&ValidCooling(unit)&&e.Links.Contains("bau.shed")&&  // ↳ Nur die Kühlzelle liefert das gemeinsame Betriebsprofil.
                e.Links.Contains("netz.pv")&&e.Links.Contains("netz.akku"),e.Id);  // ↳ Beide Ausbauten müssen vom Schuppenmodul aus erreichbar sein.
            e.Dependencies=["bau.shed"];  // ↳ Setzt e.Dependencies auf ["bau.shed"]
            Live(e,"Refrigeration · Verdichter");  // ↳ Ruft Live auf
        }else if(e.Orchard is {} a){  // ↳ Ende von Bedingung e.Cooling is {} unit
            // Jede Sorte verweist auf das Anbauprofil ihrer Frucht (FL-004 beim Apfel) und auf den veredelten Jungbaum.
            string plant=Valley.TreeFruitKey(a.Fruit)&&Valley.Atlas.Profiles.TryGetValue(a.Fruit,out var tree)?tree.Ref:"";  // ↳ Initialisiert plant mit je nach Valley.TreeFruitKey(a… entweder tree.Ref oder ""
            Check(g.Id=="sort"&&plant!=""&&e.Links.Contains(plant)&&e.Links.Contains("saat.jungapfel")&&Price(a.Price)&&a.First is >=6 and <=60&&  // ↳ Prüft g.Id=="sort"&&plant!=""&&e.Links…
                a.Interval is >=3 and <=30&&a.Alone>0&&a.Alone<=6&&a.Bonus is >=1 and <=5&&a.Alone+a.Bonus<=6&&a.Keep is >=1 and <=90&&  // ↳ Ergänzt die Argumente von Check
                a.Season is >=0 and <=2&&a.Group is >=1 and <=7&&a.Crown is >=0.6 and <=1.3&&Hue(a.Color)&&Varieties.TryAdd(e.Id,e),e.Id);  // ↳ Ergänzt die Argumente von Check
            e.Dependencies=[plant,"saat.jungapfel"];Live(e,"OrchardTree · "+a.Color);  // ↳ Setzt e.Dependencies auf [plant,"saat.jungapfel"]
        }else if(e.Container is {} p){  // ↳ Ende von Bedingung e.Orchard is {} a
            Check(g.Id=="pack"&&e.Links.Contains("stoff.glas")&&p.Ml is >=50 and <=5000&&Price(p.Price)&&Packaging.TryAdd(e.Id,e),e.Id);  // ↳ Prüft g.Id=="pack"&&e.Links.Contains…
            e.Dependencies=["stoff.glas"];Live(e,"JarIcon · "+p.Ml+" ml");  // ↳ Setzt e.Dependencies auf ["stoff.glas"]
        }else if(e.Cooking is {} c){  // ↳ Ende von Bedingung e.Container is {} p
            Check(g.Id=="rezept"&&e.Links.Count(k=>k.StartsWith("ware.",StringComparison.Ordinal))==1&&e.Links.Contains("bau.kitchen")&&e.Links.Count(k=>k.StartsWith("pack."))==1&&  // ↳ Prüft g.Id=="rezept"&&e.Links.Count(k…
                e.Links.Count(k=>k.StartsWith("firma."))==1&&c.Count is >=1 and <=6&&c.Nights is >=1 and <=14&&c.Keep is >=1 and <=90&&  // ↳ Verknüpft die Teilausdrücke mit ==
                Price(c.Cost)&&Price(c.Price)&&Hue(c.Color)&&Recipes.TryAdd(e.Key,e),e.Id);  // ↳ Ruft Price mit c.Cost auf
            e.Dependencies=e.Links;Live(e,"JarIcon · "+c.Color);  // ↳ Setzt e.Dependencies auf e.Links
        }else if(e.Machine is {} m){  // ↳ Ende von Bedingung e.Cooking is {} c
            Check(g.Id=="motor"&&m.Year is >=1900 and <=2100&&m.Kw is >0 and <=1000&&m.Drive is "Diesel" or "Strom"&&  // ↳ Prüft g.Id=="motor"&&m.Year is >=1900…
                m.Capacity is >0 and <=5000&&m.Rate is >=0.01 and <=1000&&m.Interval is >=1 and <=10000&&m.Price>0&&Euro.Valid(m.Price)&&  // ↳ Ergänzt die Argumente von Check
                m.Width is >=0.3 and <=10&&Port(m.Hitch),e.Id);  // ↳ Ergänzt die Argumente von Check
            e.Status=[Stages[1],Stages[3]];  // ↳ Setzt e.Status auf [Stages[1],Stages[3]]
        }else if(e.Attachment is {} t){  // ↳ Ende von Bedingung e.Machine is {} m
            Check(g.Id=="geraet"&&t.Width is >=0.2 and <=30&&Port(t.Hitch)&&t.Kw is >0 and <=1000&&t.Price>0&&Euro.Valid(t.Price),e.Id);  // ↳ Prüft g.Id=="geraet"&&t.Width is >=0.2…
            e.Status=[Stages[1],Stages[3]];  // ↳ Setzt e.Status auf [Stages[1],Stages[3]]
        }  // ↳ Ende von Bedingung e.Attachment is {} t
    }  // ↳ Ende von Configure
    void Project(Catalog book,PlantAtlas plants){  // ↳ Definiert die Aktion Project
        void Add(string group,string id,string name,string section,string description,string[] links,string visual="",string source="spiel",bool play=true){  // ↳ Definiert die lokale Funktion Add
            var e=new ContentCard(id,name,section,links,source,description);  // ↳ Initialisiert e mit ein neues Objekt vom Typ ContentCard
            if(play)Live(e,visual);  // ↳ Ruft Live auf, falls play
            Groups[group].Entries.Add(e);  // ↳ Ergänzt e in Groups[group].Entries
        }  // ↳ Ende von Add
        foreach(var f in plants.Names.Values){  // ↳ Verarbeitet jedes f aus plants.Names.Values
            var g=f.Taxon.Group switch{"Flechte"=>"flechte","Pilz"=>"pilz",_=>"flora"};  // ↳ Initialisiert g mit den passenden Fall für f.Taxon.Group
            var p=plants.ByName.GetValueOrDefault(f.Id);  // ↳ Initialisiert p mit plants.ByName.GetValueOrDefault(f.Id)
            var pot=Valley.Pots.GetValueOrDefault(f.Id);  // ↳ Eine Art aus dem Gartencenter ist auch ohne Anbauprofil als Kübelpflanze im Spiel.
            Add(g,f.Id,f.Name,f.Rank,string.Join(" · ",new[]{f.Taxon.Latin,f.Taxon.Family,f.Aliases,f.Hint,f.Warning,p?.Guidance,  // ↳ Ruft Add auf
                pot==null?null:"Kübelpflanze im Gartencenter"}.Where(s=>!string.IsNullOrEmpty(s))),  // ↳ Macht die Kübelpflanze über die Suche nach „Kübel“ auffindbar.
                p==null?[]:["ware."+p.Key],p!=null?"PlantBook · "+p.Key:pot!=null?$"Kübel · {pot.Form} · {pot.Height} cm":"",  // ↳ Das Anbauprofil hat Vorrang. Sonst zeigt der Kübel die Pflanze im Garten.
                string.Join(',',f.Evidence.Split(',').Select(k=>"flora:"+k)),p!=null||pot!=null);  // ↳ Spielbar sind Arten mit Anbauprofil oder Kübel. Reine Lexikoneinträge bleiben Katalog.
        }  // ↳ Ende von Schleife über plants.Names.Values
        foreach(var (k,v) in book.Goods){  // ↳ Setzt Project fort
            if(Apiary.IsGood(k)){  // ↳ Honig, Wachs und Stabkerze haben schon eigene Katalogkarten (ware.json) mit Beschreibung und Verweisen.
                Live(Groups["ware"].Entries.Single(e=>e.Id=="ware."+k),"Apiary · "+k,"native/TalTests/ApiaryTests.cs · "+v.Name);  // ↳ Die vorhandene Karte wird spielbar und belegt, keine zweite Karte.
                continue;  // ↳ Weiter mit der nächsten Ware.
            }  // ↳ Ende der Imkereiwaren.
            string[] links=plants.Profiles.TryGetValue(k,out var p)?[p.Ref]:book.Recipe(k)?["rezept."+k]:k=="egg"?["tier.huhn"]:k==Valley.Wildflower?["ware.bund"]:Outskirts.Find(k) is {} wild?[wild.Ref]:["tier."+k];  // ↳ Waren aus dem Umland verweisen auf ihre Art im Pflanzenbuch oder auf ihre Tierkarte (BP-093.01).
            if(Pasture.IsGood(k)){  // ↳ Wolle, Garn, Milch und Käse haben schon eigene Katalogkarten (ware.json) mit Beschreibung und Verweisen.
                Live(Groups["ware"].Entries.Single(e=>e.Id=="ware."+k),"Pasture · "+k,k==Pasture.CowMilk?"":"native/TalTests/PastureTests.cs · "+v.Name);  // ↳ Die vorhandene Karte wird spielbar und belegt, keine zweite Karte. Den Beleg der Kuhmilch vergibt ContentProof nach der Rassenprobe.
                continue;  // ↳ Weiter mit der nächsten Ware.
            }  // ↳ Ende der Waren der Weidetiere.
            if(Smokery.Find(k) is {} smoked){  // ↳ Räucherfisch aus der Räucherkammer (BP-047.13) verweist auf den Bau und den frischen Fisch.
                Add("ware","ware."+k,v.Name,"Räucherware",Euro.Show(v.Base)+" Grundpreis. "+v.Note,["bau."+Smokery.Kind,"tier."+smoked.Fish],"Smokery · "+k);  // ↳ Eigene Rubrik statt Frischware.
                continue;  // ↳ Weder Saatgut noch Rezept.
            }  // ↳ Ende der Räucherware.
            Add("ware","ware."+k,v.Name,book.Recipe(k)?"Küchenware":"Frischware",Euro.Show(v.Base)+" Grundpreis. "+v.Note,links,"Waren · "+k);  // ↳ Ruft Add auf
            if(book.Crop(k))Add("saat","saat."+k,v.Name+" · Saatgut","Saatportion",Euro.Show(v.Seed)+" je Portion. "+p!.Guidance,[p.Ref,"ware."+k],"PlantBook · "+k);  // ↳ Ruft Add auf, falls book.Crop(k)
            if(book.Recipe(k))Add("rezept","rezept."+k,v.Name,"Grundrezept",$"{v.Count} × {v.Ingredient} + 2 l Wasser. {v.Nights} {(v.Nights==1?"Nacht":"Nächte")}. {Euro.Show(v.Cost)}.",["bau.kitchen","ware."+v.Input],"JarIcon · "+k);  // ↳ Grundrezept der Hofküche mit Zutat, Wasser, Nächten in Einzahl oder Mehrzahl und Kosten.
        }  // ↳ Ende von Project
        foreach(var r in Recipes.Values)  // ↳ Verarbeitet jedes r aus Recipes.Values
            Add("ware","ware."+r.Key,r.Name,"Küchenware",Euro.Show(r.Cooking!.Price)+" Grundpreis. "+r.Cooking.Keep+" Tage ab Fertigstellung.",[r.Id],r.Visual);  // ↳ Ruft Add auf
        foreach(var (k,v) in Spec.All){  // ↳ Setzt Project fort
            if(ChairFinish.Linked(k)||k==Valley.HouseKind)continue;  // ↳ Bewegliche Terrassenteile erhalten keinen weiteren Kauf oder Bauplan im Katalog, das Eigenheim entsteht im Hausbau.
            if(k==Pasture.Kind){Live(Groups["bau"].Entries.Single(e=>e.Id=="bau."+k),"WorldView · "+k,"native/TalTests/PastureTests.cs · Offenstall");continue;}  // ↳ Die vorhandene Karte Offenstall wird spielbar, keine zweite Bauplankarte.
            string id=SpecCard(k),g=id[..id.IndexOf('.')];  // ↳ Kartenkennung und Gruppe aus derselben Zuordnung wie im Testnachweis.
            Add(g,id,v.Name,Valley.Plannable(k)?"Planbar":"Weltobjekt",v.Benefit+(v.Price>0?" Grundpreis "+Euro.Show(v.Price):""),  // ↳ Baupläne, Bienenstand und Offenstall gelten als planbar, übrige Bauten als Weltobjekt.
                k=="apple"?["FL-004"]:k==Smokery.Kind?[..Smokery.Goods.Select(g=>"ware."+g.Key)]:[], "WorldView · "+k,play:k is not ("border" or "lantern"));  // ↳ Der Apfelbaum verweist auf seine Art, die Räucherkammer auf ihre vier Räucherwaren (BP-047.13).
        }  // ↳ Ende von Project
        // Kübelpflanzen aus dem Gartencenter (Gartencenter.json, BP-018): Jede Pflanze ist eine eigene Dekorkarte mit Verweis
        // auf ihre Art. Größe, Kübel, Grundpreis und Verkaufszeit stammen aus denselben Daten wie das Angebot im Fachmarkt.
        foreach(var (key,pot) in Valley.Pots){  // ↳ Folgt der Reihenfolge im Gartencenter.
            Add("dekor","dekor."+key,plants.Names[key].Name+" im Kübel",pot.Section.ToString(),  // ↳ Der Name grenzt den Kübel von der Pflanzenart im Pflanzenbuch ab.
                $"{pot.Height} cm hoch im {pot.Litres}-l-Kübel. Grundpreis {Euro.Show(pot.Price)} im Gartencenter, angeboten {Valley.OfferTime(pot.Section)}. "+  // ↳ Dieselben Werte wie im Fachmarkt und im Hofatlas.
                "Zur Gestaltung ohne Ernte. Der Kübel lässt sich umstellen und ins Lager zurückholen.",[key],$"Kübel · {pot.Form} · {pot.Height} cm");  // ↳ Verweist auf die Art und beschreibt das Modell im Garten.
        }  // ↳ Ende der Kübelpflanzen.
        foreach(var p in Fishery.Species)Add("tier","tier."+p.Key,p.Name,"Fisch",p.Latin+" · Besatz "+Euro.Show(p.StockPrice),["bau.pond","ware."+p.Key],"Fishery · "+p.Key);  // ↳ Verarbeitet jedes p aus Fishery.Species
        foreach(var w in Outskirts.Goods.Where(w=>w.Ref.StartsWith("tier.",StringComparison.Ordinal)))Add("tier",w.Ref,w.Name,"Wildfisch",w.Latin+" · Wildfang "+(w.Family=="Seefische"?"im Auensee":"im Talbach")+" mit Tageskarte",["ware."+w.Key],"Outskirts · "+w.Key);  // ↳ Bachforelle und Flussbarsch aus dem Umland (BP-093.01), seit BP-047.14 auch Bachsaibling, Äsche und die Fische des Auensees.
        foreach(var (k,v) in book.Buyers)Add("firma","firma."+k,v.Name,"Abnehmer",v.Story,v.Wants.Select(s=>"ware."+s).ToArray());  // ↳ Setzt Project fort
        foreach(var (group,id,view) in new[]{("netz","netz.pv","Refrigeration · Solardach"),("dienst","dienst.runde","Route · Transport")}){  // ↳ Setzt Project fort
            Live(Groups[group].Entries.Single(x=>x.Id==id),view);  // ↳ Ruft Live auf
        }  // ↳ Ende von Project
        var grid=Groups["netz"].Entries;  // ↳ Die vorhandenen Stromkarten bleiben unter ihren bisherigen Kennungen erreichbar.
        Check(grid.Single(e=>e.Id=="netz.pv").Links.Contains("netz.akku"),"Speicherverweis am Solardach fehlt");  // ↳ Die Karte des Erzeugers führt direkt zu seinem optionalen Ausbau.
        var battery=grid.Single(e=>e.Id=="netz.akku");  // ↳ Den Speicher weder als zweite Kühlzelle noch als loses Handelsgebinde anlegen.
        Check(!battery.Playable,battery.Id);  // ↳ Eine zusätzliche Spielfunktion auf derselben Karte würde den Geräteeintrag überschreiben.
        battery.Dependencies=["modul.kalt","netz.pv"];  // ↳ Erst die Kühlzelle mit eigenem Solardach kann einen Speicher aufnehmen.
        Live(battery,"Refrigeration · Batteriespeicher");  // ↳ Der Einbau erfolgt in der Kühltechnik am Schuppen.
        var frost=Groups["schaden"].Entries.Single(e=>e.Id=="schaden.frost");  // ↳ Die vorhandene Schadenskarte führt zum tatsächlichen Blütenverlust.
        Live(frost,"Spätfrost · Blüten",Candidate==null?"native/TalTests/FrostTests.cs · Blossoms":"");  // ↳ Ein externer Prüfkatalog erbt keinen Nachweis des eingebetteten Bestands.
        Live(Groups["tier"].Entries.Single(e=>e.Id=="tier.huhn"),"Flock · coop");  // ↳ Ruft Live auf
        Live(Groups["tier"].Entries.Single(e=>e.Id=="tier.biene"),"Apiary · hive","native/TalTests/ApiaryTests.cs · Bienenvolk");  // ↳ Das Bienenvolk lebt am Bienenstand (BP-052.01).
        Live(Groups["rezept"].Entries.Single(e=>e.Id=="rezept.kerze"),"Apiary · bee_candle","native/TalTests/ApiaryTests.cs · Kerzen ziehen");  // ↳ Kerzen zieht die Hofperson am Bienenstand aus eigenem Wachs.
        Live(Groups["werk"].Entries.Single(e=>e.Id=="werk.angel"),"Fishery · rod");  // ↳ Ruft Live auf
        Live(Groups["saat"].Entries.Single(e=>e.Id=="saat.jungapfel"),"OrchardTree");  // ↳ Ruft Live auf
        Live(Groups["ware"].Entries.Single(e=>e.Id=="ware.bund"),"Floristry · "+Valley.Wildflower);  // ↳ Der Wiesenstrauß entsteht aus eigenen Wiesenblumen (BP-035.04, Wildflowers.cs).
        foreach(var (group,id,what) in new[]{("tier","tier.schaf","Hausschaf"),("tier","tier.ziege","Hausziege"),("mittel","mittel.heu","Heuboden"),  // ↳ Weidetiere, Heu und die Verarbeitung im Landhaus (BP-052.02, 052.04, 054.01).
            ("rezept","rezept.garn","Wolle spinnen"),("rezept","rezept.kaese","Frischkäse herstellen"),("rezept","rezept.joghurt","Joghurt ansetzen")})  // ↳ Spinnen, Käsen und Joghurt sind Arbeiten im Landhaus, keine Rezepte der Einkochküche.
            Live(Groups[group].Entries.Single(e=>e.Id==id),"Pasture · "+id,"native/TalTests/PastureTests.cs · "+what);  // ↳ Die Karten zeigen jetzt die Spielfunktion samt Probe.
        var cattle=Groups["tier"].Entries.Single(e=>e.Id=="tier.rind");  // ↳ Das Hausrind lebt im Offenstall an der Weidetränke (BP-051.03).
        cattle.Dependencies=["bau."+Pasture.Kind,"netz.trog"];  // ↳ Ohne Stall und Weidetränke kein Rind.
        Live(cattle,"Pasture · tier.rind");  // ↳ Spielbar im Offenstall. Den Testbeleg vergibt ContentProof nach der Rassenprobe.
        var trough=Groups["netz"].Entries.Single(e=>e.Id=="netz.trog");  // ↳ Die vorhandene Karte Weidetränke.
        trough.Dependencies=["bau."+Pasture.Kind];  // ↳ Die Weidetränke steht immer an einem Offenstall.
        Live(trough,"Pasture · pas_trough");  // ↳ Bau am Offenstall mit Schwimmerventil am Brunnen, belegt durch dieselbe Probe.
    }  // ↳ Ende von Project
    // Kartenkennung eines Bautyps: Wasser und Wege stehen im Netz, Gestaltung bei der Dekoration, alles Übrige bei den Bauten.
    public static string SpecCard(string kind)=>(kind switch{"pump" or "well" or "path" or "lantern"=>"netz",  // ↳ Pumpe, Brunnen, Weg und Straßenleuchte.
        "terrace" or "border" or "wood" or "lamp" or "fence"=>"dekor",_=>"bau"})+"."+kind;  // ↳ Terrasse, Beetrand, Baum, Leuchte und Zaun, sonst Bau.
    public IEnumerable<string> Related(string id)=>related[id].Distinct();  // ↳ Related liefert related[id].Distinct()
    public IEnumerable<ContentCard> Search(string query,string group="",bool playable=false){  // ↳ Definiert Search mit Rückgabetyp IEnumerable<ContentCard>
        var words=Normal(query.Trim()).Split(' ',StringSplitOptions.RemoveEmptyEntries);  // ↳ Initialisiert words mit Normal(query.Trim()).Split(' '…
        foreach(var e in index){  // ↳ Verarbeitet jedes e aus index
            if(group!=""&&e.Category!=group||playable&&!e.Playable)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls group!=""&&e.Category!…
            bool hit=true;  // ↳ Initialisiert hit mit true
            foreach(string word in words)if(!e.Search.Contains(word,StringComparison.Ordinal)){hit=false;break;}  // ↳ Verarbeitet jedes word aus words
            if(hit)yield return e;  // ↳ Gibt e als nächsten Wert aus, falls hit
        }  // ↳ Ende von Schleife über index
    }  // ↳ Ende von Search
    public MotorEstimate Estimate(string id,decimal rate){  // ↳ Definiert Estimate mit Rückgabetyp MotorEstimate
        if(rate is <0 or >1000||!Euro.Valid(rate)||Cards[id].Machine is not {} m)throw new ArgumentException(id);  // ↳ Lehnt die Eingabe mit ArgumentException ab, falls rate is <0 or >1000||!Euro.Valid(rate…
        return new(Groups["geraet"].Entries.Where(t=>t.Attachment is {} a&&a.Hitch==m.Hitch&&a.Kw<=m.Kw).Select(e=>e.Id).ToArray(),  // ↳ Liefert eine neue Instanz mit (Groups["geraet"].Entries.Where(t=>t…
            m.Capacity/m.Rate,Euro.Round(Decimals.From(m.Rate)*rate));  // ↳ Übergibt m.Capacity/m.Rate
    }  // ↳ Ende von Estimate
}  // ↳ Ende von BloomContent
