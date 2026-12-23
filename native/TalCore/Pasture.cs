using System.Globalization;  // ↳ Tiernummern im Auftrag ohne Ländereinstellung lesen und schreiben.
using System.Text.Json.Serialization;  // ↳ Optionale Felder bleiben in Spielständen ohne Weidetiere unsichtbar.
using Bloom;  // ↳ Katalog, Waren und Ergebnisse stammen aus dem gemeinsamen Kern.
using static Bloom.Result;  // ↳ Zusagen und Ablehnungen wie bei allen übrigen Hofarbeiten.
namespace Tal;  // ↳ Gehört zum Spielkern des Tals.

// Weidetiere am eigenen Hof (BP-052.02, Heuvorrat BP-052.04, Wolle, Garn, Milch und Frischkäse aus BP-054.01,
// Mist als Dünger BP-048.02). Ein Offenstall hält bis zu vier Schafe oder Ziegen. Die Tiere fressen zuerst das Gras
// der eigenen Wiese bis sechs Meter um den Stall, danach Heu vom Heuboden. Regen und Gießkanne füllen die Tränke.
// Mist fällt im Stall und auf der Weide an. Ausgemistet reift er auf dem Misthaufen und wird zu Kompost für die Beete.
// Alle Werte sind ganze Zahlen ohne Zufallszug. Höfe ohne Offenstall bleiben dadurch bytegleich.

// Gemeinsames Tierprofil der Weidetiere. Futter und Mist in Gramm, Wasser in Litern, Erzeugnis je Tag in Gramm Wolle
// oder Millilitern Milch. Winter ist der Anteil der Milch in Prozent im Winter. Ruhe, Härte und Nässe in Punkten wirken
// wie im Hühnerstall auf das Wohlbefinden. Rassen aus rasse.json tragen ihren Schlüssel in Breed (BP-051.03).
// Die Hühner behalten ihr eigenes Profil im Hühnerstall (HenProfile).
public sealed record AnimalProfile(string Key,string Name,string Female,decimal Price,int Feed,int Water,int Dung,string Product,int Daily,string Card,  // ↳ Key ist der Schlüssel der Art im Spielstand, Card die Katalogkarte.
    int Winter=100,int Calm=0,int Hardy=0,int Wet=0,string? Breed=null);  // ↳ Hausschaf und Hausziege ohne Rasse und ohne Wesenswerte.

public sealed class Grazer  // ↳ Ein Weidetier im Offenstall.
{  // ↳ Beginn von Grazer
    public int Id;  // ↳ Laufende Nummer des Hofs, eindeutig wie Bauten und Chargen.
    public string Kind="";  // ↳ schaf oder ziege, Schlüssel des Tierprofils.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string? Breed;  // ↳ Rasse nach rasse.json, etwa „wald“. Hausschaf und Hausziege bleiben ohne Eintrag (BP-051.03).
    public int Since;  // ↳ Tag des Einzugs.
    public int Health=100;  // ↳ Gesundheit in Prozent. Bei 0 stirbt das Tier.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Wool;  // ↳ Vlies auf dem Schaf in Gramm, bei Ziegen immer 0.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Udder;  // ↳ Milch im Euter der Ziege in Millilitern, bei Schafen immer 0.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Hungry;  // ↳ Nächte in Folge mit zu wenig Futter.
    [JsonIgnore] public AnimalProfile Profile=>Pasture.Profile(Kind,Breed);  // ↳ Tierprofil der Art oder der Rasse.
    [JsonIgnore] public string Name=>Pasture.Names[Id%Pasture.Names.Length];  // ↳ Rufname aus der festen Namensliste, über Speichern und Laden gleich.
    [JsonIgnore] public string Title=>$"{Profile.Female} {Name}";  // ↳ Anzeige wie „Mutterschaf Flocke“.
}  // ↳ Ende von Grazer

public sealed class Herd  // ↳ Die Tiere eines Offenstalls mit Tränke, Einstreu und gemeinsamem Wohlbefinden.
{  // ↳ Beginn von Herd
    public int Id;  // ↳ Nummer des Offenstalls.
    public List<Grazer> Animals=[];  // ↳ Höchstens vier Tiere.
    public int Trough;  // ↳ Wasser in der Tränke in Litern.
    public int Dung;  // ↳ Mist in der Einstreu des Stalls in Gramm.
    public int Joy=70;  // ↳ Wohlbefinden der Gruppe in Prozent.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public bool Cared;  // ↳ Heute schon gepflegt.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Grazed;  // ↳ Weidegras der letzten Nacht in Gramm.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Fed;  // ↳ Heu der letzten Nacht in Gramm.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Short;  // ↳ Fehlendes Futter der letzten Nacht in Gramm.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Thirst;  // ↳ Fehlendes Wasser der letzten Nacht in Litern.
    [JsonIgnore] public int Need=>Animals.Sum(a=>a.Profile.Feed);  // ↳ Tagesbedarf an Futter in Gramm.
    [JsonIgnore] public int Missing=>Pasture.TroughLitres-Trough;  // ↳ Freier Platz in der Tränke in Litern.
    [JsonIgnore] public int Drink{get{int n=0;foreach(var a in Animals)n+=a.Profile.Water;return n;}}  // ↳ Wasserbedarf der nächsten Nacht ohne Weidegras in Litern. Eine Schleife, weil die Statuszeile ihn in jedem Bild liest.
    [JsonIgnore] public bool Dirty=>Animals.Count>0&&Dung>Pasture.DirtyGrams*Animals.Count;  // ↳ Verschmutzte Einstreu drückt das Wohlbefinden.
    [JsonIgnore] public int Grade=>Joy>=75?2:Joy>=45?1:0;  // ↳ Güte von Wolle und Milch nach dem Wohlbefinden.
    // Wesen der Gruppe wie im Hühnerstall: die unruhigste, empfindlichste und nässeanfälligste Rasse zählt (BP-051.03).
    [JsonIgnore] public (int Calm,int Hardy,int Wet) Temper{get{  // ↳ Eine Schleife ohne Zwischenlisten.
        if(Animals.Count==0)return (0,0,0);  // ↳ Ein leerer Stall hat kein Wesen.
        int calm=10,hardy=10,wet=0;  // ↳ Beginnt an den Grenzen der Katalogwerte.
        foreach(var a in Animals){var p=a.Profile;calm=Math.Min(calm,p.Calm);hardy=Math.Min(hardy,p.Hardy);wet=Math.Max(wet,p.Wet);}  // ↳ Jedes Tier zählt.
        return (calm,hardy,wet);}}  // ↳ Liefert die drei Werte.
    [JsonIgnore] public int Cap=>Cared?100:Flock.PlainCap+Temper.Calm;  // ↳ Obergrenze des Wohlbefindens heute: mit Pflege 100, sonst 80 plus Ruhe.
}  // ↳ Ende von Herd

public sealed record HayLot(int Grams,int Day,string Origin);  // ↳ Eine Heupartie auf dem Heuboden mit Einlagerungstag und Herkunft (Kauf oder Mahd).
public sealed record ManureLot(int Grams,int Day);  // ↳ Mist auf dem Misthaufen mit dem Tag des Ausmistens.

public sealed class Pasture  // ↳ Alle Offenställe des Hofs mit gemeinsamem Heuboden und Misthaufen.
{  // ↳ Beginn von Pasture
    public const string Kind="weidestall";  // ↳ Bauart des Offenstalls, gleich der Katalogkarte bau.weidestall.
    public const string HayKey="mittel.heu";  // ↳ Katalogkarte des Heus, zugleich Schlüssel des Heuvorrats in der Betriebsrechnung.
    public const int Places=4,TroughLitres=24,RainLitres=8;  // ↳ Plätze je Stall, Fassung der Tränke und Regenwasser je Regentag.
    public const int BaleGrams=15000,LoftGrams=120000,HayKeep=42,MaxBales=4;  // ↳ Ein Ballen wiegt 15 kg, ein Heuboden fasst 120 kg, Heu hält 42 Tage, höchstens vier Ballen je Kauf.
    public const int HayLots=256;  // ↳ Höchstens so viele Heupartien liegen im Spielstand, auch wenn jeden Tag gemäht wird (BP-052.05).
    public const decimal BalePrice=6.90m,CheeseCost=.40m,YogurtCost=.30m;  // ↳ Preis eines Heuballens, Lab mit Salz je Frischkäse sowie Kultur und Glas je Joghurt.
    public const int GrassGrams=4,GrassFloor=40,Radius=6;  // ↳ Ein Graspunkt sind 4 g Futter (Trockenmasse wie Heu), unter 40 Punkten bleibt die Grasnarbe stehen, Weide bis 6 m um den Stall.
    public const int HumusGrams=250,DirtyGrams=4000,MuckMin=500,HeapLimit=400_000;  // ↳ Weidemist je Humuspunkt, Grenze für verschmutzte Einstreu je Tier, kleinste Mistmenge, größter Misthaufen.
    public const int RipeNights=10,CompostGrams=4000,CompostLimit=100_000_000,MaxCompost=10;  // ↳ Reifezeit, Mist je Kompostgabe, Grenze des Kompostlagers wie beim Komposter, höchstens zehn Gaben je Gang.
    public const int FleeceMax=3000,ShearMin=1000,WoolPortion=500,YarnPerWool=4,MaxSpin=2;  // ↳ Vlies in Gramm, Schur ab 1 kg, 500 g je Portion, vier Stränge je Portion, höchstens zwei Portionen je Gang.
    public const int MilkUnit=1000,MilkPerCheese=2,MaxCheese=4;  // ↳ Ein Liter je Flasche, zwei Liter je Frischkäse, höchstens vier Käse je Gang.
    public const int JarsPerLitre=2,MaxYogurt=2;  // ↳ Ein Liter Milch ergibt zwei Gläser Joghurt mit je 500 g, höchstens zwei Liter je Gang.
    public int Since;  // ↳ Tag des ersten Offenstalls.
    public int Bought,Lost,Given;  // ↳ Gekaufte, gestorbene und abgegebene Tiere.
    public long HayIn,HayFed,HayWaste;  // ↳ Eingelagertes, verfüttertes und als verdorben aussortiertes Heu in Gramm.
    public long DungMade,DungField,DungMucked;  // ↳ Angefallener Mist, davon auf der Weide geblieben und ausgemistet, in Gramm.
    public long HeapIn,HeapOut;  // ↳ Auf den Misthaufen gebracht und als Kompost entnommen, in Gramm.
    public long Grazed;  // ↳ Insgesamt abgeweidetes Gras in Gramm.
    public int Compost;  // ↳ Kompostgaben aus dem Misthaufen.
    public long Wool,Milk,Spun,Curdled,Yarn,Cheese;  // ↳ Geschorene Portionen, gemolkene Liter, versponnene Portionen, verkäste Liter, Stränge und Käse.
    public long Cultured,Yogurt;  // ↳ Zu Joghurt angesetzte Liter und abgefüllte Gläser, in älteren Spielständen null.
    public List<Herd> Herds=[];  // ↳ Eine Tiergruppe je Offenstall in Bauordnung.
    public List<HayLot> Hay=[];  // ↳ Heupartien vom ältesten zum jüngsten Einlagerungstag.
    public List<ManureLot> Heap=[];  // ↳ Mist auf dem Misthaufen vom ältesten zum jüngsten Tag.

    public static readonly AnimalProfile[] Profiles=[  // ↳ Schaf für Wolle, Ziege für Milch.
        new("schaf","Hausschaf","Mutterschaf",95m,2000,4,1500,"wolle",60,"tier.schaf"),  // ↳ 2 kg Futter, 4 l Wasser, 1,5 kg Mist und 60 g Wolle am Tag.
        new("ziege","Hausziege","Milchziege",120m,2200,5,1200,"milch",2000,"tier.ziege",Winter:50)];  // ↳ 2,2 kg Futter, 5 l Wasser, 1,2 kg Mist und bis 2 l Milch am Tag, im Winter die Hälfte.
    public static AnimalProfile Profile(string key)=>Array.Find(Profiles,p=>p.Key==key)??throw new InvalidDataException("Unbekanntes Weidetier.");  // ↳ Nur bekannte Arten.
    public static bool Breed(string key)=>Array.Exists(Profiles,p=>p.Key==key);  // ↳ Prüft einen Artschlüssel ohne Ausnahme.
    static AnimalProfile[]? offers;  // ↳ Wird beim ersten Zugriff aus dem Katalog gebildet.
    // Kaufbare Weidetiere je Art: erst die Hofform, dann ihre Rassen aus rasse.json in Katalogfolge, also Hausschaf mit den
    // Schafrassen vor Hausziege mit den Ziegenrassen (BP-051.03). Eine Rasse übernimmt das Erzeugnis ihrer Art und trägt
    // eigene Preise, Mengen, Wintermilch und Wesenswerte.
    public static AnimalProfile[] Offers=>offers??=[..Profiles.SelectMany(kind=>Valley.Library.Breeds.Values.Where(b=>b.Species==kind.Key).Select(b=>  // ↳ Nur Rassen mit Verweis auf die Karte dieser Art.
        new AnimalProfile(b.Species,b.Name,b.Spec.Short,b.Spec.Price,b.Spec.Ration,b.Spec.Water,b.Spec.Dung,kind.Product,b.Spec.Daily,b.Card,  // ↳ Art, Namen, Preis und Mengen der Rasse.
            b.Spec.Winter,b.Spec.Calm,b.Spec.Hardy,b.Spec.Wet,b.Key)).Prepend(kind))];  // ↳ Wintermilch, Wesen und Rassenschlüssel, die Hofform steht vorn.
    // Profil eines Tiers im Stall: ohne Rasse das der Art, sonst das der Rasse derselben Art.
    public static AnimalProfile Profile(string kind,string? breed){  // ↳ Wirft bei unbekannten Schlüsseln wie Profile(kind).
        if(breed==null)return Profile(kind);  // ↳ Hausschaf und Hausziege wie bisher.
        foreach(var p in Offers)if(p.Breed==breed&&p.Key==kind)return p;  // ↳ Eine Schleife ohne Zwischenobjekte, die Statuszeile liest den Bedarf in jedem Bild.
        throw new InvalidDataException("Unbekanntes Weidetier.");  // ↳ Rasse und Art müssen zusammenpassen.
    }  // ↳ Ende von Profile
    // Kaufschlüssel am Offenstall: „schaf“ und „ziege“ für die Art, sonst der Schlüssel einer Rasse wie „wald“.
    public static AnimalProfile? Offer(string key){  // ↳ Liefert null für unbekannte Schlüssel.
        foreach(var p in Offers)if(p.Breed==null?p.Key==key:p.Breed==key)return p;  // ↳ Rassenschlüssel unterscheiden sich von Artschlüsseln, die Folge der Liste spielt keine Rolle.
        return null;  // ↳ Weder Art noch Rasse.
    }  // ↳ Ende von Offer
    public static readonly string[] Names=["Flocke","Wolke","Lotte","Bella","Hanni","Resi","Paula","Mona","Frieda","Liesel","Nelli","Wilma"];  // ↳ Rufnamen nach Tiernummer.
    public static readonly string[] Goods=["wolle","garn","milch","kaese","joghurt"];  // ↳ Waren der Weidetiere, Schlüssel wie die Karten ware.wolle bis ware.joghurt.
    public static bool IsGood(string key)=>key is "wolle" or "garn" or "milch" or "kaese" or "joghurt";  // ↳ Diese Waren entstehen nur bei den Weidetieren.
    public static bool Job(string tool)=>tool.StartsWith("pas_",StringComparison.Ordinal);  // ↳ Alle Arbeiten der Weidetiere tragen dieses Kürzel.
    public static bool AtHome(string tool)=>tool is "pas_spin" or "pas_cheese" or "pas_yogurt";  // ↳ Spinnen, Käsen und Joghurt ansetzen geschehen im Landhaus.
    public static bool Durable(string key)=>key is "wolle" or "garn";  // ↳ Wolle und Garn verderben nicht und gewinnen in der Kühlzelle keine Tage.
    public static readonly string[] Tools=["pas_buy","pas_hay","pas_water","pas_care","pas_muck","pas_shear","pas_milk","pas_sort","pas_compost","pas_give","pas_spin","pas_cheese","pas_yogurt"];  // ↳ Alle Arbeiten in der Reihenfolge des Fensters.
    public static string? Uses(string tool)=>tool switch{"pas_spin"=>"wolle","pas_cheese" or "pas_yogurt"=>"milch",_=>null};  // ↳ Zutat einer Verarbeitung, für die Sperre im Handel.
    public static string Weight(long grams)=>Measures.Weight(grams);  // ↳ Ruhig abgerundet wie im Bienenstand, etwa 420 g Vlies und 37,8 kg Heu statt drei Nachkommastellen (BP-105.06).

    internal static void AddGoods(Catalog c){  // ↳ Trägt Wolle, Garn, Milch, Frischkäse und Joghurt in den Katalog des Tals ein.
        // Wochennachfrage ohne Zufallszug: Wetter und Würfe bestehender Höfe bleiben gleich. Ohne Vorrat entstehen keine Anfragen.
        c.Buyers["cafe"].Wants=[..c.Buyers["cafe"].Wants,"milch","joghurt"];  // ↳ Das Café nimmt frische Ziegenmilch und Joghurt fürs Frühstück.
        c.Buyers["inn"].Wants=[..c.Buyers["inn"].Wants,"kaese"];  // ↳ Das Gasthaus nimmt Frischkäse für die Brotzeit.
        c.Buyers["market"].Wants=[..c.Buyers["market"].Wants,"wolle","garn","kaese","joghurt"];  // ↳ Der Wochenmarkt nimmt Wolle, Garn, Käse und Joghurt.
        c.Goods.Add("wolle",new Good{Name="Schurwolle",Latin="Lana ovis",Family="Weidetiere",Base=9.50m,Yield=24,Season=[2,3],  // ↳ Eine Portion mit 500 g gewaschenem Vlies, gefragt in Herbst und Winter.
            WeeklyDemand=true,Note="Portion mit 500 g Vlies aus der Schur. Lange haltbar."});  // ↳ Hinweis für Katalog und Lager.
        c.Goods.Add("garn",new Good{Name="Wollgarn",Latin="Filum laneum",Family="Weidetiere",Base=6.80m,Yield=8,Season=[2,3],  // ↳ Ein Strang mit 100 g, gefragt in Herbst und Winter.
            WeeklyDemand=true,Note="Strang mit 100 g, im Landhaus aus eigener Wolle gesponnen."});  // ↳ Hinweis für Katalog und Lager.
        c.Goods.Add("milch",new Good{Name="Ziegenmilch",Latin="Lac caprinum",Family="Weidetiere",Base=3.20m,Yield=16,Season=[0,1],  // ↳ Ein Liter, gefragt in Frühling und Sommer.
            WeeklyDemand=true,Note="Ein Liter frisch gemolken. Drei Tage haltbar, in der Kühlzelle länger."});  // ↳ Hinweis für Katalog und Lager.
        c.Goods.Add("kaese",new Good{Name="Ziegenfrischkäse",Latin="Caseus caprinus",Family="Weidetiere",Base=11.90m,Yield=MaxCheese,Season=[0,1],  // ↳ 250 g aus zwei Litern Milch.
            WeeklyDemand=true,Note="250 g aus zwei Litern Ziegenmilch. Acht Tage haltbar."});  // ↳ Hinweis für Katalog und Lager.
        c.Goods.Add("joghurt",new Good{Name="Ziegenjoghurt",Latin="Iogurtum caprinum",Family="Weidetiere",Base=3.40m,Yield=MaxYogurt*JarsPerLitre*2,Season=[0,1],  // ↳ Ein Glas mit 500 g, gefragt in Frühling und Sommer.
            WeeklyDemand=true,Note="Glas mit 500 g aus einem halben Liter Ziegenmilch. Fünf Tage haltbar, in der Kühlzelle länger."});  // ↳ Hinweis für Katalog und Lager.
    }  // ↳ Ende von AddGoods

    public static bool Spoiled(HayLot h,int day)=>day-h.Day>HayKeep;  // ↳ Nach 42 Tagen auf dem Boden ist Heu verdorben.
    public int Stored=>Hay.Sum(h=>h.Grams);  // ↳ Alles Heu auf dem Boden in Gramm.
    public int Purchased=>Hay.Where(h=>h.Origin=="Kauf").Sum(h=>h.Grams);  // ↳ Gekauftes Heu auf dem Boden in Gramm. Nur dieses hat in der Betriebsrechnung einen Buchwert, die eigene Mahd kostet nichts.
    public int Usable(int day)=>Hay.Where(h=>!Spoiled(h,day)).Sum(h=>h.Grams);  // ↳ Fütterbares Heu ohne verdorbene Partien.
    public int Waste(int day)=>Stored-Usable(day);  // ↳ Verdorbenes Heu, das nur noch auf den Misthaufen darf.
    public int Loft=>LoftGrams*Herds.Count;  // ↳ Jeder Offenstall bringt einen eigenen Heuboden mit.
    public int HeapGrams=>Heap.Sum(m=>m.Grams);  // ↳ Mist auf dem Haufen in Gramm.
    public int Ripe(int day)=>Heap.Where(m=>day-m.Day>=RipeNights).Sum(m=>m.Grams);  // ↳ Mist nach zehn Nächten ist reif für den Kompost.
    public int Need=>Herds.Sum(h=>h.Need);  // ↳ Gemeinsamer Tagesbedarf aller Tiere in Gramm.
    public int Animals=>Herds.Sum(h=>h.Animals.Count);  // ↳ Alle Weidetiere des Hofs.
    // Heuvorrat in ganzen Tagen bei voller Heufütterung (BP-052.04). Ohne Tiere -1.
    public static int Days(int usable,int need)=>need<=0?-1:usable/need;  // ↳ 10 kg Vorrat, 2 kg verdorben und 4 kg Tagesbedarf ergeben genau zwei Tage.
    public int HayDays(int day)=>Days(Usable(day),Need);  // ↳ Heuvorrat des Hofs in Tagen.

    // Verteilt knappes Heu nach Bedarf auf die Tiergruppen (BP-052.04). Reicht der Vorrat, bekommt jede Gruppe ihren Bedarf.
    // Sonst erhält jede Gruppe den abgerundeten Anteil, der Rest geht in Bauordnung an die nächste Gruppe mit offenem Bedarf.
    public static int[] Share(int usable,IReadOnlyList<int> needs){  // ↳ Reine Rechnung ohne Spielstand, auch für Proben.
        var shares=new int[needs.Count];  // ↳ Zuteilung je Gruppe in Gramm.
        long total=needs.Sum(n=>(long)Math.Max(0,n));  // ↳ Gemeinsamer Heubedarf.
        if(total==0||usable<=0)return shares;  // ↳ Ohne Bedarf oder Vorrat bleibt alles bei null.
        if(usable>=total){for(int i=0;i<needs.Count;i++)shares[i]=Math.Max(0,needs[i]);return shares;}  // ↳ Genug Heu für alle.
        long given=0;  // ↳ Bereits verteilte Gramm.
        for(int i=0;i<needs.Count;i++){shares[i]=(int)(usable*(long)Math.Max(0,needs[i])/total);given+=shares[i];}  // ↳ Anteil nach Bedarf, abgerundet.
        for(int i=0;given<usable&&i<needs.Count;i++){  // ↳ Den Rundungsrest gramweise in Bauordnung verteilen.
            int add=(int)Math.Min(usable-given,Math.Max(0,needs[i])-shares[i]);  // ↳ Nie mehr als der eigene Bedarf.
            shares[i]+=add;given+=add;  // ↳ Rest zuteilen.
        }  // ↳ Ende der Restverteilung.
        return shares;  // ↳ Zuteilung je Gruppe.
    }  // ↳ Ende von Share
}  // ↳ Ende von Pasture

// Vorschau einer Arbeit bei den Weidetieren mit Kosten, Stückzahl, Güte und bewegter Menge (Gramm oder Liter).
public sealed record HerdQuote(TaskOrder Order,decimal Cost,int Units,int Grade,int Amount,string Problem)  // ↳ Dieselbe Rechnung gilt bei Planung und Ankunft.
{  // ↳ Beginn von HerdQuote
    public bool Ok=>Problem=="";  // ↳ Ohne Hinderungsgrund kann die Arbeit vorgemerkt werden.
}  // ↳ Ende von HerdQuote

// Zustand eines Offenstalls für Fenster und Handgriffe.
public sealed record FoldView(Herd Herd,int Grass,int Cells,int Usable,int Waste,int Stored,int Loft,int HayDays,int Heap,int Ripe);  // ↳ Weidegras in Gramm über der Grasnarbe, Weidefläche in m², Heu und Mist in Gramm.

public sealed partial class Valley  // ↳ Weidetiere als Teil des Tals.
{  // ↳ Beginn von Valley
    public Herd? HerdAt(int id)=>S.Pasture?.Herds.Find(h=>h.Id==id);  // ↳ Die Tiergruppe eines Offenstalls.
    // Liter, die den Tränken der Offenställe für die nächste Nacht fehlen. Die Tränke füllt nur die Hofperson aus Kanne und
    // Brunnen. Damit Gießschichten des Personals und Feuchteregeln den Brunnen nicht vorher leeren, gießen sie Beete
    // nur so weit, dass dieses Wasser zusätzlich zur Rücklage des Pflegeplans bleibt (BP-052.02). Morgenrunde, Pflegeweg
    // der Tagesplanung und Flächengießen lassen es ebenso. Eine einzelne Gabe der Hofperson bleibt frei, der Brunnen
    // füllt sich jede Nacht neu.
    public int TroughNeed=>S.Pasture?.Herds.Sum(Lacking)??0;  // ↳ Leere Ställe brauchen kein Wasser, ohne Offenstall null.
    // Wasser, das ein Stall heute Nacht höchstens trinkt: ohne Weidegras und wie im Nachtlauf an sonnigen Sommertagen
    // einen Liter mehr je Tier. Wetter und Jahreszeit des laufenden Tages gelten für die kommende Nacht.
    public int NightDrink(Herd h)=>h.Drink+(F.Season==1&&F.Weather=="sun"?h.Animals.Count:0);  // ↳ Höchstbedarf der Nacht in Litern.
    int NightRain=>F.Weather=="rain"?Pasture.RainLitres:0;  // ↳ Regen am laufenden Tag füllt jede Tränke nachts vor dem Trinken.
    public int Lacking(Herd h)=>Math.Max(0,NightDrink(h)-Math.Min(Pasture.TroughLitres,h.Trough+NightRain));  // ↳ Liter, die der Tränke für die Nacht fehlen. Ein leerer Stall braucht nichts.
    public const string TroughFirst="Wasser bleibt für die Tränke";  // ↳ Grund in Aufgabenliste, Hofübersicht und Gießroute, wenn nur die Tränke das Gießen anhält.
    // Grund gegen eine Gabe des Personals oder einer Regel aus Kanne und Brunnen, sonst null: zuerst die gemerkte
    // Rücklage, dann das Wasser, das den besetzten Tränken noch fehlt.
    internal string? WaterHeld(decimal litres,decimal keep,string reserve){  // ↳ reserve nennt die Rücklage im Wortlaut der aufrufenden Stelle.
        decimal left=S.Water.Can+S.Water.Well-litres;  // ↳ Was nach der Gabe in Kanne und Brunnen bleibt.
        return left<keep?reserve:left<keep+TroughNeed?TroughFirst:null;  // ↳ Die eigene Rücklage zuerst, dann die Tränke.
    }  // ↳ Ende von WaterHeld
    // Was einem besetzten Offenstall für die nächste Nacht fehlt: Wasser in der Tränke, und Heu, wenn den Tieren schon
    // letzte Nacht Futter fehlte und das fütterbare Heu nicht für den Tagesbedarf aller Tiere reicht. Schleifen statt LINQ,
    // denn Statuszeile und Hinweisband lesen die Zahl in jedem Bild.
    (bool Water,bool Hay) FoldShort(Pasture p,Herd h){  // ↳ Gemeinsame Regel für „Heute am Hof“ und den Stallhinweis (BP-052.02).
        if(h.Animals.Count==0)return (false,false);  // ↳ Ein leerer Stall braucht nichts.
        if(h.Short<=0)return (Lacking(h)>0,false);  // ↳ Letzte Nacht reichte das Futter.
        int need=0,usable=0;  // ↳ Tagesbedarf aller Tiere und fütterbares Heu in Gramm.
        foreach(var x in p.Herds)foreach(var a in x.Animals)need+=a.Profile.Feed;  // ↳ Der Heuboden ist allen Ställen gemeinsam.
        foreach(var lot in p.Hay)if(!Pasture.Spoiled(lot,F.Day))usable+=lot.Grams;  // ↳ Verdorbenes Heu zählt nicht.
        return (Lacking(h)>0,usable<need);  // ↳ Nach einem Heukauf entfällt der Hinweis.
    }  // ↳ Ende von FoldShort
    public int FoldsShort{get{  // ↳ Offenställe, denen für die Nacht Wasser oder Heu fehlt. Zählt im Stallhinweis neben den Hühnerställen.
        int n=0;  // ↳ Zähler.
        if(S.Pasture is {} p)foreach(var h in p.Herds)if(FoldShort(p,h) is (true,_) or (_,true))n++;  // ↳ Wasser oder Heu fehlt.
        return n;  // ↳ Ohne Offenstall null.
    }}  // ↳ Ende von FoldsShort
    // Hinweis für „Heute am Hof“: der erste Offenstall, dem für die Nacht Wasser oder Heu fehlt und an dem sich jetzt etwas
    // auffüllen lässt. Vorgemerkte Stallarbeit und eine Kanne beim Personal halten ihn zurück, wie beim Hühnerstall.
    internal StartStep? FoldStep(){  // ↳ „Heute am Hof“ prüft ihn vor dem Gießen der Beete, denn Durst kostet die Tiere Gesundheit.
        if(S.Pasture is not {} p)return null;  // ↳ Höfe ohne Offenstall.
        foreach(var h in p.Herds){  // ↳ Ställe in Bauordnung.
            var (thirst,hunger)=FoldShort(p,h);  // ↳ Was dem Stall fehlt.
            if(!thirst&&!hunger||Player.Jobs.Concat(Helper.Jobs).Any(j=>j.Id==h.Id&&j.Tool.StartsWith("pas_",StringComparison.Ordinal)))continue;  // ↳ Versorgt oder schon vorgemerkt.
            bool water=thirst&&CanHolder==null&&S.Water.Can+S.Water.Well>=1,hay=hunger&&F.Money>=Pasture.BalePrice&&p.Stored+Pasture.BaleGrams<=p.Loft;  // ↳ Nur, was sich jetzt auffüllen lässt.
            if(!water&&!hay)continue;  // ↳ Hier lässt sich gerade nichts tun.
            return new(StartStage.Coop,"coop",water&&hay?"Im Offenstall fehlen Wasser und Heu":water?"Im Offenstall fehlt Wasser":"Im Offenstall fehlt Heu",  // ↳ Der Weg öffnet das Fenster des Offenstalls wie beim Hühnerstall.
                (water?$"Die Tiere trinken heute Nacht bis zu {NightDrink(h)} l, in der Tränke stehen {h.Trough} l. "+(NightRain>0?$"Der Regen bringt {NightRain} l dazu. ":""):"Letzte Nacht hat das Futter nicht gereicht. ")+  // ↳ Bedarf, Stand und Regen der Nacht.
                "Durst und Hunger kosten Schafe und Ziegen Gesundheit. Öffne den Offenstall und fülle auf, was fehlt.",h.Id);  // ↳ Folge und Weg.
        }  // ↳ Ende der Ställe.
        return null;  // ↳ Alle Offenställe sind für die Nacht versorgt.
    }  // ↳ Ende von FoldStep
    // Baupläne, die der Spieler aufstellen kann. Der Offenstall steht nicht in Spec.Buildable, damit Bauraster, Bauvorrat
    // und Prüfungen der übrigen Pläne unverändert bleiben. Er wird über Hofrat, Katalog und Fenster geplant.
    // Die gemeinsame Freigabe Valley.Plannable für Prüfung, Bau und Katalog steht in Apiary.cs und schließt den Offenstall ein.

    // Weidezellen eines Offenstalls: freie eigene Wiese bis sechs Meter um die Stallmitte, ohne Wege, Bauten und Eingänge.
    public List<Cell> PastureCells(Site b){  // ↳ Dieselbe Fläche gilt für Nacht, Fenster und Proben.
        var cells=new List<Cell>();  // ↳ Weidezellen in fester Reihenfolge.
        int r=Pasture.Radius,cx=(int)Math.Floor(b.X),cz=(int)Math.Floor(b.Z);  // ↳ Mittelpunkt des Stalls auf dem Raster.
        for(int z=cz-r-1;z<=cz+r+1;z++)for(int x=cx-r-1;x<=cx+r+1;x++){  // ↳ Quadrat um den Kreis.
            double dx=x+.5-b.X,dz=z+.5-b.Z;  // ↳ Abstand der Zellmitte zur Stallmitte.
            var c=new Cell(x,z);  // ↳ Eine Meterzelle.
            if(dx*dx+dz*dz<=r*r&&MeadowAllowed(c))cells.Add(c);  // ↳ Nur freie eigene Wiese im Kreis.
        }  // ↳ Ende des Quadrats.
        return cells;  // ↳ Weidefläche des Stalls.
    }  // ↳ Ende von PastureCells
    // Fressbares Gras einer Fläche in Gramm: alles über der Grasnarbe von 40 Punkten.
    int GrassOn(List<Cell> cells)=>cells.Sum(c=>Math.Max(0,FloraAt(c).Height-Pasture.GrassFloor))*Pasture.GrassGrams;  // ↳ Liest nur, legt kein Wiesengedächtnis an.

    (int Day,int Revision,int Ground,int Site,FoldView View)? foldSeen;  // ↳ Zwischenspeicher für Fenster, nie für den Nachtlauf.
    public FoldView? ViewFold(int site){  // ↳ Zustand eines Offenstalls für die Anzeige.
        if(S.Pasture is not {} p||HerdAt(site) is not {} herd||By(site) is not {} b)return null;  // ↳ Nur eigene Offenställe.
        if(foldSeen is {} seen&&seen.Day==F.Day&&seen.Revision==Revision&&seen.Ground==GroundRevision&&seen.Site==site&&seen.View.Herd==herd)return seen.View;  // ↳ Unveränderter Hof, gleiche Anzeige.
        var cells=PastureCells(b);  // ↳ Weidefläche des Stalls.
        var view=new FoldView(herd,GrassOn(cells),cells.Count,p.Usable(F.Day),p.Waste(F.Day),p.Stored,p.Loft,p.HayDays(F.Day),p.HeapGrams,p.Ripe(F.Day));  // ↳ Alle Werte für das Fenster.
        foldSeen=(F.Day,Revision,GroundRevision,site,view);return view;  // ↳ Merken und liefern.
    }  // ↳ Ende von ViewFold

    // Lagert Heu auf dem Heuboden ein. Schnittstelle für Heu aus der Mahd (BP-035.05) und den Heukauf am Offenstall.
    // Es wird nur eingelagert, was auf die Böden aller Offenställe passt. Zurück kommt die eingelagerte Menge in Gramm.
    public int StoreHay(int grams,string origin){  // ↳ origin nennt die Herkunft, etwa „Kauf“ oder „Mahd“.
        if(S.Pasture is not {} p||grams<=0||origin.Length is 0 or >24)return 0;  // ↳ Ohne Offenstall gibt es keinen Heuboden.
        int stored=Math.Min(grams,Math.Max(0,p.Loft-p.Stored));  // ↳ Nur bis zur Fassung der Heuböden.
        if(stored==0)return 0;  // ↳ Voller Boden.
        if(p.Hay.Count>0&&p.Hay[^1] is var last&&last.Day==F.Day&&last.Origin==origin)p.Hay[^1]=last with{Grams=last.Grams+stored};  // ↳ Gleiche Herkunft am selben Tag bildet eine Partie.
        else{  // ↳ Sonst eine neue Partie am Ende der Liste.
            // Wer täglich mäht und verdorbenes Heu nie aussortiert, sammelt viele kleine Partien. An der Grenze fassen die beiden
            // ältesten Partien mit dem älteren Tag zusammen: kein Gramm geht verloren, und kein Heu wird dadurch jünger.
            if(p.Hay.Count>=Pasture.HayLots){p.Hay[0]=p.Hay[0] with{Grams=p.Hay[0].Grams+p.Hay[1].Grams};p.Hay.RemoveAt(1);}  // ↳ Hält den Spielstand unter der Grenze der Prüfung.
            p.Hay.Add(new(stored,F.Day,origin));  // ↳ Die neue Partie behält ihren Einlagerungstag.
        }  // ↳ Ende der neuen Partie.
        p.HayIn+=stored;Revision++;  // ↳ Zählt für die Heubilanz.
        return stored;  // ↳ Eingelagerte Menge.
    }  // ↳ Ende von StoreHay

    // Baut die Auftragsform einer Arbeit. Spinnen, Käsen und Joghurt geschehen im Landhaus, alle übrigen Arbeiten am Offenstall.
    TaskOrder? PastureOrder(int site,string tool,string key,int grade,int units){  // ↳ Liefert null für unbekannte Arbeiten oder Ziele.
        if(Array.IndexOf(Pasture.Tools,tool)<0)return null;  // ↳ Nur bekannte Arbeiten.
        if(Pasture.AtHome(tool))return site==Home.Id?new(tool,Home.Door,Home.Id,"",grade,units):null;  // ↳ Verarbeitung am Landhaus.
        if(By(site) is not {Kind:Pasture.Kind,Owner:0} b)return null;  // ↳ Nur eigene Offenställe.
        return tool switch{  // ↳ Je Arbeit die zulässigen Angaben.
            "pas_buy" or "pas_give"=>new(tool,b.Door,b.Id,key),  // ↳ Tierart beim Kauf, Tiernummer bei der Abgabe.
            "pas_hay"=>new(tool,b.Door,b.Id,"",0,units),  // ↳ Anzahl der Ballen.
            _=>new(tool,b.Door,b.Id)};  // ↳ Übrige Arbeiten ohne weitere Angaben.
    }  // ↳ Ende von PastureOrder

    // Kosten, Stück, Güte und bewegte Menge einer Arbeit. Gilt für Vorschau und Ankunft.
    (decimal Cost,int Units,int Grade,int Amount) HerdTerms(TaskOrder j,Herd? h){  // ↳ Gemeinsame Rechnung.
        var p=S.Pasture;  // ↳ Weidetiere des Hofs.
        switch(j.Tool){  // ↳ Je Arbeit eigene Rechnung.
            case "pas_buy":return Pasture.Offer(j.K) is {} offer?(offer.Price,1,0,0):(0,0,0,0);  // ↳ Ein Tier zum Preis seiner Art oder Rasse.
            case "pas_hay":return (Pasture.BalePrice*j.Units,j.Units,0,j.Units*Pasture.BaleGrams);  // ↳ Ballen zu je 15 kg.
            case "pas_water":return (0,0,0,h==null?0:(int)Math.Min(h.Missing,S.Water.Can));  // ↳ Was aus der Kanne in die Tränke passt.
            case "pas_muck":return (0,0,0,h?.Dung??0);  // ↳ Die ganze Einstreu kommt auf den Misthaufen.
            case "pas_sort":return (0,0,0,p?.Waste(F.Day)??0);  // ↳ Alles verdorbene Heu.
            case "pas_compost":{int n=Math.Min((p?.Ripe(F.Day)??0)/Pasture.CompostGrams,Pasture.MaxCompost);return (0,n,0,n*Pasture.CompostGrams);}  // ↳ Ganze Gaben aus reifem Mist.
            case "pas_shear":{  // ↳ Ganze Vliese der Schafe mit genug Wolle.
                if(h==null)return (0,0,0,0);  // ↳ Ohne Stall keine Schur.
                int room=Math.Max(0,Math.Min(Math.Min(LoadLimit,Capacity-Stock),Content.Goods["wolle"].Yield)),units=0,grams=0;  // ↳ Platz in Korb und Lager.
                foreach(var a in h.Animals){  // ↳ Schafe in Einzugsfolge.
                    if(a.Kind!="schaf"||a.Wool<Pasture.ShearMin)continue;  // ↳ Erst ab 1 kg Vlies scheren.
                    int n=a.Wool/Pasture.WoolPortion;  // ↳ Ganze Portionen dieses Vlieses.
                    if(units+n>room)break;  // ↳ Ein Vlies wird nur ganz geschoren.
                    units+=n;grams+=a.Wool;  // ↳ Portionen und geschorene Gramm.
                }  // ↳ Ende der Schafe.
                return (0,units,h.Grade,grams);  // ↳ Güte nach dem Wohlbefinden.
            }  // ↳ Ende der Schur.
            case "pas_milk":{  // ↳ Ganze Liter aus den Eutern.
                if(h==null)return (0,0,0,0);  // ↳ Ohne Stall keine Milch.
                int room=Math.Max(0,Math.Min(Math.Min(LoadLimit,Capacity-Stock),Content.Goods["milch"].Yield));  // ↳ Platz in Korb und Lager.
                int litres=h.Animals.Where(a=>a.Kind=="ziege").Sum(a=>a.Udder/Pasture.MilkUnit);  // ↳ Volle Liter aller Ziegen.
                return (0,Math.Min(room,litres),h.Grade,0);  // ↳ Güte nach dem Wohlbefinden.
            }  // ↳ Ende des Melkens.
            case "pas_spin":return (0,j.Units*Pasture.YarnPerWool,j.Q,j.Units);  // ↳ Vier Stränge je Portion Wolle in derselben Güte.
            case "pas_cheese":return (Pasture.CheeseCost*j.Units,j.Units,j.Q,j.Units*Pasture.MilkPerCheese);  // ↳ Zwei Liter Milch je Käse.
            case "pas_yogurt":return (Pasture.YogurtCost*j.Units*Pasture.JarsPerLitre,j.Units*Pasture.JarsPerLitre,j.Q,j.Units);  // ↳ Units sind Liter Milch, daraus zwei Gläser je Liter in derselben Güte.
            default:return (0,0,0,0);  // ↳ Pflege, Kauf und Abgabe bewegen keine Ware.
        }  // ↳ Ende der Fallunterscheidung.
    }  // ↳ Ende von HerdTerms

    // Grund gegen eine Arbeit oder leer. Was sich bis zur Ankunft ändern kann (Kasse, Lagerplatz, Kanne, Brunnen und
    // Vorräte im Haus), prüft erst die Kasse (checkout). Gespeicherte Aufträge prüfen nur, was über den Tag fest bleibt.
    string HerdProblem(TaskOrder j,Herd? h,decimal cost,int units,int amount,bool checkout,bool refill=false){  // ↳ refill: vor der Tränke wird die Kanne gefüllt.
        var p=S.Pasture;  // ↳ Weidetiere des Hofs.
        if(p==null)return "Baue zuerst einen Offenstall.";  // ↳ Ohne Stall keine Weidetiere.
        if(!Pasture.AtHome(j.Tool)&&h==null)return "Wähle einen eigenen Offenstall.";  // ↳ Stallarbeiten nur am eigenen Stall.
        switch(j.Tool){  // ↳ Je Arbeit eigene Bedingungen.
            case "pas_buy":  // ↳ Ein Tier kaufen.
                if(Pasture.Offer(j.K)==null)return "Unbekanntes Weidetier.";  // ↳ Nur Schaf, Ziege und ihre Rassen aus rasse.json.
                if(h!.Animals.Count>=Pasture.Places)return $"Im Offenstall ist Platz für {Pasture.Places} Tiere.";  // ↳ Höchstens vier Tiere.
                break;  // ↳ Weiter mit der Kasse.
            case "pas_give":  // ↳ Ein Tier abgeben.
                if(!int.TryParse(j.K,NumberStyles.None,CultureInfo.InvariantCulture,out int id)||j.K!=id.ToString(CultureInfo.InvariantCulture)||h!.Animals.All(a=>a.Id!=id))  // ↳ Genau die Nummer eines Tiers dieses Stalls.
                    return "Dieses Tier lebt nicht in diesem Stall.";  // ↳ Fremde oder veraltete Nummer.
                break;  // ↳ Weiter.
            case "pas_hay":  // ↳ Heu kaufen.
                if(j.Units is <1 or >Pasture.MaxBales)return $"Kaufe einen bis {Pasture.MaxBales} Ballen.";  // ↳ Ganze Ballen in kleiner Menge.
                if(checkout&&p.Stored+amount>p.Loft)return "Auf dem Heuboden ist nicht genug Platz.";  // ↳ Höchstens 120 kg je Offenstall.
                break;  // ↳ Weiter mit der Kasse.
            case "pas_water":  // ↳ Tränke füllen.
                if(h!.Missing<=0)return "Die Tränke ist voll.";  // ↳ Nichts nachzufüllen.
                if(checkout&&S.Water.Can+(refill?S.Water.Well:0)<1)return "Kanne und Brunnen sind für heute leer.";  // ↳ Ohne Wasser kein Gang.
                break;  // ↳ Weiter.
            case "pas_care":  // ↳ Tiere pflegen.
                if(h!.Animals.Count==0)return "Der Offenstall steht leer.";  // ↳ Ohne Tiere keine Pflege.
                if(h.Cared)return "Heute schon gepflegt.";  // ↳ Eine Pflege am Tag.
                break;  // ↳ Weiter.
            case "pas_muck":  // ↳ Ausmisten.
                if(h!.Dung<(h.Animals.Count>0?Pasture.MuckMin:1))return "Die Einstreu ist noch sauber.";  // ↳ Erst ab einem halben Kilogramm Mist, ein leerer Stall auch mit Resten vor dem Abbau.
                if(p.HeapGrams+h.Dung>Pasture.HeapLimit)return "Der Misthaufen ist voll. Setze zuerst reifen Mist zu Kompost um.";  // ↳ Höchstens 400 kg auf dem Haufen.
                break;  // ↳ Weiter.
            case "pas_shear":  // ↳ Schafe scheren.
                if(F.Season==3)return "Im Winter behalten die Schafe ihr Vlies.";  // ↳ Keine Schur in der Kälte.
                if(h!.Animals.All(a=>a.Kind!="schaf"||a.Wool<Pasture.ShearMin))return "Kein Schaf trägt schon ein volles Vlies.";  // ↳ Zweiter Klick erzeugt keine weitere Wolle.
                if(checkout&&units==0)return LoadLimit<1?"Der Korb ist voll.":"Im Lager ist kein Platz für ein ganzes Vlies.";  // ↳ Ohne Platz bleibt die Wolle am Schaf.
                break;  // ↳ Weiter.
            case "pas_milk":  // ↳ Ziegen melken.
                if(h!.Animals.All(a=>a.Kind!="ziege"||a.Udder<Pasture.MilkUnit))return "Keine Ziege hat einen vollen Liter im Euter.";  // ↳ Zweiter Gang am selben Tag ergibt keine Milch.
                if(checkout&&units==0)return LoadLimit<1?"Der Korb ist voll.":"Im Lager ist kein Platz für die Milch.";  // ↳ Ohne Platz bleibt die Milch im Euter.
                break;  // ↳ Weiter.
            case "pas_sort":  // ↳ Verdorbenes Heu aussortieren.
                if(p.Waste(F.Day)==0)return "Auf dem Heuboden liegt kein verdorbenes Heu.";  // ↳ Nichts auszusortieren.
                if(p.HeapGrams+p.Waste(F.Day)>Pasture.HeapLimit)return "Der Misthaufen ist voll. Setze zuerst reifen Mist zu Kompost um.";  // ↳ Höchstens 400 kg auf dem Haufen.
                break;  // ↳ Weiter.
            case "pas_compost":  // ↳ Reifen Mist zu Kompost umsetzen.
                if(p.Ripe(F.Day)<Pasture.CompostGrams)return $"Erst {Pasture.Weight(Pasture.CompostGrams)} Mist nach {Pasture.RipeNights} Nächten auf dem Haufen.";  // ↳ Unreifer Mist bleibt liegen.
                if(checkout&&F.Items["compost"]+units>Pasture.CompostLimit)return "Kompostlager voll.";  // ↳ Dieselbe Grenze wie Sieb, Karre und Wurmkiste.
                break;  // ↳ Weiter.
            case "pas_spin":  // ↳ Wolle verspinnen.
                if(j.Units is <1 or >Pasture.MaxSpin||j.Q is <0 or >2)return $"Verspinne eine bis {Pasture.MaxSpin} Portionen Wolle einer Güte.";  // ↳ Kleine Mengen einer Güte.
                if(checkout&&FreeIngredient("wolle",j.Q)<j.Units)return "Im Haus liegt nicht genug freie Wolle dieser Güte.";  // ↳ Nur freie Wolle im Hauslager.
                if(checkout&&Capacity-Stock<units-j.Units)return "Im Lager ist kein Platz für das Garn.";  // ↳ Aus einer Portion werden vier Stränge.
                break;  // ↳ Weiter.
            case "pas_cheese":  // ↳ Frischkäse herstellen.
                if(j.Units is <1 or >Pasture.MaxCheese||j.Q is <0 or >2)return $"Stelle einen bis {Pasture.MaxCheese} Käse aus Milch einer Güte her.";  // ↳ Kleine Mengen einer Güte.
                if(checkout&&FreeIngredient("milch",j.Q)<amount)return $"Im Haus liegen keine {amount} Liter freie Milch dieser Güte.";  // ↳ Zwei Liter je Käse.
                break;  // ↳ Weiter mit der Kasse.
            case "pas_yogurt":  // ↳ Joghurt ansetzen.
                if(j.Units is <1 or >Pasture.MaxYogurt||j.Q is <0 or >2)return $"Setze einen bis {Pasture.MaxYogurt} Liter Milch einer Güte als Joghurt an.";  // ↳ Kleine Mengen einer Güte.
                if(checkout&&FreeIngredient("milch",j.Q)<amount)return $"Im Haus liegen keine {amount} Liter freie Milch dieser Güte.";  // ↳ Ein Liter je zwei Gläser.
                if(checkout&&Capacity-Stock<units-amount)return "Im Lager ist kein Platz für den Joghurt.";  // ↳ Aus einem Liter werden zwei Gläser.
                break;  // ↳ Weiter mit der Kasse.
            default:return "Unbekannte Arbeit bei den Weidetieren.";  // ↳ Fremde Kürzel ablehnen.
        }  // ↳ Ende der Fallunterscheidung.
        if(checkout&&cost>F.Money)return $"Es fehlen {Euro.Show(cost-F.Money)}.";  // ↳ Die Kasse muss die Arbeit tragen.
        if(checkout&&!Euro.Valid(F.Log.Cost+cost))return "Heutiger Buchungsrahmen ausgeschöpft.";  // ↳ Tagesrahmen der Buchungen.
        return "";  // ↳ Kein Hinderungsgrund.
    }  // ↳ Ende von HerdProblem

    // Prüft eine Arbeit ohne sie vorzumerken. site ist der Offenstall oder bei der Verarbeitung das Landhaus.
    public HerdQuote PreviewHerding(int site,string tool,string key="",int grade=0,int units=0){  // ↳ Vorschau für Fenster und Handgriffe.
        if(PastureOrder(site,tool,key,grade,units) is not {} order)  // ↳ Unbekannte Arbeit oder fremdes Ziel.
            return new(new(tool,default,site),0,0,0,0,Pasture.AtHome(tool)?"Verarbeitet wird im Landhaus.":"Wähle einen eigenen Offenstall.");  // ↳ Ohne gültiges Ziel keine Arbeit.
        var h=Pasture.AtHome(tool)?null:HerdAt(site);  // ↳ Tiergruppe des Stalls.
        var (cost,n,q,amount)=HerdTerms(order,h);  // ↳ Kosten und Mengen wie bei Ankunft.
        bool fill=tool=="pas_water"&&h!=null&&S.Water.Can<Math.Min(h.Missing,S.Water.LitresPerCan)&&S.Water.Well>0;  // ↳ Vorher die Kanne am Brunnen füllen.
        if(fill)amount=(int)Math.Min(h!.Missing,Math.Min(S.Water.LitresPerCan,S.Water.Can+S.Water.Well));  // ↳ Menge nach dem Füllen.
        string problem=HerdProblem(order,h,cost,n,amount,true,fill);  // ↳ Grund gegen die Arbeit oder leer.
        if(problem==""&&tool=="pas_water"&&StaffCanBlock is {} can)problem=can;  // ↳ Die eine Gießkanne ist beim Personal: dieselbe Sperre wie an der Hühnertränke, sonst wäre der Stand nicht speicherbar.
        if(problem==""&&Player.Jobs.Count!=0)problem="Erst die laufende Arbeit abschließen.";  // ↳ Stall und Landhaus werden allein besucht.
        if(problem==""&&F.Minutes+Length(order)*ClockRate>=1440)problem="Zu wenig Zeit vor Mitternacht.";  // ↳ Die Arbeit endet vor dem Tageswechsel.
        return new(order,cost,n,q,amount,problem);  // ↳ Vorschau für Fenster und Handgriffe.
    }  // ↳ Ende von PreviewHerding

    // Merkt eine Arbeit vor. Bezahlt wird erst am Ziel. Vor dem Füllen der Tränke holt die Figur bei Bedarf Wasser.
    public Result Herding(int site,string tool,string key="",int grade=0,int units=0){  // ↳ Planungsbefehl für Fenster und Handgriffe.
        var quote=PreviewHerding(site,tool,key,grade,units);  // ↳ Dieselbe Prüfung wie in der Vorschau.
        if(!quote.Ok)return No(quote.Problem);  // ↳ Grund unverändert nennen.
        var h=HerdAt(site);  // ↳ Tiergruppe des Stalls.
        bool fill=tool=="pas_water"&&h!=null&&S.Water.Can<Math.Min(h.Missing,S.Water.LitresPerCan)&&S.Water.Well>0;  // ↳ Wie in der Vorschau.
        var refill=new TaskOrder("fill",Well.Door,Well.Id);  // ↳ Gang zum Brunnen.
        double walk=fill?FishingWalk(refill):FishingWalk(quote.Order);  // ↳ Weg zum ersten Ziel in Spielminuten.
        var start=fill?Well.Door:Player.At;  // ↳ Ausgangspunkt des zweiten Wegs.
        if(walk<0||Map.Find(start,quote.Order.Goal) is not {} road)return No(fill?"Kein Weg über den Brunnen zum Offenstall.":"Kein Weg zu diesem Ziel.");  // ↳ Beide Wege müssen frei sein.
        if(fill){var at=start;foreach(var step in road){walk+=Map.Cost(at,step)*ClockRate;at=step;}walk+=Length(refill)*ClockRate/.8;}  // ↳ Brunnenweg und Füllen gehören zur Zeit.
        if(F.Minutes+walk+Length(quote.Order)*ClockRate/.8+.2>=1440)return No("Mit dem Weg reicht die Zeit heute nicht mehr.");  // ↳ Weg und Arbeit vor Mitternacht.
        if(fill)Player.Jobs.Add(refill);  // ↳ Erst Wasser holen.
        Player.Jobs.Add(quote.Order);Revision++;  // ↳ Dann die Arbeit.
        return Yes($"{Label(tool)} vorgemerkt"+(quote.Cost>0?$"   ·   {Euro.Show(quote.Cost)} bei Ankunft":""));  // ↳ Kosten fallen erst am Ziel an.
    }  // ↳ Ende von Herding

    // Prüft einen gespeicherten oder laufenden Auftrag ohne Kasse. Genau eine Arbeit der Weidetiere, zuerst oder nach dem Brunnen.
    internal bool ValidPastureWork(TaskOrder j){  // ↳ Für Ankunft, Speichern und Laden.
        if(!Pasture.Job(j.Tool)||S.Pasture==null||Player.Jobs.Count(x=>Pasture.Job(x.Tool))!=1)return false;  // ↳ Nur eine Arbeit dieser Art.
        int index=Player.Jobs.IndexOf(j);  // ↳ Stelle in der Auftragsliste.
        bool refill=index==1&&j.Tool=="pas_water"&&Player.Jobs[0]==new TaskOrder("fill",Well.Door,Well.Id);  // ↳ Vorher Wasser holen ist erlaubt.
        if(index!=0&&!refill)return false;  // ↳ Sonst steht die Arbeit vorn.
        if(PastureOrder(j.Id,j.Tool,j.K,j.Q,j.Units)!=j)return false;  // ↳ Genau die vorgemerkte Form.
        var h=Pasture.AtHome(j.Tool)?null:HerdAt(j.Id);  // ↳ Tiergruppe des Stalls.
        var (cost,n,_,amount)=HerdTerms(j,h);  // ↳ Rechnung ohne Kasse.
        return HerdProblem(j,h,cost,n,amount,false,refill)=="";  // ↳ Nur feste Bedingungen.
    }  // ↳ Ende von ValidPastureWork

    // Führt die Arbeit am Ziel aus. Nur die Spielfigur arbeitet bei den Weidetieren.
    internal Result DoPasture(Agent actor,TaskOrder j){  // ↳ Aufruf aus Complete.
        if(actor!=Player||Player.At!=j.Goal||!ValidPastureWork(j))return No("Die Arbeit bei den Weidetieren ist nicht mehr möglich.");  // ↳ Nur die Spielfigur am Ziel.
        var p=S.Pasture!;var h=Pasture.AtHome(j.Tool)?null:HerdAt(j.Id);  // ↳ Weidetiere und Tiergruppe.
        var (cost,units,grade,amount)=HerdTerms(j,h);  // ↳ Rechnung bei Ankunft.
        string problem=HerdProblem(j,h,cost,units,amount,true);  // ↳ Jetzt auch mit Kasse und Vorräten.
        if(problem!="")return No(problem);  // ↳ Ohne Buchung abbrechen.
        switch(j.Tool){  // ↳ Je Arbeit die Wirkung.
            case "pas_buy":{  // ↳ Tier einziehen lassen.
                var profile=Pasture.Offer(j.K)!;  // ↳ Tierprofil der Art oder Rasse, HerdProblem hat den Schlüssel geprüft.
                Pay("Tierkauf",cost);  // ↳ Wie Hühner als Tier im Anlagevermögen.
                var animal=new Grazer{Id=F.Next++,Kind=profile.Key,Breed=profile.Breed,Since=F.Day};  // ↳ Erwachsenes Tier mit voller Gesundheit, Art und Rasse.
                h!.Animals.Add(animal);p.Bought++;Revision++;  // ↳ Zählt für die Bestandsbilanz.
                return Yes($"{animal.Title} ist eingezogen   ·   −{Euro.Show(cost)}");  // ↳ Rückmeldung mit Kosten.
            }  // ↳ Ende des Kaufs.
            case "pas_give":{  // ↳ Tier an einen Nachbarhof abgeben.
                var animal=h!.Animals.Single(a=>a.Id.ToString(CultureInfo.InvariantCulture)==j.K);  // ↳ Das gewählte Tier.
                h.Animals.Remove(animal);p.Given++;Revision++;  // ↳ Ohne Erlös, das Tier geht mit Vlies und Milch.
                return Yes($"{animal.Title} lebt jetzt auf einem Nachbarhof.");  // ↳ Rückmeldung.
            }  // ↳ Ende der Abgabe.
            case "pas_hay":  // ↳ Heu kaufen und auf den Boden bringen.
                Pay("Heu",cost,Pasture.HayKey,units);  // ↳ Vorrat in der Betriebsrechnung, zu Kosten wird das Heu erst beim Fressen.
                StoreHay(amount,"Kauf");  // ↳ Gemeinsamer Weg mit dem Heu aus der Mahd.
                return Yes($"{units} Heuballen auf dem Heuboden   ·   {Pasture.Weight(p.Usable(F.Day))} fütterbar   ·   −{Euro.Show(cost)}");  // ↳ Rückmeldung mit Vorrat.
            case "pas_water":  // ↳ Tränke füllen.
                S.Water.Consume(amount);h!.Trough+=amount;Revision++;  // ↳ Wasser aus der Kanne in die Tränke.
                return Yes($"Tränke gefüllt   ·   {amount} l   ·   {h.Trough} von {Pasture.TroughLitres} l");  // ↳ Rückmeldung mit Füllstand.
            case "pas_care":  // ↳ Klauen, Fell und Euter pflegen.
                h!.Joy=Math.Min(100,h.Joy+8);h.Cared=true;Revision++;  // ↳ Pflege hebt das Wohlbefinden.
                return Yes($"Tiere gepflegt   ·   Wohlbefinden {h.Joy} %");  // ↳ Rückmeldung.
            case "pas_muck":  // ↳ Ausmisten.
                AddManure(p,h!.Dung);p.DungMucked+=h.Dung;  // ↳ Die ganze Einstreu auf den Misthaufen.
                int mucked=h.Dung;h.Dung=0;Revision++;  // ↳ Saubere Einstreu.
                return Yes($"Ausgemistet   ·   {Pasture.Weight(mucked)} auf dem Misthaufen");  // ↳ Rückmeldung mit Menge.
            case "pas_sort":{  // ↳ Verdorbenes Heu aussortieren.
                int waste=p.Waste(F.Day);  // ↳ Alles verdorbene Heu.
                p.Hay.RemoveAll(x=>Pasture.Spoiled(x,F.Day));p.HayWaste+=waste;  // ↳ Vom Heuboden.
                AddManure(p,waste);Revision++;  // ↳ Auf den Misthaufen.
                return Yes($"Verdorbenes Heu aussortiert   ·   {Pasture.Weight(waste)} auf dem Misthaufen");  // ↳ Rückmeldung.
            }  // ↳ Ende des Aussortierens.
            case "pas_compost":{  // ↳ Reifen Mist zu Kompost.
                int left=amount;  // ↳ Zu entnehmender reifer Mist.
                for(int i=0;left>0&&i<p.Heap.Count;){  // ↳ Ältester Mist zuerst.
                    var m=p.Heap[i];  // ↳ Eine Mistlage.
                    if(F.Day-m.Day<Pasture.RipeNights)break;  // ↳ Jüngere Lagen sind noch nicht reif.
                    int take=Math.Min(left,m.Grams);left-=take;  // ↳ Entnahme aus dieser Lage.
                    if(take==m.Grams)p.Heap.RemoveAt(i);else{p.Heap[i]=m with{Grams=m.Grams-take};i++;}  // ↳ Lage aufbrauchen oder verkleinern.
                }  // ↳ Ende der Lagen.
                p.HeapOut+=amount;p.Compost+=units;F.Items["compost"]+=units;Revision++;  // ↳ Kompost wie aus dem Komposter.
                return Yes($"{units} {(units==1?"Gabe":"Gaben")} Kompost aus Mist   ·   Vorrat {F.Items["compost"]}");  // ↳ Rückmeldung mit Kompostvorrat.
            }  // ↳ Ende des Umsetzens.
            case "pas_shear":{  // ↳ Schur ganzer Vliese.
                int room=units,shorn=0;  // ↳ Portionen dieser Schur.
                foreach(var a in h!.Animals){  // ↳ Schafe in Einzugsfolge, wie in der Rechnung.
                    if(a.Kind!="schaf"||a.Wool<Pasture.ShearMin)continue;  // ↳ Nur volle Vliese.
                    int n=a.Wool/Pasture.WoolPortion;  // ↳ Portionen dieses Vlieses.
                    if(shorn+n>room)break;  // ↳ Ganzes Vlies oder keines.
                    shorn+=n;a.Wool=0;  // ↳ Das Schaf ist geschoren, der Rest unter einer Portion ist Abfall.
                }  // ↳ Ende der Schafe.
                FoldLot("wolle",grade,units,j.Id,true);p.Wool+=units;Revision++;  // ↳ Eine Charge mit dem Stall als Herkunft.
                return Yes($"{units} × {Content.Goods["wolle"].Name}   ·   Güte {Content.Quality[grade]}");  // ↳ Rückmeldung mit Güte.
            }  // ↳ Ende der Schur.
            case "pas_milk":{  // ↳ Melken.
                int left=units;  // ↳ Noch zu melkende Liter.
                foreach(var a in h!.Animals){  // ↳ Ziegen in Einzugsfolge.
                    if(a.Kind!="ziege"||left==0)continue;  // ↳ Nur Ziegen, bis die Menge erreicht ist.
                    int n=Math.Min(left,a.Udder/Pasture.MilkUnit);a.Udder-=n*Pasture.MilkUnit;left-=n;  // ↳ Ganze Liter, der Rest bleibt im Euter.
                }  // ↳ Ende der Ziegen.
                FoldLot("milch",grade,units,j.Id,true);p.Milk+=units;Revision++;  // ↳ Eine Charge mit dem Stall als Herkunft.
                return Yes($"{units} l {Content.Goods["milch"].Name}   ·   Güte {Content.Quality[grade]}");  // ↳ Rückmeldung mit Güte.
            }  // ↳ Ende des Melkens.
            case "pas_spin":  // ↳ Wolle zu Garn.
                Withdraw("wolle",grade,j.Units);  // ↳ Wolle aus Hauslager und Chargen.
                FoldLot("garn",grade,units,0,false);p.Spun+=j.Units;p.Yarn+=units;Revision++;  // ↳ Garn in derselben Güte.
                return Yes($"{units} Stränge {Content.Goods["garn"].Name} gesponnen   ·   Güte {Content.Quality[grade]}");  // ↳ Rückmeldung.
            case "pas_cheese":  // ↳ Milch zu Frischkäse.
                Pay("Verarbeitung",cost,"kaese",units);  // ↳ Lab und Salz, der neue Käse trägt sie zusammen mit seiner Milch.
                Withdraw("milch",grade,amount);  // ↳ Milch aus Hauslager und Chargen.
                FoldLot("kaese",grade,units,0,false);p.Curdled+=amount;p.Cheese+=units;Revision++;  // ↳ Käse in derselben Güte.
                return Yes($"{units} × {Content.Goods["kaese"].Name}   ·   Güte {Content.Quality[grade]}   ·   −{Euro.Show(cost)}");  // ↳ Rückmeldung mit Kosten.
            case "pas_yogurt":  // ↳ Milch zu Joghurt.
                Pay("Verarbeitung",cost,"joghurt",units);  // ↳ Kultur und Gläser über den gemeinsamen Buchungsweg, der neue Joghurt trägt sie zusammen mit seiner Milch.
                Withdraw("milch",grade,amount);  // ↳ Milch aus Hauslager und Chargen.
                FoldLot("joghurt",grade,units,0,false);p.Cultured+=amount;p.Yogurt+=units;Revision++;  // ↳ Joghurt in derselben Güte.
                return Yes($"{units} Gläser {Content.Goods["joghurt"].Name}   ·   Güte {Content.Quality[grade]}   ·   −{Euro.Show(cost)}");  // ↳ Rückmeldung mit Kosten.
            default:return No("Unbekannte Arbeit bei den Weidetieren.");  // ↳ Fremde Kürzel ablehnen.
        }  // ↳ Ende der Fallunterscheidung.
    }  // ↳ Ende von DoPasture

    // Legt eine Charge an. Erst der Korb, dann das Haus. Rohware aus dem Stall zählt zur Ernte des Tages.
    void FoldLot(string k,int q,int n,int source,bool raw){  // ↳ Gemeinsamer Weg für alle Waren der Weidetiere.
        int bag=Math.Min(F.Free(true),n);  // ↳ Was in den Korb passt.
        F.Bag[k][q]+=bag;F.House[k][q]+=n-bag;  // ↳ Der Rest steht im Haus.
        if(raw){  // ↳ Wolle und Milch sind Ernte des Hofs.
            F.Collection[k]=F.Collection.GetValueOrDefault(k)+n;  // ↳ Sammlung des Hofs.
            F.Log.Harvest[k]=F.Log.Harvest.GetValueOrDefault(k)+n;  // ↳ Tagesbuch der Ernte.
            F.Log.Grades[q]+=n;  // ↳ Güteverteilung des Tages.
        }  // ↳ Ende der Rohware.
        S.Lots.Add(new(F.Next++,k,q,n,F.Day,F.Day+ShelfLife(k)-1){Source=source});  // ↳ Die Charge kennt ihren Stall.
    }  // ↳ Ende von FoldLot

    // Nimmt Ware für die Verarbeitung aus Korb oder Haus und aus den freien Chargen.
    void Withdraw(string k,int q,int n){  // ↳ Wie der Imbiss und die Dorfschau.
        int bag=Math.Min(F.Bag[k][q],n);  // ↳ Zuerst aus dem Korb.
        F.Bag[k][q]-=bag;F.House[k][q]-=n-bag;  // ↳ Der Rest aus dem Haus.
        UseLots(k,q,n);  // ↳ Dieselben Stücke verlassen ihre Chargen.
    }  // ↳ Ende von Withdraw

    // Legt Mist auf den Haufen. Am selben Tag wächst die jüngste Lage.
    void AddManure(Pasture p,int grams){  // ↳ Für Ausmisten und verdorbenes Heu.
        if(grams<=0)return;  // ↳ Nichts zu bringen.
        p.HeapIn+=grams;  // ↳ Zählt für die Mistbilanz.
        if(p.Heap.Count>0&&p.Heap[^1] is var last&&last.Day==F.Day)p.Heap[^1]=last with{Grams=last.Grams+grams};  // ↳ Gleicher Tag, gleiche Lage.
        else p.Heap.Add(new(grams,F.Day));  // ↳ Sonst eine neue Lage mit dem heutigen Tag als Beginn der Reife.
    }  // ↳ Ende von AddManure

    // Nachtlauf nach den Hühnern: Weide, Heu, Wasser, Mist, Wohlbefinden, Gesundheit und Erzeugnisse.
    internal void PastureNight(Report report,int season,string weather){  // ↳ season und weather gehören zum abgelaufenen Tag.
        if(S.Pasture is not {} p)return;  // ↳ Höfe ohne Offenstall bleiben unverändert. F.Day ist hier schon der neue Tag.
        var log=report.Log;  // ↳ Meldungen gehören zum abgelaufenen Tag wie bei den Hühnern.
        bool rain=weather=="rain",snow=season==3||weather=="snow";  // ↳ Regen füllt die Tränken, im Winter und bei Schnee gibt es kein Weidegras.
        bool heat=season==1&&weather=="sun";  // ↳ An sonnigen Sommertagen trinken die Tiere mehr.
        bool soaking=weather is "rain" or "snow";  // ↳ Regen und Schnee drücken nässeempfindliche Rassen wie im Hühnerstall (BP-051.03).
        var living=p.Herds.Where(h=>h.Animals.Count>0).ToList();  // ↳ Nur besetzte Ställe fressen.
        foreach(var h in p.Herds){h.Grazed=h.Fed=h.Short=h.Thirst=0;if(rain)h.Trough=Math.Min(Pasture.TroughLitres,h.Trough+Pasture.RainLitres);}  // ↳ Tageswerte neu beginnen, Regen füllt jede Tränke.
        if(living.Count==0){foreach(var h in p.Herds)h.Cared=false;return;}  // ↳ Ohne Tiere keine weitere Rechnung.
        // Zuerst weidet jede Gruppe auf ihrer Fläche. Das Wiesengedächtnis entsteht erst, wenn wirklich Gras gefressen wird.
        var needs=new int[living.Count];  // ↳ Heubedarf je Gruppe nach dem Weiden.
        var cellsOf=new List<Cell>[living.Count];  // ↳ Weidefläche je Gruppe.
        for(int i=0;i<living.Count;i++){  // ↳ Gruppen in Bauordnung.
            var h=living[i];  // ↳ Eine Gruppe.
            cellsOf[i]=snow?[]:PastureCells(By(h.Id)!);  // ↳ Im Winter bleibt die Weide leer.
            h.Grazed=Graze(cellsOf[i],h.Need);p.Grazed+=h.Grazed;  // ↳ Gras der eigenen Wiese.
            needs[i]=h.Need-h.Grazed;  // ↳ Der Rest kommt vom Heuboden.
        }  // ↳ Ende des Weidens.
        var shares=Pasture.Share(p.Usable(F.Day),needs);  // ↳ Knappes Heu nach Bedarf verteilen.
        int lost=0,hungry=0,thirsty=0;  // ↳ Ereignisse der Nacht.
        for(int i=0;i<living.Count;i++){  // ↳ Gruppen in Bauordnung.
            var h=living[i];  // ↳ Eine Gruppe.
            int stored=p.Purchased;  // ↳ Gekauftes Heu vor dieser Gruppe für die Betriebsrechnung.
            h.Fed=TakeHay(p,shares[i]);h.Short=needs[i]-h.Fed;  // ↳ Heu vom ältesten fütterbaren Ballen.
            HayEaten(h,stored);  // ↳ Der Buchwert des gefressenen Heus geht auf die Tiere dieser Gruppe (BP-052.02).
            int water=h.Animals.Sum(a=>a.Profile.Water+(heat?1:0));  // ↳ Wasserbedarf, im Sommer mehr.
            water-=(int)((long)h.Animals.Sum(a=>a.Profile.Water)*h.Grazed/(2L*Math.Max(1,h.Need)));  // ↳ Frisches Gras deckt bis zur Hälfte des Wassers.
            int drank=Math.Min(h.Trough,water);h.Trough-=drank;h.Thirst=water-drank;  // ↳ Aus der Tränke.
            int dung=h.Animals.Sum(a=>a.Profile.Dung);  // ↳ Mist des Tages.
            int field=(int)((long)dung*h.Grazed/(2L*Math.Max(1,h.Need)));  // ↳ Die Hälfte der Weidezeit fällt der Mist auf die Wiese.
            p.DungMade+=dung;p.DungField+=field;h.Dung+=dung-field;  // ↳ Der Rest bleibt in der Einstreu.
            Manure(cellsOf[i],field);  // ↳ Weidemist wird zu Humus der Wiese.
            bool fedWell=h.Short==0,watered=h.Thirst==0;  // ↳ Versorgung der Nacht.
            bool udders=h.Animals.Any(a=>a.Kind=="ziege"&&a.Udder>=2*a.Profile.Daily);  // ↳ Volle Euter drücken.
            bool fleece=season==1&&h.Animals.Any(a=>a.Kind=="schaf"&&a.Wool>=2000);  // ↳ Dickes Vlies im Sommer.
            var temper=h.Temper;int cap=h.Cap;  // ↳ Wesen der Rassen in der Gruppe, beim Hausschaf und bei der Hausziege überall null.
            if(!fedWell||!watered)h.Joy=Math.Max(0,h.Joy-(Flock.LackLoss-temper.Hardy));  // ↳ Hunger oder Durst, harte Rassen verlieren weniger.
            else if(!h.Cared&&h.Joy>cap)h.Joy=Math.Max(cap,h.Joy-2);  // ↳ Ohne Pflege sinkt sehr hohes Wohlbefinden langsam bis zur Grenze.
            else h.Joy=Math.Min(cap,h.Joy+4);  // ↳ Versorgt und gepflegt steigt es bis zur Grenze.
            if(soaking)h.Joy=Math.Max(0,h.Joy-temper.Wet);  // ↳ Nasse Tage für nässeempfindliche Rassen.
            if(h.Dirty)h.Joy=Math.Max(0,h.Joy-6);  // ↳ Nasse, verschmutzte Einstreu.
            if(udders)h.Joy=Math.Max(0,h.Joy-4);  // ↳ Ungemolkene Ziegen.
            if(fleece)h.Joy=Math.Max(0,h.Joy-4);  // ↳ Ungeschorene Schafe in der Hitze.
            h.Cared=false;  // ↳ Die Pflege gilt einen Tag.
            if(!fedWell)hungry++;if(!watered)thirsty++;  // ↳ Für die Meldungen.
            foreach(var a in h.Animals.ToList()){  // ↳ Jedes Tier für sich.
                a.Hungry=fedWell?0:Math.Min(30,a.Hungry+1);  // ↳ Nächte in Folge mit Hunger.
                int change=(a.Hungry>=2?-10:0)+(watered?0:-6)+(h.Joy<30?-6:0)+(fedWell&&watered&&h.Joy>=50?5:0);  // ↳ Gesundheit nach Versorgung und Wohlbefinden.
                a.Health=Math.Clamp(a.Health+change,0,100);  // ↳ Gesundheit in Prozent.
                if(a.Health==0){h.Animals.Remove(a);p.Lost++;lost++;log.Events.Add($"{a.Title} ist gestorben.");continue;}  // ↳ Ein krankes, hungriges Tier stirbt.
                if(a.Health<50)continue;  // ↳ Kranke Tiere geben weder Wolle noch Milch.
                int part=fedWell?100:50;  // ↳ Hungrige Tiere geben die Hälfte.
                if(a.Kind=="schaf")a.Wool=Math.Min(Pasture.FleeceMax,a.Wool+a.Profile.Daily*part/100);  // ↳ Das Vlies wächst bis 3 kg.
                else{  // ↳ Ziegen geben Milch.
                    int milk=a.Profile.Daily*(50+h.Joy/2)/100*part/100*(season==3?a.Profile.Winter:100)/100;  // ↳ Wohlbefinden und Hunger bestimmen die Menge, im Winter der Anteil der Rasse (Hausziege die Hälfte).
                    a.Udder=Math.Min(2*a.Profile.Daily,a.Udder+milk);  // ↳ Höchstens zwei Tagesmengen im Euter.
                }  // ↳ Ende der Ziegen.
            }  // ↳ Ende der Tiere.
        }  // ↳ Ende der Gruppen.
        foreach(var h in p.Herds)h.Cared=false;  // ↳ Auch leere Ställe beginnen ungepflegt.
        if(hungry>0)log.Events.Add(hungry==1?"Weidetiere ohne genug Futter   ·   Heu kaufen oder mehr Weide":$"Offenställe ohne genug Futter   ·   {hungry}");  // ↳ Warnung vor Hunger.
        if(thirsty>0)log.Events.Add(thirsty==1?"Tränke im Offenstall leer   ·   Wasser nachfüllen":$"Offenställe ohne genug Wasser   ·   {thirsty}");  // ↳ Warnung vor Durst.
        int days=p.HayDays(F.Day);  // ↳ Heuvorrat in Tagen.
        if(days is >=0 and <3&&season>=2&&p.Animals>0)log.Events.Add($"Heu für {days} {(days==1?"Tag":"Tage")}   ·   Wintervorrat auffüllen");  // ↳ Wintermangel früh melden.
        GroundRevision++;CoverRevision++;climate=null;Revision++;  // ↳ Wiese, Bild und Fenster neu lesen.
    }  // ↳ Ende von PastureNight

    // Weidet eine Fläche gleichmäßig ab. Jede Zelle gibt nach ihrem Grasüberschuss über der Grasnarbe ab.
    int Graze(List<Cell> cells,int grams){  // ↳ Liefert die gefressenen Gramm.
        if(grams<=0||cells.Count==0)return 0;  // ↳ Nichts zu fressen oder keine Weide.
        long surplus=cells.Sum(c=>(long)Math.Max(0,FloraAt(c).Height-Pasture.GrassFloor));  // ↳ Fressbare Graspunkte, ohne das Gedächtnis anzulegen.
        if(surplus==0)return 0;  // ↳ Abgeweidete Fläche.
        long points=Math.Min(surplus,(grams+Pasture.GrassGrams-1)/Pasture.GrassGrams);  // ↳ Benötigte Graspunkte.
        var m=LandMemory();  // ↳ Erst jetzt entsteht bei Bedarf das Wiesengedächtnis.
        var cut=new long[cells.Count];long taken=0;  // ↳ Abgabe je Zelle.
        for(int i=0;i<cells.Count;i++){cut[i]=Math.Max(0,m.Grass[cells[i].Index]-Pasture.GrassFloor)*points/surplus;taken+=cut[i];}  // ↳ Anteil nach Überschuss, abgerundet.
        for(int i=0;taken<points;i=(i+1)%cells.Count)  // ↳ Rundungsrest reihum.
            if(m.Grass[cells[i].Index]-Pasture.GrassFloor>cut[i]){cut[i]++;taken++;}  // ↳ Nur Zellen mit Rest über der Narbe.
        for(int i=0;i<cells.Count;i++){  // ↳ Abgabe anwenden.
            int k=cells[i].Index;  // ↳ Index der Zelle.
            m.Grass[k]=(byte)(m.Grass[k]-cut[i]);m.Flowers[k]=ByteRange(m.Flowers[k]-(int)cut[i]/2);  // ↳ Die Tiere fressen auch Blüten mit.
        }  // ↳ Ende der Zellen.
        return (int)Math.Min(grams,points*Pasture.GrassGrams);  // ↳ Höchstens der Bedarf.
    }  // ↳ Ende von Graze

    // Weidemist düngt die Wiese: je 250 g ein Humuspunkt, reihum über die Weidefläche.
    void Manure(List<Cell> cells,int grams){  // ↳ BP-048.02 auf der Weide.
        int points=grams/Pasture.HumusGrams;  // ↳ Ganze Humuspunkte.
        if(points==0||cells.Count==0)return;  // ↳ Zu wenig Mist oder keine Weide.
        var m=LandMemory();  // ↳ Das Gedächtnis besteht schon durch das Weiden.
        for(int i=0;i<points;i++){int k=cells[(int)((long)i*cells.Count/points)].Index;m.Humus[k]=ByteRange(m.Humus[k]+1);}  // ↳ Gleichmäßig über die ganze Weide verteilt, bei mehr Punkten als Zellen bekommt jede Zelle mehrere.
    }  // ↳ Ende von Manure

    // Füttert Heu vom ältesten fütterbaren Ballen. Verdorbene Partien bleiben liegen.
    int TakeHay(Pasture p,int grams){  // ↳ Liefert das verfütterte Heu in Gramm.
        int fed=0;  // ↳ Bereits gefüttert.
        for(int i=0;fed<grams&&i<p.Hay.Count;){  // ↳ Älteste Partie zuerst.
            var h=p.Hay[i];  // ↳ Eine Partie.
            if(Pasture.Spoiled(h,F.Day)){i++;continue;}  // ↳ Verdorbenes Heu nicht füttern, gezählt am neuen Tag wie der Vorrat.
            int take=Math.Min(h.Grams,grams-fed);fed+=take;  // ↳ Entnahme aus dieser Partie.
            if(take==h.Grams)p.Hay.RemoveAt(i);else{p.Hay[i]=h with{Grams=h.Grams-take};i++;}  // ↳ Partie aufbrauchen oder verkleinern.
        }  // ↳ Ende der Partien.
        p.HayFed+=fed;  // ↳ Zählt für die Heubilanz.
        return fed;  // ↳ Verfüttertes Heu.
    }  // ↳ Ende von TakeHay

    // Preis, Korb und Lager für die Waren der Weidetiere. Neue Höfe und ältere Spielstände erhalten sie leer.
    internal static void StockPasture(Farm f){  // ↳ Aufruf aus StartGarden und AdoptCatalog.
        foreach(var k in Pasture.Goods){f.Market.TryAdd(k,new());f.Bag.TryAdd(k,new int[3]);f.House.TryAdd(k,new int[3]);}  // ↳ Je Ware ein Tagespreis und drei Güten.
    }  // ↳ Ende von StockPasture

    // Legt beim ersten Offenstall die Weidetierhaltung an. Die Tränke kommt mit einer Erstfüllung.
    void InstallFold(Site b){  // ↳ Aufruf aus Install.
        S.Pasture??=new(){Since=F.Day};  // ↳ Der erste Stall eröffnet die Weidetierhaltung.
        S.Pasture.Herds.Add(new(){Id=b.Id,Trough=Pasture.TroughLitres});  // ↳ Eine leere Tiergruppe mit voller Tränke.
    }  // ↳ Ende von InstallFold

    // Grund gegen den Abbau eines Offenstalls oder null. Heu und Misthaufen bleiben für einen späteren Stall erhalten.
    string? FoldBlock(int id)=>HerdAt(id) is not {} h?null:h.Animals.Count>0?"Gib zuerst alle Tiere des Offenstalls ab.":  // ↳ Tiere bleiben nie ohne Stall.
        h.Dung>0?"Miste den Offenstall vor dem Abbau aus.":null;  // ↳ Mist geht nicht verloren.

    internal static void ValidatePasture(State s,HashSet<int> ids){  // ↳ Prüft die Weidetiere beim Laden. ids sammelt alle Nummern des Spielstands.
        void Check(bool ok){if(!ok)throw new InvalidDataException("Ungültige Weidetiere, Heu- oder Mistbilanz.");}  // ↳ Eine Meldung für alle Fehler.
        var f=s.Farm;  // ↳ Hof des Spielstands.
        var stalls=s.Sites.Where(b=>b.Kind==Pasture.Kind).ToList();  // ↳ Alle Offenställe.
        Check(stalls.All(b=>b.Owner==0));  // ↳ Offenställe gehören immer zum eigenen Hof.
        if(s.Pasture is not {} p){Check(stalls.Count==0);return;}  // ↳ Ohne Weidetierhaltung kein Stall.
        Check(p.Since>=1&&p.Since<=f.Day);  // ↳ Beginn der Weidetierhaltung im gültigen Bereich.
        Check(p.Herds.Count==stalls.Count&&p.Herds.Select(h=>h.Id).SequenceEqual(stalls.Select(b=>b.Id).Order()));  // ↳ Je Stall genau eine Gruppe in Bauordnung.
        Check(new[]{p.Bought,p.Lost,p.Given,p.Compost}.All(n=>n>=0)&&new[]{p.HayIn,p.HayFed,p.HayWaste,p.DungMade,p.DungField,p.DungMucked,  // ↳ Keine negativen Zähler.
            p.HeapIn,p.HeapOut,p.Grazed,p.Wool,p.Milk,p.Spun,p.Curdled,p.Yarn,p.Cheese,p.Cultured,p.Yogurt}.All(n=>n>=0));  // ↳ Auch die langen Summen.
        foreach(var h in p.Herds){  // ↳ Jede Gruppe.
            Check(h.Animals.Count<=Pasture.Places&&h.Trough is >=0 and <=Pasture.TroughLitres&&h.Dung is >=0 and <=10_000_000&&h.Joy is >=0 and <=100);  // ↳ Stall im Rahmen.
            Check(h.Grazed is >=0 and <=100_000&&h.Fed is >=0 and <=100_000&&h.Short is >=0 and <=100_000&&h.Thirst is >=0 and <=1000);  // ↳ Nachtwerte im Rahmen. Der Bedarf kann sich seit der Nacht durch Kauf oder Abgabe geändert haben.
            foreach(var a in h.Animals){  // ↳ Jedes Tier.
                Check(a.Id>0&&a.Id<f.Next&&ids.Add(a.Id)&&Pasture.Breed(a.Kind)&&a.Since>=p.Since&&a.Since<=f.Day&&a.Health is >=1 and <=100&&a.Hungry is >=0 and <=30);  // ↳ Nummer, Art, Tage und Gesundheit.
                Check(a.Breed==null||Pasture.Offers.Any(o=>o.Breed==a.Breed&&o.Key==a.Kind));  // ↳ Eine Rasse gehört zur Art des Tiers (BP-051.03).
                Check(a.Kind=="schaf"?a.Udder==0&&a.Wool is >=0 and <=Pasture.FleeceMax:a.Wool==0&&a.Udder>=0&&a.Udder<=2*a.Profile.Daily);  // ↳ Vlies nur am Schaf, Milch nur im Euter der Ziege.
            }  // ↳ Ende der Tiere.
        }  // ↳ Ende der Gruppen.
        Check(p.Hay.Count<=Pasture.HayLots&&p.Hay.All(h=>h.Grams>0&&h.Day>=1&&h.Day<=f.Day&&h.Origin.Length is >0 and <=24)&&p.Hay.Zip(p.Hay.Skip(1)).All(x=>x.First.Day<=x.Second.Day));  // ↳ Heupartien in Tagesfolge.
        Check(p.Heap.Count<=256&&p.Heap.All(m=>m.Grams>0&&m.Day>=1&&m.Day<=f.Day)&&p.Heap.Zip(p.Heap.Skip(1)).All(x=>x.First.Day<=x.Second.Day));  // ↳ Mistlagen in Tagesfolge.
        Check(p.HayIn==p.Stored+p.HayFed+p.HayWaste);  // ↳ Jedes Gramm Heu liegt, wurde gefressen oder aussortiert.
        Check(p.DungMade==p.Herds.Sum(h=>(long)h.Dung)+p.DungField+p.DungMucked);  // ↳ Jedes Gramm Mist liegt im Stall, auf der Weide oder kam auf den Haufen.
        Check(p.HeapIn==p.DungMucked+p.HayWaste&&p.HeapGrams==p.HeapIn-p.HeapOut&&p.HeapOut==(long)p.Compost*Pasture.CompostGrams);  // ↳ Misthaufen bis zum Kompost geschlossen.
        Check(p.Bought-p.Lost-p.Given==p.Animals);  // ↳ Jedes lebende Tier wurde gekauft und weder abgegeben noch verloren.
        Check(p.Yarn==p.Spun*Pasture.YarnPerWool&&p.Curdled==p.Cheese*Pasture.MilkPerCheese&&p.Yogurt==p.Cultured*Pasture.JarsPerLitre&&  // ↳ Garn, Käse und Joghurt im festen Verhältnis.
            p.Spun<=p.Wool&&p.Curdled+p.Cultured<=p.Milk);  // ↳ Nur aus eigener Wolle und Milch, jeder Liter wird höchstens einmal verarbeitet.
        Check(p.Wool<=f.Collection.GetValueOrDefault("wolle")&&p.Milk<=f.Collection.GetValueOrDefault("milch"));  // ↳ Geschoren und gemolken ist höchstens, was der Hof gesammelt hat.
    }  // ↳ Ende von ValidatePasture
}  // ↳ Ende von Valley
