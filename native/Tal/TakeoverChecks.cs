using Godot;  // ↳ Importiert Godot
using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Spielprobe der Hofübergabe (BP-072.04). Sie nimmt den Weg über Hofbuch → Hofkasse → Kassenstand → Hofübergabe und die Hofsuche,
// prüft Sperren in der Anzeige, „Nicht übergeben“, Laden vor der Bestätigung, die Bestätigung selbst, die Hofchronik
// sowie Speichern und Laden. Die Regelprüfung der Bedienelemente läuft auf jeder besuchten Ansicht mit.
public partial class Main  // ↳ Definiert die Klasse Main
{  // ↳ Beginn von Main
    IEnumerable<int> TakeoverChecks(){  // ↳ Definiert TakeoverChecks mit Rückgabetyp IEnumerable<int>
        phase="Hofübergabe";  // ↳ Benennt den Abschnitt in Fehlermeldungen.
        var primary=Store;int slot=Slot;Store=new(System.IO.Path.Combine(QaDir,"hofuebergabe"));  // ↳ Eigene Speicherplätze für die Probe.
        var issues=Ui.FaceIssues.ToHashSet();  // ↳ Nur neue Befunde dieser Probe zählen.
        LoadWorld(Valley.Create(263));Open("");yield return 0;  // ↳ Derselbe Starthof wie in den Kernproben.
        string first=V.S.Name;decimal money=V.F.Money;  // ↳ Gründende Person und Kasse.
        void Name(string text){  // ↳ Tippt einen Namen in das Eingabefeld.
            var field=Ui.Widget<LineEdit>("takeover.name");  // ↳ Das echte Eingabefeld der Seite.
            field.GrabFocus();field.Text=text;field.EmitSignal(LineEdit.SignalName.TextChanged,text);  // ↳ Wie eine Eingabe über die Tastatur.
        }  // ↳ Ende von Name
        IEnumerable<int> Page(){  // ↳ Öffnet die Hofübergabe über das Hofbuch.
            Open("");yield return 0;Open("ledger");yield return 0;Hit("Hofkasse");yield return 0;  // ↳ Hofbuch frisch öffnen, dann die Hofkasse.
            Hit("Kassenstand");yield return 0;Hit("Hofübergabe");yield return 0;  // ↳ Kassenstand und seine Unterseite.
            Must(Ui.TakeoverDraft is {Ok:false,To:""}&&Ui.Shows("Übergabe bestätigen")&&!Ui.HasAction("Übergabe bestätigen")&&Ui.HasAction("Nicht übergeben"),  // ↳ Ohne Namen bleibt die Bestätigung gesperrt.
                "Hofübergabe geöffnet");  // ↳ Die Seite beginnt leer.
            Ui.AuditPremium();Ui.AuditFaces();  // ↳ Bedienelemente im Fenster ohne Überlagerung und nach den Regeln der Schaltflächen.
        }  // ↳ Ende von Page
        IEnumerable<int> Found(string word){  // ↳ Öffnet die Hofübergabe über die Hofsuche.
            Open("");yield return 0;Open("find");yield return 0;  // ↳ Hofsuche aus der freien Ansicht.
            var find=Ui.Widget<LineEdit>("global");  // ↳ Das Suchfeld der Hofsuche.
            find.GrabFocus();find.Text=word;find.EmitSignal(LineEdit.SignalName.TextChanged,word);yield return 0;  // ↳ Wie eine Eingabe über die Tastatur.
            Must(Ui.HasAction("Treffer Hofübergabe"),"Hofsuche findet die Hofübergabe unter "+word);  // ↳ Der Treffer steht in der Liste.
            Hit("Treffer Hofübergabe");yield return 0;  // ↳ Der Spieler wählt den Treffer.
            Must(Panel=="ledger"&&Ui.TakeoverDraft is {Ok:false,To:""}&&Ui.HasAction("Nicht übergeben")&&!Ui.HasAction("Übergabe bestätigen"),  // ↳ Dieselbe leere Seite wie über den Kassenstand.
                "Hofsuche führt zur Hofübergabe");  // ↳ Nennt den Weg im Fehlerfall.
            Ui.AuditPremium();Ui.AuditFaces();  // ↳ Regeln der Bedienelemente auch nach dem Sprung.
        }  // ↳ Ende von Found

        // Sperren erscheinen auf der Seite und ändern nichts. „Nicht übergeben“ führt zurück zum Kassenstand.
        var before=ValleyStore.Encode(V);  // ↳ Stand vor allen Vorschauen.
        foreach(var f in Page())yield return f;  // ↳ Erster Besuch der Seite.
        // F1 und Kurzhilfe erklären auf der Seite die Übergabe. Bisher kam dort wie im Kassenstand die Hofkasse mit dem Kredit (BP-136.01).
        Must(Ui.ContextKey=="takeover"&&Ui.ContextTip==Explanation.All["takeover"].Here.Split(". ")[0],"Kurzhilfe der Hofübergabe · "+Ui.ContextTip);  // ↳ Der Schritt auf der Seite statt des Wegs dorthin.
        KeyPress(Key.F1);yield return 0;  // ↳ Hilfe zur offenen Seite.
        Must(Ui.Explaining&&Ui.GuideTopic=="takeover","F1 auf der Hofübergabe · "+Ui.GuideTopic);  // ↳ Das Thema der Übergabe.
        KeyPress(Key.Escape);yield return 0;  // ↳ Schließt nur die Hilfe.
        Must(Panel=="ledger"&&!Ui.Explaining&&Ui.TakeoverDraft is {Ok:false,To:""}&&Ui.HasAction("Nicht übergeben"),"Esc lässt die Hofübergabe offen");  // ↳ Die leere Eingabe bleibt.
        Name(first.ToLowerInvariant());yield return 0;  // ↳ Dieselbe Person.
        Must(Ui.TakeoverDraft?.Reason==$"{first} leitet den Hof bereits."&&!Ui.HasAction("Übergabe bestätigen"),"Sperre gleiche Person");  // ↳ Die Seite nennt den Grund.
        Name("Mira");yield return 0;  // ↳ Die Helferin lebt schon im Tal.
        Must(Ui.TakeoverDraft?.Reason.StartsWith("Mira lebt schon im Tal")==true&&!Ui.HasAction("Übergabe bestätigen"),"Sperre Name im Tal");  // ↳ Keine Verwechslung.
        Name("Jale");yield return 0;Hit("Bauer");yield return 0;  // ↳ Neue Leitung als Bauer.
        Must(Ui.TakeoverDraft is {Ok:true,To:"Jale",ToMale:true}&&Ui.HasAction("Übergabe bestätigen"),"Bestätigbare Vorschau");  // ↳ Jetzt ist die Bestätigung frei.
        Ui.AuditPremium();Ui.AuditFaces();  // ↳ Auch die volle Gegenüberstellung hält die Regeln ein.
        Hit("Nicht übergeben");yield return 0;  // ↳ Der Spieler lehnt ab.
        Must(Ui.TakeoverDraft==null&&Ui.HasAction("Hofübergabe")&&V.S.Name==first&&before.SequenceEqual(ValleyStore.Encode(V)),"Ablehnen lässt die Leitung im Amt");  // ↳ Zurück im Kassenstand, nichts geändert.

        // Laden vor der Bestätigung verwirft die Eingabe. Die gespeicherte Leitung bleibt im Amt.
        foreach(var f in Page())yield return f;  // ↳ Zweiter Besuch beginnt leer.
        Name("Jale");yield return 0;  // ↳ Eine bestätigbare Vorschau entsteht.
        Must(Ui.TakeoverDraft is {Ok:true},"Vorschau vor dem Laden");  // ↳ Die Vorschau wäre bestätigbar.
        Slot=3;Must(Save(false),"Speichern vor der Bestätigung");Load(3);yield return 0;  // ↳ Der Spieler lädt, statt zu bestätigen.
        Must(V.S.Name==first&&V.Takeovers.Count==0,"Laden vor der Bestätigung");  // ↳ Die bisherige Leitung bleibt.
        foreach(var f in Found("Nachfolge"))yield return f;  // ↳ Nach dem Laden führt die Hofsuche zur neu beginnenden Eingabe.

        // Bestätigung: Name und Figur wechseln, Kasse und Hof bleiben. Eine zweite Übergabe am selben Tag ist gesperrt.
        Name("Jale");yield return 0;Hit("Bauer");yield return 0;  // ↳ Neue Leitung als Bauer.
        var plan=Ui.TakeoverDraft!;  // ↳ Die angezeigte Vorschau.
        Hit("Übergabe bestätigen");yield return 0;  // ↳ Der Spieler bestätigt.
        Must(V.S.Name=="Jale"&&V.Player.Name=="Jale"&&V.S.Male&&V.Takeovers is [{From:var from,To:"Jale"}]&&from==first&&V.F.Money==money&&  // ↳ Leitung gewechselt, Kasse gleich.
            V.Takeovers[0].Assets==Euro.Round(plan.Balance.Total)&&V.S.Journal[0].EndsWith($"Hofübergabe · {first} übergibt den Hof an Jale. Alles Übrige bleibt beim Hof.")&&  // ↳ Übergabebilanz und Tagebuch.
            Ui.HasAction("Hofübergabe")&&Ui.TakeoverDraft==null,"Übergabe bestätigt");  // ↳ Zurück im Kassenstand.
        Ui.AuditPremium();Ui.AuditFaces();  // ↳ Kassenstand nach der Übergabe.
        Hit("Hofübergabe");yield return 0;Name(first);yield return 0;  // ↳ Rückgabe am selben Tag versuchen.
        Must(Ui.TakeoverDraft?.Reason.StartsWith("Heute wurde der Hof bereits übergeben.")==true&&!Ui.HasAction("Übergabe bestätigen"),"Eine Übergabe je Tag");  // ↳ Gesperrt bis morgen.

        // Hofchronik: Die Übergabe steht mit ihrer Bilanz darin, die Gründung nennt weiter die erste Leitung.
        Open("");yield return 0;Open("ledger");yield return 0;Hit("Hofchronik");yield return 0;Hit("Chronik");yield return 0;  // ↳ Hofbuch → Hofchronik → Chronik.
        var search=Ui.Widget<LineEdit>("chronicle.find");  // ↳ Suchfeld der Chronik.
        search.GrabFocus();search.Text="Jale";search.EmitSignal(LineEdit.SignalName.TextChanged,"Jale");yield return 0;  // ↳ Sucht nach der neuen Leitung.
        Must(Ui.ChronicleView is {Tab:1,Lines:1}&&V.ChronicleLines("Jale").Single().Title=="Hofübergabe an Jale"&&  // ↳ Genau eine Zeile.
            V.ChronicleLines().Single(l=>l.Kind=="Hof").Text.StartsWith($"{first} beginnt in "),"Hofchronik");  // ↳ Die Gründung bleibt zeitgetreu.
        Ui.AuditPremium();Ui.AuditFaces();  // ↳ Chronik mit der neuen Zeile.

        // Speichern und Laden behalten die Übergabe genau einmal.
        Slot=3;Must(Save(false),"Speichern nach der Übergabe");var farm=V;Load(3);yield return 0;  // ↳ Speichern und erneut laden.
        Must(V!=farm&&V.S.Name=="Jale"&&V.S.Male&&V.Takeovers.Count==1&&ValleyStore.Encode(V).SequenceEqual(ValleyStore.Encode(farm))&&  // ↳ Der geladene Hof gleicht dem gespeicherten.
            V.ChronicleLines().Count(l=>l.Kind=="Hofübergabe")==1,"Übergabe nach dem Laden");  // ↳ Genau eine Übergabe.

        // Ein ausgebauter Hof mit Kredit, Liefervertrag, Police, Personal, Mira und Regel: Die volle Gegenüberstellung
        // passt mit dem längsten erlaubten Namen ohne Kürzung auf die Karte.
        var rich=Valley.Create(783);rich.F.Money=800;  // ↳ Derselbe Hof wie in der Kernprobe „Betrieb“.
        void Drain(){for(int i=0;i<30000&&(rich.Busy||rich.Player.Next!=null);i++)rich.Advance(.05);}  // ↳ Wartet auf die Arbeit der Hofperson.
        Must(rich.Build("coop",new(-9,0)).Ok&&rich.Poultry(rich.S.Flocks.Single().Id,"hen").Ok,"Stall und Huhn");Drain();  // ↳ Tiere auf dem Hof.
        Must(rich.Order("hoe",new(0,0)).Ok,"Beet");Drain();  // ↳ Ein Beet für den Vertrag.
        Must(rich.RememberSowing(rich.F.Tiles.Single().Id,"pea",0).Ok&&rich.SignDeal(rich.DealQuote("pea",new(3,1),true)).Ok,"Liefervertrag");  // ↳ Abnehmer mit Abholterminen.
        Must(rich.Engage("tomke",Contract.Teilzeit).Ok&&rich.Appoint("tomke").Ok&&rich.PlanMira(1|4).Ok&&rich.AddRule("dry",95).Ok,"Personal und Regel");  // ↳ Zuständigkeiten.
        Must(rich.SetMoneyRules(new(CreditRisk.Normal,true,false,false)).Ok&&rich.AcceptFinance(rich.FinancePlan(CreditAction.Borrow,25,2)).Ok&&rich.TakeCover().Ok,"Kredit und Police");  // ↳ Gläubiger und Police.
        // Dazu Steuern mit offener Nachzahlung, ein Offenstall mit vier Weidetieren und ein Bienenvolk: Auch die längsten
        // Zeilen für Eigentum und Verpflichtungen passen ohne Kürzung (BP-071.10, BP-052.01, BP-052.02).
        Must(rich.SetTaxRule(true).Ok,"Steuerpflicht");rich.S.Taxes!.Open.Add(new(1,TaxClaim.Settlement,214.64m,rich.F.Day+5));  // ↳ Offene Nachzahlung, nur für diese Probe.
        rich.F.Money+=3_000;int stall=0,stand=0;  // ↳ Geld für Stall, Tiere, Stand und Volk.
        foreach(var c in new Cell[]{new(-8,6),new(-8,-7),new(6,7),new(7,-7),new(-6,8),new(5,8)})  // ↳ Feste Plätze wie in der Weidetierprobe.
            if(rich.Build(Pasture.Kind,c).Ok){stall=rich.S.Sites.Single(b=>b.Kind==Pasture.Kind).Id;break;}  // ↳ Der erste freie Platz.
        foreach(var c in from x in Enumerable.Range(-9,19) from z in Enumerable.Range(1,12) orderby Math.Abs(x)+z,x,z select new Cell(x,z))  // ↳ Suchordnung der Imkereiprobe.
            if(rich.Build("hive",c).Ok){stand=rich.At(c)!.Id;break;}  // ↳ Der erste freie Platz.
        Must(stall!=0&&stand!=0,"Offenstall und Bienenstand");  // ↳ Beide Bauten stehen.
        foreach(var kind in new[]{"schaf","schaf","ziege","ziege"}){Must(rich.Herding(stall,"pas_buy",kind).Ok,"Weidetier "+kind);Drain();}  // ↳ Ein voller Offenstall.
        Must(rich.Beekeeping(stand,"bee_buy").Ok,"Bienenvolk");Drain();  // ↳ Ein Volk in der Beute.
        LoadWorld(rich);Open("");yield return 0;  // ↳ Der ausgebaute Hof im Spiel.
        foreach(var f in Page())yield return f;  // ↳ Hofübergabe auf dem ausgebauten Hof.
        Name("Johanna-Friederike Ost");yield return 0;  // ↳ 22 Zeichen, die längste erlaubte Eingabe.
        Must(Ui.TakeoverDraft is {Ok:true,To:"Johanna-Friederike Ost"} full&&full.Lines[3].Before.Contains("Liefervertrag")&&full.Lines[3].Before.Contains("Mira")&&  // ↳ Alle Verpflichtungen sichtbar.
            full.Lines[3].Before.Contains($"Steuerpflicht beim Finanzamt, 214,64 € fällig an Tag {rich.F.Day+5}")&&full.Lines[1].Before.Contains(" · 2 Schafe · 2 Ziegen · 1 Bienenvolk")&&!Ui.TakeoverCut,  // ↳ Steuern und Tiere ohne Kürzung.
            "Volle Gegenüberstellung ohne Kürzung · "+Ui.TakeoverDraft?.Lines[1].Before+" / "+Ui.TakeoverDraft?.Lines[3].Before);  // ↳ Nennt die längsten Zeilen im Fehlerfall.
        Ui.AuditPremium();Ui.AuditFaces();  // ↳ Regeln der Bedienelemente auch auf der vollen Seite.
        Hit("Übergabe bestätigen");yield return 0;  // ↳ Übergabe auf dem ausgebauten Hof.
        var entry=V.ChronicleLines().Single(l=>l.Kind=="Hofübergabe");  // ↳ Die neue Chronikzeile.
        Must(V.S.Name=="Johanna-Friederike Ost"&&V.Bank.Loan!=null&&V.S.Deal!=null&&V.Foreman!=null&&Ui.Body.GetStringSize(entry.Text,fontSize:14).X<=702,  // ↳ Hof unverändert, Zeile passt in die Chronik.
            "Chronikzeile mit langem Namen · "+entry.Text);  // ↳ Nennt den Text im Fehlerfall.
        var found=Ui.FaceIssues.Except(issues).ToArray();Must(found.Length==0,string.Join(" / ",found));  // ↳ Keine neuen Befunde an Beschriftungen und Trefferflächen.
        Open("");Store=primary;Slot=slot;  // ↳ Stellt Speicherort und Platz wieder her.
        GD.Print($"OK HOFUEBERGABE SPIEL · Hofbuch → Hofkasse → Kassenstand → Hofübergabe und Hofsuche „Nachfolge“ · F1 und Kurzhilfe erklären dort die Übergabe · Sperren für {first} und Mira sichtbar · Nicht übergeben und Laden vor der Bestätigung lassen {first} im Amt · Bestätigung an Jale als Bauer mit gleicher Kasse {Euro.Show(money)} · Chronik und Laden mit genau einer Übergabe · ausgebauter Hof mit Steuern, vier Weidetieren, Bienenvolk und 22 Zeichen langem Namen ohne Kürzung");  // ↳ Beleg für den Prüflauf.
    }  // ↳ Ende von TakeoverChecks
}  // ↳ Ende von Main
