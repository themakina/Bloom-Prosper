using Godot;  // ↳ Importiert Godot
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Main  // ↳ Definiert die Klasse Main
{  // ↳ Beginn von Main
    IEnumerable<int> MorningChecks(){  // ↳ Definiert MorningChecks mit Rückgabetyp IEnumerable<int>
        if(!Testing)throw new InvalidOperationException("Nur im isolierten Testhof.");  // ↳ Lehnt die Eingabe mit InvalidOperationException ab, falls !Testing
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
    }  // ↳ Ende von MorningChecks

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
