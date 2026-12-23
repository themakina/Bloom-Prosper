using Bloom;  // ↳ Importiert Bloom
using System.Text.Json.Serialization;  // ↳ Importiert System.Text.Json.Serialization
using static Bloom.Result;  // ↳ Importiert Bloom.Result
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public sealed record SaplingSpot(Cell At,FinePoint Pivot);  // ↳ Der Zugang kann bei freier Pflanzung mehr als einen Meter vom Stamm entfernt sein.

public sealed record TaskOrder(string Tool,Cell Goal,int Id=0,string K="",int Q=0,int Units=0,int Buyer=0){  // ↳ Definiert den Datensatz TaskOrder
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public int? Chair {get;init;}  // ↳ Nur eine einmalige Sitzwahl gehört in den Auftrag. Ältere Pausen folgen dem gespeicherten Pausenplatz.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public int? GardenSeat {get;init;}  // ↳ Nur bei einer Pause auf der Wiese die Kennung des tatsächlich gewählten Stuhls festhalten.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Piece {get;init;}  // ↳ Stück im Eigenheim, an dem Schlaf, Mahlzeit, Trinken oder Pause stattfinden (BP-021.41), sonst 0.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public SaplingSpot? TreeSpot {get;init;}  // ↳ Nur freie Pflanzaufträge benötigen einen eigenen Stammort.
    internal Site SaplingSite(int id)=>new(id,"apple",TreeSpot?.At??Goal.Offset(0,-1),0,0){Cultivar=K==""?null:K,Pivot=TreeSpot?.Pivot};  // ↳ Bei alten Aufträgen liegt der Stamm genau ein Feld nördlich des Zugangs.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public BedOutline? Form {get;init;}  // ↳ Definiert die Eigenschaft Form vom Typ BedOutline?
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public bool CutBack {get;init;}  // ↳ Definiert die Eigenschaft CutBack vom Typ bool
    internal Site BedSite(int id)=>new(id,"bed",Goal,0,0){Raised=Raised,Form=Form};  // ↳ BedSite liefert eine neue Instanz mit (id,"bed",Goal,0,0)
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public bool Raised {get;init;}  // ↳ Definiert die Eigenschaft Raised vom Typ bool
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Density {get;init;}  // ↳ Definiert die Eigenschaft Density vom Typ int
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Request {get;init;}  // ↳ Definiert die Eigenschaft Request vom Typ int
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int WakeDay {get;init;}  // ↳ Definiert die Eigenschaft WakeDay vom Typ int
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public decimal Agreed {get;init;}  // ↳ Definiert die Eigenschaft Agreed vom Typ decimal
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public bool Direct {get;init;}  // ↳ Definiert die Eigenschaft Direct vom Typ bool
    // Total quoted percentage on both sides of the agreement. Zero denotes a legacy price.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int BidPoints {get;init;}  // ↳ Definiert die Eigenschaft BidPoints vom Typ int
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public bool RegionalPrice {get;init;}  // ↳ Kennzeichnet neue Markt- und Standzusagen auf beiden Seiten. Fehlt bei Altaufträgen.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public bool Cents {get;init;}  // ↳ Definiert die Eigenschaft Cents vom Typ bool
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public decimal UnitPrice {get;init;}  // ↳ Definiert die Eigenschaft UnitPrice vom Typ decimal
    // Null retains the full reservoir for existing saves. Zero means just the crop's current demand.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public int? WaterTarget {get;init;}  // ↳ Definiert die Eigenschaft WaterTarget vom Typ int?
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public FilterPower? Supply {get;init;}  // ↳ Die bestätigte Stromaufteilung an den Auftrag am Brunnen binden.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public int? WaterCap {get;init;}  // ↳ Nur Gießaufträge mit einer bei der Regel bestätigten Grenze behalten sie bis zur vollständigen Gabe.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public decimal? DoseLitres {get;init;}  // ↳ Definiert die Eigenschaft DoseLitres vom Typ decimal?
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public decimal? NeedCap {get;init;}  // ↳ Beim begrenzten Pflegeweg höchstens die bestätigte Bedarfsmenge je Beet.
    internal bool ValidNeedCap(Tile? bed)=>NeedCap==null||Tool=="water"&&bed!=null&&WaterTarget==null&&WaterCap==null&&  // ↳ Weder freie Zielwerte noch das Tageslimit der Betriebsregel mit dem Pflegeweg vermischen.
        NeedCap>0&&Irrigation.ValidPour(NeedCap,bed)&&(PourLeft==0?DoseLitres==0:DoseLitres==null&&NeedCap==PourLeft);  // ↳ Beim Nachfüllen ausschließlich die offene Restmenge zulassen.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Cut {get;init;}  // ↳ Definiert die Eigenschaft Cut vom Typ int
    // Je Feld der Schnittmaske sieben Bit: 0 mäht den ganzen Meter wie bisher, 1 bis 99 nur so viele Hundertstel (BP-046.03).
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public long Share {get;init;}  // ↳ Hält die tatsächlich überstrichenen Zehntelmeter des runden Mähpinsels je Halt fest.
    // Seed lot of a sowing, fixed when the order is placed (0 = trade seed),
    // and the bed of the pollen donor of a cross.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Line {get;init;}  // ↳ Definiert die Eigenschaft Line vom Typ int
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Mate {get;init;}  // ↳ Definiert die Eigenschaft Mate vom Typ int
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public decimal PourLeft {get;init;}  // ↳ Definiert die Eigenschaft PourLeft vom Typ decimal
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public decimal PourGoal {get;init;}  // ↳ Definiert die Eigenschaft PourGoal vom Typ decimal
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int SeedUnits {get;init;}  // ↳ Definiert die Eigenschaft SeedUnits vom Typ int
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public PlantOffset[]? SeedPoints {get;init;}  // ↳ Speichert die Reihenfolge der angeklickten Pflanzstellen bis zur Aussaat.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int SpotCount {get;init;}  // ↳ Prüft die reservierte Pflanzenzahl unabhängig von der Länge der geladenen Punktliste.
    [JsonIgnore] public int SeedCost=>Tool!="sow"?0:SeedUnits>0?SeedUnits:Planting.For(Valley.Content.Goods[K],Density).Portions;  // ↳ SeedCost liefert je nach Tool!="sow" entweder 0 oder SeedUnits>0?SeedU…
}  // ↳ Ende von TaskOrder
// Visual receipt of the latest handover. Never a second, saleable stock of goods.
public sealed record Purchase(string K,int Units);  // ↳ Definiert den Datensatz Purchase
public sealed record Garb(int Shirt,int Pants,int Oilskin,int Hat)  // ↳ Eine Garnitur merkt sich auch das Ölzeug für Niederschlag
{  // ↳ Prüft alle Farb- und Schnittindizes vor dem Modellaufbau
    internal bool Valid=>Shirt is >=0 and <6&&Pants is >=0 and <3&&Oilskin is >=0 and <4&&Hat is >=0 and <3;  // ↳ Nur vorhandene Stoffe und Kopfbedeckungen zulassen
}  // ↳ Die Spuren verwaltet die Person getrennt von der Stoffwahl

public sealed record Attire(int Frame,int Skin,int Style,int Hair,Garb Work,Garb Leisure,bool Visiting)  // ↳ Körper und Frisur gelten für beide Garnituren
{  // ↳ Die Ausgangswerte entsprechen der bisherigen Figur
    public static Attire First(bool male)=>new(male?1:0,0,male?0:1,0,new(male?1:0,0,0,0),new(2,1,1,1),false);  // ↳ Freizeit beginnt mit grünem Hemd und ohne Kappe
    [JsonIgnore] public Garb Active=>Visiting?Leisure:Work;  // ↳ Einen Wechsel nur über das gewählte Fach vornehmen
    internal bool Valid=>Frame is 0 or 1&&Skin is >=0 and <4&&Style is >=0 and <3&&Hair is >=0 and <4&&Work is {Valid:true}&&Leisure is {Valid:true};  // ↳ Unvollständige und unbekannte Kombinationen ablehnen
}  // ↳ Die Werte sind nach der Freigabe unveränderlich

public sealed class Agent  // ↳ Definiert die Klasse Agent
{  // ↳ Beginn von Agent
    public int Id;  // ↳ Legt Id vom Typ int an
    public decimal Wallet;  // ↳ Legt Wallet vom Typ decimal an
    public int Visits;  // ↳ Legt Visits vom Typ int an
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public Purchase? Shopping;  // ↳ Legt Shopping vom Typ Purchase? an
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public PaySlip? LastPay;  // ↳ Legt LastPay vom Typ PaySlip? an
    public string Name="";  // ↳ Initialisiert Name mit ""
    public Cell At;  // ↳ Legt At vom Typ Cell an
    public Cell? Next;  // ↳ Legt Next vom Typ Cell? an
    public double Alpha,Metres,Rest,Work;  // ↳ Legt Alpha, Metres, Rest, Work vom Typ double an
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int SoilMarks;  // ↳ Legt SoilMarks vom Typ int an
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public Attire? Clothes;  // ↳ Alte Höfe tragen unverändert die gewohnte Arbeitskleidung
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int StoredMarks;  // ↳ Die abgelegte Garnitur behält ihre eigenen Arbeitsspuren
    internal bool ValidClothes=>Clothes==null?StoredMarks==0:Id==0&&Clothes.Valid&&StoredMarks is >=0 and <=100;  // ↳ Nur die Hoffigur besitzt einen Schrank
    public int MarksFor(bool visiting)=>visiting==(Clothes?.Visiting??false)?SoilMarks:StoredMarks;  // ↳ Vor der Freigabe beide Fächer ohne Umbuchung zeigen
    // Accumulate on successful work only, never per frame or queued action.
    internal void Stain(TaskOrder job,int moisture){  // ↳ Definiert die Aktion Stain
        int exposure=job.Tool switch{  // ↳ Initialisiert exposure mit den passenden Fall für job.Tool
            "earth" or "hoe" or "sift"=>24,  // ↳ Für "earth" or "hoe" or "sift" gilt 24
            "uproot" or "plant" or "weed" or "blend" or "fish_filter"=>16,  // ↳ Für "uproot" or "plant" or… gilt 16
            "harvest" or "sow" or "feed" or "fish_clean"=>10,  // ↳ Für "harvest" or "sow" or… gilt 10
            "water" or "roots" or "mow" or "hen_care"=>6,  // ↳ Für "water" or "roots" or… gilt 6
            _=>0  // ↳ Für _ gilt 0
        };  // ↳ Ende von Stain
        SoilMarks=Math.Min(100,SoilMarks+exposure*(100+moisture)/100);  // ↳ Setzt SoilMarks auf den kleineren Wert aus (100,SoilMarks+exposure*(100+moisture)/100…
    }  // ↳ Ende von Stain
    public List<TaskOrder> Jobs=[];  // ↳ Initialisiert Jobs mit []
    [JsonIgnore] public Queue<Cell> Road=new();  // ↳ Initialisiert Road mit eine neue Instanz mit ()
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public List<int>? Dispatch;  // ↳ Legt Dispatch vom Typ List<int>? an
    public double X=>At.X+.5+((Next?.X??At.X)-At.X)*Alpha;  // ↳ X liefert At.X+.5+((Next?.X??At.X)-At.X)*Alpha
    public double Z=>At.Z+.5+((Next?.Z??At.Z)-At.Z)*Alpha;  // ↳ Z liefert At.Z+.5+((Next?.Z??At.Z)-At.Z)*Alpha
    public string Action=>Next!=null?Jobs.FirstOrDefault()?.Tool is "sell" or "deliver" or "return" or "unload" or "handout" or "recall"?"carry":"walk":  // ↳ Action liefert je nach Next!=null entweder Jobs.FirstOrDefau… oder Work<=0?"idle":Jo…
        Work<=0?"idle":Jobs.FirstOrDefault()?.Tool??"idle";  // ↳ Verknüpft die Teilausdrücke mit <=
}  // ↳ Ende von Agent
internal sealed class TradeLoad : IEquatable<TradeLoad>  // ↳ Eine Vorschau bindet die genaue Entnahme, reserviert aber noch keine Ware.
{  // ↳ Die Nummern bleiben ausschließlich im flüchtigen Angebot.
    readonly int[] ids;  // ↳ Ein Eintrag je Stück erhält auch mehrfache Entnahmen aus derselben Charge.
    internal TradeLoad(IEnumerable<int> selected)=>ids=selected.ToArray();  // ↳ Die Auswahl unabhängig von später veränderten Listen festhalten.
    internal List<int> Copy()=>[..ids];  // ↳ Der Transport erhält erst nach dem Vergleich eine eigene veränderliche Liste.
    public bool Equals(TradeLoad? other)=>other!=null&&ids.AsSpan().SequenceEqual(other.ids);  // ↳ Zwei Abfragen müssen dieselben Nummern in gleicher Reihenfolge liefern.
    public override bool Equals(object? obj)=>Equals(obj as TradeLoad);  // ↳ Auch im Angebotsvergleich zählt der Inhalt statt der Listenadresse.
    public override int GetHashCode(){  // ↳ Gleich zusammengesetzte Ladungen liefern denselben Vergleichswert.
        var code=new HashCode();foreach(int id in ids)code.Add(id);return code.ToHashCode();  // ↳ Über die Freigabe entscheidet immer der vollständige Vergleich.
    }  // ↳ Ende der Wertberechnung.
}  // ↳ Ende der unveränderlichen Entnahmevorschau.
public sealed record Trade(int Stall,int Buyer,string K,int Q,int Units,decimal Price,double Metres,double Minutes,bool Staff){  // ↳ Definiert den Datensatz Trade
    public int Request {get;init;}  // ↳ Definiert die Eigenschaft Request vom Typ int
    public decimal UnitPrice {get;init;}  // ↳ Definiert die Eigenschaft UnitPrice vom Typ decimal
    [JsonIgnore] internal TradeLoad? Load {get;init;}  // ↳ Die Ladung nimmt am Wertvergleich teil. Laufende Aufträge behalten ihr bisheriges Speicherformat.
    public int SelectedBuyer {get;init;}  // ↳ Definiert die Eigenschaft SelectedBuyer vom Typ int
    internal int BidPoints {get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public bool BoundFlowers {get;init;}
}  // ↳ Ende von Trade
public sealed partial class Valley  // ↳ Definiert die Klasse Valley
{  // ↳ Beginn von Valley
    // Der freie Mittelgang besitzt dieselbe Lage wie das gedrehte Haus. Der übrige Grundriss bleibt gesperrt.
    public const int AisleMin=55,AisleMax=320;  // ↳ Abstand in Zentimetern hinter der Schiebetür, mit Abstand zur Rückwand.
    public const double GlassFront=1.88,GlassLanding=2.38;  // ↳ Vorderkante der Verglasung und freier Antritt vor der Schwelle.
    public static double AisleApproach(Site house){  // ↳ Den letzten Teil des Weges auch bei einer freien Drehung berücksichtigen.
        var (x,z)=house.Shape.World(0,GlassLanding);  // ↳ Die Figur richtet sich vor dem Rahmen mittig aus.
        return double.Hypot(house.Door.X+.5-x,house.Door.Z+.5-z);  // ↳ Weg von der Mitte der Zugangszelle zum Antritt.
    }  // ↳ Außerhalb des Antritts bleibt die normale Wegsuche zuständig.
    public static double AisleDistance(Site house,int cm)=>cm==0?0:AisleApproach(house)+GlassLanding-GlassFront+cm/100d;  // ↳ Null führt nach draußen.
    public int? AisleTarget(int id)=>Player.Jobs is [{Tool:"aisle"} job]&&job.Id==id?job.Units:null;  // ↳ Ausschließlich das tatsächlich besuchte Haus zeigt den Rückweg.
    (WayMap Map,Cell Start,Cell Door,bool Reachable)? glassPath;  // ↳ Nur die letzte Wegprüfung der Objektkarte bis zur nächsten Änderung am Wegenetz behalten.
    public string? AisleBlock(Site house){  // ↳ Keine zweite Belegung während der Pflege oder einer Übergabe.
        if(house is not {Kind:"glass",Owner:0}||!ReferenceEquals(By(house.Id),house))return "Wähle dein Gewächshaus erneut.";  // ↳ Veraltete Karten dürfen keinen Weg auslösen.
        if(AisleTarget(house.Id)!=null)return null;  // ↳ Der Ausgang bleibt auch nach einer Änderung der Umgebung erreichbar.
        if(Player.Jobs.Count!=0||Player.Dispatch!=null||Trip?.Actor==0)return "Beende zuerst die laufende Arbeit.";  // ↳ Freies Gehen ersetzt keinen Auftrag.
        if(Helper.Jobs.Any(j=>j.Id==house.Id)||StaffReservation("aisle",house.Id)!=null)return "Warte, bis der Mittelgang für dich frei ist.";  // ↳ Zugang zur Kultur freihalten.
        var from=Player.Next??Player.At;  // ↳ Einen begonnenen Schritt zu Ende gehen.
        if(glassPath is not {} path||path.Map!=Map||path.Start!=from||path.Door!=house.Door){  // ↳ Ohne Ortsänderung keine zweite Wegsuche je Bild auslösen.
            path=(Map,from,house.Door,Map.Find(from,house.Door)!=null);glassPath=path;  // ↳ Bei einem Umbau oder einer neuen Tür den Weg neu prüfen.
        }  // ↳ Die tatsächliche Bewegung sichert jeden begonnenen Schritt erneut ab.
        return !path.Reachable?"Halte den Weg zur Schiebetür frei.":null;  // ↳ Derselbe Zugang wie bei der Bewässerung.
    }  // ↳ Eine Vorschau verändert weder die Figur noch den Hof.
    public Result VisitGlass(Site house,int cm){  // ↳ Den Zielpunkt auch während des Gehens ändern, ohne einen Folgeauftrag anzulegen.
        if(AisleBlock(house) is {} block)return No(block);  // ↳ Unmittelbar vor dem Start nochmals prüfen.
        int? old=AisleTarget(house.Id);  // ↳ Ein Ausgang ohne laufenden Besuch wäre keine sinnvolle Aktion.
        if(cm==0&&old==null||cm!=0&&cm is <AisleMin or >AisleMax)return No("Wähle einen Punkt im freien Mittelgang.");  // ↳ Kein Sprung durch Tische oder Rückwand.
        if(cm==old)return No("Dieses Ziel ist schon gewählt.");  // ↳ Zweiten Klick ohne zweite Laufstrecke abweisen.
        if(cm==0&&Player.Work==0){Cancel();return Yes("Der Hinweg ist abgebrochen.");}  // ↳ Unterwegs noch vor der Schwelle abbrechen.
        var job=new TaskOrder("aisle",house.Door,house.Id,Units:cm);  // ↳ Der allgemeine Weg endet an der bestehenden Tür.
        if(old==null)Player.Jobs.Add(job);else Player.Jobs[0]=job;  // ↳ Bei einem Zielwechsel bleibt der erreichte Ort erhalten.
        Revision++;  // ↳ Karten und Auftragsanzeige neu auswerten.
        return Yes(cm==0?"Zurück durch die Schiebetür.":$"Mittelgang · {cm} cm hinter der Schiebetür.");  // ↳ Das Ziel ist sichtbar, auch wenn der Hof pausiert.
    }  // ↳ Die Position wird ausschließlich von der Simulation fortgeschrieben.
    internal bool ValidAisle(TaskOrder job)=>Player.Jobs.Count==1&&By(job.Id) is {Kind:"glass",Owner:0} house&&  // ↳ Leere Altstände benötigen kein neues Feld.
        job==new TaskOrder("aisle",house.Door,house.Id,Units:job.Units)&&Player.Work<=AisleDistance(house,AisleMax)+1e-8&&  // ↳ Keine fremden Belege oder unzulässigen Koordinaten.
        (job.Units is >=AisleMin and <=AisleMax||job.Units==0&&Player.Work>0);  // ↳ Den Rückweg nur von einer echten Innenposition laden.
    void WalkAisle(Agent actor,TaskOrder job,double dt){  // ↳ Abstand auf dem geknickten Weg in Metern statt einer ablaufenden Arbeitszeit.
        double target=AisleDistance(By(job.Id)!,job.Units),delta=target-actor.Work;  // ↳ Auch rückwärts zum Ausgang den kürzesten freien Weg nehmen.
        double distance=Math.Min(1.25*dt,Math.Abs(delta));  // ↳ Im schmalen Gang zu Fuß und ohne Werkzeug.
        actor.Work=distance>=Math.Abs(delta)?target:actor.Work+Math.CopySign(distance,delta);  // ↳ Der genaue Zielpunkt bleibt bis zur nächsten Eingabe bestehen.
        actor.Metres+=distance;S.Distance+=distance;  // ↳ Nur tatsächlich gelaufene Meter erfassen, auch bei einer Richtungsänderung.
        if(target==0&&actor.Work==0){actor.Jobs.Clear();actor.Road.Clear();Revision++;}  // ↳ Erst draußen den Auftrag freigeben.
    }  // ↳ Der Besuch ändert weder Pflanzengüte noch Geld.
    public static double Duration(string tool)=>tool switch{
        "aisle"=>0,  // ↳ Ohne vorgegebene Dauer. Der Besuch endet erst am Ausgang.
        "tie"=>4/ClockRate,"vase_fetch" or "vase_set" or "vase_collect" or "vase_return"=>1/ClockRate,"collect_goods"=>1.35,"receive_goods"=>1.05,"draw_well"=>2.8,"draw_tank"=>2.3,"purify"=>6.0,"water_sample"=>3.1,"empty_can"=>1.2,  // ↳ Für "collect_goods" gilt 1.35
        "blend"=>3.8,"sift"=>2.5,"packrun"=>1.4,"handout"=>1.8,"unload" or "recall"=>1.15,  // ↳ Für "blend" gilt 3.8
        "clear_wood"=>10,  // ↳ Ein kräftiges Gehölz von Hand zu roden dauert länger als ein Mähgang.
        "loosen_soil"=>3.5,  // ↳ Die Handgabel lockert genau einen Bodenmeter als eigene Arbeit.
        "wildmeal"=>2,  // ↳ Frische Blätter werden in einem eigenen Arbeitsgang verarbeitet.
        "dandelion" or "wildleaves"=>1.25,  // ↳ Das Pflücken dauert so lange wie ein einfacher Erntegang.
        "soil_probe"=>3/ClockRate,  // ↳ Thermometer stecken und ablesen dauert drei Spielminuten (BP-103.15).
        "wildflowers"=>2.4,  // ↳ Drei Stiele aussuchen und schneiden, BP-035.04.
        "bee_buy"=>2.4,"bee_check"=>2.2,"bee_harvest"=>4.2,"bee_feed"=>1.6,"bee_give"=>2,"bee_candle"=>6,  // ↳ Arbeiten am Bienenstand: Ableger einsetzen, durchsehen, schleudern, füttern, abgeben und Kerzen ziehen.
        Smokery.Tool=>7,  // ↳ Fische ausnehmen, salzen, an die Stangen hängen und das Feuer richten dauert sieben Spielminuten (BP-047.13).
        "rain_gauge"=>1/ClockRate,  // ↳ Becher ablesen und ausleeren dauert eine Spielminute (BP-103.14).
        "uproot"=>2.3,"mow"=>3.3,"prune"=>3.8,"nurse"=>2.6,"save_seed"=>2.35,"cross"=>3.4,"sit"=>PauseMinutes/ClockRate,  // ↳ Für "uproot" gilt 2.3
        GatherWork=>2.4,SortWork=>1.6,  // ↳ Fallobst auflesen dauert fast so lange wie Pflücken, das Sichten am Haus kürzer (BP-034.13).
        "return" or "deliver"=>1.05,"load"=>1.15,"cook"=>3.25,"jar"=>1.3,"hen_feed"=>1.45,"hen_water"=>1.65,"hen_care"=>2,"hen_breed"=>1.6,"hen_collect"=>1.5,  // ↳ Für "return" or "deliver" gilt 1.05
        "fish_filter"=>4.5,"fish_catch"=>5,"fish_stock"=>2.2,"fish_clean"=>3.6,"fish_feed"=>1.65,"fish_give"=>2.5,"fish_probe"=>1.8,"fish_skim"=>3.4,  // ↳ Für "fish_filter" gilt 4.5. Messen und Abschöpfen kosten Arbeitszeit (BP-047.06, 047.11).
        "pas_buy"=>2.4,"pas_give"=>2,"pas_hay"=>2.6,"pas_water"=>1.8,"pas_trough"=>4,"pas_care"=>2.2,"pas_muck"=>3.6,"pas_shear"=>4.4,"pas_milk"=>3.2,"pas_sort"=>1.6,"pas_compost"=>2.4,"pas_spin"=>5,"pas_cheese"=>4,"pas_yogurt"=>3,  // ↳ Arbeiten bei den Weidetieren (BP-052.02, 054.01, 048.02), Scheren, Spinnen und der Bau der Weidetränke (BP-051.03) dauern am längsten.
        "dine" or "read" or "shower" or "bathe" or "laundry"=>HomeLife.Minutes(tool)/ClockRate,  // ↳ Pausen im Eigenheim in Spielminuten (BP-021.41).
        "take_pack" or "give_back"=>.6,"pick"=>2.5,"plant"=>2.9,"roots"=>1.55,"hoe"=>1.65,"sow"=>1.05,"water"=>1.55,"harvest"=>1.25,"sell"=>1.8,"walk"=>0,_=>1  // ↳ Für "take_pack" or "give_back" gilt .6
    };  // ↳ Ende von Duration
    public static string Label(string tool)=>tool switch{
        "aisle"=>"Im Gewächshaus",  // ↳ Persönlicher Rundgang ohne Pflegeauftrag.
        "vase_fetch"=>"Strauß abholen","vase_set"=>"Strauß aufstellen","vase_collect"=>"Strauß zurückholen","vase_return"=>"Blumen einlagern",
        "tie"=>"Strauß binden","mount"=>"Montieren","unbolt"=>"Demontieren",  // ↳ Für "mount" gilt "Montieren"
        "switch_site"=>"Anschluss bedienen","collect_goods"=>"Ware verladen","receive_goods"=>"Ware entladen",  // ↳ Für "switch_site" gilt "Anschluss bedienen"
        "draw_well"=>"Brunnen dosieren","draw_tank"=>"Regenwasser holen","purify"=>"Wasser aufbereiten",  // ↳ Für "draw_well" gilt "Brunnen dosieren"
        "water_sample"=>"Wasser prüfen","empty_can"=>"Kanne leeren",  // ↳ Für "water_sample" gilt "Wasser prüfen"
        "blend"=>"Kompost ansetzen","sift"=>"Kompost sieben","packrun"=>"Ladung abholen","unload"=>"Ware einlagern","handout"=>"Dorfrunde","recall"=>"Rücktransport",  // ↳ Für "blend" gilt "Kompost ansetzen"
        "clear_wood"=>"Wildgehölz roden",  // ↳ Der Arbeitsweg benennt die einzelne Rodung.
        "loosen_soil"=>"Boden mit der Grabegabel lockern",  // ↳ Der Handgriff auf der Standortkarte erstellt kein neues Beet.
        "wildleaves"=>"Für die Küche pflücken","wildmeal"=>"Wildsalat zubereiten",  // ↳ Die zwei Wege zur Küchenportion getrennt darstellen.
        "dandelion"=>"Löwenzahn pflücken und essen",  // ↳ Benennt die unmittelbare Verwendung als Wildsalat.
        "soil_probe"=>"Bodentemperatur messen",  // ↳ Messung in Saattiefe am Beet.
        "wildflowers"=>"Wiesenblumen schneiden",  // ↳ Stiele für einen Wiesenstrauß.
        "bee_buy"=>"Bienenvolk einsetzen","bee_check"=>"Volk durchsehen","bee_harvest"=>"Honig ernten","bee_feed"=>"Winterfutter geben","bee_give"=>"Volk abgeben","bee_candle"=>"Kerzen ziehen",  // ↳ Namen der Imkereiarbeiten.
        "rain_gauge"=>"Regenmesser ablesen",  // ↳ Ablesen und Ausleeren am Platz des Bechers.
        Outskirts.Tool=>"Streifzug ins Umland",  // ↳ Gang vom Wanderweg in Talwald, an den Talbach oder auf den Talhang (BP-093.01, BP-093.04), auch in ein Gebiet der Landkarte (BP-012.01).
        Smokery.Tool=>"Fische räuchern",  // ↳ Gang an die Räucherkammer (BP-047.13).
        FestTasks.Tool=>"Beim Fest mitmachen",  // ↳ Gang zum Festplatz am Jahreszeitenfest (BP-088.06).
        "uproot"=>"Pflanzen entfernen","mow"=>"Mähen","prune"=>"Krone schneiden","nurse"=>"Pflanzen pflegen","save_seed"=>"Saatgut gewinnen","cross"=>"Blüten kreuzen",  // ↳ Für "uproot" gilt "Pflanzen entfernen"
        GatherWork=>"Fallobst auflesen",SortWork=>"Fallobst sichten",  // ↳ Zwei getrennte Arbeitsgänge am Baum und am Haus.
        "rest"=>"Ausruhen","drink"=>"Wasser trinken","meal"=>"Mahlzeit","snack"=>"Eigene Ernte essen","sit"=>"Pause machen",  // ↳ Für "rest" gilt "Ausruhen"
        "dine"=>"Am Tisch essen","read"=>"Lesen","shower"=>"Duschen","bathe"=>"Baden","laundry"=>"Wäsche waschen",  // ↳ Pausen an den Möbeln des Eigenheims.
        "earth"=>"Erdarbeiten","return"=>"Rücktransport","deliver"=>"Einlagern","load"=>"Ware abholen","cook"=>"Einkochen","jar"=>"Glas abholen","hen_hen"=>"Henne einziehen lassen","hen_rooster"=>"Hahn einziehen lassen",  // ↳ Für "earth" gilt "Erdarbeiten"
        "hen_water"=>"Tränke füllen","hen_feed"=>"Hühner füttern","hen_care"=>"Hühner pflegen","hen_collect"=>"Eier sammeln",  // ↳ Für "hen_water" gilt "Tränke füllen"
        "hen_breed"=>"Brut beginnen","hen_give"=>"Huhn abgeben","fish_filter"=>"Schilf setzen","fish_catch"=>"Angeln","fish_stock"=>"Fische einsetzen","fish_clean"=>"Teich pflegen","fish_feed"=>"Zufüttern","fish_give"=>"Fische abgeben","fish_probe"=>"Wasser messen","fish_skim"=>"Laub abschöpfen",  // ↳ Für "hen_breed" gilt "Brut beginnen"
        "pas_buy"=>"Weidetier kaufen","pas_give"=>"Weidetier abgeben","pas_hay"=>"Heu kaufen","pas_water"=>"Weidetränke füllen","pas_trough"=>"Weidetränke bauen","pas_care"=>"Weidetiere pflegen","pas_muck"=>"Offenstall ausmisten",  // ↳ Namen der Stallarbeiten am Offenstall, mit dem Bau der Weidetränke für Rinder (BP-051.03).
        "pas_shear"=>"Schafe scheren","pas_milk"=>"Melken","pas_sort"=>"Heu aussortieren","pas_compost"=>"Mist zu Kompost","pas_spin"=>"Wolle spinnen","pas_cheese"=>"Frischkäse herstellen","pas_yogurt"=>"Joghurt ansetzen",  // ↳ Namen für Ernte, Heuboden, Misthaufen und Verarbeitung im Landhaus. Melken gilt für Ziegen und Kühe.
        "pick"=>"Obst pflücken","plant"=>"Baum pflanzen","roots"=>"Baum gießen","hoe"=>"Boden lockern","sow"=>"Aussäen","fill"=>"Wasser holen","water"=>"Gießen","harvest"=>"Ernten",  // ↳ Arbeitsnamen der Handgriffe, „pick“ heißt für jede Obstart „Obst pflücken“.
        "take_pack"=>"Einpacken","give_back"=>"Zurückstellen","weed"=>"Jäten","feed"=>"Düngen","sell"=>"Verkaufen","store"=>"Tonne füllen","walk"=>"Gehen",_=>"Bummeln"  // ↳ Für "take_pack" gilt "Einpacken"
    };  // ↳ Ende von Label
    public static int ShelfLife(string crop)=>Library.Recipes.TryGetValue(crop,out var r)?r.Cooking!.Keep:Atlas.Freshness.TryGetValue(crop,out int days)?days:crop switch{"wolle"=>90,"garn"=>180,"milch" or Pasture.CowMilk=>3,"kaese"=>8,"joghurt"=>5,"honig" or "wachs"=>112,"kerze"=>224,"carp" or "tench"=>2,Wildflower=>4,"broth" or "aspic"=>10,"egg"=>8,"sauce"=>28,"jam"=>42,"berry" or "lettuce"=>3,"apple"=>12,"tomato"=>5,"radish"=>6,"sunflower" or "lavender"=>14,_=>Smokery.IsGood(crop)?Smokery.Keep:Outskirts.Keep(crop)}; // ↳ Ziegen- und Kuhmilch drei Tage. Honig und Wachs halten zwei Spieljahre, Kerzen vier. Räucherfisch zehn Tage (BP-047.13), Waren aus dem Umland mit eigener Frist, alle übrigen neun Tage. ShelfLife liefert je nach Library.Recipes… entweder r.Cooking!.Keep oder Atlas.Freshness…
    public bool Shift=>S.Shifts==F.Day;  // ↳ Shift liefert S.Shifts==F.Day
    public bool Selling=>Trip is {Target:Village,Returning:false}||Player.Jobs.Concat(Helper.Jobs).Any(j=>j.Tool=="sell");  // ↳ Selling liefert Trip is {Target:Village…
    public int Reserved=>(Trip?.Units??0)+Player.Jobs.Concat(Helper.Jobs).Where(j=>j.Tool=="sell").Sum(j=>j.Units);  // ↳ Reserved liefert (Trip?.Units??0)+Player.Jobs.Concat(Helper…
    public const decimal ShiftCost=18m,BasketCost=45m;  // ↳ Legt ShiftCost, BasketCost vom Typ decimal an
    public Result Wear(Agent owner,Attire? original,Attire choice){  // ↳ Anprobe an die geöffnete Figur und ihre bisherige Auswahl binden
        if(FarmClosed||owner!=Player||original!=Player.Clothes||choice is not {Valid:true})return No("Öffne die Garderobe erneut und prüfe die Auswahl.");  // ↳ Veraltete Entwürfe und ungültige Indizes abweisen
        if(choice.Visiting!=(original?.Visiting??false))  // ↳ Nur beim Fachwechsel die Spuren tauschen
            (owner.SoilMarks,owner.StoredMarks)=(owner.StoredMarks,owner.SoilMarks);  // ↳ Umfärben entfernt keinen Schmutz
        owner.Clothes=choice;  // ↳ Aufträge, Werkzeuge und Waren verbleiben unverändert bei der Figur
        return Yes(choice.Visiting?"Freizeitkleidung angezogen.":"Arbeitskleidung angezogen.");  // ↳ Die Wahl kostet weder Zeit noch Geld
    }  // ↳ Beide Kombinationen gemeinsam bestätigen
    public Result Hire(){  // ↳ Definiert Hire mit Rückgabetyp Result
        if(Shift)return No("Mira ist für heute bereits gebucht.");  // ↳ Meldet die Ablehnung „Mira ist für heute bereits gebucht.“, falls Shift
        if(Helper.Jobs.Count!=0||Helper.Next!=null||Helper.Work>0||Helper.Road.Count!=0)  // ↳ Meldet die Ablehnung „Mira ist noch unterwegs.“, falls Helper.Jobs.Count!=0||Helper.Next!…
            return No("Mira ist noch unterwegs.");  // ↳ Meldet die Ablehnung „Mira ist noch unterwegs.“
        if(F.Money<ShiftCost)return No($"Eine Schicht kostet {Euro.Show(ShiftCost)}.");  // ↳ Ruft No auf, falls F.Money<ShiftCost
        var start=S.Sites.First(x=>x.Kind=="inn").Door;  // ↳ Initialisiert start mit S.Sites.First(x=>x.Kind=="inn").Door
        if(Map.Find(start,Home.Door)==null)return No("Mira hat keinen Zugang zum Hoflager.");  // ↳ Meldet die Ablehnung „Mira hat keinen Zugang zum Hoflager.“, falls Map.Find(start,Home.Door)==null
        Pay("Aushilfe",ShiftCost);S.Shifts=F.Day;S.Trips=0;  // ↳ Ruft Pay auf
        Helper.At=start;  // ↳ Setzt Helper.At auf start
        return Yes($"Mira übernimmt heute bis zu vier Marktwege.  −{Euro.Show(ShiftCost)}");  // ↳ Ruft Yes auf
    }  // ↳ Ende von Hire
    public Result Upgrade(){  // ↳ Definiert Upgrade mit Rückgabetyp Result
        if(F.Up["bag"]>0)return No("Du hast bereits den großen Erntekorb.");  // ↳ Meldet die Ablehnung „Du hast bereits den großen Erntekorb.“, falls F.Up["bag"]>0
        if(F.Money<BasketCost)return No($"Ein großer Erntekorb kostet {Euro.Show(BasketCost)}.");  // ↳ Ruft No auf, falls F.Money<BasketCost
        Pay("Ausrüstung",BasketCost,"bag");F.Up["bag"]=1;Revision++;return Yes($"Erntekorb   ·   bis zu 14 Stück je Verkauf   ·   −{Euro.Show(BasketCost)}");  // ↳ Ruft Pay auf
    }  // ↳ Ende von Upgrade
    public Result Buy(string key,int units=1){  // ↳ Definiert Buy mit Rückgabetyp Result
        if(!Valley.Content.Crop(key)&&key!="compost")return No("Kein Angebot.");  // ↳ Meldet die Ablehnung „Kein Angebot.“, falls !Valley.Content.Crop(key)&&key!…
        return Game.Buy(key,units);  // ↳ Liefert Game.Buy(key,units)
    }  // ↳ Ende von Buy
    public int FreeSeed(string key)=>FreeSeed(key,Player.Jobs);  // ↳ FreeSeed liefert FreeSeed(key,Player.Jobs)
    // Sowings handed to the staff keep their seed as well.
    int FreeSeed(string key,List<TaskOrder> jobs)=>F.Seeds[key]-jobs.Concat(StaffSowing).Where(j=>j.Tool=="sow"&&j.K==key).Sum(j=>j.SeedCost);  // ↳ FreeSeed liefert F.Seeds[key]-jobs.Concat(StaffSowing)…
    public Result Order(string tool,Cell at,string key="")=>Order(tool,at,key,0);  // ↳ Order liefert Order(tool,at,key,0)
    public Result Order(string tool,Cell at,string key,int density)=>Order(tool,at,key,density,100);  // ↳ Order liefert Order(tool,at,key,density,100)
    Result Order(string tool,Cell at,string key,int density,int target)=>QueueTask(tool,at,key,density,target,null);  // ↳ Order liefert QueueTask(tool,at,key,density,target,null)
    Result QueueTask(string tool,Cell at,string key,int density,int target,decimal? dose)=>  // ↳ QueueTask liefert StageTask(Player.Jobs,tool,at,key,density…
        StageTask(Player.Jobs,tool,at,key,density,target,dose);  // ↳ Ruft StageTask auf

    // A separate list is a draft. GardenRun checks its complete path, including
    // all refills and returns. Standalone commands still check their own path.
    // Einzelaufträge erlauben weder weitere Werkzeugaktionen noch nachträglich angehängte Beetflächen.
    bool ExclusiveVisit(List<TaskOrder> jobs)=>Trip?.Actor==0||jobs.Any(j=>GardenWork(j.Tool)||j.Tool=="switch_site"||ShelfJob(j.Tool)||AssemblyJob(j.Tool)||SupplyJob(j.Tool)||WaterWork(j.Tool)||VaseJob(j.Tool)||j.Tool is "aisle" or "tie" or "rest" or "drink" or "meal" or "snack" or "sit" or "dine" or "read" or "shower" or "bathe" or "laundry" or "cook" or "jar" or "plant" or "earth" or "blend" or "sift"||j.Tool.StartsWith("fish_",StringComparison.Ordinal)||j.Tool.StartsWith("hen_",StringComparison.Ordinal)||Apiary.Job(j.Tool)||Pasture.Job(j.Tool)||j.Tool==Outskirts.Tool||Smokery.Job(j.Tool)||FestTasks.Job(j.Tool)); // ↳ Einzelbesuche wie Küche, Hühnerstall, Offenstall, Teich, Bienenstand, Räucherkammer, Streifzug ins Umland und das Mitmachen beim Fest (BP-088.06) lassen keine weiteren Aufträge zu, sonst wäre der Spielstand ungültig. Den Offenstall nahm die Liste bis zum 22.12. nicht auf (BP-052.02). Pausen im Eigenheim gehören dazu (BP-021.41).
    Result StageTask(List<TaskOrder> jobs,string tool,Cell at,string key,int density,int target,decimal? dose,int mate=0,  // ↳ Prüft einen einzelnen Arbeitsauftrag vor der Aufnahme in die Arbeitsliste.
        IReadOnlyList<PlantOffset>? points=null,(Site Site,Tile Tile)? section=null,bool sketch=false){  // ↳ Für eine geplante Mischsaat können Ziel und Fläche schon vor der Teilung geprüft werden.
        if(sketch&&(tool!="sow"||points==null||ReferenceEquals(jobs,Player.Jobs)))return No("Punkte zuerst als Entwurf prüfen.");  // ↳ Ein Entwurf ohne Saatprüfung darf niemals in die Arbeitsliste gelangen.
        if(section.HasValue&&(tool!="sow"||points==null||ReferenceEquals(jobs,Player.Jobs)))return No("Erst die Mischkultur gemeinsam bestätigen.");  // ↳ Vorläufige Teilflächen gelten ausschließlich in einer getrennten Prüfliste für Punktsaat.
        if(ExclusiveVisit(jobs))
            return No("Erst den aktuellen Besuch abschließen.");  // ↳ Meldet die Ablehnung „Erst den aktuellen Besuch abschließen.“
        if(jobs.Count>=WorkLimit)return No("Erst die Auftragsliste abarbeiten.");  // ↳ Meldet die Ablehnung „Erst die Auftragsliste abarbeiten.“, falls jobs.Count>=WorkLimit
        if(tool=="rain_gauge")return StageGaugeReading(jobs,key);  // ↳ Becher und Platz bestimmen das Ziel, nicht der angeklickte Ort (BP-103.14).
        if(!at.Inside&&(tool!="walk"||!Hall.Contains(at)))return No("Außerhalb der Region.");  // ↳ Meldet die Ablehnung „Außerhalb der Region.“, falls !at.Inside&&(tool!="walk"||!Hall…
        var obj=section?.Site??At(at);  // ↳ Prüft bei der Mischsaat den künftigen Anker, sonst das tatsächlich angeklickte Objekt.
        bool cutBack=tool=="cutback";  // ↳ Initialisiert cutBack mit tool=="cutback"
        if(cutBack){  // ↳ Führt den Zweig aus, wenn cutBack
            if(obj is not {Grows:true,Owner:0}||F.Find(obj.Id) is not {} herb||!Bloom.Game.PerennialHerb(herb.Crop))  // ↳ Meldet die Ablehnung „Nur Schnittlauch, Lavendel oder Minze zurückschneiden.“, falls obj is not {Grows:true,Owner:0}||F.Find…
                return No("Nur Schnittlauch, Lavendel oder Minze zurückschneiden.");  // ↳ Meldet die Ablehnung „Nur Schnittlauch, Lavendel oder Minze zurückschneiden.“
            tool="harvest";key=herb.Crop;  // ↳ Setzt tool auf "harvest"
        }  // ↳ Ende von Bedingung cutBack
        if(obj?.Kind=="apple")tool=tool switch{"harvest"=>"pick","water"=>"roots",_=>tool};  // ↳ Setzt tool auf den passenden Fall für tool, falls obj?.Kind=="apple"
        if(StaffClaim(tool,obj,jobs) is {} claim)return No(claim);  // ↳ Ruft No mit claim auf, falls StaffClaim(tool,obj,jobs) is {} claim
        TaskOrder job;  // ↳ Legt job vom Typ TaskOrder an
        switch(tool){  // ↳ Wählt den Fall für tool
            case "wildmeal":case "wildleaves":  // ↳ Vor dem Einreihen beide Ziele wie beim direkten Pflücken prüfen.
            case "dandelion":case "wildflowers":  // ↳ Das Ziel ist die Pflanze oder Wiesenstelle selbst und kein Gebäudezugang.
                var salad=CanTend(tool,at);if(!salad.Ok)return salad;  // ↳ Prüft Weg, Hunger, Besitz, Bewuchs und laufende Arbeit.
                if(jobs.Count!=0)return No("Zuerst den laufenden Auftrag abschließen.");  // ↳ Auch eine vorläufige Auftragsliste muss leer sein.
                jobs.Add(tool=="wildmeal"?new(tool,obj!.Door,obj.Id):new(tool,at));  // ↳ Zum Herd über die Tür, auf der Wiese direkt zur Blüte.
                return Yes(Label(tool)+" vorgemerkt");  // ↳ Die Blätter bleiben bis zur tatsächlichen Ankunft stehen.
            case "soil_probe":  // ↳ Messung in der Saattiefe der gewählten Kultur an einem freien Beet (BP-103.15).
                if(jobs.Count!=0)return No("Für die Messung zuerst den laufenden Auftrag abschließen.");  // ↳ Ein eigener Arbeitsgang wie die Pflege.
                if(SeedDepth.Of(key) is not {} depth)return No("Wähle zuerst eine Saat. Die Saattiefe hängt von der Kultur ab.");  // ↳ Ohne Kultur keine Tiefe.
                if(!depth.Chilling)return No($"{Content.Goods[key].Name} verträgt kühlen Boden. Keine Messung nötig.");  // ↳ Gemessen wird nur für Wärmekeimer.
                var probe=CanTend(tool,at);if(!probe.Ok)return probe;  // ↳ Freies eigenes Beet mit Zugang.
                job=new(tool,obj!.Door,obj.Id,key,depth.Depth);break;  // ↳ Hält Kultur und Tiefe im Auftrag fest.
            case "mow":case "prune":case "nurse":case "uproot":  // ↳ Behandelt den Wert "mow"
                if(jobs.Count!=0)return No("Für die Pflanzenpflege zuerst den laufenden Auftrag abschließen.");  // ↳ Ruft No auf, falls jobs.Count!=0
                var care=CanTend(tool,at);  // ↳ Initialisiert care mit CanTend(tool,at)
                if(!care.Ok)return care;  // ↳ Liefert care, falls !care.Ok
                job=tool=="mow"?new(tool,at):new(tool,obj!.Door,obj.Id,tool=="uproot"?F.Find(obj.Id)!.Crop:"");  // ↳ Setzt job auf je nach tool=="mow" entweder new(tool,at) oder new(tool,obj!…
                break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
            case GatherWork:case SortWork:  // ↳ Fallobst unter einem eigenen Obstbaum auflesen oder am Haus sichten (BP-034.13).
                if(jobs.Count!=0)return No("Zuerst den laufenden Auftrag abschließen.");  // ↳ Beide Gänge laufen als eigener Besuch.
                var windfall=CanTend(tool,at);if(!windfall.Ok)return windfall;  // ↳ Dieselbe Prüfung wie bei der Ankunft.
                job=new(tool,obj!.Door,obj.Id);break;  // ↳ Ziel ist der Zugang zum Baum oder zur Haustür.
            case "walk":  // ↳ Behandelt den Wert "walk"
                var goal=obj is {Solid:true,Entrance:true,House:null}?obj.Door:at;  // ↳ Zu Gebäuden geht die Figur bis zur Tür, im Eigenheim bis in den gewählten Raum.
                if(!Map.Free(goal))return No("Dieser Platz ist blockiert.");  // ↳ Meldet die Ablehnung „Dieser Platz ist blockiert.“, falls !Map.Free(goal)
                job=new(tool,goal);break;  // ↳ Setzt job auf eine neue Instanz mit (tool,goal)
            case "hoe":  // ↳ Behandelt den Wert "hoe"
                if(jobs.Any(j=>j.Tool=="hoe"&&j.BedSite(0).Cells().Any(new Site(0,"bed",at,0,0).Has)))return No("Hier ist bereits ein Beet geplant.");  // ↳ Meldet die Ablehnung „Hier ist bereits ein Beet geplant.“, falls jobs.Any(j=>j.Tool=="hoe"&&j.BedSite(0)…
                var valid=CheckSite(new(0,"bed",at,0,0));if(!valid.Ok)return valid;  // ↳ Initialisiert valid mit CheckSite(new(0,"bed",at,0,0))
                job=new(tool,at);break;  // ↳ Setzt job auf eine neue Instanz mit (tool,at)
            case "pick":case "roots":  // ↳ Behandelt den Wert "pick"
                if(obj==null||obj.Kind!="apple"||Fruit(obj.Id) is not {} tree)return No("Wähle einen Obstbaum.");  // ↳ Pflücken und Wurzeln gießen gehen an jedem Obstbaum, bis zum 23.12. „Wähle einen Apfelbaum.“
                if(tool=="pick"&&tree.Fruit==0)return No($"Noch keine reifen {FruitOf(obj.Cultivar).Plural}.");  // ↳ Ruft No auf, falls tool=="pick"&&tree.Fruit==0
                if(tool=="roots"&&(tree.Moisture==4||F.Weather=="rain"))return No("Die Wurzeln sind feucht.");  // ↳ Meldet die Ablehnung „Die Wurzeln sind feucht.“, falls tool=="roots"&&(tree.Moisture==4||F…
                job=new(tool,obj.Door,obj.Id);break;  // ↳ Setzt job auf eine neue Instanz mit (tool,obj.Door,obj.Id)
            case "fill":job=new(tool,Well.Door,Well.Id);break;  // ↳ Behandelt den Wert "fill"
            case "store":  // ↳ Behandelt den Wert "store"
                if(Pump==null)return No("Baue zuerst eine Regenstation.");  // ↳ Meldet die Ablehnung „Baue zuerst eine Regenstation.“, falls Pump==null
                job=new(tool,Pump.Door,Pump.Id);break;  // ↳ Setzt job auf eine neue Instanz mit (tool,Pump.Door,Pump.Id)
            default:  // ↳ Behandelt alle übrigen Werte
                if(obj==null||!obj.Grows||obj.Owner!=0||(section?.Tile??F.Find(obj.Id)) is not {} bed)return No("Wähle ein Beet oder Gewächshaus.");  // ↳ Berechnet den Saatbedarf für die Teilfläche statt für das gesamte Ursprungsbeet.
                if(jobs.Any(j=>j.Id==obj.Id&&(j.Tool=="save_seed"||tool=="save_seed")))return No("Beet bereits verplant.");  // ↳ Meldet die Ablehnung „Beet bereits verplant.“, falls jobs.Any(j=>j.Id==obj.Id&&(j.Tool=…
                int source=0,seedUnits=0;  // ↳ Nur die Aussaat reserviert einen Saatposten und gegebenenfalls eine eigene Portionszahl.
                switch(tool){  // ↳ Wählt den Fall für tool
                    case "save_seed":  // ↳ Behandelt den Wert "save_seed"
                        var ripe=CanSaveSeed(bed);  // ↳ Initialisiert ripe mit CanSaveSeed(bed)
                        if(!ripe.Ok)return ripe;  // ↳ Liefert ripe, falls !ripe.Ok
                        key=bed.Crop;  // ↳ Setzt key auf bed.Crop
                        break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
                    case "cross":  // ↳ Behandelt den Wert "cross"
                        var pair=CanCross(bed,mate);  // ↳ Initialisiert pair mit CanCross(bed,mate)
                        if(!pair.Ok)return pair;  // ↳ Liefert pair, falls !pair.Ok
                        key=bed.Crop;  // ↳ Setzt key auf bed.Crop
                        break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
                    case "sow":  // ↳ Behandelt den Wert "sow"
                        if(!Valley.Content.Crop(key))return No("Wähle zuerst eine Saat.");  // ↳ Meldet die Ablehnung „Wähle zuerst eine Saat.“, falls !Valley.Content.Crop(key)
                        if(bed.Crop!="")return No($"Hier wächst schon {bed.Definition.Name}. Wähle ein freies Beet.");  // ↳ Ruft No auf, falls bed.Crop!=""
                        if(!Planting.Valid(density))return No("Ungültiger Pflanzabstand.");  // ↳ Meldet die Ablehnung „Ungültiger Pflanzabstand.“, falls !Planting.Valid(density)
                        var layout=Planting.For(Content.Goods[key],density).On(bed.SquareMetres);  // ↳ Nutzt auch für schmale freie Beete die tatsächlich bepflanzbare Fläche.
                        if(points!=null){  // ↳ Nur eine ausdrücklich gewählte Punktsaat ersetzt die vorgegebenen Reihen.
                            string issue=ValidSeedPoints(obj,points,layout);  // ↳ Prüft alle Punkte gegen das vollständige Muster und den Beetrand.
                            if(issue!="")return No(issue);  // ↳ Ein einzelner falscher Ort verhindert den gesamten Auftrag.
                            layout=layout.WithSpots(points.Count);  // ↳ Berechnet die benötigte Saat aus den tatsächlich gewählten Punkten.
                        }else if(RowSpacing(obj,layout) is {} conflict)return No(conflict);  // ↳ Vor der Saatbindung auch vorgemerkte und versetzte Nachbarpflanzen schützen.
                        int portions=layout.Portions;  // ↳ Bereits vorgemerkte Saat der eigenen und fremden Hände ist nicht frei.
                        if(points!=null||bed.SquareMetres!=4)seedUnits=portions;  // ↳ Punktsaat weist die Menge auch auf einem Vierquadratmeterbeet ausdrücklich aus.
                        if(sketch)break;  // ↳ Im Entwurf gelten weiter alle Platz- und Wegregeln. Erst die Freigabe erfordert einen verfügbaren Saatposten.
                        int free=FreeSeed(key,jobs);  // ↳ Den verfügbaren Vorrat erst für eine verbindliche Vorschau oder Bestellung ermitteln.
                        if(free<portions)return No($"Zu wenig Saatgut. Für {bed.SquareMetres:0.##} m² brauchst du {Count(portions,"Portion","Portionen")}, {free} frei.");  // ↳ Lehnt die Aussaat ab und nennt die nötigen Portionen in passender Einzahl, „1 Portion“ beim Standardbeet (BP-105.06).
                        var seed=Source(key,portions,jobs);  // ↳ Initialisiert seed mit Source(key,portions,jobs)
                        if(!seed.Ok)return No(seed.Reason);  // ↳ Ruft No mit seed.Reason auf, falls !seed.Ok
                        source=seed.Line;  // ↳ Setzt source auf seed.Line
                        break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
                    case "water":  // ↳ Behandelt den Wert "water"
                        if(bed.Crop=="")return No("Hier ist noch nichts gesät. Gieße nach der Aussaat.");  // ↳ Meldet die Ablehnung „Hier ist noch nichts gesät. Gieße nach der Aussaat.“, falls bed.Crop==""
                        if(Game.Wet(bed)||S.Water.Need(bed)==0)return No(F.Weather=="rain"&&obj.Kind=="bed"?"Der Regen hat dieses Beet bewässert.":"Keine Bewässerung nötig.");  // ↳ Ruft No auf, falls Game.Wet(bed)||S.Water.Need(bed)==0
                        if(S.Water.Can+S.Water.Well==0)return No("Der Brunnen füllt sich über Nacht.");  // ↳ Meldet die Ablehnung „Der Brunnen füllt sich über Nacht.“, falls S.Water.Can+S.Water.Well==0
                        break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
                    case "harvest":if(!bed.Ready)return No(Unripe(bed));break;  // ↳ Behandelt den Wert "harvest"
                    case "weed":if(jobs.Any(j=>j.Id==obj.Id&&j.Tool=="harvest"))return No("Ernte bereits vorgemerkt.");if(!bed.Weed)return No("Kein Unkraut.");break;  // ↳ Behandelt den Wert "weed"
                    case "feed":  // ↳ Behandelt den Wert "feed"
                        if(F.Items["compost"]<=jobs.Count(j=>j.Tool=="feed"))return No("Kompost fehlt. Im Handel nachkaufen.");  // ↳ Meldet die Ablehnung „Kompost fehlt. Im Handel nachkaufen.“, falls F.Items["compost"]<=jobs.Count(j=>j.Tool…
                        if(bed.Feed||bed.Ready)return No("Hier ist kein Kompost nötig.");  // ↳ Meldet die Ablehnung „Hier ist kein Kompost nötig.“, falls bed.Feed||bed.Ready
                        break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
                    default:return No("Unbekannter Auftrag.");  // ↳ Behandelt alle übrigen Werte
                }  // ↳ Ende von Fallunterscheidung für tool
                job=new(tool,obj.Door,obj.Id,key){  // ↳ Setzt job auf eine neue Instanz mit (tool,obj.Door,obj.Id,key)
                    CutBack=cutBack,Density=tool=="sow"?density:0,  // ↳ Setzt CutBack auf cutBack
                    SeedUnits=seedUnits,SeedPoints=points?.ToArray(),SpotCount=points?.Count??0,  // ↳ Eine Kopie hält den bestätigten Plan unabhängig von weiteren Klicks fest.
                    WaterTarget=tool=="water"&&target<100?target:null,  // ↳ Setzt WaterTarget auf je nach tool=="water"&&target<100 entweder target oder null
                    DoseLitres=tool=="water"?dose:null,  // ↳ Setzt DoseLitres auf je nach tool=="water" entweder dose oder null
                    Line=source,Mate=tool=="cross"?mate:0  // ↳ Setzt Line auf source
                };break;  // ↳ Ende von Anfangswerte
        }  // ↳ Ende von Fallunterscheidung für tool
        if(jobs.Any(j=>j.Id==job.Id&&j.Goal==job.Goal&&j.Tool==tool))return No("Schon vorgemerkt.");  // ↳ Meldet die Ablehnung „Schon vorgemerkt.“, falls jobs.Any(j=>j.Id==job.Id&&j.Goal==job…
        if((points!=null||ReferenceEquals(jobs,Player.Jobs))&&Map.Find(Player.Next??Player.At,job.Goal)==null)return No("Kein Zugang zu diesem Ziel.");  // ↳ Auch die Vorschau der Punktsaat prüft den Weg vor der Reservierung.
        jobs.Add(job);  // ↳ Ergänzt job in jobs
        return Yes((cutBack?"Rückschnitt":Label(tool))+" vorgemerkt");  // ↳ Ruft Yes auf
    }  // ↳ Ende von StageTask
    public Result Area(string tool,Cell start,Cell end,string key="")=>Area(tool,start,end,key,0);  // ↳ Area liefert Area(tool,start,end,key,0)
    public Result Area(string tool,Cell start,Cell end,string key,int density)=>Area(tool,start,end,key,density,100);  // ↳ Area liefert Area(tool,start,end,key,density,100)
    public Result Area(string tool,Cell start,Cell end,string key,int density,int target)=>  // ↳ Area liefert PlanArea(tool,start,end,key,density,target…
        PlanArea(tool,start,end,key,density,target,null);  // ↳ Ruft PlanArea auf
    public Result Irrigate(Cell start,Cell end,decimal dose)=>  // ↳ Irrigate liefert PlanArea("water",start,end,"",0,100,dose)
        PlanArea("water",start,end,"",0,100,dose);  // ↳ Ruft PlanArea auf
    IEnumerable<Site> AreaSites(string tool,int left,int right,int top,int bottom)=>  // ↳ Die freie Markierung und die Bestätigung nutzen dieselben berührten Objekte.
        S.Sites.Where(b=>(b.Grows||b.Kind=="apple"&&tool is "water" or "harvest")&&b.Cells().Any(p=>p.X>=left&&p.X<=right&&p.Z>=top&&p.Z<=bottom))  // ↳ Auch angerissene Teilflächen genau einmal erfassen.
            .OrderBy(x=>x.At.Z).ThenBy(x=>x.At.X);  // ↳ Bei gleichem Bedarf die bisherige Reihenfolge der Fläche bewahren.
    Result PlanArea(string tool,Cell start,Cell end,string key,int density,int target,decimal? dose){  // ↳ Definiert PlanArea mit Rückgabetyp Result
        if(!Irrigation.ValidDose(dose))return No("Bitte 0 bis 10 Liter mit bis zu zwei Dezimalstellen auswählen.");  // ↳ Ruft No auf, falls !Irrigation.ValidDose(dose)
        if(target is <0 or >100||tool!="water"&&target!=100)return No("Ungültiges Gießziel.");  // ↳ Meldet die Ablehnung „Ungültiges Gießziel.“, falls target is <0 or >100||tool!…
        if(!start.Inside||!end.Inside)return No("Ziehe die Auswahl innerhalb der Region.");  // ↳ Meldet die Ablehnung „Ziehe die Auswahl innerhalb der Region.“, falls !start.Inside||!end.Inside
        if(tool=="mow")return MowLawn(start,end);  // ↳ Liefert MowLawn(start,end), falls tool=="mow"
        int left=Math.Min(start.X,end.X),right=Math.Max(start.X,end.X),top=Math.Min(start.Z,end.Z),bottom=Math.Max(start.Z,end.Z);  // ↳ Legt left, right, top, bottom vom Typ int an
        var cells=new List<Cell>();  // ↳ Initialisiert cells mit ein neues Objekt vom Typ List<Cell>
        if(tool=="hoe"){  // ↳ Führt den Zweig aus, wenn tool=="hoe"
            for(int z=top;z<=bottom;z+=2){  // ↳ Wiederholt den Schritt, solange z<=bottom
                int last=left+(right-left)/2*2;  // ↳ Initialisiert last mit left+(right-left)/2*2
                for(int x=left;x<=right;x+=2)cells.Add(new(((z-top)/2%2==0?x:last-x+left),z));  // ↳ Wiederholt den Schritt, solange x<=right
            }  // ↳ Ende von Zählschleife
        }else{  // ↳ Ende von Bedingung tool=="hoe"
            cells=AreaSites(tool,left,right,top,bottom).Select(x=>x.At).ToList();  // ↳ Die Auftragsvergabe arbeitet mit derselben Auswahl wie die Wasservorschau.
        }  // ↳ Ende von Alternativzweig
        if(cells.Count==0)return No(F.Tiles.Count>0?"In der Auswahl liegen keine Beete.":"Hier gibt es noch kein Beet. Lege zuerst über „Beete“ eines an.");  // ↳ Ruft No auf, falls cells.Count==0
        int n=0;string detail="";  // ↳ Initialisiert n mit 0
        foreach(var c in cells){  // ↳ Verarbeitet jedes c aus cells
            if(tool=="harvest"&&At(c) is {Grows:true} plot&&F.Find(plot.Id) is {} plant&&CrossProtected(plant)){  // ↳ Eine Flächenauswahl ist keine Einzelbestätigung.
                detail=HarvestInfo(plant).Reason;  // ↳ Nennt auch bei einer Auswahl aus nur einem Beet den Grund.
                continue;  // ↳ Alle anderen Beete und Obstbäume bleiben erreichbar.
            }  // ↳ Ende des Schutzes bei der Sammelernte.
            var r=QueueTask(tool,c,key,density,target,dose);  // ↳ Plant nur die übrigen Arbeiten.
            if(r.Ok)n++;else detail=r.Message;  // ↳ Erhöht n um eins, falls r.Ok
        }  // ↳ Ende von Schleife über cells
        if(n==0)return No(detail);  // ↳ Ruft No mit detail auf, falls n==0
        return Yes($"{Label(tool)}   ·   {n} von {cells.Count}"+(detail!=""?"   ·   "+detail:""));  // ↳ Ruft Yes auf
    }  // ↳ Ende von PlanArea
    public void Cancel(bool staff=false){  // ↳ Beim Verlassen die Tür statt eines Sprungs an die Außenkante benutzen.
        if(!staff&&Player.Work>0&&Player.Jobs is [{Tool:"aisle"} visit]){VisitGlass(By(visit.Id)!,0);return;}  // ↳ Die zweite Abbruchgeste verkürzt den Rückweg nicht.
        Halt(staff,true);  // ↳ Sonstige Arbeit unverändert abbrechen.
    }  // ↳ Cancel liefert Halt(staff,true)
    // The simulation also stops work on its own, at midnight or when a path is lost.
    // Only a cancellation the player chose costs a household's trust.
    void Halt(bool staff,bool chosen){  // ↳ Definiert die Aktion Halt
        if(!staff)S.Earth=null;  // ↳ Setzt S.Earth auf null, falls !staff
        var a=staff?Helper:Player;  // ↳ Initialisiert a mit je nach staff entweder Helper oder Player
        if((confirmedFreight?.Actor==a.Id||Trip?.Actor==a.Id)&&!CheckFreightStep())return;  // ↳ Beim Stopp nur die tatsächlich vereinbarten Empfänger freigeben.
        if(StopCollection(a))return;  // ↳ Beendet den Aufruf, falls StopCollection(a)
        if(Trip is {} f&&f.Actor==a.Id){  // ↳ Führt den Zweig aus, wenn Trip is {} f&&f.Actor==a.Id
            if(chosen)MemorizeCancelledRound(f);  // ↳ Wer im Dorf noch auf die Dorfrunde wartet, merkt sich die Absage, Mitternacht und verlorene Wege zählen nicht (BP-083.05).
            StopFreight(f);Say(f.Loaded?"Restladung wird zum Abholort zurückgetragen.":"Ladung freigegeben.");return;  // ↳ Ruft StopFreight mit f auf
        }  // ↳ Ende von Bedingung Trip is {} f&&f.Actor==a.Id
        if(a.Jobs.FirstOrDefault()?.Tool is "deliver" or "return" or "vase_return"){  // ↳ Führt den Zweig aus, wenn a.Jobs.FirstOrDefault()?.Tool is…
            a.Jobs.RemoveRange(1,a.Jobs.Count-1);Revision++;  // ↳ Ruft a.Jobs.RemoveRange auf
            Say("Die laufende Einlagerung wird beendet. Folgeaufträge gestoppt.");return;  // ↳ Ruft Say auf
        }  // ↳ Ende von Bedingung a.Jobs.FirstOrDefault()?.Tool is…
        var outbound=a.Jobs.FirstOrDefault();  // ↳ Initialisiert outbound mit den ersten Treffer oder den Standardwert aus a.Jobs
        string letdown="";  // ↳ Initialisiert letdown mit ""
        foreach(var job in a.Jobs.Where(j=>j.Tool=="sell")){  // ↳ Verarbeitet jedes job aus a.Jobs.Where(j=>j.Tool=="sell")
            EndSale(a,job,false);  // ↳ Gibt bei Abbruch auch die ursprüngliche Gesprächszusage frei.
            var b=S.People[job.Buyer];b.Jobs.Clear();b.Road.Clear();b.Rest=0;  // ↳ Initialisiert b mit S.People[job.Buyer]
            // The household was already called to the counter. A request is a business matter.
            if(chosen&&job.Request==0)MemorizeHome(job.Buyer,"abgesagt",job.K);  // ↳ Der gerufene Haushalt merkt sich die Absage mit der Ware, sie verblasst mit der Zeit (BP-083.05).
            if(chosen&&job.Request==0&&S.Chronicle?.Letdown(job.Buyer)==true)letdown=$" {b.Name} merkt sich die Absage.";  // ↳ Setzt letdown auf $" {b.Name} merkt sich die Absage.", falls chosen&&job.Request==0&&S.Chronicle?…
            if(staff&&Shift)S.Trips--;  // ↳ Verringert S.Trips um eins, falls staff&&Shift
        }  // ↳ Ende von Schleife über a.Jobs.Where(j=>j.Tool=…
        if(!staff)DropTownRun();  // ↳ Ein abgebrochener Handelsgang gibt die mitgenommene Ware frei, verkauft wird nichts (BP-012.03).
        a.Work=0;a.Jobs.Clear();a.Road.Clear();Revision++;  // ↳ Setzt a.Work auf 0
        // Whoever stops on the way to the till gives up the place in the line at once.
        if(!staff&&!PlayerQueues)LeaveLine(0);  // ↳ Ruft LeaveLine mit 0 auf, falls !staff&&!PlayerQueues
        // Keep a half-finished footstep. Snapping back would change the distance on every cancellation.
        if(outbound is {Tool:"sell"}){  // ↳ Führt den Zweig aus, wenn outbound is {Tool:"sell"}
            a.Jobs.Add(new("return",Home.Door,Home.Id,outbound.K,outbound.Q,outbound.Units));  // ↳ Ergänzt new("return",Home.Door,Home.Id… in a.Jobs
            Say("Verkauf abgesagt. Die Ware wird zum Haus zurückgebracht."+letdown);  // ↳ Ruft Say auf
            return;  // ↳ Beendet den Aufruf
        }  // ↳ Ende von Bedingung outbound is {Tool:"sell"}
        if(!staff&&outbound!=null&&VaseJob(outbound.Tool)){StopVase();return;}
        if(!staff&&S.Bouquet?.Phase==BouquetPhase.Binding)S.Bouquet=null;  // ↳ Ein abgebrochener Entwurf gibt alle drei Stiele frei.
        ReturnBouquet(a);
        a.Dispatch=null;BindCargo(a);  // ↳ Ein Abbruch vor der Abholung gibt die Ware sofort frei.
        if(!staff&&S.Payload!=null){  // ↳ Führt den Zweig aus, wenn !staff&&S.Payload!=null
            Player.Jobs.Add(ReturnToStore());  // ↳ Ergänzt ReturnToStore() in Player.Jobs
            Say("Weitere Arbeiten gestoppt. Deine Ernte wird noch eingelagert.");  // ↳ Ruft Say auf
        }else Say("Warteschlange geleert. Offene Verkäufe wurden nicht gebucht."+letdown);  // ↳ Ende von Bedingung !staff&&S.Payload!=null
    }  // ↳ Ende von Halt
    public Trade? Offer(int stallId,string key,int quality,int wanted,bool staff=false)=>  // ↳ Offer liefert Quote(stallId,key,quality,wanted,staff…
        Quote(stallId,key,quality,wanted,staff,null);  // ↳ Ruft Quote auf
    Trade? Quote(int stallId,string key,int quality,int wanted,bool staff,Offer? request)=>  // ↳ Quote liefert PriceTrade(stallId,key,quality,wanted…
        PriceTrade(stallId,key,quality,wanted,staff,request,0);  // ↳ Ruft PriceTrade auf
    public Trade? StandOffer(int id,string key,int quality,int count,bool staff,decimal unit)=>  // ↳ StandOffer liefert je nach unit>0&&Euro.Valid(unit) entweder PriceTrade(id,key… oder null
        unit>0&&Euro.Valid(unit)?PriceTrade(id,key,quality,count,staff,null,unit):null;  // ↳ Verknüpft die Teilausdrücke mit &&
    public Trade? PersonalOffer(int id,string key,int quality,int count,bool staff,decimal unit,int customer)=>  // ↳ PersonalOffer liefert je nach customer is >=2 and <… entweder PriceTrade(id,key… oder null
        customer is >=2 and <=5&&unit>0&&Euro.Valid(unit)?PriceTrade(id,key,quality,count,staff,null,unit,customer):null;  // ↳ Verknüpft die Teilausdrücke mit &&
    internal static decimal Premium(decimal total)=>Euro.Round(total/10);  // ↳ Premium liefert den gerundeten Wert aus (total/10)
    internal decimal BasePrice(TaskOrder job)=>job.Agreed>0?job.Agreed:job.RegionalPrice?  // ↳ Der über Mitternacht festgehaltene Betrag geht jeder Tagesrechnung vor.
        Game.Value(job.K,job.Q,job.Units):Game.LegacyValue(job.K,job.Q,job.Units,job.Cents);  // ↳ Löst ältere Zusagen mit der damals gültigen Rechnung ein.
    internal static decimal Bonus(TaskOrder job,decimal sum)=>job.Cents?Premium(sum):decimal.Truncate((sum+5)/10);  // ↳ Bonus liefert je nach job.Cents entweder Premium(sum) oder decimal.Truncate(…
    bool CanSell(Agent seller,bool staff)=>S.Earth==null&&Trip==null&&!Selling&&seller.Jobs.Count==0&&  // ↳ CanSell liefert S.Earth==null&&Trip==null&&!Selling&&selle…
        seller.Next==null&&(!staff||Shift&&S.Trips<4);  // ↳ Verknüpft die Teilausdrücke mit ==
    (double Metres,double Seconds)? SellerPath(Agent seller,Site stall){  // ↳ Definiert SellerPath mit Rückgabetyp (double Metres,double Seconds)?
        var pickup=Map.Find(seller.At,Home.Door);  // ↳ Initialisiert pickup mit Map.Find(seller.At,Home.Door)
        var route=Map.Find(Home.Door,stall.Door);  // ↳ Initialisiert route mit Map.Find(Home.Door,stall.Door)
        if(pickup==null||route==null)return null;  // ↳ Liefert null, falls pickup==null||route==null
        double metres=0,time=Duration("load");  // ↳ Legt metres, time vom Typ double an
        var at=seller.At;  // ↳ Initialisiert at mit seller.At
        foreach(var p in pickup.Concat(route)){  // ↳ Verarbeitet jedes p aus pickup.Concat(route)
            metres+=Map.Distance(at,p);  // ↳ Ergänzt metres um Map.Distance(at,p)
            time+=Map.Cost(at,p);at=p;  // ↳ Ergänzt time um Map.Cost(at,p)
        }  // ↳ Ende von Schleife über pickup.Concat(route)
        return (metres,time);  // ↳ Liefert (metres,time)
    }  // ↳ Ende von SellerPath
    (double Metres,double Seconds)? CustomerPath(Agent buyer,Site stall){  // ↳ Definiert CustomerPath mit Rückgabetyp (double Metres,double Seconds)?
        var at=buyer.Next??buyer.At;  // ↳ Initialisiert at mit buyer.Next oder ersatzweise buyer.At
        var other=Map.Find(at,Counter(stall));  // ↳ Initialisiert other mit Map.Find(at,Counter(stall))
        if(other==null)return null;  // ↳ Liefert null, falls other==null
        double distance=0,wait=buyer.Next.HasValue?(1-buyer.Alpha)*Map.Cost(buyer.At,at):0;  // ↳ Legt distance, wait vom Typ double an
        foreach(var p in other){wait+=Map.Cost(at,p);distance+=Map.Distance(at,p);at=p;}  // ↳ Verarbeitet jedes p aus other
        return (distance,wait);  // ↳ Liefert (distance,wait)
    }  // ↳ Ende von CustomerPath
    Trade? PriceTrade(int stallId,string key,int quality,int wanted,bool staff,Offer? request,decimal unit,int recipient=0){  // ↳ Definiert PriceTrade mit Rückgabetyp Trade?
        if(IngredientHeld(key,quality)||!Produce(key)||quality is <0 or >2||wanted<1)return null;  // ↳ Liefert null, falls IngredientHeld(key,quality)||!Produce…
        var stall=By(stallId);  // ↳ Initialisiert stall mit By(stallId)
        if(stall==null||stall.Kind is not ("market" or "stand"))return null;  // ↳ Liefert null, falls stall==null||stall.Kind is not ("market"…
        var seller=staff?Helper:Player;  // ↳ Initialisiert seller mit je nach staff entweder Helper oder Player
        if(!CanSell(seller,staff))return null;  // ↳ Liefert null, falls !CanSell(seller,staff)
        if(unit!=0){  // ↳ Führt den Zweig aus, wenn unit!=0
            // An explicit bid covers the chosen quantity. Never shrink it silently.
            var sheet=CompareStand(stallId,key,quality,wanted,staff,unit);  // ↳ Initialisiert sheet mit CompareStand(stallId,key,quality,wanted…
            return recipient==0?sheet.Preferred:sheet.Deals.GetValueOrDefault(recipient);  // ↳ Liefert je nach recipient==0 entweder sheet.Preferred oder sheet.Deals…
        }  // ↳ Ende von Bedingung unit!=0
        int n=Math.Min(wanted,Math.Min(TransportLimit(staff),AvailableStock(key,quality)));  // ↳ Initialisiert n mit den kleineren Wert aus (wanted,Math.Min(TransportLimit(staff)…
        return RegionalOffer(stall,key,quality,n,staff,request);
    }
    Trade? RegionalOffer(Site stall,string key,int quality,int n,bool staff,Offer? request,Bouquet? bouquet=null){  // ↳ Ein gebundener Strauß bringt seine eigenen Stiele mit.
        var seller=staff?Helper:Player;
        if(n<=0)return null;  // ↳ Liefert null, falls n<=0
        if(request!=null&&(request.N!=n||request.Until<F.Day||F.World.Wallet[request.Buyer]<request.Reward))return null;  // ↳ Liefert null, falls request!=null&&(request.N!=n||request…
        decimal price=request?.Reward??Game.Value(key,quality,n);  // ↳ Initialisiert price mit request?.Reward oder ersatzweise Game.Value(key…
        if(stall.Kind=="stand")price+=Premium(price);  // ↳ Ergänzt price um Premium(price), falls stall.Kind=="stand"
        var buyer=request!=null?Courier(request):Buyers.Where(x=>x.Wallet>=price).OrderBy(x=>x.Visits).ThenByDescending(x=>x.Wallet).FirstOrDefault();  // ↳ Initialisiert buyer mit je nach request!=null entweder Courier(request) oder Buyers.Where(x=>x…
        if(buyer==null||SellerPath(seller,stall) is not {} walk||CustomerPath(buyer,stall) is not {} other)return null;  // ↳ Liefert null, falls buyer==null||SellerPath(seller,stall) is…
        return new(stall.Id,buyer.Id,key,quality,n,price,walk.Metres,(Math.Max(walk.Seconds,other.Seconds)+Duration("sell"))*ClockRate,staff)  // ↳ Liefert eine neue Instanz mit (stall.Id,buyer.Id,key,quality,n,price…
            {Request=request?.Id??0,BoundFlowers=bouquet!=null,Load=bouquet==null?new(Allocate(key,quality,n)):new(bouquet.Stems())};  // ↳ Markt, Stand und Anfragen verwenden die freien Stücke, die Floristik nur den Strauß.
    }  // ↳ Ende von PriceTrade
    internal Cell Counter(Site stall){  // ↳ Definiert Counter mit Rückgabetyp Cell
        foreach(var (dx,dz) in new (int,int)[]{(1,0),(-1,0),(0,1),(0,-1)}){  // ↳ Setzt Counter fort
            var cell=stall.Door.Offset(dx,dz);  // ↳ Initialisiert cell mit stall.Door.Offset(dx,dz)
            if(Map.Free(cell))return cell;  // ↳ Liefert cell, falls Map.Free(cell)
        }  // ↳ Ende von Counter
        return stall.Door;  // ↳ Liefert stall.Door
    }  // ↳ Ende von Counter
    List<TaskOrder> DeliveryJobs(Trade t)=>[  // ↳ DeliveryJobs liefert [ new("load",Home.Door,Home.Id,t.K,t.Q,t…
        new("load",Home.Door,Home.Id,t.K,t.Q,t.Units,t.Buyer){Request=t.Request},  // ↳ Ergänzt die Deklaration von DeliveryJobs
        new("sell",By(t.Stall)!.Door,t.Stall,t.K,t.Q,t.Units,t.Buyer){Request=t.Request,Cents=t.Request==0,RegionalPrice=t.Request==0,UnitPrice=t.UnitPrice,Direct=t.UnitPrice>0,BidPoints=t.BidPoints}  // ↳ Ergänzt die Deklaration von DeliveryJobs
    ];  // ↳ Ergänzt die Deklaration von DeliveryJobs
    public Result Ship(Trade offer)=>Ship(offer,out _);  // ↳ Auch Aufträge ohne offene Warenansicht brauchen denselben Abgleich.
    public Result Ship(Trade offer,out bool changedLots){  // ↳ Der Handel kann bei gewechselter Entnahme die neuen Chargen anzeigen.
        changedLots=false;  // ↳ Ein geänderter Preis oder ein gesperrtes Ziel ist kein Chargenwechsel.
        var t=offer.SelectedBuyer!=0?PersonalOffer(offer.Stall,offer.K,offer.Q,offer.Units,offer.Staff,offer.UnitPrice,offer.SelectedBuyer):offer.UnitPrice!=0?StandOffer(offer.Stall,offer.K,offer.Q,offer.Units,offer.Staff,offer.UnitPrice):offer.Request==0?Offer(offer.Stall,offer.K,offer.Q,offer.Units,offer.Staff):RequestQuote(offer.Staff);  // ↳ Initialisiert t mit je nach offer.SelectedBuyer!=0 entweder PersonalOffer… oder offer.UnitPrice!…
        if(t!=offer||t?.Load is not {} load){  // ↳ Die Freigabe umfasst die gezeigte Ware und alle bisherigen Angebotsbedingungen.
            changedLots=t?.Load is {} current&&offer.Load is {} previous&&!current.Equals(previous);  // ↳ Eine neu freigegebene Charge kann trotz unverändertem Betrag zuerst fällig sein.
            if(changedLots)return No("Andere Chargen vorgesehen. Prüfe die Ware und wähle das Angebot erneut.");  // ↳ Ohne neue Auswahl keine Ware binden.
            return No("Angebot geändert. Bitte neu auswählen.");  // ↳ Übrige Änderungen betreffen etwa Preis, Weg oder Käufer.
        }  // ↳ Erst nach dem vollständigen Vergleich die Ladung übernehmen.
        var dispatch=load.Copy();  // ↳ Das neue, vollständig abgeglichene Angebot liefert die verbindlichen Stücke ohne zweite Entnahmeprüfung.
        if(dispatch.Count!=t.Units)return No("Diese Menge ist nicht mehr frei.");  // ↳ Meldet die Ablehnung „Diese Menge ist nicht mehr frei.“, falls dispatch.Count!=t.Units
        return StartSale(t,dispatch);
    }
    (TaskOrder? Sale,TaskOrder? Meeting) confirmedSale;  // ↳ Behält beide unveränderlichen Belege nur in der laufenden Sitzung.
    (TaskOrder?,TaskOrder?) CurrentSale(){  // ↳ Ein Verkauf kann von der Hofleitung oder der Aushilfe ausgehen.
        var sale=Player.Jobs.Find(j=>j.Tool=="sell")??Helper.Jobs.Find(j=>j.Tool=="sell");  // ↳ Erfasst die Zusage auch vor dem Beladen.
        return sale is {Buyer:>=2 and <=5}?(sale,S.People[sale.Buyer].Jobs.FirstOrDefault()):default;  // ↳ Eine Dorfrunde hat eigene Belege und keine Verkaufsaufgabe.
    }  // ↳ Ende der Belegsuche.
    int[]? playerCargo,helperCargo;  // ↳ Jede Person kann noch mit einer früheren Lieferung heimkehren.
    int[]? Cargo(Agent seller)=>seller==Player?playerCargo:helperCargo;  // ↳ Nur Spieler und Aushilfe tragen diese Ladungen.
    void BindCargo(Agent seller){  // ↳ Nur bei Versand, Laden, Freigabe oder echtem Verderb neu binden.
        var copy=seller.Dispatch is {Count:>0 and <=BarrowLimit} ids?ids.ToArray():null;  // ↳ Auch mehrere Stücke derselben Charge bleiben erhalten.
        if(seller==Player)playerCargo=copy;else helperCargo=copy;  // ↳ Eine andere laufende Fahrt bleibt unangetastet.
    }  // ↳ Ende der Übernahme.
    internal void RememberSale(){  // ↳ Beim Laden und nach der alten Zuteilung beide vorhandenen Listen übernehmen.
        confirmedSale=CurrentSale();BindCargo(Player);BindCargo(Helper);  // ↳ Ein Heimweg braucht keine offene Verkaufszusage.
    }  // ↳ Ende der Wiederaufnahme.
    bool SameCargo(Agent seller)=>Cargo(seller) is {} saved&&seller.Dispatch is {} ids&&saved.SequenceEqual(ids);  // ↳ Vergleiche Inhalte statt Listenreferenzen.
    bool CargoIntact(Agent seller)=>Cargo(seller)==null?seller.Dispatch==null:SameCargo(seller);  // ↳ Eine leere Hand und eine fehlende Ladung unterscheiden.
    int PromisedUnits(Agent seller,int lot){  // ↳ Bei der Angebotsprüfung weder Listen kopieren noch Suchfunktionen anlegen.
        int n=0;  // ↳ Zählt die Belegung auch in einem noch nicht bestätigten oder widersprüchlichen Stand.
        if(Cargo(seller) is {} ids){  // ↳ Eine bestehende Zusage bindet weiterhin die ursprünglichen Stücke.
            foreach(int id in ids)if(id==lot)n++;  // ↳ Eine nachträglich vertauschte Liste kann diese Sperre nicht lösen.
        }else if(seller.Dispatch is {} pending){  // ↳ Ohne Zusage bleiben eingetragene Stücke für die unabhängige Bestandsprüfung sichtbar.
            foreach(int id in pending)if(id==lot)n++;  // ↳ Eine Überbelegung muss als negativer Freibestand erkennbar sein.
        }  // ↳ Die beiden Darstellungen werden nie zusammengezählt.
        return n;  // ↳ Ohne einzelne Zuordnung ist die Charge für diese Person frei.
    }  // ↳ Ende der Reservierungszählung.
    internal bool SaleIntact=>confirmedSale==CurrentSale()&&CargoIntact(Player)&&CargoIntact(Helper);  // ↳ Speichern verlangt auch unveränderte Rückfahrten.
    void EndSale(Agent seller,TaskOrder job,bool delivered){  // ↳ Beendet die einmalige Preisbindung bei Übergabe, Rückgabe und Abbruch.
        var original=confirmedSale.Sale??job;  // ↳ Ein abgewiesener Ersatzpreis gehört nicht zum vereinbarten Gespräch.
        if(delivered)BindCargo(seller);  // ↳ Nach erfolgreicher Übergabe ist die Ladung leer.
        else if(Cargo(seller) is {} saved&&!SameCargo(seller))seller.Dispatch=[..saved];  // ↳ Die ursprünglichen Stücke bleiben bis zum Haus reserviert.
        confirmedSale=default;  // ↳ Die Zusage gilt nur für die abgeschlossene Fahrt.
        ResolveTalk(seller,original,delivered);  // ↳ Ordnet auch den Abbruch wieder dem ursprünglich angenommenen Gebot zu.
    }  // ↳ Ende der Verkaufsbindung.
    Result StartSale(Trade t,List<int> dispatch){
        var voice=SaleVoice(t);  // ↳ Vor der Bindung der Ware: der Käufer sagt zum vereinbarten Preis seinen Satz (BP-066.13).
        var seller=t.Staff?Helper:Player;
        seller.Dispatch=dispatch;  // ↳ Setzt seller.Dispatch auf dispatch
        var shop=By(t.Stall)!;  // ↳ Initialisiert shop mit By(t.Stall)!
        var buyer=S.People[t.Buyer];  // ↳ Initialisiert buyer mit S.People[t.Buyer]
        ArrangeHandover(buyer,new("meet",Counter(shop),shop.Id){Request=t.Request,RegionalPrice=t.Request==0,UnitPrice=t.UnitPrice,BidPoints=t.BidPoints});  // ↳ Ruft ArrangeHandover auf
        seller.Jobs.AddRange(DeliveryJobs(t));  // ↳ Ruft seller.Jobs.AddRange mit DeliveryJobs(t) auf
        confirmedSale=CurrentSale();BindCargo(seller);  // ↳ Nur die neu versandte Ladung binden, einen fremden Heimweg nicht neu einlesen.
        if(t.Staff)S.Trips++;  // ↳ Erhöht S.Trips um eins, falls t.Staff
        NoteVoice(voice);  // ↳ Die Zusage steht mit ihrer Stimme im Stimmenbuch des Hofbuchs.
        Revision++;return Yes($"{buyer.Name} erwartet {t.Units} × {Valley.Content.Goods[t.K].Name} für {Euro.Show(t.Price)}.{Quoted(voice)}");  // ↳ Erhöht Revision um eins, die Meldung trägt den Satz des Käufers.
    }  // ↳ Ende von Ship
    Result Close(Agent seller,TaskOrder job){  // ↳ Definiert Close mit Rückgabetyp Result
        var buyer=S.People[job.Buyer];  // ↳ Initialisiert buyer mit S.People[job.Buyer]
        var meeting=buyer.Jobs.FirstOrDefault();  // ↳ Initialisiert meeting mit den ersten Treffer oder den Standardwert aus buyer.Jobs
        if(confirmedSale!=(job,meeting)||!SameCargo(seller)){  // ↳ Vor jeglicher Zahlung auch die ursprünglich bestätigte Ladung verlangen.
            buyer.Jobs.Clear();buyer.Road.Clear();buyer.Rest=3;  // ↳ Entlässt den Haushalt, die bestehende Rückgabe bringt die Ware heim.
            return No("Die Verkaufszusage hat sich geändert. Die Ware geht zurück zum Haus.");  // ↳ Erklärt den ausbleibenden Erlös.
        }  // ↳ Der ursprüngliche Auftrag kann regulär abgerechnet werden.
        if(job.Request!=0){  // ↳ Führt den Zweig aus, wenn job.Request!=0
            decimal agreed=F.World.Open?.Reward??0;  // ↳ Initialisiert agreed mit F.World.Open?.Reward oder ersatzweise 0
            var receipt=Game.Accept(job.Request);  // ↳ Initialisiert receipt mit Game.Accept(job.Request)
            buyer.Jobs.Clear();buyer.Road.Clear();buyer.Rest=3;  // ↳ Leert buyer.Jobs
            if(receipt.Ok)issuedRequest=null;  // ↳ Die abgeschlossene Zusage kann keinen weiteren Verkauf freigeben.
            if(receipt.Ok){SaleReceipt(seller,job,agreed);NoteServed(job.Buyer,job.Units,job.Q);Consume(seller.Dispatch!);seller.Dispatch=null;buyer.Visits++;buyer.Shopping=new(job.K,job.Units);}  // ↳ Führt den Zweig aus, wenn receipt.Ok
            return receipt;  // ↳ Liefert receipt
        }  // ↳ Ende von Bedingung job.Request!=0
        buyer.Jobs.Clear();buyer.Road.Clear();buyer.Rest=3;  // ↳ Leert buyer.Jobs
        var shop=By(job.Id);  // ↳ Initialisiert shop mit By(job.Id)
        if(shop==null||shop.Kind is not ("market" or "stand")||seller.At!=shop.Door||  // ↳ Meldet die Ablehnung „Die Übergabe wurde abgebrochen.“, falls shop==null||shop.Kind is not ("market"…
            meeting is not {Tool:"meet"}||meeting.Id!=shop.Id||buyer.At!=meeting.Goal||buyer.Next!=null||  // ↳ Ergänzt die Bedingung shop==null||shop.Kind is not ("market" or…
            job.Units<1||job.Units>TransportLimit(seller==Helper)||seller.Dispatch?.Count!=job.Units)  // ↳ Verknüpft die Teilausdrücke mit <
            return No("Die Übergabe wurde abgebrochen.");  // ↳ Meldet die Ablehnung „Die Übergabe wurde abgebrochen.“
        if(job.RegionalPrice!=meeting.RegionalPrice)return No("Die Preiszusage stimmt nicht überein.");  // ↳ Verhindert eine einseitige Änderung der Preisart während der Übergabe.
        decimal sum=BasePrice(job);  // ↳ Initialisiert sum mit BasePrice(job)
        decimal worth=sum;  // ↳ Marktwert der Ladung vor der Buchung, Vergleichswert für die Erinnerung an den Preis (BP-083.05).
        decimal bonus=shop.Kind=="stand"?Bonus(job,sum):0;  // ↳ Initialisiert bonus mit je nach shop.Kind=="stand" entweder Bonus(job,sum) oder 0
        if(job.UnitPrice!=0){  // ↳ Führt den Zweig aus, wenn job.UnitPrice!=0
            decimal total=job.UnitPrice*job.Units;  // ↳ Initialisiert total mit job.UnitPrice*job.Units
            if(!AgreedAtStand(job,shop,sum))return No("Stückpreis ungültig.");  // ↳ Meldet die Ablehnung „Stückpreis ungültig.“, falls !AgreedAtStand(job,shop,sum)
            sum=Math.Min(sum,total);bonus=total-sum;  // ↳ Setzt sum auf den kleineren Wert aus (sum,total)
        }  // ↳ Ende von Bedingung job.UnitPrice!=0
        if(buyer.Wallet<sum+bonus||!Game.CanCreditSale(sum+bonus,job.Units))return No("Die Übergabe wurde abgebrochen.");  // ↳ Meldet die Ablehnung „Die Übergabe wurde abgebrochen.“, falls buyer.Wallet<sum+bonus||!Game…
        var r=Game.BookSale(job.K,job.Q,job.Units,sum);  // ↳ Initialisiert r mit Game.BookSale(job.K,job.Q,job.Units,sum)
        if(!r.Ok)return r;  // ↳ Liefert r, falls !r.Ok
        if(bonus>0){  // ↳ Führt den Zweig aus, wenn bonus>0
            Game.BookMoney("Direktverkauf", bonus, job.K);  // ↳ Ruft Game.BookMoney auf
            F.Stats["revenue"]+=bonus;  // ↳ Ergänzt F.Stats["revenue"] um bonus
        }  // ↳ Ende von Bedingung bonus>0
        Spend(buyer,sum+bonus);buyer.Visits++;buyer.Shopping=new(job.K,job.Units);  // ↳ Ruft Spend auf
        SaleReceipt(seller,job,sum+bonus);  // ↳ Ruft SaleReceipt auf
        if(shop.Kind=="stand")MemorizePrice(buyer.Id,job.K,worth,sum+bonus);  // ↳ Nur am Hofstand verhandelt der Haushalt selbst, ein fairer oder sehr hoher Preis bleibt in Erinnerung.
        Consume(seller.Dispatch);  // ↳ Ruft Consume mit seller.Dispatch auf
        seller.Dispatch=null;  // ↳ Setzt seller.Dispatch auf null
        return Yes($"{buyer.Name}   ·   {job.Units} × {Valley.Content.Goods[job.K].Name}   ·   {Euro.Show(sum+bonus,true)}");  // ↳ Ruft Yes auf
    }  // ↳ Ende von Close
    void UseLots(string key,int grade,int units){  // ↳ Definiert die Aktion UseLots
        var items=Allocate(key,grade,units);  // ↳ Initialisiert items mit Allocate(key,grade,units)
        if(items.Count!=units)throw new InvalidOperationException("Fehlende Warencharge.");  // ↳ Lehnt die Eingabe mit InvalidOperationException ab, falls items.Count!=units
        Consume(items);  // ↳ Ruft Consume mit items auf
    }  // ↳ Ende von UseLots
    Result Complete(Agent actor,TaskOrder j){  // ↳ Prüft die vereinbarte Arbeit bei Ankunft vor ihrer Ausführung.
        if((j.SeedPoints!=null||j.SpotCount!=0)&&(actor!=Player||actor.At!=j.Goal||!ValidPointOrder(j)))  // ↳ Ein veränderter oder fremder Punktauftrag verbraucht weder Saat noch einen Beetplatz.
            return No("Die Punktsaat passt nicht mehr zum Beet. Setze die Punkte neu.");  // ↳ Die reguläre Auftragsliste gibt die Reservierung frei.
        if(j.Tool=="tie")return FinishBouquet();
        if(VaseJob(j.Tool))return FinishVase();
        if(AssemblyJob(j.Tool))return CompleteAssembly(actor,j);  // ↳ Liefert CompleteAssembly(actor,j), falls AssemblyJob(j.Tool)
        if(j.Tool=="switch_site")return TurnSwitch(actor,j);  // ↳ Liefert TurnSwitch(actor,j), falls j.Tool=="switch_site"
        if(GardenWork(j.Tool))return FinishGardenWork(j);  // ↳ Liefert FinishGardenWork(j), falls GardenWork(j.Tool)
        if(ShelfJob(j.Tool))return AtShelf(j);  // ↳ Liefert AtShelf(j), falls ShelfJob(j.Tool)
        if(SupplyJob(j.Tool))return Handover(actor,j);  // ↳ Liefert Handover(actor,j), falls SupplyJob(j.Tool)
        if(WaterWork(j.Tool))return CompleteWater(j);  // ↳ Liefert CompleteWater(j), falls WaterWork(j.Tool)
        if(j.Tool is "blend" or "sift")return WorkBin(j);  // ↳ Liefert WorkBin(j), falls j.Tool is "blend" or "sift"
        if(Shipping(j.Tool))return FreightStep(actor,j);  // ↳ Liefert FreightStep(actor,j), falls Shipping(j.Tool)
        if(j.Tool is "meal" or "drink" or "snack")return CompleteBreak(j);  // ↳ Liefert CompleteBreak(j), falls j.Tool is "meal" or "drink" or "snack"
        if(j.Tool=="sit")return FinishPause(j);  // ↳ Liefert FinishPause(j), falls j.Tool=="sit"
        if(HomeLife.Break(j.Tool))return FinishHomeBreak(j);  // ↳ Essen am Tisch, Lesen, Duschen, Baden und Wäsche im Eigenheim.
        if(j.Tool=="earth")return FinishEarth(j);  // ↳ Liefert FinishEarth(j), falls j.Tool=="earth"
        if(Pasture.Job(j.Tool))return DoPasture(actor,j);  // ↳ Arbeiten am Offenstall und die Verarbeitung im Landhaus (BP-052.02, 054.01).
        if(j.Tool.StartsWith("fish_",StringComparison.Ordinal))return FinishFishing(j);  // ↳ Liefert FinishFishing(j), falls j.Tool.StartsWith("fish_"…
        if(j.Tool==Outskirts.Tool)return FinishForay(j);  // ↳ Rückkehr aus dem Umland mit Funden und Tageskarte (BP-093.01) oder aus einem Gebiet der Landkarte (BP-012.01).
        if(j.Tool is "cook" or "jar")return DoKitchen(j);  // ↳ Liefert DoKitchen(j), falls j.Tool is "cook" or "jar"
        if(j.Tool.StartsWith("hen_",StringComparison.Ordinal))return DoPoultry(actor,j);  // ↳ Liefert DoPoultry(actor,j), falls j.Tool.StartsWith("hen_"…
        if(Apiary.Job(j.Tool))return DoBees(actor,j);  // ↳ Arbeiten am Bienenstand (BP-052.01).
        if(Smokery.Job(j.Tool))return DoSmoke(actor,j);  // ↳ Räuchern an der Räucherkammer (BP-047.13).
        if(FestTasks.Job(j.Tool))return DoFest(actor,j);  // ↳ Aufgabe am Festplatz eines Jahreszeitenfests (BP-088.06).
        if(j.Tool=="plant")return Plant(j);  // ↳ Liefert Plant(j), falls j.Tool=="plant"
        if(j.Tool=="roots")return GiveWater(j.Id);  // ↳ Liefert GiveWater(j.Id), falls j.Tool=="roots"
        if(j.Tool=="pick")return Pick(j.Id);  // ↳ Liefert Pick(j.Id), falls j.Tool=="pick"
        if(j.Tool=="deliver"){  // ↳ Führt den Zweig aus, wenn j.Tool=="deliver"
            if(S.Payload==null||j!=ReturnToStore())return No("Lieferung stimmt nicht mit dem Korb überein.");  // ↳ Meldet die Ablehnung „Lieferung stimmt nicht mit dem Korb überein.“, falls S.Payload==null||j!=ReturnToStore()
            S.Payload=null;  // ↳ Setzt S.Payload auf null
            return Yes($"{j.Units} Stück am Haus eingelagert.");  // ↳ Ruft Yes auf
        }  // ↳ Ende von Bedingung j.Tool=="deliver"
        if(j.Tool=="return"){  // ↳ Führt den Zweig aus, wenn j.Tool=="return"
            ReturnBouquet(actor);
            actor.Dispatch=null;BindCargo(actor);  // ↳ Erst am Haus die Rückladung wieder verfügbar machen.
            return Yes($"{j.Units} Stück zurück am Haus.");  // ↳ Ruft Yes auf
        }  // ↳ Ende von Bedingung j.Tool=="return"
        if(j.Tool=="load")return Yes($"{j.Units} × {Valley.Content.Goods[j.K].Name} abgeholt.");  // ↳ Ruft Yes auf, falls j.Tool=="load"
        if(j.Tool=="sell")return Close(actor,j);  // ↳ Liefert Close(actor,j), falls j.Tool=="sell"
        if(j.Tool=="walk")return Yes("");  // ↳ Ruft Yes mit "" auf, falls j.Tool=="walk"
        if(j.Tool=="hoe"){  // ↳ Führt den Zweig aus, wenn j.Tool=="hoe"
            var site=j.BedSite(F.Next);  // ↳ Initialisiert site mit j.BedSite(F.Next)
            var ok=CheckSite(site);if(!ok.Ok)return ok;  // ↳ Initialisiert ok mit CheckSite(site)
            var ground=new Dirt{Moisture=NewBedMoisture(site)};  // ↳ Den Boden vor der ersten Wassergabe erfassen.
            if(Nature.Climate>0&&F.Options.Reserve)ground.Layers=SoilLayers.Start(ground.ExactMoisture);  // ↳ Die Anfangsfeuchte zählt nicht als Gießmenge.
            S.Sites.Add(site);F.Next++;F.Tiles.Add(new(){Id=site.Id,SquareMetres=site.Area,Pos=new(j.Goal.X,j.Goal.Z),Soil=ground});  // ↳ Ergänzt site in S.Sites
            // The bed is no longer open meadow: the grid of the ground reads it anew.
            climate=null;  // ↳ Setzt climate auf null
            F.Stats["dug"]++;  // ↳ Erhöht F.Stats["dug"] um eins
            if(site.Form!=null)return Yes($"{site.Area:0.##} m² {(j.Raised?"Hochbeet":"Beet")} vorbereitet");  // ↳ Ruft Yes auf, falls site.Form!=null
            return Yes(j.Raised?"4 m² Hochbeet vorbereitet":"4 m² vorbereitet");  // ↳ Ruft Yes auf
        }  // ↳ Ende von Bedingung j.Tool=="hoe"
        if(j.Tool=="fill"){  // ↳ Führt den Zweig aus, wenn j.Tool=="fill"
            decimal amount=S.Water.Fill();return amount==0?No("Kanne voll oder Brunnen leer."):Yes($"+{Measures.Show(amount,Unit.Litre)} in der Kanne");  // ↳ Initialisiert amount mit S.Water.Fill()
        }  // ↳ Ende von Bedingung j.Tool=="fill"
        if(j.Tool=="store"){  // ↳ Führt den Zweig aus, wenn j.Tool=="store"
            decimal amount=S.Water.Store();return amount==0?No("Kanne leer oder Tonne voll."):Yes($"+{Measures.Show(amount,Unit.Litre)} in der Regenstation");  // ↳ Initialisiert amount mit S.Water.Store()
        }  // ↳ Ende von Bedingung j.Tool=="store"
        if(F.Find(j.Id) is not {} b)return No("Beet fehlt.");  // ↳ Meldet die Ablehnung „Beet fehlt.“, falls F.Find(j.Id) is not {} b
        if(j.Tool=="save_seed")return TakeSeed(b);  // ↳ Liefert TakeSeed(b), falls j.Tool=="save_seed"
        if(j.Tool=="cross")return Pollinate(b,j.Mate);  // ↳ Liefert Pollinate(b,j.Mate), falls j.Tool=="cross"
        if(j.Tool=="water"){  // ↳ Führt den Zweig aus, wenn j.Tool=="water"
            decimal demand=WaterRequired(j);  // ↳ Initialisiert demand mit WaterRequired(j)
            if(j.WaterCap is int cap&&RuleWaterBlock(cap,demand,0) is {} held)return No(held==TroughFirst?  // ↳ Den noch offenen Bedarf vor jeder Kanne prüfen, keine verkürzte Gabe erfinden.
                $"Gießauftrag gestoppt. Den Tränken im Offenstall fehlen {TroughNeed} l für die Nacht, so viel Wasser bleibt im Brunnen.":  // ↳ Die Tiere trinken zuerst (BP-052.02).
                "Gießauftrag gestoppt. Hoflimit oder Wasserrücklage reicht nicht mehr für die vollständige Gabe.");  // ↳ Sonst bleibt die bisherige Meldung.
            // Round moisture once for the complete dose, not once per can.
            decimal goal=j.PourLeft>0&&j.NeedCap==null?j.PourGoal:Irrigation.After(b,demand);  // ↳ Bei gesunkenem Bedarf das alte Ziel nicht nachträglich herstellen.
            decimal litres=j.PourLeft>0?S.Water.ContinuePour(b,demand,Diary.Trials):S.Water.Give(b,j.WaterTarget,j.NeedCap!=null?demand:j.DoseLitres,Diary.Trials);  // ↳ Die heute nötige Gabe und ihre bestätigte Obergrenze zugleich einhalten.
            if(actor==Player&&litres>0&&litres<demand&&S.Water.Well>0&&b.Soil.Moisture<100)  // ↳ Nur noch wirklich benötigte Restmengen nachfüllen.
                actor.Jobs.Insert(1,j with{PourLeft=demand-litres,PourGoal=goal,DoseLitres=null,NeedCap=j.NeedCap!=null?demand-litres:null});  // ↳ Die erste Kanne nicht noch einmal in die Freigabe rechnen.
            else if(j.PourLeft>0&&litres==demand&&goal>b.Soil.ExactMoisture)b.Soil.SetMoisture(goal);  // ↳ Sonst gilt die Bedingung j.PourLeft>0&&litres==demand&&goal>b.Soil…
            if(litres>0)PlantState(b).Record(new(F.Day,"water",litres){Minute=Math.Min(1439,(int)F.Minutes)});  // ↳ Ruft PlantState(b).Record auf, falls litres>0
            return litres>0?Yes($"{Measures.Show(litres,Unit.Litre)} gegossen"+(Game.Wet(b)?"":$" · noch {Measures.Show(Irrigation.Missing(b),Unit.Litre)} bis zum Bedarf")):No("Kein Wasser verfügbar oder Boden feucht.");  // ↳ Liefert je nach litres>0 entweder Yes($"{Measures… oder No("Kein Wasser…
        }  // ↳ Ende von Bedingung j.Tool=="water"
        if(j.Tool=="weed"&&!b.Weed)return No("Kein Unkraut mehr vorhanden.");  // ↳ Meldet die Ablehnung „Kein Unkraut mehr vorhanden.“, falls j.Tool=="weed"&&!b.Weed
        if(j.Tool=="harvest"&&!b.Ready)return No("Ernte nicht mehr verfügbar.");  // ↳ Meldet die Ablehnung „Ernte nicht mehr verfügbar.“, falls j.Tool=="harvest"&&!b.Ready
        if(j.Tool=="sow"&&!SeedAtHand(j))return No("Dieser Saatposten ist nicht mehr vorrätig.");  // ↳ Meldet die Ablehnung „Dieser Saatposten ist nicht mehr vorrätig.“, falls j.Tool=="sow"&&!SeedAtHand(j)
        var crop=b.Crop;  // ↳ Initialisiert crop mit b.Crop
        int exposure=b.Exposure;bool fed=b.Feed;  // ↳ Initialisiert exposure mit b.Exposure
        int harvested=j.Tool=="harvest"?Picking(b):0;  // ↳ Initialisiert harvested mit je nach j.Tool=="harvest" entweder Picking(b) oder 0
        int previousPicks=b.PickedCrop;  // ↳ Initialisiert previousPicks mit b.PickedCrop
        int parched=j.Tool=="harvest"?DryLoss(b):0;  // ↳ Initialisiert parched mit je nach j.Tool=="harvest" entweder DryLoss(b) oder 0
        // Fäulnis zählt nur, soweit sie über den Trockenstress derselben Ernte hinausgeht.
        int rotted=j.Tool=="harvest"?WetLoss(b):0;  // ↳ Initialisiert rotted mit je nach j.Tool=="harvest" entweder WetLoss(b) oder 0
        int frozen=j.Tool=="harvest"?FrostLoss(b):0;  // ↳ Initialisiert frozen mit je nach j.Tool=="harvest" entweder FrostLoss(b) oder 0
        int quality=j.Tool=="harvest"&&crop!=""?Game.Grade(b):0;  // ↳ Initialisiert quality mit je nach j.Tool=="harvest"&&crop!… entweder Game.Grade(b) oder 0
        var claim=j.Tool=="harvest"&&harvested==Game.HarvestUnits(b)?ClaimFor(b):null;  // ↳ Ermittelt den Anspruch für die gesamte Runde erst beim letzten Gang, vor dem Leeren des Beets.
        // The stand keeps its line while it regrows. The cleared bed forgets it.
        var strain=j.Tool=="harvest"?Bred(b):null;  // ↳ Initialisiert strain mit je nach j.Tool=="harvest" entweder Bred(b) oder null
        bool pollinated=j.Tool=="harvest"&&CrossProtected(b);  // ↳ Die bestätigte Einzelernte verwirft ausschließlich die Kreuzung dieses Beets.
        var action=j.Tool switch{"harvest"=>"basket","sow"=>"seed","weed"=>"hand","feed"=>"compost",_=>""};  // ↳ Initialisiert action mit den passenden Fall für j.Tool
        if(j.CutBack){  // ↳ Führt den Zweig aus, wenn j.CutBack
            if(j.Tool!="harvest"||b.Crop!=j.K)return No("Die Kultur hat sich geändert.");  // ↳ Meldet die Ablehnung „Die Kultur hat sich geändert.“, falls j.Tool!="harvest"||b.Crop!=j.K
            action="cutback";  // ↳ Setzt action auf "cutback"
        }  // ↳ Ende von Bedingung j.CutBack
        var result=Game.Apply(new(action,b.Pos,b.Id,j.K){Density=j.Density,Carry=harvested,SpotCount=j.SpotCount});  // ↳ Die bestätigte Punktzahl bestimmt Saatverbrauch und den späteren Ertrag.
        if(!result.Ok)return result;  // ↳ Liefert result, falls !result.Ok
        if(j.Tool=="sow"){  // ↳ Erst nach erfolgreicher Aussaat wird der Pflanzenbestand angelegt.
            StartCrop(b,j.Line);  // ↳ Übernimmt Herkunft und Qualität aus dem reservierten Saatposten.
            if(j.SeedPoints is {} points)PlantState(b).Positions=Enumerable.Range(0,points.Length).ToDictionary(i=>i,i=>points[i]);  // ↳ Jede Pflanzennummer folgt der tatsächlichen Klickreihenfolge.
        }  // ↳ Eine Reihensaat benötigt keine gesonderten Positionen.
        if(b.Crop!=""&&j.Tool is "sow" or "weed" or "feed")PlantState(b).Record(new(F.Day,j.Tool));  // ↳ Ruft PlantState(b).Record mit new(F.Day,j.Tool) auf, falls b.Crop!=""&&j.Tool is "sow" or "weed" or…
        if(j.Tool=="sow"&&By(j.Id)!.Kind=="glass")b.Age=1;  // ↳ Setzt b.Age auf 1, falls j.Tool=="sow"&&By(j.Id)!.Kind=="glass"
        if(j.Tool=="sow")Quicken(b,false);  // ↳ Ruft Quicken auf, falls j.Tool=="sow"
        if(j.Tool=="harvest"){  // ↳ Führt den Zweig aus, wenn j.Tool=="harvest"
            int days=ShelfLife(crop);  // ↳ Initialisiert days mit ShelfLife(crop)
            S.Lots.Add(new(F.Next++,crop,quality,harvested,F.Day,F.Day+days-1){Source=j.Id,Line=strain?.Id??0});  // ↳ Ergänzt new(F.Next++,crop,quality… in S.Lots
            if(strain!=null)strain.Picked+=harvested;  // ↳ Ergänzt strain.Picked um harvested, falls strain!=null
            RecordHarvest(crop,quality,harvested,previousPicks==0);  // ↳ Ruft RecordHarvest auf
            if(pollinated)result=Yes(result.Message+"  ·  Kreuzung mit der Frischernte verworfen");  // ↳ Bereits der erste erfolgreiche Gang schließt die Saatgewinnung aus, auch bei späterem Abbruch.
            if(b.RemainingCrop>0)return result;  // ↳ Liefert result, falls b.RemainingCrop>0
            if(parched>0&&S.Dry is {} dry)dry.Lost=Math.Min(DryLedger.Counter,dry.Lost+parched);  // ↳ Setzt dry.Lost auf den kleineren Wert aus (DryLedger.Counter,dry.Lost+parched), falls parched>0&&S.Dry is {} dry
            if(rotted>0&&S.Wet is {} wet)wet.Lost=Math.Min(DryLedger.Counter,wet.Lost+rotted);  // ↳ Setzt wet.Lost auf den kleineren Wert aus (DryLedger.Counter,wet.Lost+rotted), falls rotted>0&&S.Wet is {} wet
            if(frozen>0&&S.Frost is {} frost)frost.Lost=Math.Min(DryLedger.Counter,frost.Lost+frozen);  // ↳ Setzt frost.Lost auf den kleineren Wert aus (DryLedger.Counter,frost.Lost+frozen), falls frozen>0&&S.Frost is {} frost
            Quicken(b,true);  // ↳ Ruft Quicken auf
            Stubble(b);  // ↳ Ruft Stubble mit b auf
            TrialPicking(S.Lots[^1] with{N=previousPicks+harvested},exposure,fed);  // ↳ Ruft TrialPicking auf
            string refund=claim!=null?SettleClaim(claim):"";  // ↳ Initialisiert refund mit je nach claim!=null entweder SettleClaim(claim… oder ""
            if(refund!="")result=Yes(result.Message+"  ·  "+refund);  // ↳ Setzt result auf Yes(result.Message+" · "+refund), falls refund!=""
            if(j.CutBack)return Yes(result.Message+$" · treibt in {Count(b.Definition.Regrow,"Wachstumsnacht","Wachstumsnächten")} nach");  // ↳ Meldet den Rückschnitt mit „in 1 Wachstumsnacht“ in der Einzahl (BP-105.06).
        }  // ↳ Ende von Bedingung j.Tool=="harvest"
        return result;  // ↳ Liefert result
    }  // ↳ Ende von Complete
    // Game minutes per simulated second at 1x speed. One minute per second gives an awake day from
    // 07:00 to midnight about 17 real minutes (BP-004, longer days). Walking and work keep their
    // real-time pace, so more fits into one day. Sleep and rest are accelerated in the client.
    public const double ClockRate=1;  // ↳ Initialisiert ClockRate mit 1
    const double AwakeStep=.05;  // ↳ Initialisiert AwakeStep mit .05
    // An action can complete just after a tick boundary. Allow for one
    // pickup plus a wait for the customer and one handover at each door.
    internal static double Turnaround(int stops)=>(1+2*stops)*AwakeStep*ClockRate;  // ↳ Turnaround liefert (1+2*stops)*AwakeStep*ClockRate
    public void Advance(double seconds){  // ↳ Definiert die Aktion Advance
        if(!double.IsFinite(seconds)||seconds<0||seconds>3600)throw new ArgumentOutOfRangeException(nameof(seconds));  // ↳ Lehnt die Eingabe mit ArgumentOutOfRangeException ab, falls !double.IsFinite(seconds…
        if(FarmClosed)return;  // ↳ Beendet den Aufruf, falls FarmClosed
        ReviewChanges();  // ↳ Ruft ReviewChanges auf
        Span<double> atStop=stackalloc double[S.People.Count];  // ↳ Merkt je Person nur für diesen Aufruf die Zeit am erreichten Ziel.
        while(seconds>1e-8){  // ↳ Wiederholt den Block, solange seconds>1e-8
            bool asleep=Sleeping;  // ↳ Initialisiert asleep mit Sleeping
            double recovery=asleep?SleepRate(Player.Jobs[0]):1;  // ↳ Bett, Komfort und Raumwirkung im Eigenheim, sonst 1 (BP-021.38).
            double remaining=Resting?Remaining:double.PositiveInfinity;  // ↳ Initialisiert remaining mit je nach Resting entweder Remaining oder double.PositiveIn…
            double dt=Math.Min(Math.Min(asleep?.25:AwakeStep,seconds),Math.Min(1440-F.Minutes,remaining)/ClockRate);  // ↳ Initialisiert dt mit den kleineren Wert aus (Math.Min(asleep?.25:AwakeStep,seconds)…
            if(S.Staff is {Crew.Count:>0})dt=Math.Min(dt,(Math.Floor(F.Minutes+1e-8)+1-F.Minutes)/ClockRate);  // ↳ Jede Schichtgrenze liegt auf einer vollen Minute und trennt nur die Teilschritte.
            if(S.Retail!=null)dt=BeforeVillageShopping(dt);  // ↳ Beginnt ein geplanter Einkauf mitten im Bild, endet nur dieser Teilschritt dort.
            seconds-=dt;  // ↳ Zieht dt von seconds ab
            atStop.Fill(dt);  // ↳ Bereits anwesende Gäste können den ganzen Teilschritt an der Kasse nutzen.
            foreach(var person in S.People){  // ↳ Verarbeitet jedes person aus S.People
                if(person==Helper&&!HelperPresent||person==Player&&asleep)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls person==Helper&&!HelperPresent||person=…
                Step(person,dt,F.Minutes+dt*ClockRate,atStop);  // ↳ Das Zeitfenster endet für alle Menschen in derselben Spielminute.
            }  // ↳ Ende von Schleife über S.People
            StepCrew(dt);  // ↳ Ruft StepCrew mit dt auf
            double clock=F.Minutes;  // ↳ Initialisiert clock mit F.Minutes
            F.Minutes+=dt*ClockRate;F.Played+=dt;  // ↳ Ergänzt F.Minutes um dt*ClockRate
            VillageShoppingBetween(clock,F.Minutes);  // ↳ Ruft VillageShoppingBetween auf
            RulesBetween(clock,F.Minutes);  // ↳ Ruft RulesBetween auf
            CarterReturn();  // ↳ Der Fuhrmann kommt zurück, sobald die Uhr seine Rückkehr erreicht (BP-012.07).
            HallTick(atStop);  // ↳ Das Regal und die Kasse zählen nur die Zeit seit der Ankunft.
            S.Body=S.Body.After(dt*ClockRate,asleep,recovery);  // ↳ Hunger, Durst und Müdigkeit, im Schlaf mit der Erholung des Schlafplatzes.
            if(F.Minutes>=1440-1e-8){  // ↳ Führt den Zweig aus, wenn F.Minutes>=1440-1e-8
                var result=CloseDate(true);  // ↳ Initialisiert result mit CloseDate(true)
                Say(result.Message,true);  // ↳ Ruft Say auf
                if(!result.Ok)return;  // ↳ Ein abgelehnter Tageswechsel darf bei Mitternacht keine Endlosschleife starten.
            }  // ↳ Ende von Bedingung F.Minutes>=1440-1e-8
            if(Resting&&Remaining<=1e-8){  // ↳ Führt den Zweig aus, wenn Resting&&Remaining<=1e-8
                F.Minutes=Player.Jobs[0].Units;  // ↳ Setzt F.Minutes auf Player.Jobs[0].Units
                Say(Wake().Message,true);  // ↳ Ruft Say auf
                return;  // ↳ Beendet den Aufruf
            }  // ↳ Ende von Bedingung Resting&&Remaining<=1e-8
        }  // ↳ Ende von while-Schleife
    }  // ↳ Ende von Advance
    internal static readonly Lazy<Dictionary<string,ContentCard>> ToolsByWork=new(IndexTools);  // ↳ Grundwerkzeug je Handgriff, wie bisher genau eine Karte je Arbeit.
    static Dictionary<string,ContentCard> IndexTools()=>ToolSets.Value  // ↳ Leitet das Grundwerkzeug aus allen Stufen des Handgriffs ab (BP-023.10).
        .ToDictionary(p=>p.Key,p=>p.Value[^1]);  // ↳ Die Liste steht schnellstes zuerst, ihr letzter Eintrag ist die langsamste Stufe.
    public ContentCard? WorkTool(TaskOrder job)=>WorkTool(job,0);  // ↳ Für die laufende Arbeit zählt der tatsächliche Zustand.
    // Das schnellste abgeholte Werkzeug arbeitet, solange es nicht verschlissen ist (BP-023.10, BP-071.07). Fällt es aus,
    // springt die nächste Stufe ein. Vorgemerkte Einsätze zählen für jede Stufe.
    ContentCard? WorkTool(TaskOrder job,int prior)=>S.Retail==null?null:  // ↳ Ohne Fachmarktbuch gibt es kein gekauftes Werkzeug.
        ToolsFor(job.Tool).FirstOrDefault(tool=>InStore(tool.Id)>0&&(!UpkeepRule||ToolWear(tool.Id)+prior<WearFail));  // ↳ Bei Ausfall aller Stufen bleibt nur die Handarbeit ohne Tempobonus.
    internal double PersonalRate(TaskOrder job,Condition body,int prior=0)=>WorkSpeed(job,body)*(1+(WorkTool(job,prior)?.Implement?.Percent??0)*.01)*SkillRate(job);  // ↳ Vorgemerkte Einsätze für die Gartenroute und die Fertigkeit der Hofleitung im Fach dieses Handgriffs (BP-056.08).
    public double Rate(Agent actor,TaskOrder job)=>actor==Player?PersonalRate(job,S.Body):1;  // ↳ Rate liefert je nach actor==Player entweder PersonalRate(job… oder 1
    internal static double WorkSpeed(TaskOrder job,Condition body)=>job.Tool is  // ↳ WorkSpeed liefert je nach job.Tool is "hoe" or… entweder body.WorkRate oder 1
        "hoe" or "sow" or "weed" or "feed" or "water" or "save_seed" or "cross" or "harvest" or "pick" or "fish_catch" or "fish_clean"?body.WorkRate:1;  // ↳ Ergänzt die Deklaration von WorkSpeed
    public decimal WaterRequired(TaskOrder job)=>job.Tool switch{  // ↳ WaterRequired liefert den passenden Fall für job.Tool
        "water" when job.NeedCap is decimal cap&&F.Find(job.Id) is {} limited=>Math.Min(cap,Irrigation.Missing(limited)),  // ↳ Vorschau und Ausführung nutzen dieselbe aktuelle Bedarfsgrenze.
        "water" when F.Find(job.Id) is {} bed=>job.PourLeft>0?job.PourLeft:S.Water.Required(bed,job.WaterTarget,job.DoseLitres),  // ↳ Für "water" gilt je nach job.PourLeft>0 entweder job.PourLeft oder S.Water.Required…
        "roots" when Fruit(job.Id) is {} tree=>Math.Max(0,4-tree.Moisture),  // ↳ Für "roots" gilt den größeren Wert aus (0,4-tree.Moisture)
        _=>0  // ↳ Für _ gilt 0
    };  // ↳ Ende von WaterRequired
    void Step(Agent a,double dt,double endMinute,Span<double> atStop){  // ↳ Auch nach mehreren Wegstücken bleibt die Endzeit des Teilschritts fest.
        if(a.Next is Cell next){  // ↳ Führt den Zweig aus, wenn a.Next is Cell next
            double t=Map.Cost(a.At,next),used=Math.Min(dt,(1-a.Alpha)*t);  // ↳ Legt t, used vom Typ double an
            a.Alpha+=used/t;double distance=used/t*Map.Distance(a.At,next);  // ↳ Ergänzt a.Alpha um used/t
            a.Metres+=distance;if(a==Player)S.Distance+=distance;  // ↳ Ergänzt a.Metres um distance
            if(a.Alpha<1-1e-8)return;  // ↳ Beendet den Aufruf, falls a.Alpha<1-1e-8
            a.At=next;a.Next=null;a.Alpha=0;  // ↳ Setzt a.At auf next
            Traffic(a,next);  // ↳ Ruft Traffic auf
            if(a.Jobs.FirstOrDefault() is {Tool:"sell"} selling&&selling.Goal==a.At)Revision++;  // ↳ Erhöht Revision um eins, falls a.Jobs.FirstOrDefault() is {Tool:"sell"}…
            dt-=used;  // ↳ Zieht used von dt ab
        }  // ↳ Ende von Bedingung a.Next is Cell next
        if(confirmedFreight?.Actor==a.Id&&(a.Jobs.Count!=1||!ReferenceEquals(a.Jobs[0],freightOrder))&&!CheckFreightStep())return;  // ↳ Nur bei fehlendem oder ausgetauschtem Auftrag vor dem Zugriff auf die Adresse prüfen.
        if(a.Jobs.Count==0){  // ↳ Führt den Zweig aus, wenn a.Jobs.Count==0
            if(a.Id<2)return;  // ↳ Beendet den Aufruf, falls a.Id<2
            // BP-024.06 · Die Pause endet innerhalb des Zeitfensters. Nur die Restzeit gehört zum nächsten Besuch.
            if(a.Rest>dt+1e-8){a.Rest-=dt;return;}  // ↳ Ein noch nicht fälliger Aufbruch bleibt aufgeschoben.
            dt=Math.Max(0,dt-a.Rest);a.Rest=0;  // ↳ Rundungsreste am Ende einer Pause erzeugen keine zusätzliche Wartezeit.
            PlanVisit(a,endMinute-dt*ClockRate);  // ↳ Entscheidet über das Ziel zur tatsächlichen Aufbruchsminute.
            if(a.Jobs.Count==0){a.Rest-=dt;return;}  // ↳ Bei unverändertem Ziel läuft bereits die nächste halbe Sekunde.
        }  // ↳ Ende von Bedingung a.Jobs.Count==0
        var j=a.Jobs[0];  // ↳ Initialisiert j mit a.Jobs[0]
        // Check before starting the walk. Previous harvests, spoilage or a sale
        // may have changed the effective space since this order was placed.
        if(a==Player&&(j.Tool is "harvest" or "pick")&&a.Work==0&&a.Road.Count==0){  // ↳ Führt den Zweig aus, wenn a==Player&&(j.Tool is "harvest" or…
            int units=ReadyLoad(j).units;  // ↳ Initialisiert units mit ReadyLoad(j).units
            if(units>Capacity-Stock||units>LoadLimit){  // ↳ Führt den Zweig aus, wenn units>Capacity-Stock||units>LoadLimit
                a.Jobs.RemoveAt(0);Revision++;  // ↳ Ruft a.Jobs.RemoveAt mit 0 auf
                SecureLoad();  // ↳ Ruft SecureLoad auf
                Say(units>LoadLimit?"Die Ernte passt nicht in den Korb.":  // ↳ Ruft Say auf
                    $"Ernte bleibt stehen   ·   {Count(units,"Platz","Plätze")} nötig, {Capacity-Stock} frei.",true);  // ↳ Nennt die nötigen Lagerplätze in passender Einzahl (BP-105.06).
                return;  // ↳ Beendet den Aufruf
            }  // ↳ Ende von Bedingung units>Capacity-Stock||units>Load…
        }  // ↳ Ende von Bedingung a==Player&&(j.Tool is "harvest"…
        if(S.Water.Well>0&&S.Water.Can<Math.Min(S.Water.LitresPerCan,WaterRequired(j))){  // ↳ Führt den Zweig aus, wenn S.Water.Well>0&&S.Water.Can<Math.Min(S…
            a.Jobs.Insert(0,new("fill",HoseDoor(a,j)??Well.Door,Well.Id));a.Road.Clear();a.Work=0;return;  // ↳ Füllt die Kanne am Brunnen, mit Schlauchwagen am erreichbaren Beet (BP-042.09).
        }  // ↳ Ende von Bedingung S.Water.Well>0&&S.Water.Can<Math…
        // At a busy till the walk ends at the free place of the line.
        bool lining=a==Player&&TillWalk(j);  // ↳ Initialisiert lining mit a==Player&&TillWalk(j)
        Cell goal=lining?TillGoal(j):j.Goal;  // ↳ Initialisiert goal mit je nach lining entweder TillGoal(j) oder j.Goal
        if(lining&&a.Road.Count>0&&a.Road.Last()!=goal)a.Road.Clear();  // ↳ Leert a.Road, falls lining&&a.Road.Count>0&&a.Road.Last()!…
        if(a.At!=goal){  // ↳ Führt den Zweig aus, wenn a.At!=goal
            if(a.Road.Count==0){  // ↳ Führt den Zweig aus, wenn a.Road.Count==0
                var route=Map.Find(a.At,goal);  // ↳ Initialisiert route mit Map.Find(a.At,goal)
                if(route==null){  // ↳ Führt den Zweig aus, wenn route==null
                    if(a.Id<2)Halt(a==Helper,false);else a.Jobs.Clear();  // ↳ Ruft Halt auf, falls a.Id<2
                    Say("Kein Zugang. Auftrag ohne Abbuchung beendet.");return;  // ↳ Ruft Say auf
                }  // ↳ Ende von Bedingung route==null
                a.Road=new(route);  // ↳ Setzt a.Road auf eine neue Instanz mit (route)
            }  // ↳ Ende von Bedingung a.Road.Count==0
            a.Next=a.Road.Dequeue();  // ↳ Setzt a.Next auf a.Road.Dequeue()
            if(dt>1e-8)Step(a,dt,endMinute,atStop);  // ↳ Überträgt nur den noch verfügbaren Teil auf das nächste Wegstück.
            return;  // ↳ Beendet den Aufruf
        }  // ↳ Ende von Bedingung a.At!=goal
        if(goal!=j.Goal)return;
        if(j.Tool=="aisle"){WalkAisle(a,j,dt);return;}  // ↳ Hinter der Tür nur den begehbaren Mittelgang freigeben.
        if(j.Tool is "meet" or "rest")return;  // ↳ Beendet den Aufruf, falls j.Tool is "meet" or "rest"
        if(j.Tool=="visit"){  // ↳ Führt den Zweig aus, wenn j.Tool=="visit"
            atStop[a.Id]=dt;  // ↳ Der Gehweg bis zur Ankunft ist schon verbraucht.
            a.Rest=.5-dt;a.Jobs.Clear();  // ↳ Nach Ankunft läuft die Pause bereits im Rest des höchstens 0,25 Sekunden langen Schritts.
            if(a.At==Residence(a.Id).Door)a.Shopping=null;  // ↳ Setzt a.Shopping auf null, falls a.At==Residence(a.Id).Door
            return;  // ↳ Beendet den Aufruf
        }  // ↳ Ende von Bedingung j.Tool=="visit"
        if(j.Tool is "sell" or "handout"&&S.People[j.Buyer] is var b&&(b.Next!=null||b.Jobs.Count==0||b.At!=b.Jobs[0].Goal))return;  // ↳ Beendet den Aufruf, falls j.Tool is "sell" or "handout"&&S.People…
        if(j.Tool=="collect_goods"&&PendingPurchase?.Slot is {Start:>0} slot&&slot.Day==F.Day){  // ↳ Die bezahlte Fahrt ist reserviert, die Ware bleibt bis zum Zeitfenster an der Ausgabe.
            if(endMinute<=slot.Start)return;  // ↳ Keine Ladezeit und keine Ware aus der Wartezeit gewinnen.
            dt=Math.Min(dt,(endMinute-slot.Start)/ClockRate);  // ↳ Bei einem Schritt über den Termin zählt nur der Anteil danach.
        }  // ↳ Andere Abholungen beginnen unverändert sofort.
        a.Work+=dt*Rate(a,j);  // ↳ Ergänzt a.Work um dt*Rate(a,j)
        if(a.Work+1e-8<Length(j))return;  // ↳ Beendet den Aufruf, falls a.Work+1e-8<Length(j)
        if(j.Tool=="load"&&!SameCargo(a)){  // ↳ Vor der Verladung muss eine veränderte Auswahl am Haus bleiben.
            Halt(a==Helper,false);Say("Ladung geändert. Der Verkauf wurde ohne Zahlung gestoppt.",true);return;  // ↳ Käufer und reservierte Ware gemeinsam freigeben.
        }  // ↳ Ende der Ladungsprüfung.
        bool freight=Shipping(j.Tool);  // ↳ Der Vergleich läuft erst beim fertigen Handgriff und nicht je Bild oder Wegstück.
        if(freight&&!CheckFreightStep())return;  // ↳ Vor Abholung, Entladung, Heimkehr und jeder Übergabe prüfen.
        int previous=S.Lots.Count;  // ↳ Initialisiert previous mit S.Lots.Count
        var result=CostedStep(a,j);a.Jobs.RemoveAt(0);a.Work=0;a.Road.Clear();Revision++;  // ↳ Initialisiert result mit CostedStep(a,j)
        if(freight)RememberFreight();  // ↳ Nach dem Handgriff gilt nur noch der wirkliche Rest, auch bei verweigerter Übergabe.
        if(result.Ok){if(a==Player&&UpkeepRule)WearTool(WorkTool(j));TaskFinished(j);ReviewHonours();}  // ↳ Nur ein erfolgreicher Einsatz der eigenen Figur verbraucht das Werkzeug.
        if(result.Ok)a.Stain(j,F.Find(j.Id)?.Soil.Moisture??S.Water.OpenGround);  // ↳ Ruft a.Stain auf, falls result.Ok
        if(j.Tool=="sell")EndSale(a,j,result.Ok);  // ↳ Eine gescheiterte Übergabe beendet das Gespräch ohne Erlös.
        if(result.Ok&&a==Player)RecordStep(j.Tool=="handout"?"sell":j.Tool,j.K);  // ↳ Eigene Arbeit zählt für Lernpfad und Erfahrung, ein Streifzug mit seinem Ort aus K.
        if(!result.Ok&&(WaterWork(j.Tool)||ShelfJob(j.Tool)))a.Jobs.Clear();  // ↳ Leert a.Jobs, falls !result.Ok&&(WaterWork(j.Tool)||ShelfJob…
        if(Pasture.Job(j.Tool)){  // ↳ Weidetiere: Wolle und Milch gehen wie Eier im Korb zum Lager, jede Arbeit steht im Tagebuch.
            if(j.Tool is "pas_shear" or "pas_milk")AfterHarvest(j,previous,result.Ok);  // ↳ Frische Ware aus dem Stall zuerst ins Haus bringen.
            if(result.Message!="")Say(result.Message,true);  // ↳ Rückmeldung mit Eintrag ins Tagebuch.
            return;  // ↳ Verkauf und Rückgabe betreffen diese Arbeiten nicht.
        }  // ↳ Ende der Weidetiere.
        if(j.Tool=="sell"&&!result.Ok&&a.Dispatch!=null)  // ↳ Ruft a.Jobs.Insert auf, falls j.Tool=="sell"&&!result.Ok&&a.Dispatch!…
            a.Jobs.Insert(0,new("return",Home.Door,Home.Id,j.K,j.Q,j.Units));  // ↳ Ruft a.Jobs.Insert auf
        if(j.Tool is "harvest" or "jar" or "pick" or "hen_collect" or "fish_catch" or "bee_harvest" or "bee_candle" or Outskirts.Tool or Smokery.Tool)AfterHarvest(j,previous,result.Ok);  // ↳ Frische Ernte, Gläser, Eier, Fang, Honig, Kerzen, Räucherfisch und Funde aus dem Umland gehen im Korb zurück zum Lager. Ruft AfterHarvest auf, falls j.Tool is "harvest" or "jar" or "pick"…
        if(result.Message!="")Say(result.Message,AssemblyJob(j.Tool)||SupplyJob(j.Tool)||WaterWork(j.Tool)||Shipping(j.Tool)||j.Tool is "sift" or "blend" or "sell" or "harvest" or "save_seed" or "cross" or "pick" or "plant" or "cook" or "jar"||j.Tool.StartsWith("fish_",StringComparison.Ordinal)||j.Tool.StartsWith("hen_",StringComparison.Ordinal)||Apiary.Job(j.Tool)||j.Tool==Outskirts.Tool);  // ↳ Meldet das Ergebnis; Bauen, Lieferungen, Küche, Stall, Teich, Bienenstand und Umland kommen ins Tagebuch.
    }  // ↳ Ende von Step
    public Result Finish(){  // ↳ Definiert Finish mit Rückgabetyp Result
        if(FarmClosed)return No("Der Hof ist aufgegeben. Lade einen Spielstand oder beginne einen neuen Hof.");  // ↳ Ruft No auf, falls FarmClosed
        if(Busy||Player.Next!=null||Helper.Next!=null)return No("Erst Arbeiten abschließen oder abbrechen.");  // ↳ Meldet die Ablehnung „Erst Arbeiten abschließen oder abbrechen.“, falls Busy||Player.Next!=null||Helper.Next!…
        return CloseDate(false);  // ↳ Liefert CloseDate(false)
    }  // ↳ Ende von Finish
    Result CloseDate(bool midnight){  // ↳ Definiert CloseDate mit Rückgabetyp Result
        if(!DealIntact)return No("Liefervertrag hat sich geändert. Bitte den letzten gültigen Hof laden.");  // ↳ Vor Lohn, Kühlung, Ware und Zahlung sämtliche Folgebuchungen anhalten.
        if(midnight)CheckFreightStep();  // ↳ Vor Kühlung, Vertragsabholung und Verfall die gültige Ladung sicherstellen und den Tag in jedem Fall abschließen.
        GuardLastShoots();  // ↳ Vertrag und Arbeit auf der letzten Pflanze vor Abschluss der Schichten prüfen.
        StaffNight();  // ↳ Ruft StaffNight auf
        int season=F.Season;  // ↳ Initialisiert season mit F.Season
        string weather=F.Weather;  // ↳ Wetter des endenden Tages für Weide und Tränke, Game.Finish stellt schon den nächsten Tag ein.
        CarterAtDusk();  // ↳ Eine noch offene Fuhre kommt vor der Wertung des Tages zurück, ihr Erlös zählt in dessen Bücher (BP-012.07).
        // Whatever the day has earned is entered under its own date before the books turn.
        ReviewHonours();  // ↳ Ruft ReviewHonours auf
        var annals=Annals;  // ↳ Initialisiert annals mit Annals
        bool boosted=CoolAtDusk();  // ↳ Die Kühlung hat Vorrang, nur der alte Ladungsrest kann die Reichweite erhöhen.
        decimal? eveningPrice=midnight&&confirmedSale.Sale is {Request:0,Agreed:0} sale?BasePrice(sale):null;  // ↳ Die Vertragsabholung erhöht das Marktangebot erst nach der bereits erteilten Zusage.
        DealsAtDusk();  // ↳ Ruft DealsAtDusk auf
        var wasteAtHome=GatherWaste();  // ↳ Bereits abgeholte Ware ausschließen, auslaufende Transportreservierungen aber noch beachten.
        WiltBouquet();
        if(midnight){FreightMidnight();PrepareMidnight(eveningPrice);}  // ↳ Prüft Ladungen und Fristen nach der Abholung mit der Preisgrundlage vom Abend.
        decimal irrigation=0;  // ↳ Initialisiert irrigation mit 0
        if(Pump is {} pump)  // ↳ Wasser erst nach der Abrechnung der verfügbaren Energie verteilen.
            irrigation=WaterAtDusk(pump,boosted);  // ↳ Die einmalige Freigabe gilt für alle erreichten Beete dieses Abends.
        PoolNight();  // ↳ Ruft PoolNight auf
        foreach(var tree in S.Trees)tree.RememberLoad();  // ↳ Nur die ausklingende Nacht zählt für die bisher tragenden Obstzweige.
        FruitNight();  // ↳ Ruft FruitNight auf
        UpdateGarden();  // ↳ Ruft UpdateGarden auf
        string cover=CoverNight();  // ↳ Initialisiert cover mit CoverNight()
        VegetationNight();  // ↳ Ruft VegetationNight auf.
        SettleBees();  // ↳ Schließt nach der Bestäubung die Nistplatzsuche vor dem neuen Bewuchs ab.
        if(Diary.Nature is {Greens:not null} nature){  // ↳ Ein angebrochener Küchenweg verlängert die Haltbarkeit nicht.
            nature.Greens=null;  // ↳ Keine Übernahme ins nächste Datum.
            F.Log.Events.Add("Die Portion Löwenzahnblätter ist am Tagesende verwelkt.");  // ↳ Den Verlust einmal im Tagesbericht vermerken.
        }  // ↳ Ende des Frischefensters.
        HiveNight();  // ↳ Danach tragen die Honigbienen die Tracht des Tages ein und zehren über Nacht (BP-052.01).
        var seeds=LandscapeNight();  // ↳ Eingetragene Wildsamen nur für diese Wachstumsnacht weiterreichen.
        SettleFilm();  // ↳ Den Film vor dem Wechsel der morgendlichen Schneedecke einmal bis Mitternacht fortschreiben.
        SettleSnow();  // ↳ Ruft SettleSnow auf
        string bank=CloseCredit();  // ↳ Initialisiert bank mit CloseCredit()
        MemoryNight();  // ↳ Nach allen Geschäften des Tages schwache Erinnerungen vergessen und Abwendungen melden (BP-083.05).
        var previousRequest=F.World.Open;  // ↳ Merkt sich, welche Anfrage vor dem Tageswechsel bereits offen war.
        var report=Game.Finish(false,ActiveBatches(),seeds);  // ↳ Schließt den Tag ab und lässt den Dorfhandel neue Anfragen auswählen.
        if(Diary.Bank is {} stock)foreach(var line in stock.Lines)line.Storage+=(28/F.Options.Length)*(long)line.Seeds;  // ↳ Nur gelagerte Portionen altern, exakt ein Jahr nach vier Spieljahreszeiten.
        SettleNight(report.Day);  // ↳ Wertet den abgerechneten Tag für das Wohnviertel aus, bevor ältere Haushaltsbelege verfallen.
        if(F.World.Open!=previousRequest)issuedRequest=CurrentTerms();  // ↳ Bindet nur eine neu ausgestellte Anfrage und behält laufende Zusagen unverändert.
        if(midnight)F.Minutes=0;  // ↳ Setzt F.Minutes auf 0, falls midnight
        FlockNight(report,weather);  // ↳ Hühner mit dem Wetter des endenden Tages, Regen und Schnee machen den Auslauf nass (BP-051.03).
        PastureNight(report,season,weather);  // ↳ Weidetiere fressen, trinken, misten und geben Wolle oder Milch (BP-052.02).
        F.Orders.Clear();  // ↳ Leert F.Orders
        int waste=FinishKitchen(report);  // ↳ Initialisiert waste mit FinishKitchen(report)
        foreach(var lot in S.Lots.Where(x=>x.Until<F.Day).ToArray()){  // ↳ Verarbeitet jedes lot aus S.Lots.Where(x=>x.Until<F.Day).ToArray()
            int n=Math.Min(F.Bag[lot.K][lot.Q],lot.N);  // ↳ Initialisiert n mit den kleineren Wert aus (F.Bag[lot.K][lot.Q],lot.N)
            F.Bag[lot.K][lot.Q]-=n;F.House[lot.K][lot.Q]-=lot.N-n;waste+=lot.N;  // ↳ Zieht n von F.Bag[lot.K][lot.Q] ab
            Receipt("Verlust",lot.Store,0,0,0,[(lot,lot.N)]);  // ↳ Ruft Receipt auf
            S.Lots.Remove(lot);  // ↳ Entfernt lot aus S.Lots
        }  // ↳ Ende von Schleife über S.Lots.Where(x=>x.Until<F…
        S.Spoiled+=waste;  // ↳ Ergänzt S.Spoiled um waste
        CloseBooks(report);  // ↳ Ruft CloseBooks mit report auf
        Ripen(wasteAtHome,season);  // ↳ Ruft Ripen auf
        NewMorning();  // ↳ Ruft NewMorning auf
        NewcomersMorning();  // ↳ Meldet am ersten Morgen einer Jahreszeit neue und zurückkehrende Bewerbungen (BP-025.18).
        OutfieldMorning();  // ↳ Am ersten Morgen einer Jahreszeit zahlen Pächter von Schafweide und Acker (BP-012.05).
        FundHouseholds(report);  // ↳ Ruft FundHouseholds mit report auf
        CloseHall();  // ↳ Ruft CloseHall auf
        RestockRetail();  // ↳ Ruft RestockRetail auf
        S.Trips=0;  // ↳ Setzt S.Trips auf 0
        if(!HelperPresent)Helper.At=Home.Door;  // ↳ Setzt Helper.At auf Home.Door, falls !HelperPresent
        int skipped=midnight?RecheckJobs():0;  // ↳ Initialisiert skipped mit je nach midnight entweder RecheckJobs() oder 0
        NewDayInMind();  // ↳ Ruft NewDayInMind auf
        ChronicleNight(annals,report);  // ↳ Ruft ChronicleNight auf
        NoteForecast();  // ↳ Ruft NoteForecast auf
        Revision++;  // ↳ Erhöht Revision um eins
        string extra=(waste>0?$"   ·   {waste} verdorben":"")+(irrigation>0?$"   ·   {Measures.Show(irrigation,Unit.Litre)} automatisch":"");  // ↳ Initialisiert extra mit (waste>0?$" · {waste} verdorben":"")+…
        if(F.World.Open is {} o&&o.Until==F.Day+2)extra+=$"   ·   Neue Anfrage im Hofbuch ({Euro.Show(o.Reward,true)})";  // ↳ Ergänzt extra um $" · Neue Anfrage im Hofbuch…, falls F.World.Open is {} o&&o.Until==F.Day+2
        if(DueRoutes>0)extra+=$"   ·   Lieferpläne fällig: {DueRoutes}";  // ↳ Ergänzt extra um $" · Lieferpläne fällig:…, falls DueRoutes>0
        if(cover!="")extra+="   ·   "+cover;  // ↳ Ergänzt extra um " · "+cover, falls cover!=""
        if(bank!="")extra+="   ·   "+bank;  // ↳ Ergänzt extra um " · "+bank, falls bank!=""
        else if(CreditWarning() is {} alert)extra+="   ·   "+alert;  // ↳ Sonst gilt die Bedingung CreditWarning() is {} alert
        if(skipped>0)extra+=$"   ·   {Count(skipped,"Auftrag","Aufträge")} überholt";  // ↳ Ergänzt den Tagesbericht um überholte Aufträge in passender Einzahl (BP-105.06).
        if(F.Weather=="rain")extra+="   ·   Regen bewässert das Freiland";  // ↳ Ergänzt extra um " · Regen bewässert das…, falls F.Weather=="rain"
        return Yes($"Tag {report.Day}   ·   {report.Log.Grown} gewachsen   ·   {Euro.Show(report.Profit,true)}"+extra);  // ↳ Ruft Yes auf
    }  // ↳ Ende von CloseDate
}  // ↳ Ende von Valley
