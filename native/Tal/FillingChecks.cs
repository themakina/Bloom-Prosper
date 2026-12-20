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
        Open("");Desk.Text=previous;  // ↳ Schließt die Küche und stellt die Schrift zurück.
        Godot.GD.Print($"OK ABFÜLLEN · Zubehör über die Küche gekauft · Glasheber hebt am vollen Herd ab · Abholung von der Abkühlfläche · Restglas ohne frische Ware · drei Flaschen gebürstet, zwei sauber · Laden · {controls} Bedienflächen bei 120 % Schrift");  // ↳ Nachweiszeile der Spielprobe.
    }  // ↳ Ende von FillingChecks
}  // ↳ Ende von FillingChecks
