using System.Diagnostics;  // ↳ Importiert System.Diagnostics
using Bloom;  // ↳ Importiert Bloom
using Godot;  // ↳ Importiert Godot
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Hud  // ↳ Stellt für die Spielprobe nur technische Merkmale der letzten Auswahl bereit
{  // ↳ Beginn des flüchtigen Testergebnisses
    internal string NamePreview=>nameChoice;  // ↳ Die Probe vergleicht die tatsächlich sichtbare Wahl ohne Namen zu protokollieren.
    internal readonly record struct GardenSample(string Action,int Count,ReplyKind Kind,long Elapsed,string Pick,ModelTimes Times,string Route,bool? MatchesNative);  // ↳ Speichert ausschließlich technische Merkmale
    internal GardenSample? GardenResult;  // ↳ Behält nur die letzte abgeschlossene Anfrage
    internal int GardenFinished {get;private set;}  // ↳ Erlaubt die Gegenprobe auf genau einen Abschluss pro Fensteranfrage
    void FinishGarden(BloomTicket ticket,Task<MindAnswer> job,ReplyKind kind,long now,string pick=""){  // ↳ Erfasst nur den für die Oberfläche endgültigen Ausgang
        var times=opinionTiming?.Read()??default;  // ↳ Trennt die Ablesung vom weiteren Verlauf einer verspäteten Antwort
        var answer=job.IsCompletedSuccessfully?job.Result:null;  // ↳ Wartet auch nach einem Widerruf nicht auf den Anbieter
        string route=times.Sent?"Dienst":times.WaitMs.HasValue?"Vor Versand beendet":answer?.Kind switch{  // ↳ Ein verworfener Treffer bleibt auch bei veraltetem Hof ein Treffer
            ReplyKind.Cached=>"Zwischenspeicher",ReplyKind.Busy=>"Warteschlange voll",  // ↳ Beides löst keinen Dienstaufruf aus
            ReplyKind.Budget=>opinionTiming?.Resource??"Rechenbudget",  // ↳ Gibt bei einer Lastsperre nur die technische Ressource aus
            _=>"Ohne Einreihung"};  // ↳ Der Ausgang nennt fehlende Freigabe, Abschaltung oder Rücknahme
        opinionTiming=null;  // ↳ Kein Folgeauftrag übernimmt die Zeiten der alten Anfrage
        GardenResult=new(ticket.Spec.Id,ticket.State.Options.Count,kind,now-opinionStarted,pick,times,route,pick==""?null:pick==ticket.State.Native);  // ↳ Misst die Abholzeit unabhängig von der eingestellten Grenze
        GardenFinished++;  // ↳ Zählt die Abmeldung des Dienstes nach einem Zeitlimit nicht erneut
    }  // ↳ Ende der Probe ohne Änderung des Spielstands
}  // ↳ Ende der Testangaben

public partial class Main  // ↳ Definiert die Klasse Main
{  // ↳ Beginn von Main
    // `--tal-modell=<Port>:<Modellname>` names a llama.cpp server on 127.0.0.1 that the tester has started.
    static (int Port,string Name)? LiveModel(){  // ↳ Definiert LiveModel mit Rückgabetyp (int Port,string Name)?
        const string key="--tal-modell=";  // ↳ Initialisiert key mit "--tal-modell="
        if(OS.GetCmdlineUserArgs().FirstOrDefault(a=>a.StartsWith(key,StringComparison.Ordinal)) is not {} arg)return null;  // ↳ Liefert null, falls OS.GetCmdlineUserArgs().FirstOrDefault(a…
        var parts=arg[key.Length..].Split(':',2);  // ↳ Initialisiert parts mit arg[key.Length..].Split(':',2)
        if(parts.Length!=2||!int.TryParse(parts[0],out int port))throw new InvalidOperationException("--tal-modell=<Port>:<Modellname>");  // ↳ Bricht mit new InvalidOperationException… ab, falls parts.Length!=2||!int.TryParse(parts[0]…
        return (port,parts[1]);  // ↳ Liefert (port,parts[1])
    }  // ↳ Ende von LiveModel

    IEnumerable<int> LiveNameChecks(){  // ↳ Nur auf ausdrücklichen Aufruf mit lokalem Dienst im getrennten Prüfhof starten.
        Open("");LoadWorld(Valley.NewFarm(151));Paused=true;yield return 0;  // ↳ Auf diesem Hof können noch weitere Bewohner zuziehen.
        Open("options");yield return 0;Hit("Bloom Intelligence");yield return 0;Hit("Bereiche");yield return 0;  // ↳ Die gespeicherte Gerätefreigabe ersetzt keine fachliche Erlaubnis.
        foreach(int frame in Module("Bloom Creative","creative"))yield return frame;  // ↳ Den Bereich über das reguläre Suchfeld öffnen.
        Choose("mind.mode",2);yield return 0;Choose("mind.right",0);yield return 0;  // ↳ Die Analyse allein darf keine Namensanfrage ermöglichen.
        Must(V.Policy("creative").Permission==Authority.Read&&Ui.Widget<OptionButton>("mind.right").ItemCount==2,"Nur Lesen oder Vorschläge");  // ↳ Keine Auftragsvergabe über die Gestaltung.
        Hit("Zum Spielmenü");yield return 0;Open("");LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;  // ↳ Mit gespeicherter Leseberechtigung zurückkehren.
        Hit("Karte");yield return 0;Hit("Ortsentwicklung");yield return 0;  // ↳ Trotz aktivem Gerät ist das Namensfenster gesperrt.
        Must(!Ui.HasAction("Namen"),"Keine Vorschläge mit Leserecht");  // ↳ Die reine Auskunft bleibt beim Laden erhalten.
        Open("options");yield return 0;Hit("Bloom Intelligence");yield return 0;Hit("Bereiche");yield return 0;  // ↳ Nur der Spieler erteilt das Vorschlagsrecht.
        foreach(int frame in Module("Bloom Creative","creative"))yield return frame;  // ↳ Auch einen bereits ausgewählten Bereich erneut aufrufen.
        Choose("mind.right",1);yield return 0;Hit("Zum Spielmenü");yield return 0;Open("");yield return 0;  // ↳ Den regulären Rückweg nehmen.
        Hit("Karte");yield return 0;Hit("Ortsentwicklung");yield return 0;Hit("Namen");yield return 0;  // ↳ Zuerst die Ortswahl, dann den ersten Wohnplatz besuchen.
        var homes=V.QuarterHomes().ToArray();string founding=V.S.Village;decimal cash=V.F.Money;  // ↳ Bindung an die ursprüngliche Adresse und ausbleibende Kosten prüfen.
        string[] picks=new string[2];  // ↳ Die Texte bleiben ausschließlich im laufenden Prüfhof.
        for(int i=0;i<2;i++){  // ↳ Beide Ziele müssen unabhängig voneinander bestanden sein.
            if(i==1){Hit("Personenname");yield return 0;}  // ↳ Das Ziel wird ausdrücklich gewechselt.
            var before=ValleyStore.Encode(V);int attempts=0;  // ↳ Kein vorgemerkter Vorschlag darf im Spielstand stehen.
            do{  // ↳ Der Dienst darf auch einen bereits vergebenen Namen liefern.
                Must(++attempts<=3,"Kein passender Vorschlag in drei Versuchen für Ziel "+i);  // ↳ Keine unbegrenzte Wiederholung oder feste Ersatzantwort.
                Hit("Namen vorschlagen");yield return 0;var watch=Stopwatch.StartNew();  // ↳ Über den Knopf mit unveränderter lokaler Lastprüfung anfragen.
                while(Ui.HasAction("Anfrage abbrechen")){  // ↳ Auf die echte Entscheidung im Fenster warten.
                    Must(watch.Elapsed.TotalSeconds<65,"Namensanfrage hängt");OS.DelayMsec(16);yield return 0;  // ↳ Der Spielablauf bleibt zwischen den Prüfungen frei.
                }  // ↳ Abholen und Anzeige des Ergebnisses abwarten.
            }while(!Ui.HasAction("Namen übernehmen"));  // ↳ Nur zur Übernahme angebotene Antworten verwenden.
            picks[i]=Ui.NamePreview;  // ↳ Dieselbe Auswahl muss später gespeichert sein.
            Must(V.CanName(i-1,picks[i])&&before.SequenceEqual(ValleyStore.Encode(V)),"Unverbindlicher lokaler Namensvorschlag");  // ↳ Die fachliche Freigabe ist noch keine Bestätigung.
            Hit("Namen übernehmen");yield return 0;  // ↳ Erst diese Aktion ändert den Namen.
            Must((i==0?V.S.Village:V.QuarterHomes()[0].Name)==picks[i]&&!Ui.HasAction("Namen übernehmen"),"Einmalige bestätigte Wahl");  // ↳ Keine doppelte Übernahme gestatten.
            GD.Print($"NAMENMODELL · {(i==0?"Ort":"Person")} · Versuche {attempts} · bestätigt");  // ↳ Weder Anfrageinhalt noch Vorschlag ausgeben.
        }  // ↳ Beide Antworten sind nun bestätigt.
        Must(V.F.Money==cash&&!V.Busy&&V.FoundingVillage==founding,"Kostenlose Namenswahl ohne Auftrag");  // ↳ Der Gründungsname bleibt bestehen.
        Open("");var farm=ValleyStore.Decode(ValleyStore.Encode(V));farm.F.Money=520;  // ↳ Erst nach dem Laden die bekannten Bedingungen für Zuzug herstellen.
        Must(farm.Build("terrace",new(3,-4),1).Ok&&farm.Build("pond",new(1,2)).Ok,"Ausbau des Prüfhofs");  // ↳ Diese Bauten zählen nur für die Anziehung des Ortes.
        foreach(int x in new[]{-4,-8}){  // ↳ Zwei Apfelbäume wie beim Wachstumsnachweis pflanzen.
            Must(farm.Build("apple",new(x,1)).Ok,"Baum für den Zuzug");farm.Advance(100/Valley.ClockRate);  // ↳ Die Bauzeit in Spielminuten verstreichen lassen.
        }  // ↳ Die Tagesfolge läuft unabhängig von weiteren Modellaufrufen.
        for(int d=0;d<3;d++)Must(farm.Finish().Ok,"Zuzug nach dem Laden");  // ↳ Der erste neue Wohnplatz entsteht nach drei Abschlüssen.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(farm)));yield return 0;  // ↳ Die Zuordnung auch nach erneutem Laden im Spiel kontrollieren.
        var current=V.QuarterHomes();World.Display(V,0,true);  // ↳ Das Ortsbild muss beide Übernahmen widerspiegeln.
        Must(current.Count==homes.Length+1&&current[0]==(homes[0] with{Name=picks[1]})&&current.Skip(1).Take(homes.Length-1).SequenceEqual(homes.Skip(1)),  // ↳ Bestehende Nachbarn und alle Adressen bleiben unverändert.
            "Bestätigter Vorname bleibt am ursprünglichen Platz");  // ↳ Der zugezogene Bewohner bekommt einen eigenen Namen.
        Must(V.S.Village==picks[0]&&World.MarketNameSign(V.Market.Id)=="FACHMARKT   ·   "+picks[0].ToUpperInvariant(),"Ortsname am Fachmarkt nach Zuzug");  // ↳ Das Schild verwendet den bestätigten Namen.
    }  // ↳ Das aufrufende Gerätefenster nimmt die Freigabe zurück.
    IEnumerable<int> LiveGardenChecks(){  // ↳ Prüft die drei Vorschauwege im laufenden Spiel mit dem gespeicherten Testprofil
        IEnumerable<int> Ask(string action,string button,string manual){  // ↳ Verwendet die echten Fenster und ihre gemeinsame Frist
            var before=ValleyStore.Encode(V);  // ↳ Die Auswahl darf keine Hofdaten ändern
            int finished=Ui.GardenFinished;  // ↳ Erfasst den Zähler vor der Anfrage statt frühere Ausgänge mitzurechnen
            Hit(button);yield return 0;  // ↳ Der normale Knopf führt über RequestOpinion zur lokalen Warteschlange
            var watch=Stopwatch.StartNew();  // ↳ Sichert die Prüfung gegen eine festhängende Oberfläche
            while(Ui.WaitingForOpinion){  // ↳ Wartet nur über weitere Spielbilder
                Must(watch.Elapsed.TotalSeconds<10,"Gartenhilfe hängt · "+action);  // ↳ Die Oberfläche soll die eigene Frist einhalten
                OS.DelayMsec(16);yield return 0;  // ↳ Lässt die Uhr für die Echtzeitgrenze weiterlaufen
            }  // ↳ Die Auswertung ist jetzt im Fenster angekommen
            yield return 0;  // ↳ Aktualisiert die klickbaren Bedienelemente nach der Auswahl
            var result=Ui.GardenResult??throw new InvalidOperationException("Keine Gartenanfrage · "+action);  // ↳ Verhindert einen Erfolg ohne tatsächlichen Beratungsversuch
            if(action=="botany.bed"&&result is {Kind:ReplyKind.Error,Times:{Sent:true}}){  // ↳ Die manuelle Gabe bleibt beim Ausfall am selben Beet erreichbar.
                Must(Ui.HasAction("Rat erneut prüfen")&&!Ui.HasAction("Lokalen Rat fragen"),"Nach Dienstfehler neue Prüfung erforderlich");  // ↳ Kein offener Rat trotz des bestätigten Fehlers.
                manual="Beet gießen";  // ↳ Die Standortkarte verwendet den Gießauftrag des Inspektors.
            }  // ↳ Alle anderen Ergebnisse weiterhin im ursprünglichen Fenster prüfen.
            Must(Ui.GardenFinished==finished+1&&result.Action==action&&result.Count>1&&Ui.HasAction(manual)&&!V.Busy&&before.SequenceEqual(ValleyStore.Encode(V)),  // ↳ Verlangt genau einen Abschluss, manuelle Wahl und unveränderte Hofdaten
                "Manuelle Hilfe ohne Buchung · "+action);  // ↳ Benennt den betroffenen Weg
            Must((result.Elapsed<DeviceBenchmark.GardenLimit(Ui.Endpoint)||result.Kind==ReplyKind.TimedOut)&&  // ↳ Nach der gespeicherten Frist darf keine Auswahl mehr übernommen werden
                (result.Kind is ReplyKind.Local or ReplyKind.Cached)==(result.Pick!=""),"Nur rechtzeitige geprüfte Auswahl · "+action);  // ↳ Trennt bestätigte Vorschläge von allen Rückfällen
            var times=result.Times;  // ↳ Beobachtet den tatsächlichen Versand getrennt von der Antwort
            Must((!times.Sent||times.WaitMs>=0)&&(times.Sent||times.ServiceMs==null)&&  // ↳ Ohne Übergabe darf keine Dienstzeit erscheinen
                (result.Kind!=ReplyKind.Local||times.Sent&&times.ServiceMs>=0)&&  // ↳ Eine übernommene lokale Antwort verlangt beide Messpunkte
                (result.Kind is not (ReplyKind.Cached or ReplyKind.Budget or ReplyKind.Busy or ReplyKind.Inactive or ReplyKind.Native)||times==default),  // ↳ Ein Vorabentscheid bleibt ohne Versand
                "Messpunkte der Gartenhilfe · "+action);  // ↳ Verhindert eine scheinbar erfolgreiche Messung ohne Dienst
            static string Ms(double? value)=>value is double ms?FormattableString.Invariant($"{ms:0.000} ms"):"–";  // ↳ Trennt fehlende Zeiten von kurzen Aufrufen unabhängig von der Systemsprache
            bool notice=Ui.GardenDelay!="";  // ↳ Jeder vorbereitete Hof beginnt ohne einen früheren Fristbefund.
            Must(!notice||times.Sent&&result.Kind==ReplyKind.TimedOut&&result.Elapsed>=DeviceBenchmark.GardenLimit(Ui.Endpoint),  // ↳ Nur eine echte Überschreitung nach Versand darf in die Gerätehilfe gelangen.
                "Unzutreffender Hinweis zur Gartenfrist · "+action);  // ↳ Eine rechtzeitige, gesperrte oder zwischengespeicherte Wahl löst keinen Hinweis aus.
            GD.Print($"GARTENHINWEIS · {action} · {(notice?"sichtbar":"kein Hinweis")}");  // ↳ Nur die Aktionskennung und das Vorhandensein des Hinweises protokollieren.
            string comparison=result.MatchesNative switch{true=>"gleich",false=>"abweichend",null=>"–"};  // ↳ Ohne geprüfte Empfehlung bleibt der Vergleich offen
            GD.Print($"GARTENMODELL · {action} · {result.Count} Optionen · {result.Kind} · Abholung {result.Elapsed} ms · Auswahl {(result.Pick==""?"keine":result.Pick)} · keine Buchung"+  // ↳ Genau eine Zeile pro abgeschlossener Anfrage
                $" · Versand {(times.Sent?"ja":"nein")} · Wartezeit {Ms(times.WaitMs)} · Dienstzeit {Ms(times.ServiceMs)} · {result.Route} · Kernwahl {comparison}");  // ↳ Enthält weder Freitext noch Rohantwort
        }  // ↳ Ende einer Messung
        void Profile(string module){  // ↳ Gibt nur Vorschläge für den aktuellen Testhof frei
            Paused=true;  // ↳ Vermeidet Änderungen durch eine laufende Hofuhr
            Must(V.ConfigureMind(module,new(Assistance.Analysis,Permission:Authority.Propose)).Ok,"Analyse · "+module);  // ↳ Verhindert automatische Ausführung
        }  // ↳ Ende der Testfreigabe
        LoadWorld(Example());Profile("botany");World.MorningView(V);yield return 0;  // ↳ Verwendet das trockene Gewächshaus des Schaugartens
        Hit("Feuchte am Beet");yield return 0;  // ↳ Öffnet den Pflanzenrat
        for(int i=0;i<500&&!Ui.HasAction("Lokalen Rat fragen");i++){OS.DelayMsec(5);yield return 0;}  // ↳ Der reale Modellname muss vor dem ersten Bedienversuch lokal bestätigt sein.
        Must(Ui.HasAction("Lokalen Rat fragen"),"Dienst meldet nicht das gewählte Modell");  // ↳ Eine fehlende Kennung ist kein erfolgreicher Modellaufruf.
        foreach(int frame in Ask("botany.bed","Lokalen Rat fragen","Gießen bestätigen"))yield return frame;  // ↳ Prüft die manuelle Gießmöglichkeit
        LoadWorld(Valley.Create(263));V.F.Money=180;Profile("creative");yield return 0;  // ↳ Drei bezahlbare Entwürfe auf dem freien Hof
        SwitchTool("build");yield return 0;Hit("Gartenterrasse");yield return 0;Hit("Sitzplatz gestalten");yield return 0;  // ↳ Öffnet die reguläre Vorschau
        var wish=Ui.Widget<LineEdit>("seat.wish");  // ↳ Nutzt das normale Wunschfeld
        wish.Text="Sitzplatz für den Abend";wish.EmitSignal(LineEdit.SignalName.TextChanged,wish.Text);yield return 0;  // ↳ Abend als Vorliebe lässt anders als eine zwingende Leuchte mehrere Möglichkeiten zu
        foreach(int frame in Ask("creative.seat","Wunsch prüfen","Sitzplatz light"))yield return frame;  // ↳ Kontrolliert die eigene Wahl ohne Bau
        Hit("Entwurf verwerfen");yield return 0;  // ↳ Entfernt nur die Vorschau
        LoadWorld(Example());Profile("priority");  // ↳ Trennt den Morgenplan vom vorigen Entwurf
        Must(V.SaveMorningSettings(V.MorningSettings with{Water=CareWater.Bedarf,Harvest=CareHarvest.Alles,Compost=CareCompost.Alle}).Ok,"Morgenprofil");yield return 0;  // ↳ Ermöglicht einen Vergleich mehrerer Schritte im gespeicherten Profil
        Hit("Schnell jobs");yield return 0;Hit("Morgenrunde");yield return 0;Hit("Runde Heute");yield return 0;  // ↳ Öffnet die Schritte ohne Gebietseinschränkung
        foreach(int frame in Ask("priority.morning","Lokale Empfehlung für Schritt 1","Vorziehen 1"))yield return frame;  // ↳ Prüft die freie Reihenfolge ohne Arbeitsauftrag
    }  // ↳ Ende der echten Gartenprobe

    // The game's own windows against a real local language model: the device profile is entered and
    // saved in the window, every request leaves through the game's HTTP client and its queue.
    // No answer is scripted. Every valid choice and every fallback to the kernel rule passes,
    // as long as the kernel's books, the protocol and the save agree with what was chosen.
    IEnumerable<int> MindLiveChecks(int port,string name){  // ↳ Definiert MindLiveChecks mit Rückgabetyp IEnumerable<int>
        if(!Testing)throw new InvalidOperationException("Nur im Testhof.");  // ↳ Lehnt die Eingabe mit InvalidOperationException ab, falls !Testing
        phase="KI-Echtmodell";  // ↳ Setzt phase auf "KI-Echtmodell"
        Open("");LoadWorld(Valley.Create(263));yield return 0;V.F.Money=200;  // ↳ Ruft Open mit "" auf
        Must(V.Build("stand",new(0,5)).Ok,"Hofstand");  // ↳ Prüft „Hofstand“
        int stall=V.S.Sites.Single(x=>x.Kind=="stand").Id;  // ↳ Initialisiert stall mit V.S.Sites.Single(x=>x.Kind=="stand").Id
        foreach(int x in new[]{0,2,4})Must(V.Order("hoe",new(x,0)).Ok,"Beet");  // ↳ Verarbeitet jedes x aus new[]{0,2,4}
        Drain();  // ↳ Ruft Drain auf
        foreach(var bed in V.F.Tiles)Must(V.Order("sow",V.By(bed.Id)!.At,"radish").Ok,"Aussaat");  // ↳ Verarbeitet jedes bed aus V.F.Tiles
        Drain();  // ↳ Ruft Drain auf
        Stock("apple",4);Stock("radish",3);  // ↳ Ruft Stock auf

        // The device profile through the window. It is a file of this device, never part of a save.
        Open("options");yield return 0;Hit("Bloom Intelligence");yield return 0;Hit("Lokales Modell");yield return 0;  // ↳ Ruft Open mit "options" auf
        Must(!Ui.Endpoint.Enabled&&!Ui.Widget<CheckButton>("model.enabled").ButtonPressed,"Lokal nur auf Wunsch");  // ↳ Prüft „Lokal nur auf Wunsch“
        string[] known=["qwen4-35b-a3b","gemma-4-12b-it","gemma-4-e2b-it"];  // ↳ Initialisiert known mit ["qwen4-35b-a3b","gemma-4-12b-it"…
        int profile=Array.IndexOf(known,name);  // ↳ Initialisiert profile mit Array.IndexOf(known,name)
        Choose("model.profile",profile<0?known.Length:profile);yield return 0;  // ↳ Ruft Choose auf
        if(profile<0){  // ↳ Führt den Zweig aus, wenn profile<0
            var edit=Ui.Widget<LineEdit>("model.name");  // ↳ Initialisiert edit mit Ui.Widget<LineEdit>("model.name")
            edit.Text=name;edit.EmitSignal(LineEdit.SignalName.TextChanged,name);yield return 0;  // ↳ Setzt edit.Text auf name
        }  // ↳ Ende von Bedingung profile<0
        Ui.Widget<SpinBox>("model.port.number").Value=port;yield return 0;  // ↳ Setzt Ui.Widget<SpinBox>("model.port… auf port
        Ui.Widget<CheckButton>("model.enabled").ButtonPressed=true;yield return 0;  // ↳ Setzt Ui.Widget<CheckButton>("model… auf true
        Hit("Leistung und Test");yield return 0;  // ↳ Behält die Verbindung im Entwurf und öffnet die echte Fristwahl vor dem Speichern.
        bool longer=OS.GetCmdlineUserArgs().Contains("--tal-gartenmodell")&&OS.GetCmdlineUserArgs().Contains("--tal-gartenlang");  // ↳ Erlaubt einen getrennten Vergleich nur mit ausdrücklicher Wahl für den Gartenlauf
        if(longer){Choose("model.garden",1);yield return 0;}  // ↳ Setzt die längere Frist über das sichtbare Feld im isolierten Prüfprofil
        Must(!Ui.Endpoint.Enabled&&!Ui.Endpoint.LongerGardenAdvice,"Ohne Speichern bleiben Modell und Frist unverändert");  // ↳ Schützt Standard und Freigabe bis zur Bestätigung
        Hit("Geräteprofil speichern");yield return 0;  // ↳ Löst „Geräteprofil speichern“ im Test aus
        string file=System.IO.Path.Combine(QaDir,"KI.json");  // ↳ Initialisiert file mit System.IO.Path.Combine(QaDir,"KI.json")
        Must(Ui.Endpoint is {Enabled:true,Seconds:60} saved&&saved.LongerGardenAdvice==longer&&saved.Port==port&&saved.Name==name&&System.IO.File.Exists(file),"Geräteprofil gespeichert");  // ↳ Prüft Frist und Dienst unabhängig voneinander
        // What the load guard of the game measures on this machine while the model is loaded.
        yield return 0;  // ↳ Gibt 0 als nächsten Wert aus
        string gate=Ui.GateText;  // ↳ Initialisiert gate mit Ui.GateText
        Must(gate.StartsWith("Jetzt möglich",StringComparison.Ordinal)||gate.StartsWith("Jetzt gesperrt",StringComparison.Ordinal),"Lastprüfung im Gerätefenster · "+gate);  // ↳ Prüft gate.StartsWith("Jetzt möglich"…

        // Modes: the valley decides every day by itself, the farm's comparisons and the household let the model choose.
        if(OS.GetCmdlineUserArgs().Contains("--tal-geraeteprobe")){  // ↳ Sendet die sechs zusätzlichen Aufgaben nur auf ausdrücklichen Testaufruf.
            var beforeProbe=ValleyStore.Encode(V);  // ↳ Sichert den Vergleichswert des Testhofs.
            var probeTime=Stopwatch.StartNew();  // ↳ Begrenzt die Wartezeit unabhängig vom Spieltempo.
            Hit("Benchmark starten");yield return 0;  // ↳ Verwendet den gespeicherten lokalen Dienst.
            while(Ui.HasAction("Test abbrechen")){  // ↳ Wartet über die regulären Spielbilder.
                Must(probeTime.Elapsed.TotalSeconds<50,"Geräteprobe hängt");  // ↳ Lässt Spielraum über den sechs Dienstfristen.
                OS.DelayMsec(16);yield return 0;  // ↳ Ermöglicht einen Bildwechsel und das Abholen der Antwort.
            }  // ↳ Ende der Wartezeit
            Must(Ui.BenchmarkNote!=""&&beforeProbe.SequenceEqual(ValleyStore.Encode(V)),"Geräteprobe ohne Änderung am Hof");  // ↳ Verlangt einen Befund und unveränderte Spieldaten.
            GD.Print("OK GERÄTEFENSTER · "+Ui.BenchmarkNote);  // ↳ Meldet nur die Empfehlung ohne Rohantworten.
        }  // ↳ Ende der optionalen Messung.
        if(OS.GetCmdlineUserArgs().Contains("--tal-namensmodell")){  // ↳ Echte Namensvorschläge getrennt von den Gartenfristen prüfen.
            foreach(int frame in LiveNameChecks())yield return frame;  // ↳ Die beiden Ziele im regulären Fenster bedienen.
            Open("options");yield return 0;Hit("Bloom Intelligence");yield return 0;Hit("Lokales Modell");yield return 0;  // ↳ Die lokale Freigabe nach der Probe ausdrücklich zurücknehmen.
            Ui.Widget<CheckButton>("model.enabled").ButtonPressed=false;yield return 0;Hit("Geräteprofil speichern");yield return 0;  // ↳ Kein Dienstzugriff nach dem Test.
            Must(!Ui.Endpoint.Enabled,"Namensprofil zurückgenommen");  // ↳ Die Auswahl gilt nur für das getrennte Testverzeichnis.
            GD.Print("OK NAMENSFENSTER · Ortsname und Vorname lokal, reine Lesefreigabe, zwei Bestätigungen, Laden und Zuzug");yield break;  // ↳ Keine Messwerte anderer Modellwege ableiten.
        }  // ↳ Der normale Modelltest bleibt unabhängig.
        if(OS.GetCmdlineUserArgs().Contains("--tal-gartenmodell")){  // ↳ Trennt die drei echten Gartenfenster von der längeren Hofprüfung
            Hit("Zum Spielmenü");yield return 0;Open("");  // ↳ Verlässt die Einstellungen nach dem Speichern
            foreach(int frame in LiveGardenChecks())yield return frame;  // ↳ Verwendet ausschließlich den normalen Dienst des freigegebenen Geräts
            Open("options");yield return 0;Hit("Bloom Intelligence");yield return 0;Hit("Lokales Modell");yield return 0;  // ↳ Kehrt zum Geräteprofil zurück
            Ui.Widget<CheckButton>("model.enabled").ButtonPressed=false;yield return 0;  // ↳ Widerruft die Modellfreigabe im Testprofil
            Hit("Geräteprofil speichern");yield return 0;  // ↳ Sichert den Widerruf auf diesem Prüfgerät
            Must(!Ui.Endpoint.Enabled&&System.IO.File.ReadAllText(file).Contains("\"Enabled\":false",StringComparison.Ordinal),"Gartenprofil zurückgenommen");  // ↳ Prüft auch das gespeicherte Profil
            GD.Print($"OK GARTENFENSTER · {name} · drei Beratungen mit {DeviceBenchmark.GardenLimit(Ui.Endpoint)} ms Frist · manuell bedienbar · Freigabe zurückgenommen");  // ↳ Belegt die tatsächlich verwendete Frist im getrennten Prüflauf
            yield break;  // ↳ Mischt keine weiteren Modellaufträge in die Gartenmessung
        }  // ↳ Ende des gesonderten Prüflaufs
        Hit("Bereiche");yield return 0;  // ↳ Löst „Bereiche“ im Test aus
        foreach(string id in new[]{"economy","world"}){  // ↳ Verarbeitet jedes id aus new[]{"economy","world"}
            foreach(int frame in Module(BloomDirectory.Modules[id].Name,id))yield return frame;  // ↳ Verarbeitet jedes frame aus Module(BloomDirectory.Modules[id].Name,id)
            Choose("mind.mode",2);yield return 0;  // ↳ Ruft Choose auf
            Must(V.Policy(id).Mode==Assistance.Autonomous,"Täglich automatisch "+id);  // ↳ Prüft V.Policy(id).Mode==Assistance…
        }  // ↳ Ende von Schleife über new[]{"economy","world"}
        foreach(string id in new[]{"relations","logistics","climate","botany","advisor","dynamics"}){  // ↳ Verarbeitet jedes id aus new[]{"relations","logistics","climate"…
            foreach(int frame in Module(BloomDirectory.Modules[id].Name,id))yield return frame;  // ↳ Verarbeitet jedes frame aus Module(BloomDirectory.Modules[id].Name,id)
            Choose("mind.mode",3);yield return 0;  // ↳ Ruft Choose auf
            Must(V.Policy(id) is {Mode:Assistance.Decision,Permission:Authority.Dispatch},"Entscheidung "+id);  // ↳ Prüft V.Policy(id) is {Mode:Assistance…
        }  // ↳ Ende von Schleife über new[]{"relations"…
        Hit("Zum Spielmenü");yield return 0;Open("");yield return 0;  // ↳ Löst „Zum Spielmenü“ im Test aus

        List<double> seconds=[];  // ↳ Initialisiert seconds mit []
        int asked=0,local=0,changed=0;  // ↳ Legt asked, local, changed vom Typ int an
        List<string> fallen=[];  // ↳ Initialisiert fallen mit []
        // Frames keep running while the model computes. The wait is bounded by the wall clock,
        // well beyond the 60 s after which the game falls back by itself.
        IEnumerable<int> Await(Func<bool> pending,string what){  // ↳ Definiert die lokale Funktion Await
            var watch=Stopwatch.StartNew();  // ↳ Initialisiert watch mit Stopwatch.StartNew()
            while(pending()){  // ↳ Wiederholt den Block, solange pending()
                Must(watch.Elapsed.TotalSeconds<90,what+" · keine Antwort nach 90 s");  // ↳ Prüft watch.Elapsed.TotalSeconds<90
                OS.DelayMsec(16);yield return 0;  // ↳ Ruft OS.DelayMsec mit 16 auf
            }  // ↳ Ende von while-Schleife
            seconds.Add(watch.Elapsed.TotalSeconds);asked++;  // ↳ Ergänzt watch.Elapsed.TotalSeconds in seconds
            yield return 0;  // ↳ Gibt 0 als nächsten Wert aus
        }  // ↳ Ende von Await
        void Count(Decision line,bool model,string what,string why=""){  // ↳ Definiert die lokale Funktion Count
            Must(model==(line.Source==ReplyKind.Local),what+" · Quelle im Protokoll "+line.Source);  // ↳ Prüft model==(line.Source==ReplyKind…
            if(!model){fallen.Add(why==""?what:what+": "+why);return;}  // ↳ Führt den Zweig aus, wenn !model
            local++;  // ↳ Erhöht local um eins
            if(line.Changed)changed++;  // ↳ Erhöht changed um eins, falls line.Changed
        }  // ↳ Ende von Count

        // Daybreak: the kernel decides at once, the model may revise each decision once while the game goes on.
        Must(V.DemandToday==null&&V.Neighbours.Count==0,"Am ersten Tag ruht die Welt");  // ↳ Prüft „Am ersten Tag ruht die Welt“
        Must(V.Finish().Ok,"Tageswechsel");  // ↳ Prüft „Tageswechsel“
        Must(V.DemandToday!=null&&V.Neighbours.Count==3&&V.Neighbours.Count(f=>f.Plan!=null)==1&&V.Brain.Trail.Count==2,"Kern entscheidet am Morgen");  // ↳ Prüft „Kern entscheidet am Morgen“
        var dawn=Stopwatch.StartNew();  // ↳ Initialisiert dawn mit Stopwatch.StartNew()
        int daily=0,calm=0;  // ↳ Legt daily, calm vom Typ int an
        bool was=false;  // ↳ Initialisiert was mit false
        while(calm<4){  // ↳ Wiederholt den Block, solange calm<4
            Must(dawn.Elapsed.TotalSeconds<200,"Tagesentscheide ohne Ende · "+Ui.DailyNote);  // ↳ Prüft dawn.Elapsed.TotalSeconds<200
            bool now=Ui.DailyPending;  // ↳ Initialisiert now mit Ui.DailyPending
            if(now&&!was)daily++;  // ↳ Erhöht daily um eins, falls now&&!was
            was=now;calm=now?0:calm+1;  // ↳ Setzt was auf now
            if(now)OS.DelayMsec(16);  // ↳ Ruft OS.DelayMsec mit 16 auf, falls now
            yield return 0;  // ↳ Gibt 0 als nächsten Wert aus
        }  // ↳ Ende von while-Schleife
        double dawnSeconds=dawn.Elapsed.TotalSeconds;  // ↳ Initialisiert dawnSeconds mit dawn.Elapsed.TotalSeconds
        Must(daily==2,"Zwei Rückfragen am Morgen · "+daily+" · "+Ui.DailyNote);  // ↳ Prüft daily==2
        asked+=2;  // ↳ Ergänzt asked um 2
        var revised=V.Brain.Trail.Skip(2).ToArray();  // ↳ Initialisiert revised mit ein Array aus V.Brain.Trail.Skip(2)
        foreach(var line in revised){  // ↳ Verarbeitet jedes line aus revised
            Count(line,true,line.Action);  // ↳ Ruft Count auf
            if(line.Action==DemandPulse.Key)Must(V.S.Intelligence!.Demand is {Final:true} focus&&focus.Item==line.Choice&&  // ↳ Prüft „Tagesnachfrage folgt der Antwort“, falls line.Action==DemandPulse.Key
                (V.DemandToday?.Item??DemandFocus.None)==line.Choice,"Tagesnachfrage folgt der Antwort");  // ↳ Verknüpft die Teilausdrücke mit ==
            else Must(line.Action==NeighbourSeason.Key&&(line.Choice==NeighbourSeason.Fallow?  // ↳ Führt den Alternativzweig aus
                V.Neighbours.Count(f=>f.Plan==null&&f.Rest==V.F.Day)==1:V.Neighbours.Count(f=>f.Plan is {Final:true} plan&&plan.Crop==line.Choice)==1),  // ↳ Verknüpft die Teilausdrücke mit ==
                "Nachbarbetrieb folgt der Antwort");  // ↳ Übergibt "Nachbarbetrieb folgt der Antwort"
        }  // ↳ Ende von Schleife über revised
        Must(revised.Select(d=>d.Action).Distinct().Count()==revised.Length,"Je Entscheidung höchstens eine Revision");  // ↳ Prüft „Je Entscheidung höchstens eine Revision“
        for(int i=revised.Length;i<2;i++)fallen.Add("Tagesentscheid: "+Ui.DailyNote.Split("   ·   ")[^1]);  // ↳ Wiederholt den Schritt, solange i<2
        for(int i=0;i<30;i++)yield return 0;  // ↳ Wiederholt den Schritt, solange i<30
        Must(!Ui.DailyPending&&V.Brain.Trail.Count==2+revised.Length,"Nur eine Rückfrage je Entscheidung und Tag");  // ↳ Prüft „Nur eine Rückfrage je Entscheidung und Tag“

        int dry=3;  // ↳ Initialisiert dry mit 3
        foreach(var bed in V.F.Tiles){bed.Soil.Moisture=dry;dry+=10;}  // ↳ Verarbeitet jedes bed aus V.F.Tiles
        // A broken promise for the conversation later on.
        int who=V.Bids(stall,"apple",1,1,0).First(b=>b.Accepts).Person;  // ↳ Initialisiert who mit V.Bids(stall,"apple",1,1,0).First(b=>b…
        var deal=V.Brain.Prepare(new(NeighbourBid.Key,who,stall,"apple",1,1,199m))!;  // ↳ Initialisiert deal mit V.Brain.Prepare(new(NeighbourBid.Key,who…
        Must(V.Brain.Commit(deal,deal.Selected).Ok,"Zusage");  // ↳ Prüft „Zusage“
        V.Advance(.2);V.Cancel();Settle();  // ↳ Rückt die Simulation um .2 vor
        Must(V.BondWith(who) is {Strained:true},"Abbruch belastet das Verhältnis");  // ↳ Prüft „Abbruch belastet das Verhältnis“

        // A comparison of the farm: the model selects among the verified alternatives, the player confirms.
        BloomTicket? ticket=null;  // ↳ Initialisiert ticket mit null
        string picked="";  // ↳ Initialisiert picked mit ""
        // The window stays open after some decisions and closes when somebody sets off.
        IEnumerable<int> Desk(string tab){  // ↳ Definiert die lokale Funktion Desk
            if(!Ui.HasAction(tab)){Open("options");yield return 0;Hit("Bloom Intelligence");yield return 0;}  // ↳ Führt den Zweig aus, wenn !Ui.HasAction(tab)
            Hit(tab);yield return 0;  // ↳ Ruft Hit mit tab auf
        }  // ↳ Ende von Desk
        IEnumerable<int> Decide(string label,string key,bool habit=true){  // ↳ Definiert die lokale Funktion Decide
            foreach(int frame in Desk("Tagesplanung"))yield return frame;  // ↳ Verarbeitet jedes frame aus Desk("Tagesplanung")
            var cash=V.F.Money;int stock=V.Stock,lines=V.Brain.Trail.Count;  // ↳ Initialisiert cash mit V.F.Money
            Hit(label);yield return 0;  // ↳ Ruft Hit mit label auf
            foreach(int frame in Await(()=>Ui.SuggestionPending,label))yield return frame;  // ↳ Verarbeitet jedes frame aus Await(()=>Ui.SuggestionPending,label)
            Must(Ui.Proposal is {Available:true} offer&&offer.Spec.Id==key&&offer.State.Options.Count(o=>o.Id==offer.Selected)==1,  // ↳ Prüft Ui.Proposal is {Available:true}…
                label+" · "+Ui.Proposal?.State.Block+" · "+Ui.PlanNote);  // ↳ Übergibt label+" · "+Ui.Proposal?.State.Block+" · "…
            ticket=Ui.Proposal!;picked=ticket.Selected;  // ↳ Setzt ticket auf Ui.Proposal!
            string note=Ui.PlanNote;  // ↳ Initialisiert note mit Ui.PlanNote
            bool model=note.StartsWith("Lokales Modell wählt",StringComparison.Ordinal);  // ↳ Initialisiert model mit note.StartsWith("Lokales Modell wählt"…
            Must(model||picked==ticket.State.Native,label+" · ohne Modell bleibt der Kernvorschlag · "+Ui.PlanNote);  // ↳ Prüft model||picked==ticket.State…
            Must(V.F.Money==cash&&V.Stock==stock&&V.Brain.Trail.Count==lines,label+" · Vergleich bucht nichts");  // ↳ Prüft V.F.Money==cash&&V.Stock=…
            string go=Ui.ConfirmText;  // ↳ Initialisiert go mit Ui.ConfirmText
            Must(go!=""&&Ui.HasAction(go),label+" · Bestätigung fehlt");  // ↳ Prüft go!=""&&Ui.HasAction(go)
            Hit(go);yield return 0;  // ↳ Ruft Hit mit go auf
            Must(V.Brain.Trail.Count==lines+1&&V.Brain.Trail[^1] is {} line&&line.Action==key&&line.Choice==picked,label+" · Protokoll");  // ↳ Prüft V.Brain.Trail.Count==lines+1&&V…
            Count(V.Brain.Trail[^1],model,label,note.Split(" · ")[0]);  // ↳ Ruft Count auf
            if(habit)Must(V.Habit(key) is {Total:1,Followed:1},label+" · Gewohnheit");  // ↳ Prüft V.Habit(key) is {Total:1…, falls habit
        }  // ↳ Ende von Decide
        foreach(int frame in Decide("Pflanzensprechstunde",PlantTriage.Key))yield return frame;  // ↳ Verarbeitet jedes frame aus Decide("Pflanzensprechstunde",PlantTriage…
        if(V.Busy){Must(Panel=="","Behandlung läuft im Hof");Settle();}  // ↳ Führt den Zweig aus, wenn V.Busy
        foreach(int frame in Decide("Beetprognose prüfen",SiteOutlook.Key))yield return frame;  // ↳ Verarbeitet jedes frame aus Decide("Beetprognose prüfen",SiteOutlook…
        string care=picked;  // ↳ Initialisiert care mit picked
        if(V.Busy)Settle();  // ↳ Ruft Settle auf, falls V.Busy
        Must(care!="water"||V.Outlook().All(b=>!b.Stalls),"Nach der Gießrunde bleibt kein Beet stehen");  // ↳ Prüft „Nach der Gießrunde bleibt kein Beet stehen“

        var before=V.F.Money;int goods=V.Stock;  // ↳ Initialisiert before mit V.F.Money
        foreach(int frame in Decide("Verkaufstour planen",DispatchPlanner.Key))yield return frame;  // ↳ Verarbeitet jedes frame aus Decide("Verkaufstour planen"…
        decimal quoted=ticket!.Pick!.Total;  // ↳ Initialisiert quoted mit ticket!.Pick!.Total
        Must(V.Busy&&V.F.Money==before,"Tour unterwegs, noch nichts gebucht");  // ↳ Prüft „Tour unterwegs, noch nichts gebucht“
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;Drain();  // ↳ Ruft LoadWorld auf
        Must(V.F.Money==before+quoted&&V.Stock<goods,"Erlös wie zugesagt nach dem Laden");  // ↳ Prüft „Erlös wie zugesagt nach dem Laden“
        Must(Ui.Endpoint is {Enabled:true} kept&&kept.Port==port&&kept.Name==name,"Geräteprofil unabhängig vom Spielstand");  // ↳ Prüft „Geräteprofil unabhängig vom Spielstand“
        for(int i=0;i<30;i++)yield return 0;  // ↳ Wiederholt den Schritt, solange i<30
        Must(!Ui.DailyPending,"Nach dem Laden keine zweite Rückfrage am selben Tag");  // ↳ Prüft „Nach dem Laden keine zweite Rückfrage am selben Tag“

        before=V.F.Money;  // ↳ Setzt before auf V.F.Money
        foreach(int frame in Decide("Hofrat fragen",SituationAdvice.Key))yield return frame;  // ↳ Verarbeitet jedes frame aus Decide("Hofrat fragen",SituationAdvice.Key…
        Must(V.F.Money==before&&!V.Busy,"Hinweis bucht nichts");  // ↳ Prüft „Hinweis bucht nichts“
        foreach(int frame in Decide("Dorfleben planen","dynamics.outing",false))yield return frame;  // ↳ Verarbeitet jedes frame aus Decide("Dorfleben planen","dynamics…
        Must(V.DayPlan!=null&&V.F.Money==before,"Dorfleben übernommen");  // ↳ Prüft „Dorfleben übernommen“

        // The household answers through the model. Whatever it says, nothing is booked.
        foreach(int frame in Desk("Gespräche"))yield return frame;  // ↳ Verarbeitet jedes frame aus Desk("Gespräche")
        Choose("memory.actor",who-2);yield return 0;  // ↳ Ruft Choose auf
        Must(Ui.HasAction("Um Aussprache bitten"),"Aussprache möglich");  // ↳ Prüft „Aussprache möglich“
        int entries=V.Brain.Trail.Count;  // ↳ Initialisiert entries mit V.Brain.Trail.Count
        Hit("Um Aussprache bitten");yield return 0;  // ↳ Löst „Um Aussprache bitten“ im Test aus
        foreach(int frame in Await(()=>Ui.AmendsPending,"Aussprache"))yield return frame;  // ↳ Verarbeitet jedes frame aus Await(()=>Ui.AmendsPending,"Aussprache")
        Must(V.Brain.Trail.Count==entries+1&&V.Brain.Trail[^1] is {Action:Reconciliation.Key} talk&&V.Experience(who) is {} memory&&  // ↳ Prüft „Aussprache vermerkt, nichts gebucht“
            memory.Talked==V.F.Day&&V.F.Money==before,"Aussprache vermerkt, nichts gebucht");  // ↳ Verknüpft die Teilausdrücke mit ==
        var answer=V.Brain.Trail[^1];  // ↳ Initialisiert answer mit V.Brain.Trail[^1]
        Count(answer,answer.Source==ReplyKind.Local,"Aussprache");  // ↳ Ruft Count auf
        Must(!Ui.HasAction("Um Aussprache bitten"),"Ein Gespräch je Tag");  // ↳ Prüft „Ein Gespräch je Tag“

        // The player withdraws the release in the same window. The file of the device follows.
        Hit("Lokales Modell");yield return 0;  // ↳ Löst „Lokales Modell“ im Test aus
        Ui.Widget<CheckButton>("model.enabled").ButtonPressed=false;yield return 0;  // ↳ Setzt Ui.Widget<CheckButton>("model… auf false
        Hit("Geräteprofil speichern");yield return 0;  // ↳ Löst „Geräteprofil speichern“ im Test aus
        Must(!Ui.Endpoint.Enabled&&System.IO.File.ReadAllText(file).Contains("\"Enabled\":false",StringComparison.Ordinal),"Freigabe zurückgenommen");  // ↳ Prüft „Freigabe zurückgenommen“
        Hit("Zum Spielmenü");yield return 0;Open("");  // ↳ Löst „Zum Spielmenü“ im Test aus
        var world=ValleyStore.Decode(ValleyStore.Encode(V));  // ↳ Initialisiert world mit ValleyStore.Decode(ValleyStore.Encode(V))
        Must(world.F.Money==V.F.Money&&world.Brain.Trail.SequenceEqual(V.Brain.Trail)&&world.Brain.Trail[^1]==answer&&world.Habits.Count==V.Habits.Count,  // ↳ Prüft „Spielstand gültig, Protokoll mit dem Hof gespeichert“
            "Spielstand gültig, Protokoll mit dem Hof gespeichert");  // ↳ Übergibt "Spielstand gültig, Protokoll mit dem Hof…
        Ui.EndProbe();  // ↳ Ruft Ui.EndProbe auf
        Must(local+fallen.Count==asked,$"Zählung · {local} + {fallen.Count} von {asked}");  // ↳ Prüft local+fallen.Count==asked
        Must(local>=1,$"Keine der {asked} Anfragen hat das Modell beantwortet · {gate} · {string.Join(" | ",fallen.Distinct())}");  // ↳ Prüft local>=1
        var sorted=seconds.Order().ToArray();  // ↳ Initialisiert sorted mit ein Array aus seconds.Order()
        string F(double s)=>s.ToString("0.0",System.Globalization.CultureInfo.InvariantCulture);  // ↳ Definiert die lokale Funktion F
        GD.Print($"OK ECHTMODELL 3D · {name} · Port {port} · Geräteprofil im Fenster gespeichert und zurückgenommen · {gate.Replace("   ·   "," · ")} · {asked} Anfragen aus den Spielfenstern, "+  // ↳ Gibt $"OK ECHTMODELL 3D · {name} ·… aus
            $"{local} vom Modell beantwortet, {changed} anders als die Kernregel, {fallen.Count} Rückfall{(fallen.Count>0?" ("+string.Join(", ",fallen)+")":"")} · "+  // ↳ Ergänzt die Argumente von GD.Print
            $"zwei Tagesentscheide in {F(dawnSeconds)} s neben dem laufenden Spiel · Vergleiche und Gespräch Median {F(Measures.MedianOfSorted(sorted))} s, Maximum {F(sorted[^1])} s · "+  // ↳ Mittelt bei sechs Einzelzeiten den dritten und vierten Wert und weist das Maximum getrennt aus.
            $"Beetprognose {care}, Verkaufstour {Euro.Show(quoted)} nach Laden, Aussprache {answer.Choice} · Kasse, Lager, Protokoll und Spielstand stimmen");  // ↳ Ergänzt die Argumente von GD.Print
    }  // ↳ Ende von MindLiveChecks
}  // ↳ Ende von Main
