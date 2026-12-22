using System.Globalization;  // ↳ Schreibt den Durchschnittssatz mit deutschem Komma.
using Godot;  // ↳ Farben der Oberfläche.
using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Steuern in der Hofkasse (BP-071.10). Die Seite liegt unter dem Kassenstand und hat zwei Reiter: Der Überblick zeigt
// das laufende Steuerjahr, die Umsatzsteuer nach Durchschnittssatz und schaltet die freiwillige Steuerpflicht. Der
// Reiter „Erklärung und Bescheid“ zeigt die offene Erklärung zur Abgabe oder den jüngsten Bescheid Zeile für Zeile.
// Alle Zahlen kommen aus dem Kern. Die Seite bucht nichts, sie gibt nur die gezeigte Erklärung ab.
public partial class Hud  // ↳ Definiert die Klasse Hud
{  // ↳ Beginn von Hud
    static readonly CultureInfo TaxCulture=CultureInfo.GetCultureInfo("de-DE");  // ↳ Prozentangaben wie im übrigen Spiel.
    bool taxNotice;  // ↳ Wahr auf dem Reiter „Erklärung und Bescheid“.
    internal string TaxState {get;private set;}="";  // ↳ Die Spielprobe liest den angezeigten Stand der Steuerpflicht.
    internal TaxNotice? TaxShown {get;private set;}  // ↳ Erklärung oder Bescheid, wie gerade angezeigt.
    internal bool TaxNoticeTab=>financeView==FinanceView.Taxes&&taxNotice;  // ↳ Die Spielprobe erkennt den offenen Reiter.
    readonly List<(string Text,int Size,float Width,bool Serif)> taxTexts=[];  // ↳ Alle Zeilen des letzten Bildes mit ihrer Breite.
    // Texte der Seite, die breiter als ihr Platz sind. Die Spielprobe verlangt eine leere Liste.
    internal IEnumerable<string> TaxCut=>taxTexts.Where(t=>(t.Serif?display:Body).GetStringSize(t.Text,fontSize:t.Size).X>t.Width).Select(t=>t.Text).Concat(taxLong);  // ↳ Misst wie T, dazu zu lange Hinweise.
    readonly List<string> taxLong=[];  // ↳ Hinweise, die mehr Zeilen brauchen, als bis zur nächsten Fläche Platz ist.
    void TaxText(string text,float x,float y,float w,int size,Color c,bool serif=false,bool right=false){  // ↳ Schreibt und merkt eine Zeile.
        T(text,x,y,w,size,c,false,serif,right);  // ↳ Dieselbe Schrift wie T.
        taxTexts.Add((text,size,w,serif));  // ↳ Für die Breitenprobe.
    }  // ↳ Ende von TaxText
    // Hinweis mit demselben Umbruch wie Hint. Braucht er mehr als lines Zeilen, meldet die Breitenprobe ihn.
    void TaxHint(string text,float x,float y,float w,Color c,int size,int line,int lines){  // ↳ Schreibt und zählt die Zeilen.
        Hint(text,x,y,w,c,size,line);  // ↳ Dieselbe Darstellung wie alle Hinweise.
        int n=1;string s="";  // ↳ Zeilen und laufende Zeile.
        foreach(var part in text.Split(' ')){string next=s==""?part:s+" "+part;if(Body.GetStringSize(next,fontSize:size).X>w&&s!=""){n++;s=part;}else s=next;}  // ↳ Bricht wie Hint um.
        if(n>lines)taxLong.Add($"{n} statt {lines} Zeilen · {text}");  // ↳ Für die Spielprobe.
    }  // ↳ Ende von TaxHint

    // Öffnet die Seite. Liegt eine Erklärung bereit, beginnt sie auf dem Reiter der Erklärung.
    internal void OpenTaxes(){  // ↳ Wird aus dem Kassenstand und der Hofsuche gerufen.
        taxNotice=V.PendingTaxYear!=null;  // ↳ Offene Erklärung zuerst.
        FinanceSection(FinanceView.Taxes);  // ↳ Dieselbe Hofkasse mit eigener Seite.
    }  // ↳ Ende von OpenTaxes

    void TaxPage(){  // ↳ Baut die sichtbare Seite der Steuern.
        var b=V.Taxes;  // ↳ Das Steuerbuch, ohne Regel null.
        TaxShown=null;taxTexts.Clear();taxLong.Clear();  // ↳ Wird nur auf dem Reiter der Erklärung gesetzt, die Zeilen beginnen neu.
        TabButton(546,193,166,43,"Überblick",()=>taxNotice=false,!taxNotice,size:17);  // ↳ Laufendes Jahr und Steuerpflicht.
        TabButton(723,193,265,43,"Erklärung und Bescheid",()=>taxNotice=true,taxNotice,size:17);  // ↳ Abgabe und Bescheid getrennt vom Schalter.
        TaxState=b==null?"Keine Steuerpflicht":b.Running?$"Steuerpflicht seit Tag {b.Since}":$"Steuerpflicht beendet an Tag {b.Ended}";  // ↳ Stand der freiwilligen Regel.
        TaxText(TaxState,1000,214,466,17,V.Taxed?Green:Ink,right:true);  // ↳ Rechts neben den Reitern auf beiden Seiten sichtbar.
        string prepay=V.Taxed&&b is {Prepay:>0}?$"{Euro.Show(b.Prepay)} · Tag {V.NextPrepayDay}":"keine";  // ↳ Betrag und Abend der nächsten Vorauszahlung.
        string[] labels=["Offen beim Finanzamt","Heute Abend fällig","Nächste Vorauszahlung","Verlustvortrag"];  // ↳ Vier Kennzahlen wie bei der Police.
        string[] values=[Euro.Show(V.TaxOpen),Euro.Show(V.TaxTonight),prepay,Euro.Show(b?.Loss??0)];  // ↳ Werte aus dem Steuerbuch.
        for(int i=0;i<4;i++){  // ↳ Hält beide Reiter vergleichbar.
            TaxText(labels[i],546+i*230,288,221,16,Fade);  // ↳ Beschriftet die Kennzahl.
            TaxText(values[i],546+i*230,321,221,19,Ink);  // ↳ Zeigt den Betrag.
        }  // ↳ Ende der Kennzahlen
        if(taxNotice)TaxNoticeView(b);else TaxOverview(b);  // ↳ Baut nur den sichtbaren Reiter.
    }  // ↳ Ende von TaxPage

    // Zeile mit Beschriftung links und Betrag rechtsbündig auf einer dunklen Karte.
    void TaxRow(float x,float y,string name,string value){  // ↳ Gemeinsame Zeile beider Reiter.
        TaxText(name,x,y,250,16,Sub);  // ↳ Benennt den Posten.
        TaxText(value,x+255,y,165,17,Milk,right:true);  // ↳ Betrag rechtsbündig.
    }  // ↳ Ende von TaxRow

    void TaxOverview(TaxBook? b){  // ↳ Laufendes Steuerjahr, Umsatzsteuer und Schalter der Regel.
        var y=V.TaxYearNow;var tariff=V.TaxTariffNow;  // ↳ Bis vorgestern gezählt und der geltende Tarif.
        Box(546,365,450,265,Pine,18);Box(1016,365,450,265,Pine,18);  // ↳ Einkommensteuer links, Umsatzsteuer rechts.
        TaxText(y==null?$"JAHR {F.Year}   ·   NOCH KEIN TAG GEZÄHLT":$"JAHR {F.Year}   ·   GEZÄHLT BIS TAG {y.To}",571,400,410,16,Ochre);  // ↳ Der Vortag kommt am Abend dazu.
        TaxRow(571,445,"Steuerpflichtige Tage",(y?.Days??0).ToString(TaxCulture));  // ↳ Tage mit Steuerpflicht in diesem Jahr.
        TaxRow(571,483,"Einnahmen",Euro.Show(y?.Revenue??0));  // ↳ Alle Einnahmen ohne Steuererstattung.
        TaxRow(571,521,"Ausgaben ohne Anschaffungen",Euro.Show(y?.Expenses??0));  // ↳ Anschaffungen zählen über die Abschreibung.
        TaxRow(571,559,"Abschreibungen",Euro.Show(y?.Depreciation??0));  // ↳ Abschreibung und Abgänge.
        TaxRow(571,597,"Gewinn bisher",Euro.Show(y?.Profit??0));  // ↳ Einnahmen minus Ausgaben und Abschreibungen.
        decimal sales=y?.Sales??0,vat=Valley.FlatVatIn(sales,tariff);  // ↳ Umsatzsteuer im Verkaufserlös.
        string rate=(tariff.FlatVat*100).ToString("0.0#",TaxCulture);  // ↳ 7,8 im Tarif 2026.
        TaxText("UMSATZSTEUER   ·   DURCHSCHNITTSSATZ",1041,400,410,16,Ochre);  // ↳ Pauschalierung für Land- und Forstwirte.
        TaxRow(1041,445,"Verkäufe dieses Jahres",Euro.Show(sales));  // ↳ Markt, Hofstand und Lieferungen.
        TaxRow(1041,483,$"Darin {rate} % Umsatzsteuer",Euro.Show(vat));  // ↳ Im Preis enthaltene Steuer.
        TaxRow(1041,521,"Vorsteuerpauschale",Euro.Show(vat));  // ↳ Gleich hoch wie die Umsatzsteuer.
        TaxRow(1041,559,"Zahllast",Euro.Show(0));  // ↳ Nichts an das Finanzamt.
        TaxHint(b==null?$"Freiwillig. Ab dem Beginn zählt jeder Tag. Der Gewinn wird auf ein Kalenderjahr hochgerechnet und nach dem Tarif {tariff.Law} besteuert, mit {Euro.Show(tariff.Allowance)} Freibetrag für Land- und Forstwirte und Verlustvortrag.":  // ↳ Erklärt die Regel vor dem Beginn.
            V.Taxed?"Nach dem Jahresende liegt die Erklärung bereit. Gib sie bis Ende Frühling ab, sonst schätzt das Finanzamt mit 10 % Aufschlag. Fällige Beträge zieht die Hofkasse am Abend ein, soweit Geld da ist.":  // ↳ Erklärt Frist und Zahlung.
            "Die Steuerpflicht ist beendet. Offene Erklärungen, Bescheide und Beträge laufen weiter. Ein neuer Beginn ist heute noch oder ab dem nächsten Jahr möglich.",  // ↳ Erklärt das Ende.
            546,652,910,Fade,17,23,2);  // ↳ Unter den beiden Karten, zwei Zeilen bis zur Schaltfläche.
        if(!V.Taxed)ConfirmButton(546,714,330,48,"Steuerpflicht beginnen",()=>App.Act(V.SetTaxRule(true),true),blocked:V.TaxRuleBlock(true),primary:true,  // ↳ Die einzige Haupthandlung des Reiters.
            advice:"Ab heute zählt jeder Tag zum Steuerjahr. Die erste Erklärung folgt nach dem Jahresende.");  // ↳ Erklärt die Wirkung vor der Bestätigung.
        else Button(546,714,330,48,"Steuerpflicht beenden",()=>App.Act(V.SetTaxRule(false),true),  // ↳ Beendet die freiwillige Regel.
            advice:"Ab heute zählt kein Tag mehr. Offene Erklärungen und Beträge bleiben. Ein neuer Beginn ist heute noch oder ab dem nächsten Jahr möglich.");  // ↳ Erklärt die Folgen des Endes.
    }  // ↳ Ende von TaxOverview

    void TaxNoticeView(TaxBook? b){  // ↳ Offene Erklärung oder jüngster Bescheid.
        var pending=V.PendingTaxYear;var last=V.LastAssessed;  // ↳ Abzugebendes Jahr und letzter Bescheid.
        var y=pending??last;var n=pending!=null?V.TaxReturn():last?.Notice;  // ↳ Die Vorschau rechnet wie der spätere Bescheid.
        TaxShown=n;  // ↳ Für die Spielprobe.
        if(y==null||n==null){  // ↳ Noch nichts zu zeigen.
            TaxHint(b==null?"Noch keine Steuerpflicht. Du kannst sie im Überblick beginnen.":  // ↳ Ohne Regel.
                "Noch keine Erklärung. Sie liegt nach dem Ende des ersten Jahres mit Steuerpflicht bereit und ist bis Ende Frühling abzugeben.",546,410,910,Ink,18,25,3);  // ↳ Mit Regel im ersten Jahr, darunter ist die Karte frei.
            return;  // ↳ Keine Zahlen und keine Schaltfläche.
        }  // ↳ Ende des leeren Reiters
        var tariff=y.Tariff??TaxTariff.Y2026;  // ↳ Tarif des Steuerjahres.
        int end=pending==null?0:V.TaxDeadline(pending);  // ↳ Letzter Tag der Abgabefrist, 0 nach Fristende.
        string title=pending!=null?$"Steuererklärung für Jahr {y.Year}":$"Steuerbescheid für Jahr {y.Year}"+(n.Estimated?" nach Schätzung":"");  // ↳ Erklärung oder Bescheid.
        string when=pending==null?$"Bescheid vom Tag {y.Assessed}":pending.Filed>0?"Abgegeben · Der Bescheid kommt heute Abend":  // ↳ Stand der Erklärung.
            end>0?$"Abgabe bis Tag {end}":"Frist abgelaufen · Das Finanzamt schätzt heute Abend";  // ↳ Frist oder Schätzung.
        TaxText(title,546,380,450,24,Ink,serif:true);  // ↳ Überschrift über der Karte.
        TaxText(when,1000,382,466,17,pending!=null&&pending.Filed==0&&end==0?Rust:Green,right:true);  // ↳ Frist rechts daneben.
        Box(546,405,920,282,Pine,18);  // ↳ Alle Zeilen auf einer Karte.
        TaxText($"Einnahmen {Euro.Show(y.Revenue)}   −   Ausgaben {Euro.Show(y.Expenses)}   −   Abschreibungen {Euro.Show(y.Depreciation)}",571,433,870,16,Sub);  // ↳ Herkunft des Gewinns.
        float ly=472,ry=472;  // ↳ Laufende Zeilen links und rechts.
        void Left(string name,string value){TaxRow(571,ly,name,value);ly+=32;}  // ↳ Linke Spalte.
        void Right(string name,string value){TaxRow(1041,ry,name,value);ry+=32;}  // ↳ Rechte Spalte.
        Left("Steuerpflichtige Tage",n.Days.ToString(TaxCulture));  // ↳ Anteil am Kalenderjahr.
        Left("Gewinn",Euro.Show(n.Profit));  // ↳ Einnahmen minus Ausgaben und Abschreibungen.
        if(n.Estimated)Left("Schätzung mit 10 % Aufschlag",Euro.Show(n.Base));  // ↳ Grundlage ohne Erklärung.
        Left("Freibetrag Land- und Forstwirte",Euro.Show(-n.Allowance));  // ↳ Anteilig für die Tage.
        Left("Verlustvortrag verrechnet",Euro.Show(-n.Carry));  // ↳ Verluste früherer Jahre.
        Left("Zu versteuern",Euro.Show(n.Taxable));  // ↳ Grundlage der Steuer.
        Left("Verlustvortrag danach",Euro.Show(n.Loss));  // ↳ Für die nächsten Jahre.
        Right("Auf 365 Tage hochgerechnet",Euro.Show(n.Annual));  // ↳ Einkommen eines Kalenderjahres.
        Right($"Jahressteuer nach Tarif {tariff.Law}",Euro.Show(n.Yearly));  // ↳ Tarif auf das Kalenderjahr.
        Right($"Steuer für {n.Days} Tage",Euro.Show(n.Tax));  // ↳ Anteil der steuerpflichtigen Tage.
        if(n.LateFee>0)Right("Verspätungszuschlag",Euro.Show(n.LateFee));  // ↳ Nur bei Schätzung mit Nachzahlung.
        Right("Vorauszahlungen",Euro.Show(-n.Prepaid));  // ↳ Im Jahr schon gezahlt.
        Right(n.Balance>0?"Nachzahlung":n.Balance<0?"Erstattung":"Ausgeglichen",Euro.Show(Math.Abs(n.Balance)));  // ↳ Ergebnis des Bescheids.
        if(pending!=null)ConfirmButton(546,714,330,48,"Erklärung abgeben",()=>App.Act(V.FileTaxReturn(n),true),  // ↳ Gibt genau die gezeigte Erklärung ab, der Kern lehnt veraltete Zahlen ab.
            blocked:V.TaxReturnBlock(),primary:true,advice:"Das Finanzamt setzt die Steuer heute Abend nach diesen Zahlen fest.");  // ↳ Erklärt die Wirkung vor der Abgabe.
    }  // ↳ Ende von TaxNoticeView
}  // ↳ Ende von Hud
