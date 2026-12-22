using System.Globalization;  // ↳ Schreibt Zeiten unabhängig von der Sprache des Rechners.
using System.Net;  // ↳ Prüft den HTTP-Status und entpackt komprimierte Antworten.
using System.Text.Json;  // ↳ Liest und schreibt den Zwischenspeicher.
using Godot;  // ↳ Findet den Benutzerordner des Spiels.
using Bloom;  // ↳ Nutzt Ergebnisse des Kerns.
namespace Tal;  // ↳ Der Abruf bleibt im Client, der Kern sieht nur die geprüfte Lesung.

// BP-066.12 · Abruf des Weltmarkt-Moduls. Solange der geladene Hof das Modul eingeschaltet hat, holt der Client die
// jährliche Teuerung der Verbraucherpreise für Deutschland von Eurostat: höchstens alle zwölf Stunden, nach einem Fehler
// frühestens nach 30 Minuten, von Hand höchstens einmal je Minute. Die Anfrage ist eine feste Adresse ohne Angaben zu
// Hof, Spieler oder Rechner. Die Antwort wird nur gelesen (WorldReading.FromJsonStat), nie ausgeführt oder protokolliert.
// Die geprüfte Lesung steht in Weltmarkt.json neben den Einstellungen und über Valley.LinkWorld im Spielstand. Ohne Netz
// bleibt die letzte Lesung, ohne jede Lesung rechnet die Börse wie bisher. In Proben gibt es keinen Netzzugriff, dort
// liefert eine eingesetzte Quelle die Antwort.
internal sealed class WorldFeed(string path)  // ↳ Ein Abruf für alle Höfe dieses Rechners.
{  // ↳ Beginn von WorldFeed
    // Datensatz prc_hicp_minr: Deutschland, jährliche Veränderungsrate, die letzten drei Monate, alle Warengruppen.
    internal const string Address="https://ec.europa.eu/eurostat/api/dissemination/statistics/1.0/data/prc_hicp_minr?format=JSON&lang=EN&geo=DE&unit=RCH_A&lastTimePeriod=3";  // ↳ Feste Adresse ohne veränderliche Teile.
    internal const int Limit=4*1024*1024,Stored=64*1024;  // ↳ Höchstens 4 MiB Antwort, höchstens 64 KiB Zwischenspeicher.
    internal static readonly TimeSpan Fresh=TimeSpan.FromHours(12),Retry=TimeSpan.FromMinutes(30),Manual=TimeSpan.FromMinutes(1),Wait=TimeSpan.FromSeconds(20);  // ↳ Abstände und Frist.
    static readonly Lazy<System.Net.Http.HttpClient> Client=new(()=>{  // ↳ Erst beim ersten echten Abruf erstellen und danach gemeinsam nutzen.
        var http=new System.Net.Http.HttpClient(new SocketsHttpHandler{  // ↳ Eigener Verbindungsaufbau mit engen Grenzen. Godot hat einen eigenen HttpClient.
            AllowAutoRedirect=false,UseCookies=false,ActivityHeadersPropagator=null,  // ↳ Keine Weiterleitung, keine Sitzungsdaten, keine Ablaufkennungen.
            MaxResponseDrainSize=0,MaxResponseHeadersLength=32,  // ↳ Verworfene Antworten nicht nachladen, Kopfzeilen höchstens 32 KiB.
            AutomaticDecompression=DecompressionMethods.GZip|DecompressionMethods.Deflate  // ↳ Komprimierte Antwort, die Grenze gilt nach dem Entpacken.
        }){Timeout=Wait,MaxResponseContentBufferSize=Limit};  // ↳ Die Frist umfasst den ganzen Empfang.
        http.DefaultRequestHeaders.UserAgent.ParseAdd("Bloom-Prosper");  // ↳ Allgemeine Kennung ohne Version, Name oder Rechner.
        http.DefaultRequestHeaders.Accept.ParseAdd("application/json");  // ↳ Nur die Datenform.
        return http;  // ↳ Gemeinsamer Zugang.
    });  // ↳ Ende des Zugangs

    Task<(WorldReading? Reading,string Error)>? pending;  // ↳ Laufender Abruf oder null.
    bool loaded;  // ↳ Zwischenspeicher schon gelesen.
    WorldReading? reading;DateTime? fetched,tried;string error="";  // ↳ Stand des Zwischenspeichers.
    // In Proben: Ersatz für Eurostat und eine feste Uhr. Ohne Quelle gibt es in Proben keinen Abruf.
    internal Func<CancellationToken,Task<string>>? Source;  // ↳ Liefert eine Antwort wie Eurostat.
    internal Func<DateTime> Clock=()=>DateTime.UtcNow;  // ↳ Weltzeit für Abstände und Anzeige.
    internal bool Offline;  // ↳ Wahr in Proben: kein Netzzugriff.

    internal WorldReading? Reading{get{Load();return reading;}}  // ↳ Letzte geprüfte Lesung oder null.
    internal DateTime? Fetched{get{Load();return fetched;}}  // ↳ Letzter erfolgreicher Abruf.
    internal DateTime? Tried{get{Load();return tried;}}  // ↳ Letzter Versuch.
    internal string Error{get{Load();return error;}}  // ↳ Grund des letzten Fehlschlags oder leer.
    internal bool Busy=>pending!=null;  // ↳ Ein Abruf läuft.
    bool Reachable=>!Offline||Source!=null;  // ↳ Im Spiel immer, in Proben nur mit Ersatzquelle.
    // Fällig, wenn noch nie versucht, nach Erfolg zwölf Stunden und nach Fehler 30 Minuten vergangen sind. Eine Uhr, die
    // mehr als eine Stunde zurückgestellt wurde, sperrt den Abruf nicht.
    internal bool Due=>!Busy&&Reachable&&(Tried is not {} t||Clock()-t>=(Error==""?Fresh:Retry)||Clock()-t<-TimeSpan.FromHours(1));  // ↳ Für den Takt des Clients.
    // Grund, warum „Jetzt abrufen“ gerade nicht geht, oder null.
    internal string? Blocked=>Busy?"Der Abruf läuft.":!Reachable?"In Proben gibt es keinen Netzzugriff.":Tried is {} t&&Clock()-t<Manual&&Clock()>=t?"Höchstens einmal je Minute.":null;  // ↳ Nennt den Grund.

    // Startet einen Abruf im Hintergrund. Der Zeichenablauf wartet nie darauf.
    internal Result Start(){  // ↳ Für den Takt und für „Jetzt abrufen“.
        if(Blocked is {} reason)return new(false,reason);  // ↳ Kein zweiter Abruf.
        tried=Clock();var source=Source;  // ↳ Zeit des Versuchs, Quelle festhalten.
        pending=Task.Run(()=>Fetch(source));  // ↳ Läuft auf einem Hintergrundfaden.
        return new(true,"Abruf bei Eurostat gestartet. Neue Zahlen wirken ab der nächsten Nacht.");  // ↳ Nennt den Zeitpunkt der Wirkung.
    }  // ↳ Ende von Start
    // Übernimmt das Ergebnis eines beendeten Abrufs in den Zwischenspeicher. Liefert wahr, wenn sich etwas geändert hat.
    internal bool Poll(){  // ↳ Einmal je Bild im Hauptfaden.
        if(pending is not {IsCompleted:true} task)return false;  // ↳ Läuft noch oder gar nicht.
        pending=null;  // ↳ Der nächste Abruf darf beginnen.
        var (next,why)=task.IsCompletedSuccessfully?task.Result:(null,"Abruf abgebrochen.");  // ↳ Ergebnis oder Abbruch.
        if(next!=null){reading=next;fetched=Clock();error="";}  // ↳ Neue Lesung.
        else error=Clean(why);  // ↳ Grund ohne Steuerzeichen, die alte Lesung bleibt.
        Save();return true;  // ↳ Hält den Stand für den nächsten Start fest.
    }  // ↳ Ende von Poll

    // Abruf und Prüfung auf dem Hintergrundfaden. Jeder Fehler wird zu einem kurzen Grund, nie zu einem Absturz.
    static async Task<(WorldReading?,string)> Fetch(Func<CancellationToken,Task<string>>? source){  // ↳ Ersatzquelle in Proben, sonst Eurostat.
        using var stop=new CancellationTokenSource(Wait+TimeSpan.FromSeconds(5));  // ↳ Harte Grenze auch für die Ersatzquelle.
        try{  // ↳ Netz- und Formfehler führen zu einem Grund.
            string? json=source!=null?await source(stop.Token).ConfigureAwait(false):await Download(stop.Token).ConfigureAwait(false);  // ↳ Antwort als Text.
            if(json==null)return (null,"Eurostat liefert keine lesbare Antwort.");  // ↳ Ungültige Bytes.
            var next=WorldReading.FromJsonStat(json,out string why);  // ↳ Prüft Form, Einheit, Land und Grenzen.
            return (next,next==null?why:"");  // ↳ Lesung oder Grund.
        }catch(HttpRequestException e) when(e.StatusCode is {} code){return (null,$"Eurostat antwortet mit Status {(int)code}.");}  // ↳ Fehlerseite des Dienstes.
        catch(Exception e) when(e is HttpRequestException or IOException or InvalidOperationException){return (null,"Keine Verbindung zu Eurostat.");}  // ↳ Kein Netz, Name nicht auflösbar, Antwort zu groß.
        catch(OperationCanceledException){return (null,"Eurostat antwortet nicht innerhalb von 20 Sekunden.");}  // ↳ Frist abgelaufen.
    }  // ↳ Ende von Fetch
    // Holt die Antwort von Eurostat. Nur Status 200 mit gültigem UTF-8 zählt.
    static async Task<string?> Download(CancellationToken stop){  // ↳ Ein Aufruf, keine Wiederholung.
        using var reply=await Client.Value.GetAsync(Address,HttpCompletionOption.ResponseContentRead,stop).ConfigureAwait(false);  // ↳ Puffert höchstens 4 MiB.
        reply.EnsureSuccessStatusCode();  // ↳ Fehlerseiten werfen mit Status.
        if(reply.StatusCode!=HttpStatusCode.OK)throw new HttpRequestException("Teilantwort",null,reply.StatusCode);  // ↳ Auch 2xx außer 200 zählt nicht.
        var body=await reply.Content.ReadAsByteArrayAsync(stop).ConfigureAwait(false);  // ↳ Liest den begrenzten Inhalt.
        return System.Text.Unicode.Utf8.IsValid(body)?System.Text.Encoding.UTF8.GetString(body):null;  // ↳ Ungültige Bytes werden abgelehnt.
    }  // ↳ Ende von Download

    // Zustand für das Fenster: läuft, Fehler oder Zeitpunkt des letzten Abrufs.
    internal string Status=>Busy?"Abruf bei Eurostat läuft …":Error!=""?$"Abruf {When(Tried)} fehlgeschlagen: {Error}":  // ↳ Laufend oder Fehler.
        Fetched is {} f?$"Abgerufen {When(f)}. Der nächste Abruf folgt nach zwölf Stunden.":"Noch kein Abruf.";  // ↳ Erfolg oder noch nichts.
    // Zeitpunkt in Ortszeit: „heute 18:05“, „gestern 18:05“ oder „20.12. 18:05“.
    internal string When(DateTime? utc){  // ↳ Kurz für eine Zeile.
        if(utc is not {} at)return "";  // ↳ Ohne Zeitpunkt leer.
        var local=DateTime.SpecifyKind(at,DateTimeKind.Utc).ToLocalTime();var today=DateTime.SpecifyKind(Clock(),DateTimeKind.Utc).ToLocalTime().Date;  // ↳ Ortszeit des Rechners.
        string day=local.Date==today?"heute":local.Date==today.AddDays(-1)?"gestern":local.ToString("dd.MM.",CultureInfo.InvariantCulture);  // ↳ Tag in Worten oder als Datum.
        return day+" "+local.ToString("HH:mm",CultureInfo.InvariantCulture);  // ↳ Uhrzeit dazu.
    }  // ↳ Ende von When
    static string Clean(string text)=>string.Concat(text.Where(c=>!char.IsControl(c)).Take(160)).Trim() is {Length:>0} s?s:"Unbekannter Fehler.";  // ↳ Kurz und ohne Steuerzeichen.

    // Zwischenspeicher: Lesung und Zeitpunkte, keine Antwort von Eurostat und keine Angaben zum Hof.
    sealed class Store{  // ↳ Form der Datei Weltmarkt.json.
        public string Source{get;set;}="";public string Period{get;set;}="";public int Total{get;set;}  // ↳ Lesung.
        public Dictionary<string,int>? Rates{get;set;}  // ↳ Teuerung je Gruppe.
        public DateTime? Fetched{get;set;}public DateTime? Tried{get;set;}public string Error{get;set;}="";  // ↳ Zeitpunkte und Grund.
    }  // ↳ Ende von Store
    // Liest den Zwischenspeicher einmal. Eine beschädigte oder fremde Datei zählt wie keine.
    void Load(){  // ↳ Beim ersten Zugriff.
        if(loaded)return;loaded=true;  // ↳ Nur einmal.
        try{  // ↳ Fehler beim Lesen lassen den Speicher leer.
            var file=new FileInfo(path);if(!file.Exists||file.Length>Stored)return;  // ↳ Keine oder zu große Datei.
            var store=JsonSerializer.Deserialize<Store>(File.ReadAllText(path),new JsonSerializerOptions{MaxDepth=8});if(store==null)return;  // ↳ Feste Form.
            var stored=store.Rates==null?null:new WorldReading(store.Source,store.Period,store.Total,store.Rates);  // ↳ Lesung aus der Datei.
            reading=stored?.Valid()==true?stored:null;fetched=reading==null?null:store.Fetched;  // ↳ Nur gültige Lesungen.
            tried=store.Tried;error=store.Error==""?"":Clean(store.Error);  // ↳ Letzter Versuch.
        }catch(Exception e) when(e is IOException or UnauthorizedAccessException or JsonException or NotSupportedException or ArgumentException){reading=null;fetched=tried=null;error="";}  // ↳ Wie ohne Datei.
    }  // ↳ Ende von Load
    // Schreibt den Zwischenspeicher über eine Zwischendatei, damit ein Absturz keine halbe Datei hinterlässt.
    void Save(){  // ↳ Nach jedem Abruf.
        try{  // ↳ Ein voller oder schreibgeschützter Datenträger hält das Spiel nicht an.
            var store=new Store{Source=reading?.Source??"",Period=reading?.Period??"",Total=reading?.Total??0,Rates=reading?.Rates,Fetched=fetched,Tried=tried,Error=error};  // ↳ Stand ohne Hofdaten.
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);string temp=path+".neu";  // ↳ Ordner und Zwischendatei.
            File.WriteAllText(temp,JsonSerializer.Serialize(store));File.Move(temp,path,true);  // ↳ Ersetzt die alte Datei in einem Schritt.
        }catch(Exception e) when(e is IOException or UnauthorizedAccessException or NotSupportedException){}  // ↳ Dann gilt der Stand nur bis zum Beenden.
    }  // ↳ Ende von Save
    // Für Proben: setzt Lesung und Zeitpunkte wie nach einem Start mit dieser Datei zurück.
    internal void Forget(){pending=null;loaded=false;reading=null;fetched=tried=null;error="";}  // ↳ Liest beim nächsten Zugriff neu.
}  // ↳ Ende von WorldFeed

public partial class Main  // ↳ Verbindet Abruf und geladenen Hof.
{  // ↳ Beginn von Main
    WorldFeed? worldFeed;  // ↳ Erst beim ersten Bedarf.
    // Zwischenspeicher im Benutzerordner, in Proben im Probenordner. In Proben nie ein Netzzugriff.
    internal WorldFeed PriceFeed=>worldFeed??=new(Testing?System.IO.Path.Combine(QaDir,"Weltmarkt.json"):ProjectSettings.GlobalizePath("user://Weltmarkt.json")){Offline=Testing};  // ↳ Ein Abruf für alle Höfe.
    // Einmal je Bild: beendeten Abruf übernehmen, neuere Zahlen an den Hof geben, fälligen Abruf starten. Ohne Modul am
    // geladenen Hof startet kein Abruf, ein laufender wird nur noch übernommen.
    void WorldTick(){  // ↳ Aus _Process vor den Proben, damit sie denselben Weg nehmen.
        if(worldFeed?.Busy==true)worldFeed.Poll();  // ↳ Ergebnis eines laufenden Abrufs.
        if(V is not {WorldOn:true})return;  // ↳ Nur mit eingeschaltetem Modul.
        var feed=PriceFeed;  // ↳ Liest beim ersten Mal den Zwischenspeicher.
        if(feed.Reading is {} next&&(V.WorldPrices is not {} have||!have.Same(next)&&string.CompareOrdinal(next.Period,have.Period)>=0)&&V.LinkWorld(next).Ok){  // ↳ Nur gleich alte oder neuere Zahlen.
            V.FlushNotes();dirty=true;  // ↳ Hofpost zum neuen Monat sichtbar, Spielstand wird gespeichert.
        }  // ↳ Ende der Übernahme
        if(feed.Due)feed.Start();  // ↳ Fälliger Abruf im Hintergrund.
    }  // ↳ Ende von WorldTick
    // „Jetzt abrufen“ im Fenster.
    internal Result FetchWorld()=>V is {WorldOn:true}?PriceFeed.Start():new(false,"Das Weltmarkt-Modul ist für diesen Hof aus.");  // ↳ Nur mit Modul.
}  // ↳ Ende von Main
