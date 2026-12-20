using Bloom;  // ↳ Importiert Bloom
using System.Globalization;  // ↳ Importiert System.Globalization
using static Bloom.Result;  // ↳ Importiert Bloom.Result

namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

/// <summary>Age is calendar time. Growth advances on provisioned nights only.</summary>
public sealed class Bird  // ↳ Definiert die Klasse Bird
{  // ↳ Beginn von Bird
    public const int Mature = 7;  // ↳ Initialisiert Mature mit 7
    public int Id, Age, Growth, Mother, Father, Streak;  // ↳ Legt Id, Age, Growth, Mother, Father, Streak vom Typ int an
    public bool Male;  // ↳ Legt Male vom Typ bool an
    public bool Adult => Growth == Mature;  // ↳ Adult liefert Growth == Mature
    public bool Resting => !Male && Adult && Streak == 3;  // ↳ Resting liefert !Male && Adult && Streak == 3
    static readonly string[] hens = ["Greta", "Rosi", "Else", "Ida", "Lotte", "Leni", "Dora", "Susi", "Tilda", "Alma"];  // ↳ Initialisiert hens mit ["Greta", "Rosi", "Else", "Ida", "Lotte",…
    static readonly string[] roosters = ["Fritz", "Oskar", "Theo", "Egon", "Max", "Paul", "Konrad", "Frank", "Piet", "Lutz"];  // ↳ Initialisiert roosters mit ["Fritz", "Oskar", "Theo", "Egon", "Max",…
    public string Name => (Male ? roosters : hens)[Id % hens.Length];  // ↳ Name liefert (Male ? roosters : hens)[Id % hens.Length]
}  // ↳ Ende von Bird

public sealed record NestEgg(int Day, int Q, int Mother, int Father)  // ↳ Definiert den Datensatz NestEgg
{  // ↳ Beginn von NestEgg
    public bool Fertile => Father != 0;  // ↳ Fertile liefert Father != 0
}  // ↳ Ende von NestEgg

/// <summary>Every coop owns a separate ration, nest, and one optional brooding place.</summary>
public sealed class Flock  // ↳ Definiert die Klasse Flock
{  // ↳ Beginn von Flock
    public const int Capacity = 6, NestCapacity = 12, BroodDays = 3;  // ↳ Legt Capacity, NestCapacity, BroodDays vom Typ int an
    public const decimal HenPrice = 26m, RoosterPrice = 20m;  // ↳ Legt HenPrice, RoosterPrice vom Typ decimal an
    public int Id, Feed, Water, Joy = 60;  // ↳ Legt Id, Feed, Water, Joy vom Typ int an
    public int Brood, BroodMother, BroodFather, BroodDay;  // ↳ Legt Brood, BroodMother, BroodFather, BroodDay vom Typ int an
    public bool Cared;  // ↳ Legt Cared vom Typ bool an
    public List<Bird> Birds = [];  // ↳ Initialisiert Birds mit []
    public List<NestEgg> Eggs = [];  // ↳ Initialisiert Eggs mit []
    public int Need => (Birds.Count + 1) / 2;  // ↳ Need liefert (Birds.Count + 1) / 2
    public bool HasSpace => Birds.Count + (Brood > 0 ? 1 : 0) < Capacity;  // ↳ HasSpace liefert Birds.Count + (Brood > 0 ? 1 : 0) <…
    public bool CanRemove => Birds.Count == 0 && Eggs.Count == 0 && Brood == 0 && Feed == 0 && Water == 0;  // ↳ CanRemove liefert Birds.Count == 0 && Eggs.Count == 0 &&…
    internal NestEgg? BreedingEgg => Eggs.LastOrDefault(egg => egg.Fertile  // ↳ BreedingEgg liefert Eggs.LastOrDefault(egg => egg.Fertile &&…
        && Birds.Any(b => b.Id == egg.Mother && b.Adult && !b.Male)  // ↳ Ergänzt die Argumente von Eggs.LastOrDefault
        && Birds.Any(b => b.Id == egg.Father && b.Adult && b.Male));  // ↳ Ergänzt die Argumente von Eggs.LastOrDefault
    public bool CanBreed => Brood == 0 && HasSpace && BreedingEgg != null;  // ↳ CanBreed liefert Brood == 0 && HasSpace && BreedingEgg !=…

    public bool CanGive(int id)  // ↳ Definiert CanGive mit Rückgabetyp bool
    {  // ↳ Beginn von CanGive
        if (Birds.Find(b => b.Id == id) is not { Adult: true } bird || BroodMother == id) return false;  // ↳ Liefert false, falls Birds.Find(b => b.Id == id) is not {…
        // A chick still needs a hen even after the incubation slot has cleared.
        return bird.Male || Birds.All(b => b.Adult) || Birds.Any(b => b.Id != id && !b.Male && b.Adult);  // ↳ Liefert bird.Male || Birds.All(b => b.Adult) ||…
    }  // ↳ Ende von CanGive
}  // ↳ Ende von Flock

public sealed partial class Valley  // ↳ Definiert die Klasse Valley
{  // ↳ Beginn von Valley
    public Result Poultry(int siteId, string action, int birdId = 0)  // ↳ Definiert Poultry mit Rückgabetyp Result
    {  // ↳ Beginn von Poultry
        if (Player.Jobs.Count != 0) return No("Erst die laufende Arbeit abschließen.");  // ↳ Meldet die Ablehnung „Erst die laufende Arbeit abschließen.“, falls Player.Jobs.Count != 0
        if (By(siteId) is not { Kind: "coop", Owner: 0 } site) return No("Wähle einen eigenen Hühnerstall.");  // ↳ Meldet die Ablehnung „Wähle einen eigenen Hühnerstall.“, falls By(siteId) is not { Kind: "coop", Owner:…
        string key = birdId == 0 ? "" : birdId.ToString(CultureInfo.InvariantCulture);  // ↳ Initialisiert key mit je nach birdId == 0 entweder "" oder birdId.ToString…
        var job = new TaskOrder("hen_" + action, site.Door, site.Id, key);  // ↳ Initialisiert job mit ein neues Objekt vom Typ TaskOrder
        var flock = S.Flocks.Find(f => f.Id == site.Id);  // ↳ Initialisiert flock mit S.Flocks.Find(f => f.Id == site.Id)
        if (flock == null || !MatchesCoop(job, flock)) return No("Ungültiger Stallauftrag.");  // ↳ Meldet die Ablehnung „Ungültiger Stallauftrag.“, falls flock == null || !MatchesCoop(job, flock…
        var preview = CheckPoultry(job, flock, true);  // ↳ Initialisiert preview mit CheckPoultry(job, flock, true)
        if (!preview.Ok) return preview;  // ↳ Liefert preview, falls !preview.Ok
        if (StaffClaim(job.Tool, site, Player.Jobs) is { } claim) return No(claim);  // ↳ Ruft No mit claim auf, falls StaffClaim(job.Tool, site, Player.Jobs)…
        bool fill = job.Tool == "hen_water" && S.Water.Can < flock.Need - flock.Water;  // ↳ Initialisiert fill mit job.Tool == "hen_water" && S.Water.Can <…
        var start = Player.Next ?? Player.At;  // ↳ Initialisiert start mit Player.Next oder ersatzweise Player.At
        if (Map.Find(fill ? Well.Door : start, site.Door) == null || fill && Map.Find(start, Well.Door) == null)  // ↳ Meldet die Ablehnung „Kein Zugang zu Stall oder Brunnen.“, falls Map.Find(fill ? Well.Door : start, site…
            return No("Kein Zugang zu Stall oder Brunnen.");  // ↳ Meldet die Ablehnung „Kein Zugang zu Stall oder Brunnen.“
        if (fill) Player.Jobs.Add(new("fill", Well.Door, Well.Id));  // ↳ Ergänzt new("fill", Well.Door, Well.Id) in Player.Jobs, falls fill
        Player.Jobs.Add(job);  // ↳ Ergänzt job in Player.Jobs
        return Yes(Label(job.Tool) + " vorgemerkt");  // ↳ Ruft Yes auf
    }  // ↳ Ende von Poultry

    static bool MatchesCoop(TaskOrder job, Flock flock)  // ↳ Definiert MatchesCoop mit Rückgabetyp bool
    {  // ↳ Beginn von MatchesCoop
        if (job.Q != 0 || job.Units != 0 || job.Buyer != 0) return false;  // ↳ Liefert false, falls job.Q != 0 || job.Units != 0 || job…
        if (job.Tool == "hen_give")  // ↳ Liefert ob es einen Treffer in flock.Birds gibt, falls job.Tool == "hen_give"
            return flock.Birds.Any(b => b.Id.ToString(CultureInfo.InvariantCulture) == job.K);  // ↳ Liefert ob es einen Treffer in flock.Birds gibt
        return job.K == "" && job.Tool is "hen_hen" or "hen_rooster" or "hen_feed" or "hen_water"  // ↳ Liefert job.K == "" && job.Tool is "hen_hen" or…
            or "hen_care" or "hen_collect" or "hen_breed";  // ↳ Vervollständigt den Rückgabewert von MatchesCoop
    }  // ↳ Ende von MatchesCoop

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
        switch (job.Tool)  // ↳ Wählt den Fall für job.Tool
        {  // ↳ Beginn von Fallunterscheidung für job.Tool
            case "hen_hen":  // ↳ Behandelt den Wert "hen_hen"
            case "hen_rooster":  // ↳ Behandelt den Wert "hen_rooster"
                if (!f.HasSpace) return No("Der Stall ist voll. Ein Brutei belegt schon einen Platz.");  // ↳ Meldet die Ablehnung „Der Stall ist voll. Ein Brutei belegt schon einen Platz.“, falls !f.HasSpace
                bool male = job.Tool == "hen_rooster";  // ↳ Initialisiert male mit job.Tool == "hen_rooster"
                if (male && f.Birds.Any(b => b.Male && b.Adult)) return No("Hier lebt bereits ein Hahn.");  // ↳ Meldet die Ablehnung „Hier lebt bereits ein Hahn.“, falls male && f.Birds.Any(b => b.Male && b…
                decimal price = male ? Flock.RoosterPrice : Flock.HenPrice;  // ↳ Initialisiert price mit je nach male entweder Flock.RoosterPric… oder Flock.HenPrice
                if (requireMoney && F.Money < price) return No($"Für den Tierkauf fehlen {Euro.Show(price - F.Money)}.");  // ↳ Ruft No auf, falls requireMoney && F.Money < price
                break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
            case "hen_feed":  // ↳ Behandelt den Wert "hen_feed"
                int feed = f.Need - f.Feed;  // ↳ Initialisiert feed mit f.Need - f.Feed
                if (feed <= 0) return No(f.Need == 0 ? "Der Stall steht leer." : "Der Trog reicht für heute.");  // ↳ Ruft No auf, falls feed <= 0
                if (F.Items["wheat"] < feed) return No($"Es fehlen {feed - F.Items["wheat"]} Portionen Hühnerfutter.");  // ↳ Ruft No auf, falls F.Items["wheat"] < feed
                break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
            case "hen_water":  // ↳ Behandelt den Wert "hen_water"
                int water = f.Need - f.Water;  // ↳ Initialisiert water mit f.Need - f.Water
                if (water <= 0) return No(f.Need == 0 ? "Der Stall steht leer." : "Die Tränke reicht für heute.");  // ↳ Ruft No auf, falls water <= 0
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
    internal static int StaffEggs(Flock f) => f.Eggs.Count - (f.CanBreed ? 1 : 0);  // ↳ StaffEggs liefert f.Eggs.Count - (f.CanBreed ? 1 : 0)
    bool ValidStaffPoultry(Agent actor, TaskOrder job) => CoopJob(job.Tool) && actor.At == job.Goal &&  // ↳ ValidStaffPoultry liefert CoopJob(job.Tool) && actor.At == job.Goal…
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
        switch (job.Tool)  // ↳ Wählt den Fall für job.Tool
        {  // ↳ Beginn von Fallunterscheidung für job.Tool
            case "hen_hen":  // ↳ Behandelt den Wert "hen_hen"
            case "hen_rooster":  // ↳ Behandelt den Wert "hen_rooster"
                bool male = job.Tool == "hen_rooster";  // ↳ Initialisiert male mit job.Tool == "hen_rooster"
                decimal price = male ? Flock.RoosterPrice : Flock.HenPrice;  // ↳ Initialisiert price mit je nach male entweder Flock.RoosterPric… oder Flock.HenPrice
                Pay("Tierkauf", price);  // ↳ Ruft Pay auf
                var bird = new Bird { Id = F.Next++, Age = Bird.Mature, Growth = Bird.Mature, Male = male };  // ↳ Initialisiert bird mit ein neues Objekt vom Typ Bird
                f.Birds.Add(bird);  // ↳ Ergänzt bird in f.Birds
                return Yes($"{bird.Name} ist eingezogen   ·   −{Euro.Show(price)}");  // ↳ Ruft Yes auf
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
                return Yes("Brut begonnen. Das Küken schlüpft nach drei versorgten Nächten.");  // ↳ Ruft Yes auf
            case "hen_collect":  // ↳ Behandelt den Wert "hen_collect"
                var keep = hand != null && f.CanBreed ? f.BreedingEgg : null;  // ↳ Initialisiert keep mit je nach hand != null && f… entweder f.BreedingEgg oder null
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
    static bool MaleChick(uint seed, Flock flock)  // ↳ Definiert MaleChick mit Rückgabetyp bool
    {  // ↳ Beginn von MaleChick
        uint bits = unchecked(seed ^ (uint)flock.BroodDay * 0x9e3779b9u ^  // ↳ Initialisiert bits mit unchecked(seed ^ (uint)flock.BroodDay *…
            (uint)flock.BroodMother * 0x85ebca6bu ^ (uint)flock.BroodFather * 0xc2b2ae35u);  // ↳ Verknüpft die Teilausdrücke mit *
        bits ^= bits >> 16;  // ↳ Aktualisiert bits über ^= mit bits >> 16
        bits = unchecked(bits * 0x7feb352du);  // ↳ Setzt bits auf unchecked(bits * 0x7feb352du)
        return (bits & 0x80000000u) != 0;  // ↳ Liefert (bits & 0x80000000u) != 0
    }  // ↳ Ende von MaleChick

    internal void FlockNight(Report report)  // ↳ Definiert die Aktion FlockNight
    {  // ↳ Beginn von FlockNight
        int lost = 0, missing = 0, chicks = 0, crowded = 0;  // ↳ Legt lost, missing, chicks, crowded vom Typ int an
        var log = report.Log;  // ↳ Initialisiert log mit report.Log
        log.Eggs = 0;  // ↳ Setzt log.Eggs auf 0
        foreach (var f in S.Flocks)  // ↳ Verarbeitet jedes f aus S.Flocks
        {  // ↳ Beginn von Schleife über S.Flocks
            lost += f.Eggs.RemoveAll(egg => egg.Day + ShelfLife("egg") <= F.Day);  // ↳ Ergänzt lost um f.Eggs.RemoveAll(egg => egg…
            if (f.Birds.Count == 0) continue;  // ↳ Wechselt zum nächsten Durchlauf, falls f.Birds.Count == 0
            bool supplied = f.Feed == f.Need && f.Water == f.Need;  // ↳ Initialisiert supplied mit f.Feed == f.Need && f.Water == f.Need
            if (!supplied) missing++;  // ↳ Erhöht missing um eins, falls !supplied
            // Rations delivered during the day are consumed even if the other resource ran out.
            f.Feed = f.Water = 0;  // ↳ Setzt f.Feed auf f.Water = 0
            if (!supplied) f.Joy = Math.Max(0, f.Joy - 12);  // ↳ Setzt f.Joy auf den größeren Wert aus (0, f.Joy - 12), falls !supplied
            else if (!f.Cared && f.Joy > 80) f.Joy = Math.Max(80, f.Joy - 2);  // ↳ Sonst gilt die Bedingung !f.Cared && f.Joy > 80
            else f.Joy = Math.Min(f.Cared ? 100 : 80, f.Joy + 4);  // ↳ Führt den Alternativzweig aus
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
                if (bird.Male || bird.Id == f.BroodMother) continue;  // ↳ Wechselt zum nächsten Durchlauf, falls bird.Male || bird.Id == f.BroodMother
                if (bird.Resting) { bird.Streak = 0; continue; }  // ↳ Führt den Zweig aus, wenn bird.Resting
                if (!supplied || f.Joy < 30 || f.Eggs.Count >= Flock.NestCapacity) continue;  // ↳ Wechselt zum nächsten Durchlauf, falls !supplied || f.Joy < 30 || f.Eggs.Count…
                f.Eggs.Add(new(F.Day, f.Joy >= 85 ? 2 : f.Joy >= 50 ? 1 : 0, bird.Id, father));  // ↳ Ergänzt new(F.Day, f.Joy >= 85 ? 2 : f… in f.Eggs
                log.Eggs++;  // ↳ Erhöht log.Eggs um eins
                bird.Streak++;  // ↳ Erhöht bird.Streak um eins
            }  // ↳ Ende von Schleife über f.Birds
            if (f.Eggs.Count == Flock.NestCapacity) crowded++;  // ↳ Erhöht crowded um eins, falls f.Eggs.Count == Flock.NestCapacity
            if (f.Brood > 0 && supplied && --f.Brood == 0)  // ↳ Führt den Zweig aus, wenn f.Brood > 0 && supplied && --f.Brood ==…
            {  // ↳ Beginn von Bedingung f.Brood > 0 && supplied && --f…
                f.Birds.Add(new Bird { Id = F.Next++, Male = MaleChick(S.Seed, f),  // ↳ Ergänzt new Bird { Id = F.Next++, Male =… in f.Birds
                    Mother = f.BroodMother, Father = f.BroodFather });  // ↳ Setzt Mother auf f.BroodMother
                f.BroodMother = f.BroodFather = f.BroodDay = 0;  // ↳ Setzt f.BroodMother auf f.BroodFather = f.BroodDay = 0
                chicks++;  // ↳ Erhöht chicks um eins
            }  // ↳ Ende von Bedingung f.Brood > 0 && supplied && --f…
        }  // ↳ Ende von Schleife über S.Flocks
        if (log.Eggs > 0) log.Events.Add(log.Eggs == 1 ? "Ein frisches Ei liegt im Nest." : $"{log.Eggs} Eier neu im Nest.");  // ↳ Ergänzt log.Eggs == 1 ? "Ein frisches Ei… in log.Events, falls log.Eggs > 0
        if (lost > 0) { S.Spoiled += lost; log.Events.Add($"Im Nest verdorben   ·   {lost}"); }  // ↳ Führt den Zweig aus, wenn lost > 0
        if (missing > 0) log.Events.Add($"Ställe mit Futter- oder Wassermangel   ·   {missing}");  // ↳ Ergänzt $"Ställe mit Futter- oder… in log.Events, falls missing > 0
        if (crowded > 0) log.Events.Add($"Volle Nester   ·   {crowded}");  // ↳ Ergänzt $"Volle Nester · {crowded}" in log.Events, falls crowded > 0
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
        foreach (var f in s.Flocks)  // ↳ Verarbeitet jedes f aus s.Flocks
        {  // ↳ Beginn von Schleife über s.Flocks
            Check(coops.Remove(f.Id) && f.Birds.Count + (f.Brood > 0 ? 1 : 0) <= Flock.Capacity);  // ↳ Prüft coops.Remove(f.Id) && f.Birds…
            Check(f.Eggs.Count <= Flock.NestCapacity && f.Joy is >= 0 and <= 100 && f.Brood is >= 0 and <= Flock.BroodDays);  // ↳ Prüft f.Eggs.Count <= Flock…
            Check(f.Feed >= 0 && f.Feed <= f.Need && f.Water >= 0 && f.Water <= f.Need &&  // ↳ Prüft f.Feed >= 0 && f.Feed <= f.Need…
                (f.Birds.Count > 0 || !f.Cared && f.Joy == 60));  // ↳ Ergänzt die Argumente von Check
            foreach (var b in f.Birds)  // ↳ Verarbeitet jedes b aus f.Birds
            {  // ↳ Beginn von Schleife über f.Birds
                Identify(f, b.Id, b.Male);  // ↳ Ruft Identify auf
                Check(ids.Add(b.Id) && b.Age >= b.Growth &&  // ↳ Prüft ids.Add(b.Id) && b.Age >= b…
                    b.Age < day + Bird.Mature && b.Growth is >= 0 and <= Bird.Mature &&  // ↳ Verknüpft die Teilausdrücke mit <
                    b.Streak is >= 0 and <= 3 && (b.Streak == 0 || b.Adult && !b.Male));  // ↳ Ergänzt die Argumente von Check
                if (b.Mother == 0 && b.Father == 0) Check(b.Adult);  // ↳ Prüft b.Adult, falls b.Mother == 0 && b.Father == 0
                else  // ↳ Führt den Alternativzweig aus
                {  // ↳ Beginn von Alternativzweig
                    int latestDayLaid = day - b.Age - Flock.BroodDays;  // ↳ Initialisiert latestDayLaid mit day - b.Age - Flock.BroodDays
                    Check(b.Mother < b.Id && b.Father < b.Id && latestDayLaid > 1);  // ↳ Prüft b.Mother < b.Id && b.Father < b…
                    Parent(f, b.Mother, false, latestDayLaid);  // ↳ Ruft Parent auf
                    Parent(f, b.Father, true, latestDayLaid);  // ↳ Ruft Parent auf
                }  // ↳ Ende von Alternativzweig
                Check(b.Adult || f.Birds.Any(h => h.Adult && !h.Male));  // ↳ Prüft b.Adult || f.Birds.Any(h => h…
            }  // ↳ Ende von Schleife über f.Birds
            if (f.Brood == 0) Check(f.BroodMother == 0 && f.BroodFather == 0 && f.BroodDay == 0);  // ↳ Prüft f.BroodMother == 0 && f…, falls f.Brood == 0
            else  // ↳ Führt den Alternativzweig aus
            {  // ↳ Beginn von Alternativzweig
                Check(f.BroodDay > 1 && f.BroodDay + (long)Flock.BroodDays - f.Brood <= day &&  // ↳ Prüft f.BroodDay > 1 && f.BroodDay +…
                    f.Birds.Any(b => b.Id == f.BroodMother));  // ↳ Ruft f.Birds.Any auf
                Parent(f, f.BroodMother, false, f.BroodDay);  // ↳ Ruft Parent auf
                Parent(f, f.BroodFather, true, f.BroodDay);  // ↳ Ruft Parent auf
            }  // ↳ Ende von Alternativzweig
            var dates = new HashSet<(int, int)>();  // ↳ Initialisiert dates mit ein neues Objekt vom Typ HashSet<(int, int)>
            if (f.Brood > 0) dates.Add((f.BroodMother, f.BroodDay));  // ↳ Ergänzt (f.BroodMother, f.BroodDay) in dates, falls f.Brood > 0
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
