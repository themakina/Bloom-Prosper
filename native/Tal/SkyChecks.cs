using Godot;  // ↳ Nutzt das Suchfeld von Godot.
using Bloom;  // ↳ Nutzt Euro und Ergebnisse des Kerns.
namespace Tal;  // ↳ Ordnet die Probe dem Tal zu.

public partial class Main  // ↳ Ergänzt die Clientproben um die Wetterstation.
{  // ↳ Beginn von Main
    // Wetterstation mit Talprognose (BP-103.17). Geprüft werden der Verweis „Wetter morgen“ in der Hofübersicht, das
    // Fenster ohne Station, der Sperrgrund ohne Geld, der Kauf über die Hauptschaltfläche mit einer einzigen Buchung,
    // die gesperrte zweite Aufstellung, die Standortwahl mit Vorige, Nächste und Zeigen, das kostenlose Umstellen an
    // ein Beet, die Rückschau nach zwei Messungen, der Verweis zum Talboten mit seiner Talprognose, die Hofsuche und die
    // Regeln für Bedienelemente. Das Ansehen ohne Kauf ändert den Spielstand nicht.
    IEnumerable<int> SkyChecks(){  // ↳ Liefert die Bildschritte der Probe.
        phase="Wetterstation";  // ↳ Benennt Fehlermeldungen dieser Probe.
        LoadWorld(Valley.Create(263));Open("");yield return 0;  // ↳ Ein frischer Hof ohne Station und mit Startgeld.
        void Do(Result r){Must(r.Ok,r.Message);Drain();}  // ↳ Führt einen Befehl aus und wartet die Arbeit ab.
        int issues=Ui.FaceIssues.Count;  // ↳ Befunde der Bedienregeln vor dieser Probe.
        var untouched=ValleyStore.Encode(V);  // ↳ Spielstand vor dem Ansehen.
        // Breitenprobe für Texte ohne Schaltfläche: Sie dürfen bei normaler Schrift nicht gekürzt werden.
        const float span=347;  // ↳ Breite der Seitenkarte wie Span im Fenster.
        void Fits(string text,int size,float width,string where,bool serif=false)=>  // ↳ Misst einen Text in der Schrift des Fensters.
            Must(Ui.SkyWidth(text,size,serif)<=width,$"Text passt nicht · {where} · {text}");  // ↳ Nennt Ort und Text.

        // Hof → Heute im Blick → Wetter morgen.
        Open("farm");yield return 0;yield return 0;  // ↳ Öffnet die Hofübersicht.
        Must(Ui.HasAction("Wetterstation"),"Verweis Wetter morgen in der Hofübersicht");  // ↳ Der Wert ist ein Verweis.
        int regions=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Trefferflächen ohne Überlagerung, Beschriftung ungekürzt.
        Hit("Wetterstation");yield return 0;yield return 0;  // ↳ Folgt dem Verweis.
        Must(Panel=="sky","Wetter morgen öffnet die Wetterstation");  // ↳ Das Seitenfenster ist offen.
        KeyPress(Key.F1);yield return 0;Must(Ui.Explaining&&Ui.GuideTopic=="sky","Hilfe zur Wetterstation · "+Ui.GuideTopic);  // ↳ F1 erklärt Standort und Messung statt des Talboten (BP-136.01).
        KeyPress(Key.Escape);yield return 0;Must(!Ui.Explaining&&Panel=="sky","Wetterstation nach der Hilfe");  // ↳ Escape schließt nur die Hilfe.
        Fits($"{Valley.Content.Weather["mist"]}   ·   -12 °C",26,span,"Talprognose",true);  // ↳ Längster Wettername mit zweistelligem Frost.
        // Ohne Station: Erklärung, Kauf gesperrt mit dem Grund aus dem Kern, Standortwahl nur bei mehreren Orten.
        var poor=V.StationOffer(V.Home.Id);  // ↳ Mit dem Startgeld reicht es nicht.
        bool several=V.StationSites().Count>1;  // ↳ Weitere eigene Orte neben dem Landhaus.
        Must(!poor.Ok&&poor.Reason.StartsWith("Für die Wetterstation fehlen",StringComparison.Ordinal)&&Ui.Locked("Wetterstation aufstellen")&&  // ↳ Kauf ohne Geld gesperrt.
            !Ui.HasAction("Wetterstation aufstellen")&&Ui.HasAction("Standort zeigen")&&Ui.HasAction("Zum Talboten")&&  // ↳ Zeigen und Rückweg bleiben offen.
            Ui.HasAction("Nächster Standort")==several&&Ui.Locked("Nächster Standort")==!several,"Fenster ohne Station");  // ↳ Wahl nur bei mehreren Orten.
        Must(Ui.Faces.Any(f=>f.Id=="Standort zeigen"&&f.Role==FaceRole.Secondary),"Zeigen ist eine Platte wie Vorige und Nächste");  // ↳ Nur die Kamera wandert, darum kein Verweis mit Pfeil (BP-105.05).
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Prüft das Fenster ohne Station.
        Open("");yield return 0;  // ↳ Schließt das Fenster.
        Must(V.S.Station==null&&ValleyStore.Encode(V).SequenceEqual(untouched),"Ansehen ändert den Hof nicht");  // ↳ Lesen legt nichts an.

        // Kauf am Landhaus mit genug Geld: eine Buchung, danach ist dieselbe Aufstellung gesperrt.
        V.F.Money=500;Open("sky");yield return 0;yield return 0;  // ↳ Genug Geld und das Fenster erneut.
        Must(Ui.SkyPick==V.Home.Id&&Ui.HasAction("Wetterstation aufstellen"),"Kauf am Landhaus angeboten");  // ↳ Die Wahl beginnt am Landhaus.
        decimal kit=V.F.Log.Expense.GetValueOrDefault("Ausrüstung");  // ↳ Ausgaben für Ausrüstung vor dem Kauf.
        Hit("Wetterstation aufstellen");yield return 0;yield return 0;  // ↳ Hauptschaltfläche mit Preis.
        Must(Panel=="sky"&&V.S.Station is {} bought&&bought.Site==V.Home.Id&&V.F.Money==500-WeatherStation.Price&&  // ↳ Station am Landhaus, Kasse einmal belastet.
            V.F.Log.Expense["Ausrüstung"]==kit+WeatherStation.Price&&Note.StartsWith("Wetterstation aufgestellt",StringComparison.Ordinal),"Kauf über das Fenster");  // ↳ Hauptbuch und Meldung.
        Must(!Ui.HasAction("Wetterstation aufstellen")&&Ui.Locked("Wetterstation umstellen")&&!Ui.HasAction("Wetterstation umstellen"),"Zweite Aufstellung gesperrt");  // ↳ Kein Doppelkauf, kein Umstellen an denselben Ort.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Prüft das Fenster mit Station vor der ersten Messung.

        // Ein Beet als zweiter Standort: Nächste wählt es, Zeigen führt die Kamera hin, Umstellen kostet nichts.
        Open("");yield return 0;  // ↳ Schließt das Fenster für die Feldarbeit.
        Do(V.Order("hoe",new(0,0)));  // ↳ Legt ein Beet an.
        var bed=V.S.Sites.Single(s=>s.Kind=="bed"&&s.Owner==0);  // ↳ Das neue Beet.
        Open("sky");yield return 0;yield return 0;  // ↳ Wieder die Wetterstation.
        int steps=0;  // ↳ Zählt die Schritte bis zum Beet.
        while(Ui.SkyPick!=bed.Id&&steps<V.StationSites().Count){Hit("Nächster Standort");yield return 0;steps++;}  // ↳ Rückt bis zum Beet weiter.
        Must(Ui.SkyPick==bed.Id&&Ui.HasAction("Wetterstation umstellen"),"Nächste wählt das Beet");  // ↳ Das Beet ist gewählt und frei.
        Hit("Voriger Standort");yield return 0;  // ↳ Ein Schritt zurück.
        Must(Ui.SkyPick!=bed.Id,"Vorige wählt einen anderen Standort");  // ↳ Die Wahl wandert zurück.
        Hit("Nächster Standort");yield return 0;  // ↳ Wieder zum Beet.
        Hit("Standort zeigen");yield return 0;  // ↳ Kamera zum gewählten Beet.
        Must(Panel=="sky"&&Selected==bed.Id&&Ui.SkyPick==bed.Id,"Zeigen wählt das Beet, das Fenster bleibt offen");  // ↳ Fenster und Wahl bleiben.
        decimal cash=V.F.Money;  // ↳ Kasse vor dem Umstellen.
        Hit("Wetterstation umstellen");yield return 0;yield return 0;  // ↳ Stellt die Station ans Beet.
        Must(V.StationSite?.Id==bed.Id&&V.F.Money==cash&&Ui.Locked("Wetterstation umstellen"),"Umstellen ans Beet ohne Kosten");  // ↳ Kostenlos, am selben Ort danach gesperrt.

        // Drei Abende: Am Kauftag fehlt noch die Ansage vom Vorabend, danach misst die Station zweimal am Beet. Die
        // Rückschau zeigt beide Messungen, die Ortsangabe folgt erst ab drei.
        for(int night=0;night<3;night++){Must(Act(V.Finish()),"Tagesabschluss");yield return 0;}  // ↳ Drei Abende, zwei davon mit Messung.
        Open("sky");yield return 0;yield return 0;  // ↳ Das Fenster nach den Messungen.
        var review=V.StationReview(bed.Id);  // ↳ Rückschau am Beet aus dem Kern.
        Must(review.Readings==2&&!review.Settled&&V.LocalForecast(review)==null&&review.Recent.All(r=>r.Site==bed.Id),"Rückschau am Beet");  // ↳ Zwei Einträge, noch keine Ortsangabe.
        foreach(var r in review.Recent)Fits(WeatherStation.GapText(r.Gap),15,167,"Abweichung");  // ↳ Die Spalte Abweichung reicht.
        Fits($"Standort   ·   {V.StationPlace(bed)}   ·   seit Tag {V.S.Station!.Since}",15,span,"Standort");  // ↳ Die Standortzeile reicht.
        Fits(review.BiasText,15,span,"Mittel");  // ↳ Der Satz zur mittleren Abweichung reicht.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Prüft das Fenster mit Rückschau.

        // Talbote: Die erste Zeile nennt heute und morgen mit Temperatur. Der Verweis führt hinüber.
        Hit("Zum Talboten");yield return 0;yield return 0;  // ↳ Weg zum Talboten.
        string weather=$"Morgen · {Valley.Content.Weather[V.F.Forecast]} {V.ForecastTomorrow}\u00A0°C";  // ↳ Ansage für morgen wie im Kern, Zahl und Grad durch ein geschütztes Leerzeichen verbunden.
        Must(Panel=="paper"&&V.Edition().Count(l=>l.Contains(weather,StringComparison.Ordinal))==1,"Talbote mit Talprognose");  // ↳ Genau eine Wetterzeile.
        regions+=Ui.AuditPremium();  // ↳ Der Talbote bleibt ohne Überlagerung.

        // Hofsuche: „Wetterstation“ führt in das Fenster.
        Open("find");yield return 0;  // ↳ Öffnet die Hofsuche.
        var global=Ui.Widget<LineEdit>("global");  // ↳ Das Suchfeld.
        global.GrabFocus();global.Text="Wetterstation";global.EmitSignal(LineEdit.SignalName.TextChanged,global.Text);yield return 0;  // ↳ Tippt den Suchbegriff.
        Hit("Treffer Wetterstation");yield return 0;yield return 0;  // ↳ Wählt den Treffer.
        Must(Panel=="sky","Hofsuche führt zur Wetterstation");  // ↳ Das Fenster ist offen.
        Open("");yield return 0;  // ↳ Schließt das Fenster.
        Must(Ui.FaceIssues.Count==issues,"Bedienregeln\n"+string.Join("\n",Ui.FaceIssues));  // ↳ Keine neuen Befunde der Bedienregeln.
        GD.Print($"OK WETTERSTATION FENSTER · Hofübersicht und Hofsuche führen hinein, der Verweis zum Talboten zeigt dort die Talprognose · Kauf ohne Geld gesperrt, einmal für {Euro.Show(WeatherStation.Price)} gebucht · "+  // ↳ Meldet das Ergebnis.
            $"Standortwahl, Zeigen als Platte und kostenloses Umstellen ans Beet · Rückschau nach zwei Messungen ohne Ortsangabe · {regions} Bedienflächen ohne Überlagerung · Ansehen ohne Wirkung");  // ↳ Zählt die geprüften Flächen.
    }  // ↳ Ende von SkyChecks
}  // ↳ Ende von Main
