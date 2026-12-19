namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu.

public partial class Main  // ↳ Ergänzt die Spielprobe der Küche um zwei Bedienfolgen.
{  // ↳ Beginn von KitchenPlanChecks
    IEnumerable<int> KitchenPlanChecks(){  // ↳ Prüft konkurrierende Rezepte, getrennte Güten und die tatsächliche Abbuchung.
        if(!Testing)throw new InvalidOperationException("Nur im Testhof.");  // ↳ Schützt echte Höfe vor Testdaten.
        phase="Kochplan";  // ↳ Setzt phase auf "Kochplan";
        LoadWorld(Valley.Create(263));yield return 0;  // ↳ Startet die Probe mit einem festen Hof und wartet auf die Anzeige.
        V.F.Money=500;  // ↳ Stellt für die Probe Geld für Küche und Gebinde bereit.
        Must(V.Build("kitchen",new(4,3)).Ok,"Eigene Einkochküche");  // ↳ Prüft „Eigene Einkochküche“.
        int stove=V.S.Workshops.Single().Id;  // ↳ Setzt stove auf V.S.Workshops.Single().Id;
        void Apples(int n,int q,int ago){  // ↳ Legt eine Ernte mit vorgegebenem Alter und Güte an.
            V.F.Bag["apple"][q]+=n;  // ↳ Übernimmt die Menge in den Gesamtbestand.
            int day=V.F.Day-ago;  // ↳ Bestimmt den Erntetag zur Prüfung der Verbrauchsreihenfolge.
            V.S.Lots.Add(new(V.F.Next++,"apple",q,n,day,day+Valley.ShelfLife("apple")-1));  // ↳ Stellt getrennte Ernten mit unterschiedlicher Haltbarkeit für die Gegenprobe bereit.
        }  // ↳ Ende von Apples
        Must(V.Finish().Ok&&V.BuyPacks("pack.weit",1).Ok&&V.BuyPacks("pack.saft",1).Ok,"Glas und Flasche für zwei Rezepte");  // ↳ Prüft „Glas und Flasche für zwei Rezepte“.
        Apples(3,1,0);Apples(1,1,1);Apples(2,2,0);  // ↳ Erzeugt zwei Chargen gleicher Güte und eine weitere mit höherer Güte.
        int oldest=V.S.Lots.Single(l=>l.Day==1).Id;  // ↳ Findet die zuerst zu verbrauchende Charge anhand des Erntetags.
        var before=ValleyStore.Encode(V);  // ↳ Sichert den vollständigen Hof zum Nachweis einer buchungsfreien Vorschau.
        Open("preserves");Selected=stove;yield return 0;  // ↳ Öffnet die Einkochküche und wählt den gebauten Herd.
        Hit("Kochplan");yield return 0;  // ↳ Wählt „Kochplan“ und lässt die Ansicht aktualisieren.
        Must(!Ui.HasAction("Erstes Rezept prüfen"),"Leerer Plan ohne Kauf");  // ↳ Prüft „Leerer Plan ohne Kauf“.
        Hit("Rezept suchen");yield return 0;Hit("Apfelrezepte");yield return 0;  // ↳ Wechselt über die freie Zeile zur Obsternte.
        Hit("Rezept prüfen apfelmus");yield return 0;Hit("Rezept einplanen");yield return 0;  // ↳ Prüft das Apfelmus und übernimmt dessen Güte in den Plan.
        var first=Ui.KitchenDraft(stove);  // ↳ Ermittelt first für Apples.
        Must(first.Enough&&first.Rows.Single().Lots[0]==oldest,"Älteste freie Ware zuerst");  // ↳ Prüft „Älteste freie Ware zuerst“.
        Hit("Rezept suchen");yield return 0;  // ↳ Wählt „Rezept suchen“ und lässt die Ansicht aktualisieren.
        Hit("Rezept prüfen apfelsaft");yield return 0;Hit("Rezept einplanen");yield return 0;  // ↳ Fügt Apfelsaft als konkurrierendes Rezept hinzu.
        var duo=Ui.KitchenDraft(stove);  // ↳ Ermittelt duo für Apples.
        Must(!duo.Enough&&duo.Rows[1].Missing==2&&duo.Rows[1].Lots.Count==2&&duo.Water==4,"Vier Äpfel reichen nicht für zwei plus vier");  // ↳ Prüft „Vier Äpfel reichen nicht für zwei plus vier“.
        Must(duo.Rows[1].Ready==duo.Rows[0].Ready+Valley.Content.Goods["apfelsaft"].Nights,"Ein Herd arbeitet der Reihe nach");  // ↳ Prüft „Ein Herd arbeitet der Reihe nach“.
        Hit("Kochplan höher 1");yield return 0;  // ↳ Wählt „Kochplan höher 1“ und lässt die Ansicht aktualisieren.
        var moved=Ui.KitchenDraft(stove);  // ↳ Ermittelt moved für Apples.
        Must(moved.Rows[0].Lots.Count==4&&moved.Rows[1].Missing==2&&moved.Rows[1].Lots.Count==0,"Reihenfolge verteilt die vier gleichen Einheiten neu");  // ↳ Prüft „Reihenfolge verteilt die vier gleichen Einheiten neu“.
        Hit("Rezept suchen");yield return 0;Hit("Rezept prüfen apfelmus");yield return 0;  // ↳ Öffnet die Prüfung für einen zweiten Ansatz Apfelmus.
        Hit("Rezeptgüte 2");yield return 0;Hit("Rezept einplanen");yield return 0;  // ↳ Plant die bessere Güte in derselben Glasart ein.
        var triple=Ui.KitchenDraft(stove);  // ↳ Ermittelt triple für Apples.
        Must(triple.Rows[2].Missing==0&&triple.Rows[2].Vessel!=null&&triple.Rows[2].Lots.All(id=>V.S.Lots.Single(l=>l.Id==id).Q==2),"Eigene Güte, gemeinsames Glas");  // ↳ Prüft „Eigene Güte, gemeinsames Glas“.
        Hit("Kochplan entfernen 1");yield return 0;  // ↳ Wählt „Kochplan entfernen 1“ und lässt die Ansicht aktualisieren.
        var pair=Ui.KitchenDraft(stove);  // ↳ Ermittelt pair für Apples.
        Must(pair.Enough&&pair.Total==Valley.Content.Goods["apfelmus"].Cost+Valley.Content.Goods["apfelsaft"].Cost,"Entfernung gibt das Glas wieder frei");  // ↳ Prüft „Entfernung gibt das Glas wieder frei“.
        var empty=ValleyStore.Decode(before);  // ↳ Verwendet für die Mangelsituation einen getrennten Hof mit denselben Zutaten.
        empty.F.Money=pair.Total-.01m;empty.S.Water.Can=1;empty.S.Water.Well=2;  // ↳ Lässt genau einen Cent und einen Liter für beide Ansätze fehlen.
        var gap=empty.CompareBatches(stove,pair.Rows.Select(b=>b.Wish).ToArray());  // ↳ Vergleicht dieselbe Wahl mit eingeschränkten Mitteln.
        Must(!gap.Enough&&gap.Shortfall==.01m&&gap.Dry==1,"Geld und Wasser nur einmal anrechnen");  // ↳ Weist den gemeinsamen Fehlbetrag trotz einzeln möglicher Rezepte nach.
        Hit("Erstes Rezept prüfen");yield return 0;Hit("Wasserbuch");yield return 0;Hit("Zurück zum Rezept");yield return 0;  // ↳ Prüft den Rückweg über das Wasserbuch zum ersten Rezept.
        Must(Ui.KitchenDraft(stove).Rows.Count==2&&before.SequenceEqual(ValleyStore.Encode(V)),"Gerade geprüfter Plan bleibt ohne Buchung erhalten");  // ↳ Prüft „Gerade geprüfter Plan bleibt ohne Buchung erhalten“.
        Hit("Rezept ansetzen");Drain();yield return 0;  // ↳ Startet nur den bestätigten Ansatz und wartet bis die Arbeit beendet ist.
        Must(V.F.Kitchen.Single().K=="apfelsaft"&&V.F.Amount("apple")==2&&V.Packs.Stored==1,"Nur das bestätigte Rezept verbraucht Ware");  // ↳ Prüft „Nur das bestätigte Rezept verbraucht Ware“.
        Open("preserves");Selected=stove;yield return 0;  // ↳ Besucht nach der Buchung dieselbe Küche erneut.
        Must(Ui.KitchenDraft(stove).Rows.Count==0,"Nächster Besuch ohne alte Wünsche");  // ↳ Prüft „Nächster Besuch ohne alte Wünsche“.
        var full=V.CompareBatches(stove,[new("apfelmus",2),new("apfelmus",2),new("apfelmus",2)]);  // ↳ Vergleicht drei weitere Ansätze bei einem belegten Platz.
        Must(full.Rows[2].NoSlot&&full.Rows[0].Ready==V.F.Day+V.F.Kitchen.Single().Left+1,"Belegter Herd begrenzt Plätze und verschiebt den Termin");  // ↳ Prüft „Belegter Herd begrenzt Plätze und verschiebt den Termin“.
        Open("");  // ↳ Schließt das Küchenfenster.
        Godot.GD.Print("OK KOCHPLAN · vier Äpfel in zwei Chargen für Mus und Saft, Reihenfolge, Güte, Glas, Herdplatz, Abholtag, Rückweg und genau ein Auftrag");  // ↳ Protokolliert den bestandenen Abschnitt der Spielprobe.
    }  // ↳ Ende von Apples

    IEnumerable<int> PlumKitchenChecks(){  // ↳ Verfolgt Pflaumenmus von der Ernte bis zum fertigen Glas.
        if(!Testing)throw new InvalidOperationException("Nur im Testhof.");  // ↳ Erlaubt den vorbereiteten Hof nur bei aktiver Spielprobe.
        phase="Obsternte";  // ↳ Setzt phase auf "Obsternte";
        LoadWorld(Valley.Create(263));yield return 0;  // ↳ Lädt den festen Testhof und wartet auf die erste Anzeige.
        V.F.Money=500;  // ↳ Deckt im Test den Bau und den Kauf des Baums ab.
        var recipe=Valley.Library.Recipes["pflaumenmus"];  // ↳ Liest das Rezept aus dem Hofatlas.
        string variety=recipe.Cooking!.Preferred;  // ↳ Wählt die im Rezept vorgesehene Sorte für die Pflanzung.
        Must(V.Build("kitchen",new(4,3)).Ok&&V.BuildSite(new(0,"apple",new(-4,1),0,0){Cultivar=variety}).Ok,"Zwetschgenbaum und Küche");  // ↳ Prüft „Zwetschgenbaum und Küche“.
        Drain();  // ↳ Lässt die Figur die Pflanzung abschließen.
        int stove=V.S.Workshops.Single().Id;  // ↳ Setzt stove auf V.S.Workshops.Single().Id;
        var tree=V.By(V.S.Trees.Single().Id)!;  // ↳ Ermittelt tree für PlumKitchenChecks.
        for(int i=0;i<160&&V.S.Trees.Single().Fruit==0;i++){  // ↳ Wartet höchstens 160 Tageswechsel auf die erste Ernte.
            if(V.F.Weather!="rain"&&V.S.Trees.Single().Moisture<4){Must(V.Order("water",tree.At).Ok,"Baum gießen");Drain();}  // ↳ Lässt die Figur den Baum an trockenen Tagen nach Bedarf gießen.
            Must(V.Finish().Ok,"Obst reifen lassen");  // ↳ Prüft „Obst reifen lassen“.
        }  // ↳ Ende von PlumKitchenChecks
        Inspect(tree.Id,false);yield return 0;Hit("Pflücken");Drain();yield return 0;  // ↳ Öffnet den eigenen Baum und schließt die Ernte über Pflücken ab.
        var crop=V.S.Lots.Single(l=>l.K=="plum");  // ↳ Ermittelt crop für PlumKitchenChecks.
        Must(crop.N>=3&&crop.Cultivar==variety&&V.BuyPacks(recipe.Pack,1).Ok,"Echte Zwetschgenernte und passendes Glas");  // ↳ Prüft „Echte Zwetschgenernte und passendes Glas“.
        Open("preserves");Selected=stove;yield return 0;  // ↳ Öffnet die Küche am richtigen Herd.
        for(int i=0;i<(Valley.Library.Recipes.Count+1)/2&&!Ui.Named("Rezept prüfen pflaumenmus");i++){Hit("Apfelrezepte");yield return 0;}  // ↳ Blättert nur bis zum gesuchten Rezept durch die Obsternte.
        Hit("Rezept prüfen pflaumenmus");yield return 0;Hit("Rezeptgüte "+crop.Q);yield return 0;  // ↳ Wählt die Güte der tatsächlichen Ernte im Rezept.
        Hit("Rezept einplanen");yield return 0;  // ↳ Wählt „Rezept einplanen“ und lässt die Ansicht aktualisieren.
        var draft=Ui.KitchenDraft(stove);  // ↳ Ermittelt draft für PlumKitchenChecks.
        Must(draft.Enough&&draft.Rows.Single().Lots.SequenceEqual(new[]{crop.Id,crop.Id,crop.Id}),"Rezept beansprucht genau die geernteten Zwetschgen");  // ↳ Prüft „Rezept beansprucht genau die geernteten Zwetschgen“.
        Hit("Erstes Rezept prüfen");yield return 0;Hit("Rezept ansetzen");Drain();yield return 0;  // ↳ Bestätigt den ersten Ansatz und wartet auf den Verbrauch am Herd.
        Must(V.Finish().Ok,"Erste Nacht in der Küche");  // ↳ Prüft „Erste Nacht in der Küche“.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;  // ↳ Speichert nach der ersten Nacht und setzt denselben Hof fort.
        Must(V.Finish().Ok&&V.F.Day==draft.Rows.Single().Ready,"Zweite Nacht und angekündigter Abholtag");  // ↳ Prüft „Zweite Nacht und angekündigter Abholtag“.
        Open("preserves");Selected=stove;yield return 0;Hit("Abholen "+V.F.Kitchen.Single().Id);Drain();yield return 0;  // ↳ Öffnet die Küche erneut und lässt das fertige Glas abholen.
        var jar=V.S.Lots.Single(l=>l.K=="pflaumenmus");  // ↳ Ermittelt jar für PlumKitchenChecks.
        Must(jar.Cultivar==variety&&jar.Q==Math.Min(2,crop.Q+1)&&jar.Until==V.F.Day+29,"Sorte, Güte und Haltbarkeit beim Abholen");  // ↳ Prüft „Sorte, Güte und Haltbarkeit beim Abholen“.
        Open("");  // ↳ Verlässt die Küche nach der zweiten Nacht.
        Godot.GD.Print("OK OBSTERNTE · Zwetschgen pflücken, über Obsternte als Pflaumenmus einplanen, kochen, zwischen beiden Nächten laden und das richtige Glas abholen");  // ↳ Protokolliert den bestandenen Abschnitt der Spielprobe.
    }  // ↳ Ende von PlumKitchenChecks
}  // ↳ Ende von PlumKitchenChecks
