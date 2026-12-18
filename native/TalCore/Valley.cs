using System.Text.Json.Serialization;
using Bloom;
using static Bloom.Result;
namespace Tal;

public sealed record Spec(string Name,int Width,int Depth,decimal Price,string Benefit)
{
    public static readonly Dictionary<string,Spec> All = new(){
        ["pot"]=new("Pflanzkübel",1,1,0,"Freie Gartengestaltung. Der Kübel lässt sich umstellen oder ins Lager zurückholen."),
        ["wood"]=new("Laubbaum",1,1,0,"Ein heimischer Baum. Auf eigenem Grund kannst du ihn entfernen."),
        ["apple"]=new("Apfelbaum",1,1,24,"Benötigt Wasser und 4 m Abstand. Zweiter Baum in 8 m Nähe erhöht den Ertrag."),
        ["hut"]=new("Landhaus",6,5,0,"Dein Zuhause. Mit G kannst du deinen Hof um Nachbarflächen erweitern."),
        ["well"]=new("Brunnen",2,2,0,"Hier füllst du deine Gießkanne auf."),
        ["house"]=new("Wohnhaus",6,6,0,"Die Bewohner kaufen frische Waren auf dem Markt."),
        ["inn"]=new("Gasthaus",8,6,0,"Treffpunkt der Einheimischen am Dorfplatz."),
        ["border"]=new("Gemeindebeet",1,1,0,"Stauden und Sträucher am Dorfplatz. Die Gemeinde pflegt die Bepflanzung."),
        ["lantern"]=new("Straßenleuchte",1,1,0,"Schaltet sich bei Dämmerung ein. Die Gemeinde betreibt die Beleuchtung unabhängig von deinem Hof."),
        ["market"]=new("Dorfmarkt",5,3,0,"Verkauf zum Tagespreis mit persönlicher Übergabe."),
        ["bed"]=new("Gartenbeet",2,2,0,"Eine Saatportion für 4 m²."),
        ["path"]=new("Kiesweg",1,1,1,"2,45 statt 1,50 m/s. Auch die Wegwahl berücksichtigt den Belag."),
        ["fence"]=new("Holzzaun",1,1,2,"Begrenzt Wege. Eingänge müssen begehbar bleiben."),
        ["lamp"]=new("Hofleuchte",1,1,14,"Bei Dämmerung aktiv. Über Licht steuerbar."),
        ["stand"]=new("Hofstand",3,2,68,"Dorfbewohner holen Ware bei dir ab. 10 % Preisaufschlag."),
        ["shed"]=new("Geräteschuppen",4,3,85,"Erweitert dein Lager um 40 Plätze."),
        ["pump"]=new("Regenstation",2,2,110,"Regentonne, Bodenfühler und Bewässerung im 6-m-Radius."),
        ["lake"]=new("Dorfsee",5,6,0,"Am Steg darfst du mit einer Angel bis zu zwei Fische pro Tag entnehmen."),
        ["pond"]=new("Fischteich",5,4,82.50m,"Freie Ausrichtung. Leerer Folienteich mit Erstfüllung vom Teichbauer. Besatz separat."),
        ["coop"]=new("Hühnerstall",6,5,96,"Ein Stall mit Auslauf für sechs Tiere. Hühner kaufst du separat."),
        ["kitchen"]=new("Einkochküche",5,4,124,"Früchte, Gemüse und Fisch haltbar machen. Ein Herd mit drei Plätzen."),
        ["terrace"]=new("Gartenterrasse",4,3,48,"Pflaster, Sitzgruppe, Schirm und Staudenbeet als Einheit. Der Platz bleibt für Möbel reserviert. Frei drehbar und versetzbar."),
        ["glass"]=new("Gewächshaus",5,4,138,"Ein Tag Vorsprung. Unter Glas ist auch bei Regen Bewässerung nötig.")
    };
    public static readonly string[] Buildable=["path","fence","lamp","stand","shed","pump","glass","apple","coop","kitchen","pond","terrace"];
}
public sealed partial record Site(int Id,string Kind,Cell At,int Dir,int Owner)
{
    // Zero denotes a legacy site or the founding day. New work is
    // stamped by the simulation, never by a draft supplied by the UI.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int BuiltDay {get;init;}
    public int StandingDays(int day)=>Math.Max(0,day-Math.Max(1,BuiltDay));
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Extension {get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public bool Pavers {get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public bool Raised {get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public BedOutline? Form {get;init;}
    [JsonIgnore] public double Area=>Form?.Area??W*D;
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string? Cultivar {get;init;}
    public int Bays=>1+Extension;
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Basin {get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string? BuildAs {get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string? Display {get;init;}
    [JsonIgnore] internal string Outline=>BuildAs??Kind;
    public bool ValidBays=>(Form==null||Kind=="bed"&&Owner==0&&Dir==0&&Form.Problem==""&&At==Form.Anchor)&&(!Raised||Kind=="bed")&&(Kind=="pot"?Display!=null&&Valley.Potted(Display):Display==null)&&(Kind=="yard"?BuildAs!=null&&Valley.HasAssembly(BuildAs):BuildAs==null)&&(Cultivar==null||Kind=="apple"&&Dir==0&&Valley.Library.Varieties.ContainsKey(Cultivar))&&(Basin==0||Kind=="lake"&&Basin is 1 or 2)&&FitsStyle(Outline,Skew,ExtraRows)&&(!Pavers||Kind=="path")&&(Extension==0||Outline is "shed" or "pond"&&Extension is 1 or 2);
    public decimal Price=>Cultivar is {} key&&Valley.Library.Varieties.TryGetValue(key,out var card)?card.Orchard!.Price:Pavers?3:Spec.Price*Modules;
    public Spec Spec=>Display!=null?Spec.All["pot"] with{Name=Valley.Atlas.Names[Display].Name}:BuildAs==null?Spec.All[Kind]:Valley.SiteSpec(BuildAs);
    public int W=>Dir%2==0?Width:Depth;
    public int D=>Dir%2==0?Depth:Width;
    public double X=>Form?.Centre.X??At.X+(Angled?.5:W*.5);
    public double Z=>Form?.Centre.Y??At.Z+(Angled?.5:D*.5);
    public bool Solid=>Kind is not ("path" or "bed");
    public bool Grows=>Kind is "bed" or "glass";
    public bool Entrance=>Kind is not ("path" or "fence" or "lamp" or "wood" or "border" or "lantern");
    public Cell Door=>!Solid?At:Angled?Shape.Approach(Kind=="pond"?0:-Extension*Spec.Width*.5):Extension==0||Kind=="pond"?Dir switch {
        0=>At.Offset(W/2,D),1=>At.Offset(-1,D/2),2=>At.Offset(W/2,-1),_=>At.Offset(W,D/2)}:Dir switch {
        0=>At.Offset(Spec.Width/2,D),1=>At.Offset(-1,Spec.Width/2),2=>At.Offset(W-Spec.Width/2-1,-1),_=>At.Offset(W,D-Spec.Width/2-1)};
    public IEnumerable<Cell> Cells(){
        if(Form!=null){foreach(var c in Form.Cells)yield return c;yield break;}
        if(Angled){foreach(var cell in Shape.Touched())yield return cell;yield break;}
        for(int z=0;z<D;z++)for(int x=0;x<W;x++)yield return At.Offset(x,z);
    }
    public bool Has(Cell c)=>Form!=null?Form.Cells.Contains(c):Angled?Shape.Overlaps(c):c.X>=At.X&&c.Z>=At.Z&&c.X<At.X+W&&c.Z<At.Z+D;
}
public sealed record Parcel(Cell Key,decimal Price,int Owner);
public sealed record Lot(int Id,string K,int Q,int N,int Day,int Until){
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string? Cultivar {get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Source {get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Parent {get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Store {get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Cooling {get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public List<Ingredient>? Inputs {get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int HeldSince {get;init;}
    // Seed line of a harvested lot (0 = trade seed). Heritable traits are read from the breeding book.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Line {get;init;}
    [JsonIgnore] public int Origin=>Parent==0?Id:Parent;
}
public sealed class State
{
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public ContainerStock? Packs;
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public RetailLedger? Retail;
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull),JsonConverter(typeof(SortedNumbers))] public HashSet<int>? Disconnected;
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public Logistics? Flow;
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public Financing? Finance;
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public Upkeep? Upkeep;
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public SupplyDeal? Deal;
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public CropCover? Cover;
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public HouseholdBook? Budgets;
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public InspectionBook? Inspections;
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public Guidance? Guide;
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public IntelligenceBook? Intelligence;
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public Chronicle? Chronicle;
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public StaffBook? Staff;
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public CostBook? Books;
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public RuleBook? Rules;
    public int Version=2;
    public uint Seed;
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int VillageEdition;
    public string Name="Mila",Village="";
    public bool Male,Lights=true;
    public Farm Farm=new();
    public Irrigation Water=new();
    public List<Zone> Zones=[];
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public List<Blueprint>? Plans;
    public List<FruitTree> Trees=[];
    public int Fallen;
    public List<Site> Sites=[];
    public List<Parcel> Land=[];
    public List<Lot> Lots=[];
    public List<Agent> People=[];
    public int Shifts,Trips,Spoiled;
    public double Distance;
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public Condition Body;
    public List<string> Journal=[];
    public List<Flock> Flocks=[];
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public Fishery? Fishery;
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public GardenDiary? Diary;
    public List<Workshop> Workshops=[];
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public bool Barrow;
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public List<int>? Payload;
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public Relief? Terrain;
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public EarthPlan? Earth;
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public DryLedger? Dry;
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public WetLedger? Wet;
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public FrostLedger? Frost;
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public HeatLedger? Heat;
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public DownpourLedger? Downpour;
}
public sealed partial class Valley
{
    public State S {get;}
    public Farm F=>S.Farm;
    public Game Game {get;}
    public WayMap Map {get;private set;}
    public int Revision {get;private set;}
    public Agent Player=>S.People[0];
    public Agent Helper=>S.People[1];
    public IEnumerable<Agent> Buyers=>S.People.Skip(2);
    public Site Market=>S.Sites.First(x=>x.Kind=="market");
    public Site Home=>S.Sites.First(x=>x.Kind=="hut");
    public Site Well=>S.Sites.First(x=>x.Kind=="well");
    public Site? Pump=>S.Sites.Find(x=>x.Kind=="pump");
    public int Stock=>F.Used(false)+F.Used(true);
    public int Capacity=>F.Capacity(true)+F.Capacity(false);
    public bool Busy=>Player.Jobs.Count+Helper.Jobs.Count>0;
    public string Message{get;private set;}="";
    public int Signals{get;private set;}
    public void Say(string text,bool record=false){
        Signals++;
        Message=text.Replace("Münzen","€").Replace("Mit M zum Markt.","Im Handel nachkaufen.");
        if(!record)return;
        S.Journal.Insert(0,$"Tag {F.Day}  ·  {Message}");
        if(S.Journal.Count>60)S.Journal.RemoveAt(60);
    }
    public static Cell Plot(Cell c)=>new((c.X+36)/24-1,(c.Z+36)/24-1);
    public Parcel? Land(Cell c)=>c.Inside?S.Land.Find(p=>p.Key==Plot(c)):null;
    public Site? At(Cell c)=>S.Sites.Find(x=>x.Has(c));
    public Site? By(int id)=>S.Sites.Find(x=>x.Id==id);
    public string Owner(int who)=>who switch{0=>S.Name, -1=>"Zu verkaufen", 1=>"Gemeinde "+S.Village,_=>Buyers.First(a=>a.Id==who).Name};
    public static double Range(Site a,Site b)=>Math.Sqrt(Math.Pow(a.X-b.X,2)+Math.Pow(a.Z-b.Z,2));
    public static Valley Create(uint seed,string name="Mila",bool male=false)=>Populate(seed,name,male,1,true);
    static uint VillageDraw(uint rng)=>unchecked(rng*1664525u+1013904223u);
    public static int VillageTurn(uint seed)=>(int)(VillageDraw(VillageDraw(seed))>>30);
    internal static Valley Populate(uint seed,string name,bool male,int edition,bool lake=false){
        uint rng=seed;
        int Draw(int max){rng=VillageDraw(rng);return (int)((ulong)rng*(uint)max>>32);}
        string[] names=["Lindenau","Brückfeld","Auengrund","Wiesenried","Talbach","Seeburg","Erlenau","Hainrode"];
        var s=new State{Seed=seed,Name=Clean(name),Male=male,Village=names[Draw(names.Length)],Farm=new Game(null,seed,Content).S};
        var f=s.Farm;
        InitFishery(s,lake);
        StartGarden(s);
        StartPacks(s);
        s.Chronicle=new(){Since=f.Day,Known=HonourBook.All.Count};
        f.Market["apple"]=new();f.Bag["apple"]=new int[3];f.House["apple"]=new int[3];
        f.Name="Mein Hof";f.Next=1;f.Money=32;f.Minutes=420;f.Orders.Clear();f.Tiles.Clear();f.Chickens=new();
        foreach(var k in f.Seeds.Keys)f.Seeds[k]=k switch{"radish"=>4,"carrot"=>2,_=>0};
        foreach(var k in f.Items.Keys)f.Items[k]=0;
        f.Options.Opportunities=true;
        int turn=Draw(4);
        Cell Rotate(Cell p){for(int i=0;i<turn;i++)p=new(-1-p.Z,p.X);return p;}
        for(int z=-1;z<=1;z++)for(int x=-1;x<=1;x++){
            var k=new Cell(x,z);
            int owner=k==default?0:k==Plot(Rotate(new(22,0)))?1:-1;
            s.Land.Add(new(k,owner<0?95+Draw(76):0,owner));
        }
        Site Add(string type,int x,int z,int dir,int owner){
            var site=new Site(f.Next++,type,new(x,z),dir,owner);
            if(owner!=0){
                var cells=site.Cells().Select(Rotate).ToList();
                site=site with{At=new(cells.Min(p=>p.X),cells.Min(p=>p.Z)),Dir=(dir+turn)%4};
            }
            s.Sites.Add(site);return site;
        }
        var house=Add("hut",-10+Draw(3),-10+Draw(2),0,0);
        Add("well",-1+Draw(3),-7,0,0);
        var market=Add("market",19+Draw(5),-3,0,1);
        var homes=new[]{Add("inn",13,-10,0,2),Add("house",26+Draw(3),-10,0,3),
            Add("house",14+Draw(3),5,2,4),Add("house",26+Draw(3),5,2,5)};
        for(int x=12;x<36;x++)for(int z=1;z<=2;z++)Add("path",x,z,0,1);
        foreach(var dest in homes.Append(market)){
            var door=dest.Door;
            for(int i=0;i<(4-turn)%4;i++)door=new(-1-door.Z,door.X);
            for(int z=door.Z;z is not (1 or 2);z+=z<1?1:-1)Add("path",door.X,z,0,1);
        }
        s.People.Add(new(){At=house.Door,Name=s.Name,Id=0});
        s.People.Add(new(){At=house.Door,Name="Mira",Id=1});
        string[] people=["Hanna","Jonas","Ida","Leon"];
        for(int i=0;i<4;i++)s.People.Add(new(){Id=i+2,Name=people[i],At=homes[i].Door,Wallet=135+Draw(55),Rest=2+i*2});
        if(lake){
            var inlet=Add("lake",21,-11,0,1);
            s.Fishery!.Pools.Add(Pool.Community(inlet.Id,seed));
        }
        Grove(s,Draw);
        s.VillageEdition=edition;
        if(edition==1)Square(s,Rotate,turn);
        s.Books=OpenBooks(s);
        return new(s);
    }
    public static string Clean(string name)=>string.Concat(name.Trim().Where(c=>!char.IsControl(c)&&!char.IsSurrogate(c)).Take(22)).Trim() is {Length:>0} n?n:"Mila";
    public Valley(State s) : this(s, applyWeather: true) { }

    internal Valley(State s, bool applyWeather)
    {
        S = s;
        foreach(var site in s.Sites)if(site.Form!=null&&s.Farm.Find(site.Id) is {} bed)bed.SquareMetres=site.Area;
        Game = new(s.Farm, s.Seed, Content) { RainStoredInSoil = true, RaisedBed = t=>By(t.Id)?.Raised==true,
            Deliveries = this, Conditions = Response, Scarcity = Scarcity, Daybreak = DryDawn };
        Hall=new(Market.Dir);
        Map = MapFor(S.Sites);
        Game.Posted = PostEntry;
        if (applyWeather) RainOnSoil();
    }

    public void Personalise(string name, bool male)
    {
        Player.Name = S.Name = Clean(name);
        S.Male = male;
    }

    public void ToggleLights() => S.Lights = !S.Lights;
    WayMap MapFor(IEnumerable<Site> sites)=>new(sites.Where(b=>b.Solid).SelectMany(b=>b.Cells()),sites.Where(b=>b.Kind=="path").Select(b=>b.At),S.Terrain,sites.Where(b=>b.Pavers).Select(b=>b.At)){Extension=Hall};
    bool Accessible(WayMap map,IEnumerable<Site> all){
        var goals=all.Where(x=>x.Entrance).Select(x=>x.Door)
            .Concat(S.People.Select(x=>x.At))
            .Concat(S.People.SelectMany(x=>x.Jobs.Select(j=>j.Goal))).Concat(CrewCells());
        return map.Connected(Home.Door,goals)&&
            S.People.All(a=>a.Next is not Cell step||map.Edge(a.At,step));
    }
    void Rebuild(WayMap? checkedMap=null){
        Map=checkedMap??MapFor(S.Sites);
        foreach(var a in S.People)a.Road.Clear();
        StaffRerouted();
        Revision++;
    }
    public bool Adjacent(Parcel p)=>S.Land.Any(x=>x.Owner==0&&Math.Abs(x.Key.X-p.Key.X)+Math.Abs(x.Key.Z-p.Key.Z)==1);
    // Price of a parcel today. The seed sets the base price (BP-011); every parcel the farm already
    // bought on top of its first one adds half of it (BP-010, balance pass in GAME_BALANCE.md).
    public const decimal LandStep=.5m;
    public decimal LandPrice(Parcel p)=>p.Owner!=-1?0:Euro.Round(p.Price*(1+LandStep*Math.Max(0,S.Land.Count(a=>a.Owner==0)-1)));
    public Result BuyLand(Cell key){
        var p=S.Land.Find(a=>a.Key==key);
        if(p==null||p.Owner!=-1)return No("Diese Parzelle steht nicht zum Verkauf.");
        if(!Adjacent(p))return No("Erst ein angrenzendes Grundstück erwerben.");
        decimal price=LandPrice(p);
        if(F.Money<price)return No($"Für 576 m² fehlen {Euro.Show(price-F.Money)}.");
        Pay("Grundstücke",price);
        S.Land[S.Land.IndexOf(p)]=p with{Owner=0,Price=0};
        for(int i=0;i<S.Sites.Count;i++)if(S.Sites[i] is {Kind:"wood"} b&&Plot(b.At)==p.Key)S.Sites[i]=b with{Owner=0};
        Revision++;
        return Yes($"576 m² hinzugekauft   ·   −{Euro.Show(price)}");
    }
    public Result CheckSite(Site proposed,int moving=0,bool occupied=true)=>
        Survey(proposed,moving,occupied,false,out _);
    public Result Survey(Site proposed,int moving,bool occupied,bool showRoute,out List<Cell>? path){
        path=null;
        if(!proposed.At.Inside||!proposed.ValidBays)return No("Ungültige Lage, Drehung oder Modulzahl.");
        if(proposed.Kind=="pot"&&moving==0&&InStore(proposed.Display!)<1)return No("Diesen Kübel zuerst im Fachmarkt abholen.");
        if(!Spec.Buildable.Contains(proposed.Kind)&&proposed.Kind is not ("bed" or "pot")||proposed.Dir is <0 or >3)return No("Unbekannter Bauplan.");
        if(moving!=0){
            var old=By(moving);
            if(old==null||old.Owner!=0||old.Kind!=proposed.Kind||old.Display!=proposed.Display||old.Pavers!=proposed.Pavers||
                old.Kind=="apple")return No("Dieses Objekt kannst du nicht versetzen.");
            if(old.Kind=="shed"&&Stored(moving)>0&&(old.At!=proposed.At||old.Degrees!=proposed.Degrees))
                return No("Erst die Kühlzelle leeren, dann den Schuppen versetzen.");
            if(old.Kind=="pond"&&PoolAt(old.Id)!.Reeds&&proposed.Modules!=old.Modules)
                return No("Der Pflanzfilter passt nur zur bisherigen Teichgröße.");
            if(old.Kind=="pond"&&PoolAt(old.Id)!.Total>0)
                return No("Entnimm den Besatz vor einem Umbau oder gib ihn ab.");
            if(proposed.Modules<old.Modules)return No($"Mindestens {old.Modules} Module behalten.");
        }
        if(Site.Rotatable(proposed.Kind)&&Land(proposed.Door)?.Owner!=0)return No("Der Eingang muss auf deinem Hof liegen.");
        if(proposed.Cells().Any(p=>Land(p)?.Owner!=0))return No("Die ganze Fläche muss dir gehören.");
        if(!Level(proposed))return No("Erst die Baufläche im Geländemenü einebnen.");
        if(proposed.Kind=="pump"&&S.Sites.Any(x=>x.Outline=="pump"&&x.Id!=moving))return No("Eine Regenstation ist schon gebaut oder in Arbeit.");
        var rest=S.Sites.Where(x=>x.Id!=moving).ToArray();
        if(proposed.Kind=="apple"&&rest.Any(x=>x.Kind is "apple" or "wood"&&Range(proposed,x)<4))
            return No("Zu nah an einem Baum. Mindestens 4 m Abstand.");
        if(rest.Any(x=>x.Cells().Any(proposed.Has)))return No("Diese Fläche ist bereits belegt.");
        if(proposed.Kind!="path"&&rest.Any(x=>x.Entrance&&proposed.Has(x.Door)))return No("Eingang freihalten.");
        if(proposed.Entrance&&(!proposed.Door.Inside||rest.Any(x=>x.Kind!="path"&&x.Has(proposed.Door))))return No("Der Eingang wäre blockiert.");
        if(proposed.Solid){
            if(occupied&&(S.People.Any(a=>proposed.Has(a.At)||a.Next is Cell next&&proposed.Has(next))||CrewStands(proposed)))return No("Person im Baugebiet. Bitte Platz lassen.");
            var all=rest.Append(proposed).ToList();var map=MapFor(all);
            if(!Accessible(map,all))return No("Der Bau versperrt einen Zugang oder laufenden Weg.");
            if(showRoute&&proposed.Entrance)path=map.Find(Home.Door,proposed.Door);
        }else if(!Map.Connected(Home.Door,[proposed.At]))return No("Hier führt kein Weg hin.");
        return Yes(proposed.Spec.Name);
    }
    public Result Build(string kind,Cell at,int dir=0,int moving=0,int extension=0){
        if(Busy)return No("Schließe zuerst die laufenden Arbeiten ab.");
        if(!Spec.Buildable.Contains(kind))return No("Bitte einen Bauplan wählen.");
        if(kind=="apple"){if(moving!=0)return No("Obstbäume bleiben am Pflanzort.");dir=0;}
        var old=By(moving);
        if(moving!=0&&(old==null||old.Owner!=0||old.Kind!=kind))return No("Dieses Objekt kannst du nicht versetzen.");
        if(old!=null&&extension!=0&&extension!=old.Extension)return No("Beim Versetzen bleibt die Modulzahl erhalten.");
        var obj=new Site(old?.Id??F.Next,kind,at,dir,0){Extension=old?.Extension??extension,Pavers=old?.Pavers??false,Skew=old?.Skew??0,ExtraRows=old?.ExtraRows??0};
        return BuildSite(obj,moving);
    }
    public decimal BuildCost(Site proposed,int moving)=>moving==0?(proposed.Kind=="lamp"&&InStore("lamp")>0||proposed.Kind=="apple"&&SaplingReady(proposed)?0:proposed.Price):
        Math.Max(0,proposed.Price-(By(moving)?.Price??0));
    public Result BuildSite(Site design,int moving=0){
        if(Busy)return No("Schließe zuerst die laufenden Arbeiten ab.");
        string kind=design.Kind;
        if(!Spec.Buildable.Contains(kind)&&kind!="pot"||design.Owner!=0||moving==0&&design.Pavers)
            return No("Bitte einen eigenen Bauplan wählen.");
        var old=By(moving);
        var obj=design with{Id=old?.Id??F.Next};
        var test=CheckSite(obj,moving);
        if(!test.Ok)return test;
        if(kind=="apple")return PrepareSapling(obj);
        decimal cost=BuildCost(obj,moving);
        if(F.Money<cost)return No($"Es fehlen {Euro.Show(cost-F.Money)}.");
        if(!Euro.Valid(F.Log.Cost+cost))return No("Der heutige Buchungsrahmen ist ausgeschöpft.");
        bool assembly=kind=="lamp"&&moving==0&&cost==0;
        if(!assembly&&kind=="lamp"&&moving==0&&PendingPurchase is {} pending&&
            pending.Slice(pending.Delivered,pending.Total()).Any(x=>x.Line.Key=="lamp"))
            return No("Der bezahlte Bausatz ist noch nicht am Haus. Schließe die Abholung ab.");
        Pay(ConstructionAccount,cost,kind,site:obj.Id);
        if(assembly)S.Retail!.Installed++;
        if(old!=null)S.Sites.Remove(old);else F.Next++;
        Install(obj,old);
        if(kind=="pot")return Yes($"{obj.Spec.Name} im Garten · noch {InStore(obj.Display!)} im Lager.");
        if(assembly)return Yes("Hofleuchte aufgebaut · ein Bausatz aus dem Lager verwendet.");
        if(kind=="pond")return Yes($"Fischteich   ·   {8*obj.Modules} Plätze   ·   −{Euro.Show(cost)}");
        if(old!=null&&cost>0)return Yes($"Lager erweitert   ·   +{40*(obj.Modules-old.Modules)} Plätze   ·   −{Euro.Show(cost)}");
        return Yes(moving!=0?$"{obj.Spec.Name} versetzt":$"{obj.Spec.Name} aufgebaut   ·   −{Euro.Show(cost)}");
    }
    // Turnkey construction and the last manual operation activate the same facilities.
    int ConstructionDay=>F.Day>1?F.Day:0;
    void Install(Site obj,Site? old){
        string kind=obj.Kind;
        S.Sites.Add(obj with{BuiltDay=old?.BuiltDay??ConstructionDay});
        if(kind=="pump"&&old==null)S.Water.Program=new(ServicedAt:S.Water.Pumped);
        if(kind=="pond"&&old==null)Waters.Pools.Add(new(){Id=obj.Id});
        if(kind=="coop"&&old==null)S.Flocks.Add(new(){Id=obj.Id});
        if(kind=="kitchen"&&old==null){
            S.Workshops.Add(new(){Id=obj.Id});
            F.Up["kitchen"]++;
        }
        if(kind=="shed")F.Up["house"]+=obj.Modules-(old?.Modules??0);
        if(kind=="glass"){
            if(old==null)F.Tiles.Add(new(){Id=obj.Id});
            F.Find(obj.Id)!.Pos=new(obj.At.X,obj.At.Z);
        }
        Rebuild();
    }
    public Result CanRemoveSite(int id){
        if(Busy)return No("Schließe die laufenden Arbeiten ab.");
        var b=By(id);if(b==null||b.Owner!=0||b.Kind is "hut" or "well")return No("Das Objekt kann nicht abgebaut werden.");
        if(b.Kind=="yard"&&(PendingPurchase?.Yard==id||WorkAt(id)!.Delivered.Count!=0))return No("Zuerst den Transport abschließen und Material zurückholen.");
        if(b.Kind=="pond"&&PoolAt(id)!.Total>0)return No("Erst die Fische entnehmen oder abgeben.");
        if(b.Kind=="coop"&&!S.Flocks.Single(x=>x.Id==id).CanRemove)
            return No("Der Stall muss vor dem Abbau leer sein.");
        if(b.Kind=="kitchen"&&Stove(id)!.Batches.Count>0)
            return No("Erst die Gläser fertigstellen und abholen.");
        if(b.Kind=="shed"&&Cold(id)!=null)return No("Erst die Kühlzellen leeren und abbauen.");
        if(b.Kind=="shed"&&F.Free(false)<40*b.Modules)return No($"Im Haus müssen {40*b.Modules} Plätze frei sein.");
        if(b.Form?.Slice!=null)return No("Zuerst die leeren Bereiche unter Mischkultur vereinen.");
        if(b.Grows&&F.Find(id)!.Crop!="")return No("Ernte zuerst die Pflanzen.");
        if(b.Kind=="pump"&&S.Water.Reserve>0)return No("Verbrauche das Wasser oder leere die Tonne an der Station.");
        if(b.Kind=="apple"&&Fruit(b.Id)!.Fruit!=0)return No($"Erst die {FruitOf(b.Cultivar).Plural} abpflücken.");
        return Yes(b.Spec.Name);
    }
    public Result Dismantle(int id){
        var check=CanRemoveSite(id);
        if(!check.Ok)return check;
        var b=By(id)!;
        foreach(var group in S.Zones)group.Beds.Remove(id);
        S.Zones.RemoveAll(group=>group.Beds.Count==0);
        S.Trees.RemoveAll(t=>t.Id==id);
        if(b.Kind=="pond")Waters.Pools.RemoveAll(x=>x.Id==id);
        if(b.Kind=="coop")S.Flocks.RemoveAll(x=>x.Id==id);
        if(b.Kind=="kitchen"){S.Workshops.RemoveAll(x=>x.Id==id);F.Up["kitchen"]--;}
        if(b.Kind=="shed")F.Up["house"]-=b.Modules;
        if(b.Kind=="pump")S.Water.RemoveStation();
        if(b.Kind=="yard")S.Retail!.Works!.Remove(id);
        S.Disconnected?.Remove(id);
        S.Water.Quality?.Leach(id,1);
        RemoveNature(id);
        F.Tiles.RemoveAll(t=>t.Id==id);S.Sites.Remove(b);Rebuild();
        return Yes(b.Spec.Name+(b.Kind=="pot"?" zurück im Lager.":" entfernt."));
    }
}
