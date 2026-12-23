using Godot;  // ↳ Importiert Godot
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Main  // ↳ Definiert die Klasse Main
{  // ↳ Beginn von Main
    IEnumerable<int> CareTrafficChecks(){  // ↳ Den Pflegevergleich über die echte Tagesplanung bedienen.
        LoadWorld(Valley.Create(263));yield return 0;  // ↳ Ein Hof ohne Modell oder frühere Gewohnheiten.
        Must(V.Area("hoe",new(0,0),new(4,0)).Ok,"Drei Beete für die Pflegewege");Drain();  // ↳ Die Auswahl soll mehrere sinnvolle Rundengrößen bieten.
        Must(V.Area("sow",new(0,0),new(4,0),"radish").Ok,"Radieschen säen");Drain();  // ↳ Nur normale Spielaufträge erzeugen den Bestand.
        int moisture=3;foreach(var t in V.F.Tiles){t.Soil.Moisture=moisture;moisture+=10;}  // ↳ Das erste Beet braucht am dringendsten Wasser.
        Must(V.Order("walk",V.Market.Door).Ok,"Gemeinsamer Start am Markt");Drain();  // ↳ Die Spielerfigur erreicht die Ausgabe zu Fuß.
        int stock=V.InStore("compost");Must(V.Checkout(V.QuoteBasket([new("compost",1)])).Ok&&V.BookCourier(V.PendingPurchase!,0).Ok,"Lieferweg anstoßen");  // ↳ Die Fracht ist von der geplanten Pflege unabhängig.
        var booked=V.F.Money;var order=V.Helper.Jobs.ToArray();  // ↳ Vor der Vorschau hat Mira erst mit dem Beladen begonnen.
        Open("options");yield return 0;Hit("Bloom Intelligence");yield return 0;Hit("Tagesplanung");yield return 0;  // ↳ Die bereits gebuchte Zustellung im Vergleich öffnen.
        Hit("Pflegewege vergleichen");yield return 0;  // ↳ Die vollständige Morgenrunde zunächst nur ansehen.
        for(int i=0;i<600&&Ui.SuggestionPending;i++)yield return 0;  // ↳ Auf den lokalen Vergleich warten.
        yield return 0;Ui.AuditPremium();  // ↳ Auch die frühere Schätzung darf keine Schaltfläche überdecken.
        int later=V.PlanMorning(V.MorningSettings).Stops.SelectMany(s=>s.Steps).Intersect(V.Map.Find(order[0].Goal,order[1].Goal)!).Count();  // ↳ Die Wege am selben Stand unmittelbar nachrechnen.
        Must(later>0&&Ui.Proposal?.Pick is {} pick&&pick.Reason?.Contains($"Spätere Felder · Fracht {later} ·")==true&&pick.Label.Contains("Fracht 0 ·"),"Bei Verladung nur künftige Felder zeigen");  // ↳ Noch läuft niemand.
        Open("");yield return 0;Must(booked==V.F.Money&&V.Helper.Jobs.SequenceEqual(order)&&V.Player.Jobs.Count==0,"Vergleich schließen, Lieferung erhalten");  // ↳ Keine Pflege freigeben und keine zweite Fahrt bestellen.
        for(int i=0;i<500&&V.Helper.Next==null;i++)V.Advance(.02);  // ↳ Mira soll bereits unterwegs sein.
        Open("options");yield return 0;Hit("Bloom Intelligence");yield return 0;Hit("Tagesplanung");yield return 0;  // ↳ Zugang wie im laufenden Spiel.
        Hit("Pflegewege vergleichen");yield return 0;  // ↳ Den eigenen Auftrag noch nicht erteilen.
        for(int i=0;i<600&&Ui.SuggestionPending;i++)yield return 0;  // ↳ Auch eine rein lokale Auswertung darf abschließen.
        yield return 0;var cash=V.F.Money;var water=V.S.Water.Total;  // ↳ Einmalige Kosten und Wasserverbrauch getrennt betrachten.
        Must(Ui.Proposal is {Available:true,Selected:"all"} ticket&&ticket.Pick!.Label.Contains("Fracht ")&&!ticket.Pick.Label.Contains("Fracht 0 ·"),"Gemeinsame Felder mit Mira");  // ↳ Es muss eine konkrete Überschneidung vorliegen.
        Hit("Wählen urgent");yield return 0;  // ↳ Ein einziges dringendes Beet direkt auswählen.
        Must(Ui.Proposal!.Selected=="urgent"&&V.Player.Jobs.Count==0&&V.S.Water.Total==water&&V.Helper.Next!=null,"Auswahl startet nichts");  // ↳ Keine Verdrängung der bezahlten Lieferung.
        Hit("Pflegeweg starten");yield return 0;Must(Panel==""&&V.Player.Jobs.Count>0&&V.Helper.Jobs.Count>0,"Zwei laufende Wege");  // ↳ Erst die Freigabe setzt die Figur in Bewegung.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;Drain();yield return 0;  // ↳ Keine zweite Auswahl beim Laden.
        Must(V.F.Tiles.Count(V.Game.Wet)==1&&V.Game.Wet(V.F.Tiles.First())&&V.S.Water.Total>water&&V.F.Money==cash&&V.InStore("compost")==stock+1,"Nur das dringende Beet und eine Lieferung");  // ↳ Beide Ziele und die unveränderte Kasse prüfen.
        GD.Print("OK PFLEGEVERKEHR 3D · gemeinsame Felder mit Mira, Auswahl ohne Start, ein dringendes Beet und eine Zustellung nach Laden");  // ↳ Den bestätigten Bedienweg kennzeichnen.
        GD.Print($"OK FOLGEWEGE 3D · {later} gemeinsame Felder vor Abfahrt, Vergleich geschlossen und mit laufendem Weg erneut geöffnet");  // ↳ Der spätere Weg mündet genau einmal in die vorhandene Zustellung.
    }  // ↳ Ende der Tagesplanprobe.
    IEnumerable<int> MorningChecks(){  // ↳ Definiert MorningChecks mit Rückgabetyp IEnumerable<int>
        if(!Testing)throw new InvalidOperationException("Nur im isolierten Testhof.");  // ↳ Lehnt die Eingabe mit InvalidOperationException ab, falls !Testing
        foreach(int frame in CareTrafficChecks())yield return frame;  // ↳ Den Vergleich unabhängig von den übrigen Morgenproben prüfen.
        LoadWorld(Valley.Create(263));yield return 0;  // ↳ Ruft LoadWorld mit Valley.Create(263) auf
        Must(V.Area("hoe",new(0,0),new(2,0)).Ok,"zwei Beete");  // ↳ Prüft „zwei Beete“
        Drain();  // ↳ Ruft Drain auf
        Must(V.Area("sow",new(0,0),new(2,0),"radish").Ok,"Radieschen");  // ↳ Prüft „Radieschen“
        Drain();yield return 0;  // ↳ Ruft Drain auf
        Hit("Schnell jobs");yield return 0;  // ↳ Löst „Schnell jobs“ im Test aus
        Hit("Morgenrunde");yield return 0;  // ↳ Löst „Morgenrunde“ im Test aus
        Must(Panel=="morning"&&Frozen&&V.S.Water.Total==0&&!V.Busy,"Entwurf");  // ↳ Prüft „Entwurf“
        KeyPress(Key.F1);yield return 0;  // ↳ Ruft KeyPress mit Key.F1 auf
        Must(Ui.GuideTopic=="morning","passende Anleitung");  // ↳ Prüft „passende Anleitung“
        KeyPress(Key.Escape);yield return 0;  // ↳ Ruft KeyPress mit Key.Escape auf
        Hit("Runde Profil");yield return 0;  // ↳ Löst „Runde Profil“ im Test aus
        var keep=Ui.Widget<LineEdit>("care.keep.number");  // ↳ Initialisiert keep mit Ui.Widget<LineEdit>("care.keep.number")
        void Type(string amount){keep.Text=amount;keep.EmitSignal(LineEdit.SignalName.TextChanged,amount);}  // ↳ Definiert die lokale Funktion Type
        Type("2,22");yield return 0;  // ↳ Ruft Type mit "2,22" auf
        Must(Ui.HasAction("Profil merken")&&V.S.Water.Total==0&&!V.Busy,"Zentiliter als Vorschau ohne Auftrag");  // ↳ Prüft „Zentiliter als Vorschau ohne Auftrag“
        Type("2,222");yield return 0;  // ↳ Ruft Type mit "2,222" auf
        Must(!Ui.HasAction("Runde starten")&&!Ui.HasAction("Profil merken"),"ungültige Reserve");  // ↳ Prüft „ungültige Reserve“
        Type("1,5");yield return 0;  // ↳ Ruft Type mit "1,5" auf
        Hit("Profil merken");yield return 0;  // ↳ Löst „Profil merken“ im Test aus
        Must(V.Diary.Morning?.Keep==1.5m&&!V.Busy,"Profil löst Arbeit aus");  // ↳ Prüft „Profil löst Arbeit aus“
        Hit("Runde Beete");yield return 0;  // ↳ Löst „Runde Beete“ im Test aus
        Hit("Pflege wechseln");yield return 0;  // ↳ Löst „Pflege wechseln“ im Test aus
        Hit("Runde starten");yield return 0;  // ↳ Löst „Runde starten“ im Test aus
        Must(V.Player.Jobs.Count==1&&!Frozen&&Panel=="jobs","Einzelauswahl");  // ↳ Prüft „Einzelauswahl“
        Drain();yield return 0;  // ↳ Ruft Drain auf
        Must(V.S.Water.Total==4.5m&&V.F.Tiles.Count(t=>V.Game.Wet(t))==1,"Teilrunde");  // ↳ Prüft „Teilrunde“
        Hit("Morgenrunde");yield return 0;  // ↳ Löst „Morgenrunde“ im Test aus
        Hit("Runde starten");Drain();yield return 0;  // ↳ Löst „Runde starten“ im Test aus
        Must(V.S.Water.Total==9m&&V.F.Tiles.All(t=>V.Game.Wet(t)),"Restmenge");  // ↳ Prüft „Restmenge“
        GD.Print("OK MORGENRUNDE 3D · Arbeitsplan, F1, Eingabefehler, 1,5 l Rücklage, Profil, Auswahl und Restarbeit");  // ↳ Gibt "OK MORGENRUNDE 3D · Arbeitsplan… aus
        foreach(var frame in DrySelectionChecks())yield return frame;  // ↳ Prüft die knappe Teilmenge auch über den Weg aus der Beetgruppe.
        foreach(var frame in CarePointChecks())yield return frame;  // ↳ Prüft die freie Auswahl ohne gespeicherte Zone.
        foreach(var frame in CareComparisonChecks())yield return frame;  // ↳ Vergleicht denselben Pflegebedarf auf drei echten Bedienwegen.
        foreach(var frame in TodayLockChecks())yield return frame;  // ↳ Prüft die Sperrgründe der Liste „Heute“ in einem eigenen Hof.
    }  // ↳ Ende von MorningChecks

    // Die Liste „Heute“ nennt an Empfehlung und Start den Grund jeder Sperre samt Rückweg (BP-024.05, BP-136.01).
    IEnumerable<int> TodayLockChecks(){  // ↳ Spielt die Sperrgründe der Liste „Heute“ über die echten Bedienwege durch.
        LoadWorld(Valley.Create(263));yield return 0;  // ↳ Ein eigener Hof mit dem Standardprofil der Morgenrunde.
        Must(V.Area("hoe",new(0,0),new(4,0)).Ok,"Drei Beete für Heute");Drain();  // ↳ Drei getrennte Beete ergeben mehrere Schritte.
        Must(V.Area("sow",new(0,0),new(4,0),"radish").Ok,"Drei Aussaaten für Heute");Drain();yield return 0;  // ↳ Alle drei brauchen am Morgen Wasser.
        const string advice="Lokale Empfehlung für Schritt 1";  // ↳ Kennung der Empfehlung in der Liste „Heute“.
        Hit("Schnell jobs");yield return 0;Hit("Morgenrunde");yield return 0;Hit("Runde Heute");yield return 0;  // ↳ Öffnet die ganze Runde mit gemerktem Profil.
        Must(Ui.HasAction(advice)&&Ui.HasAction("Heute starten"),"Empfehlung für die ganze Runde frei");  // ↳ Ausgangslage ohne Sperre.
        Hit("Zur Runde");yield return 0;Hit("Runde Beete");yield return 0;Hit("Pflege wechseln");yield return 0;Hit("Runde Heute");yield return 0;  // ↳ Lässt das gezeigte Beet in dieser Runde aus.
        Must(Ui.BlockReason(advice)==Hud.AdviceSkipped&&Ui.HasAction("Heute starten"),"Ausgelassenes Beet nennt den Grund · "+Ui.BlockReason(advice));  // ↳ Die übrigen Schritte bleiben startbar.
        Hit("Zur Runde");yield return 0;Hit("Runde Beete");yield return 0;Hit("Pflege wechseln");yield return 0;  // ↳ Bezieht das Beet über den genannten Weg wieder ein.
        Hit("Runde Profil");yield return 0;  // ↳ Öffnet die Pflegeauswahl der Runde.
        var keep=Ui.Widget<LineEdit>("care.keep.number");keep.Text="1,5";keep.EmitSignal(LineEdit.SignalName.TextChanged,"1,5");yield return 0;  // ↳ Ändert die Rücklage, ohne das Profil zu merken.
        Hit("Runde Heute");yield return 0;  // ↳ Zurück zur Liste mit der geänderten Pflege.
        Must(Ui.BlockReason(advice)==Hud.AdviceOwnCare,"Geänderte Pflege nennt den Grund · "+Ui.BlockReason(advice));  // ↳ Ohne gemerktes Profil bleibt die Empfehlung gesperrt.
        Hit("Zur Runde");yield return 0;Hit("Runde Profil");yield return 0;Hit("Profil merken");yield return 0;Hit("Runde Heute");yield return 0;  // ↳ Merkt die Pflege über den genannten Weg.
        Must(Ui.HasAction(advice)&&V.MorningSettings.Keep==1.5m,"Gemerktes Profil gibt die Empfehlung frei");  // ↳ Der Rückweg aus dem Hinweis wirkt.
        var ids=V.F.Tiles.Select(t=>t.Id).OrderBy(id=>id).ToArray();  // ↳ Die drei Beete in fester Reihenfolge.
        Open("zones");yield return 0;GroupIds=[ids[0],ids[1]];yield return 0;yield return 0;  // ↳ Markiert zwei Beete wie mit dem Rahmen.
        Hit("Bereich pflegen");yield return 0;Hit("Runde Heute");yield return 0;  // ↳ Öffnet die Runde für diese eigene Auswahl.
        Must(Ui.BlockReason(advice)==Hud.AdviceOwnArea,"Eigene Auswahl nennt den Grund · "+Ui.BlockReason(advice));  // ↳ Zwei Schritte, aber nicht alle Beete.
        Open("zones");yield return 0;GroupIds=[ids[0]];yield return 0;yield return 0;  // ↳ Markiert nur ein Beet.
        Hit("Bereich pflegen");yield return 0;Hit("Runde Heute");yield return 0;  // ↳ Die Liste hat dann einen einzigen Schritt.
        Must(Ui.BlockReason(advice)==Hud.AdviceFewSteps&&Ui.HasAction("Heute starten"),"Ein Schritt nennt den Grund · "+Ui.BlockReason(advice));  // ↳ Der eine Schritt bleibt startbar.
        Open("");yield return 0;foreach(var bed in V.F.Tiles)bed.Soil.SetMoisture(100);  // ↳ Alle Beete sind versorgt, heute ist nichts zu tun.
        Hit("Schnell jobs");yield return 0;Hit("Morgenrunde");yield return 0;Hit("Runde Heute");yield return 0;  // ↳ Öffnet die Liste ohne ausführbaren Schritt.
        Must(Ui.BlockReason("Heute starten")==Hud.NoStepToday&&Ui.BlockReason(advice)==Hud.AdviceFewSteps,"Leere Liste nennt den Grund · "+Ui.BlockReason("Heute starten"));  // ↳ Start und Empfehlung bleiben gesperrt.
        Must(!V.Busy&&V.Player.Jobs.Count==0,"Sperrgründe ohne Auftrag");  // ↳ Keine dieser Prüfungen beginnt Arbeit.
        GD.Print("OK HEUTE SPERRGRÜNDE · Empfehlung mit Grund bei ausgelassenem Beet, geänderter Pflege, eigener Auswahl und einem Schritt, Rückwege über Beete und Profil, leere Liste sperrt den Start mit Grund");  // ↳ Eigener sichtbarer Nachweis der Sperrgründe.
    }  // ↳ Ende der Sperrgrundprobe.

    IEnumerable<int> NextShiftChecks(){  // ↳ Setzt den unveränderten Vergleich vor dessen Ladeprobe in einem eigenen Zweig fort.
        phase="Teamvorschau im laufenden Dienst";  // ↳ Prüft die Planung getrennt von der Gestenzählung nach Dienstende.
        var active=ValleyStore.Encode(V);  // ↳ Hält laufende Pflege, Kanne und heutige Lohnzahlungen vor der Vorschau fest.
        var tasks=V.Crew.Select(w=>(w.Key,w.Body.Work,Jobs:w.Body.Jobs.ToArray())).ToArray();  // ↳ Hält jede aktive Pflegetätigkeit ohne spätere Einträge im Hofjournal fest.
        var payroll=V.Payroll.ToArray();  // ↳ Vergleicht die vorhandenen Lohnzettel auch nach beiden Absagen.
        double now=V.F.Minutes;  // ↳ Die Bedienung des Teamfensters darf keine Pflegezeit verbrauchen.
        decimal ennoCost=Valley.ShiftWage(V.Employee("enno")!.Rate,120),tomkeCost=Valley.ShiftWage(V.Employee("tomke")!.Rate,240);  // ↳ Rechnet die zugesagten Stunden getrennt nach.
        void Tomorrow(bool enno,bool tomke,bool loaded=false){  // ↳ Vergleicht sichtbare Vorschläge und tatsächliche Zusagen pro Person.
            Must(Ui.StaffView.Person=="enno"&&Ui.TomorrowRows.Count==2,"Zwei Personen ohne Wechsel der Auswahl");  // ↳ Auch die zweite Zeile bleibt vom selben Fenster aus erreichbar.
            void Row(string key,int minutes,decimal cost,bool booked){  // ↳ Erwartet die individuellen Zeiten des ersten Tages.
                string source=booked?"Gebucht":loaded?"Standard":"Gemerkt";  // ↳ Nur bestätigte Schichten wandern mit dem Spielstand.
                Must(Ui.TomorrowRows.TryGetValue(key,out var row)&&row==(480,minutes,cost,booked,"",source),  // ↳ Prüft Beginn, Dauer, Lohn, Zusage, Sperrgrund und Herkunft zusammen.
                    $"Vorschau für {key} · erwartet {source} und {minutes} Minuten · angezeigt {row}");  // ↳ Gibt abweichende Zeilendaten zur Diagnose aus.
                var shift=V.Employee(key)!.Booked;  // ↳ Kontrolliert die echte Buchung unabhängig von der Zeile.
                Must(booked?shift is {Day:2,Start:480}&&shift.Minutes==minutes:shift==null,"Falsche Vormerkung für "+key);  // ↳ Eine einzelne Zusage darf keine zweite Person buchen.
            }  // ↳ Ende der Einzelkontrolle.
            Row("enno",120,ennoCost,enno);Row("tomke",240,tomkeCost,tomke);  // ↳ Ein zweistündiger und ein vierstündiger Dienst beginnen jeweils um acht Uhr.
            decimal promised=V.MiraDue(2)+(enno?ennoCost:0)+(tomke?tomkeCost:0);  // ↳ Rechnet alle bereits eingeplanten Löhne genau einmal.
            decimal extra=(enno?0:ennoCost)+(tomke?0:tomkeCost);  // ↳ Freie Vorschläge zählen nur in die zusätzliche Prognose.
            Must(Ui.TeamTomorrow==(promised,extra,V.F.Money-promised-extra)&&V.Forecast(2).Days[1].Wages==promised,  // ↳ Der Kassenplan darf nur bestätigte Schichten enthalten.
                $"Morgenlohn doppelt oder vorzeitig eingeplant · zugesagt {promised} · zusätzlich {extra} · Anzeige {Ui.TeamTomorrow}");  // ↳ Meldet Soll und Ist der Kostenübersicht.
            Must(V.F.Day==1&&V.Payroll.Count==2&&V.WagesToday==22.32m&&V.F.Money==77.68m,"Vorschau oder Zusage verändert die heutigen Löhne");  // ↳ Schließt Vorschüsse und Rückerstattungen aus.
            if(!loaded)Must(V.F.Minutes==now&&V.Crew.All(w=>w.OnDuty),"Vorschau unterbricht den laufenden Dienst");  // ↳ Der heutige Dienst läuft unabhängig von morgen weiter.
            Ui.AuditPremium();  // ↳ Prüft auch den Wechsel zwischen Buchung und Absage auf überlappende Bedienflächen.
        }  // ↳ Ende des Planvergleichs.
        int direct=0;  // ↳ Nur den direkten Bedienweg bis zum Schließen der bestätigten Vorschau zählen.
        IEnumerable<int> BookFromTeam(string label){  // ↳ Dieselbe Mausbedienung wie beim Vergleich mit Personenwechsel.
            foreach(var frame in BrushClick(label))yield return frame;  // ↳ Eine vollständig ausgeführte Geste pro Schaltfläche.
            direct++;  // ↳ Die folgenden Absagen gehören nicht zur Buchung.
        }  // ↳ Ende der Eingabezählung für die Vorschau.
        foreach(string label in new[]{"Mehr","Personal"})foreach(var frame in BookFromTeam(label))yield return frame;  // ↳ Öffnet das Team über den Spielweg während beider Schichten.
        Tomorrow(false,false);  // ↳ Beide aktiven Kräfte sind für morgen frei.
        Must(active.SequenceEqual(ValleyStore.Encode(V)),"Reine Vorschau hat den Hof verändert");  // ↳ Vor der ersten Zusage bleiben auch Hofjournal und Reservierungen unverändert.
        foreach(var frame in BookFromTeam("Schicht morgen buchen"))yield return frame;  // ↳ Bestätigt nur die ausgewählte Person.
        Tomorrow(true,false);  // ↳ Die zweite Kraft steht weiter als ungebundener Vorschlag bereit.
        foreach(var frame in BookFromTeam("Morgen buchen tomke"))yield return frame;  // ↳ Bestätigt den zweiten Vorschlag direkt in seiner Zeile.
        Tomorrow(true,true);  // ↳ Beide Beträge stehen nun im Kassenplan und keiner mehr unter Vorschlägen.
        foreach(var frame in BookFromTeam("×"))yield return frame;  // ↳ Das Fenster nach der zweiten Zusage schließen.
        Must(Panel==""&&direct==5&&Planned()&&V.F.Minutes==now,"Zwei Zusagen, fünf Gesten und keine vergangene Hofzeit");  // ↳ Gleiche Einzelzusagen wie beim Weg über die Personenauswahl.
        foreach(string label in new[]{"Mehr","Personal"})foreach(var frame in BrushClick(label))yield return frame;  // ↳ Die Absagen unabhängig von der ursprünglichen Ansicht prüfen.
        Tomorrow(true,true);  // ↳ Beim Wiederöffnen beide Vormerkungen genau einmal rechnen.
        foreach(var frame in BrushClick("Morgen absagen tomke"))yield return frame;  // ↳ Nimmt nur die zweite Zusage zurück.
        Tomorrow(true,false);  // ↳ Die erste Vormerkung bleibt in voller Höhe erhalten.
        foreach(var frame in BrushClick("Buchung absagen"))yield return frame;  // ↳ Nimmt auch die Zusage der ausgewählten Kraft zurück.
        Tomorrow(false,false);  // ↳ Trotz der beiden Absagen bleibt der heutige Lohn gebucht.
        foreach(var frame in BrushClick("×"))yield return frame;  // ↳ Stellt die Ausgangsansicht vor dem bisherigen Vergleich wieder her.
        Must(V.Payroll.SequenceEqual(payroll)&&V.CanHolder==V.Employee("tomke")&&tasks.All(t=>V.Employee(t.Key) is {} w&&w.Body.Work==t.Work&&  // ↳ Lässt Buchungsnachrichten zu und schützt Lohnzettel, Kanne und Arbeitsfortschritt.
            w.Body.Jobs.SequenceEqual(t.Jobs)),"Pflege, Gießkanne oder Lohnzettel nach den Absagen verändert");  // ↳ Verlangt dieselben Arbeitsketten für beide Aushilfen.
        phase="Pflegevergleich · Folgeschichten";  // ↳ Trennt die Planung von der ersten Einstellung und der Pflege.
        V.Advance((721-V.F.Minutes)/Valley.ClockRate);  // ↳ Wartet im Test bis eine Minute nach der längeren Schicht.
        Must(V.F.Day==1&&V.StaffTotals.Tasks==6&&V.S.Water.Total==19&&V.Crew.All(w=>!w.OnDuty&&w.Auto&&w.Booked==null),"Erster Dienst vollständig beendet");  // ↳ Der Folgetag ist noch nicht beauftragt.
        int clicks=0,speed=Speed;bool paused=Paused;double minute=V.F.Minutes;decimal cash=V.F.Money;  // ↳ Die Bedienung verändert weder Uhr noch Geld.
        IEnumerable<int> Press(string label){  // ↳ Zählt nur sichtbare und bedienbare Schaltflächen.
            phase="Folgeschicht · "+label;Must(Ui.HasAction(label),"Bedienfläche fehlt");  // ↳ Bei einer Sperre bleibt deren Ursache sichtbar.
            foreach(var frame in BrushClick(label))yield return frame;  // ↳ Mausdruck und Loslassen ergeben eine Geste.
            clicks++;  // ↳ Auch Öffnen, Personenwechsel und Schließen kosten je eine Geste.
        }  // ↳ Ende der Eingabe.
        foreach(string label in new[]{"Mehr","Personal"})foreach(var frame in Press(label))yield return frame;  // ↳ Keinen direkten Fenstersprung in den Vergleich aufnehmen.
        Must(Ui.StaffView.Person=="enno"&&!Ui.HasAction("Dauer früher")&&V.Crew.All(w=>w.Booked==null),"Zwei Stunden ausgewählt, nichts gebucht");  // ↳ Die zuletzt gewählte Person bleibt im selben Hof ausgewählt.
        foreach(string label in new[]{"Schicht morgen buchen","Person tomke"})foreach(var frame in Press(label))yield return frame;  // ↳ Bestätigt nur die erste Folgeschicht.
        Must(V.Employee("enno")?.Booked is {Day:2,Start:480,Minutes:120}&&V.Employee("tomke")?.Booked==null,"Erste Vormerkung bleibt getrennt");  // ↳ Die zweite Person erhält keine stille Buchung.
        if(!Ui.HasAction("Dauer früher"))for(int i=0;i<4;i++)foreach(var frame in Press("Dauer später"))yield return frame;  // ↳ Zählt auch alle nötigen Korrekturen von zwei auf vier Stunden.
        foreach(string label in new[]{"Schicht morgen buchen","×"})foreach(var frame in Press(label))yield return frame;  // ↳ Bestätigt die zweite Schicht und schließt das Fenster.
        Must(clicks==6&&Panel==""&&V.F.Day==1&&V.F.Minutes==minute&&Speed==speed&&Paused==paused,"Vollständige Organisation ohne Zeitwechsel");  // ↳ Prüft die Zahl der tatsächlich benötigten Eingaben.
        bool Planned()=>V.Employee("tomke") is {Auto:true,Booked:{Day:2,Start:480,Minutes:240}}&&V.Employee("enno") is {Auto:true,Booked:{Day:2,Start:480,Minutes:120}};  // ↳ Hält Beginn und beide Dauern exakt fest.
        Must(Planned()&&V.Payroll.Count==2&&V.F.Money==cash&&cash==77.68m,"Morgen vorgemerkt, heute kein weiterer Lohn");  // ↳ Die zwei ersten Löhne bleiben unverändert.
        byte[] booked=ValleyStore.Encode(V);  // ↳ Beide Wege über Mitternacht beginnen mit identischen Vormerkungen.
        var night=ValleyStore.Decode(booked);  // ↳ Eine Kopie ruht bis nach dem nächsten Arbeitsbeginn.
        Must(night.StartRest(2,485).Ok,"Bis fünf nach acht ausruhen");  // ↳ Den regulären Heimweg und die Nacht durchlaufen.
        night.Advance((1440-night.F.Minutes+479)/Valley.ClockRate);  // ↳ Eine Minute vor Schichtbeginn erneut laden.
        night=ValleyStore.Decode(ValleyStore.Encode(night));  // ↳ Den Spielstand während der Ruhezeit prüfen.
        decimal beforeShift=night.F.Money;  // ↳ Tagesabrechnung und Arbeitslohn getrennt vergleichen.
        Must(night.F.Day==2&&night.Sleeping&&night.WagesToday==0&&night.Payroll.Count==2,"Vor dem Aufstehen keine vorzeitige Lohnbuchung");  // ↳ Noch kein Lohn für morgen.
        night.Advance(7/Valley.ClockRate);  // ↳ Die beiden Dienste beginnen, bevor die eigene Figur aufsteht.
        Must(!night.Resting&&night.Payroll.Count==4&&night.Crew.All(w=>w.OnDuty&&w.Booked==null)&&  // ↳ Nur die zwei neuen Löhne buchen und beide Vormerkungen lösen.
            night.WagesToday==22.32m&&night.F.Money==beforeShift-22.32m,"Zwei Löhne beim Schichtbeginn im Schlaf");  // ↳ Einmal je Person mit unabhängiger Kassenkontrolle.
  // ↳ Sichert nur die beiden ausdrücklich bestätigten Folgeschichten.
        Ui.OpenStaff(0,"enno");yield return 0;  // ↳ Prüft außerhalb der Messung auch einen abweichenden Wunschbeginn.
        foreach(string label in new[]{"Buchung absagen","Beginn später","Schicht morgen buchen","×"})foreach(var frame in BrushClick(label))yield return frame;  // ↳ Eine geänderte Wahl muss ausdrücklich bestätigt werden.
        Must(V.Employee("enno")?.Booked is {Day:2,Start:510,Minutes:120},"Geänderter Beginn ohne Übernahme fremder Dauer");  // ↳ Nur diese Person erhält die Änderung.
        Ui.OpenStaff(0,"enno");yield return 0;  // ↳ Öffnet denselben Hof ohne Wechsel der gespeicherten Welt.
        foreach(string label in new[]{"Buchung absagen","Schicht morgen buchen","×"})foreach(var frame in BrushClick(label))yield return frame;  // ↳ Nimmt die bestehende Auswahl nochmals ausdrücklich an.
        Must(V.Employee("enno")?.Booked is {Start:510,Minutes:120}&&V.F.Money==cash,"Persönliche Uhrzeit und Dauer wieder angeboten");  // ↳ Keine Abbuchung bei Absage oder Wiederholung.
        LoadWorld(ValleyStore.Decode(booked));yield return 0;  // ↳ Kein Übertrag der späteren Auswahl in eine frühere Speicherung.
        Must(Planned(),"Nur die gespeicherte Buchung gilt");Ui.OpenStaff(0,"enno");yield return 0;  // ↳ Erst nach Absage erscheint die freie Auswahl.
        Tomorrow(true,true,true);  // ↳ Die bestätigten Stunden überstehen das Laden ohne zusätzlich berechneten Vorschlag.
        foreach(var frame in BrushClick("Morgen absagen tomke"))yield return frame;  // ↳ Gibt nach dem Laden nur die nicht ausgewählte Schicht frei.
        Tomorrow(true,false,true);  // ↳ Die freie Kraft erscheint mit Standardwerten, die Zweistundenzusage bleibt bestehen.
        foreach(var frame in BrushClick("Morgen buchen tomke"))yield return frame;  // ↳ Stellt die zweite Zusage für den anschließenden Vergleich wieder her.
        Tomorrow(true,true,true);  // ↳ Erst die erneute Bestätigung erhöht den fest eingeplanten Betrag.
        foreach(string label in new[]{"Buchung absagen","Schicht morgen buchen","×"})foreach(var frame in BrushClick(label))yield return frame;  // ↳ Wählt die Ausgangswerte im geladenen Hof.
        Must(V.Employee("enno")?.Booked is {Start:480,Minutes:240}&&V.F.Money==cash,"Nach Laden wieder vier Stunden ab acht Uhr");  // ↳ Der Speicher kennt keine versteckte Vorbelegung.
        Ui.OpenStaff(0,"enno");yield return 0;  // ↳ Ändert den Regler vor dem echten Hofwechsel.
        foreach(string label in new[]{"Buchung absagen","Dauer früher","Schicht morgen buchen","×"})foreach(var frame in BrushClick(label))yield return frame;  // ↳ Merkt im Ausgangshof dreieinhalb Stunden.
        Must(V.Employee("enno")?.Booked is {Minutes:210},"Abweichende Dauer vor dem Hofwechsel");  // ↳ Verhindert eine triviale Gegenprobe mit unveränderten Werten.
        LoadWorld(Valley.Create(264));yield return 0;  // ↳ Dieselbe Bewerbung in einem anderen Hof.
        Must(V.Engage("enno",Contract.Aushilfe).Ok,"Neue Aushilfe auf anderem Hof");Ui.OpenStaff(0,"enno");yield return 0;  // ↳ Weder Dauer noch Buchung dürfen mitwandern.
        Must(V.Employee("enno")?.Booked==null,"Fremder Hof ohne Vormerkung");  // ↳ Die neue Person ist lediglich eingestellt.
        foreach(string label in new[]{"Schicht morgen buchen","×"})foreach(var frame in BrushClick(label))yield return frame;  // ↳ Bestätigt die angezeigte Standardwahl.
        Must(V.Employee("enno")?.Booked is {Start:480,Minutes:240}&&V.Payroll.Count==0,"Anderer Hof startet mit Standardwerten");  // ↳ Prüft den sicheren Rückfall ohne Vorauszahlung.
        Must(V.Engage("tomke",Contract.Aushilfe).Ok&&V.Engage("selma",Contract.Aushilfe).Ok,"Drei Aushilfen");  // ↳ Das Teamfenster bis zur maximalen Belegung füllen.
        Must(V.BookShift("selma",1,600,120).Ok,"Heute vorgemerkt");  // ↳ Wer schon für heute vorgemerkt ist, blockiert keine andere Person.
        V.F.Money=1;int font=Desk.Text;Desk.Text=120;  // ↳ Der morgige Dienst darf trotz knapper Kasse angeboten werden.
        Ui.OpenStaff(0,"enno");yield return 0;yield return 0;  // ↳ Die schon für morgen gebuchte Person ausgewählt lassen.
        decimal fixedCost=V.Forecast(2).Days[1].Wages,freeCost=Valley.ShiftWage(V.Employee("tomke")!.Rate,240);  // ↳ Zusage und freien Vorschlag unabhängig von der Anzeige ermitteln.
        Must(Ui.TomorrowRows.Count==3&&Ui.TomorrowRows["selma"].Block!=""&&Ui.TeamTomorrow==(fixedCost,freeCost,1-fixedCost-freeCost)&&  // ↳ Keine Doppelzählung der morgigen Buchung und keine Kosten für einen gesperrten Vorschlag.
            Ui.TeamTomorrow.Remaining<0,"Fehlbetrag für drei Aushilfen bei 120 % Schrift");  // ↳ Der Kassenrest muss sein Vorzeichen behalten.
        Ui.AuditPremium();Shot("teamplanung");  // ↳ Auch bei maximaler Belegung jede Bedienfläche erreichen.
        foreach(var frame in BrushClick("Morgen buchen tomke"))yield return frame;  // ↳ Dieselbe Ansicht für die zweite Person verwenden.
        Must(Ui.TeamTomorrow==(fixedCost+freeCost,0m,1-fixedCost-freeCost)&&V.F.Money==1&&V.Payroll.Count==0&&  // ↳ Auch bei Unterdeckung bleibt die Zusage eine bloße Vormerkung.
            V.Forecast(2).Days[1].Wages==fixedCost+freeCost,"Einmalige Folgeschicht ohne vorzeitige Lohnzahlung");  // ↳ Die Kassenprognose enthält beide freien Zusagen genau einmal.
        Desk.Text=font;Open("");yield return 0;  // ↳ Die anschließende Schichtprüfung erhält ihre ursprüngliche Schriftgröße.
        GD.Print("OK TEAMVORSCHAU 3D · laufender Dienst, zwei Einzelzusagen in fünf Gesten, Dienstbeginn im Schlaf, Prognose ohne Doppelzählung, Absagen, Laden und drei Aushilfen mit Fehlbetrag bei 120 % Schrift");  // ↳ Kennzeichnet die kompakte Vorschau unabhängig vom bisherigen Gestenvergleich.
        LoadWorld(ValleyStore.Decode(booked));yield return 0;  // ↳ Geprüfte Buchungen überstehen den Wechsel der Weltinstanz.
        Must(Planned()&&V.Finish().Ok&&V.F.Day==2&&V.F.Minutes<=480&&Planned(),"Beide Schichten am nächsten Morgen vorgemerkt");  // ↳ Erst die Probe selbst beendet den Tag.
        decimal dawn=V.F.Money;V.Advance((480-V.F.Minutes)/Valley.ClockRate);  // ↳ Trennt andere Tageskosten von der Lohnzahlung.
        Must(V.WagesToday==0&&V.Payroll.Count==2&&V.F.Money==dawn,"Keine Vorauszahlung am zweiten Morgen");  // ↳ Noch hat die nächste Schicht nicht begonnen.
        V.Advance(.05/Valley.ClockRate);  // ↳ Der erste Zeitschritt ab acht Uhr startet beide Einsätze.
        Must(V.StaffTotals.Shifts==4&&V.Crew.All(w=>w.OnDuty&&w.Booked==null)&&V.Payroll.Count==4&&V.WagesToday==22.32m&&V.F.Money==dawn-22.32m,"Am zweiten Tag genau zwei neue Löhne");  // ↳ Prüft die Folgekosten ohne neue Einstellungen.
        GD.Print($"OK FOLGESCHICHT 3D · {clicks} Organisationsgesten am Vortag · 2 Bestätigungen · 0 weitere Gesten zum Dienstbeginn · 4 und 2 Stunden ab 08 Uhr · 22,32 €");  // ↳ Vergleicht die Planung, keine zweite identische Pflegerunde.
    }  // ↳ Ende der Folgeprobe.
    IEnumerable<int> CareComparisonChecks(){  // ↳ Zählt vollständige simulierte Gesten, keine menschliche Bedienzeit.
        phase="Pflegevergleich";  // ↳ Trennt den gemeinsamen Versuchsaufbau von der vorigen Punktpflege.
        LoadWorld(Valley.Create(263));V.F.Seeds["radish"]=6;  // ↳ Legt einen eigenen Testhof mit Platz für beide Schichtlöhne an.
        Must(V.Area("hoe",new(0,0),new(4,2)).Ok,"Sechs Beete");Drain();  // ↳ Drei nebeneinander und zwei Reihen.
        Must(V.Area("sow",new(0,0),new(4,2),"radish").Ok,"Sechs Radieschenbeete");Drain();  // ↳ Erst alle Kulturen anlegen.
        int[] ids=V.F.Tiles.Select(t=>t.Id).Order().ToArray(),moisture=[15,15,5,0,0,45];  // ↳ Die letzte Fläche braucht nur Jäten.
        V.F.Money=100;Must(ids.Length==6&&V.F.Day==1&&V.F.Minutes<480&&V.SaveMorningSettings(new(Keep:52)).Ok,"Pflegeprofil vor acht Uhr");  // ↳ Bei 72 Litern bleiben 20 frei.
        for(int i=0;i<ids.Length;i++){  // ↳ Dieselben fünf Mindestgaben und eine getrennte Pflegeaufgabe für alle Wege.
            var t=V.F.Find(ids[i])!;t.Soil.SetMoisture(moisture[i]);t.Weed=i==5;  // ↳ Richtet den gemeinsamen Ausgangszustand genau einmal ein.
        }  // ↳ Ende der Versuchsvorbereitung.
        var start=ValleyStore.Encode(V);  // ↳ Drei unabhängige Kopien, ohne fremde Speicherplätze zu verwenden.
        List<string> rows=[];  // ↳ Nur vollständig geprüfte Durchläufe zusammen ausgeben.
        int gestures=0;  // ↳ Ein Klick besteht aus Drücken und Loslassen.
        IEnumerable<int> Press(string label){  // ↳ Keine direkte Ausführung der hinterlegten Aktion.
            phase="Pflegevergleich · "+label;Must(Ui.HasAction(label),"Bedienfläche fehlt");  // ↳ Nur erreichbare Schaltflächen wählen.
            foreach(var frame in BrushClick(label))yield return frame;  // ↳ Den gesamten Eingabeweg des Ansichtsfensters benutzen.
            gestures++;  // ↳ Zwischenbilder zählen nicht als weitere Eingriffe.
        }  // ↳ Ende der gezählten Schaltfläche.
        foreach(string path in new[]{"Einzelpflege","Morgenrunde","Team"}){  // ↳ Die Sammelaktion bleibt als eigener Vergleich sichtbar.
            bool team=path=="Team";gestures=0;  // ↳ Zählt die Schichtorganisation zunächst getrennt.
            LoadWorld(ValleyStore.Decode(start));  // ↳ Auch die erste Variante beginnt nach dem Laden.
            World.Focus(new(3,0,2),20);World.Pitch=1.1f;World.Yaw=0;World.Camera(V,0,true);yield return 0;  // ↳ Alle sechs Beetanker sind im Blick.
            if(team){  // ↳ Die erste Organisation umfasst Einstellung, Schichtwahl und Schließen des Fensters.
                foreach(string label in new[]{"Mehr","Personal","Einstellen Aushilfe auf Abruf","Schicht heute buchen","Personal Bewerbungen","Bewerbung enno","Einstellen Aushilfe auf Abruf",  // ↳ Die erste Bewerbung ist bereits ausgewählt.
                    "Dauer früher","Dauer früher","Dauer früher","Dauer früher","Schicht heute buchen","×"})  // ↳ Die zweite Kraft erhält zwei statt vier Stunden.
                    foreach(var frame in Press(label))yield return frame;  // ↳ Auch die vier halbstündigen Änderungen einzeln zählen.
                Must(Panel==""&&V.Employee("tomke") is {Auto:true,Booked:{Start:480,Minutes:240}}&&V.Employee("enno") is {Auto:true,Booked:{Start:480,Minutes:120}},"Zwei selbstständige Kräfte ab acht Uhr");  // ↳ Keine nachträgliche Umstellung im Kern.
            }  // ↳ Ende der Schichtorganisation.
            int setup=gestures;gestures=0;  // ↳ Die Vorbereitung wird im Gesamtaufwand mitgeführt.
            V.Advance((480-V.F.Minutes)/Valley.ClockRate);  // ↳ Am Beginn der ersten Schicht noch vor deren erstem Arbeitsschritt vergleichen.
            var plan=V.PlanMorning(V.MorningSettings);  // ↳ Prüft die gleiche Aufgabe unabhängig vom späteren Bedienweg.
            Must(Math.Abs(V.F.Minutes-480)<.00001&&V.F.Money==100&&V.Payroll.Count==0&&V.S.Water.Total==0&&V.S.Water.Can+V.S.Water.Well==72,"Gleicher Beginn ohne Vorabbuchung");  // ↳ Erst nach Erreichen des Schichtbeginns darf Lohn fließen.
            Must(plan.Water==19&&plan.Beds.Count(b=>b.Litres>0)==5&&plan.Beds.Single(b=>b.Id==ids[5]).Weed,"Fünf Wasserziele und ein Jätauftrag");  // ↳ Die Vorschau muss denselben Bedarf treffen.
            if(path=="Einzelpflege"){  // ↳ Bewusst die Einzelklicks und keine Flächengeste verwenden.
                foreach(string label in new[]{"Gießen","Exakt bis Bedarf"})foreach(var frame in Press(label))yield return frame;  // ↳ Die gerundete Handgabe würde mehr Wasser benötigen.
                for(int i=0;i<ids.Length;i++){  // ↳ Fünfmal gießen und nur am sechsten Standort jäten.
                    if(i==5)foreach(var frame in Press("Jäten"))yield return frame;  // ↳ Der Werkzeugwechsel zählt ebenfalls.
                    var c=V.By(ids[i])!.At;var point=BrushPoint(c.X,c.Z);  // ↳ Die projizierte Weltposition muss frei von Bedienelementen sein.
                    BrushEvent(point,true);yield return 0;BrushEvent(point,false);yield return 0;gestures++;  // ↳ Je Beet genau eine abgeschlossene Mausgeste.
                }  // ↳ Ende der manuellen Auftragsfolge.
            }else if(!team){  // ↳ Die Morgenrunde vermeidet wiederholte Beetklicks ebenfalls ohne Personal.
                foreach(string label in new[]{"Schnell jobs","Morgenrunde","Runde starten"})foreach(var frame in Press(label))yield return frame;  // ↳ Die vorbereitete Rücklage unverändert verwenden.
            }  // ↳ Personal beginnt allein durch den zuvor gebuchten Dienst.
            phase="Pflegevergleich · "+path;  // ↳ Bei abweichender Ausführung den betroffenen Weg ausgeben.
            Must(V.S.Water.Total==0&&V.F.Minutes<480.00001,"Noch keine Pflege vor Ausführung");  // ↳ Eingabebilder selbst rücken die Prüfuhr nicht vor.
            if(team){  // ↳ Die Belegung im laufenden Dienst prüfen, ohne eine zweite Pflege anzufordern.
                V.Advance(.05/Valley.ClockRate);  // ↳ Beide Schichten beginnen im ersten Arbeitsschritt.
                var can=V.Employee("tomke")!;var weed=V.Employee("enno")!;  // ↳ Ermittelt die tatsächlich gewählten Tätigkeiten.
                int busy=can.Body.Jobs.Single(j=>j.Tool=="water").Id;  // ↳ Ein Gießauftrag kann mehrere Füllwege umfassen.
                Must(V.CanHolder==can&&weed.Body.Jobs.Single() is {Tool:"weed"} weeding&&weeding.Id==ids[5]&&!V.ActionsAt(ids.First(id=>id!=busy)).Single(a=>a.Key=="water").Ready,"Kanne reserviert und Jäten eindeutig vergeben");  // ↳ Die andere freie Wasserstelle bleibt für die eigene Hand gesperrt.
                Must(V.Payroll.Count==2&&V.WagesToday==22.32m,"Lohn bei Schichtbeginn");  // ↳ Kein Betrag pro Handgriff.
            }else{  // ↳ Beide Wege ohne Personal sollen genau dieselben Zielkennungen gebunden haben.
                var jobs=V.Player.Jobs.Where(j=>j.Tool=="water").ToArray();  // ↳ Nachfüllen ist kein zusätzlicher Eingriff.
                Must(jobs.Length==5&&jobs.All(j=>j.DoseLitres==0)&&jobs.Select(j=>j.Id).ToHashSet().SetEquals(ids.Take(5))&&V.Player.Jobs.Single(j=>j.Tool=="weed").Id==ids[5],"Exakte Gaben und ein Jätauftrag");  // ↳ Verhindert Doppelzählungen bei gleicher Gesamtmenge.
            }  // ↳ Ende der Belegungsprobe.
            var pending=ValleyStore.Encode(V);var reloaded=ValleyStore.Decode(pending);  // ↳ Alle offenen Ziele nach dem Speichern neu auflösen.
            if(team)foreach(var frame in NextShiftChecks())yield return frame;  // ↳ Der gespeicherte Ausgangszustand bleibt für die Ersttagsprobe unverändert.
            Must(pending.SequenceEqual(ValleyStore.Encode(reloaded)),"Laufende Aufträge nach Laden");LoadWorld(reloaded);yield return 0;  // ↳ Der Prüfstand darf weder Auftrag noch Lohn verlieren.
            bool Done()=>!V.Busy&&(!team||V.StaffTotals.Tasks>=6)&&ids.All(id=>V.F.Find(id) is {Weed:false} t&&V.Game.Wet(t));  // ↳ Ende beim tatsächlichen Abschluss der sechsten Pflege.
            for(int i=0;i<2400&&!Done();i++)V.Advance(.05/Valley.ClockRate);  // ↳ Eine gemeinsame Auflösung von 0,05 Spielminuten, höchstens bis zum ersten Schichtende.
            double elapsed=V.F.Minutes-480;  // ↳ Dienstbeginn bis zum Ergebnis ohne Leerlauf nach der Pflege.
            Must(Done()&&elapsed>0&&ids.All(id=>V.F.Find(id)!.Soil.ExactMoisture==45),"Gleiche Feuchte an allen sechs Beeten");  // ↳ Die Summe allein würde ungleiche Gaben verdecken.
            if(team){  // ↳ Auch der Rest beider Schichten darf keine zweite Pflege auslösen.
                V.Advance((721-V.F.Minutes)/Valley.ClockRate);  // ↳ Bis nach dem späteren Schichtende um zwölf Uhr.
                Must(V.Crew.All(w=>!w.OnDuty)&&V.CanHolder==null&&V.StaffTotals.Tasks==6&&V.Payroll.Count==2,"Schichtende ohne zweite Abrechnung");  // ↳ Fünf Wasseraufträge und einmal Jäten.
            }  // ↳ Ende der Schichtkontrolle.
            decimal wage=team?22.32m:0;  // ↳ Die gebuchten Stunden zählen vollständig, auch bei früherem Pflegeende.
            Must(V.F.Money==100-wage&&V.WagesToday==wage&&V.S.Water.Total==19&&V.S.Water.Well+V.S.Water.Can==53,"Ein Liter frei neben 52 Litern Rücklage");  // ↳ Verbrauch und Kosten getrennt vergleichen.
            rows.Add($"{path} · Pflege {gestures}, Organisation {setup}, zusammen {gestures+setup} Gesten · {elapsed:F2} Spielminuten · {wage:F2} € Lohn");  // ↳ Nur tatsächlich durchlaufene Gesten ausgeben.
        }  // ↳ Ende der drei Bedienwege.
        GD.Print("OK PFLEGEVERGLEICH 3D · Tag 1 ab 08 Uhr · fünfmal Gießen mit 19 l und einmal Jäten · ",string.Join(" / ",rows)," · simulierte Eingaben, persönliche Bedienzeit und 25-Prozent-Ziel offen");  // ↳ Kein Ersatz für eine persönliche Spielprobe.
    }  // ↳ Ende des Bedienvergleichs.

    IEnumerable<int> CarePointChecks(){  // ↳ Zwei äußere Beete erhalten Arbeit, die passende Fläche dazwischen bleibt unberührt.
        void FocusBeds(){  // ↳ Nach einem Wechsel aus dem Arbeitsplan wieder auf dieselbe Wiese blicken.
            World.Focus(new(3,0,1),20);World.Pitch=1.15f;World.Yaw=0;World.Camera(V,0,true);  // ↳ Hält die drei Ziele abseits der Menüfläche.
        }
        IEnumerable<int> Select(int x,bool shift=false){  // ↳ Bedient die Welt über den echten Zeigerpfad des Spielfensters.
            var p=BrushPoint(x,0);  // ↳ Projiziert eine Stelle im Beet auf den aktuellen Bildschirm.
            BrushEvent(p,true,shift);yield return 0;  // ↳ Drückt die linke Maustaste mit dem gewünschten Umschaltzustand.
            BrushEvent(p,false,shift);yield return 0;  // ↳ Auch das Loslassen gelangt an die Bedienung.
        }
        foreach(string tool in new[]{"weed","feed","water","harvest"}){  // ↳ Der erste Hofwechsel verwirft eine noch nicht bestätigte Auswahl.
            LoadWorld(Valley.Create(263));V.F.Seeds["radish"]=6;V.F.Items["compost"]=3;  // ↳ Gleiche Beetkennungen und ausreichend Vorrat auf jedem neuen Hof.
            Must(V.Area("hoe",new(0,0),new(4,0)).Ok,"Drei Beete für die Punktpflege");Drain();  // ↳ Legt die Flächen regulär an.
            Must(V.Area("sow",new(0,0),new(4,0),"radish").Ok,"Drei gleichartige Kulturen");Drain();  // ↳ Keine Vorauswahl über unterschiedliche Sorten.
            var beds=V.F.Tiles.OrderBy(t=>t.X).ToArray();  // ↳ Von links nach rechts, unabhängig von der Auftragsreihenfolge.
            Must(beds.Length==3,"Drei getrennte Pflegeziele");  // ↳ Das mittlere Beet dient als Gegenprobe.
            foreach(var t in beds){  // ↳ Erzeugt auf allen drei Flächen denselben Bedarf.
                t.Weed=tool!="harvest";  // ↳ Beim Gießen und Düngen darf die Runde nicht zugleich jäten.
                if(tool=="harvest")t.Age=t.Definition.Days;  // ↳ Nur die Ernteprobe beginnt mit reifen Radieschen.
            }
            int[] targets=[beds[0].Id,beds[2].Id];  // ↳ Die Auswahl lässt das mittlere Beet ausdrücklich aus.
            int stock=V.Stock,bags=V.F.Items["compost"];decimal water=V.S.Water.Total;  // ↳ Vorräte vor der ersten Vorschau festhalten.
            decimal litres=tool=="water"?beds.Where(t=>targets.Contains(t.Id)).Sum(t=>V.S.Water.Required(t,null,0)):0;  // ↳ Erwartet genau die beiden Bedarfsgaben.
            int units=tool=="harvest"?beds.Where(t=>targets.Contains(t.Id)).Sum(t=>V.Game.HarvestUnits(t)):0;  // ↳ Berechnet den erwarteten Ertrag vor dem Abräumen.
            SwitchTool(tool);FocusBeds();yield return 0;  // ↳ Jedes Werkzeug muss selbst zur Punktauswahl führen.
            foreach(var frame in BrushClick("Pflegepunkte"))yield return frame;  // ↳ Öffnet die leere Auswahl ohne sofortige Arbeit.
            Must(Panel=="morning"&&Tool=="look"&&Frozen&&!Ui.HasAction("Runde starten")&&!Ui.HasAction("Auswahl prüfen"),tool+" startet ohne übernommene Ziele");  // ↳ Keine veralteten Kennungen nach dem Hofwechsel.
            FocusBeds();yield return 0;  // ↳ Zentriert die Anzeige nach dem Öffnen des Fensters.
            if(tool=="weed"){  // ↳ Erprobt die Korrekturen vor der ersten Übergabe.
                foreach(var frame in Select(2))yield return frame;  // ↳ Zunächst das mittlere Beet auswählen.
                Must(Ui.HasAction("Auswahl prüfen"),"Punkt fehlt nach dem Klick");  // ↳ Ein Klick zählt genau einmal.
                foreach(var frame in Select(3))yield return frame;  // ↳ Eine andere Stelle desselben Beets hebt die Auswahl auf.
                Must(!Ui.HasAction("Auswahl prüfen"),"Wiederholter Klick muss das Beet entfernen");  // ↳ Keine doppelte Beauftragung.
                foreach(var frame in Select(2))yield return frame;  // ↳ Bereitet die ausdrückliche Abwahl vor.
                foreach(var frame in Select(2,true))yield return frame;  // ↳ Entfernt mit gedrückter Umschalttaste.
                Must(!Ui.HasAction("Auswahl prüfen"),"Umschaltklick entfernt den Punkt");  // ↳ Die Liste ist wieder leer.
                foreach(var frame in Select(2))yield return frame;  // ↳ Prüft die Schaltfläche für die letzte Auswahl.
                Hit("Punkt zurück");yield return 0;Must(!Ui.HasAction("Auswahl prüfen"),"Rücknahme per Schaltfläche");  // ↳ Keine Restmarkierung.
                foreach(var frame in Select(2))yield return frame;  // ↳ Prüft denselben Weg mit der Tastatur.
                KeyPress(Key.Z,true);yield return 0;Must(!Ui.HasAction("Auswahl prüfen"),"Rücknahme mit Strg und Z");  // ↳ Die globale Zonenfunktion darf nicht auslösen.
            }
            foreach(var frame in Select(0))yield return frame;  // ↳ Erst das linke Ziel zum Prüfen übergeben.
            Hit("Auswahl prüfen");yield return 0;  // ↳ Die Morgenrunde ist noch kein Auftrag.
            Must(Ui.HasAction("Punkte wählen")&&Ui.HasAction("Runde starten")&&!V.Busy,"Einzelziel prüfen und ändern");  // ↳ Die Auswahl kann ohne Verlust geändert werden.
            Hit("Punkte wählen");yield return 0;FocusBeds();yield return 0;  // ↳ Kehrt zum bestehenden Entwurf zurück.
            foreach(var frame in Select(4))yield return frame;  // ↳ Ergänzt rechts ein zweites Ziel jenseits der freien Lücke.
            Hit("Auswahl prüfen");yield return 0;  // ↳ Erst die gemeinsame Vorschau zeigt beide Ziele.
            Must(!V.Busy&&V.Stock==stock&&V.S.Water.Total==water&&V.F.Items["compost"]==bags&&beds.All(t=>!t.Feed&&t.Crop=="radish"&&t.Weed==(tool!="harvest")),tool+" verbraucht in der Vorschau nichts");  // ↳ Auch das Zurückwechseln erzeugt keinen Nebenauftrag.
            Hit("Runde starten");  // ↳ Prüft die erteilten Arbeiten noch vor dem ersten Simulationsschritt.
            var jobs=V.Player.Jobs;  // ↳ Der Arbeitsplan muss genau zwei verschiedene Bereiche nennen.
            Must(jobs.Count==2&&jobs.All(j=>j.Tool==tool)&&jobs.Select(j=>j.Id).ToHashSet().SetEquals(targets),tool+" nur auf den beiden gewählten Beeten");  // ↳ Kein Rechteck und keine Mehrfachbuchung.
            Drain();yield return 0;  // ↳ Die Figur arbeitet den vollständigen Auftrag ab.
            Must(V.Stock==stock+units&&V.S.Water.Total==water+litres&&V.F.Items["compost"]==bags-(tool=="feed"?2:0),tool+" verbucht nur die freigegebene Menge");  // ↳ Vergleicht jeden Vorrat mit dem Ausgangszustand.
            foreach(var t in beds){  // ↳ Belegt auch den Zustand des ausgesparten Beetes.
                bool chosen=targets.Contains(t.Id);  // ↳ Alle drei Beete wären für das jeweilige Werkzeug geeignet.
                Must(t.Feed==(chosen&&tool=="feed")&&t.Weed==(tool!="harvest"&&(!chosen||tool!="weed"))&&(t.Crop=="")==(chosen&&tool=="harvest"),tool+" verändert nur gewählte Pflanzen");  // ↳ Erkennt zusätzliche Arbeiten an anderen Flächen.
                if(tool=="water")Must(V.Game.Wet(t)==chosen&&litres>0,"Nur die ausgewählten Beete erhalten Wasser");  // ↳ Das mittlere Beet bleibt trocken.
            }
            if(tool=="weed"){  // ↳ Lässt eine neue Auswahl beim Wechsel auf den nächsten Hof absichtlich offen.
                SwitchTool("feed");yield return 0;Hit("Pflegepunkte");yield return 0;FocusBeds();yield return 0;  // ↳ Auf dem alten Hof wird noch ein Punkt ausgewählt.
                foreach(var frame in Select(2))yield return frame;  // ↳ Derselbe Platz existiert auch im folgenden Hof.
                Must(Ui.HasAction("Auswahl prüfen")&&!V.Busy,"Offener Punkt vor dem Hofwechsel");  // ↳ Die nächste leere Liste muss durch den Wechsel entstehen.
            }
        }
        Open("");yield return 0;  // ↳ Hinterlässt für die nächste Probe kein offenes Menü.
        GD.Print("OK PFLEGEPUNKTE · Weltklick, Abwahl, Rücknahme, Hofwechsel und zwei getrennte Ziele für Jäten, Kompost, Wasser und Ernte");  // ↳ Meldet nur den vollständigen Bedienweg.
    }

    IEnumerable<int> DrySelectionChecks(){  // ↳ Verfolgt eine ungespeicherte Zwölferauswahl von der Geste bis zur letzten Gießgabe.
        LoadWorld(Valley.Create(263));V.F.Seeds["radish"]=12;yield return 0;  // ↳ Legt einen Vergleichshof mit ausreichend Saat an.
        Must(V.Area("hoe",new(0,0),new(6,4)).Ok,"Vier Beete in drei Reihen");Drain();  // ↳ Die Rechteckauswahl soll alle zwölf Grundflächen treffen.
        Must(V.Area("sow",new(0,0),new(6,4),"radish").Ok,"Radieschen für die Teilmenge");Drain();  // ↳ Alle Beete erhalten dieselbe Kultur und damit dasselbe Feuchteziel.
        var beds=V.F.Tiles.OrderBy(t=>t.Id).ToArray();  // ↳ Hält die Zuordnung unabhängig von der Besuchsreihenfolge fest.
        Must(beds.Length==12,"Zwölf besäte Beete");  // ↳ Keine unvollständige Auswahl zulassen.
        int[] moisture=[15,15,5,0,0,0,0,45,45,45,0,0];  // ↳ Zweimal 3, einmal 4 und viermal 4,5 Liter ergeben 28 Liter auf sieben offenen Beeten.
        for(int i=0;i<beds.Length;i++)beds[i].Soil.Moisture=moisture[i];  // ↳ Drei Beete sind feucht, die letzten beiden werden dem Personal zugeteilt.
        Must(V.Engage("tomke",Contract.Aushilfe).Ok&&V.SetDuties("tomke",0,false).Ok&&V.BookShift("tomke",V.F.Day,300,180).Ok,"Handvergabe");  // ↳ Verhindert zusätzliche selbstständige Aufträge.
        for(int i=0;i<200&&!V.Employee("tomke")!.OnDuty;i++)V.Advance(1/Valley.ClockRate);  // ↳ Wartet in Spielminuten auf die Schicht.
        foreach(var bed in beds.Skip(10)){  // ↳ Beide fremden Beete bleiben Teil der sichtbaren Auswahl.
            bed.Weed=true;  // ↳ Jäten belegt jeweils das Beet und lässt die Kanne frei.
            Must(V.AssignStaff("tomke","weed",bed.Id).Ok,"Zwei Personalbeete");  // ↳ Belegt das Ziel über die reguläre Personalvergabe.
        }  // ↳ Ende der Fremdvergabe.
        Must(V.SaveMorningSettings(new(Keep:52)).Ok,"52 Liter Rücklage");  // ↳ Von 72 Litern bleiben 20 frei.
        var direct=ValleyStore.Encode(V);  // ↳ Dieselbe Ausgangslage vor der getrennten Zonenprobe wiederherstellen.
        for(int attempt=0;attempt<2;attempt++){  // ↳ Erst verwerfen, dann denselben Auftrag freigeben.
            SwitchTool("water");yield return 0;Hit("Exakt bis Bedarf");yield return 0;  // ↳ Die exakte Gießvorgabe im normalen Werkzeug auswählen.
            World.Focus(new(4,0,3),23);World.Pitch=.93f;World.Yaw=0;World.Camera(V,0,true);yield return 0;  // ↳ Freie Sicht zwischen Werkzeug und Rand.
            Plot(0,0,7,5);yield return 0;  // ↳ Direkt über die zwölf Beete ziehen, ohne Zone und ohne Morgenrunde.
            Must(Panel=="morning"&&Frozen&&Ui.HasAction("Fläche gießen")&&!V.Busy&&V.S.Water.Total==0,"Freie Gießfläche nur als Vorschau");  // ↳ Die beiden Personalaufträge dürfen nicht übernommen werden.
            Ui.AuditPremium();  // ↳ Auch die neuen Schaltflächen auf Überdeckung prüfen.
            if(attempt==0){  // ↳ Die Wahl darf vollständig rückgängig sein.
                Hit("Fläche verwerfen");yield return 0;  // ↳ Zur Kanne zurückkehren.
                Must(Tool=="water"&&IrrigationLitres==0&&!V.Busy&&V.S.Water.Total==0,"Gießauswahl verworfen");  // ↳ Die Dosis bleibt erhalten.
            }  // ↳ Ende der Abbruchprobe.
        }  // ↳ Der zweite Entwurf ist weiterhin offen.
        Hit("Fläche gießen");yield return 0;  // ↳ Nur die bestätigte Teilmenge erteilen.
        Must(V.Player.Jobs.Count(j=>j.Tool=="water"&&j.DoseLitres==0)==5&&V.Player.Jobs.All(j=>j.Tool=="fill"||beds.Take(7).Any(t=>t.Id==j.Id)),"Direkte Teilmenge mit fünf eigenen Zielen");  // ↳ Versorgte und belegte Flächen bleiben frei.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;Drain();yield return 0;  // ↳ Den echten Auftrag nach dem Laden beenden.
        Must(!V.Busy,"Erste Flächengabe abgeschlossen");  // ↳ Vor der zweiten Bedienfolge keine Arbeit übernehmen.
        Must(V.S.Water.Total==19&&V.S.Water.Can+V.S.Water.Well==53,"Direkte Gießmenge nach Laden");  // ↳ Ein Liter bleibt zusätzlich zur Rücklage.
        GD.Print("OK FLÄCHENGABE 3D · Kanne, freie Auswahl, Abbruch, fünf Ziele, 19 l nach Laden");  // ↳ Die direkte Geste als eigenen Bedienweg ausweisen.
        LoadWorld(ValleyStore.Decode(direct));yield return 0;  // ↳ Die zweite Folge startet mit demselben Wasser und denselben Personalaufträgen.
        for(int pass=0;pass<3;pass++){  // ↳ Zuerst starten, erneut markieren und nach dem Abbruch neu entscheiden.
            SwitchTool("water");yield return 0;Hit("Exakt bis Bedarf");yield return 0;  // ↳ Das unveränderte Werkzeug verwenden.
            World.Focus(new(4,0,3),23);World.Pitch=.93f;World.Yaw=0;World.Camera(V,0,true);yield return 0;  // ↳ Nach jedem Gang die ganze Fläche sichtbar halten.
            Plot(0,0,7,5);yield return 0;  // ↳ Auch die erneute Auswahl geht über das Ziehen in der Welt.
            Must(Panel=="morning"&&Frozen&&V.S.Water.Total==0,"Erneute Geste immer zuerst prüfen");  // ↳ Ein angefangener Schritt ersetzt keine Zustimmung.
            if(pass==1){  // ↳ Die alte Warteschlange hat Vorrang.
                Must(!Ui.HasAction("Fläche gießen")&&Ui.Locked("Fläche gießen")&&Ui.HasAction("Zum Arbeitsplan"),"Laufende Gaben schützen");  // ↳ Bei knapper Reserve den unmittelbaren Rückweg zur vorhandenen Liste anbieten.
                Hit("Zum Arbeitsplan");yield return 0;  // ↳ Die geschützten Aufträge zuerst anzeigen.
                if(!Ui.HasAction("Abbrechen")){Hit("Arbeitsplan");yield return 0;}  // ↳ Aus der ausführlichen Liste zur Abbruchmöglichkeit wechseln.
                Hit("Abbrechen");yield return 0;  // ↳ Den normalen Abbruch während der Bewegung verwenden.
                LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;  // ↳ Auf dem noch offenen Schritt erneut beginnen.
                Must(!V.Busy&&V.Player.Next!=null&&V.S.Water.Total==0,"Abgebrochener Hinweg nach Laden");  // ↳ Die fremden Beete bleiben beim Personal.
            }else{  // ↳ Vor der ersten und vor der erneuten Zustimmung ist noch nichts gebucht.
                Must(!V.Busy&&Ui.HasAction("Fläche gießen"),"Teilrunde zur Freigabe");  // ↳ Die erneute Vorschau darf nicht alle Gaben stillschweigend starten.
                Hit("Fläche gießen");yield return 0;  // ↳ Dieselben fünf offenen Ziele ausdrücklich bestätigen.
                Must(V.Player.Jobs.Count(j=>j.Tool=="water")==5,"Fünf Gaben bestätigt");  // ↳ Kein zusätzliches Ziel durch das zweite Ziehen.
                if(pass==0){  // ↳ Vor der zweiten Geste einen echten Schritt beginnen.
                    for(int i=0;i<32&&V.Player.Next==null;i++)V.Advance(.05);  // ↳ Ein automatisch eingeschobener Brunnenweg ist ebenfalls ein Hinweg.
                    Must(V.Player.Next!=null,"Hinweg zur Gießfläche");  // ↳ Der Abbruch soll einen Restschritt übrig lassen.
                }  // ↳ Den letzten Auftrag erst nach der Prüfung ganz abarbeiten.
            }  // ↳ Ende der einzelnen Entscheidung.
        }  // ↳ Die letzte Bestätigung ausführen.
        Drain();yield return 0;  // ↳ Nur der letzte Auftrag darf die fünf Gaben verbuchen.
        Must(V.S.Water.Total==19&&V.S.Water.Can+V.S.Water.Well==53,"Keine zusätzliche Entnahme nach der Neuwahl");  // ↳ Die Rücklage wird auch nach dem sichtbaren Abbruch eingehalten.
        GD.Print("OK GIESSFORTSETZUNG 3D · zweite Geste, Arbeitsplan, Abbruch, Laden und Bestätigung · 19 l für fünf Ziele");  // ↳ Die vollständige Folge im normalen Morgenlauf nachweisen.
        LoadWorld(ValleyStore.Decode(direct));yield return 0;  // ↳ Die nachfolgende Zonenprobe erhält wieder den unberührten Hof.
        beds=V.F.Tiles.OrderBy(t=>t.Id).ToArray();  // ↳ Die Referenzen nach dem Laden neu auflösen.
        World.Focus(new(4,0,3),23);World.Pitch=.93f;World.Yaw=0;World.Camera(V,0,true);yield return 0;  // ↳ Hält die Fläche neben der Seitenleiste im Blick.
        KeyPress(Key.Z);yield return 0;  // ↳ Öffnet die Mehrfachauswahl.
        Choose("selection",1);yield return 0;  // ↳ Der Pinsel überstreicht dieselben Kennungen im Hin- und Rückweg.
        SketchInput(new(0,0),new(7,0),new(0,0));yield return 0;  // ↳ Berührt je Beet mehrere Meter derselben Oberfläche.
        Must(GroupIds.Count==4,"Mehrfachtreffer je Geste nur einmal umschalten");  // ↳ Die Rückbewegung darf nichts wieder abwählen.
        SketchInput(new(0,0),new(7,0));yield return 0;  // ↳ Eine neue Geste entfernt dieselben vier Beete.
        Must(GroupIds.Count==0,"Zweite Geste entfernt erste Reihe");  // ↳ Prüft die Grenze zwischen zwei Gesten.
        Choose("selection",0);yield return 0;Plot(0,0,7,5);yield return 0;  // ↳ Wählt alle zwölf Beete über ein einziges Rechteck.
        Must(GroupIds.SetEquals(beds.Select(t=>t.Id)),"Zwölf verschiedene Ziele");  // ↳ Prüft die genauen Kennungen vor der Planung.
        Hit("Bereich pflegen");yield return 0;  // ↳ Geht ohne gespeicherte Zone in die Morgenrunde.
        var quote=V.PlanMorning(V.MorningSettings,GroupIds);  // ↳ Prüft die Berechnung unabhängig vom Text der Schaltfläche.
        Must(quote.Beds.Count(b=>b.Litres>0)==5&&quote.Water==19&&quote.Stops.All(s=>beds.Take(7).Any(b=>b.Id==s.Job.Id)),  // ↳ Die günstigsten fünf vollständigen Gaben lassen einen Liter frei.
            "Fünf Gießziele aus sieben offenen Beeten");  // ↳ Weder Personal noch bereits versorgte Beete sind Gießziele.
        Must(!Ui.HasAction("Runde starten")&&Ui.HasAction("Teilmenge prüfen"),"Knappes Wasser braucht eine ausdrückliche Auswahl");  // ↳ Ein gewöhnlicher Start darf die Teilmenge nicht verdecken.
        Hit("Teilmenge prüfen");yield return 0;  // ↳ Öffnet zunächst nur die Wasserbilanz.
        Must(!V.Busy&&V.S.Water.Total==0&&Ui.HasAction("Teilmenge starten"),"Vorschau verbraucht kein Wasser");  // ↳ Ein zweiter, eindeutig benannter Klick ist nötig.
        Ui.AuditPremium();  // ↳ Prüft überlappende Bedienflächen der Teilmengenauswahl.
        Hit("Offenes Beet zeigen");yield return 0;  // ↳ Springt vom Engpass zum ersten trockenen Beet ohne Zuteilung.
        Must(Ui.HasAction("Pflege wechseln")&&!V.Busy,"Offenes Beet bleibt einzeln wählbar");  // ↳ Die Person kann die Auswahl noch ändern.
        Hit("Teilmenge prüfen");yield return 0;Hit("Teilmenge starten");yield return 0;  // ↳ Bestätigt die sichtbare Auswahl.
        Must(V.Player.Jobs.Count(j=>j.Tool=="water")==5&&V.Player.Jobs.Where(j=>j.Tool=="water").Select(j=>j.Id).Distinct().Count()==5,  // ↳ Ein zusätzlicher Weg zum Brunnen ist kein weiteres Gießziel.
            "Fünf eindeutige Gießaufträge");  // ↳ Keine Aufträge für doppelte Treffer.
        for(int i=0;i<300&&V.Player.Jobs.FirstOrDefault()?.Tool!="fill";i++)V.Advance(.05/Valley.ClockRate);  // ↳ Wartet in Spielminuten auf den Weg zur ersten Befüllung.
        Must(V.Player.Jobs.FirstOrDefault()?.Tool=="fill","Zur Befüllung unterwegs");  // ↳ Prüft die Unterbrechung vor dem Verbrauch.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;  // ↳ Setzt die bestätigte Teilmenge mit dem begonnenen Brunnenweg fort.
        Drain();yield return 0;  // ↳ Wartet auf die fünf Gießgaben einschließlich Brunnenweg.
        Must(V.S.Water.Total==19&&V.S.Water.Well+V.S.Water.Can==53&&beds.Take(7).Count(t=>!V.Game.Wet(V.F.Find(t.Id)!))==2,  // ↳ Rücklage und ein freier Liter bleiben erhalten, zwei der sieben Ziele bleiben offen.
            "Wasserbilanz nach der bestätigten Teilmenge");  // ↳ Vergleicht tatsächlichen Verbrauch mit der Vorhersage.
        Must(V.Group(beds.Select(t=>t.Id)).Ok,"Dieselbe Gruppe speichern");  // ↳ Prüft im Anschluss auch den direkten Gießknopf einer gespeicherten Zone.
        KeyPress(Key.Z);yield return 0;Hit("Zone gießen");yield return 0;  // ↳ Mit nur einem freien Liter wäre keine weitere volle Gabe möglich.
        Must(Panel=="morning"&&Ui.HasAction("Teilmenge prüfen")&&!V.Busy,"Zone öffnet nur die Vorschau");  // ↳ Verhindert einen ungeprüften Sammelauftrag.
        Hit("Teilmenge prüfen");yield return 0;  // ↳ Die Bilanz bleibt auch ohne mögliche Gießgabe einsehbar.
        Must(!Ui.HasAction("Teilmenge starten")&&V.S.Water.Total==19,"Zu wenig für eine weitere Gabe");  // ↳ Der Hinweis zur Rücklage bleibt erreichbar, der Start gesperrt.
        Open("");yield return 0;  // ↳ Verwirft die leere Folgeplanung.
        GD.Print("OK MORGEN Teilmenge 3D · zwölf Beete, sieben trocken, drei versorgt, zwei belegt, 28 l Bedarf, 20 l frei, fünf Ziele, 19 l verbraucht, 1 l frei");  // ↳ Meldet die Bedienprobe nur nach erfüllter Bilanz.
    }  // ↳ Ende von DrySelectionChecks.
}  // ↳ Ende von Main
