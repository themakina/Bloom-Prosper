using Godot;  // ↳ Importiert Godot für GD.Print
using Bloom;  // ↳ Importiert Bloom für gemeinsame Hilfen des Spiels
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Clientprobe der Fertigkeiten und Freischaltungen (BP-056.08, BP-094.07). Sie nimmt die Wege, die ein Spieler in
// den Reiter hat: Hofbuch, Meldekarte, Hofpost und Hofsuche. Eine Stufe entsteht durch echte eigene Arbeit.
// Lesen verändert den Hof nicht, und nach dem Laden meldet sich nichts ein zweites Mal.
public partial class Main  // ↳ Ergänzt Main um die Proben der Fertigkeiten
{  // ↳ Beginn von Main
    IEnumerable<int> SkillChecks(){  // ↳ Fenster, Meldungen, Hofpost, Hofsuche, Speichern und Schaugarten der Fertigkeiten
        phase="Fertigkeiten";  // ↳ Name der Probe in Befunden.
        var primary=Store;int slot=Slot;Store=new(System.IO.Path.Combine(QaDir,"fertigkeiten"));  // ↳ Eigene Spielstände der Probe.
        string[] misfits=Ui.SkillMisfits();  // ↳ Alle Texte des Reiters und der Karten an ihrem Platz.
        Must(misfits.Length==0,"Texte passen nicht: "+string.Join(" | ",misfits));  // ↳ Nichts wird gekürzt.

        // Ein neuer Hof: das Hofbuch führt über die Hofchronik in den Reiter. Ohne eigene Arbeit gibt es noch keine Erfahrung.
        LoadWorld(Valley.Create(263));Open("");yield return 0;  // ↳ Neuer Hof ohne Erfahrung.
        byte[] untouched=ValleyStore.Encode(V);  // ↳ Stand vor dem Lesen.
        Open("ledger");yield return 0;Hit("Hofchronik");yield return 0;  // ↳ Hofbuch, dann Hofchronik.
        int controls=Ui.AuditPremium();  // ↳ Chronik mit sieben Reitern ohne Überlagerung.
        Hit("Fertigkeiten");yield return 0;  // ↳ Neuer Reiter.
        Must(Panel=="ledger"&&Frozen&&Ui.ChronicleView.Tab==6&&V.S.Skills==null&&SkillBook.Unlocks.All(u=>Ui.HasAction("Freischaltung "+u.Key))&&  // ↳ Neun Zeilen.
            Ui.UnlockChoice=="schwerpunkt1"&&Ui.HasAction("Ort der Freischaltung"),"Reiter Fertigkeiten mit allen Freischaltungen");  // ↳ Erste Zeile gewählt, mit Weg.
        var lastRow=Ui.FaceOf("Freischaltung "+SkillBook.Unlocks[^1].Key).Bounds;  // ↳ Unterste Zeile der Freischaltungen.
        Must(lastRow.End.Y+6<=Ui.SkillFooterTop,$"Letzte Freischaltung endet über der Fußzeile · {lastRow.End.Y} / {Ui.SkillFooterTop}");  // ↳ Mit elf Freischaltungen berührte die letzte Zeile den Satz darunter (BP-105.06).
        controls+=Ui.AuditPremium();  // ↳ Reiter ohne Überlagerung.
        bool coop=V.S.Sites.Exists(b=>b.Kind=="coop"&&b.Owner==0);  // ↳ Der neue Hof hat noch keinen Stall.
        foreach(var u in SkillBook.Unlocks){  // ↳ Jede Zeile wählen und prüfen.
            Hit("Freischaltung "+u.Key);yield return 0;  // ↳ Zeile wählen.
            Must(Ui.UnlockChoice==u.Key,"Auswahl "+u.Key);controls+=Ui.AuditPremium();  // ↳ Auswahl folgt dem Klick.
        }  // ↳ Ende der Zeilen.
        Hit("Freischaltung ruhe");yield return 0;  // ↳ Ruhige Hand gehört zum Stall.
        Must(Ui.HasAction("Ort der Freischaltung")==coop,"Weg zum Stall nur mit Stall");  // ↳ Ohne Stall steht nur der Grund.
        Hit("Freischaltung schwerpunkt1");yield return 0;Hit("Ort der Freischaltung");yield return 0;  // ↳ Weg zu den Schwerpunkten.
        Must(Panel=="ledger"&&Ui.ChronicleView.Tab==5,"Weg zu den Schwerpunkten");  // ↳ Gleiche Chronik, Reiter Schwerpunkte.
        Hit("Fertigkeiten");yield return 0;Hit("Freischaltung auslese4");yield return 0;Hit("Ort der Freischaltung");yield return 0;  // ↳ Weg zur Saatgutbank.
        Must(Panel=="seedbank","Weg zur Saatgutbank");controls+=Ui.AuditPremium();  // ↳ Saatgutbank offen.
        Open("find");yield return 0;  // ↳ Hofsuche.
        var global=Ui.Widget<LineEdit>("global");  // ↳ Suchfeld der Hofsuche.
        global.GrabFocus();global.Text="Kniff";global.EmitSignal(LineEdit.SignalName.TextChanged,global.Text);yield return 0;  // ↳ Sucht nach einem Wort der Seite.
        Hit("Treffer Fertigkeiten");yield return 0;  // ↳ Treffer öffnen.
        Must(Panel=="ledger"&&Ui.ChronicleView.Tab==6,"Hofsuche führt zu den Fertigkeiten");  // ↳ Richtiger Reiter.
        Open("");yield return 0;  // ↳ Fenster schließen.
        Must(V.S.Skills==null&&ValleyStore.Encode(V).SequenceEqual(untouched),"Lesen ändert den Hof nicht");  // ↳ Keine Spur im Spielstand.
        GD.Print("OK FERTIGKEITEN FENSTER · Hofbuch und Hofsuche führen in den Reiter Fertigkeiten der Hofchronik · 4 Fächer, ",SkillBook.Unlocks.Length,  // ↳ Ergebnis des ersten Teils.
            " Freischaltungen mit Weg zu Schwerpunkten und Saatgutbank, ohne Stall nur der Grund · ",controls," Bedienflächen ohne Überlagerung · alle Texte ungekürzt · unveränderter Hof");  // ↳ Zählt die geprüften Flächen.

        // Gärtnern Stufe 3 durch echtes Hacken: zwei Karten, die Stufe zuerst. Beide führen zur Auslese aus vier Nachkommen.
        var farm=Valley.Create(263);  // ↳ Hof mit Erfahrung knapp unter Stufe 3.
        farm.S.Skills=new(){Since=farm.F.Day,Points={["garten"]=SkillBook.Need[3]-1},Reached={["garten"]=[farm.F.Day,farm.F.Day]}};  // ↳ Stufe 1 und 2 sind erreicht.
        LoadWorld(farm);Open("");yield return 0;  // ↳ Laden meldet nichts nachträglich.
        Must(!News.Any(n=>n.Path=="skills")&&V.SkillLevel("garten")==2,"Geladene Erfahrung meldet sich nicht");  // ↳ Stiller Beginn.
        Ui.ForgetAnnouncements();  // ↳ Keine alten Karten im Weg.
        int pool=V.SelectionPool,day=V.F.Day;  // ↳ Auslese vor der Stufe.
        Must(Act(V.Order("hoe",new Cell(0,0))),"Hacken");Drain();ObserveHof();Open("");yield return 0;yield return 0;  // ↳ Ein eigener Handgriff im Garten.
        var notes=News.Where(n=>n.Path=="skills").ToArray();  // ↳ Meldungen des Fortschritts, jüngste zuerst.
        Must(notes.Length==2&&notes[0].Text.StartsWith("Fertigkeit · Gärtnern Stufe 3 · ")&&notes[1].Text.StartsWith("Freigeschaltet · Auslese aus vier Nachkommen · ")&&  // ↳ Stufe und Freischaltung.
            notes.All(n=>n.Kind==BulletinKind.Honour&&!n.Read)&&V.SkillLevel("garten")==3&&pool==3&&V.SelectionPool==4&&Ui.HasAction("Meldung ansehen"),"Stufe 3 im Gärtnern mit Karte");  // ↳ Auslese wächst.
        int grown=V.SelectionPool;  // ↳ Auslese nach der Stufe.
        Ui.AuditPremium();  // ↳ Karte ohne Überlagerung.
        Hit("Meldung ansehen");yield return 0;  // ↳ Erste Karte: die Stufe.
        bool[] read=[..News.Where(n=>n.Path=="skills").Select(n=>n.Read)];  // ↳ Gelesen-Marken nach dem Klick, frisch aus der Hofpost.
        Must(Panel=="ledger"&&Ui.ChronicleView.Tab==6&&Ui.UnlockChoice=="auslese4"&&read is [true,false],"Karte der Stufe öffnet ihre Freischaltung");  // ↳ Freischaltung der Stufe gewählt, nur die Stufe gelesen.
        Ui.AuditPremium();Hit("Freischaltung ruhe");yield return 0;Open("");yield return 0;yield return 0;  // ↳ Andere Zeile wählen und schließen.
        Must(Ui.HasAction("Meldung ansehen"),"Zweite Karte zur Freischaltung");  // ↳ Die Freischaltung folgt als eigene Karte.
        Hit("Meldung ansehen");yield return 0;  // ↳ Zweite Karte öffnen.
        Must(Panel=="ledger"&&Ui.ChronicleView.Tab==6&&Ui.UnlockChoice=="auslese4"&&News.Where(n=>n.Path=="skills").All(n=>n.Read),"Karte der Freischaltung öffnet ihre Zeile");  // ↳ Wieder die Auslese, beide gelesen.
        Hit("Chronik");yield return 0;  // ↳ Die Stufen stehen in der Chronik.
        Must(Ui.ChronicleView.Lines==V.ChronicleLines().Count&&V.ChronicleLines("Gärtnern Stufe").Count==3,"Drei Stufen in der Chronik");  // ↳ Je Stufe eine Zeile.
        Open("inbox");yield return 0;Choose("notice",8);yield return 0;  // ↳ Hofpost, Filter Auszeichnungen.
        Must(Ui.HasAction("Zur Hofchronik"),"Hofpost zeigt die Fertigkeiten");Ui.AuditPremium();  // ↳ Beide Meldungen mit Weg.
        Hit("Zur Hofchronik");yield return 0;  // ↳ Weg aus der Hofpost.
        Must(Panel=="ledger"&&Ui.ChronicleView.Tab==6&&Ui.UnlockChoice=="auslese4","Hofpost führt zu den Fertigkeiten");  // ↳ Richtiger Reiter und Zeile.
        int points=V.SkillPoints("garten"),count=News.Count(n=>n.Path=="skills");  // ↳ Stand vor dem Speichern.
        Slot=3;Must(Save(false),"Speichern");  // ↳ Speichern.
        var saved=V;Load(3);yield return 0;ObserveHof();  // ↳ Laden und auf Neues prüfen.
        Must(V!=saved&&!Store.Recovered&&V.SkillPoints("garten")==points&&V.SkillLevel("garten")==3&&News.Count(n=>n.Path=="skills")==count&&  // ↳ Nichts doppelt.
            ValleyStore.Encode(V).SequenceEqual(ValleyStore.Encode(saved)),"Fertigkeiten nach dem Laden");  // ↳ Gleicher Spielstand.
        Open("ledger");yield return 0;Hit("Hofchronik");yield return 0;Hit("Fertigkeiten");yield return 0;  // ↳ Reiter nach dem Laden.
        Must(Ui.ChronicleView.Tab==6&&V.Unlocks().Single(u=>u.Def.Key=="auslese4") is {Open:true} open&&open.Day==day,"Freischaltung nach dem Laden");Ui.AuditPremium();  // ↳ Tag bleibt.

        // Hausrezept in der Hofküche (BP-070.08): Vor Küche Stufe 2 nennt die Zeile die Stufe statt „Ansetzen“, danach wird angesetzt.
        var cook=Valley.Create(263);cook.F.Money=500;Must(cook.Build("kitchen",new(4,3)).Ok,"Küche bauen");  // ↳ Neuer Hof mit eigener Einkochküche.
        int stove=cook.S.Workshops.Single().Id;var roester=Valley.Library.Recipes["zwetschgenroester"];  // ↳ Herd und Hausrezept aus dem Katalog.
        cook.F.Bag["plum"][1]=roester.Cooking!.Count;cook.S.Lots.Add(new Lot(cook.F.Next++,"plum",1,roester.Cooking.Count,cook.F.Day,cook.F.Day+9){Cultivar=roester.Cooking.Preferred});  // ↳ Zwetschgen am Haus.
        Must(cook.BuyPacks(roester.Pack,1).Ok,"Glas kaufen");  // ↳ Ein passendes Glas.
        LoadWorld(cook);Open("preserves");Selected=stove;yield return 0;  // ↳ Hofküche öffnen wie über den Weg der Freischaltung.
        int page=Array.IndexOf(Valley.Library.Recipes.Keys.ToArray(),"zwetschgenroester")/2;  // ↳ Seite der Obsternte mit dem Rezept.
        for(int i=0;i<=(Valley.Library.Recipes.Count+1)/2&&!Ui.HasAction("Sperre zwetschgenroester 1");i++){Hit("Apfelrezepte");yield return 0;}  // ↳ Blättert wie ein Spieler bis zum Rezept, auch wenn ein früherer Besuch die Obsternte auf einer anderen Seite verlassen hat.
        Must(Ui.HasAction("Sperre zwetschgenroester 1")&&!Ui.HasAction("Kochen zwetschgenroester 1")&&V.CheckCooking(stove,"zwetschgenroester",1).Block.StartsWith("Hausrezept · "),"Röster vor Küche Stufe 2 gesperrt");  // ↳ Nur der Grund.
        controls=Ui.AuditPremium();  // ↳ Küche mit gesperrtem Rezept ohne Überlagerung.
        V.S.Skills=new(){Since=V.F.Day,Points={["kueche"]=SkillBook.Need[2]},Reached={["kueche"]=[V.F.Day,V.F.Day]}};yield return 0;  // ↳ Küche Stufe 2 wie nach vielen Gläsern.
        Must(Ui.HasAction("Kochen zwetschgenroester 1"),"Röster ab Küche Stufe 2");  // ↳ Jetzt mit „Ansetzen“.
        Hit("Kochen zwetschgenroester 1");yield return 0;Drain();Open("");yield return 0;  // ↳ Ansetzen und die Arbeit ausführen.
        Must(V.F.Kitchen.Any(b=>b.K=="zwetschgenroester")&&V.S.Lots.All(l=>l.K!="plum"),"Röster am Herd");  // ↳ Topf steht, Zwetschgen verbraucht.
        GD.Print("OK HAUSREZEPT KÜCHE · Zwetschgenröster auf Seite ",page+1," der Obsternte · vor Küche Stufe 2 nur „Ab Küche Stufe 2“ mit Grund, danach angesetzt und am Herd · ",controls," Bedienflächen ohne Überlagerung");  // ↳ Ergebnis.

        // Der Schaugarten ist älter als die Fertigkeiten. Er hat den Ersten Schwerpunkt über seinen Rang und beginnt leise.
        LoadWorld(Example());Open("");yield return 0;  // ↳ Älterer Hof.
        var focus=V.Unlocks().Single(u=>u.Def.Key=="schwerpunkt1");  // ↳ Freischaltung über den Rang.
        int rank=V.Standing().Rank;  // ↳ Rang aus den Auszeichnungen des Schaugartens.
        Must(V.S.Skills==null&&focus.Open==rank>=1&&(!focus.Open||focus.Day>0)&&!News.Any(n=>n.Path=="skills"),"Schaugarten ohne Meldung");  // ↳ Nichts wird nachgemeldet.
        Open("ledger");yield return 0;Hit("Hofchronik");yield return 0;Hit("Fertigkeiten");yield return 0;Ui.AuditPremium();  // ↳ Reiter im älteren Hof.
        var shed=V.S.Sites.Find(b=>b.Kind=="coop"&&b.Owner==0);  // ↳ Stall des Schaugartens, falls vorhanden.
        Hit("Freischaltung ruhe");yield return 0;  // ↳ Ruhige Hand.
        Must(Ui.HasAction("Ort der Freischaltung")==(shed!=null),"Weg zum Stall nur mit Stall");  // ↳ Gleiche Regel wie im neuen Hof.
        if(shed!=null){Hit("Ort der Freischaltung");yield return 0;Must(Panel=="flock"&&Selected==shed.Id,"Weg zum Hühnerstall");}  // ↳ Öffnet den Stall des Hofs.
        Open("");yield return 0;Store=primary;Slot=slot;  // ↳ Ursprüngliche Spielstände zurück.
        GD.Print("OK FERTIGKEITEN SPIEL · Gärtnern Stufe 3 durch eigenes Hacken an Tag ",day," · zwei Karten, die Stufe zuerst, beide zur Auslese aus vier Nachkommen · Saatgutbank wählt aus ",  // ↳ Ergebnis des zweiten Teils.
            grown," statt ",pool," · Hofpost und Chronik führen hin · Speichern und Laden ohne neue Meldung · Schaugarten ",  // ↳ Auslese vorher und nachher.
            rank>=1?$"mit Erstem Schwerpunkt seit Tag {focus.Day} über den Rang":"ohne Rang",shed!=null?" und Weg zum Hühnerstall":", ohne Stall nur der Grund");  // ↳ Rang und Stall des älteren Hofs.
    }  // ↳ Ende von SkillChecks
}  // ↳ Ende von Main
