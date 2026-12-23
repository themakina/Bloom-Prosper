using Godot;  // ↳ Nutzt das Suchfeld von Godot.
using Bloom;  // ↳ Nutzt Euro und Ergebnisse des Kerns.
namespace Tal;  // ↳ Ordnet die Probe dem Tal zu.

public partial class Main  // ↳ Ergänzt die Clientproben um den Streifzug ins Umland.
{  // ↳ Beginn von Main
    // Streifzug ins Umland (BP-093.01). Geprüft werden die Hofsuche, das Fenster mit den Orten, die Sperre am Bach ohne
    // Angel, die Breite aller Texte in allen Jahreszeiten, „Wanderweg zeigen“ und der Wegweiser in der Welt, der Start über
    // das Fenster, die ausgeblendete Figur unterwegs, Speichern und Laden unterwegs, die Funde im Lager mit gezeichneten
    // Zeichen, der zweite Gang am selben Tag, Angel und Tageskarte am Bach und die Regeln für Bedienelemente. Ansehen ändert nichts.
    // Wildküche (BP-093.02): Verweis vom Umland zur Bauplanung und zur Einkochküche, Reiter „Umland“ mit beiden Seiten,
    // Weg vom Rezept ohne Fund zurück ins Umland, Ansatz des Pestos über das Küchenfenster und Laden mit Glas am Herd.
    // Geschichte der Region (BP-093.03): Reiter „Geschichte“ vor und nach den ersten Orten, Breite aller Texte, Wahl eines
    // Orts, Hofpost mit „Zur Geschichte“, Hofsuche und der Weg in die Hofchronik mit dem Filter Heimatkunde.
    // Talhang (BP-093.04): dritter Ort im Fenster, Gang nach Wald und Bach mit Löwenzahn und der Aussichtsbank, alle
    // drei Orte danach gesperrt, die Wildküche mit fünf Seiten.
    // Fischarten (BP-047.14): Breite der Zeilen des Talbachs für jede Jahreszeit, Tageszeit und jedes Wetter, danach
    // FishChecks mit Morgen und Abend an einem Sommertag, dem Wels im Lager und der Räucherkammer mit neun Arten.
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
        Must(V.PreviewForay(Outskirts.Hill).Ok&&Ui.HasAction("Streifzug Talhang")&&!Ui.Locked("Streifzug Talhang")&&Ui.RoleOf("Streifzug Talhang")!=FaceRole.Primary,"Talhang offen, der Wald bleibt Hauptschaltfläche");  // ↳ Dritter Ort ohne Angel und Karte.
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
        foreach(var place in Outskirts.Places){  // ↳ Alle drei Orte.
            Fits($"Unterwegs {place.There}",24,347,"Zustand unterwegs",true);Fits($"Danach {place.Minutes} Min. {place.There}",15,347,"Dauer unterwegs");  // ↳ Zustand unterwegs.
            Fits(place.Name,18,295,"Name",true);Fits($"{place.Minutes} Min. ab dem Wanderweg   ·   Angel",14,295,"Dauer");Fits(Hud.ForayButton(place),15,327,"Schaltfläche");  // ↳ Kopf und Start in der kompakten Karte.
            for(int season=0;season<4;season++){  // ↳ Jede Jahreszeit.
                var goods=Outskirts.At(place.Key,season).ToArray();  // ↳ Waren der Jahreszeit.
                if(place.Key!=Outskirts.Brook){int most=goods.Sum(g=>g.Most+1);Fits(Hud.ForayRange(new(default!,0,0,most,string.Join(", ",goods.Select(g=>g.Name)),"")),15,295,"Spanne");}  // ↳ Längste Zeile der Funde mit Pilzwetter.
                else foreach(var sky in new[]{"sun","cloud","rain","mist","snow"})for(int now=0;now<3;now++){  // ↳ Am Talbach jede Tageszeit und jedes Wetter (BP-047.14).
                    Fits(Hud.BrookRange(goods.Where(g=>Outskirts.Bites(g,now,sky)).ToArray(),true),15,295,"Fische am Talbach");  // ↳ Kurze Namen zur Ankunft.
                    var later=(now==1?new[]{0,2}:now==0?new[]{2}:[]).Select(t=>(t,goods.Where(g=>Outskirts.Bites(g,t,sky)&&!Outskirts.Bites(g,now,sky)).ToArray())).Where(e=>e.Item2.Length>0).ToArray();  // ↳ Dieselbe Regel wie ForayLater.
                    Fits(Hud.BrookLater(later),14,295,"Später am Talbach");  // ↳ Zum Beispiel „Abends auch Zander, Wels“.
                }  // ↳ Ende von Wetter und Tageszeit.
                Fits(Hud.ForayNext(place.Key,season),14,295,"Ausblick");  // ↳ Nächste Jahreszeit.
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Schleife über Places
        Fits("In dieser Jahreszeit nichts mehr",15,295,"Erschöpft");Fits("Zu dieser Tageszeit beißt nichts",15,295,"Keine Beißzeit");Fits(Hud.ForayCount(9999),15,347,"Zähler");Fits("Zurück am Wanderweg gegen 20:59 Uhr",15,347,"Rückkehr");  // ↳ Weitere Zeilen.
        Fits(Hud.RegionTab(RegionHistory.Finds.Length),15,153,"Reiter Geschichte");  // ↳ Zähler im Reiter.
        foreach(var r in RegionHistory.Finds){  // ↳ Jeder Ort der Geschichte der Region (BP-093.03).
            Fits(r.Name,15,239,"Name",true);Fits(RegionHistory.Hint(r),14,307,"Hinweis");Fits(r.Owner,14,323,"Eigentum");Fits(r.Name,17,323,"Kasten",true);  // ↳ Zeile und Kasten im 347 Punkte breiten Fenster.
            if(Ui.Rows(r.Story,323,14).Count>3)wide.Add($"Text · {r.Name} · mehr als drei Zeilen");  // ↳ Der Kasten zeigt drei Zeilen.
            Fits($"{r.Where} · {r.Brief} · {r.Owner}.",14,702,"Hofchronik");  // ↳ Eine Zeile der Hofchronik.
        }  // ↳ Ende von Schleife über Finds
        if(Ui.Rows(Hud.RegionIntro,323,14).Count>4)wide.Add("Erklärung der Geschichte · mehr als vier Zeilen");  // ↳ Kasten ohne Entdeckung.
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
        Must(V.F.Money==cash-Outskirts.Ticket&&V.F.Log.Expense[Outskirts.Account]==ticket+Outskirts.Ticket&&V.S.Lots.Where(l=>Outskirts.Find(l.K)?.Place==Outskirts.Brook).Sum(l=>l.N)==fish&&fish<=Outskirts.DailyFish,  // ↳ Tageskarte und Fang.
            $"Talbach · {fish} Fische · {Note}");  // ↳ Meldung im Fehlerfall.
        Open("umland");yield return 0;yield return 0;  // ↳ Wald und Bach für heute erledigt.
        Must(Ui.Locked("Streifzug Talwald")&&Ui.Locked("Streifzug Talbach")&&!Ui.Locked("Streifzug Talhang")&&Ui.RoleOf("Streifzug Talhang")==FaceRole.Primary,"Wald und Bach besucht, der Hang ist frei");  // ↳ Der Hang wird Hauptschaltfläche.

        // Talhang (BP-093.04): Löwenzahn im Frühling, danach sind alle drei Orte für heute erledigt.
        int leaves=V.ForayFinds(Outskirts.Hill).Sum(f=>f.N);  // ↳ Feste Funde am Hang.
        Hit("Streifzug Talhang");yield return 0;Drain();yield return 0;yield return 0;  // ↳ Sammeln am Hang.
        Must(leaves>0&&V.S.Lots.Where(l=>l.K=="loewenzahn").Sum(l=>l.N)==leaves&&V.S.Outskirts is {Trips:3},$"Talhang · {leaves} Löwenzahn · {Note}");  // ↳ Fund im Lager, dritter Streifzug.
        Open("umland");yield return 0;yield return 0;  // ↳ Alle drei Orte für heute erledigt.
        Must(Ui.Locked("Streifzug Talwald")&&Ui.Locked("Streifzug Talbach")&&Ui.Locked("Streifzug Talhang"),"Alle drei Orte heute besucht");  // ↳ Keine Hauptschaltfläche mehr frei.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Prüft das Fenster am Abend.

        // Geschichte der Region: Wald, Bach und Hang fanden Flurkreuz, Hochwassermarke und Aussichtsbank.
        Must(V.RegionFound().Select(e=>e.Find.Key).SequenceEqual(["flurkreuz","aussichtsbank","hochwassermarke"]),"Drei Orte nach drei Streifzügen");  // ↳ Feste Folge wie im Kern, in der Reihenfolge des Katalogs.
        Hit("Umland Geschichte");yield return 0;yield return 0;  // ↳ Reiter mit drei Orten.
        Must(Ui.HasAction("Geschichte flurkreuz")&&Ui.HasAction("Geschichte hochwassermarke")&&Ui.HasAction("Geschichte aussichtsbank")&&!Ui.HasAction("Geschichte koehlerplatz")&&!Ui.Locked("Heimatkunde in der Hofchronik"),"Entdeckte Orte wählbar");  // ↳ Unentdecktes bleibt Text.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Prüft den Reiter mit drei Orten.
        Hit("Geschichte flurkreuz");yield return 0;yield return 0;  // ↳ Wählt den ersten Ort.
        Must(Ui.loreKey=="flurkreuz","Ort gewählt");  // ↳ Der Kasten zeigt das Flurkreuz.
        Hit("Heimatkunde in der Hofchronik");yield return 0;yield return 0;  // ↳ Weg in die Hofchronik.
        Must(Panel=="ledger"&&Ui.ChronicleView is {Tab:1} view&&view.Lines==V.ChronicleLines(RegionHistory.Kind).Count&&view.Lines<V.ChronicleLines().Count&&V.ChronicleLines(RegionHistory.Kind).Count(l=>l.Kind==RegionHistory.Kind)==3,"Hofchronik mit Heimatkunde");  // ↳ Gefilterte Liste mit allen drei Orten.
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

        // Wildküche: Ohne Küche beginnt über den Verweis die Bauplanung.
        Must(Ui.HasAction("Wildküche"),"Verweis zur Hofküche");  // ↳ Rechts unten im Fenster.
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
        Hit("Umlandrezepte");yield return 0;yield return 0;  // ↳ Dritte Seite mit den Gläsern vom Talhang.
        Must(Ui.HasAction("Rezept prüfen holunderbluetensirup")&&Ui.HasAction("Rezept prüfen holundergelee"),"Dritte Seite mit Holunder");  // ↳ Sirup und Gelee.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Prüft die dritte Seite.
        Hit("Umlandrezepte");yield return 0;yield return 0;  // ↳ Vierte Seite mit Mark und Honig vom Hang.
        Must(Ui.HasAction("Rezept prüfen hagebuttenmark")&&Ui.HasAction("Rezept prüfen loewenzahnhonig")&&!Ui.HasAction("Rezept prüfen holundergelee"),"Vierte Seite mit Hagebuttenmark und Löwenzahnhonig");  // ↳ Beide Gläser vom Hang.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Prüft die vierte Seite.
        Hit("Umlandrezepte");yield return 0;yield return 0;  // ↳ Fünfte Seite mit den Gläsern vom Talbach.
        Must(Ui.HasAction("Rezept prüfen forellencreme")&&Ui.HasAction("Rezept prüfen saurerbarsch")&&!Ui.HasAction("Rezept prüfen hagebuttenmark"),"Fünfte Seite mit Forellencreme und saurem Barsch");  // ↳ Letzte Seite.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Prüft die fünfte Seite.
        Hit("Fisch");yield return 0;Must(Ui.HasAction("Rezept prüfen broth")&&!Ui.HasAction("Rezept prüfen trockenpilze"),"Reiter Fisch verlässt die Wildküche");  // ↳ Die übrigen Reiter bleiben bedienbar.
        Hit("Umlandrezepte");yield return 0;yield return 0;  // ↳ Zurück zur ersten Seite der Wildküche.
        Must(Ui.HasAction("Rezept prüfen baerlauchpesto"),"Erste Seite nach dem Wechsel");  // ↳ Beginnt wieder vorn.

        // Ein Rezept ohne Fund führt ins Umland: Heidelbeeren gibt es erst im Sommer.
        Hit("Rezept prüfen heidelbeerkonfituere");yield return 0;yield return 0;  // ↳ Prüfansicht des Sommerglases.
        Must(V.CheckCooking(stove,"heidelbeerkonfituere",1).Free==0&&Ui.HasAction("Zutat prüfen"),"Ohne Heidelbeeren verweist das Rezept auf das Umland");  // ↳ „Im Umland sammeln“.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Prüft die Prüfansicht.
        Hit("Zutat prüfen");yield return 0;yield return 0;  // ↳ Weg zur Zutat.
        Must(Panel=="umland","Zutat aus dem Umland öffnet den Streifzug");  // ↳ Das Fenster mit allen drei Orten.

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
            $"Talhang mit {leaves} Löwenzahn, danach alle drei Orte gesperrt · Geschichte der Region: Reiter vor und nach drei Orten, Wahl, Hofchronik mit Heimatkunde, Hofpost und Hofsuche · "+  // ↳ BP-093.03 und BP-093.04.
            $"Wildküche über das Fenster: Bauplanung ohne Küche, Reiter Umland mit fünf Seiten, Rezept ohne Fund führt ins Umland, Bärlauchpesto angesetzt und mit Glas am Herd geladen · {regions} Bedienflächen ohne Überlagerung · Ansehen ohne Wirkung");  // ↳ Zählt die geprüften Flächen.
        foreach(var frame in FishChecks())yield return frame;  // ↳ Fischarten am Talbach mit eigener Meldung (BP-047.14).
    }  // ↳ Ende von OutskirtsChecks

    // Fischarten (BP-047.14). Ein Sommertag, an dem abends der Wels beißt: Morgens nennt die Zeile des Talbachs den
    // Saibling und „Abends auch … Wels“, die Schaltfläche die Beißzeiten. Kurz vor 18 Uhr startet der Abendfang über das
    // Fenster, der Wels kommt ins Lager. Die Räucherkammer zeigt alle neun Arten in einer Liste, sperrt den Hecht mit
    // Beißzeit und Weg ins Umland und räuchert den Wels. Laden behält Fang und Räucherfisch.
    IEnumerable<int> FishChecks(){  // ↳ Aufruf am Ende von OutskirtsChecks.
        phase="Fischarten";int issues=Ui.FaceIssues.Count,views=0;  // ↳ Benennt Fehlermeldungen und merkt die Befunde davor.
        void Audit(){Ui.AuditPremium();Ui.AuditFaces();views++;}  // ↳ Bedienregeln der sichtbaren Ansicht.
        var v=Valley.Create(263);v.F.Money=900;Must(v.BuyRod().Ok,"Angel für die Fischprobe");  // ↳ Neuer Hof mit Angel.
        int house=0;  // ↳ Räucherkammer an der ersten freien Stelle wie in SmokeChecks.
        foreach(var c in from x in Enumerable.Range(-9,19) from z in Enumerable.Range(1,12) orderby Math.Abs(x)+z,x,z select new Cell(x,z))  // ↳ Feste Suchordnung.
            if(v.Build(Smokery.Kind,c).Ok){house=v.At(c)!.Id;break;}  // ↳ Der erste Platz, den der Bau annimmt.
        Must(house>0,"Räucherkammer für die Fischprobe");  // ↳ Ohne Kammer kein zweiter Teil.
        for(int i=0;i<200&&!(v.F.Season==1&&v.ForayFinds(Outskirts.Brook,2).Any(f=>f.Good.Key=="wels")&&v.ForayKinds(Outskirts.Brook,1).Any(g=>g.Key=="saibling"));i++)  // ↳ Bis zum ersten Sommertag mit Wels am Abend.
            Must(v.Finish().Ok,"Tagesabschluss bis zum Sommerabend");  // ↳ Echte Tageswechsel.
        Must(v.F.Season==1,"Sommertag mit Wels gefunden");LoadWorld(v);Open("");yield return 0;  // ↳ Der Hof im Spiel am Morgen.
        var brook=Outskirts.Place(Outskirts.Brook)!;  // ↳ Der Talbach am Auensee.

        // Morgens: Saibling bei der Ankunft, der Wels erst abends, die Beißzeiten im Hinweis der Schaltfläche.
        Open("umland");yield return 0;yield return 0;Audit();  // ↳ Das Fenster am Morgen.
        var (now,morning)=Ui.BrookLines;  // ↳ Die gezeichneten Zeilen: Fische jetzt und Ausblick unter der Dauer.
        Must(V.ForayTime(Outskirts.Brook)==1&&V.ForayKinds(Outskirts.Brook).Any(g=>g.Key=="saibling")&&now.Split(", ").Contains("Saibling")&&  // ↳ Der Saibling steht im Fenster.
            morning.StartsWith("Abends auch",StringComparison.Ordinal)&&morning.Contains("Wels",StringComparison.Ordinal),$"Talbach am Morgen · {now} · {morning}");  // ↳ Ausblick auf den Abend, nennt die Zeilen im Fehlerfall.
        Must(Ui.TipFor("Streifzug Talbach")==Hud.BrookAdvice(brook,1)&&Ui.TipFor("Streifzug Talbach").EndsWith("Wels selten, an trockenen Abenden ab 18 Uhr.",StringComparison.Ordinal),"Beißzeiten im Hinweis · "+Ui.TipFor("Streifzug Talbach"));  // ↳ Hinweis der Schaltfläche.

        // Abends: kurz vor 18 Uhr losgehen, der Abendfang bringt den Wels.
        Open("");V.F.Minutes=17*60+55;yield return 0;  // ↳ Kurz vor 18 Uhr, die Ankunft am Wasser liegt danach.
        Open("umland");yield return 0;yield return 0;Audit();  // ↳ Das Fenster am Abend.
        var expected=V.ForayFinds(Outskirts.Brook);  // ↳ Feste Funde des Abendfangs.
        Must(V.ForayTime(Outskirts.Brook)==2&&expected.Any(f=>f.Good.Key=="wels")&&V.ForayLater(Outskirts.Brook).Count==0&&!Ui.Locked("Streifzug Talbach")&&  // ↳ Danach beißt nichts Neues mehr.
            Ui.BrookLines.Kinds.Split(", ").Contains("Wels")&&Ui.BrookLines.Outlook.StartsWith("Im Herbst",StringComparison.Ordinal),  // ↳ Das Fenster nennt den Wels und blickt auf den Herbst.
            $"Abend am Talbach · {Ui.BrookLines.Kinds} · {Ui.BrookLines.Outlook} · "+string.Join(", ",expected.Select(f=>f.Good.Name)));  // ↳ Nennt Zeilen und Fang im Fehlerfall.
        Hit("Streifzug Talbach");yield return 0;yield return 0;  // ↳ Start über das Fenster.
        Must(V.Player.Jobs.Count==1&&V.Player.Jobs[0].Q==2&&Note.Contains("Abendfang",StringComparison.Ordinal),"Abendfang gestartet · "+Note);  // ↳ Tageszeit im Auftrag und in der Meldung.
        Drain();yield return 0;yield return 0;  // ↳ Gang, Heimweg und Einlagern.
        Must(expected.All(f=>V.S.Lots.Where(l=>l.K==f.Good.Key).Sum(l=>l.N)==f.N),"Abendfang im Lager · "+string.Join(", ",expected.Select(f=>$"{f.N} {f.Good.Name}")));  // ↳ Genau die Vorschau.
        Open("supply");yield return 0;yield return 0;Audit();  // ↳ Das Lager mit dem Wels.

        // Räucherkammer: neun Arten untereinander, der Hecht ohne Fang gesperrt, der Wels geräuchert.
        Open("fishery");Selected=house;yield return 0;yield return 0;Audit();  // ↳ Das Fenster der Kammer.
        Must(Panel=="fishery"&&Smokery.Goods.All(g=>Ui.HasAction("Fisch "+g.Fish)),"Neun Fischarten in der Räucherkammer");  // ↳ Jede Art wählbar.
        Hit("Fisch hecht");yield return 0;yield return 0;Audit();  // ↳ Hecht ohne Fang.
        Must(Ui.Locked("Fische räuchern")&&Ui.HasAction("Ins Umland"),"Hecht ohne Fang gesperrt mit Weg ins Umland");  // ↳ Sperre und Weg.
        Hit("Fisch wels");yield return 0;yield return 0;Audit();  // ↳ Wels mit Fang.
        int wels=V.S.Lots.Where(l=>l.K=="wels").Sum(l=>l.N);decimal cash=V.F.Money;  // ↳ Fang und Kasse davor.
        Must(!Ui.Locked("Fische räuchern"),"Wels räucherbar · "+Ui.TipFor("Fische räuchern"));Hit("Fische räuchern");yield return 0;Drain();yield return 0;  // ↳ Gang vormerken und räuchern.
        Must(V.S.Lots.Where(l=>l.K=="raeucherwels").Sum(l=>l.N)==wels&&V.S.Lots.All(l=>l.K!="wels")&&V.F.Money==cash-Smokery.Chips*wels,"Räucherwels");  // ↳ Späne genau einmal.
        var saved=ValleyStore.Encode(V);LoadWorld(ValleyStore.Decode(saved));Open("");yield return 0;  // ↳ Speichern und Laden.
        Must(ValleyStore.Encode(V).SequenceEqual(saved)&&V.S.Lots.Any(l=>l.K=="raeucherwels"),"Räucherwels nach dem Laden");  // ↳ Der Stand bleibt.
        Must(Ui.FaceIssues.Count==issues,"Bedienregeln\n"+string.Join("\n",Ui.FaceIssues.Skip(issues)));  // ↳ Keine neuen Befunde.
        GD.Print($"OK FISCHARTEN IM SPIEL · Sommertag {V.F.Day}: morgens Saibling am Talbach und „{morning}“, Beißzeiten im Hinweis · Abendfang kurz vor 18 Uhr über das Fenster mit "+  // ↳ Morgen und Abend.
            $"{string.Join(", ",expected.Select(f=>$"{f.N} {f.Good.Name}"))} · Räucherkammer mit {Smokery.Goods.Length} Arten, Hecht ohne Fang gesperrt mit Weg ins Umland, {wels} Räucherwels · Laden gleich · {views} Ansichten ohne Befund");  // ↳ Räucherkammer und Laden.
    }  // ↳ Ende von FishChecks
}  // ↳ Ende von Main

public partial class WorldView  // ↳ Ergänzt die Welt um einen Blick für die Probe.
{  // ↳ Beginn von WorldView
    internal bool FigureShown(int id)=>people[id].Visible;  // ↳ Ob die Figur gerade gezeichnet wird.
}  // ↳ Ende von WorldView
