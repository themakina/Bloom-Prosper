using System.Globalization;  // ↳ Schreibt Euro-Beträge mit deutschem Komma.
namespace Tal;  // ↳ Ordnet die Messung dem Tal zu.

// BP-066.11 · Börse im Tal gegen die Nachfrage ohne Börse. Der Balance-Versuch spielt jede Welt zweimal mit derselben
// Strategie, einmal mit der Börse ab dem ersten Tag, und vergleicht die Kasse nach der ersten Woche, nach 28 Tagen und am
// Ende Hof für Hof. Gleiche Welten machen den Vergleich genauer als zwei getrennte Mittelwerte: Wetter, Saatwürfe und
// Zufallsfolge bleiben mit Börse gleich. Aufruf: Tal.Tests --boerse-balance <Welten> <Tage>. Gemessen mit 60 Welten über
// 168 Tage, das Ergebnis steht in GAME_BALANCE.md unter „Börse im Tal“.
internal static class MarketBalance  // ↳ Messung ohne Spielregel.
{  // ↳ Beginn von MarketBalance
    static readonly CultureInfo German=CultureInfo.GetCultureInfo("de-DE");  // ↳ Deutsches Komma.
    static uint WorldSeed(int index)=>unchecked(263u+2654435761u*(uint)index);  // ↳ Dieselbe Weltfolge wie die Reihen in BalanceTrials.
    public static void Compare(int worlds,int days){  // ↳ Spielt jede Welt mit und ohne Börse.
        if(worlds<1||days<28)throw new ArgumentException("--boerse-balance Welten Tage, mindestens 28 Tage");  // ↳ Der Vergleich braucht Tag 28.
        var plain=new List<BalanceTrials.Pace>();var course=new List<BalanceTrials.Pace>();  // ↳ Ergebnisse beider Spielweisen.
        for(int i=0;i<worlds;i++){  // ↳ Jede Welt einzeln.
            uint seed=WorldSeed(i);  // ↳ Weltzahl der Reihe.
            plain.Add(BalanceTrials.Play(seed,days,8));  // ↳ Nachfrage ohne Börse wie in der Balance-Messung.
            course.Add(BalanceTrials.Play(seed,days,8,setup:v=>{if(!v.SetMarketCourses(true).Ok)throw new InvalidOperationException("Börse einschalten");}));  // ↳ Dieselbe Welt mit Börse ab dem ersten Tag.
        }  // ↳ Ende der Welten
        string Part(string name,Func<BalanceTrials.Pace,decimal> cash){  // ↳ Ein Messpunkt: Mittel ohne Börse und Unterschied mit Börse.
            var gaps=plain.Zip(course,(a,b)=>cash(b)-cash(a)).ToArray();  // ↳ Unterschied je Welt.
            decimal mean=plain.Average(cash),gap=gaps.Average();  // ↳ Mittelwerte über alle Welten.
            return $"{name} ohne Börse {mean.ToString("0.00",German)} €, mit Börse {gap.ToString("+0.00;−0.00;±0.00",German)} € ({(gap/mean*100).ToString("+0.0;−0.0;±0.0",German)} %, besser {gaps.Count(x=>x>0)}, schlechter {gaps.Count(x=>x<0)})";  // ↳ Mittel, Unterschied und Zahl der Welten je Richtung.
        }  // ↳ Ende von Part
        Console.WriteLine($"BÖRSE BALANCE · {worlds} Welten je {days} Tage, jede Welt mit und ohne Börse · {Part("Woche 1",p=>p.Week1)} · {Part("Tag 28",p=>p.Season2)} · {Part("Ende",p=>p.End)}");  // ↳ Messzeile für GAME_BALANCE.md.
    }  // ↳ Ende von Compare
}  // ↳ Ende von MarketBalance
