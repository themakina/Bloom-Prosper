using Godot;  // ↳ Importiert Godot
using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Main  // ↳ Ergänzt Main um die Probe der Rassenseiten
{  // ↳ Beginn von Main
    // BP-051.03 · Bedient die Seite „Rassen“ im Hühnerstall und im Offenstall mit echten Klicks: Reiter wählen, eine Rasse
    // in der Vergleichsliste auswählen, Henne, Hahn und Waldziege über den Steckbrief kaufen, Sperrgrund aus dem Kern lesen,
    // Reiter Schafe, Ziegen und Rinder im Offenstall, Auswahl beim nächsten Besuch, Rassen im Spielstand und Bedienregeln auf allen
    // Seiten. Danach Weidetränke, Rotes Höhenvieh, gemeinsames Melken, Kuhmilch, Hofsuche und Modell mit Kuh. Einzeln mit --tal-rassen.
    IEnumerable<int> BreedChecks(){  // ↳ Definiert BreedChecks mit Rückgabetyp IEnumerable<int>
        if(!Testing)throw new InvalidOperationException("Nur im isolierten Testhof.");  // ↳ Lehnt die Probe außerhalb des Testhofs ab
        phase="Tierrassen";  // ↳ Benennt den Abschnitt in Fehlermeldungen
        var known=Ui.FaceIssues.ToHashSet();  // ↳ Nur neue Befunde dieser Probe zählen
        int controls=0;  // ↳ Zählt die geprüften Bedienflächen
        void Audit(){controls+=Ui.AuditPremium();Ui.AuditFaces();}  // ↳ Regeln der Bedienelemente auf der sichtbaren Seite
        var hens=Flock.Hens;var grazers=Pasture.Offers;  // ↳ Alle Zeilen der beiden Vergleichslisten aus dem Kern
        Must(hens.Length==5&&grazers.Length==9,$"Rassen im Katalog · {hens.Length} Hühner, {grazers.Length} Weidetiere");  // ↳ Haushuhn mit vier Rassen, Hausschaf mit drei, Hausziege mit zwei und Hausrind mit einer Rasse
        var kinds=Pasture.Profiles.Select(k=>(Label:Hud.Kinds(k),Rows:grazers.Where(p=>p.Key==k.Key).ToArray())).ToArray();  // ↳ Reiter des Offenstalls mit Beschriftung wie im Fenster und ihren Zeilen
        Must(hens.Length<=Hud.BreedRows&&kinds.All(k=>k.Rows.Length<=Hud.BreedRows),  // ↳ Mehr Zeilen liefen in den Kasten zum Stall, dann braucht die Seite ein Blättern
            $"Vergleichsliste mit höchstens {Hud.BreedRows} Zeilen · {hens.Length} Hühner, "+string.Join(", ",kinds.Select(k=>$"{k.Rows.Length} {k.Label}")));  // ↳ Nennt die Zahlen im Fehlerfall

        // Hühnerstall: frischer Hof, ein Stall, Weizen für die Nacht.
        Open("");LoadWorld(Valley.Create(263));V.F.Money=500;yield return 0;  // ↳ Frischer Testhof mit Startkasse
        Must(Act(V.Build("coop",new(-9,0))),"Stall gebaut");  // ↳ Derselbe Platz wie in der Probe der Stallausstattung
        int coop=V.S.Flocks.Single().Id;  // ↳ Nummer des neuen Stalls
        Must(Act(V.Game.Buy("wheat",10)),"Futter gekauft");  // ↳ Weizen für die ersten Nächte
        Flock Herd()=>V.S.Flocks.Single();  // ↳ Liest die Herde nach jedem Laden neu
        IEnumerable<int> Breeds(){  // ↳ Öffnet den Stall wie im Spiel und wechselt zur Seite „Rassen“
            Open("info");Selected=coop;yield return 0;Hit("Stall öffnen");yield return 0;  // ↳ Über die Gebäudekarte in den Stall
            Must(Panel=="flock"&&!Ui.CoopBreedsShown&&!Ui.CoopGearShown&&Ui.HasAction("Seite Rassen"),"Stall öffnet auf der Seite Hühner");  // ↳ Jeder Besuch beginnt bei den Tieren
            Hit("Seite Rassen");yield return 0;Audit();  // ↳ Zur Seite „Rassen“
            Must(Ui.CoopBreedsShown&&hens.All(h=>Ui.HasAction("Rasse "+h.Name)),"Seite Rassen mit allen Hühnerrassen");  // ↳ Eine wählbare Zeile je Rasse
        }  // ↳ Ende von Breeds
        foreach(var frame in Breeds())yield return frame;  // ↳ Erster Besuch
        Must(Ui.BreedPicked(true)==""&&Ui.TipFor("Henne dieser Rasse kaufen")=="Kauft eine Henne der Rasse Haushuhn."&&Ui.RoleOf("Henne dieser Rasse kaufen")==FaceRole.Primary,  // ↳ Leerer Stall: Kauf ist die Haupthandlung
            "Haushuhn vorgewählt, Henne kaufen führt");  // ↳ Beschreibt die Erwartung
        float deepest=0;  // ↳ Tiefste Unterkante eines Steckbriefs über alle Rassen
        foreach(var h in hens){Hit("Rasse "+h.Name);yield return 0;deepest=Math.Max(deepest,Ui.BreedSheetBottom);}  // ↳ Jeden Steckbrief einmal zeigen
        Must(deepest<=684,$"Steckbriefe der Hühner enden über den Kaufknöpfen · {deepest:0}");  // ↳ Lange Texte aus rasse.json laufen nicht in die Knöpfe
        Hit("Rasse Vorwerkhuhn");yield return 0;Audit();  // ↳ Wählt das Vorwerkhuhn in der Liste
        Must(Ui.BreedPicked(true)=="vorwerk"&&Ui.TipFor("Henne dieser Rasse kaufen")=="Kauft eine Henne der Rasse Vorwerkhuhn.","Vorwerkhuhn gewählt");  // ↳ Steckbrief und Kauf folgen der Auswahl
        decimal cash=V.F.Money;  // ↳ Kasse vor dem Kauf
        Hit("Henne dieser Rasse kaufen");Drain();yield return 0;  // ↳ Die Figur geht zum Stall und kauft
        Must(V.F.Money==cash-32m&&Herd().Birds.Count(b=>b.Breed=="vorwerk"&&!b.Male)==1,$"Vorwerkhenne für 32,00 € · Kasse {V.F.Money}");  // ↳ Preis aus rasse.json
        foreach(var frame in Breeds())yield return frame;  // ↳ Zweiter Besuch
        Must(Ui.BreedPicked(true)=="vorwerk"&&Ui.RoleOf("Henne dieser Rasse kaufen")!=FaceRole.Primary,"Auswahl bleibt, Kauf führt nicht mehr");  // ↳ Die gewählte Rasse bleibt bis zum Spielende eingestellt
        cash=V.F.Money;Hit("Hahn dieser Rasse kaufen");Drain();yield return 0;  // ↳ Hahn derselben Rasse
        Must(V.F.Money==cash-26m&&Herd().Birds.Count(b=>b.Breed=="vorwerk"&&b.Male)==1,$"Vorwerkhahn für 26,00 € · Kasse {V.F.Money}");  // ↳ Preis aus rasse.json
        foreach(var frame in Breeds())yield return frame;  // ↳ Dritter Besuch
        Hit("Rasse Sundheimer");yield return 0;  // ↳ Wählt den Sundheimer
        Must(Ui.Locked("Hahn dieser Rasse kaufen")&&Ui.TipFor("Hahn dieser Rasse kaufen")=="Hier lebt bereits ein Hahn.","Zweiter Hahn mit Grund aus dem Kern gesperrt");  // ↳ Ein Stall hält einen Hahn
        cash=V.F.Money;Hit("Henne dieser Rasse kaufen");Drain();yield return 0;  // ↳ Sundheimer Henne dazu
        Must(V.F.Money==cash-36m&&Herd().Birds.Count(b=>b.Breed=="sundheim")==1&&Herd().Temper==(0,0,4),$"Sundheimer Henne für 36,00 €, Mischung ohne Ruhe und Härte, Nässe 4 · {Herd().Temper}");  // ↳ Wesen des Stalls aus dem Kern
        foreach(var frame in Breeds())yield return frame;Audit();  // ↳ Rassenseite mit gemischtem Stall
        Open("info");Selected=coop;yield return 0;Hit("Stall öffnen");yield return 0;Audit();  // ↳ Seite „Hühner“ nennt die Rasse unter dem Alter
        Must(Ui.HasAction("Seite Rassen")&&Herd().Need==2,$"Seite Hühner mit Rassen · Bedarf {Herd().Need} Portionen");  // ↳ 250 + 250 + 375 g ergeben aufgerundet zwei Portionen
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;  // ↳ Speichert und lädt den Hof
        Must(Herd().Birds.Select(b=>b.Breed).Order().SequenceEqual(new[]{"sundheim","vorwerk","vorwerk"}),"Rassen nach dem Laden");  // ↳ Rassen im Spielstand
        var coopIssues=Ui.FaceIssues.Except(known).Where(i=>i.Contains(" · flock · ")).ToList();  // ↳ Neue Befunde im Hühnerstall
        Must(coopIssues.Count==0,"Bedienregeln im Hühnerstall · "+string.Join(" / ",coopIssues));  // ↳ Gekürzte Beschriftung, Haupthandlungen, Trefferflächen und Kontraste

        // Offenstall: Bau über den Kern, Kauf der Waldziege über die Seite „Rassen“.
        var farm=Valley.Create(263);farm.F.Money=2000;LoadWorld(farm);Open("");yield return 0;  // ↳ Starthof mit Geld für Stall und Tiere
        var trial=ValleyStore.Decode(ValleyStore.Encode(V));Cell? spot=null;  // ↳ Die Kopie probiert die Plätze, der Hof bleibt unberührt
        foreach(var c in new Cell[]{new(-8,6),new(-8,-7),new(6,7),new(7,-7),new(-6,8),new(5,8)})  // ↳ Dieselben Kandidaten wie in PastureTests
            if(trial.Build(Pasture.Kind,c).Ok){spot=c;break;}  // ↳ Der erste Platz, den der Bau annimmt
        Must(spot!=null&&Act(V.Build(Pasture.Kind,spot.Value)),"Offenstall gebaut");  // ↳ Bau auf dem gefundenen Platz
        int stall=V.S.Sites.Single(b=>b.Kind==Pasture.Kind&&b.Owner==0).Id;  // ↳ Nummer des Offenstalls
        Herd Fold()=>V.HerdAt(stall)!;  // ↳ Liest die Tiergruppe nach jedem Laden neu
        IEnumerable<int> Grazers(){  // ↳ Öffnet den Offenstall wie im Spiel und wechselt zur Seite „Rassen“
            Inspect(stall,false);yield return 0;  // ↳ Klick auf den Stall öffnet die Tierhaltung
            Must(Panel=="flock"&&!Ui.FoldBreedsShown&&!Ui.FoldProductsShown&&Ui.HasAction("Seite Rassen"),"Offenstall öffnet auf der Seite Tiere");  // ↳ Jeder Besuch beginnt bei den Tieren
            Audit();Hit("Seite Rassen");yield return 0;Audit();  // ↳ Zur Seite „Rassen“
            var kind=Pasture.Offer(Ui.BreedPicked(false))?.Key??"schaf";  // ↳ Art der Auswahl, ohne Auswahl das Hausschaf
            Must(Ui.FoldBreedsShown&&kinds.All(k=>Ui.HasAction("Rassen "+k.Label))&&grazers.All(p=>Ui.HasAction("Rasse "+p.Name)==(p.Key==kind)),  // ↳ Zeilen nur für die Art der Auswahl
                "Seite Rassen mit Reitern und den Zeilen einer Art");  // ↳ Beschreibt die Erwartung
        }  // ↳ Ende von Grazers
        foreach(var frame in Grazers())yield return frame;  // ↳ Erster Besuch
        Must(Ui.BreedPicked(false)==""&&Ui.TipFor("Tier dieser Rasse kaufen")=="Kauft ein Tier der Rasse Hausschaf."&&Ui.RoleOf("Tier dieser Rasse kaufen")==FaceRole.Primary,  // ↳ Leerer Stall: Kauf ist die Haupthandlung
            "Hausschaf vorgewählt, Kauf führt");  // ↳ Beschreibt die Erwartung
        foreach(var (label,rows) in kinds){  // ↳ Jeder Reiter mit seinen Zeilen
            Hit("Rassen "+label);yield return 0;Audit();  // ↳ Wechselt die Art wie ein Spieler
            Must((Pasture.Offer(Ui.BreedPicked(false))??grazers[0])==rows[0]&&rows.All(p=>Ui.HasAction("Rasse "+p.Name))&&grazers.Except(rows).All(p=>!Ui.HasAction("Rasse "+p.Name)),  // ↳ Hofform gewählt, ohne Auswahl gilt das Hausschaf, nur Zeilen dieser Art
                $"Reiter {label} wählt {rows[0].Name} · Auswahl {Ui.BreedPicked(false)}");  // ↳ Nennt die Auswahl im Fehlerfall
            foreach(var p in rows){Hit("Rasse "+p.Name);yield return 0;deepest=Math.Max(deepest,Ui.BreedSheetBottom);}  // ↳ Jeden Steckbrief einmal zeigen
        }  // ↳ Ende der Reiter
        Must(deepest<=684,$"Steckbriefe enden über den Kaufknöpfen · {deepest:0}");  // ↳ Auch die Weidetiere
        // Unterzeilen der Weidetiere (BP-051.03): Rufname und Preis, nie der Name der Zeile ein zweites Mal. Merinolandschaf und
        // Rhönschaf heißen als Tier wie ihre Rasse, darunter steht der Rufname der Hofform.
        var twice=grazers.Where(p=>Hud.GrazerLine(p).StartsWith(p.Name+" ",StringComparison.Ordinal)).Select(p=>p.Name).ToArray();  // ↳ Zeilen mit doppeltem Namen.
        Must(twice.Length==0&&grazers.Where(p=>p.Female==p.Name).All(p=>Hud.GrazerLine(p).StartsWith(Pasture.Profile(p.Key).Female+"   ·   ",StringComparison.Ordinal)),  // ↳ Hofform statt Rassename.
            "Unterzeile ohne doppelten Rassenamen · "+string.Join(", ",twice));  // ↳ Nennt die Zeilen im Fehlerfall
        Hit("Rassen Ziegen");yield return 0;Hit("Rasse Thüringer Waldziege");yield return 0;Audit();  // ↳ Wählt die Waldziege auf dem Reiter Ziegen
        Must(Ui.BreedPicked(false)=="wald"&&Ui.TipFor("Tier dieser Rasse kaufen")=="Kauft ein Tier der Rasse Thüringer Waldziege.","Waldziege gewählt");  // ↳ Steckbrief und Kauf folgen der Auswahl
        cash=V.F.Money;Hit("Tier dieser Rasse kaufen");Drain();yield return 0;  // ↳ Die Figur geht zum Stall und kauft
        Must(V.F.Money==cash-150m&&Fold().Animals.Count(a=>a.Kind=="ziege"&&a.Breed=="wald")==1,$"Waldziege für 150,00 € · Kasse {V.F.Money}");  // ↳ Preis aus rasse.json
        foreach(var frame in Grazers())yield return frame;  // ↳ Zweiter Besuch mit der Waldziege in der Tierliste
        Must(Ui.BreedPicked(false)=="wald","Auswahl bleibt im Offenstall");  // ↳ Die gewählte Rasse bleibt eingestellt
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;  // ↳ Speichert und lädt den Hof
        Must(Fold().Animals.Single() is {Kind:"ziege",Breed:"wald"} goat&&goat.Title.StartsWith("Waldziege ",StringComparison.Ordinal),"Waldziege nach dem Laden");  // ↳ Rasse und Name im Spielstand
        // Weg aus dem Hofatlas: Die Karte der Rasse öffnet den vorhandenen Offenstall auf der Seite „Rassen“ mit dieser Rasse.
        // Vorher steht die Auswahl auf der Hausziege, damit der Weg die Rasse selbst wählen muss.
        Ui.PickBreed(false,"ziege");Open("shop");yield return 0;Hit("Hofatlas");yield return 0;yield return 0;  // ↳ Hofatlas aus dem Handel wie in der Probe der Ressourcenwege
        Hit("Alle Kataloge");yield return 0;  // ↳ Sucht in allen Katalogen
        var query=Ui.Widget<LineEdit>("atlas.query");query.Text="rasse.wald";query.EmitSignal(LineEdit.SignalName.TextChanged,"rasse.wald");yield return 0;  // ↳ Sucht die Karte über ihre Kennung
        Hit("Eintrag rasse.wald");yield return 0;  // ↳ Öffnet die Karte der Waldziege
        var before=ValleyStore.Encode(V);Hit("Rasse im Stall ansehen");yield return 0;  // ↳ Der Weg aus der Karte
        Must(Panel=="flock"&&Selected==stall&&Ui.FoldBreedsShown&&Ui.BreedPicked(false)=="wald"&&before.SequenceEqual(ValleyStore.Encode(V)),  // ↳ Richtiges Fenster, richtige Seite, nichts gebucht
            $"Hofatlas öffnet die Waldziege im Offenstall · {Panel}, Seite Rassen {Ui.FoldBreedsShown}, Auswahl {Ui.BreedPicked(false)}");  // ↳ Nennt den Zustand im Fehlerfall
        Audit();  // ↳ Regeln der Bedienung auf der so geöffneten Seite

        // Rinder (BP-051.03): Ohne Weidetränke sperrt der Kern den Kauf und nennt den Grund. Die Seite Tiere baut die Weidetränke,
        // danach kauft die Seite Rassen ein Rotes Höhenvieh. Die Kuh belegt zwei Plätze und wird mit der Ziege in einem Gang
        // gemolken, ihre Milch steht auf der Seite Verarbeitung. Hofübersicht, Hofsuche, Modell und Laden laufen mit.
        Hit("Rassen Rinder");yield return 0;Audit();  // ↳ Reiter Rinder auf der offenen Seite Rassen
        string closed=V.PreviewHerding(stall,"pas_buy","rind").Problem;  // ↳ Sperrgrund aus dem Kern
        Must(Ui.BreedPicked(false)=="rind"&&Ui.Locked("Tier dieser Rasse kaufen")&&Ui.TipFor("Tier dieser Rasse kaufen")==closed&&closed.EndsWith("Baue zuerst eine Weidetränke.",StringComparison.Ordinal),  // ↳ Ohne Weidetränke kein Rind
            $"Hausrind ohne Weidetränke gesperrt · {Ui.TipFor("Tier dieser Rasse kaufen")}");  // ↳ Nennt den Grund im Fehlerfall
        Open("");yield return 0;Inspect(stall,false);yield return 0;Audit();  // ↳ Fenster schließen, der neue Besuch beginnt auf der Seite Tiere
        var build=V.PreviewHerding(stall,"pas_trough");  // ↳ Vorschau der Weidetränke aus dem Kern
        Must(Ui.HasAction("Weidetränke bauen")&&!Ui.HasAction("Rind kaufen")&&!Ui.Locked("Weidetränke bauen")&&build is {Ok:true}&&build.Cost==Pasture.ValvePrice,  // ↳ Der dritte Kaufknopf baut zuerst die Weidetränke
            $"Seite Tiere bietet die Weidetränke vor dem Rind · {build.Cost} {build.Problem}");  // ↳ Nennt Preis und Grund im Fehlerfall
        cash=V.F.Money;Hit("Weidetränke bauen");yield return 0;Drain();yield return 0;  // ↳ Die Figur baut die Weidetränke
        Must(Fold().Valve&&V.F.Money==cash-Pasture.ValvePrice&&V.S.Books!.Assets.Count(a=>a.Name=="Weidetränke"&&a.Site==stall)==1&&  // ↳ Bezahlt und als Anlage des Stalls gebucht
            Architecture.FoldStock(Fold())==1+Architecture.FoldValve,$"Weidetränke für 68,00 € · Kasse {V.F.Money}, Modell {Architecture.FoldStock(Fold())}");  // ↳ Das Modell zeigt Ziege und Weidetränke
        Inspect(stall,false);yield return 0;Audit();  // ↳ Fenster mit Weidetränke
        Must(Ui.HasAction("Rind kaufen")&&!Ui.HasAction("Weidetränke bauen")&&!Ui.Locked("Rind kaufen"),"Nach dem Bau kauft der dritte Knopf ein Rind");  // ↳ Der Knopf wechselt seine Aufgabe
        Hit("Seite Rassen");yield return 0;Hit("Rassen Rinder");yield return 0;Hit("Rasse Rotes Höhenvieh");yield return 0;Audit();  // ↳ Wählt das Höhenvieh auf dem Reiter Rinder
        Must(Ui.BreedPicked(false)=="hoehe"&&!Ui.Locked("Tier dieser Rasse kaufen")&&Ui.TipFor("Tier dieser Rasse kaufen")=="Kauft ein Tier der Rasse Rotes Höhenvieh.","Rotes Höhenvieh gewählt");  // ↳ Steckbrief und Kauf folgen der Auswahl
        cash=V.F.Money;Hit("Tier dieser Rasse kaufen");Drain();yield return 0;  // ↳ Die Figur geht zum Stall und kauft
        Must(V.F.Money==cash-720m&&Fold().Animals.Count(a=>a.Kind=="rind"&&a.Breed=="hoehe")==1&&Fold().Room==3&&  // ↳ Preis aus rasse.json, zwei Plätze für die Kuh
            Architecture.FoldStock(Fold())==1+Architecture.FoldCow+Architecture.FoldValve,$"Rotes Höhenvieh für 720,00 € auf zwei Plätzen · Kasse {V.F.Money}, Plätze {Fold().Room}");  // ↳ Das Modell zeigt die Kuh
        Inspect(stall,false);yield return 0;Audit();  // ↳ Tiere mit Kuh und Ziege
        string full=V.PreviewHerding(stall,"pas_buy","rind").Problem;  // ↳ Grund aus dem Kern
        Must(Ui.Locked("Rind kaufen")&&Ui.TipFor("Rind kaufen")==full&&full=="Hausrind braucht 2 Plätze, im Offenstall ist nur noch einer frei.",$"Zweites Rind ohne Platz gesperrt · {full}");  // ↳ Ein Platz bleibt für Schaf oder Ziege
        var cow=Fold().Animals.Single(a=>a.Kind=="rind");var doe=Fold().Animals.Single(a=>a.Kind=="ziege");  // ↳ Kuh und Ziege des Stalls
        cow.Udder=4*Pasture.MilkUnit;doe.Udder=Pasture.MilkUnit;Fold().Trough=Fold().Size;  // ↳ Euter wie nach einigen Stunden, fünf Liter passen in die Hände, volle Weidetränke: ein gültiger Stand
        var milking=V.PreviewHerding(stall,"pas_milk");  // ↳ Vorschau aus dem Kern
        Inspect(stall,false);yield return 0;Audit();  // ↳ Fenster mit vollen Eutern
        Must(V.LoadLimit>=5&&milking is {Ok:true,Units:5}&&Ui.RoleOf("Melken")==FaceRole.Primary,$"Melken führt mit 5 l · {milking.Units} {milking.Problem} · {Ui.RoleOf("Melken")}");  // ↳ Ein Gang für beide Tiere
        Hit("Melken");yield return 0;Drain();yield return 0;  // ↳ Die Figur melkt
        Must(V.S.Lots.Single(l=>l.K==Pasture.CowMilk) is {N:4}&&V.S.Lots.Single(l=>l.K=="milch") is {N:1}&&Fold().Animals.All(a=>a.Udder==0),"Kuh und Ziege in einem Gang gemolken");  // ↳ Kuhmilch und Ziegenmilch getrennt im Lager
        Inspect(stall,false);yield return 0;Hit("Seite Verarbeitung");yield return 0;Audit();  // ↳ Sechs Waren auf der Seite Verarbeitung
        Must(Ui.FoldProductsShown,"Seite Verarbeitung mit Kuhmilch");  // ↳ Die Seite ist offen
        Open("farm");yield return 0;Audit();  // ↳ Zeile des Stalls in der Hofübersicht mit Rind und Ziege
        Open("");yield return 0;Open("find");yield return 0;  // ↳ Hofsuche aus der freien Ansicht
        var find=Ui.Widget<LineEdit>("global");find.GrabFocus();find.Text="Rinder";find.EmitSignal(LineEdit.SignalName.TextChanged,"Rinder");yield return 0;  // ↳ Wie eine Eingabe über die Tastatur
        Must(Ui.HasAction("Treffer Rinder"),"Hofsuche findet die Rinder");Audit();Hit("Treffer Rinder");yield return 0;  // ↳ Der Spieler wählt den Treffer
        Must(Panel=="flock"&&Selected==stall,"Hofsuche führt zum Offenstall mit den Rindern");  // ↳ Dasselbe Fenster wie über die Hofübersicht
        int Faces(int stock){  // ↳ Netz des Offenstalls in einer Belegung, in der Fläche, auf dem Boden und gut zwei Meter hoch
            var model=(MeshInstance3D)Architecture.Model(Pasture.Kind,stock);var box=model.GetAabb();int n=model.Mesh.GetFaces().Length;model.Free();  // ↳ Hülle und Netz lesen, dann den Knoten freigeben
            Must(box.Position.X>=-2.7f&&box.End.X<=2.7f&&box.Position.Z>=-2.15f&&box.End.Z<=2.1f&&Math.Abs(box.Position.Y)<.02f&&box.Size.Y is >2f and <2.4f,$"Modell des Offenstalls mit Variante {stock} · {box}");  // ↳ Wie in der Probe der Weidetiere
            return n;  // ↳ Zahl der Dreiecke
        }  // ↳ Ende von Faces
        int empty=Faces(0),trough=Faces(Architecture.FoldValve),one=Faces(1+Architecture.FoldCow+Architecture.FoldValve),two=Faces(2*Architecture.FoldCow+Architecture.FoldValve);  // ↳ Leer, Weidetränke, Kuh mit Ziege, zwei Kühe
        Must(trough>empty&&one>trough&&two>one,$"Modell mit Weidetränke und Kühen · {empty}, {trough}, {one}, {two} Dreiecke");  // ↳ Jede Belegung hat ihre Teile
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;  // ↳ Speichert und lädt den Hof
        Must(Fold().Valve&&Fold().Animals.Single(a=>a.Kind=="rind") is {Breed:"hoehe"} kept&&kept.Title.StartsWith("Höhenvieh ",StringComparison.Ordinal),"Rotes Höhenvieh und Weidetränke nach dem Laden");  // ↳ Rasse, Name und Weidetränke im Spielstand
        var foldIssues=Ui.FaceIssues.Except(known).Where(i=>i.Contains(" · flock · ")||i.Contains(" · farm · ")||i.Contains(" · find · ")).ToList();  // ↳ Neue Befunde in beiden Ställen, Hofübersicht und Hofsuche
        Must(foldIssues.Count==0,"Bedienregeln auf den Rassenseiten · "+string.Join(" / ",foldIssues));  // ↳ Gekürzte Beschriftung, Haupthandlungen, Trefferflächen und Kontraste

        GD.Print("OK RASSEN IM SPIEL · Seite Rassen im Hühnerstall mit ",hens.Length," Hühnern und im Offenstall mit ",grazers.Length," Weidetieren auf den Reitern ",  // ↳ Gibt das Ergebnis aus
            string.Join(" und ",kinds.Select(k=>$"{k.Label} ({k.Rows.Length})"))," · ",  // ↳ Ergänzt die Reiter mit ihren Zeilen
            "Vorwerkhenne 32,00 €, Vorwerkhahn 26,00 € und Sundheimer Henne 36,00 € über den Steckbrief gekauft, zweiter Hahn mit Grund aus dem Kern gesperrt, ",  // ↳ Ergänzt den Hühnerstall
            "Mischung ohne Ruhe und Härte mit Nässe 4 · Waldziege 150,00 € · Auswahl bleibt beim nächsten Besuch, Rassen nach dem Laden erhalten · ",  // ↳ Ergänzt den Offenstall
            "Hofatlas öffnet die Waldziege auf der Seite Rassen ohne Buchung · Unterzeilen ohne doppelten Rassenamen · ",  // ↳ Ergänzt den Weg aus der Karte
            "Rind ohne Weidetränke mit Grund aus dem Kern gesperrt, Weidetränke 68,00 € über die Seite Tiere, Rotes Höhenvieh 720,00 € auf zwei Plätzen, zweites Rind ohne Platz gesperrt, ",  // ↳ Ergänzt die Rinder
            "Kuh und Ziege in einem Gang gemolken mit 4 l Kuhmilch, Verarbeitung, Hofübersicht, Hofsuche, Modell mit Kuh und Weidetränke, Laden · ",  // ↳ Ergänzt Melken und Wege
            $"Modell {empty}, {trough}, {one} und {two} Dreiecke · ",  // ↳ Ergänzt die Netze
            $"Steckbriefe enden bei {deepest:0} über den Kaufknöpfen · ",  // ↳ Ergänzt die tiefste Unterkante
            controls," Bedienflächen ohne Überlagerung");  // ↳ Ergänzt die geprüften Bedienflächen
        Open("");LoadWorld(Valley.Create(263));yield return 0;  // ↳ Hinterlässt einen frischen Hof ohne offenes Fenster
    }  // ↳ Ende von BreedChecks
}  // ↳ Ende von Main
