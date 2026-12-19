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
        foreach(var frame in CarePointChecks())yield return frame;  // ↳ Prüft die freie Auswahl ohne gespeicherte Zone.
    }  // ↳ Ende von MorningChecks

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
