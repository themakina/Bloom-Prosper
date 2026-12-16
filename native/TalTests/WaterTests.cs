using Bloom;

namespace Tal;

public static class WaterTests
{
    static void Check(bool ok, string detail)
    {
        if (!ok) throw new InvalidOperationException("Wasserbilanz · " + detail);
    }

    static Tile Crop(int id, string name = "radish", int moisture = 0) =>
        new() { Id = id, Crop = name, Soil = new Dirt { Moisture = moisture } };

    public static void Run()
    {
        // The real cultivation step consumes the exact stored percentage, including partial doses.
        var g = new Game(seed: 273);
        var w = new Irrigation();
        Tile a = Crop(100), b = Crop(101);
        g.S.Tiles = [a, b];
        g.S.Weather = g.S.Forecast = "sun";
        Check(w.Can == 0 && w.Reserve == 0 && w.Well == 72 && w.Water(a) == 0, "Handstart");
        Check(w.Fill() == 12 && w.Fill() == 0 && w.Well == 60, "keine Doppelentnahme");
        Check(w.Water(a) == 10 && w.Water(a) == 0 && g.Wet(a) && !a.Water, "Gießen");
        Check(w.Water(b) == 2 && !g.Wet(b) && g.Moisture(b) == 20 && w.Can == 0, "Teilmenge");
        var report = g.Finish();
        Check(report.Log.Grown == 1 && a.Age == 1 && b.Age == 0 &&
            a.Soil.Moisture == 55 && b.Soil.Moisture == 5, "Verbrauch und Verdunstung");
        w.Dawn(false);
        Check(w.Well == 72 && w.Daily == 0 && w.Total == 12 && w.Need(a) == 0, "Folgetag");
        g.Finish();
        Check(a.Ready && w.Need(a) == 0 && w.Need(new Tile()) == 0, "reife und leere Beete");

        w = new Irrigation();
        for (int i = 0; i < 5; i++)
            Check(w.Fill() == 12 && w.Store() == 12, "Tank befüllen");
        Check(w.Fill() == 12 && w.Store() == 0 && w.Reserve == 60 && w.Can == 12, "Tank voll");
        Check(w.Water(Crop(1)) == 10 && w.Fill() == 0 && w.Well == 0, "Tageskontingent");
        w.Dawn(true);
        Check(w.Can == 2 && w.Well == 72 && w.Reserve == 60, "Überlauf und Restmenge");
        w = new Irrigation { Reserve = 5, Auto = false };
        var pumpkin = Crop(3, "pumpkin");
        var radish = Crop(4);
        Check(w.Sprinkle([pumpkin, radish]) == 0 && w.Reserve == 5, "ausgeschaltete Automatik");
        w.Auto = true;
        Check(w.Sprinkle([pumpkin, radish]) == 5 && radish.Soil.Moisture == 50 &&
            pumpkin.Soil.Moisture == 0 && w.Reserve == 0, "ausreichende Einzeldosis");
        var dry = Crop(5, "pumpkin", 55);
        w.Dawn(true);
        Check(w.Reserve == 24 && w.Sprinkle([dry]) == 0, "Schaltschwelle");
        w.Limit = 65;
        var restored = Data.Copy(w);
        Check(restored.Sprinkle([dry, dry, Data.Copy(dry)]) == 1 &&
            restored.Reserve == 23 && restored.Pumped == 6 && restored.Total == 6 &&
            dry.Soil.Moisture == 65 && !dry.Water, "Laden und überlappende Düsen");
        Check(restored.Sprinkle([dry]) == 0 && restored.Reserve == 23, "erneute Sensorabfrage");
        Check(restored.Fill() == 12 && restored.Store() == 12, "Umlagern");
        restored.Dawn(true);
        Check(restored.Fill() == 12 && restored.Store() == 1 && restored.Can == 11, "Teilfüllung");

        Tile near = Crop(201, "tomato", 20), outside = Crop(202, "tomato", 20);
        g.S.Tiles = [near, outside];
        g.S.Weather = "sun";
        Check(restored.Sprinkle([near]) == 4 && g.Wet(near) && !g.Wet(outside), "Reichweite");
        g.Finish();
        Check(near.Age == 1 && near.Soil.Moisture == 0 && outside.Age == 0 &&
            outside.Soil.Moisture == 5, "Verbrauch der Sensordosis");

        foreach (var (key, good) in Data.Book.Goods.Where(x => x.Value.Days > 0))
        for (int moisture = 0; moisture <= 100; moisture++)
        for (int can = 0; can <= 12; can++)
        {
            var plant = Crop(1, key, moisture);
            w = new Irrigation { Can = can };
            decimal litres = w.Water(plant);
            int expected = moisture >= good.Water ? 0 : Math.Min(can, (109 - moisture) / 10);
            Check(litres == expected && w.Can + w.Total == can && w.Daily == litres &&
                plant.Soil.Moisture == Math.Min(100, moisture + litres * 10), key);
        }

        // Closed source/sink balance, including rain overflow, across 100 short simulation years.
        w = new Irrigation();
        decimal received = 0;
        for (int day = 0; day < 5600; day++)
        {
            decimal prior = w.Reserve;
            w.Dawn(day % 5 == 0);
            received += w.Reserve - prior;
            for (int n = 0; n < day % 10; n++)
            {
                received += w.Fill();
                if (n % 3 == 0) w.Store();
                else w.Water(Crop(n + 1, "carrot", day % 44));
            }
            w.Sprinkle([Crop(8, "tomato"), Crop(11, "lavender", 30)]);
            w.Validate();
            Check(received == w.Total + w.Reserve + w.Can, "Langzeitbilanz");
        }

        foreach (var broken in new Irrigation[] {
            new() { Reserve=.005m }, new() { Can = 13 }, new() { Reserve = -1 }, new() { Reserve = 61 }, new() { Well = 73 },
            new() { Daily = 1 }, new() { Daily = 145, Total = 145 }, new() { Pumped = 1 },
            new() { Limit = 0 }, new() { Limit = 101 }, new() { Total = int.MaxValue }
        })
        {
            try { broken.Validate(); }
            catch (InvalidDataException) { continue; }
            throw new InvalidOperationException("Ungültige Wasserbilanz akzeptiert");
        }
    }
}
