using Godot;  // ↳ Farben und Schrift des Clients.
using Bloom;  // ↳ Geldbeträge und Medaillen.
namespace Tal;  // ↳ Ordnet die Seite dem Tal zu.

// BP-086.04 · Seite „Höfe im Jahresvergleich“ im Talboten. Für jedes gespeicherte Jahr stehen die vier Höfe des Tals nach
// Umsatz geordnet mit Ergebnis, verkauften Feldfrüchten und Marktanteil, darunter Medaillen der Dorfschau und Ansehen
// deines Hofs am Jahresende. Die Seite rechnet nichts selbst: Jahresstände und Vergleich stammen aus TalCore/RivalYears.cs.
// Einstiege: die Zeile „Jahresvergleich · Jahr …“ im Talboten in der ersten Woche eines neuen Jahres und die Hofsuche unter
// „Jahresvergleich“, „Rangliste“ und „Platzierung“. Ein Fensterwechsel führt zurück zur Tagesausgabe.
public partial class Hud  // ↳ Erweitert die Oberfläche um die Seite im Talboten.
{  // ↳ Beginn von Hud
    bool paperRace;  // ↳ Wahr, solange der Talbote den Jahresvergleich zeigt. Jeder Fensterwechsel setzt zurück.
    int paperYear;  // ↳ Gezeigtes Jahr, 0 ohne vollständigen Vergleich.
    int[] raceYears=[];string[] raceTabs=[];  // ↳ Reiter der Jahre, nur bei neuen Jahren neu, weil TabStrip die Breiten je Titelliste merkt.
    internal bool RaceShown=>paperRace&&App.Panel=="paper";  // ↳ Für die Proben.
    internal int RaceYear=>paperYear;  // ↳ Für die Proben: das gezeigte Jahr.
    internal YearRace? ShownRace{get;private set;}  // ↳ Für die Proben: der zuletzt gezeichnete Vergleich, null auf der Tagesausgabe und ohne vollständiges Jahr.
    internal string ShownRaceNote{get;private set;}="";  // ↳ Für die Proben: die zuletzt gezeichnete Erklärung ohne vollständiges Jahr.
    // Für die Breitenprobe: Breite eines Texts in der Titelschrift der Seite.
    internal float RaceTitleWidth(string text,int size)=>display.GetStringSize(text,fontSize:size).X;  // ↳ Wie RivalNameWidth, mit wählbarer Größe.
    internal const int RaceSales=132;  // ↳ Spalte für den Umsatz rechts neben dem Namen.
    internal const int RaceHeight=610;  // ↳ Höhe der Seite wie die Ansicht Weltmarkt der Börse.
    internal const string RaceIntro="Umsatz aller Verkäufe, Ergebnis nach allen Kosten, Stück und Anteil der verkauften Feldfrüchte.";  // ↳ Was die Zahlen zählen, zwei Zeilen.
    internal const string RaceNote="Die Nachbarhöfe zählen aus ihren Betriebsbüchern vom ersten Morgen jedes Jahres. Der Vergleich ändert keine Preise.";  // ↳ Herkunft und Wirkung, höchstens drei Zeilen.
    internal const string RaceEmpty="Noch kein Jahresvergleich";  // ↳ Kopfzeile ohne vollständiges Jahr.

    // Für die Hofsuche: Talbote mit der Seite des Jahresvergleichs, jüngstes vollständiges Jahr zuerst.
    internal void OpenYearPaper(){App.Open("paper");ShowRace(0);}  // ↳ Öffnen setzt zurück, danach die Seite wählen.
    // Zeigt den Vergleich eines Jahres. Ohne dieses Jahr das jüngste vollständige, ohne Vergleich die Erklärung.
    void ShowRace(int year){var years=V.RaceYears;paperRace=true;paperYear=years.Contains(year)?year:years.Count>0?years[^1]:0;}  // ↳ Kein Spielzustand, nur die Ansicht.

    // Für Seite und Breitenprobe: Platz und Name, rechts der Umsatz, darunter Ergebnis, Stück und Anteil.
    internal static (string Name,string Sales,string Detail) RaceRow(YearRun r,int place)=>  // ↳ Eine Zeile je Hof.
        ($"{place}. {r.Name}",Euro.Show(r.Sales),$"Ergebnis {Euro.Show(r.Result,true)}   ·   {r.Units} Stück   ·   Anteil {r.Share} %");  // ↳ Dieselben Beträge wie im Hofbuch.
    // Für Seite und Breitenprobe: Medaillen deines Hofs in den Dorfschauen des Jahres.
    internal static string RaceMedals(MedalCount m)=>m.Entries==0?"Dorfschau: keine Teilnahme in diesem Jahr":  // ↳ Ohne Teilnahme.
        $"Dorfschau: {m.Gold} Gold, {m.Silver} Silber, {m.Bronze} Bronze bei {m.Entries} {(m.Entries==1?"Teilnahme":"Teilnahmen")}";  // ↳ Medaillen und Teilnahmen.
    // Für Seite und Breitenprobe: Ansehen deines Hofs am letzten Tag des Jahres.
    internal static string RaceStanding(YearRace r)=>$"Ansehen am Jahresende: {r.Standing}, {r.Points} {(r.Points==1?"Punkt":"Punkte")}";  // ↳ Titel und Punkte wie in der Hofchronik.
    // Für Seite und Probe: Zeitraum des Jahres.
    internal static string RaceSpan(YearRace r)=>$"Jahr {r.Year}   ·   Tag {r.From} bis {r.To}";  // ↳ Erster und letzter Tag.

    void YearPaper(){  // ↳ Zeichnet die Seite statt der Tagesausgabe.
        Side($"Der Talbote   /   Tag {F.Day}","Höfe im Jahresvergleich",RaceHeight);  // ↳ Rahmen wie die übrigen Seitenfenster.
        var race=paperYear>0?V.Race(paperYear):null;  // ↳ Vergleich aus den gespeicherten Ständen.
        ShownRace=race;ShownRaceNote=race==null?V.RaceNote():"";  // ↳ Genau das, was die Seite zeichnet.
        if(race==null){  // ↳ Noch kein vollständiges Jahr oder ein älterer Hof.
            T(RaceEmpty,Left,238,Span,17,Ink,false,true);  // ↳ Kopfzeile.
            Hint(ShownRaceNote,Left,270,Span,Ink,16,21);  // ↳ Wann der erste Vergleich erscheint.
            RaceLinks();return;  // ↳ Nur die Rückwege.
        }  // ↳ Ende ohne Vergleich
        T(RaceSpan(race),Left,238,Span,17,Ink,false,true);  // ↳ Jahr und Tage.
        Hint(RaceIntro,Left,264,Span,Fade,14,18);  // ↳ Was gezählt wird, zwei Zeilen.
        for(int i=0;i<race.Runs.Length;i++){  // ↳ Vier Höfe nach Umsatz.
            var run=race.Runs[i];var row=RaceRow(run,i+1);float y=314+i*50;bool home=run.Farm<0;  // ↳ Dein Hof grün.
            T(row.Name,Left,y,Span-RaceSales,16,home?Green:Ink,false,true);  // ↳ Platz und Name.
            T(row.Sales,Left+Span-RaceSales,y,RaceSales,15,home?Green:Ink,false,false,true);  // ↳ Umsatz rechtsbündig.
            T(row.Detail,Left,y+21,Span,RivalSize(row.Detail,14),Sub);  // ↳ Ergebnis, Stück und Anteil.
        }  // ↳ Ende der Höfe
        T(RaceMedals(race.Medals),Left,516,Span,RivalSize(RaceMedals(race.Medals),14),Ink);  // ↳ Medaillen deines Hofs.
        T(RaceStanding(race),Left,538,Span,RivalSize(RaceStanding(race),14),Ink);  // ↳ Ansehen deines Hofs.
        Hint(RaceNote,Left,564,Span,Fade,14,18);  // ↳ Herkunft der Zahlen, höchstens drei Zeilen bis vor die Reiter.
        var years=V.RaceYears;  // ↳ Höchstens drei Jahre.
        if(years.Count>1)TabStrip(Left,622,Span,36,RaceTabs(years),years.ToList().IndexOf(race.Year),i=>paperYear=raceYears[i],size:15);  // ↳ Wechsel zwischen den Jahren.
        RaceLinks();  // ↳ Rückwege.
    }  // ↳ Ende von YearPaper
    // Reiter „Jahr …“ für die gespeicherten Jahre, dieselbe Titelliste, solange sich die Jahre nicht ändern.
    string[] RaceTabs(IReadOnlyList<int> years){  // ↳ TabStrip merkt die Breiten je Titelliste.
        if(!raceYears.SequenceEqual(years)){raceYears=years.ToArray();raceTabs=raceYears.Select(y=>$"Jahr {y}").ToArray();}  // ↳ Nur bei neuen Jahren neu.
        return raceTabs;  // ↳ Unveränderte Liste.
    }  // ↳ Ende von RaceTabs
    // Unten zwei Verweise: zurück zur Tagesausgabe und zu den Nachbarhöfen am Markt.
    void RaceLinks(){  // ↳ An derselben Stelle wie in der Ansicht Weltmarkt.
        float half=(Span-8)/2;  // ↳ Zwei gleich breite Verweise.
        LinkButton(Left,678,half,36,"Zur Tagesausgabe",()=>paperRace=false,size:15,control:"Zur Tagesausgabe");  // ↳ Zurück zur Ausgabe des Tages.
        LinkButton(Left+half+8,678,half,36,"Nachbarhöfe",()=>App.Open("rivals"),size:15,control:"Nachbarhöfe",advice:"Felder, Kassen und Lieferungen der drei Höfe");  // ↳ Zum Fenster der Nachbarhöfe.
    }  // ↳ Ende von RaceLinks
}  // ↳ Ende von Hud
