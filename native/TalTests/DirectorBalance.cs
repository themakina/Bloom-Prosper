using System.Globalization;  // ↳ Schreibt Mittelwerte mit deutschem Komma.
using Bloom;  // ↳ Nutzt Ergebnisse und Freigaben des Kerns.
namespace Tal;  // ↳ Ordnet die Messung dem Tal zu.

// BP-088.03 · Spielleitung gegen Dorfrat. Die Messung spielt jede Welt zweimal ohne Eingriff des Spielers: einmal plant
// der Dorfrat mit seiner festen Würfelregel (Bloom Dynamics Klassisch), einmal die Spielleitung nach Lage von Markt und Hof
// (Täglich automatisch, Kernregel ohne Modell). Gezählt werden Markttage und Wanderhändler je 28 Tage, der mittlere
// Abstand zwischen zwei Terminen, Termine mit weniger als zwei freien Tagen neben einem anderen Termin oder Fest und bei
// der Spielleitung die Anlässe. Weil Termine nur über Gästetag und Nachfrage am Termintag wirken, hält eine ähnliche
// Häufigkeit auch die Spielbalance. Aufruf: Tal.Tests --spielleitung-messung <Welten> <Tage>. Das Ergebnis steht in
// GAME_BALANCE.md unter „Spielleitung“.
internal static class DirectorBalance  // ↳ Messung ohne Spielregel.
{  // ↳ Beginn von DirectorBalance
    static readonly CultureInfo German=CultureInfo.GetCultureInfo("de-DE");  // ↳ Deutsches Komma.
    static uint WorldSeed(int index)=>unchecked(263u+2654435761u*(uint)index);  // ↳ Dieselbe Weltfolge wie die Balance-Reihen.
    sealed record Tally(int Markets,int Visits,int Crowded,double Spacing,int Spaced,Dictionary<string,int> Reasons);  // ↳ Ergebnis einer Welt.
    // Spielt eine Welt und sammelt jeden Termin am Morgen seines ersten Tages.
    static Tally Play(uint seed,int days,bool led){  // ↳ led: Spielleitung statt Dorfrat.
        var v=Valley.NewFarm(seed);  // ↳ Neuer Hof mit Dorfleben.
        if(led&&!v.ConfigureMind("dynamics",new(Assistance.Autonomous)).Ok)throw new InvalidOperationException("Bloom Dynamics freigeben");  // ↳ Täglich automatisch.
        var starts=new List<ValleyEventDate>();var reasons=new Dictionary<string,int>(StringComparer.Ordinal);  // ↳ Wählbare Termine und Anlässe.
        int crowded=0;  // ↳ Termine im Gedränge.
        while(v.F.Day<days){  // ↳ Bis zum letzten Tag.
            if(!v.Finish().Ok)throw new InvalidOperationException($"Welt {seed} · Tag {v.F.Day} · Tagesabschluss");  // ↳ Nacht ohne Spielerhandlung.
            if(v.EventToday is not {Spec.Fixed:false} e||e.Start!=v.F.Day)continue;  // ↳ Nur der erste Tag eines wählbaren Termins.
            starts.Add(e);  // ↳ Merkt den Termin.
            var near=v.EventsAhead(e.Start-3,e.End+3).Where(x=>x.Start!=e.Start).ToArray();  // ↳ Andere Termine und Feste in der Nähe.
            if(near.Any(x=>x.End>=e.Start-2&&x.Start<=e.End+2))crowded++;  // ↳ Weniger als zwei freie Tage dazwischen.
            if(led){  // ↳ Anlass der Spielleitung.
                string why=v.DirectorPlanned(e.Key,e.Start)?.Reason??"vom Dorfrat übernommen";  // ↳ Termine aus der Zeit vor der Spielleitung.
                string kind=why.Contains("Börse")||why.Contains("Nachfrage nach")?"Börse":why.Contains("auf dem Hof")?"Hof":why.StartsWith("Viel ",StringComparison.Ordinal)?"Angebot":why.Contains("ohne Termin")?"Ruhe":"sonst";  // ↳ Grobe Art des Anlasses.
                reasons[kind]=reasons.GetValueOrDefault(kind)+1;  // ↳ Zählt die Art.
            }  // ↳ Ende des Anlasses
        }  // ↳ Ende der Tage
        var gaps=starts.Zip(starts.Skip(1),(a,b)=>b.Start-a.Start).ToArray();  // ↳ Abstände zwischen zwei Terminen.
        return new(starts.Count(e=>e.Spec.Kind=="market"),starts.Count(e=>e.Spec.Kind=="visit"),crowded,gaps.Length==0?0:gaps.Average(),gaps.Length,reasons);  // ↳ Ergebnis der Welt.
    }  // ↳ Ende von Play
    public static void Compare(int worlds,int days){  // ↳ Spielt jede Welt mit Dorfrat und mit Spielleitung.
        if(worlds<1||days<28)throw new ArgumentException("--spielleitung-messung Welten Tage, mindestens 28 Tage");  // ↳ Mindestens vier Wochen.
        var council=new List<Tally>();var director=new List<Tally>();  // ↳ Ergebnisse beider Planungen.
        for(int i=0;i<worlds;i++){council.Add(Play(WorldSeed(i),days,false));director.Add(Play(WorldSeed(i),days,true));}  // ↳ Dieselben Welten.
        double per=28d/days;  // ↳ Umrechnung auf vier Wochen.
        string Part(string name,List<Tally> all){  // ↳ Messzeile einer Planung.
            int events=all.Sum(t=>t.Markets+t.Visits);  // ↳ Alle wählbaren Termine.
            double spacing=all.Sum(t=>t.Spacing*t.Spaced)/Math.Max(1,all.Sum(t=>t.Spaced));  // ↳ Mittlerer Abstand über alle Welten.
            return $"{name} {(all.Average(t=>t.Markets)*per).ToString("0.00",German)} Markttage und {(all.Average(t=>t.Visits)*per).ToString("0.00",German)} Händler je 28 Tage, "+  // ↳ Häufigkeit.
                $"Abstand {spacing.ToString("0.0",German)} Tage, Gedränge {(events==0?0:100d*all.Sum(t=>t.Crowded)/events).ToString("0",German)} %";  // ↳ Abstand und Gedränge.
        }  // ↳ Ende von Part
        var why=director.SelectMany(t=>t.Reasons).GroupBy(x=>x.Key).OrderByDescending(g=>g.Sum(x=>x.Value)).Select(g=>$"{g.Key} {g.Sum(x=>x.Value)}");  // ↳ Anlässe der Spielleitung.
        Console.WriteLine($"SPIELLEITUNG MESSUNG · {worlds} Welten je {days} Tage ohne Spielerhandlung · {Part("Dorfrat",council)} · {Part("Spielleitung",director)} · Anlässe {string.Join(", ",why)}");  // ↳ Messzeile für GAME_BALANCE.md.
    }  // ↳ Ende von Compare
}  // ↳ Ende von DirectorBalance
