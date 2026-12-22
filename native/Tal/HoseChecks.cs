using Godot;  // ↳ Nutzt das Suchfeld von Godot.
using Bloom;  // ↳ Nutzt Euro und Ergebnisse des Kerns.
namespace Tal;  // ↳ Ordnet die Probe dem Tal zu.

public partial class Main  // ↳ Ergänzt die Clientproben um den Schlauchwagen.
{  // ↳ Beginn von Main
    // Schlauchwagen am Brunnen (BP-042.09). Geprüft werden der Verweis in der Brunnenkarte, das Fenster ohne Wagen mit der
    // möglichen Reichweite, der Sperrgrund ohne Geld, der Kauf mit einer Buchung, Blättern und Zeigen in der Liste, das
    // Gießen eines nahen Beets mit Füllung am Beet, Morgenrunde und Gartenrunde mit Füllungen am Schlauch, die Breite aller
    // Texte, Dauerfrost, die Hofsuche und die Regeln für Bedienelemente. Das Ansehen ohne Kauf ändert nichts.
    IEnumerable<int> HoseChecks(){  // ↳ Liefert die Bildschritte der Probe.
        phase="Schlauchwagen";  // ↳ Benennt Fehlermeldungen dieser Probe.
        LoadWorld(Valley.Create(263));Open("");yield return 0;  // ↳ Ein frischer Hof ohne Wagen.
        V.F.Money=500;  // ↳ Geld für Beete, Saat und Wagen.
        var cells=new Cell[]{new(-5,-1),new(2,8),new(-3,-12),new(-6,3),new(6,-2)};  // ↳ Nahes, fernes, verdecktes und zwei weitere Beete.
        foreach(var at in cells){Must(V.Order("hoe",at).Ok,"Beet anlegen");Drain();}  // ↳ Fünf Beete, die Liste hat zwei Seiten.
        Must(V.Buy("radish").Ok,"Saat kaufen");Drain();  // ↳ Saat für zwei Beete.
        var near=V.At(cells[0])!;var far=V.At(cells[1])!;  // ↳ Das nahe und das ferne Beet.
        foreach(var bed in new[]{near,far}){Must(V.Order("sow",bed.At,"radish").Ok,"Aussaat");Drain();}  // ↳ Beide bepflanzt.
        Open("");yield return 0;  // ↳ Ruhiger Hof.
        int issues=Ui.FaceIssues.Count;  // ↳ Befunde der Bedienregeln vor dieser Probe.
        var untouched=ValleyStore.Encode(V);  // ↳ Spielstand vor dem Ansehen.
        void Fits(string text,int size,float width,string where,bool serif=false)=>  // ↳ Misst einen Text in der Schrift des Fensters.
            Must(Ui.SkyWidth(text,size,serif)<=width,$"Text passt nicht · {where} · {text} · {Ui.SkyWidth(text,size,serif):0} px");  // ↳ Nennt Ort, Text und Breite.

        // Brunnen → Schlauchwagen. Ohne Wagen nennt das Fenster Länge und Preis und zeigt die mögliche Reichweite.
        Inspect(V.Well.Id,false);yield return 0;yield return 0;  // ↳ Die Brunnenkarte.
        Must(Ui.HasAction("Schlauchwagen")&&Ui.RoleOf("Schlauchwagen")==FaceRole.Flat,"Verweis in der Brunnenkarte");  // ↳ Ein leiser Weg in ein anderes Fenster.
        int regions=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Die Brunnenkarte mit dem neuen Verweis.
        Hit("Schlauchwagen");yield return 0;yield return 0;  // ↳ Folgt dem Verweis.
        var beds=V.HoseBeds();  // ↳ Liste des Kerns: erreichbare Beete zuerst.
        int within=beds.Count(b=>HoseCart.Within(b.Metres));  // ↳ Beete bis zehn Meter Schlauchweg.
        Must(Panel=="hose"&&beds.Count==5&&within>=1&&within<5&&beds.Any(b=>b.Id==near.Id&&HoseCart.Within(b.Metres))&&  // ↳ Nahes Beet in Reichweite.
            beds.Any(b=>b.Id==far.Id&&!HoseCart.Within(b.Metres))&&beds.All(b=>!b.Reached),"Liste ohne Wagen · "+string.Join(", ",beds.Select(b=>$"{b.Id} {b.Metres:0.0}")));  // ↳ Fernes Beet zu weit, ohne Wagen erreicht nichts.
        Must(Ui.HasAction("Zum Brunnen")&&Ui.HasAction($"Schlauch Beet {beds[0].Id}")&&Ui.HasAction($"Schlauch Beet {beds[3].Id}")&&  // ↳ Erste Seite mit vier Zeilen.
            !Ui.HasAction($"Schlauch Beet {beds[4].Id}")&&Ui.HasAction("Schlauch weitere Beete")&&Ui.Locked("Schlauch vorige Beete"),"Erste Seite der Liste");  // ↳ Weiterblättern möglich, zurück nicht.
        Must(Ui.HasAction("Schlauchwagen kaufen")&&Ui.RoleOf("Schlauchwagen kaufen")==FaceRole.Primary,"Kauf angeboten");  // ↳ Die Hauptschaltfläche ist frei.
        foreach(var bed in beds){Fits(Hud.HoseReach(bed),15,Hud.HoseReachWidth,"Schlauchweg");Fits(bed.Name,16,Hud.HoseNameWidth,"Beetname");}  // ↳ Länge und Name passen in ihre Spalten der Listenzeile.
        Fits("99,9 m · zu weit",15,Hud.HoseReachWidth,"Längster Schlauchweg");  // ↳ Auch drei Stellen passen.
        Must(Ui.HoseNoteRows is >0 and <=4,$"Erklärung vor dem Kauf in höchstens vier Zeilen · {Ui.HoseNoteRows}");  // ↳ Sie endet über dem Kopf der Liste und den Blättertasten.
        Fits("Noch kein Schlauchwagen",24,347,"Zustand",true);Fits($"{HoseCart.Length} m Schlauch am Brunnen",24,347,"Zustand",true);Fits("Heute eingefroren",24,347,"Zustand",true);  // ↳ Alle Zustände.
        Fits($"Wagen mit {HoseCart.Length} m Schlauch   ·   {Euro.Show(HoseCart.Price)}",15,347,"Preis");  // ↳ Länge und Preis.
        Fits($"9999 × am Beet gefüllt   ·   {Hud.HoseSaved(99999)} Weg gespart",15,347,"Nutzen");  // ↳ Größte Zähler.
        Fits("Dauerfrost mit -12 °C am Landhaus",15,347,"Frost");  // ↳ Kälteste Tagestemperatur in Seed 263 mit Abstand.
        Fits($"99 von 99 Beeten bis {HoseCart.Length} m",15,255,"Kopf der Liste");  // ↳ Zählt bis zu 99 Beete.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Prüft das Fenster ohne Wagen.

        // Blättern und Zeigen: Die zweite Seite zeigt das fünfte Beet. Zeigen führt die Kamera hin, das Fenster bleibt offen.
        Hit("Schlauch weitere Beete");yield return 0;yield return 0;  // ↳ Zweite Seite.
        Must(Ui.HosePage==1&&Ui.HasAction($"Schlauch Beet {beds[4].Id}")&&!Ui.HasAction($"Schlauch Beet {beds[0].Id}")&&Ui.Locked("Schlauch weitere Beete"),"Zweite Seite der Liste");  // ↳ Nur das fünfte Beet.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Prüft die zweite Seite.
        Hit($"Schlauch Beet {beds[4].Id}");yield return 0;  // ↳ Zeigt das Beet.
        Must(Panel=="hose"&&Selected==beds[4].Id,"Zeigen markiert das Beet, das Fenster bleibt offen");  // ↳ Fenster und Liste bleiben.
        Hit("Schlauch vorige Beete");yield return 0;yield return 0;  // ↳ Zurück zur ersten Seite.
        Must(Ui.HosePage==0&&Ui.HasAction($"Schlauch Beet {beds[0].Id}"),"Zurückblättern");  // ↳ Wieder die ersten vier.
        Open("");yield return 0;  // ↳ Schließt das Fenster.
        Must(V.Hose==null&&ValleyStore.Encode(V).SequenceEqual(untouched),"Ansehen ändert den Hof nicht");  // ↳ Lesen legt nichts an.

        // Ohne Geld gesperrt, mit Geld ein Kauf mit einer Buchung als Ausrüstung.
        V.F.Money=5;Open("hose");yield return 0;yield return 0;  // ↳ Zu wenig Geld.
        Must(Ui.Locked("Schlauchwagen kaufen")&&!Ui.HasAction("Schlauchwagen kaufen")&&V.HoseOffer().Reason.StartsWith("Für den Schlauchwagen fehlen",StringComparison.Ordinal),"Kauf ohne Geld gesperrt");  // ↳ Sperrgrund aus dem Kern.
        V.F.Money=500;yield return 0;yield return 0;  // ↳ Genug Geld.
        decimal kit=V.F.Log.Expense.GetValueOrDefault("Ausrüstung");  // ↳ Ausgaben für Ausrüstung vor dem Kauf.
        Hit("Schlauchwagen kaufen");yield return 0;yield return 0;  // ↳ Kauft den Wagen.
        Must(Panel=="hose"&&V.Hose is {Taps:0} cart&&cart.Since==V.F.Day&&V.F.Money==500-HoseCart.Price&&  // ↳ Wagen, Kasse einmal belastet.
            V.F.Log.Expense["Ausrüstung"]==kit+HoseCart.Price&&Note.StartsWith("Schlauchwagen am Brunnen",StringComparison.Ordinal),"Kauf über das Fenster · "+Note);  // ↳ Hauptbuch und Meldung.
        Must(!Ui.HasAction("Schlauchwagen kaufen")&&!Ui.Locked("Schlauchwagen kaufen")&&V.HoseBeds().Count(b=>b.Reached)==within&&V.HosedBed(near.Id)&&!V.HosedBed(far.Id),  // ↳ Kein zweiter Kauf, Reichweite wie angekündigt.
            "Fenster mit Wagen");  // ↳ Die Liste gilt jetzt.
        Must(Ui.HoseNoteRows is >0 and <=4,$"Erklärung mit Wagen in höchstens vier Zeilen · {Ui.HoseNoteRows}");  // ↳ Auch nach dem Kauf frei über der Liste.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Prüft das Fenster mit Wagen.

        // Gießen mit leerer Kanne: Am nahen Beet füllt die Figur die Kanne aus dem Schlauch, das ferne gießt sie über den Brunnen.
        // Morgenrunde und Gartenrunde zählen die Füllung am Schlauch und nennen sie so.
        V.F.Find(near.Id)!.Soil.SetMoisture(20);V.F.Find(far.Id)!.Soil.SetMoisture(20);V.S.Water.Can=0;  // ↳ Zwei trockene Beete, leere Kanne.
        var plan=V.PlanMorning(new(CareWater.Auffüllen),[near.Id]);  // ↳ Morgenrunde nur für das nahe Beet.
        Must(plan.Block==""&&plan.Refill>=1&&plan.Hosed==plan.Refill,$"Morgenrunde mit Schlauch · {plan.Block} · {plan.Refill}/{plan.Hosed}");  // ↳ Alle Füllungen am Schlauch.
        Fits("Am Beet aus dem Schlauch 12 l nachfüllen",16,347,"Gartenrunde");  // ↳ Hinweis am Halt der Gartenrunde.
        double walked=V.S.Distance;  // ↳ Gehmeter vor dem Gießen.
        Must(V.Order("water",near.At).Ok,"Nahes Beet gießen");  // ↳ Gießauftrag mit leerer Kanne.
        Must(GardenRun.Begin(V) is {Stops.Count:1} route&&route.Stops[0].Refills>=1&&route.Stops[0].Hosed==route.Stops[0].Refills&&route.Stops[0].Detour==0,  // ↳ Die Gartenrunde zählt die Füllung am Schlauch.
            "Gartenrunde mit Schlauch");  // ↳ Kein Umweg über den Brunnen.
        Drain();yield return 0;  // ↳ Gießt mit Füllung am Beet.
        Must(V.Hose!.Taps==1&&V.Hose.Saved>0&&V.S.Water.Need(V.F.Find(near.Id)!)==0,$"Füllung am Beet · {V.Hose.Taps} Füllungen, {V.Hose.Saved:0.0} m gespart");  // ↳ Beet versorgt, Weg gespart.
        V.S.Water.Can=0;  // ↳ Wieder leere Kanne.
        Must(V.Order("water",far.At).Ok,"Fernes Beet gießen");Drain();yield return 0;  // ↳ Gießt über den Brunnen.
        Must(V.Hose.Taps==1&&V.S.Water.Need(V.F.Find(far.Id)!)==0&&V.S.Distance>walked,"Fernes Beet über den Brunnen");  // ↳ Keine weitere Füllung am Schlauch.
        Open("hose");yield return 0;yield return 0;  // ↳ Das Fenster zeigt den Nutzen.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Prüft das Fenster mit gezählter Füllung.

        // Hofsuche: „Schlauchwagen“ führt in das Fenster.
        Open("find");yield return 0;  // ↳ Öffnet die Hofsuche.
        var global=Ui.Widget<LineEdit>("global");  // ↳ Das Suchfeld.
        global.GrabFocus();global.Text="Schlauchwagen";global.EmitSignal(LineEdit.SignalName.TextChanged,global.Text);yield return 0;  // ↳ Tippt den Suchbegriff.
        Hit("Treffer Schlauchwagen");yield return 0;yield return 0;  // ↳ Wählt den Treffer.
        Must(Panel=="hose","Hofsuche führt zum Schlauchwagen");  // ↳ Das Fenster ist offen.
        Open("");yield return 0;  // ↳ Schließt das Fenster.

        // Dauerfrost: Am ersten Tag mit höchstens 0 °C ist der Schlauch eingefroren. Die Figur füllt wieder am Brunnen.
        int frostDay=0;  // ↳ Erster Frosttag.
        for(int day=0;day<80&&!V.HoseFrozen;day++){Must(Act(V.Finish()),"Tagesabschluss");if(day%8==0)yield return 0;}  // ↳ Bis zum ersten Tag mit Dauerfrost.
        Must(V.HoseFrozen&&V.HeatToday<=0,"Frosttag gefunden");frostDay=V.F.Day;  // ↳ Seed 263 friert im ersten Winter.
        Must(!V.HosedBed(near.Id)&&V.HoseBeds().All(b=>!b.Reached),"Eingefroren erreicht der Schlauch nichts");  // ↳ Dieselbe Regel wie beim Gießen.
        Fits($"Dauerfrost mit {V.HeatToday} °C am Landhaus",15,347,"Frost heute");  // ↳ Die heutige Zeile passt.
        Inspect(V.Well.Id,false);yield return 0;yield return 0;  // ↳ Die Brunnenkarte am Frosttag.
        Must(Ui.HasAction("Schlauchwagen"),"Verweis am Frosttag");  // ↳ Der Weg bleibt offen.
        Hit("Schlauchwagen");yield return 0;yield return 0;  // ↳ Das Fenster am Frosttag.
        Must(Panel=="hose"&&!Ui.HasAction("Schlauchwagen kaufen")&&Ui.HoseNoteRows is >0 and <=4,$"Fenster am Frosttag · {Ui.HoseNoteRows} Zeilen Erklärung");  // ↳ Kein Kauf, nur Zustand und Liste, die Erklärung endet über der Liste.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Prüft das Fenster am Frosttag.
        Open("");yield return 0;  // ↳ Schließt das Fenster.
        Must(Ui.FaceIssues.Count==issues,"Bedienregeln\n"+string.Join("\n",Ui.FaceIssues));  // ↳ Keine neuen Befunde der Bedienregeln.
        GD.Print($"OK SCHLAUCHWAGEN IM SPIEL · Brunnen und Hofsuche führen ins Fenster · ohne Wagen {within} von {beds.Count} Beeten in Reichweite, Blättern und Zeigen · "+  // ↳ Meldet das Ergebnis.
            $"Kauf ohne Geld gesperrt, einmal für {Euro.Show(HoseCart.Price)} gebucht · Füllung am nahen Beet, fernes Beet über den Brunnen, Morgen- und Gartenrunde mit Schlauch · "+  // ↳ Wirkung beim Gießen.
            $"Dauerfrost am Tag {frostDay} · {regions} Bedienflächen ohne Überlagerung · Ansehen ohne Wirkung");  // ↳ Zählt die geprüften Flächen.
    }  // ↳ Ende von HoseChecks
}  // ↳ Ende von Main
