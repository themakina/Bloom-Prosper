using System.Globalization;  // ↳ Schreibt Euro-Beträge mit deutschem Komma.
namespace Tal;  // ↳ Ordnet die Messung dem Tal zu.

// BP-066.11 · Börse im Tal gegen die Nachfrage ohne Börse. Der Balance-Versuch spielt jede Welt dreimal mit derselben
// Strategie: ohne Börse, mit der Börse ab dem ersten Tag samt den Nachbarhöfen am Markt (BP-086.02, wie auf neuen Höfen)
// und mit der Börse ohne Nachbarhöfe. Er vergleicht die Kasse nach der ersten Woche, nach 28 Tagen und am Ende Hof für Hof.
// Gleiche Welten machen den Vergleich genauer als getrennte Mittelwerte: Wetter, Saatwürfe und Zufallsfolge bleiben mit
// Börse und Nachbarhöfen gleich. Aufruf: Tal.Tests --boerse-balance <Welten> <Tage>. Gemessen mit 60 Welten über
// 168 Tage, das Ergebnis steht in GAME_BALANCE.md unter „Börse im Tal“.
internal static class MarketBalance  // ↳ Messung ohne Spielregel.
{  // ↳ Beginn von MarketBalance
    static readonly CultureInfo German=CultureInfo.GetCultureInfo("de-DE");  // ↳ Deutsches Komma.
    static uint WorldSeed(int index)=>unchecked(263u+2654435761u*(uint)index);  // ↳ Dieselbe Weltfolge wie die Reihen in BalanceTrials.
    public static void Compare(int worlds,int days){  // ↳ Spielt jede Welt mit und ohne Börse.
        if(worlds<1||days<28)throw new ArgumentException("--boerse-balance Welten Tage, mindestens 28 Tage");  // ↳ Der Vergleich braucht Tag 28.
        var plain=new List<BalanceTrials.Pace>();var course=new List<BalanceTrials.Pace>();var calm=new List<BalanceTrials.Pace>();  // ↳ Ergebnisse der drei Spielweisen.
        for(int i=0;i<worlds;i++){  // ↳ Jede Welt einzeln.
            uint seed=WorldSeed(i);  // ↳ Weltzahl der Reihe.
            plain.Add(BalanceTrials.Play(seed,days,8));  // ↳ Nachfrage ohne Börse wie in der Balance-Messung.
            course.Add(BalanceTrials.Play(seed,days,8,setup:v=>{if(!v.SetMarketCourses(true).Ok)throw new InvalidOperationException("Börse einschalten");}));  // ↳ Dieselbe Welt mit Börse ab dem ersten Tag, die Nachbarhöfe kommen mit.
            calm.Add(BalanceTrials.Play(seed,days,8,setup:v=>{if(!v.SetMarketCourses(true).Ok||!v.SetRivals(false).Ok)throw new InvalidOperationException("Börse ohne Nachbarhöfe");}));  // ↳ Dieselbe Welt mit Börse, aber ohne Nachbarhöfe am Markt.
        }  // ↳ Ende der Welten
        string Gap(List<BalanceTrials.Pace> other,Func<BalanceTrials.Pace,decimal> cash){  // ↳ Unterschied einer Spielweise zur Nachfrage ohne Börse.
            var gaps=plain.Zip(other,(a,b)=>cash(b)-cash(a)).ToArray();  // ↳ Unterschied je Welt.
            decimal mean=plain.Average(cash),gap=gaps.Average();  // ↳ Mittelwerte über alle Welten.
            return $"{gap.ToString("+0.00;−0.00;±0.00",German)} € ({(gap/mean*100).ToString("+0.0;−0.0;±0.0",German)} %, besser {gaps.Count(x=>x>0)}, schlechter {gaps.Count(x=>x<0)})";  // ↳ Betrag, Anteil und Zahl der Welten.
        }  // ↳ Ende von Gap
        string Part(string name,Func<BalanceTrials.Pace,decimal> cash)=>  // ↳ Ein Messpunkt: Mittel ohne Börse und Unterschied beider Spielweisen mit Börse.
            $"{name} ohne Börse {plain.Average(cash).ToString("0.00",German)} €, mit Börse und Nachbarhöfen {Gap(course,cash)}, mit Börse ohne Nachbarhöfe {Gap(calm,cash)}";  // ↳ Mittel, Unterschied und Zahl der Welten je Richtung.
        Console.WriteLine($"BÖRSE BALANCE · {worlds} Welten je {days} Tage, jede Welt ohne Börse, mit Börse und Nachbarhöfen und mit Börse ohne Nachbarhöfe · {Part("Woche 1",p=>p.Week1)} · {Part("Tag 28",p=>p.Season2)} · {Part("Ende",p=>p.End)}");  // ↳ Messzeile für GAME_BALANCE.md.
    }  // ↳ Ende von Compare
}  // ↳ Ende von MarketBalance
