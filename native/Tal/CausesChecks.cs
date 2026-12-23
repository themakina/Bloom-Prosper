using Godot;  // ↳ Importiert Godot
using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Main  // ↳ Definiert die Klasse Main
{  // ↳ Beginn von Main
    // Ursachen für Güte und Ertrag im Hofbuch (BP-091.07, erste Stufe). Geprüft werden der Weg über die Übersicht,
    // die leere Seite, die Liste der bepflanzten Beete, die Wahl eines Beets, die Werte aus derselben Rechnung wie im
    // Kern, der Sprung in den Pflanzenverlauf des Beets, der Rückweg, die Zeile der erwarteten Ernten in der Übersicht
    // und die Regeln für Bedienelemente.
    IEnumerable<int> CausesChecks(){  // ↳ Definiert CausesChecks mit Rückgabetyp IEnumerable<int>
        phase="Ursachen";  // ↳ Setzt phase auf "Ursachen"
        LoadWorld(Valley.Create(263));V.F.Money=400;Open("");yield return 0;  // ↳ Ruft LoadWorld mit Valley.Create(263) auf
        Ui.OpenOverview();yield return 0;yield return 0;  // ↳ Ruft Ui.OpenOverview auf
        Hit("Übersicht Ursachen");yield return 0;yield return 0;  // ↳ Löst „Übersicht Ursachen“ im Test aus
        Must(Panel=="ledger"&&Ui.ReviewTab==Hud.CausesTab&&V.CropCauses().Count==0,"Leere Ursachenseite");  // ↳ Prüft „Leere Ursachenseite“
        // F1 und Kurzhilfe erklären die Ursachen. Bis zum 23.12. kam dort der Zeitvergleich (BP-136.01).
        Must(Ui.ContextKey=="ursachen"&&Ui.ContextTip==Explanation.All["ursachen"].Here.Split(". ")[0],"Kurzhilfe der Ursachen · "+Ui.ContextTip);  // ↳ Der erste Schritt unter „Beete“.
        KeyPress(Key.F1);yield return 0;  // ↳ Hilfe zur offenen Seite.
        Must(Ui.Explaining&&Ui.GuideTopic=="ursachen","F1 auf den Ursachen · "+Ui.GuideTopic);  // ↳ Das Thema der Ursachen.
        KeyPress(Key.Escape);yield return 0;  // ↳ Schließt nur die Hilfe.
        Must(Panel=="ledger"&&!Ui.Explaining&&Ui.ReviewTab==Hud.CausesTab&&Ui.HasAction("Ursachen Betrieb"),"Esc lässt die Ursachen offen");  // ↳ Zurück unter „Beete“.
        int regions=Ui.AuditPremium();  // ↳ Initialisiert regions mit Ui.AuditPremium()

        // Zwei Beete aus dem Startsaatgut, das zweite dicht gesät.
        Open("");yield return 0;  // ↳ Ruft Open mit "" auf
        var beds=new List<int>();  // ↳ Initialisiert beds mit ein neues Objekt vom Typ List<int>
        for(int z=0;z<=12&&beds.Count<2;z+=2)for(int x=-2;x<=12&&beds.Count<2;x+=2){  // ↳ Wiederholt den Schritt, solange z<=12&&beds.Count<2
            var c=new Cell(x,z);  // ↳ Initialisiert c mit ein neues Objekt vom Typ Cell
            if(!V.Order("hoe",c).Ok)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls !V.Order("hoe",c).Ok
            for(int i=0;V.Busy&&i<4000;i++)V.Advance(.4);  // ↳ Wiederholt den Schritt, solange V.Busy&&i<4000
            var sow=V.Order("sow",c,"radish",beds.Count==1?1:0);  // ↳ Initialisiert sow mit V.Order("sow",c,"radish",beds.Count==1?1:0…
            if(!sow.Ok)sow=V.Order("sow",c,"radish");  // ↳ Setzt sow auf V.Order("sow",c,"radish"), falls !sow.Ok
            Must(sow.Ok,"Aussaat: "+sow.Message);  // ↳ Prüft sow.Ok
            for(int i=0;V.Busy&&i<4000;i++)V.Advance(.4);  // ↳ Wiederholt den Schritt, solange V.Busy&&i<4000
            beds.Add(V.At(c)!.Id);  // ↳ Ergänzt V.At(c)!.Id in beds
        }  // ↳ Ende von Zählschleife
        Must(beds.Count==2,"Zwei Beete");  // ↳ Prüft „Zwei Beete“
        Must(V.SetChainRules(3,3,3).Ok,"Wetterstufen vorbereiten");  // ↳ Die Gegenprobe nutzt vier wirksame Ereignisarten.
        var history=V.History(V.F.Find(beds[1])!)!;history.Hail=1;history.Frost=3;history.Rot=6;history.Thirst=6;  // ↳ Nur das zweite Beet enthält überlagerte Schäden.
        Ui.OpenCauses();yield return 0;yield return 0;  // ↳ Ruft Ui.OpenCauses auf
        var list=V.CropCauses();  // ↳ Initialisiert list mit V.CropCauses()
        Must(list.Count==2&&Ui.HasAction($"Ursachen Beet {beds[0]}")&&Ui.HasAction($"Ursachen Beet {beds[1]}"),"Beide Beete in der Liste");  // ↳ Prüft „Beide Beete in der Liste“
        foreach(var c in list){  // ↳ Verarbeitet jedes c aus list
            var t=V.F.Find(c.Bed)!;  // ↳ Initialisiert t mit V.F.Find(c.Bed)!
            Must(c.Grade==V.Game.Grade(t)&&c.Units==V.Game.HarvestUnits(t)&&c.GradeSum==c.Grade&&c.UnitSum==c.Units,$"Beet {c.Bed} wie im Kern");  // ↳ Prüft c.Grade==V.Game.Grade(t)&&c…
        }  // ↳ Ende von Schleife über list
        regions+=Ui.AuditPremium();  // ↳ Ergänzt regions um Ui.AuditPremium()
        int scale=Desk.Text;Desk.Text=120;var before=ValleyStore.Encode(V);  // ↳ Auch bei großer Schrift müssen beide Wechsel erreichbar sein.
        Hit($"Ursachen Beet {beds[1]}");yield return 0;yield return 0;  // ↳ Die Summenseite des betroffenen Beets wählen.
        Hit("Ursachen Wetter");yield return 0;yield return 0;  // ↳ Über die echte Schaltfläche die Einzelwirkungen öffnen.
        Must(Ui.ShownWeather is {Weather.Count:4,WeatherGrade:-1,WeatherLoss:3} shown&&shown.Bed==beds[1]&&shown.Weather.Any(w=>w.Label=="Hagel"&&w.Count==1),"Hagel und drei Nachtfolgen am gewählten Beet");  // ↳ Keine doppelte Anrechnung beim gemeinsamen Auftreten.
        regions+=Ui.AuditPremium();Hit("Ursachen Wetter");yield return 0;yield return 0;  // ↳ Dieselbe Fläche führt zur Rechnung zurück.
        Must(Ui.ShownWeather==null&&Ui.HasAction("Ursachen Wetter"),"Zurück zur Rechnung desselben Beets");  // ↳ Keine Auswahländerung durch den Seitenwechsel.
        Hit("Ursachen Wetter");yield return 0;Hit($"Ursachen Beet {beds[0]}");yield return 0;yield return 0;  // ↳ Direkt aus den Details ein anderes Beet öffnen.
        Must(Ui.ShownWeather==null&&!Ui.HasAction("Ursachen Wetter")&&before.SequenceEqual(ValleyStore.Encode(V)),"Kein alter Beleg am gesunden Beet und keine Hofänderung");  // ↳ Nur das betroffene Beet darf die Detailseite anbieten.
        Desk.Text=scale;GD.Print("OK WETTERBILANZ · Hofbuch bei 120 % Schrift · vier Einzelbelege, einmaliger Abzug, Rechnung und Beetwechsel ohne Buchung");  // ↳ Die folgende Probe verwendet wieder die bisherige Schriftgröße.
        Hit($"Ursachen Beet {list[^1].Bed}");yield return 0;  // ↳ Ruft Hit auf
        regions+=Ui.AuditPremium();  // ↳ Ergänzt regions um Ui.AuditPremium()
        Hit("Ursachen Pflanzenverlauf");yield return 0;  // ↳ Löst „Ursachen Pflanzenverlauf“ im Test aus
        Must(Panel=="nature"&&Ui.MeasuredSite==list[^1].Bed,"Pflanzenverlauf des gewählten Beets");  // ↳ Prüft „Pflanzenverlauf des gewählten Beets“
        Ui.OpenCauses();yield return 0;  // ↳ Ruft Ui.OpenCauses auf
        Hit("Ursachen Übersicht");yield return 0;  // ↳ Löst „Ursachen Übersicht“ im Test aus
        Must(Panel=="ledger"&&Ui.ReviewTab==Hud.OverviewTab,"Zurück zur Übersicht");  // ↳ Prüft „Zurück zur Übersicht“
        var harvest=V.Overview().Single(l=>l.Key=="harvest");  // ↳ Initialisiert harvest mit den eindeutigen Treffer aus V.Overview()
        var first=V.FirstRipening();  // ↳ Initialisiert first mit V.FirstRipening()
        int nights=first==null?0:Valley.NightsToRipe(first);  // ↳ Initialisiert nights mit je nach first==null entweder 0 oder Valley.NightsToRi…
        Must(harvest.Target=="causes"&&first!=null&&harvest.Cause.StartsWith($"Zuerst reif: {first.Definition.Name}.",StringComparison.Ordinal)&&  // ↳ Prüft harvest.Target=="causes"&&first!…
            harvest.Value==$"{list.Sum(c=>c.Units)} Stück aus 2 Beeten, reif frühestens in {(nights==1?"einer Nacht":$"{nights} Nächten")}",  // ↳ Verknüpft die Teilausdrücke mit ==
            "Erwartete Ernten in der Übersicht · "+harvest.Value+" · "+harvest.Cause);  // ↳ Übergibt "Erwartete Ernten in der Übersicht · "…
        Hit("Übersicht Erwartete Ernten");yield return 0;  // ↳ Löst „Übersicht Erwartete Ernten“ im Test aus
        Must(Panel=="ledger"&&Ui.ReviewTab==Hud.CausesTab,"Übersicht führt zu den Ursachen");  // ↳ Prüft „Übersicht führt zu den Ursachen“
        Open("");yield return 0;  // ↳ Ruft Open mit "" auf
        GD.Print($"OK URSACHEN IM HOFBUCH · F1 und Kurzhilfe erklären die Ursachen · leere Seite · {list.Count} Beete mit Güte und erwarteter Ernte wie im Kern · Beet gewählt · Pflanzenverlauf des Beets · Rückweg zur Übersicht · erwartete Ernten der Übersicht führen hierher · {regions} Bedienflächen geprüft");  // ↳ Gibt $"OK URSACHEN IM HOFBUCH · leere… aus
        foreach(var frame in QuestionChecks())yield return frame;  // ↳ Die Warum-Fragen zum Betrieb (BP-091.08) stehen auf derselben Seite und laufen mit.
    }  // ↳ Ende von CausesChecks
}  // ↳ Ende von Main
