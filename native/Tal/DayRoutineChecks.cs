using Godot;  // ↳ Nutzt die Bildschirmgröße von Godot.
using Bloom;  // ↳ Nutzt Ergebnisse des Kerns.
namespace Tal;  // ↳ Ordnet die Probe dem Tal zu.

public partial class Main  // ↳ Ergänzt die Clientproben um den Tagesablauf der Dorfbewohner.
{  // ↳ Beginn von Main
    // Eigener Tagesablauf je Person im Client (BP-058.18). Geprüft werden Leons Marktstand im Bild an einem Arbeitstag,
    // Jonas mit Korb auf der Mehlrunde, die Zeile „Jetzt“ in Freunde im Dorf, der Tagesablauf in den Hausansichten von Leon,
    // Jonas und Hannas Gasthof, der nächste Weg auf der Personenkarte, der Abbau des Stands nach Ladenschluss und ein Ruhetag
    // ohne Stand. Alle Flächen bleiben frei von Überlagerungen, Ansehen ändert den Spielstand nicht.
    IEnumerable<int> DayRoutineChecks(){  // ↳ Liefert die Bildschritte der Probe.
        phase="Tagesablauf";  // ↳ Benennt Fehlermeldungen dieser Probe.
        LoadWorld(Valley.NewFarm(263,"Probe",false));Open("");yield return 0;  // ↳ Ein neuer Hof mit Dorfplatz, Gasthof, Café, Mühle und Leons Haus.
        void Night(){var night=V.Finish();Must(night.Ok,night.Message);ObserveHof();}  // ↳ Tageswechsel.
        void Until(int minute,string what){for(int i=0;i<2000&&V.F.Minutes<minute;i++)V.Advance(1/Valley.ClockRate);Must(V.F.Minutes>=minute,what);ObserveHof();}  // ↳ Spielt Minute für Minute bis zur Uhrzeit.
        int issues=Ui.FaceIssues.Count,regions=0;  // ↳ Befunde der Bedienregeln vor dieser Probe und geprüfte Flächen.
        Must(V.VillageLife&&V.LeadEvents(true).Ok,"Spielleitung übernimmt den Dorfkalender");  // ↳ Ohne zufällige Termine des Dorfrats.
        for(int d=0;d<14&&(V.OffDuty(5)||V.OffDuty(3)||V.EventToday!=null||V.StallHours()==null);d++)Night();  // ↳ Ein Tag, an dem Leon und Jonas arbeiten und kein Termin ist.
        Must(V.StallHours() is {}&&!V.OffDuty(3)&&V.EventToday==null,$"Arbeitstag mit Stand · Tag {V.F.Day}");  // ↳ Sonst fehlt der Ausgangspunkt.
        var hours=V.StallHours()!.Value;var leon=V.S.People[5];var jonas=V.S.People[3];  // ↳ Öffnungszeit, Leon und Jonas.
        var round=V.TodayPlan(3).First(s=>s.What=="Bringt Mehl zum Gasthof");  // ↳ Erster Gang der Mehlrunde.

        // Unterwegs mit Mehl: Jonas trägt einen Korb, Leon steht hinter seinem Stand, der Stand ist im Bild.
        Until(round.From+6,"Mehlrunde beginnt");yield return 0;yield return 0;  // ↳ Jonas ist auf dem Weg oder schon am Gasthof.
        Must(V.Whereabouts(jonas)=="Bringt Mehl zum Gasthof"&&V.CarriesFlour(jonas)&&World.Actor(jonas).BasketShown,  // ↳ Auskunft, Regel und Bild stimmen überein.
            $"Jonas trägt Mehl · {V.Whereabouts(jonas)} · Minute {V.F.Minutes:0}");  // ↳ Nennt Auskunft und Uhrzeit.
        Must(V.Whereabouts(leon)=="Am Marktstand"&&World.DailyStallNode is {Name:var name}&&name=="Marktstand"&&World.DailyStallShown!="",  // ↳ Leon und sein Stand.
            $"Leon am Stand · {V.Whereabouts(leon)} · {World.DailyStallShown}");  // ↳ Nennt Auskunft und Stand.
        var untouched=ValleyStore.Encode(V);  // ↳ Spielstand vor dem Ansehen.

        // Freunde im Dorf: Unter der Begegnung steht, was Leon gerade tut und wohin er als Nächstes geht.
        Ui.OpenFriend(5);yield return 0;yield return 0;  // ↳ Fenster bei Leon.
        Must(Panel=="friends"&&Ui.FriendPick==5&&Ui.FriendNowShown.StartsWith("Jetzt: Am Marktstand",StringComparison.Ordinal)&&Ui.SkyWidth(Ui.FriendNowShown,14,false)<=347,  // ↳ Eine Zeile in voller Breite.
            "Zeile „Jetzt“ bei Leon · "+Ui.FriendNowShown);  // ↳ Nennt die gezeichnete Zeile.
        string now=Ui.FriendNowShown;regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Trefferflächen ohne Überlagerung, Beschriftung ungekürzt.
        for(int id=2;id<=5;id++){  // ↳ Alle vier Haushalte.
            Ui.OpenFriend(id);yield return 0;  // ↳ Fenster bei der Person.
            Must(Ui.FriendNowShown==""||Ui.SkyWidth(Ui.FriendNowShown,14,false)<=347,$"Zeile „Jetzt“ passt · {Ui.FriendNowShown}");  // ↳ Nie breiter als das Fenster.
        }  // ↳ Ende der Haushalte

        // Hausansicht: der heutige Tagesablauf mit Uhrzeit und Ort, höchstens zwei Zeilen über „Kamera zentrieren“.
        foreach(int id in new[]{5,3,2}){  // ↳ Leon, Jonas und Hannas Gasthof mit Speisekarte.
            Inspect(V.AddressOf(id).Id,false);yield return 0;yield return 0;  // ↳ Hausansicht der Person.
            string plan=V.PlanLine(id);  // ↳ Plan aus dem Kern.
            Must(Panel=="info"&&Ui.HousePlanShown==plan&&plan.StartsWith(id==2?"Heute":"Heute   ·   ",StringComparison.Ordinal)&&Ui.Rows(plan,347,14).Count<=2,  // ↳ Gezeichnet, bei Leon und Jonas ein Arbeitstag, höchstens zwei Zeilen.
                $"Tagesablauf in der Hausansicht · {V.S.People[id].Name} · {plan}");  // ↳ Nennt Person und Plan.
            regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Die Zeile überdeckt keine Schaltfläche.
        }  // ↳ Ende der Häuser
        Must(V.PlanLine(5).Contains("Marktstand")&&V.PlanLine(3).Contains("Gasthof")&&V.PlanLine(2).Contains("Gasthof"),"Berufe im Plan · "+V.PlanLine(5));  // ↳ Stand, Mehlrunde und Mittagstisch.

        // Personenkarte: Tätigkeit und nächster Weg in einer Zeile.
        var size=GetViewport().GetVisibleRect().Size;  // ↳ Bildschirmmitte für die Personenkarte.
        Open("");Meet(leon,size*.5f);yield return 0;yield return 0;  // ↳ Karte bei Leon.
        Must(Ui.PersonDoingShown.StartsWith("Am Marktstand   ·   dann ",StringComparison.Ordinal),"Nächster Weg auf der Personenkarte · "+Ui.PersonDoingShown);  // ↳ Etwa „dann 12:40 Gasthof“.
        string card=Ui.PersonDoingShown;regions+=Ui.AuditPremium();Ui.AuditFaces();Open("");yield return 0;  // ↳ Prüft und schließt die Karte.
        Must(ValleyStore.Encode(V).SequenceEqual(untouched),"Ansehen ändert den Spielstand nicht");  // ↳ Fenster und Karten lesen nur.

        // Nach Ladenschluss baut Leon ab, eine halbe Stunde später ist der Stand aus dem Bild.
        Until(hours.To+31,"Nach Ladenschluss");yield return 0;yield return 0;  // ↳ Früher Nachmittag.
        Must(World.DailyStallNode==null&&World.DailyStallShown=="",$"Stand abgebaut · Minute {V.F.Minutes:0}");  // ↳ Kein Stand mehr.
        // Ruhetag: Der Stand bleibt den ganzen Tag weg, die Hausansicht nennt den Ruhetag.
        for(int d=0;d<8&&(!V.OffDuty(5)||V.EventToday!=null);d++)Night();  // ↳ Nächster Ruhetag ohne Termin.
        Must(V.OffDuty(5)&&V.EventToday==null,"Leons Ruhetag");  // ↳ Zwei Ruhetage je Woche.
        Until(600,"Vormittag am Ruhetag");yield return 0;yield return 0;  // ↳ Zehn Uhr.
        Must(V.StallHours()==null&&World.DailyStallNode==null&&V.PlanLine(5).StartsWith("Heute Ruhetag",StringComparison.Ordinal),"Ruhetag ohne Stand · "+V.PlanLine(5));  // ↳ Kein Stand, Ruhetag genannt.
        Must(Ui.FaceIssues.Count==issues,"Bedienregeln im Tagesablauf · "+string.Join(" | ",Ui.FaceIssues.Skip(issues)));  // ↳ Keine neuen Befunde.
        GD.Print($"OK TAGESABLAUF IM BILD · Leons Stand {Hm(hours.From)} bis {Hm(hours.To)} im Bild und danach abgebaut, Jonas mit Korb auf der Mehlrunde, „{now}“, Personenkarte „{card}“, Hausansicht bei Leon, Jonas und Hanna, Ruhetag ohne Stand, {regions} Flächen ohne Überlagerung");  // ↳ Ergebnis der Probe.
        static string Hm(int minute)=>$"{minute/60}:{minute%60:00}";  // ↳ Uhrzeit wie im Spiel.
    }  // ↳ Ende von DayRoutineChecks
}  // ↳ Ende von Main
