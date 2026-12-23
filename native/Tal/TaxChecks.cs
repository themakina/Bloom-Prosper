using Godot;  // ↳ Importiert Godot
using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Spielprobe der Steuern (BP-071.10). Sie nimmt den Weg Hofbuch → Hofkasse → Kassenstand → Steuern und die Hofsuche
// „Steuererklärung“, beginnt die Steuerpflicht über die Seite, gibt die Erklärung für Jahr 1 ab, liest den Bescheid am
// nächsten Tag, prüft Kassenstand, Prognose, „Heute am Hof“, Betriebsrechnung, Speichern, Laden und das Ende der Pflicht. Jede Zeile der Seite muss in ihren Platz passen,
// die Regelprüfung der Bedienelemente läuft auf jeder besuchten Ansicht mit.
public partial class Main  // ↳ Definiert die Klasse Main
{  // ↳ Beginn von Main
    IEnumerable<int> TaxChecks(){  // ↳ Liefert die Bildschritte der Probe.
        phase="Steuern";  // ↳ Benennt den Abschnitt in Fehlermeldungen.
        var primary=Store;int slot=Slot;Store=new(System.IO.Path.Combine(QaDir,"steuern"));  // ↳ Eigene Speicherplätze für die Probe.
        var issues=Ui.FaceIssues.ToHashSet();  // ↳ Nur neue Befunde dieser Probe zählen.
        int views=0;  // ↳ Zählt die geprüften Ansichten der Seite.
        void Fits(string where){  // ↳ Jede Zeile der Seite passt in ihren Platz.
            var cut=Ui.TaxCut.ToArray();  // ↳ Zu breite Zeilen des letzten Bildes.
            Must(cut.Length==0,$"Text passt nicht · {where} · {string.Join(" / ",cut)}");  // ↳ Nennt Ort und Text.
            Ui.AuditPremium();Ui.AuditFaces();views++;  // ↳ Bedienelemente ohne Überlagerung und nach den Regeln.
        }  // ↳ Ende von Fits
        IEnumerable<int> Page(){  // ↳ Öffnet die Steuern über das Hofbuch.
            Open("");yield return 0;Open("ledger");yield return 0;Hit("Hofkasse");yield return 0;  // ↳ Hofbuch frisch öffnen, dann die Hofkasse.
            Hit("Kassenstand");yield return 0;Hit("Steuern");yield return 0;  // ↳ Kassenstand und seine Unterseite.
        }  // ↳ Ende von Page

        // Ohne Regel: Die Seite erklärt die Steuerpflicht und bietet den Beginn an. Ansehen ändert nichts.
        LoadWorld(Valley.Create(263));Open("");yield return 0;  // ↳ Derselbe Starthof wie in den Kernproben.
        var untouched=ValleyStore.Encode(V);  // ↳ Stand vor dem Ansehen.
        foreach(var f in Page())yield return f;  // ↳ Erster Besuch.
        Must(Panel=="ledger"&&Ui.TaxState=="Keine Steuerpflicht"&&Ui.HasAction("Steuerpflicht beginnen")&&!Ui.TaxNoticeTab&&Ui.RoleOf("Kassenstand")==FaceRole.Tab,  // ↳ Überblick mit Beginn.
            "Seite ohne Steuerpflicht");  // ↳ Nennt den Schritt im Fehlerfall.
        Fits("Überblick ohne Regel");  // ↳ Zeilen und Bedienelemente.
        // F1 und Kurzhilfe auf der Steuerseite erklären die Steuern. Bis zum 23.12. kam dort das Thema der Hofkasse mit dem Kredit (BP-071.10).
        Must(Ui.ContextKey=="tax"&&Ui.ContextTip==Explanation.All["tax"].Here.Split(". ")[0],"Kurzhilfe der Steuerseite · "+Ui.ContextTip);  // ↳ Der Schritt auf der Seite statt des Wegs dorthin.
        KeyPress(Key.F1);yield return 0;  // ↳ Hilfe zur offenen Seite.
        Must(Ui.Explaining&&Ui.GuideTopic=="tax","F1 auf der Steuerseite · "+Ui.GuideTopic);  // ↳ Das Thema der Steuern.
        KeyPress(Key.Escape);yield return 0;  // ↳ Schließt nur die Hilfe.
        Must(Panel=="ledger"&&!Ui.Explaining&&Ui.HasAction("Steuerpflicht beginnen"),"Esc lässt die Steuerseite offen");  // ↳ Zurück auf dem Überblick.
        Hit("Kassenstand");yield return 0;KeyPress(Key.F1);yield return 0;  // ↳ Der Kassenstand behält sein Thema.
        Must(Ui.Explaining&&Ui.GuideTopic=="bank","F1 im Kassenstand · "+Ui.GuideTopic);  // ↳ Die Hofkasse wie bisher.
        KeyPress(Key.Escape);yield return 0;Hit("Steuern");yield return 0;  // ↳ Zurück auf die Steuerseite.
        Must(Panel=="ledger"&&Ui.HasAction("Steuerpflicht beginnen")&&!Ui.TaxNoticeTab,"Wieder auf der Steuerseite");  // ↳ Weiter wie bisher mit dem zweiten Reiter.
        Hit("Erklärung und Bescheid");yield return 0;  // ↳ Zweiter Reiter.
        Must(Ui.TaxNoticeTab&&Ui.TaxShown==null&&!Ui.Shows("Erklärung abgeben"),"Kein Bescheid ohne Regel");  // ↳ Nichts abzugeben.
        Fits("Erklärung ohne Regel");  // ↳ Zeilen und Bedienelemente.
        Must(ValleyStore.Encode(V).SequenceEqual(untouched),"Ansehen ändert den Hof nicht");  // ↳ Kein Byte anders.

        // Beginn über die Seite. Der Kassenstand zeigt ab jetzt eine Zeile für Steuern.
        Hit("Überblick");yield return 0;Hit("Steuerpflicht beginnen");yield return 0;  // ↳ Die Spielerin beginnt die Steuerpflicht.
        Must(V.Taxed&&V.Taxes!.Since==1&&Ui.TaxState=="Steuerpflicht seit Tag 1"&&Ui.HasAction("Steuerpflicht beenden")&&!Ui.Shows("Steuerpflicht beginnen")&&  // ↳ Schalter gewechselt.
            Note.StartsWith("Steuerpflicht ab Tag 1",StringComparison.Ordinal),"Steuerpflicht über die Seite");  // ↳ Meldung des Kerns.
        Fits("Überblick mit Regel");  // ↳ Zeilen und Bedienelemente.

        // Jahr 1 ist vorbei: Ein Hof mit gesetzten Jahressummen wie in der Kernprobe. Die Hofsuche führt zur Erklärung.
        var w=Valley.Create(263);w.F.Money=5_000;Must(w.SetTaxRule(true).Ok,"Regel auf dem zweiten Hof");  // ↳ Steuerpflicht ab Tag 1.
        while(w.F.Day<58)Must(w.Finish().Ok,"Tagesabschluss");  // ↳ Jahr 1 ist abgeschlossen.
        var open=w.PendingTaxYear!;open.Revenue=6_000;open.Sales=5_000;open.Expenses=2_500;open.Depreciation=400;  // ↳ 3.100 € Gewinn.
        LoadWorld(w);Open("");yield return 0;  // ↳ Der Hof im Spiel.
        Open("find");yield return 0;  // ↳ Hofsuche aus der freien Ansicht.
        var find=Ui.Widget<LineEdit>("global");  // ↳ Das Suchfeld der Hofsuche.
        find.GrabFocus();find.Text="Steuererklärung";find.EmitSignal(LineEdit.SignalName.TextChanged,find.Text);yield return 0;  // ↳ Wie eine Eingabe über die Tastatur.
        Must(Ui.HasAction("Treffer Steuern"),"Hofsuche findet die Steuern");  // ↳ Der Treffer steht in der Liste.
        Hit("Treffer Steuern");yield return 0;  // ↳ Die Spielerin wählt den Treffer.
        Must(Panel=="ledger"&&Ui.TaxNoticeTab&&Ui.TaxShown is {Year:1,Tax:214.64m,Estimated:false,Annual:19_305}&&Ui.HasAction("Erklärung abgeben"),  // ↳ Offene Erklärung zuerst.
            "Hofsuche führt zur Erklärung");  // ↳ Nennt den Weg im Fehlerfall.
        Fits("Erklärung für Jahr 1");  // ↳ Alle Zeilen der Erklärung passen.
        Hit("Erklärung abgeben");yield return 0;  // ↳ Die Spielerin gibt ab.
        Must(V.PendingTaxYear is {Filed:58}&&Ui.Locked("Erklärung abgeben")&&Note.StartsWith("Steuererklärung für Jahr 1 abgegeben",StringComparison.Ordinal),"Erklärung abgegeben");  // ↳ Kein zweites Mal.
        Fits("Erklärung abgegeben");  // ↳ Gesperrte Schaltfläche mit Grund.

        // Am Abend kommt der Bescheid. Der Reiter zeigt ihn ohne Schaltfläche, der Kassenstand am Fälligkeitstag die Steuern.
        Open("");yield return 0;Must(V.Finish().Ok,"Abend der Abgabe");yield return 0;  // ↳ Bescheid am selben Abend.
        var notice=V.LastAssessed?.Notice;  // ↳ Der Bescheid im Steuerbuch.
        Must(notice is {Tax:214.64m}&&V.TaxOpen==214.64m,"Bescheid für Jahr 1");  // ↳ Nachzahlung offen.
        foreach(var f in Page())yield return f;Hit("Erklärung und Bescheid");yield return 0;  // ↳ Bescheid über den Kassenstand.
        Must(Ui.TaxShown==notice&&!Ui.Shows("Erklärung abgeben"),"Bescheid angezeigt");  // ↳ Nur lesen.
        Fits("Bescheid für Jahr 1");  // ↳ Alle Zeilen des Bescheids passen.
        while(V.F.Day<63)Must(V.Finish().Ok,"Tage bis zur Fälligkeit");  // ↳ Fälligkeitstag.
        V.F.Money=100;foreach(var f in Page())yield return f;Hit("Kassenstand");yield return 0;  // ↳ Zu wenig Geld für die Nachzahlung.
        Must(V.TaxTonight==214.64m&&Ui.CashEstimate==$"Fehlbetrag geschätzt   {Euro.Show(214.64m-100+V.ForecastNight().Cost)}","Fehlbetrag durch Steuern");  // ↳ Die Steuern stehen in der Abendrechnung.
        Fits("Kassenstand mit Steuern");  // ↳ Vierte Zeile ohne Überlagerung.
        // Dieselben Steuern in der Prognose: Die festen Zahlungen nennen sie, der Engpass liegt am Fälligkeitsabend und fehlt
        // mit demselben Betrag wie im Kopf der Hofkasse (BP-071.08).
        Open("");yield return 0;Open("ledger");yield return 0;Hit("Betrieb");yield return 0;Hit("Prognose");yield return 0;  // ↳ Hofbuch frisch öffnen, dann Betrieb → Prognose.
        var outlook=V.Forecast();  // ↳ Dieselbe Rechnung wie auf der Seite.
        Must(Ui.EnterpriseView.Tab==4&&Ui.FixedShown==$"Steuern {Euro.Show(214.64m)}"&&outlook.Short is {Day:63} gap&&Ui.CashEstimate==$"Fehlbetrag geschätzt   {Euro.Show(-gap.Low)}"&&  // ↳ Kachel und Fehlbetrag.
            Ui.ForecastView.Sentences==V.ExplainForecast(outlook).Count,$"Prognose mit Steuern · {Ui.FixedShown} · {outlook.Short?.Low}");  // ↳ Alle Sätze stehen auf der Seite.
        Ui.AuditPremium();Ui.AuditFaces();views++;  // ↳ Bedienelemente der Prognose nach den Regeln.
        // „Heute am Hof“ nennt das Finanzamt vor der Nacht und führt zur Seite Steuern (BP-136.10).
        V.F.Stats["revenue"]=Math.Max(V.F.Stats.GetValueOrDefault("revenue"),90);V.F.Stats["sold"]=Math.Max(V.F.Stats.GetValueOrDefault("sold"),Valley.SeasonedSales);  // ↳ Ein laufender Hof.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;  // ↳ Über das Speicherformat, damit die Zeile den laufenden Hof neu liest.
        var taxStep=V.NextStep();  // ↳ Was „Heute am Hof“ nennt.
        Must(taxStep is {Tool:"tax",Title:"Für die Steuern fehlen 114,64 €"}&&taxStep.Detail.StartsWith("Heute Abend verlangt das Finanzamt 214,64 €.",StringComparison.Ordinal),"Finanzamt in der Auskunft · "+taxStep.Title);  // ↳ Betrag und Abend.
        Open("");NoteTime=0;yield return 0;yield return 0;  // ↳ Freie Ansicht mit der Zeile, ohne Meldung darüber.
        Must(Ui.StartHead=="HEUTE AM HOF"&&Ui.StartLine==taxStep.Title&&Ui.TipFor("Nächster Schritt")==taxStep.Detail,"Heute am Hof nennt die Steuern · "+Ui.StartLine);  // ↳ Titel und Kurzinfo.
        Hit("Nächster Schritt");yield return 0;yield return 0;  // ↳ Die Zeile führt zur Hofkasse.
        Must(Panel=="ledger"&&!Ui.TaxNoticeTab&&Ui.HasAction("Steuerpflicht beenden")&&Ui.TaxState=="Steuerpflicht seit Tag 1","Heute am Hof öffnet die Steuern · "+Panel+" · "+Ui.TaxState);  // ↳ Überblick der Seite Steuern mit ihrem Schalter, nicht Ratenplan oder Kreditregeln.
        Fits("Steuern aus Heute am Hof");  // ↳ Zeilen und Bedienelemente.
        // Vor einer Ausgabe bleiben die Steuern des Abends gebunden: Der Kostenhinweis im Fensterkopf warnt vor ihnen wie
        // vor der nächsten Rate (BP-131.01).
        V.F.Money=5_000;Open("");World.Focus(new(0,0,3),23);World.Pitch=1.15f;World.Yaw=0;World.Camera(V,0,true);yield return 0;  // ↳ Genug Geld und Blick auf den Bauplatz wie in der Bauhilfe.
        Hit("Bauen");yield return 0;Hit("Hofstand");yield return 0;yield return 0;  // ↳ Der Hofstand ist die Ausgabe.
        string tip=Ui.FreightTip;int euroAt=tip.IndexOf(" €",StringComparison.Ordinal);  // ↳ Der Betrag steht vorn im Hinweis.
        Must(Panel=="build"&&euroAt>0&&tip.Contains("   ·   Danach ",StringComparison.Ordinal),"Kostenhinweis mit Kasse danach · "+tip);  // ↳ Mit 5.000 € gedeckt.
        decimal cost=decimal.Parse(tip[..euroAt],System.Globalization.NumberStyles.Number,System.Globalization.CultureInfo.GetCultureInfo("de-DE"));  // ↳ Preis des Hofstands.
        V.F.Money=cost+100;  // ↳ Nach dem Kauf blieben 100 € für 214,64 € Steuern.
        Must(Ui.FreightTip==$"{Euro.Show(cost)}   ·   Steuern heute Abend gefährdet   ›","Kostenhinweis warnt vor den Steuern · "+Ui.FreightTip);  // ↳ Vor der nächsten Rate.
        V.F.Money=cost+300;  // ↳ Danach bleiben die Steuern gedeckt.
        Must(Ui.FreightTip==$"{Euro.Show(cost)}   ·   Danach {Euro.Show(300)}   ›","Kostenhinweis bei gedeckten Steuern · "+Ui.FreightTip);  // ↳ Kasse nach dem Kauf.
        // Offene Löhne gehen am Abend vor Rate und Steuern ab: Kostenhinweis, Nachtvorschau und Kassenkopf rechnen sie mit,
        // wie „Heute am Hof“ und das Ruhefenster. Bis zum 23.12. fehlten sie in allen dreien (BP-131.01, BP-071.10).
        V.F.Money=5_000;Must(V.Engage("enno",Contract.Aushilfe).Ok&&V.BookShift("enno",V.F.Day,1200,120).Ok,"Enno arbeitet heute Abend");  // ↳ Den Lohn bucht erst der Schichtbeginn.
        decimal chill=V.ForecastNight().Cost,wage=V.EveningCosts(chill).Wages;  // ↳ Kühlstrom und Lohn wie im Kern.
        V.F.Money=cost+wage+chill-.01m;  // ↳ Nach dem Kauf fehlte ein Cent für Lohn und Kühlstrom.
        Must(wage>0&&Ui.FreightTip==$"{Euro.Show(cost)}   ·   {(chill>0?"Löhne und Kühlstrom":"Löhne")} heute gefährdet   ›","Kostenhinweis warnt zuerst vor dem Lohn · "+Ui.FreightTip);  // ↳ Vor den Steuern.
        V.F.Money=cost+wage+chill+214.64m;  // ↳ Lohn, Kühlstrom und Steuern genau gedeckt.
        Must(Ui.FreightTip==$"{Euro.Show(cost)}   ·   Danach {Euro.Show(wage+chill+214.64m)}   ›","Kostenhinweis mit gedecktem Lohn · "+Ui.FreightTip);  // ↳ Kasse nach dem Kauf.
        Open("");yield return 0;  // ↳ Zurück zum Hof ohne Bauauftrag.
        Ui.Explain("bank",6);yield return 0;  // ↳ Kosten und Folgen zur Hofkasse am Fälligkeitstag.
        decimal left=V.F.Money-V.ForecastNight().Cost-wage-214.64m;  // ↳ Was nach Strom, Ennos Lohn und Steuern bliebe, ohne Kredit.
        Must(Ui.GuideOutcome.EndsWith($"Nach Strom, Löhnen, Steuern und nächster Rate blieben {Euro.Show(left)} ohne weitere Buchungen.",StringComparison.Ordinal),"Nachtvorschau zieht Lohn und Steuern ab · "+Ui.GuideOutcome);  // ↳ Wie die Hofkasse am Abend.
        KeyPress(Key.Escape);yield return 0;Must(!Ui.Explaining,"Hilfe nach der Nachtvorschau geschlossen");  // ↳ Zurück zum Hof.
        V.F.Money=100;foreach(var f in Page())yield return f;Hit("Kassenstand");yield return 0;  // ↳ Kassenstand mit Lohn und Steuern.
        Must(Ui.CashEstimate==$"Fehlbetrag geschätzt   {Euro.Show(214.64m-100+wage+V.ForecastNight().Cost)}","Kassenkopf mit Lohn · "+Ui.CashEstimate);  // ↳ Der Lohn geht vor den Steuern ab.
        string[] night=["Löhne","Kühlung","Versicherung","Fällige Rate","Steuern","Fehlbetrag"];  // ↳ Lohn zuerst, wie am Abend, Restzeile zuletzt.
        Must(Ui.NightRows.Select(r=>r.Name).SequenceEqual(night)&&Ui.NightRows[0].Value==wage&&Ui.NightRows[4].Value==214.64m,"Kassenstand nennt den Lohn zuerst · "+string.Join(", ",Ui.NightRows));  // ↳ Name und Betrag der Zeile.
        Fits("Kassenstand mit Lohn und Steuern");  // ↳ Fünf Zeilen ohne Überlagerung.
        Open("");yield return 0;  // ↳ Zurück zum Hof.
        // Vor der Nacht nennt das Ruhefenster die Steuern des Abends, wenn die Kasse nicht reicht, und führt zur Seite Steuern.
        V.F.Money=100;Open("day");yield return 0;Hit("Morgen");yield return 0;  // ↳ Ruhe bis morgen mit zu wenig Geld.
        Must(Ui.RestInfo==V.NightBill(V.ForecastNight().Cost)&&Ui.RestInfo.StartsWith("Heute Abend verlangt das Finanzamt 214,64 €.",StringComparison.Ordinal)&&  // ↳ Derselbe Text wie im Kern.
            Ui.HasAction("Hofkasse öffnen")&&!Ui.HasAction("Zurück zum Hof"),"Ruhefenster nennt die Steuern des Abends · "+Ui.RestInfo);Ui.AuditPremium();Ui.AuditFaces();  // ↳ Weg zur Hofkasse statt Heimkehr, Regelprüfung mit dem längeren Hinweis.
        Hit("Hofkasse öffnen");yield return 0;  // ↳ Ohne Rate die Seite Steuern.
        Must(Panel=="ledger"&&!Ui.TaxNoticeTab&&Ui.HasAction("Steuerpflicht beenden"),"Ruhefenster führt zu den Steuern");  // ↳ Überblick der Steuern.
        V.F.Money=5_000;Open("day");yield return 0;Hit("Morgen");yield return 0;  // ↳ Mit Geld wieder das gewohnte Fenster.
        Must(Ui.HasAction("Zurück zum Hof")&&!Ui.HasAction("Hofkasse öffnen")&&!Ui.RestInfo.Contains("Finanzamt",StringComparison.Ordinal),"Ruhefenster mit Geld wie bisher · "+Ui.RestInfo);  // ↳ Kein Hinweis.
        V.F.Money=5_000;Open("");yield return 0;Must(V.Finish().Ok,"Fälligkeitsabend");  // ↳ Mit Geld wird bezahlt.
        Must(V.TaxOpen==0&&V.Taxes!.Paid==214.64m&&V.Earnings(7).Taxes==214.64m,"Nachzahlung bezahlt");  // ↳ Über die Buchungsstelle.
        Open("ledger");yield return 0;Hit("Betrieb");yield return 0;Hit("Ergebnis");yield return 0;  // ↳ Betriebsrechnung mit Steuerzeile.
        Must(Ui.EnterpriseView.Tab==1&&Ui.Body.GetStringSize("Steuern vom Einkommen",fontSize:17).X<=270,"Steuerzeile in der Ergebnisrechnung");  // ↳ Die Beschriftung passt.
        Ui.AuditPremium();Ui.AuditFaces();  // ↳ Regeln auch in der Betriebsrechnung.

        // Speichern und Laden behalten Steuerbuch und Bescheid.
        Slot=3;Must(Save(false),"Speichern mit Steuerbuch");var farm=V;Load(3);yield return 0;  // ↳ Speichern und erneut laden.
        Must(V!=farm&&V.LastAssessed?.Notice==notice&&ValleyStore.Encode(V).SequenceEqual(ValleyStore.Encode(farm)),"Steuerbuch nach dem Laden");  // ↳ Bytegleich.
        foreach(var f in Page())yield return f;Hit("Erklärung und Bescheid");yield return 0;  // ↳ Seite nach dem Laden.
        Must(Ui.TaxShown==notice,"Bescheid nach dem Laden");Fits("Bescheid nach dem Laden");  // ↳ Dieselben Zahlen.
        // Ende über die Seite. Am selben Tag lässt es sich zurücknehmen, nach dem Abend erst im nächsten Jahr.
        Hit("Überblick");yield return 0;Hit("Steuerpflicht beenden");yield return 0;int end=V.F.Day;  // ↳ Die Spielerin beendet die Steuerpflicht.
        Must(!V.Taxed&&Ui.TaxState==$"Steuerpflicht beendet an Tag {end}"&&Ui.HasAction("Steuerpflicht beginnen")&&!Ui.Locked("Steuerpflicht beginnen")&&  // ↳ Heute noch zurücknehmbar.
            Note.StartsWith("Steuerpflicht beendet",StringComparison.Ordinal),"Ende über die Seite");  // ↳ Meldung des Kerns.
        Fits("Überblick nach dem Ende");  // ↳ Zeilen und Bedienelemente.
        Open("");yield return 0;Must(V.Finish().Ok,"Abend nach dem Ende");foreach(var f in Page())yield return f;  // ↳ Am nächsten Tag wieder auf der Seite.
        Must(Ui.Locked("Steuerpflicht beginnen")&&V.TaxRuleBlock(true)==$"Die Steuerpflicht für Jahr {V.F.Year} ist beendet. Ein neuer Beginn ist ab Jahr {V.F.Year+1} möglich."&&  // ↳ Gesperrt mit Grund.
            !V.Taxed&&V.Taxes!.Ended==end,"Wiederbeginn erst im nächsten Jahr");  // ↳ Das Ende bleibt.
        Fits("Überblick mit gesperrtem Beginn");  // ↳ Gesperrte Schaltfläche mit Grund.
        var found=Ui.FaceIssues.Except(issues).ToArray();Must(found.Length==0,string.Join(" / ",found));  // ↳ Keine neuen Befunde an Beschriftungen und Trefferflächen.
        Open("");Store=primary;Slot=slot;  // ↳ Stellt Speicherort und Platz wieder her.
        GD.Print($"OK STEUERN FENSTER · Hofbuch → Hofkasse → Kassenstand → Steuern und Hofsuche „Steuererklärung“ · F1 und Kurzhilfe erklären dort die Steuern, im Kassenstand die Hofkasse · Steuerpflicht über die Seite begonnen · Erklärung für Jahr 1 mit {Euro.Show(notice!.Tax)} abgegeben, Bescheid am Abend · Fehlbetrag im Kassenstand und gleich in der Prognose · Heute am Hof führt zu den Steuern · Kostenhinweis vor einem Kauf warnt vor den Steuern des Abends, mit Ennos Schicht zuerst vor dem Lohn, Nachtvorschau und Kassenkopf ziehen Lohn und Steuern ab, das Ruhefenster nennt sie und führt zur Seite Steuern · Steuerzeile in der Ergebnisrechnung · Laden bytegleich · Ende über die Seite, Wiederbeginn erst im nächsten Jahr · {views} Ansichten ohne gekürzte Zeile");  // ↳ Beleg für den Prüflauf.
    }  // ↳ Ende von TaxChecks
}  // ↳ Ende von Main
