using System.Text.Json;  // ↳ Liest Aktionskennungen und erlaubte Antworten aus den festen Beispielen.
namespace Tal;  // ↳ Der Profiltest gehört zum Spielkern und benötigt keine Spielwelt.

public sealed class DeviceBenchmark(ModelEndpoint device,MindService service,Func<long>? clock=null)  // ↳ Verwendet das gewählte Geräteprofil, den gemeinsamen Dienst und optional eine Prüfuhr in Millisekunden.
{  // ↳ Beginn der freiwilligen Messung.
    public const int DeadlineMs=1400;  // ↳ Standardgrenze für alle Geräte ohne ausdrückliche Änderung
    const int LongerDeadlineMs=3000;  // ↳ Dieselbe Grenze für die gewählte Wartezeit und den beobachteten Vergleich
    public static int GardenLimit(ModelEndpoint profile)=>profile.LongerGardenAdvice?LongerDeadlineMs:DeadlineMs;  // ↳ Verwendet dieselbe gewählte Abholfrist in Geräteprobe und Gartenfenstern
    public static string GardenTime(ModelEndpoint profile)=>profile.LongerGardenAdvice?"3 s":"1,4 s";  // ↳ Beschriftet die aktive Grenze unabhängig von der Sprache des Betriebssystems
    // Feste Beispiele aus den Testhöfen. Weder der aktuelle Hof noch eingegebene Texte werden gelesen.
    static readonly string[] Examples=[  // ↳ Verwendet je Aufgabe dasselbe Nachrichtenformat wie der Pflanzenrat.
        """{"action":"botany.bed","facts":"Mögliche Ursache · Tomate · Unter Glas · Regen erreicht das Beet nicht · Sonnig · 35 °C\nBodenfeuchte 25 % · Bedarf ab 60 % · Wiese 75 % · Gießkanne · 6 l · vor 2 Tagen · Trockenstress ist wahrscheinlich. Auch nach Regen bleibt das Beet unter Glas auf seine eigene Wasserreserve angewiesen. · Bedarf 3,5 l · Vorrat 76 l","choices":{"water":"Wurzeln gießen · 3,5 l","history":"Verlauf und letzte Pflege prüfen","site":"Licht, Temperatur und Boden prüfen"}}""",  // ↳ Tomate unter Glas mit trockenem Boden und drei Pflegeoptionen.
        """{"action":"creative.seat","facts":"Abendlicht · ohne Preisgrenze · freie Zugänge · Kasse 180,00 €","choices":{"light":"Abendplatz · Hofleuchte · Leuchte im Preis enthalten · Lager leer · Schatten 33 % · 62,00 € · Weg 5.4 m","plain":"Pflegeleicht · Sonnenschirm · Sitzgruppe und Schirm inklusive · Schatten 44 % · 48,00 € · Weg 8.4 m","paved":"Sitzgruppe · Pflasterzugang · 2 m² Pflaster im Preis enthalten · Schatten 0 % · 54,00 € · Weg 1 m"}}""",  // ↳ Drei finanzierbare Sitzplätze mit unterschiedlichen Wegen.
        """{"action":"priority.morning","facts":"Dringlichkeit · heute Sonnig · morgen Sonnig","choices":{"bed407":"Tomate · Beet 407 · 25 % unter Glas · 3,5 l gießen, jäten · 8.4 m · 8.8 min","bed185":"Kopfsalat · Beet 185 · 1 ernten · 21.2 m · 14.7 min","bed187":"Radieschen · Beet 187 · 1 ernten · 22.1 m · 16 min"}}""",  // ↳ Gießen und zwei mögliche Ernten in der Morgenrunde.
    ];  // ↳ Ende der synthetischen Aufträge.
    static int Total=>Examples.Length*2;  // ↳ Wiederholt alle Aufgaben einmal in derselben Reihenfolge.
    readonly Guid session=Guid.NewGuid();  // ↳ Trennt die Probe von jeder Spielsitzung.
    Task<MindAnswer>? pending;  // ↳ Hält höchstens eine noch abzuholende Antwort.
    int finished,timely,invalid,underThree;  // ↳ Zählt abgeschlossene Versuche und davon rechtzeitig gültige lokale Antworten.
    long slowest;  // ↳ Merkt sich die längste Antwortzeit einschließlich der Wartezeit bis zur Anzeige.
    long started;  // ↳ Erfasst den Zeitpunkt unmittelbar vor der Einreihung.
    long Now=>clock?.Invoke()??Environment.TickCount64;  // ↳ Misst verstrichene Echtzeit unabhängig vom Spieltempo.
    public bool NeedsLoad=>!Done&&pending==null;  // ↳ Fordert Messwerte nur vor einem neuen Auftrag an.
    public bool Done {get;private set;}  // ↳ Verhindert weitere Aufträge nach Abschluss oder Abbruch.
    public string Summary {get;private set;}="Probe bereit";  // ↳ Zeigt Fortschritt, Empfehlung oder Sperrgrund ohne Eingabedaten.
    void End(string note){  // ↳ Beendet die Messung mit den tatsächlich abgeschlossenen Versuchen.
        Done=true;  // ↳ Auch spätere Antworten ändern das Ergebnis nicht mehr.
        pending=null;  // ↳ Gibt die Referenz auf eine laufende oder abgeschlossene Anfrage frei.
        string counts=finished==0?"Keine abgeschlossene Probe":$"{timely} von {finished} rechtzeitig";  // ↳ Zählt vorab gesperrte Anfragen nicht mit.
        Summary=$"Unter {GardenTime(device)} · {counts} · {note}";  // ↳ Bindet jedes Ergebnis sichtbar an die geprüfte Zeitgrenze
    }  // ↳ Ende der Auswertung.
    public void Poll(MachineLoad load,CancellationToken token){  // ↳ Holt pro Bild eine Antwort ab oder beginnt einen Auftrag.
        if(Done)return;  // ↳ Belässt ein fertiges Ergebnis unverändert.
        if(token.IsCancellationRequested){End("Abgebrochen");return;}  // ↳ Ein Abbruch hat Vorrang vor bereits eingetroffenen Antworten.
        if(pending is {} job){  // ↳ Lässt die Weiterverarbeitung auf dem aufrufenden Thread.
            if(!job.IsCompleted)return;  // ↳ Wartet niemals im Bildaufbau auf den Dienst.
            long elapsed=Now-started;  // ↳ Die Frist umfasst Warteschlange, Antwort und das Abholen im nächsten Bild.
            pending=null;  // ↳ Holt jede Antwort höchstens einmal ab.
            if(!job.IsCompletedSuccessfully){End("Dienstfehler · Verbindung prüfen");return;}  // ↳ Greift bei Fehlern nicht auf das Ergebnis zu.
            var kind=job.Result.Kind;  // ↳ Liest ausschließlich die Kennung der bereits abgeschlossenen, geprüften Antwort.
            if(kind==ReplyKind.Cancelled){End("Abgebrochen");return;}  // ↳ Zählt eine vor dem Versand zurückgezogene Frage nicht als abgeschlossenen Modellversuch
            if(kind==ReplyKind.Busy){End("Warteschlange voll · später erneut prüfen");return;}  // ↳ Unterscheidet fehlende Warteplätze vom Abbruch
            finished++;  // ↳ Erfasst auch ungültige Antworten, Ausfälle und Zeitüberschreitungen.
            if(kind==ReplyKind.TimedOut){End("Zeitlimit des Dienstes · kleineres Modell testen");return;}  // ↳ Unterscheidet das Dienstlimit von einer verspäteten gültigen Antwort.
            if(kind is not (ReplyKind.Local or ReplyKind.Invalid)){End("Dienst nicht erreichbar · Start und Port prüfen");return;}  // ↳ Bewertet ohne lokale Antwort keine Modellgeschwindigkeit.
            slowest=Math.Max(slowest,elapsed);  // ↳ Misst die Wartezeit auch bei einer unzulässigen Antwort.
            if(kind==ReplyKind.Invalid)invalid++;  // ↳ Trennt unbrauchbare Antworten von gültigen, aber zu späten Entscheidungen.
            else if(elapsed>=0){  // ↳ Vergleicht ausschließlich vollständige, gültige Antworten dieser Probe
                if(elapsed<GardenLimit(device))timely++;  // ↳ Für die Bilanz zählt nur die gespeicherte Frist
                if(elapsed<LongerDeadlineMs)underThree++;  // ↳ Auch bei der längeren Frist ist eine Antwort genau auf der Grenze zu spät
            }  // ↳ Ende der getrennten Zählung
            if(finished==Total){  // ↳ Bewertet ausschließlich vollständig beantwortete Messreihen.
                string advice=timely==Total?"Im Test schnell genug · im Spiel kann es länger dauern":"Kleineres Modell oder klassische Auswahl empfohlen";  // ↳ Beschränkt ein positives Ergebnis auf die gemessenen Testfragen.
                if(invalid>0)advice=$"{invalid} ungültig · klassisch spielen";  // ↳ Eine ungültige Auswahl lässt keinen Schluss auf die nötige Hardware zu.
                else if(!device.LongerGardenAdvice&&device.Seconds*1000>=LongerDeadlineMs&&underThree>timely)  // ↳ Nur eine tatsächlich beobachtete Verbesserung bei ausreichendem Dienstlimit rechtfertigt den Hinweis
                    advice=$"{underThree} von {Total} unter 3 s · 3 s wählen, speichern und neu testen";  // ↳ Ändert weder die Einstellung noch den laufenden Test
                End($"max. {slowest} ms · {advice}");  // ↳ Nennt die langsamste Antwort und einen passenden nächsten Schritt.
            }  // ↳ Ende der Empfehlung.
            return;  // ↳ Beginnt die nächste Messung frühestens im nächsten Bild.
        }  // ↳ Ende der Antwortverarbeitung.
        if(!device.Enabled||OperatingSystem.IsBrowser()){End("Modell aus · lokalen Zugriff prüfen");return;}  // ↳ Respektiert die Gerätefreigabe und die Browsergrenze.
        int budget=load.Budget(device,ModelTier.Balanced);  // ↳ Prüft die aktuelle Gerätebelastung vor jedem Auftrag erneut.
        if(budget==0){End(load.Limit(device));return;}  // ↳ Nennt die blockierende Ressource ohne Anfrage.
        string context=Examples[finished%Examples.Length];  // ↳ Wählt die nächste feste Aufgabe.
        using var sample=JsonDocument.Parse(context);  // ↳ Entnimmt der Aufgabe genau die darin enthaltenen Kennungen.
        string action=sample.RootElement.GetProperty("action").GetString()!;  // ↳ Wählt dieselbe Dienstanweisung wie der zugehörige Gartenhelfer.
        var ids=sample.RootElement.GetProperty("choices").EnumerateObject().Select(x=>x.Name).ToArray();  // ↳ Beschränkt den Dienst auf die drei angebotenen Alternativen.
        var query=new ModelQuery(context,ids,budget,0,device with{Seconds=Math.Min(device.Seconds,6)}){Action=action};  // ↳ Gibt Spielanfragen Vorrang und begrenzt die Wartezeit einschließlich Warteschlange.
        var fallback=new MindAnswer(finished+1,ids[0],"direct",ReplyKind.Native);  // ↳ Verwendet die erste Beispielwahl ausschließlich als Rückfall ohne Spielbefehl.
        Summary=$"Unter {GardenTime(device)} · Probe {finished+1} von {Total}";  // ↳ Zeigt die bereits gespeicherte Frist auch während der Messung
        started=Now;  // ↳ Beginn der Frist wie bei einer Anfrage aus der Oberfläche.
        pending=service.Enqueue(query,session,0,fallback,token,benchmark:true);  // ↳ Umgeht den Antwortspeicher für jeden Versuch und übernimmt den Abbruch des Fensters.
    }  // ↳ Ende der Verarbeitung für dieses Bild.
}  // ↳ Ende der Profilprobe.
