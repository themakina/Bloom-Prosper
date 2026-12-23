using System.Text.Json.Serialization;  // ↳ Importiert System.Text.Json.Serialization
using Bloom;  // ↳ Importiert Bloom
using static Bloom.Result;  // ↳ Importiert Bloom.Result
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public sealed record Spec(string Name,int Width,int Depth,decimal Price,string Benefit)  // ↳ Definiert den Datensatz Spec
{  // ↳ Beginn von Spec
    public static readonly Dictionary<string,Spec> All = new(){  // ↳ Initialisiert All mit eine neue Instanz mit ()
        ["pot"]=new("Pflanzkübel",1,1,0,"Freie Gartengestaltung. Der Kübel lässt sich umstellen oder ins Lager zurückholen."),  // ↳ Setzt ["pot"] auf eine neue Instanz mit ("Pflanzkübel",1,1,0,"Freie…
        ["wood"]=new("Laubbaum",1,1,0,"Ein heimischer Baum. Auf eigenem Grund kannst du ihn entfernen."),  // ↳ Setzt ["wood"] auf eine neue Instanz mit ("Laubbaum",1,1,0,"Ein heimischer Baum.…
        ["apple"]=new("Apfelbaum",1,1,24,"Benötigt Wasser und 4 m Abstand. Zweiter Baum in 8 m Nähe erhöht den Ertrag."),  // ↳ Setzt ["apple"] auf eine neue Instanz mit ("Apfelbaum",1,1,24,"Benötigt Wasser und 4…
        ["hut"]=new("Landhaus",6,5,0,"Dein Zuhause. Mit G kannst du deinen Hof um Nachbarflächen erweitern."),  // ↳ Setzt ["hut"] auf eine neue Instanz mit ("Landhaus",6,5,0,"Dein Zuhause. Mit G…
        ["well"]=new("Brunnen",2,2,0,"Hier füllst du deine Gießkanne auf."),  // ↳ Setzt ["well"] auf eine neue Instanz mit ("Brunnen",2,2,0,"Hier füllst du deine…
        ["house"]=new("Wohnhaus",6,6,0,"Die Bewohner kaufen frische Waren auf dem Markt."),  // ↳ Setzt ["house"] auf eine neue Instanz mit ("Wohnhaus",6,6,0,"Die Bewohner kaufen…
        ["inn"]=new("Gasthaus",8,6,0,"Treffpunkt der Einheimischen am Dorfplatz."),  // ↳ Setzt ["inn"] auf eine neue Instanz mit ("Gasthaus",8,6,0,"Treffpunkt der…
        ["border"]=new("Gemeindebeet",1,1,0,"Stauden und Sträucher am Dorfplatz. Die Gemeinde pflegt die Bepflanzung."),  // ↳ Setzt ["border"] auf eine neue Instanz mit ("Gemeindebeet",1,1,0,"Stauden und…
        ["lantern"]=new("Straßenleuchte",1,1,0,"Schaltet sich bei Dämmerung ein. Die Gemeinde betreibt die Beleuchtung unabhängig von deinem Hof."),  // ↳ Setzt ["lantern"] auf eine neue Instanz mit ("Straßenleuchte",1,1,0,"Schaltet sich bei…
        ["market"]=new("Dorfmarkt",5,3,0,"Verkauf zum Tagespreis mit persönlicher Übergabe."),  // ↳ Setzt ["market"] auf eine neue Instanz mit ("Dorfmarkt",5,3,0,"Verkauf zum Tagespreis…
        ["bed"]=new("Gartenbeet",2,2,0,"Eine Saatportion für 4 m²."),  // ↳ Setzt ["bed"] auf eine neue Instanz mit ("Gartenbeet",2,2,0,"Eine Saatportion für…
        ["path"]=new("Kiesweg",1,1,1,"2,45 statt 1,50 m/s. Auch die Wegwahl berücksichtigt den Belag."),  // ↳ Setzt ["path"] auf eine neue Instanz mit ("Kiesweg",1,1,1,"2,45 statt 1,50 m/s.…
        ["fence"]=new("Holzzaun",1,1,2,"Begrenzt Wege. Eingänge müssen begehbar bleiben."),  // ↳ Setzt ["fence"] auf eine neue Instanz mit ("Holzzaun",1,1,2,"Begrenzt Wege. Eingänge…
        ["lamp"]=new("Hofleuchte",1,1,14,"Bei Dämmerung aktiv. Über Licht steuerbar."),  // ↳ Setzt ["lamp"] auf eine neue Instanz mit ("Hofleuchte",1,1,14,"Bei Dämmerung aktiv.…
        ["stand"]=new("Hofstand",3,2,68,"Dorfbewohner holen Ware bei dir ab. 10 % Preisaufschlag."),  // ↳ Setzt ["stand"] auf eine neue Instanz mit ("Hofstand",3,2,68,"Dorfbewohner holen…
        ["shed"]=new("Geräteschuppen",4,3,85,"Erweitert dein Lager um 40 Plätze."),  // ↳ Setzt ["shed"] auf eine neue Instanz mit ("Geräteschuppen",4,3,85,"Erweitert dein…
        ["pump"]=new("Regenstation",2,2,110,"Bis 6 m bewässern, mit Solarspeicher bis 9 m."),  // ↳ Setzt ["pump"] auf eine neue Instanz mit ("Regenstation",2,2,110,"Regentonne,…
        ["lake"]=new("Dorfsee",5,6,0,"Am Steg darfst du mit einer Angel bis zu zwei Fische pro Tag entnehmen."),  // ↳ Setzt ["lake"] auf eine neue Instanz mit ("Dorfsee",5,6,0,"Am Steg darfst du mit…
        [Pasture.Kind]=new("Offenstall",5,4,148,"Raufe, Tränke und Misthaufen für vier Schafe oder Ziegen, ein Rind belegt zwei Plätze. Tiere und Heu kaufst du am Stall."),  // ↳ Weidetiere (BP-052.02, Rinder BP-051.03): geplant über Hofrat, Katalog und Hofübersicht, nicht im Baumenü.
        ["pond"]=new("Fischteich",5,4,82.50m,"Freie Ausrichtung. Leerer Folienteich mit Erstfüllung vom Teichbauer. Besatz separat."),  // ↳ Setzt ["pond"] auf eine neue Instanz mit ("Fischteich",5,4,82.50m,"Freie…
        ["coop"]=new("Hühnerstall",6,5,96,"Ein Stall mit Auslauf für sechs Tiere. Hühner kaufst du separat."),  // ↳ Setzt ["coop"] auf eine neue Instanz mit ("Hühnerstall",6,5,96,"Ein Stall mit…
        ["hive"]=new("Bienenstand",1,1,58,"Eine Magazinbeute auf einem Bock für ein Bienenvolk. Das Volk kaufst du separat."),  // ↳ Imkerei (BP-052.01): ein Volk je Stand, Honig und Wachs aus dem Honigraum.
        [Smokery.Kind]=new("Räucherkammer",2,2,145,"Fische aus Teich, Dorfsee und Talbach heiß räuchern. Bis zu sechs je Gang, zehn Tage haltbar."),  // ↳ Räucherkammer (BP-047.13): geplant über Hofrat, Fischerei und Hofübersicht, nicht im Baumenü.
        ["kitchen"]=new("Einkochküche",5,4,124,"Früchte, Gemüse und Fisch haltbar machen. Ein Herd mit drei Plätzen."),  // ↳ Setzt ["kitchen"] auf eine neue Instanz mit ("Einkochküche",5,4,124,"Früchte, Gemüse…
        ["terrace"]=new("Gartenterrasse",4,3,48,"Pflaster, Sitzgruppe, Schirm und Staudenbeet als Einheit. Der Platz bleibt für Möbel reserviert. Frei drehbar und versetzbar."),  // ↳ Setzt ["terrace"] auf eine neue Instanz mit ("Gartenterrasse",4,3,48,"Pflaster,…
        ["bistro"]=new("Gartentisch",1,1,0,"Dein Terrassentisch mit Platz für einen Strauß."),  // ↳ Der Tisch besitzt einen eigenen Zugang.
        ["planter"]=new("Pflanzkübel",1,1,0,"Ein bepflanzter Kübel deiner Terrasse."),  // ↳ Die Bepflanzung gehört zum Stück.
        ["chair"]=new("Gartenstuhl",1,1,0,"Gehört zur Terrasse. Stelle ihn einzeln in den Garten oder wieder an den Tisch."),  // ↳ Kein eigener Kauf und kein zusätzlicher Verkaufswert.
        ["parasol"]=new("Sonnenschirm",1,1,0,"Gehört zur Terrasse. Stelle den Fuß frei auf oder bringe den Schirm an den Tisch zurück."),  // ↳ Kein eigener Kauf und keine zusätzliche Anlage.
        ["glass"]=new("Gewächshaus",5,4,138,"Ein Tag Vorsprung. Unter Glas ist auch bei Regen Bewässerung nötig."),  // ↳ Setzt ["glass"] auf eine neue Instanz mit ("Gewächshaus",5,4,138,"Ein Tag Vorsprung.…
        [Valley.HouseKind]=new("Eigenheim",1,1,0,"Wohnhaus nach eigenem Grundriss. Räume, Türen, Fenster, Böden, Wände und Dach gestaltest du im Hausbau.")  // ↳ Maße und Preis folgen aus dem Grundriss (BP-021.25), nicht aus dieser Zeile.
    };  // ↳ Ende von Anfangswerte
    public static readonly string[] Buildable=["path","fence","lamp","stand","shed","pump","glass","apple","coop","kitchen","pond","terrace"];  // ↳ Initialisiert Buildable mit ["path","fence","lamp","stand","shed"…
}  // ↳ Ende von Spec
public sealed partial record Site(int Id,string Kind,Cell At,int Dir,int Owner)  // ↳ Definiert den Datensatz Site
{  // ↳ Beginn von Site
    // Zero denotes a legacy site or the founding day. New work is
    // stamped by the simulation, never by a draft supplied by the UI.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int BuiltDay {get;init;}  // ↳ Definiert die Eigenschaft BuiltDay vom Typ int
    public int StandingDays(int day)=>Math.Max(0,day-Math.Max(1,BuiltDay));  // ↳ StandingDays liefert den größeren Wert aus (0,day-Math.Max(1,BuiltDay))
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Extension {get;init;}  // ↳ Definiert die Eigenschaft Extension vom Typ int
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public bool Pavers {get;init;}  // ↳ Definiert die Eigenschaft Pavers vom Typ bool
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public bool Raised {get;init;}  // ↳ Definiert die Eigenschaft Raised vom Typ bool
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public BedOutline? Form {get;init;}  // ↳ Definiert die Eigenschaft Form vom Typ BedOutline?
    [JsonIgnore] public double Area=>House!=null?House.Cells.Count:Arc!=null?(double)Arc.Layout().Area(At):Form?.Area??W*D;  // ↳ Grundfläche: beim Eigenheim die Wohnfläche ohne freie Ecken des Rechtecks, sonst Bogenbeet, Beetkontur oder Rechteck.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string? Cultivar {get;init;}  // ↳ Definiert die Eigenschaft Cultivar vom Typ string?
    public int Bays=>1+Extension;  // ↳ Bays liefert 1+Extension
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Basin {get;init;}  // ↳ Definiert die Eigenschaft Basin vom Typ int
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string? BuildAs {get;init;}  // ↳ Definiert die Eigenschaft BuildAs vom Typ string?
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string? Display {get;init;}  // ↳ Definiert die Eigenschaft Display vom Typ string?
    [JsonIgnore] internal string Outline=>BuildAs??Kind;  // ↳ Outline liefert BuildAs oder ersatzweise Kind
    public bool ValidBays=>(Chairs==null||Kind=="terrace"&&Owner==0&&Chairs.Saved(Id))&&ValidArc&&ValidFence&&(Pivot==null||Owner==0&&Pivot.Value.ValidFor(Outline))&&(Form==null||Kind=="bed"&&Owner==0&&Dir==0&&Form.Problem==""&&At==Form.Anchor)&&(!Raised||Kind=="bed")&&(Kind=="pot"?Display!=null&&Valley.Potted(Display):Display==null)&&(Kind=="yard"?BuildAs!=null&&Valley.HasAssembly(BuildAs):BuildAs==null)&&(Cultivar==null||Kind=="apple"&&Dir==0&&Valley.Library.Varieties.ContainsKey(Cultivar))&&(Basin==0||Kind=="lake"&&Basin is 1 or 2)&&FitsStyle(Outline,Skew,ExtraRows)&&(!Pavers||Kind=="path")&&(Extension==0||Outline is "shed" or "pond"&&Extension is 1 or 2)&&ValidHouse;  // ↳ Prüft Bauform und zulässige Farben einschließlich der ursprünglichen Schirmvariante dieser Terrasse, dazu den Grundriss des Eigenheims.
    public decimal Price=>Fence!=null?FencePart.Price:Arc!=null?Arc.Layout().Price(At,Pavers):Cultivar is {} key&&Valley.Library.Varieties.TryGetValue(key,out var card)?card.Orchard!.Price:Pavers?3:Spec.Price*Modules;  // ↳ Ermittelt Price für die aktuelle Auswahl.
    public Spec Spec=>Display!=null?Spec.All["pot"] with{Name=Valley.Atlas.Names[Display].Name}:BuildAs==null?Spec.All[Kind]:Valley.SiteSpec(BuildAs);  // ↳ Spec liefert je nach Display!=null entweder Spec.All["pot"]… oder BuildAs=…
    public int W=>Dir%2==0?Width:Depth;  // ↳ W liefert je nach Dir%2==0 entweder Width oder Depth
    public int D=>Dir%2==0?Depth:Width;  // ↳ D liefert je nach Dir%2==0 entweder Depth oder Width
    public double X=>Form?.Centre.X??At.X+(Pivot?.X/100d??(Angled?.5:W*.5));  // ↳ Ermittelt X für die aktuelle Auswahl.
    public double Z=>Form?.Centre.Y??At.Z+(Pivot?.Z/100d??(Angled?.5:D*.5));  // ↳ Ermittelt Z für die aktuelle Auswahl.
    public bool Solid=>Kind is not ("path" or "bed");  // ↳ Solid liefert Kind is not ("path" or "bed")
    public bool Grows=>Kind is "bed" or "glass";  // ↳ Grows liefert Kind is "bed" or "glass"
    public bool Entrance=>Kind is not ("path" or "fence" or "lamp" or "wood" or "border" or "lantern" or "parasol" or "planter");  // ↳ Der Schirmfuß braucht keinen Eingang und ist kein Sitzplatz.
    public Cell Door=>House!=null?House.Door:!Solid?At:Angled?Shape.Approach(Kind=="pond"?0:-Extension*Spec.Width*.5):Extension==0||Kind=="pond"?Dir switch {  // ↳ Door liefert je nach !Solid entweder At oder Angled?Shape…
        0=>At.Offset(W/2,D),1=>At.Offset(-1,D/2),2=>At.Offset(W/2,-1),_=>At.Offset(W,D/2)}:Dir switch {  // ↳ Für 0 gilt At.Offset(W/2,D)
        0=>At.Offset(Spec.Width/2,D),1=>At.Offset(-1,Spec.Width/2),2=>At.Offset(W-Spec.Width/2-1,-1),_=>At.Offset(W,D-Spec.Width/2-1)};  // ↳ Für 0 gilt At.Offset(Spec.Width/2,D)
    public IEnumerable<Cell> Cells(){  // ↳ Definiert Cells mit Rückgabetyp IEnumerable<Cell>
        if(House!=null){foreach(var c in House.Cells)yield return c;yield break;}  // ↳ Das Eigenheim belegt genau seine Wohnfläche, auch bei L-förmigem Grundriss.
        if(Fence!=null){foreach(var c in FencePart.Touched)yield return c;yield break;}  // ↳ Prüft die Holzbreite auch an Besitzgrenzen.
        if(Form!=null){foreach(var c in Form.Cells)yield return c;yield break;}  // ↳ Führt den Zweig aus, wenn Form!=null
        if(Angled){foreach(var cell in Shape.Touched())yield return cell;yield break;}  // ↳ Führt den Zweig aus, wenn Angled
        for(int z=0;z<D;z++)for(int x=0;x<W;x++)yield return At.Offset(x,z);  // ↳ Wiederholt den Schritt, solange z<D
    }  // ↳ Ende von Cells
    public bool Has(Cell c)=>House!=null?House.Inside(c):Fence!=null?FencePart.Touched.Contains(c):Form!=null?Form.Cells.Contains(c):Angled?Shape.Overlaps(c):c.X>=At.X&&c.Z>=At.Z&&c.X<At.X+W&&c.Z<At.Z+D;  // ↳ Has liefert je nach Form!=null entweder Form.Cells… oder Angled?Shape…
}  // ↳ Ende von Site
public sealed record Parcel(Cell Key,decimal Price,int Owner);  // ↳ Definiert den Datensatz Parcel
public sealed record Lot(int Id,string K,int Q,int N,int Day,int Until){  // ↳ Definiert den Datensatz Lot
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string? Cultivar {get;init;}  // ↳ Definiert die Eigenschaft Cultivar vom Typ string?
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Source {get;init;}  // ↳ Definiert die Eigenschaft Source vom Typ int
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Parent {get;init;}  // ↳ Definiert die Eigenschaft Parent vom Typ int
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Store {get;init;}  // ↳ Definiert die Eigenschaft Store vom Typ int
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Cooling {get;init;}  // ↳ Definiert die Eigenschaft Cooling vom Typ int
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public List<Ingredient>? Inputs {get;init;}  // ↳ Definiert die Eigenschaft Inputs vom Typ List<Ingredient>?
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int HeldSince {get;init;}  // ↳ Definiert die Eigenschaft HeldSince vom Typ int
    // Seed line of a harvested lot (0 = trade seed). Heritable traits are read from the breeding book.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Line {get;init;}  // ↳ Definiert die Eigenschaft Line vom Typ int
    [JsonIgnore] public int Origin=>Parent==0?Id:Parent;  // ↳ Origin liefert je nach Parent==0 entweder Id oder Parent
}  // ↳ Ende von Lot
public sealed class State  // ↳ Definiert die Klasse State
{  // ↳ Beginn von State
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public Bouquet? Bouquet;  // ↳ Referenziert die reservierten Stiele ohne zweite Bestandsführung.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public ContainerStock? Packs;  // ↳ Legt Packs vom Typ ContainerStock? an
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public RetailLedger? Retail;  // ↳ Legt Retail vom Typ RetailLedger? an
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull),JsonConverter(typeof(SortedNumbers))] public HashSet<int>? Disconnected;  // ↳ Legt Disconnected vom Typ HashSet<int>? an
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public Logistics? Flow;  // ↳ Legt Flow vom Typ Logistics? an
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public Financing? Finance;  // ↳ Legt Finance vom Typ Financing? an
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public Upkeep? Upkeep;  // ↳ Legt Upkeep vom Typ Upkeep? an
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public List<SupplyDeal>? FurtherDeals;  // ↳ Erst bei einer weiteren Zusage werden zusätzliche Verträge mit eigenem Preisbeleg gespeichert.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public SupplyDeal? Deal;  // ↳ Legt Deal vom Typ SupplyDeal? an
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public CropCover? Cover;  // ↳ Legt Cover vom Typ CropCover? an
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public HouseholdBook? Budgets;  // ↳ Legt Budgets vom Typ HouseholdBook? an
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public VoiceBook? Voices;  // ↳ Stimmen der Kundschaft zum Preis am Hofstand und an der Haustür, fehlt bis zur ersten Stimme (BP-066.13).
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public GuestDay? GuestDay;  // ↳ Gästetag für den heutigen Abend, fehlt ohne Entscheidung einer Spielleitung (BP-094.13).
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public VillageEventBook? Events;  // ↳ Geplante Termine im Dorfkalender, fehlt ohne Termin und ohne Spielleitung (BP-088).
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public VillageProjectBook? Projects;  // ↳ Beiträge des Hofs zu den Dorfprojekten, fehlt bis zur ersten Gabe (BP-088.05).
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public SettlementBook? Settlement;  // ↳ Bewahrt Baugrenze und belegte Einzüge ohne zusätzliche Handelshaushalte.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public InspectionBook? Inspections;  // ↳ Legt Inspections vom Typ InspectionBook? an
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public Guidance? Guide;  // ↳ Legt Guide vom Typ Guidance? an
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public IntelligenceBook? Intelligence;  // ↳ Legt Intelligence vom Typ IntelligenceBook? an
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public Chronicle? Chronicle;  // ↳ Legt Chronicle vom Typ Chronicle? an
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public StaffBook? Staff;  // ↳ Legt Staff vom Typ StaffBook? an
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public CostBook? Books;  // ↳ Legt Books vom Typ CostBook? an
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public HouseFinish? Finish;  // ↳ Eigene Lasuren bleiben getrennt von den unveränderlichen Baukörpern des Starthofs.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public ParasolStyle? ParasolTemplate;  // ↳ Ein gemeinsamer Schirmentwurf für diesen Hof, unabhängig von vorhandenen Terrassen.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public RuleBook? Rules;  // ↳ Legt Rules vom Typ RuleBook? an
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public List<Takeover>? Takeovers;  // ↳ Bestätigte Hofübergaben (BP-072.04). Höfe ohne Übergabe speichern das Feld nicht.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public SkillBook? Skills;  // ↳ Erfahrung der Hofleitung und Tage ihrer Stufen (BP-056.08). Das Feld entsteht mit der ersten eigenen Arbeit, die zählt.
    public int Version=2;  // ↳ Initialisiert Version mit 2
    public uint Seed;  // ↳ Legt Seed vom Typ uint an
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public bool SeedWeather;  // ↳ Ohne Kennzeichen behalten ältere Höfe ihre bisherige Wetterfolge.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int VillageEdition;  // ↳ Legt VillageEdition vom Typ int an
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public int? MarketShift;  // ↳ Alte Ortspläne enthalten keinen Versatz, neue speichern auch die Mittellage ausdrücklich.
    public string Name="Mila",Village="";  // ↳ Legt Name, Village vom Typ string an
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public List<LocalName>? LocalNames;  // ↳ Speichert ausschließlich übernommene Namen, ältere Höfe behalten das bisherige Format.
    public bool Male,Lights=true;  // ↳ Legt Male, Lights vom Typ bool an
    public Farm Farm=new();  // ↳ Initialisiert Farm mit eine neue Instanz mit ()
    public Irrigation Water=new();  // ↳ Initialisiert Water mit eine neue Instanz mit ()
    public List<Zone> Zones=[];  // ↳ Initialisiert Zones mit []
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public List<Blueprint>? Plans;  // ↳ Legt Plans vom Typ List<Blueprint>? an
    public List<FruitTree> Trees=[];  // ↳ Initialisiert Trees mit []
    public int Fallen;  // ↳ Legt Fallen vom Typ int an
    // Aufgelesenes, noch nicht gesichtetes Fallobst je Baum (BP-034.13). Ohne Eintrag ist die Kiste leer.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public List<WindfallBox>? Windfall;  // ↳ Alte Spielstände bleiben gültig.
    // Winterruhe der Wild- und Waldbäume je Art (BP-103.04), angelegt mit dem ersten Herbst. Ohne Eintrag gilt der Kalender.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public Dictionary<string,TreeRest>? WildRest;  // ↳ Alte Spielstände bleiben gültig.
    public List<Site> Sites=[];  // ↳ Initialisiert Sites mit []
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public List<SiteMark>? Marks;  // ↳ Optionale persönliche Kennzeichen liegen getrennt von Bauplänen und Sitzwahl.
    public List<Parcel> Land=[];  // ↳ Initialisiert Land mit []
    public List<Lot> Lots=[];  // ↳ Initialisiert Lots mit []
    public List<Agent> People=[];  // ↳ Initialisiert People mit []
    public int Shifts,Trips,Spoiled;  // ↳ Legt Shifts, Trips, Spoiled vom Typ int an
    public double Distance;  // ↳ Legt Distance vom Typ double an
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public Condition Body;  // ↳ Legt Body vom Typ Condition an
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public bool MovedIn;  // ↳ Die Hofperson wohnt im Eigenheim (BP-021.41). Ältere Höfe ohne Feld wohnen im Landhaus.
    public List<string> Journal=[];  // ↳ Initialisiert Journal mit []
    public List<Flock> Flocks=[];  // ↳ Initialisiert Flocks mit []
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public Fishery? Fishery;  // ↳ Legt Fishery vom Typ Fishery? an
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public Apiary? Apiary;  // ↳ Bienenstände und Völker (BP-052.01). Höfe ohne Bienenstand speichern das Feld nicht.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public GardenDiary? Diary;  // ↳ Legt Diary vom Typ GardenDiary? an
    public List<Workshop> Workshops=[];  // ↳ Initialisiert Workshops mit []
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public Pasture? Pasture;  // ↳ Weidetiere mit Heuboden und Misthaufen, erst ab dem ersten Offenstall gespeichert.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public bool Barrow;  // ↳ Legt Barrow vom Typ bool an
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public List<int>? Payload;  // ↳ Legt Payload vom Typ List<int>? an
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public Relief? Terrain;  // ↳ Legt Terrain vom Typ Relief? an
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public EarthPlan? Earth;  // ↳ Legt Earth vom Typ EarthPlan? an
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public DryLedger? Dry;  // ↳ Legt Dry vom Typ DryLedger? an
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public WetLedger? Wet;  // ↳ Legt Wet vom Typ WetLedger? an
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public FrostLedger? Frost;  // ↳ Legt Frost vom Typ FrostLedger? an
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public HeatLedger? Heat;  // ↳ Legt Heat vom Typ HeatLedger? an
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public DownpourLedger? Downpour;  // ↳ Legt Downpour vom Typ DownpourLedger? an
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public WeatherStation? Station;  // ↳ Eigene Wetterstation mit Rückschau, fehlt bei Höfen ohne Station (BP-103.17).
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public SoilBook? Soil;  // ↳ Messungen in Saattiefe, fehlt bei Höfen ohne Messung (BP-103.15).
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public List<GlassRoom>? Glass;  // ↳ Lüftung, Fensteröffner und Schattierung je Gewächshaus (BP-045.06/07), fehlt bei unberührten Häusern.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public TaxBook? Taxes;  // ↳ Steuerbuch der freiwilligen Steuerpflicht, fehlt bei Höfen ohne Steuerregel (BP-071.10).
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public MarketTape? Tape;  // ↳ Börse im Tal mit Kursen und Marktmeldungen, fehlt bei Höfen ohne Börse (BP-066.11).
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public DirectorBook? Director;  // ↳ Vorschläge, Wahl und Verlauf der Spielleitung, fehlt, solange sie nicht plant (BP-088.03).
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public FriendLedger? Friends;  // ↳ Freundschaften im Dorf, fehlt bis zum ersten Gespräch oder Geschenk (BP-058.01).
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public MemoryBook? Memory;  // ↳ Erinnerungen der Menschen im Tal an Geschäfte mit dem Hof, fehlt bis zur ersten Erinnerung (BP-083.05).
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public RainGauges? Gauges;  // ↳ Zwei Regenmesser mit Rückschau, fehlt bei Höfen ohne Regenmesser (BP-103.14).
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public HoseCart? Hose;  // ↳ Schlauchwagen am Brunnen, fehlt bei Höfen ohne Wagen (BP-042.09).
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public BentoniteSoil? Bentonite;  // ↳ Sandfelder mit Bentonit, fehlt bei Höfen ohne Gabe (BP-040.07).
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public OutskirtsBook? Outskirts;  // ↳ Streifzüge ins Umland, fehlt bis zum ersten Streifzug (BP-093.01).
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public SurveyBook? Survey;  // ↳ Erkundete Gebiete der Landkarte, fehlt bis zur ersten Erkundung (BP-012.01).
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public TownBook? Towns;  // ↳ Handelsgänge in Nachbardörfer und Kleinstadt, fehlt bis zum ersten Aufbruch (BP-012.03).
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public OutfieldBook? Outfields;  // ↳ Gekaufte Außenflächen weit draußen, fehlt bis zum ersten Kauf (BP-012.05).
}  // ↳ Ende von State
public sealed partial class Valley  // ↳ Definiert die Klasse Valley
{  // ↳ Beginn von Valley
    public State S {get;}  // ↳ Definiert die Eigenschaft S vom Typ State
    public Farm F=>S.Farm;  // ↳ F liefert S.Farm
    public Game Game {get;}  // ↳ Definiert die Eigenschaft Game vom Typ Game
    public WayMap Map {get;private set;}  // ↳ Definiert die Eigenschaft Map vom Typ WayMap
    public int Revision {get;private set;}  // ↳ Definiert die Eigenschaft Revision vom Typ int
    public Agent Player=>S.People[0];  // ↳ Player liefert S.People[0]
    public Agent Helper=>S.People[1];  // ↳ Helper liefert S.People[1]
    public IEnumerable<Agent> Buyers=>S.People.Skip(2);  // ↳ Buyers liefert S.People.Skip(2)
    public Site Market=>S.Sites.First(x=>x.Kind=="market");  // ↳ Market liefert S.Sites.First(x=>x.Kind=="market")
    public Site Home=>S.Sites.First(x=>x.Kind=="hut");  // ↳ Home liefert S.Sites.First(x=>x.Kind=="hut")
    public Site Well=>S.Sites.First(x=>x.Kind=="well");  // ↳ Well liefert S.Sites.First(x=>x.Kind=="well")
    public Site? Pump=>S.Sites.Find(x=>x.Kind=="pump");  // ↳ Pump liefert S.Sites.Find(x=>x.Kind=="pump")
    public int Stock=>F.Used(false)+F.Used(true);  // ↳ Stock liefert F.Used(false)+F.Used(true)
    public int Capacity=>F.Capacity(true)+F.Capacity(false);  // ↳ Capacity liefert F.Capacity(true)+F.Capacity(false)
    public bool Busy=>Player.Jobs.Count+Helper.Jobs.Count>0;  // ↳ Busy liefert Player.Jobs.Count+Helper.Jobs.Count>0
    public string Message{get;private set;}="";  // ↳ Definiert die Eigenschaft Message vom Typ string
    public int Signals{get;private set;}  // ↳ Definiert die Eigenschaft Signals vom Typ int
    public void Say(string text,bool record=false){  // ↳ Definiert die Aktion Say
        Signals++;  // ↳ Erhöht Signals um eins
        Message=text.Replace("Münzen","€").Replace("Mit M zum Markt.","Im Handel nachkaufen.");  // ↳ Setzt Message auf text.Replace("Münzen","€").Replace("Mit M…
        if(!record)return;  // ↳ Beendet den Aufruf, falls !record
        S.Journal.Insert(0,$"Tag {F.Day}  ·  {Message}");  // ↳ Ruft S.Journal.Insert auf
        if(S.Journal.Count>60)S.Journal.RemoveAt(60);  // ↳ Ruft S.Journal.RemoveAt mit 60 auf, falls S.Journal.Count>60
    }  // ↳ Ende von Say
    const int ParcelSide=24,ParcelArea=ParcelSide*ParcelSide;  // ↳ Grundstücksgrenzen, Kauf und Betriebsrechnung nutzen dieselben Metermaße.
    public static Cell Plot(Cell c)=>new((c.X+36)/ParcelSide-1,(c.Z+36)/ParcelSide-1);  // ↳ Ordnet jede Meterzelle ihrer Parzelle zu.
    public Parcel? Land(Cell c)=>c.Inside?S.Land.Find(p=>p.Key==Plot(c)):null;  // ↳ Land liefert je nach c.Inside entweder S.Land.Find(p=>p… oder null
    public Site? At(Cell c)=>S.Sites.Find(x=>x.At==c&&x.Kind!="path"&&(x.Fence==null&&x.House==null||x.Has(c)))??S.Sites.Find(x=>x.Has(c));  // ↳ Ein angeklickter Objektanker hat Vorrang vor fremden Randstücken. Beim Eigenheim zählt die Ecke nur, wenn sie zum Haus gehört.
    public Site? By(int id)=>S.Sites.Find(x=>x.Id==id);  // ↳ By liefert S.Sites.Find(x=>x.Id==id)
    public string Owner(int who)=>who switch{0=>S.Name, -1=>"Zu verkaufen", 1=>"Gemeinde "+S.Village,_=>Buyers.First(a=>a.Id==who).Name};  // ↳ Owner liefert den passenden Fall für who
    public static double Range(Site a,Site b)=>Math.Sqrt(Math.Pow(a.X-b.X,2)+Math.Pow(a.Z-b.Z,2));  // ↳ Range liefert Math.Sqrt(Math.Pow(a.X-b.X,2)+Math.Pow(a…
    public static Valley Create(uint seed,string name="Mila",bool male=false)=>Populate(seed,name,male,1,true);  // ↳ Create liefert Populate(seed,name,male,1,true)
    public static Valley NewFarm(uint seed,string name="Mila",bool male=false)=>NewFarm(seed,name,male,true);  // ↳ Neue Höfe erhalten standardmäßig Wetter nach Weltzahl und Spieltag.
    public static Valley NewFarm(uint seed,bool seedWeather)=>NewFarm(seed,"Mila",false,seedWeather);  // ↳ Erlaubt dieselbe Wahl mit der üblichen Startfigur.
    public static Valley NewFarm(uint seed,string name,bool male,bool seedWeather){  // ↳ Die Wahl ändert weder Ortsgrundriss noch Marktstandort.
        var v=Populate(seed,name,male,2,true,seedWeather);  // ↳ Gründet den Hof wie bisher.
        v.StartMarket();  // ↳ Neue Höfe beginnen mit der Börse im Tal (BP-066.11), Valley.Create für Proben bleibt ohne.
        return v;  // ↳ Liefert den neuen Hof.
    }  // ↳ Ende von NewFarm
    double ForecastRoll(int day)=>Wind.Noise(S.Seed^0x57455454u,0,0,day);  // ↳ Die Kennung „WETT“ trennt den Wetterwurf von Wind und Boden. Der Spieltag bleibt auch bei geänderter Saisonlänge eindeutig.
    static uint VillageDraw(uint rng)=>unchecked(rng*1664525u+1013904223u);  // ↳ VillageDraw liefert unchecked(rng*1664525u+1013904223u)
    public static int VillageTurn(uint seed)=>(int)(VillageDraw(VillageDraw(seed))>>30);  // ↳ VillageTurn liefert (int)(VillageDraw(VillageDraw(seed))>>30)
    internal static Valley Populate(uint seed,string name,bool male,int edition,bool lake=false,bool seedWeather=false){  // ↳ Bestehende Grundrissprüfungen und Vergleichshöfe wechseln die Wetterregel nicht.
        uint rng=seed;  // ↳ Initialisiert rng mit seed
        int Draw(int max){rng=VillageDraw(rng);return (int)((ulong)rng*(uint)max>>32);}  // ↳ Definiert die lokale Funktion Draw
        string[] names=["Lindenau","Brückfeld","Auengrund","Wiesenried","Talbach","Seeburg","Erlenau","Hainrode"];  // ↳ Initialisiert names mit ["Lindenau","Brückfeld","Auengrund"…
        var s=new State{Seed=seed,SeedWeather=seedWeather,Name=Clean(name),Male=male,Village=names[Draw(names.Length)],Farm=new Game(null,seed,Content).S};  // ↳ Legt die Wetterregel beim Gründen einmal fest.
        var f=s.Farm;  // ↳ Initialisiert f mit s.Farm
        InitFishery(s,lake);  // ↳ Ruft InitFishery auf
        StartGarden(s);  // ↳ Ruft StartGarden mit s auf
        StartPacks(s);  // ↳ Ruft StartPacks mit s auf
        s.Chronicle=new(){Since=f.Day,Known=HonourBook.All.Count};  // ↳ Setzt s.Chronicle auf eine neue Instanz mit ()
        f.Market["apple"]=new();f.Bag["apple"]=new int[3];f.House["apple"]=new int[3];  // ↳ Setzt f.Market["apple"] auf eine neue Instanz mit ()
        f.Name="Mein Hof";f.Next=1;f.Money=32;f.Minutes=420;f.Orders.Clear();f.Tiles.Clear();f.Chickens=new();  // ↳ Setzt f.Name auf "Mein Hof"
        foreach(var k in f.Seeds.Keys)f.Seeds[k]=k switch{"radish"=>4,"carrot"=>2,_=>0};  // ↳ Verarbeitet jedes k aus f.Seeds.Keys
        foreach(var k in f.Items.Keys)f.Items[k]=0;  // ↳ Verarbeitet jedes k aus f.Items.Keys
        f.Options.Opportunities=true;  // ↳ Setzt f.Options.Opportunities auf true
        int turn=Draw(4);  // ↳ Initialisiert turn mit Draw(4)
        Cell Rotate(Cell p){for(int i=0;i<turn;i++)p=new(-1-p.Z,p.X);return p;}  // ↳ Definiert die lokale Funktion Rotate
        for(int z=-1;z<=1;z++)for(int x=-1;x<=1;x++){  // ↳ Wiederholt den Schritt, solange z<=1
            var k=new Cell(x,z);  // ↳ Initialisiert k mit ein neues Objekt vom Typ Cell
            int owner=k==default?0:k==Plot(Rotate(new(22,0)))?1:-1;  // ↳ Initialisiert owner mit je nach k==default entweder 0 oder k==Plot(Rotate…
            s.Land.Add(new(k,owner<0?95+Draw(76):0,owner));  // ↳ Ergänzt new(k,owner<0?95+Draw(76):0… in s.Land
        }  // ↳ Ende von Zählschleife
        Site Add(string type,int x,int z,int dir,int owner){  // ↳ Definiert die lokale Funktion Add
            var site=new Site(f.Next++,type,new(x,z),dir,owner);  // ↳ Initialisiert site mit ein neues Objekt vom Typ Site
            if(owner!=0){  // ↳ Führt den Zweig aus, wenn owner!=0
                var cells=site.Cells().Select(Rotate).ToList();  // ↳ Initialisiert cells mit eine Liste aus site.Cells().Select(Rotate)
                site=site with{At=new(cells.Min(p=>p.X),cells.Min(p=>p.Z)),Dir=(dir+turn)%4};  // ↳ Setzt site auf eine Kopie von site mit angepassten Werten
            }  // ↳ Ende von Bedingung owner!=0
            s.Sites.Add(site);return site;  // ↳ Ergänzt site in s.Sites
        }  // ↳ Ende von Add
        var house=Add("hut",-10+Draw(3),-10+Draw(2),0,0);  // ↳ Initialisiert house mit Add("hut",-10+Draw(3),-10+Draw(2),0,0)
        Add("well",-1+Draw(3),-7,0,0);  // ↳ Ruft Add auf
        var market=Add("market",19+Draw(5),-3,0,1);  // ↳ Initialisiert market mit Add("market",19+Draw(5),-3,0,1)
        var homes=new[]{Add("inn",13,-10,0,2),Add("house",26+Draw(3),-10,0,3),  // ↳ Initialisiert homes mit new[]{Add("inn",13,-10,0,2),Add("house",26…
            Add("house",14+Draw(3),5,2,4),Add("house",26+Draw(3),5,2,5)};  // ↳ Ruft Add auf
        for(int x=12;x<36;x++)for(int z=1;z<=2;z++)Add("path",x,z,0,1);  // ↳ Wiederholt den Schritt, solange x<36
        foreach(var dest in homes.Append(market)){  // ↳ Verarbeitet jedes dest aus homes.Append(market)
            var door=dest.Door;  // ↳ Initialisiert door mit dest.Door
            for(int i=0;i<(4-turn)%4;i++)door=new(-1-door.Z,door.X);  // ↳ Wiederholt den Schritt, solange i<(4-turn)%4
            for(int z=door.Z;z is not (1 or 2);z+=z<1?1:-1)Add("path",door.X,z,0,1);  // ↳ Wiederholt den Schritt, solange z is not (1 or 2)
        }  // ↳ Ende von Schleife über homes.Append(market)
        s.People.Add(new(){At=house.Door,Name=s.Name,Id=0});  // ↳ Ergänzt new(){At=house.Door,Name=s.Name… in s.People
        s.People.Add(new(){At=house.Door,Name="Mira",Id=1});  // ↳ Ergänzt new(){At=house.Door,Name="Mira"… in s.People
        string[] people=["Hanna","Jonas","Ida","Leon"];  // ↳ Initialisiert people mit ["Hanna","Jonas","Ida","Leon"]
        for(int i=0;i<4;i++)s.People.Add(new(){Id=i+2,Name=people[i],At=homes[i].Door,Wallet=135+Draw(55),Rest=2+i*2});  // ↳ Wiederholt den Schritt, solange i<4
        if(lake){  // ↳ Führt den Zweig aus, wenn lake
            var inlet=Add("lake",21,-11,0,1);  // ↳ Initialisiert inlet mit Add("lake",21,-11,0,1)
            s.Fishery!.Pools.Add(Pool.Community(inlet.Id,seed));  // ↳ Ergänzt Pool.Community(inlet.Id,seed) in s.Fishery!.Pools
        }  // ↳ Ende von Bedingung lake
        Grove(s,Draw);  // ↳ Ruft Grove auf
        s.VillageEdition=edition;  // ↳ Setzt s.VillageEdition auf edition
        if(edition is 1 or 2)Square(s,Rotate,turn);  // ↳ Der Dorfplatz, sämtliche Türen und die bestehenden Kennungen bleiben unverändert.
        if(edition==2)s.MarketShift=4*((int)(Mix(seed,477)%5)-2);  // ↳ Bestimmt die Lage unabhängig von den Zufallsfolgen für Hof, Handel und Bäume.
        s.Books=OpenBooks(s);  // ↳ Setzt s.Books auf OpenBooks(s)
        return new(s);  // ↳ Liefert eine neue Instanz mit (s)
    }  // ↳ Ende von Populate
    public static string Clean(string name)=>string.Concat(name.Trim().Where(c=>!char.IsControl(c)&&!char.IsSurrogate(c)).Take(22)).Trim() is {Length:>0} n?n:"Mila";  // ↳ Clean liefert je nach string.Concat(name.Trim()… entweder n oder "Mila"
    public Valley(State s) : this(s, applyWeather: true) { }  // ↳ Initialisiert eine Instanz von Valley

    internal Valley(State s, bool applyWeather)  // ↳ Initialisiert eine Instanz von Valley
    {  // ↳ Beginn von Valley
        S = s;  // ↳ Setzt S auf s
        foreach(var site in s.Sites)if(site.Form!=null&&s.Farm.Find(site.Id) is {} bed)bed.SquareMetres=site.Area;  // ↳ Verarbeitet jedes site aus s.Sites
        s.Water.BedGround=id=>s.Sites.Find(b=>b.Id==id) is {} site?ClimateGrid.GroundAt(s.Seed,CentreOf(site)):null;  // ↳ Die Pufferung nutzt nach Laden und Teilung den aktuellen Beetmittelpunkt.
        Game = new(s.Farm, s.Seed, Content) { RainStoredInSoil = true, RaisedBed = t=>By(t.Id)?.Raised==true,  // ↳ Setzt Game auf eine neue Instanz mit (s.Farm, s.Seed, Content)
            SoilNight = CloseLayers,  // ↳ Die Bodenbilanz folgt der echten Nacht statt einer Vorschau.
            Deliveries = this, Conditions = Response, Scarcity = Scarcity, Daybreak = Dawnbreak,  // ↳ Wirkungsketten und Börse hängen am selben Tageswechsel.
            WeatherDraw = s.SeedWeather ? ForecastRoll : null };  // ↳ Beim Laden nur die gespeicherte Regel verbinden und die angekündigte Witterung übernehmen.
        Hall=new(Market.Dir,s.MarketShift??0);  // ↳ Rekonstruiert den Fachmarkt vor dem Wegenetz, bei alten Höfen in der ursprünglichen Mittellage.
        Map = MapFor(S.Sites);  // ↳ Setzt Map auf MapFor(S.Sites)
        confirmedDeal=DealState();  // ↳ Bindet beim Laden auch die Beträge und den Fortschritt alter Verträge.
        issuedRequest=CurrentTerms();  // ↳ Bindet den Hof an die beim Laden geprüfte Anfrage ohne Änderungen am Speicherformat.
        RememberSale();  // ↳ Auch eine bereits fahrende Ladung für den weiteren Spielverlauf binden.
        RememberFreight();  // ↳ Übernimmt die beim Laden gesondert geprüften Restposten und keine bereits bezahlte Ware.
        Game.Posted = PostEntry;  // ↳ Setzt Game.Posted auf PostEntry
        if (applyWeather) RainOnSoil();  // ↳ Ruft RainOnSoil auf, falls applyWeather
    }  // ↳ Ende von Valley

    public void Personalise(string name, bool male)  // ↳ Definiert die Aktion Personalise
    {  // ↳ Beginn von Personalise
        Player.Name = S.Name = Clean(name);  // ↳ Setzt Player.Name auf S.Name = Clean(name)
        S.Male = male;  // ↳ Setzt S.Male auf male
    }  // ↳ Ende von Personalise

    public void ToggleLights() => S.Lights = !S.Lights;  // ↳ ToggleLights liefert S.Lights = !S.Lights
    WayMap MapFor(IEnumerable<Site> sites)=>new WayMap(sites.Where(b=>b.Solid).SelectMany(b=>b.Obstacles()),sites.Where(b=>b.Kind=="path").Select(b=>b.At),S.Terrain,sites.Where(b=>b.Pavers).Select(b=>b.At)){Extension=Hall}.GuardCorners(sites);  // ↳ Alle Bau-, Lade- und Laufprüfungen teilen dieselben begehbaren Kanten.
    bool Accessible(WayMap map,IEnumerable<Site> all){  // ↳ Definiert Accessible mit Rückgabetyp bool
        var goals=all.Where(x=>x.Entrance).Select(x=>x.Door)  // ↳ Initialisiert goals mit all.Where(x=>x.Entrance).Select(x=>x.Door)…
            .Concat(S.People.Select(x=>x.At))  // ↳ Ergänzt die Argumente von all.Where(x=>x.Entrance)…
            .Concat(S.People.SelectMany(x=>x.Jobs.Select(j=>j.Goal))).Concat(CrewCells());  // ↳ Ergänzt die Argumente von all.Where(x=>x.Entrance)…
        return map.Connected(Home.Door,goals)&&  // ↳ Liefert map.Connected(Home.Door,goals)&& S.People…
            S.People.All(a=>a.Next is not Cell step||map.Edge(a.At,step));  // ↳ Ruft S.People.All auf
    }  // ↳ Ende von Accessible
    void Rebuild(WayMap? checkedMap=null){  // ↳ Definiert die Aktion Rebuild
        Map=checkedMap??MapFor(S.Sites);  // ↳ Setzt Map auf checkedMap oder ersatzweise MapFor(S.Sites)
        foreach(var a in S.People)a.Road.Clear();  // ↳ Verarbeitet jedes a aus S.People
        StaffRerouted();  // ↳ Ruft StaffRerouted auf
        Revision++;  // ↳ Erhöht Revision um eins
    }  // ↳ Ende von Rebuild
    public bool Adjacent(Parcel p)=>S.Land.Any(x=>x.Owner==0&&Math.Abs(x.Key.X-p.Key.X)+Math.Abs(x.Key.Z-p.Key.Z)==1);  // ↳ Adjacent liefert ob es einen Treffer in S.Land gibt
    // Price of a parcel today. The seed sets the base price (BP-011); every parcel the farm already
    // bought on top of its first one adds half of it (BP-010, balance pass in GAME_BALANCE.md).
    public const decimal LandStep=.5m;  // ↳ Initialisiert LandStep mit .5m
    public decimal LandPrice(Parcel p)=>p.Owner!=-1?0:Euro.Round(p.Price*(1+LandStep*Math.Max(0,S.Land.Count(a=>a.Owner==0)-1)));  // ↳ LandPrice liefert je nach p.Owner!=-1 entweder 0 oder Euro.Round(p…
    public Result BuyLand(Cell key){  // ↳ Definiert BuyLand mit Rückgabetyp Result
        var p=S.Land.Find(a=>a.Key==key);  // ↳ Initialisiert p mit S.Land.Find(a=>a.Key==key)
        if(p==null||p.Owner!=-1)return No("Diese Parzelle steht nicht zum Verkauf.");  // ↳ Meldet die Ablehnung „Diese Parzelle steht nicht zum Verkauf.“, falls p==null||p.Owner!=-1
        if(!Adjacent(p))return No("Erst ein angrenzendes Grundstück erwerben.");  // ↳ Meldet die Ablehnung „Erst ein angrenzendes Grundstück erwerben.“, falls !Adjacent(p)
        decimal price=LandPrice(p);  // ↳ Initialisiert price mit LandPrice(p)
        if(F.Money<price)return No($"Für {ParcelArea} m² fehlen {Euro.Show(price-F.Money)}.");  // ↳ Ruft No auf, falls F.Money<price
        Pay("Grundstücke",price);  // ↳ Ruft Pay auf
        S.Land[S.Land.IndexOf(p)]=p with{Owner=0,Price=0};  // ↳ Setzt S.Land[S.Land.IndexOf(p)] auf eine Kopie von p mit angepassten Werten
        for(int i=0;i<S.Sites.Count;i++)if(S.Sites[i] is {Kind:"wood"} b&&Plot(b.At)==p.Key)S.Sites[i]=b with{Owner=0};  // ↳ Wiederholt den Schritt, solange i<S.Sites.Count
        Revision++;  // ↳ Erhöht Revision um eins
        return Yes($"{ParcelArea} m² hinzugekauft   ·   −{Euro.Show(price)}");  // ↳ Ruft Yes auf
    }  // ↳ Ende von BuyLand
    public Result CheckSite(Site proposed,int moving=0,bool occupied=true)=>  // ↳ CheckSite liefert Survey(proposed,moving,occupied,false,out…
        Survey(proposed,moving,occupied,false,out _);  // ↳ Ruft Survey auf
    public Result Survey(Site proposed,int moving,bool occupied,bool showRoute,out List<Cell>? path){  // ↳ Definiert Survey mit Rückgabetyp Result
        path=null;  // ↳ Setzt path auf null
        if(proposed.Fence!=null)return No("Zeichne den Zaun unter Bauen → Holzzaun als ganze Linie.");  // ↳ Nur der Linienbau prüft und berechnet alle Teilstücke gemeinsam.
        if(!proposed.At.Inside||!proposed.ValidBays)return No("Ungültige Lage, Drehung oder Modulzahl.");  // ↳ Meldet die Ablehnung „Ungültige Lage, Drehung oder Modulzahl.“, falls !proposed.At.Inside||!proposed.ValidBays
        if(proposed.Kind=="pot"&&moving==0&&InStore(proposed.Display!)<1)return No("Diesen Kübel zuerst im Fachmarkt abholen.");  // ↳ Meldet die Ablehnung „Diesen Kübel zuerst im Fachmarkt abholen.“, falls proposed.Kind=="pot"&&moving==0&&InStore…
        if(!Plannable(proposed.Kind)&&proposed.Kind is not ("bed" or "pot")||proposed.Dir is <0 or >3)return No("Unbekannter Bauplan.");  // ↳ Nur Baupläne, Bienenstand, Offenstall, Beete und Kübel in gültiger Drehung. Meldet die Ablehnung „Unbekannter Bauplan.“, falls !Plannable(proposed.Kind…
        if(moving!=0){  // ↳ Führt den Zweig aus, wenn moving!=0
            if(HoldsVase(moving))return No(VaseInUse);
            var old=By(moving);  // ↳ Initialisiert old mit By(moving)
            if(old==null||old.Owner!=0||old.Kind!=proposed.Kind||old.Display!=proposed.Display||old.Pavers!=proposed.Pavers||old.Kind=="apple")  // ↳ Eigentum, Art, Belag und feste Pflanzorte schützen.
                return No("Dieses Objekt kannst du nicht versetzen.");  // ↳ Bei unpassenden Ausgangsdaten keinen Umbau erlauben.
            if(LineMoveBlock(old) is {} lineBlock)return No(lineBlock);  // ↳ Die bestehende Spur ist auch dann bindend, wenn der Entwurf nur ein Rasterfeld enthält.
            if(old.Kind=="terrace"){  // ↳ Der Bauentwurf enthält die Möbelpositionen erst beim endgültigen Umzug.
                if(PauseChairBlock(old) is {} reserved)return No(reserved);  // ↳ Bereits der Hinweg zur Pause sperrt den Umzug der ganzen Gruppe.
                if(ChairDeck.Block(proposed,old.ChairColours) is {} chairIssue)return No(chairIssue);  // ↳ Bei geänderter Drehung den Weg von der neuen Tür zu beiden Sitzen prüfen.
                proposed=proposed with{Chairs=old.Chairs};  // ↳ Auch in der Vorschau nur ein tatsächlich am Tisch verbliebenes Dach berücksichtigen.
            }  // ↳ Eine Sperre lässt den bisherigen Tisch und seine Einrichtung unverändert.
            if(old.Door!=proposed.Door&&StaffSiteBlock(moving) is {} reason)return No(reason);  // ↳ Ein neuer Zugang würde den Arbeitsauftrag beim Neuberechnen der Wege verwerfen.
            if(old.Kind=="shed"&&Stored(moving)>0&&(old.X!=proposed.X||old.Z!=proposed.Z||old.Degrees!=proposed.Degrees))  // ↳ Prüft die Bedingung (old.Kind=="shed"&&Stored(moving)>0&&(old.X!=pro…
                return No("Erst die Kühlzelle leeren, dann den Schuppen versetzen.");  // ↳ Meldet die Ablehnung „Erst die Kühlzelle leeren, dann den Schuppen versetzen.“
            if(old.Kind=="pond"&&PoolAt(old.Id)!.Reeds&&proposed.Modules!=old.Modules)  // ↳ Meldet die Ablehnung „Der Pflanzfilter passt nur zur bisherigen Teichgröße.“, falls old.Kind=="pond"&&PoolAt(old.Id)!…
                return No("Der Pflanzfilter passt nur zur bisherigen Teichgröße.");  // ↳ Meldet die Ablehnung „Der Pflanzfilter passt nur zur bisherigen Teichgröße.“
            if(old.Kind=="pond"&&PoolAt(old.Id)!.Total>0)  // ↳ Meldet die Ablehnung „Entnimm den Besatz vor einem Umbau oder gib ihn ab.“, falls old.Kind=="pond"&&PoolAt(old.Id)!…
                return No("Entnimm den Besatz vor einem Umbau oder gib ihn ab.");  // ↳ Meldet die Ablehnung „Entnimm den Besatz vor einem Umbau oder gib ihn ab.“
            if(proposed.Modules<old.Modules)return No($"Mindestens {old.Modules} Module behalten.");  // ↳ Ruft No auf, falls proposed.Modules<old.Modules
        }  // ↳ Ende von Bedingung moving!=0
        return SurveyGround(proposed,moving,occupied,showRoute,out path);  // ↳ Reguläre Baupläne durchlaufen zuerst alle objektspezifischen Prüfungen.
    }  // ↳ Ende der Prüfung regulärer Pläne.
    Result SurveyGround(Site proposed,int moving,bool occupied,bool showRoute,out List<Cell>? path,int sourceTable=0){  // ↳ Der Fuß bleibt wie ein Gebäude gesperrt, nur der zugehörige bisherige Schirm entfällt.
        path=null;  // ↳ Nur eine zugängliche Lage mit angefordertem Weg liefert einen Verlauf.
        if(proposed.Entrance&&(Site.Rotatable(proposed.Kind)||proposed.Angled)&&Land(proposed.Door)?.Owner!=0)return No("Der Eingang muss auf deinem Hof liegen.");  // ↳ Nur bei einem tatsächlichen Eingang muss auch die Tür auf dem Hof liegen.
        if(proposed.Cells().Any(p=>Land(p)?.Owner!=0))return No("Die ganze Fläche muss dir gehören. Wähle die Wiese am Haus.");  // ↳ Nennt neben der Grundstücksgrenze einen Ausgangspunkt für die neue Platzsuche.
        if(!Level(proposed))return No("Erst die Baufläche im Geländemenü einebnen.");  // ↳ Meldet die Ablehnung „Erst die Baufläche im Geländemenü einebnen.“, falls !Level(proposed)
        if(proposed.Kind=="pump"&&S.Sites.Any(x=>x.Outline=="pump"&&x.Id!=moving))return No("Eine Regenstation ist schon gebaut oder in Arbeit.");  // ↳ Meldet die Ablehnung „Eine Regenstation ist schon gebaut oder in Arbeit.“, falls proposed.Kind=="pump"&&S.Sites.Any(x=>x…
        var rest=S.Sites.Where(x=>x.Id!=moving).ToArray();  // ↳ Initialisiert rest mit ein Array aus S.Sites.Where(x=>x.Id!=moving)
        if(proposed.Kind=="apple"&&rest.Any(x=>x.Kind is "apple" or "wood"&&TreeDistanceSquared(proposed,x)<400*400))  // ↳ Meldet die Ablehnung „Zu nah an einem Baum. Mindestens 4 m Abstand.“, falls proposed.Kind=="apple"&&rest.Any(x=>x…
            return No("Zu nah an einem Baum. Mindestens 4 m Abstand.");  // ↳ Meldet die Ablehnung „Zu nah an einem Baum. Mindestens 4 m Abstand.“
        var conflict=rest.FirstOrDefault(proposed.Intersects);  // ↳ Benachbarte Grundrisse dürfen dieselbe Zelle berühren.
        if(conflict!=null)return No($"Überschneidung mit {conflict.Spec.Name}. Verschiebe den Entwurf.");  // ↳ Benennt das tatsächliche Hindernis.
        if(proposed.Kind=="parasol"?rest.Any(x=>x.Id!=sourceTable&&proposed.ParasolHits(x)):  // ↳ Den neuen Mast mit allen anderen Schirmen und hohen Bauwerken vergleichen.
            rest.Any(x=>x.Kind=="parasol"&&x.ParasolHits(proposed)))return No("Das Schirmdach braucht mehr Abstand. Verschiebe den Entwurf.");  // ↳ Auch ein später errichtetes oder versetztes Gebäude muss das Dach freihalten.
        if(rest.Any(proposed.BlocksEntrance))return No("Eingang freihalten.");  // ↳ Erhält öffentliche und eigene Zugänge.
        if(proposed.Entrance&&(!proposed.Door.Inside||rest.Any(x=>x.BlocksEntrance(proposed))))return No("Der Eingang wäre blockiert.");  // ↳ Prüft die neue Tür auch in umgekehrter Baureihenfolge.
        if(proposed.Solid){  // ↳ Schützt Personen und laufende Aufträge vor dem Buchen.
            if(occupied&&(S.People.Any(a=>proposed.Closes(a.At)||a.Next is Cell next&&proposed.Closes(next))||CrewStands(proposed)))return No("Person im Baugebiet. Bitte Platz lassen.");  // ↳ Berücksichtigt den Platzbedarf eines Fußgängers.
            var all=rest.Append(proposed).ToList();var map=MapFor(all);  // ↳ Initialisiert all mit eine Liste aus rest.Append(proposed)
            if(!Accessible(map,all))return No("Der Bau versperrt einen Zugang oder laufenden Weg.");  // ↳ Meldet die Ablehnung „Der Bau versperrt einen Zugang oder laufenden Weg.“, falls !Accessible(map,all)
            if(showRoute&&proposed.Entrance)path=map.Find(Home.Door,proposed.Door);  // ↳ Setzt path auf map.Find(Home.Door,proposed.Door), falls showRoute&&proposed.Entrance
        }else if(!Map.Connected(Home.Door,[proposed.At]))return No("Hier führt kein Weg hin.");  // ↳ Ende von Bedingung proposed.Solid
        return Yes(proposed.Spec.Name);  // ↳ Ruft Yes mit proposed.Spec.Name auf
    }  // ↳ Ende von Survey
    public Result Build(string kind,Cell at,int dir=0,int moving=0,int extension=0){  // ↳ Definiert Build mit Rückgabetyp Result
        if(Busy)return No("Schließe zuerst die laufenden Arbeiten ab.");  // ↳ Meldet die Ablehnung „Schließe zuerst die laufenden Arbeiten ab.“, falls Busy
        if(!Plannable(kind))return No("Bitte einen Bauplan wählen.");  // ↳ Baupläne, Bienenstand und Offenstall. Meldet die Ablehnung „Bitte einen Bauplan wählen.“, falls !Plannable(kind)
        if(kind=="apple"){if(moving!=0)return No("Obstbäume bleiben am Pflanzort.");dir=0;}  // ↳ Führt den Zweig aus, wenn kind=="apple"
        var old=By(moving);  // ↳ Initialisiert old mit By(moving)
        if(moving!=0&&(old==null||old.Owner!=0||old.Kind!=kind))return No("Dieses Objekt kannst du nicht versetzen.");  // ↳ Meldet die Ablehnung „Dieses Objekt kannst du nicht versetzen.“, falls moving!=0&&(old==null||old.Owner!=0||old…
        if(old!=null&&extension!=0&&extension!=old.Extension)return No("Beim Versetzen bleibt die Modulzahl erhalten.");  // ↳ Meldet die Ablehnung „Beim Versetzen bleibt die Modulzahl erhalten.“, falls old!=null&&extension!=0&&extension!=old…
        var obj=new Site(old?.Id??F.Next,kind,at,dir,0){Extension=old?.Extension??extension,Pavers=old?.Pavers??false,Skew=old?.Skew??0,Pivot=old?.Pivot,ExtraRows=old?.ExtraRows??0};  // ↳ Ermittelt obj für Build.
        return BuildSite(obj,moving);  // ↳ Liefert BuildSite(obj,moving)
    }  // ↳ Ende von Build
    public decimal BuildCost(Site proposed,int moving)=>moving==0?(proposed.Kind=="lamp"&&InStore("lamp")>0||proposed.Kind=="apple"&&SaplingReady(proposed)?0:proposed.Price+BuildFee(proposed.Kind)):  // ↳ Ein neues Gewächshaus oder ein neuer Schuppen enthält die Baugebühr (BuildFees.cs), Versetzen und Erweitern nicht.
        Math.Max(0,proposed.Price-(By(moving)?.Price??0));  // ↳ Ruft Math.Max auf
    public Result BuildSite(Site design,int moving=0){  // ↳ Definiert BuildSite mit Rückgabetyp Result
        if(Busy)return No("Schließe zuerst die laufenden Arbeiten ab.");  // ↳ Meldet die Ablehnung „Schließe zuerst die laufenden Arbeiten ab.“, falls Busy
        string kind=design.Kind;  // ↳ Initialisiert kind mit design.Kind
        if(!Plannable(kind)&&kind!="pot"||design.Owner!=0||design.Arc!=null||moving==0&&design.Pavers)  // ↳ Eigene Baupläne samt Bienenstand, Offenstall und Kübel, ohne Bogenform und ohne geschenkten Belag.
            return No("Bitte einen eigenen Bauplan wählen.");  // ↳ Meldet die Ablehnung „Bitte einen eigenen Bauplan wählen.“
        var old=By(moving);  // ↳ Initialisiert old mit By(moving)
        if(design.Chairs!=null&&design.Chairs!=old?.Chairs)return No("Ändere die Einrichtung erst an der aufgestellten Terrasse.");  // ↳ Ein Bauplan kann keinen kostenlosen Anstrich mitbringen.
        var obj=design with{Id=old?.Id??F.Next,Chairs=old?.Chairs};  // ↳ Beim Umsetzen stammen Farben und Stuhlpositionen allein von der vorhandenen Terrasse.
        var test=CheckSite(obj,moving);  // ↳ Initialisiert test mit CheckSite(obj,moving)
        if(!test.Ok)return test;  // ↳ Liefert test, falls !test.Ok
        if(kind=="apple")return PrepareSapling(obj);  // ↳ Liefert PrepareSapling(obj), falls kind=="apple"
        decimal cost=BuildCost(obj,moving);  // ↳ Initialisiert cost mit BuildCost(obj,moving)
        if(F.Money<cost)return No($"Es fehlen {Euro.Show(cost-F.Money)}.");  // ↳ Ruft No auf, falls F.Money<cost
        if(!Euro.Valid(F.Log.Cost+cost))return No("Der heutige Buchungsrahmen ist ausgeschöpft.");  // ↳ Meldet die Ablehnung „Der heutige Buchungsrahmen ist ausgeschöpft.“, falls !Euro.Valid(F.Log.Cost+cost)
        bool assembly=kind=="lamp"&&moving==0&&cost==0;  // ↳ Initialisiert assembly mit kind=="lamp"&&moving==0&&cost==0
        if(!assembly&&kind=="lamp"&&moving==0&&PendingPurchase is {} pending&&  // ↳ Ruft No auf, falls !assembly&&kind=="lamp"&&moving=…
            pending.Slice(pending.Delivered,pending.Total()).Any(x=>x.Line.Key=="lamp"))  // ↳ Ruft Any mit x=>x.Line.Key=="lamp" auf
            return No("Der bezahlte Bausatz ist noch nicht am Haus. Schließe die Abholung ab.");  // ↳ Ruft No auf
        Pay(ConstructionAccount,cost,kind,site:obj.Id);  // ↳ Ruft Pay auf
        if(assembly)S.Retail!.Installed++;  // ↳ Erhöht S.Retail!.Installed um eins, falls assembly
        if(old!=null)S.Sites.Remove(old);else F.Next++;  // ↳ Entfernt old aus S.Sites, falls old!=null
        Install(obj,old);  // ↳ Ruft Install auf
        if(kind=="pot")return Yes($"{obj.Spec.Name} im Garten · noch {InStore(obj.Display!)} im Lager.");  // ↳ Ruft Yes auf, falls kind=="pot"
        if(assembly)return Yes("Hofleuchte aufgebaut · ein Bausatz aus dem Lager verwendet.");  // ↳ Ruft Yes auf, falls assembly
        if(kind=="pond")return Yes($"Fischteich   ·   {8*obj.Modules} Plätze   ·   −{Euro.Show(cost)}");  // ↳ Ruft Yes auf, falls kind=="pond"
        if(old!=null&&cost>0)return Yes($"Lager erweitert   ·   +{40*(obj.Modules-old.Modules)} Plätze   ·   −{Euro.Show(cost)}");  // ↳ Ruft Yes auf, falls old!=null&&cost>0
        return Yes(moving!=0?$"{obj.Spec.Name} versetzt":$"{obj.Spec.Name} aufgebaut   ·   −{Euro.Show(cost)}");  // ↳ Ruft Yes auf
    }  // ↳ Ende von BuildSite
    // Turnkey construction and the last manual operation activate the same facilities.
    int ConstructionDay=>F.Day>1?F.Day:0;  // ↳ ConstructionDay liefert je nach F.Day>1 entweder F.Day oder 0
    void Install(Site obj,Site? old){  // ↳ Definiert die Aktion Install
        string kind=obj.Kind;  // ↳ Initialisiert kind mit obj.Kind
        S.Sites.Add(obj with{BuiltDay=old?.BuiltDay??ConstructionDay});  // ↳ Ergänzt obj with{BuiltDay=old?… in S.Sites
        if(kind==Pasture.Kind&&old==null)InstallFold(obj);  // ↳ Ein neuer Offenstall bekommt seine Tiergruppe mit gefüllter Tränke, Versetzen behält sie.
        if(kind=="pump"&&old==null)S.Water.Program=new(ServicedAt:S.Water.Pumped);  // ↳ Setzt S.Water.Program auf eine neue Instanz mit (ServicedAt:S.Water.Pumped), falls kind=="pump"&&old==null
        if(kind=="pond"&&old==null)Waters.Pools.Add(new(){Id=obj.Id});  // ↳ Ergänzt new(){Id=obj.Id} in Waters.Pools, falls kind=="pond"&&old==null
        if(kind=="coop"&&old==null)S.Flocks.Add(new(){Id=obj.Id});  // ↳ Ergänzt new(){Id=obj.Id} in S.Flocks, falls kind=="coop"&&old==null
        if(kind=="hive"&&old==null)InstallHive(obj);  // ↳ Ein neuer Bienenstand bringt eine leere Beute mit, beim Versetzen bleibt das Volk.
        if(kind=="kitchen"&&old==null){  // ↳ Führt den Zweig aus, wenn kind=="kitchen"&&old==null
            S.Workshops.Add(new(){Id=obj.Id});  // ↳ Ergänzt new(){Id=obj.Id} in S.Workshops
            F.Up["kitchen"]++;  // ↳ Erhöht F.Up["kitchen"] um eins
        }  // ↳ Ende von Bedingung kind=="kitchen"&&old==null
        if(kind=="shed")F.Up["house"]+=obj.Modules-(old?.Modules??0);  // ↳ Ergänzt F.Up["house"] um obj.Modules-(old?.Modules??0), falls kind=="shed"
        if(kind=="glass"){  // ↳ Führt den Zweig aus, wenn kind=="glass"
            if(old==null)F.Tiles.Add(new(){Id=obj.Id});  // ↳ Ergänzt new(){Id=obj.Id} in F.Tiles, falls old==null
            F.Find(obj.Id)!.Pos=new(obj.At.X,obj.At.Z);  // ↳ Setzt F.Find(obj.Id)!.Pos auf eine neue Instanz mit (obj.At.X,obj.At.Z)
        }  // ↳ Ende von Bedingung kind=="glass"
        Rebuild();  // ↳ Ruft Rebuild auf
    }  // ↳ Ende von Install
    string? StaffSiteBlock(int id)=>AssignedWorker(id) is {} worker?  // ↳ Auch vorgemerkte Arbeiten binden den Zugang zum Ziel.
        $"{worker.Name} hat hier einen Auftrag. Warte oder stoppe alle Aufträge dieser Person.":null;  // ↳ Dieselbe Freigabe gilt für Abbau und Versetzen.
    public Result CanRemoveSite(int id){
        if(HoldsVase(id))return No(VaseInUse);
        if(Busy)return No("Schließe die laufenden Arbeiten ab.");  // ↳ Meldet die Ablehnung „Schließe die laufenden Arbeiten ab.“, falls Busy
        var b=By(id);if(b==null||b.Owner!=0||b.Kind is "hut" or "well")return No("Das Objekt kann nicht abgebaut werden.");  // ↳ Initialisiert b mit By(id)
        if(b.Kind is "bistro" or "planter")return No("Stelle das Stück über seine Karte zurück auf die Terrasse.");  // ↳ Ein freier Standort ist keine eigene Anschaffung.
        if(b.Chairs is {Stored:>0})return No("Stelle die eingelagerten Stücke über die Hofsuche wieder auf.");  // ↳ Beim Rückbau darf kein Möbelstück im Lager verloren gehen.
        if(b.Chairs is {} set&&(set.GardenTable!=null||set.GardenGrass!=null||set.GardenLilac!=null||set.GardenWhite!=null))return No("Stelle erst den Tisch und die Kübel zurück auf die Terrasse.");  // ↳ Keine verwaisten Stücke beim Abbau.
        if(b.Kind=="chair")return No("Stelle den Stuhl über seine Karte zurück an den Tisch.");  // ↳ Der Stellplatz ist kein selbständig gekauftes Möbel.
        if(b.Kind=="parasol")return No("Stelle den Schirm über seine Karte zurück an den Tisch.");  // ↳ Den Fuß niemals losgelöst vom ursprünglichen Kauf abbauen.
        if(b.Chairs?.GardenParasol!=null)return No("Stelle zuerst den Schirm an den Tisch zurück.");  // ↳ Den Tisch als Bezug für die auswärtige Einrichtung erhalten.
        if(b.Chairs is {} chairs&&(chairs.GardenOne!=null||chairs.GardenTwo!=null))return No("Stelle zuerst alle Gartenstühle an den Tisch zurück.");  // ↳ Beim Abbauen der Terrasse dürfen keine verwaisten Standorte bleiben.
        if(b.Kind=="yard"&&(PendingPurchase?.Yard==id||WorkAt(id)!.Delivered.Count!=0))return No("Zuerst den Transport abschließen und Material zurückholen.");  // ↳ Meldet die Ablehnung „Zuerst den Transport abschließen und Material zurückholen.“, falls b.Kind=="yard"&&(PendingPurchase?.Yard=…
        if(b.Kind=="pond"&&PoolAt(id)!.Total>0)return No("Erst die Fische entnehmen oder abgeben.");  // ↳ Meldet die Ablehnung „Erst die Fische entnehmen oder abgeben.“, falls b.Kind=="pond"&&PoolAt(id)!.Total>0
        if(b.Kind=="coop"&&!S.Flocks.Single(x=>x.Id==id).CanRemove)  // ↳ Meldet die Ablehnung „Der Stall muss vor dem Abbau leer sein.“, falls b.Kind=="coop"&&!S.Flocks.Single(x=>x.Id…
            return No("Der Stall muss vor dem Abbau leer sein.");  // ↳ Meldet die Ablehnung „Der Stall muss vor dem Abbau leer sein.“
        if(b.Kind=="kitchen"&&Stove(id)!.Batches.Count+Stove(id)!.Cooled>0)  // ↳ Auch Gläser auf der Abkühlfläche müssen vorher abgeholt sein.
            return No("Erst die Gläser fertigstellen und abholen.");  // ↳ Meldet die Ablehnung „Erst die Gläser fertigstellen und abholen.“
        if(FittingBlock(id) is {} fitted)return No(fitted);  // ↳ Einbauten zuerst ausbauen, ihre Teile gehen zurück ins Hauslager (BP-021.32).
        if(b.Kind==HouseKind&&HomeBlock(b) is {} home)return No(home);  // ↳ Der Rückkauf der Möbel muss in die Kasse passen (BP-021.37).
        if(b.Kind=="shed"&&Cold(id)!=null)return No("Erst die Kühlzellen leeren und abbauen.");  // ↳ Meldet die Ablehnung „Erst die Kühlzellen leeren und abbauen.“, falls b.Kind=="shed"&&Cold(id)!=null
        if(b.Kind=="shed"&&F.Free(false)<40*b.Modules)return No($"Im Haus müssen {40*b.Modules} Plätze frei sein.");  // ↳ Ruft No auf, falls b.Kind=="shed"&&F.Free(false)<40*b…
        if(b.Kind==Pasture.Kind&&FoldBlock(id) is {} fold)return No(fold);  // ↳ Tiere und Mist bleiben nie ohne Offenstall zurück.
        if(b.Form?.Slice!=null)return No("Zuerst die leeren Bereiche unter Mischkultur vereinen.");  // ↳ Meldet die Ablehnung „Zuerst die leeren Bereiche unter Mischkultur vereinen.“, falls b.Form?.Slice!=null
        if(b.Grows&&F.Find(id)!.Crop!="")return No("Ernte zuerst die Pflanzen.");  // ↳ Meldet die Ablehnung „Ernte zuerst die Pflanzen.“, falls b.Grows&&F.Find(id)!.Crop!=""
        if(b.Kind=="pump"&&S.Water.Reserve>0)return No("Verbrauche das Wasser oder leere die Tonne an der Station.");  // ↳ Meldet die Ablehnung „Verbrauche das Wasser oder leere die Tonne an der Station.“, falls b.Kind=="pump"&&S.Water.Reserve>0
        if(b.Kind=="hive"&&Colony(id) is {Empty:false})return No("Gib zuerst das Volk am Bienenstand ab.");  // ↳ Ein Bienenstand wird nur mit leerer Beute abgebaut.
        if(b.Kind=="apple"&&Fruit(b.Id)!.Fruit!=0)return No($"Erst die {FruitOf(b.Cultivar).Plural} abpflücken.");  // ↳ Ruft No auf, falls b.Kind=="apple"&&Fruit(b.Id)!.Fruit!=0
        if(b.Kind=="apple"&&Fruit(b.Id)!.Ground>0)return No("Wähle zuerst „Fallobst auflesen“. Die Kiste bleibt nach dem Abbau erhalten.");  // ↳ Beim Entfernen des Baums würde auch das darunter liegende Obst verschwinden.
        if(StaffSiteBlock(id) is {} reason)return No(reason);  // ↳ Schützt die zugeteilte Arbeit auch beim Abbau.
        return Yes(b.Spec.Name);  // ↳ Ruft Yes mit b.Spec.Name auf
    }  // ↳ Ende von CanRemoveSite
    public Result Dismantle(int id)=>Dismantle(id,null);  // ↳ Der gewöhnliche Abbau gibt keine Topfreste zum Wegwerfen frei.
    public Result Dismantle(int id,PotLoss? accepted){  // ↳ Nur eine noch passende Bestätigung darf den Rest dieser Küche verwerfen.
        var check=CanRemoveSite(id);  // ↳ Initialisiert check mit CanRemoveSite(id)
        if(!check.Ok)return check;  // ↳ Laufende Arbeiten und wartende Gläser bleiben in beiden Fällen geschützt.
        if((accepted!=null||By(id)?.Kind=="kitchen")&&KitchenLoss(id)!=accepted)  // ↳ Noch vor der ersten Änderung am Hof alle angezeigten Mengen erneut vergleichen.
            return No("Topfreste vor dem Abbau erneut prüfen und bestätigen.");  // ↳ Auch nach einer vollständigen Entnahme gilt eine frühere Warnung nicht mehr.
        var b=By(id)!;  // ↳ Initialisiert b mit By(id)!
        decimal resale=b.Kind==HouseKind?HomeResale(b):0;  // ↳ Möbel des Eigenheims gehen zum halben Katalogpreis an den Möbelhandel (BP-021.37).
        if(F.Find(id)!=null)KeepEstablished();  // ↳ Fällt ein Beet weg, bleibt ein laufender Hof laufend (BP-136.09).
        foreach(var group in S.Zones)group.Beds.Remove(id);  // ↳ Verarbeitet jedes group aus S.Zones
        S.Zones.RemoveAll(group=>group.Beds.Count==0);  // ↳ Ruft S.Zones.RemoveAll auf
        S.Trees.RemoveAll(t=>t.Id==id);  // ↳ Ruft S.Trees.RemoveAll mit t=>t.Id==id auf
        if(b.Kind=="pond")Waters.Pools.RemoveAll(x=>x.Id==id);  // ↳ Ruft Waters.Pools.RemoveAll mit x=>x.Id==id auf, falls b.Kind=="pond"
        if(b.Kind=="coop")S.Flocks.RemoveAll(x=>x.Id==id);  // ↳ Ruft S.Flocks.RemoveAll mit x=>x.Id==id auf, falls b.Kind=="coop"
        if(b.Kind=="hive")S.Apiary?.Hives.RemoveAll(x=>x.Id==id);  // ↳ Die leere Beute geht mit dem Stand.
        if(b.Kind=="kitchen"){S.Workshops.RemoveAll(x=>x.Id==id);F.Up["kitchen"]--;}  // ↳ Führt den Zweig aus, wenn b.Kind=="kitchen"
        if(b.Kind=="shed")F.Up["house"]-=b.Modules;  // ↳ Zieht b.Modules von F.Up["house"] ab, falls b.Kind=="shed"
        if(b.Kind=="pump")S.Water.RemoveStation();  // ↳ Ruft S.Water.RemoveStation auf, falls b.Kind=="pump"
        if(b.Kind=="yard")S.Retail!.Works!.Remove(id);  // ↳ Entfernt id aus S.Retail!.Works!, falls b.Kind=="yard"
        if(b.Kind==Pasture.Kind)S.Pasture?.Herds.RemoveAll(h=>h.Id==id);  // ↳ Die leere Tiergruppe geht mit dem Stall, Heuboden und Misthaufen bleiben.
        S.Disconnected?.Remove(id);  // ↳ Setzt Dismantle fort
        if(S.Glass?.RemoveAll(g=>g.Site==id)>0&&S.Glass.Count==0)S.Glass=null;  // ↳ Öffner und Gewebe gehen mit dem Gewächshaus, ohne Rest im Spielstand.
        S.Water.Quality?.Leach(id,1);  // ↳ Setzt Dismantle fort
        RemoveNature(id);  // ↳ Ruft RemoveNature mit id auf
        ClearMarks(m=>m.Site==id);  // ↳ Entfernt erst nach zulässigem Abbau auch alle Teilkennzeichen des Objekts.
        F.Tiles.RemoveAll(t=>t.Id==id);S.Sites.Remove(b);Rebuild();  // ↳ Ruft F.Tiles.RemoveAll mit t=>t.Id==id auf
        if(resale>0){Game.BookMoney(FurnitureSale,resale);return Yes($"{b.Spec.Name} entfernt   ·   Einrichtung für {Euro.Show(resale)} zurückverkauft.");}  // ↳ Die Anlagenkarten gehen beim Tagesabschluss ab.
        return Yes(b.Spec.Name+(b.Kind=="pot"?" zurück im Lager.":" entfernt."));  // ↳ Ruft Yes auf
    }  // ↳ Ende von Dismantle
}  // ↳ Ende von Valley
