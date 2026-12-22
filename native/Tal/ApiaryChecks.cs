using Godot;  // ↳ Importiert Godot
using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Spielprobe der Imkerei (BP-052.01). Sie baut den Bienenstand über die Hofübersicht, setzt im Fenster ein Volk ein,
// sieht es über das Weltmenü durch, erntet im Fenster, zieht aus den Wachsplatten Kerzen, findet den Stand über die
// Hofsuche, speichert und lädt und gibt das Volk mit Rückfrage ab. Modell, Auslage und die Regeln der Bedienelemente laufen auf jeder besuchten Ansicht mit.
public partial class Main  // ↳ Ergänzt die Spielprobe um die Imkerei.
{  // ↳ Beginn von Main
    IEnumerable<int> ApiaryChecks(){  // ↳ Einzeln mit --tal-imkerei und im vollständigen Ablauf.
        phase="Imkerei";  // ↳ Benennt den Abschnitt in Fehlermeldungen.
        var primary=Store;int slot=Slot;Store=new(System.IO.Path.Combine(QaDir,"imkerei"));  // ↳ Eigene Speicherplätze für die Probe.
        var issues=Ui.FaceIssues.ToHashSet();  // ↳ Nur neue Befunde dieser Probe zählen.
        int views=0;  // ↳ Zählt die geprüften Ansichten für den Beleg.
        void Audit(){Ui.AuditPremium();Ui.AuditFaces();views++;}  // ↳ Regeln der Bedienelemente auf der sichtbaren Ansicht.

        // Modell: Bock, Beute und Deckel stehen in einem Feld, den Boden berühren nur die vier Beine.
        var model=(MeshInstance3D)Architecture.Model("hive");  // ↳ Dasselbe Modell wie in der Welt.
        var bounds=model.GetAabb();var foot=Architecture.Footing(model);model.Free();  // ↳ Hülle und Aufstandspunkte vor dem Freigeben lesen.
        Must(bounds.Position.X>=-.5f&&bounds.End.X<=.5f&&bounds.Position.Z>=-.5f&&bounds.End.Z<=.5f&&Math.Abs(bounds.Position.Y)<.01f&&  // ↳ Innerhalb des gebuchten Felds und auf dem Boden.
            bounds.Size.Y is >.9f and <1.1f&&foot is {Length:>0}&&foot.All(p=>Math.Abs(p.X)<.3f&&Math.Abs(p.Y)<.3f),"Modell des Bienenstands · "+bounds);  // ↳ Etwa einen Meter hoch, die Füße unter der Beute.
        foreach(string good in new[]{"honig","wachs","kerze"}){  // ↳ Alle drei Waren der Imkerei auf dem Hofstand.
            var booth=Architecture.Model("stand",6,good);  // ↳ Ein Hofstand mit sechs Stück in der Auslage.
            var shelf=booth.GetNodeOrNull<MultiMeshInstance3D>("Auslage")?.Multimesh;  // ↳ Die Auslage aus Display.
            var piece=shelf?.Mesh.GetAabb().Size??Vector3.Zero;booth.Free();  // ↳ Größe einer Ware, dann den Stand freigeben.
            Must(shelf is {InstanceCount:6}&&piece.X is >.08f and <.2f&&piece.Z is >.05f and <.2f&&  // ↳ Jede Ware in Tischgröße.
                (good switch{"honig"=>piece.Y is >.15f and <.25f,"kerze"=>piece.Y is >.18f and <.26f,_=>piece.Y<.06f}),  // ↳ Hohes Glas, schlanke Kerzen auf der Leiste, flache Platte.
                "Auslage "+good+" · "+piece);  // ↳ Nennt die gemessene Größe im Fehlerfall.
        }  // ↳ Ende der Auslage.

        // Bau über die Hofübersicht. Der Platz ist der erste, den der Baubefehl auf einer Kopie annimmt.
        var farm=Valley.Create(263);farm.F.Money=600;  // ↳ Derselbe Starthof wie in der Kernprobe, mit Geld für Stand, Volk und Gläser.
        LoadWorld(farm);Open("");yield return 0;  // ↳ Der Hof im Spiel.
        var trial=ValleyStore.Decode(ValleyStore.Encode(V));Cell? spot=null;  // ↳ Die Kopie probiert die Plätze, der Hof bleibt unberührt.
        foreach(var c in from x in Enumerable.Range(-9,19) from z in Enumerable.Range(1,12) orderby Math.Abs(x)+z,x,z select new Cell(x,z))  // ↳ Dieselbe Suchordnung wie in ApiaryTests.
            if(trial.Build("hive",c).Ok){spot=c;break;}  // ↳ Der erste Platz, den der Bau annimmt.
        Must(spot!=null,"Platz für den Bienenstand");var at=spot!.Value;  // ↳ Ohne Platz keine Probe.
        World.Focus(WorldView.Grid(at),22);World.Pitch=1.03f;World.Yaw=0;yield return 0;  // ↳ Dieselbe Draufsicht wie beim Stall in der Hofprobe.
        decimal money=V.F.Money;  // ↳ Kasse vor dem Bau.
        Open("farm");yield return 0;Audit();  // ↳ Hofübersicht mit vier Bauknöpfen.
        Must(Ui.HasAction("Bienenstand planen")&&!Ui.FaceIssues.Except(issues).Any(i=>i.Contains("Bienenstand")),"Bauknopf in der Hofübersicht");  // ↳ Der Knopf passt ungekürzt in die Zeile.
        Hit("Bienenstand planen");yield return 0;  // ↳ Der Spieler wählt den Bienenstand.
        Must(Plan=="hive","Planung des Bienenstands");  // ↳ Der Bauplan ist gewählt.
        Plot(at.X,at.Z);yield return 0;Hit("Platzieren");yield return 0;  // ↳ Ein Feld wählen und bauen.
        var stand=V.S.Sites.Single(b=>b.Kind=="hive"&&b.Owner==0);  // ↳ Der neue Stand.
        Must(Panel=="flock"&&Target==stand&&V.F.Money==money-Spec.All["hive"].Price&&V.Colony(stand.Id) is {Empty:true},  // ↳ Bau bezahlt, Beute leer.
            "Bau öffnet das Fenster der Imkerei");  // ↳ Nennt den Schritt im Fehlerfall.
        Audit();  // ↳ Fenster mit leerer Beute.
        Must(Ui.HasAction("Volk einsetzen")&&Ui.Locked("Volk durchsehen")&&Ui.Locked("Honig ernten")&&Ui.Locked("Winterfutter geben")&&Ui.Locked("Volk abgeben")&&  // ↳ Nur der Kauf ist frei.
            Ui.TipFor("Volk abgeben")==V.PreviewBees(stand.Id,"bee_give").Problem,"Leere Beute · "+Ui.TipFor("Volk abgeben"));  // ↳ Die Sperre nennt den Grund aus dem Kern.

        // Volk einsetzen: bezahlt wird erst am Stand.
        Hit("Volk einsetzen");yield return 0;  // ↳ Der Kauf wird vorgemerkt.
        Must(Panel==""&&V.F.Money==money-Spec.All["hive"].Price&&V.Player.Jobs.Any(j=>j.Tool=="bee_buy"),"Kauf vorgemerkt");  // ↳ Noch nichts bezahlt, die Figur geht los.
        Drain();yield return 0;  // ↳ Die Figur setzt das Volk ein.
        var colony=V.Colony(stand.Id)!;  // ↳ Das neue Volk.
        Must(!colony.Empty&&colony.Bees==Apiary.StartBees&&colony.Stores==Apiary.StartStores&&V.F.Money==money-Spec.All["hive"].Price-Apiary.ColonyPrice,"Volk eingesetzt");  // ↳ Ableger mit Futter, Kasse belastet.

        // Ein Sommervolk mit vollem Honigraum, wie es die Kernprobe nach einer Jahreszeit erreicht.
        colony.Bees=30000;colony.Stores=8000;colony.Honey=6000;V.S.Apiary!.Wax=2*Apiary.PlateGrams;  // ↳ Gültiger Stand mit Wachsrest früherer Ernten für zwei Platten, der Speichern und Laden besteht.
        Inspect(stand.Id,false);yield return 0;Audit();  // ↳ Ein Klick auf den Stand öffnet das Fenster.
        var harvest=V.PreviewBees(stand.Id,"bee_harvest");  // ↳ Vorschau der Ernte vor der Durchsicht.
        Must(Panel=="flock"&&Target==stand&&harvest is {Ok:true,Grade:<2}&&Ui.HasAction("Volk durchsehen")&&Ui.HasAction("Honig ernten")&&  // ↳ Beide Arbeiten sind frei.
            Ui.DeedReady("Volk durchsehen")==true,"Volles Volk im Fenster");  // ↳ Die Durchsicht ist der nächste Schritt.
        Hit("Hilfe Imkerei");yield return 0;  // ↳ Der flache Verweis im Fensterkopf.
        Must(Ui.Explaining&&Ui.GuideTopic=="hive","Hilfe zur Imkerei");Ui.AuditSheet();  // ↳ Die Anleitung der Imkerei.
        KeyPress(Key.Escape);yield return 0;  // ↳ Zurück ins Spiel.
        Inspect(stand.Id,false);yield return 0;KeyPress(Key.F1);yield return 0;  // ↳ F1 im offenen Fenster des Bienenstands.
        Must(Ui.Explaining&&Ui.GuideTopic=="hive","F1 am Bienenstand");KeyPress(Key.Escape);yield return 0;  // ↳ Auch die Taste führt zur Imkerei und nicht zum Hühnerstall.

        // Durchsicht über das Weltmenü: dieselben Zeilen wie der Katalog des Kerns.
        Open("");yield return 0;  // ↳ Freie Ansicht.
        var size=GetViewport().GetVisibleRect().Size;  // ↳ Die Karte erscheint in der Mitte des Fensters.
        var entries=V.ActionsAt(stand.Id,Crop,Density);var before=ValleyStore.Encode(V);  // ↳ Zeilen und Stand vor dem Klick.
        Context(stand,size*.5f);yield return 0;  // ↳ Rechtsklick auf den Stand.
        Ui.AuditWorldMenu(entries,"Bienenstand");views++;  // ↳ Jede Zeile wie im Katalog, ohne Überlagerung.
        Must(entries.Single(e=>e.Primary).Key=="bee_check"&&before.SequenceEqual(ValleyStore.Encode(V)),"Durchsicht zuerst, Vorschau ohne Wirkung");  // ↳ Vor der Ernte steht die Durchsicht vorn.
        Hit("Objekthilfe");yield return 0;  // ↳ Hilfe zum Objekt.
        Must(Ui.Explaining&&Ui.GuideTopic=="hive","Objekthilfe am Bienenstand");Ui.AuditSheet();  // ↳ Dasselbe Thema wie im Fenster.
        KeyPress(Key.Escape);yield return 0;  // ↳ Zurück zur Karte.
        Context(stand,size*.5f);yield return 0;  // ↳ Die Karte erneut öffnen.
        Mouse(Ui.MenuPoint("Volk durchsehen"));yield return 0;  // ↳ Klick auf die Zeile.
        Drain();yield return 0;  // ↳ Die Figur sieht das Volk durch.
        harvest=V.PreviewBees(stand.Id,"bee_harvest");  // ↳ Die Ernte nach der Durchsicht.
        Must(colony.Checked==V.F.Day&&harvest is {Ok:true,Grade:2},"Durchsicht über das Weltmenü");  // ↳ Beste Güte für drei Tage.

        // Ernte im Fenster, der Weg führt über den Verweis der Karte.
        Context(stand,size*.5f);yield return 0;  // ↳ Rechtsklick auf den Stand.
        Hit("Bienen versorgen");yield return 0;  // ↳ Verweis ins Fenster.
        Must(Panel=="flock"&&Target==stand&&Ui.DeedReady("Honig ernten")==true,"Verweis ins Fenster der Imkerei");Audit();  // ↳ Die Ernte ist jetzt der nächste Schritt.
        decimal cash=V.F.Money;  // ↳ Kasse vor der Ernte.
        Hit("Honig ernten");yield return 0;Drain();yield return 0;  // ↳ Die Figur erntet und bringt die Gläser ins Lager.
        var apiary=V.S.Apiary!;var lot=V.S.Lots.Single(l=>l.K=="honig");  // ↳ Zähler und die neue Charge.
        Must(lot.N==harvest.Units&&lot.Q==2&&lot.Source==stand.Id&&apiary.Jars==harvest.Units&&apiary.Plates==harvest.Plates&&V.F.Money==cash-harvest.Cost,  // ↳ Gläser wie angekündigt, Kosten genau einmal.
            $"Ernte · {lot.N} von {harvest.Units} Gläsern, {V.F.Money} statt {cash-harvest.Cost}");  // ↳ Nennt die Abweichung im Fehlerfall.
        // Die Zeile der Ernte nennt ein Glas und eine Wachsplatte in der Einzahl (BP-105.06).
        Must(Hud.HarvestText(harvest with{Units=1,Plates=1}).StartsWith("1 Glas   ·   1 Wachsplatte   ·   Güte ",StringComparison.Ordinal)&&  // ↳ Einzahl.
            Hud.HarvestText(harvest with{Units=8,Plates=2}).StartsWith("8 Gläser   ·   2 Wachsplatten   ·   ",StringComparison.Ordinal),"Einzahl und Mehrzahl in der Honigernte");  // ↳ Mehrzahl bleibt.
        // Hofchronik (BP-094.16): Die erste Ernte trägt „Erster Honig“ ein. Die Karte der Hofpost führt auf die zweite Seite
        // der Wertungen zur Imkerei, die dritte Seite zeigt Schäferei, Ziegenhaltung und Streifzüge.
        ObserveHof();  // ↳ Hofpost wie nach einem Zeitschritt im Spiel, die Probe treibt die Zeit selbst voran.
        var award=News.FirstOrDefault(n=>n.Kind==BulletinKind.Honour&&n.Text.StartsWith("Auszeichnung · Erster Honig · ",StringComparison.Ordinal));  // ↳ Meldung der ersten Stufe.
        Must(award!=null&&V.Annals.Honours.Any(h=>h.Id=="honig_1"&&h.Proof==harvest.Units),"Erster Honig in der Hofpost");  // ↳ Die Gläser der Ernte sind der Beleg.
        Ui.OpenChronicle(award!);yield return 0;  // ↳ Die Karte öffnet die Hofchronik.
        Must(Panel=="ledger"&&Ui.ChronicleView is {Tab:0,Track:"honig"}&&Ui.ShowView.Page==1&&Ui.HasAction("Wertung honig")&&Ui.HasAction("Wertungen weiter"),  // ↳ Zweite Seite mit der gewählten Wertung.
            "Hofpost führt zur Wertung Imkerei");Audit();  // ↳ Regeln der Bedienung auf der Seite.
        Hit("Wertungen weiter");yield return 0;  // ↳ Dritte Seite der Wertungen.
        Must(Ui.ShowView.Page==2&&Ui.HasAction("Wertung wolle")&&Ui.HasAction("Wertung milch")&&Ui.HasAction("Wertung streifzug")&&!Ui.HasAction("Wertung honig"),"Dritte Seite der Wertungen");  // ↳ Drei Wertungen.
        Hit("Wertung streifzug");yield return 0;Audit();  // ↳ Eine Wertung ohne Stufe.
        Must(Ui.ChronicleView.Track=="streifzug"&&V.HonourTracks().Single(t=>t.Track.Key=="streifzug").Earned==0,"Streifzüge noch offen");  // ↳ Die Auswahl folgt dem Klick.
        GD.Print($"OK WERTUNGEN DER TIERE IM SPIEL · Erster Honig mit {harvest.Units} Gläsern als Beleg · Karte der Hofpost öffnet die Imkerei auf der zweiten Seite der Wertungen · dritte Seite mit Schäferei, Ziegenhaltung und Streifzügen ohne Befund der Bedienregeln");  // ↳ Nachweis im Clientlauf.

        // Kerzen im Fenster: Die Platten der Ernte gehen in den Ziehrahmen, die Kerzen auf dem Heimweg ins Lager.
        Inspect(stand.Id,false);yield return 0;Audit();  // ↳ Fenster mit der Zeile „Kerzen ziehen“.
        var candle=V.PreviewBees(stand.Id,"bee_candle");decimal purse=V.F.Money;  // ↳ Vorschau des Gangs und Kasse davor.
        Must(harvest.Plates==2&&candle is {Ok:true,Units:5,Plates:2}&&Ui.HasAction("Kerzen ziehen"),"Kerzen im Fenster · "+candle.Problem);  // ↳ Zwei Platten reichen für fünf Kerzen ohne Rest.
        Hit("Kerzen ziehen");yield return 0;Drain();yield return 0;  // ↳ Die Figur zieht die Kerzen und bringt sie ins Lager.
        Must(apiary.Candles==candle.Units&&apiary.Drip==0&&V.F.Amount("kerze")==candle.Units&&V.F.Amount("wachs")==0&&V.F.Money==purse-candle.Cost,  // ↳ Kerzen wie angekündigt, Dochte genau einmal bezahlt.
            $"Kerzen · {apiary.Candles} von {candle.Units}, {V.F.Money} statt {purse-candle.Cost}");  // ↳ Nennt die Abweichung im Fehlerfall.

        // Hofübersicht und Hofsuche führen zum selben Fenster.
        Open("farm");yield return 0;Audit();  // ↳ Die Zeile des Stands.
        Must(Ui.HasAction("Ansehen "+stand.Id)&&Ui.HasAction("Betreten "+stand.Id),"Zeile in der Hofübersicht");  // ↳ Beide Wege der Zeile.
        Hit("Ansehen "+stand.Id);yield return 0;  // ↳ Die Kamera fährt zum Stand.
        Must(Panel=="","Ansehen schließt die Übersicht");  // ↳ Der Blick geht in die Welt.
        Open("farm");yield return 0;Hit("Betreten "+stand.Id);yield return 0;  // ↳ Öffnen über die Zeile.
        Must(Panel=="flock"&&Target==stand,"Öffnen aus der Hofübersicht");  // ↳ Dasselbe Fenster.
        Open("");yield return 0;Open("find");yield return 0;  // ↳ Hofsuche aus der freien Ansicht.
        var find=Ui.Widget<LineEdit>("global");  // ↳ Das Suchfeld der Hofsuche.
        find.GrabFocus();find.Text="Honig";find.EmitSignal(LineEdit.SignalName.TextChanged,"Honig");yield return 0;  // ↳ Wie eine Eingabe über die Tastatur.
        Must(Ui.HasAction("Treffer Imkerei"),"Hofsuche findet die Imkerei unter Honig");Audit();  // ↳ Der Treffer steht in der Liste.
        find.Text="Kerzen";find.EmitSignal(LineEdit.SignalName.TextChanged,"Kerzen");yield return 0;  // ↳ Auch die Suche nach Kerzen.
        Must(Ui.HasAction("Treffer Imkerei"),"Hofsuche findet die Imkerei unter Kerzen");  // ↳ Derselbe Treffer.
        Hit("Treffer Imkerei");yield return 0;  // ↳ Der Spieler wählt den Treffer.
        Must(Panel=="flock"&&Target==stand,"Hofsuche führt zum Bienenstand");  // ↳ Dasselbe Fenster wie über die Hofübersicht.

        // Speichern und Laden behalten Volk, Ernte und Zähler.
        Open("");yield return 0;var saved=ValleyStore.Encode(V);  // ↳ Stand vor dem Speichern.
        Slot=3;Must(Save(false),"Speichern mit Bienenvolk");var old=V;Load(3);yield return 0;  // ↳ Speichern und erneut laden.
        Must(V!=old&&ValleyStore.Encode(V).SequenceEqual(saved)&&V.Colony(stand.Id) is {Empty:false,Checked:>0}&&V.S.Apiary?.Jars==harvest.Units&&V.S.Apiary.Candles==candle.Units,"Imkerei nach dem Laden");  // ↳ Der geladene Hof gleicht dem gespeicherten.
        stand=V.By(stand.Id)!;  // ↳ Der Stand des geladenen Hofs.

        // Knappes Futter vor der Nacht (BP-052.01, BP-136.10): An einem Regentag reicht der fast leere Stock nicht. „Heute am Hof“
        // führt zum Bienenstand, dort führt „Füttern“, das Ruhefenster warnt und öffnet den Stand, nach der Gabe ist alles ruhig.
        var spare=ValleyStore.Encode(V);var hive=V.Colony(stand.Id)!;  // ↳ Stand vor der Probe, danach geht es damit weiter.
        hive.Bees=12000;hive.Stores=100;hive.Honey=0;V.F.Weather="rain";V.F.Money=Math.Max(V.F.Money,50);  // ↳ 100 g für 216 g Zehrung, kein Flug.
        V.F.Stats["revenue"]=Math.Max(V.F.Stats.GetValueOrDefault("revenue"),90);V.F.Stats["sold"]=Math.Max(V.F.Stats.GetValueOrDefault("sold"),Valley.SeasonedSales);  // ↳ Ein laufender Hof.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;stand=V.By(stand.Id)!;  // ↳ Über das Speicherformat, die Tracht wird neu gezählt.
        var hungry=V.NextStep();  // ↳ Was „Heute am Hof“ nennt.
        Must(V.HivesShort==1&&hungry is {Tool:"hive",Title:"Den Bienen fehlt Futter für die Nacht"}&&hungry.Site==stand.Id&&  // ↳ Der Bienenstand vor allem anderen.
            Hud.HiveWarning(1).StartsWith("Am Bienenstand reicht das Futter nicht für die Nacht.",StringComparison.Ordinal)&&Hud.HiveWarning(2).StartsWith("An 2 Bienenständen",StringComparison.Ordinal),  // ↳ Einzahl und Mehrzahl im Ruhefenster.
            "Knappes Futter in der Auskunft · "+hungry.Title);  // ↳ Nennt den Hinweis.
        Open("");NoteTime=0;yield return 0;yield return 0;  // ↳ Freie Ansicht mit der Zeile, ohne Meldung darüber.
        Must(Ui.StartHead=="HEUTE AM HOF"&&Ui.StartLine==hungry.Title&&Ui.TipFor("Nächster Schritt")==hungry.Detail,"Heute am Hof nennt den Bienenstand · "+Ui.StartLine);Audit();  // ↳ Titel und Kurzinfo.
        Hit("Nächster Schritt");yield return 0;yield return 0;  // ↳ Die Zeile führt zum Stand.
        Must(Panel=="flock"&&Target==stand&&Ui.RoleOf("Winterfutter geben")==FaceRole.Primary&&Ui.DeedReady("Winterfutter geben")==true,"Füttern führt im Fenster · "+Ui.RoleOf("Winterfutter geben"));Audit();  // ↳ Haupthandlung am Stand.
        Open("day");yield return 0;Hit("Morgen");yield return 0;  // ↳ Ruhefenster bis morgen.
        Must(Ui.HasAction("Bienenstand öffnen")&&!Ui.HasAction("Zurück zum Hof"),"Ruhefenster nennt den Bienenstand");Audit();  // ↳ Weg statt Heimkehr.
        Hit("Bienenstand öffnen");yield return 0;  // ↳ Zurück zum Stand.
        Must(Panel=="flock"&&Target==stand,"Ruhefenster öffnet den Bienenstand");  // ↳ Dasselbe Fenster.
        Hit("Winterfutter geben");yield return 0;Drain();yield return 0;  // ↳ Die Figur füttert am Stand.
        Must(V.HivesShort==0&&V.NextStep().Tool!="hive"&&V.Colony(stand.Id)!.Fed,"Nach der Gabe versorgt · "+V.NextStep().Title);  // ↳ Vorrat über der Zehrung.
        Open("day");yield return 0;  // ↳ Ruhefenster nach der Gabe.
        Must(Ui.HasAction("Zurück zum Hof")&&!Ui.HasAction("Bienenstand öffnen"),"Ruhefenster nach der Gabe");  // ↳ Wieder der gewöhnliche Weg.
        Open("");LoadWorld(ValleyStore.Decode(spare));yield return 0;stand=V.By(stand.Id)!;  // ↳ Weiter mit dem gespeicherten Hof.

        // Abgabe mit Rückfrage: der erste Klick fragt nach, erst die Bestätigung merkt die Arbeit vor.
        Inspect(stand.Id,false);yield return 0;  // ↳ Fenster am Stand.
        Hit("Volk abgeben");yield return 0;  // ↳ Erster Klick.
        Must(Ui.HasAction("Abgabe bestätigen")&&V.Player.Jobs.Count==0&&V.Colony(stand.Id) is {Empty:false},"Rückfrage vor der Abgabe");Audit();  // ↳ Noch nichts vorgemerkt.
        Open("");yield return 0;Inspect(stand.Id,false);yield return 0;  // ↳ Schließen und neu öffnen verwirft die Rückfrage.
        Must(Ui.HasAction("Volk abgeben")&&!Ui.HasAction("Abgabe bestätigen"),"Rückfrage verworfen");  // ↳ Die Abgabe beginnt wieder mit der Frage.
        Hit("Volk abgeben");yield return 0;Hit("Abgabe bestätigen");yield return 0;Drain();yield return 0;  // ↳ Fragen, bestätigen, abgeben.
        Must(V.Colony(stand.Id) is {Empty:true}&&V.S.Apiary!.Given==1,"Volk abgegeben");  // ↳ Die Beute ist leer.
        Inspect(stand.Id,false);yield return 0;Audit();  // ↳ Das Fenster zeigt wieder die leere Beute.
        Hit("Stand bearbeiten");yield return 0;  // ↳ Verweis zur Karte mit Versetzen und Abbau.
        Must(Panel=="info"&&Target==stand,"Karte des Bienenstands");Audit();  // ↳ Die Gebäudekarte des Stands.

        var found=Ui.FaceIssues.Except(issues).ToArray();Must(found.Length==0,string.Join(" / ",found));  // ↳ Keine neuen Befunde an Beschriftungen und Trefferflächen.
        Open("");Store=primary;Slot=slot;  // ↳ Stellt Speicherort und Platz wieder her.
        GD.Print($"OK IMKEREI SPIEL · Modell im Feld und Auslage für Honig, Wachs und Kerzen · Bau über die Hofübersicht für {Euro.Show(Spec.All["hive"].Price)}, Volk für {Euro.Show(Apiary.ColonyPrice)} erst am Stand · Durchsicht über das Weltmenü, Ernte von {harvest.Units} Gläsern in Güte {Valley.Content.Quality[2]} im Fenster · {candle.Units} Kerzen aus {candle.Plates} Wachsplatten für {Euro.Show(candle.Cost)} Dochte · Hofübersicht, Hofsuche, Hilfe, Speichern und Laden · knappes Futter über Heute am Hof und Ruhefenster bis zur Gabe · Abgabe mit Rückfrage · {views} Ansichten ohne neue Befunde");  // ↳ Beleg für den Prüflauf.
    }  // ↳ Ende von ApiaryChecks
}  // ↳ Ende von Main
