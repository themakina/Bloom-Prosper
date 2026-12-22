using Godot;  // ↳ Nutzt das Suchfeld von Godot.
using Bloom;  // ↳ Nutzt Euro und Ergebnisse des Kerns.
namespace Tal;  // ↳ Ordnet die Probe dem Tal zu.

public partial class Main  // ↳ Ergänzt die Clientproben um den Streifzug ins Umland.
{  // ↳ Beginn von Main
    // Streifzug ins Umland (BP-093.01). Geprüft werden die Hofsuche, das Fenster mit beiden Orten, die Sperre am Bach ohne
    // Angel, die Breite aller Texte in allen Jahreszeiten, „Wanderweg zeigen“ und der Wegweiser in der Welt, der Start über
    // das Fenster, die ausgeblendete Figur unterwegs, Speichern und Laden unterwegs, die Funde im Lager mit gezeichneten
    // Zeichen, der zweite Gang am selben Tag, Angel und Tageskarte am Bach und die Regeln für Bedienelemente. Ansehen ändert nichts.
    // Wildküche (BP-093.02): Verweis vom Umland zur Bauplanung und zur Einkochküche, Reiter „Umland“ mit beiden Seiten,
    // Weg vom Rezept ohne Fund zurück ins Umland, Ansatz des Pestos über das Küchenfenster und Laden mit Glas am Herd.
    // Geschichte der Region (BP-093.03): Reiter „Geschichte“ vor und nach den ersten Orten, Breite aller Texte, Wahl eines
    // Orts, Hofpost mit „Zur Geschichte“, Hofsuche und der Weg in die Hofchronik mit dem Filter Heimatkunde.
    IEnumerable<int> OutskirtsChecks(){  // ↳ Liefert die Bildschritte der Probe.
        phase="Umland";  // ↳ Benennt Fehlermeldungen dieser Probe.
        LoadWorld(Valley.Create(263));Open("");yield return 0;  // ↳ Ein frischer Hof am Morgen des ersten Tags.
        V.F.Money=500;  // ↳ Geld für Angel und Tageskarte.
        int issues=Ui.FaceIssues.Count;  // ↳ Befunde der Bedienregeln vor dieser Probe.
        var untouched=ValleyStore.Encode(V);  // ↳ Spielstand vor dem Ansehen.
        var wide=new List<string>();  // ↳ Zu breite Texte, gesammelt für eine Meldung.
        void Fits(string text,int size,float width,string where,bool serif=false){  // ↳ Misst einen Text in der Schrift des Fensters.
            if(Ui.SkyWidth(text,size,serif)>width)wide.Add($"{where} · {text} · {Ui.SkyWidth(text,size,serif):0} von {width:0} px");  // ↳ Nennt Ort, Text und Breite.
        }  // ↳ Ende von Fits

        // Hofsuche → Umland. Der Wald ist offen, der Bach ohne Angel gesperrt.
        Open("find");yield return 0;  // ↳ Öffnet die Hofsuche.
        var global=Ui.Widget<LineEdit>("global");  // ↳ Das Suchfeld.
        global.GrabFocus();global.Text="Talbach";global.EmitSignal(LineEdit.SignalName.TextChanged,global.Text);yield return 0;  // ↳ Sucht mit einem Ortsnamen.
        Hit("Treffer Umland");yield return 0;yield return 0;  // ↳ Wählt den Treffer.
        Must(Panel=="umland","Hofsuche führt ins Umland");  // ↳ Das Fenster ist offen.
        var wood=V.PreviewForay(Outskirts.Forest);var brook=V.PreviewForay(Outskirts.Brook);  // ↳ Angebote des Kerns.
        Must(wood.Ok&&Ui.HasAction("Streifzug Talwald")&&Ui.RoleOf("Streifzug Talwald")==FaceRole.Primary,"Talwald angeboten · "+wood.Problem);  // ↳ Hauptschaltfläche.
        Must(!brook.Ok&&brook.Problem.StartsWith("Kaufe zuerst eine Angel",StringComparison.Ordinal)&&Ui.Locked("Streifzug Talbach"),"Talbach ohne Angel gesperrt");  // ↳ Sperrgrund aus dem Kern.
        Must(Ui.HasAction("Wanderweg zeigen"),"Verweis zum Wanderweg");  // ↳ Der Weg in die Welt.
        int regions=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Prüft das Fenster am ersten Morgen.
        Must(Ui.HasAction("Umland Orte")&&Ui.HasAction("Umland Geschichte")&&!Ui.loreTab,"Fenster beginnt auf dem Reiter Orte");  // ↳ Zwei Reiter, Orte zuerst.
        Hit("Umland Geschichte");yield return 0;yield return 0;  // ↳ Wechselt zur Geschichte der Region.
        Must(Ui.loreTab&&Ui.Locked("Heimatkunde in der Hofchronik")&&!Ui.HasAction("Streifzug Talwald")&&!Ui.HasAction("Geschichte flurkreuz"),"Geschichte ohne entdeckten Ort");  // ↳ Noch nichts zu zeigen.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Prüft den leeren Reiter.
        Hit("Umland Orte");yield return 0;yield return 0;  // ↳ Zurück zu den Orten.
        Must(!Ui.loreTab&&Ui.HasAction("Streifzug Talwald"),"Zurück auf dem Reiter Orte");  // ↳ Die Orte sind wieder da.

        // Breite aller Texte: Zustände, Spannen und Ausblick in jeder Jahreszeit, beide Schaltflächen.
        foreach(var state in new[]{"Wanderweg am Hofrand","Kein Weg zum Wanderweg","Unterwegs zum Wanderweg","Auf dem Heimweg"})Fits(state,24,347,"Zustand",true);  // ↳ Zustände ohne Ort.
        foreach(var place in Outskirts.Places){  // ↳ Beide Orte.
            Fits($"Unterwegs {place.There}",24,347,"Zustand unterwegs",true);Fits($"Danach {place.Minutes} Min. {place.There}",15,347,"Dauer unterwegs");  // ↳ Zustand unterwegs.
            Fits(place.Name,20,293,"Name",true);Fits($"{place.Minutes} Min. ab dem Wanderweg   ·   Angel",15,293,"Dauer");Fits(Hud.ForayButton(place),16,327,"Schaltfläche");  // ↳ Kopf und Start.
            for(int season=0;season<4;season++){  // ↳ Jede Jahreszeit.
                var goods=Outskirts.At(place.Key,season).ToArray();  // ↳ Waren der Jahreszeit.
                int most=Math.Min(goods.Sum(g=>g.Most+1),place.Key==Outskirts.Brook?Outskirts.DailyFish:99);  // ↳ Größte Spanne mit Pilzwetter.
                Fits(Hud.ForayRange(new(default!,0,0,most,string.Join(", ",goods.Select(g=>g.Name)),"")),15,293,"Spanne");  // ↳ Längste Zeile der Funde.
                Fits(Hud.ForayNext(place.Key,season),15,293,"Ausblick");  // ↳ Nächste Jahreszeit.
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Schleife über Places
        Fits("In dieser Jahreszeit nichts mehr",15,293,"Erschöpft");Fits(Hud.ForayCount(9999),15,347,"Zähler");Fits("Zurück am Wanderweg gegen 20:59 Uhr",15,347,"Rückkehr");  // ↳ Weitere Zeilen.
        Fits(Hud.RegionTab(RegionHistory.Finds.Length),15,153,"Reiter Geschichte");  // ↳ Zähler im Reiter.
        foreach(var r in RegionHistory.Finds){  // ↳ Jeder Ort der Geschichte der Region (BP-093.03).
            Fits(r.Name,15,237,"Name",true);Fits(RegionHistory.Hint(r),14,305,"Hinweis");Fits(r.Owner,14,323,"Eigentum");Fits(r.Name,17,323,"Kasten",true);  // ↳ Zeile und Kasten im 347 Punkte breiten Fenster.
            if(Ui.Rows(r.Story,323,14).Count>3)wide.Add($"Text · {r.Name} · mehr als drei Zeilen");  // ↳ Der Kasten zeigt drei Zeilen.
            Fits($"{r.Where} · {r.Brief} · {r.Owner}.",14,702,"Hofchronik");  // ↳ Eine Zeile der Hofchronik.
        }  // ↳ Ende von Schleife über Finds
        if(Ui.Rows(Hud.RegionIntro,323,15).Count>4)wide.Add("Erklärung der Geschichte · mehr als vier Zeilen");  // ↳ Kasten ohne Entdeckung.
        Must(wide.Count==0,"Text passt nicht\n"+string.Join("\n",wide));  // ↳ Alle Befunde auf einmal.

        // „Wanderweg zeigen“ führt die Kamera hin, das Fenster bleibt offen. Danach öffnet der Wegweiser in der Welt das Fenster.
        Hit("Wanderweg zeigen");World.Camera(V,0,true);yield return 0;yield return 0;  // ↳ Kamera über dem Randfeld.
        var trail=V.Trailhead()!.Value;  // ↳ Randfeld des Wanderwegs.
        Must(Panel=="umland"&&World.Target.DistanceTo(WorldView.Grid(trail) with{Y=0})<.6f,"Kamera am Wanderweg");  // ↳ Ziel der Kamera.
        Open("");yield return 0;yield return 0;  // ↳ Ohne Fenster ist das Schild ein Bedienelement.
        Must(Ui.HasAction("Wegweiser Umland"),"Wegweiser in der Welt");  // ↳ Schild über dem Wanderweg.
        Hit("Wegweiser Umland");yield return 0;yield return 0;  // ↳ Klick auf das Schild.
        Must(Panel=="umland","Wegweiser öffnet das Fenster");  // ↳ Dasselbe Fenster.
        Open("");yield return 0;  // ↳ Schließt das Fenster.
        Must(ValleyStore.Encode(V).SequenceEqual(untouched),"Ansehen ändert den Hof nicht");  // ↳ Suchen, Zeigen und Fenster legen nichts an.

        // Start im Fenster: Die Figur geht zum Wanderweg und ist unterwegs nicht zu sehen. Speichern und Laden unterwegs.
        int lots=V.S.Lots.Count;var finds=V.ForayFinds(Outskirts.Forest);  // ↳ Feste Funde dieses Tags.
        Open("umland");yield return 0;yield return 0;  // ↳ Das Fenster.
        Hit("Streifzug Talwald");yield return 0;yield return 0;  // ↳ Startet den Gang.
        Must(Panel==""&&V.Player.Jobs.Count==1&&V.Player.Jobs[0].Tool==Outskirts.Tool&&Note.StartsWith("Streifzug ins Umland",StringComparison.Ordinal),"Start über das Fenster");  // ↳ Auftrag und Meldung.
        for(int i=0;i<5000&&!V.Roaming;i++)V.Advance(.1/Valley.ClockRate);  // ↳ Bis zur Ankunft am Wanderweg.
        Must(V.Roaming&&V.ForayBack is {} back&&back>V.F.Minutes,"Unterwegs im Talwald");yield return 0;yield return 0;  // ↳ Rückkehr liegt in der Zukunft.
        Must(!World.FigureShown(V.Player.Id),"Figur unterwegs ausgeblendet");  // ↳ Die Hofperson ist im Wald.
        Open("umland");yield return 0;yield return 0;  // ↳ Das Fenster unterwegs.
        Must(Ui.Locked("Streifzug Talwald")&&V.PreviewForay(Outskirts.Forest).Problem=="Beende zuerst die laufende Arbeit.","Unterwegs kein zweiter Start");  // ↳ Ein Gang zur Zeit.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Prüft das Fenster unterwegs.
        Open("");LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));Open("");yield return 0;yield return 0;  // ↳ Speichern und Laden mitten im Wald.
        Must(V.Roaming&&!World.FigureShown(V.Player.Id),"Nach dem Laden weiter unterwegs");  // ↳ Gang und Darstellung bleiben.

        // Rückkehr: Funde im Lager mit eigener Frist, Figur wieder sichtbar, derselbe Ort erst morgen wieder.
        Drain();yield return 0;yield return 0;  // ↳ Gang, Heimweg und Einlagern.
        int found=finds.Sum(f=>f.N);  // ↳ Stück aus dem Wald.
        Must(V.S.Lots.Count>lots&&V.S.Lots.Where(l=>Outskirts.IsGood(l.K)).Sum(l=>l.N)==found&&V.S.Lots.Where(l=>Outskirts.IsGood(l.K)).All(l=>l.Until==l.Day+Outskirts.Keep(l.K)-1),  // ↳ Chargen mit Frist der Ware.
            $"Funde im Lager · {found} Stück");  // ↳ Menge der Vorschau.
        Must(World.FigureShown(V.Player.Id)&&V.S.Outskirts is {Trips:1},"Zurück auf dem Hof");  // ↳ Figur und Zähler.
        Open("supply");yield return 0;yield return 0;  // ↳ Das Lager zeigt die Funde mit Zeichen.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Prüft das Lager mit Ware aus dem Umland.
        Open("umland");yield return 0;yield return 0;  // ↳ Das Fenster nach dem Gang.
        Must(Ui.Locked("Streifzug Talwald")&&V.PreviewForay(Outskirts.Forest).Problem.StartsWith("Heute warst du schon im Talwald",StringComparison.Ordinal),"Ein Gang je Ort und Tag");  // ↳ Sperrgrund aus dem Kern.

        // Angel und Talbach: Die Tageskarte geht genau einmal ins Haushaltsbuch, der Fang ins Lager.
        Must(Act(V.BuyRod()),"Angel kaufen");yield return 0;yield return 0;  // ↳ Angel aus dem Teichgeschäft.
        decimal cash=V.F.Money,ticket=V.F.Log.Expense.GetValueOrDefault(Outskirts.Account);var fish=V.ForayFinds(Outskirts.Brook).Sum(f=>f.N);  // ↳ Kasse, Konto und Fang vorher.
        Must(!Ui.Locked("Streifzug Talbach")&&Ui.HasAction("Streifzug Talbach")&&Ui.RoleOf("Streifzug Talbach")==FaceRole.Primary,"Talbach mit Angel offen");  // ↳ Jetzt der erste freie Ort.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Prüft das Fenster mit Angel.
        Hit("Streifzug Talbach");yield return 0;Drain();yield return 0;yield return 0;  // ↳ Angeln mit Tageskarte.
        Must(V.F.Money==cash-Outskirts.Ticket&&V.F.Log.Expense[Outskirts.Account]==ticket+Outskirts.Ticket&&V.S.Lots.Where(l=>l.K is "forelle" or "barsch").Sum(l=>l.N)==fish&&fish<=Outskirts.DailyFish,  // ↳ Tageskarte und Fang.
            $"Talbach · {fish} Fische · {Note}");  // ↳ Meldung im Fehlerfall.
        Open("umland");yield return 0;yield return 0;  // ↳ Beide Orte für heute erledigt.
        Must(Ui.Locked("Streifzug Talwald")&&Ui.Locked("Streifzug Talbach"),"Beide Orte heute besucht");  // ↳ Keine Hauptschaltfläche mehr frei.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Prüft das Fenster am Abend.

        // Geschichte der Region: Der Gang in den Wald fand das Flurkreuz, der Gang an den Bach die Hochwassermarke.
        Must(V.RegionFound().Select(e=>e.Find.Key).SequenceEqual(["flurkreuz","hochwassermarke"]),"Zwei Orte nach zwei Streifzügen");  // ↳ Feste Folge wie im Kern.
        Hit("Umland Geschichte");yield return 0;yield return 0;  // ↳ Reiter mit zwei Orten.
        Must(Ui.HasAction("Geschichte flurkreuz")&&Ui.HasAction("Geschichte hochwassermarke")&&!Ui.HasAction("Geschichte koehlerplatz")&&!Ui.Locked("Heimatkunde in der Hofchronik"),"Entdeckte Orte wählbar");  // ↳ Unentdecktes bleibt Text.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Prüft den Reiter mit zwei Orten.
        Hit("Geschichte flurkreuz");yield return 0;yield return 0;  // ↳ Wählt den ersten Ort.
        Must(Ui.loreKey=="flurkreuz","Ort gewählt");  // ↳ Der Kasten zeigt das Flurkreuz.
        Hit("Heimatkunde in der Hofchronik");yield return 0;yield return 0;  // ↳ Weg in die Hofchronik.
        Must(Panel=="ledger"&&Ui.ChronicleView is {Tab:1} view&&view.Lines==V.ChronicleLines(RegionHistory.Kind).Count&&view.Lines<V.ChronicleLines().Count&&V.ChronicleLines(RegionHistory.Kind).Count(l=>l.Kind==RegionHistory.Kind)==2,"Hofchronik mit Heimatkunde");  // ↳ Gefilterte Liste mit beiden Orten.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Prüft die gefilterte Hofchronik.
        Open("inbox");yield return 0;Choose("notice",7);yield return 0;yield return 0;  // ↳ Hofpost, Filter Hof.
        Must(Ui.HasAction("Zur Geschichte"),"Hofpost mit Weg zur Geschichte");  // ↳ Die Meldung führt zum Reiter.
        Hit("Zur Geschichte");yield return 0;yield return 0;  // ↳ Weg aus der Hofpost.
        Must(Panel=="umland"&&Ui.loreTab&&Ui.loreKey=="","Hofpost öffnet die Geschichte");  // ↳ Der zuletzt entdeckte Ort ist gewählt.
        Open("");Ui.loreTab=false;Open("find");yield return 0;  // ↳ Hofsuche mit dem Reiter Orte als Ausgang.
        global=Ui.Widget<LineEdit>("global");global.GrabFocus();global.Text="Flurkreuz";global.EmitSignal(LineEdit.SignalName.TextChanged,global.Text);yield return 0;  // ↳ Sucht nach einem Ort.
        Hit("Treffer Geschichte der Region");yield return 0;yield return 0;  // ↳ Wählt den Treffer.
        Must(Panel=="umland"&&Ui.loreTab,"Hofsuche führt zur Geschichte");  // ↳ Dasselbe Fenster auf dem zweiten Reiter.
        Hit("Umland Orte");yield return 0;yield return 0;  // ↳ Zurück zu den Orten für die Wildküche.

        // Wildküche: Ohne Küche beginnt über den Verweis die Bauplanung. Der Hinweis über den Verweisen bleibt zweizeilig.
        var hint=Ui.Rows(Hud.OutskirtsHint,347,15).ToArray();  // ↳ Kopie der Zeilen, der Puffer wird beim nächsten Umbruch neu gefüllt.
        Must(Ui.HasAction("Wildküche")&&hint.Length<=2,$"Verweis zur Hofküche und Hinweis in zwei Zeilen · {string.Join(" / ",hint)}");  // ↳ Lager, Abnehmer und Hofküche.
        Hit("Wildküche");yield return 0;yield return 0;  // ↳ Noch keine eigene Küche.
        Must(Tool=="build"&&Plan=="kitchen","Ohne Küche beginnt die Bauplanung");  // ↳ Wie „Küche planen“ im Hofatlas.
        SwitchTool("look");Open("");yield return 0;  // ↳ Verlässt die Planung ohne Bau mit dem Werkzeug Ansehen.
        var site=new Cell(4,1);Must(Act(V.Build("kitchen",site)),"Einkochküche bauen");int stove=V.At(site)!.Id;yield return 0;  // ↳ Dieselbe Stelle wie in der Kernprobe.
        Open("umland");yield return 0;yield return 0;  // ↳ Das Fenster mit Küche.
        Hit("Wildküche");yield return 0;yield return 0;  // ↳ Mit Küche öffnet der Verweis die Seite Umland.
        Must(Panel=="preserves"&&Selected==stove&&Ui.HasAction("Rezept prüfen baerlauchpesto")&&Ui.HasAction("Rezept prüfen heidelbeerkonfituere"),"Frühling öffnet die Seite mit dem Bärlauchpesto");  // ↳ Glas der Jahreszeit.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Prüft die erste Seite der Wildküche mit gewähltem Reiter.
        Hit("Umlandrezepte");yield return 0;yield return 0;  // ↳ Blättert weiter.
        Must(Ui.HasAction("Rezept prüfen trockenpilze")&&Ui.HasAction("Rezept prüfen schlehengelee")&&!Ui.HasAction("Rezept prüfen baerlauchpesto"),"Zweite Seite mit Herbst und Winter");  // ↳ Zwei Gläser je Seite.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Prüft die zweite Seite.
        Hit("Fisch");yield return 0;Must(Ui.HasAction("Rezept prüfen broth")&&!Ui.HasAction("Rezept prüfen trockenpilze"),"Reiter Fisch verlässt die Wildküche");  // ↳ Die übrigen Reiter bleiben bedienbar.
        Hit("Umlandrezepte");yield return 0;yield return 0;  // ↳ Zurück zur ersten Seite der Wildküche.
        Must(Ui.HasAction("Rezept prüfen baerlauchpesto"),"Erste Seite nach dem Wechsel");  // ↳ Beginnt wieder vorn.

        // Ein Rezept ohne Fund führt ins Umland: Heidelbeeren gibt es erst im Sommer.
        Hit("Rezept prüfen heidelbeerkonfituere");yield return 0;yield return 0;  // ↳ Prüfansicht des Sommerglases.
        Must(V.CheckCooking(stove,"heidelbeerkonfituere",1).Free==0&&Ui.HasAction("Zutat prüfen"),"Ohne Heidelbeeren verweist das Rezept auf das Umland");  // ↳ „Im Umland sammeln“.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Prüft die Prüfansicht.
        Hit("Zutat prüfen");yield return 0;yield return 0;  // ↳ Weg zur Zutat.
        Must(Panel=="umland","Zutat aus dem Umland öffnet den Streifzug");  // ↳ Das Fenster mit beiden Orten.

        // Ansatz über das Küchenfenster: Bärlauchpesto aus dem heutigen Fund, Laden mit dem Glas am Herd.
        Hit("Wildküche");yield return 0;yield return 0;  // ↳ Zurück in die Küche.
        int grade=new[]{2,1,0}.First(q=>V.FreeIngredient("baerlauch",q)>=3);int herbs=V.S.Lots.Where(l=>l.K=="baerlauch").Sum(l=>l.N);  // ↳ Güte des heutigen Bärlauchs mit genug Bund.
        Must(Ui.HasAction($"Kochen baerlauchpesto {grade}")&&!Ui.Locked($"Kochen baerlauchpesto {grade}"),$"Pesto in Güte {grade} ansetzbar");  // ↳ Freie Schaltfläche.
        Hit($"Kochen baerlauchpesto {grade}");yield return 0;Drain();yield return 0;yield return 0;  // ↳ Ansatz über das Fenster, Weg und Arbeit am Herd.
        Must(V.Stove(stove)!.Batches.Count==1&&V.Pot(V.Stove(stove)!.Batches[0])!.K=="baerlauchpesto"&&V.S.Lots.Where(l=>l.K=="baerlauch").Sum(l=>l.N)==herbs-3,"Pesto am Herd, drei Bund verbraucht");  // ↳ Zutat einmal gebucht.
        Open("");LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));Open("");yield return 0;  // ↳ Speichern und Laden mit Glas am Herd.
        Must(V.Stove(stove)!.Batches.Count==1&&V.Pot(V.Stove(stove)!.Batches[0])!.K=="baerlauchpesto","Pesto am Herd nach dem Laden");  // ↳ Der Ansatz bleibt.
        Open("preserves");Selected=stove;yield return 0;yield return 0;  // ↳ Küche mit belegtem Platz.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Prüft den Herd mit dem Glas.
        Open("");yield return 0;  // ↳ Schließt das Fenster.
        Must(Ui.FaceIssues.Count==issues,"Bedienregeln\n"+string.Join("\n",Ui.FaceIssues));  // ↳ Keine neuen Befunde der Bedienregeln.
        GD.Print($"OK UMLAND IM SPIEL · Hofsuche, Wegweiser und Wanderweg zeigen führen ins Fenster · Talbach ohne Angel gesperrt · Talwald über das Fenster, Figur unterwegs ausgeblendet, "+  // ↳ Meldet das Ergebnis.
            $"Laden im Wald · {found} Funde mit Frist im Lager, zweiter Gang gesperrt · Talbach {fish} Fische, Tageskarte {Euro.Show(Outskirts.Ticket)} einmal gebucht · "+  // ↳ Streifzug.
            $"Geschichte der Region: Reiter vor und nach zwei Orten, Wahl, Hofchronik mit Heimatkunde, Hofpost und Hofsuche · "+  // ↳ BP-093.03.
            $"Wildküche über das Fenster: Bauplanung ohne Küche, Reiter Umland mit zwei Seiten, Rezept ohne Fund führt ins Umland, Bärlauchpesto angesetzt und mit Glas am Herd geladen · {regions} Bedienflächen ohne Überlagerung · Ansehen ohne Wirkung");  // ↳ Zählt die geprüften Flächen.
    }  // ↳ Ende von OutskirtsChecks
}  // ↳ Ende von Main

public partial class WorldView  // ↳ Ergänzt die Welt um einen Blick für die Probe.
{  // ↳ Beginn von WorldView
    internal bool FigureShown(int id)=>people[id].Visible;  // ↳ Ob die Figur gerade gezeichnet wird.
}  // ↳ Ende von WorldView
