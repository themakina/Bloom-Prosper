namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu.

// Spielprobe für das Abfüllen (BP-070.04 bis 070.06): Kauf des Zubehörs in der Küche, Glasheber
// am vollen Herd, Abholung von der Abkühlfläche, Restglas aus dem Topfrest und Bürstgang über die
// sichtbaren Schaltflächen, danach Laden und Prüfung aller Bedienflächen bei großer Schrift.
public partial class Main  // ↳ Ergänzt die Küchenproben.
{  // ↳ Beginn von FillingChecks
    IEnumerable<int> FillingChecks(){  // ↳ Spielt die drei Zubehörteile über die Oberfläche durch.
        if(!Testing)throw new InvalidOperationException("Nur im Testhof.");  // ↳ Schützt echte Höfe vor Testdaten.
        phase="Abfüllen";  // ↳ Kennzeichnet Fehler dieser Probe.
        int previous=Desk.Text;Desk.Text=120;  // ↳ Prüft die drei Karten auch bei großer Schrift.
        LoadWorld(Valley.Create(263));yield return 0;  // ↳ Fester Testhof.
        V.F.Money=500;  // ↳ Geld für Küche, Zubehör und Gebinde.
        Must(V.Build("kitchen",new(4,3)).Ok,"Eigene Einkochküche");  // ↳ Dieselbe Küche wie im Kochplan.
        int stove=V.S.Workshops.Single().Id;  // ↳ Nummer der Küche.
        void Fresh(string key,int n){  // ↳ Legt frisch geerntete Ware der mittleren Güte ins Haus.
            V.F.House[key][1]+=n;V.S.Lots.Add(new(V.F.Next++,key,1,n,V.F.Day,V.F.Day+Valley.ShelfLife(key)-1));  // ↳ Menge und Charge passen zusammen.
        }  // ↳ Ende von Fresh
        Open("preserves");Selected=stove;yield return 0;Hit("Abfüllen");yield return 0;  // ↳ Weg über die Küche.
        Must(Ui.HasAction("Zurück zum Herd")&&Valley.KitchenTools.Keys.All(k=>Ui.HasAction("Zubehör kaufen "+k)),"Drei Kaufknöpfe");  // ↳ Jedes Teil hat seine Karte.
        int controls=Ui.AuditPremium();  // ↳ Keine Überlagerung vor dem Kauf.
        decimal money=V.F.Money;  // ↳ Kasse vor dem Kauf.
        foreach(var key in Valley.KitchenTools.Keys){Hit("Zubehör kaufen "+key);yield return 0;}  // ↳ Kauft alle drei Teile über die Karten.
        Must(Valley.KitchenTools.Keys.All(V.Packs.Has)&&V.F.Money==money-Valley.KitchenTools.Values.Sum(t=>t.Price)&&!Ui.Shows("Zubehör kaufen "+Valley.GlassLifter),"Zubehör gekauft");  // ↳ Kein zweiter Kauf.
        controls+=Ui.AuditPremium();  // ↳ Karten nach dem Kauf.
        Hit("Zurück zum Herd");yield return 0;  // ↳ Zurück zu den Rezepten.

        var jam=Valley.Content.Goods["jam"];  // ↳ Konfitüre braucht mehrere Nächte.
        Fresh(jam.Input,jam.Count*3);  // ↳ Beeren für drei Ansätze.
        for(int i=0;i<Workshop.Slots;i++){Must(V.Prepare(stove,"jam",1).Ok,"Ansatz "+(i+1));Drain();}  // ↳ Der Herd ist voll.
        int first=V.Stove(stove)!.Batches[0];  // ↳ Das erste Glas wird zuerst fertig.
        for(int i=0;i<jam.Nights;i++)Must(V.Finish().Ok,"Nacht "+(i+1));  // ↳ Das erste Glas ist fertig.
        Fresh(jam.Input,jam.Count);  // ↳ Frische Beeren für den vierten Ansatz.
        Open("preserves");Selected=stove;yield return 0;Hit("Obst und Gemüse");yield return 0;  // ↳ Klassiker mit Konfitüre.
        Hit("Kochen jam 1");Drain();yield return 0;  // ↳ Ansetzen trotz vollem Herd.
        var w=V.Stove(stove)!;  // ↳ Herd nach dem Ansatz.
        Must(w.Board?.Single()==first&&w.Batches.Count==Workshop.Slots&&V.F.Kitchen.Count==Workshop.Slots+1,"Glasheber hebt das fertige Glas ab");  // ↳ Vier Gläser in einer Küche.
        Open("preserves");Selected=stove;yield return 0;Hit("Abfüllen");yield return 0;  // ↳ Die Abkühlfläche steht im Abfüllen.
        Must(Ui.HasAction("Abholen "+first),"Abholen von der Abkühlfläche");  // ↳ Gleiche Bedienung wie am Herd.
        controls+=Ui.AuditPremium();  // ↳ Zeile des abgestellten Glases.
        Hit("Abholen "+first);Drain();yield return 0;  // ↳ Holt das Glas ins Lager.
        Must(V.Stove(stove)!.Board==null&&V.S.Lots.Single(l=>l.K=="jam").N==1,"Glas von der Fläche im Lager");  // ↳ Die Fläche ist wieder leer.

        LoadWorld(Valley.Create(263));yield return 0;  // ↳ Zweiter Hof für Restglas und Leergut.
        V.F.Money=500;  // ↳ Geld für Küche, Zubehör und Glas.
        Must(V.Build("kitchen",new(4,3)).Ok&&V.BuyKitchenTool(Valley.JarFunnel).Ok&&V.BuyKitchenTool(Valley.BottleBrush).Ok&&V.BuyPacks("pack.weit",1).Ok,"Küche, Trichter, Bürste und Glas");  // ↳ Ausstattung über die Kernwege.
        stove=V.S.Workshops.Single().Id;  // ↳ Nummer der neuen Küche.
        V.Stove(stove)!.Rest=[new(){K="apfelmus",Q=1,Ml=Valley.RestNeed("apfelmus")}];  // ↳ Ein voller Topfrest wie nach dreizehn Füllungen.
        V.Packs.Bottles=new(){["pack.saft"]=new(){Handed=6,Back=3,Crate=3}};  // ↳ Drei Rückläufer aus sechs verkauften Flaschen.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;  // ↳ Beide Zustände sind gültige Spielstände.
        money=V.F.Money;  // ↳ Kasse vor dem Restglas.
        Open("preserves");Selected=stove;yield return 0;Hit("Abfüllen");yield return 0;  // ↳ Topfrest und Kiste in der Ansicht.
        Must(Ui.HasAction("Restglas apfelmus 1")&&Ui.HasAction("Flaschen bürsten pack.saft"),"Restglas und Bürsten angeboten");  // ↳ Beide Handlungen sind frei.
        controls+=Ui.AuditPremium();  // ↳ Karten mit Rest und Kiste.
        Hit("Restglas apfelmus 1");Drain();yield return 0;  // ↳ Setzt das Restglas an.
        Must(V.F.Kitchen.Single() is {K:"apfelmus",Q:1}&&V.Stove(stove)!.Rest==null&&V.F.Money==money&&V.F.Amount("apple")==0,"Restglas ohne Äpfel und Kochkosten");  // ↳ Ein Glas aus dem Rest.
        Open("preserves");Selected=stove;yield return 0;Hit("Abfüllen");yield return 0;  // ↳ Zurück zur Kiste.
        Hit("Flaschen bürsten pack.saft");Drain();yield return 0;  // ↳ Bürstet die drei Flaschen.
        Must(V.EmptiesOf("pack.saft") is {Crate:0,Clean:2,Discarded:1},"Zwei von drei Flaschen sauber");  // ↳ Register-Prüffall über die Oberfläche.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;  // ↳ Laden nach dem Bürsten.
        Open("preserves");Selected=stove;yield return 0;Hit("Abfüllen");yield return 0;  // ↳ Ansicht nach dem Laden.
        Must(Ui.Locked("Flaschen bürsten pack.saft")&&V.Packs.Clean("pack.saft")==2,"Leere Kiste gesperrt, saubere Flaschen bleiben");  // ↳ Sperre mit Grund statt stiller Schaltfläche.
        controls+=Ui.AuditPremium();  // ↳ Karten nach dem Laden.
        Hit("Zurück zum Herd");yield return 0;  // ↳ Rückweg zur Rezeptwahl.
        Must(Ui.HasAction("Abfüllen")&&Ui.HasAction("Zum Handel"),"Rückweg zum Herd");  // ↳ Die Küche zeigt wieder ihre Rezepte.
        // BP-070.05 · Kleine Gläser dürfen hinter drei mengenmäßig größeren Teilresten nicht verschwinden.
        const string jelly="granatapfelgelee";  // ↳ Das kleine Glas ist schon bei weniger Millilitern voll.
        string[] wide=["aprikosenmus","pfirsichkompott","pflaumenmus"];  // ↳ Je sieben Ansätze im Weithalsglas ergeben noch kein volles Glas.
        Must(V.BuyPacks("pack.klein",1).Ok,"Kleines Glas fürs Gelee");  // ↳ Die Füllung braucht ein leeres Glas.
        var rests=V.Stove(stove)!.Rest=wide.Select(k=>new PotRest{K=k,Q=1,Ml=7*Valley.FunnelGain(k)}).ToList();  // ↳ Drei unterschiedliche Rezepte bleiben getrennt.
        int need=Valley.RestNeed(jelly);  // ↳ Die notwendige Menge kommt aus dem Rezept und seinem Gebinde.
        Must(rests.All(r=>r.Ml>need&&r.Ml<Valley.RestNeed(r.K)),"Drei größere Teilreste");  // ↳ Stellt den kritischen Vergleich der Gebinde sicher.
        rests.Add(new(){K=jelly,Q=1,Ml=need});  // ↳ Nur der vierte Rest reicht bereits für ein Glas.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;  // ↳ Alle vier Reste müssen den Ladeweg überstehen.
        money=V.F.Money;int stock=V.Packs.Stored;  // ↳ Das Blättern bindet weder Geld noch Glas.
        Open("preserves");Selected=stove;yield return 0;Hit("Abfüllen");yield return 0;  // ↳ Startet bei den abfüllbaren Resten.
        Must(Ui.HasAction("Restglas "+jelly+" 1")&&Ui.HasAction("Topfreste weiter"),"Kleines volles Glas und weitere Topfreste erreichbar");  // ↳ Ein größeres halbleeres Glas darf das Gelee nicht verdrängen.
        controls+=Ui.AuditPremium();  // ↳ Lesbarkeit und Zielabstände mit großen Buchstaben.
        Hit("Topfreste weiter");yield return 0;  // ↳ Letzte Seite mit einem Rest.
        Must(!Ui.Shows("Restglas "+jelly+" 1")&&Ui.HasAction("Topfreste zurück")&&Ui.Locked("Topfreste weiter"),"Letzte Seite der Topfreste");  // ↳ Kein unsichtbarer Auftrag, kein Blättern über das Ende hinaus.
        controls+=Ui.AuditPremium();  // ↳ Prüft die teilweise gefüllte Seite.
        Hit("Topfreste zurück");yield return 0;  // ↳ Zurück zum abfüllbaren Gelee.
        Must(V.Packs.Stored==stock&&V.F.Money==money&&V.Player.Jobs.Count==0,"Blättern verbraucht nichts");  // ↳ Reine Ansicht.
        Hit("Restglas "+jelly+" 1");Drain();yield return 0;  // ↳ Aus dem kleinen Rest genau ein Glas herstellen.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;  // ↳ Kontrolliert den gebuchten Zustand nach erneutem Laden.
        w=V.Stove(stove)!;  // ↳ Nur die geladene Küche auswerten.
        Must(V.F.Kitchen.Count(b=>b.K==jelly&&b.Q==1)==1&&V.Packs.Stored==stock-1&&V.F.Money==money&&w.Rest?.Count==3&&wide.All(k=>Valley.RestOf(w,k,1)?.Ml==7*Valley.FunnelGain(k)),"Nur ein Geleeglas und drei unveränderte Teilreste");  // ↳ Kein Rohwareneinsatz, keine zweite Füllung, kein Verlust benachbarter Reste.
        Godot.GD.Print($"OK TOPFRESTE · {need} ml Gelee vor drei größeren Teilresten, beide Seiten, ein Glas, drei Teilreste nach Laden");  // ↳ Belegt das Zusammenspiel der Obstküche mit dem Trichter.

        LoadWorld(Valley.Create(263));yield return 0;  // ↳ Die folgende Gegenprobe beginnt unabhängig von der Abholung des Restglases.
        V.F.Money=500;  // ↳ Der Testhof kann beide regulären Ansätze bezahlen.
        Must(V.Build("kitchen",new(4,3)).Ok&&V.BuyKitchenTool(Valley.JarFunnel).Ok&&V.BuyPacks("pack.klein",2).Ok,"Zwei kleine Gläser und Trichter");  // ↳ Die Küche arbeitet mit dem echten Gebinde.
        stove=V.S.Workshops.Single().Id;Fresh("pomegranate",4);  // ↳ Zwei gleich große Ansätze derselben Güte.
        V.Stove(stove)!.Rest=[new(){K=jelly,Q=1,Ml=204}];  // ↳ Der Stand nach zwölf Granatapfelgelees mit je 17 ml Gewinn.
        foreach(int before in new[]{204,216}){  // ↳ Bei der zweiten Füllung ist der Topf durch die erste bereits voll.
            LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;  // ↳ Die geladene Küche liefert den aktuellen Topfstand.
            Open("preserves");Selected=stove;yield return 0;  // ↳ Rezeptprüfung über den sichtbaren Herd.
            for(int page=0;page<(Valley.Library.Recipes.Count+1)/2&&!Ui.HasAction("Rezept prüfen "+jelly);page++){Hit("Apfelrezepte");yield return 0;}  // ↳ Das richtige Obstglas ohne feste Seitennummer finden.
            var snapshot=ValleyStore.Encode(V);  // ↳ Lesen und Gütewechsel dürfen nichts verbrauchen.
            Hit("Rezept prüfen "+jelly);yield return 0;Hit("Rezeptgüte 0");yield return 0;  // ↳ Für diese Rohwarengüte fehlt die Zutat.
            Must(Ui.FunnelPreview==null&&!Ui.HasAction("Rezept ansetzen"),"Sperrgrund statt altem Topfgewinn");  // ↳ Keine alte Zusage für eine andere Güte.
            Hit("Rezeptgüte 1");yield return 0;  // ↳ Zurück zu den vier beziehungsweise zwei vorhandenen Früchten.
            string pot=before==204?"Topfrest 204 / 216 ml   ·   +12 ml mit Trichter":"Topfrest 216 / 216 ml   ·   +0 ml (voll)";  // ↳ Die tatsächliche Restkapazität begrenzt den angezeigten Zuwachs.
            string loss=before==204?"4 ml verschüttet   ·   5 ml zu viel für den Topf":"4 ml verschüttet   ·   17 ml zu viel für den Topf";  // ↳ Unabhängig von den vier verlorenen Millilitern an der Glasöffnung.
            Must(Ui.FunnelPreview is {} shown&&shown.Pot==pot&&shown.Loss==loss&&Ui.HasAction("Rezept ansetzen"),"Abfüllvorschau bei "+before+" ml");  // ↳ Ein voller Rest sperrt keinen regulären Ansatz.
            controls+=Ui.AuditPremium();  // ↳ Die Rezeptprüfung bei 120 Prozent Schrift einschließen.
            Must(snapshot.SequenceEqual(ValleyStore.Encode(V)),"Keine Buchung durch die Vorschau");  // ↳ Auch die Menge im Topf muss unverändert bleiben.
            stock=V.Packs.Stored;money=V.F.Money;int fruit=V.F.Amount("pomegranate");  // ↳ Einsatz vor der Bestätigung festhalten.
            Hit("Rezept ansetzen");Drain();yield return 0;  // ↳ Erst jetzt verbraucht die Figur am Herd das Glas und die Früchte.
            Must(Valley.RestOf(V.Stove(stove)!,jelly,1)?.Ml==216&&V.Packs.Stored==stock-1&&V.F.Money==money-3.10m&&V.F.Amount("pomegranate")==fruit-2,"Genau ein Ansatz mit vollem Rest");  // ↳ Unveränderte Kosten und keine zweite Füllung durch den Überhang.
        }  // ↳ Ende der beiden Rezeptprüfungen.
        Godot.GD.Print("OK TOPFVORSCHAU · Granatapfelgelee bei 204 und 216 ml · Zuwachs 12 und 0 ml · Überhang 5 und 17 ml · Gütewechsel, Laden und zwei Ansätze bei 120 % Schrift");  // ↳ Belegt die sichtbare Vorschau mit den tatsächlichen Füllungen.
        Open("");Desk.Text=previous;  // ↳ Schließt die Küche und stellt die Schrift zurück.
        Godot.GD.Print($"OK ABFÜLLEN · Zubehör über die Küche gekauft · Glasheber hebt am vollen Herd ab · Abholung von der Abkühlfläche · Restglas ohne frische Ware · drei Flaschen gebürstet, zwei sauber · Laden · {controls} Bedienflächen bei 120 % Schrift");  // ↳ Nachweiszeile der Spielprobe.
    }  // ↳ Ende von FillingChecks
}  // ↳ Ende von FillingChecks
