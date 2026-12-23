using Godot;  // ↳ Importiert Godot
using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Main  // ↳ Definiert die Klasse Main
{  // ↳ Beginn von Main
    // Warum-Fragen zum Betrieb im Hofbuch (BP-091.08). Geprüft werden der Reiter Betrieb unter Ursachen, jede der
    // acht Fragen mit derselben Antwort wie Valley.AskFarm, der Zeitraum der Ergebnisfrage, die Auswahl einer Ware,
    // die Wahl einer Zeile, der Sprung ins Ergebnis, in den Handel, ins Haushaltsbuch, in die Vorräte und in die
    // Kühltechnik mit „Zurück zur Frage“ zu Frage, Auswahl, Zeitraum und Zeile, der Sprung zur Zuständigkeit einer
    // Person, die gemerkte Frage beim nächsten Öffnen, ein unveränderter Spielstand, die Wege zu Beet, Gießkanne und
    // Wohnhaus und die Regeln für Bedienelemente.
    IEnumerable<int> QuestionChecks(){  // ↳ Definiert QuestionChecks mit Rückgabetyp IEnumerable<int>
        phase="Warum-Fragen";  // ↳ Name des Abschnitts in Fehlermeldungen.
        LoadWorld(Valley.Create(264));V.F.Money=400;Open("");yield return 0;  // ↳ Frischer Hof mit Geld für Saat und Lohn.
        Must(V.SaveMorningSettings(V.MorningSettings with{Water=CareWater.Bedarf}).Ok,"Pflegeplan mit Gießen");  // ↳ Gießen ist erwünscht.
        int bed=0;  // ↳ Das Radieschenbeet der Probe.
        for(int z=0;z<=12&&bed==0;z+=2)for(int x=-2;x<=12&&bed==0;x+=2){  // ↳ Sucht ein freies Feld im Raster.
            var c=new Cell(x,z);  // ↳ Mögliches Feld.
            if(!V.Order("hoe",c).Ok)continue;  // ↳ Belegte Felder überspringen.
            for(int i=0;V.Busy&&i<4000;i++)V.Advance(.4);  // ↳ Wartet das Hacken ab.
            var sow=V.Order("sow",c,"radish");  // ↳ Sät Radieschen.
            Must(sow.Ok,"Aussaat: "+sow.Message);  // ↳ Die Saat liegt bereit.
            for(int i=0;V.Busy&&i<4000;i++)V.Advance(.4);  // ↳ Wartet die Aussaat ab.
            bed=V.At(c)!.Id;  // ↳ Merkt das Beet.
        }  // ↳ Ende von Zählschleife
        Must(bed>0,"Ein Beet");  // ↳ Ohne Beet gäbe es keine Arbeit und keinen Wasserbedarf.
        // Tomke ist im Dienst, aber für nichts zuständig. Das trockene Beet wartet aufs Gießen.
        Must(V.Engage("tomke",Contract.Vollzeit).Ok&&V.SetDuties("tomke",0,true).Ok,"Tomke ohne Zuständigkeit");  // ↳ Zunächst für nichts zuständig.
        var tomke=V.Crew.First(w=>w.Key=="tomke");  // ↳ Die Person der Probe.
        for(int i=0;i<400&&!(tomke.OnDuty&&tomke.Body.Jobs.Count==0&&tomke.Body.Next==null);i++)V.Advance(10/Valley.ClockRate);  // ↳ Bis zum Dienstbeginn in Schritten von zehn Spielminuten.
        Must(tomke.OnDuty&&tomke.Body.Jobs.Count==0&&tomke.Body.Next==null,"Tomke im Dienst ohne Arbeit");  // ↳ Steht still.
        V.F.Find(bed)!.Soil.Moisture=5;  // ↳ Das Beet braucht Wasser.
        // Zwei Waren im Lager, damit die Preisfrage eine Auswahl hat.
        foreach(var (k,n) in new[]{("radish",3),("carrot",2)})for(int i=0;i<n;i++){  // ↳ Je Stück eine Charge in Güte 1, wie bei einer Ernte.
            (V.F.Free(true)>0?V.F.Bag:V.F.House)[k][1]++;V.S.Lots.Add(new(V.F.Next++,k,1,1,V.F.Day,V.F.Day+Valley.ShelfLife(k)-1));  // ↳ Erst der Korb, dann das Haus.
        }  // ↳ Ende von Schleife über die Waren
        Open("");yield return 0;  // ↳ Schließt eine Morgenrunde, falls der Dienst am nächsten Tag begann.

        Ui.OpenOverview();yield return 0;yield return 0;  // ↳ Hofbuch, Übersicht.
        Hit("Übersicht Ursachen");yield return 0;  // ↳ Weg über die Übersicht.
        Must(Panel=="ledger"&&Ui.ReviewTab==Hud.CausesTab&&Ui.QuestionView.Mode==0,"Ursachen beginnen bei den Beeten");  // ↳ Der gewohnte Reiter bleibt der erste.
        V.FlushNotes();var before=ValleyStore.Encode(V);  // ↳ Spielstand vor den Fragen.
        Hit("Ursachen Betrieb");yield return 0;  // ↳ Reiter Betrieb.
        Must(Ui.QuestionView.Mode==1&&Ui.QuestionView.Key=="result"&&Ui.QuestionView.Span==7,"Betrieb beginnt beim Ergebnis der letzten sieben Tage");  // ↳ Erste Frage und Zeitraum.
        Must(Ui.ContextKey=="ursachen"&&Ui.ContextTip=="Wähle links eine Frage und rechts eine ihrer Ursachen, darunter steht der Rat dazu","Kurzhilfe der Warum-Fragen · "+Ui.ContextTip);  // ↳ Unter „Betrieb“ der Schritt dort statt der Beete (BP-136.01).
        int regions=Ui.AuditPremium(),shown=0;  // ↳ Bedienflächen und geprüfte Antworten.
        var titles=V.FarmQuestions(7).Select(q=>(q.Key,q.Title)).ToList();  // ↳ Alle Fragen der Liste.
        Must(titles.Select(t=>t.Key).SequenceEqual(Valley.FarmQuestionKeys),"Acht Fragen in fester Reihenfolge");  // ↳ Jede Frage genau einmal.
        foreach(var (key,title) in titles){  // ↳ Jede Frage einmal wählen.
            Must(Ui.HasAction("Frage "+title),"Frage in der Liste: "+title);  // ↳ Zeile vorhanden.
            Hit("Frage "+title);yield return 0;  // ↳ Wählt die Frage.
            var q=Ui.ShownQuestion;  // ↳ Die gezeichnete Antwort.
            Must(q!=null&&q.Key==key&&Ui.QuestionView.Key==key&&Said(q)==Said(V.AskFarm(key,q.Subject,7))&&q.Balanced,$"{title} wie im Kern");  // ↳ Dieselbe Rechnung, auf den Cent.
            Must(Ui.HasAction("Frage zeigen")&&q!.Parts.Count==Enumerable.Range(1,7).Count(i=>Ui.HasAction($"Ursache {i}")),$"{title}: Verweis und Zeilen");  // ↳ Jede Zeile ist wählbar.
            regions+=Ui.AuditPremium();shown++;  // ↳ Nichts überlappt oder ragt hinaus.
        }  // ↳ Ende von Schleife über titles

        // Ergebnis über 28 Tage, Sprung ins Ergebnis und zurück.
        Hit("Frage Ergebnis");yield return 0;  // ↳ Wählt das Ergebnis.
        Hit("Frage 28 Tage");yield return 0;  // ↳ Längerer Zeitraum.
        Must(Ui.QuestionView.Span==28&&Ui.ShownQuestion?.Total==V.Earnings(28).Result&&Said(Ui.ShownQuestion)==Said(V.AskFarm("result","",28)),"Ergebnis über 28 Tage");  // ↳ Dieselbe Rechnung wie im Ergebnis.
        Hit("Frage zeigen");yield return 0;yield return 0;  // ↳ Öffnet das Ergebnis.
        Must(Panel=="ledger"&&Ui.ReviewTab==Hud.EnterpriseTab&&Ui.EnterpriseView.Tab==1&&Ui.EnterpriseView.Span==28&&Ui.HasAction("Zurück zur Frage"),"Ergebnis im selben Zeitraum");  // ↳ Ergebnisseite mit Rückweg.
        Hit("Zurück zur Frage");yield return 0;  // ↳ Rückweg.
        Must(Panel=="ledger"&&Ui.ReviewTab==Hud.CausesTab&&Ui.QuestionView==(1,"result","",28,0),"Zurück zur Ergebnisfrage");  // ↳ Frage und Zeitraum wie vorher.

        // Warenwert der zweiten Ware, zweite Zeile, Sprung in den Handel und zurück.
        Hit("Frage Warenwert");yield return 0;  // ↳ Wählt den Warenwert.
        var price=Ui.ShownQuestion!;  // ↳ Antwort zur ersten Ware.
        Must(price.Subjects.Count==2&&Ui.QuestionView.Subject==price.Subjects[0],"Zwei Waren zur Auswahl: "+string.Join(", ",price.Subjects));  // ↳ Radieschen und Möhren.
        Hit("Frage nächste Auswahl");yield return 0;  // ↳ Zweite Ware.
        string good=price.Subjects[1];  // ↳ Schlüssel der zweiten Ware.
        Must(Ui.QuestionView.Subject==good&&Said(Ui.ShownQuestion)==Said(V.AskFarm("price",good,28))&&Ui.ShownQuestion!.Total==V.Game.Price(good.Split('/')[0],int.Parse(good.Split('/')[1])),"Preis der zweiten Ware");  // ↳ Preis wie im Handel.
        int line=Math.Min(1,Ui.ShownQuestion!.Parts.Count-1);  // ↳ Zweite Zeile, falls vorhanden.
        Hit($"Ursache {line+1}");yield return 0;  // ↳ Wählt die Zeile.
        Must(Ui.QuestionView.Part==line,"Zeile gewählt");  // ↳ Die Auswahl gilt.
        regions+=Ui.AuditPremium();  // ↳ Mit gewählter Zeile.
        Hit("Frage zeigen");yield return 0;  // ↳ Öffnet den Handel.
        Must(Panel=="shop"&&Ui.ShopPick==(good.Split('/')[0],int.Parse(good.Split('/')[1]))&&Ui.HasAction("Zurück zur Frage"),"Handel mit derselben Ware");  // ↳ Ware und Güte gewählt.
        Hit("Zurück zur Frage");yield return 0;  // ↳ Rückweg.
        Must(Panel=="ledger"&&Ui.QuestionView==(1,"price",good,28,line),"Zurück zu Ware und Zeile");  // ↳ Frage, Auswahl, Zeitraum und Zeile wie vorher.

        // Lager und Kühlstrom öffnen Vorräte und Kühltechnik und führen ebenso zurück.
        // Kundschaft: vier Haushalte wie im Haushaltsbuch. Die zweite Zeile führt zu ihrem Haus und in ihr Haushaltsbuch mit
        // dem Wochenvergleich, „Zurück zur Frage“ zur selben Zeile.
        Hit("Frage Kundschaft");yield return 0;  // ↳ Wählt die Kundschaft.
        var guests=Ui.ShownQuestion!;  // ↳ Antwort zu den Haushalten.
        Must(guests.Key=="customers"&&guests.Parts.Count==4&&Said(guests)==Said(V.AskFarm("customers")),"Kundschaft wie im Kern: "+guests.Answer);  // ↳ Vier Haushalte, dieselbe Rechnung.
        Hit("Ursache 2");yield return 0;  // ↳ Zweiter Haushalt.
        int home=V.By(guests.Parts[1].Site)!.Owner;  // ↳ Sein Haushalt.
        Must(Ui.HasAction("Frage Ort")&&home is >=2 and <=5,"Weg zum Haus des Haushalts");  // ↳ Die Zeile führt zum Haus.
        Hit("Frage zeigen");yield return 0;yield return 0;  // ↳ Öffnet das Haushaltsbuch.
        Must(Ui.BudgetView.Open&&Ui.BudgetView.Household==home&&Ui.ShownBudget==V.CompareBudget(home)&&Ui.HasAction("Zurück zur Frage"),"Haushaltsbuch im Wochenvergleich mit Rückweg");  // ↳ Derselbe Haushalt, dieselben zwei Wochen.
        regions+=Ui.AuditPremium();  // ↳ Der Rückweg überlagert nichts.
        Hit("Zurück zur Frage");yield return 0;  // ↳ Rückweg.
        Must(Panel=="ledger"&&Ui.ReviewTab==Hud.CausesTab&&Ui.QuestionView.Key=="customers"&&Ui.QuestionView.Part==1,"Zurück zur Kundschaft und ihrer Zeile");  // ↳ Frage und Zeile wie vorher.

        foreach(var (title,key,panel) in new[]{("Lager","store","shop"),("Kühlstrom","energy","freight")}){  // ↳ Zwei weitere Ziele mit Rückweg.
            Hit("Frage "+title);yield return 0;  // ↳ Wählt die Frage.
            Hit("Frage zeigen");yield return 0;  // ↳ Öffnet den Bereich.
            Must(Panel==panel&&Ui.HasAction("Zurück zur Frage"),title+" mit Rückweg");  // ↳ Ziel und Rückweg.
            regions+=Ui.AuditPremium();  // ↳ Der Rückweg überlagert nichts.
            Hit("Zurück zur Frage");yield return 0;  // ↳ Rückweg.
            Must(Panel=="ledger"&&Ui.ReviewTab==Hud.CausesTab&&Ui.QuestionView.Key==key,"Zurück zur Frage "+title);  // ↳ Dieselbe Frage.
        }  // ↳ Ende von Schleife über die Ziele

        // Personal: Tomke steht still, weil sie für nichts zuständig ist. Die Zeile führt zu ihr und zum Beet.
        Hit("Frage Personal");yield return 0;  // ↳ Wählt das Personal.
        var staff=Ui.ShownQuestion!;  // ↳ Antwort zu Tomke.
        Must(staff.Subject=="tomke"&&staff.Target=="staff"&&staff.Parts.Count>0&&staff.Parts[0].Label.StartsWith("Nicht zuständig: ",StringComparison.Ordinal)&&staff.Parts[0].Site==bed,"Tomke ohne Zuständigkeit: "+staff.Answer);  // ↳ Grund aus der Zuteilung mit dem Beet.
        Hit("Ursache 1");yield return 0;  // ↳ Wählt den Grund.
        Must(Ui.HasAction("Frage Ort"),"Weg zum Beet");  // ↳ Sprung zum Ort steht bereit.
        regions+=Ui.AuditPremium();  // ↳ Mit dem Weg zum Ort.
        Hit("Frage zeigen");yield return 0;  // ↳ Öffnet die Person.
        Must(Panel=="staff"&&Ui.StaffView.Tab==0&&Ui.StaffView.Person=="tomke"&&Ui.HasAction("Selbstständig"),"Zuständigkeit von Tomke");  // ↳ Team, Bereich Zuständigkeit.
        Ui.OpenCauses();yield return 0;  // ↳ Ursachen von anderswo öffnen.
        Must(Ui.QuestionView.Mode==0,"Ursachen öffnen bei den Beeten");  // ↳ Der gewohnte Weg bleibt.
        Hit("Ursachen Betrieb");yield return 0;  // ↳ Zurück zum Betrieb.
        Must(Ui.QuestionView.Key=="staff"&&Ui.QuestionView.Subject=="tomke"&&Ui.QuestionView.Span==28,"Gemerkte Frage");  // ↳ Frage, Person und Zeitraum bleiben.
        V.FlushNotes();  // ↳ Hinweise wie vor dem ersten Abzug.
        Must(ValleyStore.Encode(V).SequenceEqual(before),"Fragen und Sprünge ändern nichts am Hof");  // ↳ Die Seite zeigt nur.

        // Zum Schluss die Wege, nach denen die Zeit wieder läuft.
        int site=Ui.ShownQuestion!.Parts[Ui.QuestionView.Part].Site;  // ↳ Beet der gewählten Zeile.
        Hit("Frage Ort");yield return 0;  // ↳ Zeigt den Ort.
        Must(Panel=="info"&&Selected==site&&site==bed,"Beet in der Hofansicht");  // ↳ Angaben zum Beet.
        Ui.OpenQuestions("water");yield return 0;  // ↳ Wasserfrage direkt öffnen.
        Must(Ui.ShownQuestion?.Key=="water"&&Ui.ShownQuestion.Parts.Any(p=>p.Site==bed),"Beet mit Wasserbedarf");  // ↳ Das trockene Beet steht in der Antwort.
        Hit("Frage zeigen");yield return 0;  // ↳ Gießkanne.
        Must(Panel=="waterplan"&&Tool=="water","Gießkanne gewählt");  // ↳ Werkzeug in der Hofansicht.
        Open("");yield return 0;  // ↳ Schließt die Ansicht.
        Ui.OpenQuestions("customers");yield return 0;  // ↳ Kundschaft direkt öffnen.
        Hit("Ursache 2");yield return 0;  // ↳ Zweiter Haushalt.
        int house=Ui.ShownQuestion!.Parts[1].Site;  // ↳ Sein Wohnhaus aus der Antwort.
        Hit("Frage Ort");yield return 0;  // ↳ Zeigt das Haus.
        Must(Panel=="info"&&Selected==house&&V.By(house)?.Kind is "house" or "inn","Haus des Haushalts in der Hofansicht");  // ↳ Angaben zum Wohnhaus.
        Open("");yield return 0;  // ↳ Schließt die Angaben.
        GD.Print($"OK WARUM IM HOFBUCH · Reiter Betrieb unter Ursachen mit eigener Kurzhilfe · {shown} Fragen wie im Kern · Ergebnis über 28 Tage mit Sprung ins Ergebnis und Rückweg · zweite Ware und Zeile mit Sprung in den Handel und Rückweg · Haushalt der Kundschaft mit Sprung ins Haushaltsbuch und Rückweg · Vorräte und Kühltechnik mit Rückweg · Tomke ohne Zuständigkeit mit Sprung zur Person · gemerkte Frage · Spielstand unverändert · Beet, Gießkanne und Haus · {regions} Bedienflächen geprüft");  // ↳ Ergebnis der Probe.
    }  // ↳ Ende von QuestionChecks
    // Vergleichbarer Text einer Antwort mit allen Zahlen.
    static string Said(FarmQuestion? q)=>q==null?"":$"{q.Key}|{q.Title}|{q.Ask}|{q.Answer}|{q.Value}|{q.Fix}|{q.StartLabel}|{q.Start}|{q.TotalLabel}|{q.Total}|{q.Subject}|{q.Target}|"+  // ↳ Kopf der Antwort.
        string.Join(";",q.Parts.Select(p=>$"{p.Label}={p.Amount}@{p.Site}/{p.Person}:"+string.Join(",",p.Detail.Select(d=>$"{d.Label}={d.Amount}"))));  // ↳ Jede Zeile mit Detail.
}  // ↳ Ende von Main
