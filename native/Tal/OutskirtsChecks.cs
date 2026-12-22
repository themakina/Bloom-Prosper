using Godot;  // ↳ Nutzt das Suchfeld von Godot.
using Bloom;  // ↳ Nutzt Euro und Ergebnisse des Kerns.
namespace Tal;  // ↳ Ordnet die Probe dem Tal zu.

public partial class Main  // ↳ Ergänzt die Clientproben um den Streifzug ins Umland.
{  // ↳ Beginn von Main
    // Streifzug ins Umland (BP-093.01). Geprüft werden die Hofsuche, das Fenster mit beiden Orten, die Sperre am Bach ohne
    // Angel, die Breite aller Texte in allen Jahreszeiten, „Wanderweg zeigen“ und der Wegweiser in der Welt, der Start über
    // das Fenster, die ausgeblendete Figur unterwegs, Speichern und Laden unterwegs, die Funde im Lager mit gezeichneten
    // Zeichen, der zweite Gang am selben Tag, Angel und Tageskarte am Bach und die Regeln für Bedienelemente. Ansehen ändert nichts.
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
        Open("");yield return 0;  // ↳ Schließt das Fenster.
        Must(Ui.FaceIssues.Count==issues,"Bedienregeln\n"+string.Join("\n",Ui.FaceIssues));  // ↳ Keine neuen Befunde der Bedienregeln.
        GD.Print($"OK UMLAND IM SPIEL · Hofsuche, Wegweiser und Wanderweg zeigen führen ins Fenster · Talbach ohne Angel gesperrt · Talwald über das Fenster, Figur unterwegs ausgeblendet, "+  // ↳ Meldet das Ergebnis.
            $"Laden im Wald · {found} Funde mit Frist im Lager, zweiter Gang gesperrt · Talbach {fish} Fische, Tageskarte {Euro.Show(Outskirts.Ticket)} einmal gebucht · {regions} Bedienflächen ohne Überlagerung · Ansehen ohne Wirkung");  // ↳ Zählt die geprüften Flächen.
    }  // ↳ Ende von OutskirtsChecks
}  // ↳ Ende von Main

public partial class WorldView  // ↳ Ergänzt die Welt um einen Blick für die Probe.
{  // ↳ Beginn von WorldView
    internal bool FigureShown(int id)=>people[id].Visible;  // ↳ Ob die Figur gerade gezeichnet wird.
}  // ↳ Ende von WorldView
