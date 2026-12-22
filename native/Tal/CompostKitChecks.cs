using Godot;  // ↳ Nutzt Suchfeld und Szenenknoten von Godot.
using Bloom;  // ↳ Nutzt Euro und Ergebnisse des Kerns.
namespace Tal;  // ↳ Ordnet die Probe dem Tal zu.

public partial class WorldView  // ↳ Liest Zubehör am echten Hausmodell.
{  // ↳ Beginn von WorldView
    // Liefert ein Zubehörteil des aktiven Hausmodells, etwa „Wurmkiste“ oder „Durchwurfsieb“.
    internal MeshInstance3D? HomePart(int id,string name)=>view.TryGetValue(id,out var m)?m.model.GetNodeOrNull<MeshInstance3D>(name):null;  // ↳ Ohne Modell oder Teil null
}  // ↳ Ende von WorldView

public partial class Main  // ↳ Ergänzt die Clientproben um die Kompostecke.
{  // ↳ Beginn von Main
    // Kompostecke mit Sieb über der Schubkarre (BP-048.05) und Wurmkiste (BP-048.03). Geprüft werden die beiden neuen
    // Seiten ohne Komposter, die gesperrten Käufe ohne Geld, Kauf von Sieb und Kiste mit je einer Buchung, der Weg zur
    // fehlenden Schubkarre, ein Siebgang in die Karre mit Holz für die nächste Rotte, das Leeren in den Vorrat, die
    // Kontrolle vor dem Nachfüllen, Karton bei Nässe, die Humusernte, beide Teile am Hausmodell, Speichern und Laden,
    // die Hofsuche und die Regeln für Bedienelemente. Das Ansehen ohne Kauf ändert den Spielstand nicht.
    IEnumerable<int> CompostKitChecks(){  // ↳ Liefert die Bildschritte der Probe.
        phase="Kompostecke";  // ↳ Benennt Fehlermeldungen dieser Probe.
        LoadWorld(Valley.Create(263));Open("");yield return 0;  // ↳ Ein frischer Hof ohne Komposter.
        Must(V.SetDryRule(0).Ok,"Trockenperioden aus");  // ↳ Hält die Nächte frei von Trockenschäden.
        void Do(Result r){Must(r.Ok,r.Message);Drain();}  // ↳ Führt einen Befehl aus und wartet die Arbeit ab.
        void Night(){Must(Act(V.Finish()),"Tagesabschluss");}  // ↳ Schließt den Tag über den normalen Weg.
        void Leftovers(int n){  // ↳ Legt Pflanzenreste an, die heute Abend ablaufen.
            for(int i=0;i<n;i++){V.F.Bag["berry"][1]++;V.S.Lots.Add(new(V.F.Next++,"berry",1,1,V.F.Day,V.F.Day));}  // ↳ Wie in der Frachtprobe, nur mit Ablauf heute.
        }  // ↳ Ende von Leftovers
        IEnumerable<int> Corner(){Open("");yield return 0;Inspect(V.Home.Id,false);yield return 0;Hit("Komposter am Haus");yield return 0;yield return 0;}  // ↳ Öffnet die Kompostecke über das Haus.
        int issues=Ui.FaceIssues.Count;  // ↳ Befunde der Bedienregeln vor dieser Probe.
        var untouched=ValleyStore.Encode(V);  // ↳ Spielstand vor dem Ansehen.

        // Ohne Komposter: Beide Zubehörseiten erklären die Reihenfolge und führen zum Komposter zurück.
        foreach(var f in Corner())yield return f;  // ↳ Haus → Komposter am Haus
        Must(Panel=="freight"&&Ui.Shows("Komposter aufstellen"),"Kompostecke offen");  // ↳ Erste Seite mit Kauf des Komposters
        Hit("Sieb und Karre");yield return 0;  // ↳ Zweite Seite
        Must(!Ui.Shows("Durchwurfsieb kaufen")&&Ui.HasAction("Zum Komposter"),"Sieb ohne Komposter");  // ↳ Kein Kauf ohne Komposter
        int regions=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Trefferflächen ohne Überlagerung, Beschriftung ungekürzt.
        Hit("Wurmkiste");yield return 0;  // ↳ Dritte Seite
        Must(!Ui.Shows("Wurmkiste kaufen")&&Ui.HasAction("Zum Komposter"),"Wurmkiste ohne Komposter");  // ↳ Kein Kauf ohne Komposter
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Prüft die Seite ohne Komposter.
        Hit("Zum Komposter");yield return 0;  // ↳ Rückweg zur ersten Seite
        Must(Ui.Shows("Komposter aufstellen"),"Zum Komposter führt zurück");  // ↳ Wieder beim Komposter
        Open("");yield return 0;  // ↳ Schließt das Fenster.
        Must(V.Bin==null&&ValleyStore.Encode(V).SequenceEqual(untouched),"Ansehen ändert den Hof nicht");  // ↳ Lesen legt nichts an.

        // Komposter aufstellen, dann das Sieb: ohne Geld gesperrt, mit Geld eine Buchung unter Ausrüstung.
        V.F.Money=400;foreach(var f in Corner())yield return f;  // ↳ Genug Geld für Komposter, Sieb, Karre und Kiste
        Hit("Komposter aufstellen");yield return 0;  // ↳ Kauf wie bisher
        Must(V.Bin!=null,"Komposter steht");  // ↳ Grundlage beider Zubehörteile
        var sieve=Valley.Sieving;var worm=Valley.Worming;var spec=Valley.Composting;  // ↳ Werte aus dem Katalog
        decimal cash=V.F.Money;V.F.Money=sieve.Price-.01m;  // ↳ Ein Cent fehlt.
        Hit("Sieb und Karre");yield return 0;yield return 0;  // ↳ Seite mit dem Kauf
        Must(Ui.Locked("Durchwurfsieb kaufen")&&!Ui.HasAction("Durchwurfsieb kaufen")&&Ui.HasAction("Sieb im Hofatlas"),"Sieb ohne Geld gesperrt");  // ↳ Sperrgrund statt Kauf
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Prüft die Kaufseite.
        V.F.Money=cash;yield return 0;  // ↳ Geld zurück
        decimal kit=V.F.Log.Expense.GetValueOrDefault("Ausrüstung");  // ↳ Ausgaben für Ausrüstung vor dem Kauf
        Hit("Durchwurfsieb kaufen");yield return 0;yield return 0;  // ↳ Hauptschaltfläche mit Preis
        Must(V.Bin!.Sieve&&V.F.Money==cash-sieve.Price&&V.F.Log.Expense["Ausrüstung"]==kit+sieve.Price&&Note.StartsWith("Durchwurfsieb",StringComparison.Ordinal),"Kauf des Siebs");  // ↳ Eine Buchung, Meldung
        Must(!Ui.Shows("Durchwurfsieb kaufen")&&Ui.Locked("In die Karre sieben")&&Ui.HasAction("Karre im Handel"),"Ohne Schubkarre gesperrt");  // ↳ Weg zur fehlenden Karre
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Prüft die Seite ohne Karre.
        Hit("Karre im Handel");yield return 0;yield return 0;  // ↳ Weg zum Handel
        Must(Panel=="shop","Karre im Handel öffnet den Handel");  // ↳ Der Handel ist offen.
        Do(V.BuyBarrow());Open("");yield return 0;  // ↳ Kauft die Schubkarre wie im Handel.

        // Ein reifer Ansatz: Reste sammeln, mischen und reifen lassen.
        Leftovers(spec.Portions);Night();  // ↳ Vier Reste in der Sammelbox
        Do(V.BinWork());  // ↳ Mischung ansetzen
        for(int n=0;n<12&&!V.Bin!.Ready;n++)Night();  // ↳ Reift über Nacht.
        Must(V.Bin!.Ready,"Kompost reif");  // ↳ Bereit zum Sieben
        int compost=V.F.Items["compost"];  // ↳ Vorrat vor dem Sieben
        foreach(var f in Corner())yield return f;  // ↳ Die Seite bleibt beim Sieb.
        Must(Ui.HasAction("In die Karre sieben")&&Ui.Locked("Karre leeren"),"Siebgang angeboten, leere Karre gesperrt");  // ↳ Siebgang frei, Leeren gesperrt
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Prüft die Seite mit reifem Kompost.
        Hit("In die Karre sieben");Drain();yield return 0;  // ↳ Die Figur siebt am Komposter.
        Must(Panel==""&&V.Bin!.Cart==spec.Fines&&V.Bin.Wood==spec.Wood&&V.Bin.Sieved==1&&!V.Bin.Running&&V.F.Items["compost"]==compost,"Siebgang über der Karre");  // ↳ Feinanteil in der Karre, Holz am Komposter
        foreach(var f in Corner())yield return f;  // ↳ Zurück zur Seite
        Must(Ui.HasAction("Karre leeren")&&Ui.Locked("In die Karre sieben"),"Leeren angeboten");  // ↳ Kein reifer Ansatz mehr
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Prüft die Seite mit gefüllter Karre.
        Hit("Karre leeren");yield return 0;yield return 0;  // ↳ Ganze Gaben in den Vorrat
        Must(V.Bin!.Cart==0&&V.Bin.Tipped==1&&V.F.Items["compost"]==compost+1,"Karre in den Vorrat geleert");  // ↳ Eine Gabe

        // Holz aus dem Sieb lockert die nächste Rotte. Speichern und Laden erhält Sieb und Holz.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;  // ↳ Gespeichert und geladen
        Must(V.Bin is {Sieve:true,Wood:>0,Tipped:1}&&V.HasBarrow,"Sieb nach dem Laden");  // ↳ Sieb, Holz und Zähler bleiben
        Leftovers(spec.Portions);Night();Do(V.BinWork());  // ↳ Neue Mischung nimmt das Holz auf.
        Must(V.Bin!.Structure==spec.Wood&&V.Bin.Wood==0&&V.Message.Contains("Holzreste",StringComparison.Ordinal),"Holz in der nächsten Rotte");  // ↳ Meldung nennt das Holz
        foreach(var f in Corner())yield return f;  // ↳ Wieder die Siebseite
        Hit("Komposter");yield return 0;  // ↳ Erste Seite mit dem laufenden Ansatz
        Must(Ui.Shows("Mischung reift"),"Komposter mit laufendem Ansatz");  // ↳ Der Ansatz reift.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Prüft die erste Seite mit Hinweis auf das Holz.

        // Wurmkiste: ohne Geld gesperrt, Kauf mit einer Buchung.
        cash=V.F.Money;V.F.Money=worm.Price-.01m;  // ↳ Ein Cent fehlt.
        Hit("Wurmkiste");yield return 0;yield return 0;  // ↳ Seite mit dem Kauf
        Must(Ui.Locked("Wurmkiste kaufen")&&!Ui.HasAction("Wurmkiste kaufen")&&Ui.HasAction("Wurmkiste im Hofatlas"),"Wurmkiste ohne Geld gesperrt");  // ↳ Sperrgrund statt Kauf
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Prüft die Kaufseite.
        V.F.Money=cash;yield return 0;  // ↳ Geld zurück
        kit=V.F.Log.Expense.GetValueOrDefault("Ausrüstung");  // ↳ Ausgaben vor dem Kauf
        Hit("Wurmkiste kaufen");yield return 0;yield return 0;  // ↳ Hauptschaltfläche mit Preis
        Must(V.Worms is {} box&&box.Worms==worm.Worms&&V.F.Money==cash-worm.Price&&V.F.Log.Expense["Ausrüstung"]==kit+worm.Price&&Note.StartsWith("Wurmkiste",StringComparison.Ordinal),"Kauf der Wurmkiste");  // ↳ Eine Buchung, Meldung
        Must(!Ui.Shows("Wurmkiste kaufen")&&Ui.Locked("Karton einschichten")&&Ui.Locked("Humus ernten"),"Karton und Ernte zu Beginn gesperrt");  // ↳ Gut feucht und noch kein Humus
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Prüft die Seite mit Kiste.

        // Kontrolle vor dem Nachfüllen: Die Kiste merkt Rest und Feuchte, bevor ein Rest aus der Sammelbox hineingeht.
        if(V.Bin!.Waiting<3){Leftovers(3);Night();foreach(var f in Corner())yield return f;}  // ↳ Futter in der Sammelbox
        int waiting=V.Bin!.Waiting,before=V.Worms!.Wet;  // ↳ Reste und Feuchte vor dem Füttern
        Must(Ui.HasAction("Kontrollieren und füttern"),"Füttern angeboten");  // ↳ Futter liegt bereit.
        Hit("Kontrollieren und füttern");Drain();yield return 0;  // ↳ Die Figur geht zum Komposter.
        var w=V.Worms!;  // ↳ Die Kiste nach dem Füttern
        Must(w.Fed==1&&w.Checks.Count==1&&w.Checks[0].Rest==0&&w.Checks[0].Wet==before&&V.Bin!.Waiting==waiting-1&&w.Rest==worm.Residue,"Kontrolle vor dem Nachfüllen");  // ↳ Kontrolle gespeichert, ein Rest
        // Zu viel Futter macht die Kiste nass. Danach wird Karton frei.
        for(int day=0;day<8&&w.Wet<Valley.WormLayerFrom;day++){  // ↳ Überfüttert, bis die Kiste sehr feucht ist.
            while(w.Rest<=2*Valley.WormRation(w,V.F.Season)){if(V.Bin!.Waiting==0)Leftovers(1);else Do(V.WormWork(Valley.WormFeedJob));if(V.Bin!.Waiting==0&&w.Rest<=2*Valley.WormRation(w,V.F.Season))Night();}  // ↳ Mehr als zwei Tagesrationen
            Night();  // ↳ Die Nacht macht die Kiste feuchter.
        }  // ↳ Ende der Überfütterung
        Must(w.Wet>=Valley.WormLayerFrom,"Kiste sehr feucht");  // ↳ Karton ist jetzt sinnvoll.
        foreach(var f in Corner())yield return f;  // ↳ Wieder die Seite der Wurmkiste
        int wet=w.Wet;  // ↳ Feuchte vor dem Karton
        Must(Ui.HasAction("Karton einschichten"),"Karton angeboten");  // ↳ Freigegeben bei Nässe
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Prüft die Seite einer nassen Kiste.
        Hit("Karton einschichten");Drain();yield return 0;  // ↳ Trockenes Material einschichten
        Must(w.Layers==1&&w.Wet==Math.Max(30,wet-Valley.WormDry),"Karton senkt die Feuchte");  // ↳ Fünfzehn Punkte trockener
        // Futterpause bis ein ganzer Kilo Wurmhumus bereitliegt, dann Ernte über die Schaltfläche.
        for(int day=0;day<40&&w.Humus<worm.Portion;day++){if(w.Rest==0){if(V.Bin!.Waiting==0){Leftovers(2);Night();}Do(V.WormWork(Valley.WormFeedJob));}Night();}  // ↳ Nachfüllen erst, wenn alles gefressen ist.
        Must(w.Humus>=worm.Portion,"Wurmhumus reif");  // ↳ Eine Gabe liegt bereit.
        compost=V.F.Items["compost"];int gaben=w.Humus/worm.Portion;  // ↳ Vorrat und ganze Gaben
        foreach(var f in Corner())yield return f;  // ↳ Seite der Wurmkiste
        Must(Ui.HasAction("Humus ernten"),"Ernte angeboten");  // ↳ Freigegeben ab einer Gabe
        Hit("Humus ernten");Drain();yield return 0;  // ↳ Die Figur erntet am Komposter.
        Must(w.Harvested==gaben&&V.F.Items["compost"]==compost+gaben,"Wurmhumus im Vorrat");  // ↳ Gleicher Vorrat wie Kompost

        // Beide Teile stehen am Hausmodell, auch nach dem Laden.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;yield return 0;  // ↳ Gespeichert und geladen
        World.RefreshModels(V);  // ↳ Baut geänderte Modelle wie im Spiel.
        Must(V.Worms is {Fed:>0} again&&again.Checks.Count==w.Checks.Count&&World.HomePart(V.Home.Id,"Wurmkiste")!=null&&World.HomePart(V.Home.Id,"Durchwurfsieb")!=null&&World.HomePart(V.Home.Id,"Komposter")!=null,"Sieb und Wurmkiste am Haus");  // ↳ Modell und Spielstand

        // Hofsuche: „Wurmkiste“ und „Durchwurfsieb“ führen auf die passende Seite.
        foreach(var (word,mark) in new[]{("Wurmkiste","Kontrollieren und füttern"),("Durchwurfsieb","In die Karre sieben")}){  // ↳ Beide Einträge
            Open("find");yield return 0;  // ↳ Öffnet die Hofsuche.
            var global=Ui.Widget<LineEdit>("global");  // ↳ Das Suchfeld
            global.GrabFocus();global.Text=word;global.EmitSignal(LineEdit.SignalName.TextChanged,global.Text);yield return 0;  // ↳ Tippt den Suchbegriff.
            Hit("Treffer "+word);yield return 0;yield return 0;  // ↳ Wählt den Treffer.
            Must(Panel=="freight"&&Ui.Shows(mark),"Hofsuche führt zu "+word);  // ↳ Die passende Seite ist offen.
        }  // ↳ Ende der Suchbegriffe
        Open("");yield return 0;  // ↳ Schließt das Fenster.
        Must(Ui.FaceIssues.Count==issues,"Bedienregeln\n"+string.Join("\n",Ui.FaceIssues));  // ↳ Keine neuen Befunde der Bedienregeln.
        GD.Print($"OK KOMPOSTECKE SPIEL · beide Seiten ohne Komposter führen zurück · Sieb für {Euro.Show(sieve.Price)} und Wurmkiste für {Euro.Show(worm.Price)} ohne Geld gesperrt, mit Geld je einmal gebucht · "+  // ↳ Meldet das Ergebnis.
            $"Weg zur fehlenden Schubkarre · Siebgang mit {Valley.Kg(spec.Fines)} in die Karre und {Valley.Kg(spec.Wood)} Holz für die nächste Rotte · Leeren in den Vorrat · Kontrolle vor dem Nachfüllen gespeichert · "+  // ↳ Siebgang und Kontrolle
            $"Karton bei Nässe · {gaben} Gabe Wurmhumus geerntet · Sieb und Kiste am Hausmodell nach dem Laden · Hofsuche · {regions} Bedienflächen ohne Überlagerung · Ansehen ohne Wirkung");  // ↳ Zählt die geprüften Flächen.
    }  // ↳ Ende von CompostKitChecks
}  // ↳ Ende von Main
