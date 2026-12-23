using Bloom;  // ↳ Importiert Euro und Maßeinheiten für die Meldungen
using System.Globalization;  // ↳ Liest Grammangaben und Huhnnummern unabhängig von der Ländereinstellung
using System.Text.Json.Serialization;  // ↳ Lässt die Rasse eines Bruteis aus älteren Spielständen weg (BP-051.03)
using static Bloom.Result;  // ↳ Kürzt Zusage und Ablehnung auf Yes und No

namespace Tal;  // ↳ Ordnet die Stallausstattung dem Namensraum Tal zu

/// <summary>BP-050.04 · Vorratsbehälter über dem Trog. Gerechnet wird in Gramm, der Trog selbst fasst ganze Portionen.</summary>
public sealed class CoopFeeder  // ↳ Futterautomat eines Stalls
{  // ↳ Beginn von CoopFeeder
    public int Bin, Sack;  // ↳ Gramm im Vorratsbehälter und im angebrochenen Futtersack daneben
}  // ↳ Ende von CoopFeeder

/// <summary>BP-053.03 · Tanktränke. Bei offenem Zulauf läuft Wasser aus dem Tank in die Rinne nach.</summary>
public sealed class CoopDrinker  // ↳ Tränke mit Vorratstank eines Stalls
{  // ↳ Beginn von CoopDrinker
    public int Tank, Dirt;  // ↳ Liter im Tank und Nächte mit Trinkbetrieb seit der letzten Reinigung
    public bool Shut;  // ↳ Der Zulauf ist zur Reinigung gesperrt, die Rinne bleibt leer
    public bool Dirty => Dirt >= Flock.DirtLimit;  // ↳ Nach fünf Nächten mit Trinkbetrieb gilt die Rinne als verschmutzt
}  // ↳ Ende von CoopDrinker

/// <summary>BP-053.01 · Vier gleich große Stallfelder mit je einem Kilogramm Stroh. Feld 0 liegt unter der Tränke.</summary>
public sealed class CoopLitter  // ↳ Einstreu und Mist eines Stalls
{  // ↳ Beginn von CoopLitter
    public int[] Dung = new int[Flock.Fields];  // ↳ Ausscheidungen je Stallfeld in Gramm
    public int Wet, Manure;  // ↳ Nasse Nächte unter der Tränke und gesammelter Mist in Gramm
    public bool Soaked => Wet >= Flock.WetLimit;  // ↳ Nach sechs nassen Nächten ist die Stelle unter der Tränke durchnässt
    public bool Soiled => Dung.Any(grams => grams >= Flock.SoilLimit);  // ↳ Ein Feld mit 1,5 kg Kot verlangt frische Einstreu
}  // ↳ Ende von CoopLitter

/// <summary>BP-051.02 · Markiertes Brutei. Nights zählt die versorgten Brutnächte, Tag und Eltern bleiben vom Legen erhalten.</summary>
public sealed record BroodEgg(int Day, int Q, int Mother, int Father, int Nights)  // ↳ Definiert den Datensatz BroodEgg
{  // ↳ Beginn von BroodEgg
    // BP-051.03 · Rasse des Kükens, beim Markieren aus beiden Eltern bestimmt. Leer schlüpft ein Haushuhn.
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? Breed { get; init; }  // ↳ Ältere Spielstände bleiben gleich
}  // ↳ Ende von BroodEgg

/// <summary>BP-051.02 · Brutnest einer Glucke. Seine Eier gehören nie zum Sammelauftrag.</summary>
public sealed class BroodNest  // ↳ Brutnest eines Stalls
{  // ↳ Beginn von BroodNest
    public int Hen;  // ↳ Nummer der Glucke, die auf dem Nest sitzt
    public List<BroodEgg> Eggs = [];  // ↳ Markierte Bruteier in der Reihenfolge des Legens
}  // ↳ Ende von BroodNest

public sealed partial class Valley  // ↳ Ergänzt Valley um die Stallausstattung
{  // ↳ Beginn von Valley
    // Ausstattungsaufträge tragen ihre Einstellung in K: hen_feed "+1000" oder "-200" Gramm, hen_water "tank",
    // hen_care "clean", "open", "bed" oder "wet", hen_breed die Nummer der Glucke. Leeres K bleibt der bisherige Stallgang.
    internal static int FeedGrams(string key)  // ↳ Liest eine Füllung (positiv) oder Entnahme (negativ) in Gramm, sonst 0
    {  // ↳ Beginn von FeedGrams
        if (key.Length is < 3 or > 5 || key[0] is not ('+' or '-')) return 0;  // ↳ Verlangt Vorzeichen und zwei bis vier Ziffern
        if (!int.TryParse(key.AsSpan(1), NumberStyles.None, CultureInfo.InvariantCulture, out int grams)) return 0;  // ↳ Lässt nur Ziffern ohne Leerzeichen und Zeichen zu
        if (grams <= 0 || grams > Flock.BinGrams || grams % Flock.FeedStep != 0) return 0;  // ↳ Hält Menge und 50-Gramm-Raster des Behälters ein
        if (key[1..] != grams.ToString(CultureInfo.InvariantCulture)) return 0;  // ↳ Schließt führende Nullen aus, damit jeder Auftrag genau eine Schreibweise hat
        return key[0] == '+' ? grams : -grams;  // ↳ Plus füllt ein, Minus entnimmt
    }  // ↳ Ende von FeedGrams

    // Prüft nur die Form des Auftrags. Ob er gerade ausführbar ist, entscheidet CheckGear.
    static bool GearOrder(TaskOrder job, Flock flock) => job.Tool switch  // ↳ GearOrder liefert den passenden Fall für job.Tool
    {  // ↳ Beginn der Fallunterscheidung
        "hen_feed" => FeedGrams(job.K) != 0,  // ↳ Futterautomat füllen oder Futter entnehmen
        "hen_water" => job.K == "tank",  // ↳ Tank mit der Gießkanne füllen
        "hen_care" => job.K is "clean" or "open" or "bed" or "wet",  // ↳ Rinne reinigen, Zulauf öffnen, einstreuen oder nasse Stelle erneuern
        "hen_breed" => int.TryParse(job.K, NumberStyles.None, CultureInfo.InvariantCulture, out int hen) &&  // ↳ Bruteier einer Glucke dieses Stalls zuweisen
            hen.ToString(CultureInfo.InvariantCulture) == job.K && flock.Birds.Any(b => b.Id == hen),  // ↳ Verlangt eine eindeutige Nummer eines Tiers aus diesem Stall
        _ => false  // ↳ Andere Stallarbeiten haben keine Ausstattungsvariante
    };  // ↳ Ende von GearOrder

    // Kurzname für die Rückmeldung beim Vormerken.
    static string GearLabel(TaskOrder job) => job.Tool switch  // ↳ GearLabel liefert den passenden Fall für job.Tool
    {  // ↳ Beginn der Fallunterscheidung
        "hen_feed" => FeedGrams(job.K) > 0 ? "Futterautomat füllen" : "Futter entnehmen",  // ↳ Unterscheidet Füllung und Entnahme
        "hen_water" => "Tank füllen",  // ↳ Wasser aus der Gießkanne in den Tank
        "hen_care" => job.K switch { "clean" => "Rinne reinigen", "open" => "Zulauf öffnen", "bed" => "Einstreuen", _ => "Nasse Stelle erneuern" },  // ↳ Benennt die vier Pflegegänge
        _ => "Bruteier markieren"  // ↳ Glucke und Bruteier zuweisen
    };  // ↳ Ende von GearLabel

    // Gewicht lesbar: unter einem Kilogramm in Gramm, darüber in Kilogramm mit Komma.
    public static string ShowGrams(int grams) => grams < 1000  // ↳ ShowGrams liefert je nach Größe Gramm oder Kilogramm
        ? grams.ToString(CultureInfo.InvariantCulture) + " g" : Measures.Show(grams / 1000m, Unit.Kilogram);  // ↳ Nutzt für Kilogramm die gemeinsame Maßanzeige

    // Ganze Portionen aus dem Lager, die eine Füllung nach dem Anbruch noch braucht.
    static int FeedPacks(Flock f, int grams) =>  // ↳ FeedPacks liefert die nötigen Portionen Hühnerfutter
        Math.Max(0, grams - (f.Feeder?.Sack ?? 0) + Flock.PortionGrams - 1) / Flock.PortionGrams;  // ↳ Rundet den fehlenden Rest auf ganze Portionen zu 750 g auf

    // Liter, die vor einem Wasserauftrag in der Kanne sein sollen. Der Tank nimmt je Gang höchstens eine Kanne.
    decimal CanWanted(TaskOrder job, Flock flock) => job.K == "tank"  // ↳ CanWanted liefert je nach Auftrag den Kannenbedarf
        ? Math.Min(Flock.TankLitres - (flock.Drinker?.Tank ?? 0), S.Water.LitresPerCan) : flock.Need - flock.Water;  // ↳ Tank bis zur Füllgrenze, Rinne bis zum Tagesbedarf

    // Ganze Liter, die aus der Kanne in den Tank passen.
    static int TankPour(Flock f, decimal can) => Math.Min(Flock.TankLitres - (f.Drinker?.Tank ?? 0), (int)Math.Floor(can));  // ↳ TankPour begrenzt auf freien Tankraum und volle Liter in der Kanne

    // Automat und offener Tank füllen Trog und Rinne für die nächste Nacht. Nur ganze Portionen rutschen nach.
    internal static int RefillTrough(Flock f)  // ↳ Liefert die Liter, die aus dem Tank nachgelaufen sind
    {  // ↳ Beginn von RefillTrough
        if (f.Feeder is { } feeder)  // ↳ Führt den Zweig aus, wenn ein Futterautomat in Betrieb ist
        {  // ↳ Beginn von Bedingung feeder
            int portions = Math.Min(f.Need - f.Feed, feeder.Bin / Flock.PortionGrams);  // ↳ Höchstens so viel, wie zum Tagesbedarf fehlt und als ganze Portion im Behälter liegt
            if (portions > 0) { feeder.Bin -= portions * Flock.PortionGrams; f.Feed += portions; }  // ↳ Bewegt das Futter vom Behälter in den Trog
        }  // ↳ Ende von Bedingung feeder
        if (f.Drinker is not { Shut: false } drinker) return 0;  // ↳ Ohne Tank oder bei gesperrtem Zulauf läuft nichts nach
        int inflow = Math.Max(0, Math.Min(f.Need - f.Water, drinker.Tank));  // ↳ Bis zum Tagesbedarf, solange der Tank reicht
        drinker.Tank -= inflow;  // ↳ Der Tank sinkt genau um das nachgelaufene Wasser
        f.Water += inflow;  // ↳ Die Rinne steigt um dieselbe Menge
        return inflow;  // ↳ Liefert inflow
    }  // ↳ Ende von RefillTrough

    Result CheckGear(TaskOrder job, Flock f, bool mayRefill, bool requireMoney)  // ↳ Prüft einen Ausstattungsauftrag vor dem Vormerken, beim Laden und bei Ankunft
    {  // ↳ Beginn von CheckGear
        switch (job.Tool, job.K)  // ↳ Wählt den Fall für Werkzeug und Einstellung
        {  // ↳ Beginn der Fallunterscheidung
            case ("hen_feed", _):  // ↳ Futterautomat füllen oder leeren
                int grams = FeedGrams(job.K);  // ↳ Initialisiert grams mit der gewünschten Menge
                int bin = f.Feeder?.Bin ?? 0;  // ↳ Initialisiert bin mit dem Inhalt des Behälters
                if (grams < 0)  // ↳ Führt den Zweig aus, wenn Futter entnommen werden soll
                    return bin < -grams ? No($"Im Futterautomaten liegen nur {ShowGrams(bin)}.") : Yes("");  // ↳ Entnimmt nie mehr, als im Behälter liegt
                if (bin + grams > Flock.BinGrams) return No($"In den Futterautomaten passen noch {ShowGrams(Flock.BinGrams - bin)}.");  // ↳ Hält das Fassungsvermögen von 6 kg ein
                int packs = FeedPacks(f, grams);  // ↳ Initialisiert packs mit den nötigen Portionen aus dem Lager
                if (F.Items["wheat"] < packs) return No(Flock.FeedLack(packs - F.Items["wheat"]));  // ↳ Prüft den Weizenvorrat im Lager, eine Portion in der Einzahl.
                return Yes("");  // ↳ Ruft Yes mit "" auf
            case ("hen_water", _):  // ↳ Tank mit der Gießkanne füllen
                if (f.Litter == null) return No("Streue den Stall zuerst ein. Unter der Tanktränke wird der Boden nass.");  // ↳ Verlangt Einstreu, bevor der Tank tropfen kann
                if ((f.Drinker?.Tank ?? 0) >= Flock.TankLitres) return No("Der Tank ist voll.");  // ↳ Meldet die Ablehnung „Der Tank ist voll.“
                decimal can = mayRefill ? Math.Min(S.Water.LitresPerCan, S.Water.Can + S.Water.Well) : S.Water.Can;  // ↳ Rechnet mit einem Gang zum Brunnen, wenn er vorgesehen ist
                return TankPour(f, can) < 1 ? No("Kanne und Brunnen sind leer. Der Brunnen füllt sich über Nacht.") : Yes("");  // ↳ Verlangt mindestens einen ganzen Liter
            case ("hen_care", "clean"):  // ↳ Zulauf sperren, Rinne leeren und reinigen
                if (f.Drinker is not { } drinker) return No("Die Tanktränke ist noch nicht in Betrieb.");  // ↳ Ohne Tank gibt es keine Rinne zu sperren
                if (drinker.Shut) return No("Der Zulauf ist schon gesperrt.");  // ↳ Meldet die Ablehnung „Der Zulauf ist schon gesperrt.“
                return drinker.Dirt == 0 ? No("Die Rinne ist sauber.") : Yes("");  // ↳ Reinigt nur eine benutzte Rinne
            case ("hen_care", "open"):  // ↳ Zulauf nach der Reinigung öffnen
                return f.Drinker is { Shut: true } ? Yes("") : No("Der Zulauf ist offen.");  // ↳ Öffnet nur einen gesperrten Zulauf
            case ("hen_care", "bed"):  // ↳ Den ganzen Stall frisch einstreuen
                if (f.Litter is { Wet: 0 } fresh && fresh.Dung.All(g => g == 0)) return No("Die Einstreu ist frisch.");  // ↳ Verhindert einen bezahlten Austausch ohne Nutzen
                if (requireMoney && F.Money < Flock.BedPrice) return No($"Für frische Einstreu fehlen {Euro.Show(Flock.BedPrice - F.Money)}.");  // ↳ Prüft die Kasse vor dem Kauf
                return Yes("");  // ↳ Ruft Yes mit "" auf
            case ("hen_care", _):  // ↳ Nur die nasse Stelle unter der Tränke erneuern
                if (f.Litter is not { } litter) return No("Der Stall ist noch nicht eingestreut.");  // ↳ Ohne Einstreu gibt es nichts zu ersetzen
                if (litter.Wet == 0) return No("Unter der Tränke ist die Einstreu trocken.");  // ↳ Tauscht nur eine nasse Stelle
                if (requireMoney && F.Money < Flock.FieldPrice) return No($"Für das Stroh fehlen {Euro.Show(Flock.FieldPrice - F.Money)}.");  // ↳ Prüft die Kasse vor dem Kauf
                return Yes("");  // ↳ Ruft Yes mit "" auf
            default:  // ↳ hen_breed mit der Nummer einer Glucke
                int id = int.Parse(job.K, CultureInfo.InvariantCulture);  // ↳ GearOrder hat Form und Herkunft der Nummer bereits geprüft
                if (f.Brood != 0) return No("Eine Henne brütet bereits.");  // ↳ Die bisherige Einzelbrut und das Brutnest schließen sich aus
                if (f.Birds.Find(b => b.Id == id) is not { Adult: true, Male: false } hen) return No("Nur eine erwachsene Henne kann glucken.");  // ↳ Hähne und Küken brüten nicht
                if (f.Nest is { } nest && nest.Hen != id)  // ↳ Führt den Zweig aus, wenn schon eine andere Henne auf dem Nest sitzt
                    return No($"{f.Birds.Find(b => b.Id == nest.Hen)?.Name ?? "Eine Glucke"} sitzt schon auf dem Brutnest.");  // ↳ Ein Stall hat ein Brutnest
                if (f.Clutch >= Flock.ClutchSize) return No($"Unter {hen.Name} liegen schon drei Bruteier.");  // ↳ Eine Glucke wärmt höchstens drei Eier
                if (!f.HasSpace) return No("Für weitere Küken fehlt der Platz.");  // ↳ Jedes Brutei belegt einen Platz im Stall
                return f.CanMark ? Yes("") : No("Du brauchst ein befruchtetes Ei von Henne und Hahn dieses Stalls.");  // ↳ Verlangt ein Ei beider erwachsener Eltern
        }  // ↳ Ende der Fallunterscheidung
    }  // ↳ Ende von CheckGear

    // Führt einen geprüften Ausstattungsauftrag aus. Geld und Lager laufen über die gemeinsamen Buchungswege.
    Result DoGear(TaskOrder job, Flock f)  // ↳ Definiert DoGear mit Rückgabetyp Result
    {  // ↳ Beginn von DoGear
        switch (job.Tool, job.K)  // ↳ Wählt den Fall für Werkzeug und Einstellung
        {  // ↳ Beginn der Fallunterscheidung
            case ("hen_feed", _):  // ↳ Futterautomat füllen oder leeren
                var feeder = f.Feeder ??= new CoopFeeder();  // ↳ Nimmt den Automaten bei der ersten Füllung in Betrieb
                int grams = FeedGrams(job.K);  // ↳ Initialisiert grams mit der Menge des Auftrags
                if (grams < 0)  // ↳ Führt den Zweig aus, wenn Futter entnommen wird
                {  // ↳ Beginn der Entnahme
                    feeder.Bin += grams;  // ↳ Der Behälter verliert genau die entnommene Menge
                    feeder.Sack -= grams;  // ↳ Sie bleibt als Anbruch im Stall und ist schon als Futter verbucht
                    return Yes($"{ShowGrams(-grams)} aus dem Futterautomaten entnommen   ·   Anbruch {ShowGrams(feeder.Sack)}");  // ↳ Meldet Entnahme und neuen Anbruch
                }  // ↳ Ende der Entnahme
                int packs = FeedPacks(f, grams);  // ↳ Öffnet nur so viele Portionen, wie der Anbruch nicht deckt
                F.Items["wheat"] -= packs;  // ↳ Die Betriebsrechnung bucht die geöffneten Portionen als Futter der Eier
                feeder.Sack += packs * Flock.PortionGrams - grams;  // ↳ Der Rest der geöffneten Portionen bleibt als Anbruch
                feeder.Bin += grams;  // ↳ Der Behälter nimmt die ganze Füllung auf
                int before = f.Feed;  // ↳ Merkt den Trog vor dem Nachrutschen
                RefillTrough(f);  // ↳ Was im Trog fehlt, rutscht sofort nach
                string source = packs switch { 0 => "aus dem Anbruch", 1 => "eine Portion aus dem Lager", _ => $"{packs} Portionen aus dem Lager" };  // ↳ Nennt die Herkunft der Füllung
                string trough = (f.Feed - before) switch { 0 => "", 1 => "   ·   eine Portion im Trog", int n => $"   ·   {n} Portionen im Trog" };  // ↳ Nennt, was schon in den Trog gerutscht ist
                return Yes($"{ShowGrams(grams)} im Futterautomaten   ·   {source}{trough}");  // ↳ Meldet Füllung, Herkunft und Trog
            case ("hen_water", _):  // ↳ Tank mit der Gießkanne füllen
                var tank = f.Drinker ??= new CoopDrinker();  // ↳ Nimmt die Tanktränke bei der ersten Füllung in Betrieb
                int pour = TankPour(f, S.Water.Can);  // ↳ Gießt nur ganze Liter bis zur Füllgrenze
                S.Water.Consume(pour);  // ↳ Bucht die Entnahme aus der Kanne im Wasserbuch
                tank.Tank += pour;  // ↳ Der Tank steigt um dieselbe Menge
                int flowed = RefillTrough(f);  // ↳ Bei offenem Zulauf füllt sich die Rinne sofort
                return Yes($"Tank gefüllt   ·   {pour} l" + (flowed > 0 ? $"   ·   {flowed} l in die Rinne" : "") + $"   ·   Tank {tank.Tank} l");  // ↳ Meldet Füllung, Nachlauf und neuen Stand
            case ("hen_care", "clean"):  // ↳ Zulauf sperren, Rinne leeren und reinigen
                var channel = f.Drinker!;  // ↳ CheckGear hat den Tank bestätigt
                channel.Shut = true;  // ↳ Sperrt den Zulauf, der Tank behält sein Wasser
                f.Water = 0;  // ↳ Das verschmutzte Wasser in der Rinne wird ausgegossen
                channel.Dirt = 0;  // ↳ Die Rinne ist danach sauber
                return Yes("Zulauf gesperrt, Rinne geleert und gereinigt. Öffne den Zulauf, damit die Hühner wieder trinken können.");  // ↳ Nennt den nächsten Schritt
            case ("hen_care", "open"):  // ↳ Zulauf nach der Reinigung öffnen
                var opened = f.Drinker!;  // ↳ CheckGear hat den gesperrten Zulauf bestätigt
                opened.Shut = false;  // ↳ Öffnet den Zulauf
                int inflow = RefillTrough(f);  // ↳ Das Wasser läuft bis zum Tagesbedarf nach
                return Yes(inflow > 0 ? $"Zulauf offen   ·   {inflow} l nachgelaufen   ·   Tank {opened.Tank} l"  // ↳ Meldet den Nachlauf
                    : opened.Tank == 0 ? "Zulauf offen. Der Tank ist leer." : "Zulauf offen.");  // ↳ Sonst den Grund, warum nichts nachlief
            case ("hen_care", "bed"):  // ↳ Den ganzen Stall frisch einstreuen
                Pay("Einstreu", Flock.BedPrice);  // ↳ Bucht vier Kilogramm Stroh über die Kasse
                int cleared = 0;  // ↳ Initialisiert cleared mit 0
                if (f.Litter is { } old)  // ↳ Führt den Zweig aus, wenn alte Einstreu ausgeräumt wird
                {  // ↳ Beginn von Bedingung old
                    cleared = Flock.Fields * Flock.FieldStraw + old.Dung.Sum();  // ↳ Altes Stroh samt Ausscheidungen aller Felder
                    old.Manure = Math.Min(Flock.ManureLimit, old.Manure + cleared);  // ↳ Kommt getrennt vom frischen Stroh auf den Mist
                    Array.Clear(old.Dung);  // ↳ Alle Felder sind wieder sauber
                    old.Wet = 0;  // ↳ Auch die Stelle unter der Tränke ist trocken
                }  // ↳ Ende von Bedingung old
                else f.Litter = new CoopLitter();  // ↳ Erste Einstreu im Stall
                return Yes($"Frisch eingestreut   ·   {ShowGrams(Flock.Fields * Flock.FieldStraw)} Stroh   ·   −{Euro.Show(Flock.BedPrice)}" +  // ↳ Meldet Stroh und Kosten
                    (cleared > 0 ? $"   ·   {ShowGrams(cleared)} auf den Mist" : ""));  // ↳ Ergänzt den ausgeräumten Mist
            case ("hen_care", _):  // ↳ Nur die nasse Stelle unter der Tränke erneuern
                var bedding = f.Litter!;  // ↳ CheckGear hat die nasse Einstreu bestätigt
                Pay("Einstreu", Flock.FieldPrice);  // ↳ Ein Feld braucht ein Viertel der vollständigen Neubelegung
                int taken = Flock.FieldStraw + bedding.Dung[0];  // ↳ Entnommen werden nur das Stroh und die Ausscheidungen dieses Felds
                bedding.Manure = Math.Min(Flock.ManureLimit, bedding.Manure + taken);  // ↳ Der Mist enthält genau diese Portion
                bedding.Dung[0] = 0;  // ↳ Das Feld unter der Tränke ist frisch
                bedding.Wet = 0;  // ↳ Und wieder trocken
                return Yes($"Nasse Stelle erneuert   ·   {ShowGrams(Flock.FieldStraw)} Stroh   ·   −{Euro.Show(Flock.FieldPrice)}   ·   {ShowGrams(taken)} auf den Mist");  // ↳ Meldet Stroh, Kosten und Mist
            default:  // ↳ hen_breed mit der Nummer einer Glucke
                int id = int.Parse(job.K, CultureInfo.InvariantCulture);  // ↳ GearOrder hat Form und Herkunft der Nummer bereits geprüft
                int room = f.Markable;  // ↳ Freie Plätze, Nestgröße und vorhandene Bruteier begrenzen die Zahl
                var nest = f.Nest ??= new BroodNest { Hen = id };  // ↳ Weist der Glucke das Nest zu
                var marked = f.Eggs.Where(f.Breedable).TakeLast(room).ToList();  // ↳ Nimmt die jüngsten befruchteten Eier
                foreach (var egg in marked)  // ↳ Verarbeitet jedes markierte Ei
                {  // ↳ Beginn von Schleife über marked
                    f.Eggs.Remove(egg);  // ↳ Das Ei verlässt den Sammelauftrag
                    nest.Eggs.Add(new(egg.Day, egg.Q, egg.Mother, egg.Father, 0) { Breed = f.PureBreed(egg.Mother, egg.Father) });  // ↳ Und liegt mit Legetag, Eltern und deren gemeinsamer Rasse unter der Glucke
                }  // ↳ Ende von Schleife über marked
                string name = f.Birds.Single(b => b.Id == id).Name;  // ↳ Initialisiert name mit dem Namen der Glucke
                return Yes((marked.Count == 1 ? $"Ein Brutei unter {name}" : $"{marked.Count} Bruteier unter {name}") +  // ↳ Meldet Zahl und Glucke
                    ". Die Küken schlüpfen nach drei versorgten Nächten.");  // ↳ Nennt die Brutdauer
        }  // ↳ Ende der Fallunterscheidung
    }  // ↳ Ende von DoGear

    // Eine Nacht an Automat, Tränke und Einstreu. Der Zustand zu Beginn der Nacht wirkt auf das Wohlbefinden,
    // danach nutzt die Nacht Rinne und Einstreu weiter ab.
    static (bool Dirty, bool Soaked) GearNight(Flock f, bool supplied, bool drank)  // ↳ Liefert, ob die Rinne verschmutzt und die Einstreu durchnässt war
    {  // ↳ Beginn von GearNight
        bool dirty = false, soaked = false;  // ↳ Legt dirty, soaked vom Typ bool an
        if (f.Drinker is { } drinker && drank)  // ↳ Führt den Zweig aus, wenn die Hühner an der Tankrinne getrunken haben
        {  // ↳ Beginn von Bedingung drinker
            dirty = drinker.Dirty;  // ↳ Aus einer verschmutzten Rinne zu trinken schadet
            if (dirty) f.Joy = Math.Max(0, f.Joy - 6);  // ↳ Senkt das Wohlbefinden und damit Legeleistung und Eiergüte
            drinker.Dirt = Math.Min(Flock.WearLimit, drinker.Dirt + 1);  // ↳ Jede Nacht mit Trinkbetrieb verschmutzt die Rinne weiter
        }  // ↳ Ende von Bedingung drinker
        if (f.Litter is not { } litter) return (dirty, soaked);  // ↳ Ohne Einstreu bleibt es bei der Tränke
        soaked = litter.Soaked;  // ↳ Initialisiert soaked mit dem Zustand der Stelle unter der Tränke
        int cap = f.Cap;  // ↳ Dieselbe Obergrenze wie beim Pflegen, ohne Pflege 80 plus die Ruhe der Rassen (BP-051.03)
        if (soaked) f.Joy = Math.Max(0, f.Joy - 6);  // ↳ Nasse Einstreu schadet am stärksten
        else if (litter.Soiled) f.Joy = Math.Max(0, f.Joy - 2);  // ↳ Verschmutzte Felder schaden etwas
        else if (supplied && f.Joy < cap) f.Joy = Math.Min(cap, f.Joy + 2);  // ↳ Frische Einstreu hilft versorgten Hühnern bis zur Obergrenze
        if (f.Drinker != null && drank) litter.Wet = Math.Min(Flock.WearLimit, litter.Wet + 1);  // ↳ Die Tanktränke tropft auf das Feld darunter
        for (int i = 0; i < Flock.Fields; i++)  // ↳ Verteilt die Ausscheidungen gleichmäßig auf alle Felder
            litter.Dung[i] = Math.Min(Flock.DungLimit, litter.Dung[i] + f.Birds.Count * Flock.DungShare);  // ↳ 100 g je Tier und Nacht, also 25 g je Feld
        return (dirty, soaked);  // ↳ Liefert (dirty, soaked)
    }  // ↳ Ende von GearNight

    // Jede versorgte Nacht wärmt jedes markierte Ei einmal. Küken schlüpfen mit eigenen Eltern und eigenem Legetag.
    int HatchNest(Flock f, bool supplied)  // ↳ Liefert die Zahl geschlüpfter Küken
    {  // ↳ Beginn von HatchNest
        if (f.Nest is not { } nest || !supplied) return 0;  // ↳ Ohne Versorgung ruht die Brut wie bei der Einzelbrut
        int chicks = 0;  // ↳ Initialisiert chicks mit 0
        for (int i = 0; i < nest.Eggs.Count; i++)  // ↳ Durchläuft die Bruteier in Legereihenfolge
        {  // ↳ Beginn von Schleife über nest.Eggs
            var egg = nest.Eggs[i] with { Nights = nest.Eggs[i].Nights + 1 };  // ↳ Zählt die Brutnacht dieses Eis
            if (egg.Nights < Flock.BroodDays) { nest.Eggs[i] = egg; continue; }  // ↳ Unvollständige Brut bleibt mit ihrer Zeit im Nest
            f.Birds.Add(new Bird { Id = F.Next++, Male = MaleChick(S.Seed, egg.Day, egg.Mother, egg.Father),  // ↳ Das Küken schlüpft im Stall
                Mother = egg.Mother, Father = egg.Father, Breed = egg.Breed });  // ↳ Mit den Eltern und der Rasse des Eis, nicht der Glucke
            nest.Eggs.RemoveAt(i--);  // ↳ Entfernt die Schale und prüft dieselbe Stelle erneut
            chicks++;  // ↳ Erhöht chicks um eins
        }  // ↳ Ende von Schleife über nest.Eggs
        if (nest.Eggs.Count == 0) f.Nest = null;  // ↳ Die Glucke verlässt das leere Nest und legt wieder
        return chicks;  // ↳ Liefert chicks
    }  // ↳ Ende von HatchNest

    // Gemeinsame Prüfung beim Laden. Grenzen und Bezüge der Ausstattung eines Stalls.
    static bool ValidGear(Flock f)  // ↳ Liefert, ob Automat, Tränke und Einstreu im zulässigen Bereich liegen
    {  // ↳ Beginn von ValidGear
        if (f.Feeder is { } feeder && (feeder.Bin < 0 || feeder.Sack < 0 ||  // ↳ Prüft den Futterautomaten
            feeder.Bin > Flock.BinGrams || feeder.Bin + feeder.Sack >= Flock.BinGrams + Flock.PortionGrams)) return false;  // ↳ Behälter und Anbruch zusammen bleiben unter 6,75 kg
        if (f.Drinker is { } drinker && (drinker.Tank is < 0 or > Flock.TankLitres ||  // ↳ Prüft die Tanktränke
            drinker.Dirt is < 0 or > Flock.WearLimit || drinker.Shut && f.Water != 0)) return false;  // ↳ Eine gesperrte Rinne ist leer
        return f.Litter is not { } litter || litter.Dung is { Length: Flock.Fields } dung &&  // ↳ Prüft die Einstreu, falls vorhanden
            dung.All(g => g is >= 0 and <= Flock.DungLimit) && litter.Wet is >= 0 and <= Flock.WearLimit &&  // ↳ Vier Felder mit begrenzten Werten
            litter.Manure is >= 0 and <= Flock.ManureLimit;  // ↳ Und ein begrenzter Misthaufen
    }  // ↳ Ende von ValidGear
}  // ↳ Ende von Valley
