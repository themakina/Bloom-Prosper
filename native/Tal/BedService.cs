using System.Net;  // ↳ Prüft den HTTP-Status der Modellliste.
using System.Text.Json;  // ↳ Liest ausschließlich die Modellkennungen aus der Dienstantwort.

namespace Tal;  // ↳ Die Verbindung bleibt im Client und außerhalb des Spielstands.

internal static class BedService  // ↳ Prüft die lokale Modellliste ohne Anfrage an die Textgenerierung.
{  // ↳ Der einzige veränderliche Teil der Adresse ist der freigegebene Geräteport.
    const int Limit=64*1024;  // ↳ Begrenzt auch Antworten ohne vorab bekannte Inhaltslänge.
    static readonly Lazy<HttpClient> Client=new(()=>new HttpClient(new SocketsHttpHandler{  // ↳ Erst nach Freigabe erstellen und anschließend gemeinsam nutzen.
        AllowAutoRedirect=false,UseProxy=false,UseCookies=false,  // ↳ Keine Weiterleitung, keine Umgebungsproxys und keine Sitzungsdaten.
        ActivityHeadersPropagator=null,MaxResponseDrainSize=0,  // ↳ Keine Ablaufkennungen senden und verworfene Antworten nicht nachladen.
        MaxResponseHeadersLength=16  // ↳ Begrenzt zusätzlich die Kopfzeilen auf 16 KiB.
    }){Timeout=TimeSpan.FromSeconds(2),MaxResponseContentBufferSize=Limit});  // ↳ Die Frist umfasst den gesamten Empfang einschließlich Inhalt.

    internal static async Task<bool> Ready(ModelEndpoint device,CancellationToken stop){  // ↳ Erkennt ausschließlich das exakt eingestellte Modell am eigenen Rechner.
        if(stop.IsCancellationRequested||OperatingSystem.IsBrowser()||!device.Enabled||!device.Valid())return false;  // ↳ Ohne gültige Gerätefreigabe bleibt die Verbindung geschlossen.
        try{  // ↳ Auch ein gerade startender oder beendeter Dienst darf die Bedienung nicht unterbrechen.
            var url=FormattableString.Invariant($"http://127.0.0.1:{device.Port}/v1/models");  // ↳ Die Abfrage enthält weder Modellnamen noch Daten des Hofs.
            using var reply=await Client.Value.GetAsync(url,HttpCompletionOption.ResponseContentRead,stop).ConfigureAwait(false);  // ↳ Puffert höchstens 64 KiB und wartet nicht im Zeichenablauf.
            if(reply.StatusCode!=HttpStatusCode.OK)return false;  // ↳ Auch Umleitungen, Teilantworten und Fehlerseiten belegen keine Bereitschaft.
            var body=await reply.Content.ReadAsByteArrayAsync(stop).ConfigureAwait(false);  // ↳ Liest nur den bereits begrenzten Inhalt aus dem Speicher.
            return Lists(body,device.Name)&&!stop.IsCancellationRequested;  // ↳ Nach einem Widerruf zählt auch eine richtige Antwort nicht mehr.
        }catch(Exception e) when(e is HttpRequestException or IOException or OperationCanceledException){return false;}  // ↳ Verbindungsfehler, Größenüberschreitung und Fristablauf sperren den Zugang.
    }  // ↳ Der Aufrufer prüft vor der Anzeige nochmals das aktuell gespeicherte Profil.

    static bool Lists(ReadOnlyMemory<byte> body,string name){  // ↳ Gemeinsame Antwortprüfung für den Dienst und die Probe ohne Netzwerk.
        if(body.Length is 0 or >Limit)return false;  // ↳ Akzeptiert nur einen begrenzten, nicht leeren Inhalt.
        try{  // ↳ Unerwartete Antwortformate liefern keine Zusage.
            if(!System.Text.Unicode.Utf8.IsValid(body.Span))return false;  // ↳ Ungültige Bytes auch in fremden Feldern machen die Modellliste unzuverlässig.
            using var doc=JsonDocument.Parse(body,new JsonDocumentOptions{MaxDepth=16,AllowDuplicateProperties=false});  // ↳ Verwirft tiefe oder mehrdeutige Objekte.
            var root=doc.RootElement;  // ↳ Nur die oberste Modellliste ist maßgeblich.
            if(root.ValueKind!=JsonValueKind.Object||root.TryGetProperty("error",out _)||  // ↳ Schließt Fehlermeldungen auch bei einem erfolgreichen HTTP-Status aus.
                !root.TryGetProperty("data",out var data)||data.ValueKind!=JsonValueKind.Array)return false;  // ↳ Erwartet die Liste des lokalen Modellservers.
            foreach(var entry in data.EnumerateArray())  // ↳ Auch bei mehreren angebotenen Modellen ist nur die gespeicherte Kennung zulässig.
                if(entry.ValueKind==JsonValueKind.Object&&entry.TryGetProperty("id",out var id)&&  // ↳ Weder Anzeigename noch eine Kennung an anderer Stelle reichen aus.
                    id.ValueKind==JsonValueKind.String&&id.ValueEquals(name))return true;  // ↳ Vergleicht einschließlich Schreibweise und ohne Teiltreffer.
            return false;  // ↳ Auch eine leere Liste hält die Beratung geschlossen.
        }catch(Exception e) when(e is JsonException or InvalidOperationException){return false;}  // ↳ Auch ungültige Unicode-Escapezeichen beim Namensvergleich sperren die Freigabe.
    }  // ↳ Die Antwort selbst wird nicht protokolliert oder gespeichert.

    internal static bool CheckReplies(){  // ↳ Prüft das Antwortformat ohne laufenden Dienst und ohne Gerätezugriff.
        bool Match(string json)=>Lists(System.Text.Encoding.UTF8.GetBytes(json),"beet");  // ↳ Nutzt eine feste Beispielkennung unabhängig vom Geräteprofil.
        const string valid="""{"data":[{"id":"baum"},{"id":"beet"}]}""";  // ↳ Ein Treffer darf auch an zweiter Stelle stehen.
        return Match(valid.PadRight(Limit))&&!Match(valid.PadRight(Limit+1))&&  // ↳ Prüft die exakte Inhaltsgrenze und das erste unzulässige Byte.
            !Match("""{"data":[{"id":"Beet"},{"id":"beet-alt"},{"name":"beet"},{"id":1}]}""")&&  // ↳ Weder Teiltreffer noch Namensfelder genügen.
            !Match("""{"data":[{"id":"beet","id":"baum"}]}""")&&!Match("""{"data":{"id":"beet"}}""")&&  // ↳ Verwirft doppelte Kennungen und die falsche Listenform.
            !Match("""{"data":[{"id":"\ud800"}]}""")&&!Lists(new byte[]{255},"beet")&&  // ↳ Ein einzelnes Surrogat oder ein ungültiges Byte liefert keine Kennung.
            !Match("""{"error":true,"data":[{"id":"beet"}]}""")&&!Match(valid[..^1]);  // ↳ Verwirft Fehlerantworten und abgeschnittene Dokumente.
    }  // ↳ Nur wenn alle Gegenproben stimmen, wird die Prüfung bestätigt.
}  // ↳ Ende der lokalen Bereitschaftsprüfung.
