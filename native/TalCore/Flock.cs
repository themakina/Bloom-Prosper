using Bloom;  // ↳ Importiert Bloom
using System.Globalization;  // ↳ Importiert System.Globalization
using System.Text.Json.Serialization;  // ↳ Lässt ungenutzte Stallausstattung aus dem Spielstand weg
using static Bloom.Result;  // ↳ Importiert Bloom.Result

namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

/// <summary>Age is calendar time. Growth advances on provisioned nights only.</summary>
public sealed class Bird  // ↳ Definiert die Klasse Bird
{  // ↳ Beginn von Bird
    public const int Mature = 7;  // ↳ Initialisiert Mature mit 7
    public int Id, Age, Growth, Mother, Father, Streak;  // ↳ Legt Id, Age, Growth, Mother, Father, Streak vom Typ int an
    public bool Male;  // ↳ Legt Male vom Typ bool an
    // BP-051.03 · Rasse nach ihrem Schlüssel in rasse.json. Ohne Eintrag lebt ein Haushuhn im Stall, ältere Spielstände bleiben gleich.
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? Breed;  // ↳ Etwa „vorwerk“ oder „sundheim“, beim Haushuhn leer.
    [JsonIgnore] public HenProfile Profile => Flock.Hen(Breed);  // ↳ Ration, Legetakt und Wesen der Rasse.
    public bool Adult => Growth == Mature;  // ↳ Adult liefert Growth == Mature
    // Nach Lay gelegten Eiern folgen Rest Pausennächte. Streak zählt beide Abschnitte, beim Haushuhn drei Eier und eine Nacht.
    public bool Resting => !Male && Adult && Streak >= Profile.Lay;  // ↳ Eine erwachsene Henne hat ihre Eier dieses Takts gelegt.
    static readonly string[] hens = ["Greta", "Rosi", "Else", "Ida", "Lotte", "Leni", "Dora", "Susi", "Tilda", "Alma"];  // ↳ Initialisiert hens mit ["Greta", "Rosi", "Else", "Ida", "Lotte",…
    static readonly string[] roosters = ["Fritz", "Oskar", "Theo", "Egon", "Max", "Paul", "Konrad", "Frank", "Piet", "Lutz"];  // ↳ Initialisiert roosters mit ["Fritz", "Oskar", "Theo", "Egon", "Max",…
    public string Name => (Male ? roosters : hens)[Id % hens.Length];  // ↳ Name liefert (Male ? roosters : hens)[Id % hens.Length]
}  // ↳ Ende von Bird

public sealed record NestEgg(int Day, int Q, int Mother, int Father)  // ↳ Definiert den Datensatz NestEgg
{  // ↳ Beginn von NestEgg
    public bool Fertile => Father != 0;  // ↳ Fertile liefert Father != 0
}  // ↳ Ende von NestEgg

// BP-051.03 · Hühnerrasse im Stall: Kaufpreis von Henne und Hahn, Futter je Tier in Gramm, Legetakt in Nächten
// sowie Ruhe, Härte und Nässeempfindlichkeit in Punkten. Das Haushuhn ist die Grundrasse, die übrigen kommen aus rasse.json.
public sealed record HenProfile(string Key, string Name, string Short, decimal Price, decimal Male, int Ration, int Lay, int Rest,  // ↳ Schlüssel, Namen, Preise, Ration und Legetakt.
    int Calm, int Hardy, int Wet, string Card);  // ↳ Wesenswerte und Katalogkarte.

/// <summary>Every coop owns a separate ration, nest, and one optional brooding place.</summary>
public sealed class Flock  // ↳ Definiert die Klasse Flock
{  // ↳ Beginn von Flock
    public const int Capacity = 6, NestCapacity = 12, BroodDays = 3;  // ↳ Legt Capacity, NestCapacity, BroodDays vom Typ int an
    public const decimal HenPrice = 26m, RoosterPrice = 20m;  // ↳ Legt HenPrice, RoosterPrice vom Typ decimal an
    // BP-050.04 · Eine Portion Hühnerfutter wiegt 750 g wie im Lager. Der Automat fasst 6 kg in Schritten von 50 g.
    public const int PortionGrams = 750, BinGrams = 6000, FeedStep = 50;  // ↳ Legt Portion, Behälter und Mengenraster in Gramm fest
    // BP-051.03 · Wohlbefinden: Eine Nacht ohne Futter oder Wasser kostet 12 Punkte, ohne Pflege steigt es nur bis 80 %.
    // Hühner und Weidetiere teilen beide Werte, Härte und Ruhe der Rassen verschieben sie.
    public const int LackLoss = 12, PlainCap = 80;  // ↳ Verlust einer Mangelnacht und Grenze ohne Pflege
    // BP-053.03 · Der Tank fasst zwei Kannen. Nach fünf Nächten mit Trinkbetrieb ist die Rinne verschmutzt.
    public const int TankLitres = 24, DirtLimit = 5, WearLimit = 99;  // ↳ Legt Tank, Verschmutzungsgrenze und Zählgrenze fest
    // BP-053.01 · Vier Felder mit je 1 kg Stroh. Jedes Tier hinterlässt 100 g je Nacht, verteilt auf alle Felder.
    public const int Fields = 4, FieldStraw = 1000, DungShare = 25, WetLimit = 6, SoilLimit = 1500;  // ↳ Legt Felder, Stroh, Kot, Nässe und Verschmutzung fest
    public const int DungLimit = 100_000, ManureLimit = 100_000_000;  // ↳ Begrenzt die Zähler im Spielstand
    public const decimal FieldPrice = 1.50m, BedPrice = FieldPrice * Fields;  // ↳ Ein Feld kostet ein Viertel der Neubelegung von 6,00 €
    // BP-051.02 · Eine Glucke wärmt höchstens drei markierte Bruteier.
    public const int ClutchSize = 3;  // ↳ Legt die Größe eines Brutgeleges fest
    public int Id, Feed, Water, Joy = 60;  // ↳ Legt Id, Feed, Water, Joy vom Typ int an
    public int Brood, BroodMother, BroodFather, BroodDay;  // ↳ Legt Brood, BroodMother, BroodFather, BroodDay vom Typ int an
    // BP-051.03 · Rasse des Kükens der Einzelbrut, beim Brutbeginn aus beiden Eltern bestimmt. Leer schlüpft ein Haushuhn.
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? BroodBreed;  // ↳ Nur bei reinrassigen Eltern gesetzt.
    public bool Cared;  // ↳ Legt Cared vom Typ bool an
    public List<Bird> Birds = [];  // ↳ Initialisiert Birds mit []
    public List<NestEgg> Eggs = [];  // ↳ Initialisiert Eggs mit []
    // Ausstattung entsteht erst bei der ersten Nutzung. Ältere Spielstände bleiben dadurch Byte für Byte gleich.
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public CoopFeeder? Feeder;  // ↳ Futterautomat über dem Trog
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public CoopDrinker? Drinker;  // ↳ Tränke mit Tank, die die Rinne speist
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public CoopLitter? Litter;  // ↳ Einstreu der vier Stallfelder und Mist
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public BroodNest? Nest;  // ↳ Brutnest einer Glucke mit markierten Eiern
    // BP-051.03 · Jedes Tier frisst die Ration seiner Rasse. Angefangene Portionen zu 750 g zählen ganz, je Portion
    // ein Liter Wasser. Beim Haushuhn mit 375 g bleibt es bei einer Portion für zwei Tiere wie bisher.
    // Ablehnung ohne genug Hühnerfutter im Lager, beim Füttern von Hand und am Futterautomaten. Verb und Portion folgen der
    // fehlenden Menge (BP-105.06).
    public static string FeedLack(int portions) => $"Es {(portions == 1 ? "fehlt" : "fehlen")} {Measures.Count(portions, "Portion", "Portionen")} Hühnerfutter.";  // ↳ Etwa „Es fehlt 1 Portion Hühnerfutter.“
    public int Need => NeedWithout(0);  // ↳ Portionen Futter und Liter Wasser für die nächste Nacht, Tiernummern beginnen über null
    // Bedarf ohne ein bestimmtes Tier, etwa für die Abgabe: Was danach über dem Bedarf im Trog liegt, entfällt (BP-051.03).
    public int NeedWithout(int id)  // ↳ Eine Schleife ohne Zwischenlisten, weil Fenster und Hofübersicht den Bedarf in jedem Bild lesen
    {  // ↳ Beginn von NeedWithout
        int grams = 0;  // ↳ Summe der Rationen in Gramm
        foreach (var b in Birds) if (b.Id != id) grams += b.Profile.Ration;  // ↳ Küken fressen wie erwachsene Tiere ihrer Rasse
        return (grams + PortionGrams - 1) / PortionGrams;  // ↳ Rundet auf ganze Portionen auf
    }  // ↳ Ende von NeedWithout
    // Wesen des ganzen Stalls: Die unruhigste, empfindlichste und nässeanfälligste Rasse bestimmt die Wirkung (BP-051.03).
    public (int Calm, int Hardy, int Wet) Temper  // ↳ Ruhe hebt die Grenze ohne Pflege, Härte mildert Mangel, Nässe kostet an Regentagen
    {  // ↳ Beginn von Temper
        get  // ↳ Liest alle Tiere einmal
        {  // ↳ Beginn des Lesezugriffs
            if (Birds.Count == 0) return (0, 0, 0);  // ↳ Ein leerer Stall hat kein Wesen
            int calm = 10, hardy = 10, wet = 0;  // ↳ Beginnt an den Grenzen der Katalogwerte
            foreach (var b in Birds)  // ↳ Jedes Tier zählt, auch Küken
            {  // ↳ Beginn der Schleife
                var p = b.Profile;  // ↳ Profil der Rasse
                calm = Math.Min(calm, p.Calm);  // ↳ Die unruhigste Rasse zählt
                hardy = Math.Min(hardy, p.Hardy);  // ↳ Die empfindlichste Rasse zählt
                wet = Math.Max(wet, p.Wet);  // ↳ Die nässeanfälligste Rasse zählt
            }  // ↳ Ende der Schleife
            return (calm, hardy, wet);  // ↳ Liefert die drei Werte
        }  // ↳ Ende des Lesezugriffs
    }  // ↳ Ende von Temper
    // Obergrenze des Wohlbefindens heute: mit Pflege 100, sonst 80 plus die Ruhe der Rassen im Stall.
    public int Cap => Cared ? 100 : PlainCap + Temper.Calm;  // ↳ Gilt für Versorgung, Einstreu und Anzeige gleich
    // Reinrassig schlüpft ein Küken nur, wenn Mutter und Vater im Stall derselben Rasse angehören. Sonst ein Haushuhn.
    internal string? PureBreed(int mother, int father)  // ↳ Liefert die gemeinsame Rasse beider Eltern oder null
    {  // ↳ Beginn von PureBreed
        var m = Birds.Find(b => b.Id == mother);  // ↳ Mutter im Stall
        var d = Birds.Find(b => b.Id == father);  // ↳ Vater im Stall
        return m?.Breed != null && m.Breed == d?.Breed ? m.Breed : null;  // ↳ Gleiche Rasse beider Eltern, sonst Haushuhn
    }  // ↳ Ende von PureBreed

    // Grundrasse ohne Eintrag im Spielstand. Preise, Ration und Legetakt sind die bisherigen Werte des Hühnerstalls.
    public static readonly HenProfile House = new("", "Haushuhn", "Haushuhn", HenPrice, RoosterPrice, 375, 3, 1, 0, 0, 0, "tier.huhn");  // ↳ 375 g, drei Eier und eine Pausennacht
    static HenProfile[]? hens;  // ↳ Wird beim ersten Zugriff aus dem Katalog gebildet
    // Haushuhn und die Hühnerrassen aus rasse.json in der Reihenfolge des Katalogs.
    public static HenProfile[] Hens => hens ??= [House, .. Valley.Library.Breeds.Values.Where(b => b.Species == "huhn")  // ↳ Nur Rassen mit Verweis auf tier.huhn
        .Select(b => new HenProfile(b.Key, b.Name, b.Spec.Short, b.Spec.Price, b.Spec.Male, b.Spec.Ration, b.Spec.Lay, b.Spec.Rest,  // ↳ Übernimmt Preise, Ration und Legetakt
            b.Spec.Calm, b.Spec.Hardy, b.Spec.Wet, b.Card))];  // ↳ Und die Wesenswerte mit Katalogkarte
    public static HenProfile Hen(string? key)  // ↳ Profil zu einem Rassenschlüssel, ohne Schlüssel das Haushuhn
    {  // ↳ Beginn von Hen
        if (key == null) return House;  // ↳ Häufigster Fall ohne Suche
        foreach (var h in Hens) if (key != "" && h.Key == key) return h;  // ↳ Eine Schleife ohne Zwischenobjekte
        throw new InvalidDataException("Unbekannte Hühnerrasse.");  // ↳ Unbekannte Schlüssel lehnt der Spielstand ab
    }  // ↳ Ende von Hen
    public static bool IsHen(string key)  // ↳ Prüft einen Rassenschlüssel für Kauf und Spielstand ohne Ausnahme
    {  // ↳ Beginn von IsHen
        foreach (var h in Hens) if (key != "" && h.Key == key) return true;  // ↳ Das Haushuhn hat keinen Schlüssel
        return false;  // ↳ Unbekannter Schlüssel
    }  // ↳ Ende von IsHen
    public int Clutch => Nest?.Eggs.Count ?? 0;  // ↳ Zahl der Bruteier im Brutnest
    public bool HasSpace => Birds.Count + (Brood > 0 ? 1 : 0) + Clutch < Capacity;  // ↳ Einzelbrut und jedes Brutei halten einen Platz für ihr Küken frei
    public bool CanRemove => Birds.Count == 0 && Eggs.Count == 0 && Brood == 0 && Feed == 0 && Water == 0;  // ↳ CanRemove liefert Birds.Count == 0 && Eggs.Count == 0 &&…
    // Ein Ei taugt zum Brüten, wenn es befruchtet ist und Henne und Hahn erwachsen im Stall leben.
    internal bool Breedable(NestEgg egg) => egg.Fertile  // ↳ Breedable liefert egg.Fertile && beide Eltern im Stall
        && Birds.Any(b => b.Id == egg.Mother && b.Adult && !b.Male)  // ↳ Die Mutter lebt erwachsen in diesem Stall
        && Birds.Any(b => b.Id == egg.Father && b.Adult && b.Male);  // ↳ Der Vater lebt erwachsen in diesem Stall
    internal NestEgg? BreedingEgg => Eggs.LastOrDefault(Breedable);  // ↳ Das jüngste brutfähige Ei im Nest
    public bool CanBreed => Brood == 0 && Nest == null && HasSpace && BreedingEgg != null;  // ↳ Die Einzelbrut braucht ein freies Brutnest
    // Wie viele Eier sich jetzt für das Brutnest markieren lassen: Nestgröße, freie Plätze und brutfähige Eier begrenzen.
    public int Markable => Brood != 0 ? 0 : Math.Min(Math.Min(ClutchSize - Clutch, Capacity - Birds.Count - Clutch), Eggs.Count(Breedable));  // ↳ Markable liefert die kleinste der drei Grenzen
    public bool CanMark => Markable > 0;  // ↳ CanMark liefert Markable > 0
    public bool Broody(int id) => Brood > 0 && BroodMother == id || Nest?.Hen == id;  // ↳ Brütet diese Henne gerade, einzeln oder im Brutnest?
    // Volle Nächte, die Trog und Futterautomat ohne weiteres Füttern decken.
    public int FeedNights => Need == 0 ? 0 : (Feed + (Feeder?.Bin ?? 0) / PortionGrams) / Need;  // ↳ FeedNights zählt ganze Rationen aus Trog und Behälter
    // Volle Nächte, die Rinne und offener Tank ohne weiteres Füllen decken.
    public int WaterNights => Need == 0 ? 0 : (Water + (Drinker is { Shut: false } d ? d.Tank : 0)) / Need;  // ↳ WaterNights zählt ganze Rationen aus Rinne und Tank

    public bool CanGive(int id)  // ↳ Definiert CanGive mit Rückgabetyp bool
    {  // ↳ Beginn von CanGive
        if (Birds.Find(b => b.Id == id) is not { Adult: true } bird || Broody(id)) return false;  // ↳ Brütende Hennen bleiben im Stall
        // A chick still needs a hen even after the incubation slot has cleared.
        return bird.Male || Birds.All(b => b.Adult) || Birds.Any(b => b.Id != id && !b.Male && b.Adult);  // ↳ Liefert bird.Male || Birds.All(b => b.Adult) ||…
    }  // ↳ Ende von CanGive
}  // ↳ Ende von Flock

public sealed partial class Valley  // ↳ Definiert die Klasse Valley
{  // ↳ Beginn von Valley
    public Result Poultry(int siteId, string action, int birdId = 0) =>  // ↳ Bisheriger Stallgang, bei hen_give mit der Nummer des Tiers
        Poultry(siteId, action, birdId == 0 ? "" : birdId.ToString(CultureInfo.InvariantCulture));  // ↳ Gibt die Nummer als Auftragsschlüssel weiter

    // BP-050.04, 051.02, 053.01, 053.03 · Der Schlüssel wählt die Ausstattung, etwa Poultry(stall, "feed", "+1000").
    public Result Poultry(int siteId, string action, string key)  // ↳ Definiert Poultry mit Rückgabetyp Result
    {  // ↳ Beginn von Poultry
        var preview = PoultryCheck(siteId, action, key);  // ↳ Dieselbe Prüfung, die das Stallfenster an seinen Schaltflächen zeigt
        if (!preview.Ok) return preview;  // ↳ Liefert preview, falls !preview.Ok
        var site = By(siteId)!;  // ↳ PoultryCheck hat den eigenen Stall bereits gefunden
        var job = new TaskOrder("hen_" + action, site.Door, site.Id, key);  // ↳ Initialisiert job mit ein neues Objekt vom Typ TaskOrder
        var flock = S.Flocks.Find(f => f.Id == site.Id)!;  // ↳ PoultryCheck hat auch die Herde bereits gefunden
        bool fill = job.Tool == "hen_water" && S.Water.Well > 0 && S.Water.Can < CanWanted(job, flock);  // ↳ Zuerst zum Brunnen, wenn die Kanne für Rinne oder Tank nicht reicht
        var start = Player.Next ?? Player.At;  // ↳ Initialisiert start mit Player.Next oder ersatzweise Player.At
        if (Map.Find(fill ? Well.Door : start, site.Door) == null || fill && Map.Find(start, Well.Door) == null)  // ↳ Meldet die Ablehnung „Kein Zugang zu Stall oder Brunnen.“, falls Map.Find(fill ? Well.Door : start, site…
            return No("Kein Zugang zu Stall oder Brunnen.");  // ↳ Meldet die Ablehnung „Kein Zugang zu Stall oder Brunnen.“
        if (fill) Player.Jobs.Add(new("fill", Well.Door, Well.Id));  // ↳ Ergänzt new("fill", Well.Door, Well.Id) in Player.Jobs, falls fill
        Player.Jobs.Add(job);  // ↳ Ergänzt job in Player.Jobs
        return Yes((CoopGearJob(job) ? GearLabel(job) : Label(job.Tool)) + " vorgemerkt");  // ↳ Nennt bei Ausstattung den genauen Gang
    }  // ↳ Ende von Poultry

    // Prüft einen Stallgang, ohne ihn vorzumerken. Das Stallfenster nennt damit an jeder Schaltfläche den Grund einer Sperre.
    public Result PoultryCheck(int siteId, string action, string key)  // ↳ Definiert PoultryCheck mit Rückgabetyp Result
    {  // ↳ Beginn von PoultryCheck
        if (Player.Jobs.Count != 0) return No("Erst die laufende Arbeit abschließen.");  // ↳ Meldet die Ablehnung „Erst die laufende Arbeit abschließen.“, falls Player.Jobs.Count != 0
        if (By(siteId) is not { Kind: "coop", Owner: 0 } site) return No("Wähle einen eigenen Hühnerstall.");  // ↳ Meldet die Ablehnung „Wähle einen eigenen Hühnerstall.“, falls By(siteId) is not { Kind: "coop", Owner:…
        var job = new TaskOrder("hen_" + action, site.Door, site.Id, key);  // ↳ Initialisiert job mit ein neues Objekt vom Typ TaskOrder
        var flock = S.Flocks.Find(f => f.Id == site.Id);  // ↳ Initialisiert flock mit S.Flocks.Find(f => f.Id == site.Id)
        if (flock == null || !MatchesCoop(job, flock)) return No("Ungültiger Stallauftrag.");  // ↳ Meldet die Ablehnung „Ungültiger Stallauftrag.“, falls flock == null || !MatchesCoop(job, flock…
        var preview = CheckPoultry(job, flock, true);  // ↳ Rechnet wie beim Vormerken mit einem Gang zum Brunnen
        if (!preview.Ok) return preview;  // ↳ Liefert preview, falls !preview.Ok
        return StaffClaim(job.Tool, site, Player.Jobs) is { } claim ? No(claim) : preview;  // ↳ Was das Personal hier schon erledigt, bleibt beim Personal
    }  // ↳ Ende von PoultryCheck

    static bool MatchesCoop(TaskOrder job, Flock flock)  // ↳ Definiert MatchesCoop mit Rückgabetyp bool
    {  // ↳ Beginn von MatchesCoop
        if (job.Q != 0 || job.Units != 0 || job.Buyer != 0) return false;  // ↳ Liefert false, falls job.Q != 0 || job.Units != 0 || job…
        if (job.Tool == "hen_give")  // ↳ Liefert ob es einen Treffer in flock.Birds gibt, falls job.Tool == "hen_give"
            return flock.Birds.Any(b => b.Id.ToString(CultureInfo.InvariantCulture) == job.K);  // ↳ Liefert ob es einen Treffer in flock.Birds gibt
        if (job.Tool is "hen_hen" or "hen_rooster") return job.K == "" || Flock.IsHen(job.K);  // ↳ Haushuhn ohne Schlüssel oder eine Rasse aus rasse.json (BP-051.03)
        if (job.K != "") return GearOrder(job, flock);  // ↳ Ein Schlüssel wählt Futterautomat, Tank, Einstreu oder Brutnest
        return job.K == "" && job.Tool is "hen_hen" or "hen_rooster" or "hen_feed" or "hen_water"  // ↳ Liefert job.K == "" && job.Tool is "hen_hen" or…
            or "hen_care" or "hen_collect" or "hen_breed";  // ↳ Vervollständigt den Rückgabewert von MatchesCoop
    }  // ↳ Ende von MatchesCoop

    // Ein Schlüssel an Fütterung, Tränke, Pflege oder Brut wählt die Stallausstattung. Beim Tierkauf nennt er die Rasse,
    // beim Abgeben die Nummer des Tiers. Beide bleiben im bisherigen Stallgang (BP-051.03).
    static bool CoopGearJob(TaskOrder job) => job.K != "" && job.Tool is not ("hen_give" or "hen_hen" or "hen_rooster");  // ↳ Nur Ausstattung geht an CoopGear.cs

    // Reject forged routes, invalid action keys and duplicates on load. Money can legitimately
    // change in transit (the player may visit the shop), so check prices again on arrival.
    internal bool ValidPoultry(TaskOrder job)  // ↳ Definiert ValidPoultry mit Rückgabetyp bool
    {  // ↳ Beginn von ValidPoultry
        if (By(job.Id) is not { Kind: "coop", Owner: 0 } site || site.Door != job.Goal ||  // ↳ Liefert false, falls By(job.Id) is not { Kind: "coop", Owner:…
            S.Flocks.Find(f => f.Id == site.Id) is not { } flock || !MatchesCoop(job, flock)) return false;  // ↳ Ruft S.Flocks.Find mit f => f.Id == site.Id auf
        if (Player.Jobs.Count(j => j.Tool.StartsWith("hen_", StringComparison.Ordinal)) != 1) return false;  // ↳ Liefert false, falls Player.Jobs.Count(j => j.Tool.StartsWith…
        int index = Player.Jobs.IndexOf(job);  // ↳ Initialisiert index mit Player.Jobs.IndexOf(job)
        bool refill = index == 1 && job.Tool == "hen_water"  // ↳ Initialisiert refill mit index == 1 && job.Tool == "hen_water" &&…
            && Player.Jobs[0] == new TaskOrder("fill", Well.Door, Well.Id);  // ↳ Ergänzt den Wert für refill
        bool another = index == 1 && job.Tool == "hen_collect" && Player.Jobs[0].Tool == "deliver";  // ↳ Initialisiert another mit index == 1 && job.Tool == "hen_collect" &&…
        return (index == 0 || refill || another) && CheckPoultry(job, flock, refill, requireMoney: false).Ok;  // ↳ Liefert (index == 0 || refill || another) &&…
    }  // ↳ Ende von ValidPoultry

    Result CheckPoultry(TaskOrder job, Flock f, bool mayRefill, bool requireMoney = true)  // ↳ Definiert CheckPoultry mit Rückgabetyp Result
    {  // ↳ Beginn von CheckPoultry
        if (CoopGearJob(job)) return CheckGear(job, f, mayRefill, requireMoney);  // ↳ Ausstattung hat eigene Regeln in CoopGear.cs
        switch (job.Tool)  // ↳ Wählt den Fall für job.Tool
        {  // ↳ Beginn von Fallunterscheidung für job.Tool
            case "hen_hen":  // ↳ Behandelt den Wert "hen_hen"
            case "hen_rooster":  // ↳ Behandelt den Wert "hen_rooster"
                if (!f.HasSpace) return No("Der Stall ist voll. Ein Brutei belegt schon einen Platz.");  // ↳ Meldet die Ablehnung „Der Stall ist voll. Ein Brutei belegt schon einen Platz.“, falls !f.HasSpace
                bool male = job.Tool == "hen_rooster";  // ↳ Initialisiert male mit job.Tool == "hen_rooster"
                if (male && f.Birds.Any(b => b.Male && b.Adult)) return No("Hier lebt bereits ein Hahn.");  // ↳ Meldet die Ablehnung „Hier lebt bereits ein Hahn.“, falls male && f.Birds.Any(b => b.Male && b…
                var breed = Flock.Hen(job.K == "" ? null : job.K);  // ↳ Haushuhn oder die gewählte Rasse, MatchesCoop hat den Schlüssel geprüft
                decimal price = male ? breed.Male : breed.Price;  // ↳ Hahn oder Henne zum Preis der Rasse
                if (requireMoney && F.Money < price) return No($"Für den Tierkauf fehlen {Euro.Show(price - F.Money)}.");  // ↳ Ruft No auf, falls requireMoney && F.Money < price
                break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
            case "hen_feed":  // ↳ Behandelt den Wert "hen_feed"
                int feed = f.Need - f.Feed;  // ↳ Initialisiert feed mit f.Need - f.Feed
                if (feed <= 0) return No(f.Need == 0 ? "Der Stall steht leer." : "Der Trog reicht für heute.");  // ↳ Ruft No auf, falls feed <= 0
                if (F.Items["wheat"] < feed) return No(Flock.FeedLack(feed - F.Items["wheat"]));  // ↳ Zu wenig Futter im Lager, eine Portion in der Einzahl.
                break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
            case "hen_water":  // ↳ Behandelt den Wert "hen_water"
                int water = f.Need - f.Water;  // ↳ Initialisiert water mit f.Need - f.Water
                if (water <= 0) return No(f.Need == 0 ? "Der Stall steht leer." : "Die Tränke reicht für heute.");  // ↳ Ruft No auf, falls water <= 0
                if (f.Drinker is { Shut: true })  // ↳ Während der Reinigung bleibt die Rinne leer (BP-053.03)
                    return No("Der Zulauf ist zur Reinigung gesperrt. Öffne ihn, damit die Hühner wieder trinken können.");  // ↳ Nennt den Weg zurück zur Versorgung
                if (S.Water.Can + (mayRefill ? S.Water.Well : 0) < water)  // ↳ Ruft No auf, falls S.Water.Can + (mayRefill ? S.Water.Well…
                    return No($"Die Tränke braucht noch {water} l. Der Brunnen füllt sich über Nacht.");  // ↳ Ruft No auf
                break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
            case "hen_care":  // ↳ Behandelt den Wert "hen_care"
                if (f.Birds.Count == 0 || f.Cared) return No(f.Cared ? "Heute schon gepflegt." : "Der Stall steht leer.");  // ↳ Ruft No auf, falls f.Birds.Count == 0 || f.Cared
                break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
            case "hen_collect":  // ↳ Behandelt den Wert "hen_collect"
                if (f.Eggs.Count == 0) return No("Das Nest ist leer.");  // ↳ Meldet die Ablehnung „Das Nest ist leer.“, falls f.Eggs.Count == 0
                if (f.Eggs.Count > Capacity - Stock) return No("Erst Platz für die Eier im Lager schaffen.");  // ↳ Meldet die Ablehnung „Erst Platz für die Eier im Lager schaffen.“, falls f.Eggs.Count > Capacity - Stock
                break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
            case "hen_breed":  // ↳ Behandelt den Wert "hen_breed"
                if (f.Brood != 0) return No("Eine Henne brütet bereits.");  // ↳ Meldet die Ablehnung „Eine Henne brütet bereits.“, falls f.Brood != 0
                if (f.Nest != null) return No("Im Brutnest wird schon gebrütet. Weitere Bruteier markierst du unter Ausstattung.");  // ↳ Einzelbrut und Brutnest schließen sich aus
                if (!f.HasSpace) return No("Für ein Küken fehlt der Platz.");  // ↳ Meldet die Ablehnung „Für ein Küken fehlt der Platz.“, falls !f.HasSpace
                if (!f.CanBreed) return No("Du brauchst ein befruchtetes Ei von Henne und Hahn dieses Stalls.");  // ↳ Ruft No auf, falls !f.CanBreed
                break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
            case "hen_give":  // ↳ Behandelt den Wert "hen_give"
                if (!f.CanGive(int.Parse(job.K, CultureInfo.InvariantCulture)))  // ↳ Meldet die Ablehnung „Jungtiere und benötigte Glucken bleiben im Stall.“, falls !f.CanGive(int.Parse(job.K, CultureInfo…
                    return No("Jungtiere und benötigte Glucken bleiben im Stall.");  // ↳ Meldet die Ablehnung „Jungtiere und benötigte Glucken bleiben im Stall.“
                break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
            default:  // ↳ Behandelt alle übrigen Werte
                return No("Unbekannte Stallarbeit.");  // ↳ Meldet die Ablehnung „Unbekannte Stallarbeit.“
        }  // ↳ Ende von Fallunterscheidung für job.Tool
        return Yes("");  // ↳ Ruft Yes mit "" auf
    }  // ↳ Ende von CheckPoultry

    // Employees keep the stable supplied. Buying, giving away and breeding stay decisions of the owner.
    internal static bool CoopJob(string tool) => tool is "hen_water" or "hen_feed" or "hen_care" or "hen_collect";  // ↳ CoopJob liefert tool is "hen_water" or "hen_feed" or…
    // While a brood is possible, employees leave the newest fertile egg in the nest for the owner.
    // Bruteier im Brutnest zählen nie mit (BP-051.02). Solange die Glucke noch Eier aufnehmen kann, bleibt eines liegen.
    internal static int StaffEggs(Flock f) => f.Eggs.Count - (f.CanMark ? 1 : 0);  // ↳ StaffEggs liefert f.Eggs.Count - (f.CanMark ? 1 : 0)
    bool ValidStaffPoultry(Agent actor, TaskOrder job) => CoopJob(job.Tool) && job.K == "" && actor.At == job.Goal &&  // ↳ Angestellte versorgen Trog und Rinne, die Ausstattung bleibt beim Hof
        By(job.Id) is { Kind: "coop", Owner: 0 } site && site.Door == job.Goal &&  // ↳ Ruft By mit job.Id auf
        S.Flocks.Find(f => f.Id == site.Id) is { } flock && MatchesCoop(job, flock);  // ↳ Ruft S.Flocks.Find mit f => f.Id == site.Id auf

    internal Result DoPoultry(Agent actor, TaskOrder job)  // ↳ Definiert DoPoultry mit Rückgabetyp Result
    {  // ↳ Beginn von DoPoultry
        var hand = actor == Player ? null : S.Staff?.Crew.Find(w => w.Body == actor);  // ↳ Initialisiert hand mit je nach actor == Player entweder null oder S.Staff?.Crew…
        if (hand == null ? actor != Player || Player.At != job.Goal || !ValidPoultry(job) : !ValidStaffPoultry(actor, job))  // ↳ Meldet die Ablehnung „Stallauftrag nicht mehr möglich.“, falls hand == null ? actor != Player || Player…
            return No("Stallauftrag nicht mehr möglich.");  // ↳ Meldet die Ablehnung „Stallauftrag nicht mehr möglich.“
        var f = S.Flocks.Single(x => x.Id == job.Id);  // ↳ Initialisiert f mit den eindeutigen Treffer aus S.Flocks
        var check = CheckPoultry(job, f, false);  // ↳ Initialisiert check mit CheckPoultry(job, f, false)
        if (!check.Ok) return check;  // ↳ Liefert check, falls !check.Ok
        if (CoopGearJob(job)) return DoGear(job, f);  // ↳ Ausstattung führt CoopGear.cs aus
        switch (job.Tool)  // ↳ Wählt den Fall für job.Tool
        {  // ↳ Beginn von Fallunterscheidung für job.Tool
            case "hen_hen":  // ↳ Behandelt den Wert "hen_hen"
            case "hen_rooster":  // ↳ Behandelt den Wert "hen_rooster"
                bool male = job.Tool == "hen_rooster";  // ↳ Initialisiert male mit job.Tool == "hen_rooster"
                var breed = Flock.Hen(job.K == "" ? null : job.K);  // ↳ Haushuhn oder die gewählte Rasse (BP-051.03)
                decimal price = male ? breed.Male : breed.Price;  // ↳ Hahn oder Henne zum Preis der Rasse
                Pay("Tierkauf", price);  // ↳ Bucht wie bisher als Anlage „Tierkauf“
                var bird = new Bird { Id = F.Next++, Age = Bird.Mature, Growth = Bird.Mature, Male = male, Breed = job.K == "" ? null : job.K };  // ↳ Ein erwachsenes Tier der Rasse
                f.Birds.Add(bird);  // ↳ Ergänzt bird in f.Birds
                RefillTrough(f);  // ↳ Automat und offener Tank decken sofort den höheren Bedarf
                return Yes(bird.Breed == null ? $"{bird.Name} ist eingezogen   ·   −{Euro.Show(price)}" :  // ↳ Haushuhn wie bisher
                    $"{bird.Name} ist eingezogen   ·   {breed.Name}   ·   −{Euro.Show(price)}");  // ↳ Rassetiere nennen ihre Rasse
            case "hen_feed":  // ↳ Behandelt den Wert "hen_feed"
                int portions = f.Need - f.Feed;  // ↳ Initialisiert portions mit f.Need - f.Feed
                F.Items["wheat"] -= portions;  // ↳ Zieht portions von F.Items["wheat"] ab
                f.Feed += portions;  // ↳ Ergänzt f.Feed um portions
                return Yes(portions == 1 ? "Eine Portion Futter im Trog." : $"{portions} Portionen Futter im Trog.");  // ↳ Ruft Yes auf
            case "hen_water":  // ↳ Behandelt den Wert "hen_water"
                int litres = f.Need - f.Water;  // ↳ Initialisiert litres mit f.Need - f.Water
                S.Water.Consume(litres);  // ↳ Ruft S.Water.Consume mit litres auf
                f.Water += litres;  // ↳ Ergänzt f.Water um litres
                return Yes($"Tränke aufgefüllt   ·   {litres} l");  // ↳ Ruft Yes auf
            case "hen_care":  // ↳ Behandelt den Wert "hen_care"
                f.Joy = Math.Min(100, f.Joy + CareJoy(hand == null));  // ↳ Eigene Pflege mit der Ruhigen Hand hebt um 12, sonst wie bisher um 8 (BP-094.07).
                f.Cared = true;  // ↳ Setzt f.Cared auf true
                return Yes($"Hühner gepflegt   ·   Wohlbefinden {f.Joy} %");  // ↳ Ruft Yes auf
            case "hen_breed":  // ↳ Behandelt den Wert "hen_breed"
                var egg = f.BreedingEgg!;  // ↳ Initialisiert egg mit f.BreedingEgg!
                f.Eggs.Remove(egg);  // ↳ Entfernt egg aus f.Eggs
                f.Brood = Flock.BroodDays;  // ↳ Setzt f.Brood auf Flock.BroodDays
                f.BroodMother = egg.Mother;  // ↳ Setzt f.BroodMother auf egg.Mother
                f.BroodFather = egg.Father;  // ↳ Setzt f.BroodFather auf egg.Father
                f.BroodDay = egg.Day;  // ↳ Setzt f.BroodDay auf egg.Day
                f.BroodBreed = f.PureBreed(egg.Mother, egg.Father);  // ↳ Beide Eltern leben noch im Stall, ihre Rasse gilt für das Küken (BP-051.03)
                return Yes("Brut begonnen. Das Küken schlüpft nach drei versorgten Nächten.");  // ↳ Ruft Yes auf
            case "hen_collect":  // ↳ Behandelt den Wert "hen_collect"
                var keep = hand != null && f.CanMark ? f.BreedingEgg : null;  // ↳ Angestellte lassen das jüngste Brutei liegen, solange es noch ins Brutnest passt
                int count = hand == null ? Math.Min(LoadLimit, f.Eggs.Count)  // ↳ Initialisiert count mit je nach hand == null entweder Math.Min… oder Math.Min…
                    : Math.Min(StaffLimit(hand) - LoadUnits(hand), StaffEggs(f));  // ↳ Ergänzt den Wert für count
                if (count <= 0) return No(StaffEggs(f) <= 0 ? "Das Brutei bleibt im Nest." : "Die Erntekiste ist voll.");  // ↳ Ruft No auf, falls count <= 0
                // An egg is known by its hen and its day, so the kept one is never taken by mistake.
                var taken = f.Eggs.Where(e => e != keep).Take(count).ToList();  // ↳ Initialisiert taken mit eine Liste aus f.Eggs.Where(e => e != keep).Take(count)
                foreach (var e in taken)  // ↳ Verarbeitet jedes e aus taken
                {  // ↳ Beginn von Schleife über taken
                    (F.Free(true) > 0 ? F.Bag : F.House)["egg"][e.Q]++;  // ↳ Erhöht (F.Free(true) > 0 ? F.Bag : F.House)["egg"… um eins
                    F.Log.Grades[e.Q]++;  // ↳ Erhöht F.Log.Grades[e.Q] um eins
                    // Preserve laying date and quality. Waiting until the last day to collect
                    // does not reset shelf life, and nest eggs are never counted as stock.
                    S.Lots.Add(new(F.Next++, "egg", e.Q, 1, e.Day, e.Day + ShelfLife("egg") - 1){Source=job.Id});  // ↳ Ergänzt new(F.Next++, "egg", e.Q, 1, e… in S.Lots
                }  // ↳ Ende von Schleife über taken
                F.Log.Harvest["egg"] = F.Log.Harvest.GetValueOrDefault("egg") + count;  // ↳ Setzt F.Log.Harvest["egg"] auf F.Log.Harvest.GetValueOrDefault("egg") +…
                F.Collection["egg"] = F.Collection.GetValueOrDefault("egg") + count;  // ↳ Setzt F.Collection["egg"] auf F.Collection.GetValueOrDefault("egg") +…
                F.Stats["eggs"] += count;  // ↳ Ergänzt F.Stats["eggs"] um count
                f.Eggs.RemoveAll(taken.Contains);  // ↳ Ruft f.Eggs.RemoveAll mit taken.Contains auf
                return Yes(count == 1 ? "Ein Ei eingesammelt." : $"{count} Eier eingesammelt.");  // ↳ Ruft Yes mit count == 1 ? "Ein Ei… auf
            case "hen_give":  // ↳ Behandelt den Wert "hen_give"
                var leaving = f.Birds.Single(x => x.Id == int.Parse(job.K, CultureInfo.InvariantCulture));  // ↳ Initialisiert leaving mit den eindeutigen Treffer aus f.Birds
                f.Birds.Remove(leaving);  // ↳ Entfernt leaving aus f.Birds
                f.Feed = Math.Min(f.Feed, f.Need);  // ↳ Setzt f.Feed auf den kleineren Wert aus (f.Feed, f.Need)
                f.Water = Math.Min(f.Water, f.Need);  // ↳ Setzt f.Water auf den kleineren Wert aus (f.Water, f.Need)
                if (f.Birds.Count == 0) { f.Cared = false; f.Joy = 60; }  // ↳ Führt den Zweig aus, wenn f.Birds.Count == 0
                return Yes($"{leaving.Name} hat auf einem Nachbarhof ein neues Zuhause.");  // ↳ Ruft Yes auf
            default:  // ↳ Behandelt alle übrigen Werte
                return No("Unbekannte Stallarbeit.");  // ↳ Meldet die Ablehnung „Unbekannte Stallarbeit.“
        }  // ↳ Ende von Fallunterscheidung für job.Tool
    }  // ↳ Ende von DoPoultry

    // Deterministic at incubation time. Further purchases and loading do not reroll a chick.
    static bool MaleChick(uint seed, Flock flock) => MaleChick(seed, flock.BroodDay, flock.BroodMother, flock.BroodFather);  // ↳ Einzelbrut nutzt Legetag und Eltern ihres Eis

    // Jedes Brutei im Brutnest bekommt so dasselbe Geschlecht wie bei der Einzelbrut desselben Eis.
    static bool MaleChick(uint seed, int day, int mother, int father)  // ↳ Definiert MaleChick mit Rückgabetyp bool
    {  // ↳ Beginn von MaleChick
        uint bits = unchecked(seed ^ (uint)day * 0x9e3779b9u ^  // ↳ Mischt Saat und Legetag
            (uint)mother * 0x85ebca6bu ^ (uint)father * 0xc2b2ae35u);  // ↳ Und die Nummern beider Eltern
        bits ^= bits >> 16;  // ↳ Aktualisiert bits über ^= mit bits >> 16
        bits = unchecked(bits * 0x7feb352du);  // ↳ Setzt bits auf unchecked(bits * 0x7feb352du)
        return (bits & 0x80000000u) != 0;  // ↳ Liefert (bits & 0x80000000u) != 0
    }  // ↳ Ende von MaleChick

    // weather ist das Wetter des endenden Tages. Regen und Schnee machen den Auslauf nass (BP-051.03).
    internal void FlockNight(Report report, string weather)  // ↳ Definiert die Aktion FlockNight
    {  // ↳ Beginn von FlockNight
        int lost = 0, missing = 0, chicks = 0, crowded = 0, dirty = 0, soaked = 0;  // ↳ Legt die Zähler für die Hofpost der Nacht an
        bool wet = weather is "rain" or "snow";  // ↳ Nasser Auslauf drückt nässeempfindliche Rassen
        var log = report.Log;  // ↳ Initialisiert log mit report.Log
        log.Eggs = 0;  // ↳ Setzt log.Eggs auf 0
        foreach (var f in S.Flocks)  // ↳ Verarbeitet jedes f aus S.Flocks
        {  // ↳ Beginn von Schleife über S.Flocks
            lost += f.Eggs.RemoveAll(egg => egg.Day + ShelfLife("egg") <= F.Day);  // ↳ Ergänzt lost um f.Eggs.RemoveAll(egg => egg…
            if (f.Birds.Count == 0) continue;  // ↳ Wechselt zum nächsten Durchlauf, falls f.Birds.Count == 0
            bool supplied = f.Feed == f.Need && f.Water == f.Need;  // ↳ Initialisiert supplied mit f.Feed == f.Need && f.Water == f.Need
            bool drank = f.Water > 0;  // ↳ Aus der Rinne getrunken wird nur, wenn Wasser darin stand
            if (!supplied) missing++;  // ↳ Erhöht missing um eins, falls !supplied
            // Rations delivered during the day are consumed even if the other resource ran out.
            f.Feed = f.Water = 0;  // ↳ Setzt f.Feed auf f.Water = 0
            var temper = f.Temper;  // ↳ Wesen der Rassen im Stall (BP-051.03), beim Haushuhn überall null
            int cap = f.Cap;  // ↳ Mit Pflege 100, sonst 80 plus Ruhe
            if (!supplied) f.Joy = Math.Max(0, f.Joy - (Flock.LackLoss - temper.Hardy));  // ↳ Mangel kostet 12 Punkte, harte Rassen verlieren weniger
            else if (!f.Cared && f.Joy > cap) f.Joy = Math.Max(cap, f.Joy - 2);  // ↳ Ohne Pflege sinkt hohes Wohlbefinden langsam bis zur Grenze
            else f.Joy = Math.Min(cap, f.Joy + 4);  // ↳ Versorgt steigt es bis zur Grenze
            if (wet) f.Joy = Math.Max(0, f.Joy - temper.Wet);  // ↳ Nasser Auslauf an Regen- und Schneetagen
            var gear = GearNight(f, supplied, drank);  // ↳ Rinne und Einstreu wirken vor dem Legen auf das Wohlbefinden
            if (gear.Dirty) dirty++;  // ↳ Zählt Ställe mit verschmutzter Rinne
            if (gear.Soaked) soaked++;  // ↳ Zählt Ställe mit nasser Einstreu
            f.Cared = false;  // ↳ Setzt f.Cared auf false
            int father = f.Birds.FirstOrDefault(b => b.Adult && b.Male)?.Id ?? 0;  // ↳ Initialisiert father mit f.Birds.FirstOrDefau… oder ersatzweise 0
            foreach (var bird in f.Birds)  // ↳ Verarbeitet jedes bird aus f.Birds
            {  // ↳ Beginn von Schleife über f.Birds
                bird.Age++;  // ↳ Erhöht bird.Age um eins
                if (!bird.Adult)  // ↳ Führt den Zweig aus, wenn !bird.Adult
                {  // ↳ Beginn von Bedingung !bird.Adult
                    if (supplied) bird.Growth++;  // ↳ Erhöht bird.Growth um eins, falls supplied
                    continue;  // ↳ Wechselt zum nächsten Durchlauf
                }  // ↳ Ende von Bedingung !bird.Adult
                if (bird.Male || bird.Id == f.BroodMother || bird.Id == f.Nest?.Hen) continue;  // ↳ Hähne und brütende Hennen legen nicht
                if (bird.Resting)  // ↳ Pausennacht nach den Eiern dieses Takts
                {  // ↳ Beginn der Pause
                    var profile = bird.Profile;  // ↳ Legetakt der Rasse
                    if (++bird.Streak >= profile.Lay + profile.Rest) bird.Streak = 0;  // ↳ Nach der letzten Pausennacht beginnt ein neuer Takt
                    continue;  // ↳ In der Pause legt die Henne nicht
                }  // ↳ Ende der Pause
                if (!supplied || f.Joy < 30 || f.Eggs.Count >= Flock.NestCapacity) continue;  // ↳ Wechselt zum nächsten Durchlauf, falls !supplied || f.Joy < 30 || f.Eggs.Count…
                f.Eggs.Add(new(F.Day, f.Joy >= 85 ? 2 : f.Joy >= 50 ? 1 : 0, bird.Id, father));  // ↳ Ergänzt new(F.Day, f.Joy >= 85 ? 2 : f… in f.Eggs
                log.Eggs++;  // ↳ Erhöht log.Eggs um eins
                bird.Streak++;  // ↳ Erhöht bird.Streak um eins
            }  // ↳ Ende von Schleife über f.Birds
            if (f.Eggs.Count == Flock.NestCapacity) crowded++;  // ↳ Erhöht crowded um eins, falls f.Eggs.Count == Flock.NestCapacity
            if (f.Brood > 0 && supplied && --f.Brood == 0)  // ↳ Führt den Zweig aus, wenn f.Brood > 0 && supplied && --f.Brood ==…
            {  // ↳ Beginn von Bedingung f.Brood > 0 && supplied && --f…
                f.Birds.Add(new Bird { Id = F.Next++, Male = MaleChick(S.Seed, f),  // ↳ Ergänzt new Bird { Id = F.Next++, Male =… in f.Birds
                    Mother = f.BroodMother, Father = f.BroodFather, Breed = f.BroodBreed });  // ↳ Mit den Eltern und der beim Brutbeginn bestimmten Rasse
                f.BroodMother = f.BroodFather = f.BroodDay = 0;  // ↳ Setzt f.BroodMother auf f.BroodFather = f.BroodDay = 0
                f.BroodBreed = null;  // ↳ Die Einzelbrut ist beendet
                chicks++;  // ↳ Erhöht chicks um eins
            }  // ↳ Ende von Bedingung f.Brood > 0 && supplied && --f…
            chicks += HatchNest(f, supplied);  // ↳ Bruteier im Brutnest zählen ihre eigenen Nächte (BP-051.02)
            RefillTrough(f);  // ↳ Automat und offener Tank füllen Trog und Rinne für den neuen Tag
        }  // ↳ Ende von Schleife über S.Flocks
        if (log.Eggs > 0) log.Events.Add(log.Eggs == 1 ? "Ein frisches Ei liegt im Nest." : $"{log.Eggs} Eier neu im Nest.");  // ↳ Ergänzt log.Eggs == 1 ? "Ein frisches Ei… in log.Events, falls log.Eggs > 0
        if (lost > 0) { S.Spoiled += lost; log.Events.Add($"Im Nest verdorben   ·   {lost}"); }  // ↳ Führt den Zweig aus, wenn lost > 0
        if (missing > 0) log.Events.Add($"Ställe mit Futter- oder Wassermangel   ·   {missing}");  // ↳ Ergänzt $"Ställe mit Futter- oder… in log.Events, falls missing > 0
        if (crowded > 0) log.Events.Add($"Volle Nester   ·   {crowded}");  // ↳ Ergänzt $"Volle Nester · {crowded}" in log.Events, falls crowded > 0
        if (dirty > 0) log.Events.Add($"Verschmutzte Tränkrinnen   ·   {dirty}");  // ↳ Meldet Ställe, deren Rinne gereinigt werden muss
        if (soaked > 0) log.Events.Add($"Nasse Einstreu unter der Tränke   ·   {soaked}");  // ↳ Meldet Ställe, deren Stelle unter der Tränke durchnässt ist
        if (chicks > 0) log.Events.Add(chicks == 1 ? "Ein Küken ist geschlüpft." : $"{chicks} Küken sind geschlüpft.");  // ↳ Ergänzt chicks == 1 ? "Ein Küken ist… in log.Events, falls chicks > 0
    }  // ↳ Ende von FlockNight

    internal static void ValidateFlocks(State s, HashSet<int> ids)  // ↳ Definiert die Aktion ValidateFlocks
    {  // ↳ Beginn von ValidateFlocks
        static void Check(bool ok)  // ↳ Definiert die lokale Funktion Check
        {  // ↳ Beginn von Check
            if (!ok) throw new InvalidDataException("Ungültiger Hühnerbestand.");  // ↳ Lehnt die Eingabe mit InvalidDataException ab, falls !ok
        }  // ↳ Ende von Check
        int day = s.Farm.Day;  // ↳ Initialisiert day mit s.Farm.Day
        var coops = s.Sites.Where(b => b.Kind == "coop" && b.Owner == 0).Select(b => b.Id).ToHashSet();  // ↳ Initialisiert coops mit s.Sites.Where(b => b.Kind == "coop" && b…
        Check(s.Flocks.Count == coops.Count);  // ↳ Prüft s.Flocks.Count == coops.Count
        // Retired animals can still be ancestors and have eggs in the nest. An ID may
        // never simultaneously refer to a different coop, sex, or unrelated object.
        var known = new Dictionary<int, (int Coop, bool Male)>();  // ↳ Initialisiert known mit ein neues Objekt vom Typ Dictionary<int, (int Coop, bool Male)>
        void Identify(Flock f, int id, bool male)  // ↳ Definiert die lokale Funktion Identify
        {  // ↳ Beginn von Identify
            if (known.TryGetValue(id, out var previous)) Check(previous == (f.Id, male));  // ↳ Prüft previous == (f.Id, male), falls known.TryGetValue(id, out var previous)
            else  // ↳ Führt den Alternativzweig aus
            {  // ↳ Beginn von Alternativzweig
                Check(id > f.Id && id < s.Farm.Next && !ids.Contains(id));  // ↳ Prüft id > f.Id && id < s.Farm.Next &&…
                known.Add(id, (f.Id, male));  // ↳ Ergänzt id in known
            }  // ↳ Ende von Alternativzweig
        }  // ↳ Ende von Identify
        void Parent(Flock f, int id, bool male, int latestDayLaid)  // ↳ Definiert die lokale Funktion Parent
        {  // ↳ Beginn von Parent
            Identify(f, id, male);  // ↳ Ruft Identify auf
            var bird = f.Birds.Find(x => x.Id == id);  // ↳ Initialisiert bird mit f.Birds.Find(x => x.Id == id)
            if (bird != null) Check(bird.Adult && bird.Age - (day - latestDayLaid) > Bird.Mature);  // ↳ Prüft bird.Adult && bird.Age - (day -…, falls bird != null
        }  // ↳ Ende von Parent
        // BP-051.03 · Ein Küken ist nur reinrassig, wenn beide Eltern derselben Rasse angehören. Leben beide Eltern noch im
        // Stall, muss die Rasse des Kükens, der Einzelbrut oder des Bruteis dazu passen. Abgegebene Eltern lassen sich nicht vergleichen.
        void Pure(Flock f, string? breed, int mother, int father)  // ↳ Prüft die Rasse eines Nachkommen gegen seine Eltern
        {  // ↳ Beginn von Pure
            var m = f.Birds.Find(x => x.Id == mother);  // ↳ Mutter, falls sie noch im Stall lebt
            var d = f.Birds.Find(x => x.Id == father);  // ↳ Vater, falls er noch im Stall lebt
            Check(breed == null ? m?.Breed == null || m.Breed != d?.Breed :  // ↳ Ohne Rasse dürfen nicht beide Eltern gleichrassig im Stall leben
                Flock.IsHen(breed) && (m == null || m.Breed == breed) && (d == null || d.Breed == breed));  // ↳ Mit Rasse gehören vorhandene Eltern derselben Rasse an
        }  // ↳ Ende von Pure
        foreach (var f in s.Flocks)  // ↳ Verarbeitet jedes f aus s.Flocks
        {  // ↳ Beginn von Schleife über s.Flocks
            Check(coops.Remove(f.Id) && f.Birds.Count + (f.Brood > 0 ? 1 : 0) + f.Clutch <= Flock.Capacity && ValidGear(f));  // ↳ Jedes Brutei hält einen Platz frei, die Ausstattung bleibt in ihren Grenzen
            Check(f.Birds.All(b => b.Breed == null || Flock.IsHen(b.Breed)));  // ↳ Nur bekannte Rassen, bevor Bedarf und Legetakt sie lesen (BP-051.03)
            Check(f.Eggs.Count <= Flock.NestCapacity && f.Joy is >= 0 and <= 100 && f.Brood is >= 0 and <= Flock.BroodDays);  // ↳ Prüft f.Eggs.Count <= Flock…
            Check(f.Feed >= 0 && f.Feed <= f.Need && f.Water >= 0 && f.Water <= f.Need &&  // ↳ Prüft f.Feed >= 0 && f.Feed <= f.Need…
                (f.Birds.Count > 0 || !f.Cared && f.Joy == 60));  // ↳ Ergänzt die Argumente von Check
            foreach (var b in f.Birds)  // ↳ Verarbeitet jedes b aus f.Birds
            {  // ↳ Beginn von Schleife über f.Birds
                Identify(f, b.Id, b.Male);  // ↳ Ruft Identify auf
                Check(ids.Add(b.Id) && b.Age >= b.Growth &&  // ↳ Prüft ids.Add(b.Id) && b.Age >= b…
                    b.Age < day + Bird.Mature && b.Growth is >= 0 and <= Bird.Mature &&  // ↳ Verknüpft die Teilausdrücke mit <
                    b.Streak >= 0 && b.Streak < b.Profile.Lay + b.Profile.Rest && (b.Streak == 0 || b.Adult && !b.Male));  // ↳ Streak bleibt im Legetakt der Rasse, beim Haushuhn 0 bis 3
                if (b.Mother == 0 && b.Father == 0) Check(b.Adult);  // ↳ Prüft b.Adult, falls b.Mother == 0 && b.Father == 0
                else  // ↳ Führt den Alternativzweig aus
                {  // ↳ Beginn von Alternativzweig
                    int latestDayLaid = day - b.Age - Flock.BroodDays;  // ↳ Initialisiert latestDayLaid mit day - b.Age - Flock.BroodDays
                    Check(b.Mother < b.Id && b.Father < b.Id && latestDayLaid > 1);  // ↳ Prüft b.Mother < b.Id && b.Father < b…
                    Parent(f, b.Mother, false, latestDayLaid);  // ↳ Ruft Parent auf
                    Parent(f, b.Father, true, latestDayLaid);  // ↳ Ruft Parent auf
                    Pure(f, b.Breed, b.Mother, b.Father);  // ↳ Rasse des geschlüpften Tiers passt zu den Eltern
                }  // ↳ Ende von Alternativzweig
                Check(b.Adult || f.Birds.Any(h => h.Adult && !h.Male));  // ↳ Prüft b.Adult || f.Birds.Any(h => h…
            }  // ↳ Ende von Schleife über f.Birds
            if (f.Brood == 0) Check(f.BroodMother == 0 && f.BroodFather == 0 && f.BroodDay == 0 && f.BroodBreed == null);  // ↳ Ohne Einzelbrut keine Eltern, kein Legetag und keine Rasse
            else  // ↳ Führt den Alternativzweig aus
            {  // ↳ Beginn von Alternativzweig
                Check(f.BroodDay > 1 && f.BroodDay + (long)Flock.BroodDays - f.Brood <= day &&  // ↳ Prüft f.BroodDay > 1 && f.BroodDay +…
                    f.Birds.Any(b => b.Id == f.BroodMother));  // ↳ Ruft f.Birds.Any auf
                Parent(f, f.BroodMother, false, f.BroodDay);  // ↳ Ruft Parent auf
                Parent(f, f.BroodFather, true, f.BroodDay);  // ↳ Ruft Parent auf
                Pure(f, f.BroodBreed, f.BroodMother, f.BroodFather);  // ↳ Rasse der Einzelbrut passt zu den Eltern
            }  // ↳ Ende von Alternativzweig
            var dates = new HashSet<(int, int)>();  // ↳ Initialisiert dates mit ein neues Objekt vom Typ HashSet<(int, int)>
            if (f.Brood > 0) dates.Add((f.BroodMother, f.BroodDay));  // ↳ Ergänzt (f.BroodMother, f.BroodDay) in dates, falls f.Brood > 0
            if (f.Nest is { } nest)  // ↳ Führt den Zweig aus, wenn eine Glucke auf dem Brutnest sitzt (BP-051.02)
            {  // ↳ Beginn von Bedingung nest
                Check(f.Brood == 0 && nest.Eggs.Count is > 0 and <= Flock.ClutchSize &&  // ↳ Ein Nest neben der Einzelbrut oder ohne Eier ist ungültig
                    f.Birds.Any(b => b.Id == nest.Hen && b.Adult && !b.Male));  // ↳ Die Glucke lebt erwachsen in diesem Stall
                foreach (var egg in nest.Eggs)  // ↳ Verarbeitet jedes Brutei
                {  // ↳ Beginn von Schleife über nest.Eggs
                    Check(egg.Father != 0 && egg.Day > 1 && egg.Q is >= 0 and <= 2 && egg.Nights is >= 0 and < Flock.BroodDays &&  // ↳ Befruchtet, mit Güte und unvollständiger Brutzeit
                        egg.Day + (long)egg.Nights <= day && dates.Add((egg.Mother, egg.Day)));  // ↳ Keine Brutnacht vor dem Legen, jedes Ei genau einmal
                    Parent(f, egg.Mother, false, egg.Day);  // ↳ Die Mutter war beim Legen erwachsen
                    Parent(f, egg.Father, true, egg.Day);  // ↳ Der Vater ebenso
                    Pure(f, egg.Breed, egg.Mother, egg.Father);  // ↳ Rasse des Bruteis passt zu den Eltern
                }  // ↳ Ende von Schleife über nest.Eggs
            }  // ↳ Ende von Bedingung nest
            int lastDay = 0;  // ↳ Initialisiert lastDay mit 0
            foreach (var egg in f.Eggs)  // ↳ Verarbeitet jedes egg aus f.Eggs
            {  // ↳ Beginn von Schleife über f.Eggs
                Check(egg.Day > 1 && egg.Day >= lastDay && egg.Day <= day && egg.Day > day - ShelfLife("egg")  // ↳ Prüft egg.Day > 1 && egg.Day >=…
                    && egg.Q is >= 0 and <= 2 && dates.Add((egg.Mother, egg.Day)));  // ↳ Ergänzt die Argumente von Check
                Parent(f, egg.Mother, false, egg.Day);  // ↳ Ruft Parent auf
                if (egg.Fertile) Parent(f, egg.Father, true, egg.Day);  // ↳ Ruft Parent auf, falls egg.Fertile
                lastDay = egg.Day;  // ↳ Setzt lastDay auf egg.Day
            }  // ↳ Ende von Schleife über f.Eggs
        }  // ↳ Ende von Schleife über s.Flocks
    }  // ↳ Ende von ValidateFlocks
}  // ↳ Ende von Valley
