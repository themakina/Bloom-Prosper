using Bloom;  // ↳ Importiert Bloom

namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public static class WaterTests  // ↳ Definiert die Klasse WaterTests
{  // ↳ Beginn von WaterTests
    static void Check(bool ok, string detail)  // ↳ Definiert die Aktion Check
    {  // ↳ Beginn von Check
        if (!ok) throw new InvalidOperationException("Wasserbilanz · " + detail);  // ↳ Bricht mit new InvalidOperationException… ab, falls !ok
    }  // ↳ Ende von Check

    static Tile Crop(int id, string name = "radish", int moisture = 0) =>  // ↳ Crop liefert eine neue Instanz mit ()
        new() { Id = id, Crop = name, Soil = new Dirt { Moisture = moisture } };  // ↳ Ergänzt die Deklaration von Crop

    public static void Run()  // ↳ Definiert die Aktion Run
    {  // ↳ Beginn von Run
        // The real cultivation step consumes the exact stored percentage, including partial doses.
        var g = new Game(seed: 273);  // ↳ Initialisiert g mit ein neues Objekt vom Typ Game
        var w = new Irrigation();  // ↳ Initialisiert w mit ein neues Objekt vom Typ Irrigation
        Tile a = Crop(100), b = Crop(101);  // ↳ Legt a, b vom Typ Tile an
        g.S.Tiles = [a, b];  // ↳ Setzt g.S.Tiles auf [a, b]
        g.S.Weather = g.S.Forecast = "sun";  // ↳ Setzt g.S.Weather auf g.S.Forecast = "sun"
        Check(w.Can == 0 && w.Reserve == 0 && w.Well == 72 && w.Water(a) == 0, "Handstart");  // ↳ Prüft „Handstart“
        Check(w.Fill() == 12 && w.Fill() == 0 && w.Well == 60, "keine Doppelentnahme");  // ↳ Prüft „keine Doppelentnahme“
        Check(w.Water(a) == 10 && w.Water(a) == 0 && g.Wet(a) && !a.Water, "Gießen");  // ↳ Prüft „Gießen“
        Check(w.Water(b) == 2 && !g.Wet(b) && g.Moisture(b) == 20 && w.Can == 0, "Teilmenge");  // ↳ Prüft „Teilmenge“
        var report = g.Finish();  // ↳ Initialisiert report mit g.Finish()
        Check(report.Log.Grown == 1 && a.Age == 1 && b.Age == 0 &&  // ↳ Prüft „Verbrauch und Verdunstung“
            a.Soil.Moisture == 55 && b.Soil.Moisture == 5, "Verbrauch und Verdunstung");  // ↳ Verknüpft die Teilausdrücke mit ==
        w.Dawn(false);  // ↳ Ruft w.Dawn mit false auf
        Check(w.Well == 72 && w.Daily == 0 && w.Total == 12 && w.Need(a) == 0, "Folgetag");  // ↳ Prüft „Folgetag“
        g.Finish();  // ↳ Ruft g.Finish auf
        Check(a.Ready && w.Need(a) == 0 && w.Need(new Tile()) == 0, "reife und leere Beete");  // ↳ Prüft „reife und leere Beete“

        w = new Irrigation();  // ↳ Setzt w auf ein neues Objekt vom Typ Irrigation
        for (int i = 0; i < 5; i++)  // ↳ Wiederholt den Schritt, solange i < 5
            Check(w.Fill() == 12 && w.Store() == 12, "Tank befüllen");  // ↳ Prüft „Tank befüllen“
        Check(w.Fill() == 12 && w.Store() == 0 && w.Reserve == 60 && w.Can == 12, "Tank voll");  // ↳ Prüft „Tank voll“
        Check(w.Water(Crop(1)) == 10 && w.Fill() == 0 && w.Well == 0, "Tageskontingent");  // ↳ Prüft „Tageskontingent“
        w.Dawn(true);  // ↳ Ruft w.Dawn mit true auf
        Check(w.Can == 2 && w.Well == 72 && w.Reserve == 60, "Überlauf und Restmenge");  // ↳ Prüft „Überlauf und Restmenge“
        w = new Irrigation { Reserve = 5, Auto = false };  // ↳ Setzt w auf ein neues Objekt vom Typ Irrigation
        var pumpkin = Crop(3, "pumpkin");  // ↳ Initialisiert pumpkin mit Crop(3, "pumpkin")
        var radish = Crop(4);  // ↳ Initialisiert radish mit Crop(4)
        Check(w.Sprinkle([pumpkin, radish]) == 0 && w.Reserve == 5, "ausgeschaltete Automatik");  // ↳ Prüft „ausgeschaltete Automatik“
        w.Auto = true;  // ↳ Setzt w.Auto auf true
        Check(w.Sprinkle([pumpkin, radish]) == 5 && radish.Soil.Moisture == 50 &&  // ↳ Prüft „ausreichende Einzeldosis“
            pumpkin.Soil.Moisture == 0 && w.Reserve == 0, "ausreichende Einzeldosis");  // ↳ Verknüpft die Teilausdrücke mit ==
        var dry = Crop(5, "pumpkin", 55);  // ↳ Initialisiert dry mit Crop(5, "pumpkin", 55)
        w.Dawn(true);  // ↳ Ruft w.Dawn mit true auf
        Check(w.Reserve == 24 && w.Sprinkle([dry]) == 0, "Schaltschwelle");  // ↳ Prüft „Schaltschwelle“
        w.Limit = 65;  // ↳ Setzt w.Limit auf 65
        var restored = Data.Copy(w);  // ↳ Initialisiert restored mit Data.Copy(w)
        Check(restored.Sprinkle([dry, dry, Data.Copy(dry)]) == 1 &&  // ↳ Prüft „Laden und überlappende Düsen“
            restored.Reserve == 23 && restored.Pumped == 6 && restored.Total == 6 &&  // ↳ Verknüpft die Teilausdrücke mit ==
            dry.Soil.Moisture == 65 && !dry.Water, "Laden und überlappende Düsen");  // ↳ Verknüpft die Teilausdrücke mit ==
        Check(restored.Sprinkle([dry]) == 0 && restored.Reserve == 23, "erneute Sensorabfrage");  // ↳ Prüft „erneute Sensorabfrage“
        Check(restored.Fill() == 12 && restored.Store() == 12, "Umlagern");  // ↳ Prüft „Umlagern“
        restored.Dawn(true);  // ↳ Ruft restored.Dawn mit true auf
        Check(restored.Fill() == 12 && restored.Store() == 1 && restored.Can == 11, "Teilfüllung");  // ↳ Prüft „Teilfüllung“

        Tile near = Crop(201, "tomato", 20), outside = Crop(202, "tomato", 20);  // ↳ Legt near, outside vom Typ Tile an
        g.S.Tiles = [near, outside];  // ↳ Setzt g.S.Tiles auf [near, outside]
        g.S.Weather = "sun";  // ↳ Setzt g.S.Weather auf "sun"
        Check(restored.Sprinkle([near]) == 4 && g.Wet(near) && !g.Wet(outside), "Reichweite");  // ↳ Prüft „Reichweite“
        g.Finish();  // ↳ Ruft g.Finish auf
        Check(near.Age == 1 && near.Soil.Moisture == 0 && outside.Age == 0 &&  // ↳ Prüft „Verbrauch der Sensordosis“
            outside.Soil.Moisture == 5, "Verbrauch der Sensordosis");  // ↳ Verknüpft die Teilausdrücke mit ==

        foreach (var (key, good) in Data.Book.Goods.Where(x => x.Value.Days > 0))  // ↳ Setzt Run fort
        for (int moisture = 0; moisture <= 100; moisture++)  // ↳ Wiederholt den Schritt, solange moisture <= 100
        for (int can = 0; can <= 12; can++)  // ↳ Wiederholt den Schritt, solange can <= 12
        {  // ↳ Beginn von Zählschleife
            var plant = Crop(1, key, moisture);  // ↳ Initialisiert plant mit Crop(1, key, moisture)
            w = new Irrigation { Can = can };  // ↳ Setzt w auf ein neues Objekt vom Typ Irrigation
            decimal litres = w.Water(plant);  // ↳ Initialisiert litres mit w.Water(plant)
            int expected = moisture >= good.Water ? 0 : Math.Min(can, (109 - moisture) / 10);  // ↳ Initialisiert expected mit je nach moisture >= good.Water entweder 0 oder Math.Min(can,…
            Check(litres == expected && w.Can + w.Total == can && w.Daily == litres &&  // ↳ Prüft litres == expected && w.Can + w…
                plant.Soil.Moisture == Math.Min(100, moisture + litres * 10), key);  // ↳ Verknüpft die Teilausdrücke mit ==
        }  // ↳ Ende von Zählschleife

        // Closed source/sink balance, including rain overflow, across 100 short simulation years.
        w = new Irrigation();  // ↳ Setzt w auf ein neues Objekt vom Typ Irrigation
        decimal received = 0;  // ↳ Initialisiert received mit 0
        for (int day = 0; day < 5600; day++)  // ↳ Wiederholt den Schritt, solange day < 5600
        {  // ↳ Beginn von Zählschleife
            decimal prior = w.Reserve;  // ↳ Initialisiert prior mit w.Reserve
            w.Dawn(day % 5 == 0);  // ↳ Ruft w.Dawn mit day % 5 == 0 auf
            received += w.Reserve - prior;  // ↳ Ergänzt received um w.Reserve - prior
            for (int n = 0; n < day % 10; n++)  // ↳ Wiederholt den Schritt, solange n < day % 10
            {  // ↳ Beginn von Zählschleife
                received += w.Fill();  // ↳ Ergänzt received um w.Fill()
                if (n % 3 == 0) w.Store();  // ↳ Ruft w.Store auf, falls n % 3 == 0
                else w.Water(Crop(n + 1, "carrot", day % 44));  // ↳ Führt den Alternativzweig aus
            }  // ↳ Ende von Zählschleife
            w.Sprinkle([Crop(8, "tomato"), Crop(11, "lavender", 30)]);  // ↳ Ruft w.Sprinkle auf
            w.Validate();  // ↳ Ruft w.Validate auf
            Check(received == w.Total + w.Reserve + w.Can, "Langzeitbilanz");  // ↳ Prüft „Langzeitbilanz“
        }  // ↳ Ende von Zählschleife

        foreach (var broken in new Irrigation[] {  // ↳ Verarbeitet jedes broken aus new Irrigation[] { new() { Reserve=.005m }…
            new() { Reserve=.005m }, new() { Can = 13 }, new() { Reserve = -1 }, new() { Reserve = 61 }, new() { Well = 73 },  // ↳ Ergänzt die Deklaration von Schleife über new Irrigation[] { new() {…
            new() { Daily = 1 }, new() { Daily = 145, Total = 145 }, new() { Pumped = 1 },  // ↳ Ergänzt die Deklaration von Schleife über new Irrigation[] { new() {…
            new() { Limit = 0 }, new() { Limit = 101 }, new() { Total = int.MaxValue }  // ↳ Ergänzt die Deklaration von Schleife über new Irrigation[] { new() {…
        })  // ↳ Ende von Anfangswerte
        {  // ↳ Beginn von Schleife über new Irrigation[] { new() {…
            try { broken.Validate(); }  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
            catch (InvalidDataException) { continue; }  // ↳ Behandelt InvalidDataException
            throw new InvalidOperationException("Ungültige Wasserbilanz akzeptiert");  // ↳ Lehnt die Eingabe mit InvalidOperationException ab
        }  // ↳ Ende von Schleife über new Irrigation[] { new() {…
    }  // ↳ Ende von Run
}  // ↳ Ende von WaterTests
