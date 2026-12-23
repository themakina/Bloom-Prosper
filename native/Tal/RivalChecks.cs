using Godot;  // ↳ Nutzt das Suchfeld von Godot.
using Bloom;  // ↳ Nutzt Ergebnisse und Geldbeträge des Kerns.
namespace Tal;  // ↳ Ordnet die Probe dem Tal zu.

public partial class Main  // ↳ Ergänzt die Clientproben um die Nachbarhöfe am Markt.
{  // ↳ Beginn von Main
    // Nachbarhöfe am Markt (BP-086.02). Geprüft werden auf einem neuen Hof der Gründungstag mit dem Hinweis auf den ersten
    // Morgen, der Verweis aus der Börse, die drei Karten mit Kasse, Ausrichtung, Feld oder Lager und Preiswirkung, die Breite
    // aller Zeilen für jede Ware der drei Sortimente, das Anhalten und Zulassen im Fenster, die Rückwege zur Börse und zum
    // Talboten, die Hofsuche, ein bestehender Hof ohne Börse und die Regeln für Bedienelemente. Ansehen ändert nichts.
    // BP-086.03: Reaktion oder Kredit, Betriebszahlen und dein Marktanteil kommen aus dem Kern und passen in jeder Form.
    // Nach einem Einkauf am Hoftor nennen Haushalte, Haushaltsbuch mit Wochenvergleich und das Hofbuch „Kundschaft“ die
    // Nachbarhöfe, jede Zeile ungekürzt.
    IEnumerable<int> RivalChecks(){  // ↳ Liefert die Bildschritte der Probe.
        phase="Nachbarhöfe am Markt";  // ↳ Benennt Fehlermeldungen dieser Probe.
        LoadWorld(Valley.NewFarm(263));Open("rivals");yield return 0;yield return 0;  // ↳ Ein neuer Hof beginnt mit Börse und Nachbarhöfen.
        int issues=Ui.FaceIssues.Count;  // ↳ Befunde der Bedienregeln vor dieser Probe.
        const float span=347;  // ↳ Breite der Seitenkarte wie Span im Fenster.
        void Fits(string text,int size,float width,string where)=>  // ↳ Misst einen Text in der Schrift des Fensters.
            Must(Ui.MarketWidth(text,size)<=width,$"Text passt nicht · {where} · {text}");  // ↳ Nennt Ort und Text.
        Must(Panel=="rivals"&&V.RivalsOn&&V.Neighbours.Count==0&&Hud.RivalState(V)=="Die Nachbarhöfe beginnen morgen früh."&&  // ↳ Gründungstag.
            Ui.HasAction("Nachbarhöfe anhalten")&&Ui.HasAction("Zur Börse")&&Ui.HasAction("Zum Talboten"),"Gründungstag mit Hinweis auf den ersten Morgen");  // ↳ Schalter und Rückwege.
        int regions=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Trefferflächen ohne Überlagerung, Beschriftung ungekürzt.
        Open("");yield return 0;  // ↳ Schließt das Fenster.
        int nights=0;  // ↳ Nächte bis zu Lieferungen und einer angekündigten Partie mit Preiswirkung.
        while(nights<40&&(V.Neighbours.Sum(f=>f.Deliveries)<2||!V.RivalArrivals().Any(a=>a.Change<0))){Must(Act(V.Finish()),"Tagesabschluss");nights++;yield return 0;}  // ↳ Wie im Spiel, ohne eigenen Zug.
        Must(V.Neighbours.Count==3&&V.Neighbours.Sum(f=>f.Deliveries)>=2&&V.RivalArrivals().Any(a=>a.Change<0),"Betriebe mit Verkäufen und angekündigter Partie");  // ↳ Ausgangsstand für das Fenster.
        var untouched=ValleyStore.Encode(V);  // ↳ Spielstand vor dem Ansehen.

        // Börse: unten der Verweis zu den Nachbarhöfen neben dem Rückweg zum Talboten.
        Open("boerse");yield return 0;yield return 0;  // ↳ Öffnet die Börse.
        Must(Panel=="boerse"&&Ui.HasAction("Nachbarhöfe")&&Ui.HasAction("Zum Talboten"),"Börse mit Verweis zu den Nachbarhöfen");  // ↳ Unten der Weg zu den Nachbarhöfen, oben im Kopf der Rückweg zum Talboten.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Die geteilte Zeile ohne Überlagerung.
        Hit("Nachbarhöfe");yield return 0;yield return 0;  // ↳ Folgt dem Verweis.
        Must(Panel=="rivals"&&Ui.HasAction("Nachbarhöfe anhalten")&&!Ui.HasAction("Nachbarhöfe zulassen"),"Verweis öffnet die Nachbarhöfe mit Schalter");  // ↳ Fenster offen.
        // Karten: jede Zeile stammt aus dem Kern und passt in ihre Spalte.
        int effects=0;  // ↳ Karten mit Preiswirkung.
        foreach(var farm in V.Neighbours){  // ↳ Jeder Betrieb.
            var card=Hud.RivalCard(V,farm);var arrival=V.RivalArrivals().FirstOrDefault(a=>a.Farm==farm.Id);  // ↳ Karte und Ankündigung.
            Must(card.Name==Valley.EstateName(farm.Id)&&card.Field==V.RivalField(farm)&&card.Strategy==Valley.RivalPlan(farm)&&card.Business==V.RivalBusiness(farm)&&  // ↳ Name, Feld, Ausrichtung und Betriebszahlen aus dem Kern.
                card.Cash==$"Kasse {Euro.Show(Valley.RivalCash(farm))}"&&card.Effect==(arrival==null?V.RivalSale(farm):Hud.RivalEffectLine(arrival)),$"Karte {card.Name}");  // ↳ Kasse und Wirkung aus dem Kern.
            if(arrival is {Change:<0})effects++;  // ↳ Zählt sinkende Preise.
            Must(Ui.RivalNameWidth(card.Name)<=span-Hud.RivalCash,"Text passt nicht · Name · "+card.Name);Fits(card.Cash,15,Hud.RivalCash,"Kasse");Fits(card.Strategy,Ui.RivalSize(card.Strategy,14),span,"Ausrichtung");  // ↳ Kopf der Karte.
            Fits(card.Field,Ui.RivalSize(card.Field,15),span,"Feld");Fits(card.Effect,Ui.RivalSize(card.Effect,14),span,"Wirkung");  // ↳ Feld und Wirkung.
            Fits(card.Business,Ui.RivalSize(card.Business,14),span,"Betrieb");  // ↳ Felder, Erntehilfen, Anteil und Vorwoche.
        }  // ↳ Ende der Betriebe
        Fits($"Kasse {Euro.Show(99_999.99m)}",15,Hud.RivalCash,"Größte Kasse");  // ↳ Auch nach vielen Jahren.
        // Jede Ware der drei Sortimente in jeder Zeilenform, mit den längsten Zahlen.
        int lines=0;  // ↳ Geprüfte Zeilen.
        for(int id=0;id<3;id++)foreach(var k in Valley.RivalCrops(id)){  // ↳ Jede Ware jedes Betriebs.
            var plan=new NeighbourFarm{Id=id,Plan=new FarmPlan(k,1,999,5){Opening=1m}};  // ↳ Feld mit Angebot.
            var stock=new NeighbourFarm{Id=id,Answer=new FarmOffer(k,999,999,5,1m,499.99m,1m,1)};  // ↳ Lager mit höchster Preisgrenze.
            var sold=new NeighbourFarm{Id=id,Deliveries=1,Last=k,LastDay=999,Book=new(){Sales=[new RegionalSale(id,k,999,5,2_499.99m,true,0,1m,0,0)]}};  // ↳ Letzter Verkauf mit höchstem Erlös.
            Must(V.RivalField(stock).StartsWith("Lager",StringComparison.Ordinal)&&V.RivalField(plan).Contains("Angebot an Tag 999"),"Zeilenformen "+k);  // ↳ Richtige Form.
            string field=V.RivalField(plan),stored=V.RivalField(stock),sale=V.RivalSale(sold),effect=Hud.RivalEffectLine(new(id,k,999,5,false,499.99m,0.01m));  // ↳ Längste Formen.
            Fits(field,Ui.RivalSize(field,15),span,"Feld");Fits(stored,Ui.RivalSize(stored,15),span,"Lager");Fits(sale,Ui.RivalSize(sale,14),span,"Verkauf");  // ↳ Feld, Lager und Verkauf.
            Fits(effect,Ui.RivalSize(effect,14),span,"Wirkung");  // ↳ Größte Preiswirkung.
            var stance=new NeighbourFarm{Id=id,Firm=new(){Stance=id switch{0=>RivalStance.Fight,1=>RivalStance.Niche,_=>RivalStance.Scarcity},Target=k}};  // ↳ Reaktion dieses Betriebs auf die Ware.
            string reaction=Valley.RivalPlan(stance);Fits(reaction,Ui.RivalSize(reaction,14),span,"Reaktion");  // ↳ Preiskampf, Ausweichen oder Knappheit.
            Must(reaction.Contains(Valley.Content.Goods[k].Name,StringComparison.Ordinal),"Reaktion nennt die Ware "+k);  // ↳ Die Zeile nennt die Ware.
            lines+=5;  // ↳ Fünf Zeilen je Ware.
        }  // ↳ Ende der Waren
        foreach(bool rule in new[]{true,false})Fits(Hud.RivalIntro(rule),15,span*2-60,"Einleitung");  // ↳ Einleitung in zwei Zeilen.
        foreach(string state in Hud.RivalStates)Must(Ui.TextWidth(state,17,true)<=span,$"Stand passt nicht in eine Zeile · {state} · {Ui.TextWidth(state,17,true):0} Punkte");  // ↳ Jeder Stand in der Titelschrift, in der T ihn zeichnet.
        // Betriebszahlen, Kredit und Anteil mit den größten Werten (BP-086.03).
        string[] firm=[Valley.BusinessLine(3,2,100,-9_999.99m),Valley.BusinessLine(3,2,100,9_999.99m),Valley.BusinessLine(1,0,null,null),  // ↳ Größte und kleinste Form.
            Valley.RivalPlan(new NeighbourFarm{Id=1,Firm=new(){Borrowed=RivalFirm.LoanLimit}}),V.RivalBusiness(new NeighbourFarm{Id=2})];  // ↳ Höchster Kredit und Hof ohne Betriebsbuch.
        foreach(var line in firm){Fits(line,Ui.RivalSize(line,14),span,"Betrieb");lines++;}  // ↳ Zeilen zwei und drei der Karte.
        foreach(var line in new[]{Valley.ShareLine(true,null),Valley.ShareLine(false,null),Valley.ShareLine(false,new(9999,9999,0,[0,0,0])),Valley.ShareLine(false,new(9999,9999,1,[0,0,0]))}){  // ↳ Alle Formen deines Anteils.
            Fits(line,Ui.RivalSize(line,15),span,"Anteil");lines++;}  // ↳ Eine Zeile unter den Karten.
        Must(Ui.Rows(Hud.RivalNote,span,14,true).Count<=3,"Hinweis unter den Karten in höchstens drei Zeilen");  // ↳ Platz bis zum Schalter.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Prüft das Fenster mit drei Karten.
        Open("");yield return 0;  // ↳ Schließt das Fenster.
        Must(ValleyStore.Encode(V).SequenceEqual(untouched),"Ansehen ändert den Hof nicht");  // ↳ Lesen verändert nichts.

        // Hoftor (BP-086.03): Haushalte, Haushaltsbuch und Hofbuch zeigen die Ausgaben bei Nachbarhöfen.
        int more=0;  // ↳ Weitere Nächte bis zu einem Einkauf am Hoftor in den letzten sieben Tagen.
        while(more<20&&!V.Buyers.Any(b=>V.BudgetWeek(b.Id).Rival>0)){Must(Act(V.Finish()),"Tagesabschluss bis zum Hoftor");more++;yield return 0;}  // ↳ Wie im Spiel, ohne eigenen Zug.
        var gate=V.Buyers.FirstOrDefault(b=>V.BudgetWeek(b.Id).Rival>0);  // ↳ Ein Haushalt mit Einkauf am Hoftor.
        Must(gate!=null&&V.S.Flow is {Neighbour:>0},"Einkauf am Hoftor in den letzten sieben Tagen");  // ↳ Ausgangsstand.
        untouched=ValleyStore.Encode(V);  // ↳ Stand vor dem Ansehen.
        Open("freight");yield return 0;Hit("Haushalte");yield return 0;yield return 0;  // ↳ Haushalte mit der Zeile „Dorf gesamt“.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Die Zeile mit den Stück bei Nachbarhöfen bleibt ungekürzt.
        Hit("Haushaltsbuch");yield return 0;Hit("Haushaltsbuch "+gate!.Id);yield return 0;yield return 0;  // ↳ Tagesliste des Haushalts.
        Must(Ui.BudgetView is {Open:true} book&&book.Household==gate.Id,"Haushaltsbuch von "+gate.Name);  // ↳ Seite offen.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Sechs Spalten mit „Nachbarhöfe“.
        Hit("Wochenvergleich");yield return 0;yield return 0;  // ↳ Beide Wochen.
        Must(Ui.ShownBudget==V.CompareBudget(gate.Id)&&Ui.ShownBudget is {Current.Rival:>0},"Wochenvergleich mit Ausgaben bei Nachbarhöfen");  // ↳ Zeile „Bei Nachbarhöfen“.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Engere Zeilen ohne Überlagerung.
        Hit("Tagesliste");yield return 0;  // ↳ Zurück zur Tagesliste.
        Ui.OpenQuestions("customers");yield return 0;yield return 0;  // ↳ Hofbuch „Kundschaft“.
        var asked=V.AskFarm("customers");  // ↳ Antwort des Kerns.
        Must(Ui.ShownQuestion?.Key=="customers"&&Ui.ShownQuestion.Value==asked.Value&&asked.Value.EndsWith(" Nachbarhöfe",StringComparison.Ordinal)&&  // ↳ Kurzer Stand wie im Kern.
            asked.Answer.Contains(" bei Nachbarhöfen aus",StringComparison.Ordinal),"Kundschaft nennt die Nachbarhöfe · "+asked.Value);  // ↳ Antwort mit drei Einkaufswegen.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Antwort, Rat und Grund passen.
        Open("");yield return 0;  // ↳ Schließt das Hofbuch.
        Must(ValleyStore.Encode(V).SequenceEqual(untouched),"Ansehen des Hoftors ändert den Hof nicht");  // ↳ Lesen verändert nichts.

        // Anhalten und Zulassen im Fenster. Felder, Lager und Kassen bleiben.
        Open("rivals");yield return 0;yield return 0;  // ↳ Wieder die Nachbarhöfe.
        var fields=V.Neighbours.Select(V.RivalField).ToArray();int sales=V.Neighbours.Sum(f=>f.Deliveries);  // ↳ Stand vor dem Anhalten.
        Hit("Nachbarhöfe anhalten");yield return 0;yield return 0;  // ↳ Schalter im Fenster.
        Must(Panel=="rivals"&&!V.RivalsOn&&Ui.HasAction("Nachbarhöfe zulassen")&&!Ui.HasAction("Nachbarhöfe anhalten")&&  // ↳ Nur der Schalter wechselt.
            Note.StartsWith("Nachbarhöfe angehalten",StringComparison.Ordinal),"Anhalten im Fenster");  // ↳ Meldung nennt die Folgen.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Prüft das Fenster der angehaltenen Betriebe.
        Must(Act(V.Finish()),"Nacht ohne Nachbarhöfe");yield return 0;  // ↳ Eine Nacht angehalten.
        Open("rivals");yield return 0;yield return 0;  // ↳ Das Fenster nach dem Morgen wieder öffnen.
        Must(V.Neighbours.Sum(f=>f.Deliveries)==sales&&V.Neighbours.All(f=>f.Plan==null||f.Plan.Sown<V.F.Day),"Angehalten liefert und sät niemand");  // ↳ Felder bleiben, wie sie waren.
        Hit("Nachbarhöfe zulassen");yield return 0;yield return 0;  // ↳ Wieder an den Markt.
        Must(Panel=="rivals"&&V.RivalsOn&&Ui.HasAction("Nachbarhöfe anhalten")&&Note.StartsWith("Nachbarhöfe am Markt zugelassen",StringComparison.Ordinal),"Zulassen im Fenster");  // ↳ Ab morgen früh.
        // Rückwege und Hofsuche.
        Hit("Zur Börse");yield return 0;yield return 0;  // ↳ Rückweg zur Börse.
        Must(Panel=="boerse","Rückweg zur Börse");  // ↳ Börse offen.
        Hit("Nachbarhöfe");yield return 0;yield return 0;Hit("Zum Talboten");yield return 0;yield return 0;  // ↳ Rückweg zum Talboten.
        Must(Panel=="paper","Rückweg zum Talboten");  // ↳ Talbote offen.
        Open("find");yield return 0;  // ↳ Öffnet die Hofsuche.
        var global=Ui.Widget<LineEdit>("global");  // ↳ Das Suchfeld.
        global.GrabFocus();global.Text="Konkurrenz";global.EmitSignal(LineEdit.SignalName.TextChanged,global.Text);yield return 0;  // ↳ Tippt den Suchbegriff.
        Hit("Treffer Nachbarhöfe am Markt");yield return 0;yield return 0;  // ↳ Wählt den Treffer.
        Must(Panel=="rivals","Hofsuche führt zu den Nachbarhöfen");  // ↳ Das Fenster ist offen.
        Open("");yield return 0;  // ↳ Schließt das Fenster.

        // Ein bestehender Hof ohne Börse erklärt den Weg, ohne Schalter.
        LoadWorld(Valley.Create(263));Open("rivals");yield return 0;yield return 0;  // ↳ Probenhof wie bisher.
        Must(!V.RivalsOn&&V.Tape==null&&Hud.RivalState(V)=="Ohne Börse kein Nachbarhof am Markt."&&!Ui.HasAction("Nachbarhöfe zulassen")&&!Ui.HasAction("Nachbarhöfe anhalten")&&Ui.HasAction("Zur Börse"),  // ↳ Erklärung und Rückwege.
            "Bestehender Hof ohne Börse");  // ↳ Kein Schalter ohne Börse.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Prüft das Fenster ohne Börse.
        Open("");yield return 0;  // ↳ Schließt das Fenster.
        Must(Ui.FaceIssues.Count==issues,"Bedienregeln\n"+string.Join("\n",Ui.FaceIssues));  // ↳ Keine neuen Befunde der Bedienregeln.
        GD.Print($"OK NACHBARHÖFE FENSTER · Gründungstag mit Hinweis auf den ersten Morgen · nach {nights} Nächten {sales} Verkäufe, drei Karten mit Kasse, Ausrichtung, Feld und {effects} {(effects==1?"Preiswirkung":"Preiswirkungen")} aus dem Kern, Reaktion oder Kredit, Betriebszahlen und dein Marktanteil · "+  // ↳ Meldet das Ergebnis.
            $"{lines} Zeilen für alle Waren der drei Sortimente passen · nach {more} weiteren Nächten Einkauf am Hoftor in Haushalten, Haushaltsbuch, Wochenvergleich und Kundschaft · Verweis aus der Börse, Anhalten und Zulassen im Fenster, Rückwege und Hofsuche über „Konkurrenz“ · bestehender Hof ohne Schalter, alle {Hud.RivalStates.Length} Stände in einer Zeile zu 17 Punkten · {regions} Bedienflächen ohne Überlagerung · Ansehen ohne Wirkung");  // ↳ Zählt die geprüften Flächen.
    }  // ↳ Ende von RivalChecks
}  // ↳ Ende von Main
