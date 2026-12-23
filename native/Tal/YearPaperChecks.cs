using Godot;  // ↳ Eingabefelder der Hofsuche.
using Bloom;  // ↳ Geldbeträge und Medaillen.
namespace Tal;  // ↳ Ordnet die Probe dem Tal zu.

public partial class Main  // ↳ Clientprobe im Spieldurchlauf.
{  // ↳ Beginn von Main
    // BP-086.04 · Seite „Höfe im Jahresvergleich“ im Talboten. Geprüft werden ein neuer Hof ohne vollständiges Jahr mit der
    // Erklärung aus der Hofsuche, die Zeile im Talboten am ersten Morgen von Jahr 2 mit Verweis zur Seite, die gezeichneten
    // Werte aus dem Kern, die Breite aller Zeilen mit den längsten Namen und größten Beträgen, die Reiter zwischen zwei Jahren,
    // die Rückwege zur Tagesausgabe und zu den Nachbarhöfen, der Rückfall auf die Tagesausgabe nach einem Fensterwechsel,
    // die Hofsuche nach der ersten Woche und die Regeln für Bedienelemente. Ansehen ändert den Hof nicht.
    IEnumerable<int> YearPaperChecks(){  // ↳ Läuft als eigener Abschnitt des Spieldurchlaufs.
        phase="Jahresvergleich im Talboten";  // ↳ Name im Fehlerfall.
        const float span=347;  // ↳ Breite der Seitenfenster.
        void Fits(string text,int size,float width,string where)=>Must(Ui.MarketWidth(text,size)<=width,$"Text passt nicht · {where} · {text}");  // ↳ Normale Schrift.
        void Title(string text,int size,float width,string where)=>Must(Ui.RaceTitleWidth(text,size)<=width,$"Text passt nicht · {where} · {text}");  // ↳ Titelschrift.
        static string Same(YearRace r)=>$"{r.Year}:{r.From}:{r.To}:"+string.Join("/",r.Runs.Select(x=>$"{x.Farm}:{x.Name}:{x.Sales}:{x.Result}:{x.Units}:{x.Share}"))+$":{r.Medals}:{r.Points}:{r.Standing}";  // ↳ Datensätze mit Feldern vergleichen nur Verweise.
        IEnumerable<int> Search(string term,string entry){  // ↳ Hofsuche wie über die Tastatur.
            Open("find");yield return 0;  // ↳ Suchfenster.
            var global=Ui.Widget<LineEdit>("global");global.GrabFocus();global.Text=term;global.EmitSignal(LineEdit.SignalName.TextChanged,global.Text);yield return 0;  // ↳ Suchbegriff.
            Hit("Treffer "+entry);yield return 0;yield return 0;  // ↳ Treffer öffnen.
        }  // ↳ Ende von Search

        // Neuer Hof ohne vollständiges Jahr: Die Hofsuche führt zur Seite mit der Erklärung, ohne Zeile in der Tagesausgabe.
        var fresh=Valley.NewFarm(263);fresh.Game.SetLength(7);  // ↳ Ein Jahr mit 28 Tagen.
        LoadWorld(fresh);yield return 0;  // ↳ Erster Tag.
        int issues=Ui.FaceIssues.Count;  // ↳ Bisherige Befunde der Bedienregeln.
        foreach(var frame in Search("Jahresvergleich","Höfe im Jahresvergleich"))yield return frame;  // ↳ Über die Hofsuche.
        Must(Panel=="paper"&&Ui.RaceShown&&Ui.RaceYear==0&&Ui.ShownRace==null&&Ui.ShownRaceNote==V.RaceNote()&&  // ↳ Erklärung aus dem Kern.
            Ui.ShownRaceNote=="Den Jahresvergleich druckt der Talbote, sobald die Nachbarhöfe mit der Börse im Tal wirtschaften."&&Ui.HasAction("Zur Tagesausgabe")&&Ui.HasAction("Nachbarhöfe"),
            "Hofsuche am ersten Tag führt zur Erklärung");  // ↳ Die Betriebe entstehen erst am ersten Morgen.
        Must(Ui.Rows(V.RaceNote(),span,16,true).Count<=4,"Erklärung in höchstens vier Zeilen");  // ↳ Platz bis zu den Verweisen.
        int regions=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Regeln für Bedienelemente.
        Hit("Zur Tagesausgabe");yield return 0;yield return 0;  // ↳ Rückweg.
        Must(Panel=="paper"&&!Ui.RaceShown&&Ui.ShownRace==null&&!Ui.HasAction("Talbote Jahresvergleich")&&V.YearLine()=="","Tagesausgabe ohne Zeile zum Jahresvergleich");  // ↳ Noch kein Jahr.
        for(int night=0;night<3;night++){Must(Act(V.Finish()),"Tagesabschluss");yield return 0;}  // ↳ Die Betriebe sind gegründet.
        foreach(var frame in Search("Rangliste","Höfe im Jahresvergleich"))yield return frame;  // ↳ Zweites Stichwort.
        Must(Ui.RaceShown&&Ui.ShownRace==null&&Ui.ShownRaceNote=="Der Talbote vergleicht die Höfe am ersten Morgen jedes neuen Jahres, zum ersten Mal am ersten Morgen von Jahr 2.",
            "Vor dem ersten Jahreswechsel nennt die Seite den ersten Morgen von Jahr 2");  // ↳ Wann es soweit ist.
        Open("");yield return 0;  // ↳ Fenster schließen.

        // Erster Morgen von Jahr 2: Zeile mit Verweis, Seite mit den Werten aus dem Kern.
        var v=Valley.NewFarm(263);v.Game.SetLength(7);while(v.F.Day<29)Must(v.Finish().Ok,"Tagesabschluss bis Jahr 2");  // ↳ Vier Jahreszeiten zu sieben Tagen.
        LoadWorld(v);Open("paper");yield return 0;yield return 0;  // ↳ Talbote am ersten Morgen.
        var head=V.YearHeadline();  // ↳ Kopf und Plätze.
        Must(head.Head=="Jahresvergleich · Jahr 1"&&V.Edition().Contains(V.YearLine())&&Ui.HasAction("Talbote Jahresvergleich")&&Ui.PaperRows(V.YearLine())==2,"Zeile mit Verweis im Talboten");  // ↳ Zwei Zeilen wie die übrigen Verweise.
        Fits(head.Head,16,span,"Kopf im Talboten");Fits(head.Detail,15,span,"Plätze im Talboten");  // ↳ Beide Zeilen der Ausgabe.
        var last=new YearRace(9,1,28,[new(0,"",3,3,0,0),new(1,"",2,2,0,0),new(2,"",1,1,0,0),new(-1,"Dein Hof",0,0,0,0)],new(0,0,0,0),0,"");  // ↳ Dein Hof auf Platz 4 in beiden Wertungen.
        Must(last.SalesPlace(-1)==4&&last.ResultPlace(-1)==4,"Platz 4 in beiden Wertungen");Fits(Valley.RaceDetail(last),15,span,"Plätze");  // ↳ Die breitesten Ziffern.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Regeln für Bedienelemente mit fünf Zeilen.
        var untouched=ValleyStore.Encode(V);  // ↳ Stand vor dem Ansehen.
        Hit("Talbote Jahresvergleich");yield return 0;yield return 0;  // ↳ Verweis öffnen.
        var race=V.Race(1)!;  // ↳ Vergleich aus dem Kern.
        Must(Panel=="paper"&&Ui.RaceShown&&Ui.RaceYear==1&&Ui.ShownRace is {} shown&&Same(shown)==Same(race)&&!Ui.HasAction("Jahr 1"),"Seite zeigt den Vergleich von Jahr 1 aus dem Kern, ohne Reiter");  // ↳ Ein Jahr.
        Title(Hud.RaceSpan(race),17,span,"Zeitraum");  // ↳ Kopfzeile der Seite.
        for(int i=0;i<race.Runs.Length;i++){  // ↳ Vier Höfe.
            var row=Hud.RaceRow(race.Runs[i],i+1);  // ↳ Zeilen wie gezeichnet.
            Title(row.Name,16,span-Hud.RaceSales,"Name");Fits(row.Sales,15,Hud.RaceSales,"Umsatz");Fits(row.Detail,Ui.RivalSize(row.Detail,14),span,"Ergebnis");  // ↳ Jede Spalte.
        }  // ↳ Ende der Höfe
        Must(race.Runs.Count(r=>r.Farm<0)==1&&race.Runs.Select(r=>r.Farm).Order().SequenceEqual([-1,0,1,2]),"Vier Höfe mit deinem Hof");  // ↳ Vollständig.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Regeln für Bedienelemente auf der Seite.
        // Längste Namen und größte Beträge in jeder Zeilenform.
        int lines=0;  // ↳ Geprüfte Zeilen.
        foreach(int farm in new[]{-1,0,1,2}){  // ↳ Jeder Name.
            string name=farm<0?"Dein Hof":Valley.EstateName(farm);  // ↳ Wie im Kern.
            foreach(decimal result in new[]{-99_999.99m,99_999.99m}){  // ↳ Verlust und Gewinn.
                var row=Hud.RaceRow(new YearRun(farm,name,99_999.99m,result,99_999,100),4);  // ↳ Größte Werte auf Platz 4.
                Title(row.Name,16,span-Hud.RaceSales,"Name");Fits(row.Sales,15,Hud.RaceSales,"Umsatz");Fits(row.Detail,Ui.RivalSize(row.Detail,14),span,"Ergebnis");lines+=3;  // ↳ Alle Spalten.
            }  // ↳ Ende der Beträge
        }  // ↳ Ende der Namen
        foreach(var m in new MedalCount[]{new(0,0,0,0),new(1,0,0,1),new(99,99,99,999)}){string text=Hud.RaceMedals(m);Fits(text,Ui.RivalSize(text,14),span,"Medaillen");lines++;}  // ↳ Ohne, eine und viele.
        foreach(var (points,title) in HonourBook.Ranks){string text=Hud.RaceStanding(new YearRace(9,1,28,[],new(0,0,0,0),Math.Max(points,HonourBook.Total),title));Fits(text,Ui.RivalSize(text,14),span,"Ansehen");lines++;}  // ↳ Jeder Rang mit allen Punkten.
        Title(Hud.RaceSpan(new YearRace(99,9_999,9_999,[],new(0,0,0,0),0,"")),17,span,"Zeitraum");  // ↳ Lange Tagesangaben.
        int intro=Ui.Rows(Hud.RaceIntro,span,14,true).Count,note=Ui.Rows(Hud.RaceNote,span,14,true).Count;  // ↳ Zeilen im gemeinsamen Umbruch.
        Must(intro<=2&&note<=3,$"Einleitung in höchstens zwei Zeilen ({intro}), Hinweis in höchstens drei ({note})");  // ↳ Platz bis zu den Höfen und zu den Reitern.
        Hit("Nachbarhöfe");yield return 0;yield return 0;  // ↳ Zu den Betrieben.
        Must(Panel=="rivals"&&!Ui.RaceShown,"Verweis zu den Nachbarhöfen");  // ↳ Anderes Fenster.
        Hit("Zum Talboten");yield return 0;yield return 0;  // ↳ Rückweg der Nachbarhöfe.
        Must(Panel=="paper"&&!Ui.RaceShown&&Ui.HasAction("Talbote Jahresvergleich"),"Nach dem Fensterwechsel wieder die Tagesausgabe");  // ↳ Jeder Fensterwechsel setzt zurück.
        Hit("Talbote Jahresvergleich");yield return 0;yield return 0;Hit("Zur Tagesausgabe");yield return 0;yield return 0;  // ↳ Hin und zurück.
        Must(Panel=="paper"&&!Ui.RaceShown&&Ui.ShownRace==null,"Rückweg zur Tagesausgabe");  // ↳ Im selben Fenster.
        Open("");yield return 0;  // ↳ Fenster schließen.
        Must(ValleyStore.Encode(V).SequenceEqual(untouched),"Ansehen ändert den Hof nicht");  // ↳ Nur gelesen.

        // Zweites Jahr: Reiter zwischen den Jahren, nach der ersten Woche nur noch über die Hofsuche.
        while(V.F.Day<64){Must(Act(V.Finish()),"Tagesabschluss bis Jahr 3");yield return 0;}  // ↳ Zweite Woche von Jahr 3.
        Open("paper");yield return 0;yield return 0;  // ↳ Tagesausgabe.
        Must(V.YearLine()==""&&!Ui.HasAction("Talbote Jahresvergleich")&&V.RaceYears.SequenceEqual([1,2]),"Nach der ersten Woche keine Zeile mehr");  // ↳ Sieben Tage.
        foreach(var frame in Search("Platzierung","Höfe im Jahresvergleich"))yield return frame;  // ↳ Drittes Stichwort.
        Must(Ui.RaceShown&&Ui.RaceYear==2&&Ui.ShownRace is {} second&&Same(second)==Same(V.Race(2)!)&&Ui.HasAction("Jahr 1")&&Ui.HasAction("Jahr 2"),"Hofsuche zeigt das jüngste Jahr mit Reitern");  // ↳ Zwei Jahre.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Regeln mit Reitern.
        Hit("Jahr 1");yield return 0;yield return 0;  // ↳ Älteres Jahr.
        Must(Ui.RaceShown&&Ui.RaceYear==1&&Ui.ShownRace is {} older&&Same(older)==Same(V.Race(1)!),"Reiter zeigt Jahr 1");  // ↳ Gespeicherter Stand.
        Open("ledger");yield return 0;Open("paper");yield return 0;yield return 0;  // ↳ Fensterwechsel.
        Must(Panel=="paper"&&!Ui.RaceShown,"Fensterwechsel führt zur Tagesausgabe");  // ↳ Wie die Ansicht Weltmarkt.
        Open("");yield return 0;  // ↳ Fenster schließen.
        Must(Ui.FaceIssues.Count==issues,"Bedienregeln\n"+string.Join("\n",Ui.FaceIssues));  // ↳ Keine neuen Befunde.
        GD.Print($"OK JAHRESVERGLEICH SEITE · Hofsuche ohne vollständiges Jahr mit Erklärung bis zum ersten Morgen von Jahr 2 · Zeile im Talboten mit Verweis zur Seite, "+  // ↳ Ergebniszeile.
            $"Werte von Jahr 1 aus dem Kern, Dein Hof auf Platz {race.SalesPlace(-1)} beim Umsatz · {lines} Zeilen mit längsten Namen und größten Beträgen passen · Reiter zwischen Jahr 1 und 2, "+  // ↳ Belege.
            $"nach der ersten Woche über die Hofsuche · Rückwege zur Tagesausgabe und zu den Nachbarhöfen, Fensterwechsel zur Tagesausgabe · {regions} Bedienflächen ohne Überlagerung · Ansehen ohne Wirkung");  // ↳ Ende der Zeile.
    }  // ↳ Ende von YearPaperChecks
}  // ↳ Ende von Main
