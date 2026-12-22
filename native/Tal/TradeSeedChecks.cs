using Godot;  // ↳ Importiert Godot
using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Handelssorten im Spiel (BP-036.04): Zwei gekaufte Sorten kommen in die Saatgutbank und gelten für die nächste
// Aussaat. Die Kulturwahl zeigt die Tomate mit ihrer Sorte, die Sortenseite nennt die Grenzen bei Name, Auslese
// und Kreuzung, ohne den Hof zu verändern. Danach nennen Saatplan und Beetinspektor die gesäte Sorte.
public partial class Main  // ↳ Ergänzt die Klasse Main
{  // ↳ Beginn von Main
    IEnumerable<int> TradeSeedChecks(){  // ↳ Wird aus der Inhaltsprobe aufgerufen.
        phase="Handelssorten";  // ↳ Nennt den Abschnitt bei einem Fehler.
        var farm=Valley.Create(263);farm.F.Money=2000;  // ↳ Eigener Testhof mit genug Geld für beide Sorten.
        LoadWorld(farm);Open("");yield return 0;  // ↳ Übergibt den Hof an das laufende Spiel.
        const string saxa="sort.saxa",harz="sort.harzfeuerf1";  // ↳ Eine samenfeste Buschbohne und eine F1-Tomate.
        Must(V.Checkout(V.QuoteBasket([new(saxa,6),new(harz,2)])).Ok&&V.CollectGoods().Ok,"Zwei Sorten kaufen");Drain();  // ↳ Dieselbe Kasse und Abholung wie im Fachmarktfenster.
        var bean=V.VarietyLine(saxa)!;var tomato=V.VarietyLine(harz)!;  // ↳ Die Lieferung legt je Sorte eine Linie an, die folgende Prüfung schließt fehlende Linien aus.
        Must(V.PendingPurchase==null&&bean is {Seeds:6}&&tomato is {Seeds:2}&&V.ChosenSeed("bean")==bean.Id&&V.ChosenSeed("tomato")==tomato.Id,  // ↳ Ohne frühere Wahl gilt die gekaufte Sorte.
            "Sorten geliefert und für die Aussaat gewählt");  // ↳ Meldet den Prüfschritt.
        byte[] before=ValleyStore.Encode(V);  // ↳ Die Saatgutbank ist nur eine Ansicht.
        Ui.OpenSeedBank("bean",bean.Id);yield return 0;yield return 0;  // ↳ Öffnet die Bohne an ihrer Sorte.
        var crops=Ui.Widget<OptionButton>("seedbank.crop");  // ↳ Die echte Kulturwahl der Saatgutbank.
        int index=Enumerable.Range(0,crops.ItemCount).FirstOrDefault(i=>crops.GetItemText(i).StartsWith("Tomate",StringComparison.Ordinal),-1);  // ↳ Sucht die Tomate.
        Must(Panel=="seedbank"&&Ui.SeedBankView is {Crop:"bean"} view&&view.Line==bean.Id&&Ui.HasAction("Saatposten "+bean.Id)&&  // ↳ Die Bohne zeigt ihre Sorte.
            index>=0&&crops.GetItemText(index).EndsWith("1 Sorte",StringComparison.Ordinal),"Saxa in der Saatgutbank, Tomate mit Sorte in der Kulturwahl");  // ↳ Die Tomate erscheint erst mit gelieferter Sorte.
        Must(Ui.BlockReason("Sorte benennen").Contains("trägt ihren Namen aus dem Handel")&&Ui.ControlTip("Saat wählen").Contains("weiterer Klick"),  // ↳ Name aus dem Handel, Wahl lässt sich aufheben.
            "Sortenname aus dem Handel und aufhebbare Wahl");  // ↳ Meldet den Prüfschritt.
        crops.Select(index);crops.EmitSignal(OptionButton.SignalName.ItemSelected,(long)index);yield return 0;yield return 0;  // ↳ Wechselt wie mit der Maus zur Tomate.
        Must(Ui.SeedBankView is {Crop:"tomato",Line:0}&&Ui.HasAction("Saatposten 0")&&Ui.HasAction("Saatposten "+tomato.Id),"Tomate mit Handelssaat und Sorte");  // ↳ Beide Saatposten der Kultur.
        Hit("Saatposten "+tomato.Id);yield return 0;  // ↳ Wählt die Sorte in der Liste.
        Must(Ui.SeedBankView.Line==tomato.Id&&Ui.SeedBankCaption=="ERBANLAGEN   ·   AUS DEM HANDEL"&&Ui.SeedBankCaptionFits&&!Ui.HasAction("Auslese Ertrag"),  // ↳ Ohne Saatgewinnung keine Auslese.
            "F1-Tomate ohne Auslese");  // ↳ Meldet den Prüfschritt.
        Hit("Zucht Kreuzen");yield return 0;  // ↳ Öffnet den Reiter Kreuzen.
        Must(Ui.BlockReason("Kreuzen").Contains("lässt sich noch nicht züchten"),"Tomate ohne Kreuzung");  // ↳ Derselbe Grund wie im Kern.
        Must(before.SequenceEqual(ValleyStore.Encode(V)),"Saatgutbank ändert den Hof nicht");  // ↳ Verlangt einen unveränderten Spielstand.
        Hit("Zur Aussaat");yield return 0;yield return 0;  // ↳ Wechselt aus der Saatgutbank zur Aussaat der Tomate.
        Must(Panel=="seeds"&&Tool=="sow"&&Crop=="tomato"&&Ui.ControlTip("Saatgutbank").StartsWith("Mit diesem Saatposten",StringComparison.Ordinal),  // ↳ Der Saatplan zeigt den gewählten Posten statt nur der Saatmenge.
            "Saatplan der Tomate mit gewählter Sorte");  // ↳ Meldet den Prüfschritt.
        Must(V.Order("hoe",new(0,0)).Ok,"Beet für die Sorte");Drain();  // ↳ Ein freies Beet auf dem Testhof.
        Must(V.Order("sow",new(0,0),"tomato").Ok,"Harzfeuer F1 säen");Drain();  // ↳ Dieselbe Aussaat wie mit dem Werkzeug.
        var bed=V.F.Tiles.Single();  // ↳ Das eben gesäte Beet.
        Must(V.StrainOf(bed).Variety==harz,"Beet trägt die Sorte");  // ↳ Die Aussaat nimmt die gewählte Sorte.
        Inspect(bed.Id,false);yield return 0;yield return 0;  // ↳ Öffnet den Beetinspektor.
        Must(Ui.HasAction("Zuchtbuch")&&!Ui.Shows("Kreuzung planen"),"Beetinspektor nennt die Sorte ohne Kreuzung");  // ↳ Der Weg zur Saatgutbank ohne Zuchtangebot.
        // Fachmarktliste (BP-105.05): Jede Sorte steht mit Kultur in der ersten und Sortennamen in der zweiten Zeile.
        // Die Kultur passt in ihrem Grad, der Sortenname spätestens im kleinsten Grad 13, also ohne „…“.
        int sorts=0;  // ↳ Zahl der geprüften Sorten.
        foreach(var item in Valley.RangeGoods.Values.Where(i=>Valley.IsTradeVariety(i.Key))){  // ↳ Jede kaufbare Sorte des Sortiments.
            var (name,note)=Hud.StoreRowLines(item);sorts++;  // ↳ Dieselben Zeilen wie in der Artikelliste.
            Must(!name.Contains('„')&&note.StartsWith('„')&&Ui.TextWidth(name,16,true)<=Hud.StoreNameWidth&&Ui.TextWidth(note,13)<=Hud.StoreNameWidth,  // ↳ Kultur oben, Sorte darunter, beide ungekürzt.
                $"Sorte in der Fachmarktliste · {name} / {note}");  // ↳ Nennt die Zeile, die nicht passt.
        }  // ↳ Ende der Sorten.
        GD.Print("OK HANDELSSORTEN 3D · Saxa und Harzfeuer F1 geliefert und für die Aussaat gewählt, Tomate mit Sorte in der Kulturwahl, Sortenname aus dem Handel, ohne Auslese und Kreuzung, Hof unverändert · Saatplan und Beetinspektor nennen die Sorte"+  // ↳ Meldet die geprüften Bedienwege.
            $" · {sorts} Sorten mit Kultur und Sortennamen ungekürzt in der Fachmarktliste");  // ↳ Zahl der Sorten in der Fachmarktliste.
    }  // ↳ Ende von TradeSeedChecks
}  // ↳ Ende von Main
