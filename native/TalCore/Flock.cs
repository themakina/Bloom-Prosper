using Bloom;
using System.Globalization;
using static Bloom.Result;

namespace Tal;

/// <summary>Age is calendar time. Growth advances on provisioned nights only.</summary>
public sealed class Bird
{
    public const int Mature = 7;
    public int Id, Age, Growth, Mother, Father, Streak;
    public bool Male;
    public bool Adult => Growth == Mature;
    public bool Resting => !Male && Adult && Streak == 3;
    static readonly string[] hens = ["Greta", "Rosi", "Else", "Ida", "Lotte", "Leni", "Dora", "Susi", "Tilda", "Alma"];
    static readonly string[] roosters = ["Fritz", "Oskar", "Theo", "Egon", "Max", "Paul", "Konrad", "Frank", "Piet", "Lutz"];
    public string Name => (Male ? roosters : hens)[Id % hens.Length];
}

public sealed record NestEgg(int Day, int Q, int Mother, int Father)
{
    public bool Fertile => Father != 0;
}

/// <summary>Every coop owns a separate ration, nest, and one optional brooding place.</summary>
public sealed class Flock
{
    public const int Capacity = 6, NestCapacity = 12, BroodDays = 3;
    public const decimal HenPrice = 26m, RoosterPrice = 20m;
    public int Id, Feed, Water, Joy = 60;
    public int Brood, BroodMother, BroodFather, BroodDay;
    public bool Cared;
    public List<Bird> Birds = [];
    public List<NestEgg> Eggs = [];
    public int Need => (Birds.Count + 1) / 2;
    public bool HasSpace => Birds.Count + (Brood > 0 ? 1 : 0) < Capacity;
    public bool CanRemove => Birds.Count == 0 && Eggs.Count == 0 && Brood == 0 && Feed == 0 && Water == 0;
    internal NestEgg? BreedingEgg => Eggs.LastOrDefault(egg => egg.Fertile
        && Birds.Any(b => b.Id == egg.Mother && b.Adult && !b.Male)
        && Birds.Any(b => b.Id == egg.Father && b.Adult && b.Male));
    public bool CanBreed => Brood == 0 && HasSpace && BreedingEgg != null;

    public bool CanGive(int id)
    {
        if (Birds.Find(b => b.Id == id) is not { Adult: true } bird || BroodMother == id) return false;
        // A chick still needs a hen even after the incubation slot has cleared.
        return bird.Male || Birds.All(b => b.Adult) || Birds.Any(b => b.Id != id && !b.Male && b.Adult);
    }
}

public sealed partial class Valley
{
    public Result Poultry(int siteId, string action, int birdId = 0)
    {
        if (Player.Jobs.Count != 0) return No("Erst die laufende Arbeit abschließen.");
        if (By(siteId) is not { Kind: "coop", Owner: 0 } site) return No("Wähle einen eigenen Hühnerstall.");
        string key = birdId == 0 ? "" : birdId.ToString(CultureInfo.InvariantCulture);
        var job = new TaskOrder("hen_" + action, site.Door, site.Id, key);
        var flock = S.Flocks.Find(f => f.Id == site.Id);
        if (flock == null || !MatchesCoop(job, flock)) return No("Ungültiger Stallauftrag.");
        var preview = CheckPoultry(job, flock, true);
        if (!preview.Ok) return preview;
        if (StaffClaim(job.Tool, site, Player.Jobs) is { } claim) return No(claim);
        bool fill = job.Tool == "hen_water" && S.Water.Can < flock.Need - flock.Water;
        var start = Player.Next ?? Player.At;
        if (Map.Find(fill ? Well.Door : start, site.Door) == null || fill && Map.Find(start, Well.Door) == null)
            return No("Kein Zugang zu Stall oder Brunnen.");
        if (fill) Player.Jobs.Add(new("fill", Well.Door, Well.Id));
        Player.Jobs.Add(job);
        return Yes(Label(job.Tool) + " vorgemerkt");
    }

    static bool MatchesCoop(TaskOrder job, Flock flock)
    {
        if (job.Q != 0 || job.Units != 0 || job.Buyer != 0) return false;
        if (job.Tool == "hen_give")
            return flock.Birds.Any(b => b.Id.ToString(CultureInfo.InvariantCulture) == job.K);
        return job.K == "" && job.Tool is "hen_hen" or "hen_rooster" or "hen_feed" or "hen_water"
            or "hen_care" or "hen_collect" or "hen_breed";
    }

    // Reject forged routes, invalid action keys and duplicates on load. Money can legitimately
    // change in transit (the player may visit the shop), so check prices again on arrival.
    internal bool ValidPoultry(TaskOrder job)
    {
        if (By(job.Id) is not { Kind: "coop", Owner: 0 } site || site.Door != job.Goal ||
            S.Flocks.Find(f => f.Id == site.Id) is not { } flock || !MatchesCoop(job, flock)) return false;
        if (Player.Jobs.Count(j => j.Tool.StartsWith("hen_", StringComparison.Ordinal)) != 1) return false;
        int index = Player.Jobs.IndexOf(job);
        bool refill = index == 1 && job.Tool == "hen_water"
            && Player.Jobs[0] == new TaskOrder("fill", Well.Door, Well.Id);
        bool another = index == 1 && job.Tool == "hen_collect" && Player.Jobs[0].Tool == "deliver";
        return (index == 0 || refill || another) && CheckPoultry(job, flock, refill, requireMoney: false).Ok;
    }

    Result CheckPoultry(TaskOrder job, Flock f, bool mayRefill, bool requireMoney = true)
    {
        switch (job.Tool)
        {
            case "hen_hen":
            case "hen_rooster":
                if (!f.HasSpace) return No("Der Stall ist voll. Ein Brutei belegt schon einen Platz.");
                bool male = job.Tool == "hen_rooster";
                if (male && f.Birds.Any(b => b.Male && b.Adult)) return No("Hier lebt bereits ein Hahn.");
                decimal price = male ? Flock.RoosterPrice : Flock.HenPrice;
                if (requireMoney && F.Money < price) return No($"Für den Tierkauf fehlen {Euro.Show(price - F.Money)}.");
                break;
            case "hen_feed":
                int feed = f.Need - f.Feed;
                if (feed <= 0) return No(f.Need == 0 ? "Der Stall steht leer." : "Der Trog reicht für heute.");
                if (F.Items["wheat"] < feed) return No($"Es fehlen {feed - F.Items["wheat"]} Portionen Hühnerfutter.");
                break;
            case "hen_water":
                int water = f.Need - f.Water;
                if (water <= 0) return No(f.Need == 0 ? "Der Stall steht leer." : "Die Tränke reicht für heute.");
                if (S.Water.Can + (mayRefill ? S.Water.Well : 0) < water)
                    return No($"Die Tränke braucht noch {water} l. Der Brunnen füllt sich über Nacht.");
                break;
            case "hen_care":
                if (f.Birds.Count == 0 || f.Cared) return No(f.Cared ? "Heute schon gepflegt." : "Der Stall steht leer.");
                break;
            case "hen_collect":
                if (f.Eggs.Count == 0) return No("Das Nest ist leer.");
                if (f.Eggs.Count > Capacity - Stock) return No("Erst Platz für die Eier im Lager schaffen.");
                break;
            case "hen_breed":
                if (f.Brood != 0) return No("Eine Henne brütet bereits.");
                if (!f.HasSpace) return No("Für ein Küken fehlt der Platz.");
                if (!f.CanBreed) return No("Du brauchst ein befruchtetes Ei von Henne und Hahn dieses Stalls.");
                break;
            case "hen_give":
                if (!f.CanGive(int.Parse(job.K, CultureInfo.InvariantCulture)))
                    return No("Jungtiere und benötigte Glucken bleiben im Stall.");
                break;
            default:
                return No("Unbekannte Stallarbeit.");
        }
        return Yes("");
    }

    // Employees keep the stable supplied. Buying, giving away and breeding stay decisions of the owner.
    internal static bool CoopJob(string tool) => tool is "hen_water" or "hen_feed" or "hen_care" or "hen_collect";
    // While a brood is possible, employees leave the newest fertile egg in the nest for the owner.
    internal static int StaffEggs(Flock f) => f.Eggs.Count - (f.CanBreed ? 1 : 0);
    bool ValidStaffPoultry(Agent actor, TaskOrder job) => CoopJob(job.Tool) && actor.At == job.Goal &&
        By(job.Id) is { Kind: "coop", Owner: 0 } site && site.Door == job.Goal &&
        S.Flocks.Find(f => f.Id == site.Id) is { } flock && MatchesCoop(job, flock);

    internal Result DoPoultry(Agent actor, TaskOrder job)
    {
        var hand = actor == Player ? null : S.Staff?.Crew.Find(w => w.Body == actor);
        if (hand == null ? actor != Player || Player.At != job.Goal || !ValidPoultry(job) : !ValidStaffPoultry(actor, job))
            return No("Stallauftrag nicht mehr möglich.");
        var f = S.Flocks.Single(x => x.Id == job.Id);
        var check = CheckPoultry(job, f, false);
        if (!check.Ok) return check;
        switch (job.Tool)
        {
            case "hen_hen":
            case "hen_rooster":
                bool male = job.Tool == "hen_rooster";
                decimal price = male ? Flock.RoosterPrice : Flock.HenPrice;
                Pay("Tierkauf", price);
                var bird = new Bird { Id = F.Next++, Age = Bird.Mature, Growth = Bird.Mature, Male = male };
                f.Birds.Add(bird);
                return Yes($"{bird.Name} ist eingezogen   ·   −{Euro.Show(price)}");
            case "hen_feed":
                int portions = f.Need - f.Feed;
                F.Items["wheat"] -= portions;
                f.Feed += portions;
                return Yes(portions == 1 ? "Eine Portion Futter im Trog." : $"{portions} Portionen Futter im Trog.");
            case "hen_water":
                int litres = f.Need - f.Water;
                S.Water.Consume(litres);
                f.Water += litres;
                return Yes($"Tränke aufgefüllt   ·   {litres} l");
            case "hen_care":
                f.Joy = Math.Min(100, f.Joy + 8);
                f.Cared = true;
                return Yes($"Hühner gepflegt   ·   Wohlbefinden {f.Joy} %");
            case "hen_breed":
                var egg = f.BreedingEgg!;
                f.Eggs.Remove(egg);
                f.Brood = Flock.BroodDays;
                f.BroodMother = egg.Mother;
                f.BroodFather = egg.Father;
                f.BroodDay = egg.Day;
                return Yes("Brut begonnen. Das Küken schlüpft nach drei versorgten Nächten.");
            case "hen_collect":
                var keep = hand != null && f.CanBreed ? f.BreedingEgg : null;
                int count = hand == null ? Math.Min(LoadLimit, f.Eggs.Count)
                    : Math.Min(StaffLimit(hand) - LoadUnits(hand), StaffEggs(f));
                if (count <= 0) return No(StaffEggs(f) <= 0 ? "Das Brutei bleibt im Nest." : "Die Erntekiste ist voll.");
                // An egg is known by its hen and its day, so the kept one is never taken by mistake.
                var taken = f.Eggs.Where(e => e != keep).Take(count).ToList();
                foreach (var e in taken)
                {
                    (F.Free(true) > 0 ? F.Bag : F.House)["egg"][e.Q]++;
                    F.Log.Grades[e.Q]++;
                    // Preserve laying date and quality. Waiting until the last day to collect
                    // does not reset shelf life, and nest eggs are never counted as stock.
                    S.Lots.Add(new(F.Next++, "egg", e.Q, 1, e.Day, e.Day + ShelfLife("egg") - 1){Source=job.Id});
                }
                F.Log.Harvest["egg"] = F.Log.Harvest.GetValueOrDefault("egg") + count;
                F.Collection["egg"] = F.Collection.GetValueOrDefault("egg") + count;
                F.Stats["eggs"] += count;
                f.Eggs.RemoveAll(taken.Contains);
                return Yes(count == 1 ? "Ein Ei eingesammelt." : $"{count} Eier eingesammelt.");
            case "hen_give":
                var leaving = f.Birds.Single(x => x.Id == int.Parse(job.K, CultureInfo.InvariantCulture));
                f.Birds.Remove(leaving);
                f.Feed = Math.Min(f.Feed, f.Need);
                f.Water = Math.Min(f.Water, f.Need);
                if (f.Birds.Count == 0) { f.Cared = false; f.Joy = 60; }
                return Yes($"{leaving.Name} hat auf einem Nachbarhof ein neues Zuhause.");
            default:
                return No("Unbekannte Stallarbeit.");
        }
    }

    // Deterministic at incubation time. Further purchases and loading do not reroll a chick.
    static bool MaleChick(uint seed, Flock flock)
    {
        uint bits = unchecked(seed ^ (uint)flock.BroodDay * 0x9e3779b9u ^
            (uint)flock.BroodMother * 0x85ebca6bu ^ (uint)flock.BroodFather * 0xc2b2ae35u);
        bits ^= bits >> 16;
        bits = unchecked(bits * 0x7feb352du);
        return (bits & 0x80000000u) != 0;
    }

    internal void FlockNight(Report report)
    {
        int lost = 0, missing = 0, chicks = 0, crowded = 0;
        var log = report.Log;
        log.Eggs = 0;
        foreach (var f in S.Flocks)
        {
            lost += f.Eggs.RemoveAll(egg => egg.Day + ShelfLife("egg") <= F.Day);
            if (f.Birds.Count == 0) continue;
            bool supplied = f.Feed == f.Need && f.Water == f.Need;
            if (!supplied) missing++;
            // Rations delivered during the day are consumed even if the other resource ran out.
            f.Feed = f.Water = 0;
            if (!supplied) f.Joy = Math.Max(0, f.Joy - 12);
            else if (!f.Cared && f.Joy > 80) f.Joy = Math.Max(80, f.Joy - 2);
            else f.Joy = Math.Min(f.Cared ? 100 : 80, f.Joy + 4);
            f.Cared = false;
            int father = f.Birds.FirstOrDefault(b => b.Adult && b.Male)?.Id ?? 0;
            foreach (var bird in f.Birds)
            {
                bird.Age++;
                if (!bird.Adult)
                {
                    if (supplied) bird.Growth++;
                    continue;
                }
                if (bird.Male || bird.Id == f.BroodMother) continue;
                if (bird.Resting) { bird.Streak = 0; continue; }
                if (!supplied || f.Joy < 30 || f.Eggs.Count >= Flock.NestCapacity) continue;
                f.Eggs.Add(new(F.Day, f.Joy >= 85 ? 2 : f.Joy >= 50 ? 1 : 0, bird.Id, father));
                log.Eggs++;
                bird.Streak++;
            }
            if (f.Eggs.Count == Flock.NestCapacity) crowded++;
            if (f.Brood > 0 && supplied && --f.Brood == 0)
            {
                f.Birds.Add(new Bird { Id = F.Next++, Male = MaleChick(S.Seed, f),
                    Mother = f.BroodMother, Father = f.BroodFather });
                f.BroodMother = f.BroodFather = f.BroodDay = 0;
                chicks++;
            }
        }
        if (log.Eggs > 0) log.Events.Add(log.Eggs == 1 ? "Ein frisches Ei liegt im Nest." : $"{log.Eggs} Eier neu im Nest.");
        if (lost > 0) { S.Spoiled += lost; log.Events.Add($"Im Nest verdorben   ·   {lost}"); }
        if (missing > 0) log.Events.Add($"Ställe mit Futter- oder Wassermangel   ·   {missing}");
        if (crowded > 0) log.Events.Add($"Volle Nester   ·   {crowded}");
        if (chicks > 0) log.Events.Add(chicks == 1 ? "Ein Küken ist geschlüpft." : $"{chicks} Küken sind geschlüpft.");
    }

    internal static void ValidateFlocks(State s, HashSet<int> ids)
    {
        static void Check(bool ok)
        {
            if (!ok) throw new InvalidDataException("Ungültiger Hühnerbestand.");
        }
        int day = s.Farm.Day;
        var coops = s.Sites.Where(b => b.Kind == "coop" && b.Owner == 0).Select(b => b.Id).ToHashSet();
        Check(s.Flocks.Count == coops.Count);
        // Retired animals can still be ancestors and have eggs in the nest. An ID may
        // never simultaneously refer to a different coop, sex, or unrelated object.
        var known = new Dictionary<int, (int Coop, bool Male)>();
        void Identify(Flock f, int id, bool male)
        {
            if (known.TryGetValue(id, out var previous)) Check(previous == (f.Id, male));
            else
            {
                Check(id > f.Id && id < s.Farm.Next && !ids.Contains(id));
                known.Add(id, (f.Id, male));
            }
        }
        void Parent(Flock f, int id, bool male, int latestDayLaid)
        {
            Identify(f, id, male);
            var bird = f.Birds.Find(x => x.Id == id);
            if (bird != null) Check(bird.Adult && bird.Age - (day - latestDayLaid) > Bird.Mature);
        }
        foreach (var f in s.Flocks)
        {
            Check(coops.Remove(f.Id) && f.Birds.Count + (f.Brood > 0 ? 1 : 0) <= Flock.Capacity);
            Check(f.Eggs.Count <= Flock.NestCapacity && f.Joy is >= 0 and <= 100 && f.Brood is >= 0 and <= Flock.BroodDays);
            Check(f.Feed >= 0 && f.Feed <= f.Need && f.Water >= 0 && f.Water <= f.Need &&
                (f.Birds.Count > 0 || !f.Cared && f.Joy == 60));
            foreach (var b in f.Birds)
            {
                Identify(f, b.Id, b.Male);
                Check(ids.Add(b.Id) && b.Age >= b.Growth &&
                    b.Age < day + Bird.Mature && b.Growth is >= 0 and <= Bird.Mature &&
                    b.Streak is >= 0 and <= 3 && (b.Streak == 0 || b.Adult && !b.Male));
                if (b.Mother == 0 && b.Father == 0) Check(b.Adult);
                else
                {
                    int latestDayLaid = day - b.Age - Flock.BroodDays;
                    Check(b.Mother < b.Id && b.Father < b.Id && latestDayLaid > 1);
                    Parent(f, b.Mother, false, latestDayLaid);
                    Parent(f, b.Father, true, latestDayLaid);
                }
                Check(b.Adult || f.Birds.Any(h => h.Adult && !h.Male));
            }
            if (f.Brood == 0) Check(f.BroodMother == 0 && f.BroodFather == 0 && f.BroodDay == 0);
            else
            {
                Check(f.BroodDay > 1 && f.BroodDay + (long)Flock.BroodDays - f.Brood <= day &&
                    f.Birds.Any(b => b.Id == f.BroodMother));
                Parent(f, f.BroodMother, false, f.BroodDay);
                Parent(f, f.BroodFather, true, f.BroodDay);
            }
            var dates = new HashSet<(int, int)>();
            if (f.Brood > 0) dates.Add((f.BroodMother, f.BroodDay));
            int lastDay = 0;
            foreach (var egg in f.Eggs)
            {
                Check(egg.Day > 1 && egg.Day >= lastDay && egg.Day <= day && egg.Day > day - ShelfLife("egg")
                    && egg.Q is >= 0 and <= 2 && dates.Add((egg.Mother, egg.Day)));
                Parent(f, egg.Mother, false, egg.Day);
                if (egg.Fertile) Parent(f, egg.Father, true, egg.Day);
                lastDay = egg.Day;
            }
        }
    }
}
