using Godot;  // ↳ Importiert Godot
using System.Text.Json;  // ↳ Importiert System.Text.Json
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Main  // ↳ Definiert die Klasse Main
{  // ↳ Beginn von Main
    void CheckSoilSet(int scale){  // ↳ Prüft die ausgewählte Auflösung an sämtlichen Feuchtestufen der Beete.
        var soil=Crops.Loam;  // ↳ Ermittelt den tatsächlich verwendeten Satz.
        void Check(string slot,string role,Texture2D? map,int size){  // ↳ Vergleicht Karte, Format und Shaderbindung unabhängig von der Reihenfolge des Ladevorgangs.
            string path=$"res://Surfaces/farm_soil_{role}_{size}k.jpg";  // ↳ Erwartet die konkrete Aufnahme des jeweiligen Kanals.
            Must(map!=null&&map.ResourcePath==path&&map.GetWidth()==size*1024&&map.GetHeight()==size*1024,"Bodenkarte "+path);  // ↳ Schließt vertauschte gleich große Karten aus.
            for(int i=0;i<=100;i++)  // ↳ Prüft auch bereits vor dem Wechsel erzeugte Materialien.
                Must(Crops.FieldSkin(i).GetShaderParameter("soil_"+slot).As<Texture2D>()==map,$"Bodenbindung {slot} bei {i} Prozent");  // ↳ Keine Feuchtestufe darf eine frühere Karte behalten.
        }  // ↳ Ende der Kanalprüfung
        int extra=scale==4?4:1;  // ↳ Hoch nutzt die Grundkarten für Rauheit, Abschattung und Relief.
        Check("colour","diff",soil.Colour,scale);  // ↳ Prüft die Farbe.
        Check("normal","nor_gl",soil.Normal,scale);  // ↳ Prüft die Normalen.
        Check("rough","rough",soil.Roughness,extra);  // ↳ Prüft die Rauheit.
        Check("occlusion","ao",soil.Occlusion,extra);  // ↳ Prüft die Abschattung.
        Check("relief","disp",soil.Height,extra);  // ↳ Prüft das Höhenprofil.
    }  // ↳ Ende von CheckSoilSet
    IEnumerable<int> PeaGardenChecks(){  // ↳ Startet beide Angebote in einem ausschließlich für diese Probe erzeugten Verzeichnis.
        if(!Testing)throw new InvalidOperationException("Nur im isolierten Testhof.");  // ↳ Kein Zugriff auf reguläre Spielstände.
        var primary=Store;int previousSlot=Slot;var previousWorld=V;  // ↳ Kehrt nach der Gegenprobe zum bisherigen Grafiktest zurück.
        Store=new(System.IO.Path.Combine(QaDir,"erbsenversuch",Guid.NewGuid().ToString("N")));  // ↳ Schützt frühere Proben und deren Sicherungen.
        try{  // ↳ Alle erzeugten Plätze gehören nur zur aktuellen Prüfung.
            Slot=1;LoadWorld(Valley.Create(263));yield return 0;  // ↳ Der normale Anfangshof hat weder einen Versuch noch Erbsenernten.
            Must(Save(false),"Ursprung des Erbsenvergleichs");  // ↳ Verwendet die reguläre Speicherung mit Generationserkennung.
            var original=ValleyStore.Encode(Store.Load(1));  // ↳ Dieser Hof darf später weder Geld noch Ernte des Beispiels erhalten.
            Open("ledger");yield return 0;Hit("Beetvergleich");yield return 0;Hit("Erbsen im Schaugarten");yield return 0;  // ↳ Der Weg aus dem Hofbuch erfordert keine eigenen Versuchsflächen.
            Must(GardenPreview&&GardenTrial==TrialQuestion.Variety&&!Ui.HasAction("Schaugarten 1")&&Ui.HasAction("Schaugarten 2"),"Freie Plätze aus dem Hofbuch");  // ↳ Die Auswahl bietet keinen belegten Platz an.
            Hit("Garten Wasser");yield return 0;Hit("Szenario abbrechen");yield return 0;  // ↳ Änderungen in der Vorschau sind unverbindlich.
            Must(Slot==1&&!Store.Exists(2)&&!Store.Exists(3)&&original.SequenceEqual(ValleyStore.Encode(V)),"Abbruch ohne neuen Hof oder Buchung");  // ↳ Die Vorschau hat den Anfangshof nicht verändert.
            UpdateGuidance(()=>V.ConfigureGuide(V.HelpState with{Goal="balance",GoalHidden=true}));  // ↳ Die letzte Zieländerung vor dem Wechsel absichtlich nicht von Hand speichern.
            original=ValleyStore.Encode(V);  // ↳ Der Schaugarten muss den laufenden Hof vor dem Wechsel selbst sichern.
            Must(!original.SequenceEqual(ValleyStore.Encode(Store.Load(1))),"Ungespeicherte Zielwahl vor dem Wechsel");  // ↳ Ein bereits gespeichertes Ziel wäre kein Nachweis.
            foreach(bool water in new[]{false,true}){  // ↳ Die unabhängigen Gegenproben belegen die beiden freien Plätze.
                int target=water?3:2;  // ↳ Der erste Platz bleibt immer dem Anfangshof vorbehalten.
                Open("profiles");yield return 0;Hit("Schaugarten");yield return 0;  // ↳ Prüft die vollständige Spielstandwahl bei beiden Varianten.
                Must(GardenPreview&&GardenTrial==null,"Landhaus bleibt der normale Einstieg");  // ↳ Der letzte Versuch wird nie automatisch erneut gewählt.
                Hit(water?"Garten Wasser":"Garten Sorte");yield return 0;  // ↳ Allein die Auswahl erzeugt noch keinen Spielstand.
                Must(!Store.Exists(target)&&!Ui.HasAction("Schaugarten 1"),"Kein Anlegen vor der Platzwahl");  // ↳ Prüft auch die Trennung von belegten Plätzen.
                Hit("Schaugarten "+target);yield return 0;  // ↳ Erst hier darf der vorbereitete Versuch gespeichert werden.
                var trial=V.Diary.Trials!.Runs.Single();  // ↳ Liest den tatsächlichen Versuch aus dem neuen Hof.
                Must(Slot==target&&Panel=="ledger"&&Frozen&&trial.Running&&trial.Crop=="pea"&&trial.Question==(water?TrialQuestion.Irrigation:TrialQuestion.Variety)&&Ui.HasAction("Beide auf Karte"),"Erbsenvergleich offen");  // ↳ Die Tafel bleibt bis zur eigenen Entscheidung stehen.
                Must(water?trial.SameSeed&&trial.A.Water==10&&trial.B.Water==10&&trial.A.Salt>trial.B.Salt&&trial.B.Treatment>trial.A.Treatment:trial.A.Line==0&&trial.B.Line>0&&trial.SameStart,"Getrennte Ausgangsbedingungen");  // ↳ Vergleicht reale Salzfrachten und Aufbereitungskosten statt unterstellter Güte.
                Must(Ui.HasAction(water?"Wasserbuch":"Zuchtbuch")&&Store.Load(target).Diary.Trials!.Runs.Single().Question==trial.Question,"Passendes Buch und gespeicherter Versuch");  // ↳ Der neue Stand lässt sich bereits vor der Pflege laden.
                Hit("Beide auf Karte");yield return 0;World.Display(V,0,true);  // ↳ Übernimmt die bestehende Doppelansicht der beiden Beete.
                Must(Overlay=="trial"&&World.HasMarker(trial.A.Id,'A')&&World.HasMarker(trial.B.Id,'B'),"Zwei Versuchsmarken im Erbsengarten");  // ↳ Die Beete sind in der Spielwelt eindeutig erkennbar.
                Hit("Zum Vergleich");yield return 0;Open("");  // ↳ Die Rückkehr zur Messung verändert keine Ernte.
                void Work(Bloom.Result result){Must(result.Ok,result.Message);Drain();}  // ↳ Wartet echte Aufträge einschließlich ihrer Wege ab.
                for(int day=0;day<Valley.Content.Goods["pea"].Days+6&&V.F.Tiles.Any(t=>!t.Ready);day++)GrowTestDay(Work);  // ↳ Pflegt beide Varianten nach dem bestehenden Verfahren bis zur Reife.
                Must(V.F.Tiles.Count==2&&V.F.Tiles.All(t=>t.Ready),"Zwei reife Erbsenbeete");  // ↳ Keine künstlich gesetzte Reife und keine vorgetäuschte Ernte.
                Work(V.Order("harvest",V.By(trial.A.Id)!.At));Work(V.Order("harvest",V.By(trial.B.Id)!.At));  // ↳ Führt beide Ernten über die regulären Werkzeuge aus.
                Must(Save(false),"Erbsenpaar speichern");Load(target);yield return 0;  // ↳ Prüft den gespeicherten Stand nach der tatsächlichen Ernte.
                var ended=V.Diary.Trials!.Runs.Single();  // ↳ Liest alle Ergebnisse nach dem erneuten Laden.
                Must(ended.Completed&&ended.A.Harvest is {Units:>0}&&ended.B.Harvest is {Units:>0}&&ended.Question==trial.Question,"Messwerte der Ernten");  // ↳ Der Vergleich ist nur nach beiden vollständigen Ernten abgeschlossen.
                Open("ledger");yield return 0;Hit("Beetvergleich");yield return 0;  // ↳ Der normale Hofbuchweg zeigt das gemessene Ergebnis erneut.
                var resultBefore=ValleyStore.Encode(V);Hit("Kosten vergleichen");yield return 0;  // ↳ Der Wertvergleich ist noch kein Verkauf.
                Must(Ui.HasAction("Zum Ergebnis")&&resultBefore.SequenceEqual(ValleyStore.Encode(V))&&original.SequenceEqual(ValleyStore.Encode(Store.Load(1))),"Teilkosten ohne Buchung und ohne Übertrag auf Platz 1");  // ↳ Prüft den unveränderten Anfangshof nach beiden Erntepaaren.
                Hit("Zum Ergebnis");yield return 0;  // ↳ Die Anzeige kehrt ohne neue Auswertung zum Erntepaar zurück.
            }  // ↳ Ende der beiden Erbsenvergleiche.
            Open("profiles");yield return 0;Hit("Schaugarten");yield return 0;Hit("Garten Sorte");yield return 0;  // ↳ Fordert eine weitere Vorschau mit drei vorhandenen Welten an.
            Must(!Enumerable.Range(1,3).Any(n=>Ui.HasAction("Schaugarten "+n))&&Ui.HasAction("Szenario abbrechen"),"Volle Plätze bleiben geschützt");  // ↳ Eine volle Auswahl hat nur den Rückweg und keine Startfreigabe.
            Hit("Szenario abbrechen");yield return 0;Load(1,true);yield return 0;  // ↳ Wechselt wie im Spiel zum ersten Hof zurück.
            Must(Slot==1&&original.SequenceEqual(ValleyStore.Encode(V))&&Store.Load(2).Diary.Trials!.Runs.Single().Completed&&Store.Load(3).Diary.Trials!.Runs.Single().Completed,"Drei getrennte Höfe nach Rückkehr");  // ↳ Keine Versuchsernte wird dem Ursprung zugerechnet.
            var path=System.IO.Path.Combine(QaDir,"erbsenwechsel",Guid.NewGuid().ToString("N"));  // ↳ Zum Schluss zwei Fenster mit demselben ausschließlich dafür erzeugten Testverzeichnis simulieren.
            Store=new(path);Store.Create(1,V);Load(1);yield return 0;  // ↳ Der erste Zugriff kennt den aktuellen Stand auf Platz eins.
            Open("profiles");yield return 0;Hit("Schaugarten");yield return 0;Hit("Garten Sorte");yield return 0;  // ↳ Platz zwei ist beim Öffnen noch frei.
            var other=new ValleyStore(path);var occupied=Valley.Create(273);other.Create(2,occupied);  // ↳ Der zweite Zugriff belegt ihn während der Auswahl.
            Hit("Schaugarten 2");yield return 0;  // ↳ Auch die veraltete Schaltfläche darf keine fremde Datei ersetzen.
            Must(Slot==1&&GardenPreview&&Note.Contains("inzwischen belegt")&&ValleyStore.Encode(occupied).SequenceEqual(ValleyStore.Encode(other.Load(2))),"Zwischenzeitlich belegter Platz");  // ↳ Weder Hofwechsel noch Überschreiben zulassen.
            var changed=other.Load(1);changed.ConfigureGuide(changed.HelpState with{Goal="dispatch"});other.Save(1,changed);  // ↳ Gleichzeitig wechselt das andere Fenster das Ziel des Ausgangshofs.
            Hit("Schaugarten 3");yield return 0;  // ↳ Auf dem freien Platz würde der Start eine Sicherung des alten Hofs benötigen.
            Must(Slot==1&&!Store.Exists(3)&&Note.Contains("Speichern fehlgeschlagen")&&V.HelpState.Goal=="balance"&&other.Load(1).HelpState.Goal=="dispatch","Konflikt schützt beide Höfe");  // ↳ Lokale und fremde Wahl bleiben getrennt erhalten.
            GD.Print("OK ERBSENGARTEN 3D · Hofbuch und Spielstände, Abbruch, Sorte und Wasser auf freien Plätzen, A/B bis Ernte und Teilkosten, Laden, voller Speicher und unveränderter Ursprung");  // ↳ Meldet nur bei erfolgreichen Prüfungen beide vollständigen Wege.
        }finally{Store=primary;Slot=previousSlot;LoadWorld(previousWorld);}  // ↳ Stellt den vorherigen Grafiktest einschließlich des zugehörigen Verzeichnisses wieder her.
    }  // ↳ Ende der Erbsenprobe.
    IEnumerable<int> GraphicsChecks()  // ↳ Prüft weiterhin zuerst die reguläre Darstellung und den bisherigen Schaugarten.
    {  // ↳ Beginn von GraphicsChecks
        SolarChecks();  // ↳ Ruft SolarChecks auf
        SurfaceChecks();CropVariantChecks();SpecimenChecks();  // ↳ Ruft SurfaceChecks auf
        LeafGreenChecks();  // ↳ Sonniges Laub behält in der Farbabstimmung seinen Blauanteil (BP-103.06).
        Open("");yield return 0;  // ↳ Ruft Open mit "" auf
        byte[] before=ValleyStore.Encode(V);  // ↳ Initialisiert before mit ValleyStore.Encode(V)
        Hit("Menü");yield return 0;  // ↳ Löst „Menü“ im Test aus
        Hit("Grafik");yield return 0;  // ↳ Löst „Grafik“ im Test aus
        Must(Panel=="graphics","Grafikfenster");  // ↳ Prüft „Grafikfenster“
        Shot("grafikmenu");  // ↳ Ruft Shot mit "grafikmenu" auf
        KeyPress(Key.F6);  // ↳ Der Wechsel muss ohne Maus aus der Tastaturfolge möglich sein.
        for(int i=0;i<Ui.Faces.Count&&Ui.FocusName!="Bildseiten 1";i++)KeyPress(Key.Tab);  // ↳ Erreicht den zweiten Reiter über das sichtbare Fenster.
        Must(Ui.FocusName=="Bildseiten 1","Bildreiter erreichbar");  // ↳ Verhindert eine versehentliche andere Aktion.
        KeyPress(Key.Enter);yield return 0;yield return 0;  // ↳ Wechselt die Seite und wartet auf die neu gezeichneten Ziele.
        Must(Ui.FocusName=="Bildseiten 1","Enter hält den aktiven Reiter");  // ↳ Bisher ging der Fokus nach dem Wechsel verloren.
        KeyPress(Key.Right);Must(Ui.FocusName=="Bildseiten 2","Nächster Reiter ohne erneutes F6");  // ↳ Setzt die Pfeilfolge am richtigen Ziel fort.
        KeyPress(Key.Space);yield return 0;yield return 0;  // ↳ Die Leertaste aktiviert den Reiter wie Enter.
        Must(Ui.FocusName=="Bildseiten 2"&&ValleyStore.Encode(V).SequenceEqual(before),"Reiterwechsel ohne Hofänderung");  // ↳ Prüft Fokus und unveränderten Hof zusammen.
        KeyPress(Key.Escape);yield return 0;Must(!Ui.HasCursor&&Panel=="graphics","Esc löst zuerst den Fokus");  // ↳ Das Fenster bleibt für die anschließende Grafikprobe offen.
        Hit("Bildseiten 0");yield return 0;  // ↳ Stellt die Eingangsseite für die Prüfung aller Grafikoptionen wieder her.
        GD.Print("OK REITERFOKUS · F6, Tab, Enter, Pfeil, Leertaste und Esc");  // ↳ Belegt die durchgehende Tastaturfolge im Client.
        var previous=Crops.Topcoat(0);  // ↳ Initialisiert previous mit Crops.Topcoat(0)
        for(int n=1;n<=10;n++){  // ↳ Wiederholt den Schritt, solange n<=10
            var wetter=Crops.Topcoat(n);  // ↳ Initialisiert wetter mit Crops.Topcoat(n)
            Must(wetter.AlbedoColor.R<previous.AlbedoColor.R&&wetter.Roughness<previous.Roughness&&  // ↳ Prüft „Bodenfeuchte“
                wetter==Crops.Topcoat(n)&&wetter.AlbedoTexture==previous.AlbedoTexture,"Bodenfeuchte");  // ↳ Verknüpft die Teilausdrücke mit ==
            previous=wetter;  // ↳ Setzt previous auf wetter
        }  // ↳ Ende von Zählschleife
        int grass=0;  // ↳ Initialisiert grass mit 0
        foreach(int level in VisualSettings.DisplayOrder)  // ↳ Verarbeitet jedes level aus VisualSettings.DisplayOrder
        {  // ↳ Beginn von Schleife über VisualSettings.DisplayOrder
            Hit("Grafik "+level);yield return 0;  // ↳ Ruft Hit mit "Grafik "+level auf
            var loadedSettings=new VisualSettings();  // ↳ Initialisiert loadedSettings mit ein neues Objekt vom Typ VisualSettings
            loadedSettings.Load(GraphicsPath);  // ↳ Ruft loadedSettings.Load mit GraphicsPath auf
            Must(loadedSettings.Profile==level && loadedSettings.Copy().SequenceEqual(Graphics.Copy()),"Profil nach Neustart");  // ↳ Prüft „Profil nach Neustart“
            if(level<=3){  // ↳ Führt den Zweig aus, wenn level<=3
                Must(World.DrawnGrass>grass,"Wiesendichte");  // ↳ Prüft „Wiesendichte“
                grass=World.DrawnGrass;  // ↳ Setzt grass auf World.DrawnGrass
            }else Must(World.DrawnGrass==grass,"Gleiche Wiesen bei gleicher Dichte");  // ↳ Ende von Bedingung level<=3
            Must(GetViewport().AnisotropicFilteringLevel==(Viewport.AnisotropicFiltering)Graphics[VisualSettings.Key.Anisotropy],  // ↳ Prüft „Texturfilter“
                "Texturfilter");  // ↳ Übergibt "Texturfilter"
            Must(World.LocalLight==(VisualSettings.Forward&&Graphics[VisualSettings.Key.Indirect]>0),"Raumlicht und Renderpfad");  // ↳ Prüft „Raumlicht und Renderpfad“
            Must(GetViewport().Msaa3D==(Viewport.Msaa)Graphics[VisualSettings.Key.Samples],"Kantenglättung");  // ↳ Prüft „Kantenglättung“
            if(level==5)Must(World.DepthPass,"Ultra+ ohne Tiefenauswertung");  // ↳ Prüft „Ultra+ ohne Tiefenauswertung“, falls level==5
            Must(World.DepthPass==(level!=0&&!Graphics.ScaledGl),"Profil und Tiefenkopie "+level);  // ↳ Prüft World.DepthPass==(level!…
            Must(ValleyStore.Encode(V).SequenceEqual(before),"Grafik änderte den Hof");  // ↳ Prüft „Grafik änderte den Hof“
        }  // ↳ Ende von Schleife über VisualSettings.DisplayOrder
        for(int i=0;i<300&&Crops.SoilPending;i++)yield return 0;  // ↳ Wartet auf beide Kartensätze einschließlich der 4K-Dateien.
        Must(!Crops.SoilPending,"Bodenkarten vollständig geladen");  // ↳ Verlangt den Abschluss innerhalb der Prüffrist.
        CheckSoilSet(4);  // ↳ Prüft den kompletten Bodensatz auf der höchsten Stufe.
        for(int i=0;i<144&&!Haven.Fine;i++)yield return 0;  // ↳ Wiederholt den Schritt, solange i<144&&!Haven.Fine
        Must(Haven.Fine&&Lanes.GravelDetail(2048),"2K-Wiese, Laub, Rinde, Holz, Auslauf und Schotter");  // ↳ Prüft „2K-Wiese, Laub, Rinde, Holz, Auslauf und Schotter“
        Crops.SoilQuality(2,2);  // ↳ Schaltet auf Hoch zurück.
        CheckSoilSet(2);  // ↳ Prüft, dass alle fünf großen Karten ersetzt wurden.
        Crops.SoilQuality(3,2);  // ↳ Nur die Texturstufe ist maximal.
        CheckSoilSet(2);  // ↳ Ohne höchste Detailstufe bleibt es bei Hoch.
        Crops.SoilQuality(2,3);  // ↳ Nur die Detailstufe ist maximal.
        CheckSoilSet(2);  // ↳ Auch diese Wahl fordert kein 4K-Material an.
        Crops.SoilQuality(3,3);  // ↳ Fordert erneut alle fünf Karten an.
        Hit("Grafik 1");yield return 0;  // ↳ Wechselt vor dem nächsten Abruf auf Mittel zurück.
        CheckSoilSet(1);  // ↳ Schon die erste Darstellung muss alle Grundkarten verwenden.
        for(int i=0;i<300&&Crops.SoilPending;i++)yield return 0;  // ↳ Lässt noch laufende Ladevorgänge abschließen.
        Must(!Crops.SoilPending,"Bodenanfragen nach dem Wechsel beendet");  // ↳ Verhindert einen Erfolg vor einer möglichen verspäteten Übernahme.
        CheckSoilSet(1);  // ↳ Prüft nach dem Abschluss erneut sämtliche Bindungen.
        Must(!Haven.Fine&&Lanes.GravelDetail(1024),"Nahkarten freigegeben");  // ↳ Prüft „Nahkarten freigegeben“
        Must(Crops.Loam==SurfaceSet.Load("farm_soil")&&  // ↳ Prüft „Standardkarten nach Profilwechsel“
            Crops.FieldSkin(76).GetShaderParameter("soil_relief").As<Texture2D>().GetWidth()==1024,  // ↳ Verknüpft die Teilausdrücke mit ==
            "Standardkarten nach Profilwechsel");  // ↳ Übergibt "Standardkarten nach Profilwechsel"
        if(WorldView.PanoramaSupport){  // ↳ Führt den Zweig aus, wenn WorldView.PanoramaSupport
            for(int i=0;i<90&&!World.PanoramaActive;i++)yield return 0;  // ↳ Wiederholt den Schritt, solange i<90&&!World.PanoramaActive
            Must(World.PanoramaActive,"Drei Tageslichter im Himmelsmaterial");  // ↳ Prüft „Drei Tageslichter im Himmelsmaterial“
            GD.Print("OK HIMMELSKARTEN · BPTC, drei HDR-Karten, gemeinsames Licht und Spiegelungen");  // ↳ Gibt "OK HIMMELSKARTEN · BPTC, drei… aus
        }  // ↳ Ende von Bedingung WorldView.PanoramaSupport
        GD.Print("OK BODENKARTEN · 2K Farbe und Normalen, 4K Höhenprofil, zurück zu 1K");  // ↳ Gibt "OK BODENKARTEN · 2K Farbe und… aus
        GD.Print("OK BODENDETAIL · 5 Karten gemeinsam in 4K · Profilwechsel ohne Restbindung");  // ↳ Bestätigt die vollständige Umschaltung an allen Beeten.
        var defaults=Graphics.Copy();  // ↳ Initialisiert defaults mit Graphics.Copy()
        for(int i=0;i<defaults.Length;i++)  // ↳ Wiederholt den Schritt, solange i<defaults.Length
        {  // ↳ Beginn von Zählschleife
            if(i%12==0){Hit("Bildseiten "+i/12);yield return 0;}  // ↳ Führt den Zweig aus, wenn i%12==0
            int next=(defaults[i]+1)%VisualSettings.Choices[i].Labels.Length;  // ↳ Initialisiert next mit (defaults[i]+1)%VisualSettings.Choices[i]…
            Ui.Widget<OptionButton>("bild."+i).EmitSignal(OptionButton.SignalName.ItemSelected,next);  // ↳ Ruft EmitSignal auf
            yield return 0;  // ↳ Gibt 0 als nächsten Wert aus
            var reload=new VisualSettings();  // ↳ Initialisiert reload mit ein neues Objekt vom Typ VisualSettings
            reload.Load(GraphicsPath);  // ↳ Ruft reload.Load mit GraphicsPath auf
            Must(reload.Copy()[i]==next&&reload.Title.EndsWith("angepasst",StringComparison.Ordinal),"Einzelwert "+i);  // ↳ Prüft reload.Copy()[i]==next&&reload…
            if(i==(int)VisualSettings.Key.Scale)  // ↳ Prüft „Tiefenpfad nach Änderung“, falls i==(int)VisualSettings.Key.Scale
                Must(World.DepthPass!=Graphics.ScaledGl,"Tiefenpfad nach Änderung");  // ↳ Prüft „Tiefenpfad nach Änderung“
            Hit("Standard "+i);yield return 0;  // ↳ Ruft Hit mit "Standard "+i auf
            if(i==(int)VisualSettings.Key.Scale){  // ↳ Führt den Zweig aus, wenn i==(int)VisualSettings.Key.Scale
                Must(World.DepthPass,"Tiefenpfad nach Rücknahme");  // ↳ Prüft „Tiefenpfad nach Rücknahme“
                GD.Print("OK TIEFENPUFFER · aktive Bildgröße, Glättung und Rückkehr zur nativen Auflösung");  // ↳ Gibt "OK TIEFENPUFFER · aktive… aus
            }  // ↳ Ende von Bedingung i==(int)VisualSettings.Key.Scale
            Must(Graphics.Copy().SequenceEqual(defaults),"Einzelrücknahme "+i);  // ↳ Prüft Graphics.Copy().SequenceEqual…
        }  // ↳ Ende von Zählschleife
        string broken=Path.Combine(QaDir,"Grenzen.cfg");  // ↳ Initialisiert broken mit Path.Combine(QaDir,"Grenzen.cfg")
        File.WriteAllText(broken,"[Anzeige]\nProfil=-5\nGrass=10000\nScale=\"nein\"\n");  // ↳ Ruft File.WriteAllText auf
        var fallback=new VisualSettings();fallback.Load(broken);  // ↳ Initialisiert fallback mit ein neues Objekt vom Typ VisualSettings
        Must(fallback.Copy().SequenceEqual(defaults),"Ungültige Grafikoption");  // ↳ Prüft „Ungültige Grafikoption“
        Hit("Leistungsmonitor");yield return 0;  // ↳ Löst „Leistungsmonitor“ im Test aus
        Must(Meter.Visible&&Meter.Count==0,"Neues Messfenster");  // ↳ Prüft „Neues Messfenster“
        Meter.Sample(-1); Meter.Sample(double.NaN);  // ↳ Ruft Meter.Sample mit -1 auf
        for(int i=0;i<99;i++)Meter.Sample(10);  // ↳ Wiederholt den Schritt, solange i<99
        Meter.Sample(50);Meter.Measure();  // ↳ Ruft Meter.Sample mit 50 auf
        Must(Math.Abs(Meter.Average-10.4)<1e-6&&Meter.Low==20,"Bildzeit / langsamstes Prozent");  // ↳ Prüft „Bildzeit / langsamstes Prozent“
        for(int i=0;i<601;i++) Meter.Sample(8+i);  // ↳ Wiederholt den Schritt, solange i<601
        yield return 0;  // ↳ Gibt 0 als nächsten Wert aus
        Hit("Messung");yield return 0;  // ↳ Löst „Messung“ im Test aus
        string latest=Directory.EnumerateFiles(MeasurementPath,"Hof-*.json").MaxBy(File.GetLastWriteTimeUtc)!;  // ↳ Initialisiert latest mit Directory.EnumerateFiles(MeasurementPath…
        using(var json=JsonDocument.Parse(File.ReadAllBytes(latest)))  // ↳ Begrenzt die Lebensdauer von var json=JsonDocument.Parse(File…
        {  // ↳ Beginn von Ressourcenblock
            var history=json.RootElement.GetProperty("frameTimesMs");  // ↳ Initialisiert history mit json.RootElement.GetProperty…
            Must(history.GetArrayLength()==600&&history[0].GetInt32()==9&&history[599].GetInt32()==608,"Reihenfolge der Bildzeiten");  // ↳ Prüft „Reihenfolge der Bildzeiten“
            Must(json.RootElement.GetProperty("vramBytes").ValueKind==JsonValueKind.Null,"Unbekannter VRAM");  // ↳ Prüft „Unbekannter VRAM“
        }  // ↳ Ende von Ressourcenblock
        File.Delete(latest);  // ↳ Ruft File.Delete mit latest auf
        Hit("Leistungsmonitor");yield return 0;  // ↳ Löst „Leistungsmonitor“ im Test aus
        Open("");yield return 0;  // ↳ Ruft Open mit "" auf
        Must(!Meter.Visible && ValleyStore.Encode(V).SequenceEqual(before),"Unabhängige Anzeige");  // ↳ Prüft „Unabhängige Anzeige“
        Open("profiles");yield return 0;  // ↳ Ruft Open mit "profiles" auf
        Hit("Schaugarten");yield return 0;  // ↳ Löst „Schaugarten“ im Test aus
        Hit("Szenario abbrechen");yield return 0;  // ↳ Löst „Szenario abbrechen“ im Test aus
        Must(!GardenPreview&&ValleyStore.Encode(V).SequenceEqual(before),"Szenario abbrechen");  // ↳ Prüft „Szenario abbrechen“
        Open("");yield return 0;  // ↳ Ruft Open mit "" auf
        var copy=Example();  // ↳ Initialisiert copy mit Example()
        GardenChecks(copy);  // ↳ Ruft GardenChecks mit copy auf
        Must(copy.F.Tiles.Count>=6&&copy.S.Sites.Any(x=>x.Kind=="pond")&&copy.S.Sites.Any(x=>x.Kind=="glass")&&  // ↳ Prüft „Echter Garten“
            copy.S.Sites.Any(x=>x.Kind=="shed")&&copy.S.Sites.Any(x=>x.Kind=="apple"),"Echter Garten");  // ↳ Ruft copy.S.Sites.Any mit x=>x.Kind=="shed" auf
        if(OS.GetCmdlineUserArgs().Contains("--tal-grafik")){  // ↳ Führt den Zweig aus, wenn OS.GetCmdlineUserArgs().Contains…
            Must(Save(false),"Ausgangsplatz vor Szenario");  // ↳ Prüft „Ausgangsplatz vor Szenario“
            int original=Slot;  // ↳ Initialisiert original mit Slot
            Open("profiles");yield return 0;  // ↳ Ruft Open mit "profiles" auf
            Hit("Schaugarten");yield return 0;  // ↳ Löst „Schaugarten“ im Test aus
            int free=Enumerable.Range(1,3).First(i=>!UsedSlots[i]);  // ↳ Initialisiert free mit Enumerable.Range(1,3).First(i=>!UsedSlots…
            Hit("Schaugarten "+free);yield return 0;  // ↳ Ruft Hit mit "Schaugarten "+free auf
            Must(Slot==free&&V.F.Day==copy.F.Day&&Store.Load(original).F.Tiles.Count==0,"Unabhängiger Platz");  // ↳ Prüft „Unabhängiger Platz“
            BedPlacementChecks(Store.Load(free));  // ↳ Ruft BedPlacementChecks mit Store.Load(free) auf
            FixtureMotion();  // ↳ Ruft FixtureMotion auf
            Must(V.Finish().Ok&&Save(false)&&Store.Load(Slot).F.Day==copy.F.Day+1,"Schaugarten weiterspielen");  // ↳ Prüft „Schaugarten weiterspielen“
            Open("");yield return 0;  // ↳ Ruft Open mit "" auf
            Hit("Karte");yield return 0;Hit("Vegetation");yield return 0;  // ↳ Löst „Karte“ im Test aus
            Must(Panel=="nature"&&Frozen,"Feldbeobachtung");  // ↳ Prüft „Feldbeobachtung“
            KeyPress(Key.F1);yield return 0;  // ↳ Ruft KeyPress mit Key.F1 auf
            Must(Ui.GuideTopic=="nature","Anleitung zur Feldbeobachtung");  // ↳ Prüft „Anleitung zur Feldbeobachtung“
            KeyPress(Key.Escape);yield return 0;  // ↳ Ruft KeyPress mit Key.Escape auf
            foreach(string layer in new[]{"Wind","Wärme","Bewuchs","Boden","Feuchte","Sonne"}){Hit("Klima "+layer);yield return 0;}  // ↳ Verarbeitet jedes layer aus new[]{"Wind","Wärme","Bewuchs","Boden"…
            Ui.OpenNature(V.By(V.F.Tiles.First(t=>t.Crop!="").Id));yield return 0;  // ↳ Ruft Ui.OpenNature auf
            Hit("Natur Pflanzenverlauf");yield return 0;  // ↳ Löst „Natur Pflanzenverlauf“ im Test aus
            Hit("Natur Bestand");yield return 0;  // ↳ Löst „Natur Bestand“ im Test aus
            int read=0;  // ↳ Initialisiert read mit 0
            foreach(var t in V.F.Tiles.Where(t=>V.History(t)?.Shoots!=null)){  // ↳ Verarbeitet jedes t aus V.F.Tiles.Where(t=>V.History(t)?.Shoots!…
                var site=V.By(t.Id)!;  // ↳ Initialisiert site mit V.By(t.Id)!
                for(int i=0;i<Bloom.Planting.For(t).Plants;i++){  // ↳ Wiederholt den Schritt, solange i<Bloom.Planting.For(t).Plants
                    Must(World.SignalAt(site,i)==V.Specimen(t,i),"Pflanzplatz im Grafikfeld");  // ↳ Prüft „Pflanzplatz im Grafikfeld“
                    read++;  // ↳ Erhöht read um eins
                }  // ↳ Ende von Zählschleife
            }  // ↳ Ende von Schleife über V.F.Tiles.Where(t=>V.History…
            Must(read>0,"Einzelpflanzen im Schaugarten");  // ↳ Prüft „Einzelpflanzen im Schaugarten“
            GD.Print($"OK GEWEBE · {read} Pflanzplätze im Grafikfeld gegen Wachstumsdaten geprüft");  // ↳ Gibt $"OK GEWEBE · {read}… aus
            Hit("Pflanzplatz 1");yield return 0;  // ↳ Löst „Pflanzplatz 1“ im Test aus
            Hit("Natur Spielregeln");yield return 0;  // ↳ Löst „Natur Spielregeln“ im Test aus
            Hit("Mit Folgen   ·   alles mittel");yield return 0;  // ↳ Löst „Mit Folgen  ·  alles mittel“ im Test aus
            Must(V.Nature==HabitatSettings.Active&&ValleyStore.Decode(ValleyStore.Encode(V)).Nature==V.Nature,"Hofregeln speichern");  // ↳ Prüft „Hofregeln speichern“
            Hit("Entspannt   ·   alles aus");yield return 0;  // ↳ Löst „Entspannt  ·  alles aus“ im Test aus
            Must(V.Nature==HabitatSettings.Relaxed,"Entspannter Garten");  // ↳ Prüft „Entspannter Garten“
            Hit("Zur Karte");yield return 0;  // ↳ Löst „Zur Karte“ im Test aus
            KeyPress(Key.Escape);yield return 0;  // ↳ Ruft KeyPress mit Key.Escape auf
            Must(Panel=="","Karte schließen");  // ↳ Prüft „Karte schließen“
            GD.Print("OK VEGETATION · F1, sechs Karten, Beetverlauf, Einzelpflanze, Regeln pro Hof, zurück");  // ↳ Gibt "OK VEGETATION · F1, sechs… aus
            GD.Print("OK SCHAUGARTEN · über Menü gestartet, erster Tageswechsel, gespeichert, ursprünglicher Hof intakt");  // ↳ Gibt "OK SCHAUGARTEN · über Menü… aus
            foreach(var step in WeatherChecks())yield return step;  // ↳ Verarbeitet jedes step aus WeatherChecks()
            foreach(var step in GoldenLightChecks())yield return step;  // ↳ Verarbeitet jedes step aus GoldenLightChecks()
            foreach(var step in EveningLightChecks())yield return step;  // ↳ Abendsonne im Gegenlicht nach dem Goldlicht (BP-103.06).
            foreach(var step in PuddleSkyChecks())yield return step;  // ↳ Wiesenpfützen spiegeln Gold nur zur tiefen Sonne (BP-103.03).
            foreach(var step in GlassClarityChecks())yield return step;  // ↳ Klares Glasdach ohne Punkteraster, Perlen nur aus der Nähe (BP-021.04).
            foreach(var step in ClearAirChecks())yield return step;  // ↳ Klare Morgenluft über Hof und Beeten, Nebel, Regen und Abenddunst wie bisher (BP-103.03).
        }  // ↳ Ende von Bedingung OS.GetCmdlineUserArgs().Contains…
        foreach(var step in PeaGardenChecks())yield return step;  // ↳ Die beiden isolierten Speicherproben auch in der regulären Linux- und Windows-Klickfolge ausführen.
        SparrowPostureChecks();  // ↳ Sperlinge sitzen aufrecht wie im Zielbild, in jeder Linux- und Windows-Klickfolge (BP-103.05).
        GD.Print($"OK GRAFIK · {VisualSettings.Names.Length} Profile · {VisualSettings.Choices.Length} Einzelwerte · Datei und Rücknahme · Hof unverändert · 600er Fenster · JSON");  // ↳ Gibt $"OK GRAFIK · {VisualSettings… aus
    }  // ↳ Ende von GraphicsChecks
}  // ↳ Ende von Main
