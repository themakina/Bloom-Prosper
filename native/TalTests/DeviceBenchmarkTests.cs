using System.Collections.Concurrent;  // ↳ Protokolliert Modellaufrufe sicher über die Grenzen der Arbeitsthreads hinweg.
using System.Text.Json;  // ↳ Kodiert die zulässige Testantwort im Format des lokalen Dienstes.
using Tal;  // ↳ Verwendet dieselbe Geräteprobe und Warteschlange wie der Spielclient.

internal static class DeviceBenchmarkTests  // ↳ Prüft die Geräteprobe ohne installierten Modellserver.
{  // ↳ Beginn der deterministischen Geräteproben.
    static readonly ModelEndpoint Device = new(true);  // ↳ Aktiviert die Modellabfrage ausschließlich beim Testdienst.
    static readonly MachineLoad Free = new(.1, 4096);  // ↳ Lässt dem Dienst ausreichend freien Speicher.
    static readonly string[] Round = ["botany.bed", "creative.seat", "priority.morning"];  // ↳ Erwartet je Runde Beet, Sitzplatz und Tagesplanung.
    sealed class Probe(params int[] times) : ILocalInference  // ↳ Trennt die vorgegebene Messdauer vom tatsächlichen Tempo des Testrechners.
    {  // ↳ Beginn des lokalen Testdienstes.
        public readonly ConcurrentQueue<string> Calls = new();  // ↳ Zählt nur tatsächlich beim Dienst eingegangene Aufträge.
        public readonly TaskCompletionSource Started = new(TaskCreationOptions.RunContinuationsAsynchronously);  // ↳ Signalisiert den Beginn eines laufenden Auftrags.
        public readonly TaskCompletionSource Stopped = new(TaskCreationOptions.RunContinuationsAsynchronously);  // ↳ Bestätigt den Abbruch im Dienst.
        public int TimeoutAt;  // ↳ Bricht genau die gewählte Dienstfrage mit einem simulierten Zeitlimit ab.
        public int RequestLimit;  // ↳ Hält nur die technische Grenze des letzten Testaufrufs fest.
        public int InvalidAt;  // ↳ Mischt eine einzelne unzulässige Auswahl unter gültige Antworten
        public bool Invalid, Offline, Hold;  // ↳ Simuliert eine unzulässige Wahl, einen Dienstausfall oder einen wartenden Auftrag.
        long now;  // ↳ Startet die Messuhr bei null Millisekunden.
        public long Clock() => Interlocked.Read(ref now);  // ↳ Liest die Messuhr aus dem aufrufenden Thread.
        public async Task<string> Complete(ModelQuery request, CancellationToken token)  // ↳ Ersetzt allein den Modellserver, der echte Dienst prüft die Antwort.
        {  // ↳ Beginn einer einzelnen Testantwort.
            Calls.Enqueue(request.Action);  // ↳ Hält die Reihenfolge der Modellaufträge fest.
            RequestLimit=request.Device.Seconds;  // ↳ Vergleicht die im Auftrag verwendete Frist mit der Anzeige.
            if(Calls.Count==TimeoutAt)throw new OperationCanceledException();  // ↳ Simuliert ein Zeitlimit ohne Benutzerabbruch und ohne echte Modelllast.
            Started.TrySetResult();  // ↳ Erlaubt einen gezielten Abbruch erst nach Auftragsbeginn.
            if (Hold)  // ↳ Hält den Auftrag bis zur Weitergabe des Abbruchs offen.
            {  // ↳ Beginn des wartenden Auftrags.
                try { await Task.Delay(Timeout.Infinite, token); }  // ↳ Wartet ohne eigenen Arbeitsthread auf den Abbruch.
                catch (OperationCanceledException)  // ↳ Bestätigt den tatsächlich angekommenen Abbruch im Dienst.
                {  // ↳ Beginn der Abbruchbehandlung.
                    Stopped.TrySetResult();  // ↳ Weckt die wartende Gegenprobe auf.
                    throw;  // ↳ Überlässt dem echten Dienst die Auswertung.
                }  // ↳ Ende der Abbruchbehandlung.
            }  // ↳ Ende des wartenden Auftrags.
            if (Offline) throw new HttpRequestException("Testdienst getrennt");  // ↳ Simuliert einen Verbindungsfehler ohne Netzwerkzugriff.
            if (times.Length > 0) Interlocked.Add(ref now, times[(Calls.Count - 1) % times.Length]);  // ↳ Verbraucht nur die für diese Antwort vorgesehene Messzeit.
            return JsonSerializer.Serialize(new { choice = Invalid||Calls.Count==InvalidAt ? "unbekannt" : request.Ids[0], tone = "direct" });  // ↳ Wählt eine echte Option oder absichtlich einen fremden Schlüssel.
        }  // ↳ Ende der Testantwort.
    }  // ↳ Ende des Testdienstes.
    static void Check(bool ok, string detail)  // ↳ Kennzeichnet jede Abweichung als Fehler der Geräteprobe.
    {  // ↳ Beginn der Auswertung.
        if (!ok) throw new InvalidOperationException("Geräteprobe · " + detail);  // ↳ Bricht den Test mit der betroffenen Bedingung ab.
    }  // ↳ Ende der Auswertung.
    static async Task Finish(DeviceBenchmark test, Probe provider, MachineLoad load, CancellationToken token = default)  // ↳ Ruft die Probe wie der Client wiederholt auf.
    {  // ↳ Beginn der simulierten Bildfolge.
        using var limit = new CancellationTokenSource(TimeSpan.FromSeconds(5));  // ↳ Begrenzt die Wartezeit unabhängig von der simulierten Messuhr.
        while (!test.Done)  // ↳ Wartet auch bei blockierter oder abgebrochener Anfrage auf einen Endzustand.
        {  // ↳ Beginn eines Bildes.
            test.Poll(load, token);  // ↳ Startet eine Anfrage oder wertet das vorliegende Ergebnis aus.
            if (!test.Done) await Task.Delay(1, limit.Token);  // ↳ Gibt der asynchronen Dienstwarteschlange Zeit zum Antworten.
        }  // ↳ Ende der Bildfolge.
        var summary = test.Summary;  // ↳ Merkt sich das abgeschlossene Ergebnis.
        int calls = provider.Calls.Count;  // ↳ Erfasst die bisherige Zahl echter Dienstaufrufe.
        test.Poll(Free, CancellationToken.None);  // ↳ Simuliert ein weiteres Bild mit wieder verfügbaren Ressourcen.
        Check(test.Done && test.Summary == summary && provider.Calls.Count == calls, "Abgeschlossene Messung startet erneut");  // ↳ Ein Abschluss bleibt endgültig.
    }  // ↳ Ende der simulierten Bildfolge.
    public static async Task Run()  // ↳ Prüft Tempo, Cache, fehlerhafte Antworten und den sicheren Abbruch.
    {  // ↳ Beginn der Geräteprüfung.
        static string Seconds(params double[] values)=>FormattableString.Invariant($"{Bloom.Measures.MedianOfSorted(values):0.0} s");  // ↳ Prüft die auf eine Nachkommastelle gerundete Ausgabe der sortierten Modellzeiten.
        Check(Seconds(1,4)=="2.5 s"&&Seconds(1,4,10)=="4.0 s"&&Seconds(1,2,3,8,9,10)=="5.5 s","Median der Antwortzeiten");  // ↳ Unterscheidet beide Mittelwerte von der bloßen Wahl des oberen Nachbarn.
        Check(Bloom.Measures.MedianOfSorted(new[]{420m,421m})==420.5m,"Halbe Spielminute");  // ↳ Verhindert einen Ganzzahlverlust im Weltenvergleich.
        Console.WriteLine("OK MESSMEDIAN · 2, 3 und 6 Antwortzeiten, gerade Reihen mit beiden mittleren Werten, halbe Spielminute");  // ↳ Belegt ausschließlich die Berechnung ohne Modellaufruf.
        Check(DeviceBenchmark.DeadlineMs == 1400, "Grenzwert muss 1400 ms betragen");  // ↳ Hält die vereinbarte Frist unabhängig von der Implementierung fest.
        var fast = new Probe(1399);  // ↳ Alle sechs Antworten liegen eine Millisekunde unter der Frist.
        var service = new MindService(fast);  // ↳ Nutzt denselben Antwortspeicher für zwei vollständige Durchläufe.
        for (int pass = 1; pass <= 2; pass++)  // ↳ Erkennt auch Cachetreffer aus einem früheren Durchlauf.
        {  // ↳ Beginn eines vollständigen Durchlaufs.
            var test = new DeviceBenchmark(Device, service, fast.Clock);  // ↳ Startet eine neue Geräteprobe mit demselben Dienst.
            await Finish(test, fast, Free);  // ↳ Führt beide Runden vollständig aus.
            Check(test.Summary.Length<=115&&test.Summary.Contains("6 von 6 rechtzeitig · max. 1399 ms · Im Test schnell genug · im Spiel kann es länger dauern"), test.Summary);  // ↳ Verlangt sechs rechtzeitige, gültige Antworten.
            Check(fast.Calls.SequenceEqual(Enumerable.Range(0, pass * 2).SelectMany(_ => Round)), "Cache oder falsche Aufgabenfolge");  // ↳ Jede Wiederholung muss den Dienst tatsächlich erreichen.
        }  // ↳ Ende der Wiederholungsprobe.
        var edge = new Probe(1399, 1400, 1401);  // ↳ Je Runde liegt eine Antwort vor, eine auf und eine nach der Grenze.
        var boundary = new DeviceBenchmark(Device, new MindService(edge), edge.Clock);  // ↳ Misst beide Runden mit der künstlichen Uhr.
        await Finish(boundary, edge, Free);  // ↳ Lässt auch die verspäteten, aber gültigen Aufträge abschließen.
        Check(edge.Calls.Count == 6 && boundary.Summary.Contains("2 von 6 rechtzeitig · max. 1401 ms · 6 von 6 unter 3 s · 3 s wählen, speichern und neu testen"), boundary.Summary);  // ↳ Genau 1400 Millisekunden zählen bereits als verspätet.
        async Task Compare(ModelEndpoint profile,Probe serviceProbe,string expected,bool offer){  // ↳ Prüft die Beobachtung unabhängig vom Tempo des Prüfgeräts
            var test=new DeviceBenchmark(profile,new MindService(serviceProbe),serviceProbe.Clock);  // ↳ Der Prüfstand gibt Zeiten vor und verwendet keine Modellgewichte
            await Finish(test,serviceProbe,Free);  // ↳ Beendet genau die freiwillig gestartete Reihe
            Check(test.Advice.Contains("Gartenhilfe · 3 s")==offer&&test.Advice.Length<=145,"Befundbezogene Hilfe · "+test.Advice);  // ↳ Nur ein vollständiger gültiger Vergleich erklärt die freiwillige längere Wahl.
            if(serviceProbe.Invalid||serviceProbe.InvalidAt>0)Check(test.Advice.Contains("Optionen")&&test.Advice.Contains("Klassisch"),"Ungültig ist kein Fristfehler");  // ↳ Keine Warteempfehlung bei fehlerhafter Auswahl.
            Check(serviceProbe.Calls.Count==6&&test.Summary.Length<=115&&test.Summary.Contains(expected)&&  // ↳ Keine siebte Anfrage und keine unvollständige Anzeige
                test.Summary.Contains("3 s wählen, speichern und neu testen")==offer,test.Summary);  // ↳ Die Wahl bleibt beim Spieler
        }  // ↳ Ende des Fristvergleichs
        await Compare(Device,new Probe(1400,2999,3000),"0 von 6 rechtzeitig · max. 3000 ms · 4 von 6 unter 3 s",true);  // ↳ 3000 ms zählt auch beim Vergleich nicht mehr
        await Compare(Device,new Probe(3000,3001),"Kleineres Modell",false);  // ↳ Kein Zugewinn bei durchgehend späten Antworten
        var small=Device with{Name="gemma-4-e2b-it"};  // ↳ Das kleinste mitgelieferte Profil hat keinen kleineren Nachfolger in der Einrichtung.
        var slowSmall=new Probe(3000,3001);  // ↳ Keine der sechs gültigen Antworten erreicht eine der beiden Grenzen.
        var smallTest=new DeviceBenchmark(small,new MindService(slowSmall),slowSmall.Clock);  // ↳ Die Prüfuhr erfordert keine echten Modellgewichte.
        await Finish(smallTest,slowSmall,Free);  // ↳ Nur die Auswahlhilfe am Endergebnis beurteilen.
        Check(slowSmall.Calls.Count==6&&smallTest.Summary.Contains("Kleinstes Paket")&&smallTest.Summary.Length<=115&&  // ↳ Die kurze Zeile muss ins Leistungsfenster passen.
            smallTest.Advice.Length<=145&&smallTest.Advice.Contains("Klassisch")&&!smallTest.Advice.Contains("kleineres Modell",StringComparison.OrdinalIgnoreCase),  // ↳ Die Hilfe darf kein nicht verfügbares Paket versprechen.
            "Kleinstes Modell bei sechs späten Antworten · "+smallTest.Summary);  // ↳ Benennt den falschen Rat des Vorlaufs.
        await Compare(small,new Probe(1400,2999),"6 von 6 unter 3 s",true);  // ↳ Ein gemessener Vorteil einer längeren Frist hat weiterhin Vorrang.
        await Compare(small,new Probe(2000){InvalidAt=2},"1 ungültig",false);  // ↳ Ein Formatfehler begründet keinen Wechsel der Wartezeit.
        Check(!small.LongerGardenAdvice&&small.Name=="gemma-4-e2b-it","Keine automatische Umstellung");  // ↳ Die Profilwahl verbleibt beim Spieler.
        Console.WriteLine("OK KLEINSTES MODELL · E2B, Prüfuhr mit sechs verspäteten Antworten, Vorteil von drei Sekunden und Formatfehler getrennt");  // ↳ Die Zeiten stammen aus einer synthetischen Probe.
        await Compare(Device with{Seconds=2},new Probe(1500),"Kleineres Modell",false);  // ↳ Das Dienstlimit würde schon vor drei Sekunden greifen
        await Compare(Device with{LongerGardenAdvice=true},new Probe(1800,3000),"3 von 6 rechtzeitig",false);  // ↳ Empfiehlt keine bereits wirksame Wartezeit
        await Compare(Device,new Probe(2000){InvalidAt=3},"1 ungültig",false);  // ↳ Auch fünf mögliche Zeitgewinne heilen keinen einzelnen Formatfehler
        await Compare(Device,new Probe(2000){Invalid=true},"6 ungültig",false);  // ↳ Ungültige Antworten sind keine Geschwindigkeitsreserve
        Console.WriteLine("OK FRISTVERGLEICH · 0 unter 1,4 s, 4 unter 3 s, kein Wechsel ohne Wahl, kein Hinweis bei kürzerem Dienstlimit oder fehlendem Zeitgewinn");  // ↳ Kennzeichnet die kontrollierte Vergleichsprobe
        var legacy=JsonSerializer.Deserialize<ModelEndpoint>("""{"Enabled":true,"Port":8091,"Name":"gemma-4-e2b-it","Seconds":2}""")!;  // ↳ Liest ein Geräteprofil ohne neue Gartenoption
        Check(legacy.Valid()&&!legacy.LongerGardenAdvice&&DeviceBenchmark.GardenLimit(legacy)==1400,"Altprofil bleibt kurz");  // ↳ Verlangt unverändertes Verhalten nach dem Laden älterer Einstellungen
        var longer=Device with{LongerGardenAdvice=true};  // ↳ Simuliert eine bewusste längere Wahl
        Check(JsonSerializer.Deserialize<ModelEndpoint>(JsonSerializer.Serialize(longer))==longer&&DeviceBenchmark.GardenLimit(longer)==3000,  // ↳ Verlangt dieselbe Frist nach dem erneuten Laden
            "Gespeicherte Wartezeit");  // ↳ Benennt den Vergleich bei einem Fehler
        var later=new Probe(2999,3000,3001);  // ↳ Vergleicht eine Abholung vor, auf und nach der längeren Frist
        var extended=new DeviceBenchmark(longer,new MindService(later),later.Clock);  // ↳ Verwendet dieselbe Warteschlange wie bei der Standardprobe
        await Finish(extended,later,Free);  // ↳ Holt alle sechs Ergebnisse mit der Prüfuhr ab
        Check(later.Calls.Count==6&&extended.Summary.Contains("Unter 3 s · 2 von 6 rechtzeitig · max. 3001 ms")&&  // ↳ Verlangt die aktive Grenze auch im Bericht
            boundary.Summary.Contains("Unter 1,4 s")&&extended.Summary.Length<=115,"Zeitangaben · "+extended.Summary);  // ↳ Hält beide Berichte klar unterscheidbar
        var strict=new Probe{Hold=true};  // ↳ Simuliert einen Dienst, der erst auf Abbruch reagiert
        var early=new DeviceBenchmark(longer with{Seconds=1},new MindService(strict),strict.Clock);  // ↳ Ein kürzeres Dienstlimit bleibt trotz längerer Fensterfrist verbindlich
        await Finish(early,strict,Free);  // ↳ Wartet nur auf das eingestellte Dienstlimit
        Check(strict.Calls.Count==1&&early.Summary.Contains("Zeitlimit des Dienstes")&&!early.Summary.Contains("3 s wählen"),"Dienstlimit vor längerer Fensterfrist");  // ↳ Schließt eine ungewollte Verlängerung des lokalen Aufrufs aus
        Check(early.Advice.Contains("1 s")&&early.Advice.Contains("Klassisch")&&strict.RequestLimit==1,"Kurzes Dienstlimit in F1");  // ↳ Eine echte abgelaufene Dienstfrist erklärt das gespeicherte kürzere Limit.
        var partly=new Probe(2100){TimeoutAt=4};  // ↳ Drei gültige, aber für 1,4 Sekunden zu späte Antworten vor dem Ausfall.
        var interrupted=new DeviceBenchmark(Device,new MindService(partly),partly.Clock);  // ↳ Das gespeicherte Profil erlaubt deutlich mehr als sechs Sekunden.
        await Finish(interrupted,partly,Free);  // ↳ Der vierte Versuch beendet die Messung sofort.
        Check(partly.Calls.Count==4&&partly.RequestLimit==6&&interrupted.Summary.Contains("0 von 4 rechtzeitig")&&  // ↳ Trennt einen Teillauf von einer vollständigen Reihe.
            interrupted.Summary.Contains("Zeitlimit des Dienstes (6 s)")&&interrupted.Summary.Length<=115&&interrupted.Advice.Contains("Warteschlange")&&  // ↳ Die tatsächliche Höchstfrist der Probe ist sichtbar.
            !interrupted.Advice.Contains("3 s")&&!interrupted.Summary.Contains("3 s wählen")&&Device.Seconds==60,"Keine Hochrechnung einer Teilmessung");  // ↳ Drei mögliche Treffer genügen ohne vollständige Messung nicht.
        Console.WriteLine("OK TEILPROBE · drei verspätete Antworten vor Dienstzeitlimit, 6 s im Test, 60 s gespeichert, kein Rat zur Verlängerung");  // ↳ Dokumentiert die kontrollierte Teilmessung.
        Console.WriteLine("OK GARTENFRIST · Altprofil 1,4 s, Wahl 3 s, 2999/3000/3001 ms, Dienstlimit bleibt wirksam");  // ↳ Markiert die freiwillige längere Gartenhilfe
        async Task Blocked(Probe probe, ModelEndpoint device, MachineLoad load, int calls, string reason)  // ↳ Prüft den ersten Sperrgrund und die Zahl der erreichten Aufträge.
        {  // ↳ Beginn einer Fehlerprobe.
            var test = new DeviceBenchmark(device, new MindService(probe), probe.Clock);  // ↳ Isoliert jeden Fehler von früheren Antworten.
            await Finish(test, probe, load);  // ↳ Wartet auf den erklärten Abbruch.
            if(probe.Offline)Check(test.Advice.Contains("Port")&&test.Advice.Contains("Klassisch")&&!test.Advice.Contains("3 s"),"Verbindungsfehler ohne Fristrat");  // ↳ Der ausgefallene Dienst braucht eine andere Abhilfe als ein langsames Modell.
            Check(probe.Calls.Count == calls && test.Summary.Contains(reason)&&!test.Summary.Contains("3 s wählen"), reason + " · " + test.Summary);  // ↳ Verlangt den richtigen Grund ohne unnötige Folgeanfrage.
        }  // ↳ Ende der Fehlerprobe.
        await Blocked(new Probe { Invalid = true }, Device, Free, 6, "6 ungültig");  // ↳ Verwirft eine formal lesbare Antwort mit fremder Auswahl.
        await Blocked(new Probe { Offline = true }, Device, Free, 1, "Dienst");  // ↳ Ein nicht erreichbarer Dienst beendet die Messung sofort.
        await Blocked(new Probe(), Device, Free with { SpareMb = Device.ReserveMb - 1 }, 0, "Arbeitsspeicher knapp");  // ↳ Eine fehlende MiB Reserve verhindert jeden Dienstaufruf.
        await Blocked(new Probe(), Device with { Enabled = false }, Free, 0, "Modell aus");  // ↳ Ohne Freigabe verlässt keine Anfrage die Probe.
        using var cancel = new CancellationTokenSource();  // ↳ Steuert einen Abbruch während der ersten Modellantwort.
        var waiting = new Probe { Hold = true };  // ↳ Wartet im Testdienst auf das Abbruchsignal.
        var active = new DeviceBenchmark(Device, new MindService(waiting), waiting.Clock);  // ↳ Verwendet das echte Weiterreichen des Abbruchsignals.
        active.Poll(Free, cancel.Token);  // ↳ Startet die Anfrage ohne auf ihre Rückkehr zu warten.
        await waiting.Started.Task.WaitAsync(TimeSpan.FromSeconds(5));  // ↳ Schließt einen bloßen Abbruch vor dem Start aus.
        active.Poll(Free, cancel.Token);  // ↳ Simuliert ein weiteres Bild während der laufenden Anfrage.
        Check(!active.Done && waiting.Calls.Count == 1, "Laufende Probe");  // ↳ Für die offene Antwort darf kein zweiter Auftrag beginnen.
        cancel.Cancel();  // ↳ Bricht die Messung mit laufender Anfrage ab.
        await Finish(active, waiting, Free, cancel.Token);  // ↳ Prüft den Abschluss im nächsten Bild.
        await waiting.Stopped.Task.WaitAsync(TimeSpan.FromSeconds(5));  // ↳ Verlangt die tatsächliche Weitergabe des Abbruchs an den Dienst.
        Check(waiting.Calls.Count == 1 && active.Summary.Contains("Abgebrochen"), active.Summary);  // ↳ Unterscheidet den gewünschten Abbruch von einem Dienstausfall.
        Console.WriteLine("OK GERÄTEPROBE · Testdienst, drei Aufgaben in zwei Runden, kein Cachetreffer, 1399/1400/1401 ms, ungültige Auswahl, Dienstausfall, Speichergrenze, Modell aus und Abbruch");  // ↳ Kennzeichnet künstliche Messzeiten ausdrücklich als Testdienst.
    }  // ↳ Ende der Geräteprüfung.
}  // ↳ Ende der Kernproben für das lokale Gerät.
