using Godot;  // ↳ Nutzt das Suchfeld von Godot.
using Bloom;  // ↳ Nutzt Ergebnisse des Kerns.
namespace Tal;  // ↳ Ordnet die Probe dem Tal zu.

public partial class Main  // ↳ Ergänzt die Clientproben um die Börse im Tal.
{  // ↳ Beginn von Main
    // Börse im Tal (BP-066.11). Geprüft werden auf einem neuen Hof die Börsenzeile des Talboten als Verweis, das Fenster
    // mit Talindex, Wochenmarkt, laufenden Meldungen, Meldung für morgen und Bewegungen, das Anhalten mit unveränderten Preisen und
    // ohne Börsenzeile, das Fortsetzen, die Hofsuche, der Rückweg zum Talboten, das Einschalten auf einem bestehenden Hof
    // und die Regeln für Bedienelemente. Das Ansehen ändert den Spielstand nicht.
    IEnumerable<int> MarketChecks(){  // ↳ Liefert die Bildschritte der Probe.
        phase="Börse im Tal";  // ↳ Benennt Fehlermeldungen dieser Probe.
        LoadWorld(Valley.NewFarm(263));Open("");yield return 0;  // ↳ Ein neuer Hof beginnt mit der Börse.
        int issues=Ui.FaceIssues.Count;  // ↳ Befunde der Bedienregeln vor dieser Probe.
        const float span=347;  // ↳ Breite der Seitenkarte wie Span im Fenster.
        void Fits(string text,int size,float width,string where)=>  // ↳ Misst einen Text in der Schrift des Fensters.
            Must(Ui.MarketWidth(text,size)<=width,$"Text passt nicht · {where} · {text}");  // ↳ Nennt Ort und Text.
        Must(V.MarketOn&&V.MarketLine()=="","Neuer Hof mit Börse, noch ohne Börsenzeile");  // ↳ Vor der ersten Nacht keine Änderung.
        int nights=0;  // ↳ Nächte bis zu einer laufenden Meldung.
        while(nights<21&&(nights<3||V.MarketToday.Count==0||V.MarketWeekday<=0)){Must(Act(V.Finish()),"Tagesabschluss");nights++;yield return 0;}  // ↳ Mindestens drei Nächte, dann bis an einem Wochenmarkttag eine Meldung läuft.
        Must(V.MarketToday.Count>0&&V.MarketWeekday>0&&V.Tape!.Index.Count>1,"Börse mit Verlauf und laufender Meldung am Wochenmarkt");  // ↳ Ausgangsstand für das Fenster.
        var untouched=ValleyStore.Encode(V);  // ↳ Spielstand vor dem Ansehen.

        // Talbote: die Börsenzeile ist ein Verweis mit dem Anlass darunter.
        Open("paper");yield return 0;yield return 0;  // ↳ Öffnet den Talboten.
        Must(Ui.HasAction("Börse im Tal")&&V.Edition().Contains(V.MarketLine())&&V.MarketLine().StartsWith(V.MarketIndexLine,StringComparison.Ordinal),"Talbote mit Börsenzeile als Verweis");  // ↳ Index vorn, Anlass dahinter.
        Fits(V.MarketIndexLine,16,span-30,"Verweis im Talboten");  // ↳ Platz für das Zeichen des Verweises.
        int regions=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Trefferflächen ohne Überlagerung, Beschriftung ungekürzt.
        Shot("boerse-talbote");  // ↳ Haltepunkt für die Bildprobe des Talboten.
        Hit("Börse im Tal");yield return 0;yield return 0;  // ↳ Folgt dem Verweis.
        Must(Panel=="boerse"&&Ui.HasAction("Börse anhalten")&&Ui.HasAction("Zum Talboten")&&!Ui.HasAction("Börse einschalten"),"Verweis öffnet die Börse mit Schalter und Rückweg");  // ↳ Fenster offen.
        var (weekly,all)=V.MarketGoods;int shown=Ui.MarketRows.Count-1;  // ↳ Zeilen unter „Heute“ ohne den Wochenmarkt.
        Must(weekly>0&&weekly<all&&Ui.MarketRows[0]==(Hud.MarketDay(V.MarketWeekday,weekly,all),"+12,0 %",120),"Wochenmarkt als erste Zeile");  // ↳ Freitag oder Samstag.
        Must(shown==Math.Min(2,V.MarketToday.Count),"Laufende Meldungen im Fenster");  // ↳ Höchstens drei Zeilen mit dem Wochenmarkt.
        Fits(Hud.MarketDay(120,weekly,all),15,Hud.MarketText,"Wochenmarkt");Fits(Hud.MarketDay(-80,weekly,all),15,Hud.MarketText,"Tag nach dem Wochenmarkt");  // ↳ Beide Fassungen passen in die linke Spalte.
        // Jede Ware mit Kurs und jede Art passt in die Spalten, nicht nur die heutige Auswahl.
        var traded=Valley.Content.Goods.Keys.Where(k=>MarketTape.Traded(k)&&V.F.Market.ContainsKey(k)).ToArray();  // ↳ Alle Waren mit Kurs.
        string[] kinds=["nachfrage","angebot","knapp","saison","erholung","gewinn"];  // ↳ Alle Arten mit Ware.
        foreach(var k in traded){  // ↳ Jede Ware.
            foreach(int step in new[]{-MarketTape.Step,MarketTape.Step}){string move=Hud.MarketMove(k,step);Fits(move,Ui.MoveSize(move),Hud.MoveWidth,"Bewegung");}  // ↳ Halbe Breite reicht auch für die größte Bewegung einer Nacht, lange Namen in kleinerer Schrift.
            foreach(var kind in kinds){  // ↳ Jede Art.
                var probe=new MarketNews(kind+"."+k,kind,k,-60,4,"Probe"){Day=V.F.Day};  // ↳ Stärkste Meldung als Muster.
                var (text,value)=Hud.MarketRow(probe,-180);  // ↳ Zeile unter „Heute“ mit dem längsten Kurs.
                Fits(text,15,Hud.MarketText,"Laufende Meldung");Fits(value,15,span-Hud.MarketText,"Kurs");  // ↳ Beide Spalten.
                Fits(Hud.MarketTitle(probe),16,span,"Meldung für morgen");Fits(Hud.MarketReach(probe),15,span,"Wirkung für morgen");  // ↳ Je eine Zeile.
            }  // ↳ Ende der Arten
        }  // ↳ Ende der Waren
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Prüft das Fenster mit laufender Börse.
        Shot("boerse-fenster");  // ↳ Haltepunkt für die Bildprobe des Fensters.
        Open("");yield return 0;  // ↳ Schließt das Fenster.
        Must(ValleyStore.Encode(V).SequenceEqual(untouched),"Ansehen ändert den Hof nicht");  // ↳ Lesen verändert nichts.

        // Anhalten: Preise von heute bleiben, der Talbote zeigt wieder die Preiszeile des Kerns.
        Open("boerse");yield return 0;yield return 0;  // ↳ Wieder die Börse.
        var prices=V.F.Market.ToDictionary(x=>x.Key,x=>x.Value.Interest);  // ↳ Nachfrage vor dem Anhalten.
        Hit("Börse anhalten");yield return 0;yield return 0;  // ↳ Schalter im Fenster.
        Must(Panel=="boerse"&&!V.MarketOn&&Ui.HasAction("Börse einschalten")&&!Ui.HasAction("Börse anhalten")&&V.F.Market.All(x=>prices[x.Key]==x.Value.Interest)&&  // ↳ Nur der Schalter wechselt.
            Note.StartsWith("Börse im Tal angehalten",StringComparison.Ordinal),"Anhalten im Fenster, Preise von heute bleiben");  // ↳ Meldung nennt den Zeitpunkt.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Prüft das Fenster der angehaltenen Börse.
        Shot("boerse-angehalten");  // ↳ Haltepunkt für die Bildprobe der angehaltenen Börse.
        Hit("Zum Talboten");yield return 0;yield return 0;  // ↳ Rückweg.
        Must(Panel=="paper"&&!Ui.HasAction("Börse im Tal")&&V.MarketLine()=="","Talbote ohne Börsenzeile");  // ↳ Wieder die Preiszeile des Kerns.
        regions+=Ui.AuditPremium();  // ↳ Der Talbote bleibt ohne Überlagerung.
        Open("boerse");yield return 0;yield return 0;  // ↳ Zurück zur Börse.
        Hit("Börse einschalten");yield return 0;yield return 0;  // ↳ Fortsetzen.
        Must(Panel=="boerse"&&V.MarketOn&&Ui.HasAction("Börse anhalten")&&V.F.Market.All(x=>prices[x.Key]==x.Value.Interest)&&  // ↳ Wirkt erst ab morgen früh.
            Note.StartsWith("Börse im Tal eingeschaltet",StringComparison.Ordinal),"Fortsetzen ab morgen früh");  // ↳ Meldung nennt den Zeitpunkt.

        // Hofsuche: „Aktie“ führt zur Börse.
        Open("find");yield return 0;  // ↳ Öffnet die Hofsuche.
        var global=Ui.Widget<LineEdit>("global");  // ↳ Das Suchfeld.
        global.GrabFocus();global.Text="Aktie";global.EmitSignal(LineEdit.SignalName.TextChanged,global.Text);yield return 0;  // ↳ Tippt den Suchbegriff.
        Hit("Treffer Börse im Tal");yield return 0;yield return 0;  // ↳ Wählt den Treffer.
        Must(Panel=="boerse","Hofsuche führt zur Börse");  // ↳ Das Fenster ist offen.
        Open("");yield return 0;  // ↳ Schließt das Fenster.

        // Ein bestehender Hof ohne Börse schaltet sie im Fenster ein.
        LoadWorld(Valley.Create(263));Open("boerse");yield return 0;yield return 0;  // ↳ Probenhof wie bisher.
        Must(!V.MarketOn&&V.Tape==null&&Ui.HasAction("Börse einschalten")&&!Ui.HasAction("Börse anhalten"),"Bestehender Hof ohne Börse");  // ↳ Nur Erklärung und Schalter.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Prüft das Fenster ohne Börse.
        Hit("Börse einschalten");yield return 0;yield return 0;  // ↳ Schaltet ein.
        Must(V.MarketOn&&V.Tape!.Since==V.F.Day&&Ui.HasAction("Börse anhalten"),"Bestehender Hof schaltet die Börse ein");  // ↳ Beginnt heute.
        Must(Act(V.Finish()),"Tagesabschluss nach dem Einschalten");yield return 0;  // ↳ Erste Nacht mit Börse.
        Open("paper");yield return 0;yield return 0;  // ↳ Talbote.
        Must(Ui.HasAction("Börse im Tal"),"Börsenzeile nach der ersten Nacht");  // ↳ Die Börse läuft.
        Open("");yield return 0;  // ↳ Schließt das Fenster.
        Must(Ui.FaceIssues.Count==issues,"Bedienregeln\n"+string.Join("\n",Ui.FaceIssues));  // ↳ Keine neuen Befunde der Bedienregeln.
        GD.Print($"OK BÖRSE FENSTER · Talbote führt über die Börsenzeile hinein, Hofsuche über „Aktie“ · Talindex mit Verlauf, Wochenmarkt für {weekly} von {all} Waren, {shown} {(shown==1?"laufende Meldung":"laufende Meldungen")}, Meldung für morgen und Bewegungen der Nacht · "+  // ↳ Meldet das Ergebnis.
            $"Anhalten und Fortsetzen im Fenster ohne Preisänderung, ohne Börse wieder die Preiszeile im Talboten · bestehender Hof schaltet ein · {regions} Bedienflächen ohne Überlagerung · Ansehen ohne Wirkung");  // ↳ Zählt die geprüften Flächen.
    }  // ↳ Ende von MarketChecks
}  // ↳ Ende von Main
