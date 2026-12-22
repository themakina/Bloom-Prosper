using Godot;  // ↳ Importiert Godot
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Main  // ↳ Definiert die Klasse Main
{  // ↳ Beginn von Main
    void TypeAmount(string id,string text){  // ↳ Definiert die Aktion TypeAmount
        var box=Ui.Widget<LineEdit>(id+".number");  // ↳ Initialisiert box mit Ui.Widget<LineEdit>(id+".number")
        Must(box.IsVisibleInTree(),"Eingabe nicht sichtbar: "+id);  // ↳ Prüft box.IsVisibleInTree()
        box.GrabFocus();box.Text=text;  // ↳ Ruft box.GrabFocus auf
        box.EmitSignal(LineEdit.SignalName.TextChanged,text);  // ↳ Ruft box.EmitSignal auf
    }  // ↳ Ende von TypeAmount

    IEnumerable<int> QualityChecks(){  // ↳ Definiert QualityChecks mit Rückgabetyp IEnumerable<int>
        if(!Testing)throw new InvalidOperationException("Nur im Testhof.");  // ↳ Lehnt die Eingabe mit InvalidOperationException ab, falls !Testing
        phase="Feindosis";  // ↳ Setzt phase auf "Feindosis"
        LoadWorld(Valley.Create(263));yield return 0;  // ↳ Ruft LoadWorld mit Valley.Create(263) auf
        Cell c=new(7,4);  // ↳ Initialisiert c mit eine neue Instanz mit (7,4)
        Must(V.Order("hoe",c).Ok,"Beet");Drain();  // ↳ Prüft „Beet“
        Must(V.Order("sow",c,"radish").Ok,"Saat");Drain();yield return 0;  // ↳ Prüft „Saat“
        Hit("Gießen");yield return 0;Hit("Liter je Beet");yield return 0;  // ↳ Löst „Gießen“ im Test aus
        TypeAmount("water.litres","1,741");yield return 0;  // ↳ Ruft TypeAmount auf
        Use(c,c);Must(!V.Busy,"Falsche Genauigkeit");  // ↳ Ruft Use auf
        TypeAmount("water.litres","1.6");yield return 0;  // ↳ Ruft TypeAmount auf
        Ui.DismissEdit();Hit("water.litres.plus");yield return 0;  // ↳ Ruft Ui.DismissEdit auf
        Must(IrrigationLitres==1.7m&&V.S.Water.Total==0,"Zehntel literweise");  // ↳ Prüft „Zehntel literweise“
        Use(c,c);yield return 0;  // ↳ Ruft Use auf
        Must(V.Player.Jobs.Single().DoseLitres==1.7m,"Weltauftrag");  // ↳ Prüft „Weltauftrag“
        Hit("Schnell jobs");yield return 0;Hit("Gartenroute");yield return 0;  // ↳ Löst „Schnell jobs“ im Test aus
        Hit("Gießmenge");yield return 0;  // ↳ Löst „Gießmenge“ im Test aus
        TypeAmount("route.litres","1,8");yield return 0;  // ↳ Ruft TypeAmount auf
        Must(Ui.HasAction("Übernehmen"),"Entwurf");  // ↳ Prüft „Entwurf“
        TypeAmount("route.litres","12");yield return 0;  // ↳ Ruft TypeAmount auf
        Must(!Ui.HasAction("Übernehmen")&&V.Player.Jobs.Single().DoseLitres==1.7m,"Ungültiger Entwurf");  // ↳ Prüft „Ungültiger Entwurf“
        TypeAmount("route.litres","2,3");yield return 0;  // ↳ Ruft TypeAmount auf
        Hit("Übernehmen");yield return 0;Open("");Drain();  // ↳ Löst „Übernehmen“ im Test aus
        Must(V.S.Water.Total==2.3m&&V.F.Tiles.Single().Soil.Moisture==23,"Übernahme und Ausführung");  // ↳ Prüft „Übernahme und Ausführung“
        yield return 0;  // ↳ Gibt 0 als nächsten Wert aus
        Hit("Gießen");yield return 0;Hit("Exakt bis Bedarf");yield return 0;  // ↳ Löst „Gießen“ im Test aus
        Use(c,c);Drain();  // ↳ Ruft Use auf
        Must(V.S.Water.Total==4.5m&&V.F.Tiles.Single().Soil.Moisture==45,"Automatische Restgabe");  // ↳ Prüft „Automatische Restgabe“
        GD.Print("OK DOSIERUNG · 1.6 + 0,1 · Grenzwert · Entwurf · 2,3 + 2,2 l · Weltauftrag");  // ↳ Gibt "OK DOSIERUNG · 1.6 + 0,1 ·… aus
        Open("");yield return 0;  // ↳ Ruft Open mit "" auf
        foreach(var frame in KitchenRemovalChecks())yield return frame;  // ↳ Prüft neben dem gewöhnlichen Verkauf die ausdrückliche Verlustfreigabe.
        foreach(var frame in CreditChecks())yield return frame;  // ↳ Verarbeitet jedes frame aus CreditChecks()
        foreach(var frame in InspectionChecks())yield return frame;  // ↳ Verarbeitet jedes frame aus InspectionChecks()
        foreach(var frame in JourneyChecks())yield return frame;  // ↳ Verarbeitet jedes frame aus JourneyChecks()
        foreach(var frame in WorkListChecks())yield return frame;  // ↳ Arbeitsabläufe und gemeinsame Warnungen über echte Schaltflächen prüfen.
        foreach(var frame in MixtureChecks())yield return frame;  // ↳ Verarbeitet jedes frame aus MixtureChecks()
        foreach(var frame in FilterSupplyChecks())yield return frame;  // ↳ Die bisherige Pauschale getrennt vom neuen Anschluss prüfen.
        foreach(var frame in WellDeliveryChecks())yield return frame;  // ↳ Verarbeitet jedes frame aus WellDeliveryChecks()
        foreach(var frame in FieldChecks())yield return frame;  // ↳ Verarbeitet jedes frame aus FieldChecks()
        foreach(var frame in ShopChecks())yield return frame;  // ↳ Verarbeitet jedes frame aus ShopChecks()
        foreach(var frame in HallChecks())yield return frame;  // ↳ Verarbeitet jedes frame aus HallChecks()
    }  // ↳ Ende von QualityChecks
    IEnumerable<int> FieldChecks(){  // ↳ Definiert FieldChecks mit Rückgabetyp IEnumerable<int>
        phase="Beetvergleich";  // ↳ Setzt phase auf "Beetvergleich"
        LoadWorld(Valley.Create(263));yield return 0;  // ↳ Ruft LoadWorld mit Valley.Create(263) auf
        var a=new Cell(0,0);var b=new Cell(3,0);  // ↳ Initialisiert a mit ein neues Objekt vom Typ Cell
        Open("ledger");yield return 0;Hit("Beetvergleich");yield return 0;  // ↳ Ruft Open mit "ledger" auf
        Must(!Ui.HasAction("Beobachtung starten")&&Ui.HasAction("Saatgut wählen"),"Hilfe vor der ersten Saat");  // ↳ Prüft „Hilfe vor der ersten Saat“
        Open("");  // ↳ Ruft Open mit "" auf
        foreach(var cell in new[]{a,b}){  // ↳ Verarbeitet jedes cell aus new[]{a,b}
            Must(V.Order("hoe",cell).Ok,"Beet");Drain();  // ↳ Prüft „Beet“
            Must(V.Order("sow",cell,"radish").Ok,"Saat");Drain();  // ↳ Prüft „Saat“
        }  // ↳ Ende von Schleife über new[]{a,b}
        Open("ledger");yield return 0;Hit("Beetvergleich");yield return 0;  // ↳ Ruft Open mit "ledger" auf
        Choose("trial.topic",1);yield return 0;  // ↳ Ruft Choose auf
        Hit("Beobachtung starten");yield return 0;  // ↳ Löst „Beobachtung starten“ im Test aus
        Must(V.Diary.Trials!.Runs.Single().Question==TrialQuestion.Spacing,"Versuchsfrage");  // ↳ Prüft „Versuchsfrage“
        var pair=V.Diary.Trials.Runs.Single();  // ↳ Initialisiert pair mit den eindeutigen Treffer aus V.Diary.Trials.Runs
        World.Display(V,0,true);  // ↳ Ruft World.Display auf
        Must(World.HasMarker(pair.A.Id,'A')&&World.HasMarker(pair.B.Id,'B'),"Zwei Versuchsmarken");  // ↳ Prüft „Zwei Versuchsmarken“
        var before=ValleyStore.Encode(V);  // ↳ Initialisiert before mit ValleyStore.Encode(V)
        Hit("Beide auf Karte");yield return 0;  // ↳ Löst „Beide auf Karte“ im Test aus
        Must(Overlay=="trial"&&Tool=="look"&&before.SequenceEqual(ValleyStore.Encode(V)),"Karte ohne Buchung");  // ↳ Prüft „Karte ohne Buchung“
        Hit("Zum Vergleich");yield return 0;Hit("Zum Beet B");yield return 0;  // ↳ Löst „Zum Vergleich“ im Test aus
        Hit("Versuch öffnen");yield return 0;Hit("Zum Beet B");yield return 0;  // ↳ Löst „Versuch öffnen“ im Test aus
        Hit("Ausblenden");yield return 0;  // ↳ Löst „Ausblenden“ im Test aus
        Must(Panel=="info","Sprung zum beobachteten Beet");Open("");  // ↳ Prüft „Sprung zum beobachteten Beet“
        foreach(var cell in new[]{a,b}){Must(V.Irrigate(cell,cell,10).Ok,"Gießwasser");Drain();}  // ↳ Verarbeitet jedes cell aus new[]{a,b}
        Must(V.Finish().Ok&&V.Finish().Ok&&V.Order("harvest",a).Ok,"Referenzernte");Drain();  // ↳ Prüft „Referenzernte“
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;  // ↳ Ruft LoadWorld auf
        var trial=V.Diary.Trials!.Runs.Single();  // ↳ Initialisiert trial mit den eindeutigen Treffer aus V.Diary.Trials!.Runs
        World.Display(V,0,true);  // ↳ Ruft World.Display auf
        Must(!World.HasMarker(trial.A.Id,'A')&&World.HasMarker(trial.B.Id,'B'),"Nur zweites Versuchsschild");  // ↳ Prüft „Nur zweites Versuchsschild“
        Must(trial.Running&&trial.A.Harvest!=null&&trial.B.Harvest==null,"Zwischenstand mit halber Ernte");  // ↳ Prüft „Zwischenstand mit halber Ernte“
        Must(V.Order("harvest",b).Ok,"Vergleichsernte");Drain();  // ↳ Prüft „Vergleichsernte“
        Open("ledger");yield return 0;Hit("Beetvergleich");yield return 0;  // ↳ Ruft Open mit "ledger" auf
        World.Display(V,0,true);  // ↳ Ruft World.Display auf
        Must(!World.HasMarker(trial.B.Id,'B'),"Kennzeichnung nach der Ernte entfernen");  // ↳ Prüft „Kennzeichnung nach der Ernte entfernen“
        Must(trial.Completed&&!trial.Running&&trial.A.Water==10&&trial.B.Water==10,"Messwerte nach Laden");  // ↳ Prüft „Messwerte nach Laden“
        var result=ValleyStore.Encode(V);  // ↳ Initialisiert result mit ValleyStore.Encode(V)
        Hit("Kosten vergleichen");yield return 0;  // ↳ Löst „Kosten vergleichen“ im Test aus
        Must(Ui.HasAction("Zum Ergebnis")&&result.SequenceEqual(ValleyStore.Encode(V)),"Kostenvergleich ohne Buchung");  // ↳ Prüft „Kostenvergleich ohne Buchung“
        Hit("Zum Ergebnis");yield return 0;  // ↳ Löst „Zum Ergebnis“ im Test aus
        Hit("Chargenlager");yield return 0;  // ↳ Löst „Chargenlager“ im Test aus
        Must(Panel=="freight"&&V.F.Money==32&&V.S.Lots.Count==2,"Ernte ohne Verkauf");  // ↳ Prüft „Ernte ohne Verkauf“
        GD.Print("OK VERSUCHSKARTE · zwei 3D-Schilder → Doppelansicht → Inspektor → eine Marke nach Laden → keine nach der Ernte");  // ↳ Gibt "OK VERSUCHSKARTE · zwei… aus
        GD.Print("OK BEETVERGLEICH · Einstieg ohne Beete → Aussaat → Versuchsfrage → Beet B → erste Ernte → Laden → zweite Ernte → Kostenvergleich → zwei Chargen, 32,00 €");  // ↳ Gibt "OK BEETVERGLEICH · Einstieg… aus
    }  // ↳ Ende von FieldChecks
    IEnumerable<int> WellDeliveryChecks(){  // ↳ Definiert WellDeliveryChecks mit Rückgabetyp IEnumerable<int>
        phase="Wasserlieferung";  // ↳ Setzt phase auf "Wasserlieferung"
        var farm=Valley.Create(263);  // ↳ Initialisiert farm mit Valley.Create(263)
        farm.F.Money=200;  // ↳ Setzt farm.F.Money auf 200
        Must(farm.SetDryRule(3).Ok,"Trockenstufe");  // ↳ Prüft „Trockenstufe“
        for(int i=0;i<9;i++){  // ↳ Wiederholt den Schritt, solange i<9
            farm.F.Forecast="sun";  // ↳ Setzt farm.F.Forecast auf "sun"
            Must(farm.Finish().Ok,"Tagesabschluss");  // ↳ Prüft „Tagesabschluss“
        }  // ↳ Ende von Zählschleife
        LoadWorld(farm);yield return 0;  // ↳ Ruft LoadWorld mit farm auf
        Hit("Info 2");yield return 0;  // ↳ Löst „Info 2“ im Test aus
        Hit("Wasserlieferung");yield return 0;  // ↳ Löst „Wasserlieferung“ im Test aus
        var before=ValleyStore.Encode(V);  // ↳ Initialisiert before mit ValleyStore.Encode(V)
        decimal cash=V.F.Money,well=V.S.Water.Well;  // ↳ Legt cash, well vom Typ decimal an
        TypeAmount("well.delivery","2,5");yield return 0;  // ↳ Ruft TypeAmount auf
        Must(!Ui.HasAction("Lieferung prüfen"),"Nur ganze Lieferliter");  // ↳ Prüft „Nur ganze Lieferliter“
        TypeAmount("well.delivery","2");yield return 0;  // ↳ Ruft TypeAmount auf
        Hit("Lieferung prüfen");yield return 0;  // ↳ Löst „Lieferung prüfen“ im Test aus
        Hit("Lieferung abbrechen");yield return 0;  // ↳ Löst „Lieferung abbrechen“ im Test aus
        Must(before.SequenceEqual(ValleyStore.Encode(V)),"Absage verändert Hof");  // ↳ Prüft „Absage verändert Hof“
        Hit("Lieferung prüfen");yield return 0;  // ↳ Löst „Lieferung prüfen“ im Test aus
        Hit("Lieferung bestätigen");yield return 0;  // ↳ Löst „Lieferung bestätigen“ im Test aus
        Must(V.S.Water.Well==well+2&&V.F.Money==cash-.90m&&V.S.Dry!.Bought==2,"Lieferung einmalig gebucht");  // ↳ Prüft „Lieferung einmalig gebucht“
        Hit("Zum Wasserbuch");yield return 0;  // ↳ Löst „Zum Wasserbuch“ im Test aus
        Must(Ui.HasAction("Wasserbilanz beginnen"),"Bilanz bleibt freiwillig");  // ↳ Prüft „Bilanz bleibt freiwillig“
        Open("");yield return 0;  // ↳ Ruft Open mit "" auf
        GD.Print("OK BRUNNENLIEFERUNG · Info am Brunnen, Dezimalgrenze, Prüfung, Abbruch, 2 l für 0,90 €, Rückkehr ohne Aktivierung der Wasserbilanz");  // ↳ Gibt "OK BRUNNENLIEFERUNG · Info am… aus
    }  // ↳ Ende von WellDeliveryChecks

    IEnumerable<int> FilterSupplyChecks(){  // ↳ Vom eigenen Brunnen über die Vorschau bis zur gekühlten Charge.
        phase="Hofstrom im Wasserbuch";var farm=Valley.Create(263);farm.F.Money=600;  // ↳ Nur der neue Prüfhof erhält zusätzliches Startgeld.
        Must(farm.Build("shed",new(4,3)).Ok,"Schuppen am Hof");int id=farm.At(new(4,3))!.Id;  // ↳ Die Zuordnung bleibt nach dem Laden dieselbe.
        Must(farm.Install(id).Ok&&farm.Install(id,true).Ok&&farm.ConfigureCold(id,2,200).Ok,"Kühlung und Solardach");  // ↳ Den Einbau regulär bezahlen.
        farm.F.Forecast="cloud";Must(farm.Finish().Ok&&farm.InstallBattery(id).Ok,"Speicher am bewölkten Tag");  // ↳ Der neue Speicher ist leer.
        farm.F.Forecast="rain";Must(farm.Finish().Ok&&farm.Cold(id)!.Battery!.Charge==1,"Eine Kilowattstunde");  // ↳ Die Produktion des Vortags zählt.
        farm.F.Bag["apple"][1]+=12;farm.S.Lots.Add(new(farm.F.Next++,"apple",1,12,farm.F.Day,farm.F.Day+Valley.ShelfLife("apple")-1));  // ↳ Die Ernte steht zu Beginn im Haus.
        LoadWorld(farm);yield return 0;  // ↳ Beide Transporte über die normalen Wege ausführen.
        for(int i=0;i<2;i++){Must(V.Send(V.PlanFreight(new(0,id,6))).Ok,"Äpfel zum Schuppen");Drain();}  // ↳ Erst die eingelagerte Ware erzeugt den Kühlbedarf.
        Hit("Info 2");yield return 0;Hit("Wasserbuch");yield return 0;Hit("Wasserbilanz beginnen");yield return 0;  // ↳ Die Kostenrechnung benötigt eine aktivierte Bilanz.
        var cash=V.F.Money;Ui.Widget<CheckButton>("blend.filter").ButtonPressed=true;yield return 0;  // ↳ Die mobile Umkehrosmose wählen.
        TypeAmount("blend.well","8,5");yield return 0;Hit("Hofstrom");yield return 0;yield return 0;  // ↳ Die Stromwahl ist für diese Bestellung freiwillig.
        Must(Ui.FilterView is {Supply:null,Price:1.27m},"Bisheriger Dienst als Vorgabe");Choose("blend.power",1);yield return 0;yield return 0;  // ↳ Kein automatischer Zugriff auf den eigenen Speicher.
        Ui.Widget<HSlider>("blend.keep").Value=930;yield return 0;yield return 0;Ui.AuditPremium();  // ↳ Die spätere Kühlung erhält mindestens 930 Wh.
        Must(Ui.FilterView is {Price:1.25m,Supply:{Battery:.07m,Grid:.032m,Discount:.03m,GridCost:.01m}}&&Ui.FilterNight is {Cost:.19m,Discharge:.93m},"Preis und Nachtvorschau");  // ↳ Auch der Netzrest gehört zur Dienstabrechnung.
        Choose("blend.power",0);yield return 0;yield return 0;Must(Ui.FilterView is {Price:1.27m,Supply:null}&&Ui.FilterNight==null,"Abgewählt");  // ↳ Eine Rücknahme entfernt die Vorschau.
        Choose("blend.power",1);yield return 0;yield return 0;Ui.Widget<HSlider>("blend.keep").Value=930;yield return 0;  // ↳ Die Zuordnung ein zweites Mal bewusst vornehmen.
        Hit("Zur Mischung");yield return 0;yield return 0;Ui.AuditPremium();  // ↳ Die Preisangabe auf dem Weg zur Bestätigung erneut prüfen.
        Must(Ui.FilterView is {Price:1.25m,Supply.KeepWh:930}&&V.Cold(id)!.Battery!.Charge==1&&V.F.Money==cash,"Unverbindliche Rückkehr");  // ↳ Weder Geld noch Ladung bei der Auswahl verlieren.
        Hit("Mischung beauftragen");yield return 0;Must(V.Player.Jobs.Single().Supply?.Site==id&&V.F.Money==cash,"Bestätigte Fahrt");  // ↳ Der Brunnenauftrag führt genau diesen Anschluss mit.
        Open("");LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;Drain();  // ↳ Den Auftrag unterwegs laden und abschließen.
        Must(V.F.Money==cash-1.25m&&V.Cold(id)!.Battery!.Charge==.93m&&V.S.Water.Quality!.Power is {Battery:.07m,Grid:.032m},"Einmalige Gesamtbelastung");  // ↳ Die Wasserrechnung enthält den Netzrest.
        Must(V.Finish().Ok&&V.S.Flow!.Meter[0] is {FromBattery:.93m,Cost:.19m}&&V.F.Money==cash-1.44m,"Kühlstrom am Abend");  // ↳ Nicht noch einmal auf die verbrauchten 70 Wh zugreifen.
        GD.Print("OK FILTERSTROM 3D · Wasserbuch, Rückwahl, Netzrest und Nachtreserve, 1,25 € am Brunnen und 0,19 € Kühlstrom");  // ↳ Die beiden Zahlungen bleiben nachvollziehbar getrennt.
    }  // ↳ Alle bisherigen Proben verwenden eigene Spielstände.
    IEnumerable<int> MixtureChecks(){  // ↳ Definiert MixtureChecks mit Rückgabetyp IEnumerable<int>
        phase="Wasserbuch";  // ↳ Setzt phase auf "Wasserbuch"
        LoadWorld(Valley.Create(263));yield return 0;  // ↳ Ruft LoadWorld mit Valley.Create(263) auf
        var start=ValleyStore.Encode(V);  // ↳ Initialisiert start mit ValleyStore.Encode(V)
        Hit("Info 2");yield return 0;  // ↳ Löst „Info 2“ im Test aus
        Hit("Wasserbuch");yield return 0;  // ↳ Löst „Wasserbuch“ im Test aus
        Must(ValleyStore.Encode(V).SequenceEqual(start),"Wasserbuch nur ansehen");  // ↳ Prüft „Wasserbuch nur ansehen“
        Hit("Wasserbilanz beginnen");yield return 0;  // ↳ Löst „Wasserbilanz beginnen“ im Test aus
        var money=V.F.Money;  // ↳ Initialisiert money mit V.F.Money
        Ui.Widget<CheckButton>("blend.filter").ButtonPressed=true;yield return 0;  // ↳ Setzt Ui.Widget<CheckButton>("blend… auf true
        TypeAmount("blend.well","4,51");yield return 0;  // ↳ Ruft TypeAmount auf
        Must(!Ui.HasAction("Mischung beauftragen"),"Keine Drittstelle");  // ↳ Prüft „Keine Drittstelle“
        TypeAmount("blend.well","4.5");yield return 0;  // ↳ Ruft TypeAmount auf
        TypeAmount("blend.tank","2,1");yield return 0;  // ↳ Ruft TypeAmount auf
        Must(!Ui.HasAction("Mischung beauftragen"),"Tonne fehlt");  // ↳ Prüft „Tonne fehlt“
        TypeAmount("blend.tank","0");yield return 0;  // ↳ Ruft TypeAmount auf
        Hit("Merken");yield return 0;Hit("Zurücksetzen");yield return 0;  // ↳ Löst „Merken“ im Test aus
        Hit("Mein Profil");yield return 0;  // ↳ Löst „Mein Profil“ im Test aus
        Must(V.S.Water.Quality?.Favourite==new WaterRecipe(4.5m,0,true)&&V.F.Money==money&&V.S.Water.Can==0,"Profil ohne Buchung");  // ↳ Prüft „Profil ohne Buchung“
        Hit("Mischung beauftragen");yield return 0;  // ↳ Löst „Mischung beauftragen“ im Test aus
        Must(Panel=="jobs"&&V.Player.Jobs.Single().Tool=="purify"&&V.F.Money==money,"Weg zum Brunnen");  // ↳ Prüft „Weg zum Brunnen“
        V.Advance(.4);  // ↳ Rückt die Simulation um .4 vor
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));  // ↳ Ruft LoadWorld auf
        void Pose(string key){  // ↳ Definiert die lokale Funktion Pose
            for(int i=0;i<1000&&V.Player.Action!=key;i++)V.Advance(.05);  // ↳ Wiederholt den Schritt, solange i<1000&&V.Player.Action!=key
            Must(V.Player.Action==key,"Arbeit am Ziel "+key);  // ↳ Prüft V.Player.Action==key
            V.Advance(.9);World.Display(V,0,true);  // ↳ Rückt die Simulation um .9 vor
        }  // ↳ Ende von Pose
        Pose("purify");  // ↳ Ruft Pose mit "purify" auf
        Must(World.Actor(V.Player).FillingCan&&V.S.Water.Can==0&&V.F.Money==money,"Kanne vor der Übergabe");  // ↳ Prüft „Kanne vor der Übergabe“
        Drain();yield return 0;  // ↳ Ruft Drain auf
        Must(V.S.Water.Can==4.5m&&V.S.Water.Well==63&&V.F.Money==money-.79m,"Dienstleistung");  // ↳ Prüft „Dienstleistung“
        Hit("Gießen");yield return 0;Hit("Wasserbuch");yield return 0;  // ↳ Löst „Gießen“ im Test aus
        Hit("Proben");yield return 0;Choose("probe.place",1);yield return 0;  // ↳ Löst „Proben“ im Test aus
        Ui.Widget<CheckButton>("probe.lab").ButtonPressed=true;yield return 0;  // ↳ Setzt Ui.Widget<CheckButton>("probe… auf true
        Hit("Wasserprobe nehmen");Pose("water_sample");  // ↳ Löst „Wasserprobe nehmen“ im Test aus
        Must(World.Actor(V.Player).HandlingSample&&V.S.Water.Quality!.Samples.Count==0,"Probe erst nach der Entnahme");  // ↳ Prüft „Probe erst nach der Entnahme“
        Drain();yield return 0;  // ↳ Ruft Drain auf
        Must(V.S.Water.Quality!.Samples.Single().Lab&&V.F.Money==money-2.74m&&V.S.Water.Can==4.4m,"Laborgebühr und Probe");  // ↳ Prüft „Laborgebühr und Probe“
        Open("");var c=new Cell(0,0);  // ↳ Ruft Open mit "" auf
        Must(V.Order("hoe",c).Ok,"Beet");Drain();  // ↳ Prüft „Beet“
        Must(V.Order("sow",c,"radish").Ok,"Saat");Drain();  // ↳ Prüft „Saat“
        Must(V.Irrigate(c,c,4.4m).Ok,"Mischwasser");Drain();  // ↳ Prüft „Mischwasser“
        Inspect(V.At(c)!.Id,true);yield return 0;Hit("Bodenbilanz");yield return 0;  // ↳ Ruft Inspect auf
        decimal root=V.S.Water.Quality!.Root[V.At(c)!.Id];  // ↳ Initialisiert root mit V.S.Water.Quality!.Root[V.At(c)!.Id]
        Hit("Salzkarte");yield return 0;  // ↳ Löst „Salzkarte“ im Test aus
        Hit("Salzfilter");yield return 0;  // ↳ Löst „Salzfilter“ im Test aus
        Must(Overlay=="salt"&&Tool=="look"&&V.S.Water.Quality.Root[V.At(c)!.Id]==root,"Kartenfilter ohne Wirkung auf die Bilanz");  // ↳ Prüft „Kartenfilter ohne Wirkung auf die Bilanz“
        Hit("Wasserbuch");yield return 0;  // ↳ Löst „Wasserbuch“ im Test aus
        Hit("Salzbeet "+V.At(c)!.Id);yield return 0;  // ↳ Ruft Hit auf
        Must(Panel=="info"&&V.S.Water.Quality!.Root[V.At(c)!.Id]==.484m,"Rücksprung mit Salzfracht");  // ↳ Prüft „Rücksprung mit Salzfracht“
        Hit("Bodenbilanz");yield return 0;Hit("Bilanz");yield return 0;Hit("Proben");yield return 0;  // ↳ Löst „Bodenbilanz“ im Test aus
        Open("");yield return 0;  // ↳ Ruft Open mit "" auf
        GD.Print("OK WASSERKARTE · Kanne und Probengefäß während der Arbeit · Salzkarte, Filter und Rückkehr zum Beet");  // ↳ Gibt "OK WASSERKARTE · Kanne und… aus
        GD.Print("OK WASSERBUCH · Profil, Sperre ohne Tonne, 4,5 l Filtrat, Neustart auf dem Weg, Labor, 0,484 g im Beet und Rücksprung");  // ↳ Gibt "OK WASSERBUCH · Profil, Sperre… aus
    }  // ↳ Ende von MixtureChecks
    IEnumerable<int> WorkListChecks(){  // ↳ Den Profilwechsel zwischen zwei Ansichten und den Kartenverlauf erproben.
        LoadWorld(Valley.Create(263));yield return 0;  // ↳ Im frischen Hof gibt es keine alten Aufträge.
        bool previous=Desk.DetailedJobs;  // ↳ Das Testprofil nach der Probe zurücksetzen.
        KeyPress(Key.F4);yield return 0;  // ↳ Die verknüpfte Bedienung über die Tastatur öffnen.
        Ui.Widget<CheckButton>("work-list").ButtonPressed=true;yield return 0;  // ↳ Die neue Liste ausdrücklich aktivieren.
        Ui.AuditPremium();Hit("Speichern und schließen");yield return 0;  // ↳ Profil und erreichbare Bedienelemente prüfen.
        GetDesk(DeskSlot);Must(Desk.DetailedJobs,"Gespeicherte Arbeitsliste");  // ↳ Der Schalter überlebt ein erneutes Lesen des Profils.
        foreach(var at in new Cell[]{new(0,0),new(2,0),new(4,0),new(0,2)})Must(V.Order("hoe",at).Ok,"Auftrag "+at);  // ↳ Vier Aufträge benötigen eine zweite Seite.
        var before=ValleyStore.Encode(V);  // ↳ Die gesamte Auftragsfolge für die Gegenprobe sichern.
        KeyPress(Key.U);yield return 0;  // ↳ Den gespeicherten Einstieg verwenden.
        Must(Panel=="jobs"&&Ui.HasAction("Arbeitsziel 2"),"Drei Ziele der ersten Seite");  // ↳ Auch spätere Ziele stehen zur Wahl.
        Ui.AuditPremium();Hit("Weiter");yield return 0;  // ↳ Zum letzten Auftrag blättern.
        Must(!Ui.HasAction("Arbeitsziel 1"),"Nur ein letzter Auftrag");  // ↳ Keine unsichtbaren Klickflächen der Vorseite.
        Hit("Arbeitsplan");yield return 0;Hit("Arbeitsliste");yield return 0;  // ↳ Abbruch und Folgeplanung bleiben erreichbar.
        Hit("Arbeitsziel 0");yield return 0;  // ↳ Das Ziel ohne neuen Auftrag ansehen.
        Must(Panel==""&&before.SequenceEqual(ValleyStore.Encode(V)),"Blick ohne Umbuchung");  // ↳ Reihenfolge und Vorräte bleiben gleich.
        Desk.DetailedJobs=previous;PersistDesk();  // ↳ Die folgenden Proben verwenden ihr gewohntes Profil.
        GD.Print("OK ARBEITSLISTE 3D · F4 und U, vier Aufträge, Rückweg und Zielblick ohne Umbuchung, Möglichkeiten ohne Vorschau");  // ↳ Nur die tatsächlich geprüften Schritte ausgeben.
        LoadWorld(Valley.Create(263));Open("");yield return 0;  // ↳ Warnungen in einem unabhängigen Hof prüfen.
        var ids=V.S.Sites.Take(2).Select(b=>b.Id).ToArray();  // ↳ Gleichlautende Meldungen an getrennten Zielen unterscheiden.
        void Issue(int site){  // ↳ Das reale Meldungsregister mit einem gleichlautenden Anlass befüllen.
            V.AddNotice("Auftrag prüfen",BulletinKind.Warning,site,"garden");  // ↳ Wiederholungen gehen in denselben Tageszähler ein.
            Ui.Present(V.Notices[0]);  // ↳ Die Oberfläche erfährt von der Warnung.
        }  // ↳ Ende des Meldeschritts.
        Issue(ids[0]);Issue(ids[0]);yield return 0;  // ↳ Bereits vor dem ersten Anzeigen kommt ein zweiter Hinweis.
        Must(News[0].Count==2&&Ui.HasAction("Meldung später"),"Wartende Gruppe erhalten");  // ↳ Die Karte bleibt trotz neuem Datensatz erreichbar.
        Issue(ids[0]);yield return 0;Hit("Meldung später");yield return 0;  // ↳ Den sichtbaren Zähler fortschreiben und vertagen.
        Issue(ids[0]);yield return 0;Must(!Ui.HasAction("Meldung später"),"Keine Wiederholung nach Später");  // ↳ Die Karte darf sich nicht erneut aufdrängen.
        Issue(ids[1]);yield return 0;Hit("Meldung später");yield return 0;  // ↳ Ein zweites Ziel erhält seine eigene Karte.
        V.FlushNotes();LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;  // ↳ Nur den dauerhaften Verlauf laden.
        Must(!Ui.HasAction("Meldung später")&&News.Count(n=>n.Text=="Auftrag prüfen"&&!n.Read)==2&&News.Single(n=>n.Site==ids[0]&&n.Text=="Auftrag prüfen").Count==4,"Zwei getrennte Ziele im Verlauf");  // ↳ Zähler und Lesestatus überleben gemeinsam.
        Open("inbox");yield return 0;  // ↳ Posteingang mit dem Verlauf der beiden Ziele.
        Must(Ui.Widget<OptionButton>("notice").TooltipText.Contains("zu Waren, die dein Hof gerade nicht führt, stehen gelesen unter Handel",StringComparison.Ordinal),  // ↳ BP-137.01: Der Filter erklärt, warum fremde Marktmeldungen nicht als neu zählen.
            "Filter der Hofpost erklärt gelesene Marktmeldungen");  // ↳ Nennt die Stelle bei einem Fehler.
        Open("");yield return 0;  // ↳ Schließt den Posteingang wieder.
        GD.Print("OK HOFPOSTGRUPPE · Vier Hinweise auf ein Ziel, zweite Karte am anderen Ort, Später und Laden ohne Wiederholung, Filter erklärt gelesene Marktmeldungen");  // ↳ Keine Aussage über persönliche Wahrnehmung.
    }  // ↳ Ende der Arbeitslistenprobe.
    IEnumerable<int> JourneyChecks(){  // ↳ Definiert JourneyChecks mit Rückgabetyp IEnumerable<int>
        phase="Hofübersicht";  // ↳ Setzt phase auf "Hofübersicht"
        LoadWorld(Valley.Create(263));yield return 0;  // ↳ Ruft LoadWorld mit Valley.Create(263) auf
        var before=ValleyStore.Encode(V);  // ↳ Initialisiert before mit ValleyStore.Encode(V)
        Hit("Mehr");yield return 0;Hit("Möglichkeiten");yield return 0;  // ↳ Löst „Mehr“ im Test aus
        Hit("Möglichkeit sow");yield return 0;  // ↳ Löst „Möglichkeit sow“ im Test aus
        Hit("Ziel sow");yield return 0;  // ↳ Löst „Ziel sow“ im Test aus
        Must(Panel=="garden"&&Tool=="hoe"&&ValleyStore.Encode(V).SequenceEqual(before),"Einstieg ohne Buchung");  // ↳ Prüft „Einstieg ohne Buchung“
        Hit("Meterpinsel");yield return 0;  // ↳ Prüft die Saatfreischaltung weiter auf einem einzelnen Bodenmeter.
        Use(new(0,0),new(0,0));yield return 0;Hit("Beete anlegen");Drain();ObserveHof();yield return 0;  // ↳ Ruft Use auf
        Must(News.Any(n=>n.Path=="sow"&&!n.Read),"Saat neu");  // ↳ Prüft „Saat neu“
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;  // ↳ Ruft LoadWorld auf
        Hit("Mehr");yield return 0;Hit("Schnell inbox");yield return 0;Choose("notice",2);yield return 0;  // ↳ Löst „Mehr“ im Test aus
        Hit("Zur Möglichkeit");yield return 0;Hit("Ziel sow");yield return 0;  // ↳ Löst „Zur Möglichkeit“ im Test aus
        Must(Panel=="seeds"&&News.Single(n=>n.Path=="sow").Read,"Navigation nach Laden");  // ↳ Prüft „Navigation nach Laden“
        Hit("Radieschen");yield return 0;Use(new(0,0),new(0,0));Drain();ObserveHof();yield return 0;  // ↳ Löst „Radieschen“ im Test aus
        Must(V.F.Seeds["radish"]==3,"Aussaat mit einem Klick");  // ↳ Prüft „Aussaat mit einem Klick“
        void Type(string id,string value){  // ↳ Definiert die lokale Funktion Type
            var field=Ui.Widget<LineEdit>(id);  // ↳ Initialisiert field mit Ui.Widget<LineEdit>(id)
            field.GrabFocus();field.Text=value;field.EmitSignal(LineEdit.SignalName.TextChanged,value);  // ↳ Ruft field.GrabFocus auf
        }  // ↳ Ende von Type
        Hit("Mehr");yield return 0;Hit("Schnell find");yield return 0;Type("global","giessen");yield return 0;  // ↳ Löst „Mehr“ im Test aus
        Hit("Treffer Gezielt gießen");yield return 0;Hit("Ziel water");yield return 0;  // ↳ Löst „Treffer Gezielt gießen“ im Test aus
        Must(Panel=="waterplan"&&V.S.Water.Total==0,"Gießen ist nur ausgewählt");  // ↳ Prüft „Gießen ist nur ausgewählt“
        Hit("Mehr");yield return 0;Hit("Möglichkeiten");yield return 0;  // ↳ Löst „Mehr“ im Test aus
        Type("journey.find","kühlkette");yield return 0;Hit("Ziel cool");yield return 0;  // ↳ Ruft Type auf
        Must(Panel=="build"&&Plan=="shed"&&V.F.Money==32&&V.S.Sites.All(t=>t.Kind!="shed"),"Schuppen planen ohne Kapital");  // ↳ Prüft „Schuppen planen ohne Kapital“
        Hit("Mehr");yield return 0;Hit("Möglichkeiten");yield return 0;  // ↳ Löst „Mehr“ im Test aus
        Choose("journey.filter",4);yield return 0;  // ↳ Ruft Choose auf
        Must(Ui.HasAction("Möglichkeit tractor")&&!Ui.HasAction("Möglichkeit garden"),"Studien von Freischaltungen getrennt");  // ↳ Prüft „Studien von Freischaltungen getrennt“
        Choose("journey.filter",12);yield return 0;  // ↳ Bekannte und verfügbare Kapitel ohne Ausblick filtern.
        Must(!Ui.HasAction("Möglichkeit tractor")&&Ui.HasAction("Möglichkeit garden"),"Ohne Vorschau bleiben bekannte Wege");  // ↳ Ein echter Eintrag bleibt erreichbar.
        Choose("journey.filter",4);yield return 0;  // ↳ Den zuvor geprüften Filter wiederherstellen.
        Hit("Möglichkeit tractor");yield return 0;  // ↳ Löst „Möglichkeit tractor“ im Test aus
        Must(Ui.HasAction("Ziel tractor"),"Studie im gefilterten Verzeichnis öffnen");  // ↳ Prüft „Studie im gefilterten Verzeichnis öffnen“
        Hit("Hinweise anpassen");yield return 0;Ui.Widget<CheckButton>("post.Supply").ButtonPressed=false;  // ↳ Löst „Hinweise anpassen“ im Test aus
        Ui.Widget<CheckButton>("post.chime").ButtonPressed=false;yield return 0;  // ↳ Setzt Ui.Widget<CheckButton>("post… auf false
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;  // ↳ Ruft LoadWorld auf
        Must(!V.BulletinEnabled(BulletinKind.Supply)&&V.S.Guide?.Chime==false,"Persönliche Post");  // ↳ Prüft „Persönliche Post“
        GD.Print("OK HOFWEGE · Sperrgrund → Beet → Post → Laden → Saat → Suche → Gießen · Schuppenplanung ohne Kauf · Meldungseinstellungen gespeichert");  // ↳ Gibt "OK HOFWEGE · Sperrgrund → Beet… aus
    }  // ↳ Ende von JourneyChecks
    IEnumerable<int> BedSaleChecks(){  // ↳ Prüft die sichtbare Auswahl vom Beet bis zum Markt.
        phase="Beet und freie Hausware";  // ↳ Eigene Testwelt ohne Verbindung zum regulären Spielstand.
        LoadWorld(Valley.Create(263));yield return 0;  // ↳ Vorherige Warenwahl zurücksetzen.
        var at=new Cell(0,0);  // ↳ Die Kultur wird zunächst nur auf dem Beet vorhanden sein.
        Must(V.Order("hoe",at).Ok,"Beet anlegen");Drain();  // ↳ Beet über einen regulären Auftrag herstellen.
        Must(V.Order("sow",at,"radish").Ok,"Aussaat");Drain();  // ↳ Ernteziel vor dem ersten Wechsel festlegen.
        Must(V.Order("water",at).Ok,"Gießen");Drain();  // ↳ Bis zur Reife mit Wasser versorgen.
        Must(V.Finish().Ok&&V.Finish().Ok,"Wachstum");  // ↳ Die Ernte steht noch auf dem Beet.
        int bed=V.At(at)!.Id;  // ↳ Die Prüfung kehrt nach der Ernte zum selben Beet zurück.
        V.F.Bag["apple"][1]++;  // ↳ Einen anderen Hausbestand ohne Beetherkunft als Gegenprobe hinzufügen.
        V.S.Lots.Add(new(V.F.Next++,"apple",1,1,V.F.Day,V.F.Day+Valley.ShelfLife("apple")-1));  // ↳ Dieses Stück darf nicht automatisch an die Stelle der Beetkultur treten.
        Open("info");Selected=bed;yield return 0;  // ↳ Ausgangspunkt ist die Beetansicht.
        Hit("Handel");yield return 0;  // ↳ Verkaufsfenster über die normale Schaltfläche öffnen.
        Must(!Ui.HasAction("Zum Markt bringen")&&Amount==0,"Fremde Ware statt fehlender Ernte");  // ↳ Keine unbemerkte Auswahl des Apfels.
        Hit("Charge apple 1");yield return 0;  // ↳ Eine bewusste andere Auswahl bleibt möglich.
        Must(Ui.HasAction("Zum Markt bringen"),"Manuelle Warenwahl");  // ↳ Eine leere Beetwahl darf den Handel nicht sperren.
        Open("");Must(V.Order("harvest",at).Ok,"Ernte");Drain();  // ↳ Erst nach der Rückkehr liegt die Ware im Haus.
        var lot=V.S.Lots.Single(l=>l.Source==bed);  // ↳ Den tatsächlichen Ursprungsbeleg festhalten.
        Open("info");Selected=bed;yield return 0;  // ↳ Das Beet ist nun abgeerntet.
        Hit("Handel");yield return 0;  // ↳ Die ehemalige Apfelauswahl muss der Beetkultur weichen.
        Hit("Zum Markt bringen");yield return 0;  // ↳ Die Ware tatsächlich verladen und verkaufen.
        Must(V.Player.Dispatch is {Count:1} ids&&ids[0]==lot.Id,"Falsche Ladung");Drain();  // ↳ Genau die gewählte Ware folgt dem Verkaufsweg.
        Must(V.S.Flow!.Receipts.Single().Goods.Single().Source==bed&&V.S.Lots.Single().K=="apple","Beleg und Restbestand");  // ↳ Der Apfel bleibt liegen.
        GD.Print("OK BEETWAHL · ohne Ernte kein Fremdangebot · manuelle Auswahl · nach Ernte vom Beet zum Markt mit Beleg");  // ↳ Bestätigt den geprüften Bedienweg.
    }  // ↳ Ende der Bedienprobe.
    IEnumerable<int> InspectionChecks(){  // ↳ Definiert InspectionChecks mit Rückgabetyp IEnumerable<int>
        foreach(var frame in BedSaleChecks())yield return frame;  // ↳ Vor dem Sperrtest die Auswahl aus der Beetansicht prüfen.
        phase="Ernte bis Qualitätsprüfung";  // ↳ Setzt phase auf "Ernte bis Qualitätsprüfung"
        LoadWorld(Valley.Create(263));yield return 0;  // ↳ Ruft LoadWorld mit Valley.Create(263) auf
        var at=new Cell(0,0);  // ↳ Initialisiert at mit ein neues Objekt vom Typ Cell
        Must(V.Order("hoe",at).Ok,"Beet");Drain();  // ↳ Prüft „Beet“
        Must(V.Order("sow",at,"radish").Ok,"Saat");Drain();  // ↳ Prüft „Saat“
        Must(V.Irrigate(at,at,10).Ok,"Versorgung");Drain();  // ↳ Prüft „Versorgung“
        Must(V.Finish().Ok&&V.Finish().Ok&&V.Order("harvest",at).Ok,"Ernte");Drain();  // ↳ Prüft „Ernte“
        var lot=V.S.Lots.Single();  // ↳ Initialisiert lot mit den eindeutigen Treffer aus V.S.Lots
        Open("shop");yield return 0;Hit("Lieferungen");yield return 0;  // ↳ Ruft Open mit "shop" auf
        Hit("Chargen");yield return 0;Hit("Charge prüfen");yield return 0;  // ↳ Löst „Chargen“ im Test aus
        Ui.Widget<SpinBox>("qc.days.number").Value=30;yield return 0;  // ↳ Setzt Ui.Widget<SpinBox>("qc.days… auf 30
        Must(!Ui.HasAction("Menge Sperren")&&V.Standard.Days==1,"Vorschau sperrt keine Ware");  // ↳ Prüft „Vorschau sperrt keine Ware“
        Hit("Plan speichern");yield return 0;  // ↳ Löst „Plan speichern“ im Test aus
        Hit("Abweichungen auswählen");yield return 0;  // ↳ Löst „Abweichungen auswählen“ im Test aus
        Must(V.AvailableStock(lot.K,lot.Q)==lot.N,"Auswahl ist keine Buchung");  // ↳ Prüft „Auswahl ist keine Buchung“
        Hit(lot.N+" Stück sperren");yield return 0;  // ↳ Ruft Hit mit lot.N+" Stück sperren" auf
        Must(V.Stock==lot.N&&V.AvailableStock(lot.K,lot.Q)==0,"Aktiver Prüfplan");  // ↳ Prüft „Aktiver Prüfplan“
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;  // ↳ Ruft LoadWorld auf
        Open("shop");yield return 0;Hit("Sperre prüfen");yield return 0;  // ↳ Ruft Open mit "shop" auf
        Hit("Prüfverlauf");yield return 0;Hit("Prüfverlauf "+lot.Id);yield return 0;  // ↳ Löst „Prüfverlauf“ im Test aus
        Hit("Menge Freigeben");yield return 0;  // ↳ Löst „Menge Freigeben“ im Test aus
        Must(V.AvailableStock(lot.K,lot.Q)==lot.N&&V.FindLot(lot.Id)!.Until==lot.Until,"Frist und Menge nach Freigabe");  // ↳ Prüft „Frist und Menge nach Freigabe“
        Hit("Absatz vergleichen");yield return 0;  // ↳ Löst „Absatz vergleichen“ im Test aus
        var cash=V.F.Money;  // ↳ Initialisiert cash mit V.F.Money
        Hit("Absatz bestätigen");yield return 0;Drain();  // ↳ Löst „Absatz bestätigen“ im Test aus
        Must(V.F.Money>cash&&V.Stock==0&&V.S.Flow!.Receipts.First().Goods[0].Source==lot.Source,"Beleg mit Ursprung");  // ↳ Prüft „Beleg mit Ursprung“
        GD.Print("OK PRÜFPLAN · Radieschen · Sammelsperre · Laden · Prüfverlauf · Freigabe · Auslieferung mit Beleg");  // ↳ Gibt "OK PRÜFPLAN · Radieschen ·… aus
        Open("");yield return 0;  // ↳ Ruft Open mit "" auf
    }  // ↳ Ende von InspectionChecks
    IEnumerable<int> KitchenRemovalChecks(){  // ↳ Verfolgt beide Bedienwege bei großer Schrift bis zur tatsächlichen Entnahme.
        phase="Abbau der Einkochküche";int previous=Desk.Text;Desk.Text=120;  // ↳ Mengen müssen vor dem letzten Klick lesbar bleiben.
        var farm=Valley.Create(263);farm.F.Money=500;  // ↳ Der Testhof kann Küche und Trichter bezahlen.
        Must(farm.Build("kitchen",new(4,3)).Ok&&farm.BuyKitchenTool(Valley.JarFunnel).Ok,"Küche mit Einmachtrichter");  // ↳ Die Ausrüstung ist auch nach dem Abbau Eigentum des Hofs.
        var stove=farm.S.Workshops.Single();int id=stove.Id;  // ↳ Verwendet die echte Nummer des Aufbaus.
        stove.Rest=[new(){K="apfelmus",Q=1,Ml=35},new(){K="apfelgelee",Q=2,Ml=216}];  // ↳ Ein Teilrest und genug Gelee für ein weiteres Glas.
        var save=ValleyStore.Encode(farm);decimal cash=farm.F.Money;  // ↳ Prüft beide Zugänge unabhängig mit demselben gespeicherten Bestand.
        LoadWorld(ValleyStore.Decode(save));yield return 0;Inspect(id,true);yield return 0;  // ↳ Öffnet die normale Objektkarte.
        Hit("Abbauen");yield return 0;  // ↳ Die erste Wahl darf nur die Folge anzeigen.
        Must(Ui.PotWarning=="251 ml Topfrest gehen verloren"&&Ui.ControlTip("Bestätigen").Contains("35 ml")&&  // ↳ Gesamtmenge und die erste Teilfüllung sind sichtbar.
            Ui.ControlTip("Bestätigen").Contains("216 ml")&&V.KitchenLoss(id)?.Full==1,"Teilrest und volles Restglas getrennt");  // ↳ Auch die zweite Sorte kommt in der Warnung vor.
        Ui.AuditPremium();Hit("Behalten");yield return 0;  // ↳ Bricht die konkrete Abbauentscheidung ab.
        Must(!RemovePrompt&&Ui.HasAction("Abbauen")&&V.KitchenLoss(id)?.Ml==251&&V.F.Money==cash,"Behalten ohne Entnahme");  // ↳ Die Küche bleibt über die Karte bedienbar.
        Hit("Abbauen");yield return 0;Valley.RestOf(V.Stove(id)!,"apfelmus",1)!.Ml=70;  // ↳ Die bereits gezeichnete Bestätigung passt nicht mehr.
        Hit("Bestätigen");yield return 0;  // ↳ Der alte Klick darf die zusätzliche Menge nicht verwerfen.
        Must(!RemovePrompt&&Ui.HasAction("Abbauen")&&V.KitchenLoss(id)?.Ml==286&&V.F.Money==cash,"Abweichung vor Klick erfordert neue Wahl");  // ↳ Der Hof hat noch beide Sorten.
        Hit("Abbauen");yield return 0;Must(Ui.PotWarning=="286 ml Topfrest gehen verloren","Neue Menge vor dem Abbau");  // ↳ Erst die aktuelle Summe freigeben.
        Hit("Bestätigen");yield return 0;  // ↳ Abbau ohne Bauteilverkauf.
        Must(V.By(id)==null&&V.Stove(id)==null&&V.F.Money==cash&&V.Packs.Has(Valley.JarFunnel),"Abbau ohne Erlös");  // ↳ Der Trichter bleibt unabhängig vom Standort erhalten.
        LoadWorld(ValleyStore.Decode(save));yield return 0;  // ↳ Zweiter Weg mit der ursprünglichen Füllung.
        Open("ledger");yield return 0;Hit("Hofkasse");yield return 0;Hit("Bauteilverkauf");yield return 0;  // ↳ Im Buch zur regulären Angebotsliste gehen.
        Hit("Restwert "+id);yield return 0;  // ↳ Der angebotene Preis bleibt unverbindlich.
        Must(Ui.PotWarning=="251 ml Topfrest gehen verloren"&&Ui.ControlTip("Abbauen und verkaufen").Contains("35 ml"),"Verlust vor dem Verkauf");  // ↳ Dasselbe Risiko gilt auch bei Auszahlung.
        Ui.AuditPremium();Hit("Behalten");yield return 0;  // ↳ Die Ablehnung lässt das Angebot erneut aufrufen.
        Must(V.KitchenLoss(id)?.Ml==251&&V.F.Money==cash&&!Ui.HasAction("Abbauen und verkaufen"),"Verkauf zurückgenommen");  // ↳ Keine stille Zustimmung.
        Hit("Restwert "+id);yield return 0;Valley.RestOf(V.Stove(id)!,"apfelmus",1)!.Ml=70;yield return 0;yield return 0;  // ↳ Die neue Menge macht das Angebot vor der Bestätigung ungültig.
        Must(!Ui.HasAction("Abbauen und verkaufen")&&V.F.Money==cash,"Veraltete Auswahl verworfen");  // ↳ Die unveränderte Summe im Geldbeutel allein genügt nicht.
        Hit("Restwert "+id);yield return 0;Must(Ui.PotWarning=="286 ml Topfrest gehen verloren","Warnung zum erneuerten Angebot");  // ↳ Erkennt die neue Entscheidung anhand der Gesamtmenge.
        Hit("Abbauen und verkaufen");yield return 0;  // ↳ Eine ausdrückliche Verkaufsbestätigung genügt.
        Must(V.F.Money==cash+49.60m&&V.Stove(id)==null&&!Ui.HasAction("Abbauen und verkaufen"),"Einmaliger Verkauf nach Freigabe");  // ↳ Kein zweiter Verkauf über denselben Knopf.
        Open("");Desk.Text=previous;yield return 0;  // ↳ Folgeproben verwenden wieder ihre bisherige Schriftgröße.
        GD.Print("OK TOPFVERLUST 3D · Abbau und Bauteilverkauf, 251 und 286 ml, Behalten, neue Freigabe und 49,60 € nur beim Verkauf");  // ↳ Belegt die tatsächlich bedienten Wege.
    }  // ↳ Ende der gemeinsamen Verlustprüfung.
    IEnumerable<int> CreditChecks(){  // ↳ Definiert CreditChecks mit Rückgabetyp IEnumerable<int>
        phase="Hofkasse";  // ↳ Setzt phase auf "Hofkasse"
        LoadWorld(Valley.Create(263));yield return 0;  // ↳ Ruft LoadWorld mit Valley.Create(263) auf
        Open("ledger");yield return 0;Hit("Hofkasse");yield return 0;  // ↳ Ruft Open mit "ledger" auf
        Hit("Normal");yield return 0;Hit("Regeln speichern");yield return 0;  // ↳ Löst „Normal“ im Test aus
        Must(V.Bank.Rules.Risk==CreditRisk.Normal&&V.Bank.Loan==null,"neue Regeln");  // ↳ Prüft „neue Regeln“
        TypeAmount("credit.amount","23,99");yield return 0;  // ↳ Ruft TypeAmount auf
        Ui.DismissEdit();Hit("credit.amount.plus");yield return 0;  // ↳ Ruft Ui.DismissEdit auf
        Hit("2 Wochen");yield return 0;Hit("Angebot prüfen");yield return 0;  // ↳ Löst „2 Wochen“ im Test aus
        Must(V.F.Money==32&&Ui.HasAction("Kredit verbindlich aufnehmen"),"keine Buchung bei Vorschau");  // ↳ Prüft „keine Buchung bei Vorschau“
        Hit("Kassenstand");yield return 0;  // ↳ Sieht die Nachtkosten zwischen Angebot und verbindlicher Bestätigung nach.
        Ui.AuditPremium();  // ↳ Kontrolliert die getrennten Ziele in der schmalen Kasse.
        Must(V.Bank.Loan==null&&V.F.Money==32&&Ui.HasAction("Vorräte")&&Ui.HasAction("Kühlkosten")&&!Ui.HasAction("Kredit verbindlich aufnehmen"),"Kassenstand ohne Auszahlung oder verdeckte Bestätigung");  // ↳ Der lesende Reiter zeigt nur Wege ohne Buchung: Vorräte, Kühlkosten und Hofübergabe.
        Hit("Ratenplan");yield return 0;  // ↳ Kehrt zur unterbrochenen Prüfung zurück.
        Must(V.Bank.Loan==null&&V.F.Money==32&&Ui.HasAction("Kredit verbindlich aufnehmen"),"Kreditentwurf nach Rückkehr");  // ↳ Erst der folgende bewusste Klick darf die Auszahlung starten.
        Hit("Kredit verbindlich aufnehmen");yield return 0;  // ↳ Löst „Kredit verbindlich aufnehmen“ im Test aus
        Must(V.Bank.Loan?.Principal==24&&V.F.Money==56,"Auszahlung");  // ↳ Prüft „Auszahlung“
        Open("");  // ↳ Ruft Open mit "" auf
        for(int i=0;i<4;i++)Must(V.Build("lamp",new(i+2,4)).Ok,"Investition");  // ↳ Wiederholt den Schritt, solange i<4
        for(int i=0;i<8;i++)Must(V.Finish().Ok,"Tagesabschluss");  // ↳ Wiederholt den Schritt, solange i<8
        Must(V.F.Money==0&&V.Bank.Loan?.Due==8,"Zahlungsrückstand");  // ↳ Prüft „Zahlungsrückstand“
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;  // ↳ Ruft LoadWorld auf
        Open("paper");yield return 0;Hit("Hofkasse prüfen");yield return 0;  // ↳ Ruft Open mit "paper" auf
        Hit("Kassenstand");yield return 0;  // ↳ Prüft den Nachtbedarf nach Laden des überfälligen Vertrags.
        Must(Ui.CashEstimate=="Fehlbetrag geschätzt   12,24 €"&&V.F.Money==0,"Fehlende Rate im Kassenstand");  // ↳ Zwölf Euro Tilgung und vierundzwanzig Cent Zinsen bleiben ungedeckt.
        Hit("Ratenplan");yield return 0;  // ↳ Kehrt ohne automatische Zahlung zur Stundung zurück.
        Must(Ui.CashEstimate=="Fehlbetrag geschätzt   12,24 €","Warnung auch im Ratenplan");  // ↳ Der Wechsel darf die ungedeckte Rate nicht verstecken.
        Hit("Stunden");yield return 0;Hit("Änderung bestätigen");yield return 0;  // ↳ Löst „Stunden“ im Test aus
        Hit("Strecken");yield return 0;Hit("Änderung bestätigen");yield return 0;  // ↳ Löst „Strecken“ im Test aus
        Must(Ui.CashEstimate=="Restkasse geschätzt   0,00 €","Keine offene Rate nach Stundung");  // ↳ Der Kopf berücksichtigt die neue Fälligkeit sofort.
        Must(V.Bank.Loan is {Due:16,Weeks:4}&&V.Bank.Loan.Next.Total==6.48m,"Gestundete Zinsen");  // ↳ Prüft „Gestundete Zinsen“
        Hit("Bauteilverkauf");yield return 0;  // ↳ Löst „Bauteilverkauf“ im Test aus
        int site=V.S.Sites.First(b=>b.Kind=="lamp").Id;  // ↳ Initialisiert site mit V.S.Sites.First(b=>b.Kind=="lamp").Id
        Hit("Restwert "+site);yield return 0;Hit("Behalten");yield return 0;  // ↳ Ruft Hit mit "Restwert "+site auf
        Must(V.By(site)!=null&&V.F.Money==0,"Verkauf zurückgenommen");  // ↳ Prüft „Verkauf zurückgenommen“
        Hit("Restwert "+site);yield return 0;Hit("Abbauen und verkaufen");yield return 0;  // ↳ Ruft Hit mit "Restwert "+site auf
        Must(V.By(site)==null&&V.F.Money==8.4m,"Rückbau und Auszahlung");  // ↳ Prüft „Rückbau und Auszahlung“
        Hit("Zum Hofbuch");yield return 0;  // ↳ Löst „Zum Hofbuch“ im Test aus
        Open("");while(V.F.Day<=16)Must(V.Finish().Ok,"Rate");  // ↳ Ruft Open mit "" auf
        Must(V.F.Money==1.92m&&V.Bank.Loan!.Principal==18,"Automatik nach Verkauf");  // ↳ Prüft „Automatik nach Verkauf“
        var concurrent=Valley.Create(263);  // ↳ Bereitet unabhängig vom vorherigen Kredit einen Ratentag mit Lieferausfall vor.
        Must(concurrent.SetMoneyRules(new(CreditRisk.Normal,true,true)).Ok&&concurrent.AcceptFinance(concurrent.FinancePlan(CreditAction.Borrow,24m,2)).Ok,"Kredit für gleichzeitige Fälligkeit");  // ↳ Die erste Rate ist an Tag acht fällig.
        Must(concurrent.SignDeal(concurrent.DealQuote("radish",new(2,4))).Ok,"Abholung am Ratentag");  // ↳ Die erste versäumte Abholung reduziert das Guthaben.
        while(concurrent.F.Day<8)Must(concurrent.Finish().Ok,"Tagesabschluss vor dem Ratentag");  // ↳ Erreicht den zweiten Termin ohne weitere Ausgaben.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(concurrent)));yield return 0;  // ↳ Prüft Kasse und aktive Zusagen nach dem Laden.
        Open("ledger");yield return 0;Hit("Hofkasse");yield return 0;Hit("Kassenstand");yield return 0;  // ↳ Öffnet die Nachtübersicht im Spiel.
        Must(Ui.CashEstimate=="Fehlbetrag geschätzt   12,24 €"&&V.F.Money==25.70m&&V.Bank.Loan?.Due==8,"Vertragsrisiko vor der Rate ohne Vorabbuchung");  // ↳ Trotz ausreichender aktueller Kasse ist die heutige Rate gefährdet.
        Ui.AuditPremium();Open("");yield return 0;  // ↳ Kontrolliert die Bedienflächen und schließt die Vorschau.
        GD.Print("OK VERTRAGSKASSE IM SPIEL · 25,70 € vorhanden · 12,24 € Fehlbetrag bei Lieferausfall nach Laden");  // ↳ Belegt das Zusammenspiel im tatsächlichen Bedienweg.
        GD.Print("OK KASSENSTAND · Vorschau ohne Auszahlung · 12,24 € Fehlbetrag nach Laden · nach Stundung heute keine Rate");  // ↳ Meldet die Gegenprobe erst nach erfolgreichem Kreditweg.
        GD.Print("OK HOFKASSE · 24,00 € · Vorwarnung · Rückstand · Stundung · 6,48 € · Rückbau · 1,92 € Restkasse");  // ↳ Gibt "OK HOFKASSE · 24,00 € ·… aus
        yield return 0;  // ↳ Gibt 0 als nächsten Wert aus
    }  // ↳ Ende von CreditChecks
}  // ↳ Ende von Main
