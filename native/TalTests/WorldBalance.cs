using System.Globalization;  // ↳ Schreibt Euro-Beträge mit deutschem Komma.
namespace Tal;  // ↳ Ordnet die Messung dem Tal zu.

// BP-066.12 · Weltmarkt-Modul gegen die Börse ohne Modul. Jede Welt spielt dreimal mit derselben Strategie und der Börse
// ab dem ersten Tag: ohne Weltmarkt, mit der Probelesung für November 2026 aus der Kernprobe (Gemüse über der Teuerung
// aller Waren) und mit ihrem Spiegelbild um die Teuerung aller Waren (Gemüse darunter). Verglichen wird die Kasse nach der
// ersten Woche, nach 28 Tagen und am Ende Hof für Hof. Wetter, Saatwürfe und Zufallsfolge bleiben in allen drei Läufen
// gleich. Aufruf: Tal.Tests --weltmarkt-balance <Welten> <Tage>. Gemessen mit 60 Welten über 168 Tage, das Ergebnis steht
// in GAME_BALANCE.md unter „Was ändert das Weltmarkt-Modul?“. Die Messung gehört nicht zum Prüflauf.
internal static class WorldBalance  // ↳ Messung ohne Spielregel.
{  // ↳ Beginn von WorldBalance
    static readonly CultureInfo German=CultureInfo.GetCultureInfo("de-DE");  // ↳ Deutsches Komma.
    static uint WorldSeed(int index)=>unchecked(263u+2654435761u*(uint)index);  // ↳ Dieselbe Weltfolge wie die Börsenmessung.
    // Spiegelt jede Gruppe um die Teuerung aller Waren, die Grundstimmung jeder Gruppe kehrt dabei ihr Vorzeichen um.
    static WorldReading Mirror(WorldReading w)=>w with{Rates=w.Rates.ToDictionary(r=>r.Key,r=>2*w.Total-r.Value)};  // ↳ Gegenprobe zur Novemberlesung.
    static Action<Valley> With(WorldReading? reading)=>v=>{  // ↳ Börse ab dem ersten Tag, auf Wunsch mit Lesung.
        if(!v.SetMarketCourses(true).Ok)throw new InvalidOperationException("Börse einschalten");  // ↳ Wie in der Börsenmessung.
        if(reading!=null&&(!v.SetWorldMarket(true).Ok||!v.LinkWorld(reading).Ok))throw new InvalidOperationException("Weltmarkt einschalten");  // ↳ Lesung ab dem ersten Tag.
    };  // ↳ Ende von With
    public static void Compare(int worlds,int days){  // ↳ Spielt jede Welt dreimal.
        if(worlds<1||days<28)throw new ArgumentException("--weltmarkt-balance Welten Tage, mindestens 28 Tage");  // ↳ Der Vergleich braucht Tag 28.
        var high=WorldMarketTests.November;var low=Mirror(high);  // ↳ Beide Lesungen.
        if(!high.Valid()||!low.Valid())throw new InvalidOperationException("Lesung ungültig");  // ↳ Schutz gegen Tippfehler in den Probedaten.
        var plain=new List<BalanceTrials.Pace>();var up=new List<BalanceTrials.Pace>();var down=new List<BalanceTrials.Pace>();  // ↳ Ergebnisse der drei Spielweisen.
        for(int i=0;i<worlds;i++){  // ↳ Jede Welt einzeln.
            uint seed=WorldSeed(i);  // ↳ Weltzahl der Reihe.
            plain.Add(BalanceTrials.Play(seed,days,8,setup:With(null)));  // ↳ Börse ohne Weltmarkt.
            up.Add(BalanceTrials.Play(seed,days,8,setup:With(high)));  // ↳ Gemüse über der Teuerung.
            down.Add(BalanceTrials.Play(seed,days,8,setup:With(low)));  // ↳ Gemüse unter der Teuerung.
        }  // ↳ Ende der Welten
        string Part(string name,List<BalanceTrials.Pace> other,Func<BalanceTrials.Pace,decimal> cash){  // ↳ Unterschied zur Börse ohne Weltmarkt.
            var gaps=plain.Zip(other,(a,b)=>cash(b)-cash(a)).ToArray();  // ↳ Unterschied je Welt.
            decimal mean=plain.Average(cash),gap=gaps.Average();  // ↳ Mittelwerte über alle Welten.
            return $"{name} {gap.ToString("+0.00;−0.00;±0.00",German)} € ({(gap/mean*100).ToString("+0.0;−0.0;±0.0",German)} %, besser {gaps.Count(x=>x>0)}, schlechter {gaps.Count(x=>x<0)})";  // ↳ Ein Messpunkt.
        }  // ↳ Ende von Part
        string Row(string name,List<BalanceTrials.Pace> other)=>$"{name}: {Part("Woche 1",other,p=>p.Week1)}, {Part("Tag 28",other,p=>p.Season2)}, {Part("Ende",other,p=>p.End)}";  // ↳ Drei Messpunkte einer Lesung.
        Console.WriteLine($"WELTMARKT BALANCE · {worlds} Welten je {days} Tage mit Börse · ohne Weltmarkt nach einer Woche {plain.Average(p=>p.Week1).ToString("0.00",German)} €, an Tag 28 {plain.Average(p=>p.Season2).ToString("0.00",German)} €, am Ende {plain.Average(p=>p.End).ToString("0.00",German)} € · "+  // ↳ Grundlage.
            $"{Row("Gemüse über der Teuerung",up)} · {Row("Gemüse darunter",down)}");  // ↳ Messzeile für GAME_BALANCE.md.
    }  // ↳ Ende von Compare
}  // ↳ Ende von WorldBalance
