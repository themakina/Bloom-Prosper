using Godot;  // ↳ Importiert Godot
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Main  // ↳ Definiert die Klasse Main
{  // ↳ Beginn von Main
    IEnumerable<int> WorkChecks(){  // ↳ Definiert WorkChecks mit Rückgabetyp IEnumerable<int>
        if(!Testing)throw new InvalidOperationException("Nur im isolierten Testhof.");  // ↳ Lehnt die Eingabe mit InvalidOperationException ab, falls !Testing
        phase="Arbeitsplan";  // ↳ Setzt phase auf "Arbeitsplan"
        LoadWorld(Valley.Create(263));  // ↳ Ruft LoadWorld mit Valley.Create(263) auf
        yield return 0;  // ↳ Gibt 0 als nächsten Wert aus
        var beds=new Cell[]{new(7,4),new(-8,0),new(6,0),new(-8,4)};  // ↳ Initialisiert beds mit new Cell[]{new(7,4),new(-8,0),new(6,0),new…
        foreach(var c in beds)Must(V.Order("hoe",c).Ok,"Beetplanung");  // ↳ Verarbeitet jedes c aus beds
        var before=ValleyStore.Encode(V);  // ↳ Initialisiert before mit ValleyStore.Encode(V)
        yield return 0;  // ↳ Gibt 0 als nächsten Wert aus
        Hit("Schnell jobs");yield return 0;  // ↳ Löst „Schnell jobs“ im Test aus
        Hit("Gartenroute");yield return 0;  // ↳ Löst „Gartenroute“ im Test aus
        Must(Panel=="route"&&Frozen,"Planung hält an");Simulate(.5f);  // ↳ Prüft „Planung hält an“
        for(int n=1;n<=4;n++){Hit("Station "+n);yield return 0;}  // ↳ Wiederholt den Schritt, solange n<=4
        Hit("Station 2");yield return 0;  // ↳ Löst „Station 2“ im Test aus
        Hit("Früher");yield return 0;  // ↳ Löst „Früher“ im Test aus
        Hit("Auslassen");yield return 0;  // ↳ Löst „Auslassen“ im Test aus
        Hit("Zurücksetzen");yield return 0;  // ↳ Löst „Zurücksetzen“ im Test aus
        Hit("Kürzere Route suchen");yield return 0;yield return 0;Shot("gartenroute");  // ↳ Löst „Kürzere Route suchen“ im Test aus
        Must(before.SequenceEqual(ValleyStore.Encode(V)),"Vorschau verändert Welt");  // ↳ Prüft „Vorschau verändert Welt“
        Hit("Verwerfen");yield return 0;Must(!Frozen&&V.Player.Jobs[0].Goal==beds[0],"verwerfen");  // ↳ Löst „Verwerfen“ im Test aus
        Hit("Gartenroute");yield return 0;Hit("Kürzere Route suchen");yield return 0;  // ↳ Löst „Gartenroute“ im Test aus
        Hit("Übernehmen");yield return 0;  // ↳ Löst „Übernehmen“ im Test aus
        Must(V.Player.Jobs.Count==4&&V.Player.Jobs[0].Goal==beds[1]&&!Frozen,"übernehmen");  // ↳ Prüft „übernehmen“
        var point=World.Target;float oldYaw=World.Yaw,radius=World.Distance;  // ↳ Initialisiert point mit World.Target
        GD.Print("OK GARTENROUTE · Pause, Kartenziel, Umstellen, Auslassen, Zurücksetzen, Verwerfen, Übernehmen");  // ↳ Gibt "OK GARTENROUTE · Pause,… aus
        void Seek(string action,double fraction){  // ↳ Definiert die lokale Funktion Seek
            for(int i=0;i<2000;i++){  // ↳ Wiederholt den Schritt, solange i<2000
                var a=V.Player;  // ↳ Initialisiert a mit V.Player
                if(a.Action==action&&a.Work>=Valley.Length(a.Jobs[0])*fraction)return;  // ↳ Beendet den Aufruf, falls a.Action==action&&a.Work>=Valley.Length…
                V.Advance(.0125);  // ↳ Rückt die Simulation um .0125 vor
                World.Display(V,.0125f,false);  // ↳ Ruft World.Display auf
            }  // ↳ Ende von Zählschleife
            throw new InvalidOperationException("Arbeit nicht erreicht "+action);  // ↳ Lehnt die Eingabe mit InvalidOperationException ab
        }  // ↳ Ende von Seek
        Seek("hoe",.257);  // ↳ Ruft Seek auf
        Hit("Nahansicht 0");yield return 0;yield return 0;  // ↳ Löst „Nahansicht 0“ im Test aus
        var worker=World.Actor(V.Player);  // ↳ Initialisiert worker mit World.Actor(V.Player)
        Must(World.InCloseUp&&World.Distance<5&&worker.Specks>0,"Nahansicht der Hacke");  // ↳ Prüft „Nahansicht der Hacke“
        Shot("lockern");  // ↳ Ruft Shot mit "lockern" auf
        KeyPress(Shortcut("track"));yield return 0;  // ↳ Ruft KeyPress mit Shortcut("track") auf
        Must(!World.Follow&&World.Target.DistanceTo(point)<.002f&&World.Distance==radius&&World.Yaw==oldYaw,"Ansicht wiederherstellen");  // ↳ Prüft „Ansicht wiederherstellen“
        Drain();  // ↳ Ruft Drain auf
        Must(V.Order("sow",beds[2],"radish",1).Ok,"Dichte Saat");  // ↳ Prüft „Dichte Saat“
        yield return 0;Seek("sow",.884);  // ↳ Gibt 0 als nächsten Wert aus
        Hit("Folgen 0");yield return 0;yield return 0;  // ↳ Löst „Folgen 0“ im Test aus
        Must(worker.Phase>.88f&&worker.Phase<.91f&&worker.Specks>0,"Aussaat folgt der Dichte");  // ↳ Prüft „Aussaat folgt der Dichte“
        Shot("aussaat");  // ↳ Ruft Shot mit "aussaat" auf
        Drain();yield return 0;  // ↳ Ruft Drain auf
        var water=beds[2];  // ↳ Initialisiert water mit beds[2]
        Hit("Gießen");yield return 0;  // ↳ Löst „Gießen“ im Test aus
        Hit("Nach Bedarf");yield return 0;  // ↳ Löst „Nach Bedarf“ im Test aus
        Must(IrrigationGoal==0&&!V.Busy,"Vorgabe ist keine Buchung");  // ↳ Prüft „Vorgabe ist keine Buchung“
        Hit("Voll gießen");yield return 0;  // ↳ Löst „Voll gießen“ im Test aus
        Must(IrrigationGoal==100,"Vorrat wiederherstellen");Open("");  // ↳ Prüft „Vorrat wiederherstellen“
        Must(V.Order("water",water).Ok,"Beet gießen");  // ↳ Prüft „Beet gießen“
        KeyPress(Shortcut("track"));yield return 0;  // ↳ Ruft KeyPress mit Shortcut("track") auf
        Hit("Schnell jobs");yield return 0;Hit("Gartenroute");yield return 0;yield return 0;Shot("wasserweg");  // ↳ Löst „Schnell jobs“ im Test aus
        var planned=V.Player.Jobs.Single();  // ↳ Initialisiert planned mit den eindeutigen Treffer aus V.Player.Jobs
        Hit("Gießmenge");yield return 0;Hit("Nach Bedarf");yield return 0;  // ↳ Löst „Gießmenge“ im Test aus
        Must(planned==V.Player.Jobs.Single()&&V.S.Water.Total==0,"Unverbindliche Dosis");  // ↳ Prüft „Unverbindliche Dosis“
        Hit("Zur Route");yield return 0;Hit("Zurücksetzen");yield return 0;  // ↳ Löst „Zur Route“ im Test aus
        Hit("Gießmenge");yield return 0;Hit("Nach Bedarf");yield return 0;Shot("giessplan");  // ↳ Löst „Gießmenge“ im Test aus
        Hit("Übernehmen");yield return 0;  // ↳ Löst „Übernehmen“ im Test aus
        Must(V.Player.Jobs.Single().WaterTarget==0&&V.WaterRequired(planned)>V.WaterRequired(V.Player.Jobs.Single()),"Sparsame Dosis");  // ↳ Prüft „Sparsame Dosis“
        KeyPress(Key.Escape);yield return 0;Must(!Frozen&&Panel=="","Escape");  // ↳ Ruft KeyPress mit Key.Escape auf
        Seek("water",.45);  // ↳ Ruft Seek auf
        Hit("Folgen 0");yield return 0;yield return 0;  // ↳ Löst „Folgen 0“ im Test aus
        Must(worker.Dose>0&&worker.Specks>=56&&worker.FirstDrop.IsFinite()&&worker.FirstDrop.Y>.15f,"Gießstrahl");  // ↳ Prüft „Gießstrahl“
        decimal spent=worker.Dose;  // ↳ Initialisiert spent mit worker.Dose
        var drop=worker.FirstDrop;var pose=worker.Transform;  // ↳ Initialisiert drop mit worker.FirstDrop
        World.Display(V,.21f,true);  // ↳ Ruft World.Display auf
        Must(drop.IsEqualApprox(worker.FirstDrop)&&pose.IsEqualApprox(worker.Transform),"Stillstand");  // ↳ Prüft „Stillstand“
        Shot("giessen");V.Advance(.123);yield return 0;  // ↳ Ruft Shot mit "giessen" auf
        Must(drop.DistanceTo(worker.FirstDrop)>.01f,"bewegter Gießstrahl");  // ↳ Prüft „bewegter Gießstrahl“
        var inUse=V.Player.Jobs.Single();decimal can=V.S.Water.Can;  // ↳ Vor dem Umziehen Auftrag, Restwasser und Gießmenge sichern
        KeyPress(Key.F2);yield return 0;Hit("Garderobe");yield return 0;Hit("Freizeitkleidung");yield return 0;Hit("Anziehen");yield return 0;  // ↳ Während des Gießens die Kleidung wechseln
        worker=World.Actor(V.Player);  // ↳ Die Kanne an der neu angezogenen Figur prüfen
        Must(worker.Dose==spent&&worker.Specks>0&&V.Player.Jobs.Single()==inUse&&V.S.Water.Can==can,"Kanne und Gießauftrag nach dem Umziehen");  // ↳ Keine neue Menge einplanen oder buchen
        var halfway=ValleyStore.Encode(V);  // ↳ Initialisiert halfway mit ValleyStore.Encode(V)
        LoadWorld(ValleyStore.Decode(halfway));yield return 0;  // ↳ Ruft LoadWorld auf
        Hit("Folgen 0");yield return 0;  // ↳ Löst „Folgen 0“ im Test aus
        Must(World.Actor(V.Player).Specks>0,"nach Laden");  // ↳ Prüft „nach Laden“
        Drain();yield return 0;  // ↳ Ruft Drain auf
        Must(World.Actor(V.Player).Specks==0&&V.S.Water.Total==spent,"nur eine Entnahme");  // ↳ Prüft „nur eine Entnahme“
        Must(V.Build("path",new(2,2)).Ok,"Weg anlegen");  // ↳ Prüft „Weg anlegen“
        float max=0;  // ↳ Initialisiert max mit 0
        for(int i=0;i<100;i++){  // ↳ Wiederholt den Schritt, solange i<100
            float x=1.5f+i*.01f;  // ↳ Initialisiert x mit 1.5f+i*.01f
            max=Math.Max(max,Math.Abs(World.Contact(x+.01f,2.5f)-World.Contact(x,2.5f)));  // ↳ Setzt max auf den größeren Wert aus (max,Math.Abs(World.Contact(x+.01f,2.5f…
        }  // ↳ Ende von Zählschleife
        Must(max<.004f&&World.Contact(2.5f,2.5f)>.07f&&World.Contact(1.5f,2.5f)==0,"Wegübergang");  // ↳ Prüft „Wegübergang“
        yield return 0;  // ↳ Gibt 0 als nächsten Wert aus
        foreach(var frame in GradeChecks())yield return frame;  // ↳ Echte Böschung und Lasten zusätzlich zur flachen Wegprobe.
        GloveChecks();  // ↳ Die echte Nahansicht und die vollständige Gelenkmessung gehören zur selben Probe.
        foreach(var frame in DressChecks())yield return frame;  // ↳ Die Garderobe auch in der Vollprobe über echte Tasten prüfen
        GD.Print("OK HANDARBEIT · Nahansicht, Rückkehr, Hacke, dichte Saat, Gießstrahl, Pause, Laden und 100 Wegproben");  // ↳ Gibt "OK HANDARBEIT · Nahansicht,… aus
    }  // ↳ Ende von WorkChecks
    IEnumerable<int> DressChecks(){  // ↳ Arbeitsspuren, Wetter und Eigentümer durch einen vollständigen Wechsel begleiten
        phase="Garderobe";LoadWorld(Valley.Create(263));yield return 0;  // ↳ Unveränderten Hof ohne Garderobenfelder laden
        Must(V.Order("hoe",new(7,4)).Ok,"Beet für die Anprobe");Drain();  // ↳ Arbeitsspuren über einen echten Auftrag erzeugen
        var legacy=ValleyStore.Encode(V);LoadWorld(ValleyStore.Decode(legacy));yield return 0;  // ↳ Bisheriges Format mit verschmutzter Arbeitskleidung
        int soil=V.Player.SoilMarks;string name=V.S.Name;decimal money=V.F.Money;  // ↳ Vergleiche vor dem Umziehen sichern
        Must(soil>0&&V.Player.Clothes==null&&V.Player.StoredMarks==0,"Arbeitskleidung im Altstand");  // ↳ Keine vorweggenommene Auswahl
        KeyPress(Key.F2);yield return 0;Hit("Garderobe");yield return 0;  // ↳ Speicherplätze im aktiven Hof öffnen
        Hit("Freizeitkleidung");yield return 0;Hit("Regen zeigen");yield return 0;  // ↳ Die Vorschau ändert das Wetter im Tal nicht
        KeyPress(Key.Escape);yield return 0;Must(Panel=="profiles"&&legacy.SequenceEqual(ValleyStore.Encode(V)),"Abbruch der Anprobe");  // ↳ Keine Ausgabe und kein Speichereingriff
        Must(!Ui.ToolHelp("saving").Steps.Contains("Regen zeigen"),"Spielstandhilfe nach Abbruch wiederhergestellt");  // ↳ Im normalen Fenster weiter die Speicherplätze erklären
        Hit("Garderobe");yield return 0;Hit("Hemd Lila");yield return 0;  // ↳ Zuerst die Arbeitskleidung färben
        Hit("Freizeitkleidung");yield return 0;Hit("Hose Moos");yield return 0;  // ↳ Unabhängige Freizeithose wählen
        Hit("Frisur Locken");yield return 0;Hit("Haarfarbe Silber");yield return 0;  // ↳ Haarfarbe unabhängig vom Schnitt wählen
        Hit("Schultern Breit");yield return 0;Hit("Hautton Bronze");yield return 0;  // ↳ Körper und Gesicht kombinieren
        Hit("Kopf Mütze");yield return 0;Hit("Regenjacke Kupfer");yield return 0;  // ↳ Jacke nur für das ausgewählte Fach festlegen
        KeyPress(Key.F1);yield return 0;  // ↳ Mit einem noch unbestätigten Entwurf die Hilfe öffnen
        Must(Ui.Explaining&&Ui.HasAction("Zur Anprobe")&&Ui.ToolHelp("saving").Steps.Contains("Regen zeigen"),"Garderobenhilfe statt Platzwahl");  // ↳ Die Anleitung muss den aktiven Kontext zeigen
        Hit("Werkzeug öffnen");yield return 0;Must(!Ui.Explaining&&Ui.HasAction("Anziehen"),"Zurück zur offenen Anprobe");  // ↳ Alle gewählten Merkmale vor dem Anziehen behalten
        Hit("Anprobe rechts");yield return 0;yield return 0;Shot("garderobe");  // ↳ Kontrollbild der Drehansicht ermöglichen
        Hit("Anziehen");yield return 0;  // ↳ Beide Garnituren gemeinsam bestätigen
        var chosen=V.Player.Clothes!;var owner=V.Player;  // ↳ Ausgangsdaten für die Gegenprobe nach dem Laden sichern
        Must(Panel==""&&chosen==new Attire(1,2,2,3,new(4,0,0,0),new(2,2,3,2),true)&&owner.SoilMarks==0&&owner.StoredMarks==soil,"Zwei getrennte Garnituren");  // ↳ Flecken bleiben beim abgelegten Latz
        Must(V.Order("hoe",new(-8,0)).Ok,"Auch in Freizeitkleidung arbeiten");Drain();  // ↳ Arbeit unabhängig von der Garderobe zulassen
        int other=V.Player.SoilMarks;Must(other>0,"Spuren auf der Freizeitkleidung");  // ↳ Zweite Garnitur ebenfalls verschmutzen
        var bytes=ValleyStore.Encode(V);LoadWorld(ValleyStore.Decode(bytes));yield return 0;  // ↳ Keine Identitätsänderung beim Laden
        Must(V.Player.Clothes==chosen&&V.S.Name==name&&V.F.Money==money&&V.Player.SoilMarks==other&&V.Player.StoredMarks==soil,"Beide Garnituren nach Laden");  // ↳ Der Wechsel kostet nichts
        Must(!V.Wear(owner,chosen,chosen).Ok&&!V.Wear(V.Player,chosen,chosen with{Style=3}).Ok,"Veraltete und ungültige Entwürfe");  // ↳ Keine andere Person darf die Auswahl übernehmen
        foreach(var bad in new Action<Agent>[]{a=>a.StoredMarks=101,a=>a.Clothes=chosen with{Leisure=null!},a=>a.Clothes=chosen with{Work=chosen.Work with{Pants=3}}}){  // ↳ Beide Fächer unabhängig prüfen
            var copy=ValleyStore.Decode(bytes);bad(copy.Player);bool refused=false;  // ↳ Die echte Figur unverändert lassen
            try{ValleyStore.Encode(copy);}catch(InvalidDataException){refused=true;}  // ↳ Beschädigte Daten müssen bereits vor dem Schreiben auffallen
            Must(refused,"Ungültige Garderobe abweisen");  // ↳ Keine Ausweichfarbe beim Laden
        }  // ↳ Alle Negativfälle müssen abgewiesen sein
        V.F.Weather="rain";World.Display(V,0,false);Must(World.Actor(V.Player).WetJacket,"Regenjacke in der Freizeit");  // ↳ Tatsächlicher Wetterwechsel im Freien
        KeyPress(Key.F2);yield return 0;Hit("Garderobe");yield return 0;Hit("Arbeitskleidung");yield return 0;Hit("Anziehen");yield return 0;  // ↳ Im Regen die ursprüngliche Kleidung anlegen
        var worker=World.Actor(V.Player);Must(worker.WetJacket&&worker.Marks==soil&&V.Player.Clothes==chosen with{Visiting=false},"Arbeitsflecken und Regenjacke");  // ↳ Die abgelegte Garnitur ist wieder aktiv
        V.F.Weather="sun";World.Display(V,0,false);Must(!worker.WetJacket&&worker.Marks==soil,"Jacke aus bei Sonne");  // ↳ Auch ohne Ölzeug bleiben die Spuren sichtbar
        Must(V.Finish().Ok&&V.Player.SoilMarks==0&&V.Player.StoredMarks==0&&V.Player.Clothes==chosen with{Visiting=false},"Beide Fächer am nächsten Morgen");  // ↳ Nur die Spuren verschwinden über Nacht
        float margin=float.MaxValue;int poses=0;  // ↳ Den Abstand zwischen Frisur und Kragen messen
        for(int style=0;style<3;style++)for(int hat=0;hat<3;hat++)for(int frame=0;frame<2;frame++){  // ↳ Jede Kombination aus Haar, Kopfschutz und Schultern prüfen
            var sample=new Person();World.AddChild(sample);sample.QueueFree();  // ↳ Nur Testmodelle verwenden
            sample.Dress(frame==0,0,chosen with{Style=style,Frame=frame,Visiting=frame==1,Work=chosen.Work with{Hat=hat},Leisure=chosen.Leisure with{Hat=hat}});  // ↳ Beide Schnitte mit anderen Körperbreiten kombinieren
            sample.CheckCollar(style,hat,ref margin,ref poses);  // ↳ Dieselben Frisurflächen wie in der Spielwelt abtasten
        }  // ↳ Keine zusätzliche Testfigur bleibt im nächsten Bild erhalten
        Must(margin>0&&poses==720,$"Abstand zum Kragen {margin} in {poses} Haltungen");  // ↳ Selbst die obere Kante des Regenkragens freihalten
        GD.Print($"OK KRAGENPROBE · {poses} Haltungen, drei Frisuren, Kappe, Mütze und freies Haar, Abstand {margin*1000:F2} mm");  // ↳ Geometrieprüfung von persönlicher Sichtprobe trennen
        GD.Print("OK KLEIDERWAHL · Altstand, Anprobe, zwei Garnituren, Wetter, getrennte Spuren, Laden und Tageswechsel");  // ↳ Wiederholbarer Bediennachweis
    }  // ↳ Alte Spielstände bleiben bis zum ersten Anziehen ohne Garderobendaten
    IEnumerable<int> GradeChecks(){  // ↳ Steile Kanten mit den Bewegungsformen aus dem Spiel vergleichen.
        LoadWorld(Valley.Create(263));V.F.Money=100;  // ↳ Derselbe Hof wie beim Versetzen der Leuchte auf dem Plateau.
        Must(V.OrderEarth(new("raise",new(0,0),new(1,1),4)).Ok,"Böschung aufschütten");Drain();  // ↳ Das Gelände selbst wendet die Steigungsgrenze an.
        Must(V.Order("fill",V.Well.At).Ok,"Volle Gießkanne für den Rückweg");Drain();  // ↳ Nur der eigene Brunnen füllt die Kanne.
        var saved=ValleyStore.Encode(V);LoadWorld(ValleyStore.Decode(saved));  // ↳ Die Probe beginnt nach dem echten Laden.
        World.Focus(new(0,0,1),6);World.Camera(V,0,true);yield return 0;  // ↳ Mit der nahen Darstellung und dem tatsächlichen Boden messen.
        Must(V.S.Water.Can==V.S.Water.LitresPerCan&&Math.Abs(V.Elevation(1,1)-.4)<.001,"Höhe und Füllstand");  // ↳ Testgelände und Last vor Beginn sichern.
        float sink=0,hover=0,stretch=0,loadError=0;int poses=0,stands=0;  // ↳ Alle Extremwerte über Richtungen und Lasten sammeln.
        foreach(var mode in new[]{"walk","carry_can","hand","basket","barrow"}){  // ↳ Freier Gang, Kanne, beide Korbgrößen und volle Karre.
            var actor=new Person();World.AddChild(actor);actor.Build(true,3);actor.QueueFree();  // ↳ Eine Figur je Gangart im selben Bild und mit derselben Kleidung.
            var contacts=actor.SoleMesh();Must(contacts.Length>=30,"Sohlen- und Absatzprofil");  // ↳ Echte untere Eckpunkte des Schuhnetzes.
            for(int turn=0;turn<8;turn++){  // ↳ Aufwärts, abwärts, quer und diagonal über die Böschung.
                float yaw=Mathf.Tau*turn/8;var heading=new Vector3(Mathf.Sin(yaw),0,Mathf.Cos(yaw));  // ↳ Gleichmäßig verteilte Blickrichtungen.
                for(int step=0;step<=40;step++){  // ↳ Ein vollständiger Doppelschritt plus Übergänge.
                    float distance=step*.04f;var at=new Vector3(-.35f,0,.45f)+heading*(distance-.8f);  // ↳ Rund um die obere und untere Geländekante.
                    actor.Place(World,at);actor.Prepare(V,V.Player,heading,0,false);  // ↳ Die Last wird im Spiel erst nach der Richtung aufgebaut.
                    actor.Barrow(mode=="barrow",V.Map);  // ↳ Bei einer vollen Karre den Radstand am Boden nachführen.
                    int units=mode switch{"hand"=>Valley.HandLimit,"basket"=>Valley.BasketLimit,"barrow"=>Valley.BarrowLimit,_=>0};  // ↳ Volles zugelassenes Volumen des jeweiligen Trägers.
                    if(units>0)actor.Cargo("carrot",units,mode!="hand");  // ↳ Einschließlich beider Körbe auf der Karre.
                    actor.WaterMotion(V,null,mode=="carry_can");  // ↳ Die Kanne trägt ihren gespeicherten Wasserstand.
                    actor.Pose(1+distance, distance,units>0?"carry":mode,0);poses++;  // ↳ Der Schritt hängt an der Strecke, unabhängig von der Bewegungsrichtung.
                    float expected=mode=="walk"?0:mode=="carry_can"?.84f:1;  // ↳ Das erste Bild nach Laden muss bereits die passende Last darstellen.
                    loadError=Math.Max(loadError,Math.Abs(actor.VisibleEffort-expected));  // ↳ Auch ein einzelner Schritt mit übernommener Vorlast fällt auf.
                    actor.TestSoles(contacts,ref sink,ref hover,ref stretch,ref stands);  // ↳ Gleiche Grenzwerte über alle Richtungen.
                }  // ↳ Ende des Doppelschritts.
            }  // ↳ Ende der Richtungen.
        }  // ↳ Ende der Lasten.
        Must(stands>700&&sink<.002f&&hover<.002f&&stretch<.002f&&loadError<.001f,$"Bodenkontakt {stands}, Einsinken {sink}, Luft {hover}, Knöchel {stretch}, Last {loadError}");  // ↳ Zwei Millimeter Spiel an den gemessenen Sohlenkanten.
        GD.Print($"OK HANGSCHRITT · {poses} Lagen, {stands} Standkontakte, Tiefe {sink*1000:F2} mm, Luft {hover*1000:F2} mm, Gelenkfehler {stretch*1000:F2} mm, acht Richtungen und fünf Lastfälle");  // ↳ Reproduzierbare Geometrie getrennt von der Sichtprobe ausweisen.
    }  // ↳ Ende von GradeChecks.

    void GloveChecks(){  // ↳ Abstände am tatsächlichen Netz prüfen, unabhängig vom Blickwinkel.
        float largest=0,bendMin=180,bendMax=0,clearance=1;int count=0;  // ↳ Werte in Metern und Grad sammeln.
        var checkedFists=new HashSet<Mesh>();  // ↳ Einmal pro starrer Geometrie alle Dreieckskanten prüfen.
        foreach(bool male in new[]{false,true}){  // ↳ Beide Schulterbreiten über denselben Ablauf führen.
            var worker=new Person();World.AddChild(worker);worker.Build(male,2);worker.QueueFree();  // ↳ Eigenes Modell pro Körperform ohne Veränderung des laufenden Auftrags.
            foreach(var name in new[]{"hoe","water","fill","store","hen_water","carry_can","hold_can","mow","prune","nurse"}){  // ↳ Alle Werkzeuge mit zwei festen Griffen.
                for(int i=0;i<=48;i++){  // ↳ Einschließlich Übernahme und Ablegen.
                    worker.Pose(1+count++*.04f,i*.04f,name,i/48f);  // ↳ Gleiche Phasenauflösung wie bei der bisherigen Griffprobe.
                    worker.CheckPalm(name,checkedFists,ref largest,ref bendMin,ref bendMax,ref clearance);  // ↳ Beide Kontaktpunkte am gezeichneten Modell kontrollieren.
                    Must(worker.GripError(name)<.001f&&worker.PoseFinite,$"Gelenke bei {name} in Schritt {i}");  // ↳ Auch das bisherige Unterarmziel muss erreichbar bleiben.
                }  // ↳ Ende der Phasen.
            }  // ↳ Ende der Geräte.
            worker.Pose(1+count*.04f,0,"idle",0);Must(worker.FreeHands,"Alle Finger beim Ablegen freigeben");  // ↳ Keine doppelt sichtbare Hand beim Wechsel.
        }  // ↳ Ende der Körperformen.
        Must(checkedFists.Count==8&&largest<.001f&&clearance>=-.0001f&&clearance<.003f&&bendMin>5&&bendMax<164,$"Finger {checkedFists.Count} · Achse {largest} · Luft {clearance} · Ellbogen {bendMin} bis {bendMax}");  // ↳ Ein ausgestreckter oder vollständig eingeklappter Arm gilt als Fehler.
        GD.Print($"OK FINGERGRIFF · {count} Haltungen, {checkedFists.Count} Handschuhe, Achsfehler {largest*1000:F3} mm, Freiraum {clearance*1000:F2} mm, Ellbogen {bendMin:F1} bis {bendMax:F1} Grad");  // ↳ Echte Messwerte anstelle einer persönlichen Sichtabnahme.
    }  // ↳ Ende von GloveChecks.
}  // ↳ Ende der Bedienprobe.

public partial class Person  // ↳ Geometrie der realen Finger und Arme für den isolierten Lauf prüfen.
{  // ↳ Beginn der Netzprüfung.
    sealed partial class Skin{  // ↳ Direkt die ausgeformten Strähnen vor dem Hochladen auslesen
        internal Vector3[] Strands()=>coords.Distinct().ToArray();  // ↳ Gemeinsame Punkte an den Nähten nur einmal prüfen
    }  // ↳ Die GPU muss keine Daten zurückliefern
    internal void CheckCollar(int style,int hat,ref float margin,ref int poses){  // ↳ Die Form über den gesamten Kopf mit der Stoffhülle vergleichen
        var hair=new Skin();HairStyle(hair,style,hat!=1,"281f1b","437589");  // ↳ Echte Haargeometrie einschließlich Band und Zopf verwenden
        var points=hair.Strands();var crown=hat==0?FieldCap:SoftCap;  // ↳ Millimeterprofile der sichtbaren Kappe und Mütze
        if(hat!=1)foreach(var p in points){  // ↳ Unter dem Stoff darf keine Haarspitze nach außen dringen
            var q=p*1000;if(q.Y<crown[0].Y)continue;  // ↳ Haare unterhalb des Randes sind sichtbar
            int i=Array.FindIndex(crown,r=>r.Y>=q.Y);  // ↳ Unteren und oberen Ring der betreffenden Höhe ermitteln
            if(i<0)throw new InvalidOperationException("Haare über der Mütze");  // ↳ Oberste Kontur freihalten
            var a=crown[Math.Max(0,i-1)];var b=crown[i];float t=i==0?0:(q.Y-a.Y)/(b.Y-a.Y);  // ↳ Stoff an der Höhe der Strähne interpolieren
            float x=q.X/Mathf.Lerp(a.XRadius,b.XRadius,t),z=(q.Z-Mathf.Lerp(a.Z,b.Z,t))/Mathf.Lerp(a.Depth,b.Depth,t);  // ↳ In den elliptischen Querschnitt umrechnen
            if(x*x+z*z>.96f)throw new InvalidOperationException("Strähne am Mützenrand "+q);  // ↳ Die Sehnen des sechzehnseitigen Profils liegen innerhalb der Ellipse
        }  // ↳ Die Kopfbedeckung bewegt sich mit der Frisur
        foreach(bool rain in new[]{false,true})foreach(string action in new[]{"walk","hoe","carry","sit"}){  // ↳ Hemd und Regenjacke bei den vier Gebrauchslagen prüfen
            FitSample(rain,25);seat=seatHold=seatIn=action=="sit"?1:0;  // ↳ Für die Sitzprobe die abgesenkte Endlage verwenden
            if(action=="carry")Cargo("carrot",4,false);  // ↳ Den Korb in die Tragehaltung nehmen
            for(int n=0;n<5;n++){  // ↳ Neigung über den Arbeitszyklus verändern
                priorTime=-1;Pose(n*.2f,n*.3f,action,n*.2f);poses++;  // ↳ Eine definierte Haltung ohne Übergang messen
                if(!PoseFinite)throw new InvalidOperationException("Gelenke bei der Anprobe");  // ↳ Numerische Probleme sofort melden
                var relative=shirt.Transform.AffineInverse()*head.Transform;  // ↳ Den bewegten Kopf in den Raum des Oberkörpers bringen
                foreach(var p in points)margin=Math.Min(margin,(relative*p).Y-(rain?.531f:.516f));  // ↳ Abstand zur höchsten Naht der Jacke oder des Hemds
            }  // ↳ Alle Posen gleich gewichten
        }  // ↳ Keine Aussage über persönliche Wahrnehmung ableiten
    }  // ↳ Die Passform ist unabhängig vom Farbton
    internal float VisibleEffort=>effort;  // ↳ Der in der tatsächlichen Körperhaltung verwendete Lastanteil.
    internal Vector3[] SoleMesh()=>((MeshInstance3D)sides[0].Boot).Mesh.GetFaces().Where(p=>p.Y<-.09099f).Distinct().ToArray();  // ↳ Das Schuhnetz ist unabhängig von den Stützpunkten der Bodenprüfung.
    internal void TestSoles(Vector3[] contacts,ref float sink,ref float hover,ref float stretch,ref int stands){  // ↳ Ein Doppelschritt prüft die Sohlen beider Beine.
        foreach(var leg in sides){  // ↳ Auch den gerade schwingenden Fuß auf Durchdringung prüfen.
            var pose=leg.Boot.Transform;float gap=float.PositiveInfinity;  // ↳ Abstand der am weitesten unten liegenden Profilstelle.
            foreach(var contact in contacts){  // ↳ Absatz und vorderer Ballen teilen die tatsächliche Spieloberfläche.
                var point=pose*contact;gap=Math.Min(gap,point.Y-LocalFloor(point));  // ↳ Nach der vollständigen Fußdrehung nachmessen.
            }  // ↳ Ende der Sohlenprüfung.
            sink=Math.Max(sink,-gap);  // ↳ Auch die Außenkante darf nicht im Gelände verschwinden.
            if(leg.Stance){stands++;hover=Math.Max(hover,gap);}  // ↳ Nur das Standbein muss aufliegen.
            stretch=Math.Max(stretch,(leg.Shin.Transform*new Vector3(0,-.443f,0)).DistanceTo(pose.Origin));  // ↳ Keine Lücke am Knöchel durch eine zu große Schritthöhe.
        }  // ↳ Ende der beiden Seiten.
    }  // ↳ Ende von TestSoles.
    internal bool FreeHands=>palms.All(p=>p is {Visible:false})&&wrists.All(w=>w is {Visible:false});  // ↳ Gehende Figuren dürfen keine zusätzliche Faust zeigen.
    internal void CheckPalm(string action,HashSet<Mesh> seen,ref float error,ref float low,ref float high,ref float gap){  // ↳ Gelenke auf beiden Seiten auswerten.
        for(int i=0;i<2;i++){  // ↳ Linker und rechter Griff haben verschiedene Richtungen.
            var arm=sides[i];var hand=palms[i]!;var rod=GripRod(action,i*2-1);  // ↳ Die Zugrichtung folgt dem echten Werkzeug.
            var transform=arm.Arm.Transform*hand.Transform;  // ↳ Hand und Griff in denselben Raum transformieren.
            if(!hand.Visible||!wrists[i]!.Visible||!transform.IsFinite()||!wrists[i]!.Transform.IsFinite())throw new InvalidOperationException("Ungültige Handlage "+action);  // ↳ Unsichtbare oder entartete Hand nicht als Erfolg zählen.
            foreach(int sign in new[]{-1,1})error=Math.Max(error,(transform*new Vector3(0,0,sign*.035f)).DistanceTo(rod.Centre+rod.Along*(sign*.035f)));  // ↳ Beide Kanten messen auch einen verdrehten Handschuh.
            float angle=Mathf.RadToDeg(arm.Sleeve.Basis.Y.AngleTo(arm.Arm.Basis.Y));  // ↳ Winkel zwischen den tatsächlich gezeichneten Armsegmenten.
            low=Math.Min(low,angle);high=Math.Max(high,angle);  // ↳ Grenzlagen auch während der Scherenbewegung erfassen.
            if(!seen.Add(hand.Mesh))continue;  // ↳ Die Achse wurde für jede Lage geprüft, das unveränderte Netz genügt einmal.
            var points=hand.Mesh.GetFaces();if(points.Length==0)throw new InvalidOperationException("Leerer Handschuh");  // ↳ Tatsächliche Dreiecke aus dem Godot-Netz beziehen.
            for(int j=0;j<points.Length;j+=3){  // ↳ Jedes Dreieck auf die Ebene quer zum Griff projizieren.
                Vector2 At(int n)=>new(points[j+n].X,points[j+n].Y);  // ↳ Die Z-Achse verläuft längs durch den Griff.
                var ab=At(0).Cross(At(1));var bc=At(1).Cross(At(2));var ca=At(2).Cross(At(0));  // ↳ Liegt die Achse vollständig im Innern, reichen Kantenabstände allein nicht.
                if(ab>0&&bc>0&&ca>0||ab<0&&bc<0&&ca<0)throw new InvalidOperationException("Handfläche im Griff "+action);  // ↳ Eine den Schaft überdeckende Fläche zurückweisen.
                for(int k=0;k<3;k++){  // ↳ Auch der kürzeste Abstand innerhalb der jeweiligen Kante zählt.
                    var a=At(k);var b=At((k+1)%3);var d=b-a;  // ↳ Senkrechte Kanten können auf einen Punkt fallen.
                    var foot=a+d*Math.Clamp(-a.Dot(d)/Math.Max(d.LengthSquared(),1e-15f),0,1);  // ↳ Auf das echte Kantenstück begrenzen.
                    gap=Math.Min(gap,foot.Length()-rod.Radius*.001f);  // ↳ Ein negativer Wert bezeichnet eine Durchdringung.
                }  // ↳ Ende der Kanten.
            }  // ↳ Ende der Dreiecke.
        }  // ↳ Ende der beiden Hände.
    }  // ↳ Ende von CheckPalm.
}  // ↳ Ende von Main
